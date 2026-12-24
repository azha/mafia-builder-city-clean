using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using MafiaCleanCity.Shell;
using MafiaCleanCity.Operational;
using MafiaCleanCity.Tests;   // TelephoneDebout, ProductionClickSupport

namespace MafiaCleanCity.CityMap.Tests
{
    // CAUSE 7 (CLIENT-3, 07/10 : « listes coupées au pixel sans défilement ni indice » — ㊳ B2, ㉝ B1, ㉓ m3) : `ListeDefilante`, le mécanisme commun. HORS RÉSEAU.
    //   L1  le calcul est PUR : tout tient ⇒ ni fondu ni ascenseur ; sinon un fondu qui s'éteint en bas de course et un pouce proportionnel
    //   L2  l'EFFET : une fenêtre de 400 u sur un contenu de 1 000 u — fondu plein en haut, éteint en bas, pouce du haut au bas ; un contenu qui tient ne dessine RIEN
    //   L3  GARDE DE CLASSE : tout écran qui pose un `RectMask2D` passe par `ListeDefilante.` — ou figure dans une exception NOMMÉE avec sa raison (un masque de DÉCOR n'est pas une liste)
    [Category("ListeDefilante")]
    public class ListeDefilantePlayModeTests
    {
        [Test]
        public void L1_LeCalcul_ToutTient_RienNeSeDessine_SinonFonduEtPouce()
        {
            Assert.IsFalse(ListeDefilante.Depasse(400f, 400f));
            Assert.IsFalse(ListeDefilante.Depasse(400.9f, 400f), "un arrondi de mise en page n'est pas une suite");
            Assert.IsTrue(ListeDefilante.Depasse(1000f, 400f));
            Assert.AreEqual(0f, ListeDefilante.OpaciteDuFondu(300f, 400f, 0f), "tout tient : pas de fondu");
            Assert.AreEqual(1f, ListeDefilante.OpaciteDuFondu(1000f, 400f, 0f), "en haut de course : fondu plein");
            Assert.AreEqual(1f, ListeDefilante.OpaciteDuFondu(1000f, 400f, 500f), "il reste 100 u ≥ 72 : encore plein");
            Assert.AreEqual(0.5f, ListeDefilante.OpaciteDuFondu(1000f, 400f, 564f), 1e-4f, "il reste 36 u : la moitié de la rampe");
            Assert.AreEqual(0f, ListeDefilante.OpaciteDuFondu(1000f, 400f, 600f), "tout en bas : le fondu s'éteint");
            Assert.AreEqual(0f, ListeDefilante.OpaciteDuFondu(1000f, 400f, 900f), "un décalage au-delà de la course (élastique) ne rend rien de négatif");
            Assert.AreEqual(600f, ListeDefilante.ResteEnBas(1000f, 400f, 0f));
            Assert.AreEqual(0f, ListeDefilante.ResteEnBas(300f, 400f, 0f));
            Assert.AreEqual(0f, ListeDefilante.HauteurDuPouce(300f, 400f, 380f), "tout tient : pas de pouce");
            Assert.AreEqual(152f, ListeDefilante.HauteurDuPouce(1000f, 400f, 380f), 1e-3f, "le pouce est la part visible : 400/1000 de la piste");
            Assert.AreEqual(ListeDefilante.PouceMinimal, ListeDefilante.HauteurDuPouce(100000f, 400f, 380f), "jamais plus petit que le minimum saisissable");
            Assert.AreEqual(0f, ListeDefilante.DecalageDuPouce(1000f, 400f, 0f, 380f, 152f), "en haut : collé en haut");
            Assert.AreEqual(380f - 152f, ListeDefilante.DecalageDuPouce(1000f, 400f, 600f, 380f, 152f), 1e-3f, "en bas : collé en bas");
            Assert.AreEqual((380f - 152f) / 2f, ListeDefilante.DecalageDuPouce(1000f, 400f, 300f, 380f, 152f), 1e-3f, "à mi-course : au milieu");
        }

        private static (GameObject racine, RectTransform contenu, ListeDefilante liste) Fenetre(float hauteurContenu)
        {
            var racine = new GameObject("Fenetre", typeof(RectTransform));
            var cadre = (RectTransform)racine.transform;
            cadre.sizeDelta = new Vector2(600f, 400f);
            racine.AddComponent<RectMask2D>();
            var go = new GameObject("Contenu", typeof(RectTransform));
            go.transform.SetParent(cadre, false);
            var contenu = (RectTransform)go.transform;
            contenu.anchorMin = new Vector2(0f, 1f); contenu.anchorMax = new Vector2(1f, 1f); contenu.pivot = new Vector2(0.5f, 1f);
            contenu.sizeDelta = new Vector2(0f, hauteurContenu); contenu.anchoredPosition = Vector2.zero;
            ListeDefilante l = ListeDefilante.Equiper(cadre, contenu, new Color(0.05f, 0.06f, 0.07f));
            return (racine, contenu, l);
        }

        [Test]
        public void L2_L_Effet_FonduPleinEnHaut_EteintEnBas_PouceDuHautAuBas_RienQuandToutTient()
        {
            var (racine, contenu, l) = Fenetre(1000f);
            try
            {
                Assert.IsNotNull(racine.GetComponent<ScrollRect>(), "une fenêtre qui ne défilait pas défile maintenant");
                Assert.IsTrue(racine.GetComponent<ScrollRect>().vertical && !racine.GetComponent<ScrollRect>().horizontal);
                Assert.IsNotNull(racine.GetComponent<RectMask2D>(), "le masque est gardé : rien ne déborde sur le dock");
                Assert.IsNotNull(racine.GetComponent<Image>(), "un graphique transparent reçoit le geste (un ScrollRect sans graphique n'en reçoit aucun)");
                l.Rafraichir();
                Assert.IsTrue(l.ContenuDepasse);
                Assert.AreEqual(1f, l.OpaciteCourante, "en haut : le fondu dit « il y a une suite »");
                Assert.IsTrue(l.Pouce.parent.gameObject.activeSelf, "l'ascenseur est là");
                float piste = ((RectTransform)l.Pouce.parent).rect.height;
                Assert.AreEqual(piste * 400f / 1000f, l.Pouce.rect.height, 1f, "le pouce = la part visible");
                Assert.AreEqual(0f, l.Pouce.anchoredPosition.y, 1e-3f, "en haut de course");
                contenu.anchoredPosition = new Vector2(0f, 600f);   // tout en bas
                l.Rafraichir();
                Assert.AreEqual(0f, l.OpaciteCourante, "en bas : le fondu s'éteint");
                Assert.AreEqual(-(piste - l.Pouce.rect.height), l.Pouce.anchoredPosition.y, 1f, "le pouce est en bas de la piste");
            }
            finally { Object.DestroyImmediate(racine); }

            var (court, _, lc) = Fenetre(300f);
            try
            {
                lc.Rafraichir();
                Assert.IsFalse(lc.ContenuDepasse);
                Assert.AreEqual(0f, lc.OpaciteCourante, "tout tient : aucun fondu");
                Assert.IsFalse(lc.Pouce.parent.gameObject.activeSelf, "tout tient : aucun ascenseur");
            }
            finally { Object.DestroyImmediate(court); }
        }

        [Test]
        public void L2b_Indiquer_EstIdempotent_UnScrollRectExistantGardeSesReglages()
        {
            var racine = new GameObject("F", typeof(RectTransform));
            try
            {
                ((RectTransform)racine.transform).sizeDelta = new Vector2(600f, 400f);
                racine.AddComponent<RectMask2D>();
                var contenu = new GameObject("C", typeof(RectTransform)); contenu.transform.SetParent(racine.transform, false);
                var sr = racine.AddComponent<ScrollRect>();
                sr.horizontal = false; sr.vertical = true; sr.scrollSensitivity = 17f;
                sr.viewport = (RectTransform)racine.transform; sr.content = (RectTransform)contenu.transform;
                ListeDefilante a = ListeDefilante.Indiquer(sr, Color.black);
                ListeDefilante b = ListeDefilante.Indiquer(sr, Color.black);
                Assert.AreSame(a, b, "un second appel ne double rien");
                Assert.AreEqual(1, racine.GetComponentsInChildren<Transform>(true).Count(t => t.name == "FonduDeFin"));
                Assert.AreEqual(1, racine.GetComponentsInChildren<Transform>(true).Count(t => t.name == "Ascenseur"));
                Assert.AreEqual(17f, sr.scrollSensitivity, "les réglages de l'écran ne sont pas touchés");
            }
            finally { Object.DestroyImmediate(racine); }
        }

        // ── L3 — la garde de classe ─────────────────────────────────────────────────────────────────────────────────────────────────────

        /// <summary>Les fichiers qui posent un `RectMask2D` SANS `ListeDefilante`, chacun avec sa RAISON : seuls restent des masques de DÉCOR (une zone de peinture n'est pas une liste) et la fenêtre d'un champ de saisie. Décision de f2 (07/10) :
        /// les cinq ScrollRect interactifs (㉜ ㉙ ⑥ ㊲ menu PLUS) sont équipés d'office — un défilement sans indice cache du contenu.</summary>
        internal static readonly Dictionary<string, string> MasquesSansIndice = new Dictionary<string, string>
        {
            { "DashboardController.cs", "décor : la zone du fond de ville de l'Accueil, pas une liste" },
            { "CityMapController.cs", "décor : la zone de la peinture de ville approchée (③), qui ne passe ni sous la barre ni sous le dock ; pas une liste" },
            { "ReputationPortrait.cs", "décor : la zone du portrait de ㊲, pas une liste" },
            // CLIENT-2, 08/10 : le décor de scène coupe ses couches au rect du SUPPORT (`Decor/Support`, et `Decor/Cerne`) — l'Image
            // carrée d'un cercle de liège déborde de 908 px ; ce n'est pas une liste, rien n'y défile (design §3.3, garde D0/D4e).
            { "DecorDeScene.cs", "décor : le clip des couches du support et du cerne (design décor de scène §3.3), pas une liste" },
            { "LieutenantScreenController.Regle.cs", "champ de saisie : le masque est le `textViewport` du `TMP_InputField` du mot de retrait (une ligne), pas une liste" },
        };

        private static readonly Regex Masque = new Regex(@"AddComponent<RectMask2D>\(\)");

        /// <summary>(fichier, posé sans ListeDefilante) pour chaque source qui pose un RectMask2D. Pure.</summary>
        internal static List<string> SansIndice(IEnumerable<(string nom, string source)> sources) =>
            sources.Where(s => Masque.IsMatch(s.source) && !s.source.Contains("ListeDefilante.")).Select(s => s.nom).OrderBy(n => n).ToList();

        [Test]
        public void L3_GardeDeClasse_ToutMasqueDeListe_PasseParListeDefilante_OuEstUneExceptionNommee()
        {
            CollectionAssert.AreEqual(new[] { "Brut.cs" }, SansIndice(new[]
            {
                ("Brut.cs", "var m = go.AddComponent<RectMask2D>();"),
                ("Equipe.cs", "var m = go.AddComponent<RectMask2D>(); ListeDefilante.Equiper(r, c, f);"),
                ("Rien.cs", "var x = 1;"),
            }), "contrôle positif : un masque sans le mécanisme est vu ; un masque équipé et un fichier sans masque non");

            var sources = Directory.GetFiles(Path.Combine(Application.dataPath, "Scripts"), "*.cs", SearchOption.AllDirectories)
                .Where(f => !f.EndsWith("ListeDefilante.cs"))
                .Select(f => (Path.GetFileName(f), File.ReadAllText(f))).ToList();
            Assert.Greater(sources.Count, 100, "anti-vacuité : l'arbre des scripts est lu");
            List<string> sans = SansIndice(sources);
            List<string> nonNommes = sans.Where(n => !MasquesSansIndice.ContainsKey(n)).ToList();
            Assert.IsEmpty(nonNommes, "ces écrans posent un RectMask2D SANS ListeDefilante ni exception nommée — une liste coupée sans défilement ni indice (cause 7) : " + string.Join(", ", nonNommes));
            List<string> perimees = MasquesSansIndice.Keys.Where(n => !sans.Contains(n)).ToList();
            Assert.IsEmpty(perimees, "exception(s) devenue(s) inutile(s) (le fichier est équipé, ou n'a plus de masque) — les retirer : " + string.Join(", ", perimees));
            foreach (string equipe in new[] { "JournalScreenController.cs", "FiliereScreenController.cs", "CarnetScreenController.cs", "LoiScreenController.cs" })
                Assert.IsTrue(sources.Any(s => s.Item1 == equipe && s.Item2.Contains("ListeDefilante.Equiper(")), equipe + " : la liste de l'écran est équipée");
            foreach (string indique in new[] { "DemolitionScreenController.cs", "ShopScreenController.cs", "DelegationScreenController.cs", "ConflitScreenController.cs", "LieutenantScreenController.cs", "ReputationScreenController.cs", "AppShell.cs", "MarcheScreenController.cs" })
                Assert.IsTrue(sources.Any(s => s.Item1 == indique && s.Item2.Contains("ListeDefilante.Indiquer(")), indique + " : le ScrollRect existant porte l'indice");
        }

        // ── le défilement MESURÉ (f2 08/10, E05 ㉛ / E06 ㉝ / E10 ㊵ du créneau groupé) ─────────────────────────────────────────────────

        /// <summary>Ce qu'un défilement jusqu'au bout a fait : la fenêtre et le contenu (u), la course ATTENDUE (contenu − fenêtre, ≥ 0), ce dont le contenu
        /// est RÉELLEMENT remonté, et si le dernier élément est entré dans la fenêtre.</summary>
        public struct Course
        {
            public float Fenetre, Contenu, Attendue, Remontee;
            public bool DernierVisible;
            public bool Deborde => Fenetre > 0f && Attendue >= 12f;
            public bool AtteintLeBout => Mathf.Abs(Remontee - Attendue) <= 1f;
        }

        /// <summary>Fait défiler `l` jusqu'au bout PAR SON SCROLLRECT (`verticalNormalizedPosition = 0`, le geste qu'un doigt finit par produire) et MESURE
        /// l'effet : le contenu a-t-il remonté de toute sa course, le `dernier` élément est-il entré dans la fenêtre ? ⚠️ La mesure ne vaut que dans le régime
        /// où elle est prise : sous une capture, l'appeler DANS `avantRendu` (après la mise en page de la résolution cible), jamais après — le canvas est alors
        /// rendu à la vue de jeu (1280×960 u) et la mesure décrit un autre écran (le « +59,7 u » de ㊵ du 08/10 était une fenêtre NÉGATIVE de −2×Px(7)).
        /// Hypothèse du composant (`Rafraichir`) : le contenu est ancré en HAUT, `anchoredPosition.y` est donc ce qui est remonté.</summary>
        public static Course DefilerJusquAuBout(ListeDefilante l, RectTransform dernier)
        {
            ScrollRect sr = l.Defilement;
            Canvas.ForceUpdateCanvases();
            RectTransform fenetre = sr.viewport != null ? sr.viewport : (RectTransform)sr.transform;
            var c = new Course { Fenetre = fenetre.rect.height, Contenu = sr.content.rect.height };
            c.Attendue = Mathf.Max(0f, c.Contenu - c.Fenetre);
            sr.verticalNormalizedPosition = 0f;
            Canvas.ForceUpdateCanvases();
            l.Rafraichir();
            c.Remontee = sr.content.anchoredPosition.y;
            if (dernier != null)
            {
                var coins = new Vector3[4];
                dernier.GetWorldCorners(coins);
                float bas = fenetre.InverseTransformPoint(coins[0]).y, haut = fenetre.InverseTransformPoint(coins[1]).y;
                c.DernierVisible = bas >= fenetre.rect.yMin - 1f && haut <= fenetre.rect.yMax + 1f;
            }
            return c;
        }

        /// <summary>L4 — le SCROLLRECT déplace le contenu (L2 posait `anchoredPosition` à la main : il ne prouvait pas qu'un geste arrive au bout). Fenêtre de
        /// 400 u, contenu de 1 000 u, dernière ligne de 50 u au pied du contenu : après `DefilerJusquAuBout`, remonté de 600 u, la dernière ligne est dans la
        /// fenêtre, le fondu s'est éteint. Un contenu qui tient : course 0, rien ne bouge.</summary>
        [Test]
        public void L4_LeScrollRect_RemonteDeTouteSaCourse_LaDerniereLigneEntreDansLaFenetre()
        {
            var (racine, contenu, l) = Fenetre(1000f);
            try
            {
                var go = new GameObject("Derniere", typeof(RectTransform));
                go.transform.SetParent(contenu, false);
                var der = (RectTransform)go.transform;
                der.anchorMin = new Vector2(0f, 0f); der.anchorMax = new Vector2(1f, 0f); der.pivot = new Vector2(0.5f, 0f);
                der.sizeDelta = new Vector2(0f, 50f); der.anchoredPosition = Vector2.zero;
                l.Rafraichir();
                Assert.AreEqual(0f, contenu.anchoredPosition.y, 1e-3f, "au départ : en haut de course");
                Course c = DefilerJusquAuBout(l, der);
                Assert.IsTrue(c.Deborde, $"anti-vacuité : le contenu déborde (fenêtre {c.Fenetre:0.#} u, contenu {c.Contenu:0.#} u)");
                Assert.AreEqual(600f, c.Attendue, 1f, "course attendue = contenu − fenêtre");
                Assert.IsTrue(c.AtteintLeBout, $"le ScrollRect a remonté le contenu de {c.Remontee:0.#} u sur {c.Attendue:0.#}");
                Assert.IsTrue(c.DernierVisible, "la dernière ligne est entrée dans la fenêtre");
                Assert.AreEqual(0f, l.OpaciteCourante, "au bout : le fondu s'est éteint");
            }
            finally { Object.DestroyImmediate(racine); }

            var (court, contenuCourt, lc) = Fenetre(300f);
            try
            {
                Course c = DefilerJusquAuBout(lc, null);
                Assert.IsFalse(c.Deborde, "tout tient : aucune course");
                Assert.AreEqual(0f, contenuCourt.anchoredPosition.y, 1f, "tout tient : rien ne bouge");
            }
            finally { Object.DestroyImmediate(court); }
        }

        /// <summary>L5 — LE DOIGT ATTEINT LA FENÊTRE (㊴ 12/11). Un écran pose son FOND par un helper qui éteint `raycastTarget` ; `Equiper` le réutilise comme
        /// receveur ; `Indiquer` le garantit aussi aux écrans qui avaient déjà leur `ScrollRect` (23/12). EFFET mesuré par le vrai raycast d'un EventSystem, sur un point de la fenêtre où le
        /// contenu n'a AUCUN graphique : le premier touché a pour gestionnaire de glissé le ScrollRect. Les trois formes : fond posé + `Equiper` (non raycastable avant), sans fond +
        /// `Equiper` (receveur créé), sans fond + `Indiquer` (le `ScrollRect` posé par l'écran).
        /// CONTRÔLE : le receveur repassé non raycastable ⇒ plus aucun gestionnaire de glissé n'est atteint (le cas d'avant le correctif).</summary>
        [UnityEngine.TestTools.UnityTest]
        public System.Collections.IEnumerator L5_LeReceveur_EstRaycastable_LeGlisseSurUnVideDeLaFenetre_AtteintLeScrollRect()
        {
            var canvasGo = new GameObject("CanvasL5", typeof(RectTransform), typeof(Canvas), typeof(GraphicRaycaster));
            var esGo = new GameObject("EsL5", typeof(UnityEngine.EventSystems.EventSystem));
            try
            {
                canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
                UnityEngine.EventSystems.EventSystem.current = esGo.GetComponent<UnityEngine.EventSystems.EventSystem>();   // un résiduel ne gagne pas l'élection
                yield return null;   // ⛔ run 7 : sans frame, le canvas Overlay n'est pas encore posé sur l'écran — le raycast ne touchait RIEN (instrument, pas l'écran)
                foreach (string cas in new[] { "fond posé + Equiper", "sans fond + Equiper", "sans fond + Indiquer" })
                {
                    bool fondDejaPose = cas == "fond posé + Equiper";
                    var cadreGo = new GameObject("FenetreL5", typeof(RectTransform));
                    cadreGo.transform.SetParent(canvasGo.transform, false);
                    var cadre = (RectTransform)cadreGo.transform;
                    cadre.anchorMin = cadre.anchorMax = new Vector2(0.5f, 0.5f); cadre.sizeDelta = new Vector2(300f, 200f);
                    cadreGo.AddComponent<RectMask2D>();
                    if (fondDejaPose)
                    {
                        Image fond = cadreGo.AddComponent<Image>();
                        fond.color = new Color(0.05f, 0.06f, 0.07f, 1f);
                        fond.raycastTarget = false;   // ce que fait le helper de fond des écrans
                    }
                    var contenuGo = new GameObject("Contenu", typeof(RectTransform));
                    contenuGo.transform.SetParent(cadre, false);
                    var contenu = (RectTransform)contenuGo.transform;
                    contenu.anchorMin = new Vector2(0f, 1f); contenu.anchorMax = new Vector2(1f, 1f); contenu.pivot = new Vector2(0.5f, 1f);
                    contenu.sizeDelta = new Vector2(0f, 600f);

                    ListeDefilante l;
                    if (cas == "sans fond + Indiquer")
                    {
                        ScrollRect sr = cadreGo.AddComponent<ScrollRect>();   // comme les écrans : ils posent leur ScrollRect, puis demandent l'indice
                        sr.horizontal = false; sr.vertical = true; sr.movementType = ScrollRect.MovementType.Clamped;
                        sr.viewport = cadre; sr.content = contenu;
                        l = ListeDefilante.Indiquer(sr, new Color(0.05f, 0.06f, 0.07f));
                    }
                    else l = ListeDefilante.Equiper(cadre, contenu, new Color(0.05f, 0.06f, 0.07f));
                    Image receveur = cadreGo.GetComponent<Image>();
                    Assert.IsNotNull(receveur, $"({cas}) la fenêtre porte un graphique receveur");
                    Assert.IsTrue(receveur.raycastTarget, $"({cas}) le receveur du ScrollRect est raycastable");
                    if (fondDejaPose) Assert.AreEqual(1f, receveur.color.a, 1e-3f, "le fond réutilisé garde sa couleur (on ne repeint pas l'écran)");

                    yield return null;
                    Canvas.ForceUpdateCanvases();
                    GameObject gestionnaire = PremierGestionnaireDeGlisse(cadre);
                    Assert.AreSame(l.Defilement.gameObject, gestionnaire,
                        $"({cas}) un glissé posé sur un VIDE de la fenêtre atteint le ScrollRect (atteint : {(gestionnaire != null ? gestionnaire.name : "rien")})");

                    receveur.raycastTarget = false;   // CONTRÔLE : le monde d'avant le correctif
                    Assert.IsNull(PremierGestionnaireDeGlisse(cadre), "CONTRÔLE : receveur non raycastable ⇒ aucun gestionnaire de glissé atteint");
                    Object.DestroyImmediate(cadreGo);
                }
            }
            finally { Object.DestroyImmediate(esGo); Object.DestroyImmediate(canvasGo); }
        }

        // ── L6 — les trois écrans réels AU JOUR 1, à 1080×1920 sous chrome (spec « fenêtres sourdes », 23/12) ──────────────────────
        // Trois lectures, écran par écran : n°2 rouge avec « premier touché : le décor, ou rien » ⇒ l'écran est sourd ; n°2 vert
        // sans le receveur d'`Indiquer` ⇒ la prémisse est fausse pour cet écran ; n°0 ou n°1 rouge ⇒ l'instrument ou le monde.

        [UnityEngine.TestTools.UnityTest, Timeout(120000)]
        public System.Collections.IEnumerator L6a_LeMiroir_A1920_LeBoutonTientSansGlisser_EtLeDoigtFaitDefilerJusquAuPanneau()
        {
            using (var tel = new TelephoneDebout(1920))
            {
                yield return null;
                ReputationScreenController ecran = MonterLeMiroir(tel);
                yield return null; yield return null;

                tel.AssertPose("ReputationRoot");
                ListeDefilante l = LaListe(tel);
                var (corps, fenetre, contenu, pied, panneau) = LeMiroirEnPieces(tel, l);
                RectTransform cta = (RectTransform)ecran.CtaDonnerRegle.transform;

                // à l'ouverture, sans glisser : le bouton est entier, le pied tient au bas du cadre, et le panneau passe au pli
                Assert.IsTrue(TelephoneDebout.DansLaFenetre(corps, cta), "à 1920 le bouton du pied est entier dans le cadre SANS glisser");
                Assert.AreEqual(corps.rect.yMin, DansLeRepere(corps, pied).yMin, 1f, "contenu long : le pied tient au bas du cadre");
                Assert.IsFalse(TelephoneDebout.DansLaFenetre(fenetre, panneau), "anti-vacuité : à l'ouverture le panneau n'est pas entier");
                var mir6 = (RectTransform)contenu.Find("Miroir/Mir6");
                Assert.IsNotNull(mir6, "N°0 (monde) : le portrait et ses voyants (Mir6) sont là");
                Assert.IsTrue(TelephoneDebout.DansLaFenetre(fenetre, mir6), "à l'ouverture le portrait et les quatre voyants sont entiers");
                Assert.GreaterOrEqual(DansLeRepere(fenetre, mir6).yMin, fenetre.rect.yMin + ListeDefilante.HauteurDuFondu, "et au-dessus du fondu");
                LeBoutonNEstPasVole(ecran, cta);

                float course = contenu.rect.height - fenetre.rect.height;
                LeDoigtPuisLaCourse(tel, l, panneau, "miroir", null);
                Assert.AreEqual(course, contenu.anchoredPosition.y, 1f, "la course est contenu − fenêtre");
                Assert.GreaterOrEqual(DansLeRepere(corps, panneau).yMin, DansLeRepere(corps, pied).yMax - 1f,
                    "au bout de la course, le panneau n'est pas resté SOUS le pied");
                LeControle(l, "miroir", null);

                // CONTRÔLE : le pied remis dans le flux (le monde d'avant) ⇒ le bouton n'est plus entier à l'ouverture
                contenu.anchoredPosition = Vector2.zero;
                pied.SetParent(contenu, false);
                LayoutRebuilder.ForceRebuildLayoutImmediate(corps);
                Canvas.ForceUpdateCanvases();
                Assert.IsFalse(TelephoneDebout.DansLaFenetre(corps, cta), "CONTRÔLE : pied dans le contenu ⇒ le bouton est coupé à 1920");
            }
        }

        [UnityEngine.TestTools.UnityTest, Timeout(120000)]
        public System.Collections.IEnumerator L6a_LeMiroir_A2400_LeReceveurNeVolePasLeBouton()
        {
            using (var tel = new TelephoneDebout(2400))
            {
                yield return null;
                ReputationScreenController ecran = MonterLeMiroir(tel);
                yield return null; yield return null;

                tel.AssertPose("ReputationRoot");
                ListeDefilante l = LaListe(tel);
                var (corps, _, _, pied, panneau) = LeMiroirEnPieces(tel, l);
                Assert.IsFalse(l.ContenuDepasse, "à 2400 tout tient : rien à faire défiler");
                // le bouton reste à sa place de FLUX : un écart de bloc (9 px CSS sur 300) sous le panneau — ancré au bas du cadre, il descendrait de 3 u
                Assert.AreEqual(9f * 1280f / 300f, DansLeRepere(corps, panneau).yMin - DansLeRepere(corps, pied).yMax, 1f,
                    "à 2400 le pied n'a pas bougé : il suit le panneau");
                LeBoutonNEstPasVole(ecran, (RectTransform)ecran.CtaDonnerRegle.transform);
            }
        }

        [UnityEngine.TestTools.UnityTest, Timeout(120000)]
        public System.Collections.IEnumerator L6b_LeConflit_SansGrosBras_A1920_LeDoigtFaitDefilerJusquALaDerniereFamille()
        {
            using (var tel = new TelephoneDebout(1920))
            {
                yield return null;
                ConflitScreenController ecran = tel.Monter<ConflitScreenController>();
                ecran.RendrePourTest(new GetLieutenantsResponseDto { lieutenants = new LieutenantRowDto[0] },
                                     new GetEngagementsResponseDto { engagements = new EngagementDto[0] });
                yield return null; yield return null;

                tel.AssertPose("ConflitRoot");
                ListeDefilante l = LaListe(tel);
                RectTransform derniere = LePlusBas(tel, "Famille_", ConflitResolvers.DomaineFamilles.Length);
                LeDoigtPuisLaCourse(tel, l, derniere, "conflit", null);
                LeControle(l, "conflit", null);
            }
        }

        // ⚠️ AMENDÉ (23/12, CLIENT-2) : à 1920 la bande de scène CÈDE (`CederLaScene`, f940baef) et les quatre plaques tiennent entières ;
        //    l'écran ne défile plus. La garde dit les deux choses : à 1920 la dernière plaque se voit sans geste ; sur un téléphone plus
        //    COURT (1080×1700), où la cession ne suffit plus, la liste défile au doigt.
        [UnityEngine.TestTools.UnityTest, Timeout(120000)]
        public System.Collections.IEnumerator L6c_CeQueVousAvezConfie_Jour1_A1920_ToutTientSansGlisser()
        {
            using (var tel = new TelephoneDebout(1920))
            {
                yield return null;
                MonterLaDelegationDuJour1(tel);
                yield return null; yield return null;

                tel.AssertPose("DelegationRoot");
                ListeDefilante l = LaListe(tel);
                RectTransform derniere = LePlusBas(tel, "Plaque_", DelegationCatalogue.Live.Length);
                Assert.IsFalse(l.ContenuDepasse, "à 1920 la scène cède : rien à faire défiler");
                Assert.IsTrue(TelephoneDebout.DansLaFenetre((RectTransform)l.Defilement.transform, derniere), "la dernière plaque est entière dans la fenêtre");
            }
        }

        [UnityEngine.TestTools.UnityTest, Timeout(120000)]
        public System.Collections.IEnumerator L6c_CeQueVousAvezConfie_Jour1_EcranCourt_LeDoigtFaitDefilerJusquALaDernierePlaque()
        {
            using (var tel = new TelephoneDebout(1700))
            {
                yield return null;
                MonterLaDelegationDuJour1(tel);
                yield return null; yield return null;

                tel.AssertPose("DelegationRoot");
                ListeDefilante l = LaListe(tel);
                RectTransform derniere = LePlusBas(tel, "Plaque_", DelegationCatalogue.Live.Length);
                LeDoigtPuisLaCourse(tel, l, derniere, "délégation", null);
                LeControle(l, "délégation", null);
            }
        }

        private static void MonterLaDelegationDuJour1(TelephoneDebout tel)
        {
            DelegationScreenController ecran = tel.Monter<DelegationScreenController>();
            ecran.RendrePourTest(new GetMetaTaskCategoriesResponseDto
            {
                task_categories = DelegationCatalogue.Live.Select(c => new TaskCategoryRowDto
                    { category_key = c.cle, mastery_bucket = "NASCENT", delegation_state = "SELF" }).ToArray(),
                delegated = new DelegatedSummaryDto[0],
            }, null, jetonDepense: false);
        }

        private static ReputationScreenController MonterLeMiroir(TelephoneDebout tel)
        {
            ReputationScreenController ecran = tel.Monter<ReputationScreenController>();
            ecran.RendrePourTest(new ReputationSurfaceDto
            {
                boss_mirror = new BossMirrorDto { consistency_cue = "indeterminate", declared_rules = new DeclaredRuleDto[0], portrait_posture = "attentive" },
            });
            return ecran;
        }

        /// <summary>Le Miroir monté, pièce par pièce, STRUCTURE vérifiée avant toute mesure : la fenêtre est un enfant de `Corps` qui porte le
        /// défilement et le masque ; le pied est un enfant direct de `Corps`, après elle ; le panneau est le dernier bloc qui défile.</summary>
        private static (RectTransform corps, RectTransform fenetre, RectTransform contenu, RectTransform pied, RectTransform panneau) LeMiroirEnPieces(
            TelephoneDebout tel, ListeDefilante l)
        {
            var corps = (RectTransform)tel.AssertPose("ReputationRoot").Find("Corps");
            Assert.IsNotNull(corps, "le cadre (Corps) est introuvable");
            var fenetre = (RectTransform)l.Defilement.transform;
            Assert.AreEqual("Fenetre", fenetre.name, "le défilement est porté par la fenêtre");
            Assert.AreSame(corps, fenetre.parent, "la fenêtre est un enfant de Corps");
            Assert.AreSame(fenetre, l.Defilement.viewport, "viewport = Fenetre");
            Assert.IsNotNull(fenetre.GetComponent<RectMask2D>(), "la fenêtre porte le masque");
            Assert.IsNull(corps.GetComponent<RectMask2D>(), "Corps ne masque plus");
            Assert.IsNull(corps.GetComponent<ScrollRect>(), "Corps ne défile plus");
            var pied = (RectTransform)corps.Find("Pied");
            Assert.IsNotNull(pied, "le pied est un enfant direct de Corps");
            Assert.Greater(pied.GetSiblingIndex(), fenetre.GetSiblingIndex(), "le pied est dessiné et touché par-dessus la fenêtre");
            RectTransform contenu = l.Defilement.content;
            Assert.AreSame(fenetre, contenu.parent, "le contenu est dans la fenêtre");
            var panneau = (RectTransform)contenu.GetChild(contenu.childCount - 1);
            Assert.AreEqual("Panneau", panneau.name, "le panneau est le dernier bloc qui défile");
            return (corps, fenetre, contenu, pied, panneau);
        }

        /// <summary>Le rect de `element` dans le repère de `repere`.</summary>
        private static Rect DansLeRepere(RectTransform repere, RectTransform element)
        {
            var coins = new Vector3[4];
            element.GetWorldCorners(coins);
            Vector3 bas = repere.InverseTransformPoint(coins[0]), haut = repere.InverseTransformPoint(coins[2]);
            return Rect.MinMaxRect(bas.x, bas.y, haut.x, haut.y);
        }

        /// <summary>La liste de l'écran monté : une seule sous le `Cadre`, déjà rafraîchie.</summary>
        private static ListeDefilante LaListe(TelephoneDebout tel)
        {
            ListeDefilante[] listes = tel.Cadre.GetComponentsInChildren<ListeDefilante>(true);
            Assert.AreEqual(1, listes.Length, "N°0 (monde) : une et une seule ListeDefilante sous l'écran");
            listes[0].Rafraichir();
            return listes[0];
        }

        private static RectTransform LePlusBas(TelephoneDebout tel, string prefixe, int attendus)
        {
            List<RectTransform> tous = tel.Cadre.GetComponentsInChildren<RectTransform>(false).Where(t => t.name.StartsWith(prefixe)).ToList();
            Assert.AreEqual(attendus, tous.Count, $"N°0 (monde) : {attendus} « {prefixe}… » attendus à l'écran");
            return tous.OrderBy(t => t.TransformPoint(t.rect.center).y).First();
        }

        private static IEnumerable<Vector2> Grille(RectTransform fenetre)
        {
            Rect r = fenetre.rect;
            for (int i = 1; i <= 3; i++)
                for (int j = 1; j <= 9; j++)
                    yield return RectTransformUtility.WorldToScreenPoint(null,
                        fenetre.TransformPoint(new Vector3(r.xMin + r.width * i / 4f, r.yMin + r.height * j / 10f, 0f)));
        }

        private static void LeDoigtPuisLaCourse(TelephoneDebout tel, ListeDefilante l, RectTransform dernier, string ecran, RectTransform bouton)
        {
            RectTransform fenetre = (RectTransform)l.Defilement.transform;
            Assert.IsTrue(l.ContenuDepasse, $"N°1 ({ecran}, anti-vacuité) : à cette hauteur le contenu dépasse la fenêtre");

            var sourds = new List<string>();
            foreach (Vector2 p in Grille(fenetre))
            {
                if (TelephoneDebout.QuiGlisse(p) == l.Defilement.gameObject) continue;
                GameObject touche = TelephoneDebout.PremierTouche(p);
                sourds.Add($"({p.x:0},{p.y:0}) premier touché : {(touche != null ? touche.name : "rien")}");
            }
            Assert.IsEmpty(sourds, $"N°2 ({ecran}) : un glissé parti de ces points de la fenêtre ne l'atteint pas ({sourds.Count}/27) — " + string.Join(" · ", sourds));

            float cache = l.Defilement.content.rect.height - fenetre.rect.height;
            ProductionClickSupport.Glisser(l.Defilement, new Vector2(0f, cache * tel.Toile.scaleFactor + 2f));
            Canvas.ForceUpdateCanvases();
            l.Rafraichir();
            Assert.IsTrue(TelephoneDebout.DansLaFenetre(fenetre, dernier),
                $"N°3 ({ecran}) : après un glissé de {cache:0} u, « {dernier.name} » n'est pas entier dans la fenêtre");
        }

        private static void LeBoutonNEstPasVole(ReputationScreenController ecran, RectTransform cta)
        {
            GameObject touche = TelephoneDebout.PremierTouche(TelephoneDebout.Centre(cta));
            Assert.IsNotNull(touche, "N°4 : rien au centre du bouton « Donner une première règle »");
            Assert.AreSame(ecran.CtaDonnerRegle.gameObject,
                UnityEngine.EventSystems.ExecuteEvents.GetEventHandler<UnityEngine.EventSystems.IPointerClickHandler>(touche),
                $"N°4 : le clic au centre du bouton ne lui revient pas (premier touché : {touche.name})");
        }

        /// <summary>N°5 — contrôle positif : le receveur éteint, plus aucun point ne rend la fenêtre (ceux couverts par le bouton exceptés).</summary>
        private static void LeControle(ListeDefilante l, string ecran, RectTransform bouton)
        {
            Image receveur = l.Defilement.GetComponent<Image>();
            Assert.IsNotNull(receveur, $"N°5 ({ecran}) : la fenêtre porte un graphique receveur");
            receveur.raycastTarget = false;
            int juges = 0;
            foreach (Vector2 p in Grille((RectTransform)l.Defilement.transform))
            {
                GameObject touche = TelephoneDebout.PremierTouche(p);
                if (bouton != null && touche != null && touche.transform.IsChildOf(bouton)) continue;
                juges++;
                Assert.AreNotSame(l.Defilement.gameObject, TelephoneDebout.QuiGlisse(p),
                    $"N°5 ({ecran}, contrôle) : receveur éteint, le point ({p.x:0},{p.y:0}) atteint encore la fenêtre (via {(touche != null ? touche.name : "rien")})");
            }
            Assert.Greater(juges, 0, $"N°5 ({ecran}) : le contrôle n'a jugé aucun point");
        }

        /// <summary>Raycast de l'EventSystem courant au centre de `rt` ; rend le gestionnaire de GLISSÉ du premier touché (null si rien).</summary>
        private static GameObject PremierGestionnaireDeGlisse(RectTransform rt)
        {
            var es = UnityEngine.EventSystems.EventSystem.current;
            Assert.IsNotNull(es, "précondition : un EventSystem courant");
            Vector2 centre = RectTransformUtility.WorldToScreenPoint(null, rt.TransformPoint(rt.rect.center));
            var r = new List<UnityEngine.EventSystems.RaycastResult>();
            es.RaycastAll(new UnityEngine.EventSystems.PointerEventData(es) { position = centre }, r);
            return r.Count == 0 ? null : UnityEngine.EventSystems.ExecuteEvents.GetEventHandler<UnityEngine.EventSystems.IDragHandler>(r[0].gameObject);
        }
    }
}
