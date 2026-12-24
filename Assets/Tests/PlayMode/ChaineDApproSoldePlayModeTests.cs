using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using MafiaCleanCity.I18n;
using MafiaCleanCity.Shell;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Operational.Tests
{
    /// <summary>㉚ « Il vous reste {montant}. » après Entretenir et Reconstruire (design `montants-restants` §4, S1-S7). L'écran se monte par son VRAI chargement contre un écouteur
    /// local : jamais `RendrePourTest*`, qui arrête la relecture avant le graphe. Ne prouve pas que le back émet ces corps, seulement ce que l'écran EN FAIT.</summary>
    [Category("EcranAppro")]
    public class ChaineDApproSoldePlayModeTests
    {
        private const string Batiments = "/v1/me/buildings", Precurseurs = "/v1/operational/precursors", Commande = "/v1/operational/precursors/order";
        private const string Couts = "/v1/supply-chain/upkeep-costs", Graphe = "/v1/supply-chain/graph";
        private const string Entretien = "/v1/supply-chain/legs/l1/maintain", Reconstruction = "/v1/operational/routes/r1/rebuild";

        /// <summary>Code de réponse qui veut dire : la réponse est coupée avant sa fin.</summary>
        private const int Coupee = 0;

        private const string DuGeste = "Il vous reste 8\u202F800\u202F€.";
        private const string DUneCommande = "Il vous reste 9\u202F500\u202F€.";

        private readonly Dictionary<string, (int code, string corps)> reponses = new Dictionary<string, (int, string)>();
        private readonly Dictionary<string, int> appels = new Dictionary<string, int>();
        private HttpListener ecouteur;
        private GameObject hote;
        private ChaineDApproScreenController ecran;
        private HashSet<int> ecransAvant = new HashSet<int>();

        [SetUp]
        public void Relever()
        {
            ecransAvant = new HashSet<int>(EcransVivants().Select(e => e.GetInstanceID()));
            reponses.Clear();
            appels.Clear();
            JetonDeStructure.OublierPourTest();
            I18nCatalog.Oublier();
            I18nCatalog.EpinglerLaLangue("fr");
        }

        [TearDown]
        public void Rendre()
        {
            if (ecouteur != null) ecouteur.Close();
            ecouteur = null;
            GameObject reste = GameObject.Find("ChaineDApproRoot");
            while (reste != null) { Object.DestroyImmediate(reste); reste = GameObject.Find("ChaineDApproRoot"); }
            if (hote != null) Object.DestroyImmediate(hote);
            hote = null;
            JetonDeStructure.OublierPourTest();
            I18nCatalog.Oublier();
            I18nCatalog.LeverLEpingle();
            string[] survivants = EcransVivants().Where(e => !ecransAvant.Contains(e.GetInstanceID())).Select(e => e.gameObject.name).ToArray();
            Assert.IsEmpty(survivants, "TD-576 : écran(s) orphelin(s) en sortie de test — " + string.Join(", ", survivants));
        }

        private static IEnumerable<ChaineDApproScreenController> EcransVivants() =>
            Object.FindObjectsByType<ChaineDApproScreenController>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        // ═══ Le monde ═══════════════════════════════════════════════════════════════════════

        private static string Corps(string champs) => "{\"payload\":{\"data\":{" + champs + "}}}";

        private static string Solde(string centimes) => Corps("\"cash_cents_after\":\"" + centimes + "\"");

        private void Repondre(string chemin, int code, string corps)
        {
            lock (reponses) reponses[chemin] = (code, corps);
        }

        private int Appels(string methode, string chemin)
        {
            lock (reponses) return appels.TryGetValue(methode + " " + chemin, out int n) ? n : 0;
        }

        /// <summary>Un « back » local : chemin connu ⇒ son code et son corps, le reste ⇒ 503. `KeepAlive` faux : une réponse coupée ne doit pas être rejouée
        /// sur une connexion réutilisée.</summary>
        private string Servir()
        {
            var libre = new TcpListener(IPAddress.Loopback, 0);
            libre.Start();
            string url = "http://127.0.0.1:" + ((IPEndPoint)libre.LocalEndpoint).Port;
            libre.Stop();
            var l = new HttpListener();
            l.Prefixes.Add(url + "/");
            l.Start();
            ecouteur = l;
            void Suivante() { try { l.BeginGetContext(Traiter, null); } catch (System.Exception) { } }   // écouteur fermé : fin du test
            void Traiter(System.IAsyncResult ar)
            {
                try
                {
                    HttpListenerContext ctx = l.EndGetContext(ar);
                    Suivante();
                    using (var lecteur = new System.IO.StreamReader(ctx.Request.InputStream)) lecteur.ReadToEnd();
                    string chemin = ctx.Request.Url.AbsolutePath;
                    (int code, string corps) r;
                    lock (reponses)
                    {
                        string cle = ctx.Request.HttpMethod + " " + chemin;
                        appels[cle] = appels.TryGetValue(cle, out int n) ? n + 1 : 1;
                        if (!reponses.TryGetValue(chemin, out r)) r = (503, "");
                    }
                    ctx.Response.KeepAlive = false;
                    if (r.code == Coupee)
                    {
                        // `Abort()` seul rend, sous le Mono d'Unity, un 200 à corps vide : on annonce 100 octets, on en écrit un, puis on coupe
                        ctx.Response.ContentLength64 = 100;
                        ctx.Response.OutputStream.Write(new[] { (byte)'{' }, 0, 1);
                        ctx.Response.Abort();
                        return;
                    }
                    byte[] octets = System.Text.Encoding.UTF8.GetBytes(r.corps);
                    ctx.Response.StatusCode = r.code;
                    ctx.Response.OutputStream.Write(octets, 0, octets.Length);
                    ctx.Response.Close();
                }
                catch (System.Exception) { }   // une réponse perdue se voit au test : la ligne attendue n'arrive pas
            }
            Suivante();
            return url;
        }

        private IEnumerator Monter()
        {
            LogAssert.ignoreFailingMessages = true;   // roster et catalogue tombent sur des 503
            Repondre(Batiments, 200, Corps("\"buildings\":[{\"building\":\"b\",\"block_id\":1,\"district_id\":1,\"operational_type\":\"lab\"}]"));
            Repondre(Precurseurs, 200, Corps("\"building\":\"b\",\"precursor_type\":\"PYRALIN\",\"stock_band\":\"NONE\",\"stock_liters_label\":\"0 L\",\"price_trend_bucket\":\"UP\",\"supplier_pressure_bucket\":\"FRESH\",\"units_per_batch\":10,\"order_cost_cents_for_batch\":\"120000\""));
            Repondre(Commande, 200, Corps("\"order_id\":\"o\",\"order_cost_cents\":\"120000\",\"cash_cents_after\":\"950000\""));
            Repondre(Couts, 200, Corps("\"maintenance\":[{\"mode\":\"quick_patch\",\"cost_cents\":5000,\"duration_band\":\"brief\"}],"
                + "\"rebuild\":[{\"mode\":\"MINIMAL_REROUTE\",\"cost_cents\":10000,\"duration_band\":\"brief\"}]"));
            Repondre(Graphe, 200, Corps("\"nodes\":[],\"legs\":[],\"routes\":[]"));
            Repondre(Entretien, 200, Solde("880000"));
            Repondre(Reconstruction, 200, Solde("880000"));
            string url = Servir();
            hote = new GameObject("ChaineDApproScreen", typeof(RectTransform));
            ecran = hote.AddComponent<ChaineDApproScreenController>();
            ecran.PoserLAdresseDuBackPourTest(url);
            ecran.SetToken("jeton");
            float limite = Time.realtimeSinceStartup + 20f;
            while (ecran.DernierGraphe == null && Time.realtimeSinceStartup < limite) yield return null;
            Assert.IsNotNull(ecran.DernierGraphe, "l'écran n'a pas fini de se charger : " + ecran.DerniereErreur);
            Assert.IsNotNull(ecran.DernierChargement, "la fiche n'est pas chargée : " + ecran.DerniereErreur);
        }

        /// <summary>Ouvre la feuille d'un geste, choisit son mode non structurel, attend le POST et la relecture, puis une trame.</summary>
        private IEnumerator FaireLeGeste(bool route)
        {
            SpecDeGeste spec = route ? ChaineDApproGestes.Reconstruction : ChaineDApproGestes.Entretien;
            ecran.OuvrirLaFeuillePourTest(spec, new CibleDeGeste { Id = route ? "r1" : "l1", Origine = "A", Destination = "B" });
            yield return null;
            yield return ecran.ChoisirPourTest(spec.Modes[0]);
            yield return null;
            Assert.AreEqual(1, Appels("POST", route ? Reconstruction : Entretien), "un seul POST de geste, sur le bon chemin");
            Assert.AreEqual(0, Appels("POST", route ? Entretien : Reconstruction), "rien sur l'autre route");
        }

        private IEnumerator Commander()
        {
            yield return ecran.PasserCommandeEtRecharger();
            yield return null;
        }

        /// <summary>Les lignes actives sous le pied ET les phrases rendues disent la même chose : `phrase`, une fois ; null ⇒ aucune.</summary>
        private void AssertLeReste(string phrase)
        {
            Transform pied = GameObject.Find("ChaineDApproRoot").GetComponentsInChildren<Transform>(true).First(t => t.name == "Pied");
            int lignes = pied.Cast<Transform>().Count(t => t.name == "Solde" && t.gameObject.activeSelf);
            string[] phrases = ecran.RenderedTexts.Where(t => t.StartsWith("Il vous reste")).ToArray();
            if (phrase == null)
            {
                Assert.AreEqual(0, lignes, "aucune ligne « Solde »");
                Assert.IsEmpty(phrases, "aucune phrase : " + string.Join(" | ", phrases));
                return;
            }
            Assert.AreEqual(1, lignes, "une seule ligne « Solde »");
            CollectionAssert.AreEqual(new[] { phrase }, phrases);
        }

        /// <summary>L'échec vient du transport (ou du code HTTP), pas d'un 2xx au corps vide.</summary>
        private void AssertEchecDuPost() => StringAssert.Contains("a échoué", ecran.DerniereErreur ?? "", "le POST n'a pas échoué au transport");

        private void AssertFeuille(bool ouverte) => Assert.AreEqual(ouverte, ecran.Feuille.EstOuverte, "la feuille");

        // ═══ Les cas, chacun sur les deux routes ═════════════════════════════════════════════

        [UnityTest]
        public IEnumerator S1_ApresLeGeste_LeSoldeServiEstDit([Values(false, true)] bool route)
        {
            yield return Monter();
            int lectures = Appels("GET", Graphe);
            yield return FaireLeGeste(route);
            AssertLeReste(DuGeste);
            AssertFeuille(false);
            Assert.AreEqual(lectures + 1, Appels("GET", Graphe), "le graphe est relu une fois");
        }

        [UnityTest]
        public IEnumerator S2_SansSoldeLisible_AucuneLigne([Values(false, true)] bool route, [Values(0, 1, 2)] int cas)
        {
            yield return Monter();
            string corps = cas == 0 ? Corps("") : cas == 1 ? "pas du JSON" : Solde("abc");
            Repondre(route ? Reconstruction : Entretien, 200, corps);
            yield return FaireLeGeste(route);
            AssertLeReste(null);
            AssertFeuille(false);
        }

        [UnityTest]
        public IEnumerator S3_LAncienneLigneEstRemplacee_OuRetiree([Values(false, true)] bool route, [Values(false, true)] bool cleAbsente)
        {
            yield return Monter();
            yield return Commander();
            AssertLeReste(DUneCommande);
            if (cleAbsente) Repondre(route ? Reconstruction : Entretien, 200, Corps(""));
            yield return FaireLeGeste(route);
            AssertLeReste(cleAbsente ? null : DuGeste);
        }

        [UnityTest]
        public IEnumerator S4_GrapheEnPanneALaRelecture_LaLigneEstLa([Values(false, true)] bool route)
        {
            yield return Monter();
            int lectures = Appels("GET", Graphe);
            Repondre(Graphe, 503, "");
            yield return FaireLeGeste(route);
            AssertLeReste(DuGeste);
            Assert.AreEqual(lectures + 1, Appels("GET", Graphe), "le graphe a bien été relu");
            Assert.IsNull(ecran.DernierGraphe, "et il a échoué");
        }

        [UnityTest]
        public IEnumerator S5_UnRefus_LaisseLAncienneLigne([Values(false, true)] bool route)
        {
            yield return Monter();
            yield return Commander();
            AssertLeReste(DUneCommande);
            Repondre(route ? Reconstruction : Entretien, 409, "{}");
            yield return FaireLeGeste(route);
            AssertLeReste(DUneCommande);
            AssertFeuille(true);
        }

        [UnityTest]
        public IEnumerator S6_ReponsePerdue_LAncienneLigneEstOubliee([Values(false, true)] bool route, [Values(Coupee, 503)] int code)
        {
            yield return Monter();
            yield return Commander();
            AssertLeReste(DUneCommande);
            Repondre(route ? Reconstruction : Entretien, code, "");
            yield return FaireLeGeste(route);
            AssertEchecDuPost();
            AssertLeReste(null);
            AssertFeuille(true);
        }

        [UnityTest]
        public IEnumerator S6b_SecondeCommandeCoupee_LAncienneLigneEstOubliee()
        {
            yield return Monter();
            yield return Commander();
            AssertLeReste(DUneCommande);
            Repondre(Commande, Coupee, "");
            yield return Commander();
            Assert.AreEqual(2, Appels("POST", Commande), "la seconde commande est partie, une fois");
            AssertEchecDuPost();
            AssertLeReste(null);
        }

        [UnityTest]
        public IEnumerator S6c_SecondeCommandeAuCorpsIllisible_EstUnEchec_EtLaSuivantePart()
        {
            yield return Monter();
            yield return Commander();
            AssertLeReste(DUneCommande);
            Repondre(Commande, 200, "pas du JSON");
            yield return Commander();
            AssertLeReste(null);
            Repondre(Commande, 200, Corps("\"order_id\":\"o\",\"order_cost_cents\":\"120000\",\"cash_cents_after\":\"950000\""));
            yield return Commander();
            Assert.AreEqual(3, Appels("POST", Commande), "la commande suivante part : le drapeau d'envoi est retombé");
            AssertLeReste(DUneCommande);
        }

        [UnityTest]
        public IEnumerator S7_UneCommandeApresLeGeste_DitSonMontant([Values(false, true)] bool route)
        {
            yield return Monter();
            yield return FaireLeGeste(route);
            AssertLeReste(DuGeste);
            yield return Commander();
            AssertLeReste(DUneCommande);
        }
    }
}
