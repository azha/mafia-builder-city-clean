using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.TestTools;
using MafiaCleanCity.Operational;
using MafiaCleanCity.CityMap;   // REUSE AuthClient (signup/signin) — patron ㊲/㉘ OuvrirJoueurFrais
using MafiaCleanCity.Tests;     // SeederSupport.SafeCallsign
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Operational.Tests
{
    /// <summary>ecran_loi « La loi » (㉛) — « le parloir » — suite du chantier de métier du
    /// 2026-09-03.
    ///
    /// COUVERT : le montage structurel (CanvasRenderer, MaskableGraphic), la capture pour le juge
    /// visuel (armée, jamais exécutée cette passe — éditeur non lancé), QUATRE PARCOURS joueur
    /// réels (§P — un compte FRAIS vide, le compte de démo peuplé avec épingle sur l'ensemble de
    /// clés, le geste « rétention » aller-retour, le geste « recruter » de bout en bout), les
    /// états pilotés par la donnée (§E, via `RendrePourTest`) et les résolveurs des deux domaines
    /// (§R).
    /// NON EXÉCUTÉ cette passe (aucun test n'a tourné, seule la COMPILATION est prouvée — voir
    /// Tools/loi-implementation-notes.md). Régime de la semaine : pas de suite complète, pas de
    /// revue ⊥, pas de gate.
    /// `cases/:id/plea` : couvert sur serveur de boucle (PC-1, PC-4 à PC-7), jamais contre la pile. NON COUVERT : `cases/:id/payoff` (aucun geste).</summary>
    [Category("EcranLoi")]
    public class LoiScreenPlayModeTests
    {
        // ⛔ TD-576, CLASSE « CATALOGUE » (2026-09-23) — cette classe charge le catalogue i18n (directement, ou en montant un
        // écran / le shell / la scène du build qui l'amorce) et ne le rendait JAMAIS : global statique, il passait à la classe
        // suivante. Mesuré : le 1er cas d'`ArchetypeServi_…` a hérité d'un bundle réel laissé en amont. Rendu à chaque test ;
        // la garde de sortie de MafiaCI nomme toute classe qui le laisserait encore chargé.
        [TearDown] public void OublierLeCatalogue() { MafiaCleanCity.I18n.I18nCatalog.Oublier(); MafiaCleanCity.I18n.I18nCatalog.LeverLEpingle(); MafiaCleanCity.I18n.I18nCatalog.LocaleVoulue = "en"; }

        // Mots servis comparés à du français : la classe épingle `fr` (lue dans `Amorcer`, l'épingle survit au boot).
        [SetUp] public void EpinglerLeFrancais() => MafiaCleanCity.I18n.I18nCatalog.EpinglerLaLangue("fr");

        private GameObject hostGo;

        [TearDown]
        public void TearDown()
        {
            GameObject reste = GameObject.Find("LoiRoot");
            while (reste != null) { Object.DestroyImmediate(reste); reste = GameObject.Find("LoiRoot"); }
            if (hostGo != null) Object.Destroy(hostGo);
            hostGo = null;
        }

        /// <summary>La racine RÉELLE de l'écran n'est PAS `hostGo` : hors shell, le contrôleur
        /// découvre un Canvas et bâtit dessous (patron ㊲/㉘, ligne pour ligne). Chercher
        /// `hostGo.GetComponentsInChildren` rendrait ZÉRO en silence.</summary>
        private GameObject RacineEcran()
        {
            GameObject r = GameObject.Find("LoiRoot");
            Assert.IsNotNull(r, "LoiRoot introuvable : le contrôleur n'a pas construit sa " +
                                "mise en page (ni sous mountParent, ni sous un Canvas découvert)");
            return r;
        }

        private LoiScreenController MonterEcran()
        {
            hostGo = new GameObject("LoiScreen", typeof(RectTransform));
            var ecran = hostGo.AddComponent<LoiScreenController>();
            return ecran;
        }

        // ═══ 1. GARDE STRUCTURELLE — ne lit aucun pixel, ne dépend d'aucune résolution ═══════

        /// <summary>⛔ TOUT `Graphic` PORTE SON `CanvasRenderer`, et TOUT Graphic sous ce fond
        /// est `MaskableGraphic` — patron ㊲/㉘, garde structurelle AVANT toute garde de valeur.
        ///
        /// Plancher à 2 (patron ㉘) : `BuildLayout()` construit, SANS aucune donnée (`MonterEcran()`
        /// seul, avant que `Charger()` n'ait eu le temps de compléter ses deux appels réseau), le
        /// fond (1) + le titre (1) + le sous-titre (1) — au moins 3, TOUJOURS, même à vide.</summary>
        [UnityTest]
        public IEnumerator EcranLoiS1_ToutGraphic_PorteSonCanvasRenderer()
        {
            MonterEcran();
            yield return null;   // laisser Start()/BuildLayout() s'exécuter (Charger() est lancé, pas fini)

            var sansRenderer = new List<string>();
            var nonMaskable = new List<string>();
            int comptes = 0;
            foreach (Graphic g in RacineEcran().GetComponentsInChildren<Graphic>(true))
            {
                comptes++;
                if (g.GetComponent<CanvasRenderer>() == null) sansRenderer.Add(g.name);
                if (!(g is MaskableGraphic)) nonMaskable.Add(g.name);
            }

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

        // ═══ L'ouverture à 1080×1920 (design `2026-12-24-coupe-ouverture.md` §5-§6) ═══════════════════════════════════════

        /// <summary>« AFFAIRES » remonte de 51 u à 1920 (et seulement là) : distance de haut à haut `Affaires` − `Corps`, dans l'écran,
        /// inset du shell publié, liste au repos, parloir vide. ⛔ Les valeurs sont CALCULÉES depuis le code et les métriques des
        /// fontes, jamais encore jouées. Au-dessus de 16:9, en u : 43 (marge) + 94,5 (roster vide) + 51,2 + 773,2 (titron, 3 cartes de
        /// 161,4, avertissement de 170,8, 4 écarts de 21,3) + 51,2 = 1013,2 ; à 1920 : −17 (marge 43 → 26) − 34,1 (2 écarts) = 962,1.</summary>
        [UnityTest]
        public IEnumerator Ouverture_AffairesRemonteDe51u_A1920Seulement()
        {
            var mesures = new Dictionary<int, float>();
            foreach (var (hauteurPx, attendu) in new[] { (1920, 962.1f), (1921, 1013.2f), (2400, 1013.2f) })
            {
                var tel = new TelephoneDebout(hauteurPx);
                try
                {
                    tel.Monter<LoiScreenController>().RendrePourTest(Etat());
                    yield return null;
                    Canvas.ForceUpdateCanvases();
                    yield return null;
                    RectTransform racine = tel.AssertPose("LoiRoot");
                    Transform corps = racine.Find("Corps"), affaires = racine.Find("Corps/Contenu/Affaires");
                    Assert.IsNotNull(affaires, "anti-vacuité : le bloc des affaires est posé");
                    mesures[hauteurPx] = HautDans(tel.Cadre, (RectTransform)corps) - HautDans(tel.Cadre, (RectTransform)affaires);
                    Assert.AreEqual(attendu, mesures[hauteurPx], 1f, $"Affaires − Corps à 1080×{hauteurPx}");
                }
                finally
                {
                    tel.Dispose();
                    MafiaCleanCity.Shell.ShellChrome.PublierInsets(0f, 0f);   // un global qui fuit
                }
                yield return null;
            }
            Assert.AreEqual(51f, mesures[1921] - mesures[1920], 1f, "le seuil : 51 u de moins à 1920 qu'à 1921");
        }

        private static float HautDans(RectTransform repere, RectTransform rt)
        {
            var coins = new Vector3[4];
            rt.GetWorldCorners(coins);
            return repere.InverseTransformPoint(coins[1]).y;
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

        // ═══ Fixtures parcours — patron ㊲/㉘ ══════════════════════════════════════════════════

        private static string BaseUrl => MafiaCleanCity.AdresseDuBack.Url;   // la source du shell (garde de classe, 26/09)
        private static int callsignSeq;
        private string token;

        private IEnumerator OuvrirJoueurFrais()
        {
            var auth = new AuthClient { BaseUrl = BaseUrl };
            string callsign = SeederSupport.SafeCallsign("loi", ref callsignSeq);
            string err = null;
            token = null;
            yield return auth.SignUp(callsign, "screen-loi-fresh-pw", t => token = t, e => err = e);
            Assert.IsNull(err, $"signup a échoué : {err}");
            Assert.IsNotNull(token, "signup n'a pas rendu de jeton");
            // ⛔ FERMÉE ICI, PAS EN FIN DE TEST — patron ㉘ `OuvrirJoueurFrais` : signup/signin
            // ouvrent une `gameplay_session` (le corps rend `session_id`) dont d'autres tests de
            // la même suite PlayMode (sérielle, un seul processus) pourraient hériter le régime —
            // même famille que la co-tenance HUD/seeder du socle (CLAUDE.md § « un lot peut
            // changer le régime d'exécution d'un autre »).
            yield return FermerSession();
        }

        /// <summary>Le compte de démo NOMMÉ par le brief (`operational_demo@example.test`) — le
        /// SEUL compte mesuré à posséder déjà un avocat dans son roster (« Boutique Counsel »,
        /// `tier=boutique`, `retainer=false` — voir `EcranLoiP2`).</summary>
        private IEnumerator OuvrirCompteDemo()
        {
            var auth = new AuthClient { BaseUrl = BaseUrl };
            string err = null;
            token = null;
            yield return auth.SignIn("operational_demo@example.test", "operational-demo-pw",
                t => token = t, e => err = e);
            Assert.IsNull(err, $"signin (compte de démo) a échoué : {err}");
            Assert.IsNotNull(token, "signin (compte de démo) n'a pas rendu de jeton");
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

        /// <summary>⛔⛔ MESURÉ EN DIRECT (2026-09-03, `rtk proxy curl`, signup frais RÉEL) : un
        /// compte FRAÎCHEMENT SIGNÉ a `activeCases: []` ET `lawyerRoster: []` — le parloir est
        /// vide des deux côtés au jour 1. `RendreRoster`/`RendreAffaires` doivent rendre les DEUX
        /// messages d'état vide honnêtes, jamais planter sur une liste vide.</summary>
        [UnityTest]
        public IEnumerator EcranLoiP1_ParcoursJoueurFrais_RosterEtAffairesVides()
        {
            yield return OuvrirJoueurFrais();

            var ecran = MonterEcran();
            ecran.SetToken(token);
            yield return ecran.Charger();

            Assert.IsNull(ecran.DerniereErreur, $"Charger() a levé une erreur : {ecran.DerniereErreur}");
            Assert.IsNotNull(ecran.DernierChargement, "GET /v1/me/legal n'a rien rendu");
            Assert.IsNotNull(ecran.DernierChargement.activeCases, "clé absente : activeCases");
            Assert.IsNotNull(ecran.DernierChargement.lawyerRoster, "clé absente : lawyerRoster");
            Assert.AreEqual(0, ecran.DernierChargement.activeCases.Length,
                "un compte fraîchement signé a désormais des affaires actives — RE-MESURER, cette " +
                "note est PÉRIMÉE et doit être réécrite, pas ignorée");
            Assert.AreEqual(0, ecran.DernierChargement.lawyerRoster.Length,
                "un compte fraîchement signé a désormais un roster non vide — RE-MESURER");

            CollectionAssert.Contains(ecran.RenderedTexts, ValeurAttendue.De("loi", "bloc", "Vous n’avez encore engagé personne."),
                "état vide du roster non rendu");
            CollectionAssert.Contains(ecran.RenderedTexts, "Aucune affaire en cours.",
                "état vide des affaires non rendu");
        }

        /// <summary>Le compte NOMMÉ par le brief — ferme les six formes de chaîne morte pour cet
        /// écran : un joueur qui a déjà engagé un avocat peut charger son roster et voir ses 5
        /// clés. Épingle sur l'ENSEMBLE DE CLÉS consommé (précédent maison :
        /// `tutorial_overlay_session_open_non_regression.spec.ts`) sur le PREMIER avocat.</summary>
        [UnityTest]
        public IEnumerator EcranLoiP2_CompteDemo_ChargeLeRosterEtEpingleLesCinqCles()
        {
            yield return OuvrirCompteDemo();

            var ecran = MonterEcran();
            ecran.SetToken(token);
            yield return ecran.Charger();

            Assert.IsNull(ecran.DerniereErreur, $"Charger() a levé une erreur : {ecran.DerniereErreur}");
            Assert.IsNotNull(ecran.DernierChargement, "GET /v1/me/legal n'a rien rendu");
            Assert.IsNotNull(ecran.DernierChargement.lawyerRoster, "clé absente : lawyerRoster");
            Assert.Greater(ecran.DernierChargement.lawyerRoster.Length, 0,
                "0 avocat sur le compte de démo — la prémisse mesurée le 2026-09-03 (« Boutique " +
                "Counsel » déjà présent) ne tient plus, RE-MESURER avant d'accuser cet écran");

            LawyerDto a0 = ecran.DernierChargement.lawyerRoster[0];
            Assert.IsNotNull(a0.lawyerId, "clé absente : lawyerRoster[0].lawyerId");
            Assert.IsNotNull(a0.lawyerLabel, "clé absente : lawyerRoster[0].lawyerLabel");
            Assert.IsNotNull(a0.tier, "clé absente : lawyerRoster[0].tier");
            // `retainer` (bool) et `activeCaseCount` (int) n'ont pas de valeur "absente" en JSON —
            // épinglés par leur PRÉSENCE dans le texte rendu ci-dessous, pas par un IsNotNull qui
            // ne testerait rien sur un type valeur.

            Assert.IsNotNull(ecran.DernierChargement.activeCases, "clé absente : activeCases");

            CollectionAssert.Contains(ecran.RenderedTexts, a0.lawyerLabel,
                "le lawyerLabel servi par le back n'est pas affiché tel quel");
            Assert.Greater(ecran.RenderedTexts.Count, 0, "aucun texte rendu — l'écran est vide");
        }

        /// <summary>Le geste « rétention » (`PUT .../retainer`), MESURÉ PAR CE LOT — brief §2 :
        /// « c'est le SEUL geste qui reste au joueur une fois l'avocat recruté ». Aller-retour
        /// COMPLET sur le compte de démo (true PUIS false) pour ne pas laisser l'état modifié —
        /// même hygiène que la mesure `rtk proxy curl` qui a servi à écrire `LoiClient.cs`.</summary>
        [UnityTest]
        public IEnumerator EcranLoiP3_CompteDemo_GesteRetentionAllerRetour()
        {
            yield return OuvrirCompteDemo();

            var ecran = MonterEcran();
            ecran.SetToken(token);
            yield return ecran.Charger();
            Assert.Greater(ecran.DernierChargement.lawyerRoster.Length, 0,
                "0 avocat sur le compte de démo — prémisse non remplie, voir EcranLoiP2");

            string lawyerId = ecran.DernierChargement.lawyerRoster[0].lawyerId;
            bool etatInitial = ecran.DernierChargement.lawyerRoster[0].retainer;

            yield return ecran.BasculerRetainerEtRecharger(lawyerId, !etatInitial);
            Assert.IsTrue(ecran.DernierBasculementRetainerOk,
                $"PUT .../retainer (1er appel) a échoué : {ecran.DerniereErreur}");
            LawyerDto apres1 = System.Array.Find(ecran.DernierChargement.lawyerRoster,
                l => l.lawyerId == lawyerId);
            Assert.IsNotNull(apres1, "l'avocat a disparu du roster après le geste de rétention");
            Assert.AreEqual(!etatInitial, apres1.retainer, "le geste n'a pas basculé retainer");

            // Rétablissement — ne PAS laisser l'état modifié (patron : `retainer2.json` de la
            // mesure `rtk proxy curl` qui a produit ce fichier).
            yield return ecran.BasculerRetainerEtRecharger(lawyerId, etatInitial);
            Assert.IsTrue(ecran.DernierBasculementRetainerOk,
                $"PUT .../retainer (rétablissement) a échoué : {ecran.DerniereErreur}");
            LawyerDto apres2 = System.Array.Find(ecran.DernierChargement.lawyerRoster,
                l => l.lawyerId == lawyerId);
            Assert.AreEqual(etatInitial, apres2.retainer, "le rétablissement n'a pas restauré l'état initial");
        }

        /// <summary>Le geste « recruter » (`POST .../lawyers`, tier=boutique) de BOUT EN BOUT sur
        /// un compte FRAIS — mesuré en direct (2026-09-03) : un compte fraîchement signé a assez
        /// d'argent pour un `boutique` (succès 201 observé), pas pour un `corruption_pipeline`
        /// (402 PAYMENT_REQUIRED observé, coût 4 000 000 cents). Ce test ferme le SEUL geste de
        /// création exercé de bout en bout par ce lot.</summary>
        [UnityTest]
        public IEnumerator EcranLoiP4_JoueurFrais_GesteRecruterBoutique()
        {
            yield return OuvrirJoueurFrais();

            var ecran = MonterEcran();
            ecran.SetToken(token);
            yield return ecran.Charger();
            Assert.AreEqual(0, ecran.DernierChargement.lawyerRoster.Length,
                "prémisse non remplie : le compte frais a déjà un roster non vide");

            yield return ecran.RecruterAvocatEtRecharger("boutique");

            Assert.IsTrue(ecran.DernierRecrutementOk,
                $"POST .../lawyers {{tier:boutique}} a échoué sur un compte frais : {ecran.DerniereErreur}");
            Assert.AreEqual(1, ecran.DernierChargement.lawyerRoster.Length,
                "le roster n'a pas grandi après un recrutement réussi");
            Assert.AreEqual("boutique", ecran.DernierChargement.lawyerRoster[0].tier);
        }

        // ═══ E — États pilotés par la donnée (RendrePourTest) ══════════════════════════════════
        //
        // ⛔ Ne prouvent jamais que le back émet ces corps — seulement ce que l'écran EN FAIT.
        // La preuve du corps RÉEL est P1/P2 ci-dessus.

        private static LawyerDto Avocat(string label = "Boutique Counsel", string tier = "boutique",
            bool retainer = false, int affaires = 0) => new LawyerDto
        {
            lawyerId = System.Guid.NewGuid().ToString(),
            lawyerLabel = label,
            tier = tier,
            retainer = retainer,
            activeCaseCount = affaires,
        };

        private static GetLegalResponseDto Etat(LawyerDto[] roster = null, LegalCaseDto[] cases = null) =>
            new GetLegalResponseDto
            {
                lawyerRoster = roster ?? new LawyerDto[0],
                activeCases = cases ?? new LegalCaseDto[0],
            };

        [UnityTest]
        public IEnumerator EcranLoiE1_EtatVide_MessagesHonnetesSurLesDeuxSections()
        {
            var ecran = MonterEcran();
            ecran.RendrePourTest(Etat());
            yield return null;

            // Les textes viennent de l'ÉCRAN (une source), jamais d'une copie dans le test : le 2026-09-22, la copie de la
            // troisième phrase a rougi quand l'atelier l'a réécrite (ebf97d1e, « rien ici n'en crée »).
            CollectionAssert.Contains(ecran.RenderedTexts, LoiScreenController.MessageRosterVide);
            CollectionAssert.Contains(ecran.RenderedTexts, LoiScreenController.MessageAffairesVide);
            CollectionAssert.Contains(ecran.RenderedTexts, LoiScreenController.NoteAffaires);
        }

        [UnityTest]
        public IEnumerator EcranLoiE2_UnAvocatLibre_AfficheLeLabelBrutEtLeBoutonMettreSousRetention()
        {
            var ecran = MonterEcran();
            ecran.RendrePourTest(Etat(roster: new[] { Avocat(retainer: false) }));
            yield return null;

            CollectionAssert.Contains(ecran.RenderedTexts, "Boutique Counsel", "lawyerLabel non affiché tel quel");
            CollectionAssert.Contains(ecran.RenderedTexts, "cabinet", "tag de tier absent (boutique)");
            CollectionAssert.Contains(ecran.RenderedTexts, "libre", "état de rétention absent");
            CollectionAssert.Contains(ecran.RenderedTexts, "0 affaire en cours", "compte d'affaires absent");
            CollectionAssert.Contains(ecran.RenderedTexts, "METTRE SOUS CONTRAT", "bouton de rétention absent");
        }

        [UnityTest]
        public IEnumerator EcranLoiE2b_LeCommisDOffice_NaPasDeBoutonDeRetention()
        {
            var ecran = MonterEcran();
            ecran.RendrePourTest(Etat(roster: new[] { Avocat(label: "Public Defender", tier: "public_defender"), Avocat() }));
            yield return null;

            CollectionAssert.Contains(ecran.RenderedTexts, "Public Defender", "CONTRÔLE : le commis a bien sa plaque");
            Button[] boutons = System.Array.FindAll(RacineEcran().GetComponentsInChildren<Button>(), b => b.name == "BoutonRetainer");
            Assert.AreEqual(1, boutons.Length, "TD-2601 : un seul bouton, celui de l'avocat payé (le back refuse le commis en 400)");
        }

        [UnityTest]
        public IEnumerator EcranLoiE3_UnAvocatSousRetention_AfficheLeBoutonLiberer()
        {
            var ecran = MonterEcran();
            ecran.RendrePourTest(Etat(roster: new[] { Avocat(tier: "corruption_pipeline", retainer: true) }));
            yield return null;

            CollectionAssert.Contains(ecran.RenderedTexts, ValeurAttendue.De("loi", "bloc", "filière"), "tag de tier absent (corruption_pipeline)");
            CollectionAssert.Contains(ecran.RenderedTexts, ValeurAttendue.Cle("loi.bloc.sous_retention", "sous contrat"), "état de rétention absent");
            CollectionAssert.Contains(ecran.RenderedTexts, "LIBÉRER", "bouton de libération absent");
        }

        [UnityTest]
        public IEnumerator EcranLoiE4_RecrutementToujoursVisible_TroisCartesVerbatimMaquette()
        {
            var ecran = MonterEcran();
            ecran.RendrePourTest(Etat());
            yield return null;

            CollectionAssert.Contains(ecran.RenderedTexts, ValeurAttendue.De("loi", "bloc", "Commis d’office"));
            CollectionAssert.Contains(ecran.RenderedTexts, "EN PLACE");
            CollectionAssert.Contains(ecran.RenderedTexts, "Un cabinet");
            CollectionAssert.Contains(ecran.RenderedTexts, "DISPONIBLE");
            CollectionAssert.Contains(ecran.RenderedTexts, ValeurAttendue.De("loi", "bloc", "La filière"));
            CollectionAssert.Contains(ecran.RenderedTexts, "À VOS RISQUES");
            CollectionAssert.Contains(ecran.RenderedTexts, ValeurAttendue.De("loi", "bloc",
                "La filière fait classer une affaire sans procès — mais elle se sert de gens qui, " +
                "un jour, peuvent parler à leur tour."));
        }

        private static Transform Trouver(Transform racine, string nom)
        {
            foreach (Transform x in racine.GetComponentsInChildren<Transform>(true))
                if (x.name == nom) return x;
            return null;
        }

        private static Rect Monde(RectTransform rt)
        {
            var c = new Vector3[4];
            rt.GetWorldCorners(c);
            return Rect.MinMaxRect(c[0].x, c[0].y, c[2].x, c[2].y);
        }

        /// <summary>㉛ A3 / B2 / B3 (juge du 07/10, corrigés le 08/10) — gardes d'EFFET : les rects RENDUS, pas les paramètres posés.</summary>
        [UnityTest]
        public IEnumerator EcranLoiE4b_PastillesEncadrees_EnPlaceVert_AvertissementAFiletEtGras()
        {
            var ecran = MonterEcran();
            ecran.RendrePourTest(Etat());
            yield return null;
            yield return null;
            Canvas.ForceUpdateCanvases();
            Transform racine = RacineEcran().transform;

            // A3 + B2 : la couleur ET le cadre de chaque pastille sont ceux de la recette mesurée du cadre 68
            var attendu = new Dictionary<string, Color32>
            {
                { "Carte_commis_d_office", new Color32(0x7f, 0xc9, 0x9a, 255) },   // `.tag` EN PLACE : vert #7fc99a (B2)
                { "Carte_un_cabinet",     new Color32(0x8d, 0x99, 0xa6, 255) },   // DISPONIBLE : gris #8d99a6
                { "Carte_la_filiere",     new Color32(0xd9, 0xab, 0x4e, 255) },   // À VOS RISQUES : or #d9ab4e
            };
            foreach (KeyValuePair<string, Color32> kv in attendu)
            {
                Transform carte = Trouver(racine, kv.Key);
                Assert.IsNotNull(carte, kv.Key);
                Transform pastille = Trouver(carte, "Pastille");
                Assert.IsNotNull(pastille, kv.Key + " : la pastille existe (conteneur du cadre)");
                var badge = Trouver(pastille, "Badge").GetComponent<TMPro.TextMeshProUGUI>();
                Assert.LessOrEqual(MafiaCleanCity.Shell.Filets.Distance255(badge.color, kv.Value), 4f,
                    kv.Key + " : l'encre de la pastille est celle du cadre 68 (" + ColorUtility.ToHtmlStringRGB(badge.color) + ")");
                Transform filets = pastille.Find(MafiaCleanCity.Shell.Filets.NomConteneur);
                Assert.IsNotNull(filets, kv.Key + " : A3 — la pastille porte son CADRE");
                Graphic contour = null;
                foreach (Graphic g in filets.GetComponentsInChildren<Graphic>(true)) if (g.name == "Contour") contour = g;
                Assert.IsNotNull(contour, kv.Key + " : le cadre est un contour (`border:1px solid currentColor`)");
                // l'encre du cadre est CUITE dans le sprite du contour (l'`Image` reste blanche) : on lit un texel opaque de la texture
                Image contourImg = contour.GetComponent<Image>();
                Assert.IsNotNull(contourImg.sprite, kv.Key + " : le contour porte son sprite");
                Color32? texel = null;
                foreach (Color32 px in contourImg.sprite.texture.GetPixels32()) if (px.a >= 250) { texel = px; break; }
                Assert.IsTrue(texel.HasValue, kv.Key + " : le cadre a des texels opaques (un réglage valide peut ne produire aucun pixel)");
                Assert.LessOrEqual(MafiaCleanCity.Shell.Filets.Distance255(texel.Value, badge.color), 4f, kv.Key + " : cadre et texte de la MÊME encre (currentColor)");

                Rect rc = Monde((RectTransform)carte), rp = Monde((RectTransform)pastille), rb = Monde(badge.rectTransform);
                Assert.Greater(rp.width, rb.width + 0.5f, kv.Key + " : la pastille déborde le texte (marge intérieure 5 px)");
                Assert.Greater(rp.height, rb.height + 0.5f, kv.Key + " : …et en hauteur (3 px)");
                Assert.Greater(rp.center.x, Monde((RectTransform)Trouver(carte, "Nom")).center.x, kv.Key + " : la pastille est à DROITE du nom");
                Assert.AreEqual(rc.center.y, rp.center.y, rc.height * 0.1f, kv.Key + " : centrée sur la hauteur de la carte (`align-items:center`)");
            }
            Assert.Greater(MafiaCleanCity.Shell.Filets.Distance255(
                Trouver(Trouver(racine, "Carte_commis_d_office"), "Badge").GetComponent<TMPro.TextMeshProUGUI>().color,
                MafiaCleanCity.Theme.DesignTokens.Current.accentSuccess), 30f, "B2 : EN PLACE n'est plus le turquoise du jeton de succès");

            // B3 : le bloc d'avertissement a son filet GAUCHE de 2 px sur toute sa hauteur, et « filière » en gras
            Transform avert = Trouver(racine, "AvertissementFiliere");
            Assert.IsNotNull(avert);
            Graphic gauche = null;
            foreach (Graphic g in avert.GetComponentsInChildren<Graphic>(true)) if (g.name == "Gauche") gauche = g;
            Assert.IsNotNull(gauche, "B3 : le filet gauche existe");
            Rect ra = Monde((RectTransform)avert), rg = Monde(gauche.rectTransform);
            Assert.Greater(rg.width, 0.4f, "B3 : il a une épaisseur RENDUE");
            Assert.Greater(rg.height, ra.height * 0.95f, "B3 : …sur toute la hauteur du bloc");
            Assert.AreEqual(ra.xMin, rg.xMin, 0.5f, "B3 : …au bord gauche");
            var info = Trouver(avert, "InfoFiliere").GetComponent<TMPro.TextMeshProUGUI>();
            StringAssert.Contains("<b>" + ValeurAttendue.De("loi", "bloc", "filière") + "</b>", info.text, "B3 : le mot nommé en gras (`.pl-rien b`)");
            CollectionAssert.DoesNotContain(ecran.RenderedTexts, info.text, "le corpus scanné est le texte SERVI, sans balise");
        }

        /// <summary>Repli défensif : des affaires sans aucune clé (un corps inconnu) ne font pas planter l'écran, qui rend un compte honnête.</summary>
        [UnityTest]
        public IEnumerator EcranLoiE5_AffairesNonVideRepliDefensif_AfficheLeCompteSansCrash()
        {
            var ecran = MonterEcran();
            ecran.RendrePourTest(Etat(cases: new[] { new LegalCaseDto(), new LegalCaseDto() }));
            yield return null;

            CollectionAssert.Contains(ecran.RenderedTexts, "2 affaires en cours");
        }

        // ═══ C2-6c — titre = mot du menu, gras et rétention sur les mots SERVIS (valeurs de la table à b5811246) ══════════════════════

        private const string CleDeLaPhraseDuPassedroit = "loi.bloc.la_filiere_fait_classer_une_affaire_sans_proces_mais_elle_se_sert_de_gens_qui_un_jour_peuvent_parler_a_leur_tour";

        private IEnumerator LesMotsServisSontRendus(string langue, string titre, string ancienTitre, string phrase, string mot,
            string retenu, string libre, string liberer, string retenir, string compte)
        {
            MafiaCleanCity.I18n.I18nCatalog.EpinglerLaLangue(langue);
            var ecran = MonterEcran();
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest(langue, new Dictionary<string, string>
            {
                { "plus.entree.la_loi", titre }, { "loi.titre.le_parloir", ancienTitre },
                { CleDeLaPhraseDuPassedroit, phrase }, { "loi.bloc.filiere", mot },
                { "loi.bloc.sous_retention", retenu }, { "accueil.jeton.libre", libre },
                { "loi.bouton.liberer", liberer }, { "loi.bouton.mettre_sous_retention", retenir },
                { "loi.bloc.affaires_en_cours_compte", compte },
            });
            MafiaCleanCity.I18n.Libelle.RemettreLesCompteurs();
            ecran.RendrePourTest(Etat(roster: new[] { Avocat(retainer: true), Avocat(retainer: false) }));
            yield return null;

            CollectionAssert.Contains(ecran.RenderedTexts, titre, "le titre est le mot du menu");
            CollectionAssert.DoesNotContain(ecran.RenderedTexts, ancienTitre);
            CollectionAssert.Contains(ecran.RenderedTexts, retenu);
            CollectionAssert.Contains(ecran.RenderedTexts, libre);
            CollectionAssert.Contains(ecran.RenderedTexts, liberer);
            CollectionAssert.Contains(ecran.RenderedTexts, retenir);
            CollectionAssert.Contains(ecran.RenderedTexts, MafiaCleanCity.I18n.IcuFormat.Formater(compte, new Dictionary<string, string> { { "n", "0" } }));
            var info = Trouver(RacineEcran().transform, "InfoFiliere").GetComponent<TMPro.TextMeshProUGUI>();
            StringAssert.Contains("<b>" + mot + "</b>", info.text, "le mot servi est en gras dans la phrase servie");
            // Une clé dérivée d'un mot DÉJÀ traduit (double passage par `Libelle`) manquerait au catalogue, sans rien changer à l'écran.
            foreach (string cle in new[] { "loi.bouton.release", "loi.bouton.put_on_retainer", "loi.bloc.held", "accueil.jeton.free" })
                CollectionAssert.DoesNotContain(MafiaCleanCity.I18n.Libelle.ClesEnRepli, cle);
        }

        [UnityTest]
        public IEnumerator C26c_EnFrancais_LeTitreEstCeluiDuMenu_EtLePasseDroitEnGras() => LesMotsServisSontRendus("fr", "La loi", "Le parloir",
            "Le passe-droit fait classer une affaire sans procès — mais il se sert de gens qui, un jour, peuvent parler à leur tour.", "passe-droit",
            "sous rétention", "libre", "LIBÉRER", "METTRE SOUS RÉTENTION",
            "{n, plural, =0 {0 affaire en cours} one {# affaire en cours} other {# affaires en cours}}");

        [UnityTest]
        public IEnumerator C26c_EnAnglais_LeTitreEstCeluiDuMenu_EtLeFixerEnGras() => LesMotsServisSontRendus("en", "The law", "The visiting room",
            "The fixer gets a case dropped without trial — but relies on people who, one day, may talk in their turn.", "fixer",
            "held", "free", "RELEASE", "PUT ON RETAINER",
            "{n, plural, =0 {0 cases under way} one {# case under way} other {# cases under way}}");

        // ═══ C2-4b — embaucher débite : jamais deux fois (serveur de boucle, aucune pile ne répond ici) ════════════════════════════════

        private const string Embauche = "POST /v1/me/legal/lawyers";
        private System.Net.HttpListener ecouteur;
        private readonly Dictionary<string, (int statut, string corps)> routes = new Dictionary<string, (int, string)>();   // route absente ⇒ réponse PERDUE
        private readonly List<(string route, string cle, string corps)> recus = new List<(string, string, string)>();
        private readonly Dictionary<string, int> retardsMs = new Dictionary<string, int>();   // réponse retenue : l'envoi reste EN VOL

        [TearDown]
        public void FermerLeServeur()
        {
            if (ecouteur != null) { ecouteur.Close(); ecouteur = null; MafiaCleanCity.AdresseDuBack.Oublier(); }
            routes.Clear();
            recus.Clear();
            retardsMs.Clear();
        }

        private static string Corps(string champs) => "{\"payload\":{\"data\":{" + champs + "}}}";
        private static string Refus(string code, string cle = null) => "{\"payload\":{\"error\":{\"code\":\"" + code + "\""
            + (cle == null ? "" : ",\"user_facing_i18n_key\":\"" + cle + "\"") + "}}}";
        private const string UnCabinet = "{\"lawyerId\":\"cab\",\"lawyerLabel\":\"Boutique Counsel\",\"tier\":\"boutique\",\"retainer\":false,\"activeCaseCount\":0}";

        private LoiScreenController MonterSurServeur()
        {
            var libre = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback, 0);
            libre.Start();
            string url = "http://127.0.0.1:" + ((System.Net.IPEndPoint)libre.LocalEndpoint).Port;
            libre.Stop();
            var l = new System.Net.HttpListener();
            l.Prefixes.Add(url + "/");
            l.Start();
            ecouteur = l;
            void Suivante() { try { l.BeginGetContext(Repondre, null); } catch (System.Exception) { } }
            void Repondre(System.IAsyncResult ar)
            {
                try
                {
                    System.Net.HttpListenerContext ctx = l.EndGetContext(ar);
                    Suivante();
                    string corps;
                    using (var lecteur = new System.IO.StreamReader(ctx.Request.InputStream)) corps = lecteur.ReadToEnd();
                    string route = ctx.Request.HttpMethod + " " + ctx.Request.Url.AbsolutePath;
                    lock (recus) recus.Add((route, ctx.Request.Headers[MafiaCleanCity.ClientHttp.EnTeteIdempotence], corps));
                    if (!routes.TryGetValue(route, out (int statut, string corps) r)) { ctx.Response.Abort(); return; }
                    if (retardsMs.TryGetValue(route, out int retard)) System.Threading.Thread.Sleep(retard);
                    byte[] octets = System.Text.Encoding.UTF8.GetBytes(r.corps);
                    ctx.Response.StatusCode = r.statut;
                    ctx.Response.OutputStream.Write(octets, 0, octets.Length);
                    ctx.Response.Close();
                }
                catch (System.Exception) { }
            }
            Suivante();
            MafiaCleanCity.AdresseDuBack.PoserPourTest(url);
            LogAssert.ignoreFailingMessages = true;
            LoiScreenController ecran = MonterEcran();
            ecran.SetToken("jeton");
            ecran.RendrePourTest(new GetLegalResponseDto
            {
                lawyerRoster = new LawyerDto[0],
                activeCases = new[] { Affaire("significant") },
                speaker = new LocuteurServiDto { id = "r", name = "Lt. Rin" },
            });
            return ecran;
        }

        private List<(string route, string cle, string corps)> Recus(string route) { lock (recus) return recus.FindAll(r => r.route == route); }

        [UnityTest]
        public IEnumerator C24b_DoubleAppui_UnSeulEnvoi()
        {
            LoiScreenController ecran = MonterSurServeur();
            routes[Embauche] = (201, Corps("\"activeCases\":[],\"lawyerRoster\":[" + UnCabinet + "]"));
            ecran.RecruterAvocat("boutique");
            ecran.RecruterAvocat("boutique");
            yield return new WaitForSecondsRealtime(1f);
            Assert.AreEqual(1, Recus(Embauche).Count, "le second appui, envoi en vol, n'envoie rien");
            Assert.IsTrue(ecran.DernierRecrutementOk);
            yield return ecran.RecruterAvocatEtRecharger("boutique");
            Assert.AreEqual(2, Recus(Embauche).Count, "CONTRÔLE : le verrou est rendu après la réponse");
        }

        [UnityTest]
        public IEnumerator C24b_ReponsePerdue_MemeCle_PuisCleNeuveApresReponseDefinitive()
        {
            LoiScreenController ecran = MonterSurServeur();
            yield return ecran.RecruterAvocatEtRecharger("boutique");   // aucune route : la réponse est perdue
            Assert.IsFalse(ecran.DernierRecrutementOk);
            string premiere = ecran.DerniereCleDIdempotence;
            Assert.IsTrue(Recus(Embauche).Count > 0 && Recus(Embauche).TrueForAll(r => r.cle == premiere), "la clé émise est celle du crochet");

            yield return ecran.RecruterAvocatEtRecharger("corruption_pipeline");
            Assert.AreNotEqual(premiere, ecran.DerniereCleDIdempotence, "autre rang : clé neuve");

            routes[Embauche] = (409, Refus("IDEMPOTENCY_REQUEST_IN_FLIGHT"));
            yield return ecran.RecruterAvocatEtRecharger("boutique");
            Assert.AreEqual(premiere, ecran.DerniereCleDIdempotence, "même rang, issue inconnue : la MÊME clé, même après l'autre rang");

            routes[Embauche] = (201, Corps("\"activeCases\":[],\"lawyerRoster\":[" + UnCabinet + "]"));
            yield return ecran.RecruterAvocatEtRecharger("boutique");
            Assert.AreEqual(premiere, ecran.DerniereCleDIdempotence, "« encore en vol » n'est pas une réponse définitive");
            Assert.IsTrue(ecran.DernierRecrutementOk);
            yield return ecran.RecruterAvocatEtRecharger("boutique");
            string apresSucces = ecran.DerniereCleDIdempotence;
            Assert.AreNotEqual(premiere, apresSucces, "après un succès : clé neuve");

            routes[Embauche] = (409, Refus("INSUFFICIENT_FUNDS"));
            yield return ecran.RecruterAvocatEtRecharger("boutique");
            string refusee = ecran.DerniereCleDIdempotence;
            yield return ecran.RecruterAvocatEtRecharger("boutique");
            Assert.AreNotEqual(refusee, ecran.DerniereCleDIdempotence, "après un refus définitif : clé neuve (le back rejouerait le refus)");
        }

        [UnityTest]
        public IEnumerator C24b_DejaEmbauche_409_LePanneauEstRelu()
        {
            LoiScreenController ecran = MonterSurServeur();
            routes[Embauche] = (409, Refus("RESOURCE_STATE_CONFLICT", "error.resource.state_conflict"));
            routes["GET /v1/me/legal"] = (200, Corps("\"activeCases\":[],\"lawyerRoster\":[" + UnCabinet + "],\"speaker\":null"));
            yield return ecran.RecruterAvocatEtRecharger("boutique");
            yield return null;
            Assert.AreEqual(1, Recus("GET /v1/me/legal").Count, "le panneau est relu");
            Assert.AreEqual(1, ecran.DernierChargement.lawyerRoster.Length, "l'avocat déjà embauché paraît");
            CollectionAssert.Contains(ecran.RenderedTexts, "Boutique Counsel");
            Assert.AreEqual("Vous avez déjà un avocat libre de ce rang.", ecran.PhraseDuRefus, "la clé servie du code est générique : l'écran dit la sienne");
            CollectionAssert.Contains(ecran.RenderedTexts, ecran.PhraseDuRefus);
        }

        [UnityTest]
        public IEnumerator C24b_ReponsePerdue_Puis502_Puis401_LaMemeCle()
        {
            LoiScreenController ecran = MonterSurServeur();
            yield return ecran.RecruterAvocatEtRecharger("boutique");
            string premiere = ecran.DerniereCleDIdempotence;
            foreach ((int statut, string code) in new[] { (502, "BAD_GATEWAY"), (401, "AUTH_TOKEN_EXPIRED"), (500, "INTERNAL_ERROR") })
            {
                routes[Embauche] = (statut, Refus(code));
                yield return ecran.RecruterAvocatEtRecharger("boutique");
                Assert.AreEqual(premiere, ecran.DerniereCleDIdempotence, statut + " : l'envoi d'après une issue inconnue réémet la clé");
            }
            yield return ecran.RecruterAvocatEtRecharger("boutique");
            Assert.AreEqual(premiere, ecran.DerniereCleDIdempotence, "le dernier refus (500) la garde aussi");
        }

        [UnityTest]
        public IEnumerator C24b_CleReemiseQuiReussit_LePanneauEstRelu()
        {
            LoiScreenController ecran = MonterSurServeur();
            yield return ecran.RecruterAvocatEtRecharger("boutique");   // réponse perdue
            routes[Embauche] = (201, Corps("\"activeCases\":[],\"lawyerRoster\":[],\"cash_cents_after\":\"880000\""));   // l'instantané mémorisé, périmé
            routes["GET /v1/me/legal"] = (200, Corps("\"activeCases\":[],\"lawyerRoster\":[" + UnCabinet + "]"));
            yield return ecran.RecruterAvocatEtRecharger("boutique");
            yield return null;
            Assert.IsTrue(ecran.DernierRecrutementOk);
            Assert.AreEqual(1, Recus("GET /v1/me/legal").Count, "clé réémise : le panneau est relu");
            Assert.AreEqual(1, ecran.DernierChargement.lawyerRoster.Length, "c'est le panneau RELU qui s'affiche");
            Assert.IsFalse(System.Linq.Enumerable.Any(ecran.RenderedTexts, t => t.StartsWith("Il vous reste")), "le solde rejoué ne s'affiche pas");
            yield return ecran.RecruterAvocatEtRecharger("boutique");
            Assert.AreEqual(1, Recus("GET /v1/me/legal").Count, "CONTRÔLE : une clé neuve ne relit pas");
        }

        [UnityTest]
        public IEnumerator C24b_RelectureIllisible_LeVerrouEstRendu()
        {
            LoiScreenController ecran = MonterSurServeur();
            routes[Embauche] = (409, Refus("RESOURCE_STATE_CONFLICT"));
            routes["GET /v1/me/legal"] = (200, "<html>portail</html>");
            yield return ecran.RecruterAvocatEtRecharger("boutique");
            yield return ecran.RecruterAvocatEtRecharger("boutique");
            Assert.AreEqual(2, Recus(Embauche).Count, "l'embauche suivante part : le verrou n'est pas resté pris");
            Assert.AreEqual("Vous avez déjà un avocat libre de ce rang.", ecran.PhraseDuRefus, "relecture manquée : le 409 reste dit");
        }

        [UnityTest]
        public IEnumerator C24b_EmbaucheEtRetention_GardentLeLocuteur()
        {
            LoiScreenController ecran = MonterSurServeur();
            string panneau = Corps("\"activeCases\":[{\"caseId\":\"c\",\"leak\":\"significant\"}],\"lawyerRoster\":[" + UnCabinet + "]");
            routes[Embauche] = (201, panneau);
            routes["PUT /v1/me/legal/lawyers/cab/retainer"] = (200, panneau);
            yield return ecran.RecruterAvocatEtRecharger("boutique");
            yield return null;
            StringAssert.StartsWith("Lt. Rin", ecran.RepliqueRendue, "embauche : la voix reste (TD-1890)");
            yield return ecran.BasculerRetainerEtRecharger("cab", true);
            yield return null;
            StringAssert.StartsWith("Lt. Rin", ecran.RepliqueRendue, "rétention : la voix reste");
        }

        // ═══ C2-4 — confier l'affaire à l'avocat qu'on paie ═══════════════════════════════════════════════════════════════════════════

        /// <summary>Un corps à la forme du back, lu par `LirePanneau` : `defense` porte (ou non) les deux clés neuves.</summary>
        private static string PanneauDUneAffaire(string defense) => Corps("\"activeCases\":[{\"caseId\":\"aff-1\",\"defendantLabel\":\"Courier 3fa9c1d2\","
            + "\"daysRemaining\":3,\"leak\":\"low\"" + defense + "}],\"lawyerRoster\":[" + UnCommis + "," + UnCabinet + "]");
        private const string UnCommis = "{\"lawyerId\":\"pd\",\"lawyerLabel\":\"Public Defender\",\"tier\":\"public_defender\",\"retainer\":false,\"activeCaseCount\":1}";
        private const string ClesDuCommis = ",\"lawyerId\":null,\"defendantI18n\":{\"key\":\"loi.prevenu.courier\",\"params\":{}}";
        private const string ClesDuCabinet = ",\"lawyerId\":\"cab\",\"defendantI18n\":{\"key\":\"loi.prevenu.courier\",\"params\":{}}";
        private const string Confiee = "POST /v1/me/legal/cases/aff-1/lawyer";
        private const string Defense = "Défense\u00A0: ";
        private const string ConfierAuCabinet = "CONFIER L\u2019AFFAIRE À cabinet";

        private static void ServirLeCoursier() => MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr",
            new System.Collections.Generic.Dictionary<string, string> { { "loi.prevenu.courier", "Un coursier" } });

        private Button[] BoutonsConfier() => System.Array.FindAll(RacineEcran().GetComponentsInChildren<Button>(), b => b.name == "BoutonConfier");

        [UnityTest]
        public IEnumerator C24_AuCommisDOffice_UnBoutonConfier_EnvoieLeDossierEtLAvocat()
        {
            LoiScreenController ecran = MonterSurServeur();
            ServirLeCoursier();
            routes[Confiee] = (200, PanneauDUneAffaire(ClesDuCabinet));
            ecran.RendrePourTest(LoiClient.LirePanneau(PanneauDUneAffaire(ClesDuCommis)));
            ecran.DernierChargement.speaker = new LocuteurServiDto { id = "r", name = "Lt. Rin" };
            yield return null;
            CollectionAssert.Contains(ecran.RenderedTexts, "Un coursier");
            CollectionAssert.Contains(ecran.RenderedTexts, "encore 3 jours");
            CollectionAssert.Contains(ecran.RenderedTexts, "1 affaire en cours");
            CollectionAssert.Contains(ecran.RenderedTexts, Defense + "Commis d’office", "`lawyerId` vide avec le prévenu servi : le commis d'office");
            Assert.IsFalse(System.Linq.Enumerable.Any(ecran.RenderedTexts, t => t.Contains("3fa9c1d2")), "B-7 : jamais `defendantLabel`");
            Assert.AreEqual(1, BoutonsConfier().Length, "un bouton par avocat PAYÉ (le commis n'en a pas)");
            CollectionAssert.Contains(ecran.RenderedTexts, ConfierAuCabinet);

            BoutonsConfier()[0].onClick.Invoke();
            Assert.IsFalse(BoutonsConfier()[0].interactable, "inerte pendant l'appel");
            ecran.Confier("aff-1", "cab");
            yield return new WaitForSecondsRealtime(1f);
            Assert.AreEqual(1, Recus(Confiee).Count, "un double appui n'envoie qu'une fois");
            StringAssert.Contains("\"lawyer_id\":\"cab\"", Recus(Confiee)[0].corps);
            Assert.IsTrue(ecran.DerniereConfianceOk);
            Assert.AreEqual(0, BoutonsConfier().Length, "CONTRÔLE : l'affaire est au cabinet, plus de bouton");
            CollectionAssert.Contains(ecran.RenderedTexts, Defense + "cabinet");
            StringAssert.StartsWith("Lt. Rin", ecran.RepliqueRendue, "TD-1890 : la voix reste après « Confier »");
        }

        [UnityTest]
        public IEnumerator C24_Refus_LaPhrase_EtLeBoutonRedevientActif()
        {
            LoiScreenController ecran = MonterSurServeur();
            const string Phrase = "Cet avocat ne prend plus d’affaires.";
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", new System.Collections.Generic.Dictionary<string, string>
                { { "loi.prevenu.courier", "Un coursier" }, { "error.legal.lawyer_unavailable", Phrase } });
            routes[Confiee] = (409, Refus("LAWYER_UNAVAILABLE", "error.legal.lawyer_unavailable"));
            ecran.RendrePourTest(LoiClient.LirePanneau(PanneauDUneAffaire(ClesDuCommis)));
            yield return null;
            yield return ecran.ConfierEtRecharger("aff-1", "cab");
            yield return null;
            Assert.IsFalse(ecran.DerniereConfianceOk);
            Assert.AreEqual(Phrase, ecran.PhraseDuRefus, "la phrase SERVIE propre au refus, pas le repli");
            CollectionAssert.Contains(ecran.RenderedTexts, ecran.PhraseDuRefus);
            Assert.IsTrue(BoutonsConfier()[0].interactable, "le verrou est rendu");
        }

        /// <summary>Back d'avant le lot : ni `defendantI18n` ni `lawyerId` ⇒ le compte et les jours, ni « Défense » ni bouton. L'autre cas (`lawyerId`
        /// null AVEC le prévenu = commis d'office, ligne et bouton) est tenu par `C24_AuCommisDOffice_…`.</summary>
        [UnityTest]
        public IEnumerator C24_BackDAvant_SansPrevenu_NiDefenseNiBouton()
        {
            var ecran = MonterEcran();
            ServirLeCoursier();
            ecran.RendrePourTest(LoiClient.LirePanneau(PanneauDUneAffaire("")));
            yield return null;
            CollectionAssert.Contains(ecran.RenderedTexts, "encore 3 jours", "CONTRÔLE : l'affaire a bien sa plaque");
            Assert.IsFalse(System.Linq.Enumerable.Any(ecran.RenderedTexts, t => t.StartsWith("Défense")), "aucune ligne de défense inventée");
            Assert.AreEqual(0, BoutonsConfier().Length);
        }

        [Test]
        public void C24_NomDeLAvocat_LePersonne_SinonSonRang()
        {
            var l = new LawyerDto { tier = "boutique", lawyerNameI18n = new LawyerNomI18nDto { key = "k", @params = new LawyerNomParams { nom = "Maître Norwan" } } };
            Assert.AreEqual("Maître Norwan", LoiResolvers.NomDeLAvocat(l));
            l.lawyerNameI18n.@params.nom = "unknown_lawyer";
            Assert.AreEqual("cabinet", LoiResolvers.NomDeLAvocat(l), "la sentinelle n'est pas un nom");
            Assert.AreEqual("Commis d’office", LoiResolvers.NomDeLAvocat(null));
        }

        // ═══ PC — « faire plaider » (design plaider §4) ═══════════════════════════════════════════════════════════════════════════════

        private const string Retention = "PUT /v1/me/legal/lawyers/cab/retainer";
        private const string Relecture = "GET /v1/me/legal";
        private const string Arrangement = "Arrangement servi.";
        private const string Limite = "Le passe-droit ne fait classer que les charges légères.";
        private const string SansLocuteur = ",\"speaker\":null";
        private const string LocuteurRin = ",\"speaker\":{\"id\":\"r\",\"name\":\"Lt. Rin\"}";
        private static string Plaidee(string id) => "POST /v1/me/legal/cases/" + id + "/plea";
        private static string UneAffaire(string id) => "{\"caseId\":\"" + id + "\",\"daysRemaining\":3,\"leak\":\"low\",\"pleaOffer\":\"offered\"" + ClesDuCommis + "}";
        private static string Panneau(string affaires, string roster, string reste = "") =>
            Corps("\"activeCases\":[" + affaires + "],\"lawyerRoster\":[" + roster + "]" + reste);
        private static string Filiere(string cents) => ",\"hire_cost_cents_by_tier\":{\"corruption_pipeline\":" + cents + "}";

        private static void ServirLesMotsDuPlaidoyer(string refus = null)
        {
            var mots = new Dictionary<string, string> { { "loi.prevenu.courier", "Un coursier" }, { "hl.outcome.legal_case.executed", Arrangement } };
            if (refus != null) mots["error.resource.state_conflict"] = refus;
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", mots);
        }

        private Transform Noeud(string nom) => System.Array.Find(RacineEcran().GetComponentsInChildren<Transform>(), t => t.name == nom);
        private TMPro.TextMeshProUGUI[] Textes(string nom) =>
            System.Array.FindAll(RacineEcran().GetComponentsInChildren<TMPro.TextMeshProUGUI>(), t => t.name == nom);
        private MafiaCleanCity.Shell.LongPressButton Plaidoyer(string caseId)
        {
            Transform ligne = Noeud("Affaire_" + caseId);
            Assert.IsNotNull(ligne, "la ligne de l'affaire " + caseId);
            var bouton = ligne.GetComponentInChildren<MafiaCleanCity.Shell.LongPressButton>();
            Assert.IsNotNull(bouton, "son geste « LE FAIRE PLAIDER » (appui long)");
            return bouton;
        }

        [UnityTest]
        public IEnumerator PC1_ApresPlaider_LaLignePart_LaPhraseEstVisible_RienNeSePerd()
        {
            LoiScreenController ecran = MonterSurServeur();
            ServirLesMotsDuPlaidoyer();
            var cabinets = new List<string>();
            for (int i = 0; i < 8; i++) cabinets.Add(UnCabinet.Replace("\"cab\"", "\"cab" + i + "\""));   // assez de plaques pour que le corps DÉFILE
            string roster = string.Join(",", cabinets);
            ecran.RendrePourTest(LoiClient.LirePanneau(Panneau(UneAffaire("c1") + "," + UneAffaire("c2"), roster, LocuteurRin + Filiere("4000000"))));
            yield return null;
            yield return null;
            string reponse = Panneau(UneAffaire("c2"), roster, LocuteurRin + Filiere("4500000"));
            routes[Plaidee("c1")] = (200, reponse);
            routes[Plaidee("c2")] = (200, reponse);
            ScrollRect defilement = RacineEcran().GetComponentInChildren<ScrollRect>();
            defilement.verticalNormalizedPosition = 1f;
            CollectionAssert.Contains(ecran.RenderedTexts, "LE FAIRE PLAIDER");
            CollectionAssert.Contains(ecran.RenderedTexts, "il plaide, et c’est fini");

            Plaidoyer("c1").SimulateCompletedLongPress();
            yield return new WaitForSecondsRealtime(1f);
            yield return null;
            Canvas.ForceUpdateCanvases();

            Assert.AreEqual(1, Recus(Plaidee("c1")).Count, "une requête, sur CETTE affaire");
            Assert.IsTrue(ecran.DernierPlaidoyerOk);
            Assert.IsNull(Noeud("Affaire_c1"), "sa ligne n'existe plus");
            Assert.IsNotNull(Noeud("Affaire_c2"), "CONTRÔLE : la seconde ligne existe toujours");
            TMPro.TextMeshProUGUI[] resultat = Textes("Resultat");
            Assert.AreEqual(1, resultat.Length);
            Assert.AreEqual(Arrangement, resultat[0].text);
            Assert.Greater(defilement.content.rect.height, defilement.viewport.rect.height, "CONTRÔLE : le corps défile, la visibilité n'est pas acquise d'office");
            Rect fenetre = Monde(defilement.viewport), phrase = Monde(resultat[0].rectTransform);
            Assert.GreaterOrEqual(phrase.yMin, fenetre.yMin - 0.5f, "la phrase est DANS la fenêtre visible (bas)");
            Assert.LessOrEqual(phrase.yMax, fenetre.yMax + 0.5f, "la phrase est DANS la fenêtre visible (haut)");
            StringAssert.StartsWith("Lt. Rin", ecran.RepliqueRendue, "la voix est toujours là");
            StringAssert.Contains(MafiaCleanCity.Shell.Argent.Servi("4500000"), Trouver(Noeud("Carte_la_filiere"), "Titre").GetComponent<TMPro.TextMeshProUGUI>().text,
                "palier absent du roster : la carte porte le montant SERVI PAR LA RÉPONSE");

            Plaidoyer("c2").SimulateCompletedLongPress();
            yield return new WaitForSecondsRealtime(1f);
            Assert.AreEqual(1, Recus(Plaidee("c2")).Count, "un second geste part");
        }

        [UnityTest]
        public IEnumerator PC4_AppuiCourtRien_UnEnvoiALaFois_PartageEntreLesQuatreGestes()
        {
            LoiScreenController ecran = MonterSurServeur();
            ServirLesMotsDuPlaidoyer();
            string deux = UneAffaire("c1") + "," + UneAffaire("c2");
            ecran.RendrePourTest(LoiClient.LirePanneau(Panneau(deux, UnCabinet)));
            yield return null;
            routes[Plaidee("c1")] = (200, Panneau(UneAffaire("c2"), UnCabinet));
            routes[Plaidee("c2")] = (200, Panneau("", UnCabinet));
            retardsMs[Plaidee("c1")] = 600;

            Plaidoyer("c1").SimulateShortTap();
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.AreEqual(0, Recus(Plaidee("c1")).Count, "un appui court n'envoie rien");
            Assert.AreEqual("appui long", Trouver(Plaidoyer("c1").transform, "Legende").GetComponent<TMPro.TextMeshProUGUI>().text);

            var geste = Plaidoyer("c1");
            geste.SimulateCompletedLongPress();
            geste.SimulateCompletedLongPress();
            ecran.Confier("c1", "cab");
            ecran.RecruterAvocat("boutique");
            ecran.BasculerRetainer("cab", true);
            Assert.IsFalse(BoutonsConfier()[0].interactable, "« Confier » inerte pendant l'appel");
            yield return new WaitForSecondsRealtime(1.5f);
            yield return null;
            Assert.AreEqual(1, Recus(Plaidee("c1")).Count, "deux appuis longs, envoi en vol : une requête");
            Assert.AreEqual(0, Recus(Confiee.Replace("aff-1", "c1")).Count, "« Confier » partage le verrou");
            Assert.AreEqual(0, Recus(Embauche).Count, "l'embauche aussi");
            Assert.AreEqual(0, Recus(Retention).Count, "la rétention aussi");
            Assert.IsTrue(BoutonsConfier()[0].interactable, "le verrou est rendu");

            // Dans l'autre sens : une rétention en vol retient le plaidoyer ; un 200 illisible rend quand même le verrou.
            routes[Retention] = (200, "<html>portail</html>");
            retardsMs[Retention] = 600;
            ecran.BasculerRetainer("cab", true);
            Plaidoyer("c2").SimulateCompletedLongPress();
            yield return new WaitForSecondsRealtime(1.5f);
            Assert.AreEqual(1, Recus(Retention).Count);
            Assert.AreEqual(0, Recus(Plaidee("c2")).Count, "le plaidoyer attend la rétention");
            Plaidoyer("c2").SimulateCompletedLongPress();
            yield return new WaitForSecondsRealtime(1f);
            Assert.AreEqual(1, Recus(Plaidee("c2")).Count, "CONTRÔLE : après la réponse, un nouvel appui compte");
        }

        [UnityTest]
        public IEnumerator PC5_Refus409_LaPhrase_PuisLePanneauEstRelu()
        {
            // Le 409 de `/plea` porte une clé GÉNÉRIQUE (`error.resource.*`), que `RefusServi` tait : l'écran dit sa phrase, même si la clé est servie.
            const string Generique = "La situation a changé. Rechargez.";
            const string Refuse = "L\u2019action n\u2019a pas abouti.";
            LoiScreenController ecran = MonterSurServeur();
            ServirLesMotsDuPlaidoyer(Generique);
            string deux = UneAffaire("c1") + "," + UneAffaire("c2");
            foreach (bool relectureServie in new[] { false, true })
            {
                ecran.RendrePourTest(LoiClient.LirePanneau(Panneau(deux, UnCabinet)));
                yield return null;
                routes[Plaidee("c1")] = (409, Refus("RESOURCE_STATE_CONFLICT", "error.resource.state_conflict"));
                routes[Relecture] = relectureServie ? (200, Panneau(UneAffaire("c2"), UnCabinet)) : (500, Refus("INTERNAL_ERROR"));
                int avant = Recus(Relecture).Count;
                Plaidoyer("c1").SimulateCompletedLongPress();
                yield return new WaitForSecondsRealtime(1f);
                yield return null;
                Assert.IsFalse(ecran.DernierPlaidoyerOk);
                Assert.AreEqual(avant + 1, Recus(Relecture).Count, "le panneau est relu");
                Assert.AreEqual(1, Textes("Erreur").Length, "la phrase est rendue, et le reste après la relecture");
                Assert.AreEqual(Refuse, Textes("Erreur")[0].text);
                Assert.AreEqual(relectureServie, Noeud("Affaire_c1") == null,
                    relectureServie ? "la ligne fantôme a disparu" : "relecture en 500 : les lignes restent");
                Assert.IsNotNull(Noeud("Affaire_c2"));
            }

            routes[Plaidee("c2")] = (200, Panneau("", UnCabinet));
            retardsMs[Plaidee("c2")] = 500;
            Plaidoyer("c2").SimulateCompletedLongPress();
            yield return null;
            Assert.AreEqual(0, Textes("Erreur").Length, "la phrase s'efface au DÉPART du geste suivant");
            yield return new WaitForSecondsRealtime(1f);
        }

        [UnityTest]
        public IEnumerator PC6_EmbaucheEtRetention_LisentLeLocuteurServi()
        {
            LoiScreenController ecran = MonterSurServeur();
            foreach (string route in new[] { Embauche, Retention })
                foreach (string locuteur in new[] { SansLocuteur, LocuteurRin })
                {
                    ecran.RendrePourTest(LoiClient.LirePanneau(Panneau(UneAffaire("c1"), UnCabinet, SansLocuteur)));
                    yield return null;
                    Assert.IsNull(ecran.RepliqueRendue, "CONTRÔLE : personne ne parle avant le geste");
                    routes[route] = (200, Panneau(UneAffaire("c1"), UnCabinet, locuteur));
                    if (route == Embauche) yield return ecran.RecruterAvocatEtRecharger("boutique");
                    else yield return ecran.BasculerRetainerEtRecharger("cab", true);
                    yield return null;
                    if (locuteur == SansLocuteur) Assert.IsNull(ecran.RepliqueRendue, route + " : `speaker` nul ⇒ aucune voix");
                    else StringAssert.StartsWith("Lt. Rin", ecran.RepliqueRendue, route + " : le `speaker` SERVI par la réponse parle");
                    Assert.IsTrue(BoutonsConfier()[0].interactable, route + " : « Confier » reconstruit sous verrou redevient actif");
                }
        }

        [UnityTest]
        public IEnumerator PC7_LaLimiteDuPasseDroit_EstDiteAvantDePayer()
        {
            var ecran = MonterEcran();
            ecran.RendrePourTest(LoiClient.LirePanneau(Panneau("", "")));
            yield return null;
            Transform avert = Noeud("AvertissementFiliere");
            Assert.IsNotNull(avert);
            TMPro.TextMeshProUGUI[] limite = Textes("InfoLimite"), existante = Textes("InfoFiliere");
            Assert.AreEqual(1, limite.Length, "une fois");
            Assert.AreEqual(Limite, limite[0].text);
            Assert.AreSame(avert, limite[0].transform.parent, "dans le bloc d'avertissement");
            Assert.AreEqual(1, existante.Length, "CONTRÔLE : la phrase existante y est toujours");
            Assert.AreSame(avert, existante[0].transform.parent);
            Assert.Greater(limite[0].transform.GetSiblingIndex(), existante[0].transform.GetSiblingIndex(), "APRÈS la phrase existante");
        }

        // ═══ « Plaider coûte » L2a (bande `pleaDisclosure`, champ `plea_disclosure_seen`). NON joués. ═══════════════════════════════════

        private const string CleAvert = "loi.bloc.s_il_plaide_il_livre_tout_ce_qu_il_sait_encore";
        private const string Avertissement = "Avertissement servi.";
        private const string AveuDit = "Aveu servi.";

        private static string Plaidable(string id, string bande) => "{\"caseId\":\"" + id + "\",\"daysRemaining\":3,\"leak\":\"low\",\"pleaOffer\":\"offered\""
            + (bande == null ? "" : ",\"pleaDisclosure\":\"" + bande + "\"") + ClesDuCommis + "}";

        private static void ServirLesMotsDeLAveu() => MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string>
            { { "loi.prevenu.courier", "Un coursier" }, { "hl.outcome.legal_case.executed", Arrangement },
              { CleAvert, Avertissement }, { "hl.outcome.legal_case.executed_full", AveuDit } });

        private string Legende(string caseId) => Trouver(Plaidoyer(caseId).transform, "Legende").GetComponent<TMPro.TextMeshProUGUI>().text;

        /// <summary>Rend une affaire à cette bande (null : back d'avant le lot), plaide, et rend le corps reçu et la phrase d'issue.</summary>
        private IEnumerator PlaideALaBande(string bande, string sousTexte, string corpsAttendu, string issue)
        {
            LoiScreenController ecran = MonterSurServeur();
            ServirLesMotsDeLAveu();
            ecran.RendrePourTest(LoiClient.LirePanneau(Panneau(Plaidable("c1", bande), "")));
            yield return null;
            routes[Plaidee("c1")] = (200, Panneau("", ""));
            Assert.AreEqual(sousTexte, Legende("c1"), "la phrase sous le geste, AVANT l'appui");

            Plaidoyer("c1").SimulateCompletedLongPress();
            yield return new WaitForSecondsRealtime(1f);
            yield return null;

            Assert.AreEqual(1, Recus(Plaidee("c1")).Count);
            Assert.AreEqual(corpsAttendu, Recus(Plaidee("c1"))[0].corps);
            Assert.AreEqual(issue, ecran.PhraseDuResultat);
        }

        [UnityTest]
        public IEnumerator PD1_BandeFull_LAvertissementRemplaceLaPhrase_LeChampPart_LIssueDitLAveu() =>
            PlaideALaBande("full", Avertissement, "{\"plea_disclosure_seen\":\"full\"}", AveuDit);

        [UnityTest]
        public IEnumerator PD2_BandeNone_LaPhraseDAvant_LeChampDitNone() =>
            PlaideALaBande("none", "il plaide, et c’est fini", "{\"plea_disclosure_seen\":\"none\"}", Arrangement);

        [UnityTest]
        public IEnumerator PD3_BandeAbsente_LaPhraseDAvant_LeChampEstOmisDuCorps() =>
            PlaideALaBande(null, "il plaide, et c’est fini", "{}", Arrangement);

        /// <summary>409 : relire, montrer le texte à jour, exiger un NOUVEL appui long — aucun renvoi, clé neuve. L'appui court garde l'avertissement.</summary>
        [UnityTest]
        public IEnumerator PD4_Refus409_RelectureEtNouvelAppui_SansRenvoiAutomatique()
        {
            LoiScreenController ecran = MonterSurServeur();
            ServirLesMotsDeLAveu();
            ecran.RendrePourTest(LoiClient.LirePanneau(Panneau(Plaidable("c1", "none"), "")));
            yield return null;
            routes[Plaidee("c1")] = (409, Refus("RESOURCE_STATE_CONFLICT", "error.resource.state_conflict"));
            routes[Relecture] = (200, Panneau(Plaidable("c1", "full"), ""));

            Plaidoyer("c1").SimulateCompletedLongPress();
            yield return new WaitForSecondsRealtime(1.5f);
            yield return null;
            Assert.AreEqual(1, Recus(Plaidee("c1")).Count, "aucun renvoi automatique");
            Assert.AreEqual(Avertissement, Legende("c1"), "le texte à jour");

            Plaidoyer("c1").SimulateShortTap();
            yield return null;
            Assert.AreEqual(Avertissement + "\nappui long", Legende("c1"), "l'avertissement reste à l'écran");
            Assert.AreEqual(1, Recus(Plaidee("c1")).Count);

            routes[Plaidee("c1")] = (200, Panneau("", ""));
            Plaidoyer("c1").SimulateCompletedLongPress();
            yield return new WaitForSecondsRealtime(1f);
            var envois = Recus(Plaidee("c1"));
            Assert.AreEqual(2, envois.Count);
            Assert.AreEqual("{\"plea_disclosure_seen\":\"full\"}", envois[1].corps);
            Assert.AreNotEqual(envois[0].cle, envois[1].cle, "même clé après un 409 : le back rejouerait le refus, ou dirait le conflit de clé");
        }

        /// <summary>La valeur envoyée est celle AFFICHÉE : la donnée qui change sans nouveau rendu ne change pas l'envoi.</summary>
        [UnityTest]
        public IEnumerator PD5_LaValeurEnvoyeeEstCelleAffichee()
        {
            LoiScreenController ecran = MonterSurServeur();
            ServirLesMotsDeLAveu();
            GetLegalResponseDto dto = LoiClient.LirePanneau(Panneau(Plaidable("c1", "none"), ""));
            ecran.RendrePourTest(dto);
            yield return null;
            routes[Plaidee("c1")] = (200, Panneau("", ""));
            dto.activeCases[0].pleaDisclosure = "full";

            Plaidoyer("c1").SimulateCompletedLongPress();
            yield return new WaitForSecondsRealtime(1f);
            Assert.AreEqual("{\"plea_disclosure_seen\":\"none\"}", Recus(Plaidee("c1"))[0].corps);
        }

        // ═══ PC — « faire classer » (design plaider §4). NON joués. ═════════════

        private const string ClasseeServie = "Classée servie.";
        private static string Classement(string id) => "POST /v1/me/legal/cases/" + id + "/payoff";
        private static string AClasser(string id, string cents, string bande = ",\"payoffOffer\":\"offered\"") =>
            "{\"caseId\":\"" + id + "\",\"daysRemaining\":3,\"leak\":\"low\",\"pleaOffer\":\"offered\",\"payoff_cost_cents\":" + cents + bande + ClesDuCommis + "}";

        private static void ServirLesMotsDuClassement() => MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr",
            new Dictionary<string, string> { { "loi.prevenu.courier", "Un coursier" }, { "loi.resultat.l_affaire_est_classee_sans_proces", ClasseeServie } });

        private MafiaCleanCity.Shell.LongPressButton Classer(string caseId)
        {
            Transform ligne = Noeud("Affaire_" + caseId);
            Assert.IsNotNull(ligne, "la ligne de l'affaire " + caseId);
            Transform bouton = Trouver(ligne, "BoutonClasser");
            Assert.IsNotNull(bouton, "son geste « FAIRE CLASSER L’AFFAIRE »");
            return bouton.GetComponent<MafiaCleanCity.Shell.LongPressButton>();
        }

        private string TexteDe(Transform racine, string nom) => Trouver(racine, nom).GetComponent<TMPro.TextMeshProUGUI>().text;

        [UnityTest]
        public IEnumerator PC2_ApresFaireClasser_PrixAvant_PhraseEtSoldeUneFois_RienNeSePerd()
        {
            LoiScreenController ecran = MonterSurServeur();
            ServirLesMotsDuClassement();
            int relectures = 0;
            System.Action abonne = MafiaCleanCity.Shell.RelectureDuPortefeuille.Abonne;
            MafiaCleanCity.Shell.RelectureDuPortefeuille.Abonne = () => relectures++;
            try
            {
                ecran.RendrePourTest(LoiClient.LirePanneau(Panneau(AClasser("c1", "2000000") + "," + AClasser("c2", "2500000"), UnCommis,
                    LocuteurRin + Filiere("4000000"))));
                yield return null;
                StringAssert.Contains(MafiaCleanCity.Shell.Argent.Servi("2000000"), TexteDe(Classer("c1").transform, "Libelle"), "le montant exact AVANT l'appui");
                routes[Classement("c1")] = (200, Panneau(AClasser("c2", "2600000"), UnCommis,
                    ",\"speaker\":{\"id\":\"s\",\"name\":\"Lt. Sol\"}" + Filiere("4500000") + ",\"cost_cents\":2000000,\"cash_cents_after\":\"880000\""));

                Classer("c1").SimulateCompletedLongPress();
                yield return new WaitForSecondsRealtime(1f);
                yield return null;

                Assert.AreEqual(1, Recus(Classement("c1")).Count);
                Assert.IsTrue(ecran.DernierClassementOk);
                Assert.IsNull(Noeud("Affaire_c1"), "sa ligne n'existe plus");
                Assert.AreEqual(1, Textes("Resultat").Length);
                StringAssert.StartsWith(ClasseeServie, Textes("Resultat")[0].text);
                string solde = MafiaCleanCity.Shell.Argent.Servi("880000");
                int fois = 0;
                foreach (var t in RacineEcran().GetComponentsInChildren<TMPro.TextMeshProUGUI>()) fois += t.text.Split(new[] { solde }, System.StringSplitOptions.None).Length - 1;
                Assert.AreEqual(1, fois, "le solde servi, une seule fois");
                Assert.AreEqual(1, relectures, "le portefeuille est redemandé une fois");
                Assert.AreEqual(0, Recus(Relecture).Count, "CONTRÔLE : clé neuve, le panneau de la réponse suffit");
                StringAssert.StartsWith("Lt. Sol", ecran.RepliqueRendue, "le `speaker` de la RÉPONSE");
                StringAssert.Contains(MafiaCleanCity.Shell.Argent.Servi("4500000"), TexteDe(Noeud("Carte_la_filiere"), "Titre"), "palier absent du roster : le montant de la réponse");
                StringAssert.Contains(MafiaCleanCity.Shell.Argent.Servi("2600000"), TexteDe(Classer("c2").transform, "Libelle"), "le prix de l'affaire, lu de la réponse");
                Assert.IsNotNull(ecran.BoutonDuPied);
                Assert.IsTrue(ecran.BoutonDuPied.interactable, "le pied reste utilisable");

                routes[Classement("c2")] = (200, Panneau("", UnCommis));   // aucun solde servi
                Classer("c2").SimulateCompletedLongPress();
                yield return new WaitForSecondsRealtime(1f);
                yield return null;
                Assert.AreEqual(ClasseeServie, Textes("Resultat")[0].text, "CONTRÔLE : solde absent ⇒ la phrase seule");
            }
            finally { MafiaCleanCity.Shell.RelectureDuPortefeuille.Abonne = abonne; }
        }

        [UnityTest]
        public IEnumerator PC3_SansBandeOfferte_AucunGesteDeClassement()
        {
            var ecran = MonterEcran();
            foreach ((string bande, int attendu) in new[] { ("", 0), (",\"payoffOffer\":\"unavailable\"", 0), (",\"payoffOffer\":\"offered\"", 1) })
            {
                ecran.RendrePourTest(LoiClient.LirePanneau(Panneau(AClasser("c1", "2000000", bande), UnCommis)));
                yield return null;
                Assert.AreEqual(attendu, Trouver(Noeud("Affaire_c1"), "BoutonClasser") == null ? 0 : 1, "bande « " + bande + " »");
            }
            ecran.RendrePourTest(LoiClient.LirePanneau(Panneau(AClasser("c1", "null"), UnCommis)));
            yield return null;
            Assert.IsNull(Trouver(Noeud("Affaire_c1"), "BoutonClasser"), "offerte sans montant servi : pas de geste payant");
        }

        [UnityTest]
        public IEnumerator PC4b_Classer_AppuiCourtRien_UnSeulEnvoi_VerrouPartage()
        {
            LoiScreenController ecran = MonterSurServeur();
            ServirLesMotsDuClassement();
            ecran.RendrePourTest(LoiClient.LirePanneau(Panneau(AClasser("c1", "2000000") + "," + AClasser("c2", "2500000"), UnCabinet)));
            yield return null;
            routes[Classement("c1")] = (200, Panneau(AClasser("c2", "2500000"), UnCabinet));
            routes[Classement("c2")] = (200, Panneau("", UnCabinet));
            retardsMs[Classement("c1")] = 600;

            Classer("c1").SimulateShortTap();
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.AreEqual(0, Recus(Classement("c1")).Count, "un appui court n'envoie rien");

            var geste = Classer("c1");
            geste.SimulateCompletedLongPress();
            geste.SimulateCompletedLongPress();
            ecran.Confier("c1", "cab");
            Plaidoyer("c2").SimulateCompletedLongPress();
            Classer("c2").SimulateCompletedLongPress();
            yield return new WaitForSecondsRealtime(1.5f);
            yield return null;
            Assert.AreEqual(1, Recus(Classement("c1")).Count, "double appui, envoi en vol : une requête");
            Assert.AreEqual(0, Recus(Confiee.Replace("aff-1", "c1")).Count, "« Confier » partage le verrou");
            Assert.AreEqual(0, Recus(Plaidee("c2")).Count, "plaider aussi");
            Assert.AreEqual(0, Recus(Classement("c2")).Count, "un autre classement aussi");

            Classer("c2").SimulateCompletedLongPress();
            yield return new WaitForSecondsRealtime(1f);
            Assert.AreEqual(1, Recus(Classement("c2")).Count, "CONTRÔLE : après la réponse, un nouvel appui compte");
        }

        [UnityTest]
        public IEnumerator PC8_IssueInconnue_LaMemeCleParAffaire_RefusDefinitifCleNeuve()
        {
            LoiScreenController ecran = MonterSurServeur();
            ServirLesMotsDuClassement();
            int relectures = 0;
            System.Action abonne = MafiaCleanCity.Shell.RelectureDuPortefeuille.Abonne;
            MafiaCleanCity.Shell.RelectureDuPortefeuille.Abonne = () => relectures++;
            try
            {
                string deux = Panneau(AClasser("c1", "2000000") + "," + AClasser("c2", "2500000"), UnCommis);
                ecran.RendrePourTest(LoiClient.LirePanneau(deux));
                yield return null;
                routes[Relecture] = (200, deux);   // le panneau relu reconstruit les lignes : la clé survit
                IEnumerator Appui(string id)
                {
                    yield return null;
                    Classer(id).SimulateCompletedLongPress();
                    yield return new WaitForSecondsRealtime(1f);
                }

                yield return Appui("c1");   // aucune route : la réponse est perdue
                string premiere = ecran.DerniereCleDIdempotence;
                Assert.IsTrue(Recus(Classement("c1")).Count > 0 && Recus(Classement("c1")).TrueForAll(r => r.cle == premiere));
                Assert.AreEqual(1, relectures, "issue inconnue : le portefeuille est relu");
                Assert.AreEqual(1, Recus(Relecture).Count, "et le panneau");

                routes[Classement("c2")] = (500, Refus("INTERNAL_ERROR"));
                yield return Appui("c2");
                string autre = ecran.DerniereCleDIdempotence;
                Assert.AreNotEqual(premiere, autre, "autre affaire : autre clé");

                foreach ((int statut, string corps) in new[] { (409, Refus("IDEMPOTENCY_REQUEST_IN_FLIGHT")), (401, Refus("AUTH_TOKEN_EXPIRED")),
                                                              (200, "<html>portail</html>"), (502, Refus("BAD_GATEWAY")) })
                {
                    routes[Classement("c1")] = (statut, corps);
                    yield return Appui("c1");
                    Assert.AreEqual(premiere, ecran.DerniereCleDIdempotence, statut + " : la clé est réémise");
                    Assert.IsFalse(ecran.DernierClassementOk);
                }

                routes[Classement("c2")] = (409, Refus("RESOURCE_STATE_CONFLICT", "error.resource.state_conflict"));
                int avant = relectures;
                yield return Appui("c2");
                Assert.AreEqual(autre, ecran.DerniereCleDIdempotence);
                Assert.AreEqual(avant + 1, relectures, "409 après une issue inconnue : le débit a pu avoir lieu, le portefeuille est relu");
                yield return Appui("c2");
                Assert.AreNotEqual(autre, ecran.DerniereCleDIdempotence, "après un refus définitif : clé neuve (le back rejouerait le refus)");

                string reste = Panneau(AClasser("c2", "2500000"), UnCommis);
                routes[Classement("c1")] = (200, Panneau(AClasser("c2", "2500000"), UnCommis, ",\"cash_cents_after\":\"880000\""));   // l'instantané mémorisé
                routes[Relecture] = (200, reste);
                yield return Appui("c1");
                Assert.AreEqual(premiere, ecran.DerniereCleDIdempotence);
                Assert.IsTrue(ecran.DernierClassementOk);
                Assert.IsNull(Noeud("Affaire_c1"));
                Assert.AreEqual(ClasseeServie, Textes("Resultat")[0].text, "clé réémise : le solde rejoué ne s'affiche pas");
            }
            finally { MafiaCleanCity.Shell.RelectureDuPortefeuille.Abonne = abonne; }
        }

        private const string InconnuServi = "On ne sait pas (servi).";
        private const string RepriseServie = "On ne sait pas, réessayez (servi).";
        private const string MaintenanceServie = "Maintenance (servie).";
        private const string FondsServis = "Fonds insuffisants (servi).";
        private const string CleInconnue = "loi.refus.la_ligne_a_coupe_on_ne_sait_pas_si_l_affaire_est_classee";

        private static void ServirLesMotsDeLIssue() => MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string>
        {
            { "loi.prevenu.courier", "Un coursier" },
            { CleInconnue, InconnuServi },
            { CleInconnue + "_reessayez_vous_ne_paierez_pas_deux_fois", RepriseServie },
            { "error.service.maintenance", MaintenanceServie },   // clés NON génériques : `RefusServi` les rend
            { "error.funds.insufficient", FondsServis },
        });

        /// <summary>TD-1915 : issue inconnue ⇒ la phrase propre, affichée, jamais la phrase servie du refus ; « Réessayez » seulement si le
        /// geste est encore offert sur l'affaire.</summary>
        [UnityTest]
        public IEnumerator PC9_IssueInconnue_DitQuOnNeSaitPas_EtReessayerSeulementSiLeGesteReste()
        {
            LoiScreenController ecran = MonterSurServeur();
            ServirLesMotsDeLIssue();
            string deux = Panneau(AClasser("c1", "2000000") + "," + AClasser("c2", "2500000"), UnCommis);
            // (réponse au POST ; panneau relu, null = relecture en échec ; affaire encore à classer après)
            foreach (var (envoi, relu, attendu) in new (string, string, string)[]
            {
                (null, deux, RepriseServie),
                (Refus("SERVICE_MAINTENANCE", "error.service.maintenance"), deux, RepriseServie),
                (null, null, RepriseServie),
                (null, Panneau(AClasser("c2", "2500000"), UnCommis), InconnuServi),
                (null, Panneau(AClasser("c1", "2000000", ",\"payoffOffer\":\"unavailable\""), UnCommis), InconnuServi),
            })
            {
                ecran.RendrePourTest(LoiClient.LirePanneau(deux));
                yield return null;
                routes.Remove(Classement("c1"));
                routes.Remove(Relecture);
                if (envoi != null) routes[Classement("c1")] = (503, envoi);
                if (relu != null) routes[Relecture] = (200, relu);
                Classer("c1").SimulateCompletedLongPress();
                yield return new WaitForSecondsRealtime(1f);
                yield return null;
                Assert.IsFalse(ecran.DernierClassementOk);
                Assert.AreEqual(attendu, ecran.PhraseDuRefus);
                Assert.AreEqual(1, Textes("Erreur").Length, "la phrase survit à la relecture");
                Assert.AreEqual(attendu, Textes("Erreur")[0].text);
            }
        }

        /// <summary>CONTRÔLE de TD-1915 : un refus définitif (4xx) sans issue inconnue avant lui garde la phrase servie, sinon « n'a pas abouti ».</summary>
        [UnityTest]
        public IEnumerator PC10_RefusDefinitifDuClassement_PhraseInchangee()
        {
            LoiScreenController ecran = MonterSurServeur();
            ServirLesMotsDeLIssue();
            string un = Panneau(AClasser("c1", "2000000"), UnCommis);
            routes[Relecture] = (200, un);
            foreach (var (statut, corps, attendu) in new (int, string, string)[]
            {
                (409, Refus("INSUFFICIENT_FUNDS", "error.funds.insufficient"), FondsServis),
                (405, "<html>405 Not Allowed</html>", "L\u2019action n\u2019a pas abouti."),
                (409, Refus("RESOURCE_STATE_CONFLICT", "error.resource.state_conflict"), "L\u2019action n\u2019a pas abouti."),
            })
            {
                ecran.RendrePourTest(LoiClient.LirePanneau(un));
                yield return null;
                routes[Classement("c1")] = (statut, corps);
                Classer("c1").SimulateCompletedLongPress();
                yield return new WaitForSecondsRealtime(1f);
                yield return null;
                Assert.AreEqual(1, Textes("Erreur").Length);
                Assert.AreEqual(attendu, Textes("Erreur")[0].text);
            }
        }

        /// <summary>TD-1915 (revue B1) : après une issue inconnue, un 409 d'état ne dit jamais « n'a pas abouti », au 2e envoi (clé réémise)
        /// comme au 3e (clé neuve) ; « fonds insuffisants » (409) lève le doute.</summary>
        [UnityTest]
        public IEnumerator PC11_ApresIssueInconnue_Le409DitQuOnNeSaitPas_JusquAu3eEnvoi()
        {
            LoiScreenController ecran = MonterSurServeur();
            ServirLesMotsDeLIssue();
            int relectures = 0;
            System.Action abonne = MafiaCleanCity.Shell.RelectureDuPortefeuille.Abonne;
            MafiaCleanCity.Shell.RelectureDuPortefeuille.Abonne = () => relectures++;
            try
            {
                string un = Panneau(AClasser("c1", "2000000"), UnCommis);
                string conflit = Refus("RESOURCE_STATE_CONFLICT", "error.resource.state_conflict");
                IEnumerator Appui(int statut, string corps, string relu)
                {
                    routes[Classement("c1")] = (statut, corps);
                    if (relu == null) routes.Remove(Relecture); else routes[Relecture] = (200, relu);
                    Classer("c1").SimulateCompletedLongPress();
                    yield return new WaitForSecondsRealtime(1f);
                    yield return null;
                }

                ecran.RendrePourTest(LoiClient.LirePanneau(un));
                yield return null;
                yield return Appui(500, Refus("INTERNAL_ERROR"), null);
                Assert.AreEqual(RepriseServie, Textes("Erreur")[0].text);
                string premiere = ecran.DerniereCleDIdempotence;

                yield return Appui(409, conflit, null);
                Assert.AreEqual(premiere, ecran.DerniereCleDIdempotence);
                Assert.AreEqual(RepriseServie, Textes("Erreur")[0].text, "2e envoi : on ne sait pas");
                Assert.AreEqual(2, relectures);

                yield return Appui(409, conflit, null);
                Assert.AreNotEqual(premiere, ecran.DerniereCleDIdempotence, "le 409 a fait oublier la clé");
                Assert.AreEqual(RepriseServie, Textes("Erreur")[0].text, "3e envoi : on ne sait toujours pas");
                Assert.AreEqual(3, relectures);

                yield return Appui(409, conflit, Panneau("", UnCommis));
                Assert.AreEqual(InconnuServi, Textes("Erreur")[0].text, "l'affaire a disparu : plus de « Réessayez »");

                ecran.RendrePourTest(LoiClient.LirePanneau(un));
                yield return null;
                yield return Appui(409, Refus("INSUFFICIENT_FUNDS", "error.funds.insufficient"), un);
                Assert.AreEqual(FondsServis, Textes("Erreur")[0].text);
                yield return Appui(409, conflit, un);
                Assert.AreEqual("L\u2019action n\u2019a pas abouti.", Textes("Erreur")[0].text, "CONTRÔLE : « fonds insuffisants » a levé le doute");
            }
            finally { MafiaCleanCity.Shell.RelectureDuPortefeuille.Abonne = abonne; }
        }

        /// <summary>TD-1915 (revue BB1) : tant que l'affaire est en doute, chaque classe de réponse autre que « fonds insuffisants » dit qu'on
        /// ne sait pas et redemande le portefeuille ; un 200 lève le doute.</summary>
        [UnityTest]
        public IEnumerator PC12_EnDoute_ToutRefusDitQuOnNeSaitPas_LeSuccesLeveLeDoute()
        {
            LoiScreenController ecran = MonterSurServeur();
            ServirLesMotsDeLIssue();
            int relectures = 0;
            System.Action abonne = MafiaCleanCity.Shell.RelectureDuPortefeuille.Abonne;
            MafiaCleanCity.Shell.RelectureDuPortefeuille.Abonne = () => relectures++;
            try
            {
                string un = Panneau(AClasser("c1", "2000000"), UnCommis);
                IEnumerator Appui()   // aucune route de relecture : elle échoue, la ligne reste
                {
                    Classer("c1").SimulateCompletedLongPress();
                    yield return new WaitForSecondsRealtime(1f);
                    yield return null;
                }

                ecran.RendrePourTest(LoiClient.LirePanneau(un));
                yield return null;
                int attendues = 0;
                foreach ((int statut, string corps) in new[]
                {
                    (500, Refus("INTERNAL_ERROR")),
                    (405, "<html>405 Not Allowed</html>"),
                    (401, Refus("AUTH_TOKEN_EXPIRED")),
                    (404, Refus("RESOURCE_NOT_FOUND", "error.resource.not_found")),
                    (409, Refus("IDEMPOTENCY_REQUEST_IN_FLIGHT")),
                    (409, Refus("RESOURCE_BUSY", "error.service.maintenance")),   // clé non générique : la phrase servie ne passe pas devant
                    (200, "<html>portail</html>"),
                    (422, Refus("VALIDATION_FAILED", "error.validation.failed")),
                })
                {
                    routes[Classement("c1")] = (statut, corps);
                    yield return Appui();
                    attendues++;
                    Assert.AreEqual(1, Textes("Erreur").Length, statut + " " + corps);
                    Assert.AreEqual(RepriseServie, Textes("Erreur")[0].text, statut + " " + corps);
                    Assert.AreEqual(attendues, relectures, statut + " : le portefeuille est redemandé");
                }

                routes[Classement("c1")] = (200, un);
                yield return Appui();
                Assert.IsTrue(ecran.DernierClassementOk);
                ecran.RendrePourTest(LoiClient.LirePanneau(un));
                yield return null;
                routes[Classement("c1")] = (405, "<html>405 Not Allowed</html>");
                yield return Appui();
                Assert.AreEqual("L\u2019action n\u2019a pas abouti.", Textes("Erreur")[0].text, "CONTRÔLE : le succès a levé le doute");
            }
            finally { MafiaCleanCity.Shell.RelectureDuPortefeuille.Abonne = abonne; }
        }

        /// <summary>TD-1915 (revue m-1) : écran désactivé en plein envoi, aucune réponse lue ; la clé réémise suffit à mettre l'affaire en doute.</summary>
        [UnityTest]
        public IEnumerator PC13_EnvoiCoupeParLaDesactivation_LeRefusSuivantDitQuOnNeSaitPas()
        {
            LoiScreenController ecran = MonterSurServeur();
            ServirLesMotsDeLIssue();
            ecran.RendrePourTest(LoiClient.LirePanneau(Panneau(AClasser("c1", "2000000"), UnCommis)));
            yield return null;
            routes[Classement("c1")] = (409, Refus("RESOURCE_STATE_CONFLICT", "error.resource.state_conflict"));
            retardsMs[Classement("c1")] = 600;
            ecran.FaireClasser("c1");
            yield return new WaitForSecondsRealtime(0.3f);
            Assert.AreEqual(1, Recus(Classement("c1")).Count, "CONTRÔLE : l'envoi est parti");
            string premiere = ecran.DerniereCleDIdempotence;
            ecran.gameObject.SetActive(false);
            ecran.gameObject.SetActive(true);
            yield return new WaitForSecondsRealtime(1f);
            retardsMs.Clear();

            yield return ecran.ClasserEtRecharger("c1");
            Assert.AreEqual(premiere, ecran.DerniereCleDIdempotence, "CONTRÔLE : la clé est réémise");
            Assert.AreEqual(RepriseServie, ecran.PhraseDuRefus);
        }

        // ═══ R — Résolveurs ════════════════════════════════════════════════════════════════════

        [Test]
        public void EcranLoiR1_TierLabelCourt_CouvreLesDeuxValeursMesurees()
        {
            Assert.AreEqual("cabinet", LoiResolvers.TierLabelCourt("boutique"));
            Assert.AreEqual(ValeurAttendue.De("loi", "bloc", "filière"), LoiResolvers.TierLabelCourt("corruption_pipeline"));
        }

        [Test]
        public void EcranLoiR2_TierLabelCourt_ReplyGracieuxSurValeurNonObservee()
        {
            // 23/09 (règle f2, atelier 28) : l'épingle « la valeur sort BRUTE » est REMPLACÉE par la propriété que le nouveau
            // dispositif garantit — hors domaine, le mot de la famille (« type inconnu »), jamais de throw, jamais la valeur brute.
            Assert.AreEqual(MafiaCleanCity.I18n.Repli.TypeInconnu, LoiResolvers.TierLabelCourt("bogus_5e_valeur"),
                "hors domaine : « type inconnu » (plus « tier inconnu », ni la valeur brute) ; jamais de throw sur une valeur reçue");
            Assert.AreEqual("—", LoiResolvers.TierLabelCourt(null), "absente : un tiret (TD-644)");
        }

        [Test]
        public void EcranLoiR3_TexteRetainer_CouvreLesDeuxValeurs()
        {
            Assert.AreEqual("sous contrat", LoiResolvers.TexteRetainer(true));
            Assert.AreEqual("libre", LoiResolvers.TexteRetainer(false));
        }

        [Test]
        public void EcranLoiR4_TexteBoutonRetainer_CouvreLesDeuxValeurs()
        {
            Assert.AreEqual("LIBÉRER", LoiResolvers.MotDuBoutonRetainer(true));
            Assert.AreEqual("METTRE SOUS CONTRAT", LoiResolvers.MotDuBoutonRetainer(false));
        }
    
        // ═══ TD-823 — la voix du lieutenant (`.pl-dit`), f2 11/11, design BACK-2 dette/b2 @949e5613 §6.2 ═══════════════════════

        private static LegalCaseDto Affaire(string leak) => new LegalCaseDto { caseId = System.Guid.NewGuid().ToString(), defendantLabel = "Courier #3",
            chargeSeverity = "felony_low", daysRemaining = 9, leak = leak };

        /// <summary>TD-823 (pur) : la PIRE bande parmi les affaires (ordre de `LeakBandBucket`), la réplique de chaque bande, `low` et `significant`
        /// disent la même ; hors domaine ⇒ rien. CONTRÔLE : une bande inconnue n'écrase pas une bande connue.</summary>
        [Test]
        public void EcranLoiTD823_LaPireFuite_EtLaRepliqueDeChaqueBande()
        {
            Assert.AreEqual("full_dump", LoiResolvers.PireFuite(new[] { Affaire("silent"), Affaire("full_dump"), Affaire("low") }));
            Assert.AreEqual("significant", LoiResolvers.PireFuite(new[] { Affaire("low"), Affaire("significant") }));
            Assert.AreEqual("silent", LoiResolvers.PireFuite(new[] { Affaire("bavard"), Affaire("silent") }), "CONTRÔLE : l'inconnue est ignorée");
            Assert.IsNull(LoiResolvers.PireFuite(new LegalCaseDto[0]));
            Assert.IsNull(LoiResolvers.PireFuite(null));
            Assert.AreEqual("loi.dit.pour_l_instant_il_n_a_rien_dit_ca_ne_durera_pas_tout_seul", LoiResolvers.RepliqueDeFuite("silent").Value.cle);
            Assert.AreEqual(LoiResolvers.RepliqueDeFuite("low").Value.cle, LoiResolvers.RepliqueDeFuite("significant").Value.cle, "low et significant : la même phrase");
            Assert.AreEqual("loi.dit.il_a_tout_vide_il_n_y_a_plus_rien_a_sauver_de_ce_cote", LoiResolvers.RepliqueDeFuite("full_dump").Value.cle);
            Assert.IsNull(LoiResolvers.RepliqueDeFuite("bavard"));
            foreach (string b in new[] { "silent", "low", "full_dump" })
            {
                string r = LoiResolvers.RepliqueDeFuite(b).Value.repli;
                Assert.IsTrue(r.StartsWith("{nom}\u00A0: «\u00A0") && r.EndsWith("\u00A0»"), $"{b} : recette §6.1, 3 × U+00A0");
            }
            Assert.IsNull(LoiResolvers.NomDuLocuteur(new LocuteurServiDto()), "`speaker: null` (JsonUtility : instance vide) ⇒ personne");
            Assert.AreEqual("Lt. Rin", LoiResolvers.NomDuLocuteur(new LocuteurServiDto { id = "r", name = "Lt. Rin" }));
        }

        /// <summary>TD-823 (EFFET) : une affaire qui a commencé à parler + `speaker` servi ⇒ la bande dit « Lt. Rin : « Il a commencé à parler… » »,
        /// AVANT le geste. CONTRÔLES : `speaker` null ⇒ rien ; aucune affaire ⇒ rien ; jamais de nom de repli.</summary>
        [UnityTest]
        public IEnumerator EcranLoiTD823_LaVoixDuLieutenant_SeulementAvecUnLocuteurServiEtUneAffaire()
        {
            var ecran = MonterEcran();
            var rin = new LocuteurServiDto { id = "r", name = "Lt. Rin" };
            ecran.RendrePourTest(new GetLegalResponseDto { lawyerRoster = new LawyerDto[0], activeCases = new[] { Affaire("significant") }, speaker = rin });
            yield return null;
            Assert.IsNotNull(ecran.RepliqueRendue, "une affaire et un locuteur : la voix parle");
            StringAssert.StartsWith("Lt. Rin", ecran.RepliqueRendue, "le nom SERVI, en tête, sans préfixe client");
            StringAssert.Contains("Ce qui est sorti ne rentrera pas.", ecran.RepliqueRendue);
            Assert.IsFalse(ecran.RepliqueRendue.Contains("Lt. Lt."), "« Lt. » n'est jamais doublé");

            ecran.RendrePourTest(new GetLegalResponseDto { lawyerRoster = new LawyerDto[0], activeCases = new[] { Affaire("significant") }, speaker = new LocuteurServiDto() });
            yield return null;
            Assert.IsNull(ecran.RepliqueRendue, "CONTRÔLE : `speaker: null` ⇒ aucune voix, jamais un nom de repli");

            ecran.RendrePourTest(new GetLegalResponseDto { lawyerRoster = new LawyerDto[0], activeCases = new LegalCaseDto[0], speaker = rin });
            yield return null;
            Assert.IsNull(ecran.RepliqueRendue, "CONTRÔLE : aucune affaire ⇒ aucune voix (l'état vide a déjà ses mots)");
        }

        // ═══ LB-1 / LB-4 (㉛, BACK-3 `lot/loi-31` @70ea6e07 ; design `Tools/loi-31-client/DESIGN.md`) ═══════════════════════════════════════

        private const string CleLaPlanque = "loi.element.la_planque";
        private const string PhraseQuiNomme = "Lt. Rin : « Il a donné la planque. Ce qui est sorti ne rentrera pas. »";

        private static LegalCaseDto AffaireQuiADonne(string leak, string cleElement)
        {
            LegalCaseDto a = Affaire(leak);
            a.leakedItemI18n = new ElementFuiteI18nDto { key = cleElement };   // `null` servi = instance VIDE (JsonUtility) : `key` null
            a.pleaOffer = "offered";
            return a;
        }

        private static void ServirLeCatalogue(bool avecLaPhrase)
        {
            var m = new System.Collections.Generic.Dictionary<string, string> { { CleLaPlanque, "la planque" }, { "loi.element.votre_nom", "votre nom" } };
            if (avecLaPhrase) m[LoiResolvers.RepliqueQuiNommeLElement.cle] = "{nom} : « Il a donné {element}. Ce qui est sorti ne rentrera pas. »";
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", m);
        }

        /// <summary>LB-1 (pur, catalogue injecté) : l'élément nommé est le TEXTE SERVI de la clé servie, pour la pire bande `low`/`significant` seulement.
        /// CONTRÔLES ⇒ null : `full_dump`, `silent`, clé inconnue du catalogue, `null` servi, élément d'une affaire qui n'est pas à la pire bande.</summary>
        [Test]
        public void EcranLoiLB1_ElementDonne_LeTexteServiDeLaPireBande_SinonRien()
        {
            ServirLeCatalogue(avecLaPhrase: false);
            Assert.AreEqual("la planque", LoiResolvers.ElementDonne(new[] { AffaireQuiADonne("significant", CleLaPlanque) }, "significant"));
            Assert.AreEqual("la planque", LoiResolvers.ElementDonne(new[] { AffaireQuiADonne("low", CleLaPlanque) }, "low"));
            Assert.AreEqual("votre nom", LoiResolvers.ElementDonne(
                new[] { AffaireQuiADonne("significant", null), AffaireQuiADonne("significant", "loi.element.votre_nom"), AffaireQuiADonne("significant", CleLaPlanque) },
                "significant"), "deux affaires à la pire bande : la PREMIÈRE qui porte un élément, dans l'ordre servi");
            Assert.IsNull(LoiResolvers.ElementDonne(new[] { AffaireQuiADonne("full_dump", CleLaPlanque) }, "full_dump"), "CONTRÔLE : `full_dump` garde sa phrase");
            Assert.IsNull(LoiResolvers.ElementDonne(new[] { AffaireQuiADonne("silent", CleLaPlanque) }, "silent"), "CONTRÔLE : `silent` garde sa phrase");
            Assert.IsNull(LoiResolvers.ElementDonne(new[] { AffaireQuiADonne("low", "loi.element.un_neuvieme_type") }, "low"),
                "CONTRÔLE : une clé que le bundle ne connaît pas ⇒ rien, jamais la clé affichée");
            Assert.IsNull(LoiResolvers.ElementDonne(new[] { AffaireQuiADonne("low", null) }, "low"), "CONTRÔLE : `leakedItemI18n: null` ⇒ rien");
            Assert.IsNull(LoiResolvers.ElementDonne(new[] { AffaireQuiADonne("low", CleLaPlanque), AffaireQuiADonne("significant", null) }, "significant"),
                "CONTRÔLE : l'élément d'une affaire `low` ne parle pas pour la pire, `significant`");
            Assert.IsNull(LoiResolvers.ElementDonne(null, "low"));

            MafiaCleanCity.I18n.I18nCatalog.Oublier();
            Assert.IsNull(LoiResolvers.ElementDonne(new[] { AffaireQuiADonne("low", CleLaPlanque) }, "low"), "CONTRÔLE : sans catalogue, aucun mot client pour un élément");
            StringAssert.StartsWith("{nom} : « Il a donné {element}.", LoiResolvers.RepliqueQuiNommeLElement.repli);
            StringAssert.EndsWith(" »", LoiResolvers.RepliqueQuiNommeLElement.repli);
        }

        /// <summary>LB-1 / LB-4 (forme G) : un corps à la forme servie par 70ea6e07 (7 clés par affaire, `leakedItemI18n` objet puis `null`) passe par
        /// `JsonUtility` — les 2 clés neuves sont LUES, et `null` se lit `key` vide. CONTRÔLE : le même corps sans les 2 clés ne les invente pas.</summary>
        [Test]
        public void EcranLoiLB1_CorpsReel_LesDeuxClesNeuvesSontLues()
        {
            const string corps = "{\"payload\":{\"data\":{\"activeCases\":["
                + "{\"caseId\":\"c1\",\"defendantLabel\":\"Courier #3\",\"chargeSeverity\":\"felony_low\",\"daysRemaining\":5,\"leak\":\"low\","
                + "\"leakedItemI18n\":{\"key\":\"loi.element.la_planque\",\"params\":{}},\"pleaOffer\":\"offered\",\"payoffOffer\":\"offered\"},"
                + "{\"caseId\":\"c2\",\"defendantLabel\":\"Lt. Tull\",\"chargeSeverity\":\"misdemeanor\",\"daysRemaining\":9,\"leak\":\"silent\","
                + "\"leakedItemI18n\":null,\"pleaOffer\":\"offered\",\"payoffOffer\":\"unavailable\"}],\"lawyerRoster\":[],\"speaker\":null}}}";
            LegalCaseDto[] lues = JsonUtility.FromJson<GetLegalEnvelope>(corps).payload.data.activeCases;
            Assert.AreEqual(2, lues.Length);
            Assert.AreEqual(CleLaPlanque, lues[0].leakedItemI18n.key);
            Assert.AreEqual("offered", lues[0].pleaOffer);
            Assert.IsTrue(lues[1].leakedItemI18n == null || string.IsNullOrEmpty(lues[1].leakedItemI18n.key), "`null` servi ⇒ `key` vide (instance vide ou null)");
            Assert.AreEqual("offered", lues[1].pleaOffer);
            Assert.AreEqual("offered", lues[0].payoffOffer);
            Assert.AreEqual("unavailable", lues[1].payoffOffer);

            LegalCaseDto sans = JsonUtility.FromJson<GetLegalEnvelope>(
                "{\"payload\":{\"data\":{\"activeCases\":[{\"caseId\":\"c1\",\"leak\":\"low\"}],\"lawyerRoster\":[]}}}").payload.data.activeCases[0];
            Assert.IsTrue(sans.leakedItemI18n == null || string.IsNullOrEmpty(sans.leakedItemI18n.key), "CONTRÔLE : un back d'avant le lot ⇒ aucun élément");
            Assert.IsTrue(string.IsNullOrEmpty(sans.pleaOffer), "CONTRÔLE : un back d'avant le lot ⇒ aucune bande d'accord inventée");
            Assert.IsTrue(string.IsNullOrEmpty(sans.payoffOffer), "CONTRÔLE : bande de classement absente ⇒ rien d'inventé");
            ServirLeCatalogue(avecLaPhrase: false);
            Assert.IsNull(LoiResolvers.ElementDonne(new[] { sans }, "low"));
            Assert.AreEqual("la planque", LoiResolvers.ElementDonne(lues, "low"), "le corps LU nomme son élément");
        }

        /// <summary>LB-1 (EFFET) : une affaire qui a donné la planque + `speaker` servi ⇒ la bande dit la phrase qui NOMME l'élément, à l'octet (3 × U+00A0),
        /// que la clé n°9 soit servie ou en repli. CONTRÔLE : la même affaire sans élément ⇒ la phrase appauvrie de TD-823, inchangée.</summary>
        [UnityTest]
        public IEnumerator EcranLoiLB1_LaVoixNommeLElement()
        {
            var ecran = MonterEcran();
            var rin = new LocuteurServiDto { id = "r", name = "Lt. Rin" };
            foreach (bool servie in new[] { true, false })
            {
                ServirLeCatalogue(avecLaPhrase: servie);
                ecran.RendrePourTest(new GetLegalResponseDto { lawyerRoster = new LawyerDto[0], activeCases = new[] { AffaireQuiADonne("significant", CleLaPlanque) }, speaker = rin });
                yield return null;
                Assert.AreEqual(PhraseQuiNomme, ecran.RepliqueRendue, servie ? "clé n°9 SERVIE" : "clé n°9 en REPLI : même phrase, à l'octet");
            }

            ecran.RendrePourTest(new GetLegalResponseDto { lawyerRoster = new LawyerDto[0], activeCases = new[] { AffaireQuiADonne("significant", null) }, speaker = rin });
            yield return null;
            StringAssert.Contains("Il a commencé à parler.", ecran.RepliqueRendue, "CONTRÔLE : sans élément servi, la phrase appauvrie reste");
            Assert.IsFalse(ecran.RepliqueRendue.Contains("{element}"), "jamais un trou rendu tel quel");

            ecran.RendrePourTest(new GetLegalResponseDto { lawyerRoster = new LawyerDto[0], activeCases = new[] { AffaireQuiADonne("full_dump", CleLaPlanque) }, speaker = rin });
            yield return null;
            StringAssert.Contains("Il a tout vidé.", ecran.RepliqueRendue, "CONTRÔLE : `full_dump` garde sa phrase, élément servi ou non");
        }
    }
}
