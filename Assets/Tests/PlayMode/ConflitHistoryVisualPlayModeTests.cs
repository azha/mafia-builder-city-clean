using System.Collections;
using System.IO;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Operational.Tests
{
    /// <summary>Capture déterministe du cadre 63 : l'historique d'une famille, chaque envoi avec son axe et son rang servis,
    /// et l'homme quand il est servi.</summary>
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
        public IEnumerator Capture_Historique_Deterministe()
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
                        Envoi("r4", "contested", "low", "medium", "Lt. Kest", 4, "infrastructure"),
                        Envoi("r3", "hold", "low", "medium", null, 3, "finance"),
                        Envoi("r2", "advance", "medium", "medium", null, 2, "intel"),
                        Envoi("r1", "breakthrough", "high", "medium", null, 1, "muscle"),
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
            foreach (var (id, ligne, sous) in new[]
            {
                ("r4", "Leurs installations", "Coup n°4 · Lt. Kest"), ("r3", "Leur argent", "Coup n°3"),
                ("r2", "Leurs informateurs", "Coup n°2"), ("r1", "Leurs gros bras", "Coup n°1"),
            })
            {
                Transform qui = GameObject.Find("Historique_" + id).transform.Find("Qui");
                Assert.AreEqual(ligne, qui.Find("Libelle").GetComponent<TextMeshProUGUI>().text, id);
                Assert.AreEqual(sous, qui.Find("SousLigne").GetComponent<TextMeshProUGUI>().text, id);
            }

            // Juge r9 A1/A2 : les caractères RENDUS du titre et des noms sortent de la sérif, et le titre est crème.
            foreach (Transform t in new[] { Texte(racine, "SectionTitre"), GameObject.Find("Rentre_r4").transform.Find("Qui/Lieutenant"),
                                            GameObject.Find("Historique_r4").transform.Find("Qui/Libelle") })
            {
                TextMeshProUGUI tmp = t.GetComponent<TextMeshProUGUI>();
                tmp.ForceMeshUpdate();
                // `.entete h3` et `.env .q b` sont gras : TMP rend la face « -Bold » de la même sérif, pas l'asset maigre.
                Assert.AreEqual(MafiaCleanCity.Theme.DesignTokens.Current.hudSerifFont.name.Replace(" SDF", "-Bold SDF"),
                    tmp.textInfo.characterInfo[0].fontAsset.name, t.name);
            }
            yield return Capturer(racine, "Assets/Screenshots/conflit_historique_deterministe.png", RangeeEtTitrePeints);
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

        private static Transform Texte(GameObject racine, string nom)
        {
            foreach (Transform t in racine.GetComponentsInChildren<Transform>(true))
                if (t.name == nom) return t;
            Assert.Fail(nom + " absent");
            return null;
        }

        // EFFET (juge r9 A2/A7), sur les pixels rendus : l'encre du titre est chaude (bleu nettement sous le rouge) ; la rangée
        // d'historique porte un liseré plus clair que son fond, et son coin est arrondi (le fond bleu n'y est pas).
        private static void RangeeEtTitrePeints(Texture2D tex, Camera cam)
        {
            // A5 : aucune puce d'axe ne passe à la ligne au milieu d'un mot.
            foreach (string axe in ConflitResolvers.Axes)
            {
                TextMeshProUGUI mot = GameObject.Find("Axe_" + axe).transform.Find("Mot").GetComponent<TextMeshProUGUI>();
                mot.ForceMeshUpdate();
                for (int i = 1; i < mot.textInfo.lineCount; i++)
                {
                    int debut = mot.textInfo.lineInfo[i].firstCharacterIndex;
                    Assert.IsTrue(char.IsWhiteSpace(mot.textInfo.characterInfo[debut - 1].character), $"{axe} : mot coupé « {mot.text} »");
                }
            }
            // C11 : le coût et la chaleur sur une même ligne, côte à côte.
            Assert.Greater(GameObject.Find("Chaleur").transform.position.x, GameObject.Find("Cout").transform.position.x);
            Assert.AreEqual(GameObject.Find("Cout").transform.position.y, GameObject.Find("Chaleur").transform.position.y, 0.5f);

            RectInt titre = Boite(cam, Texte(GameObject.Find("ConflitRoot"), "SectionTitre"));
            Color32 encre = default;
            for (int y = titre.yMin; y < titre.yMax; y++)
                for (int x = titre.xMin; x < titre.xMin + titre.width / 2; x++)
                {
                    Color32 c = tex.GetPixel(x, y);
                    if (c.r > encre.r) encre = c;
                }
            Assert.Greater((int)encre.r, 200, "titre de section non peint");
            Assert.Greater(encre.r - encre.b, 25, "titre de section : crème, pas blanc froid");

            RectInt r = Boite(cam, GameObject.Find("Historique_r4").transform);
            int milieu = Mathf.RoundToInt(r.center.y);
            Color32 lisere = tex.GetPixel(r.xMin + 1, milieu), fond = tex.GetPixel(r.xMin + 16, milieu), coin = tex.GetPixel(r.xMin + 1, r.yMin + 1);
            Assert.Greater((int)lisere.r, fond.r + 12, "rangée sans liseré");
            Assert.Less((int)coin.b, fond.b - 8, "rangée à coins carrés");
        }

        private static RectInt Boite(Camera cam, Transform t)
        {
            var coins = new Vector3[4];
            ((RectTransform)t).GetWorldCorners(coins);
            Vector2 a = RectTransformUtility.WorldToScreenPoint(cam, coins[0]);
            Vector2 b = RectTransformUtility.WorldToScreenPoint(cam, coins[2]);
            return new RectInt(Mathf.RoundToInt(a.x), Mathf.RoundToInt(a.y), Mathf.RoundToInt(b.x - a.x), Mathf.RoundToInt(b.y - a.y));
        }

        private static IEnumerator Capturer(GameObject racine, string chemin, System.Action<Texture2D, Camera> mesurer = null)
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
            MafiaCleanCity.Tests.LangueDeCapture.VerifierLaLangue(MafiaCleanCity.Tests.Langue.Fr, chemin);
            File.WriteAllBytes(chemin, tex.EncodeToPNG());
            MafiaCleanCity.Shell.Tests.CaptureSousShell.PlancherDEncre(tex, chemin);
            mesurer?.Invoke(tex, cam);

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

        private static EngagementDto Envoi(string id, string issue, string cout, string chaleur, string lieutenant,
                                           int rang, string axe)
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
                strike_index = rang,
                target_axis_i18n = new AxeI18nDto { key = "conflit.axe." + axe },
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
