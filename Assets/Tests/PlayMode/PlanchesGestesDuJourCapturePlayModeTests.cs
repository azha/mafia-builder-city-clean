using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using MafiaCleanCity.CityMap;
using MafiaCleanCity.Operational;
using MafiaCleanCity.Shell;
using MafiaCleanCity.Shell.Tests;
using MafiaCleanCity.Tests;
using ListeTests = MafiaCleanCity.CityMap.Tests.ListeDefilantePlayModeTests;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Capture.Tests
{
    // PLANCHES DES GESTES DU JOUR (CLIENT-1, 21/12 ; demandé par f2 pour les juges de fin d'écran des lots 2 à 5) — sur le modèle de `PlanchesParEcranCapturePlayModeTests` :
    // un compte NEUF (`POST /v1/auth/signup`), le vrai shell calme, puis QUATRE états que ce compte ne peut pas montrer seul, chacun photographié aux deux résolutions portrait
    // (1080×2400, le téléphone visé ; 1080×1920, l'art natif) par `CaptureSousShell.CapturerLeShell`, chaque fichier SIGNÉ `c<HEAD client>_b<X-Server-Build>` (`MAFIA_CAPTURE_HEAD`, `/v1/health`) :
    //   J01a/J01b  ① l'achat du local : l'entrée « acheter un local » seule (avant), puis le panneau ouvert (après)           — `DistrictInteriorScreenController`, intérieur FABRIQUÉ
    //   J02        ㉙ la ligne Rival « indicateur · tension » sous le sous-titre des quatre familles                            — `ConflitScreenController.RendrePourTest`, rivaux FABRIQUÉS
    //   J03        ㊱ le pied « La prendre / Plus tard » d'une carte abordable                                                  — `HorizonScreenController.RendrePourTest`, flux FABRIQUÉ
    //   J04a/J04b  ㊵ la feuille « où accrocher cette étape », ouverte puis une rangée choisie (« Accrocher ici », jamais confirmée) — `FiliereScreenController.RendrePourTest`, chaîne FABRIQUÉE
    // ⚠️ L'ÉTAT est DIT au journal (`journal.tsv`, colonne « état ») : « données FABRIQUÉES, compte neuf ». Un compte neuf n'a ni local à acheter, ni rival servi, ni carte d'horizon, ni filière
    // allongeable : ce sont les mises en scène des GESTES (forme, place, mots du bundle SERVI), pas des états servis ni la balance du jeu. Le cadre de référence est NOMMÉ à côté (`Tools/juge-visuel/INDEX.md`),
    // et « aucun cadre nommé » est dit quand l'INDEX n'en a pas pour le geste neuf — jamais un numéro inventé.
    // Chaque état est monté en surimpression (`MonterLocataireEnSurimpression<T>`), le corps FABRIQUÉ est posé DANS LA FRAME DU MONTAGE (avant le `Start()` du locataire, qui sinon charge le compte
    // neuf par le réseau et efface la mise en scène), et le shell est RAMENÉ À LA CARTE entre deux états (la pile de surimpressions se vide comme `AccueilCanon.RouvrirParEmpire`).
    // Un échec de montage s'écrit au journal (« ÉCHEC… ») et le parcours CONTINUE ; le test rougit en fin de parcours (`echecsNotes`).
    // ⚠️ ① est monté en surimpression, pas par `EnterDistrict` : (1) les marges du chrome sont posées à la main comme `EnterDistrict` les pose (zone sûre de l'éditeur = 0) ; (2) `CapturerLeShell` ne
    // recuit le district que si `LastFetch != null`, ce qu'un `Render(dto)` fabriqué ne pose jamais — le recuit est donc fait ICI, dans `avantRendu` (marges relues, `Render`, panneau rouvert : `Render` l'oublie).
    // Sortie : `MAFIA_PLANCHES_SORTIE` si posée, sinon `Logs/planches-gestes-du-jour/<horodatage>/` — JAMAIS dans `Assets/`. Cible : `MAFIA_PARCOURS_BACK_URL` (mêmes gardes, `CibleDuParcours`).
    // ⚠️ Catégorie PROPRE de la famille capture (`ClichePlanchesGestes`), hors du filtre MafiaCI ; elle se lance nommément, sur la pile dev, et crée un compte à chaque exécution.
    [MafiaCleanCity.Tests.PhotoSansEntree]
    public class PlanchesGestesDuJourCapturePlayModeTests
    {
        private const string MotDePasse = "gestes-neuf-pw";
        private const string VariableSortie = "MAFIA_PLANCHES_SORTIE";
        private const string VariableCible = "MAFIA_PARCOURS_BACK_URL";
        private const string Fabrique = "données FABRIQUÉES, compte neuf — ";
        private static readonly (int largeur, int hauteur)[] Resolutions = { (1080, 2400), (1080, 1920) };
        private static int callsignSeq;

        private GameObject shellGo;
        private AppShell shell;
        private string dossier, journal, urlAvant, signature;
        /// <summary>Chaque `Noter` dont l'état commence par « ÉCHEC » : le test rougit en fin de parcours (un ÉCHEC noté au journal n'est pas un vert).</summary>
        private readonly List<string> echecsNotes = new List<string>();
        /// <summary>Les listes qui débordent à la résolution de capture sans que le défilement atteigne leur bout (contenu INATTEIGNABLE).</summary>
        private readonly List<string> trous = new List<string>();

        [SetUp] public void SetUp() { echecsNotes.Clear(); trous.Clear(); urlAvant = CibleDuParcours.Appliquer(System.Environment.GetEnvironmentVariable(VariableCible)); MafiaCleanCity.I18n.I18nCatalog.EpinglerLaLangue("fr"); }

        [TearDown]
        public void TearDown()
        {
            DemoIdentityResolver.SortirModeCapture(GetType().Name);
            if (shell != null && shell.ShellCanvas != null) Object.DestroyImmediate(shell.ShellCanvas.gameObject);
            if (shellGo != null) Object.DestroyImmediate(shellGo);
            shell = null; shellGo = null;
            LogAssert.ignoreFailingMessages = false;
            MafiaCleanCity.I18n.I18nCatalog.Oublier();   // TD-576 : le shell amorce le catalogue, la classe le rend
            MafiaCleanCity.I18n.I18nCatalog.LeverLEpingle();
            MafiaCleanCity.I18n.I18nCatalog.LocaleVoulue = "en";
            CibleDuParcours.Restaurer(urlAvant);
        }

        /// <summary>P0 + P1 : le dossier de sortie, un compte NEUF, le shell ouvert et calme (même corps que `PlanchesParEcranCapturePlayModeTests.Ouvrir`).</summary>
        private IEnumerator Ouvrir()
        {
            string sortie = System.Environment.GetEnvironmentVariable(VariableSortie);
            dossier = !string.IsNullOrWhiteSpace(sortie) ? sortie.Trim()
                : Path.Combine("Logs", "planches-gestes-du-jour", System.DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
            Directory.CreateDirectory(dossier);
            journal = Path.Combine(dossier, "journal.tsv");
            if (!File.Exists(journal)) File.WriteAllText(journal, "pas\técran\tétat\tréférence\n");
            Debug.Log($"[PLANCHES-GESTES] planches et journal → {Path.GetFullPath(dossier)}");

            // P0 · inscription d'un compte NEUF (jamais le compte de démo ni le compte de capture gelé)
            var auth = new AuthClient();
            string callsign = SeederSupport.SafeCallsign("gestes", ref callsignSeq);
            string errSignup = null;
            yield return auth.SignUp(callsign, MotDePasse, _ => { }, e => errSignup = e);
            Assert.IsNull(errSignup, $"P0 : l'inscription du compte neuf a échoué ({errSignup}) — la pile dev répond-elle ?");
            Noter("P0", "inscription", CibleDuParcours.Bandeau(MafiaCleanCity.AdresseDuBack.Url) + $"compte neuf {DemoIdentityResolver.Empreinte(callsign)} · back visé {MafiaCleanCity.AdresseDuBack.Url}", "—");

            // P1 · le shell, posé comme à l'ouverture de session
            LogAssert.ignoreFailingMessages = true;
            shellGo = new GameObject("PlanchesGestesShell");
            shell = shellGo.AddComponent<AppShell>();
            shell.SetIdentity(callsign, MotDePasse);   // AVANT Start()
            float fin = Time.realtimeSinceStartup + 45f;
            while (string.IsNullOrEmpty(shell.Token) && Time.realtimeSinceStartup < fin) yield return null;
            Assert.IsFalse(string.IsNullOrEmpty(shell.Token), "P1 : le shell n'a pas ouvert de session avec le compte neuf");
            yield return CaptureSousShell.ShellConnecteOuEchoue(shell, callsign, "cliche_planches_gestes_du_jour");
            yield return CaptureSousShell.AlignerLaLangueDuCompte(shell, "fr");   // compte signé par le banc (§5.3 c)
            var echecs = new List<string>();
            yield return CaptureSousShell.AttendreUnShellCalme(shell, echecs);
            Assert.IsEmpty(echecs, "P1 : " + string.Join(" · ", echecs));
        }

        /// <summary>La signature des fichiers : le HEAD client (`MAFIA_CAPTURE_HEAD`) et le build du back LU sur `/v1/health` (`MAFIA_CAPTURE_BUILD` le fait ÉCHOUER s'il diffère) — patron `PlanchesParEcran.Signer`.</summary>
        private IEnumerator Signer()
        {
            string tete = System.Environment.GetEnvironmentVariable("MAFIA_CAPTURE_HEAD");
            Assert.IsTrue(!string.IsNullOrWhiteSpace(tete) && System.Text.RegularExpressions.Regex.IsMatch(tete.Trim(), "^[0-9a-f]{7,40}$"),
                "signature : MAFIA_CAPTURE_HEAD (SHA du HEAD client, hexadécimal) est exigé — une planche sans HEAD ne dit pas de quel code elle vient");
            string build = null;
            using (var req = UnityEngine.Networking.UnityWebRequest.Get(MafiaCleanCity.AdresseDuBack.Url + "/v1/health"))
            {
                yield return req.SendWebRequest();
                build = req.GetResponseHeader("X-Server-Build");
            }
            Assert.IsFalse(string.IsNullOrWhiteSpace(build), "signature : /v1/health ne sert pas X-Server-Build — la pile visée est inconnue");
            string attendu = System.Environment.GetEnvironmentVariable("MAFIA_CAPTURE_BUILD");
            if (!string.IsNullOrWhiteSpace(attendu)) Assert.AreEqual(attendu.Trim(), build.Trim(), "signature : la pile sert un autre build que celui attendu — on ne photographie pas contre le mauvais back");
            signature = $"c{tete.Trim()}_b{build.Trim()}";
            Noter("S0", "signature", $"HEAD client {tete.Trim()} · X-Server-Build {build.Trim()} · back {MafiaCleanCity.AdresseDuBack.Url}", "—");
        }

        [UnityTest]
        [Category("ClichePlanchesGestes")]
        [Timeout(900000)]
        public IEnumerator Planches_QuatreGestesDuJour_CompteNeuf_DonneesFabriquees_DeuxResolutions()
        {
            yield return Ouvrir();
            yield return Signer();
            // un état qui ne se monte pas s'écrit au journal et le parcours CONTINUE : l'état suivant n'en dépend pas
            yield return EtatAchatDuLocal();
            yield return EtatRivaux();
            yield return EtatHorizon();
            yield return EtatHorizonVide();
            yield return EtatFiliere();
            Assert.IsEmpty(trous, "liste(s) qui débordent à la résolution de capture sans que le défilement atteigne leur bout (contenu INATTEIGNABLE) :\n" + string.Join("\n", trous));
            Assert.IsEmpty(echecsNotes, "état(s) non photographié(s) ou hors cadre — un ÉCHEC noté au journal n'est pas un vert :\n" + string.Join("\n", echecsNotes));
        }

        // ═══ CAMPAGNE PIXEL — ③ la carte (cadres 22 et 24) · ⑤ la décision · ① l'intérieur du quartier du joueur (compte NEUF, données SERVIES sauf ⑤) ═══════════════

        [UnityTest]
        [Category("ClichePlanchesCarteDistrict")]
        [Timeout(900000)]
        public IEnumerator Planches_CarteDistrictDecision_CompteNeuf_DeuxResolutions()
        {
            yield return Ouvrir();
            yield return Signer();
            yield return RamenerALaCarte();

            CityMapController carte = null;
            for (float fin = Time.realtimeSinceStartup + 30f; Time.realtimeSinceStartup < fin;)
            {
                carte = shell.ContentSlot.GetComponentInChildren<CityMapController>(false);
                if (carte != null && carte.IsLoaded && carte.PresenceChargee && carte.HeatLoaded) break;
                yield return null;
            }
            Assert.IsTrue(carte != null && carte.IsLoaded && carte.PresenceChargee && carte.HeatLoaded, "③ : carte, chaleur ou présence non chargée — " + (carte == null ? "carte non montée" : carte.LastError));
            yield return Frames(20);
            var miens = carte.Cells.Where(c => c.BatimentsPossedes > 0).OrderByDescending(c => c.BatimentsPossedes).ToList();
            Assert.IsNotEmpty(miens, "③ : le compte neuf n'a de bâtiments dans aucun quartier");
            int chezMoi = miens[0].Model.id;
            string presence = string.Join(" · ", miens.Select(c => $"quartier {c.Model.id} : {c.BatimentsPossedes} bâtiment(s), ligne « {CityMapController.LignePresence(c.BatimentsPossedes) ?? "NON SERVIE"} »"));
            Noter("K01", "③ La carte", "carte et présence SERVIES · " + presence, "carte/reference-1080x2102.png (cadre 22) + reference-presence-1080x2102.png");
            yield return Planche(Langue.Fr, "K01", "CarteVille", EffacerLesToasts, false, "③ La carte");

            carte.SelectDistrict(chezMoi);
            for (float fin = Time.realtimeSinceStartup + 20f; !carte.DetailLoaded && Time.realtimeSinceStartup < fin;) yield return null;
            yield return Frames(20);
            Noter("K02", "③ La carte — chez vous", carte.DetailLoaded ? $"détail du quartier {chezMoi} SERVI" : $"ÉCHEC : détail du quartier {chezMoi} non chargé", "carte/reference-chez-vous-1080x2102.png (cadre 24)");
            yield return Planche(Langue.Fr, "K02", "CarteChezVous", EffacerLesToasts, true, "③ La carte — chez vous");
            carte.HideDetail();

            shell.MonterLocataireEnSurimpression<DecisionDetailScreenController>();
            DecisionDetailScreenController decision = null;
            for (float fin = Time.realtimeSinceStartup + 15f; decision == null && Time.realtimeSinceStartup < fin;)
            {
                decision = shell.ContentSlot.GetComponentInChildren<DecisionDetailScreenController>(true);
                yield return null;
            }
            if (decision == null) Noter("K03", "⑤ La décision", "ÉCHEC : ⑤ non monté", "ecrans-brennar-6.html cadre 4");
            else
            {
                yield return Frames(10);
                decision.Afficher(new HlCardDto { card_id = "carte-fabriquee", decision_type_key = "AUTONOMY_REPORTS_PENDING", impact_bucket = "moderate", urgency_bucket = "low", structural = false,
                                                options = new[] { new DecisionOptionDto { label = "hl.option.autonomy_reports.review_now" }, new DecisionOptionDto { label = "hl.option.autonomy_reports.leave_pending" } } },
                                  new StructuralBudgetDto { used = 0, cap_reached = false });
                yield return Frames(20);
                Noter("K03", "⑤ La décision", Fabrique + "carte FABRIQUÉE (un compte neuf n'en a pas de servie) : tactique, portée modérée, urgence faible, jeton libre", "ecrans-brennar-6.html cadre 4");
                yield return Planche(Langue.Fr, "K03", "Decision", EffacerLesToasts, true, "⑤ La décision");
            }
            yield return RamenerALaCarte();

            shell.EnterDistrict(chezMoi);
            DistrictInteriorScreenController district = null;
            for (float fin = Time.realtimeSinceStartup + 45f; Time.realtimeSinceStartup < fin;)
            {
                district = shell.ContentSlot.GetComponentInChildren<DistrictInteriorScreenController>(false);
                if (district != null && district.LastFetch != null && district.RenderedBuildingCount > 0) break;
                yield return null;
            }
            Assert.IsTrue(district != null && district.LastFetch != null && district.RenderedBuildingCount > 0, $"① : intérieur du quartier {chezMoi} non rendu");
            yield return Frames(30);
            Noter("K04", "① Intérieur de district", $"quartier {chezMoi} SERVI · {district.LastFetch.buildings.Length} bâtiment(s) servi(s), {district.RenderedBuildingCount} rendu(s)", "ecran-principal/ecran-canon-propre.png");
            yield return Planche(Langue.Fr, "K04", "District", EffacerLesToasts, false, "① Intérieur de district");

            Assert.IsEmpty(trous, "liste(s) qui débordent sans que le défilement atteigne leur bout :\n" + string.Join("\n", trous));
            Assert.IsEmpty(echecsNotes, "état(s) non photographié(s) :\n" + string.Join("\n", echecsNotes));
        }

        // ═══ ① L'ACHAT DU LOCAL — J01a (l'entrée) · J01b (le panneau ouvert) ═══════════════════════════════════════════════════════════════════════════

        private const string RefAchat = "① Intérieur de district : hud-brennar.html, `screen_1_district_sous_chrome_1080x2400.png` (INDEX.md ①, « hors canon ») — aucun cadre nommé pour l'entrée ni le panneau d'achat du local (lot 2, page-codeur 2026-11-13-achat-local-choix)";

        private static DistrictInteriorBuildingDto BatimentDuDiorama(string id, int bloc) => new DistrictInteriorBuildingDto
        {
            building = id, block_id = bloc, operational_type = "", conversion_band = "NOT_CONVERTED", shell_state = "STANDING",
            condition_band = "SOUND", revenue_band = "IDLE", revenue_chain = "UNWIRED", activity_band = "IDLE",
            lapse_phase_bucket = "WITHIN_WINDOW", maintenance_in_progress = false, lieutenant_ids = new string[0],
        };

        /// <summary>Trois blocs (10, 11, 12), un bâtiment du joueur sur 11 : DEUX parcelles libres listées par leur numéro d'îlot (10 et 12), deux types servis (patron `AchatDuLocalPlayModeTests.Interieur`).</summary>
        private static DistrictInteriorDto InterieurFabrique() => new DistrictInteriorDto
        {
            district = "district-1", district_id = 1, profile = "lattice", name_canonical = "La Lisière", bank_side = "north", day_phase = "NIGHT",
            grid = new DistrictInteriorGridDto { width = 3, height = 1 },
            blocks = new[]
            {
                new DistrictInteriorBlockDto { block_id = 10, x = 4, y = 7 },
                new DistrictInteriorBlockDto { block_id = 11, x = 5, y = 7 },
                new DistrictInteriorBlockDto { block_id = 12, x = 6, y = 7 },
            },
            buildings = new[] { BatimentDuDiorama("b-11", 11) },
            purchase_options = new[]
            {
                new PurchaseOptionDto { building_type = "lab", acquisition_price_band = "MODERATE" },
                new PurchaseOptionDto { building_type = "stash", acquisition_price_band = "MINOR" },
            },
            PurchaseOptionsServies = true,
        };

        private IEnumerator EtatAchatDuLocal()
        {
            yield return RamenerALaCarte();
            DistrictInteriorScreenController ecran = shell.MonterLocataireEnSurimpression<DistrictInteriorScreenController>();
            DistrictInteriorDto dto = InterieurFabrique();
            // les marges du chrome, comme `AppShell.EnterDistrict` les pose (zone sûre = 0 dans l'éditeur) ; relues À CHAQUE pose : le chrome est recuit à la résolution avant `avantRendu`
            void Poser(bool panneauOuvert)
            {
                ecran.SetSafeInsets(shell.TopBarSlot.rect.height + shell.TopBar.EffectiveBottomOverhangPx, shell.TabBarRoot.rect.height);
                ecran.Render(dto);
                if (panneauOuvert) ecran.OuvrirAchat();
            }
            Poser(false);
            yield return Frames(20);
            if (!ecran.AchatEntreeOfferte) { Noter("J01a", "① Achat du local — l'entrée", "ÉCHEC : l'entrée « acheter un local » n'est pas bâtie (purchase_options servie ⇒ elle devrait l'être)", RefAchat); yield break; }

            // le CÂBLAGE par le bouton de production (jamais `onClick.Invoke`) : l'entrée ouvre le panneau — puis on repart d'un rendu neuf, panneau fermé
            Button entree = Descendant(ecran.ScreenRoot, "Entree_AcheterUnLocal")?.GetComponent<Button>();
            if (entree == null || UnityEngine.EventSystems.EventSystem.current == null || !ProductionClickSupport.Click(entree) || !ecran.AchatOuvert)
            {
                Noter("J01b", "① Achat du local — le panneau", "ÉCHEC : le clic de production sur « Entree_AcheterUnLocal » n'ouvre pas le panneau", RefAchat);
                yield break;
            }
            Poser(false);
            yield return Frames(10);
            EffacerLesToasts();
            yield return null;

            // J01a · AVANT : l'entrée seule, DANS la zone libre du chrome (mesurée dans le régime de capture, par résolution)
            var avant = new List<string>();
            foreach ((int largeur, int hauteur) in Resolutions)
            {
                string mesure = null;
                yield return CaptureSousShell.CapturerLeShell(shell, largeur, hauteur, Fichier("J01a", "AchatDuLocalAvant", largeur, hauteur), Langue.Fr, false, () =>
                {
                    Poser(false);
                    mesure = !ecran.AchatEntreeOfferte ? "entrée absente" : ecran.AchatOuvert ? "panneau déjà ouvert" : MesurerLEntree(ecran);
                });
                avant.Add($"{hauteur} : {mesure}");
                if (mesure != "entrée dans la zone libre du chrome") echecsNotes.Add($"J01a {largeur}x{hauteur} : {mesure}");
            }
            Noter("J01a", "① Achat du local — l'entrée", Fabrique + $"DistrictInteriorScreenController · intérieur FABRIQUÉ « La Lisière » (3 blocs, 1 bâtiment sur le bloc 11, `purchase_options` lab/MODERATE + stash/MINOR) · panneau FERMÉ · entrée : {string.Join(" · ", avant)}", RefAchat);
            if (avant.Any(a => !a.EndsWith("entrée dans la zone libre du chrome"))) yield break;

            // J01b · APRÈS : le panneau ouvert (type et parcelle préchoisis, coût dit avant l'appui)
            string etat = null;
            bool ouvert = true;
            foreach ((int largeur, int hauteur) in Resolutions)
            {
                yield return CaptureSousShell.CapturerLeShell(shell, largeur, hauteur, Fichier("J01b", "AchatDuLocalApres", largeur, hauteur), Langue.Fr, false, () =>
                {
                    Poser(true);
                    ouvert &= ecran.AchatOuvert;
                    Transform panneau = ecran.ScreenRoot != null ? ecran.ScreenRoot.Find("AchatDuLocal") : null;
                    string textes = panneau == null ? "—" : string.Join(" | ", panneau.GetComponentsInChildren<TextMeshProUGUI>(true).Select(t => t.text));
                    etat = $"état {ecran.EtatDeLAchat} · type choisi « {ecran.AchatTypeChoisi} » · parcelle choisie {ecran.AchatBlocChoisi} · CTA actionnable {ecran.AchatActionnable} · textes du panneau « {textes} »";
                });
            }
            if (!ouvert) { Noter("J01b", "① Achat du local — le panneau", "ÉCHEC : le panneau n'est pas ouvert dans le régime de capture (`OuvrirAchat` après `Render`)", RefAchat); yield break; }
            Noter("J01b", "① Achat du local — le panneau", Fabrique + $"DistrictInteriorScreenController · panneau OUVERT (entrée touchée par le clic de production, puis rouvert après le recuit de chaque résolution) · {etat}", RefAchat);
        }

        /// <summary>« entrée dans la zone libre du chrome » ou la raison : le rect de l'entrée est comparé à celui du `ContentSlot` privé des marges du chrome (le haut et le bas que le shell publie).</summary>
        private string MesurerLEntree(DistrictInteriorScreenController ecran)
        {
            Canvas.ForceUpdateCanvases();
            Transform t = ecran.ScreenRoot != null ? Descendant(ecran.ScreenRoot, "Entree_AcheterUnLocal") : null;
            if (t == null) return "entrée introuvable";
            var c4 = new Vector3[4];
            ((RectTransform)t).GetWorldCorners(c4);
            Vector3 bg = shell.ContentSlot.InverseTransformPoint(c4[0]), hd = shell.ContentSlot.InverseTransformPoint(c4[2]);
            Rect zone = shell.ContentSlot.rect;
            float bas = zone.yMin + ShellChrome.BottomInsetPx, haut = zone.yMax - ShellChrome.TopInsetPx;
            bool dedans = bg.y >= bas - 0.5f && hd.y <= haut + 0.5f && bg.x >= zone.xMin - 0.5f && hd.x <= zone.xMax + 0.5f;
            return dedans ? "entrée dans la zone libre du chrome"
                          : $"entrée HORS de la zone libre du chrome (y {bg.y:0.#}..{hd.y:0.#} pour {bas:0.#}..{haut:0.#}, x {bg.x:0.#}..{hd.x:0.#} pour {zone.xMin:0.#}..{zone.xMax:0.#})";
        }

        // ═══ ㉙ LES RIVAUX — J02 (la ligne « indicateur · tension » sous le sous-titre) ═════════════════════════════════════════════════════════════════

        private const string RefRivaux = "㉙ Le conflit : ecran_conflit/reference-1080x2102.png + reference-manque-1080x2102.png (cadres 59-66 de ecrans-brennar-6.html, INDEX.md ㉙) — aucun cadre nommé pour la ligne Rival (lot 5, spec rivaux-l1-voir)";

        /// <summary>Les quatre rangées de `GET /v1/me/rivals` dans l'ordre de l'enum `rival_key` (patron `ConflitScreenPlayModeTests.CorpsRivaux`) ; les trois bandes aux mots différés sont servies mais NON affichées.</summary>
        private static GetRivauxResponseDto RivauxFabriques() => new GetRivauxResponseDto
        {
            rivals = new[]
            {
                new RivalRowDto { rival_key = "coil", behavioral_indicator = "coordinated", regime_pressure_band = "mounting", saturation_band = "trained", route_integrity_band = "fractured",
                                  trophic_suppression = new TrophicSuppressionDto { suppressed_rival_key = "tarcum", indicator = "suppressing" } },
                new RivalRowDto { rival_key = "tarcum", behavioral_indicator = "holding_reserve", regime_pressure_band = "silent", saturation_band = "silent", route_integrity_band = "", trophic_suppression = new TrophicSuppressionDto() },
                new RivalRowDto { rival_key = "iron_throat", behavioral_indicator = "supply_lines_thin", regime_pressure_band = "crushing", saturation_band = "trained", route_integrity_band = "", trophic_suppression = new TrophicSuppressionDto() },
                new RivalRowDto { rival_key = "saltline", behavioral_indicator = "scattered", regime_pressure_band = "silent", saturation_band = "silent", route_integrity_band = "", trophic_suppression = new TrophicSuppressionDto() },
            },
        };

        private IEnumerator EtatRivaux()
        {
            yield return RamenerALaCarte();
            ConflitScreenController ecran = shell.MonterLocataireEnSurimpression<ConflitScreenController>();
            GetRivauxResponseDto rivaux = RivauxFabriques();
            // DANS la frame du montage : `RendrePourTest` annule l'auto-chargement que `Start()` lancerait (`chargementAmorce`) avec le jeton du compte neuf
            ecran.RendrePourTest(new GetLieutenantsResponseDto { lieutenants = new LieutenantRowDto[0] }, new GetEngagementsResponseDto { engagements = new EngagementDto[0] }, rivaux);
            yield return Frames(20);
            EffacerLesToasts();
            yield return null;
            Transform racine = Descendant(shell.ContentSlot, "ConflitRoot");
            if (racine == null) { Noter("J02", "㉙ Les rivaux", "ÉCHEC : ConflitRoot introuvable sous le shell", RefRivaux); yield break; }

            // la garde d'EFFET : le TMP « Rival » de chaque famille porte la ligne que la règle du rendu produit (`ConflitResolvers.LigneRival`), ni vide ni autre
            var lignes = new List<string>();
            var manques = new List<string>();
            for (int i = 0; i < ConflitResolvers.DomaineFamilles.Length; i++)
            {
                string cle = ConflitResolvers.DomaineFamilles[i];
                Transform rival = racine.Find("Corps/Contenu/Table/Famille_" + cle + "/Identite/Rival");
                TextMeshProUGUI tmp = rival != null ? rival.GetComponent<TextMeshProUGUI>() : null;
                RivalRowDto rangee = rivaux.rivals.FirstOrDefault(r => r.rival_key == cle);
                string attendue = rangee != null ? ConflitResolvers.LigneRival(rangee) : null;
                if (tmp == null || !tmp.gameObject.activeInHierarchy || string.IsNullOrEmpty(attendue) || tmp.text != attendue)
                    manques.Add($"{cle} : « {(tmp != null ? tmp.text : "absente")} » ≠ « {attendue} »");
                else lignes.Add($"{ConflitResolvers.NomFamille(cle)} → « {tmp.text} »");
            }
            if (manques.Count > 0) { Noter("J02", "㉙ Les rivaux", "ÉCHEC : la ligne Rival n'est pas rendue comme la règle la produit : " + string.Join(" · ", manques), RefRivaux); yield break; }

            yield return Planche(Langue.Fr, "J02", "RivauxConflit", null, true, "㉙ Les rivaux");
            Noter("J02", "㉙ Les rivaux", Fabrique + "ConflitScreenController · lieutenants et engagements vides, 4 rivaux FABRIQUÉS (coil coordinated/mounting, tarcum holding_reserve/silent, iron_throat supply_lines_thin/crushing, saltline scattered/silent) · lignes lues : "
                  + string.Join(" · ", lignes) + " · mots des bandes saturation, route et trophique NON rendus (différés, TD-1401)", RefRivaux);
        }

        // ═══ ㊱ L'HORIZON — J03 (le pied « La prendre / Plus tard ») ═══════════════════════════════════════════════════════════════════════════════════

        private const string RefHorizon = "㊱ L'horizon des possibles : screen_c6/reference-1080x2102.png (cadres 113-118 de ecrans-brennar-6.html, INDEX.md ㊱) — aucun cadre nommé pour le pied « La prendre / Plus tard » (lot 3)";

        private IEnumerator EtatHorizon()
        {
            yield return RamenerALaCarte();
            HorizonScreenController ecran = shell.MonterLocataireEnSurimpression<HorizonScreenController>();
            // DANS la frame du montage : `RendrePourTest` pose `corpsImposeParUnTest` AVANT le `Start()`, qui sinon charge `GET /v1/meta/horizon-feed` (flux VIDE du compte neuf) et efface la carte
            ecran.RendrePourTest(new GetMetaHorizonFeedResponseDto
            {
                cards = new[]
                {
                    new HorizonCardDto
                    {
                        card_id = "carte-fabriquee", capability_key = "capability.vocab_tier_3", name_i18n_key = "capability.vocab_tier_3.name",
                        desc_i18n_key = "capability.vocab_tier_3.desc", view_status = "seen", adoption_cost = 3, affordable = true, predicate_regressed = false,
                        visible_predicates = new[] { new HorizonPredicateDto { predicate_type = "EXCEPTIONS_HANDLED_MIN", desc_i18n_key = "capability.vocab_tier_3.predicate.exceptions_handled_min" } },
                    },
                },
            });
            yield return Frames(20);
            EffacerLesToasts();
            yield return null;
            Transform racine = Descendant(shell.ContentSlot, "HorizonRoot");
            Transform corps = racine != null ? racine.Find("Corps") : null;
            if (corps == null) { Noter("J03", "㊱ L'horizon — le pied", "ÉCHEC : HorizonRoot/Corps introuvable sous le shell", RefHorizon); yield break; }
            Button prendre = corps.GetComponentsInChildren<Button>(true).FirstOrDefault(b => b.name == "Prendre");
            Button plusTard = corps.GetComponentsInChildren<Button>(true).FirstOrDefault(b => b.name == "PlusTard");
            int cartes = corps.GetComponentsInChildren<Transform>(true).Count(t => t.name.StartsWith("Carte_"));
            if (prendre == null || plusTard == null || cartes != 1 || prendre.transform.parent.name != "Pied")
            {
                Noter("J03", "㊱ L'horizon — le pied", $"ÉCHEC : le pied n'est pas monté (cartes {cartes}, « Prendre » {(prendre != null)}, « PlusTard » {(plusTard != null)})", RefHorizon);
                yield break;
            }

            // le discriminant : les mots viennent du bundle SERVI au compte neuf — jamais d'un dictionnaire posé par le test
            var textes = corps.GetComponentsInChildren<TextMeshProUGUI>(true).Select(t => t.text ?? "").ToList();
            var manquants = new[] { "capability.vocab_tier_3.name", "capability.vocab_tier_3.desc", "capability.vocab_tier_3.predicate.exceptions_handled_min" }
                .Where(k => !MafiaCleanCity.I18n.I18nCatalog.Connait(k) || !textes.Any(t => t.Contains(MafiaCleanCity.I18n.I18nCatalog.Traduire(k)))).ToList();
            if (manquants.Count > 0 || textes.Any(t => t.Contains("capability.")))
            {
                Noter("J03", "㊱ L'horizon — le pied", $"ÉCHEC : mots non rendus depuis le bundle ({string.Join(", ", manquants)}) · textes : {string.Join(" | ", textes)}", RefHorizon);
                yield break;
            }

            yield return Planche(Langue.Fr, "J03", "HorizonPied", null, true, "㊱ L'horizon — le pied");
            Noter("J03", "㊱ L'horizon — le pied", Fabrique + $"HorizonScreenController · flux FABRIQUÉ d'UNE carte (clés RÉELLES de capability.vocab_tier_3 : nom, description, une condition, résolues par le bundle SERVI), abordable, `seen` · textes rendus : {string.Join(" | ", textes.Where(t => t.Length > 0))} · "
                  + $"gestes « {prendre.GetComponentInChildren<TextMeshProUGUI>().text} » (allumé {prendre.interactable}) et « {plusTard.GetComponentInChildren<TextMeshProUGUI>().text} » (allumé {plusTard.interactable}) dans `Corps/Pied` · aucun geste touché (aucun POST)", RefHorizon);
        }

        /// <summary>J05 — l'état vide, SERVI : le flux d'un compte neuf (`GET /v1/meta/horizon-feed`, aucune carte), rien de fabriqué.</summary>
        private IEnumerator EtatHorizonVide()
        {
            yield return RamenerALaCarte();
            shell.MonterLocataireEnSurimpression<HorizonScreenController>();
            const string cle = "horizon.bloc.une_possibilite_apparait_quand_ce_que_vous_faites_remplit_ses_conditions";
            Transform corps = null;
            bool Pret()
            {
                Transform racine = Descendant(shell.ContentSlot, "HorizonRoot");
                corps = racine != null ? racine.Find("Corps") : null;
                return corps != null && MafiaCleanCity.I18n.I18nCatalog.Connait(cle)
                       && corps.GetComponentsInChildren<TextMeshProUGUI>(true).Any(t => (t.text ?? "").Contains(MafiaCleanCity.I18n.I18nCatalog.Traduire(cle)));
            }
            float fin = Time.realtimeSinceStartup + 20f;
            while (!Pret() && Time.realtimeSinceStartup < fin) yield return null;
            if (!Pret()) { Noter("J05", "㊱ L'horizon — vide", "ÉCHEC : la phrase servie de l'état vide n'est pas rendue en 20 s", RefHorizon); yield break; }
            yield return Frames(10);
            EffacerLesToasts();
            yield return null;
            yield return Planche(Langue.Fr, "J05", "HorizonVide", null, true, "㊱ L'horizon — vide");
            Noter("J05", "㊱ L'horizon — vide", "état SERVI (compte neuf, flux réel, rien de fabriqué) · textes rendus : "
                  + string.Join(" | ", corps.GetComponentsInChildren<TextMeshProUGUI>(true).Select(t => t.text).Where(t => !string.IsNullOrEmpty(t))), RefHorizon);
        }

        // ═══ ㊵ LA FILIÈRE — J04a (la feuille ouverte) · J04b (une rangée choisie) ═════════════════════════════════════════════════════════════════════

        private const string RefFiliere = "㊵ Le blanchiment : screen_c2/reference-1080x2102.png (cadres 137-142 de ecrans-brennar-6.html, INDEX.md ㊵ ; le pied : cadres 137/138/140/142) — aucun cadre nommé pour la feuille « où accrocher cette étape » (lot 4)";

        private static LaunderingStageDto EtapeFabriquee(string node, int rang, string bande, bool terminal) => new LaunderingStageDto
        {
            node = node, building_id = "b-" + rang, stage_index = rang, cleanliness_band = bande, terminal = terminal, clean_enough_to_release = false,
        };

        private static BatimentPossedeDto PossedeFabrique(string id, string enseigne, string district) => new BatimentPossedeDto
        {
            building = id, district_name = district,
            name_i18n = new NomDeBatimentI18nDto { key = "k", @params = new NomDeBatimentParamsDto { enseigne = enseigne } },
        };

        private IEnumerator EtatFiliere()
        {
            yield return RamenerALaCarte();
            FiliereScreenController ecran = shell.MonterLocataireEnSurimpression<FiliereScreenController>();
            // la planque et les bâtiments possédés d'abord (le pied montre BLANCHIR ET ACCROCHER, comme le cadre 142), puis la chaîne de deux étapes dont la queue ne libère pas, deux candidats
            ecran.PoserLaPlanquePourTest("NOMINAL", "facade-1", "planque-1");
            ecran.PoserLesPossedesPourTest(new[] { PossedeFabrique("b-1", "Dépôt Oster", "La Lisière"), PossedeFabrique("b-2", "Cave Brennar", "") });
            ecran.RendrePourTest(
                new LaunderingPipelineDto
                {
                    stages = new[] { EtapeFabriquee("n1", 1, "PARTIAL", false), EtapeFabriquee("n2", 2, "MOSTLY_CLEAN", true) },
                    next_stage_candidates = new[] { "b-1", "b-2" },
                    next_stage_blocked = new NextStageBlockedDto[0],
                },
                new LaunderingNodesDto { nodes = new[] { new LaunderingNodeRefDto { node = "n1", stage_index = 1 }, new LaunderingNodeRefDto { node = "n2", stage_index = 2, terminal = true } } },
                null);
            yield return Frames(20);
            EffacerLesToasts();
            yield return null;
            Transform racine = Descendant(shell.ContentSlot, "FiliereRoot");
            Button accrocher = racine != null ? racine.Find("Pied/BoutonAccrocher")?.GetComponent<Button>() : null;
            if (accrocher == null) { Noter("J04a", "㊵ La filière — la feuille", "ÉCHEC : le geste « Accrocher une étape » n'est pas au pied (FiliereRoot/Pied/BoutonAccrocher)", RefFiliere); yield break; }
            if (UnityEngine.EventSystems.EventSystem.current == null) { Noter("J04a", "㊵ La filière — la feuille", "ÉCHEC : le shell n'a pas d'EventSystem : aucun clic de production possible", RefFiliere); yield break; }

            // le bouton OUVRE la feuille (clic de production) ; rien n'est envoyé : la confirmation « Accrocher ici » n'est JAMAIS touchée
            if (!ProductionClickSupport.Click(accrocher) || !ecran.FeuilleOuverte) { Noter("J04a", "㊵ La filière — la feuille", "ÉCHEC : le clic de production sur « Accrocher une étape » n'ouvre pas la feuille", RefFiliere); yield break; }
            yield return Frames(15);
            EffacerLesToasts();
            yield return null;
            Transform panneau = racine.Find(FiliereScreenController.NomFeuillePanneau);
            Transform contenu = panneau != null ? panneau.Find("Liste/Contenu") : null;
            if (contenu == null || contenu.childCount != 2) { Noter("J04a", "㊵ La filière — la feuille", $"ÉCHEC : la feuille n'a pas ses 2 rangées (Liste/Contenu : {(contenu != null ? contenu.childCount.ToString() : "absent")})", RefFiliere); yield break; }
            string rangees = string.Join(" | ", Enumerable.Range(0, contenu.childCount).Select(i => contenu.GetChild(i).name + " « " + contenu.GetChild(i).GetComponentInChildren<TextMeshProUGUI>(true).text + " »"));
            string mots = string.Join(" | ", new[] { "Titre", "Prix", "Effet" }.Select(n => n + " « " + (panneau.Find(n) != null ? panneau.Find(n).GetComponent<TextMeshProUGUI>().text : "absent") + " »"));

            yield return Planche(Langue.Fr, "J04a", "FiliereFeuille", null, true, "㊵ La filière — la feuille");
            Noter("J04a", "㊵ La filière — la feuille", Fabrique + $"FiliereScreenController · chaîne FABRIQUÉE (n1 PARTIAL, n2 MOSTLY_CLEAN terminal, queue qui ne libère pas ; candidats b-1 et b-2 ; planque NOMINAL, façade et planque FABRIQUÉES ⇒ BLANCHIR ET ACCROCHER au pied) · "
                  + $"feuille OUVERTE par le clic de production, aucune rangée choisie · {mots} · rangées : {rangees} · AUCUN POST (la confirmation n'est pas touchée)", RefFiliere);

            // J04b · une rangée choisie : sa confirmation « Accrocher ici » apparaît, et elle seule ; toujours rien d'envoyé
            Button choix = contenu.Find("Rangee_2/Choix")?.GetComponent<Button>();
            if (choix == null || !ProductionClickSupport.Click(choix) || ecran.ChoixDeLaFeuille != "b-2" || !contenu.Find("Rangee_2/Confirmer").gameObject.activeSelf)
            {
                Noter("J04b", "㊵ La filière — rangée choisie", "ÉCHEC : le clic de production sur la rangée 2 ne la choisit pas (ChoixDeLaFeuille ≠ b-2, ou « Accrocher ici » absent)", RefFiliere);
                yield break;
            }
            yield return Frames(10);
            EffacerLesToasts();
            yield return null;
            yield return Planche(Langue.Fr, "J04b", "FiliereChoix", null, true, "㊵ La filière — rangée choisie");
            Noter("J04b", "㊵ La filière — rangée choisie", Fabrique + $"FiliereScreenController · même chaîne FABRIQUÉE · rangée 2 choisie par le clic de production (ChoixDeLaFeuille « {ecran.ChoixDeLaFeuille} », « {contenu.Find("Rangee_2/Confirmer/Libelle").GetComponent<TextMeshProUGUI>().text} » visible sur elle seule) · "
                  + $"AJOUTS ENVOYÉS {ecran.AjoutsEnvoyes} (la confirmation n'est jamais touchée)", RefFiliere);
        }

        // ═══ le socle commun ═════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════

        private static IEnumerator Frames(int n) { for (int i = 0; i < n; i++) yield return null; }

        /// <summary>Entre deux états : la pile de surimpressions se vide (comme `AccueilCanon.RouvrirParEmpire`), le shell est sur la carte, sans rien dessus — l'état monté ne repose jamais sur le précédent ni sur l'Accueil de l'ouverture.</summary>
        private IEnumerator RamenerALaCarte()
        {
            for (int garde = 0; shell.SurimpressionOuverte && garde < 20; garde++) { shell.Depiler(); yield return null; }
            if (shell.MountedTenantType != typeof(CityMapController)) { shell.ActivateTab(AppShell.Tab.Empire); yield return Frames(5); }
            yield return Frames(5);
            if (shell.SurimpressionOuverte) Noter("P2", "retour à la carte", "ÉCHEC : une surimpression reste ouverte après `Depiler` — le prochain état se monterait sur le précédent", "—");
        }

        /// <summary>Le toast `BandeauEphemere` (5 s) d'un état précédent n'est dans aucun cadre de la maquette : effacé avant chaque cliché, comme `PlanchesParEcran`.</summary>
        private static void EffacerLesToasts()
        {
            foreach (BandeauEphemere b in Object.FindObjectsByType<BandeauEphemere>(FindObjectsSortMode.None)) b.Effacer();
        }

        private string Fichier(string pas, string nom, int largeur, int hauteur) => Path.Combine(dossier, $"{pas}_{nom}_{signature}_{largeur}x{hauteur}.png");

        /// <summary>La planche aux deux résolutions, puis — si la liste défilante de l'écran DÉBORDE dans le régime de capture (mesuré par résolution, cause 7) — la planche `<nom>Bas` défilée jusqu'au bout ;
        /// une liste qui déborde sans atteindre son bout est un TROU (le test rougit). Une liste qui tient n'a pas de planche « bas » (le fichier est retiré).</summary>
        private IEnumerator Planche(Langue langue, string pas, string nom, System.Action avantRendu, bool avecBas, string ecran)
        {
            foreach ((int largeur, int hauteur) in Resolutions)
                yield return CaptureSousShell.CapturerLeShell(shell, largeur, hauteur, Fichier(pas, nom, largeur, hauteur), langue, false, avantRendu);
            if (!avecBas) yield break;
            foreach ((int largeur, int hauteur) in Resolutions)
            {
                string bas = Fichier(pas, nom + "Bas", largeur, hauteur);
                ListeDefilante liste = null;
                ListeTests.Course course = default;
                yield return CaptureSousShell.CapturerLeShell(shell, largeur, hauteur, bas, langue, false, () =>
                {
                    avantRendu?.Invoke();
                    liste = ListeQuiDeborde(shell.ContentSlot);
                    if (liste != null) course = ListeTests.DefilerJusquAuBout(liste, null);
                });
                if (liste == null)
                {
                    if (File.Exists(bas)) File.Delete(bas);
                    Noter(pas, $"{ecran} — défilé jusqu'en bas — {largeur}x{hauteur}", $"tout tient (contenu − fenêtre < 12 u, mesuré à {largeur}x{hauteur}) : pas de planche « bas »", "—");
                    continue;
                }
                string mesure = $"« {Chemin(liste.transform, shell.ContentSlot)} » fenêtre {course.Fenetre:0.#} u, contenu {course.Contenu:0.#} u, course attendue {course.Attendue:0.#} u, remontée {course.Remontee:0.#} u ⇒ "
                              + (course.AtteintLeBout ? "DÉBORDE et ATTEINT son bout : planche « bas » prise" : "DÉBORDE et N'ATTEINT PAS son bout");
                Noter(pas, $"{ecran} — défilé jusqu'en bas — {largeur}x{hauteur}", mesure, "—");
                if (!course.AtteintLeBout) trous.Add($"{pas} {ecran} {largeur}x{hauteur} : {mesure}");
            }
        }

        /// <summary>La liste qui déborde dans la mise en page COURANTE : active, fenêtre de hauteur POSITIVE, course ≥ 12 u ; la plus grande course l'emporte (patron `PlanchesParEcran.ListeQuiDeborde`).</summary>
        private static ListeDefilante ListeQuiDeborde(Transform racine) =>
            racine.GetComponentsInChildren<ListeDefilante>(false)
                .Where(l => l.Defilement != null && l.Defilement.content != null)
                .Select(l => (l, f: (l.Defilement.viewport != null ? l.Defilement.viewport : (RectTransform)l.Defilement.transform).rect.height, c: l.Defilement.content.rect.height))
                .Where(x => x.f > 0f && x.c - x.f >= 12f)
                .OrderByDescending(x => x.c - x.f)
                .Select(x => x.l)
                .FirstOrDefault();

        private static string Chemin(Transform t, Transform racine)
        {
            var noms = new List<string>();
            for (Transform p = t; p != null && p != racine; p = p.parent) noms.Insert(0, p.name);
            return string.Join("/", noms);
        }

        private void Noter(string pas, string ecran, string etat, string reference)
        {
            File.AppendAllText(journal, $"{pas}\t{ecran}\t{etat}\t{reference}\n");
            if (etat.StartsWith("ÉCHEC")) echecsNotes.Add($"{pas} {ecran} : {etat}");
            Debug.Log($"[PLANCHES-GESTES] {pas} · {ecran} · {etat}");
        }

        private static Transform Descendant(Transform racine, string nom)
        {
            if (racine == null) return null;
            foreach (Transform t in racine.GetComponentsInChildren<Transform>(true)) if (t.name == nom) return t;
            return null;
        }
    }
}
