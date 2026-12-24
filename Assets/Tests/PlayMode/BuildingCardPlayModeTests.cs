using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using MafiaCleanCity.Operational;
using Debug = UnityEngine.Debug;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Operational.Tests
{
    // E2E (charter 27: NO MOCK). Drives the real BuildingCardController against the live
    // dockerized stack (Traefik @ http://localhost). It:
    //   1. runs Tools/seed_operational_demo.mjs (via Process) and parses its stdout JSON
    //      to DISCOVER the demo creds + the lab/front_shop building ids (ids change every
    //      run — never hard-coded);
    //   2. signs in via AuthClient → Bearer;
    //   3. loads the Building Card projection for the lab and asserts the rendered bands
    //      reflect the live projection (setup_state=OPERATIONAL, operational=true,
    //      operational_type=lab);
    //   4. triggers per-type lab actions — Order Pyralin (genuinely 2xx) and Start Cook
    //      (well-formed call; the endpoint wiring is what's asserted) — and asserts the
    //      client hit the correct endpoints;
    //   5. asserts NO raw scalar leaks client-side (only bands / strings / booleans).
    public class BuildingCardPlayModeTests
    {
        private GameObject controllerGo;

        // Discovered from the seeder's stdout (see RunSeeder).
        private static string demoEmail;
        private static string demoPassword;
        private static string labId;
        private static string frontShopId;
        private static string safehouseId;
        private static bool seeded;

        // Capture déclarée `RepliLitteral` : aucun bundle ne doit traîner d'une classe précédente.
        [SetUp] public void SansCatalogue() => MafiaCleanCity.I18n.I18nCatalog.Oublier();

        [TearDown]
        public void TearDown()
        {
            if (controllerGo != null) Object.Destroy(controllerGo);
        }

        // Seed THIS fixture's precondition immediately before its tests run (NUnit guarantees
        // OneTimeSetUp fires after any prior fixture completes and before this fixture's first
        // test). The operational seeder deletes + recreates this player's buildings with new ids,
        // so seeding here — rather than lazily in the first test body — makes the seed→use atomic
        // per fixture and the full PlayMode suite order-independent (a sibling op fixture's re-seed
        // can never invalidate the ids THIS fixture loads, because they're re-seeded + re-cached
        // right before this fixture runs).
        [OneTimeSetUp]
        public void OneTimeSeed()
        {
            seeded = false; // force a fresh seed for this fixture (don't reuse a sibling's stale ids).
            RunSeeder();
        }

        // -------- run the operational seeder + parse its printed ids --------

        private static void RunSeeder()
        {
            if (seeded) return;

            string repoRoot = FindRepoRoot();
            Assert.IsNotNull(repoRoot, "could not locate the Unity repo root (Tools/seed_operational_demo.mjs)");

            // The Unity Editor process does not inherit the login-shell PATH (no nvm shims),
            // so "node" is not resolvable by name. Resolve an absolute node binary.
            string nodeBin = ResolveNode();
            Assert.IsNotNull(nodeBin, "could not locate a 'node' binary (checked PATH, nvm, common dirs)");

            var psi = new ProcessStartInfo
            {
                FileName = nodeBin,
                Arguments = "Tools/seed_operational_demo.mjs",
                WorkingDirectory = repoRoot,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            // Ensure node's own dir is on PATH for any child it spawns.
            string nodeDir = Path.GetDirectoryName(nodeBin);
            string existingPath = Environment.GetEnvironmentVariable("PATH") ?? "";
            if (!string.IsNullOrEmpty(nodeDir) && !existingPath.Contains(nodeDir))
                psi.EnvironmentVariables["PATH"] = nodeDir + Path.PathSeparator + existingPath;

            string stdout, stderr;
            using (var proc = Process.Start(psi))
            {
                stdout = proc.StandardOutput.ReadToEnd();
                stderr = proc.StandardError.ReadToEnd();
                proc.WaitForExit(180000);
                Assert.IsTrue(proc.HasExited, "seeder did not finish within 180s");
                Assert.AreEqual(0, proc.ExitCode, $"seeder failed (exit {proc.ExitCode}). stderr:\n{stderr}");
            }

            // The seeder prints, after a marker, a JSON block with creds + building ids.
            const string marker = "=== OPERATIONAL DEMO SEEDED ===";
            int idx = stdout.IndexOf(marker, StringComparison.Ordinal);
            Assert.Greater(idx, -1, $"seeder marker not found in stdout. stdout tail:\n{Tail(stdout)}");
            string json = stdout.Substring(idx + marker.Length);

            // JsonUtility can't parse the nested seeder JSON cleanly (it has a flat-ish but
            // nested shape); pull the fields we need with anchored regexes on the raw JSON.
            demoEmail = ExtractString(json, "email");
            demoPassword = ExtractString(json, "password");
            labId = ExtractString(json, "lab");
            frontShopId = ExtractString(json, "front_shop");
            safehouseId = ExtractString(json, "safehouse_id");

            Assert.IsFalse(string.IsNullOrEmpty(demoEmail), "discovered demo email");
            Assert.IsFalse(string.IsNullOrEmpty(demoPassword), "discovered demo password");
            Assert.IsTrue(IsUuid(labId), $"discovered lab uuid (got '{labId}')");
            Assert.IsTrue(IsUuid(frontShopId), $"discovered front_shop uuid (got '{frontShopId}')");
            Assert.IsTrue(IsUuid(safehouseId), $"discovered safehouse uuid (got '{safehouseId}')");

            Debug.Log($"[BuildingCardE2E] seeded — lab={labId} front_shop={frontShopId} safehouse={safehouseId} email={MafiaCleanCity.CityMap.DemoIdentityResolver.Empreinte(demoEmail)}");
            seeded = true;
        }

        private static string FindRepoRoot()
        {
            // dataPath is <repo>/Assets — walk up to the dir containing Tools/seed_operational_demo.mjs.
            DirectoryInfo dir = new DirectoryInfo(Application.dataPath);
            for (int i = 0; i < 6 && dir != null; i++)
            {
                if (File.Exists(Path.Combine(dir.FullName, "Tools", "seed_operational_demo.mjs")))
                    return dir.FullName;
                dir = dir.Parent;
            }
            return null;
        }

        // Resolve an absolute path to a node binary. The Editor doesn't inherit the login
        // shell's PATH, so we probe: $PATH entries, a NODE env override, nvm versions, and
        // common install dirs. Returns null if none found.
        private static string ResolveNode()
        {
            string fromEnv = Environment.GetEnvironmentVariable("NODE_BIN");
            if (!string.IsNullOrEmpty(fromEnv) && File.Exists(fromEnv)) return fromEnv;

            // 1) anything already on PATH.
            string path = Environment.GetEnvironmentVariable("PATH") ?? "";
            foreach (string dir in path.Split(Path.PathSeparator))
            {
                if (string.IsNullOrEmpty(dir)) continue;
                string candidate = Path.Combine(dir, "node");
                if (File.Exists(candidate)) return candidate;
            }

            string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

            // 2) nvm — pick the lexically-greatest version dir that has bin/node.
            string nvmVersions = Path.Combine(home, ".nvm", "versions", "node");
            if (Directory.Exists(nvmVersions))
            {
                string best = Directory.GetDirectories(nvmVersions)
                    .Select(d => Path.Combine(d, "bin", "node"))
                    .Where(File.Exists)
                    .OrderBy(p => p, StringComparer.Ordinal)
                    .LastOrDefault();
                if (best != null) return best;
            }

            // 3) common fixed locations.
            foreach (string c in new[]
                     {
                         "/usr/local/bin/node",
                         "/usr/bin/node",
                         "/bin/node",
                         Path.Combine(home, ".local", "bin", "node"),
                     })
            {
                if (File.Exists(c)) return c;
            }

            return null;
        }

        // Pull "key": "value" from the seeder's printed JSON (string values only).
        private static string ExtractString(string json, string key)
        {
            var m = Regex.Match(json, "\"" + Regex.Escape(key) + "\"\\s*:\\s*\"([^\"]*)\"");
            return m.Success ? m.Groups[1].Value : null;
        }

        private static bool IsUuid(string s) =>
            !string.IsNullOrEmpty(s) &&
            Regex.IsMatch(s, "^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$");

        private static string Tail(string s) => s.Length <= 600 ? s : s.Substring(s.Length - 600);

        // ------------------------------------------------------------ the test --

        // ⛔ L'ÉCHÉANCE D'ENTRETIEN EST UN COMPTE DE JOURS SERVI, PAS UN SCALAIRE BRUT (2026-09-23) : depuis 1eadfd3f (02/09), ② dit
        //    `days_until_maintenance_due` en mots — « Dans N j », « En retard de N j » (`BuildingCardController.EcheanceLabel`). Cette
        //    garde est plus ancienne, et le test ne tournait sous aucun filtre (TD-490) : elle a rougi le 23/09 06:48 sur « Dans 30 j ».
        //    Exemption ÉTROITE, ces deux formes EXACTES ; tout autre nombre nu reste un rouge.
        // `internal` : la même exemption sert à la garde d'AshLuxury (même fiche ②, même ligne d'entretien) — une source.
        internal static bool EcheanceEnJours(string t) =>
            Regex.IsMatch(t, @"^(Dans \d+ j|En retard de \d+ j)$");

        // Montants à l'écran (design 2026-12-23) : l'échéance avec son devis, le pot avec son montant, le cran du transfert — par ÉGALITÉ
        // avec la phrase que la fiche compose.
        // Prix exacts : la fiche ② dit des montants SERVIS — le prix avant le geste (commande, réparation, montée de palier), le solde après.
        // Exemption par ÉGALITÉ avec ces phrases composées des valeurs lues, jamais « tout texte qui contient un montant ».
        internal static bool MontantAttendu(string t, BuildingCardController fiche)
        {
            BuildingCardDto carte = fiche.CurrentCard;
            if (carte != null && (t == BuildingCardController.LigneEntretien(carte) || t == BuildingCardController.LigneEnDepot(carte))) return true;
            if (t == BuildingCardController.LigneMontantDuTransfert(fiche.TransferAmountCents)) return true;
            string prix = MafiaCleanCity.Shell.Argent.Servi(fiche.CurrentPrecursors?.order_cost_cents_for_ten_units);
            if (prix != null && t == BuildingCardController.PhraseDuPrix(prix)) return true;
            if (carte != null && (EstLeDevis(t, "Réparer", carte.repair_cost_cents)
                || EstLeDevis(t, "Agrandir le labo", carte.next_tier_upgrade_cost_cents)
                || EstLeDevis(t, "Agrandir le relais", carte.next_tier_upgrade_cost_cents)
                || EstLeDevis(t, "Agrandir la banque", carte.next_tier_upgrade_cost_cents)
                || EstLeDevis(t, BuildingCardController.LibelleEntretien, carte.maintenance_cost_cents)
                || EstLeDevis(t, BuildingCardController.LibelleEntretienMaintenant, carte.maintenance_cost_cents))) return true;
            // Ash : l'offre de la liste et le montant reçu, par égalité avec la phrase composée
            if (fiche.CurrentVentesAsh?.venues != null && fiche.CurrentVentesAsh.venues.Any(v =>
                    MafiaCleanCity.Shell.Argent.Servi(v.sale_quote_cents) is string offre && t == BuildingCardController.PhraseDOffre(offre))) return true;
            if (fiche.CurrentAppointment?.payout_cents > 0   // 0 = absent : « payé 0 € » n'est pas un montant attendu
                && MafiaCleanCity.Shell.Argent.Servi(fiche.CurrentAppointment.payout_cents.ToString(System.Globalization.CultureInfo.InvariantCulture)) is string paye
                && t == BuildingCardController.PhraseVenteEncaissee(paye)) return true;
            ActionOutcome o = fiche.LastActionOutcome;
            // la ligne de statut d'une vente d'Ash : sans, puis avec « le prix a changé » (l'offre d'avant n'est plus lisible ici)
            if (o != null && o.Ok && o.RecuCents != null
                && (t == BuildingCardController.LigneDeVente(o, o.RecuCents) || t == BuildingCardController.LigneDeVente(o, "0"))) return true;
            return o != null && o.Ok && o.SoldeApresCents != null
                && (t == BuildingCardController.LigneDeCommande(o)
                    || new[] { "Cuisson lancée", "Réparation lancée", "Labo agrandi", "Relais agrandi", "Banque agrandie", BuildingCardController.PhraseEntretienProgramme }
                        .Any(succes => t == BuildingCardController.LigneDAction(o, succes, "")));
        }

        private static bool EstLeDevis(string t, string libelle, string centimesServis) =>
            MafiaCleanCity.Shell.Argent.Servi(centimesServis) != null && t == MafiaCleanCity.Shell.Argent.Suivi(libelle, centimesServis);

        [UnityTest]
        [Category("FicheOperationnelle")]   // TD-490 (2026-09-23) : sans catégorie, aucun filtre ne le lançait — sur la MÉTHODE (la classe emporterait la capture Screenshot)
        public IEnumerator LoadsLabCard_RendersBands_AndWiresPerTypeActions()
        {
            RunSeeder();

            controllerGo = new GameObject("BuildingCardController");
            var controller = controllerGo.AddComponent<BuildingCardController>();
            controller.BuildingId = ""; // we drive the load manually after wiring the right creds
            // The controller signs in with its own demo creds; the seeder seeds the SAME
            // operational demo player (operational_demo@example.test), so the default creds match.

            // 1) sign in (REUSE AuthClient inside the controller).
            float elapsed = 0f;
            yield return controller.SignIn();
            while (!controller.IsAuthenticated && controller.AuthError == null && elapsed < 20f)
            {
                elapsed += Time.deltaTime; yield return null;
            }
            Assert.IsNull(controller.AuthError, $"sign-in errored: {controller.AuthError}");
            Assert.IsTrue(controller.IsAuthenticated, "controller signed in (Bearer acquired)");

            // 2) load the LAB building card and assert the rendered bands match the live projection.
            yield return controller.LoadBuilding(labId);
            Assert.IsNull(controller.CardError, $"card load errored: {controller.CardError}");
            Assert.IsTrue(controller.CardLoaded, "building card loaded");

            BuildingCardDto card = controller.CurrentCard;
            Assert.IsNotNull(card, "card projection parsed");
            Assert.AreEqual(labId, card.building, "card is for the lab we requested");
            Assert.AreEqual("OPERATIONAL", card.setup_state, "seeded lab is OPERATIONAL");
            Assert.IsTrue(card.operational, "operational flag true");
            Assert.AreEqual("lab", card.operational_type, "operational_type is lab");
            Assert.AreEqual("WEAK", card.cover_band, "seeded cover_band is WEAK");

            // The UI reflects it: the rendered texts include the type + the OPERATIONAL band label.
            var texts = controller.RenderedTexts;
            // ⛔ Épingles relues dans le code du 2026-09-23 (TD-490) — elles étaient restées en anglais derrière la traduction de ② :
            //    type, mise en place et couverture DÉLÉGUÉS à leurs résolveurs (ce que l'écran rend, catalogue amorcé ou non),
            //    « oui » pour en service (BuildingCardController:643, aucun résolveur).
            Assert.IsTrue(texts.Any(t => t.Contains(BuildingCardController.TypeLabel("lab"))), "le type du labo est rendu");
            // ⛔ AMENDÉ (26/09) : les rangées « Mise en place / En service / Couverture » ne sont PAS une attente de cette jambe
            //    réseau — depuis 4ab3abcf (pupitre du labo, maquette ② cadres 45-47), un labo dont la route `lab` répond montre le
            //    PUPITRE À LA PLACE, et c'est la DONNÉE du compte qui choisit la branche. Les deux rendus sont épinglés hors réseau
            //    (FicheLaboRangeesPlayModeTests L1/L2) ; ici, la donnée (ci-dessus) et le type rendu suffisent.

            // 5) NO raw scalar client-side: every rendered string is a band/label/glyph/bool —
            //    nothing should be a bare number (cents/grams/ticks/heat/purity). The only
            //    digits we allow are inside the labels we explicitly chose (none here) — assert
            //    no token is a pure integer/decimal.
            foreach (string t in texts)
            {
                if (EcheanceEnJours(t) || MontantAttendu(t, controller)) continue;   // jours servis en mots ; montants servis
                Assert.IsFalse(Regex.IsMatch(t, @"(?<![A-Za-z])\d+(\.\d+)?(?![A-Za-z])"),
                    $"no raw scalar may be shown client-side, but rendered text was: '{t}'");
            }

            // 4a) per-type LAB action — Order Pyralin. This is genuinely arrangeable as a 2xx:
            //     ordering precursors always succeeds (201) regardless of current stock.
            // ② lot 2 : le précurseur commandé est celui que le back SERT pour ce labo (`precursors?building_id`), plus « PYRALIN »
            // écrit dans le client.
            Assert.IsNotNull(controller.CurrentPrecursors, "le labo a lu son étagère (`precursors?building_id`)");
            yield return controller.LoadBuilding(labId);   // le cours bouge : le devis se relit juste avant l'appui
            string devis = controller.CurrentPrecursors.order_cost_cents_for_ten_units;
            Assert.IsNotEmpty(devis, "le back sert le devis des 10 unités");
            yield return controller.OrderPrecursor(controller.CurrentPrecursors.precursor_type, BuildingCardController.UnitesDuPupitre);
            ActionOutcome order = controller.LastActionOutcome;
            Assert.IsNotNull(order, "order action produced an outcome");
            StringAssert.Contains("/v1/operational/precursors/order", order.Endpoint, "order hit the right endpoint");
            Assert.IsTrue(order.Ok, $"Order Pyralin should succeed (2xx). Got http={order.HttpStatus} msg={order.Message}");
            Assert.IsTrue(IsUuid(order.ResultId), $"order returned an order_id uuid (got '{order.ResultId}')");
            Assert.AreEqual(devis, order.DebitCents, "le montant annoncé avant == le montant débité (marché inchangé)");
            Assert.IsNotNull(order.SoldeApresCents, "le solde après est servi");

            // 4b) per-type LAB action — Start Cook. The wiring is the point: the client must hit
            //     POST /v1/operational/lab/:id/cook. In the demo's terminal state the cook returns
            //     a well-formed 409 (insufficient just-ordered-not-yet-arrived stock) — that still
            //     proves the action→endpoint wiring (and the readable-error mapping, F2).
            yield return controller.StartCook();
            ActionOutcome cook = controller.LastActionOutcome;
            Assert.IsNotNull(cook, "cook action produced an outcome");
            StringAssert.Contains($"/v1/operational/lab/{labId}/cook", cook.Endpoint, "cook hit the right lab endpoint");
            // Either a genuine 2xx, or a well-formed 4xx (NOT a transport/0 failure).
            Assert.IsTrue(cook.HttpStatus >= 200 && cook.HttpStatus < 500,
                $"cook produced a well-formed HTTP response (got {cook.HttpStatus})");
            if (!cook.Ok)
                Assert.IsFalse(string.IsNullOrEmpty(cook.Message), "a failed cook still carries a readable message (F2)");

            Debug.Log($"[BuildingCardE2E] order={order} cook={cook}");
        }

        // A focused, fast guard: the card endpoint is JWT-gated (unauth → not OK).
        [UnityTest]
        [Category("FicheOperationnelle")]   // TD-490 (2026-09-23) : sans catégorie, aucun filtre ne le lançait — sur la MÉTHODE (la classe emporterait la capture Screenshot)
        public IEnumerator BuildingCard_WithoutToken_DoesNotLoad()
        {
            var client = new BuildingCardClient();
            BuildingCardDto dto = null;
            long errCode = 0;
            yield return client.GetBuildingCard("00000000-0000-4000-8000-000000000000", null,
                d => dto = d, (code, msg) => errCode = code);

            Assert.IsNull(dto, "no projection unauthenticated");
            Assert.AreNotEqual(200, errCode, "unauthenticated building-card fetch is rejected");
        }

        // Renders the lab card with live data and writes a screenshot to
        // Assets/Screenshots/building_card.png. Categorised so it only runs on demand
        // (it draws a real frame + flushes a PNG asynchronously).
        [UnityTest]
        [Category("Screenshot")]
        public IEnumerator CaptureBuildingCardScreenshot()
        {
            RunSeeder();

            controllerGo = new GameObject("BuildingCardController");
            var controller = controllerGo.AddComponent<BuildingCardController>();

            yield return controller.SignIn();
            Assert.IsTrue(controller.IsAuthenticated, $"signed in (authErr={controller.AuthError})");

            yield return controller.LoadBuilding(labId);
            Assert.IsTrue(controller.CardLoaded, $"card loaded (err={controller.CardError})");

            // Let the canvas lay out + draw a couple of frames.
            for (int i = 0; i < 3; i++) yield return null;

            string dir = Path.Combine(Application.dataPath, "Screenshots");
            Directory.CreateDirectory(dir);
            string path = Path.Combine(dir, "building_card.png");
            if (File.Exists(path)) File.Delete(path);

            MafiaCleanCity.Tests.LangueDeCapture.VerifierLaLangue(MafiaCleanCity.Tests.Langue.RepliLitteral, path);
            ScreenCapture.CaptureScreenshot(path);

            // CaptureScreenshot writes on a later frame; wait for the file to materialise.
            float waited = 0f;
            while (!File.Exists(path) && waited < 10f) { waited += Time.deltaTime; yield return null; }
            // A final settle frame so the PNG is fully flushed.
            yield return null;

            Assert.IsTrue(File.Exists(path), $"screenshot written to {path}");
            Debug.Log($"[BuildingCardE2E] screenshot → {path}");
        }
    }
}
