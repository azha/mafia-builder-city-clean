using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using MafiaCleanCity.Operational.Exceptions;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Operational.Tests
{
    // ⑩-1b — D09 (décision de l'orchestrateur, 23/09) : « aucune route joueur ne doit devenir inatteignable ». Gardes de
    // PARCOURS, comptées sur les requêtes ÉMISES par la couture de résolution (aucune requête réseau) :
    //   R19     la carte de chaleur (corps réel : acknowledge / escalate ESCALATE / lay_low) : ses TROIS issues servies
    //           partent, avec leur `method` servi — `lay_low` par le talon déplié ; pas de carte « Escalader » en double
    //   R19bis  une carte SANS issue ESCALATE (le raid démo : fix_quiet / pay_off / lay_low) : ses trois issues partent, ET la
    //           carte « Escalader » du talon envoie ESCALATE avec l'id suggéré
    //   R19ter  plus de bouton « Escalate » ; « Retour » hors shell seulement
    //   R19quater  A-4-1 : carte SANS suggestion servie (corps brut) ⇒ pas de carte « Suggéré », ESCALATE avec « escalate »
    [Category("EcranFile")]
    public class ExceptionsMainAtteignablePlayModeTests
    {
        private readonly List<GameObject> montes = new List<GameObject>();

        [TearDown]
        public void TearDown()
        {
            MafiaCleanCity.I18n.I18nCatalog.Oublier();
            foreach (GameObject g in montes) if (g != null) Object.DestroyImmediate(g);
            montes.Clear();
        }

        private static CandidateActionDto A(string id, string method) => new CandidateActionDto { id = id, label = id, method = method };

        private static ExceptionCardDto Chaleur() => new ExceptionCardDto
        {
            exception_id = "heat", lieutenant_id = "", lieutenant = new ExceptionLieutenantDto(),
            event_descriptor = "Citywide heat is high — your operations are under pressure.",
            severity_band = "SEVERE", priority_band = "urgent", confidence_band = "confident",
            candidate_actions = new[] { A("acknowledge", "ONE_TIME"), A("escalate", "ESCALATE"), A("lay_low", "LAY_LOW") },
            suggested_action = A("acknowledge", "ONE_TIME"),
        };

        private static ExceptionCardDto Raid() => new ExceptionCardDto
        {
            exception_id = "raid", lieutenant_id = "lt-kane", lieutenant = new ExceptionLieutenantDto { id = "lt-kane", name = "Lt. Kane" },
            event_descriptor = "exc_demo_raid_style",
            severity_band = "SEVERE", priority_band = "critical", confidence_band = "likely",
            candidate_actions = new[] { A("fix_quiet", "ONE_TIME"), A("pay_off", "ONE_TIME"), A("lay_low", "LAY_LOW") },
            suggested_action = A("fix_quiet", "ONE_TIME"),
        };

        private ExceptionDetailController Main(ExceptionCardDto carte, Transform montage = null)
        {
            var go = new GameObject("Nav_ExceptionDetail");
            montes.Add(go);
            var d = go.AddComponent<ExceptionDetailController>();
            if (montage != null) d.SetMountParent(montage);   // AVANT `Init` : `BuildLayout` le lit
            d.Init(carte, "t", null, onBack: () => { });
            return d;
        }

        private static ExceptionDetailController.CarteTouchable Trouver(ExceptionDetailController d, string id, bool escalade)
        {
            foreach (var c in d.CartesPourTest)
                if (c.Escalade == escalade && c.Action != null && c.Action.id == id) return c;
            return null;
        }

        /// <summary>Choisir une carte (en dépliant le talon s'il le faut), taper le tampon, et rendre la requête ÉMISE.</summary>
        private IEnumerator Envoyer(ExceptionCardDto carte, string id, bool escalade, List<ResolveRequest> emises)
        {
            ExceptionDetailController d = Main(carte);
            d.ClientPourTest.SubstitutResolvePourTest = r =>
            {
                emises.Add(JsonUtility.FromJson<ResolveRequest>(r.Corps));
                return new ResolveResponse { resolved = true, outcome = "RESOLVED" };
            };
            var cible = Trouver(d, id, escalade);
            if (cible == null && d.TalonPourTest != null)
            {
                d.TalonPourTest.onClick.Invoke();
                cible = Trouver(d, id, escalade);
            }
            Assert.IsNotNull(cible, $"« {id} »{(escalade ? " (Escalader)" : "")} doit être une carte touchable de la main");
            cible.Bouton.onClick.Invoke();
            Assert.AreEqual(escalade ? "ESCALADER" : id, d.SelectionId, "le tampon dit le choix");
            Assert.IsNotNull(d.TamponAppuiPourTest, "le tampon résout à l'appui long (⑩-1e)");
            d.TamponAppuiPourTest.SimulateCompletedLongPress();
            for (int i = 0; i < 3; i++) yield return null;
        }

        private static string[] Paires(List<ResolveRequest> emises)
        {
            var l = new List<string>();
            foreach (ResolveRequest r in emises) l.Add(r.method + ":" + r.chosen_action_id);
            l.Sort(System.StringComparer.Ordinal);
            return l.ToArray();
        }

        private static int Lignes(ExceptionDetailController.CarteTouchable carte, string texte) =>
            carte.Bouton.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true).Count(t => t.text == texte);

        // Le back sert `"cost_cents":null` sur les issues gratuites : le corps passe par l'enveloppe réelle du client.
        [Test]
        public void L3b_CostCents_NullAbsentZeroEtMontant_LusDuCorps()
        {
            const string corps = "{\"payload\":{\"data\":{\"exceptions\":[{\"exception_id\":\"e-1\",\"candidate_actions\":["
                + "{\"id\":\"a\",\"cost_cents\":null},{\"id\":\"b\"},{\"id\":\"c\",\"cost_cents\":0},{\"id\":\"d\",\"cost_cents\":30000}],"
                + "\"suggested_action\":{\"id\":\"a\",\"cost_cents\":null}}]}}}";
            ExceptionCardDto carte = UnityEngine.JsonUtility.FromJson<ExceptionQueueEnvelope>(corps).payload.data.exceptions.Single();
            CollectionAssert.AreEqual(new[] { 0, 0, 0, 30000 }, carte.candidate_actions.Select(x => x.cost_cents).ToArray());
            Assert.AreEqual(0, carte.suggested_action.cost_cents);
        }

        // L3 « En commander » + la ligne de coût de L2-b : le montant servi est lu AVANT l'appui ; le 200 d'une issue payante fait relire
        // la barre du haut, celui d'une issue gratuite non.
        [UnityTest]
        public IEnumerator L3_LeCoutEstDitAvant_EtSeuleLIssuePayanteFaitRelire()
        {
            var commander = new CandidateActionDto { id = "order_precursor", label = "Order more", method = "ORDER_PRECURSOR", cost_cents = 30000 };
            var noter = new CandidateActionDto { id = "acknowledge", label = "Note", method = "ONE_TIME" };
            var carte = new ExceptionCardDto
            {
                exception_id = "e-1", candidate_actions = new[] { noter, commander }, suggested_action = noter,
                confidence_band = "likely", priority_band = "watching",
            };
            string attendu = ExceptionDetailController.PhraseDuCout(30000);
            Assert.AreEqual("Coût : 300" + MafiaCleanCity.Shell.Argent.EspaceFine + "€", attendu);
            Assert.AreEqual("Coût : 300,50" + MafiaCleanCity.Shell.Argent.EspaceFine + "€", ExceptionDetailController.PhraseDuCout(30050), "un coût non rond, au centime");

            int relectures = 0;
            System.Action avant = MafiaCleanCity.Shell.RelectureDuPortefeuille.Abonne;
            MafiaCleanCity.Shell.RelectureDuPortefeuille.Abonne = () => relectures++;
            try
            {
                foreach (var (id, relu) in new[] { ("acknowledge", 0), ("order_precursor", 1) })
                {
                    ExceptionDetailController d = Main(carte);
                    yield return null;
                    if (Trouver(d, "order_precursor", false) == null && d.TalonPourTest != null) { d.TalonPourTest.onClick.Invoke(); yield return null; }
                    Assert.IsNotNull(Trouver(d, "order_precursor", false), "l'issue payante est une carte de la main");
                    // sous la carte VIVANTE (un re-rendu détruit l'ancienne en fin de trame) : une ligne sur l'issue payante, aucune sur la gratuite
                    Assert.AreEqual(1, Lignes(Trouver(d, "order_precursor", false), attendu), "l'issue payante dit son coût");
                    // la carte est de hauteur FIXE et sa face est un Mask : la ligne doit tomber DANS la face, sinon elle est rognée
                    Canvas.ForceUpdateCanvases();
                    var ligne = (RectTransform)Trouver(d, "order_precursor", false).Bouton.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true)
                        .Single(x => x.name == "Cout").transform;
                    var face = (RectTransform)ligne.parent;
                    var coins = new Vector3[4];
                    ligne.GetWorldCorners(coins);
                    Assert.Greater(ligne.rect.height, 0f, "la ligne a une hauteur");
                    foreach (Vector3 p in coins)
                    {
                        Vector3 l = face.InverseTransformPoint(p);
                        Assert.GreaterOrEqual(l.y, face.rect.yMin - 0.5f, "la ligne de coût n'est pas rognée en bas");
                        Assert.LessOrEqual(l.y, face.rect.yMax + 0.5f, "ni en haut");
                    }
                    Transform libre = Trouver(d, "acknowledge", true) != null ? Trouver(d, "acknowledge", true).Bouton.transform
                                                                             : Trouver(d, "acknowledge", false).Bouton.transform;
                    Assert.IsFalse(libre.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true).Any(t => t.name == "Cout"), "l'issue gratuite n'a pas de ligne");
                    d.ClientPourTest.SubstitutResolvePourTest = r => new ResolveResponse { resolved = true, outcome = "ORDER_PLACED" };
                    yield return d.ResolveWith(id == "acknowledge" ? noter : commander);
                    yield return null;
                    Assert.AreEqual(relu, relectures, id);
                }
            }
            finally { MafiaCleanCity.Shell.RelectureDuPortefeuille.Abonne = avant; }

            // HORS SHELL : personne n'est abonné, l'issue payante se résout sans exception
            MafiaCleanCity.Shell.RelectureDuPortefeuille.Abonne = null;
            try
            {
                ExceptionDetailController seul = Main(carte);
                yield return null;
                seul.ClientPourTest.SubstitutResolvePourTest = r => new ResolveResponse { resolved = true, outcome = "ORDER_PLACED" };
                yield return seul.ResolveWith(commander);
                Assert.AreEqual("ORDER_PLACED", seul.LastOutcome);
            }
            finally { MafiaCleanCity.Shell.RelectureDuPortefeuille.Abonne = avant; }
        }

        [UnityTest]
        public IEnumerator R19_LaCarteDeChaleur_SesTroisIssuesPartent()
        {
            var emises = new List<ResolveRequest>();
            foreach (CandidateActionDto a in Chaleur().candidate_actions)
                yield return Envoyer(Chaleur(), a.id, false, emises);
            CollectionAssert.AreEqual(new[] { "ESCALATE:escalate", "LAY_LOW:lay_low", "ONE_TIME:acknowledge" }, Paires(emises),
                "chaque issue servie part, avec son `method` servi (D4)");

            ExceptionDetailController d = Main(Chaleur());
            Assert.IsNotNull(d.TalonPourTest, "`lay_low` est au talon");
            d.TalonPourTest.onClick.Invoke();
            Assert.IsTrue(d.TalonDeplie);
            foreach (var c in d.CartesPourTest)
                Assert.IsFalse(c.Escalade, "l'escalade est SERVIE : pas de carte « Escalader » en double");
        }

        [UnityTest]
        public IEnumerator R19bis_SansIssueEscalate_LaCarteEscaladerDuTalon()
        {
            var emises = new List<ResolveRequest>();
            foreach (CandidateActionDto a in Raid().candidate_actions)
                yield return Envoyer(Raid(), a.id, false, emises);
            yield return Envoyer(Raid(), "fix_quiet", true, emises);
            CollectionAssert.AreEqual(
                new[] { "ESCALATE:fix_quiet", "LAY_LOW:lay_low", "ONE_TIME:fix_quiet", "ONE_TIME:pay_off" }, Paires(emises),
                "les trois issues servies, plus ESCALATE avec l'id suggéré (comme l'ancien bouton)");
        }

        [Test]
        public void R19ter_PlusDeBoutonEscalate_RetourHorsShellSeulement()
        {
            ExceptionDetailController seul = Main(Raid());
            Transform feuille = seul.FeuillePourTest.transform;
            Assert.IsNull(Chercher(feuille, "Btn_escalate"), "D09 : l'escalade est une carte, plus un bouton");
            Assert.IsNotNull(Chercher(feuille, "Btn_back"), "hors shell, « Retour » reste : sinon la main n'a pas de sortie");

            var slot = new GameObject("SlotShell", typeof(RectTransform));
            montes.Add(slot);
            ExceptionDetailController sousShell = Main(Raid(), slot.transform);
            Assert.IsNull(Chercher(sousShell.FeuillePourTest.transform, "Btn_back"), "sous shell, le retour est le geste du shell");
            Assert.IsNull(Chercher(sousShell.FeuillePourTest.transform, "Btn_escalate"));
        }

        // A-4-1 — la carte « le lieutenant demande votre avis » : la route sert `"suggested_action":null` et `"candidate_actions":[]`
        // (`{}` est la forme en base, gardée aussi). Le corps BRUT passe par l'enveloppe du client ; seul l'`id` décide.
        private static ExceptionCardDto CarteServie(string candidates, string suggestion) =>
            JsonUtility.FromJson<ExceptionQueueEnvelope>("{\"payload\":{\"data\":{\"exceptions\":[{\"exception_id\":\"avis\","
                + "\"event_descriptor\":\"operator_input_requested\",\"severity_band\":\"MODERATE\",\"priority_band\":\"watching\","
                + "\"confidence_band\":\"unsure\",\"candidate_actions\":" + candidates + ",\"suggested_action\":" + suggestion
                + "}]}}}").payload.data.exceptions.Single();

        private static int RolesSuggere(ExceptionDetailController d) =>
            d.FeuillePourTest.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true).Count(t => t.name == "Role" && t.text == "Suggéré");

        [UnityTest]
        public IEnumerator R19quater_SansSuggestionServie_PasDeCarteSuggeree_EscaladerPartAvecSonSlug()
        {
            var corps = new List<string>();
            foreach (string sansSuggestion in new[] { "null", "{}" })   // le corps SERVI, puis la forme en base
            {
                ExceptionCardDto carte = CarteServie("[]", sansSuggestion);
                Assert.IsTrue(string.IsNullOrEmpty(carte.suggested_action?.id), "précondition : aucun id de suggestion — " + sansSuggestion);

                ExceptionDetailController d = Main(carte);
                corps.Clear();
                d.ClientPourTest.SubstitutResolvePourTest = r =>
                {
                    corps.Add(r.Corps);
                    return new ResolveResponse { resolved = true, outcome = "ESCALATED" };
                };
                Assert.AreEqual(0, d.CartesPourTest.Count, "aucune carte avant le dépliage");
                Assert.AreEqual(0, RolesSuggere(d), "pas de carte « Suggéré » vide");
                Assert.IsNull(d.SelectionId, "pas de sélection fantôme");
                Assert.IsNull(d.TamponAppuiPourTest, "rien de choisi : pas de tampon");
                Assert.IsNotNull(d.TalonPourTest, "le talon reste");

                d.TalonPourTest.onClick.Invoke();
                var escalader = d.CartesPourTest.Single();
                Assert.IsTrue(escalader.Escalade, "le talon se déplie en « Escalader »");
                escalader.Bouton.onClick.Invoke();
                Assert.AreEqual("ESCALADER", d.SelectionId);
                d.TamponAppuiPourTest.SimulateCompletedLongPress();
                for (int i = 0; i < 3; i++) yield return null;
                CollectionAssert.AreEqual(new[] { "{\"method\":\"ESCALATE\",\"chosen_action_id\":\"escalate\"}" }, corps);
            }

            // TÉMOIN — suggestion servie : carte « Suggéré » présente, et c'est son id qui part
            ExceptionDetailController temoin = Main(CarteServie("[]", "{\"id\":\"teach_idle\",\"label\":\"Teach\",\"method\":\"ONE_TIME\"}"));
            corps.Clear();
            temoin.ClientPourTest.SubstitutResolvePourTest = r =>
            {
                corps.Add(r.Corps);
                return new ResolveResponse { resolved = true, outcome = "RESOLVED" };
            };
            Assert.AreEqual(1, RolesSuggere(temoin), "la suggestion servie a sa carte");
            Assert.AreEqual("teach_idle", temoin.SelectionId, "et elle est choisie d'entrée");
            temoin.TamponAppuiPourTest.SimulateCompletedLongPress();
            for (int i = 0; i < 3; i++) yield return null;
            CollectionAssert.AreEqual(new[] { "{\"method\":\"ONE_TIME\",\"chosen_action_id\":\"teach_idle\"}" }, corps);
        }

        private static Transform Chercher(Transform racine, string nom)
        {
            foreach (Transform t in racine.GetComponentsInChildren<Transform>(true))
                if (t.name == nom) return t;
            return null;
        }
    }
}
