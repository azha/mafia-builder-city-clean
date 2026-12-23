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

        /// <summary>Un « back » local : route exacte ⇒ corps, le reste ⇒ 503. Rend son adresse.</summary>
        private string Servir(Dictionary<string, string> routes, string routeLente = null)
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
                    bool connue = routes.TryGetValue(ctx.Request.Url.AbsolutePath, out string corps);
                    byte[] octets = System.Text.Encoding.UTF8.GetBytes(connue ? corps : "");
                    ctx.Response.StatusCode = connue ? 200 : 503;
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
        private string ServirDeuxQuartiers() => Servir(new Dictionary<string, string>
        {
            ["/v1/me/buildings"] = Corps("\"buildings\":[{\"building\":\"b\",\"block_id\":1,\"district_id\":1,\"operational_type\":\"lab\"}]"),
            ["/v1/world/districts"] = Corps("\"districts\":[{\"id\":1,\"profile\":\"lattice\",\"openable_types\":[\"lab\"]},{\"id\":2,\"profile\":\"stack\",\"openable_types\":[\"distribution_hub\"]}]"),
            ["/v1/city/district/1/interior"] = Interieur(1, "110000", "120000"),
            ["/v1/city/district/2/interior"] = Interieur(2, "210000", "220000"),
            ["/v1/operational/dealers"] = Corps("\"dealers\":[]"),
        });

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
            AdresseDuBack.PoserPourTest(ServirDeuxQuartiers());
            var hote = new GameObject("DistributionScreen", typeof(RectTransform)); montes.Add(hote);
            var ecran = hote.AddComponent<DistributionScreenController>();
            ecran.SetToken("jeton");
            float fin = Time.realtimeSinceStartup + 20f;
            while (ecran.PrixDuRelaisCents == null && Time.realtimeSinceStartup < fin) yield return null;
            Assert.AreEqual((2, "210000"), (ecran.QuartierDAchatDeRelais, ecran.PrixDuRelaisCents));
            while (!ecran.ProposeAchatTermine && Time.realtimeSinceStartup < fin) yield return null;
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
            string note = ForensicScreenController.NoteDesPistes(D(",\"declared_cut_cents\":\"1000000\""));
            StringAssert.EndsWith("\nVos comptables ont touché " + DixMille + " depuis le début.", note);
            string nue = ForensicScreenController.NoteDesPistes(null);
            Assert.IsNotEmpty(nue);
            Assert.AreEqual(nue, ForensicScreenController.NoteDesPistes(D("")), "clé absente : la note d'avant");
            Assert.AreEqual(nue, ForensicScreenController.NoteDesPistes(D(",\"declared_cut_cents\":\"0\"")), "rien versé : rien à dire");
            Assert.AreEqual(nue, ForensicScreenController.NoteDesPistes(D(",\"declared_cut_cents\":\"40\"")), "quelques centimes : jamais « 0 € »");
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

        /// <summary>Un montant dans une fonte sans ses glyphes serait un carré : les deux fontes qui l'écrivent le savent dessiner.</summary>
        [Test]
        public void P12_LesFontesDessinentLeMontant()
        {
            foreach (TMP_FontAsset f in new[] { DesignTokens.Current.hudSerifFont, DesignTokens.Current.primaryFont })
                foreach (char c in DixMille + "·$,")
                    Assert.IsTrue(f.HasCharacter(c, searchFallbacks: true, tryAddCharacter: true), $"{f.name} : U+{(int)c:X4}");
        }
    }
}
