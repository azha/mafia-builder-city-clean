using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text.RegularExpressions;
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
    /// <summary>㊵ « allonger la filière » — LE GESTE « ACCROCHER UNE ÉTAPE » (spec `filiere-ajout-etage`, C1-C3).
    ///
    /// Le câblage se prouve PAR LE BOUTON (`ProductionClickSupport.Click`), jamais par `Accrocher` appelé directement (il court-circuite le bouton) — sauf le test d'anti-double-envoi,
    /// qui l'appelle PENDANT un envoi précisément pour mesurer qu'il est refusé. La garde pose son PROPRE `EventSystem` et le nettoie (jamais `StandaloneInputModule` : il lève sous Input System).
    /// Le back est un écouteur HTTP LOCAL (`AdresseDuBack.PoserPourTest`, patron `HorizonGestesPlayModeTests`) : les corps sont ceux qu'il sert, la mesure est ce que l'ÉCRAN en fait ;
    /// il ne prouve pas que le back émet ces corps (parcours P1). Les écrans « fabriqués » (`RendrePourTest`) ne touchent pas le réseau.
    /// Ce que chaque assertion prouve est écrit à côté d'elle ; les comptes se prennent sur `FiliereRoot` (le pied en est enfant, la feuille aussi).</summary>
    [Category("EcranFiliere")]
    public class FiliereAccrocherPlayModeTests
    {
        private const string Nbsp = "\u00A0";
        private GameObject hote;
        private HttpListener ecouteur;
        private readonly List<string> recues = new List<string>();
        // l'état du « back » local (lu par le fil de l'écouteur)
        private volatile bool ajoute;
        private volatile int statutPost = 201;
        private volatile int retardPostMs, retardPipelineMs;
        private string corpsRefus = "";
        private volatile int statutInject = 201, retardInjectMs;
        private string noeudInjecte = "n2";
        private volatile bool pipelineEnPanne;
        // TD-2596 : façades et planque servies (éteint par défaut), montant du devis par façade (absente ⇒ 409), façades demandées dans l'ordre
        private string[] facadesServies;
        private readonly Dictionary<string, string> montantsDuDevis = new Dictionary<string, string>();
        private readonly List<string> devisDemandes = new List<string>();

        [SetUp]
        public void SetUp()
        {
            I18nCatalog.Oublier();   // le repli du client est la valeur lue : aucun bundle résiduel d'un test voisin
            ajoute = false; statutPost = 201; retardPostMs = 0; retardPipelineMs = 0; corpsRefus = "";
            statutInject = 201; retardInjectMs = 0; noeudInjecte = "n2"; pipelineEnPanne = false;
            lock (recues) recues.Clear();
            facadesServies = null;
            lock (montantsDuDevis) montantsDuDevis.Clear();
            lock (devisDemandes) devisDemandes.Clear();
        }

        [TearDown]
        public void TearDown()
        {
            AdresseDuBack.Oublier();
            LogAssert.ignoreFailingMessages = false;
            GameObject reste = GameObject.Find("FiliereRoot");
            while (reste != null) { Object.DestroyImmediate(reste); reste = GameObject.Find("FiliereRoot"); }
            if (hote != null) Object.DestroyImmediate(hote);
            hote = null;
            if (ecouteur != null) { try { ecouteur.Close(); } catch (ObjectDisposedException) { } ecouteur = null; }
            I18nCatalog.Oublier();
        }

        // ── l'écouteur local : un « back » qui sert la filière et accepte (ou refuse) un ajout ──────────────────────────────────────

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

        private static string Etape(string node, string bati, int rang, string bande, bool terminal, bool libere) =>
            "{\"node\":\"" + node + "\",\"building_id\":\"" + bati + "\",\"stage_index\":" + rang + ",\"cleanliness_band\":\"" + bande
            + "\",\"clean_enough_to_release\":" + (libere ? "true" : "false") + ",\"terminal\":" + (terminal ? "true" : "false") + ",\"has_cash\":false}";

        private string CorpsDuPipeline() => ajoute
            ? "{\"payload\":{\"data\":{\"stages\":[" + Etape("n1", "b-0", 1, "PARTIAL", false, false) + "," + Etape("n2", "b-9", 2, "MOSTLY_CLEAN", false, false) + ","
                + Etape("n3", "b-1", 3, "CLEAN", true, true) + "],\"next_stage_candidates\":[\"b-2\",\"b-3\"],\"next_stage_blocked\":[]}}}"
            : "{\"payload\":{\"data\":{\"stages\":[" + Etape("n1", "b-0", 1, "PARTIAL", false, false) + "," + Etape("n2", "b-9", 2, "MOSTLY_CLEAN", true, false)
                + "],\"next_stage_candidates\":[\"b-1\",\"b-2\",\"b-3\"],\"next_stage_blocked\":[]}}}";

        private string CorpsDesNoeuds() =>
            "{\"payload\":{\"data\":{\"nodes\":[{\"node\":\"n1\",\"stage_index\":1,\"cleanliness_band\":\"PARTIAL\",\"terminal\":false,\"has_cash\":false},"
            + "{\"node\":\"n2\",\"stage_index\":2,\"cleanliness_band\":\"MOSTLY_CLEAN\",\"terminal\":" + (ajoute ? "false" : "true") + ",\"has_cash\":false}"
            + (ajoute ? ",{\"node\":\"n3\",\"stage_index\":3,\"cleanliness_band\":\"CLEAN\",\"terminal\":true,\"has_cash\":false}" : "") + "]}}}";

        private const string CorpsDesBatiments =
            "{\"payload\":{\"data\":{\"buildings\":["
            + "{\"building\":\"b-1\",\"block_id\":1,\"district_id\":1,\"district_name\":\"La Lisi\u00E8re\",\"operational_type\":\"distribution_hub\",\"name_i18n\":{\"key\":\"k\",\"params\":{\"enseigne\":\"D\u00E9p\u00F4t Oster\"}}},"
            + "{\"building\":\"b-2\",\"block_id\":2,\"district_id\":1,\"district_name\":\"\",\"operational_type\":\"refinery\",\"name_i18n\":{\"key\":\"k\",\"params\":{\"enseigne\":\"Cave Brennar\"}}}"
            + "]}}}";

        private void Recu(IAsyncResult ar)
        {
            try
            {
                HttpListenerContext ctx = ecouteur.EndGetContext(ar);
                Ecouter();   // réarmé AVANT toute attente : un retard simulé ne bloque pas les requêtes suivantes
                string route = ctx.Request.Url.AbsolutePath;
                string corps;
                using (var lecteur = new StreamReader(ctx.Request.InputStream, System.Text.Encoding.UTF8)) corps = lecteur.ReadToEnd();
                lock (recues) recues.Add(ctx.Request.HttpMethod + " " + route + " " + corps);
                int statut = 404;
                string reponse = "{}";
                bool get = ctx.Request.HttpMethod == "GET";
                if (get && route == "/v1/operational/laundering") { statut = 200; reponse = CorpsDesNoeuds(); }
                else if (get && route == "/v1/operational/laundering/n1") { statut = 200; reponse = "{\"payload\":{\"data\":{\"node\":\"n1\",\"cleanliness_band\":\"PARTIAL\",\"deviation_active\":false}}}"; }
                else if (get && route == "/v1/operational/laundering/n1/pipeline" && !pipelineEnPanne)
                {
                    if (retardPipelineMs > 0) System.Threading.Thread.Sleep(retardPipelineMs);
                    statut = 200; reponse = CorpsDuPipeline();
                }
                else if (get && route == "/v1/me/buildings") { statut = 200; reponse = facadesServies == null ? CorpsDesBatiments : CorpsDesFacades(); }
                else if (get && route == "/v1/city/district/1/stash" && facadesServies != null) { statut = 200; reponse = "{\"payload\":{\"data\":{\"safehouses\":[{\"safehouse_id\":\"planque-1\",\"load_bucket\":\"HIGH\"}]}}}"; }
                else if (get && route == "/v1/operational/laundering/inject/quote")
                {
                    string facade = ctx.Request.QueryString["front_shop_id"], cents;
                    lock (devisDemandes) devisDemandes.Add(facade);
                    bool chiffre; lock (montantsDuDevis) chiffre = montantsDuDevis.TryGetValue(facade, out cents);
                    statut = chiffre ? 200 : 409;
                    if (chiffre) reponse = "{\"payload\":{\"data\":{\"injected_cents\":\"" + cents + "\"}}}";
                }
                else if (ctx.Request.HttpMethod == "POST" && route == "/v1/operational/laundering/inject")
                {
                    if (retardInjectMs > 0) System.Threading.Thread.Sleep(retardInjectMs);
                    statut = statutInject;
                    if (statut == 201) reponse = "{\"payload\":{\"data\":{\"node_id\":\"" + noeudInjecte + "\"}}}";
                }
                else if (ctx.Request.HttpMethod == "POST" && route == "/v1/operational/laundering/stage")
                {
                    if (retardPostMs > 0) System.Threading.Thread.Sleep(retardPostMs);
                    statut = statutPost;
                    if (statut == 201) { ajoute = true; reponse = "{\"payload\":{\"data\":{\"from_node_id\":\"n2\",\"node_id\":\"n3\",\"building_id\":\"b-1\",\"stage_index\":3}}}"; }
                    else reponse = corpsRefus;
                }
                byte[] octets = System.Text.Encoding.UTF8.GetBytes(reponse);
                ctx.Response.StatusCode = statut;
                ctx.Response.ContentType = "application/json";
                ctx.Response.OutputStream.Write(octets, 0, octets.Length);
                ctx.Response.Close();
            }
            catch (Exception) { }
        }

        private void DemarrerLeBack()
        {
            LogAssert.ignoreFailingMessages = true;   // 404 attendus (bundle i18n, planque, …) : la mesure est l'effet à l'écran
            int port = PortLibre();
            ecouteur = new HttpListener();
            ecouteur.Prefixes.Add("http://127.0.0.1:" + port + "/");
            ecouteur.Start();
            Ecouter();
            AdresseDuBack.PoserPourTest("http://127.0.0.1:" + port);   // AVANT le montage : le client de l'écran part vers l'écouteur
        }

        private List<string> Recues() { lock (recues) return recues.ToList(); }
        private int Posts() => Recues().Count(x => x.StartsWith("POST /v1/operational/laundering/stage "));

        // ── l'écran ───────────────────────────────────────────────────────────────────────────────────────────────

        private FiliereScreenController Monter()
        {
            hote = new GameObject("FiliereScreen", typeof(RectTransform));
            return hote.AddComponent<FiliereScreenController>();
        }

        private static Transform Racine()
        {
            GameObject r = GameObject.Find("FiliereRoot");
            Assert.IsNotNull(r, "FiliereRoot introuvable : l'écran n'a pas bâti sa mise en page");
            return r.transform;
        }

        private static LaunderingStageDto Stage(string node, int rang, string bande, bool terminal = false, bool libere = false) => new LaunderingStageDto
        {
            node = node, building_id = "b-" + rang, stage_index = rang, cleanliness_band = bande, terminal = terminal, clean_enough_to_release = libere,
        };

        /// <summary>Une chaîne de deux étapes dont la queue (n2) libère ou non, et ces candidats (null = clé non servie).</summary>
        private static LaunderingPipelineDto Chaine(bool queueLibere, params string[] candidats) => new LaunderingPipelineDto
        {
            stages = new[] { Stage("n1", 1, "PARTIAL"), Stage("n2", 2, "MOSTLY_CLEAN", terminal: true, libere: queueLibere) },
            next_stage_candidates = candidats,
            next_stage_blocked = new NextStageBlockedDto[0],
        };

        private static LaunderingNodesDto Liste() => new LaunderingNodesDto
        {
            nodes = new[]
            {
                new LaunderingNodeRefDto { node = "n1", stage_index = 1 },
                new LaunderingNodeRefDto { node = "n2", stage_index = 2, terminal = true },
            },
        };

        private static BatimentPossedeDto Batiment(string id, string enseigne, string district) => new BatimentPossedeDto
        {
            building = id, district_name = district,
            name_i18n = enseigne == null ? null : new NomDeBatimentI18nDto { key = "k", @params = new NomDeBatimentParamsDto { enseigne = enseigne } },
        };

        private static string Texte(Transform t) => t.GetComponent<TextMeshProUGUI>().text;

        private static Button BoutonDe(Transform racine, string chemin)
        {
            Transform t = racine.Find(chemin);
            Assert.IsNotNull(t, "« " + chemin + " » introuvable sous FiliereRoot");
            Button b = t.GetComponent<Button>();
            Assert.IsNotNull(b, "« " + chemin + " » n'est pas un bouton");
            return b;
        }

        private static IEnumerator Jusque(Func<bool> condition, float maxS = 15f)
        {
            float t0 = Time.realtimeSinceStartup;
            while (!condition() && Time.realtimeSinceStartup - t0 < maxS) yield return null;
        }

        private static GameObject PoserUnEventSystem() =>
            EventSystem.current == null ? new GameObject("fil_es", typeof(EventSystem), typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule)) : null;

        /// <summary>Tout `Graphic` sous `t` porte son CanvasRenderer ET est un MaskableGraphic (la feuille défile sous un RectMask2D) ; anti-vacuité : il y en a.</summary>
        private static void GardesStructurelles(Transform t, string quoi)
        {
            Graphic[] g = t.GetComponentsInChildren<Graphic>(true);
            Assert.Greater(g.Length, 0, "anti-vacuité : " + quoi + " porte des Graphic");
            Assert.IsEmpty(g.Where(x => x.GetComponent<CanvasRenderer>() == null).Select(x => x.name), quoi + " : Graphic sans CanvasRenderer (rien ne se dessine, console muette)");
            Assert.IsEmpty(g.Where(x => !(x is MaskableGraphic)).Select(x => x.name), quoi + " : Graphic non MaskableGraphic");
        }

        // ═══ 0. LES PURES : la condition d'offre (§4.b), les phrases d'état, les rangées ═════════════════════════════════════════════

        [Test]
        [Category("EcranFiliere")]
        public void A1_GesteOffert_SeulementSiQueueNonLibereEtCandidats_AbsentSinon()
        {
            Assert.IsTrue(FiliereScreenController.GesteAccrocherOffert(Chaine(false, "b-1")), "témoin : une queue qui ne libère pas + un candidat ⇒ offert (sans lui, les ABSENT ne prouvent rien)");
            Assert.IsFalse(FiliereScreenController.GesteAccrocherOffert(Chaine(true, "b-1")), "la queue libère DÉJÀ (clé SERVIE `clean_enough_to_release`) ⇒ absent — aucun seuil écrit en dur");
            Assert.IsFalse(FiliereScreenController.GesteAccrocherOffert(Chaine(false)), "`next_stage_candidates` = `[]` ⇒ absent");
            Assert.IsFalse(FiliereScreenController.GesteAccrocherOffert(Chaine(false, (string[])null)), "clé non servie ⇒ absent (jamais offert sur du silence)");
            Assert.IsFalse(FiliereScreenController.GesteAccrocherOffert(Chaine(false, "", null)), "des ids vides ne sont pas des candidats");
            Assert.IsFalse(FiliereScreenController.GesteAccrocherOffert(new LaunderingPipelineDto { stages = new LaunderingStageDto[0], next_stage_candidates = new[] { "b-1" } }), "aucune étape ⇒ absent");
            Assert.IsFalse(FiliereScreenController.GesteAccrocherOffert(new LaunderingPipelineDto
            {
                stages = new[] { Stage("n1", 1, "PARTIAL"), Stage("n2", 2, "PARTIAL") }, next_stage_candidates = new[] { "b-1" },
            }), "aucune étape `terminal` ⇒ pas de queue ⇒ absent");
            Assert.IsFalse(FiliereScreenController.GesteAccrocherOffert(null));
            // la queue est l'étape `terminal`, pas la dernière du tableau ni la plus haute : une étape libérante qui n'est PAS la queue ne ferme pas le geste
            var dto = new LaunderingPipelineDto
            {
                stages = new[] { Stage("n1", 1, "PARTIAL", libere: true), Stage("n2", 2, "MOSTLY_CLEAN", terminal: true) },
                next_stage_candidates = new[] { "b-1" },
            };
            Assert.AreEqual("n2", FiliereScreenController.QueueDe(dto).node);
            Assert.IsTrue(FiliereScreenController.GesteAccrocherOffert(dto), "seule la QUEUE compte (§4.b)");
        }

        [Test]
        [Category("EcranFiliere")]
        public void A2_PhraseDEtat_N9QuandLaQueueLibere_N7QuandAucunCandidat_RienSinon_OctetsFR()
        {
            Assert.AreEqual("La fili\u00E8re est compl\u00E8te" + Nbsp + ": l\u2019argent sort au bout.", FiliereScreenController.PhraseDEtatDeLAjout(Chaine(true, "b-1")), "n° 9 : U+00A0 devant « : », U+2019");
            Assert.AreEqual("Aucun b\u00E2timent \u00E0 vous ne peut porter d\u2019\u00E9tape.", FiliereScreenController.PhraseDEtatDeLAjout(Chaine(false)), "n° 7 : `[]` SERVI ⇒ la raison se dit");
            Assert.IsNull(FiliereScreenController.PhraseDEtatDeLAjout(Chaine(false, "b-1")), "geste offert ⇒ aucune phrase d'état");
            Assert.IsNull(FiliereScreenController.PhraseDEtatDeLAjout(Chaine(false, (string[])null)), "clé non servie ⇒ on ne dit pas « aucun bâtiment »");
            Assert.IsNull(FiliereScreenController.PhraseDEtatDeLAjout(new LaunderingPipelineDto { stages = new LaunderingStageDto[0], next_stage_candidates = new string[0] }), "pas de chaîne ⇒ rien");
        }

        [Test]
        [Category("EcranFiliere")]
        public void A3_LibelleDeRangee_EnseigneEtDistrict_SansSeparateurOrphelin_RangSiAucunNom()
        {
            Assert.AreEqual("D\u00E9p\u00F4t Oster \u00B7 La Lisi\u00E8re", FiliereScreenController.LibelleDeRangee(Batiment("b-1", "D\u00E9p\u00F4t Oster", "La Lisi\u00E8re"), 1), "les deux servis");
            Assert.AreEqual("Cave Brennar", FiliereScreenController.LibelleDeRangee(Batiment("b-2", "Cave Brennar", ""), 2), "district vide ⇒ l'enseigne SEULE, sans « · » orphelin");
            Assert.AreEqual("Cave Brennar", FiliereScreenController.LibelleDeRangee(Batiment("b-2", "Cave Brennar", "  "), 2), "district blanc ⇒ idem");
            Assert.AreEqual("Cave Brennar", FiliereScreenController.LibelleDeRangee(Batiment("b-2", "Cave Brennar", null), 2), "district absent ⇒ idem");
            Assert.AreEqual("03", FiliereScreenController.LibelleDeRangee(null, 3), "bâtiment inconnu ⇒ le rang de la rangée, jamais un nom inventé");
            Assert.AreEqual("03", FiliereScreenController.LibelleDeRangee(Batiment("b-3", null, ""), 3), "ni enseigne ni district ⇒ le rang seul");
            Assert.AreEqual("02 \u00B7 La Lisi\u00E8re", FiliereScreenController.LibelleDeRangee(Batiment("b-3", " ", "La Lisi\u00E8re"), 2), "pas d'enseigne mais un district ⇒ rang + district");
        }

        // ═══ 1. LA FORME DU PIED : place, ordre de fratrie, garde structurelle ═══════════════════════════════════════════════════════

        [UnityTest]
        [Category("EcranFiliere")]
        public IEnumerator B1_GesteOffert_PiedDerniereFratrie_APresBlanchir_LibellesFRExacts_GardeStructurelle()
        {
            FiliereScreenController ecran = Monter();
            ecran.PoserLaPlanquePourTest("NOMINAL", "facade-1", "planque-1");
            ecran.RendrePourTest(Chaine(false, "b-1", "b-2"), Liste(), null);
            yield return null; yield return null;
            Transform r = Racine();
            Transform pied = r.Find("Pied");
            Assert.IsTrue(pied.gameObject.activeSelf, "le geste est offert : le pied est actif");
            Assert.AreEqual(r.childCount - 1, pied.GetSiblingIndex(), "ordre de fratrie : feuille FERMÉE, le pied reste le DERNIER enfant de la racine (maquette ㊵, cadres 137/138/140/142)");

            Button acc = BoutonDe(r, "Pied/BoutonAccrocher");
            Assert.AreEqual("ACCROCHER UNE \u00C9TAPE", acc.GetComponentInChildren<TextMeshProUGUI>().text, "n° 1, rendu en capitales comme « Blanchir »");
            Assert.AreEqual("au bout de la cha\u00EEne, sur un b\u00E2timent \u00E0 vous", Texte(pied.Find("SousAccrocher")), "n° 2 : la sous-note");
            Assert.IsNotNull(pied.Find("BoutonBlanchir"), "témoin : BLANCHIR est au pied aussi — le nouveau geste est SON FRÈRE");
            int ib = pied.Find("BoutonBlanchir").GetSiblingIndex(), isb = pied.Find("SousBlanchir").GetSiblingIndex(), irb = pied.Find("ResultatBlanchir").GetSiblingIndex();
            int ia = acc.transform.GetSiblingIndex(), isa = pied.Find("SousAccrocher").GetSiblingIndex(), ira = pied.Find("ResultatAccrocher").GetSiblingIndex();
            Assert.IsTrue(ib < isb && isb < irb && irb < ia && ia < isa && isa < ira,
                $"ordre dans le pied : (bouton, sous-note, résultat) de BLANCHIR PUIS (bouton, sous-note, résultat) d'ACCROCHER — vu {ib},{isb},{irb} puis {ia},{isa},{ira}");
            Assert.IsTrue(acc.interactable, "offert ⇒ allumé (un geste absent n'est jamais éteint)");
            GardesStructurelles(pied, "le pied");
        }

        [UnityTest]
        [Category("EcranFiliere")]
        public IEnumerator B2_GesteAbsent_JamaisEteint_LaRaisonSeDit_Temoin()
        {
            FiliereScreenController ecran = Monter();
            ecran.RendrePourTest(Chaine(false, "b-1"), Liste(), null);
            yield return null; yield return null;
            Transform r = Racine();
            Assert.IsNotNull(r.Find("Pied/BoutonAccrocher"), "le monde qui fait mordre le témoin : queue qui ne libère pas + un candidat ⇒ le bouton est là (sans planque : il est seul au pied)");
            Assert.IsNull(r.Find("Pied/BoutonBlanchir"), "précondition : pas de planque ⇒ pas de BLANCHIR");

            ecran.RendrePourTest(Chaine(true, "b-1"), Liste(), null);
            yield return null; yield return null;
            Assert.IsNull(r.Find("Pied/BoutonAccrocher"), "la queue libère : le geste est ABSENT (pas éteint : aucun objet)");
            Assert.AreEqual("La fili\u00E8re est compl\u00E8te" + Nbsp + ": l\u2019argent sort au bout.", Texte(r.Find("Pied/EtatAccrocher")), "n° 9 prend la place du geste");

            ecran.RendrePourTest(Chaine(false), Liste(), null);
            yield return null; yield return null;
            Assert.IsNull(r.Find("Pied/BoutonAccrocher"), "aucun candidat : ABSENT");
            Assert.AreEqual("Aucun b\u00E2timent \u00E0 vous ne peut porter d\u2019\u00E9tape.", Texte(r.Find("Pied/EtatAccrocher")), "n° 7 prend la place du geste");

            ecran.RendrePourTest(Chaine(false, (string[])null), Liste(), null);
            yield return null; yield return null;
            Assert.IsNull(r.Find("Pied/BoutonAccrocher"), "clé non servie : ABSENT");
            Assert.IsFalse(r.Find("Pied").gameObject.activeSelf, "clé non servie, sans planque : le pied reste éteint (rien à dire)");

            ecran.RendrePourTest(Chaine(false, "b-1"), Liste(), null);
            ecran.RendrePourTest(Chaine(false, "b-1"), Liste(), null);
            yield return null; yield return null;
            Assert.AreEqual(1, r.GetComponentsInChildren<Button>(true).Count(b => b.name == "BoutonAccrocher" && b.gameObject.activeInHierarchy), "deux rendus dans la même image : UN seul bouton, jamais deux");
        }

        // ═══ 2. LA FEUILLE : trois temps, rien n'est envoyé avant la confirmation ═════════════════════════════════════════════════════

        [UnityTest, Timeout(60000)]
        [Category("EcranFiliere")]
        public IEnumerator C1_BoutonOuvreLaFeuille_RangeesNommees_ConfirmationSurLaRangeeChoisie_AucunPostAvantLaConfirmation()
        {
            DemarrerLeBack();
            FiliereScreenController ecran = Monter();
            ecran.SetToken("jeton-de-test");
            ecran.PoserLesPossedesPourTest(new[] { Batiment("b-1", "D\u00E9p\u00F4t Oster", "La Lisi\u00E8re"), Batiment("b-2", "Cave Brennar", "") });   // b-3 : inconnu
            ecran.RendrePourTest(Chaine(false, "b-1", "b-2", "b-3"), Liste(), null);
            yield return null; yield return null;
            Transform r = Racine();
            GameObject es = PoserUnEventSystem();
            try
            {
                Assert.IsFalse(ecran.FeuilleOuverte, "précondition : feuille fermée");
                Assert.IsTrue(ProductionClickSupport.Click(BoutonDe(r, "Pied/BoutonAccrocher")), "le clic atteint un gestionnaire");
                Assert.IsTrue(ecran.FeuilleOuverte, "temps 2 : le bouton ouvre la feuille");

                // ordre de fratrie, feuille OUVERTE : voile puis panneau, derniers enfants de la racine, au-dessus du pied
                Transform voile = r.Find(FiliereScreenController.NomFeuilleVoile), panneau = r.Find(FiliereScreenController.NomFeuillePanneau);
                Assert.IsNotNull(voile); Assert.IsNotNull(panneau);
                Assert.AreEqual(r.childCount - 1, panneau.GetSiblingIndex(), "le panneau est le DERNIER enfant de la racine");
                Assert.AreEqual(r.childCount - 2, voile.GetSiblingIndex(), "le voile le précède, juste dessous");
                Assert.Less(r.Find("Pied").GetSiblingIndex(), voile.GetSiblingIndex(), "le pied est SOUS le voile (sinon la feuille est recouverte par le geste)");
                Assert.IsTrue(voile.GetComponent<Image>().raycastTarget, "le voile BARRE le clic : rien sous la feuille ne reçoit le geste");
                Assert.IsTrue(voile.GetComponent<LayoutElement>().ignoreLayout && panneau.GetComponent<LayoutElement>().ignoreLayout, "hors mise en page : la racine est une pile, la feuille la survole");
                GardesStructurelles(voile, "le voile");
                GardesStructurelles(panneau, "le panneau de la feuille");

                // les mots (octets FR exacts de §5) : titre, prix, effet — avant de confirmer
                Assert.AreEqual("O\u00D9 ACCROCHER CETTE \u00C9TAPE", Texte(panneau.Find("Titre")), "n° 3");
                Assert.AreEqual("Rien \u00E0 payer" + Nbsp + ": chaque \u00E9tape prend sa part sur l\u2019argent qui la traverse.", Texte(panneau.Find("Prix")), "n° 4 : le PRIX, sans aucun chiffre");
                Assert.AreEqual("L\u2019argent ne sort pas encore de cette cha\u00EEne. Une \u00E9tape de plus la rapproche de sa sortie.", Texte(panneau.Find("Effet")), "n° 5 : l'EFFET, l'acquis seulement");
                Assert.IsFalse(Regex.IsMatch(Texte(panneau.Find("Prix")) + Texte(panneau.Find("Effet")), @"\d"), "aucun chiffre promis (R2.2)");

                // une rangée par candidat, nommée par les enseignes SERVIES ; district vide ⇒ enseigne seule ; inconnu ⇒ le rang
                Transform contenu = panneau.Find("Liste/Contenu");
                Assert.IsNotNull(contenu, "la liste est dans une fenêtre qui défile");
                Assert.AreEqual(3, contenu.childCount, "une rangée par id de `next_stage_candidates`");
                Assert.AreEqual("D\u00E9p\u00F4t Oster \u00B7 La Lisi\u00E8re", Texte(contenu.Find("Rangee_1/Choix/Libelle")));
                Assert.AreEqual("Cave Brennar", Texte(contenu.Find("Rangee_2/Choix/Libelle")), "district vide : pas de séparateur orphelin");
                Assert.AreEqual("03", Texte(contenu.Find("Rangee_3/Choix/Libelle")), "bâtiment sans enseigne : son rang de rangée, jamais un nom inventé");
                Assert.IsNotNull(panneau.Find("Liste").GetComponent<ScrollRect>(), "la fenêtre défile (ListeDefilante.Equiper)");
                for (int i = 1; i <= 3; i++) Assert.IsFalse(contenu.Find("Rangee_" + i + "/Confirmer").gameObject.activeSelf, "aucune confirmation avant le choix d'une rangée");

                // temps 3 : choisir une rangée fait apparaître SA confirmation — et rien d'autre ; toujours aucune requête
                Assert.IsTrue(ProductionClickSupport.Click(BoutonDe(contenu, "Rangee_2/Choix")));
                Assert.AreEqual("b-2", ecran.ChoixDeLaFeuille);
                Assert.IsTrue(contenu.Find("Rangee_2/Confirmer").gameObject.activeSelf, "la rangée choisie porte « Accrocher ici »");
                Assert.IsFalse(contenu.Find("Rangee_1/Confirmer").gameObject.activeSelf || contenu.Find("Rangee_3/Confirmer").gameObject.activeSelf, "les autres rangées n'en portent pas");
                Assert.AreEqual("Accrocher ici", Texte(contenu.Find("Rangee_2/Confirmer/Libelle")), "n° 6");
                yield return null;
                Assert.AreEqual(0, Posts(), "IRRÉVERSIBLE : ouvrir la feuille et choisir une rangée n'envoient RIEN");
                Assert.AreEqual(0, ecran.AjoutsEnvoyes);

                // annuler : la feuille disparaît, le pied reprend sa place de dernier enfant, rien n'est parti
                Assert.IsTrue(ProductionClickSupport.Click(BoutonDe(panneau, "Annuler")));
                Assert.IsFalse(ecran.FeuilleOuverte);
                Assert.IsNull(r.Find(FiliereScreenController.NomFeuillePanneau), "le panneau n'est plus un enfant de la racine");
                Assert.IsNull(r.Find(FiliereScreenController.NomFeuilleVoile), "ni le voile");
                Assert.AreEqual(r.childCount - 1, r.Find("Pied").GetSiblingIndex(), "le pied est de nouveau le dernier enfant");
                yield return null;
                Assert.AreEqual(0, Posts(), "annuler n'envoie rien");
            }
            finally { if (es != null) Object.DestroyImmediate(es); }
        }

        /// <summary>Passe UI/UX v3 O5 + O6 : la rangée choisie se marque, « Accrocher ici » tient ENTIER dans la fenêtre (rang du haut comme du bas, au-delà de la
        /// fenêtre), et la feuille passe au-dessus du chrome. L'EFFET est mesuré (les rects à l'écran), pas la formule de hauteur.</summary>
        [UnityTest, Timeout(60000)]
        [Category("EcranFiliere")]
        public IEnumerator C2_AccrocherIci_TientEntierDansLaFenetre_QuelQueSoitLeRang_EtLeChoixEstMarque()
        {
            DemarrerLeBack();
            FiliereScreenController ecran = Monter();
            ecran.SetToken("jeton-de-test");
            string[] ids = Enumerable.Range(1, 12).Select(i => "b-" + i).ToArray();
            ecran.PoserLesPossedesPourTest(ids.Select(i => Batiment(i, "Cave " + i, "La Lisière")).ToArray());
            ecran.RendrePourTest(Chaine(false, ids), Liste(), null);
            yield return null; yield return null;
            ecran.OuvrirLaFeuille();
            yield return null; yield return null;
            Transform r = Racine();
            Transform panneau = r.Find(FiliereScreenController.NomFeuillePanneau), contenu = panneau.Find("Liste/Contenu");
            var fenetre = (RectTransform)panneau.Find("Liste");
            foreach (GameObject modale in new[] { r.Find(FiliereScreenController.NomFeuilleVoile).gameObject, panneau.gameObject })
            {
                Canvas c = modale.GetComponent<Canvas>();
                Assert.IsTrue(c != null && c.overrideSorting && c.sortingOrder > c.rootCanvas.sortingOrder, modale.name + " : au-dessus du chrome du shell");
                Assert.IsNotNull(modale.GetComponent<GraphicRaycaster>(), modale.name + " : sans lui, un Canvas imbriqué ne reçoit aucun toucher");
            }
            foreach (int rang in new[] { 1, 3, 7, 12 })
            {
                ecran.ChoisirLaRangee(ids[rang - 1]);
                yield return null;
                Canvas.ForceUpdateCanvases();
                var confirmer = (RectTransform)contenu.Find("Rangee_" + rang + "/Confirmer");
                var coins = new Vector3[4];
                confirmer.GetWorldCorners(coins);
                float bas = fenetre.InverseTransformPoint(coins[0]).y, haut = fenetre.InverseTransformPoint(coins[1]).y;
                Assert.Greater(confirmer.rect.height, 1f, "contrôle : la confirmation a une hauteur");
                Assert.GreaterOrEqual(bas, fenetre.rect.yMin - 0.5f, $"rang {rang} : « Accrocher ici » est coupé en bas");
                Assert.LessOrEqual(haut, fenetre.rect.yMax + 0.5f, $"rang {rang} : « Accrocher ici » est coupé en haut");
                for (int i = 1; i <= ids.Length; i++)
                    Assert.AreEqual(i == rang, contenu.Find($"Rangee_{i}/Choix/{FiliereScreenController.NomMarqueDeChoix}").gameObject.activeSelf, $"la marque est sur la seule rangée {rang} (rangée {i})");
            }
        }

        // ═══ 3. LE SUCCÈS : 201 ⇒ POST exact, feuille fermée, écran RELU, rang de la queue relue ═════════════════════════════════════

        [UnityTest, Timeout(60000)]
        [Category("EcranFiliere")]
        public IEnumerator D1_Succes_PostExact_EcranRelu_RangDeLaQueueRelue_LeGesteLaisseSaPlaceALaPhraseComplete()
        {
            DemarrerLeBack();
            FiliereScreenController ecran = Monter();
            ecran.SetToken("jeton-de-test");
            yield return Jusque(() => ecran.RenduTermine);   // l'écran se charge seul (Start → Amorcer → Charger) sur l'écouteur
            yield return null;
            Transform r = Racine();
            Assert.AreEqual(2, ecran.OrdreAffiche.Count, "précondition : deux étapes servies, rendues");
            Assert.IsNotNull(ecran.PossedesLus, "les bâtiments sont GARDÉS (`PossedesLus`), pas jetés");
            GameObject es = PoserUnEventSystem();
            try
            {
                Assert.IsTrue(ProductionClickSupport.Click(BoutonDe(r, "Pied/BoutonAccrocher")));
                Transform contenu = r.Find(FiliereScreenController.NomFeuillePanneau + "/Liste/Contenu");
                Assert.AreEqual(3, contenu.childCount, "les 3 candidats SERVIS par `/pipeline`");
                Assert.AreEqual("D\u00E9p\u00F4t Oster \u00B7 La Lisi\u00E8re", Texte(contenu.Find("Rangee_1/Choix/Libelle")), "la rangée est nommée par `me/buildings` lu par l'écran lui-même");
                Assert.IsTrue(ProductionClickSupport.Click(BoutonDe(contenu, "Rangee_1/Choix")));
                int avantLectures = Recues().Count(x => x.StartsWith("GET /v1/operational/laundering/n1/pipeline"));
                Assert.IsTrue(ProductionClickSupport.Click(BoutonDe(contenu, "Rangee_1/Confirmer")));
                yield return Jusque(() => ecran.AjoutsEnvoyes == 1 && !ecran.EnvoiEnCours && ecran.LigneDeLAjout != null);
                yield return null;   // `ViderListe` détruit sans détacher : l'ancien pied (bouton, résultat vide) reste enfant jusqu'à la fin de l'image — `Find` rendrait l'ancien

                List<string> recu = Recues();
                string post = recu.FirstOrDefault(x => x.StartsWith("POST /v1/operational/laundering/stage "));
                Assert.IsNotNull(post, "le POST part : " + string.Join(" | ", recu));
                Assert.AreEqual("POST /v1/operational/laundering/stage {\"from_node_id\":\"n2\",\"building_id\":\"b-1\"}", post,
                    "le corps est EXACTEMENT {from_node_id (la QUEUE), building_id (la rangée choisie)} — le back rejette tout autre champ");
                Assert.AreEqual(1, Posts(), "un seul POST");
                int iPost = recu.FindIndex(x => x.StartsWith("POST /v1/operational/laundering/stage "));
                Assert.IsTrue(recu.Skip(iPost + 1).Any(x => x.StartsWith("GET /v1/operational/laundering/n1/pipeline")), "puis la filière est RELUE (`Charger()`) : " + string.Join(" | ", recu));
                Assert.Greater(recu.Count(x => x.StartsWith("GET /v1/operational/laundering/n1/pipeline")), avantLectures);

                Assert.IsFalse(ecran.FeuilleOuverte, "la feuille est fermée");
                Assert.AreEqual(3, ecran.OrdreAffiche.Count, "la chaîne se redessine avec UNE étape de plus");
                Assert.IsNull(r.Find("Pied/BoutonAccrocher"), "la queue relue libère : le geste DISPARAÎT (jamais éteint)");
                Assert.AreEqual("La fili\u00E8re est compl\u00E8te" + Nbsp + ": l\u2019argent sort au bout.", Texte(r.Find("Pied/EtatAccrocher")), "n° 9 prend sa place");
                Assert.AreEqual("Une \u00E9tape de plus" + Nbsp + ": la cha\u00EEne en compte 3.", Texte(r.Find("Pied/ResultatAccrocher")),
                    "n° 8 : {rang} = le `stage_index` (3) de la queue RELUE, pas un compte local ni `ResultId`");
                Assert.AreEqual(r.childCount - 1, r.Find("Pied").GetSiblingIndex(), "le pied est le dernier enfant");
                Assert.IsFalse(ecran.EnvoiEnCours, "l'anti-double-envoi est relâché");
            }
            finally { if (es != null) Object.DestroyImmediate(es); }
        }

        // ═══ 4. LE REFUS : « Impossible d'accrocher cette étape. » — jamais la prose de dev — puis l'écran se RELIT ═════════════════════

        [UnityTest, Timeout(60000)]
        [Category("EcranFiliere")]
        public IEnumerator E1_Refus_LigneDActionSeule_JamaisMessage_RelectureAnnoncee_EnvoiRelache()
        {
            DemarrerLeBack();
            statutPost = 409;
            corpsRefus = "{\"ok\":false,\"payload\":{\"error\":{\"code\":\"RESOURCE_STATE_CONFLICT\",\"message\":\"message de dev, jamais montr\u00E9\",\"user_facing_i18n_key\":\"error.resource.state_conflict\"}}}";
            FiliereScreenController ecran = Monter();
            ecran.SetToken("jeton-de-test");
            yield return Jusque(() => ecran.RenduTermine);
            yield return null;
            // le catalogue est posé APRÈS le premier chargement (son amorçage l'aurait écrasé) : une phrase générique SERVIE existe quand le refus arrive — et ne doit pas se montrer
            I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string> { { "error.resource.state_conflict", "Un conflit d\u2019\u00E9tat (phrase g\u00E9n\u00E9rique servie)." } });
            Transform r = Racine();
            GameObject es = PoserUnEventSystem();
            try
            {
                Assert.IsTrue(ProductionClickSupport.Click(BoutonDe(r, "Pied/BoutonAccrocher")));
                Transform contenu = r.Find(FiliereScreenController.NomFeuillePanneau + "/Liste/Contenu");
                Assert.IsTrue(ProductionClickSupport.Click(BoutonDe(contenu, "Rangee_1/Choix")));
                retardPipelineMs = 700;   // la relecture dure : le temps de LIRE la phrase n° 11 sous le geste
                Assert.IsTrue(ProductionClickSupport.Click(BoutonDe(contenu, "Rangee_1/Confirmer")));
                yield return Jusque(() => r.Find("Pied/RelectureAccrocher") != null, 5f);
                Transform relit = r.Find("Pied/RelectureAccrocher");
                Assert.IsNotNull(relit, "n° 11 : sur TOUT refus, « on la relit » se dit sous le geste le temps de la relecture");
                Assert.AreEqual("La cha\u00EEne a boug\u00E9" + Nbsp + ": on la relit.", Texte(relit));
                yield return Jusque(() => ecran.AjoutsEnvoyes == 1 && !ecran.EnvoiEnCours && ecran.LigneDeLAjout != null);
                yield return null;   // idem D1 : l'ancien pied détruit n'est plus enfant à l'image suivante

                Assert.AreEqual("Impossible d\u2019accrocher cette \u00E9tape.", ecran.LigneDeLAjout,
                    "n° 12 + le point de `LigneDAction` : l'ÉCHEC seul — ni la phrase générique servie, ni le message de dev, ni un code");
                Assert.AreEqual("Impossible d\u2019accrocher cette \u00E9tape.", Texte(r.Find("Pied/ResultatAccrocher")), "…et c'est ce que le joueur LIT, sous le geste");
                string tout = string.Join(" | ", r.GetComponentsInChildren<TextMeshProUGUI>(true).Select(t => t.text));
                StringAssert.DoesNotContain("message de dev", tout, "la prose de développeur n'est JAMAIS montrée");
                StringAssert.DoesNotContain("409", tout, "ni un code HTTP");
                StringAssert.DoesNotContain("conflit", tout.ToLowerInvariant(), "ni la phrase générique servie (LigneDAction la jette : famille `error.resource.`)");
                List<string> recu = Recues();
                int iPost = recu.FindIndex(x => x.StartsWith("POST /v1/operational/laundering/stage "));
                Assert.IsTrue(recu.Skip(iPost + 1).Any(x => x.StartsWith("GET /v1/operational/laundering/n1/pipeline")), "le refus aussi RELIT l'écran (les cinq refus disent « l'écran est périmé »)");
                Assert.IsFalse(ecran.FeuilleOuverte, "la feuille est fermée");
                Assert.IsFalse(ecran.EnvoiEnCours, "refus : l'anti-double-envoi est RELÂCHÉ (sinon plus jamais de geste)");
                Assert.IsNotNull(r.Find("Pied/BoutonAccrocher"), "après la relecture, c'est la condition §4.b qui décide : la queue ne libère toujours pas ⇒ le geste est revenu");
                Assert.AreEqual(r.childCount - 1, r.Find("Pied").GetSiblingIndex(), "le pied est le dernier enfant");
            }
            finally { if (es != null) Object.DestroyImmediate(es); }
        }

        // ═══ 5. L'ANTI-DOUBLE-ENVOI : un seul POST, quoi qu'on fasse pendant qu'il vole ════════════════════════════════════════════

        [UnityTest, Timeout(60000)]
        [Category("EcranFiliere")]
        public IEnumerator F1_PendantUnEnvoi_LeSecondClic_EtUnSecondAccrocher_NeFontPasPartirDeSecondPost()
        {
            DemarrerLeBack();
            FiliereScreenController ecran = Monter();
            ecran.SetToken("jeton-de-test");
            yield return Jusque(() => ecran.RenduTermine);
            yield return null;
            Transform r = Racine();
            GameObject es = PoserUnEventSystem();
            try
            {
                Assert.IsTrue(ProductionClickSupport.Click(BoutonDe(r, "Pied/BoutonAccrocher")));
                Transform contenu = r.Find(FiliereScreenController.NomFeuillePanneau + "/Liste/Contenu");
                Assert.IsTrue(ProductionClickSupport.Click(BoutonDe(contenu, "Rangee_1/Choix")));
                Button confirmer = BoutonDe(contenu, "Rangee_1/Confirmer");
                retardPostMs = 800;   // le POST vole assez longtemps pour qu'on frappe deux fois
                Assert.IsTrue(ProductionClickSupport.Click(confirmer));
                Assert.IsTrue(ecran.EnvoiEnCours, "le drapeau est posé AVANT le `yield` du POST (synchrone au clic)");
                Assert.IsFalse(confirmer.interactable, "la confirmation est ÉTEINTE tant que l'envoi vole");
                Assert.AreEqual(PiedDEcran.Couleurs(PiedDEcran.Forme.Cta6, PiedDEcran.Etat.Eteint).libelle, confirmer.GetComponentInChildren<TextMeshProUGUI>().color,
                    "…et PEINTE éteinte (Transition.None : `interactable` seul n'éteint rien à l'écran)");
                Assert.IsFalse(BoutonDe(contenu, "Rangee_2/Choix").interactable, "…et toute la feuille avec elle");
                Assert.IsTrue(ProductionClickSupport.Click(confirmer), "second clic (le handler est atteint)…");
                StartCoroutineDirect(ecran);                                        // …et un second Accrocher, contournant le bouton
                ecran.OuvrirLaFeuille();                                            // …et une réouverture : refusée aussi
                yield return Jusque(() => ecran.AjoutsEnvoyes >= 1 && !ecran.EnvoiEnCours && ecran.LigneDeLAjout != null);
                yield return null;
                Assert.AreEqual(1, ecran.AjoutsEnvoyes, "UN seul envoi compté par l'écran");
                Assert.AreEqual(1, Posts(), "…et UN seul POST reçu par le back : deux POST concurrents sur la même queue FOURCHENT la chaîne (spec §7)");
                Assert.IsFalse(ecran.EnvoiEnCours, "relâché à la fin");
            }
            finally { if (es != null) Object.DestroyImmediate(es); }
        }

        private void StartCoroutineDirect(FiliereScreenController ecran) => hote.GetComponent<MonoBehaviour>().StartCoroutine(ecran.Accrocher("n2", "b-2"));

        // ═══ 6. LE CLIENT : AddStage ne touche pas `Post`, et envoie exactement deux champs ═════════════════════════════════════════════

        [Test]
        [Category("EcranFiliere")]
        public void G1_AddStageRequestDto_PorteExactementDeuxChamps_EtLeResultatQuatre()
        {
            string corps = JsonUtility.ToJson(new AddStageRequestDto { from_node_id = "n2", building_id = "b-1" });
            Assert.AreEqual("{\"from_node_id\":\"n2\",\"building_id\":\"b-1\"}", corps, "le back rejette tout autre champ (allowlist de 2)");
            var res = JsonUtility.FromJson<AddStageResultEnvelope>("{\"payload\":{\"data\":{\"from_node_id\":\"n2\",\"node_id\":\"n3\",\"building_id\":\"b-1\",\"stage_index\":3}}}").payload.data;
            Assert.AreEqual("n3", res.node_id); Assert.AreEqual(3, res.stage_index); Assert.AreEqual("b-1", res.building_id); Assert.AreEqual("n2", res.from_node_id);
            var pipe = JsonUtility.FromJson<LaunderingPipelineEnvelope>(
                "{\"payload\":{\"data\":{\"stages\":[" + Etape("n1", "b-0", 1, "PARTIAL", true, true) + "],\"next_stage_candidates\":[\"b-1\"],\"next_stage_blocked\":[{\"building_id\":\"b-5\",\"blocked_reason\":\"ALREADY_HOSTS_NODE\",\"blocked_reason_i18n\":\"filiere.refus.x\"}]}}}").payload.data;
            Assert.AreEqual("b-0", pipe.stages[0].building_id, "`building_id` n'est plus jeté en silence (forme G)");
            Assert.AreEqual(1, pipe.stages[0].stage_index);
            Assert.IsTrue(pipe.stages[0].clean_enough_to_release, "`clean_enough_to_release` est lu");
            Assert.AreEqual("b-1", pipe.next_stage_candidates[0]);
            Assert.AreEqual("ALREADY_HOSTS_NODE", pipe.next_stage_blocked[0].blocked_reason);
            Assert.AreEqual("filiere.refus.x", pipe.next_stage_blocked[0].blocked_reason_i18n);
        }

        [Test]
        [Category("EcranFiliere")]
        public void G2_Source_LeHelperPostNEstPasModifie_EtLeGesteNeLitJamaisLeMessage()
        {
            string client = File.ReadAllText(Path.Combine(Application.dataPath, "Scripts", "Operational", "Laundering", "LaunderingClient.cs"));
            StringAssert.Contains("return Post(Url(\"laundering/stage\"), body, bearer,", client, "AddStage passe par `Post`, tel quel");
            string ecran = File.ReadAllText(Path.Combine(Application.dataPath, "Scripts", "Operational", "Filiere", "FiliereScreenController.cs"));
            int debut = ecran.IndexOf("public IEnumerator Accrocher(", StringComparison.Ordinal), fin = ecran.IndexOf("L'état AVANT tout chargement", StringComparison.Ordinal);
            Assert.Greater(debut, 0); Assert.Greater(fin, debut, "anti-vacuité : le corps de `Accrocher` est lu");
            string corps = ecran.Substring(debut, fin - debut);
            StringAssert.Contains("BuildingCardController.LigneDAction(", corps, "le refus passe par `LigneDAction`");
            StringAssert.DoesNotContain("o.Message", corps, "jamais `ActionOutcome.Message` (prose de développeur)");
            StringAssert.DoesNotContain("ResultId", corps, "`{rang}` vient de la relecture, jamais de `ResultId`");
            StringAssert.Contains("finally { envoiEnCours = false; }", corps, "l'anti-double-envoi est relâché par un `finally` : TOUS les chemins de sortie");
        }

        // ═══ 5. APRÈS « BLANCHIR » : où est l'argent (lot « geste visible », B-1 à B-4) et le double envoi (TD-1297) ═══════════════

        private const string K1 = "L\u2019argent est dans la fili\u00E8re, pas sur votre compte.";
        private const string K2 = "L\u2019argent est dans la fili\u00E8re. Il arrivera sur votre compte au bout.";
        private const string K3 = "L\u2019argent est dans la fili\u00E8re. Il n\u2019en sortira que lorsqu\u2019elle sera compl\u00E8te.";

        private FiliereScreenController MonterAvecPlanque()
        {
            DemarrerLeBack();
            FiliereScreenController ecran = Monter();
            ecran.SetToken("jeton-de-test");
            ecran.PoserLaPlanquePourTest("NOMINAL", "facade-1", "planque-1");
            ecran.RendrePourTest(Chaine(false, "b-1"), Liste(), null);
            return ecran;
        }

        private int Injections() => Recues().Count(x => x.StartsWith("POST /v1/operational/laundering/inject "));

        [Test]
        [Category("EcranFiliere")]
        public void F1_PhraseApresBlanchir_QueuePropre_QueueSale_NoeudAbsent_RelectureRatee()
        {
            LaunderingPipelineDto avant = Chaine(false, "b-1");
            Assert.AreEqual(K2, FiliereScreenController.PhraseApresBlanchir(avant, Chaine(true, "b-1"), "n1"), "queue propre");
            Assert.AreEqual(K3, FiliereScreenController.PhraseApresBlanchir(avant, Chaine(false, "b-1"), "n1"), "queue sale");
            Assert.AreEqual(K1, FiliereScreenController.PhraseApresBlanchir(avant, Chaine(true, "b-1"), "n9"), "nœud d'une AUTRE filière, même avec une queue propre");
            Assert.AreEqual(K1, FiliereScreenController.PhraseApresBlanchir(avant, avant, "n1"), "relecture ratée : le même objet qu'avant");
            Assert.AreEqual(K1, FiliereScreenController.PhraseApresBlanchir(null, null, "n1"), "rien de rendu");
            var sansQueue = new LaunderingPipelineDto { stages = new[] { Stage("n1", 1, "PARTIAL") } };
            Assert.AreEqual(K1, FiliereScreenController.PhraseApresBlanchir(avant, sansQueue, "n1"), "pas de queue");
        }

        [UnityTest, Timeout(60000)]
        [Category("EcranFiliere")]
        public IEnumerator F2_Succes_PlanqueVidee_LaLigneSurvitALaRelecture_AuDessusDAccrocher()
        {
            FiliereScreenController ecran = MonterAvecPlanque();
            yield return ecran.Blanchir();
            yield return null;   // `Destroy` est différé : l'ancien pied reste enfant jusqu'à la fin de l'image
            Transform pied = Racine().Find("Pied");
            Assert.AreEqual(1, Injections(), "le POST part");
            Assert.IsNull(pied.Find("BoutonBlanchir"), "le monde du cas : la relecture ne trouve plus de planque, le bouton est parti");
            Transform ligne = pied.Find("ResultatBlanchir");
            Assert.IsNotNull(ligne, "la ligne est posée même sans le geste");
            Assert.IsTrue(ligne.gameObject.activeInHierarchy, "et visible");
            Assert.AreEqual(K3, Texte(ligne), "la queue relue (n2) ne libère pas");
            Assert.Less(ligne.GetSiblingIndex(), pied.Find("BoutonAccrocher").GetSiblingIndex(), "K3 se lit AU-DESSUS d'« Accrocher une étape »");
            GardesStructurelles(pied, "le pied");
        }

        [UnityTest, Timeout(60000)]
        [Category("EcranFiliere")]
        public IEnumerator F3_Succes_QueuePropre_LaLigneSAffiche_SansAucunGeste()
        {
            ajoute = true; noeudInjecte = "n3";
            FiliereScreenController ecran = MonterAvecPlanque();
            yield return ecran.Blanchir();
            yield return null;
            Transform pied = Racine().Find("Pied");
            Assert.IsNull(pied.Find("BoutonAccrocher"), "queue propre : pas de geste d'accrochage");
            Assert.IsNull(pied.Find("BoutonBlanchir"), "planque non relue : pas de geste BLANCHIR");
            Assert.IsTrue(pied.gameObject.activeSelf, "le pied est actif (EtatAccrocher l'a déjà réveillé ; le réveil par la ligne seule se prouve en F4)");
            Assert.AreEqual(K2, Texte(pied.Find("ResultatBlanchir")));
            Assert.IsTrue(pied.Find("ResultatBlanchir").gameObject.activeSelf);
        }

        [UnityTest, Timeout(60000)]
        [Category("EcranFiliere")]
        public IEnumerator F4_RelectureRatee_PiedVide_LaLigneDitQuandMemeOuEstLArgent()
        {
            noeudInjecte = "n1";
            FiliereScreenController ecran = MonterAvecPlanque();
            // le pipeline tombe : la relecture échoue
            pipelineEnPanne = true;
            yield return ecran.Blanchir();
            yield return null;
            Transform ligne = Racine().Find("Pied/ResultatBlanchir");
            Assert.IsNotNull(ligne);
            Assert.IsTrue(ligne.gameObject.activeInHierarchy);
            Assert.AreEqual(K1, Texte(ligne));
        }

        [UnityTest, Timeout(60000)]
        [Category("EcranFiliere")]
        public IEnumerator F5_DeuxTouchersDansLaMemeImage_UnSeulEnvoi_PuisLeVerrouEstRelache_SuccesCommeRefus()
        {
            retardInjectMs = 300;
            FiliereScreenController ecran = MonterAvecPlanque();
            ecran.StartCoroutine(ecran.Blanchir());
            ecran.StartCoroutine(ecran.Blanchir());
            Assert.AreEqual(1, ecran.BlanchimentsTentes, "le second toucher est refusé");
            yield return Jusque(() => !ecran.EnvoiEnCours);
            Assert.IsFalse(ecran.EnvoiEnCours);
            Assert.AreEqual(1, Injections(), "un seul POST");

            // contrôle : un appel après la fin compte. La relecture a effacé la planque (le faux back n'en sert pas) : on la repose.
            statutInject = 409;
            ecran.PoserLaPlanquePourTest("NOMINAL", "facade-1", "planque-1");
            yield return ecran.Blanchir();
            Assert.AreEqual(2, ecran.BlanchimentsTentes);
            Assert.IsFalse(ecran.EnvoiEnCours, "relâché après un refus aussi");
            yield return ecran.Blanchir();
            Assert.AreEqual(3, ecran.BlanchimentsTentes, "un refus ne laisse pas le verrou posé");
        }

        [Test]
        [Category("EcranFiliere")]
        public void F6_LesTroisPhrases_NiNuitNiChiffre_FRetEN()
        {
            LaunderingPipelineDto avant = Chaine(false, "b-1");
            Func<string[]> trois = () => new[]
            {
                FiliereScreenController.PhraseApresBlanchir(avant, avant, "n1"),
                FiliereScreenController.PhraseApresBlanchir(avant, Chaine(true, "b-1"), "n1"),
                FiliereScreenController.PhraseApresBlanchir(avant, Chaine(false, "b-1"), "n1"),
            };
            string[] fr = trois();
            CollectionAssert.AreEqual(new[] { K1, K2, K3 }, fr);
            // EN : les valeurs de la table du design (§5) posées au catalogue — prouve que les trois phrases passent par leur clé
            string[] attendues =
            {
                "The money is in the pipeline, not in your account.",
                "The money is in the pipeline. It reaches your account at the end.",
                "The money is in the pipeline. It won\u2019t come out until the pipeline is complete.",
            };
            I18nCatalog.ChargerPourTest("en", new Dictionary<string, string>
            {
                { "blanchiment.etat.dans_la_filiere", attendues[0] },
                { "blanchiment.etat.dans_la_filiere_complete", attendues[1] },
                { "blanchiment.etat.dans_la_filiere_incomplete", attendues[2] },
            });
            string[] en = trois();
            CollectionAssert.AreEqual(attendues, en);
            foreach (string phrase in fr.Concat(en))
                Assert.IsFalse(Regex.IsMatch(phrase, @"\d|\bnuit|\bnight", RegexOptions.IgnoreCase), "ni « nuit » ni chiffre : " + phrase);
        }

        // ═══ TD-2596 : la façade que BLANCHIR vise ═══════════════════════════════════════════════════════════════

        private string CorpsDesFacades() => "{\"payload\":{\"data\":{\"buildings\":["
            + string.Join(",", facadesServies.Select((f, i) => "{\"building\":\"" + f + "\",\"block_id\":" + (i + 1) + ",\"district_id\":1,\"operational_type\":\"front_shop\"}"))
            + "]}}}";

        private void Chiffrer(string facade, string cents) { lock (montantsDuDevis) { if (cents == null) montantsDuDevis.Remove(facade); else montantsDuDevis[facade] = cents; } }
        private List<string> DevisDemandes() { lock (devisDemandes) return devisDemandes.ToList(); }
        private string DernierInject() => Recues().Last(x => x.StartsWith("POST /v1/operational/laundering/inject "));
        private static string LibelleDeBlanchir() => Texte(Racine().Find("Pied/BoutonBlanchir/Libelle"));
        private static string LeMot(string cents) => MafiaCleanCity.CityMap.CityProjectionsClient.LibelleBlanchir("BLANCHIR", cents);

        /// <summary>Le VRAI chargement (la sélection n'est pas traversée par `PoserLaPlanquePourTest`).</summary>
        private IEnumerator ChargerAvecFacades(Action<FiliereScreenController> pret)
        {
            facadesServies = new[] { "facade-1", "facade-2" };
            DemarrerLeBack();
            FiliereScreenController ecran = Monter();
            ecran.SetToken("jeton-de-test");
            yield return Jusque(() => ecran.RenduTermine);
            yield return null;
            pret(ecran);
        }

        [UnityTest, Timeout(60000)]
        [Category("EcranFiliere")]
        public IEnumerator H1_PremiereFacadeSansDevis_BlanchirViseLaSeconde()
        {
            Chiffrer("facade-2", "20000");
            FiliereScreenController ecran = null;
            yield return ChargerAvecFacades(e => ecran = e);
            CollectionAssert.AreEqual(new[] { "facade-1", "facade-2" }, DevisDemandes());
            Assert.AreEqual("facade-2", ecran.FacadeId);
            Assert.AreEqual(LeMot("20000"), LibelleDeBlanchir(), "le devis affiché est celui de la façade visée");
            yield return ecran.Blanchir();
            StringAssert.Contains("\"front_shop_id\":\"facade-2\"", DernierInject());
        }

        [UnityTest, Timeout(60000)]
        [Category("EcranFiliere")]
        public IEnumerator H2_AucunDevis_LaPremiereFacadeEstGardee_LeGesteReste()
        {
            FiliereScreenController ecran = null;
            yield return ChargerAvecFacades(e => ecran = e);
            CollectionAssert.AreEqual(new[] { "facade-1", "facade-2" }, DevisDemandes());
            Assert.AreEqual("facade-1", ecran.FacadeId);
            Assert.AreEqual(LeMot(null), LibelleDeBlanchir());
            yield return ecran.Blanchir();
            StringAssert.Contains("\"front_shop_id\":\"facade-1\"", DernierInject());
        }

        [UnityTest, Timeout(60000)]
        [Category("EcranFiliere")]
        public IEnumerator H3_PremiereFacadeChiffree_UnSeulDevisDemande()
        {
            Chiffrer("facade-1", "10000");
            Chiffrer("facade-2", "20000");
            FiliereScreenController ecran = null;
            yield return ChargerAvecFacades(e => ecran = e);
            CollectionAssert.AreEqual(new[] { "facade-1" }, DevisDemandes());
            Assert.AreEqual("facade-1", ecran.FacadeId);
            Assert.AreEqual(LeMot("10000"), LibelleDeBlanchir());
            yield return ecran.Blanchir();
            StringAssert.Contains("\"front_shop_id\":\"facade-1\"", DernierInject());
        }

        [UnityTest, Timeout(60000)]
        [Category("EcranFiliere")]
        public IEnumerator H4_PanneSurvenue_ApresLeRefus_LaFacadeSeRechoisit()
        {
            Chiffrer("facade-1", "10000");
            Chiffrer("facade-2", "20000");
            FiliereScreenController ecran = null;
            yield return ChargerAvecFacades(e => ecran = e);
            Assert.AreEqual("facade-1", ecran.FacadeId);
            Chiffrer("facade-1", null);   // la façade tombe en panne après le chargement
            statutInject = 409;
            yield return ecran.Blanchir();
            Assert.AreEqual("facade-2", ecran.FacadeId);
            Assert.AreEqual(LeMot("20000"), LibelleDeBlanchir(), "le bouton est repeint avec le devis de la nouvelle façade");
            Assert.IsTrue(Racine().Find("Pied/ResultatBlanchir").gameObject.activeSelf, "la phrase du refus reste");
            yield return ecran.Blanchir();
            StringAssert.Contains("\"front_shop_id\":\"facade-2\"", DernierInject());
        }
    }
}
