using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using MafiaCleanCity.CityMap;
using MafiaCleanCity.Economy.Shop;
using MafiaCleanCity.I18n;
using MafiaCleanCity.Operational;
using MafiaCleanCity.Operational.Selling;
using MafiaCleanCity.Shell;
using MafiaCleanCity.Theme;
using Object = UnityEngine.Object;
using ValeurAttendue = MafiaCleanCity.Tests.ValeurAttendue;

namespace MafiaCleanCity.CityMap.Tests
{
    // PRIX EXACTS, volet client (ruling 22/12 ; design back `2026-12-22-prix-exacts-design.md` §4). Hors réseau : le back qui sert ces clés n'est pas
    // déployé. Formes RECOPIÉES des contrôleurs du cumul back e56141de, sauf `conversion_cost_cents_by_type` (lot J, pas encore codé : forme du design).
    // Chaque clé a ses DEUX mondes : servie ⇒ le montant exact est à l'écran ; absente ⇒ AUCUN montant (ni « — », ni 0, ni prix deviné).
    [Category("EcranDistrict")]
    public class PrixExactsPlayModeTests
    {
        private const string Fine = Argent.EspaceFine;
        private static readonly string DixMille = "10" + Fine + "000" + Fine + "€";
        private static readonly string Reste = "Il vous reste 8" + Fine + "800" + Fine + "€.";

        private readonly List<GameObject> montes = new List<GameObject>();

        [SetUp] public void Preparer() { JetonDeStructure.OublierPourTest(); I18nCatalog.Oublier(); }

        [TearDown]
        public void Demonter()
        {
            foreach (var v in vannes) v.Set();   // AVANT de fermer l'écouteur : aucune réponse ne reste retenue
            vannes.Clear();
            lock (demandes) demandes.Clear();
            corpsRecu = null;   // le montage suivant ne lit pas le corps de celui-ci
            if (quartier != null && quartier.ScreenRoot != null) Object.DestroyImmediate(quartier.ScreenRoot.gameObject);
            quartier = null;
            GameObject filiere = GameObject.Find("FiliereRoot");
            while (filiere != null) { Object.DestroyImmediate(filiere); filiere = GameObject.Find("FiliereRoot"); }
            foreach (GameObject g in montes) if (g != null) Object.DestroyImmediate(g);
            montes.Clear();
            if (ecouteur != null) { ecouteur.Close(); ecouteur = null; }
            LogAssert.ignoreFailingMessages = false;
            AdresseDuBack.Oublier();
            GameObject reste = GameObject.Find("DistributionRoot");
            while (reste != null) { Object.DestroyImmediate(reste); reste = GameObject.Find("DistributionRoot"); }
            JetonDeStructure.OublierPourTest();
            I18nCatalog.Oublier();
        }

        private static string Corps(string champs) => "{\"payload\":{\"data\":{" + champs + "}}}";

        private static void AucunMontant(IEnumerable<string> textes, string ou) =>
            Assert.IsEmpty(textes.Where(t => t != null && (t.Contains("€") || t.Contains("$"))).ToArray(), ou + " : clé absente ⇒ aucun montant");

        private static string[] Textes(Transform racine) =>
            racine.GetComponentsInChildren<TextMeshProUGUI>(true).Select(t => t.text).ToArray();

        // ───────────────────────────── les formes communes ─────────────────────────────

        [Test]
        public void P1_LeMontantServi_OuRien()
        {
            foreach (string absent in new[] { null, "", "douze" })
            {
                Assert.IsNull(Argent.Servi(absent));
                Assert.AreEqual("Acheter", Argent.Suivi("Acheter", absent), "le libellé seul");
                Assert.AreEqual("Local acheté.", Argent.AvecLeReste("Local acheté.", absent), "la phrase seule");
                Assert.IsNull(Argent.AvecLeReste(null, absent));
            }
            Assert.AreEqual("0" + Fine + "€", Argent.Servi("0"), "un « 0 » SERVI est un montant, pas une absence");
            Assert.AreEqual("Acheter · " + DixMille, Argent.Suivi("Acheter", "1000000"));
            Assert.AreEqual("Local acheté. " + Reste, Argent.AvecLeReste("Local acheté.", "880000"));
            Assert.AreEqual("Ouverture demandée. " + Reste, Argent.AvecLeReste("Ouverture demandée", "880000"), "une phrase sans point en reçoit un");
            Assert.AreEqual(Reste, Argent.AvecLeReste(null, "880000"));
        }

        [Test]
        public void P2_LaCarteAClesOuvertes_SeLitALaMain()
        {
            const string carte = "\"conversion_cost_cents_by_type\":{\"lab\":\"1000000\",\"unknown_12\":\"900719925474099312345\"}";
            BuildingCardDto f = BuildingCardClient.LireFiche(Corps("\"building\":\"b\"," + carte + ",\"purchased_type\":\"lab\""));
            Assert.AreEqual("1000000", f.CoutDOuverture("lab"));
            Assert.AreEqual("900719925474099312345", f.CoutDOuverture("unknown_12"), "un jeton hors liste n'est pas jeté ; la chaîne reste entière");
            Assert.IsNull(f.CoutDOuverture("stash"));
            Assert.IsNull(f.CoutDOuverture(null));
            BuildingCardDto sans = BuildingCardClient.LireFiche(Corps("\"building\":\"b\""));
            Assert.AreEqual(0, sans.CoutsDOuverture.Count);
            Assert.IsNull(sans.CoutDOuverture("lab"));
            Assert.AreEqual("pyralin", VariablesDeRefus.Lire("{\"payload_vars\":{\"precursor_type\":\"pyralin\"}}")["precursor_type"], "le lecteur des refus est inchangé");
        }

        [Test]
        public void P3_LesMontantsDUneMutation_EtLaPhraseDApres()
        {
            var achat = new ActionOutcome { Ok = true };
            BuildingCardClient.LireLesMontants(Corps("\"building_id\":\"b\",\"acquisition_price_cents\":\"1000000\",\"cash_cents_after\":\"880000\""), achat);
            Assert.AreEqual(("1000000", "880000"), (achat.DebitCents, achat.SoldeApresCents));
            Assert.AreEqual("Coin de vente acheté. " + Reste, BuildingCardController.LigneDAction(achat, "Coin de vente acheté.", "non"));

            var ouverture = new ActionOutcome { Ok = true };
            BuildingCardClient.LireLesMontants(Corps("\"converted\":true,\"conversion_cost_cents\":\"500000\",\"cash_cents_after\":\"0\""), ouverture);
            Assert.AreEqual(("500000", "0"), (ouverture.DebitCents, ouverture.SoldeApresCents), "un solde de 0 est servi, pas absent");

            foreach (string corps in new[] { Corps("\"building_id\":\"b\""), "pas du json", "", null })
            {
                var rien = new ActionOutcome { Ok = true };
                BuildingCardClient.LireLesMontants(corps, rien);
                Assert.IsNull(rien.DebitCents); Assert.IsNull(rien.SoldeApresCents);
                Assert.AreEqual("Acheté.", BuildingCardController.LigneDAction(rien, "Acheté.", "non"));
            }

            ResultatDAchat ok = AppShell.DepuisLeResultat(achat);
            Assert.AreEqual(("1000000", "880000"), (ok.DebitCents, ok.SoldeApresCents), "le shell les fait traverser");
            achat.Ok = false;
            Assert.IsNull(AppShell.DepuisLeResultat(achat).SoldeApresCents, "un refus ne porte aucun solde");
        }

        // ───────────────────────────── ㉒ ㉘ ㉟ ② : avant l'appui ─────────────────────────────

        [Test]
        public void P4_LOption_PrixExactServi_SinonLeMotDeLaBande()
        {
            DistrictInteriorDto d = CityProjectionsClient.LireInterieur(Corps("\"district_id\":1,\"purchase_options\":["
                + "{\"building_type\":\"lab\",\"acquisition_price_band\":\"MODERATE\",\"acquisition_price_cents\":\"1000000\"},"
                + "{\"building_type\":\"stash\",\"acquisition_price_band\":\"MINOR\"}]"));
            Assert.AreEqual(DixMille, AchatDuLocal.MotDuPrix(AchatDuLocal.Options(d)[0]));
            Assert.AreEqual("petits frais", AchatDuLocal.MotDuPrix(AchatDuLocal.Options(d)[1]), "back antérieur : la bande, comme avant");
            Assert.AreEqual("1000000", AchatDuLocal.PrixServi(d, "lab"));
            Assert.IsNull(Argent.Servi(AchatDuLocal.PrixServi(d, "stash")));
            Assert.IsNull(AchatDuLocal.PrixServi(d, "distribution_hub"), "type non offert ici");
            Assert.IsNull(AchatDuLocal.PrixServi(null, "lab"));
        }

        [UnityTest]
        public IEnumerator P5_AcheterUnRelais_LeMontantEstSurLeBouton()
        {
            var hote = new GameObject("DistributionScreen", typeof(RectTransform)); montes.Add(hote);
            var ecran = hote.AddComponent<DistributionScreenController>();
            yield return null;
            ecran.MontrerAucunRelaisPourTest(gesteOffert: true, prixCents: "1000000");
            yield return null;
            Transform racine = GameObject.Find("DistributionRoot").transform;
            Assert.AreEqual(1, Textes(racine).Count(t => t == "Acheter un relais · " + DixMille));
            ecran.MontrerAucunRelaisPourTest(gesteOffert: true);
            yield return null;
            string[] sans = Textes(racine);
            Assert.AreEqual(1, sans.Count(t => t == "Acheter un relais"), "anti-vacuité : le geste est là, sans prix");
            AucunMontant(sans, "㉘");
        }

        [UnityTest]
        public IEnumerator P6_AcheterUnCoinDeVente_LeMontantEstSurLeBouton()
        {
            var hote = new GameObject("Vente", typeof(RectTransform), typeof(Canvas)); montes.Add(hote);
            var ecran = hote.AddComponent<SellingScreenController>();
            var labo = new[] { new BatimentPossedeDto { building = "b", block_id = 1, district_id = 1, operational_type = "lab" } };
            ecran.RendrePourTest(new DealerDto[0], labo, null, "1000000");
            yield return null;
            Assert.AreEqual(1, Textes(hote.transform).Count(t => t == "Acheter un coin de vente · " + DixMille));
            ecran.RendrePourTest(new DealerDto[0], labo, null);
            yield return null;
            string[] sans = Textes(hote.transform);
            Assert.AreEqual(1, sans.Count(t => t == "Acheter un coin de vente"), "anti-vacuité : le geste est là, sans prix");
            AucunMontant(sans, "㉟");
        }

        // P5b / P6b — le CHEMIN de lecture : l'écran se charge contre un écouteur local, et le prix lu est celui de SON type, dans LE quartier du geste.
        private HttpListener ecouteur;
        private string corpsRecu;   // le dernier corps non vide reçu par l'écouteur

        private readonly List<string> demandes = new List<string>();   // « MÉTHODE chemin?query », sous verrou
        private readonly List<System.Threading.ManualResetEventSlim> vannes = new List<System.Threading.ManualResetEventSlim>();

        private System.Threading.ManualResetEventSlim Vanne()
        {
            var v = new System.Threading.ManualResetEventSlim(false);
            vannes.Add(v);
            return v;
        }

        private string[] Demandes(string debut) { lock (demandes) return demandes.Where(d => d.StartsWith(debut)).ToArray(); }

        /// <summary>Un « back » local : route exacte ⇒ corps, le reste ⇒ 503. Rend son adresse. `crochet` (« MÉTHODE chemin?query », rang de cette
        /// demande identique à partir de 1) impose une réponse, ou null pour la table ; il peut attendre une `Vanne`.</summary>
        private string Servir(Dictionary<string, string> routes, string routeLente = null,
            System.Func<string, int, (int statut, string corps)?> crochet = null)
        {
            var libre = new TcpListener(IPAddress.Loopback, 0);
            libre.Start();
            string url = "http://127.0.0.1:" + ((IPEndPoint)libre.LocalEndpoint).Port;
            libre.Stop();
            var l = new HttpListener();
            l.Prefixes.Add(url + "/");
            l.Start();
            ecouteur = l;
            void Suivante() { try { l.BeginGetContext(Repondre, null); } catch (System.Exception) { } }   // écouteur fermé : fin du test
            void Repondre(System.IAsyncResult ar)
            {
                try
                {
                    HttpListenerContext ctx = l.EndGetContext(ar);
                    Suivante();
                    using (var lecteur = new System.IO.StreamReader(ctx.Request.InputStream))
                    { string recu = lecteur.ReadToEnd(); if (recu.Length > 0) corpsRecu = recu; }
                    if (ctx.Request.Url.AbsolutePath == routeLente) System.Threading.Thread.Sleep(600);   // fil du serveur, déjà réarmé
                    string demande = ctx.Request.HttpMethod + " " + ctx.Request.Url.PathAndQuery;
                    int rang;
                    lock (demandes) { demandes.Add(demande); rang = demandes.Count(d => d == demande); }
                    (int statut, string corps)? impose = crochet?.Invoke(demande, rang);
                    bool connue = routes.TryGetValue(ctx.Request.Url.AbsolutePath, out string corps);
                    if (impose != null) corps = impose.Value.corps;
                    byte[] octets = System.Text.Encoding.UTF8.GetBytes(corps ?? "");
                    ctx.Response.StatusCode = impose?.statut ?? (connue ? 200 : 503);
                    ctx.Response.OutputStream.Write(octets, 0, octets.Length);
                    ctx.Response.Close();
                }
                catch (System.Exception) { }   // une réponse perdue se voit au test : le montant n'arrive pas
            }
            Suivante();
            return url;
        }

        private static string Interieur(int quartier, string relais, string coin) => Corps("\"district_id\":" + quartier
            + ",\"blocks\":[{\"block_id\":" + quartier + "9,\"x\":1,\"y\":1}],\"purchase_options\":["
            + "{\"building_type\":\"distribution_hub\",\"acquisition_price_band\":\"MODERATE\",\"acquisition_price_cents\":\"" + relais + "\"},"
            + "{\"building_type\":\"dealer_spot_front\",\"acquisition_price_band\":\"MINOR\",\"acquisition_price_cents\":\"" + coin + "\"}]");

        /// <summary>Le joueur est au quartier 1 ; un relais ne s'ouvre qu'au quartier 2. Quatre prix distincts : un mauvais type ou un mauvais quartier rougit.</summary>
        private string ServirDeuxQuartiers(Dictionary<string, string> enPlus = null)
        {
            var routes = new Dictionary<string, string>
            {
                ["/v1/me/buildings"] = Corps("\"buildings\":[{\"building\":\"b\",\"block_id\":1,\"district_id\":1,\"operational_type\":\"lab\"}]"),
                ["/v1/world/districts"] = Corps("\"districts\":[{\"id\":1,\"profile\":\"lattice\",\"openable_types\":[\"lab\"]},{\"id\":2,\"profile\":\"stack\",\"openable_types\":[\"distribution_hub\"]}]"),
                ["/v1/city/district/1/interior"] = Interieur(1, "110000", "120000"),
                ["/v1/city/district/2/interior"] = Interieur(2, "210000", "220000"),
                ["/v1/operational/dealers"] = Corps("\"dealers\":[]"),
            };
            if (enPlus != null) foreach (var r in enPlus) routes[r.Key] = r.Value;
            return Servir(routes);
        }

        // ② le pupitre : 10 unités envoyées, le débit et le solde LUS du corps, la phrase d'après, et la barre du haut relit.
        [UnityTest]
        public IEnumerator P13_Pupitre_LaCommandeDitLeSoldeEtFaitRelire()
        {
            LogAssert.ignoreFailingMessages = true;   // la relecture de la fiche tombe sur des 503
            string url = Servir(new Dictionary<string, string>
            {
                ["/v1/operational/precursors/order"] = Corps("\"order_id\":\"o\",\"order_cost_cents\":\"120000\",\"cash_cents_after\":\"880000\""),
            });
            var hote = new GameObject("FicheHost", typeof(RectTransform), typeof(Canvas)); montes.Add(hote);
            var fiche = hote.AddComponent<BuildingCardController>();
            fiche.SetBaseUrl(url);
            fiche.SetMountParent(hote.transform);
            fiche.BuildingId = "b-lab";
            fiche.enabled = false;   // pas de `Start` : il se connecterait
            fiche.RendrePourTest(new BuildingCardDto { building = "b-lab", operational = true, operational_type = "lab" });
            int relectures = 0;
            System.Action avant = RelectureDuPortefeuille.Abonne;
            RelectureDuPortefeuille.Abonne = () => relectures++;
            try { yield return fiche.OrderPrecursor("PYRALIN", BuildingCardController.UnitesDuPupitre); }
            finally { RelectureDuPortefeuille.Abonne = avant; }
            yield return null;   // l'ancienne fiche est détruite en fin de trame
            StringAssert.Contains("\"quantity_units\":10", corpsRecu);
            Assert.AreEqual("120000", fiche.LastActionOutcome.DebitCents);
            Assert.AreEqual("880000", fiche.LastActionOutcome.SoldeApresCents);
            Assert.AreEqual("Précurseur commandé. Il vous reste 8" + Fine + "800" + Fine + "€.",
                hote.GetComponentsInChildren<TextMeshProUGUI>(true).Last(t => t.name == "ActionStatus").text);
            Assert.AreEqual("Précurseur commandé", BuildingCardController.LigneDeCommande(new ActionOutcome { Ok = true }), "solde absent : sans montant");
            Assert.AreEqual(1, relectures, "la barre du haut relit");
        }

        [UnityTest]
        public IEnumerator P5b_LePrixDuRelais_VientDuQuartierOuIlSOuvre()
        {
            LogAssert.ignoreFailingMessages = true;   // les routes hors sujet répondent 503
            // La source de ㉘ est le labo `b` : sans `couriers`, le chargement finit en « indisponible » avant le geste.
            AdresseDuBack.PoserPourTest(ServirDeuxQuartiers(new Dictionary<string, string>
            {
                ["/v1/operational/couriers"] = Corps("\"couriers\":[]"),
                ["/v1/operational/distribution/projection"] = Corps("\"routes\":[],\"caught\":null"),
                ["/v1/operational/storage/b"] = Corps("\"building\":\"b\",\"product_band\":\"LOW\""),
            }));
            var hote = new GameObject("DistributionScreen", typeof(RectTransform)); montes.Add(hote);
            var ecran = hote.AddComponent<DistributionScreenController>();
            ecran.SetToken("jeton");
            float fin = Time.realtimeSinceStartup + 20f;
            while (ecran.BlocDAchatDeRelais < 0 && Time.realtimeSinceStartup < fin) yield return null;   // le prix et le geste sont posés dans la même trame
            Assert.AreEqual((2, "210000"), (ecran.QuartierDAchatDeRelais, ecran.PrixDuRelaisCents));
            yield return null;
            Assert.AreEqual(1, Textes(GameObject.Find("DistributionRoot").transform).Count(t => t == "Acheter un relais · 2" + Fine + "100" + Fine + "€"));
        }

        [UnityTest]
        public IEnumerator P6b_LePrixDuCoinDeVente_VientDuQuartierDuJoueur()
        {
            LogAssert.ignoreFailingMessages = true;
            string url = ServirDeuxQuartiers();
            var hote = new GameObject("Vente", typeof(RectTransform), typeof(Canvas)); montes.Add(hote);
            var ecran = hote.AddComponent<SellingScreenController>();
            ecran.SetBaseUrl(url);
            ecran.SetToken("jeton");
            float fin = Time.realtimeSinceStartup + 20f;
            while (ecran.PrixDuPointDeVenteCents == null && Time.realtimeSinceStartup < fin) yield return null;
            Assert.AreEqual("120000", ecran.PrixDuPointDeVenteCents);
            yield return null;
            Assert.AreEqual(1, Textes(hote.transform).Count(t => t == "Acheter un coin de vente · 1" + Fine + "200" + Fine + "€"));
        }

        /// <summary>㉝ : deux sites touchés de suite, le premier répond APRÈS le second ⇒ la fiche garde le prix du site visé.</summary>
        [UnityTest]
        public IEnumerator P6c_Raser_LaReponseEnRetardDUnAutreSite_NeChangePasLePrix()
        {
            LogAssert.ignoreFailingMessages = true;
            string Fiche(string cents) => Corps("\"output_to_friction_ratio_bucket\":\"good\",\"decommission_cost_cents\":\"" + cents + "\"");
            const string lente = "/v1/friction/nodes/lent";
            AdresseDuBack.PoserPourTest(Servir(new Dictionary<string, string> { [lente] = Fiche("110000"), ["/v1/friction/nodes/vif"] = Fiche("220000") }, lente));
            var hote = new GameObject("Demolition", typeof(RectTransform), typeof(Canvas)); montes.Add(hote);
            var ecran = hote.AddComponent<DemolitionScreenController>();
            ecran.SetToken("jeton");
            var sites = new[] { new DistrictBuildingDto { building = "lent", block_id = 1501 }, new DistrictBuildingDto { building = "vif", block_id = 1502 } };
            ecran.RendrePourTest(new GetFrictionStateResponseDto { friction_bucket = "light" }, batiments: sites, jetonDepense: false);
            ecran.AllerA(DemolitionScreenController.EtatEcran.Global);
            yield return null;
            Button Site(string nom) => Object.FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None).Single(b => b.transform.parent != null && b.transform.parent.name == nom);
            Button lent = Site("Site_1501"), vif = Site("Site_1502");
            lent.onClick.Invoke();
            vif.onClick.Invoke();   // même frame : l'ancien rendu n'est détruit qu'à sa fin
            float fin = Time.realtimeSinceStartup + 20f;
            while (ecran.DerniereFiche == null && Time.realtimeSinceStartup < fin) yield return null;
            Assert.AreEqual("220000", ecran.DerniereFiche?.decommission_cost_cents, "le site visé");
            float attente = Time.realtimeSinceStartup + 1.5f;   // au-delà du retard : la réponse du premier site est arrivée
            while (Time.realtimeSinceStartup < attente) yield return null;
            Assert.AreEqual("220000", ecran.DerniereFiche?.decommission_cost_cents, "la réponse en retard de l'autre site est ignorée");
        }

        [Test]
        public void P7_Ouvrir_LeDevisDuTypeAchete()
        {
            foreach (bool servi in new[] { true, false })
            {
                var hote = new GameObject("Fiche", typeof(RectTransform), typeof(Canvas)); montes.Add(hote);
                var fiche = hote.AddComponent<BuildingCardController>();
                fiche.SetBaseUrl("http://127.0.0.1:9");
                fiche.SetMountParent(hote.transform);
                BuildingCardDto dto = BuildingCardClient.LireFiche(Corps("\"building\":\"b\",\"setup_state\":\"NOT_CONVERTED\",\"cover_band\":\"NONE\",\"operational_type\":\"\","
                    + "\"structural_state\":\"OPERATIONAL\",\"seized_amount\":\"NONE\",\"repair_cost\":\"NONE\",\"raid_risk\":\"LOW\",\"lab_tier_band\":\"NONE\","
                    + "\"purchased_type\":\"stash\",\"convertible_types\":[\"lab\",\"stash\"]"
                    + (servi ? ",\"conversion_cost_cents_by_type\":{\"lab\":\"7700\",\"stash\":\"1000000\"}" : "")));
                fiche.RendrePourTest(dto);
                string libelle = hote.GetComponentsInChildren<Button>(true).Single(b => b.name == "Action_ouvrir").GetComponentInChildren<TextMeshProUGUI>(true).text;
                Assert.AreEqual(servi ? "Ouvrir · " + DixMille : "Ouvrir", libelle, "le devis du type ACHETÉ (stash), jamais celui du voisin");
            }
        }

        // ───────────────────────────── ① ㊴ ㉓ ② ─────────────────────────────

        [Test]
        public void P8_LaPlanque_SonArgentEstCeluiDeLaPlanqueRetenue()
        {
            var e = new EtatDeLaSuite { Palier = 1 };
            StashDto s = JsonUtility.FromJson<StashEnvelope>(Corps("\"safehouses\":["
                + "{\"safehouse_id\":\"a\",\"load_bucket\":\"LOW\",\"stash_held_cents\":\"99900\"},"
                + "{\"safehouse_id\":\"b\",\"load_bucket\":\"HIGH\",\"stash_held_cents\":\"1000000\"},"
                + "{\"safehouse_id\":\"c\",\"load_bucket\":\"NOMINAL\",\"stash_held_cents\":\"55500\"}]")).payload.data;
            foreach (SafehouseDto p in s.safehouses) e.RetenirLaPlanque(p);
            Assert.AreEqual(("HIGH", "1000000"), (e.ChargePlanque, e.ArgentPlanqueCents), "charge et argent de la MÊME planque");
            Assert.AreEqual("De l’argent attend dans la planque · " + DixMille, LaSuite.Lignes(e).Single(l => l.Id == "E").Titre);

            var ancien = new EtatDeLaSuite { Palier = 1 };
            ancien.RetenirLaPlanque(new SafehouseDto { load_bucket = "HIGH" });
            Assert.AreEqual("De l’argent attend dans la planque", LaSuite.Lignes(ancien).Single(l => l.Id == "E").Titre);
        }

        [Test]
        public void P9_LaCoupeDesComptables_UnCumul_JamaisUnMois()
        {
            GetForensicResponseDto D(string champs) => JsonUtility.FromJson<GetForensicEnvelope>(Corps("\"audit_risk_bucket\":\"quiet\"" + champs)).payload.data;
            // Audit comptable : sans inspection servie la piste n'a rien à dire, la note est le CUMUL seul, sans saut de ligne devant.
            Assert.AreEqual("Vos comptables ont touché " + DixMille + " depuis le début.",
                ForensicScreenController.NoteDesPistes(D(",\"declared_cut_cents\":\"1000000\"")));
            Assert.AreEqual("", ForensicScreenController.NoteDesPistes(null));
            Assert.AreEqual("", ForensicScreenController.NoteDesPistes(D("")), "clé absente : rien à dire");
            Assert.AreEqual("", ForensicScreenController.NoteDesPistes(D(",\"declared_cut_cents\":\"0\"")), "rien versé : rien à dire");
            Assert.AreEqual("Vos comptables ont touché 0,40" + Fine + "€ depuis le début.",
                ForensicScreenController.NoteDesPistes(D(",\"declared_cut_cents\":\"40\"")), "quelques centimes : dits au centime");
            // avec une note de piste, le cumul passe à la ligne
            StringAssert.EndsWith(".\nVos comptables ont touché " + DixMille + " depuis le début.",
                ForensicScreenController.NoteDesPistes(D(",\"audit_risk_inspection\":\"never\",\"declared_cut_cents\":\"1000000\"")));
        }

        [Test]
        public void P10_LeRecuDeLaVitrine_ZeroEstUnSolde_LAbsenceNon()
        {
            PurchaseData recu = ShopClient.LireRecu(Corps("\"sku_id\":\"x\",\"price_marks\":120,\"marks_after\":0"));
            Assert.AreEqual((120, 0, true), (recu.price_marks, recu.marks_after, recu.SoldeServi));
            Assert.IsFalse(ShopClient.LireRecu(Corps("\"sku_id\":\"x\"")).SoldeServi, "back antérieur : le solde se relit");
        }

        [Test]
        public void P11_LesPassesDeLaCuisson_UneChaine_VideNEstPasZero()
        {
            LabCookDto L(string champs) => JsonUtility.FromJson<LabCookEnvelope>(Corps("\"building\":\"b\"" + champs)).payload.data;
            Assert.AreEqual("3", L(",\"refining_passes\":\"3\"").refining_passes);
            Assert.AreEqual("0", L(",\"refining_passes\":\"0\"").refining_passes);
            Assert.IsTrue(string.IsNullOrEmpty(L(",\"refining_passes\":\"\"").refining_passes));
            Assert.IsTrue(string.IsNullOrEmpty(L("").refining_passes), "clé absente ≠ « 0 passe »");
        }

        // ───────────────────────────── ② réparer et montées ; ㉛ la Loi ; ㊵ la Filière ─────────────────────────────

        private static string Montant(long euros) => Argent.Montant(euros, "fr");
        private static string Fiche(string champs) => Corps("\"building\":\"b\",\"setup_state\":\"OPERATIONAL\",\"operational\":true," + champs);

        private BuildingCardController MonterFiche(string url)
        {
            var hote = new GameObject("FicheHost", typeof(RectTransform), typeof(Canvas)); montes.Add(hote);
            var fiche = hote.AddComponent<BuildingCardController>();
            fiche.SetBaseUrl(url);
            fiche.SetMountParent(hote.transform);
            fiche.BuildingId = "b";
            fiche.enabled = false;   // pas de `Start` : il se connecterait
            return fiche;
        }

        private static string Bouton(BuildingCardController f, string nom) =>
            f.GetComponentsInChildren<Button>(true).Last(b => b.name == nom).GetComponentInChildren<TextMeshProUGUI>(true).text;

        private static string Statut(BuildingCardController f) =>
            f.GetComponentsInChildren<TextMeshProUGUI>(true).Last(t => t.name == "ActionStatus").text;

        // ② Réparer : le devis sur le bouton, puis le solde APRÈS encore écrit sur la fiche RELUE.
        [UnityTest]
        public IEnumerator P20_Reparer_DevisAvant_SoldeApres_ClesAbsentes_Rien()
        {
            LogAssert.ignoreFailingMessages = true;
            string abimee = "\"operational_type\":\"stash\",\"structural_state\":\"DAMAGED\",\"repair_cost\":\"MAJOR\"";
            string url = Servir(new Dictionary<string, string>
            {
                ["/v1/operational/building/b"] = Fiche(abimee),   // la relecture
                ["/v1/operational/building/b/repair"] = Corps("\"repairing\":true,\"repair_cost_cents\":\"1000000\",\"cash_cents_after\":\"880000\""),
            });
            BuildingCardController fiche = MonterFiche(url);
            fiche.RendrePourTest(BuildingCardClient.LireFiche(Fiche(abimee + ",\"repair_cost_cents\":\"1000000\"")));
            Assert.AreEqual("Réparer · " + DixMille, Bouton(fiche, "Action_reparer"));
            yield return fiche.Repair();
            yield return null;
            Assert.AreEqual("1000000", fiche.LastActionOutcome.DebitCents);
            Assert.AreEqual("Réparation lancée. " + Reste, Statut(fiche), "le solde survit à la relecture");
            fiche.RendrePourTest(BuildingCardClient.LireFiche(Fiche(abimee)));
            yield return null;
            StringAssert.DoesNotContain("€", Bouton(fiche, "Action_reparer"), "devis absent : aucun montant");
        }

        // ② les trois montées qui ont un geste : devis `next_tier_upgrade_cost_cents`, débit `upgrade_cost_cents`.
        [UnityTest]
        public IEnumerator P21_Montees_DevisAvant_SoldeApres_DernierPalier_Rien()
        {
            LogAssert.ignoreFailingMessages = true;
            var cas = new[]
            {
                ("specialized_lab", "\"lab_tier_band\":\"BASIC\"", "upgrade-tier", "Action_agrandir_le_labo", "Agrandir le labo", "Labo agrandi. "),
                ("distribution_hub", "\"hub_tier_band\":\"SMALL\"", "upgrade-hub-tier", "Action_agrandir_le_relais", "Agrandir le relais", "Relais agrandi. "),
                ("money_holding", "\"money_holding_tier_band\":\"SMALL\"", "upgrade-money-holding-tier", "Action_agrandir_la_banque", "Agrandir la banque", "Banque agrandie. "),
            };
            var routes = new Dictionary<string, string>();
            foreach (var c in cas)
                routes["/v1/operational/building/b/" + c.Item3] = Corps("\"upgraded\":true,\"upgrade_cost_cents\":\"1000000\",\"cash_cents_after\":\"880000\"");
            string url = Servir(routes);
            foreach (var c in cas)
            {
                string champs = "\"operational_type\":\"" + c.Item1 + "\",\"structural_state\":\"OPERATIONAL\"," + c.Item2;
                routes["/v1/operational/building/b"] = Fiche(champs);
                BuildingCardController fiche = MonterFiche(url);
                fiche.RendrePourTest(BuildingCardClient.LireFiche(Fiche(champs + ",\"next_tier_upgrade_cost_cents\":\"1000000\"")));
                Assert.AreEqual(c.Item5 + " · " + DixMille, Bouton(fiche, c.Item4));
                yield return c.Item1 == "specialized_lab" ? fiche.UpgradeTier()
                    : c.Item1 == "distribution_hub" ? fiche.UpgradeHubTier() : fiche.UpgradeMoneyHoldingTier();
                yield return null;
                Assert.AreEqual("1000000", fiche.LastActionOutcome.DebitCents, c.Item3);
                Assert.AreEqual(c.Item6 + Reste, Statut(fiche), c.Item3);
                fiche.RendrePourTest(BuildingCardClient.LireFiche(Fiche(champs)));
                yield return null;
                Assert.AreEqual(c.Item5, Bouton(fiche, c.Item4), "clé absente : le libellé seul");
                Object.DestroyImmediate(fiche.gameObject);
            }
        }

        // Le titre de la carte comme ㉛ le rend (`LoiScreenController`) : clé `loi.bloc.la_filiere`, repli « La filière ».
        private static string TitreFiliere => Libelle.De("loi", "bloc", "La filière");

        private static string Parloir(string avocats, string suite = "") =>
            Corps("\"activeCases\":[{\"caseId\":\"c\",\"leak\":\"low\",\"payoff_cost_cents\":4000000},{\"caseId\":\"d\",\"leak\":\"low\"}],\"lawyerRoster\":[" + avocats + "]" + suite);

        private static string Avocat(string id, string tier, string prix) =>
            "{\"lawyerId\":\"" + id + "\",\"lawyerLabel\":\"X\",\"lawyerNameI18n\":{\"key\":\"k\",\"params\":{\"nom\":\"N\"}},\"tier\":\"" + tier
            + "\",\"retainer\":true,\"activeCaseCount\":0" + prix + "}";

        // ㉛ `number | null` : absent et null ne sont PAS 0 ; devis sur la carte du palier, tarif contracté sans mot de débit, solde après l'embauche.
        [UnityTest]
        public IEnumerator P22_Loi_DevisAvant_SoldeApres_AbsentOuNull_Rien()
        {
            LogAssert.ignoreFailingMessages = true;
            GetLegalResponseDto lu = LoiClient.LirePanneau(Parloir(
                Avocat("a", "boutique", ",\"hire_cost_cents\":1000000,\"retainer_monthly_cost_cents\":500000") + ","
                + Avocat("b", "corruption_pipeline", ",\"hire_cost_cents\":null,\"retainer_monthly_cost_cents\":null") + ","
                + Avocat("z", "public_defender", "")));
            Assert.AreEqual(("1000000", "500000"), (lu.lawyerRoster[0].PrixDEmbaucheCents, lu.lawyerRoster[0].TarifContracteCents));
            Assert.IsNull(lu.lawyerRoster[1].PrixDEmbaucheCents); Assert.IsNull(lu.lawyerRoster[1].TarifContracteCents);
            Assert.IsNull(lu.lawyerRoster[2].PrixDEmbaucheCents); Assert.IsNull(lu.lawyerRoster[2].TarifContracteCents);
            Assert.AreEqual("4000000", lu.activeCases[0].PrixDuClassementCents); Assert.IsNull(lu.activeCases[1].PrixDuClassementCents);

            string url = Servir(new Dictionary<string, string>
            {
                ["/v1/me/legal/lawyers"] = Parloir(Avocat("a", "boutique", ",\"hire_cost_cents\":1000000"),
                    ",\"cost_cents\":1000000,\"cash_cents_after\":\"880000\""),
            });
            AdresseDuBack.PoserPourTest(url);
            var hote = new GameObject("Loi", typeof(RectTransform), typeof(Canvas)); montes.Add(hote);
            var ecran = hote.AddComponent<LoiScreenController>();
            ecran.SetToken("jeton");
            ecran.RendrePourTest(lu);
            yield return null;
            Assert.AreEqual(1, ecran.RenderedTexts.Count(t => t == "Un cabinet · " + DixMille));
            Assert.AreEqual(1, ecran.RenderedTexts.Count(t => t == TitreFiliere), "devis null : le titre seul");
            Assert.AreEqual(1, ecran.RenderedTexts.Count(t => t == ValeurAttendue.Cle("loi.bloc.sous_retention", "sous contrat") + " · tarif contracté\u00A0: " + Montant(5000)));
            Assert.AreEqual(2, ecran.RenderedTexts.Count(t => t == ValeurAttendue.Cle("loi.bloc.sous_retention", "sous contrat")), "tarif null ou absent : l'état seul");
            Assert.IsFalse(ecran.RenderedTexts.Any(t => t.StartsWith("Il vous reste")), "avant le geste : aucun solde");

            yield return ecran.RecruterAvocatEtRecharger("boutique");
            yield return null;
            Assert.IsTrue(ecran.DernierRecrutementOk);
            Assert.AreEqual(1, ecran.RenderedTexts.Count(t => t == Reste));
            Assert.AreEqual(1, ecran.RenderedTexts.Count(t => t == "Un cabinet · " + DixMille), "le devis survit au rendu d'après");

            ecran.RendrePourTest(LoiClient.LirePanneau(Corps("\"activeCases\":[],\"lawyerRoster\":[]")));
            yield return null;
            Assert.AreEqual(1, ecran.RenderedTexts.Count(t => t == "Un cabinet"), "aucun avocat de ce palier : aucun devis");
        }

        // ㉛ le devis par palier est servi à la racine du panneau : affiché sans aucun avocat au roster, et il survit au rendu d'après l'embauche.
        [UnityTest]
        public IEnumerator P22b_Loi_PalierSansAvocatAuRoster_PrixAffiche()
        {
            LogAssert.ignoreFailingMessages = true;
            const string parPalier = ",\"hire_cost_cents_by_tier\":{\"boutique\":1000000,\"corruption_pipeline\":4000000}";
            string url = Servir(new Dictionary<string, string>
            {
                ["/v1/me/legal/lawyers"] = Parloir("", parPalier + ",\"cost_cents\":1000000,\"cash_cents_after\":\"880000\""),
            });
            AdresseDuBack.PoserPourTest(url);
            var hote = new GameObject("Loi", typeof(RectTransform), typeof(Canvas)); montes.Add(hote);
            var ecran = hote.AddComponent<LoiScreenController>();
            ecran.SetToken("jeton");
            ecran.RendrePourTest(LoiClient.LirePanneau(Parloir("", parPalier)));
            yield return null;
            Assert.AreEqual(1, ecran.RenderedTexts.Count(t => t == "Un cabinet · " + DixMille));
            Assert.AreEqual(1, ecran.RenderedTexts.Count(t => t == TitreFiliere + " · " + Montant(40000)));

            yield return ecran.RecruterAvocatEtRecharger("boutique");
            yield return null;
            Assert.IsTrue(ecran.DernierRecrutementOk);
            Assert.AreEqual(1, ecran.RenderedTexts.Count(t => t == "Un cabinet · " + DixMille));
            Assert.AreEqual(1, ecran.RenderedTexts.Count(t => t == TitreFiliere + " · " + Montant(40000)));
        }

        // ㉛ champ absent (ou palier absent de la carte) et roster sans avocat de ce palier : le titre seul.
        [UnityTest]
        public IEnumerator P22c_Loi_ChampAbsent_AucunPrixInvente()
        {
            LogAssert.ignoreFailingMessages = true;
            AdresseDuBack.PoserPourTest(Servir(new Dictionary<string, string>()));
            var hote = new GameObject("Loi", typeof(RectTransform), typeof(Canvas)); montes.Add(hote);
            var ecran = hote.AddComponent<LoiScreenController>();
            ecran.SetToken("jeton");
            ecran.RendrePourTest(LoiClient.LirePanneau(Parloir(Avocat("z", "public_defender", ""))));
            yield return null;
            Assert.AreEqual(1, ecran.RenderedTexts.Count(t => t == "Un cabinet"));
            Assert.AreEqual(1, ecran.RenderedTexts.Count(t => t == TitreFiliere));

            ecran.RendrePourTest(LoiClient.LirePanneau(Parloir("", ",\"hire_cost_cents_by_tier\":{\"boutique\":1000000}")));
            yield return null;
            Assert.AreEqual(1, ecran.RenderedTexts.Count(t => t == "Un cabinet · " + DixMille));
            Assert.AreEqual(1, ecran.RenderedTexts.Count(t => t == TitreFiliere), "palier absent de la carte : le titre seul");
        }

        // ㉛ les deux gestes d'après l'embauche : la rétention efface le solde et garde les prix par palier (servis par le `PUT`) ; un refus
        // efface le solde, dit sa phrase et ne touche pas aux prix. La barre n'est relue qu'après le débit.
        [UnityTest]
        public IEnumerator P22d_Loi_RetentionEtRefusApresEmbauche_SoldeEfface_PrixGardes()
        {
            LogAssert.ignoreFailingMessages = true;   // le refus est un 503
            const string parPalier = ",\"hire_cost_cents_by_tier\":{\"boutique\":1000000,\"corruption_pipeline\":4000000}";
            string commis = Avocat("z", "public_defender", "");
            var routes = new Dictionary<string, string>
            {
                ["/v1/me/legal/lawyers"] = Parloir(commis, parPalier + ",\"cost_cents\":1000000,\"cash_cents_after\":\"880000\""),
                ["/v1/me/legal/lawyers/z/retainer"] = Parloir(commis, parPalier),
            };
            string url = Servir(routes);
            AdresseDuBack.PoserPourTest(url);
            var hote = new GameObject("Loi", typeof(RectTransform), typeof(Canvas)); montes.Add(hote);
            var ecran = hote.AddComponent<LoiScreenController>();
            ecran.SetToken("jeton");
            ecran.RendrePourTest(LoiClient.LirePanneau(Parloir(commis, parPalier)));
            int relectures = 0;
            System.Action avant = RelectureDuPortefeuille.Abonne;
            RelectureDuPortefeuille.Abonne = () => relectures++;
            try
            {
                yield return ecran.RecruterAvocatEtRecharger("boutique");
                yield return null;
                Assert.AreEqual(1, Textes(hote.transform).Count(t => t == Reste));
                Assert.AreEqual(1, relectures, "après le débit, la barre relit");

                yield return ecran.BasculerRetainerEtRecharger("z", false);
                yield return null;
                Assert.IsTrue(ecran.DernierBasculementRetainerOk);
                Assert.IsFalse(Textes(hote.transform).Any(t => t.StartsWith("Il vous reste")), "rétention : aucun solde périmé");
                Assert.AreEqual(1, Textes(hote.transform).Count(t => t == "Un cabinet · " + DixMille));
                Assert.AreEqual(1, Textes(hote.transform).Count(t => t == TitreFiliere + " · " + Montant(40000)));

                yield return ecran.RecruterAvocatEtRecharger("boutique");
                yield return null;
                Assert.AreEqual(1, Textes(hote.transform).Count(t => t == Reste));
                routes.Remove("/v1/me/legal/lawyers");   // la suivante est refusée
                yield return ecran.RecruterAvocatEtRecharger("boutique");
                yield return null;
                Assert.IsFalse(ecran.DernierRecrutementOk);
                Assert.IsFalse(Textes(hote.transform).Any(t => t.StartsWith("Il vous reste")), "refus : aucun solde périmé");
                Assert.IsNotEmpty(ecran.PhraseDuRefus);
                Assert.AreEqual(1, Textes(hote.transform).Count(t => t == ecran.PhraseDuRefus), "le refus est dit");
                Assert.AreEqual(1, Textes(hote.transform).Count(t => t == "Un cabinet · " + DixMille));
                Assert.AreEqual(2, relectures, "ni la rétention ni le refus ne sollicitent la barre");
            }
            finally { RelectureDuPortefeuille.Abonne = avant; }
        }

        // ㊵ le montant de l'étape, à côté de l'argent qui attend, au centime ; absent, la phrase seule.
        [UnityTest]
        public IEnumerator P23_Filiere_LeMontantDeLEtape_AbsentRien_SousLEuroAuCentime()
        {
            string Etape(string n, string occupation) => "{\"node\":\"" + n + "\",\"cleanliness_band\":\"PARTIAL\",\"has_cash\":true" + occupation + "}";
            LaunderingPipelineDto dto = JsonUtility.FromJson<LaunderingPipelineEnvelope>(Corps("\"stages\":["
                + Etape("a", ",\"occupancy_cents\":\"1000000\"") + "," + Etape("b", "") + "," + Etape("c", ",\"occupancy_cents\":\"40\"") + "]")).payload.data;
            var hote = new GameObject("Filiere", typeof(RectTransform), typeof(Canvas)); montes.Add(hote);
            var ecran = hote.AddComponent<FiliereScreenController>();
            ecran.RendrePourTest(dto);
            yield return null;
            string[] textes = Textes(hote.transform);
            Assert.AreEqual(1, textes.Count(t => t == "de l'argent attend à cette étape · " + DixMille));
            Assert.AreEqual(1, textes.Count(t => t == "de l'argent attend à cette étape · 0,40" + Fine + "€"), "quelques centimes : dits au centime");
            Assert.AreEqual(1, textes.Count(t => t.EndsWith("attend à cette étape")), "absent : la phrase seule");
        }

        /// <summary>Un montant dans une fonte sans ses glyphes serait un carré : les deux fontes qui l'écrivent le savent dessiner.</summary>
        [Test]
        public void P12_LesFontesDessinentLeMontant()
        {
            foreach (TMP_FontAsset f in new[] { DesignTokens.Current.hudSerifFont, DesignTokens.Current.primaryFont })
                foreach (char c in DixMille + "·$,")
                    Assert.IsTrue(f.HasCharacter(c, searchFallbacks: true, tryAddCharacter: true), $"{f.name} : U+{(int)c:X4}");
        }

        // ───────────────────────────── ② planque et devis d'entretien (montants à l'écran, design 2026-12-23, lot L2) ─────────────────────────────

        private const string Banque = "\"building\":\"b\",\"setup_state\":\"OPERATIONAL\",\"cover_band\":\"STANDARD\",\"operational\":true,"
            + "\"operational_type\":\"money_holding\",\"structural_state\":\"OPERATIONAL\",\"raid_risk\":\"LOW\",\"money_holding_tier_band\":\"MEDIUM\","
            + "\"held_band\":\"MODERATE\",\"capacity_band\":\"BUSY\",\"yield_band\":\"EARNING\",\"forfeiture_band\":\"NONE\","
            + "\"lapse_phase_bucket\":\"WITHIN_WINDOW\",\"days_until_maintenance_due\":5";

        private static string Montant(string unites) => unites.Replace(" ", Fine) + Fine + "€";

        /// <summary>La banque, lue du corps BRUT (une faute de nom de champ rougit) puis rendue ; jamais de `Start` (il se connecterait).</summary>
        private BuildingCardController RendreLaBanque(string champs, Transform parent = null, string url = "http://127.0.0.1:9")
        {
            var hote = new GameObject("FicheHost", typeof(RectTransform), typeof(Canvas)); montes.Add(hote);
            if (parent != null) hote.transform.SetParent(parent, false);
            var h = (RectTransform)hote.transform;
            if (parent != null) { h.anchorMin = Vector2.zero; h.anchorMax = Vector2.one; h.offsetMin = h.offsetMax = Vector2.zero; }
            var fiche = hote.AddComponent<BuildingCardController>();
            fiche.SetBaseUrl(url);
            fiche.SetMountParent(hote.transform);
            fiche.BuildingId = "b";
            fiche.enabled = false;
            fiche.RendrePourTest(BuildingCardClient.LireFiche(Corps(Banque + champs)));
            return fiche;
        }

        private TextMeshProUGUI Valeur(string rangee) => montes.Last(g => g != null).GetComponentsInChildren<TextMeshProUGUI>(true)
            .Single(t => t.name == "Value" && t.transform.parent.name == "Row_" + rangee);

        private TextMeshProUGUI DuTransfert() => montes.Last(g => g != null).GetComponentsInChildren<TextMeshProUGUI>(true)
            .Last(t => t.name == "TransferAmountValue");   // le dernier : l'ancien n'est détruit qu'à la fin de la trame

        [Test]
        public void P14_Banque_AbsentRienNeChange_ZeroEstUnMontant()
        {
            RendreLaBanque("");
            Assert.AreEqual("Dans 5 j", Valeur("entretien").text, "devis absent : l'échéance d'avant, caractère pour caractère");
            Assert.AreEqual(BuildingCardController.HeldLabel("MODERATE"), Valeur("en_depot").text, "pot absent : le mot d'avant");

            RendreLaBanque(",\"held_cents\":\"0\",\"maintenance_cost_cents\":\"0\"");
            Assert.AreEqual("Dans 5 j · " + Montant("0"), Valeur("entretien").text);
            Assert.AreEqual(BuildingCardController.HeldLabel("MODERATE") + " · " + Montant("0"), Valeur("en_depot").text);

            RendreLaBanque(",\"held_cents\":\"5000000\",\"capacity_cents\":\"500000000\",\"maintenance_cost_cents\":\"120000\"");
            Assert.AreEqual("Dans 5 j · " + Montant("1 200"), Valeur("entretien").text);
            Assert.AreEqual(BuildingCardController.HeldLabel("MODERATE") + " · " + Montant("50 000"), Valeur("en_depot").text);
        }

        [UnityTest]
        public IEnumerator P15_Banque_LeCranDuTransfertDitSonMontant()
        {
            BuildingCardController fiche = RendreLaBanque("");
            Assert.AreEqual("Small · " + Montant("10 000"), DuTransfert().text);
            fiche.SetTransferAmount(10_000_000);
            yield return null;
            Assert.AreEqual("Medium · " + Montant("100 000"), DuTransfert().text, "le montant suit le cran choisi");
        }

        [Test]
        public void P16_LesClesDeLaPlanque_DeclareesEtPasDAutres()
        {
            string[] Cents(System.Type t) => t.GetFields().Select(f => f.Name).Where(n => n.Contains("_cents")).OrderBy(n => n, System.StringComparer.Ordinal).ToArray();
            CollectionAssert.AreEqual(new[] { "capacity_cents", "held_cents", "maintenance_cost_cents", "next_tier_upgrade_cost_cents", "repair_cost_cents" },
                Cents(typeof(BuildingCardDto)));
            CollectionAssert.AreEqual(new[] { "acquisition_price_cents", "cash_cents_after", "conversion_cost_cents", "held_cents_after", "injected_cents", "order_cost_cents",
                    "repair_cost_cents", "upgrade_cost_cents" },
                Cents(typeof(MontantsServisDto)));
            string depot = Corps("\"deposited\":true,\"cash_cents_after\":\"880000\",\"held_cents_after\":\"6000000\"");
            Assert.AreEqual("6000000", JsonUtility.FromJson<MontantsServisEnvelope>(depot).payload.data.held_cents_after);
            var issue = new ActionOutcome { Ok = true };
            BuildingCardClient.LireLesMontants(depot, issue);
            Assert.AreEqual(((string)null, "880000"), (issue.DebitCents, issue.SoldeApresCents), "le pot d'après n'est ni un débit ni le solde");
        }

        /// <summary>Les montants servis de la banque ne font que passer par `Argent.Suivi` : aucun calcul ; `stash_held_cents` (planque de ①) n'entre
        /// pas sur ②.</summary>
        [Test]
        public void P17_Banque_AucunCalculSurLesMontantsServis()
        {
            var cle = new System.Text.RegularExpressions.Regex(@"\b(held_cents|held_cents_after|capacity_cents|maintenance_cost_cents|PrixEntretien)\b");   // la fonction rend le prix : on la suit comme la clé
            var calcul = new System.Text.RegularExpressions.Regex(
                @"_cents(_after)?\s*[-+*/]|[-+*/]\s*(\w+\.)?\w*_cents|PrixEntretien\s*\([^()]*\)[)\s]*[-+*/]|[-+*/][\s(]*([\w.]+\()?(\w+\.)?PrixEntretien\b|\bParse\(|\bTryParse\(|\bMultiply\(");
            int usages = 0;
            foreach (string fichier in System.IO.Directory.GetFiles(Application.dataPath + "/Scripts/Operational/BuildingCard", "*.cs"))
            {
                string code = System.Text.RegularExpressions.Regex.Replace(System.IO.File.ReadAllText(fichier), @"//[^\r\n]*", "");
                StringAssert.DoesNotContain("stash_held_cents", code, fichier);
                foreach (string instruction in code.Split(';').Where(i => cle.IsMatch(i)))
                {
                    if (System.Text.RegularExpressions.Regex.IsMatch(instruction, @"public string \w+\s*$")) continue;   // la déclaration du champ, elle seule
                    usages++;
                    // exceptés NOMMÉMENT de `Argent.Suivi(` (pas de l'interdit de calcul) : la fonction, la comparaison « fiche inchangée »
                    // et la comparaison « solde insuffisant »
                    if (!instruction.Contains("string PrixEntretien(") && !instruction.Contains("bool MemeOffreDEntretien(")
                        && !instruction.Contains("bool EntretienTropCher("))
                        StringAssert.Contains("Argent.Suivi(", instruction, fichier);
                    Assert.IsFalse(calcul.IsMatch(instruction), fichier + " : " + instruction.Trim());
                }
            }
            Assert.AreEqual(7, usages, "anti-vacuité : PrixEntretien, la ligne d'entretien, « En dépôt », les deux comparaisons (fiche inchangée, solde insuffisant) et les deux boutons");
        }

        /// <summary>G1 — l'EFFET : chaque chiffre des trois lignes dessine des pixels (un texte `Truncate` trop étroit les mangerait en premier,
        /// et l'égalité sur `.text` ne le verrait pas).</summary>
        [UnityTest]
        public IEnumerator P18_Banque_LesChiffresSontPeints()
        {
            const int W = 640, H = 1280;
            var rt = new RenderTexture(W, H, 24, RenderTextureFormat.ARGB32);
            var camGo = new GameObject("fiche_cam"); montes.Add(camGo);
            Camera cam = camGo.AddComponent<Camera>();
            cam.targetTexture = rt; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.black; cam.orthographic = true; cam.enabled = false;
            var canGo = new GameObject("fiche_canvas", typeof(Canvas), typeof(CanvasScaler)); montes.Add(canGo);
            Canvas canvas = canGo.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = cam;
            CanvasScaler cs = canGo.GetComponent<CanvasScaler>();
            cs.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize; cs.scaleFactor = W / 1280f;

            Color32[] Photo()
            {
                Canvas.ForceUpdateCanvases(); cam.Render();
                RenderTexture avant = RenderTexture.active; RenderTexture.active = rt;
                var t = new Texture2D(W, H, TextureFormat.RGB24, false);
                t.ReadPixels(new Rect(0, 0, W, H), 0, 0); t.Apply(); RenderTexture.active = avant;
                Color32[] p = t.GetPixels32(); Object.DestroyImmediate(t);
                return p;
            }

            RendreLaBanque(",\"held_cents\":\"5000000\",\"maintenance_cost_cents\":\"120000\"", canGo.transform);
            yield return null;
            yield return null;
            var lignes = new[] { (Valeur("entretien"), "1200"), (Valeur("en_depot"), "50000"), (DuTransfert(), "10000") };
            foreach ((TextMeshProUGUI texte, string chiffres) in lignes)
            {
                Color32[] avec = Photo();
                texte.enabled = false;
                Color32[] sans = Photo();
                texte.enabled = true;
                Canvas.ForceUpdateCanvases(); texte.ForceMeshUpdate();
                var peints = new System.Text.StringBuilder();
                var c = (RectTransform)canGo.transform;
                for (int i = 0; i < texte.textInfo.characterCount; i++)
                {
                    TMP_CharacterInfo g = texte.textInfo.characterInfo[i];
                    if (i <= texte.text.IndexOf('·') || !g.isVisible || !char.IsDigit(g.character)) continue;   // après le point médian : le montant, pas « 5 j »
                    Vector2 bas = c.InverseTransformPoint(texte.transform.TransformPoint(g.bottomLeft));
                    Vector2 haut = c.InverseTransformPoint(texte.transform.TransformPoint(g.topRight));
                    int x0 = Mathf.Max(0, Mathf.FloorToInt((bas.x - c.rect.xMin) / c.rect.width * W)), x1 = Mathf.Min(W - 1, Mathf.CeilToInt((haut.x - c.rect.xMin) / c.rect.width * W));
                    int y0 = Mathf.Max(0, Mathf.FloorToInt((bas.y - c.rect.yMin) / c.rect.height * H)), y1 = Mathf.Min(H - 1, Mathf.CeilToInt((haut.y - c.rect.yMin) / c.rect.height * H));
                    bool encre = false;
                    for (int y = y0; y <= y1 && !encre; y++)
                        for (int x = x0; x <= x1 && !encre; x++)
                            encre = !avec[y * W + x].Equals(sans[y * W + x]);
                    if (encre) peints.Append(g.character);
                }
                Assert.AreEqual(chiffres, peints.ToString(), $"« {texte.text} » : les chiffres peints");
            }
            cam.targetTexture = null; rt.Release(); Object.DestroyImmediate(rt);
        }

        /// <summary>Le dépôt de bout en bout : le corps servi est lu, la fiche relue dit le nouveau pot, la barre du haut relit.</summary>
        [UnityTest]
        public IEnumerator P19_Banque_ApresLeDepot_LePotReluEtLaBarreSollicitee()
        {
            LogAssert.ignoreFailingMessages = true;   // les routes hors sujet répondent 503
            string url = Servir(new Dictionary<string, string>
            {
                ["/v1/operational/building/b/deposit-cash"] = Corps("\"deposited\":true,\"cash_cents_after\":\"880000\",\"held_cents_after\":\"6000000\""),
                ["/v1/operational/building/b"] = Corps(Banque + ",\"held_cents\":\"6000000\""),
            });
            BuildingCardController fiche = RendreLaBanque(",\"held_cents\":\"5000000\"", url: url);
            int relectures = 0;
            System.Action avant = RelectureDuPortefeuille.Abonne;
            RelectureDuPortefeuille.Abonne = () => relectures++;
            try { yield return fiche.DepositCash(); }
            finally { RelectureDuPortefeuille.Abonne = avant; }
            yield return null;   // l'ancienne fiche est détruite en fin de trame
            StringAssert.Contains("\"amount_cents\":1000000", corpsRecu);
            Assert.AreEqual(BuildingCardController.HeldLabel("MODERATE") + " · " + Montant("60 000"), Valeur("en_depot").text);
            Assert.AreEqual(1, relectures, "la barre du haut relit");
        }

        // ───────────────────────────── BLANCHIR, lot A : le montant avant le geste, ce qui est parti après (design 2026-12-24) ─────────────────────────────
        // Contrôles positifs à jouer quand Unity sera ouvert (NON joués) : retirer la ligne, voir rougir, remettre.
        //   F2 la lecture du devis (`RefreshDevisDeBlanchiment`, `LireLeDevisDeBlanchiment`) · F4 la phrase composée · F5 `EffacerLeMontantDeBlanchir`
        //   et, pour ㊵, la relecture après refus sortie de `envoiEnCours` (un second POST part) · F5b le repeint après refus (`retenu.text`)\n        //   F5c la comparaison du couple (`LibelleDuBoutonBlanchir`) · F5d `buildingId == id` dans `RefreshDevisDeBlanchiment`.

        private const string DemandeDeDevis = "GET /v1/operational/laundering/inject/quote?";
        private const string DemandeDInject = "POST /v1/operational/laundering/inject";
        private const string DansLaFiliere = "L’argent est dans la filière, pas sur votre compte.";
        private static readonly string Conflit = "{\"payload\":{\"error\":{\"code\":\"RESOURCE_STATE_CONFLICT\"}}}";

        private static string DevisDe(string cents) => Corps("\"injected_cents\":\"" + cents + "\"");

        /// <summary>La façade « b » : deux planques (« p » est la plus chargée) ; le devis (100 €) diffère du montant du POST (250 €).</summary>
        private static Dictionary<string, string> RoutesDeBlanchir() => new Dictionary<string, string>
        {
            ["/v1/operational/building/b"] = Fiche("\"operational_type\":\"front_shop\",\"structural_state\":\"OPERATIONAL\""),
            ["/v1/me/buildings"] = Corps("\"buildings\":[{\"building\":\"b\",\"block_id\":1,\"district_id\":1,\"operational_type\":\"front_shop\"}]"),
            ["/v1/city/district/1/stash"] = Corps("\"safehouses\":[{\"safehouse_id\":\"a\",\"load_bucket\":\"LOW\"},{\"safehouse_id\":\"p\",\"load_bucket\":\"HIGH\"}]"),
            ["/v1/operational/laundering"] = Corps("\"nodes\":[]"),
            ["/v1/operational/laundering/inject/quote"] = DevisDe("10000"),
            ["/v1/operational/laundering/inject"] = Corps("\"node_id\":\"n\",\"injected_cents\":\"25000\""),
        };

        /// <summary>② (`Fiche`) ou ㊵ (`Filiere`), chargé par ses vraies lectures.</summary>
        private sealed class Facade
        {
            public BuildingCardController Fiche;
            public FiliereScreenController Filiere;
            public string Mot => Fiche != null ? "Blanchir" : "BLANCHIR";
            public Button Bouton => Fiche != null ? Fiche.GetComponentsInChildren<Button>(true).Last(b => b.name == "Action_blanchir")
                : GameObject.Find("FiliereRoot").transform.Find("Pied/BoutonBlanchir").GetComponent<Button>();
            public string Libelle => Bouton.GetComponentInChildren<TextMeshProUGUI>(true).text;
            public TextMeshProUGUI Ligne => Fiche != null ? Fiche.GetComponentsInChildren<TextMeshProUGUI>(true).Last(t => t.name == "ActionStatus")
                : GameObject.Find("FiliereRoot").transform.Find("Pied/ResultatBlanchir").GetComponent<TextMeshProUGUI>();
            public bool EnVol => Fiche != null ? Fiche.GesteEnVol : Filiere.EnvoiEnCours;
        }

        private static IEnumerator Jusqua(System.Func<bool> condition)
        {
            float fin = Time.realtimeSinceStartup + 20f;
            while (!condition() && Time.realtimeSinceStartup < fin) yield return null;
            Assert.IsTrue(condition(), "délai dépassé");
        }

        private IEnumerator Ouvrir(Facade f, bool fiche, string url)
        {
            if (fiche)
            {
                f.Fiche = MonterFiche(url);
                f.Fiche.SetToken("jeton");
                yield return f.Fiche.LoadBuilding("b");
            }
            else
            {
                AdresseDuBack.PoserPourTest(url);
                var hote = new GameObject("FiliereScreen", typeof(RectTransform)); montes.Add(hote);
                f.Filiere = hote.AddComponent<FiliereScreenController>();
                f.Filiere.SetToken("jeton");
                yield return Jusqua(() => f.Filiere.RenduTermine);
            }
            yield return null;   // les anciens boutons sont détruits en fin de trame
        }

        [Test]
        public void F1_LeLecteurDuDevis_EtSesDeuxTextes()
        {
            Assert.AreEqual("1250", CityProjectionsClient.LireLeDevis(DevisDe("1250")));
            foreach (string corps in new[] { Corps(""), DevisDe(""), "pas du json", "", null })
                Assert.IsNull(CityProjectionsClient.LireLeDevis(corps), corps);
            string douzeCinquante = "12,50" + Fine + "€";
            Assert.AreEqual("Blanchir · " + douzeCinquante, CityProjectionsClient.LibelleBlanchir("Blanchir", "1250"));
            Assert.AreEqual("Blanchir", CityProjectionsClient.LibelleBlanchir("Blanchir", null));
            Assert.AreEqual(douzeCinquante + " partent de la planque.", CityProjectionsClient.PhraseApresLeMontantParti("1250", null));
            Assert.AreEqual(douzeCinquante + " partent de la planque. Suite.", CityProjectionsClient.PhraseApresLeMontantParti("1250", "Suite."));
            Assert.AreEqual("Suite.", CityProjectionsClient.PhraseApresLeMontantParti(null, "Suite."));
            Assert.IsNull(CityProjectionsClient.PhraseApresLeMontantParti("", null));
        }

        [UnityTest]
        public IEnumerator F1b_StashEtDealers_UnCorpsIllisible_VautUneAbsence()
        {
            var projections = new CityProjectionsClient { BaseUrl = Servir(new Dictionary<string, string>
            {
                ["/v1/city/district/1/stash"] = "pas du json",
                ["/v1/operational/dealers"] = "pas du json",
            }) };
            int rendus = 0;
            yield return projections.Stash(1, "jeton", s => { Assert.IsNull(s); rendus++; }, _ => { });
            yield return projections.Dealers("jeton", d => { Assert.IsNull(d); rendus++; }, _ => { });
            Assert.AreEqual(2, rendus);
        }

        [UnityTest]
        public IEnumerator F2_LeBoutonPorteLeDevisDuCoupleQueLePostEnvoie()
        {
            LogAssert.ignoreFailingMessages = true;   // les routes hors sujet répondent 503
            foreach (bool fiche in new[] { true, false })
            {
                var f = new Facade();
                yield return Ouvrir(f, fiche, Servir(RoutesDeBlanchir()));
                Assert.AreEqual(f.Mot + " · " + Montant(100), f.Libelle);
                CollectionAssert.AreEqual(new[] { DemandeDeDevis + "front_shop_id=b&safehouse_id=p" }, Demandes(DemandeDeDevis));
                f.Bouton.onClick.Invoke();
                yield return Jusqua(() => !f.EnVol);
                StringAssert.Contains("\"front_shop_id\":\"b\"", corpsRecu);
                StringAssert.Contains("\"safehouse_id\":\"p\"", corpsRecu);
                Demonter();
                LogAssert.ignoreFailingMessages = true;
            }
        }

        [UnityTest]
        public IEnumerator F3_SansDevisLisible_LeMotSeul_BoutonActif()
        {
            LogAssert.ignoreFailingMessages = true;
            var cas = new[] { (409, Conflit), (404, ""), (503, ""), (200, "pas du json"), (200, DevisDe("10000")) };   // le dernier : témoin
            foreach (bool fiche in new[] { true, false })
                foreach (var c in cas)
                {
                    var f = new Facade();
                    yield return Ouvrir(f, fiche, Servir(RoutesDeBlanchir(), crochet: (d, rang) =>
                        d.StartsWith(DemandeDeDevis) ? c : ((int, string)?)null));
                    Assert.AreEqual(1, Demandes(DemandeDeDevis).Length, "le devis a été demandé");
                    bool temoin = c.Item1 == 200 && c.Item2 != "pas du json";
                    Assert.AreEqual(temoin ? f.Mot + " · " + Montant(100) : f.Mot, f.Libelle, $"{c.Item1} {c.Item2}");
                    Assert.IsTrue(f.Bouton.interactable);
                    Demonter();
                    LogAssert.ignoreFailingMessages = true;
                }
        }

        [UnityTest]
        public IEnumerator F4_ApresUnSucces_LeMontantDuPost_PuisLeSecondDevis()
        {
            LogAssert.ignoreFailingMessages = true;
            int relectures = 0;
            System.Action avant = RelectureDuPortefeuille.Abonne;
            RelectureDuPortefeuille.Abonne = () => relectures++;
            try
            {
                foreach (bool fiche in new[] { true, false })
                {
                    var f = new Facade();
                    yield return Ouvrir(f, fiche, Servir(RoutesDeBlanchir(), crochet: (d, rang) =>
                        d.StartsWith(DemandeDeDevis) && rang == 2 ? (200, DevisDe("70000")) : ((int, string)?)null));
                    f.Bouton.onClick.Invoke();
                    yield return Jusqua(() => !f.EnVol);
                    yield return null;
                    string parti = Montant(250) + " partent de la planque.";
                    Assert.AreEqual(fiche ? parti : parti + " " + DansLaFiliere, f.Ligne.text);
                    Assert.AreEqual(f.Mot + " · " + Montant(700), f.Libelle, "le devis est relu");
                    if (fiche)
                    {
                        Canvas.ForceUpdateCanvases(); f.Ligne.ForceMeshUpdate();
                        Assert.IsFalse(f.Ligne.isTextTruncated, "la phrase tient sur la ligne d'action");
                    }
                    Demonter();
                    LogAssert.ignoreFailingMessages = true;
                }

                Dictionary<string, string> ancien = RoutesDeBlanchir();   // un POST sans `injected_cents`
                ancien["/v1/operational/laundering/inject"] = Corps("\"node_id\":\"n\"");
                var vieux = new Facade();
                yield return Ouvrir(vieux, true, Servir(ancien));
                vieux.Bouton.onClick.Invoke();
                yield return Jusqua(() => !vieux.EnVol);
                Assert.AreEqual("Argent injecté", vieux.Ligne.text);
                Assert.AreEqual(0, relectures, "l'inject ne touche pas le portefeuille");
            }
            finally { RelectureDuPortefeuille.Abonne = avant; }
        }

        [UnityTest]
        public IEnumerator F5_LeMontantTombeAuDepart_EtNeRevientPasApresUnRefus()
        {
            LogAssert.ignoreFailingMessages = true;
            foreach (bool fiche in new[] { true, false })
            {
                System.Threading.ManualResetEventSlim duPost = Vanne(), duDevis = Vanne();
                var f = new Facade();
                yield return Ouvrir(f, fiche, Servir(RoutesDeBlanchir(), crochet: (d, rang) =>
                {
                    bool post = d == DemandeDInject;
                    if (!post && !(d.StartsWith(DemandeDeDevis) && rang == 2)) return null;
                    (post ? duPost : duDevis).Wait(15000);
                    return (409, Conflit);
                }));
                Assert.AreEqual(f.Mot + " · " + Montant(100), f.Libelle, "témoin : le montant y était");
                f.Bouton.onClick.Invoke();
                yield return Jusqua(() => Demandes(DemandeDInject).Length == 1);
                Assert.AreEqual(f.Mot, f.Libelle, "POST en vol : le mot seul");
                duPost.Set();
                yield return Jusqua(() => Demandes(DemandeDeDevis).Length == 2);
                f.Bouton.onClick.Invoke();   // second toucher, la relecture du devis encore retenue
                if (fiche) for (int i = 0; i < 30; i++) yield return null;   // ② ne compte pas ses tentatives : on laisse un POST arriver
                else Assert.AreEqual(1, f.Filiere.BlanchimentsTentes, "㊵ : refusé au toucher");
                Assert.AreEqual(1, Demandes(DemandeDInject).Length, "un seul envoi");
                duDevis.Set();
                yield return Jusqua(() => !f.EnVol);
                yield return null;
                Assert.AreEqual(1, Demandes(DemandeDInject).Length, "toujours un seul, geste fini");
                Assert.AreEqual(fiche ? "Impossible d'injecter." : "Il manque de l’argent ou de la place.", f.Ligne.text);
                Assert.AreEqual(f.Mot, f.Libelle);
                Assert.IsTrue(f.Bouton.interactable);
                Demonter();
                LogAssert.ignoreFailingMessages = true;
            }
        }

        [UnityTest]
        public IEnumerator F5b_UnRefusPuisUnDevisLisible_SonMontantRevientSurLeBouton()
        {
            LogAssert.ignoreFailingMessages = true;
            foreach (bool fiche in new[] { true, false })
            {
                var f = new Facade();
                yield return Ouvrir(f, fiche, Servir(RoutesDeBlanchir(), crochet: (d, rang) =>
                {
                    if (d == DemandeDInject) return (409, Conflit);
                    return d.StartsWith(DemandeDeDevis) && rang == 2 ? (200, DevisDe("70000")) : ((int, string)?)null;
                }));
                f.Bouton.onClick.Invoke();
                yield return Jusqua(() => !f.EnVol);
                yield return null;
                Assert.AreEqual(f.Mot + " · " + Montant(700), f.Libelle, "le devis relu après le refus est repeint");
                Assert.AreEqual(fiche ? "Impossible d'injecter." : "Il manque de l’argent ou de la place.", f.Ligne.text, "la phrase du refus reste");
                Demonter();
                LogAssert.ignoreFailingMessages = true;
            }
        }

        [UnityTest]
        public IEnumerator F5c_LeMontantNeSAfficheQueSurSonCouple()
        {
            LogAssert.ignoreFailingMessages = true;
            var f = new Facade();
            yield return Ouvrir(f, true, Servir(RoutesDeBlanchir()));
            string avec = f.Mot + " · " + Montant(100);
            IEnumerator Redessiner(string facade) { f.Fiche.BuildingId = facade; f.Fiche.RendrePourTest(f.Fiche.CurrentCard); yield return null; }

            yield return Redessiner("autre");
            Assert.AreEqual(f.Mot, f.Libelle, "autre façade : pas de montant");
            yield return Redessiner("b");
            Assert.AreEqual(avec, f.Libelle, "témoin : son couple, son montant");
            typeof(BuildingCardController).GetProperty(nameof(BuildingCardController.PlanqueDuQuartier))
                .SetValue(f.Fiche, new SafehouseDto { safehouse_id = "q", load_bucket = "HIGH" });
            yield return Redessiner("b");
            Assert.AreEqual(f.Mot, f.Libelle, "autre planque : pas de montant");
        }

        /// <summary>Le devis de « b » est retenu, « b2 » s'ouvre et se chiffre, puis la réponse de « b » arrive : elle est jetée.</summary>
        [UnityTest]
        public IEnumerator F5d_UnDevisTardif_DUneAutreFiche_EstJete()
        {
            LogAssert.ignoreFailingMessages = true;
            Dictionary<string, string> routes = RoutesDeBlanchir();
            routes["/v1/operational/building/b2"] = routes["/v1/operational/building/b"].Replace("\"building\":\"b\"", "\"building\":\"b2\"");
            routes["/v1/me/buildings"] = Corps("\"buildings\":[{\"building\":\"b\",\"block_id\":1,\"district_id\":1,\"operational_type\":\"front_shop\"},"
                + "{\"building\":\"b2\",\"block_id\":2,\"district_id\":1,\"operational_type\":\"front_shop\"}]");
            System.Threading.ManualResetEventSlim deB = Vanne();
            var f = new Facade { Fiche = MonterFiche(Servir(routes, crochet: (d, rang) =>
            {
                if (d.StartsWith(DemandeDeDevis + "front_shop_id=b2&")) return (200, DevisDe("70000"));
                if (d.StartsWith(DemandeDeDevis)) deB.Wait(8000);   // sous le délai du client (10 s)
                return null;
            })) };
            f.Fiche.SetToken("jeton");
            f.Fiche.StartCoroutine(f.Fiche.LoadBuilding("b"));
            yield return Jusqua(() => Demandes(DemandeDeDevis).Length == 1);
            yield return f.Fiche.LoadBuilding("b2");
            yield return null;
            string deB2 = f.Mot + " · " + Montant(700);
            Assert.AreEqual(deB2, f.Libelle, "témoin : b2 est chiffrée");
            Button avant = f.Bouton;
            deB.Set();
            yield return Jusqua(() => f.Bouton != avant);   // le chargement de « b » reprend et redessine la fiche courante
            yield return null;
            Assert.AreEqual(deB2, f.Libelle);
        }

        // ───────────────────────────── BLANCHIR, lot B : la fiche de district ① ─────────────────────────────
        // Contrôles positifs à jouer quand Unity sera ouvert (NON joués) : retirer la ligne, voir rougir, remettre.
        //   F6 `LancerLaLectureDuDevis(chercher: true)` dans `OuvrirFiche` · F7 les `numero != ficheNumero` et le test des drapeaux de
        //   `LancerLaLectureDuDevis` · F8 la recherche de `LireLeDevisDeLaFiche` sans montant · F9 le prédicat d'arrêt de la recherche
        //   · F10 `FinDuGeste` dans `CollecterDepuisFiche` (lui seul : `DebutDuGeste` y est une ceinture, l'ouverture du point de vente a déjà
        //   augmenté le numéro et effacé le montant) · F12 `PhraseApresLeMontantParti` · M3 `listeIllisible`.
        //   F7c `FicheBuildingId` à la place de `frontShopId` au POST · F7d le `numero != ficheNumero` qui suit le devis sur la planque connue
        //   · F10b la remise de « vide » à faux dans `FinDuGeste` · F12b la relecture limitée au succès.

        private DistrictInteriorScreenController quartier;

        private const string PosteDeCollecte = "POST /v1/operational/dealer/v/collect";
        private const string StashDuQuartier = "GET /v1/city/district/1/stash";

        private static string Planques(string id, string charge) =>
            Corps("\"safehouses\":[{\"safehouse_id\":\"" + id + "\",\"load_bucket\":\"" + charge + "\"}]");

        private static string Batiment(string id, string type) =>
            "{\"building\":\"" + id + "\",\"block_id\":0,\"operational_type\":\"" + type + "\",\"conversion_band\":\"OPERATIONAL\",\"shell_state\":\"STANDING\","
            + "\"condition_band\":\"SOUND\",\"revenue_band\":\"IDLE\",\"revenue_chain\":\"UNWIRED\",\"activity_band\":\"IDLE\",\"harvest_band\":\"AVAILABLE\","
            + "\"lapse_phase_bucket\":\"WITHIN_WINDOW\",\"maintenance_in_progress\":false,\"lieutenant_ids\":[]}";

        /// <summary>Deux façades (« a », « g »), un labo (« l »), un point de vente (« d ») ; la planque « x » au quartier affiché, trois quartiers.
        /// Le devis (100 €) diffère du montant du POST (250 €).</summary>
        private static Dictionary<string, string> RoutesDuQuartier() => new Dictionary<string, string>
        {
            ["/v1/city/district/1/interior"] = Corps("\"district\":\"district-1\",\"district_id\":1,\"profile\":\"lattice\",\"name_canonical\":\"Test\","
                + "\"bank_side\":\"north\",\"grid\":{\"width\":1,\"height\":1},\"day_phase\":\"NIGHT\",\"blocks\":[{\"block_id\":0,\"x\":0,\"y\":0}],"
                + "\"buildings\":[" + Batiment("a", "front_shop") + "," + Batiment("g", "front_shop") + "," + Batiment("l", "lab") + ","
                + Batiment("d", "dealer_spot_front") + "]"),
            ["/v1/world/districts"] = Corps("\"districts\":[{\"id\":1},{\"id\":2},{\"id\":3}]"),
            ["/v1/city/district/1/stash"] = Planques("x", "HIGH"),
            ["/v1/operational/dealers"] = Corps("\"dealers\":[{\"dealer\":\"v\",\"dealer_spot_id\":\"d\"}]"),
            ["/v1/operational/dealer/v/collect"] = Corps("\"safehouse_id\":\"x\""),
            ["/v1/operational/laundering/inject/quote"] = DevisDe("10000"),
            ["/v1/operational/laundering/inject"] = Corps("\"node_id\":\"n\",\"injected_cents\":\"25000\""),
        };

        private IEnumerator OuvrirLeQuartier(string url)
        {
            LogAssert.ignoreFailingMessages = true;   // chaleur, mots et quartiers voisins répondent 503
            AdresseDuBack.PoserPourTest(url);
            var hote = new GameObject("Quartier", typeof(RectTransform)); montes.Add(hote);
            quartier = hote.AddComponent<DistrictInteriorScreenController>();
            yield return quartier.SetSession("jeton", 1);
            Assert.IsTrue(quartier.LastFetchSucceeded, "précondition : l'intérieur est lu");
            quartier.Render(quartier.LastFetch);
        }

        private void Ouvrir(string batiment) => quartier.OuvrirFiche(quartier.LastFetch.buildings.Single(b => b.building == batiment));

        private Button BoutonDeFiche(string nom) => quartier.ScreenRoot.GetComponentsInChildren<Button>(true).Last(b => b.name == nom);
        private TextMeshProUGUI MotDeBlanchir => BoutonDeFiche("Btn_BLANCHIR").GetComponentInChildren<TextMeshProUGUI>(true);
        private TextMeshProUGUI Sortie => quartier.ScreenRoot.GetComponentsInChildren<TextMeshProUGUI>(true).Last(t => t.name == "Sortie");
        private void Blanchir() => BoutonDeFiche("Btn_BLANCHIR").onClick.Invoke();
        private void Collecter() => BoutonDeFiche("Btn_COLLECTER").onClick.Invoke();
        private int DevisDemandes(string facade) => Demandes(DemandeDeDevis + "front_shop_id=" + facade + "&").Length;
        private static string Chiffre(long euros) => "BLANCHIR\n" + Montant(euros);

        /// <summary>Le temps qu'une réponse libérée arrive et soit traitée, ou qu'une demande en trop parte.</summary>
        private static IEnumerator Laisser()
        {
            float fin = Time.realtimeSinceStartup + 1f;
            while (Time.realtimeSinceStartup < fin) yield return null;
        }

        [UnityTest]
        public IEnumerator F6_LeMontantArriveALOuverture_SansToucher()
        {
            yield return OuvrirLeQuartier(Servir(RoutesDuQuartier()));
            Ouvrir("l");
            yield return Laisser();
            Assert.AreEqual(0, Demandes(DemandeDeDevis).Length, "un labo ne demande aucun devis");
            Assert.AreEqual("BLANCHIR", MotDeBlanchir.text);
            Ouvrir("a");
            yield return Jusqua(() => MotDeBlanchir.text == Chiffre(100));
            Assert.AreEqual(1, DevisDemandes("a"), "témoin : la façade, elle, en demande un");
            Assert.AreEqual(0, Demandes(DemandeDInject).Length, "aucun toucher");
        }

        [UnityTest]
        public IEnumerator F7_UnDevisEnRetard_NeChangeRien()
        {
            foreach (bool rouverte in new[] { false, true })
            {
                System.Threading.ManualResetEventSlim retenu = Vanne();
                yield return OuvrirLeQuartier(Servir(RoutesDuQuartier(), crochet: (d, rang) =>
                {
                    bool deA = d.StartsWith(DemandeDeDevis + "front_shop_id=a&");
                    if (deA && rang == 1) { retenu.Wait(8000); return null; }
                    return d.StartsWith(DemandeDeDevis) ? (200, DevisDe("70000")) : ((int, string)?)null;
                }));
                Ouvrir("a");
                yield return Jusqua(() => DevisDemandes("a") == 1);
                if (rouverte) { quartier.FermerFiche(); Ouvrir("a"); }
                else Ouvrir("g");
                yield return Jusqua(() => MotDeBlanchir.text == Chiffre(700));
                retenu.Set();
                yield return Laisser();
                Assert.AreEqual(Chiffre(700), MotDeBlanchir.text, rouverte ? "fermée puis rouverte" : "B garde son montant");
                Demonter();
            }
        }

        [UnityTest]
        public IEnumerator F7b_UnBlanchimentEnVol_NEcritNiNeLitSurUnAutreBatiment()
        {
            foreach (string autre in new[] { "l", "g" })
            {
                System.Threading.ManualResetEventSlim duPost = Vanne();
                yield return OuvrirLeQuartier(Servir(RoutesDuQuartier(), crochet: (d, rang) =>
                {
                    if (d == DemandeDInject) duPost.Wait(8000);
                    return d.StartsWith(DemandeDeDevis + "front_shop_id=g&") ? (200, DevisDe("70000")) : ((int, string)?)null;
                }));
                Ouvrir("a");
                yield return Jusqua(() => MotDeBlanchir.text == Chiffre(100));
                Blanchir();
                Assert.AreEqual("BLANCHIR", MotDeBlanchir.text, "le montant tombe au départ du geste");
                yield return Jusqua(() => Demandes(DemandeDInject).Length == 1);
                Ouvrir(autre);
                yield return Laisser();
                Assert.AreEqual("BLANCHIR", MotDeBlanchir.text);
                Assert.AreEqual(0, DevisDemandes("g"), "aucune lecture pendant qu'un geste vole");
                duPost.Set();
                yield return Jusqua(() => quartier.FicheBlanchimentReussites == 1);
                yield return Laisser();
                Assert.IsEmpty(Sortie.text, "la phrase de « a » ne s'écrit pas sur « " + autre + " »");
                if (autre == "g")
                {
                    yield return Jusqua(() => MotDeBlanchir.text == Chiffre(700));
                    Assert.AreEqual(1, DevisDemandes("g"));
                }
                Demonter();
            }
        }

        /// <summary>La fiche change pendant la recherche du geste : le POST porte la façade touchée.</summary>
        [UnityTest]
        public IEnumerator F7c_LaFacadeDuPost_EstCelleDuToucher()
        {
            System.Threading.ManualResetEventSlim duStock = Vanne();
            yield return OuvrirLeQuartier(Servir(RoutesDuQuartier(), crochet: (d, rang) =>
            {
                if (d == StashDuQuartier) duStock.Wait(8000);   // à TOUS les rangs : l'ouverture en demande déjà un
                return null;
            }));
            Ouvrir("a");
            Blanchir();
            yield return Jusqua(() => Demandes(StashDuQuartier).Length == 2);
            Ouvrir("g");
            duStock.Set();
            yield return Jusqua(() => quartier.FicheBlanchimentReussites == 1);
            StringAssert.Contains("\"front_shop_id\":\"a\"", corpsRecu);
            StringAssert.Contains("\"safehouse_id\":\"x\"", corpsRecu);
        }

        [UnityTest]
        public IEnumerator F7d_UnDevisEnRetard_SurUnePlanqueDejaConnue_NeChangeRien()
        {
            System.Threading.ManualResetEventSlim retenu = Vanne();
            yield return OuvrirLeQuartier(Servir(RoutesDuQuartier(), crochet: (d, rang) =>
            {
                if (d.StartsWith(DemandeDeDevis + "front_shop_id=a&") && rang == 2) retenu.Wait(8000);
                return d.StartsWith(DemandeDeDevis + "front_shop_id=g&") ? (200, DevisDe("70000")) : ((int, string)?)null;
            }));
            Ouvrir("a");
            yield return Jusqua(() => MotDeBlanchir.text == Chiffre(100));   // la planque est connue
            Ouvrir("a");
            yield return Jusqua(() => DevisDemandes("a") == 2);
            Ouvrir("g");
            yield return Jusqua(() => MotDeBlanchir.text == Chiffre(700));
            retenu.Set();
            yield return Laisser();
            Assert.AreEqual(Chiffre(700), MotDeBlanchir.text);
        }

        [UnityTest]
        public IEnumerator F8_PlanqueVidePuisRemplie_LeMontantEtLePost()
        {
            yield return OuvrirLeQuartier(Servir(RoutesDuQuartier(), crochet: (d, rang) =>
            {
                if (d == StashDuQuartier && rang == 1) return (200, Planques("x", "EMPTY"));
                return d.StartsWith(DemandeDeDevis) && rang == 1 ? (409, Conflit) : ((int, string)?)null;
            }));
            Ouvrir("a");
            yield return Jusqua(() => quartier.FichePlanqueVide);
            Assert.AreEqual("BLANCHIR", MotDeBlanchir.text);
            Assert.AreEqual(0, Demandes(DemandeDeDevis).Length, "planque vide : aucun devis");
            Assert.AreEqual(1, Demandes("GET /v1/city/district/3/stash").Length, "témoin : tout vide, les trois quartiers sont lus");
            Ouvrir("a");
            yield return Jusqua(() => MotDeBlanchir.text == Chiffre(100));
            Assert.AreEqual(2, Demandes(DemandeDeDevis).Length, "sans montant sur la planque connue, puis après la recherche");
            Assert.IsFalse(quartier.FichePlanqueVide, "un montant ne côtoie jamais « vide »");
            Blanchir();
            yield return Jusqua(() => quartier.FicheBlanchimentReussites == 1);
            Assert.AreEqual(1, Demandes(DemandeDInject).Length, "le toucher envoie le POST");
        }

        [UnityTest]
        public IEnumerator F8b_LeMontantEtLaPhrase_TiennentDansLeursCadres()
        {
            foreach (bool anglais in new[] { false, true })
            {
                // les valeurs SERVIES au cumul back b5811246 (`string_table.ts`)
                if (anglais) I18nCatalog.ChargerPourTest("en", new Dictionary<string, string>
                {
                    { "building.action.blanchir", "Launder" },
                    { "blanchiment.etat.dans_la_filiere", "The money is in the pipeline, not in your account." },
                    { "filiere.geste.montant_part_de_la_planque", "{montant} leaves the safehouse." },
                });
                Dictionary<string, string> routes = RoutesDuQuartier();
                routes["/v1/operational/laundering/inject/quote"] = DevisDe("1000000");
                routes["/v1/operational/laundering/inject"] = Corps("\"node_id\":\"n\",\"injected_cents\":\"999900\"");
                yield return OuvrirLeQuartier(Servir(routes));
                Ouvrir("l");
                var bouton = (RectTransform)BoutonDeFiche("Btn_BLANCHIR").transform;
                var ligne = Sortie.rectTransform;
                (Vector2, Vector2, Vector2, Vector2) Cadres() => (bouton.anchoredPosition, bouton.sizeDelta, ligne.anchoredPosition, ligne.sizeDelta);
                var avant = Cadres();
                string attendu = (anglais ? "LAUNDER" : "BLANCHIR") + "\n" + Argent.AuCentime("1000000");
                Ouvrir("a");
                yield return Jusqua(() => MotDeBlanchir.text == attendu);
                void Tient(TextMeshProUGUI t, int lignes)
                {
                    Canvas.ForceUpdateCanvases(); t.ForceMeshUpdate();
                    Assert.AreEqual(lignes, t.textInfo.lineCount, "lignes de « " + t.text + " »");
                    Assert.IsFalse(t.isTextTruncated, t.text);
                    Assert.LessOrEqual(t.textBounds.size.x, t.rectTransform.rect.width + 0.5f, "largeur de « " + t.text + " »");
                    Assert.LessOrEqual(t.textBounds.size.y, t.rectTransform.rect.height + 0.5f, "hauteur de « " + t.text + " »");
                }
                Tient(MotDeBlanchir, 2);
                Blanchir();
                yield return Jusqua(() => quartier.FicheBlanchimentReussites == 1);
                StringAssert.Contains(Argent.AuCentime("999900"), Sortie.text);
                Tient(Sortie, 1);
                Assert.AreEqual(avant, Cadres(), "les deux cadres ne bougent pas");
                Demonter();
            }
        }

        /// <summary>La recherche d'ouverture, retenue au 2ᵉ quartier, répond après un COLLECTER et un devis neuf : elle est jetée.</summary>
        [UnityTest]
        public IEnumerator F9_UneRechercheEnRetard_NeRemplaceNiLaPlanqueNiLeMontant()
        {
            foreach (string charge in new[] { "HIGH", "EMPTY" })
            {
                System.Threading.ManualResetEventSlim duQuartier2 = Vanne();
                yield return OuvrirLeQuartier(Servir(RoutesDuQuartier(), crochet: (d, rang) =>
                {
                    if (d == StashDuQuartier && rang > 1) return (200, Planques("x", "EMPTY"));
                    if (d == "GET /v1/city/district/2/stash") { duQuartier2.Wait(8000); return (200, Planques("y", charge)); }
                    return d.StartsWith(DemandeDeDevis) && rang == 1 ? (409, Conflit) : ((int, string)?)null;
                }));
                Ouvrir("d");
                Collecter();   // « x » connue
                yield return Jusqua(() => quartier.FicheCollecteReussites == 1);
                Ouvrir("a");   // devis 409, « x » vide, recherche retenue
                yield return Jusqua(() => Demandes("GET /v1/city/district/2/stash").Length == 1);
                Ouvrir("d");
                Collecter();   // remplit « x »
                yield return Jusqua(() => quartier.FicheCollecteReussites == 2);
                Ouvrir("a");
                yield return Jusqua(() => MotDeBlanchir.text == Chiffre(100));
                duQuartier2.Set();
                yield return Laisser();
                Assert.AreEqual(Chiffre(100), MotDeBlanchir.text, charge);
                Assert.IsFalse(quartier.FichePlanqueVide, charge);
                Assert.AreEqual(0, Demandes("GET /v1/city/district/3/stash").Length, "le 3ᵉ quartier n'est jamais demandé");
                Blanchir();
                yield return Jusqua(() => quartier.FicheBlanchimentReussites == 1);
                StringAssert.Contains("\"safehouse_id\":\"x\"", corpsRecu);
                Demonter();
            }
        }

        [UnityTest]
        public IEnumerator F10_CollecterPendantQuUneFacadeEstOuverte()
        {
            foreach (string charge in new[] { "HIGH", "EMPTY" })
            {
                System.Threading.ManualResetEventSlim duDepot = Vanne();
                yield return OuvrirLeQuartier(Servir(RoutesDuQuartier(), crochet: (d, rang) =>
                {
                    if (d == PosteDeCollecte) duDepot.Wait(8000);
                    return d == StashDuQuartier ? (200, Planques("x", charge)) : ((int, string)?)null;
                }));
                Ouvrir("d");
                Collecter();
                yield return Jusqua(() => Demandes(PosteDeCollecte).Length == 1);
                Ouvrir("a");
                yield return Laisser();
                Assert.AreEqual("BLANCHIR", MotDeBlanchir.text, charge);
                Assert.AreEqual(0, Demandes(DemandeDeDevis).Length, "aucun devis pendant le dépôt");
                duDepot.Set();
                yield return Jusqua(() => MotDeBlanchir.text == Chiffre(100));
                Assert.AreEqual(1, DevisDemandes("a"), "le devis est lu après le dépôt");
                Assert.IsEmpty(Sortie.text, "la phrase de la collecte ne s'écrit pas sur la façade");
                Blanchir();
                yield return Jusqua(() => quartier.FicheBlanchimentReussites == 1);
                Assert.AreEqual(1, Demandes(DemandeDInject).Length, "le toucher envoie le POST");
                Demonter();
            }
        }

        /// <summary>Le dépôt remplit la planque vue vide, puis le devis échoue : « vide » ne doit plus être retenu.</summary>
        [UnityTest]
        public IEnumerator F10b_ApresUnDepot_SansDevis_LeToucherEnvoieLePost()
        {
            yield return OuvrirLeQuartier(Servir(RoutesDuQuartier(), crochet: (d, rang) =>
            {
                if (d == StashDuQuartier) return (200, Planques("x", "EMPTY"));
                return d.StartsWith(DemandeDeDevis) ? (409, Conflit) : ((int, string)?)null;
            }));
            Ouvrir("d");
            Collecter();
            Ouvrir("a");
            yield return Jusqua(() => quartier.FicheCollecteReussites == 1 && DevisDemandes("a") == 1);
            yield return Laisser();
            Assert.AreEqual("BLANCHIR", MotDeBlanchir.text);
            Blanchir();
            yield return Jusqua(() => quartier.FicheBlanchimentReussites == 1);
            Assert.AreEqual(1, Demandes(DemandeDInject).Length);
        }

        [Test]
        public void F11_UnSeulEcrivain_DeLaPlanque_DuVide_DuMontant_DuMot()
        {
            string source = LitterauxNommesPlayModeTests.SansCommentaires(System.IO.File.ReadAllText(System.IO.Path.Combine(
                Application.dataPath, "Scripts", "CityMap", "DistrictInteriorScreenController.cs")));
            int debut = source.IndexOf("void RetenirLaPlanque(", System.StringComparison.Ordinal);
            Assert.GreaterOrEqual(debut, 0, "le point unique existe");
            int fin = source.IndexOf('{', debut), ouvertes = 0;
            do { if (source[fin] == '{') ouvertes++; else if (source[fin] == '}') ouvertes--; fin++; } while (ouvertes > 0);
            string point = source.Substring(debut, fin - debut), ailleurs = source.Remove(debut, fin - debut);

            const string affecte = @"\s*(\?\?|\+)?=(?![=>])";
            var motifs = new (string motif, string fautive)[]
            {
                (@"\bFicheSafehouseId" + affecte, "FicheSafehouseId = null;"),
                (@"\bFichePlanqueVide" + affecte, "FichePlanqueVide = true;"),
                (@"\bficheDevisCents" + affecte, "ficheDevisCents = \"1\";"),
                (@"\b(ficheBlanchirLibelle|ficheBoutonBlanchir\b[^;\n]*)\.text" + affecte, "ficheBlanchirLibelle.text = \"BLANCHIR\";"),
            };
            foreach (var m in motifs)
            {
                var regle = new System.Text.RegularExpressions.Regex(m.motif);
                Assert.IsTrue(regle.IsMatch(point), "anti-vacuité, dans le point unique : " + m.motif);
                Assert.IsFalse(regle.IsMatch(ailleurs), "un second écrivain : " + m.motif);
                Assert.IsTrue(regle.IsMatch(ailleurs + "\n" + m.fautive), "contrôle positif : " + m.fautive);
            }
            StringAssert.DoesNotContain("planqueVideVue", source);
        }

        [UnityTest]
        public IEnumerator F12_ApresLeGeste_LeMontantDuPost_PuisLaFiliere()
        {
            foreach (bool servi in new[] { true, false })
            {
                Dictionary<string, string> routes = RoutesDuQuartier();
                if (!servi) routes["/v1/operational/laundering/inject"] = Corps("\"node_id\":\"n\"");
                yield return OuvrirLeQuartier(Servir(routes));
                Ouvrir("a");
                yield return Jusqua(() => MotDeBlanchir.text == Chiffre(100));
                Blanchir();
                yield return Jusqua(() => quartier.FicheBlanchimentReussites == 1);
                Assert.AreEqual(servi ? Montant(250) + " partent de la planque. " + DansLaFiliere : DansLaFiliere, Sortie.text);
                yield return Jusqua(() => MotDeBlanchir.text == Chiffre(100));   // le devis est relu
                Assert.AreEqual(2, DevisDemandes("a"));
                Demonter();
            }
        }

        [UnityTest]
        public IEnumerator F12b_UnPostRefuse_LaPhraseReste_EtLeDevisEstRelu()
        {
            yield return OuvrirLeQuartier(Servir(RoutesDuQuartier(), crochet: (d, rang) =>
            {
                if (d == DemandeDInject) return (409, Conflit);
                return d.StartsWith(DemandeDeDevis) && rang == 2 ? (200, DevisDe("70000")) : ((int, string)?)null;
            }));
            Ouvrir("a");
            yield return Jusqua(() => MotDeBlanchir.text == Chiffre(100));
            Blanchir();
            yield return Jusqua(() => MotDeBlanchir.text == Chiffre(700));
            Assert.AreEqual("Blanchiment refusé. Il manque de l’argent ou de la place.", Sortie.text);
        }

        /// <summary>Un 2xx illisible sur la liste des dealers n'est pas « personne ne tient ce point de vente ».</summary>
        [UnityTest]
        public IEnumerator M3_UneListeIllisible_NEstPasUneListeSansDealer()
        {
            const string rien = "Rien à ramasser\u00A0: personne ne tient ce point de vente.";
            var cas = new[]
            {
                ("pas du json", "Collecte refusée. La réponse est illisible."),
                (Corps("\"dealers\":[]"), rien),
                (Corps("\"dealers\":[{\"dealer\":\"w\",\"dealer_spot_id\":\"ailleurs\"}]"), rien),
            };
            foreach (var c in cas)
            {
                Dictionary<string, string> routes = RoutesDuQuartier();
                routes["/v1/operational/dealers"] = c.Item1;
                yield return OuvrirLeQuartier(Servir(routes));
                Ouvrir("d");
                Collecter();
                yield return Jusqua(() => Demandes("GET /v1/operational/dealers").Length == 1 && Sortie.text.EndsWith("."));
                Assert.AreEqual(c.Item2, Sortie.text, c.Item1);
                Assert.AreEqual(0, Demandes(PosteDeCollecte).Length);
                Demonter();
            }
        }
    }
}
