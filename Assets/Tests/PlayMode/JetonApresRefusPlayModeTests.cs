using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using MafiaCleanCity.Operational.Tests;   // AdresseDuBackPlayModeTests.Racines
using MafiaCleanCity.Tests;               // ProductionClickSupport
using MafiaCleanCity.Operational.Exceptions;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Shell.Tests
{
    /// <summary>Lot A de `2026-12-23-geste-visible.md` — LE JETON NE MENT PLUS. A-1 la vue (pure) ; A-2 le refus du plafond se PUBLIE, par ④ puis par ⑤ ; A-3 l'Accueil
    /// RELU publie le jeton ; A-4 (structure) un seul écrivain de `LastSessionOpen`. Hors réseau : seul le transport est remplacé.
    ///
    /// ⛔ `JetonDeStructure` est STATIQUE et les suites sont sérielles : oublié au SetUp ET au TearDown.</summary>
    [Category("DecisionCarte")]
    public class JetonApresRefusPlayModeTests
    {
        private const string AutreCle = "error.resource.state_conflict";
        private readonly List<GameObject> montes = new List<GameObject>();
        private AppShell shell;
        private HashSet<GameObject> racinesAvant;

        [SetUp]
        public void SetUp()
        {
            JetonDeStructure.OublierPourTest();
            racinesAvant = new HashSet<GameObject>(AdresseDuBackPlayModeTests.Racines());
            AdresseDuBack.PoserPourTest("http://127.0.0.1:9");   // port FERMÉ : aucun appel réseau n'aboutit
        }

        [TearDown]
        public void TearDown()
        {
            if (shell != null && shell.ShellCanvas != null) Object.DestroyImmediate(shell.ShellCanvas.gameObject);
            shell = null;
            foreach (GameObject g in montes) if (g != null) Object.DestroyImmediate(g);
            montes.Clear();
            if (racinesAvant != null)
                foreach (GameObject g in AdresseDuBackPlayModeTests.Racines().Where(g => g != null && !racinesAvant.Contains(g)).ToList())
                    Object.DestroyImmediate(g);
            racinesAvant = null;
            AdresseDuBack.Oublier();
            EtatPublieParLeShell.RendrePourTest();
            JetonDeStructure.OublierPourTest();
            MafiaCleanCity.I18n.I18nCatalog.Oublier();
            LogAssert.ignoreFailingMessages = false;
        }

        private static HlCardDto Carte() => new HlCardDto
        {
            card_id = "c-jeton", decision_type_key = "DAMAGED_BUILDING_REPAIR", impact_bucket = "major", urgency_bucket = "pressing", structural = false, target_count = 2,
        };

        private static StructuralBudgetDto BudgetLibre() => new StructuralBudgetDto { used = 0, cap_reached = false };

        private static string CorpsDeRefus(string cle) =>
            "{\"payload\":{\"error\":{\"code\":\"X\",\"message\":\"refus\",\"user_facing_i18n_key\":\"" + cle + "\"}}}";

        /// <summary>A-1. Rouge avant le lot à la lecture : la branche par défaut rendait `Jeton(budget, false)`, donc `Libre` sur un budget non atteint.</summary>
        [Test]
        public void A1_LeRefusDuPlafond_PrendLeJeton_UnAutreRefusNon()
        {
            ApresGesteHl.VueApres Vue(string cle) => ApresGesteHl.Vue(
                new ApresGesteHl.IssueDuGeste { Carte = Carte(), CleDeRefus = cle, PhraseDeRefus = "phrase servie" }, 2, 0, BudgetLibre());

            Assert.AreEqual(ApresGesteHl.EtatDuJeton.Pris, Vue(JetonDeStructure.CleRefusDuCap).Jeton, "le refus du plafond dit « est prise »");
            Assert.AreEqual(ApresGesteHl.EtatDuJeton.Libre, Vue(AutreCle).Jeton, "CONTRÔLE : même budget, autre refus ⇒ libre");
        }

        /// <summary>A-2, ④. Le refus passe par `RequestCommit` → `LeverLApres` : le test ne publie que l'état d'AVANT.</summary>
        [UnityTest]
        public IEnumerator A2_LeRefusDuPlafond_SePublie_ParLaCarteDeTete()
        {
            foreach (string cle in new[] { AutreCle, JetonDeStructure.CleRefusDuCap })
            {
                JetonDeStructure.Publier(0, false);
                HighestLeverageCardController tete = Monter<HighestLeverageCardController>("Tete_" + cle);
                tete.SetPayload("jeton-de-test", Carte(), BudgetLibre());
                tete.ClientPourTest.ReponsePourTest = _ => (409, CorpsDeRefus(cle));
                yield return tete.RequestCommit(HlCardClient.OptionAgir);
                Assert.AreEqual(1, tete.CommitRequestCount, "anti-vacuité : le geste est parti");
                Assert.AreEqual(cle == JetonDeStructure.CleRefusDuCap, JetonDeStructure.PlafondAtteint, "④ : " + cle);
                Assert.AreEqual(0, JetonDeStructure.Utilises, "le refus ne fabrique pas un compte");
            }
        }

        /// <summary>A-2, ⑤. Le refus passe par `Commit` : publié avant la fourche entre l'après-geste et la carte des rapports (qui ouvre les rapports, sans après-geste).</summary>
        [UnityTest]
        public IEnumerator A2_LeRefusDuPlafond_SePublie_ParLaDecisionDuJour()
        {
            foreach (string type in new[] { "DAMAGED_BUILDING_REPAIR", "AUTONOMY_REPORTS_PENDING" })
                foreach (string cle in new[] { AutreCle, JetonDeStructure.CleRefusDuCap })
                {
                    JetonDeStructure.Publier(0, false);
                    DecisionDetailScreenController ecran = Monter<DecisionDetailScreenController>("Detail_" + type + cle);
                    HlCardDto carte = Carte();
                    carte.decision_type_key = type;
                    ecran.Afficher(carte, BudgetLibre());
                    ecran.ClientPourTest.ReponsePourTest = _ => (409, CorpsDeRefus(cle));
                    yield return ecran.Commit(HlCardClient.OptionAgir);
                    Assert.AreEqual(1, ecran.CommitCount, "anti-vacuité : le geste est parti");
                    Assert.AreEqual(type != "AUTONOMY_REPORTS_PENDING", ecran.EnApres, "le refus servi : après-geste, sauf la carte des rapports — " + type);
                    Assert.AreEqual(cle == JetonDeStructure.CleRefusDuCap, JetonDeStructure.PlafondAtteint, "⑤ : " + type + " " + cle);
                    Assert.AreEqual(0, JetonDeStructure.Utilises, "le refus ne fabrique pas un compte");
                }
        }

        /// <summary>A-3. Rouge avant le lot à la lecture : `PanneauxDeLAccueilRouvert` affectait `LastSessionOpen` sans publier le jeton.</summary>
        [UnityTest]
        public IEnumerator A3_LAccueilRelu_PublieLeJeton_UneRelectureEnEchecNeChangeRien()
        {
            LogAssert.ignoreFailingMessages = true;
            var go = new GameObject("AppShell_A3"); montes.Add(go);
            shell = go.AddComponent<AppShell>();
            yield return AttendreLAccueil();
            typeof(AppShell).GetField("<Token>k__BackingField", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                .SetValue(shell, "jeton-de-test");
            var transport = new TransportTemoin
            {
                Reponse = new SessionOpenDto { session_id = "s", structural_budget = new StructuralBudgetDto { used = 1, cap_reached = true }, queue = new ExceptionCardDto[0] },
            };
            shell.TransportDeSessionPourTest = transport;
            JetonDeStructure.OublierPourTest();

            yield return RouvrirLAccueil(transport);
            Assert.IsTrue(shell.AccueilRelu, "précondition : la relecture a abouti");
            Assert.IsTrue(JetonDeStructure.PlafondAtteint, "l'ouverture relue publie le plafond");
            Assert.AreEqual(1, JetonDeStructure.Utilises);

            transport.Reponse = null;   // CONTRÔLE : relecture en échec ⇒ valeurs inchangées
            yield return RouvrirLAccueil(transport);
            Assert.IsFalse(shell.AccueilRelu, "précondition : cette relecture-ci a échoué");
            Assert.IsTrue(JetonDeStructure.PlafondAtteint);
            Assert.AreEqual(1, JetonDeStructure.Utilises);
        }

        /// <summary>A-4 (structure), commentaires ôtés : une seule affectation de `LastSessionOpen`, dans `RetenirOuverture`.</summary>
        [Test]
        public void A4_UnSeulEcrivainDeLastSessionOpen_RetenirOuverture()
        {
            Assert.AreEqual(2, Affectations("LastSessionOpen = a; x.LastSessionOpen=b; if (LastSessionOpen == c) { }").Count, "contrôle positif : deux affectations");
            Assert.AreEqual(0, Affectations(SansCommentaires("// LastSessionOpen = a\n/* LastSessionOpen = b */")).Count, "contrôle : les commentaires ne comptent pas");

            string source = SansCommentaires(File.ReadAllText(Path.Combine(Application.dataPath, "Scripts/Shell/AppShell.cs")));
            List<int> ecritures = Affectations(source);
            Assert.AreEqual(1, ecritures.Count, "une seule affectation `LastSessionOpen =` dans AppShell.cs");
            int debut = source.IndexOf("void RetenirOuverture(", StringComparison.Ordinal);
            Assert.GreaterOrEqual(debut, 0, "`RetenirOuverture` introuvable");
            int fin = source.IndexOf('{', debut), profondeur = 0;
            for (; fin < source.Length; fin++)
            {
                if (source[fin] == '{') profondeur++;
                else if (source[fin] == '}' && --profondeur == 0) break;
            }
            Assert.That(ecritures[0], Is.InRange(debut, fin), "l'affectation est dans le corps de `RetenirOuverture`");
        }

        private static string SansCommentaires(string s) => Regex.Replace(s, @"/\*.*?\*/|//[^\n]*", "", RegexOptions.Singleline);

        private static List<int> Affectations(string s) =>
            Regex.Matches(s, @"\bLastSessionOpen\s*=(?![=>])").Cast<Match>().Select(m => m.Index).ToList();

        private T Monter<T>(string nom) where T : Component
        {
            var canvas = new GameObject("canvas_" + nom, typeof(Canvas)); montes.Add(canvas);
            var go = new GameObject(nom, typeof(RectTransform));
            go.transform.SetParent(canvas.transform, false);
            return go.AddComponent<T>();
        }

        private IEnumerator RouvrirLAccueil(TransportTemoin transport)
        {
            if (shell.SurimpressionOuverte) Assert.AreEqual("surimpression", shell.Depiler());
            yield return null;
            int ouvertures = transport.Ouvertures;
            ProductionClickSupport.Click(shell.TabBarRoot.Find("Tab_Empire").GetComponent<UnityEngine.UI.Button>());
            float fin = Time.realtimeSinceStartup + 10f;
            while (Time.realtimeSinceStartup < fin && transport.Ouvertures == ouvertures) yield return null;
            Assert.AreEqual(ouvertures + 1, transport.Ouvertures, "anti-vacuité : l'Accueil rouvert a relu `session/open`");
            yield return AttendreLAccueil();
        }

        private IEnumerator AttendreLAccueil()
        {
            float t0 = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - t0 < 15f
                   && (shell.ContentSlot == null || shell.ContentSlot.GetComponentInChildren<ExceptionQueuePanelController>(false) == null))
                yield return null;
            yield return null;
            yield return null;
        }

        private sealed class TransportTemoin : ITransportDeSession
        {
            public int Ouvertures;
            public SessionOpenDto Reponse;   // null ⇒ la relecture échoue
            public IEnumerator Fermer(string jeton, Action<long, string> echec) { yield break; }
            public IEnumerator Ouvrir(string jeton, Action<SessionOpenDto> ok, Action<long, string> echec)
            {
                Ouvertures++;
                if (Reponse != null) ok(Reponse); else echec(500, "relecture refusée (test)");
                yield break;
            }
        }
    }
}
