using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.TestTools;
using MafiaCleanCity.CityMap; // REUSE AuthClient (signup) + HeatEnvelope (ground truth)
using MafiaCleanCity.Tests;   // SeederSupport.RunDevPsql
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Shell.Tests
{
    // W3.U1 C6 (design §3 C6, D5) — `OrgVitalsPanel` : 3 barres + 1 déclarée.
    [Category("W3U1")]
    public class OrgVitalsPanelControllerPlayModeTests
    {
        private static string BaseUrl => MafiaCleanCity.AdresseDuBack.Url;   // la source du shell (garde de classe, 26/09)
        private static int callsignSeq;
        private GameObject hostGo;

        [TearDown]
        public void TearDown()
        {
            if (hostGo != null) Object.Destroy(hostGo);
        }

        private static IEnumerator SignUp(System.Action<string, string> onTokenAndCallsign)
        {
            var auth = new AuthClient { BaseUrl = BaseUrl };
            string callsign = SeederSupport.SafeCallsign("c6", ref callsignSeq);
            string token = null, err = null;
            yield return auth.SignUp(callsign, "w3u1-c6-pw", t => token = t, e => err = e);
            Assert.IsNull(err, $"signup errored: {err}");
            onTokenAndCallsign(token, callsign);
        }

        private OrgVitalsPanelController NewBarePanel()
        {
            hostGo = new GameObject("OrgVitalsPanel");
            hostGo.AddComponent<RectTransform>();
            return hostGo.AddComponent<OrgVitalsPanelController>();
        }

        // C6-F1 — chaque barre rend la VALEUR de son bucket ET un label textuel. Scénario : deux
        // buckets distincts par barre. Réserve de dimensionnement Heat (design, IMPORTANT-6/D-HEAT) :
        // Heat n'est PAS testé ici par transition (un tick réel serait requis) — C6-F3 prouve son
        // propre rendu-depuis-le-serveur séparément. Friction/Stress viennent du payload injecté
        // (`SetFrictionStress`), donc librement dimensionnables sans tick.
        [Test]
        public void C6F1_FrictionAndStress_ValueAndLabel_TwoDistinctBucketsEach()
        {
            var panel = NewBarePanel();

            panel.SetFrictionStress(
                new FrictionGlanceDto { friction_bucket = "light", penalty_active = false },
                new CompressionGlanceDto { stress_bucket = "calm", week_state = "none", forced = false });
            Assert.AreEqual("light", panel.FrictionBucketRendered);
            Assert.AreEqual("calm", panel.StressBucketRendered);
            // The render CAPITALIZES the label ("Light"/"Calm" — FrictionLabel/StressLabel) — a
            // case-INSENSITIVE check on the rendered text, the raw value itself is checked exactly above.
            Assert.IsTrue(panel.RenderedTexts.Any(t => t.IndexOf("light", System.StringComparison.OrdinalIgnoreCase) >= 0));
            Assert.IsTrue(panel.RenderedTexts.Any(t => t.IndexOf("calm", System.StringComparison.OrdinalIgnoreCase) >= 0));

            panel.SetFrictionStress(
                new FrictionGlanceDto { friction_bucket = "overloaded", penalty_active = true },
                new CompressionGlanceDto { stress_bucket = "mounting", week_state = "active", forced = true });
            Assert.AreEqual("overloaded", panel.FrictionBucketRendered);
            Assert.AreEqual("mounting", panel.StressBucketRendered);
            Assert.IsTrue(panel.RenderedTexts.Any(t => t.IndexOf("overloaded", System.StringComparison.OrdinalIgnoreCase) >= 0));
            Assert.IsTrue(panel.RenderedTexts.Any(t => t.IndexOf("mounting", System.StringComparison.OrdinalIgnoreCase) >= 0));
        }

        // C6-F2 (détecteur de cohésion — D5) — la barre Cohesion rend un état nommé "indisponible",
        // ÉPINGLÉ PAR SA VALEUR. Plus l'oracle qui compte les champs citywide de la projection de
        // cohésion (épingle 0) AVEC sa garde de capacité (le MÊME oracle sur heat rend ≥ 1).
        [Test]
        public void C6F2_CohesionDetector_NamedUnavailable_PlusCitywideFieldOracleWithCapacityGuard()
        {
            var panel = NewBarePanel();
            Assert.IsTrue(panel.CohesionDeclaredUnavailable, "Cohesion is EXPLICITLY declared unavailable (a value, not silence)");

            // ⛔ LA GARDE VISE LE TEXTE DE COHÉSION, PAS LE PANNEAU — rouge du créneau du 2026-09-22 (558289a0).
            //    Elle cherchait « Unavailable » dans N'IMPORTE QUEL texte rendu. Le texte de cohésion est français depuis
            //    a4b2afa6 (07/09) ; la garde ne restait verte que dans un MONDE DÉGÉNÉRÉ : un AUTRE texte du panneau portait
            //    le mot (la chaleur, « Heat: Unavailable (…) »). Le jour où la chaleur a été traduite (8166447a), elle a rougi —
            //    elle n'avait jamais regardé la cohésion.
            // ⇒ Le prédicat est d'abord éprouvé sur ce monde dégénéré et sur ses voisins : il doit y être FAUX. C'est la
            //   propriété (texte de cohésion absent, anglais, ou sans l'état nommé ⇒ rouge), pas un commit.
            Assert.IsFalse(CohesionNommeeIndisponible(new[] { "Heat: Unavailable (not requested yet)", "Friction : —" }),
                "monde dégénéré : un AUTRE texte du panneau porte l'état et la cohésion est ABSENTE — le prédicat doit être faux");
            Assert.IsFalse(CohesionNommeeIndisponible(new[] { "Cohesion: Unavailable citywide" }),
                "cohésion en ANGLAIS : le prédicat doit être faux (ruling « i18n partout » : le texte de l'atelier, en français)");
            Assert.IsFalse(CohesionNommeeIndisponible(new[] { "Cohésion : moyenne" }),
                "cohésion rendue SANS l'état nommé : le prédicat doit être faux");
            Assert.IsTrue(CohesionNommeeIndisponible(new[] { "Chaleur : — (x)", "Cohésion : indisponible pour l'ensemble de la ville" }),
                "contrôle positif : le texte de l'atelier satisfait le prédicat");

            // ⛔ AMENDÉ (table 63 v2, 2026-09-26) : « indisponible pour l'ensemble de la ville », écrit en dur au build, était FAUX dès
            //    que la sonde répondait. L'état reste une VALEUR (ci-dessus) ; au build, l'écran ne dit RIEN de la cohésion.
            Assert.IsFalse(panel.RenderedTexts.Any(t => t != null && t.StartsWith("Cohésion")),
                "au build, aucune phrase de cohésion (rien n'a répondu) — vus : [" + string.Join(" | ", panel.RenderedTexts) + "]");

            int cohesionCitywideFields = OrgVitalsPanelController.CountCitywideFields(typeof(CohesionDto));
            Assert.AreEqual(0, cohesionCitywideFields, "CohesionDto has ZERO citywide-named fields (D5: no citywide aggregate exists)");

            int heatCitywideFields = OrgVitalsPanelController.CountCitywideFields(typeof(DistrictHeatDto));
            Assert.GreaterOrEqual(heatCitywideFields, 1,
                "CAPACITY GUARD: the SAME oracle applied to heat finds >= 1 — proves the oracle CAN see a citywide " +
                "field when one exists, so cohesion's 0 is a real absence, not a mistargeted probe");
        }

        /// <summary>Table 63 v2 (2026-09-26) — l'écran dit ce que la sonde a RÉPONDU : 404 ⇒ la phrase de la table (à l'octet) ; 200 et
        /// toute autre erreur ⇒ rien (une cohésion de district n'est pas celle de la ville, D5).</summary>
        [Test]
        public void C6F2b_Cohesion_PasEncoreMesureeSur404Seulement()
        {
            MafiaCleanCity.I18n.I18nCatalog.Oublier();
            var panel = NewBarePanel();
            panel.RendreReponseCohesion(404);
            Assert.IsTrue(panel.RenderedTexts.Contains("Cohésion : pas encore mesurée"), "404 ⇒ la phrase de la table 63, à l'octet");
            foreach (long code in new long[] { 200, 500, 0, 401 })
            {
                panel.RendreReponseCohesion(code);
                Assert.IsFalse(panel.RenderedTexts.Any(t => t != null && t.StartsWith("Cohésion")), $"{code} ⇒ rien");
            }
            Assert.IsTrue(panel.CohesionDeclaredUnavailable, "l'état reste une VALEUR");
        }

        /// <summary>Le texte de COHÉSION du panneau (et lui seul) nomme l'état « indisponible ». Le texte servi par le bundle
        /// (« Cohésion : indisponible (…) ») et le repli de l'atelier commencent tous deux par « Cohésion ».</summary>
        private static bool CohesionNommeeIndisponible(System.Collections.Generic.IEnumerable<string> textes) =>
            textes.Any(t => t != null && t.StartsWith("Cohésion")
                            && t.IndexOf("indisponible", System.StringComparison.OrdinalIgnoreCase) >= 0);

        // C6-F3 (à travers l'enveloppe) — la barre Heat est alimentée par une VRAIE requête sur
        // GET /v1/city/district/:id/heat, lue via payload.data, et le bucket rendu ÉGALE le champ
        // d'agrégat citywide de la réponse (cible : l'égalité valeur reçue/rendue).
        [UnityTest]
        public IEnumerator C6F3_Heat_FedByRealResponse_RenderedBucketEqualsCitywideField()
        {
            string token = null;
            yield return SignUp((t, c) => token = t);

            // Ground truth: an INDEPENDENT raw GET.
            DistrictHeatDto liveHeat = null;
            using (UnityWebRequest req = UnityWebRequest.Get(BaseUrl + "/v1/city/district/16/heat"))
            {
                req.timeout = 10;
                MafiaCleanCity.ClientHttp.Authentifier(req, token);
                yield return req.SendWebRequest();
                Assert.AreEqual(UnityWebRequest.Result.Success, req.result, $"live heat GET failed: {req.error}");
                liveHeat = JsonUtility.FromJson<HeatEnvelope>(req.downloadHandler.text)?.payload?.data;
            }
            Assert.IsNotNull(liveHeat, "ground-truth heat parsed");
            Assert.IsFalse(string.IsNullOrEmpty(liveHeat.citywide_bucket), "ground-truth citywide_bucket present");

            var panel = NewBarePanel();
            yield return panel.FetchHeat(token);
            Assert.IsNull(panel.LastHeatError, $"heat fetch errored: {panel.LastHeatError}");
            Assert.AreEqual(liveHeat.citywide_bucket, panel.HeatBucketRendered,
                "the rendered bucket EQUALS the live citywide_bucket — not merely 'a bar exists'");
            // The render CAPITALIZES the label (HeatLabel) — case-INSENSITIVE check; the exact-value
            // equality just above is what actually proves "rendered == received".
            // ⚠️ AMENDÉ (ruling « i18n partout ») : cette assertion cherchait la valeur BRUTE du
            // bucket (« COLD ») DANS le texte rendu. Ça ne tenait que tant que le libellé était le
            // mot anglais mis en casse de titre — une coïncidence de langue, pas une propriété. Elle
            // lit désormais le RÉSOLVEUR, seul endroit où la correspondance existe, et survit donc à
            // toute traduction future.
            string libelleAttendu = MafiaCleanCity.Shell.HeatBucketResolver.Label(liveHeat.citywide_bucket);
            Assert.IsTrue(panel.RenderedTexts.Any(t => t.IndexOf(libelleAttendu, System.StringComparison.OrdinalIgnoreCase) >= 0),
                $"aucun texte rendu ne porte le libellé « {libelleAttendu} » attendu pour le bucket « {liveHeat.citywide_bucket} »");
        }

        // C6-F4 (la sonde de cohésion, à travers l'enveloppe — refaite en v4) — TROIS pièces :
        //  1. corps de succès EXIGÉ (200 + payload.data) ;
        //  2. scénario dimensionné par un TICK — sans lui, AUCUNE ligne `district_cohesion` (anti-vacuité : on PROUVE
        //     l'état d'avant, pas seulement celui d'après). AMENDÉ (intégration 23/12, lot « froid » du back 67a6a9eb) :
        //     sans ligne, la route répond 200 avec les défauts de colonne, plus RESOURCE_NOT_FOUND. Le code HTTP ne
        //     discrimine plus ; la ligne en base, si ;
        //  3. garde de capacité HTTP — la MÊME sonde sur heat trouve le champ homologue.
        // ⛔ `Timeout(300000)` — 2026-09-22 (créneau 558289a0, décision de l'orchestrateur). Le délai de la requête
        //    `_test/citysim/advance?ticks=2000` a été porté à 240 s le 21/08 (134-135 s mesurés au repos, voir plus bas),
        //    mais le délai par DÉFAUT d'un test Unity est 180 s : c'est le runner qui coupait, à 180 s, avant que la
        //    requête ait pu parler — « Timeout value of 180000 ms was exceeded », game-back à 72 % CPU sous un E2E
        //    parallèle. Le « 240 » ne servait jamais. 300 s > 240 s : si l'avance est trop lente, c'est désormais la
        //    REQUÊTE qui échoue, avec son erreur et son corps dans le message, pas le runner sans rien dire.
        [UnityTest, Timeout(300000)]
        public IEnumerator C6F4_CohesionProbe_SuccessBodyRequired_TickDimensioned_CapacityGuarded()
        {
            string token = null, callsign = null;
            yield return SignUp((t, c) => { token = t; callsign = c; });
            string playerId = SeederSupport.RunDevPsql($"SELECT player_id FROM player WHERE callsign = '{callsign}';");
            Assert.IsTrue(SeederSupport.IsUuid(playerId), $"resolved a real player_id: '{playerId}'");

            var panel = NewBarePanel();

            // ---- piece 2a (anti-vacuity): BEFORE any tick, the route serves the COLD body and NO row exists. ----
            string lignesDeCohesion = $"SELECT count(*) FROM district_cohesion WHERE player_id = '{playerId}';";
            Assert.AreEqual("0", SeederSupport.RunDevPsql(lignesDeCohesion),
                "PRE-TICK: no district_cohesion row for this fresh player — proves the scenario is REALLY " +
                "tick-dimensioned, not vacuously green regardless of state");
            yield return panel.FetchCohesion(token);
            Assert.IsTrue(panel.LastCohesionSucceeded,
                $"PRE-TICK: the cold body is served (200 + payload.data) — errCode was {panel.LastCohesionErrorCode}");
            Assert.AreEqual("0", SeederSupport.RunDevPsql(lignesDeCohesion), "PRE-TICK: the cold read creates no row");

            // ---- dimension the scenario: advance far enough to cross a NIGHTLY boundary (>=1440 in-game
            // minutes) for THIS player, firing every cadence handler — this is what seeds district_cohesion. ----
            using (var req = new UnityWebRequest(
                       BaseUrl + $"/v1/_test/citysim/advance?ticks=2000&player_id={playerId}",
                       UnityWebRequest.kHttpVerbPOST))
            {
                req.uploadHandler = new UploadHandlerRaw(new byte[0]);
                req.downloadHandler = new DownloadHandlerBuffer();
                // 2000 in-game minutes fires EVERY cadence handler crossed (minute/5-min/30-min/12h/
                // nightly/weekly) — genuinely CPU-heavy server-side.
                //
                // AMENDÉ NOMMÉMENT (2026-08-21, en fermant un rouge de suite complète) — l'ancien
                // `120` reposait sur « mesuré à dépasser 30s » (un PLANCHER, pas la vraie durée) et
                // rougissait en ConnectionError/"Request timeout". MESURÉ en isolant la cause
                // (`curl` DIRECT sur `_test/citysim/advance?ticks=2000`, backend AU REPOS — 0% CPU
                // `game-back` avant lancement, 2 joueurs FRAIS indépendants, hors Unity) : 134,2s puis
                // 135,0s — DEUX fois, sur machine calme, l'hypothèse "rouge d'environnement transitoire"
                // est donc RÉFUTÉE (le socle demande justement cette preuve avant de conclure) : la
                // route dépasse DÉJÀ 120s à vide, ce n'est pas de la contention passagère. `120` était
                // trop court pour ce que l'opération coûte RÉELLEMENT aujourd'hui (dérive plausible :
                // volume de données accumulé sur la stack dev partagée, longue durée de vie). Porté à
                // `240` — ~1,8× la pire mesure mesurée, marge pour une exécution sous charge réelle de
                // gate (plusieurs conteneurs actifs), sans changer la route elle-même (`_test`-only,
                // jamais un chemin joueur — R9.3 n'est pas concerné).
                req.timeout = 240;
                yield return req.SendWebRequest();
                Assert.AreEqual(UnityWebRequest.Result.Success, req.result,
                    $"citysim advance failed: {req.error} ({req.downloadHandler?.text})");
            }

            // ---- piece 1 (corps de succès EXIGÉ) + piece 2b: AFTER the tick, the rows exist AND a success body. ----
            Assert.AreNotEqual("0", SeederSupport.RunDevPsql(lignesDeCohesion), "POST-TICK: the nightly tick seeded district_cohesion");
            yield return panel.FetchCohesion(token);
            Assert.IsTrue(panel.LastCohesionSucceeded,
                $"POST-TICK: the cohesion route now SUCCEEDS (200 + payload.data) — errCode was {panel.LastCohesionErrorCode}");
            Assert.IsNotNull(panel.LastCohesionFetch, "cohesion parsed through payload.data");
            Assert.IsFalse(string.IsNullOrEmpty(panel.LastCohesionFetch.cohesion_state), "cohesion_state populated");

            // ---- piece 3 (garde de capacité) — the SAME oracle, reused (design: "la MÊME sonde"). ----
            Assert.AreEqual(0, OrgVitalsPanelController.CountCitywideFields(typeof(CohesionDto)));
            Assert.GreaterOrEqual(OrgVitalsPanelController.CountCitywideFields(typeof(DistrictHeatDto)), 1);
        }
    }
}
