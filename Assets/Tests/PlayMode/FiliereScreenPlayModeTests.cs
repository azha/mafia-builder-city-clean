using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.TestTools;
using MafiaCleanCity.Operational;
using MafiaCleanCity.Tests;   // SeederSupport.SafeCallsign
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Operational.Tests
{
    /// <summary>screen_c2 « Filiere » — squelette de suite généré par Tools/nouvel-ecran.py.
    ///
    /// ⛔ CE QUE CE SQUELETTE COUVRE : le montage structurel (CanvasRenderer, MaskableGraphic) et
    /// la capture pour le juge visuel. ⛔ CE QU'IL NE COUVRE PAS, et c'est // MÉTIER ICI partout
    /// où il manque : le PARCOURS joueur qui atteint cet écran (doctrine 4-couches, `CLAUDE.md`
    /// § « quatre couches ») — signup → `session/open` → la route, jamais un seed SQL sans le
    /// dire dans le nom du test. Le patron complet est `ReputationScreenPlayModeTests` (㊲,
    /// `pilote-B`) : `OuvrirJoueurFrais()` (signup + `session/close` défensif + lecture d'un
    /// lieutenant du kit de départ) — à adapter ici selon ce que `GetLaundering` exige
    /// réellement comme précondition.</summary>
    // ⛔ `ScreenC2` est posée TEST PAR TEST, pas sur la classe (lot de classe du 2026-09-24) : posée sur la classe, elle emportait la
    // capture (Cliche…) avec l'écran — une capture exige l'identité de capture et écrit des PNG. La capture ne porte que sa catégorie.
    public class FiliereScreenPlayModeTests
    {
        // ⛔ TD-576, CLASSE « CATALOGUE » (2026-09-23) — cette classe charge le catalogue i18n (directement, ou en montant un
        // écran / le shell / la scène du build qui l'amorce) et ne le rendait JAMAIS : global statique, il passait à la classe
        // suivante. Mesuré : le 1er cas d'`ArchetypeServi_…` a hérité d'un bundle réel laissé en amont. Rendu à chaque test ;
        // la garde de sortie de MafiaCI nomme toute classe qui le laisserait encore chargé.
        [TearDown] public void OublierLeCatalogue() { MafiaCleanCity.I18n.I18nCatalog.Oublier(); MafiaCleanCity.I18n.I18nCatalog.LeverLEpingle(); MafiaCleanCity.I18n.I18nCatalog.LocaleVoulue = "en"; }

        // Captures sur le vrai bundle, déclarées `Fr` : la classe épingle `fr` (lue dans `Amorcer`, l'épingle survit au boot).
        [SetUp] public void EpinglerLeFrancais() => MafiaCleanCity.I18n.I18nCatalog.EpinglerLaLangue("fr");

        private GameObject hostGo;

        [TearDown]
        public void TearDown()
        {
            MafiaCleanCity.CityMap.DemoIdentityResolver.SortirModeCapture(GetType().Name);   // mode capture levé en fin de test (voie 1, 22/09)
            GameObject reste = GameObject.Find("FiliereRoot");
            while (reste != null) { Object.DestroyImmediate(reste); reste = GameObject.Find("FiliereRoot"); }
            if (hostGo != null) Object.Destroy(hostGo);
            hostGo = null;
        }

        /// <summary>La racine RÉELLE de l'écran n'est PAS `hostGo` : hors shell, le contrôleur
        /// découvre un Canvas et bâtit dessous (patron ㊲, ligne pour ligne). Chercher
        /// `hostGo.GetComponentsInChildren` rendrait ZÉRO en silence.</summary>
        private GameObject RacineEcran()
        {
            GameObject r = GameObject.Find("FiliereRoot");
            Assert.IsNotNull(r, "FiliereRoot introuvable : le contrôleur n'a pas construit sa " +
                                "mise en page (ni sous mountParent, ni sous un Canvas découvert)");
            return r;
        }

        private FiliereScreenController MonterEcran()
        {
            hostGo = new GameObject("FiliereScreen", typeof(RectTransform));
            var ecran = hostGo.AddComponent<FiliereScreenController>();
            return ecran;
        }

        // ═══ 1. GARDE STRUCTURELLE — ne lit aucun pixel, ne dépend d'aucune résolution ═══════

        /// <summary>⛔ TOUT `Graphic` PORTE SON `CanvasRenderer`, et TOUT Graphic sous ce fond
        /// est `MaskableGraphic` (donc masquable par un futur `Mask` parent) — patron ㊲, garde
        /// structurelle AVANT toute garde de valeur (c'est celle qui a fermé la classe
        /// "occlusion par fratrie" en 12 lignes là où 4 tours de gardes pixel n'y voyaient rien).
        ///
        /// ⚠️ Anti-vacuité : `AddComponent<FiliereScreenController>()` seul construit déjà le
        /// fond de `BuildLayout()` (appelé depuis `Awake()`), donc CETTE garde mord même sur le
        /// squelette non rempli — au moins 1 Graphic (le fond). Une fois le MÉTIER ICI de
        /// `BuildLayout()` rempli, relever le plancher `Assert.Greater(comptes, 1, ...)` vers une
        /// valeur qui reflète le contenu réel (㊲ l'a posé à 10).</summary>
        [UnityTest]
        [Category("ScreenC2")]
        public IEnumerator ScreenC2S1_ToutGraphic_PorteSonCanvasRenderer()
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
        [UnityTest, Category("ClicheC2")]
        public IEnumerator ScreenC2C1_CapturerPourLeJugeVisuel_DeuxResolutions()
        {
            // ⛔⛔ ON SE CONNECTE AU COMPTE SERVI, ET C'EST TOUT LE SUJET DE CETTE CAPTURE.
            // Cette suite ne s'authentifiait PAS : l'écran était monté sans jeton, `Amorcer()`
            // sortait aussitôt, et la capture photographiait un écran JAMAIS CHARGÉ. Mesuré le
            // 2026-09-04 sur 17 suites de capture — 12 photographiaient un monde vide.
            // ★ *Une capture ne mesure pas l'écran : elle mesure l'écran ET le monde qu'on lui a
            //   donné.* Sans données, « l'écran est cassé » et « l'écran montre correctement
            //   qu'il n'y a rien » rendent EXACTEMENT la même image, et aucune garde de pixels ne
            //   les sépare — c'est ce qui a permis à la garde `horsFond` de certifier le vide
            //   pendant des semaines.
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
            var (idCapture, mdpCapture) = MafiaCleanCity.Shell.Tests.CaptureSousShell.IdentiteDeCaptureOuEchoue("screen_c2");
            yield return auth.SignIn(idCapture, mdpCapture,
                                     t => token = t, e => err = e);
            Assert.IsNull(err, $"connexion au compte de démo échouée : {err}");
            // garde d'EFFET (22/09, « toute planche porte la preuve de l'effet ») — `GET /v1/me` avec le jeton réellement utilisé,
            // confronté à l'identité annoncée, AVANT tout PNG.
            yield return MafiaCleanCity.Shell.Tests.CaptureSousShell.IdentiteConnecteeOuEchoue(token, idCapture, "screen_c2");

            var ecran = MonterEcran();
            ecran.SetToken(token);
            yield return null;
            yield return ecran.Charger();
            yield return null;

            // ⛔ LE VIDE RENDU ET LE VIDE SUBI ONT LA MÊME IMAGE (patron ㊴). Sans ces deux
            // gardes, une route en panne donnerait une capture d'état d'indisponibilité qu'on
            // publierait comme un écran nominal.
            Assert.IsNull(ecran.DerniereErreur,
                // ⛔ LE CODE SEUL NE SUFFIT PAS. Première version : elle imprimait « code 422 »
                // et rien d'autre — j'ai dû relancer un run entier pour apprendre POURQUOI.
                // *Une garde qui nomme le symptôme sans le motif coûte un aller-retour à chaque
                // fois qu'elle mord*, et c'est justement quand elle mord qu'on est pressé.
                $"la route a échoué (code {ecran.DernierCodeErreur} — {ecran.DerniereErreur}) : " +
                "la capture montrerait l'état d'indisponibilité, pas les données");
            Assert.IsNotNull(ecran.DernierChargement, "aucun corps reçu — rien à photographier");

            // ⛔⛔ ASSURER CE QUE L'IMAGE MONTRE, PAS CE QUE LE CONTRÔLEUR SAIT.
            // Mesuré le 2026-09-04 : ce test est sorti VERT 2/2 — corps reçu, aucune erreur — et
            // la capture montrait « EN ATTENTE · La filière n'a pas encore été interrogée », tous
            // compteurs à 00, avec la bande de compteurs dessinée DEUX FOIS.
            // ★ *Mes deux gardes lisaient l'objet `ecran` ; l'appareil photographiait la scène.*
            //   Rien ne garantissait que ce soient le même écran. Un contrôleur peut avoir reçu
            //   son corps pendant qu'une AUTRE racine, plus ancienne, occupe le canvas — et
            //   `GameObject.Find` rend la PREMIÈRE, pas la vivante.
            // ⇒ Deux faits sur la SCÈNE, pas sur l'objet : une seule racine, et le rendu terminé.
            var racines = new List<GameObject>();
            foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
                if (t.name == "FiliereRoot") racines.Add(t.gameObject);
            Assert.AreEqual(1, racines.Count,
                $"{racines.Count} racines « FiliereRoot » dans la scène : la capture en " +
                "photographie UNE, et rien ne dit que c'est celle qui a chargé.");
            // ⛔⛔ ET UNE GARDE SUR LE CONTENU — c'est celle qui manquait, et son absence a coûté
            // un écran entier. `RenduTermine` était VRAI, une seule racine existait, aucune erreur
            // réseau : trois assertions vertes sur un écran qui affichait « EN ATTENTE » et trois
            // compteurs à « 00 », parce que `AppliquerEtat` était vide (`// MÉTIER ICI`).
            // ★ *`RenduTermine` dit que le code a FINI, jamais que l'écran a CHANGÉ.* Un drapeau
            //   posé en fin de méthode est vrai même si la méthode ne fait rien.
            // ⇒ On lit donc l'écran lui-même : le compteur d'étapes ne peut pas rester à « 00 »
            //   quand le serveur a rendu des étapes.
            int etapesServies = ecran.DernierChargement.stages == null
                ? 0 : ecran.DernierChargement.stages.Length;
            Assert.Greater(etapesServies, 0,
                "le compte de démo ne sert aucune étape : la planche ne montrerait rien, et ce " +
                "n'est pas un défaut d'écran mais un monde vide");
            var textes = new List<string>();
            foreach (TMPro.TextMeshProUGUI t in racines[0].GetComponentsInChildren<TMPro.TextMeshProUGUI>(true))
                textes.Add(t.text);
            Assert.IsTrue(textes.Contains(etapesServies.ToString("00")),
                $"le serveur a rendu {etapesServies} étape(s) et aucun texte de l'écran ne porte " +
                $"« {etapesServies:00} » : l'écran n'a pas appliqué ce qu'il a reçu. " +
                "Textes lus : " + string.Join(" · ", textes));

            Assert.IsTrue(ecran.RenduTermine,
                "le contrôleur n'a pas déclaré son rendu terminé : le corps est arrivé mais " +
                "l'écran ne l'a pas encore appliqué — photographier ici montrerait l'état initial");

            yield return CapturerA(1080, 1920, "Assets/Screenshots/screen_c2_1080x1920.png");
            yield return CapturerA(1080, 2400, "Assets/Screenshots/screen_c2_1080x2400.png");
        }

        private IEnumerator CapturerA(int largeur, int hauteur, string chemin)
        {
            GameObject racine = RacineEcran();
            Canvas canvas = racine.GetComponentInParent<Canvas>();
            Assert.IsNotNull(canvas, "FiliereRoot n'est sous aucun Canvas : rien ne peut être rendu");

            RenderMode modeAvant = canvas.renderMode;
            Camera cameraAvant = canvas.worldCamera;
            float planAvant = canvas.planeDistance;

            var rt = new RenderTexture(largeur, hauteur, 24, RenderTextureFormat.ARGB32);
            var camGo = new GameObject("CaptureCamScreenC2");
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

        // ═══ 3. ㊵ juge r-2026-12-22 — lueurs (B1), cerne refermé (B2), police des compteurs (B3) ═══════════════

        /// <summary>État FABRIQUÉ (planque pleine, aucun nœud), rendu en 1080×2400 sous une barre d'onglets PUBLIÉE de 150. Structure d'abord
        /// (chaque lueur a son `CanvasRenderer` et précède le chiffre dans la fratrie), puis l'EFFET : un pixel à 2 px CSS de l'encre du « 00 »
        /// s'éclaire avec la lueur et s'éteint sans elle. Contrôle positif : ce même delta doit dépasser 6/255 (une lueur absente ou
        /// invisible rend 0) ; contrôle négatif : un pixel hors du sprite ne bouge pas entre les deux rendus.</summary>
        [UnityTest]
        [Category("ScreenC2")]
        public IEnumerator ScreenC2P1_LueursDesCompteurs_CerneRefermeAuDessusDesOnglets()
        {
            float hautAvant = MafiaCleanCity.Shell.ShellChrome.TopInsetPx, basAvant = MafiaCleanCity.Shell.ShellChrome.BottomInsetPx;
            MafiaCleanCity.Shell.ShellChrome.PublierInsets(hautAvant, 150f);
            var camGo = new GameObject("CamLueur");
            var rt = new RenderTexture(1080, 2400, 24);
            var lu = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            // Le canvas existe et son échelle est appliquée AVANT le montage, comme dans le shell : sur un canvas né à l'instant, les `Px()`
            // de `BuildLayout` (le padding bas) se calculent à l'échelle 1 et ne suivent plus (garde rouge à tort, runs du 22/12).
            var canvasGo = new GameObject("CanvasP1", typeof(Canvas), typeof(CanvasScaler));
            try
            {
                Camera cam = camGo.AddComponent<Camera>();
                cam.orthographic = true;
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = Color.black;
                cam.targetTexture = rt;
                Canvas canvas = canvasGo.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = cam;
                CanvasScaler echelle = canvasGo.GetComponent<CanvasScaler>();   // les réglages de `CanvasRacine.Creer`
                echelle.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                echelle.referenceResolution = new Vector2(1280, 720);
                yield return null;
                yield return null;

                var ecran = MonterEcran();
                hostGo.transform.SetParent(canvasGo.transform, false);   // le shell parente l'hôte ; `SetMountParent` l'étire, il ne le parente pas
                ecran.SetMountParent(canvasGo.transform);
                ecran.PoserLaPlanquePourTest("FULL", "facade", "planque");
                ecran.RendrePourTest(new LaunderingPipelineDto { stages = new LaunderingStageDto[0] });
                yield return null;
                yield return null;
                Canvas.ForceUpdateCanvases();
                Transform racine = RacineEcran().transform;

                for (int i = 0; i < 3; i++)
                {
                    Transform boite = racine.Find("Compteurs/Compteur" + i);
                    Transform nombre = boite.Find("Nombre");
                    foreach (string nom in new[] { FiliereScreenController.NomLueurDeBoite, FiliereScreenController.NomHaloDeChiffre })
                    {
                        Transform l = boite.Find(nom);
                        Assert.IsNotNull(l, $"Compteur{i}/{nom}");
                        Assert.IsNotNull(l.GetComponent<CanvasRenderer>(), $"Compteur{i}/{nom} : sans CanvasRenderer, rien ne dessine");
                        Assert.IsNotNull(l.GetComponent<Image>().sprite, $"Compteur{i}/{nom}");
                        Assert.Less(l.GetSiblingIndex(), nombre.GetSiblingIndex(), $"Compteur{i}/{nom} se dessine SOUS le chiffre");
                    }
                    Assert.AreSame(MafiaCleanCity.Theme.DesignTokens.Current.primaryFont, nombre.GetComponent<TMPro.TextMeshProUGUI>().font,
                        "`.fen b` : DejaVu Sans, pas la serif");
                }

                // ── B2 : le cerne ferme au-dessus des onglets, sous le dernier bloc du pied ──
                var decor = racine.Find("Decor").GetComponent<MafiaCleanCity.Shell.DecorPose>();
                Assert.AreEqual(150f, decor.Cerne.offsetMin.y, 0.5f, "le cerne s'arrête au-dessus de la barre publiée");
                var coins = new Vector3[4];
                ((RectTransform)decor.Cerne.Find("Trait")).GetWorldCorners(coins);
                float basDuTrait = racine.InverseTransformPoint(coins[0]).y;
                ((RectTransform)racine.Find("Pied/SousBlanchir")).GetWorldCorners(coins);
                float basDuPied = racine.InverseTransformPoint(coins[0]).y;
                float neufCss = MafiaCleanCity.Shell.EchelleMaquette.Px(9f, (RectTransform)racine, MafiaCleanCity.Shell.EchelleMaquette.LargeurEcransBrennar6);
                Assert.AreEqual(neufCss, basDuPied - basDuTrait, 3f, "9 px CSS entre le dernier bloc et le cerne — "
                    + $"trait {basDuTrait}, note {basDuPied}, racine {((RectTransform)racine).rect}, "
                    + $"padding bas {racine.GetComponent<VerticalLayoutGroup>().padding.bottom}, pied {((RectTransform)racine.Find("Pied")).rect}");

                // ── l'interlettrage, mesuré sur l'ENCRE rendue (juge ㊵ r2 F2/F7) ──
                VerifierSuivi(cam, rt, racine.Find("Enseigne/SousTitre").GetComponent<TMPro.TextMeshProUGUI>(), 0.34f);
                VerifierSuivi(cam, rt, racine.Find("Panneau/SurTitre").GetComponent<TMPro.TextMeshProUGUI>(), 0.19f);

                // ── B1 : l'EFFET — sur une chaîne SERVIE : la chaîne vide n'a plus de compteurs (O13). Aucun écart ⇒ le 3ᵉ dit « 00 ». ──
                ecran.RendrePourTest(new LaunderingPipelineDto { stages = new[] { new LaunderingStageDto { node = "n1", cleanliness_band = "DIRTY" } } });
                yield return null;
                yield return null;
                Canvas.ForceUpdateCanvases();
                Assert.AreEqual("00", racine.Find("Compteurs/Compteur2/Nombre").GetComponent<TMPro.TextMeshProUGUI>().text, "prémisse : la lueur est taillée pour « 00 »");
                var halo = (RectTransform)racine.Find("Compteurs/Compteur2/" + FiliereScreenController.NomHaloDeChiffre);
                float l43 = halo.rect.width;   // 19 d'encre + 6σ = 43 px CSS
                Vector3 pres = cam.WorldToScreenPoint(halo.TransformPoint(new Vector3(halo.rect.center.x + l43 * 11.5f / 43f, halo.rect.center.y)));
                Vector3 loin = cam.WorldToScreenPoint(halo.TransformPoint(new Vector3(halo.rect.center.x + l43 * 29f / 43f, halo.rect.center.y)));
                float presAvec = Luminance(cam, rt, lu, pres), loinAvec = Luminance(cam, rt, lu, loin);
                halo.GetComponent<Image>().enabled = false;
                yield return null;
                Canvas.ForceUpdateCanvases();
                float presSans = Luminance(cam, rt, lu, pres), loinSans = Luminance(cam, rt, lu, loin);
                Assert.Greater(presAvec - presSans, 6f, $"la lueur ne produit pas de pixels ({presSans} -> {presAvec}, /255)");
                Assert.AreEqual(loinSans, loinAvec, 1f, "contrôle négatif : hors du sprite, rien ne change");
            }
            finally
            {
                Object.Destroy(canvasGo);
                Object.Destroy(camGo);
                Object.Destroy(lu);
                rt.Release();
                MafiaCleanCity.Shell.ShellChrome.PublierInsets(hautAvant, basAvant);
            }
        }

        /// <summary>La largeur d'encre rendue du texte, moins celle du même texte sans suivi, vaut (n − 1) × `em` × corps.</summary>
        private static void VerifierSuivi(Camera cam, RenderTexture rt, TMPro.TextMeshProUGUI t, float em)
        {
            float suivi = t.characterSpacing;
            float avec = LargeurDEncre(cam, rt, t);
            t.characterSpacing = 0f;
            float sans = LargeurDEncre(cam, rt, t);
            t.characterSpacing = suivi;
            RectTransform rect = t.rectTransform;
            float echelle = Vector2.Distance(cam.WorldToScreenPoint(rect.TransformPoint(Vector3.zero)),
                                             cam.WorldToScreenPoint(rect.TransformPoint(Vector3.right)));
            float attendu = (t.textInfo.characterCount - 1) * em * t.fontSize * echelle;
            Assert.Greater(attendu, 20f, $"{t.name} : prémisse, un texte est posé (« {t.text} »)");
            Assert.AreEqual(attendu, avec - sans, attendu * 0.1f,
                $"{t.name} : interlettrage .{em * 100f:0}em — encre {sans} -> {avec} px");
        }

        /// <summary>La largeur en pixels de ce que le texte dessine : colonnes qui diffèrent entre le rendu avec et sans lui.</summary>
        private static float LargeurDEncre(Camera cam, RenderTexture rt, TMPro.TextMeshProUGUI t)
        {
            t.ForceMeshUpdate();
            Color32[] avec = Cliche(cam, rt);
            t.enabled = false;
            Color32[] sans = Cliche(cam, rt);
            t.enabled = true;
            t.ForceMeshUpdate();
            int min = rt.width, max = -1;
            for (int i = 0; i < avec.Length; i++)
            {
                if (Mathf.Abs(avec[i].r - sans[i].r) + Mathf.Abs(avec[i].g - sans[i].g) + Mathf.Abs(avec[i].b - sans[i].b) <= 24) continue;
                int x = i % rt.width;
                if (x < min) min = x;
                if (x > max) max = x;
            }
            return max < 0 ? 0f : max - min + 1;
        }

        private static Color32[] Cliche(Camera cam, RenderTexture rt)
        {
            Canvas.ForceUpdateCanvases();
            cam.Render();
            var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGBA32, false);
            RenderTexture avant = RenderTexture.active;
            RenderTexture.active = rt;
            tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            tex.Apply();
            RenderTexture.active = avant;
            Color32[] pixels = tex.GetPixels32();
            Object.Destroy(tex);
            return pixels;
        }

        /// <summary>La clarté (moyenne des trois canaux, /255) d'un pixel rendu.</summary>
        private static float Luminance(Camera cam, RenderTexture rt, Texture2D lu, Vector3 point)
        {
            cam.Render();
            RenderTexture avant = RenderTexture.active;
            RenderTexture.active = rt;
            lu.ReadPixels(new Rect(Mathf.Floor(point.x), Mathf.Floor(point.y), 1, 1), 0, 0);
            lu.Apply();
            RenderTexture.active = avant;
            Color c = lu.GetPixel(0, 0);
            return (c.r + c.g + c.b) / 3f * 255f;
        }

        // MÉTIER ICI — ajouter ici les tests de PARCOURS (signup → session/open → la route) et
        // les tests d'état (AppliquerEtat sur un corps fabriqué via RendrePourTest), patron ㊲
        // §§ 1/3/5 de ReputationScreenPlayModeTests.
    
}
}