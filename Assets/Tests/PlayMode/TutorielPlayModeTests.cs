using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using MafiaCleanCity.I18n;
using MafiaCleanCity.Onboarding;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.CityMap.Tests
{
    // ㉕ LA PREMIÈRE FOIS (23/09, atelier 33 `ecrans-brennar-25-tutoriel.html`) — trois défauts mesurés par l'atelier :
    //   U1  le TEXTE servi du tutoriel, jamais son identifiant (D10-h close, back 4a922bc9 : `next_tutorial_id` EST la clé)
    //   U2  `next_tutorial_id` null ≠ « fini » : un éligible NON VU se montre (C10, 26/09) ; « tout vu » SEULEMENT si plus rien
    //       n'est éligible ; « rien de nouveau pour aujourd’hui » quand tous les éligibles sont vus
    //   U4  ㉕ T1 (atelier D37, SERVIE depuis 256de0f8) : le préparé n'ouvre JAMAIS sur un nom ; la valeur D37 se lit telle quelle, un nom
    //       servi ne s'y écrit pas, non servie ⇒ le repli D37 (le pont TD-763 des formes nommées d'avant est retiré, 6b6d0eaa)
    //   U5  TD-761 fermée : `onboarding_preseed_params.nom` (forme G, présence lue dans le corps brut) remplit {nom} ; `{}` ⇒ rien
    //   U3  la bascule « On vous explique encore » dans le sens du JOUEUR, test de VALEUR sur les DEUX états : allumée ⇔ opt-out faux,
    //       et le toucher envoie l'opt-out inverse
    [Category("Tutoriel")]
    public class TutorielPlayModeTests
    {
        private readonly List<GameObject> montes = new List<GameObject>();

        [TearDown]
        public void TearDown()
        {
            I18nCatalog.Oublier();
            foreach (GameObject g in montes) if (g != null) Object.DestroyImmediate(g);
            montes.Clear();
        }

        private TutorialScreenController Ecran(TutorielData e)
        {
            var go = new GameObject("Tutoriel", typeof(RectTransform));
            montes.Add(go);
            var ecran = go.AddComponent<TutorialScreenController>();
            ecran.RendrePourTest(e);
            return ecran;
        }

        private static string[] Textes(Component c) =>
            c.GetComponentsInChildren<TextMeshProUGUI>(true).Select(t => t.text).ToArray();

        [Test]
        public void U1_LeTexteServi_JamaisLIdentifiant()
        {
            const string id = "tutorial.queue_runs_dry";
            I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string>
                { { id, "La file est vide. Rien n’attend votre décision : la ville tourne sans vous." } });
            Assert.AreEqual("La file est vide. Rien n’attend votre décision : la ville tourne sans vous.",
                TutorialScreenController.TexteDuTutoriel(id), "la clé servie EST l'identifiant");
            TutorialScreenController e = Ecran(new TutorielData
                { next_tutorial_id = id, eligible_tutorial_ids = new[] { id }, shown_tutorial_ids = new string[0] });
            string[] t = Textes(e);
            CollectionAssert.Contains(t, "La file est vide. Rien n’attend votre décision : la ville tourne sans vous.");
            Assert.IsFalse(t.Any(x => x.Contains(id)), "l'IDENTIFIANT n'atteint jamais l'écran : " + string.Join(" · ", t));
            Assert.IsFalse(t.Any(x => x.Contains("pas encore écrit")), "plus de note « texte pas encore écrit » (D10-h close)");
            I18nCatalog.Oublier();
            Assert.AreEqual("—", TutorialScreenController.TexteDuTutoriel(id), "clé non servie : un tiret, jamais l'identifiant");
            Assert.AreEqual("—", TutorialScreenController.TexteDuTutoriel(null));
        }

        /// <summary>D-2 et D-3 (lot D de `geste-visible`) : depuis le menu Plus (aucun `PoserSurLAccueil`), le voile reste plein et la plaque n'ajoute ni fond ni marge ; les textes
        /// et le bouton sont ses descendants, là comme sur l'Accueil. D-3 est rouge avant le lot à la lecture (pas de `Plaque`) ; D-2 en est le contrôle.</summary>
        [Test]
        public void D2_D3_LaPlaque_SansEffetDepuisPlus_PorteLesTextesEtLeBouton()
        {
            const string carte = "tutorial.city_map_heat_intro";
            I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string> { { carte, "La carte montre la chaleur par îlot." } });
            TutorialScreenController e = Ecran(new TutorielData
                { next_tutorial_id = carte, eligible_tutorial_ids = new[] { carte }, shown_tutorial_ids = new string[0] });

            Assert.AreEqual(1f, e.GetComponent<Image>().color.a, "D-2 : depuis Plus, le voile est plein");
            Transform plaque = e.transform.Find("Plaque");
            Assert.IsNotNull(plaque);
            Assert.IsNull(plaque.GetComponent<Image>(), "D-2 : aucun fond ajouté");
            Assert.AreEqual(0, plaque.GetComponent<VerticalLayoutGroup>().padding.horizontal + plaque.GetComponent<VerticalLayoutGroup>().padding.vertical, "D-2 : aucune marge ajoutée");

            void Descendants()
            {
                TextMeshProUGUI[] textes = e.GetComponentsInChildren<TextMeshProUGUI>(true);
                Assert.Greater(textes.Length, 3, "anti-vacuité : titre, texte, bouton, bascule");
                Assert.IsTrue(textes.All(x => x.transform.IsChildOf(plaque)), "D-3 : tout texte est sur la plaque");
                Assert.IsTrue(e.GetComponentsInChildren<Transform>(true).First(x => x.name == "B_Compris").IsChildOf(plaque), "D-3 : « Compris » aussi");
            }
            Descendants();

            e.PoserSurLAccueil();
            Assert.That(e.GetComponent<Image>().color.a, Is.GreaterThan(0f).And.LessThan(1f));
            Assert.AreEqual(1f, plaque.GetComponent<Image>().color.a);
            Descendants();
        }

        [Test]
        public void U2_NullNeVeutPasDireFini()
        {
            Assert.AreEqual("Vous avez tout vu.", TutorialScreenController.PhraseSansSuivant(new string[0]),
                "plus rien d'éligible : tout vu");
            Assert.AreEqual("Rien de nouveau pour aujourd’hui.",
                TutorialScreenController.PhraseSansSuivant(new[] { "tutorial.exception_card.onboarding_preseed" }),
                "1ʳᵉ session avant la première décision, ou plafond d'un par session : rien de nouveau POUR AUJOURD’HUI");
            // C10 (26/09) — `next` null, UN éligible jamais vu : « Rien de nouveau » serait faux à vie. L'écran montre l'éligible non vu,
            // par son TEXTE servi (un tutoriel NON nommé ; le preseed, nommé, est U4).
            const string preseed = "tutorial.exception_card.onboarding_preseed";
            const string carte = "tutorial.city_map_heat_intro";
            I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string> { { carte, "La carte montre la chaleur par îlot." } });
            TutorialScreenController e = Ecran(new TutorielData
            {
                next_tutorial_id = "", eligible_tutorial_ids = new[] { carte }, shown_tutorial_ids = new string[0],
            });
            string[] t = Textes(e);
            Assert.IsFalse(t.Contains("Vous avez tout vu."), "le joueur neuf ne lit pas « tout vu » avant d'avoir rien vu");
            Assert.IsFalse(t.Contains("Rien de nouveau pour aujourd’hui."), "C10 : ni « rien de nouveau » — un éligible l'attend");
            CollectionAssert.Contains(t, "La carte montre la chaleur par îlot.", "l'éligible non vu, par son texte servi");
            CollectionAssert.Contains(t, "Une première leçon vous attend.", "table 63 v2 : le joueur neuf lit la tête de sa première leçon");
            Assert.IsFalse(t.Any(x => x.Contains(carte)), "jamais l'identifiant");
            Assert.AreEqual(preseed, TutorialScreenController.PremierEligibleNonVu(new[] { preseed }, new string[0]));

            // tous les éligibles déjà vus (le plafond d'un par session) : alors seulement, « rien de nouveau pour aujourd’hui »
            Assert.IsNull(TutorialScreenController.PremierEligibleNonVu(new[] { preseed }, new[] { preseed }));
            string[] vus = Textes(Ecran(new TutorielData
            {
                next_tutorial_id = "", eligible_tutorial_ids = new[] { preseed }, shown_tutorial_ids = new[] { preseed },
            }));
            CollectionAssert.Contains(vus, "Rien de nouveau pour aujourd’hui.");
        }

        private const string D37 = "Cuisson du soir bloquée : plus de Pyralin au labo. Il en faut avant de rallumer.";

        [Test]
        public void U4_LePrepare_NOuvreJamaisSurUnNom()
        {
            // T1 (atelier D37, table 64 @8d9b9e3a) : la valeur n'a PLUS de nom — SERVIE telle quelle par le back depuis le lot i18n 3
            // (256de0f8, fr et en, mesuré à la source). Le pont TD-763 qui réécrivait les formes nommées d'avant est retiré (6b6d0eaa) :
            // ce test ne les injecte plus, il tient la valeur servie et le repli.
            const string preseed = "tutorial.exception_card.onboarding_preseed";
            Assert.IsTrue(TutorialScreenController.EstNomme(preseed));
            Assert.IsFalse(TutorialScreenController.EstNomme("tutorial.city_map_heat_intro"));

            I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string> { { preseed, D37 } });
            Assert.AreEqual(D37, TutorialScreenController.TexteDuTutoriel(preseed), "la valeur D37 servie, telle quelle, SANS nom servi");
            Assert.AreEqual(D37, TutorialScreenController.TexteDuTutoriel(preseed, "Lt. Vesk"), "un nom servi ne s'y écrit pas : pas de {nom}");
            I18nCatalog.Oublier();
            Assert.AreEqual(D37, TutorialScreenController.TexteDuTutoriel(preseed), "non servie : le repli D37");

            I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string> { { preseed, D37 } });
            foreach (string next in new[] { "", preseed })   // l'éligible (C10) ET le `next` servi : même règle
            {
                string[] t = Textes(Ecran(new TutorielData
                {
                    next_tutorial_id = next, eligible_tutorial_ids = new[] { preseed }, shown_tutorial_ids = new string[0],
                }));
                Assert.IsFalse(t.Any(x => x.StartsWith("Lt. ")), $"next « {next} » : jamais un nom en tête — " + string.Join(" | ", t));
                CollectionAssert.Contains(t, D37, "la leçon se lit, sans nom");
                CollectionAssert.Contains(t, "Compris", "montrée, elle se marque vue");
            }
        }

        [Test]
        public void U5_LeNomServi_ParOnboardingPreseedParams()
        {
            // TD-761 fermée : lot i18n du back cc46166d, `onboarding_preseed_params` = { nom } si le préparé est éligible, sinon {}
            const string preseed = "tutorial.exception_card.onboarding_preseed";
            TutorielData lu = TutorialClient.Lire(@"{""payload"":{""data"":{""tutorials_opt_out"":false,""shown_tutorial_ids"":[],"
                + @"""eligible_tutorial_ids"":[""tutorial.exception_card.onboarding_preseed""],""next_tutorial_id"":null,"
                + @"""onboarding_preseed_params"":{""nom"":""Lt. Vesk""}}}}");
            Assert.IsTrue(lu.ParamsDuPreseedServis, "forme G : le champ est dans le corps");
            Assert.AreEqual("Lt. Vesk", TutorialScreenController.NomServi(lu, preseed));
            Assert.IsNull(TutorialScreenController.NomServi(lu, "tutorial.city_map_heat_intro"), "le nom ne vaut que pour le préparé");
            TutorielData ancien = TutorialClient.Lire(@"{""payload"":{""data"":{""eligible_tutorial_ids"":[],""shown_tutorial_ids"":[]}}}");
            Assert.IsFalse(ancien.ParamsDuPreseedServis, "back antérieur : absent");
            Assert.IsNull(TutorialScreenController.NomServi(ancien, preseed));

            // une valeur qui porte {nom} AILLEURS qu'en tête : le nom servi la remplit
            I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string> { { preseed, "Cuisson bloquée, dit {nom}." } });
            string[] t = Textes(Ecran(lu));
            CollectionAssert.Contains(t, "Cuisson bloquée, dit Lt. Vesk.", "le nom servi remplit {nom} : " + string.Join(" | ", t));
            Assert.IsFalse(t.Any(x => x.Contains("{nom}")), "jamais l'accolade");

            lu.onboarding_preseed_params = new TutorielParamsDto();   // {} : pas de nom servi
            string[] sans = Textes(Ecran(lu));
            Assert.IsFalse(sans.Any(x => x.Contains("Cuisson bloquée") || x.Contains("{nom}")), "valeur à trou, sans nom : rien de nommé");
            CollectionAssert.Contains(sans, "Une première leçon vous attend.");
        }

        [Test]
        public void U3_LaBascule_DansLeSensDuJoueur_LesDeuxEtats()
        {
            Assert.IsTrue(MafiaCleanCity.Shell.BasculeTutoriels.Allumee(false), "opt-out FAUX ⇒ on vous explique encore : allumée");
            Assert.IsFalse(MafiaCleanCity.Shell.BasculeTutoriels.Allumee(true), "opt-out VRAI ⇒ éteinte");
            Assert.IsTrue(MafiaCleanCity.Shell.BasculeTutoriels.OptOutPour(false), "l'éteindre ⇒ tutorials_opt_out = true");
            Assert.IsFalse(MafiaCleanCity.Shell.BasculeTutoriels.OptOutPour(true), "l'allumer ⇒ tutorials_opt_out = false");

            foreach (bool optOut in new[] { false, true })
            {
                TutorialScreenController e = Ecran(new TutorielData
                {
                    tutorials_opt_out = optOut, next_tutorial_id = "", eligible_tutorial_ids = new string[0],
                    shown_tutorial_ids = new string[0],
                });
                Assert.AreEqual(!optOut, e.BasculeAffichee, $"opt-out {optOut} : la bascule affichée est {!optOut}");
                CollectionAssert.Contains(Textes(e), "On vous explique encore", "le libellé RATIFIÉ, dans les deux états");
                Transform ligne = e.GetComponentsInChildren<Transform>(true).First(x => x.name == "Bascule");
                ligne.GetComponent<Button>().onClick.Invoke();
                Assert.AreEqual(!optOut, e.DernierRefusDemande,
                    $"opt-out {optOut} : toucher la bascule envoie tutorials_opt_out = {!optOut} (l'état inverse)");
            }
        }

        // ── ㉕ ouverture automatique (spec 2026-11-12) : F3 · F4 · F5 ───────────────────────────────────────────────────────────
        private const string Preseed = "tutorial.exception_card.onboarding_preseed";

        // Les quatre corps de §0, RECOPIÉS des fichiers cités par la spec (scratchpad/confrontation-ecrans-2026-08-25/bodies/tutorial.fresh.json,
        // …/tutorial.demo.json, ux-passe-2026-09-26/corps/ux_vps_0709/010-GET_v1_ui_tutorial-state.json) — pas fabriqués.
        private const string CorpsNeuf0825 = @"{""payload"":{""data"":{""tutorials_opt_out"":false,""shown_tutorial_ids"":[],"
            + @"""eligible_tutorial_ids"":[""tutorial.exception_card.onboarding_preseed""],""next_tutorial_id"":null}}}";
        private const string CorpsNeuf0924 = CorpsNeuf0825;   // 012-… et 072-… (@66060cc1) : même forme, mêmes champs
        private const string CorpsNeuf0926 = @"{""payload"":{""data"":{""tutorials_opt_out"":false,""shown_tutorial_ids"":[],"
            + @"""eligible_tutorial_ids"":[""tutorial.exception_card.onboarding_preseed""],""next_tutorial_id"":null,"
            + @"""onboarding_preseed_params"":{""nom"":""Lt. Marr""}}}}";
        private const string CorpsDemo = @"{""payload"":{""data"":{""tutorials_opt_out"":false,""shown_tutorial_ids"":[],"
            + @"""eligible_tutorial_ids"":[""tutorial.cue_stack_intro"",""tutorial.city_map_heat_intro"",""tutorial.graduation_eligibility_intro""],"
            + @"""next_tutorial_id"":""tutorial.cue_stack_intro""}}}";

        [Test]
        public void F3_LeconMontrable_SurLesQuatreCorpsReels()
        {
            foreach (string corps in new[] { CorpsNeuf0825, CorpsNeuf0924, CorpsNeuf0926 })
            {
                string id = TutorialScreenController.LeconMontrable(TutorialClient.Lire(corps), out bool attente);
                Assert.AreEqual(Preseed, id, "joueur neuf : `next_tutorial_id` est null, la leçon vient du repli C10 — " + corps);
                Assert.IsFalse(attente);
            }
            Assert.AreEqual("tutorial.cue_stack_intro", TutorialScreenController.LeconMontrable(TutorialClient.Lire(CorpsDemo), out _), "compte de démo");

            // anti-vacuité
            TutorielData optOut = TutorialClient.Lire(CorpsNeuf0926); optOut.tutorials_opt_out = true;
            Assert.IsNull(TutorialScreenController.LeconMontrable(optOut, out _), "refus : rien ne s'ouvre");
            TutorielData vu = TutorialClient.Lire(CorpsNeuf0926);
            vu.shown_tutorial_ids = new[] { Preseed }; vu.eligible_tutorial_ids = new string[0];
            Assert.IsNull(TutorialScreenController.LeconMontrable(vu, out _), "tout vu : rien ne s'ouvre");
            Assert.IsNull(TutorialScreenController.LeconMontrable(null, out _), "pas d'état : rien ne s'ouvre");

            // contrôle positif : un texte servi qui porte un trou {nom} non servi ⇒ null ET nommeEnAttente (le cas qui rendrait l'overlay indéfermable)
            I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string> { { Preseed, "Lt. {nom} — cuisson du soir bloquée." } });
            Assert.IsNull(TutorialScreenController.LeconMontrable(TutorialClient.Lire(CorpsNeuf0825), out bool nomme), "trou {nom} non servi");
            Assert.IsTrue(nomme, "…et la leçon ATTEND");
        }

        [Test]
        public void F4_UnSeulLieu_BoutonComprisSiEtSeulementSiLeconMontrable()
        {
            var etats = new List<TutorielData>();
            foreach (string c in new[] { CorpsNeuf0825, CorpsNeuf0926, CorpsDemo }) etats.Add(TutorialClient.Lire(c));
            TutorielData refus = TutorialClient.Lire(CorpsNeuf0926); refus.tutorials_opt_out = true; etats.Add(refus);
            TutorielData vus = TutorialClient.Lire(CorpsNeuf0926); vus.shown_tutorial_ids = new[] { Preseed }; vus.eligible_tutorial_ids = new string[0]; etats.Add(vus);
            etats.Add(null);
            int avec = 0, sans = 0;
            foreach (TutorielData e in etats)
            {
                string id = TutorialScreenController.LeconMontrable(e, out _);
                TutorialScreenController ecran = Ecran(e);
                bool bouton = ecran.GetComponentsInChildren<Transform>(true).Any(x => x.name == "B_Compris");
                Assert.AreEqual(id != null, bouton, "« Compris » ⇔ une leçon montrable");
                if (bouton) avec++; else sans++;
            }
            Assert.IsTrue(avec >= 3 && sans >= 3, $"les deux côtés sont exercés ({avec} avec, {sans} sans)");
            // le cas nommeEnAttente : leçon qui attend ⇒ ni id ni bouton
            I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string> { { Preseed, "Lt. {nom} — cuisson." } });
            TutorielData attente = TutorialClient.Lire(CorpsNeuf0825);
            Assert.IsNull(TutorialScreenController.LeconMontrable(attente, out bool a)); Assert.IsTrue(a);
            Assert.IsFalse(Ecran(attente).GetComponentsInChildren<Transform>(true).Any(x => x.name == "B_Compris"), "pas de « Compris » pour ce qu'on n'a pas montré");
        }

        // F7 — D4 (revue ⊥ lot 1) : un overlay auto-ouvert (ALaFermeture posé) dont l'état perd sa leçon se retire ; depuis le menu Plus (null), jamais.
        [Test]
        public void F7_OverlayAutoOuvert_SeRetireQuandPlusDeLecon()
        {
            TutorialScreenController e = Ecran(TutorialClient.Lire(CorpsNeuf0926));
            int fermetures = 0;
            e.ALaFermeture = () => fermetures++;
            e.PoserEtatServi(TutorialClient.Lire(CorpsNeuf0926));
            Assert.AreEqual(0, fermetures, "une leçon montrable : il reste");
            TutorielData refus = TutorialClient.Lire(CorpsNeuf0926); refus.tutorials_opt_out = true;
            e.PoserEtatServi(refus);
            Assert.AreEqual(1, fermetures, "refus par la bascule : l'overlay se retire");
            TutorialScreenController plus = Ecran(TutorialClient.Lire(CorpsNeuf0926));   // menu Plus : ALaFermeture null
            plus.PoserEtatServi(refus);
            Assert.IsFalse(plus.EtatVide, "depuis le menu Plus : l'écran montre le refus, il ne se retire jamais");
        }

        // F5 — D3-bis : une seconde lecture qui ÉCHOUE ne blanchit pas l'écran. Back injoignable (port mort) : l'échec est le même
        // chemin `onErr` qu'un jeton invalide, sans dépendre d'un back vivant.
        [UnityTest]
        public IEnumerator F5_SecondeLectureEnEchec_NeBlanchitPasLEcran()
        {
            LogAssert.ignoreFailingMessages = true;
            MafiaCleanCity.AdresseDuBack.PoserPourTest("http://127.0.0.1:9");
            try
            {
                TutorialScreenController avec = Ecran(null); // Ecran(null) rend l'état vide ; on pose ensuite l'état servi
                avec.PoserEtatServi(TutorialClient.Lire(CorpsNeuf0926));
                int r0 = avec.RendusEffectues;
                avec.SetToken("jeton-invalide");
                float t0 = Time.realtimeSinceStartup;
                while (avec.RendusEffectues == r0 && Time.realtimeSinceStartup - t0 < 15f) yield return null;
                Assert.Greater(avec.RendusEffectues, r0, "la seconde lecture est revenue (en échec)");
                Assert.IsNotNull(avec.DerniereErreur, "elle a bien ÉCHOUÉ");
                Assert.IsFalse(avec.EtatVide, "l'état déjà posé n'est pas écrasé");
                Assert.IsTrue(avec.GetComponentsInChildren<Transform>(true).Any(x => x.name == "B_Compris"), "« Compris » est toujours posé");

                // contrôle positif : la même séquence SANS PoserEtatServi — l'état d'aujourd'hui, le voile sans issue
                var go = new GameObject("TutorielSans", typeof(RectTransform)); montes.Add(go);
                var sans = go.AddComponent<TutorialScreenController>();
                sans.SetToken("jeton-invalide");
                t0 = Time.realtimeSinceStartup;
                while (sans.RendusEffectues == 0 && Time.realtimeSinceStartup - t0 < 15f) yield return null;
                Assert.IsTrue(sans.EtatVide, "sans l'état posé : EtatVide");
                Assert.IsFalse(sans.GetComponentsInChildren<Transform>(true).Any(x => x.name == "B_Compris"), "…et zéro bouton");
            }
            finally { MafiaCleanCity.AdresseDuBack.Oublier(); LogAssert.ignoreFailingMessages = false; }
        }
    }
}
