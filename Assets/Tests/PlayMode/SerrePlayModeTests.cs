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
using Object = UnityEngine.Object;

namespace MafiaCleanCity.CityMap.Tests
{
    // ② lot 4 (2026-09-23, écart ② `c4520078`, cadres 36-38) — LA SERRE, sans réseau :
    //   S1  plus de rangée « Culture » : elle affirmait la sélection LOCALE comme culture plantée, et la pousse ne sert pas son précurseur
    //       (manque du back n°4) — rien plutôt qu'un faux, même quand le sélecteur a une valeur
    //   S2  « À soigner » est le MOT de WITHERED ; `tend_due` pilote le GESTE (tranché (c)) : les deux coexistent, l'un ne remplace pas
    //       l'autre — WITHERED sans `tend_due` garde son mot et grise le geste, `tend_due` sur une pousse correcte active le geste
    //   S3  sans catalogue, les replis sont les mots D14 SERVIS (Bouture / Croissance / Floraison / Récolte ; À soigner / Correcte /
    //       Vigoureuse) — plus les mots périmés (« Début / Milieu / Fin / À récolter », « Flétrie / En bonne voie / Florissante »)
    // RÉCOLTE-FICHE (design recolte §6) :
    //   R1  la pousse suivie vient de la fiche LUE (servie ⇒ elle fait foi, nul compris ; absente ⇒ mémoire sur le même bâtiment)
    //   R2  le corps servi → le DTO (`harvest_stock`, ses deux types imbriqués)
    //   R3  la ligne « Récolte » : 0 / 1 / plusieurs destinations ⇒ phrase / nom / sélecteur, pousse ou non
    //   R4  serre pas en service : la ligne seule, ni « Planter », ni « Envoyer la récolte », ni phrase
    //   R5  par `LoadBuilding` (écouteur local) : fiche neuve ⇒ « Soigner » ; « Envoyer » tient le verrou contre « Soigner » et « Planter »
    //   ⚠️ Non couvert ici : le back réel (parcours back `recolte_utile` + créneau).
    [Category("FicheBatiment")]
    public class SerrePlayModeTests
    {
        private readonly List<GameObject> montes = new List<GameObject>();

        [SetUp] public void SansCatalogue() => I18nCatalog.Oublier();

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject g in montes) if (g != null) Object.DestroyImmediate(g);
            montes.Clear();
            if (ecouteur != null) { try { ecouteur.Close(); } catch (ObjectDisposedException) { } ecouteur = null; }
            LogAssert.ignoreFailingMessages = false;
            I18nCatalog.Oublier();
        }

        private static readonly BuildingCardDto Serre = new BuildingCardDto
        {
            building = "b-serre", setup_state = "OPERATIONAL", cover_band = "WEAK", operational = true, operational_type = "grow_house",
            structural_state = "OPERATIONAL", seized_amount = "NONE", repair_cost = "NONE", raid_risk = "ELEVATED", lab_tier_band = "NONE",
        };

        private static GrowSessionDto Pousse(string stade, string soin, bool due) =>
            new GrowSessionDto { grow_session = "g-1", grow_stage_band = stade, husbandry_band = soin, tend_due = due };

        private (BuildingCardController fiche, Transform racine) Rendre(GrowSessionDto pousse)
        {
            var host = new GameObject("FicheHost", typeof(RectTransform), typeof(Canvas));   // un Canvas À NOUS : aucun ne fuit
            montes.Add(host);
            var fiche = host.AddComponent<BuildingCardController>();
            fiche.SetBaseUrl("http://127.0.0.1:9");
            fiche.SetMountParent(host.transform);
            fiche.RendrePourTest(Serre, grow: pousse);
            return (fiche, host.transform);
        }

        private static string Valeur(Transform racine, string id)
        {
            Transform ligne = racine.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "Row_" + id);
            return ligne == null ? null : ligne.Find("Value").GetComponent<TextMeshProUGUI>().text;
        }

        [Test]
        public void S1_PlusDeRangeeCulture_LaCultureNEstPasServie()
        {
            var (fiche, r) = Rendre(Pousse("MID", "ON_TRACK", true));
            Assert.IsNotNull(fiche.SelectedPrecursor, "anti-vacuité : le sélecteur a bien une valeur locale, celle qu'on affichait");
            Assert.IsNotNull(Valeur(r, "pousse"), "contrôle positif : la pousse servie est dessinée");
            Assert.IsNull(Valeur(r, "culture"), "aucune rangée « Culture » : la sélection locale n'est pas une culture plantée");
            Assert.IsFalse(fiche.RenderedTexts.Contains(BuildingCardController.GrowablePrecursorLabel(fiche.SelectedPrecursor)),
                "le nom du précurseur sélectionné n'est affiché nulle part sur une serre qui pousse");
        }

        [Test]
        public void S2_ASoigner_EstLeMotDeWithered_TendDuePiloteLeGeste()
        {
            var (fanee, rf) = Rendre(Pousse("MID", "WITHERED", false));
            Assert.AreEqual("À soigner", Valeur(rf, "soin"), "WITHERED dit « À soigner », même soignée à ce stade");
            Assert.IsTrue(fanee.TendButtonShown);
            Assert.IsFalse(fanee.TendButtonEnabled, "pas de `tend_due` : le geste est grisé, le mot reste");

            var (due, rd) = Rendre(Pousse("MID", "ON_TRACK", true));
            Assert.AreEqual("Correcte", Valeur(rd, "soin"), "`tend_due` ne change pas le mot de la bande");
            Assert.IsTrue(due.TendButtonEnabled, "`tend_due` active le geste");
        }

        [Test]
        public void S3_LesReplisSontLesMotsD14Servis()
        {
            CollectionAssert.AreEqual(new[] { "Bouture", "Croissance", "Floraison", "Récolte" },
                new[] { "EARLY", "MID", "LATE", "DONE" }.Select(BuildingCardController.GrowStageLabel).ToArray());
            CollectionAssert.AreEqual(new[] { "À soigner", "Correcte", "Vigoureuse" },
                new[] { "WITHERED", "ON_TRACK", "THRIVING" }.Select(BuildingCardController.HusbandryLabel).ToArray());
        }

        // ------------------------------------------------------------- RÉCOLTE-FICHE

        private static string Corps(string cles) =>
            "{\"payload\":{\"data\":{\"building\":\"b-serre\",\"operational\":true,\"operational_type\":\"grow_house\"" + cles + "}}}";

        private BuildingCardController FicheNue()
        {
            var host = new GameObject("FicheHost", typeof(RectTransform), typeof(Canvas));
            montes.Add(host);
            var fiche = host.AddComponent<BuildingCardController>();
            fiche.SetBaseUrl("http://127.0.0.1:9");
            fiche.SetMountParent(host.transform);
            fiche.SetToken("jeton-de-test");   // `Start` ne tente aucune connexion
            return fiche;
        }

        [Test]
        public void R1_LaPousseSuivieVientDeLaFicheLue()
        {
            BuildingCardDto pousse = BuildingCardClient.LireFiche(Corps(",\"grow_session\":\"g-1\",\"harvest_stock\":[]"));
            BuildingCardDto vide = BuildingCardClient.LireFiche(Corps(",\"grow_session\":null,\"harvest_stock\":[]"));
            BuildingCardDto ancien = BuildingCardClient.LireFiche(Corps(""));
            Assert.IsTrue(pousse.PousseServie);
            Assert.IsTrue(vide.PousseServie, "nul SERVI n'est pas une clé absente");
            Assert.IsFalse(ancien.PousseServie);

            // fermée puis rouverte : une fiche neuve, sans rien en mémoire
            BuildingCardController rouverte = FicheNue();
            rouverte.AccorderLaPousse("serre-a", pousse);
            Assert.AreEqual("g-1", rouverte.GrowSessionId);
            rouverte.RendrePourTest(pousse, grow: Pousse("MID", "ON_TRACK", true));
            Assert.IsTrue(rouverte.TendButtonShown, "« Soigner » est là à la réouverture");

            rouverte.AccorderLaPousse("serre-b", vide);
            Assert.IsNull(rouverte.GrowSessionId, "la serre B vide n'hérite pas de la pousse de A");

            BuildingCardController memoire = FicheNue();
            memoire.GrowSessionId = "g-pose";
            memoire.AccorderLaPousse("serre-a", ancien);
            Assert.AreEqual("g-pose", memoire.GrowSessionId, "première lecture, back antérieur : l'identifiant posé reste");
            memoire.AccorderLaPousse("serre-a", ancien);
            Assert.AreEqual("g-pose", memoire.GrowSessionId, "même bâtiment : il reste");
            memoire.AccorderLaPousse("serre-b", ancien);
            Assert.IsNull(memoire.GrowSessionId, "autre bâtiment : il s'efface");
        }

        [Test]
        public void R2_LeCorpsServiEntreDansLeDto()
        {
            BuildingCardDto carte = BuildingCardClient.LireFiche(Corps(
                ",\"grow_session\":null,\"harvest_stock\":[{\"precursor_type\":\"LULL_RESIN\",\"stock_band\":\"LOW\",\"destinations\":"
                + "[{\"building\":\"b-presse\",\"name_i18n\":{\"key\":\"game.fiction.building.name\","
                + "\"params\":{\"enseigne\":\"E\",\"district\":\"D\",\"block\":\"1501\"}}}]}]"));
            HarvestStockEntryDto recolte = carte.harvest_stock.Single();
            Assert.AreEqual("LULL_RESIN", recolte.precursor_type);
            Assert.AreEqual("LOW", recolte.stock_band);
            HarvestDestinationDto vers = recolte.destinations.Single();
            Assert.AreEqual("b-presse", vers.building);
            Assert.AreEqual("game.fiction.building.name", vers.name_i18n.key);
            Assert.AreEqual("1501", vers.name_i18n.@params.block);
        }

        private static HarvestDestinationDto Vers(string id, string cle) =>
            new HarvestDestinationDto { building = id, name_i18n = new BuildingNameI18nDto { key = cle } };

        private static BuildingCardDto Recolte(bool enService, params HarvestDestinationDto[] vers) => new BuildingCardDto
        {
            building = "b-serre", operational = enService, operational_type = "grow_house",
            setup_state = enService ? "OPERATIONAL" : "IN_SETUP",
            harvest_stock = new[] { new HarvestStockEntryDto { precursor_type = "LULL_RESIN", stock_band = "LOW", destinations = vers } },
        };

        private static Transform Trouver(Transform racine, string nom) =>
            racine.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == nom);

        private const string Envoyer = "Action_envoyer_la_recolte_lull_resin";
        private const string Phrase = "Il vous faut une imprimerie en service pour vous en servir.";

        [Test]
        public void R3_SansDestination_LaPhrase_SansBouton()
        {
            BuildingCardController fiche = FicheNue();
            fiche.RendrePourTest(Recolte(true));
            Assert.AreEqual("Résine de lull · Faible", Valeur(fiche.transform, "recolte_lull_resin"));
            Assert.IsNull(Trouver(fiche.transform, Envoyer));
            CollectionAssert.Contains(fiche.RenderedTexts, Phrase);
        }

        [Test]
        public void R3_UneDestination_SonNomACoteDuBouton_PendantQueLaSerrePousse()
        {
            I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string> { { "nom-a", "Presse A" } });
            BuildingCardController fiche = FicheNue();
            fiche.RendrePourTest(Recolte(true, Vers("b-a", "nom-a")), grow: Pousse("MID", "ON_TRACK", true));
            Transform bouton = Trouver(fiche.transform, Envoyer);
            Assert.IsNotNull(bouton);
            Assert.AreEqual("Envoyer la récolte", bouton.GetComponentInChildren<TextMeshProUGUI>().text);
            Transform nom = Trouver(fiche.transform, "Destination_lull_resin");
            Assert.AreEqual("Presse A", nom.GetComponent<TextMeshProUGUI>().text);
            Assert.AreSame(bouton.parent, nom.parent, "le nom est à côté du bouton");
            Assert.IsNull(Trouver(fiche.transform, "Action_destination_suivante_lull_resin"), "une seule : pas de sélecteur");
            Assert.IsTrue(fiche.TendButtonShown, "la récolte n'écarte pas « Soigner »");
            CollectionAssert.DoesNotContain(fiche.RenderedTexts, Phrase);
        }

        [UnityTest]
        public IEnumerator R3_PlusieursDestinations_LeSelecteurTourne()
        {
            I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string> { { "nom-a", "Presse A" }, { "nom-b", "Presse B" } });
            BuildingCardController fiche = FicheNue();
            fiche.RendrePourTest(Recolte(true, Vers("b-a", "nom-a"), Vers("b-b", "nom-b")));
            System.Func<string> nom = () => Trouver(fiche.transform, "Destination_lull_resin").GetComponent<TextMeshProUGUI>().text;
            Assert.IsNotNull(Trouver(fiche.transform, Envoyer));
            Assert.AreEqual("Presse A", nom());

            foreach ((string geste, string attendu) in new[] { ("suivante", "Presse B"), ("suivante", "Presse A"), ("precedente", "Presse B") })
            {
                Trouver(fiche.transform, "Action_destination_" + geste + "_lull_resin").GetComponent<Button>().onClick.Invoke();
                yield return null;   // l'ancienne barre d'actions est détruite en fin de trame
                Assert.AreEqual(attendu, nom(), geste);
            }
        }

        [Test]
        public void R4_PasEnService_NiPlanter_NiEnvoyer_NiPhrase()
        {
            BuildingCardController enService = FicheNue();
            enService.RendrePourTest(Recolte(true));
            Assert.IsNotNull(Trouver(enService.transform, "Action_planter"), "contrôle positif : en service, « Planter » est offert");

            BuildingCardController chantier = FicheNue();
            chantier.RendrePourTest(Recolte(false));
            Assert.AreEqual("Résine de lull · Faible", Valeur(chantier.transform, "recolte_lull_resin"), "la ligne reste");
            Assert.IsNull(Trouver(chantier.transform, "Action_planter"));
            Assert.IsFalse(chantier.PlantSelectorShown);
            Assert.IsNull(Trouver(chantier.transform, Envoyer));
            CollectionAssert.DoesNotContain(chantier.RenderedTexts, Phrase);
        }

        // ----- l'écouteur local (patron `FaireSortirPlayModeTests`) : `LoadBuilding` sans back

        private HttpListener ecouteur;
        private readonly List<string> recues = new List<string>();

        private const string LectureDeLaFiche = "GET /v1/operational/building/b-serre";

        private static string Data(string json) => "{\"payload\":{\"data\":" + json + "}}";
        private string[] Recues() { lock (recues) return recues.ToArray(); }

        private string DemarrerLeBack()
        {
            LogAssert.ignoreFailingMessages = true;   // les autres lectures de la fiche répondent 503
            lock (recues) recues.Clear();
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
                lock (recues) recues.Add(corps.Length > 0 ? route + " " + corps : route);
                int statut = 200;
                string reponse;
                switch (route)
                {
                    case LectureDeLaFiche:
                        reponse = Data("{\"building\":\"b-serre\",\"setup_state\":\"OPERATIONAL\",\"operational\":true,"
                            + "\"operational_type\":\"grow_house\",\"grow_session\":\"g-1\",\"harvest_stock\":[]}");
                        break;
                    case "GET /v1/operational/grow-session/g-1":
                        reponse = Data("{\"grow_session\":\"g-1\",\"grow_stage_band\":\"MID\",\"husbandry_band\":\"ON_TRACK\",\"tend_due\":true}");
                        break;
                    case "POST /v1/operational/grow-house/b-serre/send-harvest":
                        reponse = Data("{\"precursor_type\":\"LULL_RESIN\",\"to_building_id\":\"b-a\",\"stock_band\":\"LOW\"}");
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
        public IEnumerator R5_ParLoadBuilding_SoignerALaReouverture_EtUnSeulGesteALaFois()
        {
            string url = DemarrerLeBack();
            BuildingCardController fiche = FicheNue();   // neuve : rien en mémoire
            fiche.enabled = false;
            fiche.SetBaseUrl(url);
            Assert.IsNull(fiche.GrowSessionId);

            yield return fiche.LoadBuilding("b-serre");
            yield return null;
            Assert.AreEqual("g-1", fiche.GrowSessionId, "la pousse servie par la fiche est suivie");
            Assert.IsTrue(fiche.TendButtonShown);
            Assert.IsNotNull(Trouver(fiche.transform, "Action_soigner_la_culture"), "« Soigner » est là à la réouverture");

            fiche.StartCoroutine(fiche.SendHarvest("b-a"));
            fiche.StartCoroutine(fiche.Tend());
            fiche.StartCoroutine(fiche.Plant());
            float limite = Time.realtimeSinceStartup + 15f;
            while ((Recues().Count(r => r == LectureDeLaFiche) < 2 || !fiche.CardLoaded) && Time.realtimeSinceStartup < limite)
                yield return null;
            for (int i = 0; i < 3; i++) yield return null;   // la phrase reposée, le verrou rendu
            Assert.IsTrue(fiche.CardLoaded, "la relecture est allée au bout");
            CollectionAssert.Contains(fiche.RenderedTexts, "Récolte livrée.");
            CollectionAssert.AreEqual(
                new[] { "POST /v1/operational/grow-house/b-serre/send-harvest {\"to_building_id\":\"b-a\"}" },
                Recues().Where(r => r.StartsWith("POST ")).ToArray(), "un seul geste part, avec ce corps exact");

            yield return fiche.Tend();   // le verrou est rendu
            Assert.IsTrue(Recues().Any(r => r.StartsWith("POST /v1/operational/grow-session/g-1/tend")), "« Soigner » repart après l'envoi");
        }
    }
}
