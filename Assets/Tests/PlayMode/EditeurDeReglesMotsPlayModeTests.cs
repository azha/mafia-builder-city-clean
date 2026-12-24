using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using MafiaCleanCity.I18n;
using MafiaCleanCity.Operational.Lieutenant;
using MafiaCleanCity.Shell;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.CityMap.Tests
{
    // L'éditeur de règles parle au joueur (C4-3a, C4-3b, C4-3c). Le back est un écouteur HTTP local : il prouve ce que l'écran REND, pas que le back sert ces corps.
    //   M1  6 métiers × paliers 1 et 2 × éditeur et mode ordre : aucun jeton de grammaire sur les boutons ni à l'écran
    //   M2  contrôle : un « COOK » injecté sur un bouton est vu par le même balayage
    //   M3  hors palette / hors liste d'actions : « type inconnu », jamais la clé brute
    //   M4  « Valider » : une phrase par règle fautive, dans son bloc, jamais empilée, effacée au succès ; « Attacher » : dans la zone
    //   M5  un re-rendu (ajout, retrait, changement de champ) garde la phrase sur SA règle, et l'oublie sur la seule règle changée
    //   M6  « Signer » refusé : la phrase est dans le bloc de la règle
    //   M7  les 10 phrases oui/non, champ × polarité, en clair ; « != true » rend ce que rend « == false » ; jamais « si il »
    //   M8  « L'inverse », dans la règle et dans la condition : la phrase du champ et l'aperçu changent, pas le comparateur
    //   M9  catalogue à sentinelles : aucun mot de l'éditeur ni de « Ce qu'il fera » ne s'écrit hors du catalogue (contrôle : « Cook idle »)
    //   M10 1080 de large : aucun libellé de l'éditeur tronqué, ligne de palier comprise
    //   M11 la fiche d'un autre métier réaligne les règles en cours ; le même métier relu ne reconstruit rien
    //   M12 argent TAPÉ, règle et condition : unités à l'écran, centimes au DSL posté, refus = vide ; langue du jeu ≠ culture de l'appareil
    //   M13 la chaleur : séparateur de la langue du jeu au champ et à l'aperçu, point au DSL
    //   M14 « Relire » : une phrase quand c'est sûr, sinon « Règle avancée · action · Priorité »
    //   M15 un tour du bouton « champ » de la CONDITION, MY_STATE par métier et PEER_STATE par rôle : des champs STATE seuls
    //   M16 contrôle : le bouton « champ » du DÉCLENCHEUR du cuisinier atteint toujours la chaleur
    //   M17 réalignement : une condition sur la chaleur est réinitialisée, le déclencheur sur la chaleur reste (TD-2324)
    [Category("EcranRegleLieutenant")]
    public class EditeurDeReglesMotsPlayModeTests
    {
        private readonly List<GameObject> montes = new List<GameObject>();
        private HttpListener ecouteur;
        private volatile string archetype = "COOK";
        private volatile int palier = 1;
        private volatile bool refuser = true;
        private volatile string rangees = "";   // les rangées servies de « Ce qu'il fera »
        private volatile string corpsPoste = "";
        private CultureInfo cultureDuRun;

        [SetUp]
        public void SetUp()
        {
            cultureDuRun = CultureInfo.CurrentCulture;
            I18nCatalog.Oublier();
            I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string>
            {
                { "lieutenant.diagnostic.syntax_error", "§mot-syntaxe" },
                { "lieutenant.diagnostic.tier_not_unlocked", "§mot-palier" },
            });
            archetype = "COOK"; palier = 1; refuser = true; rangees = "";
        }

        [TearDown]
        public void TearDown()
        {
            LogAssert.ignoreFailingMessages = false;
            Fermer();
            I18nCatalog.Oublier();
            CultureInfo.CurrentCulture = cultureDuRun;
        }

        private void Fermer()
        {
            foreach (GameObject g in montes) if (g != null) Object.DestroyImmediate(g);
            montes.Clear();
            if (ecouteur != null) { try { ecouteur.Close(); } catch (ObjectDisposedException) { } ecouteur = null; }
        }

        // ----- l'écouteur

        private static string Data(string json) => "{\"payload\":{\"data\":" + json + "}}";

        private const string Refus = "{\"payload\":{\"error\":{\"code\":\"VALIDATION_FAILED\",\"details\":["
            + "{\"line\":1,\"col\":3,\"message\":\"§brut-un\",\"kind\":\"SYNTAX_ERROR\"},"
            + "{\"line\":2,\"col\":1,\"message\":\"§brut-deux\",\"kind\":\"TIER_NOT_UNLOCKED\"}]}}}";

        private void Ecouter()
        {
            if (ecouteur == null || !ecouteur.IsListening) return;
            try { ecouteur.BeginGetContext(Recu, null); } catch (Exception) { }
        }

        private void Recu(IAsyncResult ar)
        {
            try
            {
                HttpListenerContext ctx = ecouteur.EndGetContext(ar);
                Ecouter();
                int statut = 200;
                string reponse;
                switch (ctx.Request.HttpMethod + " " + ctx.Request.Url.AbsolutePath)
                {
                    case "GET /v1/lieutenants/lt-1":
                        reponse = Data("{\"name\":\"Lt. Voss\",\"archetype\":\"" + archetype + "\",\"rule_count_band\":\"NONE\",\"script_source\":\"§script-brut\","
                            + "\"rule_vocabulary\":{\"phrase_key\":\"\",\"situations\":[],\"gestes\":[],\"rules\":[" + rangees + "]}}");
                        break;
                    case "GET /v1/progression":
                        reponse = Data("{\"vocabulary_tier\":" + palier + ",\"progress_to_next\":\"LOCKED\"}");
                        break;
                    case "POST /v1/lieutenants/lt-1/behavior-script/validate":
                    case "POST /v1/lieutenants/lt-1/behavior-script":
                    case "POST /v1/lieutenants/lt-1/standing-order":
                        corpsPoste = new System.IO.StreamReader(ctx.Request.InputStream, System.Text.Encoding.UTF8).ReadToEnd();
                        statut = refuser ? 422 : 200;
                        reponse = refuser ? Refus : Data("{\"valid\":true}");
                        break;
                    default: statut = 503; reponse = ""; break;
                }
                byte[] octets = System.Text.Encoding.UTF8.GetBytes(reponse);
                ctx.Response.StatusCode = statut;
                ctx.Response.ContentType = "application/json";
                ctx.Response.OutputStream.Write(octets, 0, octets.Length);
                ctx.Response.Close();
            }
            catch (Exception) { }
        }

        // ----- l'écran

        private IEnumerator Ouvrir(Action<LieutenantScreenController> rendre)
        {
            LogAssert.ignoreFailingMessages = true;   // les autres lectures prennent un 503, les refus se journalisent
            var l = new TcpListener(IPAddress.Loopback, 0);
            l.Start();
            int port = ((IPEndPoint)l.LocalEndpoint).Port;
            l.Stop();
            ecouteur = new HttpListener();
            ecouteur.Prefixes.Add("http://127.0.0.1:" + port + "/");
            ecouteur.Start();
            Ecouter();

            var host = new GameObject("RegleMotsHost", typeof(RectTransform), typeof(Canvas));
            montes.Add(host);
            host.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;   // la largeur ne dépend pas de la fenêtre du run
            ((RectTransform)host.transform).sizeDelta = new Vector2(1080, 2400);
            var ctl = host.AddComponent<LieutenantScreenController>();
            ctl.enabled = false;   // pas de `Start` : il se connecterait
            ctl.SetBaseUrl("http://127.0.0.1:" + port);
            ctl.SetMountParent(host.transform);
            ctl.SetToken("jeton-de-test");
            ctl.OpenLieutenant("lt-1");
            float limite = Time.realtimeSinceStartup + 15f;
            while (ctl.CurrentBands == null && Time.realtimeSinceStartup < limite) yield return null;
            Assert.IsNotNull(ctl.CurrentBands, "la fiche n'a pas été lue");
            yield return null;
            rendre(ctl);
        }

        private static Transform Editeur(LieutenantScreenController ctl) =>
            ctl.GetComponentsInChildren<Transform>().Single(t => t.name == "BuilderSection");

        private static string Legende(Component bouton) => bouton.GetComponentInChildren<TextMeshProUGUI>().text;

        private static Button[] Cycles(LieutenantScreenController ctl, string tag) =>
            ctl.GetComponentsInChildren<Button>().Where(b => b.name == "Cycle_" + tag).ToArray();

        /// <summary>Les jetons de grammaire visibles : sur les boutons Cmp / Val / Peer / Zone, puis à l'écran.</summary>
        private static List<string> Jetons(LieutenantScreenController ctl)
        {
            var vus = new List<string>();
            string[] surBouton = new[] { "==", "true", "false", "same_" }.Concat(RuleModel.Archetypes).ToArray();
            foreach (string tag in new[] { "Cmp", "Val", "Peer", "Zone" })
                foreach (Button b in Cycles(ctl, tag))
                    foreach (string jeton in surBouton)
                        if (Legende(b).Contains(jeton)) vus.Add("Cycle_" + tag + " porte « " + jeton + " »");
            foreach (TextMeshProUGUI t in ctl.GetComponentsInChildren<TextMeshProUGUI>())
                foreach (string jeton in new[] { "REROUTE_TO", "SEQ", "AND_IF", "script de conduite", "§script-brut" })
                    if (t.text.IndexOf(jeton, StringComparison.OrdinalIgnoreCase) >= 0) vus.Add(t.name + " porte « " + jeton + " »");
            foreach (TextMeshProUGUI t in Editeur(ctl).GetComponentsInChildren<TextMeshProUGUI>())
                if (t.text == "Diagnostics") vus.Add("l'intertitre « Diagnostics » est revenu");
            return vus;
        }

        /// <summary>Une règle par champ et comparateur de la palette, puis une avec sa condition, puis une par rôle pair.</summary>
        private static List<RuleRow> Regles(string metier)
        {
            var res = new List<RuleRow>();
            foreach (FieldSpec f in RuleModel.FieldsFor(metier))
                foreach (string comparateur in f.Comparators)
                    res.Add(new RuleRow(f.TriggerKind, f.Key, comparateur, f.IsBool ? "true" : "0", "EXECUTE_DEFAULT", 50));
            FieldSpec mien = RuleModel.FieldsFor(metier)[0];
            res.Add(Conditionnee(mien, "MY_STATE", null, null, mien));
            for (int i = 0; i < RuleModel.Archetypes.Length; i++)
                res.Add(Conditionnee(mien, "PEER_STATE", RuleModel.Archetypes[i], i % 2 == 0 ? "same_zone" : "same_building",
                    RuleModel.FieldsFor(RuleModel.Archetypes[i])[0]));
            return res;
        }

        private static RuleRow Conditionnee(FieldSpec f, string sorte, string role, string zone, FieldSpec condition)
        {
            var r = new RuleRow(f.TriggerKind, f.Key, f.Comparators[0], f.IsBool ? "false" : "0", "PAUSE_OPS", 10);
            r.condKind = sorte;
            r.condPeerRole = role;
            r.condPeerZone = zone;
            r.condField = condition.Key;
            r.condComparator = condition.Comparators[0];
            r.condValue = condition.IsBool ? "false" : "0";
            return r;
        }

        // ----- les gardes

        [UnityTest]
        public IEnumerator M1_AucunJetonDeGrammaire_SixMetiers_DeuxPaliers_EditeurEtOrdre()
        {
            LieutenantScreenController ctl = null;
            yield return Ouvrir(c => ctl = c);

            foreach (string metier in RuleModel.PaletteByArchetype.Keys)
                foreach (int p in new[] { 1, 2 })
                {
                    archetype = metier; palier = p;
                    yield return ctl.RefreshProgression();
                    yield return ctl.RefreshBands();
                    Assert.AreEqual(p, ctl.VocabularyTier);
                    Assert.AreEqual(metier, ctl.CurrentArchetype);
                    foreach (bool ordre in new[] { false, true })
                    {
                        if (ctl.ModeOrdre != ordre) ctl.OuvrirModeOrdre();
                        List<RuleRow> regles = Regles(metier);
                        ctl.SetRules(regles);
                        yield return null;
                        Assert.IsNotEmpty(Cycles(ctl, "Field"), "rien à inspecter");
                        for (int i = 0; i < regles.Count; i++)
                        {
                            AssertComparateur(ctl, i, "Controls", regles[i].field);
                            if (p >= 2 && regles[i].condKind != "NONE") AssertComparateur(ctl, i, "Condition", regles[i].condField);
                        }
                        if (p >= 2)
                            foreach (string tag in new[] { "Peer", "Zone" })
                                Assert.IsNotEmpty(Cycles(ctl, tag), "les conditions ne sont pas rendues : " + tag);
                        CollectionAssert.IsEmpty(Jetons(ctl), metier + " palier " + p + (ordre ? " ordre" : " éditeur"));
                    }
                }
        }

        [UnityTest]
        public IEnumerator M2_Controle_UnCookInjecte_EstVu()
        {
            LieutenantScreenController ctl = null;
            yield return Ouvrir(c => ctl = c);
            palier = 2;
            yield return ctl.RefreshProgression();
            ctl.SetRules(Regles("COOK"));
            yield return null;
            CollectionAssert.IsEmpty(Jetons(ctl));

            Cycles(ctl, "Peer")[0].GetComponentInChildren<TextMeshProUGUI>().text = "COOK";
            CollectionAssert.IsNotEmpty(Jetons(ctl));
        }

        [UnityTest]
        public IEnumerator M3_HorsDomaine_JamaisLaCleBrute()
        {
            LieutenantScreenController ctl = null;
            yield return Ouvrir(c => ctl = c);
            ctl.SetRules(new List<RuleRow> { new RuleRow("STATE", "champ_inconnu", "==", "1", "ACTION_INCONNUE", 10) });
            yield return null;

            Assert.AreEqual("type inconnu", Legende(Cycles(ctl, "Field").Single()));
            Assert.AreEqual("type inconnu", Legende(Cycles(ctl, "Action").Single()));
        }

        [UnityTest]
        public IEnumerator M4_UnePhraseParRegleFautive_JamaisEmpilee()
        {
            LieutenantScreenController ctl = null;
            yield return Ouvrir(c => ctl = c);
            ctl.SetRules(new List<RuleRow>
            {
                new RuleRow("STATE", "cook_idle", "==", "true", "EXECUTE_DEFAULT", 50),
                new RuleRow("STATE", "cook_idle", "==", "false", "PAUSE_OPS", 10),
            });

            for (int fois = 0; fois < 2; fois++)
            {
                yield return ctl.ValidateRules();
                yield return null;
                CollectionAssert.AreEqual(new[] { "§mot-syntaxe" }, Phrases(ctl, "RuleEditor_0"));
                CollectionAssert.AreEqual(new[] { "§mot-palier" }, Phrases(ctl, "RuleEditor_1"));
                CollectionAssert.IsEmpty(Phrases(ctl, "DiagnosticsArea"));
                Assert.IsFalse(ctl.GetComponentsInChildren<TextMeshProUGUI>().Any(t => t.text.Contains("§brut") || t.text.Contains("colonne")),
                    "ni le message du compilateur, ni la colonne");
            }

            refuser = false;
            yield return ctl.ValidateRules();
            yield return null;
            Assert.IsEmpty(ctl.GetComponentsInChildren<TextMeshProUGUI>().Where(t => t.name == "Diagnostic").Select(t => t.text).ToArray(),
                "une règle acceptée ne garde aucune phrase d'erreur");

            refuser = true;   // « Attacher » : les lignes sont celles du script servi, pas celles de l'éditeur
            yield return ctl.AttachRules();
            yield return null;
            CollectionAssert.AreEqual(new[] { "§mot-syntaxe", "§mot-palier" }, Phrases(ctl, "DiagnosticsArea"));
            CollectionAssert.IsEmpty(Phrases(ctl, "RuleEditor_0"));
        }

        [UnityTest]
        public IEnumerator M5_LaPhraseSuitSaRegle_PasSaPlace()
        {
            LieutenantScreenController ctl = null;
            yield return Ouvrir(c => ctl = c);
            ctl.SetRules(new List<RuleRow>
            {
                new RuleRow("STATE", "cook_idle", "==", "true", "EXECUTE_DEFAULT", 50),
                new RuleRow("STATE", "cook_idle", "==", "false", "PAUSE_OPS", 10),
                new RuleRow("STATE", "cook_idle", "!=", "true", "PAUSE_OPS", 20),
            });
            yield return ctl.ValidateRules();
            yield return null;

            Bouton(ctl, "RuleEditor_0", "Compact_supprimer_la_regle").onClick.Invoke();
            yield return null;
            CollectionAssert.AreEqual(new[] { "§mot-palier" }, Phrases(ctl, "RuleEditor_0"), "l'ancienne 2e règle garde SA phrase");
            CollectionAssert.IsEmpty(Phrases(ctl, "RuleEditor_1"), "la règle saine n'hérite d'aucune phrase");

            yield return ctl.ValidateRules();   // le faux serveur refuse de nouveau les lignes 1 et 2
            yield return null;
            ctl.AddRule(new RuleRow("STATE", "cook_idle", "==", "true", "EXECUTE_DEFAULT", 5));
            yield return null;
            CollectionAssert.AreEqual(new[] { "§mot-syntaxe" }, Phrases(ctl, "RuleEditor_0"));
            CollectionAssert.AreEqual(new[] { "§mot-palier" }, Phrases(ctl, "RuleEditor_1"));

            Bouton(ctl, "RuleEditor_0", "Cycle_Field").onClick.Invoke();
            yield return null;
            CollectionAssert.IsEmpty(Phrases(ctl, "RuleEditor_0"), "la règle changée oublie sa phrase");
            CollectionAssert.AreEqual(new[] { "§mot-palier" }, Phrases(ctl, "RuleEditor_1"), "l'autre la garde");
        }

        [UnityTest]
        public IEnumerator M6_SignerRefuse_LaPhraseEstDansLeBloc()
        {
            LieutenantScreenController ctl = null;
            yield return Ouvrir(c => ctl = c);
            ctl.OuvrirModeOrdre();
            yield return ctl.SignerOrdre();
            yield return null;

            CollectionAssert.AreEqual(new[] { "§mot-syntaxe" }, Phrases(ctl, "RuleEditor_0"));
            CollectionAssert.AreEqual(new[] { "§mot-palier" }, Phrases(ctl, "DiagnosticsArea"), "une ligne sans règle va dans la zone");
        }

        // ----- les mots (C4-3b)

        [TestCase("cook_idle", "true", "le labo ne cuit pas")]
        [TestCase("cook_idle", "false", "le labo cuit")]
        [TestCase("building_damaged", "true", "le bâtiment est endommagé")]
        [TestCase("building_damaged", "false", "le bâtiment n’est pas endommagé")]
        [TestCase("source_has_product", "true", "du produit attend de partir")]
        [TestCase("source_has_product", "false", "rien n’attend de partir")]
        [TestCase("safehouse_filled", "true", "de l’argent attend dans la planque")]
        [TestCase("safehouse_filled", "false", "la planque est vide")]
        [TestCase("node_has_capacity", "true", "le commerce-écran a encore de la place")]
        [TestCase("node_has_capacity", "false", "le commerce-écran est plein")]
        public void M7_LaPhraseDuChamp_DansSaPolarite(string champ, string valeur, string phrase)
        {
            var egal = new RuleRow("STATE", champ, "==", valeur, "EXECUTE_DEFAULT", 50);
            var different = new RuleRow("STATE", champ, "!=", valeur == "true" ? "false" : "true", "EXECUTE_DEFAULT", 50);
            Assert.AreEqual("Si " + phrase + ", faire comme d’habitude (priorité 50).", RuleModel.PreviewRule(egal));
            Assert.AreEqual(RuleModel.PreviewRule(egal), RuleModel.PreviewRule(different), "« != » dit la même chose que « == » inversé");

            egal.condKind = "MY_STATE"; egal.condField = champ; egal.condComparator = "==";
            egal.condValue = valeur;
            Assert.AreEqual("Si " + phrase + ", et seulement si " + phrase + ", faire comme d’habitude (priorité 50).", RuleModel.PreviewRule(egal));
            Assert.IsFalse(RuleModel.PreviewRule(egal).ToLowerInvariant().Contains("si il"));
        }

        [UnityTest]
        public IEnumerator M8_LInverse_ChangeLaValeurSeule_DansLaRegleEtLaCondition()
        {
            LieutenantScreenController ctl = null;
            yield return Ouvrir(c => ctl = c);
            palier = 2;
            yield return ctl.RefreshProgression();
            var regle = new RuleRow("STATE", "cook_idle", "==", "true", "EXECUTE_DEFAULT", 50)
            {
                condKind = "MY_STATE", condField = "cook_idle", condComparator = "!=", condValue = "true",
            };
            ctl.SetRules(new List<RuleRow> { regle });
            yield return null;
            Assert.AreEqual("le labo ne cuit pas", Legende(Dans(ctl, 0, "Controls", "Cycle_Field")));
            Assert.AreEqual("le labo cuit", Legende(Dans(ctl, 0, "Condition", "Cycle_Field")));

            foreach (string rangee in new[] { "Controls", "Condition" })
            {
                string champ = Legende(Dans(ctl, 0, rangee, "Cycle_Field"));
                string apercu = Apercu(ctl);
                Assert.AreEqual("L’inverse", Legende(Dans(ctl, 0, rangee, "Cycle_Val")));
                Dans(ctl, 0, rangee, "Cycle_Val").onClick.Invoke();
                yield return null;
                Assert.AreNotEqual(champ, Legende(Dans(ctl, 0, rangee, "Cycle_Field")), rangee + " : la phrase du champ");
                Assert.AreNotEqual(apercu, Apercu(ctl), rangee + " : l'aperçu");
            }
            Assert.AreEqual("false", ctl.Rules[0].value);
            Assert.AreEqual("==", ctl.Rules[0].comparator);
            Assert.AreEqual("false", ctl.Rules[0].condValue);
            Assert.AreEqual("!=", ctl.Rules[0].condComparator);
        }

        [UnityTest]
        public IEnumerator M9_AucunMotHorsDuCatalogue_EditeurEtCeQuIlFera()
        {
            rangees = "{\"index\":0,\"kind\":\"AVANCEE\",\"priority\":5,\"source_text\":\"§script-brut\"},"
                + "{\"index\":1,\"kind\":\"INDETERMINE\",\"priority\":5,\"source_text\":\"\"},"
                + "{\"index\":2,\"kind\":\"AVANCEE\",\"priority\":5,\"source_text\":\"WHEN STATE(wallet_cents,>=,1250) THEN PAUSE_OPS @5;\"}";

            // 1er passage, catalogue vide : relever les clés que ces écrans demandent.
            Libelle.RemettreLesCompteurs();
            LieutenantScreenController ctl = null;
            yield return Ouvrir(c => ctl = c);
            yield return Parcourir(ctl, () => { });
            var catalogue = Libelle.ClesEnRepli.ToDictionary(cle => cle, cle => "§" + cle);
            string[] sentinelles = catalogue.Values.OrderByDescending(v => v.Length).ToArray();
            catalogue["famille.regle.apercu"] += " {condition}{clause} {action} {priorite}";
            catalogue["famille.regle.clause"] += " {condition}";
            catalogue["famille.regle.clause_pair"] += " {condition} {role} {zone}";
            catalogue["famille.regle.priorite"] += " {n}";
            Fermer();
            I18nCatalog.ChargerPourTest("fr", catalogue);

            // 2e passage, un écran neuf : les textes posés à la construction se relisent aussi.
            yield return Ouvrir(c => ctl = c);
            var hors = new List<string>();
            yield return Parcourir(ctl, () => hors.AddRange(MotsHorsCatalogue(ctl, sentinelles)));
            CollectionAssert.IsEmpty(hors.Distinct().ToList());

            Cycles(ctl, "Field")[0].GetComponentInChildren<TextMeshProUGUI>().text = "Cook idle";
            CollectionAssert.IsNotEmpty(MotsHorsCatalogue(ctl, sentinelles), "contrôle : un mot en dur est vu");
        }

        [UnityTest]
        public IEnumerator M10_AucunLibelleTronque_A1080()
        {
            LieutenantScreenController ctl = null;
            yield return Ouvrir(c => ctl = c);
            yield return Parcourir(ctl, () =>
            {
                Canvas.ForceUpdateCanvases();
                foreach (TextMeshProUGUI t in Section(ctl, "BuilderSection").GetComponentsInChildren<TextMeshProUGUI>())
                {
                    if (t.name != "TierBadge" && t.name != "Preview" && t.name != "PrioCap"
                        && !t.transform.parent.name.StartsWith("Cycle_")) continue;
                    t.ForceMeshUpdate();
                    Assert.IsFalse(t.isTextTruncated, t.name + " tronqué : « " + t.text + " »");
                }
                if (ctl.VocabularyTier < 2)
                    Assert.IsTrue(ctl.GetComponentsInChildren<TextMeshProUGUI>().Any(t => t.name == "TierBadge"), "la ligne de palier est rendue");
            });
        }

        [UnityTest]
        public IEnumerator M11_LaFicheDUnAutreMetier_RealigneLesRegles()
        {
            LieutenantScreenController ctl = null;
            yield return Ouvrir(c => ctl = c);
            ctl.SetRules(new List<RuleRow> { new RuleRow("STATE", "cook_idle", "==", "true", "PAUSE_OPS", 20) });
            yield return null;

            archetype = "SECURITY";
            ctl.OpenLieutenant("lt-1");
            float limite = Time.realtimeSinceStartup + 15f;
            while (ctl.CurrentArchetype != "SECURITY" && Time.realtimeSinceStartup < limite) yield return null;
            Assert.AreEqual("SECURITY", ctl.CurrentArchetype);
            yield return null;
            Dans(ctl, 0, "Controls", "Cycle_Val").onClick.Invoke();
            yield return null;

            Assert.AreEqual("building_damaged", ctl.Rules[0].field);
            Assert.AreEqual("le bâtiment n’est pas endommagé", Legende(Dans(ctl, 0, "Controls", "Cycle_Field")));
            Assert.IsFalse(Editeur(ctl).GetComponentsInChildren<TextMeshProUGUI>()
                .Any(t => t.text.Contains("type inconnu") || t.text.Contains("true") || t.text.Contains("false")));

            Button avant = Dans(ctl, 0, "Controls", "Cycle_Field");
            yield return ctl.RefreshBands();
            yield return null;
            Assert.IsTrue(avant != null, "le même métier relu ne reconstruit pas la rangée");
            Assert.AreEqual("false", ctl.Rules[0].value);
        }

        // ----- l'argent et « Relire » (C4-3c)

        [UnityTest]
        public IEnumerator M12_LArgentTape_EnUnites_PartEnCentimes([Values("fr", "en")] string langue)
        {
            I18nCatalog.ChargerPourTest(langue, new Dictionary<string, string>());
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(langue == "fr" ? "en-US" : "fr-FR");
            archetype = "BOOKKEEPER"; palier = 2; refuser = false;
            LieutenantScreenController ctl = null;
            yield return Ouvrir(c => ctl = c);
            yield return ctl.RefreshProgression();
            ctl.SetRules(new List<RuleRow>
            {
                new RuleRow("STATE", "wallet_cents", ">=", "0", "EXECUTE_DEFAULT", 50)
                    { condKind = "MY_STATE", condField = "wallet_cents", condComparator = ">=", condValue = "0" },
            });
            yield return null;

            foreach ((string tape, string centimes) in new[]
            {
                ("12,50", "1250"), ("12.50", "1250"), ("1 2,5", "1250"), ("500", "50000"),
                ("12.505", ""), ("1,000", ""), ("1,250.50", ""), ("1e3", ""), ("12;50", ""), ("-5", ""),
            })
            {
                Taper(ctl, "ValueInput", tape);
                Taper(ctl, "CondValueInput", tape);
                Assert.AreEqual(centimes, ctl.Rules[0].value, tape);
                Assert.AreEqual(centimes, ctl.Rules[0].condValue, tape);
                string mot = "votre portefeuille ≥ " + (Argent.AuCentime(centimes, langue) ?? "—");
                Assert.AreEqual("Si " + mot + ", et seulement si " + mot + ", faire comme d’habitude (priorité 50).", Apercu(ctl), tape);
                yield return ctl.ValidateRules();
                StringAssert.Contains("STATE(wallet_cents,>=," + centimes + ") AND_IF MY_STATE(wallet_cents,>=," + centimes + ")", corpsPoste, tape);
            }

            // Contrôle : sans `onValidateInput`, le séparateur étranger à l'appareil est jeté (`SetRules`, plus bas, recrée le champ).
            Champ(ctl, "ValueInput").onValidateInput = null;
            string etranger = langue == "fr" ? "12,50" : "12.50";
            Frapper(Champ(ctl, "ValueInput"), etranger);
            Assert.AreNotEqual(etranger, Champ(ctl, "ValueInput").text, "sans le crochet, la frappe doit être amputée");

            // Relu : des unités, au séparateur de la langue du jeu.
            foreach ((string centimes, string relu) in new[] { ("50000", "500"), ("1205", langue == "fr" ? "12,05" : "12.05") })
            {
                ctl.Rules[0].value = ctl.Rules[0].condValue = centimes;
                ctl.SetRules(new List<RuleRow>(ctl.Rules));
                yield return null;
                Assert.AreEqual(relu, Champ(ctl, "ValueInput").text);
                Assert.AreEqual(relu, Champ(ctl, "CondValueInput").text);
            }
        }

        [UnityTest]
        public IEnumerator M13_LaChaleur_SeparateurDuJeu_PointAuDsl([Values("fr", "en")] string langue)
        {
            I18nCatalog.ChargerPourTest(langue, new Dictionary<string, string>());
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(langue == "fr" ? "en-US" : "fr-FR");
            LieutenantScreenController ctl = null;
            yield return Ouvrir(c => ctl = c);
            ctl.SetRules(new List<RuleRow> { new RuleRow("EVENT", "heat", ">=", "0", "PAUSE_OPS", 10) });
            yield return null;
            string attendu = langue == "fr" ? "0,5" : "0.5";

            foreach (string tape in new[] { "0,5", "0.5", ",5" })
            {
                Taper(ctl, "ValueInput", tape);
                Assert.AreEqual("0.5", ctl.Rules[0].value, tape);
                StringAssert.Contains("la chaleur ≥ " + attendu + ",", Apercu(ctl), tape);
            }
            ctl.SetRules(new List<RuleRow>(ctl.Rules));
            yield return null;
            Assert.AreEqual(attendu, Champ(ctl, "ValueInput").text);
        }

        [TestCase("12.505", "")]
        [TestCase("79228162514264337593543950335", "")]
        [TestCase("1234567890123456789012345678901234567890", "")]
        [TestCase("92233720368547758.08", "")]
        [TestCase("92233720368547758.07", "9223372036854775807")]
        [TestCase("-5", "")]
        [TestCase(".", "")]
        [TestCase("１２", "")]
        public void M12_LaConversionSeule(string saisie, string centimes) => Assert.AreEqual(centimes, SaisieDecimale.VersCentimes(saisie));

        [TestCase("WHEN EVENT(heat,>=,0.50) THEN PAUSE_OPS @100;", "Si la chaleur ≥ 0,50, suspendre les opérations (priorité 100).")]
        [TestCase("WHEN STATE(cook_idle,=,true) THEN EXECUTE_DEFAULT @10;", "Si le labo ne cuit pas, faire comme d’habitude (priorité 10).")]
        [TestCase("WHEN STATE(wallet_cents,<,1250) THEN PAUSE_OPS @10;", "Si votre portefeuille < 12,50\u202f€, suspendre les opérations (priorité 10).")]
        [TestCase("WHEN STATE(cook_idle,==,true) AND_IF PEER_STATE(cook@same_zone,cook_idle,!=,true) THEN PAUSE_OPS @9;", "(Cuisinier, dans ma zone)")]
        [TestCase("WHEN STATE(cook_idle,==,true) AND_IF PEER_STATE(security@same_building,building_damaged,==,true) THEN PAUSE_OPS @9;", "dans mon bâtiment")]
        // Null : forme, action, champ, déclencheur, comparateur, types, rôle, zone, condition.
        [TestCase("WHEN STATE(cook_idle, ==, true) THEN PAUSE_OPS @9;", null)]
        [TestCase("WHEN STATE(cook_idle,==,true) THEN PAUSE_OPS @9; // note", null)]
        [TestCase("WHEN STATE(cook_idle,==,true) THEN REROUTE_TO @9;", null)]
        [TestCase("WHEN STATE(regime_pressure_band,==,true) THEN PAUSE_OPS @9;", null)]
        [TestCase("WHEN EVENT(cook_idle,==,true) THEN PAUSE_OPS @9;", null)]
        [TestCase("WHEN STATE(cook_idle,>=,true) THEN PAUSE_OPS @9;", null)]
        [TestCase("WHEN STATE(cook_idle,==,TRUE) THEN PAUSE_OPS @9;", null)]
        [TestCase("WHEN STATE(wallet_cents,>=,12.50) THEN PAUSE_OPS @9;", null)]
        [TestCase("WHEN EVENT(heat,>=,chaud) THEN PAUSE_OPS @9;", null)]
        [TestCase("WHEN STATE(cook_idle,==,true) AND_IF MY_STATE(heat,>=,0.5) THEN PAUSE_OPS @9;", null)]
        [TestCase("WHEN STATE(cook_idle,==,true) AND_IF PEER_STATE(muscle,cook_idle,==,true) THEN PAUSE_OPS @9;", null)]
        [TestCase("WHEN STATE(cook_idle,==,true) AND_IF PEER_STATE(COOK,cook_idle,==,true) THEN PAUSE_OPS @9;", null)]
        [TestCase("WHEN STATE(cook_idle,==,true) AND_IF PEER_STATE(cook@ailleurs,cook_idle,==,true) THEN PAUSE_OPS @9;", null)]
        [TestCase("WHEN STATE(cook_idle,==,true) AND_IF PEER_STATE(security,cook_idle,==,true) THEN PAUSE_OPS @9;", null)]
        [TestCase("WHEN STATE(dealer_float_cents,>=,1250) THEN PAUSE_OPS @9;", "Si la caisse du dealer ≥ 12,50")]
        [TestCase("WHEN STATE(safehouse_headroom_cents,>=,1250) THEN PAUSE_OPS @9;", "Si la place libre dans la planque ≥ 12,50")]
        [TestCase("WHEN STATE(cook_idle,==,1) THEN PAUSE_OPS @9;", null)]
        [TestCase("WHEN STATE(cook_idle,==,true) AND_IF MY_STATE(cook_idle,>=,true) THEN PAUSE_OPS @9;", null)]
        [TestCase("WHEN STATE(cook_idle,==,true) AND_IF MY_STATE(wallet_cents,>=,12.50) THEN PAUSE_OPS @9;", null)]
        public void M14_Relire(string tranche, string phrase)
        {
            string lue = RuleModel.PhraseDe(tranche);
            if (phrase == null) Assert.IsNull(lue);
            else StringAssert.Contains(phrase, lue);
        }

        [UnityTest]
        public IEnumerator M14_CeQuIlFera_PhraseOuRegleAvancee()
        {
            rangees = "{\"index\":0,\"kind\":\"AVANCEE\",\"priority\":5,\"source_text\":\"WHEN EVENT(heat,>=,0.5) THEN PAUSE_OPS @5;\"},"
                + "{\"index\":1,\"kind\":\"AVANCEE\",\"priority\":7,\"source_text\":\"WHEN STATE(regime_pressure_band,==,HIGH) THEN PAUSE_OPS @7;\"},"
                + "{\"index\":2,\"kind\":\"AVANCEE\",\"priority\":8,\"source_text\":\"WHEN STATE(cook_idle,==,true) THEN REROUTE_TO @8;\"}";
            LieutenantScreenController ctl = null;
            yield return Ouvrir(c => ctl = c);

            CollectionAssert.AreEqual(new[]
            {
                "1. Si la chaleur ≥ 0,5, suspendre les opérations (priorité 5).",
                "2. Règle avancée · suspendre les opérations · Priorité 7",
                "3. Règle avancée · Priorité 8",
            }, ctl.GetComponentsInChildren<TextMeshProUGUI>().Where(t => t.name == "RegleTexte").Select(t => t.text).ToArray());
        }

        // ----- la condition ne lit que `state` (TD-2324)

        [UnityTest]
        public IEnumerator M15_LaCondition_NeProposeQueDesChampsState()
        {
            LieutenantScreenController ctl = null;
            yield return Ouvrir(c => ctl = c);
            palier = 2;
            yield return ctl.RefreshProgression();

            foreach (string metier in RuleModel.Archetypes)
            {
                archetype = metier;
                yield return ctl.RefreshBands();
                Assert.AreEqual(metier, ctl.CurrentArchetype);
                yield return TourDeLaCondition(ctl, "MY_STATE", null, metier);
            }
            foreach (string role in RuleModel.Archetypes)
                yield return TourDeLaCondition(ctl, "PEER_STATE", role, role);
        }

        // Autant de tapes que la palette ENTIÈRE du métier lu, plus une : un champ EVENT resté dans le cycle serait atteint.
        private static IEnumerator TourDeLaCondition(LieutenantScreenController ctl, string sorte, string role, string lu)
        {
            FieldSpec mien = RuleModel.FieldsFor(ctl.CurrentArchetype)[0];
            ctl.SetRules(new List<RuleRow>
            {
                Conditionnee(mien, sorte, role, "same_zone", RuleModel.ConditionFieldsFor(lu)[0]),
            });
            yield return null;

            var vus = new HashSet<string>();
            for (int tape = 0; tape <= RuleModel.FieldsFor(lu).Length; tape++)
            {
                Dans(ctl, 0, "Condition", "Cycle_Field").onClick.Invoke();
                yield return null;
                string champ = ctl.Rules[0].condField;
                Assert.AreEqual("STATE", RuleModel.FieldByKey(champ).TriggerKind, sorte + " " + lu + " : " + champ);
                vus.Add(champ);
            }
            CollectionAssert.AreEquivalent(RuleModel.FieldsFor(lu).Where(f => f.TriggerKind == "STATE").Select(f => f.Key), vus,
                sorte + " " + lu + " : le tour passe par chaque champ STATE");
        }

        [UnityTest]
        public IEnumerator M16_Controle_LeDeclencheurDuCuisinier_AtteintLaChaleur()
        {
            LieutenantScreenController ctl = null;
            yield return Ouvrir(c => ctl = c);
            ctl.SetRules(new List<RuleRow> { new RuleRow("STATE", "cook_idle", "==", "true", "PAUSE_OPS", 10) });
            yield return null;

            Dans(ctl, 0, "Controls", "Cycle_Field").onClick.Invoke();
            yield return null;
            Assert.AreEqual("heat", ctl.Rules[0].field);
            Assert.AreEqual("EVENT", ctl.Rules[0].triggerKind);
        }

        [UnityTest]
        public IEnumerator M17_LeRealignement_ReinitialiseUneConditionSurLaChaleur()
        {
            var host = new GameObject("RegleMotsHost");
            montes.Add(host);
            var ctl = host.AddComponent<LieutenantScreenController>();
            ctl.enabled = false;   // pas de `Start` : il se connecterait
            ctl.PickedArchetype = "SECURITY";   // avant recrutement, la palette suit le sélecteur
            ctl.SetRules(new List<RuleRow>
            {
                new RuleRow("EVENT", "heat", "<", "0.7", "PAUSE_OPS", 10)
                    { condKind = "MY_STATE", condField = "heat", condComparator = ">=", condValue = "0.5" },
            });

            ctl.PickedArchetype = "COOK";
            yield return null;

            RuleRow r = ctl.Rules[0];
            Assert.AreEqual("cook_idle", r.condField);
            Assert.AreEqual("==", r.condComparator);
            Assert.AreEqual("true", r.condValue);
            Assert.AreEqual("heat", r.field, "le déclencheur garde la palette entière");
            Assert.AreEqual("EVENT", r.triggerKind);
            Assert.AreEqual("<", r.comparator);
            Assert.AreEqual("0.7", r.value);
        }

        private static TMP_InputField Champ(LieutenantScreenController ctl, string nom) =>
            ctl.GetComponentsInChildren<TMP_InputField>().Single(c => c.name == nom);

        // Par la FRAPPE, caractère par caractère : `.text` ne passe pas par `onValidateInput`.
        private static void Taper(LieutenantScreenController ctl, string nom, string frappe)
        {
            TMP_InputField champ = Champ(ctl, nom);
            Frapper(champ, frappe);
            Assert.AreEqual(frappe.Replace(" ", ""), champ.text, "seules les espaces tombent à la frappe");
        }

        private static void Frapper(TMP_InputField champ, string frappe)
        {
            champ.text = "";
            champ.stringPosition = 0;
            champ.caretPosition = 0;
            foreach (char c in frappe) champ.ProcessEvent(new Event { type = EventType.KeyDown, character = c });
        }

        /// <summary>6 métiers × paliers 1 et 2, les règles de <see cref="Regles"/> : `voir` à chaque état rendu.</summary>
        private IEnumerator Parcourir(LieutenantScreenController ctl, Action voir)
        {
            foreach (string metier in RuleModel.PaletteByArchetype.Keys)
                foreach (int p in new[] { 1, 2 })
                {
                    archetype = metier; palier = p;
                    yield return ctl.RefreshProgression();
                    yield return ctl.RefreshBands();
                    ctl.SetRules(Regles(metier));
                    yield return null;
                    voir();
                }
        }

        /// <summary>Les textes actifs qui gardent une lettre une fois ôtées les sentinelles.</summary>
        private static List<string> MotsHorsCatalogue(LieutenantScreenController ctl, string[] sentinelles)
        {
            var vus = new List<string>();
            foreach (string section in new[] { "BuilderSection", "RegleSection" })
                foreach (TextMeshProUGUI t in Section(ctl, section).GetComponentsInChildren<TextMeshProUGUI>())
                {
                    string reste = t.text;
                    foreach (string mot in sentinelles)
                        reste = reste.Replace(mot, "");
                    if (reste.Any(char.IsLetter)) vus.Add(section + "/" + t.name + " : « " + t.text + " »");
                }
            return vus;
        }

        private static Transform Section(LieutenantScreenController ctl, string nom) =>
            ctl.GetComponentsInChildren<Transform>().Single(t => t.name == nom);

        private static string Apercu(LieutenantScreenController ctl) =>
            ctl.GetComponentsInChildren<TextMeshProUGUI>().Single(t => t.name == "Preview").text;

        private static Button Dans(LieutenantScreenController ctl, int regle, string rangee, string nom) =>
            ctl.GetComponentsInChildren<Button>().Single(b => b.name == nom && b.transform.parent.name == rangee
                && b.transform.parent.parent.name == "RuleEditor_" + regle);

        private static void AssertComparateur(LieutenantScreenController ctl, int regle, string rangee, string champ)
        {
            bool numerique = !RuleModel.FieldByKey(champ).IsBool;
            Assert.AreEqual(numerique, ctl.GetComponentsInChildren<Button>().Any(b => b.name == "Cycle_Cmp"
                    && b.transform.parent.name == rangee && b.transform.parent.parent.name == "RuleEditor_" + regle),
                "RuleEditor_" + regle + "/" + rangee + " (" + champ + ") : comparateur présent si et seulement si numérique");
        }

        private static Button Bouton(LieutenantScreenController ctl, string bloc, string nom) =>
            ctl.GetComponentsInChildren<Button>().Single(b => b.name == nom && b.transform.parent.parent.name == bloc);

        private static string[] Phrases(LieutenantScreenController ctl, string parent) =>
            ctl.GetComponentsInChildren<TextMeshProUGUI>().Where(t => t.name == "Diagnostic" && t.transform.parent.name == parent)
                .Select(t => t.text).ToArray();
    }
}
