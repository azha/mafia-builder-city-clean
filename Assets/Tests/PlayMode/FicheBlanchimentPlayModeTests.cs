using System.Collections;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using MafiaCleanCity.CityMap;
using MafiaCleanCity.Operational.Selling;
using MafiaCleanCity.Tests;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.CityMap.Tests
{
    /// <summary>Preuve sans mock du geste BLANCHIR porté par la fiche canonique du district.</summary>
    [Category("FicheBlanchiment")]
    public class FicheBlanchimentPlayModeTests
    {
        // ⛔ TD-576, CLASSE « CATALOGUE » (2026-09-23) — cette classe charge le catalogue i18n (directement, ou en montant un
        // écran / le shell / la scène du build qui l'amorce) et ne le rendait JAMAIS : global statique, il passait à la classe
        // suivante. Mesuré : le 1er cas d'`ArchetypeServi_…` a hérité d'un bundle réel laissé en amont. Rendu à chaque test ;
        // la garde de sortie de MafiaCI nomme toute classe qui le laisserait encore chargé.
        [TearDown] public void OublierLeCatalogue() => MafiaCleanCity.I18n.I18nCatalog.Oublier();

        private static string BaseUrl => MafiaCleanCity.AdresseDuBack.Url;   // la source du shell (garde de classe, 26/09)
        private const int DistrictId = 16;
        private static string email, password, dealerId, frontShopId, safehouseId;
        private GameObject host;

        [OneTimeSetUp]
        public void SemerLaFiliere()
        {
            string json = SeederSupport.RunSeeder(
                SeederSupport.OperationalSeeder, SeederSupport.OperationalMarker);
            email = SeederSupport.ExtractString(json, "email");
            password = SeederSupport.ExtractString(json, "password");
            dealerId = SeederSupport.ExtractString(json, "dealer_id");
            frontShopId = SeederSupport.ExtractString(json, "front_shop");
            safehouseId = SeederSupport.ExtractString(json, "safehouse_id");
            Assert.IsTrue(SeederSupport.IsUuid(dealerId), "le seeder rend le dealer");
            Assert.IsTrue(SeederSupport.IsUuid(frontShopId), "le seeder rend le commerce de façade");
            Assert.IsTrue(SeederSupport.IsUuid(safehouseId), "le seeder rend la planque");
        }

        [TearDown]
        public void Nettoyer()
        {
            if (host != null) Object.Destroy(host);
        }

        /// <summary>Façade SOUND : le geste est offert et le devis part. Hors service : bouton inactif (estompé, à sa place du canon),
        /// aucune requête, aucun POST. Le « back » est un port local (neuf à chaque bande) qui lit la ligne de requête et ne répond rien.</summary>
        [UnityTest]
        public IEnumerator Blanchir_FacadeHorsService_NiGesteNiDevis()
        {
            foreach (string bande in new[] { "SOUND", null, "", "DAMAGED", "REPAIRING", "FAILED" })
            {
                bool enService = string.IsNullOrEmpty(bande) || bande == "SOUND";
                var port = new TcpListener(IPAddress.Loopback, 0);
                port.Start();
                try
                {
                    DistrictInteriorScreenController screen = MonterHorsReseau(port);
                    DistrictInteriorDto dto = Facade(bande);
                    screen.Render(dto);
                    screen.OuvrirFiche(dto.buildings[0]);
                    Assert.AreEqual(enService, screen.FicheBlanchirActif, "geste offert, façade " + bande);
                    var requetes = new System.Text.StringBuilder();
                    yield return Ecouter(port, requetes);
                    if (enService) StringAssert.Contains(Devis, requetes.ToString(), "devis demandé, façade " + bande);
                    else
                    {
                        Assert.AreEqual("", requetes.ToString(), "aucune requête, façade " + bande);
                        Assert.IsFalse(screen.BlanchirDepuisFiche().MoveNext(), "le geste ne part pas, façade " + bande);
                        Assert.AreEqual(0, screen.FicheBlanchimentTentatives);
                    }
                    Object.DestroyImmediate(screen.ScreenRoot.gameObject);
                    Object.DestroyImmediate(host);
                }
                finally { port.Stop(); }
            }
        }

        /// <summary>La fiche déjà ouverte suit la façade RELUE : hors service, le geste et le montant retenu tombent ; revenue, ils reprennent.</summary>
        [UnityTest]
        public IEnumerator Blanchir_FicheOuverte_FacadeRelueHorsService_NeGardeRienDePerime()
        {
            var port = new TcpListener(IPAddress.Loopback, 0);
            port.Start();
            try
            {
                DistrictInteriorScreenController screen = MonterHorsReseau(port);
                DistrictInteriorDto sain = Facade("SOUND");
                screen.Render(sain);
                screen.OuvrirFiche(sain.buildings[0]);
                var requetes = new System.Text.StringBuilder();
                yield return Ecouter(port, requetes);
                StringAssert.Contains(Devis, requetes.ToString(), "le témoin : un devis part en service");

                TMPro.TextMeshProUGUI mot = screen.ScreenRoot.GetComponentsInChildren<Button>(true)
                    .First(b => b.gameObject.name == "Btn_BLANCHIR").GetComponentInChildren<TMPro.TextMeshProUGUI>(true);
                string motSeul = mot.text;
                Poser(screen, "RetenirLaPlanque", safehouseDeBanc, false, "10000");
                Assert.AreNotEqual(motSeul, mot.text, "le témoin : le bouton porte un montant retenu");

                screen.Render(Facade("DAMAGED"));
                Assert.IsTrue(screen.FicheOuverte, "la fiche reste ouverte");
                Assert.IsFalse(screen.FicheBlanchirActif, "relue hors service : geste retiré");
                Assert.AreEqual(motSeul, mot.text, "et plus de montant");
                requetes.Clear();
                yield return Ecouter(port, requetes);
                StringAssert.DoesNotContain(Devis, requetes.ToString(), "ni devis");

                screen.Render(Facade("SOUND"));
                Assert.IsTrue(screen.FicheBlanchirActif, "relue en service : geste rendu");
                requetes.Clear();
                yield return Ecouter(port, requetes);
                StringAssert.Contains(Devis, requetes.ToString(), "et le devis relu");
                Object.DestroyImmediate(screen.ScreenRoot.gameObject);
            }
            finally { port.Stop(); }
        }

        private const string safehouseDeBanc = "planque";
        private const string Devis = "/laundering/inject/quote";

        /// <summary>Un écran dont le back est `port`, session posée et planque déjà connue : la première requête est le devis.</summary>
        private DistrictInteriorScreenController MonterHorsReseau(TcpListener port)
        {
            host = new GameObject("FicheBlanchimentHost", typeof(RectTransform));
            var screen = host.AddComponent<DistrictInteriorScreenController>();
            Champ("baseUrlPose").SetValue(screen, "http://127.0.0.1:" + ((IPEndPoint)port.LocalEndpoint).Port);
            Champ("sessionBearer").SetValue(screen, "jeton-de-banc");
            Poser(screen, "RetenirLaPlanque", safehouseDeBanc, false, null);
            return screen;
        }

        private static FieldInfo Champ(string nom) =>
            typeof(DistrictInteriorScreenController).GetField(nom, BindingFlags.Instance | BindingFlags.NonPublic);

        private static void Poser(DistrictInteriorScreenController screen, string methode, params object[] args) =>
            typeof(DistrictInteriorScreenController).GetMethod(methode, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(screen, args);

        private static DistrictInteriorDto Facade(string bande) => new DistrictInteriorDto
        {
            district = "district-1", district_id = 1, profile = "lattice", name_canonical = "Test", bank_side = "north",
            grid = new DistrictInteriorGridDto { width = 1, height = 1 }, day_phase = "NIGHT",
            blocks = new[] { new DistrictInteriorBlockDto { block_id = 0, x = 0, y = 0 } },
            buildings = new[] { new DistrictInteriorBuildingDto
            {
                building = "facade", block_id = 0, operational_type = "front_shop", conversion_band = "OPERATIONAL",
                shell_state = "STANDING", condition_band = bande, revenue_band = "IDLE", revenue_chain = "UNWIRED",
                activity_band = "IDLE", harvest_band = "NOTHING", lapse_phase_bucket = "WITHIN_WINDOW",
                maintenance_in_progress = false, lieutenant_ids = new string[0],
            } },
        };

        /// <summary>Écoute une seconde : note la ligne de chaque requête reçue, puis coupe la connexion.</summary>
        private static IEnumerator Ecouter(TcpListener port, System.Text.StringBuilder notees)
        {
            float fin = Time.realtimeSinceStartup + 1f;
            while (Time.realtimeSinceStartup < fin)
            {
                while (port.Pending())
                    using (TcpClient client = port.AcceptTcpClient())
                    {
                        client.ReceiveTimeout = 5000;
                        using (var lecteur = new System.IO.StreamReader(client.GetStream())) notees.AppendLine(lecteur.ReadLine());
                    }
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator Blanchir_DepuisLaFicheCanonique_DecouvreLaPlanque_EtPosteLeLot()
        {
            var auth = new AuthClient { BaseUrl = BaseUrl };
            string token = null;
            string authError = null;
            yield return auth.SignIn(email, password, t => token = t, e => authError = e);
            Assert.IsNull(authError, $"connexion du joueur seedé : {authError}");
            Assert.IsNotEmpty(token, "la connexion rend un bearer");

            // Le seeder laisse la planque vide mais une caisse dealer fraîche : le vrai geste
            // RAMASSER alimente d'abord la même planque que la fiche doit ensuite découvrir.
            var selling = new SellingClient { BaseUrl = BaseUrl };
            CollectData collected = null;
            string collectError = null;
            yield return selling.Collect(dealerId, safehouseId, token,
                c => collected = c, (_, message) => collectError = message);
            Assert.IsNull(collectError, $"précondition de collecte : {collectError}");
            Assert.IsNotNull(collected, "la planque contient le produit réel de la collecte");

            host = new GameObject("FicheBlanchimentHost", typeof(RectTransform));
            var screen = host.AddComponent<DistrictInteriorScreenController>();
            yield return screen.SetSession(token, DistrictId);
            Assert.IsTrue(screen.LastFetchSucceeded, $"projection district (HTTP {screen.LastErrorCode})");
            DistrictInteriorBuildingDto commerce = screen.LastFetch.buildings
                .FirstOrDefault(b => b != null && b.building == frontShopId && b.operational_type == "front_shop");
            Assert.IsNotNull(commerce, "le commerce seedé est servi par la projection du district");

            screen.Render(screen.LastFetch);
            screen.OuvrirFiche(commerce);
            Button blanchir = screen.ScreenRoot.GetComponentsInChildren<Button>(true)
                .FirstOrDefault(b => b.gameObject.name == "Btn_BLANCHIR");
            Assert.IsNotNull(blanchir, "la fiche canonique porte un vrai Button BLANCHIR");
            RectTransform rt = (RectTransform)blanchir.transform;
            Vector2 positionAvant = rt.anchoredPosition;
            Vector2 tailleAvant = rt.sizeDelta;

            blanchir.onClick.Invoke();
            float deadline = Time.realtimeSinceStartup + 30f;
            while (screen.FicheBlanchimentTentatives == 0 && Time.realtimeSinceStartup < deadline)
                yield return null;
            while (screen.DernierBlanchiment == null && Time.realtimeSinceStartup < deadline)
                yield return null;

            Assert.AreEqual(1, screen.FicheBlanchimentTentatives, "un clic produit une tentative");
            Assert.AreEqual(safehouseId, screen.FicheSafehouseId,
                "la fiche découvre la planque par les projections, sans id codé en dur");
            Assert.IsNotNull(screen.DernierBlanchiment, "l'endpoint a répondu");
            Assert.IsTrue(screen.DernierBlanchiment.Ok,
                $"l'injection réelle réussit (HTTP {screen.DernierBlanchiment.HttpStatus}: {screen.DernierBlanchiment.Message})");
            Assert.IsTrue(SeederSupport.IsUuid(screen.DernierBlanchiment.NodeId),
                "le serveur rend le nœud de blanchiment réellement alimenté");
            Assert.AreEqual(1, screen.FicheBlanchimentReussites, "le succès est observé par la fiche");
            TMPro.TextMeshProUGUI sortie = screen.ScreenRoot.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true)
                .FirstOrDefault(t => t.gameObject.name == "Sortie");
            Assert.IsNotNull(sortie, "la fiche porte sa ligne de résultat");
            Assert.IsNotEmpty(sortie.text, "la ligne de résultat dit quelque chose");
            // le bundle est le VRAI : sa langue n'est pas épinglée ici, on compare à ce que les clés rendent
            Assert.IsNotEmpty(screen.DernierBlanchiment.InjectedCents, "le back sert ce qui est parti de la planque");
            Assert.AreEqual(CityProjectionsClient.PhraseApresLeMontantParti(screen.DernierBlanchiment.InjectedCents,
                    MafiaCleanCity.I18n.Libelle.Gabarit("blanchiment.etat.dans_la_filiere",
                        "L\u2019argent est dans la fili\u00e8re, pas sur votre compte.")), sortie.text,
                "le succès dit le montant parti, que l'argent est dans la filière et que le compte n'a pas bougé");

            // Le listener ne doit jamais modifier la maquette : position et taille restent identiques.
            Assert.AreEqual(positionAvant, rt.anchoredPosition, "BLANCHIR ne déplace pas le CTA");
            Assert.AreEqual(tailleAvant, rt.sizeDelta, "BLANCHIR ne redimensionne pas le CTA");
        }
    }
}
