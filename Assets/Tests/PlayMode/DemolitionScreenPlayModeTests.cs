using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.TestTools;
using MafiaCleanCity.Operational;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Operational.Tests
{
    /// <summary>ecran_demolition « La démolition » — squelette de suite généré par Tools/nouvel-ecran.py.
    ///
    /// ⛔ CE QUE CE SQUELETTE COUVRE : le montage structurel (CanvasRenderer, MaskableGraphic) et
    /// la capture pour le juge visuel. ⛔ CE QU'IL NE COUVRE PAS, et c'est // MÉTIER ICI partout
    /// où il manque : le PARCOURS joueur qui atteint cet écran (doctrine 4-couches, `CLAUDE.md`
    /// § « quatre couches ») — signup → `session/open` → la route, jamais un seed SQL sans le
    /// dire dans le nom du test. Le patron complet est `ReputationScreenPlayModeTests` (㊲,
    /// `pilote-B`) : `OuvrirJoueurFrais()` (signup + `session/close` défensif + lecture d'un
    /// lieutenant du kit de départ) — à adapter ici selon ce que `GetFrictionState` exige
    /// réellement comme précondition.</summary>
    // ⛔ `EcranDemolition` est posée TEST PAR TEST, pas sur la classe (lot de classe du 2026-09-24) : posée sur la classe, elle emportait la
    // capture (Cliche…) avec l'écran — une capture exige l'identité de capture et écrit des PNG. La capture ne porte que sa catégorie.
    public class DemolitionScreenPlayModeTests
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
            MafiaCleanCity.Shell.JetonDeStructure.OublierPourTest();
            GameObject reste = GameObject.Find("DemolitionRoot");
            while (reste != null) { Object.DestroyImmediate(reste); reste = GameObject.Find("DemolitionRoot"); }
            if (hostGo != null) Object.Destroy(hostGo);
            hostGo = null;
        }

        /// <summary>La racine RÉELLE de l'écran n'est PAS `hostGo` : hors shell, le contrôleur
        /// découvre un Canvas et bâtit dessous (patron ㊲, ligne pour ligne). Chercher
        /// `hostGo.GetComponentsInChildren` rendrait ZÉRO en silence.</summary>
        private GameObject RacineEcran()
        {
            GameObject r = GameObject.Find("DemolitionRoot");
            Assert.IsNotNull(r, "DemolitionRoot introuvable : le contrôleur n'a pas construit sa " +
                                "mise en page (ni sous mountParent, ni sous un Canvas découvert)");
            return r;
        }

        private DemolitionScreenController MonterEcran()
        {
            hostGo = new GameObject("DemolitionScreen", typeof(RectTransform));
            var ecran = hostGo.AddComponent<DemolitionScreenController>();
            return ecran;
        }

        // ═══ 1. GARDE STRUCTURELLE — ne lit aucun pixel, ne dépend d'aucune résolution ═══════

        /// <summary>⛔ TOUT `Graphic` PORTE SON `CanvasRenderer`, et TOUT Graphic sous ce fond
        /// est `MaskableGraphic` (donc masquable par un futur `Mask` parent) — patron ㊲, garde
        /// structurelle AVANT toute garde de valeur (c'est celle qui a fermé la classe
        /// "occlusion par fratrie" en 12 lignes là où 4 tours de gardes pixel n'y voyaient rien).
        ///
        /// ⚠️ Anti-vacuité : `AddComponent<DemolitionScreenController>()` seul construit déjà le
        /// fond de `BuildLayout()` (appelé depuis `Awake()`), donc CETTE garde mord même sur le
        /// squelette non rempli — au moins 1 Graphic (le fond). Une fois le MÉTIER ICI de
        /// `BuildLayout()` rempli, relever le plancher `Assert.Greater(comptes, 1, ...)` vers une
        /// valeur qui reflète le contenu réel (㊲ l'a posé à 10).</summary>
        [UnityTest]
        [Category("EcranDemolition")]
        public IEnumerator EcranDemolitionS1_ToutGraphic_PorteSonCanvasRenderer()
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

        // ═══ L'ouverture à 1080×1920 (design `2026-12-24-coupe-ouverture.md` §5-§6) ═══════════════════════════════════════

        /// <summary>Les rangées remontent de 34 u à 1920 (et seulement là) : distance de haut à haut première rangée − tête, dans
        /// l'écran, inset du shell publié, liste au repos, 5 sites aux fiches lues, friction légère. ⛔ Les valeurs sont CALCULÉES
        /// depuis le code et les métriques des fontes, jamais encore jouées. Au-dessus de 16:9, en u : 197,1 (tête : « Raser un site »
        /// sur 1 ligne, sous-titre sur 1 ligne, 1065 u pour 1170 utiles) + 43 (marge du corps) + 176,2 (bloc global) + 21,3 + 62,8
        /// (titron) + 21,3 = 521,8 ; à 1920 : −17 (tête 47 → 30) −17 (corps 43 → 26) = 487,8.</summary>
        [UnityTest]
        [Category("EcranDemolition")]
        public IEnumerator Ouverture_LesRangeesRemontentDe34u_A1920Seulement()
        {
            var sites = Enumerable.Range(1, 5).Select(i => new DistrictBuildingDto
            {
                building = "b" + i, block_id = 1500 + i, operational_type = "lab", district_name = "La Lisière",
            }).ToArray();
            var mesures = new Dictionary<int, float>();
            foreach (var (hauteurPx, attendu) in new[] { (1920, 487.8f), (1921, 521.8f), (2400, 521.8f) })
            {
                var tel = new MafiaCleanCity.Tests.TelephoneDebout(hauteurPx);
                try
                {
                    var ecran = tel.Monter<DemolitionScreenController>();
                    ecran.PoserLesFichesPourTest(sites.ToDictionary(s => s.building, s => FicheDe("fair", "1000000")));
                    ecran.RendrePourTest(new GetFrictionStateResponseDto { friction_bucket = "light", friction_node_count = 0 }, batiments: sites);
                    yield return null;
                    Canvas.ForceUpdateCanvases();
                    yield return null;
                    RectTransform racine = tel.AssertPose("DemolitionRoot");
                    Transform tete = racine.Find("Corps/Tete"), rangee = racine.Find("Corps/Corps/Contenu/Site_1501");
                    Assert.IsNotNull(rangee, "anti-vacuité : la première rangée est posée");
                    mesures[hauteurPx] = HautDans(tel.Cadre, (RectTransform)tete) - HautDans(tel.Cadre, (RectTransform)rangee);
                    Assert.AreEqual(attendu, mesures[hauteurPx], 1f, $"première rangée − tête à 1080×{hauteurPx}");
                }
                finally
                {
                    tel.Dispose();
                    MafiaCleanCity.Shell.ShellChrome.PublierInsets(0f, 0f);   // un global qui fuit
                }
                yield return null;
            }
            Assert.AreEqual(34f, mesures[1921] - mesures[1920], 1f, "le seuil : 34 u de moins à 1920 qu'à 1921");
        }

        private static float HautDans(RectTransform repere, RectTransform rt)
        {
            var coins = new Vector3[4];
            rt.GetWorldCorners(coins);
            return repere.InverseTransformPoint(coins[1]).y;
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
        /// <summary>Capture authentifiée du contenu, pas seulement de sa charpente. Avant TD-541,
        /// `MonterEcran()` ne donnait aucun jeton : l'amorce sortait sans requête et la caméra
        /// photographiait un fond uniforme. Le test signe désormais avec l'identité de campagne,
        /// exige la friction servie et un rendu abouti, puis seulement écrit les PNG. Mesure du
        /// correctif : 3,270 % et 3,209 % d'encre, contre 0,000 % auparavant.</summary>
        [UnityTest, Category("ClicheDemolition")]
        public IEnumerator EcranDemolitionC1_CapturerPourLeJugeVisuel_DeuxResolutions()
        {
            var auth = new MafiaCleanCity.CityMap.AuthClient { BaseUrl = MafiaCleanCity.AdresseDuBack.Url };
            string token = null, erreurConnexion = null;
            var (identifiant, motDePasse) =
                MafiaCleanCity.Shell.Tests.CaptureSousShell.IdentiteDeCaptureOuEchoue("ecran_demolition");
            yield return auth.SignIn(identifiant, motDePasse,
                t => token = t, e => erreurConnexion = e);
            Assert.IsNull(erreurConnexion, $"connexion au compte de capture échouée : {erreurConnexion}");
            // garde d'EFFET (22/09, « toute planche porte la preuve de l'effet ») — `GET /v1/me` avec le jeton réellement utilisé,
            // confronté à l'identité annoncée, AVANT tout PNG.
            yield return MafiaCleanCity.Shell.Tests.CaptureSousShell.IdentiteConnecteeOuEchoue(token, identifiant, "ecran_demolition");

            var ecran = MonterEcran();
            // Laisser Start constater l'absence de jeton, puis déclencher exactement UN chargement.
            yield return null;
            ecran.SetToken(token);
            yield return ecran.Charger();
            yield return null;

            Assert.IsNull(ecran.DerniereErreur,
                $"la route a échoué ({ecran.DerniereErreur}) : la capture montrerait " +
                "l'état d'indisponibilité, pas la démolition");
            Assert.IsNotNull(ecran.DerniereFriction, "aucun corps de friction reçu — rien à photographier");
            Assert.Greater(ecran.RendusEffectues, 0, "le corps est arrivé mais aucun rendu n'a abouti");

            yield return CapturerA(1080, 1920, "Assets/Screenshots/ecran_demolition_1080x1920.png");
            yield return CapturerA(1080, 2400, "Assets/Screenshots/ecran_demolition_1080x2400.png");
        }

        private IEnumerator CapturerA(int largeur, int hauteur, string chemin)
        {
            GameObject racine = RacineEcran();
            Canvas canvas = racine.GetComponentInParent<Canvas>();
            Assert.IsNotNull(canvas, "DemolitionRoot n'est sous aucun Canvas : rien ne peut être rendu");

            RenderMode modeAvant = canvas.renderMode;
            Camera cameraAvant = canvas.worldCamera;
            float planAvant = canvas.planeDistance;

            var rt = new RenderTexture(largeur, hauteur, 24, RenderTextureFormat.ARGB32);
            var camGo = new GameObject("CaptureCamEcranDemolition");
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

        // MÉTIER ICI — ajouter ici les tests de PARCOURS (signup → session/open → la route) et
        // les tests d'état (AppliquerEtat sur un corps fabriqué via RendrePourTest), patron ㊲
        // §§ 1/3/5 de ReputationScreenPlayModeTests.

        // ═══ La ligne de site (㉝·80) — la décision de mise en page, falsifiable ════════════════

        [Test]
        [Category("EcranDemolition")]
        public void LigneDeSite_LEnseigneEstLeTitre_EtLeLieuVaEnSousLigne()
        {
            var b = new DistrictBuildingDto
            {
                building = "x", block_id = 1604, operational_type = "lab", district_name = "Les Friches",
                name_i18n = new BuildingNameI18nDto
                {
                    key = "game.fiction.building.name",
                    @params = new BuildingNameParamsDto { enseigne = "Imprimerie Skeld" },
                },
            };
            Assert.AreEqual("Imprimerie Skeld", DemolitionScreenController.NomDuSite(b),
                "le titre reste l'enseigne : « {enseigne} — {district}, îlot {n} » en titre ferait 41 caractères " +
                "à 9 px serif gras dans ~200 px et déborderait sur les enseignes longues");
            Assert.AreEqual("Les Friches, îlot 1604", DemolitionScreenController.LieuDuSite(b),
                "le lieu (㉝·80) passe en sous-ligne, devant le verdict");
            b.name_i18n.@params.block = "4";
            Assert.AreEqual("Les Friches, îlot 4", DemolitionScreenController.LieuDuSite(b),
                "le numéro est celui du nom du bâtiment (params.block, le lot), pas l'id global du bloc");
            var sans = new DistrictBuildingDto { building = "y", block_id = 7, operational_type = "stash", district_name = "La Chancellerie" };
            Assert.AreEqual("Local sans enseigne — La Chancellerie, îlot 7", DemolitionScreenController.NomDuSite(sans), "le repli ratifié porte le lieu");
            Assert.AreEqual("", DemolitionScreenController.LieuDuSite(sans), "le titre de repli porte déjà le lieu : rien en sous-ligne");
            Assert.AreEqual("Local sans enseigne — îlot 7", DemolitionScreenController.NomDuSite(new DistrictBuildingDto { building = "z", block_id = 7 }),
                "sans district servi, l'îlot seul — jamais un district inventé");
        }

        // ═══ La bande basse (juge visuel r-22/12, B1 et C2) ═══════════════════════════════════════════════════════════════════

        /// <summary>B1 : le filet haut de la bande basse survit au rendu (le vidage de la bande le détruisait). C2 : les textes du geste sont
        /// serrés à `line-height:1`. Deux rendus : le second vide une bande déjà vidée une fois.</summary>
        [UnityTest]
        [Category("EcranDemolition")]
        public IEnumerator Fabrique_BandeBasse_LeFiletSurvitAuRendu_EtLeGesteEstSerre()
        {
            var ecran = MonterEcran();
            var friction = new GetFrictionStateResponseDto { friction_bucket = "light", friction_node_count = 0 };
            ecran.RendrePourTest(friction);
            yield return null;
            ecran.RendrePourTest(friction);
            yield return null;
            Transform bas = RacineEcran().transform.Find("Corps/Bas");
            Assert.IsNotNull(bas, "la bande basse");
            Transform filet = bas.Find("Filet");
            Assert.IsNotNull(filet, "le filet haut de 2 px #2c3640 (`.dm-bas`) a disparu au rendu");
            Assert.AreEqual(DemolitionResolvers.BasFilet, filet.GetComponent<Image>().color);
            Assert.Greater(((RectTransform)filet).rect.width, 0f, "filet sans largeur : rien ne se dessine");
            Assert.Greater(((RectTransform)filet).rect.height, 0f, "filet sans épaisseur : rien ne se dessine");
            Transform geste = bas.Find("Geste");
            Assert.IsNotNull(geste, "anti-vacuité : le geste est posé");
            foreach (string nom in new[] { "Libelle", "Precision" })
                Assert.Less(geste.Find(nom).GetComponent<TMPro.TextMeshProUGUI>().lineSpacing, 0f, nom + " : interligne 1, plus serré que le naturel de la fonte");
        }

        // ═══ Le défilement (f2 08/10, E06 du créneau groupé) — l'EFFET, sur une liste qui déborde vraiment ═══════════════════

        /// <summary>« Le contenu dépasse mais le défilement ne déplace rien » (E06, 08/10) était une mesure prise HORS du régime de capture : sur compte
        /// neuf, les 4 sites TIENNENT à 1080×1920 et 1080×2400. Ce que le joueur réel peut avoir — « le monde réel en a dix-sept » (`ConstruireZoneCentrale`)
        /// — est fabriqué ici : 17 sites, état léger. EFFET : la fenêtre a une hauteur positive, le contenu la dépasse, le ScrollRect le remonte de TOUTE
        /// sa course et le 17ᵉ site entre dans la fenêtre — aucun site injoignable sous la coupe.</summary>
        [UnityTest]
        [Category("EcranDemolition")]
        public IEnumerator Fabrique_DixSeptSites_LaListeDefileJusquAuBout_LeDernierSiteEntreDansLaFenetre()
        {
            const int n = 17;
            var sites = Enumerable.Range(1, n).Select(i => new DistrictBuildingDto
            {
                building = "b" + i, block_id = 1500 + i, operational_type = "lab", district_name = "La Lisière",
            }).ToArray();
            var ecran = MonterEcran();
            ecran.RendrePourTest(new GetFrictionStateResponseDto { friction_bucket = "light", friction_node_count = 0 }, batiments: sites);
            yield return null;
            yield return null;
            GameObject racine = RacineEcran();
            Assert.Greater(ecran.RendusEffectues, 0, "anti-vacuité : l'écran a rendu");
            var listes = racine.GetComponentsInChildren<MafiaCleanCity.Shell.ListeDefilante>(false);
            Assert.AreEqual(1, listes.Length, "une seule liste défilante : la zone centrale");
            Transform dernier = racine.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "Site_" + (1500 + n));
            Assert.IsNotNull(dernier, $"Site_{1500 + n} introuvable : les {n} sites ne sont pas tous rendus");
            var c = MafiaCleanCity.CityMap.Tests.ListeDefilantePlayModeTests.DefilerJusquAuBout(listes[0], (RectTransform)dernier);
            Assert.Greater(c.Fenetre, 0f, $"la fenêtre a une hauteur positive ({c.Fenetre:0.#} u)");
            Assert.IsTrue(c.Deborde, $"anti-vacuité : {n} sites débordent (fenêtre {c.Fenetre:0.#} u, contenu {c.Contenu:0.#} u)");
            Assert.IsTrue(c.AtteintLeBout, $"le ScrollRect remonte la liste de {c.Remontee:0.#} u sur une course de {c.Attendue:0.#}");
            Assert.IsTrue(c.DernierVisible, $"le {n}ᵉ site entre dans la fenêtre au bout de la course");
        }

        // ═══ Titre = mot du menu, et emphase sans accolade (nommer-pareil §5, littéraux-en-dur §5ter) ═══════════════════════

        /// <summary>La vue globale, léger ET non léger, porte le mot du menu ; l'état se dit au sous-titre. Catalogue non chargé : les replis.</summary>
        [UnityTest]
        [Category("EcranDemolition")]
        public IEnumerator Titre_VueGlobale_EstLeMotDuMenu_LegerEtNonLeger()
        {
            var ecran = MonterEcran();
            var sousTitres = new List<string>();
            foreach (var friction in new[]
            {
                new GetFrictionStateResponseDto { friction_bucket = "light", friction_node_count = 0 },
                new GetFrictionStateResponseDto { friction_bucket = "strained", friction_node_count = 3 },
            })
            {
                ecran.RendrePourTest(friction);
                yield return null;
                Transform tete = RacineEcran().transform.Find("Corps/Tete");
                Assert.AreEqual("Raser un site", tete.Find("Titre").GetComponent<TMPro.TextMeshProUGUI>().text, friction.friction_bucket);
                sousTitres.Add(tete.Find("SousTitre").GetComponent<TMPro.TextMeshProUGUI>().text);
            }
            Assert.AreNotEqual(sousTitres[0], sousTitres[1], "l'état se dit au sous-titre");
        }

        /// <summary>Les phrases à emphase de la liste vide, de la fiche et de la confirmation : le fragment est en gras, aucune accolade à
        /// l'écran.</summary>
        [UnityTest]
        [Category("EcranDemolition")]
        public IEnumerator Emphases_LeFragmentEstEnGras_AucuneAccoladeALEcran()
        {
            var friction = new GetFrictionStateResponseDto { friction_bucket = "light" };
            var occupe = new[] { new DistrictBuildingDto { building = "b", block_id = 7, lieutenant_ids = new[] { "l1" } } };
            var libre = new[] { new DistrictBuildingDto { building = "b", block_id = 7 } };
            var ecran = MonterEcran();
            void Verifier(string fragment)
            {
                string[] textes = RacineEcran().GetComponentsInChildren<TMPro.TextMeshProUGUI>(true).Select(t => t.text).ToArray();
                Assert.IsTrue(textes.Any(t => t.Contains(fragment + "</color></b>")), "emphase absente : " + fragment + " — " + string.Join(" | ", textes));
                Assert.IsEmpty(textes.Where(t => t.IndexOf('{') >= 0 || t.IndexOf('}') >= 0).ToArray(), "accolade à l'écran");
            }

            var fiche = FicheDe("fair", null);
            fiche.decommission_cost_bucket = "cheap";   // la fiche affichée lit la bande de coût, la liste non

            ecran.RendrePourTest(friction);
            yield return null;
            Verifier("Vous ne tenez encore aucun site");

            ecran.RendrePourTest(friction, batiments: occupe, jetonDepense: false);
            ecran.AllerA(DemolitionScreenController.EtatEcran.Fiche);
            yield return null;
            Verifier("La fiche n’est pas lisible");
            Verifier("On ne rase pas un site où quelqu’un travaille");

            ecran.RendrePourTest(friction, fiche: fiche, batiments: libre, jetonDepense: false);
            ecran.AllerA(DemolitionScreenController.EtatEcran.Demolir);
            yield return null;
            Verifier("on ne le remet pas");

            ecran.RendrePourTest(friction, fiche: fiche, batiments: libre, jetonDepense: true);
            ecran.AllerA(DemolitionScreenController.EtatEcran.Demolir);
            yield return null;
            Verifier("la décision de structure du jour");
        }

        /// <summary>Sur une valeur SERVIE et en anglais : le fragment anglais entre accolades sort en gras, aucune accolade à l'écran. Et le
        /// titre de fiche est la phrase servie par la clé du corps (rang compris) ; sans district, ou rang attendu et absent, le recollage.</summary>
        [UnityTest]
        [Category("EcranDemolition")]
        public IEnumerator Anglais_LeGrasSurvit_EtLeTitreDeFicheEstServi()
        {
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("en", new Dictionary<string, string>
            {
                { "demolition.bloc.plus_aucune_offre_elles_se_ferment_prises_expirees_retirees_ce_n_est_pas_une_liste_qui_attend",
                  "{No offer left} — they close (taken, expired, pulled). This is not a list that waits." },
                { "demolition.bloc.une_offre_de_remplacement_se_ferme_prise_expiree_ou_retiree_ce_n_est_pas_une_liste_qui_attend",
                  "A replacement offer {is closing} — taken, expired, or pulled. This is not a list that waits." },
                { "game.fiction.building.name", "{enseigne} — {district}, block {block}" },
                { "game.fiction.building.name.rang", "{enseigne} — {district}, block {block}, no. {rang}" },
            });
            var friction = new GetFrictionStateResponseDto { friction_bucket = "light" };
            var ecran = MonterEcran();
            string[] Textes() => RacineEcran().GetComponentsInChildren<TMPro.TextMeshProUGUI>(true).Select(t => t.text).ToArray();

            ecran.RendrePourTest(friction, offres: new GetFrictionReplacementOptionsResponseDto { options = new ReplacementOptionDto[0] });
            ecran.AllerA(DemolitionScreenController.EtatEcran.Fermee);
            yield return null;
            foreach (string fragment in new[] { "No offer left", "is closing" })
                Assert.IsTrue(Textes().Any(t => t.Contains(fragment + "</color></b>")), "emphase absente : " + fragment + " — " + string.Join(" | ", Textes()));
            Assert.IsEmpty(Textes().Where(t => t.IndexOf('{') >= 0 || t.IndexOf('}') >= 0).ToArray(), "accolade à l'écran");

            IEnumerator Fiche(string cle, string district, string rang, string attendu)
            {
                var site = new DistrictBuildingDto
                {
                    building = "b", block_id = 1604, district_name = district,
                    name_i18n = new BuildingNameI18nDto
                    {
                        key = cle,
                        @params = new BuildingNameParamsDto { enseigne = "Skeld Print", district = district, block = "4", rang = rang },
                    },
                };
                var fiche = FicheDe("fair", null);
                fiche.decommission_cost_bucket = "cheap";   // la fiche affichée lit la bande de coût
                ecran.RendrePourTest(friction, fiche: fiche, batiments: new[] { site }, jetonDepense: false);
                ecran.AllerA(DemolitionScreenController.EtatEcran.Fiche);
                yield return null;
                CollectionAssert.Contains(Textes(), attendu, cle);
            }
            yield return Fiche("game.fiction.building.name", "Les Friches", null, "Skeld Print — Les Friches, block 4");
            yield return Fiche("game.fiction.building.name.rang", "Les Friches", "2", "Skeld Print — Les Friches, block 4, no. 2");
            yield return Fiche("game.fiction.building.name.rang", "Les Friches", null, "Skeld Print — Les Friches, îlot 4");
            yield return Fiche("game.fiction.building.name", null, null, "Skeld Print — îlot 4");
        }

        // ═══ O13 — la phrase graduée et le prix sur la liste ═══

        private static DistrictBuildingDto[] QuatreSites() => Enumerable.Range(1, 4).Select(i => new DistrictBuildingDto
        {
            building = "b" + i, block_id = 1500 + i, operational_type = "lab", district_name = "La Lisière",
        }).ToArray();

        private Transform[] MonterQuatreSites(Dictionary<string, GetFrictionNodesResponseDto> fiches)
        {
            var ecran = MonterEcran();
            ecran.PoserLesFichesPourTest(fiches);
            ecran.RendrePourTest(new GetFrictionStateResponseDto { friction_bucket = "light", friction_node_count = 0 }, batiments: QuatreSites());
            return Enumerable.Range(1, 4).Select(i => RacineEcran().GetComponentsInChildren<Transform>(true)
                .First(t => t.name == "Site_" + (1500 + i))).ToArray();
        }

        private static GetFrictionNodesResponseDto FicheDe(string rapport, string cout) => new GetFrictionNodesResponseDto
        {
            output_value_bucket = "low", friction_load_bucket = "light", output_to_friction_ratio_bucket = rapport,
            decommission_cost_bucket = "low", decommission_cost_cents = cout,
        };

        [UnityTest]
        [Category("EcranDemolition")]
        public IEnumerator R1_ChaqueSite_DitSaPhraseGraduee()
        {
            string[] bandes = { "poor", "fair", "good", "excellent" };
            string[] phrases = { "il coûte plus qu’il ne rapporte", "il gêne au moins autant qu’il rapporte",
                                 "il rapporte plus qu’il ne gêne", "il rapporte bien plus qu’il ne gêne" };
            Transform[] sites = MonterQuatreSites(Enumerable.Range(0, 4).ToDictionary(i => "b" + (i + 1), i => FicheDe(bandes[i], null)));
            yield return null;
            for (int i = 0; i < 4; i++)
                StringAssert.Contains(phrases[i], sites[i].Find("Q/Sous").GetComponent<TMPro.TextMeshProUGUI>().text);
            foreach (var t in RacineEcran().GetComponentsInChildren<TMPro.TextMeshProUGUI>(true))
            {
                StringAssert.DoesNotContain("vaut le coup", t.text);
                StringAssert.DoesNotContain("bonne affaire", t.text);
            }
        }

        [UnityTest]
        [Category("EcranDemolition")]
        public IEnumerator R2_ChaqueRangee_PorteSonPrix_EtSansFicheAucun()
        {
            var fiches = Enumerable.Range(1, 3).ToDictionary(i => "b" + i, i => FicheDe("fair", i + "000000"));
            Transform[] sites = MonterQuatreSites(fiches);
            yield return null;
            for (int i = 0; i < 3; i++)
                StringAssert.Contains(MafiaCleanCity.Shell.Argent.Servi((i + 1) + "000000"),
                    sites[i].Find("Droite/Prix").GetComponent<TMPro.TextMeshProUGUI>().text, "la rangée porte SON montant");
            Assert.IsNull(sites[3].Find("Droite/Prix"), "sans fiche, aucun prix");
            Assert.IsNotNull(sites[3].Find("Droite/Etat"), "l'état reste");
        }

        /// <summary>TD-2601 : « on le garde par habitude » ne se dit que d'un site dont la bande de rendement est `poor` ; fiche non lue, rien.</summary>
        [UnityTest]
        [Category("EcranDemolition")]
        public IEnumerator Fiche_LaRepliqueDHabitude_SeulementSurUnRendementPoor()
        {
            // Un locuteur est servi : sans lui la ligne est tue de toute façon, et l'absence ne prouverait rien.
            var friction = new GetFrictionStateResponseDto { friction_bucket = "light", speaker = new LocuteurServiDto { id = "l1", name = "Dima" } };
            var site = new[] { new DistrictBuildingDto { building = "b", block_id = 7 } };
            var ecran = MonterEcran();
            foreach (string bande in new[] { "poor", "fair", "good", "excellent" })
            {
                var fiche = FicheDe(bande, null);
                fiche.decommission_cost_bucket = "cheap";   // la fiche affichée lit la bande de coût
                ecran.RendrePourTest(friction, fiche: fiche, batiments: site, jetonDepense: false);
                ecran.AllerA(DemolitionScreenController.EtatEcran.Fiche);
                yield return null;
                Assert.AreEqual(bande == "poor", Repliques(), "bande : " + bande);
            }
            ecran.RendrePourTest(friction, batiments: site, jetonDepense: false);
            ecran.AllerA(DemolitionScreenController.EtatEcran.Fiche);
            yield return null;
            Assert.IsFalse(Repliques(), "fiche non lue");

            bool Repliques() => RacineEcran().GetComponentsInChildren<TMPro.TextMeshProUGUI>(true).Any(x => x.text.Contains("on le garde par habitude"));
        }

        // ═══ TD-1661 — les offres après une démolition : prenables, et gardées après un refus ═══

        private static GetFrictionReplacementOptionsResponseDto DeuxOffres(string prixUn = null, string prixDeux = null) =>
            new GetFrictionReplacementOptionsResponseDto
            {
                options = new[]
                {
                    new ReplacementOptionDto { id = "o1", freed_block_id = 1502, candidate_building_type = "cash_safehouse", rank = 1, acquisition_price_cents = prixUn },
                    new ReplacementOptionDto { id = "o2", freed_block_id = 1502, candidate_building_type = "front_shop", rank = 2, acquisition_price_cents = prixDeux },
                },
            };

        private DemolitionScreenController MonterParcelle(bool jetonDepense, GetFrictionReplacementOptionsResponseDto offres)
        {
            var ecran = MonterEcran();
            ecran.RendrePourTest(new GetFrictionStateResponseDto { friction_bucket = "light" }, offres: offres, jetonDepense: jetonDepense);
            ecran.AllerA(DemolitionScreenController.EtatEcran.Parcelle);
            return ecran;
        }

        private Button[] TouchesDesOffres() => RacineEcran().GetComponentsInChildren<Button>(true)
            .Where(b => b.transform.parent != null && b.transform.parent.name.StartsWith("Offre_")).ToArray();

        private const string RaisonDuJeton = "votre décision de structure du jour est déjà prise";

        private bool RaisonDite() => RacineEcran().GetComponentsInChildren<TMPro.TextMeshProUGUI>(true).Any(t => t.text == RaisonDuJeton);

        private static GetFrictionReplacementOptionsResponseDto Exemptees()
        {
            var offres = DeuxOffres();
            foreach (ReplacementOptionDto o in offres.options) o.pick_exempt_from_structural_cap = true;
            return offres;
        }

        /// <summary>Jeton dépensé : la clé décide offre par offre, le geste ET sa raison. Absente ⇒ éteint ; exemptée ⇒ prenable, sans la raison qui le nie.</summary>
        [UnityTest]
        [Category("EcranDemolition")]
        public IEnumerator Offres_JetonDepense_LaCleDecideOffreParOffre()
        {
            var ecran = MonterParcelle(true, DeuxOffres());
            yield return null;
            Assert.IsEmpty(RacineEcran().GetComponentsInChildren<Button>(true), "clé absente : ni carte ni pied ne se touchent");
            Assert.IsTrue(RaisonDite(), "et l'écran dit pourquoi");

            ecran.RendrePourTest(new GetFrictionStateResponseDto { friction_bucket = "light" }, offres: Exemptees(), jetonDepense: true);
            yield return null;
            Assert.AreEqual(2, TouchesDesOffres().Length, "offres exemptées : les deux cartes se touchent");
            Assert.AreEqual(3, RacineEcran().GetComponentsInChildren<Button>(true).Length, "et le geste du pied");
            Assert.IsFalse(RaisonDite(), "un geste actif ne porte pas la raison qui le nie");

            var mixte = Exemptees();
            mixte.options[0].pick_exempt_from_structural_cap = false;
            ecran.RendrePourTest(new GetFrictionStateResponseDto { friction_bucket = "light" }, offres: mixte, jetonDepense: true);
            yield return null;
            Assert.AreEqual("Offre_", TouchesDesOffres().Single().transform.parent.name.Substring(0, 6), "seule l'offre exemptée se touche");
            Assert.IsTrue(RaisonDite(), "le pied vise la première, qui ne l'est pas");

            var aucune = new GetFrictionReplacementOptionsResponseDto { options = new ReplacementOptionDto[0] };
            Assert.DoesNotThrow(() => ecran.RendrePourTest(new GetFrictionStateResponseDto { friction_bucket = "light" }, offres: aucune, jetonDepense: true), "aucune offre");
        }

        [Test]
        [Category("EcranDemolition")]
        public void Offres_LaCleDExemption_SeLit_EtSonAbsenceEstNonExempte()
        {
            ReplacementOptionDto Lire(string cle) => JsonUtility.FromJson<GetFrictionReplacementOptionsEnvelope>(
                "{\"payload\":{\"data\":{\"options\":[{\"id\":\"o1\"" + cle + "}]}}}").payload.data.options[0];
            Assert.IsTrue(Lire(",\"pick_exempt_from_structural_cap\":true").pick_exempt_from_structural_cap);
            Assert.IsFalse(Lire(",\"pick_exempt_from_structural_cap\":false").pick_exempt_from_structural_cap);
            Assert.IsFalse(Lire("").pick_exempt_from_structural_cap);
        }

        /// <summary>La garde vit aussi dans la prise : un bouton né AVANT la dépense du jeton ne lance rien APRÈS.</summary>
        [UnityTest]
        [Category("EcranDemolition")]
        public IEnumerator Offres_BoutonNeAvantLaDepense_NeLancePasLaPrise()
        {
            var ecran = MonterParcelle(false, DeuxOffres());
            yield return null;
            Button perime = TouchesDesOffres()[0];
            ecran.RendrePourTest(new GetFrictionStateResponseDto { friction_bucket = "light" }, offres: DeuxOffres(), jetonDepense: true);
            perime.onClick.Invoke();   // l'ancien bouton n'est détruit qu'en fin de frame
            Assert.AreEqual(0, ecran.PrisesTentees, "aucune prise ne part");
        }

        /// <summary>Un refus garde les offres à l'écran, encore prenables, et s'affiche. Le refus vient d'un port fermé (hors pile) : la relecture
        /// échoue aussi, donc les offres connues restent. Deux appuis immédiats : une seule prise.</summary>
        [UnityTest]
        [Category("EcranDemolition")]
        public IEnumerator Offres_UnRefus_GardeLesOffres_EtSAffiche()
        {
            var ecran = MonterParcelle(true, Exemptees());
            var client = (DemolitionClient)typeof(DemolitionScreenController)
                .GetField("client", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(ecran);
            client.BaseUrl = "http://127.0.0.1:9";
            yield return null;
            bool Refuse() => RacineEcran().GetComponentsInChildren<TMPro.TextMeshProUGUI>(true).Any(t => t.text.Contains("Refusé"));
            Assert.IsFalse(Refuse(), "contrôle : aucun refus avant l'appui");
            Button carte = TouchesDesOffres()[0];
            carte.onClick.Invoke();
            carte.onClick.Invoke();
            Assert.AreEqual(1, ecran.PrisesTentees, "le second appui immédiat est ignoré");
            float fin = Time.realtimeSinceStartup + 20f;
            while (!Refuse() && Time.realtimeSinceStartup < fin) yield return null;
            Assert.IsTrue(Refuse(), "le refus est dit");
            yield return null;   // les objets de l'ancien rendu sont détruits en fin de frame
            Assert.AreEqual(DemolitionScreenController.EtatEcran.Parcelle, ecran.EtatCourant, "pas « Cette offre est fermée »");
            Assert.AreEqual(2, TouchesDesOffres().Length, "les deux offres restent, prenables");
        }

        [Test]
        [Category("EcranDemolition")]
        public void Offres_ApresUnRefus_FermeeSeulementSiLOffreADisparu()
        {
            var deux = DeuxOffres();
            Assert.AreEqual(DemolitionScreenController.EtatEcran.Parcelle, DemolitionScreenController.EtatApresRefus(deux.options[0], deux));
            var reste = new GetFrictionReplacementOptionsResponseDto { options = new[] { deux.options[1] } };
            Assert.AreEqual(DemolitionScreenController.EtatEcran.Fermee, DemolitionScreenController.EtatApresRefus(deux.options[0], reste));
            Assert.AreEqual(DemolitionScreenController.EtatEcran.Fermee, DemolitionScreenController.EtatApresRefus(deux.options[0], null));
        }

        /// <summary>« Raser un site » : le coût exact sur la fiche puis sur la confirmation, AVANT le geste ; clé absente, le mot de la bande.</summary>
        [UnityTest]
        [Category("EcranDemolition")]
        public IEnumerator Raser_PrixExact_SurLaFicheEtLaConfirmation_SinonLaBande()
        {
            string prix = "10" + MafiaCleanCity.Shell.Argent.EspaceFine + "000" + MafiaCleanCity.Shell.Argent.EspaceFine + "€";
            GetFrictionNodesResponseDto Fiche(string cle) => JsonUtility.FromJson<GetFrictionNodesEnvelope>(
                "{\"payload\":{\"data\":{\"output_value_bucket\":\"medium\",\"friction_load_bucket\":\"light\",\"output_to_friction_ratio_bucket\":\"good\","
                + "\"decommission_cost_bucket\":\"expensive\"" + cle + ",\"neighbor_count\":0}}}").payload.data;
            string[] Textes() => RacineEcran().GetComponentsInChildren<TMPro.TextMeshProUGUI>(true).Select(t => t.text).ToArray();
            var site = new[] { new DistrictBuildingDto { building = "b", block_id = 7 } };
            var ecran = MonterEcran();
            foreach (bool servi in new[] { true, false })
            {
                ecran.RendrePourTest(new GetFrictionStateResponseDto { friction_bucket = "light" },
                    fiche: Fiche(servi ? ",\"decommission_cost_cents\":\"1000000\"" : ""), batiments: site, jetonDepense: false);
                ecran.AllerA(DemolitionScreenController.EtatEcran.Fiche);
                yield return null;
                CollectionAssert.Contains(Textes(), servi ? prix : DemolitionResolvers.PhraseDeCout("expensive"), "la fiche");
                ecran.AllerA(DemolitionScreenController.EtatEcran.Demolir);
                yield return null;
                CollectionAssert.Contains(Textes(), servi ? "et libérer la parcelle · " + prix : "et libérer la parcelle", "la confirmation");
                if (!servi) Assert.IsEmpty(Textes().Where(t => t.Contains("€")).ToArray(), "clé absente : aucun montant");
            }
        }

        /// <summary>Prix exacts (22/12) : le montant est sur la carte et sur le geste AVANT la prise ; non servi, aucun montant.</summary>
        [UnityTest]
        [Category("EcranDemolition")]
        public IEnumerator Offres_PrixExact_SurLaCarteEtLeGeste_AbsentSiNonServi()
        {
            string prix = " · 10" + MafiaCleanCity.Shell.Argent.EspaceFine + "000" + MafiaCleanCity.Shell.Argent.EspaceFine + "€";
            string[] Montants() => RacineEcran().GetComponentsInChildren<TMPro.TextMeshProUGUI>(true).Select(t => t.text).Where(t => t.Contains("€")).ToArray();
            var ecran = MonterParcelle(false, DeuxOffres("1000000", ""));
            yield return null;
            string[] avec = Montants();
            Assert.AreEqual(2, avec.Length, "la carte 1 et son geste ; l'offre 2 (prix null du back) n'en montre aucun : " + string.Join(" | ", avec));
            Assert.IsTrue(avec.All(t => t.EndsWith(prix)));
            ecran.RendrePourTest(new GetFrictionStateResponseDto { friction_bucket = "light" }, offres: DeuxOffres(), jetonDepense: false);
            yield return null;
            Assert.IsEmpty(Montants(), "clé absente : aucun montant");
        }
    }
}
