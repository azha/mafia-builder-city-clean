using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.TestTools;
using MafiaCleanCity.Operational;
using MafiaCleanCity.CityMap;   // REUSE AuthClient (signup) — patron ㊲/㉛/㉘ OuvrirJoueurFrais
using MafiaCleanCity.Tests;     // SeederSupport.SafeCallsign
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Operational.Tests
{
    /// <summary>ecran_conflit « Le conflit » (㉙), v2 (cadres 59-64, tables 40 et addendum de l'atelier).
    ///
    /// COUVERT :
    ///  · le montage structurel (CanvasRenderer, MaskableGraphic) ;
    ///  · UN parcours réel (P1 — signup frais → `Charger()` : `engagements` vide, aucun gros bras) ;
    ///  · la forme G des DTO et les gardes de VALEUR (L1 : corps fabriqués à la forme du back, désérialisés comme le client) ;
    ///  · les états pilotés par la donnée (E, via `RendrePourTest`) : table des familles, en cours, rentré, panneau d'envoi,
    ///    choix par les vrais boutons, refus du POST, reprise réseau à clé constante ;
    ///  · les résolveurs et la couverture de leurs domaines (R).
    /// NON COUVERT : un envoi RÉUSSI de bout en bout — aucun compte sondé n'a de gros bras (P1).</summary>
    [Category("EcranConflit")]
    public class ConflitScreenPlayModeTests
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
            GameObject reste = GameObject.Find("ConflitRoot");
            while (reste != null) { Object.DestroyImmediate(reste); reste = GameObject.Find("ConflitRoot"); }
            if (hostGo != null) Object.Destroy(hostGo);
            hostGo = null;
        }

        /// <summary>La racine RÉELLE de l'écran n'est PAS `hostGo` : hors shell, le contrôleur
        /// découvre un Canvas et bâtit dessous (patron ㊲/㉛/㉘, ligne pour ligne). Chercher
        /// `hostGo.GetComponentsInChildren` rendrait ZÉRO en silence.</summary>
        private GameObject RacineEcran()
        {
            GameObject r = GameObject.Find("ConflitRoot");
            Assert.IsNotNull(r, "ConflitRoot introuvable : le contrôleur n'a pas construit sa " +
                                "mise en page (ni sous mountParent, ni sous un Canvas découvert)");
            return r;
        }

        private ConflitScreenController MonterEcran()
        {
            hostGo = new GameObject("ConflitScreen", typeof(RectTransform));
            var ecran = hostGo.AddComponent<ConflitScreenController>();
            return ecran;
        }

        // ═══ 1. GARDE STRUCTURELLE — ne lit aucun pixel, ne dépend d'aucune résolution ═══════

        /// <summary>⛔ TOUT `Graphic` PORTE SON `CanvasRenderer`, et TOUT Graphic sous ce fond
        /// est `MaskableGraphic` — patron ㊲/㉛/㉘, garde structurelle AVANT toute garde de valeur
        /// (c'est celle qui a fermé la classe "occlusion par fratrie" en 12 lignes là où 4 tours
        /// de gardes pixel n'y voyaient rien).
        ///
        /// Plancher à 2 (patron ㉛/㉘) : `BuildLayout()` construit, SANS aucune donnée
        /// (`MonterEcran()` seul, avant que `Charger()` n'ait eu le temps de compléter ses deux
        /// appels réseau), le fond (1) + le titre (1) + le sous-titre (1) — au moins 3,
        /// TOUJOURS, même à vide.</summary>
        [UnityTest]
        public IEnumerator EcranConflitS1_ToutGraphic_PorteSonCanvasRenderer()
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

        /// <summary>L6 — GARDE STRUCTURELLE DU DÉFILEMENT (l'historique grandit sans borne : le débordement est CERTAIN, pas
        /// à attendre d'une capture). Tout le contenu de ㉙ est sous le `content` d'un `ScrollRect` vertical dont la fenêtre
        /// (`viewport`) porte un `RectMask2D` ; tout `Graphic` sous la fenêtre est un `MaskableGraphic` MASQUABLE (sinon il
        /// dessinerait par-dessus le dock). Seul le fond de `ConflitRoot` est hors de la fenêtre.</summary>
        [UnityTest]
        public IEnumerator EcranConflitS2_LeContenuDefileSousUnMasque()
        {
            var ecran = MonterEcran();
            ecran.RendrePourTest(new GetLieutenantsResponseDto { lieutenants = new[] { Lieutenant("MUSCLE") } },
                new GetEngagementsResponseDto { engagements = new[] { Envoi("p1", "coil", "La Coil", "scheduled", "", "", "medium") } });
            yield return null;

            Transform racine = RacineEcran().transform;
            ScrollRect sr = racine.GetComponentInChildren<ScrollRect>(true);
            Assert.IsTrue(sr != null, "aucun ScrollRect sous ConflitRoot");
            Assert.IsTrue(sr.vertical && !sr.horizontal, "défilement vertical seulement");
            Assert.IsTrue(sr.viewport != null && sr.content != null, "fenêtre et contenu posés");
            Assert.IsTrue(sr.viewport.TryGetComponent<RectMask2D>(out _), "la fenêtre coupe ce qui dépasse (RectMask2D)");
            Assert.IsTrue(sr.content.IsChildOf(sr.viewport), "le contenu est DANS la fenêtre");

            foreach (string section in new[] { "Titre", "SousTitre", "Rentre", "EnCours", "Coup", "Table", "Erreur" })
            {
                Transform t = sr.content.Find(section);
                Assert.IsTrue(t != null, $"la section {section} n'est pas sous le contenu qui défile");
            }
            // Le DÉCOR DE SCÈNE (CLIENT-2, 08/10) remplace la SceneHaute et la matière : il est EXEMPTÉ de la règle « dans la
            // fenêtre » (il est DESSOUS), et l'effet se garde par l'ordre de fratrie — frère AVANT la fenêtre, donc dessiné sous elle.
            Transform decor = racine.Find("Decor");
            Assert.IsTrue(decor != null, "le décor de scène est posé sous ConflitRoot");
            Assert.Less(decor.GetSiblingIndex(), sr.viewport.GetSiblingIndex(), "le décor est un frère AVANT la fenêtre : dessiné SOUS elle");
            Assert.IsTrue(racine.Find("SceneHaute") == null, "plus de silhouettes procédurales : la scène est celle du décor");
            // Le PIED est ÉPINGLÉ (f2 22/12) : frère de la fenêtre, jamais dessus — la fenêtre s'arrête à son bord haut.
            Transform pied = racine.Find("Pied");
            Assert.IsTrue(pied != null, "le pied est épinglé sous ConflitRoot, hors du défilement");
            var horsFenetre = new List<string>();
            var nonMasquables = new List<string>();
            foreach (Graphic g in racine.GetComponentsInChildren<Graphic>(true))
            {
                if (g.transform == racine) continue;   // un fond plein écran éventuel
                if (!g.transform.IsChildOf(sr.viewport) && !g.transform.IsChildOf(decor) && !g.transform.IsChildOf(pied)) horsFenetre.Add(g.name);
                else if (!(g is MaskableGraphic mg) || !mg.maskable) nonMasquables.Add(g.name);
            }
            Assert.IsEmpty(horsFenetre, "des Graphic hors de la fenêtre dessineraient par-dessus le chrome : " + string.Join(", ", horsFenetre));
            Assert.IsEmpty(nonMasquables, "des Graphic que le masque ne coupe pas : " + string.Join(", ", nonMasquables));
        }

        /// <summary>L6 — un historique LONG fabriqué (40 envois rentrés, 3 partis) : le contenu dépasse la fenêtre, et le
        /// défilement l'atteint (défilé jusqu'au bout, le bouton d'envoi est dans la fenêtre). Rien n'est coupé à la source :
        /// chaque rentré a sa ligne.</summary>
        [UnityTest]
        public IEnumerator EcranConflitE12_UnHistoriqueLong_DepasseLaFenetre_EtSeDefile()
        {
            var ecran = MonterEcran();
            var envois = new List<EngagementDto>();
            for (int i = 0; i < 3; i++) envois.Add(Envoi("p" + i, "tarcum", "Tarcum", "scheduled", "", "", "medium"));
            for (int i = 0; i < 40; i++) envois.Add(Envoi("r" + i, i % 2 == 0 ? "coil" : "saltline", i % 2 == 0 ? "La Coil" : "Saltline",
                "resolved", "hold", "low", "medium"));
            ecran.RendrePourTest(new GetLieutenantsResponseDto { lieutenants = new[] { Lieutenant("MUSCLE") } },
                new GetEngagementsResponseDto { engagements = envois.ToArray() });
            yield return null;
            yield return null;
            Canvas.ForceUpdateCanvases();

            ScrollRect sr = RacineEcran().GetComponentInChildren<ScrollRect>(true);
            float fenetre = sr.viewport.rect.height, contenu = sr.content.rect.height;
            Assert.Greater(fenetre, 0f, "fenêtre de hauteur nulle : la mesure ne vaudrait rien");
            Assert.Greater(contenu, fenetre * 1.5f, $"40 rentrés doivent dépasser la fenêtre (contenu {contenu}, fenêtre {fenetre})");
            Assert.AreEqual(40, CompterNoms(sr.content, "DejaRentre_"), "chaque rentré a sa ligne : rien n'est coupé à la source");

            // SANS défiler (à l'arrivée) : le geste est à l'écran, sous la fenêtre et au-dessus du dock.
            Transform bouton = RacineEcran().transform.Find("Pied/LEnvoyerCeSoir");
            Assert.IsTrue(bouton != null, "le bouton d'envoi existe");
            Vector3[] coins = new Vector3[4], fen = new Vector3[4], ecranCoins = new Vector3[4];
            ((RectTransform)bouton).GetWorldCorners(coins);
            sr.viewport.GetWorldCorners(fen);
            ((RectTransform)RacineEcran().transform).GetWorldCorners(ecranCoins);
            Assert.Greater(coins[1].y - coins[0].y, 0f, "bouton de hauteur nulle : la mesure ne vaudrait rien");
            Assert.GreaterOrEqual(coins[0].y, ecranCoins[0].y - 1f, "le bouton est dans l'écran à l'arrivée");
            Assert.LessOrEqual(coins[1].y, fen[0].y + 1f, "la fenêtre défilante s'arrête au-dessus du geste : rien ne passe dessous");
        }

        private static int CompterNoms(Transform racine, string prefixe)
        {
            int n = 0;
            foreach (Transform t in racine.GetComponentsInChildren<Transform>(true)) if (t.name.StartsWith(prefixe)) n++;
            return n;
        }

        // ═══ 2. LA CAPTURE HORS SHELL A ÉTÉ RETIRÉE — mesurée VIDE, et sa garde la certifiait ═
        //
        // ⛔⛔ Ce que le gabarit posait ici photographiait un écran NON MONTÉ et NON CHARGÉ :
        // `MonterEcran()` fait un `AddComponent` nu — pas de shell, pas de `SetMountParent`, pas
        // de jeton, pas d'appel à `Charger()` — puis la capture partait UNE frame plus tard.
        // Mesuré le 2026-09-03 sur les PNG produits par le même gabarit sur les écrans voisins, en
        // comptant les teintes distinctes quantifiées à 5 bits par canal :
        //     ecran_appro_1080x1920.png                 →   2 teintes
        //     ecran_appro_1080x2400.png                 →   2 teintes
        //     planche_la_chaine_d_appro_1080x2400.png   → 563 teintes   (sous le chrome réel)
        //     planche_la_distribution_1080x2400.png     → 573 teintes   (sous le chrome réel)
        // Deux teintes, c'est un fond et un titre. Les trois autres écrans du chantier l'ont déjà
        // retiré (㉚, ㉘, ㉛) plutôt que de commiter l'image.
        //
        // ★ ET LA GARDE ANTI-VACUITÉ DU GABARIT CERTIFIAIT CE VIDE. Elle assertait
        // `horsFond > 0` — « l'image n'est pas parfaitement uniforme » — avec un plancher que son
        // propre commentaire déclarait « volontairement bas, à durcir une fois BuildLayout()
        // rempli ». Un écran qui rend son fond ET son titre la satisfait. *Une garde qui mesure la
        // mauvaise propriété est pire que pas de garde : elle certifie le défaut.* Et le
        // durcissement différé n'est jamais venu — un différé sans détecteur n'est pas un différé,
        // c'est un trou.
        //
        // ⇒ La capture de cet écran, si elle est un jour requise, doit être prise SOUS LE CHROME
        // RÉEL (patron `PlancheChantierCCapturePlayModeTests` des écrans voisins), monté par le
        // shell, chargement abouti, rect du locataire mesuré — pas l'encre de toute l'image.
        // Hors du régime de la semaine (pas de capture, pas de revue, pas de gate).

        // ═══ Fixture parcours : un joueur à soi, patron ㊲/㉛/㉘ `OuvrirJoueurFrais` ═══════════════

        private static string BaseUrl => MafiaCleanCity.AdresseDuBack.Url;   // la source du shell (garde de classe, 26/09)
        private static int callsignSeq;
        private string token;

        private IEnumerator OuvrirJoueurFrais()
        {
            var auth = new AuthClient { BaseUrl = BaseUrl };
            string callsign = SeederSupport.SafeCallsign("conflit", ref callsignSeq);
            string err = null;
            token = null;
            yield return auth.SignUp(callsign, "screen-conflit-pw", t => token = t, e => err = e);
            Assert.IsNull(err, $"signup a échoué : {err}");
            Assert.IsNotNull(token, "signup n'a pas rendu de jeton");
            // ⛔ FERMÉE ICI, PAS EN FIN DE TEST — patron ㉛/㉘ `OuvrirJoueurFrais` : signup/signin
            // ouvrent une `gameplay_session` dont d'autres tests de la même suite PlayMode
            // (sérielle, un seul processus) pourraient hériter le régime.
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
        // signup → `Charger()` (les deux GET, `session/open` du shell n'étant pas requis par ces
        // routes — mesuré : `GET /v1/lieutenants`/`GET /v1/me/engagements` répondent au seul
        // Bearer du signup). C'est le SEUL test qui ferme les six formes de chaîne morte pour cet
        // écran : un vert ici prouve qu'un joueur qui vient de naître peut atteindre l'écran ET
        // que « le cas réel » du brief (zéro lieutenant MUSCLE) est bien ce que l'écran rend.
        [UnityTest]
        public IEnumerator EcranConflitP1_ParcoursJoueurFrais_AucunMuscleEtVendettaVide()
        {
            yield return OuvrirJoueurFrais();

            var ecran = MonterEcran();
            ecran.SetToken(token);
            yield return ecran.Charger();

            Assert.IsNull(ecran.DerniereErreur, $"Charger() a levé une erreur : {ecran.DerniereErreur}");
            Assert.IsNotNull(ecran.DernierChargementLieutenants, "GET /v1/lieutenants n'a rien rendu");
            Assert.IsNotNull(ecran.DernierChargementLieutenants.lieutenants, "clé absente : lieutenants");
            Assert.Greater(ecran.DernierChargementLieutenants.lieutenants.Length, 0,
                "un signup frais n'a désormais AUCUN lieutenant — RE-MESURER, cette note est " +
                "PÉRIMÉE et doit être réécrite, pas ignorée (le kit de départ mesuré le " +
                "2026-09-03 en donne 2, tous COOK)");

            // ⛔⛔ LA PRÉMISSE CENTRALE DU LOT, RÉ-EXERCÉE EN DIRECT — pas supposée.
            Assert.AreEqual(0, ecran.MuscleLieutenants.Count,
                "un signup frais a désormais un lieutenant MUSCLE — RE-MESURER : cette note est " +
                "PÉRIMÉE et le geste d'envoi devient possible, ce n'est plus « le cas réel » du brief");

            Assert.IsNotNull(ecran.DernierChargementEngagements, "GET /v1/me/engagements n'a rien rendu");
            Assert.IsNotNull(ecran.DernierChargementEngagements.engagements, "clé absente : engagements");
            Assert.AreEqual(0, ecran.DernierChargementEngagements.engagements.Length,
                "un signup frais a désormais des engagements — RE-MESURER, cette note est PÉRIMÉE");

            CollectionAssert.Contains(ecran.RenderedTexts,
                ValeurAttendue.De("conflit", "bloc", "Aucun de vos lieutenants n’est du genre Gros bras."),
                "le message d'impossibilité (« le cœur de ce lot ») n'est pas rendu alors qu'aucun " +
                "MUSCLE n'existe");
            // Bundle RÉEL : la valeur SERVIE de la clé l'emporte sur le repli (v3 de la table 40, df041316, tant que le back sert la v2).
            // On vérifie que l'écran rend la ligne DE LA CLÉ, quelle que soit la version servie.
            string attendu = MafiaCleanCity.I18n.Libelle.Gabarit("conflit.bloc.on_ne_les_a_pas_croises", "on n’a jamais croisé leur route");
            CollectionAssert.Contains(ecran.RenderedTexts, attendu,
                "aucun envoi rentré : la ligne de conflit.bloc.on_ne_les_a_pas_croises doit être rendue");
        }

        // ═══ E — États pilotés par la donnée (RendrePourTest, patron ㊲/㉛/㉘ §5) ═════════════════
        //
        // ⛔ Ne prouvent jamais que le back émet ces corps — seulement ce que l'écran EN FAIT.
        // La preuve du corps RÉEL (« zéro MUSCLE ») est P1 ci-dessus.

        private static LieutenantRowDto Lieutenant(string archetype, string tenure = "FRESH", string nom = "Lt. Test") =>
            new LieutenantRowDto
            {
                lieutenant_id = "00000000-0000-4000-8000-000000000000",
                name = nom,
                archetype = archetype,
                op_state_band = "IDLE",
                rule_count_band = "NONE",
                tenure_bucket = tenure,
            };

        [UnityTest]
        public IEnumerator EcranConflitE1_AucunGrosBras_LesPhrasesServies_RienAChoisir()
        {
            var ecran = MonterEcran();
            ecran.RendrePourTest(
                new GetLieutenantsResponseDto { lieutenants = new[] { Lieutenant("COOK"), Lieutenant("LOGISTICS") } },
                new GetEngagementsResponseDto { engagements = new EngagementDto[0] });
            yield return null;

            Assert.AreEqual(0, ecran.MuscleLieutenants.Count);
            CollectionAssert.Contains(ecran.RenderedTexts, MafiaCleanCity.Tests.ValeurAttendue.Cle("plus.entree.le_conflit", "Le conflit"));   // le titre est le mot du menu (nommer-pareil §5, ㉙)
            CollectionAssert.Contains(ecran.RenderedTexts, ValeurAttendue.De("conflit", "bloc", "Aucun de vos lieutenants n’est du genre Gros bras."));
            Assert.IsNull(GameObject.Find("LEnvoyerCeSoir"), "sans gros bras, aucun bouton d'envoi");
            // `TryGetComponent`, pas `GetComponent == null` sous NUnit : dans l'éditeur, un composant absent rend un « faux null ».
            Assert.IsFalse(RacineEcran().transform.Find("Corps/Contenu/Table/Famille_coil").TryGetComponent<Button>(out _),
                "sans gros bras, la famille ne se choisit pas");
            CollectionAssert.DoesNotContain(ecran.RenderedTexts,
                MafiaCleanCity.Tests.ValeurAttendue.Cle("conflit.bloc.dites_moi_qui_j_envoie_et_sur_quoi_je_pars_ce_soir_on_saura_demain", "\u00AB\u00A0Dites-moi seulement chez qui. J\u2019y vais, on saura demain.\u00A0\u00BB"),
                "la réplique n'apparaît QUE s'il y a un gros bras");
        }

        [UnityTest]
        public IEnumerator EcranConflitE2_GrosBras_LePanneauDEnvoi_RienDePreselectionne_BoutonInactif()
        {
            var ecran = MonterEcran();
            ecran.RendrePourTest(
                new GetLieutenantsResponseDto
                {
                    lieutenants = new[] { Lieutenant("COOK"), Lieutenant("MUSCLE", "SEASONED", "Lt. Vasca") },
                },
                new GetEngagementsResponseDto { engagements = new EngagementDto[0] });
            yield return null;

            Assert.AreEqual(1, ecran.MuscleLieutenants.Count);
            CollectionAssert.Contains(ecran.RenderedTexts, "Lt. Vasca");
            // Résolveur PARTAGÉ `FamilleLabels` : MUSCLE → « Gros bras », SEASONED → « Du métier » (atelier 28).
            CollectionAssert.Contains(ecran.RenderedTexts, "Gros bras · Du métier");
            CollectionAssert.Contains(ecran.RenderedTexts,
                "On choisit une famille, on choisit qui y envoyer. On saura demain.");   // 40 v3, sous SA clé (restauration 24/09)
            foreach (string mot in new[] { "leurs gros bras", "leur argent", "leurs informateurs", "leurs installations", "leur tête" })
                CollectionAssert.Contains(ecran.RenderedTexts, mot, "les 5 axes, mots de la table 40");
            CollectionAssert.Contains(ecran.RenderedTexts,
                MafiaCleanCity.Tests.ValeurAttendue.Cle("conflit.bloc.dites_moi_qui_j_envoie_et_sur_quoi_je_pars_ce_soir_on_saura_demain", "\u00AB\u00A0Dites-moi seulement chez qui. J\u2019y vais, on saura demain.\u00A0\u00BB"),
                "la réplique SANS orateur (arbitrage 5 du 23/09)");
            foreach (string t in ecran.RenderedTexts)
                StringAssert.DoesNotContain("Lt. Vasca :", t, "aucun orateur composé devant la réplique");
            CollectionAssert.Contains(ecran.RenderedTexts, MafiaCleanCity.Tests.ValeurAttendue.Cle("conflit.bloc.l_envoyer_ce_soir", "L\u2019envoyer"));   // table 80
            CollectionAssert.Contains(ecran.RenderedTexts, "pas de rappel possible");   // 40 v3
            CollectionAssert.DoesNotContain(ecran.RenderedTexts,
                "Vous avez l'homme. Personne pour lui dire où frapper — on ne sait pas encore où ils sont.",
                "phrase devenue FAUSSE (les axes existent) : retirée");

            Assert.IsNull(ecran.ChoixFamille, "aucune famille présélectionnée");
            Assert.IsNull(ecran.ChoixLieutenant, "aucun homme présélectionné, même s'il est seul");
            Assert.IsNull(ecran.ChoixAxe, "aucun axe présélectionné");
            Assert.IsFalse(ecran.EnvoiPossible);
            Assert.IsFalse(GameObject.Find("LEnvoyerCeSoir").GetComponent<Button>().interactable, "inactif tant que rien n'est choisi");
            CollectionAssert.DoesNotContain(ecran.RenderedTexts, MafiaCleanCity.Tests.ValeurAttendue.Cle("conflit.bloc.ce_soir", "En cours"), "aucune famille marquée");   // table 80 : le marqueur réécrit
        }

        [UnityTest]
        public IEnumerator EcranConflitE9_LesTroisChoix_LaPhraseDEnvoi_EtLeBoutonActif()
        {
            var ecran = MonterEcran();
            ecran.RendrePourTest(
                new GetLieutenantsResponseDto { lieutenants = new[] { Lieutenant("MUSCLE", "FRESH", "Lt. Kest"), Lieutenant("COOK") } },
                new GetEngagementsResponseDto
                {
                    engagements = new[] { Envoi("r1", "tarcum", "Tarcum", "resolved", "breakthrough", "high", "medium") },
                });
            yield return null;

            // Par les VRAIS boutons (le geste du joueur), pas seulement les crochets.
            RacineEcran().transform.Find("Corps/Contenu/Table/Famille_tarcum").GetComponent<Button>().onClick.Invoke();
            yield return null;
            Assert.AreEqual("tarcum", ecran.ChoixFamille);
            Assert.AreEqual(MafiaCleanCity.Tests.ValeurAttendue.Cle("conflit.bloc.ce_soir", "En cours"), TexteSous("Famille_tarcum", "CeSoir"), "la famille choisie porte le marqueur (table 80 : « En cours »)");
            Assert.AreEqual(4, CompterNoms(RacineEcran().transform, "Ecu"), "un écusson par famille, jamais un cinquième");
            Assert.IsNotNull(RacineEcran().transform.Find("Corps/Contenu/Table/Famille_tarcum/BordChoisi"),
                "la ligne visée porte le filet chaud de la maquette");
            // BRANCHÉ le 26/09 (les clés sont servies à bfd194bc) : l'écusson porte la VALEUR servie de son initiale, repli vide.
            foreach (string cle in ConflitResolvers.DomaineFamilles)
                Assert.AreEqual(ValeurAttendue.Cle(ConflitResolvers.CleInitiale(cle), ""), TexteSous("Famille_" + cle, "Initiale"),
                    $"l'écusson de {cle} porte la valeur servie de {ConflitResolvers.CleInitiale(cle)} (vide si non servie) — aucune lettre inventée");
            Assert.IsFalse(ecran.EnvoiPossible, "famille seule : pas encore");

            GameObject.Find("Homme_00000000-0000-4000-8000-000000000000").GetComponent<Button>().onClick.Invoke();
            yield return null;
            Assert.AreEqual("00000000-0000-4000-8000-000000000000", ecran.ChoixLieutenant);
            Assert.IsFalse(ecran.EnvoiPossible, "famille et homme : pas encore — l'axe est OBLIGATOIRE");

            GameObject.Find("Axe_finance").GetComponent<Button>().onClick.Invoke();
            yield return null;
            Assert.AreEqual("finance", ecran.ChoixAxe);
            Assert.IsTrue(ecran.EnvoiPossible);
            Assert.IsTrue(GameObject.Find("LEnvoyerCeSoir").GetComponent<Button>().interactable);
            CollectionAssert.Contains(ecran.RenderedTexts, "On envoie Lt. Kest chez Tarcum, sur leur argent.");
            Assert.IsNull(TexteSous("Prise", "Libelle"), "« Ce qu’on prend si ça marche » : une note de la table 40, pas un libellé (retiré 24/09)");
            StringAssert.Contains("<color=#8c2f36>", GameObject.Find("PhraseDEnvoi").GetComponent<TextMeshProUGUI>().text,
                "la famille porte l'accent rouge dans la phrase héros");
            StringAssert.Contains("<b>Lt. Kest</b>", GameObject.Find("PhraseDEnvoi").GetComponent<TextMeshProUGUI>().text, "l'homme en gras");
            StringAssert.Contains("<b>leur argent</b>", GameObject.Find("PhraseDEnvoi").GetComponent<TextMeshProUGUI>().text, "l'axe en gras");
            Assert.IsNull(GameObject.Find("Homme_00000000-0000-4000-8000-000000000000"),
                "une fois l'ordre composé, le cadre nominal montre le plan, pas le formulaire qui l'a produit");
            CollectionAssert.Contains(ecran.RenderedTexts, "La dernière fois là-bas\u00A0: une percée, et la ville a chauffé pas mal.",
                "la phrase de l'atelier (addendum à la 40, 24897b48), l'issue en forme de milieu de phrase");

            // Un non-gros-bras n'est pas choisissable, même par le crochet.
            ecran.ChoisirLieutenant("id-inconnu");
            Assert.AreEqual("00000000-0000-4000-8000-000000000000", ecran.ChoixLieutenant);
            ecran.ChoisirAxe("logistique");
            Assert.AreEqual("finance", ecran.ChoixAxe, "un axe hors des 5 est ignoré");
        }

        /// <summary>TD-2600 — un double appui sur « L’envoyer » ne part qu'une fois, et le verrou se relâche sur la panne. L'envoi
        /// vise un port local fermé : un vrai échec réseau, aucune écriture au back.</summary>
        [UnityTest]
        public IEnumerator EcranConflitE13_DoubleAppuiSurLEnvoyer_UnSeulEnvoi_EtLeVerrouSeRelache()
        {
            var ecran = MonterEcran();
            ecran.BaseUrl = "http://127.0.0.1:1";
            ecran.RendrePourTest(
                new GetLieutenantsResponseDto { lieutenants = new[] { Lieutenant("MUSCLE", "FRESH", "Lt. Kest") } },
                new GetEngagementsResponseDto { engagements = new EngagementDto[0] });
            yield return null;
            ecran.ChoisirFamille("tarcum"); ecran.ChoisirAxe("finance");
            ecran.ChoisirLieutenant("00000000-0000-4000-8000-000000000000");
            yield return null;

            Button envoyer = GameObject.Find("LEnvoyerCeSoir").GetComponent<Button>();
            envoyer.onClick.Invoke();
            string premiere = ecran.DerniereCleDIdempotence;
            Assert.IsNotNull(premiere, "le premier appui part");
            envoyer.onClick.Invoke();
            Assert.AreEqual(premiere, ecran.DerniereCleDIdempotence, "le second appui, envoi en vol, n'émet rien (sinon : une clé neuve)");

            yield return AttendreLeRefusReseau(ecran);

            // Un AUTRE corps : la clé en suspens n'est pas réémise, une clé neuve prouve que l'appui est repris.
            ecran.ChoisirAxe("intel");
            yield return null;
            GameObject.Find("LEnvoyerCeSoir").GetComponent<Button>().onClick.Invoke();
            Assert.AreNotEqual(premiere, ecran.DerniereCleDIdempotence, "après la panne, le verrou est relâché");
            yield return AttendreLeRefusReseau(ecran);
        }

        private static IEnumerator AttendreLeRefusReseau(ConflitScreenController ecran)
        {
            float limite = Time.realtimeSinceStartup + 20f;
            while (ecran.DerniereClasseDeRefus == null && Time.realtimeSinceStartup < limite) yield return null;
            Assert.AreEqual("reseau", ecran.DerniereClasseDeRefus);
        }

        [UnityTest]
        public IEnumerator EcranConflitE10_EnEnvoyerUnAutre_EtYRetourner_RemettentLesChoixAZero()
        {
            var ecran = MonterEcran();
            ecran.RendrePourTest(
                new GetLieutenantsResponseDto { lieutenants = new[] { Lieutenant("MUSCLE", "FRESH", "Lt. Kest") } },
                new GetEngagementsResponseDto
                {
                    engagements = new[]
                    {
                        Envoi("p1", "coil", "La Coil", "scheduled", "", "", "medium"),
                        Envoi("r1", "tarcum", "Tarcum", "resolved", "contested", "low", "medium"),
                    },
                });
            yield return null;
            ecran.ChoisirFamille("saltline"); ecran.ChoisirAxe("intel");
            ecran.ChoisirLieutenant("00000000-0000-4000-8000-000000000000");
            yield return null;

            Assert.AreEqual("autre famille, autre cible", TexteSous("EnEnvoyerUnAutre", "Precision"));
            Assert.AreEqual("Envoyer quelqu’un d’autre", TexteSous("EnEnvoyerUnAutre", "Libelle"));
            GameObject.Find("EnEnvoyerUnAutre").GetComponent<Button>().onClick.Invoke();
            yield return null;
            Assert.IsNull(ecran.ChoixFamille); Assert.IsNull(ecran.ChoixAxe); Assert.IsNull(ecran.ChoixLieutenant);

            CollectionAssert.Contains(ecran.RenderedTexts, "« Voilà ce que ça a donné. À vous de dire si on y retourne. »");
            Assert.AreEqual("même famille, autre cible", TexteSous("YRetourner", "Precision"));
            ecran.ChoisirAxe("muscle");
            GameObject.Find("YRetourner").GetComponent<Button>().onClick.Invoke();
            yield return null;
            Assert.AreEqual("tarcum", ecran.ChoixFamille, "« même famille » : celle du dernier rentré");
            Assert.IsNull(ecran.ChoixAxe, "« autre cible » : l'axe repart de zéro");
        }

        [UnityTest]
        public IEnumerator EcranConflitE3_LesRentresSeulsSeComptent_ParFamille_ZeroDitOnNeLesAPasCroises()
        {
            var ecran = MonterEcran();
            ecran.RendrePourTest(
                new GetLieutenantsResponseDto { lieutenants = new LieutenantRowDto[0] },
                new GetEngagementsResponseDto
                {
                    engagements = new[]
                    {
                        Envoi("e1", "tarcum", "Tarcum", "resolved", "advance", "low", "medium"),
                        Envoi("e2", "tarcum", "Tarcum", "resolved", "hold", "medium", "medium"),
                        Envoi("e3", "tarcum", "Tarcum", "scheduled", "", "", "medium"),
                        Envoi("e4", "coil", "La Coil", "resolved", "hold", "high", "medium"),
                        Envoi("e5", "iron_throat", "Gorge-de-Fer", "scheduled", "", "", "medium"),
                        Envoi("e6", "une_5e_famille_jamais_annoncee", "unknown_une_5e_famille_jamais_annoncee",
                              "resolved", "contested", "medium", "medium"),
                    },
                });
            yield return null;

            Assert.AreEqual("2 fois", TexteDe(ecran, "Famille_tarcum", "Fois"),
                "tarcum : 2 envois RENTRÉS ; le 3ᵉ, parti, n'y est pas encore allé (arbitrage du 23/09)");
            Assert.AreEqual("on leur a rendu visite", TexteDe(ecran, "Famille_tarcum", "Visites"));
            Assert.AreEqual("1 fois", TexteDe(ecran, "Famille_coil", "Fois"), "`one {# fois}` de l'ICU");
            Assert.IsNull(TexteDe(ecran, "Famille_iron_throat", "Fois"),
                "iron_throat : un seul envoi, PARTI ⇒ 0 rentré ⇒ pas de compte (arbitrage 2 du 23/09)");
            Assert.AreEqual("on n’a jamais croisé leur route", TexteDe(ecran, "Famille_iron_throat", "Visites"));
            Assert.AreEqual("on n’a jamais croisé leur route", TexteDe(ecran, "Famille_saltline", "Visites"));
            CollectionAssert.DoesNotContain(ecran.RenderedTexts, "jamais", "à 0, pas de doublon « jamais » + « on n’a jamais croisé leur route »");
            foreach (string t in ecran.RenderedTexts)
                StringAssert.DoesNotContain("une_5e_famille", t, "une famille hors domaine ne s'affiche nulle part, ni sa sentinelle");
            Assert.AreEqual("la ferraille, à Spine", TexteDe(ecran, "Famille_coil", "SousTitre"),
                "sous-titre de la maquette ratifiée, clé servie (balayage 34)");
        }

        [UnityTest]
        public IEnumerator EcranConflitE4_CompteIndisponible_AucuneLigneDeCompte()
        {
            var ecran = MonterEcran();
            ecran.RendrePourTest(new GetLieutenantsResponseDto { lieutenants = new LieutenantRowDto[0] }, null);
            yield return null;

            CollectionAssert.Contains(ecran.RenderedTexts, ValeurAttendue.De("conflit", "bloc", "Le compte des envois précédents n’a pas répondu."));
            foreach (string cle in ConflitResolvers.DomaineFamilles)
            {
                Assert.IsNull(TexteDe(ecran, "Famille_" + cle, "Visites"), cle + " : un compte à zéro mentirait quand la route n'a pas répondu");
                Assert.IsNull(TexteDe(ecran, "Famille_" + cle, "Fois"));
            }
            CollectionAssert.DoesNotContain(ecran.RenderedTexts, "compte indisponible", "l'ancien littéral hors Libelle est retiré");
        }

        // ═══ L3 — cadres 62 (en cours) et 63 (rentré) ══════════════════════════════════════════

        private static EngagementDto AvecLieutenant(EngagementDto e, string nom)
        {
            e.lieutenant = nom == null ? null : new EngagementLieutenantDto { id = "lt-" + e.engagement_id, name = nom };
            return e;
        }

        [UnityTest]
        public IEnumerator EcranConflitE5_EnCoursEtRentre_LesMotsDeLaTable40_SansNomQuandLeLieutenantManque()
        {
            var ecran = MonterEcran();
            ecran.RendrePourTest(
                new GetLieutenantsResponseDto { lieutenants = new LieutenantRowDto[0] },
                new GetEngagementsResponseDto
                {
                    engagements = new[]   // servie du plus récent au plus ancien
                    {
                        AvecLieutenant(Envoi("p1", "tarcum", "Tarcum", "scheduled", "", "", "medium"), "Lt. Voss"),
                        AvecLieutenant(Envoi("p2", "iron_throat", "Gorge-de-Fer", "scheduled", "", "", "medium"), null),
                        AvecLieutenant(Envoi("r1", "coil", "La Coil", "resolved", "hold", "high", "medium"), null),
                        AvecLieutenant(Envoi("r0", "coil", "La Coil", "resolved", "breakthrough", "low", "medium"), "Lt. Dorne"),
                    },
                });
            yield return null;

            // Cadre 62
            CollectionAssert.Contains(ecran.RenderedTexts, "Ce qui est en cours");
            CollectionAssert.Contains(ecran.RenderedTexts, "Ce qu’on a envoyé et qui n’est pas encore rentré.");
            CollectionAssert.Contains(ecran.RenderedTexts, "En route, pas encore de retour");
            Assert.AreEqual("Lt. Voss", TexteSous("Parti_p1", "Lieutenant"));
            Assert.AreEqual("en route vers Tarcum", TexteSous("Parti_p1", "Lieu"), "le nom SERVI de la famille, dans le gabarit");
            Assert.IsNotNull(GameObject.Find("Parti_p1").transform.Find("Avatar/Buste"),
                "un lieutenant servi porte le petit portrait de la maquette");
            Assert.AreEqual(TMPro.FontStyles.Normal, TexteComposantSous("Parti_p1", "Lieu").fontStyle,
                "le lieu est droit dans `.env .q i` malgré le nom historique de la balise CSS");
            Assert.AreEqual("plus de rappel possible", TexteSous("Parti_p1", "Droite"));
            Assert.IsNull(TexteSous("Parti_p2", "Lieutenant"), "lieutenant null (disparu) : la ligne s'affiche SANS nom, sans repli");
            Assert.IsNull(GameObject.Find("Parti_p2").transform.Find("Avatar"),
                "lieutenant absent : aucun portrait inventé");
            Assert.AreEqual("en route vers Gorge-de-Fer", TexteSous("Parti_p2", "Lieu"));
            CollectionAssert.Contains(ecran.RenderedTexts, "Déjà de retour");
            Assert.AreEqual("était chez La Coil", TexteSous("DejaRentre_r1", "Lieu"));
            Assert.AreEqual("Rien obtenu", TexteSous("DejaRentre_r1", "Droite"));
            Assert.AreEqual("Percée", TexteSous("DejaRentre_r0", "Droite"));
            CollectionAssert.Contains(ecran.RenderedTexts, "2 personnes dehors. On ne les rappelle pas — on saura demain matin.",
                "D15 : le nombre vient de la liste (2 partis)");

            // Cadre 63 : le DERNIER rentré (r1, premier `resolved` de la liste)
            CollectionAssert.Contains(ecran.RenderedTexts, "Ce qui est rentré");
            CollectionAssert.Contains(ecran.RenderedTexts, "Ce que chaque envoi a rapporté, et ce que ça nous a coûté.");
            CollectionAssert.Contains(ecran.RenderedTexts, "De retour");
            Assert.AreEqual("était chez La Coil", TexteSous("Rentre_r1", "Lieu"));
            Assert.AreEqual("Rien obtenu", TexteSous("Rentre_r1", "Droite"));
            Assert.IsNull(TexteSous("Rentre_r0", "Lieu"), "un seul envoi dans « Il est rentré » : le dernier");
            Assert.AreEqual("ça nous a coûté", TexteSous("Cout", "Libelle"));
            Assert.AreEqual("beaucoup", TexteSous("Cout", "Mot"));
            Assert.AreEqual("la ville a chauffé", TexteSous("Chaleur", "Libelle"));
            Assert.AreEqual("pas mal", TexteSous("Chaleur", "Mot"));
            CollectionAssert.Contains(ecran.RenderedTexts, "Depuis le début, chez La Coil");
            Assert.AreEqual("un envoi", TexteSous("Historique_r1", "Libelle"));
            Assert.AreEqual("Rien obtenu", TexteSous("Historique_r1", "Issue"));
            Assert.IsNotNull(GameObject.Find("Historique_r1").transform.Find("IssueCadre"),
                "l'issue est le badge bordé de la maquette, pas une colonne de texte nue");
            Assert.AreEqual("un envoi", TexteSous("Historique_r0", "Libelle"));
            Assert.AreEqual("Percée", TexteSous("Historique_r0", "Issue"));
            Assert.AreEqual("Lt. Dorne", TexteSous("Historique_r0", "SousLigne"), "rang absent : l'homme seul");
            Assert.IsNull(TexteSous("Historique_r1", "SousLigne"), "ni rang ni homme : aucune sous-ligne");
            // L'EFFET : la sous-ligne occupe une hauteur, et sa rangée est plus haute que celle qui n'en a pas.
            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)RacineEcran().transform);
            var avec = (RectTransform)GameObject.Find("Historique_r0").transform;
            var sans = (RectTransform)GameObject.Find("Historique_r1").transform;
            Assert.Greater(((RectTransform)avec.Find("Qui/SousLigne")).rect.height, 0f, "sous-ligne écrasée");
            Assert.Greater(avec.rect.height, sans.rect.height, "la rangée grandit avec sa sous-ligne");
            Assert.AreEqual(new Color32(0x98, 0x79, 0x79, 0xff), CouleurSous("Historique_r1", "Issue"),
                "Rien obtenu garde l'encre sourde exacte de la maquette");
            Assert.AreEqual(new Color32(0xe0, 0x66, 0x4a, 0xff), CouleurSous("Historique_r0", "Issue"),
                "Percée garde la braise exacte de la maquette");
            Assert.IsNull(TexteSous("Historique_p1", "Libelle"), "un envoi encore parti n'entre pas dans l'historique");
            foreach (string t in ecran.RenderedTexts)
                StringAssert.DoesNotContain("Coup n°", t, "corps sans `strike_index` : aucun « Coup n° »");
        }

        [UnityTest]
        public IEnumerator EcranConflitE6_RentreSansCoutNiChaleur_LesLignesSOmettent_EtRienEnCoursSansParti()
        {
            var ecran = MonterEcran();
            ecran.RendrePourTest(
                new GetLieutenantsResponseDto { lieutenants = new LieutenantRowDto[0] },
                new GetEngagementsResponseDto
                {
                    engagements = new[] { Envoi("r1", "saltline", "Saltline", "resolved", "retreat", "", "") },
                });
            yield return null;

            Assert.AreEqual("On a reculé", TexteSous("Rentre_r1", "Droite"));
            Assert.AreEqual("un envoi", TexteSous("Historique_r1", "Libelle"));
            Assert.AreEqual("On a reculé", TexteSous("Historique_r1", "Issue"));
            Assert.IsNull(TexteSous("Cout", "Mot"), "coût null : pas de ligne « ça nous a coûté »");
            Assert.IsNull(TexteSous("Chaleur", "Mot"), "chaleur null : pas de ligne « la ville a chauffé »");
            CollectionAssert.DoesNotContain(ecran.RenderedTexts, "Ce qui est en cours", "aucun envoi parti : pas de section");
        }

        [UnityTest]
        public IEnumerator EcranConflitR2_1_QuatreEnvoisChezLaMemeFamille_QuatreCouplesDistincts()
        {
            var ecran = MonterEcran();
            ecran.RendrePourTest(
                new GetLieutenantsResponseDto { lieutenants = new LieutenantRowDto[0] },
                new GetEngagementsResponseDto
                {
                    engagements = new[]
                    {
                        Historique("a4", 4, "muscle", "Lt. Voss"),
                        Historique("a3", 3, "finance", "Lt. Dorne"),
                        Historique("a2", 2, "intel", "Lt. Kest"),
                        Historique("a1", 1, "leadership", "Lt. Brun"),
                    },
                });
            yield return null;

            var attendus = new[]
            {
                ("a4", "Leurs gros bras", "Coup n°4 · Lt. Voss"),
                ("a3", "Leur argent", "Coup n°3 · Lt. Dorne"),
                ("a2", "Leurs informateurs", "Coup n°2 · Lt. Kest"),
                ("a1", "Leur tête", "Coup n°1 · Lt. Brun"),
            };
            var couples = new HashSet<(string, string)>();
            foreach (var (id, ligne, sous) in attendus)
            {
                Assert.AreEqual(ligne, TexteSous("Historique_" + id, "Libelle"), id);
                Assert.AreEqual(sous, TexteSous("Historique_" + id, "SousLigne"), id);
                couples.Add((TexteSous("Historique_" + id, "Libelle"), TexteSous("Historique_" + id, "SousLigne")));
            }
            Assert.AreEqual(4, couples.Count, "quatre envois différents, quatre lignes qu'on distingue");
            CollectionAssert.DoesNotContain(ecran.RenderedTexts, "un envoi", "chaque envoi a un axe servi");
        }

        [UnityTest]
        public IEnumerator EcranConflitR2_2_SansAxeNiRangNiHomme_UnEnvoiSansSousLigne()
        {
            var ecran = MonterEcran();
            // Par JsonUtility, comme en production : un objet `null` servi devient une INSTANCE VIDE, pas une référence nulle.
            EngagementDto nu = Premier(CorpsRentre
                .Replace("\"target_axis_i18n\":{\"key\":\"conflit.axe.finance\",\"params\":{}}", "\"target_axis_i18n\":null")
                .Replace("\"strike_index\":4,", "")
                .Replace("\"lieutenant\":{\"id\":\"9d2f0000-0000-4000-8000-000000000002\",\"name\":\"Lt. Voss\"}", "\"lieutenant\":null"));
            nu.engagement_id = "nu";
            Assert.IsTrue(string.IsNullOrEmpty(nu.target_axis_i18n?.key) && string.IsNullOrEmpty(nu.lieutenant?.name),
                "le corps de ce cas n'a ni axe ni homme");
            Assert.AreEqual(0, nu.strike_index);

            // Témoins de la même famille : sans eux, l'absence d'une sous-ligne serait vraie aussi sur un nom de nœud faux.
            EngagementDto rangSeul = Historique("rang", 3, null, null);
            EngagementDto hommeSeul = Historique("homme", 0, null, "Lt. Dorne");
            foreach (EngagementDto e in new[] { rangSeul, hommeSeul })
            {
                e.target_rival_key = nu.target_rival_key;
                e.target_rival_name_i18n = nu.target_rival_name_i18n;
            }
            ecran.RendrePourTest(new GetLieutenantsResponseDto { lieutenants = new LieutenantRowDto[0] },
                new GetEngagementsResponseDto { engagements = new[] { nu, rangSeul, hommeSeul } });
            yield return null;

            Assert.AreEqual("Coup n°3", TexteSous("Historique_rang", "SousLigne"), "pas d'homme : le rang seul");
            Assert.AreEqual("Lt. Dorne", TexteSous("Historique_homme", "SousLigne"), "rang 0 : l'homme seul");
            Assert.AreEqual("un envoi", TexteSous("Historique_nu", "Libelle"), "axe nul : « un envoi », sans capitale");
            Assert.IsNull(GameObject.Find("Historique_nu").transform.Find("Qui/SousLigne"), "ni rang ni homme : aucun nœud");
            foreach (string t in ecran.RenderedTexts)
                StringAssert.DoesNotContain("n°0", t, "le rang 0 n'est jamais écrit");
        }

        [UnityTest]
        public IEnumerator EcranConflitR2_3_ListeMelangee_ChaqueLigneGardeSonRangServi()
        {
            var ecran = MonterEcran();
            // Des rangs sans ordre : aucun calcul sur la position, montant ou descendant, ne les retrouve tous.
            ecran.RendrePourTest(
                new GetLieutenantsResponseDto { lieutenants = new LieutenantRowDto[0] },
                new GetEngagementsResponseDto
                {
                    engagements = new[]
                    {
                        Historique("m7", 7, "intel", null),
                        Historique("m2", 2, "leadership", null),
                        Historique("m9", 9, "muscle", null),
                        Historique("m5", 5, "infrastructure", null),
                        Historique("mx", 6, "logistique", null),
                    },
                });
            yield return null;

            Assert.AreEqual("Coup n°7", TexteSous("Historique_m7", "SousLigne"));
            Assert.AreEqual("Coup n°2", TexteSous("Historique_m2", "SousLigne"));
            Assert.AreEqual("Coup n°9", TexteSous("Historique_m9", "SousLigne"));
            Assert.AreEqual("Coup n°5", TexteSous("Historique_m5", "SousLigne"));
            Assert.AreEqual("Leurs installations", TexteSous("Historique_m5", "Libelle"), "l'axe suit son envoi");
            Assert.AreEqual("Type inconnu", TexteSous("Historique_mx", "Libelle"), "axe hors des 5");
            foreach (string t in ecran.RenderedTexts)
                StringAssert.DoesNotContain("logistique", t, "jamais la clé brute");
        }

        [Test]
        public void EcranConflitR2_MajusculeInitiale_SurLeMotResolu()
        {
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr",
                new Dictionary<string, string> { { "conflit.axe.finance", "éCAILLES du Port" } });
            try
            {
                Assert.AreEqual("ÉCAILLES du Port",
                    ConflitResolvers.MajusculeInitiale(ConflitResolvers.AxeDeValeur("finance")),
                    "la capitale porte sur le mot SERVI, le reste est intact");
            }
            finally { MafiaCleanCity.I18n.I18nCatalog.Oublier(); }
            Assert.AreEqual("Type inconnu", ConflitResolvers.MajusculeInitiale(
                ConflitResolvers.Axe(new AxeI18nDto { key = "conflit.axe.logistique" })), "jamais la clé brute");
            Assert.IsNull(ConflitResolvers.MajusculeInitiale(null));
            Assert.AreEqual("", ConflitResolvers.MajusculeInitiale(""));
        }

        /// <summary>Un envoi rentré chez La Coil, pour l'historique : rang, axe (null ⇒ aucun) et homme (null ⇒ aucun).</summary>
        private static EngagementDto Historique(string id, int rang, string axe, string lieutenant)
        {
            EngagementDto e = Envoi(id, "coil", "La Coil", "resolved", "hold", "", "");
            e.strike_index = rang;
            if (axe != null) e.target_axis_i18n = new AxeI18nDto { key = "conflit.axe." + axe };
            return AvecLieutenant(e, lieutenant);
        }

        [UnityTest]
        public IEnumerator EcranConflitE7_AucunEnvoi_NiEnCoursNiRentre()
        {
            var ecran = MonterEcran();
            ecran.RendrePourTest(new GetLieutenantsResponseDto { lieutenants = new LieutenantRowDto[0] },
                new GetEngagementsResponseDto { engagements = new EngagementDto[0] });
            yield return null;

            CollectionAssert.DoesNotContain(ecran.RenderedTexts, "Ce qui est en cours");
            CollectionAssert.DoesNotContain(ecran.RenderedTexts, "Ce qui est rentré");
        }

        [Test]
        public void EcranConflitR5_CoupN_HommesDehors_FamilleDe()
        {
            Assert.IsNull(ConflitResolvers.CoupN(0), "`strike_index` absent (0) : aucun « Coup n° »");
            Assert.AreEqual("Coup n°4", ConflitResolvers.CoupN(4));
            Assert.AreEqual(4, Premier(CorpsRentre).strike_index, "servi ⇒ la valeur arrive dans le DTO (forme G)");
            Assert.AreEqual(0, Premier(CorpsRentre.Replace("\"strike_index\":4,", "")).strike_index, "corps sans la clé ⇒ 0");

            Assert.AreEqual("Une personne dehors.", ConflitResolvers.HommesDehors(1));
            Assert.AreEqual("2 personnes dehors.", ConflitResolvers.HommesDehors(2));

            Assert.AreEqual("Gorge-de-Fer", ConflitResolvers.FamilleDe(Premier(CorpsRentre)), "le nom servi");
            Assert.AreEqual("La Coil", ConflitResolvers.FamilleDe(new EngagementDto { target_rival_key = "coil" }),
                "nom servi absent : le nom du domaine");
            Assert.AreEqual("type inconnu", ConflitResolvers.FamilleDe(Envoi("x", "bogus", "unknown_bogus", "resolved", "hold", "", "")),
                "sentinelle du back hors domaine : jamais affichée");
        }

        // ═══ L5a — aucun texte technique à l'écran ═══════════════════════════════════════════════

        /// <summary>Un POST refusé (sans jeton : 401 ; pile absente : erreur réseau) remplit le crochet de test, et rien de
        /// technique n'arrive à l'écran. Aucune écriture possible : sans jeton, le back refuse avant tout.</summary>
        [UnityTest]
        public IEnumerator EcranConflitE8_UnRefusDuPost_NAfficheAucunTexteTechnique()
        {
            var ecran = MonterEcran();
            ecran.RendrePourTest(new GetLieutenantsResponseDto { lieutenants = new LieutenantRowDto[0] },
                new GetEngagementsResponseDto { engagements = new EngagementDto[0] });
            yield return null;

            yield return ecran.EnvoyerCeSoirEtRecharger("00000000-0000-4000-8000-000000000000", "coil", "");

            Assert.IsFalse(ecran.DernierEnvoiOk);
            Assert.IsNotNull(ecran.DerniereErreur, "contrôle positif : le refus a bien eu lieu, et le crochet le porte");
            foreach (TMPro.TextMeshProUGUI t in RacineEcran().GetComponentsInChildren<TMPro.TextMeshProUGUI>(true))
            {
                StringAssert.DoesNotContain("/v1/", t.text, "une route à l'écran : " + t.name);
                StringAssert.DoesNotContain("a échoué", t.text, "un message technique à l'écran : " + t.name);
                Assert.AreNotEqual(ecran.DerniereErreur, t.text, "le message technique à l'écran : " + t.name);
            }
        }

        // ═══ L4b — les refus du POST, et la reprise qui ne part pas deux fois ════════════════════════

        /// <summary>Pile injoignable (port 9, refusé aussitôt) : le refus est « réseau », son MOT s'affiche sous le bouton, et
        /// l'essai suivant du MÊME envoi réémet la MÊME Idempotency-Key — le back rejoue alors au lieu de réexécuter
        /// (`idempotency.interceptor.ts`, R-ID-4), ce qui rend vraie « il ne partira pas deux fois ». Un envoi DIFFÉRENT
        /// (autre axe) part avec une clé neuve. Aucune écriture : rien n'atteint le back.</summary>
        [UnityTest]
        public IEnumerator EcranConflitE11_Reseau_LeMotSAffiche_EtLaRepriseReemetLaMemeCle()
        {
            var ecran = MonterEcran();
            ecran.BaseUrl = "http://127.0.0.1:9";
            ecran.RendrePourTest(
                new GetLieutenantsResponseDto { lieutenants = new[] { Lieutenant("MUSCLE", "FRESH", "Lt. Kest") } },
                new GetEngagementsResponseDto { engagements = new EngagementDto[0] });
            yield return null;
            ecran.ChoisirFamille("coil");
            ecran.ChoisirLieutenant("00000000-0000-4000-8000-000000000000");
            ecran.ChoisirAxe("finance");
            yield return null;

            yield return ecran.EnvoyerCeSoirEtRecharger(ecran.ChoixLieutenant, ecran.ChoixFamille, ecran.ChoixAxe);
            yield return null;
            Assert.AreEqual("reseau", ecran.DerniereClasseDeRefus, "http 0 : on ne sait pas si l'ordre est parti");
            string cle1 = ecran.DerniereCleDIdempotence;
            Assert.IsTrue(System.Guid.TryParse(cle1, out _), "une clé UUID (l'intercepteur refuse toute autre forme)");
            Assert.AreEqual("La ligne a coupé : on ne sait pas si l’ordre est parti. Réessayez, il ne partira pas deux fois.",
                TexteSous("Pied", "Refus"));
            Assert.AreEqual("finance", ecran.ChoixAxe, "un refus garde les choix");

            yield return ecran.EnvoyerCeSoirEtRecharger(ecran.ChoixLieutenant, ecran.ChoixFamille, ecran.ChoixAxe);
            Assert.AreEqual(cle1, ecran.DerniereCleDIdempotence, "la reprise du MÊME envoi réémet la MÊME clé");

            ecran.ChoisirAxe("intel");
            Assert.IsNull(ecran.DerniereClasseDeRefus, "un nouveau choix efface le refus");
            yield return ecran.EnvoyerCeSoirEtRecharger(ecran.ChoixLieutenant, ecran.ChoixFamille, ecran.ChoixAxe);
            Assert.AreNotEqual(cle1, ecran.DerniereCleDIdempotence, "un envoi DIFFÉRENT (autre axe) : clé neuve (contrôle négatif)");
        }

        [Test]
        public void EcranConflitR6_LesRefusDuPost_ClassesEtMots()
        {
            Assert.AreEqual("reseau", ConflitResolvers.ClasserRefusDEnvoi(0, null));
            Assert.AreEqual("reseau", ConflitResolvers.ClasserRefusDEnvoi(409, "IDEMPOTENCY_REQUEST_IN_FLIGHT"),
                "le même envoi encore en vol : on ne sait pas s'il est parti, la clé se garde");
            Assert.AreEqual("muscle", ConflitResolvers.ClasserRefusDEnvoi(409, "MUSCLE_LIEUTENANT_REQUIRED"));
            Assert.AreEqual("autre", ConflitResolvers.ClasserRefusDEnvoi(409, "IDEMPOTENCY_KEY_CONFLICT"), "un 409 n'est pas forcément « gros bras »");
            Assert.AreEqual("introuvable", ConflitResolvers.ClasserRefusDEnvoi(404, "RESOURCE_NOT_FOUND"));
            Assert.AreEqual("mal_forme", ConflitResolvers.ClasserRefusDEnvoi(422, "VALIDATION_FAILED"));
            Assert.AreEqual("autre", ConflitResolvers.ClasserRefusDEnvoi(401, "UNAUTHENTICATED"));
            Assert.AreEqual("autre", ConflitResolvers.ClasserRefusDEnvoi(500, null));

            Assert.AreEqual("Seul un lieutenant du genre Gros bras peut partir sur ce coup. Envoyez-en un, ou recrutez-en un.",
                ConflitResolvers.MotDuRefusDEnvoi("muscle"));
            Assert.AreEqual("Ce coup ne tient plus. Reprenez depuis la liste.", ConflitResolvers.MotDuRefusDEnvoi("introuvable"));
            Assert.AreEqual("L’ordre n’est pas parti : il était mal formé. Réessayez.", ConflitResolvers.MotDuRefusDEnvoi("mal_forme"));
            Assert.IsNull(ConflitResolvers.MotDuRefusDEnvoi("autre"), "aucun mot écrit pour « autre » : rien à l'écran");
            Assert.IsNull(ConflitResolvers.MotDuRefusDEnvoi(null));

            Assert.AreEqual("MUSCLE_LIEUTENANT_REQUIRED", ConflitClient.CodeApi(
                "{\"payload\":{\"error\":{\"code\":\"MUSCLE_LIEUTENANT_REQUIRED\",\"http_status\":409,\"message\":\"x\"}}}"));
            Assert.IsNull(ConflitClient.CodeApi(""));
            Assert.IsNull(ConflitClient.CodeApi("<html>502</html>"), "un corps qui n'est pas du JSON : null, jamais une exception");
        }

        [Test]
        public void EcranConflitR7_LaDerniereFoisChezEux_LaPhraseDeLAtelier_OuRien()
        {
            Assert.AreEqual("une percée", ConflitResolvers.IssueEnPhrase("breakthrough"));
            Assert.AreEqual("du terrain gagné", ConflitResolvers.IssueEnPhrase("advance"));
            Assert.AreEqual("rien obtenu", ConflitResolvers.IssueEnPhrase("hold"));
            Assert.AreEqual("ça s’est disputé", ConflitResolvers.IssueEnPhrase("contested"));
            Assert.AreEqual("on a reculé", ConflitResolvers.IssueEnPhrase("retreat"));
            Assert.AreEqual("état inconnu", ConflitResolvers.IssueEnPhrase("rout"));
            Assert.IsNull(ConflitResolvers.IssueEnPhrase(""));

            Assert.AreEqual("La dernière fois là-bas : ça s’est disputé, et la ville a chauffé beaucoup.",
                ConflitResolvers.LaDerniereFoisChezEux(Envoi("r", "coil", "La Coil", "resolved", "contested", "low", "high")));
            Assert.IsNull(ConflitResolvers.LaDerniereFoisChezEux(Envoi("p", "coil", "La Coil", "scheduled", "", "", "medium")),
                "issue nulle (pas encore rentré) : pas de phrase");
            Assert.IsNull(ConflitResolvers.LaDerniereFoisChezEux(Envoi("r", "coil", "La Coil", "resolved", "hold", "low", "")),
                "chaleur nulle : la phrase l'exige, aucun mot deviné");
            Assert.IsNull(ConflitResolvers.LaDerniereFoisChezEux(null));
        }

        // ═══ L7 — sans gros bras, le chemin du recrutement ═════════════════════════════════════════

        /// <summary>Un navigateur de shell FACTICE : il monte le locataire demandé sous lui et le garde, sans shell réel.</summary>
        private class FauxNavigateur : MonoBehaviour, MafiaCleanCity.Shell.IShellNavigator
        {
            public MonoBehaviour Monte;
            public T MonterLocataireEnSurimpression<T>() where T : MonoBehaviour, MafiaCleanCity.Shell.IShellTenant
            {
                var hote = new GameObject("Hote_" + typeof(T).Name, typeof(RectTransform));
                hote.transform.SetParent(transform, false);
                T t = hote.AddComponent<T>();
                t.SetMountParent(transform);
                Monte = t;
                return t;
            }
        }

        /// <summary>Sans gros bras, « Recruter un nouveau lieutenant » (clé SERVIE `famille.ecran.recruter_un_nouveau_lieutenant`)
        /// ouvre la Famille EN SURIMPRESSION par le navigateur du shell, panneau de recrutement déplié. Contrôle négatif : sans
        /// navigateur, rien n'est monté (et le geste le dit dans le journal). L'écran monté est détruit dans la MÊME frame,
        /// avant son `Start()` : aucun appel réseau.</summary>
        [UnityTest]
        public IEnumerator EcranConflitE13_AucunGrosBras_RecruterOuvreLaFamille_PanneauDeRecrutementDeplie()
        {
            var ecran = MonterEcran();
            ecran.RendrePourTest(new GetLieutenantsResponseDto { lieutenants = new[] { Lieutenant("COOK") } },
                new GetEngagementsResponseDto { engagements = new EngagementDto[0] });
            yield return null;

            Assert.AreEqual("Recruter un nouveau lieutenant", TexteSous("Recruter", "Libelle"));
            Button recruter = GameObject.Find("Recruter").GetComponent<Button>();
            Assert.IsTrue(recruter.interactable);

            // Contrôle négatif : aucun navigateur ⇒ rien n'est monté.
            LogAssert.Expect(LogType.Warning, "[㉙] recrutement : aucun navigateur de shell — rien n'est ouvert");
            recruter.onClick.Invoke();
            Assert.IsTrue(ecran.DernierRecrutementOuvert == null);

            var navGo = new GameObject("FauxNavigateur", typeof(RectTransform));
            try
            {
                var nav = navGo.AddComponent<FauxNavigateur>();
                recruter.onClick.Invoke();
                Assert.IsTrue(ecran.DernierRecrutementOuvert != null, "la Famille est montée par le navigateur");
                Assert.AreSame(nav.Monte, ecran.DernierRecrutementOuvert, "montée PAR le navigateur du shell, pas en autonome");
                Assert.IsTrue(ecran.DernierRecrutementOuvert.RecrutementDeplie, "le panneau de recrutement est déplié");
            }
            finally { Object.DestroyImmediate(navGo); }
        }

        /// <summary>Le texte du nœud `enfant` sous le nœud `ligne` (à n'importe quelle profondeur sous `ConflitRoot`), ou null.</summary>
        private string TexteSous(string ligne, string enfant)
        {
            foreach (Transform tr in RacineEcran().GetComponentsInChildren<Transform>(true))
            {
                if (tr.name != ligne) continue;
                foreach (TMPro.TextMeshProUGUI t in tr.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true))
                    if (t.name == enfant) return t.text;
            }
            return null;
        }

        private TMPro.TextMeshProUGUI TexteComposantSous(string ligne, string enfant)
        {
            foreach (Transform tr in RacineEcran().GetComponentsInChildren<Transform>(true))
            {
                if (tr.name != ligne) continue;
                foreach (TMPro.TextMeshProUGUI t in tr.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true))
                    if (t.name == enfant) return t;
            }
            Assert.Fail($"texte {enfant} introuvable sous {ligne}");
            return null;
        }

        private Color32 CouleurSous(string ligne, string enfant)
        {
            foreach (Transform tr in RacineEcran().GetComponentsInChildren<Transform>(true))
            {
                if (tr.name != ligne) continue;
                foreach (TMPro.TextMeshProUGUI t in tr.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true))
                    if (t.name == enfant) return t.color;
            }
            Assert.Fail($"texte {enfant} introuvable sous {ligne}");
            return default;
        }

        /// <summary>Le texte du nœud `enfant` sous la ligne `ligne` de la table, ou null s'il n'existe pas. Cherché sous
        /// `ConflitRoot` (`RacineEcran`) : hors shell, l'écran bâtit sous un Canvas découvert, pas sous son hôte.</summary>
        private string TexteDe(ConflitScreenController ecran, string ligne, string enfant)
        {
            foreach (TMPro.TextMeshProUGUI t in RacineEcran().GetComponentsInChildren<TMPro.TextMeshProUGUI>(true))
                if (t.name == enfant && t.transform.parent != null
                    && (t.transform.parent.name == ligne || (t.transform.parent.parent != null && t.transform.parent.parent.name == ligne)))
                    return t.text;
            return null;
        }

        // ═══ R — Résolveurs : couverture du domaine des 4 familles ═══════════════════════════
        //
        // `target_rival_key` est clos côté back (enum Postgres `rival_key`, `RIVAL_DISPLAY_NAME` à 4 entrées) et une famille
        // hors domaine est refusée au POST (404). Hors domaine, `NomFamille` rend « type inconnu » comme tout résolveur de
        // SORTE — jamais la clé brute, jamais une exception.
        // L'initiale de l'écusson : vide, sans appel à Libelle (aucun repli compté), sur les 4 familles et hors domaine. Le jour où
        // la clé est servie, la garde BundleReel (ZeroRepliDesLocataires, règle 3) rougit : brancher ParValeur, réécrire ce test.
        [Test]
        public void EcranConflitR8_InitialeFamille_LaValeurServie_RepliVide_HorsDomaineSansAppel()
        {
            // RÉÉCRIT le 26/09 (branchement : les 4 clés sont servies à bfd194bc, règle 3 de ZeroRepli rouge au créneau).
            var servi = new Dictionary<string, string>();
            foreach (string cle in ConflitResolvers.DomaineFamilles) servi[ConflitResolvers.CleInitiale(cle)] = "§" + cle;
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", servi);
            try
            {
                foreach (string cle in ConflitResolvers.DomaineFamilles)
                {
                    Assert.AreEqual("§" + cle, ConflitResolvers.InitialeFamille(cle), $"{cle} : la valeur SERVIE de son initiale");
                    StringAssert.StartsWith("conflit.initiale.", ConflitResolvers.CleInitiale(cle));
                }
            }
            finally { MafiaCleanCity.I18n.I18nCatalog.Oublier(); }
            Assert.AreEqual("", ConflitResolvers.InitialeFamille("coil"), "clé non servie : repli VIDE, jamais une lettre déduite du nom");
            MafiaCleanCity.I18n.Libelle.RemettreLesCompteurs();
            Assert.AreEqual("", ConflitResolvers.InitialeFamille("inconnue"), "hors domaine : vide, pas de « ? »");
            Assert.AreEqual(0, MafiaCleanCity.I18n.Libelle.NbAppels, "hors domaine : rien demandé au catalogue");
            Assert.AreEqual("conflit.initiale.iron_throat", ConflitResolvers.CleInitiale("iron_throat"), "forme ParValeur, la valeur servie");
        }

        [Test]
        public void EcranConflitR1_ResolveurNomFamille_CouvreLesQuatreValeurs()
        {
            Assert.AreEqual("La Coil", ConflitResolvers.NomFamille("coil"));
            Assert.AreEqual("Tarcum", ConflitResolvers.NomFamille("tarcum"));
            Assert.AreEqual("Gorge-de-Fer", ConflitResolvers.NomFamille("iron_throat"));
            Assert.AreEqual("Saltline", ConflitResolvers.NomFamille("saltline"));
            var vus = new HashSet<string>();
            foreach (string cle in ConflitResolvers.DomaineFamilles)
                Assert.IsTrue(vus.Add(ConflitResolvers.NomFamille(cle)), "deux familles ne partagent pas un nom : " + cle);
        }

        [Test]
        public void EcranConflitR2_ResolveurNomFamille_UneCinquiemeValeurTombeDansTypeInconnu()
        {
            Assert.AreEqual("type inconnu", ConflitResolvers.NomFamille("BOGUS_5E_VALEUR"),
                "une 5ᵉ valeur fabriquée tombe dans le mot de la famille, comme partout");
            Assert.AreEqual("—", ConflitResolvers.NomFamille(""), "absente : « — »");
        }

        [Test]
        public void EcranConflitR2bis_SousTitreFamille_CouvreLesQuatreValeurs_EtUneCinquiemeTombeDansTypeInconnu()
        {
            Assert.AreEqual("la ferraille, à Spine", ConflitResolvers.SousTitreFamille("coil"));
            Assert.AreEqual("le port, et ce qui y entre", ConflitResolvers.SousTitreFamille("tarcum"));
            Assert.AreEqual("les docks du nord", ConflitResolvers.SousTitreFamille("iron_throat"));
            Assert.AreEqual("la ligne de sel, à l’est", ConflitResolvers.SousTitreFamille("saltline"));   // D10 : apostrophe typographique
            Assert.AreEqual("type inconnu", ConflitResolvers.SousTitreFamille("BOGUS_5E_VALEUR"));
        }

        [Test]
        public void EcranConflitR3_FoisChezEux_LeReplIcuSeFormate_EtLaValeurServieLEmporte()
        {
            Assert.AreEqual("1 fois", ConflitResolvers.FoisChezEux(1), "repli ICU `one` — sans catalogue");
            Assert.AreEqual("7 fois", ConflitResolvers.FoisChezEux(7), "repli ICU `other`, `#` remplacé");
            StringAssert.DoesNotContain("{", ConflitResolvers.FoisChezEux(2), "jamais d'accolade ICU à l'écran");

            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string>
            {
                { "conflit.bloc.fois_chez_eux", "{n, plural, =0 {jamais} one {une fois} other {# fois servies}}" },
            });
            Assert.AreEqual("une fois", ConflitResolvers.FoisChezEux(1), "servie : la valeur du catalogue l'emporte sur le repli");
            Assert.AreEqual("3 fois servies", ConflitResolvers.FoisChezEux(3));
        }

        [Test]
        public void EcranConflitR4_CompterRentres_NeCompteQueLesRentresDuDomaine()
        {
            Dictionary<string, int> c = ConflitScreenController.CompterRentres(new[]
            {
                Envoi("a", "saltline", "Saltline", "resolved", "retreat", "low", "medium"),
                Envoi("b", "saltline", "Saltline", "scheduled", "", "", "medium"),
                Envoi("c", "bogus", "unknown_bogus", "resolved", "hold", "low", "medium"),
                null,
            });
            Assert.AreEqual(1, c["saltline"]);
            Assert.IsFalse(c.ContainsKey("bogus"));
            Assert.AreEqual(0, ConflitScreenController.CompterRentres(null).Count);
        }

        /// <summary>Un envoi (forme `EngagementView`) sans axe, rang ni lieutenant : chaque cas pose ceux qu'il mesure.</summary>
        private static EngagementDto Envoi(string id, string famille, string nom, string status,
                                           string issue, string cout, string chaleur) =>
            new EngagementDto
            {
                engagement_id = id, target_rival_key = famille,
                target_rival_name_i18n = new RivalNomI18nDto
                {
                    key = "game.fiction.rival.name", @params = new RivalNomParamsDto { nom = nom },
                },
                status = status, outcome_bucket = issue, friction_consumed_bucket = cout, heat_increment_bucket = chaleur,
            };

        // ═══ L1 — forme G et gardes de VALEUR (㉙, 23/09) ═══════════════════════════════════════
        //
        // Un envoi porte 10 clés servies (`EngagementView`, back `combat.service.ts`), dont `target_axis_i18n`, `lieutenant`
        // et `strike_index`. Aucun corps NON VIDE n'a été mesuré sur la pile :
        // les corps ci-dessous sont FABRIQUÉS à la forme du back, et désérialisés par le MÊME appel que `ConflitClient`
        // (JsonUtility sur l'enveloppe). Mots attendus : table 40 de l'atelier (997d6ab4), octet pour octet.

        private const string CorpsRentre =
            "{\"payload\":{\"data\":{\"engagements\":[{\"engagement_id\":\"7c1e0a52-0000-4000-8000-000000000001\"," +
            "\"target_rival_key\":\"iron_throat\"," +
            "\"target_rival_name_i18n\":{\"key\":\"game.fiction.rival.name\",\"params\":{\"nom\":\"Gorge-de-Fer\"}}," +
            "\"status\":\"resolved\",\"outcome_bucket\":\"breakthrough\",\"friction_consumed_bucket\":\"high\"," +
            "\"heat_increment_bucket\":\"medium\"," +
            "\"strike_index\":4," +
            "\"target_axis_i18n\":{\"key\":\"conflit.axe.finance\",\"params\":{}}," +
            "\"lieutenant\":{\"id\":\"9d2f0000-0000-4000-8000-000000000002\",\"name\":\"Lt. Voss\"}}]}}}";

        private const string CorpsParti =
            "{\"payload\":{\"data\":{\"engagements\":[{\"engagement_id\":\"7c1e0a52-0000-4000-8000-000000000003\"," +
            "\"target_rival_key\":\"saltline\"," +
            "\"target_rival_name_i18n\":{\"key\":\"game.fiction.rival.name\",\"params\":{\"nom\":\"Saltline\"}}," +
            "\"status\":\"scheduled\",\"outcome_bucket\":null,\"friction_consumed_bucket\":null," +
            "\"heat_increment_bucket\":null,\"strike_index\":1,\"target_axis_i18n\":null,\"lieutenant\":null}]}}}";

        private static EngagementDto Premier(string corps) =>
            JsonUtility.FromJson<GetEngagementsEnvelope>(corps).payload.data.engagements[0];

        [Test]
        public void EcranConflitL1_LesDixClesArriventDansLeDto()
        {
            EngagementDto e = Premier(CorpsRentre);
            Assert.AreEqual("7c1e0a52-0000-4000-8000-000000000001", e.engagement_id);
            Assert.AreEqual("iron_throat", e.target_rival_key);
            Assert.AreEqual("game.fiction.rival.name", e.target_rival_name_i18n.key);
            Assert.AreEqual("Gorge-de-Fer", e.target_rival_name_i18n.@params.nom, "le paramètre `nom` du gabarit `{nom}`");
            Assert.AreEqual("resolved", e.status);
            Assert.AreEqual("breakthrough", e.outcome_bucket);
            Assert.AreEqual("high", e.friction_consumed_bucket);
            Assert.AreEqual("medium", e.heat_increment_bucket);
            Assert.AreEqual("conflit.axe.finance", e.target_axis_i18n.key);
            Assert.AreEqual("9d2f0000-0000-4000-8000-000000000002", e.lieutenant.id);
            Assert.AreEqual("Lt. Voss", e.lieutenant.name);
            Assert.AreEqual(4, e.strike_index);

            // Contrôle positif : une clé MAL NOMMÉE n'arrive pas — l'égalité ci-dessus mesure bien la déclaration du champ.
            EngagementDto mal = Premier(CorpsRentre.Replace("\"outcome_bucket\"", "\"outcome\""));
            Assert.AreEqual("", mal.outcome_bucket ?? "", "une clé servie sous un autre nom doit rester vide dans le DTO");
        }

        [Test]
        public void EcranConflitL1_UnEnvoiParti_NullPartoutSaufLaFamille_AucunMotDevine()
        {
            EngagementDto e = Premier(CorpsParti);
            Assert.AreEqual("scheduled", e.status);
            Assert.IsNull(ConflitResolvers.Issue(e.outcome_bucket), "pas encore rentré : aucune issue, pas de ligne");
            Assert.IsNull(ConflitResolvers.Cout(e.friction_consumed_bucket), "coût null : pas de ligne « ça nous a coûté »");
            Assert.IsNull(ConflitResolvers.Chaleur(e.heat_increment_bucket), "chaleur null : pas de ligne « la ville a chauffé »");
            Assert.IsNull(ConflitResolvers.Axe(e.target_axis_i18n), "axe null (ou clé absente) : aucun axe deviné");
            Assert.IsNull(ConflitResolvers.NomDuLieutenant(e.lieutenant), "lieutenant null (disparu) : le nom s’omet, sans repli");
            Assert.AreEqual("Saltline", ConflitResolvers.NomServi(e.target_rival_name_i18n));

            // Un corps d'AVANT le lot back (les deux clés absentes) se lit comme null : même rendu.
            EngagementDto avant = Premier(CorpsParti.Replace(",\"target_axis_i18n\":null,\"lieutenant\":null", ""));
            Assert.IsNull(ConflitResolvers.Axe(avant.target_axis_i18n));
            Assert.IsNull(ConflitResolvers.NomDuLieutenant(avant.lieutenant));
        }

        [Test]
        public void EcranConflitL1_Issue_CouvreLeDomaineAvecLesMotsDeLaTable40()
        {
            Assert.AreEqual("On a reculé", ConflitResolvers.Issue("retreat"));
            Assert.AreEqual("Rien obtenu", ConflitResolvers.Issue("hold"));
            Assert.AreEqual("Disputé", ConflitResolvers.Issue("contested"));
            Assert.AreEqual("Terrain gagné", ConflitResolvers.Issue("advance"));
            Assert.AreEqual("Percée", ConflitResolvers.Issue("breakthrough"));
            Assert.AreEqual("Percée", ConflitResolvers.Issue(Premier(CorpsRentre).outcome_bucket), "la valeur d'un corps");
            Assert.AreEqual("état inconnu", ConflitResolvers.Issue("rout"), "hors domaine : le mot de la famille, jamais la valeur");
            Assert.IsNull(ConflitResolvers.Issue(""));
        }

        [Test]
        public void EcranConflitL1_CoutEtChaleur_CouvrentLeDomaineAvecLesMotsDeLaTable40()
        {
            Assert.AreEqual("un peu", ConflitResolvers.Cout("low"));
            Assert.AreEqual("pas mal", ConflitResolvers.Cout("medium"));
            Assert.AreEqual("beaucoup", ConflitResolvers.Cout("high"));
            Assert.AreEqual("un peu", ConflitResolvers.Chaleur("low"));
            Assert.AreEqual("pas mal", ConflitResolvers.Chaleur("medium"));
            Assert.AreEqual("beaucoup", ConflitResolvers.Chaleur("high"));
            EngagementDto e = Premier(CorpsRentre);
            Assert.AreEqual("beaucoup", ConflitResolvers.Cout(e.friction_consumed_bucket));
            Assert.AreEqual("pas mal", ConflitResolvers.Chaleur(e.heat_increment_bucket), "`medium` : la seule valeur produite");
            Assert.AreEqual("état inconnu", ConflitResolvers.Cout("extreme"));
            Assert.AreEqual("état inconnu", ConflitResolvers.Chaleur("extreme"));
            Assert.IsNull(ConflitResolvers.Cout(null));
            Assert.IsNull(ConflitResolvers.Chaleur(null));
        }

        /// <summary>Lot conflit de BACK-3 (`lot/conflit-seq` @59564b70, f2 11/11) : les écrivains du back ont deux casses (« LOW » des assauts
        /// écrits par percolation, « medium » de la constante d'assaut). La chaleur se lit sur LES DEUX formes, par la valeur ET par un corps
        /// désérialisé. CONTRÔLE : une valeur hors domaine reste « état inconnu » dans les deux casses, et null reste null.</summary>
        [Test]
        public void EcranConflitL1b_Chaleur_InsensibleALaCasse_LesDeuxFormes()
        {
            foreach (var (bas, haut, mot) in new[] { ("low", "LOW", "un peu"), ("medium", "MEDIUM", "pas mal"), ("high", "HIGH", "beaucoup") })
            {
                Assert.AreEqual(mot, ConflitResolvers.Chaleur(bas), $"« {bas} »");
                Assert.AreEqual(mot, ConflitResolvers.Chaleur(haut), $"« {haut} » : la même bande, en majuscules");
            }
            Assert.AreEqual("un peu", ConflitResolvers.Chaleur("Low"), "casse mêlée");
            Assert.AreEqual("un peu", ConflitResolvers.Chaleur(Premier(CorpsRentre.Replace("\"heat_increment_bucket\":\"medium\"",
                "\"heat_increment_bucket\":\"LOW\"")).heat_increment_bucket), "un corps servi en MAJUSCULES");
            Assert.AreEqual("état inconnu", ConflitResolvers.Chaleur("EXTREME"), "CONTRÔLE : hors domaine en majuscules");
            Assert.AreEqual("état inconnu", ConflitResolvers.Chaleur("extreme"), "CONTRÔLE : hors domaine en minuscules");
            Assert.IsNull(ConflitResolvers.Chaleur(null));
            Assert.IsNull(ConflitResolvers.Chaleur(""));
        }

        [Test]
        public void EcranConflitL1_AxeEtNoms_MotsServisOuRienJamaisLaValeurMachine()
        {
            Assert.AreEqual("leurs gros bras", ConflitResolvers.Axe(new AxeI18nDto { key = "conflit.axe.muscle" }));
            Assert.AreEqual("leur argent", ConflitResolvers.Axe(Premier(CorpsRentre).target_axis_i18n));
            Assert.AreEqual("leurs informateurs", ConflitResolvers.Axe(new AxeI18nDto { key = "conflit.axe.intel" }));
            Assert.AreEqual("leurs installations", ConflitResolvers.Axe(new AxeI18nDto { key = "conflit.axe.infrastructure" }));
            Assert.AreEqual("leur tête", ConflitResolvers.Axe(new AxeI18nDto { key = "conflit.axe.leadership" }));
            Assert.AreEqual("type inconnu", ConflitResolvers.Axe(new AxeI18nDto { key = "conflit.axe.logistique" }));

            Assert.AreEqual("Gorge-de-Fer", ConflitResolvers.NomServi(Premier(CorpsRentre).target_rival_name_i18n));
            Assert.IsNull(ConflitResolvers.NomServi(new RivalNomI18nDto
            {
                key = "game.fiction.rival.name", @params = new RivalNomParamsDto { nom = "unknown_bogus" },
            }), "la sentinelle hors domaine du back ne s’affiche jamais");
            Assert.IsNull(ConflitResolvers.NomServi(new RivalNomI18nDto()), "référence absente ⇒ null");

            Assert.AreEqual("Lt. Voss", ConflitResolvers.NomDuLieutenant(Premier(CorpsRentre).lieutenant));
        }

        [Test]
        public void EcranConflitL1_CorpsEnvoye_OmetLAxeQuandAucunNEstChoisi()
        {
            var sansAxe = new PostEngagementsBody { lieutenant_id = "lt-1", target_rival_key = "coil", target_holding_id = "" };
            Assert.AreEqual("{\"lieutenant_id\":\"lt-1\",\"target_rival_key\":\"coil\"}", ConflitClient.CorpsEnvoye(sansAxe));
            // Contrôle positif : la sérialisation nue écrit bien la clé vide que le back refuse (422) — le cas que la garde attrape.
            StringAssert.Contains("\"target_holding_id\":\"\"", JsonUtility.ToJson(sansAxe));

            var nulAxe = new PostEngagementsBody { lieutenant_id = "lt-1", target_rival_key = "coil", target_holding_id = null };
            StringAssert.DoesNotContain("target_holding_id", ConflitClient.CorpsEnvoye(nulAxe));

            var avecAxe = new PostEngagementsBody { lieutenant_id = "lt-1", target_rival_key = "coil", target_holding_id = "finance" };
            Assert.AreEqual("{\"lieutenant_id\":\"lt-1\",\"target_rival_key\":\"coil\",\"target_holding_id\":\"finance\"}",
                ConflitClient.CorpsEnvoye(avecAxe));
            Assert.AreEqual("{}", ConflitClient.CorpsEnvoye(null));
        }

        [Test]
        public void EcranConflitL1_ReponseDuPost_PorteLIdentifiantDeLEnvoi()
        {
            PostEngagementsResponseDto r = JsonUtility.FromJson<PostEngagementsEnvelope>(
                "{\"payload\":{\"data\":{\"engagement_id\":\"7c1e0a52-0000-4000-8000-000000000004\"}}}").payload.data;
            Assert.AreEqual("7c1e0a52-0000-4000-8000-000000000004", r.engagement_id);
        }

        // ═══ L1 « voir ses rivaux » — `GET /v1/me/rivals` (lot 5, 21/12) ════════════════════════════════════════════════
        //
        // Corps FABRIQUÉS à la forme du back (`rivals.controller.ts`, V15 relu le 21/12) : `{rivals: RivalRowView[4]}`, 6 clés par rangée.
        // Le rendu se mesure sur le TEXTE du TMP monté (`TexteDe`), jamais sur les paramètres : un DTO bien rempli ne prouve pas
        // que la ligne arrive à l'écran.

        private const string CorpsRivaux =
            "{\"payload\":{\"data\":{\"rivals\":[" +
            "{\"rival_key\":\"coil\",\"behavioral_indicator\":\"coordinated\",\"regime_pressure_band\":\"mounting\"," +
            "\"saturation_band\":\"trained\",\"route_integrity_band\":\"fractured\"," +
            "\"trophic_suppression\":{\"suppressed_rival_key\":\"tarcum\",\"indicator\":\"suppressing\"}}," +
            "{\"rival_key\":\"tarcum\",\"behavioral_indicator\":\"holding_reserve\",\"regime_pressure_band\":\"silent\"," +
            "\"saturation_band\":\"silent\",\"route_integrity_band\":null,\"trophic_suppression\":null}," +
            "{\"rival_key\":\"iron_throat\",\"behavioral_indicator\":\"supply_lines_thin\",\"regime_pressure_band\":\"crushing\"," +
            "\"saturation_band\":\"suppressed\",\"route_integrity_band\":null,\"trophic_suppression\":null}," +
            "{\"rival_key\":\"saltline\",\"behavioral_indicator\":\"scattered\",\"regime_pressure_band\":\"silent\"," +
            "\"saturation_band\":\"silent\",\"route_integrity_band\":null,\"trophic_suppression\":null}]}}}";

        private static GetRivauxResponseDto Rivaux(string corps = null) =>
            JsonUtility.FromJson<GetRivauxEnvelope>(corps ?? CorpsRivaux).payload.data;

        private static RivalRowDto Rangee(string cle, string indicateur, string bande) =>
            new RivalRowDto { rival_key = cle, behavioral_indicator = indicateur, regime_pressure_band = bande,
                              saturation_band = "trained", route_integrity_band = "fractured",
                              trophic_suppression = new TrophicSuppressionDto { suppressed_rival_key = "tarcum", indicator = "suppressing" } };

        private static string Attendu(string role, string valeur, string repli) =>
            ValeurAttendue.Cle("conflit.rival." + role + "." + valeur, repli);

        /// <summary>GARDE STRUCTURELLE du DTO : EXACTEMENT les 6 clés servies sont déclarées (sans la déclaration, JsonUtility les jette en
        /// silence — forme G), et le corps fabriqué arrive champ par champ. Contrôle négatif : une clé mal nommée reste vide.</summary>
        [Test]
        public void EcranConflitRivaux_LeDtoPorteLesSixClesServies_EtLeCorpsArrive()
        {
            var champs = new List<string>();
            foreach (System.Reflection.FieldInfo f in typeof(RivalRowDto).GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance))
                champs.Add(f.Name);
            CollectionAssert.AreEquivalent(
                new[] { "rival_key", "behavioral_indicator", "regime_pressure_band", "saturation_band", "route_integrity_band", "trophic_suppression" },
                champs, "RivalRowDto doit déclarer EXACTEMENT les 6 clés servies (spec rivaux-l1-voir §1)");
            var trophic = new List<string>();
            foreach (System.Reflection.FieldInfo f in typeof(TrophicSuppressionDto).GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance))
                trophic.Add(f.Name);
            CollectionAssert.AreEquivalent(new[] { "suppressed_rival_key", "indicator" }, trophic);

            GetRivauxResponseDto r = Rivaux();
            Assert.AreEqual(4, r.rivals.Length, "D1 : EXACTEMENT 4 rangées");
            RivalRowDto coil = r.rivals[0];
            Assert.AreEqual("coil", coil.rival_key);
            Assert.AreEqual("coordinated", coil.behavioral_indicator);
            Assert.AreEqual("mounting", coil.regime_pressure_band);
            Assert.AreEqual("trained", coil.saturation_band);
            Assert.AreEqual("fractured", coil.route_integrity_band);
            Assert.AreEqual("tarcum", coil.trophic_suppression.suppressed_rival_key);
            Assert.AreEqual("suppressing", coil.trophic_suppression.indicator);
            Assert.AreEqual("", r.rivals[1].route_integrity_band ?? "", "route_integrity_band null (hors Coil) se lit chaîne vide");
            Assert.AreEqual("", r.rivals[1].trophic_suppression?.indicator ?? "", "trophic_suppression null se lit instance vide");

            // Contrôle négatif : une clé servie sous un autre nom n'arrive pas — l'égalité ci-dessus mesure bien la déclaration.
            RivalRowDto mal = Rivaux(CorpsRivaux.Replace("\"behavioral_indicator\"", "\"indicator\"")).rivals[0];
            Assert.AreEqual("", mal.behavioral_indicator ?? "");
        }

        /// <summary>L'EFFET, lu sur le TMP monté : « indicateur · tension » sous le sous-titre de chaque famille, APRÈS lui (ordre de
        /// fratrie : Nom, SousTitre, Rival), le NOM inchangé, et RIEN des trois bandes dont les mots sont différés.</summary>
        [UnityTest]
        public IEnumerator EcranConflitRivaux_LaLigneRival_SousLeSousTitre_NomIntact()
        {
            var ecran = MonterEcran();
            ecran.RendrePourTest(
                new GetLieutenantsResponseDto { lieutenants = new LieutenantRowDto[0] },
                new GetEngagementsResponseDto { engagements = new EngagementDto[0] },
                Rivaux());
            yield return null;

            string sep = ConflitResolvers.SeparateurRival;
            Assert.AreEqual(Attendu("indicateur", "coordinated", "ils marchent au pas") + sep + Attendu("tension", "mounting", "ça monte"),
                            TexteDe(ecran, "Famille_coil", "Rival"));
            Assert.AreEqual(Attendu("indicateur", "holding_reserve", "ils gardent leurs forces") + sep + Attendu("tension", "silent", "rien ne bouge"),
                            TexteDe(ecran, "Famille_tarcum", "Rival"));
            Assert.AreEqual(Attendu("indicateur", "supply_lines_thin", "leur approvisionnement faiblit") + sep + Attendu("tension", "crushing", "ça déborde"),
                            TexteDe(ecran, "Famille_iron_throat", "Rival"));
            Assert.AreEqual(Attendu("indicateur", "scattered", "ils partent en morceaux") + sep + Attendu("tension", "silent", "rien ne bouge"),
                            TexteDe(ecran, "Famille_saltline", "Rival"));
            CollectionAssert.Contains(ecran.RenderedTexts, ConflitResolvers.LigneRival(Rivaux().rivals[0]), "la ligne est suivie dans RenderedTexts");

            // La CLÉ, pas seulement le mot : `Attendu` retombe sur le même repli que `ParValeur`, donc un rôle mal écrit (`rival.indic`) laisserait
            // le texte juste. Chaque clé demandée est soit SERVIE, soit comptée en repli SOUS SON NOM exact (revue ⊥ lot 5, IMPORTANT 2).
            foreach (string cle in new[] {
                "conflit.rival.indicateur.coordinated", "conflit.rival.indicateur.holding_reserve",
                "conflit.rival.indicateur.supply_lines_thin", "conflit.rival.indicateur.scattered",
                "conflit.rival.tension.mounting", "conflit.rival.tension.silent", "conflit.rival.tension.crushing" })
                Assert.IsTrue(MafiaCleanCity.I18n.Libelle.EstServie(cle) || System.Linq.Enumerable.Contains(MafiaCleanCity.I18n.Libelle.ClesEnRepli, cle),
                    cle + " : ni servie ni comptée en repli sous ce nom — le rôle ou la valeur de la clé dérivée est faux");

            // Fratrie et nom : la ligne rival est le dernier enfant de `Identite`, APRÈS `SousTitre` ; rien n'est déplacé, le nom reste `NomFamille`.
            foreach (string cle in ConflitResolvers.DomaineFamilles)
            {
                Transform identite = RacineEcran().transform.Find("Corps/Contenu/Table/Famille_" + cle + "/Identite");
                Assert.IsNotNull(identite, cle + " : Identite introuvable");
                Assert.AreEqual(3, identite.childCount, cle + " : Nom, SousTitre, Rival");
                Assert.AreEqual("Nom", identite.GetChild(0).name);
                Assert.AreEqual("SousTitre", identite.GetChild(1).name);
                Assert.AreEqual("Rival", identite.GetChild(2).name);
                Assert.AreEqual(ConflitResolvers.NomFamille(cle), identite.GetChild(0).GetComponent<TextMeshProUGUI>().text, cle + " : le nom ne bouge pas (D4)");
                var tmp = identite.GetChild(2).GetComponent<TextMeshProUGUI>();
                Assert.IsTrue(tmp.gameObject.activeInHierarchy && tmp.color.a > 0f, cle + " : la ligne rival est montée et visible");
            }

            // Les mots différés (saturation, route, trophique) ne se rendent PAS : ni la valeur servie, ni un mot déduit.
            foreach (string t in ecran.RenderedTexts)
                foreach (string brut in new[] { "trained", "fractured", "suppressing", "suppressed", "saturation", "trophic" })
                    StringAssert.DoesNotContain(brut, t, "une bande dont le mot est différé ne s'affiche pas");
        }

        /// <summary>㉙-1 (juge visuel du 21/12) : la ligne rival tient sur UNE ligne, et le compte de droite (« Visites ») aussi — LU sur le rendu (`textInfo.lineCount`
        /// après la mise en page), jamais sur un réglage. La maquette (cadres 59-66) a UNE ligne à droite sur les 4 cartes ; au juge du 21/12, les lignes
        /// rival longues gonflaient la préférée d'`Identite` et faisaient rogner le compte à 2 lignes. Les mots servis sont intacts (rien d'élidé).
        /// Contrôle positif de l'instrument : le même texte, dans une boîte étroite qui ENVELOPPE, se lit sur ≥ 2 lignes.</summary>
        [UnityTest]
        public IEnumerator EcranConflitRivaux_LaLigneRivalEtLeCompteDeDroite_TiennentChacunSurUneLigne()
        {
            var ecran = MonterEcran();
            ecran.RendrePourTest(
                new GetLieutenantsResponseDto { lieutenants = new LieutenantRowDto[0] },
                new GetEngagementsResponseDto { engagements = new EngagementDto[0] },
                Rivaux());
            yield return null;
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)RacineEcran().transform);
            Canvas.ForceUpdateCanvases();
            yield return null;

            foreach (string cle in ConflitResolvers.DomaineFamilles)
            {
                Transform famille = RacineEcran().transform.Find("Corps/Contenu/Table/Famille_" + cle);
                Assert.IsNotNull(famille, cle + " : rangée introuvable");
                TextMeshProUGUI rival = famille.Find("Identite/Rival").GetComponent<TextMeshProUGUI>();
                TextMeshProUGUI visites = famille.Find("Compte/Visites").GetComponent<TextMeshProUGUI>();
                rival.ForceMeshUpdate();
                visites.ForceMeshUpdate();
                Assert.AreEqual(1, rival.textInfo.lineCount, cle + " : la ligne rival « " + rival.text + " » doit tenir sur UNE ligne");
                Assert.IsFalse(rival.isTextTruncated, cle + " : la ligne rival tient en entier — réduite, pas élidée (« " + rival.text + " »)");
                Assert.AreEqual(1, visites.textInfo.lineCount, cle + " : le compte de droite (« " + visites.text + " ») reste sur UNE ligne, comme en maquette");
            }

            var controle = new GameObject("ControleLignes", typeof(RectTransform));
            controle.transform.SetParent(RacineEcran().transform, false);
            ((RectTransform)controle.transform).sizeDelta = new Vector2(80f, 400f);
            TextMeshProUGUI tmp = controle.AddComponent<TextMeshProUGUI>();
            tmp.font = MafiaCleanCity.Theme.DesignTokens.Current.primaryFont;
            tmp.fontSize = 20f;
            tmp.enableWordWrapping = true;
            tmp.text = ConflitResolvers.LigneRival(Rivaux().rivals[1]);
            tmp.ForceMeshUpdate();
            Assert.GreaterOrEqual(tmp.textInfo.lineCount, 2, "contrôle positif : l'instrument sait compter une ligne qui enveloppe");
            Object.Destroy(controle);
        }

        /// <summary>Le mot le plus long de l'indicateur (`supply_lines_thin`) est indépendant de la tension et vaut pour les 4 familles : les 12 couples tiennent
        /// sur UNE ligne, sans élision, et le compte de droite (sa phrase la plus longue : aucun envoi rentré) aussi. Aucune famille choisie.</summary>
        [UnityTest]
        public IEnumerator EcranConflitRivaux_ApprovisionnementQuiFaiblit_TientSurUneLigne_QuatreFamillesTroisTensions()
        {
            var ecran = MonterEcran();
            foreach (string bande in new[] { "silent", "mounting", "crushing" })
            {
                var rangees = new List<RivalRowDto>();
                foreach (string cle in ConflitResolvers.DomaineFamilles) rangees.Add(Rangee(cle, "supply_lines_thin", bande));
                ecran.RendrePourTest(
                    new GetLieutenantsResponseDto { lieutenants = new LieutenantRowDto[0] },
                    new GetEngagementsResponseDto { engagements = new EngagementDto[0] },
                    new GetRivauxResponseDto { rivals = rangees.ToArray() });
                yield return null;   // les rangées du rendu précédent sont détruites en fin de frame
                Canvas.ForceUpdateCanvases();
                LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)RacineEcran().transform);
                Canvas.ForceUpdateCanvases();
                yield return null;
                yield return null;   // la seconde passe d'`AjusterLesLignesRival`

                foreach (RivalRowDto rangee in rangees)
                {
                    string cas = rangee.rival_key + " / " + bande;
                    Transform famille = RacineEcran().transform.Find("Corps/Contenu/Table/Famille_" + rangee.rival_key);
                    Assert.IsNotNull(famille, cas + " : rangée introuvable");
                    TextMeshProUGUI rival = famille.Find("Identite/Rival").GetComponent<TextMeshProUGUI>();
                    TextMeshProUGUI visites = famille.Find("Compte/Visites").GetComponent<TextMeshProUGUI>();
                    rival.ForceMeshUpdate();
                    visites.ForceMeshUpdate();
                    Assert.AreEqual(ConflitResolvers.LigneRival(rangee), rival.text, cas + " : la ligne mesurée est celle du couple");
                    Assert.AreEqual(1, rival.textInfo.lineCount, cas + " : la ligne rival « " + rival.text + " » doit tenir sur UNE ligne");
                    Assert.IsFalse(rival.isTextTruncated, cas + " : la ligne rival tient en entier (« " + rival.text + " »)");
                    Assert.AreEqual(1, visites.textInfo.lineCount, cas + " : le compte de droite (« " + visites.text + " ») reste sur UNE ligne");
                }
            }
        }

        /// <summary>Silence honnête : route muette (rivaux null) ⇒ AUCUNE ligne rival, sur les 4 familles, et le reste de la table est
        /// rendu comme avant (le sous-titre est là). Rangée absente, valeurs vides, slug hors domaine ⇒ rien, jamais la valeur machine.</summary>
        [UnityTest]
        public IEnumerator EcranConflitRivaux_RouteMuetteOuRangeeSansMot_AucuneLigne()
        {
            var ecran = MonterEcran();
            ecran.RendrePourTest(
                new GetLieutenantsResponseDto { lieutenants = new LieutenantRowDto[0] },
                new GetEngagementsResponseDto { engagements = new EngagementDto[0] });   // rivaux : omis ⇒ null
            yield return null;
            foreach (string cle in ConflitResolvers.DomaineFamilles)
            {
                Assert.IsNull(TexteDe(ecran, "Famille_" + cle, "Rival"), cle + " : route muette ⇒ aucune ligne rival");
                Assert.IsNotNull(TexteDe(ecran, "Famille_" + cle, "SousTitre"), cle + " : le reste de la table est rendu");
                Assert.AreEqual(2, RacineEcran().transform.Find("Corps/Contenu/Table/Famille_" + cle + "/Identite").childCount, cle + " : Nom + SousTitre seuls");
            }
            foreach (string t in ecran.RenderedTexts) StringAssert.DoesNotContain("ils marchent", t);

            // Des rangées partielles : coil valeurs vides, tarcum slug machine, iron_throat sans rangée, saltline tension seule.
            ecran.RendrePourTest(
                new GetLieutenantsResponseDto { lieutenants = new LieutenantRowDto[0] },
                new GetEngagementsResponseDto { engagements = new EngagementDto[0] },
                new GetRivauxResponseDto
                {
                    rivals = new[]
                    {
                        Rangee("coil", "", ""),
                        Rangee("tarcum", "unknown_pas_vu", "unknown_pas_vue"),
                        Rangee("saltline", "", "mounting"),
                        null,
                    },
                });
            yield return null;
            Assert.IsNull(TexteDe(ecran, "Famille_coil", "Rival"), "valeurs vides ⇒ rien");
            Assert.IsNull(TexteDe(ecran, "Famille_tarcum", "Rival"), "slug hors domaine ⇒ rien, jamais la valeur machine");
            Assert.IsNull(TexteDe(ecran, "Famille_iron_throat", "Rival"), "rangée absente ⇒ rien");
            Assert.AreEqual(Attendu("tension", "mounting", "ça monte"), TexteDe(ecran, "Famille_saltline", "Rival"), "un seul mot résolu ⇒ ce mot, sans séparateur");
            foreach (string t in ecran.RenderedTexts) StringAssert.DoesNotContain("unknown_", t);
        }

        [Test]
        public void EcranConflitRivaux_Resolveurs_CouvrentLesDomainesAvecLesMotsDeLaSpec()
        {
            Assert.AreEqual(Attendu("indicateur", "coordinated", "ils marchent au pas"), ConflitResolvers.IndicateurRival("coordinated"));
            Assert.AreEqual(Attendu("indicateur", "holding_reserve", "ils gardent leurs forces"), ConflitResolvers.IndicateurRival("holding_reserve"));
            Assert.AreEqual(Attendu("indicateur", "pressed", "ça les serre"), ConflitResolvers.IndicateurRival("pressed"));
            Assert.AreEqual(Attendu("indicateur", "supply_lines_thin", "leur approvisionnement faiblit"), ConflitResolvers.IndicateurRival("supply_lines_thin"));
            Assert.AreEqual(Attendu("indicateur", "scattered", "ils partent en morceaux"), ConflitResolvers.IndicateurRival("scattered"));
            Assert.AreEqual(Attendu("tension", "silent", "rien ne bouge"), ConflitResolvers.TensionRival("silent"));
            Assert.AreEqual(Attendu("tension", "mounting", "ça monte"), ConflitResolvers.TensionRival("mounting"));
            Assert.AreEqual(Attendu("tension", "crushing", "ça déborde"), ConflitResolvers.TensionRival("crushing"));
            Assert.IsTrue(string.IsNullOrEmpty(ConflitResolvers.IndicateurRival("unknown_x")));
            Assert.IsTrue(string.IsNullOrEmpty(ConflitResolvers.TensionRival(null)));
            Assert.IsNull(ConflitResolvers.LigneRival(null));
            Assert.IsNull(ConflitResolvers.RangeeRival(null, "coil"));
            Assert.IsNull(ConflitResolvers.RangeeRival(new GetRivauxResponseDto { rivals = null }, "coil"));
            Assert.AreEqual("tarcum", ConflitResolvers.RangeeRival(Rivaux(), "tarcum").rival_key);
        }
    }
    /// <summary>㉙ DE BOUT EN BOUT sur la pile (L8, 23/09) — catégorie À PART (`ConflitReel`, pas un préfixe d'`EcranConflit` :
    /// le filtre d'Unity prend par préfixe), pour le lancer seul. Un compte NEUF (jamais un compte gelé) :
    /// signup → session/open (l'octroi d'accueil sème les 4 familles) → GET /v1/me/buildings → recrutement d'un gros bras
    /// (AVANT tout autre geste structurel : il consomme la décision structurelle de la session) → l'écran charge, on choisit
    /// famille, homme et axe, « L’envoyer ce soir » part → « parti chez La Coil ». Puis la PROMESSE de la phrase réseau :
    /// le MÊME corps réémis avec la MÊME Idempotency-Key rend le MÊME engagement, et la liste en compte UN. Contrôle
    /// négatif : une clé NEUVE crée bien un second envoi (le compte sait voir une différence).</summary>
    [Category("ConflitReel")]
    public class ConflitReelPlayModeTests
    {
        private static string BaseUrl => MafiaCleanCity.AdresseDuBack.Url;   // la source du shell (garde de classe, 26/09)
        private static int callsignSeq;
        private string token;
        private GameObject hostGo;

        /// <summary>La session du compte neuf se ferme TOUJOURS, même sur un rouge (patron `OuvrirJoueurFrais`).</summary>
        [UnityTearDown]
        public IEnumerator FermerLaSession()
        {
            if (!string.IsNullOrEmpty(token)) yield return FermerSession();
            token = null;
        }

        [SetUp] public void EpinglerLeFrancais() => MafiaCleanCity.I18n.I18nCatalog.EpinglerLaLangue("fr");

        [TearDown]
        public void Fermer()
        {
            if (hostGo != null) Object.DestroyImmediate(hostGo);
            GameObject reste = GameObject.Find("ConflitRoot");
            while (reste != null) { Object.DestroyImmediate(reste); reste = GameObject.Find("ConflitRoot"); }
            MafiaCleanCity.I18n.I18nCatalog.Oublier();
            MafiaCleanCity.I18n.I18nCatalog.LeverLEpingle();
            MafiaCleanCity.I18n.I18nCatalog.LocaleVoulue = "en";
        }

        private IEnumerator FermerSession()
        {
            using (var req = new UnityEngine.Networking.UnityWebRequest(BaseUrl + "/v1/session/close", "POST"))
            {
                req.uploadHandler = new UnityEngine.Networking.UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes("{}"));
                req.downloadHandler = new UnityEngine.Networking.DownloadHandlerBuffer();
                req.SetRequestHeader("Content-Type", "application/json");
                MafiaCleanCity.ClientHttp.Authentifier(req, token);
                MafiaCleanCity.ClientHttp.Idempotent(req);
                yield return req.SendWebRequest();
            }
        }

        [UnityTest]
        public IEnumerator ConflitReel_UnGrosBrasRecrute_LEnvoiPart_EtLaMemeCleNeLeFaitPasPartirDeuxFois()
        {
            // 1. Un compte neuf, sa session (l'octroi d'accueil), ses bâtiments.
            string err = null;
            yield return new AuthClient { BaseUrl = BaseUrl }.SignUp(SeederSupport.SafeCallsign("conflitreel", ref callsignSeq),
                "screen-conflit-pw", t => token = t, e => err = e);
            Assert.IsNull(err, "signup refusé (code et message dans le journal du back ; l'identité ne s'écrit pas ici)");
            Assert.IsNotNull(token);
            bool ouverte = false;
            yield return new MafiaCleanCity.Shell.SessionClient { BaseUrl = BaseUrl }.OpenSession(token, "conflit-reel-1.0.0",
                _ => ouverte = true, (c, m) => err = $"session/open {c} {m}");
            Assert.IsTrue(ouverte, err);

            MafiaCleanCity.Shell.BatimentPossedeDto[] batiments = null;
            yield return new MafiaCleanCity.Shell.MesBatimentsClient { BaseUrl = BaseUrl }.Lire(token, b => batiments = b,
                (c, m) => err = $"me/buildings {c} {m}");
            Assert.IsNotNull(batiments, err);
            string batiment = null;
            foreach (var b in batiments) if (!string.IsNullOrEmpty(b.operational_type)) { batiment = b.building; break; }
            Assert.IsNotNull(batiment, "l'octroi d'accueil n'a posé aucun bâtiment opérationnel");

            // 2. Le gros bras, AVANT tout autre geste structurel.
            string grosBras = null;
            yield return new MafiaCleanCity.Operational.Lieutenant.LieutenantClient { BaseUrl = BaseUrl }.Recruit(
                "MUSCLE", batiment, null, token, id => grosBras = id, (c, m) => err = $"recrutement {c} {m}");
            Assert.IsNotNull(grosBras, err);

            // 3. L'écran : il voit le gros bras, on choisit, « L’envoyer ce soir » part.
            hostGo = new GameObject("ConflitScreen", typeof(RectTransform));
            var ecran = hostGo.AddComponent<ConflitScreenController>();
            ecran.SetToken(token);
            yield return ecran.Charger();
            Assert.AreEqual(1, ecran.MuscleLieutenants.Count, "le gros bras recruté est choisissable");
            ecran.ChoisirFamille("coil");
            ecran.ChoisirLieutenant(grosBras);
            ecran.ChoisirAxe("finance");
            Assert.IsTrue(ecran.EnvoiPossible);
            string cle = null;
            ecran.EnvoyerLeCoup();   // le geste du bouton
            float fin = Time.realtimeSinceStartup + 20f;
            while (!ecran.DernierEnvoiOk && ecran.DerniereClasseDeRefus == null && Time.realtimeSinceStartup < fin) yield return null;
            Assert.IsTrue(ecran.DernierEnvoiOk, $"l'envoi n'est pas parti : classe {ecran.DerniereClasseDeRefus}, {ecran.DerniereErreur}");
            cle = ecran.DerniereCleDIdempotence;
            string engagement = ecran.DernierEngagementId;
            Assert.IsFalse(string.IsNullOrEmpty(engagement), "`engagement_id` rendu par le POST");
            // Le rechargement suit le succès : attendre que la liste RELUE porte l'envoi (l'ancienne, vide, reste lisible avant).
            fin = Time.realtimeSinceStartup + 20f;
            while ((ecran.DernierChargementEngagements?.engagements?.Length ?? 0) == 0 && Time.realtimeSinceStartup < fin) yield return null;
            Assert.AreEqual(1, ecran.DernierChargementEngagements?.engagements?.Length, "un envoi dans la liste");
            Assert.AreEqual("scheduled", ecran.DernierChargementEngagements.engagements[0].status);
            // Le rendu suit la relecture d'UNE frame (`Charger` : RechargerEngagements → yield → AppliquerEtat) — mesuré au créneau
            // du 23/09 : lue trop tôt, la liste des textes était encore celle d'avant l'envoi. On attend le RENDU, pas la donnée.
            fin = Time.realtimeSinceStartup + 10f;
            while (!System.Linq.Enumerable.Contains(ecran.RenderedTexts, "Ce qui est en cours") && Time.realtimeSinceStartup < fin) yield return null;
            CollectionAssert.Contains(ecran.RenderedTexts, "Ce qui est en cours");

            // 4. La promesse : même corps + même clé ⇒ le MÊME engagement, et toujours UN dans la liste.
            var client = new ConflitClient { BaseUrl = BaseUrl };
            var corps = new PostEngagementsBody { lieutenant_id = grosBras, target_rival_key = "coil", target_holding_id = "finance" };
            PostEngagementsResponseDto rejeu = null;
            yield return client.PostEngagements(token, corps, r => rejeu = r, (c, a, m) => err = $"rejeu {c} {a}", cle);
            Assert.IsNotNull(rejeu, err);
            Assert.AreEqual(engagement, rejeu.engagement_id, "la même clé REJOUE la réponse, elle ne réexécute pas");
            GetEngagementsResponseDto liste = null;
            yield return client.GetEngagements(token, l => liste = l, (c, m) => err = $"GET {c}");
            Assert.AreEqual(1, liste?.engagements?.Length, "« il ne partira pas deux fois » : un seul engagement");

            // 5. Contrôle négatif : une clé NEUVE, le même corps ⇒ un second envoi, que le compte voit.
            PostEngagementsResponseDto second = null;
            yield return client.PostEngagements(token, corps, r => second = r, (c, a, m) => err = $"second {c} {a}", null);
            Assert.IsNotNull(second, err);
            Assert.AreNotEqual(engagement, second.engagement_id);
            liste = null;
            yield return client.GetEngagements(token, l => liste = l, (c, m) => err = $"GET {c}");
            Assert.AreEqual(2, liste?.engagements?.Length, "une clé neuve fait partir un second envoi : le compte sait le voir");
        }
    }
}
