using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using MafiaCleanCity.I18n;
using MafiaCleanCity.Operational;
using MafiaCleanCity.Tests; // REUSE SeederSupport (node-resolve + child-Process + stdout-marker parse).
using Debug = UnityEngine.Debug;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Operational.Tests
{
    // E2E (charter 27: NO MOCK) for the Phase-2c vector #2c (substances / Ash) LUXURY-CHANNEL building-card surface
    // (T12 Stage B). Drives the real BuildingCardController against the LOCAL dockerized stack (Traefik @ http://localhost
    // — the Ash backend lives on the local game-back; the controller's SerializeField defaults to the VPS, so this fixture
    // overrides it with SetBaseUrl(MafiaCleanCity.AdresseDuBack.Url)):
    //   1. runs Tools/seed_operational_demo.mjs and parses its stdout JSON to DISCOVER the demo creds + the Ash
    //      `specialized_lab` (Tier-2 REFINED, holds 200 g Ash → CRYSTALLINE) + its booked SCHEDULED `ash_appointment_id`
    //      — the ids change every run (never hard-coded);
    //   2. points the controller at http://localhost, then signs in via its AuthClient → Bearer;
    //   3. loads the specialized_lab card (which also fetches GET /v1/operational/storage/:id) and asserts the Ash surface
    //      renders substance=ASH + lab_tier_band=REFINED + purity_band=CRYSTALLINE + the Upgrade-tier affordance;
    //   4. exercises the appointment lifecycle: the SEEDED appointment is SCHEDULED → honor → HONORED (the realized
    //      payout band rises to PREMIUM for a CRYSTALLINE batch) — the ONLY Ash sale path (no lek/dealer selling);
    //   5. asserts NO raw scalar leaks client-side (only qualitative bands / labels / glyphs / booleans — R2.2).
    //
    // ORDER-INDEPENDENT: this fixture self-seeds its precondition in OneTimeSetUp (the operational seeder re-creates the
    // specialized_lab + a fresh SCHEDULED appointment on every run), so the seed→use is atomic per fixture and a sibling
    // op fixture's re-seed can't invalidate the ids this fixture loads.
    public class AshLuxuryPlayModeTests
    {
        // Un uuid qu'aucun bâtiment ne porte : sa fiche ne se charge pas.
        private const string BatimentInconnu = "00000000-0000-4000-8000-000000000000";

        private static string LocalStack => MafiaCleanCity.AdresseDuBack.Url;   // la source du shell (garde de classe, 26/09)

        private GameObject controllerGo;

        // Discovered from the seeder's stdout (see OneTimeSeed).
        private static string specializedLabId; // the Ash luxury lab (Tier-2 REFINED, 200 g Ash → CRYSTALLINE)
        private static string labId;            // le `lab` Brindle semé : « un autre bâtiment »
        private static string ashAppointmentId; // the SCHEDULED appointment booked at the lab's (Glass) venue

        [TearDown]
        public void TearDown()
        {
            if (controllerGo != null) Object.Destroy(controllerGo);
            I18nCatalog.Oublier();
            I18nCatalog.LeverLEpingle();
            I18nCatalog.LocaleVoulue = "en";
        }

        // Captures sur le vrai bundle, déclarées `Fr` : la classe épingle `fr` (lue dans `Amorcer`, l'épingle survit au boot).
        [SetUp] public void EpinglerLeFrancais() => MafiaCleanCity.I18n.I18nCatalog.EpinglerLaLangue("fr");

        [OneTimeSetUp]
        public void OneTimeSeed()
        {
            string json = SeederSupport.RunSeeder(SeederSupport.OperationalSeeder, SeederSupport.OperationalMarker);
            specializedLabId = SeederSupport.ExtractString(json, "specialized_lab");
            ashAppointmentId = SeederSupport.ExtractString(json, "ash_appointment_id");
            labId = SeederSupport.ExtractString(json, "lab");
            Assert.IsTrue(SeederSupport.IsUuid(labId), $"discovered lab uuid (got '{labId}')");
            Assert.IsTrue(SeederSupport.IsUuid(specializedLabId), $"discovered specialized_lab uuid (got '{specializedLabId}')");
            Assert.IsTrue(SeederSupport.IsUuid(ashAppointmentId), $"discovered ash_appointment_id uuid (got '{ashAppointmentId}')");
            Debug.Log($"[AshLuxuryE2E] seeded — specialized_lab(REFINED/CRYSTALLINE)={specializedLabId} appointment(SCHEDULED)={ashAppointmentId}");
        }

        // ------------------------------------------------------------ helpers --

        private BuildingCardController NewLocalController()
        {
            controllerGo = new GameObject("BuildingCardController");
            var controller = controllerGo.AddComponent<BuildingCardController>();
            // The Ash backend is on the LOCAL stack — override the VPS default BEFORE SignIn.
            controller.SetBaseUrl(LocalStack);
            controller.BuildingId = ""; // we drive the load manually after sign-in.
            return controller;
        }

        private static IEnumerator SignInController(BuildingCardController controller)
        {
            float elapsed = 0f;
            yield return controller.SignIn();
            while (!controller.IsAuthenticated && controller.AuthError == null && elapsed < 20f)
            {
                elapsed += Time.deltaTime; yield return null;
            }
            Assert.IsNull(controller.AuthError, $"sign-in errored: {controller.AuthError}");
            Assert.IsTrue(controller.IsAuthenticated, "controller signed in (Bearer acquired)");
        }

        private BuildingCardController NewCaptureController(out Canvas canvas, int largeur, int hauteur)
        {
            controllerGo = new GameObject("BuildingCardCaptureCanvas",
                typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = controllerGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            ((RectTransform)controllerGo.transform).sizeDelta = new Vector2(largeur, hauteur);
            var controller = controllerGo.AddComponent<BuildingCardController>();
            controller.SetBaseUrl(LocalStack);
            controller.BuildingId = "";
            controller.SetMountParent(controllerGo.transform);
            return controller;
        }

        private static void AssertNoRawScalar(System.Collections.Generic.IReadOnlyList<string> texts, MafiaCleanCity.Operational.BuildingCardController fiche = null)
        {
            foreach (string t in texts)
            {
                // prix servis de la fiche ② (prix exacts) : les deux phrases attendues, par égalité
                if (fiche != null && BuildingCardPlayModeTests.MontantAttendu(t, fiche)) continue;
                // L'échéance d'entretien (« Dans N j », « En retard de N j », servie depuis 1eadfd3f) est un compte de jours DIT EN MOTS :
                // la MÊME exemption étroite que la fiche ② (`BuildingCardPlayModeTests.EcheanceEnJours`). Mesuré au créneau du 23/09 :
                // les deux tests réels d'AshLuxury rougissaient sur « Dans 30 j ».
                if (BuildingCardPlayModeTests.EcheanceEnJours(t)) continue;
                Assert.IsFalse(Regex.IsMatch(t, @"(?<![A-Za-z])\d+(\.\d+)?(?![A-Za-z])"),
                    $"no raw scalar may be shown client-side, but rendered text was: '{t}'");
            }
        }

        // ------------------------------------------------------------ tests --

        // The Ash specialized_lab card renders the luxury surface: substance=ASH (storage), lab_tier_band=REFINED, the
        // purity_band=CRYSTALLINE row, and the Upgrade-tier affordance (the seeded wallet is FLUSH → affordable).
        [UnityTest]
        [Category("AshLuxury")]   // 2026-09-23 : sans catégorie, aucun filtre ne le lançait (même classe que TD-490) — sur la MÉTHODE (la classe emporterait la capture Screenshot)
        public IEnumerator SpecializedLabCard_RendersAshSurface_LabTier_AndPurityBand()
        {
            var controller = NewLocalController();
            yield return SignInController(controller);

            yield return controller.LoadBuilding(specializedLabId);
            Assert.IsNull(controller.CardError, $"card load errored: {controller.CardError}");
            Assert.IsTrue(controller.CardLoaded, "specialized_lab building card loaded");

            BuildingCardDto card = controller.CurrentCard;
            Assert.IsNotNull(card, "card projection parsed");
            Assert.AreEqual(specializedLabId, card.building, "card is for the seeded specialized_lab");
            Assert.AreEqual("specialized_lab", card.operational_type, "operational_type is specialized_lab");
            // The lab-tier band reflects the seeded Tier-2 (upgraded once from the build default).
            Assert.AreEqual("REFINED", card.lab_tier_band, "seeded specialized_lab is Tier-2 → REFINED band");

            // The storage projection (GET /v1/operational/storage/:id) carries substance=ASH + the batch purity_band.
            StorageDto storage = controller.CurrentStorage;
            Assert.IsNotNull(storage, "specialized_lab storage projection parsed (cook building → storage present)");
            Assert.AreEqual("ASH", storage.substance_type, "specialized_lab holds ASH");
            Assert.AreEqual("CRYSTALLINE", storage.purity_band,
                "the seeded Tier-2 + 2 refining passes Ash batch reads CRYSTALLINE");

            // The Ash surface rows are shown and reflect the bands.
            Assert.IsTrue(controller.LabTierShown, "the lab-tier row is shown on a specialized_lab");
            Assert.IsTrue(controller.PurityBandShown, "the purity-band row is shown for a cooked Ash batch");

            // Ash §4.1 : `LoadBuilding` retrouve seul le rendez-vous semé, et l'écrin prend la place du pupitre. La suite porte sur la
            // fiche ordinaire : quand l'écrin est là, « Revenir au labo » la rend. (Semé déjà honoré par le test voisin : pas d'écrin.)
            if (controller.CurrentAppointment != null)
            {
                Button revenir = Object.FindObjectsByType<Button>(FindObjectsSortMode.None).FirstOrDefault(b => b.name == "Action_revenir_au_labo");
                Assert.IsNotNull(revenir, "l'écrin porte « Revenir au labo »");
                revenir.onClick.Invoke();
                yield return null;
            }
            var texts = controller.RenderedTexts;
            // ② lot 5 : « L’atelier » (D14, clé `building.row.taille_du_labo` inchangée) et les mots servis des paliers (« amélioré »).
            Assert.IsTrue(texts.Any(t => t == "L’atelier"), "lab-tier row label rendered");
            Assert.IsTrue(texts.Any(t => t == "amélioré"), "lab-tier band value REFINED rendered (repli D14)");
            Assert.IsTrue(texts.Any(t => t == "Pureté"), "purity row label rendered");
            Assert.IsTrue(texts.Any(t => t == "Cristalline"), "purity band value 'Crystalline' rendered");
            Assert.IsTrue(texts.Any(t => t == "Ash"), "substance value 'Ash' rendered (the storage substance row)");

            // The Upgrade-tier affordance is present on a sub-MASTER lab (REFINED → can upgrade to MASTER); the seeded
            // wallet is FLUSH → it is interactable.
            Assert.IsTrue(controller.UpgradeTierButtonShown, "Upgrade-tier button shown on a sub-MASTER specialized_lab");
            Assert.AreEqual("FLUSH", controller.WalletBand, "seeded wallet band is FLUSH");
            Assert.IsTrue(controller.UpgradeTierButtonAffordable, "Upgrade affordable with a FLUSH wallet");
            Assert.IsNotNull(MafiaCleanCity.Shell.Argent.Servi(card.next_tier_upgrade_cost_cents), "le back sert le devis du palier");
            Assert.IsTrue(texts.Any(t => t == MafiaCleanCity.Shell.Argent.Suivi("Agrandir le labo", card.next_tier_upgrade_cost_cents)),
                "Upgrade-tier button label rendered, devis servi compris");

            // ② lot 2 : UN geste selon l'état du pupitre. Le sélecteur « Passes » n'est posé que pour « Allumer » (feu éteint, étagère
            // non vide) — le lot semé a déjà cuit, son état réel décide ; plus de « PASSES DE RAFFINAGE » en toutes circonstances.
            string feu = controller.CurrentLab?.cook_stage_band, etagere = controller.CurrentPrecursors?.stock_band, produit = storage.product_band;
            bool delegue = BuildingCardController.ApprovisionnementDelegue(controller.CurrentTaskCategories);
            string cause = controller.CurrentPrecursors?.cook_blocker;
            var geste = BuildingCardController.GesteSelonLEtat(feu, etagere, produit, delegue, cause, null);
            var second = BuildingCardController.SecondGeste(feu, etagere, produit, delegue, cause, null);
            Assert.AreEqual(geste, controller.GesteDuPupitreAffiche, "le geste posé est celui que l'état servi appelle");
            Assert.AreEqual(geste == BuildingCardController.GesteDuPupitre.Allumer || second == BuildingCardController.GesteDuPupitre.Allumer, texts.Any(t => t == "Passes"),
                "« Passes » exactement quand un des deux gestes est « Allumer »");

            // R2.2: no raw scalar leaks client-side (no purity_score / cents / multiplier / ticks).
            AssertNoRawScalar(texts, controller);

            Debug.Log($"[AshLuxuryE2E] Ash card — substance={storage.substance_type} lab_tier={card.lab_tier_band} purity={storage.purity_band}");
        }

        // The appointment lifecycle: the SEEDED appointment is SCHEDULED → honor → HONORED with a PREMIUM payout band (the
        // realized purity premium of the CRYSTALLINE batch). The appointment panel reflects each state. This is the ONLY
        // Ash sale path (no lek/dealer selling — the luxuryChannel trait).
        [UnityTest]
        [Category("AshLuxury")]   // 2026-09-23 : sans catégorie, aucun filtre ne le lançait (même classe que TD-490) — sur la MÉTHODE (la classe emporterait la capture Screenshot)
        public IEnumerator Appointment_Lifecycle_ScheduledThenHonored_RendersStatusAndPayoutBands()
        {
            var controller = NewLocalController();
            yield return SignInController(controller);

            yield return controller.LoadBuilding(specializedLabId);
            Assert.IsTrue(controller.CardLoaded, $"specialized_lab card loaded (err={controller.CardError})");

            // Ash §4.1 : sans rien injecter, le chargement retrouve le rendez-vous semé.
            Assert.AreEqual(ashAppointmentId, controller.AppointmentId, "LoadBuilding retrouve le rendez-vous semé par la liste");
            Assert.AreEqual("SCHEDULED", controller.CurrentAppointment?.status, "… et lit son état");

            yield return controller.RefreshAppointment();
            Assert.IsNotNull(controller.CurrentAppointment, "appointment projection parsed");
            Assert.AreEqual("SCHEDULED", controller.CurrentAppointment.status, "the seeded appointment is SCHEDULED");
            Assert.AreEqual("PENDING", controller.CurrentAppointment.payout_band, "a SCHEDULED appointment is PENDING payout");

            // Re-render the card so the appointment panel appears (SCHEDULED) + the Honor affordance shows.
            yield return controller.LoadBuilding(specializedLabId);
            Assert.IsTrue(controller.RenderedTexts.Any(t => t == "Réservé"),
                "appointment status band 'Scheduled' rendered after refresh");

            // HONOR the appointment → it sells the Ash at the venue (the ONLY Ash sale path) → HONORED.
            yield return controller.HonorAppointment();
            ActionOutcome honor = controller.LastActionOutcome;
            Assert.IsNotNull(honor, "honor action produced an outcome");
            StringAssert.Contains($"/v1/operational/appointment/{ashAppointmentId}/honor", honor.Endpoint,
                "honor hit the right appointment endpoint");
            Assert.IsTrue(honor.Ok, $"honor on a SCHEDULED appointment with Ash at the venue should succeed (2xx). Got http={honor.HttpStatus} msg={honor.Message}");

            // The refreshed projection reflects HONORED + a realized payout band (PREMIUM for the CRYSTALLINE batch).
            Assert.IsNotNull(controller.CurrentAppointment, "appointment projection re-parsed after honor");
            Assert.AreEqual("HONORED", controller.CurrentAppointment.status, "appointment is HONORED after the sale");
            Assert.AreEqual("PREMIUM", controller.CurrentAppointment.payout_band,
                "a CRYSTALLINE-batch honor realizes the PREMIUM payout band");
            // Le montant crédité remonte du POST, et c'est celui que la projection relue sert.
            Assert.IsNotNull(honor.RecuCents, "`honor` sert `payout_cents`, porté jusqu'à l'issue");
            Assert.AreEqual(controller.CurrentAppointment.payout_cents.ToString(System.Globalization.CultureInfo.InvariantCulture),
                honor.RecuCents, "le reçu du POST et le `payout_cents` relu sont le même montant");

            var texts = controller.RenderedTexts;
            Assert.IsTrue(texts.Any(t => t == "Honoré"), "appointment status band 'Honored' rendered after honor");
            Assert.IsTrue(texts.Any(t => t == "Exceptionnel"), "payout band 'Premium' rendered after honor");

            // A second honor on the now-HONORED appointment → a well-formed 409 (double-honor is rejected server-side).
            yield return controller.HonorAppointment();
            ActionOutcome second = controller.LastActionOutcome;
            Assert.IsFalse(second.Ok, "a second honor on an already-HONORED appointment is rejected");
            Assert.AreEqual(409, second.HttpStatus, "double-honor → 409 RESOURCE_STATE_CONFLICT");
            Assert.IsFalse(string.IsNullOrEmpty(second.Message), "the rejected honor still carries a readable message (F2)");

            // R2.2: no raw scalar leaks client-side.
            AssertNoRawScalar(controller.RenderedTexts, controller);

            Debug.Log($"[AshLuxuryE2E] appointment lifecycle — honored={honor.Ok} status={controller.CurrentAppointment.status} payout={controller.CurrentAppointment.payout_band}");
        }

        // Ash §4.1 : le rendez-vous suivi ne suit pas la fiche sur un autre bâtiment. Id injecté : indépendant de l'ordre des tests
        // (le semé est SCHEDULED, ou HONORED si le cycle de vie est déjà passé).
        [UnityTest]
        [Category("AshLuxury")]
        public IEnumerator Appointment_AutreBatiment_NeGardePasLAncienRendezVous()
        {
            var controller = NewLocalController();
            yield return SignInController(controller);

            controller.AppointmentId = ashAppointmentId;
            yield return controller.LoadBuilding(specializedLabId);
            Assert.IsNotNull(controller.CurrentAppointment, $"rendez-vous suivi sur le labo d'Ash (err={controller.CardError})");

            // Une fiche qui ne charge pas sort avant toute lecture Ash : seul l'oubli à l'entrée de `LoadBuilding` peut agir ici
            // (c'est aussi lui seul qui protège un labo d'Ash d'un autre).
            LogAssert.Expect(LogType.Error, new Regex(@"^\[BuildingCard\] load failed"));
            yield return controller.LoadBuilding(BatimentInconnu);
            Assert.IsFalse(controller.CardLoaded, "précondition : la fiche inconnue ne charge pas");
            Assert.IsNull(controller.AppointmentId, "l'id est oublié dès l'entrée dans l'autre fiche");
            Assert.IsNull(controller.CurrentAppointment, "sa projection aussi");

            controller.AppointmentId = ashAppointmentId;
            yield return controller.LoadBuilding(specializedLabId);
            Assert.IsNotNull(controller.CurrentAppointment, $"rendez-vous de nouveau suivi (err={controller.CardError})");

            yield return controller.LoadBuilding(labId);
            Assert.IsTrue(controller.CardLoaded, $"lab card loaded (err={controller.CardError})");
            Assert.IsNull(controller.AppointmentId, "l'id de l'ancien bâtiment est oublié");
            Assert.IsNull(controller.CurrentAppointment, "sa projection aussi");
            Assert.IsFalse(controller.RenderedTexts.Any(t => t == "Rendez-vous" || t == "Réservé" || t == "Honoré"),
                "aucun texte de rendez-vous sur l'autre fiche");
        }

        // A focused guard: the appointment endpoint is JWT-gated (unauth → not OK).
        [UnityTest]
        [Category("AshLuxury")]   // 2026-09-23 : sans catégorie, aucun filtre ne le lançait (même classe que TD-490) — sur la MÉTHODE (la classe emporterait la capture Screenshot)
        public IEnumerator Appointment_WithoutToken_DoesNotLoad()
        {
            var client = new BuildingCardClient { BaseUrl = LocalStack };
            AppointmentDto dto = null;
            long errCode = 0;
            yield return client.GetAppointment(ashAppointmentId, null, d => dto = d, (code, msg) => errCode = code);

            Assert.IsNull(dto, "no appointment projection unauthenticated");
            Assert.AreNotEqual(200, errCode, "unauthenticated appointment fetch is rejected");
        }

        // Screenshot of the Ash specialized_lab card showing the luxury surface. Categorised so it only runs on demand.
        [UnityTest]
        [Category("Screenshot")]
        public IEnumerator CaptureAshLuxuryScreenshot()
        {
            const int largeur = 1080;
            const int hauteur = 2400;
            var controller = NewCaptureController(out Canvas canvas, largeur, hauteur);
            yield return SignInController(controller);
            yield return I18nCatalog.Amorcer(new I18nClient { BaseUrl = LocalStack }, controller.Token);
            Assert.IsTrue(I18nCatalog.Charge, "le catalogue réel est chargé avant la capture — aucune clé brute publiée");

            yield return controller.LoadBuilding(specializedLabId);
            Assert.IsTrue(controller.CardLoaded, $"specialized_lab card loaded (err={controller.CardError})");
            // Track the seeded appointment so the appointment panel shows in the shot.
            controller.AppointmentId = ashAppointmentId;
            yield return controller.RefreshAppointment();
            yield return controller.LoadBuilding(specializedLabId);
            Assert.IsTrue(controller.PurityBandShown, "purity row shown for the screenshot");
            for (int i = 0; i < 3; i++) yield return null;
            yield return CaptureTo(Langue.Fr, canvas, largeur, hauteur, "ash_luxury_specialized_lab.png");
        }

        // RENDU FABRIQUÉ (décision de l'orchestrateur, 24/09) : cette capture n'est PAS une capture de compte servi. Les données sont
        // fabriquées, elle n'exige aucune identité, et elle écrit Assets/Screenshots/building_card_pupitre_lieutenant.png. Catégorie de
        // capture `ClichePupitre` (ex-`PhotoFicheBatiment`, qui CONTENAIT `FicheBatiment` et partait avec l'écran : K0).
        [UnityTest]
        [Category("ClichePupitre")]
        public IEnumerator CapturePupitreLieutenantScreenshot()
        {
            const int largeur = 1080;
            const int hauteur = 2400;
            var controller = NewCaptureController(out Canvas canvas, largeur, hauteur);
            I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string>
            {
                ["game.fiction.building.name"] = "{enseigne} — {district}, îlot {block}"
            });
            controller.RendrePourTest(new BuildingCardDto
            {
                building = "b-lab",
                name_i18n = new BuildingNameI18nDto
                {
                    key = "game.fiction.building.name",
                    @params = new BuildingNameParamsDto { enseigne = "Laboratoire Orso", district = "La Lisière", block = "1402" }
                },
                setup_state = "OPERATIONAL", cover_band = "STANDARD", operational = true, operational_type = "lab",
                structural_state = "OPERATIONAL", seized_amount = "NONE", repair_cost = "NONE", raid_risk = "LOW", lab_tier_band = "NONE"
            },
            storage: new StorageDto { building = "b-lab", substance_type = "BRINDLE", product_band = "LOW" },
            lab: new LabCookDto { building = "b-lab", cook_stage_band = "MID" },
            precursors: new GetOperationalPrecursorsResponseDto { building = "b-lab", stock_band = "MEDIUM", precursor_type = "PYRALIN", order_cost_cents_for_ten_units = "120000" },
            lieutenant: new LieutenantRowDto { lieutenant_id = "lt-cook", archetype = "COOK", name = "Nom volontairement non affiché" });
            for (int i = 0; i < 3; i++) yield return null;
            yield return CaptureTo(Langue.Fr, canvas, largeur, hauteur, "building_card_pupitre_lieutenant.png");
        }

        private static IEnumerator CaptureTo(Langue langue, Canvas canvas, int largeur, int hauteur, string fileName)
        {
            string dir = Path.Combine(Application.dataPath, "Screenshots");
            Directory.CreateDirectory(dir);
            string path = Path.Combine(dir, fileName);
            Transform fiche = canvas.transform.Find("BuildingCardSheet");
            Assert.IsNotNull(fiche, "la fiche Ash à capturer existe sous son canvas");
            yield return CaptureSupport.CapturerCanvas(canvas, (RectTransform)fiche, largeur, hauteur, path, langue);
            CaptureSupport.GarderLaCapture(path);
            Debug.Log($"[AshLuxuryE2E] screenshot → {path}");
        }
    }

    // Sans pile ni semis (classe à part : le `OneTimeSetUp` d'au-dessus n'a pas à tourner). `JsonUtility` rend 0 ou null sur un nom
    // faux, sans erreur : chaque champ lu du contrat back 13dadd61 est comparé à une valeur non vide.
    public class AshVentesLecturePlayModeTests
    {
        private static string Corps(string data) => "{\"payload\":{\"data\":{" + data + "}}}";
        private const string Noms = "\"glass_district_names\":[\"Verre Un\",\"Verre Deux\"]";
        private const string Lieux = "\"venues\":[{\"glass_venue_building_id\":\"b-1\",\"appointment_id\":\"a-1\",\"sale_quote_cents\":\"12345\"}]";

        [Test]
        [Category("AshLuxury")]
        public void ListeDesVentes_ChampsDuContrat_EtCleManquanteNEstPasUneListeVide()
        {
            AshAppointmentsDto lu = BuildingCardClient.LireVentesAsh(Corps(Noms + "," + Lieux));
            Assert.IsNotNull(lu);
            CollectionAssert.AreEqual(new[] { "Verre Un", "Verre Deux" }, lu.glass_district_names);
            Assert.AreEqual(1, lu.venues.Length);
            Assert.AreEqual(("b-1", "a-1", "12345"),
                (lu.venues[0].glass_venue_building_id, lu.venues[0].appointment_id, lu.venues[0].sale_quote_cents));

            AshAppointmentsDto sansLieu = BuildingCardClient.LireVentesAsh(Corps(Noms + ",\"venues\":[]"));
            Assert.IsNotNull(sansLieu, "aucun lieu est une réponse");
            Assert.AreEqual(0, sansLieu.venues.Length);

            Assert.IsNull(BuildingCardClient.LireVentesAsh(Corps(Noms)), "sans `venues` : non lue");
            Assert.IsNull(BuildingCardClient.LireVentesAsh(Corps(Lieux)), "sans `glass_district_names` : non lue");
        }

        [Test]
        [Category("AshLuxury")]
        public void PayoutCents_LuDesDeuxReponses()
        {
            Assert.AreEqual(8000000000L, JsonUtility.FromJson<HonorAppointmentEnvelope>(
                Corps("\"honored\":true,\"payout_cents\":8000000000")).payload.data.payout_cents);
            Assert.AreEqual(8000000000L, JsonUtility.FromJson<AppointmentEnvelope>(
                Corps("\"status\":\"HONORED\",\"payout_cents\":8000000000")).payload.data.payout_cents);
        }

        private HttpListener ecouteur;
        private GameObject hote;

        private readonly List<System.Threading.ManualResetEventSlim> vannes = new List<System.Threading.ManualResetEventSlim>();
        private readonly List<string> demandes = new List<string>();

        [SetUp] public void SansCatalogue() => I18nCatalog.Oublier();

        [TearDown]
        public void Fermer()
        {
            foreach (var v in vannes) v.Set();
            vannes.Clear();
            ecouteur?.Close();
            ecouteur = null;
            if (hote != null) Object.DestroyImmediate(hote);
            demandes.Clear();
            I18nCatalog.Oublier();
        }

        /// <summary>Serveur local. `repondre` reçoit « MÉTHODE chemin », le rang de cette demande et la requête ; `demandes` les garde.</summary>
        private string Servir(System.Func<string, int, HttpListenerRequest, (int statut, string corps)> repondre)
        {
            LogAssert.ignoreFailingMessages = true;   // les routes non servies répondent 503
            var libre = new TcpListener(IPAddress.Loopback, 0);
            libre.Start();
            string url = "http://127.0.0.1:" + ((IPEndPoint)libre.LocalEndpoint).Port;
            libre.Stop();
            var l = new HttpListener();
            l.Prefixes.Add(url + "/");
            l.Start();
            ecouteur = l;
            void Suivante() { try { l.BeginGetContext(Recevoir, null); } catch (System.Exception) { } }   // écouteur fermé : fin du test
            void Recevoir(System.IAsyncResult ar)
            {
                try
                {
                    HttpListenerContext ctx = l.EndGetContext(ar);
                    Suivante();
                    string demande = ctx.Request.HttpMethod + " " + ctx.Request.Url.AbsolutePath;
                    int rang;
                    lock (demandes) { demandes.Add(demande); rang = demandes.Count(d => d == demande); }
                    (int statut, string corps) = repondre(demande, rang, ctx.Request);
                    byte[] octets = System.Text.Encoding.UTF8.GetBytes(corps ?? "");
                    ctx.Response.StatusCode = statut;
                    ctx.Response.OutputStream.Write(octets, 0, octets.Length);
                    ctx.Response.Close();
                }
                catch (System.Exception) { }   // une réponse perdue se voit au test
            }
            Suivante();
            return url;
        }

        private int Recues(string demande) { lock (demandes) return demandes.Count(d => d == demande); }

        private BuildingCardController Monter(string url)
        {
            if (hote != null) Object.DestroyImmediate(hote);
            hote = new GameObject("FicheHost", typeof(RectTransform), typeof(Canvas));
            var fiche = hote.AddComponent<BuildingCardController>();
            fiche.enabled = false;   // pas de `Start` : il se connecterait
            fiche.SetBaseUrl(url);
            fiche.SetMountParent(hote.transform);
            fiche.BuildingId = "b";
            return fiche;
        }

        private static (int, string) Labo(string id) => (200, Corps("\"building\":\"" + id
            + "\",\"setup_state\":\"OPERATIONAL\",\"operational\":true,\"operational_type\":\"specialized_lab\""));
        private static (int, string) ListeDesLieux(bool duVerre, string offre) => (200, Corps(Noms + ",\"venues\":[" + (duVerre
            ? "{\"glass_venue_building_id\":\"b\",\"appointment_id\":\"\",\"sale_quote_cents\":\"" + offre + "\"}" : "") + "]"));
        private static (int, string) RendezVous(bool honore) => (200, Corps("\"appointment_id\":\"a-1\",\"status\":\""
            + (honore ? "HONORED\",\"payout_cents\":8000" : "SCHEDULED\"")));
        private static (int, string) Vente() => (200, Corps("\"honored\":true,\"payout_cents\":8000,\"cash_cents_after\":\"88000\""));

        private static string Statut(BuildingCardController f) =>
            f.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true).Last(t => t.name == "ActionStatus").text;

        private static IEnumerator Jusqua(System.Func<bool> condition)
        {
            float fin = Time.realtimeSinceStartup + 20f;
            while (!condition() && Time.realtimeSinceStartup < fin) yield return null;
            Assert.IsTrue(condition(), "délai dépassé");
        }

        // Serveur local : deux refus 409 puis une vente. Le back mémorise un 409 sous sa clé : la même clé rejouée ne vendrait jamais.
        [UnityTest]
        [Category("AshLuxury")]
        public IEnumerator Honorer_Apres409_AutreCle_PuisLaVenteDitLeMontantRendu_EtLeSoldeEstRelu()
        {
            var cles = new List<string>();
            var fiche = Monter(Servir((demande, rang, requete) =>
            {
                bool vendu;
                lock (cles) vendu = cles.Count > 2;
                switch (demande)
                {
                    case "POST /v1/operational/appointment/a-1/honor":
                        lock (cles)
                        {
                            cles.Add(requete.Headers[MafiaCleanCity.ClientHttp.EnTeteIdempotence]);
                            return cles.Count < 3 ? (409, "{}") : Vente();
                        }
                    case "GET /v1/operational/building/b": return Labo("b");
                    case "GET /v1/operational/appointments": return ListeDesLieux(true, vendu ? "" : "10000");
                    case "GET /v1/operational/appointment/a-1": return RendezVous(vendu);
                    case "GET /v1/economy/wallet":
                        return (200, Corps("\"cash_cents\":\"" + (vendu ? "88000" : "80000") + "\",\"wallet_band\":\"FLUSH\""));
                    default: return (503, null);
                }
            }));

            yield return fiche.LoadBuilding("b");
            fiche.AppointmentId = "a-1";
            yield return fiche.LoadBuilding("b");
            yield return fiche.HonorAppointment();
            Assert.AreEqual(409, fiche.LastActionOutcome.HttpStatus);
            yield return fiche.HonorAppointment();
            Assert.AreEqual(2, cles.Count);
            Assert.IsFalse(string.IsNullOrEmpty(cles[0]));
            Assert.AreNotEqual(cles[0], cles[1], "après un 409, le second appui envoie une autre clé");

            yield return fiche.HonorAppointment();
            yield return null;
            Assert.AreEqual("88000", fiche.SoldeCents, "le solde est relu après la vente");
            Assert.AreEqual("HONORED", fiche.CurrentAppointment?.status);
            Assert.AreEqual(BuildingCardController.LigneDeVente(fiche.LastActionOutcome, "10000"), Statut(fiche), "la phrase survit à la relecture");
        }

        // « Prendre rendez-vous » par son bouton, catalogue anglais : un seul POST pour deux touchers, l'écrin s'ouvre ; puis le refus.
        [UnityTest]
        [Category("AshLuxury")]
        public IEnumerator Reserver_DeuxTouchers_UnSeulPost_LEcrinSOuvre_PuisRefus_PhrasesAnglaises()
        {
            I18nCatalog.ChargerPourTest("en", new Dictionary<string, string>
            {
                ["building.bloc.un_rendez_vous_est_pris"] = "An appointment is booked",
                ["building.bloc.impossible_de_reserver"] = "Cannot book",
            });
            bool refuser = false;
            string envoye = null;
            string url = Servir((demande, rang, requete) =>
            {
                bool tente = Recues("POST /v1/operational/appointment") > 0;
                switch (demande)
                {
                    case "POST /v1/operational/appointment":
                        using (var lecteur = new StreamReader(requete.InputStream)) envoye = lecteur.ReadToEnd();
                        return refuser ? (422, "{}") : (201, Corps("\"appointment_id\":\"a-1\""));
                    case "GET /v1/operational/building/b": return Labo("b");
                    case "GET /v1/operational/appointments": return ListeDesLieux(!(refuser && tente), "10000");
                    case "GET /v1/operational/appointment/a-1": return RendezVous(false);
                    default: return (503, null);
                }
            });

            var fiche = Monter(url);
            yield return fiche.LoadBuilding("b");
            yield return null;
            Button prendre = fiche.GetComponentsInChildren<Button>(true).Single(b => b.name == "Action_prendre_rendez_vous");
            prendre.onClick.Invoke();
            prendre.onClick.Invoke();
            yield return Jusqua(() => !fiche.GesteEnVol && fiche.CurrentAppointment != null && Statut(fiche) != "");
            yield return null;
            Assert.AreEqual(1, Recues("POST /v1/operational/appointment"), "le verrou : un seul envoi");
            StringAssert.Contains("\"glass_venue_building_id\":\"b\"", envoye);
            Assert.AreEqual("a-1", fiche.AppointmentId, "l'id rendu est suivi");
            Assert.IsTrue(fiche.GetComponentsInChildren<Transform>(true).Any(t => t.name == "EcrinAsh"), "l'écrin s'ouvre");
            Assert.AreEqual("An appointment is booked", Statut(fiche));

            refuser = true;
            lock (demandes) demandes.Clear();
            fiche = Monter(url);
            yield return fiche.LoadBuilding("b");
            yield return null;
            fiche.GetComponentsInChildren<Button>(true).Single(b => b.name == "Action_prendre_rendez_vous").onClick.Invoke();
            yield return Jusqua(() => !fiche.GesteEnVol);
            yield return null;
            Assert.AreEqual("Cannot book.", Statut(fiche));
            Assert.IsNull(fiche.AppointmentId);
            string ailleurs = BuildingCardController.PhraseHorsDuVerre(new[] { "Verre Un", "Verre Deux" });
            Assert.IsTrue(fiche.RenderedTexts.Contains(ailleurs), "la fiche relue montre la cause");
        }

        // La réponse tardive (modèle F5d) : la demande de « b » est retenue, « b2 » s'ouvre, puis la réponse arrive.
        [UnityTest]
        [Category("AshLuxury")]
        public IEnumerator VenteTardive_RienSurLAutreFiche() => ReponseTardive("POST /v1/operational/appointment/a-1/honor", 1);

        // … et quand c'est la RELECTURE d'après le geste qui traîne (le second portefeuille) : la phrase n'est pas reposée.
        [UnityTest]
        [Category("AshLuxury")]
        public IEnumerator RelectureTardive_RienSurLAutreFiche() => ReponseTardive("GET /v1/economy/wallet", 2);

        private IEnumerator ReponseTardive(string retenue, int rangRetenu)
        {
            var vanne = new System.Threading.ManualResetEventSlim(false);
            vannes.Add(vanne);
            var fiche = Monter(Servir((demande, rang, requete) =>
            {
                if (demande == retenue && rang == rangRetenu) vanne.Wait(8000);   // sous le délai du client (10 s)
                switch (demande)
                {
                    case "POST /v1/operational/appointment/a-1/honor": return Vente();
                    case "GET /v1/operational/building/b": return Labo("b");
                    case "GET /v1/operational/building/b2": return Labo("b2");
                    case "GET /v1/operational/appointments": return ListeDesLieux(true, "10000");
                    case "GET /v1/operational/appointment/a-1": return RendezVous(false);
                    case "GET /v1/economy/wallet": return (200, Corps("\"cash_cents\":\"80000\",\"wallet_band\":\"FLUSH\""));
                    default: return (503, null);
                }
            }));
            yield return fiche.LoadBuilding("b");
            fiche.AppointmentId = "a-1";
            fiche.StartCoroutine(fiche.HonorAppointment());
            yield return Jusqua(() => Recues(retenue) == rangRetenu);
            yield return fiche.LoadBuilding("b2");
            Assert.IsTrue(fiche.GesteEnVol, "témoin : le geste de « b » est encore en vol");
            vanne.Set();
            yield return Jusqua(() => !fiche.GesteEnVol);
            yield return null;
            Assert.AreEqual("b2", fiche.BuildingId, "la fiche n'est pas ramenée sur « b »");
            Assert.AreEqual("b2", fiche.CurrentCard?.building);
            Assert.AreEqual(1, Recues("GET /v1/operational/building/b2"), "aucune relecture de « b2 » pour le geste de « b »");
            Assert.AreEqual("", Statut(fiche), "aucune phrase de « b » sur « b2 »");
        }
    }
}
