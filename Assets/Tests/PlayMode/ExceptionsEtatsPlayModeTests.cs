using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using MafiaCleanCity.I18n;
using MafiaCleanCity.Operational.Exceptions;
using MafiaCleanCity.Shell;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Operational.Tests
{
    // ⑨-6 — les états de la file. Gardes de STRUCTURE et de SOURCE :
    //   R15     personne (cadre 16) : la plaque du soir « Ce soir, au Verge d’Or » / « Personne ne fait la queue » (63 v2) et trois
    //           tabourets vides REMPLACENT la ligne, la file, la bulle et le tampon ; des cartes ⇒ l'inverse
    //   R15bis  la phrase servie (`exceptions.file.ambiance`, branche `=0` du pluriel ICU) l'emporte sur le repli
    //   R15ter  UN seul code pour la plaque : ⑨ et ⑯ portent le même arbre (Verre, Bord, FiletInterieur), masqué, en pile
    //   R15quater  TD-1958, lecture ratée après une file (port local mort) : la plaque dit « Le comptoir n'a pas répondu. », plus rien
    //           de la file n'est actif ; un 2e chargement finit ; la file revenue retire l'erreur
    //   R15quinquies  premier chargement raté, puis le roster revient : l'erreur reste, jamais « Personne ne fait la queue »
    //   R15sexies  rechargement raté après une résolution : le bloc de l'après reste
    // Rangée sous EcranFile : les comptes d'EcranExceptions et d'EcranRevue ne bougent pas.
    [Category("EcranFile")]
    public class ExceptionsEtatsPlayModeTests
    {
        private GameObject hostGo, revueGo;
        private ExceptionQueueController ecran;

        // un catalogue laissé par une fixture voisine servirait le mot en apostrophe typographique : on part des replis
        [SetUp]
        public void SetUp() => I18nCatalog.Oublier();

        [TearDown]
        public void TearDown()
        {
            I18nCatalog.Oublier();
            PhaseDeSession.Oublier();
            // l'écran se monte sous le Canvas (`BuildLayout`), pas sous `hostGo` : sa racine part à la main
            if (ecran != null && ecran.Decor != null) Object.DestroyImmediate(ecran.Decor.transform.parent.gameObject);
            foreach (GameObject g in new[] { hostGo, revueGo })
                if (g != null) Object.DestroyImmediate(g);
            ecran = null; hostGo = null; revueGo = null;
        }

        private static ExceptionCardDto Carte(string id) => new ExceptionCardDto
        {
            exception_id = id, lieutenant_id = "lt-kane", lieutenant = new ExceptionLieutenantDto { id = "lt-kane", name = "Lt. Kane" },
            severity_band = "SEVERE", priority_band = "critical", confidence_band = "likely",
            candidate_actions = new CandidateActionDto[0], suggested_action = new CandidateActionDto(),
        };

        private void NouvelEcran(params ExceptionCardDto[] cartes)
        {
            hostGo = new GameObject("ExceptionQueue", typeof(RectTransform));
            ecran = hostGo.AddComponent<ExceptionQueueController>();
            ecran.RendrePourTest(cartes);
        }

        private static string[] Enfants(Transform t)
        {
            var n = new string[t.childCount];
            for (int i = 0; i < t.childCount; i++) n[i] = t.GetChild(i).name;
            return n;
        }

        [Test]
        public void R15_Personne_LaPlaqueDuSoirEtLesTabouretsRemplacentLaFile()
        {
            // classe « moment en dur » (1b3fdbe1, table 77) : le surtitre suit day_phase SERVI — au soir, « Ce soir » ; non servie, sans moment
            PhaseDeSession.Publier("DUSK");
            NouvelEcran();
            Assert.IsTrue(ecran.PlaqueDuSoir.activeSelf, "la plaque du soir (cadre 16)");
            Assert.AreEqual("Ce soir, au Verge d\u2019Or", ecran.PlaqueDuSoirSurtitre);
            Assert.AreEqual("Personne ne fait la queue", ecran.PlaqueDuSoirTitre,
                "table 63 v2 (26/09) : « la routine tient » était faux pour un joueur sans routine ; jamais « le comptoir est vide »");
            Assert.IsTrue(ecran.TabouretsVides.activeSelf);
            Assert.AreEqual(3, ecran.TabouretsVides.transform.childCount, "trois tabourets");
            Assert.IsNotNull(ecran.TabouretsVides.transform.GetChild(0).Find("Siege"));
            Assert.IsNotNull(ecran.TabouretsVides.transform.GetChild(0).Find("Pied"));
            Assert.AreEqual(0.85f, ecran.TabouretsVides.GetComponent<CanvasGroup>().alpha, 1e-4f, "`.tabourets.vides .tabouret{opacity:.85}`");
            Assert.IsFalse(ecran.LigneSoir.activeSelf, "le cadre 16 n'a pas de ligne du soir : la phrase est dans la plaque");
            Assert.IsFalse(ecran.FilePourTest.activeSelf);
            Assert.IsFalse(ecran.ParlePourTest.activeSelf);
            Assert.IsFalse(ecran.TamponPourTest.activeSelf);
            Assert.Less(ecran.TabouretsVides.transform.GetSiblingIndex(), ecran.PlaqueDuSoir.transform.GetSiblingIndex(),
                "les tabourets au-dessus de la plaque");

            ecran.RendrePourTest(new[] { Carte("a"), Carte("b") });
            Assert.IsFalse(ecran.PlaqueDuSoir.activeSelf);
            Assert.IsFalse(ecran.TabouretsVides.activeSelf);
            Assert.IsTrue(ecran.LigneSoir.activeSelf);
            Assert.IsTrue(ecran.FilePourTest.activeSelf);
            Assert.IsTrue(ecran.TamponPourTest.activeSelf);
        }

        [Test]
        public void R15bis_LaPhraseServie_BrancheZeroDuPluriel()
        {
            I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string>
            {
                { "exceptions.file.ambiance",
                  "{count, plural, =0 {Personne au zinc — la routine tient} one {Un seul attend} other {# attendent}}" },
            });
            Assert.AreEqual("Personne au zinc — la routine tient", ExceptionQueueController.AmbianceVide());
            I18nCatalog.Oublier();
            Assert.AreEqual("Personne ne fait la queue", ExceptionQueueController.AmbianceVide(), "le repli (table 63 v2, branche =0)");
        }

        [Test]
        public void R15ter_UnSeulCodePourLaPlaque_NeufEtSeize()
        {
            NouvelEcran();
            revueGo = new GameObject("DailyReviewScreen", typeof(RectTransform));
            var revue = revueGo.AddComponent<DailyReviewScreenController>();
            revue.AppliquerRevue(new FlagReviewResponseDto { cards = new FlagCardDto[0], routine_pending_count = 0 });
            Assert.IsTrue(revue.PlaqueDuMatinPresente);
            Transform matin = revue.PlaqueDuMatinTitre.transform.parent;
            Transform soir = ecran.PlaqueDuSoir.transform;

            CollectionAssert.AreEqual(Enfants(matin), Enfants(soir), "même arbre : Verre, Bord, FiletInterieur, Surtitre, Titre");
            foreach (Transform p in new[] { matin, soir })
            {
                Assert.IsNotNull(p.GetComponent<Mask>(), $"{p.name} : le verre est masqué (coins arrondis)");
                Assert.IsFalse(p.GetComponent<Mask>().showMaskGraphic);
                Assert.IsNotNull(p.GetComponent<VerticalLayoutGroup>(), $"{p.name} : surtitre puis titre, en pile");
                Assert.IsTrue(p.Find("Verre").GetComponent<LayoutElement>().ignoreLayout);
            }
        }

        private const string PortMort = "http://127.0.0.1:9";
        private const string MotDErreur = "Le comptoir n'a pas répondu.";

        private static void AttendreLEchecDeLecture() =>
            LogAssert.Expect(LogType.Error, new Regex(@"^\[ExceptionQueue\] load failed:"));

        /// <summary>Mène un geste de l'écran jusqu'au bout, en temps borné : un verrou jamais rendu échoue ici au lieu de pendre.</summary>
        private IEnumerator EnTempsBorne(IEnumerator geste)
        {
            bool fini = false;
            ecran.StartCoroutine(Suivre(geste, () => fini = true));
            float echeance = Time.realtimeSinceStartup + 20f;
            while (!fini && Time.realtimeSinceStartup < echeance) yield return null;
            Assert.IsTrue(fini, "le geste n'a pas fini : un chargement attend un verrou jamais rendu");
        }

        private static IEnumerator Suivre(IEnumerator geste, System.Action fin)
        {
            yield return geste;
            fin();
        }

        private void LErreurEstAffichee()
        {
            Canvas.ForceUpdateCanvases();
            Transform titre = ecran.PlaqueDuSoir.transform.Find("Titre");
            Assert.AreEqual(MotDErreur, ecran.PlaqueDuSoirTitre);
            Assert.IsTrue(titre.gameObject.activeInHierarchy, "le texte d'erreur est actif");
            Assert.IsTrue(titre.IsChildOf(ecran.Decor.transform.parent), "sous la racine de l'écran");
            Rect r = ((RectTransform)titre).rect;
            Assert.Greater(r.width, 0f);
            Assert.Greater(r.height, 0f);
            CollectionAssert.Contains(ecran.RenderedTexts, MotDErreur);

            Assert.IsFalse(ecran.PlaqueDuSoir.transform.Find("Surtitre").gameObject.activeSelf);
            Assert.IsFalse(ecran.TabouretsVides.activeInHierarchy, "les tabourets diraient « personne n'attend »");
            Assert.IsFalse(ecran.LigneSoir.activeInHierarchy);
            Assert.IsFalse(ecran.FilePourTest.activeInHierarchy);
            Assert.IsFalse(ecran.ParlePourTest.activeInHierarchy);
            Assert.IsFalse(ecran.TamponPourTest.activeInHierarchy);
            Assert.IsFalse(ecran.PlaqueDuSoir.transform.parent.Find("LienEscalades").gameObject.activeInHierarchy);
            foreach (Button b in ecran.AttendantsPourTest())
                Assert.IsFalse(b.gameObject.activeInHierarchy, "aucun attendant pressable");
        }

        [UnityTest]
        public IEnumerator R15quater_LectureRatee_LaPlaqueLeDit_EtLaFileRevientEnsuite()
        {
            NouvelEcran(Carte("a"), Carte("b"));
            ecran.ClientPourTest.BaseUrl = PortMort;

            AttendreLEchecDeLecture();
            yield return EnTempsBorne(ecran.LoadQueue());
            yield return null;
            LErreurEstAffichee();

            AttendreLEchecDeLecture();
            yield return EnTempsBorne(ecran.LoadQueue());
            LErreurEstAffichee();

            // par `LoadQueue`, comme le joueur : `RendrePourTest` lèverait l'erreur de lui-même et ne prouverait rien du rechargement
            ecran.ClientPourTest.SubstitutFilePourTest = () => new[] { Carte("c") };
            yield return EnTempsBorne(ecran.LoadQueue());
            Assert.IsTrue(ecran.QueueLoaded);
            Assert.IsFalse(ecran.PlaqueDuSoir.activeSelf, "l'erreur est retirée");
            CollectionAssert.DoesNotContain(ecran.RenderedTexts, MotDErreur);
            Assert.IsTrue(ecran.LigneSoir.activeSelf);
            Assert.IsTrue(ecran.FilePourTest.activeSelf);
            Assert.IsTrue(ecran.ParlePourTest.activeSelf);
            Assert.IsTrue(ecran.TamponPourTest.activeSelf);
            Assert.IsTrue(ecran.PlaqueDuSoir.transform.parent.Find("LienEscalades").gameObject.activeSelf);
            Assert.IsTrue(ecran.PlaqueDuSoir.transform.Find("Surtitre").gameObject.activeSelf, "le surtitre est rendu à la plaque");
        }

        [UnityTest]
        public IEnumerator R15quinquies_PremierChargementRate_LeRosterNePeintPasLEtatVide()
        {
            hostGo = new GameObject("ExceptionQueue", typeof(RectTransform));
            ecran = hostGo.AddComponent<ExceptionQueueController>();
            ecran.enabled = false;   // ni `Start` ni `Boot` : rien n'a été rendu avant l'échec
            ecran.ClientPourTest.BaseUrl = PortMort;

            AttendreLEchecDeLecture();
            yield return EnTempsBorne(ecran.LoadQueue());
            yield return null;
            LErreurEstAffichee();

            ecran.PoserRosterPourTest(new[] { new MafiaCleanCity.Operational.Lieutenant.RosterRow { lieutenant_id = "lt-kane", name = "Lt. Kane", archetype = "COOK" } });
            LErreurEstAffichee();
            CollectionAssert.DoesNotContain(ecran.RenderedTexts, ExceptionQueueController.AmbianceVide());
        }

        [UnityTest]
        public IEnumerator R15sexies_RechargementRateApresUneResolution_LeBlocDeLApresReste()
        {
            ExceptionCardDto carte = Carte("a");
            carte.suggested_action = new CandidateActionDto { id = "repair", label = "Repair", method = "REPAIR" };
            NouvelEcran(carte);
            ecran.ClientPourTest.BaseUrl = PortMort;
            ecran.ClientPourTest.SubstitutResolvePourTest = _ => new ResolveResponse { resolved = true, outcome = "REPAIRING" };

            AttendreLEchecDeLecture();
            yield return EnTempsBorne(ecran.ResoudreLaSuggestion());
            yield return null;
            LErreurEstAffichee();
            Assert.IsTrue(ecran.ApresBloc.activeInHierarchy, "la décision du joueur est passée");
            Assert.AreEqual("EN RÉPARATION", ecran.ApresCachet);
        }
    }
}
