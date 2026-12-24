using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using MafiaCleanCity.Tests;   // ProductionClickSupport — le geste, jamais la UnityEvent nue
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Shell.Tests
{
    // ⑯ LA REVUE DU JOUR — capture du chemin de PRODUCTION, régime « full prod » du 2026-09-01.
    //
    // Ce n'est pas une suite : c'est le « test simple » que le ruling autorise — compile + UNE
    // capture, et le critère de fini est « c'est bien ce qu'on veut », montré à l'user.
    //
    // ⚠️ Une capture est un chemin d'intégration exécuté de bout en bout (signup, session,
    // montage, rendu). À ce titre elle porte les gardes qui rendraient l'image MENSONGÈRE, et
    // elles seulement : l'onglet est réellement entré, le contrôleur est réellement monté, et
    // l'image n'est pas noire. Sans elles, une capture d'écran vide passe pour une réussite.
    // TD-490 — SANS catégorie, ce fichier était invisible à TOUT filtre : ni le juge ni
    // personne ne pouvait le demander. Onze fichiers, 29 tests dans ce cas au 2026-09-02.
    // *Un test qui n'a jamais tourné et un test qui passe rendent la même absence d'erreur.*
    // ⚠️ Pas de préfixe `Capture` : cette catégorie EXISTE, le filtre d'Unity matche par
    // PRÉFIXE, et la demander emporterait celle-ci — or `Capture` fait SIGSEGV (Mesa).
    [Category("PhotoRevue")]
    [MafiaCleanCity.Tests.PhotoSansEntree]
    public class RevueDuJourCapturePlayModeTests
    {
        // ⛔ TD-576, CLASSE « CATALOGUE » (2026-09-23) — cette classe charge le catalogue i18n (directement, ou en montant un
        // écran / le shell / la scène du build qui l'amorce) et ne le rendait JAMAIS : global statique, il passait à la classe
        // suivante. Mesuré : le 1er cas d'`ArchetypeServi_…` a hérité d'un bundle réel laissé en amont. Rendu à chaque test ;
        // la garde de sortie de MafiaCI nomme toute classe qui le laisserait encore chargé.
        [TearDown] public void OublierLeCatalogue() { MafiaCleanCity.I18n.I18nCatalog.Oublier(); MafiaCleanCity.I18n.I18nCatalog.LeverLEpingle(); MafiaCleanCity.I18n.I18nCatalog.LocaleVoulue = "en"; }

        // Captures sur le vrai bundle, déclarées `Fr` : la classe épingle `fr` (lue dans `Amorcer`, l'épingle survit au boot).
        [SetUp] public void EpinglerLeFrancais() => MafiaCleanCity.I18n.I18nCatalog.EpinglerLaLangue("fr");

        /// <summary>Lève le MODE CAPTURE du résolveur en fin de test (posé par `IdentiteDeCaptureOuEchoue`).</summary>
        [TearDown]
        public void LeverLeModeCapture() =>
            MafiaCleanCity.CityMap.DemoIdentityResolver.SortirModeCapture(GetType().Name);

        private Scene sceneDeDemarrage;

        private IEnumerator ChargerLaSceneDeDemarrageDuBuild()
        {
            LogAssert.ignoreFailingMessages = true;
            Assert.GreaterOrEqual(SceneManager.sceneCountInBuildSettings, 1,
                "Build Settings vides : aucune scène de démarrage ⇒ un build ne montrerait AUCUN écran.");
            string chemin = SceneUtility.GetScenePathByBuildIndex(0);
            Assert.IsNotEmpty(chemin, "la scène d'index de build 0 n'a pas de chemin");
            AsyncOperation chargement = SceneManager.LoadSceneAsync(chemin, LoadSceneMode.Single);
            while (chargement != null && !chargement.isDone) yield return null;
            yield return null;
            sceneDeDemarrage = SceneManager.GetActiveScene();
        }

        private static AppShell SondeShellDansLaScene(Scene scene)
        {
            if (!scene.IsValid() || !scene.isLoaded) return null;
            foreach (GameObject racine in scene.GetRootGameObjects())
            {
                AppShell trouve = racine.GetComponentInChildren<AppShell>(true);
                if (trouve != null) return trouve;
            }
            return null;
        }

        [UnityTest]
        public IEnumerator Capture_RevueDuJour_1080x2400()
        {
            // AVANT TOUT (et avant le shell : il résout son identité à son démarrage) : sans la paire, rien ne s'écrit.
            var (identiteAnnoncee, _) = MafiaCleanCity.Shell.Tests.CaptureSousShell.IdentiteDeCaptureOuEchoue("revue_du_jour");
            const int Largeur = 1080, Hauteur = 2400;
            // ⚠️ LE NOM PORTE LA MISE EN SCÈNE, et c'est délibéré. Le compte de démo ne peut pas produire de
            // signalements en balance de PRODUCTION — deux gardes disjointes s'y opposent (mesuré par la
            // session back, dette posée). Pour cette capture, le seuil de déviation est forcé à 0,1 par le
            // registre, le temps du run, puis remis à sa valeur.
            // ⇒ Ce qu'on juge ici est la MISE EN SCÈNE des trois jetons, PAS la balance du jeu. Un nom qui
            // tairait cela ferait passer une capture sous seuil forcé pour une capture du chemin nominal —
            // et c'est exactement le genre d'image qu'on relit six mois plus tard en la croyant probante.
            // ⛔⛔⛔ DEUX CHEMINS, ET C'EST LA CORRECTION D'UN DÉFAUT MESURÉ LE 2026-09-06 : ce test
            //    A ÉCRASÉ la planche aux trois jetons avec une image de COMPTOIR VIDE, et il est
            //    passé au VERT en le faisant. Le nom du fichier promet une mise en scène (seuil de
            //    déviation forcé à 0,1) que rien dans ce test ne pose — elle était faite à la main
            //    sur le registre, hors du code. Le jour où la pile ne la porte plus, l'écran rend
            //    son état vide, toutes les gardes restent vertes (521 teintes, bonne taille, bon
            //    frère) et la planche MENT sur son propre nom.
            //    ⇒ *Une capture est une mesure DATÉE : la question n'est pas « le commit
            //      déclare-t-il l'état ? » mais « sous quel état a-t-elle été prise ? »* Ici la
            //      réponse est dans l'image, et le nom du fichier doit la porter.
            //    ⇒ Le chemin est donc CHOISI PAR L'ÉTAT OBSERVÉ, jamais fixé d'avance. La planche
            //      « seuil forcé » n'est réécrite QUE si des signalements sont réellement rendus ;
            //      sinon on écrit la planche du comptoir vide, qui est un artefact légitime — et la
            //      première reste ce qu'elle est, une mesure prise sous un régime qu'on sait nommer.
            const string CheminMisEnScene = "Assets/Screenshots/revue_du_jour_seuil-force-0.1_1080x2400.png";
            const string CheminVide = "Assets/Screenshots/revue_du_jour_comptoir-vide_1080x2400.png";

            yield return ChargerLaSceneDeDemarrageDuBuild();
            AppShell shell = SondeShellDansLaScene(sceneDeDemarrage);
            Assert.IsNotNull(shell, "aucun AppShell dans la scène de démarrage du build");
            // garde d'EFFET (22/09, « toute planche porte la preuve de l'effet ») — `GET /v1/me` avec le jeton réellement utilisé,
            // confronté à l'identité annoncée, AVANT tout PNG.
            yield return MafiaCleanCity.Shell.Tests.CaptureSousShell.ShellConnecteOuEchoue(shell, identiteAnnoncee, "revue_du_jour");

            // L'acquisition de session du shell doit être RÉSOLUE avant de changer d'onglet :
            // elle rappelle l'onglet par défaut quand elle aboutit, et ramènerait de force la vue
            // ailleurs au milieu de la capture (course mesurée sur ce shell le 2026-08-21).
            float attente = 0f;
            while (shell.CurrentTab != AppShell.Tab.Empire && attente < 20f)
            {
                attente += Time.deltaTime;
                yield return null;
            }
            Assert.AreEqual(AppShell.Tab.Empire, shell.CurrentTab,
                "acquisition de session du shell non résolue — toute capture prise ici serait celle d'un autre écran");

            // ⛔⛔ PÉRIMÉE PAR ⑱, ET LE ROUGE NE DISAIT PAS POURQUOI. Cette suite attendait que
            //    `ActivateTab(More)` monte ⑯ directement. C'était vrai quand « Plus » était une
            //    destination ; ce ne l'est plus depuis qu'il est un MENU — l'onglet monte la liste,
            //    et l'écran est à UN GESTE de plus. La garde a fait son travail (« non monté »),
            //    mais son message accusait le montage alors que c'est le CHEMIN qui avait bougé.
            //    ★ *Un chemin joueur qui gagne une étape périme toutes les fixtures qui le
            //      raccourcissaient* — et elles ne rougissent qu'au run suivant, loin du commit.
            // ⇒ On refait le geste du joueur : ouvrir le menu, puis CLIQUER l'entrée nommée.
            //   Par `ProductionClickSupport.Click`, jamais `onClick.Invoke()` : une entrée rendue
            //   non interactive laisserait le second vert et la capture montrerait autre chose.
            shell.ActivateTab(AppShell.Tab.More);
            yield return null;
            const string NomEntree = "MenuPlus_la_revue_du_jour";   // l'ID STABLE de l'entrée (AppShell.DestinationsPlus), jamais son libellé affiché (22/09)
            Button entree = null;
            foreach (Button b in Object.FindObjectsByType<Button>(FindObjectsSortMode.None))
            {
                if (b.gameObject.name == NomEntree) { entree = b; break; }
            }
            // ⚠️ L'ENTRÉE NOMMÉE, JAMAIS LA PREMIÈRE `MenuPlus_*` — le menu en porte une vingtaine
            //    et prendre la première capturerait un autre écran, à la bonne taille, avec des
            //    teintes en quantité : toutes les gardes ci-dessous resteraient vertes.
            Assert.IsNotNull(entree,
                $"« {NomEntree} » introuvable dans le menu « Plus ». Soit le libellé de la table des "
                + "destinations a changé (il est la SOURCE, ce nom n'en est que la copie), soit le menu "
                + "ne s'est pas construit. Dans les deux cas la capture montrerait une autre destination.");
            Assert.IsTrue(ProductionClickSupport.Click(entree),
                $"« {NomEntree} » refuse le clic de production : un doigt ne pourrait pas l'actionner, "
                + "et une capture prise après un clic qui n'a rien fait montre l'écran PRÉCÉDENT.");

            DailyReviewScreenController revue = null;
            float montage = 0f;
            while (montage < 15f && revue == null)
            {
                revue = shell.ContentSlot.GetComponentInChildren<DailyReviewScreenController>(false);
                montage += Time.deltaTime;
                yield return null;
            }
            Assert.IsNotNull(revue,
                "DailyReviewScreenController non monté après le clic sur l'entrée du menu « Plus » — "
                + "la capture montrerait une destination vide");

            // Laisser le chargement (signin → review → roster) aboutir : une capture prise avant
            // rendrait un comptoir vide et l'écran aurait l'air correct.
            float charge = 0f;
            while (charge < 20f && revue.LastLoadedReview == null)
            {
                charge += Time.deltaTime;
                yield return null;
            }
            Canvas.ForceUpdateCanvases();
            yield return null;
            yield return null;

            // LE RÉGIME SE DÉCLARE, il ne se suppose pas. Un dispositif conditionnel qui ne dit pas
            // s'il s'est activé ressemble trait pour trait à un dispositif appliqué.
            bool misEnScene = revue.RenderedCardCount > 0 && !revue.RenderedEmptyState;
            string chemin = misEnScene ? CheminMisEnScene : CheminVide;
            Debug.Log($"[CAPTURE régime] cartes={revue.RenderedCardCount} vide={revue.RenderedEmptyState} " +
                      $"⇒ {(misEnScene ? "MISE EN SCÈNE (seuil forcé actif sur la pile)" : "COMPTOIR VIDE (le seuil n'est PAS forcé — la planche aux jetons n'est pas touchée)")} " +
                      $"⇒ {chemin}");

            // ⚠️ `FindFirstObjectByType<Canvas>` rend le PREMIER canvas de la scène, pas celui qui
            // porte l'écran : basculer celui-là en mode caméra ne rendrait rien de ce qu'on veut
            // capturer. On remonte donc depuis l'écran monté jusqu'à SON canvas racine — la seule
            // relation qui garantit qu'on bascule le bon.
            Canvas canvas = revue.GetComponentInParent<Canvas>();
            if (canvas != null) canvas = canvas.rootCanvas;
            Assert.IsNotNull(canvas, "l'écran monté n'est sous AUCUN canvas — rien ne serait rendu");
            Debug.Log($"[CAPTURE diag] canvas={canvas.name} mode={canvas.renderMode} " +
                      $"contentSlot.parentCanvas={(shell.ContentSlot.GetComponentInParent<Canvas>() != null ? shell.ContentSlot.GetComponentInParent<Canvas>().name : "AUCUN")} " +
                      $"revue.parent={(revue.transform.parent != null ? revue.transform.parent.name : "AUCUN")}");

            // ⛔ UN CANVAS EN *SCREEN SPACE OVERLAY* N'EST PAS RENDU PAR UNE CAMÉRA — il est composé
            // directement sur l'écran, APRÈS toutes les caméras. Une capture par `targetTexture`
            // rend donc le fond de la caméra, et rien d'autre : ma première image était un GRIS
            // UNIFORME, et ma garde « pas noire » l'a laissée passer sans broncher.
            // ⇒ On bascule le canvas en *Screen Space Camera* le temps du rendu, puis on rétablit.
            RenderMode modePrecedent = canvas.renderMode;
            Camera cameraPrecedente = canvas.worldCamera;
            float planPrecedent = canvas.planeDistance;

            GameObject camGo = new GameObject("CaptureRevueCam");
            Camera cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.orthographic = true;
            var rt = new RenderTexture(Largeur, Hauteur, 24, RenderTextureFormat.ARGB32);
            cam.targetTexture = rt;

            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = 10f;
            Canvas.ForceUpdateCanvases();
            yield return null;

            // ⛔⛔ LA CAUSE DE L'IMAGE VIDE, ET ELLE N'EST PAS DEVINÉE — elle est reprise du
            // diagnostic déjà écrit dans `ReputationScreenPlayModeTests` (chercher qui exerce déjà
            // la même couture AVANT d'écrire un instrument : cette couture-là était résolue depuis
            // une heure, et je l'ai réinventée pour rien).
            // Une caméra orthographique voit 2 × `orthographicSize` unités de haut : la valeur par
            // DÉFAUT est 5, donc DIX unités — pour un canvas qui en fait plus de deux mille. Elle
            // cadrait 0,4 % de l'écran, dans une zone vide. D'où l'aplat.
            // ⚠️ Et la demi-hauteur se mesure sur le rect RÉEL après reconstruction, jamais depuis
            // la résolution demandée : le canvas porte un `CanvasScaler`, donc ses unités ne sont
            // PAS les pixels de la cible.
            RectTransform crt = (RectTransform)canvas.transform;
            cam.orthographicSize = crt.rect.height / 2f;
            cam.aspect = crt.rect.width / crt.rect.height;
            Debug.Log($"[CAPTURE diag] canvas.rect={crt.rect.width:F0}x{crt.rect.height:F0} " +
                      $"orthoSize={cam.orthographicSize:F1} scaleFactor={canvas.scaleFactor:F3}");
            cam.Render();

            RenderTexture prev = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(Largeur, Hauteur, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, Largeur, Hauteur), 0, 0);
            tex.Apply();
            RenderTexture.active = prev;
            canvas.renderMode = modePrecedent;
            canvas.worldCamera = cameraPrecedente;
            canvas.planeDistance = planPrecedent;

            MafiaCleanCity.Tests.LangueDeCapture.VerifierLaLangue(MafiaCleanCity.Tests.Langue.Fr, chemin, shell);
            System.IO.File.WriteAllBytes(chemin, tex.EncodeToPNG());
            // Le plancher d'encre — 4 planches du dépôt étaient vides avec des tests verts.
            MafiaCleanCity.Shell.Tests.CaptureSousShell.PlancherDEncre(tex, chemin);
            // ⛔ « PAS NOIRE » EST LA MAUVAISE PROPRIÉTÉ, et un gris uniforme la satisfait — c'est
            // exactement ce qui est arrivé au premier essai : 2 592 000 pixels sur 2 592 000
            // déclarés « non noirs », pour une image ENTIÈREMENT VIDE. La propriété qui discrimine
            // est la VARIÉTÉ : un écran rendu porte des dizaines de teintes, un fond de caméra une
            // seule. On compte donc les couleurs DISTINCTES, pas la luminosité.
            var teintes = new System.Collections.Generic.HashSet<int>();
            Color[] pixels = tex.GetPixels();
            foreach (Color c in pixels)
            {
                teintes.Add((Mathf.RoundToInt(c.r * 31) << 10) | (Mathf.RoundToInt(c.g * 31) << 5) | Mathf.RoundToInt(c.b * 31));
            }
            Debug.Log($"[CAPTURE] {chemin} {Largeur}x{Hauteur} — {teintes.Count} teintes distinctes · " +
                      $"cartes={revue.RenderedCardCount} vide={revue.RenderedEmptyState}");
            // ⛔⛔ CETTE GARDE A CERTIFIÉ UN ÉCRAN ABSENT — mesuré le 2026-09-02 sur ㉟. Elle
            // comptait les teintes de TOUTE l'image, donc elle passait au vert dès que N'IMPORTE
            // QUEL écran rendait : la capture montrait la carte de la ville, l'autonomie et le
            // dock empilés, 616 teintes, et le locataire nulle part. La grandeur qui discrimine
            // n'est pas la variété du CADRE, c'est la taille du LOCATAIRE : un RectTransform neuf
            // fait 100x100, et un écran de cette taille ne dessine rien de visible.
            // ⇒ Contrôle de FORME, indépendant de tout pixel, posé AVANT le compte de teintes —
            // c'est le seul qui pouvait voir ce défaut, et il coûte deux lignes.
            // ⛔⛔ ET L'OCCLUSION SE VÉRIFIE AVANT LA TAILLE — c'est le défaut que la garde de
            // taille a laissé passer le 2026-09-02, sur DEUX écrans. `rect=1280x960`, bonne
            // taille, bon canvas, bon parent : et `frere=1/8`, donc six frères dessinés par
            // dessus. La capture montrait la carte de la ville ; l'écran, nulle part.
            // ⇒ Propriété STRUCTURELLE, sans un seul pixel : le locataire doit être le DERNIER
            // enfant de son parent. *Une mesure de fidélité sur un objet occlus mesure le
            // VOISIN* — et rend un verdict d'autant plus rassurant qu'il est faux.
            Transform parentDuRevue = revue.transform.parent;
            Assert.AreEqual(parentDuRevue.childCount - 1, revue.transform.GetSiblingIndex(),
                $"le locataire est le frère {revue.transform.GetSiblingIndex()} sur "
                + $"{parentDuRevue.childCount} — les suivants se dessinent PAR DESSUS et la "
                + "capture montrerait les écrans du dessous, à la bonne taille.");
            RectTransform locataireRt = (RectTransform)revue.transform;
            Assert.Greater(locataireRt.rect.width, 200f,
                $"le locataire fait {locataireRt.rect.width:F0}x{locataireRt.rect.height:F0} — c'est la "
                + "taille par défaut d'un RectTransform, donc il ne dessine rien et la capture montre "
                + "les écrans du DESSOUS. Le compte de teintes serait vert quand même.");
            Assert.Greater(teintes.Count, 12,
                $"{chemin} ne porte que {teintes.Count} teintes — c'est un fond, pas un écran rendu.");
            // ⛔ ET LA GARDE QUI MANQUAIT, celle qui aurait vu l'écrasement : la planche mise en
            //    scène ne peut PAS sortir d'un écran vide. Le compte de teintes ne la voit pas —
            //    l'état vide en rend 521, largement au-dessus du plancher. *La grandeur qui
            //    discrimine n'est pas la richesse de l'image, c'est ce que l'écran a rendu.*
            if (chemin == CheminMisEnScene)
            {
                Assert.Greater(revue.RenderedCardCount, 0,
                    "la planche « seuil-force-0.1 » promet des signalements et l'écran n'en a rendu " +
                    "aucun : l'écrire ici ferait passer un comptoir vide pour la mise en scène.");
                Assert.IsFalse(revue.RenderedEmptyState,
                    "la planche « seuil-force-0.1 » ne peut pas être l'état vide.");
            }

            if (camGo != null) Object.Destroy(camGo);
            Object.Destroy(rt);
        }
    }
}
