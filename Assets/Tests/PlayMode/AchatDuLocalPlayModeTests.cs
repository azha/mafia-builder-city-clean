using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using MafiaCleanCity.I18n;
using MafiaCleanCity.Operational;
using MafiaCleanCity.Operational.Selling;
using MafiaCleanCity.Shell;
using MafiaCleanCity.Tests;   // TelephoneDebout, ProductionClickSupport
using Object = UnityEngine.Object;

namespace MafiaCleanCity.CityMap.Tests
{
    // LOT 2 « ACHETER LE LOCAL DE SON CHOIX » (client, page-codeur `2026-11-13-achat-local-choix` B1-B6). Hors réseau : le contrat `IAcheteurDeLocal` est
    // remplacé par un FAUX acheteur (la couture `AcheteurPourTest`), la relecture de l'intérieur par `RelecturePourTest` — aucune base, aucune route.
    //   P1-P3  `AchatDuLocal.BlocsLibres` : l'ordre servi · vide sur entrée absente · l'union possédés ∪ intérieur ; `BlocLibre` garde sa sentinelle −1
    //   F1-F3  forme G : un corps SANS `purchase_options` / `openable_types` n'est pas un corps où ils sont VIDES (intérieur, world/districts)
    //   E1-E2  l'écran : clé absente ⇒ l'arbre d'avant (aucune entrée) · les deux états vides · une parcelle libre listée, entrée offerte sans fiche ouverte
    //   A1-A5  le geste : le coût dit avant l'appui · succès ⇒ jeton dépensé + fiche ouverte · relecture impossible ⇒ panneau gardé · refus ⇒ phrase servie
    //          (et le jeton INTACT) · jeton épuisé ⇒ rien ne part
    //   M1     le mapping `ActionOutcome` → `ResultatDAchat` du shell · les 6 mots, à l'octet
    [Category("EcranDistrict")]
    public class AchatDuLocalPlayModeTests
    {
        private readonly List<GameObject> montes = new List<GameObject>();

        [SetUp] public void Preparer() { JetonDeStructure.OublierPourTest(); I18nCatalog.Oublier(); }

        [TearDown]
        public void Demonter()
        {
            JetonDeStructure.OublierPourTest();
            I18nCatalog.Oublier();
            foreach (GameObject g in montes) if (g != null) Object.DestroyImmediate(g);
            montes.Clear();
        }

        // ───────────────────────────── fabrique ─────────────────────────────

        private static BatimentPossedeDto Possede(int bloc) => new BatimentPossedeDto { building = "p-" + bloc, block_id = bloc };

        private static DistrictInteriorBuildingDto Batiment(string id, int bloc) => new DistrictInteriorBuildingDto
        {
            building = id, block_id = bloc, operational_type = "", conversion_band = "NOT_CONVERTED", shell_state = "STANDING",
            condition_band = "SOUND", revenue_band = "IDLE", revenue_chain = "UNWIRED", activity_band = "IDLE",
            lapse_phase_bucket = "WITHIN_WINDOW", maintenance_in_progress = false, lieutenant_ids = new string[0],
        };

        /// <summary>Trois blocs (10, 11, 12) aux coordonnées distinctes ; `occupes` = les blocs qui portent un bâtiment du joueur.</summary>
        private static DistrictInteriorDto Interieur(bool optionsServies, PurchaseOptionDto[] options, params int[] occupes)
        {
            var batiments = occupes.Select(b => Batiment("b-" + b, b)).ToArray();
            return new DistrictInteriorDto
            {
                district = "district-1", district_id = 1, profile = "lattice", name_canonical = "Test", bank_side = "north", day_phase = "NIGHT",
                grid = new DistrictInteriorGridDto { width = 3, height = 1 },
                blocks = new[]
                {
                    new DistrictInteriorBlockDto { block_id = 10, x = 4, y = 7 },
                    new DistrictInteriorBlockDto { block_id = 11, x = 5, y = 7 },
                    new DistrictInteriorBlockDto { block_id = 12, x = 6, y = 7 },
                },
                buildings = batiments,
                purchase_options = options,
                PurchaseOptionsServies = optionsServies,
            };
        }

        private static PurchaseOptionDto Option(string type, string bande) => new PurchaseOptionDto { building_type = type, acquisition_price_band = bande };

        private sealed class FauxAcheteur : IAcheteurDeLocal
        {
            public readonly List<(int bloc, string type)> Appels = new List<(int, string)>();
            public ResultatDAchat Reponse;
            public void AcheterLocal(int blockId, string buildingTypeTarget, System.Action<ResultatDAchat> fini)
            {
                Appels.Add((blockId, buildingTypeTarget));
                fini(Reponse);
            }
        }

        private DistrictInteriorScreenController Monter(DistrictInteriorDto dto, Transform sous = null)
        {
            var hote = new GameObject("AchatHote", typeof(RectTransform));
            montes.Add(hote);
            if (sous != null) hote.transform.SetParent(sous, false);   // `CanvasRacine.Resoudre` prend le canvas racine du PARENT de l'hôte
            var ecran = hote.AddComponent<DistrictInteriorScreenController>();
            ecran.Render(dto);
            if (ecran.ScreenRoot != null) montes.Add(ecran.ScreenRoot.gameObject);
            return ecran;
        }

        private static Button Bouton(DistrictInteriorScreenController e, string nom) =>
            e.ScreenRoot.GetComponentsInChildren<Button>(true).Single(b => b.gameObject.name == nom);

        private static string[] Textes(DistrictInteriorScreenController e) =>
            e.ScreenRoot.Find("AchatDuLocal").GetComponentsInChildren<TextMeshProUGUI>(true).Select(t => t.text).ToArray();

        private static string[] Puces(DistrictInteriorScreenController e) =>
            e.ScreenRoot.GetComponentsInChildren<Button>(true).Where(b => b.gameObject.name.StartsWith("Parcelle_"))
                .Select(b => b.GetComponentInChildren<TextMeshProUGUI>().text).ToArray();

        private static void Ouvrir(DistrictInteriorScreenController e) => Bouton(e, "Entree_AcheterUnLocal").onClick.Invoke();

        // ───────────────────────────── P : BlocsLibres, pur ─────────────────────────────

        [Test]
        public void P1_BlocsLibres_DansLOrdreServi_EtBlocLibreGardeLaSentinelle()
        {
            var dto = new DistrictInteriorDto
            {
                blocks = new[] { 9, 3, 7, 5 }.Select(i => new DistrictInteriorBlockDto { block_id = i }).ToArray(),
                buildings = new[] { Batiment("x", 3) },
            };
            CollectionAssert.AreEqual(new[] { 9, 7, 5 }, AchatDuLocal.BlocsLibres(dto, null), "l'ordre SERVI (9, 7, 5), jamais trié");
            Assert.AreEqual(9, PointsDeVente.BlocLibre(dto, null), "BlocLibre = le premier de la liste");
            // la sentinelle : une liste vide rend −1, JAMAIS 0 — `FirstOrDefault()` seul aurait rendu 0 sur un district dont le bloc 0 est pris
            var plein = new DistrictInteriorDto
            {
                blocks = new[] { new DistrictInteriorBlockDto { block_id = 0 } },
                buildings = new[] { Batiment("x", 0) },
            };
            CollectionAssert.IsEmpty(AchatDuLocal.BlocsLibres(plein, null));
            Assert.AreEqual(-1, PointsDeVente.BlocLibre(plein, null), "aucun bloc libre ⇒ −1 (㉘ et ㉟ testent `bloc < 0`, et 0 n'est pas < 0)");
        }

        [Test]
        public void P2_BlocsLibres_EntreeAbsente_ListeVide_JamaisNull()
        {
            Assert.IsNotNull(AchatDuLocal.BlocsLibres(null, null));
            CollectionAssert.IsEmpty(AchatDuLocal.BlocsLibres(null, null));
            CollectionAssert.IsEmpty(AchatDuLocal.BlocsLibres(new DistrictInteriorDto { blocks = null }, new[] { Possede(1) }));
            Assert.AreEqual(-1, PointsDeVente.BlocLibre(new DistrictInteriorDto { blocks = null }, null), "intérieur sans blocs ⇒ −1");
        }

        [Test]
        public void P3_BlocsLibres_UnionDesPossedesEtDeLInterieur()
        {
            DistrictInteriorDto dto = Interieur(true, null, 11);   // 11 porte un bâtiment (intérieur)
            CollectionAssert.AreEqual(new[] { 10, 12 }, AchatDuLocal.BlocsLibres(dto, null), "possedes null : l'intérieur seul soustrait");
            CollectionAssert.AreEqual(new[] { 12 }, AchatDuLocal.BlocsLibres(dto, new[] { Possede(10) }), "10 est possédé (me/buildings), 11 par l'intérieur");
            CollectionAssert.AreEqual(new[] { 10, 12 }, AchatDuLocal.BlocsLibres(dto, new BatimentPossedeDto[] { null }), "une entrée nulle est ignorée");
        }

        // ───────────────────────────── F : forme G ─────────────────────────────

        private const string Coque = "{\"payload\":{\"data\":{\"district_id\":1,\"blocks\":[{\"block_id\":10,\"x\":1,\"y\":2}]{0}}}}";

        [Test]
        public void F1_Interieur_CleAbsente_N_EstPasUnVide()
        {
            DistrictInteriorDto sans = CityProjectionsClient.LireInterieur(Coque.Replace("{0}", ""));
            Assert.IsFalse(sans.PurchaseOptionsServies, "corps SANS la clé : le geste n'est pas offert (le comportement d'avant)");
            Assert.IsFalse(sans.TypesOuvrablesServis);
            DistrictInteriorDto vide = CityProjectionsClient.LireInterieur(Coque.Replace("{0}", ",\"purchase_options\":[],\"openable_types\":[]"));
            Assert.IsTrue(vide.PurchaseOptionsServies, "corps AVEC la clé, vide : « rien ne s'ouvre » — un autre état");
            Assert.IsTrue(vide.TypesOuvrablesServis);
            Assert.AreEqual(0, AchatDuLocal.Options(vide).Count);
        }

        [Test]
        public void F2_Interieur_LesOptionsServies_ParLeursChampsDeclares_DansLOrdre()
        {
            DistrictInteriorDto d = CityProjectionsClient.LireInterieur(Coque.Replace("{0}",
                ",\"openable_types\":[\"lab\",\"stash\"],\"purchase_options\":[{\"building_type\":\"lab\",\"acquisition_price_band\":\"MODERATE\"},"
                + "{\"building_type\":\"stash\",\"acquisition_price_band\":\"MINOR\"}]"));
            List<PurchaseOptionDto> o = AchatDuLocal.Options(d);
            Assert.AreEqual(2, o.Count);
            Assert.AreEqual(("lab", "MODERATE"), (o[0].building_type, o[0].acquisition_price_band));
            Assert.AreEqual(("stash", "MINOR"), (o[1].building_type, o[1].acquisition_price_band));
            CollectionAssert.AreEqual(new[] { "lab", "stash" }, d.openable_types);
        }

        [Test]
        public void F3_WorldDistricts_OpenableTypes_ServisOuAbsents()
        {
            const string avec = "{\"payload\":{\"data\":{\"districts\":[{\"id\":3,\"profile\":\"verge\",\"openable_types\":[\"distribution_hub\"]},{\"id\":4,\"profile\":\"stack\",\"openable_types\":[]}]}}}";
            const string sans = "{\"payload\":{\"data\":{\"districts\":[{\"id\":3,\"profile\":\"stack\"}]}}}";
            List<DistrictDto> a = WorldApiClient.ParseDistricts(avec);
            Assert.IsTrue(a.All(d => d.TypesOuvrablesServis));
            CollectionAssert.AreEqual(new[] { "distribution_hub" }, a[0].openable_types);
            Assert.IsFalse(WorldApiClient.ParseDistricts(sans).Single().TypesOuvrablesServis, "back antérieur : aucun avis servi");
        }

        // ───────────────────────────── E : l'écran, les états de donnée ─────────────────────────────

        [Test]
        public void E1_CleAbsente_AucuneEntree_L_ArbreDAvant()
        {
            DistrictInteriorScreenController e = Monter(Interieur(false, null));
            Assert.IsFalse(e.AchatEntreeOfferte, "purchase_options non servie : le geste n'est pas offert");
            Assert.AreEqual(AchatDuLocal.Etat.Absent, e.EtatDeLAchat);
            Assert.IsNull(e.ScreenRoot.GetComponentsInChildren<Button>(true).FirstOrDefault(b => b.gameObject.name == "Entree_AcheterUnLocal"));
            e.OuvrirAchat();
            Assert.IsFalse(e.AchatOuvert, "rien à ouvrir");
            var noms = new SortedSet<string>(Enumerable.Range(0, e.ScreenRoot.childCount).Select(i => e.ScreenRoot.GetChild(i).name));
            CollectionAssert.DoesNotContain(noms, "AchatDuLocal", "la racine garde ses nœuds nommés tant que le panneau n'est pas ouvert");
        }

        [Test]
        public void E2_LesDeuxEtatsVides_SontDits()
        {
            // purchase_options servie et VIDE : « rien ne s'ouvre »
            DistrictInteriorScreenController a = Monter(Interieur(true, new PurchaseOptionDto[0]));
            Assert.IsTrue(a.AchatEntreeOfferte);
            // juge ① r13 B4 : la forme d'un bouton du canon — capitales, centré, sans souligné, et un fond qui EST arrondi
            var mot = Bouton(a, "Entree_AcheterUnLocal").GetComponentInChildren<TextMeshProUGUI>();
            Assert.AreEqual(FontStyles.UpperCase | FontStyles.Bold, mot.fontStyle);
            Assert.AreEqual(TextAlignmentOptions.Center, mot.alignment);
            Image zone = Bouton(a, "Entree_AcheterUnLocal").GetComponent<Image>();
            Assert.IsNotNull(zone.sprite, "sans sprite, le fond est un rectangle à angles droits");
            Assert.AreEqual(Image.Type.Sliced, zone.type);
            Ouvrir(a);
            Assert.AreEqual(AchatDuLocal.Etat.RienNOuvre, a.EtatDeLAchat);
            CollectionAssert.Contains(Textes(a), "Rien ne s\u2019ouvre dans ce quartier.");
            Assert.IsNull(a.ScreenRoot.GetComponentsInChildren<Button>(true).FirstOrDefault(b => b.gameObject.name == "Btn_AcheterLeLocal"), "rien à acheter : pas de bouton");

            // des types, mais les trois blocs sont pris : « aucune parcelle libre »
            DistrictInteriorScreenController b = Monter(Interieur(true, new[] { Option("lab", "MODERATE") }, 10, 11, 12));
            Ouvrir(b);
            Assert.AreEqual(AchatDuLocal.Etat.SansParcelle, b.EtatDeLAchat);
            CollectionAssert.Contains(Textes(b), "Aucune parcelle libre dans ce quartier.");
            Assert.AreEqual(0, b.AchatTentatives);
        }

        [Test]
        public void E3_UneParcelleLibre_EstListee_ParSonIlot_EntreeSansFicheNiBatiment()
        {
            // AUCUN bâtiment du joueur : pas de fiche, pas de cellule — l'entrée existe quand même (c'est la tête de l'écran, pas celle d'une fiche)
            DistrictInteriorScreenController e = Monter(Interieur(true, new[] { Option("lab", "MODERATE"), Option("stash", "MINOR") }));
            Assert.IsFalse(e.FicheOuverte, "aucune fiche");
            Assert.IsTrue(e.AchatEntreeOfferte);
            Ouvrir(e);
            Assert.IsTrue(e.AchatOuvert);
            Assert.AreEqual(AchatDuLocal.Etat.Choix, e.EtatDeLAchat);
            string[] t = Textes(e);
            CollectionAssert.Contains(t, "Labo \u00b7 frais moyens", "le type par `building.type.lab`, sa bande de prix par le mot servi de la bande");
            CollectionAssert.Contains(t, "Réserve \u00b7 petits frais");
            CollectionAssert.AreEquivalent(new[] { "10", "11", "12" }, Puces(e), "les trois parcelles, par numéro d'îlot");
            Assert.IsFalse(t.Any(x => System.Text.RegularExpressions.Regex.IsMatch(x, @"^\d+,\d+$")), "aucune coordonnée x,y dans le panneau");
            CollectionAssert.Contains(t, "Terrains vagues, par numéro d\u2019îlot");
            Assert.AreEqual("lab", e.AchatTypeChoisi, "le premier type servi est préchoisi");
            Assert.AreEqual(10, e.AchatBlocChoisi, "la première parcelle libre servie est préchoisie");
            Assert.AreEqual(0, e.ScreenRoot.GetComponentsInChildren<Transform>(true).Count(x => x.name.StartsWith("Cell_")), "aucune cellule de parcelle sur le diorama");

            // un bloc pris n'est pas listé
            DistrictInteriorScreenController f = Monter(Interieur(true, new[] { Option("lab", "MODERATE") }, 11));
            Ouvrir(f);
            CollectionAssert.AreEquivalent(new[] { "10", "12" }, Puces(f));
        }

        [Test]
        public void P2_UnIlotAQuatreChiffres_TientDansSaPuce()
        {
            DistrictInteriorScreenController e = Monter(Interieur(true, new[] { Option("lab", "MODERATE") }));
            Ouvrir(e);
            TextMeshProUGUI puce = Bouton(e, "Parcelle_10").GetComponentInChildren<TextMeshProUGUI>();
            puce.text = "1604";
            Canvas.ForceUpdateCanvases();
            puce.ForceMeshUpdate();
            Assert.AreEqual(1, puce.textInfo.lineCount, "« 1604 » sans césure");
            Assert.LessOrEqual(puce.preferredWidth, puce.rectTransform.rect.width + 0.5f, "« 1604 » tient dans la puce");
        }

        // ───────────────────────────── N : le nom de la parcelle ─────────────────────────────

        // Corps DÉDUIT de `lot/nom-parcelle-2026-12-23` @b5731504 (non fusionné), pas mesuré sur une pile. Bloc 1506 = la première puce libre de
        // Verge-A sur un compte frais (le kit occupe 1501..1505). `{0}` = la clé `name_i18n` du bloc.
        private const string CoqueParcelle =
            "{\"payload\":{\"data\":{\"district\":\"district-16\",\"district_id\":16,\"profile\":\"verge\",\"day_phase\":\"NIGHT\","
            + "\"grid\":{\"width\":10,\"height\":4},\"blocks\":[{\"block_id\":1506,\"x\":5,\"y\":0{0}}],\"buildings\":[],"
            + "\"purchase_options\":[{\"building_type\":\"lab\",\"acquisition_price_band\":\"MODERATE\"}]}}}";

        private static DistrictInteriorDto CorpsParcelle(string nameI18n) => CityProjectionsClient.LireInterieur(CoqueParcelle.Replace("{0}", nameI18n));

        private TextMeshProUGUI PremierePuce(string nameI18n) => PremierePuce(Monter(CorpsParcelle(nameI18n)));

        private static TextMeshProUGUI PremierePuce(DistrictInteriorScreenController e)
        {
            Ouvrir(e);
            return Bouton(e, "Parcelle_1506").GetComponentInChildren<TextMeshProUGUI>();
        }

        [Test]
        public void N1_LaPuceDitLeNomServi()
        {
            Assert.AreEqual("Sille 6", PremierePuce(",\"name_i18n\":{\"key\":\"game.fiction.block.name\",\"params\":{\"rue\":\"Sille\",\"lot\":\"6\"}}").text);
        }

        [TestCase("")]
        [TestCase(",\"name_i18n\":null")]
        public void N2_SansNomServi_LaPuceDitLeNumeroDIlot(string nameI18n)
        {
            Assert.AreEqual("1506", PremierePuce(nameI18n).text, "ni blanc, ni accolades, ni coordonnées « 5,0 » : le numéro d'îlot");
        }

        /// <summary>La plus longue étiquette de chacune des 18 rues (design §3) tient dans la puce, à la largeur du téléphone de test (la largeur
        /// d'une puce ne dépend pas de la hauteur : une seule résolution suffit).</summary>
        [Test]
        public void N3_LesPiresEtiquettes_TiennentDansLaPuce()
        {
            using (var tel = new TelephoneDebout(1920))
            {
                TextMeshProUGUI t = PremierePuce(MonterSur(tel, CorpsParcelle("")));
                GridLayoutGroup grille = t.GetComponentInParent<GridLayoutGroup>();
                var r = (RectTransform)t.transform;
                float utile = grille.cellSize.x - r.offsetMin.x + r.offsetMax.x;
                Assert.Greater(utile, 0f);
                foreach (string s in new[] { "Brill 37", "Iton 44", "Tille 51", "Pike 58", "Mott 65", "Krell 72", "Tarn 79", "Firle 35", "Prell 42",
                                             "Esk 49", "Pitt 56", "Firth 63", "Vire 70", "Trel 77", "Epte 33", "Sille 40", "Tirel 47", "Stell 54" })
                    Assert.LessOrEqual(t.GetPreferredValues(s).x, utile, $"« {s} » passe à la ligne dans la puce");
            }
        }

        // ───────────────────────────── A : le geste ─────────────────────────────

        [Test]
        public void A1_LeCout_EstDitAvantLAppui_SansMontantQuandIlNEstPasServi()
        {
            DistrictInteriorScreenController e = Monter(Interieur(true, new[] { Option("lab", "MODERATE") }));
            var faux = new FauxAcheteur { Reponse = new ResultatDAchat { Reussi = true, BuildingId = "nouveau" } };
            e.AcheteurPourTest = faux;
            Ouvrir(e);
            string cout = "Coûte de l\u2019argent et votre décision de structure du jour\u202f; il s\u2019ouvre ensuite depuis sa fiche, et en demandera une autre, demain.";
            CollectionAssert.Contains(Textes(e), cout, "la ligne de coût, à l'octet (U+2019, U+202F devant le point-virgule)");
            Assert.AreEqual(0, faux.Appels.Count, "rien n'est parti : le coût se lit AVANT l'appui");
            Assert.AreEqual(0, e.AchatTentatives);
            Assert.IsFalse(Textes(e).Any(x => x.Contains("$") || x.Contains("€")), "prix exact non servi : aucun montant inventé");
        }

        [Test]
        public void A2_Succes_JetonDepense_EtLaFicheS_OuvreSurLeBatimentAchete()
        {
            var options = new[] { Option("lab", "MODERATE"), Option("stash", "MINOR") };
            DistrictInteriorScreenController e = Monter(Interieur(true, options));
            var faux = new FauxAcheteur { Reponse = new ResultatDAchat { Reussi = true, BuildingId = "b-neuf" } };
            e.AcheteurPourTest = faux;
            e.RelecturePourTest = quartier =>
            {
                Assert.AreEqual(1, quartier, "la relecture vise le district de l'écran");
                DistrictInteriorDto relu = Interieur(true, options, 11);   // le bâtiment neuf est sur le bloc 11 — et b-neuf est son id
                relu.buildings[0].building = "b-neuf";
                return relu;
            };
            Ouvrir(e);
            e.ChoisirLeType("stash");
            e.ChoisirLaParcelle(11);
            Assert.AreEqual(0, JetonDeStructure.Utilises);
            Bouton(e, "Btn_AcheterLeLocal").onClick.Invoke();

            CollectionAssert.AreEqual(new[] { (11, "stash") }, faux.Appels, "le TYPE et la PARCELLE choisis, pas les premiers servis");
            Assert.AreEqual(1, JetonDeStructure.Utilises, "la décision de structure du jour est dépensée");
            Assert.IsFalse(JetonDeStructure.Connu, "DepenseLocalement n'invente pas un jeton publié (Connu inchangé)");
            Assert.IsFalse(e.AchatOuvert, "le panneau s'efface devant la fiche");
        }

        [Test]
        public void A2b_Succes_LaFicheS_OuvreSurLId()
        {
            DistrictInteriorDto avant = Interieur(true, new[] { Option("lab", "MODERATE") });
            DistrictInteriorDto apres = Interieur(true, new[] { Option("lab", "MODERATE") }, 10);
            apres.buildings[0].building = "b-neuf";
            DistrictInteriorScreenController e = Monter(avant);
            e.AcheteurPourTest = new FauxAcheteur { Reponse = new ResultatDAchat { Reussi = true, BuildingId = "b-neuf" } };
            e.RelecturePourTest = _ => apres;
            Ouvrir(e);
            Bouton(e, "Btn_AcheterLeLocal").onClick.Invoke();
            Assert.IsTrue(e.FicheOuverte, "la fiche s'ouvre");
            Assert.AreEqual("b-neuf", e.FicheBuildingId, "sur le bâtiment acheté, jamais un autre");
            Assert.AreSame(apres, e.LastFetch, "l'intérieur relu est celui que l'écran tient désormais");
        }

        [Test]
        public void A1b_PrixExactServi_DitAvantLAppui_EtLeResteApres()
        {
            string prix = "10" + Argent.EspaceFine + "000" + Argent.EspaceFine + "€", reste = "Il vous reste 8" + Argent.EspaceFine + "800" + Argent.EspaceFine + "€.";
            var lab = Option("lab", "MODERATE"); lab.acquisition_price_cents = "1000000";
            DistrictInteriorScreenController e = Monter(Interieur(true, new[] { lab }));
            e.AcheteurPourTest = new FauxAcheteur { Reponse = new ResultatDAchat { Reussi = true, BuildingId = "b-neuf", SoldeApresCents = "880000" } };
            e.RelecturePourTest = _ => null;
            Ouvrir(e);
            Assert.AreEqual(1, Textes(e).Count(x => x.EndsWith(" · " + prix)), "le prix exact est sur la ligne du type, AVANT l'appui");
            Bouton(e, "Btn_AcheterLeLocal").onClick.Invoke();
            Assert.AreEqual("Local acheté. Reste à l\u2019ouvrir, depuis sa fiche. " + reste, e.AchatPhrase);
        }

        [Test]
        public void A3_Succes_RelectureImpossible_LePanneauResteAvecSaPhrase_SansFicheInventee()
        {
            DistrictInteriorScreenController e = Monter(Interieur(true, new[] { Option("lab", "MODERATE") }));
            e.AcheteurPourTest = new FauxAcheteur { Reponse = new ResultatDAchat { Reussi = true, BuildingId = "b-neuf" } };
            e.RelecturePourTest = _ => null;
            Ouvrir(e);
            Bouton(e, "Btn_AcheterLeLocal").onClick.Invoke();
            Assert.AreEqual(1, JetonDeStructure.Utilises, "l'achat a eu lieu : le jeton est dépensé même si la relecture échoue");
            Assert.IsTrue(e.AchatOuvert);
            Assert.IsFalse(e.FicheOuverte, "aucune fiche bâtie sur des bandes inventées");
            Assert.AreEqual("Local acheté. Reste à l\u2019ouvrir, depuis sa fiche.", e.AchatPhrase);
            Assert.IsFalse(e.AchatActionnable, "la parcelle est prise : on ne rachète pas le même bloc");
            Assert.IsFalse(e.ScreenRoot.GetComponentsInChildren<Button>(true).Any(b => b.gameObject.name == "Parcelle_10"),
                           "revue ⊥ M-3 : la puce de la parcelle achetée n'est plus offerte (sinon le CTA se réactive sur un bloc pris)");
            Assert.IsTrue(e.ScreenRoot.GetComponentsInChildren<Button>(true).Any(b => b.gameObject.name == "Parcelle_11"), "les autres parcelles restent");
        }

        [Test]
        public void A5_UnBatimentTouchePendantLAchat_LaFicheSOuvreAuDessus_JamaisSousLePanneau()
        {
            // revue ⊥ lot 2 B-2 : panneau et fiche sont deux feuilles ancrées en bas ; la cellule est un Button, donc `OnToucheSol` ne ferme pas le panneau
            DistrictInteriorDto dto = Interieur(true, new[] { Option("lab", "MODERATE") }, 10);
            DistrictInteriorScreenController e = Monter(dto);
            Ouvrir(e);
            Assert.IsTrue(e.AchatOuvert);
            e.OuvrirFiche(dto.buildings[0]);
            Assert.IsTrue(e.FicheOuverte);
            Assert.IsFalse(e.AchatOuvert, "une seule surimpression : le panneau s'efface devant la fiche");
            Transform fiche = e.ScreenRoot.Find("FicheBatiment");
            Assert.IsNotNull(fiche);
            Assert.AreEqual(e.ScreenRoot.childCount - 1, fiche.GetSiblingIndex(), "la fiche ouverte est le dernier frère (invariant de DistrictBackgroundPlayModeTests)");
        }

        [Test]
        public void A6_LaFicheOuverte_PuisLEntreeDAchat_LePanneauPrendLaPlace_SansFicheInvisible()
        {
            DistrictInteriorDto dto = Interieur(true, new[] { Option("lab", "MODERATE") }, 10);
            DistrictInteriorScreenController e = Monter(dto);
            e.OuvrirFiche(dto.buildings[0]);
            Assert.IsTrue(e.FicheOuverte);
            Ouvrir(e);
            Assert.IsTrue(e.AchatOuvert);
            Assert.IsFalse(e.FicheOuverte, "la fiche est fermée, pas laissée présente sous le panneau");
            Assert.AreEqual(e.ScreenRoot.childCount - 1, e.ScreenRoot.Find("AchatDuLocal").GetSiblingIndex(), "le panneau est le dernier frère");
        }

        [Test]
        public void A4_Refus_LaPhraseServie_Sinon_LAchatNAPasAbouti_EtLeJetonIntact()
        {
            const string cle = "error.core_loops.structural_cap_exhausted";
            I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string> { { cle, "Une seule grande décision par jour." } });
            DistrictInteriorScreenController e = Monter(Interieur(true, new[] { Option("lab", "MODERATE") }));
            var faux = new FauxAcheteur { Reponse = new ResultatDAchat { Reussi = false, CleI18n = cle, Message = "STRUCTURAL_CAP_EXHAUSTED dev message" } };
            e.AcheteurPourTest = faux;
            Ouvrir(e);
            Bouton(e, "Btn_AcheterLeLocal").onClick.Invoke();
            Assert.AreEqual("Une seule grande décision par jour.", e.AchatPhrase, "la phrase SERVIE du refus");
            StringAssert.DoesNotContain("STRUCTURAL", e.AchatPhrase, "jamais le message de développeur");
            Assert.AreEqual(0, JetonDeStructure.Utilises, "un refus ne dépense RIEN");
            Assert.IsTrue(e.AchatOuvert, "le panneau reste, on peut réessayer");

            // sans clé servie, puis avec une clé GÉNÉRIQUE (la couche protocole ne nomme aucune cause) : la phrase d'échec du lot
            foreach (string c in new[] { null, "error.resource.state_conflict" })
            {
                faux.Reponse = new ResultatDAchat { Reussi = false, CleI18n = c };
                I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string> { { "error.resource.state_conflict", "conflit générique" } });
                Bouton(e, "Btn_AcheterLeLocal").onClick.Invoke();
                Assert.AreEqual("L\u2019achat n\u2019a pas abouti", e.AchatPhrase, "clé " + (c ?? "absente"));
            }
        }

        [Test]
        public void A5_JetonEpuise_RienNePart()
        {
            JetonDeStructure.Publier(1, true);   // le shell a publié : le plafond du jour est atteint
            DistrictInteriorScreenController e = Monter(Interieur(true, new[] { Option("lab", "MODERATE") }));
            var faux = new FauxAcheteur { Reponse = new ResultatDAchat { Reussi = true, BuildingId = "x" } };
            e.AcheteurPourTest = faux;
            Ouvrir(e);
            Assert.IsFalse(e.AchatActionnable, "jeton épuisé : le bouton est estompé");
            Bouton(e, "Btn_AcheterLeLocal").onClick.Invoke();
            e.AcheterLeLocalChoisi();
            Assert.AreEqual(0, faux.Appels.Count, "le plafond est connu : aucun achat ne part");
            Assert.AreEqual(1, JetonDeStructure.Utilises, "et rien n'est dépensé de plus");
        }

        [Test]
        public void A6_JetonNonPublie_EstDisponible_CommeHorsShell()
        {
            Assert.IsTrue(AchatDuLocal.JetonDisponible, "non publié ⇒ disponible (rien n'a été mesuré)");
            JetonDeStructure.Publier(0, false);
            Assert.IsTrue(AchatDuLocal.JetonDisponible);
            JetonDeStructure.Publier(1, true);
            Assert.IsFalse(AchatDuLocal.JetonDisponible);
        }

        // ───────────────────────────── V : le labo spécialisé hors du Verre (rendez-vous Ash §4.5) ─────────────────────────────

        private const string MotHorsVerre = "L\u2019Ash cuit ici ne se vend pas ici\u00a0: le client ne vient que dans les quartiers du Verre.";

        [TestCase("specialized_lab", "lattice", true)]
        [TestCase("specialized_lab", "glass", false)]
        [TestCase("lab", "lattice", false)]
        [TestCase("specialized_lab", null, false)]
        [TestCase("specialized_lab", "", false)]
        public void V1_LaLigneHorsVerre_SelonLeTypeEtLeProfilServi(string type, string profil, bool attendue)
        {
            DistrictInteriorDto dto = Interieur(true, new[] { Option(type, "MAJOR") });
            dto.profile = profil;
            DistrictInteriorScreenController e = Monter(dto);
            Ouvrir(e);
            Assert.AreEqual(AchatDuLocal.Etat.Choix, e.EtatDeLAchat, "précondition : le panneau propose un achat");
            Assert.AreEqual(type, e.AchatTypeChoisi, "précondition : le type visé est le choisi");
            Assert.AreEqual(attendue ? 1 : 0, Textes(e).Count(x => x == MotHorsVerre), "la ligne, à l'octet");
            Assert.IsTrue(e.AchatActionnable, "l'achat reste permis");
        }

        [Test]
        public void V2_AucuneParcelleLibre_PasDeLigne()
        {
            DistrictInteriorScreenController e = Monter(Interieur(true, new[] { Option("specialized_lab", "MAJOR") }, 10, 11, 12));
            Ouvrir(e);
            Assert.AreEqual(AchatDuLocal.Etat.SansParcelle, e.EtatDeLAchat);
            CollectionAssert.DoesNotContain(Textes(e), MotHorsVerre, "rien à acheter : rien à avertir");
        }

        /// <summary>Par le vrai geste de sélection : la ligne suit le type choisi, hors de la liste défilante, au-dessus du bouton, sur un téléphone.</summary>
        [UnityTest, Timeout(120000)]
        public IEnumerator V3_ChoisirLeLaboSpecialise_AuDoigt_FaitApparaitreLaLigne_AvantLeBouton()
        {
            using (var tel = new TelephoneDebout(1920))
            {
                yield return null;
                DistrictInteriorDto dto = Quartier(35, 7);
                dto.purchase_options = new[] { "lab", "specialized_lab", "stash" }.Select(x => Option(x, "MAJOR")).ToArray();
                DistrictInteriorScreenController e = MonterSur(tel, dto);
                yield return null; yield return null;
                e.OuvrirAchat();
                yield return null; yield return null;
                CollectionAssert.DoesNotContain(Textes(e), MotHorsVerre, "précondition : `lab` est préchoisi, aucune ligne");

                ProductionClickSupport.Click(Atteignable(e, "Type_specialized_lab"));
                yield return null; yield return null;
                Assert.AreEqual("specialized_lab", e.AchatTypeChoisi);
                RectTransform feuille = Feuille(e);
                RectTransform ligne = Noeud(feuille, "LaboAshHorsVerre");
                Assert.AreSame(feuille, ligne.parent, "hors de la liste défilante");
                Assert.Greater(Bornes(e, ligne).bas, Bornes(e, Noeud(feuille, "Btn_AcheterLeLocal")).haut - 1f, "au-dessus du bouton d'achat");
                Assert.Greater(ligne.rect.height, 0f, "la ligne prend sa place");
                ToutEstDansLEcran(e, "35 × 3, labo spécialisé hors du Verre");
                Assert.IsTrue(e.AchatActionnable, "l'achat reste permis");

                ProductionClickSupport.Click(Atteignable(e, "Type_lab"));
                yield return null; yield return null;
                CollectionAssert.DoesNotContain(Textes(e), MotHorsVerre, "revenir à `lab` retire la ligne");
            }
        }

        // ───────────────────────────── M : le shell, les mots ─────────────────────────────

        [Test]
        public void M1_LeShell_MappeActionOutcome_VersResultatDAchat()
        {
            ResultatDAchat ok = AppShell.DepuisLeResultat(new ActionOutcome { Ok = true, ResultId = "uuid-1", Message = "ok" });
            Assert.IsTrue(ok.Reussi);
            Assert.AreEqual("uuid-1", ok.BuildingId);
            var vars = new Dictionary<string, string> { { "ressource", "argent" } };
            ResultatDAchat ko = AppShell.DepuisLeResultat(new ActionOutcome { Ok = false, ResultId = "ne-doit-pas-passer", CleI18n = "error.funds.insufficient", Variables = vars, Message = "m" });
            Assert.IsFalse(ko.Reussi);
            Assert.IsNull(ko.BuildingId, "un refus ne porte pas d'identité de bâtiment");
            Assert.AreEqual("error.funds.insufficient", ko.CleI18n);
            Assert.AreSame(vars, ko.Variables);
            Assert.IsFalse(AppShell.DepuisLeResultat(null).Reussi, "pas de réponse ⇒ un refus, jamais un succès");
        }

        [Test]
        public void M2_LesSixMots_ALOctet_EtLaTypographie_EtChaqueMotLitSaCle()
        {
            var mots = new (string cle, string fr, System.Func<string> mot)[]
            {
                (AchatDuLocal.CleBouton, "Acheter un local", () => AchatDuLocal.MotBouton),
                (AchatDuLocal.CleCout, "Coûte de l\u2019argent et votre décision de structure du jour\u202f; il s\u2019ouvre ensuite depuis sa fiche, et en demandera une autre, demain.", () => AchatDuLocal.MotCout),
                (AchatDuLocal.CleSucces, "Local acheté. Reste à l\u2019ouvrir, depuis sa fiche.", () => AchatDuLocal.MotSucces),
                (AchatDuLocal.CleEchec, "L\u2019achat n\u2019a pas abouti", () => AchatDuLocal.MotEchec),
                (AchatDuLocal.CleSansParcelle, "Aucune parcelle libre dans ce quartier.", () => AchatDuLocal.MotSansParcelle),
                (AchatDuLocal.CleRienNOuvre, "Rien ne s\u2019ouvre dans ce quartier.", () => AchatDuLocal.MotRienNOuvre),
            };
            Assert.AreEqual(6, mots.Select(m => m.cle).Distinct().Count(), "six clés distinctes");
            foreach (var m in mots)
            {
                Assert.AreEqual(m.fr, m.mot(), m.cle + " : le repli FR, à l'octet de la page-codeur B5");
                Assert.IsTrue(m.cle.StartsWith("immobilier.geste."), m.cle);
                Assert.IsFalse(m.fr.Contains("'"), "R1 : aucune apostrophe droite — " + m.cle);
                Assert.IsFalse(m.fr.Contains(" ;"), "R4 : jamais une espace ordinaire devant « ; » — " + m.cle);
                // LA CLÉ ÉCRITE AU SITE EST CELLE DE LA CONSTANTE : une valeur SERVIE sous cette clé gagne sur le repli
                I18nCatalog.ChargerPourTest("en", new Dictionary<string, string> { { m.cle, "servi:" + m.cle } });
                Assert.AreEqual("servi:" + m.cle, m.mot(), "le mot lit la clé " + m.cle);
                I18nCatalog.Oublier();
            }
            Assert.AreEqual(1, mots[1].fr.Count(c => c == '\u202f'), "un seul U+202F, devant le point-virgule de la ligne de coût");
        }

        [Test]
        public void M3_LaBande_ParLeMotServiDeSonDomaine_JamaisLaValeurBrute()
        {
            Assert.AreEqual("petits frais", AchatDuLocal.MotDeLaBande("MINOR"));
            Assert.AreEqual("frais moyens", AchatDuLocal.MotDeLaBande("MODERATE"));
            Assert.AreEqual("gros frais", AchatDuLocal.MotDeLaBande("MAJOR"));
            I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string> { { "building.repair_cost.moderate", "servi" } });
            Assert.AreEqual("servi", AchatDuLocal.MotDeLaBande("MODERATE"), "la clé servie gagne");
            Assert.AreNotEqual("HUGE", AchatDuLocal.MotDeLaBande("HUGE"), "hors domaine : le mot de la famille, jamais la valeur brute");
            Assert.AreNotEqual("NONE", AchatDuLocal.MotDeLaBande("NONE"), "NONE n'est pas dans le domaine de l'achat (MINOR | MODERATE | MAJOR)");
            Assert.AreEqual("—", AchatDuLocal.MotDeLaBande(null), "aucune bande servie : le tiret de la famille");
        }

        // ───────────────────────────── R : le RENDU du panneau (pixels) ─────────────────────────────
        // Juge visuel du 21/12 : ①-4 (un libellé de la ville se lisait À TRAVERS le panneau), ①-5 (lignes = barres grises sans bord), ①-6 (la ligne choisie à 2,86:1).
        // Une garde sur les PARAMÈTRES (α de la plaque, α du fond) ne prouve rien — Unity compose en LINÉAIRE : α 0,965 laisse passer (50,52,56) d'un blanc de 238, α 0,24 de crème
        // rend 2,86:1 sous l'or. On RENDRE le panneau (canvas monde 1080×2400, caméra ortho 1 u = 1 px) et on lit les pixels.

        private static float LuminanceWcag(Color32 c)
        {
            float Lin(int u) { float v = u / 255f; return v <= 0.04045f ? v / 12.92f : Mathf.Pow((v + 0.055f) / 1.055f, 2.4f); }
            return 0.2126f * Lin(c.r) + 0.7152f * Lin(c.g) + 0.0722f * Lin(c.b);
        }

        private static float Contraste(Color32 a, Color32 b)
        {
            float la = LuminanceWcag(a), lb = LuminanceWcag(b);
            return (Mathf.Max(la, lb) + 0.05f) / (Mathf.Min(la, lb) + 0.05f);
        }

        /// <summary>Le rect monde → pixels de la cible (la caméra de mesure : 1 unité de canvas = 1 px, origine en bas à gauche).</summary>
        private static RectInt EnPixels(Camera cam, RectTransform rt)
        {
            var coins = new Vector3[4];
            rt.GetWorldCorners(coins);
            Vector3 a = cam.WorldToScreenPoint(coins[0]), b = cam.WorldToScreenPoint(coins[2]);
            int x0 = Mathf.RoundToInt(Mathf.Min(a.x, b.x)), y0 = Mathf.RoundToInt(Mathf.Min(a.y, b.y));
            return new RectInt(x0, y0, Mathf.RoundToInt(Mathf.Abs(b.x - a.x)), Mathf.RoundToInt(Mathf.Abs(b.y - a.y)));
        }

        [UnityTest]
        public IEnumerator R1_LePanneauRendu_EstOpaque_SesLignesOntUnBord_EtLaChoisieEstLisible()
        {
            const int L = 1080, H = 2400;
            var cvGo = new GameObject("CanvasDeMesure", typeof(RectTransform), typeof(Canvas));
            montes.Add(cvGo);
            Canvas canvas = cvGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            var cvRt = (RectTransform)cvGo.transform;
            cvRt.sizeDelta = new Vector2(L, H);
            cvRt.position = Vector3.zero;
            var camGo = new GameObject("CamMesure", typeof(Camera));
            montes.Add(camGo);
            Camera cam = camGo.GetComponent<Camera>();
            cam.orthographic = true; cam.orthographicSize = H / 2f; cam.nearClipPlane = 0.1f; cam.farClipPlane = 100f;
            camGo.transform.position = new Vector3(0f, 0f, -10f);
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.black;
            var rt = new RenderTexture(L, H, 24, RenderTextureFormat.ARGB32);
            cam.targetTexture = rt;
            canvas.worldCamera = cam;

            DistrictInteriorScreenController e = Monter(Interieur(true, new[] { Option("lab", "MODERATE"), Option("stash", "MINOR") }), cvGo.transform);
            Ouvrir(e);
            // la SONDE : un aplat BLANC posé JUSTE sous le panneau (frère juste avant lui : ni le fond ni le sol de la ville ne la recouvrent) — tout ce qui se lit à travers la plaque, on le voit
            Transform panneau = e.ScreenRoot.Find("AchatDuLocal");
            var sonde = new GameObject("SondeBlanche", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            sonde.transform.SetParent(e.ScreenRoot, false);
            sonde.transform.SetSiblingIndex(panneau.GetSiblingIndex());
            var sRt = (RectTransform)sonde.transform;
            sRt.anchorMin = Vector2.zero; sRt.anchorMax = Vector2.one; sRt.offsetMin = sRt.offsetMax = Vector2.zero;
            sonde.GetComponent<Image>().color = Color.white;
            sonde.GetComponent<Image>().raycastTarget = false;

            Canvas.ForceUpdateCanvases();
            yield return null;
            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)e.ScreenRoot);
            Canvas.ForceUpdateCanvases();
            yield return null; yield return null;
            cam.Render();
            RenderTexture avant = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(L, H, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, L, H), 0, 0);
            tex.Apply();
            RenderTexture.active = avant;
            Color32[] px = tex.GetPixels32();
            Object.DestroyImmediate(tex);
            Color32 Pixel(int x, int y) => px[Mathf.Clamp(y, 0, H - 1) * L + Mathf.Clamp(x, 0, L - 1)];

            // ── ①-4 : rien ne se lit À TRAVERS la plaque. Bande de marge basse du panneau (aucune encre dessus), sur une sonde blanche.
            RectInt plaque = EnPixels(cam, (RectTransform)e.ScreenRoot.Find("AchatDuLocal"));
            Assert.Greater(plaque.width, L / 2, "précondition : le panneau est mesuré (large)");
            Color32 dessus = Pixel(plaque.xMin + plaque.width / 2, plaque.yMax + 40);
            Assert.GreaterOrEqual(Mathf.Min(dessus.r, Mathf.Min(dessus.g, dessus.b)), 240, "contrôle positif : au-dessus du panneau, la sonde BLANCHE se rend blanche (l'instrument voit ce qu'il y a dessous)");
            int traversants = 0, total = 0;
            for (int y = plaque.yMin + 6; y < plaque.yMin + 30; y++)
                for (int x = plaque.xMin + 30; x < plaque.xMax - 30; x++)
                {
                    total++;
                    Color32 c = Pixel(x, y);
                    if (Mathf.Max(c.r, Mathf.Max(c.g, c.b)) > 30) traversants++;   // la plaque est (8,13,23) ; à α 0,965 le blanc dessous remonte à (50,52,56)
                }
            Assert.Greater(total, 1000, "anti-vacuité : la bande mesurée est assez large");
            Assert.AreEqual(0, traversants, "des pixels de la plaque laissent passer ce qui est dessous (" + traversants + " / " + total + ")");

            // ── ①-5 / ①-6 : chaque ligne de type a un BORD, et son encre est lisible (≥ 4,5:1) — la choisie comme celle au repos.
            foreach (string nom in new[] { "Type_lab", "Type_stash" })
            {
                var ligne = (RectTransform)Bouton(e, nom).transform;
                RectInt r = EnPixels(cam, ligne);
                var compte = new Dictionary<Color32, int>();
                for (int y = r.yMin + 8; y < r.yMax - 8; y++)
                    for (int x = r.xMin + 8; x < r.xMax - 8; x++)
                    {
                        Color32 c = Pixel(x, y);
                        compte.TryGetValue(c, out int n); compte[c] = n + 1;
                    }
                Color32 fond = compte.OrderByDescending(k => k.Value).First().Key;
                Color32 encre = fond; float meilleur = 0f;
                foreach (Color32 c in compte.Keys) { float k = Contraste(c, fond); if (k > meilleur) { meilleur = k; encre = c; } }
                Assert.GreaterOrEqual(Contraste(encre, fond), 4.5f, nom + " : l'encre " + encre + " sur " + fond + " = " + Contraste(encre, fond).ToString("0.00") + ":1, sous le plancher 4,5:1");
                float plusLoin = 0f; Color32 bord = fond;
                for (int x = r.xMin; x <= r.xMin + 6; x++)   // le bord fait 1 px CSS (≈ 3,6 px) : on balaie ses premiers pixels, pas un seul
                {
                    Color32 c = Pixel(x, r.yMin + r.height / 2);
                    float d = Filets.Distance255(new Color(c.r / 255f, c.g / 255f, c.b / 255f), new Color(fond.r / 255f, fond.g / 255f, fond.b / 255f));
                    if (d > plusLoin) { plusLoin = d; bord = c; }
                }
                Assert.Greater(plusLoin, 8f, nom + " : un BORD se voit autour de la ligne (le plus écarté du fond " + fond + " : " + bord + ")");
            }
            cam.targetTexture = null;
            rt.Release();
            Object.DestroyImmediate(rt);
        }

        // ───────────────────────────── B : le panneau sur un TÉLÉPHONE (spec « panneau borné », 23/12) ─────────────────────────
        // Le monde réel a 33 à 79 parcelles et 6 à 9 types par quartier : la feuille dépasse l'écran vers le HAUT. Trois mondes :
        // 35 × 7 (le joueur neuf), 63 × 9, 77 × 6. Les nœuds du correctif (`Choix`, `ChoixContenu`) sont cherchés PAR LEUR NOM.

        private static readonly string[] TypesDuMonde =
            { "grow_house", "lab", "distribution_hub", "money_holding", "front_shop", "cash_safehouse", "dealer_spot_front", "stash", "workshop" };

        /// <summary>`n` parcelles sur la grille servie (10 colonnes), aucun bâtiment, `t` types distincts.</summary>
        private static DistrictInteriorDto Quartier(int n, int t) => new DistrictInteriorDto
        {
            district = "district-1", district_id = 1, profile = "lattice", name_canonical = "Test", bank_side = "north", day_phase = "NIGHT",
            grid = new DistrictInteriorGridDto { width = 10, height = (n + 9) / 10 },
            blocks = Enumerable.Range(1, n).Select(i => new DistrictInteriorBlockDto { block_id = i, x = (i - 1) % 10, y = (i - 1) / 10 }).ToArray(),
            buildings = new DistrictInteriorBuildingDto[0],
            purchase_options = TypesDuMonde.Take(t).Select(x => Option(x, "MODERATE")).ToArray(),
            PurchaseOptionsServies = true,
        };

        private static DistrictInteriorScreenController MonterSur(TelephoneDebout tel, DistrictInteriorDto dto)
        {
            DistrictInteriorScreenController e = tel.Monter<DistrictInteriorScreenController>();
            e.Render(dto);
            return e;
        }

        private static RectTransform Feuille(DistrictInteriorScreenController e)
        {
            Transform f = e.ScreenRoot.Find("AchatDuLocal");
            Assert.IsNotNull(f, "le panneau d'achat est ouvert");
            return (RectTransform)f;
        }

        private static RectTransform Noeud(Transform sous, string nom)
        {
            RectTransform t = sous.GetComponentsInChildren<RectTransform>(true).FirstOrDefault(x => x.name == nom);
            Assert.IsNotNull(t, "nœud « " + nom + " » introuvable sous « " + sous.name + " »");
            return t;
        }

        /// <summary>(bas, haut) de `element` depuis le BAS de la racine de l'écran, en unités.</summary>
        private static (float bas, float haut) Bornes(DistrictInteriorScreenController e, RectTransform element)
        {
            var racine = (RectTransform)e.ScreenRoot;
            var coins = new Vector3[4];
            element.GetWorldCorners(coins);
            return (racine.InverseTransformPoint(coins[0]).y - racine.rect.yMin, racine.InverseTransformPoint(coins[1]).y - racine.rect.yMin);
        }

        /// <summary>B1 — tout est entre les deux marges du chrome, et le bouton d'achat reçoit le doigt.</summary>
        private static void ToutEstDansLEcran(DistrictInteriorScreenController e, string monde)
        {
            RectTransform feuille = Feuille(e);
            float plafond = ((RectTransform)e.ScreenRoot).rect.height - ShellChrome.TopInsetPx;
            Assert.LessOrEqual(Bornes(e, feuille).haut, plafond + 1f, $"B1 ({monde}) : le haut de la feuille passe sous le bandeau ou sort de l'écran");
            Assert.LessOrEqual(Bornes(e, feuille).haut, Bornes(e, Noeud((RectTransform)e.ScreenRoot, "DistrictTitle")).bas + 1f, $"B1 ({monde}) : la feuille recouvre le nom du quartier");
            foreach (string nom in new[] { "Titre", "Cout", "Btn_AcheterLeLocal" })
            {
                (float bas, float haut) = Bornes(e, Noeud(feuille, nom));
                Assert.GreaterOrEqual(bas, ShellChrome.BottomInsetPx - 1f, $"B1 ({monde}) : « {nom} » passe sous le dock");
                Assert.LessOrEqual(haut, plafond + 1f, $"B1 ({monde}) : « {nom} » passe sous le bandeau ou sort de l'écran");
            }
            RectTransform cta = Noeud(feuille, "Btn_AcheterLeLocal");
            GameObject touche = TelephoneDebout.PremierTouche(TelephoneDebout.Centre(cta));
            Assert.IsNotNull(touche, $"B1 ({monde}) : rien au centre du bouton d'achat");
            Assert.IsTrue(touche.transform.IsChildOf(cta), $"B1 ({monde}) : le premier touché au centre du bouton d'achat est « {touche.name} »");
        }

        private static (ScrollRect defilement, RectTransform fenetre, RectTransform contenu) Choix(DistrictInteriorScreenController e)
        {
            RectTransform fenetre = Noeud(Feuille(e), "Choix");
            ScrollRect sr = fenetre.GetComponent<ScrollRect>();
            Assert.IsNotNull(sr, "« Choix » défile (ScrollRect)");
            return (sr, fenetre, Noeud(fenetre, "ChoixContenu"));
        }

        /// <summary>Le point d'écran au milieu du vide entre le 1ᵉʳ et le 2ᵉ bouton de type.</summary>
        private static Vector2 EntreDeuxTypes(DistrictInteriorScreenController e)
        {
            RectTransform a = Noeud(Feuille(e), "Type_" + TypesDuMonde[0]), b = Noeud(Feuille(e), "Type_" + TypesDuMonde[1]);
            var ca = new Vector3[4]; var cb = new Vector3[4];
            a.GetWorldCorners(ca); b.GetWorldCorners(cb);
            return new Vector2(TelephoneDebout.Centre(a).x, (ca[0].y + cb[1].y) * 0.5f);
        }

        private static void GlisserToutLeCache(TelephoneDebout tel, ScrollRect sr, RectTransform fenetre, RectTransform contenu, float sens)
        {
            float cache = contenu.rect.height - fenetre.rect.height;
            Assert.Greater(cache, 0f, "anti-vacuité : la liste déborde de sa fenêtre");
            ProductionClickSupport.Glisser(sr, new Vector2(0f, sens * (cache * tel.Toile.scaleFactor + 2f)));
            Canvas.ForceUpdateCanvases();
        }

        /// <summary>La puce est entière dans la fenêtre et reçoit le doigt ; rend son bouton.</summary>
        private static Button Atteignable(DistrictInteriorScreenController e, string nom)
        {
            var (_, fenetre, _) = Choix(e);
            RectTransform puce = Noeud(fenetre, nom);
            Assert.IsTrue(TelephoneDebout.DansLaFenetre(fenetre, puce), $"« {nom} » n'est pas entier dans la fenêtre");
            GameObject touche = TelephoneDebout.PremierTouche(TelephoneDebout.Centre(puce));
            Assert.IsNotNull(touche, $"rien au centre de « {nom} »");
            Assert.IsTrue(touche.transform.IsChildOf(puce), $"le premier touché au centre de « {nom} » est « {touche.name} »");
            return puce.GetComponent<Button>();
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator B1_LePanneau_TientDansLeTelephone([Values(1920, 2400)] int hauteur, [Values(0, 1, 2)] int monde)
        {
            var (n, t) = Mondes[monde];
            using (var tel = new TelephoneDebout(hauteur))
            {
                yield return null;
                DistrictInteriorScreenController e = MonterSur(tel, Quartier(n, t));
                yield return null; yield return null;
                tel.AssertPose("DistrictInteriorRoot");
                e.OuvrirAchat();
                yield return null; yield return null;

                ToutEstDansLEcran(e, $"{n} × {t} à {hauteur}");
                if (hauteur != 1920) yield break;
                var (_, fenetre, contenu) = Choix(e);
                Assert.Greater(contenu.rect.height, fenetre.rect.height, "B1, anti-vacuité : à 1920 la fenêtre `Choix` déborde");
                RectTransform feuille = Feuille(e);
                var racine = (RectTransform)e.ScreenRoot;
                float libre = racine.rect.height - ShellChrome.TopInsetPx - ShellChrome.BottomInsetPx - 2f * EchelleMaquette.Px(12f, racine);
                float reste = feuille.rect.height - fenetre.rect.height;
                Assert.Less(reste, libre, "B1, anti-vacuité : ce qui ne défile pas tient à l'écran");
            }
        }

        private static readonly (int n, int t)[] Mondes = { (35, 7), (63, 9), (77, 6) };

        /// <summary>B2 — tout s'atteint au doigt (là où la liste déborde : les trois mondes à 1920, les deux grands à 2400).</summary>
        [UnityTest, Timeout(120000)]
        public IEnumerator B2_ToutSAtteintAuDoigt([Values(1920, 2400)] int hauteur, [Values(0, 1, 2)] int monde)
        {
            var (n, t) = Mondes[monde];
            if (hauteur == 2400 && monde == 0) yield break;   // 35 × 7 tient à 2400 : un glissé n'y prouverait rien
            using (var tel = new TelephoneDebout(hauteur))
            {
                yield return null;
                DistrictInteriorScreenController e = MonterSur(tel, Quartier(n, t));
                yield return null; yield return null;
                tel.AssertPose("DistrictInteriorRoot");
                e.OuvrirAchat();
                e.ChoisirLeType(TypesDuMonde[1]);   // le 1ᵉʳ type n'est plus le choisi : le retour en haut devra le rechoisir
                yield return null; yield return null;

                var (sr, fenetre, contenu) = Choix(e);
                Assert.AreSame(fenetre.gameObject, TelephoneDebout.QuiGlisse(EntreDeuxTypes(e)), "B2 : un glissé parti d'entre deux types fait défiler la liste");
                GlisserToutLeCache(tel, sr, fenetre, contenu, 1f);
                ProductionClickSupport.Click(Atteignable(e, "Parcelle_" + n));
                Assert.AreEqual(n, e.AchatBlocChoisi, "B2 : la dernière parcelle se choisit");
                yield return null; yield return null;

                (sr, fenetre, contenu) = Choix(e);
                GlisserToutLeCache(tel, sr, fenetre, contenu, -1f);
                ProductionClickSupport.Click(Atteignable(e, "Type_" + TypesDuMonde[0]));
                Assert.AreEqual(TypesDuMonde[0], e.AchatTypeChoisi, "B2 : le premier type se choisit");
            }
        }

        /// <summary>B3 — le choix ne renvoie pas en haut de la liste.</summary>
        [UnityTest, Timeout(120000)]
        public IEnumerator B3_LeChoix_GardeLaPosition([Values(1920, 2400)] int hauteur, [Values(0, 1, 2)] int monde)
        {
            var (n, t) = Mondes[monde];
            if (hauteur == 2400 && monde == 0) yield break;
            using (var tel = new TelephoneDebout(hauteur))
            {
                yield return null;
                DistrictInteriorScreenController e = MonterSur(tel, Quartier(n, t));
                yield return null; yield return null;
                e.OuvrirAchat();
                yield return null; yield return null;

                var (sr, fenetre, contenu) = Choix(e);
                GlisserToutLeCache(tel, sr, fenetre, contenu, 1f);
                float avant = contenu.anchoredPosition.y;
                Assert.Greater(avant, 1f, "B3, anti-vacuité : la liste a bien défilé");
                ProductionClickSupport.Click(Atteignable(e, "Parcelle_" + n));
                yield return null; yield return null;

                (sr, fenetre, contenu) = Choix(e);
                Assert.AreEqual(avant, contenu.anchoredPosition.y, 1f, "B3 : la position du contenu survit au choix");
                Atteignable(e, "Parcelle_" + n);
            }
        }

        /// <summary>B4 — un petit monde ne change pas : ni course, ni indice, la feuille à sa hauteur préférée.</summary>
        [UnityTest, Timeout(120000)]
        public IEnumerator B4_UnPetitMonde_NeChangePas()
        {
            using (var tel = new TelephoneDebout(1920))
            {
                yield return null;
                DistrictInteriorScreenController e = MonterSur(tel, Quartier(2, 2));
                yield return null; yield return null;
                e.OuvrirAchat();
                yield return null; yield return null;

                var (_, fenetre, _) = Choix(e);
                ListeDefilante l = fenetre.GetComponent<ListeDefilante>();
                Assert.IsNotNull(l, "B4 : la fenêtre porte la ListeDefilante");
                l.Rafraichir();
                Assert.IsNotNull(l.Fondu);
                Assert.IsNotNull(l.Pouce);
                Assert.IsFalse(l.ContenuDepasse, "B4 : deux parcelles et deux types tiennent");
                Assert.AreEqual(0f, l.OpaciteCourante, "B4 : aucun fondu");
                RectTransform feuille = Feuille(e);
                Assert.AreEqual(LayoutUtility.GetPreferredHeight(feuille), feuille.rect.height, 1f, "B4 : la feuille a la hauteur de son contenu");
            }
        }

        /// <summary>B5 — la phrase de refus (longue) tient : la borne suit le contenu APRÈS la construction.</summary>
        [UnityTest, Timeout(120000)]
        public IEnumerator B5_UnLongRefus_TientDansLeTelephone()
        {
            const string cle = "error.core_loops.structural_cap_exhausted";
            string phrase = string.Join(" ", Enumerable.Repeat("refus servi", 17)).Substring(0, 200);
            using (var tel = new TelephoneDebout(1920))
            {
                yield return null;
                I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string> { { cle, phrase } });
                DistrictInteriorScreenController e = MonterSur(tel, Quartier(35, 7));
                e.AcheteurPourTest = new FauxAcheteur { Reponse = new ResultatDAchat { Reussi = false, CleI18n = cle } };
                yield return null; yield return null;
                e.OuvrirAchat();
                yield return null; yield return null;

                ProductionClickSupport.Click(Noeud(Feuille(e), "Btn_AcheterLeLocal").GetComponent<Button>());
                Assert.AreEqual(phrase, e.AchatPhrase, "B5, précondition : la longue phrase est à l'écran");
                yield return null; yield return null;
                ToutEstDansLEcran(e, "35 × 7 après un refus");
            }
        }

        /// <summary>B6 — la 5ᵉ colonne de puces est entière.</summary>
        [UnityTest, Timeout(120000)]
        public IEnumerator B6_LaCinquiemeColonne_EstEntiere()
        {
            using (var tel = new TelephoneDebout(1920))
            {
                yield return null;
                DistrictInteriorScreenController e = MonterSur(tel, Quartier(35, 7));
                yield return null; yield return null;
                e.OuvrirAchat();
                yield return null; yield return null;

                var (_, fenetre, _) = Choix(e);
                var coins = new Vector3[4];
                Noeud(fenetre, "Parcelle_5").GetWorldCorners(coins);
                Assert.LessOrEqual(fenetre.InverseTransformPoint(coins[2]).x, fenetre.rect.xMax + 0.5f, "B6 : le masque tranche la 5ᵉ puce");
            }
        }

        /// <summary>B7 — la ville ne bouge pas sous la liste : un glissé parti entre deux boutons appartient à l'UI.</summary>
        [UnityTest, Timeout(120000)]
        public IEnumerator B7_LaVilleNeBougePas_SousLaListe()
        {
            System.Reflection.MethodInfo surLUI = typeof(DistrictMapNavigation).GetMethod("IsOverInteractiveUI",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            Assert.IsNotNull(surLUI, "B7 : DistrictMapNavigation.IsOverInteractiveUI introuvable");
            using (var tel = new TelephoneDebout(1920))
            {
                yield return null;
                DistrictInteriorScreenController e = MonterSur(tel, Quartier(35, 7));
                yield return null; yield return null;
                e.OuvrirAchat();
                yield return null; yield return null;

                Vector2 point = EntreDeuxTypes(e);
                Assert.IsTrue((bool)surLUI.Invoke(null, new object[] { point }), "B7 : entre deux types, le geste appartient à l'UI");
                e.FermerAchat();
                yield return null;
                Assert.IsFalse((bool)surLUI.Invoke(null, new object[] { point }), "B7, contrôle : panneau fermé, la ville est saisissable au même point");
            }
        }
    }
}
