using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Operational.Tests
{
    /// <summary>Capture déterministe du cadre 63 : l'historique d'une famille est visible sans inventer
    /// de rang tant que `strike_index` n'est pas servi par le back.</summary>
    [Category("PhotoConflitDeterministe")]
    public class ConflitHistoryVisualPlayModeTests
    {
        private GameObject host;

        [TearDown]
        public void TearDown()
        {
            GameObject racine = GameObject.Find("ConflitRoot");
            while (racine != null) { Object.DestroyImmediate(racine); racine = GameObject.Find("ConflitRoot"); }
            if (host != null) Object.DestroyImmediate(host);
            MafiaCleanCity.I18n.I18nCatalog.Oublier();
        }

        [UnityTest]
        public IEnumerator Capture_HistoriqueSansRang_Deterministe()
        {
            host = new GameObject("ConflitHistoryVisualProbe", typeof(RectTransform));
            ConflitScreenController ecran = host.AddComponent<ConflitScreenController>();
            ChargerLesInitiales();
            ecran.RendrePourTest(
                new GetLieutenantsResponseDto { lieutenants = new[] { LieutenantKest() } },
                new GetEngagementsResponseDto
                {
                    engagements = new[]
                    {
                        Envoi("r4", "contested", "low", "medium", "Lt. Kest"),
                        Envoi("r3", "hold", "low", "medium", null),
                        Envoi("r2", "advance", "medium", "medium", null),
                        Envoi("r1", "breakthrough", "high", "medium", null),
                    },
                });
            yield return null;

            GameObject racine = GameObject.Find("ConflitRoot");
            Assert.IsNotNull(racine);
            Assert.AreEqual(4, CompterNoms(racine.transform, "Historique_r"));
            Assert.IsNotNull(GameObject.Find("Rentre_r4").transform.Find("Avatar/Buste"));
            Assert.IsNotNull(GameObject.Find("Rentre_r4").transform.Find("DroiteCadre"));
            Assert.IsNull(GameObject.Find("Historique_r4").transform.Find("Avatar"),
                "les lignes d'historique ne répètent pas le portrait du dernier retour");
            Assert.AreEqual(new Color32(0x24, 0x1c, 0x11, 0xff),
                (Color32)GameObject.Find("YRetourner").GetComponent<Image>().color,
                "le geste actif est sombre au filet laiton, jamais un aplat jaune");
            foreach (string texte in ecran.RenderedTexts)
                StringAssert.DoesNotContain("Coup n°", texte);

            yield return Capturer(racine, "Assets/Screenshots/conflit_historique_sans_rang_deterministe.png");
        }

        [UnityTest]
        public IEnumerator Capture_CoupChoisi_Deterministe()
        {
            host = new GameObject("ConflitCoupVisualProbe", typeof(RectTransform));
            ConflitScreenController ecran = host.AddComponent<ConflitScreenController>();
            ChargerLesInitiales();
            ecran.RendrePourTest(
                new GetLieutenantsResponseDto { lieutenants = new[] { LieutenantKest() } },
                new GetEngagementsResponseDto { engagements = new EngagementDto[0] });
            yield return null;

            ecran.ChoisirLieutenant("lt-kest");
            ecran.ChoisirAxe("infrastructure");
            ecran.ChoisirFamille("coil");
            yield return null;

            GameObject racine = GameObject.Find("ConflitRoot");
            Assert.IsNotNull(racine);
            Assert.IsTrue(ecran.EnvoiPossible);
            CollectionAssert.IsSubsetOf(new[] { "C", "T", "G", "S" }, ecran.RenderedTexts, "les quatre écus portent leur initiale");
            CollectionAssert.Contains(ecran.RenderedTexts,
                "On envoie Lt. Kest chez La Coil, sur leurs installations.");
            Assert.IsNotNull(GameObject.Find("OrdreChoisi").transform.Find("Ligne/Avatar/Buste"),
                "la fiche papier porte le portrait du lieutenant choisi");
            Assert.AreSame(MafiaCleanCity.Theme.DesignTokens.Current.hudSerifFont,
                GameObject.Find("PhraseDEnvoi").GetComponent<TMPro.TextMeshProUGUI>().font,
                "l'ordre résumé emploie la serif de la maquette");
            Assert.AreEqual(MafiaCleanCity.Tests.ValeurAttendue.Cle("conflit.bloc.ce_soir", "En cours"), GameObject.Find("CeSoir").GetComponent<TMPro.TextMeshProUGUI>().text);   // table 80
            yield return Capturer(racine, "Assets/Screenshots/conflit_coup_choisi_deterministe.png");
        }

        // Sans catalogue, l'initiale des écussons est VIDE (repli voulu) : la planche montrait des écus nus (juge r8 F5).
        private static void ChargerLesInitiales() =>
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", new System.Collections.Generic.Dictionary<string, string>
            {
                { ConflitResolvers.CleInitiale("coil"), "C" }, { ConflitResolvers.CleInitiale("tarcum"), "T" },
                { ConflitResolvers.CleInitiale("iron_throat"), "G" }, { ConflitResolvers.CleInitiale("saltline"), "S" },
            });

        private static IEnumerator Capturer(GameObject racine, string chemin)
        {
            Canvas canvas = racine.GetComponentInParent<Canvas>();
            RenderMode modeAvant = canvas.renderMode;
            Camera cameraAvant = canvas.worldCamera;
            float planAvant = canvas.planeDistance;
            var rt = new RenderTexture(1080, 2400, 24, RenderTextureFormat.ARGB32);
            var camGo = new GameObject("CaptureCamConflitDeterministe");
            var cam = camGo.AddComponent<Camera>();
            cam.targetTexture = rt;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.orthographic = true;
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = 10f;
            Canvas.ForceUpdateCanvases();
            yield return null;
            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)racine.transform);
            Canvas.ForceUpdateCanvases();
            yield return null;
            RectTransform crt = (RectTransform)canvas.transform;
            cam.orthographicSize = crt.rect.height / 2f;
            cam.aspect = crt.rect.width / crt.rect.height;
            cam.Render();

            RenderTexture precedent = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(1080, 2400, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1080, 2400), 0, 0);
            tex.Apply();
            RenderTexture.active = precedent;
            File.WriteAllBytes(chemin, tex.EncodeToPNG());
            MafiaCleanCity.Shell.Tests.CaptureSousShell.PlancherDEncre(tex, chemin);

            canvas.renderMode = modeAvant;
            canvas.worldCamera = cameraAvant;
            canvas.planeDistance = planAvant;
            Object.DestroyImmediate(tex);
            cam.targetTexture = null;
            rt.Release();
            Object.DestroyImmediate(rt);
            Object.DestroyImmediate(camGo);
        }

        private static LieutenantRowDto LieutenantKest()
        {
            return new LieutenantRowDto
            {
                lieutenant_id = "lt-kest", name = "Lt. Kest", archetype = "MUSCLE",
                op_state_band = "IDLE", rule_count_band = "NONE", tenure_bucket = "FRESH",
            };
        }

        private static EngagementDto Envoi(string id, string issue, string cout, string chaleur, string lieutenant)
        {
            return new EngagementDto
            {
                engagement_id = id,
                target_rival_key = "tarcum",
                target_rival_name_i18n = new RivalNomI18nDto
                {
                    key = "game.fiction.rival.name",
                    @params = new RivalNomParamsDto { nom = "Tarcum" },
                },
                status = "resolved",
                outcome_bucket = issue,
                friction_consumed_bucket = cout,
                heat_increment_bucket = chaleur,
                lieutenant = lieutenant == null ? null : new EngagementLieutenantDto { id = "lt-kest", name = lieutenant },
            };
        }

        private static int CompterNoms(Transform racine, string prefixe)
        {
            int n = 0;
            foreach (Transform t in racine.GetComponentsInChildren<Transform>(true))
                if (t.name.StartsWith(prefixe)) n++;
            return n;
        }
    }
}
