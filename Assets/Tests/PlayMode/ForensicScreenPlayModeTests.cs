using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using MafiaCleanCity.Tests;     // ProductionClickSupport
using MafiaCleanCity.Theme;
using MafiaCleanCity.CityMap;   // REUSE AuthClient (signin)
using MafiaCleanCity.Operational;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Operational.Tests
{
    /// <summary>screen_b7 « Forensic » — squelette de suite généré par Tools/nouvel-ecran.py.
    ///
    /// ⛔ CE QUE CE SQUELETTE COUVRE : le montage structurel (CanvasRenderer, MaskableGraphic) et
    /// la capture pour le juge visuel. ⛔ CE QU'IL NE COUVRE PAS, et c'est // MÉTIER ICI partout
    /// où il manque : le PARCOURS joueur qui atteint cet écran (doctrine 4-couches, `CLAUDE.md`
    /// § « quatre couches ») — signup → `session/open` → la route, jamais un seed SQL sans le
    /// dire dans le nom du test. Le patron complet est `ReputationScreenPlayModeTests` (㊲,
    /// `pilote-B`) : `OuvrirJoueurFrais()` (signup + `session/close` défensif + lecture d'un
    /// lieutenant du kit de départ) — à adapter ici selon ce que `GetForensic` exige
    /// réellement comme précondition.</summary>
    // ⛔ `ScreenB7` est posée TEST PAR TEST, pas sur la classe (lot de classe du 2026-09-24) : posée sur la classe, elle emportait la
    // capture (Cliche…) avec l'écran — une capture exige l'identité de capture et écrit des PNG. La capture ne porte que sa catégorie.
    public class ForensicScreenPlayModeTests
    {
        private static string BaseUrl => MafiaCleanCity.AdresseDuBack.Url;   // la source du shell (garde de classe, 26/09)
        private GameObject hostGo;

        // Les captures de cette classe se déclarent `RepliLitteral` (hors shell, l'écran n'amorce pas le catalogue) : un bundle laissé
        // par une classe précédente les ferait refuser. Rendu AVANT chaque test ; ceux qui en chargent un le font eux-mêmes.
        [SetUp] public void OublierLeCatalogue() => MafiaCleanCity.I18n.I18nCatalog.Oublier();
        // J-7d — les clés d'idempotence gardées sont STATIQUES : sans ceci, un refus « sans réponse » d'un test fuit dans le suivant.
        [SetUp] public void OublierLesCles() => ForensicClient.OublierLesClesPourTest();

        [TearDown]
        public void TearDown()
        {
            MafiaCleanCity.CityMap.DemoIdentityResolver.SortirModeCapture(GetType().Name);   // mode capture levé en fin de test (22/09)
            GameObject reste = GameObject.Find("ForensicRoot");
            while (reste != null) { Object.DestroyImmediate(reste); reste = GameObject.Find("ForensicRoot"); }
            if (hostGo != null) Object.Destroy(hostGo);
            hostGo = null;
            ForensicClient.OublierLesClesPourTest();
        }

        /// <summary>La racine RÉELLE de l'écran n'est PAS `hostGo` : hors shell, le contrôleur
        /// découvre un Canvas et bâtit dessous (patron ㊲, ligne pour ligne). Chercher
        /// `hostGo.GetComponentsInChildren` rendrait ZÉRO en silence.</summary>
        private GameObject RacineEcran()
        {
            GameObject r = GameObject.Find("ForensicRoot");
            Assert.IsNotNull(r, "ForensicRoot introuvable : le contrôleur n'a pas construit sa " +
                                "mise en page (ni sous mountParent, ni sous un Canvas découvert)");
            return r;
        }

        private ForensicScreenController MonterEcran()
        {
            hostGo = new GameObject("ForensicScreen", typeof(RectTransform));
            var ecran = hostGo.AddComponent<ForensicScreenController>();
            return ecran;
        }

        // ═══ 1. GARDE STRUCTURELLE — ne lit aucun pixel, ne dépend d'aucune résolution ═══════

        /// <summary>⛔ TOUT `Graphic` PORTE SON `CanvasRenderer`, et TOUT Graphic sous ce fond
        /// est `MaskableGraphic` (donc masquable par un futur `Mask` parent) — patron ㊲, garde
        /// structurelle AVANT toute garde de valeur (c'est celle qui a fermé la classe
        /// "occlusion par fratrie" en 12 lignes là où 4 tours de gardes pixel n'y voyaient rien).
        ///
        /// ⚠️ Anti-vacuité : `AddComponent<ForensicScreenController>()` seul construit déjà le
        /// fond de `BuildLayout()` (appelé depuis `Awake()`), donc CETTE garde mord même sur le
        /// squelette non rempli — au moins 1 Graphic (le fond). Une fois le MÉTIER ICI de
        /// `BuildLayout()` rempli, relever le plancher `Assert.Greater(comptes, 1, ...)` vers une
        /// valeur qui reflète le contenu réel (㊲ l'a posé à 10).</summary>
        [UnityTest]
        [Category("ScreenB7")]
        public IEnumerator ScreenB7S1_ToutGraphic_PorteSonCanvasRenderer()
        {
            MonterEcran();
            yield return null;   // laisser Awake()/BuildLayout() s'exécuter

            var sansRenderer = new List<string>();
            var nonMaskable = new List<string>();
            int comptes = 0;
            foreach (Graphic g in RacineEcran().GetComponentsInChildren<Graphic>(true))
            {
                comptes++;
                if (g.GetComponent<CanvasRenderer>() == null) sansRenderer.Add(g.name);
                if (!(g is MaskableGraphic)) nonMaskable.Add(g.name);
            }

            Assert.Greater(comptes, 0,
                "0 Graphic dans l'arbre — l'écran n'a pas été construit, la garde suivante " +
                "serait vraie À VIDE");
            Assert.IsEmpty(sansRenderer,
                "des Graphic sans CanvasRenderer ne dessinent RIEN, en silence : " +
                string.Join(", ", sansRenderer));
            Assert.IsEmpty(nonMaskable,
                "des Graphic non-MaskableGraphic ignoreraient tout Mask parent (un `Graphic` nu " +
                "dérivé sur mesure, jamais `UnityEngine.UI.Image`/`TextMeshProUGUI`) : " +
                string.Join(", ", nonMaskable));
        }

        // ═══ 2. CAPTURE pour le juge visuel ⊥ — deux résolutions ══════════════════════════════

        /// <summary>Patron ㊲ (`CapturerA`) : bascule le Canvas en `ScreenSpaceCamera` sur une
        /// `RenderTexture` de la taille CIBLE (le batchmode reste bloqué à 640 de large — capturer
        /// une résolution qu'on n'a pas passe par la caméra, pas par `-screen-width`), reconstruit
        /// le layout APRÈS la bascule (sinon on photographie une géométrie calculée pour 640), et
        /// cadre l'ortho sur le rect RÉEL du canvas (pas sur la résolution demandée : le
        /// CanvasScaler change les unités).
        ///
        /// ⚠️ `Canvas.scaleFactor` lu la frame de la création rend 1,0 — plausible et faux, d'où
        /// les `yield return null` avant tout rendu.
        ///
        /// Catégorie propre `PhotoScreenB7` (2026-09-22, gabarit de ㊳) : la classe porte `ScreenB7`,
        /// qui couvre déjà cette méthode — ne pas la répéter ici.
        /// ⚠️ DETTE OUVERTE, MÊME FORME QUE L'ANCIENNE `ScreenC6C1` : cette capture monte l'écran SANS
        /// jeton et SANS `Charger()`, donc ses planches `screen_b7_1080x{1920,2400}.png` montrent la
        /// coquille. Lancer `PhotoScreenB7` ne photographie AUCUNE donnée servie ; la planche chargée
        /// est `ScreenB7C2` (`CaptureForensic`).</summary>
        [UnityTest, Category("Capture"), Category("ClicheB7")]
        public IEnumerator ScreenB7C1_CapturerPourLeJugeVisuel_DeuxResolutions()
        {
            MonterEcran();
            yield return null;

            yield return CapturerA(MafiaCleanCity.Tests.Langue.RepliLitteral, 1080, 1920, "Assets/Screenshots/screen_b7_1080x1920.png");
            yield return CapturerA(MafiaCleanCity.Tests.Langue.RepliLitteral, 1080, 2400, "Assets/Screenshots/screen_b7_1080x2400.png");
        }

        /// <summary>Délègue au support partagé — ses gardes (anti-vacuité, recouvrement,
        /// format) valent alors pour cet écran comme pour les autres.</summary>
        /// <summary>42 `screen_b7` — capture chargée par le RÉSEAU, sur le compte de démo.
        ///
        /// ⚠️ CE QUE CETTE CAPTURE MONTRE, ET CE QU'ELLE NE PROUVE PAS. Les trois bandes sont
        /// servies (`audit_risk_bucket`, `effluent_visibility_bucket`, `lifestyle_alarm_bucket`).
        /// Mais la session back a mesuré le 2026-09-02 que `lifestyle_alarm_bucket` rend `quiet`
        /// avec **zéro ligne** dans `lifestyle_audit_state` pour ce joueur : c'est une valeur par
        /// DÉFAUT, pas une mesure — et **le corps ne permet pas de les distinguer**.
        /// ★ Une bande rendue sans source a exactement la même forme qu'une bande mesurée. Ni ce
        ///   test ni l'écran ne peuvent trancher ; c'est pourquoi l'écran porte l'écart, daté,
        ///   dans son panneau, au lieu de présenter les trois bandes comme trois faits.
        /// ⛔ Et il n'existe AUCUNE maquette ratifiée pour cet écran (`front.md` : maquette ❌,
        /// 20 des 24 écrans v1.x n'en ont aucune). Cette capture ne peut donc pas être jugée
        /// « conforme au dessin » — il n'y a pas de dessin.
        ///
        /// ⛔⛔ CE QUE LE VERT DE CE TEST NE DIT PAS : RIEN SUR LES INSETS DE CHROME. Cet écran
        /// pose son bandeau et son dock PAR ANALOGIE avec les autres — les valeurs n'ont jamais
        /// été mesurées sur lui — et AUCUNE assertion de ce fichier ne les regarde. Vérifié le
        /// 2026-09-02 : `TopInsetPx` / `BottomInsetPx` n'apparaissent nulle part ici.
        /// ★ J'ai failli cocher « insets de 42 vérifiés » parce que la catégorie était verte.
        ///   Un vert dit que rien n'a levé ; il ne dit pas que la propriété a été MESURÉE. Le
        ///   même piège que la garde de lisibilité armée sur un écran injoignable — présente,
        ///   inopérante, et verte.
        /// ⚠️ ET ON NE PEUT PAS SIMPLEMENT AJOUTER LA GARDE ICI : hors shell, `ShellChrome`
        /// publie des insets à ZÉRO, donc `offsetMin.y >= 0` serait vrai toujours et ne
        /// mesurerait rien. C'est exactement le piège que ⑨ neutralise par un
        /// `Assert.Greater(BottomInsetPx, 0f, "…sinon la garde ci-dessous ne mesure rien")`.
        /// ⇒ CONDITION DE LEVÉE : `AppShell.ActivateTab` ne monte que ㊲ sous `Tab.More` SUR
        ///   CETTE BRANCHE — donc ㊴ n'y est atteignable par aucun chemin joueur.
        /// ⚠️ CORRIGÉ le 2026-09-02 : j'avais d'abord écrit « le jour où ㊴ sera monté », comme
        ///   si le montage restait à faire. Il est fait — `Tab.More` est devenu un MENU de douze
        ///   entrées sur `main`, et ㊴ y figure depuis ce matin. Ma branche avait 71 commits de
        ///   retard, ce que je n'avais pas vérifié avant de conclure.
        /// ★ La mesure était juste et sa PORTÉE fausse : « ㊴ n'est monté nulle part » valait
        ///   pour cette branche, pas pour le dépôt. Une mesure locale énoncée au présent général
        ///   se lit comme un état du monde — c'est la même faute que le vert qui ne mesurait pas
        ///   les insets, un cran plus haut : exacte, et pas sur ce qu'on croit.
        /// ⇒ Donc : dès que `main` atteint cette branche, écrire ici la capture SOUS CHROME et
        ///   ses deux gardes d'inset, sur le patron de ⑨/②/㊱. Jusque-là, les insets de ㊴ sont
        ///   une SUPPOSITION, et c'est écrit plutôt que passé sous silence.</summary>
        [UnityTest, Category("Capture"), Category("CaptureForensic")]
        public IEnumerator ScreenB7C2_CapturerParLeReseau()
        {
            var auth = new AuthClient { BaseUrl = BaseUrl };
            string token = null, err = null;
            // ⛔ PLUS D'IDENTITÉ EN DUR (22/09) : `operational_demo` était écrit ici, hors de la règle unique de 55e674db — la planche
            // photographiait un compte que le RUN ne désignait pas. La règle du résolveur, puis la garde d'effet.
            var (idCapture, mdpCapture) = MafiaCleanCity.Shell.Tests.CaptureSousShell.IdentiteDeCaptureOuEchoue("screen_b7_forensic");
            yield return auth.SignIn(idCapture, mdpCapture,
                                     t => token = t, e => err = e);
            Assert.IsNull(err, $"connexion au compte de capture « {idCapture} » échouée : {err}");
            yield return MafiaCleanCity.Shell.Tests.CaptureSousShell.IdentiteConnecteeOuEchoue(token, idCapture, "screen_b7_forensic");

            ForensicScreenController ecran = MonterEcran();
            ecran.SetToken(token);
            yield return null;
            yield return ecran.Charger();
            yield return null;

            // Le vide RENDU et le vide SUBI ont la même image.
            Assert.IsNull(ecran.DerniereErreur,
                $"la route a échoué (code {ecran.DernierCodeErreur}) : la capture montrerait " +
                "l'état d'indisponibilité, pas les signaux");
            Assert.IsNotNull(ecran.DernierChargement, "aucun corps reçu");

            yield return CapturerA(MafiaCleanCity.Tests.Langue.RepliLitteral, 1080, 2400, "Assets/Screenshots/screen_b7_forensic_1080x2400.png");
        }

        /// <summary>Les résolveurs de bande, avec leurs contrôles NÉGATIFS.
        /// ⛔ Le vocabulaire complet de chaque bande n'est pas connu — une seule valeur par signal
        /// a été observée. Ce test fixe donc la propriété qui compte : une bande inconnue rend
        /// `Inconnu` et s'affiche TELLE QUELLE, jamais rabattue sur « calme ». Sans les négatifs,
        /// un résolveur qui rendrait `Calme` pour tout passerait les positifs.</summary>
        [Test]
        [Category("ScreenB7")]
        public void ScreenB7_UneBandeInconnueNEstJamaisRabattueSurCalme()
        {
            Assert.AreEqual(ForensicResolvers.Gravite.Calme,     ForensicResolvers.NiveauDe("quiet"));
            Assert.AreEqual(ForensicResolvers.Gravite.Surveille, ForensicResolvers.NiveauDe("watched"));
            Assert.AreEqual(ForensicResolvers.Gravite.Criant,    ForensicResolvers.NiveauDe("visible"));
            // 22/09 : `glaring` est le DERNIER cran de sa piste — un événement (cadre 143), plus une gravité
            Assert.AreEqual(ForensicResolvers.Gravite.Franchi,   ForensicResolvers.NiveauDe("glaring"));

            Assert.AreEqual(ForensicResolvers.Gravite.Inconnu, ForensicResolvers.NiveauDe("smouldering"),
                "un mot que le serveur inventerait doit rester INCONNU, pas devenir « calme »");
            Assert.AreEqual(ForensicResolvers.Gravite.Inconnu, ForensicResolvers.NiveauDe(""));
            Assert.AreEqual(ForensicResolvers.Gravite.Inconnu, ForensicResolvers.NiveauDe(null));

            // et la phrase ne RASSURE pas : 23/09 (règle f2, atelier 28), le mot BRUT du serveur est remplacé par « état inconnu »
            // — toujours jamais « calme ». L'épingle est remplacée par la propriété qui compte, pas assouplie.
            Assert.AreEqual(MafiaCleanCity.I18n.Repli.EtatInconnu, ForensicResolvers.Phrase("smouldering"));
            Assert.AreNotEqual(ForensicResolvers.Phrase("quiet"), ForensicResolvers.Phrase("smouldering"), "jamais rabattue sur calme");
            Assert.AreEqual("—", ForensicResolvers.Phrase(null));
        }

        /// <summary>⛔ UNE FALSIFIABLE PAR VALEUR SERVIE (22/09, classe « le client compare une valeur que le back ne sert pas »,
        /// mesurée par CLIENT-2) : les douze valeurs des trois domaines du back (`forensic.projection.service.ts:79/98/118`) —
        /// chacune doit rendre un texte NON VIDE et DIFFÉRENT de la valeur brute. Avant : `flagged`, `audited`, `subpoenaed`
        /// sortaient brutes (« Inconnu »). Et le dernier cran de chaque piste est un ÉVÉNEMENT (`Franchi`), jamais une gravité.</summary>
        [Test]
        [Category("ScreenB7")]
        public void ScreenB7_ChaqueValeurServie_RendUnTexte_EtLeDernierCranEstUnEvenement()
        {
            string[] servies = { "clean", "watched", "flagged", "audited",       // AuditRiskBucket
                                 "clear", "faint", "visible", "glaring",          // EffluentVisibilityBucket
                                 "quiet", "noticed", "watched", "subpoenaed" };   // LifestyleAlarmBucket
            foreach (string v in servies)
            {
                string texte = ForensicResolvers.Phrase(v);
                Assert.IsFalse(string.IsNullOrWhiteSpace(texte), $"« {v} » rend un texte vide");
                Assert.AreNotEqual(v, texte, $"« {v} » sort BRUTE : aucune correspondance pour une valeur que le back sert");
                Assert.AreNotEqual(ForensicResolvers.Gravite.Inconnu, ForensicResolvers.NiveauDe(v), $"« {v} » est rangée « Inconnu »");
                Assert.DoesNotThrow(() => ForensicResolvers.CouleurPour(ForensicResolvers.NiveauDe(v)), $"« {v} » n'a pas de couleur");
            }
            foreach (string evenement in new[] { "audited", "glaring", "subpoenaed" })
                Assert.AreEqual(ForensicResolvers.Gravite.Franchi, ForensicResolvers.NiveauDe(evenement),
                    $"« {evenement} » est le dernier cran de sa piste : un événement, pas une gravité de plus (cadre 143)");
            Assert.AreEqual(ForensicResolvers.Gravite.Surveille, ForensicResolvers.NiveauDe("flagged"),
                "« flagged » est un cran de surveillance, SOUS « audited » (atelier ca69012c §4)");
            Assert.AreNotEqual(ForensicResolvers.Phrase("watched"), ForensicResolvers.Phrase("flagged"),
                "« flagged » a SON mot (« un dossier est ouvert »), pas la phrase générique de sa gravité");

            // « Convocation reçue », pas « Convoqué » (22/09, variante neutre de l'atelier 32e29ab8) : la bande ne dit pas le
            // genre du joueur. Le back sert CETTE clé — un littéral qui change change la clé, et ce test le voit.
            const string cleConvocation = "forensic.evenement.convocation_recue";
            MafiaCleanCity.I18n.Libelle.RemettreLesCompteurs();
            string convocation = ForensicResolvers.Phrase("subpoenaed");
            if (MafiaCleanCity.I18n.Libelle.NbReplis == 1)
            {
                Assert.AreEqual(cleConvocation, MafiaCleanCity.I18n.Libelle.DernierRepli, "« subpoenaed » ne dérive pas la clé que le back sert");
                Assert.AreEqual("Convocation reçue", convocation, "« subpoenaed » : le repli n'est pas le mot retenu");
            }
            else
                Assert.AreEqual(MafiaCleanCity.I18n.I18nCatalog.Traduire(cleConvocation), convocation,
                    "« subpoenaed » : le mot servi n'est pas celui de la clé convocation_recue");
        }

        private IEnumerator CapturerA(MafiaCleanCity.Tests.Langue langue, int largeur, int hauteur, string chemin)
        {
            GameObject racine = RacineEcran();
            Canvas canvas = racine.GetComponentInParent<Canvas>();
            yield return MafiaCleanCity.Tests.CaptureSupport.CapturerCanvas(
                canvas, (RectTransform)racine.transform, largeur, hauteur, chemin, langue);
            MafiaCleanCity.Tests.CaptureSupport.GarderLaCapture(chemin);
        }

        // ═══ 3. LE DOSSIER (㊴, DESIGN v5.2 §6) — corps FABRIQUÉS, aucun réseau ═══════════════════════════════════════

        private static GetForensicResponseDto Bandes(string audit, string effluent, string lifestyle) =>
            new GetForensicResponseDto { audit_risk_bucket = audit, effluent_visibility_bucket = effluent, lifestyle_alarm_bucket = lifestyle };

        /// <summary>« NN/M » : les pistes chaudes sur les pistes VIVANTES, COMPTÉES SUR LE CORPS (11/11, TD-881 : plus de littéral « /1 »). Indépendant de `PistesChaudes` : une piste est vivante si
        /// elle n'est pas dans `PistesConstantes`, chaude si sa bande servie est dans son échelle ET au-dessus du premier cran.</summary>
        private static string Fraction(GetForensicResponseDto d)
        {
            int vivantes = 0, chaudes = 0;
            foreach (DossierCalculs.Piste p in DossierCalculs.Pistes)
            {
                if (System.Array.IndexOf(DossierCalculs.PistesConstantes, p.Cle) >= 0) continue;
                if (p.Cle == "audit_risk_bucket" && string.IsNullOrEmpty(d.audit_risk_inspection)) continue;   // les livres ne s'allument que sur inspection servie
                vivantes++;
                if (System.Array.IndexOf(p.Echelle, DossierCalculs.BandeDe(d, p.Cle)) > 0) chaudes++;
            }
            return $"{chaudes:00}/{vivantes}";
        }

        /// <summary>Le même corps avec un cumul de comptables : sans lui, la note d'un corps sans inspection est VIDE (rien à mesurer).</summary>
        private static GetForensicResponseDto AvecCumul(GetForensicResponseDto d) { d.declared_cut_cents = "1000000"; return d; }

        private static ActeurDto Acteur(string type, string statut, string reference) =>
            new ActeurDto { actorType = type, status = statut, actorRef = reference };

        /// <summary>Le roster du cadre 151 : quatre acteurs, un par statut.</summary>
        private static ActeurDto[] RosterDe4() => new[]
        {
            Acteur("lawyer", "steady", "4f21aaaa"), Acteur("clerk", "nervous", "9c07bbbb"),
            Acteur("clerk", "unavailable", "1b44cccc"), Acteur("lawyer", "gone", "7e90dddd"),
        };

        private Transform Sous(string chemin)
        {
            Transform t = RacineEcran().transform.Find(chemin);
            Assert.IsNotNull(t, $"{chemin} introuvable sous ForensicRoot");
            return t;
        }
        private string Texte(string chemin) => Sous(chemin).GetComponent<TMPro.TextMeshProUGUI>().text;
        private static string Nu(string riche) => System.Text.RegularExpressions.Regex.Replace(riche, "<[^>]+>", "");
        private string Compteur(int i) => Nu(Texte($"Compteurs/Fenetre{i}/Nombre"));
        private static bool Meme(Color a, Color b)
        {
            Color32 x = a, y = b;
            return x.r == y.r && x.g == y.g && x.b == y.b && x.a == y.a;
        }

        /// <summary>Les trois fenêtres de compteur de la vue PISTES (cadre 150) et ses trois pistes : « 01/1 pistes chaudes · 00 franchies ·
        /// 01/4 acteurs qui tiennent », la piste des cuves à « ça se voit » (3 crans sur 4, l'orange), les deux autres ÉTEINTES (0 cran coloré,
        /// « — », « pas encore sur la table »). Les nombres sont recalculés ICI, indépendamment de l'écran, sur le corps fabriqué.</summary>
        [UnityTest]
        [Category("ScreenB7")]
        public IEnumerator ScreenB7D1_VuePistes_CompteursEtTroisPistes_DeuxEteintes()
        {
            ForensicScreenController ecran = MonterEcran();
            ecran.RendrePourTest(Bandes("clean", "visible", "quiet"), RosterDe4());
            yield return null; yield return null;
            Assert.AreEqual(VueDossier.Pistes, ecran.Vue);
            Assert.AreEqual(Fraction(Bandes("clean", "visible", "quiet")), Compteur(0), "pistes chaudes : l'effluent seul est hors de son premier cran, sur les pistes vivantes du corps");
            Assert.AreEqual("00", Compteur(1), "franchies : aucune piste vivante au dernier cran");
            Assert.AreEqual("01/4", Compteur(2), "acteurs qui tiennent : 1 `steady` sur 4 servis");
            Assert.IsTrue(Sous("Elast/Contenu/Pistes").gameObject.activeSelf && !Sous("Elast/Contenu/Acteurs").gameObject.activeSelf && !Sous("Elast/Rien").gameObject.activeSelf);
            Assert.IsTrue(Sous("Pied").gameObject.activeSelf && Sous("Pied/BoutonAcheter").gameObject.activeSelf, "le pied éteint est montré en vue pistes");

            Color vide = new Color32(0x2A, 0x36, 0x48, 0xFF);   // `#2a3648`, le cran éteint
            for (int i = 0; i < 3; i++)
            {
                Assert.AreEqual(4, Sous($"Elast/Contenu/Pistes/Piste{i}/Crans").childCount, $"piste {i} : quatre crans");
                int allumes = 0;
                for (int c = 0; c < 4; c++) if (!Meme(Sous($"Elast/Contenu/Pistes/Piste{i}/Crans/Cran{c}").GetComponent<Image>().color, vide)) allumes++;
                if (i == 1)
                {
                    Assert.AreEqual(3, allumes, "« visible » = le troisième cran : trois crans allumés");
                    Assert.IsTrue(Meme(Sous("Elast/Contenu/Pistes/Piste1/Crans/Cran0").GetComponent<Image>().color, DesignTokens.Current.accentWarning), "le cran allumé est l'orange de `visible`");
                    Assert.IsTrue(Meme(Sous("Elast/Contenu/Pistes/Piste1/Crans/Cran3").GetComponent<Image>().color, vide), "le plus haut cran reste éteint");
                    Assert.AreEqual(ForensicResolvers.Phrase("visible"), Texte("Elast/Contenu/Pistes/Piste1/Mot"));
                    Assert.AreEqual(ForensicResolvers.CleDeLaPiste(Bandes("clean", "visible", "quiet"), "effluent_visibility_bucket", "visible"), Texte("Elast/Contenu/Pistes/Piste1/Cle"), "la gravité servie « Ça se remarque » (maquette r2), PAS la bande brute « visible »");
                    Assert.AreEqual("Ça se remarque", Texte("Elast/Contenu/Pistes/Piste1/Cle"));
                }
                else if (i == 2)
                {
                    Assert.AreEqual(1, allumes, "train de vie VIVANT (TD-881 : plus constante), « quiet » = le premier cran : un cran allumé");
                    Assert.AreEqual(ForensicResolvers.Phrase("quiet"), Texte("Elast/Contenu/Pistes/Piste2/Mot"));
                    Assert.AreEqual("", Texte("Elast/Contenu/Pistes/Piste2/Cle"), "aucune ligne sous le mot : jamais la bande brute « quiet »");
                }
                else
                {
                    Assert.AreEqual(0, allumes, $"piste {i} ÉTEINTE : aucun cran coloré");
                    Assert.AreEqual("—", Texte($"Elast/Contenu/Pistes/Piste{i}/Mot"));
                    StringAssert.Contains("table", Texte($"Elast/Contenu/Pistes/Piste{i}/Cle"), "« pas encore sur la table » à la place de la clé");
                }
            }
            // la 1ʳᵉ fenêtre porte l'or de `.fen.ici` (recette composée) : un nœud `Bas1` doré, ancré en BAS, au-dessus du bord
            Transform or = Sous("Compteurs/Fenetre0/Filets/Bas1");
            Assert.IsTrue(Meme(or.GetComponent<Image>().color, DesignTokens.Current.hudMoneyGold), "l'or de la fenêtre « ici »");
            Assert.AreEqual(0f, ((RectTransform)or).anchorMax.y, "l'or est ancré au bas de la fenêtre");
            Assert.IsNull(Sous("Compteurs/Fenetre1").Find("Filets/Bas1"), "la 2ᵉ fenêtre n'a pas d'or");
        }

        /// <summary>La BASCULE (la porte) : un geste LOCAL qui montre les acteurs (cadre 151) — « 04 acteurs connus · 01 qui ont peur · 01/1
        /// pistes chaudes » —, une ligne par acteur, le geste « renseignement » ÉTEINT en DERNIER enfant de chaque ligne sauf « parti »
        /// (qui est à 45 % d'opacité), les quatre mots de statut distincts. Et le retour.</summary>
        [UnityTest]
        [Category("ScreenB7")]
        public IEnumerator ScreenB7D2_Bascule_VueActeurs_UneLigneParActeur_GesteEteintSaufParti()
        {
            ForensicScreenController ecran = MonterEcran();
            ecran.RendrePourTest(Bandes("clean", "visible", "quiet"), RosterDe4());
            yield return null;
            ecran.Basculer();
            yield return null; yield return null;
            Assert.AreEqual(VueDossier.Acteurs, ecran.Vue);
            Assert.AreEqual("04", Compteur(0), "acteurs connus : tous les servis, `gone` compris");
            Assert.AreEqual("01", Compteur(1), "qui ont peur : 1 `nervous`");
            Assert.AreEqual(Fraction(Bandes("clean", "visible", "quiet")), Compteur(2), "la porte montre le MÊME compte de pistes chaudes que la vue pistes");
            Assert.IsTrue(!Sous("Elast/Contenu/Pistes").gameObject.activeSelf && Sous("Elast/Contenu/Acteurs").gameObject.activeSelf);
            Assert.IsTrue(Sous("Pied").gameObject.activeSelf && !Sous("Pied/BoutonAcheter").gameObject.activeSelf, "en vue acteurs, le pied n'est que sa note");

            Transform liste = Sous("Elast/Contenu/Acteurs");
            Assert.AreEqual(4, liste.childCount, "une ligne par acteur servi");
            var mots = new HashSet<string>();
            string[] statuts = { "steady", "nervous", "unavailable", "gone" };
            for (int i = 0; i < 4; i++)
            {
                Transform ligne = liste.GetChild(i);
                string mot = ligne.Find("Statut").GetComponent<TMPro.TextMeshProUGUI>().text;
                Assert.AreEqual(DossierCalculs.MotDuStatut(statuts[i]), mot);
                mots.Add(mot);
                bool parti = statuts[i] == "gone";
                Assert.AreEqual(!parti, ligne.Find("Renseignement") != null, $"{statuts[i]} : le geste éteint n'existe que hors « parti »");
                if (!parti) Assert.AreEqual("Renseignement", ligne.GetChild(ligne.childCount - 1).name, "le geste est le DERNIER enfant de la ligne");
                CanvasGroup g = ligne.GetComponent<CanvasGroup>();
                if (parti) { Assert.IsNotNull(g); Assert.AreEqual(DossierCalculs.AlphaUguiDuParti, g.alpha, 0.001f, "`.ac.parti{opacity:.45}` rendu en alpha uGUI (composition linéaire)"); }
                else Assert.IsNull(g, "seule la ligne « parti » est atténuée");
            }
            Assert.AreEqual(4, mots.Count, "quatre statuts, quatre mots");

            ecran.Basculer();
            yield return null;
            Assert.AreEqual(VueDossier.Pistes, ecran.Vue, "la porte revient aux pistes");
        }

        /// <summary>L'ÉTAT VIDE (cadre 135) : toutes les pistes vivantes au premier cran ET un roster SERVI vide ⇒ trois fenêtres nues
        /// (« 00/1 pistes chaudes · 00 franchies · 00 acteurs connus »), « rien à votre nom », PAS de bascule, PAS de pied. Et la porte
        /// ne rouvre rien. Les deux cas voisins ne sont PAS vides : un roster vide avec une piste chaude, et un roster non servi.</summary>
        [UnityTest]
        [Category("ScreenB7")]
        public IEnumerator ScreenB7D3_EtatVide_SansBascule_SansPied_EtLesCasVoisinsNeLeSontPas()
        {
            ForensicScreenController ecran = MonterEcran();
            ecran.RendrePourTest(Bandes("clean", "clear", "quiet"), new ActeurDto[0]);
            yield return null; yield return null;
            Assert.AreEqual(VueDossier.Vide, ecran.Vue);
            Assert.AreEqual(Fraction(Bandes("clean", "clear", "quiet")), Compteur(0)); Assert.AreEqual("00", Compteur(1)); Assert.AreEqual("00", Compteur(2));
            Assert.IsTrue(Sous("Elast/Rien").gameObject.activeSelf && !Sous("Elast/Contenu/Pistes").gameObject.activeSelf && !Sous("Elast/Contenu/Acteurs").gameObject.activeSelf);
            Assert.IsFalse(Sous("Pied").gameObject.activeSelf, "135 n'a pas de pied");
            Button porte = Sous("Compteurs/Fenetre2").GetComponent<Button>();
            Assert.IsFalse(porte.interactable, "135 n'a pas de bascule");
            Assert.IsFalse(Sous("Compteurs/Fenetre2").GetComponent<Image>().raycastTarget, "la 3ᵉ fenêtre n'attrape aucun clic en état vide");
            Assert.IsFalse(Sous("Compteurs/Fenetre2/Fleche").gameObject.activeSelf, "pas de flèche");
            Assert.IsNull(Sous("Compteurs/Fenetre0").Find("Filets/Bas1"), "pas d'« ici » doré en état vide");
            ecran.Basculer();
            yield return null;
            Assert.AreEqual(VueDossier.Vide, ecran.Vue, "rien à basculer");

            // voisin 1 : roster vide MAIS une piste chaude ⇒ la vue pistes ; sa porte mène à « 00 acteurs connus », sans ligne
            ecran.RendrePourTest(Bandes("clean", "faint", "quiet"), new ActeurDto[0]);
            yield return null;
            Assert.AreEqual(VueDossier.Pistes, ecran.Vue);
            Assert.AreEqual(Fraction(Bandes("clean", "faint", "quiet")), Compteur(0));
            ecran.Basculer();
            yield return null;
            Assert.AreEqual("00", Compteur(0)); Assert.AreEqual(0, Sous("Elast/Contenu/Acteurs").childCount);
            ecran.Basculer();

            // voisin 2 : roster NON servi (route en erreur) ⇒ jamais « vide » : on ne sait pas
            ecran.RendrePourTest(Bandes("clean", "clear", "quiet"), null);
            yield return null;
            Assert.AreEqual(VueDossier.Pistes, ecran.Vue, "un roster inconnu n'est pas un roster vide");
        }

        /// <summary>Une route en erreur ⇒ « — », JAMAIS 0 : un zéro dirait « mesuré à zéro ». Les deux routes sont indépendantes.</summary>
        [UnityTest]
        [Category("ScreenB7")]
        public IEnumerator ScreenB7D4_RouteEnErreur_DisentTiret_JamaisZero()
        {
            ForensicScreenController ecran = MonterEcran();
            ecran.RendrePourTest(Bandes("clean", "visible", "quiet"), null);   // roster en erreur
            yield return null;
            Assert.AreEqual(Fraction(Bandes("clean", "visible", "quiet")), Compteur(0), "les pistes restent lisibles");
            Assert.AreEqual("—", Compteur(2), "les acteurs qui tiennent : « — », pas « 00/0 »");
            ecran.Basculer();
            yield return null;
            Assert.AreEqual("—", Compteur(0)); Assert.AreEqual("—", Compteur(1));
            Assert.AreEqual(Fraction(Bandes("clean", "visible", "quiet")), Compteur(2), "la porte vers les pistes garde son compte");
            ecran.Basculer();

            ecran.RendrePourTest(null, RosterDe4());   // bandes en erreur
            yield return null;
            Assert.AreEqual("—", Compteur(0)); Assert.AreEqual("—", Compteur(1));
            Assert.AreEqual("01/4", Compteur(2), "le roster reste lisible");
        }

        /// <summary>« Un geste éteint n'émet AUCUNE requête » (DESIGN v5.2 §6). Valide seulement parce que le MÊME compteur est mis à
        /// l'épreuve : (a) le chargement le FAIT BOUGER (compteur branché) ; (b) la porte est cliquée par `ProductionClickSupport.Click` (le
        /// raycast de son centre touche un gestionnaire de clic) et bascule SANS requête ; (c) le pied éteint et un « renseignement » sont
        /// TROUVÉS, ont un rect, et le raycast de leur centre ne rencontre AUCUN gestionnaire de clic ⇒ le compteur ne bouge pas.</summary>
        [UnityTest, Timeout(120000)]
        [Category("ScreenB7")]
        public IEnumerator ScreenB7D5_GestesEteints_AucuneRequete_CompteurMisALEpreuve()
        {
            // ㊴ TD-988 (§0 du design) : la fixture UNIQUE `FilEventSystem` — elle prend `current` même sur un résiduel, pose son module, et
            // asserte ses postconditions (avant : un EventSystem créé seulement si `current` était null, ce qui laissait tourner D5 contre le résiduel).
            using (new FilEventSystem())
            {
                ForensicScreenController ecran = MonterEcran();
                ecran.RendrePourTest(Bandes("clean", "visible", "quiet"), RosterDe4());   // arrête l'auto-chargement
                yield return null;
                // (a) le compteur est BRANCHÉ : un chargement (même sans back joignable) envoie au moins une requête
                ecran.SetToken("jeton-de-controle-sans-valeur");
                yield return ecran.Charger();
                Assert.GreaterOrEqual(ecran.RequetesEmises, 1, "(a) le chargement n'a fait bouger le compteur : il serait muet");
                ecran.RendrePourTest(Bandes("clean", "visible", "quiet"), RosterDe4());   // l'état fabriqué, rétabli
                yield return null; yield return null;
                int avant = ecran.RequetesEmises;

                // (b) la porte : un vrai clic, le raycast de son centre la touche, la vue bascule, aucune requête
                Button porte = Sous("Compteurs/Fenetre2").GetComponent<Button>();
                Assert.IsTrue(AUnGestionnaireDeClic(Toucher((RectTransform)porte.transform)), "(b) le raycast du centre de la porte ne touche aucun gestionnaire : la garde (c) serait vraie à vide");
                Assert.IsTrue(ProductionClickSupport.Click(porte));
                yield return null; yield return null;
                Assert.AreEqual(VueDossier.Acteurs, ecran.Vue, "(b) le clic de production bascule");
                Assert.AreEqual(avant, ecran.RequetesEmises, "(b) la bascule est locale : aucune requête");

                // (c) un « renseignement » éteint (vue acteurs)
                RectTransform rg = (RectTransform)Sous("Elast/Contenu/Acteurs/Acteur0/Renseignement");
                Assert.Greater(rg.rect.width, 0f); Assert.Greater(rg.rect.height, 0f);
                Assert.IsFalse(AUnGestionnaireDeClic(Toucher(rg)), "(c) le « renseignement » éteint ne doit porter aucun gestionnaire de clic");
                Assert.AreEqual(avant, ecran.RequetesEmises, "(c) aucune requête");

                // (c) le pied éteint (vue pistes)
                ecran.Basculer();
                yield return null; yield return null;
                RectTransform pied = (RectTransform)Sous("Pied/BoutonAcheter");
                Assert.Greater(pied.rect.width, 0f); Assert.Greater(pied.rect.height, 0f);
                Assert.IsFalse(AUnGestionnaireDeClic(Toucher(pied)), "(c) « ACHETER DU RENSEIGNEMENT » éteint ne doit porter aucun gestionnaire de clic");
                Assert.AreEqual(avant, ecran.RequetesEmises, "(c) aucune requête");
            }
        }

        private static List<RaycastResult> Toucher(RectTransform rt)
        {
            Vector3 monde = rt.TransformPoint(rt.rect.center);
            var donnees = new PointerEventData(EventSystem.current) { position = RectTransformUtility.WorldToScreenPoint(null, monde) };
            var resultats = new List<RaycastResult>();
            EventSystem.current.RaycastAll(donnees, resultats);
            return resultats;
        }

        private static bool AUnGestionnaireDeClic(List<RaycastResult> resultats)
        {
            foreach (RaycastResult r in resultats)
                if (ExecuteEvents.GetEventHandler<IPointerClickHandler>(r.gameObject) != null) return true;
            return false;
        }

        /// <summary>Le CALCUL pur du dossier, sur des corps fabriqués : les échelles (quatre crans par piste, domaines clos du back), les
        /// pistes constantes lues en UN site, un mot inconnu n'est ni chaud ni calme, l'état vide.</summary>
        [Test]
        [Category("ScreenB7")]
        public void ScreenB7D6_DossierCalculs_Echelles_Constantes_EtatVide()
        {
            Assert.AreEqual(3, DossierCalculs.Pistes.Length);
            foreach (DossierCalculs.Piste p in DossierCalculs.Pistes)
            {
                Assert.AreEqual(DossierCalculs.Crans, p.Echelle.Length, $"{p.Cle} : quatre crans");
                for (int c = 0; c < p.Echelle.Length; c++) Assert.AreEqual(c, DossierCalculs.CranDe(p, p.Echelle[c]));
                Assert.AreEqual(-1, DossierCalculs.CranDe(p, "smouldering"), "un mot inconnu n'a pas de cran");
                Assert.AreEqual(-1, DossierCalculs.CranDe(p, null));
            }
            CollectionAssert.IsEmpty(DossierCalculs.PistesConstantes, "plus aucune piste constante : les livres s'allument sur la réponse (audit comptable)");
            Assert.AreEqual(DossierCalculs.Pistes.Length - 1, DossierCalculs.PistesVivantes(Bandes("clean", "clear", "quiet")), "sans inspection servie, les livres sont éteints");
            // sans `audit_risk_inspection` (back antérieur), une bande « chaude » des livres ne compte pas
            Assert.AreEqual(0, DossierCalculs.PistesChaudes(Bandes("audited", "clear", "quiet")), "les livres éteints ne chauffent pas le compteur");
            Assert.AreEqual(0, DossierCalculs.PistesFranchies(Bandes("audited", "clear", "quiet")));
            Assert.AreEqual(1, DossierCalculs.PistesChaudes(Bandes("clean", "clear", "watched")), "le train de vie, VIVANT, chauffe le compteur");
            Assert.AreEqual(1, DossierCalculs.PistesFranchies(Bandes("clean", "clear", "subpoenaed")), "le train de vie au dernier cran est franchi");
            Assert.AreEqual(1, DossierCalculs.PistesFranchies(Bandes("clean", "glaring", "quiet")));
            Assert.AreEqual(0, DossierCalculs.PistesChaudes(Bandes("clean", "smouldering", "quiet")), "une bande inconnue n'est pas « chaude »");
            Assert.IsTrue(DossierCalculs.EtatVide(Bandes("clean", "clear", "quiet"), new ActeurDto[0]));
            Assert.IsFalse(DossierCalculs.EtatVide(Bandes("clean", "clear", "quiet"), null), "roster non servi ≠ vide");
            Assert.IsFalse(DossierCalculs.EtatVide(null, new ActeurDto[0]), "bandes non servies ≠ vide");
            Assert.IsFalse(DossierCalculs.EtatVide(Bandes("clean", "faint", "quiet"), new ActeurDto[0]));
            Assert.IsFalse(DossierCalculs.EtatVide(Bandes("clean", "clear", "quiet"), new[] { Acteur("clerk", "gone", "x") }));
        }

        /// <summary>Les pistes constantes sont lues en UN SEUL SITE (TD-881) : ni `audit_risk` ni `lifestyle_alarm` ne sont comparés
        /// ailleurs dans le contrôleur — la liste est `DossierCalculs.PistesConstantes`, rien d'autre. Garde de SOURCE.</summary>
        [Test]
        [Category("ScreenB7")]
        public void ScreenB7D7_PistesConstantes_LuesEnUnSeulSite()
        {
            string[] fichiers = System.IO.Directory.GetFiles(System.IO.Path.Combine(Application.dataPath, "Scripts", "Operational", "Forensic"), "*.cs");
            int sites = 0;
            foreach (string f in fichiers)
            {
                string src = System.IO.File.ReadAllText(f);
                sites += System.Text.RegularExpressions.Regex.Matches(src, @"PistesConstantes\s*=").Count;
                Assert.IsFalse(System.Text.RegularExpressions.Regex.IsMatch(src, @"(audit_risk|lifestyle_alarm)_bucket""\s*\)\s*(==|!=)|(==|!=)\s*""(audit_risk|lifestyle_alarm)"),
                    $"{System.IO.Path.GetFileName(f)} compare une piste constante hors de `PistesConstantes`");
            }
            Assert.AreEqual(1, sites, "`PistesConstantes` est DÉCLARÉE en un seul site");
            // CONTRÔLE POSITIF de la regex négative : elle DOIT voir une comparaison écrite en dur (sinon « 0 comparaison » serait vrai à vide)
            const string motif = @"(audit_risk|lifestyle_alarm)_bucket""\s*\)\s*(==|!=)|(==|!=)\s*""(audit_risk|lifestyle_alarm)";
            Assert.IsTrue(System.Text.RegularExpressions.Regex.IsMatch("if (cle == \"audit_risk\") x();", motif), "la regex ne voit pas `cle == \"audit_risk\"`");
            Assert.IsFalse(System.Text.RegularExpressions.Regex.IsMatch("DossierCalculs.PistesConstantes.Contains(cle)", motif));
        }

        // ═══ 4. LES PIXELS (DESIGN v5.2 §6, revue de code M1) — l'écran RENDU dans un banc, jamais ses seuls paramètres ═══════

        /// <summary>Un banc comme celui des gardes de filets : Canvas `ScreenSpaceCamera` en pixels constants sur une cible 540×960 (1 px CSS =
        /// 1,8 px), l'hôte de l'écran PARENTÉ sous lui (donc `CanvasRacine` y bâtit l'écran).</summary>
        private sealed class BancEcran : System.IDisposable
        {
            public const int W = 540, H = 960;
            public readonly RenderTexture Rt; public readonly Camera Cam; public readonly Canvas Canvas;
            private readonly GameObject camGo, canGo;
            public BancEcran()
            {
                Rt = new RenderTexture(W, H, 24, RenderTextureFormat.ARGB32);
                camGo = new GameObject("ecr_cam"); Cam = camGo.AddComponent<Camera>();
                Cam.targetTexture = Rt; Cam.clearFlags = CameraClearFlags.SolidColor; Cam.backgroundColor = Color.black;
                Cam.orthographic = true; Cam.enabled = false;
                canGo = new GameObject("ecr_canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
                Canvas = canGo.GetComponent<Canvas>(); Canvas.renderMode = RenderMode.ScreenSpaceCamera; Canvas.worldCamera = Cam;
                canGo.GetComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            }
            public Transform Racine => canGo.transform;
            public Texture2D Rendre()
            {
                Canvas.ForceUpdateCanvases(); Cam.Render();
                RenderTexture avant = RenderTexture.active; RenderTexture.active = Rt;
                var t = new Texture2D(W, H, TextureFormat.RGB24, false);
                t.ReadPixels(new Rect(0, 0, W, H), 0, 0); t.Apply(); RenderTexture.active = avant;
                return t;
            }
            /// <summary>Le pixel (x, y ; origine en BAS) du point (`fx`, `fy` ∈ [0, 1], origine en bas à gauche) du rect `r`.</summary>
            public Vector2Int Pixel(RectTransform r, float fx, float fy)
            {
                var c = (RectTransform)canGo.transform;
                Vector3 monde = r.TransformPoint(new Vector3(r.rect.xMin + fx * r.rect.width, r.rect.yMin + fy * r.rect.height, 0f));
                Vector3 p = c.InverseTransformPoint(monde);
                return new Vector2Int(Mathf.FloorToInt((p.x - c.rect.xMin) / c.rect.width * W), Mathf.FloorToInt((p.y - c.rect.yMin) / c.rect.height * H));
            }
            public void Dispose()
            {
                Object.DestroyImmediate(canGo); Object.DestroyImmediate(camGo);
                Rt.Release(); Object.DestroyImmediate(Rt);
            }
        }

        private static float Ecart(Color a, Color b) =>
            Mathf.Max(Mathf.Abs(a.r - b.r), Mathf.Max(Mathf.Abs(a.g - b.g), Mathf.Abs(a.b - b.b))) * 255f;

        /// <summary>Les pixels du rect `r` qui diffèrent de plus de 30/255 du `fond` : de l'ENCRE. Un rect sans texte rend 0.</summary>
        private static int EncreDans(Texture2D t, BancEcran banc, RectTransform r, Color fond)
        {
            Vector2Int a = banc.Pixel(r, 0f, 0f), b = banc.Pixel(r, 1f, 1f);
            int n = 0;
            for (int x = Mathf.Max(0, Mathf.Min(a.x, b.x)); x <= Mathf.Min(BancEcran.W - 1, Mathf.Max(a.x, b.x)); x++)
                for (int y = Mathf.Max(0, Mathf.Min(a.y, b.y)); y <= Mathf.Min(BancEcran.H - 1, Mathf.Max(a.y, b.y)); y++)
                    if (Ecart(t.GetPixel(x, y), fond) > 30f) n++;
            return n;
        }

        /// <summary>Compte, sur le segment de `n` pixels qui part de (x, y) dans la direction (dx, dy), ceux à `tol`/255 de `cible`.</summary>
        private static int Compter(Texture2D t, int x, int y, int dx, int dy, int n, Color cible, float tol)
        {
            int k = 0;
            for (int i = 0; i < n; i++) if (Ecart(t.GetPixel(x + i * dx, y + i * dy), cible) <= tol) k++;
            return k;
        }

        /// <summary>L'EFFET, pas les paramètres : l'écran RENDU. (1) vue pistes — au centre de chaque cran, la couleur de la piste (l'orange pour
        /// les trois crans de « visible », le cran vide `#2a3648` au-dessus ; AUCUN cran coloré sur les deux pistes éteintes) ; la porte a son bord
        /// laiton sur `PxTrait(1)` colonnes, la 2ᵉ fenêtre aucun ; la 1ʳᵉ fenêtre a son or en BAS (et pas en haut) ; la note et le « — » ont de
        /// l'encre. (2) vue acteurs — la ligne « parti » est à 45 % : sa silhouette rouge est mêlée à son fond, pas pleine.</summary>
        [UnityTest]
        [Category("ScreenB7")]
        public IEnumerator ScreenB7P1_Pixels_Crans_Porte_Or_Note_EtLeParti()
        {
            var banc = new BancEcran();
            Texture2D t = null;
            try
            {
                hostGo = new GameObject("ForensicScreen", typeof(RectTransform));
                hostGo.transform.SetParent(banc.Racine, false);
                ForensicScreenController ecran = hostGo.AddComponent<ForensicScreenController>();
                ecran.RendrePourTest(AvecCumul(Bandes("clean", "visible", "quiet")), RosterDe4());
                yield return null; yield return null;
                t = banc.Rendre();
                Color vide = new Color32(0x2A, 0x36, 0x48, 0xFF);
                Color orange = DesignTokens.Current.accentWarning, laiton = DesignTokens.Current.hudHairlineGold, dore = DesignTokens.Current.hudMoneyGold;
                int ep = MafiaCleanCity.Shell.EchelleMaquette.PxTrait(1f, (RectTransform)banc.Racine, MafiaCleanCity.Shell.EchelleMaquette.LargeurEcransBrennar6);
                int ep2 = MafiaCleanCity.Shell.EchelleMaquette.PxTrait(2f, (RectTransform)banc.Racine, MafiaCleanCity.Shell.EchelleMaquette.LargeurEcransBrennar6);

                // le HALO des chiffres (juge visuel r2 22/12, B3) : entre les deux zéros de « franchies », une lumière — ni le fond nu, ni un glyphe
                RectTransform chiffre = (RectTransform)Sous("Compteurs/Fenetre1/Nombre");
                Assert.AreEqual("00", Compteur(1), "précondition : deux zéros");
                Vector2Int entre = banc.Pixel(chiffre, 0.5f, 0.5f), loin = banc.Pixel(chiffre, 0.04f, 0.5f);
                Assert.That(Ecart(t.GetPixel(entre.x, entre.y), t.GetPixel(loin.x, loin.y)), Is.InRange(20f, 90f), "pas de halo entre les deux zéros (référence : 39/255 au-dessus du fond)");

                // (1) les crans
                for (int i = 0; i < 3; i++)
                    for (int c = 0; c < 4; c++)
                    {
                        Vector2Int px = banc.Pixel((RectTransform)Sous($"Elast/Contenu/Pistes/Piste{i}/Crans/Cran{c}"), 0.5f, 0.5f);
                        Color vu = t.GetPixel(px.x, px.y);
                        Color attendu = (i == 1 && c <= 2) ? orange : (i == 2 && c == 0) ? ForensicResolvers.CouleurPour(ForensicResolvers.NiveauDe("quiet")) : vide;   // train de vie VIVANT (TD-881) : « quiet » allume le premier cran
                        Assert.LessOrEqual(Ecart(vu, attendu), 8f, $"cran {c} de la piste {i} : pixel {vu} au lieu de {attendu}");
                    }

                // la porte : bord laiton sur ep colonnes (en partant du bord gauche, à mi-hauteur) ; la 2ᵉ fenêtre n'en a aucun
                RectTransform porte = (RectTransform)Sous("Compteurs/Fenetre2"), deux = (RectTransform)Sous("Compteurs/Fenetre1");
                Vector2Int gp = banc.Pixel(porte, 0f, 0.5f), dp = banc.Pixel(deux, 0f, 0.5f);
                Assert.That(Compter(t, gp.x, gp.y, 1, 0, 8, laiton, 10f), Is.InRange(ep - 1, ep + 1), "la porte a son bord laiton");
                Assert.AreEqual(0, Compter(t, dp.x, dp.y, 1, 0, 8, laiton, 10f), "la 2ᵉ fenêtre n'a pas de bord laiton");

                // la 1ʳᵉ fenêtre : l'or de `.fen.ici` en BAS, jamais en haut
                RectTransform ici = (RectTransform)Sous("Compteurs/Fenetre0");
                Vector2Int bas = banc.Pixel(ici, 0.5f, 0f), haut = banc.Pixel(ici, 0.5f, 1f);
                Assert.That(Compter(t, bas.x, bas.y, 0, 1, 12, dore, 10f), Is.InRange(ep2 - 1, ep2 + 1), "l'or de la fenêtre « ici », en bas");
                Assert.AreEqual(0, Compter(t, haut.x, haut.y - 11, 0, 1, 12, dore, 10f), "pas d'or en haut de la fenêtre « ici »");

                // de l'ENCRE là où le texte doit être (des pixels qui DIFFÈRENT du fond : le texte antialiasé n'a presque jamais sa couleur exacte)
                Color fondElast = DesignTokens.Current.surfaceBase, fondPiste = DesignTokens.Current.lieutenantMedallionOuter;
                Assert.GreaterOrEqual(EncreDans(t, banc, (RectTransform)Sous("Elast/Contenu/NotePistes"), fondElast), 20, "la note (ici le cumul des comptables) a de l'encre");
                Assert.GreaterOrEqual(EncreDans(t, banc, (RectTransform)Sous("Elast/Contenu/Pistes/Piste0/Mot"), fondPiste), 4, "le « — » de la piste éteinte a de l'encre");
                Assert.GreaterOrEqual(EncreDans(t, banc, (RectTransform)Sous("Elast/Contenu/Pistes/Piste0/Cle"), fondPiste), 10, "« pas encore sur la table » a de l'encre");

                // (2) la vue acteurs : la ligne « parti » est à 45 %
                ecran.Basculer();
                yield return null; yield return null;
                Object.DestroyImmediate(t); t = banc.Rendre();
                RectTransform vivante = (RectTransform)Sous("Elast/Contenu/Acteurs/Acteur0"), parti = (RectTransform)Sous("Elast/Contenu/Acteurs/Acteur3");
                Color fondVivant = t.GetPixel(banc.Pixel(vivante, 0.02f, 0.5f).x, banc.Pixel(vivante, 0.02f, 0.5f).y);
                Color fondParti = t.GetPixel(banc.Pixel(parti, 0.02f, 0.5f).x, banc.Pixel(parti, 0.02f, 0.5f).y);
                Color elast = t.GetPixel(banc.Pixel((RectTransform)Sous("Elast/Contenu/Acteurs"), 0f, 0.5f).x - 4, banc.Pixel(parti, 0.02f, 0.5f).y);
                Color attenduFond = Color.Lerp(elast, fondVivant, DossierCalculs.OpaciteDuParti);
                Assert.LessOrEqual(Ecart(fondParti, attenduFond), 7f, $"le fond de la ligne « parti » : {fondParti} au lieu de {attenduFond} (45 % de {fondVivant} sur {elast})");
                RectTransform sil = (RectTransform)Sous("Elast/Contenu/Acteurs/Acteur3/Silhouette");
                Vector2Int tete = banc.Pixel(sil, 0.5f, 11f / 16f);
                Color vuTete = t.GetPixel(tete.x, tete.y);
                Color attenduTete = Color.Lerp(elast, DesignTokens.Current.accentDanger, DossierCalculs.OpaciteDuParti);   // la maquette compose le GROUPE : rouge à 45 % sur le fond de la boîte
                Assert.LessOrEqual(Ecart(vuTete, attenduTete), 14f, $"la tête de la silhouette « parti » : {vuTete} au lieu de {attenduTete} (rouge à 45 % SRGB sur son fond ; Unity compose en linéaire : 0,45 recopié rendrait (179, 63, 55))");
                Assert.Greater(Ecart(vuTete, DesignTokens.Current.accentDanger), 40f, "la silhouette « parti » n'est pas en rouge PLEIN");
            }
            finally { if (t != null) Object.DestroyImmediate(t); banc.Dispose(); }
        }

        // ═══ 4. LE CONTENU DANS SON PANNEAU (juge visuel r1, 08/10 — F1, F2, F5) ═══════════════════════════════════════
        //   La classe : « du contenu hors de son panneau ». À 1080×1920 la note s'imprimait sur « loin » (F1) et le 4ᵉ acteur était tranché (F2) ; `journal.tsv` ne le voyait pas, ni aucune garde
        //   de PARAMÈTRES. Ces gardes sont STRUCTURELLES (vraies à toute hauteur) : (a) la boîte élastique est une fenêtre DÉFILANTE sur un contenu qui épouse ses enfants ; (b) aucun texte n'est écrasé
        //   sous sa hauteur préférée ; (c) la note est SOUS les cartes ; (d) sous une fenêtre volontairement trop basse, le contenu défile et sa dernière ligne est ATTEIGNABLE.

        private static Rect Monde(RectTransform r)
        {
            var c = new Vector3[4]; r.GetWorldCorners(c);
            return new Rect(c[0].x, c[0].y, c[2].x - c[0].x, c[2].y - c[0].y);
        }

        [UnityTest]
        [Category("ScreenB7")]
        public IEnumerator ScreenB7G1_ContenuDansSonPanneau_JamaisTranche_NiImprimeSurLeReste()
        {
            var banc = new BancEcran();
            try
            {
                hostGo = new GameObject("ForensicScreen", typeof(RectTransform));
                hostGo.transform.SetParent(banc.Racine, false);
                ForensicScreenController ecran = hostGo.AddComponent<ForensicScreenController>();
                var vues = new (string nom, GetForensicResponseDto bandes, ActeurDto[] acteurs, string derniere)[]
                {
                    ("pistes", AvecCumul(Bandes("clean", "visible", "quiet")), RosterDe4(), "Elast/Contenu/NotePistes"),
                    ("acteurs", Bandes("clean", "visible", "quiet"), RosterDe4(), "Elast/Contenu/Acteurs/Acteur3"),
                };
                foreach (var vue in vues)
                {
                    ecran.RendrePourTest(vue.bandes, vue.acteurs);
                    if (vue.nom == "acteurs") ecran.Basculer();
                    yield return null; yield return null;
                    Canvas.ForceUpdateCanvases();

                    // (a) la fenêtre défilante, son contenu
                    MafiaCleanCity.Shell.ListeDefilante fen = ecran.FenetreDefilante;
                    Assert.IsNotNull(fen, vue.nom + " : la boîte élastique n'est pas une ListeDefilante");
                    RectTransform elast = (RectTransform)Sous("Elast"), contenu = (RectTransform)Sous("Elast/Contenu");
                    Assert.AreSame(elast, fen.Defilement.viewport, vue.nom + " : la fenêtre est la boîte élastique");
                    Assert.AreSame(contenu, fen.Defilement.content, vue.nom + " : le contenu défilant");

                    // (b) aucun texte écrasé sous sa hauteur préférée (la forme exacte de F1 : le texte sort de sa carte)
                    foreach (TMPro.TextMeshProUGUI t in contenu.GetComponentsInChildren<TMPro.TextMeshProUGUI>(false))
                    {
                        t.ForceMeshUpdate();
                        Assert.LessOrEqual(t.preferredHeight, t.rectTransform.rect.height + 1f,
                            $"{vue.nom} : « {Nu(t.text)} » ({t.name}) est écrasé : il lui faut {t.preferredHeight:0.#}, il a {t.rectTransform.rect.height:0.#}");
                    }
                    // le contenu va jusqu'au bout de ses enfants (aucun enfant ne déborde du contenu défilant)
                    Rect rc = Monde(contenu);
                    foreach (RectTransform enfant in contenu)
                        if (enfant.gameObject.activeSelf)
                            Assert.GreaterOrEqual(Monde(enfant).yMin, rc.yMin - 0.5f, vue.nom + " : " + enfant.name + " sort sous le contenu");

                    // (c) la note est SOUS les cartes, jamais dessus
                    if (vue.nom == "pistes")
                        Assert.LessOrEqual(Monde((RectTransform)Sous("Elast/Contenu/NotePistes")).yMax, Monde((RectTransform)Sous("Elast/Contenu/Pistes")).yMin + 0.5f,
                            "la note recouvre les cartes");

                    // (d) fenêtre trop BASSE : le contenu défile, le fondu le dit, la dernière ligne est atteignable
                    LayoutElement le = elast.GetComponent<LayoutElement>();
                    float minAvant = le.minHeight, prefAvant = le.preferredHeight, flexAvant = le.flexibleHeight;
                    float basse = Mathf.Max(8f, contenu.rect.height * 0.5f);   // en unités du CANVAS (le LayoutElement), pas en unités monde
                    le.minHeight = basse; le.preferredHeight = basse; le.flexibleHeight = 0f;
                    LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)RacineEcran().transform);
                    yield return null; Canvas.ForceUpdateCanvases();
                    fen.Rafraichir();
                    Assert.IsTrue(fen.ContenuDepasse, vue.nom + " : la fenêtre est basse, le contenu doit se dire « il y a une suite »");
                    fen.Defilement.verticalNormalizedPosition = 0f;
                    Canvas.ForceUpdateCanvases(); fen.Rafraichir();
                    Rect fenetre = Monde(elast), derniere = Monde((RectTransform)Sous(vue.derniere));
                    Assert.GreaterOrEqual(derniere.yMin, fenetre.yMin - 1f, vue.nom + " : la dernière ligne reste hors de la fenêtre au bout de la course (inatteignable)");
                    le.minHeight = minAvant; le.preferredHeight = prefAvant; le.flexibleHeight = flexAvant;
                }
            }
            finally { banc.Dispose(); }
        }

        /// <summary>Juge visuel r-22/12 (B1, B2, B3, C2) — la colonne COURTE : le dock publié (les 255 px mesurés à 1920, ramenés au banc), les
        /// pistes et les quatre acteurs se lisent SANS défiler. Structure d'abord (la lueur de chaque fenêtre sous ses textes, le libellé du geste
        /// centré). Contrôle positif : `Resserre` est vrai, donc les cotes de la maquette débordaient ; sans dock, il est faux.</summary>
        [UnityTest]
        [Category("ScreenB7")]
        public IEnumerator ScreenB7G2_ColonneCourte_PistesEtActeursTiennentSansDefiler()
        {
            float hautAvant = MafiaCleanCity.Shell.ShellChrome.TopInsetPx, basAvant = MafiaCleanCity.Shell.ShellChrome.BottomInsetPx;
            foreach (bool dock in new[] { true, false })
            {
                var banc = new BancEcran();
                try
                {
                    MafiaCleanCity.Shell.ShellChrome.PublierInsets(0f, dock ? 255f * BancEcran.W / 1080f : 0f);
                    hostGo = new GameObject("ForensicScreen", typeof(RectTransform));
                    hostGo.transform.SetParent(banc.Racine, false);
                    ForensicScreenController ecran = hostGo.AddComponent<ForensicScreenController>();
                    ecran.RendrePourTest(AvecCumul(Bandes("clean", "visible", "quiet")), RosterDe4());
                    foreach (VueDossier vue in new[] { VueDossier.Pistes, VueDossier.Acteurs })
                    {
                        if (vue == VueDossier.Acteurs) ecran.Basculer();
                        yield return null; yield return null;
                        Canvas.ForceUpdateCanvases();
                        Assert.AreEqual(vue, ecran.Vue, "précondition : la vue montrée");
                        for (int i = 0; i < 3; i++)
                        {
                            Transform lueur = Sous($"Compteurs/Fenetre{i}/Lueur");
                            Assert.IsNotNull(lueur.GetComponent<CanvasRenderer>(), "la lueur sans CanvasRenderer ne dessine rien");
                            Assert.Less(lueur.GetSiblingIndex(), Sous($"Compteurs/Fenetre{i}/Nombre").GetSiblingIndex(), "la lueur est SOUS le chiffre");
                        }
                        if (vue == VueDossier.Acteurs)
                            Assert.AreEqual(TMPro.TextAlignmentOptions.Center,
                                Sous("Elast/Contenu/Acteurs/Acteur0/Renseignement/Libelle").GetComponent<TMPro.TextMeshProUGUI>().alignment);
                        Assert.AreEqual(dock, ecran.Resserre, vue + " : la colonne se resserre sous le dock, et seulement là");
                        // B1 (juge visuel r2 22/12) : au RENDU, du jour entre le cerne d'or et la plaque de titre (7,5 px CSS dans la maquette)
                        Texture2D t = banc.Rendre();
                        Vector2Int haut = banc.Pixel((RectTransform)Sous("Enseigne"), 0.5f, 1f);
                        int jour = 0;
                        while (haut.y + jour < BancEcran.H - 1 && Ecart(t.GetPixel(haut.x, haut.y + jour), DesignTokens.Current.hudHairlineGold) > 40f) jour++;
                        Object.DestroyImmediate(t);
                        Assert.That(jour, Is.InRange(Mathf.RoundToInt(5f * BancEcran.W / 300f), Mathf.RoundToInt(10f * BancEcran.W / 300f)), vue + " : la plaque colle au cadre (ou le cerne est introuvable)");
                        Assert.LessOrEqual(((RectTransform)Sous("Elast/Contenu")).rect.height, ((RectTransform)Sous("Elast")).rect.height + 1f,
                            vue + " : le contenu dépasse la boîte, il faut défiler");
                    }
                }
                finally
                {
                    MafiaCleanCity.Shell.ShellChrome.PublierInsets(hautAvant, basAvant);
                    Object.DestroyImmediate(GameObject.Find("ForensicRoot"));
                    Object.DestroyImmediate(hostGo);
                    banc.Dispose();
                }
            }
        }

        // ═══ AUDIT COMPTABLE C1 — corps FABRIQUÉS : la piste des livres s'allume sur la réponse ═══════════════════════════════

        private const string N2 = "Vos livres\u00A0: personne ne les a encore ouverts.";
        private const string N3 = "Les chiffres sonnent faux. Cessez d’y blanchir un temps, ou mettez-y un comptable.";
        private const string N4 = "Encore un contrôle raté et ils se servent. Cessez d’y blanchir, ou mettez-y un comptable.";
        private const string N5 = "Ils ont pris leur part. Les livres repartent de zéro.";
        private const string N6 = "Un comptable tient ces livres. Si plus rien ne cloche, ça retombera.";
        private const string CumulDit = "Vos comptables ont touché";

        private static GetForensicResponseDto Livres(string bande, string inspection = "done") => new GetForensicResponseDto
        {
            audit_risk_bucket = bande, effluent_visibility_bucket = "clear", lifestyle_alarm_bucket = "quiet",
            audit_risk_inspection = inspection, effluent_visibility_inspection = "done", audit_risk_building_id = bande == "clean" ? null : "facade-1",
        };

        private static MafiaCleanCity.Shell.BatimentPossedeDto Batiment(string id, params string[] lieutenants) =>
            new MafiaCleanCity.Shell.BatimentPossedeDto
            {
                building = id, lieutenant_ids = lieutenants,
                name_i18n = new MafiaCleanCity.Shell.NomDeBatimentI18nDto { key = "test.nom." + id },
            };

        private static LieutenantRowDto Poste(string id, string archetype) => new LieutenantRowDto { lieutenant_id = id, archetype = archetype };

        /// <summary>Le nom de façade le plus LONG que la colonne doive porter (gabarit servi `{enseigne} — {district}, îlot {block}, n° {rang}`).</summary>
        private const string NomLong = "Blanchisserie des Trois Ponts — La Lisière des Docks, îlot 1501, n° 12";

        private static void ServirLesNoms(params (string cle, string mot)[] autres)
        {
            var mots = new Dictionary<string, string> { ["test.nom.facade-1"] = "Chez Norwan", ["test.nom.facade-2"] = "Chez Vesk" };
            foreach ((string cle, string mot) in autres) mots[cle] = mot;
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", mots);
        }

        private string Note() => Sous("Elast/Contenu/NotePistes").gameObject.activeSelf ? Texte("Elast/Contenu/NotePistes") : "";

        private int CransAllumes(int piste)
        {
            Color vide = new Color32(0x2A, 0x36, 0x48, 0xFF);
            int n = 0;
            for (int c = 0; c < 4; c++) if (!Meme(Sous($"Elast/Contenu/Pistes/Piste{piste}/Crans/Cran{c}").GetComponent<Image>().color, vide)) n++;
            return n;
        }

        [UnityTest]
        [Category("ScreenB7")]
        public IEnumerator ScreenB7A1_SansLaCle_LivresEteints_EtPlusDePhraseRassurante()
        {
            ForensicScreenController ecran = MonterEcran();
            var d = Bandes("watched", "clear", "quiet");
            ecran.RendrePourTest(d, RosterDe4());
            yield return null; yield return null;
            Assert.AreEqual("—", Texte("Elast/Contenu/Pistes/Piste0/Mot"));
            Assert.AreEqual(0, CransAllumes(0));
            Assert.AreEqual("", Note(), "ni alerte, ni « personne ne regarde »");
            ecran.RendrePourTest(AvecCumul(d), RosterDe4());
            yield return null; yield return null;
            StringAssert.StartsWith(CumulDit, Note(), "le cumul seul, sans saut de ligne devant");
        }

        /// <summary>`never` passe AVANT la clé de libellé servie. Le catalogue CONNAÎT ces clés (sinon le test serait vert même à priorité inverse) :
        /// contrôle positif, le même corps en `done` montre le libellé servi.</summary>
        [UnityTest]
        [Category("ScreenB7")]
        public IEnumerator ScreenB7A2_Jamais_PasseAvantLaCleServie_LivresEtCuves()
        {
            ForensicScreenController ecran = MonterEcran();
            try
            {
                ServirLesNoms(("forensic.cran.rien_a_signaler", "rien à signaler"), ("forensic.cran.invisible", "LIBELLE CUVES"));
                var d = Livres("clean", "never");
                d.effluent_visibility_inspection = "never";
                d.audit_risk_label_key = "forensic.cran.rien_a_signaler";
                d.effluent_visibility_label_key = "forensic.cran.invisible";
                ecran.RendrePourTest(d, RosterDe4());
                yield return null; yield return null;
                for (int i = 0; i < 2; i++)
                {
                    Assert.AreEqual("jamais regardé", Texte($"Elast/Contenu/Pistes/Piste{i}/Mot"), $"piste {i}");
                    Assert.AreEqual(0, CransAllumes(i), $"piste {i} : aucun cran");
                    Assert.AreEqual("", Texte($"Elast/Contenu/Pistes/Piste{i}/Cle"), $"piste {i} : rien sous le mot");
                }
                Assert.AreEqual(0, DossierCalculs.PistesChaudes(d));
                Assert.AreEqual(N2, Note());

                d.audit_risk_inspection = "done"; d.effluent_visibility_inspection = "done";
                ecran.RendrePourTest(d, RosterDe4());
                yield return null; yield return null;
                Assert.AreEqual("rien à signaler", Texte("Elast/Contenu/Pistes/Piste0/Mot"), "CONTRÔLE POSITIF : la clé servie est bien connue");
                Assert.AreEqual("LIBELLE CUVES", Texte("Elast/Contenu/Pistes/Piste1/Mot"), "CONTRÔLE POSITIF : idem pour les cuves");
                Assert.AreEqual(1, CransAllumes(0));
                Assert.AreEqual("", Note(), "`done` et `clean` : aucune note");
            }
            finally { MafiaCleanCity.I18n.I18nCatalog.Oublier(); }
        }

        [UnityTest]
        [Category("ScreenB7")]
        public IEnumerator ScreenB7A3_JamaisPartout_RosterVide_LaVueResteVide()
        {
            ForensicScreenController ecran = MonterEcran();
            var d = Livres("clean", "never");
            d.effluent_visibility_inspection = "never";
            ecran.RendrePourTest(d, new ActeurDto[0]);
            yield return null; yield return null;
            Assert.AreEqual(VueDossier.Vide, ecran.Vue);
        }

        [UnityTest]
        [Category("ScreenB7")]
        public IEnumerator ScreenB7A4_LaFacadeNommee_SousLesLivres()
        {
            ForensicScreenController ecran = MonterEcran();
            try
            {
                ServirLesNoms();
                var miens = new[] { Batiment("facade-2"), Batiment("facade-1") };
                foreach (string bande in new[] { "watched", "flagged", "audited" })
                {
                    ecran.RendrePourTest(Livres(bande), RosterDe4(), null, null, miens);
                    yield return null; yield return null;
                    Assert.AreEqual("Chez Norwan", Texte("Elast/Contenu/Pistes/Piste0/Cle"), bande);
                }
                ecran.RendrePourTest(Livres("watched"), RosterDe4());   // me/buildings en erreur
                yield return null; yield return null;
                Assert.AreEqual("une de vos façades", Texte("Elast/Contenu/Pistes/Piste0/Cle"));
                ecran.RendrePourTest(Livres("watched"), RosterDe4(), null, null, new[] { Batiment("facade-2") });   // identifiant inconnu
                yield return null; yield return null;
                Assert.AreEqual("une de vos façades", Texte("Elast/Contenu/Pistes/Piste0/Cle"));
                ecran.RendrePourTest(Livres("clean"), RosterDe4(), null, null, miens);
                yield return null; yield return null;
                Assert.AreEqual("", Texte("Elast/Contenu/Pistes/Piste0/Cle"), "`clean` : ligne vide");
            }
            finally { MafiaCleanCity.I18n.I18nCatalog.Oublier(); }
        }

        /// <summary>Une note par état ; N3, N4 et N6 taisent le cumul, N5 le garde. N6 exige un comptable sur la façade NOMMÉE.</summary>
        [UnityTest]
        [Category("ScreenB7")]
        public IEnumerator ScreenB7A5_UneNoteParBande_LeComptableDeLaFacadeNommee()
        {
            ForensicScreenController ecran = MonterEcran();
            var roster = new[] { Poste("lt-cuisine", "COOK"), Poste("lt-compta", "BOOKKEEPER") };
            var notes = new HashSet<string>();
            IEnumerator Rendu(string bande, MafiaCleanCity.Shell.BatimentPossedeDto[] miens)
            {
                ecran.RendrePourTest(AvecCumul(Livres(bande)), RosterDe4(), null, null, miens, roster);
                yield return null; yield return null;
            }
            var sansComptable = new[] { Batiment("facade-1", "lt-cuisine"), Batiment("facade-2", "lt-compta") };
            var avecComptable = new[] { Batiment("facade-1", "lt-cuisine", "lt-compta") };

            yield return Rendu("watched", sansComptable);
            Assert.AreEqual(N3, Note()); Assert.AreEqual(2, CransAllumes(0)); notes.Add(Note());
            yield return Rendu("flagged", sansComptable);
            Assert.AreEqual(N4, Note(), "un comptable sur une AUTRE façade ne compte pas"); Assert.AreEqual(3, CransAllumes(0)); notes.Add(Note());
            foreach (string bande in new[] { "watched", "flagged" })
            {
                yield return Rendu(bande, avecComptable);
                Assert.AreEqual(N6, Note(), bande);
                StringAssert.DoesNotContain("mettez-y un comptable", Note());
            }
            notes.Add(Note());
            yield return Rendu("audited", sansComptable);
            StringAssert.StartsWith(N5 + "\n" + CumulDit, Note()); notes.Add(Note());
            yield return Rendu("clean", sansComptable);
            StringAssert.StartsWith(CumulDit, Note()); notes.Add(Note());
            notes.Add(ForensicScreenController.NoteDesPistes(Livres("clean", "never")));
            Assert.AreEqual(6, notes.Count, "notes toutes distinctes");
        }

        /// <summary>La colonne COURTE (dock) sous `flagged`, avec un cumul servi et le nom de façade le plus long : le contenu tient sans défiler,
        /// aucun texte n'est écrasé, la note reste sous les cartes.</summary>
        [UnityTest]
        [Category("ScreenB7")]
        public IEnumerator ScreenB7G3_ColonneCourte_Flagged_NomLong_TientSansDefiler()
        {
            float hautAvant = MafiaCleanCity.Shell.ShellChrome.TopInsetPx, basAvant = MafiaCleanCity.Shell.ShellChrome.BottomInsetPx;
            var banc = new BancEcran();
            try
            {
                ServirLesNoms(("test.nom.facade-1", NomLong));
                MafiaCleanCity.Shell.ShellChrome.PublierInsets(0f, 255f * BancEcran.W / 1080f);
                hostGo = new GameObject("ForensicScreen", typeof(RectTransform));
                hostGo.transform.SetParent(banc.Racine, false);
                ForensicScreenController ecran = hostGo.AddComponent<ForensicScreenController>();
                ecran.RendrePourTest(AvecCumul(Livres("flagged")), RosterDe4(), null, null, new[] { Batiment("facade-1") }, new LieutenantRowDto[0]);
                yield return null; yield return null;
                Canvas.ForceUpdateCanvases();
                Assert.AreEqual(NomLong, Texte("Elast/Contenu/Pistes/Piste0/Cle"), "précondition : le nom long est posé");
                Assert.AreEqual(N4, Note(), "précondition : l'alerte est montrée");
                RectTransform contenu = (RectTransform)Sous("Elast/Contenu");
                Assert.LessOrEqual(contenu.rect.height, ((RectTransform)Sous("Elast")).rect.height + 1f, "le contenu dépasse la boîte, il faut défiler");
                foreach (TMPro.TextMeshProUGUI t in contenu.GetComponentsInChildren<TMPro.TextMeshProUGUI>(false))
                {
                    t.ForceMeshUpdate();
                    Assert.LessOrEqual(t.preferredHeight, t.rectTransform.rect.height + 1f, $"« {Nu(t.text)} » ({t.name}) est écrasé");
                }
                Assert.LessOrEqual(Monde((RectTransform)Sous("Elast/Contenu/NotePistes")).yMax, Monde((RectTransform)Sous("Elast/Contenu/Pistes")).yMin + 0.5f,
                    "la note recouvre les cartes");
            }
            finally
            {
                MafiaCleanCity.Shell.ShellChrome.PublierInsets(hautAvant, basAvant);
                MafiaCleanCity.I18n.I18nCatalog.Oublier();
                Object.DestroyImmediate(GameObject.Find("ForensicRoot"));
                Object.DestroyImmediate(hostGo);
                banc.Dispose();
            }
        }

        /// <summary>F3 — chaque bande de l'effluent dit le MOT DE SON CRAN (cadre 143 : invisible · des traces · ça se voit · ça saute aux yeux), jamais la phrase de sa gravité.
        /// Le mot est épinglé EN DUR : l'ancien test comparait `Phrase("visible")` à lui-même.</summary>
        [Test]
        public void ScreenB7F3_LEffluent_DitLeMotDeSonCran_PasLaPhraseDeSaGravite()
        {
            Assert.AreEqual("invisible", ForensicResolvers.Phrase("clear"));
            Assert.AreEqual("des traces", ForensicResolvers.Phrase("faint"));
            Assert.AreEqual("ça se voit", ForensicResolvers.Phrase("visible"));
            Assert.AreEqual("Ça saute aux yeux", ForensicResolvers.Phrase("glaring"));
            StringAssert.DoesNotContain("loin", ForensicResolvers.Phrase("visible"));
        }

        /// <summary>F4 — une valeur SERVIE sans accolades reprend l'emphase du littéral (la valeur servie gagne, l'emphase de la maquette reste).</summary>
        [Test]
        public void ScreenB7F4_UneValeurServieSansAccolades_ReprendLEmphaseDuLitteral()
        {
            const string litteral = "elles disent que {vous n’avez pas encore commencé}.";
            Assert.AreEqual("elles disent que {vous n’avez pas encore commencé}.", ForensicScreenController.ReposerLesEmphases("elles disent que vous n’avez pas encore commencé.", litteral));
            Assert.AreEqual("déjà {servi} ainsi", ForensicScreenController.ReposerLesEmphases("déjà {servi} ainsi", litteral), "un texte servi qui a ses accolades est laissé tel quel");
            Assert.AreEqual("a different text", ForensicScreenController.ReposerLesEmphases("a different text", litteral), "un fragment introuvable (autre langue) n'est pas forcé");
            Assert.AreEqual("a {b} c {d}", ForensicScreenController.ReposerLesEmphases("a b c d", "a {b} c {d}"), "plusieurs fragments");
            Assert.IsNull(ForensicScreenController.ReposerLesEmphases(null, litteral));
        }

        // ═══ 4. Q1 — le NOM de l'avocat sur la ligne de l'acteur (GET /v1/me/legal, MESURÉ le 08/10) ═══════════════════════════

        /// <summary>Le corps RÉEL de `GET /v1/me/legal` (compte joueur, 08/10 12:59, `mesures/me_legal.json` du juge-données de ㊴), octet pour octet
        /// sur `payload`. Les deux témoins qui font la jointure : `lawyerId` ici = `actorRef` de `actors_plein.json`.</summary>
        private const string CorpsLegalReel =
            "{\"payload\":{\"data\":{\"activeCases\":[],\"lawyerRoster\":[{\"lawyerId\":\"7abe1833-237a-4817-a247-dda968ae569d\",\"lawyerLabel\":\"Maître Norwan\"," +
            "\"lawyerNameI18n\":{\"key\":\"game.fiction.lawyer.name\",\"params\":{\"nom\":\"Maître Norwan\"}},\"lawyerLabelI18n\":{\"key\":\"game.legal.lawyer_tier.boutique\",\"params\":{}}," +
            "\"tier\":\"boutique\",\"retainer\":false,\"activeCaseCount\":0}]}}}";
        private const string RefAvocatReel = "7abe1833-237a-4817-a247-dda968ae569d";

        private static Dictionary<string, string> NomsDuCorps(string corps) =>
            DossierCalculs.NomsDesAvocats(JsonUtility.FromJson<GetLegalEnvelope>(corps)?.payload?.data?.lawyerRoster);

        private string ReferenceDeLaLigne(int i) => Texte($"Elast/Contenu/Acteurs/Acteur{i}/Identite/Reference");

        /// <summary>Q1 : le corps RÉEL se lit (`params` est un mot réservé C# : `@params` doit sérialiser « params »), et la jointure par l'id rend « Maître Norwan ».</summary>
        [Test]
        [Category("ScreenB7")]
        public void ScreenB7Q1a_LeCorpsReel_DonneLeNomDeLAvocat_ParSonId()
        {
            Dictionary<string, string> noms = NomsDuCorps(CorpsLegalReel);
            Assert.AreEqual(1, noms.Count);
            Assert.AreEqual("Maître Norwan", noms[RefAvocatReel], "le NOM de la personne, pas le tier (`lawyerLabelI18n`)");
            Assert.AreEqual("Maître Norwan", DossierCalculs.NomOuRef(Acteur("lawyer", "steady", RefAvocatReel), noms));
            // contrôle négatif : un autre id ne reçoit PAS ce nom (une jointure qui ignore l'id rougit ici)
            Assert.AreEqual("ia.actor.0000", DossierCalculs.NomOuRef(Acteur("lawyer", "steady", "00000000-aaaa"), noms));
            // un clerk n'a aucune route qui le nomme, même si son id était au dictionnaire
            Assert.AreEqual("ia.actor.7abe", DossierCalculs.NomOuRef(Acteur("clerk", "steady", RefAvocatReel), noms));
            Assert.AreEqual("ia.actor.7abe", DossierCalculs.NomOuRef(Acteur("lawyer", "steady", RefAvocatReel), null), "route en erreur ⇒ la référence");
        }

        /// <summary>Q1 : la SENTINELLE du back (`unknown_lawyer`, colonne nulle) et un nom vide ne sont pas des noms.</summary>
        [Test]
        [Category("ScreenB7")]
        public void ScreenB7Q1b_LaSentinelleEtLeNomVide_NeSontPasDesNoms()
        {
            string sentinelle = CorpsLegalReel.Replace("\"nom\":\"Maître Norwan\"", "\"nom\":\"unknown_lawyer\"");
            string vide = CorpsLegalReel.Replace("\"nom\":\"Maître Norwan\"", "\"nom\":\"\"");
            Assert.AreNotEqual(CorpsLegalReel, sentinelle, "le remplacement a bien eu lieu (anti-vacuité)");
            Assert.AreEqual(0, NomsDuCorps(sentinelle).Count);
            Assert.AreEqual(0, NomsDuCorps(vide).Count);
            Assert.AreEqual(0, DossierCalculs.NomsDesAvocats(null).Count);
        }

        /// <summary>Q1, RENDU : la ligne de l'avocat porte son nom (sans « ia.actor. »), celle du greffier garde sa référence ; et sans noms servis, les références.</summary>
        [UnityTest]
        [Category("ScreenB7")]
        public IEnumerator ScreenB7Q1c_LaLigneDeLAvocat_PorteSonNom_LeGreffierSaReference()
        {
            ForensicScreenController ecran = MonterEcran();
            ActeurDto[] roster = { Acteur("lawyer", "steady", RefAvocatReel), Acteur("clerk", "nervous", "9c07bbbb") };
            ecran.RendrePourTest(Bandes("clean", "visible", "quiet"), roster, NomsDuCorps(CorpsLegalReel));
            yield return null;
            ecran.Basculer();
            yield return null; yield return null;
            Assert.AreEqual("Maître Norwan", ReferenceDeLaLigne(0));
            StringAssert.DoesNotContain("ia.actor.", ReferenceDeLaLigne(0));
            Assert.AreEqual("ia.actor.9c07", ReferenceDeLaLigne(1), "un greffier : aucune route ne le nomme");

            ecran.RendrePourTest(Bandes("clean", "visible", "quiet"), roster, null);   // la route des noms en erreur
            yield return null; yield return null;
            Assert.AreEqual("ia.actor.7abe", ReferenceDeLaLigne(0), "sans noms servis, la référence d'avant");
            Assert.IsFalse(ecran.NomsIndisponibles && ecran.DerniereErreur != null, "l'erreur des noms ne pose pas de bandeau d'erreur");
        }

        /// <summary>Q1, EFFET (pas le paramètre) : le nom le plus long qu'on puisse servir reste DANS la colonne d'identité, sur une ligne, et ne déplace ni le
        /// mot de statut ni la hauteur de la ligne — mesuré en rects, contre le rendu du nom COURT.</summary>
        [UnityTest]
        [Category("ScreenB7")]
        public IEnumerator ScreenB7Q1d_UnNomTresLong_RestePEnColonne_SansDeplacerLeStatut()
        {
            ForensicScreenController ecran = MonterEcran();
            ActeurDto[] roster = { Acteur("lawyer", "steady", RefAvocatReel) };
            ecran.RendrePourTest(Bandes("clean", "visible", "quiet"), roster, new Dictionary<string, string> { [RefAvocatReel] = "Maître Norwan" });
            yield return null; ecran.Basculer(); yield return null; yield return null;
            Canvas.ForceUpdateCanvases();
            var court = (RectTransform)Sous("Elast/Contenu/Acteurs/Acteur0/Statut");
            Vector2 posCourt = court.anchoredPosition; float largCourt = court.rect.width;
            float hautCourt = ((RectTransform)Sous("Elast/Contenu/Acteurs/Acteur0")).rect.height;

            string tresLong = "Maître Montgomery-Vanderbilt-Ferrand de la Haute-Garenne";
            ecran.RendrePourTest(Bandes("clean", "visible", "quiet"), roster, new Dictionary<string, string> { [RefAvocatReel] = tresLong });
            yield return null; yield return null;
            Canvas.ForceUpdateCanvases();
            var ligne = (RectTransform)Sous("Elast/Contenu/Acteurs/Acteur0");
            var statut = (RectTransform)Sous("Elast/Contenu/Acteurs/Acteur0/Statut");
            var identite = (RectTransform)Sous("Elast/Contenu/Acteurs/Acteur0/Identite");
            var reference = (RectTransform)Sous("Elast/Contenu/Acteurs/Acteur0/Identite/Reference");
            Assert.AreEqual(tresLong, Texte("Elast/Contenu/Acteurs/Acteur0/Identite/Reference"), "le nom est rendu en entier dans le texte (la coupe est visuelle)");
            Assert.LessOrEqual(reference.rect.width, identite.rect.width + 0.5f, "la référence ne déborde pas la colonne d'identité");
            Assert.AreEqual(largCourt, statut.rect.width, 0.5f, "le mot de statut garde sa largeur");
            Assert.AreEqual(hautCourt, ligne.rect.height, 0.5f, "une seule ligne : la hauteur de la rangée ne bouge pas");
            Assert.LessOrEqual(Mathf.Abs(statut.anchoredPosition.x - posCourt.x), ligne.rect.width * 0.5f, "(anti-vacuité : le statut est bien mesuré)");
            TMPro.TextMeshProUGUI t = reference.GetComponent<TMPro.TextMeshProUGUI>();
            Assert.IsFalse(t.enableWordWrapping, "une ligne");
            Assert.AreEqual(TMPro.TextOverflowModes.Ellipsis, t.overflowMode);
            Assert.IsTrue(t.isTextTruncated, "le nom très long est coupé par « … » (sinon la garde ne voit rien)");
        }

        /// <summary>Q1, COMPTE : la route des noms n'est demandée QU'avec un avocat au roster (le compteur de requêtes de l'écran) — ici sur l'aiguillage pur.</summary>
        [Test]
        [Category("ScreenB7")]
        public void ScreenB7Q1e_LesNomsNeSeDemandentQuAvecUnAvocat()
        {
            Assert.IsTrue(DossierCalculs.AUnAvocat(new[] { Acteur("clerk", "steady", "a"), Acteur("lawyer", "steady", "b") }));
            Assert.IsFalse(DossierCalculs.AUnAvocat(new[] { Acteur("clerk", "steady", "a") }));
            Assert.IsFalse(DossierCalculs.AUnAvocat(new ActeurDto[0]));
            Assert.IsFalse(DossierCalculs.AUnAvocat(null));
        }

        // ═══ 5. Q5 — le NOM du lieutenant sur la piste du train de vie (clé ADDITIVE du back, option B, décision f2 08/10) ═══════════

        private static DossierCalculs.Piste PisteTrainDeVie(bool vivante) =>
            new DossierCalculs.Piste(DossierCalculs.CleDeLaPisteNommee, "le train de vie d’un lieutenant", vivante, "quiet", "noticed", "watched", "subpoenaed");

        private static GetForensicResponseDto CorpsNomme(string bande, string nom) =>
            new GetForensicResponseDto { audit_risk_bucket = "clean", effluent_visibility_bucket = "clear", lifestyle_alarm_bucket = bande, lifestyle_lieutenant_name = nom };

        private static string TitreDeMaquette(DossierCalculs.Piste p) => MafiaCleanCity.I18n.Libelle.De("forensic", "bloc", p.Titre);

        // ── GARDE D'ARRIVÉE (11/11, TD-881 partie lifestyle) — un corps RÉEL de la pile, pas une bande fabriquée ──
        // Corps de `GET /v1/me/forensic` @X-Server-Build 8d0184a4, compte JETABLE dont la ligne `lifestyle_audit_state` du lieutenant « Lt. Ilm » a été passée par UPDATE SQL à
        // consecutive_flag_months=2 / last_gap=15000 / tail_ramp_stage='passive' (état POSÉ par SQL, DÉCLARÉ ; l'atteinte réelle passe par le tick standing-gap-heat) ; copie de
        // `Logs/td-pile-8d0184a4/10-forensic-watched-sql.json` (`payload.data` seul).
        private const string CorpsForensicWatchedReel = "{\"payload\":{\"data\":{\"audit_risk_bucket\":\"clean\",\"effluent_visibility_bucket\":\"clear\",\"lifestyle_alarm_bucket\":\"watched\",\"lifestyle_lieutenant_name\":\"Lt. Ilm\",\"audit_risk_label_key\":\"forensic.cran.rien_a_signaler\",\"effluent_visibility_label_key\":\"forensic.cran.invisible\",\"lifestyle_alarm_label_key\":\"forensic.gravite.on_vous_regarde\"}}}";

        /// <summary>La garde : bande du train de vie AU-DESSUS du premier cran ET nom servi ⇒ la piste est VIVANTE et son titre porte le nom. Prend la liste des pistes en paramètre pour que son contrôle positif
        /// (la piste remise en constante) puisse la faire rougir sans toucher au code de production.</summary>
        private static bool ArriveeDeLaPisteNommee(DossierCalculs.Piste[] pistes, GetForensicResponseDto d)
        {
            foreach (DossierCalculs.Piste p in pistes)
            {
                if (p.Cle != DossierCalculs.CleDeLaPisteNommee) continue;
                bool hors = System.Array.IndexOf(p.Echelle, d.lifestyle_alarm_bucket) > 0;
                return hors && p.Vivante && ForensicScreenController.TitreAffiche(p, d).Contains(d.lifestyle_lieutenant_name.Trim());
            }
            return false;
        }

        [UnityTest]
        [Category("ScreenB7")]
        public IEnumerator ScreenB7Q5d_Arrivee_BandeDuTrainDeVieHorsPremierCran_PisteVivante_NomPose_ControlePositif()
        {
            GetForensicResponseDto d = JsonUtility.FromJson<GetForensicEnvelope>(CorpsForensicWatchedReel).payload.data;
            Assert.AreEqual("watched", d.lifestyle_alarm_bucket, "le corps réel collé porte la bande visée");
            Assert.AreEqual("Lt. Ilm", d.lifestyle_lieutenant_name, "…et le nom servi");
            Assert.AreEqual("forensic.gravite.on_vous_regarde", d.lifestyle_alarm_label_key, "…et la clé servie du mot (déclarée par le DTO)");
            Assert.IsTrue(ArriveeDeLaPisteNommee(DossierCalculs.Pistes, d), "bande ≠ premier cran + nom servi ⇒ piste vivante ET nom posé");
            // CONTRÔLE POSITIF : la piste remise en CONSTANTE (le bug d'avant 11/11) DOIT faire rougir la garde
            var enConstante = new List<DossierCalculs.Piste>();
            foreach (DossierCalculs.Piste p in DossierCalculs.Pistes)
                enConstante.Add(p.Cle == DossierCalculs.CleDeLaPisteNommee ? new DossierCalculs.Piste(p.Cle, p.Titre, false, p.Echelle) : p);
            Assert.IsFalse(ArriveeDeLaPisteNommee(enConstante.ToArray(), d), "CONTRÔLE POSITIF : une piste du train de vie tenue pour constante ne pose JAMAIS le nom — la garde doit le voir");
            // et l'écran RENDU, sur ce même corps
            ForensicScreenController ecran = MonterEcran();
            ecran.RendrePourTest(d, RosterDe4());
            yield return null; yield return null;
            StringAssert.Contains("Lt. Ilm", Texte("Elast/Contenu/Pistes/Piste2/Titre"), "le titre nommé est RENDU");
            Assert.AreEqual(ForensicResolvers.Phrase("watched"), Texte("Elast/Contenu/Pistes/Piste2/Mot"), "le mot de la bande (« On vous regarde »), pas « — »");
            Assert.AreEqual("", Texte("Elast/Contenu/Pistes/Piste2/Cle"), "jamais la bande brute « watched » sous le mot servi (B2 du juge r1)");
        }

        // ── D2 (juge-données ㊴ clôture 11/11) : à effluent « visible », le MOT et la LIGNE sous le mot sont DEUX textes (cadre 152). Corps RÉEL @8d0184a4, compte jetable dont l'effluent est posé par INSERT SQL (déclaré) :
        // `Logs/td-pile-8d0184a4/13-forensic-visible.json` (`payload.data` seul) ; la clé servie du mot de l'effluent y est la GRAVITÉ `forensic.gravite.ca_se_remarque`.
        private const string CorpsForensicEffluentVisibleReel = "{\"payload\":{\"data\":{\"audit_risk_bucket\":\"clean\",\"effluent_visibility_bucket\":\"visible\",\"lifestyle_alarm_bucket\":\"quiet\",\"lifestyle_lieutenant_name\":null,\"audit_risk_label_key\":\"forensic.cran.rien_a_signaler\",\"effluent_visibility_label_key\":\"forensic.gravite.ca_se_remarque\",\"lifestyle_alarm_label_key\":\"forensic.gravite.rien_ne_depasse\"}}}";

        /// <summary>La garde : le mot et la ligne sous lui ne sont jamais la même chaîne (une ligne vide est permise).</summary>
        private static bool MotEtLigneDistincts(string mot, string ligne) => string.IsNullOrEmpty(ligne) || mot != ligne;

        [UnityTest]
        [Category("ScreenB7")]
        public IEnumerator ScreenB7D2_EffluentVisible_LeMotEtLaLigneSontDeuxTextes_ControlePositif()
        {
            GetForensicResponseDto d = JsonUtility.FromJson<GetForensicEnvelope>(CorpsForensicEffluentVisibleReel).payload.data;
            Assert.AreEqual("visible", d.effluent_visibility_bucket);
            Assert.AreEqual("forensic.gravite.ca_se_remarque", d.effluent_visibility_label_key, "le corps réel sert la gravité comme clé du mot de l'effluent");
            // CONTRÔLE POSITIF : un mot et une ligne identiques (le défaut d'avant) DOIVENT faire rougir la garde
            Assert.IsFalse(MotEtLigneDistincts("Ça se remarque", "Ça se remarque"), "CONTRÔLE POSITIF : deux chaînes identiques ne sont pas deux textes");
            Assert.IsTrue(MotEtLigneDistincts("ça se voit", "Ça se remarque"));
            ForensicScreenController ecran = MonterEcran();
            try
            {
                // catalogue SERVI (les deux clés, valeurs du bundle FR de la pile) puis catalogue vide (repli) : DEUX textes dans les deux cas
                foreach (bool servi in new[] { true, false })
                {
                    if (servi) MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string> { ["forensic.cran.ca_se_voit"] = "ça se voit", ["forensic.gravite.ca_se_remarque"] = "Ça se remarque" });
                    else MafiaCleanCity.I18n.I18nCatalog.Oublier();
                    ecran.RendrePourTest(d, RosterDe4());
                    yield return null; yield return null;
                    string mot = Texte("Elast/Contenu/Pistes/Piste1/Mot"), ligne = Texte("Elast/Contenu/Pistes/Piste1/Cle");
                    Assert.AreEqual("ça se voit", mot, "le MOT est le cran servi (catalogue servi : " + servi + ")");
                    Assert.AreEqual("Ça se remarque", ligne, "la LIGNE est la gravité servie (catalogue servi : " + servi + ")");
                    Assert.IsTrue(MotEtLigneDistincts(mot, ligne), "mot ≠ ligne");
                }
                // et sur TOUTES les bandes de l'effluent : jamais le même texte deux fois
                foreach (string bande in new[] { "clear", "faint", "visible", "glaring" })
                {
                    ecran.RendrePourTest(Bandes("clean", bande, "quiet"), RosterDe4());
                    yield return null; yield return null;
                    Assert.IsTrue(MotEtLigneDistincts(Texte("Elast/Contenu/Pistes/Piste1/Mot"), Texte("Elast/Contenu/Pistes/Piste1/Cle")), $"bande {bande} : mot et ligne identiques");
                }
            }
            finally { MafiaCleanCity.I18n.I18nCatalog.Oublier(); }
        }

        /// <summary>V20 : la CLÉ servie du mot (`lifestyle_alarm_label_key`) est lue quand elle est là ET connue du catalogue ; inconnue ou absente ⇒ le mot de la bande.</summary>
        [UnityTest]
        [Category("ScreenB7")]
        public IEnumerator ScreenB7Q5e_LeMotServi_EstLu_SinonLeMotDeLaBande()
        {
            GetForensicResponseDto d = JsonUtility.FromJson<GetForensicEnvelope>(CorpsForensicWatchedReel).payload.data;
            ForensicScreenController ecran = MonterEcran();
            try
            {
                MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string> { [d.lifestyle_alarm_label_key] = "MOT SERVI" });
                ecran.RendrePourTest(d, RosterDe4());
                yield return null; yield return null;
                Assert.AreEqual("MOT SERVI", Texte("Elast/Contenu/Pistes/Piste2/Mot"), "clé servie connue ⇒ son texte");
                MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string> { ["autre.cle"] = "x" });
                ecran.RendrePourTest(d, RosterDe4());
                yield return null; yield return null;
                Assert.AreEqual(ForensicResolvers.Phrase("watched"), Texte("Elast/Contenu/Pistes/Piste2/Mot"), "clé servie inconnue du catalogue ⇒ le mot de la bande");
                d.lifestyle_alarm_label_key = null;
                ecran.RendrePourTest(d, RosterDe4());
                yield return null; yield return null;
                Assert.AreEqual(ForensicResolvers.Phrase("watched"), Texte("Elast/Contenu/Pistes/Piste2/Mot"), "clé servie absente ⇒ le mot de la bande");
            }
            finally { MafiaCleanCity.I18n.I18nCatalog.Oublier(); }
        }

        /// <summary>Q5 : piste VIVANTE + bande au-dessus du premier cran + nom servi ⇒ la phrase ENTIÈRE à trou porte le nom de la pool réelle (« Lt. Marrek »).</summary>
        [Test]
        [Category("ScreenB7")]
        public void ScreenB7Q5a_PisteVivante_BandeChaude_NomServi_LeTitrePorteLeNom()
        {
            string titre = ForensicScreenController.TitreAffiche(PisteTrainDeVie(true), CorpsNomme("watched", "Lt. Marrek"));
            StringAssert.Contains("Lt. Marrek", titre);
            Assert.AreNotEqual(TitreDeMaquette(PisteTrainDeVie(true)), titre, "le titre n'est plus celui de la maquette");
            Assert.AreEqual("forensic.bloc.le_train_de_vie_de_nom", DossierCalculs.CleDuTitreNomme);
            Assert.AreEqual(MafiaCleanCity.I18n.Libelle.CleDe("forensic", "bloc", "le train de vie de {nom}"), DossierCalculs.CleDuTitreNomme,
                "la clé écrite est celle que `Slug` dérive du littéral (rôle `bloc`, comme `Lib`) — sinon la dette et la demande à f2 visent une clé jamais interrogée");
        }

        /// <summary>Q5 : les quatre cas où le titre reste CELUI DE LA MAQUETTE — pas de nom, piste éteinte, bande `quiet` (contrôle négatif), autre piste.</summary>
        [Test]
        [Category("ScreenB7")]
        public void ScreenB7Q5b_SansNom_PisteEteinte_BandeCalme_AutrePiste_LeTitreResteCeluiDeLaMaquette()
        {
            DossierCalculs.Piste vive = PisteTrainDeVie(true);
            string maquette = TitreDeMaquette(vive);
            Assert.AreEqual(maquette, ForensicScreenController.TitreAffiche(vive, CorpsNomme("watched", null)), "clé absente du back ⇒ comportement d'avant");
            Assert.AreEqual(maquette, ForensicScreenController.TitreAffiche(vive, CorpsNomme("watched", "  ")), "nom blanc ⇒ pas de nom");
            Assert.AreEqual(maquette, ForensicScreenController.TitreAffiche(PisteTrainDeVie(false), CorpsNomme("watched", "Lt. Marrek")), "une piste ÉTEINTE ne nomme personne");
            Assert.AreEqual(maquette, ForensicScreenController.TitreAffiche(vive, CorpsNomme("quiet", "Lt. Marrek")), "bande `quiet` : personne à nommer");
            Assert.AreEqual(maquette, ForensicScreenController.TitreAffiche(vive, null), "corps absent");
            var audit = new DossierCalculs.Piste("audit_risk_bucket", "la comptabilité", true, "clean", "watched", "flagged", "audited");
            Assert.AreEqual(TitreDeMaquette(audit), ForensicScreenController.TitreAffiche(audit, CorpsNomme("watched", "Lt. Marrek")), "le nom ne perce que la piste du train de vie");
        }

        // ═══ TD-891 — le prix du renseignement, servi AVANT l'achat (back @36bd4b0e) ═════════════════════════════════════════

        /// <summary>TD-891 : `intelCostCents` se lit (racine de `GET /v1/me/internal-affairs/actors`, forme G fermée) ; absent ⇒ null ; 0 ⇒ null (jamais un prix nul).</summary>
        [Test]
        [Category("ScreenB7")]
        public void ScreenB7TD891a_LePrixServiSeLit_AbsentOuNulDonneNull()
        {
            var avec = JsonUtility.FromJson<GetActeursEnvelope>("{\"payload\":{\"data\":{\"actors\":[],\"intelCostCents\":800000}}}");
            Assert.AreEqual(800000L, avec.payload.data.PrixServiCents, "la clé servie n'est pas jetée");
            var sans = JsonUtility.FromJson<GetActeursEnvelope>("{\"payload\":{\"data\":{\"actors\":[]}}}");
            Assert.IsNull(sans.payload.data.PrixServiCents, "back plus ancien : non servi");
            var nul = JsonUtility.FromJson<GetActeursEnvelope>("{\"payload\":{\"data\":{\"actors\":[],\"intelCostCents\":0}}}");
            Assert.IsNull(nul.payload.data.PrixServiCents, "un prix à 0 n'est jamais un prix");
        }

        private const string PrixNonServi = "le prix n’est pas servi";

        private int PiedsVisibles() => RacineEcran().GetComponentsInChildren<Transform>(false).Count(t => t.name == "Pied");

        private List<string> NotesDuPiedVisibles() =>
            RacineEcran().GetComponentsInChildren<TMPro.TextMeshProUGUI>(false).Select(t => t.text).Where(t => t != null && t.Contains(PrixNonServi)).ToList();

        /// <summary>TD-891 (ruling f2 11/11) : prix SERVI ⇒ les deux notes « le prix n’est pas servi » (vue pistes, vue acteurs) sont RETIRÉES — fausses ;
        /// depuis TD-988, le pied des acteurs dit le PRIX à leur place (contenu gardé par G1) et le `.cta6` des pistes reste éteint. CONTRÔLE POSITIF : prix absent ⇒ la note est là dans les deux vues (comportement
        /// d'avant) — le compte voit bien la phrase quand elle existe.</summary>
        [UnityTest]
        [Category("ScreenB7")]
        public IEnumerator ScreenB7TD891b_PrixServi_LaNoteFausseEstRetiree_ControlePrixAbsent()
        {
            var acteurs = new[] { new ActeurDto { actorRef = "ia.actor.4f21", actorType = "lawyer", status = "steady" } };
            var ecran = MonterEcran();
            yield return null;

            // CONTRÔLE POSITIF : prix absent (back actuel) ⇒ la note dit vrai et se montre, dans les deux vues
            ecran.RendrePourTest(Bandes("clean", "clear", "watched"), acteurs);
            yield return null;
            Assert.AreEqual(VueDossier.Pistes, ecran.Vue, "précondition : vue des pistes");
            Assert.AreEqual(1, NotesDuPiedVisibles().Count, "CONTRÔLE : prix absent ⇒ la note des pistes est montrée");
            Assert.AreEqual(1, PiedsVisibles(), "CONTRÔLE : le pied des pistes est dessiné");
            ecran.Basculer();
            yield return null;
            Assert.AreEqual(VueDossier.Acteurs, ecran.Vue, "précondition : vue des acteurs");
            Assert.AreEqual(1, NotesDuPiedVisibles().Count, "CONTRÔLE : prix absent ⇒ la note des acteurs est montrée");
            Assert.AreEqual(1, PiedsVisibles(), "CONTRÔLE POSITIF : prix absent ⇒ le pied des acteurs est dessiné (le compte voit le pied quand il existe)");
            ecran.Basculer();
            yield return null;

            // prix SERVI ⇒ aucune des deux notes, dans aucune vue ; le geste éteint reste (vue pistes) ; aucun montant inventé
            int requetes = ecran.RequetesEmises;
            ecran.RendrePourTest(Bandes("clean", "clear", "watched"), acteurs, null, 800000L);
            yield return null;
            Assert.AreEqual(VueDossier.Pistes, ecran.Vue);
            Assert.IsEmpty(NotesDuPiedVisibles(), "prix servi : « le prix n’est pas servi » est FAUX, il ne s'affiche pas (vue pistes)");
            Assert.AreEqual(1, PiedsVisibles(), "prix servi : le pied des PISTES reste (il porte le geste éteint)");
            Assert.IsTrue(RacineEcran().GetComponentsInChildren<Transform>(false).Any(t => t.name == "BoutonAcheter"), "le geste éteint reste montré (vue pistes)");
            // (TD-988 : l'ancienne assertion « aucun montant affiché » est RETIRÉE — verte à vide, elle cherchait « 8 000 » avec une espace 0x20 quand
            //  `Argent` sépare par U+202F. Le montant est désormais DIT en vue acteurs, et c'est G1 (`ScreenB7RG1_…`) qui le garde, formateur APPELÉ.)
            ecran.Basculer();
            yield return null;
            Assert.IsEmpty(NotesDuPiedVisibles(), "prix servi : la note des acteurs ne s'affiche pas non plus");
            Assert.AreEqual(1, PiedsVisibles(), "prix servi : le pied des acteurs est dessiné, il porte désormais la note du prix (TD-988 livré ; le contenu est gardé par G1)");
            Assert.AreEqual(requetes, ecran.RequetesEmises, "rendre et basculer avec un prix servi n'émettent aucune requête (le geste éteint est gardé ailleurs)");
        }

        /// <summary>Q5 : le corps se lit (clé additive, `JsonUtility`), et son ABSENCE donne null.</summary>
        [Test]
        [Category("ScreenB7")]
        public void ScreenB7Q5c_LaCleAdditive_SeLit_EtSonAbsenceDonneNull()
        {
            var avec = JsonUtility.FromJson<GetForensicEnvelope>("{\"payload\":{\"data\":{\"audit_risk_bucket\":\"clean\",\"effluent_visibility_bucket\":\"clear\",\"lifestyle_alarm_bucket\":\"watched\",\"lifestyle_lieutenant_name\":\"Lt. Marrek\"}}}");
            Assert.AreEqual("Lt. Marrek", avec.payload.data.lifestyle_lieutenant_name);
            var sans = JsonUtility.FromJson<GetForensicEnvelope>("{\"payload\":{\"data\":{\"audit_risk_bucket\":\"clean\",\"effluent_visibility_bucket\":\"clear\",\"lifestyle_alarm_bucket\":\"quiet\"}}}");
            Assert.IsNull(sans.payload.data.lifestyle_lieutenant_name);
        }

        /// <summary>Q5, RENDU (réécrit le 11/11 : TD-881 partie lifestyle fermée) : avec un nom servi, la piste du train de vie (VIVANTE) porte le nom ; la piste de la comptabilité (seule CONSTANTE) reste éteinte
        /// et garde le titre de la maquette — le nom ne perce que la piste du train de vie.</summary>
        [UnityTest]
        [Category("ScreenB7")]
        public IEnumerator ScreenB7Q5f_LaPisteDuTrainDeVieNomme_LaComptabiliteConstanteNeNommePersonne()
        {
            ForensicScreenController ecran = MonterEcran();
            ecran.RendrePourTest(CorpsNomme("watched", "Lt. Marrek"), RosterDe4());
            yield return null; yield return null;
            StringAssert.Contains("Marrek", Nu(Texte("Elast/Contenu/Pistes/Piste2/Titre")), "le train de vie (vivant) porte le nom servi");
            string audit = Nu(Texte("Elast/Contenu/Pistes/Piste0/Titre"));
            StringAssert.DoesNotContain("Marrek", audit);
            Assert.AreEqual(Nu(TitreDeMaquette(DossierCalculs.Pistes[0])), audit, "la comptabilité ne porte jamais de nom : le titre de la maquette, rendu tel quel");
            Assert.AreEqual("—", Texte("Elast/Contenu/Pistes/Piste0/Mot"), "sans inspection servie, la comptabilité reste éteinte");
        }

        // ═══ ㊴ TD-988 — ACHETER DU RENSEIGNEMENT (DESIGN `Tools/acheter-renseignement-39/DESIGN.md` v4, revue ⊥ 4 APPROVED) ═══════════

        /// <summary>§0 du design — LA fixture d'EventSystem, UN site, cité par G2, G5, G8, la falsifiable et D5. Elle ferme SÉPARÉMENT les deux
        /// élections flaky d'un domaine PlayMode qui peut porter un EventSystem résiduel d'un test voisin : (1) qui est `current` — posé par le
        /// SETTER PUBLIC (`EventSystem.cs:32-48`, il déplace l'instance à l'index 0) ; (2) quel module est `currentInputModule` — posé par
        /// RÉFLEXION sur `m_CurrentInputModule` (patron `CharpenteMontageLocatairesPlayModeTests`, aucun `yield` requis). Module
        /// `InputSystemUIInputModule` : `activeInputHandler: 1` (Input System seul). Elle ASSERTE ses 3 postconditions avant de rendre la main :
        /// une fixture muette rougit AVANT la garde qui l'emploie. ⚠️ La 3ᵉ (`HasActiveInputModule`) est une précondition d'INSTRUMENT, pas une
        /// propriété de jeu : sous `MonterEcran()` l'EventSystem vient du TEST (TD-1216 : ㊴ n'a pas de garde de module sur un EventSystem de
        /// production). `poserCurrent: false` n'existe QUE pour le contrôle positif de la fixture (MAJOR 3 de la revue 4).</summary>
        private sealed class FilEventSystem : System.IDisposable
        {
            public readonly GameObject Go;
            public readonly EventSystem Es;

            public FilEventSystem(bool poserCurrent = true)
            {
                Go = new GameObject("fil_es", typeof(EventSystem), typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule));
                Es = Go.GetComponent<EventSystem>();
                if (poserCurrent) EventSystem.current = Es;
                var champ = typeof(EventSystem).GetField("m_CurrentInputModule",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                Assert.IsNotNull(champ, "m_CurrentInputModule introuvable : le package com.unity.ugui a renommé le champ (Deviation 9 du design)");
                champ.SetValue(Es, Go.GetComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>());
                if (!poserCurrent) return;
                Assert.IsTrue(ReferenceEquals(EventSystem.current, Es), "fixture : EventSystem.current n'est pas l'instance de la fixture (un résiduel a gagné l'élection)");
                Assert.IsNotNull(Es.currentInputModule, "fixture : aucun module d'entrée sélectionné");
                Assert.IsTrue(ProductionClickSupport.HasActiveInputModule(Es, out string d), "fixture (précondition d'instrument) : " + d);
            }

            public void Dispose() { Object.DestroyImmediate(Go); }   // inconditionnel : la fixture POSSÈDE son objet
        }

        private const string RefDe0 = "4f21aaaa";   // la 1ʳᵉ ligne de `RosterDe4()` (steady)
        private const string CorpsAchat = "{\"payload\":{\"data\":{\"purchaseId\":\"p-1\",\"band\":\"watching\",\"costCents\":800000}}}";
        private static string CorpsRefus(string code, string cle) =>
            "{\"ok\":false,\"payload\":{\"error\":{\"code\":\"" + code + "\",\"message\":\"message de dev, jamais montré\""
            + (cle == null ? "" : ",\"user_facing_i18n_key\":\"" + cle + "\"") + "}}}";

        private Transform Ligne(int i) => Sous($"Elast/Contenu/Acteurs/Acteur{i}");
        private Button GesteDe(int i) { Transform t = Ligne(i).Find("Renseignement"); return t != null ? t.GetComponent<Button>() : null; }
        private string NoteDuPied() => Texte("Pied/Note");

        /// <summary>Monte l'écran, rend le roster de 4 (3 vivants + 1 `gone`), prix servi ou non, et bascule en vue ACTEURS.</summary>
        private IEnumerator MonterActeurs(ForensicScreenController ecran, long? prix)
        {
            ecran.RendrePourTest(Bandes("clean", "visible", "quiet"), RosterDe4(), null, prix);
            yield return null;
            ecran.Basculer();
            yield return null; yield return null;
            Assert.AreEqual(VueDossier.Acteurs, ecran.Vue, "précondition : vue des acteurs");
        }

        /// <summary>Contrôle positif de la FIXTURE (§6 du design, MAJOR 3 de la revue 4) : le monde qui la fait mordre est FABRIQUÉ — un EventSystem
        /// RÉSIDUEL créé AVANT elle. Sans la ligne 2 (le setter), `current` reste le résiduel ⇒ la postcondition `ReferenceEquals` serait fausse ;
        /// avec, la fixture prend la main. Dans un domaine propre, retirer la ligne 2 ne rougirait PAS (le getter rend `m_EventSystems[0]`).</summary>
        [Test]
        [Category("ScreenB7")]
        public void ScreenB7RG0_LaFixture_PrendLaMainSurUnEventSystemResiduel_ControleSansSetter()
        {
            GameObject residuel = new GameObject("es_residuel", typeof(EventSystem));
            try
            {
                EventSystem.current = residuel.GetComponent<EventSystem>();   // le résiduel tient l'élection, comme un voisin qui n'a rien rendu
                using (var sans = new FilEventSystem(poserCurrent: false))
                    Assert.IsFalse(ReferenceEquals(EventSystem.current, sans.Es), "CONTRÔLE : sans le setter, le résiduel garde `current` — la postcondition DOIT voir l'écart");
                using (var fil = new FilEventSystem())
                    Assert.IsTrue(ReferenceEquals(EventSystem.current, fil.Es), "avec le setter, la fixture prend la main malgré le résiduel");
            }
            finally { Object.DestroyImmediate(residuel); }
        }

        /// <summary>G1 — remplace l'ancien « aucun montant affiché » (vert à vide : il cherchait « 8 000 » avec une espace 0x20, `Argent` sépare par
        /// U+202F). UN SI-ET-SEULEMENT-SI : vue acteurs, prix servi ⇒ le pied est dessiné ET sa note contient le montant
        /// au centime, écrit en LITTÉRAL (« 8 000,50 € ») ; prix absent ⇒ le pied est dessiné et porte la note d'avant, sans montant. Et un ENSEMBLE : `Libelle.ClesEnRepli` ne porte
        /// qu'UNE clé `forensic.bloc.le_renseignement_coute…` (une note composée par `Riche` en ajouterait une 2ᵉ, parasite — contrôle exécuté ici).
        /// Bundle SERVANT la clé : la phrase servie gagne et l'or du montant survit (valeur substituée, jamais re-scannée).</summary>
        [UnityTest]
        [Category("ScreenB7")]
        public IEnumerator ScreenB7RG1_LePrixServi_EstDitAuPiedDesActeurs_SiEtSeulementSi()
        {
            string montant = "8" + MafiaCleanCity.Shell.Argent.EspaceFine + "000,50" + MafiaCleanCity.Shell.Argent.EspaceFine + "€";
            const string cle = "forensic.bloc.le_renseignement_coute_montant_par_acteur";
            MafiaCleanCity.I18n.I18nCatalog.Oublier();   // bundle muet : locale du montant = le français de la maquette
            try
            {
                ForensicScreenController ecran = MonterEcran();
                yield return null;
                MafiaCleanCity.I18n.Libelle.RemettreLesCompteurs();
                yield return MonterActeurs(ecran, 800050L);
                Assert.AreEqual(1, PiedsVisibles(), "prix servi : le pied des acteurs est dessiné");
                StringAssert.Contains(montant, NoteDuPied(), "prix servi : la note porte le montant au centime");
                StringAssert.Contains(montant, Nu(NoteDuPied()), "le montant est du TEXTE, pas un fragment de balise");
                StringAssert.DoesNotContain("{montant}", NoteDuPied(), "le trou est rempli");
                StringAssert.Contains($"<color=#{ColorUtility.ToHtmlStringRGB(DesignTokens.Current.hudMoneyGold)}>{montant}</color>", NoteDuPied(), "l'or va sur le MONTANT");
                Assert.IsEmpty(NotesDuPiedVisibles(), "« le prix n’est pas servi » serait faux");
                List<string> cles = MafiaCleanCity.I18n.Libelle.ClesEnRepli.Where(k => k.StartsWith("forensic.bloc.le_renseignement_coute")).ToList();
                CollectionAssert.AreEqual(new[] { cle }, cles, "UNE clé en repli pour la note du prix, la clé DÉRIVÉE du littéral — jamais une clé du texte rempli");
                // CONTRÔLE : ce qu'une composition `Riche(Gabarit(…))` ferait — rappeler `Lib` sur la chaîne remplie — ajoute une clé parasite, et l'ENSEMBLE la voit
                MafiaCleanCity.I18n.Libelle.De("forensic", "bloc", Nu(NoteDuPied()));
                Assert.AreEqual(2, MafiaCleanCity.I18n.Libelle.ClesEnRepli.Count(k => k.StartsWith("forensic.bloc.le_renseignement_coute")),
                    "CONTRÔLE : une clé parasite se voit dans l'ensemble (le compte de G1 discrimine)");

                // la clé SERVIE : la phrase du bundle gagne, le trou est rempli, l'or survit
                MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string> { [cle] = "SERVI : {montant} l’acteur" });
                ecran.RendrePourTest(Bandes("clean", "visible", "quiet"), RosterDe4(), null, 800050L);
                yield return null;
                StringAssert.StartsWith("SERVI : ", NoteDuPied(), "bundle servant la clé : la phrase servie");
                StringAssert.Contains($"<color=#{ColorUtility.ToHtmlStringRGB(DesignTokens.Current.hudMoneyGold)}>{montant}</color>", NoteDuPied(), "l'or survit dans la phrase servie");
                MafiaCleanCity.I18n.I18nCatalog.Oublier();

                // L'AUTRE MOITIÉ : prix absent ⇒ le pied est dessiné, il porte la note d'avant, et aucun montant
                ecran.RendrePourTest(Bandes("clean", "visible", "quiet"), RosterDe4(), null, null);
                yield return null;
                Assert.AreEqual(1, PiedsVisibles(), "prix absent : le pied des acteurs est dessiné (note « le prix n’est pas servi »)");
                Assert.AreEqual(1, NotesDuPiedVisibles().Count, "prix absent : la note d'avant");
                StringAssert.DoesNotContain(montant, NoteDuPied(), "CONTRÔLE : prix absent ⇒ aucun montant (comparé au retour APPELÉ)");
            }
            finally { MafiaCleanCity.I18n.I18nCatalog.Oublier(); }
        }

        /// <summary>LA FALSIFIABLE (§3) + G2 (l'EFFET du geste) + G8 (le hit-testing) — sous la fixture. Prix servi, roster de 4 : 3 `.rg` ALLUMÉS
        /// (cliquables ET joignables : le raycast de leur centre touche CE `.rg` en premier), le `gone` n'en a pas. Un clic de production sur le 1ᵉʳ :
        /// pendant le vol, TOUT s'éteint ; la requête part (+1 exactement) ; sur le corps `watching`, la ligne porte `.rgr` (le mot de la bande) À LA
        /// PLACE du `.rg`, 2 gestes restent allumés, le pied ajoute le mot 7. ANTI-VACUITÉ de G8 en AMONT : le raycast voit bien un gestionnaire
        /// sur la PORTE (cible de contrôle). CONTRÔLE de G8 : le fond d'un `.rg` allumé repassé non raycastable ⇒ le raycast n'atteint plus le `.rg` ni aucun gestionnaire de clic
        /// (seul reste le capteur du décor).</summary>
        [UnityTest, Timeout(120000)]
        [Category("ScreenB7")]
        public IEnumerator ScreenB7RG2_LeGeste_JoignableAuDoigt_Achete_EtLaLignePorteCeQuIlADonne()
        {
            using (new FilEventSystem())
            {
                ForensicScreenController ecran = MonterEcran();
                yield return null;
                yield return MonterActeurs(ecran, 800000L);

                Button porte = Sous("Compteurs/Fenetre2").GetComponent<Button>();
                Assert.IsTrue(AUnGestionnaireDeClic(Toucher((RectTransform)porte.transform)), "ANTI-VACUITÉ : le raycast voit le gestionnaire de la porte");

                Assert.AreEqual(3, ecran.GestesAllumes, "3 et pas 4 : le `gone` n'a pas de geste");
                Assert.IsNull(Ligne(3).Find("Renseignement"), "le `gone` n'a pas de `.rg`");
                for (int i = 0; i < 3; i++)
                {
                    Button b = GesteDe(i);
                    Assert.IsNotNull(b, $"ligne {i} : le `.rg` porte un Button");
                    Assert.IsTrue(b.interactable, $"ligne {i} : interactable");
                    Assert.IsNotNull(b.targetGraphic, $"ligne {i} : targetGraphic");
                    Assert.IsTrue(b.targetGraphic.raycastTarget, $"ligne {i} : le fond du `.rg` est raycastable (sans quoi aucun doigt ne l'atteint)");
                    RectTransform rt = (RectTransform)b.transform;
                    Assert.Greater(rt.rect.width, 0f); Assert.Greater(rt.rect.height, 0f);
                    // le joueur FAIT DÉFILER jusqu'à la ligne (mesuré au run 3 : à la résolution du banc la 3ᵉ ligne est sous le bord de la fenêtre,
                    // et le RectMask2D filtre le raycast de ce qui est caché — c'est voulu : on ne touche pas ce qu'on ne voit pas)
                    Assert.IsTrue(AmenerDansLaFenetre(ecran, rt), $"ligne {i} : aucune position de défilement ne montre le centre du `.rg`");
                    List<RaycastResult> r = Toucher(rt);
                    Assert.Greater(r.Count, 0, $"ligne {i} : le raycast du centre ne touche rien (le roster sort-il de la fenêtre ?)");
                    Assert.AreSame(b.gameObject, r[0].gameObject, $"ligne {i} : le raycast du centre touche ce `.rg` EN PREMIER (touché : {r[0].gameObject.name})");
                }

                // CONTRÔLE de G8 : un `.rg` allumé dont le fond n'est pas raycastable n'est atteint par aucun doigt
                Image fond1 = (Image)GesteDe(1).targetGraphic;
                Assert.IsTrue(AmenerDansLaFenetre(ecran, (RectTransform)GesteDe(1).transform));
                Assert.AreSame(GesteDe(1).gameObject, Toucher((RectTransform)GesteDe(1).transform)[0].gameObject,
                    "précondition du contrôle : la ligne 1 est dans la fenêtre et son raycast la touche (sinon le « 0 » ci-dessous serait vrai à vide)");
                fond1.raycastTarget = false;
                // Derrière le `.rg` il reste UNE cible, le `Decor/Capteur` du décor de scène (plein écran, transparent, raycastable : il empêche un clic
                // de traverser l'écran ; mesuré au run 4 — la prémisse « 0 cible derrière » du design était fausse). Le contrôle porte donc sur la
                // PROPRIÉTÉ : le doigt n'atteint plus le `.rg`, ni aucun gestionnaire de clic.
                List<RaycastResult> sansFond = Toucher((RectTransform)GesteDe(1).transform);
                Assert.IsFalse(sansFond.Any(x => x.gameObject == GesteDe(1).gameObject), "CONTRÔLE : fond non raycastable ⇒ le raycast ne touche plus le `.rg`");
                Assert.IsFalse(AUnGestionnaireDeClic(sansFond), "CONTRÔLE : … ni aucun gestionnaire de clic");
                // ⚠️ Depuis le receveur raycastable de ListeDefilante (L5, 12/11) le premier touché est la FENÊTRE elle-même (`Elast`, gestionnaire de GLISSÉ, jamais de clic).
                Assert.IsTrue(sansFond.Count == 0 || sansFond[0].gameObject.name == "Elast" || sansFond[0].gameObject.name == "Capteur",
                    $"CONTRÔLE : seules cibles restantes admises, la fenêtre défilante ou le capteur du décor (touché : {(sansFond.Count > 0 ? sansFond[0].gameObject.name : "rien")})");
                fond1.raycastTarget = true;

                // le clic de production (jamais `onClick.Invoke`, qui court-circuite IsActive/IsInteractable)
                ecran.ClientPourTest.ReponseDAchatPourTest = () => (200L, CorpsAchat);
                int avant = ecran.RequetesEmises;
                Assert.IsTrue(ProductionClickSupport.Click(GesteDe(0)));
                Assert.AreEqual(0, ecran.GestesAllumes, "pendant le vol, TOUS les gestes sont éteints (le double-clic est fermé)");
                yield return null; yield return null; yield return null;
                Assert.AreEqual(avant + 1, ecran.RequetesEmises, "la requête d'achat part : +1 exactement");
                Assert.IsTrue(ecran.BandesAchetees.TryGetValue(RefDe0, out string bande) && bande == "watching", "la bande servie est retenue");
                Assert.IsNull(Ligne(0).Find("Renseignement"), "la ligne achetée n'a plus de `.rg` : il n'est pas éteint, il n'est pas construit");
                Transform revele = Ligne(0).Find("Revele");
                Assert.IsNotNull(revele, "la ligne achetée porte `.rgr`");
                Assert.AreEqual(ForensicResolvers.MotDeLaBande("watching"), revele.GetComponent<TMPro.TextMeshProUGUI>().text, "`.rgr` dit le mot de la bande");
                Assert.IsFalse(revele.GetComponent<Graphic>().raycastTarget, "`.rgr` est un texte : jamais raycastable");
                Assert.AreEqual("Revele", Ligne(0).GetChild(Ligne(0).childCount - 1).name, "`.rgr` est le DERNIER enfant, à la place du `.rg`");
                Assert.AreEqual(2, ecran.GestesAllumes, "après l'achat, les 2 autres gestes se RALLUMENT (Rendre)");
                StringAssert.Contains(MafiaCleanCity.I18n.Libelle.De("forensic", "bloc", "ce que vous venez d’apprendre ne sera pas redit : notez-le"), NoteDuPied(),
                    "après l'achat, le pied dit que la bande ne sera pas redite (mot 7)");
                Assert.IsNull(ecran.PhraseDeRefus, "un achat réussi n'est pas un refus");
            }
        }

        /// <summary>Fait défiler la fenêtre de l'écran (sa `ListeDefilante`) jusqu'à ce que le CENTRE de `rt` soit dans la fenêtre : essaie le haut,
        /// le milieu, le bas. Vrai si une position le montre.</summary>
        private static bool AmenerDansLaFenetre(ForensicScreenController ecran, RectTransform rt)
        {
            ScrollRect sr = ecran.FenetreDefilante != null ? ecran.FenetreDefilante.Defilement : null;
            Assert.IsNotNull(sr, "précondition : la fenêtre défilante de l'écran existe");
            foreach (float pos in new[] { 1f, 0.5f, 0f })
            {
                sr.StopMovement();
                sr.verticalNormalizedPosition = pos;
                Canvas.ForceUpdateCanvases();
                Vector2 centre = RectTransformUtility.WorldToScreenPoint(null, rt.TransformPoint(rt.rect.center));
                if (RectTransformUtility.RectangleContainsScreenPoint(sr.viewport, centre, null)) return true;
            }
            return false;
        }

        /// <summary>CONTRÔLE POSITIF de G2 : prix NON servi ⇒ 0 geste allumé, aucun montant, et un clic de production sur CHACUNE des lignes
        /// n'émet AUCUNE requête (c'est l'absence d'effet qu'on observe).</summary>
        [UnityTest]
        [Category("ScreenB7")]
        public IEnumerator ScreenB7RG2b_PrixNonServi_ZeroGeste_AucuneRequeteSurAucuneLigne()
        {
            using (new FilEventSystem())
            {
                ForensicScreenController ecran = MonterEcran();
                yield return null;
                yield return MonterActeurs(ecran, null);
                Assert.AreEqual(0, ecran.GestesAllumes, "prix non servi : aucun geste allumé");
                StringAssert.DoesNotContain(MafiaCleanCity.Shell.Argent.DepuisCentimes("800000", "fr"), NoteDuPied());
                ecran.ClientPourTest.ReponseDAchatPourTest = () => (200L, CorpsAchat);
                int avant = ecran.RequetesEmises;
                for (int i = 0; i < 3; i++)
                {
                    Button b = GesteDe(i);
                    Assert.IsFalse(b.interactable, $"ligne {i} : éteinte");
                    ProductionClickSupport.Click(b);
                    yield return null; yield return null;
                }
                Assert.AreEqual(avant, ecran.RequetesEmises, "un geste éteint n'émet rien, sur aucune ligne");
                Assert.AreEqual(0, ecran.BandesAchetees.Count);
            }
        }

        /// <summary>G3 STRUCTURELLE — chaque `.rg` allumé a son `Image` ET son `CanvasRenderer`, son bord est la recette VIVE (`.rg.vif` : l'or
        /// #b08d3e, pas le #2a3648 de l'éteint) et son texte l'encre d'or (#f2c96b) — les DEUX propriétés de la règle CSS ; le `.rgr` est un
        /// `MaskableGraphic` sous le `RectMask2D`. CONTRÔLES : un `.rg` ÉTEINT a le bord et l'encre éteints ; un bloc sans `Image` est vu par le
        /// même relevé.</summary>
        [UnityTest]
        [Category("ScreenB7")]
        public IEnumerator ScreenB7RG3_LeGesteAllume_PorteSonRenduEtSonBordVif_LeRevele_EstMasquable()
        {
            using (new FilEventSystem())
            {
                ForensicScreenController ecran = MonterEcran();
                yield return null;
                yield return MonterActeurs(ecran, 800000L);
                Color or = DesignTokens.Current.hudHairlineGold, eteint = new Color32(0x2A, 0x36, 0x48, 0xFF);
                for (int i = 0; i < 3; i++)
                {
                    GameObject rg = GesteDe(i).gameObject;
                    Assert.IsEmpty(DefautsDeRendu(rg), $"ligne {i} : {string.Join(", ", DefautsDeRendu(rg))}");
                    Image bord = rg.transform.Find("Filets/Haut").GetComponent<Image>();
                    Assert.Less(Ecart(bord.color, or), Ecart(bord.color, eteint), $"ligne {i} : le bord du `.rg` allumé est l'OR de `.rg.vif` (lu {bord.color})");
                    Assert.IsTrue(Meme(DesignTokens.Current.hudMoneyGold, rg.transform.Find("Libelle").GetComponent<TMPro.TextMeshProUGUI>().color),
                        $"ligne {i} : l'encre du `.rg` allumé est l'or #f2c96b");
                }
                GameObject nu = new GameObject("sans_rendu", typeof(RectTransform));
                try { Assert.IsNotEmpty(DefautsDeRendu(nu), "CONTRÔLE : un bloc sans Image (donc sans rien qui dessine) est vu par le relevé"); }
                finally { Object.DestroyImmediate(nu); }

                // après un achat : `.rgr` masquable ; CONTRÔLE : prix absent ⇒ bord et encre éteints
                ecran.ClientPourTest.ReponseDAchatPourTest = () => (200L, CorpsAchat);
                ProductionClickSupport.Click(GesteDe(0));
                yield return null; yield return null; yield return null;
                Graphic rgr = Ligne(0).Find("Revele").GetComponent<Graphic>();
                Assert.IsInstanceOf<MaskableGraphic>(rgr, "`.rgr` est un MaskableGraphic");
                Assert.IsNotNull(rgr.GetComponentInParent<RectMask2D>(), "`.rgr` est sous le RectMask2D de la fenêtre");
                Assert.IsNotNull(rgr.GetComponent<CanvasRenderer>(), "`.rgr` porte son CanvasRenderer");

                ecran.RendrePourTest(Bandes("clean", "visible", "quiet"), RosterDe4(), null, null);
                yield return null; yield return null;
                Transform rgEteint = Ligne(1).Find("Renseignement");
                Image bordEteint = rgEteint.Find("Filets/Haut").GetComponent<Image>();
                Assert.Less(Ecart(bordEteint.color, eteint), Ecart(bordEteint.color, or), "CONTRÔLE : le `.rg` éteint garde le bord #2a3648");
                Assert.IsFalse(Meme(DesignTokens.Current.hudMoneyGold, rgEteint.Find("Libelle").GetComponent<TMPro.TextMeshProUGUI>().color), "CONTRÔLE : encre éteinte");
            }
        }

        private static List<string> DefautsDeRendu(GameObject go)
        {
            var defauts = new List<string>();
            foreach (Graphic g in go.GetComponents<Graphic>())
                if (g.GetComponent<CanvasRenderer>() == null) defauts.Add($"{go.name}.{g.GetType().Name} sans CanvasRenderer");
            if (go.GetComponent<Image>() == null) defauts.Add($"{go.name} sans Image");
            return defauts;
        }

        /// <summary>G4 — les QUATRE bandes du domaine (`0099_internal_affairs_targets.sql:40-45`) rendent 4 mots DISTINCTS, aucun égal à la valeur
        /// servie. CONTRÔLE : une 5ᵉ valeur ⇒ « état inconnu », distinct des 4 mots ET de la valeur brute.</summary>
        [Test]
        [Category("ScreenB7")]
        public void ScreenB7RG4_LesQuatreBandes_QuatreMots_JamaisLaValeurBrute()
        {
            string[] bandes = { "silent", "watching", "investigating", "revealing" };
            var mots = new HashSet<string>();
            foreach (string b in bandes)
            {
                string mot = ForensicResolvers.MotDeLaBande(b);
                Assert.IsFalse(string.IsNullOrEmpty(mot), b);
                Assert.AreNotEqual(b, mot, $"{b} : jamais la valeur brute");
                mots.Add(mot);
            }
            Assert.AreEqual(4, mots.Count, "quatre bandes, quatre mots");
            string inconnu = ForensicResolvers.MotDeLaBande("inconnue");
            Assert.AreEqual(MafiaCleanCity.I18n.Repli.EtatInconnu, inconnu, "CONTRÔLE : hors domaine ⇒ « état inconnu »");
            Assert.IsFalse(mots.Contains(inconnu));
            Assert.AreNotEqual("inconnue", inconnu);
        }

        /// <summary>TD-1514 — le refus d'argent du back neuf (409 INSUFFICIENT_FUNDS) dit le même mot 9 que le 402 : jamais la phrase de panne.</summary>
        [UnityTest, Timeout(120000)]
        [Category("ScreenB7")]
        public IEnumerator ScreenB7RG5b_LeRefusDArgent409_DitLeMot9_PasLaPanne()
        {
            MafiaCleanCity.I18n.I18nCatalog.Oublier();
            try
            {
                using (new FilEventSystem())
                {
                    ForensicScreenController ecran = MonterEcran();
                    yield return null;
                    yield return MonterActeurs(ecran, 800000L);
                    ecran.ClientPourTest.ReponseDAchatPourTest = () => (409L, CorpsRefus("INSUFFICIENT_FUNDS", "error.funds.insufficient"));
                    ProductionClickSupport.Click(GesteDe(0));
                    yield return null; yield return null; yield return null;
                    Assert.AreEqual("INSUFFICIENT_FUNDS", ecran.DernierCodeDeRefus);
                    Assert.AreEqual(MafiaCleanCity.I18n.Libelle.De("forensic", "bloc", "vous n’avez pas de quoi le payer"), ecran.PhraseDeRefus, "409 ⇒ le mot 9");
                    Assert.AreEqual(3, ecran.GestesAllumes, "409 : les 3 gestes se RALLUMENT");
                }
            }
            finally { MafiaCleanCity.I18n.I18nCatalog.Oublier(); }
        }

        /// <summary>G5 — le refus DISCRIMINÉ, sous la fixture, le compte d'allumés asserté APRÈS CHAQUE branche (c'est la garde de M1 : sans
        /// `Rendre()` dans les branches terminales, le vol aurait éteint les 3 et rien ne les rallumerait). 402 sans clé servie ⇒ le mot 9, jamais
        /// vide ni le message de dev, 3 allumés ; un SECOND 402 sur la même ligne repart (+1) — « rallumé » et non « allumé à l'écran mais mort au
        /// doigt ». 402 avec la clé servie ⇒ TOUJOURS le mot 9 (la phrase générique servie parle d'un achat in-app : défaut A, f2 12/11). 404 ⇒ le mot 8, 2 allumés (CETTE ligne éteinte pour la session, même après
        /// reconstruction). 500 ⇒ « on ne sait pas », 2 allumés (la 404 reste éteinte).</summary>
        [UnityTest, Timeout(120000)]
        [Category("ScreenB7")]
        public IEnumerator ScreenB7RG5_LeRefusDiscrimine_RallumeCeQuIlDoit_ApresChaqueBranche()
        {
            MafiaCleanCity.I18n.I18nCatalog.Oublier();
            try
            {
                using (new FilEventSystem())
                {
                    ForensicScreenController ecran = MonterEcran();
                    yield return null;
                    yield return MonterActeurs(ecran, 800000L);
                    string mot9 = MafiaCleanCity.I18n.Libelle.De("forensic", "bloc", "vous n’avez pas de quoi le payer");
                    string mot8 = MafiaCleanCity.I18n.Libelle.De("forensic", "bloc", "personne n’a rien à dire sur lui");

                    // 402, bundle muet
                    ecran.ClientPourTest.ReponseDAchatPourTest = () => (402L, CorpsRefus("PAYMENT_REQUIRED", "error.payment.required"));
                    int avant = ecran.RequetesEmises;
                    ProductionClickSupport.Click(GesteDe(0));
                    yield return null; yield return null; yield return null;
                    Assert.AreEqual(avant + 1, ecran.RequetesEmises);
                    Assert.AreEqual("PAYMENT_REQUIRED", ecran.DernierCodeDeRefus);
                    Assert.AreEqual(mot9, ecran.PhraseDeRefus, "402, clé non servie ⇒ le mot 9 (repli), jamais vide");
                    Assert.AreEqual(mot9, Texte("Panneau/Titre"), "le panneau dit le refus");
                    StringAssert.DoesNotContain("message de dev", Texte("Panneau/Titre") + Texte("Panneau/Texte"));
                    Assert.IsTrue(Meme(DesignTokens.Current.accentDanger, Sous("Panneau/Titre").GetComponent<TMPro.TextMeshProUGUI>().color), "402 : rouge");
                    Assert.AreEqual(3, ecran.GestesAllumes, "402 : les 3 gestes se RALLUMENT");
                    Button b0 = GesteDe(0);
                    Assert.IsTrue(b0.interactable && b0.targetGraphic.raycastTarget, "rallumé : cliquable ET joignable");

                    // un SECOND 402 sur la même ligne repart — clé servie cette fois, et elle NE GAGNE PAS (défaut A, f2 12/11 : la phrase
                    // générique servie parle d'un achat in-app ; ce refus-ci est un manque d'argent du jeu ⇒ le mot 9, servi ou non)
                    MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string> { ["error.payment.required"] = "Ceci exige un achat qui n’a pas abouti. Finalisez-le pour continuer." });
                    ProductionClickSupport.Click(b0);
                    yield return null; yield return null; yield return null;
                    Assert.AreEqual(avant + 2, ecran.RequetesEmises, "le second 402 repart : le geste était bien rallumé au doigt");
                    Assert.AreEqual(MafiaCleanCity.I18n.Libelle.De("forensic", "bloc", "vous n’avez pas de quoi le payer"), ecran.PhraseDeRefus,
                        "402, clé error.payment.required SERVIE ⇒ toujours le mot 9, jamais la phrase générique d'achat in-app");
                    StringAssert.DoesNotContain("Finalisez", Texte("Panneau/Titre") + Texte("Panneau/Texte"), "la phrase générique servie n'atteint pas le panneau");
                    Assert.AreEqual(3, ecran.GestesAllumes);
                    MafiaCleanCity.I18n.I18nCatalog.Oublier();

                    // 404 sur la ligne 1
                    ecran.ClientPourTest.ReponseDAchatPourTest = () => (404L, CorpsRefus("RESOURCE_NOT_FOUND", "error.resource.not_found"));
                    ProductionClickSupport.Click(GesteDe(1));
                    yield return null; yield return null; yield return null;
                    Assert.AreEqual(mot8, ecran.PhraseDeRefus, "404 ⇒ le mot 8");
                    Assert.IsTrue(Meme(DesignTokens.Current.accentWarning, Sous("Panneau/Titre").GetComponent<TMPro.TextMeshProUGUI>().color), "404 : orange");
                    Assert.AreEqual(2, ecran.GestesAllumes, "404 : CETTE ligne reste éteinte, les 2 autres se rallument");
                    Assert.IsFalse(GesteDe(1).interactable, "la ligne 404 est éteinte");
                    ecran.Basculer(); yield return null; ecran.Basculer(); yield return null; yield return null;
                    Assert.AreEqual(2, ecran.GestesAllumes, "pour la SESSION : la ligne 404 reste éteinte après reconstruction");

                    // 500 (tout autre code)
                    ecran.ClientPourTest.ReponseDAchatPourTest = () => (500L, CorpsRefus("INTERNAL_ERROR", "error.internal.unexpected"));
                    ProductionClickSupport.Click(GesteDe(2));
                    yield return null; yield return null; yield return null;
                    Assert.AreEqual(MafiaCleanCity.I18n.Libelle.De("forensic", "bloc", "on n'a pas eu de réponse. Ce n'est pas « tout va bien » : c'est « on ne sait pas »."),
                        ecran.PhraseDeRefus, "tout autre code ⇒ « on ne sait pas »");
                    Assert.AreEqual(2, ecran.GestesAllumes, "500 : les gestes se rallument (la ligne 404 exceptée)");
                    Assert.AreEqual(0, ecran.BandesAchetees.Count, "aucun refus n'achète");
                }
            }
            finally { MafiaCleanCity.I18n.I18nCatalog.Oublier(); }
        }

        /// <summary>RG8 (juge visuel r1 12/11, F1/F2 + dette latente du lot) — à 1080×1920 la 4ᵉ ligne n'entre dans la fenêtre qu'en DÉFILANT (précédent f2 11/11 : défilement
        /// d'un petit écran, contenu atteignable). « Atteignable » au DOIGT : un glissé posé sur le VIDE entre deux lignes (aucun bouton, aucun texte) a pour gestionnaire le
        /// ScrollRect de la fenêtre — vrai raycast de l'EventSystem. CONTRÔLE : le receveur de la fenêtre repassé non raycastable (le monde d'avant ListeDefilante L5) ⇒ le
        /// glissé n'atteint plus la fenêtre (il tombait sur le capteur du décor, derrière).</summary>
        [UnityTest, Timeout(120000)]
        [Category("ScreenB7")]
        public IEnumerator ScreenB7RG8_UnGlisseEntreDeuxLignes_AtteintLaFenetreDefilante()
        {
            using (new FilEventSystem())
            {
                ForensicScreenController ecran = MonterEcran();
                yield return null;
                yield return MonterActeurs(ecran, 800000L);
                ScrollRect sr = ecran.FenetreDefilante.Defilement;
                RectTransform l0 = (RectTransform)Ligne(0), l1 = (RectTransform)Ligne(1);
                Assert.IsTrue(AmenerDansLaFenetre(ecran, l1), "précondition : la ligne 1 est dans la fenêtre");
                Canvas.ForceUpdateCanvases();
                Vector2 bas0 = RectTransformUtility.WorldToScreenPoint(null, l0.TransformPoint(new Vector3(l0.rect.center.x, l0.rect.yMin, 0f)));
                Vector2 haut1 = RectTransformUtility.WorldToScreenPoint(null, l1.TransformPoint(new Vector3(l1.rect.center.x, l1.rect.yMax, 0f)));
                Assert.Greater(bas0.y - haut1.y, 1f, $"précondition : un vide entre les lignes 0 et 1 (bas0 {bas0.y:0.#}, haut1 {haut1.y:0.#})");
                Vector2 vide = (bas0 + haut1) * 0.5f;
                Assert.IsTrue(RectTransformUtility.RectangleContainsScreenPoint(sr.viewport, vide, null), "précondition : le point est dans la fenêtre");

                GameObject g = GestionnaireDeGlisseEn(vide, out string touche);
                Assert.AreSame(sr.gameObject, g, $"un glissé entre deux lignes atteint la fenêtre défilante (premier touché : {touche})");

                Image receveur = sr.GetComponent<Image>();
                receveur.raycastTarget = false;
                Assert.AreNotSame(sr.gameObject, GestionnaireDeGlisseEn(vide, out string toucheSans),
                    $"CONTRÔLE : receveur non raycastable ⇒ le glissé n'atteint plus la fenêtre (premier touché : {toucheSans})");
                receveur.raycastTarget = true;
            }
        }

        /// <summary>RG10 (f2 12/11) — le receveur DEVENU raycastable (ListeDefilante L5) ne vole AUCUN tap hors de sa fenêtre. Voisin mesuré : la PORTE (compteur cliquable
        /// juste au-dessus de la fenêtre) — vrai raycast à son centre : le premier gestionnaire de clic est la porte, et la fenêtre n'est PAS parmi les touchés ; idem à 2 px
        /// au-dessus du bord haut de la fenêtre (rien de la fenêtre n'y est touché). CONTRÔLE : le receveur étendu vers le haut (`raycastPadding`, la forme exacte d'un cadre
        /// plus grand que sa liste) ⇒ la fenêtre est touchée au centre de la porte, AVANT elle — l'instrument voit le vol.</summary>
        [UnityTest, Timeout(120000)]
        [Category("ScreenB7")]
        public IEnumerator ScreenB7RG10_LeReceveurDeLaFenetre_NeVoleAucunTapHorsDeSaFenetre()
        {
            using (new FilEventSystem())
            {
                ForensicScreenController ecran = MonterEcran();
                yield return null;
                yield return MonterActeurs(ecran, 800000L);
                Canvas.ForceUpdateCanvases();
                ScrollRect sr = ecran.FenetreDefilante.Defilement;
                Image receveur = sr.GetComponent<Image>();
                Assert.IsTrue(receveur.raycastTarget, "précondition : le receveur est raycastable (L5)");
                Button porte = Sous("Compteurs/Fenetre2").GetComponent<Button>();
                RectTransform rp = (RectTransform)porte.transform, rf = (RectTransform)sr.transform;

                List<RaycastResult> surPorte = Toucher(rp);
                Assert.Greater(surPorte.Count, 0, "ANTI-VACUITÉ : le centre de la porte touche quelque chose");
                Assert.AreSame(porte.gameObject, ExecuteEvents.GetEventHandler<IPointerClickHandler>(surPorte[0].gameObject),
                    $"le tap au centre de la porte va à la porte (premier touché : {surPorte[0].gameObject.name})");
                Assert.IsFalse(surPorte.Any(x => x.gameObject == sr.gameObject), "la fenêtre n'est pas touchée au centre de la porte");

                Vector2 hautFenetre = RectTransformUtility.WorldToScreenPoint(null, rf.TransformPoint(new Vector3(rf.rect.center.x, rf.rect.yMax, 0f)));
                var juste = new List<RaycastResult>();
                EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = hautFenetre + new Vector2(0f, 2f) }, juste);
                Assert.IsFalse(juste.Any(x => x.gameObject == sr.gameObject), "à 2 px au-dessus du bord haut, la fenêtre n'est pas touchée");

                // CONTRÔLE : un receveur plus grand que sa fenêtre VOLE le tap de la porte
                Vector4 avant = receveur.raycastPadding;
                float jusquALaPorte = RectTransformUtility.WorldToScreenPoint(null, rp.TransformPoint(rp.rect.center)).y - hautFenetre.y + 20f;
                // ⚠️ le RectMask2D de la fenêtre filtre AUSSI le raycast de son propre graphique (ICanvasRaycastFilter, rect strict) : un cadre « plus grand que sa liste »
                // = receveur ET masque étendus ensemble.
                RectMask2D masque = sr.GetComponent<RectMask2D>();
                Vector4 masqueAvant = masque != null ? masque.padding : Vector4.zero;
                receveur.raycastPadding = new Vector4(0f, 0f, 0f, -jusquALaPorte / rf.lossyScale.y);
                if (masque != null) masque.padding = new Vector4(0f, 0f, 0f, -jusquALaPorte / rf.lossyScale.y);
                List<RaycastResult> vole = Toucher(rp);
                Assert.IsTrue(vole.Count > 0 && vole[0].gameObject == sr.gameObject,
                    $"CONTRÔLE : receveur étendu jusqu'à la porte ⇒ la fenêtre est touchée la première (premier : {(vole.Count > 0 ? vole[0].gameObject.name : "rien")})");
                receveur.raycastPadding = avant;
                if (masque != null) masque.padding = masqueAvant;
            }
        }

        private static GameObject GestionnaireDeGlisseEn(Vector2 ecranPx, out string premier)
        {
            var r = new List<RaycastResult>();
            EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = ecranPx }, r);
            premier = r.Count > 0 ? r[0].gameObject.name : "rien";
            return r.Count == 0 ? null : ExecuteEvents.GetEventHandler<IDragHandler>(r[0].gameObject);
        }

        /// <summary>RG9 (juge visuel r1 12/11, F3) — le panneau de REFUS épouse sa phrase : surtitre + phrase, aucun troisième texte, et PAS de hauteur plancher (la maquette
        /// fait 53 px CSS, le plancher de 70 laissait 51 % de vide) — ni plancher de silhouette ni écrasement : au banc (place courte) un min de 0 rendait 0 u, mesuré au run 7. Mesuré sur la hauteur RÉELLE du panneau contre sa préférée ; puis l'encart de la vue
        /// acteurs (trois textes) retrouve son plancher et son troisième texte : CONTRÔLE que le plancher n'est rendu qu'au refus.</summary>
        [UnityTest, Timeout(120000)]
        [Category("ScreenB7")]
        public IEnumerator ScreenB7RG9_LePanneauDeRefus_EpouseSaPhrase_SansPlancher()
        {
            using (new FilEventSystem())
            {
                ForensicScreenController ecran = MonterEcran();
                yield return null;
                yield return MonterActeurs(ecran, 800000L);
                ecran.ClientPourTest.ReponseDAchatPourTest = () => (404L, CorpsRefus("RESOURCE_NOT_FOUND", "error.resource.not_found"));
                Assert.IsTrue(ProductionClickSupport.Click(GesteDe(1)));
                yield return null; yield return null; yield return null;
                Canvas.ForceUpdateCanvases();
                Assert.IsNotNull(ecran.PhraseDeRefus, "précondition : un refus est affiché");
                Assert.IsFalse(Sous("Panneau/Texte").gameObject.activeSelf, "au refus, le panneau n'a pas de troisième texte (il ne réserve pas sa ligne)");
                RectTransform pann = (RectTransform)Sous("Panneau");
                float contenu = LayoutUtility.GetPreferredHeight(pann);
                Assert.AreEqual(contenu, pann.rect.height, 1f, $"au refus, le panneau vaut ce qu'il contient ({contenu:0.#} u), pas un plancher (mesuré {pann.rect.height:0.#} u)");
                Assert.AreEqual(0f, pann.GetComponent<LayoutElement>().minHeight, 1e-3f, "au refus, le plancher de silhouette (70 px CSS) est levé");
                Assert.IsTrue(pann.GetComponent<PlancherAuContenu>().Actif, "au refus, le plancher est le CONTENU (sinon une pile à court de place écrase le panneau à 0 u)");
                Assert.AreEqual(contenu, LayoutUtility.GetMinHeight(pann), 1f, "au refus, le min du panneau vaut sa préférée");

                // l'encart des acteurs (sans refus) retrouve son plancher : un achat réussi efface la phrase de refus
                ecran.ClientPourTest.ReponseDAchatPourTest = () => (200L, CorpsAchat);
                Assert.IsTrue(ProductionClickSupport.Click(GesteDe(0)));
                yield return null; yield return null; yield return null;
                Canvas.ForceUpdateCanvases();
                Assert.IsNull(ecran.PhraseDeRefus, "précondition : l'achat a effacé le refus");
                Assert.IsTrue(Sous("Panneau/Texte").gameObject.activeSelf, "l'encart des acteurs a son troisième texte");
                Assert.Greater(pann.GetComponent<LayoutElement>().minHeight, 0f, "l'encart des acteurs retrouve son plancher");
                Assert.IsFalse(pann.GetComponent<PlancherAuContenu>().Actif, "l'encart des acteurs n'a pas le plancher-contenu du refus");
            }
        }

        /// <summary>Un achat sur `actorRef` avec la réponse (statut, corps) imposée ; la clé envoyée est ajoutée à `cles`.</summary>
        private static IEnumerator Essayer(ForensicClient client, string actorRef, long statut, string corps, List<string> cles)
        {
            client.ReponseDAchatPourTest = () => (statut, corps);
            yield return client.AcheterRenseignement("jeton-sans-valeur", actorRef, "lawyer", null, null);
            cles.Add(client.DerniereCleDAchat);
        }

        /// <summary>J-7d — issue INCONNUE ⇒ l'essai suivant réémet la MÊME clé : sans réponse, 5xx, 2xx illisible, requête en vol, 401/408/429,
        /// `RESOURCE_BUSY`, tout 4xx sans code servi lisible.</summary>
        [UnityTest, Category("ScreenB7")]
        public IEnumerator ScreenB7RG11_IssueInconnue_LEssaiSuivantReemetLaMemeCle()
        {
            var client = new ForensicClient();
            var cles = new List<string>();
            var issues = new (long statut, string corps)[]
            {
                (0L, null), (500L, CorpsRefus("INTERNAL_ERROR", null)), (502L, "<html>"), (200L, "illisible"), (200L, "{}"),
                (409L, CorpsRefus("IDEMPOTENCY_REQUEST_IN_FLIGHT", null)), (409L, CorpsRefus("RESOURCE_BUSY", null)), (409L, "<html>"),
                (401L, CorpsRefus("AUTH_TOKEN_EXPIRED", null)), (408L, null), (429L, null),
                (403L, "<html>"), (404L, null), (405L, "<html>405 Not Allowed</html>"),
            };
            foreach ((long statut, string corps) in issues)
                yield return Essayer(client, "4f21aaaa", statut, corps, cles);
            yield return Essayer(client, "4f21aaaa", 200L, CorpsAchat, cles);

            Assert.IsTrue(System.Guid.TryParse(cles[0], out _), "la clé est un UUID");
            for (int i = 1; i < cles.Count; i++) Assert.AreEqual(cles[0], cles[i], $"essai {i} (après {issues[i - 1].statut}) : même clé");
        }

        /// <summary>J-7d — un 200 lu et un refus métier CLOSENT le geste : l'essai suivant porte une clé NEUVE (un refus 4xx est mémorisé par le back
        /// sous la clé et serait rejoué à vie).</summary>
        [UnityTest, Category("ScreenB7")]
        public IEnumerator ScreenB7RG12_AchatLuOuRefusMetier_LEssaiSuivantPorteUneCleNeuve()
        {
            var client = new ForensicClient();
            var cles = new List<string>();
            var issues = new (long statut, string corps)[]
            {
                (402L, CorpsRefus("PAYMENT_REQUIRED", null)), (409L, CorpsRefus("INSUFFICIENT_FUNDS", null)),
                (404L, CorpsRefus("RESOURCE_NOT_FOUND", null)), (400L, CorpsRefus("VALIDATION_FAILED", null)), (200L, CorpsAchat),
            };
            foreach ((long statut, string corps) in issues)
                yield return Essayer(client, "4f21aaaa", statut, corps, cles);
            yield return Essayer(client, "4f21aaaa", 0L, null, cles);

            CollectionAssert.AllItemsAreUnique(cles);
        }

        /// <summary>J-7d — une clé PAR ACTEUR : le second acteur a la sienne, et son achat ne fait pas oublier celle du premier.</summary>
        [UnityTest, Category("ScreenB7")]
        public IEnumerator ScreenB7RG13_DeuxActeurs_DeuxCles()
        {
            var client = new ForensicClient();
            var cles = new List<string>();
            yield return Essayer(client, "4f21aaaa", 0L, null, cles);
            yield return Essayer(client, "9c07bbbb", 0L, null, cles);
            yield return Essayer(client, "9c07bbbb", 200L, CorpsAchat, cles);
            yield return Essayer(client, "4f21aaaa", 0L, null, cles);

            Assert.AreNotEqual(cles[0], cles[1], "deux acteurs, deux clés");
            Assert.AreEqual(cles[1], cles[2]);
            Assert.AreEqual(cles[0], cles[3], "le premier acteur garde la sienne");
        }

        /// <summary>J-7d — réponse perdue, écran FERMÉ puis rouvert (contrôleur et client neufs) : le même geste réémet la même clé.</summary>
        [UnityTest, Timeout(120000), Category("ScreenB7")]
        public IEnumerator ScreenB7RG14_EcranRouvert_MemeCle()
        {
            using (new FilEventSystem())
            {
                ForensicScreenController ecran = MonterEcran();
                yield return null;
                yield return MonterActeurs(ecran, 800000L);
                ForensicClient avant = ecran.ClientPourTest;
                avant.ReponseDAchatPourTest = () => (0L, null);
                Assert.IsTrue(ProductionClickSupport.Click(GesteDe(0)));
                yield return null; yield return null; yield return null;
                string cle = avant.DerniereCleDAchat;
                Assert.IsNotNull(cle, "précondition : l'achat est parti");

                Object.DestroyImmediate(RacineEcran());
                Object.DestroyImmediate(hostGo);
                ecran = MonterEcran();
                yield return null;
                yield return MonterActeurs(ecran, 800000L);
                Assert.AreNotSame(avant, ecran.ClientPourTest, "précondition : un client neuf");
                ecran.ClientPourTest.ReponseDAchatPourTest = () => (200L, CorpsAchat);
                Assert.IsTrue(ProductionClickSupport.Click(GesteDe(0)));
                yield return null; yield return null; yield return null;
                Assert.AreEqual(cle, ecran.ClientPourTest.DerniereCleDAchat, "même clé après réouverture");
                Assert.IsTrue(ecran.BandesAchetees.ContainsKey(RefDe0));
            }
        }

        /// <summary>J-7d — l'en-tête RÉELLEMENT envoyé (le substitut du transport le saute) : un écouteur local reçoit les deux POST, la première
        /// réponse est perdue (502 d'un proxy), la seconde aboutit. Les deux portent la même clé.</summary>
        [UnityTest, Timeout(120000), Category("ScreenB7")]
        public IEnumerator ScreenB7RG15_SurLeFil_ReponsePerdue_MemeEnTeteDIdempotence()
        {
            var sonde = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback, 0);
            sonde.Start();
            int port = ((System.Net.IPEndPoint)sonde.LocalEndpoint).Port;
            sonde.Stop();
            string racine = "http://127.0.0.1:" + port;
            var recues = new List<string>();
            using (var ecouteur = new System.Net.HttpListener())
            {
                ecouteur.Prefixes.Add(racine + "/");
                ecouteur.Start();
                System.AsyncCallback recu = null;
                recu = ar =>
                {
                    try
                    {
                        System.Net.HttpListenerContext ctx = ecouteur.EndGetContext(ar);
                        int rang;
                        lock (recues) { recues.Add(ctx.Request.Headers[MafiaCleanCity.ClientHttp.EnTeteIdempotence]); rang = recues.Count; }
                        byte[] octets = System.Text.Encoding.UTF8.GetBytes(rang == 1 ? "<html>502</html>" : CorpsAchat);
                        ctx.Response.StatusCode = rang == 1 ? 502 : 200;
                        ctx.Response.OutputStream.Write(octets, 0, octets.Length);
                        ctx.Response.Close();
                        ecouteur.BeginGetContext(recu, null);
                    }
                    catch (System.Exception) { }
                };
                ecouteur.BeginGetContext(recu, null);

                var client = new ForensicClient { BaseUrl = racine };
                AchatRenseignementDto dto = null;
                long statut = 0;
                yield return client.AcheterRenseignement("jeton-sans-valeur", RefDe0, "lawyer", null, (s, c) => statut = s);
                Assert.AreEqual(502L, statut, "précondition : la première réponse est perdue");
                yield return client.AcheterRenseignement("jeton-sans-valeur", RefDe0, "lawyer", d => dto = d, null);
                Assert.IsNotNull(dto, "précondition : le second essai aboutit");

                lock (recues)
                {
                    Assert.AreEqual(2, recues.Count, "deux POST reçus");
                    Assert.IsTrue(System.Guid.TryParse(recues[0], out _), "la clé envoyée est un UUID");
                    Assert.AreEqual(recues[0], recues[1], "même clé d'idempotence sur le fil");
                }
            }
        }

        /// <summary>J-7d — un 404 SANS code (proxy) n'est pas « rien à dire » : la phrase de l'issue inconnue, et la ligne ne se fige pas.</summary>
        [UnityTest, Timeout(120000), Category("ScreenB7")]
        public IEnumerator ScreenB7RG16_Un404SansCode_NeFigePasLaLigne()
        {
            using (new FilEventSystem())
            {
                ForensicScreenController ecran = MonterEcran();
                yield return null;
                yield return MonterActeurs(ecran, 800000L);
                ecran.ClientPourTest.ReponseDAchatPourTest = () => (404L, "<html>404</html>");
                Assert.IsTrue(ProductionClickSupport.Click(GesteDe(0)));
                yield return null; yield return null; yield return null;
                Assert.AreEqual(MafiaCleanCity.I18n.Libelle.De("forensic", "bloc", "on n'a pas eu de réponse. Ce n'est pas « tout va bien » : c'est « on ne sait pas »."),
                    ecran.PhraseDeRefus);
                Assert.AreEqual(0, ecran.ActeursSansRien.Count);
                Assert.AreEqual(3, ecran.GestesAllumes, "les 3 gestes se rallument");
            }
        }

        /// <summary>G6 — les clés du DTO du POST sont EXACTEMENT celles du `return` servi (`purchaseId`, `band`, `costCents`). Une clé de plus au
        /// CORPS est jetée par `JsonUtility` (forme G, contrôle ci-dessous) : c'est le DTO qu'on garde.</summary>
        [Test]
        [Category("ScreenB7")]
        public void ScreenB7RG6_LeDtoDeLAchat_PorteLesTroisClesServies()
        {
            CollectionAssert.AreEquivalent(new[] { "purchaseId", "band", "costCents" },
                typeof(AchatRenseignementDto).GetFields().Select(f => f.Name).ToArray());
            var dto = JsonUtility.FromJson<AchatRenseignementEnvelope>(
                "{\"payload\":{\"data\":{\"purchaseId\":\"p\",\"band\":\"silent\",\"costCents\":800000,\"suspicion_level\":0.42}}}").payload.data;
            Assert.AreEqual("silent", dto.band); Assert.AreEqual(800000L, dto.costCents);
        }

        /// <summary>G7 — DÉTECTEUR de TD-1180 : les clés du GET des acteurs sont EXACTEMENT `{actors, intelCostCents}` (`PrixServiCents` est une
        /// propriété, invisible à `GetFields`). Le jour où le back sert la dernière bande achetée et qu'on l'ajoute au DTO, cette garde rougit : la
        /// bande deviendra RELISIBLE, et le mot 7 (« ne sera pas redit ») faux.</summary>
        [Test]
        [Category("ScreenB7")]
        public void ScreenB7RG7_LeGetDesActeurs_NeRelitAucuneBande_DetecteurTD1180()
        {
            CollectionAssert.AreEquivalent(new[] { "actors", "intelCostCents" },
                typeof(GetActeursResponseDto).GetFields().Select(f => f.Name).ToArray());
        }
    }
}
