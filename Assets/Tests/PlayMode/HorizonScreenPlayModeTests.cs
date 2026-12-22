using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.TestTools;
using MafiaCleanCity.CityMap;   // REUSE AuthClient (signin)
using MafiaCleanCity.Operational;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Operational.Tests
{
    /// <summary>screen_c6 « Horizon » — squelette de suite généré par Tools/nouvel-ecran.py.
    ///
    /// ⛔ CE QUE CE SQUELETTE COUVRE : le montage structurel (CanvasRenderer, MaskableGraphic) et
    /// la capture pour le juge visuel. ⛔ CE QU'IL NE COUVRE PAS, et c'est // MÉTIER ICI partout
    /// où il manque : le PARCOURS joueur qui atteint cet écran (doctrine 4-couches, `CLAUDE.md`
    /// § « quatre couches ») — signup → `session/open` → la route, jamais un seed SQL sans le
    /// dire dans le nom du test. Le patron complet est `ReputationScreenPlayModeTests` (㊲,
    /// `pilote-B`) : `OuvrirJoueurFrais()` (signup + `session/close` défensif + lecture d'un
    /// lieutenant du kit de départ) — à adapter ici selon ce que `GetMetaHorizonFeed` exige
    /// réellement comme précondition.</summary>
    // ⛔ `ScreenC6` est posée TEST PAR TEST, pas sur la classe (lot de classe du 2026-09-24) : posée sur la classe, elle emportait la
    // capture (Cliche…) avec l'écran — une capture exige l'identité de capture et écrit des PNG. La capture ne porte que sa catégorie.
    public class HorizonScreenPlayModeTests
    {
        private static string BaseUrl => MafiaCleanCity.AdresseDuBack.Url;   // la source du shell (garde de classe, 26/09)
        private GameObject hostGo;

        [TearDown]
        public void TearDown()
        {
            MafiaCleanCity.CityMap.DemoIdentityResolver.SortirModeCapture(GetType().Name);   // mode capture levé en fin de test (voie 1, 22/09)
            GameObject reste = GameObject.Find("HorizonRoot");
            while (reste != null) { Object.DestroyImmediate(reste); reste = GameObject.Find("HorizonRoot"); }
            if (hostGo != null) Object.Destroy(hostGo);
            hostGo = null;
        }

        /// <summary>La racine RÉELLE de l'écran n'est PAS `hostGo` : hors shell, le contrôleur
        /// découvre un Canvas et bâtit dessous (patron ㊲, ligne pour ligne). Chercher
        /// `hostGo.GetComponentsInChildren` rendrait ZÉRO en silence.</summary>
        private GameObject RacineEcran()
        {
            GameObject r = GameObject.Find("HorizonRoot");
            Assert.IsNotNull(r, "HorizonRoot introuvable : le contrôleur n'a pas construit sa " +
                                "mise en page (ni sous mountParent, ni sous un Canvas découvert)");
            return r;
        }

        private HorizonScreenController MonterEcran()
        {
            hostGo = new GameObject("HorizonScreen", typeof(RectTransform));
            var ecran = hostGo.AddComponent<HorizonScreenController>();
            return ecran;
        }

        // ═══ 1. GARDE STRUCTURELLE — ne lit aucun pixel, ne dépend d'aucune résolution ═══════

        /// <summary>⛔ TOUT `Graphic` PORTE SON `CanvasRenderer`, et TOUT Graphic sous ce fond
        /// est `MaskableGraphic` (donc masquable par un futur `Mask` parent) — patron ㊲, garde
        /// structurelle AVANT toute garde de valeur (c'est celle qui a fermé la classe
        /// "occlusion par fratrie" en 12 lignes là où 4 tours de gardes pixel n'y voyaient rien).
        ///
        /// ⚠️ Anti-vacuité : `AddComponent<HorizonScreenController>()` seul construit déjà le
        /// fond de `BuildLayout()` (appelé depuis `Awake()`), donc CETTE garde mord même sur le
        /// squelette non rempli — au moins 1 Graphic (le fond). Une fois le MÉTIER ICI de
        /// `BuildLayout()` rempli, relever le plancher `Assert.Greater(comptes, 1, ...)` vers une
        /// valeur qui reflète le contenu réel (㊲ l'a posé à 10).</summary>
        [UnityTest]
        [Category("ScreenC6")]
        public IEnumerator ScreenC6S1_ToutGraphic_PorteSonCanvasRenderer()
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

            Assert.Greater(comptes, 0,
                "0 Graphic dans l'arbre — l'écran n'a pas été construit, la garde suivante " +
                "serait vraie À VIDE");
            Assert.IsEmpty(sansRenderer,
                "des Graphic sans CanvasRenderer ne dessinent RIEN, en silence : " +
                string.Join(", ", sansRenderer));
            Assert.IsEmpty(nonMaskable,
                "des Graphic non-MaskableGraphic ignoreraient tout Mask parent (un `Graphic` nu " +
                "dérivé sur mesure, jamais `UnityEngine.UI.Image`/`TextMeshProUGUI`) : " +
                string.Join(", ", nonMaskable));
        }

        // ═══ 2. CAPTURE pour le juge visuel ⊥ — deux résolutions ══════════════════════════════

        /// <summary>Patron ㊲ (`CapturerA`) : bascule le Canvas en `ScreenSpaceCamera` sur une
        /// `RenderTexture` de la taille CIBLE (le batchmode reste bloqué à 640 de large — capturer
        /// une résolution qu'on n'a pas passe par la caméra, pas par `-screen-width`), reconstruit
        /// le layout APRÈS la bascule (sinon on photographie une géométrie calculée pour 640), et
        /// cadre l'ortho sur le rect RÉEL du canvas (pas sur la résolution demandée : le
        /// CanvasScaler change les unités).
        ///
        /// ⚠️ `Canvas.scaleFactor` lu la frame de la création rend 1,0 — plausible et faux, d'où
        /// les `yield return null` avant tout rendu.
        ///
        /// ⛔⛔ CHARGÉE PAR LE RÉSEAU, SUR LE COMPTE DU RUN — dette c6 de l'atelier
        /// (RECAPTURE-2026-09-22 §5a-1). Cette capture montait l'écran SANS jeton et SANS `Charger()` :
        /// ses planches `screen_c6_1080x{1920,2400}.png` montraient la coquille (le titre, trois « — »,
        /// rien d'autre) sous un nom qui ne le disait pas, et le juge r1 les a reçues comme « l'écran ».
        /// ⇒ Elle charge désormais comme ScreenC6C2 (règle d'identité du résolveur, garde `/v1/me`, puis
        ///   `Charger()`), et ne photographie que ce qu'un corps servi a RÉELLEMENT dessiné.
        /// ⚠️ ÉTAT VIDE ⇒ EN ATTENTE, PAS ROUGE (patron `Capture_EcranExceptions_FileVide_SousChrome`) :
        ///   sans carte, la planche serait l'état vide, que ScreenC6C2 prend déjà sous son nom
        ///   `_etat-vide_` — et une image `screen_c6_…` qui montre le vide mentirait (voir ScreenC6C2).
        ///   Le test s'ignore avec sa raison, n'écrit aucun PNG, et se réarme seul le jour où le compte
        ///   porte une carte. (TD-408 : au plus UNE carte peut être surfacée, pour tout joueur.)
        /// Catégorie propre `PhotoScreenC6` (préfixe `Photo`, gabarit de ㊳ : `Capture<Écran>` serait
        /// emporté par une demande de `Capture`). La classe porte `ScreenC6`, qui couvre déjà cette
        /// méthode : ne pas la répéter ici.</summary>
        [UnityTest, Category("Capture"), Category("ClicheC6")]
        public IEnumerator ScreenC6C1_CapturerPourLeJugeVisuel_DeuxResolutions()
        {
            var auth = new AuthClient { BaseUrl = BaseUrl };
            string token = null, err = null;
            var (idCapture, mdpCapture) = MafiaCleanCity.Shell.Tests.CaptureSousShell.IdentiteDeCaptureOuEchoue("screen_c6");
            yield return auth.SignIn(idCapture, mdpCapture, t => token = t, e => err = e);
            Assert.IsNull(err, $"connexion au compte de capture « {idCapture} » échouée : {err}");
            yield return MafiaCleanCity.Shell.Tests.CaptureSousShell.IdentiteConnecteeOuEchoue(token, idCapture, "screen_c6");

            HorizonScreenController ecran = MonterEcran();
            ecran.SetToken(token);
            yield return null;
            yield return ecran.Charger();
            yield return null;   // les enfants que `RendreCartes` détruit ne partent qu'en fin de frame

            // Le vide RENDU et le vide SUBI ont la même image (patron ㊴).
            Assert.IsNull(ecran.DerniereErreur,
                $"la route a échoué (code {ecran.DernierCodeErreur} — {ecran.DerniereErreur}) : la capture " +
                "montrerait l'écran d'indisponibilité, pas l'horizon");
            Assert.IsNotNull(ecran.DernierChargement, "aucun corps reçu — rien à photographier");

            int servies = 0;
            foreach (HorizonCardDto c in ecran.DernierChargement.cards ?? new HorizonCardDto[0])
                if (c != null) servies++;
            Debug.Log($"[CAPTURE-ETAT] screen_c6 : {servies} carte(s) servie(s) · progression " +
                      (ecran.DerniereProgression == null
                          ? "ABSENTE" : $"palier {ecran.DerniereProgression.vocabulary_tier}"));
            if (servies == 0)
                Assert.Ignore("le compte de capture ne porte aucune carte : la planche serait l'état VIDE, " +
                    "que ScreenC6C2 prend déjà sous son nom `_etat-vide_`. Rien à photographier sous " +
                    "`screen_c6_…` — cette planche se prendra seule le jour où le compte portera une carte.");

            // ⛔ LA GARDE « CONTENU RÉELLEMENT RENDU » — sur l'ARBRE, pas sur le corps : un corps reçu ne
            // prouve pas que l'écran l'a dessiné. Chaque clause est fausse sur la coquille que cette
            // capture photographiait (sous-titre vide, compteurs à « — », liste vide, aucune échelle).
            Assert.IsNotNull(ecran.DerniereProgression,
                "`/v1/progression` n'a pas répondu : l'écran reste entier (contrat non fatal), mais la " +
                "planche le montrerait SANS son échelle, et le juge lirait l'absence comme la mise en page");
            GameObject racine = RacineEcran();
            var titresVides = new List<string>();
            int cartesDessinees = 0, barreaux = 0, compteursVides = 0;
            bool messageVide = false;
            string sousTitre = null;
            foreach (Transform tr in racine.GetComponentsInChildren<Transform>(true))
            {
                if (tr.name.StartsWith("Carte_"))
                {
                    cartesDessinees++;
                    Transform t = tr.Find("Titre");
                    TMPro.TextMeshProUGUI titre = t == null ? null : t.GetComponent<TMPro.TextMeshProUGUI>();
                    if (titre == null || string.IsNullOrWhiteSpace(titre.text)) titresVides.Add(tr.name);
                }
                else if (tr.name == "MessageVide") messageVide = true;
            }
            foreach (TMPro.TextMeshProUGUI t in racine.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true))
            {
                if (t.name.StartsWith("Barreau")) barreaux++;
                else if (t.name == "SousTitre") sousTitre = t.text;
                else if (t.name == "Nombre" && (string.IsNullOrWhiteSpace(t.text) || t.text == "—")) compteursVides++;
            }
            Assert.AreEqual(servies, cartesDessinees,
                $"{servies} carte(s) servie(s), {cartesDessinees} dessinée(s) : la planche ne montrerait pas le corps reçu");
            Assert.IsEmpty(titresVides, "des cartes sans titre dessiné : " + string.Join(", ", titresVides));
            Assert.IsFalse(messageVide, "le message de l'état vide est dessiné alors que des cartes sont servies");
            Assert.IsFalse(string.IsNullOrWhiteSpace(sousTitre),
                "le sous-titre est vide : `AppliquerEtat` n'a pas tourné, c'est la coquille");
            // UN seul « — » attendu : « déjà prises », que le flux ne sert pas (il ne rend aucune carte prise). Les deux autres à « — » = la coquille.
            Assert.AreEqual(1, compteursVides,
                $"{compteursVides} compteur(s) à « — » au lieu du seul « déjà prises » : la coquille, ou un faux « 00 » revenu");
            Assert.AreEqual(4, barreaux, $"l'échelle doit poser ses 4 barreaux (2, 3, 4, 5) — vus : {barreaux}");

            yield return CapturerA(1080, 1920, "Assets/Screenshots/screen_c6_1080x1920.png");
            yield return CapturerA(1080, 2400, "Assets/Screenshots/screen_c6_1080x2400.png");
        }

        /// <summary>㊱ — capture de l'ÉTAT VIDE, chargé par le vrai chemin réseau.
        ///
        /// ⚠️ Le nom du fichier porte `_etat-vide_` et ce n'est pas décoratif : cet écran est un
        /// écran de LISTE et la liste est vide. Rangée sans ce mot, la capture serait relue plus
        /// tard comme « l'écran ㊱ », et son cadre vide passerait pour la mise en page voulue.
        ///
        /// ⛔ Pourquoi cet état n'est pas un accident du compte de démo — mesuré par la session
        /// back (sha `e8fce99f`, TD-408) : les 4 capacités vivantes du catalogue portent toutes
        /// `CURRENT_VOCAB_TIER_IS`, une ÉGALITÉ. Un joueur est à un seul palier à la fois, donc
        /// **au plus UNE carte** peut être surfacée — pour aucun joueur, jamais. La maquette
        /// dessine une liste que le back ne peut pas produire. Ça ne se corrige ni par un seed ni
        /// par un réglage : c'est un arbitrage produit, remonté avec l'écran.
        /// ⇒ Cette capture est donc la photo de ce que le jeu produit AUJOURD'HUI, et non celle
        ///   de l'écran qu'on vient voir. `predicate_regressed`, le champ qui porte ㊱, n'a ici
        ///   aucune carte où s'afficher.
        ///
        /// ⛔ On charge par `SignIn` + `Charger()` — PAS par `RendrePourTest`. Un corps fabriqué
        /// prouverait ce que l'écran fait d'un corps, jamais que le serveur l'émet : la capture
        /// perdrait exactement la propriété qui la rend opposable.</summary>
        [UnityTest, Category("Capture"), Category("CaptureHorizon")]
        public IEnumerator ScreenC6C2_CapturerEtatVide_ChargeParLeReseau()
        {
            var auth = new AuthClient { BaseUrl = BaseUrl };
            string token = null, err = null;
            // identité : la règle UNIQUE du résolveur (paire de capture, sinon démo) — plus de littéraux
            // (DA, RECAPTURE-2026-09-22 §5.2) ; le compte photographié est celui que le RUN exporte.
            var (idCapture, mdpCapture) = MafiaCleanCity.Shell.Tests.CaptureSousShell.IdentiteDeCaptureOuEchoue("screen_c6_horizon_etat-vide");
            yield return auth.SignIn(idCapture, mdpCapture, t => token = t, e => err = e);
            Assert.IsNull(err, $"connexion au compte de capture « {idCapture} » échouée : {err}");
            yield return MafiaCleanCity.Shell.Tests.CaptureSousShell.IdentiteConnecteeOuEchoue(token, idCapture, "screen_c6_horizon_etat-vide");

            HorizonScreenController ecran = MonterEcran();
            ecran.SetToken(token);
            yield return null;
            yield return ecran.Charger();
            yield return null;

            // ⛔ Le vide RENDU et le vide SUBI ont la même image. Sans ces deux gardes, une panne
            // réseau produirait une capture identique et je la publierais comme un état du jeu.
            Assert.IsNull(ecran.DerniereErreur,
                $"la route a échoué (code {ecran.DernierCodeErreur}) : cette capture montrerait " +
                "un écran d'indisponibilité, pas l'état vide");
            Assert.IsNotNull(ecran.DernierChargement,
                "aucun corps reçu : le vide affiché ne serait pas celui du serveur");
            int cartes = ecran.DernierChargement.cards == null ? 0 : ecran.DernierChargement.cards.Length;
            Assert.AreEqual(0, cartes,
                $"le compte porte {cartes} carte(s) : ce n'est plus l'état vide, il faut renommer " +
                "la capture — une image nommée `_etat-vide_` qui montre des cartes ment deux fois.");

            yield return CapturerA(1080, 2400,
                "Assets/Screenshots/screen_c6_horizon_etat-vide_1080x2400.png");
            // ⛔ LA SECONDE RÉSOLUTION N'EST PAS UN DOUBLON, ET SON ABSENCE EST UNE CLASSE.
            //    Mesuré le 2026-09-07 sur `Assets/Tests/PlayMode` : **11 captures rendent DEUX
            //    résolutions, 37 n'en rendent qu'une** — dont celle-ci. ⚠️ Les 37 ne sont pas 37
            //    défauts : les planches « sous chrome » de `VuePrincipaleCapturePlayModeTests`
            //    sont délibérément uniques, et mon balayage ne sait pas distinguer « devrait en
            //    avoir deux » de « n'en veut qu'une ». **C'est une population nommée, pas un
            //    verdict.**
            //    ⇒ Ici elle est due : l'état VIDE est exactement celui où la hauteur décide de ce
            //      qu'on voit. Le 2400 ouvre 232 px au-dessus du cadre que le 1920 n'ouvre pas —
            //      mesuré sur ㊲, où le même écart rendait un manque invisible à 1920 et béant à
            //      2400. *La résolution ne crée pas le défaut, elle le rend visible.*
            yield return CapturerA(1080, 1920,
                "Assets/Screenshots/screen_c6_horizon_etat-vide_1080x1920.png");

        }

        /// <summary>Délègue au support partagé : la garde posée là vaut pour tous les écrans
        /// capturés hors shell, celle qui vivait ici ne protégeait que ㊱.</summary>
        private IEnumerator CapturerA(int largeur, int hauteur, string chemin)
        {
            GameObject racine = RacineEcran();
            Canvas canvas = racine.GetComponentInParent<Canvas>();
            yield return MafiaCleanCity.Tests.CaptureSupport.CapturerCanvas(
                canvas, (RectTransform)racine.transform, largeur, hauteur, chemin);
            MafiaCleanCity.Tests.CaptureSupport.GarderLaCapture(chemin);
        }

        // ═══ 3. LE BLOC DE PROGRESSION (TD-408) — sur des états FABRIQUÉS ════════════════════

        /// <summary>Les textes de l'échelle, dans l'ordre de l'arbre.</summary>
        private static List<string> BarreauxAffiches(GameObject racine)
        {
            var vus = new List<string>();
            foreach (TMPro.TextMeshProUGUI t in racine.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true))
                if (t.name.StartsWith("Barreau") || t.name == "EtatCourant" || t.name == "EtatSuivant")
                    vus.Add(t.text);
            return vus;
        }

        /// <summary>⛔ POURQUOI CE TEST EXISTE ALORS QU'UNE CAPTURE EXISTE DÉJÀ : le compte de
        /// démo est au palier 1, et une capture ne montrera donc JAMAIS qu'un seul état de
        /// l'échelle — celui où aucun barreau n'est franchi. Les trois autres crans
        /// (franchi / courant / suivant) ne sont atteignables qu'en fabriquant l'état.
        /// ★ C'est le pendant exact de la leçon du jour sur ⑨ : une garde ne mesure que ce
        ///   qu'on lui présente. Ici c'est l'ÉTAT, pas l'écran, qui manquait à la population.</summary>
        [UnityTest]
        [Category("ScreenC6")]
        public IEnumerator ScreenC6S3_LEchelle_MarqueLeCourant_EtGriseLesFranchis()
        {
            HorizonScreenController ecran = MonterEcran();
            yield return null;

            // Palier courant 3 : les barreaux 2 sont franchis, 3 est le courant, 4 le suivant.
            ecran.RendrePourTest(new GetMetaHorizonFeedResponseDto { cards = new HorizonCardDto[0] },
                new Exceptions.ProgressionDto
                {
                    vocabulary_tier = 3,
                    next_tier = 4,
                    progress_to_next = "IN_PROGRESS",
                });
            yield return null;

            List<string> vus = BarreauxAffiches(RacineEcran());
            Assert.AreEqual(6, vus.Count,
                $"4 barreaux + l'état du courant + la ligne du suivant attendus, vus : " +
                $"[{string.Join(" | ", vus)}]");

            Assert.IsTrue(vus[0].StartsWith("✓"),
                $"le palier 2 est DERRIÈRE le palier courant 3 : il doit être marqué franchi — « {vus[0]} »");
            Assert.IsTrue(vus[1].StartsWith("▸"),
                $"le palier 3 EST le palier courant : il doit être marqué — « {vus[1]} »");

            // ⛔ LA BANDE SUIT LE PALIER COURANT, PAS LE SUIVANT — mesuré dans
            // `progression.projection.service.ts` : `progress_to_next` décrit le palier DÉJÀ
            // ATTEINT malgré son nom, et vaut `UNLOCKED` pour toujours dès le palier 2. Ce test
            // assertait le contraire et validait donc un écran qui MENTAIT.
            Assert.IsTrue(vus[2].Contains("commencé"),
                $"la bande doit se lire sous le palier COURANT — « {vus[2]} »");
            Assert.IsTrue(vus[3].StartsWith("·"),
                $"le palier 4 est devant : ni franchi ni courant — « {vus[3]} »");

            // ⚠️ Et sous le suivant, AUCUNE promesse : ce qui manque pour l'atteindre est un
            // prédicat de capacité que le back ne projette pas sur la surface joueur.
            // 0bd5d3d8 (22/09, lot C) a réécrit la ligne « le serveur ne dit pas… » en « on ne sait pas encore ce qui manque pour y
            // arriver » sans rebaser cette assertion : rouge depuis. L'intention est la même — dire qu'on ne sait pas.
            Assert.IsTrue(vus[4].Contains("ne sait pas"),
                $"sous le palier suivant l'écran doit dire qu'il ne sait pas, jamais promettre " +
                $"une marche proche — « {vus[4]} »");
            foreach (string ligne in vus)
                Assert.IsFalse(ligne.Contains("à portée"),
                    $"« à portée » sous un palier promet une proximité qu'aucune donnée ne " +
                    $"soutient — c'est le décor que cet écran démonte — « {ligne} »");
        }

        /// <summary>⛔ Le contrat NON FATAL, éprouvé : `/v1/progression` peut tomber, et ㊱
        /// existait avant elle. Une échelle absente est un manque ; un écran blanc est une panne.
        /// ⚠️ Ce test vaut surtout par ce qu'il interdit : « pas d'échelle » ne doit jamais
        /// devenir « pas d'écran ».</summary>
        [UnityTest]
        [Category("ScreenC6")]
        public IEnumerator ScreenC6S3_ProgressionAbsente_NeCasseRien()
        {
            HorizonScreenController ecran = MonterEcran();
            yield return null;

            ecran.RendrePourTest(new GetMetaHorizonFeedResponseDto { cards = new HorizonCardDto[0] }, null);
            yield return null;

            Assert.IsEmpty(BarreauxAffiches(RacineEcran()),
                "sans progression, AUCUN barreau ne doit être dessiné — une échelle inventée à " +
                "partir de rien vaudrait moins que pas d'échelle");
            Assert.Greater(RacineEcran().GetComponentsInChildren<Graphic>(true).Length, 0,
                "l'écran doit rester entier : l'échec de la seconde route ne l'efface pas");
        }

        /// <summary>⛔ Un cran INCONNU se montre TEL QUEL. Si le back ajoute demain un quatrième
        /// état, un libellé de repli inventé le ferait passer pour compris — et masquerait
        /// justement la chose neuve qu'il faut traiter.
        /// ★ C'est la même règle que la clé nue de la fiche ② : ce qu'on ne sait pas nommer se
        ///   montre brut, pas maquillé.</summary>
        [UnityTest]
        [Category("ScreenC6")]
        public IEnumerator ScreenC6S3_CranInconnu_SeMontreTelQuel()
        {
            HorizonScreenController ecran = MonterEcran();
            yield return null;

            ecran.RendrePourTest(new GetMetaHorizonFeedResponseDto { cards = new HorizonCardDto[0] },
                new Exceptions.ProgressionDto
                {
                    vocabulary_tier = 2, next_tier = 3, progress_to_next = "CRAN_QUI_NEXISTE_PAS",
                });
            yield return null;

            Assert.IsTrue(BarreauxAffiches(RacineEcran()).Exists(t => t.Contains("CRAN_QUI_NEXISTE_PAS")),
                "un cran inconnu doit apparaître brut à l'écran, jamais traduit en un libellé " +
                "de repli qui le ferait passer pour un cas traité");
        }

        // MÉTIER ICI — reste à ajouter les tests de PARCOURS (signup → session/open → la route),
        // patron ㊲ §§ 1/3/5 de ReputationScreenPlayModeTests.
    }
}
