using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;
using MafiaCleanCity.I18n;
using MafiaCleanCity.Operational;
using MafiaCleanCity.Shell;
using MafiaCleanCity.Tests;     // ProductionClickSupport
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Operational.Tests
{
    /// <summary>㊱ « L'horizon » — LES DEUX GESTES DU PIED, « La prendre » / « Plus tard » (spec `horizon-36`, B2-B4).
    ///
    /// Le câblage se prouve PAR LE BOUTON : `ProductionClickSupport.Click(bouton)` ⇒ l'effet (un rechargement du flux), jamais
    /// `PrendreEtRecharger` appelé directement (il court-circuite le bouton). La garde pose son PROPRE `EventSystem` (rien dans la scène
    /// ne l'amorce : `AppShell.EnsureEventSystem` est privée) et le nettoie. ⛔ Jamais `StandaloneInputModule` : sous Input System il lève
    /// à chaque image.
    /// Le back est un écouteur HTTP LOCAL (`AdresseDuBack.PoserPourTest`, patron `AdresseDuBackPlayModeTests`) : le flux et le refus
    /// sont ceux qu'il sert, la mesure est ce que l'ÉCRAN en fait. Il ne prouve pas que le back émet ces corps (A3 de la spec : parcours).
    /// Les comptes (cartes, boutons) se prennent sur `Corps` : le pied en est enfant, `listeRoot` ne porte que les cartes.</summary>
    public class HorizonGestesPlayModeTests
    {
        private GameObject hote;
        private HttpListener ecouteur;
        private readonly List<string> recues = new List<string>();
        private int statutAdopt = 200, statutDefer = 200;
        private string corpsRefus = "";
        private const string FluxVide = "{\"payload\":{\"data\":{\"cards\":[]}}}";
        private string corpsFlux = FluxVide;          // ce que `GET /v1/meta/horizon-feed` SERT
        private string corpsFluxApresDefer = null;    // si non nul : ce que le flux sert APRÈS un report réussi (la carte reportée QUITTE le flux, contrat HORIZON §3)

        [SetUp]
        public void SetUp()
        {
            I18nCatalog.Oublier();   // le repli d'écran est la valeur lue : aucun bundle résiduel d'un test voisin
            statutAdopt = 200; statutDefer = 200; corpsRefus = ""; corpsFlux = FluxVide; corpsFluxApresDefer = null;
            lock (recues) recues.Clear();
        }

        [TearDown]
        public void TearDown()
        {
            AdresseDuBack.Oublier();
            LogAssert.ignoreFailingMessages = false;
            GameObject reste = GameObject.Find("HorizonRoot");
            while (reste != null) { Object.DestroyImmediate(reste); reste = GameObject.Find("HorizonRoot"); }
            if (hote != null) Object.DestroyImmediate(hote);
            hote = null;
            if (ecouteur != null) { try { ecouteur.Close(); } catch (ObjectDisposedException) { } ecouteur = null; }
            I18nCatalog.Oublier();
        }

        // ── l'écouteur local : un « back » à trois routes ─────────────────────────────────────────────────────────

        private static int PortLibre()
        {
            var l = new TcpListener(IPAddress.Loopback, 0);
            l.Start();
            int p = ((IPEndPoint)l.LocalEndpoint).Port;
            l.Stop();
            return p;
        }

        private void Ecouter()
        {
            if (ecouteur == null || !ecouteur.IsListening) return;
            try { ecouteur.BeginGetContext(Recu, null); } catch (Exception) { }
        }

        private void Recu(IAsyncResult ar)
        {
            try
            {
                HttpListenerContext ctx = ecouteur.EndGetContext(ar);
                string route = ctx.Request.Url.AbsolutePath;
                string corps;
                using (var lecteur = new StreamReader(ctx.Request.InputStream, System.Text.Encoding.UTF8)) corps = lecteur.ReadToEnd();
                lock (recues) recues.Add(ctx.Request.HttpMethod + " " + route + " " + corps);
                int statut = 503;   // la progression (seconde route du chargement) : son échec est non fatal, c'est le contrat
                string reponse = "";
                if (ctx.Request.HttpMethod == "POST" && route == "/v1/meta/horizon/adopt") { statut = statutAdopt; reponse = statut == 200 ? "{\"payload\":{\"data\":{}}}" : corpsRefus; }
                else if (ctx.Request.HttpMethod == "POST" && route.StartsWith("/v1/meta/horizon-feed/") && route.EndsWith("/defer")) { statut = statutDefer; reponse = statut == 200 ? "{\"payload\":{\"data\":{}}}" : corpsRefus; if (statut == 200 && corpsFluxApresDefer != null) corpsFlux = corpsFluxApresDefer; }
                else if (ctx.Request.HttpMethod == "GET" && route == "/v1/meta/horizon-feed") { statut = 200; reponse = corpsFlux; }
                byte[] octets = System.Text.Encoding.UTF8.GetBytes(reponse);
                ctx.Response.StatusCode = statut;
                ctx.Response.ContentType = "application/json";
                ctx.Response.OutputStream.Write(octets, 0, octets.Length);
                ctx.Response.Close();
            }
            catch (Exception) { return; }
            Ecouter();
        }

        private void DemarrerLeBack()
        {
            LogAssert.ignoreFailingMessages = true;   // 503 / 404 attendus : la mesure est l'effet à l'écran
            int port = PortLibre();
            ecouteur = new HttpListener();
            ecouteur.Prefixes.Add("http://127.0.0.1:" + port + "/");
            ecouteur.Start();
            Ecouter();
            AdresseDuBack.PoserPourTest("http://127.0.0.1:" + port);   // AVANT le montage : le client de l'écran part vers l'écouteur
        }

        private List<string> Recues() { lock (recues) return recues.ToList(); }

        // ── l'écran ───────────────────────────────────────────────────────────────────────────────────────────────

        private HorizonScreenController Monter()
        {
            hote = new GameObject("HorizonScreen", typeof(RectTransform));
            return hote.AddComponent<HorizonScreenController>();
        }

        private static Transform Corps()
        {
            GameObject r = GameObject.Find("HorizonRoot");
            Assert.IsNotNull(r, "HorizonRoot introuvable : l'écran n'a pas bâti sa mise en page");
            Transform c = r.transform.Find("Corps");
            Assert.IsNotNull(c, "`Corps` introuvable sous HorizonRoot");
            return c;
        }

        private static int CartesDans(Transform corps) =>
            corps.GetComponentsInChildren<Transform>(true).Count(t => t.name.StartsWith("Carte_"));

        private static Button[] BoutonsDans(Transform corps) => corps.GetComponentsInChildren<Button>(true);

        private static Button Bouton(Transform corps, string nom)
        {
            Button b = BoutonsDans(corps).FirstOrDefault(x => x.name == nom);
            Assert.IsNotNull(b, "bouton « " + nom + " » absent de `Corps` (présents : " + string.Join(", ", BoutonsDans(corps).Select(x => x.name)) + ")");
            return b;
        }

        private static string LibelleDe(Button b) => b.GetComponentInChildren<TextMeshProUGUI>().text;

        private static HorizonCardDto Carte(string id, bool affordable = true, string statut = "seen") => new HorizonCardDto
        {
            card_id = id, capability_key = "capability.test", name_i18n_key = "capability.test.name",
            view_status = statut, adoption_cost = 3, affordable = affordable,
            visible_predicates = new HorizonPredicateDto[0],
        };

        private static GetMetaHorizonFeedResponseDto Flux(params HorizonCardDto[] cartes) => new GetMetaHorizonFeedResponseDto { cards = cartes };

        private static IEnumerator Jusque(Func<bool> condition, float maxS = 10f)
        {
            float t0 = Time.realtimeSinceStartup;
            while (!condition() && Time.realtimeSinceStartup - t0 < maxS) yield return null;
        }

        // ═══ 1. LA FORME : 1 carte ⇒ 2 boutons dans `Corps`, 0 carte ⇒ 0 bouton ═══════════════════════════════════

        [UnityTest]
        [Category("ScreenC6")]
        public IEnumerator ScreenC6G9_CarteDejaReportee_SeulLaPrendreRestera_PlusTardDisparait()
        {
            HorizonScreenController ecran = Monter();
            ecran.RendrePourTest(Flux(Carte("c-1", statut: "deferred")));
            yield return null; yield return null;
            Transform corps = Corps();
            Assert.AreEqual(1, CartesDans(corps), "anti-vacuité : la carte reportée reste affichée");
            Assert.AreEqual(1, BoutonsDans(corps).Length, "carte `deferred` ⇒ UN seul geste : " + string.Join(", ", BoutonsDans(corps).Select(b => b.name)));
            Assert.AreEqual("La prendre", LibelleDe(Bouton(corps, "Prendre")));
            Assert.IsNull(BoutonsDans(corps).FirstOrDefault(b => b.name == "PlusTard"), "« Plus tard » sur une carte déjà reportée est un geste sans effet (409 au 2ᵉ appui)");
        }

        [UnityTest]
        [Category("ScreenC6")]
        public IEnumerator ScreenC6G1_UneCarte_DeuxBoutonsDansCorps_PiedEnfantDeCorps_LibellesServis()
        {
            HorizonScreenController ecran = Monter();
            ecran.RendrePourTest(Flux(Carte("c-1")));
            yield return null; yield return null;

            Transform corps = Corps();
            int cartes = CartesDans(corps);
            Assert.Greater(cartes, 0, "0 carte rendue : « 2 boutons » ne prouverait rien (anti-vacuité)");
            Assert.AreEqual(1, cartes, "exactement 1 carte servie ⇒ exactement 1 carte dessinée (le pied n'en pose aucune)");
            Assert.AreEqual(2, BoutonsDans(corps).Length, "1 carte ⇒ 2 boutons (« La prendre », « Plus tard ») dans `Corps` : " + string.Join(", ", BoutonsDans(corps).Select(b => b.name)));

            Button prendre = Bouton(corps, "Prendre"), plusTard = Bouton(corps, "PlusTard");
            Assert.AreEqual("La prendre", LibelleDe(prendre), "la VALEUR du libellé du primaire (clé horizon.bloc.la_prendre)");
            Assert.AreEqual("Plus tard", LibelleDe(plusTard), "la VALEUR du libellé du secondaire (clé horizon.bloc.plus_tard)");
            Assert.AreEqual(corps, prendre.transform.parent.parent, "le pied est ENFANT de `Corps`, jamais son frère");
            Assert.AreEqual("Pied", prendre.transform.parent.name);
            Assert.AreEqual(prendre.transform.parent, plusTard.transform.parent, "les deux gestes vivent dans le même pied");
            Assert.IsEmpty(prendre.transform.parent.GetComponentsInChildren<Transform>(true).Where(t => t.name.StartsWith("Carte_")), "aucun objet du pied ne se nomme `Carte_*`");
            Assert.AreEqual(corps.childCount - 1, prendre.transform.parent.GetSiblingIndex(), "ordre de fratrie : le pied est le DERNIER enfant de `Corps` (maquette `.hrz6`, patron ㊳), après le panneau");

            // Garde structurelle : tout Graphic du pied porte son CanvasRenderer et est un MaskableGraphic (le 0-carte de S1 ne construit aucun pied).
            Graphic[] graphiques = prendre.transform.parent.GetComponentsInChildren<Graphic>(true);
            Assert.Greater(graphiques.Length, 0, "anti-vacuité : le pied porte des Graphic");
            Assert.IsEmpty(graphiques.Where(g => g.GetComponent<CanvasRenderer>() == null).Select(g => g.name), "Graphic du pied sans CanvasRenderer : rien ne se dessine, console muette");
            Assert.IsEmpty(graphiques.Where(g => !(g is MaskableGraphic)).Select(g => g.name), "Graphic du pied non MaskableGraphic");
        }

        [UnityTest]
        [Category("ScreenC6")]
        public IEnumerator ScreenC6G2_ZeroCarte_ZeroBouton_Temoin_EtLePiedSuitLesCartes()
        {
            HorizonScreenController ecran = Monter();
            ecran.RendrePourTest(Flux());
            yield return null; yield return null;
            Transform corps = Corps();
            Assert.Greater(corps.GetComponentsInChildren<Graphic>(true).Length, 0, "témoin : `Corps` est construit (le 0 qui suit n'est pas celui d'un écran vide)");
            Assert.AreEqual(0, CartesDans(corps));
            Assert.AreEqual(0, BoutonsDans(corps).Length, "0 carte ⇒ 0 bouton dans `Corps` (rougit si le pied est construit inconditionnellement)");

            ecran.RendrePourTest(Flux(Carte("c-1")));
            yield return null;
            Assert.AreEqual(2, BoutonsDans(corps).Length, "le monde qui fait mordre le témoin : 1 carte ⇒ 2 boutons");

            ecran.RendrePourTest(Flux(Carte("c-1", statut: "adopted")));
            yield return null;
            Assert.Greater(CartesDans(corps), 0, "précondition : la carte `adopted` est dessinée");
            Assert.AreEqual(0, BoutonsDans(corps).Length, "une carte terminale n'offre aucun geste : le pied part");

            ecran.RendrePourTest(Flux(Carte("c-1")));
            ecran.RendrePourTest(Flux(Carte("c-1")));
            yield return null;
            Assert.AreEqual(2, BoutonsDans(corps).Length, "deux rendus dans la même image : un seul pied (jamais 4 boutons)");
        }

        [UnityTest]
        [Category("ScreenC6")]
        public IEnumerator ScreenC6G3_CarteNonAbordable_PiedEteint_PeintEtBloque_ClicSansEffet()
        {
            DemarrerLeBack();
            HorizonScreenController ecran = Monter();
            ecran.SetToken("jeton-de-test");
            ecran.RendrePourTest(Flux(Carte("c-1", affordable: false)));
            yield return null; yield return null;
            Transform corps = Corps();
            Button prendre = Bouton(corps, "Prendre");

            var (fond, _, libelle) = PiedDEcran.Couleurs(PiedDEcran.Forme.Cta6, PiedDEcran.Etat.Eteint);
            Assert.IsFalse(prendre.interactable, "non abordable ⇒ le toucher est bloqué");
            Assert.AreEqual(libelle, prendre.GetComponentInChildren<TextMeshProUGUI>().color, "…et le libellé est PEINT éteint (`interactable` seul n'éteint rien : Transition.None)");
            Assert.AreEqual(fond, prendre.GetComponent<Image>().color, "…ainsi que le fond");
            Assert.AreNotEqual(PiedDEcran.Couleurs(PiedDEcran.Forme.Cta6, PiedDEcran.Etat.Allume).libelle, libelle, "témoin : l'état allumé n'a pas le même libellé");

            GameObject es = EventSystem.current == null ? new GameObject("fil_es", typeof(EventSystem), typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule)) : null;
            try
            {
                ProductionClickSupport.Click(prendre);   // un bouton éteint ne déclenche rien : on observe l'ABSENCE d'effet
                float t0 = Time.realtimeSinceStartup;
                while (Time.realtimeSinceStartup - t0 < 0.5f) yield return null;
                Assert.AreEqual(0, ecran.ChargementsLances, "le clic d'un geste éteint ne recharge rien");
                Assert.IsEmpty(Recues(), "…et n'émet aucune requête");
            }
            finally { if (es != null) Object.DestroyImmediate(es); }
        }

        // ═══ 2. LE CÂBLAGE, PAR LE BOUTON ═════════════════════════════════════════════════════════════════════════

        [UnityTest, Timeout(60000)]
        [Category("ScreenC6")]
        public IEnumerator ScreenC6G4_ClicSurLaPrendre_EnvoieLAdoption_EtRechargeLeFlux()
        {
            DemarrerLeBack();
            HorizonScreenController ecran = Monter();
            ecran.SetToken("jeton-de-test");
            ecran.RendrePourTest(Flux(Carte("c-1")));   // arrête l'auto-chargement
            yield return null; yield return null;
            Transform corps = Corps();
            Button prendre = Bouton(corps, "Prendre");
            Assert.IsTrue(prendre.interactable, "précondition : la carte est abordable, le geste est allumé");
            int avant = ecran.ChargementsLances;

            GameObject es = EventSystem.current == null ? new GameObject("fil_es", typeof(EventSystem), typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule)) : null;
            try
            {
                Assert.IsTrue(ProductionClickSupport.Click(prendre), "le clic atteint un gestionnaire");
                yield return Jusque(() => ecran.ChargementsLances == avant + 1 && BoutonsDans(corps).Length == 0);
                Assert.AreEqual(avant + 1, ecran.ChargementsLances, "le clic sur « La prendre » RECHARGE le flux (un chargement de plus, jamais deux)");
                List<string> r = Recues();
                Assert.IsTrue(r.Any(x => x.StartsWith("POST /v1/meta/horizon/adopt ") && x.Contains("\"card_id\":\"c-1\"")), "l'adoption part avec la carte du pied : " + string.Join(" | ", r));
                Assert.IsTrue(r.Any(x => x.StartsWith("GET /v1/meta/horizon-feed ")), "…puis le flux est relu : " + string.Join(" | ", r));
                Assert.AreEqual(0, BoutonsDans(corps).Length, "le flux relu (0 carte) a rendu l'écran, pied compris : il RECHARGE, il ne patche pas");
                Assert.IsNull(ecran.PhraseDuRefus);
            }
            finally { if (es != null) Object.DestroyImmediate(es); }
        }

        [UnityTest, Timeout(60000)]
        [Category("ScreenC6")]
        public IEnumerator ScreenC6G5_ClicSurPlusTard_EnvoieLeDefer_EtRechargeLeFlux()
        {
            DemarrerLeBack();
            HorizonScreenController ecran = Monter();
            ecran.SetToken("jeton-de-test");
            ecran.RendrePourTest(Flux(Carte("c-1")));
            yield return null; yield return null;
            Transform corps = Corps();
            Button plusTard = Bouton(corps, "PlusTard");
            int avant = ecran.ChargementsLances;

            GameObject es = EventSystem.current == null ? new GameObject("fil_es", typeof(EventSystem), typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule)) : null;
            try
            {
                Assert.IsTrue(ProductionClickSupport.Click(plusTard), "le clic atteint un gestionnaire");
                yield return Jusque(() => ecran.ChargementsLances == avant + 1 && BoutonsDans(corps).Length == 0);
                Assert.AreEqual(avant + 1, ecran.ChargementsLances, "le clic sur « Plus tard » RECHARGE le flux");
                List<string> r = Recues();
                Assert.IsTrue(r.Any(x => x.StartsWith("POST /v1/meta/horizon-feed/c-1/defer ")), "le report part avec l'identifiant de la carte, dans l'URL : " + string.Join(" | ", r));
                Assert.IsFalse(r.Any(x => x.Contains("/horizon/adopt")), "« Plus tard » n'adopte rien");
            }
            finally { if (es != null) Object.DestroyImmediate(es); }
        }

        /// <summary>LOT HORIZON — « Plus tard » SUR RÉPONSE SERVIE : le flux sert la carte, le report réussit, le flux relu ne la porte plus (contrat §3 : la carte
        /// reportée QUITTE `GET /v1/meta/horizon-feed`). Mesuré sur l'ARBRE : une carte dessinée avant, aucune après, l'état vide à sa place. Le corps est CELUI QUE L'ÉCRAN
        /// REÇOIT par le réseau (`Charger()`), pas un `RendrePourTest`. ⚠️ Prouve ce que l'écran fait de la réponse, pas que le back la sert (parcours E2E : le gate de f2).</summary>
        [UnityTest, Timeout(60000)]
        [Category("ScreenC6")]
        public IEnumerator ScreenC6G10_PlusTard_RechargeLeFlux_LaCarteReportee_N_YEstPlus()
        {
            DemarrerLeBack();
            corpsFlux = "{\"payload\":{\"data\":{\"cards\":[{\"card_id\":\"c-1\",\"capability_key\":\"capability.vocab_tier_3\",\"name_i18n_key\":\"capability.vocab_tier_3.name\",\"desc_i18n_key\":\"capability.vocab_tier_3.desc\",\"view_status\":\"seen\",\"adoption_cost\":3,\"affordable\":true,\"predicate_regressed\":false,\"visible_predicates\":[]}]}}}";
            corpsFluxApresDefer = FluxVide;
            HorizonScreenController ecran = Monter();
            ecran.SetToken("jeton-de-test");
            yield return null;
            yield return ecran.Charger();
            yield return null; yield return null;
            Transform corps = Corps();
            Assert.AreEqual(1, CartesDans(corps), "anti-vacuité : la carte SERVIE est dessinée avant le geste (corps reçu par le réseau)");
            Assert.IsNotNull(ecran.DernierChargement, "un corps a été reçu");

            GameObject es = EventSystem.current == null ? new GameObject("fil_es", typeof(EventSystem), typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule)) : null;
            try
            {
                int avant = ecran.ChargementsLances;
                Assert.IsTrue(ProductionClickSupport.Click(Bouton(corps, "PlusTard")), "le clic atteint un gestionnaire");
                yield return Jusque(() => ecran.ChargementsLances == avant + 1 && CartesDans(Corps()) == 0);
                Assert.AreEqual(avant + 1, ecran.ChargementsLances, "le report RECHARGE le flux");
                Assert.AreEqual(0, CartesDans(Corps()), "la carte reportée n'est plus dans le flux relu : elle n'est plus dessinée");
                Assert.IsNotNull(Corps().GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "MessageVide"), "l'écran retombe sur son état vide");
                Assert.IsTrue(Corps().GetComponentsInChildren<TMPro.TextMeshProUGUI>(true).Any(t => t.name == "Ligne2" && t.text.Contains("revient demain")), "après « Plus tard », l'écran vide dit que la carte revient — jamais qu'il n'y a rien sans explication");
                Assert.AreEqual(0, BoutonsDans(Corps()).Length, "plus de carte ⇒ plus de pied");
                List<string> r = Recues();
                Assert.IsTrue(r.Count(x => x.StartsWith("GET /v1/meta/horizon-feed ")) >= 2, "le flux a été lu AVANT et APRÈS le report : " + string.Join(" | ", r));
            }
            finally { if (es != null) Object.DestroyImmediate(es); }
        }

        /// <summary>« Plus tard » avec une carte PRISE à côté : pas de `MessageVide` (la prise reste dessinée), le PANNEAU dit que la carte revient.</summary>
        [UnityTest, Timeout(60000)]
        [Category("ScreenC6")]
        public IEnumerator ScreenC6G11_PlusTard_AvecUnePrise_LePanneauDitQueLaCarteRevient()
        {
            DemarrerLeBack();
            const string prise = "{\"card_id\":\"p-1\",\"view_status\":\"adopted\",\"adoption_cost\":3,\"affordable\":true,\"visible_predicates\":[]}";
            const string aPrendre = "{\"card_id\":\"c-1\",\"view_status\":\"seen\",\"adoption_cost\":3,\"affordable\":true,\"visible_predicates\":[]}";
            corpsFlux = "{\"payload\":{\"data\":{\"cards\":[" + prise + "," + aPrendre + "],\"feed_slots\":5}}}";
            corpsFluxApresDefer = "{\"payload\":{\"data\":{\"cards\":[" + prise + "],\"feed_slots\":5}}}";
            HorizonScreenController ecran = Monter();
            ecran.SetToken("jeton-de-test");
            yield return null;
            yield return ecran.Charger();
            yield return null; yield return null;
            Assert.AreEqual(2, CartesDans(Corps()), "anti-vacuité : la prise et la carte à prendre sont dessinées");

            GameObject es = EventSystem.current == null ? new GameObject("fil_es", typeof(EventSystem), typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule)) : null;
            try
            {
                int avant = ecran.ChargementsLances;
                Assert.IsTrue(ProductionClickSupport.Click(Bouton(Corps(), "PlusTard")), "le clic atteint un gestionnaire");
                yield return Jusque(() => ecran.ChargementsLances == avant + 1 && CartesDans(Corps()) == 1);
                Assert.AreEqual(1, CartesDans(Corps()), "la prise reste, la carte reportée est sortie");
                Assert.AreEqual("Mise de côté, elle revient demain.", Corps().Find("Panneau/Texte").GetComponent<TextMeshProUGUI>().text);
            }
            finally { if (es != null) Object.DestroyImmediate(es); }
        }

        // ═══ 3. LE REFUS : la phrase servie, sinon le repli d'écran — jamais un geste muet ════════════════════════

        [UnityTest, Timeout(60000)]
        [Category("ScreenC6")]
        public IEnumerator ScreenC6G6_RefusSansPhraseServie_LeRepliDEcranSeMontre_SansRechargement()
        {
            DemarrerLeBack();
            statutAdopt = 404; statutDefer = 404;
            corpsRefus = "{\"ok\":false,\"payload\":{\"error\":{\"code\":\"RESOURCE_NOT_FOUND\",\"message\":\"message de dev, jamais montré\"}}}";   // aucune clé servie
            HorizonScreenController ecran = Monter();
            ecran.SetToken("jeton-de-test");
            ecran.RendrePourTest(Flux(Carte("c-1")));
            yield return null; yield return null;
            Transform corps = Corps();
            GameObject es = EventSystem.current == null ? new GameObject("fil_es", typeof(EventSystem), typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule)) : null;
            try
            {
                Assert.IsTrue(ProductionClickSupport.Click(Bouton(corps, "Prendre")));
                yield return Jusque(() => ecran.PhraseDuRefus != null);
                Assert.AreEqual("La carte n’a pas été prise. Réessayez.", ecran.PhraseDuRefus, "pas de phrase servie ⇒ le repli de la clé d'écran (valeur FR servie), jamais `DerniereErreur`");
                Transform message = Bouton(corps, "Prendre").transform.parent.Find("Message");
                Assert.IsTrue(message.gameObject.activeSelf, "la phrase se MONTRE dans le pied");
                Assert.AreEqual("La carte n’a pas été prise. Réessayez.", message.GetComponent<TextMeshProUGUI>().text);
                Assert.AreEqual(2, BoutonsDans(corps).Length, "un refus ne recharge pas : la carte et ses gestes restent");

                Assert.IsTrue(ProductionClickSupport.Click(Bouton(corps, "PlusTard")));
                yield return Jusque(() => ecran.PhraseDuRefus == "Impossible de la mettre de côté pour l’instant.");
                Assert.AreEqual("Impossible de la mettre de côté pour l’instant.", ecran.PhraseDuRefus, "« Plus tard » : son propre repli");
                Assert.AreEqual(0, ecran.ChargementsLances, "aucun refus ne recharge");
            }
            finally { if (es != null) Object.DestroyImmediate(es); }
        }

        [UnityTest, Timeout(60000)]
        [Category("ScreenC6")]
        public IEnumerator ScreenC6G7_RefusAvecPhraseServie_LaPhraseServieSeMontre()
        {
            DemarrerLeBack();
            I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string> { { "horizon.refus.test_phrase_servie", "Phrase servie par le back." } });
            statutAdopt = 409;
            corpsRefus = "{\"ok\":false,\"payload\":{\"error\":{\"code\":\"PREDICATES_NO_LONGER_MET\",\"message\":\"dev\",\"user_facing_i18n_key\":\"horizon.refus.test_phrase_servie\"}}}";
            HorizonScreenController ecran = Monter();
            ecran.SetToken("jeton-de-test");
            ecran.RendrePourTest(Flux(Carte("c-1")));
            yield return null; yield return null;
            GameObject es = EventSystem.current == null ? new GameObject("fil_es", typeof(EventSystem), typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule)) : null;
            try
            {
                Assert.IsTrue(ProductionClickSupport.Click(Bouton(Corps(), "Prendre")));
                yield return Jusque(() => ecran.PhraseDuRefus != null);
                Assert.AreEqual("Phrase servie par le back.", ecran.PhraseDuRefus, "une phrase SERVIE l'emporte sur le repli d'écran : `HorizonClient.DernierePhraseDeRefus` est lue");
            }
            finally { if (es != null) Object.DestroyImmediate(es); }
        }

        // ═══ 4. LA PLACE : le pied ne s'écrase pas, la liste lui cède la sienne ═══════════════════════════════════

        private static float Bas(RectTransform rt)
        {
            var c = new Vector3[4];
            rt.GetWorldCorners(c);
            return c[0].y;
        }

        /// <summary>㊱-2 (juge visuel du 21/12) : à 1080×1920 « La prendre » ne faisait que 50 px (86 à 2400) et « Plus tard » tombait SOUS le bas de `Corps`, à 1 px de la pastille d'onglet —
        /// la somme des minima de `Corps` dépassait sa hauteur, et le pied, seul à pouvoir céder (un TMP a un minimum de 0), était écrasé. Mesuré sur le RECTANGLE MONTÉ, dans un canvas monde de
        /// 1080×1920 (1 u = 1 px) avec le chrome de J03 (inset bas ≈ 245 px : bas de `Corps` ≈ 1628) : le bas de « Plus tard » est DANS `Corps`, et « La prendre » a sa hauteur naturelle.
        /// Contrôle : la même mesure sans pied laisse à la liste son plancher d'avant (120 px CSS).</summary>
        [UnityTest]
        [Category("ScreenC6")]
        public IEnumerator ScreenC6G8_A1080x1920_LePiedTientDansCorps_SansEtreEcrase()
        {
            const int L = 1080, H = 1920;
            float hautAvant = ShellChrome.TopInsetPx, basAvant = ShellChrome.BottomInsetPx;
            var cvGo = new GameObject("CanvasDeMesure1920", typeof(RectTransform), typeof(Canvas));
            try
            {
                cvGo.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
                var cvRt = (RectTransform)cvGo.transform;
                cvRt.sizeDelta = new Vector2(L, H);
                cvRt.position = Vector3.zero;
                ShellChrome.PublierInsets(0f, 245f);   // lu à la construction : AVANT le montage

                hote = new GameObject("HorizonScreen", typeof(RectTransform));
                hote.transform.SetParent(cvGo.transform, false);   // `CanvasRacine.Resoudre` prend le canvas racine du PARENT de l'hôte
                HorizonScreenController ecran = hote.AddComponent<HorizonScreenController>();
                ecran.RendrePourTest(Flux(Carte("c-1")));
                yield return null; yield return null;
                Canvas.ForceUpdateCanvases();
                Transform corps = Corps();
                LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)corps);

                var racine = (RectTransform)GameObject.Find("HorizonRoot").transform;
                Assert.AreEqual(L, racine.rect.width, 1f, "précondition : la racine de l'écran fait 1080 u de large (1 u = 1 px)");
                var prendre = (RectTransform)Bouton(corps, "Prendre").transform;
                var plusTard = (RectTransform)Bouton(corps, "PlusTard").transform;
                float basCorps = Bas((RectTransform)corps);
                // le canvas monde est centré à l'origine : son bas est à y = −H/2 ; `Corps` le quitte de la marge (13 px CSS) + l'inset bas publié
                float basAttendu = -H / 2f + 245f + EchelleMaquette.Px(13f, racine, EchelleMaquette.LargeurEcransBrennar);
                Assert.AreEqual(basAttendu, basCorps, 2f, "précondition : le bas de `Corps` est mesuré là où le chrome le laisse (bas du canvas + inset + marge)");
                Assert.GreaterOrEqual(Bas(plusTard), basCorps - 0.5f,
                    "« Plus tard » finit " + (basCorps - Bas(plusTard)).ToString("0") + " px SOUS le bas de `Corps` : il passe derrière la barre d'onglets");
                Assert.GreaterOrEqual(prendre.rect.height, LayoutUtility.GetPreferredHeight(prendre) - 0.5f,
                    "« La prendre » (" + prendre.rect.height.ToString("0") + " px) est écrasé sous sa hauteur naturelle (" + LayoutUtility.GetPreferredHeight(prendre).ToString("0") + " px)");
                Assert.GreaterOrEqual(plusTard.rect.height, LayoutUtility.GetPreferredHeight(plusTard) - 0.5f, "« Plus tard » est écrasé sous sa hauteur naturelle");

                // sans pied, la liste garde son plancher d'avant : l'écran sans pied est INCHANGÉ
                float css = EchelleMaquette.Px(1f, racine, EchelleMaquette.LargeurEcransBrennar);
                Transform liste = corps.Find("Liste");
                Assert.IsNotNull(liste, "`Liste` introuvable");
                ecran.RendrePourTest(Flux());
                yield return null;
                Canvas.ForceUpdateCanvases();
                LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)corps);
                Assert.AreEqual(0, BoutonsDans(corps).Length, "précondition : 0 carte ⇒ pas de pied");
                Assert.AreEqual(120f * css, LayoutUtility.GetMinHeight((RectTransform)liste), 0.5f, "sans pied, la liste garde son plancher de 120 px CSS");
            }
            finally
            {
                ShellChrome.PublierInsets(hautAvant, basAvant);
                if (cvGo != null) Object.DestroyImmediate(cvGo);
            }
        }
    }
}
