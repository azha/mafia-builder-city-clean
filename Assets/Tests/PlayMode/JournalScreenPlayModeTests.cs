using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.TestTools;
using MafiaCleanCity.Operational;
using MafiaCleanCity.Tests;   // SeederSupport.SafeCallsign
using MafiaCleanCity.Theme;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Operational.Tests
{
    /// <summary>screen_c1 « Journal » — squelette de suite généré par Tools/nouvel-ecran.py.
    ///
    /// ⛔ CE QUE CE SQUELETTE COUVRE : le montage structurel (CanvasRenderer, MaskableGraphic) et
    /// la capture pour le juge visuel. ⛔ CE QU'IL NE COUVRE PAS, et c'est // MÉTIER ICI partout
    /// où il manque : le PARCOURS joueur qui atteint cet écran (doctrine 4-couches, `CLAUDE.md`
    /// § « quatre couches ») — signup → `session/open` → la route, jamais un seed SQL sans le
    /// dire dans le nom du test. Le patron complet est `ReputationScreenPlayModeTests` (㊲,
    /// `pilote-B`) : `OuvrirJoueurFrais()` (signup + `session/close` défensif + lecture d'un
    /// lieutenant du kit de départ) — à adapter ici selon ce que `GetNewsFeed` exige
    /// réellement comme précondition.</summary>
    // ⛔ `ScreenC1` est posée TEST PAR TEST, pas sur la classe (lot de classe du 2026-09-24) : posée sur la classe, elle emportait la
    // capture (Cliche…) avec l'écran — une capture exige l'identité de capture et écrit des PNG. La capture ne porte que sa catégorie.
    public class JournalScreenPlayModeTests
    {
        // ⛔ TD-576, CLASSE « CATALOGUE » (2026-09-23) — cette classe charge le catalogue i18n (directement, ou en montant un
        // écran / le shell / la scène du build qui l'amorce) et ne le rendait JAMAIS : global statique, il passait à la classe
        // suivante. Mesuré : le 1er cas d'`ArchetypeServi_…` a hérité d'un bundle réel laissé en amont. Rendu à chaque test ;
        // la garde de sortie de MafiaCI nomme toute classe qui le laisserait encore chargé.
        [TearDown] public void OublierLeCatalogue() { MafiaCleanCity.I18n.I18nCatalog.Oublier(); MafiaCleanCity.I18n.I18nCatalog.LeverLEpingle(); MafiaCleanCity.I18n.I18nCatalog.LocaleVoulue = "en"; }

        // Captures sur le vrai bundle, déclarées `Fr` : la classe épingle `fr` (lue dans `Amorcer`, l'épingle survit au boot).
        [SetUp] public void EpinglerLeFrancais() => MafiaCleanCity.I18n.I18nCatalog.EpinglerLaLangue("fr");

        private GameObject hostGo;
        private GameObject canvasCapture;
        private int seq;

        [TearDown]
        public void TearDown()
        {
            MafiaCleanCity.CityMap.DemoIdentityResolver.SortirModeCapture(GetType().Name);   // mode capture levé en fin de test (voie 1, 22/09)
            GameObject reste = GameObject.Find("JournalRoot");
            while (reste != null) { Object.DestroyImmediate(reste); reste = GameObject.Find("JournalRoot"); }
            if (hostGo != null) Object.Destroy(hostGo);
            hostGo = null;
            if (canvasCapture != null) Object.Destroy(canvasCapture);
            canvasCapture = null;
        }

        /// <summary>La racine RÉELLE de l'écran n'est PAS `hostGo` : hors shell, le contrôleur
        /// découvre un Canvas et bâtit dessous (patron ㊲, ligne pour ligne). Chercher
        /// `hostGo.GetComponentsInChildren` rendrait ZÉRO en silence.</summary>
        private GameObject RacineEcran()
        {
            GameObject r = GameObject.Find("JournalRoot");
            Assert.IsNotNull(r, "JournalRoot introuvable : le contrôleur n'a pas construit sa " +
                                "mise en page (ni sous mountParent, ni sous un Canvas découvert)");
            return r;
        }

        private JournalScreenController MonterEcran()
        {
            hostGo = new GameObject("JournalScreen", typeof(RectTransform));
            var ecran = hostGo.AddComponent<JournalScreenController>();
            return ecran;
        }

        // ═══ 1. GARDE STRUCTURELLE — ne lit aucun pixel, ne dépend d'aucune résolution ═══════

        /// <summary>⛔ TOUT `Graphic` PORTE SON `CanvasRenderer`, et TOUT Graphic sous ce fond
        /// est `MaskableGraphic` (donc masquable par un futur `Mask` parent) — patron ㊲, garde
        /// structurelle AVANT toute garde de valeur (c'est celle qui a fermé la classe
        /// "occlusion par fratrie" en 12 lignes là où 4 tours de gardes pixel n'y voyaient rien).
        ///
        /// ⚠️ Anti-vacuité : `AddComponent<JournalScreenController>()` seul construit déjà le
        /// fond de `BuildLayout()` (appelé depuis `Awake()`), donc CETTE garde mord même sur le
        /// squelette non rempli — au moins 1 Graphic (le fond). Une fois le MÉTIER ICI de
        /// `BuildLayout()` rempli, relever le plancher `Assert.Greater(comptes, 1, ...)` vers une
        /// valeur qui reflète le contenu réel (㊲ l'a posé à 10).</summary>
        [UnityTest]
        [Category("ScreenC1")]
        public IEnumerator ScreenC1S1_ToutGraphic_PorteSonCanvasRenderer()
        {
            MonterEcran();
            yield return null;   // laisser Awake()/BuildLayout() s'exécuter

            var sansRenderer = new List<string>();
            var nonMaskable = new List<string>();
            int comptes = 0;
            foreach (Graphic g in RacineEcran().GetComponentsInChildren<Graphic>(true))
            {
                comptes++;
                if (g.GetComponent<CanvasRenderer>() == null) sansRenderer.Add(g.name);
                if (!(g is MaskableGraphic)) nonMaskable.Add(g.name);
            }

            Assert.Greater(comptes, 0,
                "0 Graphic dans l'arbre — l'écran n'a pas été construit, la garde suivante " +
                "serait vraie À VIDE");
            Assert.IsEmpty(sansRenderer,
                "des Graphic sans CanvasRenderer ne dessinent RIEN, en silence : " +
                string.Join(", ", sansRenderer));
            Assert.IsEmpty(nonMaskable,
                "des Graphic non-MaskableGraphic ignoreraient tout Mask parent (un `Graphic` nu " +
                "dérivé sur mesure, jamais `UnityEngine.UI.Image`/`TextMeshProUGUI`) : " +
                string.Join(", ", nonMaskable));
        }

        // ═══ 2. CAPTURE pour le juge visuel ⊥ — deux résolutions ══════════════════════════════

        /// <summary>Patron ㊲ (`CapturerA`) : bascule le Canvas en `ScreenSpaceCamera` sur une
        /// `RenderTexture` de la taille CIBLE (le batchmode reste bloqué à 640 de large — capturer
        /// une résolution qu'on n'a pas passe par la caméra, pas par `-screen-width`), reconstruit
        /// le layout APRÈS la bascule (sinon on photographie une géométrie calculée pour 640), et
        /// cadre l'ortho sur le rect RÉEL du canvas (pas sur la résolution demandée : le
        /// CanvasScaler change les unités).
        ///
        /// ⚠️ `Canvas.scaleFactor` lu la frame de la création rend 1,0 — plausible et faux, d'où
        /// les `yield return null` avant tout rendu.</summary>
        // ⛔⛔ LA CATÉGORIE GÉNÉRIQUE DES CAPTURES ÉTAIT CODÉE EN DUR ICI, et ce gabarit produit les 46
        /// écrans restants. Deux défauts d'un coup, à chaque écran généré :
        /// (a) la capture n'était adressable QUE par `Capture`, donc pas isolable de ses soeurs ;
        /// (b) `Capture` fait SIGSEGV dans le pilote Mesa (mesuré dans ce dépôt), donc la seule
        ///     demande qui l'atteignait est aussi celle qui tue le run.
        /// ⇒ Une capture livrée par ce gabarit était **armée et injoignable** — exactement le
        ///   défaut que le chantier joignabilité ferme côté ÉCRANS, ici côté TESTS.
        /// ⚠️ Et le préfixe est `Photo`, pas `Capture` : le filtre d'Unity matche par PRÉFIXE, donc
        ///   `Capture<Ecran>` serait emporté par une demande de `Capture` — le piège qui a mordu
        ///   trois sessions le 2026-09-02 (`["HUD"]`→`HUDv31`, `["CaptureDetail"]`→
        ///   `CaptureDetailMutant`, et ma propre série de noms, refusée par ma propre garde).
        [UnityTest, Category("ClicheC1")]
        public IEnumerator ScreenC1C1_CapturerPourLeJugeVisuel_DeuxResolutions()
        {
            // ⛔⛔ ON SE CONNECTE AU COMPTE SERVI. Cette suite ne s'authentifiait PAS : l'écran
            // était monté sans jeton, `Amorcer()` sortait aussitôt, et la capture photographiait
            // un écran JAMAIS CHARGÉ. Mesuré le 2026-09-04 : 12 des 17 suites de capture de ce
            // dépôt étaient dans ce cas.
            // ★ *Une capture ne mesure pas l'écran : elle mesure l'écran ET le monde qu'on lui a
            //   donné.* Sans données, « cassé » et « correctement vide » rendent la MÊME image.
            // ⚠️ La garde anti-vacuité ci-dessous restait donc satisfaite par la coquille : elle
            //    vérifiait qu'il Y A du texte, sur un écran qui n'avait rien à dire.
            var auth = new MafiaCleanCity.CityMap.AuthClient { BaseUrl = MafiaCleanCity.AdresseDuBack.Url };
            string token = null, err = null;
            // ⛔⛔ LE COMPTE PHOTOGRAPHIÉ VIENT DE LA CAMPAGNE, PLUS D'UN LITTÉRAL. Cette suite
            //    SÈME un compte et en PHOTOGRAPHIE un autre — ce qui n'était pas distinguable tant
            //    qu'un seul nom (`MAFIA_DEMO_IDENTIFIER`) désignait les deux (TD-642/647). Depuis
            //    que le seeder a sa propre variable, le littéral figeait la capture sur le compte
            //    de SEMIS : mesuré le 2026-09-06, `operational_demo` porte **0 lieutenant** quand
            //    le compte de capture en porte 3 — la précondition échouait donc à raison, sur le
            //    mauvais compte. *Une capture doit vérifier le compte qu'elle PHOTOGRAPHIE.*
            //    La paire est EXIGÉE, pas repliée : sans elle la planche montrerait un autre monde
            //    sans que rien dans l'image ne le dise (garde partagée, `CaptureSousShell`).
            var (idCapture, mdpCapture) = MafiaCleanCity.Shell.Tests.CaptureSousShell.IdentiteDeCaptureOuEchoue("screen_c1");
            yield return auth.SignIn(idCapture, mdpCapture,
                                     t => token = t, e => err = e);
            Assert.IsNull(err, $"connexion au compte de démo échouée : {err}");
            // garde d'EFFET (étape 8 du runbook, décision de l'orchestrateur du 22/09 : CONFORME partout) — `GET /v1/me` avec le jeton
            // réellement utilisé, confronté à l'identité annoncée, AVANT tout PNG. `[DemoIdentityResolver]` ne dit que ce que le résolveur a
            // appliqué, pas avec quoi le shell s'est connecté.
            yield return MafiaCleanCity.Shell.Tests.CaptureSousShell.IdentiteConnecteeOuEchoue(token, idCapture, "screen_c1");

            // Monté comme dans le shell : le canvas existe et son échelle est appliquée AVANT le montage. Sur un canvas né dans `BuildLayout`
            // (`CanvasRacine.Creer`), les `Px()` se calculent à l'échelle 1 : enseigne, compteurs et pied sortaient à moitié (juge r4 F1).
            canvasCapture = new GameObject("CanvasCaptureC1", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasCapture.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler echelle = canvasCapture.GetComponent<CanvasScaler>();   // les réglages de `CanvasRacine.Creer`
            echelle.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            echelle.referenceResolution = new Vector2(1280, 720);
            yield return null;
            yield return null;

            var ecran = MonterEcran();
            hostGo.transform.SetParent(canvasCapture.transform, false);   // le shell parente l'hôte ; `SetMountParent` ne le fait pas
            ecran.SetMountParent(canvasCapture.transform);
            ecran.SetToken(token);
            yield return null;
            yield return ecran.Charger();
            yield return null;

            // Le vide RENDU et le vide SUBI ont la même image (patron ㊴).
            Assert.IsNull(ecran.DerniereErreur,
                // ⛔ LE CODE SEUL NE SUFFIT PAS. Première version : elle imprimait « code 422 »
                // et rien d'autre — j'ai dû relancer un run entier pour apprendre POURQUOI.
                // *Une garde qui nomme le symptôme sans le motif coûte un aller-retour à chaque
                // fois qu'elle mord*, et c'est justement quand elle mord qu'on est pressé.
                $"la route a échoué (code {ecran.DernierCodeErreur} — {ecran.DerniereErreur}) : " +
                "la capture montrerait l'état d'indisponibilité, pas le journal");
            Assert.IsNotNull(ecran.DernierChargement, "aucun corps reçu — rien à photographier");

            // ⛔ GARDE ANTI-VACUITÉ — elle manquait, et la PREMIÈRE capture de ㊳ est partie MUETTE :
            // enseigne sans sous-titre, trois « 00 » sans libellé, panneau vide, test VERT.
            // ★ Un PNG d'une coquille est un PNG parfaitement valide. Rien dans le verdict ne
            //   distingue « l'écran s'est dessiné » de « l'écran s'est dessiné et n'a rien à
            //   dire » — seule une garde sur le CONTENU les sépare.
            // ⚠️ On n'exige PAS de données : cet écran est monté sans session, et son état
            //   « pas encore chargé » est légitime. On exige qu'il le DISE.
            var textes = new List<string>();
            foreach (TMPro.TextMeshProUGUI t in RacineEcran()
                         .GetComponentsInChildren<TMPro.TextMeshProUGUI>(true))
                if (!string.IsNullOrWhiteSpace(t.text)) textes.Add(t.name);
            Assert.GreaterOrEqual(textes.Count, 8,
                "㊳ ne pose que " + textes.Count + " texte(s) non vides — la capture montrerait " +
                "une coquille : enseigne, trois compteurs avec leurs libellés et le panneau font " +
                "au moins huit. Vus : [" + string.Join(", ", textes) + "]");

            yield return CapturerA(1080, 1920, "Assets/Screenshots/screen_c1_1080x1920.png");
            yield return CapturerA(1080, 2400, "Assets/Screenshots/screen_c1_1080x2400.png");
        }

        private IEnumerator CapturerA(int largeur, int hauteur, string chemin)
        {
            GameObject racine = RacineEcran();
            Canvas canvas = racine.GetComponentInParent<Canvas>();
            Assert.IsNotNull(canvas, "JournalRoot n'est sous aucun Canvas : rien ne peut être rendu");

            RenderMode modeAvant = canvas.renderMode;
            Camera cameraAvant = canvas.worldCamera;
            float planAvant = canvas.planeDistance;

            var rt = new RenderTexture(largeur, hauteur, 24, RenderTextureFormat.ARGB32);
            var camGo = new GameObject("CaptureCamScreenC1");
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
            yield return null;

            RectTransform crt = (RectTransform)canvas.transform;

            // L'EFFET : le titre RENDU occupe la part de largeur de la maquette (« Le journal » ≈ 454 px sur 1080, cadre 125) ;
            // bâti à la mauvaise échelle, il n'en occupe que la moitié.
            TMPro.TextMeshProUGUI titre = racine.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true)
                .Single(t => t.name == "Titre" && t.transform.parent.name == "Enseigne");
            string titreReel = titre.text;
            titre.text = "Le journal";   // le mot du CADRE : la garde mesure l'échelle, pas le mot (le titre est désormais celui du menu)
            titre.ForceMeshUpdate();
            Assert.That(titre.textBounds.size.x / crt.rect.width, Is.InRange(0.35f, 0.50f),
                $"{chemin} : largeur rendue du titre rapportée à l'écran");
            titre.text = titreReel;      // la capture montre le titre que le jeu affiche
            titre.ForceMeshUpdate();

            cam.orthographicSize = crt.rect.height / 2f;
            cam.aspect = crt.rect.width / crt.rect.height;

            cam.Render();
            RenderTexture prev = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(largeur, hauteur, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, largeur, hauteur), 0, 0);
            tex.Apply();
            RenderTexture.active = prev;
            MafiaCleanCity.Tests.LangueDeCapture.VerifierLaLangue(MafiaCleanCity.Tests.Langue.Fr, chemin);
            System.IO.File.WriteAllBytes(chemin, tex.EncodeToPNG());
            // Le plancher d'encre — 4 planches du dépôt étaient vides avec des tests verts.
            MafiaCleanCity.Shell.Tests.CaptureSousShell.PlancherDEncre(tex, chemin);

            // Anti-vacuité de FORME (patron ㊲) : une capture ratée est UNIFORME, peu importe sa
            // couleur — on compte les pixels qui diffèrent du fond dominant, pas les pixels
            // "clairs" (le fond lui-même peut être clair).
            Color[] pixels = tex.GetPixels();
            var histo = new Dictionary<int, int>();
            foreach (Color c in pixels)
            {
                int k = (Mathf.RoundToInt(c.r * 31) << 10) | (Mathf.RoundToInt(c.g * 31) << 5) | Mathf.RoundToInt(c.b * 31);
                histo.TryGetValue(k, out int n); histo[k] = n + 1;
            }
            int dominant = 0;
            foreach (var kv in histo) if (kv.Value > dominant) dominant = kv.Value;
            int horsFond = pixels.Length - dominant;
            // ⛔ TD-554 : ce plancher était `horsFond > 0` — il n'exigeait QUE que l'image ne
            // soit pas d'une seule couleur, donc un écran VIDE le franchissait. Il venait du
            // gabarit de `Tools/nouvel-ecran.py`, avec son excuse « plancher volontairement bas,
            // à durcir une fois BuildLayout() rempli » : aucun écran n'est jamais revenu le
            // durcir. *Une dette écrite dans un gabarit n'est pas une dette, c'est une politique.*
            // La PROPORTION de pixels hors dominante est de toute façon la mauvaise grandeur —
            // l'anticrénelage d'un titre en produit autant qu'une mise en page. Le NOMBRE DE
            // TEINTES tranche. Seuils repris de `CaptureSousShell`.
            // ⛔ AVERTISSEMENT, PAS ASSERTION (2026-09-04) : cet écran est capturé SEUL, sur un
            // compte souvent frais. Son état vide rend légitimement 8 à 9 teintes, et asserter
            // ici ferait rougir un écran CORRECT — mesuré sur ㉜ et ㉝, à qui je l'ai failli.
            // *Une garde chromatique ne distingue pas « cassé » de « correctement vide ».*
            if (histo.Count <= 12)
                Debug.LogWarning($"[CAPTURE] {largeur}x{hauteur} — {histo.Count} teintes : un FOND " +
                    "avec un titre. Vérifier QUEL COMPTE la suite ouvre avant de conclure.");
            Assert.IsTrue(largeur >= 200 && hauteur >= 200,
                $"capture {largeur}x{hauteur} : une dimension sous 200 px — un RectTransform resté " +
                "à sa taille par défaut (100x100) ne leve AUCUNE erreur console et rend une image plausible");

            canvas.renderMode = modeAvant;
            canvas.worldCamera = cameraAvant;
            canvas.planeDistance = planAvant;
            Object.Destroy(camGo);
            rt.Release();
            yield return null;
        }

        // MÉTIER ICI — ajouter ici les tests de PARCOURS (signup → session/open → la route) et
        // les tests d'état (AppliquerEtat sur un corps fabriqué via RendrePourTest), patron ㊲
        // §§ 1/3/5 de ReputationScreenPlayModeTests.

        /// <summary>⛔ UNE FALSIFIABLE PAR VALEUR SERVIE (22/09) : les cinq `phase_band` du back (`random-world.projection.service.ts:47`)
        /// rendent chacune un texte NON VIDE et DIFFÉRENT de la valeur brute. Avant : `onset` et `receding` sortaient bruts — le client
        /// testait `starting` et `settling`, que le back ne sert pas.</summary>
        [Test]
        [Category("ScreenC1")]
        public void ScreenC1_ChaquePhaseServie_RendUnTexte()
        {
            foreach (string v in new[] { "onset", "unfolding", "receding", "lingering", "permanent" })
            {
                string texte = JournalScreenController.PhaseEnMots(v);
                Assert.IsFalse(string.IsNullOrWhiteSpace(texte), $"« {v} » rend un texte vide");
                Assert.AreNotEqual(v, texte, $"« {v} » sort BRUTE : aucune correspondance pour une phase que le back sert");
            }
            Assert.AreEqual("settling", JournalScreenController.PhaseEnMots("settling"),
                "« settling » n'est PAS une phase (c'est une récence) : il doit sortir brut, pas passer pour « ça retombe »");
        }

        // ═══ C2 (passe UX 2026-09-24) — le journal écrit ses brèves ═════════════════════════════
        // Les titres étaient des CLÉS, et le panneau disait « aucune de ces brèves n'a de texte » alors que le bundle fr porte les
        // 25 clés servies. Corps fabriqués sur le corps réel (`corps/014`, pile dev @66060cc1) ; bundle injecté, aucun réseau.

        private static NewsBeatDto BreveTilbey(string cleTitre) => new NewsBeatDto
        {
            beat_id = "b-1", headline_i18n_key = cleTitre, outlet_i18n_key = "press.outlet.tilbey_weekly.name",
            category = "brennar_local", district = "district-16", recency_band = "fresh",
            headline_params = new HeadlineParamsDto
            {
                outlet = "press.outlet.tilbey_weekly.name", subject = "ambient.micro_event.noisy_block", district = "district-16",
            },
        };

        private static List<string> TextesRendus(GameObject racine)
        {
            var t = new List<string>();
            foreach (TMPro.TextMeshProUGUI x in racine.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true))
                if (x.gameObject.activeInHierarchy && !string.IsNullOrEmpty(x.text)) t.Add(x.text);
            return t;
        }

        [Test]
        [Category("ScreenC1")]
        public void C2_LesTitresServisSontEcrits_LeQuartierNomme_EtLePanneauSeTait()
        {
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string>
            {
                { "news_beat.digest.ambient_micro.tilbey_weekly.headline", "Petites nouvelles de {district}, qui restent des nouvelles" },
                { "press.outlet.tilbey_weekly.name", "The Tilbey Weekly" },
                { "ambient.micro_event.noisy_block", "un pâté de maisons bruyant" },
            });
            JournalScreenController ecran = MonterEcran();
            ecran.PoserQuartiersPourTest(new[] { new WorldDistrictDto { id = 16, name = "La Lisière", name_canonical = "Verge-A" } });
            ecran.RendrePourTest(new GetNewsFeedResponseDto
                { beats = new[] { BreveTilbey("news_beat.digest.ambient_micro.tilbey_weekly.headline") } });

            List<string> textes = TextesRendus(RacineEcran());
            CollectionAssert.Contains(textes, "Petites nouvelles de La Lisière, qui restent des nouvelles", string.Join(" | ", textes));
            CollectionAssert.Contains(textes, "The Tilbey Weekly", "le journal par son nom, pas par sa clé");
            Assert.IsTrue(textes.Exists(x => x.StartsWith("La Lisière", System.StringComparison.Ordinal)),
                "sous le titre, le quartier par son nom de fiction");
            Assert.IsFalse(textes.Exists(x => x.Contains("news_beat.") || x.Contains("press.outlet.") || x.Contains("district-16")),
                "aucune clé ni slug à l'écran : " + string.Join(" | ", textes));
            // ㊳ (§G, 26/09) : la fraîcheur en mots (table 49), jamais la bande brute
            // ㊳ A3/B2 (08/10) : le quartier sous le titre, l'horodatage dans l'EN-TÊTE à droite — plus fondus dans une même ligne grise
            CollectionAssert.Contains(textes, "La Lisière", string.Join(" | ", textes));
            CollectionAssert.Contains(textes, "tout frais", string.Join(" | ", textes));
            Assert.IsFalse(textes.Exists(x => x.Contains("La Lisière · tout frais")), "l'horodatage n'est plus fondu dans le sous-titre : " + string.Join(" | ", textes));
            Assert.IsFalse(textes.Exists(x => x.Contains("fresh")), "« fresh » brut : " + string.Join(" | ", textes));
            Assert.AreEqual(0, ecran.LignesSansTexte);
            Assert.IsFalse(textes.Exists(x => x.Contains("n'a de texte") || x.Contains("sans leur texte") || x.Contains("sans son texte")),
                "tout est écrit : le panneau ne prétend plus le contraire");
        }

        [Test]
        [Category("ScreenC1")]
        public void C2_UneCleSansTexte_EstMontree_EtLePanneauLaCompte()
        {
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string>
            {
                { "news_beat.digest.ambient_micro.tilbey_weekly.headline", "Petites nouvelles de {district}, qui restent des nouvelles" },
                { "press.outlet.tilbey_weekly.name", "The Tilbey Weekly" },
            });
            JournalScreenController ecran = MonterEcran();
            ecran.RendrePourTest(new GetNewsFeedResponseDto
            {
                beats = new[]
                {
                    BreveTilbey("news_beat.digest.ambient_micro.tilbey_weekly.headline"),
                    BreveTilbey("news_beat.cle_que_le_bundle_ne_porte_pas.headline"),
                },
            });

            List<string> textes = TextesRendus(RacineEcran());
            Assert.AreEqual(1, ecran.LignesSansTexte);
            CollectionAssert.Contains(textes, "news_beat.cle_que_le_bundle_ne_porte_pas.headline", "sans texte, la clé reste la seule vérité");
            CollectionAssert.Contains(textes, "Petites nouvelles de quartier 16, qui restent des nouvelles",
                "sans les quartiers (route non arrivée), « quartier 16 » plutôt que le slug");
            CollectionAssert.Contains(textes, "Une brève est arrivée sans son texte", "le panneau compte le trou, il ne le généralise pas");
        }

        // ═══ ㊳ A3 / B2 (juge du 07/10, corrigés le 08/10) — la carte « à la une » et la brève de la rue ═══════════════════════════════
        // Gardes d'EFFET : elles lisent les rects RENDUS (mise en page forcée), pas les paramètres posés — un réglage valide peut ne rien produire.

        private static Transform Trouver(Transform racine, string nom)
        {
            foreach (Transform t in racine.GetComponentsInChildren<Transform>(true))
                if (t.name == nom) return t;
            return null;
        }

        private static IEnumerator MettreEnPage()
        {
            yield return null;
            yield return null;
            Canvas.ForceUpdateCanvases();
        }

        private static Rect Monde(RectTransform rt)
        {
            var c = new Vector3[4];
            rt.GetWorldCorners(c);
            return Rect.MinMaxRect(c[0].x, c[0].y, c[2].x, c[2].y);
        }

        [UnityTest]
        [Category("ScreenC1")]
        public IEnumerator A3_LaCarteALaUne_EnTeteFiletOrEtHorodatageADroite()
        {
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string>
            {
                { "news_beat.digest.ambient_micro.tilbey_weekly.headline", "Petites nouvelles de {district}, qui restent des nouvelles" },
                { "press.outlet.tilbey_weekly.name", "Le Clairon de Brennar" },
                { "ambient.micro_event.noisy_block", "un pâté de maisons bruyant" },
                { "press.frame.fait_divers", "fait divers" },
            });
            JournalScreenController ecran = MonterEcran();
            ecran.PoserQuartiersPourTest(new[] { new WorldDistrictDto { id = 16, name = "La Lisière", name_canonical = "Verge-A" } });
            NewsBeatDto sans = BreveTilbey("news_beat.digest.ambient_micro.tilbey_weekly.headline");
            NewsBeatDto avec = BreveTilbey("news_beat.digest.ambient_micro.tilbey_weekly.headline");
            avec.frame_tag_i18n_key = "press.frame.fait_divers";
            ecran.RendrePourTest(new GetNewsFeedResponseDto { beats = new[] { sans, avec } });
            yield return MettreEnPage();

            Transform racine = RacineEcran().transform;
            var unes = new List<Transform>();
            foreach (Transform t in racine.GetComponentsInChildren<Transform>(true)) if (t.name == "Une") unes.Add(t);
            Assert.AreEqual(2, unes.Count, "une carte par brève");
            Transform une = unes[0];

            // l'ordre de fratrie : en-tête, filet laiton, titre, quartier
            var ordre = new List<string>();
            foreach (Transform enfant in une) if (enfant.name != "Espace" && enfant.name != MafiaCleanCity.Shell.Filets.NomConteneur) ordre.Add(enfant.name);   // `Filets.Poser` pose son conteneur en 1er enfant
            CollectionAssert.AreEqual(new[] { "Jrn", "FiletOr", "Titre", "Cle" }, ordre, "A3 : en-tête, filet d'or, titre, quartier");

            var nom = Trouver(une, "Journal").GetComponent<TMPro.TextMeshProUGUI>();
            var quand = Trouver(une, "Quand").GetComponent<TMPro.TextMeshProUGUI>();
            Assert.AreEqual("Le Clairon de Brennar", nom.text, "le journal par son nom servi");
            Assert.IsTrue((nom.fontStyle & TMPro.FontStyles.UpperCase) != 0 && (nom.fontStyle & TMPro.FontStyles.Bold) != 0, "capitales, gras (`.jrn b`)");
            Assert.AreEqual(DesignTokens.Current.hudMoneyGold, nom.color, "le nom du journal est or (#f2c96b)");
            Assert.AreEqual("tout frais", quand.text);
            Assert.AreEqual(20f, nom.characterSpacing, "`.jrn b{letter-spacing:.2em}`");
            Assert.IsTrue((quand.fontStyle & TMPro.FontStyles.UpperCase) != 0 && (quand.fontStyle & TMPro.FontStyles.Bold) != 0, "horodatage : capitales, gras (`.une .jrn span`)");
            Assert.AreEqual(13f, quand.characterSpacing, "`.une .jrn span{letter-spacing:.13em}`");

            Rect rUne = Monde((RectTransform)une), rNom = Monde(nom.rectTransform), rQuand = Monde(quand.rectTransform);
            Rect rFiletOr = Monde((RectTransform)Trouver(une, "FiletOr"));
            Assert.Greater(rQuand.center.x, rNom.center.x, "A3 : l'horodatage est À DROITE du nom du journal");
            Assert.Less(rQuand.xMax, rUne.xMax, "…dans la carte (marge intérieure)");
            Assert.Greater(rNom.xMin, rUne.xMin, "…le nom dans la marge gauche");
            Assert.Greater(rFiletOr.height, 0.4f, "A3 : le filet d'or a une épaisseur RENDUE (pas un réglage sans pixel)");
            Assert.Greater(rFiletOr.width, rUne.width * 0.8f, "…et court sur la largeur de la carte");
            Assert.Less(rFiletOr.center.y, rNom.center.y, "…SOUS l'en-tête");
            Image filet = Trouver(une, "FiletOr").GetComponent<Image>();
            Assert.AreEqual(DesignTokens.Current.hudHairlineGold, filet.color, "le filet est le laiton #b08d3e");
            Assert.IsNotNull(filet.GetComponent<CanvasRenderer>());

            Assert.AreEqual("La Lisière", Trouver(une, "Cle").GetComponent<TMPro.TextMeshProUGUI>().text, "le quartier seul sous le titre");
            Assert.IsNull(Trouver(unes[0], "Angle"), "pas d'étiquette de cadre servie ⇒ rien d'inventé");
            Transform angle = Trouver(unes[1], "Angle");
            Assert.IsNotNull(angle, "étiquette de cadre servie ⇒ l'étiquette d'angle (`.angle`)");
            Assert.AreEqual("fait divers", angle.GetComponentInChildren<TMPro.TextMeshProUGUI>().text);
            Assert.Less(Monde((RectTransform)angle).width, Monde((RectTransform)unes[1]).width * 0.5f, "l'étiquette est `inline-block` : elle ne s'étire pas");
        }

        [UnityTest]
        [Category("ScreenC1")]
        public IEnumerator B2_LaBreveDeLaRue_PointEtHorodatageDeLaMemeEncre_HorodatageADroiteCentre()
        {
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string>
            {
                { "ambient.queue_pharmacy", "Une file devant la pharmacie" },
                { "ambient.church_closed", "Le curé a fermé sa porte" },
            });
            JournalScreenController ecran = MonterEcran();
            ecran.PoserQuartiersPourTest(new[] { new WorldDistrictDto { id = 16, name = "La Lisière", name_canonical = "Verge-A" } });
            ecran.PoserLaRuePourTest(new GetAmbientFeedResponseDto
            {
                events = new[]
                {
                    new AmbientEventDto { descriptor_i18n_key = "ambient.queue_pharmacy", district = "district-16", recency_band = "fresh" },
                    new AmbientEventDto { descriptor_i18n_key = "ambient.church_closed", district = "district-16", recency_band = "settling" },
                },
            });
            ecran.RendrePourTest(new GetNewsFeedResponseDto { beats = new NewsBeatDto[0] });
            yield return MettreEnPage();

            var breves = new List<Transform>();
            foreach (Transform t in RacineEcran().transform.GetComponentsInChildren<Transform>(true)) if (t.name == "Breve") breves.Add(t);
            Assert.AreEqual(2, breves.Count, "une brève par évènement de la rue");

            Color[] attendu = { DesignTokens.Current.hudMoneyGold, DesignTokens.Current.hudCremeSecondary };
            string[] mots = { "tout frais", "récent" };
            for (int i = 0; i < 2; i++)
            {
                Transform b = breves[i];
                Image point = Trouver(b, "Point").GetComponent<Image>();
                var quand = Trouver(b, "Quand").GetComponent<TMPro.TextMeshProUGUI>();
                Assert.AreEqual(mots[i], quand.text);
                Assert.AreEqual(attendu[i], point.color, "le point porte l'encre de la fraîcheur");
                Assert.AreEqual(attendu[i], quand.color, "B2 : l'horodatage porte la MÊME encre que le point");
                Assert.IsTrue((quand.fontStyle & TMPro.FontStyles.UpperCase) != 0, "B2 : l'horodatage est en CAPITALES (le juge : « en bas de casse »)");
                Assert.AreEqual(10f, quand.characterSpacing, "B2 : lettré (`.qd{letter-spacing:.1em}`)");
                Assert.IsNotNull(point.sprite, "le point est un disque");
                Texture2D disque = point.sprite.texture;   // l'EFFET : opaque au centre, transparent au coin
                Assert.Greater(disque.GetPixel(disque.width / 2, disque.height / 2).a, 0.9f, "le point est plein au centre");
                Assert.Less(disque.GetPixel(0, 0).a, 0.1f, "…et rond : le coin est transparent");

                Rect rb = Monde((RectTransform)b), rp = Monde(point.rectTransform), rq = Monde(quand.rectTransform), rt = Monde((RectTransform)Trouver(b, "Corps"));
                Assert.Greater(rp.width, 0.4f, "le point a une taille RENDUE");
                Assert.AreEqual(rp.width, rp.height, 0.5f, "…carré (donc rond)");
                Assert.Greater(rq.center.x, rt.center.x, "B2 : l'horodatage est dans la colonne de DROITE, pas fondu sous le titre");
                Assert.Less(rq.xMax, rb.xMax, "…dans la brève");
                Assert.GreaterOrEqual(((RectTransform)Trouver(b, "QuandCol")).rect.width, quand.GetPreferredValues().x - 0.01f,
                    "B2 : la colonne garde la largeur de son texte (`.qd{flex:none}`)");
                Assert.Greater(rp.center.y, rb.center.y, "le point est en haut (`margin-top:3px`)");
                Assert.AreEqual(rb.center.y, rq.center.y, rb.height * 0.2f, "l'horodatage est centré sur la hauteur (`align-self:center`)");
                var cle = Trouver(b, "Cle").GetComponent<TMPro.TextMeshProUGUI>();
                Assert.AreEqual("La Lisière", cle.text, "le quartier sous le titre, sans l'horodatage");
            }
        }

        // ═══ ㊳ r-2026-12-22 — enseigne grasse, compteurs égaux à halo, CTA à fleur de la colonne : lus sur les rects RENDUS ═══
        [UnityTest]
        [Category("ScreenC1")]
        public IEnumerator R22_EnseigneGrasse_CompteursEgaux_CtaAFleurDeLaColonne()
        {
            JournalScreenController ecran = MonterEcran();
            ecran.RendrePourTest(new GetNewsFeedResponseDto { beats = new NewsBeatDto[0] });
            yield return MettreEnPage();
            Transform racine = RacineEcran().transform;

            var titre = Trouver(Trouver(racine, "Enseigne"), "Titre").GetComponent<TMPro.TextMeshProUGUI>();
            Assert.IsTrue((titre.fontStyle & TMPro.FontStyles.Bold) != 0, "B1 : le titre est gras");
            Assert.AreEqual(20f, titre.characterSpacing, "B1 : `letter-spacing:.2em`");

            Rect r0 = Monde((RectTransform)Trouver(racine, "Compteur0"));
            float largeur1 = Monde((RectTransform)Trouver(racine, "Compteur1")).width;
            float largeur2 = Monde((RectTransform)Trouver(racine, "Compteur2")).width;
            Assert.Greater(r0.width, 1f, "anti-vacuité : la boîte a une largeur");
            Assert.AreEqual(r0.width, largeur1, 1f, "B5 : « DANS LA RUE » (Compteur0) n'élargit pas sa boîte");
            Assert.AreEqual(r0.width, largeur2, 1f, "B5 : trois boîtes égales");

            var nombre = Trouver(Trouver(racine, "Compteur0"), "Nombre").GetComponent<TMPro.TextMeshProUGUI>();
            Assert.IsTrue((nombre.fontStyle & TMPro.FontStyles.Bold) != 0, "B3 : le chiffre est gras");
            Assert.IsTrue(nombre.fontSharedMaterial.IsKeywordEnabled(TMPro.ShaderUtilities.Keyword_Underlay), "B4 : le chiffre porte son halo");
            Assert.IsNotNull(Trouver(Trouver(racine, "Compteur0"), "Lueur").GetComponent<CanvasRenderer>(), "C8 : sans CanvasRenderer, rien ne dessine");

            Rect cta = Monde((RectTransform)Trouver(racine, "BoutonAssister"));
            Rect enseigne = Monde((RectTransform)Trouver(racine, "Enseigne"));
            Assert.AreEqual(enseigne.xMin, cta.xMin, 1f, "B6 : le CTA commence avec la colonne");
            Assert.AreEqual(enseigne.xMax, cta.xMax, 1f, "B6 : …et finit avec elle");
        }

        [Test]
        [Category("ScreenC1")]
        public void C2_NomDuQuartier_SlugNomDeCodeEtTexteLibre()
        {
            var q = new[] { new WorldDistrictDto { id = 3, name = "", name_canonical = "Stack-2" }, new WorldDistrictDto { id = 16, name = "La Lisière" } };
            Assert.AreEqual("La Lisière", JournalScreenController.NomDuQuartier("district-16", q));
            Assert.AreEqual("Stack-2", JournalScreenController.NomDuQuartier("district-3", q), "sans nom de fiction, le nom de code");
            Assert.AreEqual("quartier 7", JournalScreenController.NomDuQuartier("district-7", q));
            Assert.AreEqual("Brennar", JournalScreenController.NomDuQuartier("Brennar", q), "pas un slug : rendu tel quel");
            Assert.AreEqual("district-x", JournalScreenController.NomDuQuartier("district-x", null));
        }

        // ============================================================ « Y PRÊTER ATTENTION » (TD-822, 11/11)
        // La route `POST /v1/ambient/attend/:id` existe (BACK-2) et l'identifiant est SERVI par `GET /v1/ambient/feed` : le pied est rallumé. Hors réseau : le fil de la
        // rue est posé, le geste lui-même (POST) est joué au créneau contre le back.
        //   T1  le corps SERVI de la réponse (event_id, district, status, residue_band) se lit tel quel
        //   T2  `ProchainAAssister` = le premier événement de la rue qui porte un identifiant
        //   T3  le pied est éteint sans événement, sans jeton ; allumé avec un événement ET un jeton
        private static AmbientEventDto Evt(string id) => new AmbientEventDto { event_id = id, descriptor_i18n_key = "ambient.queue_pharmacy", district = "district-16", recency_band = "fresh" };

        [Test]
        public void T1_LeCorpsServiDeLaReponseDAttend_SeLitTelQuel()
        {
            const string corps = "{\"payload\":{\"data\":{\"event_id\":\"3f1a\",\"district\":\"district-16\",\"status\":\"attended\",\"residue_band\":\"reduced\"}}}";
            PostAmbientAttendResponseDto d = JsonUtility.FromJson<PostAmbientAttendEnvelope>(corps).payload.data;
            Assert.AreEqual("3f1a", d.event_id);
            Assert.AreEqual("district-16", d.district);
            Assert.AreEqual("attended", d.status);
            Assert.AreEqual("reduced", d.residue_band, "la bande close, jamais un scalaire (R2.2)");
        }

        [UnityTest]
        [Category("ScreenC1")]
        public IEnumerator T2_ProchainAAssister_EstLePremierEvenementQuiPorteUnIdentifiant()
        {
            JournalScreenController ecran = MonterEcran();
            ecran.PoserLaRuePourTest(new GetAmbientFeedResponseDto { events = new[] { Evt(""), Evt("e-2"), Evt("e-3") } });
            ecran.RendrePourTest(new GetNewsFeedResponseDto { beats = new NewsBeatDto[0] });
            yield return MettreEnPage();
            Assert.AreEqual("e-2", ecran.ProchainAAssister.event_id, "le premier événement SERVI avec un identifiant (le plus récent d'abord)");
        }

        private Button BoutonAssister() =>
            RacineEcran().transform.GetComponentsInChildren<Button>(true).First(b => b.name == "BoutonAssister");

        [UnityTest]
        [Category("ScreenC1")]
        public IEnumerator T3_LePied_EteintSansEvenementOuSansJeton_AllumeAvecLesDeux()
        {
            JournalScreenController ecran = MonterEcran();
            ecran.SetToken("jeton-de-test");
            ecran.PoserLaRuePourTest(new GetAmbientFeedResponseDto { events = new AmbientEventDto[0] });
            ecran.RendrePourTest(new GetNewsFeedResponseDto { beats = new NewsBeatDto[0] });
            yield return MettreEnPage();
            Assert.IsFalse(BoutonAssister().interactable, "aucun événement à attendre : éteint");

            ecran.PoserLaRuePourTest(new GetAmbientFeedResponseDto { events = new[] { Evt("e-1") } });
            ecran.RendrePourTest(new GetNewsFeedResponseDto { beats = new NewsBeatDto[0] });
            yield return MettreEnPage();
            Assert.IsTrue(BoutonAssister().interactable, "un événement servi ET un jeton : allumé");

            Object.DestroyImmediate(hostGo);
            hostGo = null;
            JournalScreenController sansJeton = MonterEcran();
            sansJeton.PoserLaRuePourTest(new GetAmbientFeedResponseDto { events = new[] { Evt("e-1") } });
            sansJeton.RendrePourTest(new GetNewsFeedResponseDto { beats = new NewsBeatDto[0] });
            yield return MettreEnPage();
            Assert.IsFalse(BoutonAssister().interactable, "sans jeton : éteint, jamais un geste qui partirait sans identité");
        }

        // ── TD-822 : les MOTS de residue_band (ratifiés f2 11/11) REMPLACENT la note après un geste réussi ; bande inconnue = la note reste ; sortie de l'écran = la note revient. ──
        private TMPro.TextMeshProUGUI Note() => hostGo.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true).First(t => t.name == "Note");

        [UnityTest]
        [Category("ScreenC1")]
        public IEnumerator T4_LaNote_PorteLaPhraseDeLaBande_PuisRevientALaSortie()
        {
            JournalScreenController ecran = MonterEcran();
            ecran.SetToken("jeton-de-test");
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string> { { "ambient.queue_pharmacy", "une file devant la pharmacie" } });
            ecran.PoserQuartiersPourTest(new[] { new WorldDistrictDto { id = 16, name = "La Lisière" } });
            ecran.PoserLaRuePourTest(new GetAmbientFeedResponseDto { events = new[] { Evt("e-1") } });
            ecran.RendrePourTest(new GetNewsFeedResponseDto { beats = new NewsBeatDto[0] });
            yield return MettreEnPage();
            string depart = Note().text;
            Assert.AreEqual("À La Lisière\u00A0: une file devant la pharmacie.", depart, "avant tout geste : la note nomme la brève visée");

            var attendus = new[]
            {
                ("full", "On vous a vu. La rue s’en souviendra."),
                ("reduced", "On vous a vu, mais vous étiez déjà passé aujourd’hui."),
                ("minimal", "Encore vous\u202F? La rue n’y prête plus guère attention aujourd’hui."),
                ("none", "Vous étiez là. Personne ici ne se connaît encore assez pour que ça compte."),
            };
            foreach (var (bande, phrase) in attendus)
            {
                ecran.PoserAssistancePourTest(new PostAmbientAttendResponseDto { event_id = "e-1", district = "district-1", status = "attended", residue_band = bande });
                Assert.AreEqual(phrase + "\n" + depart, Note().text, "bande « " + bande + " » : la phrase ratifiée, puis la cible suivante");
            }

            ecran.PoserAssistancePourTest(new PostAmbientAttendResponseDto { event_id = "e-1", status = "attended", residue_band = "huge" });
            Assert.AreEqual(depart, Note().text, "une bande inconnue (le domaine s'élargirait) : la note reste, jamais une phrase inventée");

            ecran.PoserAssistancePourTest(new PostAmbientAttendResponseDto { event_id = "e-1", status = "attended", residue_band = "full" });
            hostGo.SetActive(false);
            hostGo.SetActive(true);
            yield return null;
            Assert.AreEqual(depart, Note().text, "sortie de l'écran : la note de départ revient");
            Assert.IsNull(ecran.DerniereAssistance, "et la réponse gardée est oubliée");
        }

        // ── 12/11 (f2) : D1 un attend REFUSÉ (404 / 409) écarte l'événement pour la durée de l'écran ; E8 la brève visée est MARQUÉE ; E5 « dans la rue » lit `total`. ──
        private List<Transform> BrevesRendues()
        {
            var l = new List<Transform>();
            foreach (Transform t in RacineEcran().transform.GetComponentsInChildren<Transform>(true)) if (t.name == "Breve") l.Add(t);
            return l;
        }

        [UnityTest]
        [Category("ScreenC1")]
        public IEnumerator T5_UnAttendRefuse409_EcarteLEvenement_EtLeBoutonViseLaBreveSuivante()
        {
            JournalScreenController ecran = MonterEcran();
            ecran.SetToken("jeton-de-test");
            // le cas le plus dur : l'événement refusé reste SERVI (expiré non balayé) — la rue relue est la MÊME
            ecran.PoserLaRuePourTest(new GetAmbientFeedResponseDto { events = new[] { Evt("e-1"), Evt("e-2") }, total = 35 });
            ecran.RendrePourTest(new GetNewsFeedResponseDto { beats = new NewsBeatDto[0] });
            yield return MettreEnPage();
            Assert.AreEqual("e-1", ecran.ProchainAAssister.event_id);
            // E5 — le compteur RENDU lit `total` (35), pas la page (2)
            Assert.AreEqual("35", RacineEcran().transform.GetComponentsInChildren<Transform>(true).First(t => t.name == "Compteur0")
                .Find("Nombre").GetComponent<TMPro.TextMeshProUGUI>().text, "« dans la rue » : le total servi, pas les 2 brèves de la page");

            Assert.IsFalse(ecran.EcarterApresRefus(500, "e-1"), "une panne (5xx) n'écarte rien : le geste peut être retenté");
            Assert.IsFalse(ecran.EcarterApresRefus(0, "e-1"), "un échec réseau non plus");
            Assert.AreEqual("e-1", ecran.ProchainAAssister.event_id);

            Assert.IsTrue(ecran.EcarterApresRefus(409, "e-1"), "409 : déjà assisté, pris, ou expiré — écarté");
            yield return MettreEnPage();
            Assert.AreEqual("e-2", ecran.ProchainAAssister.event_id, "le bouton ne re-vise pas l'événement refusé, même s'il est encore servi");
            Assert.IsTrue(BoutonAssister().interactable, "il reste une brève à attendre : allumé");
            Assert.AreEqual(2, BrevesRendues().Count, "la brève refusée reste AFFICHÉE tant que le back la sert : le client ne cache rien");

            Assert.IsTrue(ecran.EcarterApresRefus(404, "e-2"), "404 : inconnu — écarté aussi");
            yield return MettreEnPage();
            Assert.IsNull(ecran.ProchainAAssister, "plus rien à attendre");
            Assert.IsFalse(BoutonAssister().interactable, "éteint : aucun événement attendable");

            hostGo.SetActive(false);
            hostGo.SetActive(true);
            yield return null;
            Assert.AreEqual("e-1", ecran.ProchainAAssister.event_id, "sortie de l'écran : les refus sont oubliés (durée de l'écran, pas plus)");
        }

        [UnityTest]
        [Category("ScreenC1")]
        public IEnumerator T6_LaBreveVisee_EstMarquee_EtElleSeule()
        {
            JournalScreenController ecran = MonterEcran();
            ecran.SetToken("jeton-de-test");
            ecran.PoserLaRuePourTest(new GetAmbientFeedResponseDto { events = new[] { Evt("e-1"), Evt("e-2"), Evt("e-3") }, total = 3 });
            ecran.RendrePourTest(new GetNewsFeedResponseDto { beats = new NewsBeatDto[0] });
            yield return MettreEnPage();
            List<Transform> b = BrevesRendues();
            Assert.AreEqual(3, b.Count);
            Assert.IsNotNull(b[0].Find("Lisere"), "la brève la plus récente est celle que le bouton vise : marquée (cadre 125, `.brv.visee`)");
            Assert.AreEqual(4, b[0].Cast<Transform>().Count(t => t.name == "Bord"), "et cernée de laiton (4 bandes)");
            Image lisere = b[0].Find("Lisere").GetComponent<Image>();
            Assert.IsNotNull(lisere.GetComponent<CanvasRenderer>(), "un Graphic sans CanvasRenderer ne dessine rien");
            Assert.Greater(((RectTransform)lisere.transform).rect.width, 0f, "le liseré a une largeur : il dessine");
            Assert.Greater(((RectTransform)lisere.transform).rect.height, 0f, "et une hauteur");
            Assert.IsNull(b[1].Find("Lisere"), "une seule brève visée");
            Assert.IsNull(b[2].Find("Lisere"));

            ecran.EcarterApresRefus(409, "e-1");
            yield return MettreEnPage();
            b = BrevesRendues();
            Assert.IsNull(b[0].Find("Lisere"), "la brève refusée n'est plus visée");
            Assert.IsNotNull(b[1].Find("Lisere"), "la marque passe à la suivante");

            // sans jeton, sur le MÊME écran (un écran neuf laisserait l'ancienne racine sous le Canvas, et l'assertion lirait la mauvaise)
            ecran.SetToken("");
            ecran.RendrePourTest(new GetNewsFeedResponseDto { beats = new NewsBeatDto[0] });
            yield return MettreEnPage();
            b = BrevesRendues();
            Assert.AreEqual(3, b.Count, "les trois brèves sont toujours servies");
            Assert.AreEqual(0, b.Count(t => t.Find("Lisere") != null), "sans jeton le bouton est éteint : aucune cible marquée");
            Assert.IsFalse(BoutonAssister().interactable);
        }

        [Test]
        [Category("ScreenC1")]   // sans catégorie, le filtre du gate ne le prendrait jamais
        public void T7_DansLaRue_CompteLeTotalServi_JamaisMoinsQueLaPage()
        {
            Assert.AreEqual(35, JournalScreenController.CompteDeLaRue(new GetAmbientFeedResponseDto { total = 35 }, 20), "`total` servi : le fil entier, pas la page");
            Assert.AreEqual(3, JournalScreenController.CompteDeLaRue(new GetAmbientFeedResponseDto { total = 0 }, 3), "`total` absent (0) : ce qui est rendu");
            Assert.AreEqual(2, JournalScreenController.CompteDeLaRue(null, 2), "pas de fil : ce qui est rendu");
            Assert.IsTrue(JournalScreenController.EstUnRefusDefinitif(409));
            Assert.IsTrue(JournalScreenController.EstUnRefusDefinitif(404));
            Assert.IsFalse(JournalScreenController.EstUnRefusDefinitif(401), "401 : le jeton, pas l'événement");
        }

        // ═══ Passe UX v3, O10 — J1 à J5 (design `2026-12-23-journal.md`) ══════════════════════════════════════════════════════════════════

        private static AmbientEventDto EvtA(string id, string cle, int quartier) =>
            new AmbientEventDto { event_id = id, descriptor_i18n_key = cle, district = "district-" + quartier, recency_band = "fresh" };

        private static NewsBeatDto[] Unes(int n) =>
            Enumerable.Range(0, n).Select(_ => BreveTilbey("news_beat.digest.ambient_micro.tilbey_weekly.headline")).ToArray();

        private static GetRandomWorldActiveResponseDto UnMonde() => new GetRandomWorldActiveResponseDto
            { events = new[] { new RandomWorldEventDto { template_i18n_key = "monde.cle", district = "district-16", recency_band = "fresh", phase_band = "onset" } } };

        private List<string> OrdreDeLaListe() =>
            Trouver(RacineEcran().transform, "Liste").Find("Contenu").Cast<Transform>().Where(t => t.name != "Espace")
                .Select(t => t.name == "Section" ? "Section " + t.GetComponent<TMPro.TextMeshProUGUI>().text : t.name).ToList();

        /// <summary>J1 — la rue, puis la une, puis la ville, chacune sous son intertitre ; une section vide n'en a pas. Contrôle positif : la une avant la rue ⇒ rouge.</summary>
        [UnityTest]
        [Category("ScreenC1")]
        public IEnumerator J1_TroisSections_LaRueEnTete_UneSectionVideSansIntertitre()
        {
            JournalScreenController ecran = MonterEcran();
            ecran.PoserLaRuePourTest(new GetAmbientFeedResponseDto { events = new[] { Evt("e-1"), Evt("e-2") } });
            ecran.PoserLeMondePourTest(UnMonde());
            ecran.RendrePourTest(new GetNewsFeedResponseDto { beats = Unes(3) });
            yield return MettreEnPage();
            CollectionAssert.AreEqual(new[] { "Section DANS LA RUE", "Breve", "Breve", "Section À LA UNE", "Une", "Une", "Une", "Section EN COURS", "Ligne" }, OrdreDeLaListe());

            ecran.PoserLaRuePourTest(new GetAmbientFeedResponseDto { events = new AmbientEventDto[0] });
            ecran.RendrePourTest(new GetNewsFeedResponseDto { beats = Unes(3) });
            yield return MettreEnPage();
            CollectionAssert.AreEqual(new[] { "Section À LA UNE", "Une", "Une", "Une", "Section EN COURS", "Ligne" }, OrdreDeLaListe(), "rue vide : deux intertitres");
        }

        /// <summary>J2 — la brève visée est À L'ÉCRAN à l'ouverture, sous le chrome, même sous dix brèves de presse. Contrôle positif : la une avant la rue ⇒ rouge à 1920.</summary>
        [UnityTest]
        [Category("ScreenC1")]
        public IEnumerator J2_LaBreveVisee_EstEntiereDansLaListe_SousChrome()
        {
            foreach (int hauteur in new[] { 1920, 2400 })
                using (var telephone = new TelephoneDebout(hauteur))
                {
                    JournalScreenController ecran = telephone.Monter<JournalScreenController>();
                    ecran.SetToken("jeton-de-test");
                    ecran.PoserLaRuePourTest(new GetAmbientFeedResponseDto { events = new[] { Evt("e-1"), Evt("e-2") } });
                    ecran.RendrePourTest(new GetNewsFeedResponseDto { beats = Unes(10) });
                    for (int f = 0; f < 4; f++) yield return null;
                    Canvas.ForceUpdateCanvases();
                    RectTransform racine = telephone.AssertPose("JournalRoot");
                    var liste = (RectTransform)Trouver(racine, "Liste");
                    var visee = (RectTransform)Trouver(liste, "Lisere").parent;   // dans la LISTE : le décor porte aussi un « Lisere »
                    Assert.AreEqual("Breve", visee.name, "anti-vacuité : on mesure bien la brève");
                    Assert.Greater(visee.rect.height, 1f, "anti-vacuité : la brève a une hauteur rendue");
                    Assert.IsTrue(TelephoneDebout.DansLaFenetre(liste, visee), "la brève visée est entière dans la fenêtre de la liste à 1080×" + hauteur);
                }
        }

        /// <summary>J3 — la note nomme la brève visée (contraction comprise), la suivante après un refus ou une assistance ; dit « rue vide » sur un fil ARRIVÉ
        /// vide seulement ; sans nom de quartier servi, la note de la maquette.</summary>
        [UnityTest]
        [Category("ScreenC1")]
        public IEnumerator J3_LaNoteNommeLaBreveVisee_PuisLaSuivante_EtDitLaRueVide()
        {
            const string rueVide = "Rien dans vos rues pour l’instant. On n’y entend que les quartiers où vous avez un bâtiment.";
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string>
            {
                { "ambient.micro_event.delayed_shipment", "une livraison en retard" },
                { "ambient.micro_event.noisy_block", "un pâté de maisons bruyant" },
                { "journal.pied.cible", "À {district}\u00A0: {breve}." },
                { "journal.pied.rue_vide", rueVide },
            });
            var quartiers = new[] { new WorldDistrictDto { id = 8, name = "Le Treillis" }, new WorldDistrictDto { id = 16, name = "La Lisière" } };
            var rue = new GetAmbientFeedResponseDto { events = new[]
                { EvtA("e-1", "ambient.micro_event.delayed_shipment", 8), EvtA("e-2", "ambient.micro_event.noisy_block", 16) } };
            const string premiere = "Au Treillis\u00A0: une livraison en retard.";
            const string suivante = "À La Lisière\u00A0: un pâté de maisons bruyant.";
            var vide = new GetNewsFeedResponseDto { beats = new NewsBeatDto[0] };

            JournalScreenController ecran = MonterEcran();
            ecran.PoserQuartiersPourTest(quartiers);
            ecran.PoserLaRuePourTest(rue);
            ecran.RendrePourTest(vide);   // sans jeton
            yield return MettreEnPage();
            string maquette = Note().text;
            StringAssert.Contains("c’est le seul geste que la rue accepte", maquette, "sans jeton : la note de la maquette, jamais une cible");

            ecran.SetToken("jeton-de-test");
            ecran.RendrePourTest(vide);
            Assert.AreEqual(premiere, Note().text);
            Assert.IsTrue(ecran.EcarterApresRefus(409, "e-1"));
            Assert.AreEqual(suivante, Note().text, "après un refus définitif : la suivante");

            ecran.PoserAssistancePourTest(new PostAmbientAttendResponseDto { event_id = "e-1", status = "attended", residue_band = "full" });
            Assert.AreEqual("On vous a vu. La rue s’en souviendra.\n" + suivante, Note().text, "la réponse de la rue ET la cible suivante");
            Assert.IsTrue(ecran.EcarterApresRefus(409, "e-2"));
            Assert.AreEqual("On vous a vu. La rue s’en souviendra.", Note().text, "plus de cible : la réponse seule");
            hostGo.SetActive(false);
            hostGo.SetActive(true);
            yield return null;

            ecran.PoserQuartiersPourTest(null);
            ecran.RendrePourTest(vide);
            Assert.AreEqual(maquette, Note().text, "sans nom servi : jamais « À quartier 8 »");

            ecran.PoserQuartiersPourTest(quartiers);
            ecran.PoserLaRuePourTest(new GetAmbientFeedResponseDto { events = new AmbientEventDto[0] });
            ecran.RendrePourTest(vide);
            Assert.AreEqual(rueVide, Note().text);
            StringAssert.Contains(">assister</color>", maquette, "le mot de la phrase d'avant le déploiement reste en or");

            typeof(JournalScreenController).GetMethod("RendreEtatIndisponible", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .Invoke(ecran, null);
            Assert.AreEqual(maquette, Note().text, "journal indisponible, fil de la rue vide : on ne sait pas, on ne dit pas « rien »");

            ecran.PoserLaRuePourTest(null);
            ecran.RendrePourTest(vide);
            Assert.AreEqual(maquette, Note().text, "fil en panne : ce n'est pas une rue vide");
        }

        private void AssertCompteurs(string moment, params (string libelle, string nombre)[] attendus)
        {
            for (int i = 0; i < 3; i++)
            {
                Transform c = Trouver(RacineEcran().transform, "Compteur" + i);
                Assert.AreEqual(attendus[i].libelle, c.Find("Libelle").GetComponent<TMPro.TextMeshProUGUI>().text, moment + " · Compteur" + i);
                Assert.AreEqual(attendus[i].nombre, c.Find("Nombre").GetComponent<TMPro.TextMeshProUGUI>().text, moment + " · Compteur" + i);
            }
        }

        /// <summary>J4 — les trois compteurs prennent l'ordre des sections, dans les TROIS états ; « à la une » lit `total`. Contrôle positif : intervertir deux libellés chez un seul des trois appelants ⇒ rouge.</summary>
        [UnityTest]
        [Category("ScreenC1")]
        public IEnumerator J4_LesCompteurs_DansLOrdreDesSections_EtLaUneCompteLeTotal()
        {
            var zeros = new[] { ("DANS LA RUE", "00"), ("À LA UNE", "00"), ("EN COURS", "00") };
            JournalScreenController ecran = MonterEcran();
            yield return null;   // l'écran se bâtit à `Start`
            AssertCompteurs("initial", zeros);
            ecran.PoserLaRuePourTest(new GetAmbientFeedResponseDto { events = new[] { Evt("e-1"), Evt("e-2") } });
            ecran.PoserLeMondePourTest(UnMonde());
            ecran.RendrePourTest(new GetNewsFeedResponseDto { beats = Unes(3), total = 35 });
            yield return MettreEnPage();
            AssertCompteurs("servi", ("DANS LA RUE", "02"), ("À LA UNE", "35"), ("EN COURS", "01"));
            typeof(JournalScreenController).GetMethod("RendreEtatIndisponible", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .Invoke(ecran, null);
            AssertCompteurs("indisponible", zeros);
        }

        /// <summary>J5 — la contraction au remplissage de `{district}` : les 18 noms servis après « à » et après « de », écrits en dur ; les cibles qui ne doivent PAS bouger.</summary>
        [Test]
        [Category("ScreenC1")]
        public void J5_LaContraction_DesDixHuitQuartiers()
        {
            var cas = new[]
            {
                ("Les Bassins", "aux Bassins", "des Bassins"), ("Quai-Nord", "à Quai-Nord", "de Quai-Nord"), ("Sarnes", "à Sarnes", "de Sarnes"),
                ("La Colonne", "à La Colonne", "de La Colonne"), ("Hautes-Marches", "à Hautes-Marches", "de Hautes-Marches"),
                ("Verrier", "à Verrier", "de Verrier"), ("Saint-Brand", "à Saint-Brand", "de Saint-Brand"), ("Le Treillis", "au Treillis", "du Treillis"),
                ("Marne-Basse", "à Marne-Basse", "de Marne-Basse"), ("Orsel", "à Orsel", "d’Orsel"), ("Les Entrepôts", "aux Entrepôts", "des Entrepôts"),
                ("Dépôt-Est", "à Dépôt-Est", "de Dépôt-Est"), ("Le Verre", "au Verre", "du Verre"), ("Place des Comptes", "à Place des Comptes", "de Place des Comptes"),
                ("La Chancellerie", "à La Chancellerie", "de La Chancellerie"), ("La Lisière", "à La Lisière", "de La Lisière"),
                ("Les Friches", "aux Friches", "des Friches"), ("Pont-Gris", "à Pont-Gris", "de Pont-Gris"),
            };
            Assert.AreEqual(18, cas.Length);
            string Rendre(string motif, string nom) => MafiaCleanCity.I18n.IcuFormat.Formater(motif, new Dictionary<string, string> { { "district", nom } });
            foreach (var (nom, avecA, avecDe) in cas)
            {
                Assert.AreEqual("parti " + avecA + ".", Rendre("parti à {district}.", nom));
                Assert.AreEqual("venu " + avecDe + ".", Rendre("venu de {district}.", nom));
            }
            Assert.AreEqual("Au Treillis", Rendre("À {district}", "Le Treillis"), "début de phrase");
            Assert.AreEqual("Des Friches", Rendre("De {district}", "Les Friches"));
            Assert.AreEqual("D’Orsel", Rendre("De {district}", "Orsel"));
            Assert.AreEqual("guide Le Treillis", Rendre("guide {district}", "Le Treillis"), "« de » n'est pas un mot entier dans « guide »");
            Assert.AreEqual("— Le Treillis", Rendre("— {district}", "Le Treillis"));
            Assert.AreEqual("made in Le Treillis", Rendre("made in {district}", "Le Treillis"));
            Assert.AreEqual("de Le Verre", MafiaCleanCity.I18n.IcuFormat.Formater("de {enseigne}", new Dictionary<string, string> { { "enseigne", "Le Verre" } }),
                "seul le trou `district` se contracte");
            Assert.AreEqual("de {district}", MafiaCleanCity.I18n.IcuFormat.Formater("de {district}", null), "valeur absente : le trou reste visible");
        }

        // ── Le semis de capture (f2 12/11) : ses parties PURES. Le semis lui-même écrit dans la pile et ne se joue qu'au créneau, par la capture. ──
        [Test]
        [Category("ScreenC1")]
        public void T8_LeSemisDeCapture_LitLHorloge_LesDistricts_EtRefuseUneRueVide()
        {
            Assert.AreEqual(17280L, SemisDuJournal.MinuteDeJeu("{\"payload\":{\"data\":{\"game_minute\":17280,\"game_day\":12}}}"));
            Assert.AreEqual(17280L, SemisDuJournal.MinuteDeJeu("{\"game_minute\": 17280.75}"), "une minute fractionnaire : sa partie entière");
            Assert.IsNull(SemisDuJournal.MinuteDeJeu("{\"game_minute\":null}"), "null n'est pas la minute 0");
            Assert.IsNull(SemisDuJournal.MinuteDeJeu("{}"));
            CollectionAssert.AreEqual(new[] { 16, 11 },
                SemisDuJournal.Districts("{\"buildings\":[{\"district_id\":16},{\"district_id\":11},{\"district_id\":16}]}"), "distincts, dans l'ordre servi");
            Assert.AreEqual(0, SemisDuJournal.Districts("{\"buildings\":[]}").Length);
            Assert.AreEqual(false, SemisDuJournal.Reclame("{\"gameDay\":12,\"claimed\":false}"));
            Assert.AreEqual(true, SemisDuJournal.Reclame("{\"claimed\": true}"));
            Assert.IsNull(SemisDuJournal.Reclame("{}"));
            Assert.AreEqual(1440L, SemisDuJournal.EntierServi("{\"game_minute\":17280,\"in_game_day_length_minutes\":1440}", "in_game_day_length_minutes"));
            Assert.IsNull(SemisDuJournal.EntierServi("{\"in_game_day_length_minutes\":0}", "in_game_day_length_minutes"), "0 ne divise rien : traité comme absent");
            Assert.IsNull(SemisDuJournal.EntierServi("{\"game_minute\":17280}", "in_game_day_length_minutes"), "absent : on ne suppose pas 1440");

            Assert.IsNull(SemisDuJournal.Refus(1, 2, 0), "« en cours » peut rester vide : la planche se prend");
            Assert.IsNull(SemisDuJournal.Refus(0, 1, 0), "la rue suffit");
            StringAssert.Contains("les trois fils sont vides", SemisDuJournal.Refus(0, 0, 0));
            string rueVide = SemisDuJournal.Refus(3, 0, 1);
            StringAssert.Contains("la rue", rueVide, "une planche sans brève de la rue est refusée : c'est elle que la marque demande");
            StringAssert.Contains("à la une 3 · dans la rue 0 · en cours 1", rueVide, "le refus dit LEQUEL des fils est vide");
        }
    }

    /// <summary>LE SEMIS DE CAPTURE DE ㊳ (décision f2 du 12/11, recette de BACK-2 lue au code du cumul back 44a645a2 :
    /// `scratchpad/relance-fraiche/back2-tri/RECETTE-SEAMS-JOURNAL-CAPTURE.md`, dépôt back).
    ///
    /// POURQUOI : sur la pile de dev les trois fils du Journal sont vides par construction (aucun tick nocturne n'y tourne), donc une capture de ㊳
    /// montre « rien ne bouge » et jamais la rue ni la brève visée.
    ///
    /// ⛔ CE QUE CET OUTIL ÉCRIT DANS LA VILLE PARTAGÉE DE LA PILE DE DEV — il ne purge RIEN, tout reste :
    ///   1. `POST /v1/_test/ambient/run-daily-tick {gameMinute}` — le VRAI tick ambient, ville-global : des brèves `live` dans les 18 districts pour
    ///      ce jour de jeu (rien si le jour est déjà réclamé pour un district). ⚠️ Il commence par BALAYER : toute brève `live` échue à ce
    ///      `gameMinute` passe à `expired`, pour TOUS les comptes (c'est ce que fait la production chaque nuit).
    ///   2. `POST /v1/_test/news/run-daily-tick {gameDay}` — la presse du MÊME jour (sa matière sûre est l'ambient de ce jour) : jusqu'à 5 brèves,
    ///      visibles par tous les joueurs pendant 48 h réelles.
    ///   3. `POST /v1/_test/effect-engine/seed-random-world-event-active {templateId, districtId, startedAtGameDay, expiresAtGameDay}` — UNE ligne
    ///      random-world SEMÉE, PAS UNE ACTIVATION : ni modificateur de district ni baisse de cohésion, sévérité `faint`, phase `lingering`. ⚠️ Elle
    ///      n'est pas sans trace : elle consomme le cooldown de 30 jours de ce district et compte dans le plafond global de 6 événements, et aucun
    ///      seam ne la supprime. Le tick random-world n'est PAS appelé (≈ 0,56 % par jour pour un district donné, effets sur tous ses joueurs).
    ///
    /// ⛔ CE QU'IL NE FAIT PAS : aucune mutation du compte de capture (il est GELÉ : `SeederSupport.RefuserMutationSurCompteGele` ; son horloge n'est
    /// pas avancée, elle est seulement LUE par `GET /v1/me/clock`), aucun jeton staff, aucune route `/v1/admin`.
    /// SEMER SEULEMENT SI VIDE : rien n'est écrit quand la rue sert déjà une brève, et la boucle s'arrête DÈS qu'elle en sert une — deux captures de
    /// suite ne font pas dériver la pile. Un compte sans bâtiment n'est pas semé du tout (son fil ne lui montrerait rien).
    /// ⚠️ Écart assumé à la lettre « si les TROIS fils sont vides » : le déclencheur est la RUE vide. La presse vit 48 h réelles ; avec une une
    /// encore servie et une rue vide, attendre les trois vides bloquerait la capture deux jours, puisqu'une planche sans rue est refusée.</summary>
    public static class SemisDuJournal
    {
        public const string GabaritSeme = "halgren_tannery_hailstorm";   // forçable, résolu par la phase 1 du tick grâce à `expiresAtGameDay` (BACK-2)
        /// <summary>k = 0 … PasMax : chaque pas rejoue ambient un jour plus loin, et son balayage expire davantage de brèves des autres comptes.</summary>
        public const int PasMax = 2;
        public const string MentionMonde = "ligne random-world semée, pas une activation";

        public sealed class Etat
        {
            public int Une, Rue, Monde;
            public bool LectureEchouee;
            public bool MondeSeme;
            public string Journal = "";
            /// <summary>Chaque ligne part AUSSI au journal du run tout de suite : une interruption ne perd pas la trace de ce qui a été écrit dans la pile.</summary>
            public void Noter(string ligne) { Journal += (Journal.Length > 0 ? " | " : "") + ligne; Debug.Log("[CAPTURE-JOURNAL] semis · " + ligne); }
        }

        /// <summary>`game_minute` de `GET /v1/me/clock`, partie entière ; null si la clé manque ou vaut null (jamais un 0 par défaut).</summary>
        public static long? MinuteDeJeu(string corps)
        {
            var m = System.Text.RegularExpressions.Regex.Match(corps ?? "", "\"game_minute\"\\s*:\\s*(\\d+)");
            return m.Success && long.TryParse(m.Groups[1].Value, out long v) ? v : (long?)null;
        }

        /// <summary>Un entier positif SERVI sous cette clé (`in_game_day_length_minutes` de `GET /v1/me/clock` : la durée du jour est un réglage du back,
        /// jamais un 1440 supposé) ; null si la clé manque, vaut null ou 0.</summary>
        public static long? EntierServi(string corps, string cle)
        {
            var m = System.Text.RegularExpressions.Regex.Match(corps ?? "", "\"" + System.Text.RegularExpressions.Regex.Escape(cle) + "\"\\s*:\\s*(\\d+)");
            return m.Success && long.TryParse(m.Groups[1].Value, out long v) && v > 0 ? v : (long?)null;
        }

        /// <summary>Les `district_id` de `GET /v1/me/buildings`, distincts, dans l'ordre servi.</summary>
        public static int[] Districts(string corps)
        {
            var vus = new List<int>();
            foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(corps ?? "", "\"district_id\"\\s*:\\s*(\\d+)"))
                if (int.TryParse(m.Groups[1].Value, out int d) && !vus.Contains(d)) vus.Add(d);
            return vus.ToArray();
        }

        /// <summary>`claimed` de la réponse du tick de presse ; null si la clé manque.</summary>
        public static bool? Reclame(string corps)
        {
            var m = System.Text.RegularExpressions.Regex.Match(corps ?? "", "\"claimed\"\\s*:\\s*(true|false)");
            return m.Success ? m.Groups[1].Value == "true" : (bool?)null;
        }

        /// <summary>L'ANTI-VACUITÉ : null si la planche peut se prendre, sinon la raison du refus — qui dit LEQUEL des fils est vide. « En cours » peut
        /// rester vide ; la rue non : c'est elle que la brève visée demande.</summary>
        public static string Refus(int une, int rue, int monde)
        {
            string comptes = $"à la une {une} · dans la rue {rue} · en cours {monde}";
            if (une == 0 && rue == 0 && monde == 0)
                return $"CAPTURE REFUSÉE : les trois fils sont vides ({comptes}) — la planche montrerait « rien ne bouge » sous le nom du Journal.";
            if (rue == 0)
                return $"CAPTURE REFUSÉE : la rue (ambient) est vide ({comptes}) — aucune brève à viser, la marque ne peut pas être montrée.";
            return null;
        }

        private static IEnumerator Lire(string baseUrl, string jeton, Etat e)
        {
            var client = new JournalClient { BaseUrl = baseUrl };
            e.Une = e.Rue = e.Monde = 0;
            e.LectureEchouee = false;
            yield return client.GetNewsFeed(jeton, d => e.Une = d?.beats?.Length ?? 0, (c, m) => e.LectureEchouee = true);
            yield return client.GetAmbientFeed(jeton, d => e.Rue = d?.events?.Length ?? 0, (c, m) => e.LectureEchouee = true);
            yield return client.GetRandomWorldActive(jeton, d => e.Monde = d?.events?.Length ?? 0, (c, m) => e.LectureEchouee = true);
        }

        private static IEnumerator Appeler(string verbe, string url, string json, string jeton, System.Action<long, string> fin)
        {
            using (var req = new UnityEngine.Networking.UnityWebRequest(url, verbe))
            {
                if (json != null) req.uploadHandler = new UnityEngine.Networking.UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(json));
                req.downloadHandler = new UnityEngine.Networking.DownloadHandlerBuffer();
                MafiaCleanCity.ClientHttp.Json(req);
                if (verbe == "POST") MafiaCleanCity.ClientHttp.Idempotent(req);   // non exigée par les seams `_test` (sans authentification non plus), inoffensive
                if (!string.IsNullOrEmpty(jeton)) MafiaCleanCity.ClientHttp.Authentifier(req, jeton);
                MafiaCleanCity.ClientHttp.Delai(req, DelaiParAppelS);
                yield return req.SendWebRequest();
                fin(req.responseCode, req.downloadHandler != null ? req.downloadHandler.text : "");
            }
        }

        /// <summary>Pire cas du semis : 2 lectures + 3 pas de 2 ticks + 1 insertion = 9 appels × 45 s, plus les relectures — sous le [Timeout] de la capture.</summary>
        public const int DelaiParAppelS = 45;
        private static bool Ok(long code) => code >= 200 && code < 300;

        /// <summary>Lit les trois fils ; si la rue est vide, sème (voir l'en-tête de la classe) ; relit. Ne lève rien : le verdict est `Refus`, posé par la
        /// capture sur ce que l'ÉCRAN montre. `e.Journal` dit tout ce qui a été lu et écrit.</summary>
        public static IEnumerator PeuplerSiVide(string baseUrl, string jeton, Etat e)
        {
            string racine = baseUrl.TrimEnd('/');
            yield return Lire(racine, jeton, e);
            e.Noter($"avant : à la une {e.Une} · dans la rue {e.Rue} · en cours {e.Monde}" + (e.LectureEchouee ? " (une lecture a ÉCHOUÉ)" : ""));
            if (e.LectureEchouee) { e.Noter("rien semé : on ne sème pas sur une lecture en échec"); yield break; }
            if (e.Rue > 0) { e.Noter("rien semé : la rue sert déjà une brève"); yield break; }

            long code = 0; string corps = "";
            yield return Appeler("GET", racine + "/v1/me/clock", null, jeton, (c, t) => { code = c; corps = t; });
            long? minute = Ok(code) ? MinuteDeJeu(corps) : null;
            long? duJour = Ok(code) ? EntierServi(corps, "in_game_day_length_minutes") : null;
            if (minute == null || duJour == null)
            { e.Noter($"rien semé : `game_minute` ou `in_game_day_length_minutes` illisible sur /v1/me/clock ({code})"); yield break; }
            long minutesParJour = duJour.Value;
            yield return Appeler("GET", racine + "/v1/me/buildings", null, jeton, (c, t) => { code = c; corps = t; });
            int[] districts = Ok(code) ? Districts(corps) : new int[0];
            e.Noter($"horloge du compte LUE (non avancée) : minute {minute}, jour {minute.Value / minutesParJour} ({minutesParJour} min par jour, servi) ; districts du compte : [{string.Join(", ", districts)}]");
            if (districts.Length == 0)
            { e.Noter($"rien semé : le compte ne possède aucun bâtiment (/v1/me/buildings {code}) — le fil de la rue ne lui montrerait rien, quoi qu'on sème"); yield break; }

            for (int k = 0; k <= PasMax; k++)
            {
                long gm = minute.Value + minutesParJour * k;
                long jour = gm / minutesParJour;
                yield return Appeler("POST", racine + "/v1/_test/ambient/run-daily-tick", "{\"gameMinute\":" + gm + "}", null, (c, t) => { code = c; corps = t; });
                e.Noter($"k={k} tick ambient gameMinute={gm} → {code} (balaie aussi les brèves échues des autres comptes)");
                yield return Appeler("POST", racine + "/v1/_test/news/run-daily-tick", "{\"gameDay\":" + jour + "}", null, (c, t) => { code = c; corps = t; });
                bool? reclame = Ok(code) ? Reclame(corps) : null;
                e.Noter($"k={k} tick presse gameDay={jour} → {code}, claimed={(reclame.HasValue ? (reclame.Value ? "true" : "false") : "?")}");
                yield return Lire(racine, jeton, e);
                e.Noter($"k={k} relu : à la une {e.Une} · dans la rue {e.Rue} · en cours {e.Monde}");
                if (e.LectureEchouee) { e.Noter($"k={k} : une relecture a ÉCHOUÉ, arrêt du semis (les comptes ci-dessus ne valent rien)"); yield break; }
                // ⛔ ON S'ARRÊTE DÈS QUE LA RUE EST SERVIE : la planche est prenable (`Refus`), et un pas de plus coûterait à toute la ville un balayage
                // et un jour de presse réclamé pour de bon. Une une restée vide (presse de ce jour déjà réclamée) n'est PAS une raison de continuer.
                if (e.Rue > 0) break;
            }

            if (e.Monde == 0)
            {
                long jour0 = minute.Value / minutesParJour;
                string json = "{\"templateId\":\"" + GabaritSeme + "\",\"districtId\":" + districts[0] + ",\"startedAtGameDay\":" + jour0
                            + ",\"expiresAtGameDay\":" + (jour0 + 3) + "}";
                yield return Appeler("POST", racine + "/v1/_test/effect-engine/seed-random-world-event-active", json, null, (c, t) => { code = c; corps = t; });
                e.MondeSeme = Ok(code);
                e.Noter($"« en cours » : {MentionMonde} ({GabaritSeme}, district {districts[0]}, jour {jour0}) → {code}");
                yield return Lire(racine, jeton, e);
                e.Noter($"après : à la une {e.Une} · dans la rue {e.Rue} · en cours {e.Monde}");
            }
        }
    }
}
