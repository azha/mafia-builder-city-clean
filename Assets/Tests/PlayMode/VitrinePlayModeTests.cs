using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using TMPro;
using MafiaCleanCity.Economy.Shop;
using MafiaCleanCity.Shell;
using MafiaCleanCity.Theme;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.CityMap.Tests
{
    // ㉓ LA VITRINE — les cinq A et trois B du juge groupé du 07/10 (`Tools/juge-visuel/compte/r-groupe-2026-10-07/rapport.md`), décisions de f2 du 08/10 (une seule monnaie, les Marks : la maquette re-rendue,
    // atelier 7159e54 ; « bande basse sans voix », TD-823). HORS RÉSEAU : le catalogue est FABRIQUÉ (les neuf SKU du canon, `iap_catalogue.md` §2.1).
    //   V1  les DESSINS, purs : un motif par article (kind, identifiant), la pile par rang (1/3/5/8 épaisseurs, pas 5,5/5,5/5,0/4,2), le chiffre de la clé
    //   V2  GARDE DE SOURCE : le contrôleur passe par la pile (EnteteDEcran.PoserLaPile), les dessins (VitrinePictogrammes.Dessiner), la bande de voix (PiedDEcran.BandeDeVoix), le défilement indiqué ;
    //       plus de disque unique (A3) ni AUCUN bouton (la carte est l'article) ; l'alternative typed-confirm du canon est ouverte par l'appui court
    //   V3  EFFET, sur un catalogue fabriqué (solde 100, une possession) : A1 deux cartes par rangée, chacune moins large que la moitié de l'écran et de même largeur ; A2 une plaque teintée (≠ fond de page) ;
    //       A3 des dessins qui DIFFÈRENT (la pile de 3 500 plus haute que celle de 100 ; la clé porte son chiffre ; la plaque porte ses couleurs) ; A4 la bande basse en PIED, sans voix ; B1 les deux intitulés ;
    //       B2 le médaillon de bonus hors mise en page ; B3 le comptoir : enseigne et solde dans la MÊME ligne, l'enseigne à gauche ; l'article possédé : ACQUIS et plus de prix ; l'article hors d'atteinte :
    //       sa raison en rouge et pas de geste ; l'article à portée : la carte est le geste, un APPUI LONG (décision de f2, 08/10) — un appui court n'achète rien, la vitre qui glisse lâche l'appui ;
    //       l'alternative par SAISIE (canon global_conventions_core.md:135, f2 08/10) : absente au repos, ouverte par l'appui court, seul le mot-clé achète ;
    //       la bande basse SANS cadre rond de portrait (décision de f2, 08/10). V3 INJECTE les quatre SKU à effet : la production n'en a aucun.
    //   V4  (design vitrine D1/D4) la production ne VEND rien : derrière la vitre, « Bientôt », Wexler muet ; contrôle positif par injection d'un SKU
    //   V5  (design vitrine D2) un seul nom par carte : le `display_name` servi n'est que le repli de `boutique.sku.*`
    //   V6  l'achat (audit A-5-1) : la clé émise est un UUID v4, le refus se montre et s'efface, jamais deux envois en vol
    //   V7  l'achat : un 200 tient même si la relecture échoue, un 200 `{}` n'est pas un reçu, un 401 dit la connexion expirée
    [Category("EcranVitrine")]
    public class VitrinePlayModeTests
    {
        [TearDown] public void OublierLeCatalogue() => MafiaCleanCity.I18n.I18nCatalog.Oublier();

        private static (int, int, int) Trio(Color c) { Color32 k = c; return (k.r, k.g, k.b); }
        private static string Source(params string[] chemin) => File.ReadAllText(Path.Combine(Application.dataPath, "Scripts", Path.Combine(chemin)));

        [Test]
        public void V1_LesDessins_UnMotifParArticle_LaPileParRang_LeChiffreDeLaCle()
        {
            Assert.AreEqual(VitrinePictogrammes.Motif.Pieces, VitrinePictogrammes.MotifDe("MARKS_PACK", "marks_pack_small"));
            Assert.AreEqual(VitrinePictogrammes.Motif.Enveloppe, VitrinePictogrammes.MotifDe("SUPPORT", "support_pack"));
            Assert.AreEqual(VitrinePictogrammes.Motif.Cle, VitrinePictogrammes.MotifDe("SAVE_SLOT", "save_slot_2"));
            Assert.AreEqual(VitrinePictogrammes.Motif.Tableau, VitrinePictogrammes.MotifDe("COSMETIC", "cosm_dashboard_theme_1"));
            Assert.AreEqual(VitrinePictogrammes.Motif.Couleurs, VitrinePictogrammes.MotifDe("COSMETIC", "cosm_callsign_color"));
            Assert.AreEqual(VitrinePictogrammes.Motif.Couleurs, VitrinePictogrammes.MotifDe("COSMETIC", null), "un identifiant absent ne jette pas");
            CollectionAssert.AreEqual(new[] { 1, 3, 5, 8, 8 }, new[] { 0, 1, 2, 3, 7 }.Select(VitrinePictogrammes.EpaisseursDeLaPile).ToArray(), "les tranches des quatre SVG du cadre 99");
            CollectionAssert.AreEqual(new[] { 5.5f, 5.5f, 5.0f, 4.2f }, new[] { 0, 1, 2, 3 }.Select(VitrinePictogrammes.PasDeLaPile).ToArray());
            Assert.AreEqual("2", VitrinePictogrammes.ChiffreDe("save_slot_2"));
            Assert.AreEqual("12", VitrinePictogrammes.ChiffreDe("save_slot_12"));
            Assert.AreEqual("", VitrinePictogrammes.ChiffreDe("support_pack"), "aucun chiffre servi : rien d'inventé");
            Assert.AreEqual("", VitrinePictogrammes.ChiffreDe(null));
        }

        [Test]
        public void V2_Garde_LeControleurPasseParLesGabarits_PlusDeDisqueUniqueNiDeBoutonAcheter()
        {
            string s = Source("Economy", "Shop", "ShopScreenController.cs");
            // Le décor de scène (CLIENT-2, 08/10) : le HAUT de la pile est la bande de scène (ReserverLaBande, §5.6 du design), plus TopInsetPx.
            StringAssert.Contains("EnteteDEcran.PoserLaPile(gameObject, 0, (int)ShellChrome.BottomInsetPx)", s, "la racine est la pile du gabarit");
            StringAssert.Contains("DecorDeScene.ReserverLaBande(", s, "la racine est la pile du gabarit : son haut est sous la bande de scène");
            StringAssert.Contains("VitrinePictogrammes.Dessiner(art.transform, VitrinePictogrammes.MotifDe(s.kind, s.sku_id)", s, "A3 : un dessin par article");
            StringAssert.Contains("PiedDEcran.BandeDeVoix(transform, Px, Socle, Rebord)", s, "A4 : la bande basse `.voix`, par le gabarit");
            StringAssert.Contains("ListeDefilante.Indiquer(defil, VitreBas)", s, "cause 7 : le défilement est indiqué");
            StringAssert.Contains("Lib(\"Les extras — payés en Marks\")", s, "B1 : l'intitulé qui dit par quoi on paie");
            StringAssert.Contains("Lib(\"Les Marks — payés au magasin\")", s);
            StringAssert.DoesNotContain("RadialDisc((int)Px(11f)", s, "A3 : plus le même disque pour tous les produits");
            // « ACHETER » est désormais le MOT-CLÉ de la saisie (canon typed-confirm, f2 08/10), pas un bouton : la garde devient structurelle.
            StringAssert.DoesNotContain("AddComponent<Button>", s, "la maquette ne dessine aucun bouton : la carte est l'article");
            StringAssert.Contains("appui.OnShortTap += () => OuvrirLaSaisie(carte, skuId)", s, "canon : l'alternative typed-confirm, ouverte par un appui court");
            StringAssert.Contains("art.AddComponent<LongPressButton>()", s, "décision de f2 (08/10) : l'achat se prend d'un appui LONG");
            StringAssert.DoesNotContain("art.AddComponent<Button>()", s, "plus d'achat en un seul appui");
            StringAssert.Contains("if (buste == null) return;", s, "jamais un rond vide : le portrait ne se pose qu'avec son buste (f2 08/10, juge 22/12 23-A1)");
            // design vitrine : la liste des SKU à effet n'est posée que deux fois (déclaration, couture des tests) — `Charger` ne l'ouvre pas, ce que V4 ne voit pas.
            StringAssert.Contains("private ICollection<string> avecEffetCourant = SkusAvecEffet;", s, "par défaut, la liste de production");
            string code = System.Text.RegularExpressions.Regex.Replace(s, @"/\*[\s\S]*?\*/|//[^\n]*", "");
            Assert.AreEqual(2, System.Text.RegularExpressions.Regex.Matches(code, @"\bavecEffetCourant\s*(?:\?\?)?=(?![=>])").Count, "affectations de la liste courante : la déclaration et la couture");
            string p = Source("ShellContracts", "PiedDEcran.cs");
            StringAssert.Contains("public static GameObject BandeDeVoix(Transform parent, System.Func<float, float> px, Color plaque, Color filet)", p);
        }

        private GameObject canvasGo;

        private static SkuDto Sku(string id, string kind, int prixMarks = 0, int donne = 0, int bonus = 0, string produit = null) =>
            new SkuDto { sku_id = id, display_name = id, kind = kind, price_marks = prixMarks, marks_granted = donne, bonus_pct = bonus, price_store_product_id = produit };

        /// <summary>Les neuf SKU du canon, dans l'ordre servi (`IAP_SKU_CATALOGUE`) : les liasses d'abord — l'écran les RANGE (extras, puis caisse).</summary>
        private static SkuDto[] CatalogueFabrique() => new[]
        {
            Sku("marks_pack_small", "MARKS_PACK", donne: 100, produit: "marks_100"),
            Sku("marks_pack_med", "MARKS_PACK", donne: 600, bonus: 20, produit: "marks_600"),
            Sku("marks_pack_large", "MARKS_PACK", donne: 1400, bonus: 40, produit: "marks_1400"),
            Sku("marks_pack_xl", "MARKS_PACK", donne: 3500, bonus: 75, produit: "marks_3500"),
            Sku("cosm_callsign_color", "COSMETIC", prixMarks: 50),
            Sku("cosm_dashboard_theme_1", "COSMETIC", prixMarks: 80),
            Sku("save_slot_2", "SAVE_SLOT", prixMarks: 100),
            Sku("save_slot_3", "SAVE_SLOT", prixMarks: 200),
            Sku("support_pack", "SUPPORT", donne: 500, produit: "support"),
        };

        private static readonly string[] LesExtras = { "cosm_callsign_color", "cosm_dashboard_theme_1", "save_slot_2", "save_slot_3" };
        private static readonly string[] LaPlaqueSeule = { "cosm_callsign_color" };

        [UnityTest]
        public IEnumerator V3_LEffet_SurUnCatalogueFabrique()
        {
            canvasGo = new GameObject("CanvasVitrine", typeof(RectTransform), typeof(Canvas));
            canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var hote = new GameObject("Vitrine", typeof(RectTransform));
            hote.transform.SetParent(canvasGo.transform, false);
            RectTransform hrt = (RectTransform)hote.transform;
            hrt.anchorMin = hrt.anchorMax = new Vector2(0.5f, 0.5f);
            hrt.sizeDelta = new Vector2(1280f, 2560f);   // 300 px CSS = 1280 u : l'échelle du contrôleur
            ShopScreenController ecran = hote.AddComponent<ShopScreenController>();
            try
            {
                yield return null;
                ecran.RendrePourTest(CatalogueFabrique(), 100, new[] { "cosm_callsign_color" }, LesExtras);
                yield return null; yield return null;
                Canvas.ForceUpdateCanvases();
                LayoutRebuilder.ForceRebuildLayoutImmediate(hrt);
                yield return null;
                Canvas.ForceUpdateCanvases();

                // B3 — le comptoir : premier élément de la pile, enseigne à gauche et solde à droite dans la même ligne
                Transform comptoir = hote.transform.Find("Comptoir");
                Assert.IsNotNull(comptoir, "le comptoir existe");
                // Le décor de scène (CLIENT-2, 08/10) est le PREMIER enfant de l'écran, HORS mise en page (ignoreLayout) : « en tête de la
                // pile » se lit donc parmi les enfants que la pile empile — le premier d'entre eux est le comptoir.
                Transform premierEmpile = hote.transform.Cast<Transform>()
                    .FirstOrDefault(c => c.gameObject.activeSelf && !(c.GetComponent<LayoutElement>()?.ignoreLayout ?? false));
                Assert.AreSame(comptoir, premierEmpile, "en tête de la pile");
                RectTransform titre = (RectTransform)comptoir.Find("Titre"), solde = (RectTransform)comptoir.Find("Solde");
                Assert.AreEqual("LA VITRINE", titre.GetComponent<TextMeshProUGUI>().text);
                Assert.AreEqual(DesignTokens.Current.hudSerifFont, titre.GetComponent<TextMeshProUGUI>().font, "l'enseigne en serif");
                Assert.Greater(solde.position.x, titre.position.x, "le solde à DROITE de l'enseigne");
                Assert.AreEqual(titre.position.y, solde.position.y, 1280f / 300f * 6f, "sur la MÊME ligne (± 6 px CSS)");
                Assert.Greater(titre.rect.width, solde.rect.width, "l'enseigne pousse la pastille au bord : la pastille épouse son montant");
                Assert.AreEqual("100", solde.Find("Montant").GetComponent<TextMeshProUGUI>().text, "le nombre en grand (23-C1)");
                Assert.AreEqual("MARKS", solde.Find("Unite").GetComponent<TextMeshProUGUI>().text, "l'unité petite, celle du gabarit servi");
                Assert.IsNotNull(solde.Find("Jeton"), "la pièce dessinée dans la pastille");
                Assert.IsNotNull(comptoir.Find("Filet"), "le filet de laiton");

                // A4 — la bande basse en pied, sans voix
                Transform bas = hote.transform.Find("Bas");
                Assert.IsNotNull(bas, "la bande basse existe");
                Assert.AreEqual(hote.transform.childCount - 1, bas.GetSiblingIndex(), "en PIED de la pile");
                Assert.AreEqual(Trio(DesignTokens.Current.nightSocle), Trio(bas.GetComponent<Image>().color), "la plaque `.voix` (#12100e, par le jeton nightSocle)");
                Assert.IsNotNull(bas.Find("Filet"));
                Assert.IsNotNull(bas.Find("Portrait/Buste")?.GetComponent<Image>()?.sprite, "23-A1 : le portrait, et jamais un rond vide");
                Transform voix = bas.Find("Voix");
                Assert.IsNotNull(voix);
                // TD-823 (lot voix, 11/11) : la bande PORTE maintenant la voix de Wexler — nom, rôle, UNE réplique. L'assertion d'avant (« SANS voix : 0 texte »)
                // était restée ; mesuré au créneau du 12/11 : 3 textes. Leur CONTENU est gardé par le test d'effet de TD-823, ici seulement leur nombre.
                Assert.AreEqual(3, voix.GetComponentsInChildren<TextMeshProUGUI>(false).Count(t => t.gameObject.activeInHierarchy && !string.IsNullOrEmpty(t.text) && t.name != "Note"),
                                "la voix : un nom, un rôle, une réplique — ni plus (deux répliques), ni moins");
                Assert.IsFalse(voix.Find("Terminal").gameObject.activeSelf, "la note de l'état terminal ne se montre qu'à zéro Mark");

                // B1 — les deux intitulés, dans l'ordre de la maquette (les extras ouvrent l'écran)
                Transform etageres = hote.transform.Find("Defilement/Etageres");
                Assert.IsNotNull(etageres);
                string[] intitules = etageres.GetComponentsInChildren<TextMeshProUGUI>(true).Where(t => t.name == "Titre").Select(t => t.text).ToArray();
                CollectionAssert.AreEqual(new[] { "Les extras — payés en Marks", "Les Marks — payés au magasin" }, intitules, "B1 : la règle de paiement est écrite, extras d'abord");

                // A1 — la grille : deux cartes par rangée, chacune moins large que la moitié de l'écran, de même largeur ; cinq rangées (2 + 2 + le soutien)
                HorizontalLayoutGroup[] rangees = etageres.GetComponentsInChildren<HorizontalLayoutGroup>(true).Where(h => h.name == "Rangee").ToArray();
                Assert.AreEqual(5, rangees.Length, "4 extras → 2 rangées, 4 liasses → 2 rangées, le soutien → 1 planche large");
                RectTransform premiere = (RectTransform)rangees[0].transform;
                var cartes = Enumerable.Range(0, premiere.childCount).Select(i => (RectTransform)premiere.GetChild(i)).Where(c => c.name.StartsWith("Sku_")).ToArray();
                Assert.AreEqual(2, cartes.Length, "deux cartes dans la première rangée");
                Assert.Less(cartes[0].rect.width, 0.5f * hrt.rect.width, "A1 : la carte tient dans une colonne (le juge mesurait 93,5 % de la largeur)");
                Assert.Greater(cartes[0].rect.width, 0.4f * hrt.rect.width, "et pas moins qu'une demi-largeur moins les marges (44,8 % dans la maquette)");
                Assert.AreEqual(cartes[0].rect.width, cartes[1].rect.width, 1f, "les deux colonnes sont égales");
                Assert.AreEqual(cartes[0].rect.height, cartes[1].rect.height, 1f, "une rangée a UNE hauteur (grille CSS)");
                RectTransform large = (RectTransform)rangees[4].transform;
                Assert.AreEqual(1, Enumerable.Range(0, large.childCount).Count(i => large.GetChild(i).name.StartsWith("Sku_")), "le soutien seul sur sa planche large");

                // A2 — la carte est une plaque teintée, pas le fond de page
                Image plaque = cartes[0].GetComponent<Image>();
                Assert.IsNotNull(plaque.sprite, "un fond arrondi, pas un filet");
                Assert.AreNotEqual(Trio(DesignTokens.Current.surfaceBase), Trio(plaque.color), "A2 : la médiane intérieure n'est plus celle du fond de page");
                Assert.AreNotEqual((13, 13, 13), Trio(plaque.color));
                Assert.IsNotNull(cartes[0].Find("Bord"), "le bord fin de la plaque");

                // A3 — des dessins qui diffèrent
                Transform petite = etageres.Find("Etagere/Planche/Rangee/Sku_marks_pack_small") ?? Trouver(etageres, "Sku_marks_pack_small");
                Transform grosse = Trouver(etageres, "Sku_marks_pack_xl");
                int facesPetite = petite.Find("Dessin").GetComponentsInChildren<Image>(true).Count(i => i.name.StartsWith("Face"));
                int facesGrosse = grosse.Find("Dessin").GetComponentsInChildren<Image>(true).Count(i => i.name.StartsWith("Face"));
                Assert.AreEqual(2, facesPetite, "100 Marks : une pièce (deux faces)");
                Assert.AreEqual(9, facesGrosse, "3 500 Marks : huit épaisseurs (neuf faces)");
                Transform cle = Trouver(etageres, "Sku_save_slot_2");
                Assert.AreEqual("2", cle.Find("Dessin/Chiffre").GetComponent<TextMeshProUGUI>().text, "la clé porte le chiffre de l'identifiant servi");
                Assert.IsNotNull(Trouver(etageres, "Sku_cosm_callsign_color").Find("Dessin/Rouge"), "la plaque aux couleurs");
                Assert.IsNotNull(Trouver(etageres, "Sku_cosm_dashboard_theme_1").Find("Dessin/Halo"), "le tableau de bord au sodium");
                Assert.IsNotNull(Trouver(etageres, "Sku_support_pack").Find("Dessin/Sceau"), "l'enveloppe scellée");

                // B2 — le médaillon de bonus, collé dans l'angle, hors mise en page
                Transform medaillon = Trouver(etageres, "Sku_marks_pack_med").Find("Bonus");
                Assert.IsNotNull(medaillon, "B2 : le médaillon de la liasse de 600");
                Assert.IsTrue(medaillon.GetComponent<LayoutElement>().ignoreLayout, "hors du flux : une étiquette collée dans l'angle");
                Assert.AreEqual(Trio(DesignTokens.Current.hudMoneyUnderlineGold), Trio(medaillon.GetComponent<Image>().color), "plaque OR");
                StringAssert.Contains("20", medaillon.GetComponentInChildren<TextMeshProUGUI>().text);
                Assert.IsNull(petite.Find("Bonus"), "la liasse de base n'a pas de bonus");

                // les états : possédé, hors d'atteinte, à portée, derrière la vitre
                Transform possede = Trouver(etageres, "Sku_cosm_callsign_color");
                Assert.IsNotNull(possede.Find("Acquis"), "ACQUIS en étiquette d'angle");
                Assert.IsNull(possede.Find("Etiquette"), "plus d'étiquette de prix sur un article possédé (cadre 100)");
                Assert.AreEqual(0.62f, possede.GetComponent<CanvasGroup>().alpha, 0.001f, "`.art.pris`");
                Assert.IsNull(possede.GetComponent<LongPressButton>(), "rien à acheter");
                Transform hors = Trouver(etageres, "Sku_save_slot_3");
                Assert.IsNotNull(hors.Find("Etiquette"));
                Assert.AreEqual("pas assez de Marks", hors.Find("Manque").GetComponent<TextMeshProUGUI>().text, "la raison, celle que le back sert (table 69)");
                Assert.IsNull(hors.GetComponent<LongPressButton>(), "hors d'atteinte : aucun geste");
                Transform aPortee = Trouver(etageres, "Sku_cosm_dashboard_theme_1");
                LongPressButton appui = aPortee.GetComponent<LongPressButton>();
                Assert.IsNotNull(appui, "à portée : la carte est le geste — un APPUI LONG (décision de f2, 08/10)");
                Assert.IsNull(aPortee.GetComponent<Button>(), "plus d'achat en un seul appui");
                Assert.AreEqual(UiTimingTunables.DestructiveLongpressMs, appui.RequiredHoldMs, "le geste maison des actions irréversibles : 1 000 ms");
                Assert.IsNull(aPortee.Find("Saisie"), "au repos, aucun élément neuf : la saisie n'est pas visible");
                appui.SimulateShortTap();
                Assert.AreEqual(0, ecran.AchatsDemandes, "un appui COURT n'achète rien");
                // ㉓ canon (global_conventions_core.md:135, f2 08/10) : l'appui court OUVRE l'alternative typed-confirm, dans la carte
                Transform saisie = aPortee.Find("Saisie");
                Assert.IsNotNull(saisie, "l'appui court ouvre la saisie dans la carte");
                Assert.IsNotNull(saisie.GetComponent<TMP_InputField>(), "une saisie, pas un bouton");
                Assert.AreEqual((Color32)new Color32(0xef, 0xe6, 0xd4, 255), (Color32)saisie.GetComponent<Image>().color, "au style de l'étiquette de prix : le papier");
                Assert.IsNotNull(saisie.GetComponent<CanvasRenderer>(), "la plaque porte son CanvasRenderer");
                StringAssert.Contains("ACHETER", saisie.Find("Zone/Invite").GetComponent<TextMeshProUGUI>().text, "l'invite nomme le mot-clé");
                Assert.IsFalse(ecran.ConfirmerParSaisie("cosm_dashboard_theme_1", "acheté"), "un autre mot n'achète rien");
                Assert.IsFalse(ecran.ConfirmerParSaisie("cosm_dashboard_theme_1", ""), "une saisie vide n'achète rien");
                Assert.AreEqual(0, ecran.AchatsDemandes);
                appui.OnPointerDown(null);
                Assert.IsTrue(appui.IsPressing, "contrôle positif : l'appui est en cours");
                hote.transform.Find("Defilement").GetComponent<ScrollRect>().onValueChanged.Invoke(Vector2.zero);
                Assert.IsFalse(appui.IsPressing, "la vitre qui glisse LÂCHE l'appui : un glissement lent n'achète pas");
                appui.SimulateCompletedLongPress();
                Assert.AreEqual(1, ecran.AchatsDemandes, "un appui LONG abouti demande l'achat, une fois");
                Assert.IsTrue(ecran.ConfirmerParSaisie("cosm_dashboard_theme_1", " acheter "), "le mot-clé (casse et blancs ignorés) demande l'achat");
                Assert.AreEqual(2, ecran.AchatsDemandes, "la saisie passe par le MÊME chemin que l'appui long");
                Assert.IsNull(aPortee.Find("Manque"));
                Assert.AreEqual("80", aPortee.Find("Etiquette/Montant").GetComponent<TextMeshProUGUI>().text, "le prix en nombre, le jeton dit l'unité");
                Assert.AreEqual("+20\u00A0%\nde Marks\npar euro", ShopScreenController.EnTroisLignes("+20 % de Marks par euro"), "23-B1 : trois lignes");
                Assert.AreEqual("DERRIÈRE LA VITRE", petite.Find("Etiquette/Montant").GetComponent<TextMeshProUGUI>().text, "argent réel : derrière la vitre");
                Assert.AreEqual("Bientôt", petite.Find("Note").GetComponent<TextMeshProUGUI>().text);
                Assert.IsNull(petite.GetComponent<LongPressButton>());
                Assert.AreEqual(1, ecran.RendusEffectues, "le prédicat de capture a monté une fois");
            }
            finally
            {
                Object.DestroyImmediate(canvasGo);
            }
        }

        private ShopScreenController MonterLEcran(out GameObject hote)
        {
            canvasGo = new GameObject("CanvasVitrine", typeof(RectTransform), typeof(Canvas));
            canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            hote = new GameObject("Vitrine", typeof(RectTransform));
            hote.transform.SetParent(canvasGo.transform, false);
            return hote.AddComponent<ShopScreenController>();
        }

        private static void AssertDerriereLaVitre(Transform etageres, string id)
        {
            Transform carte = Trouver(etageres, "Sku_" + id);
            Assert.AreEqual("DERRIÈRE LA VITRE", carte.Find("Etiquette/Montant").GetComponent<TextMeshProUGUI>().text, id + " : pas de prix");
            Assert.AreEqual("Bientôt", carte.Find("Note").GetComponent<TextMeshProUGUI>().text, id);
            Assert.IsNull(carte.Find("Manque"), id + " : aucun refus sur ce qui ne se vend pas");
        }

        [UnityTest]
        public IEnumerator V4_LaProductionNeVendRien()
        {
            Assert.IsEmpty(ShopScreenController.SkusAvecEffet, "le premier article ajouté livre aussi la ligne de geste, design vitrine D3, et la preuve de son effet");
            ShopScreenController ecran = MonterLEcran(out GameObject hote);
            try
            {
                yield return null;
                ecran.RendrePourTest(CatalogueFabrique(), 500, new string[0]);
                yield return null;
                Transform etageres = hote.transform.Find("Defilement/Etageres");
                Assert.AreEqual(0, hote.GetComponentsInChildren<LongPressButton>(true).Length, "à 500 Marks, aucun geste d'achat");
                foreach (string id in LesExtras) AssertDerriereLaVitre(etageres, id);
                Assert.AreEqual("", ecran.RepliqueAffichee, "rien à vendre : Wexler se tait");

                // CONTRÔLE POSITIF : un SKU injecté, et lui seul, se vend
                SkuDto[] avecInconnu = CatalogueFabrique().Append(Sku("cosm_inconnu", "COSMETIC", prixMarks: 10)).ToArray();
                ecran.RendrePourTest(avecInconnu, 500, new string[0], new[] { "save_slot_2" });
                yield return null;
                LongPressButton[] appuis = hote.GetComponentsInChildren<LongPressButton>(true);
                Assert.AreEqual(1, appuis.Length, "exactement un geste d'achat");
                Assert.AreEqual("Sku_save_slot_2", appuis[0].name);
                Assert.AreEqual("100", appuis[0].transform.Find("Etiquette/Montant").GetComponent<TextMeshProUGUI>().text);
                Assert.AreEqual(ShopScreenController.RepliqueDeWexler(500, 0, 1, 1), ecran.RepliqueAffichee, "« à vendre »");
                foreach (string id in new[] { "cosm_callsign_color", "cosm_dashboard_theme_1", "save_slot_3", "cosm_inconnu" }) AssertDerriereLaVitre(etageres, id);

                // trois arguments sur la MÊME instance : de nouveau la liste de production
                ecran.RendrePourTest(avecInconnu, 500, new string[0]);
                yield return null;
                Assert.AreEqual(0, hote.GetComponentsInChildren<LongPressButton>(true).Length, "la liste injectée ne survit pas au rendu de production");

                ecran.RendrePourTest(CatalogueFabrique(), 500, new[] { "save_slot_2" });
                yield return null;
                Transform possede = Trouver(etageres, "Sku_save_slot_2");
                Assert.IsNotNull(possede.Find("Acquis"), "un article possédé reste ACQUIS");
                Assert.IsNull(possede.Find("Note"), "ni « Bientôt »");
            }
            finally
            {
                Object.DestroyImmediate(canvasGo);
            }
        }

        [UnityTest]
        public IEnumerator V5_UnSeulNomParCarte()
        {
            // `Sku()` pose `display_name = id` : le nom interne anglais doit être fabriqué ici pour pouvoir se montrer
            SkuDto place = Sku("save_slot_2", "SAVE_SLOT", prixMarks: 100);
            place.display_name = "Extra Save Slot";
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", new System.Collections.Generic.Dictionary<string, string> { { "boutique.sku.save_slot_2", "Une deuxième partie" } });
            ShopScreenController ecran = MonterLEcran(out GameObject hote);
            try
            {
                yield return null;
                ecran.RendrePourTest(new[] { place }, 500, new string[0]);
                yield return null;
                Transform carte = Trouver(hote.transform, "Sku_save_slot_2");
                Assert.AreEqual("Une deuxième partie", carte.Find("Nom").GetComponent<TextMeshProUGUI>().text);
                CollectionAssert.DoesNotContain(carte.GetComponentsInChildren<TextMeshProUGUI>(true).Select(t => t.text).ToArray(), "Extra Save Slot", "pas de nom anglais sous le nom");

                MafiaCleanCity.I18n.I18nCatalog.Oublier();
                ecran.RendrePourTest(new[] { place }, 500, new string[0]);
                yield return null;
                Assert.AreEqual("Extra Save Slot", Trouver(hote.transform, "Sku_save_slot_2").Find("Nom").GetComponent<TextMeshProUGUI>().text, "sans la clé : le repli sur ce que le back sert");
            }
            finally
            {
                Object.DestroyImmediate(canvasGo);
            }
        }

        // ═══ V6 — l'achat, transport SUBSTITUÉ (aucune requête ne part) ═══════════════════════════════════════════════

        private const string UuidV4 = "^[0-9a-f]{8}-[0-9a-f]{4}-4[0-9a-f]{3}-[89ab][0-9a-f]{3}-[0-9a-f]{12}$";

        private static (long, string)? Refus(long statut, string code) => (statut, "{\"payload\":{\"error\":{\"code\":\"" + code + "\"}}}");

        [UnityTest]
        public IEnumerator V6_Achat_CleUuidV4_RefusMontre_UnSeulEnvoiEnVol()
        {
            var cles = new System.Collections.Generic.List<string>();
            (long, string)? reponseDAchat = null;   // null : la réponse n'est pas arrivée
            string possessions = "[]";
            ShopScreenController ecran = MonterLEcran(out GameObject hote);
            try
            {
                yield return null;
                ecran.TransportPourTest = req =>
                {
                    if (req.url.EndsWith("/iap/catalogue")) return (200, "{\"payload\":{\"data\":{\"skus\":[{\"sku_id\":\"save_slot_2\",\"kind\":\"SAVE_SLOT\",\"price_marks\":100}]}}}");
                    if (req.url.EndsWith("/iap/balance")) return (200, "{\"payload\":{\"data\":{\"marks_balance\":500}}}");
                    if (req.url.EndsWith("/iap/entitlements")) return (200, "{\"payload\":{\"data\":{\"skus\":" + possessions + "}}}");
                    string cle = req.GetRequestHeader(MafiaCleanCity.ClientHttp.EnTeteIdempotence);
                    if (!cles.Contains(cle)) cles.Add(cle);   // le transport est rappelé à chaque frame : une clé = un envoi
                    return reponseDAchat;
                };
                ecran.SetToken("jeton-de-test");
                yield return Attendre(() => ecran.RendusEffectues >= 1);
                Transform refus = Trouver(hote.transform, "Refus");
                Assert.IsFalse(refus.gameObject.activeSelf, "au repos, aucun refus");

                // deux gestes avant la réponse : un seul envoi
                ecran.ConfirmerParSaisie("save_slot_2", ShopScreenController.MotCleDAchat);
                ecran.ConfirmerParSaisie("save_slot_2", ShopScreenController.MotCleDAchat);
                yield return null; yield return null; yield return null;
                Assert.AreEqual(1, cles.Count, "pas deux envois en vol");
                StringAssert.IsMatch(UuidV4, cles[0], "le back exige un UUID v4");

                int rendus = ecran.RendusEffectues;
                reponseDAchat = Refus(409, "INSUFFICIENT_MARKS");
                yield return Attendre(() => ecran.RendusEffectues > rendus && ecran.PhraseDeRefus != null);
                Assert.IsTrue(refus.gameObject.activeInHierarchy, "le refus se voit");
                Assert.AreEqual("pas assez de Marks", refus.GetComponent<TextMeshProUGUI>().text);
                Assert.IsNull(ecran.DerniereErreur, "le refus d'achat a son état à part");

                // nouvel essai : le refus s'efface, clé neuve ; 409 partagé, départagé par les possessions relues
                reponseDAchat = null;
                ecran.ConfirmerParSaisie("save_slot_2", ShopScreenController.MotCleDAchat);
                Assert.IsNull(ecran.PhraseDeRefus, "effacé au prochain essai");
                Assert.IsFalse(refus.gameObject.activeSelf);
                yield return null; yield return null;
                Assert.AreEqual(2, cles.Count, "la garde s'est relâchée");
                Assert.AreNotEqual(cles[0], cles[1]);
                possessions = "[\"save_slot_2\"]";
                reponseDAchat = Refus(409, "RESOURCE_STATE_CONFLICT");
                yield return Attendre(() => ecran.PhraseDeRefus != null);
                Assert.AreEqual("vous l’avez déjà", ecran.PhraseDeRefus);
                yield return null;   // `Destroy` est différé : sans cette frame, l'ancienne carte est encore là, devant la neuve
                Assert.IsNotNull(Trouver(hote.transform, "Sku_save_slot_2").Find("Acquis"), "possessions relues");

                // 409 sur un article non possédé, puis pas de réponse : la phrase neutre, rien de technique
                possessions = "[]";
                foreach ((long, string)? servi in new[] { Refus(409, "RESOURCE_STATE_CONFLICT"), ((long, string)?)(0, null) })
                {
                    reponseDAchat = servi;
                    ecran.ConfirmerParSaisie("save_slot_2", ShopScreenController.MotCleDAchat);
                    yield return Attendre(() => ecran.PhraseDeRefus != null);
                    Assert.AreEqual("La vitrine n'a pas confirmé l'achat.", ecran.PhraseDeRefus);
                }
            }
            finally
            {
                Object.DestroyImmediate(canvasGo);
            }
        }

        [UnityTest]
        public IEnumerator V7_Achat_RecuTenuSiLaRelectureEchoue_CorpsVideNonConfirme_Session401()
        {
            (long, string)? reponseDAchat = null;
            bool relectureRatee = false;
            ShopScreenController ecran = MonterLEcran(out GameObject hote);
            try
            {
                yield return null;
                ecran.TransportPourTest = req =>
                {
                    if (req.url.EndsWith("/items/purchase")) return reponseDAchat;
                    if (relectureRatee) return (500, "");
                    if (req.url.EndsWith("/iap/catalogue")) return (200, "{\"payload\":{\"data\":{\"skus\":[{\"sku_id\":\"save_slot_2\",\"kind\":\"SAVE_SLOT\",\"price_marks\":100}]}}}");
                    if (req.url.EndsWith("/iap/balance")) return (200, "{\"payload\":{\"data\":{\"marks_balance\":500}}}");
                    return (200, "{\"payload\":{\"data\":{\"skus\":[]}}}");
                };
                ecran.SetToken("jeton-de-test");
                yield return Attendre(() => ecran.RendusEffectues >= 1);

                // 200 puis relecture ratée : l'article payé ne reste pas en vente
                relectureRatee = true;
                reponseDAchat = (200, "{\"payload\":{\"data\":{\"sku_id\":\"save_slot_2\",\"price_marks\":100,\"marks_after\":400}}}");
                int rendus = ecran.RendusEffectues;
                ecran.ConfirmerParSaisie("save_slot_2", ShopScreenController.MotCleDAchat);
                yield return Attendre(() => ecran.RendusEffectues > rendus);
                yield return null;   // `Destroy` différé
                CollectionAssert.Contains(ecran.Possedes, "save_slot_2");
                Assert.AreEqual(400, ecran.Solde);
                Assert.IsNotNull(Trouver(hote.transform, "Sku_save_slot_2").Find("Acquis"));
                Assert.IsNull(ecran.PhraseDeRefus);

                // 200 `{}` : illisible, non confirmé, rien d'acquis (relecture ratée : elle ne peut pas masquer un ajout)
                reponseDAchat = (200, "{}");
                ecran.ConfirmerParSaisie("save_slot_3", ShopScreenController.MotCleDAchat);
                yield return Attendre(() => ecran.PhraseDeRefus != null);
                Assert.AreEqual("La vitrine n'a pas confirmé l'achat.", ecran.PhraseDeRefus);
                CollectionAssert.DoesNotContain(ecran.Possedes, "save_slot_3");

                reponseDAchat = Refus(401, "AUTH_TOKEN_EXPIRED");
                ecran.ConfirmerParSaisie("save_slot_3", ShopScreenController.MotCleDAchat);
                yield return Attendre(() => ecran.PhraseDeRefus != null);
                Assert.AreEqual("La connexion a expiré.", ecran.PhraseDeRefus);
            }
            finally
            {
                Object.DestroyImmediate(canvasGo);
            }
        }

        private static IEnumerator Attendre(System.Func<bool> fini)
        {
            for (int i = 0; i < 120 && !fini(); i++) yield return null;
            Assert.IsTrue(fini(), "attente dépassée");
        }

        private static Transform Trouver(Transform racine, string nom)
        {
            foreach (Transform t in racine.GetComponentsInChildren<Transform>(true)) if (t.name == nom) return t;
            Assert.Fail("introuvable : " + nom);
            return null;
        }
    
        // ═══ TD-823 — la voix de Wexler (`.voix`), PNJ fixe ; règle de f2 du 11/11 : UNE réplique, par priorité ═══════════════════

        /// <summary>TD-823 (pur) — RÈGLE FINALE f2 11/11 : (1) solde 0 ET ≥ 1 acquis ⇒ « tout claqué » ; (2) sinon « à vendre » si ≥ 1 article À PORTÉE ; (3) sinon « dehors » —
        /// et, design vitrine D4, RIEN quand aucun article ne se vend (`aVendre` 0).
        /// Les 3 états couverts, trois répliques distinctes. CONTRÔLE POSITIF (le cas que le juge a prouvé inatteignable) : grant de 50 + article à 50 ⇒ « à vendre » ;
        /// et un joueur à 50 Marks devant des articles tous à plus de 50 ⇒ « dehors » (l'ancienne règle disait « à vendre »).</summary>
        [Test]
        public void VitrineTD823_UneRepliqueParEtat_RegleFinale_TroisEtats()
        {
            string claque = ShopScreenController.RepliqueDeWexler(0, 1, -1, -1), vendre = ShopScreenController.RepliqueDeWexler(50, 0, 1, 1),
                   dehors = ShopScreenController.RepliqueDeWexler(50, 0, 0, 1);
            StringAssert.Contains("Vous avez tout claqué d’un coup.", claque);
            StringAssert.Contains("Ce qui est là est à vendre.", vendre);
            StringAssert.Contains("Les Marks, c’est dehors qu’on les achète.", dehors);
            Assert.AreEqual(3, new System.Collections.Generic.HashSet<string> { claque, vendre, dehors }.Count, "trois états, trois répliques");
            // (1) a priorité sur tout
            Assert.AreEqual(claque, ShopScreenController.RepliqueDeWexler(0, 3, 0, 1), "solde 0 + acquis ⇒ tout claqué");
            Assert.AreNotEqual(claque, ShopScreenController.RepliqueDeWexler(0, 0, 0, 1), "CONTRÔLE : joueur neuf à 0 ⇒ JAMAIS « tout claqué »");
            Assert.AreEqual(dehors, ShopScreenController.RepliqueDeWexler(0, 0, 0, 1), "joueur neuf à 0, rien à portée ⇒ dehors");
            // (2) et (3) : l'article à portée décide, plus le seul solde
            Assert.AreEqual(vendre, ShopScreenController.RepliqueDeWexler(500, 4, 2, 1), "solde > 0 avec acquis et un article à portée ⇒ à vendre");
            Assert.AreEqual(dehors, ShopScreenController.RepliqueDeWexler(500, 4, 0, 1), "solde > 0 mais RIEN à portée ⇒ dehors, acquis ou pas");
            // ce qu'on ne sait pas ne se dit pas
            Assert.IsNull(ShopScreenController.RepliqueDeWexler(-1, 2, 1, 1), "solde non lu ⇒ rien n'est dit");
            Assert.IsNull(ShopScreenController.RepliqueDeWexler(0, -1, 0, 1), "solde 0 et possessions NON LUES ⇒ rien");
            Assert.IsNull(ShopScreenController.RepliqueDeWexler(100, 0, -1, -1), "solde > 0 et catalogue NON LU ⇒ rien (ni « à vendre » ni « dehors »)");
            // design vitrine D4 : rien à vendre ⇒ rien n'est dit, sauf « tout claqué » (ce qui reste au mur ne s'obtient pas)
            Assert.IsNull(ShopScreenController.RepliqueDeWexler(50, 0, 0, 0), "solde > 0, rien à vendre");
            Assert.IsNull(ShopScreenController.RepliqueDeWexler(500, 4, 0, 0), "avec des acquis aussi");
            Assert.IsNull(ShopScreenController.RepliqueDeWexler(0, 0, 0, 0), "à 0 sans acquis : pas de « dehors » quand personne ne peut acheter");
            Assert.AreEqual(claque, ShopScreenController.RepliqueDeWexler(0, 1, 0, 0), "à 0 avec un acquis : « tout claqué », même sans rien à vendre");
            Assert.AreEqual(dehors, ShopScreenController.RepliqueDeWexler(0, 0, -1, -1), "à 0, catalogue NON LU : « dehors » — seul `aVendre` 0 fait taire, pas -1");
            foreach (string r in new[] { claque, vendre, dehors })
                Assert.IsTrue(r.StartsWith("«\u00A0") && r.EndsWith("\u00A0»") && !r.Contains("Wexler"), "sans {nom} (la bande dit qui parle), guillemets à U+00A0");
        }

        /// <summary>TD-823 — « à portée » : la MÊME règle que la carte (`abordable`). CONTRÔLE POSITIF du juge : grant de 50 + UN article à 50 (le seul prix du catalogue) ⇒ 1 à portée
        /// ⇒ « à vendre » ; à 49 ⇒ 0 ⇒ « dehors » ; la monnaie réelle (MARKS_PACK, SUPPORT) n'est jamais « à portée » ; un article déjà possédé non plus ; catalogue non lu ⇒ -1.</summary>
        [Test]
        public void VitrineTD823_ArticlesAPortee_GrantDe50EtArticleA50_EstAVendre()
        {
            SkuDto[] seul = { Sku("cosm_callsign_color", "COSMETIC", prixMarks: 50) };
            Assert.AreEqual(1, ShopScreenController.ArticlesAPortee(seul, 50, null, LaPlaqueSeule), "CONTRÔLE POSITIF : 50 Marks devant un article à 50 ⇒ à portée");
            Assert.AreEqual(ShopScreenController.RepliqueDeWexler(50, 0, 1, 1), ShopScreenController.RepliqueDeWexler(50, 0, ShopScreenController.ArticlesAPortee(seul, 50, null, LaPlaqueSeule), 1));
            StringAssert.Contains("Ce qui est là est à vendre.", ShopScreenController.RepliqueDeWexler(50, 0, ShopScreenController.ArticlesAPortee(seul, 50, null, LaPlaqueSeule), 1),
                "le joueur neuf doté de 50 Marks devant le seul article à 50 entend « à vendre »");
            Assert.AreEqual(0, ShopScreenController.ArticlesAPortee(seul, 49, null, LaPlaqueSeule), "49 < 50 : rien à portée");
            StringAssert.Contains("c’est dehors", ShopScreenController.RepliqueDeWexler(49, 0, ShopScreenController.ArticlesAPortee(seul, 49, null, LaPlaqueSeule), 1),
                "49 Marks devant un article à 50 ⇒ « dehors » (atteignable : le juge l'avait déclaré inatteignable)");
            Assert.AreEqual(0, ShopScreenController.ArticlesAPortee(seul, 50, new[] { "cosm_callsign_color" }, LaPlaqueSeule), "déjà possédé ⇒ pas à portée");
            Assert.AreEqual(0, ShopScreenController.ArticlesAPortee(seul, 50, null, ShopScreenController.SkusAvecEffet), "sans effet en jeu ⇒ jamais à portée");
            Assert.AreEqual(0, ShopScreenController.ArticlesAPortee(CatalogueFabrique(), 49, null, LesExtras), "le catalogue fabriqué : le moins cher est à 50");
            // l'argent réel ne compte jamais, MÊME avec un prix en Marks et un SKU dans la liste : seul son `kind` l'écarte
            SkuDto[] argentReel = { Sku("marks_pack_small", "MARKS_PACK", prixMarks: 10), Sku("support_pack", "SUPPORT", prixMarks: 10) };
            string[] leursSku = { "marks_pack_small", "support_pack" };
            Assert.AreEqual(0, ShopScreenController.ArticlesAPortee(argentReel, 500, null, leursSku), "argent réel : jamais à portée");
            Assert.AreEqual(0, ShopScreenController.ArticlesAVendre(argentReel, leursSku), "argent réel : jamais à vendre");
            Assert.AreEqual(1, ShopScreenController.ArticlesAPortee(CatalogueFabrique(), 50, null, LesExtras), "CONTRÔLE : à 50, exactement un article du catalogue fabriqué");
            Assert.AreEqual(0, ShopScreenController.ArticlesAPortee(CatalogueFabrique(), 500, null, ShopScreenController.SkusAvecEffet), "la production ne vend rien");
            Assert.AreEqual(4, ShopScreenController.ArticlesAVendre(CatalogueFabrique(), LesExtras), "les quatre extras injectés");
            Assert.AreEqual(0, ShopScreenController.ArticlesAVendre(CatalogueFabrique(), ShopScreenController.SkusAvecEffet));
            Assert.AreEqual(-1, ShopScreenController.ArticlesAVendre(null, LesExtras), "catalogue non lu ⇒ -1");
            Assert.AreEqual(-1, ShopScreenController.ArticlesAVendre(new SkuDto[0], LesExtras), "catalogue vide ⇒ -1");
            Assert.AreEqual(-1, ShopScreenController.ArticlesAPortee(null, 50, null, LesExtras), "catalogue non lu ⇒ -1");
            Assert.AreEqual(-1, ShopScreenController.ArticlesAPortee(new SkuDto[0], 50, null, LesExtras), "catalogue vide ⇒ -1 (« aucun » ≠ « pas lu »)");
        }

        /// <summary>TD-823 (EFFET) : la bande `.voix` porte « Wexler », « derrière le comptoir » et la réplique de l'état ; en production, rien à vendre ⇒ aucune réplique,
        /// sauf « tout claqué » à 0 avec un acquis ; un SKU injecté rend les répliques « dehors » et « à vendre ».</summary>
        [UnityTest]
        public IEnumerator VitrineTD823_LaBandeDitWexler_SonRole_EtLaRepliqueDeLEtat()
        {
            canvasGo = new GameObject("CanvasVitrine", typeof(RectTransform), typeof(Canvas));
            canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var hote = new GameObject("Vitrine", typeof(RectTransform));
            hote.transform.SetParent(canvasGo.transform, false);
            ShopScreenController ecran = hote.AddComponent<ShopScreenController>();
            yield return null;
            ecran.RendrePourTest(CatalogueFabrique(), 0, new string[0]);
            yield return null;
            Transform voix = hote.transform.Cast<Transform>().SelectMany(t => t.GetComponentsInChildren<Transform>(true)).FirstOrDefault(t => t.name == "Voix");
            Assert.IsNotNull(voix, "la colonne de la voix existe");
            Assert.AreEqual(MafiaCleanCity.Tests.ValeurAttendue.Cle("boutique.locuteur.nom", "Wexler"), voix.Find("Nom").GetComponent<TextMeshProUGUI>().text);
            Assert.AreEqual(MafiaCleanCity.Tests.ValeurAttendue.Cle("boutique.locuteur.role", "derrière le comptoir"), voix.Find("Role").GetComponent<TextMeshProUGUI>().text);
            Assert.AreEqual("", ecran.RepliqueAffichee, "production, joueur neuf à 0 : nom et rôle seuls");
            ecran.RendrePourTest(CatalogueFabrique(), 0, new string[0], LaPlaqueSeule);
            yield return null;
            Assert.AreEqual(ShopScreenController.RepliqueDeWexler(0, 0, 0, 1), ecran.RepliqueAffichee, "un article en vente, joueur neuf à 0 : « dehors »");
            ecran.RendrePourTest(CatalogueFabrique(), 0, new[] { "cosm_callsign_color" });
            yield return null;
            Assert.AreEqual(ShopScreenController.RepliqueDeWexler(0, 1, 0, 0), ecran.RepliqueAffichee, "à 0 avec un acquis : « tout claqué »");
            ecran.RendrePourTest(CatalogueFabrique(), 50, new string[0]);
            yield return null;
            Assert.AreEqual("", ecran.RepliqueAffichee, "production, 50 Marks : rien à vendre");
            ecran.RendrePourTest(CatalogueFabrique(), 50, new string[0], LaPlaqueSeule);
            yield return null;
            Assert.AreEqual(ShopScreenController.RepliqueDeWexler(50, 0, 1, 1), ecran.RepliqueAffichee, "EFFET : grant de 50 + article à 50 ⇒ « à vendre » à l'écran");
            ecran.RendrePourTest(CatalogueFabrique(), 49, new string[0]);
            yield return null;
            Assert.AreEqual("", ecran.RepliqueAffichee, "production, 49 Marks : rien à vendre");
            ecran.RendrePourTest(CatalogueFabrique(), 49, new string[0], LaPlaqueSeule);
            yield return null;
            Assert.AreEqual(ShopScreenController.RepliqueDeWexler(49, 0, 0, 1), ecran.RepliqueAffichee, "EFFET : 49 Marks, rien à portée ⇒ « dehors » à l'écran");
        }
    }
}
