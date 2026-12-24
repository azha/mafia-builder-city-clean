using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.TestTools;
using MafiaCleanCity.Operational;
using MafiaCleanCity.CityMap;   // REUSE AuthClient (signup) — patron ㊲ OuvrirJoueurFrais
using MafiaCleanCity.Tests;     // SeederSupport.SafeCallsign
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Operational.Tests
{
    /// <summary>ecran_appro « La chaîne d'appro » — suite du chantier de métier du 2026-09-03.
    ///
    /// COUVERT : le montage structurel (CanvasRenderer, MaskableGraphic), la capture pour le juge
    /// visuel (armée, jamais exécutée cette passe — éditeur non lancé), un PARCOURS joueur réel
    /// (§P, signup → découverte du bâtiment → la route, patron `ReputationScreenPlayModeTests`
    /// (㊲) `OuvrirJoueurFrais`), les trois états pilotés par la donnée (§E, via `RendrePourTest`)
    /// et les résolveurs du seul domaine fermé confirmé (§R). NON EXÉCUTÉ cette passe (aucun test
    /// n'a tourné, seule la COMPILATION est prouvée — voir implementation-notes.md).
    /// NON COUVERT : le geste « EN COMMANDER » de bout en bout contre le vrai back (P1 s'arrête
    /// au chargement de la fiche, il ne passe pas de commande — `PasserCommandeEtRecharger()` est
    /// exposée pour un futur test qui le ferait), et l'état « livrée » (aucune maquette, copie
    /// inventée — voir implementation-notes.md § Deviations).</summary>
    [Category("EcranAppro")]
    public class ChaineDApproScreenPlayModeTests
    {
        // ⛔ TD-576, CLASSE « CATALOGUE » (2026-09-23) — cette classe charge le catalogue i18n (directement, ou en montant un
        // écran / le shell / la scène du build qui l'amorce) et ne le rendait JAMAIS : global statique, il passait à la classe
        // suivante. Mesuré : le 1er cas d'`ArchetypeServi_…` a hérité d'un bundle réel laissé en amont. Rendu à chaque test ;
        // la garde de sortie de MafiaCI nomme toute classe qui le laisserait encore chargé.
        [TearDown] public void OublierLeCatalogue() { MafiaCleanCity.I18n.I18nCatalog.Oublier(); MafiaCleanCity.I18n.I18nCatalog.LeverLEpingle(); MafiaCleanCity.I18n.I18nCatalog.LocaleVoulue = "en"; }

        // Mots servis comparés à du français : la classe épingle `fr` (lue dans `Amorcer`, l'épingle survit au boot).
        [SetUp] public void EpinglerLeFrancais() => MafiaCleanCity.I18n.I18nCatalog.EpinglerLaLangue("fr");

        // Les marges du chrome sont un global qui fuit d'une classe à l'autre, et le seuil de COUPE-APPRO les lit : chaque test part hors shell (0, 0) et rend ce qu'il a trouvé.
        private float hautAvant, basAvant;

        [SetUp]
        public void PartirHorsShell()
        {
            hautAvant = MafiaCleanCity.Shell.ShellChrome.TopInsetPx;
            basAvant = MafiaCleanCity.Shell.ShellChrome.BottomInsetPx;
            MafiaCleanCity.Shell.ShellChrome.PublierInsets(0f, 0f);
        }

        [TearDown] public void RendreLesMarges() => MafiaCleanCity.Shell.ShellChrome.PublierInsets(hautAvant, basAvant);

        private GameObject hostGo;
        private HashSet<int> ecransAvant = new HashSet<int>();

        // ⛔ TD-576, LA MÊME CLASSE (22/09) — le contrôleur CHARGE PAR LE RÉSEAU (`Charger()`), et le TearDown le
        // détruisait en `Destroy` DIFFÉRÉ : il survivait une frame au test, sa coroutine en vol. Il n'écrit aucun
        // `LogError`, donc son sursis n'avait encore accusé personne — c'est exactement la forme qui a produit le
        // rouge d'Ecran9, en silence. ⇒ `DestroyImmediate`, et la garde de sortie ci-dessous.
        private static IEnumerable<ChaineDApproScreenController> EcransVivants() =>
            Object.FindObjectsByType<ChaineDApproScreenController>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        /// <summary>Les écrans nés APRÈS le relevé du `[SetUp]` et encore vivants (un résidu d'une autre classe
        /// est dans le relevé : il n'accuse pas celle-ci).</summary>
        private List<string> Survivants()
        {
            var l = new List<string>();
            foreach (var e in EcransVivants())
                if (!ecransAvant.Contains(e.GetInstanceID())) l.Add(e.gameObject.name);
            return l;
        }

        [SetUp]
        public void ReleverLesEcrans()
        {
            ecransAvant = new HashSet<int>();
            foreach (var e in EcransVivants()) ecransAvant.Add(e.GetInstanceID());
        }

        [TearDown]
        public void TearDown()
        {
            GameObject reste = GameObject.Find("ChaineDApproRoot");
            while (reste != null) { Object.DestroyImmediate(reste); reste = GameObject.Find("ChaineDApproRoot"); }
            if (hostGo != null) Object.DestroyImmediate(hostGo);
            hostGo = null;

            // ⛔ GARDE DE SORTIE : zéro écran né pendant ce test encore vivant. Rouge ICI, le test FAUTIF est nommé.
            List<string> survivants = Survivants();
            Assert.IsEmpty(survivants, "TD-576 : écran(s) orphelin(s) en sortie de test — " +
                string.Join(", ", survivants) + ". Un montage hors de `hostGo` survit au TearDown.");
        }

        /// <summary>⛔ CONTRÔLE POSITIF de la garde de sortie : un écran monté hors de `hostGo` est NOMMÉ, et plus
        /// rien une fois détruit. Hôte INACTIF : ni `Awake` ni `Start`, aucune requête.</summary>
        [Test]
        public void LaGardeDeSortie_NommeUnEcranOrphelin()
        {
            var orphelin = new GameObject("EcranOrphelinVolontaire");
            orphelin.SetActive(false);
            orphelin.AddComponent<ChaineDApproScreenController>();
            try
            {
                CollectionAssert.Contains(Survivants(), "EcranOrphelinVolontaire",
                    "la garde ne voit pas un écran monté hors de `hostGo` : elle ne mordrait jamais");
            }
            finally { Object.DestroyImmediate(orphelin); }
            CollectionAssert.IsEmpty(Survivants(), "détruit en immédiat, il ne doit plus être compté");
        }

        /// <summary>La racine RÉELLE de l'écran n'est PAS `hostGo` : hors shell, le contrôleur
        /// découvre un Canvas et bâtit dessous (patron ㊲, ligne pour ligne). Chercher
        /// `hostGo.GetComponentsInChildren` rendrait ZÉRO en silence.</summary>
        private GameObject RacineEcran()
        {
            GameObject r = GameObject.Find("ChaineDApproRoot");
            Assert.IsNotNull(r, "ChaineDApproRoot introuvable : le contrôleur n'a pas construit sa " +
                                "mise en page (ni sous mountParent, ni sous un Canvas découvert)");
            return r;
        }

        private ChaineDApproScreenController MonterEcran()
        {
            hostGo = new GameObject("ChaineDApproScreen", typeof(RectTransform));
            var ecran = hostGo.AddComponent<ChaineDApproScreenController>();
            return ecran;
        }

        // ═══ 1. GARDE STRUCTURELLE — ne lit aucun pixel, ne dépend d'aucune résolution ═══════

        /// <summary>⛔ TOUT `Graphic` PORTE SON `CanvasRenderer`, et TOUT Graphic sous ce fond
        /// est `MaskableGraphic` (donc masquable par un futur `Mask` parent) — patron ㊲, garde
        /// structurelle AVANT toute garde de valeur (c'est celle qui a fermé la classe
        /// "occlusion par fratrie" en 12 lignes là où 4 tours de gardes pixel n'y voyaient rien).
        ///
        /// ⚠️ Anti-vacuité : `AddComponent<ChaineDApproScreenController>()` seul construit déjà le
        /// fond de `BuildLayout()` (appelé depuis `Awake()`), donc CETTE garde mord même sur le
        /// squelette non rempli — au moins 1 Graphic (le fond). Une fois le MÉTIER ICI de
        /// `BuildLayout()` rempli, relever le plancher `Assert.Greater(comptes, 1, ...)` vers une
        /// valeur qui reflète le contenu réel (㊲ l'a posé à 10).</summary>
        [UnityTest]
        public IEnumerator EcranApproS1_ToutGraphic_PorteSonCanvasRenderer()
        {
            MonterEcran();
            yield return null;   // laisser Awake()/BuildLayout() s'exécuter

            var sansRenderer = new List<string>();
            var nonMaskable = new List<string>();
            int comptes = 0;
            foreach (Graphic g in RacineEcran().GetComponentsInChildren<Graphic>(true))
            {
                comptes++;
                if (g.GetComponent<CanvasRenderer>() == null) sansRenderer.Add(g.name);
                if (!(g is MaskableGraphic)) nonMaskable.Add(g.name);
            }

            // ⛔ PLANCHER RELEVÉ (patron ㊲, note du squelette : « une fois BuildLayout() rempli,
            // relever le plancher vers une valeur qui reflète le contenu réel »). `BuildLayout()`
            // construit désormais, SANS aucune donnée (`MonterEcran()` seul, pas de `Charger()`) :
            // le fond (1) + le titre (1) + le sous-titre (1) — au moins 3, TOUJOURS, même à vide.
            // Valeur non vérifiée en éditeur (consigne : ne pas lancer Unity) — voir
            // implementation-notes.md § Deviations.
            Assert.Greater(comptes, 2,
                "moins de 3 Graphic dans l'arbre — le squelette (fond+titre+sous-titre) construit " +
                "par BuildLayout() n'est pas au complet, la garde suivante serait sous-scopée");
            Assert.IsEmpty(sansRenderer,
                "des Graphic sans CanvasRenderer ne dessinent RIEN, en silence : " +
                string.Join(", ", sansRenderer));
            Assert.IsEmpty(nonMaskable,
                "des Graphic non-MaskableGraphic ignoreraient tout Mask parent (un `Graphic` nu " +
                "dérivé sur mesure, jamais `UnityEngine.UI.Image`/`TextMeshProUGUI`) : " +
                string.Join(", ", nonMaskable));
        }

        // ═══ 2. LA CAPTURE HORS SHELL A ÉTÉ RETIRÉE — mesurée VIDE, et sa garde la certifiait ═
        //
        // ⛔⛔ Ce que le gabarit posait ici photographiait un écran NON MONTÉ et NON CHARGÉ :
        // `MonterEcran()` fait un `AddComponent` nu — pas de shell, pas de `SetMountParent`, pas
        // de jeton, pas d'appel à `Charger()` — puis la capture partait UNE frame plus tard.
        // Mesuré le 2026-09-03 sur les PNG produits, en comptant les teintes distinctes quantifiées
        // à 5 bits par canal, exactement comme la garde de variété du dépôt :
        //     ecran_appro_1080x1920.png                 →   2 teintes
        //     ecran_appro_1080x2400.png                 →   2 teintes
        //     planche_la_chaine_d_appro_1080x2400.png   → 563 teintes   (sous le chrome réel)
        //     planche_la_distribution_1080x2400.png     → 573 teintes   (sous le chrome réel)
        // Deux teintes, c'est un fond et un titre. Une session voisine a fait le même constat sur
        // ㉘ et a retiré la catégorie du filtre plutôt que de commiter l'image.
        //
        // ★ ET LA GARDE ANTI-VACUITÉ DU GABARIT CERTIFIAIT CE VIDE. Elle assertait
        // `horsFond > 0` — « l'image n'est pas parfaitement uniforme » — avec un plancher que son
        // propre commentaire déclarait « volontairement bas, à durcir une fois BuildLayout()
        // rempli ». Un écran qui rend son fond ET son titre la satisfait. *Une garde qui mesure la
        // mauvaise propriété est pire que pas de garde : elle certifie le défaut.* Et le
        // durcissement différé n'est jamais venu — un différé sans détecteur n'est pas un différé,
        // c'est un trou.
        //
        // ⇒ La capture de cet écran vit dans `PlancheChantierCCapturePlayModeTests`, qui le monte
        // SOUS LE CHROME RÉEL par `CaptureSousShell`, attend un chargement abouti, et mesure le
        // rect du locataire — pas l'encre de toute l'image. Deux résolutions sont par ailleurs hors
        // du régime de la semaine (une capture par écran).
        // ⚠️ Le patron retiré ici existe encore dans 5 autres suites du dépôt, dont 3 montent
        // aussi hors shell : ce lot ferme l'instance, pas la classe.

        // ═══ Fixture parcours : un joueur à soi, patron ㊲ `OuvrirJoueurFrais` ═══════════════════

        private static string BaseUrl => MafiaCleanCity.AdresseDuBack.Url;   // la source du shell (garde de classe, 26/09)
        private static int callsignSeq;
        private string token;

        private IEnumerator OuvrirJoueurFrais()
        {
            var auth = new AuthClient { BaseUrl = BaseUrl };
            string callsign = SeederSupport.SafeCallsign("appro", ref callsignSeq);
            string err = null;
            token = null;
            yield return auth.SignUp(callsign, "screen-appro-pw", t => token = t, e => err = e);
            Assert.IsNull(err, $"signup a échoué : {err}");
            Assert.IsNotNull(token, "signup n'a pas rendu de jeton");

            // ⛔ Le régime, RÉTABLI et non supposé (patron ㊲) : on ferme toute session qu'un
            // voisin — ou ce signup lui-même — aurait pu laisser ouverte.
            yield return FermerSession();
        }

        private IEnumerator FermerSession()
        {
            using (var req = new UnityEngine.Networking.UnityWebRequest(
                       BaseUrl + "/v1/session/close", "POST"))
            {
                req.uploadHandler = new UnityEngine.Networking.UploadHandlerRaw(
                    System.Text.Encoding.UTF8.GetBytes("{}"));
                req.downloadHandler = new UnityEngine.Networking.DownloadHandlerBuffer();
                req.SetRequestHeader("Content-Type", "application/json");
                MafiaCleanCity.ClientHttp.Authentifier(req, token);
                MafiaCleanCity.ClientHttp.Idempotent(req);
                yield return req.SendWebRequest();
                // Un 404/409 est normal si aucune session n'est ouverte : on ferme, on n'exige pas.
            }
        }

        // ═══ P — PARCOURS joueur réel (doctrine 4-couches, CLAUDE.md § « quatre couches ») ═══════
        //
        // signup → découverte du bâtiment (§4/§5 du brief, districts+interior, JAMAIS un seed
        // SQL) → `GET .../precursors`. C'est le SEUL test qui ferme les six formes de chaîne
        // morte pour cet écran : un vert ici prouve qu'un joueur qui vient de naître peut
        // atteindre sa fiche, pas seulement que le moteur calcule juste.
        [UnityTest]
        public IEnumerator EcranApproP1_ParcoursJoueurReel_DecouvreSonBatimentEtChargeLaFiche()
        {
            yield return OuvrirJoueurFrais();

            var ecran = MonterEcran();
            ecran.SetToken(token);
            yield return ecran.Charger();

            Assert.IsNotNull(ecran.BuildingIdDecouvert,
                "aucun bâtiment découvert — la prémisse de cet écran (un district PLAYER_HELD " +
                "possédant au moins un bâtiment sur un compte fraîchement signé) ne tient pas, " +
                "et ce n'est pas un défaut de CET écran mais du kit de départ");
            Assert.IsNull(ecran.DerniereErreur, $"Charger() a levé une erreur : {ecran.DerniereErreur}");
            Assert.IsNotNull(ecran.DernierChargement,
                "GET /v1/operational/precursors n'a rien rendu pour le bâtiment découvert");

            // Épingle sur l'ENSEMBLE DE CLÉS consommé (précédent maison :
            // tutorial_overlay_session_open_non_regression.spec.ts) — les 9 clés mesurées le
            // 2026-09-03, pas un sous-ensemble choisi après coup.
            GetOperationalPrecursorsResponseDto dto = ecran.DernierChargement;
            Assert.IsNotNull(dto.building, "clé absente : building");
            Assert.IsNotNull(dto.precursor_type, "clé absente : precursor_type");
            Assert.IsNotNull(dto.stock_band, "clé absente : stock_band");
            Assert.IsNotNull(dto.stock_liters_label, "clé absente : stock_liters_label");
            Assert.IsNotNull(dto.price_trend_bucket, "clé absente : price_trend_bucket");
            Assert.IsNotNull(dto.supplier_pressure_bucket, "clé absente : supplier_pressure_bucket");
            // has_pending_order / has_arrived_order / scarcity_active sont des bool — toujours
            // présents côté C# (pas de forme "absente" possible pour un champ non-nullable).

            Assert.Greater(ecran.RenderedTexts.Count, 0, "aucun texte rendu — la fiche est vide");
        }

        // ═══ E — États pilotés par la donnée (RendrePourTest, patron ㊲ §5) ═════════════════════
        //
        // ⛔ Ne prouvent jamais que le back émet ces corps — seulement ce que l'écran EN FAIT.
        // La preuve du corps RÉEL est P1 ci-dessus.

        private static GetOperationalPrecursorsResponseDto CorpsFabrique(
            bool enCours = false, bool arrivee = false, string stockBand = "NONE",
            string prixBucket = "UP", string pressionBucket = "STRAINED", bool penurie = true)
        {
            return new GetOperationalPrecursorsResponseDto
            {
                building = "00000000-0000-4000-8000-000000000000",
                precursor_type = "PYRALIN",
                stock_band = stockBand,
                has_pending_order = enCours,
                has_arrived_order = arrivee,
                stock_liters_label = "0 L",
                price_trend_bucket = prixBucket,
                scarcity_active = penurie,
                supplier_pressure_bucket = pressionBucket,
                units_per_batch = 2,
                order_cost_cents_for_batch = "12000",
                unit_price_cents = "6000",
            };
        }

        private static string Montant(string centimes) =>
            MafiaCleanCity.Shell.Argent.AuCentime(centimes, MafiaCleanCity.I18n.I18nCatalog.Locale == "en" ? "en" : "fr");

        // ═══ L2-a — commander de quoi faire UNE cuisson, dire le prix, montrer le solde ═══════

        [Test]
        public void EcranApproL1_LaQuantiteSuitLaCleServie_EtRienNePartSansQuantiteNiDevis()
        {
            GetOperationalPrecursorsResponseDto dto = CorpsFabrique();
            Assert.AreEqual(2, ChaineDApproScreenController.CorpsDeCommande(dto).quantity_units);
            dto.units_per_batch = 3;
            Assert.AreEqual(3, ChaineDApproScreenController.CorpsDeCommande(dto).quantity_units, "la quantité SUIT la clé");
            Assert.AreEqual("PYRALIN", ChaineDApproScreenController.CorpsDeCommande(dto).precursor_type);
            Assert.AreEqual(dto.building, ChaineDApproScreenController.CorpsDeCommande(dto).building_id);
            Assert.IsNull(ChaineDApproScreenController.CorpsDeCommande(null));
            dto.units_per_batch = 0;
            Assert.IsNull(ChaineDApproScreenController.CorpsDeCommande(dto), "sans quantité : aucun envoi");
            dto.units_per_batch = 2;
            dto.order_cost_cents_for_batch = "";
            Assert.IsNull(ChaineDApproScreenController.CorpsDeCommande(dto), "sans devis : aucun envoi");
            dto.order_cost_cents_for_batch = "douze";
            Assert.IsNull(ChaineDApproScreenController.CorpsDeCommande(dto), "devis illisible : aucun envoi");
        }

        /// <summary>Deux appels pendant qu'une commande est en vol ⇒ un seul part. Les coroutines sont avancées à la main
        /// jusqu'à leur premier `yield` (l'appel réseau), jamais jusqu'au serveur.</summary>
        [Test]
        public void EcranApproL1b_UneSeuleCommandeEnVol()
        {
            var ecran = MonterEcran();
            ecran.RendrePourTest(CorpsFabrique());
            IEnumerator premiere = ecran.PasserCommandeEtRecharger();
            Assert.IsTrue(premiere.MoveNext(), "contrôle positif : la première part");
            Assert.IsFalse(ecran.PasserCommandeEtRecharger().MoveNext(), "la seconde ne part pas");
            ((System.IDisposable)premiere).Dispose();
            IEnumerator suivante = ecran.PasserCommandeEtRecharger();
            Assert.IsTrue(suivante.MoveNext(), "la première finie, on peut recommander");
            ((System.IDisposable)suivante).Dispose();
        }

        [UnityTest]
        public IEnumerator EcranApproL2_DevisEtPrixLusALEcran_BoutonMortSansDevis()
        {
            var ecran = MonterEcran();
            GetOperationalPrecursorsResponseDto dto = CorpsFabrique();
            dto.unit_price_cents = "6000";
            ecran.RendrePourTest(dto);
            yield return null;
            CollectionAssert.Contains(ecran.RenderedTexts, Montant("12000") + " partent du compte.", "le devis, près du geste");
            CollectionAssert.Contains(ecran.RenderedTexts, "le prix monte · " + Montant("6000"), "le prix d'une unité, à côté de la tendance");
            Assert.IsTrue(Trouver(RacineEcran().transform, "Geste").GetComponent<Button>().interactable);

            dto.order_cost_cents_for_batch = null;
            ecran.RendrePourTest(dto);
            yield return null;
            Transform geste = Trouver(RacineEcran().transform, "Geste");
            Assert.IsFalse(geste.GetComponent<Button>().interactable, "sans devis : bouton inactif");
            Assert.IsNull(Trouver(geste, "Legende"), "sans devis : aucun montant");

            // PRIX EXACTS : devis et prix d'une unité non ronds, au centime ; unité illisible, la tendance seule
            dto.order_cost_cents_for_batch = "12050";
            dto.unit_price_cents = "6025";
            ecran.RendrePourTest(dto);
            yield return null;
            CollectionAssert.Contains(ecran.RenderedTexts, "120,50" + MafiaCleanCity.Shell.Argent.EspaceFine + "€ partent du compte.");
            CollectionAssert.Contains(ecran.RenderedTexts, "le prix monte · 60,25" + MafiaCleanCity.Shell.Argent.EspaceFine + "€");

            dto.unit_price_cents = "douze";
            ecran.RendrePourTest(dto);
            yield return null;
            CollectionAssert.Contains(ecran.RenderedTexts, "le prix monte", "unité illisible : la tendance seule");
            CollectionAssert.DoesNotContain(ecran.RenderedTexts, "le prix monte · " + MafiaCleanCity.Shell.Argent.Absent);
        }

        [UnityTest]
        public IEnumerator EcranApproL3_LaRepliqueNeSeDitQueLEtagereVide()
        {
            var ecran = MonterEcran();
            GetOperationalPrecursorsResponseDto dto = CorpsFabrique();
            dto.precursor_type = "THALMITE";   // réplique générique, sans roster
            ecran.RendrePourTest(dto);
            yield return null;
            Assert.IsNotNull(Trouver(RacineEcran().transform, "Replique"), "contrôle positif : étagère vide ⇒ la réplique");
            dto.stock_band = "LOW";
            ecran.RendrePourTest(dto);
            yield return null;
            yield return null;
            Assert.IsNull(Trouver(RacineEcran().transform, "Replique"), "TD-1598 : il en reste ⇒ pas de « il n’y en a plus »");
        }

        /// <summary>Le geste de bout en bout, contre le vrai back : le solde rendu est celui du serveur, sur l'écran ET dans la
        /// barre du haut. ⚠️ Exige une pile qui porte prix-exacts P3 ; sans elle le test se déclare IGNORÉ, il ne prouve rien.</summary>
        [UnityTest]
        public IEnumerator EcranApproL4_ApresLaCommande_LeSoldeEstDit_EtLaBarreDuHautRelit()
        {
            yield return OuvrirJoueurFrais();
            var ecran = MonterEcran();
            ecran.SetToken(token);
            // l'écran se charge lui-même au montage : un `Charger()` de plus ici referait la course contre lui
            float limite = Time.realtimeSinceStartup + 20f;
            while (ecran.DernierChargement == null && Time.realtimeSinceStartup < limite) yield return null;
            Assert.IsNotNull(ecran.DernierChargement, "la fiche n'est pas chargée : " + ecran.DerniereErreur);
            if (ChaineDApproScreenController.CorpsDeCommande(ecran.DernierChargement) == null)
                Assert.Ignore("pile sans prix-exacts P3 : ni units_per_batch ni devis servis — L2-a NON vérifié de bout en bout");

            var hote = new GameObject("L4_TopBar", typeof(RectTransform));
            try
            {
                var barre = hote.AddComponent<MafiaCleanCity.Shell.TopBarController>();
                yield return barre.Load(token, false, 1);
                string avant = barre.RenderedCashText;
                string soldeAvant = null;
                yield return new DashboardClient { BaseUrl = BaseUrl }.GetWallet(token, w => soldeAvant = w.cash_cents,
                    (c, m) => Debug.LogWarning($"wallet {c} {m}"));
                Assert.IsNotNull(soldeAvant, "le portefeuille d'avant le geste n'est pas lu");
                // Le devis est PÉRISSABLE (le cours est par type, la demande de tous les joueurs le déplace) : relu JUSTE avant l'appui,
                // puis égalité stricte. Un cours qui bouge dans cet intervalle rougit, il ne passe jamais au vert.
                yield return ecran.Charger();
                Assert.IsNotNull(ecran.DernierChargement, "fiche non relue avant la commande : " + ecran.DerniereErreur);
                string devis = ecran.DernierChargement.order_cost_cents_for_batch;

                yield return ecran.PasserCommandeEtRecharger();
                Assert.IsNotEmpty(ecran.SoldeApresCommande, "pas de cash_cents_after : " + ecran.DerniereErreur);
                Assert.AreEqual(devis, ecran.DernierDebitCommande, "le débit n'est pas le devis annoncé (le cours a-t-il bougé entre la relecture et l'appui ?)");
                Assert.AreEqual(decimal.Parse(soldeAvant) - decimal.Parse(ecran.DernierDebitCommande), decimal.Parse(ecran.SoldeApresCommande),
                    "solde avant − débit ≠ solde rendu");
                CollectionAssert.Contains(ecran.RenderedTexts, "Il vous reste " + Montant(ecran.SoldeApresCommande) + ".");

                string attendu = MafiaCleanCity.Shell.TopBarController.FormatCash(ecran.SoldeApresCommande,
                    MafiaCleanCity.I18n.I18nCatalog.LocaleDArgent());
                Assert.AreNotEqual(attendu, avant, "prémisse : le débit change le texte du HUD");
                float fin = Time.realtimeSinceStartup + 10f;
                while (barre.RenderedCashText != attendu && Time.realtimeSinceStartup < fin) yield return null;
                Assert.AreEqual(attendu, barre.RenderedCashText, "la barre du haut n'a pas relu le portefeuille");
            }
            finally { Object.DestroyImmediate(hote); }
        }

        [UnityTest]
        public IEnumerator EcranApproE1_EtatRepos_ConstruitLaFicheEtLeBoutonActif()
        {
            var ecran = MonterEcran();
            ecran.RendrePourTest(CorpsFabrique());
            yield return null;

            // Les quatre valeurs de la fiche (m-48), le bouton, et la pénurie (scarcity_active).
            CollectionAssert.Contains(ecran.RenderedTexts, "il n’y a plus rien · 0 L",
                "ligne CE QU'IL EN RESTE absente ou mal composée");
            CollectionAssert.Contains(ecran.RenderedTexts, "le prix monte · " + Montant("6000"), "résolveur prix (UP) muet");
            CollectionAssert.Contains(ecran.RenderedTexts, "il vous fait attendre exprès",
                "résolveur fournisseur (STRAINED) muet");
            CollectionAssert.Contains(ecran.RenderedTexts, "EN COMMANDER",
                "le bouton n'est pas construit en état repos");
            CollectionAssert.Contains(ecran.RenderedTexts, "Il y a une pénurie en ville",
                "scarcity_active=true ne produit pas la bannière");
        }

        private static Rect Monde(RectTransform rt)
        {
            var c = new Vector3[4];
            rt.GetWorldCorners(c);
            return Rect.MinMaxRect(c[0].x, c[0].y, c[2].x, c[2].y);
        }

        private static Transform Trouver(Transform racine, string nom)
        {
            foreach (Transform x in racine.GetComponentsInChildren<Transform>(true))
                if (x.name == nom) return x;
            return null;
        }

        /// <summary>㉚ B2 / B3 (juge du 07/10, corrigés le 08/10) — gardes d'EFFET : la perforation a des texels opaques ET des vides, sur toute la largeur du bon,
        /// et le geste porte sa légende À DROITE de son libellé. La perforation est reposée quand le bon est RE-rendu.</summary>
        [UnityTest]
        public IEnumerator EcranApproE1b_PerforationDuBon_EtLegendeDuGeste()
        {
            var ecran = MonterEcran();
            ecran.RendrePourTest(CorpsFabrique());
            yield return null;
            yield return null;
            Canvas.ForceUpdateCanvases();
            Transform racine = RacineEcran().transform;

            Transform fiche = Trouver(racine, "Fiche");
            Transform perfo = Trouver(fiche, "Perforation");
            Assert.IsNotNull(perfo, "B2 : le bon porte sa perforation (`.bon::after`)");
            Image img = perfo.GetComponent<Image>();
            Assert.IsNotNull(perfo.GetComponent<CanvasRenderer>());
            Assert.AreEqual(Image.Type.Tiled, img.type, "un motif répété, pas un aplat");
            Texture2D tex = img.sprite.texture;
            int opaques = 0, vides = 0;
            foreach (Color32 px in tex.GetPixels32()) { if (px.a > 0) opaques++; else vides++; }
            Assert.Greater(opaques, 0, "B2 : des créneaux opaques");
            Assert.Greater(vides, 0, "B2 : …séparés de vides (`#cbbfa4 0 4px, transparent 4px 8px`)");
            Assert.AreEqual(opaques, vides, "B2 : trait = vide (4 px / 4 px)");
            Rect rf = Monde((RectTransform)fiche), rp = Monde((RectTransform)perfo);
            Assert.AreEqual(rf.width, rp.width, 0.5f, "B2 : sur toute la largeur du bon (`left:0;right:0`)");
            Assert.AreEqual(rf.yMin, rp.yMin, 0.5f, "B2 : au bas du bon (`bottom:0`)");
            Assert.Greater(rp.height, 0.4f, "B2 : une hauteur RENDUE");

            // B3 : la légende du geste, à droite de son libellé
            Transform geste = Trouver(racine, "Geste");
            Assert.IsNotNull(geste, "le geste de la bande basse");
            var lib = Trouver(geste, "Libelle").GetComponent<TMPro.TextMeshProUGUI>();
            var leg = Trouver(geste, "Legende").GetComponent<TMPro.TextMeshProUGUI>();
            Assert.AreEqual("EN COMMANDER", lib.text);
            Assert.AreEqual(Montant("12000") + " partent du compte.", leg.text, "B3 : la note de droite du geste (cadre 48)");
            Assert.Greater(Monde(leg.rectTransform).center.x, Monde(lib.rectTransform).center.x, "B3 : à DROITE du libellé");
            Assert.Less(Monde(leg.rectTransform).xMax, Monde((RectTransform)geste).xMax, "B3 : dans le geste");

            // le bon re-rendu (commande en cours) garde sa perforation
            ecran.RendrePourTest(CorpsFabrique(enCours: true, penurie: false));
            yield return null;
            Assert.IsNotNull(Trouver(Trouver(RacineEcran().transform, "Fiche"), "Perforation"), "B2 : reposée après un nouveau rendu");
        }

        [UnityTest]
        public IEnumerator EcranApproE2_EtatCommandeEnCours_AfficheLaLigneCommandeSansBouton()
        {
            var ecran = MonterEcran();
            ecran.RendrePourTest(CorpsFabrique(enCours: true, penurie: false));
            yield return null;

            CollectionAssert.Contains(ecran.RenderedTexts, "est en route",
                "la 5e ligne LA COMMANDE n'apparaît pas quand has_pending_order=true");
            CollectionAssert.DoesNotContain(ecran.RenderedTexts, "EN COMMANDER",
                "le bouton EN COMMANDER ne doit PAS être construit pendant une commande en cours " +
                "(m-49 : aucun bouton actif, seulement une note système)");
        }

        /// <summary>Les deux usages et « est en route » passent par le catalogue : valeurs injectées DIFFÉRENTES du repli, clés écrites en
        /// clair (`ValeurAttendue` retomberait sur le repli). Un des trois sites redevenu littéral nu rougit ici, pas en E2.</summary>
        [UnityTest]
        public IEnumerator EcranApproE2b_UsageEtCommande_SontLusAuCatalogue()
        {
            var ecran = MonterEcran();
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string>
            {
                { "appro.bloc.pour_le_brindle", "usage servi brindle" },
                { "appro.bloc.sert_a_la_production", "usage servi production" },
                { "appro.bloc.est_en_route", "commande servie" },
            });

            ecran.RendrePourTest(CorpsFabrique());
            yield return null;
            Assert.AreEqual("usage servi brindle", ValeurDeLaLigne("a_quoi_ca_sert"), "PYRALIN : appro.bloc.pour_le_brindle");

            GetOperationalPrecursorsResponseDto autre = CorpsFabrique();
            autre.precursor_type = "THALMITE";
            ecran.RendrePourTest(autre);
            yield return null;   // `ViderLaFiche` détruit en différé : sans cette frame, l'ancienne ligne serait lue
            Assert.AreEqual("usage servi production", ValeurDeLaLigne("a_quoi_ca_sert"), "autre type : appro.bloc.sert_a_la_production");

            ecran.RendrePourTest(CorpsFabrique(enCours: true, penurie: false));
            yield return null;
            Assert.AreEqual("commande servie", ValeurDeLaLigne("la_commande"), "commande en cours : appro.bloc.est_en_route");
        }

        private string ValeurDeLaLigne(string idStable)
        {
            Transform ligne = Trouver(Trouver(RacineEcran().transform, "Fiche"), "Ligne_" + idStable);
            Assert.IsNotNull(ligne, "ligne absente du bon : " + idStable);
            return Trouver(ligne, "Valeur").GetComponent<TMPro.TextMeshProUGUI>().text;
        }

        [UnityTest]
        public IEnumerator EcranApproE3_ChaineVide_AfficheUnMessageHonnetePasUneListeFabriquee()
        {
            var ecran = MonterEcran();
            ecran.RendrePourTestChaine(new GetSupplyChainGraphResponseDto
            {
                nodes = new SupplyChainNodeDto[0],
                legs = new SupplyChainLegDto[0],
                routes = new SupplyChainRouteDto[0],
            });
            yield return null;

            CollectionAssert.Contains(ecran.RenderedTexts,
                ValeurAttendue.De("appro", "bloc", "Rien à remonter pour l’instant — la chaîne ne connaît aucun maillon sur ce compte."),
                "l'état vide de la section chaîne n'affiche pas le message honnête attendu");
            // Anti-fabrication : aucun des libellés de crans de la maquette (m-50/51/52, jamais
            // sourcés) ne doit apparaître.
            CollectionAssert.DoesNotContain(ecran.RenderedTexts, "Le labo de Spine-B",
                "un cran de la maquette d'enquête a été fabriqué alors qu'aucune donnée ne le porte");
        }

        // ═══ G — Cadre 154 « La chaîne vue du graphe » (atelier 4ae50cca, RATIFIÉ ; design `Tools/appro-maillons/DESIGN.md`) ═══════════
        //
        // ⛔ TD-985 FERMÉE : le détecteur « titre + phrase provisoire = 2 enfants » est REMPLACÉ par les gardes d'effet ci-dessous (la phrase
        // provisoire et celle de la table 63 sont retirées, rulings f2 (A) et (a) du 11/11). Le corps de G1 est le cadre MÊME : 5 maillons
        // dont 2 « Engorgé » et 1 flèche, 4 liaisons dont 1 contournée — donné au contrôleur dans le DÉSORDRE (le back ne sert aucun ordre).

        private const string GabaritNom = "{enseigne} — {district}, îlot {block}";

        private static MafiaCleanCity.Shell.BatimentPossedeDto Batiment(string id, string enseigne, string block) =>
            new MafiaCleanCity.Shell.BatimentPossedeDto
            {
                building = id,
                name_i18n = new MafiaCleanCity.Shell.NomDeBatimentI18nDto
                {
                    key = "game.fiction.building.name",
                    @params = new MafiaCleanCity.Shell.NomDeBatimentParamsDto { enseigne = enseigne, district = "La Lisière", block = block },
                },
            };

        private static MafiaCleanCity.Shell.BatimentPossedeDto Site(string id, string type) =>
            new MafiaCleanCity.Shell.BatimentPossedeDto { building = id, operational_type = type, lieutenant_ids = new[] { "lt-" + id } };

        /// <summary>CRICK-APPRO — sur quel bâtiment ㉚ s'ouvre : une raffinerie ou une presse suffit, un labo passe devant. Hors réseau.</summary>
        [Test]
        public void EcranApproB1_UneRaffinerieOuUnePresseSuffit_LeLaboDAbord()
        {
            Assert.AreEqual("r", ChaineDApproScreenController.BatimentQuiCuisine(new[] { Site("r", "refinery") })?.building, "raffinerie seule");
            Assert.AreEqual("p", ChaineDApproScreenController.BatimentQuiCuisine(new[] { Site("p", "press_house") })?.building, "presse seule");
            foreach (string labo in new[] { "lab", "specialized_lab" })
            {
                var choisi = ChaineDApproScreenController.BatimentQuiCuisine(new[] { Site("r", "refinery"), Site("l", labo) });
                Assert.AreEqual("l", choisi?.building, "raffinerie listée AVANT : " + labo + " l'emporte");
                CollectionAssert.AreEqual(new[] { "lt-l" }, choisi.lieutenant_ids, "les lieutenants sont ceux du bâtiment choisi");
            }
            Assert.AreEqual("l", ChaineDApproScreenController.BatimentQuiCuisine(new[] { Site("p", "press_house"), Site("l", "lab") })?.building,
                "presse listée AVANT : le labo l'emporte");
            Assert.IsNull(ChaineDApproScreenController.BatimentQuiCuisine(new[] { Site("g", "grow_house") }), "grow_house seul : rien ne cuisine");
        }

        private static MafiaCleanCity.Shell.BatimentPossedeDto[] BatimentsDuCadre() => new[]
        {
            Batiment("b1501", "Soudure Varne", "1501"), Batiment("b1502", "Réserve Nock", "1502"), Batiment("b1503", "Clés-Minute Rook", "1503"),
            Batiment("b1504", "Consigne de la Threnny", "1504"), Batiment("b1505", "Billard Marr", "1505"),
        };

        private static SupplyChainNodeDto Noeud(string id, string bucket, string vers = null, bool cause = false) =>
            new SupplyChainNodeDto { building_id = id, bucket = bucket, has_arrow = vers != null, arrow_to_building_id = vers, is_blocked_output = cause };

        private static SupplyChainLegDto Lien(string id, string de, string vers, string dette, bool contournee = false) =>
            new SupplyChainLegDto { leg_id = id, origin_building_id = de, destination_building_id = vers, debt_bucket = dette, bypassed = contournee };

        /// <summary>Le graphe du cadre 154, dans un ordre BROUILLÉ.</summary>
        private static GetSupplyChainGraphResponseDto GrapheDuCadre() => new GetSupplyChainGraphResponseDto
        {
            nodes = new[]
            {
                Noeud("b1502", "silent"), Noeud("b1503", "warm", vers: "b1501"), Noeud("b1504", "mild"), Noeud("b1501", "critical"), Noeud("b1505", "warm"),
            },
            legs = new[]
            {
                Lien("l4", "b1502", "b1505", "fresh"), Lien("l2", "b1505", "b1503", "stressed", contournee: true),
                Lien("l1", "b1503", "b1501", "fractured"), Lien("l3", "b1504", "b1502", "accruing"),
            },
            routes = new SupplyChainRouteDto[0],
        };

        private static string Nom(string enseigne, string block) =>
            ValeurAttendue.Cle("game.fiction.building.name", GabaritNom,
                new Dictionary<string, string> { { "enseigne", enseigne }, { "district", "La Lisière" }, { "block", block } });

        private static void ServirLeNomDesBatiments() =>
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string> { { "game.fiction.building.name", GabaritNom } });

        private Transform ContenuDeLaChaine()
        {
            Transform c = Trouver(hostGo.transform, "ContenuChaine");
            if (c == null) c = Trouver(RacineEcran().transform, "ContenuChaine");
            return c;
        }

        private static List<Transform> Enfants(Transform parent, string nom)
        {
            var l = new List<Transform>();
            if (parent == null) return l;
            foreach (Transform t in parent) if (t.name == nom) l.Add(t);
            return l;
        }

        private static string TexteDe(Transform racine, string nom)
        {
            Transform t = Trouver(racine, nom);
            return t != null ? t.GetComponent<TMPro.TextMeshProUGUI>().text : null;
        }

        /// <summary>G1 — l'ORDRE et l'EFFET : les noms SERVIS, dans l'ordre du cadre (bande de la pire à la meilleure, puis nom affiché), chaque
        /// maillon dit sa bande (`silent` : par la ligne de résumé) ; les liaisons idem (Rompu → Entretenu). CONTRÔLE : le corps est donné brouillé — un rendu dans l'ordre servi
        /// rougirait. Et la phrase provisoire de TD-985 n'apparaît plus.</summary>
        [UnityTest]
        public IEnumerator EcranApproG1_Cadre154_LesMaillonsEtLesLiaisonsDansLOrdreDuCadre_AvecLeursBandes()
        {
            ServirLeNomDesBatiments();
            var ecran = MonterEcran();
            ecran.RendrePourTestChaine(GrapheDuCadre(), BatimentsDuCadre());
            yield return null;
            Transform contenu = ContenuDeLaChaine();
            Assert.IsNotNull(contenu, "anti-vacuité : la fenêtre de la chaîne est construite");

            List<Transform> maillons = Enfants(contenu, "Maillon");
            CollectionAssert.AreEqual(
                new[] { Nom("Soudure Varne", "1501"), Nom("Billard Marr", "1505"), Nom("Clés-Minute Rook", "1503"),
                        Nom("Consigne de la Threnny", "1504"), Nom("Réserve Nock", "1502") },
                maillons.ConvertAll(m => TexteDe(m, "Nom")), "l'ordre du cadre 154 : bande (pire → meilleure), puis nom affiché");
            CollectionAssert.AreEqual(
                new[] { ValeurAttendue.Cle("appro.pression.critical", "Ne livre plus"), ValeurAttendue.Cle("appro.pression.warm", "Engorgé"),
                        ValeurAttendue.Cle("appro.pression.warm", "Engorgé"), ValeurAttendue.Cle("appro.pression.mild", "Ça commence à s’accumuler"),
                        null },
                maillons.ConvertAll(m => TexteDe(m, "Mot")), "chaque maillon dit sa bande, par la clé de sa VALEUR servie ; `silent` n'a pas de pilule");
            Assert.AreEqual(ValeurAttendue.Cle("appro.pression.silent", "Rien ne bloque"), contenu.Find("ResumeMaillons").GetComponent<TMPro.TextMeshProUGUI>().text);

            var liaisons = new List<Transform>();
            foreach (Transform t in contenu) if (t.name == "Liaison" || t.name == "LiaisonContournee") liaisons.Add(t);
            CollectionAssert.AreEqual(
                new[] { Nom("Clés-Minute Rook", "1503"), Nom("Billard Marr", "1505"), Nom("Consigne de la Threnny", "1504"), Nom("Réserve Nock", "1502") },
                liaisons.ConvertAll(l => TexteDe(l, "Origine")), "les liaisons : dette (Rompu → Entretenu)");
            CollectionAssert.AreEqual(
                new[] { ValeurAttendue.Cle("appro.dette.fractured", "Rompu"), ValeurAttendue.Cle("appro.dette.stressed", "Tient à peine"),
                        ValeurAttendue.Cle("appro.dette.accruing", "L’entretien prend du retard"), null },
                liaisons.ConvertAll(l => TexteDe(l, "Mot")));
            Assert.AreEqual(ValeurAttendue.Cle("appro.dette.fresh", "Entretenu"), contenu.Find("ResumeLiaisons").GetComponent<TMPro.TextMeshProUGUI>().text);

            CollectionAssert.Contains(ecran.RenderedTexts, ValeurAttendue.Cle("appro.titre.la_chaine", "La chaîne"), "l'en-tête du cadre remplace « LA CHAÎNE, EN REMONTANT »");
            CollectionAssert.DoesNotContain(ecran.RenderedTexts, ValeurAttendue.De("appro", "bloc", "LA CHAÎNE, EN REMONTANT"));
            CollectionAssert.DoesNotContain(ecran.RenderedTexts,
                ValeurAttendue.Cle("appro.bloc.des_maillons_existent_mais_cet_ecran_ne_sait_pas_encore_les_afficher",
                    "Des maillons existent, mais cet écran ne sait pas encore les afficher."), "TD-985 fermée : la phrase provisoire est retirée");
        }

        /// <summary>G2 — la flèche suit `has_arrow`, POINT (P1 du juge du cadre) : deux maillons `warm`, un seul la porte ⇒ UN « refoule vers »,
        /// sur Clés-Minute Rook, vers Soudure Varne. CONTRÔLE : `has_arrow=false` partout, MÊME avec `arrow_to_building_id` renseigné ⇒ 0.</summary>
        [UnityTest]
        public IEnumerator EcranApproG2_LaFlecheSuitHasArrow_EtRienDAutre()
        {
            ServirLeNomDesBatiments();
            var ecran = MonterEcran();
            ecran.RendrePourTestChaine(GrapheDuCadre(), BatimentsDuCadre());
            yield return null;
            var avecFleche = new List<string>();
            foreach (Transform m in Enfants(ContenuDeLaChaine(), "Maillon")) if (Trouver(m, "Refoule") != null) avecFleche.Add(TexteDe(m, "Nom"));
            CollectionAssert.AreEqual(new[] { Nom("Clés-Minute Rook", "1503") }, avecFleche, "une seule flèche, sur le seul maillon qui la porte");
            CollectionAssert.Contains(ecran.RenderedTexts, "↳ " + ValeurAttendue.Cle("appro.etiquette.refoule_vers", "refoule vers") + " " + Nom("Soudure Varne", "1501"),
                "la flèche nomme le bâtiment vers lequel il refoule");

            // CONTRÔLE : la clé seule décide — un `arrow_to_building_id` sans `has_arrow` ne dessine rien
            GetSupplyChainGraphResponseDto sansFleche = GrapheDuCadre();
            foreach (SupplyChainNodeDto n in sansFleche.nodes) { n.has_arrow = false; n.arrow_to_building_id = "b1501"; }
            ecran.RendrePourTestChaine(sansFleche, BatimentsDuCadre());
            yield return null;
            int n0 = 0;
            foreach (Transform m in Enfants(ContenuDeLaChaine(), "Maillon")) if (Trouver(m, "Refoule") != null) n0++;
            Assert.AreEqual(0, n0, "has_arrow=false partout ⇒ aucune flèche");
            Assert.AreEqual(5, Enfants(ContenuDeLaChaine(), "Maillon").Count, "anti-vacuité : les 5 maillons sont rendus");
        }

        /// <summary>G3 — un bâtiment absent de `me/buildings` est un bâtiment DÉMOLI (la route exclut `demolished`) : repli RATIFIÉ « un bâtiment
        /// détruit », jamais l'identifiant. CONTRÔLE : présent ⇒ son nom servi.</summary>
        [UnityTest]
        public IEnumerator EcranApproG3_UnBatimentAbsentDeLaListe_EstUnBatimentDetruit()
        {
            ServirLeNomDesBatiments();
            var ecran = MonterEcran();
            ecran.RendrePourTestChaine(new GetSupplyChainGraphResponseDto
            {
                nodes = new[] { Noeud("b-rase", "warm"), Noeud("b1501", "warm") },
                legs = new SupplyChainLegDto[0], routes = new SupplyChainRouteDto[0],
            }, BatimentsDuCadre());
            yield return null;
            var noms = Enfants(ContenuDeLaChaine(), "Maillon").ConvertAll(m => TexteDe(m, "Nom"));
            CollectionAssert.AreEquivalent(new[] { ValeurAttendue.Cle("appro.etiquette.un_batiment_detruit", "un bâtiment détruit"), Nom("Soudure Varne", "1501") }, noms);
            CollectionAssert.DoesNotContain(noms, "b-rase", "jamais l'identifiant à la place d'un nom");
            Assert.IsNull(Trouver(ContenuDeLaChaine(), "TitronLiaisons"), "aucune liaison ⇒ pas de titre « Les liaisons »");
        }

        /// <summary>G4 — STRUCTURE (avant toute valeur) : la fenêtre est un `ScrollRect` sous `ListeDefilante` avec son `RectMask2D` ; tout
        /// `Graphic` de la chaîne porte son `CanvasRenderer` et est masquable ; le filet TIRETÉ n'est QUE sur la liaison contournée, et il est
        /// DESSINÉ (des images sous son conteneur `Filets`, avec un sprite) — une garde sur la recette seule ne dirait rien de l'effet.</summary>
        [UnityTest]
        public IEnumerator EcranApproG4_Structure_FenetreDefilante_CanvasRenderer_TireteSurLaSeuleContournee()
        {
            ServirLeNomDesBatiments();
            var ecran = MonterEcran();
            ecran.RendrePourTestChaine(GrapheDuCadre(), BatimentsDuCadre());
            yield return null;
            yield return null;
            Transform fenetre = Trouver(RacineEcran().transform, "FenetreChaine");
            Assert.IsNotNull(fenetre, "la fenêtre de la chaîne existe");
            Assert.IsNotNull(fenetre.GetComponent<ScrollRect>(), "la fenêtre défile");
            Assert.IsNotNull(fenetre.GetComponent<RectMask2D>(), "la fenêtre coupe ce qui dépasse");
            Assert.IsNotNull(fenetre.GetComponent<MafiaCleanCity.Shell.ListeDefilante>(), "et elle le dit (fondu + ascenseur)");

            Transform chaine = Trouver(RacineEcran().transform, "Chaine");
            int graphiques = 0;
            foreach (Graphic g in chaine.GetComponentsInChildren<Graphic>(true))
            {
                graphiques++;
                Assert.IsNotNull(g.GetComponent<CanvasRenderer>(), $"{g.name} : un Graphic sans CanvasRenderer ne dessine rien");
                Assert.IsTrue(g is MaskableGraphic, $"{g.name} : sous un RectMask2D, tout Graphic doit être masquable");
            }
            Assert.Greater(graphiques, 20, "anti-vacuité : la chaîne a construit ses graphiques");

            Transform contenu = ContenuDeLaChaine();
            List<Transform> contournees = Enfants(contenu, "LiaisonContournee");
            // ⚠️ CONTRAT IMPLICITE : `ConstruireLiaison` NOMME l'objet « Liaison », puis « LiaisonContournee » si `bypassed` — ces deux comptes en dépendent.
            Assert.AreEqual(1, contournees.Count, "une seule liaison bypassed dans le cadre");
            Assert.AreEqual(3, Enfants(contenu, "Liaison").Count);
            var poses = contournees[0].Find(MafiaCleanCity.Shell.Filets.NomConteneur).GetComponent<MafiaCleanCity.Shell.FiletsPoses>();
            Assert.AreEqual(MafiaCleanCity.Shell.StyleFilet.Tirete, poses.Recette[0].Style, "la contournée : trait tireté");
            int dessines = 0;
            foreach (Image im in poses.GetComponentsInChildren<Image>(true)) if (im.sprite != null && im.enabled) dessines++;
            Assert.Greater(dessines, 0, "EFFET : le tireté est dessiné (au moins une image avec son sprite)");
            CollectionAssert.Contains(ecran.RenderedTexts, ValeurAttendue.Cle("appro.etiquette.contournee", "contournée"));
            foreach (Transform l in Enfants(contenu, "Liaison"))
                Assert.AreEqual(MafiaCleanCity.Shell.StyleFilet.Plein,
                    l.Find(MafiaCleanCity.Shell.Filets.NomConteneur).GetComponent<MafiaCleanCity.Shell.FiletsPoses>().Recette[0].Style,
                    "CONTRÔLE : une liaison non contournée garde son trait plein");
        }

        /// <summary>G5 — la liste DÉFILE (E2 du juge : N maillons, sans pagination) : 30 maillons ⇒ le contenu dépasse la fenêtre.
        /// CONTRÔLE : 1 maillon ⇒ un contenu au moins cinq fois plus court (la liste suit son contenu, elle n'a pas une hauteur fixe).</summary>
        [UnityTest]
        public IEnumerator EcranApproG5_TrenteMaillons_DepassentLaFenetre_UnMaillonEstBienPlusCourt()
        {
            ServirLeNomDesBatiments();
            var ecran = MonterEcran();
            var trente = new SupplyChainNodeDto[30];
            for (int i = 0; i < trente.Length; i++) trente[i] = Noeud("b-" + i.ToString("00"), "mild");
            ecran.RendrePourTestChaine(new GetSupplyChainGraphResponseDto { nodes = trente, legs = new SupplyChainLegDto[0], routes = new SupplyChainRouteDto[0] });
            for (int f = 0; f < 3; f++) yield return null;
            // juge ㉚ r2 F1 : quand la page défile, c'est ELLE qui porte la liste — un seul défilement, la fenêtre intérieure éteinte et au gabarit de son contenu
            var liste = Trouver(RacineEcran().transform, "Corps").GetComponent<MafiaCleanCity.Shell.ListeDefilante>();
            liste.Rafraichir();
            Assert.IsTrue(liste.ContenuDepasse, "30 maillons : la page dépasse sa fenêtre (elle défile)");
            Transform fenetre = Trouver(RacineEcran().transform, "FenetreChaine");
            Assert.IsTrue(fenetre.GetComponent<DefilementEffacable>().Eteint, "pas de défilement imbriqué");
            float contenu30 = ((RectTransform)ContenuDeLaChaine()).rect.height;
            Assert.GreaterOrEqual(((RectTransform)fenetre).rect.height, contenu30 - 1f, "EFFET : la fenêtre ne coupe aucun des 30 maillons");

            ecran.RendrePourTestChaine(new GetSupplyChainGraphResponseDto { nodes = new[] { Noeud("b1501", "mild") }, legs = new SupplyChainLegDto[0], routes = new SupplyChainRouteDto[0] },
                BatimentsDuCadre());
            for (int f = 0; f < 3; f++) yield return null;
            // MESURÉ au créneau du 12/11 : en batch l'écran fait 640 × 480 et la fenêtre 75 px de haut — UN maillon (titron 46,8 + maillon 136,2) la dépasse déjà.
            // « Un maillon tient » dépendait donc de la résolution du banc, pas de l'écran : ce test ne l'affirme plus. La branche « ne dépasse pas » d'une
            // `ListeDefilante` réelle est gardée ailleurs (`ListeDefilantePlayModeTests`, liste courte). Revue ⊥ du 12/11 (MAJOR) : comparer `ContenuDepasse` à
            // `Depasse(contenu, vue)` sur les mêmes rects était une tautologie — retirée. Reste le contrôle qui peut rougir : un maillon est bien plus court que trente.
            float contenu1 = ((RectTransform)ContenuDeLaChaine()).rect.height;
            Assert.Less(contenu1, contenu30 / 5f, "CONTRÔLE : un maillon (" + contenu1 + ") est bien plus court que trente (" + contenu30 + ")");
        }

        /// <summary>A1 (juge ㉚ r-22/12) — garde d'EFFET à la taille d'un 1080×1920 (la zone sous la barre d'onglets, pénurie comprise : le bon le plus
        /// haut) : la première carte de la chaîne est ATTEIGNABLE en entier, par le défilement du corps. CONTRÔLE : à 1080×2400 le corps ne défile pas.</summary>
        [UnityTest]
        public IEnumerator EcranApproG8_A1920_LaPremiereCarteDeLaChaine_EstAtteignable()
        {
            ServirLeNomDesBatiments();
            hostGo = new GameObject("ToileA1", typeof(Canvas));
            hostGo.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
            var toile = (RectTransform)hostGo.transform;
            toile.sizeDelta = new Vector2(1080f, 1580f);
            var hote = new GameObject("ChaineDApproScreen", typeof(RectTransform));
            var rt = (RectTransform)hote.transform;
            rt.SetParent(toile, false);
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var ecran = hote.AddComponent<ChaineDApproScreenController>();
            ecran.SetMountParent(toile);
            ecran.RendrePourTestChaine(GrapheDuCadre(), BatimentsDuCadre());   // même frame que le montage : `Start` ne lance aucun chargement
            ecran.RendrePourTest(CorpsFabrique());
            for (int f = 0; f < 4; f++) yield return null;
            Canvas.ForceUpdateCanvases();

            Transform racine = Trouver(toile, "ChaineDApproRoot");
            var corps = Trouver(racine, "Corps").GetComponent<MafiaCleanCity.Shell.ListeDefilante>();
            // « atteignable » : on tire la page juste assez pour amener la carte (depuis le juge ㉚ r2 F1 la page est le seul défilement : en bas de course la 1ʳᵉ carte est passée au-dessus)
            var premiere = (RectTransform)Enfants(Trouver(racine, "ContenuChaine"), "Maillon")[0];
            float aTirer = Mathf.Max(0f, Monde((RectTransform)corps.transform).yMin - Monde(premiere).yMin);
            Assert.LessOrEqual(aTirer, Mathf.Max(0f, corps.Defilement.content.rect.height - ((RectTransform)corps.transform).rect.height) + 1f, "A1 : la course de la page suffit");
            corps.Defilement.content.anchoredPosition = new Vector2(0f, aTirer);
            Canvas.ForceUpdateCanvases();
            Rect vueDuCorps = Monde((RectTransform)corps.transform);
            Rect fenetre = Monde((RectTransform)Trouver(racine, "FenetreChaine"));
            Rect carte = Monde((RectTransform)Enfants(Trouver(racine, "ContenuChaine"), "Maillon")[0]);
            Assert.Greater(carte.height, 50f, "anti-vacuité : la carte a une hauteur rendue");
            foreach (Rect vue in new[] { vueDuCorps, fenetre })
            {
                Assert.GreaterOrEqual(carte.yMin, vue.yMin - 1f, "A1 : la première carte tient dans sa fenêtre (bas)");
                Assert.LessOrEqual(carte.yMax, vue.yMax + 1f, "A1 : la première carte tient dans sa fenêtre (haut)");
            }

            toile.sizeDelta = new Vector2(1080f, 2150f);
            for (int f = 0; f < 4; f++) yield return null;
            Canvas.ForceUpdateCanvases();
            corps.Rafraichir();
            Assert.IsFalse(corps.ContenuDepasse, "CONTRÔLE : à 1080×2400 tout tient, le corps ne défile pas");
        }

        /// <summary>G9 (juge ㉚ r2 F1) — EFFET à l'OUVERTURE (sans avoir rien tiré) sur une toile où la première carte passerait de 30 unités sous le bas du corps : elle
        /// s'ouvre ENTIÈRE, et un seul défilement est actif. La hauteur se CALIBRE sur la toile haute (aucune constante de résolution).</summary>
        [UnityTest]
        public IEnumerator EcranApproG9_SurUnEcranCourt_LaPremiereCarteSOuvreEntiere_UnSeulDefilement()
        {
            ServirLeNomDesBatiments();
            yield return SurUnEcranCourt(GrapheDuCadre());
        }

        /// <summary>G9 bis — toute la chaîne `silent` : la ligne de résumé précède la première carte, et compte dans ce qui doit tenir.</summary>
        [UnityTest]
        public IEnumerator EcranApproG9b_SurUnEcranCourt_AvecLeResumeDeTete_LaPremiereCarteSOuvreEntiere()
        {
            ServirLeNomDesBatiments();
            yield return SurUnEcranCourt(Graphe(new[] { Noeud("b1501", "silent"), Noeud("b1502", "silent") }, new SupplyChainLegDto[0]));
        }

        private IEnumerator SurUnEcranCourt(GetSupplyChainGraphResponseDto graphe)
        {
            hostGo = new GameObject("ToileG9", typeof(Canvas));
            hostGo.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
            var toile = (RectTransform)hostGo.transform;
            toile.sizeDelta = new Vector2(1080f, 2600f);
            var hote = new GameObject("ChaineDApproScreen", typeof(RectTransform));
            var rt = (RectTransform)hote.transform;
            rt.SetParent(toile, false);
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var ecran = hote.AddComponent<ChaineDApproScreenController>();
            ecran.SetMountParent(toile);
            ecran.RendrePourTestChaine(graphe, BatimentsDuCadre());
            ecran.RendrePourTest(CorpsFabrique());
            for (int f = 0; f < 4; f++) yield return null;
            Canvas.ForceUpdateCanvases();

            Transform racine = Trouver(toile, "ChaineDApproRoot");
            var corpsRt = (RectTransform)Trouver(racine, "Corps");
            var carte = (RectTransform)Enfants(Trouver(racine, "ContenuChaine"), "Maillon")[0];
            float basDeLaCarte = Monde(corpsRt).yMax - Monde(carte).yMin;   // toile 1:1 : unités = pixels
            // la bande de scène réservée au-dessus de l'en-tête suit la hauteur : le corps ne suit pas la toile 1 pour 1, on converge
            float cible = basDeLaCarte - 30f, hauteur = 2600f;
            for (int k = 0; k < 5; k++)
            {
                hauteur += cible - corpsRt.rect.height;
                toile.sizeDelta = new Vector2(1080f, hauteur);
                for (int f = 0; f < 4; f++) yield return null;
                Canvas.ForceUpdateCanvases();
            }
            Assert.AreEqual(cible, corpsRt.rect.height, 2f, "anti-vacuité : le corps est bien 30 unités trop court pour les blancs nominaux");

            carte = (RectTransform)Enfants(Trouver(racine, "ContenuChaine"), "Maillon")[0];
            Assert.Greater(carte.rect.height, 50f, "anti-vacuité : la carte a une hauteur rendue");
            Assert.GreaterOrEqual(Monde(carte).yMin, Monde(corpsRt).yMin - 1f, "F1 : la première carte s'ouvre entière (hauteur de toile " + hauteur + ")");
            Assert.IsTrue(Trouver(racine, "FenetreChaine").GetComponent<DefilementEffacable>().Eteint, "F1 : le seul défilement est celui de la page");
        }

        // ═══ COUPE-APPRO (design `2026-12-24-coupe-ouverture.md` §6) ══════════════════════════════════

        /// <summary>De haut à haut, dans les unités de `Corps`, liste au repos : premier maillon − `Corps`. Attend la passe de mise en page (les rendus précédents sont détruits en différé).</summary>
        private IEnumerator MesurerLePremierMaillon(Transform racine, List<float> distances)
        {
            for (int f = 0; f < 6; f++) yield return null;
            Canvas.ForceUpdateCanvases();
            var corps = (RectTransform)Trouver(racine, "Corps");
            var coins = new Vector3[4];
            ((RectTransform)Enfants(Trouver(racine, "ContenuChaine"), "Maillon")[0]).GetWorldCorners(coins);
            distances.Add(corps.rect.yMax - corps.InverseTransformPoint(coins[1]).y);
        }

        private static void RendreLeMondeDeLaCoupe(ChaineDApproScreenController ecran)
        {
            ecran.RendrePourTestChaine(GrapheDuCadre(), BatimentsDuCadre());
            ecran.RendrePourTest(CorpsFabrique());   // pénurie comprise : les blancs d'aujourd'hui sont alors nominaux à toutes les hauteurs
        }

        /// <summary>G10 — à 1920 sous le chrome, le premier maillon remonte de 286 u (en-tête « La chaîne » masqué, trois blancs au plancher) ; à 1921 et 2400, rien ne bouge.
        /// LA RÉFÉRENCE est le même écran à 1920 SANS chrome (`inset` = 0 : rien ne cède, et la bande de scène de 21 % y dépasse de toute façon l'inset) ; la distance ne dépend pas de la hauteur.
        /// CONTRÔLE : l'en-tête rallumé à 1920, la distance attendue est manquée.</summary>
        [UnityTest]
        public IEnumerator EcranApproG10_A1920_LePremierMaillonRemonteDe286_EtRienAuDessus()
        {
            const float Retrait = 286f;
            ServirLeNomDesBatiments();
            var d = new List<float>();
            using (var tel = new TelephoneDebout(1920))
            {
                MafiaCleanCity.Shell.ShellChrome.PublierInsets(0f, TelephoneDebout.BasDuChrome);
                var ecran = tel.Monter<ChaineDApproScreenController>();
                RendreLeMondeDeLaCoupe(ecran);
                yield return MesurerLePremierMaillon(Trouver(tel.Cadre, "ChaineDApproRoot"), d);
            }
            float aujourdHui = d[0];
            Assert.Greater(aujourdHui, Retrait, "anti-vacuité : le premier maillon est bien sous le bon");

            foreach (int hauteur in new[] { 1920, 1921, 2400 })
                using (var tel = new TelephoneDebout(hauteur))
                {
                    var ecran = tel.Monter<ChaineDApproScreenController>();
                    RendreLeMondeDeLaCoupe(ecran);
                    Transform racine = Trouver(tel.Cadre, "ChaineDApproRoot");
                    float attendu = hauteur == 1920 ? aujourdHui - Retrait : aujourdHui;
                    d.Clear();
                    yield return MesurerLePremierMaillon(racine, d);
                    Assert.AreEqual(attendu, d[0], 1f, "à " + hauteur);
                    RendreLeMondeDeLaCoupe(ecran);
                    yield return MesurerLePremierMaillon(racine, d);
                    Assert.AreEqual(attendu, d[1], 1f, "à " + hauteur + ", second rendu : le masquage se repose");
                    if (hauteur != 1920) continue;

                    // le seuil se relit quand le rect change, sans nouveau rendu
                    Vector2 debout = tel.Cadre.sizeDelta;
                    tel.Cadre.sizeDelta = new Vector2(TelephoneDebout.Largeur, TelephoneDebout.Largeur * 2400f / 1080f);
                    yield return MesurerLePremierMaillon(racine, d);
                    Assert.AreEqual(aujourdHui, d[2], 1f, "1920 → 2400 : rien ne cède");
                    tel.Cadre.sizeDelta = debout;
                    yield return MesurerLePremierMaillon(racine, d);
                    Assert.AreEqual(attendu, d[3], 1f, "2400 → 1920 : la cession revient");

                    Trouver(racine, "EnteteChaine").gameObject.SetActive(true);
                    yield return MesurerLePremierMaillon(racine, d);
                    Assert.Greater(Mathf.Abs(d[4] - attendu), 1f, "CONTRÔLE : complément coupé (en-tête rallumé), la mesure le voit");
                }
        }

        /// <summary>G7 — une bande HORS DOMAINE (5ᵉ valeur inventée) : le mot GÉNÉRIQUE « état inconnu » (`Repli.Etat`, jamais la valeur brute) et le
        /// rang de teinte à part ; dans la LISTE elle passe AVANT la ligne de résumé et les `silent` / `fresh` (RÉP-R3, R3-4). CONTRÔLE : les valeurs connues gardent leur mot et leur rang.</summary>
        [UnityTest]
        public IEnumerator EcranApproG7_UneBandeHorsDomaine_DitEtatInconnu_EtPasseAvantLeResume()
        {
            ServirLeNomDesBatiments();
            string inconnu = ValeurAttendue.De("commun", "repli", "état inconnu");
            Assert.AreEqual(inconnu, ChaineDApproGraphe.MotPression("boiling"));
            Assert.AreEqual(inconnu, ChaineDApproGraphe.MotDette("rusted"));
            Assert.AreEqual(ChaineDApproGraphe.RangHorsDomaine, ChaineDApproGraphe.RangPression("boiling"));
            Assert.Greater(ChaineDApproGraphe.RangPression("boiling"), ChaineDApproGraphe.RangPression("silent"), "hors domaine : un rang à part (teinte), au-delà des connus");
            Assert.Greater(ChaineDApproGraphe.RangDette("rusted"), ChaineDApproGraphe.RangDette("fresh"));
            Assert.AreEqual(ValeurAttendue.Cle("appro.pression.silent", "Rien ne bloque"), ChaineDApproGraphe.MotPression("silent"), "CONTRÔLE : une valeur connue garde son mot");

            var ecran = MonterEcran();
            ecran.RendrePourTestChaine(new GetSupplyChainGraphResponseDto
            {
                nodes = new[] { Noeud("b1501", "silent"), Noeud("b1502", "boiling") },
                legs = new[] { Lien("l1", "b1501", "b1502", "fresh"), Lien("l2", "b1503", "b1504", "rusted") },
                routes = new SupplyChainRouteDto[0],
            }, BatimentsDuCadre());
            yield return null;
            CollectionAssert.AreEqual(
                new[] { "TitronMaillons", "Maillon|" + inconnu, "ResumeMaillons|" + Silencieux, "Maillon|",
                        "TitronLiaisons", "Liaison|" + inconnu, "ResumeLiaisons|" + Entretenu, "Liaison|" },
                SuiteDeLaChaine(), "R3-4 : l'inconnue avec sa pilule, puis la ligne, puis le `silent` / `fresh`");
            CollectionAssert.DoesNotContain(ecran.RenderedTexts, "boiling", "jamais la valeur brute");
            CollectionAssert.DoesNotContain(ecran.RenderedTexts, "rusted", "jamais la valeur brute");
        }

        // ═══ RÉP-R3 — « Rien ne bloque » / « Entretenu » dit UNE fois ═══════════════════════════════

        private static string Silencieux => ValeurAttendue.Cle("appro.pression.silent", "Rien ne bloque");
        private static string Entretenu => ValeurAttendue.Cle("appro.dette.fresh", "Entretenu");

        /// <summary>Les enfants DIRECTS de la chaîne, dans l'ordre : un titron par son nom, un résumé « nom|texte », une carte « nom|mot de sa pilule » (vide : pas de pilule).</summary>
        private List<string> SuiteDeLaChaine()
        {
            var l = new List<string>();
            foreach (Transform t in ContenuDeLaChaine())
                if (t.name.StartsWith("Titron")) l.Add(t.name);
                else if (t.name.StartsWith("Resume")) l.Add(t.name + "|" + t.GetComponent<TMPro.TextMeshProUGUI>().text);
                else l.Add(t.name + "|" + (Trouver(t, "Etat") != null ? TexteDe(Trouver(t, "Etat"), "Mot") : ""));
            return l;
        }

        /// <summary>Combien de textes RENDUS de la chaîne disent exactement ce mot (`RenderedTexts` cumule les rendus, pas l'arbre).</summary>
        private int FoisALEcran(string mot)
        {
            int n = 0;
            foreach (TMPro.TextMeshProUGUI t in ContenuDeLaChaine().GetComponentsInChildren<TMPro.TextMeshProUGUI>()) if (t.text == mot) n++;
            return n;
        }

        private static GetSupplyChainGraphResponseDto Graphe(SupplyChainNodeDto[] nodes, SupplyChainLegDto[] legs) =>
            new GetSupplyChainGraphResponseDto { nodes = nodes, legs = legs, routes = new SupplyChainRouteDto[0] };

        /// <summary>R3-1 — cinq maillons `silent` et cinq liaisons `fresh` : le mot UNE fois par section, zéro pilule ; la ligne est un texte nu à la teinte du rang.</summary>
        [UnityTest]
        public IEnumerator EcranApproR3_1_ToutSansBlocage_LeMotUneFoisParSection_ZeroPilule()
        {
            ServirLeNomDesBatiments();
            var ecran = MonterEcran();
            var nodes = new SupplyChainNodeDto[5];
            var legs = new SupplyChainLegDto[5];
            for (int i = 0; i < 5; i++)
            {
                nodes[i] = Noeud("b150" + (i + 1), "silent");
                legs[i] = Lien("l" + i, "b150" + (i + 1), "b1501", "fresh");
            }
            ecran.RendrePourTestChaine(Graphe(nodes, legs), BatimentsDuCadre());
            yield return null;
            CollectionAssert.AreEqual(
                new[] { "TitronMaillons", "ResumeMaillons|" + Silencieux, "Maillon|", "Maillon|", "Maillon|", "Maillon|", "Maillon|",
                        "TitronLiaisons", "ResumeLiaisons|" + Entretenu, "Liaison|", "Liaison|", "Liaison|", "Liaison|", "Liaison|" },
                SuiteDeLaChaine());
            Assert.AreEqual(1, FoisALEcran(Silencieux), "« Rien ne bloque » une fois");
            Assert.AreEqual(1, FoisALEcran(Entretenu), "« Entretenu » une fois");
            foreach (string nom in new[] { "ResumeMaillons", "ResumeLiaisons" })
            {
                Transform r = ContenuDeLaChaine().Find(nom);
                // jamais `childCount` : en gras, TMP se crée un enfant `TMP SubMeshUI` au premier rendu (TD-1455)
                Assert.IsEmpty(r.GetComponentsInChildren<Image>(true), nom + " : un texte simple, aucune Image");
                Assert.IsNull(Trouver(r, MafiaCleanCity.Shell.Filets.NomConteneur), nom + " : sans cadre");
                Assert.AreEqual(ChaineDApproGraphe.TeinteDeRang(ChaineDApproGraphe.RangSansBlocage).Resoudre(),
                    r.GetComponent<TMPro.TextMeshProUGUI>().color, nom + " : la teinte du rang");
            }
        }

        /// <summary>R3-2 — `critical`, `mild`, `silent`, `silent` : deux pilules, la ligne, deux maillons nus, dans cet ordre de fratrie. Idem liaisons.</summary>
        [UnityTest]
        public IEnumerator EcranApproR3_2_DeuxPilules_PuisLaLigne_PuisDeuxCartesNues()
        {
            ServirLeNomDesBatiments();
            var ecran = MonterEcran();
            ecran.RendrePourTestChaine(Graphe(
                new[] { Noeud("b1501", "silent"), Noeud("b1502", "critical"), Noeud("b1503", "silent"), Noeud("b1504", "mild") },
                new[] { Lien("l1", "b1501", "b1502", "fresh"), Lien("l2", "b1502", "b1503", "fractured"),
                        Lien("l3", "b1503", "b1504", "fresh", contournee: true), Lien("l4", "b1504", "b1505", "accruing") }), BatimentsDuCadre());
            yield return null;
            CollectionAssert.AreEqual(
                new[] { "TitronMaillons", "Maillon|" + ValeurAttendue.Cle("appro.pression.critical", "Ne livre plus"),
                        "Maillon|" + ValeurAttendue.Cle("appro.pression.mild", "Ça commence à s’accumuler"), "ResumeMaillons|" + Silencieux, "Maillon|", "Maillon|",
                        "TitronLiaisons", "Liaison|" + ValeurAttendue.Cle("appro.dette.fractured", "Rompu"),
                        "Liaison|" + ValeurAttendue.Cle("appro.dette.accruing", "L’entretien prend du retard"), "ResumeLiaisons|" + Entretenu },
                SuiteDeLaChaine().GetRange(0, 10));
            Assert.AreEqual(12, SuiteDeLaChaine().Count, "puis les deux liaisons `fresh`");
            CollectionAssert.AreEquivalent(new[] { "Liaison|", "LiaisonContournee|" }, SuiteDeLaChaine().GetRange(10, 2), "nues, la contournée comprise");
        }

        /// <summary>R3-3 — aucune carte sans blocage : la ligne est absente, dans les deux sections.</summary>
        [UnityTest]
        public IEnumerator EcranApproR3_3_SansCarteSansBlocage_AucuneLigneDeResume()
        {
            ServirLeNomDesBatiments();
            var ecran = MonterEcran();
            ecran.RendrePourTestChaine(Graphe(new[] { Noeud("b1501", "warm") }, new[] { Lien("l1", "b1501", "b1502", "stressed") }), BatimentsDuCadre());
            yield return null;
            CollectionAssert.AreEqual(
                new[] { "TitronMaillons", "Maillon|" + ValeurAttendue.Cle("appro.pression.warm", "Engorgé"),
                        "TitronLiaisons", "Liaison|" + ValeurAttendue.Cle("appro.dette.stressed", "Tient à peine") },
                SuiteDeLaChaine());
            Assert.AreEqual(0, FoisALEcran(Silencieux));
            Assert.AreEqual(0, FoisALEcran(Entretenu));
        }

        /// <summary>NOMMER §3 — dans les 3 états, le titre du bandeau est le mot du menu ; l'état se dit au sous-titre.</summary>
        [UnityTest]
        public IEnumerator EcranApproT1_LeTitreEstLeMotDuMenu_DansLesTroisEtats()
        {
            var ecran = MonterEcran();
            string menu = ValeurAttendue.Cle("plus.entree.la_chaine_d_appro", "La chaîne d’appro");
            var etats = new[]
            {
                (CorpsFabrique(penurie: false), "Sans elle, aucun labo ne rallume. Le fournisseur, lui, a ses humeurs."),
                (CorpsFabrique(enCours: true, penurie: false), "Elle est payée et partie. Il n'y a plus qu'à attendre."),
                (CorpsFabrique(arrivee: true, penurie: false), "Le stock est reconstitué. Vous pouvez commander à nouveau."),
            };
            foreach (var (corps, sousTitre) in etats)
            {
                ecran.RendrePourTest(corps);
                yield return null;
                Transform bandeau = RacineEcran().transform.Find("Entete");
                Assert.AreEqual(menu, TexteDe(bandeau, "Titre"));
                Assert.AreEqual(ValeurAttendue.De("appro", "sous_titre", sousTitre), TexteDe(bandeau, "SousTitre"), "l'état au sous-titre");
                foreach (string ancien in new[] { "Commander de la matière première", "La commande est en route", "La commande est arrivée" })
                    CollectionAssert.DoesNotContain(ecran.RenderedTexts, ValeurAttendue.De("appro", "titre", ancien));
            }
        }

        /// <summary>G6 — les clés : chaque mot NEUF de la chaîne et du fournisseur, s'il n'est pas servi, est dans la DetteDatee de ZeroRepli
        /// (règle (1) de cette garde, appliquée ici sans dépendre de l'état d'arrivée de l'écran). Anti-vacuité : les 18 clés (7 de structure, 4 + 4 bandes, 3 du fournisseur).</summary>
        [UnityTest]
        public IEnumerator EcranApproG6_LesClesNonServiesDeLaChaine_SontEnDetteDatee()
        {
            ServirLeNomDesBatiments();
            var ecran = MonterEcran();
            // un premier rendu construit la mise en page (en-tête d'écran, bon…) : ses clés sont servies en vrai, pas dans ce catalogue de test
            ecran.RendrePourTestChaine(new GetSupplyChainGraphResponseDto { nodes = new SupplyChainNodeDto[0], legs = new SupplyChainLegDto[0], routes = new SupplyChainRouteDto[0] });
            yield return null;
            MafiaCleanCity.I18n.Libelle.RemettreLesCompteurs();
            GetSupplyChainGraphResponseDto g = GrapheDuCadre();
            var nodes = new List<SupplyChainNodeDto>(g.nodes) { Noeud("b-rase", "silent") };
            g.nodes = nodes.ToArray();
            ecran.RendrePourTestChaine(g, BatimentsDuCadre());
            foreach (string b in new[] { "FRESH", "USED", "STRAINED" }) ChaineDApproResolvers.TextePressionFournisseur(b);
            yield return null;
            var observees = new List<string>(MafiaCleanCity.I18n.Libelle.ClesEnRepli);
            Assert.GreaterOrEqual(observees.Count, 18, "anti-vacuité : " + string.Join(" · ", observees));
            // 12/11 : les 11 bandes sont SERVIES par la pile (sorties de la dette) ; hors réseau elles sont des REUSE nommés (`EstUnReuse`), les 7 de structure restent en dette
            var horsDette = observees.FindAll(k => !MafiaCleanCity.I18n.I18nCatalog.Connait(k) && !ChaineDApproGestesPlayModeTests.EstUnReuse(k)
                                                   && !ZeroRepliDesLocatairesPlayModeTests.DetteDatee.Contains(k));
            Assert.IsEmpty(horsDette, "clé non servie hors de la DetteDatee : " + string.Join(" · ", horsDette));
            // CONTRÔLE POSITIF : une clé de la chaîne ni servie, ni REUSE, ni due est NOMMÉE
            Assert.IsFalse(ChaineDApproGestesPlayModeTests.EstUnReuse("appro.titre.cle_oubliee") || ZeroRepliDesLocatairesPlayModeTests.DetteDatee.Contains("appro.titre.cle_oubliee"),
                "CONTRÔLE POSITIF : une clé inventée ne passe par aucune des deux listes");
        }

        // ═══ ㉚ — la CAUSE du bouchon (TD-1035, `is_blocked_output` ; design `Tools/chaine-cause-30/DESIGN.md` §4) ═══════════════════════════
        //
        // ⚠️ HORS GATE, et il faut le dire : ces gardes tournent sur un CORPS FIXE. Elles prouvent la projection et le rendu, JAMAIS l'atteignabilité —
        // hors staging et voie horloge murale, aucun geste joueur ne porte un nœud à `true` (contrat §3, TD-1106). Aucune forme servie ne porte
        // flèche ET cause (les 5 mutateurs de la pile écrivent les deux colonnes dans le même statement, en combinaisons qui s'excluent, §0.4) :
        // l'ordre de fratrie `Refoule`/`Cause` n'est donc observable par AUCUNE garde (permuter les deux blocs de `ConstruireMaillon` ne rougit rien —
        // limite ÉCRITE, détecteur TD-1186), et aucun corps ci-dessous ne porte les deux.

        private const string CleDeLaCause = "appro.etiquette.c_est_ici_que_ca_bouche";
        private const string RepliDeLaCause = "C’est ici que ça bouche";

        /// <summary>Corps fixe de G-C1, **4** nœuds : l'homologue client des 4 nœuds du contrat §4 G2 — A la cause, B le couple tueur (même bande ET même
        /// `has_arrow` que A, valeur opposée), C la cause la moins pressée (`silent` : décision de ce design, il faut une cause hors du groupe le plus pressé
        /// pour exercer le tri — le `bucket` est posé, c'est la clé servie), D le symptôme. 2 `true`, 2 `false`, 1 flèche.</summary>
        private static GetSupplyChainGraphResponseDto GrapheDeLaCause() => new GetSupplyChainGraphResponseDto
        {
            nodes = new[]
            {
                Noeud("b1501", "warm", cause: true),            // A — la cause
                Noeud("b1505", "warm"),                         // B — le couple tueur
                Noeud("b1502", "silent", cause: true),          // C — une cause peut être la moins pressée
                Noeud("b1503", "warm", vers: "b1501"),          // D — le symptôme
            },
            legs = new SupplyChainLegDto[0],
            routes = new SupplyChainRouteDto[0],
        };

        /// <summary>Corps fixe de G-C2, **2** nœuds (A + B) : la règle RÉFUTÉE « non silencieux + sans flèche ⇒ cause » — même bande, même absence de flèche,
        /// un seul `true`.</summary>
        private static GetSupplyChainGraphResponseDto CoupleTueur() => new GetSupplyChainGraphResponseDto
        {
            nodes = new[] { Noeud("b1501", "warm", cause: true), Noeud("b1505", "warm") },
            legs = new SupplyChainLegDto[0],
            routes = new SupplyChainRouteDto[0],
        };

        private static void InverserLesCauses(GetSupplyChainGraphResponseDto g)
        {
            foreach (SupplyChainNodeDto n in g.nodes) n.is_blocked_output = !n.is_blocked_output;
        }

        /// <summary>Les maillons qui portent un enfant `Cause`, dans l'ordre d'affichage (ceux de `ContenuChaine`, lignes actives seules : jamais un sous-arbre détruit).</summary>
        private List<string> MaillonsPortantLaCause() =>
            Enfants(ContenuDeLaChaine(), "Maillon").FindAll(m => Trouver(m, "Cause") != null).ConvertAll(m => TexteDe(m, "Nom"));

        private static List<string> NomsDesEnfantsDuN(Transform maillon)
        {
            Transform n = Trouver(maillon, "N");
            Assert.IsNotNull(n, "anti-vacuité : le maillon a son bloc N");
            var l = new List<string>();
            foreach (Transform t in n) l.Add(t.name);
            return l;
        }

        /// <summary>G-C1 — la ligne de cause suit `is_blocked_output`, et lui seul : sur 4 maillons, EXACTEMENT les deux `true`, dans l'ordre d'affichage, avec le texte
        /// rendu (EFFET lu sur le `TextMeshProUGUI`, glyphe compris) ; sous le `N` de chacun, les enfants exacts (la Cause APRÈS le Nom, rien d'autre).
        /// CONTRÔLE : les 4 booléens inversés ⇒ la liste devient EXACTEMENT les deux autres (valeurs ABSOLUES : une inégalité A≠B survivrait à l'inversion).</summary>
        [UnityTest]
        public IEnumerator EcranApproCause1_LaLigneSuitIsBlockedOutput_TexteEtEnfantsExacts()
        {
            ServirLeNomDesBatiments();
            var ecran = MonterEcran();
            yield return null;
            MafiaCleanCity.I18n.Libelle.RemettreLesCompteurs();
            ecran.RendrePourTestChaine(GrapheDeLaCause(), BatimentsDuCadre());
            yield return null;

            // anti-vacuité EN AMONT du filtre : 4 maillons rendus, 1 seul « refoule vers » (D)
            List<Transform> maillons = Enfants(ContenuDeLaChaine(), "Maillon");
            Assert.AreEqual(4, maillons.Count, "anti-vacuité : les 4 maillons sont rendus");
            Assert.AreEqual(1, maillons.FindAll(m => Trouver(m, "Refoule") != null).Count, "anti-vacuité : un seul « refoule vers » (D)");

            CollectionAssert.AreEqual(new[] { Nom("Soudure Varne", "1501"), Nom("Réserve Nock", "1502") }, MaillonsPortantLaCause(),
                "la ligne de cause sur les seuls `is_blocked_output: true`, dans l'ordre d'affichage (A warm, C silent)");
            string attendu = "↳ " + ValeurAttendue.Cle(CleDeLaCause, RepliDeLaCause);
            foreach (Transform m in maillons)
                if (Trouver(m, "Cause") != null) Assert.AreEqual(attendu, TexteDe(m, "Cause"), "EFFET : le texte rendu, `↳ ` compris (" + TexteDe(m, "Nom") + ")");

            // enfants sous le N, par nom et dans l'ordre : tout ce qui est observable de l'ordre de fratrie
            var enfants = new Dictionary<string, List<string>>();
            foreach (Transform m in maillons) enfants[TexteDe(m, "Nom")] = NomsDesEnfantsDuN(m);
            CollectionAssert.AreEqual(new[] { "Nom", "Cause" }, enfants[Nom("Soudure Varne", "1501")], "A : Nom puis Cause");
            CollectionAssert.AreEqual(new[] { "Nom" }, enfants[Nom("Billard Marr", "1505")], "B (le couple tueur) : Nom seul");
            CollectionAssert.AreEqual(new[] { "Nom", "Cause" }, enfants[Nom("Réserve Nock", "1502")], "C : Nom puis Cause");
            CollectionAssert.AreEqual(new[] { "Nom", "Refoule" }, enfants[Nom("Clés-Minute Rook", "1503")], "D (le symptôme) : Nom puis Refoule");

            // anti-vacuité i18n (patron GestesD4) : DISPOSITIF CONDITIONNEL, il imprime lequel des deux régimes s'est activé
            bool servie = MafiaCleanCity.I18n.I18nCatalog.Connait(CleDeLaCause);
            var observees = new List<string>(MafiaCleanCity.I18n.Libelle.ClesEnRepli);
            if (!servie) CollectionAssert.Contains(observees, CleDeLaCause, "clé non servie ⇒ elle est DEMANDÉE par l'écran (et retombe sur son repli), jamais un littéral");
            else CollectionAssert.DoesNotContain(observees, CleDeLaCause, "clé servie ⇒ elle ne sort pas du repli");
            Debug.Log("[Cause30] régime i18n de la clé de la cause : " + (servie ? "SERVIE (catalogue chargé)" : "REPLI (non servie ici, observée en repli)"));

            // CONTRÔLE POSITIF : les 4 booléens inversés ⇒ les deux AUTRES maillons portent la ligne
            GetSupplyChainGraphResponseDto inverse = GrapheDeLaCause();
            InverserLesCauses(inverse);
            ecran.RendrePourTestChaine(inverse, BatimentsDuCadre());
            yield return null;
            Assert.AreEqual(4, Enfants(ContenuDeLaChaine(), "Maillon").Count, "anti-vacuité : les 4 maillons sont rendus (2ᵉ rendu)");
            CollectionAssert.AreEqual(new[] { Nom("Billard Marr", "1505"), Nom("Clés-Minute Rook", "1503") }, MaillonsPortantLaCause(),
                "CONTRÔLE POSITIF : inversés, la ligne passe sur B et D — la garde de la liste exacte DOIT rougir sur l'autre jeu");
        }

        /// <summary>G-C2 — la règle RÉFUTÉE : deux maillons `warm` sans flèche, un seul `true` ⇒ UNE ligne de cause, sur A ; B (même bande, même absence de flèche) n'en a pas.
        /// CONTRÔLE : les deux booléens échangés ⇒ la ligne passe sur B. Cible inerte : ni bande ni flèche ne bougent entre les deux rendus — une seule variable.</summary>
        [UnityTest]
        public IEnumerator EcranApproCause2_LeCoupleTueur_UnSeulPorteLaLigne_LaRegleReputeeEstRefutee()
        {
            ServirLeNomDesBatiments();
            var ecran = MonterEcran();
            ecran.RendrePourTestChaine(CoupleTueur(), BatimentsDuCadre());
            yield return null;
            Assert.AreEqual(2, Enfants(ContenuDeLaChaine(), "Maillon").Count, "anti-vacuité : les 2 maillons sont rendus");
            Assert.AreEqual(0, Enfants(ContenuDeLaChaine(), "Maillon").FindAll(m => Trouver(m, "Refoule") != null).Count, "aucune flèche");
            CollectionAssert.AreEqual(new[] { Nom("Soudure Varne", "1501") }, MaillonsPortantLaCause(),
                "non silencieux + sans flèche + `false` ⇒ PAS de ligne : seule A (`true`) la porte");

            GetSupplyChainGraphResponseDto echange = CoupleTueur();
            InverserLesCauses(echange);
            ecran.RendrePourTestChaine(echange, BatimentsDuCadre());
            yield return null;
            Assert.AreEqual(2, Enfants(ContenuDeLaChaine(), "Maillon").Count, "anti-vacuité : les 2 maillons sont rendus (2ᵉ rendu)");
            Assert.AreEqual(0, Enfants(ContenuDeLaChaine(), "Maillon").FindAll(m => Trouver(m, "Refoule") != null).Count, "inerte : toujours aucune flèche");
            CollectionAssert.AreEqual(new[] { Nom("Billard Marr", "1505") }, MaillonsPortantLaCause(),
                "CONTRÔLE POSITIF : les booléens échangés, la ligne passe sur B — la valeur seule décide");
        }

        // ═══ TD-1013 — les 7 clés d'une route servie (forme G fermée) ═══════════════════════════════

        /// <summary>Les 7 clés SERVIES d'une route, écrites ICI à la main (anti-tautologie), recopiées de `supply-chain.controller.ts:92-99` (back main 6040a213).</summary>
        private static readonly string[] ClesDUneRouteServie =
            { "route_id", "origin_building_id", "destination_building_id", "sinuosity_stress_bucket", "time_to_collapse_bucket", "state", "rebuilding" };

        private static List<string> Ecarts(IEnumerable<string> champs, IEnumerable<string> servies)
        {
            var e = new List<string>();
            var c = new HashSet<string>(champs); var s = new HashSet<string>(servies);
            foreach (string k in s) if (!c.Contains(k)) e.Add("servie mais non déclarée : " + k);
            foreach (string k in c) if (!s.Contains(k)) e.Add("déclarée mais non servie : " + k);
            return e;
        }

        /// <summary>TD-1035 — les 5 clés d'un nœud SERVIES par `GET /v1/supply-chain/graph` (BACK-6 `lot/td-1035-cause-bouchon` @ba55e828, `supply-chain.controller.ts:133-139`, recopiées au code).</summary>
        private static readonly string[] ClesDUnNoeudServi = { "building_id", "bucket", "has_arrow", "arrow_to_building_id", "is_blocked_output" };

        [Test]
        public void EcranApproTD1035_NodeDto_EpingleDesCinqCles_DontIsBlockedOutput_ControlePositif()
        {
            string[] champs = System.Array.ConvertAll(typeof(SupplyChainNodeDto).GetFields(), f => f.Name);
            Assert.IsEmpty(Ecarts(champs, ClesDUnNoeudServi), "le DTO déclare EXACTEMENT les 5 clés servies (sinon JsonUtility en jette : forme G)");
            var g = JsonUtility.FromJson<GetSupplyChainGraphEnvelope>("{\"payload\":{\"data\":{\"nodes\":[{\"building_id\":\"b-1\",\"bucket\":\"critical\",\"has_arrow\":false,"
                + "\"arrow_to_building_id\":null,\"is_blocked_output\":true},{\"building_id\":\"b-2\",\"bucket\":\"warm\",\"has_arrow\":true,\"arrow_to_building_id\":\"b-1\","
                + "\"is_blocked_output\":false}],\"legs\":[],\"routes\":[]}}}").payload.data;
            Assert.AreEqual(2, g.nodes.Length);
            Assert.IsTrue(g.nodes[0].is_blocked_output, "la cause du bouchon ARRIVE (true servi ⇒ true lu)");
            Assert.IsFalse(g.nodes[1].is_blocked_output, "cible inerte : un nœud qui refoule sans être la cause reste false");
            Assert.AreEqual("b-1", g.nodes[1].arrow_to_building_id); Assert.IsTrue(g.nodes[1].has_arrow);
            // CONTRÔLE POSITIF : sans le champ, la clé servie est NOMMÉE perdue ; une 6ᵉ clé au corps aussi
            var ampute = new List<string>(champs); ampute.Remove("is_blocked_output");
            CollectionAssert.Contains(Ecarts(ampute, ClesDUnNoeudServi), "servie mais non déclarée : is_blocked_output", "CONTRÔLE POSITIF : la clé retirée est vue");
            var six = new List<string>(ClesDUnNoeudServi) { "backpressure_index" };
            CollectionAssert.Contains(Ecarts(champs, six), "servie mais non déclarée : backpressure_index", "CONTRÔLE POSITIF : une clé de trop au corps est vue");
            // (c) ㉚ G-C3 : un corps SANS la clé ⇒ `false` (JsonUtility laisse le défaut) — la mesure de design §6 : clé absente et `false` servi sont indiscernables, l'écran se tait
            var sans = JsonUtility.FromJson<GetSupplyChainGraphEnvelope>("{\"payload\":{\"data\":{\"nodes\":[{\"building_id\":\"b-3\",\"bucket\":\"warm\",\"has_arrow\":false,"
                + "\"arrow_to_building_id\":null}],\"legs\":[],\"routes\":[]}}}").payload.data;
            Assert.AreEqual(1, sans.nodes.Length, "anti-vacuité : le nœud sans la clé est lu");
            Assert.IsFalse(sans.nodes[0].is_blocked_output, "CONTRÔLE (c) : clé absente du corps ⇒ false, jamais une cause fabriquée");
        }

        [Test]
        public void EcranApproTD1013_RouteDto_EpingleDesSeptCles_ControlePositif()
        {
            string[] champs = System.Array.ConvertAll(typeof(SupplyChainRouteDto).GetFields(), f => f.Name);
            Assert.IsEmpty(Ecarts(champs, ClesDUneRouteServie), "le DTO déclare EXACTEMENT les 7 clés servies (sinon JsonUtility en jette : forme G)");
            var g = JsonUtility.FromJson<GetSupplyChainGraphEnvelope>("{\"payload\":{\"data\":{\"nodes\":[],\"legs\":[],\"routes\":[{\"route_id\":\"r-1\","
                + "\"origin_building_id\":\"b-1\",\"destination_building_id\":\"b-2\",\"sinuosity_stress_bucket\":\"stressed\",\"time_to_collapse_bucket\":\"imminent\","
                + "\"state\":\"saturated\",\"rebuilding\":true}]}}}").payload.data;
            SupplyChainRouteDto r = g.routes[0];
            Assert.AreEqual("r-1", r.route_id); Assert.AreEqual("b-1", r.origin_building_id); Assert.AreEqual("b-2", r.destination_building_id);
            Assert.AreEqual("stressed", r.sinuosity_stress_bucket); Assert.AreEqual("imminent", r.time_to_collapse_bucket);
            Assert.AreEqual("saturated", r.state); Assert.IsTrue(r.rebuilding, "chaque clé servie arrive à sa valeur (dont le booléen)");
            // CONTRÔLE POSITIF : un champ retiré côté client est NOMMÉ, et une 8ᵉ clé servie aussi
            var ampute = new List<string>(champs); ampute.Remove("time_to_collapse_bucket");
            CollectionAssert.Contains(Ecarts(ampute, ClesDUneRouteServie), "servie mais non déclarée : time_to_collapse_bucket", "CONTRÔLE POSITIF : la clé retirée est vue");
            var huit = new List<string>(ClesDUneRouteServie) { "sinuosity_index" };
            CollectionAssert.Contains(Ecarts(champs, huit), "servie mais non déclarée : sinuosity_index", "CONTRÔLE POSITIF : une clé de trop au corps est vue");
        }

        // ═══ R — Résolveurs : domaine FERMÉ annoncé, contrôle positif ET négatif ═══════════════
        //
        // `supplier_pressure_bucket` est le SEUL des trois domaines de ㉚ confirmé fermé (message
        // d'erreur mesuré 2026-09-03 : FRESH|USED|STRAINED) — c'est pourquoi lui seul porte un
        // `default: throw`. Contrôle positif (les 3 valeurs connues résolvent) ET négatif (une 4e
        // valeur est BRUYANTE, pas absorbée en silence) — sans le second, le premier ne prouve pas
        // que le repli existe, seulement que les cas heureux marchent.
        [Test]
        public void EcranApproR1_ResolveurPression_CouvreLesTroisValeursAnnoncees()
        {
            // 11/11 (f2) : lu par la clé de la VALEUR servie (`appro.fournisseur.*`, BACK-1 @1845e0e8), repli = le texte des maquettes
            Assert.AreEqual(ValeurAttendue.Cle("appro.fournisseur.fresh", "il vous prend encore au sérieux"),
                ChaineDApproResolvers.TextePressionFournisseur("FRESH"));
            Assert.AreEqual(ValeurAttendue.Cle("appro.fournisseur.used", "il commence à traîner"),
                ChaineDApproResolvers.TextePressionFournisseur("USED"));
            Assert.AreEqual(ValeurAttendue.Cle("appro.fournisseur.strained", "il vous fait attendre exprès"),
                ChaineDApproResolvers.TextePressionFournisseur("STRAINED"));
        }

        [Test]
        public void EcranApproR2_ResolveurPression_RejetteUneValeurHorsDomaineAnnonce()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(
                () => ChaineDApproResolvers.TextePressionFournisseur("BOGUS_5E_VALEUR"),
                "une valeur hors du domaine annoncé (FRESH|USED|STRAINED) doit être BRUYANTE, " +
                "jamais absorbée en silence par un repli connu");
        }
    }
}
