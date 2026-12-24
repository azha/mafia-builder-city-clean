using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using MafiaCleanCity.CityMap;
using MafiaCleanCity.Operational.Marche;
using MafiaCleanCity.Tests;   // LigneGp, RetourGpReleve (GP)
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Operational.Tests
{
    /// <summary>㉑ « Le marché — l'ardoise du courtier » (design `Tools/marche-ardoise/DESIGN.md` v1.1, approuvé). Hors réseau : les quartiers par
    /// `DistrictsPourTest` (les 18 noms SERVIS, `district-names.ts:21-28`), les lignes par `MarcheClient.ReponsePourTest` (même lecture que le réseau).
    ///   G9 prix en en-tête (et aucun « € » sans `prices`) · G10 la ligne de prix du pied, et la bascule du pied · G11 géométrie SOUS LE SHELL à
    ///   1080×1920 et 1080×2400 · G12 rien de tronqué en FR et en EN · G13 l'ardoise garde sa hauteur quand le pied s'ouvre · G14 le mesurer ne compte aucun repli.
    ///   G0a tout Graphic porte son CanvasRenderer (contrôle positif : un Image nu est VU) · G0b tout Graphic sous le masque de l'ardoise est un
    ///   MaskableGraphic · G0c ordre de fratrie (enseigne, compteurs, en-tête, ardoise, deux légendes, phrase du bas, état, pied)
    ///   G1 bijection corps ↔ DTO (5 clés de ligne et `prices` ; contrôle positif : une 6ᵉ clé est NOMMÉE) · G2 rangées : quartiers à ligne en tête,
    ///   ordre du cadre 106 dans chaque groupe (contrôle : l'ordre d'id rougit)
    ///   G3 une ligne servie ⇒ UNE case allumée sur 72, à la bonne intersection · G4 domaines fermés (contrôle : domaine amputé)
    ///   G5 compteurs dérivés du cadre 106 (contrôle : 3 lignes dans 2 quartiers ⇒ 16) · G6 états nue / partielle / pleine / erreur
    ///   G7 pieds : case sans ligne « voyant éteint », case ash « HORS DU TABLEAU » (ruling A), case servie = mot de la bande servie.</summary>
    [Category("EcranMarche")]
    public class MarchePlayModeTests
    {
        /// <summary>Les 18 quartiers SERVIS, recopiés de `district-names.ts:21-28` (back main 2ed39589), par id.</summary>
        private static readonly Dictionary<int, string> Noms = new Dictionary<int, string>
        {
            { 1, "Les Bassins" }, { 2, "Quai-Nord" }, { 3, "Sarnes" }, { 4, "La Colonne" }, { 5, "Hautes-Marches" }, { 6, "Verrier" },
            { 7, "Saint-Brand" }, { 8, "Le Treillis" }, { 9, "Marne-Basse" }, { 10, "Orsel" }, { 11, "Les Entrepôts" }, { 12, "Dépôt-Est" },
            { 13, "Le Verre" }, { 14, "Place des Comptes" }, { 15, "La Chancellerie" }, { 16, "La Lisière" }, { 17, "Les Friches" }, { 18, "Pont-Gris" },
        };

        /// <summary>L'ordre des 18 libellés du CADRE 106 (atelier 8f59cf9), recopié du cadre — indépendant de la constante du contrôleur.</summary>
        private static readonly string[] OrdreDuCadre106 =
        {
            "Les Bassins", "Quai-Nord", "Sarnes", "La Colonne", "Hautes-Marches", "Verrier", "Saint-Brand", "Les Entrepôts", "Dépôt-Est",
            "Le Treillis", "Marne-Basse", "Le Verre", "Orsel", "Place des Comptes", "La Lisière", "La Chancellerie", "Les Friches", "Pont-Gris",
        };

        private GameObject bancGo, shellGo, camGo;
        private MafiaCleanCity.Shell.AppShell shell;
        private RenderTexture cible;
        private HashSet<GameObject> racinesAvant;
        private string urlAvant;
        private float hautAvant, basAvant;

        [TearDown]
        public void Nettoyer()
        {
            if (bancGo != null) Object.DestroyImmediate(bancGo);
            bancGo = null;
            DemonterLeShell();
            MafiaCleanCity.I18n.I18nCatalog.Oublier();
            LogAssert.ignoreFailingMessages = false;
        }

        private void DemonterLeShell()
        {
            if (shellGo == null) return;
            if (shell != null && shell.ShellCanvas != null) Object.DestroyImmediate(shell.ShellCanvas.gameObject);
            Object.DestroyImmediate(shellGo);
            foreach (GameObject g in AdresseDuBackPlayModeTests.Racines().Where(g => g != null && !racinesAvant.Contains(g)).ToList())
                Object.DestroyImmediate(g);   // la caméra, l'EventSystem et ce que le shell a posé à la racine
            if (cible != null) { cible.Release(); Object.DestroyImmediate(cible); }
            shellGo = null; shell = null; camGo = null; cible = null;
            MafiaCleanCity.Shell.ShellChrome.PublierInsets(hautAvant, basAvant);
            MafiaCleanCity.Capture.Tests.CibleDuParcours.Restaurer(urlAvant);
        }

        private static List<DistrictDto> Quartiers() => Noms.Select(kv => new DistrictDto { id = kv.Key, name = kv.Value }).ToList();

        private static string Corps(params (int d, string s, string b)[] lignes) =>
            "{\"payload\":{\"data\":{\"lanes\":[" + string.Join(",", lignes.Select(l =>
                "{\"district_id\":" + l.d + ",\"substance_type\":\"" + l.s + "\",\"lane_confidence_bucket\":\"" + l.b + "\"}")) + "]}}}";

        /// <summary>Une ligne à cinq clés, et `prices` (quatre éléments, ash sans montant), comme le contrôleur @2ef113bb les sert.</summary>
        private static string CorpsAvecPrix(params (int d, string s, string b, int min, int max)[] lignes) =>
            "{\"payload\":{\"data\":{\"lanes\":[" + string.Join(",", lignes.Select(l =>
                "{\"district_id\":" + l.d + ",\"substance_type\":\"" + l.s + "\",\"lane_confidence_bucket\":\"" + l.b +
                "\",\"price_per_gram_min_cents\":\"" + l.min + "\",\"price_per_gram_max_cents\":\"" + l.max + "\"}")) + "]," + Prix + "}}}";

        private const string Prix = "\"prices\":[{\"substance_type\":\"brindle\",\"price_per_gram_cents\":\"2500\"}," +
            "{\"substance_type\":\"crick\",\"price_per_gram_cents\":\"7500\"},{\"substance_type\":\"hush\",\"price_per_gram_cents\":\"3750\"}," +
            "{\"substance_type\":\"ash\",\"price_per_gram_cents\":null}]";

        /// <summary>Une ligne dispersée (crick, Sarnes), une ferme (brindle, Dépôt-Est), une sûre (hush, Les Bassins) : les trois bandes.</summary>
        private static string CorpsTroisBandes() =>
            CorpsAvecPrix((3, "crick", "LOW", 6750, 8250), (12, "brindle", "MODERATE", 2500, 2500), (1, "hush", "HIGH", 3750, 3750));

        private IEnumerator Monter(System.Func<(long, string)> reponse, System.Action<MarcheScreenController> avant = null)
        {
            LogAssert.ignoreFailingMessages = true;   // le `Start` éventuel ne joint aucun réseau ici ; rien d'attendu au journal
            bancGo = new GameObject("BancMarche", typeof(RectTransform), typeof(Canvas));
            var hote = new GameObject("MarcheHote", typeof(RectTransform));
            hote.transform.SetParent(bancGo.transform, false);
            var ecran = hote.AddComponent<MarcheScreenController>();
            ecran.DistrictsPourTest = Quartiers();
            ecran.ClientPourTest.ReponsePourTest = reponse;
            avant?.Invoke(ecran);
            yield return ecran.Charger();
            yield return null;   // les rangées d'un rendu précédent sont détruites en fin d'image
            Courant = ecran;
        }
        private MarcheScreenController Courant;

        private Transform Racine() => bancGo.GetComponentsInChildren<Transform>(true).First(t => t.name == "MarcheRoot");

        // ═══ G0 — structurelles AVANT l'effet ═══════════════════════════════════════════════════════════════════════════

        /// <summary>`aSonRenderer` : le prédicat de la garde, substituable par le contrôle positif (patron `DefautsDeStructure` de ㉚).</summary>
        private static List<string> GraphicsSansRenderer(Transform racine, System.Func<Graphic, bool> aSonRenderer = null) =>
            racine.GetComponentsInChildren<Graphic>(true).Where(g => !(aSonRenderer ?? (x => x.GetComponent<CanvasRenderer>() != null))(g)).Select(g => g.name).ToList();

        [UnityTest]
        public IEnumerator G0a_ToutGraphicPorteSonCanvasRenderer_ControlePositif()
        {
            yield return Monter(() => (200, Corps((12, "crick", "MODERATE"))));
            Transform racine = Racine();
            Assert.Greater(racine.GetComponentsInChildren<Graphic>(true).Length, 72, "anti-vacuité : la grille (72 cases) et le chrome sont bâtis");
            Assert.IsEmpty(GraphicsSansRenderer(racine), "un Graphic sans CanvasRenderer ne dessine rien, et la console est muette");
            // CONTRÔLE POSITIF : un Graphic jugé SANS CanvasRenderer est NOMMÉ par la garde. ⚠️ Mesuré au créneau du 12/11 : on ne peut pas
            // FABRIQUER un Image nu ici (`AddComponent<Image>` pose le renderer, et `DestroyImmediate` le refuse tant que l'Image en dépend :
            // le contrôle d'origine rendait une liste vide) ⇒ le contrôle substitue le PRÉDICAT pour un seul objet, patron de ㉚ (GestesS1).
            var nu = new GameObject("ImageNue", typeof(RectTransform));
            nu.transform.SetParent(racine, false);
            nu.AddComponent<Image>();
            CollectionAssert.DoesNotContain(GraphicsSansRenderer(racine), "ImageNue", "cible inerte : avec son renderer, l'Image ajoutée n'est pas nommée");
            CollectionAssert.AreEqual(new[] { "ImageNue" }, GraphicsSansRenderer(racine, g => g.name != "ImageNue" && g.GetComponent<CanvasRenderer>() != null),
                "CONTRÔLE POSITIF : la garde nomme le Graphic jugé nu, et lui seul");
        }

        [UnityTest]
        public IEnumerator G0b_SousLeMasqueDeLArdoise_ToutGraphicEstMaskable()
        {
            yield return Monter(() => (200, Corps((12, "crick", "MODERATE"))));
            Transform ardoise = Racine().GetComponentsInChildren<Transform>(true).First(t => t.name == "Ardoise");
            Assert.IsNotNull(ardoise.GetComponent<RectMask2D>(), "précondition : l'ardoise défile sous un masque");
            Graphic[] dessous = ardoise.GetComponentsInChildren<Graphic>(true);
            Assert.GreaterOrEqual(dessous.Length, 72, "anti-vacuité : les 72 cases sont sous le masque");
            Assert.IsEmpty(dessous.Where(g => !(g is MaskableGraphic)).Select(g => g.name).ToList(), "tout Graphic sous le masque est masquable");
        }

        [UnityTest]
        public IEnumerator G0c_OrdreDeFratrie()
        {
            yield return Monter(() => (200, Corps((12, "crick", "MODERATE"))));
            string[] attendu = { "Enseigne", "SousEnseigne", "Compteurs", "EnTete", "Ardoise", "LegendeJamaisOuverte", "LegendeHorsDuTableau", "PhraseDuBas", "Etat", "Pied" };
            string[] vus = Enumerable.Range(0, Racine().childCount).Select(i => Racine().GetChild(i).name).ToArray();
            CollectionAssert.AreEqual(attendu, vus, "l'ordre de fratrie de l'écran (cadre 106 de haut en bas, puis l'état et le pied)");
        }

        // ═══ G1 — bijection corps ↔ DTO ═════════════════════════════════════════════════════════════════════════════════

        private static List<string> ClesHorsDto(string element)
        {
            var champs = new HashSet<string>(typeof(LaneConfidenceRowDto).GetFields().Select(f => f.Name));
            return System.Text.RegularExpressions.Regex.Matches(element, "\"(\\w+)\"\\s*:").Cast<System.Text.RegularExpressions.Match>()
                .Select(m => m.Groups[1].Value).Where(k => !champs.Contains(k)).ToList();
        }

        [Test]
        public void G1_LeCorpsServiACinqCles_EtUneSixiemeEstNommee()
        {
            const string element = "{\"district_id\":12,\"substance_type\":\"crick\",\"lane_confidence_bucket\":\"MODERATE\"," +
                "\"price_per_gram_min_cents\":\"6750\",\"price_per_gram_max_cents\":\"8250\"}";
            CollectionAssert.AreEquivalent(new[] { "district_id", "substance_type", "lane_confidence_bucket", "price_per_gram_min_cents", "price_per_gram_max_cents" },
                typeof(LaneConfidenceRowDto).GetFields().Select(f => f.Name).ToArray(), "le DTO déclare EXACTEMENT les 5 clés du code back (@2ef113bb)");
            CollectionAssert.AreEquivalent(new[] { "substance_type", "price_per_gram_cents" },
                typeof(PrixDuGrammeDto).GetFields().Select(f => f.Name).ToArray(), "`prices[]` : les deux clés du contrôleur");
            CollectionAssert.AreEquivalent(new[] { "lanes", "prices" }, typeof(LanesResponseDto).GetFields().Select(f => f.Name).ToArray());
            Assert.IsEmpty(ClesHorsDto(element), "chaque clé servie est déclarée (sinon JsonUtility la jette : forme G)");
            var data = JsonUtility.FromJson<LanesEnvelope>("{\"payload\":{\"data\":{\"lanes\":[" + element + "]," + Prix + "}}}").payload.data;
            var dto = data.lanes[0];
            Assert.AreEqual(12, dto.district_id); Assert.AreEqual("crick", dto.substance_type); Assert.AreEqual("MODERATE", dto.lane_confidence_bucket);
            Assert.AreEqual("6750", dto.price_per_gram_min_cents); Assert.AreEqual("8250", dto.price_per_gram_max_cents);
            CollectionAssert.AreEqual(new[] { "brindle:2500", "crick:7500", "hush:3750", "ash:" },
                data.prices.Select(p => p.substance_type + ":" + p.price_per_gram_cents).ToArray(), "un `null` servi est lu vide : pas de montant");
            // CONTRÔLE POSITIF : une 6ᵉ clé (le mur R2.2 du contrôleur l'interdit) est NOMMÉE
            CollectionAssert.AreEqual(new[] { "c" }, ClesHorsDto(element.Replace("}", ",\"c\":0.42}")), "CONTRÔLE POSITIF : la clé en trop est vue");
        }

        // ═══ G2 — l'ordre des rangées ═══════════════════════════════════════════════════════════════════════════════════

        private string[] NomsRendus() => Racine().GetComponentsInChildren<Transform>(false).Where(t => t.name.StartsWith("R_"))
            .Select(t => t.Find("Nom").GetComponent<TextMeshProUGUI>().text).ToArray();

        [UnityTest]
        public IEnumerator G2_QuartiersALigneEnTete_PuisLeCadre106_PasLOrdreDesIds()
        {
            yield return Monter(() => (200, Corps()));
            string[] rendus = NomsRendus();
            CollectionAssert.AreEqual(OrdreDuCadre106, rendus, "sans ligne servie : les 18 libellés DANS L'ORDRE du cadre 106");
            // CONTRÔLE POSITIF : l'ordre d'id (celui de ⑮, à ne pas copier) n'est PAS celui-ci
            string[] parId = Enumerable.Range(1, 18).Select(i => Noms[i]).ToArray();
            CollectionAssert.AreNotEqual(parId, rendus, "CONTRÔLE POSITIF : l'ordre d'id croissant serait vu");
            Nettoyer();
            yield return Monter(() => (200, Corps((12, "crick", "MODERATE"), (3, "brindle", "LOW"))));
            string[] attendu = new[] { "Sarnes", "Dépôt-Est" }.Concat(OrdreDuCadre106.Where(n => n != "Sarnes" && n != "Dépôt-Est")).ToArray();
            CollectionAssert.AreEqual(attendu, NomsRendus(), "Sarnes puis Dépôt-Est en tête (ordre du cadre), puis le cadre privé d'eux");
            Nettoyer();
            yield return Monter(() => (200, Corps((12, "ash", "HIGH"))));
            CollectionAssert.AreEqual(OrdreDuCadre106, NomsRendus(), "une ligne ash seule ne fait rien remonter");
        }

        // ═══ G3 — une ligne servie, une case ═════════════════════════════════════════════════════════════════════════════

        [UnityTest]
        public IEnumerator G3_UneLigneServie_UneCaseAllumeeSur72_ALaBonneIntersection()
        {
            yield return Monter(() => (200, Corps((12, "crick", "HIGH"))));
            Assert.AreEqual(72, Courant.CasesRendues, "anti-vacuité : la grille porte ses 72 cases avant qu'on compte les allumées");
            Assert.AreEqual(1, Courant.CasesAllumees, "une ligne servie ⇒ UNE case allumée, 71 éteintes");
            Transform cas = Racine().GetComponentsInChildren<Transform>(false).First(t => t.name == "R_12").Find("C_crick");
            string mot = MarcheScreenController.MotDeBande("HIGH");
            Assert.AreEqual(mot, cas.Find("Mot").GetComponent<TextMeshProUGUI>().text, "la case (Dépôt-Est × crick) dit le mot de la bande SERVIE");
            Transform eteinte = Racine().GetComponentsInChildren<Transform>(false).First(t => t.name == "R_13").Find("C_crick");
            Assert.AreNotEqual(mot, eteinte.Find("Mot").GetComponent<TextMeshProUGUI>().text, "cible INERTE : une case voisine reste éteinte");
        }

        // ═══ G4 — domaines fermés ═════════════════════════════════════════════════════════════════════════════════════════

        [Test]
        public void G4_LesDomainesFermesSontExactementCeuxDuBack_ControleAmpute()
        {
            string[] bandesDuBack = { "LOW", "MODERATE", "HIGH" };                    // `LaneConfidenceBucket`, market-projection.service.ts:38
            string[] substancesDuBack = { "brindle", "crick", "hush", "ash" };       // `SubstanceTypeValue`, lane-collapse-pricing.service.ts:59
            CollectionAssert.AreEquivalent(bandesDuBack, MarcheScreenController.BandeDeLane.Keys.ToArray(), "chaque bande servie a son mot, aucune de plus");
            CollectionAssert.AreEqual(substancesDuBack, MarcheScreenController.Substances, "les 4 colonnes, dans l'ordre de l'en-tête du cadre 106");
            CollectionAssert.AreNotEquivalent(bandesDuBack.Take(2).ToArray(), MarcheScreenController.BandeDeLane.Keys.ToArray(), "CONTRÔLE : un domaine amputé est vu");
        }

        // ═══ G5 — les compteurs du cadre 106 ════════════════════════════════════════════════════════════════════════════

        [UnityTest]
        public IEnumerator G5_LesCompteursDuCadre106_ControleDeuxQuartiers()
        {
            yield return Monter(() => (200, Corps((12, "crick", "MODERATE"), (3, "brindle", "HIGH"), (7, "hush", "LOW"))));
            Assert.AreEqual(3, Courant.LignesConnues); Assert.AreEqual(72, Courant.Denominateur);
            Assert.AreEqual(1, Courant.LignesSures); Assert.AreEqual(15, Courant.QuartiersNoirs, "les chiffres du cadre 106 : 03 /72 · 01 sûres · 15 quartiers noirs");
            var deux = MarcheScreenController.Compter(new[]
            {
                new LaneConfidenceRowDto { district_id = 12, substance_type = "crick", lane_confidence_bucket = "MODERATE" },
                new LaneConfidenceRowDto { district_id = 12, substance_type = "hush", lane_confidence_bucket = "HIGH" },
                new LaneConfidenceRowDto { district_id = 7, substance_type = "hush", lane_confidence_bucket = "LOW" },
            }, 18);
            Assert.AreEqual(16, deux.noirs, "CONTRÔLE : 3 lignes dans 2 quartiers ⇒ 16 quartiers noirs (le compte est celui des quartiers DISTINCTS)");
        }

        // ═══ G6 — les états ═════════════════════════════════════════════════════════════════════════════════════════════

        [UnityTest]
        public IEnumerator G6_ArdoiseNue_EstUnRenseignement_PasUneErreur_ControleLe500()
        {
            yield return Monter(() => (200, "{\"payload\":{\"data\":{\"lanes\":[]}}}"));
            Assert.AreEqual(MarcheScreenController.Etat.Nue, Courant.EtatRendu);
            Assert.AreEqual(72, Courant.CasesRendues, "l'ardoise nue porte ses 72 cases éteintes");
            Assert.AreEqual(0, Courant.CasesAllumees);
            Assert.AreEqual("", Courant.TexteDeLEtat, "aucune phrase d'erreur sur l'ardoise nue");
            Assert.AreEqual(18, Courant.QuartiersNoirs);
            Nettoyer();
            yield return Monter(() => (500, "{\"payload\":{\"error\":{\"code\":\"INTERNAL_ERROR\",\"message\":\"boom\"}}}"));
            Assert.AreEqual(MarcheScreenController.Etat.Erreur, Courant.EtatRendu, "CONTRÔLE : un 500 est une erreur");
            Assert.AreEqual(0, Courant.CasesRendues, "CONTRÔLE : aucune case sur une erreur");
            Assert.AreEqual(MafiaCleanCity.I18n.Libelle.Gabarit("marche.etat.echec", "Le tableau ne répond pas."), Courant.TexteDeLEtat);
            Assert.IsFalse(Enfant("LegendeJamaisOuverte").activeSelf || Enfant("LegendeHorsDuTableau").activeSelf || Enfant("PhraseDuBas").activeSelf,
                "sur une erreur, ni légende ni phrase du bas");
        }

        [UnityTest]
        public IEnumerator G6b_PartiellePuisPleine()
        {
            yield return Monter(() => (200, Corps((12, "crick", "MODERATE"))));
            Assert.AreEqual(MarcheScreenController.Etat.Partielle, Courant.EtatRendu);
            Nettoyer();
            var toutes = new List<(int, string, string)>();
            foreach (int d in Noms.Keys) foreach (string s in MarcheScreenController.Substances) toutes.Add((d, s, "LOW"));
            yield return Monter(() => (200, Corps(toutes.ToArray())));
            Assert.AreEqual(MarcheScreenController.Etat.Pleine, Courant.EtatRendu);
            Assert.AreEqual(18, Courant.LignesAshServies, "les 18 lignes ash servies sont détectées (TD-1018)");
            Assert.AreEqual(54, Courant.CasesAllumees, "72 servies, mais la colonne ash reste éteinte (ruling A) : 72 − 18");
        }

        /// <summary>G6c — revue ⊥ du code : une panne des QUARTIERS (`world/districts`) est une erreur nommée, jamais 18 rangées « — ». CONTRÔLE : quartiers
        /// servis ⇒ pas d'erreur (G6). Et le DÉTECTEUR TD-1018 : une ligne `ash` servie est comptée, la case reste éteinte.</summary>
        [UnityTest]
        public IEnumerator G6c_PanneDesQuartiers_EstUneErreur_EtUneLigneAshServieEstDetectee()
        {
            yield return Monter(() => (200, Corps((12, "crick", "MODERATE"))), e => e.DistrictsPourTest = new List<DistrictDto>());
            Assert.AreEqual(MarcheScreenController.Etat.Erreur, Courant.EtatRendu, "sans les noms des quartiers, le tableau n'est pas dessiné");
            Assert.AreEqual(0, Courant.CasesRendues);
            Assert.IsNotEmpty(Courant.TexteDeLEtat, "l'erreur est DITE");
            Nettoyer();
            yield return Monter(() => (200, Corps((13, "ash", "HIGH"), (12, "crick", "MODERATE"))));
            Assert.AreEqual(1, Courant.LignesAshServies, "DÉTECTEUR TD-1018 : la ligne ash servie est comptée");
            Assert.AreEqual(1, Courant.CasesAllumees, "seule la case crick s'allume : la colonne ash reste éteinte (ruling A)");
        }

        // ═══ G7 — les pieds ═════════════════════════════════════════════════════════════════════════════════════════════

        [UnityTest]
        public IEnumerator G7_LesPieds_CaseSansLigne_CaseAsh_CaseServie()
        {
            yield return Monter(() => (200, Corps((12, "crick", "MODERATE"))));
            Courant.Toucher(15, "hush");
            StringAssert.EndsWith(MafiaCleanCity.I18n.Libelle.Gabarit("marche.titre.voyant_eteint", "voyant éteint").ToUpper(System.Globalization.CultureInfo.GetCultureInfo("fr-FR")),
                Courant.TitreDuPied, "une case sans ligne : « voyant éteint » (cadre 108)");
            StringAssert.StartsWith("LA CHANCELLERIE", Courant.TitreDuPied);
            StringAssert.StartsWith("personne n’a encore rien vendu là-bas.", Courant.PhraseDuPied, "la phrase d'une ligne jamais ouverte");
            Courant.Toucher(13, "ash");
            StringAssert.EndsWith(MafiaCleanCity.I18n.Libelle.Gabarit("marche.titre.hors_du_tableau", "HORS DU TABLEAU"), Courant.TitreDuPied, "toute case ash : « HORS DU TABLEAU » (ruling A)");
            StringAssert.DoesNotContain("tient", Courant.PhraseDuPied, "la 2ᵉ phrase du cadre 151 est retirée (ash ne s'allume jamais)");
            Courant.Toucher(12, "crick");
            StringAssert.EndsWith(MarcheScreenController.MotDeBande("MODERATE").ToUpper(System.Globalization.CultureInfo.GetCultureInfo("fr-FR")),
                Courant.TitreDuPied, "une case servie : le mot de la bande SERVIE (cadre 107 : DÉPÔT-EST · RECOUPÉ)");
            StringAssert.StartsWith("DÉPÔT-EST", Courant.TitreDuPied);
            StringAssert.StartsWith("deux sources concordantes", Courant.PhraseDuPied, "la phrase de la bande MODERATE");
            StringAssert.DoesNotContain("On ne vous dira", Courant.PhraseDuPied, "le prix est dit (ruling 22/12)");
        }

        /// <summary>G14 — réserver la place du pied LIT toutes ses phrases ; seules celles que le joueur voit comptent comme replis.
        /// CONTRÔLE POSITIF : la même phrase, une fois le pied d'une case ash ouvert, est comptée.</summary>
        [UnityTest]
        public IEnumerator G14_MesurerLePied_NeCompteAucunRepli()
        {
            MafiaCleanCity.I18n.I18nCatalog.Oublier();
            MafiaCleanCity.I18n.Libelle.RemettreLesCompteurs();
            yield return Monter(() => (200, Corps((12, "crick", "MODERATE"))), e => ((RectTransform)e.transform).sizeDelta = new Vector2(1280f, 2276f));
            LayoutElement reserve = Racine().Find("Pied").GetComponent<LayoutElement>();
            Assert.IsNotNull(reserve, "anti-vacuité : la réserve a été mesurée");
            Assert.Greater(reserve.minHeight, 0f, "anti-vacuité : la réserve a une hauteur");
            CollectionAssert.Contains(MafiaCleanCity.I18n.Libelle.ClesEnRepli, "marche.phrase.bilan_lignes", "anti-vacuité : un repli AFFICHÉ est compté");
            CollectionAssert.DoesNotContain(MafiaCleanCity.I18n.Libelle.ClesEnRepli, "marche.phrase.case_ash", "une phrase seulement mesurée n'est pas un repli affiché");
            Courant.Toucher(13, "ash");
            CollectionAssert.Contains(MafiaCleanCity.I18n.Libelle.ClesEnRepli, "marche.phrase.case_ash", "CONTRÔLE POSITIF : affichée, elle est comptée");
        }

        [Test]
        public void G8_LaPhraseDuBas_ATrou_LesTroisBranches()
        {
            MafiaCleanCity.I18n.I18nCatalog.Oublier();
            string zero = MarcheScreenController.PhraseDuBasPour(0, 72), une = MarcheScreenController.PhraseDuBasPour(1, 72), trois = MarcheScreenController.PhraseDuBasPour(3, 72);
            StringAssert.StartsWith("Aucune ligne sur 72", zero);
            StringAssert.StartsWith("Une ligne sur 72", une);
            StringAssert.StartsWith("3 lignes sur 72", trois, "les nombres en chiffres (écart C ratifié)");
            StringAssert.Contains("personne n’a encore traité nulle part", zero);
            StringAssert.Contains("personne n’y a jamais traité", une);
            StringAssert.Contains("personne n’y a jamais traité", trois);
            Assert.IsFalse(trois.Contains("{"), "aucune accolade brute : les paramètres sont des entiers de chaîne");
        }

        // ═══ G9 / G10 — les prix ════════════════════════════════════════════════════════════════════════════════════════

        private GameObject Enfant(string nom) => Racine().Find(nom).gameObject;
        private string TexteDe(string chemin) => Racine().Find(chemin).GetComponent<TextMeshProUGUI>().text;

        /// <summary>La dernière ligne d'une cellule d'en-tête, balises de couleur retirées : le prix quand il y est.</summary>
        private string DerniereLigne(string substance) =>
            System.Text.RegularExpressions.Regex.Replace(TexteDe("EnTete/H_" + substance), "<[^>]+>", "").Split('\n').Last();

        [UnityTest]
        public IEnumerator G9_LEnTetePorteLesPrix_EtSansPricesAucunMontant()
        {
            yield return Monter(() => (200, CorpsTroisBandes()));
            Assert.AreEqual("25\u202F€", DerniereLigne("brindle"));
            Assert.AreEqual("75\u202F€", DerniereLigne("crick"));
            Assert.AreEqual("37,50\u202F€", DerniereLigne("hush"), "les centimes non nuls s'affichent");
            Assert.AreEqual("—", DerniereLigne("ash"), "ash ne se vend pas par un dealer");
            StringAssert.Contains("au gramme, au départ", TexteDe("EnTete/Quartier"));
            Nettoyer();
            yield return Monter(() => (200, Corps((12, "crick", "MODERATE"))));   // back antérieur : pas de `prices`
            Assert.AreEqual(MarcheScreenController.Etat.Partielle, Courant.EtatRendu, "l'écran n'est pas en erreur");
            Assert.IsEmpty(Racine().GetComponentsInChildren<TextMeshProUGUI>(false).Where(t => t.text.Contains("€")).Select(t => t.name).ToList(), "aucun « € »");
            Assert.AreEqual("quartier", TexteDe("EnTete/Quartier"), "ni « au gramme, au départ »");
            Assert.AreEqual(Noms.Count, NomsRendus().Length, "anti-vacuité");
            Assert.AreEqual("prismes", DerniereLigne("ash"), "ni « — » d'ash : l'en-tête s'arrête à la forme");
        }

        [UnityTest]
        public IEnumerator G10_LaLigneDePrixDuPied_Ferme_Dispersee_JamaisOuverte_Ash()
        {
            yield return Monter(() => (200, CorpsTroisBandes()));
            Courant.Toucher(12, "brindle");
            Assert.AreEqual("25\u202F€ le gramme", Courant.PrixDuPied);
            Courant.Toucher(3, "crick");
            Assert.AreEqual("entre 67,50\u202F€ et 82,50\u202F€ le gramme, selon le moment", Courant.PrixDuPied);
            Courant.Toucher(15, "hush");
            Assert.AreEqual("première vente\u00A0: 37,50\u202F€ le gramme", Courant.PrixDuPied);
            Courant.Toucher(13, "ash");
            Assert.IsFalse(Racine().Find("Pied/Prix").gameObject.activeSelf, "ash : la ligne de prix est inactive");
            Assert.IsNotEmpty(Courant.TitreDuPied, "cible inerte : le pied, lui, est ouvert");
            Nettoyer();
            yield return Monter(() => (200, Corps((12, "crick", "MODERATE"))));
            Courant.Toucher(15, "hush");
            Assert.IsFalse(Racine().Find("Pied/Prix").gameObject.activeSelf, "montant absent : la ligne de prix est inactive");
        }

        [UnityTest]
        public IEnumerator G10c_UneValeurServieSansUnDesDeuxTrous_LaisseParlerLeRepli()
        {
            const string attendu = "entre 67,50\u202F€ et 82,50\u202F€ le gramme, selon le moment";
            foreach (string amputee in new[] { "entre {min} le gramme", "jusqu’à {max} le gramme" })
            {
                MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string> { { "marche.pied.prix_mobile", amputee } });
                yield return Monter(() => (200, CorpsTroisBandes()));
                Courant.Toucher(3, "crick");
                Assert.AreEqual(attendu, Courant.PrixDuPied, "« " + amputee + " » : une borne manque, le repli porte les deux");
                Nettoyer();
            }
            // CONTRÔLE POSITIF : la valeur qui porte ses deux trous, elle, reprend la main
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string> { { "marche.pied.prix_mobile", "de {min} à {max}" } });
            yield return Monter(() => (200, CorpsTroisBandes()));
            Courant.Toucher(3, "crick");
            Assert.AreEqual("de 67,50\u202F€ à 82,50\u202F€", Courant.PrixDuPied);
        }

        [UnityTest]
        public IEnumerator G10b_LePiedPrendLaPlaceDesLegendes_RetoucherLaMemeCaseLeReferme()
        {
            yield return Monter(() => (200, CorpsTroisBandes()));
            System.Func<bool[]> vus = () => new[] { Enfant("LegendeJamaisOuverte").activeSelf, Enfant("LegendeHorsDuTableau").activeSelf, Enfant("PhraseDuBas").activeSelf, Enfant("Pied").activeSelf };
            bool[] ferme = { true, true, true, false }, ouvert = { false, false, false, true };
            CollectionAssert.AreEqual(ferme, vus());
            Courant.Toucher(12, "brindle");
            CollectionAssert.AreEqual(ouvert, vus(), "le pied prend la place : l'ardoise ne rétrécit pas sous le doigt");
            Courant.Toucher(3, "crick");
            CollectionAssert.AreEqual(ouvert, vus(), "une autre case change le pied sans le refermer");
            StringAssert.StartsWith("SARNES", Courant.TitreDuPied);
            Courant.Toucher(3, "crick");
            CollectionAssert.AreEqual(ferme, vus(), "retoucher la même case referme");
            Courant.Toucher(3, "crick");
            CollectionAssert.AreEqual(ouvert, vus(), "et la toucher à nouveau rouvre");
            yield return Courant.Charger();
            yield return null;
            CollectionAssert.AreEqual(ferme, vus(), "un nouveau rendu referme le pied");
            Assert.IsNull(Courant.CaseOuverte);
        }

        // ═══ G11 / G12 — la géométrie, SOUS LE VRAI SHELL (les insets du chrome décident de la hauteur libre) ════════════

        private static float Px(float css) => css * 1280f / 300f;

        /// <summary>G15 — la largeur arrive ou change APRÈS le rendu : la réserve du pied suit, et la mise en page l'applique.</summary>
        [UnityTest]
        public IEnumerator G15_LaLargeurChangeApresLeRendu_LaReserveDuPiedSuit()
        {
            yield return Monter(() => (200, CorpsTroisBandes()), e => ((RectTransform)e.transform).sizeDelta = new Vector2(0f, 2276f));
            LogAssert.ignoreFailingMessages = false;   // une erreur console au redimensionnement doit rougir
            var hote = (RectTransform)Courant.transform;
            Transform pied = Racine().Find("Pied");
            Assert.IsNull(pied.GetComponent<LayoutElement>(), "anti-vacuité : sans largeur au rendu, rien n'est réservé");

            hote.sizeDelta = new Vector2(1280f, 2276f);
            Canvas.ForceUpdateCanvases(); yield return null; Canvas.ForceUpdateCanvases();
            LayoutElement reserve = pied.GetComponent<LayoutElement>();
            Assert.IsNotNull(reserve, "la largeur arrivée, la place du pied est réservée");
            float large = reserve.minHeight;
            Assert.Greater(large, 0f);

            hote.sizeDelta = new Vector2(480f, 2276f);
            Canvas.ForceUpdateCanvases(); yield return null; Canvas.ForceUpdateCanvases();
            float etroit = reserve.minHeight;
            Assert.Greater(etroit, large, "plus étroit, les phrases passent à la ligne : la réserve grandit");
            var bas = (RectTransform)Racine().Find("PhraseDuBas");
            Assert.AreEqual(bas.GetComponent<LayoutElement>().preferredHeight, bas.rect.height, 0.5f, "la mise en page a appliqué la réserve recalculée");

            hote.sizeDelta = new Vector2(1280f, 2276f);
            Canvas.ForceUpdateCanvases(); yield return null; Canvas.ForceUpdateCanvases();
            Assert.AreEqual(large, reserve.minHeight, 0.5f, "la largeur rendue, la réserve aussi");
        }

        private IEnumerator MonterSousChrome(int largeur, int hauteur, List<DistrictDto> quartiers, string corps)
        {
            LogAssert.ignoreFailingMessages = true;   // le shell signe seul : aucune pile n'est visée
            urlAvant = MafiaCleanCity.Capture.Tests.CibleDuParcours.Appliquer("http://127.0.0.1:1");
            hautAvant = MafiaCleanCity.Shell.ShellChrome.TopInsetPx; basAvant = MafiaCleanCity.Shell.ShellChrome.BottomInsetPx;
            racinesAvant = new HashSet<GameObject>(AdresseDuBackPlayModeTests.Racines());
            shellGo = new GameObject("MarcheShell");
            shell = shellGo.AddComponent<MafiaCleanCity.Shell.AppShell>();
            yield return null;
            cible = new RenderTexture(largeur, hauteur, 24, RenderTextureFormat.ARGB32);
            camGo = new GameObject("MarcheCam");
            Camera cam = camGo.AddComponent<Camera>();
            cam.targetTexture = cible; cam.orthographic = true;
            Canvas canvas = shell.ShellCanvas;
            canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = cam; canvas.planeDistance = 10f;
            Canvas.ForceUpdateCanvases(); yield return null; Canvas.ForceUpdateCanvases(); yield return null;
            shell.RebatirChromePourResolutionCourante();   // AVANT le montage : la marge de l'écran est lue à sa construction
            Canvas.ForceUpdateCanvases(); yield return null;
            MarcheScreenController ecran = shell.MonterLocataireEnSurimpression<MarcheScreenController>();
            ecran.StopAllCoroutines();   // si le shell avait un jeton, son chargement réseau n'écrase pas les données injectées
            ecran.DistrictsPourTest = quartiers;
            ecran.ClientPourTest.ReponsePourTest = () => (200, corps);
            yield return ecran.Charger();
            yield return null; yield return null;
            Canvas.ForceUpdateCanvases();
            Courant = ecran;
            var c = (RectTransform)canvas.transform;
            Assert.AreEqual((float)hauteur / largeur, c.rect.height / c.rect.width, 0.01f, "anti-vacuité : le canvas est à la résolution demandée");
            Assert.Greater(MafiaCleanCity.Shell.ShellChrome.TopInsetPx, 0f, "anti-vacuité : sous le chrome, le bandeau mange le haut");
            Assert.Greater(MafiaCleanCity.Shell.ShellChrome.BottomInsetPx, 0f, "anti-vacuité : la barre d'onglets mange le bas");
        }

        private Transform RacineSousChrome() => shell.ContentSlot.Find("MarcheRoot");

        /// <summary>La hauteur rendue au-delà de la hauteur préférée d'une rangée fixe : le trou noir se voit DANS la rangée.</summary>
        private float Exces(string rangee)
        {
            var r = (RectTransform)RacineSousChrome().Find(rangee);
            return r.rect.height - LayoutUtility.GetPreferredHeight(r);
        }

        private int RangeesEntieresVisibles()
        {
            var vue = new Vector3[4]; var coins = new Vector3[4];
            ((RectTransform)RacineSousChrome().Find("Ardoise")).GetWorldCorners(vue);
            float tolerance = (vue[1].y - vue[0].y) * 0.001f;
            int n = 0;
            foreach (Transform r in RacineSousChrome().Find("Ardoise/Grille"))
            {
                ((RectTransform)r).GetWorldCorners(coins);
                if (coins[0].y >= vue[0].y - tolerance && coins[1].y <= vue[1].y + tolerance) n++;
            }
            return n;
        }

        [UnityTest, MafiaCleanCity.Tests.PhotoSansEntree]
        public IEnumerator G11_SousLeChrome_PasDeTrou_CasesDe35_CinqRangees([Values(1920, 2400)] int hauteur)
        {
            yield return MonterSousChrome(1080, hauteur, Quartiers(), CorpsTroisBandes());
            Assert.LessOrEqual(Exces("Compteurs"), Px(1f), "les compteurs ne prennent aucune part de la hauteur libre");
            Assert.LessOrEqual(Exces("EnTete"), Px(1f), "l'en-tête non plus");
            var cases = RacineSousChrome().GetComponentsInChildren<Button>(true).Where(b => b.name.StartsWith("C_")).ToList();
            Assert.AreEqual(72, cases.Count, "anti-vacuité");
            foreach (Button b in cases) Assert.GreaterOrEqual(((RectTransform)b.transform).rect.height, Px(35f) - 0.5f, b.transform.parent.name + "/" + b.name);
            if (hauteur == 1920) Assert.GreaterOrEqual(RangeesEntieresVisibles(), 5, "au moins cinq rangées entières visibles");
            // CONTRÔLE POSITIF : sans `flexibleHeight = 0`, chaque rangée reprend sa part du vide
            foreach (string n in new[] { "Compteurs", "EnTete" }) RacineSousChrome().Find(n).GetComponent<LayoutElement>().flexibleHeight = -1f;
            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)RacineSousChrome());
            Assert.Greater(Exces("Compteurs"), Px(1f), "CONTRÔLE POSITIF : le trou des compteurs est vu");
            Assert.Greater(Exces("EnTete"), Px(1f), "CONTRÔLE POSITIF : le trou de l'en-tête est vu");
        }

        private void AucunTexteTronque(string etat)
        {
            Canvas.ForceUpdateCanvases();
            var textes = RacineSousChrome().GetComponentsInChildren<TextMeshProUGUI>(false);
            Assert.Greater(textes.Length, 72, etat + " — anti-vacuité");
            Assert.IsEmpty(textes.Where(t => t.overflowMode != TextOverflowModes.Ellipsis).Select(t => t.name).ToList(),
                etat + " — tous gardent l'ellipse (sinon le drapeau de coupe ne se lève jamais)");
            Assert.IsEmpty(textes.Where(t => { t.ForceMeshUpdate(); return t.isTextTruncated; }).Select(t => t.name + " «" + t.text + "»").ToList(), etat + " — rien de coupé");
        }

        [UnityTest, MafiaCleanCity.Tests.PhotoSansEntree]
        public IEnumerator G12_RienDeTronque_PiedFermeEtOuvert([Values("fr", "en")] string langue)
        {
            MafiaCleanCity.I18n.I18nCatalog.Oublier();
            if (langue == "en") MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("en", MotsEn());
            try
            {
                yield return MonterSousChrome(1080, 1920, Quartiers(), CorpsTroisBandes());
                if (langue == "en") StringAssert.StartsWith("district", RacineSousChrome().Find("EnTete/Quartier").GetComponent<TextMeshProUGUI>().text, "anti-vacuité : l'écran est en anglais");
                foreach (string n in new[] { "LegendeJamaisOuverte", "LegendeHorsDuTableau", "PhraseDuBas" })
                    Assert.IsTrue(RacineSousChrome().Find(n).gameObject.activeInHierarchy, n + " — présent, pied fermé");
                AucunTexteTronque(langue + " pied fermé");
                foreach ((int d, string s) in new[] { (3, "crick"), (12, "brindle"), (1, "hush") })
                {
                    Courant.Toucher(d, s);
                    foreach (string n in new[] { "Titre", "Phrase", "Prix", "Legende" })
                        Assert.IsTrue(RacineSousChrome().Find("Pied/" + n).gameObject.activeInHierarchy, n + " — présent, pied ouvert sur " + s);
                    AucunTexteTronque(langue + " pied ouvert sur " + s);
                }
                if (langue != "fr") yield break;
                // CONTRÔLE POSITIF : un nom de quartier de 80 signes coupe le titre du pied, seul texte en ligne unique qui le porte
                DemonterLeShell();
                List<DistrictDto> longs = Quartiers();
                longs.First(q => q.id == 3).name = new string('M', 80);
                yield return MonterSousChrome(1080, 1920, longs, CorpsTroisBandes());
                Courant.Toucher(3, "crick");
                Canvas.ForceUpdateCanvases();
                var titre = RacineSousChrome().Find("Pied/Titre").GetComponent<TextMeshProUGUI>();
                titre.ForceMeshUpdate();
                Assert.IsTrue(titre.isTextTruncated, "CONTRÔLE POSITIF : la coupe est vue");
            }
            finally { MafiaCleanCity.I18n.I18nCatalog.Oublier(); }
        }

        private float HauteurDeLArdoise() => ((RectTransform)RacineSousChrome().Find("Ardoise")).rect.height;

        /// <summary>De combien le bas du pied passe sous la marge basse de `MarcheRoot` (≤ 0 : il n'y passe pas).</summary>
        private float DebordementDuPied()
        {
            var racine = (RectTransform)RacineSousChrome();
            var coins = new Vector3[4];
            ((RectTransform)racine.Find("Pied")).GetWorldCorners(coins);
            return racine.rect.yMin + racine.GetComponent<VerticalLayoutGroup>().padding.bottom - racine.InverseTransformPoint(coins[0]).y;
        }

        /// <summary>Ce que le CONTENU du pied réclame au-delà de sa hauteur rendue. Lu sur le groupe : `LayoutUtility` rendrait la valeur épinglée
        /// par la réserve, et le pied tiendrait toujours par construction.</summary>
        private float ManqueDuPied()
        {
            var p = (RectTransform)RacineSousChrome().Find("Pied");
            return p.GetComponent<VerticalLayoutGroup>().preferredHeight - p.rect.height;
        }

        private List<string> TextesCoupesDuPied() => RacineSousChrome().Find("Pied").GetComponentsInChildren<TextMeshProUGUI>(false)
            .Where(t => { t.ForceMeshUpdate(); return t.isTextTruncated; }).Select(t => t.name).ToList();

        [UnityTest, MafiaCleanCity.Tests.PhotoSansEntree]
        public IEnumerator G13_LArdoiseNeChangePasDeHauteurQuandLePiedSOuvre([Values("fr", "en")] string langue, [Values(1920, 2400)] int hauteur)
        {
            MafiaCleanCity.I18n.I18nCatalog.Oublier();
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest(langue, langue == "fr" ? MotsFr() : MotsEn());
            try
            {
                yield return MonterSousChrome(1080, hauteur, Quartiers(), CorpsTroisBandes());
                float ferme = HauteurDeLArdoise();
                Assert.Greater(ferme, Px(35f), "anti-vacuité : l'ardoise a une hauteur");
                // LOW dispersée, MODERATE, HIGH, jamais ouverte, ash
                foreach ((int d, string s) in new[] { (3, "crick"), (12, "brindle"), (1, "hush"), (15, "hush"), (13, "ash") })
                {
                    Courant.Toucher(d, s);
                    Canvas.ForceUpdateCanvases(); yield return null; Canvas.ForceUpdateCanvases();
                    Assert.IsTrue(RacineSousChrome().Find("Pied").gameObject.activeInHierarchy, "anti-vacuité : le pied est ouvert sur " + d + "/" + s);
                    Assert.AreEqual(ferme, HauteurDeLArdoise(), Px(1f), "l'ardoise ne bouge pas sous le pied de " + d + "/" + s);
                    Assert.LessOrEqual(DebordementDuPied(), Px(1f), "le pied de " + d + "/" + s + " reste au-dessus de la marge basse");
                    Assert.LessOrEqual(ManqueDuPied(), Px(1f), "la réserve contient le pied de " + d + "/" + s);
                    Assert.IsEmpty(TextesCoupesDuPied(), "aucun texte coupé dans le pied de " + d + "/" + s);
                }
                // CONTRÔLE POSITIF : une réserve trop courte (le pied épinglé à la moitié) est vue ; le pied ouvert est celui d'ash
                LayoutElement tenu = RacineSousChrome().Find("Pied").GetComponent<LayoutElement>();
                float reserve = tenu.minHeight;
                tenu.minHeight = reserve / 2f; tenu.preferredHeight = reserve / 2f;
                Canvas.ForceUpdateCanvases(); yield return null; Canvas.ForceUpdateCanvases();
                Assert.Greater(ManqueDuPied(), Px(1f), "CONTRÔLE POSITIF : le contenu ne tient plus dans la moitié de la réserve");
                tenu.minHeight = reserve; tenu.preferredHeight = reserve;
                // CONTRÔLE POSITIF : sans la réserve, le bloc du bas et le pied n'ont pas la même hauteur, l'ardoise bouge
                foreach (string n in new[] { "Pied", "PhraseDuBas" })
                {
                    LayoutElement le = RacineSousChrome().Find(n).GetComponent<LayoutElement>();
                    le.minHeight = -1f; le.preferredHeight = -1f;
                }
                Courant.Toucher(13, "ash");   // referme
                Canvas.ForceUpdateCanvases(); yield return null; Canvas.ForceUpdateCanvases();
                float sansReserve = HauteurDeLArdoise();
                Courant.Toucher(15, "hush");
                Canvas.ForceUpdateCanvases(); yield return null; Canvas.ForceUpdateCanvases();
                Assert.Greater(Mathf.Abs(sansReserve - HauteurDeLArdoise()), Px(1f), "CONTRÔLE POSITIF : la réserve retirée, l'ardoise change de hauteur");
            }
            finally { MafiaCleanCity.I18n.I18nCatalog.Oublier(); }
        }

        /// <summary>Les valeurs FR de ㉑, recopiées de `string_table.ts` @2ef113bb (V15) : la pile de dev sert encore les précédentes.</summary>
        internal static Dictionary<string, string> MotsFr() => new Dictionary<string, string>
        {
            { "marche.colonne.au_gramme_au_depart", "au gramme, au départ" },
            { "marche.colonne.quartier", "quartier" },
            { "marche.compteur.lignes_connues", "lignes connues" },
            { "marche.compteur.quartiers_noirs", "quartiers noirs" },
            { "marche.compteur.sures", "sûres" },
            { "marche.confiance.oui_dire", "ouï-dire" },
            { "marche.confiance.recoupe", "recoupé" },
            { "marche.confiance.sur", "sûr" },
            { "marche.etat.chargement", "On interroge le tableau…" },
            { "marche.etat.echec", "Le tableau ne répond pas." },
            { "marche.forme.briques", "briques" },
            { "marche.forme.cristaux", "cristaux" },
            { "marche.forme.plaque", "plaque" },
            { "marche.forme.prismes", "prismes" },
            { "marche.legende.hors_du_tableau", "— ne se vend pas par un dealer" },
            { "marche.legende.jamais_ouverte", "· personne n’y a encore vendu" },
            { "marche.origine.extrait_de_racine", "extrait de racine" },
            { "marche.origine.herbe_des_friches", "herbe des friches" },
            { "marche.origine.lys_de_verre", "lys de verre" },
            { "marche.origine.resine_de_lull", "résine de lull" },
            { "marche.phrase.bande_high", "plusieurs sources se tiennent\u00A0: la ligne est sûre." },
            { "marche.phrase.bande_low", "une seule source, jamais recoupée\u00A0: un bruit de comptoir. Le prix y change d’une vente à l’autre." },
            { "marche.phrase.bande_moderate", "deux sources concordantes\u00A0: ni une rumeur, ni une certitude." },
            { "marche.phrase.bilan_lignes", "{n, plural, =0 {Aucune ligne sur {total}\u00A0: personne n’a encore traité nulle part.} one {Une ligne sur {total}. Le reste, personne n’y a jamais traité.} other {# lignes sur {total}. Le reste, personne n’y a jamais traité.}}" },
            { "marche.phrase.case_ash", "la poudre grise ne se vend pas à un dealer\u00A0: elle se place, au rendez-vous, chez ceux du Verre." },
            { "marche.phrase.case_sans_ligne", "personne n’a encore rien vendu là-bas. Ce n’est pas une ligne à zéro\u00A0: c’est une ligne jamais ouverte. Elle s’allumera le jour où un dealer y vendra." },
            { "marche.pied.premiere_vente", "première vente\u00A0: {prix} le gramme" },
            { "marche.pied.prix_ferme", "{prix} le gramme" },
            { "marche.pied.prix_mobile", "entre {min} et {max} le gramme, selon le moment" },
            { "marche.sous_titre.tableau_du_verge_d_or", "tableau du Verge d’Or" },
            { "marche.substance.ash", "ash" },
            { "marche.substance.brindle", "brindle" },
            { "marche.substance.crick", "crick" },
            { "marche.substance.hush", "hush" },
            { "marche.titre.hors_du_tableau", "HORS DU TABLEAU" },
            { "marche.titre.le_marche", "LE MARCHÉ" },
            { "marche.titre.voyant_eteint", "voyant éteint" }
        };

        /// <summary>Les valeurs EN de ㉑, recopiées de `string_table.ts` @2ef113bb (V15).</summary>
        internal static Dictionary<string, string> MotsEn() => new Dictionary<string, string>
        {
            { "marche.colonne.au_gramme_au_depart", "per gram, to start" },
            { "marche.colonne.quartier", "district" },
            { "marche.compteur.lignes_connues", "known lines" },
            { "marche.compteur.quartiers_noirs", "dark districts" },
            { "marche.compteur.sures", "solid" },
            { "marche.confiance.oui_dire", "hearsay" },
            { "marche.confiance.recoupe", "cross-checked" },
            { "marche.confiance.sur", "solid" },
            { "marche.etat.chargement", "Checking the board…" },
            { "marche.etat.echec", "The board isn’t answering." },
            { "marche.forme.briques", "bricks" },
            { "marche.forme.cristaux", "crystals" },
            { "marche.forme.plaque", "slab" },
            { "marche.forme.prismes", "prisms" },
            { "marche.legende.hors_du_tableau", "— not sold through a dealer" },
            { "marche.legende.jamais_ouverte", "· nobody has sold there yet" },
            { "marche.origine.extrait_de_racine", "root extract" },
            { "marche.origine.herbe_des_friches", "wasteland weed" },
            { "marche.origine.lys_de_verre", "glass lily" },
            { "marche.origine.resine_de_lull", "lull resin" },
            { "marche.phrase.bande_high", "several sources hold together: the line is solid." },
            { "marche.phrase.bande_low", "a single source, never cross-checked: bar talk. The price there shifts from one sale to the next." },
            { "marche.phrase.bande_moderate", "two sources agree: not a rumour, not a certainty." },
            { "marche.phrase.bilan_lignes", "{n, plural, =0 {No lines out of {total}: nobody has dealt anywhere yet.} one {One line out of {total}. The rest, nobody has ever dealt there.} other {# lines out of {total}. The rest, nobody has ever dealt there.}}" },
            { "marche.phrase.case_ash", "the grey powder isn’t sold through a dealer: it’s placed, at the meeting, with the Glass people." },
            { "marche.phrase.case_sans_ligne", "nobody has sold anything there yet. It isn’t a line at zero: it’s a line never opened. It will light up the day a dealer sells there." },
            { "marche.pied.premiere_vente", "first sale: {prix} per gram" },
            { "marche.pied.prix_ferme", "{prix} per gram" },
            { "marche.pied.prix_mobile", "between {min} and {max} per gram, depending on the moment" },
            { "marche.sous_titre.tableau_du_verge_d_or", "the Verge d’Or board" },
            { "marche.substance.ash", "ash" },
            { "marche.substance.brindle", "brindle" },
            { "marche.substance.crick", "crick" },
            { "marche.substance.hush", "hush" },
            { "marche.titre.hors_du_tableau", "OFF THE BOARD" },
            { "marche.titre.le_marche", "THE MARKET" },
            { "marche.titre.voyant_eteint", "light off" }
        };

        // ═══ GP — le retour d'appui des cases de ㉑ (design retour d'appui v5 §4 ; ordre f2 du 12/11) ═══════════════
        // Le site `Case` (ramené au guichet `Retour.NouveauBouton`, GS1, intégration du 12/11). ÉCRIT SANS ÊTRE JOUÉ : seule la compilation est prouvée.
        // Catégorie `RetourAppui` EN PLUS d'`EcranMarche` : la couverture des sites est CUMULÉE sur le run de GP. Le relevé porte sur UNE rangée
        // (Dépôt-Est, en tête puisqu'une ligne y est servie : une case allumée, deux éteintes, la case `ash` hors du tableau) : les 72 cases naissent du
        // même site, 4 le couvrent.
        // ⚠️ MESURÉ au créneau du 12/11 (runs 1 et 3) : sur le banc nu des gardes G* (`BancMarche`, un Canvas de 100 × 100), les cases ont une
        // largeur NULLE (rect 0 × 46,93) ⇒ aucun prédicat de `Retour` ne peut les retenir (« 0 attachement ») : un rouge du BANC, pas de l'écran.
        // GP relève donc l'écran monté comme le shell le monte : un hôte SANS Canvas parent, l'écran résout son propre Canvas racine.
        [UnityTest, Category("RetourAppui")]
        public IEnumerator GP_Marche_UneRangee_CaseAllumee_CasesEteintes()
        {
            var racinesAvant = new HashSet<GameObject>(AdresseDuBackPlayModeTests.Racines());
            MafiaCleanCity.Mouvements.RegieMouvement.Oublier();
            MafiaCleanCity.Mouvements.Regie regie = MafiaCleanCity.Mouvements.RegieMouvement.PourTest();   // AVANT le montage
            try
            {
                LogAssert.ignoreFailingMessages = true;   // comme `Monter` : rien d'attendu au journal
                var hote = new GameObject("MarcheHoteGp", typeof(RectTransform));
                var ecran = hote.AddComponent<MarcheScreenController>();
                ecran.DistrictsPourTest = Quartiers();
                ecran.ClientPourTest.ReponsePourTest = () => (200, Corps((12, "crick", "HIGH")));
                yield return ecran.Charger();
                yield return null;
                Assert.AreEqual(72, ecran.CasesRendues, "précondition GP : la grille porte ses 72 cases");
                Transform racine = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None).First(t => t.name == "MarcheRoot");
                Transform rangee = racine.GetComponentsInChildren<Transform>(false).First(t => t.name == "R_12");
                Canvas canvas = racine.GetComponentInParent<Canvas>();
                Assert.IsNotNull(canvas, "précondition GP : l'écran a résolu un Canvas racine");
                canvas = canvas.rootCanvas;
                Button[] cases = rangee.GetComponentsInChildren<Button>(true);
                // ANTI-VACUITÉ de la géométrie (la cause du rouge du 12/11) : une case sans largeur ne peut porter aucun retour d'appui
                foreach (Button b in cases)
                {
                    Rect r = ((RectTransform)b.transform).rect;
                    Assert.Greater(r.width * r.height, 12f, "précondition GP : la case " + b.name + " a une aire (" + r.width + " × " + r.height + ")");
                }
                List<LigneGp> lignes = RetourGpReleve.Relever("Marche", "rangée Dépôt-Est", rangee.gameObject, canvas, regie, 1080, 1920);
                Assert.AreEqual(cases.Length, lignes.Count, "Marche — chaque case de la rangée est relevée");
                ChaineDApproGestesPlayModeTests.VerdictGp("Marche/rangée Dépôt-Est", lignes);
                ChaineDApproGestesPlayModeTests.SiteCouvert(lignes, "Case", "Marche/rangée Dépôt-Est");
            }
            finally
            {
                MafiaCleanCity.Mouvements.RegieMouvement.Oublier();   // la régie est un global statique : rendue même si le test a rougi
                foreach (GameObject g in AdresseDuBackPlayModeTests.Racines().Where(g => g != null && !racinesAvant.Contains(g)).ToList())
                    Object.DestroyImmediate(g);   // l'hôte, le Canvas et l'EventSystem créés par l'écran nu
            }
        }
    }
}
