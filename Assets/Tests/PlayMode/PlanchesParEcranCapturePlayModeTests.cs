using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using MafiaCleanCity.CityMap;
using MafiaCleanCity.Shell;
using MafiaCleanCity.Shell.Tests;
using MafiaCleanCity.Tests;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Capture.Tests
{
    // PLANCHES PAR ÉCRAN (CLIENT-1, 07/10 ; demandé par f2 pour la RECAPTURE GROUPÉE des causes 3, 4 et 7 du rapport de conformité de CLIENT-3) — sur le modèle de `ClicheParcours` :
    // un compte NEUF (`POST /v1/auth/signup`, jamais le compte de démo ni de capture), le vrai shell, puis les DIX écrans que les causes touchent, chacun photographié aux deux résolutions
    // portrait (1080×2400, le téléphone visé ; 1080×1920, l'art natif) par `CaptureSousShell.CapturerLeShell` (les gardes d'échelle, d'encre et de bandeau y sont celles des autres planches).
    //   ㊳ Journal (PLUS) · ㉞ Carnet (PLUS) · ㉚ Chaîne d'appro (PLUS) · ㉘ Distribution (PLUS) · ㉛ Loi (PLUS) · ㉝ Démolition (PLUS « raser un site ») · ㉓ Boutique (PLUS « la vitrine »)
    //   · ⑭ La semaine (PLUS) · ⑮ Inspections (PLUS) · ㊵ Filière (onglet du dock)
    // L'ÉTAT est celui qu'un compte NEUF montre — VIDE ou NOMINAL selon l'écran — et CHAQUE planche le DIT dans `journal.tsv` (colonne « état » : le verdict de chargement de l'écran, « état vide » quand il
    // l'expose) avec le CADRE DE RÉFÉRENCE correspondant NOMMÉ (colonne « référence » : `Tools/juge-visuel/INDEX.md`, le fichier rendu et le cadre de la maquette). Un écran dont l'état neuf n'est pas celui
    // du cadre ne peut pas être jugé sur la composition de ses rangées : le juge lit la colonne avant de comparer.
    // Quand un écran est une LISTE DÉFILANTE dont le contenu déborde À LA RÉSOLUTION DE CAPTURE (mesuré dans le régime de capture, cause 7), une seconde planche `<pas>_bas` le montre défilé jusqu'au bout ; une liste qui ne l'atteint pas rougit le test.
    // Sortie : `MAFIA_PLANCHES_SORTIE` si posée, sinon `Logs/planches-par-ecran/<horodatage>/` — JAMAIS dans `Assets/`. Cible : `MAFIA_PARCOURS_BACK_URL` (mêmes gardes, `CibleDuParcours`).
    // ⚠️ Catégorie PROPRE de la famille capture (`ClichePlanchesParEcran`), hors du filtre MafiaCI ; elle se lance nommément, sur la pile dev, et crée un compte à chaque exécution.
    [MafiaCleanCity.Tests.PhotoSansEntree]
    public class PlanchesParEcranCapturePlayModeTests
    {
        private const string MotDePasse = "planches-neuf-pw";
        private const string VariableSortie = "MAFIA_PLANCHES_SORTIE";
        private const string VariableCible = "MAFIA_PARCOURS_BACK_URL";
        private static readonly (int largeur, int hauteur)[] Resolutions = { (1080, 2400), (1080, 1920) };
        private static int callsignSeq;

        /// <summary>Un écran à photographier : son pas, son nom, comment y aller (une entrée du PLUS par son id stable, ou un onglet du dock), et son cadre de référence NOMMÉ.</summary>
        public readonly struct Ecran
        {
            public readonly string Pas, Nom, EntreeDuPlus, Reference;
            public readonly AppShell.Tab? Onglet;
            public Ecran(string pas, string nom, string entree, AppShell.Tab? onglet, string reference) { Pas = pas; Nom = nom; EntreeDuPlus = entree; Onglet = onglet; Reference = reference; }
        }

        public static readonly Ecran[] Ecrans =
        {
            new Ecran("E01", "㊳ Journal", "le_journal_la_rue", null, "screen_c1/reference-1080x2102.png (cadre 125 de ecrans-brennar-6.html) ; vocabulaire : cadre 145"),
            new Ecran("E02", "㉞ Carnet", "les_ordres_du_soir", null, "carnet/reference-1080x2102.png (cadres 85-91 de ecrans-brennar-6.html)"),
            new Ecran("E03", "㉚ Chaîne d'appro", "la_chaine_d_appro", null, "ecran_appro/reference-1080x2102.png (cadres 48-53 de ecrans-brennar-6.html)"),
            new Ecran("E04", "㉘ Distribution", "la_distribution", null, "ecran_distribution/reference-1080x2102.png (cadres 54-58 de ecrans-brennar-6.html)"),
            new Ecran("E05", "㉛ Loi", "la_loi", null, "ecran_loi/reference-1080x2102.png (cadre 67) + reference-avocat-1080x2102.png (cadre 68) — AUCUN cadre « parloir vide »"),
            new Ecran("E06", "㉝ Démolition", "raser_un_site", null, "ecran_demolition/reference-1080x2102.png (cadres 79-84 de ecrans-brennar-6.html)"),
            new Ecran("E07", "㉓ Boutique", "la_vitrine", null, "compte/reference-㉓-1080x2102.png (cadres 98-100 de ecrans-brennar-6.html)"),
            new Ecran("E08", "⑭ La semaine", "la_semaine", null, "compression/reference-1080x2102.png (cadre NOMINAL 25) ; états v4-25..v4-30 (cadres 25-30 de ecrans-brennar-4.html) ; « au calme » = cadre 29"),
            new Ecran("E09", "⑮ Inspections", "les_inspections", null, "police/reference-⑮-1080x2102.png (cadres 31-35 de ecrans-brennar-6.html)"),
            new Ecran("E10", "㊵ Filière", null, AppShell.Tab.Pipeline, "screen_c2/reference-1080x2102.png (cadres 137-142 de ecrans-brennar-6.html)"),
        };

        private GameObject shellGo;
        private AppShell shell;
        private string dossier, journal, urlAvant;

        [SetUp] public void SetUp() { echecsNotes.Clear(); urlAvant = CibleDuParcours.Appliquer(System.Environment.GetEnvironmentVariable(VariableCible)); MafiaCleanCity.I18n.I18nCatalog.EpinglerLaLangue("fr"); }

        [TearDown]
        public void TearDown()
        {
            DemoIdentityResolver.SortirModeCapture(GetType().Name);
            if (shell != null && shell.ShellCanvas != null) Object.DestroyImmediate(shell.ShellCanvas.gameObject);
            if (shellGo != null) Object.DestroyImmediate(shellGo);
            shell = null; shellGo = null;
            LogAssert.ignoreFailingMessages = false;
            MafiaCleanCity.I18n.I18nCatalog.Oublier();   // TD-576 : le shell amorce le catalogue, la classe le rend
            MafiaCleanCity.I18n.I18nCatalog.LeverLEpingle();   // inconditionnel : une itération arrêtée sur une exception laisserait la sienne
            MafiaCleanCity.I18n.I18nCatalog.LocaleVoulue = "en";
            CibleDuParcours.Restaurer(urlAvant);
        }

        /// <summary>P0 + P1 : le dossier de sortie, un compte NEUF, le shell ouvert et calme. Commun aux deux tests de la classe.</summary>
        private IEnumerator Ouvrir()
        {
            string sortie = System.Environment.GetEnvironmentVariable(VariableSortie);
            dossier = !string.IsNullOrWhiteSpace(sortie) ? sortie.Trim()
                : Path.Combine("Logs", "planches-par-ecran", System.DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
            Directory.CreateDirectory(dossier);
            journal = Path.Combine(dossier, "journal.tsv");
            if (!File.Exists(journal)) File.WriteAllText(journal, "pas\técran\tétat\tréférence\n");
            Debug.Log($"[PLANCHES] planches et journal → {Path.GetFullPath(dossier)}");

            // P0 · inscription d'un compte NEUF (jamais le compte de démo ni le compte de capture gelé)
            var auth = new AuthClient();
            string callsign = SeederSupport.SafeCallsign("planches", ref callsignSeq);
            string errSignup = null;
            yield return auth.SignUp(callsign, MotDePasse, _ => { }, e => errSignup = e);
            Assert.IsNull(errSignup, $"P0 : l'inscription du compte neuf a échoué ({errSignup}) — la pile dev répond-elle ?");
            Noter("P0", "inscription", CibleDuParcours.Bandeau(MafiaCleanCity.AdresseDuBack.Url) + $"compte neuf {DemoIdentityResolver.Empreinte(callsign)} · back visé {MafiaCleanCity.AdresseDuBack.Url}", "—");

            // P1 · le shell, posé comme à l'ouverture de session
            LogAssert.ignoreFailingMessages = true;
            shellGo = new GameObject("PlanchesShell");
            shell = shellGo.AddComponent<AppShell>();
            shell.SetIdentity(callsign, MotDePasse);   // AVANT Start()
            float fin = Time.realtimeSinceStartup + 45f;
            while (string.IsNullOrEmpty(shell.Token) && Time.realtimeSinceStartup < fin) yield return null;
            Assert.IsFalse(string.IsNullOrEmpty(shell.Token), "P1 : le shell n'a pas ouvert de session avec le compte neuf");
            yield return CaptureSousShell.ShellConnecteOuEchoue(shell, callsign, "cliche_planches_par_ecran");
            yield return CaptureSousShell.AlignerLaLangueDuCompte(shell, "fr");   // compte signé par le banc (§5.3 c)
            var echecs = new List<string>();
            yield return CaptureSousShell.AttendreUnShellCalme(shell, echecs);
            Assert.IsEmpty(echecs, "P1 : " + string.Join(" · ", echecs));
        }

        [UnityTest]
        [Category("ClichePlanchesParEcran")]
        [Timeout(900000)]
        public IEnumerator Planches_DesDixEcrans_CompteNeuf_DeuxResolutions()
        {
            yield return Ouvrir();
            trous.Clear();
            // E01-E10 · les dix écrans — un échec s'écrit au journal et le parcours CONTINUE (un écran récalcitrant ne coûte pas les planches suivantes)
            foreach (Ecran e in Ecrans)
                yield return Photographier(Langue.Fr, e);
            Assert.IsEmpty(trous, "liste(s) qui débordent à la résolution de capture sans que le défilement atteigne leur bout (contenu INATTEIGNABLE) :\n" + string.Join("\n", trous));
            Assert.IsEmpty(echecsNotes, "écran(s) non photographié(s) — un ÉCHEC noté au journal n'est pas un vert :\n" + string.Join("\n", echecsNotes));
        }

        /// <summary>⑱ le menu « Plus » (E00) : pas un locataire, donc hors de la table des écrans — compte NEUF, onglet PLUS, aux deux résolutions, haut et (s'il déborde) bas.</summary>
        [UnityTest]
        [Category("ClicheBureauDuPatron")]
        [Timeout(600000)]
        public IEnumerator Planche_MenuPlus_CompteNeuf_DeuxResolutions()
        {
            yield return Ouvrir();
            shell.ActivateTab(AppShell.Tab.More);
            for (int i = 0; i < 20; i++) yield return null;
            Assert.Greater(shell.MenuPlusEntrees, 0, "le menu PLUS est monté avec ses entrées");
            foreach (BandeauEphemere b in UnityEngine.Object.FindObjectsByType<BandeauEphemere>(FindObjectsSortMode.None)) b.Effacer();
            yield return null;
            foreach ((int largeur, int hauteur) in Resolutions)
            {
                // La planche « haut » montre le menu TEL QU'IL S'OUVRE : la planche « bas » de la résolution précédente a laissé la liste défilée.
                yield return CaptureSousShell.CapturerLeShell(shell, largeur, hauteur, Path.Combine(dossier, $"E00_MenuPlus_{largeur}x{hauteur}.png"), Langue.Fr, false, () =>
                {
                    ListeDefilante l = ListeQuiDeborde(shell.ContentSlot);
                    if (l != null) { l.Defilement.verticalNormalizedPosition = 1f; l.Rafraichir(); }
                });
                ListeDefilante liste = null;
                string bas = Path.Combine(dossier, $"E00_MenuPlus_bas_{largeur}x{hauteur}.png");
                yield return CaptureSousShell.CapturerLeShell(shell, largeur, hauteur, bas, Langue.Fr, false, () =>
                {
                    liste = ListeQuiDeborde(shell.ContentSlot);
                    if (liste != null) MafiaCleanCity.CityMap.Tests.ListeDefilantePlayModeTests.DefilerJusquAuBout(liste, null);
                });
                if (liste == null && File.Exists(bas)) File.Delete(bas);
            }
            Noter("E00", "⑱ Menu Plus", $"AppShell.MonterMenuPlus · {shell.MenuPlusEntrees} entrées · compte neuf", "plus/reference-1080x2102.png (cadres 20-21 de ecrans-brennar-6.html)");
        }

        /// <summary>⑤ « la décision du jour » (F4/F5, plaque crème) : compte NEUF, le shell, ⑤ monté en surimpression, une carte FABRIQUÉE (`Afficher`) — le compte neuf n'a pas de carte de tête servie et la capture
        /// gelée exige la paire de capture. ⚠️ L'état est DIT au journal : la carte n'est PAS servie, c'est la mise en scène de la matière et du CTA, pas la balance du jeu.</summary>
        [UnityTest]
        [Category("ClichePlanchesParEcran")]
        [Timeout(600000)]
        public IEnumerator Planche_DecisionDetail_PlaqueCreme_CarteFabriquee()
        {
            yield return Ouvrir();
            shell.MonterLocataireEnSurimpression<DecisionDetailScreenController>();
            DecisionDetailScreenController ecran = null;
            for (float f = Time.realtimeSinceStartup + 15f; ecran == null && Time.realtimeSinceStartup < f;)
            {
                ecran = shell.ContentSlot.GetComponentInChildren<DecisionDetailScreenController>(true);
                yield return null;
            }
            if (ecran == null) { Noter("E11", "⑤ Decision Detail", "ÉCHEC : ⑤ non monté", "decision-du-jour/reference-1080x2102.png (cadre 4 de ecrans-brennar-4.html)"); Assert.Fail("⑤ E11 non monté : rien n'a été photographié"); }
            for (int i = 0; i < 10; i++) yield return null;
            ecran.Afficher(new HlCardDto { card_id = "carte-fabriquee", decision_type_key = "AUTONOMY_REPORTS_PENDING", impact_bucket = "moderate", urgency_bucket = "low", structural = false },
                           new StructuralBudgetDto { used = 0, cap_reached = false });
            for (int i = 0; i < 20; i++) yield return null;
            foreach ((int largeur, int hauteur) in Resolutions)
                yield return CaptureSousShell.CapturerLeShell(shell, largeur, hauteur, Path.Combine(dossier, $"E11_DecisionDetail_{largeur}x{hauteur}.png"), Langue.Fr, false, null);
            Noter("E11", "⑤ Decision Detail", "DecisionDetailScreenController · carte FABRIQUÉE (tactique, portée modérée, urgence faible, jeton libre) — NON servie ; plaque crème F4/F5",
                  "decision-du-jour/reference-1080x2102.png (cadre nominal 4 de ecrans-brennar-4.html ; rapport r1 F4/F5)");
        }

        /// <summary>㊴ LE DOSSIER (E12, f2 08/10 — recapture pour les juges de fin d'écran) : les TROIS vues du cadre 150 (pistes), 151 (acteurs) et 135 (vide), aux deux résolutions. Compte NEUF, le vrai shell,
        /// ㊴ monté en surimpression, puis des corps FABRIQUÉS (`RendrePourTest`, aucun réseau) : un compte neuf n'a ni pistes vivantes ni acteurs, donc les vues pistes et acteurs n'existeraient pas.
        /// La vue est LUE (`Vue`) avant chaque cliché : une vue qui n'est pas celle attendue est un ÉCHEC noté et le test ROUGIT. ⚠️ L'état est DIT au journal : corps FABRIQUÉS (les bandes et les quatre
        /// acteurs de `ForensicScreenPlayModeTests`), la mise en scène de l'écran, pas un état servi.</summary>
        [UnityTest]
        [Category("ClichePlanchesParEcran")]
        [Timeout(600000)]
        public IEnumerator Planche_Dossier_TroisVues_CorpsFabriques()
        {
            yield return Ouvrir();
            shell.MonterLocataireEnSurimpression<MafiaCleanCity.Operational.ForensicScreenController>();
            MafiaCleanCity.Operational.ForensicScreenController ecran = null;
            for (float f = Time.realtimeSinceStartup + 15f; ecran == null && Time.realtimeSinceStartup < f;)
            {
                ecran = shell.ContentSlot.GetComponentInChildren<MafiaCleanCity.Operational.ForensicScreenController>(true);
                yield return null;
            }
            if (ecran == null) { Noter("E12", "㊴ Le dossier", "ÉCHEC : ㊴ non monté", "Tools/juge-visuel/INDEX.md ㊴ (cadres 150, 151, 135 de ecrans-brennar-6.html)"); Assert.Fail("㊴ E12 non monté : rien n'a été photographié"); }
            for (int i = 0; i < 10; i++) yield return null;

            var bandes = new MafiaCleanCity.Operational.GetForensicResponseDto { audit_risk_bucket = "clean", effluent_visibility_bucket = "visible", lifestyle_alarm_bucket = "quiet" };
            var vides = new MafiaCleanCity.Operational.GetForensicResponseDto { audit_risk_bucket = "clean", effluent_visibility_bucket = "clear", lifestyle_alarm_bucket = "quiet" };
            var roster = new[]
            {
                new MafiaCleanCity.Operational.ActeurDto { actorType = "lawyer", status = "steady", actorRef = "4f21aaaa" },
                new MafiaCleanCity.Operational.ActeurDto { actorType = "clerk", status = "nervous", actorRef = "9c07bbbb" },
                new MafiaCleanCity.Operational.ActeurDto { actorType = "clerk", status = "unavailable", actorRef = "1b44cccc" },
                new MafiaCleanCity.Operational.ActeurDto { actorType = "lawyer", status = "gone", actorRef = "7e90dddd" },
            };
            const string ref150 = "Tools/juge-visuel/INDEX.md ㊴ — cadre 150 (pistes) de ecrans-brennar-6.html", ref151 = "Tools/juge-visuel/INDEX.md ㊴ — cadre 151 (acteurs) de ecrans-brennar-6.html",
                         ref135 = "Tools/juge-visuel/INDEX.md ㊴ — cadre 135 (état vide) de ecrans-brennar-6.html";

            // vue PISTES (cadre 150)
            ecran.RendrePourTest(bandes, roster);
            for (int i = 0; i < 20; i++) yield return null;
            if (ecran.Vue != MafiaCleanCity.Operational.VueDossier.Pistes) { Noter("E12", "㊴ Le dossier — pistes", "ÉCHEC : la vue est " + ecran.Vue + ", pas Pistes", ref150); Assert.Fail("㊴ E12 : la vue pistes n'est pas celle montrée"); }
            foreach ((int largeur, int hauteur) in Resolutions)
                yield return CaptureSousShell.CapturerLeShell(shell, largeur, hauteur, Path.Combine(dossier, $"E12_Dossier_Pistes_{largeur}x{hauteur}.png"), Langue.Fr, false, null);
            Noter("E12", "㊴ Le dossier — pistes", "ForensicScreenController · vue Pistes · corps FABRIQUÉS (audit clean, effluent visible, train de vie quiet ; 4 acteurs) — NON servis", ref150);

            // vue ACTEURS (cadre 151) : la PORTE, bascule locale
            ecran.Basculer();
            for (int i = 0; i < 20; i++) yield return null;
            if (ecran.Vue != MafiaCleanCity.Operational.VueDossier.Acteurs) { Noter("E12", "㊴ Le dossier — acteurs", "ÉCHEC : la vue est " + ecran.Vue + ", pas Acteurs", ref151); Assert.Fail("㊴ E12 : la vue acteurs n'est pas celle montrée"); }
            foreach ((int largeur, int hauteur) in Resolutions)
                yield return CaptureSousShell.CapturerLeShell(shell, largeur, hauteur, Path.Combine(dossier, $"E12_Dossier_Acteurs_{largeur}x{hauteur}.png"), Langue.Fr, false, null);
            Noter("E12", "㊴ Le dossier — acteurs", "ForensicScreenController · vue Acteurs (après la porte) · mêmes corps FABRIQUÉS : un acteur par statut (steady, nervous, unavailable, gone) — NON servis", ref151);

            // vue VIDE (cadre 135) : effluent clear + roster vide servi
            ecran.RendrePourTest(vides, new MafiaCleanCity.Operational.ActeurDto[0]);
            for (int i = 0; i < 20; i++) yield return null;
            if (ecran.Vue != MafiaCleanCity.Operational.VueDossier.Vide) { Noter("E12", "㊴ Le dossier — vide", "ÉCHEC : la vue est " + ecran.Vue + ", pas Vide", ref135); Assert.Fail("㊴ E12 : la vue vide n'est pas celle montrée"); }
            foreach ((int largeur, int hauteur) in Resolutions)
                yield return CaptureSousShell.CapturerLeShell(shell, largeur, hauteur, Path.Combine(dossier, $"E12_Dossier_Vide_{largeur}x{hauteur}.png"), Langue.Fr, false, null);
            Noter("E12", "㊴ Le dossier — vide", "ForensicScreenController · vue Vide · corps FABRIQUÉS (effluent clear, roster vide servi) — NON servis", ref135);
            Assert.IsEmpty(echecsNotes, "vue(s) non photographiée(s) — un ÉCHEC noté au journal n'est pas un vert :\n" + string.Join("\n", echecsNotes));
        }

        // ═══ ㊴ ACHETER DU RENSEIGNEMENT (TD-988, CLIENT-1 12/11 — fin d'écran, pour les deux juges) ═══════════════════════════════════════════════════════════════════════════
        // Les QUATRE états des cadres 173-176 (atelier/renseignement-39-2026-11-12) : prix servi et 3 gestes vifs · après un achat (`watching`) · refus 402 · refus 404 sur la 2ᵉ ligne.
        // Compte NEUF, vrai shell, ㊴ en surimpression, corps FABRIQUÉS (patron E12) : aucun compte n'a d'acteurs au roster ET le prix servi (f2 12/11). Le POST d'achat n'est pas
        // atteignable par les routes joueur (TD-1183) : sa RÉPONSE est fabriquée par `ReponseDAchatPourTest`, recopiée de la forme servie (`return` de ia-intel-purchase.service.ts,
        // enveloppe d'erreur du back). Le geste est un CLIC DE PRODUCTION (`ProductionClickSupport.Click`, jamais `onClick.Invoke`). CHAQUE planche le DIT au journal.
        // ⚠️ L'état « après achat » vient APRÈS le 404 : la ligne 404 reste éteinte pour la SESSION de l'écran ; elle est remise à zéro (champ privé, réflexion) — comme un écran remonté —
        // pour que la planche montre le cadre 174 (lignes 2 et 3 vives), et c'est DIT au journal.
        private static readonly MafiaCleanCity.Operational.ActeurDto[] RosterRenseignement =
        {
            new MafiaCleanCity.Operational.ActeurDto { actorType = "lawyer", status = "steady", actorRef = "4f21aaaa" },
            new MafiaCleanCity.Operational.ActeurDto { actorType = "clerk", status = "nervous", actorRef = "9c07bbbb" },
            new MafiaCleanCity.Operational.ActeurDto { actorType = "clerk", status = "unavailable", actorRef = "1b44cccc" },
            new MafiaCleanCity.Operational.ActeurDto { actorType = "lawyer", status = "gone", actorRef = "7e90dddd" },
        };
        private const string CorpsAchatServi = "{\"ok\":true,\"payload\":{\"data\":{\"purchaseId\":\"p-capture\",\"band\":\"watching\",\"costCents\":800000}}}";
        private static string CorpsRefusServi(string code, string cle) =>
            "{\"ok\":false,\"payload\":{\"error\":{\"code\":\"" + code + "\",\"message\":\"message de dev\",\"user_facing_i18n_key\":\"" + cle + "\"}}}";

        [UnityTest]
        [Category("ClicheRenseignement39")]
        [Timeout(600000)]
        public IEnumerator Planche_Renseignement_QuatreEtats_CorpsFabriques()
        {
            yield return Ouvrir();
            shell.MonterLocataireEnSurimpression<MafiaCleanCity.Operational.ForensicScreenController>();
            MafiaCleanCity.Operational.ForensicScreenController ecran = null;
            for (float f = Time.realtimeSinceStartup + 15f; ecran == null && Time.realtimeSinceStartup < f;)
            {
                ecran = shell.ContentSlot.GetComponentInChildren<MafiaCleanCity.Operational.ForensicScreenController>(true);
                yield return null;
            }
            const string refs = "Tools/acheter-renseignement-39/maquette-reference/cadre-";
            if (ecran == null) { Noter("E14", "㊴ Renseignement", "ÉCHEC : ㊴ non monté", refs + "173..176.png"); Assert.Fail("㊴ E14 non monté : rien n'a été photographié"); }
            for (int i = 0; i < 10; i++) yield return null;
            Assert.IsNotNull(UnityEngine.EventSystems.EventSystem.current, "le shell n'a pas d'EventSystem : aucun clic de production possible");

            var bandes = new MafiaCleanCity.Operational.GetForensicResponseDto { audit_risk_bucket = "clean", effluent_visibility_bucket = "visible", lifestyle_alarm_bucket = "quiet" };
            ecran.RendrePourTest(bandes, RosterRenseignement, null, 800000L);
            for (int i = 0; i < 5; i++) yield return null;
            ecran.Basculer();
            for (int i = 0; i < 20; i++) yield return null;
            const string corps = "corps FABRIQUÉS (audit clean, effluent visible, train de vie quiet ; 4 acteurs steady/nervous/unavailable/gone ; prix servi 800000 centimes) — NON servis";

            // +0 · prix servi, 3 gestes vifs (cadre 173)
            yield return PhotographierEtat(Langue.Fr, ecran, "E14a", "㊴ Renseignement — prix dit, 3 gestes", 3, false, null, corps, refs + "173.png");

            // +2 · refus 402 sur la 1ʳᵉ ligne (cadre 175)
            ecran.ClientPourTest.ReponseDAchatPourTest = () => (402L, CorpsRefusServi("PAYMENT_REQUIRED", "error.payment.required"));
            yield return Toucher(ecran, 0);
            yield return PhotographierEtat(Langue.Fr, ecran, "E14c", "㊴ Renseignement — refus 402", 3, false, "PAYMENT_REQUIRED",
                corps + " · réponse du POST FABRIQUÉE : 402 PAYMENT_REQUIRED (clé error.payment.required), clic de production sur la ligne 1", refs + "175.png");

            // +3 · refus 404 sur la 2ᵉ ligne (cadre 176)
            ecran.ClientPourTest.ReponseDAchatPourTest = () => (404L, CorpsRefusServi("RESOURCE_NOT_FOUND", "error.resource.not_found"));
            yield return Toucher(ecran, 1);
            yield return PhotographierEtat(Langue.Fr, ecran, "E14d", "㊴ Renseignement — refus 404, 2ᵉ ligne", 2, false, "RESOURCE_NOT_FOUND",
                corps + " · réponse du POST FABRIQUÉE : 404 RESOURCE_NOT_FOUND, clic de production sur la ligne 2 (éteinte pour la session)", refs + "176.png");

            // +1 · après un achat `watching` sur la 1ʳᵉ ligne (cadre 174) — la ligne 404 remise à zéro AVANT (voir l'en-tête)
            var champ = typeof(MafiaCleanCity.Operational.ForensicScreenController).GetField("acteursSansRien",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            Assert.IsNotNull(champ, "acteursSansRien introuvable : le champ a été renommé");
            ((HashSet<string>)champ.GetValue(ecran)).Clear();
            ecran.ClientPourTest.ReponseDAchatPourTest = () => (200L, CorpsAchatServi);
            yield return Toucher(ecran, 0);
            yield return PhotographierEtat(Langue.Fr, ecran, "E14b", "㊴ Renseignement — après achat (watching)", 2, true, null,
                corps + " · réponse du POST FABRIQUÉE : 200 {purchaseId, band: watching, costCents 800000}, clic de production sur la ligne 1 ; la ligne 404 de l'état précédent REMISE À ZÉRO (réflexion)", refs + "174.png");
            Assert.IsEmpty(echecsNotes, "état(s) non photographié(s) — un ÉCHEC noté au journal n'est pas un vert :\n" + string.Join("\n", echecsNotes));
        }

        /// <summary>Clic de PRODUCTION sur le `.rg` de la ligne `i`, puis laisse la coroutine d'achat finir (la réponse fabriquée ne fait pas de réseau).</summary>
        private IEnumerator Toucher(MafiaCleanCity.Operational.ForensicScreenController ecran, int i)
        {
            Transform rg = RacineDossier().transform.Find($"Elast/Contenu/Acteurs/Acteur{i}/Renseignement");
            Assert.IsNotNull(rg, $"ligne {i} : pas de `.rg`");
            Button b = rg.GetComponent<Button>();
            Assert.IsTrue(b != null && b.interactable, $"ligne {i} : le `.rg` n'est pas allumé");
            int avant = ecran.RequetesEmises;
            Assert.IsTrue(ProductionClickSupport.Click(b), $"ligne {i} : le clic de production n'a atteint aucun gestionnaire");
            for (int k = 0; k < 20; k++) yield return null;
            Assert.AreEqual(avant + 1, ecran.RequetesEmises, $"ligne {i} : la requête d'achat n'est pas partie");
        }

        private static GameObject RacineDossier()
        {
            GameObject r = GameObject.Find("ForensicRoot");
            Assert.IsNotNull(r, "ForensicRoot introuvable sous le shell");
            return r;
        }

        /// <summary>Lit l'état (gestes allumés, `.rgr`, code de refus), remet la liste en haut, photographie aux deux résolutions et note au journal. Un état qui
        /// n'est pas celui du cadre est un ÉCHEC noté.</summary>
        private IEnumerator PhotographierEtat(Langue langueDeclaree, MafiaCleanCity.Operational.ForensicScreenController ecran, string pas, string nom, int allumes, bool revele,
                                              string codeRefus, string etat, string reference)
        {
            var ecarts = new List<string>();
            if (ecran.Vue != MafiaCleanCity.Operational.VueDossier.Acteurs) ecarts.Add("vue " + ecran.Vue);
            if (ecran.GestesAllumes != allumes) ecarts.Add($"gestes allumés {ecran.GestesAllumes} ≠ {allumes}");
            bool aRevele = RacineDossier().transform.Find("Elast/Contenu/Acteurs/Acteur0/Revele") != null;
            if (aRevele != revele) ecarts.Add($"`.rgr` sur la 1ʳᵉ ligne : {aRevele}");
            if (ecran.DernierCodeDeRefus != codeRefus) ecarts.Add($"code de refus {ecran.DernierCodeDeRefus ?? "aucun"} ≠ {codeRefus ?? "aucun"}");
            if (ecarts.Count > 0) { Noter(pas, nom, "ÉCHEC : " + string.Join(" · ", ecarts), reference); yield break; }
            if (ecran.FenetreDefilante != null && ecran.FenetreDefilante.Defilement != null)
            {
                ecran.FenetreDefilante.Defilement.StopMovement();
                ecran.FenetreDefilante.Defilement.verticalNormalizedPosition = 1f;
            }
            for (int i = 0; i < 5; i++) yield return null;
            foreach ((int largeur, int hauteur) in Resolutions)
                yield return CaptureSousShell.CapturerLeShell(shell, largeur, hauteur, Path.Combine(dossier, $"{pas}_Renseignement_{largeur}x{hauteur}.png"), langueDeclaree, false, null);
            // juge visuel r1 (12/11, F1/F2) : à 1080×1920 la 4ᵉ ligne est sous le bord de la fenêtre. Planche « _bas » : la fenêtre DÉFILÉE JUSQU'EN BAS, course MESURÉE dans le
            // régime de capture (patron E13 du 11/11) et la 4ᵉ ligne (`gone`) dite visible ou non ; une liste qui déborde sans atteindre son bout rougit.
            RectTransform quatrieme = (RectTransform)RacineDossier().transform.Find("Elast/Contenu/Acteurs/Acteur3");
            foreach ((int largeur, int hauteur) in Resolutions)
            {
                MafiaCleanCity.CityMap.Tests.ListeDefilantePlayModeTests.Course course = default;
                yield return CaptureSousShell.CapturerLeShell(shell, largeur, hauteur, Path.Combine(dossier, $"{pas}_Renseignement_bas_{largeur}x{hauteur}.png"), langueDeclaree, false, () =>
                    course = MafiaCleanCity.CityMap.Tests.ListeDefilantePlayModeTests.DefilerJusquAuBout(ecran.FenetreDefilante, quatrieme));
                string mesure = $"fenêtre {course.Fenetre:0.#} u, contenu {course.Contenu:0.#} u, course attendue {course.Attendue:0.#} u, remontée {course.Remontee:0.#} u ⇒ "
                    + (course.Deborde ? (course.AtteintLeBout ? "DÉBORDE et ATTEINT son bout" : "DÉBORDE et N'ATTEINT PAS son bout") : "ne déborde pas")
                    + $" · 4ᵉ ligne (parti) entière dans la fenêtre : {(course.DernierVisible ? "OUI" : "NON")}";
                Noter(pas, $"{nom} — défilé jusqu'en bas — {largeur}x{hauteur}", mesure, reference);
                if (course.Deborde && !course.AtteintLeBout) echecsNotes.Add($"{pas} {largeur}x{hauteur} : la liste déborde sans atteindre son bout : {mesure}");
                if (!course.DernierVisible) echecsNotes.Add($"{pas} {largeur}x{hauteur} : défilée jusqu'en bas, la 4ᵉ ligne n'est pas entière dans la fenêtre : {mesure}");
                ecran.FenetreDefilante.Defilement.verticalNormalizedPosition = 1f;
            }
            Noter(pas, nom, $"ForensicScreenController · vue Acteurs · {etat} · gestes allumés {ecran.GestesAllumes} · phrase du panneau « {ecran.PhraseDeRefus ?? "—"} » · pied « {Nu(RacineDossier().transform.Find("Pied/Note").GetComponent<TMPro.TextMeshProUGUI>().text)} »", reference);
        }

        private static string Nu(string riche) => System.Text.RegularExpressions.Regex.Replace(riche ?? "", "<[^>]+>", "");

        // ═══ ㊴ LE DOSSIER, SERVI PAR LA VRAIE PILE (f2 11/11, pour le juge-données moment 2) ═══════════════════════════════════════════════════════════════════════════
        // Pas de corps fabriqué : l'écran se charge LUI-MÊME (`GET /v1/me/forensic`, `GET /v1/me/internal-affairs/actors`) sous le vrai shell, avec le bundle i18n SERVI (FR, puis EN : le catalogue est
        // rechargé par `GET /v1/i18n/bundle?locale=en` et l'écran recharge ses données). Les comptes sont JETABLES et PRÉPARÉS HORS DU TEST (`MAFIA_DOSSIER_COMPTES` = « callsign,callsign,callsign », mot de passe
        // `pw-<callsign>`) : (1) « quiet » — état NATUREL du compte (la ligne `lifestyle_audit_state` écrite par le recrutement, à zéro), rien posé ; (2) « noticed » et (3) « watched » — l'état est POSÉ PAR SQL
        // (UPDATE de la ligne du premier lieutenant du compte : noticed = last_gap 15000 / consecutive_flag_months 1 ; watched = last_gap 15000 / consecutive_flag_months 2 / tail_ramp_stage 'passive') : ce n'est PAS l'atteinte réelle,
        // qui passe par le tick standing-gap-heat. Tout le reste (bandes, nom, clés, mots) est ce que la pile sert. Chaque planche DIT cet état au journal.
        private const string VariableComptesDossier = "MAFIA_DOSSIER_COMPTES";

        private void FermerLeShell()
        {
            DemoIdentityResolver.SortirModeCapture(GetType().Name);
            if (shell != null && shell.ShellCanvas != null) Object.DestroyImmediate(shell.ShellCanvas.gameObject);
            if (shellGo != null) Object.DestroyImmediate(shellGo);
            shell = null; shellGo = null;
            MafiaCleanCity.I18n.I18nCatalog.Oublier();
        }

        /// <summary>P0-P1 sous une identité DÉJÀ inscrite (compte jetable préparé hors du test) : le dossier de sortie, le shell ouvert et calme.</summary>
        private IEnumerator OuvrirSous(string callsign)
        {
            string sortie = System.Environment.GetEnvironmentVariable(VariableSortie);
            dossier = !string.IsNullOrWhiteSpace(sortie) ? sortie.Trim()
                : Path.Combine("Logs", "planches-par-ecran", System.DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
            Directory.CreateDirectory(dossier);
            journal = Path.Combine(dossier, "journal.tsv");
            if (!File.Exists(journal)) File.WriteAllText(journal, "pas\técran\tétat\tréférence\n");
            LogAssert.ignoreFailingMessages = true;
            shellGo = new GameObject("PlanchesShell");
            shell = shellGo.AddComponent<AppShell>();
            shell.SetIdentity(callsign, "pw-" + callsign);   // AVANT Start()
            float fin = Time.realtimeSinceStartup + 45f;
            while (string.IsNullOrEmpty(shell.Token) && Time.realtimeSinceStartup < fin) yield return null;
            Assert.IsFalse(string.IsNullOrEmpty(shell.Token), "P1 : le shell n'a pas ouvert de session avec le compte jetable préparé");
            yield return CaptureSousShell.ShellConnecteOuEchoue(shell, callsign, "cliche_planches_par_ecran");
            var echecs = new List<string>();
            yield return CaptureSousShell.AttendreUnShellCalme(shell, echecs);
            Assert.IsEmpty(echecs, "P1 : " + string.Join(" · ", echecs));
        }

        [UnityTest]
        [Category("ClicheDossierServi")]
        [Timeout(900000)]
        public IEnumerator Planche_Dossier_ServiParLaPile_TroisEtats_FrEtEn()
        {
            string comptes = System.Environment.GetEnvironmentVariable(VariableComptesDossier);
            Assert.IsFalse(string.IsNullOrWhiteSpace(comptes), $"{VariableComptesDossier} est exigé : « quiet,noticed,watched » (callsigns de comptes jetables préparés)");
            string[] cs = comptes.Split(',');
            Assert.IsTrue(cs.Length == 3 || cs.Length == 4, $"{VariableComptesDossier} : trois comptes (quiet, noticed, watched) ou quatre (+ visible : effluent « visible », FR seul)");
            string[] etats = { "quiet", "noticed", "watched", "visible" };
            string[] poses =
            {
                "état NATUREL du compte (ligne lifestyle_audit_state écrite par le recrutement, à zéro) — RIEN posé",
                "état POSÉ PAR SQL : UPDATE de la ligne du premier lieutenant du compte (last_gap 15000, consecutive_flag_months 1, tail_ramp_stage none) — l'atteinte réelle passe par le tick standing-gap-heat",
                "état POSÉ PAR SQL : UPDATE de la ligne du premier lieutenant du compte (last_gap 15000, consecutive_flag_months 2, tail_ramp_stage passive) — l'atteinte réelle passe par le tick standing-gap-heat",
                "état POSÉ PAR SQL : INSERT d'UNE ligne block_effluent_register pour ce compte jetable (last_deviation 2.0, soit ≥ σ 1,5 et < 3,0 ⇒ effluent « visible » ; train de vie quiet, rien posé) — l'atteinte réelle passe par le scan d'inspecteur",
            };
            bool signe = false;
            for (int k = 0; k < cs.Length; k++)
                foreach (string langue in k == 3 ? new[] { "fr" } : new[] { "fr", "en" })
                {
                    // Le shell ne se re-rendait pas quand le catalogue changeait ; depuis l'événement du catalogue, il le fait, et il lit la langue du COMPTE au boot.
                    // ⇒ C'est l'ÉPINGLE, lue dans `Amorcer`, qui choisit le bundle de chaque itération : le shell amorce lui-même la bonne langue. `Oublier()` ne la lève pas,
                    // donc chaque itération RE-POSE la sienne, et la lève après ses écritures.
                    MafiaCleanCity.I18n.I18nCatalog.Oublier();
                    MafiaCleanCity.I18n.I18nCatalog.EpinglerLaLangue(langue);
                    yield return OuvrirSous(cs[k].Trim());
                    Assert.AreEqual(langue, MafiaCleanCity.I18n.I18nCatalog.Locale, $"le catalogue n'est pas le bundle {langue} servi");
                    if (!signe) { yield return Signer(); signe = true; }
                    shell.MonterLocataireEnSurimpression<MafiaCleanCity.Operational.ForensicScreenController>();
                    MafiaCleanCity.Operational.ForensicScreenController ecran = null;
                    for (float f = Time.realtimeSinceStartup + 15f; ecran == null && Time.realtimeSinceStartup < f;)
                    {
                        ecran = shell.ContentSlot.GetComponentInChildren<MafiaCleanCity.Operational.ForensicScreenController>(true);
                        yield return null;
                    }
                    Assert.IsNotNull(ecran, $"㊴ non monté ({etats[k]} {langue})");
                    for (float f = Time.realtimeSinceStartup + 25f; ecran.DernierChargement == null && Time.realtimeSinceStartup < f;) yield return null;
                    Assert.IsNotNull(ecran.DernierChargement, $"㊴ ({etats[k]} {langue}) : `GET /v1/me/forensic` n'a rien rendu — la pile répond-elle ?");
                    for (int i = 0; i < 30; i++) yield return null;
                    string nom = ecran.DernierChargement.lifestyle_lieutenant_name;
                    if (k == 3)
                    {
                        Assert.AreEqual("visible", ecran.DernierChargement.effluent_visibility_bucket, "㊴ (visible) : la pile sert une autre bande d'effluent — l'état n'est pas celui annoncé");
                        Assert.AreEqual("quiet", ecran.DernierChargement.lifestyle_alarm_bucket, "㊴ (visible) : le train de vie reste naturel");
                    }
                    else
                    {
                        Assert.AreEqual(etats[k], ecran.DernierChargement.lifestyle_alarm_bucket, $"㊴ ({etats[k]}) : la pile sert une autre bande — l'état n'est pas celui annoncé");
                        if (k == 0) Assert.IsTrue(string.IsNullOrEmpty(nom), "quiet : aucun nom servi"); else Assert.IsFalse(string.IsNullOrEmpty(nom), $"{etats[k]} : un nom devrait être servi");
                    }
                    foreach ((int largeur, int hauteur) in Resolutions)
                        yield return CaptureSousShell.CapturerLeShell(shell, largeur, hauteur, Path.Combine(dossier, $"E13_Dossier_{etats[k]}_{langue}_{largeur}x{hauteur}.png"), langue == "fr" ? Langue.Fr : Langue.En, false, null);
                    // juge-visuel ㊴ (11/11) : à 1080×1920 le bas des cartes est effacé par le fondu de la fenêtre défilante. La planche « _bas » (watched, FR) montre la fenêtre des pistes DÉFILÉE JUSQU'EN BAS, et
                    // le journal MESURE la course dans le régime de capture (la liste déborde-t-elle ? le contenu atteint-il son bout ?) — même méthode que `Photographier` (`ListeQuiDeborde` + `DefilerJusquAuBout`).
                    if (k == 2 && langue == "fr")
                        foreach ((int largeur, int hauteur) in Resolutions)
                        {
                            ListeDefilante liste = null;
                            MafiaCleanCity.CityMap.Tests.ListeDefilantePlayModeTests.Course course = default;
                            yield return CaptureSousShell.CapturerLeShell(shell, largeur, hauteur, Path.Combine(dossier, $"E13_Dossier_{etats[k]}_fr_bas_{largeur}x{hauteur}.png"), langue == "fr" ? Langue.Fr : Langue.En, false, () =>
                            {
                                liste = ListeQuiDeborde(shell.ContentSlot);
                                if (liste != null) course = MafiaCleanCity.CityMap.Tests.ListeDefilantePlayModeTests.DefilerJusquAuBout(liste, null);
                            });
                            string mesure = liste == null
                                ? "la fenêtre des pistes NE DÉBORDE PAS dans le régime de capture (contenu − fenêtre < 12 u) : rien à défiler, la planche _bas montre le même état"
                                : $"la fenêtre des pistes DÉBORDE (fenêtre {course.Fenetre:0.#} u, contenu {course.Contenu:0.#} u, course attendue {course.Attendue:0.#} u, remontée {course.Remontee:0.#} u) et {(course.AtteintLeBout ? "ATTEINT son bout" : "N'ATTEINT PAS son bout")}";
                            Noter("E13", $"㊴ Le dossier — {etats[k]} — FR — défilé jusqu'en bas — {largeur}x{hauteur}", mesure, "Tools/juge-visuel/39-dossier-nom-lieutenant/fin-ecran-2026-11-11/rapport.md (cartes effacées à 1080×1920)");
                            if (liste != null && !course.AtteintLeBout) echecsNotes.Add($"㊴ {largeur}x{hauteur} : la liste déborde sans atteindre son bout (contenu inatteignable) : {mesure}");
                        }
                    var d = ecran.DernierChargement;
                    Noter("E13", $"㊴ Le dossier — {etats[k]} — {langue.ToUpperInvariant()}",
                          $"ForensicScreenController · vue {ecran.Vue} · SERVI par la pile (vrai shell, compte jetable {DemoIdentityResolver.Empreinte(cs[k].Trim())}, bundle {langue} servi, épinglé avant le shell) : audit {d.audit_risk_bucket} · effluent {d.effluent_visibility_bucket} · train de vie {d.lifestyle_alarm_bucket} · nom « {d.lifestyle_lieutenant_name} » · clé du mot {d.lifestyle_alarm_label_key} — {poses[k]}",
                          "Tools/juge-donnees/dossier-39-nom-lieutenant/maquette-r2-392643c3/reference/ (cadre 152 piste nommée, cadre 153 nom null ; atelier b2ceebeb)");
                    FermerLeShell();
                    MafiaCleanCity.I18n.I18nCatalog.LeverLEpingle();
                    yield return null;
                }
            Assert.IsEmpty(echecsNotes, "vue(s) non photographiée(s) — un ÉCHEC noté au journal n'est pas un vert :\n" + string.Join("\n", echecsNotes));
        }

        /// <summary>④ P1 AVEC DEUX CARTES EN FILE (f2 07/10) : un compte NEUF n'a qu'une carte (ou aucune), donc la ligne de pluriel n'existerait pas. L'Accueil est RE-MONTÉ (Empire) avec une
        /// réponse `session/open` dont la file porte deux cartes FABRIQUÉES (transport témoin) — c'est AU MONTAGE que le shell choisit la bande de la ligne (`AppShell.BandeFileHaute`, cadre 4) —, photographié
        /// aux deux résolutions, et MESURÉ : la colonne « qui » (nom, gravité, raison, pluriel) TIENT-ELLE dans la ligne ? Un débordement est un A : le journal le dit et le test ROUGIT.
        /// ⛔ Garde corrigée (08/10) : elle comparait les RECTS de la colonne et de la ligne — la mise en page CONTRAINT la colonne à la ligne, elle ne pouvait pas déborder (« tient » à tort, nom et pluriel
        ///    effacés sur la planche). Elle compare maintenant la hauteur PRÉFÉRÉE de la colonne à la hauteur DISPONIBLE (ligne − padding vertical), DANS le régime de capture (`avantRendu`, jamais après :
        ///    le canvas est alors rendu à la vue de jeu).
        /// ⚠️ Les cartes sont FABRIQUÉES (une réplique de lieutenant et une carte de la ville) : c'est la mise en page des deux lignes, pas un état servi.</summary>
        [UnityTest]
        [Category("ClichePlanchesParEcran")]
        [Timeout(600000)]
        public IEnumerator Planche_AccueilFile_DeuxCartes_MesureDuDebordement()
        {
            yield return Ouvrir();
            const string Ref = "04-accueil/r2-2026-10-07/reference/cadre-4-la-suite.png ; atelier master 7d88a65 (ligne haute du cadre 4 : 424 → 506, la raison + « Plusieurs attendent encore »)";
            // Deux variantes (décision f2 08/10 soir : la tête et la suite s'ANCRENT sur le haut RÉEL de la ligne — garde d'effet « aucune intersection, raison sur 1 PUIS
            // 2 lignes, aux deux résolutions ») : (1) la suite au-dessus, raison COURTE (les planches d'avant, mêmes noms) ; (2) une carte de tête au-dessus, raison LONGUE.
            const string RaisonCourte = "L’étagère est vide. Sans pyralin, je ne rallume pas.";
            const string RaisonLongue = "L’étagère est vide depuis hier soir, et sans pyralin je ne rallume pas le labo : il me faut une livraison avant la nuit.";
            var debordements = new List<string>();
            // (3) la tête SERVIE AVEC SES DEUX OPTIONS (juge 09/10, F1/F2 : moitié basse de la carte de tête, pavé or) — les clés que le back sert pour cette carte (`autonomy-reports.provider.ts`), raison courte.
            foreach ((string variante, string raison, bool avecTete, bool avecOptions) in new[] { ("", RaisonCourte, false, false), ("_TeteRaisonLongue", RaisonLongue, true, false), ("_TeteDeuxOptions", RaisonCourte, true, true), ("_TeteNonRapports", RaisonCourte, true, true) })
            {
                var cartes = new[]
                {
                    new MafiaCleanCity.Operational.Exceptions.ExceptionCardDto { exception_id = "fab-1", lieutenant_id = "lt-fab", severity_band = "MODERATE",
                        event_descriptor = raison, lieutenant = new MafiaCleanCity.Operational.Exceptions.ExceptionLieutenantDto { name = "Lt. Kane" } },
                    new MafiaCleanCity.Operational.Exceptions.ExceptionCardDto { exception_id = "fab-2", lieutenant_id = "", severity_band = "MILD", event_descriptor = "Il fait chaud en ville" },
                };
                Assert.IsTrue(ExceptionQueuePanelController.LigneHaute(cartes), "précondition : deux cartes ⇒ la ligne haute du cadre 4");
                // ⛔ (créneau du 08/10 nuit, run 5 : ÉCHEC « la file n'est pas montée ») la raison est RENDUE en réplique (« … », `ExceptionBandes.Replique`) :
                //    la comparer au texte BRUT ne réussissait jamais. On compare à la règle MÊME du rendu.
                string raisonRendue = ExceptionQueuePanelController.RaisonDeLaCarte(cartes[0]);
                Assert.IsNotNull(raisonRendue, "précondition : la carte du lieutenant a une raison à rendre");
                // Le RE-MONTAGE avec la file fabriquée : le chemin de A6 (AccueilCanon), sur le vrai shell connecté.
                // ⛔ (créneau du 08/10 soir) la réponse fabriquée part de la VRAIE session (phase, jour, budgets) : seules la tête et la file changent. Une réponse
                //    neuve publiait la phase « — » (F14) sous un bandeau resté à « Aube », et la garde de phase de `CapturerLeShell` rougissait à juste titre.
                SessionOpenDto reelle = shell.LastSessionOpen;
                Assert.IsNotNull(reelle, "précondition : la session du compte neuf est ouverte");
                SessionOpenDto fabriquee = JsonUtility.FromJson<SessionOpenDto>(JsonUtility.ToJson(reelle));
                fabriquee.JourDeFamille = reelle.JourDeFamille;
                fabriquee.JourDeFamilleALOuverture = reelle.JourDeFamilleALOuverture;
                fabriquee.JourDeFamilleServi = reelle.JourDeFamilleServi;
                // la tête FABRIQUÉE est celle de E11 (même carte, NON servie) ; sans tête, « LA SUITE » prend le dessus de la ligne
                // (4) `_TeteNonRapports` (juge-données ④ r2, 09/10) : une carte qui n'est PAS celle des rapports, à 2 options, pour juger F1/F2 contre le cadre 5 — `DAMAGED_BUILDING_REPAIR`, clés servies par le back
                //     (`hl.option.damaged_building.*`) : la branche « Ce qu'on peut faire » + les 2 options (`EstCarteDesRapports` faux). L'état est nommé au journal par le suffixe du fichier.
                bool nonRapports = variante == "_TeteNonRapports";
                fabriquee.hl_card = avecTete ? new HlCardDto { card_id = "carte-fabriquee", decision_type_key = nonRapports ? "DAMAGED_BUILDING_REPAIR" : "AUTONOMY_REPORTS_PENDING", impact_bucket = "moderate", urgency_bucket = nonRapports ? "elevated" : "low", structural = false,
                    options = !avecOptions ? null : nonRapports
                        ? new[] { new DecisionOptionDto { label = "hl.option.damaged_building.repair_via_queue" }, new DecisionOptionDto { label = "hl.option.damaged_building.leave_damaged" } }
                        : new[] { new DecisionOptionDto { label = "hl.option.autonomy_reports.review_now" }, new DecisionOptionDto { label = "hl.option.autonomy_reports.leave_pending" } } } : null;
                fabriquee.queue = cartes;
                shell.TransportDeSessionPourTest = new SessionFabriquee { Reponse = fabriquee };
                // ⛔ (créneau du 08/10 soir) EMPIRE ne ROUVRE l'Accueil que sur la carte SANS RIEN DESSUS (`SurLaCarteSansRienDessus`, geste G1) : après
                //    `Ouvrir()`, l'Accueil de l'ouverture de session est DÉJÀ en surimpression, et toucher EMPIRE remontait la carte seule (journal :
                //    « [CityMap] Loaded », aucune file) — le test notait ÉCHEC et sortait VERT. On le referme d'abord, comme `AccueilCanon.RouvrirParEmpire`.
                while (shell.SurimpressionOuverte) { shell.Depiler(); yield return null; }
                if (shell.MountedTenantType != typeof(CityMapController)) { shell.ActivateTab(AppShell.Tab.Empire); for (int i = 0; i < 5; i++) yield return null; }
                Assert.IsTrue(shell.SurLaCarteSansRienDessus, "précondition : la carte, sans rien dessus — sinon EMPIRE ne rouvre pas l'Accueil");
                ProductionClickSupport.Click(shell.TabBarRoot.Find("Tab_Empire").GetComponent<Button>());
                ExceptionQueuePanelController file = null;
                float fin = Time.realtimeSinceStartup + 20f;
                while (Time.realtimeSinceStartup < fin)
                {
                    file = shell.ContentSlot.GetComponentsInChildren<ExceptionQueuePanelController>(false).LastOrDefault();
                    if (file != null && file.RaisonRendue == raisonRendue && file.transform.GetComponentsInChildren<Transform>(true).Any(t => t.name == "Row_fab-1")) break;
                    yield return null;
                }
                if (file == null || file.RaisonRendue != raisonRendue || !file.transform.GetComponentsInChildren<Transform>(true).Any(t => t.name == "Row_fab-1"))
                {
                    Noter("A01", "④ Accueil — la file" + variante, "ÉCHEC : le panneau de la file n'est pas monté sur l'Accueil (ou sans la carte fabriquée de cette variante)", Ref);
                    Assert.Fail("④ A01 : la file fabriquée n'est pas montée sur l'Accueil rouvert — rien n'a été mesuré (un ÉCHEC noté n'est pas un vert)");
                }
                // Ce qui est AU-DESSUS de la ligne : la tête (variante 2) ou « LA SUITE », qui se lit par le RÉSEAU (`LaSuitePanelController.Charger`) — sans cette
                // attente, la planche 2400 (prise la première) partait avant elle (créneau du 08/10 soir). On attend qu'elle ait LU, quelle que soit sa réponse.
                if (!avecTete)
                {
                    LaSuitePanelController suite = null;
                    float finSuite = Time.realtimeSinceStartup + 20f;
                    while (Time.realtimeSinceStartup < finSuite)
                    {
                        suite = shell.ContentSlot.GetComponentsInChildren<LaSuitePanelController>(false).LastOrDefault();
                        if (suite != null && suite.Lu) break;
                        yield return null;
                    }
                    Assert.IsTrue(suite != null && suite.Lu, "④ A01 : « LA SUITE » n'a pas lu son état en 20 s — la planche ne montrerait pas l'Accueil entier");
                }
                for (int i = 0; i < 5; i++) yield return null;
                foreach ((int largeur, int hauteur) in Resolutions)
                {
                    string mesure = null;
                    bool deborde = false;
                    // `rebatirAccueil` : les quatre panneaux sont rebâtis À LA RÉSOLUTION (sans lui, la ligne de l'Accueil reste à sa hauteur de montage) ; la MESURE est prise ici, dans le régime de capture.
                    yield return CaptureSousShell.CapturerLeShell(shell, largeur, hauteur, Path.Combine(dossier, $"A01_AccueilFile2Cartes{variante}_{largeur}x{hauteur}.png"), Langue.Fr, true, () =>
                    {
                        file = shell.ContentSlot.GetComponentsInChildren<ExceptionQueuePanelController>(false).LastOrDefault();
                        Canvas.ForceUpdateCanvases();
                        Transform row = file != null ? file.transform.GetComponentsInChildren<Transform>(true).FirstOrDefault(c => c.name == "Row_fab-1") : null;
                        Transform col = row != null ? row.Find("QuiAttend") : null;
                        if (row == null || col == null) { mesure = "ÉCHEC : ligne ou colonne « qui » introuvable"; deborde = true; return; }
                        float bandeH = ((RectTransform)row).rect.height;
                        int padding = row.GetComponent<HorizontalLayoutGroup>().padding.vertical;
                        float disponible = bandeH - padding, voulue = LayoutUtility.GetPreferredHeight((RectTransform)col);
                        deborde = voulue > disponible + 0.5f;
                        TMPro.TextMeshProUGUI r = row.GetComponentsInChildren<TMPro.TextMeshProUGUI>(false).FirstOrDefault(t => t.name == "Raison");
                        int lignesDeRaison = 0;
                        if (r != null) { r.ForceMeshUpdate(); lignesDeRaison = r.textInfo.lineCount; }
                        // L'ANCRAGE : ce qui est au-dessus de la ligne (la tête ou la suite) commence AU-DESSUS de son haut réel — un écart négatif est une intersection (A).
                        Component dessus = avecTete
                            ? (Component)shell.ContentSlot.GetComponentsInChildren<HighestLeverageCardController>(false).LastOrDefault()
                            : shell.ContentSlot.GetComponentsInChildren<LaSuitePanelController>(false).LastOrDefault();
                        if (dessus == null) { mesure = $"ÉCHEC : {(avecTete ? "la carte de tête" : "« LA SUITE »")} introuvable au-dessus de la ligne"; deborde = true; return; }
                        var c4 = new Vector3[4];
                        ((RectTransform)file.transform).GetWorldCorners(c4);
                        float hautLigne = shell.ContentSlot.InverseTransformPoint(c4[1]).y;
                        ((RectTransform)dessus.transform).GetWorldCorners(c4);
                        float basDessus = shell.ContentSlot.InverseTransformPoint(c4[0]).y;
                        float zone = shell.ContentSlot.rect.height - ShellChrome.TopInsetPx - ShellChrome.BottomInsetPx;
                        float ecart = basDessus - hautLigne;
                        bool intersection = ecart < -0.5f;
                        deborde |= intersection;
                        mesure = $"ligne={bandeH:0.#} u · disponible (− padding {padding})={disponible:0.#} u · colonne voulue={voulue:0.#} u · raison=«{file.RaisonRendue}» sur {lignesDeRaison} ligne(s) · pluriel=«{file.PlusieursRendu}» · "
                               + $"{(avecTete ? "tête" : "suite")} au-dessus : écart {ecart:0.#} u ({(zone > 0f ? ecart / zone : 0f):0.0000} de la zone, marge voulue {AppShell.MargeAuDessusDeLaLigne:0.000}) · "
                               + $"{(deborde ? (intersection ? "INTERSECTION (A)" : "DÉBORDE (A)") : "tient")}";
                    });
                    Noter("A01", $"④ file{variante} {largeur}x{hauteur}", mesure ?? "ÉCHEC : aucune mesure prise", Ref);
                    if (deborde || mesure == null) debordements.Add($"{variante} {largeur}x{hauteur} : {mesure}");
                }
            }
            Assert.IsEmpty(debordements, "④ la ligne de file ne tient pas (colonne préférée > disponible) ou ce qui est au-dessus la RECOUPE :\n" + string.Join("\n", debordements));
        }

        // ══════════ APRÈS-GESTE hl-card (chunk 3c, f2 11/11 : « captures avant les juges ») ══════════
        // ⑤ en mode après (cadres 6-7 de `ecrans-brennar-accueil.html`) : cinq issues, et ④ cadre 5 (les DEUX gestes), aux deux résolutions, chaque fichier SIGNÉ
        // `c<HEAD client>_b<X-Server-Build>` (le HEAD vient de `MAFIA_CAPTURE_HEAD`, le build est LU sur `/v1/health` ; `MAFIA_CAPTURE_BUILD` le fait ÉCHOUER s'il diffère).
        // ⚠️ L'ÉTAT est dit au journal : le compte est NEUF et le shell réel (catalogue = le bundle SERVI par la pile) ; les RÉPONSES de `commit` et les corps de refus sont FABRIQUÉS avec
        // les clés que le back sert (`hl.outcome.severed_route.executed`, `hl.after_choice.noted`, `error.hl_card.*`, `error.core_loops.structural_cap_exhausted`) — les PHRASES sont celles du bundle
        // servi, passées par `ApresGesteHl.Vue` (l'unique producteur). L'effet du geste sur le back est prouvé ailleurs (créneau 11/11-c) ; ici on juge le RENDU.
        private string signature;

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

        private static HlCardDto CarteRoute() => new HlCardDto
        {
            card_id = "carte-fabriquee-route", decision_type_key = "SEVERED_ROUTE_REBUILD", impact_bucket = "major", urgency_bucket = "pressing", structural = false, target_count = 2,
            options = new[] { new DecisionOptionDto { label = "hl.option.severed_route.reroute_now" }, new DecisionOptionDto { label = "hl.option.severed_route.leave_severed" } },
        };

        /// <summary>Le toast `BandeauEphemere` (5 s) d'un test précédent (A01 : « Lt. Kane attend vos ordres ») survivait sur H01 et contredisait « Aucune exception en attente » : effacé avant chaque cliché, comme `Photographier`.</summary>
        private static void EffacerLesToasts()
        {
            foreach (BandeauEphemere b in UnityEngine.Object.FindObjectsByType<BandeauEphemere>(FindObjectsSortMode.None)) b.Effacer();
        }

        private static string Corps(string code, string cle) => "{\"error\":{\"code\":\"" + code + "\",\"user_facing_i18n_key\":\"" + cle + "\"}}";

        /// <summary>⑤ AVANT le geste, une carte à DEUX gestes (O21) : la plaque de laiton et la ligne d'or « laisser », puis la carte des rapports (un seul geste). Compte neuf, vrai shell, libellés et conséquences du
        /// bundle SERVI ; les cartes sont FABRIQUÉES (un compte neuf n'en a pas). Mensonger si un geste manque ou si un mot n'est pas servi : le test rougit avant le cliché.</summary>
        [UnityTest]
        [Category("ClicheApresGeste")]
        [Timeout(600000)]
        public IEnumerator Planches_DecisionDetail_DeuxGestes_AvantLeGeste()
        {
            yield return Ouvrir();
            yield return Signer();
            shell.MonterLocataireEnSurimpression<DecisionDetailScreenController>();
            DecisionDetailScreenController ecran = null;
            for (float f = Time.realtimeSinceStartup + 15f; ecran == null && Time.realtimeSinceStartup < f;)
            {
                ecran = shell.ContentSlot.GetComponentInChildren<DecisionDetailScreenController>(true);
                yield return null;
            }
            Assert.IsNotNull(ecran, "⑤ non monté : rien n'a été photographié");
            for (int i = 0; i < 10; i++) yield return null;
            var rapports = new HlCardDto
            {
                card_id = "carte-fabriquee-rapports", decision_type_key = "AUTONOMY_REPORTS_PENDING", impact_bucket = "moderate", urgency_bucket = "low", structural = false, target_count = 1,
                options = new[] { new DecisionOptionDto { label = "hl.option.autonomy_reports.review_now" }, new DecisionOptionDto { label = "hl.option.autonomy_reports.leave_pending" } },
            };
            foreach ((string pas, HlCardDto carte, int gestes) in new[] { ("G10_DeuxGestes", CarteRoute(), 2), ("G11_Rapports", rapports, 1) })
            {
                ecran.Afficher(carte, new StructuralBudgetDto { used = 0, cap_reached = false });
                for (int i = 0; i < 20; i++) yield return null;
                List<GesteDeCarte> attendus = GestesDeLaCarte.Pour(carte);
                Assert.AreEqual(gestes, attendus.Count, pas);
                foreach (DecisionOptionDto o in carte.options) Assert.IsTrue(MafiaCleanCity.I18n.Libelle.EstServie(o.label), pas + " : la pile ne sert pas " + o.label);
                var textes = ecran.GetComponentsInChildren<TMPro.TextMeshProUGUI>(false).Select(t => t.text).ToList();
                foreach (GesteDeCarte g in attendus) Assert.IsTrue(textes.Any(t => string.Equals(t, g.Libelle, System.StringComparison.OrdinalIgnoreCase)), pas + " : « " + g.Libelle + " » n'est pas à l'écran");
                EffacerLesToasts();
                foreach ((int largeur, int hauteur) in Resolutions)
                    yield return CaptureSousShell.CapturerLeShell(shell, largeur, hauteur, Path.Combine(dossier, $"{pas}_{largeur}x{hauteur}_{signature}.png"), Langue.Fr, false, null);
                Noter(pas, "⑤ avant le geste", "carte FABRIQUÉE " + carte.decision_type_key + " · " + string.Join(" / ", attendus.Select(g => g.Libelle + " — " + g.Consequence)), "decision-du-jour/reference-1080x2102.png (cadre 4 de ecrans-brennar-6.html)");
            }
        }

        [UnityTest]
        [Category("ClicheApresGeste")]
        [Timeout(900000)]
        public IEnumerator Planches_ApresGeste_CinqIssues_Cadres6Et7()
        {
            yield return Ouvrir();
            yield return Signer();
            shell.MonterLocataireEnSurimpression<DecisionDetailScreenController>();
            DecisionDetailScreenController ecran = null;
            for (float f = Time.realtimeSinceStartup + 15f; ecran == null && Time.realtimeSinceStartup < f;)
            {
                ecran = shell.ContentSlot.GetComponentInChildren<DecisionDetailScreenController>(true);
                yield return null;
            }
            if (ecran == null) { Noter("G00", "⑤ après-geste", "ÉCHEC : ⑤ non monté", "ecrans-brennar-accueil.html cadres 6-7"); Assert.Fail("⑤ non monté : rien n'a été photographié"); }
            for (int i = 0; i < 10; i++) yield return null;
            HlCardDto carte = CarteRoute();
            var budget = new StructuralBudgetDto { used = 0, cap_reached = false };
            ecran.Afficher(carte, budget);
            for (int i = 0; i < 10; i++) yield return null;

            // `committed` / `structural` comme le back les sert (`hl-card.service.ts`) : `executed` tranche ; `noted` d'une carte consultative NE tranche PAS (l.265, committed=false) ;
            // `noted` d'une carte structurelle CONSOMME la décision de la session (l.245, committed=true, structural=true).
            CommitResponseDto Reponse(string outcome, string cleMot, int faits, bool committed = true, bool structural = false) => new CommitResponseDto
            {
                committed = committed, structural = structural, outcome = outcome, outcome_i18n_key = cleMot,
                executed_ids = Enumerable.Range(0, faits).Select(i => "t" + i).ToArray(), stopped_at_id = "", stopped_at_i18n_key = "", navigate_ids = new string[0],
            };
            ApresGesteHl.IssueDuGeste Refus(string corps) => new ApresGesteHl.IssueDuGeste { Carte = carte, CleDeRefus = MafiaCleanCity.I18n.RefusServi.Cle(corps), PhraseDeRefus = MafiaCleanCity.I18n.RefusServi.Phrase(corps) };

            const string Ref6 = "ecrans-brennar-accueil.html cadre 6 (carte tranchée, tampon, mot-or, ligne-or, jeton)", Ref7 = "ecrans-brennar-accueil.html cadre 7 (la carte reste, mot rouge)";
            var issues = new (string pas, string nom, ApresGesteHl.IssueDuGeste issue, ApresGesteHl.Issue attendue, string dit, string reference)[]
            {
                ("G01", "executed", new ApresGesteHl.IssueDuGeste { Carte = carte, Reponse = Reponse("executed", "hl.outcome.severed_route.executed", 2) }, ApresGesteHl.Issue.Executee,
                    "commit 200 `executed` · 2 cibles faites · clé hl.outcome.severed_route.executed", Ref6),
                ("G02", "noted", new ApresGesteHl.IssueDuGeste { Carte = carte, Reponse = Reponse("noted", "hl.after_choice.noted", 0, committed: false) }, ApresGesteHl.Issue.Notee,
                    "commit 200 `noted` (option « laisser », carte consultative : committed=false, rien n'est tranché) · clé hl.after_choice.noted", Ref6),
                ("G06", "noted_structurelle", new ApresGesteHl.IssueDuGeste { Carte = carte, Reponse = Reponse("noted", "hl.after_choice.noted", 0, committed: true, structural: true) }, ApresGesteHl.Issue.Notee,
                    "commit 200 `noted` d'une carte STRUCTURELLE (committed=true, structural=true : la décision de la session est consommée, jeton « pris ») · clé hl.after_choice.noted", Ref6),
                ("G03", "deja_tranchee", Refus(Corps("HL_CARD_ALREADY_RESOLVED", "error.hl_card.already_resolved")), ApresGesteHl.Issue.DejaTranchee,
                    "409 HL_CARD_ALREADY_RESOLVED · clé error.hl_card.already_resolved", Ref6),
                ("G04", "404_plus_la", Refus(Corps("HL_CARD_NOT_FOUND", "error.hl_card.not_found")), ApresGesteHl.Issue.Disparue,
                    "404 HL_CARD_NOT_FOUND (y c. carte `superseded`) · clé error.hl_card.not_found", Ref6),
                ("G05", "premiere_cible_en_echec", Refus(Corps("CORE_LOOPS_STRUCTURAL_CAP_EXHAUSTED", "error.core_loops.structural_cap_exhausted")), ApresGesteHl.Issue.CarteReste,
                    "refus de la 1ʳᵉ cible · clé error.core_loops.structural_cap_exhausted (domaine, phrase servie)", Ref7),
            };
            foreach (var (pas, nom, issue, attendue, dit, reference) in issues)
            {
                ApresGesteHl.VueApres vue = ApresGesteHl.Vue(issue, carte.target_count, 0, budget);
                if (vue == null || vue.Issue != attendue)
                {
                    Noter(pas, "⑤ après-geste " + nom, $"ÉCHEC : la vue est {(vue == null ? "NULLE" : vue.Issue.ToString())}, pas {attendue} — {dit}", reference);
                    continue;
                }
                ecran.AfficherApresGeste(carte, vue);
                for (int i = 0; i < 20; i++) yield return null;
                EffacerLesToasts();
                yield return null;
                if (!ecran.EnApres || ecran.GraveRendu != vue.Grave || ecran.MotOrRendu != vue.Mot)
                {
                    Noter(pas, "⑤ après-geste " + nom, $"ÉCHEC : ⑤ ne rend pas la vue (EnApres={ecran.EnApres}, grave=«{ecran.GraveRendu}», mot=«{ecran.MotOrRendu}»)", reference);
                    continue;
                }
                foreach ((int largeur, int hauteur) in Resolutions)
                    yield return CaptureSousShell.CapturerLeShell(shell, largeur, hauteur, Path.Combine(dossier, $"{pas}_ApresGeste_{nom}_{signature}_{largeur}x{hauteur}.png"), Langue.Fr, false, null);
                Noter(pas, "⑤ après-geste " + nom, $"{dit} · grave=«{ecran.GraveRendu}» · mot=«{ecran.MotOrRendu}»{(ecran.MotOrRouge ? " (rouge)" : "")} · tampon={ecran.TamponDiagVisible} · déjà={ecran.DejaVisible} · "
                      + $"ligne-or=«{ecran.LigneOrRendue}» · sous-ligne=«{ecran.SousLigneRendue}» · jeton={ecran.JetonEtatRendu} — réponse FABRIQUÉE, phrases du bundle SERVI, compte neuf", reference);
            }
            Assert.IsEmpty(echecsNotes, "issue(s) non photographiée(s) — un ÉCHEC noté au journal n'est pas un vert :\n" + string.Join("\n", echecsNotes));
        }

        /// <summary>④ cadre 5 — la carte de tête AVEC SES DEUX GESTES (agir / laisser), montée sur l'Accueil par le vrai shell (session fabriquée : un compte neuf n'a pas de carte de tête servie),
        /// les libellés des options sont ceux du bundle SERVI (`hl.option.severed_route.*`). Même signature que ⑤.</summary>
        [UnityTest]
        [Category("ClicheApresGeste")]
        [Timeout(600000)]
        public IEnumerator Planche_AccueilTete_Cadre5_DeuxGestes_Signee()
        {
            yield return Ouvrir();
            yield return Signer();
            const string Ref = "ecrans-brennar-accueil.html cadre 5 (la carte de tête, deux gestes)";
            SessionOpenDto reelle = shell.LastSessionOpen;
            Assert.IsNotNull(reelle, "précondition : la session du compte neuf est ouverte");
            SessionOpenDto fabriquee = JsonUtility.FromJson<SessionOpenDto>(JsonUtility.ToJson(reelle));
            fabriquee.JourDeFamille = reelle.JourDeFamille;
            fabriquee.JourDeFamilleALOuverture = reelle.JourDeFamilleALOuverture;
            fabriquee.JourDeFamilleServi = reelle.JourDeFamilleServi;
            fabriquee.hl_card = CarteRoute();
            fabriquee.queue = new MafiaCleanCity.Operational.Exceptions.ExceptionCardDto[0];
            shell.TransportDeSessionPourTest = new SessionFabriquee { Reponse = fabriquee };
            while (shell.SurimpressionOuverte) { shell.Depiler(); yield return null; }
            if (shell.MountedTenantType != typeof(CityMapController)) { shell.ActivateTab(AppShell.Tab.Empire); for (int i = 0; i < 5; i++) yield return null; }
            Assert.IsTrue(shell.SurLaCarteSansRienDessus, "précondition : la carte, sans rien dessus — sinon EMPIRE ne rouvre pas l'Accueil");
            ProductionClickSupport.Click(shell.TabBarRoot.Find("Tab_Empire").GetComponent<Button>());
            HighestLeverageCardController tete = null;
            for (float fin = Time.realtimeSinceStartup + 20f; Time.realtimeSinceStartup < fin;)
            {
                tete = shell.ContentSlot.GetComponentsInChildren<HighestLeverageCardController>(false).LastOrDefault();
                if (tete != null && tete.AgirButton != null && tete.LaisserButton != null && tete.AgirButton.gameObject.activeInHierarchy) break;
                yield return null;
            }
            if (tete == null || tete.AgirButton == null || !tete.AgirButton.gameObject.activeInHierarchy)
            {
                Noter("H01", "④ cadre 5", "ÉCHEC : la carte de tête et ses deux gestes ne sont pas montés sur l'Accueil", Ref);
                Assert.Fail("④ cadre 5 non monté : rien n'a été photographié");
            }
            for (int i = 0; i < 10; i++) yield return null;
            EffacerLesToasts();
            yield return null;
            foreach ((int largeur, int hauteur) in Resolutions)
                yield return CaptureSousShell.CapturerLeShell(shell, largeur, hauteur, Path.Combine(dossier, $"H01_AccueilTete_Cadre5_{signature}_{largeur}x{hauteur}.png"), Langue.Fr, true, null);
            Noter("H01", "④ cadre 5", $"HighestLeverageCardController · carte SEVERED_ROUTE_REBUILD FABRIQUÉE (session fabriquée, 2 options) · gestes=«{string.Join(" | ", tete.LibellesDesBoutons)}» · options=«{string.Join(" | ", tete.OptionsRendues)}» · compte neuf, bundle SERVI", Ref);
            Assert.IsEmpty(echecsNotes, "cadre 5 non photographié — un ÉCHEC noté au journal n'est pas un vert :\n" + string.Join("\n", echecsNotes));
        }

        /// <summary>Une réponse `session/open` FABRIQUÉE (le re-montage de l'Accueil de A01) — le patron de `AccueilCanonPlayModeTests.TransportTemoin`.</summary>
        private sealed class SessionFabriquee : ITransportDeSession
        {
            public SessionOpenDto Reponse;
            public IEnumerator Fermer(string jeton, System.Action<long, string> echec) { yield break; }
            public IEnumerator Ouvrir(string jeton, System.Action<SessionOpenDto> ok, System.Action<long, string> echec) { ok(Reponse); yield break; }
        }

        private IEnumerator Photographier(Langue langue, Ecran e)
        {
            if (e.Onglet.HasValue) shell.ActivateTab(e.Onglet.Value);
            else
            {
                shell.ActivateTab(AppShell.Tab.More);
                for (int i = 0; i < 5; i++) yield return null;
                Button entree = Descendant(shell.ContentSlot, "MenuPlus_" + e.EntreeDuPlus)?.GetComponent<Button>();
                if (entree == null) { Noter(e.Pas, e.Nom, $"ÉCHEC : entrée « MenuPlus_{e.EntreeDuPlus} » introuvable", e.Reference); yield break; }
                if (!ProductionClickSupport.Click(entree)) { Noter(e.Pas, e.Nom, "ÉCHEC : l'entrée refuse le clic de production", e.Reference); yield break; }
            }
            for (int i = 0; i < 12; i++) yield return null;
            // F6 (juge d'ensemble r3) : le toast `BandeauEphemere` (canon `hud-brennar.html:82`, top:78px, 5 s) est posé sur le losange du manomètre ; la maquette ne le porte dans aucun des cadres de la série 6
            // et la planche le photographiait sur la SEULE première page (E01) : on l'efface avant chaque cliché, comme une animation se prend à t=0.
            foreach (BandeauEphemere b in UnityEngine.Object.FindObjectsByType<BandeauEphemere>(FindObjectsSortMode.None)) b.Effacer();
            yield return null;
            MonoBehaviour monte = shell.MountedTenantGameObject != null ? shell.MountedTenantGameObject.GetComponent(shell.MountedTenantType) as MonoBehaviour : null;
            if (monte == null) { Noter(e.Pas, e.Nom, "ÉCHEC : aucun locataire monté", e.Reference); yield break; }
            string etat = null;
            yield return Charger(monte, s => etat = s);
            foreach ((int largeur, int hauteur) in Resolutions)
                yield return CaptureSousShell.CapturerLeShell(shell, largeur, hauteur, Path.Combine(dossier, $"{e.Pas}_{Ascii(e.Nom)}_{largeur}x{hauteur}.png"), langue, false, null);
            // cause 7 : une liste dont le contenu déborde est photographiée AUSSI défilée jusqu'au bout.
            // ⛔⛔ MESURÉE DANS LE RÉGIME DE CAPTURE, PAR RÉSOLUTION (instruit le 08/10 : E05 ㉛, E06 ㉝, E10 ㊵ « ContenuDepasse vrai, planches _bas identiques »).
            //    Avant, le débordement était lu APRÈS les deux captures, quand `CapturerLeShell` a rendu le canvas à la VUE DE JEU (1280×960 u) : il décrivait un
            //    autre écran. ㊵ « +59,7 u » = une boîte de chaîne écrasée à 0 et une fenêtre de −2×Px(7) ; ㉛ « +1326 u » = ~40 u à 1920 + l'écart de hauteur de
            //    canvas ; à 1080×2400 et 1080×1920 les trois écrans TENAIENT (planches : aucun ascenseur), des _bas identiques étaient donc JUSTES.
            //    Maintenant : la liste est cherchée et défilée DANS `avantRendu` (après la mise en page de la résolution cible), par son ScrollRect, et l'EFFET est
            //    mesuré (le contenu a-t-il remonté de toute sa course ?) ; une liste qui tient n'a pas de planche _bas ; une liste qui déborde sans atteindre son
            //    bout, ou dont la planche _bas est identique, est un TROU (contenu inatteignable) : le journal le dit et le test rougit en fin de parcours.
            var parResolution = new List<string>();
            foreach ((int largeur, int hauteur) in Resolutions)
            {
                string haut = Path.Combine(dossier, $"{e.Pas}_{Ascii(e.Nom)}_{largeur}x{hauteur}.png"), bas = Path.Combine(dossier, $"{e.Pas}_{Ascii(e.Nom)}_bas_{largeur}x{hauteur}.png");
                ListeDefilante liste = null;
                MafiaCleanCity.CityMap.Tests.ListeDefilantePlayModeTests.Course course = default;
                yield return CaptureSousShell.CapturerLeShell(shell, largeur, hauteur, bas, langue, false, () =>
                {
                    liste = ListeQuiDeborde(shell.ContentSlot);
                    if (liste != null) course = MafiaCleanCity.CityMap.Tests.ListeDefilantePlayModeTests.DefilerJusquAuBout(liste, null);
                });
                if (liste == null)
                {
                    if (File.Exists(bas)) File.Delete(bas);
                    parResolution.Add($"{hauteur} : tout tient (contenu − fenêtre < 12 u, mesuré à {largeur}x{hauteur})");
                    continue;
                }
                bool identiques = File.Exists(haut) && File.Exists(bas) && File.ReadAllBytes(haut).SequenceEqual(File.ReadAllBytes(bas));
                string ou = $"« {Chemin(liste.transform, shell.ContentSlot)} » fenêtre {course.Fenetre:0.#} u, contenu {course.Contenu:0.#} u";
                if (identiques || !course.AtteintLeBout)
                {
                    string detail = $"{ou}, remonté de {course.Remontee:0.#} u sur {course.Attendue:0.#}{(identiques ? ", planche _bas IDENTIQUE" : "")}";
                    trous.Add($"{e.Pas} {e.Nom} {largeur}x{hauteur} : {detail}");
                    parResolution.Add($"{hauteur} : ⚠️ TROU — {detail}");
                }
                else parResolution.Add($"{hauteur} : déborde de {course.Attendue:0.#} u ({ou}), remonté jusqu'au bout — planche _bas prise");
            }
            Noter(e.Pas, e.Nom, $"{shell.MountedTenantType.Name} · {etat} · {string.Join(" · ", parResolution)}", e.Reference);
        }

        /// <summary>Les TROUS du parcours (liste qui déborde dans le régime de capture sans atteindre son bout) : écrits au journal, puis le test rougit une fois toutes les planches prises.</summary>
        private readonly List<string> trous = new List<string>();
        /// <summary>Chaque `Noter` dont l'état commence par « ÉCHEC » (créneau du 08/10 soir : A01 notait ÉCHEC et sortait VERT) — le test qui l'a noté rougit en fin de parcours.</summary>
        private readonly List<string> echecsNotes = new List<string>();

        /// <summary>La liste qui déborde dans la mise en page COURANTE : active, fenêtre de hauteur POSITIVE (une fenêtre écrasée n'est pas une liste qui déborde : ㊵ du 08/10),
        /// course ≥ 12 u. La plus grande course l'emporte (un écran à plusieurs listes : celle qui cache le plus).</summary>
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

        private static string Ascii(string nom) =>
            new string(nom.Where(c => c < 128 && char.IsLetterOrDigit(c)).ToArray());

        private static IEnumerator Charger(MonoBehaviour ecran, System.Action<string> etat)
        {
            string[] finis = { "RenduTermine", "QueueLoaded", "DashboardLoaded", "CardLoaded", "IsLoaded", "ReportsLoaded", "RenderedEmptyState", "ProposeAchatTermine" };
            string[] comptes = { "RendusEffectues", "RenderedCardCount" };
            string[] objets = { "LastLoadedReview", "DernierChargement", "DernierChargementProjection" };
            // ⛔ Les écrans à PLUSIEURS chargements (juge groupé du 07/10) : ㊳ rend `DernierChargement` AVANT ses deux autres listes (la planche à 2400 n'était pas dans l'état de celle à 1920), ㉘ n'avait AUCUN
            // drapeau reconnu (attente fixe de 6 s). On attend TOUS ceux que l'écran expose : `RenduTermine` (㊳), `DernierChargementCouriers` ET `DernierChargementProjection` (㉘).
            // ⛔ ㉘ (juge d'ensemble r2, F5-b) : l'état « aucun relais » pose `DerniereErreur` AVANT de rendre l'état vide et AVANT de chercher le geste « acheter un relais » (réseau : `GetDistricts`, puis un `Interior`
            //    par quartier). Le verdict « erreur » rendait la main à cet instant : la planche à 2400 était prise SANS le geste, celle à 1920 AVEC (le réseau avait répondu entre les deux prises). Pour un écran qui
            //    expose `ProposeAchatTermine`, `DerniereErreur` n'est qu'un DIAGNOSTIC (il ne met pas fin à l'attente) et la fin du chargement — geste compris — est attendue ; l'état « aucun relais » n'a ni
            //    courriers ni projection à attendre.
            string[] tousRequis = { "RenduTermine", "DernierChargementCouriers", "DernierChargementProjection", "ProposeAchatTermine" };
            string[] erreurs = { "DerniereErreur", "LastError", "QueueError", "CardError", "AuthError" };
            System.Type t = ecran.GetType();
            if (t.GetProperty("ProposeAchatTermine") != null) erreurs = erreurs.Where(n => n != "DerniereErreur").ToArray();
            System.Func<string, object> lire = n => { var p = t.GetProperty(n); try { return p?.GetValue(ecran); } catch { return null; } };
            bool connu = finis.Concat(comptes).Concat(objets).Any(n => t.GetProperty(n) != null);
            if (!connu)
            {
                for (float f = Time.realtimeSinceStartup + 6f; Time.realtimeSinceStartup < f;) yield return null;
                etat("attente fixe de 6 s (l'écran n'expose aucun drapeau de chargement)");
                yield break;
            }
            string Verdict()
            {
                foreach (string n in erreurs) if (lire(n) is string e && !string.IsNullOrEmpty(e)) return $"erreur {n}=«{e}»";
                foreach (string n in finis) if (lire(n) is bool b && b) return $"chargé ({n})";
                foreach (string n in comptes) if (lire(n) is int k && k > 0) return $"rendu ({n}={k})";
                foreach (string n in objets) if (lire(n) != null) return $"chargé ({n})";
                return null;
            }
            string v = null;
            for (float f = Time.realtimeSinceStartup + 20f; v == null && Time.realtimeSinceStartup < f;) { v = Verdict(); yield return null; }
            if (v != null && !v.StartsWith("erreur"))
                for (float f = Time.realtimeSinceStartup + 20f; Time.realtimeSinceStartup < f;)
                {
                    bool manque = false;
                    foreach (string n in tousRequis)
                        if (t.GetProperty(n) != null)
                        {
                            if (n.StartsWith("DernierChargement") && lire("AucunRelais") is bool aucun && aucun) continue;   // ㉘ sans relais : rien à charger
                            object x = lire(n); if (x == null || (x is bool bx && !bx)) manque = true;
                        }
                    foreach (string n in erreurs) if (lire(n) is string e && !string.IsNullOrEmpty(e)) manque = false;
                    if (!manque) break;
                    yield return null;
                }
            if (v != null && lire("EtatVide") is bool vide && vide) v += " · état vide";
            if (v != null && lire("AucunRelais") is bool sansRelais && sansRelais)
                v += " · aucun relais" + (lire("BlocDAchatDeRelais") is int bloc && bloc >= 0 ? " · AVEC le geste d'achat" : " · SANS geste d'achat (aucun bloc libre)");
            for (int i = 0; i < 20; i++) yield return null;
            etat(v ?? "⚠️ NON ABOUTI en 20 s — la planche montre l'écran tel qu'il est à 20 s");
        }

        private void Noter(string pas, string ecran, string etat, string reference)
        {
            File.AppendAllText(journal, $"{pas}\t{ecran}\t{etat}\t{reference}\n");
            if (etat.StartsWith("ÉCHEC")) echecsNotes.Add($"{pas} {ecran} : {etat}");
            Debug.Log($"[PLANCHES] {pas} · {ecran} · {etat}");
        }

        private static Transform Descendant(Transform racine, string nom)
        {
            foreach (Transform t in racine.GetComponentsInChildren<Transform>(true)) if (t.name == nom) return t;
            return null;
        }
    }

    /// <summary>La TABLE des écrans de `PlanchesParEcran` : dix écrans, chacun avec son pas, un moyen d'y aller et un cadre de référence NOMMÉ. Pure, hors réseau.</summary>
    public class PlanchesParEcranTableTests
    {
        [Test, Category("ClichePlanchesParEcran")]
        public void T1_DixEcrans_ChacunSonCadreDeReference_PasUnique_UnSeulMoyenDAller()
        {
            var e = PlanchesParEcranCapturePlayModeTests.Ecrans;
            Assert.AreEqual(10, e.Length);
            Assert.AreEqual(10, e.Select(x => x.Pas).Distinct().Count(), "pas uniques");
            Assert.AreEqual(10, e.Select(x => x.Nom).Distinct().Count());
            foreach (var x in e)
            {
                Assert.IsFalse(string.IsNullOrWhiteSpace(x.Reference), x.Nom + " : le cadre de référence est NOMMÉ");
                Assert.AreNotEqual(string.IsNullOrEmpty(x.EntreeDuPlus), x.Onglet == null ? true : false, x.Nom + " : exactement un moyen d'y aller (entrée du PLUS ou onglet)");
            }
        }
    }
}
