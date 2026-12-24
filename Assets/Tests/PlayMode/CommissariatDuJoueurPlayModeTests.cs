using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using MafiaCleanCity.CitySim.Precinct;
using MafiaCleanCity.I18n;
using MafiaCleanCity.Shell;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.CityMap.Tests
{
    // ⑰ LES SIX COMMISSARIATS (design `dire-comment-agir` §3, falsifiables C-1..C-5). Hors réseau : des corps FABRIQUÉS passent par
    // `RendrePourTest`, donc par le même `Rendre()` que le jeu. Le catalogue est vidé : les textes lus sont les replis français.
    //   C-1  6 servis ⇒ 6 fiches, 1 à 6 dans l'ordre ; contrôle : 5 servis ⇒ 5 fiches
    //   C-2  HUNTING + HIGH · 404 aux deux · 500 · une seule des deux lectures en échec · valeur hors domaine
    //   C-3  les trois cas du pied, et le singulier
    //   C-4  la note sur la seule fiche où sont les bâtiments
    //   C-5  à 1080×1920 : le pied s'atteint, rien sous la barre d'onglets, les rangées d'aplomb (des RECTS, pas l'image)
    [Category("CommissariatDuJoueur")]
    public class CommissariatDuJoueurPlayModeTests
    {
        private readonly List<GameObject> montes = new List<GameObject>();

        [SetUp] public void Preparer() => I18nCatalog.Oublier();

        [TearDown]
        public void Nettoyer()
        {
            foreach (GameObject go in montes) if (go != null) Object.DestroyImmediate(go);
            montes.Clear();
            I18nCatalog.Oublier();
        }

        // les 18 districts tels que `world/districts` les sert (relevé 12/11, `Tools/juge-donnees/vente-35/…/06-world-districts.json`)
        private static readonly string[] Noms =
        {
            "Les Bassins", "Quai-Nord", "Sarnes", "La Colonne", "Hautes-Marches", "Verrier", "Saint-Brand", "Le Treillis", "Marne-Basse",
            "Orsel", "Les Entrepôts", "Dépôt-Est", "Le Verre", "Place des Comptes", "La Chancellerie", "La Lisière", "Les Friches", "Pont-Gris",
        };

        /// <summary>Servis dans le DÉSORDRE (le dernier d'abord) : le tri est celui de l'écran.</summary>
        private static List<DistrictDto> Monde(int commissariats = 6) =>
            Enumerable.Range(1, commissariats * 3).Reverse()
                .Select(id => new DistrictDto { id = id, precinct_id = (id - 1) / 3 + 1, name = Noms[id - 1] }).ToList();

        private static LecturesDuCommissariat Lus(Releve croyance, Releve patrouille) =>
            new LecturesDuCommissariat { Croyance = croyance, Patrouille = patrouille };

        private static LecturesDuCommissariat Lus(string croyance, string patrouille) => Lus(Releve.Lu(croyance), Releve.Lu(patrouille));

        /// <summary>Six commissariats au même régime, puis les exceptions posées par l'appelant.</summary>
        private static Dictionary<int, LecturesDuCommissariat> Tous(string croyance, string patrouille) =>
            Enumerable.Range(1, 6).ToDictionary(i => i, _ => Lus(croyance, patrouille));

        private PrecinctScreenController Monter(Transform parent = null)
        {
            var go = new GameObject("Commissariats", typeof(RectTransform));
            if (parent != null) go.transform.SetParent(parent, false);
            else montes.Add(go);
            return go.AddComponent<PrecinctScreenController>();
        }

        private PrecinctScreenController Rendu(List<DistrictDto> monde, Dictionary<int, LecturesDuCommissariat> lus, BatimentPossedeDto[] possedes = null)
        {
            PrecinctScreenController e = Monter();
            e.RendrePourTest(monde, lus, possedes);
            return e;
        }

        private static Transform Contenu(PrecinctScreenController e) => e.transform.Find("Defile/Contenu");

        private static List<Transform> Actifs(Transform racine, string prefixe) =>
            racine.GetComponentsInChildren<Transform>(false).Where(t => t.name.StartsWith(prefixe)).ToList();

        private static List<Transform> Fiches(PrecinctScreenController e) => Actifs(Contenu(e), "Fiche_");

        private static string Nu(string texte) => Regex.Replace(texte, "<[^>]+>", "");

        private static string Texte(Transform racine, string chemin) => Nu(racine.Find(chemin).GetComponent<TextMeshProUGUI>().text);

        private static int PastillesPleines(Transform fiche) =>
            Actifs(fiche, "Pastille_").Count(p => ColorUtility.ToHtmlStringRGB(p.GetComponent<Image>().color) == "2B2622");

        private static string Pied(PrecinctScreenController e)
        {
            Transform p = Contenu(e).Find("Pied");
            return p == null ? null : Nu(p.GetComponent<TextMeshProUGUI>().text);
        }

        // ═══ C-1 ═════════════════════════════════════════════════════════════════════════════════════

        [Test]
        public void C1_SixServis_SixFichesDansLOrdre_ControleCinqServis()
        {
            PrecinctScreenController e = Rendu(Monde(), Tous("WATCHFUL", "LOW"));
            List<Transform> fiches = Fiches(e);
            CollectionAssert.AreEqual(Enumerable.Range(1, 6).Select(i => "Commissariat " + i), fiches.Select(f => Texte(f, "Numero")));
            Assert.AreEqual("Les Bassins · Quai-Nord · Sarnes", Texte(fiches[0], "Quartiers"), "les noms entiers, dans l'ordre des districts");
            Assert.AreEqual("6 commissariats · relevé de nos guetteurs", Nu(e.transform.Find("Tete/Entete/Rang/Sous").GetComponent<TextMeshProUGUI>().text));
            Assert.AreEqual(1, e.RendusEffectues);
            Assert.AreEqual("Le commissariat", Texte(e.transform, "Tete/Entete/Rang/Titre"), "le titre est le mot du menu");

            PrecinctScreenController cinq = Rendu(Monde(5), Tous("WATCHFUL", "LOW"));
            Assert.AreEqual(5, Fiches(cinq).Count, "CONTRÔLE : le nombre de fiches est celui que le monde SERT");
        }

        [Test]
        public void C1_LaListeDesCommissariats_DistinctsEtTries()
        {
            var monde = new List<DistrictDto>
            {
                new DistrictDto { id = 9, precinct_id = 3 }, new DistrictDto { id = 1, precinct_id = 1 },
                new DistrictDto { id = 8, precinct_id = 3 }, new DistrictDto { id = 40, precinct_id = 0 },
            };
            CollectionAssert.AreEqual(new[] { 1, 3 }, TableauDesCommissariats.Commissariats(monde));
            CollectionAssert.IsEmpty(TableauDesCommissariats.Commissariats(null));
        }

        // ═══ C-2 ═════════════════════════════════════════════════════════════════════════════════════

        [Test]
        public void C2_LeTamponEtLesPastilles_SelonLesDeuxLectures()
        {
            Dictionary<int, LecturesDuCommissariat> lus = Tous("WATCHFUL", "LOW");
            lus[1] = Lus("HUNTING", "HIGH");
            lus[2] = Lus(Releve.Rate(404), Releve.Rate(404));
            lus[3] = Lus(Releve.Rate(500), Releve.Rate(500));
            lus[4] = Lus(Releve.Rate(0), Releve.Lu("MEDIUM"));      // la croyance seule en échec (réseau)
            lus[5] = Lus(Releve.Lu("SUSPICIOUS"), Releve.Rate(200)); // la patrouille seule en échec (corps illisible)
            lus[6] = Lus("PANIQUE", "ENRAGEE");                      // hors domaine
            List<Transform> f = Fiches(Rendu(Monde(), lus));
            string[] tampons = f.Select(x => Texte(x, "Tampon/Mot")).ToArray();
            CollectionAssert.AreEqual(new[] { "EN CHASSE", "EN SOMMEIL", "—", "—", "SOUPÇON", "—" }, tampons);
            CollectionAssert.AreEqual(new[] { 4, 1, 0, 3, 0, 0 }, f.Select(PastillesPleines).ToArray(), "la moitié bien lue reste affichée");
            foreach (Transform x in f) Assert.AreEqual(4, Actifs(x, "Pastille_").Count, "anti-vacuité : quatre pastilles par fiche");
        }

        [Test]
        public void C2_DouzeEchecs_LeTableauNAPasRepondu_ControleDouze404()
        {
            Dictionary<int, LecturesDuCommissariat> pannes = Enumerable.Range(1, 6).ToDictionary(i => i, _ => Lus(Releve.Rate(500), Releve.Rate(0)));
            PrecinctScreenController e = Rendu(Monde(), pannes);
            Assert.AreEqual(0, Fiches(e).Count);
            Assert.AreEqual("Le commissariat n’a pas répondu.", Texte(Contenu(e), "FichePanne/Panne"));
            Assert.IsNull(Pied(e));
            Assert.AreEqual(1, e.RendusEffectues, "le compteur monte aussi sur la panne");

            PrecinctScreenController muet = Rendu(null, null);
            Assert.IsNotNull(Contenu(muet).Find("FichePanne"), "`world/districts` en échec ⇒ la même phrase");
            Assert.AreEqual(1, muet.RendusEffectues);

            Dictionary<int, LecturesDuCommissariat> repos = Enumerable.Range(1, 6).ToDictionary(i => i, _ => Lus(Releve.Rate(404), Releve.Rate(404)));
            PrecinctScreenController calme = Rendu(Monde(), repos);
            Assert.IsNull(Contenu(calme).Find("FichePanne"), "CONTRÔLE : 404 n'est pas une panne");
            Assert.AreEqual(6, Actifs(Contenu(calme), "Fiche_").Count);
        }

        // ═══ C-3 ═════════════════════════════════════════════════════════════════════════════════════

        [Test]
        public void C3_LesTroisCasDuPied_EtLeSingulier()
        {
            Assert.AreEqual("6 d’entre eux vous chassent — aucun ne dort", Pied(Rendu(Monde(), Tous("HUNTING", "HIGH"))));

            Dictionary<int, LecturesDuCommissariat> unDort = Tous("HUNTING", "HIGH");
            unDort[2] = Lus(Releve.Rate(404), Releve.Rate(404));
            Assert.AreEqual("5 d’entre eux vous chassent.", Pied(Rendu(Monde(), unDort)), "un commissariat dort : on ne l'affirme pas");

            Dictionary<int, LecturesDuCommissariat> unMuet = Tous("HUNTING", "HIGH");
            unMuet[2] = Lus(Releve.Lu("HUNTING"), Releve.Rate(500));
            Assert.AreEqual("6 d’entre eux vous chassent.", Pied(Rendu(Monde(), unMuet)), "une lecture en échec : on n'affirme rien du tableau entier");

            Dictionary<int, LecturesDuCommissariat> inconnu = Tous("HUNTING", "HIGH");
            inconnu[2] = Lus("PANIQUE", "HIGH");
            Assert.AreEqual("5 d’entre eux vous chassent.", Pied(Rendu(Monde(), inconnu)), "une croyance hors domaine : de même");

            Dictionary<int, LecturesDuCommissariat> illisible = Tous("HUNTING", "HIGH");
            illisible[2] = Lus("HUNTING", "ENRAGEE");
            Assert.AreEqual("6 d’entre eux vous chassent.", Pied(Rendu(Monde(), illisible)), "une patrouille hors domaine : de même");
            illisible[2] = Lus("HUNTING", "LOW");
            Assert.AreEqual("6 d’entre eux vous chassent — aucun ne dort", Pied(Rendu(Monde(), illisible)), "CONTRÔLE : la même fiche lisible");

            Dictionary<int, LecturesDuCommissariat> un = Tous("WATCHFUL", "LOW");
            un[1] = Lus("HUNTING", "HIGH");
            Assert.AreEqual("Un d’entre eux vous chasse — aucun ne dort", Pied(Rendu(Monde(), un)));
            un[2] = Lus("DORMANT", "QUIET");
            Assert.AreEqual("Un d’entre eux vous chasse.", Pied(Rendu(Monde(), un)));

            Assert.IsNull(Pied(Rendu(Monde(), Tous("WATCHFUL", "LOW"))), "personne en chasse : pas de pied");
        }

        // ═══ C-4 ═════════════════════════════════════════════════════════════════════════════════════

        [Test]
        public void C4_LaNote_SurLaSeuleFicheOuSontLesBatiments()
        {
            var possedes = new[]
            {
                new BatimentPossedeDto { building = "a", district_id = 16 }, new BatimentPossedeDto { building = "b", district_id = 17 },
                new BatimentPossedeDto { building = "c", district_id = 18 }, new BatimentPossedeDto { building = "d", district_id = 99 },
            };
            List<Transform> f = Fiches(Rendu(Monde(), Tous("WATCHFUL", "LOW"), possedes));
            CollectionAssert.AreEqual(new[] { "Fiche_6" }, f.Where(x => x.Find("Note") != null).Select(x => x.name));
            Assert.AreEqual("vos 3 bâtiments sont ici", Texte(f[5], "Note"), "le district 99, non servi, ne compte nulle part");

            List<Transform> sans = Fiches(Rendu(Monde(), Tous("WATCHFUL", "LOW"), null));
            Assert.AreEqual(6, sans.Count, "`me/buildings` en échec : les fiches s'affichent");
            Assert.AreEqual(0, sans.Count(x => x.Find("Note") != null));
        }

        // ═══ C-5 ═════════════════════════════════════════════════════════════════════════════════════

        private static Rect DansLeCanvas(RectTransform r, Transform canvas)
        {
            var coins = new Vector3[4];
            r.GetWorldCorners(coins);
            Vector3 bas = canvas.InverseTransformPoint(coins[0]), haut = canvas.InverseTransformPoint(coins[2]);
            return Rect.MinMaxRect(bas.x, bas.y, haut.x, haut.y);
        }

        [UnityTest]
        public IEnumerator C5_A1080x1920_LePiedSAtteint_RienSousLesOnglets_LesRangeesDAplomb()
        {
            float hautAvant = ShellChrome.TopInsetPx, basAvant = ShellChrome.BottomInsetPx;
            var cvGo = new GameObject("CanvasCommissariats", typeof(RectTransform), typeof(Canvas));
            montes.Add(cvGo);
            try
            {
                const float onglets = 245f;
                ShellChrome.PublierInsets(0f, onglets);   // avant le montage : la marge basse se lit à la construction
                cvGo.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
                var cv = (RectTransform)cvGo.transform;
                cv.sizeDelta = new Vector2(1280f, 1280f * 1920f / 1080f);   // 1080×1920 à la largeur de référence du shell
                cv.position = Vector3.zero;
                PrecinctScreenController e = Monter(cv);
                e.SetMountParent(cv);
                e.RendrePourTest(Monde(), Tous("HUNTING", "HIGH"), new[] { new BatimentPossedeDto { building = "a", district_id = 16 } });
                yield return null; yield return null;
                var fenetre = (RectTransform)e.transform.Find("Defile");
                var contenu = (RectTransform)Contenu(e);
                Canvas.ForceUpdateCanvases();
                LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)e.transform);
                LayoutRebuilder.ForceRebuildLayoutImmediate(contenu);
                Canvas.ForceUpdateCanvases();

                Rect ecran = DansLeCanvas(cv, cv), vue = DansLeCanvas(fenetre, cv);
                Assert.GreaterOrEqual(vue.yMin, ecran.yMin + onglets - 0.5f, "la fenêtre qui rogne les fiches s'arrête au-dessus de la barre d'onglets");
                Assert.Greater(vue.height, ecran.height / 3f, "anti-vacuité : la fenêtre a une hauteur");

                List<Transform> fiches = Fiches(e);
                Assert.AreEqual(6, fiches.Count);
                for (int i = 0; i < 6; i += 2)
                {
                    Rect g = ((RectTransform)fiches[i]).rect, d = ((RectTransform)fiches[i + 1]).rect;
                    Assert.Greater(g.height, 100f, "anti-vacuité : la fiche a une hauteur");
                    Assert.AreEqual(g.height, d.height, 0.5f, $"rangée {i / 2} : les deux fiches ont la même hauteur");
                    Assert.AreEqual(g.width, d.width, 0.5f, $"rangée {i / 2} : deux colonnes de même largeur");
                }

                // la rangée qui décide : la fiche 6 porte la note, la 5 non — sans hauteur forcée, elles différeraient
                Assert.IsNull(fiches[4].Find("Note"));
                Assert.IsNotNull(fiches[5].Find("Note"), "anti-vacuité : une seule des deux fiches a une note");
                var sansNote = (RectTransform)fiches[4];
                var avecNote = (RectTransform)fiches[5];
                Assert.Greater(LayoutUtility.GetPreferredHeight(avecNote), LayoutUtility.GetPreferredHeight(sansNote) + 1f,
                               "anti-vacuité : leurs contenus n'ont pas la même hauteur");
                Assert.AreEqual(avecNote.rect.height, sansNote.rect.height, 0.5f, "les deux fiches ont la même hauteur");
                Assert.GreaterOrEqual(sansNote.rect.height, LayoutUtility.GetPreferredHeight(avecNote) - 0.5f, "celle de la plus haute");

                int lignesMax = 0;
                foreach (Transform f in fiches)
                {
                    TextMeshProUGUI q = f.Find("Quartiers").GetComponent<TextMeshProUGUI>();
                    q.ForceMeshUpdate();
                    int lignes = q.textInfo.lineCount;
                    lignesMax = Mathf.Max(lignesMax, lignes);
                    Assert.LessOrEqual(lignes, 3, f.name + " : les quartiers tiennent en 3 lignes au plus");
                }
                Assert.GreaterOrEqual(lignesMax, 2, "anti-vacuité : la mesure VOIT un retour à la ligne (trois noms longs)");

                float course = contenu.rect.height - fenetre.rect.height;
                Assert.Greater(course, 0f, "anti-vacuité : le tableau dépasse la fenêtre");
                var pied = (RectTransform)contenu.Find("Pied");
                Assert.IsNotNull(pied);
                Assert.IsNotNull(fenetre.GetComponent<ScrollRect>(), "la grille défile");
                Assert.Less(DansLeCanvas(pied, cv).yMin, vue.yMin, "CONTRÔLE : sans défiler, le pied est hors de la fenêtre");
                contenu.anchoredPosition = new Vector2(0f, course);
                Canvas.ForceUpdateCanvases();
                Rect p = DansLeCanvas(pied, cv);
                Assert.GreaterOrEqual(p.yMin, vue.yMin - 0.5f, "au bout de la course, le pied est entier dans la fenêtre");
                Assert.LessOrEqual(p.yMax, vue.yMax + 0.5f);
            }
            finally { ShellChrome.PublierInsets(hautAvant, basAvant); }
        }
    }
}
