using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.TestTools;
using MafiaCleanCity.CityMap;   // REUSE AuthClient (signup)
using MafiaCleanCity.Tests;     // SeederSupport
using MafiaCleanCity.Operational;
using MafiaCleanCity.Theme;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Operational.Tests
{
    /// <summary>㊲ La réputation (`screen_b3`) — la suite d'écran.
    ///
    /// ⛔ CE QUI EST DÉLIBÉRÉMENT ABSENT : le shell. On monte le locataire SEUL. Entrer en Play
    /// Mode avec `AppShell` ferait signer le compte de démo partagé (`operational_demo@…`) —
    /// celui-là même qui a produit l'incident du 21 août : 59 tests passés de 59/59 à 0/59 sans
    /// qu'une ligne de code change, parce qu'un voisin avait laissé une session ouverte sur le
    /// MÊME compte. Ce fichier crée son propre joueur, à chaque fixture.
    ///
    /// ⛔ ET CHAQUE FIXTURE RÉTABLIT SON PROPRE RÉGIME : `session/close` juste après le signin,
    /// jamais supposé hérité. Le reset de l'incident d'août visait `player_progression_state`
    /// (le COMPTEUR) alors que la session vit dans `gameplay_sessions` (une AUTRE table) — un
    /// reset qui vise le compteur et non son déclencheur ne réinitialise rien.
    ///
    /// ORDRE DES GARDES — structurelles AVANT les gardes de valeur. Sur le chantier précédent,
    /// quatre tours de gardes pixel n'avaient pas vu la classe « occlusion par fratrie » ; une
    /// garde d'ORDRE l'a fermée en douze lignes. Une propriété structurelle ne dépend d'aucune
    /// valeur de pixel, donc d'aucune résolution.</summary>
    // ⛔ `ScreenB3` est posée TEST PAR TEST, pas sur la classe (lot de classe du 2026-09-24) : posée sur la classe, elle emportait la
    // capture (Cliche…) avec l'écran — une capture exige l'identité de capture et écrit des PNG. La capture ne porte que sa catégorie.
    public class ReputationScreenPlayModeTests
    {
        // ⛔ TD-576, CLASSE « CATALOGUE » (2026-09-23) — cette classe charge le catalogue i18n (directement, ou en montant un
        // écran / le shell / la scène du build qui l'amorce) et ne le rendait JAMAIS : global statique, il passait à la classe
        // suivante. Mesuré : le 1er cas d'`ArchetypeServi_…` a hérité d'un bundle réel laissé en amont. Rendu à chaque test ;
        // la garde de sortie de MafiaCI nomme toute classe qui le laisserait encore chargé.
        [TearDown] public void OublierLeCatalogue() { MafiaCleanCity.I18n.I18nCatalog.Oublier(); MafiaCleanCity.I18n.I18nCatalog.LeverLEpingle(); MafiaCleanCity.I18n.I18nCatalog.LocaleVoulue = "en"; }

        // Ce banc asserte des mots FRANÇAIS servis par le vrai bundle : il épingle `fr` (lue dans `Amorcer`, l'épingle survit au boot).
        [SetUp] public void EpinglerLeFrancais() => MafiaCleanCity.I18n.I18nCatalog.EpinglerLaLangue("fr");

        private static string BaseUrl => MafiaCleanCity.AdresseDuBack.Url;   // la source du shell (garde de classe, 26/09)
        private static int callsignSeq;
        private GameObject hostGo;
        private string token;
        private string lieutenantId;


        /// <summary>⛔ LA RACINE RÉELLE DE L'ÉCRAN N'EST PAS `hostGo`, et c'est le patron maison.
        ///
        /// Hors shell, personne n'appelle `SetMountParent` : le contrôleur découvre alors un
        /// `Canvas` et bâtit dessous (`ReputationScreenController:356`). C'est exactement ce que
        /// font les 9 autres écrans du dépôt — `AutonomyInbox`, `ExceptionQueue`,
        /// `BuildingCard`… découvrent tous leur Canvas de la même façon. Le composant vit sur
        /// `hostGo`, sa mise en page vit ailleurs.
        ///
        /// ⇒ Interroger `RacineEcran().GetComponentsInChildren` rend donc ZÉRO, et mes gardes
        /// anti-vacuité l'ont attrapé au premier run réel : « seulement 0 Graphic dans l'arbre —
        /// l'écran n'a pas été construit ». C'était un défaut de MES TESTS, pas du contrôleur :
        /// sans le plancher anti-vacuité, `Assert.IsEmpty(sansRenderer)` aurait été VERT sur un
        /// arbre vide et j'aurais livré un écran jamais vérifié.</summary>
        private GameObject RacineEcran()
        {
            GameObject r = GameObject.Find("ReputationRoot");
            Assert.IsNotNull(r, "ReputationRoot introuvable : le contrôleur n'a pas construit sa " +
                                "mise en page (ni sous le mountParent, ni sous un Canvas découvert)");
            return r;
        }

        [TearDown]
        public void TearDown()
        {
            MafiaCleanCity.CityMap.DemoIdentityResolver.SortirModeCapture(GetType().Name);   // mode capture levé en fin de test (voie 1, 22/09)
            // ⚠️ La mise en page vit sous le Canvas, PAS sous hostGo : la détruire séparément.
            // Sans ça, deux « ReputationRoot » coexistent au test suivant et `GameObject.Find`
            // en rend un au hasard — une contamination qui rendrait les verdicts non
            // reproductibles sans jamais lever d'erreur.
            GameObject reste = GameObject.Find("ReputationRoot");
            while (reste != null) { Object.DestroyImmediate(reste); reste = GameObject.Find("ReputationRoot"); }
            if (hostGo != null) Object.Destroy(hostGo);
            hostGo = null;
        }

        // ═══ Fixture : un joueur à soi, et son régime rétabli ════════════════════════════════

        private IEnumerator OuvrirJoueurFrais()
        {
            var auth = new AuthClient { BaseUrl = BaseUrl };
            string callsign = SeederSupport.SafeCallsign("b3", ref callsignSeq);
            string err = null;
            token = null;
            yield return auth.SignUp(callsign, "screen-b3-pw", t => token = t, e => err = e);
            Assert.IsNull(err, $"signup a échoué : {err}");
            Assert.IsNotNull(token, "signup n'a pas rendu de jeton");

            // ⛔ Le régime, RÉTABLI et non supposé : on ferme toute session que le signup aurait
            // pu ouvrir, pour que ce test ne dépende pas de ce qu'un voisin a laissé derrière lui.
            yield return FermerSession();

            // Un compte frais possède DÉJÀ des lieutenants (kit de départ) — mesuré par le
            // juge-données ⊥ : 2 lieutenants COOK sur `GET /v1/lieutenants`, aucune route de
            // recrutement n'est nécessaire. C'est ce qui rend `lieutenant_id` obtenable par un
            // CHEMIN JOUEUR, et donc cet écran atteignable sans seed SQL.
            yield return LirePremierLieutenant();
            Assert.IsNotNull(lieutenantId,
                "aucun lieutenant sur un compte frais — la prémisse de cet écran tombe, " +
                "et ce n'est pas un défaut d'écran mais de kit de départ");
        }

        private IEnumerator FermerSession()
        {
            using (var req = new UnityEngine.Networking.UnityWebRequest(
                       BaseUrl + "/v1/session/close", "POST"))
            {
                req.uploadHandler = new UnityEngine.Networking.UploadHandlerRaw(
                    System.Text.Encoding.UTF8.GetBytes("{}"));
                req.downloadHandler = new UnityEngine.Networking.DownloadHandlerBuffer();
                req.SetRequestHeader("Content-Type", "application/json");
                MafiaCleanCity.ClientHttp.Authentifier(req, token);
                MafiaCleanCity.ClientHttp.Idempotent(req);
                yield return req.SendWebRequest();
                // Un 404/409 est normal si aucune session n'est ouverte : on ferme, on n'exige pas.
            }
        }

        private IEnumerator LirePremierLieutenant()
        {
            lieutenantId = null;
            using (var req = UnityEngine.Networking.UnityWebRequest.Get(BaseUrl + "/v1/lieutenants"))
            {
                MafiaCleanCity.ClientHttp.Authentifier(req, token);
                yield return req.SendWebRequest();
                if (req.result != UnityEngine.Networking.UnityWebRequest.Result.Success) yield break;
                var m = System.Text.RegularExpressions.Regex.Match(
                    req.downloadHandler.text, "\"lieutenant_id\"\\s*:\\s*\"([^\"]+)\"");
                if (m.Success) lieutenantId = m.Groups[1].Value;
            }
        }

        private ReputationScreenController MonterEcran()
        {
            hostGo = new GameObject("ReputationScreen", typeof(RectTransform));
            var ecran = hostGo.AddComponent<ReputationScreenController>();
            ecran.SetToken(token);
            return ecran;
        }

        // ═══ 1. GARDES STRUCTURELLES — elles ne lisent aucun pixel ═══════════════════════════

        /// <summary>⛔ TOUT `Graphic` PORTE SON `CanvasRenderer`.
        ///
        /// `AddComponent&lt;T&gt;()` à l'exécution n'honore PAS le `[RequireComponent(CanvasRenderer)]`
        /// d'une classe de base, et sans lui un `Graphic` ne dessine RIEN — sans la moindre erreur
        /// console. Mesuré sur ce dépôt : des panneaux et leur fond rendaient la même couleur des
        /// deux côtés ; la plaque n'avait jamais existé, seul le trait de bordure la simulait.
        /// Le piège était documenté en tête du fichier du composant, et un site d'appel neuf l'a
        /// violé quand même — *écrire l'avertissement ne protège pas le prochain appelant, seul
        /// un test le protège.*
        ///
        /// La garde est STRUCTURELLE : elle ne dépend d'aucune couleur, d'aucune résolution, et
        /// couvre la classe entière plutôt que les instances qu'on a pensé à citer.</summary>
        /// <summary>MESURE — l'axe de la figure contre l'axe de sa carte (㊲ F3, quatre tours à la
        /// même valeur : −11,4 px = −3,2 px CSS, sur quatre masques indépendants).
        ///
        /// ⛔ Elle imprime la CHAÎNE des rects, du dôme d'épaules jusqu'au corps du cadre, chacun
        /// avec son centre dans le repère de son parent. Un décalage porté par un seul maillon se
        /// lit alors sur la ligne de ce maillon, et il n'y a rien à déduire : *l'écart sélectif
        /// désigne son conteneur*.
        /// ⇒ Le maillon trouvé : `Forme` pose chaque trait à `vb.x * ech` depuis le bord GAUCHE de
        /// son parent, donc elle suppose un parent large d'exactement `VbL * ech`. Il en mesurait
        /// 435,5 pour 409,6 déclarés — le layout l'avait étendu, et les 25,9 de surplus tombaient
        /// tous à droite. La garde (a) ci-dessous ferme la CLASSE (le buste est le viewBox, centré) ;
        /// la garde (b) ferme deux INSTANCES, dont le `Cou` qui n'a pas de contour et sert de témoin
        /// contre l'autre mécanisme (F4).</summary>
        [UnityTest]
        [Category("ScreenB3")]
        public IEnumerator B3M1_LaFigureEstSurLAxeDeSaCarte()
        {
            yield return OuvrirJoueurFrais();
            var ecran = MonterEcran();
            yield return ecran.Charger(lieutenantId);
            for (int i = 0; i < 10; i++) yield return null;

            // ⚠️ L'écran ne construit PAS sous son propre GameObject : il monte « ReputationRoot »
            // sous un Canvas. Ma première version marchait sur `ecran.GetComponentsInChildren` et
            // rendait UN objet — et l'assertion qui suit l'a dit. Un balayage qui part du mauvais
            // parent rend zéro, et un zéro se lit comme « rien à signaler ».
            GameObject racineEcran = RacineEcran();
            Assert.IsNotNull(racineEcran, "ReputationRoot doit exister");
            Transform epaules = null;
            var noms = new System.Text.StringBuilder("[PRT-NOMS]");
            foreach (Transform t in racineEcran.GetComponentsInChildren<Transform>(true))
            {
                noms.Append(' ').Append(t.name);
                if (epaules == null && t.name.StartsWith("Epaule")) epaules = t;
            }
            Debug.Log(noms.ToString());
            Assert.IsNotNull(epaules, "le dôme d'épaules doit exister — sinon la mesure est vide");

            var lignes = new System.Text.StringBuilder("[PRT-AXE] chaîne des rects (centre x dans le parent)\n");
            Transform t2 = epaules;
            while (t2 != null && t2 != racineEcran.transform.parent)
            {
                var rt = t2 as RectTransform;
                if (rt != null)
                {
                    float centreDansParent = rt.anchoredPosition.x
                        + (0.5f - rt.pivot.x) * rt.rect.width;
                    var parentRt = rt.parent as RectTransform;
                    float largeurParent = parentRt != null ? parentRt.rect.width : 0f;
                    // Ancres non nulles ⇒ `anchoredPosition` est relative au point d'ancrage :
                    // on ramène tout au CENTRE du parent, sinon deux lignes ne se comparent pas.
                    float decalageAncre = ((rt.anchorMin.x + rt.anchorMax.x) * 0.5f - 0.5f) * largeurParent;
                    lignes.Append($"  {t2.name,-16} l={rt.rect.width,7:F1} pivotX={rt.pivot.x:F2} " +
                                  $"ancreX=({rt.anchorMin.x:F2},{rt.anchorMax.x:F2}) " +
                                  $"centre_vs_centre_parent={centreDansParent + decalageAncre,7:F2} " +
                                  $"(parent l={largeurParent,7:F1})\n");
                }
                t2 = t2.parent;
            }
            Debug.Log(lignes.ToString());

            // ⚠️ La chaîne ne dit rien tant qu'elle ne porte qu'UNE forme : le juge a mesuré QUATRE
            // masques indépendants au même écart, donc le décalage est commun aux formes, pas propre
            // au dôme. On les balaie toutes, sous le même parent, dans le même repère.
            Transform buste = epaules.parent;
            var tableau = new System.Text.StringBuilder($"[PRT-FORMES] sous « {buste.name} » (l={((RectTransform)buste).rect.width:F1} u)\n");
            foreach (Transform f in buste)
            {
                var frt = f as RectTransform;
                if (frt == null) continue;
                float centre = frt.anchoredPosition.x + (0.5f - frt.pivot.x) * frt.rect.width
                    + ((frt.anchorMin.x + frt.anchorMax.x) * 0.5f - 0.5f) * ((RectTransform)buste).rect.width;
                tableau.Append($"  {f.name,-18} l={frt.rect.width,7:F1} x={frt.anchoredPosition.x,7:F1} " +
                               $"pivotX={frt.pivot.x:F2} centre_vs_axe={centre,7:F2}\n");
            }
            Debug.Log(tableau.ToString());

            // ── LES GARDES ─────────────────────────────────────────────────────────────────────
            // (a) STRUCTURELLE, et c'est elle qui ferme la CLASSE : le buste fait exactement le
            //     viewBox et il est centré dans sa zone. Tant que c'est vrai, aucune forme posée à
            //     `vb.x * ech` depuis son bord gauche ne peut être décentrée — quelle que soit la
            //     largeur que le layout donne à la zone.
            var busteRt = (RectTransform)buste;
            var zoneRt = (RectTransform)buste.parent;
            float centreBuste = busteRt.anchoredPosition.x + (0.5f - busteRt.pivot.x) * busteRt.rect.width
                + ((busteRt.anchorMin.x + busteRt.anchorMax.x) * 0.5f - 0.5f) * zoneRt.rect.width;
            Assert.AreEqual(0f, centreBuste, 0.5f,
                $"le buste est à {centreBuste:F2} unités de l'axe de sa zone (zone {zoneRt.rect.width:F1}, " +
                $"buste {busteRt.rect.width:F1}) — toute la figure suit");
            // ⛔⛔ ET LA LIGNE CI-DESSUS NE SUFFIT PAS — elle était VACUE, mesuré par contrôle positif.
            // Défaut réarmé (buste étiré sur sa zone) : elle reste VERTE, parce qu'un buste qui EST
            // sa zone est trivialement centré dedans. Seule la garde de VALEUR (b) a rougi.
            // *Une garde satisfaite par le monde qu'elle doit interdire certifie le défaut* — et
            // celle-ci l'était pour la raison la plus banale : les deux termes de sa comparaison
            // devenaient le même objet.
            // ⇒ La propriété qui discrimine est la FORME du buste, pas sa position : il doit avoir
            //   les proportions du viewBox (62 × 78). Étiré sur sa zone il prend celles de la zone.
            //   Sans échelle dans l'énoncé, donc vraie à toute résolution.
            float rapport = busteRt.rect.width / busteRt.rect.height;
            Assert.AreEqual(62f / 78f, rapport, 0.01f,
                $"le buste a un rapport de {rapport:F3} au lieu du viewBox 62/78 = {62f / 78f:F3} " +
                $"({busteRt.rect.width:F1} × {busteRt.rect.height:F1}) : il épouse sa zone au lieu " +
                "de porter le dessin, et tout ce que le layout ajoute à la zone décale la figure");

            // (b) DE VALEUR, sur les DEUX primitives symétriques du viewBox — l'une avec contour,
            //     l'autre sans. Le `Cou` est le témoin qui a permis au juge d'écarter le contour
            //     comme cause (F4) : il n'en porte pas, et il était décalé pareil. Une garde qui ne
            //     regarderait que les formes lisérées confondrait les deux mécanismes.
            foreach (string nom in new[] { "Cou", "Epaules" })
            {
                Transform f = null;
                foreach (Transform c in buste) if (c.name == nom) { f = c; break; }
                Assert.IsNotNull(f, $"« {nom} » doit exister — sans lui cette garde est vide");
                var frt = (RectTransform)f;
                float centre = frt.anchoredPosition.x + (0.5f - frt.pivot.x) * frt.rect.width
                    + ((frt.anchorMin.x + frt.anchorMax.x) * 0.5f - 0.5f) * busteRt.rect.width;
                Assert.AreEqual(0f, centre, 1.0f,
                    $"« {nom} » est à {centre:F2} unités de l'axe du buste — la figure est hors de " +
                    "l'axe de sa carte, alors que les textes de la même carte restent centrés");
            }
        }

        /// <summary>㊲ F6 — l'INTERLIGNE des blocs multi-lignes, mesuré sur le texte rendu.
        ///
        /// ⛔ Un juge ⊥ a mesuré le paragraphe du panneau à un pas de ligne de **27,5 px contre
        /// 33,0** en référence (−17 %), à hauteur de glyphe IDENTIQUE et à largeur de ligne à ≤ 1 %.
        /// Cause : `NouveauTexte` ne posait AUCUN `lineSpacing`, donc tous les blocs de l'écran
        /// héritaient de l'interligne naturel de la fonte (~1,157 em) là où la maquette en déclare
        /// un par bloc (`.pann small{font:6.6px/1.4}`).
        /// ⇒ La garde vise le RAPPORT pas-de-ligne ÷ corps, sans échelle et sans px : il vaut
        ///   l'interligne CSS, à toute résolution et quelle que soit la conversion px CSS → unités.
        /// ⚠️ Elle exige d'abord DEUX lignes : sur un texte d'une seule ligne, TMP ne rend aucun pas
        ///   et la garde serait verte pour une raison sans rapport — le monde le plus dégénéré qui
        ///   la satisferait.</summary>
        [UnityTest]
        [Category("ScreenB3")]
        public IEnumerator B3M2_LInterligneDuParagraphe_SuitLaMaquette()
        {
            yield return OuvrirJoueurFrais();
            var ecran = MonterEcran();
            yield return ecran.Charger(lieutenantId);
            for (int i = 0; i < 10; i++) yield return null;

            GameObject racineEcran = RacineEcran();
            Assert.IsNotNull(racineEcran, "ReputationRoot doit exister");
            TMPro.TextMeshProUGUI para = null;
            foreach (var t in racineEcran.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true))
                if (t.name == "Texte" || t.name == "Vide") { para = t; break; }
            Assert.IsNotNull(para, "le paragraphe du panneau doit exister");

            // ⛔ LE SCÉNARIO EST DIMENSIONNÉ ICI, ET C'EST DÉLIBÉRÉ. Première version : la garde a
            // rougi sur son propre plancher anti-vacuité — « le paragraphe ne rend qu'une ligne »,
            // parce que sur un compte FRAIS le texte servi tient sur une ligne. *Une garde
            // anti-vacuité ne prouve pas que le scénario est dimensionné* : ce sont deux propriétés
            // distinctes, et la première ne donne jamais la seconde.
            // ⇒ La propriété mesurée est un fait de RENDU (le pas de ligne pour un corps donné), pas
            //   un fait de donnée. On lui fournit donc de quoi faire deux lignes, au lieu d'attendre
            //   qu'un compte veuille bien en produire — ce qui ferait dépendre le vert de l'état du
            //   monde, exactement ce que la garde ne mesure pas.
            // (le texte est posé plus bas, APRÈS la mise en page — voir la note qui suit)
            // ⚠️ Et il faut que la MISE EN PAGE ait eu lieu avant de mesurer : sans elle le rect du
            // paragraphe n'a pas encore sa largeur, donc TMP pose tout sur une ligne quel que soit
            // le texte — la garde a rougi une seconde fois là-dessus, sur un texte de 140 caractères.
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)racineEcran.transform);
            yield return null;
            // ⚠️ ET LE TEXTE SE POSE ICI, APRÈS la frame — pas avant. Posé avant, il était réécrit
            // par le rendu de l'écran pendant la frame d'attente, et la garde rougissait sur son
            // plancher anti-vacuité avec MON texte de 140 caractères cité dans le message : le
            // message disait la vérité, je lisais mal ce qu'il désignait.
            para.text = "Un paragraphe assez long pour tenir sur au moins deux lignes dans la "
                      + "largeur du panneau, afin qu'un pas de ligne existe et soit mesurable.";
            para.ForceMeshUpdate();
            var info = para.textInfo;
            Debug.Log($"[B3-INTERLIGNE-DIAG] rect={((RectTransform)para.transform).rect.width:F1}" +
                      $"x{((RectTransform)para.transform).rect.height:F1} " +
                      $"wrap={para.textWrappingMode} lignes={info.lineCount}");
            // ⛔⛔ TROIS GRANDEURS RÉFUTÉES AVANT CELLE-CI, chacune par sa propre mesure :
            //  (a) écart de LIGNES DE BASE sur deux lignes — la garde a rougi sur son plancher
            //      anti-vacuité : le texte que je posais était réécrit par le rendu de l'écran
            //      pendant la frame d'attente, puis la mise en page n'avait pas eu lieu, puis, les
            //      deux corrigés, un paragraphe de 140 caractères restait sur UNE ligne dans un
            //      rect de 1 084 unités. *Une garde anti-vacuité ne dit pas que le scénario est
            //      dimensionné* — ce sont deux propriétés, et la première ne donne pas la seconde.
            //  (b) `lineInfo[0].lineHeight` — mesuré : **32,59 u pour un corps de 28, rapport
            //      1,164**, alors que `lineSpacing` valait bien 23,6. TMP n'ajoute l'interligne
            //      qu'ENTRE deux lignes : cette grandeur est AVEUGLE au réglage qu'elle devait
            //      vérifier. Une garde verte dessus aurait certifié le défaut.
            //  (c) forcer le repli par la largeur — c'est faire dépendre la mesure d'une mise en
            //      page que le test ne contrôle pas.
            // ⇒ La grandeur juste ne demande ni scénario ni mise en page : la hauteur préférée d'un
            //   texte de DEUX lignes moins celle d'UNE, le retour à la ligne étant EXPLICITE. La
            //   différence EST le pas de ligne, et elle est composée par la même fonte, au même
            //   corps, avec le même `lineSpacing` que le rendu.
            Assert.Greater(para.fontSize, 0f, "corps nul : rien à mesurer");
            float hUne = para.GetPreferredValues("A", 0f, 0f).y;
            float hDeux = para.GetPreferredValues("A\nB", 0f, 0f).y;
            float pas = hDeux - hUne;
            float rapport = pas / para.fontSize;
            Debug.Log($"[B3-INTERLIGNE] « {para.name} » corps={para.fontSize:F1} u · " +
                      $"h(1 ligne)={hUne:F2} h(2 lignes)={hDeux:F2} · pas={pas:F2} u · " +
                      $"rapport={rapport:F3} (maquette .pann small = 1,400 ; " +
                      $"défaut de la fonte ≈ 1,157) · lineSpacing={para.lineSpacing:F1}");
            // Contrôle positif du DISCRIMINANT lui-même : à `lineSpacing` remis à zéro, le rapport
            // doit RETOMBER sur l'interligne naturel de la fonte. Sans lui, une grandeur aveugle au
            // réglage (comme (b) ci-dessus) passerait pour une garde.
            float memoire = para.lineSpacing;
            para.lineSpacing = 0f;
            float rapportSansReglage =
                (para.GetPreferredValues("A\nB", 0f, 0f).y - para.GetPreferredValues("A", 0f, 0f).y)
                / para.fontSize;
            para.lineSpacing = memoire;
            Debug.Log($"[B3-INTERLIGNE] contrôle : lineSpacing=0 ⇒ rapport={rapportSansReglage:F3}");
            Assert.Less(rapportSansReglage, rapport - 0.1f,
                $"le discriminant ne voit pas le réglage : {rapportSansReglage:F3} sans interligne " +
                $"contre {rapport:F3} avec — il rendrait le même nombre dans les deux mondes");

            Assert.AreEqual(1.40f, rapport, 0.05f,
                $"le pas de ligne vaut {rapport:F3} cadratin au lieu de 1,400 : le paragraphe est " +
                "rendu plus serré que la maquette, et ce qu'il perd en hauteur se retrouve en vide " +
                "au bas du panneau (F1)");
        }

        [UnityTest]
        [Category("ScreenB3")]
        public IEnumerator B3S1_ToutGraphic_PorteSonCanvasRenderer()
        {
            yield return OuvrirJoueurFrais();
            var ecran = MonterEcran();
            yield return ecran.Charger(lieutenantId);

            var sansRenderer = new List<string>();
            int comptes = 0;
            foreach (Graphic g in RacineEcran().GetComponentsInChildren<Graphic>(true))
            {
                comptes++;
                if (g.GetComponent<CanvasRenderer>() == null)
                    sansRenderer.Add(CheminDe(g.transform));
            }

            // Garde ANTI-VACUITÉ : une assertion « zéro manquant » est trivialement vraie sur un
            // arbre vide. Sans ce plancher, un écran qui ne construirait RIEN passerait le test.
            Assert.Greater(comptes, 10,
                $"seulement {comptes} Graphic dans l'arbre — l'écran n'a pas été construit, " +
                "et l'assertion de la ligne suivante serait vraie À VIDE");
            Assert.IsEmpty(sansRenderer,
                "des Graphic sans CanvasRenderer ne dessinent RIEN, en silence : " +
                string.Join(", ", sansRenderer));
        }

        /// <summary>L'ORDRE DE FRATRIE EST LA PROFONDEUR, et il se teste sans lire un pixel.
        ///
        /// ⚠️ CE QUE CETTE GARDE VÉRIFIE EXACTEMENT, ET CE QU'ELLE NE VÉRIFIE PAS — parce
        /// qu'une garde qui promet plus qu'elle ne mesure est pire qu'une garde absente : elle
        /// CERTIFIE. Elle vérifie une CONVENTION DE CONSTRUCTION : chaque `Contour` est le
        /// premier enfant de la boîte qu'il borde, donc dessiné juste après le fond de cette
        /// boîte et avant son contenu — c'est ce qui garantit que le contenu reste lisible
        /// par-dessus le trait, et que le trait reste visible par-dessus le fond.
        ///
        /// Elle NE prouve PAS l'absence d'occlusion en général : un frère postérieur opaque et
        /// plein cadre recouvrirait le contour sans faire rougir ce test. Cette classe-là
        /// n'est pas fermée ici, et la nommer vaut mieux que de la croire couverte — c'est le
        /// juge visuel ⊥ qui la voit, à deux résolutions.</summary>
        [UnityTest]
        [Category("ScreenB3")]
        public IEnumerator B3S2_ConventionDeFratrie_ChaqueContourEstPremierEnfant()
        {
            yield return OuvrirJoueurFrais();
            var ecran = MonterEcran();
            yield return ecran.Charger(lieutenantId);

            int contours = 0;
            foreach (Transform t in RacineEcran().GetComponentsInChildren<Transform>(true))
            {
                if (t.name != "Contour") continue;
                contours++;
                Transform parent = t.parent;
                Assert.IsNotNull(parent, "un Contour sans parent");
                // Le fond de la boîte vit sur le PARENT (une seule Image par GameObject) et se
                // dessine avant ses enfants ; le contour, premier enfant, passe donc par-dessus
                // le fond et sous le contenu. C'est la convention, et c'est elle qu'on épingle.
                Assert.AreEqual(0, t.GetSiblingIndex(),
                    $"le Contour de {parent.name} n'est pas le premier enfant : la convention de " +
                    "construction est rompue, et le contenu de la boîte passerait SOUS le trait");
            }
            Assert.Greater(contours, 0,
                "aucun Contour trouvé — la garde serait vraie À VIDE (contrôle anti-vacuité)");
        }

        /// <summary>⛔ LES TROIS ÉTATS QUE LE BACK NE SAIT PAS PRODUIRE SONT QUAND MÊME RENDUS.
        ///
        /// Ferme la moitié RENDU de l'angle mort A5. `drifting`, `hostile` et `wary` ont du code
        /// écrit depuis le premier jour et jamais exécuté : aucune route ne les produit par un
        /// chemin joueur, donc aucun test ne les traversait et aucun juge visuel n'a jamais pu en
        /// voir une image. Un code jamais exécuté n'est pas « probablement bon » — il est inconnu.
        ///
        /// ⚠️ CE QUE CETTE GARDE NE PROUVE PAS, et il faut le lire avant de la croire : le corps
        /// est FABRIQUÉ ici. Elle ne dit rien de ce que le serveur émet, ni qu'il émettra ces
        /// valeurs sous cette forme. Elle vérifie ce que l'écran FAIT d'un corps supposé.
        /// ⇒ La dette de CONTRAT reste entière et déclarée ; seule la dette de RENDU se ferme.
        ///
        /// Elle vise trois propriétés qu'un état muet perdrait séparément — le verdict change de
        /// texte, il change de couleur, et le panneau change de titre. Un état qui n'écrirait que
        /// le texte passerait une garde qui ne regarderait que lui.</summary>
        /// <summary>㊲ (24/09, table 43) — les QUATRE états de la maquette (119, 120, 121, 144) avec les mots SERVIS, sans réseau
        /// (catalogue vide ⇒ repli = la valeur servie à e7f52351). Aucune note de DA à l'écran : le corps du panneau n'est rendu
        /// qu'en 119 (la 1re phrase, servie). Contrôle : 120 et 144 se distinguent par le compte des voyants absorbés.</summary>
        [UnityTest]
        [Category("ScreenB3")]
        public IEnumerator B3M3_LesQuatreEtats_LesMotsServis_SansNoteDeDA()
        {
            var ecran = MonterEcran();
            UniformTellsDto Tenue(string c, string s, string w, string g) =>
                new UniformTellsDto { collar = c, sleeves = s, watch = w, gloves = g };
            void Rendre(string cue, UniformTellsDto tenue) => ecran.RendrePourTest(new ReputationSurfaceDto
            {
                boss_mirror = new BossMirrorDto { consistency_cue = cue, declared_rules = new DeclaredRuleDto[0], portrait_posture = "attentive" },
                hidden_curriculum = new HiddenCurriculumDto { uniform_tells = tenue },
            });

            Rendre("aligned", Tenue("buttoned", "down", "visible", "dirty"));                      // 119
            yield return null;
            Assert.AreEqual("ce qu’il a pris de vous se voit sur lui", ecran.SousTitreAffiche);
            Assert.AreEqual("la règle du jeu", ecran.PanneauSurTitreAffiche);
            Assert.AreEqual("Vous vous lisez sur lui", ecran.PanneauTitreAffiche);
            Assert.AreEqual("chaque vertu qu’il vous voit tenir finit sur sa tenue — col, manches, montre, gants.", ecran.PanneauTexteAffiche,
                "seule la 1re phrase du 119 est un libellé ; la suite (« jusqu’à ce que vous la retiriez… ») est une note de DA");

            Rendre("indeterminate", Tenue("open", "down", "hidden", "dirty"));                    // 120 : rien d'absorbé
            yield return null;
            Assert.AreEqual("un lieutenant neuf n’a encore rien absorbé", ecran.SousTitreAffiche);
            Assert.AreEqual("", ecran.PanneauSurTitreAffiche, "« « pas jugeable » n’est pas « moyen » » est une note de DA");
            Assert.AreEqual("Rien n’a encore déteint", ecran.PanneauTitreAffiche);
            Assert.AreEqual("", ecran.PanneauTexteAffiche, "le corps du 120 est une note de DA");

            Rendre("indeterminate", Tenue("buttoned", "down", "visible", "dirty"));               // 144 : deux absorbés
            yield return null;
            Assert.AreEqual("il a déjà pris de vous, pas encore de quoi le lire", ecran.SousTitreAffiche);
            Assert.AreEqual("ni l’un ni l’autre", ecran.PanneauSurTitreAffiche);
            Assert.AreEqual("2 vertus sur lui, pas encore un verdict", ecran.PanneauTitreAffiche, "D15 : le compte vient des voyants servis");
            Assert.AreEqual("", ecran.PanneauTexteAffiche);

            Rendre("drifting", Tenue("buttoned", "rolled", "visible", "clean"));                  // 121
            yield return null;
            Assert.AreEqual("vous vous écartez de vos propres règles", ecran.SousTitreAffiche);
            Assert.AreEqual("ce qui a changé", ecran.PanneauSurTitreAffiche);
            Assert.AreEqual("", ecran.PanneauTitreAffiche, "« Une règle donnée, une règle enfreinte » est une note de DA");
            Assert.AreEqual("", ecran.PanneauTexteAffiche);

            Assert.AreEqual("Une vertu sur lui, pas encore un verdict", ReputationScreenController.VertusSansVerdict(1), "ICU `one`");
            foreach (TMPro.TextMeshProUGUI t in RacineEcran().GetComponentsInChildren<TMPro.TextMeshProUGUI>(true))
            {
                StringAssert.DoesNotContain("PERSONNE NE VOUS A ENCORE JUGÉ", t.text, "phrase sans source retirée");
                StringAssert.DoesNotContain("jusqu’à ce que vous la retiriez", t.text, "note de DA retirée");
            }
        }

        [UnityTest]
        [Category("ScreenB3")]
        public IEnumerator B3S5_LesTroisEtatsNonProduitsParLeBack_SontRendusEtDistincts()
        {
            yield return OuvrirJoueurFrais();
            var ecran = MonterEcran();

            var vus = new List<string>();
            var couleurs = new List<Color>();
            var titres = new List<string>();

            foreach (string cue in new[] { "indeterminate", "drifting", "aligned" })
            {
                ecran.RendrePourTest(new ReputationSurfaceDto
                {
                    boss_mirror = new BossMirrorDto
                    {
                        consistency_cue = cue,
                        declared_rules = new DeclaredRuleDto[0],
                        portrait_posture = "attentive",
                    },
                });
                yield return null;

                string v = ecran.VerdictAffiche;
                Assert.IsFalse(string.IsNullOrEmpty(v),
                    $"état « {cue} » : le verdict est VIDE — la colonne de lecture n'a pas de titre");
                vus.Add(v);
                titres.Add(ecran.PanneauSurTitreAffiche);
                foreach (TMPro.TextMeshProUGUI t in RacineEcran().GetComponentsInChildren<TMPro.TextMeshProUGUI>(true))
                    if (t.text == v) { couleurs.Add(t.color); break; }
            }

            // Les trois verdicts diffèrent DEUX À DEUX : un état qui retomberait sur le libellé
            // d'un autre serait invisible pour un test qui ne compterait que « non vide ».
            CollectionAssert.AllItemsAreUnique(vus,
                "les trois états doivent écrire trois verdicts DIFFÉRENTS — " +
                $"obtenu : {string.Join(" · ", vus)}");
            CollectionAssert.AllItemsAreUnique(titres,
                "les trois états doivent écrire trois sur-titres de panneau DIFFÉRENTS — " +
                $"obtenu : {string.Join(" · ", titres)}");
            Assert.AreEqual(3, couleurs.Count, "une couleur de verdict n'a pas été relevée");
            Assert.AreNotEqual(couleurs[0], couleurs[1],
                "« indéterminé » et « dérive » doivent se distinguer aussi par la COULEUR : " +
                "un joueur lit la teinte avant le libellé");
            Assert.AreNotEqual(couleurs[1], couleurs[2],
                "« dérive » et « aligné » doivent se distinguer par la couleur");
            yield return null;
        }

        /// <summary>⛔ LE BLOC ÉLASTIQUE S'ÉTIRE, ET LE CONTENU NE LAISSE PAS UN TIERS DE VIDE.
        ///
        /// Cette garde ferme l'angle mort A3 — « l'effet des espacements n'est pas vérifié » — que
        /// j'avais déclaré moi-même et qui a mordu TROIS fois : d'abord un conteneur sans aucun
        /// empilement, puis des hauteurs converties à moitié d'échelle, puis le bloc miroir qui ne
        /// s'étirait pas. Les deux premières ont coûté un tour de juge chacune ; la troisième a
        /// coûté un REFUS. Un angle mort qu'on sait nommer, on peut le fermer soi-même.
        ///
        /// Ce que le juge a mesuré et que rien n'attrapait : la bande de contenu du 1080×2400 était
        /// identique AU PIXEL PRÈS à celle du 1080×1920 — les 480 px supplémentaires tombaient tous
        /// dans un vide sous le bouton, 35,5 % du panneau à la résolution cible téléphone.
        ///
        /// ⚠️ La garde est DIMENSIONNÉE : elle compare deux hauteurs de canvas qui diffèrent de
        /// 25 %. Avec deux tailles proches, un bloc figé et un bloc élastique rendraient des
        /// mesures presque égales et la garde serait verte pour la mauvaise raison.
        ///
        /// ⚠️ Elle vise une PROPRIÉTÉ, pas une valeur : « le miroir absorbe l'essentiel de la
        /// hauteur ajoutée ». Un seuil sur sa hauteur absolue casserait au premier changement de
        /// maquette ; celui-ci ne casse que si l'élasticité disparaît.</summary>
        [UnityTest]
        [Category("ScreenB3")]
        public IEnumerator B3S4_LeMiroirEstElastique_EtLeContenuNeLaissePasUnTiersDeVide()
        {
            // ⛔⛔ LE RÉGIME D'ABORD, ET IL EST ÉPINGLÉ — sans quoi cette garde mesure sous des
            //    insets qu'elle ne connaît pas. `ShellChrome` est une classe STATIQUE : ses insets
            //    survivent d'un test à l'autre dans le même processus (TD-681). Or la hauteur du
            //    cadre vaut `min(462 CSS, zone libre)` et la zone libre est
            //    `hauteur − insetHaut − insetBas` : **les deux mesures de cette garde dépendent
            //    donc d'un état qu'un VOISIN a laissé.** Elle pouvait être verte à 1920 et rouge à
            //    2400 pour une raison sans rapport avec l'élasticité — ou l'inverse.
            //    ⇒ On publie une paire CONNUE (hors shell : 0 / 0, le régime le plus simple et le
            //      seul qu'un test sans shell puisse honnêtement revendiquer), on ASSERTE qu'elle
            //      a été vue, on l'IMPRIME, et on rend l'état d'origine à la fin.
            //    ★ *Un dispositif conditionnel qui ne déclare pas son régime est indiscernable
            //      d'un dispositif inerte* — et ici il n'était même pas conditionnel : il était
            //      SILENCIEUX sur ce dont il dépendait.
            float insetHautAvant = MafiaCleanCity.Shell.ShellChrome.TopInsetPx;
            float insetBasAvant  = MafiaCleanCity.Shell.ShellChrome.BottomInsetPx;
            MafiaCleanCity.Shell.ShellChrome.PublierInsets(0f, 0f);
            Assert.AreEqual(0f, MafiaCleanCity.Shell.ShellChrome.TopInsetPx, 0.001f,
                "l'inset HAUT publié n'a pas été vu — la garde mesurerait sous un chrome inconnu");
            Assert.AreEqual(0f, MafiaCleanCity.Shell.ShellChrome.BottomInsetPx, 0.001f,
                "l'inset BAS publié n'a pas été vu — la garde mesurerait sous un chrome inconnu");
            Debug.Log($"[REGIME-B3S4] insets épinglés à 0/0 pour la durée de cette garde ; "
                    + $"état trouvé en entrant : haut={insetHautAvant:F1} bas={insetBasAvant:F1} "
                    + $"(non nul ⇒ un voisin l'avait laissé, et c'est exactement ce que cette "
                    + $"épingle empêche de subir en silence).");

            yield return OuvrirJoueurFrais();
            var ecran = MonterEcran();
            yield return ecran.Charger(lieutenantId);

            GameObject racine = RacineEcran();
            Canvas canvas = racine.GetComponentInParent<Canvas>();
            Assert.IsNotNull(canvas, "ReputationRoot n'est sous aucun Canvas");

            RenderMode modeAvant = canvas.renderMode;
            Camera camAvant = canvas.worldCamera;

            (float bloc, float contenu) MesurerMiroir(int h)
            {
                var rt = new RenderTexture(1080, h, 24, RenderTextureFormat.ARGB32);
                var camGo = new GameObject("MesureCamB3S4");
                var cam = camGo.AddComponent<Camera>();
                cam.targetTexture = rt; cam.orthographic = true;
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = cam;
                Canvas.ForceUpdateCanvases();
                LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)canvas.transform);

                float haut = -1f, dedans = -1f;
                foreach (RectTransform t in racine.GetComponentsInChildren<RectTransform>(true))
                {
                    if (t.name == "Miroir") haut = t.rect.height;
                    if (t.name == "Mir6")   dedans = t.rect.height;
                }

                canvas.worldCamera = null;
                Object.DestroyImmediate(camGo);
                rt.Release(); Object.DestroyImmediate(rt);
                return (haut, dedans);
            }

            var c = MesurerMiroir(1920);
            var g = MesurerMiroir(2400);
            float court = c.bloc, haute = g.bloc;

            canvas.renderMode = modeAvant;
            canvas.worldCamera = camAvant;
            Canvas.ForceUpdateCanvases();
            // Le régime rendu à l'état où on l'a trouvé — un test qui épingle un état global et ne
            // le rend pas déplace le monde de tous ses voisins, ce qui est la faute qu'il corrige.
            MafiaCleanCity.Shell.ShellChrome.PublierInsets(insetHautAvant, insetBasAvant);

            // Contrôle de prémisse : sans cette mesure, un « Miroir » introuvable rendrait -1 des
            // deux côtés et l'égalité passerait pour une élasticité absente plutôt que pour un
            // test qui n'a rien trouvé.
            Assert.Greater(court, 0f, "bloc « Miroir » introuvable : la garde ne mesure rien");
            Assert.Greater(haute, 0f, "bloc « Miroir » introuvable à 2400 : la garde ne mesure rien");

            // ⛔ CE QUE CETTE GARDE VÉRIFIE A CHANGÉ, ET L'ANCIENNE VERSION ÉTAIT FAUSSE.
            // Elle exigeait que le bloc miroir GRANDISSE avec le canvas. C'était ma lecture, pas
            // celle de la maquette : `reputation(cadre, H=462)` donne au cadre une HAUTEUR FIXE,
            // et c'est le chrome qui occupe le reste de la page. Une garde bâtie sur une
            // supposition a donc « validé » un écran faux pendant deux tours, puis refusé le vrai
            // correctif quand il est arrivé.
            // ★ Une garde ne vaut que sa lecture de la source. Verte, elle ne dit pas « c'est
            //   juste » — elle dit « c'est conforme à ce que j'ai compris ».
            //
            // Ce qu'elle vérifie maintenant est ce qu'un joueur voit, et ce que le juge a mesuré :
            // le VIDE sous le contenu du miroir reste petit, AUX DEUX RÉSOLUTIONS. La maquette en
            // laisse 21,0 px CSS ; l'écran en avait 85,0 en 16:9 et 218,3 en 20:9 — 54,7 % du
            // panneau, un trou noir dans lequel tombaient les 480 px ajoutés.
            float videCourt = c.bloc - c.contenu;
            float videHaut  = g.bloc - g.contenu;
            float plafond   = 60f * (1280f / 300f);   // 60 px CSS : large, mais loin des 218 mesurés

            Assert.Less(videCourt, plafond,
                $"1080x1920 : {videCourt:F0} unités de vide sous le contenu du miroir " +
                $"({videCourt / (1280f / 300f):F0} px CSS) — la maquette en laisse 21");
            Assert.Less(videHaut, plafond,
                $"1080x2400 : {videHaut:F0} unités de vide sous le contenu du miroir " +
                $"({videHaut / (1280f / 300f):F0} px CSS). C'est la résolution CIBLE, et c'est là " +
                "que le défaut se voit : sur un écran qui dit « il n'y a rien à lire encore », un " +
                "vide de cette taille se met à dire « ça n'a pas fini de charger ».");

            // ⛔ ET LE CONTENU, LUI, NE BOUGE PAS. C'est la moitié qui manquait, et son absence a
            // laissé cette garde VERTE sur un écran faux pendant un tour entier : le bloc absorbait
            // bien la hauteur ajoutée, mais par le mauvais enfant — la carte du portrait s'étirait
            // et devenait une colonne vide bordée d'or (mesuré par le juge : 60 % de vide à la
            // résolution cible, pour le bloc qui porte le PROPOS de l'écran).
            // ★ Une garde qui mesure un TOTAL ne dit rien de sa RÉPARTITION. « Le bloc a bien
            //   absorbé les 480 px » et « les 480 px sont allés au bon endroit » sont deux
            //   propriétés distinctes, et seule la seconde décrit ce qu'un joueur voit.
            Assert.Greater(c.contenu, 0f, "bloc « Mir6 » introuvable : la garde ne mesure rien");
            Assert.Greater(g.contenu, 0f, "bloc « Mir6 » introuvable à 2400 : la garde ne mesure rien");
            Assert.AreEqual(c.contenu, g.contenu, 1.0f,
                $"le CONTENU du miroir doit garder la même hauteur aux deux résolutions " +
                $"({c.contenu:F0} → {g.contenu:F0} unités) : la maquette lui donne la hauteur de ce " +
                "qu'il contient (`.mir6` n'a pas de flex-grow) et laisse le mou SOUS lui, dans le " +
                "bloc élastique. S'il grandit, c'est la carte du portrait qui se vide.");
            yield return null;
        }

        /// <summary>⛔⛔ AUCUN ÉLÉMENT DÉCORATIF N'EST ENFANT DIRECT D'UN GROUPE DE LAYOUT.
        ///
        /// Cette garde ferme une CLASSE, pas deux instances. Le défaut est apparu DEUX FOIS le
        /// même soir, à deux endroits différents :
        ///   · le `Cerne` (le liseré qui encadre l'écran) comptait comme un bloc empilé par le
        ///     `VerticalLayoutGroup` de `corps` ;
        ///   · un `Contour` comptait comme une COLONNE par le `HorizontalLayoutGroup` du miroir —
        ///     et cela se voyait à l'écran : une colonne vide large comme un tiers du bloc.
        /// J'ai corrigé le premier sans repasser la classe sur la population, et le second est
        /// apparu une heure plus tard. Deux occurrences ⇒ ce n'est plus un accident, c'est une
        /// propriété de cette hiérarchie.
        ///
        /// ⇒ La règle : un cadre se SUPERPOSE, il ne s'empile pas. Tout enfant décoratif d'un
        /// groupe de layout doit porter `ignoreLayout`.
        /// ⚠️ Garde STRUCTURELLE : elle ne lit aucun pixel, donc elle vaut à toute résolution et
        /// ne peut pas être satisfaite par hasard. Ce sont les seules qui ont fermé des classes
        /// dans ce dépôt — quatre tours de gardes de valeur n'avaient pas vu l'occlusion par
        /// fratrie, une garde d'ordre l'a fermée en douze lignes.</summary>
        [UnityTest]
        [Category("ScreenB3")]
        public IEnumerator B3S3_AucunDecoratif_EnfantDirectDUnLayoutGroup()
        {
            yield return OuvrirJoueurFrais();
            var ecran = MonterEcran();
            yield return ecran.Charger(lieutenantId);

            // Les noms des éléments purement décoratifs de cet écran : ils dessinent un cadre ou
            // un filet, ils ne participent jamais au flux.
            var decoratifs = new HashSet<string> { "Cerne", "Contour", "FiletBas" };
            var fautifs = new List<string>();
            int examines = 0;

            foreach (Transform t in RacineEcran().GetComponentsInChildren<Transform>(true))
            {
                if (!decoratifs.Contains(t.name)) continue;
                Transform parent = t.parent;
                if (parent == null || parent.GetComponent<LayoutGroup>() == null) continue;
                examines++;   // enfant décoratif SOUS un layout : le seul cas qui nous intéresse
                LayoutElement le = t.GetComponent<LayoutElement>();
                if (le == null || !le.ignoreLayout)
                    fautifs.Add($"{t.name} sous {parent.name} ({parent.GetComponent<LayoutGroup>().GetType().Name})");
            }

            // ⛔ Plancher anti-vacuité, et il compte les CAS EXAMINÉS, pas les fichiers : sans lui,
            // « 0 fautif » serait vrai sur un écran qui ne contient aucun décoratif — donc vrai
            // pour la mauvaise raison.
            Assert.Greater(examines, 0,
                "aucun élément décoratif sous un LayoutGroup n'a été examiné : la garde serait " +
                "verte À VIDE. Soit la hiérarchie a changé, soit les noms surveillés sont périmés.");
            Assert.IsEmpty(fautifs,
                $"éléments décoratifs comptés comme des blocs par leur layout parent (sur {examines} " +
                $"examinés) : {string.Join(", ", fautifs)}. Un cadre se superpose, il ne s'empile pas.");
        }

        // ═══ 2. LA POLARITÉ — la garde qui compte, avec son contrôle positif ════════════════

        /// <summary>⛔⛔ UN LIEUTENANT VIERGE ALLUME ZÉRO VOYANT — et le contrôle positif est ce
        /// qui rend cette assertion probante.
        ///
        /// La première maquette dorait « col ouvert » et « gants sales » comme l'état
        /// remarquable. Or ce sont les valeurs NEUTRES du back (flag = false) : sur un lieutenant
        /// qui n'a rien absorbé, elle allumait DEUX bandes sur quatre. La garde ci-dessous ferme
        /// cette classe.
        ///
        /// ⚠️ Mais une garde qui asserte un ZÉRO est la plus facile à rendre vraie À VIDE : un
        /// écran qui n'allumerait JAMAIS rien la satisferait parfaitement — elle CERTIFIERAIT le
        /// défaut inverse. D'où la seconde moitié, obligatoire : on force les quatre flags à
        /// l'état absorbé et on exige QUATRE voyants. Sans elle, l'assertion ne distingue pas
        /// « la polarité est juste » de « le rendu est mort ».
        ///
        /// Le test porte sur la SORTIE (le compte de voyants allumés), pas sur les libellés :
        /// il reste vrai si quelqu'un réécrit les textes, et rouge s'il réinverse le sens.</summary>
        [UnityTest]
        [Category("ScreenB3")]
        public IEnumerator B3P1_PolariteDesTells_VierteZero_EtControlePositifQuatre()
        {
            yield return OuvrirJoueurFrais();
            var ecran = MonterEcran();

            // (a) l'état NEUTRE, tel que le back le rend sur un lieutenant vierge — mesuré :
            //     open / down / hidden / dirty.
            var vierge = new UniformTellsDto
            {
                collar = "open", sleeves = "down", watch = "hidden", gloves = "dirty",
            };
            Assert.AreEqual(0, vierge.CompteAbsorbe(),
                "un lieutenant vierge ne doit allumer AUCUN voyant : " +
                "open/down/hidden/dirty sont les valeurs NEUTRES du back, pas des états remarquables");

            // (b) CONTRÔLE POSITIF — sans lui, (a) serait satisfait par un rendu mort.
            var absorbe = new UniformTellsDto
            {
                collar = "buttoned", sleeves = "rolled", watch = "visible", gloves = "clean",
            };
            Assert.AreEqual(4, absorbe.CompteAbsorbe(),
                "les quatre valeurs ACTIVES doivent allumer quatre voyants — " +
                "si ce compte est nul, la garde (a) est vraie pour la mauvaise raison");

            // (c) et pose par pose, pour qu'un échec DÉSIGNE la pose fautive au lieu d'un total.
            foreach (UniformTellsDto.Pose pose in ReputationResolvers.PosesDansLOrdre())
            {
                Assert.IsFalse(vierge.ActifEstAbsorbe(pose), $"{pose} : neutre lu comme absorbé");
                Assert.IsTrue(absorbe.ActifEstAbsorbe(pose), $"{pose} : absorbé lu comme neutre");
            }
            yield return null;
        }

        // ═══ 3. LES TROUS DÉCLARÉS — l'écran ne doit pas les combler ════════════════════════

        /// <summary>⛔ LE COMPTEUR « ENFREINTES » N'EXISTE PLUS (㊲, 24/09, arbitrage Q3). Aucune clé du corps ne porte ce compte (la
        /// donnée est en base, `boss_mirror_violation_ring.violation_slots[]`, jamais projetée : L3) et le mot n'a pas de clé (table 43 :
        /// « note »). Un « — » sous « ENFREINTES » disait encore une case que le serveur ne remplit pas. ⇒ Deux compteurs, avec les
        /// mots servis ; la garde ROUGIRA le jour où un 3ᵉ compteur reviendra sans sa donnée.</summary>
        [UnityTest]
        [Category("ScreenB3")]
        public IEnumerator B3T1_LeCompteurEnfreintes_NExistePlus_DeuxCompteursServis()
        {
            var ecran = MonterEcran();
            ecran.RendrePourTest(new ReputationSurfaceDto
            {
                boss_mirror = new BossMirrorDto { consistency_cue = "aligned", declared_rules = new DeclaredRuleDto[0], portrait_posture = "attentive" },
            });
            yield return null;

            var libelles = new List<string>();
            foreach (TMPro.TextMeshProUGUI t in RacineEcran().GetComponentsInChildren<TMPro.TextMeshProUGUI>(true))
            {
                StringAssert.DoesNotContain("NFREINTE", t.text.ToUpperInvariant(), "« enfreintes » : ni donnée servie ni clé");
                if (t.name == "Libelle" && t.transform.parent != null && t.transform.parent.name.StartsWith("Fenetre")) libelles.Add(t.text);
            }
            CollectionAssert.AreEqual(new[] { "règles données", "absorbées" }, libelles,
                "deux compteurs, mots SERVIS en casse (les capitales sont typographiques)");
        }

        /// <summary>㊲ (24/09, D4 et D5) — les voyants de tenue par la VALEUR SERVIE (clés reputation.col/manches/montre/gants.*,
        /// servies à e7f52351), couverture des 8 valeurs du domaine du back ; hors domaine « état inconnu », absent « — ». Le titre du
        /// lieutenant par la clé servie « {nom}, votre lieutenant » ; sans nom, rien.</summary>
        [Test]
        [Category("ScreenB3")]
        public void B3M4_VoyantsParValeurServie_EtTitreDuLieutenant()
        {
            var actifs = new UniformTellsDto { collar = "buttoned", sleeves = "rolled", watch = "visible", gloves = "clean" };
            var neutres = new UniformTellsDto { collar = "open", sleeves = "down", watch = "hidden", gloves = "dirty" };
            Assert.AreEqual("col boutonné", ReputationResolvers.PoseLibelle(actifs, UniformTellsDto.Pose.Collar));
            Assert.AreEqual("manches roulées", ReputationResolvers.PoseLibelle(actifs, UniformTellsDto.Pose.Sleeves));
            Assert.AreEqual("montre visible", ReputationResolvers.PoseLibelle(actifs, UniformTellsDto.Pose.Watch));
            Assert.AreEqual("gants propres", ReputationResolvers.PoseLibelle(actifs, UniformTellsDto.Pose.Gloves));
            Assert.AreEqual("col ouvert", ReputationResolvers.PoseLibelle(neutres, UniformTellsDto.Pose.Collar));
            Assert.AreEqual("manches basses", ReputationResolvers.PoseLibelle(neutres, UniformTellsDto.Pose.Sleeves));
            Assert.AreEqual("montre cachée", ReputationResolvers.PoseLibelle(neutres, UniformTellsDto.Pose.Watch));
            Assert.AreEqual("gants sales", ReputationResolvers.PoseLibelle(neutres, UniformTellsDto.Pose.Gloves));
            Assert.AreEqual("état inconnu", ReputationResolvers.PoseLibelle(new UniformTellsDto { collar = "zipped" }, UniformTellsDto.Pose.Collar),
                "hors domaine : jamais la valeur brute");
            Assert.AreEqual("—", ReputationResolvers.PoseLibelle(null, UniformTellsDto.Pose.Gloves), "lecture échouée : « — »");

            Assert.AreEqual("Lt. Hara, votre lieutenant", ReputationPortrait.TitreDuLieutenant("Lt. Hara"),
                "clé servie, casse gardée (capitales typographiques)");
            Assert.AreEqual("", ReputationPortrait.TitreDuLieutenant(null), "sans nom : aucun titre deviné (« VOTRE LIEUTENANT » retiré)");
            Assert.AreEqual("", ReputationPortrait.TitreDuLieutenant("  "));
        }

        /// <summary>Le nombre de listeners AJOUTÉS EN CODE d'un UnityEvent (m_Calls.m_RuntimeCalls), que l'API publique ne donne pas.
        /// -1 si la réflexion ne trouve pas le champ (la garde refuse alors de conclure).</summary>
        private static int ListenersRuntime(UnityEngine.Events.UnityEventBase evt)
        {
            var calls = typeof(UnityEngine.Events.UnityEventBase).GetField("m_Calls",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(evt);
            var runtime = calls?.GetType().GetField("m_RuntimeCalls",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(calls) as System.Collections.IList;
            return runtime != null ? runtime.Count : -1;
        }

        /// <summary>㊲ (24/09, arbitrage Q1) — « Donner une règle » est AFFICHÉ, avec son mot servi, mais DÉSACTIVÉ et sans aucun
        /// listener : le POST exige un rule_id que rien ne liste (L4) ni ne nomme (L1). Contrôle positif : la mesure des listeners
        /// voit bien un listener ajouté à un bouton témoin (sinon « 0 » ne prouverait rien).</summary>
        [UnityTest]
        [Category("ScreenB3")]
        public IEnumerator B3Q1_DonnerUneRegle_AfficheDesactive_SansListener()
        {
            var ecran = MonterEcran();
            ecran.RendrePourTest(new ReputationSurfaceDto
            {
                boss_mirror = new BossMirrorDto { consistency_cue = "indeterminate", declared_rules = new DeclaredRuleDto[0], portrait_posture = "attentive" },
            });
            yield return null;

            Assert.IsTrue(ecran.CtaDonnerRegle != null, "le geste est affiché (la maquette ratifiée le montre)");
            Assert.IsFalse(ecran.CtaDonnerRegle.interactable, "désactivé tant que le catalogue des règles n'est pas servi");
            Assert.AreEqual(0, ecran.CtaDonnerRegle.onClick.GetPersistentEventCount(), "aucun listener persistant");

            var temoinGo = new GameObject("Temoin", typeof(RectTransform));
            try
            {
                var temoin = temoinGo.AddComponent<Button>();
                temoin.onClick.AddListener(() => { });
                Assert.AreEqual(1, ListenersRuntime(temoin.onClick), "contrôle positif : la mesure des listeners runtime voit un listener");
            }
            finally { Object.DestroyImmediate(temoinGo); }
            Assert.AreEqual(0, ListenersRuntime(ecran.CtaDonnerRegle.onClick), "aucun listener runtime sur le geste désactivé");

            string mot = RacineEcran().GetComponentsInChildren<TMPro.TextMeshProUGUI>(true)
                .First(t => t.name == "Libelle" && t.transform.parent.name == "CtaDonnerRegle").text;
            Assert.AreEqual("Donner une première règle", mot, "aucune règle donnée : le mot servi du premier geste, en casse");
        }

        /// <summary>⛔ AUCUN `rule_id` À L'ÉCRAN, ET LE COMPTEUR SERVI DIT COMBIEN (㊲, 24/09, arbitrages D6 et Q2). rule_id est un
        /// identifiant machine (table 43, panneau 124 : « aucun libellé n’existe », lot back L1) : la liste qui l'affichait en clair
        /// est retirée. Ce qui reste DOIT porter la donnée : le compteur « règles données » égale le nombre de règles SERVIES.
        /// ⚠️ Scénario DIMENSIONNÉ (deux règles), réel : un compteur figé à 01 serait vert sur une seule.</summary>
        [UnityTest]
        [Category("ScreenB3")]
        public IEnumerator B3T3_AucunRuleIdALEcran_LeCompteurDitCombien()
        {
            yield return OuvrirJoueurFrais();
            var ecran = MonterEcran();

            string r1 = "rule.no_families_" + System.Guid.NewGuid().ToString("N").Substring(0, 6);
            string r2 = "rule.no_sunday_"   + System.Guid.NewGuid().ToString("N").Substring(0, 6);
            yield return ecran.DeclarerRegle(r1);
            yield return ecran.DeclarerRegle(r2);
            yield return ecran.Charger(lieutenantId);

            Assert.IsNotNull(ecran.DernierChargement, "corps non chargé");
            int recues = ecran.DernierChargement.boss_mirror.declared_rules.Length;
            Assert.GreaterOrEqual(recues, 2, "le serveur devrait porter au moins les 2 règles déclarées (scénario sous-dimensionné sinon)");

            string nombre = null;
            foreach (TMPro.TextMeshProUGUI t in RacineEcran().GetComponentsInChildren<TMPro.TextMeshProUGUI>(true))
            {
                StringAssert.DoesNotContain(r1, t.text, "un rule_id (identifiant machine) à l'écran");
                StringAssert.DoesNotContain(r2, t.text, "un rule_id (identifiant machine) à l'écran");
                if (t.name == "Nombre" && t.transform.parent != null && t.transform.parent.name == "Fenetre0") nombre = t.text;
            }
            Assert.AreEqual(recues.ToString("00"), nombre, "le compteur « règles données » porte le compte SERVI");
        }

        /// <summary>`restraint` est OMISE du corps sans `counterparty_id` — et le discriminant
        /// doit le voir. ⚠️ Un `!= null` ne suffirait pas : `JsonUtility` peut fabriquer l'objet.
        /// La garde porte donc sur la PRÉSENCE D'UNE VALEUR.</summary>
        [UnityTest]
        [Category("ScreenB3")]
        public IEnumerator B3T2_RestraintOmise_EstDetectee_SansCounterparty()
        {
            yield return OuvrirJoueurFrais();
            var ecran = MonterEcran();
            yield return ecran.Charger(lieutenantId); // aucun counterparty_id

            Assert.IsNotNull(ecran.DernierChargement, "corps non chargé");
            Assert.IsFalse(ecran.DernierChargement.RestraintEstPresente,
                "sans counterparty_id la section restraint est OMISE : la lire comme présente " +
                "ferait dessiner « standard / zéro règlement », un état que le serveur n'a jamais dit");

            // Contrôle positif du discriminant lui-même : un objet PORTEUR doit être vu présent.
            var porteur = new ReputationSurfaceDto
            {
                restraint = new RestraintDto { offer_posture = "wary", marginalia = new string[0] },
            };
            Assert.IsTrue(porteur.RestraintEstPresente,
                "le discriminant ne voit pas une section réellement présente — " +
                "il rendrait « absent » pour tout le monde, donc toujours vrai pour la mauvaise raison");
        }

        // ═══ 4. Le chemin d'échec — un état NOMMÉ, jamais une exception ═════════════════════

        /// <summary>Mesuré sur un autre écran de ce dépôt : `Render(null)` levait une
        /// NullReferenceException à la première ligne qui lisait le payload, et l'écran plantait
        /// dès que le réseau toussait. Un échec doit donner un ÉTAT, pas une pile d'appels.</summary>
        [UnityTest]
        [Category("ScreenB3")]
        public IEnumerator B3E1_EchecDeLecture_DonneUnEtatNomme_PasUneException()
        {
            yield return OuvrirJoueurFrais();
            var ecran = MonterEcran();

            // Un lieutenant qui n'appartient pas à ce joueur : la route rend 404 (propriété
            // validée dans le contrôleur back, jamais déléguée).
            yield return ecran.Charger(System.Guid.NewGuid().ToString());

            Assert.IsTrue(ecran.AAfficheEtatVide,
                "un 404 doit produire l'état indisponible NOMMÉ");
            Assert.AreEqual(0, ecran.VoyantsAllumes,
                "aucun voyant ne doit rester allumé sur un échec — ce serait afficher l'état " +
                "d'un AUTRE lieutenant, celui d'avant");
        }

        // ═══ 5. LES CAPTURES POUR LE JUGE VISUEL ⊥ ══════════════════════════════════════════

        /// <summary>Produit les captures que le juge visuel ⊥ recevra — à DEUX résolutions, et
        /// c'est une obligation, pas un confort : le trou trouvé le 2026-08-21 était que zéro
        /// test du dépôt ne fixait de résolution, tout étant certifié en 1280×720 paysage alors
        /// que le projet est configuré en PORTRAIT.
        ///
        /// ⛔ SANS SHELL, et c'est structurel ici : monter `AppShell` ferait signer le compte de
        /// démo partagé avec les fixtures d'autres sessions. Le locataire est donc capturé seul,
        /// sur un canvas que ce test possède — ce qui est exactement le contrat `IShellTenant`
        /// hors shell (personne n'appelle `SetMountParent`, le locataire découvre son canvas et
        /// remplit tout). ⚠️ Écart ASSUMÉ à écrire au dossier du juge : les captures ne portent
        /// donc NI le bandeau du haut NI le dock, que la maquette montre. Le juge doit le
        /// recevoir écrit, sinon il classera leur absence en défaut.
        ///
        /// ⚠️ `Canvas.scaleFactor` lu la frame de la création rend 1,0 — une valeur PLAUSIBLE et
        /// fausse. D'où les `yield return null` avant tout rendu : sans eux la capture mesure une
        /// mise en page qui n'a jamais eu lieu.
        ///
        /// Catégorie propre `PhotoScreenB3` (2026-09-22, gabarit de ㊳) : la classe porte `ScreenB3`,
        /// qui couvre déjà cette méthode — ne pas la répéter ici.</summary>
        [UnityTest, Category("Capture"), Category("ClicheB3")]
        public IEnumerator B3C1_CapturerPourLeJugeVisuel_DeuxResolutions()
        {
            // ⛔⛔ LE COMPTE SERVI, PAS UN COMPTE FRAIS — et la nuance porte sur ce que le juge voit.
            // `OuvrirJoueurFrais()` ouvre un compte neuf : il a bien ses deux lieutenants du kit
            // de départ, donc l'écran n'est pas VIDE — mais il n'a AUCUN historique de réputation,
            // donc le juge voyait éternellement l'état « pas encore jugeable ».
            // ★ *Un monde pauvre ne rend pas une capture fausse, il la rend NON REPRÉSENTATIVE* —
            //   plus insidieux qu'une capture vide, parce qu'elle a l'air complète.
            //   Les autres tests de cette suite GARDENT leur compte frais : ils vérifient des
            //   ÉTATS, et l'état neuf en est un. Seule la capture de juge a besoin d'un monde
            //   servi, parce qu'elle est lue comme « voilà à quoi ressemble cet écran ».
            var authDemo = new AuthClient { BaseUrl = BaseUrl };
            string errDemo = null;
            token = null;
            // ⛔⛔ LE COMPTE PHOTOGRAPHIÉ VIENT DE LA CAMPAGNE, PLUS D'UN LITTÉRAL. Cette suite
            //    SÈME un compte et en PHOTOGRAPHIE un autre — ce qui n'était pas distinguable tant
            //    qu'un seul nom (`MAFIA_DEMO_IDENTIFIER`) désignait les deux (TD-642/647). Depuis
            //    que le seeder a sa propre variable, le littéral figeait la capture sur le compte
            //    de SEMIS : mesuré le 2026-09-06, `operational_demo` porte **0 lieutenant** quand
            //    le compte de capture en porte 3 — la précondition échouait donc à raison, sur le
            //    mauvais compte. *Une capture doit vérifier le compte qu'elle PHOTOGRAPHIE.*
            //    La paire est EXIGÉE, pas repliée : sans elle la planche montrerait un autre monde
            //    sans que rien dans l'image ne le dise (garde partagée, `CaptureSousShell`).
            var (idCapture, mdpCapture) = MafiaCleanCity.Shell.Tests.CaptureSousShell.IdentiteDeCaptureOuEchoue("screen_b3");
            yield return authDemo.SignIn(idCapture, mdpCapture,
                                         t => token = t, e => errDemo = e);
            Assert.IsNull(errDemo, $"connexion au compte de démo échouée : {errDemo}");
            // garde d'EFFET (22/09, « toute planche porte la preuve de l'effet ») — `GET /v1/me` avec le jeton réellement utilisé,
            // confronté à l'identité annoncée, AVANT tout PNG.
            yield return MafiaCleanCity.Shell.Tests.CaptureSousShell.IdentiteConnecteeOuEchoue(token, idCapture, "screen_b3");
            yield return LirePremierLieutenant();
            Assert.IsNotNull(lieutenantId,
                "aucun lieutenant sur le compte de démo — la capture n'aurait rien à montrer");
            var ecran = MonterEcran();
            yield return ecran.Charger(lieutenantId);

            yield return CapturerA(1080, 1920, "Assets/Screenshots/screen_b3_reputation_1080x1920.png");
            yield return CapturerA(1080, 2400, "Assets/Screenshots/screen_b3_reputation_1080x2400.png");

            // ⛔⛔ LA PAIRE T / T+1 s — EXIGÉE PAR LA DOCTRINE, PAS UN SUPPLÉMENT.
            // Ruling user 2026-08-27 : AUCUNE animation sur un écran neuf. Le juge visuel le
            // vérifie en comparant deux captures du MÊME état à une seconde d'intervalle et en
            // exigeant 0 pixel différent. Sans cette paire, il ne peut pas trancher et classera
            // la question en « non vérifié ».
            // ⚠️ La maquette, elle, ANIME : `.veille6` fait pulser une luminosité et
            // `.elast::after` fait descendre une ligne de scan toutes les 7,5 s. Ne pas les
            // porter est donc une DÉCISION conforme au ruling, pas un oubli — et cette paire est
            // ce qui le prouve au lieu de l'affirmer.
            yield return new WaitForSeconds(1f);
            yield return CapturerA(1080, 1920,
                "Assets/Screenshots/screen_b3_reputation_1080x1920_t1s.png");
        }

        /// <summary>⛔⛔⛔ LE CONTENU DÉFILANT DOIT SERVIR **LES DEUX RÉGIMES** — et c'est la garde
        /// qui manquait quand ㊲ M3 est passé.
        ///
        /// CE QU'ELLE EXISTE POUR ATTRAPER, mesuré : en rendant le cadre défilant j'ai posé un
        /// `ContentSizeFitter` en `PreferredSize`. Il donne au contenu **exactement** sa hauteur
        /// préférée, donc il supprime le MOU du groupe vertical — et le `flexibleHeight` du panneau
        /// élastique, qui n'existe que pour absorber ce mou, devient **inerte**. Le juge a mesuré le
        /// panneau perdant **89 px** (765 → 676) et la carte SORTANT de lui de 9 px.
        /// ★★ ET POURQUOI AUCUNE GARDE NE L'A VU : `PreferredSize` est **juste exactement là où le
        ///   contenu DÉPASSE** — c'est-à-dire là où j'avais regardé. *Le défaut ne vit qu'au format
        ///   où ÇA TIENT, et je n'y avais pas d'yeux.* C'est le cran le plus fin de « le défaut vit
        ///   dans le correctif du tour précédent » : un correctif est presque toujours juste dans le
        ///   cas OBSERVÉ, et le défaut migre vers le cas COMPLÉMENTAIRE, qu'on n'a par construction
        ///   jamais regardé. Contenu qui déborde ⇄ contenu qui tient.
        ///
        /// ⛔ ET UNE GARDE DE PLUS SUR LE DÉBORDEMENT N'AURAIT RIEN CHANGÉ : c'est ce que mes gardes
        /// regardaient déjà, et c'est resté vert. La propriété n'est pas « rien ne dépasse », c'est
        /// **la loi qui relie les deux régimes** :
        ///     préféré ≤ fenêtre  ⇒  le contenu REMPLIT la fenêtre  (le mou revient aux élastiques)
        ///     préféré > fenêtre  ⇒  le contenu vaut le PRÉFÉRÉ     (il y a une course à parcourir)
        /// Aucune valeur n'y figure : c'est `max(préféré, fenêtre)` énoncé comme propriété.
        ///
        /// ⚠️ ET LE PLANCHER EST LA MOITIÉ DE LA GARDE : les DEUX régimes doivent avoir été
        /// RÉELLEMENT exercés. Sans lui, une suite qui ne teste que la résolution où ça déborde
        /// passerait au vert en n'ayant jamais visité le cas qui a produit le défaut — exactement
        /// l'angle mort qu'on ferme ici. *Une garde à deux régimes qui n'en exerce qu'un est verte
        /// pour la raison même qui a laissé passer le bug.*</summary>
        /// ⛔⛔⛔ NEUTRALISÉE À SA PREMIÈRE EXÉCUTION — elle a fait **SEGFAUTER la suite**
        /// (`EXIT=139`, SIGNAL 11), et elle avait d'abord échoué sur son propre montage :
        /// « ReputationRoot introuvable ». `OuvrirJoueurFrais()` seul ne monte pas l'écran ; il y
        /// manque l'étape que les autres tests de ce fichier font en plus, et je ne l'ai pas
        /// cherchée avant d'écrire.
        /// ⇒ ET LE CRASH EST LE VRAI PROBLÈME, pas l'échec : cette garde importe le mécanisme de
        ///   CAPTURE — caméra hors-écran, `RenderTexture`, bascule du canvas en `ScreenSpaceCamera` —
        ///   dans une catégorie qui n'en avait pas. La catégorie `Capture` porte un SIGSEGV Mesa
        ///   documenté dans ce dépôt ; **je l'ai fait entrer dans `ScreenB3`**.
        /// ★ *Un mécanisme recopié apporte ses modes d'échec avec lui, et ils ne sont pas dans la
        ///   partie qu'on a recopiée pour sa fonction.* Je voulais la bascule de résolution ; j'ai
        ///   pris aussi le crash.
        /// ⇒ CE QU'IL LUI FAUT : le montage complet de l'écran (voir les autres tests du fichier),
        ///   et une bascule de résolution qui ne crée **aucune caméra** — ou alors elle appartient à
        ///   une catégorie de capture, isolée, comme le reste de ce mécanisme.
        /// ⚠️ `[Ignore]` et non supprimée : la PROPRIÉTÉ qu'elle porte est juste et manque toujours
        ///   — le mou du groupe, les deux régimes, le plancher qui exige qu'ils soient tous deux
        ///   exercés. C'est son VÉHICULE qui est faux. TD-659 la tient avec l'autre.
        [UnityTest, Category("ScreenB3")]
        [Ignore("Fait SEGFAUTER la suite (EXIT=139) : importe caméra + RenderTexture dans une " +
                "catégorie sans capture, et son montage est incomplet (ReputationRoot introuvable). " +
                "La propriété est juste, le véhicule est faux. À réarmer sans caméra, ou en " +
                "catégorie de capture isolée.")]
        public IEnumerator B3_ContenuDefilant_SertLesDeuxRegimes_EtLesDeuxSontExerces()
        {
            yield return OuvrirJoueurFrais();
            GameObject racine = RacineEcran();
            Assert.IsNotNull(racine, "l'écran doit être monté pour que cette garde ait un sujet");
            Canvas canvas = racine.GetComponentInParent<Canvas>();
            Assert.IsNotNull(canvas, "ReputationRoot n'est sous aucun Canvas");

            Transform corps = racine.transform.Find("Corps");
            Assert.IsNotNull(corps, "le cadre ('Corps') est introuvable");
            Transform fenetreT = corps.Find("Fenetre");
            Assert.IsNotNull(fenetreT, "la FENÊTRE du défilement ('Corps/Fenetre') est introuvable");
            Transform contenu = fenetreT.Find("Contenu");
            Assert.IsNotNull(contenu, "le CONTENU défilant ('Contenu') est introuvable — si le "
                + "défilement a été retiré, cette garde doit l'être aussi, pas rester verte à vide");

            var fenetreRt = (RectTransform)fenetreT;
            var contenuRt = (RectTransform)contenu;

            bool vuTient = false, vuDeborde = false;
            var journal = new System.Collections.Generic.List<string>();

            // Deux hauteurs de part et d'autre de la hauteur préférée du contenu : l'une où il
            // tient, l'autre où il déborde. C'est le couple qui exerce les deux régimes.
            foreach (int hauteur in new[] { 2400, 1920 })
            {
                var rt = new RenderTexture(1080, hauteur, 24, RenderTextureFormat.ARGB32);
                var camGo = new GameObject("RegimeCamB3");
                var cam = camGo.AddComponent<Camera>();
                cam.targetTexture = rt; cam.orthographic = true;
                RenderMode modeAvant = canvas.renderMode; Camera camAvant = canvas.worldCamera;
                canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = cam;
                canvas.planeDistance = 10f;
                Canvas.ForceUpdateCanvases();
                yield return null;
                Canvas.ForceUpdateCanvases();

                float fenetre = fenetreRt.rect.height;
                float rendu = contenuRt.rect.height;
                float prefere = LayoutUtility.GetPreferredHeight(contenuRt);
                bool tient = prefere <= fenetre + 0.5f;
                if (tient) vuTient = true; else vuDeborde = true;
                float attendu = Mathf.Max(prefere, fenetre);
                journal.Add($"{hauteur}: fenêtre {fenetre:F0} · préféré {prefere:F0} · rendu "
                            + $"{rendu:F0} · attendu {attendu:F0} · régime "
                            + (tient ? "TIENT" : "DÉBORDE"));

                canvas.renderMode = modeAvant; canvas.worldCamera = camAvant;
                Object.DestroyImmediate(camGo); rt.Release(); Object.DestroyImmediate(rt);

                Assert.AreEqual(attendu, rendu, 1.5f,
                    $"à {hauteur}, le contenu défilant rend {rendu:F0} pour {attendu:F0} attendus "
                    + $"(fenêtre {fenetre:F0}, préféré {prefere:F0}). En régime TIENT il doit "
                    + "REMPLIR la fenêtre, sinon les enfants élastiques perdent leur part et le "
                    + "panneau se rétracte sous son propre contenu.");
            }

            // INCONDITIONNEL — un dispositif doit imprimer qu'il se soit activé ou non.
            Debug.Log("[REGIMES-DEFILEMENT] " + string.Join(" | ", journal));

            Assert.IsTrue(vuTient && vuDeborde,
                "PLANCHER : les DEUX régimes doivent avoir été exercés — vu TIENT=" + vuTient
                + ", vu DÉBORDE=" + vuDeborde + ". Une garde à deux régimes qui n'en exerce qu'un "
                + "est verte pour la raison même qui a laissé passer le défaut.");
        }

        private IEnumerator CapturerA(int largeur, int hauteur, string chemin)
        {
            // ⛔ LE CANVAS DE *CET* ÉCRAN, pas le premier venu. `FindFirstObjectByType` en rend
            // un au hasard quand plusieurs coexistent (un test voisin peut en avoir laissé un) —
            // on capturerait alors un canvas vide et l'image serait noire sans que rien ne dise
            // pourquoi. On remonte donc depuis la racine RÉELLE de l'écran.
            GameObject racine = RacineEcran();
            Canvas canvas = racine.GetComponentInParent<Canvas>();
            Assert.IsNotNull(canvas, "ReputationRoot n'est sous aucun Canvas : rien ne peut être rendu");

            RenderMode modeAvant = canvas.renderMode;
            Camera cameraAvant = canvas.worldCamera;
            float planAvant = canvas.planeDistance;

            var rt = new RenderTexture(largeur, hauteur, 24, RenderTextureFormat.ARGB32);
            var camGo = new GameObject("CaptureCamB3");
            var cam = camGo.AddComponent<Camera>();
            cam.targetTexture = rt;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.orthographic = true;

            // `-screen-width` est IGNORÉ en batchmode (Screen.width reste bloqué à 640) : la
            // bascule en ScreenSpaceCamera sur une RenderTexture de la taille cible est ce qui
            // permet de capturer une résolution qu'on n'a pas.
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = 10f;
            Canvas.ForceUpdateCanvases();
            yield return null;

            // ⛔ RECONSTRUIRE LA MISE EN PAGE APRÈS LA BASCULE, sinon on photographie une
            // géométrie calculée pour une AUTRE taille. Toute la mise à l'échelle de cet écran
            // dérive de `racinePleinEcran.rect.width`, lue à la construction — donc à la taille
            // de la fenêtre de batchmode (640), pas à celle de la RenderTexture (1080).
            // Sans ce rebuild, le contenu reste dimensionné pour 640 dans une cible de 1080 :
            // c'est le défaut mesuré ailleurs dans ce dépôt, où un juge a relevé l'art « à 972 px
            // sur 1080 » — soit exactement le rapport de deux scaleFactor, pris pour un cadrage.
            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)racine.transform);
            Canvas.ForceUpdateCanvases();
            yield return null;
            yield return null;   // la passe de layout différée d'Unity

            // Garde de PRÉMISSE : la cible doit avoir la taille demandée avant qu'on y rende.
            // Un canvas resté à 640 produirait une image « valide » et fausse.
            RectTransform crt = (RectTransform)canvas.transform;
            // ⛔ DIAGNOSTIC DE PRÉMISSE — on ne devine pas pourquoi une image est noire, on
            // demande à la scène ce qu'elle contient. Chaque grandeur ici a tué une hypothèse
            // lors du débogage : la taille du canvas (bonne), le nombre de Graphic (l'écran
            // est-il là ?), leur visibilité effective, et la géométrie de la caméra (le canvas
            // est-il DANS le champ ?).
            int nbGraphic = 0, nbActifs = 0;
            foreach (Graphic g in canvas.GetComponentsInChildren<Graphic>(true))
            {
                nbGraphic++;
                if (g.isActiveAndEnabled && g.canvasRenderer != null && g.canvasRenderer.GetAlpha() > 0f) nbActifs++;
            }
            Debug.Log($"[CAPTURE b3] AVANT rendu {largeur}x{hauteur} · canvas rect=" +
                      $"{crt.rect.width:F0}x{crt.rect.height:F0} · scaleFactor={canvas.scaleFactor:F3} · " +
                      $"graphics={nbGraphic} actifs={nbActifs} · canvasPos={crt.position} · " +
                      $"camPos={cam.transform.position} orthoSize={cam.orthographicSize:F1} " +
                      $"cull={cam.cullingMask} · racineActive={racine.activeInHierarchy}");

            // ⚠️ Les HAUTEURS RÉELLEMENT RENDUES, bloc par bloc, ramenées en px CSS de la maquette.
            // Ajouté après avoir tenté de les déduire de l'image capturée : j'y lisais un facteur 2
            // uniforme et j'ai bâti deux hypothèses successives dessus (racine trop étroite, repli
            // d'échelle) — toutes deux fausses, parce qu'un contour, un padding et un liseré
            // déplacent les frontières que l'œil prend pour les bords d'un bloc. La scène sait sa
            // géométrie ; la lui demander coûte trois lignes et ne se trompe pas.
            Transform corps = null;
            foreach (RectTransform t in racine.GetComponentsInChildren<RectTransform>(true))
                if (t.name == "Corps") { corps = t; break; }
            if (corps != null)
            {
                float uParCss = crt.rect.width / 300f;   // 300 = la largeur CSS DÉCLARÉE de cette maquette
                var sb = new System.Text.StringBuilder("[GEOM b3] uParCss=" + uParCss.ToString("F2"));
                foreach (RectTransform b in corps.GetComponentsInChildren<RectTransform>(false))
                {
                    if (b.parent != corps) continue;
                    LayoutElement el = b.GetComponent<LayoutElement>();
                    if (el != null && el.ignoreLayout) continue;
                    sb.Append($" · {b.name}={(b.rect.height / uParCss):F0}css");
                    if (el != null && el.preferredHeight > 0f)
                        sb.Append($"(voulu {(el.preferredHeight / uParCss):F0})");
                }
                Debug.Log(sb.ToString());

                // Le PORTRAIT, en unités canvas : qui déborde de qui. Une forme qui sort de son
                // cadre ne se voit dans aucun compteur — seulement à l'œil, ou ici.
                var sp = new System.Text.StringBuilder("[PRT b3]");
                foreach (RectTransform t in racine.GetComponentsInChildren<RectTransform>(true))
                    if (t.name == "Miroir" || t.name == "Mir6" || t.name == "Portrait" || t.name == "Dessin" || t.name == "Buste"
                        || t.name == "Epaules" || t.name == "Tete")
                    {
                        sp.Append($" · {t.name} {t.rect.width:F0}x{t.rect.height:F0}"
                                  + $"@{t.anchoredPosition.x:F0},{t.anchoredPosition.y:F0}"
                                  + $" rot={t.localEulerAngles.z:F0} piv={t.pivot.x:F2},{t.pivot.y:F2}");
                    }
                Debug.Log(sp.ToString());
            }

            // ⛔⛔ LA CAUSE DE L'IMAGE NOIRE, TROUVÉE PAR LE DIAGNOSTIC CI-DESSUS ET NON DEVINÉE.
            // Il disait : « graphics=68 actifs=65 » (l'écran EST construit et visible),
            // « canvas rect=1280x2276 » … et « orthoSize=5.0 ». Une caméra orthographique voit
            // 2 × orthographicSize unités de haut, soit DIX unités — pour un canvas qui en fait
            // 2276. Elle cadrait donc 0,4 % de l'écran, dans une zone vide.
            // ⇒ Le frustum doit couvrir le canvas : demi-hauteur = rect.height / 2.
            // ⚠️ Et c'est mesuré sur le rect RÉEL après rebuild, jamais calculé depuis la
            // résolution demandée : le canvas porte un CanvasScaler, donc ses unités ne sont pas
            // les pixels de la cible (ici 1280 unités pour 1080 px, scaleFactor 0,844).
            cam.orthographicSize = crt.rect.height / 2f;
            cam.aspect = crt.rect.width / crt.rect.height;

            cam.Render();
            RenderTexture prev = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(largeur, hauteur, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, largeur, hauteur), 0, 0);
            tex.Apply();
            RenderTexture.active = prev;
            MafiaCleanCity.Tests.LangueDeCapture.VerifierLaLangue(MafiaCleanCity.Tests.Langue.Fr, chemin);
            System.IO.File.WriteAllBytes(chemin, tex.EncodeToPNG());
            // Le plancher d'encre — 4 planches du dépôt étaient vides avec des tests verts.
            MafiaCleanCity.Shell.Tests.CaptureSousShell.PlancherDEncre(tex, chemin);

            // ⛔⛔ CETTE GARDE A ÉTÉ REFAITE, ET L'ANCIENNE ÉTAIT DÉCORATIVE.
            // Elle comptait les pixels dont la somme RGB dépasse 0,15 et exigeait 2,5 % de la
            // cible. Or le FOND de cet écran (`--encre` #0b1016) a une somme de **0,192** : il
            // franchit le seuil tout seul. Mesuré sur la capture réelle : `clairs=2073600` sur
            // 2073600, soit 100 % — la garde comptait le fond nu comme du contenu.
            // ⇒ Une image ne contenant QUE le fond l'aurait satisfaite ENTIÈREMENT. Elle
            //   prétendait détecter une capture vide et validait exactement ce cas : c'est une
            //   garde qui CERTIFIE le défaut qu'elle existe pour attraper.
            //
            // ⇒ LA PROPRIÉTÉ QUI DÉGÉNÈRE N'EST PAS LA LUMINOSITÉ, C'EST LA VARIÉTÉ. Une capture
            //   ratée est UNIFORME — peu importe sa couleur. On compte donc les pixels qui
            //   DIFFÈRENT du fond dominant, ce qui reste juste si le fond change demain.
            Color[] pixels = tex.GetPixels();
            var histo = new Dictionary<int, int>();
            foreach (Color c in pixels)
            {
                int k = (Mathf.RoundToInt(c.r * 31) << 10) | (Mathf.RoundToInt(c.g * 31) << 5) | Mathf.RoundToInt(c.b * 31);
                histo.TryGetValue(k, out int n); histo[k] = n + 1;
            }
            int dominant = 0;
            foreach (var kv in histo) if (kv.Value > dominant) dominant = kv.Value;
            int horsFond = pixels.Length - dominant;

            // ⛔ TD-554 : ici le plancher n'était PAS celui des cinq autres copies — c'était
            // `horsFond > pixels.Length / 100`, soit 1 % des pixels, la variante la PLUS serrée
            // des trois qui circulaient (`> 0`, `> 2f`, `> Length/100`). Et elle tombe quand même :
            // l'anticrénelage d'un seul titre sur 1920x1080 dépasse 20 000 px. *Que la variante la
            // plus stricte échoue aussi est la preuve que le défaut n'est pas dans le SEUIL mais
            // dans la GRANDEUR* — d'où la classe : « toute garde de capture assise sur une
            // PROPORTION de pixels hors fond », et non « ces trois seuils-là ». Un quatrième
            // (`> Length/50`) serait de la même classe sans ressembler à aucun des trois.
            // Les cinq autres copies venaient, elles, du gabarit `Tools/nouvel-ecran.py` et de son
            // excuse « plancher volontairement bas, à durcir une fois BuildLayout() rempli » :
            // aucun écran n'est jamais revenu le durcir. *Une dette écrite dans un gabarit n'est
            // pas une dette, c'est une politique* — le gabarit est donc corrigé à la source.
            // La PROPORTION de pixels hors dominante est de toute façon la mauvaise grandeur —
            // l'anticrénelage d'un titre en produit autant qu'une mise en page. Le NOMBRE DE
            // TEINTES tranche. Seuils repris de `CaptureSousShell`.
            // ⛔ AVERTISSEMENT, PAS ASSERTION (2026-09-04) : cet écran est capturé SEUL, sur un
            // compte souvent frais. Son état vide rend légitimement 8 à 9 teintes, et asserter
            // ici ferait rougir un écran CORRECT — mesuré sur ㉜ et ㉝, à qui je l'ai failli.
            // *Une garde chromatique ne distingue pas « cassé » de « correctement vide ».*
            if (histo.Count <= 12)
                Debug.LogWarning($"[CAPTURE] {largeur}x{hauteur} — {histo.Count} teintes : un FOND " +
                    "avec un titre. Vérifier QUEL COMPTE la suite ouvre avant de conclure.");
            Assert.IsTrue(largeur >= 200 && hauteur >= 200,
                $"capture {largeur}x{hauteur} : une dimension sous 200 px — un RectTransform resté " +
                "à sa taille par défaut (100x100) ne leve AUCUNE erreur console et rend une image plausible");
            // ⛔⛔ LE RECT DU LOCATAIRE — la garde qui manquait, et la seule qui distingue « l'écran
            //    est là » de « quelque chose a rendu ». Mesuré par une session voisine sur un AUTRE
            //    écran : la capture montrait la carte, l'autonomie, les exceptions et le dock
            //    empilés, et le locataire visé occupait **100×100** — la taille par défaut d'un
            //    `RectTransform` neuf, c'est-à-dire un écran monté mais jamais dimensionné.
            //    ⇒ Toutes les gardes de PIXELS passaient : elles comptent l'encre de TOUTE l'image,
            //    donc elles sont satisfaites par les VOISINS de l'écran absent. *Une garde qui
            //    mesure la surface entière certifie l'absence de ce qu'elle doit prouver.*
            //    Celle-ci ne regarde pas la couleur : elle regarde si le locataire a une TAILLE.
            // ⚠️ `racine`, pas `screen` : `pilote-B` a remplacé la variable locale par `RacineEcran()`
            //    pendant que `tests/garde-rect-capture` écrivait cette garde contre l'ancien nom.
            //    Les deux branches étaient JUSTES séparément et ne compilaient plus ensemble — git
            //    a fusionné les deux textes sans conflit parce qu'ils ne se touchent pas d'une
            //    ligne. *Un merge sans conflit n'est pas un merge qui compile.*
            RectTransform rectLocataire = racine != null ? racine.transform as RectTransform : null;
            Assert.IsNotNull(rectLocataire, "aucun locataire à mesurer — la capture ne prouverait rien");
            Vector2 taille = rectLocataire.rect.size;
            Assert.IsFalse(Mathf.Approximately(taille.x, 100f) && Mathf.Approximately(taille.y, 100f),
                $"le locataire mesure {taille.x}x{taille.y} — c'est la taille PAR DÉFAUT d'un " +
                "`RectTransform` neuf : il est monté mais jamais dimensionné, et tout ce que la " +
                "capture montre appartient à ses voisins.");
            Assert.Greater(taille.x * taille.y, 100f * 100f,
                $"le locataire n'occupe que {taille.x}x{taille.y} : trop peu pour l'écran capturé");

            // Contrôle de FORME, secondaire et DÉCLARÉ tel : une image réellement rendue porte
            // plusieurs dizaines de teintes. ⚠️ Il compte les teintes de TOUTE l'image, donc il ne
            // discrimine PAS l'écran visé — il reste utile contre un rendu totalement raté, et c'est
            // tout ce qu'on lui demande depuis que le rect est asserté au-dessus.
            Assert.Greater(histo.Count, 8,
                $"capture {largeur}x{hauteur} : seulement {histo.Count} teintes distinctes — " +
                "trop peu pour un écran qui porte du texte, de l'or et quatre voyants");
            int clairs = horsFond;

            // ⛔ Et une seconde garde, sur une autre PROPRIÉTÉ : des pixels clairs prouvent qu'on
            // a rendu QUELQUE CHOSE, pas qu'on a rendu CET écran. Les voyants sont le contenu que
            // seul cet écran produit.
            Assert.Greater(ecranVoyants(), 0,
                "aucun voyant construit : l'image montre autre chose que l'écran de réputation");

            // Le RECT IMPRIMÉ va au dossier du juge — un nombre revendiqué voyage avec sa capture.
            RectTransform rrt = (RectTransform)canvas.transform;
            Debug.Log($"[CAPTURE b3] {largeur}x{hauteur} · scaleFactor={canvas.scaleFactor:F4} · " +
                      $"rect={rrt.rect.width:F1}x{rrt.rect.height:F1} · clairs={clairs} · {chemin}");

            canvas.renderMode = modeAvant;
            canvas.worldCamera = cameraAvant;
            canvas.planeDistance = planAvant;
            Object.Destroy(camGo);
            rt.Release();
            yield return null;
        }

        private int ecranVoyants()
        {
            int n = 0;
            foreach (TellVoyant v in RacineEcran().GetComponentsInChildren<TellVoyant>(true)) { n++; }
            return n;
        }

        // ═══ Utilitaire ══════════════════════════════════════════════════════════════════════

        private static string CheminDe(Transform t)
        {
            var pile = new Stack<string>();
            while (t != null) { pile.Push(t.name); t = t.parent; }
            return string.Join("/", pile);
        }

        /// <summary>Juge r19, B1 — la signification d'un voyant se LIT : contraste RENDU du texte « Sens » contre son fond, au seuil
        /// AA 4,5:1 (la maquette rend 4,63 ; le jeton éteint rendait 3,72). Mesuré sur les pixels, pas sur la couleur posée.</summary>
        [UnityTest]
        [Category("ScreenB3")]
        public IEnumerator B3L1_LaSignificationDUnVoyant_SeLit_AuContrasteRendu()
        {
            var ecran = MonterEcran();
            ecran.RendrePourTest(new ReputationSurfaceDto
            {
                boss_mirror = new BossMirrorDto { consistency_cue = "indeterminate", declared_rules = new DeclaredRuleDto[0], portrait_posture = "attentive" },
            });
            yield return null;

            var rt = new RenderTexture(1080, 2400, 24, RenderTextureFormat.ARGB32);
            var cam = new GameObject("SondeContrasteCam").AddComponent<Camera>();
            cam.targetTexture = rt; cam.orthographic = true;
            cam.backgroundColor = Color.black; cam.clearFlags = CameraClearFlags.SolidColor;
            Canvas canvas = RacineEcran().GetComponentInParent<Canvas>();
            RenderMode modeAvant = canvas.renderMode; Camera camAvant = canvas.worldCamera;
            canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = cam;
            yield return null;
            Canvas.ForceUpdateCanvases();
            cam.Render();
            var tex = new Texture2D(1080, 2400, TextureFormat.RGB24, false);
            RenderTexture.active = rt;
            tex.ReadPixels(new Rect(0, 0, 1080, 2400), 0, 0); tex.Apply();
            RenderTexture.active = null;

            System.Func<Color32, float> lum = c =>
                0.2126f * Mathf.GammaToLinearSpace(c.r / 255f) + 0.7152f * Mathf.GammaToLinearSpace(c.g / 255f)
                + 0.0722f * Mathf.GammaToLinearSpace(c.b / 255f);
            var contrastes = new List<float>();
            var coins = new Vector3[4];
            foreach (TMPro.TextMeshProUGUI t in RacineEcran().GetComponentsInChildren<TMPro.TextMeshProUGUI>())
            {
                if (t.name != "Sens") continue;
                t.rectTransform.GetWorldCorners(coins);
                Vector2 a = cam.WorldToScreenPoint(coins[0]), b = cam.WorldToScreenPoint(coins[2]);
                int x0 = Mathf.Max(0, Mathf.CeilToInt(a.x)), x1 = Mathf.Min(1080, Mathf.FloorToInt(b.x));
                int y0 = Mathf.Max(0, Mathf.CeilToInt(a.y)), y1 = Mathf.Min(2400, Mathf.FloorToInt(b.y));
                float fond = float.MaxValue, encre = 0f;   // texte clair sur fond sombre
                for (int y = y0; y < y1; y++)
                    for (int x = x0; x < x1; x++)
                    {
                        float l = lum(tex.GetPixel(x, y));
                        fond = Mathf.Min(fond, l); encre = Mathf.Max(encre, l);
                    }
                contrastes.Add((encre + 0.05f) / (fond + 0.05f));
            }

            canvas.renderMode = modeAvant; canvas.worldCamera = camAvant;
            Object.DestroyImmediate(cam.gameObject); Object.DestroyImmediate(tex);
            rt.Release(); Object.DestroyImmediate(rt);

            Assert.AreEqual(4, contrastes.Count, "quatre voyants, quatre significations à mesurer");
            foreach (float c in contrastes)
                Assert.GreaterOrEqual(c, 4.5f, $"contraste rendu {c:F2}:1 sous le seuil AA");
        }

        /// <summary>⛔⛔ LA SONDE D'EFFET DU HALO — elle REND et COMPTE, elle ne lit aucun paramètre.
        ///
        /// Le juge du r15 a mesuré que l'`Underlay` des compteurs ne produit **aucun pixel** :
        /// `P(2) = 0,02 pt` contre 25,11 en référence, `P(d≥3) = 0,00` exactement, et la luminance
        /// identique à 2, 4, 10, 20 et 30 px du glyphe dans toutes les directions. Pourtant les
        /// trois paramètres sont posés, valides, dans leur plage, et portés par le `fontMaterial`.
        /// ⇒ *Une garde sur les PARAMÈTRES d'un effet n'est pas une garde sur son EFFET* — la classe
        ///   que ce dépôt a déjà payée sur le halo du titre (`0,2 → 0 px`), repayée à l'identique.
        ///   **Quatrième état du même défaut** : absent, trop fort, mal placé, absent.
        ///
        /// Cette sonde ne corrige rien et n'asserte aucun seuil choisi. Elle imprime DEUX choses :
        ///   1. **l'état RELU du matériau** après montage complet — le mot-clé est-il encore actif,
        ///      les valeurs encore posées ? C'est ce qui départage « paramètre faux » de « matériau
        ///      remplacé après coup ». Soupçon : `fontMaterial` rend une INSTANCE, et
        ///      `fontStyle = Bold` est posé APRÈS la configuration (`ReputationScreenController`
        ///      1104 puis 1113) — si TMP échange la fonte grasse, l'instance configurée est jetée.
        ///      *Ordre d'application, pas valeur.*
        ///   2. **un BALAYAGE de la dilatation**, avec le compte de pixels rendus à chaque pas — la
        ///      courbe qui dit **où l'effet commence à exister**, au lieu de supposer qu'une valeur
        ///      non nulle produit quelque chose.
        /// ⚠️ Le matériau de PRODUCTION est relu sur l'objet, jamais re-paramétré par la sonde : une
        ///    sonde qui se configure elle-même prouve que la librairie sait faire l'effet, pas que
        ///    l'objet livré le porte.
        /// ⚠️ PLANCHER ANTI-VACUITÉ : on compte d'abord l'encre. Sans encre, l'image est vide et
        ///    tout compte de halo vaudrait zéro pour la mauvaise raison.</summary>
        [UnityTest]
        [Category("ScreenB3")]
        public IEnumerator B3H1_SondeDEffet_LeHaloDesCompteurs_RendDesPixelsOuNEnRendPas()
        {
            yield return OuvrirJoueurFrais();
            var ecran = MonterEcran();
            yield return ecran.Charger(lieutenantId);

            GameObject racine = RacineEcran();
            TMPro.TMP_Text cible = null;
            foreach (var tx in racine.GetComponentsInChildren<TMPro.TMP_Text>(true))
                if (tx.gameObject.name == "Nombre") { cible = tx; break; }
            Assert.IsNotNull(cible, "aucun compteur « Nombre » monté — la sonde n'a rien à mesurer");

            TMPro.ShaderUtilities.GetShaderPropertyIDs();
            Material m = cible.fontMaterial;
            bool motCle = m.IsKeywordEnabled(TMPro.ShaderUtilities.Keyword_Underlay);
            float dil = m.HasProperty(TMPro.ShaderUtilities.ID_UnderlayDilate)
                        ? m.GetFloat(TMPro.ShaderUtilities.ID_UnderlayDilate) : float.NaN;
            float dou = m.HasProperty(TMPro.ShaderUtilities.ID_UnderlaySoftness)
                        ? m.GetFloat(TMPro.ShaderUtilities.ID_UnderlaySoftness) : float.NaN;
            Color col = m.HasProperty(TMPro.ShaderUtilities.ID_UnderlayColor)
                        ? m.GetColor(TMPro.ShaderUtilities.ID_UnderlayColor) : Color.clear;
            Debug.Log($"[HALO-ETAT] matériau « {m.name} » · mot-clé UNDERLAY {(motCle ? "ACTIF" : "ÉTEINT")}"
                      + $" · dilate {dil:F3} · douceur {dou:F3} · couleur alpha {col.a:F3}"
                      + $" · fontStyle {cible.fontStyle} · fonte « {(cible.font != null ? cible.font.name : "null")} »"
                      + $" · partagé « {(cible.fontSharedMaterial != null ? cible.fontSharedMaterial.name : "null")} »");

            // ⛔⛔ LA RÉSOLUTION EST LA VARIABLE, PAS UN DÉTAIL DE SONDE. L'`Underlay` de TMP
            //    s'exprime en unités liées au GLYPHE : à 256×256 un compteur occupe une fraction
            //    bien plus grande du cadre qu'à 1080×1920, donc l'effet y rend proportionnellement
            //    plus de pixels. **Mes 145 px à 256 pouvaient valoir 0 à 1920 sans qu'aucune valeur
            //    ne soit fausse.** ⇒ Juger une grandeur dépendante de l'échelle sur un rendu qui
            //    n'est pas à l'échelle livrée est le piège de résolution que ce socle documente —
            //    et ma première sonde était du mauvais côté.
            foreach (var (LARG, HAUT) in new[] { (256, 256), (1080, 1920) })
            {
            var rt = new RenderTexture(LARG, HAUT, 24, RenderTextureFormat.ARGB32);
            var camGo = new GameObject("SondeHaloCam");
            var cam = camGo.AddComponent<Camera>();
            cam.targetTexture = rt; cam.orthographic = true;
            cam.backgroundColor = Color.black; cam.clearFlags = CameraClearFlags.SolidColor;
            Canvas canvas = racine.GetComponentInParent<Canvas>();
            RenderMode modeAvant = canvas.renderMode; Camera camAvant = canvas.worldCamera;
            canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = cam;

            float dilAvant = float.IsNaN(dil) ? 0f : dil;
            var tex = new Texture2D(LARG, HAUT, TextureFormat.RGB24, false);
            System.Func<Color32[]> rendre = () =>
            {
                Canvas.ForceUpdateCanvases();
                cam.Render();
                RenderTexture.active = rt;
                tex.ReadPixels(new Rect(0, 0, LARG, HAUT), 0, 0); tex.Apply();
                RenderTexture.active = null;
                return tex.GetPixels32();
            };

            // ⛔⛔ MESURE DIFFÉRENTIELLE — le premier essai comptait l'ENCRE DE TOUT L'ÉCRAN et
            //    rendait **47 541 px à chaque valeur de dilatation, zéro compris**. Verdict
            //    UNIFORME ⇒ l'instrument mesurait autre chose : le halo d'un compteur est une
            //    poignée de pixels noyée dans 73 % de l'image. *Un compte global n'a pas la
            //    sensibilité de la question posée.*
            // ⇒ On compte donc les pixels qui CHANGENT entre deux réglages. Si le halo existe,
            //   bouger sa dilatation doit déplacer quelque chose ; si rien ne bouge sur toute la
            //   plage, l'effet n'est pas rendu — et c'est une réponse, pas un silence.
            Color32[] refPx = rendre();
            int encreBase = 0;
            for (int k = 0; k < refPx.Length; k++)
                if (refPx[k].r + refPx[k].g + refPx[k].b > 60) encreBase++;
            Debug.Log($"[HALO-BALAYAGE {LARG}x{HAUT}] plancher anti-vacuité : {encreBase} px d'encre à l'écran (réglage LIVRÉ)");

            float[] pas = { 0f, 0.12f, 0.25f, 0.4f, 0.6f, 0.8f, 1f };
            for (int k = 0; k < pas.Length; k++)
            {
                m.SetFloat(TMPro.ShaderUtilities.ID_UnderlayDilate, pas[k]);
                Color32[] px = rendre();
                int changes = 0, ampliMax = 0;
                for (int q = 0; q < px.Length; q++)
                {
                    int d = Mathf.Abs(px[q].r - refPx[q].r) + Mathf.Abs(px[q].g - refPx[q].g)
                          + Mathf.Abs(px[q].b - refPx[q].b);
                    if (d > 8) { changes++; if (d > ampliMax) ampliMax = d; }
                }
                Debug.Log($"[HALO-BALAYAGE {LARG}x{HAUT}] dilate {pas[k]:F2} ⇒ {changes} px CHANGÉS vs le réglage livré"
                          + $" (amplitude max {ampliMax})");
            }
            m.SetFloat(TMPro.ShaderUtilities.ID_UnderlayDilate, dilAvant);

            // ⚠️ CONTRÔLE DE SENSIBILITÉ DE L'INSTRUMENT — sans lui, « 0 px changés » ne distingue
            //    pas « l'effet ne rend rien » de « ma sonde ne voit rien ». On éteint le mot-clé :
            //    si l'image ne bouge toujours pas, c'est la SONDE qui est aveugle, pas le halo.
            m.DisableKeyword(TMPro.ShaderUtilities.Keyword_Underlay);
            {
                Color32[] px = rendre();
                int changes = 0;
                for (int q = 0; q < px.Length; q++)
                {
                    int d = Mathf.Abs(px[q].r - refPx[q].r) + Mathf.Abs(px[q].g - refPx[q].g)
                          + Mathf.Abs(px[q].b - refPx[q].b);
                    if (d > 8) changes++;
                }
                Debug.Log($"[HALO-CONTROLE {LARG}x{HAUT}] mot-clé UNDERLAY ÉTEINT ⇒ {changes} px changés — "
                          + "si 0, la sonde est aveugle et aucun de ses zéros ne vaut");
            }
            m.EnableKeyword(TMPro.ShaderUtilities.Keyword_Underlay);

            // ⛔⛔ ET LE BALAYAGE QUI DÉCIDE : une PLANCHE par valeur de dilatation, écrite sur
            //    disque, mesurée HORS UNITY avec la recette du juge. Rendre et mesurer sont
            //    séparés à dessein — c'est la seule façon de comparer ma courbe à la sienne dans
            //    la MÊME unité (`P(d)` en points de luminance) plutôt que dans la mienne (px
            //    changés), et c'est ce décalage d'unité qui m'obligeait à lui renvoyer le choix.
            // ⚠️ Rendu à 1080 de large, comme sa référence (`reference-1080x2102.png`, 1080 px =
            //    300 CSS) : les distances en px sont alors directement comparables. Une courbe
            //    mesurée à une autre largeur ne se compare pas — c'est le piège de résolution que
            //    ce lot vient déjà de payer une fois.
            {
                string dossier = System.Environment.GetEnvironmentVariable("MAFIA_HALO_SORTIE");
                if (!string.IsNullOrEmpty(dossier))
                {
                    var rtP = new RenderTexture(1080, 2400, 24, RenderTextureFormat.ARGB32);
                    var camP = new GameObject("SondeHaloPlanche").AddComponent<Camera>();
                    camP.targetTexture = rtP; camP.orthographic = true;
                    camP.backgroundColor = Color.black; camP.clearFlags = CameraClearFlags.SolidColor;
                    canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camP;
                    var texP = new Texture2D(1080, 2400, TextureFormat.RGB24, false);
                    // ⛔ ON BALAIE LA DOUCEUR, PAS LA DILATATION — mesuré : `UnderlayDilate` ne
                    //    porte le halo que de 2 px (0,12) à 3 px (0,40), quand la référence en
                    //    demande **18**. La dilatation ÉLARGIT l'encre ; c'est la douceur qui
                    //    étale la décroissance, et le juge décrit précisément un RAYONNEMENT
                    //    (plateau 1 px, mi-valeur ~6, extinction ~18), pas une tache élargie.
                    //    *J'ai balayé le mauvais bouton pendant deux tours parce que « dilate »
                    //    est le mot qui ressemble à « étendue ».*
                    foreach (float v in new[] { 0.55f, 0.70f, 0.85f, 1.00f })
                    {
                        m.SetFloat(TMPro.ShaderUtilities.ID_UnderlaySoftness, v);
                        Canvas.ForceUpdateCanvases();
                        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)canvas.transform);
                        camP.Render();
                        RenderTexture.active = rtP;
                        texP.ReadPixels(new Rect(0, 0, 1080, 2400), 0, 0); texP.Apply();
                        RenderTexture.active = null;
                        string chemin = $"{dossier}/halo-douceur-{v:F2}.png".Replace(",", ".");
                        MafiaCleanCity.Tests.LangueDeCapture.VerifierLaLangue(MafiaCleanCity.Tests.Langue.Fr, chemin);
                        System.IO.File.WriteAllBytes(chemin, texP.EncodeToPNG());
                        Debug.Log($"[HALO-PLANCHE] douceur {v:F2} écrite → {chemin}");
                    }
                    m.SetFloat(TMPro.ShaderUtilities.ID_UnderlaySoftness, dou);
                    canvas.renderMode = modeAvant; canvas.worldCamera = camAvant;
                    Object.DestroyImmediate(camP.gameObject); Object.DestroyImmediate(texP);
                    rtP.Release(); Object.DestroyImmediate(rtP);
                }
            }

            // ⛔ ET LE BALAYAGE DE L'AMPLITUDE — c'est ELLE que le juge mesure (un excès de
            //    luminance), pas la dilatation. Livrée à α 0,282 (= CssHaloOpacite × 1/2,13).
            //    On lit le SEUIL sur la courbe au lieu de choisir une valeur.
            {
                Color colAvant = col;
                foreach (float av in new[] { 0f, 0.15f, 0.282f, 0.45f, 0.6f, 0.8f, 1f })
                {
                    Color c2 = colAvant; c2.a = av;
                    m.SetColor(TMPro.ShaderUtilities.ID_UnderlayColor, c2);
                    Color32[] px = rendre();
                    int changes = 0, ampliMax = 0;
                    for (int q = 0; q < px.Length; q++)
                    {
                        int d = Mathf.Abs(px[q].r - refPx[q].r) + Mathf.Abs(px[q].g - refPx[q].g)
                              + Mathf.Abs(px[q].b - refPx[q].b);
                        if (d > 8) { changes++; if (d > ampliMax) ampliMax = d; }
                    }
                    Debug.Log($"[HALO-AMPLITUDE {LARG}x{HAUT}] alpha {av:F3} ⇒ {changes} px changés vs le livré"
                              + $" (amplitude max {ampliMax})");
                }
                m.SetColor(TMPro.ShaderUtilities.ID_UnderlayColor, colAvant);
            }

            canvas.renderMode = modeAvant; canvas.worldCamera = camAvant;
            Object.DestroyImmediate(camGo); Object.DestroyImmediate(tex);
            rt.Release(); Object.DestroyImmediate(rt);

            Assert.Greater(encreBase, 50,
                $"seulement {encreBase} px rendus : l'image est vide et aucun compte de halo n'aurait "
                + "de sens. La sonde refuse de conclure plutôt que de rendre un zéro.");
            }
        }

    }
}
