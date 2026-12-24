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
    // L'éditeur de règles parle au joueur (C4-3a). Le back est un écouteur HTTP local : il prouve ce que l'écran REND, pas que le back sert ces corps.
    //   M1  6 métiers × paliers 1 et 2 × éditeur et mode ordre : aucun jeton de grammaire sur les boutons ni à l'écran
    //   M2  contrôle : un « COOK » injecté sur un bouton est vu par le même balayage
    //   M3  hors palette / hors liste d'actions : « type inconnu », jamais la clé brute
    //   M4  « Valider » : une phrase par règle fautive, dans son bloc, jamais empilée, effacée au succès ; « Attacher » : dans la zone
    //   M5  un re-rendu (ajout, retrait, changement de champ) garde la phrase sur SA règle, et l'oublie sur la seule règle changée
    //   M6  « Signer » refusé : la phrase est dans le bloc de la règle
    [Category("EcranRegleLieutenant")]
    public class EditeurDeReglesMotsPlayModeTests
    {
        private readonly List<GameObject> montes = new List<GameObject>();
        private HttpListener ecouteur;
        private volatile string archetype = "COOK";
        private volatile int palier = 1;
        private volatile bool refuser = true;

        [SetUp]
        public void SetUp()
        {
            I18nCatalog.Oublier();
            I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string>
            {
                { "lieutenant.diagnostic.syntax_error", "§mot-syntaxe" },
                { "lieutenant.diagnostic.tier_not_unlocked", "§mot-palier" },
            });
            archetype = "COOK"; palier = 1; refuser = true;
        }

        [TearDown]
        public void TearDown()
        {
            LogAssert.ignoreFailingMessages = false;
            foreach (GameObject g in montes) if (g != null) Object.DestroyImmediate(g);
            montes.Clear();
            if (ecouteur != null) { try { ecouteur.Close(); } catch (ObjectDisposedException) { } ecouteur = null; }
            I18nCatalog.Oublier();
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
                            + "\"rule_vocabulary\":{\"phrase_key\":\"\",\"situations\":[],\"gestes\":[],\"rules\":[]}}");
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
            // `AND_IF` borné à l'éditeur : « Ce qu'il fera » montre encore le script brut d'une règle avancée (lot C4-3b).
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
                        ctl.SetRules(Regles(metier));
                        yield return null;
                        Assert.IsNotEmpty(Cycles(ctl, "Cmp"), "rien à inspecter");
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

        private static Button Bouton(LieutenantScreenController ctl, string bloc, string nom) =>
            ctl.GetComponentsInChildren<Button>().Single(b => b.name == nom && b.transform.parent.parent.name == bloc);

        private static string[] Phrases(LieutenantScreenController ctl, string parent) =>
            ctl.GetComponentsInChildren<TextMeshProUGUI>().Where(t => t.name == "Diagnostic" && t.transform.parent.name == parent)
                .Select(t => t.text).ToArray();
    }
}
