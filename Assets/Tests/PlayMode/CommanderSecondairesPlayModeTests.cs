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
using Geste = MafiaCleanCity.Operational.BuildingCardController.GesteDuPupitre;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.CityMap.Tests
{
    // Palier-équipement C1 (design `2026-12-24-palier-equipement.md` @a6615265, §4.1 et §4.2), sans back :
    //   S1  la table §4.1 : étape 1 (le feu et les caisses), étape 2 (cause, étagère, délégation, montée), chaque axe avec ""
    //   S2  les lignes de secondaires suivent `secondary_precursors_need` et la montée, jamais `cook_blocker`
    //   S3  une ligne : assez, en route, sans prix ; délégué : aucune, et la réplique seulement si un acheteur est servi
    //   S4  le toucher : le bon précurseur part, un seul POST au double appui
    [Category("FicheBatiment")]
    public class CommanderSecondairesPlayModeTests
    {
        private const string Arret = "Le labo est à l’arrêt\u00A0: on améliore l’équipement.";
        private const string IlManqueAvantDeRallumer = "Il manque un ingrédient avant de rallumer.";
        private const string SansPrix = "Le prix n’est pas arrivé. Pas de commande sans prix.";

        private readonly List<GameObject> montes = new List<GameObject>();

        [SetUp] public void SansCatalogue() => I18nCatalog.Oublier();

        [TearDown]
        public void TearDown()
        {
            LogAssert.ignoreFailingMessages = false;
            foreach (GameObject g in montes) if (g != null) Object.DestroyImmediate(g);
            montes.Clear();
            ecouteur?.Close();
            ecouteur = null;
            I18nCatalog.Oublier();
        }

        private static SecondaryPrecursorDto Secondaire(string type, string prix = "15000000", bool enRoute = false, bool assez = false) =>
            new SecondaryPrecursorDto { precursor_type = type, order_cost_cents_for_ten_units = prix, has_pending_order = enRoute, enough_for_batch = assez };

        private static SecondaryPrecursorDto[] LesDeuxManquent() => new[] { Secondaire("THALMITE"), Secondaire("GARNET_SALT") };

        private BuildingCardController Fiche()
        {
            var host = new GameObject("FicheHost", typeof(RectTransform), typeof(Canvas));
            montes.Add(host);
            var fiche = host.AddComponent<BuildingCardController>();
            fiche.enabled = false;   // pas de `Start` : il se connecterait
            fiche.SetBaseUrl("http://127.0.0.1:9");
            fiche.SetMountParent(host.transform);
            return fiche;
        }

        private (BuildingCardController fiche, Transform racine) Rendre(string feu = "IDLE", string etagere = "LOW", string cause = "NONE",
            string montee = "AVAILABLE", string besoin = "NOW", SecondaryPrecursorDto[] secondaires = null, string produit = "NONE",
            string appro = null, string hold = null, string type = "lab")
        {
            BuildingCardController fiche = Fiche();
            var carte = new BuildingCardDto
            {
                building = "b-lab", setup_state = "OPERATIONAL", operational = true, operational_type = type, structural_state = "OPERATIONAL",
                seized_amount = "NONE", repair_cost = "NONE", raid_risk = "LOW", cover_band = "WEAK",
                equipment_upgrade_state = montee, secondary_precursors_need = besoin,
            };
            var etageres = new GetOperationalPrecursorsResponseDto
            {
                building = "b-lab", precursor_type = "PYRALIN", stock_band = etagere, cook_blocker = cause,
                order_cost_cents_for_ten_units = "120000", secondary_precursors = secondaires,
                delegated_supply = hold == null ? null : new DelegatedSupplyDto { hold = hold },
            };
            GetMetaTaskCategoriesResponseDto charges = appro == null ? null : new GetMetaTaskCategoriesResponseDto
            {
                task_categories = new[] { new TaskCategoryRowDto { category_key = "SUPPLY_SOURCING", delegation_state = appro } },
            };
            fiche.RendrePourTest(carte, new StorageDto { building = "b-lab", product_band = produit },
                new LabCookDto { building = "b-lab", substance_type = "BRINDLE", cook_stage_band = feu }, etageres,
                charges: charges, lieutenant: new LieutenantRowDto { lieutenant_id = "lt-1", archetype = "COOK" });
            return (fiche, fiche.transform);
        }

        // Par préfixe : les boutons de secondaires portent le type servi (`Action_commander_thalmite`).
        private static string[] Commandes(Transform r) => r.GetComponentsInChildren<Button>(true).Select(b => b.name)
            .Where(n => n.StartsWith("Action_commander")).ToArray();

        private static string[] Gestes(Transform r) => r.GetComponentsInChildren<Button>(true).Select(b => b.name)
            .Where(n => n.StartsWith("Action_commander") || n == "Action_allumer_le_feu" || n == "Action_faire_sortir_la_marchandise").ToArray();

        private static string[] Lignes(Transform r, string nom = "Bloc") =>
            r.GetComponentsInChildren<TextMeshProUGUI>(true).Where(t => t.name == nom).Select(t => t.text).ToArray();

        // ----- S1

        [Test]
        public void S1_Etape1_LeFeuEtLesCaisses()
        {
            foreach (var (feu, produit, sort) in new[]
            {
                ("IDLE", "LOW", true), ("IDLE", "MEDIUM", true), ("IDLE", "HIGH", true),
                ("IDLE", "NONE", false), ("IDLE", "", false), ("IDLE", null, false), ("IDLE", "__HORS__", false),
                ("DONE", "LOW", true), ("DONE", "MEDIUM", true), ("DONE", "HIGH", true), ("DONE", "NONE", false),
            })
            foreach (string montee in new[] { "AVAILABLE", "IN_PROGRESS" })
            {
                string qui = $"{feu} · caisses {produit ?? "non lues"} · {montee}";
                Geste repos = montee == "IN_PROGRESS" ? Geste.ALArret : Geste.Allumer;
                Geste premier = BuildingCardController.GesteSelonLEtat(feu, "LOW", produit, false, "NONE", montee);
                Geste second = BuildingCardController.SecondGeste(feu, "LOW", produit, false, "NONE", montee);
                Assert.AreEqual(sort ? Geste.FaireSortir : repos, premier, qui);
                Assert.AreEqual(sort ? repos : Geste.Aucun, second, "second · " + qui);
            }
            foreach (string feu in new[] { "", null, "__HORS__" })
                Assert.AreEqual(Geste.Aucun, BuildingCardController.GesteSelonLEtat(feu, "LOW", "LOW", false, "NONE", "IN_PROGRESS"), "feu non lu");
            foreach (string feu in new[] { "EARLY", "MID", "LATE" })
            {
                Assert.AreEqual(Geste.EnCuisson, BuildingCardController.GesteSelonLEtat(feu, "NONE", "HIGH", false, "THALMITE", "IN_PROGRESS"), feu);
                Assert.AreEqual(Geste.Aucun, BuildingCardController.SecondGeste(feu, "NONE", "HIGH", false, "THALMITE", "IN_PROGRESS"), feu);
            }
        }

        [Test]
        public void S1_Etape2_LeLaboAuRepos()
        {
            // cause, étagère, délégué ⇒ montée pas en cours, montée en cours. A Allumer · R à l'arrêt · C Commander · D délégué · I ingrédient.
            var lettre = new Dictionary<char, Geste> { ['A'] = Geste.Allumer, ['R'] = Geste.ALArret, ['C'] = Geste.Commander,
                                                       ['D'] = Geste.ApprovisionnementDelegue, ['I'] = Geste.IngredientManquant };
            foreach (var (cause, etagere, delegue, cases) in new[]
            {
                ("NONE", "LOW", false, "AR"), ("NONE", "LOW", true, "AR"), ("NONE", "NONE", false, "AR"), ("NONE", "NONE", true, "AR"),
                ("PRIMARY", "NONE", false, "CC"), ("PRIMARY", "NONE", true, "DD"),
                ("THALMITE", "LOW", false, "II"), ("THALMITE", "NONE", false, "CC"), ("THALMITE", "LOW", true, "DD"), ("THALMITE", "NONE", true, "DD"),
                ("GARNET_SALT", "", false, "II"), ("GARNET_SALT", "NONE", false, "CC"), ("GARNET_SALT", "LOW", true, "DD"),
                ("", "NONE", false, "CC"), ("", "NONE", true, "DD"), ("", "LOW", false, "AR"), ("", "", true, "AR"),
            })
            foreach (string montee in new[] { "", null, "AVAILABLE", "AT_MAX", "NOT_APPLICABLE", "IN_PROGRESS" })
                Assert.AreEqual(lettre[cases[montee == "IN_PROGRESS" ? 1 : 0]],
                    BuildingCardController.GesteSelonLEtat("IDLE", etagere, "NONE", delegue, cause, montee),
                    $"cause {cause} · étagère {etagere} · délégué {delegue} · montée {montee}");
        }

        [Test]
        public void S1_IdleAvecDesCaisses_PendantLaMontee_FaireSortirPuisLaLigneDArret()
        {
            var (fiche, r) = Rendre(produit: "MEDIUM", montee: "IN_PROGRESS", besoin: "NONE");
            Assert.AreEqual(Geste.FaireSortir, fiche.GesteDuPupitreAffiche);
            Assert.AreEqual(Geste.ALArret, fiche.SecondGesteAffiche);
            CollectionAssert.AreEqual(new[] { "Action_faire_sortir_la_marchandise" }, Gestes(r));
            CollectionAssert.AreEqual(new[] { "vers le coin de vente", Arret }, Lignes(r));
        }

        [Test]
        public void S1_Raffinerie_LaMonteeNeChangeRien()
        {
            var (fiche, r) = Rendre(type: "refinery", montee: "IN_PROGRESS", besoin: "NONE");
            Assert.AreEqual(Geste.Allumer, fiche.GesteDuPupitreAffiche);
            CollectionAssert.DoesNotContain(Lignes(r), Arret);
        }

        // ----- S2

        [Test]
        public void S2_PendantLaMontee_LaListeCommande_QuandLaCauseDitNone()
        {
            var (_, r) = Rendre(montee: "IN_PROGRESS", besoin: "AFTER_UPGRADE", secondaires: LesDeuxManquent());
            CollectionAssert.AreEqual(new[] { "Action_commander_thalmite", "Action_commander_garnet_salt" }, Gestes(r), "et pas d’« Allumer »");
            CollectionAssert.Contains(Lignes(r), Arret);
            CollectionAssert.DoesNotContain(Lignes(r), IlManqueAvantDeRallumer);
        }

        [Test]
        public void S2_LeBesoinDecide_PasLaCause()
        {
            foreach (var (besoin, montee, feu, boutons) in new[]
            {
                ("NOW", "AVAILABLE", "IDLE", 2), ("NOW", "", "DONE", 2), ("AFTER_UPGRADE", "AVAILABLE", "IDLE", 0),
                ("AFTER_UPGRADE", "", "IDLE", 0), ("NONE", "IN_PROGRESS", "IDLE", 0), ("", "IN_PROGRESS", "IDLE", 0),
                (null, "IN_PROGRESS", "IDLE", 0), ("NOW", "AVAILABLE", "MID", 0), ("NOW", "AVAILABLE", "", 0),
            })
            {
                var (_, r) = Rendre(feu: feu, montee: montee, besoin: besoin, secondaires: LesDeuxManquent());
                Assert.AreEqual(boutons, Commandes(r).Length, $"besoin {besoin} · montée {montee} · feu {feu}");
            }
        }

        [Test]
        public void S2_EtagereVide_LePrimaireEtLesSecondaires_SansPhraseEnPlus()
        {
            var (_, r) = Rendre(etagere: "NONE", cause: "THALMITE", secondaires: LesDeuxManquent());
            CollectionAssert.AreEqual(new[] { "Action_commander", "Action_commander_thalmite", "Action_commander_garnet_salt" }, Gestes(r));
            CollectionAssert.DoesNotContain(Lignes(r), IlManqueAvantDeRallumer);
        }

        // ----- S3

        [Test]
        public void S3_UneLigne_Assez_EnRoute_SansPrix()
        {
            var (_, r) = Rendre(cause: "THALMITE", secondaires: new[] { Secondaire("THALMITE", prix: ""), Secondaire("GARNET_SALT", enRoute: true) });
            Assert.IsEmpty(Gestes(r), "sans prix servi ou commande en route : aucun bouton");
            CollectionAssert.AreEqual(new[] { SansPrix, "Sel de grenat\u00A0: en route" }, Lignes(r));

            var (_, assez) = Rendre(secondaires: new[] { Secondaire("THALMITE", assez: true), Secondaire("GARNET_SALT") });
            CollectionAssert.AreEqual(new[] { "Action_allumer_le_feu", "Action_commander_garnet_salt" }, Gestes(assez));

            I18nCatalog.ChargerPourTest("en", new Dictionary<string, string>
            {
                ["building.bloc.ingredient_en_route"] = "{ingredient}: on its way",
                ["building.precursor.garnet_salt"] = "Garnet salt",
            });
            var (_, en) = Rendre(secondaires: new[] { Secondaire("GARNET_SALT", enRoute: true) });
            CollectionAssert.Contains(Lignes(en), "Garnet salt: on its way");
        }

        [Test]
        public void S3_Delegue_AucuneCommande_LaRepliqueSeulementAvecUnAcheteur()
        {
            foreach (string hold in new[] { null, "" })
            {
                var (_, r) = Rendre(cause: "THALMITE", appro: "DELEGATED", hold: hold, secondaires: LesDeuxManquent());
                Assert.IsEmpty(Commandes(r));
                Assert.IsEmpty(Lignes(r, "Replique"), "sans acheteur servi, « je commande quand il faut » serait faux");
                CollectionAssert.Contains(Lignes(r), IlManqueAvantDeRallumer);
            }
            var (_, achete) = Rendre(cause: "THALMITE", appro: "DELEGATED", hold: "NONE", secondaires: LesDeuxManquent());
            Assert.AreEqual(1, Lignes(achete, "Replique").Length);
            var (_, primaire) = Rendre(etagere: "NONE", cause: "PRIMARY", appro: "DELEGATED");
            Assert.AreEqual(1, Lignes(primaire, "Replique").Length, "le primaire délégué garde sa réplique");
        }

        // ----- S4 : le toucher, par un écouteur local (patron `SerrePlayModeTests`)

        private HttpListener ecouteur;
        private readonly List<string> ordres = new List<string>();

        private string[] Ordres() { lock (ordres) return ordres.ToArray(); }

        private static string Data(string json) => "{\"payload\":{\"data\":" + json + "}}";

        private string DemarrerLeBack()
        {
            LogAssert.ignoreFailingMessages = true;   // les autres lectures de la fiche répondent 503
            lock (ordres) ordres.Clear();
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

        private void Recu(IAsyncResult ar)   // hors du fil principal : rien d'Unity ici
        {
            try
            {
                HttpListenerContext ctx = ecouteur.EndGetContext(ar);
                string route = ctx.Request.HttpMethod + " " + ctx.Request.Url.AbsolutePath, corps;
                using (var lecteur = new StreamReader(ctx.Request.InputStream, System.Text.Encoding.UTF8)) corps = lecteur.ReadToEnd();
                int statut = 200;
                string reponse;
                switch (route)
                {
                    case "GET /v1/operational/building/b-lab":
                        reponse = Data("{\"building\":\"b-lab\",\"setup_state\":\"OPERATIONAL\",\"operational\":true,"
                            + "\"operational_type\":\"lab\",\"equipment_upgrade_state\":\"AVAILABLE\",\"equipment_upgrade_offline_days\":\"7\","
                            + "\"secondary_precursors_need\":\"NOW\"}");
                        break;
                    case "GET /v1/operational/lab/b-lab":
                        reponse = Data("{\"building\":\"b-lab\",\"substance_type\":\"BRINDLE\",\"cook_stage_band\":\"IDLE\"}");
                        break;
                    case "GET /v1/operational/precursors":
                        reponse = Data("{\"building\":\"b-lab\",\"precursor_type\":\"PYRALIN\",\"stock_band\":\"LOW\",\"cook_blocker\":\"THALMITE\","
                            + "\"secondary_precursors\":[{\"precursor_type\":\"THALMITE\",\"order_cost_cents_for_ten_units\":\"15000000\"},"
                            + "{\"precursor_type\":\"GARNET_SALT\",\"order_cost_cents_for_ten_units\":\"15000000\"}]}");
                        break;
                    case "POST /v1/operational/precursors/order":
                        lock (ordres) ordres.Add(corps);
                        reponse = Data("{\"order_id\":\"o-1\"}");
                        break;
                    default: statut = 503; reponse = ""; break;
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

        [UnityTest]
        public IEnumerator S4_DoubleAppui_UnSeulPost_DuBonPrecurseur()
        {
            string url = DemarrerLeBack();
            BuildingCardController fiche = Fiche();
            fiche.SetBaseUrl(url);
            yield return fiche.LoadBuilding("b-lab");
            yield return null;
            Button Bouton(string nom) => fiche.GetComponentsInChildren<Button>(true).First(b => b.name == nom);

            Button grenat = Bouton("Action_commander_garnet_salt"), thalmite = Bouton("Action_commander_thalmite");
            grenat.onClick.Invoke();
            grenat.onClick.Invoke();
            thalmite.onClick.Invoke();   // le verrou est commun : un autre bouton n'ouvre pas une seconde commande
            Assert.IsTrue(fiche.GesteEnVol, "le premier appui est parti");
            float fin = Time.realtimeSinceStartup + 20f;
            while (fiche.GesteEnVol && Time.realtimeSinceStartup < fin) yield return null;
            Assert.IsFalse(fiche.GesteEnVol, "délai dépassé");

            string ordre = Ordres().Single();
            StringAssert.Contains("\"precursor_type\":\"GARNET_SALT\"", ordre);
            StringAssert.Contains("\"quantity_units\":10", ordre);
            StringAssert.Contains("\"building_id\":\"b-lab\"", ordre);
        }
    }
}
