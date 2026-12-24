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
using UnityEngine.TestTools;
using UnityEngine.UI;
using MafiaCleanCity.I18n;
using MafiaCleanCity.Operational;
using MafiaCleanCity.Operational.Selling;
using Coins = MafiaCleanCity.Operational.BuildingCardController.EtatCoins;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.CityMap.Tests
{
    // « Faire sortir » (page 2026-12-22-faire-sortir) — le geste ENVOIE du labo au coin de vente. Le back est un écouteur HTTP local : il
    // prouve ce que le client émet et ce qu'il fait des réponses, pas que le back émet ces corps.
    //   S1  les trois états des coins, sans réseau : bouton ou ligne ; le premier coin tenu par `dealer_spot_id`
    //   S2  l'Ash : jamais de bouton, même avec un coin
    //   S3  coin connu, DEUX touchers ⇒ UN envoi, au corps exact (ni quantité ni véhicule), la fiche relue, la phrase gardée
    //   S4  coins non lus ⇒ relus AVANT l'envoi · S5 relus et vides ⇒ rien ne part, la ligne remplace le bouton
    //   S6  relecture ratée ⇒ rien ne part, la phrase le dit, le bouton reste et le verrou retombe
    //   S7  refus ⇒ la raison servie suit la phrase, et la fiche est relue quand même
    //   S8  toucher en état « aucun coin » (relecture concurrente) ⇒ relus, jamais de plantage
    //   S9  raffinerie CHARGÉE : cuisson et coins lus, et « Allumer le feu » envoie la substance SERVIE
    [Category("FicheBatiment")]
    public class FaireSortirPlayModeTests
    {
        private const string Sortir = "Action_faire_sortir_la_marchandise";
        private const string PasDeCoin = "Vous n’avez pas de coin de vente où l’envoyer.";
        private const string PasDansLaRue = "Ça ne se vend pas dans la rue. On prend rendez-vous.";
        private const string EnvoiAttendu = "POST /v1/operational/distribution/dispatch {\"from_building_id\":\"b-lab\",\"to_building_id\":\"coin-a\"}";
        private const string DeuxCoins = "{\"payload\":{\"data\":{\"dealers\":["
            + "{\"dealer\":\"d2\",\"dealer_spot_id\":\"coin-b\",\"activity_band\":\"WORKING\",\"district_name\":\"Les Quais\"},"
            + "{\"dealer\":\"d1\",\"dealer_spot_id\":\"coin-a\",\"activity_band\":\"WORKING\",\"district_name\":\"La Lisière\"}]}}}";

        private readonly List<GameObject> montes = new List<GameObject>();
        private readonly List<string> recues = new List<string>();
        private HttpListener ecouteur;
        private string corpsDeLaFiche;     // écrit avant l'écoute : `Recu` tourne hors du fil principal
        private string corpsDesCoins;      // null ⇒ 503
        private string refusDeLEnvoi;      // null ⇒ 201
        private string corpsDuLab;

        [SetUp]
        public void SetUp()
        {
            I18nCatalog.Oublier(); Libelle.RemettreLesCompteurs();
            corpsDesCoins = null; refusDeLEnvoi = null;
            corpsDuLab = Data("{\"building\":\"b-lab\",\"substance_type\":\"BRINDLE\",\"cook_stage_band\":\"DONE\"}");
            lock (recues) recues.Clear();
        }

        [TearDown]
        public void TearDown()
        {
            LogAssert.ignoreFailingMessages = false;
            foreach (GameObject g in montes) if (g != null) Object.DestroyImmediate(g);
            montes.Clear();
            if (ecouteur != null) { try { ecouteur.Close(); } catch (ObjectDisposedException) { } ecouteur = null; }
            I18nCatalog.Oublier();
        }

        // ----- l'écouteur local

        private string DemarrerLeBack(string type = "lab")
        {
            LogAssert.ignoreFailingMessages = true;   // des 503 sont servis exprès
            corpsDeLaFiche = Data(JsonUtility.ToJson(Carte(type)));
            var l = new TcpListener(IPAddress.Loopback, 0);
            l.Start();
            int port = ((IPEndPoint)l.LocalEndpoint).Port;
            l.Stop();
            ecouteur = new HttpListener();
            ecouteur.Prefixes.Add("http://127.0.0.1:" + port + "/");
            ecouteur.Start();
            Ecouter();
            return "http://127.0.0.1:" + port;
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
                string route = ctx.Request.HttpMethod + " " + ctx.Request.Url.AbsolutePath, corps;
                using (var lecteur = new StreamReader(ctx.Request.InputStream, System.Text.Encoding.UTF8)) corps = lecteur.ReadToEnd();
                lock (recues) recues.Add(corps.Length > 0 ? route + " " + corps : route);
                int statut = 200;
                string reponse;
                switch (route)
                {
                    case "GET /v1/operational/building/b-lab": reponse = corpsDeLaFiche; break;
                    case "GET /v1/operational/lab/b-lab": reponse = corpsDuLab; break;
                    case "POST /v1/operational/lab/b-lab/cook": statut = 201; reponse = Data("{\"cook_session_id\":\"k\"}"); break;
                    case "GET /v1/operational/storage/b-lab": reponse = Data("{\"building\":\"b-lab\",\"product_band\":\"MEDIUM\"}"); break;
                    case "GET /v1/operational/dealers": statut = corpsDesCoins == null ? 503 : 200; reponse = corpsDesCoins ?? ""; break;
                    case "POST /v1/operational/distribution/dispatch":
                        statut = refusDeLEnvoi == null ? 201 : 409;
                        reponse = refusDeLEnvoi ?? Data("{\"courier_id\":\"c\",\"route_id\":\"r\",\"shift_id\":\"s\"}"); break;
                    default: statut = 503; reponse = ""; break;   // les autres lectures de la fiche : leur échec n'arrête pas le chargement
                }
                byte[] octets = System.Text.Encoding.UTF8.GetBytes(reponse);
                ctx.Response.StatusCode = statut;
                ctx.Response.ContentType = "application/json";
                ctx.Response.OutputStream.Write(octets, 0, octets.Length);
                ctx.Response.Close();
            }
            catch (Exception) { return; }
            Ecouter();
        }

        private static string Data(string json) => "{\"payload\":{\"data\":" + json + "}}";
        private string[] Recues() { lock (recues) return recues.ToArray(); }
        private string[] Envois() => Recues().Where(r => r.StartsWith("POST ")).ToArray();
        private int Relectures() => Recues().Count(r => r == "GET /v1/operational/building/b-lab");

        // ----- la fiche

        private static BuildingCardDto Carte(string type) => new BuildingCardDto
        {
            building = "b-lab", setup_state = "OPERATIONAL", cover_band = "WEAK", operational = true, operational_type = type,
            structural_state = "OPERATIONAL", seized_amount = "NONE", repair_cost = "NONE", raid_risk = "LOW",
            lab_tier_band = type == "specialized_lab" ? "BASIC" : "NONE",
        };

        private static DealerDto Dealer(string coin, string bande, string quartier = null) =>
            new DealerDto { dealer = "d-" + coin, dealer_spot_id = coin, activity_band = bande, district_name = quartier };

        private (BuildingCardController fiche, Transform racine) Rendre(DealerDto[] coins, string type = "lab", string baseUrl = "http://127.0.0.1:9")
        {
            var host = new GameObject("FicheHost", typeof(RectTransform), typeof(Canvas));
            montes.Add(host);
            var fiche = host.AddComponent<BuildingCardController>();
            fiche.enabled = false;   // pas de `Start` : il se connecterait
            fiche.SetBaseUrl(baseUrl);
            fiche.SetMountParent(host.transform);
            fiche.SetToken("jeton-de-test");
            fiche.BuildingId = "b-lab";
            fiche.RendrePourTest(Carte(type), new StorageDto { building = "b-lab", product_band = "MEDIUM" },
                new LabCookDto { building = "b-lab", substance_type = type == "specialized_lab" ? "ASH" : "BRINDLE", cook_stage_band = "DONE" },
                new GetOperationalPrecursorsResponseDto { building = "b-lab", stock_band = "LOW", precursor_type = "PYRALIN" }, coins: coins);
            return (fiche, host.transform);
        }

        private static Button Bouton(Transform r) =>
            r.GetComponentsInChildren<Button>(true).SingleOrDefault(b => b.name == Sortir);
        private static string[] Blocs(Transform r) =>
            r.GetComponentsInChildren<TextMeshProUGUI>(true).Where(t => t.name == "Bloc").Select(t => t.text).ToArray();
        private static string Phrase(Transform r) =>
            r.GetComponentsInChildren<TextMeshProUGUI>(true).Last(t => t.name == "ActionStatus").text;

        private static IEnumerator Attendre(Func<bool> fini, string quoi)
        {
            float limite = Time.realtimeSinceStartup + 15f;
            while (!fini() && Time.realtimeSinceStartup < limite) yield return null;
            Assert.IsTrue(fini(), "délai dépassé : " + quoi);
            yield return null;   // l'ancienne barre d'actions est détruite en fin de trame
        }

        // ----- sans réseau

        [Test]
        public void S1_LesTroisEtatsDesCoins()
        {
            var (tenu, r) = Rendre(new[] { Dealer("coin-a", "IDLE"), Dealer("coin-c", "WORKING"), null, Dealer("coin-b", "WORKING") });
            Assert.AreEqual(Coins.Disponibles, tenu.EtatDesCoins);
            Assert.AreEqual("coin-b", tenu.CoinDeVente.dealer_spot_id, "le premier TENU, par identifiant, pas par ordre servi");
            Assert.IsNotNull(Bouton(r));
            CollectionAssert.AreEqual(new[] { "vers le coin de vente" }, Blocs(r));

            foreach (DealerDto[] aucun in new[] { new DealerDto[0], new[] { Dealer("coin-a", "IDLE"), Dealer("coin-b", "ABSENT") } })
            {
                var (sans, rs) = Rendre(aucun);
                Assert.AreEqual(Coins.Aucun, sans.EtatDesCoins);
                Assert.IsNull(sans.CoinDeVente);
                Assert.IsNull(Bouton(rs), "aucune destination : aucun bouton");
                CollectionAssert.AreEqual(new[] { PasDeCoin }, Blocs(rs));
                Assert.IsTrue(rs.GetComponentsInChildren<Button>(true).Any(b => b.name == "Action_allumer_le_feu"), "la cuisson suivante reste offerte");
            }

            var (nonLu, rn) = Rendre(null);
            Assert.AreEqual(Coins.NonLus, nonLu.EtatDesCoins);
            Assert.IsNull(nonLu.CoinDeVente);
            Assert.IsNotNull(Bouton(rn), "non lu n'est pas « aucun » : le geste reste");

            Assert.AreEqual("Parti pour le coin de vente de La Lisière.", BuildingCardController.PhraseDeDepart("La Lisière"));
            Assert.AreEqual("Parti pour le coin de vente.", BuildingCardController.PhraseDeDepart(null));
        }

        [Test]
        public void S2_LAsh_NeVaJamaisAuCoin()
        {
            foreach (DealerDto[] coins in new[] { null, new DealerDto[0], new[] { Dealer("coin-a", "WORKING") } })
            {
                var (_, r) = Rendre(coins, "specialized_lab");
                Assert.IsNull(Bouton(r));
                CollectionAssert.Contains(Blocs(r), PasDansLaRue);
                CollectionAssert.DoesNotContain(Blocs(r), PasDeCoin);
            }
        }

        // ----- contre l'écouteur

        [UnityTest]
        public IEnumerator S3_CoinConnu_DeuxTouchers_UnSeulEnvoi_FicheRelue()
        {
            corpsDesCoins = DeuxCoins;
            var (fiche, r) = Rendre(new[] { Dealer("coin-a", "WORKING", "La Lisière") }, baseUrl: DemarrerLeBack());
            Button b = Bouton(r);
            b.onClick.Invoke();
            b.onClick.Invoke();
            yield return Attendre(() => Relectures() > 0 && fiche.CardLoaded, "la relecture");
            Assert.AreEqual("Parti pour le coin de vente de La Lisière.", Phrase(r), "la phrase survit à la relecture");
            for (int i = 0; i < 30; i++) yield return null;   // un second envoi aurait le temps de partir
            CollectionAssert.AreEqual(new[] { EnvoiAttendu }, Envois());
            Assert.AreEqual(1, Relectures());
            Assert.AreEqual(1, Recues().Count(x => x == "GET /v1/operational/dealers"), "charger la fiche d'un labo lit les coins, une fois");
            Assert.AreEqual("La Lisière", fiche.CoinDeVente?.district_name);
        }

        [UnityTest]
        public IEnumerator S4_CoinsNonLus_RelusAvantLEnvoi()
        {
            corpsDesCoins = DeuxCoins;
            var (fiche, r) = Rendre(null, baseUrl: DemarrerLeBack());
            Bouton(r).onClick.Invoke();
            yield return Attendre(() => Relectures() > 0 && fiche.CardLoaded, "la relecture");
            CollectionAssert.AreEqual(new[] { "GET /v1/operational/dealers", EnvoiAttendu }, Recues().Take(2).ToArray());
            Assert.AreEqual("Parti pour le coin de vente de La Lisière.", Phrase(r));
        }

        [UnityTest]
        public IEnumerator S5_CoinsRelusEtVides_RienNePart_LaLigneRemplaceLeBouton()
        {
            corpsDesCoins = "{\"payload\":{\"data\":{\"dealers\":[]}}}";
            var (fiche, r) = Rendre(null, baseUrl: DemarrerLeBack());
            Bouton(r).onClick.Invoke();
            yield return Attendre(() => Blocs(r).Contains(PasDeCoin), "la fiche redessinée");
            Assert.AreEqual(Coins.Aucun, fiche.EtatDesCoins);
            Assert.IsEmpty(Envois());
            Assert.IsNull(Bouton(r));
            CollectionAssert.AreEqual(new[] { PasDeCoin }, Blocs(r));
        }

        [UnityTest]
        public IEnumerator S6_RelectureRatee_RienNePart_LeGesteResteEtRepart()
        {
            var (fiche, r) = Rendre(null, baseUrl: DemarrerLeBack());
            Bouton(r).onClick.Invoke();
            yield return Attendre(() => Phrase(r).Length > 0, "la phrase d'échec");
            Assert.AreEqual("Impossible de joindre vos coins de vente.", Phrase(r));
            CollectionAssert.AreEqual(new[] { "GET /v1/operational/dealers" }, Recues());
            Assert.AreEqual(Coins.NonLus, fiche.EtatDesCoins);

            corpsDesCoins = DeuxCoins;
            Bouton(r).onClick.Invoke();
            yield return Attendre(() => Relectures() > 0 && fiche.CardLoaded, "le second essai");
            CollectionAssert.AreEqual(new[] { EnvoiAttendu }, Envois(), "le verrou est retombé");
        }

        // Revue ⊥ r1 (B1) : une relecture hors verrou a posé `Aucun`, le bouton d'avant est encore touchable.
        [UnityTest]
        public IEnumerator S8_ToucheEnEtatAucun_RelitAuLieuDePlanter()
        {
            corpsDesCoins = DeuxCoins;
            var (fiche, r) = Rendre(new DealerDto[0], baseUrl: DemarrerLeBack());
            Assert.AreEqual(Coins.Aucun, fiche.EtatDesCoins);
            fiche.StartCoroutine(fiche.FaireSortirLaMarchandise());
            yield return Attendre(() => Relectures() > 0 && fiche.CardLoaded, "la relecture");
            CollectionAssert.AreEqual(new[] { "GET /v1/operational/dealers", EnvoiAttendu }, Recues().Take(2).ToArray());
            Assert.IsNotNull(Bouton(r));
        }

        [UnityTest]
        public IEnumerator S9_Raffinerie_CuissonEtCoinsLus_LAllumageEnvoieLaSubstanceServie()
        {
            corpsDuLab = Data("{\"building\":\"b-lab\",\"substance_type\":\"CRICK\",\"cook_stage_band\":\"IDLE\"}");
            corpsDesCoins = DeuxCoins;
            var (fiche, r) = Rendre(null, "refinery", DemarrerLeBack("refinery"));
            yield return fiche.LoadBuilding("b-lab");
            yield return null;   // la barre d'actions du rendu d'avant est détruite en fin de trame
            CollectionAssert.Contains(Recues(), "GET /v1/operational/lab/b-lab", "une raffinerie lit sa cuisson");
            CollectionAssert.Contains(Recues(), "GET /v1/operational/dealers", "une raffinerie lit les coins de vente");

            r.GetComponentsInChildren<Button>(true).Single(b => b.name == "Action_allumer_le_feu").onClick.Invoke();
            yield return Attendre(() => Relectures() > 1 && fiche.CardLoaded, "la relecture après l'allumage");
            CollectionAssert.AreEqual(new[] { "POST /v1/operational/lab/b-lab/cook {\"substance\":\"CRICK\"}" }, Envois());
        }

        [UnityTest]
        public IEnumerator S7_Refus_LaRaisonServie_EtLaFicheRelue()
        {
            I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string> { ["error.distribution.destination_full"] = "Le coin de vente est plein." });
            corpsDesCoins = DeuxCoins;
            refusDeLEnvoi = "{\"payload\":{\"error\":{\"code\":\"DISPATCH_DESTINATION_FULL\",\"user_facing_i18n_key\":\"error.distribution.destination_full\"}}}";
            var (fiche, r) = Rendre(new[] { Dealer("coin-a", "WORKING") }, baseUrl: DemarrerLeBack());
            Bouton(r).onClick.Invoke();
            yield return Attendre(() => Relectures() > 0 && fiche.CardLoaded, "la relecture");
            Assert.AreEqual("Impossible de faire sortir — Le coin de vente est plein.", Phrase(r));
            Assert.IsNotNull(Bouton(r));
        }
    }
}
