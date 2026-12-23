using System.Collections;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using MafiaCleanCity.CityMap;                 // AuthClient
using MafiaCleanCity.Operational;
using MafiaCleanCity.Operational.Lieutenant;
using MafiaCleanCity.Tests;                   // SeederSupport.SafeCallsign
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Operational.Tests
{
    /// <summary>Un navigateur de shell qui monte le locataire et lui remet le jeton, comme `AppShell`.</summary>
    internal class NavigateurDeGrosBras : MonoBehaviour, MafiaCleanCity.Shell.IShellNavigator
    {
        public string Jeton;
        public T MonterLocataireEnSurimpression<T>() where T : MonoBehaviour, MafiaCleanCity.Shell.IShellTenant
        {
            var hote = new GameObject("Hote_" + typeof(T).Name, typeof(RectTransform));
            hote.transform.SetParent(transform, false);
            T t = hote.AddComponent<T>();
            t.SetMountParent(transform);
            if (!string.IsNullOrEmpty(Jeton)) t.SetToken(Jeton);
            return t;
        }
    }

    /// <summary>« Dire comment agir », lot A (design 2026-12-23 §1) : un joueur peut recruter un gros bras, donc envoyer quelqu'un.
    /// Sans pile : le sélecteur, le rôle posé depuis ㉙, l'éditeur de règles absent, le sous-titre absent.</summary>
    [Category("GrosBras")]
    public class GrosBrasRecrutablePlayModeTests
    {
        private const string SousTitre = "On choisit une famille, on choisit qui y envoyer. On saura demain.";
        private GameObject racine;

        [SetUp]
        public void Monter() => racine = new GameObject("BancGrosBras", typeof(RectTransform), typeof(Canvas));

        [TearDown]
        public void Demonter()
        {
            Object.DestroyImmediate(racine);
            GameObject reste = GameObject.Find("ConflitRoot");
            while (reste != null) { Object.DestroyImmediate(reste); reste = GameObject.Find("ConflitRoot"); }
            MafiaCleanCity.I18n.I18nCatalog.Oublier();
        }

        private T Poser<T>(string nom) where T : MonoBehaviour
        {
            var hote = new GameObject(nom, typeof(RectTransform));
            hote.transform.SetParent(racine.transform, false);
            return hote.AddComponent<T>();
        }

        /// <summary>La Famille SANS `Start` (qui lancerait la connexion) : désactivée avant sa première frame.</summary>
        private LieutenantScreenController Famille()
        {
            var ecran = Poser<LieutenantScreenController>("Famille");
            ecran.enabled = false;
            ecran.ClearRules();   // construit l'écran
            return ecran;
        }

        private Button Bouton(string nom) => racine.GetComponentsInChildren<Button>(true).Single(b => b.name == nom);

        /// <summary>Ce qu'un doigt atteint : actif, et aucun `CanvasGroup` au-dessus qui cache ou coupe les clics.</summary>
        private static bool Atteignable(Button b) =>
            b.gameObject.activeInHierarchy && b.GetComponentsInParent<CanvasGroup>(true).All(g => g.alpha > 0f && g.blocksRaycasts && g.interactable);

        [UnityTest]
        public IEnumerator A1_LeSelecteur_PasseParLeGrosBras_EtRevientAuCuisinier()
        {
            var ecran = Famille();
            ecran.BasculerRecrutement();
            yield return null;
            Assert.AreEqual("COOK", ecran.PickedArchetype, "précondition");

            var vus = new System.Collections.Generic.List<string>();
            for (int i = 0; i < 7; i++) { Bouton("Cycle_Archetype").onClick.Invoke(); vus.Add(ecran.PickedArchetype); }

            CollectionAssert.AreEqual(new[] { "SECURITY", "BOOKKEEPER", "LOGISTICS", "LAUNDERING", "DISTRIBUTION", "MUSCLE", "COOK" }, vus);
            Assert.AreEqual(6, RuleModel.Archetypes.Length, "la liste du rôle pair des règles ne bouge pas");
        }

        private static LieutenantRowDto Ligne(string archetype) => new LieutenantRowDto
        {
            lieutenant_id = "00000000-0000-4000-8000-000000000000", name = "Lt. Test", archetype = archetype,
            op_state_band = "IDLE", rule_count_band = "NONE", tenure_bucket = "FRESH",
        };

        private static void Rendre(ConflitScreenController ecran, params string[] roles) => ecran.RendrePourTest(
            new GetLieutenantsResponseDto { lieutenants = roles.Select(Ligne).ToArray() },
            new GetEngagementsResponseDto { engagements = new EngagementDto[0] });

        [UnityTest]
        public IEnumerator A3_DepuisLeConflit_LeGrosBrasEstChoisi_DepuisLaFamille_LeCuisinier()
        {
            var nav = Poser<NavigateurDeGrosBras>("Navigateur");
            var conflit = Poser<ConflitScreenController>("Conflit");
            conflit.enabled = false;
            Rendre(conflit, "COOK");
            yield return null;

            conflit.OuvrirRecrutement();
            LieutenantScreenController ouverte = conflit.DernierRecrutementOuvert;
            Assert.IsTrue(ouverte != null, "la Famille est montée");
            ouverte.enabled = false;   // avant sa première frame : pas de connexion
            Assert.AreEqual("MUSCLE", ouverte.PickedArchetype);
            Assert.IsTrue(ouverte.RecrutementDeplie);
            Object.DestroyImmediate(ouverte.gameObject);

            var directe = Famille();
            directe.BasculerRecrutement();
            Assert.AreEqual("COOK", directe.PickedArchetype, "ouvert depuis la Famille : rien n'est changé");
            Object.DestroyImmediate(nav.gameObject);
        }

        private static LieutenantBands Bandes(string archetype) => new LieutenantBands
        {
            name = "Lt. Test", archetype = archetype, granted_role = "executor", mode = "delegated", op_state_band = "IDLE", rule_count_band = "NONE",
            tenure_bucket = "FRESH", script_revision_cost = "COST_1", reassignment_disruption = "DISRUPT_SHORT", role_efficiency_bonus = "BONUS_NONE",
            reassign_availability = "AVAILABLE", drift_phase = "ALIGNED", script_source = "",
            standing_order = new StandingOrderBandDto { freshness = "NONE" },
        };

        [UnityTest]
        public IEnumerator A4_UnGrosBras_NAPasDEditeurDeRegles_UnGardienSi()
        {
            var ecran = Famille();
            ecran.OpenLieutenant("lt-test");   // non authentifié : aucun réseau
            string[] gestes = { "Action_attacher", "Action_ajouter_une_regle", "Action_donner_un_ordre" };

            // Contrôle d'abord, puis le gros bras, puis le retour : le même écran réévalue à chaque lecture des bandes.
            foreach (string role in new[] { "SECURITY", "MUSCLE", "SECURITY" })
            {
                ecran.RendreBandesPourTest(Bandes(role));
                yield return null;
                foreach (string nom in gestes)
                    Assert.AreEqual(role != "MUSCLE", Atteignable(Bouton(nom)), $"{role} : {nom}");
            }
        }

        /// <summary>Ouvrir un gros bras APRÈS un cuisinier, sans que ses bandes soient arrivées (ou si leur lecture échoue) : l'éditeur
        /// du précédent ne reste pas sous le doigt.</summary>
        [UnityTest]
        public IEnumerator A4bis_AvantLesBandes_LeRosterSuffit()
        {
            var ecran = Famille();
            ecran.RendreRosterDepuis(new[] { Rang("lt-cuisinier", "COOK"), Rang("lt-gros-bras", "MUSCLE") });
            ecran.OpenLieutenant("lt-cuisinier");
            ecran.RendreBandesPourTest(Bandes("COOK"));
            yield return null;
            Assert.IsTrue(Atteignable(Bouton("Action_attacher")), "contrôle : le cuisinier a son éditeur");

            ecran.OpenLieutenant("lt-gros-bras");   // aucune bande neuve : `CurrentBands` est encore celui du cuisinier
            yield return null;
            Assert.AreEqual("COOK", ecran.CurrentArchetype, "précondition : la fenêtre que ce test garde");
            Assert.IsFalse(Atteignable(Bouton("Action_attacher")));
            Assert.IsFalse(Atteignable(Bouton("Action_donner_un_ordre")));
        }

        private static RosterRow Rang(string id, string role) => new RosterRow
        {
            lieutenant_id = id, name = id, archetype = role, op_state_band = "IDLE", rule_count_band = "NONE", tenure_bucket = "FRESH",
        };

        [UnityTest]
        public IEnumerator A5_SansGrosBras_LeSousTitreEstAbsent_AvecUn_Present()
        {
            var conflit = Poser<ConflitScreenController>("Conflit");
            conflit.enabled = false;
            // L'ordre compte : présent puis absent attrape un sous-titre décidé sur le chargement PRÉCÉDENT.
            foreach (bool avec in new[] { true, false, true })
            {
                Rendre(conflit, avec ? "MUSCLE" : "COOK");
                yield return null;
                TextMeshProUGUI st = GameObject.Find("ConflitRoot").GetComponentsInChildren<TextMeshProUGUI>(true)
                    .Single(t => t.name == "SousTitre" && t.transform.parent.name == "Contenu");
                Assert.AreEqual(avec ? SousTitre : "", st.text.Trim());
                if (avec) CollectionAssert.Contains(conflit.RenderedTexts, SousTitre);
                else CollectionAssert.DoesNotContain(conflit.RenderedTexts, SousTitre);
            }
        }
    }

    /// <summary>A-2 sur la pile, PAR LES BOUTONS : compte neuf → ㉙ → « Recruter un nouveau lieutenant » → le bouton de recrutement du
    /// panneau → la liste servie compte un gros bras → ㉙ rechargé le propose et les familles se choisissent. Un `client.Recruit("MUSCLE")`
    /// direct ne prouverait rien : c'est ainsi que le trou est passé (`ConflitReel`).</summary>
    [Category("RecrueReelle")]
    public class GrosBrasReelPlayModeTests
    {
        private static string BaseUrl => MafiaCleanCity.AdresseDuBack.Url;
        private static int callsignSeq;
        private GameObject racine;
        private string token;

        [UnityTearDown]
        public IEnumerator FermerLaSession()
        {
            if (racine != null) Object.DestroyImmediate(racine);
            GameObject reste = GameObject.Find("ConflitRoot");
            while (reste != null) { Object.DestroyImmediate(reste); reste = GameObject.Find("ConflitRoot"); }
            MafiaCleanCity.I18n.I18nCatalog.Oublier();
            if (string.IsNullOrEmpty(token)) yield break;
            using (var req = new UnityEngine.Networking.UnityWebRequest(BaseUrl + "/v1/session/close", "POST"))
            {
                req.uploadHandler = new UnityEngine.Networking.UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes("{}"));
                req.downloadHandler = new UnityEngine.Networking.DownloadHandlerBuffer();
                req.SetRequestHeader("Content-Type", "application/json");
                MafiaCleanCity.ClientHttp.Authentifier(req, token);
                MafiaCleanCity.ClientHttp.Idempotent(req);
                yield return req.SendWebRequest();
            }
            token = null;
        }

        private static IEnumerator Attendre(System.Func<bool> fait, string quoi)
        {
            float fin = Time.realtimeSinceStartup + 20f;
            while (!fait() && Time.realtimeSinceStartup < fin) yield return null;
            Assert.IsTrue(fait(), "jamais arrivé : " + quoi);
        }

        [UnityTest]
        public IEnumerator A2_UnCompteNeuf_RecruteUnGrosBras_ParLesBoutons()
        {
            string err = null;
            yield return new AuthClient { BaseUrl = BaseUrl }.SignUp(SeederSupport.SafeCallsign("grosbras", ref callsignSeq),
                "screen-grosbras-pw", t => token = t, e => err = e);
            Assert.IsNull(err, "signup refusé");
            bool ouverte = false;
            yield return new MafiaCleanCity.Shell.SessionClient { BaseUrl = BaseUrl }.OpenSession(token, "gros-bras-1.0.0",
                _ => ouverte = true, (c, m) => err = $"session/open {c} {m}");
            Assert.IsTrue(ouverte, err);

            racine = new GameObject("BancGrosBras", typeof(RectTransform), typeof(Canvas));
            var nav = racine.AddComponent<NavigateurDeGrosBras>();
            nav.Jeton = token;
            var hote = new GameObject("Conflit", typeof(RectTransform));
            hote.transform.SetParent(racine.transform, false);
            var conflit = hote.AddComponent<ConflitScreenController>();
            conflit.SetToken(token);
            yield return conflit.Charger();
            Assert.AreEqual(0, conflit.MuscleLieutenants.Count, "précondition : un compte neuf n'a pas de gros bras");

            GameObject.Find("Recruter").GetComponent<Button>().onClick.Invoke();
            LieutenantScreenController famille = conflit.DernierRecrutementOuvert;
            Assert.IsTrue(famille != null, "la Famille est montée");
            yield return null;
            Button recruter = null;
            yield return Attendre(() => (recruter = famille.GetComponentsInChildren<Button>(true)
                    .FirstOrDefault(b => b.name == "Action_recruter") ?? racine.GetComponentsInChildren<Button>(true)
                    .FirstOrDefault(b => b.name == "Action_recruter")) != null && recruter.interactable, "le bouton de recrutement");
            recruter.onClick.Invoke();
            yield return Attendre(() => !string.IsNullOrEmpty(famille.LastRecruitedId), "le recrutement");

            RosterRow[] liste = null;
            yield return new LieutenantClient { BaseUrl = BaseUrl }.ListLieutenants(token, r => liste = r, (c, m) => err = $"GET {c} {m}");
            Assert.IsNotNull(liste, err);
            Assert.AreEqual(1, liste.Count(l => l.archetype == "MUSCLE"), "la liste servie compte un gros bras");

            Object.DestroyImmediate(famille.gameObject);   // le retour
            yield return conflit.Charger();
            yield return null;
            Assert.AreEqual(1, conflit.MuscleLieutenants.Count);
            Assert.IsTrue(GameObject.Find("ConflitRoot").transform.Find("Corps/Contenu/Table/Famille_coil").TryGetComponent<Button>(out _),
                "les familles se choisissent");
        }
    }
}
