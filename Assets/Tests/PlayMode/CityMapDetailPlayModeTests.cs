using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using MafiaCleanCity.CityMap;
using MafiaCleanCity.Tests; // SeederSupport — self-seed the gradient this fixture asserts

namespace MafiaCleanCity.CityMap.Tests
{
    // E2E (charter 27: no mock). Drives the real CityMapController, signs in, then opens
    // the district detail panel and asserts it aggregated multiple live system projections.
    //
    // SELF-SEEDS its precondition: OneTimeSetUp runs `node Tools/seed_citymap_demo.mjs`
    // (district 3 → BURNING heat + the slow-cadence heavy-advance), so the test OWNS its
    // precondition and the full PlayMode assembly is order-independent. The operational concern
    // runs on a DISTINCT player (operational_demo), so it never washes this gradient. (See
    // SeederSupport.)
    [Category("ScreenCarte")]
    public class CityMapDetailPlayModeTests
    {
        private GameObject controllerGo;

        [OneTimeSetUp]
        public void SeedCityMapGradient()
        {
            SeederSupport.RunSeeder(SeederSupport.CityMapSeeder, SeederSupport.CityMapMarker);
        }

        private static int Lignes(string table, string filtre)
        {
            string email = System.Environment.GetEnvironmentVariable("MAFIA_CITYMAP_IDENTIFIER");
            if (string.IsNullOrEmpty(email)) email = "citymap_demo@example.test";   // le même défaut que le semoir
            return int.Parse(SeederSupport.RunDevPsql(
                $"SELECT count(*) FROM {table} l JOIN \"player\" p USING (player_id) WHERE p.email = '{email.Replace("'", "''")}' {filtre};"));
        }

        [TearDown]
        public void TearDown()
        {
            if (controllerGo != null) Object.Destroy(controllerGo);
        }

        [UnityTest]
        public IEnumerator SelectDistrict_AggregatesLiveProjections_IntoDetailPanel()
        {
            controllerGo = new GameObject("CityMapController");
            CityMapController controller = controllerGo.AddComponent<CityMapController>();

            float elapsed = 0f;
            while (!controller.HeatLoaded && controller.LastError == null && controller.AuthError == null && elapsed < 25f)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }
            Assert.IsTrue(controller.IsAuthenticated, $"signed in (authErr={controller.AuthError})");

            controller.SelectDistrict(3);

            elapsed = 0f;
            while (!controller.DetailLoaded && elapsed < 20f)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }
            Assert.IsTrue(controller.DetailLoaded, "detail finished loading");

            DistrictDetail d = controller.CurrentDetail;
            Assert.IsNotNull(d, "detail built");
            Assert.AreEqual(3, d.districtId, "detail is for the selected district");
            Assert.AreEqual(3, controller.SelectedDistrictId);
            Assert.Greater(d.rows.Count, 15, "rich panel aggregates many projection rows");

            // District facts.
            Assert.IsTrue(d.rows.Any(r => r.champ == "carte.panneau.controle"), "control_state row present");

            // Heat — the seeded BURNING value, surfaced through the authenticated projection.
            DetailRow heat = d.rows.First(r => r.champ == "carte.panneau.chaleur_quartier");
            Assert.IsTrue(heat.available, "heat available");
            Assert.AreEqual("BURNING", heat.valeurServie, "district 3 seeded BURNING (la VALEUR servie ; l'écran montre son mot, table 68)");

            // Flow returns data even for a lightly-advanced player.
            DetailRow flow = d.rows.First(r => r.champ == "carte.panneau.refoulement");
            Assert.IsTrue(flow.available, "flow projection returned data");
            Assert.IsFalse(string.IsNullOrEmpty(flow.value), "flow has a backpressure band");

            // Police belief (precinct-derived) is wired too.
            Assert.IsTrue(d.rows.Any(r => r.champ == "carte.panneau.ce_qu_ils_croient"), "belief row present");

            // TD-1577 : le corps FROID sert ces lignes « disponibles » sans aucune avance. Que les cadences ont tourné se lit en base (un compte
            // de lignes) ; les trois assertions d'écran qui suivent ne disent plus que le câblage.
            Assert.Greater(Lignes("district_cohesion", "AND l.district_id = 3"), 0, "cohesion populated after heavy advance (ligne en base)");
            Assert.Greater(Lignes("patrol_observation_queues", ""), 0, "patrol populated after heavy advance (ligne en base)");
            Assert.IsTrue(d.rows.First(r => r.champ == "carte.panneau.cohesion").available, "cohesion populated after heavy advance");
            Assert.IsTrue(d.rows.First(r => r.champ == "carte.panneau.file_d_inspection").available, "inspection populated after heavy advance");
            Assert.IsTrue(d.rows.First(r => r.champ == "carte.panneau.la_patrouille").available, "patrol populated after heavy advance");

            // Close.
            controller.HideDetail();
            Assert.AreEqual(-1, controller.SelectedDistrictId, "panel closed");
        }
    }
}
