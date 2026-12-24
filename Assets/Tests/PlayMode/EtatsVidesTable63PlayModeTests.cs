using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using MafiaCleanCity.CityMap;
using MafiaCleanCity.I18n;

namespace MafiaCleanCity.Shell.Tests
{
    // ÉTATS VIDES — table 63 v2 de l'atelier (2026-09-26, client 34beb6e7), colonne « quand » à la lettre, écrans de CLIENT-1.
    //   B1  ① BLANCHIR, planque vide : une planque qui tient de l'argent passe avant une vide ; toutes vides ⇒ la vide, DÉCLARÉE vide
    //   B2  ① le mot : repli à l'octet de la table (espace insécable avant « : »), clé dérivée = la clé de la table
    [Category("EtatsVides")]
    public class EtatsVidesTable63PlayModeTests
    {
        [TearDown] public void TearDown() => I18nCatalog.Oublier();

        private static SafehouseDto P(string id, string charge) => new SafehouseDto { safehouse_id = id, load_bucket = charge };

        [Test]
        public void B1_ChoisirPlanque_LaPleinePasseAvantLaVide_ToutesVides_Declaree()
        {
            Assert.AreEqual(("b", false), DistrictInteriorScreenController.ChoisirPlanque(new[] { P("a", "EMPTY"), P("b", "LOW"), P("c", "FULL") }),
                "une planque qui tient de l'argent passe avant une vide");
            Assert.AreEqual(("a", true), DistrictInteriorScreenController.ChoisirPlanque(new[] { P("a", "EMPTY"), P("z", "EMPTY") }),
                "toutes vides : la première, déclarée vide");
            Assert.AreEqual(((string)null, false), DistrictInteriorScreenController.ChoisirPlanque(new SafehouseDto[0]), "aucune planque");
            Assert.AreEqual(("n", false), DistrictInteriorScreenController.ChoisirPlanque(new[] { null, P("", "LOW"), P("n", "NOMINAL") }),
                "entrées sans identifiant ignorées");
        }

        /// <summary>§G P4 (passe UX, 26/09) — COLLECTER, le bouton principal, n'est actif que s'il y a de quoi ramasser.</summary>
        [Test]
        public void C1_Collecter_ActifSeulementSIlYADeQuoiRamasser()
        {
            var hote = new UnityEngine.GameObject("District_C1", typeof(UnityEngine.RectTransform));
            try
            {
                var ecran = hote.AddComponent<DistrictInteriorScreenController>();
                DistrictInteriorBuildingDto B(string id, string recolte) => new DistrictInteriorBuildingDto
                {
                    building = id, block_id = 0, operational_type = "dealer_spot_front", conversion_band = "OPERATIONAL", shell_state = "STANDING",
                    condition_band = "SOUND", revenue_band = "IDLE", revenue_chain = "UNWIRED", activity_band = "IDLE", harvest_band = recolte,
                    lapse_phase_bucket = "WITHIN_WINDOW", maintenance_in_progress = false, lieutenant_ids = new string[0],
                };
                var rien = B("b-rien", "NOTHING");
                ecran.Render(new DistrictInteriorDto
                {
                    district = "district-1", district_id = 1, profile = "lattice", name_canonical = "Test", bank_side = "north",
                    grid = new DistrictInteriorGridDto { width = 1, height = 1 }, day_phase = "NIGHT",
                    blocks = new[] { new DistrictInteriorBlockDto { block_id = 0, x = 0, y = 0 } }, buildings = new[] { rien },
                });
                ecran.OuvrirFiche(rien);
                Assert.IsFalse(ecran.FicheCollecterActif, "« Rien » à collecter : COLLECTER n'est pas actif");
                var bouton = ecran.ScreenRoot.GetComponentsInChildren<UnityEngine.UI.Button>(true).First(x => x.gameObject.name == "Btn_COLLECTER");
                Assert.AreEqual(DistrictInteriorScreenController.CollecterEstompe, bouton.GetComponent<UnityEngine.CanvasGroup>().alpha, 0.001f, "estompé");
                foreach (string plein in new[] { "AVAILABLE", "FULL" })
                {
                    ecran.OuvrirFiche(B("b-" + plein, plein));
                    Assert.IsTrue(ecran.FicheCollecterActif, $"{plein} : COLLECTER actif");
                    Assert.AreEqual(1f, bouton.GetComponent<UnityEngine.CanvasGroup>().alpha, 0.001f, $"{plein} : plein");
                }
                ecran.OuvrirFiche(rien);
                Assert.IsFalse(ecran.FicheCollecterActif, "et redevient inactif (réversible)");

                // Le geste suit le TYPE (§G P4, suite) : COLLECTER seulement sur un point de vente, BLANCHIR seulement sur une façade.
                DistrictInteriorBuildingDto Typee(string type, string recolte)
                {
                    DistrictInteriorBuildingDto x = B("b-" + type, recolte);
                    x.operational_type = type;
                    return x;
                }
                ecran.OuvrirFiche(Typee("front_shop", "AVAILABLE"));
                Assert.IsFalse(ecran.FicheCollecterActif, "une façade n'est pas un point de vente : COLLECTER estompé, même « Prêt »");
                Assert.IsTrue(ecran.FicheBlanchirActif, "une façade : BLANCHIR actif");
                ecran.OuvrirFiche(Typee("lab", "NOTHING"));
                Assert.IsFalse(ecran.FicheCollecterActif, "un labo : COLLECTER estompé");
                Assert.IsTrue(ecran.FicheCuireActif, "un labo : la même case porte « Cuire », active");
                Assert.IsFalse(ecran.FicheBlanchirActif, "un labo : BLANCHIR estompé (§G : « BLANCHIR sur un labo »)");
                ecran.OuvrirFiche(Typee("dealer_spot_front", "FULL"));
                Assert.IsTrue(ecran.FicheCollecterActif, "un point de vente plein : COLLECTER actif");
                Assert.IsFalse(ecran.FicheBlanchirActif, "un point de vente : BLANCHIR estompé");

                // La tête touchable est SIGNALÉE : le titre souligné (§G P4, « rien ne le montre »).
                var titre = ecran.ScreenRoot.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true).First(x => x.gameObject.name == "Titre");
                Assert.IsTrue((titre.fontStyle & TMPro.FontStyles.Underline) != 0, "le titre de la fiche est souligné (la tête s'ouvre vers ②)");
                if (ecran.ScreenRoot != null) UnityEngine.Object.DestroyImmediate(ecran.ScreenRoot.gameObject);
            }
            finally { UnityEngine.Object.DestroyImmediate(hote); }
        }

        // ── « Cuire » sur la 1ʳᵉ case de la fiche ① ──────────────────────────────────────────────────────────────────

        private static readonly string[] TypesDeLaFiche =
            { "lab", "specialized_lab", "refinery", "press_house", "dealer_spot_front", "front_shop", "money_holding" };

        private sealed class FauxOuvreur : MafiaCleanCity.Shell.IOuvreurDeFicheOperationnelle
        {
            public readonly List<string> Ids = new List<string>();
            public bool OuvrirFicheOperationnelle(string buildingId) { Ids.Add(buildingId); return true; }
        }

        private static DistrictInteriorBuildingDto Fiche(string type, string recolte = "NOTHING") => new DistrictInteriorBuildingDto
        {
            building = System.Guid.NewGuid().ToString(), block_id = 0, operational_type = type, conversion_band = "OPERATIONAL", shell_state = "STANDING",
            condition_band = "SOUND", revenue_band = "IDLE", revenue_chain = "UNWIRED", activity_band = "IDLE", harvest_band = recolte,
            lapse_phase_bucket = "WITHIN_WINDOW", maintenance_in_progress = false, lieutenant_ids = new string[0],
        };

        /// <summary>Un écran de district rendu, détruit après `corps`.</summary>
        private static void AvecEcran(System.Action<DistrictInteriorScreenController> corps)
        {
            var hote = new UnityEngine.GameObject("District_Cuire", typeof(UnityEngine.RectTransform));
            DistrictInteriorScreenController ecran = null;
            try
            {
                ecran = hote.AddComponent<DistrictInteriorScreenController>();
                ecran.Render(new DistrictInteriorDto
                {
                    district = "district-1", district_id = 1, profile = "lattice", name_canonical = "Test", bank_side = "north",
                    grid = new DistrictInteriorGridDto { width = 1, height = 1 }, day_phase = "NIGHT",
                    blocks = new[] { new DistrictInteriorBlockDto { block_id = 0, x = 0, y = 0 } }, buildings = new[] { Fiche("lab") },
                });
                corps(ecran);
            }
            finally
            {
                if (ecran != null && ecran.ScreenRoot != null) UnityEngine.Object.DestroyImmediate(ecran.ScreenRoot.gameObject);
                UnityEngine.Object.DestroyImmediate(hote);
            }
        }

        private static UnityEngine.UI.Button Case(DistrictInteriorScreenController e, string nom) =>
            e.ScreenRoot.GetComponentsInChildren<UnityEngine.UI.Button>(true).First(x => x.gameObject.name == nom);

        private static string Mot(UnityEngine.UI.Button b) => b.GetComponentInChildren<TMPro.TextMeshProUGUI>(true).text;

        [Test]
        public void Cuire_B1_B2_LeMotEtLeGeste_SuiventChaqueOuverture() => AvecEcran(e =>
        {
            var ouvreur = new FauxOuvreur();
            e.OuvreurPourTest = ouvreur;
            DistrictInteriorBuildingDto labo = Fiche("lab");
            e.OuvrirFiche(labo);
            UnityEngine.UI.Button premiere = Case(e, "Btn_COLLECTER");
            Assert.AreEqual(Libelle.Gabarit("accueil.suite.cuire", "Cuire"), Mot(premiere));
            Assert.IsTrue(premiere.interactable);
            Assert.AreEqual(1f, premiere.GetComponent<UnityEngine.CanvasGroup>().alpha, 0.001f);
            e.OuvrirFiche(Fiche("dealer_spot_front"));
            Assert.AreEqual("COLLECTER", Mot(premiere), "le mot suit la fiche, pas la construction");
            Assert.IsFalse(premiere.interactable);
            e.OuvrirFiche(labo);
            premiere.onClick.Invoke();
            CollectionAssert.AreEqual(new[] { labo.building }, ouvreur.Ids, "un clic, un appel, avec le bâtiment de la fiche");
        });

        [Test]
        public void Cuire_B3_B5_LesDeuxRolesSExcluent_EtLaListeEstCelleDeLaCuisson() => AvecEcran(e =>
        {
            foreach (string type in TypesDeLaFiche)
            {
                Assert.AreEqual(MafiaCleanCity.Operational.BuildingCardController.Cuisine(type), DistrictInteriorScreenController.CuirePossible(type),
                    $"{type} : parité avec la cuisson de la fiche ②");
                e.OuvrirFiche(Fiche(type, "FULL"));
                Assert.IsFalse(e.FicheCollecterActif && e.FicheCuireActif, $"{type} : un seul rôle à la fois");
                Assert.AreEqual(DistrictInteriorScreenController.CuirePossible(type), e.FicheCuireActif, $"{type} : « Cuire »");
                Assert.AreEqual(type == "dealer_spot_front", e.FicheCollecterActif, $"{type} : COLLECTER");
            }
        });

        [Test]
        public void Cuire_B4_AmeliorerResteMasqueSurUnLabo_MontreSurUnLaboSpecialise() => AvecEcran(e =>
        {
            var attendu = new Dictionary<string, bool>
            {
                { "lab", false }, { "specialized_lab", true }, { "refinery", false }, { "press_house", false },
                { "dealer_spot_front", false }, { "front_shop", false }, { "money_holding", true },
            };
            foreach (string type in TypesDeLaFiche)
            {
                e.OuvrirFiche(Fiche(type));
                Assert.AreEqual(attendu[type], Case(e, "Btn_AMÉLIORER").gameObject.activeSelf, type);
            }
        });

        /// <summary>Lot C1-8a — COLLECTER et AMÉLIORER passent par `district.bloc.*`, et le mot se pose à l'OUVERTURE : un catalogue arrivé
        /// après la construction de la fiche est servi (posé à la construction seule, il resterait en français).</summary>
        [Test]
        public void C8a_CollecterEtAmeliorer_LisentLeCatalogueALOuverture() => AvecEcran(e =>
        {
            I18nCatalog.ChargerPourTest("en", new Dictionary<string, string>
            {
                { "district.bloc.collecter", "COLLECT" }, { "district.bloc.ameliorer", "UPGRADE" },
            });
            e.OuvrirFiche(Fiche("dealer_spot_front", "FULL"));
            Assert.AreEqual("COLLECT", Mot(Case(e, "Btn_COLLECTER")));
            Assert.AreEqual("UPGRADE", Mot(Case(e, "Btn_AMÉLIORER")));
        });

        // ── CRICK-FICHE : la fiche ② d'une raffinerie et d'une presse ───────────────────────────────────────────────

        /// <summary>Rend la fiche ② SANS réseau et la donne à `corps`, puis la détruit.</summary>
        private static void AvecFicheQuiCuit(string type, string substance, System.Action<UnityEngine.GameObject> corps,
                                             string feu = "IDLE", bool operationnel = true)
        {
            var hote = new UnityEngine.GameObject("Fiche_Cuisson", typeof(UnityEngine.RectTransform), typeof(UnityEngine.Canvas));
            try
            {
                var fiche = hote.AddComponent<MafiaCleanCity.Operational.BuildingCardController>();
                fiche.enabled = false;   // pas de `Start` : il se connecterait
                fiche.SetBaseUrl("http://127.0.0.1:9");
                fiche.SetMountParent(hote.transform);
                fiche.RendrePourTest(new MafiaCleanCity.Operational.BuildingCardDto
                    {
                        building = "b-1", setup_state = operationnel ? "OPERATIONAL" : "IN_SETUP", cover_band = "WEAK", operational = operationnel, operational_type = type,
                        structural_state = "OPERATIONAL", seized_amount = "NONE", repair_cost = "NONE", raid_risk = "LOW", lab_tier_band = "NONE",
                    },
                    new MafiaCleanCity.Operational.StorageDto { building = "b-1", substance_type = substance, product_band = "NONE" },
                    feu == null ? null : new MafiaCleanCity.Operational.LabCookDto { building = "b-1", substance_type = substance, cook_stage_band = feu },
                    new MafiaCleanCity.Operational.GetOperationalPrecursorsResponseDto { building = "b-1", stock_band = "LOW", cook_blocker = "NONE" },
                    lieutenant: new MafiaCleanCity.Operational.LieutenantRowDto { lieutenant_id = "lt-1", name = "Lt. Vesk", archetype = "COOK" });
                corps(hote);
            }
            finally { UnityEngine.Object.DestroyImmediate(hote); }
        }

        private static bool Porte(UnityEngine.GameObject racine, string nom) =>
            racine.GetComponentsInChildren<UnityEngine.Transform>(true).Any(t => t.name == nom);

        private static string[] Textes(UnityEngine.GameObject racine) =>
            racine.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true).Select(t => t.text).ToArray();

        [TestCase("refinery", "CRICK", "le feu", "Allumer le feu")]
        [TestCase("press_house", "HUSH", "la presse", "Lancer la presse")]
        public void Cuisson_RaffinerieEtPresse_LignesDEtat_TroisEchelles_EtLeGeste(string type, string substance, string echelle, string geste)
        {
            I18nCatalog.Oublier();   // les replis français
            AvecFicheQuiCuit(type, substance, f =>
            {
                foreach (string ligne in new[] { "Row_mise_en_place", "Row_structure", "Row_le_feu", "Row_l_etagere", "Row_les_caisses", "Action_allumer_le_feu" })
                    Assert.IsTrue(Porte(f, ligne), $"{type} : {ligne}");
                CollectionAssert.Contains(Textes(f), echelle);
                CollectionAssert.Contains(Textes(f), geste);
            });
        }

        [TestCase("refinery")]
        [TestCase("press_house")]
        public void Cuisson_SubstanceNonServie_AucunBouton_UneLigneLeDit(string type)
        {
            I18nCatalog.Oublier();
            AvecFicheQuiCuit(type, "", f =>
            {
                Assert.IsFalse(Porte(f, "Action_allumer_le_feu"), "pas de substance, pas de bouton");
                Assert.AreEqual(1, Textes(f).Count(t => t == "La substance n’est pas arrivée. On ne cuit pas à l’aveugle."));
            });
        }

        /// <summary>`lab/:id` non lu : sur un bâtiment en service la ligne le dit ; en travaux (404 normal) elle se tait.</summary>
        [TestCase(true, 1)]
        [TestCase(false, 0)]
        public void Cuisson_NonLue_LaLigneSeulementSurUnBatimentEnService(bool operationnel, int lignes)
        {
            I18nCatalog.Oublier();
            AvecFicheQuiCuit("refinery", "CRICK", f =>
            {
                Assert.IsFalse(Porte(f, "Action_allumer_le_feu"), "cuisson non lue : aucun allumage");
                Assert.AreEqual(lignes, Textes(f).Count(t => t == "La substance n’est pas arrivée. On ne cuit pas à l’aveugle."));
            }, feu: null, operationnel: operationnel);
        }

        [TestCase("refinery", "CRICK", "cuve")]
        [TestCase("press_house", "HUSH", "presse")]
        public void Cuisson_EnCours_LaRepliqueNommeSonOutil(string type, string substance, string outil)
        {
            I18nCatalog.Oublier();
            AvecFicheQuiCuit(type, substance, f => CollectionAssert.Contains(Textes(f),
                "— et ne me lancez pas une deuxième " + outil + " tant que celle-là tourne."), feu: "MID");
        }

        [Test]
        public void Cuire_B6_B7_SansOuvreur_UnePhraseDansLaLangue_JamaisUnIdentifiant() => AvecEcran(e =>
        {
            I18nCatalog.ChargerPourTest("en", new Dictionary<string, string>
            {
                { "accueil.suite.cuire", "Cook" }, { "district.fiche.cuisson_indisponible_fiche", "§cooking" },
            });
            DistrictInteriorBuildingDto labo = Fiche("lab");
            e.OuvrirFiche(labo);
            UnityEngine.UI.Button premiere = Case(e, "Btn_COLLECTER");
            Assert.AreEqual("Cook", Mot(premiere));
            premiere.onClick.Invoke();
            var textes = e.ScreenRoot.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true).Select(t => t.text).ToArray();
            CollectionAssert.Contains(textes, "§cooking");
            Assert.IsFalse(textes.Any(t => t.Contains(labo.building)), "jamais l'identifiant à l'écran");

            // la clé absente de la table : c'est le REPLI qui parle — une phrase, jamais l'identifiant passé à sa place
            I18nCatalog.ChargerPourTest("en", new Dictionary<string, string> { { "accueil.suite.cuire", "Cook" } });
            premiere.onClick.Invoke();
            textes = e.ScreenRoot.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true).Select(t => t.text).ToArray();
            CollectionAssert.Contains(textes, "La cuisson ne s\u2019ouvre pas ici.");
            Assert.IsFalse(textes.Any(t => t.Contains(labo.building)), "le repli n'est pas l'identifiant");
        });

        [Test]
        public void B2_PlanqueVide_LeMotDeLaTable63()
        {
            I18nCatalog.Oublier();
            Assert.AreEqual("Rien à blanchir : la planque est vide.", DistrictInteriorScreenController.MessagePlanqueVide(),
                "repli à l'octet de la table 63 (espace insécable avant « : »)");
            I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string> { { "building.vide.rien_a_blanchir_la_planque_est_vide", "§vide" } });
            Assert.AreEqual("§vide", DistrictInteriorScreenController.MessagePlanqueVide(), "la clé dérivée EST la clé de la table");
        }
    }
}
