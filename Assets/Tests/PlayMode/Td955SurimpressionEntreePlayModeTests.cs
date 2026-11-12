using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using MafiaCleanCity.CityMap;
using MafiaCleanCity.I18n;
using MafiaCleanCity.Mouvements;
using MafiaCleanCity.Operational;
using MafiaCleanCity.Operational.Exceptions;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Shell.Tests
{
    // TD-955 (design Tools/anim-l1/td-955-surimpression-entree/DESIGN.md §5) — `shell.entree` sur les SURIMPRESSIONS : la RACINE du locataire (son hôte `Tenant_<T>`, étiré sur
    // `ContentSlot`) fond, jamais `ContentSlot`. Trois classes :
    //   Td955SurimpressionEntreePlayModeTests     S1-S7, S12 — le MOUVEMENT et la structure, sur un vrai shell à régie GELÉE
    //   Td955GardesDeClassePlayModeTests          S8 (harnais), S9 (garde de TEXTE), S10 (garde STRUCTURELLE de production, population dérivée par réflexion)
    //   Td955OccultationPlancheAccueilPlayModeTests  S11 — le contrôle d'occultation du harnais de capture mord encore sur `planche_l_accueil`
    // Chaque test mord par un contrôle positif (colonne 4 du tableau §5), nommé dans son commentaire. Les valeurs de clés présentes sont assertées ; la seule ABSENCE assertée est celle de S6.

    /// <summary>Outils partagés des trois classes (une source, pas trois copies).</summary>
    internal static class Td955Outils
    {
        /// <summary>Nombre de pistes VIVANTES de la régie dont la cible est `cible` — lu par `Inspecter`, donc INDÉPENDANT de l'évaluation : une piste attachée à un instant déjà tické
        /// n'a encore rien écrit (`ValeurEcrite` rendrait faux), mais elle est là. Les assertions « aucune piste » passent par ici.</summary>
        public static int PistesSur(Regie r, RectTransform cible)
        {
            int n = 0;
            for (int rang = 0; rang < MouvementTunables.PistesMax; rang++)
                if (r.Inspecter(rang, out Entree _, out RectTransform c) && ReferenceEquals(c, cible)) n++;
            return n;
        }

        /// <summary>Pistes vivantes dont la cible a été détruite (null Unity) : une piste fuitée sur une cible démontée.</summary>
        public static int PistesOrphelines(Regie r)
        {
            int n = 0;
            for (int rang = 0; rang < MouvementTunables.PistesMax; rang++)
                if (r.Inspecter(rang, out Entree _, out RectTransform c) && c == null) n++;
            return n;
        }

        public static float AlphaDe(Transform t)
        {
            CanvasGroup g = t != null ? t.GetComponent<CanvasGroup>() : null;
            return g != null ? g.alpha : 1f;
        }

        /// <summary>Avance l'horloge figée ET la régie au même instant (comme `A` de PassagesL1PlayModeTests).</summary>
        public static void A(Regie r, float t)
        {
            ((HorlogeFigee)r.Horloge).Temps = t;
            r.Tick(t);
        }

        public static GameObject Enfant(Transform parent, string nom)
        {
            var go = new GameObject(nom, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go;
        }

        public static string Chemin(Transform t, Transform jusqua)
        {
            var morceaux = new List<string>();
            for (Transform c = t; c != null && c != jusqua; c = c.parent) morceaux.Add(c.name);
            morceaux.Reverse();
            return string.Join("/", morceaux);
        }

        /// <summary>Les enfants DIRECTS de `slot` hors `dejaVus` qui portent des `Graphic` sans être un hôte `Tenant_*` ni l'un des nœuds que le shell pose lui-même (`declares`).
        /// Compte aussi les `Graphic` inspectés et les hôtes vus (anti-vacuité de S10).</summary>
        public static List<string> GraphicsHorsDeTousLesHotes(Transform slot, ICollection<string> declares, ICollection<Transform> dejaVus, out int graphics, out int hotes)
        {
            graphics = 0; hotes = 0;
            var violations = new List<string>();
            for (int k = 0; k < slot.childCount; k++)
            {
                Transform enfant = slot.GetChild(k);
                if (dejaVus != null && dejaVus.Contains(enfant)) continue;
                Graphic[] gs = enfant.GetComponentsInChildren<Graphic>(true);
                graphics += gs.Length;
                if (enfant.name.StartsWith("Tenant_", StringComparison.Ordinal)) { hotes++; continue; }
                if (declares.Contains(enfant.name)) continue;
                if (gs.Length > 0)
                    violations.Add($"« {enfant.name} » (enfant direct de {slot.name}) : {gs.Length} Graphic hors de tout hôte Tenant_* — premier : {Chemin(gs[0].transform, slot)}");
            }
            return violations;
        }
    }

    // ====================================================================================================================================================================
    //  S1-S7, S12 — le mouvement et la structure, sur un vrai shell
    // ====================================================================================================================================================================
    [Category("PassagesL1")]
    public class Td955SurimpressionEntreePlayModeTests
    {
        private GameObject shellGo;
        private AppShell shell;
        private HorlogeFigee horloge;
        private float tFige;
        private readonly List<GameObject> montes = new List<GameObject>();
        private readonly List<string> exceptionsVues = new List<string>();
        private Application.LogCallback rappelDesExceptions;

        [TearDown]
        public void TearDown()
        {
            if (rappelDesExceptions != null) Application.logMessageReceived -= rappelDesExceptions;
            rappelDesExceptions = null;
            if (shell != null && shell.ShellCanvas != null) Object.Destroy(shell.ShellCanvas.gameObject);
            if (shellGo != null) Object.Destroy(shellGo);
            shell = null; shellGo = null; horloge = null;
            RegieMouvement.Oublier();
            MouvementReduit.OublierPourTest();
            I18nCatalog.Oublier();
            foreach (GameObject g in montes) if (g != null) Object.DestroyImmediate(g);
            montes.Clear();
            exceptionsVues.Clear();
            LogAssert.ignoreFailingMessages = false;
        }

        // ------------------------------------------------------------------ le monde : un vrai shell, régie GELÉE dès avant la fin du cold-open
        /// <summary>Monte le vrai shell et GÈLE l'horloge de sa régie dès la frame qui suit sa création — AVANT que l'acquisition de session ne monte l'Accueil du cold-open : une piste
        /// qui s'y attacherait par erreur ne s'achèverait pas en 160 ms réelles, elle resterait là pour qu'on la voie. Rend la main Empire monté, Accueil posé, ContentSlot stable.
        /// ⚠️ Piège de la régie : `Tick(t)` est IDEMPOTENT pour un même `t` — une piste attachée à un instant DÉJÀ tické n'est pas évaluée à cet instant. Tout montage dont on lit
        /// l'α passe donc par `InstantNeuf()` (un instant jamais tické), posé dans le MÊME pas synchrone que le montage.</summary>
        private IEnumerator MonterLeShellFige(float t0 = 200f)
        {
            LogAssert.ignoreFailingMessages = true;   // le bruit d'authentification propre aux locataires montés (voir AppShellPlayModeTests)
            shellGo = new GameObject("AppShell");
            shell = shellGo.AddComponent<AppShell>();
            yield return null;   // `Start()` : EnsureInitialized crée et publie la régie
            Assert.IsNotNull(shell.RegieDeMouvement, "le shell a créé sa régie dès son Start()");
            Assert.AreNotEqual(AppShell.Tab.Empire, shell.CurrentTab, "précondition : l'acquisition de session n'est pas finie — la régie est gelée AVANT le cold-open (sinon une piste du cold-open serait déjà achevée)");
            Assert.AreEqual(PolitiqueMouvement.Plein, shell.RegieDeMouvement.Politique, "précondition : politique Plein (sous Réduit, jamais d'α < 1 : ces tests ne mesureraient rien)");
            tFige = t0;
            horloge = new HorlogeFigee(tFige);
            shell.RegieDeMouvement.Horloge = horloge;
            float elapsed = 0f;
            while (shell.CurrentTab != AppShell.Tab.Empire && elapsed < 25f) { elapsed += Time.deltaTime; yield return null; }
            Assert.AreEqual(AppShell.Tab.Empire, shell.CurrentTab, "acquisition de session propre du shell résolue (Empire monté)");
            yield return AttendreContentSlotStable();
            Assert.IsNotNull(shell.ContentSlot.Find("Tenant_DashboardController"),
                "précondition : l'Accueil du cold-open (1ʳᵉ surimpression de la session) est monté — son drapeau « première surimpression » est consommé, la suivante fond");
        }

        private IEnumerator AttendreContentSlotStable()
        {
            int stable = 0, dernier = -1; float ts = 0f;
            while (stable < 10 && ts < 10f)
            {
                int n = shell.ContentSlot.childCount;
                stable = (n == dernier) ? stable + 1 : 0; dernier = n;
                ts += Time.deltaTime; yield return null;
            }
            Assert.GreaterOrEqual(stable, 10, "ContentSlot ne s'est pas stabilisé en 10 s : le compte de ses enfants bouge encore");
        }

        /// <summary>Un instant jamais tické, posé sur l'horloge figée : à appeler dans le MÊME pas synchrone que le montage dont on veut lire l'α.</summary>
        private float InstantNeuf()
        {
            tFige += 100f;
            horloge.Temps = tFige;
            return tFige;
        }

        private static DistrictInteriorDto DistrictMinimal() => new DistrictInteriorDto
        {
            district = "district-1",
            district_id = 1,
            profile = "lattice",
            name_canonical = "Test",
            bank_side = "north",
            grid = new DistrictInteriorGridDto { width = 1, height = 1 },
            blocks = new DistrictInteriorBlockDto[0],
            buildings = new DistrictInteriorBuildingDto[0],
            day_phase = "NIGHT",
        };

        // ------------------------------------------------------------------ S1 — la RACINE fond : 0, mi-course, 1, piste libérée
        [UnityTest]
        public IEnumerator S1_UneSurimpression_FondSaRacine_ZeroPuisUn_PisteLiberee()
        {
            yield return MonterLeShellFige();
            Regie r = shell.RegieDeMouvement;
            float t0 = InstantNeuf();
            FiliereScreenController surimpression = shell.MonterLocataireEnSurimpression<FiliereScreenController>();
            var racine = (RectTransform)surimpression.transform;
            yield return null;   // `Start()` du locataire : son UI naît ; le `Update` de la régie évalue la piste à t0 (âge 0)
            Assert.Greater(racine.GetComponentsInChildren<Graphic>(true).Length, 0, $"CONTRÔLE (monde dégénéré) : la racine « {racine.name} » porte de l'encre — un fondu sur une racine vide serait vrai sans rien montrer");
            Assert.IsNotNull(racine.GetComponent<CanvasGroup>(), $"CONTRÔLE : la régie a posé un CanvasGroup sur la racine « {racine.name} » (sans l'attache, il n'y en a pas : retirer l'appel rougit ici)");
            Assert.AreEqual(1, Td955Outils.PistesSur(r, racine), $"une piste `shell.entree` est posée sur la racine « {racine.name} »");
            Assert.IsTrue(RegieMouvement.ValeurEcrite(racine, Propriete.Alpha, out float alphaT0), $"la régie écrit l'Alpha de la racine « {racine.name} »");
            Assert.AreEqual(0f, alphaT0, 1e-3f, "à t0 la valeur écrite est 0");
            Assert.AreEqual(0f, Td955Outils.AlphaDe(racine), 1e-3f, $"à t0 le CanvasGroup RÉEL de « {racine.name} » est à 0");
            Td955Outils.A(r, t0 + 0.08f);
            float mi = Td955Outils.AlphaDe(racine);
            Assert.Greater(mi, 0.1f, $"à 80 ms la racine « {racine.name} » est plus pleine qu'à t0"); Assert.Less(mi, 0.99f, $"à 80 ms la racine « {racine.name} » n'est pas encore entière");
            Td955Outils.A(r, t0 + 0.17f);
            Assert.AreEqual(1f, Td955Outils.AlphaDe(racine), 1e-3f, $"à 170 ms la racine « {racine.name} » est entière");
            Assert.AreEqual(0, Td955Outils.PistesSur(r, racine), $"la piste de « {racine.name} » est libérée");
        }

        // ------------------------------------------------------------------ S2 — l'écran du dessous ne repart pas de 0
        [UnityTest]
        public IEnumerator S2_LEcranDuDessous_NeRepartPasDeZero_NiContentSlot_NiLesRacinesDejaMontees()
        {
            yield return MonterLeShellFige();
            Regie r = shell.RegieDeMouvement;
            var accueil = (RectTransform)shell.ContentSlot.Find("Tenant_DashboardController");
            var carte = (RectTransform)shell.ContentSlot.Find("Tenant_CityMapController");
            Assert.IsNotNull(accueil, "précondition : la racine de l'Accueil est montée");
            Assert.IsNotNull(carte, "précondition : la racine de la carte (Empire) est montée");
            Assert.Greater(accueil.GetComponentsInChildren<Graphic>(true).Length, 0, "CONTRÔLE : l'écran du dessous (l'Accueil) a de l'encre — son α à 1 veut dire quelque chose");
            float t0 = InstantNeuf();
            FiliereScreenController dessus = shell.MonterLocataireEnSurimpression<FiliereScreenController>();
            var racine = (RectTransform)dessus.transform;
            yield return null;
            Td955Outils.A(shell.RegieDeMouvement, t0 + 0.08f);
            // CONTRÔLE POSITIF : la cible active EST la racine neuve, et l'instrument la voit en plein fondu (viser ContentSlot ferait rougir les assertions de dessous)
            Assert.IsTrue(RegieMouvement.ValeurEcrite(racine, Propriete.Alpha, out float enCours), $"CONTRÔLE : la racine neuve « {racine.name} » est en plein fondu");
            Assert.Less(enCours, 0.99f, $"CONTRÔLE : « {racine.name} » n'est pas encore entière à 80 ms");
            foreach ((string nom, RectTransform rt) in new[] { ("ContentSlot", shell.ContentSlot), ("Tenant_DashboardController", accueil), ("Tenant_CityMapController", carte) })
            {
                Assert.AreEqual(1f, Td955Outils.AlphaDe(rt), 1e-4f, $"l'écran du dessous « {nom} » reste à α = 1");
                // un α à 1 n'exclut pas une piste qui écrit 1 : on lit aussi la régie (reprise de P3a:304)
                Assert.IsFalse(RegieMouvement.ValeurEcrite(rt, Propriete.Alpha, out _), $"aucune piste ne tient l'Alpha de « {nom} »");
                Assert.AreEqual(0, Td955Outils.PistesSur(r, rt), $"aucune piste vivante sur « {nom} »");
            }
        }

        // ------------------------------------------------------------------ S3 — F4 : le cold-open et la relance du coffre ne s'animent pas
        [UnityTest]
        public IEnumerator S3_ColdOpen_EtRelanceDuCoffre_LAccueilNeFondPas()
        {
            yield return MonterLeShellFige();
            Regie r = shell.RegieDeMouvement;
            var accueil = (RectTransform)shell.ContentSlot.Find("Tenant_DashboardController");
            Assert.IsNotNull(accueil, "précondition : l'Accueil du cold-open est monté");
            Assert.IsFalse(RegieMouvement.ValeurEcrite(accueil, Propriete.Alpha, out _), "cold-open : aucune écriture d'Alpha sur la racine de l'Accueil");
            Assert.AreEqual(0, Td955Outils.PistesSur(r, accueil), "cold-open : aucune piste sur la racine de l'Accueil (régie gelée : une piste y resterait)");

            // CONTRÔLE POSITIF (l'instrument voit une piste sur une racine) : la SECONDE surimpression, elle, fond
            float t0 = InstantNeuf();
            FiliereScreenController seconde = shell.MonterLocataireEnSurimpression<FiliereScreenController>();
            var racineSeconde = (RectTransform)seconde.transform;
            yield return null;
            Assert.IsTrue(RegieMouvement.ValeurEcrite(racineSeconde, Propriete.Alpha, out _), $"CONTRÔLE : la seconde surimpression « {racineSeconde.name} » fond — l'instrument voit ce que le cold-open ne produit pas");
            Assert.AreEqual(1, Td955Outils.PistesSur(r, racineSeconde));

            // la relance du coffre : le lancement REJOUÉ est un cold-open (F4), l'Accueil relancé ne fond pas non plus
            GameObject ancienAccueil = accueil.gameObject;
            shell.CoffreFerme();
            yield return null; yield return null;
            Assert.IsTrue(shell.CoffreFermeAffiche, "précondition : le coffre est fermé");
            shell.RouvrirLeCoffre();
            float attente = 0f;
            while ((shell.CurrentTab != AppShell.Tab.Empire || shell.ContentSlot.Find("Tenant_DashboardController") == null || shell.CoffreFermeAffiche) && attente < 45f)
            { attente += Time.deltaTime; yield return null; }
            Assert.AreEqual(AppShell.Tab.Empire, shell.CurrentTab, "le lancement rejoué a remonté l'Empire");
            var accueilRelance = (RectTransform)shell.ContentSlot.Find("Tenant_DashboardController");
            Assert.IsNotNull(accueilRelance, "le lancement rejoué a remonté l'Accueil");
            Assert.AreNotSame(ancienAccueil, accueilRelance.gameObject, "CONTRÔLE : c'est une racine NEUVE, pas celle d'avant la fermeture");
            Assert.IsFalse(RegieMouvement.ValeurEcrite(accueilRelance, Propriete.Alpha, out _), "relance du coffre : aucune écriture d'Alpha sur la racine de l'Accueil relancé");
            Assert.AreEqual(0, Td955Outils.PistesSur(r, accueilRelance), "relance du coffre : aucune piste sur la racine de l'Accueil relancé (régie gelée : une piste y resterait — le drapeau de la 1ʳᵉ surimpression est bien remis à faux)");
        }

        // ------------------------------------------------------------------ S4 — profondeur SEULE : la partie du locataire vit sous son hôte
        /// <summary>« La partie `partie` du locataire `hote` est un enfant de son hôte, lui-même enfant direct de `slot` » — la profondeur à deux crans, jamais « quelque part sous ».</summary>
        private static bool PartieSousSonHote(Transform slot, string hote, string partie)
        {
            Transform h = slot.Find(hote);
            return h != null && h.Find(partie) != null;
        }

        [UnityTest]
        public IEnumerator S4_ChaqueLocataire_BatitSousSaRacine_ProfondeurAssertee()
        {
            // CONTRÔLE POSITIF DU PRÉDICAT, sur arbres FABRIQUÉS : une partie posée directement sous le slot (le défaut que la garde existe pour voir) ⇒ faux ; sous l'hôte ⇒ vrai
            var slotFabrique = new GameObject("SlotFabrique", typeof(RectTransform)); montes.Add(slotFabrique);
            GameObject hoteOk = Td955Outils.Enfant(slotFabrique.transform, "Tenant_X"); Td955Outils.Enfant(hoteOk.transform, "XRoot");
            Td955Outils.Enfant(slotFabrique.transform, "Tenant_Y"); Td955Outils.Enfant(slotFabrique.transform, "YRoot");   // YRoot en FRÈRE de son hôte
            Assert.IsTrue(PartieSousSonHote(slotFabrique.transform, "Tenant_X", "XRoot"), "contrôle : partie sous l'hôte ⇒ vrai");
            Assert.IsFalse(PartieSousSonHote(slotFabrique.transform, "Tenant_Y", "YRoot"), "contrôle : partie en frère de l'hôte (SetMountParent(ContentSlot)) ⇒ faux — le prédicat mord");

            yield return MonterLeShellFige();
            // F2 : la carte de l'Empire (monté au cold-open) — sa partie `CityMapRoot` n'est PLUS jamais enfant direct de ContentSlot
            Assert.IsTrue(PartieSousSonHote(shell.ContentSlot, "Tenant_CityMapController", "CityMapRoot"), "F2 : « CityMapRoot » est un enfant de « Tenant_CityMapController », enfant direct de ContentSlot");
            Assert.IsNull(shell.ContentSlot.Find("CityMapRoot"), "F2 : « CityMapRoot » n'est pas un enfant DIRECT de ContentSlot");
            // F1 : la filière — sa racine vivait déjà sous l'hôte
            shell.MonterLocataireEnSurimpression<FiliereScreenController>();
            yield return null; yield return null;
            Assert.IsTrue(PartieSousSonHote(shell.ContentSlot, "Tenant_FiliereScreenController", "FiliereRoot"), "F1 : « FiliereRoot » est un enfant de « Tenant_FiliereScreenController », enfant direct de ContentSlot");
            Assert.IsNull(shell.ContentSlot.Find("FiliereRoot"), "F1 : « FiliereRoot » n'est pas un enfant DIRECT de ContentSlot");
        }

        // ------------------------------------------------------------------ S5 — compte seul : un locataire n'ajoute QU'UN enfant à ContentSlot (son hôte)
        // Locataires nommés. `DashboardController` est EXCLU, et la raison est écrite : `MonterPanneauxAccueil` ne pose JAMAIS quatre panneaux — `AccueilHlCard` (deux branches exclusives
        // `avecCarte` / `!avecCarte && !avecFile`), `AccueilLaSuite` (seulement dans le `else`) et `AccueilExceptionQueue` font 2, 2 ou 3 panneaux selon la branche, soit +3 ou +4 avec l'hôte, jamais +5 :
        // son delta dépend de la donnée de session, ce n'est pas un nombre qu'on puisse figer ici.
        [UnityTest]
        public IEnumerator S5_UnLocataireSansPanneauDuShell_AjouteUnSeulEnfantAContentSlot()
        {
            yield return MonterLeShellFige();
            Canvas.ForceUpdateCanvases();
            // CONTRÔLE POSITIF DE L'INSTRUMENT : un frère de plus sous ContentSlot fait bien passer le compte à +1 (le compte lit les enfants DIRECTS, au même point)
            int base0 = shell.ContentSlot.childCount;
            GameObject frere = Td955Outils.Enfant(shell.ContentSlot, "FrereDeControle");
            Assert.AreEqual(base0 + 1, shell.ContentSlot.childCount, "CONTRÔLE : un enfant posé par le test est compté");
            Object.DestroyImmediate(frere);
            Assert.AreEqual(base0, shell.ContentSlot.childCount, "CONTRÔLE : et son retrait aussi");

            var scenario = new (string nom, Func<MonoBehaviour> monter)[]
            {
                ("CityMapController", () => shell.MonterLocataireEnSurimpression<CityMapController>()),
                ("FiliereScreenController", () => shell.MonterLocataireEnSurimpression<FiliereScreenController>()),
                ("ExceptionDetailController", () => shell.MonterLocataireEnSurimpression<ExceptionDetailController>()),
            };
            foreach ((string nom, Func<MonoBehaviour> monter) in scenario)
            {
                yield return AttendreContentSlotStable();
                Canvas.ForceUpdateCanvases();
                int avant = shell.ContentSlot.childCount;
                MonoBehaviour locataire = monter();
                Assert.IsNotNull(locataire, $"{nom} : le shell a monté le locataire");
                yield return null; yield return null; yield return null;   // le `Start()` du locataire a bâti son UI
                Canvas.ForceUpdateCanvases();
                int apres = shell.ContentSlot.childCount;
                Assert.Greater(locataire.transform.childCount, 0, $"{nom} : le locataire a BÂTI quelque chose sous son hôte « {locataire.name} » (sinon « avant + 1 » serait vrai par l'hôte seul — revue ⊥ MINOR-3)");
                Assert.AreEqual(avant + 1, apres, $"{nom} : ContentSlot gagne UN enfant (l'hôte « {locataire.name} ») — un locataire qui bâtit un frère de son hôte donnerait +2 ({avant} → {apres})");
                Object.DestroyImmediate(locataire.gameObject);
            }
        }

        // ------------------------------------------------------------------ S6 — refus de quota : l'écran paraît d'un coup, rien n'est posé
        [UnityTest]
        public IEnumerator S6_QuotaSature_ShellEntreeRefusee_LaRacineParaitD_UnCoup_EtLeRefusEstCompte()
        {
            yield return MonterLeShellFige();
            Regie r = shell.RegieDeMouvement;
            int tenues = 0;
            // on sature jusqu'au refus : le quota est un plafond de la régie, pas un nombre recopié ici (patron P3e)
            for (int i = 0; i < 60; i++)
            {
                int refusAvant = r.Refus;
                var cible = new GameObject("Tenue" + i, typeof(RectTransform), typeof(CanvasGroup));
                montes.Add(cible);
                Handle t = RegieMouvement.Transitionner(CatalogueHud.BandeauSortie, (RectTransform)cible.transform, 1f, 0f);
                if (t.EstNul && r.Refus > refusAvant) break;
                tenues++;
            }
            Assert.Greater(tenues, 5, "des pistes non-Ambiance sont tenues avant le refus (CONTRÔLE de la préparation)");
            int refus = r.Refus;
            float t0 = InstantNeuf();
            FiliereScreenController refusee = shell.MonterLocataireEnSurimpression<FiliereScreenController>();
            var racine = (RectTransform)refusee.transform;
            Assert.AreEqual(refus + 1, r.Refus, $"le refus de `shell.entree` sur la racine « {racine.name} » est COMPTÉ : exactement un de plus");
            // ABSENCE assertée DÉLIBÉRÉMENT, et sa raison écrite : sur refus il n'existe aucune clé Alpha à lire (la régie n'a rien posé) ; « α racine = 1 » ne serait pas une valeur mais une absence déguisée
            Assert.IsNull(racine.GetComponent<CanvasGroup>(), $"refus ⇒ la régie n'a rien posé sur « {racine.name} » : il n'y a pas d'α à 0 à restituer");
            yield return null; yield return null;
            Td955Outils.A(r, t0 + 0.1f);
            Assert.IsNull(racine.GetComponent<CanvasGroup>(), $"toujours aucun CanvasGroup sur « {racine.name} » après des Tick : l'écran n'est jamais bloqué à α = 0");
            Assert.AreEqual(0, Td955Outils.PistesSur(r, racine), $"aucune piste vivante sur « {racine.name} »");
            Assert.AreEqual(1f, Td955Outils.AlphaDe(racine), 1e-4f, $"refusée ⇒ « {racine.name} » paraît d'un coup, à plein");

            // CONTRÔLE POSITIF : le quota libéré, la MÊME attache réussit — le CanvasGroup apparaît ; l'absence ci-dessus tenait donc bien au refus
            foreach (GameObject g in montes) if (g != null) Object.DestroyImmediate(g);
            montes.Clear();
            yield return null;   // le `Update` de la régie libère les pistes dont la cible est détruite
            InstantNeuf();
            FiliereScreenController admise = shell.MonterLocataireEnSurimpression<FiliereScreenController>();
            var racineAdmise = (RectTransform)admise.transform;
            yield return null;
            Assert.IsNotNull(racineAdmise.GetComponent<CanvasGroup>(), $"CONTRÔLE : quota libéré, l'attache réussit — la racine « {racineAdmise.name} » reçoit son CanvasGroup (forcer l'attache à réussir fait rougir l'assertion d'absence)");
        }

        // ------------------------------------------------------------------ S7 — fermée pendant le fondu : aucune fuite de piste, aucune exception
        [UnityTest]
        public IEnumerator S7_FermeePendantLeFondu_LaPisteNeFuitPas_AucuneException()
        {
            yield return MonterLeShellFige();
            Regie r = shell.RegieDeMouvement;
            rappelDesExceptions = (condition, pile, type) => { if (type == LogType.Exception) exceptionsVues.Add(condition); };
            Application.logMessageReceived += rappelDesExceptions;
            int avant = r.PistesVivantes;
            float t0 = InstantNeuf();
            FiliereScreenController surimpression = shell.MonterLocataireEnSurimpression<FiliereScreenController>();
            var racine = (RectTransform)surimpression.transform;
            yield return null;
            Td955Outils.A(r, t0 + 0.08f);   // mi-course
            Assert.AreEqual(1, Td955Outils.PistesSur(r, racine), $"CONTRÔLE : la piste de « {racine.name} » est vivante à mi-course");
            Assert.Greater(r.PistesVivantes, avant, "CONTRÔLE DE L'INSTRUMENT : la piste est comptée par PistesVivantes (sinon « revenu au niveau d'avant » ne voudrait rien dire)");
            Assert.IsTrue(shell.SurimpressionOuverte, "précondition : une surimpression est ouverte, `Depiler()` la dépile");
            string depile = shell.Depiler();
            Assert.AreEqual("surimpression", depile, "le geste (2) a dépilé la surimpression");
            yield return null; yield return null;   // `Object.Destroy` est différé
            Td955Outils.A(r, t0 + 0.5f);            // le Tick qui libère la piste de la cible détruite
            Td955Outils.A(r, t0 + 1.0f);            // et celui qui achève le fondu d'onglet de la racine remontée (160 ms, évalué à t0+0,5 pour la première fois)
            Assert.IsTrue(racine == null, "la racine de la surimpression est détruite");
            Assert.AreEqual(0, Td955Outils.PistesOrphelines(r), "aucune piste vivante ne vise une cible détruite : pas de fuite");
            Assert.LessOrEqual(r.PistesVivantes, avant, "PistesVivantes est revenu au niveau d'avant le montage (ou en dessous : l'Accueil dépilé n'est plus là)");
            Assert.IsEmpty(exceptionsVues, "aucune exception levée pendant la fermeture : " + string.Join(" | ", exceptionsVues));
        }

        // ------------------------------------------------------------------ S12 — le correctif de production de DistrictInteriorScreenController : un re-rendu du district ne recouvre plus la surimpression ouverte au-dessus
        [UnityTest]
        public IEnumerator S12_UnReRenduDuDistrict_NeRecouvrePasLaSurimpressionOuverteAuDessus()
        {
            yield return MonterLeShellFige();
            DistrictInteriorScreenController district = shell.MonterLocataireEnSurimpression<DistrictInteriorScreenController>();
            Transform hoteDistrict = district.transform;
            yield return null;
            district.Render(DistrictMinimal());
            yield return null;
            Transform racineDistrict = hoteDistrict.Find("DistrictInteriorRoot");
            Assert.IsNotNull(racineDistrict, "précondition : la racine du district est bâtie sous son hôte");
            FiliereScreenController dessus = shell.MonterLocataireEnSurimpression<FiliereScreenController>();
            Transform hoteDessus = dessus.transform;
            yield return null; yield return null;
            Transform dernier = shell.ContentSlot.GetChild(shell.ContentSlot.childCount - 1);
            Assert.AreEqual(hoteDessus, dernier, $"précondition : l'hôte de la surimpression « {hoteDessus.name} » est le dernier enfant de ContentSlot (c'est « {dernier.name} »)");
            Assert.Less(hoteDistrict.GetSiblingIndex(), hoteDessus.GetSiblingIndex(), $"précondition : le district « {hoteDistrict.name} » est SOUS la surimpression");
            district.Render(DistrictMinimal());   // le re-rendu
            // COHÉRENCE (NON discriminante — revue ⊥ MINOR-2 : l'hôte du district n'a qu'UN enfant, vrai avec ou sans le rejeu ; la falsifiabilité est portée par les deux assertions qui suivent) : le re-rendu a bien rejoué `root.SetAsLastSibling()` — à l'INTÉRIEUR de l'hôte du district (porter `:307` sur l'hôte ferait passer le district devant : rouge ci-dessous)
            Assert.AreEqual(racineDistrict.parent.childCount - 1, racineDistrict.GetSiblingIndex(), $"COHÉRENCE : « {racineDistrict.name} » est réaffirmée dernière sous son hôte « {racineDistrict.parent.name} »");
            dernier = shell.ContentSlot.GetChild(shell.ContentSlot.childCount - 1);
            Assert.AreEqual(hoteDessus, dernier, $"après le re-rendu du district, l'hôte de la surimpression « {hoteDessus.name} » est TOUJOURS le dernier enfant de ContentSlot (c'est « {dernier.name} »)");
            Assert.Less(hoteDistrict.GetSiblingIndex(), hoteDessus.GetSiblingIndex(), $"le district « {hoteDistrict.name} » reste sous la surimpression « {hoteDessus.name} »");
        }
    }

    // ====================================================================================================================================================================
    //  S8, S9, S10 — le harnais, et les deux gardes qui ferment la CLASSE
    // ====================================================================================================================================================================
    [Category("PassagesL1")]
    public class Td955GardesDeClassePlayModeTests
    {
        private GameObject shellGo;
        private AppShell shell;
        private readonly List<GameObject> montes = new List<GameObject>();
        private readonly List<string> exceptionsVues = new List<string>();
        private Application.LogCallback rappelDesExceptions;

        [TearDown]
        public void TearDown()
        {
            if (rappelDesExceptions != null) Application.logMessageReceived -= rappelDesExceptions;
            rappelDesExceptions = null;
            if (shell != null && shell.ShellCanvas != null) Object.Destroy(shell.ShellCanvas.gameObject);
            if (shellGo != null) Object.Destroy(shellGo);
            shell = null; shellGo = null;
            RegieMouvement.Oublier();
            MouvementReduit.OublierPourTest();
            I18nCatalog.Oublier();
            foreach (GameObject g in montes) if (g != null) Object.DestroyImmediate(g);
            montes.Clear();
            exceptionsVues.Clear();
            LogAssert.ignoreFailingMessages = false;
        }

        // ------------------------------------------------------------------ S8 — le harnais résout la feuille des DEUX côtés de l'hôte, dans le même appel
        [Test]
        public void S8_LeHarnais_ResoutLaFeuilleSousLHote_EtEnFrere_DansLeMemeAppel()
        {
            var slot = new GameObject("SlotFabrique", typeof(RectTransform)); montes.Add(slot);
            // cas 1 : la feuille d'un locataire qui bâtit sous sa racine — ENFANT de l'hôte
            GameObject hoteLieutenant = Td955Outils.Enfant(slot.transform, "Tenant_LieutenantScreenController");
            GameObject feuilleLieutenant = Td955Outils.Enfant(hoteLieutenant.transform, "LieutenantSheet");
            // cas 2 : une feuille posée par le shell — FRÈRE de l'hôte
            GameObject hoteAccueil = Td955Outils.Enfant(slot.transform, "Tenant_DashboardController");
            GameObject feuilleAccueil = Td955Outils.Enfant(slot.transform, "AccueilHlCard");
            Assert.AreEqual(feuilleLieutenant.transform, CaptureSousShell.ResoudreLaFeuille(hoteLieutenant.transform, "LieutenantSheet"), "cas 1 : « LieutenantSheet » résolue SOUS l'hôte (retirer la branche « enfants de l'hôte » rougit ici)");
            Assert.AreEqual(feuilleAccueil.transform, CaptureSousShell.ResoudreLaFeuille(hoteAccueil.transform, "AccueilHlCard"), "cas 2 : « AccueilHlCard » résolue EN FRÈRE de l'hôte (retirer la branche « frères » rougit ici)");
            // un nom présent des deux côtés : l'enfant de l'hôte l'emporte
            GameObject doublon = Td955Outils.Enfant(hoteAccueil.transform, "AccueilHlCard");
            Assert.AreEqual(doublon.transform, CaptureSousShell.ResoudreLaFeuille(hoteAccueil.transform, "AccueilHlCard"), "un nom présent sous l'hôte ET en frère : l'enfant de l'hôte est servi d'abord");
            // un nom absent des deux côtés : null (le harnais échoue alors en le disant)
            Assert.IsNull(CaptureSousShell.ResoudreLaFeuille(hoteLieutenant.transform, "FeuilleQuiNExistePas"), "un nom absent des deux côtés ⇒ null");
            Assert.IsNull(CaptureSousShell.ResoudreLaFeuille(null, "LieutenantSheet"), "pas d'hôte ⇒ null, sans exception");
        }

        // ------------------------------------------------------------------ S9 — garde de TEXTE : « lire ContentSlot comme parent ou fratrie DIRECTE », portée NOMMÉE
        // Balaie `Assets/Scripts`, `Assets/Tests`, `Assets/Editor` (`*.cs`) et `Tools` (`*.py`) et compte les lignes qui portent `ContentSlot` ET l'un des six jetons de parenté/fratrie,
        // hors commentaires de ligne entière. L'ensemble fichier:ligne doit être EXACTEMENT la liste déclarée.
        // ⚠️ CE QU'ELLE NE VOIT PAS, ET C'EST ÉCRIT ICI : une ligne qui atteint `ContentSlot` par une VARIABLE (`carte.transform.parent`, puis la fratrie de ce parent) ne nomme pas
        // `ContentSlot` et lui échappe. La seule instance connue est déclarée NOMMÉMENT ci-dessous (`SitesParVariable`) ; la forme générale est consignée en TD-1211 (garde de flot, hors lot).
        // ⚠️ Ce fichier-ci est exclu du balayage (ses fixtures fabriquées et ses `ContentSlot.childCount` se compteraient eux-mêmes) : une nouvelle lecture de ContentSlot écrite DANS ce
        // fichier échappe donc à S9 — il ne contient que des lectures de test, listées dans S5/S10.
        private const string FichierDeCeTest = "Assets/Tests/PlayMode/Td955SurimpressionEntreePlayModeTests.cs";

        private static readonly Regex JetonsDeParente = new Regex(@"\.parent\b|GetParent|GetChild\(|childCount|GetSiblingIndex\(|IsChildOf\(", RegexOptions.CultureInvariant);

        /// <summary>Les numéros de ligne (1-based) de `texte` qui portent `ContentSlot` et un jeton de parenté/fratrie, hors lignes entièrement commentées (`prefixeCommentaire`).</summary>
        internal static List<int> LignesDeLaClasse(string texte, string prefixeCommentaire = "//")
        {
            var lignes = new List<int>();
            if (string.IsNullOrEmpty(texte)) return lignes;
            string[] toutes = texte.Split('\n');
            for (int i = 0; i < toutes.Length; i++)
            {
                string l = toutes[i];
                if (l.IndexOf("ContentSlot", StringComparison.Ordinal) < 0) continue;
                if (l.TrimStart().StartsWith(prefixeCommentaire, StringComparison.Ordinal)) continue;
                if (JetonsDeParente.IsMatch(l)) lignes.Add(i + 1);
            }
            return lignes;
        }

        // Fixtures FABRIQUÉES (jamais le dépôt réel — patron F0_4c:532-538) : le motif mord là où il doit, et ne mord pas ailleurs.
        [TestCase("Assert.AreEqual(shell.ContentSlot, x.parent);", 1, TestName = "S9 positif — ContentSlot comparé à .parent")]
        [TestCase("Transform t = shell.ContentSlot.GetChild(0);", 1, TestName = "S9 positif — ContentSlot.GetChild(0)")]
        [TestCase("// ContentSlot en prose", 0, TestName = "S9 négatif — « ContentSlot » en prose")]
        [TestCase("// la lecture de ContentSlot.parent est en prose", 0, TestName = "S9 négatif — commentaire qui porte AUSSI un jeton (le filtre de commentaire mord)")]
        [TestCase("Transform p = x.parent;", 0, TestName = "S9 négatif — .parent sans ContentSlot")]
        [TestCase("", 0, TestName = "S9 anti-vacuité — texte vide ne matche jamais")]
        public void S9_LeMotif_DistingueLaLectureDeLaProse(string source, int attendu)
        {
            Assert.AreEqual(attendu, LignesDeLaClasse(source).Count);
        }

        /// <summary>La liste DÉCLARÉE : 40 lignes (5 « parent », 35 « fratrie »), 0 en `.py`, mesurées au commit de ce lot (hors lignes entièrement commentées), chacune classée à la main.
        /// Requalifiées par TD-955 (parent à deux crans : `x.parent == hôte` ET `hôte.parent == ContentSlot`) : AppShellPlayModeTests 228 et 247, DistrictInteriorDioramaPlayModeTests 143.
        /// SAUF : LocataireBatitDansLeSlotPlayModeTests 204 (nettoyage qui touche l'hôte, lequel emporte son sous-arbre), RetourGpLotBPlayModeTests 765 (parent d'un `GetComponentsInChildren` récursif).
        /// Les 35 lignes de fratrie lisent les enfants DIRECTS de `ContentSlot` (hôtes et nœuds du shell), inchangées par le lot.</summary>
        private static readonly string[] LignesDeclarees =
        {
            "Assets/Scripts/Shell/AppShell.cs:2155",
            "Assets/Scripts/Shell/AppShell.cs:2156",
            "Assets/Tests/PlayMode/AppShellPlayModeTests.cs:228",
            "Assets/Tests/PlayMode/AppShellPlayModeTests.cs:247",
            "Assets/Tests/PlayMode/AppShellPlayModeTests.cs:256",
            "Assets/Tests/PlayMode/CaptureSousShell.cs:257",
            "Assets/Tests/PlayMode/CaptureSousShell.cs:456",
            "Assets/Tests/PlayMode/CaptureSousShell.cs:457",
            "Assets/Tests/PlayMode/CaptureSousShell.cs:458",
            "Assets/Tests/PlayMode/CaptureSousShell.cs:492",
            "Assets/Tests/PlayMode/CaptureSousShell.cs:493",
            "Assets/Tests/PlayMode/CaptureSousShell.cs:498",
            "Assets/Tests/PlayMode/CaptureSousShell.cs:499",
            "Assets/Tests/PlayMode/CaptureSousShell.cs:502",
            "Assets/Tests/PlayMode/CaptureSousShell.cs:504",
            "Assets/Tests/PlayMode/CaptureSousShell.cs:624",
            "Assets/Tests/PlayMode/CaptureSousShell.cs:626",
            "Assets/Tests/PlayMode/CaptureSousShell.cs:1372",
            "Assets/Tests/PlayMode/CarteVillePlayModeTests.cs:210",
            "Assets/Tests/PlayMode/CharpenteMontageLocatairesPlayModeTests.cs:241",
            "Assets/Tests/PlayMode/CharpenteMontageLocatairesPlayModeTests.cs:424",
            "Assets/Tests/PlayMode/CharpenteOuvertureSessionOverlayPlayModeTests.cs:308",
            "Assets/Tests/PlayMode/CharpenteOuvertureSessionOverlayPlayModeTests.cs:449",
            "Assets/Tests/PlayMode/CharpenteOuvertureSessionOverlayPlayModeTests.cs:668",
            "Assets/Tests/PlayMode/CoffrePlayModeTests.cs:66",
            "Assets/Tests/PlayMode/ConflitDesignSystemCapturePlayModeTests.cs:82",
            "Assets/Tests/PlayMode/ConflitDesignSystemCapturePlayModeTests.cs:84",
            "Assets/Tests/PlayMode/DistrictInteriorDioramaPlayModeTests.cs:143",
            "Assets/Tests/PlayMode/FamilleCapturePlayModeTests.cs:105",
            "Assets/Tests/PlayMode/LocataireBatitDansLeSlotPlayModeTests.cs:204",
            "Assets/Tests/PlayMode/MenuPlusGeometriePlayModeTests.cs:237",
            "Assets/Tests/PlayMode/MenuPlusGeometriePlayModeTests.cs:239",
            "Assets/Tests/PlayMode/MenuPlusGeometriePlayModeTests.cs:263",
            "Assets/Tests/PlayMode/MenuPlusGeometriePlayModeTests.cs:265",
            "Assets/Tests/PlayMode/PassagesL1PlayModeTests.cs:394",
            "Assets/Tests/PlayMode/RetourGpLotBPlayModeTests.cs:765",
            "Assets/Tests/PlayMode/RetourGpLotBPlayModeTests.cs:799",
            "Assets/Tests/PlayMode/RetourGpLotBPlayModeTests.cs:800",
            "Assets/Tests/PlayMode/RetourSerie6PlayModeTests.cs:105",
            "Assets/Tests/PlayMode/RetourSerie6PlayModeTests.cs:106",
        };

        /// <summary>Le site qui atteint `ContentSlot` par une VARIABLE (hors de portée de S9, déclaré NOMMÉMENT) : la ligne qui lit le parent de l'hôte, dont la fratrie est balayée juste dessous.
        /// Le fragment est vérifié à la ligne déclarée : si le fichier bouge, ce test rougit en le nommant.</summary>
        private static readonly (string fichier, int ligne, string fragment)[] SitesParVariable =
        {
            ("Assets/Tests/PlayMode/CarteVillePlayModeTests.cs", 238, "carte.transform.parent"),
        };

        private static string RacineDuDepot() => Directory.GetParent(Application.dataPath).FullName;

        private static SortedSet<string> PopulationReelle()
        {
            string racine = RacineDuDepot();
            var population = new SortedSet<string>(StringComparer.Ordinal);
            foreach ((string dossier, string motif, string commentaire) in new[] { ("Assets/Scripts", "*.cs", "//"), ("Assets/Tests", "*.cs", "//"), ("Assets/Editor", "*.cs", "//"), ("Tools", "*.py", "#") })
            {
                string chemin = Path.Combine(racine, dossier);
                Assert.IsTrue(Directory.Exists(chemin), $"S9 : le dossier balayé « {dossier} » est introuvable à {chemin}");
                foreach (string fichier in Directory.GetFiles(chemin, motif, SearchOption.AllDirectories))
                {
                    string relatif = fichier.Substring(racine.Length + 1).Replace('\\', '/');
                    if (relatif == FichierDeCeTest) continue;
                    foreach (int n in LignesDeLaClasse(File.ReadAllText(fichier), commentaire)) population.Add(relatif + ":" + n);
                }
            }
            return population;
        }

        /// <summary>« Ce qui diffère » entre la population mesurée et la liste déclarée, en nommant chaque site ; vide si elles sont égales.</summary>
        internal static string Ecart(ICollection<string> mesuree, ICollection<string> declaree)
        {
            List<string> nouvelles = mesuree.Except(declaree).OrderBy(s => s, StringComparer.Ordinal).ToList();
            List<string> disparues = declaree.Except(mesuree).OrderBy(s => s, StringComparer.Ordinal).ToList();
            if (nouvelles.Count == 0 && disparues.Count == 0) return "";
            return $"NOUVELLES lectures de ContentSlot non déclarées ({nouvelles.Count}) : [{string.Join(", ", nouvelles)}] · "
                 + $"déclarées mais DISPARUES ou DÉPLACÉES ({disparues.Count}) : [{string.Join(", ", disparues)}]";
        }

        [Test]
        public void S9_LaPopulationDesLecturesDeContentSlot_EstExactementLaListeDeclaree()
        {
            SortedSet<string> mesuree = PopulationReelle();
            Assert.Greater(mesuree.Count, 0, "S9 : le balayage n'a rien trouvé — il ne mord plus (le motif est devenu FAUX ou les dossiers sont vides)");
            Assert.AreEqual(LignesDeclarees.Length, new HashSet<string>(LignesDeclarees).Count, "S9 : la liste déclarée ne porte aucun doublon");
            string ecart = Ecart(mesuree, LignesDeclarees);
            Assert.IsEmpty(ecart, "S9 : toute nouvelle lecture NOMMÉE de ContentSlot comme parent ou fratrie directe doit être classée (parent EFFECTIF à deux crans ? SAUF ?) puis ajoutée à la liste déclarée. " + ecart);
            foreach ((string fichier, int ligne, string fragment) in SitesParVariable)
            {
                string[] lignes = File.ReadAllText(Path.Combine(RacineDuDepot(), fichier)).Split('\n');
                Assert.GreaterOrEqual(lignes.Length, ligne, $"S9 : {fichier} n'a plus {ligne} lignes");
                StringAssert.Contains(fragment, lignes[ligne - 1], $"S9 : le site par variable déclaré {fichier}:{ligne} ne porte plus « {fragment} » — il a bougé (TD-1211 : la forme « variable » échappe à S9, son unique instance connue est déclarée ici)");
            }
        }

        [Test]
        public void S9_ControlePositif_UnSiteRetireDeLaListeDeclaree_FaitRougirEnLeNommant()
        {
            SortedSet<string> mesuree = PopulationReelle();
            Assert.Greater(mesuree.Count, 0);
            string retire = LignesDeclarees[LignesDeclarees.Length / 2];
            var amputee = LignesDeclarees.Where(s => s != retire).ToList();
            Assert.AreEqual(LignesDeclarees.Length - 1, amputee.Count, "contrôle : un site a bien été retiré de la liste");
            string ecart = Ecart(mesuree, amputee);
            Assert.IsNotEmpty(ecart, "CONTRÔLE : une liste amputée d'un site fait diverger la garde");
            StringAssert.Contains(retire, ecart, "CONTRÔLE : et la divergence NOMME le site retiré");
            Assert.IsEmpty(Ecart(mesuree, mesuree.ToList()), "CONTRÔLE : une liste identique à la population ne diverge pas");
        }

        // ------------------------------------------------------------------ S10 — garde STRUCTURELLE de production, population DÉRIVÉE par réflexion
        /// <summary>Les nœuds que LE SHELL pose lui-même sous `ContentSlot` (hors hôtes de locataires) — déclarés, et vérifiés contre le TEXTE d'`AppShell.cs` par `S10_LesNoeudsDuShell_…` :
        /// les trois panneaux de l'Accueil (`NouveauPanneauAccueil`), le menu Plus et le coffre fermé.</summary>
        private static readonly string[] NoeudsDuShellDeclares = { "AccueilExceptionQueue", "AccueilHlCard", "AccueilLaSuite", "CoffreFerme", "MenuPlus" };

        /// <summary>Plafond des locataires qui LÈVENT au montage (ou dans leurs deux premières frames) sans jeton ni réseau et sortent du jeu d'assertions — jamais de la population.
        /// Plafond posé AVANT le premier run (design §7 NON MESURÉ n°4) : le run le confirme ou le relève, par décision nommée.</summary>
        private const int PlafondDeLocatairesQuiLevent = 10;

        private static readonly Regex NoeudDePanneau = new Regex("NouveauPanneauAccueil<[A-Za-z]+>\\(\"([A-Za-z]+)\"", RegexOptions.CultureInvariant);
        private static readonly Regex NoeudNu = new Regex("new GameObject\\(\"(MenuPlus|CoffreFerme)\"", RegexOptions.CultureInvariant);

        internal static SortedSet<string> NoeudsPosesParLeShell(string texteAppShell)
        {
            var noms = new SortedSet<string>(StringComparer.Ordinal);
            if (string.IsNullOrEmpty(texteAppShell)) return noms;
            foreach (Match m in NoeudDePanneau.Matches(texteAppShell)) noms.Add(m.Groups[1].Value);
            foreach (Match m in NoeudNu.Matches(texteAppShell)) noms.Add(m.Groups[1].Value);
            return noms;
        }

        [Test]
        public void S10_LesNoeudsDuShell_SontCeuxQuAppShellPoseVraiment()
        {
            // CONTRÔLES de l'instrument sur texte FABRIQUÉ : il extrait un nom de panneau et un nœud nu, et rien d'un texte vide
            CollectionAssert.AreEqual(new[] { "Bar", "MenuPlus" }, NoeudsPosesParLeShell("x = NouveauPanneauAccueil<Foo>(\"Bar\", 0f, 1f);\nvar m = new GameObject(\"MenuPlus\", typeof(RectTransform));"), "contrôle positif de l'extraction");
            Assert.IsEmpty(NoeudsPosesParLeShell(""), "anti-vacuité de l'extraction : texte vide ⇒ aucun nœud");
            string chemin = Path.Combine(Application.dataPath, "Scripts", "Shell", "AppShell.cs");
            Assert.IsTrue(File.Exists(chemin), $"AppShell.cs introuvable à {chemin}");
            SortedSet<string> trouves = NoeudsPosesParLeShell(File.ReadAllText(chemin));
            Assert.AreEqual(5, trouves.Count, $"AppShell.cs pose 5 nœuds propres sous ContentSlot (3 panneaux de l'Accueil + MenuPlus + CoffreFerme) — l'extraction en rend {trouves.Count} : [{string.Join(", ", trouves)}]");
            CollectionAssert.AreEquivalent(NoeudsDuShellDeclares, trouves,
                "S10 : la liste des nœuds que le shell pose lui-même a divergé du texte d'AppShell.cs — un nœud neuf (ou disparu) doit être classé : ses Graphic sont-ils légitimement hors d'un hôte Tenant_* ?");
        }

        private static List<Type> LocatairesDuJeu()
        {
            return AppDomain.CurrentDomain.GetAssemblies()
                .Where(a => !a.FullName.Contains("Tests"))
                .SelectMany(a => { try { return a.GetTypes(); } catch (ReflectionTypeLoadException e) { return e.Types.Where(t => t != null); } })
                .Where(t => t.IsClass && !t.IsAbstract && typeof(IShellTenant).IsAssignableFrom(t) && typeof(MonoBehaviour).IsAssignableFrom(t)
                            && t.Namespace != null && t.Namespace.StartsWith("MafiaCleanCity", StringComparison.Ordinal))
                .OrderBy(t => t.FullName, StringComparer.Ordinal)
                .ToList();
        }

        [UnityTest]
        public IEnumerator S10_ToutLocataire_BatitSousSonHote_EtAucunGraphicNEchappeAUnHote()
        {
            LogAssert.ignoreFailingMessages = true;   // bruit d'authentification et de réseau des locataires montés sans jeton : la mesure est la structure
            shellGo = new GameObject("AppShell");
            shell = shellGo.AddComponent<AppShell>();
            float elapsed = 0f;
            while (shell.CurrentTab != AppShell.Tab.Empire && elapsed < 25f) { elapsed += Time.deltaTime; yield return null; }
            Assert.AreEqual(AppShell.Tab.Empire, shell.CurrentTab, "acquisition de session propre du shell résolue (Empire monté)");
            for (int i = 0; i < 12; i++) yield return null;   // l'Accueil du cold-open et ses panneaux sont posés

            List<Type> population = LocatairesDuJeu();
            Assert.GreaterOrEqual(population.Count, 30, $"seulement {population.Count} locataires lus par réflexion : le balayage ne mord plus (la population est DÉRIVÉE, jamais recopiée ; elle ne descend pas sous les 30 mesurés)");
            MethodInfo monter = typeof(AppShell).GetMethod("MonterLocataireEnSurimpression");
            Assert.IsNotNull(monter, "AppShell.MonterLocataireEnSurimpression<T>() doit exister — sans lui ce test ne monte rien");
            var declares = new HashSet<string>(NoeudsDuShellDeclares);
            RectTransform slot = shell.ContentSlot;

            // CONTRÔLE POSITIF DE (c), sur l'état initial puis sur un intrus : le cold-open est propre ; un Graphic posé en enfant direct de ContentSlot est vu ET nommé
            List<string> initiales = Td955Outils.GraphicsHorsDeTousLesHotes(slot, declares, null, out int graphicsInitiaux, out int hotesInitiaux);
            Assert.IsEmpty(initiales, "état initial (cold-open) : " + string.Join(" · ", initiales));
            Assert.Greater(hotesInitiaux, 0, "CONTRÔLE : le cold-open a au moins un hôte Tenant_* sous ContentSlot");
            var intrus = new GameObject("IntrusTD955", typeof(RectTransform), typeof(Image));
            intrus.transform.SetParent(slot, false);
            List<string> vues = Td955Outils.GraphicsHorsDeTousLesHotes(slot, declares, null, out _, out _);
            Assert.AreEqual(1, vues.Count, "CONTRÔLE : un Graphic hors hôte est vu — exactement un : " + string.Join(" · ", vues));
            StringAssert.Contains("IntrusTD955", vues[0], "CONTRÔLE : et il est NOMMÉ");
            Object.DestroyImmediate(intrus);

            rappelDesExceptions = (condition, pile, type) => { if (type == LogType.Exception) exceptionsVues.Add(condition); };
            Application.logMessageReceived += rappelDesExceptions;

            var violations = new List<string>();
            var levants = new List<string>();
            int montesEtMesures = 0, graphicsInspectes = graphicsInitiaux, locatairesQuiOntDessine = 0;
            var sansGraphic = new List<string>();
            foreach (Type t in population)
            {
                var avant = new HashSet<Transform>();
                for (int k = 0; k < slot.childCount; k++) avant.Add(slot.GetChild(k));
                exceptionsVues.Clear();
                MonoBehaviour locataire = null;
                string leve = null;
                try { locataire = (MonoBehaviour)monter.MakeGenericMethod(t).Invoke(shell, null); }
                catch (TargetInvocationException e) { leve = "exception au montage : " + (e.InnerException != null ? e.InnerException.GetType().Name + " " + e.InnerException.Message : e.Message); }
                catch (Exception e) { leve = "exception à l'appel : " + e.GetType().Name + " " + e.Message; }
                for (int f = 0; f < 5; f++) yield return null;   // `Start()` du locataire : son UI naît
                if (leve == null && exceptionsVues.Count > 0) leve = "exception dans ses premières frames : " + exceptionsVues[0];
                if (leve == null && locataire == null) leve = "détruit (ou jamais rendu) pendant son montage";
                if (leve != null)
                {
                    levants.Add($"{t.Name} ({leve})");
                }
                else
                {
                    Transform hote = locataire.transform;
                    Canvas.ForceUpdateCanvases();
                    // (a) l'hôte est un RectTransform dont le rect égale celui de ContentSlot
                    var hoteRect = hote as RectTransform;
                    Assert.IsNotNull(hoteRect, $"{t.Name} : l'hôte « {hote.name} » est un RectTransform");
                    Rect rh = hoteRect.rect, rc = slot.rect;
                    Assert.AreEqual(rc.width, rh.width, 0.5f, $"{t.Name} : la largeur de l'hôte « {hote.name} » égale celle de ContentSlot");
                    Assert.AreEqual(rc.height, rh.height, 0.5f, $"{t.Name} : la hauteur de l'hôte « {hote.name} » égale celle de ContentSlot");
                    Assert.AreEqual(rc.x, rh.x, 0.5f, $"{t.Name} : l'origine X de l'hôte « {hote.name} » égale celle de ContentSlot");
                    Assert.AreEqual(rc.y, rh.y, 0.5f, $"{t.Name} : l'origine Y de l'hôte « {hote.name} » égale celle de ContentSlot");
                    // (b) l'hôte est enfant DIRECT de ContentSlot
                    Assert.AreEqual(slot, hote.parent, $"{t.Name} : l'hôte « {hote.name} » est un enfant direct de ContentSlot");
                    // (c) tout Graphic apparu sous ContentSlot est sous un hôte Tenant_*, sauf les nœuds que le shell pose
                    List<string> v = Td955Outils.GraphicsHorsDeTousLesHotes(slot, declares, avant, out int graphics, out _);
                    graphicsInspectes += graphics;
                    if (hote.GetComponentsInChildren<Graphic>(true).Length > 0) locatairesQuiOntDessine++; else sansGraphic.Add(t.Name);   // revue ⊥ MINOR-3 : le total amorcé par le cold-open ne dit rien d'un locataire
                    foreach (string ligne in v) violations.Add($"{t.Name} : {ligne}");
                    montesEtMesures++;
                }
                // le monde est rendu tel qu'on l'a trouvé : tout ce que ce montage a posé sous ContentSlot (l'hôte, mais aussi un éventuel intrus) part avant le suivant
                for (int k = slot.childCount - 1; k >= 0; k--)
                {
                    Transform c = slot.GetChild(k);
                    if (!avant.Contains(c)) Object.DestroyImmediate(c.gameObject);
                }
            }

            foreach (string l in levants) Debug.Log("[TD-955 S10] locataire sorti du jeu d'assertions : " + l);
            Debug.Log($"[TD-955 S10] population={population.Count} montés et mesurés={montesEtMesures} levant={levants.Count} Graphic inspectés={graphicsInspectes}");
            Assert.IsEmpty(violations, $"{violations.Count} Graphic hors de tout hôte (un locataire rebâtit hors de sa racine — SetMountParent(ContentSlot) ?) :\n  · " + string.Join("\n  · ", violations));
            // ANTI-VACUITÉ : la population entière est montée ou NOMMÉE comme levant ; ce qui a été mesuré a de l'encre
            Assert.AreEqual(population.Count, montesEtMesures + levants.Count, "locataires montés et mesurés + locataires nommés comme levant = la population entière (le repli ne réduit JAMAIS la population)");
            Assert.LessOrEqual(levants.Count, PlafondDeLocatairesQuiLevent,
                $"{levants.Count} locataires lèvent (plafond déclaré {PlafondDeLocatairesQuiLevent}) : le jeu d'assertions se réduit trop — " + string.Join(" · ", levants));
            Assert.Greater(montesEtMesures, 0, "au moins un locataire a été monté et mesuré");
            Assert.Greater(graphicsInspectes, 0, "des Graphic ont été inspectés : sans eux, « aucun Graphic hors hôte » serait vrai à vide");
            Debug.Log($"[TD-955 S10] locataires dont l'hôte porte au moins un Graphic={locatairesQuiOntDessine}/{montesEtMesures} ; sans Graphic : " + string.Join(", ", sansGraphic));
            Assert.Greater(locatairesQuiOntDessine, 0, "au moins un locataire monté a dessiné sous son hôte (le total amorcé par le cold-open ne prouve rien d'un locataire)");
        }
    }

    // ====================================================================================================================================================================
    //  S11 — le contrôle d'occultation du harnais de capture mord encore, là où il mord : planche_l_accueil
    // ====================================================================================================================================================================
    // Le SEUL des cinq sites `nomFeuille` où il n'est pas court-circuité (design §2(d)) : `AccueilHlCard`, posé par le shell, naît AVANT `AccueilExceptionQueue`. MONDE RÉEL, aucun frère injecté.
    // ⚠️ Comme toute planche, ce test exige la paire d'identité de CAPTURE exportée (`IdentiteDeCaptureOuEchoue`) — il rougit sans elle, en le disant.
    // ⚠️ À LIRE APRÈS `[CHROME-CAPITALE]` (design §2(d) BLOCKING-1) : la moitié inverse n'asserte QUE l'absence du message d'occultation, jamais « la planche est verte » — un rouge de
    // `EchelleDuChromeOuEchoue` (la capitale du chrome, lue sur le PNG) ne doit pas la rendre illisible ; les autres échecs sont imprimés, pas jugés ici.
    [Category("PassagesL1")]
    public class Td955OccultationPlancheAccueilPlayModeTests
    {
        [TearDown] public void OublierLeCatalogue() => I18nCatalog.Oublier();

        [TearDown]
        public void LeverLeModeCapture() =>
            MafiaCleanCity.CityMap.DemoIdentityResolver.SortirModeCapture(GetType().Name);

        private Scene sceneDeDemarrage;

        private IEnumerator ChargerLaSceneDeDemarrageDuBuild()
        {
            LogAssert.ignoreFailingMessages = true;
            Assert.GreaterOrEqual(SceneManager.sceneCountInBuildSettings, 1, "Build Settings vides : aucune scène de démarrage.");
            string chemin = SceneUtility.GetScenePathByBuildIndex(0);
            Assert.IsNotEmpty(chemin, "la scène d'index de build 0 n'a pas de chemin");
            AsyncOperation chargement = SceneManager.LoadSceneAsync(chemin, LoadSceneMode.Single);
            while (chargement != null && !chargement.isDone) yield return null;
            yield return null;
            sceneDeDemarrage = SceneManager.GetActiveScene();
        }

        private static AppShell SondeShellDansLaScene(Scene scene)
        {
            if (!scene.IsValid() || !scene.isLoaded) return null;
            foreach (GameObject racine in scene.GetRootGameObjects())
            {
                AppShell trouve = racine.GetComponentInChildren<AppShell>(true);
                if (trouve != null) return trouve;
            }
            return null;
        }

        /// <summary>Le message d'occultation de `CaptureSousShell` (« … frère(s) NON DÉCLARÉ(S) se dessinent par dessus … »), reconnu sur des fragments ASCII — jamais sur l'accentuation.</summary>
        private static bool EstUnMessageDOccultation(string echec) =>
            echec != null && echec.Contains("NON D") && echec.Contains("dessinent par dessus");

        [UnityTest]
        public IEnumerator S11_PlancheAccueil_LeControleDOccultationMord_SansLeNomDeclare_EtSeTaitAvecLui()
        {
            // AVANT le shell : l'identité se résout à son démarrage, le mode capture doit déjà être posé (voir PlancheEcransManquantsCapturePlayModeTests)
            CaptureSousShell.IdentiteDeCaptureOuEchoue("td955_s11_accueil");
            yield return ChargerLaSceneDeDemarrageDuBuild();
            AppShell shell = SondeShellDansLaScene(sceneDeDemarrage);
            Assert.IsNotNull(shell, "aucun AppShell dans la scène de démarrage du build");
            var calme = new List<string>();
            yield return CaptureSousShell.AttendreUnShellCalme(shell, calme);
            Assert.IsEmpty(calme, "shell non capturable :\n  · " + string.Join("\n  · ", calme));

            // MOITIÉ 1 — `AccueilExceptionQueue` RETIRÉ de `freresAttendusAuDessus` : l'occultant est réel (il naît après `AccueilHlCard`, porte ≥ 4 Graphic) ⇒ le contrôle DOIT l'écrire, en le nommant.
            // Le contrôle s'arrête avant le rendu (`yield break`) : aucun PNG n'est écrit par cette moitié.
            var echecsSansLeNom = new List<string>();
            yield return CaptureSousShell.CapturerLocataire<DashboardController>(
                shell, "td955_s11_accueil_sans_le_nom", (e, _) => e.DashboardLoaded, echecsSansLeNom, monter: false,
                nomFeuille: "AccueilHlCard", freresAttendusAuDessus: new string[0]);
            string message = echecsSansLeNom.FirstOrDefault(EstUnMessageDOccultation);
            Assert.IsNotNull(message,
                "S11 : sans « AccueilExceptionQueue » déclaré, le contrôle d'occultation DOIT écrire son message (frère(s) NON DÉCLARÉ(S)) — il est devenu inerte sur son dernier site vivant. Échecs relevés :\n  · "
                + string.Join("\n  · ", echecsSansLeNom));
            StringAssert.Contains("AccueilExceptionQueue", message, "S11 : le message NOMME l'occultant");

            // MOITIÉ 2 — le nom REMIS : on asserte l'ABSENCE de ce message précis, jamais « la planche est verte ». Nom de planche distinct : cette moitié va jusqu'au rendu et écrit son PNG,
            // qui ne doit pas écraser `planche_l_accueil`.
            var echecsAvecLeNom = new List<string>();
            yield return CaptureSousShell.CapturerLocataire<DashboardController>(
                shell, "td955_s11_accueil_avec_le_nom", (e, _) => e.DashboardLoaded, echecsAvecLeNom, monter: false,
                nomFeuille: "AccueilHlCard", freresAttendusAuDessus: new[] { "AccueilExceptionQueue" });
            foreach (string autre in echecsAvecLeNom) Debug.Log("[TD-955 S11] échec relevé dans la moitié inverse (non jugé ici) : " + autre);
            Assert.IsFalse(echecsAvecLeNom.Any(EstUnMessageDOccultation),
                "S11 : « AccueilExceptionQueue » déclaré, le message d'occultation ne doit PAS être écrit. Échecs relevés :\n  · " + string.Join("\n  · ", echecsAvecLeNom));
        }
    }
}
