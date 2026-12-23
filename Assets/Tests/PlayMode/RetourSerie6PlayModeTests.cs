using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;
using MafiaCleanCity.CityMap;
using MafiaCleanCity.Operational;
using MafiaCleanCity.Operational.Tests;   // AdresseDuBackPlayModeTests.Racines
using MafiaCleanCity.Tests;               // ProductionClickSupport
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Shell.Tests
{
    // « REVENIR » EN SÉRIE 6 (passe UX du 2026-09-24, ARBITRAGES-user-2026-09-07 §C.14) — la flèche du bandeau est RETIRÉE ; on
    // revient par deux gestes sans chrome : (1) toucher l'onglet ACTIF du dock ramène à sa racine ; (2) le retour du système
    // (`AppShell.Depiler`, Android/`Escape`) dépile un niveau par appui. G2 : la fiche d'un bâtiment se referme en re-touchant le
    // bâtiment ou en touchant le sol.
    //   R1  depuis CHAQUE écran que le shell monte (les onglets de l'enum, chaque entrée RÉELLE du menu Plus, le district, sa fiche,
    //       une surimpression sur chacun, deux surimpressions empilées), des appuis successifs de retour mènent à la CARTE, dans
    //       l'ordre attendu ; et le toucher de l'Empire y mène en un geste. Aucun état ne rend la flèche.
    //   R2  toucher l'onglet actif, surimpression ouverte, ramène à la racine de CET onglet (pas à la carte)
    //   R3  garde de source : aucun `SetLeadingAction(…BackToMap…)` dans le code de production (contrôle positif fabriqué)
    //   G3  l'en-tête Famille n'a plus de « ‹ » à lui : le retour est dans la coque
    //   S1-S5 (passe v3 n°8) le retour DESSINÉ dans la coque : montré si et seulement si un appui ferait quelque chose, et il le fait
    //   G2  sur un district rendu : re-toucher le bâtiment ouvert referme (un autre bascule) ; toucher le sol referme ; toucher la
    //       fiche ne referme pas (les deux sens de `EstLeSol`)
    // R1-R3 sont SYNCHRONES (`[Test]`, une frame) : aucun `Start()` ne tourne, donc aucun locataire ne signe ni ne charge ; le seul
    // chemin qui part sur le réseau (l'intérieur du district, lancé par `EnterDistrict`) vise un port FERMÉ (`AdresseDuBack`).
    // ⚠️ Ce que R1 ne voit pas : un QUATRIÈME chemin de montage de racine (hors `ActivateTab`, `EnterDistrict`, le menu Plus) — il
    //    passerait par `ConstruireLocataire` sans poser la racine ; la population est celle des trois chemins d'aujourd'hui.
    [Category("RetourSerie6")]
    public class RetourSerie6PlayModeTests
    {
        private const string PortFerme = "http://127.0.0.1:9";

        private GameObject shellGo, hote;
        private AppShell shell;
        private HashSet<GameObject> racinesAvant;

        [SetUp]
        public void SetUp()
        {
            racinesAvant = new HashSet<GameObject>(AdresseDuBackPlayModeTests.Racines());
            AdresseDuBack.PoserPourTest(PortFerme);
        }

        [TearDown]
        public void TearDown()
        {
            if (shell != null && shell.ShellCanvas != null) Object.DestroyImmediate(shell.ShellCanvas.gameObject);
            if (shellGo != null) Object.DestroyImmediate(shellGo);
            if (hote != null) Object.DestroyImmediate(hote);
            shell = null; shellGo = null; hote = null;
            if (racinesAvant != null)
                foreach (GameObject g in AdresseDuBackPlayModeTests.Racines().Where(g => g != null && !racinesAvant.Contains(g)).ToList())
                    Object.DestroyImmediate(g);   // le Canvas du district nu, l'EventSystem du shell
            racinesAvant = null;
            AdresseDuBack.Oublier();
            EtatPublieParLeShell.RendrePourTest();
            MafiaCleanCity.I18n.I18nCatalog.Oublier();
        }

        // ── fabriques ──────────────────────────────────────────────────────────────────────────────────────────────────

        private static DistrictInteriorBuildingDto Batiment(string id, int bloc) => new DistrictInteriorBuildingDto
        {
            building = id, block_id = bloc, operational_type = "front_shop", conversion_band = "OPERATIONAL", shell_state = "STANDING",
            condition_band = "SOUND", revenue_band = "IDLE", revenue_chain = "UNWIRED", activity_band = "IDLE",
            lapse_phase_bucket = "WITHIN_WINDOW", maintenance_in_progress = false, lieutenant_ids = new string[0],
        };

        /// <summary>Un district au profil `verge` : il a un FOND, donc une navigation (`DistrictMapNavigation`) — sans elle, aucun
        /// toucher du sol n'est signalé.</summary>
        private static DistrictInteriorDto Verge(params DistrictInteriorBuildingDto[] batiments)
        {
            var blocs = new DistrictInteriorBlockDto[batiments.Length];
            for (int i = 0; i < batiments.Length; i++) blocs[i] = new DistrictInteriorBlockDto { block_id = i, x = i, y = 0 };
            return new DistrictInteriorDto
            {
                district = "district-16", district_id = 16, profile = "verge", name = "La Lisière", name_canonical = "Test",
                bank_side = "north", grid = new DistrictInteriorGridDto { width = batiments.Length, height = 1 },
                blocks = blocs, buildings = batiments, day_phase = "NIGHT",
            };
        }

        private AppShell NouveauShell()
        {
            shellGo = new GameObject("AppShell_RetourSerie6");
            shell = shellGo.AddComponent<AppShell>();
            return shell;
        }

        private DistrictInteriorScreenController DistrictMonte() =>
            shell.MountedTenantType == typeof(DistrictInteriorScreenController) && shell.MountedTenantGameObject != null
                ? shell.MountedTenantGameObject.GetComponent<DistrictInteriorScreenController>() : null;

        /// <summary>Le menu Plus le plus RÉCENT : les montages précédents attendent leur `Destroy` différé (même frame).</summary>
        private Transform MenuCourant()
        {
            for (int i = shell.ContentSlot.childCount - 1; i >= 0; i--)
                if (shell.ContentSlot.GetChild(i).name == "MenuPlus") return shell.ContentSlot.GetChild(i);
            return null;
        }

        /// <summary>Les entrées du menu courant, dans l'ordre de la hiérarchie (G5 : sous des groupes et des rangées).</summary>
        private List<Button> EntreesDuMenu()
        {
            Transform menu = MenuCourant();
            Assert.IsNotNull(menu, "le menu Plus n'est pas monté");
            return menu.GetComponentsInChildren<Button>(true).Where(b => b.gameObject.name.StartsWith("MenuPlus_", StringComparison.Ordinal)).ToList();
        }

        private Button EntreeDuMenu(int rang) => EntreesDuMenu()[rang];

        private Button BoutonDOnglet(AppShell.Tab onglet)
        {
            Transform t = shell.TabBarRoot.Find("Tab_" + onglet);
            Assert.IsNotNull(t, $"Tab_{onglet} introuvable dans le dock");
            return t.GetComponent<Button>();
        }

        private void OuvrirLaFicheDuDistrict()
        {
            DistrictInteriorScreenController d = DistrictMonte();
            Assert.IsNotNull(d, "précondition : le district est monté");
            DistrictInteriorDto dto = Verge(Batiment("b-r1", 0));
            d.Render(dto);
            d.OuvrirFiche(dto.buildings[0]);
            Assert.IsTrue(d.FicheOuverte, "précondition : la fiche est ouverte");
        }

        private void OuvrirLAchatDuDistrict()
        {
            DistrictInteriorScreenController d = DistrictMonte();
            Assert.IsNotNull(d, "précondition : le district est monté");
            DistrictInteriorDto dto = Verge(Batiment("b-r1", 0));
            dto.purchase_options = new PurchaseOptionDto[0];   // servie et vide : le panneau s'ouvre et le dit
            dto.PurchaseOptionsServies = true;
            d.Render(dto);
            d.OuvrirAchat();
            Assert.IsTrue(d.AchatOuvert, "précondition : le panneau d'achat est ouvert");
        }

        private bool SurLaCarte =>
            shell.MountedTenantType == typeof(CityMapController) && shell.CityTabDistrictId == -1
            && !shell.SurimpressionOuverte && shell.CurrentTab == AppShell.Tab.Empire;

        private string Etat() =>
            $"onglet={shell.CurrentTab} locataire={shell.MountedTenantType?.Name ?? "∅"} district={shell.CityTabDistrictId} " +
            $"surimpression={shell.SurimpressionOuverte}";

        /// <summary>La population des états montés par le shell, chacun avec la suite de retours attendue jusqu'à la carte.</summary>
        private List<(string nom, Action arriver, string[] retours)> Etats()
        {
            var etats = new List<(string, Action, string[])>();
            foreach (AppShell.Tab onglet in Enum.GetValues(typeof(AppShell.Tab)))
            {
                AppShell.Tab o = onglet;
                bool empire = o == AppShell.Tab.Empire;
                etats.Add(($"onglet {o}", () => shell.ActivateTab(o), empire ? new[] { "racine" } : new[] { "onglet", "racine" }));
                etats.Add(($"onglet {o} + surimpression", () => { shell.ActivateTab(o); shell.MonterLocataireEnSurimpression<DailyReviewScreenController>(); },
                           empire ? new[] { "surimpression", "racine" } : new[] { "surimpression", "onglet", "racine" }));
            }
            etats.Add(("Accueil sur l'Empire", () => { shell.ActivateTab(AppShell.Tab.Empire); shell.MonterLocataireEnSurimpression<DashboardController>(); },
                       new[] { "surimpression", "racine" }));
            etats.Add(("Famille + deux surimpressions empilées", () =>
            {
                shell.ActivateTab(AppShell.Tab.Org);
                shell.MonterLocataireEnSurimpression<DailyReviewScreenController>();
                shell.MonterLocataireEnSurimpression<DashboardController>();
            }, new[] { "surimpression", "onglet", "racine" }));
            etats.Add(("district", () => shell.EnterDistrict(16), new[] { "district", "racine" }));
            etats.Add(("district + fiche", () => { shell.EnterDistrict(16); OuvrirLaFicheDuDistrict(); }, new[] { "fiche", "district", "racine" }));
            etats.Add(("district + achat", () => { shell.EnterDistrict(16); OuvrirLAchatDuDistrict(); }, new[] { "achat", "district", "racine" }));
            etats.Add(("district + surimpression", () => { shell.EnterDistrict(16); shell.MonterLocataireEnSurimpression<DailyReviewScreenController>(); },
                       new[] { "surimpression", "district", "racine" }));

            shell.ActivateTab(AppShell.Tab.More);
            int entrees = shell.MenuPlusEntrees;
            Assert.Greater(entrees, 0, "anti-vacuité : le menu Plus porte des entrées");
            for (int i = 0; i < entrees; i++)
            {
                int rang = i;
                string nom = EntreesDuMenu()[rang].gameObject.name;
                Action arriver = () =>
                {
                    shell.ActivateTab(AppShell.Tab.More);
                    ProductionClickSupport.Click(EntreeDuMenu(rang));
                    Assert.IsNotNull(shell.MountedTenantType, $"{nom} : l'entrée n'a monté aucun écran");
                };
                etats.Add((nom, arriver, new[] { "entree", "onglet", "racine" }));
                etats.Add(($"{nom} + surimpression", () => { arriver(); shell.MonterLocataireEnSurimpression<DailyReviewScreenController>(); },
                           new[] { "surimpression", "entree", "onglet", "racine" }));
            }
            return etats;
        }

        // ── R1 ─────────────────────────────────────────────────────────────────────────────────────────────────────────

        [Test]
        public void R1_DepuisChaqueEcranMonte_LeRetourEtLEmpireMenentALaCarte()
        {
            NouveauShell();
            List<(string nom, Action arriver, string[] retours)> etats = Etats();
            Assert.Greater(etats.Count, 20, "anti-vacuité : la population couvre les onglets, le district et le menu Plus");

            var ecarts = new List<string>();
            foreach ((string nom, Action arriver, string[] attendus) in etats)
            {
                // (2) le retour du système, appui par appui
                arriver();
                if (shell.TopBar.CurrentLeadingAction != TopBarController.LeadingAction.None)
                    ecarts.Add($"{nom} : la flèche est posée ({shell.TopBar.CurrentLeadingAction}) — §C.14 la retire");
                var retours = new List<string>();
                for (int appui = 0; appui < 8; appui++)
                {
                    string r = shell.Depiler();
                    retours.Add(r);
                    if (r == "racine") break;
                }
                if (!retours.SequenceEqual(attendus))
                    ecarts.Add($"{nom} : retours [{string.Join(", ", retours)}], attendus [{string.Join(", ", attendus)}]");
                if (!SurLaCarte) ecarts.Add($"{nom} : après les retours, pas sur la carte ({Etat()})");

                // (1) le dock : l'Empire, en un geste de production. G1 : DÉJÀ sur la carte, il rouvre l'Accueil — que le retour referme.
                arriver();
                bool dejaSurLaCarte = SurLaCarte;
                ProductionClickSupport.Click(BoutonDOnglet(AppShell.Tab.Empire));
                if (dejaSurLaCarte && shell.Depiler() != "surimpression") ecarts.Add($"{nom} : sur la carte, l'Empire n'a pas rouvert l'Accueil");
                if (!SurLaCarte) ecarts.Add($"{nom} : le toucher de l'Empire ne mène pas à la carte ({Etat()})");
            }
            Assert.IsEmpty(ecarts, $"{ecarts.Count} état(s) sur {etats.Count} sans chemin vers la carte :\n" + string.Join("\n", ecarts));
        }

        // ── R2 ─────────────────────────────────────────────────────────────────────────────────────────────────────────

        [Test]
        public void R2_ToucherLOngletActif_SurimpressionOuverte_RameneASaRacine()
        {
            NouveauShell();
            foreach (AppShell.Tab onglet in Enum.GetValues(typeof(AppShell.Tab)))
            {
                shell.ActivateTab(onglet);
                Type racine = shell.MountedTenantType;
                shell.MonterLocataireEnSurimpression<DailyReviewScreenController>();
                Assert.IsTrue(shell.SurimpressionOuverte, $"{onglet} : précondition, une surimpression est ouverte");
                ProductionClickSupport.Click(BoutonDOnglet(onglet));
                Assert.AreEqual(onglet, shell.CurrentTab, $"{onglet} : on reste sur l'onglet touché");
                Assert.AreEqual(racine, shell.MountedTenantType, $"{onglet} : sa racine est remontée");
                Assert.IsFalse(shell.SurimpressionOuverte, $"{onglet} : la surimpression est démontée");
                if (onglet == AppShell.Tab.More) Assert.Greater(shell.MenuPlusEntrees, 0, "la racine de Plus est le menu");
            }
        }

        // ── R3 ─────────────────────────────────────────────────────────────────────────────────────────────────────────

        private static readonly Regex FlechePosee = new Regex(
            @"SetLeadingAction\s*\(\s*(?:[\w\.]*\.)?LeadingAction\.BackToMap", RegexOptions.Compiled);

        private static int FlechesPosees(string source)
        {
            int n = 0;
            foreach (string ligne in source.Split('\n'))
            {
                int commentaire = ligne.IndexOf("//", StringComparison.Ordinal);
                if (FlechePosee.IsMatch(commentaire >= 0 ? ligne.Substring(0, commentaire) : ligne)) n++;
            }
            return n;
        }

        [Test]
        public void R3_AucunCodeNePoseLaFlecheDuBandeau()
        {
            const string fabrique =
                "TopBar.SetLeadingAction(TopBarController.LeadingAction.BackToMap, ExitToCityMap);\n" +
                "  bar.SetLeadingAction( LeadingAction.BackToMap , null);\n" +
                "// TopBar.SetLeadingAction(TopBarController.LeadingAction.BackToMap, ExitToCityMap); en commentaire ne compte pas\n" +
                "TopBar.SetLeadingAction(TopBarController.LeadingAction.None, null);\n";
            Assert.AreEqual(2, FlechesPosees(fabrique), "contrôle positif : les deux formes sont VUES, le commentaire et None non");

            var sites = new List<string>();
            foreach (string f in Directory.GetFiles(Path.Combine(Application.dataPath, "Scripts"), "*.cs", SearchOption.AllDirectories))
                if (FlechesPosees(File.ReadAllText(f)) > 0) sites.Add(Path.GetFileName(f));
            CollectionAssert.IsEmpty(sites,
                "§C.14 (ARBITRAGES-user-2026-09-07, « pas de domicile en série 6 ») : la flèche du bandeau est retirée ; on revient par " +
                "l'onglet actif ou par le retour du système (AppShell.Depiler). Sites : " + string.Join(", ", sites));
        }

        // ── G3 ─────────────────────────────────────────────────────────────────────────────────────────────────────────

        [UnityTest]
        public IEnumerator G3_LEnTeteDeLaFamille_NAPlusDeRetourALui()
        {
            LogAssert.ignoreFailingMessages = true;
            NouveauShell();
            yield return null;   // `Start` : la coque et la racine se construisent
            shell.ActivateTab(AppShell.Tab.Org);
            yield return null;
            yield return null;   // le `Start` de la Famille bâtit son écran
            Transform[] noeuds = shell.ContentSlot.GetComponentsInChildren<Transform>(true);
            Assert.IsTrue(noeuds.Any(t => t.name == "FamilyHeader"), "anti-vacuité : l'en-tête est construit");
            Assert.IsFalse(noeuds.Any(t => t.name == "Retour"), "deux chevrons à 40 px l'un de l'autre : celui de l'en-tête est retiré");
        }

        // ── S1-S5 : le retour dessiné dans la coque ──────────────────────────────────────────────────────────────────────

        private Transform NoeudRetour() => shell.TopBar.transform.Find("RetourDuShell");

        [Test]
        public void S1_CeQuiSeVoitEstCeQuiSeFait()
        {
            NouveauShell();
            var ecarts = new List<string>();
            bool vuMontre = false, vuEteint = false;
            foreach ((string nom, Action arriver, string[] attendus) in Etats())
            {
                arriver();
                for (int appui = 0; appui < 8; appui++)
                {
                    int montages = shell.MontagesEffectues;
                    string prevu = shell.ProchainRetour();
                    if (shell.ProchainRetour() != prevu || shell.MontagesEffectues != montages) ecarts.Add($"{nom} : ProchainRetour a un effet");
                    shell.SynchroniserLeRetour();
                    bool voulu = prevu != "racine";
                    vuMontre |= voulu; vuEteint |= !voulu;
                    if (shell.TopBar.RetourVisible != voulu || NoeudRetour().gameObject.activeInHierarchy != voulu)
                        ecarts.Add($"{nom} : prochain « {prevu} », retour visible = {shell.TopBar.RetourVisible}");
                    string fait = shell.Depiler();
                    if (fait != prevu) ecarts.Add($"{nom} : prévu « {prevu} », fait « {fait} »");
                    if (fait == "racine") break;
                }
            }
            Assert.IsTrue(vuMontre && vuEteint, "anti-vacuité : le retour a été observé montré ET éteint");
            Assert.IsEmpty(ecarts, string.Join("\n", ecarts));
        }

        [Test]
        public void S2_UnQuartierChoisi_LeRetourLeReferme()
        {
            if (EventSystem.current == null) new GameObject("EventSystem_S2", typeof(EventSystem));
            NouveauShell();
            shell.ActivateTab(AppShell.Tab.Empire);
            CityMapController carte = shell.MountedTenantGameObject.GetComponent<CityMapController>();
            carte.MonterPourTest(new List<DistrictDto> { new DistrictDto
            {
                id = 1, profile = "verge", index = "1", name_canonical = "Verge-A", name = "La Lisière", block_count = 40,
                bank_side = "south", control_state = "UNCONTESTED",
            } });
            DistrictCellView cellule = carte.VillePeinteRect.GetComponentsInChildren<DistrictCellView>(true).First(v => v.Model.id == 1);
            ProductionClickSupport.Click(cellule.GetComponent<Button>());
            Assert.IsTrue(carte.QuartierOuvert, "précondition : le quartier est choisi");
            Assert.AreEqual("quartier", shell.Depiler());
            Assert.IsFalse(carte.QuartierOuvert);
            Assert.AreEqual("racine", shell.Depiler());
        }

        /// <summary>Le premier touché en `p` est le retour ou un de ses descendants.</summary>
        private bool LeRetourRecoit(Vector2 p)
        {
            List<RaycastResult> t = Touches(p);
            return t.Count > 0 && t[0].gameObject.transform.IsChildOf(NoeudRetour());
        }

        // ⚠️ À la résolution du lanceur seulement : ni 1920 ni 2400 ne se posent depuis un test (`ChromeMultiResolutionPlayModeTests`).
        [UnityTest]
        public IEnumerator S3_LeRetourRecoitLeToucher_SansAppelDeSynchronisation()
        {
            LogAssert.ignoreFailingMessages = true;
            NouveauShell();
            yield return null;   // le `Start` du shell lance l'acquisition (port fermé)
            var mondes = new (string nom, Action arriver)[]
            {
                ("la Famille", () => shell.ActivateTab(AppShell.Tab.Org)),
                ("une entrée de Plus + surimpression", () =>
                {
                    shell.ActivateTab(AppShell.Tab.More);
                    ProductionClickSupport.Click(EntreeDuMenu(0));
                    shell.MonterLocataireEnSurimpression<DailyReviewScreenController>();
                }),
                ("le district", () => shell.EnterDistrict(16)),
                // l'annonce, assez longue pour occuper la largeur, passe SOUS le retour
                ("une annonce affichée", () =>
                {
                    shell.ActivateTab(AppShell.Tab.Org);
                    shell.TopBar.Bandeau.Annoncer(AnnonceDuBandeau.ParPriorite(true, "s3", null, null, null)[0], null);
                }),
            };
            foreach ((string nom, Action arriver) in mondes)
            {
                arriver();
                yield return null;
                yield return null;
                Assert.IsTrue(shell.TopBar.RetourVisible, $"{nom} : montré par `Update`, sans appel du test");
                var zone = (RectTransform)NoeudRetour();
                var coins = new Vector3[4];
                zone.GetWorldCorners(coins);
                if (shell.TopBar.Bandeau.Visible)
                {
                    var a = new Vector3[4];
                    ((RectTransform)shell.TopBar.Bandeau.transform).GetWorldCorners(a);
                    Assert.IsTrue(a[0].x < coins[2].x && a[0].y < coins[2].y && a[2].y > coins[0].y, "précondition : l'annonce recouvre la zone");
                }
                else Assert.AreNotEqual("une annonce affichée", nom, "précondition : l'annonce est à l'écran");
                Vector2 bas = RectTransformUtility.WorldToScreenPoint(null, coins[0]), haut = RectTransformUtility.WorldToScreenPoint(null, coins[2]);
                float marge = 2f * (haut.x - bas.x) / zone.rect.width;   // 2 px CSS
                foreach (Vector2 p in new[] { (bas + haut) * 0.5f, new Vector2(bas.x + marge, bas.y + marge), new Vector2(haut.x - marge, bas.y + marge),
                    new Vector2(bas.x + marge, haut.y - marge), new Vector2(haut.x - marge, haut.y - marge) })
                    Assert.IsTrue(LeRetourRecoit(p), $"{nom} : le toucher en {p} n'arrive pas au retour");
                string prevu = shell.ProchainRetour();
                int montages = shell.MontagesEffectues;
                ProductionClickSupport.Click(NoeudRetour().GetComponent<Button>());
                yield return null;
                Assert.AreNotEqual(montages, shell.MontagesEffectues, $"{nom} : le clic n'a rien dépilé (« {prevu} »)");
            }
        }

        private static float BasDepuisLeHaut(RectTransform barre, RectTransform noeud)
        {
            var coins = new Vector3[4];
            noeud.GetWorldCorners(coins);
            return barre.rect.yMax - barre.InverseTransformPoint(coins[0]).y;
        }

        [Test]
        public void S4_LeRetourNePrendRienAuxEcrans_NiASesVoisins()
        {
            NouveauShell();
            shell.ActivateTab(AppShell.Tab.Empire);   // initialise la coque : en `[Test]`, `Start` ne tourne pas
            var barre = (RectTransform)shell.TopBar.transform;
            var zone = (RectTransform)NoeudRetour();
            var medaillon = (RectTransform)barre.Find("Manometre");
            var argent = (RectTransform)barre.Find("MoneyCluster");
            shell.TopBar.MontrerRetour(true);
            Canvas.ForceUpdateCanvases();
            Assert.LessOrEqual(BasDepuisLeHaut(barre, zone), barre.rect.yMax - RectTransformUtility.CalculateRelativeRectTransformBounds(barre, medaillon).min.y + 0.5f, "la zone s'arrête au débord du médaillon");
            Assert.GreaterOrEqual(zone.rect.width, 56f);
            Assert.GreaterOrEqual(zone.rect.height, 54f);
            Assert.IsNull(zone.GetComponentInParent<ScrollRect>(), "collant : hors de tout ScrollRect");
            var d = new Vector3[4];
            var m = new Vector3[4];
            ((RectTransform)zone.Find("Disque")).GetWorldCorners(d);
            medaillon.GetWorldCorners(m);
            Assert.Less(d[2].x, m[0].x, "le disque ne recouvre pas le médaillon");
            float x = argent.anchoredPosition.x;
            shell.TopBar.MontrerRetour(false);
            Canvas.ForceUpdateCanvases();
            Assert.AreEqual(x, argent.anchoredPosition.x, 1e-3f, "§C.14 : ARGENT ne bouge pas");
        }

        [Test]
        public void S5_EteintQuandIlNeFeraitRien()
        {
            NouveauShell();
            Assert.AreEqual("racine", shell.Depiler(), "aucun onglet activé : rien à quitter");
            Assert.AreEqual((AppShell.Tab)(-1), shell.CurrentTab, "précondition : le sentinelle d'avant l'acquisition");
            shell.SynchroniserLeRetour();
            Assert.IsFalse(shell.TopBar.RetourVisible, "rien n'est encore activé");
            shell.ActivateTab(AppShell.Tab.Empire);
            shell.SynchroniserLeRetour();
            Assert.IsFalse(shell.TopBar.RetourVisible, "carte nue");
            shell.ActivateTab(AppShell.Tab.Org);
            shell.SynchroniserLeRetour();
            Assert.IsTrue(shell.TopBar.RetourVisible, "contrôle : sur la Famille, il est montré");
            shell.CoffreFerme();
            Assert.IsTrue(shell.CoffreFermeAffiche, "précondition : le coffre est fermé");
            shell.SynchroniserLeRetour();
            Assert.IsFalse(shell.TopBar.RetourVisible, "coffre fermé");
        }

        // ── F1 (fusion du 26/09 avec B4 de CLIENT-2) ────────────────────────────────────────────────────────────────────

        [Test]
        public void F1_AuRetourAuPremierPlan_LEcranCourantEstRemonte_UneEntreeDePlusResteElleMeme()
        {
            NouveauShell();
            shell.ActivateTab(AppShell.Tab.More);
            Button entree = EntreesDuMenu().First(b => b.gameObject.name == "MenuPlus_le_dossier");
            ProductionClickSupport.Click(entree);
            Type ecran = shell.MountedTenantType;
            Assert.IsNotNull(ecran, "précondition : l'entrée a monté son écran");
            shell.MonterLocataireEnSurimpression<DailyReviewScreenController>();

            shell.RemonterLEcranCourant();
            Assert.AreEqual(AppShell.Tab.More, shell.CurrentTab);
            Assert.AreEqual(ecran, shell.MountedTenantType, "l'entrée de Plus est REMONTÉE elle-même, pas le menu");
            Assert.IsFalse(shell.SurimpressionOuverte, "les surimpressions partent avec (comme avant)");

            shell.EnterDistrict(16);
            shell.RemonterLEcranCourant();
            Assert.AreEqual(16, shell.CityTabDistrictId, "dans un district : le même district");
            shell.ActivateTab(AppShell.Tab.Org);
            shell.RemonterLEcranCourant();
            Assert.AreEqual(AppShell.Tab.Org, shell.CurrentTab, "sur un onglet : sa racine");
        }

        // ── G1 ─────────────────────────────────────────────────────────────────────────────────────────────────────────

        [Test]
        public void G1_SurLaCarte_LEmpireRouvreLAccueil_EtLeRetourLeReferme()
        {
            NouveauShell();
            shell.ActivateTab(AppShell.Tab.Empire);
            Assert.IsTrue(SurLaCarte, "précondition : sur la carte, rien par-dessus");
            int avant = shell.SurimpressionsMontees;

            ProductionClickSupport.Click(BoutonDOnglet(AppShell.Tab.Empire));
            Assert.IsTrue(shell.SurimpressionOuverte, "G1 : toucher EMPIRE sur la carte rouvre l'Accueil en surimpression");
            Assert.AreEqual(avant + 1, shell.SurimpressionsMontees, "une surimpression, pas une remontée de l'onglet");
            Assert.AreEqual(typeof(CityMapController), shell.MountedTenantType, "la carte reste la racine sous l'Accueil");
            Assert.IsTrue(shell.ContentSlot.GetComponentsInChildren<DashboardController>(true).Any(), "l'Accueil est monté");

            Assert.AreEqual("surimpression", shell.Depiler(), "le retour referme l'Accueil");
            Assert.IsTrue(SurLaCarte, "… sur la carte");

            // contrôle : l'Accueil ouvert, EMPIRE ne le rouvre pas — il remonte la carte (geste (1))
            ProductionClickSupport.Click(BoutonDOnglet(AppShell.Tab.Empire));
            ProductionClickSupport.Click(BoutonDOnglet(AppShell.Tab.Empire));
            Assert.IsTrue(SurLaCarte, "Accueil ouvert + EMPIRE ⇒ la carte (pas un second Accueil)");
            // contrôle : une remontée interne sur la carte (ActivateTab) n'ouvre jamais l'Accueil
            shell.ActivateTab(AppShell.Tab.Empire);
            Assert.IsTrue(SurLaCarte, "ActivateTab(Empire) sur la carte ne rouvre pas l'Accueil : le geste est celui de la bulle");
        }

        // ── G5 ─────────────────────────────────────────────────────────────────────────────────────────────────────────

        [Test]
        public void G5_LeMenuPlus_CinqGroupes_ChaqueDestinationUneFois_SansLaFiliere()
        {
            NouveauShell();
            (string[] groupes, string[] destinations) = shell.IdsDuMenuPlusPourTest();
            Assert.AreEqual(21, destinations.Length, "vingt et une destinations : les vingt de la maquette atelier 7380e10 + ㉑ « le_marche » (ea1e609c, AppShell.DestinationsPlus)");
            CollectionAssert.AllItemsAreUnique(groupes, "une destination n'est que dans UN groupe");
            CollectionAssert.AreEquivalent(destinations, groupes, "chaque destination est dans un groupe, et aucun groupe ne nomme un absent");
            CollectionAssert.DoesNotContain(destinations, "la_filiere", "« La Filière » sort du menu : le dock la porte");

            shell.ActivateTab(AppShell.Tab.More);
            Assert.AreEqual(21, shell.MenuPlusEntrees);
            Transform contenu = MenuCourant().Find("MenuPlus_Contenu");
            var rangs = contenu.Cast<Transform>().Where(t => t.name == "MenuPlusRang").ToList();
            var titres = contenu.Cast<Transform>().Where(t => t.name.StartsWith("MenuPlusGroupe_", StringComparison.Ordinal)).ToList();
            Assert.AreEqual(5, titres.Count, "cinq titres de groupe");
            Assert.AreEqual(21, rangs.Count, "une colonne (maquette `ecrans-brennar-6.html`, cadres 20-21) : une rangée par destination");
            Assert.IsTrue(rangs.All(r => r.childCount >= 1 && r.childCount <= 2), "au plus deux entrées par rangée");
        }

        /// <summary>Les 25 clés de la table 60 (atelier, 2026-09-26) + `plus.entree.le_marche` (㉑, hors table 60 : clé de BACK-3
        /// `lot/marche-mots`, pas encore servie — TD-1017, DetteDatee de ZeroRepli) — les libellés sont DÉRIVÉS (`Libelle.De`) : ce test prouve que la
        /// clé dérivée de chaque repli EST la clé de la table, en servant une valeur marquée par clé.</summary>
        private static readonly string[] ClesTable60 =
        {
            "plus.groupe.vos_journees",
            "plus.groupe.vos_affaires",
            "plus.groupe.ce_qui_se_dit",
            "plus.groupe.ce_qui_vous_guette",
            "plus.groupe.vous",
            "plus.entree.la_revue_du_jour",
            "plus.entree.les_ordres_du_soir",
            "plus.entree.ce_que_vous_avez_confie",
            "plus.entree.la_semaine",
            "plus.entree.la_chaine_d_appro",
            "plus.entree.la_distribution",
            "plus.entree.la_vente",
            "plus.entree.le_marche",
            "plus.entree.raser_un_site",
            "plus.entree.le_journal_la_rue",
            "plus.entree.la_reputation",
            "plus.entree.le_conflit",
            "plus.entree.la_loi",
            "plus.entree.les_inspections",
            "plus.entree.le_commissariat",
            "plus.entree.le_dossier",
            "plus.entree.l_horizon_des_possibles",
            "plus.entree.votre_profil",
            "plus.entree.la_vitrine",
            "plus.entree.la_premiere_fois",
            "plus.entree.les_reglages"
        };

        [Test]
        public void G5_ChaqueLibelleDuMenu_LitSaCleDeLaTable60()
        {
            var servi = ClesTable60.ToDictionary(k => k, k => "§" + k);
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", servi);
            NouveauShell();
            shell.ActivateTab(AppShell.Tab.More);
            Transform menu = MenuCourant();
            var ecarts = new List<string>();
            foreach (Button b in EntreesDuMenu())
            {
                string cle = "plus.entree." + b.gameObject.name.Substring("MenuPlus_".Length);
                string lu = b.GetComponentInChildren<TMPro.TextMeshProUGUI>(true).text;
                if (lu != "§" + cle) ecarts.Add($"{b.gameObject.name} affiche « {lu} », attendu la valeur de {cle}");
            }
            foreach (Transform t in menu.Find("MenuPlus_Contenu").Cast<Transform>().Where(t => t.name.StartsWith("MenuPlusGroupe_", StringComparison.Ordinal)))
            {
                string cle = "plus.groupe." + t.name.Substring("MenuPlusGroupe_".Length);
                string lu = t.GetComponent<TMPro.TextMeshProUGUI>().text;
                if (lu != "§" + cle) ecarts.Add($"{t.name} affiche « {lu} », attendu la valeur de {cle}");
            }
            Assert.AreEqual(26, EntreesDuMenu().Count + 5, "anti-vacuité : 21 entrées + 5 titres lus");
            Assert.IsEmpty(ecarts, string.Join("\n", ecarts));
        }

        // ── G2 ─────────────────────────────────────────────────────────────────────────────────────────────────────────

        private static List<RaycastResult> Touches(Vector2 p)
        {
            var res = new List<RaycastResult>();
            EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = p }, res);
            return res;
        }

        private static (float bas, float haut) BandeVerticale(RectTransform rt)
        {
            var coins = new Vector3[4];
            rt.GetWorldCorners(coins);
            return (RectTransformUtility.WorldToScreenPoint(null, coins[0]).y, RectTransformUtility.WorldToScreenPoint(null, coins[1]).y);
        }

        private static Vector2 Centre(RectTransform rt) => RectTransformUtility.WorldToScreenPoint(null, rt.TransformPoint(rt.rect.center));

        [UnityTest]
        public IEnumerator G2_LaFicheSeFerme_ParLeBatimentRetouche_OuParLeSol_JamaisParLaFiche()
        {
            if (EventSystem.current == null) new GameObject("EventSystem_G2", typeof(EventSystem));   // rendu au TearDown (racine neuve)
            hote = new GameObject("District_G2", typeof(RectTransform));
            var ecran = hote.AddComponent<DistrictInteriorScreenController>();
            DistrictInteriorDto dto = Verge(Batiment("b-g2-a", 0), Batiment("b-g2-b", 1));
            ecran.Render(dto);
            yield return null;
            yield return null;   // la profondeur des graphiques (lue par le raycast) se pose au premier rendu du canvas

            Assert.IsNotNull(ecran.MapNavigation, "anti-vacuité : le profil verge a un fond, donc une navigation qui signale le sol");
            var fiche = (RectTransform)ecran.ScreenRoot.Find("FicheBatiment");
            Assert.IsNotNull(fiche, "la fiche est construite avec la racine");
            Button[] cellules = ecran.MapNavigation.GetComponentsInChildren<Button>(true);
            Assert.AreEqual(dto.buildings.Length, cellules.Length, "un bouton par bâtiment sous la scène");

            // (a) le bâtiment : ouvrir, basculer sur un autre, re-toucher celui-ci referme
            ProductionClickSupport.Click(cellules[0]);
            Assert.IsTrue(ecran.FicheOuverte, "(a) toucher un bâtiment ouvre sa fiche");
            string premier = ecran.FicheBuildingId;
            ProductionClickSupport.Click(cellules[1]);
            Assert.IsTrue(ecran.FicheOuverte, "(a) toucher un AUTRE bâtiment garde la fiche ouverte");
            Assert.AreNotEqual(premier, ecran.FicheBuildingId, "(a) … et y bascule");
            ProductionClickSupport.Click(cellules[1]);
            Assert.IsFalse(ecran.FicheOuverte, "(a) re-toucher le bâtiment ouvert referme sa fiche");
            Assert.IsNull(ecran.BatimentSelectionne, "(a) … et retire l'anneau de sélection");

            // (b) le sol : un point entre le haut de la fiche et le bas du titre, hors de tout Selectable (la règle du pan)
            ProductionClickSupport.Click(cellules[0]);
            yield return null;
            yield return null;
            (float _, float hautFiche) = BandeVerticale(fiche);
            var titre = ecran.ScreenRoot.Find("DistrictTitle") as RectTransform;
            float basTitre = titre != null ? BandeVerticale(titre).bas : Screen.height;
            Assert.Greater(basTitre - hautFiche, 8f, $"précondition : une bande de sol visible (fiche jusqu'à {hautFiche}, titre dès {basTitre})");
            Vector2? sol = null;
            foreach (float fx in new[] { 0.5f, 0.25f, 0.75f, 0.1f, 0.9f })
            {
                var p = new Vector2(Screen.width * fx, (hautFiche + basTitre) * 0.5f);
                if (!Touches(p).Any(t => t.gameObject.GetComponentInParent<Selectable>() != null)) { sol = p; break; }
            }
            Assert.IsTrue(sol.HasValue, "précondition : un point de sol hors de tout bâtiment");
            ecran.MapNavigation.SignalerToucheSol(sol.Value);
            Assert.IsFalse(ecran.FicheOuverte, $"(b) toucher le sol ({sol.Value}) referme la fiche");

            // l'autre sens : un toucher sur la fiche (son fond n'est pas un Selectable : le pan s'y arme, le tap est signalé)
            ProductionClickSupport.Click(cellules[0]);
            yield return null;
            yield return null;
            Vector2 surLaFiche = Centre(fiche);
            List<RaycastResult> touches = Touches(surLaFiche);
            Assert.IsTrue(touches.Count > 0 && touches[0].gameObject.transform.IsChildOf(fiche),
                $"précondition : la fiche est touchable en son centre (premier touché : {(touches.Count > 0 ? touches[0].gameObject.name : "rien")})");
            ecran.MapNavigation.SignalerToucheSol(surLaFiche);
            Assert.IsTrue(ecran.FicheOuverte, "un toucher sur la fiche ne la referme pas");
        }
    }
}
