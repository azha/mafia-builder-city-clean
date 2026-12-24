using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.TestTools;
using MafiaCleanCity.I18n;
using MafiaCleanCity.Shell;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Operational.Tests
{
    /// <summary>㊱ « L'horizon » — LOT HORIZON (contrat `LOT-HORIZON-CONTRAT.md` §2, 21/12) : les MOTS des cartes et du panneau viennent de leur clé SERVIE.
    ///   M1  clés servies ⇒ titre, description et condition = la valeur du catalogue
    ///   M2  clés NON servies ⇒ AUCUNE chaîne rendue ne commence par `capability.`, ni la ligne « Cle » ; titre = un mot déjà servi
    ///   M3  panneau, cartes présentes : titre + phrases des deux gestes (seulement ceux que le pied offre) ; état vide : la phrase D1 par sa clé
    ///   M4  1080×1920 ET 1080×2400 : le titre du panneau ne recouvre pas son paragraphe, le pied reste entier
    /// Chaque garde a son CONTRÔLE POSITIF : la même mesure, sur une entrée fabriquée pour la faire rougir, DOIT rougir.
    /// ⛔ Corps FABRIQUÉS (`RendrePourTest`) : ils prouvent ce que l'écran en FAIT, jamais que le back les émet.</summary>
    [Category("ScreenC6")]
    public class HorizonMotsPlayModeTests
    {
        private GameObject hote;

        [SetUp]
        public void SetUp() { I18nCatalog.Oublier(); Libelle.RemettreLesCompteurs(); }

        [TearDown]
        public void TearDown()
        {
            GameObject reste = GameObject.Find("HorizonRoot");
            while (reste != null) { Object.DestroyImmediate(reste); reste = GameObject.Find("HorizonRoot"); }
            if (hote != null) Object.DestroyImmediate(hote);
            hote = null;
            I18nCatalog.Oublier();
            Libelle.RemettreLesCompteurs();
        }

        private HorizonScreenController Monter()
        {
            hote = new GameObject("HorizonScreen", typeof(RectTransform));
            return hote.AddComponent<HorizonScreenController>();
        }

        // La puce d'une condition tenue, en or (`#d9ab4e`).
        private static string Puce => $"<color=#{ColorUtility.ToHtmlStringRGB(MafiaCleanCity.Theme.DesignTokens.Current.hudMoneyUnderlineGold)}><b>·</b></color>";

        private static Transform Corps() => GameObject.Find("HorizonRoot").transform.Find("Corps");

        private static HorizonCardDto Carte(string id, string statut = "seen", bool recule = false, bool abordable = true) => new HorizonCardDto
        {
            card_id = id, capability_key = "capability.vocab_tier_3", name_i18n_key = "capability.vocab_tier_3.name",
            desc_i18n_key = "capability.vocab_tier_3.desc", view_status = statut, adoption_cost = 3, affordable = abordable, predicate_regressed = recule,
            visible_predicates = new[] { new HorizonPredicateDto { predicate_type = "CURRENT_VOCAB_TIER_IS", desc_i18n_key = "capability.vocab_tier_3.predicate.current_vocab_tier_is" } },
        };

        private static GetMetaHorizonFeedResponseDto Flux(params HorizonCardDto[] cartes) => new GetMetaHorizonFeedResponseDto { cards = cartes };

        private static Dictionary<string, string> Servis() => new Dictionary<string, string>
        {
            { "capability.vocab_tier_3.name", "Les consignes de la maison" },
            { "capability.vocab_tier_3.desc", "Vos lieutenants entendent vos consignes jusqu'au bout." },
            { "capability.vocab_tier_3.predicate.current_vocab_tier_is", "Vos consignes sont au palier trois." },
        };

        /// <summary>Tout texte RENDU (TMP actifs ou non) dont la valeur commence par `capability.` — la clé brute à l'écran.</summary>
        private static List<string> ClesBrutesRendues(GameObject racine) =>
            racine.GetComponentsInChildren<TextMeshProUGUI>(true)
                  .Where(t => t.text != null && System.Text.RegularExpressions.Regex.Replace(t.text, "<[^>]+>", "").TrimStart('·', '×', ' ').StartsWith("capability.")).Select(t => t.name + " = " + t.text).ToList();

        private static string Texte(Transform sous, string chemin) => sous.Find(chemin).GetComponent<TextMeshProUGUI>().text;

        // ═══ M1 ═══════════════════════════════════════════════════════════════════════════════════════════════════

        [UnityTest]
        public IEnumerator ScreenC6M1_ClesServies_LeTitreLaDescriptionEtLaConditionSontLesMotsServis()
        {
            I18nCatalog.ChargerPourTest("fr", Servis());
            HorizonScreenController ecran = Monter();
            ecran.RendrePourTest(Flux(Carte("c-1")));
            yield return null; yield return null;

            Transform carte = Corps().GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "Carte_c-1");
            Assert.IsNotNull(carte, "anti-vacuité : la carte est rendue");
            Assert.AreEqual("Les consignes de la maison", Texte(carte, "Titre"));
            Assert.AreEqual("Vos lieutenants entendent vos consignes jusqu'au bout.", Texte(carte, "Desc"));
            StringAssert.StartsWith(Puce + "<indent=", Texte(carte, "Pred"));
            StringAssert.EndsWith("px>Vos consignes sont au palier trois.", Texte(carte, "Pred"));
            Transform surTitre = Corps().Find("Panneau/SurTitre");
            Assert.IsTrue(surTitre.gameObject.activeSelf, "nom servi ⇒ le panneau porte son surtitre (`.pann i`, #115)");
            Assert.AreEqual("Les consignes de la maison", surTitre.GetComponent<TextMeshProUGUI>().text);
            Assert.IsNull(carte.Find("Cle"), "la ligne « Cle » (`capability_key`) a disparu");
            // Le prix servi (`adoption_cost` = 3) est dessiné, et la description passe SOUS la colonne étiquette + prix.
            string prix = System.Text.RegularExpressions.Regex.Replace(Texte(carte, "Prix"), "<[^>]+>", " ");
            StringAssert.StartsWith("3", prix);
            StringAssert.Contains("jetons", prix);
            float BasDe(string n) { var c = new Vector3[4]; ((RectTransform)carte.Find(n)).GetWorldCorners(c); return c[0].y; }
            float HautDe(string n) { var c = new Vector3[4]; ((RectTransform)carte.Find(n)).GetWorldCorners(c); return c[1].y; }
            Assert.LessOrEqual(HautDe("Desc"), BasDe("Prix") + 0.5f, "le prix recouvre la description");
            ecran.RendrePourTest(Flux(Carte("c-2", recule: true)));
            yield return null; yield return null;
            Transform reculee = Corps().GetComponentsInChildren<Transform>(true).First(t => t.name == "Carte_c-2");
            StringAssert.StartsWith(Puce, Texte(reculee, "Pred"), "le back ne sert que les conditions tenues : jamais « × » sur elles");
            Assert.IsNotNull(reculee.Find("Perte"), "le recul reste dit");
            Assert.IsEmpty(ClesBrutesRendues(GameObject.Find("HorizonRoot")));
        }

        // ═══ M2 ═══════════════════════════════════════════════════════════════════════════════════════════════════

        [UnityTest]
        public IEnumerator ScreenC6M2_ClesNonServies_AucuneCleBruteALEcran_TitreRepliSurUnMotServi()
        {
            HorizonScreenController ecran = Monter();
            ecran.RendrePourTest(Flux(Carte("c-1"), Carte("c-2", recule: true)));
            yield return null; yield return null;

            GameObject racine = GameObject.Find("HorizonRoot");
            Assert.AreEqual(2, Corps().GetComponentsInChildren<Transform>(true).Count(t => t.name.StartsWith("Carte_")), "anti-vacuité : 2 cartes rendues");
            Assert.IsEmpty(ClesBrutesRendues(racine), "aucune chaîne rendue ne commence par `capability.`");
            foreach (Transform carte in Corps().GetComponentsInChildren<Transform>(true).Where(t => t.name.StartsWith("Carte_")))
            {
                Assert.AreEqual("L'horizon", Texte(carte, "Titre"), "titre non servi ⇒ un mot DÉJÀ servi (horizon.bloc.l_horizon), jamais la clé");
                Assert.IsNull(carte.Find("Cle"), "plus de ligne « Cle »");
                Assert.IsNull(carte.Find("Desc"), "description non servie ⇒ ligne ABSENTE");
                Assert.IsNull(carte.Find("Pred"), "condition non servie ⇒ ligne ABSENTE");
            }
        }

        /// <summary>CONTRÔLE POSITIF de M1/M2 : la mesure `ClesBrutesRendues` VOIT une clé brute — sur un arbre où on en pose une.</summary>
        [UnityTest]
        public IEnumerator ScreenC6M2_Controle_LaMesureVoitUneCleBrute()
        {
            var racine = new GameObject("RacineDeControle", typeof(RectTransform));
            try
            {
                var go = new GameObject("Titre", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                go.transform.SetParent(racine.transform, false);
                go.GetComponent<TextMeshProUGUI>().text = "capability.vocab_tier_3.name";
                var p = new GameObject("Pred", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                p.transform.SetParent(racine.transform, false);
                p.GetComponent<TextMeshProUGUI>().text = Puce + "capability.vocab_tier_3.predicate.x";   // le format réellement rendu (puce balisée)
                Assert.AreEqual(2, ClesBrutesRendues(racine).Count, "le contrôle DOIT rougir : une clé nue, et une clé nue sous sa puce");
            }
            finally { Object.DestroyImmediate(racine); }
            yield return null;
        }

        // ═══ M3 ═══════════════════════════════════════════════════════════════════════════════════════════════════

        private const string TitreBloc = "Ce qui s’ouvre, et pourquoi";
        private const string Prendre = "Prendre une carte engage votre décision de structure du jour.";
        private const string Reporter = "Mise de côté, elle revient demain.";
        private const string PhraseVide = "Une possibilité apparaît quand ce que vous faites remplit ses conditions. Rien ici ne s’achète directement.";

        [UnityTest]
        public IEnumerator ScreenC6M3_CartesPresentes_LePanneauDitLeTitreEtCeQueChaqueGesteEngage()
        {
            HorizonScreenController ecran = Monter();
            ecran.RendrePourTest(Flux(Carte("c-1")));
            yield return null; yield return null;
            Transform pann = Corps().Find("Panneau");
            Assert.AreEqual(TitreBloc, Texte(pann, "Titre"));
            Assert.AreEqual(Prendre + "\n" + Reporter, Texte(pann, "Texte"), "les deux gestes sont offerts ⇒ les deux phrases");
            Assert.IsFalse(pann.Find("SurTitre").gameObject.activeSelf, "aucun nom servi (catalogue vide) ⇒ aucun sur-titre fantôme");
            Assert.IsTrue(Libelle.ClesEnRepli.Contains("horizon.geste.mise_de_cote_elle_revient_demain"), "le repli passe par la clé FIXÉE du contrat, et se compte");
            Assert.IsTrue(Libelle.ClesEnRepli.Contains("horizon.bloc.ce_qui_s_ouvre_et_pourquoi"));

            ecran.RendrePourTest(Flux(Carte("c-1", statut: "deferred")));
            yield return null; yield return null;
            Assert.AreEqual(Prendre, Texte(Corps().Find("Panneau"), "Texte"), "carte déjà reportée ⇒ « Plus tard » n'est plus offert, sa phrase non plus");

            ecran.RendrePourTest(Flux(Carte("c-1", statut: "adopted")));
            yield return null; yield return null;
            string texte = Texte(Corps().Find("Panneau"), "Texte");
            Assert.AreEqual(PhraseVide, texte, "rien à prendre ⇒ le panneau dit la phrase de l'état vide");
            StringAssert.DoesNotContain(Prendre, texte, "aucune carte à prendre ⇒ aucune phrase de geste");
            StringAssert.DoesNotContain(Reporter, texte, "aucune carte à prendre ⇒ aucune phrase de geste");
        }

        [UnityTest]
        public IEnumerator ScreenC6M3_PhrasesServies_L_EmportentSurLeRepli()
        {
            I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string>
            {
                { "horizon.bloc.ce_qui_s_ouvre_et_pourquoi", "TITRE SERVI" },
                { "horizon.geste.prendre_une_carte_engage_votre_decision_de_structure_du_jour", "PRENDRE SERVI" },
                { "horizon.geste.mise_de_cote_elle_revient_demain", "REPORT SERVI" },
                { "horizon.bloc.une_possibilite_apparait_quand_ce_que_vous_faites_remplit_ses_conditions", "VIDE SERVI" },
            });
            HorizonScreenController ecran = Monter();
            ecran.RendrePourTest(Flux(Carte("c-1")));
            yield return null; yield return null;
            Assert.AreEqual("TITRE SERVI", Texte(Corps().Find("Panneau"), "Titre"));
            Assert.AreEqual("PRENDRE SERVI\nREPORT SERVI", Texte(Corps().Find("Panneau"), "Texte"));
            ecran.RendrePourTest(Flux());
            yield return null; yield return null;
            Assert.AreEqual("VIDE SERVI", Texte(Corps().Find("Panneau"), "Texte"), "D1 : la phrase de l'état vide vient de sa clé");
        }

        [UnityTest]
        public IEnumerator ScreenC6M3_EtatVide_LaPhraseD1_ParSaCle_RepliAuContrat()
        {
            HorizonScreenController ecran = Monter();
            ecran.RendrePourTest(Flux());
            yield return null; yield return null;
            Assert.AreEqual("Une possibilité apparaît quand ce que vous faites remplit ses conditions. Rien ici ne s’achète directement.",
                Texte(Corps().Find("Panneau"), "Texte"));
            Assert.IsTrue(Libelle.ClesEnRepli.Contains("horizon.bloc.une_possibilite_apparait_quand_ce_que_vous_faites_remplit_ses_conditions"),
                "la phrase passe par la clé FIXÉE du contrat : son repli se COMPTE (DetteDatee tant qu'elle n'est pas servie)");
        }

        // ═══ M4 — la géométrie, aux DEUX résolutions ═════════════════════════════════════════════════════════════

        /// <summary>Un titre de panneau SERVI, assez long pour passer à plusieurs lignes à 1080 de large.</summary>
        private const string TitreLong = "Ce qui s’ouvre, et pourquoi — ce que vos consignes aux lieutenants rendent possible dès demain matin, carte après carte";

        /// <summary>Le rectangle MONDE de l'encre rendue (ses glyphes), pas du rect du texte.</summary>
        private static Rect EncreDe(TextMeshProUGUI t)
        {
            t.ForceMeshUpdate();
            Bounds b = t.textBounds;
            Vector3 a = t.rectTransform.TransformPoint(b.min), z = t.rectTransform.TransformPoint(b.max);
            return Rect.MinMaxRect(Mathf.Min(a.x, z.x), Mathf.Min(a.y, z.y), Mathf.Max(a.x, z.x), Mathf.Max(a.y, z.y));
        }

        private sealed class MesureDuPanneau { public float Recouvrement; public float PanneauEcrase; public float PiedEcrase; public float LignesTitre; }

        /// <summary>Monte l'écran dans un canvas MONDE L×H (1 u = 1 px) sous le chrome de J03 (inset bas 245) ; mesure sur le RECTANGLE MONTÉ.
        /// `figee` = CONTRÔLE : la hauteur du panneau est refigée à son ancien plancher (min = preferred), l'état d'avant le correctif.</summary>
        private IEnumerator Mesurer(int L, int H, bool figee, MesureDuPanneau sortie)
        {
            float hautAvant = ShellChrome.TopInsetPx, basAvant = ShellChrome.BottomInsetPx;
            var cvGo = new GameObject("CanvasDeMesureMots", typeof(RectTransform), typeof(Canvas));
            try
            {
                cvGo.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
                ((RectTransform)cvGo.transform).sizeDelta = new Vector2(L, H);
                cvGo.transform.position = Vector3.zero;
                ShellChrome.PublierInsets(0f, 245f);
                I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string> { { "horizon.bloc.ce_qui_s_ouvre_et_pourquoi", TitreLong } });

                hote = new GameObject("HorizonScreen", typeof(RectTransform));
                hote.transform.SetParent(cvGo.transform, false);
                HorizonScreenController ecran = hote.AddComponent<HorizonScreenController>();
                ecran.RendrePourTest(Flux(Carte("c-1")));
                yield return null; yield return null;
                Transform corps = Corps();
                if (figee)
                {
                    LayoutElement le = corps.Find("Panneau").GetComponent<LayoutElement>();
                    float css = EchelleMaquette.Px(1f, (RectTransform)GameObject.Find("HorizonRoot").transform, EchelleMaquette.LargeurEcransBrennar);
                    le.minHeight = 70f * css; le.preferredHeight = 70f * css;
                }
                Canvas.ForceUpdateCanvases();
                LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)corps);
                Canvas.ForceUpdateCanvases();

                // ⛔ L'ENCRE, PAS LES RECTS : deux frères d'un `VerticalLayoutGroup` ne se chevauchent JAMAIS (positions cumulatives, le manque de place
                // réduit la TAILLE) — le recouvrement de TD-1406 est un débordement d'encre (TMP en Overflow). Instrument : `ExceptionsNonRecouvrement`.
                TextMeshProUGUI titre = corps.Find("Panneau/Titre").GetComponent<TextMeshProUGUI>();
                TextMeshProUGUI texte = corps.Find("Panneau/Texte").GetComponent<TextMeshProUGUI>();
                float basEncreTitre = EncreDe(titre).yMin, hautEncreTexte = EncreDe(texte).yMax;
                sortie.Recouvrement = hautEncreTexte > basEncreTitre ? hautEncreTexte - basEncreTitre : 0f;   // > 0 ⇒ l'encre du titre descend dans celle du paragraphe
                sortie.LignesTitre = titre.textInfo.lineCount;
                // la condition de la correction : le panneau a SA hauteur naturelle (le déficit contre Σpref est pris sur lui seul : seul `pref > min` de `Corps`)
                var pann = (RectTransform)corps.Find("Panneau");
                float manque = LayoutUtility.GetPreferredHeight(pann) - pann.rect.height;
                sortie.PanneauEcrase = manque > 0.5f ? manque : 0f;
                // …et le pied garde les siennes (volet « non-écrasement » de G8)
                var prendre = (RectTransform)corps.Find("Pied/Prendre");
                var plusTard = (RectTransform)corps.Find("Pied/PlusTard");
                float m1 = LayoutUtility.GetPreferredHeight(prendre) - prendre.rect.height, m2 = LayoutUtility.GetPreferredHeight(plusTard) - plusTard.rect.height;
                sortie.PiedEcrase = Mathf.Max(0f, Mathf.Max(m1, m2) > 0.5f ? Mathf.Max(m1, m2) : 0f);
            }
            finally
            {
                ShellChrome.PublierInsets(hautAvant, basAvant);
                if (cvGo != null) Object.DestroyImmediate(cvGo);
            }
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator ScreenC6M4_A1920Et2400_LeTitreNeRecouvrePasSonParagraphe_LePiedResteEntier()
        {
            foreach (int H in new[] { 1920, 2400 })
            {
                var m = new MesureDuPanneau();
                yield return Mesurer(1080, H, false, m);
                Assert.Greater(m.LignesTitre, 1f, $"précondition ({H}) : le titre servi passe sur plusieurs lignes (sinon la garde ne mesure rien)");
                Assert.LessOrEqual(m.Recouvrement, 0.5f, $"1080×{H} : le titre du panneau descend de {m.Recouvrement:0.0} px dans son paragraphe");
                Assert.AreEqual(0f, m.PanneauEcrase, 0.5f, $"1080×{H} : le panneau est écrasé de {m.PanneauEcrase:0} px sous sa hauteur naturelle (Σ des préférées de `Corps` > sa hauteur)");
                Assert.AreEqual(0f, m.PiedEcrase, 0.5f, $"1080×{H} : un geste du pied est écrasé de {m.PiedEcrase:0} px sous sa hauteur naturelle");
                if (hote != null) { Object.DestroyImmediate(hote); hote = null; }
                GameObject r = GameObject.Find("HorizonRoot"); if (r != null) Object.DestroyImmediate(r);
            }
        }

        /// <summary>CONTRÔLE POSITIF de M4 : avec la hauteur REFIGÉE (l'état d'avant), la même mesure DOIT voir un recouvrement. Si ce test rougit, la garde
        /// M4 ne prouvait rien : elle verrait vert sur un titre qui déborde.</summary>
        [UnityTest, Timeout(60000)]
        public IEnumerator ScreenC6M4_Controle_UneHauteurFigee_FaitRougirLaMesure()
        {
            var m = new MesureDuPanneau();
            yield return Mesurer(1080, 1920, true, m);
            Assert.Greater(m.Recouvrement, 0.5f, "le contrôle DOIT rougir : à hauteur figée, un titre sur plusieurs lignes recouvre son paragraphe");
        }

        // ═══ M5 — la carte n'est jamais comprimée par la fenêtre de la liste ═════════════════════════════════════

        /// <summary>Deux cartes aux mots longs dans un canvas MONDE 1080×1920 ; rend le plus grand manque (hauteur naturelle − hauteur posée) des textes de carte.
        /// `etiree` = CONTRÔLE : le contenu est ré-étiré à la fenêtre, l'état d'avant le correctif.</summary>
        private IEnumerator MesurerLesCartes(bool etiree, float[] manque)
        {
            float hautAvant = ShellChrome.TopInsetPx, basAvant = ShellChrome.BottomInsetPx;
            var cvGo = new GameObject("CanvasDeMesureCartes", typeof(RectTransform), typeof(Canvas));
            try
            {
                cvGo.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
                ((RectTransform)cvGo.transform).sizeDelta = new Vector2(1080, 1920);
                cvGo.transform.position = Vector3.zero;
                ShellChrome.PublierInsets(0f, 245f);
                Dictionary<string, string> mots = Servis();
                mots["capability.vocab_tier_3.desc"] = "Vos ordres à un lieutenant peuvent aller plus loin qu’un seul geste, et la suite tient sur plusieurs lignes à cette largeur.";
                I18nCatalog.ChargerPourTest("fr", mots);
                hote = new GameObject("HorizonScreen", typeof(RectTransform));
                hote.transform.SetParent(cvGo.transform, false);
                HorizonScreenController ecran = hote.AddComponent<HorizonScreenController>();
                ecran.RendrePourTest(Flux(Carte("c-1"), Carte("c-2")));
                yield return null; yield return null;
                var contenu = (RectTransform)Corps().Find("Liste/Cartes");
                if (etiree)
                {
                    contenu.GetComponent<ContentSizeFitter>().enabled = false;
                    contenu.anchorMin = Vector2.zero; contenu.anchorMax = Vector2.one; contenu.offsetMin = Vector2.zero; contenu.offsetMax = Vector2.zero;
                }
                Canvas.ForceUpdateCanvases();
                LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)Corps());
                Canvas.ForceUpdateCanvases();
                LayoutRebuilder.ForceRebuildLayoutImmediate(contenu);
                TextMeshProUGUI[] textes = contenu.GetComponentsInChildren<TextMeshProUGUI>(false);
                Assert.GreaterOrEqual(textes.Length, 6, "anti-vacuité : deux cartes, titre + description + condition");
                manque[0] = textes.Max(t => LayoutUtility.GetPreferredHeight(t.rectTransform) - t.rectTransform.rect.height);
                Assert.IsNotNull(Corps().Find("Liste").GetComponent<ScrollRect>(), "la liste défile");
            }
            finally
            {
                ShellChrome.PublierInsets(hautAvant, basAvant);
                if (cvGo != null) Object.DestroyImmediate(cvGo);
            }
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator ScreenC6M5_A1920_AucunTexteDeCarteNEstComprime()
        {
            var manque = new float[1];
            yield return MesurerLesCartes(false, manque);
            Assert.LessOrEqual(manque[0], 0.5f, $"un texte de carte est comprimé de {manque[0]:0.0} px sous sa hauteur naturelle");
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator ScreenC6M5_Controle_UnContenuEtireALaFenetre_FaitRougirLaMesure()
        {
            var manque = new float[1];
            yield return MesurerLesCartes(true, manque);
            Assert.Greater(manque[0], 0.5f, "le contrôle DOIT rougir : étiré à la fenêtre, le contenu comprime ses textes");
        }

        // ═══ M6 — les compteurs, les cartes prises, l'état « que des prises » ════════════════════════════════════

        private static string CarteJson(string id, string statut = "seen", bool recule = false) =>
            "{\"card_id\":\"" + id + "\",\"view_status\":\"" + statut + "\",\"adoption_cost\":3,\"affordable\":true,\"predicate_regressed\":"
            + (recule ? "true" : "false") + ",\"visible_predicates\":[]}";

        /// <summary>Le parse RÉEL (l'enveloppe du client) : un DTO construit en C# ne prouve pas que le champ est déclaré sous le bon nom.
        /// `emplacements` null ⇒ la clé `feed_slots` est ABSENTE du JSON.</summary>
        private static GetMetaHorizonFeedResponseDto FluxServi(int? emplacements, params string[] cartes) =>
            JsonUtility.FromJson<GetMetaHorizonFeedEnvelope>("{\"payload\":{\"data\":{\"cards\":[" + string.Join(",", cartes) + "]"
                + (emplacements.HasValue ? ",\"feed_slots\":" + emplacements.Value : "") + "}}}").payload.data;

        private static string Compteur(int i) =>
            System.Text.RegularExpressions.Regex.Replace(Texte(Corps(), "Compteurs/Fenetre" + i + "/Nombre"), "<[^>]+>", "");

        private static void AssertCompteurs(string aPortee, string prises, string reculees)
        {
            Assert.AreEqual(aPortee, Compteur(0), "À PORTÉE");
            Assert.AreEqual(prises, Compteur(1), "DÉJÀ PRISES");
            Assert.AreEqual(reculees, Compteur(2), "ONT RECULÉ");
        }

        private static List<Transform> CartesDessinees() =>
            Corps().GetComponentsInChildren<Transform>(true).Where(t => t.name.StartsWith("Carte_")).ToList();

        private static bool MessageVidePresent() => Corps().GetComponentsInChildren<Transform>(true).Any(t => t.name == "MessageVide");

        [UnityTest]
        public IEnumerator ScreenC6M6_LeDenominateurEstFeedSlotsServi()
        {
            HorizonScreenController ecran = Monter();
            ecran.RendrePourTest(FluxServi(7, CarteJson("c-1"), CarteJson("c-2")));
            yield return null;
            AssertCompteurs("02/7", "00", "00");
        }

        [UnityTest]
        public IEnumerator ScreenC6M6_SansFeedSlots_PasDeBarre_EtPasDeFauxZeroDePrises()
        {
            HorizonScreenController ecran = Monter();
            ecran.RendrePourTest(FluxServi(null, CarteJson("c-1"), CarteJson("c-2")));
            yield return null;
            AssertCompteurs("02", "—", "00");

            ecran.RendrePourTest(FluxServi(null, CarteJson("c-1"), CarteJson("c-2", "adopted")));
            yield return null;
            AssertCompteurs("01", "01", "00");   // une prise SERVIE se compte, avec ou sans `feed_slots`
        }

        [UnityTest]
        public IEnumerator ScreenC6M6_ListeVide_ZeroSurZero_EtLeMessageVide()
        {
            HorizonScreenController ecran = Monter();
            ecran.RendrePourTest(FluxServi(5));
            yield return null;
            AssertCompteurs("00/0", "00", "00");
            Assert.IsTrue(MessageVidePresent());
        }

        [UnityTest]
        public IEnumerator ScreenC6M6_QueDesPrises_EllesSeDessinent_EtRienNEstAPrendre()
        {
            HorizonScreenController ecran = Monter();
            ecran.RendrePourTest(FluxServi(5, CarteJson("c-1", "adopted"), CarteJson("c-2", "adopted")));
            yield return null;
            AssertCompteurs("00/5", "02", "00");
            Assert.AreEqual(2, CartesDessinees().Count, "les prises ne sont pas effacées");
            Assert.AreEqual(0, Corps().GetComponentsInChildren<Button>(true).Length);
            Assert.AreEqual("rien à l'horizon", Texte(GameObject.Find("HorizonRoot").transform, "Corps/Enseigne/SousTitre"));
            Assert.IsFalse(MessageVidePresent(), "pas de « vide » au-dessus des prises");
            Assert.AreEqual(TextAnchor.UpperCenter, Corps().Find("Liste/Cartes").GetComponent<VerticalLayoutGroup>().childAlignment, "pile en haut");
            Assert.AreEqual("", Texte(Corps(), "Panneau/SurTitre"));
            Assert.IsFalse(Corps().Find("Panneau/SurTitre").gameObject.activeSelf, "la fente du sur-titre est masquée");
            Assert.AreEqual("Les cartes viennent du monde, pas du menu", Texte(Corps(), "Panneau/Titre"));
            Assert.AreEqual(PhraseVide, Texte(Corps(), "Panneau/Texte"));
        }

        [UnityTest]
        public IEnumerator ScreenC6M6_Melange_LaPriseNEstPasAPortee_LeDenominateurSuit()
        {
            HorizonScreenController ecran = Monter();
            foreach (int emplacements in new[] { 3, 10 })
            {
                ecran.RendrePourTest(FluxServi(emplacements, CarteJson("c-1"), CarteJson("c-2", recule: true), CarteJson("c-3", "adopted")));
                yield return null;
                AssertCompteurs("01/" + emplacements, "01", "01");
                Assert.AreEqual(3, CartesDessinees().Count);
                Assert.IsNotNull(Corps().Find("Pied/Prendre"), "le pied est présent");
                Assert.AreEqual("ce qui s’ouvre, et à quel prix", Texte(GameObject.Find("HorizonRoot").transform, "Corps/Enseigne/SousTitre"));
            }
        }

        [UnityTest]
        public IEnumerator ScreenC6M6_FeedSlotsNeBorneJamaisLaListe()
        {
            HorizonScreenController ecran = Monter();
            ecran.RendrePourTest(FluxServi(3, CarteJson("p-1", "adopted"), CarteJson("p-2", "adopted"), CarteJson("p-3", "adopted"),
                                              CarteJson("p-4", "adopted"), CarteJson("c-1")));
            yield return null;
            Assert.AreEqual(5, CartesDessinees().Count);
        }

        [UnityTest]
        public IEnumerator ScreenC6M6_LaCartePriseSeuleEstAttenuee_EtGardeSonTitreFort()
        {
            HorizonScreenController ecran = Monter();
            ecran.RendrePourTest(Flux(Carte("p-1", statut: "adopted", abordable: false), Carte("c-1", abordable: false)));
            yield return null;
            Transform prise = CartesDessinees().First(t => t.name == "Carte_p-1");
            Transform vue = CartesDessinees().First(t => t.name == "Carte_c-1");

            Assert.IsNotNull(prise.GetComponent<CanvasGroup>(), "la carte prise est atténuée");
            Assert.AreEqual(HorizonScreenController.AlphaCartePrise, prise.GetComponent<CanvasGroup>().alpha, 0.001f);
            Assert.IsNull(vue.GetComponent<CanvasGroup>(), "l'effet ne s'étend pas à une carte non prise");

            Color fort = MafiaCleanCity.Theme.DesignTokens.Current.hudCreme;
            Assert.AreEqual(fort, prise.Find("Titre").GetComponent<TextMeshProUGUI>().color, "prise non abordable : le titre reste fort");
            Assert.AreNotEqual(fort, vue.Find("Titre").GetComponent<TextMeshProUGUI>().color, "témoin : non prise et non abordable, le titre est éteint");
        }
    }
}
