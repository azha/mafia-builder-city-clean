using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using TMPro;
using MafiaCleanCity;
using MafiaCleanCity.CoreLoops.Compression;
using MafiaCleanCity.I18n;
using MafiaCleanCity.Operational;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Shell.Tests
{
    /// <summary>La source du menu, hors réseau : ce qu'elle sert, ce qu'elle retient, et le compte de ses appels.</summary>
    internal sealed class LecturesDuMenuPosees : ILecturesDuMenuPlus
    {
        public FlagReviewResponseDto UneRevue;
        public CarnetCourantDto UnePile;
        public EtatData UnEtat;
        public BoardData UnTableau;
        public bool Retenir, RetenirLeTableau, Echouer, Lever;
        public int Revues, Piles, Etats, Tableaux;
        /// <summary>Joué juste avant `ok`, DANS le pas de la coroutine qui répond : un démontage y précède la pose sans que `Destroy` soit
        /// passé. Une assertion qui lèverait ici serait avalée par la garde du menu : noter, affirmer après.</summary>
        public Action AvantDeRepondre;

        public static LecturesDuMenuPosees De(int signalements, int routines, string pile, int creneaux, string semaine,
            bool report = false, int decisions = 0) => new LecturesDuMenuPosees
        {
            UneRevue = new FlagReviewResponseDto
            {
                cards = Enumerable.Range(0, signalements).Select(i => new FlagCardDto()).ToArray(),
                routine_pending_count = routines,
            },
            UnePile = new CarnetCourantDto { state = pile, slots = Enumerable.Range(0, creneaux).Select(i => new CueSlotDto()).ToArray() },
            UnEtat = new EtatData { week_state = semaine, deferral_available = report },
            UnTableau = new BoardData { decisions_remaining = decisions },
        };

        public IEnumerator Revue(string jeton, Action<FlagReviewResponseDto> ok) { Revues++; return Repondre(ok, UneRevue, () => Retenir); }
        public IEnumerator Pile(string jeton, Action<CarnetCourantDto> ok) { Piles++; return Repondre(ok, UnePile, () => Retenir); }
        public IEnumerator Semaine(string jeton, Action<EtatData> ok) { Etats++; return Repondre(ok, UnEtat, () => Retenir); }
        public IEnumerator Tableau(string jeton, Action<BoardData> ok) { Tableaux++; return Repondre(ok, UnTableau, () => RetenirLeTableau); }

        private IEnumerator Repondre<T>(Action<T> ok, T valeur, Func<bool> retenue)
        {
            while (retenue()) yield return null;
            if (Lever) throw new InvalidOperationException("corps illisible (test)");
            if (Echouer) { Debug.LogWarning("500 (test)"); yield break; }
            AvantDeRepondre?.Invoke();
            ok(valeur);
        }
    }

    /// <summary>Le shell monté sans réseau (compte, session de jeu et horodatage doublés ; l'adresse du back est un port fermé).</summary>
    internal sealed class BancDuMenuPlus
    {
        private sealed class Stockage : IStockageDeCompte
        {
            private readonly Dictionary<string, string> d = new Dictionary<string, string>
            { { CompteDeLAppareil.CleNom, "Holm le Clou" }, { CompteDeLAppareil.CleSecret, "secret-stocke" } };
            public string Lire(string cle) => d.TryGetValue(cle, out string v) ? v : null;
            public void Ecrire(string cle, string valeur) => d[cle] = valeur;
        }

        private sealed class Auth : IAuthDuCompte
        {
            public IEnumerator SeConnecter(string id, string secret, Action<ReponseDAuth> fin)
            {
                fin(new ReponseDAuth { Http = 200, Jeton = "jeton-1", Refresh = "r-1", SessionId = "s-1", ExpiresInS = 900 });
                yield break;
            }
            public IEnumerator SInscrire(string nom, string secret, string cle, Action<ReponseDAuth> fin) { fin(new ReponseDAuth()); yield break; }
        }

        private sealed class Jeu : ITransportDeSession
        {
            public IEnumerator Fermer(string jeton, Action<long, string> echec) { yield break; }
            public IEnumerator Ouvrir(string jeton, Action<SessionOpenDto> ok, Action<long, string> echec)
            {
                ok(new SessionOpenDto
                {
                    session_id = "jeu", queue = new MafiaCleanCity.Operational.Exceptions.ExceptionCardDto[0],
                    JourDeFamille = 7, JourDeFamilleALOuverture = 7,
                });
                yield break;
            }
        }

        private sealed class Sortie : IHorodatageDeSortie
        {
            public DateTime? Lire() => null;
            public void Ecrire(DateTime utc) { }
            public void Effacer() { }
        }

        public readonly AppShell Shell;
        private readonly GameObject go;
        private readonly HashSet<GameObject> racines;
        private readonly string locale;
        private readonly float haut, bas;

        public BancDuMenuPlus()
        {
            LogAssert.ignoreFailingMessages = true;   // port fermé : le réseau du reste du shell est un bruit attendu
            racines = new HashSet<GameObject>(MafiaCleanCity.Operational.Tests.AdresseDuBackPlayModeTests.Racines());
            locale = I18nCatalog.LocaleVoulue;
            haut = ShellChrome.TopInsetPx; bas = ShellChrome.BottomInsetPx;
            I18nCatalog.Oublier();
            AdresseDuBack.PoserPourTest("http://127.0.0.1:9");
            go = new GameObject("AppShell_MenuPlus");
            Shell = go.AddComponent<AppShell>();
            Shell.RegimeAppareilPourTest = true;
            Shell.AuthDuComptePourTest = new Auth();
            Shell.StockageDuComptePourTest = new Stockage();
            Shell.HorodatageDeSortie = new Sortie();
            Shell.TransportDeSessionPourTest = new Jeu();
            Shell.CadenceDeLHorlogeS = 3600f;
            Shell.CadenceDuRenouvellementS = 3600f;
        }

        /// <summary>Le lancement est fini quand un locataire vit et que plus rien ne se monte.</summary>
        public IEnumerator Lancement()
        {
            float t0 = Time.realtimeSinceStartup;
            while ((Shell.Token == null || Shell.MountedTenantGameObject == null) && Time.realtimeSinceStartup - t0 < 20f) yield return null;
            Assert.IsNotNull(Shell.Token, "le lancement n'a pas posé de jeton");
            int vus = -1;
            while (vus != Shell.MontagesEffectues)
            {
                vus = Shell.MontagesEffectues;
                float t = Time.realtimeSinceStartup;
                while (Time.realtimeSinceStartup - t < 1f) yield return null;
            }
        }

        public Transform Ouvrir(ILecturesDuMenuPlus lectures)
        {
            Shell.LecturesDuMenuPlusPourTest = lectures;
            Shell.ActivateTab(AppShell.Tab.More);
            return Menu();
        }

        /// <summary>Le DERNIER menu du slot : un menu démonté y vit encore jusqu'à la fin de la frame.</summary>
        public Transform Menu()
        {
            Transform menu = null;
            foreach (Transform t in Shell.ContentSlot) if (t.name == "MenuPlus") menu = t;
            Assert.IsNotNull(menu, "le menu « Plus » n'est pas construit");
            return menu;
        }

        public List<Button> Entrees() =>
            Menu().GetComponentsInChildren<Button>(true).Where(b => b.name.StartsWith("MenuPlus_", StringComparison.Ordinal)).ToList();

        public Transform Entree(string id) => Entrees().Single(b => b.name == "MenuPlus_" + id).transform;

        public void Rendre()
        {
            if (Shell != null && Shell.ShellCanvas != null) Object.DestroyImmediate(Shell.ShellCanvas.gameObject);
            if (go != null) Object.DestroyImmediate(go);
            foreach (GameObject g in MafiaCleanCity.Operational.Tests.AdresseDuBackPlayModeTests.Racines()
                         .Where(g => g != null && !racines.Contains(g)).ToList())
                Object.DestroyImmediate(g);
            ClientHttp.Substitution = null;
            AdresseDuBack.Oublier();
            EtatPublieParLeShell.RendrePourTest();
            I18nCatalog.Oublier();
            I18nCatalog.LocaleVoulue = locale;
            ShellChrome.PublierInsets(haut, bas);
            LogAssert.ignoreFailingMessages = false;
        }

        /// <summary>La forme d'un 1080×1920 à la largeur de référence du shell ; à poser AVANT d'ouvrir le menu.</summary>
        public void En1080x1920()
        {
            Canvas canvas = Shell.ShellCanvas;
            canvas.GetComponent<CanvasScaler>().enabled = false;
            canvas.renderMode = RenderMode.WorldSpace;
            var cv = (RectTransform)canvas.transform;
            cv.localScale = Vector3.one;
            cv.sizeDelta = new Vector2(1280f, 1280f * 1920f / 1080f);
        }

        public static string Texte(Transform entree, string chemin)
        {
            Transform t = entree.Find(chemin);
            if (t == null) return null;
            TextMeshProUGUI tmp = t.GetComponent<TextMeshProUGUI>();
            tmp.ForceMeshUpdate();
            return tmp.GetParsedText();
        }

        public static string Sous(Transform entree) => Texte(entree, "SousLigne");
        public static string Chiffre(Transform entree) => Texte(entree, "Compteur/Chiffre");
        public static Color? Lisere(Transform entree) => entree.Find("Lisere")?.GetComponent<Image>().color;
    }

    // RÉP-P (O19, design 2026-12-23 §5) — ce que le menu « Plus » dit attendre un geste. La table P2 cas par cas, l'orchestration, puis
    // le shell monté hors réseau. La géométrie (P-4, P-5, P-8) vit dans `MenuPlusGeometriePlayModeTests`.
    [Category("MenuPlus")]
    public class MenuPlusAttentesPlayModeTests
    {
        private const string Revue = MenuPlusAttentes.IdRevue, Ordres = MenuPlusAttentes.IdOrdres, Semaine = MenuPlusAttentes.IdSemaine;
        private BancDuMenuPlus banc;

        [TearDown]
        public void Apres()
        {
            banc?.Rendre();
            banc = null;
            I18nCatalog.Oublier();
        }

        // ── la table §5 P2, pure (catalogue vide : les replis français) ─────────────────────────────────────────────────────

        private static void Attendu(MarqueDuMenuPlus m, string sous, int compteur, LisereDuMenu lisere)
        {
            Assert.IsNotNull(m, sous);
            Assert.AreEqual(sous, m.SousLigne);
            Assert.AreEqual(compteur, m.Compteur, sous);
            Assert.AreEqual(lisere, m.Lisere, sous);
        }

        [TestCase(3, 17, "3 signalements · 17 routines à confirmer", 3)]
        [TestCase(1, 1, "1 signalement · 1 routine à confirmer", 1)]
        [TestCase(3, 0, "3 signalements", 3)]
        [TestCase(0, 17, "17 routines à confirmer", 0)]
        [TestCase(0, 0, "rien à signaler", 0)]
        public void Table_LaRevue(int n, int m, string sous, int compteur)
        {
            I18nCatalog.Oublier();
            Attendu(MenuPlusAttentes.Revue(LecturesDuMenuPosees.De(n, m, "", 0, "none").UneRevue), sous, compteur, LisereDuMenu.Aucun);
        }

        [TestCase("pending", 5, "5 ordres à lancer", 5)]
        [TestCase("pending", 1, "1 ordre à lancer", 1)]
        [TestCase("pending", 0, "aucun ordre préparé", 0)]
        [TestCase("committed", 4, "lancés, en cours", 0)]
        [TestCase("executing", 4, "lancés, en cours", 0)]
        [TestCase("", 0, "aucun ordre préparé", 0)]
        [TestCase(null, 0, "aucun ordre préparé", 0)]
        public void Table_LesOrdres(string etat, int creneaux, string sous, int compteur)
        {
            I18nCatalog.Oublier();
            Attendu(MenuPlusAttentes.Ordres(LecturesDuMenuPosees.De(0, 0, etat, creneaux, "none").UnePile), sous, compteur, LisereDuMenu.Aucun);
        }

        [TestCase("none", false, -2, "aucune semaine", 0, LisereDuMenu.Aucun)]
        [TestCase("warning", true, -2, "la semaine s’annonce\u00A0: reporter, ou ouvrir", 0, LisereDuMenu.Or)]
        [TestCase("warning", false, -2, "la semaine s’annonce", 0, LisereDuMenu.Or)]
        [TestCase("active", false, 3, "semaine en cours\u00A0: 3 décisions restantes", 3, LisereDuMenu.Rouge)]
        [TestCase("active", false, 1, "semaine en cours\u00A0: 1 décision restante", 1, LisereDuMenu.Rouge)]
        [TestCase("active", false, 0, "la semaine est ouverte", 0, LisereDuMenu.Rouge)]
        [TestCase("active", false, -1, "la semaine est ouverte", 0, LisereDuMenu.Rouge)]
        [TestCase("active", false, -2, "la semaine est ouverte", 0, LisereDuMenu.Rouge)]   // -2 : tableau non lu
        public void Table_LaSemaine(string etat, bool report, int decisions, string sous, int compteur, LisereDuMenu lisere)
        {
            I18nCatalog.Oublier();
            BoardData tableau = null;
            if (decisions != -2) tableau = new BoardData { decisions_remaining = decisions };
            Attendu(MenuPlusAttentes.Semaine(new EtatData { week_state = etat, deferral_available = report }, tableau), sous, compteur, lisere);
        }

        [Test]
        public void Table_LectureEnEchec_OuHorsDomaine_NAffirmeRien()
        {
            Assert.IsNull(MenuPlusAttentes.Revue(null));
            Assert.IsNull(MenuPlusAttentes.Revue(new FlagReviewResponseDto()), "`cards` absent");
            Assert.IsNull(MenuPlusAttentes.Revue(new FlagReviewResponseDto { cards = new FlagCardDto[0], routine_pending_count = -1 }));
            Assert.IsNull(MenuPlusAttentes.Ordres(null));
            Assert.IsNull(MenuPlusAttentes.Ordres(new CarnetCourantDto { state = "abandoned", slots = new CueSlotDto[2] }));
            Assert.IsNull(MenuPlusAttentes.Ordres(new CarnetCourantDto { state = "pending" }), "`slots` absent");
            Assert.IsNull(MenuPlusAttentes.Semaine(null, null));
            foreach (string hors in new[] { null, "", "over" })
                Assert.IsNull(MenuPlusAttentes.Semaine(new EtatData { week_state = hors }, null), "week_state " + hors);
        }

        /// <summary>Par `JsonUtility` et les enveloppes des clients : un corps 200 sans `data` rend-il un objet vide ?</summary>
        [Test]
        public void Table_CorpsSansData_NAffirmeRien_LaPileVideSiOui()
        {
            I18nCatalog.Oublier();
            const string sansData = "{\"payload\":{}}";
            Assert.IsNull(MenuPlusAttentes.Ordres(JsonUtility.FromJson<CarnetCourantEnvelope>(sansData)?.payload?.data));
            Assert.IsNull(MenuPlusAttentes.Revue(JsonUtility.FromJson<FlagReviewEnvelope>(sansData)?.payload?.data));
            const string sansPile = "{\"payload\":{\"data\":{\"cue_stack_id\":null,\"state\":null,\"committed_at\":null,\"slots\":[]}}}";
            Attendu(MenuPlusAttentes.Ordres(JsonUtility.FromJson<CarnetCourantEnvelope>(sansPile)?.payload?.data),
                "aucun ordre préparé", 0, LisereDuMenu.Aucun);
        }

        [Test]
        public void Table_LaPlaque_SemaineEnCoursSurActiveSeulement()
        {
            I18nCatalog.Oublier();
            Assert.AreEqual("Le Bureau — semaine en cours", MenuPlusAttentes.TitreDeLaPlaque("active"));
            foreach (string autre in new[] { null, "", "none", "warning", "over" })
                Assert.AreEqual("Le Bureau — tout le reste", MenuPlusAttentes.TitreDeLaPlaque(autre));
        }

        // ── P-6 : le tableau ne part que sur `active`, une fois ─────────────────────────────────────────────────────────────

        private static void Derouler(IEnumerator racine)
        {
            var pile = new Stack<IEnumerator>(); pile.Push(racine);
            for (int pas = 0; pile.Count > 0; pas++)
            {
                Assert.Less(pas, 1000, "l'orchestrateur ne finit pas");
                if (!pile.Peek().MoveNext()) { pile.Pop(); continue; }
                if (pile.Peek().Current is IEnumerator imbriquee) pile.Push(imbriquee);
            }
        }

        [TestCase("none", 0)]
        [TestCase("warning", 0)]
        [TestCase("over", 0)]
        [TestCase("active", 1)]
        public void P6_LeTableauNePartQueSurUneSemaineActive(string semaine, int appels)
        {
            var lectures = LecturesDuMenuPosees.De(0, 0, "", 0, semaine, decisions: 2);
            var posees = new List<string>();
            Derouler(MenuPlusAttentes.Lire(lectures, "jeton", () => false, (id, m) => posees.Add(id), titre => { }));
            Assert.AreEqual(1, lectures.Etats, "contrôle : l'état a été lu");
            Assert.AreEqual(appels, lectures.Tableaux);
            CollectionAssert.AreEquivalent(new[] { Revue, Ordres, Semaine }, posees, "chaque rangée se pose une fois");
        }

        [Test]
        public void P6_UnMenuPerime_NeDemandePasLeTableau()
        {
            var lectures = LecturesDuMenuPosees.De(0, 0, "", 0, "active");
            Derouler(MenuPlusAttentes.Lire(lectures, "jeton", () => true, (id, m) => Assert.Fail("posé " + id), t => Assert.Fail("titré")));
            Assert.AreEqual(0, lectures.Tableaux);
        }

        // ── par le shell ────────────────────────────────────────────────────────────────────────────────────────────────────

        private IEnumerator Monter()
        {
            banc = new BancDuMenuPlus();
            yield return banc.Lancement();
        }

        private static IEnumerator Frames(int n = 3)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private void AucuneMarque(string quand)
        {
            foreach (Button b in banc.Entrees())
            {
                Assert.IsNull(b.transform.Find("SousLigne"), $"{quand} : sous-ligne sur {b.name}");
                Assert.IsNull(b.transform.Find("Compteur"), $"{quand} : compteur sur {b.name}");
                Assert.IsNull(b.transform.Find("Lisere"), $"{quand} : liseré sur {b.name}");
            }
        }

        /// <summary>Note au journal les messages que `retenu` désigne, le temps du `using`.</summary>
        private sealed class Ecoute : IDisposable
        {
            public readonly List<string> Notes = new List<string>();
            private readonly Func<LogType, bool> retenu;
            public Ecoute(Func<LogType, bool> retenu) { this.retenu = retenu; Application.logMessageReceived += Noter; }
            private void Noter(string message, string pile, LogType type) { if (retenu(type)) Notes.Add(message); }
            public void Dispose() => Application.logMessageReceived -= Noter;
        }

        [UnityTest]
        public IEnumerator P1_CompteursEtLiseres_ALArriveeDesLectures_PasAvant()
        {
            yield return Monter();
            var lectures = LecturesDuMenuPosees.De(3, 17, "pending", 5, "warning", report: true);
            lectures.Retenir = true;
            banc.Ouvrir(lectures);
            yield return Frames();
            Assert.AreEqual(21, banc.Entrees().Count, "les 21 rangées sont là sans attendre");
            AucuneMarque("avant l'arrivée (contrôle)");

            lectures.Retenir = false;
            yield return Frames();
            Assert.AreEqual("3 signalements · 17 routines à confirmer", BancDuMenuPlus.Sous(banc.Entree(Revue)));
            Assert.AreEqual("3", BancDuMenuPlus.Chiffre(banc.Entree(Revue)));
            Assert.AreEqual("5 ordres à lancer", BancDuMenuPlus.Sous(banc.Entree(Ordres)));
            Assert.AreEqual("5", BancDuMenuPlus.Chiffre(banc.Entree(Ordres)));
            Assert.AreEqual("la semaine s’annonce\u00A0: reporter, ou ouvrir", BancDuMenuPlus.Sous(banc.Entree(Semaine)));
            Assert.IsNull(banc.Entree(Semaine).Find("Compteur"));
            Assert.AreEqual((Color?)Teinte.Hex("#e8c87a", 1f).Resoudre(), BancDuMenuPlus.Lisere(banc.Entree(Semaine)));
            Transform semaine = banc.Entree(Semaine);   // le liseré est plein : devant le papier, il recouvrirait la rangée
            Assert.Less(semaine.Find("Ombre").GetSiblingIndex(), semaine.Find("Lisere").GetSiblingIndex());
            Assert.Less(semaine.Find("Lisere").GetSiblingIndex(), semaine.Find("Papier").GetSiblingIndex());
            Assert.IsNull(BancDuMenuPlus.Lisere(banc.Entree(Revue)));
            Assert.IsNull(banc.Entree("ce_que_vous_avez_confie").Find("SousLigne"));

            foreach (string id in new[] { Revue, Ordres, Semaine })
            {
                Transform e = banc.Entree(id);
                Assert.AreEqual("Libelle", e.GetComponentInChildren<TextMeshProUGUI>(true).name, "le nom reste le premier texte");
                foreach (Graphic g in e.GetComponentsInChildren<Graphic>(true))
                {
                    Assert.IsNotNull(g.GetComponent<CanvasRenderer>(), g.name);
                    Assert.IsTrue(g is MaskableGraphic, g.name);
                    Assert.AreEqual(g.name == "Papier", g.raycastTarget, $"{id}/{g.name} : seul le papier reçoit l'appui");
                }
                Assert.AreEqual(1, e.GetComponentsInChildren<Button>(true).Length, "aucun bouton neuf");
            }
        }

        [UnityTest]
        public IEnumerator P2_ToutAZero_TroisSousLignes_AucunZero()
        {
            yield return Monter();
            banc.Ouvrir(LecturesDuMenuPosees.De(0, 0, "", 0, "none"));
            yield return Frames();
            Assert.AreEqual(3, banc.Entrees().Count(b => b.transform.Find("SousLigne") != null));
            foreach (Button b in banc.Entrees())
            {
                Assert.IsNull(b.transform.Find("Compteur"), b.name);
                Assert.IsNull(b.transform.Find("Lisere"), b.name);
            }
            foreach (TextMeshProUGUI t in banc.Menu().GetComponentsInChildren<TextMeshProUGUI>(true))
                Assert.AreNotEqual("0", t.text.Trim(), t.name);
        }

        [UnityTest]
        public IEnumerator P3_LecturesEnEchec_OuIllisibles_RienDAffirme_AucuneErreur()
        {
            yield return Monter();
            foreach (bool illisible in new[] { false, true })
            {
                var lectures = LecturesDuMenuPosees.De(3, 17, "pending", 5, "warning");
                lectures.Echouer = !illisible;
                lectures.Lever = illisible;
                lectures.Retenir = true;
                banc.Ouvrir(lectures);
                yield return Frames();
                using (var ecoute = new Ecoute(t => t != LogType.Log && t != LogType.Warning))
                {
                    lectures.Retenir = false;
                    yield return Frames();
                    Assert.IsEmpty(ecoute.Notes, string.Join("\n", ecoute.Notes));
                }
                Assert.AreEqual(1, lectures.Revues, "contrôle : la source a été lue");
                AucuneMarque("lectures en échec");
                Assert.AreEqual(21, banc.Entrees().Count);
                Assert.IsTrue(banc.Entrees().All(b => b.interactable));
            }
        }

        [UnityTest]
        public IEnumerator SemaineActive_LaRangeeAttendLeTableau_PuisDitLesDecisions()
        {
            yield return Monter();
            var lectures = LecturesDuMenuPosees.De(0, 0, "", 0, "active", decisions: 3);
            lectures.RetenirLeTableau = true;
            Transform menu = banc.Ouvrir(lectures);
            yield return Frames();
            Assert.IsNotNull(banc.Entree(Revue).Find("SousLigne"), "les autres rangées n'attendent pas le tableau");
            Assert.IsNull(banc.Entree(Semaine).Find("SousLigne"), "pas de premier texte avant le tableau");
            TextMeshProUGUI plaque = menu.Find("MenuPlus_Contenu/MenuPlusBureau/MenuPlusPlaque/Texte").GetComponent<TextMeshProUGUI>();
            Assert.AreEqual("Le Bureau — semaine en cours", plaque.text);

            lectures.RetenirLeTableau = false;
            yield return Frames();
            Transform e = banc.Entree(Semaine);
            Assert.AreEqual("semaine en cours\u00A0: 3 décisions restantes", BancDuMenuPlus.Sous(e));
            StringAssert.Contains("\u00A0: <b><color=#93402c>3 décisions restantes</color></b>", e.Find("SousLigne").GetComponent<TextMeshProUGUI>().text);
            Assert.AreEqual("3", BancDuMenuPlus.Chiffre(e));
            Assert.AreEqual((Color?)Teinte.Hex("#e0402a", 1f).Resoudre(), BancDuMenuPlus.Lisere(e));
        }

        /// <summary>Retient `premieres`, puis joue `demonter` au moment où sa première réponse arrive. Rend ce qu'on a vu de l'ancien menu
        /// au troisième appel (même pas d'orchestration : `Destroy` n'est pas passé, la revue a déjà répondu).</summary>
        private IEnumerator DemonterPendantLaReponse(LecturesDuMenuPosees premieres, Action demonter)
        {
            premieres.Retenir = true;
            Transform ancienneRevue = null;
            banc.Ouvrir(premieres);
            ancienneRevue = banc.Entree(Revue);
            yield return Frames();
            int appels = 0;
            bool ancienVivant = false, marquePosee = true;
            premieres.AvantDeRepondre = () =>
            {
                appels++;
                if (appels == 1) demonter();
                if (appels != 3) return;
                ancienVivant = ancienneRevue != null;
                marquePosee = ancienVivant && ancienneRevue.Find("SousLigne") != null;
            };
            using (var ecoute = new Ecoute(t => t == LogType.Exception))
            {
                premieres.Retenir = false;
                yield return Frames();
                Assert.IsEmpty(ecoute.Notes, string.Join("\n", ecoute.Notes));
            }
            Assert.AreEqual(3, appels, "contrôle : les trois lectures ont répondu");
            Assert.IsTrue(ancienVivant, "contrôle : la réponse est arrivée avant la destruction de l'ancien menu");
            Assert.IsFalse(marquePosee, "une réponse s'est posée sur un menu démonté");
            Assert.IsTrue(ancienneRevue == null, "contrôle : l'ancien menu est détruit ensuite");
        }

        [UnityTest]
        public IEnumerator P7_ChangerDOnglet_PuisLaisserArriver_RienNeSePose()
        {
            yield return Monter();
            var lectures = LecturesDuMenuPosees.De(3, 0, "pending", 5, "active", decisions: 2);
            yield return DemonterPendantLaReponse(lectures, () => banc.Shell.ActivateTab(AppShell.Tab.Empire));
            Assert.AreEqual(0, lectures.Tableaux, "rien d'autre ne part pour un menu démonté");
        }

        [UnityTest]
        public IEnumerator P7_MenuRemontePendantLaReponse_LeSecondNAfficheQueLesSiennes()
        {
            yield return Monter();
            var premieres = LecturesDuMenuPosees.De(9, 0, "pending", 9, "warning");
            var secondes = LecturesDuMenuPosees.De(2, 0, "committed", 1, "none");
            secondes.Retenir = true;
            yield return DemonterPendantLaReponse(premieres, () => banc.Ouvrir(secondes));
            AucuneMarque("les réponses du premier menu");

            secondes.Retenir = false;
            yield return Frames();
            Assert.AreEqual("2 signalements", BancDuMenuPlus.Sous(banc.Entree(Revue)));
            Assert.AreEqual("lancés, en cours", BancDuMenuPlus.Sous(banc.Entree(Ordres)));
            Assert.AreEqual("aucune semaine", BancDuMenuPlus.Sous(banc.Entree(Semaine)));
            Assert.AreEqual(1, banc.Entree(Revue).Cast<Transform>().Count(t => t.name == "SousLigne"));
        }

        [UnityTest]
        public IEnumerator P7_SessionJetee_SansDemontage_LaReponseEstJetee()
        {
            yield return Monter();
            var lectures = LecturesDuMenuPosees.De(3, 0, "pending", 5, "warning");
            lectures.Retenir = true;
            banc.Ouvrir(lectures);
            banc.Shell.SessionRenouvelablePourTest.JeterTout();   // l'époque change, le menu reste
            lectures.Retenir = false;
            yield return Frames();
            AucuneMarque("époque changée");
        }
    }
}
