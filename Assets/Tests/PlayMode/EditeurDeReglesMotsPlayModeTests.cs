using System;
using System.Collections;
using System.Collections.Generic;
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
using Object = UnityEngine.Object;

namespace MafiaCleanCity.CityMap.Tests
{
    // L'éditeur de règles parle au joueur (C4-3a, C4-3b). Le back est un écouteur HTTP local : il prouve ce que l'écran REND, pas que le back sert ces corps.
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
    [Category("EcranRegleLieutenant")]
    public class EditeurDeReglesMotsPlayModeTests
    {
        private readonly List<GameObject> montes = new List<GameObject>();
        private HttpListener ecouteur;
        private volatile string archetype = "COOK";
        private volatile int palier = 1;
        private volatile bool refuser = true;
        private volatile string rangees = "";   // les rangées servies de « Ce qu'il fera »

        [SetUp]
        public void SetUp()
        {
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
                foreach (string jeton in new[] { "REROUTE_TO", "SEQ", "script de conduite", "§script-brut" })
                    if (t.text.IndexOf(jeton, StringComparison.OrdinalIgnoreCase) >= 0) vus.Add(t.name + " porte « " + jeton + " »");
            // `AND_IF` borné à l'éditeur : « Ce qu'il fera » montre encore le script brut d'une règle avancée (lot « Relire »).
            foreach (TextMeshProUGUI t in Editeur(ctl).GetComponentsInChildren<TextMeshProUGUI>())
            {
                if (t.text.Contains("AND_IF")) vus.Add(t.name + " porte « AND_IF »");
                if (t.text == "Diagnostics") vus.Add("l'intertitre « Diagnostics » est revenu");
            }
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
                + "{\"index\":1,\"kind\":\"INDETERMINE\",\"priority\":5,\"source_text\":\"\"}";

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

        /// <summary>Les textes actifs qui gardent une lettre une fois ôtés les sentinelles et les trois champs d'argent (lot argent).
        /// `RegleScript` est le script brut d'une règle avancée (lot « Relire »).</summary>
        private static List<string> MotsHorsCatalogue(LieutenantScreenController ctl, string[] sentinelles)
        {
            var vus = new List<string>();
            foreach (string section in new[] { "BuilderSection", "RegleSection" })
                foreach (TextMeshProUGUI t in Section(ctl, section).GetComponentsInChildren<TextMeshProUGUI>())
                {
                    if (t.name == "RegleScript") continue;
                    string reste = t.text;
                    foreach (string mot in sentinelles.Concat(new[] { "Wallet cents", "Dealer float cents", "Safehouse headroom cents" }))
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
