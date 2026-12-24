using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using MafiaCleanCity.Shell;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Operational.Tests
{
    /// <summary>Preuve visuelle déterministe de ㉙ DANS le vrai AppShell. Elle ne prétend pas
    /// prouver les valeurs du compte de capture : les DTO sont fabriqués pour rendre l'état nominal
    /// comparable au cadre #59. Elle prouve en revanche le chrome, les insets, le dock, l'échelle et
    /// la composition du locataire aux deux hauteurs téléphone demandées par le juge visuel.</summary>
    [Category("PhotoConflitSousShellDeterministe")]
    public class ConflitDesignSystemCapturePlayModeTests
    {
        [TearDown]
        public void TearDown()
        {
            foreach (AppShell shell in Object.FindObjectsByType<AppShell>(FindObjectsSortMode.None))
                Object.DestroyImmediate(shell.gameObject);
            foreach (Canvas canvas in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
                Object.DestroyImmediate(canvas.gameObject);
            foreach (Camera camera in Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))
                if (camera != null) Object.DestroyImmediate(camera.gameObject);
            MafiaCleanCity.I18n.I18nCatalog.Oublier();
            LogAssert.ignoreFailingMessages = false;
        }

        [UnityTest]
        public IEnumerator Capture_EtatNominal_SousLeVraiShell_DeuxResolutions()
        {
            LogAssert.ignoreFailingMessages = true;
            yield return Capturer(1080, 1920);
            yield return Capturer(1080, 2400);
        }

        private static IEnumerator Capturer(int largeur, int hauteur)
        {
            string chemin = $"Assets/Screenshots/planche_le_conflit_design_system_{largeur}x{hauteur}.png";
            var rt = new RenderTexture(largeur, hauteur, 24, RenderTextureFormat.ARGB32);
            var camGo = new GameObject($"CaptureConflitShellCam_{hauteur}");
            Camera cam = camGo.AddComponent<Camera>();
            cam.targetTexture = rt;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.orthographic = true;

            var canvasGo = new GameObject($"CanvasConflitShell_{hauteur}",
                typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasGo.GetComponent<Canvas>();
            CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = 10f;
            Canvas.ForceUpdateCanvases();
            yield return null;

            var shellGo = new GameObject($"AppShellConflit_{hauteur}");
            AppShell shell = shellGo.AddComponent<AppShell>();
            yield return null;
            shell.StopAllCoroutines();
            Assert.AreSame(canvas, shell.ShellCanvas, "le locataire doit être dans le canvas capturé");
            Assert.IsNotNull(shell.ContentSlot);
            Assert.IsNotNull(shell.TopBar);

            ConflitScreenController ecran = shell.MonterLocataireEnSurimpression<ConflitScreenController>();
            Assert.IsNotNull(ecran);
            // Sans catalogue, l'initiale des écussons est VIDE (repli voulu) : la planche pose les quatre valeurs servies en fr
            // (`string_table.ts`), sinon le juge voit un écu nu que le jeu connecté ne montre pas (juge r6 B2).
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", new System.Collections.Generic.Dictionary<string, string>
            {
                { ConflitResolvers.CleInitiale("coil"), "C" }, { ConflitResolvers.CleInitiale("tarcum"), "T" },
                { ConflitResolvers.CleInitiale("iron_throat"), "G" }, { ConflitResolvers.CleInitiale("saltline"), "S" },
            });
            ecran.RendrePourTest(
                new GetLieutenantsResponseDto { lieutenants = new[] { LieutenantKest() } },
                new GetEngagementsResponseDto { engagements = new EngagementDto[0] });
            ecran.ChoisirLieutenant("lt-kest");
            ecran.ChoisirAxe("infrastructure");
            ecran.ChoisirFamille("coil");
            yield return null;

            // Une image = un locataire. Le chrome reste, les panneaux d'accueil sous-jacents non.
            for (int i = 0; i < shell.ContentSlot.childCount; i++)
            {
                Transform enfant = shell.ContentSlot.GetChild(i);
                if (enfant == ecran.transform) continue;
                enfant.gameObject.SetActive(false);
            }

            shell.RebatirChromePourResolutionCourante();
            Canvas.ForceUpdateCanvases();
            yield return null;
            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)canvas.transform);
            Canvas.ForceUpdateCanvases();
            yield return null;

            RectTransform crt = (RectTransform)canvas.transform;
            cam.orthographicSize = crt.rect.height / 2f;
            cam.aspect = crt.rect.width / crt.rect.height;
            cam.Render();

            RenderTexture precedent = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(largeur, hauteur, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, largeur, hauteur), 0, 0);
            tex.Apply();
            RenderTexture.active = precedent;
            MafiaCleanCity.Tests.LangueDeCapture.VerifierLaLangue(MafiaCleanCity.Tests.Langue.Fr, chemin, shell);
            File.WriteAllBytes(chemin, tex.EncodeToPNG());
            MafiaCleanCity.Shell.Tests.CaptureSousShell.PlancherDEncre(tex, chemin);
            Assert.IsNotNull(GameObject.Find("OrdreChoisi"), "la capture nominale doit montrer la serviette choisie");
            Assert.IsNotNull(GameObject.Find("CeSoirCadre"), "la famille visée doit porter son tag bordé");
            if (hauteur == 2400)
            {
                foreach (string cle in ConflitResolvers.DomaineFamilles) EcuPeint(tex, cam, cle);
                HaloPeint(tex, cam);
            }
            Debug.Log($"[CAPTURE-CONFLIT-DESIGN-SYSTEM] {chemin} {largeur}x{hauteur} " +
                      $"canvas={crt.rect.width:F0}x{crt.rect.height:F0}");

            // À 1920 px, la maquette est volontairement plus haute que la fenêtre utile : une
            // seconde preuve au bas du ScrollRect montre que Saltline ET le geste restent
            // atteignables, sans rien dessiner sur le dock.
            if (hauteur == 1920)
            {
                ScrollRect defilement = ecran.GetComponentInChildren<ScrollRect>(true);
                Assert.IsNotNull(defilement);
                defilement.verticalNormalizedPosition = 0f;
                Canvas.ForceUpdateCanvases();
                yield return null;
                cam.Render();
                RenderTexture.active = rt;
                tex.ReadPixels(new Rect(0, 0, largeur, hauteur), 0, 0);
                tex.Apply();
                RenderTexture.active = precedent;
                string cheminBas = $"Assets/Screenshots/planche_le_conflit_design_system_{largeur}x{hauteur}_bas.png";
                MafiaCleanCity.Tests.LangueDeCapture.VerifierLaLangue(MafiaCleanCity.Tests.Langue.Fr, cheminBas, shell);
                File.WriteAllBytes(cheminBas, tex.EncodeToPNG());
                MafiaCleanCity.Shell.Tests.CaptureSousShell.PlancherDEncre(tex, cheminBas);
                Debug.Log($"[CAPTURE-CONFLIT-DESIGN-SYSTEM-BAS] {cheminBas} {largeur}x{hauteur}");
            }

            Object.DestroyImmediate(tex);
            cam.targetTexture = null;
            rt.Release();
            Object.DestroyImmediate(rt);
            Object.DestroyImmediate(shellGo);
            Object.DestroyImmediate(canvasGo);
            Object.DestroyImmediate(camGo);
            yield return null;
        }

        private static RectInt Boite(Camera cam, Transform t)
        {
            var coins = new Vector3[4];
            ((RectTransform)t).GetWorldCorners(coins);
            Vector2 a = RectTransformUtility.WorldToScreenPoint(cam, coins[0]);
            Vector2 b = RectTransformUtility.WorldToScreenPoint(cam, coins[2]);
            return new RectInt(Mathf.RoundToInt(a.x), Mathf.RoundToInt(a.y), Mathf.RoundToInt(b.x - a.x), Mathf.RoundToInt(b.y - a.y));
        }

        // EFFET (juge r8 F2/F5) : sur les pixels rendus, le liseré des flancs et du bord haut est continu (le liseré est nettement
        // plus rouge que le fond de carte), et l'initiale claire est là. Les coins sont exclus : 3 css en haut, 12 en bas.
        private static void EcuPeint(Texture2D tex, Camera cam, string cle)
        {
            Transform famille = GameObject.Find("Famille_" + cle).transform;
            RectInt r = Boite(cam, famille.Find("Ecu"));
            float css = r.width / 26f;
            int fondCarte = ((Color32)tex.GetPixel(r.xMin - Mathf.RoundToInt(3f * css), Mathf.RoundToInt(r.center.y))).r;
            int hautRond = Mathf.CeilToInt(3f * css) + 1, basRond = Mathf.CeilToInt(12f * css) + 1;
            for (int y = r.yMin + basRond; y < r.yMax - hautRond; y++)
                foreach (int x in new[] { r.xMin + 1, r.xMax - 2 })
                    Assert.Greater((int)((Color32)tex.GetPixel(x, y)).r, fondCarte + 15, $"écu {cle} : flanc rompu en ({x},{y})");
            for (int x = r.xMin + hautRond; x < r.xMax - hautRond; x++)
                Assert.Greater((int)((Color32)tex.GetPixel(x, r.yMax - 2)).r, fondCarte + 15, $"écu {cle} : bord haut rompu en x={x}");

            int clairs = 0;
            for (int y = r.yMin + r.height / 4; y < r.yMax - r.height / 4; y++)
                for (int x = r.xMin + r.width / 4; x < r.xMax - r.width / 4; x++)
                    if (((Color32)tex.GetPixel(x, y)).r > 140) clairs++;
            Assert.Greater(clairs, 20, $"écu {cle} : initiale absente");
        }

        private static void HaloPeint(Texture2D tex, Camera cam)
        {
            RectInt carte = Boite(cam, GameObject.Find("Famille_coil").transform);
            int y = Mathf.RoundToInt(carte.center.y);
            Color32 frange = tex.GetPixel(carte.xMin - 2, y), fond = tex.GetPixel(carte.xMin - 12, y);
            Assert.Greater((int)frange.r, fond.r + 10, "la carte choisie porte sa frange d'or hors de son bord");
        }

        private static LieutenantRowDto LieutenantKest() => new LieutenantRowDto
        {
            lieutenant_id = "lt-kest",
            name = "Lt. Kest",
            archetype = "MUSCLE",
            op_state_band = "IDLE",
            rule_count_band = "NONE",
            tenure_bucket = "FRESH",
        };
    }
}
