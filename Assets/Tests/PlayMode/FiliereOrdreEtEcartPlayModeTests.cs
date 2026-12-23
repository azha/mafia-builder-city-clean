using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using MafiaCleanCity.Operational;
using MafiaCleanCity.Tests;   // SeederSupport
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Operational.Tests
{
    /// <summary>㊵ porte la filière (ruling de f2 du 2026-09-23, reco (a) de l'atelier `25-donnees-servies-4-11-12-40-7.md` §1 :
    /// l'onglet Filière monte ㊵ ; ⑪ et ⑫ sortent du chemin joueur). Ses DEUX conditions, gardées ici :
    /// (1) l'ORDRE des étapes vient de `stage_index` (la liste des nœuds) — personne ne le lisait ;
    /// (2) `deviation_active` est LU (seul ⑪ le lisait) : compteur « ÉCARTS », étiquette « écart », panneau du cadre 138.
    /// Catégorie propre, SANS la paire (le compte est celui du seeder) : elle entrera au filtre après un run vert.</summary>
    [Category("EcranFiliere")]
    public class FiliereOrdreEtEcartPlayModeTests
    {
        private GameObject hostGo;

        [TearDown]
        public void TearDown()
        {
            MafiaCleanCity.I18n.I18nCatalog.Oublier();
            GameObject reste = GameObject.Find("FiliereRoot");
            while (reste != null) { Object.DestroyImmediate(reste); reste = GameObject.Find("FiliereRoot"); }
            if (hostGo != null) Object.DestroyImmediate(hostGo);
            hostGo = null;
        }

        private FiliereScreenController MonterEcran()
        {
            hostGo = new GameObject("FiliereScreen", typeof(RectTransform));
            return hostGo.AddComponent<FiliereScreenController>();
        }

        private static LaunderingStageDto Etape(string node, string bande, bool terminal = false) =>
            new LaunderingStageDto { node = node, cleanliness_band = bande, terminal = terminal, has_cash = false };

        private static LaunderingNodeRefDto Noeud(string node, int rang) =>
            new LaunderingNodeRefDto { node = node, stage_index = rang };

        private static bool PorteLEtiquetteEcart(int rang)
        {
            GameObject racine = GameObject.Find("FiliereRoot");
            Assert.IsNotNull(racine, "FiliereRoot introuvable");
            Transform etape = racine.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "Etape" + rang);
            Assert.IsNotNull(etape, $"Etape{rang} introuvable");
            return etape.Find("Ecart") != null;
        }

        /// <summary>⛔ GARDE DE VALEUR SUR UN CORPS RÉEL — le compte semé (`seed_operational_demo.mjs`, sans la paire) : l'ordre
        /// affiché == l'ordre de `stage_index` lu dans la liste servie ; l'écart de la TÊTE est lu (la route ne sert qu'elle) ; le
        /// compteur « ÉCARTS » == son `deviation_active` ; l'étiquette « écart » sur la tête seule, et seulement si elle s'écarte.
        /// Anti-vacuité : au moins 2 étapes (sinon l'ordre ne prouve rien).</summary>
        [UnityTest]
        public IEnumerator Reel_OrdreAffiche_EstCeluiDeStageIndex_EtLesEcartsSontLus()
        {
            string json = SeederSupport.RunSeeder("Tools/seed_operational_demo.mjs", "=== OPERATIONAL DEMO SEEDED ===");
            string email = SeederSupport.ExtractString(json, "email"), mdp = SeederSupport.ExtractString(json, "password");
            Assert.IsFalse(string.IsNullOrEmpty(email) || string.IsNullOrEmpty(mdp), "identité du compte semé lue dans le manifeste");

            var auth = new MafiaCleanCity.CityMap.AuthClient { BaseUrl = MafiaCleanCity.AdresseDuBack.Url };
            string token = null, err = null;
            yield return auth.SignIn(email, mdp, t => token = t, e => err = e);
            Assert.IsNull(err, $"connexion au compte semé échouée : {err}");

            var ecran = MonterEcran();
            ecran.SetToken(token);
            yield return null;
            yield return ecran.Charger();
            yield return null;

            Assert.IsNull(ecran.DerniereErreur, $"route en échec ({ecran.DernierCodeErreur} — {ecran.DerniereErreur})");
            Assert.IsNotNull(ecran.DerniereListe, "la liste des nœuds (porteuse de stage_index) a été lue");
            Assert.IsNotNull(ecran.DernierChargement, "le pipeline a été lu");
            Assert.GreaterOrEqual(ecran.OrdreAffiche.Count, 2, "anti-vacuité : au moins 2 étapes rendues");
            Assert.IsTrue(ecran.OrdreParStageIndex, "chaque étape du pipeline a son stage_index dans la liste servie");

            var rangs = ecran.DerniereListe.nodes.Where(n => n != null).ToDictionary(n => n.node, n => n.stage_index);
            List<string> attendu = ecran.DernierChargement.stages.Select(e => e.node).OrderBy(n => rangs[n]).ToList();
            CollectionAssert.AreEqual(attendu, ecran.OrdreAffiche.ToList(), "l'ordre affiché est celui de stage_index");
            for (int i = 1; i < ecran.OrdreAffiche.Count; i++)
                Assert.Less(rangs[ecran.OrdreAffiche[i - 1]], rangs[ecran.OrdreAffiche[i]],
                    $"stage_index croît le long de l'écran (étapes {i} et {i + 1})");

            // ⚠️ La route du nœud ne sert que la TÊTE (mesuré le 23/09 : 404 « not a player-owned Stage-1 laundering node » sur
            //    les autres) : le drapeau est celui de la filière, lu UNE fois, sur la tête (1ʳᵉ étape affichée).
            string tete = ecran.OrdreAffiche[0];
            Assert.IsTrue(ecran.EcartsParNoeud.ContainsKey(tete), $"l'écart de la tête {tete} a été LU (GET …/laundering/{{node}})");
            Assert.AreEqual(1, ecran.EcartsParNoeud.Count, "une seule lecture : la tête");
            int vrais = ecran.EcartsParNoeud[tete] ? 1 : 0;
            Assert.AreEqual(vrais, ecran.EcartsAffiches, "le compteur « ÉCARTS » == deviation_active de la tête (0 ou 1)");
            for (int i = 0; i < ecran.OrdreAffiche.Count; i++)
                Assert.AreEqual(i == 0 && vrais == 1, PorteLEtiquetteEcart(i + 1),
                    $"étape {i + 1} : l'étiquette « écart » n'est portée que par la tête, et seulement si elle s'écarte");
            Debug.Log($"[FILIERE] corps réel : {ecran.OrdreAffiche.Count} étapes, ordre par stage_index, {vrais} écart(s)");
        }

        /// <summary>État FABRIQUÉ : le serveur rend les étapes DANS LE DÉSORDRE, la liste dit l'ordre ; une étape s'écarte. L'écran
        /// trie par `stage_index`, compte 1 écart, étiquette cette étape seule et pose le panneau du cadre 138.</summary>
        private static string Compteur(int i, string champ) =>
            GameObject.Find("FiliereRoot").transform.Find("Compteurs/Compteur" + i + "/" + champ).GetComponent<TMPro.TextMeshProUGUI>().text;

        /// <summary>O13 F1 — les trois compteurs nomment des étapes, accordés au nombre affiché ; la chaîne vide n'a pas de compteurs,
        /// la chaîne servie ensuite les retrouve.</summary>
        [Test]
        public void F1_LesCompteurs_NommentDesEtapes_EtSeTaisentSurUneChaineVide()
        {
            var ecran = MonterEcran();
            var dto = new LaunderingPipelineDto { stages = new[] {
                Etape("n1", "DIRTY"), Etape("n2", "PARTIAL"), Etape("n3", "PARTIAL"), Etape("n4", "CLEAN", terminal: true) } };
            ecran.RendrePourTest(dto);
            Assert.AreEqual("04", Compteur(0, "Nombre")); Assert.AreEqual("étapes", Compteur(0, "Libelle"));
            Assert.AreEqual("01", Compteur(1, "Nombre")); Assert.AreEqual("étape propre", Compteur(1, "Libelle"));
            Assert.AreEqual("00", Compteur(2, "Nombre")); Assert.AreEqual("étape en écart", Compteur(2, "Libelle"));

            Transform bande = GameObject.Find("FiliereRoot").transform.Find("Compteurs");
            ecran.RendrePourTest(new LaunderingPipelineDto { stages = new LaunderingStageDto[0] });
            Assert.IsFalse(bande.gameObject.activeSelf, "chaîne vide : pas de compteurs");
            ecran.RendrePourTest(dto);
            Assert.IsTrue(bande.gameObject.activeSelf, "la chaîne servie les rallume");
        }

        /// <summary>O13 F2 — à la taille de la vue de jeu (aucun canvas dimensionné ici), les libellés les plus longs tiennent sur une ligne dans leur tiers (FR en repli, EN écrit ici).</summary>
        [UnityTest]
        public IEnumerator F2_LesLibellesLesPlusLongs_TiennentSurUneLigne()
        {
            var ecran = MonterEcran();
            var dto = new LaunderingPipelineDto { stages = new[] { Etape("n1", "DIRTY"), Etape("n2", "CLEAN", terminal: true) } };
            ecran.RendrePourTest(dto, null, new Dictionary<string, bool> { { "n1", true }, { "n2", true } });
            yield return null;
            string[][] langues = { new[] { "étapes", "étapes propres", "étapes en écart" }, new[] { "stages", "clean stages", "stages off profile" } };
            foreach (string[] libelles in langues)
                for (int i = 0; i < 3; i++)
                {
                    var t = GameObject.Find("FiliereRoot").transform.Find("Compteurs/Compteur" + i + "/Libelle").GetComponent<TMPro.TextMeshProUGUI>();
                    t.text = libelles[i];
                    Canvas.ForceUpdateCanvases();
                    t.ForceMeshUpdate();
                    Assert.AreEqual(1, t.textInfo.lineCount, $"« {libelles[i]} » tient sur une ligne");
                    Assert.LessOrEqual(t.preferredWidth, ((RectTransform)t.transform.parent).rect.width + 0.5f, $"« {libelles[i]} » tient dans son tiers");
                }
        }

        [Test]
        public void Fabrique_OrdreDuServeurMelange_TrieParStageIndex_UnEcartEtiquete()
        {
            var ecran = MonterEcran();
            var dto = new LaunderingPipelineDto { stages = new[] {
                Etape("n3", "CLEAN"), Etape("n1", "DIRTY"), Etape("n4", "CLEAN", terminal: true), Etape("n2", "PARTIAL") } };
            var liste = new LaunderingNodesDto { nodes = new[] { Noeud("n1", 1), Noeud("n2", 2), Noeud("n3", 3), Noeud("n4", 4) } };
            ecran.RendrePourTest(dto, liste, new Dictionary<string, bool> { { "n1", false }, { "n2", false }, { "n3", true }, { "n4", false } });

            Assert.IsTrue(ecran.OrdreParStageIndex);
            CollectionAssert.AreEqual(new[] { "n1", "n2", "n3", "n4" }, ecran.OrdreAffiche.ToList(), "trié par stage_index");
            Assert.AreEqual(1, ecran.EcartsAffiches, "un seul nœud s'écarte ; les étapes sales ne sont PAS des écarts");
            Assert.IsFalse(PorteLEtiquetteEcart(1)); Assert.IsFalse(PorteLEtiquetteEcart(2));
            Assert.IsTrue(PorteLEtiquetteEcart(3), "l'étape n3 (3ᵉ affichée) porte « écart »");
            Assert.IsFalse(PorteLEtiquetteEcart(4));
            var textes = GameObject.Find("FiliereRoot").GetComponentsInChildren<TMPro.TMP_Text>(true).Select(t => t.text).ToList();
            Assert.IsTrue(textes.Any(t => t == "La filière s’écarte de son profil"), "le panneau du cadre 138 est posé");

            // La référence 137-141 est une CHAÎNE de cuves, pas quatre cartes de texte : chaque bande servie produit une jauge
            // qualitative distincte et les quatre étapes sont reliées par exactement trois tuyaux.
            GameObject racine = GameObject.Find("FiliereRoot");
            Transform[] tous = racine.GetComponentsInChildren<Transform>(true);
            Assert.AreEqual(4, tous.Count(t => t.name == "Cuve"), "une cuve par étape");
            Assert.AreEqual(3, tous.Count(t => t.name.StartsWith("Connecteur")), "N étapes ⇒ N−1 connecteurs");
            int[] niveauxAttendus = { 1, 2, 4, 4 };
            for (int i = 1; i <= 4; i++)
            {
                Transform etape = tous.First(t => t.name == "Etape" + i);
                Transform niveau = etape.Find("Cuve/Niveau");
                Assert.IsNotNull(niveau, $"Etape{i} porte le niveau de sa cuve");
                Assert.AreEqual(niveauxAttendus[i - 1], niveau.GetComponent<UnityEngine.UI.LayoutElement>().flexibleHeight, 0.001f,
                    $"Etape{i} : la bande qualitative porte son cran, sans scalaire brut — la cuve se remplit par le BAS (`.cuve u`)");
                Assert.IsNotNull(etape.Find("Cerne"), $"Etape{i} est une plaque cernée (`.et6`, bord 1 px)");
            }
            Assert.AreEqual((Color32)MafiaCleanCity.Theme.DesignTokens.Current.accentWarning,
                (Color32)tous.First(t => t.name == "Etape3").Find("Cerne/Haut").GetComponent<UnityEngine.UI.Image>().color,
                "l'étape qui s'écarte est cernée d'orange (`.et6.alerte`)");
            Assert.IsFalse(racine.transform.Find("Chaine/Rien").gameObject.activeSelf, "des étapes servies : la phrase de la chaîne vide se tait");

            Transform compteurs = tous.First(t => t.name == "Compteurs");
            for (int i = 0; i < 3; i++)
            {
                UnityEngine.UI.LayoutElement largeur = compteurs.Find("Compteur" + i).GetComponent<UnityEngine.UI.LayoutElement>();
                Assert.AreEqual(0f, largeur.preferredWidth, 0.001f, $"Compteur{i} n'hérite pas de la largeur de son libellé");
                Assert.AreEqual(1f, largeur.flexibleWidth, 0.001f, $"Compteur{i} prend exactement un tiers disponible");
            }
            string comptePropres = compteurs.Find("Compteur1/Nombre").GetComponent<TMPro.TextMeshProUGUI>().text;
            // ㊵ B1 (f2 08/10) : le back ne sert aucun compte ⇒ la forme des cadres 142/143/145, « PROPRES » sans dénominateur ;
            // n3 et n4 sont servies CLEAN ⇒ 02.
            Assert.AreEqual("02", comptePropres, "les étapes de bande CLEAN sont comptées, sans dénominateur");
            TMPro.TextMeshProUGUI libellePropres = compteurs.Find("Compteur1/Libelle").GetComponent<TMPro.TextMeshProUGUI>();
            Assert.AreEqual("étapes propres", libellePropres.text);
            Assert.IsTrue((libellePropres.fontStyle & TMPro.FontStyles.UpperCase) != 0, "`.fen>span` est en capitales : la valeur servie « propres » aussi");
            // Le décor de scène (CLIENT-2, 08/10) : l'enseigne est HABILLÉE par sa recette mesurée — le filet or qui la ferme est
            // désormais son côté BAS (2 px CSS, laiton) —, compteurs et panneau portent leur filet `.fen`/`.pann` (1 px #2a3648)
            // à la place de l'ancien liseré (Outline). On asserte l'EFFET posé : la couleur et l'épaisseur des côtés.
            Transform enseigne = tous.First(t => t.name == "Enseigne");
            UnityEngine.UI.Image basOr = enseigne.Find("Filets/Bas")?.GetComponent<UnityEngine.UI.Image>();
            Assert.IsNotNull(basOr, "le filet or ferme l'enseigne (Enseigne/Filets/Bas)");
            Assert.AreEqual((Color32)MafiaCleanCity.Theme.DesignTokens.Current.hudHairlineGold, (Color32)basOr.color, "le filet bas de l'enseigne est laiton");
            Assert.AreEqual(MafiaCleanCity.Shell.EchelleMaquette.PxTrait(2f, (RectTransform)racine.transform, MafiaCleanCity.Shell.EchelleMaquette.LargeurEcransBrennar6),
                basOr.rectTransform.rect.height, 1.01f, "le filet bas mesure 2 px CSS à l'échelle de l'écran (PxTrait)");
            Assert.IsNotNull(enseigne.Find("Plaque"), "l'enseigne repose sur sa plaque 178° (`.enseigne` background)");
            Color32 bordMesure = (Color32)MafiaCleanCity.Shell.DecorsDeScene.Filets.Filiere.Fen[0].Couleur.Resoudre();
            foreach (string bloc in new[] { "Compteurs/Compteur0", "Compteurs/Compteur1", "Compteurs/Compteur2", "Panneau" })
            {
                Transform b = racine.transform.Find(bloc);
                foreach (string cote in new[] { "Haut", "Droite", "Bas", "Gauche" })
                {
                    UnityEngine.UI.Image img = b.Find("Filets/" + cote)?.GetComponent<UnityEngine.UI.Image>();
                    Assert.IsNotNull(img, $"{bloc} porte son filet {cote} (`.fen`/`.pann`, mesuré)");
                    Assert.AreEqual(bordMesure, (Color32)img.color, $"{bloc}/{cote} : la couleur mesurée #2a3648");
                    Assert.Greater(Mathf.Min(img.rectTransform.rect.width, img.rectTransform.rect.height), 0.5f, $"{bloc}/{cote} : un trait d'épaisseur non nulle");
                }
            }
            Assert.AreEqual(0, racine.GetComponentsInChildren<UnityEngine.UI.Outline>(true).Length,
                "plus aucun liseré Outline : les étapes sont CERNÉES (A2 du 07/10), les blocs FILETÉS (décor de scène)");
        }

        /// <summary>㊵ A2 + A3 du juge groupé du 07/10 (`Tools/juge-visuel/screen_c2/r-groupe-2026-10-07/rapport.md`) — État FABRIQUÉ :
        /// aucune étape, aucune planque. (1) La BOÎTE DE LA CHAÎNE garde sa place (`.elast`, `flex:1`) : elle prend ce que la pile
        /// laisse — mesuré, pas seulement réglé — et porte son cerne ; (2) elle y CENTRE une phrase en italique (`.rien`, cadres 140-141),
        /// pas une plaque ni des « maillons » ; (3) l'ordre de la pile est celui de la maquette : enseigne, compteurs, chaîne, panneau,
        /// PIED (le geste, dernier) ; sans planque, le pied est vide et éteint (le geste est ABSENT, jamais éteint).</summary>
        [UnityTest]
        public IEnumerator Fabrique_ChaineVide_LaBoiteGardeSaPlace_LaPhraseEstCentree_LePiedEstDernier()
        {
            var ecran = MonterEcran();
            ecran.RendrePourTest(new LaunderingPipelineDto { stages = new LaunderingStageDto[0] });
            yield return null;
            yield return null;
            GameObject racine = GameObject.Find("FiliereRoot");
            Assert.IsNotNull(racine, "FiliereRoot introuvable");
            Transform r = racine.transform;

            int ens = r.Find("Enseigne").GetSiblingIndex(), cpt = r.Find("Compteurs").GetSiblingIndex(),
                ch = r.Find("Chaine").GetSiblingIndex(), pan = r.Find("Panneau").GetSiblingIndex(), pied = r.Find("Pied").GetSiblingIndex();
            Assert.IsTrue(ens < cpt && cpt < ch && ch < pan && pan < pied,
                $"l'ordre de la maquette : enseigne {ens} < compteurs {cpt} < chaîne {ch} < panneau {pan} < pied {pied}");
            Assert.IsFalse(r.Find("Pied").gameObject.activeSelf, "sans planque, aucun geste : le pied est éteint");

            Transform chaine = r.Find("Chaine");
            Assert.AreEqual(1f, chaine.GetComponent<UnityEngine.UI.LayoutElement>().flexibleHeight, 0.001f, "`.elast { flex:1 }`");
            Assert.IsNotNull(chaine.Find("Cerne"), "la boîte est cernée (1 px `#2a3648`)");
            // EFFET, pas réglage : la boîte occupe une vraie part de l'écran (maquette : 36,6 % ; avant : 3,0 %).
            float hRacine = ((RectTransform)r).rect.height, hChaine = ((RectTransform)chaine).rect.height;
            Assert.Greater(hRacine, 400f, $"anti-vacuité : la racine a une hauteur ({hRacine:F0})");
            Assert.Greater(hChaine / hRacine, 0.20f, $"la boîte de la chaîne tient {hChaine / hRacine:P1} de la hauteur (maquette 36,6 %)");

            var rien = chaine.Find("Rien").GetComponent<TMPro.TextMeshProUGUI>();
            Assert.IsTrue(rien.gameObject.activeSelf, "la chaîne vide se DIT, dans sa boîte");
            Assert.IsTrue((rien.fontStyle & TMPro.FontStyles.Italic) != 0, "`.rien` : en italique");
            Assert.AreEqual(TMPro.TextAlignmentOptions.Center, rien.alignment, "`.rien` : centrée");
            StringAssert.StartsWith("Aucune filière montée.", rien.text, "sans planque : cadre 141, aucune filière");
            Assert.IsFalse(r.GetComponentsInChildren<Transform>(true).Any(t => t.name.StartsWith("Maillon")),
                "plus de « maillons » en plaques (patron du cadre 142, une planche d'état de l'atelier)");
        }

        /// <summary>㊵ Q2 (f2 08/10) — État FABRIQUÉ : une filière MONTÉE et une planque servie qui tient de quoi blanchir. Comme le
        /// cadre 142, le PIED porte le geste (dernier bloc, allumé, un bouton) ; la même filière avec une planque VIDE n'en porte pas
        /// (absent, jamais éteint). EFFET : le pied est actif et son bouton a une hauteur résolue.</summary>
        [UnityTest]
        public IEnumerator Fabrique_FiliereMontee_PlanqueChargee_LeGesteEstAuPied()
        {
            var ecran = MonterEcran();
            var dto = new LaunderingPipelineDto { stages = new[] { Etape("n1", "PARTIAL"), Etape("n2", "CLEAN", terminal: true) } };
            var liste = new LaunderingNodesDto { nodes = new[] { Noeud("n1", 1), Noeud("n2", 2) } };
            ecran.RendrePourTest(dto, liste, null);   // planque non lue : le pied se tait
            Transform r = GameObject.Find("FiliereRoot").transform;
            Assert.IsFalse(r.Find("Pied").gameObject.activeSelf, "planque non lue : aucun geste");

            ecran.PoserLaPlanquePourTest("NOMINAL", "facade-1", "planque-1");
            ecran.RendrePourTest(dto, liste, null);
            yield return null;
            yield return null;
            Transform pied = r.Find("Pied");
            Assert.IsTrue(pied.gameObject.activeSelf, "filière montée + planque chargée : le geste est au pied (cadre 142)");
            Assert.AreEqual(r.childCount - 1, pied.GetSiblingIndex(), "le pied reste le dernier bloc");
            Transform bouton = pied.Find("BoutonBlanchir");
            Assert.IsNotNull(bouton, "le bouton du geste est posé");
            Assert.Greater(((RectTransform)bouton).rect.height, 1f, "EFFET : le bouton a une hauteur résolue");
            Assert.AreEqual(2, ecran.OrdreAffiche.Count, "les étapes restent rendues avec le geste");

            ecran.PoserLaPlanquePourTest("EMPTY", "facade-1", "planque-1");
            ecran.RendrePourTest(dto, liste, null);
            Assert.IsFalse(pied.gameObject.activeSelf, "planque vide : le geste est ABSENT");
        }

        /// <summary>f2 08/10 (E10 du créneau groupé, « le contenu dépasse mais le défilement ne déplace rien ») — État FABRIQUÉ : une chaîne de 14 étapes,
        /// plus haute que sa boîte. EFFET : la boîte a une fenêtre de hauteur POSITIVE, le contenu la dépasse, le ScrollRect le remonte de TOUTE sa course
        /// et la 14ᵉ étape entre dans la fenêtre — rien n'est inatteignable sous la coupe. (Le « +59,7 u » du 08/10 était une fenêtre négative, mesurée
        /// hors du régime de capture : ce test-ci mesure une chaîne qui déborde vraiment.)</summary>
        [UnityTest]
        public IEnumerator Fabrique_ChaineLongue_LaListeDefileJusquAuBout_LaDerniereEtapeEntreDansLaFenetre()
        {
            const int n = 14;
            var ecran = MonterEcran();
            var dto = new LaunderingPipelineDto { stages = Enumerable.Range(1, n).Select(i => Etape("n" + i, i == n ? "CLEAN" : "PARTIAL", terminal: i == n)).ToArray() };
            var liste = new LaunderingNodesDto { nodes = Enumerable.Range(1, n).Select(i => Noeud("n" + i, i)).ToArray() };
            ecran.RendrePourTest(dto, liste, null);
            yield return null;
            yield return null;
            Transform r = GameObject.Find("FiliereRoot").transform;
            Assert.AreEqual(n, ecran.OrdreAffiche.Count, "anti-vacuité : les 14 étapes sont rendues");
            var defil = r.Find("Chaine/Liste").GetComponent<MafiaCleanCity.Shell.ListeDefilante>();
            Assert.IsNotNull(defil, "la liste de la chaîne est une ListeDefilante");
            Transform derniere = r.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "Etape" + n);
            Assert.IsNotNull(derniere, $"Etape{n} introuvable");
            var c = MafiaCleanCity.CityMap.Tests.ListeDefilantePlayModeTests.DefilerJusquAuBout(defil, (RectTransform)derniere);
            Assert.Greater(c.Fenetre, 0f, $"la fenêtre de la chaîne a une hauteur positive ({c.Fenetre:0.#} u)");
            Assert.IsTrue(c.Deborde, $"anti-vacuité : 14 étapes débordent de la boîte (fenêtre {c.Fenetre:0.#} u, contenu {c.Contenu:0.#} u)");
            Assert.IsTrue(c.AtteintLeBout, $"le ScrollRect remonte la chaîne de {c.Remontee:0.#} u sur une course de {c.Attendue:0.#}");
            Assert.IsTrue(c.DernierVisible, $"la {n}ᵉ étape entre dans la fenêtre au bout de la course");
        }

        /// <summary>État FABRIQUÉ : une étape du pipeline n'a pas de `stage_index` dans la liste ⇒ l'ordre du SERVEUR est gardé
        /// (aucun rang inventé), et le drapeau le dit ; aucun écart lu ⇒ compteur 0.</summary>
        [Test]
        public void Fabrique_EtapeSansStageIndex_GardeLOrdreDuServeur()
        {
            var ecran = MonterEcran();
            var dto = new LaunderingPipelineDto { stages = new[] { Etape("b", "PARTIAL"), Etape("a", "DIRTY"), Etape("x", "CLEAN", true) } };
            var liste = new LaunderingNodesDto { nodes = new[] { Noeud("a", 1), Noeud("b", 2) } };
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex(@"\[FILIERE\] ordre du SERVEUR gardé"));
            ecran.RendrePourTest(dto, liste, null);

            Assert.IsFalse(ecran.OrdreParStageIndex, "« x » n'a pas de stage_index : l'ordre ne peut pas venir de la liste");
            CollectionAssert.AreEqual(new[] { "b", "a", "x" }, ecran.OrdreAffiche.ToList(), "ordre du serveur gardé tel quel");
            Assert.AreEqual(0, ecran.EcartsAffiches);
        }
        // ═══ La propreté d'une étape : table 48 de l'atelier (edf98ebf), `filiere.proprete.<valeur>` ════════════════════

        /// <summary>Couverture du domaine servi (`CleanlinessBucket`, 4 valeurs) avec les mots EXACTS de la table 48 ; hors domaine,
        /// « état inconnu » (jamais la valeur brute) ; absente, « — » ; quatre mots distincts.</summary>
        [Test]
        public void Proprete_CouvreLeDomaine_AvecLesMotsDeLaTable48()
        {
            CollectionAssert.AreEqual(new[] { "DIRTY", "PARTIAL", "MOSTLY_CLEAN", "CLEAN" }, PureteResolvers.Domaine,
                "le domaine du back (city-event-bus.ts:331), dans l'ordre de l'échelle");
            Assert.AreEqual("sale", PureteResolvers.Libelle("DIRTY"));
            Assert.AreEqual("à moitié", PureteResolvers.Libelle("PARTIAL"));
            Assert.AreEqual("presque propre", PureteResolvers.Libelle("MOSTLY_CLEAN"));
            Assert.AreEqual("propre", PureteResolvers.Libelle("CLEAN"));
            Assert.AreEqual(4, PureteResolvers.Domaine.Select(PureteResolvers.Libelle).Distinct().Count(), "quatre mots distincts");
            Assert.AreEqual("état inconnu", PureteResolvers.Libelle("SPOTLESS"), "hors domaine : le mot de la famille des bandes");
            Assert.AreEqual("—", PureteResolvers.Libelle(null));
            Assert.AreEqual("—", PureteResolvers.Libelle(""));
        }

        /// <summary>⛔ GARDE DE VALEUR SUR UN CORPS RÉEL — `GET /v1/operational/laundering/{node}/pipeline` capturé sur la pile le
        /// 2026-09-07 (`Tools/juge-donnees/ecran-principal/cloture-2026-09-07/mesures/14-laundering-pipeline.json`, enveloppe
        /// complète), désérialisé par l'enveloppe du client et rendu par ㊵ : la bande servie `PARTIAL` s'affiche « à moitié »,
        /// jamais « PARTIAL ». Contrôle positif : le corps porte bien une bande (sinon la garde ne mesurerait rien).</summary>
        [UnityTest]
        public IEnumerator Proprete_CorpsReel_LaBandeServieSAfficheAvecSonMot()
        {
            string chemin = System.IO.Path.Combine(Application.dataPath, "..",
                "Tools/juge-donnees/ecran-principal/cloture-2026-09-07/mesures/14-laundering-pipeline.json");
            Assert.IsTrue(System.IO.File.Exists(chemin), "le corps réel capturé est présent");
            LaunderingPipelineDto dto = JsonUtility.FromJson<LaunderingPipelineEnvelope>(System.IO.File.ReadAllText(chemin))?.payload?.data;
            Assert.IsNotNull(dto?.stages, "le corps réel se lit par l'enveloppe du client");
            Assert.AreEqual(1, dto.stages.Length);
            Assert.AreEqual("PARTIAL", dto.stages[0].cleanliness_band, "contrôle positif : la bande servie est là");

            var ecran = MonterEcran();
            ecran.RendrePourTest(dto);
            yield return null;

            Transform etape = GameObject.Find("FiliereRoot").GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "Etape1");
            Assert.IsNotNull(etape, "Etape1 rendue");
            var titre = etape.Find("Titre")?.GetComponent<TMPro.TextMeshProUGUI>();
            Assert.IsNotNull(titre, "le titre de l'étape");
            Assert.AreEqual("à moitié", titre.text, "le mot de la table 48, jamais la valeur brute « PARTIAL »");
        }

        /// <summary>㊵ F9 (juge d'ensemble r3, 08/10) — le libellé du geste BLANCHIR est CENTRÉ dans son cadre (`.cta6{text-align:center}` ; la maquette : « INJECTER » centré à 538 pour 540). Le jeu le
        /// calait à gauche (centre 186 px pour 540). EFFET : le milieu de l'ENCRE (de la 1ʳᵉ à la dernière lettre RENDUES) tombe sur le milieu du cadre du bouton, à 2 % de sa largeur près.</summary>
        [UnityTest]
        public IEnumerator F9_LeLibelleDuGesteBlanchir_EstCentreDansSonCadre()
        {
            var ecran = MonterEcran();
            var dto = new LaunderingPipelineDto { stages = new[] { Etape("n1", "PARTIAL"), Etape("n2", "CLEAN", terminal: true) } };
            var liste = new LaunderingNodesDto { nodes = new[] { Noeud("n1", 1), Noeud("n2", 2) } };
            ecran.PoserLaPlanquePourTest("NOMINAL", "facade-1", "planque-1");
            ecran.RendrePourTest(dto, liste, null);
            yield return null;
            yield return null;
            Transform bouton = GameObject.Find("FiliereRoot").transform.Find("Pied/BoutonBlanchir");
            Assert.IsNotNull(bouton, "le geste est au pied");
            Canvas.ForceUpdateCanvases();
            UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)bouton);
            var lib = bouton.Find("Libelle").GetComponent<TMPro.TextMeshProUGUI>();
            Assert.AreEqual(TMPro.TextAlignmentOptions.Center, lib.alignment, "le libellé est aligné au CENTRE (le groupe étire l'enfant : sans cela, il est calé à gauche)");
            lib.ForceMeshUpdate();
            var info = lib.textInfo;
            Assert.Greater(info.characterCount, 3, "le libellé est rendu");
            float encreX0 = info.characterInfo[0].bottomLeft.x, encreX1 = info.characterInfo[info.characterCount - 1].topRight.x;
            float milieuEncre = lib.transform.TransformPoint(new Vector3((encreX0 + encreX1) / 2f, 0f, 0f)).x;
            var rb = (RectTransform)bouton;
            float milieuCadre = rb.TransformPoint(rb.rect.center).x;
            float largeurMonde = rb.TransformVector(new Vector3(rb.rect.width, 0f, 0f)).x;
            Assert.AreEqual(milieuCadre, milieuEncre, 0.02f * Mathf.Abs(largeurMonde),
                $"l'encre est centrée dans le cadre (écart {(milieuEncre - milieuCadre) / largeurMonde * 100f:0.0} % de sa largeur ; calée à gauche : ≈ −33 %)");
            Assert.Greater(rb.rect.width, 3f * (encreX1 - encreX0), "contrôle : le cadre est BIEN plus large que le libellé — sinon le test ne discriminerait pas gauche et centre");
        }
    }
}
