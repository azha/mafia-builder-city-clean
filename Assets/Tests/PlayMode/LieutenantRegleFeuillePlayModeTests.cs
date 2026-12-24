using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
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
    // « Écrire une règle » (design back 2026-12-22, C1 la feuille, C2 l'assembleur). Le back est un écouteur HTTP local qui GARDE le script
    // posté : il prouve ce que le client lit (vrai corps JSON, forme G) et le `source` qu'il émet — pas que le back sert ces corps.
    //   F1  deux entrées INVENTÉES ⇒ elles se voient (aucun mot codé en dur), et l'option ne se coche que si son geste y est
    //   F2  situations vides ⇒ pas de feuille, l'éditeur reste
    //   F3  les trois chemins (feuille, avancé, sortie du mode ordre) partent du script servi, entier et dans l'ordre
    //   F4  une ORPHELINE et une AVANCEE sans texte ⇒ un seul avertissement, numéro de l'orpheline
    //   F5  deux attaches de suite ⇒ la règle neuve n'est postée qu'une fois (éditeur vide : rien)
    //   F9  une règle déjà au script n'est jamais jointe, sur les deux chemins ; que des doublons : rien n'est posté
    //   F10 la réponse d'une attache sur A, arrivée fiche B ouverte, n'affirme rien sur B
    //   F11 la LECTURE de A, arrivée après celle de B, ne remplace pas la fiche de B
    //   F12 deux jumelles déjà stockées (aucune tranche servie) : « Retirer » en ôte une
    //   F8  un appui court ne retire jamais ; le mot tapé, si
    //   F6  « Retirer » ôte la seule tranche de la rangée
    //   F7  l'Accueil ouvre le premier lieutenant sans règle QUI A des mots
    [Category("EcranRegleLieutenant")]
    public class LieutenantRegleFeuillePlayModeTests
    {
        private const string L0 = "WHEN EVENT(heat,>=,0.9) THEN PAUSE_OPS @90;";
        private const string L1 = "WHEN STATE(heat_high,=,true) THEN PAUSE_OPS @80;";
        private const string L2 = "WHEN STATE(cook_idle,=,false) THEN PAUSE_OPS @10;";
        private const string Servi = L0 + "\n" + L1 + "\n" + L2;
        private const string Phrase1 = "WHEN STATE(cook_idle,=,true) THEN EXECUTE_DEFAULT @50;";

        private readonly List<GameObject> montes = new List<GameObject>();
        private readonly List<string> postes = new List<string>();   // les `source` postés, dans l'ordre
        private HttpListener ecouteur;
        private string script = "";
        private string rangees = "";
        private string mots;
        private string roster = "";
        private string motsDuPremier;      // F7 : le vocabulaire du lieutenant « sans-mots »
        private readonly System.Threading.ManualResetEventSlim reponsePermise = new System.Threading.ManualResetEventSlim(true);   // F10
        private readonly System.Threading.ManualResetEventSlim lecturePermise = new System.Threading.ManualResetEventSlim(true);   // F11
        private volatile int lecturesDeA;

        [SetUp]
        public void SetUp()
        {
            I18nCatalog.Oublier();
            Libelle.RemettreLesCompteurs();
            I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string>
            {
                { "regle.phrase.cadre", "Quand {situation}, {geste}." },
                { "x.situation_un", "§situation-un" }, { "x.situation_deux", "§situation-deux" },
                { "x.geste_un", "§geste-un" }, { "x.geste_deux", "§geste-deux" },
            });
            script = ""; rangees = ""; roster = ""; motsDuPremier = null;
            reponsePermise.Set(); lecturePermise.Set(); lecturesDeA = 0;
            mots = Vocabulaire();
            lock (postes) postes.Clear();
        }

        [TearDown]
        public void TearDown()
        {
            LogAssert.ignoreFailingMessages = false;
            reponsePermise.Set();
            lecturePermise.Set();
            foreach (GameObject g in montes) if (g != null) Object.DestroyImmediate(g);
            montes.Clear();
            if (ecouteur != null) { try { ecouteur.Close(); } catch (ObjectDisposedException) { } ecouteur = null; }
            I18nCatalog.Oublier();
        }

        // ----- les corps servis

        private static string Vocabulaire() =>
            "\"phrase_key\":\"regle.phrase.cadre\",\"situations\":["
            + "{\"key\":\"cook_idle\",\"label_key\":\"x.situation_un\",\"trigger_kind\":\"STATE\",\"comparator\":\"=\",\"value\":\"true\",\"requires_geste\":\"\"},"
            + "{\"key\":\"heat\",\"label_key\":\"x.situation_deux\",\"trigger_kind\":\"EVENT\",\"comparator\":\">=\",\"value\":\"0.5\",\"requires_geste\":\"EXECUTE_DEFAULT\"}],"
            + "\"gestes\":["
            + "{\"key\":\"EXECUTE_DEFAULT\",\"label_key\":\"x.geste_un\",\"priority\":50,\"situations\":[\"cook_idle\"]},"
            + "{\"key\":\"PAUSE_OPS\",\"label_key\":\"x.geste_deux\",\"priority\":100,\"situations\":[\"heat\"]}]";

        private static string Rangee(int index, string kind, string tranche) =>
            "{\"index\":" + index + ",\"kind\":\"" + kind + "\",\"situation_key\":\"\",\"geste_key\":\"\",\"priority\":10,\"source_text\":"
            + (tranche == null ? "null" : "\"" + tranche + "\"") + "}";

        private static string TroisRangees() =>
            Rangee(0, "AVANCEE", L0) + "," + Rangee(1, "AVANCEE", L1) + "," + Rangee(2, "AVANCEE", L2);

        private string Fiche(string vocabulaire) =>
            "{\"name\":\"Lt. Voss\",\"archetype\":\"COOK\",\"rule_count_band\":\"FEW\",\"script_source\":\"" + script.Replace("\n", "\\n") + "\","
            + "\"rule_vocabulary\":{" + vocabulaire + ",\"rules\":[" + rangees + "]}}";

        private static string Data(string json) => "{\"payload\":{\"data\":" + json + "}}";

        // ----- l'écouteur

        private string DemarrerLeBack()
        {
            LogAssert.ignoreFailingMessages = true;   // les autres lectures de la fiche prennent un 503
            var l = new TcpListener(IPAddress.Loopback, 0);
            l.Start();
            int port = ((IPEndPoint)l.LocalEndpoint).Port;
            l.Stop();
            ecouteur = new HttpListener();
            ecouteur.Prefixes.Add("http://127.0.0.1:" + port + "/");
            ecouteur.Start();
            Ecouter();
            return "http://127.0.0.1:" + port;
        }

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
                Ecouter();   // tout de suite : une réponse retenue (F10) ne doit pas bloquer les lectures suivantes
                string route = ctx.Request.HttpMethod + " " + ctx.Request.Url.AbsolutePath, corps;
                using (var lecteur = new StreamReader(ctx.Request.InputStream, System.Text.Encoding.UTF8)) corps = lecteur.ReadToEnd();
                int statut = 200;
                string reponse;
                switch (route)
                {
                    case "GET /v1/lieutenants": reponse = Data("{\"lieutenants\":[" + roster + "]}"); break;
                    case "GET /v1/lieutenants/lt-1":
                        lecturesDeA++;
                        lecturePermise.Wait(10000);
                        reponse = Data(Fiche(mots)); break;
                    case "GET /v1/lieutenants/sans-mots":
                        reponse = Data(Fiche(motsDuPremier ?? "\"phrase_key\":\"\",\"situations\":[],\"gestes\":[]")); break;
                    case "POST /v1/lieutenants/lt-1/behavior-script":
                        script = JsonUtility.FromJson<BehaviorScriptRequest>(corps).source;
                        lock (postes) postes.Add(script);
                        reponsePermise.Wait(10000);
                        reponse = Data("{\"attached\":true}"); break;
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

        private string[] Postes() { lock (postes) return postes.ToArray(); }

        // ----- l'écran

        private LieutenantScreenController Monter()
        {
            string url = DemarrerLeBack();
            var host = new GameObject("RegleHost", typeof(RectTransform), typeof(Canvas));
            montes.Add(host);
            var ctl = host.AddComponent<LieutenantScreenController>();
            ctl.enabled = false;   // pas de `Start` : il se connecterait
            ctl.SetBaseUrl(url);
            ctl.SetMountParent(host.transform);
            ctl.SetToken("jeton-de-test");
            return ctl;
        }

        private static IEnumerator Attendre(Func<bool> fini, string quoi)
        {
            float limite = Time.realtimeSinceStartup + 15f;
            while (!fini() && Time.realtimeSinceStartup < limite) yield return null;
            Assert.IsTrue(fini(), "délai dépassé : " + quoi);
            yield return null;
        }

        private static IEnumerator Ouvrir(LieutenantScreenController ctl)
        {
            ctl.OpenLieutenant("lt-1");
            yield return Attendre(() => ctl.CurrentBands != null, "la fiche lue");
        }

        private static Button Bouton(LieutenantScreenController ctl, string nom) =>
            ctl.GetComponentsInChildren<Button>().SingleOrDefault(b => b.name == "Action_" + nom);

        private static string[] Textes(LieutenantScreenController ctl, string nom) =>
            ctl.GetComponentsInChildren<TextMeshProUGUI>().Where(t => t.name == nom).Select(t => t.text).ToArray();

        private static string[] TousLesTextes(LieutenantScreenController ctl) =>
            ctl.GetComponentsInChildren<TextMeshProUGUI>().Select(t => t.text).ToArray();

        // ----- les gardes

        // TD-1356 (C4-5a) — un témoin par forme. Le catalogue sert une SENTINELLE : un site revenu au littéral rend le français et rougit.

        [Test]
        public void TD1356_REUSE_LesRaisonsDeGrisage_LisentLaCleDejaServie()
        {
            I18nCatalog.ChargerPourTest("en", new Dictionary<string, string>
            {
                { LieutenantScreenController.CleReaffectationTropTot, "§trop-tot" }, { HostBlocage.CleEquipePleine, "§complet" },
            });
            Assert.AreEqual("§trop-tot", LieutenantScreenController.PhraseDeIndisponibilite("ON_COOLDOWN", null));
            Assert.AreEqual("§complet", LieutenantScreenController.PhraseDeBlocage(BlocageRecrutement.EquipeComplete, null));
        }

        [UnityTest]
        public IEnumerator TD1356_De_LaConfirmationDeReaffectationEtLaSectionAutonomie_LisentFamilleBloc()
        {
            I18nCatalog.ChargerPourTest("en", new Dictionary<string, string>
            {
                { "famille.bloc.confirmer_la_reaffectation_son_anciennete_repart_de_zero_et_il_lui_faudra_le_temps_de_s_installer", "§confirmer" },
                { "famille.bloc.installation_prevue", "§installation " }, { "famille.bloc.anciennete_perdue", "§anciennete " },
                { "famille.bloc.rendement_perdu", "§rendement " }, { "famille.bloc.autonomie", "§autonomie" },
            });
            LieutenantScreenController ctl = Monter();
            yield return Ouvrir(ctl);

            ctl.OpenReassign();
            List<string> lignes = ctl.LignesDeReaffectationRendues;
            Assert.GreaterOrEqual(lignes.Count, 4, "le bloc de confirmation est rendu");
            Assert.AreEqual("§confirmer", lignes[0]);
            StringAssert.StartsWith("§installation ", lignes[1]);
            StringAssert.StartsWith("§anciennete ", lignes[2]);
            StringAssert.StartsWith("§rendement ", lignes[3]);
            CollectionAssert.Contains(ctl.GetComponentsInChildren<TextMeshProUGUI>(true).Select(t => t.text).ToArray(), "§autonomie");
        }

        [Test]
        public void TD1356_Gabarit_LaZoneDUnPair_LitFamilleRegle()
        {
            I18nCatalog.ChargerPourTest("en", new Dictionary<string, string> { { "famille.regle.dans_ma_zone", "§zone" } });
            Assert.AreEqual("§zone", RuleModel.MotDeLaZone("same_district"));
        }

        [UnityTest]
        public IEnumerator F1_DeuxEntreesInventees_SeVoient()
        {
            LieutenantScreenController ctl = Monter();
            yield return Ouvrir(ctl);

            Assert.IsTrue(ctl.FeuilleDeRegleVisible);
            CollectionAssert.IsSubsetOf(new[] { "Quand", "§situation-un", ",", "§geste-un", "." }, TousLesTextes(ctl));
            CollectionAssert.Contains(TousLesTextes(ctl), "Quand §situation-deux, §geste-deux.", "la 2ᵉ paire, en option");
            Assert.IsTrue(Bouton(ctl, "feuille_option_heat").interactable, "le geste requis est au brouillon");
            Assert.IsNull(Bouton(ctl, "valider"), "le chemin joueur ne montre pas l'éditeur");

            Bouton(ctl, "feuille_avancee").onClick.Invoke();
            yield return null;
            Assert.IsNotNull(Bouton(ctl, "valider"), "« Écrire une règle avancée » le rend");

            Bouton(ctl, "feuille_option_heat").onClick.Invoke();
            yield return null;
            Bouton(ctl, "feuille_attacher").onClick.Invoke();
            yield return Attendre(() => Postes().Length == 1, "l'attache");
            Assert.AreEqual(Phrase1 + "\nWHEN EVENT(heat,>=,0.5) THEN PAUSE_OPS @100;", Postes()[0], "les deux phrases en UN attachement");
            yield return Attendre(() => !ctl.GesteDeRegleEnCours && Textes(ctl, "RegleRetour").Length == 1, "le retour");
        }

        [UnityTest]
        public IEnumerator F2_SansMots_PasDeFeuille()
        {
            mots = "\"phrase_key\":\"\",\"situations\":[],\"gestes\":[]";
            LieutenantScreenController ctl = Monter();
            yield return Ouvrir(ctl);

            Assert.IsFalse(ctl.FeuilleDeRegleVisible);
            Assert.IsNotNull(Bouton(ctl, "valider"), "l'éditeur reste le seul chemin");
        }

        [UnityTest]
        public IEnumerator F3_LesTroisChemins_PartentDuScriptServi()
        {
            script = Servi;
            rangees = TroisRangees();
            LieutenantScreenController ctl = Monter();
            yield return Ouvrir(ctl);

            // la feuille
            Bouton(ctl, "feuille_ajouter").onClick.Invoke();
            yield return null;
            Bouton(ctl, "feuille_attacher").onClick.Invoke();
            yield return Attendre(() => Postes().Length == 1, "la feuille");
            Assert.AreEqual(Servi + "\n" + Phrase1, Postes()[0]);
            yield return Attendre(() => !ctl.GesteDeRegleEnCours && Textes(ctl, "RegleRetour").Length == 1, "le retour");

            // l'éditeur avancé
            script = Servi;
            ctl.SetRules(new List<RuleRow> { new RuleRow("STATE", "cook_idle", "=", "true", "EXECUTE_DEFAULT", 50) });
            yield return ctl.AttachRules();
            Assert.AreEqual(Servi + "\n" + Phrase1, Postes()[1]);

            // la sortie du mode ordre : la règle semée ne part pas
            script = Servi;
            ctl.OuvrirModeOrdre();
            Assert.AreEqual(1, ctl.Rules.Count);
            ctl.OuvrirModeOrdre();
            Assert.AreEqual(0, ctl.Rules.Count);
            yield return ctl.AttachRules();
            Assert.AreEqual(2, Postes().Length, "éditeur vide : rien n'est posté");
        }

        [UnityTest]
        public IEnumerator F4_RangeesSansTexte_UnSeulAvertissement()
        {
            script = L1;
            rangees = Rangee(0, "ORPHELINE", null) + "," + Rangee(1, "AVANCEE", null);
            LieutenantScreenController ctl = Monter();
            yield return Ouvrir(ctl);

            string[] avertis = Textes(ctl, "RegleAvertissement");
            Assert.AreEqual(1, avertis.Length);
            StringAssert.Contains("n°1 ", avertis[0]);
            Assert.IsFalse(Bouton(ctl, "feuille_retirer_0").interactable);
            Assert.IsFalse(Bouton(ctl, "feuille_retirer_1").interactable);
            Bouton(ctl, "feuille_ajouter").onClick.Invoke();
            yield return null;
            Assert.IsTrue(Bouton(ctl, "feuille_attacher").interactable);
            yield return ctl.AttacherLaPhrase();
            Assert.AreEqual(L1 + "\n" + Phrase1, Postes().Single(), "la rangée sans texte mais dans le script est gardée verbatim");
        }

        [UnityTest]
        public IEnumerator F5_DeuxAttaches_LaRegleNeuveUneFois()
        {
            script = Servi;
            LieutenantScreenController ctl = Monter();
            yield return Ouvrir(ctl);

            ctl.SetRules(new List<RuleRow> { new RuleRow("STATE", "cook_idle", "=", "true", "EXECUTE_DEFAULT", 50) });
            yield return ctl.AttachRules();
            yield return ctl.AttachRules();
            Assert.AreEqual(Servi + "\n" + Phrase1, Postes().Single());
        }

        [UnityTest]
        public IEnumerator F9_UneRegleDejaServie_NEstJamaisJointe()
        {
            const string option = "WHEN EVENT(heat,>=,0.50) THEN PAUSE_OPS @100;";
            script = Phrase1;
            LieutenantScreenController ctl = Monter();
            yield return Ouvrir(ctl);

            // l'éditeur avancé, « == » contre le « = » servi
            ctl.SetRules(new List<RuleRow> { new RuleRow("STATE", "cook_idle", "==", "true", "EXECUTE_DEFAULT", 50) });
            yield return ctl.AttachRules();
            Assert.IsEmpty(Postes(), "que des doublons : rien n'est posté");
            Assert.IsEmpty(ctl.Rules, "la règle déjà au script quitte l'éditeur");

            // un doublon et une neuve
            ctl.SetRules(new List<RuleRow>
            {
                new RuleRow("STATE", "cook_idle", "==", "true", "EXECUTE_DEFAULT", 50),
                new RuleRow("STATE", "cook_idle", "==", "false", "PAUSE_OPS", 10),
            });
            yield return ctl.AttachRules();
            Assert.AreEqual(Phrase1 + "\nWHEN STATE(cook_idle,==,false) THEN PAUSE_OPS @10;", Postes().Single());

            // la feuille, périmée : la carte chaleur a écrit l'option ailleurs, les rangées lues ne la montrent pas
            script = option;
            Bouton(ctl, "feuille_option_heat").onClick.Invoke();
            yield return null;
            yield return ctl.AttacherLaPhrase();
            Assert.AreEqual(option + "\n" + Phrase1, Postes()[1]);
        }

        [UnityTest]
        public IEnumerator F10_LaReponsePourA_NeSAffichePasSurB()
        {
            int budgetLu = 0;
            LieutenantScreenController ctl = Monter();
            ctl.LectureHostEligibilite = (ok, echec) => { budgetLu++; return Enumerable.Empty<object>().GetEnumerator(); };
            yield return Ouvrir(ctl);

            reponsePermise.Reset();
            ctl.SetRules(new List<RuleRow> { new RuleRow("STATE", "cook_idle", "=", "false", "PAUSE_OPS", 10) });
            ctl.StartCoroutine(ctl.AttachRules());
            yield return Attendre(() => Postes().Length == 1, "le POST parti");
            motsDuPremier = mots;
            ctl.OpenLieutenant("sans-mots");   // B
            yield return null;
            int avant = budgetLu;
            reponsePermise.Set();
            yield return Attendre(() => !ctl.GesteDeRegleEnCours, "la réponse de A");

            Assert.IsEmpty(ctl.Rules, "la règle de A ne reste pas dans l'éditeur");
            Assert.AreNotEqual("Attaché ✓", ctl.LastOutcome);
            Assert.Greater(budgetLu, avant, "le budget est au joueur : relu");

            // et la phrase de la feuille
            ctl.OpenLieutenant("lt-1");
            script = "";
            yield return Attendre(() => Bouton(ctl, "feuille_attacher") != null, "la feuille de A");
            reponsePermise.Reset();
            ctl.StartCoroutine(ctl.AttacherLaPhrase());
            yield return Attendre(() => Postes().Length == 2, "le 2ᵉ POST parti");
            ctl.OpenLieutenant("sans-mots");
            reponsePermise.Set();
            yield return Attendre(() => !ctl.GesteDeRegleEnCours && Bouton(ctl, "feuille_attacher") != null, "la réponse de A, la fiche de B lue");
            Assert.IsEmpty(Textes(ctl, "RegleRetour"), "B ne dit pas « C'est pris »");
            Assert.IsNotNull(Bouton(ctl, "feuille_attacher"), "le composeur de B reste");
        }

        [UnityTest]
        public IEnumerator F11_LaLectureDeA_ArriveeTard_NeRemplacePasB()
        {
            LieutenantScreenController ctl = Monter();
            lecturePermise.Reset();
            ctl.OpenLieutenant("lt-1");
            yield return Attendre(() => lecturesDeA == 1, "la lecture de A partie");
            ctl.OpenLieutenant("sans-mots");   // B : aucun mot, pas de feuille
            yield return Attendre(() => ctl.CurrentBands != null, "la fiche de B");

            lecturePermise.Set();
            yield return new WaitForSecondsRealtime(1f);
            Assert.AreEqual("", ctl.CurrentBands.rule_vocabulary.phrase_key, "les bandes de B restent");
            Assert.IsFalse(ctl.FeuilleDeRegleVisible, "pas la feuille de A sur B");
        }

        [UnityTest]
        public IEnumerator F12_DeuxJumellesStockees_RetirerEnOteUne()
        {
            script = Phrase1 + "\n" + Phrase1;
            rangees = Rangee(0, "PHRASE", null) + "," + Rangee(1, "PHRASE", null);
            LieutenantScreenController ctl = Monter();
            yield return Ouvrir(ctl);
            Assert.IsTrue(Bouton(ctl, "feuille_retirer_0").interactable);
            Assert.IsTrue(Bouton(ctl, "feuille_retirer_1").interactable);

            Bouton(ctl, "feuille_retirer_1").GetComponent<MafiaCleanCity.Shell.LongPressButton>().SimulateShortTap();
            yield return null;
            TMPro.TMP_InputField champ = SaisieDeRetrait(ctl);
            Assert.IsNotNull(champ, "une seule saisie, celle de la rangée touchée");
            champ.onSubmit.Invoke("RETIRER");
            yield return Attendre(() => Postes().Length == 1 && !ctl.GesteDeRegleEnCours, "le retrait");
            Assert.AreEqual(Phrase1 + "\n", Postes().Single(), "une des deux reste");
        }

        [UnityTest]
        public IEnumerator F6_Retirer_OteLaSeuleTranche()
        {
            script = Servi;
            rangees = TroisRangees();
            LieutenantScreenController ctl = Monter();
            yield return Ouvrir(ctl);

            Assert.IsTrue(Bouton(ctl, "feuille_retirer_1").interactable);
            Assert.IsNotNull(Bouton(ctl, "feuille_retirer_1").GetComponent<MafiaCleanCity.Shell.LongPressButton>(), "appui long");
            yield return ctl.RetirerLaRegle(L1);
            Assert.AreEqual(L0 + "\n\n" + L2, Postes().Single());
        }

        private static TMPro.TMP_InputField SaisieDeRetrait(LieutenantScreenController ctl) =>
            ctl.GetComponentsInChildren<TMPro.TMP_InputField>().SingleOrDefault(c => c.name == "RegleSaisieDeRetrait");

        [UnityTest]
        public IEnumerator F8_Retirer_AppuiCourt_PuisMotTape()
        {
            script = Servi;
            rangees = TroisRangees();
            LieutenantScreenController ctl = Monter();
            yield return Ouvrir(ctl);
            Assert.IsNull(SaisieDeRetrait(ctl), "rien n'est ouvert au repos");
            Assert.IsFalse(ctl.ConfirmerLeRetraitParSaisie(L1, "RETIRER"), "aucune saisie ouverte : rien");

            Bouton(ctl, "feuille_retirer_1").GetComponent<MafiaCleanCity.Shell.LongPressButton>().SimulateShortTap();
            yield return null;
            Assert.IsEmpty(Postes(), "un appui court ne retire jamais");
            TMPro.TMP_InputField champ = SaisieDeRetrait(ctl);
            Assert.IsNotNull(champ, "la saisie");
            Assert.AreEqual("tapez RETIRER", ((TMPro.TextMeshProUGUI)champ.placeholder).text);

            champ.onSubmit.Invoke("retire");
            yield return null;
            Assert.IsEmpty(Postes(), "un autre mot ne retire rien");

            champ.onSubmit.Invoke(" retirer ");
            yield return Attendre(() => Postes().Length == 1 && !ctl.GesteDeRegleEnCours, "le retrait");
            Assert.AreEqual(L0 + "\n\n" + L2, Postes().Single());
        }

        [UnityTest]
        public IEnumerator F7_LAccueil_OuvreLePremierSansRegleQuiADesMots()
        {
            roster = "{\"lieutenant_id\":\"sans-mots\",\"archetype\":\"SECURITY\",\"rule_count_band\":\"NONE\"},"
                   + "{\"lieutenant_id\":\"lt-1\",\"archetype\":\"COOK\",\"rule_count_band\":\"NONE\"}";
            LieutenantScreenController ctl = Monter();
            yield return ctl.RefreshRoster();
            ctl.OuvrirLaFeuilleDeRegle();
            yield return Attendre(() => ctl.FeuilleDeRegleVisible, "la feuille");
            Assert.AreEqual("lt-1", ctl.LastRecruitedId);
        }
    }
}
