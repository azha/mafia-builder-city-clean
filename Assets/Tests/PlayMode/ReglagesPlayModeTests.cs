using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using MafiaCleanCity.Account.Profile;
using MafiaCleanCity.Account.Settings;
using MafiaCleanCity.I18n;
using MafiaCleanCity.Mouvements;
using MafiaCleanCity.Mouvements.Tests;
using MafiaCleanCity.Onboarding;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.CityMap.Tests
{
    // ⑲ LES RÉGLAGES (23/09, inventaire de l'atelier 35 `d9b57e55`) — trois éléments SERVIS et DESSINÉS par la porte ratifiée (le Profil,
    // série 6, cadres 95-97), branchés :
    //   S1  « On vous explique encore » : la MÊME bascule que ㉕ (`BasculeTutoriels`), test de VALEUR sur les DEUX états
    //   S2  « Dire mes prix au marché » : `meta_market_visibility_enabled`, les DEUX états, et la valeur envoyée au toucher
    //   D1  le geste du coffre est une plaque OPAQUE (`.lev`), la langue active ne l'est pas ; libellé et sous-ligne tiennent dedans
    //   S3  « Fermer le coffre » est VIVANT (plus « Se déconnecter — pas encore ») ; « Fermer partout » et « Tout effacer » restent
    //       éteints (L11, L10 : le back ne les sert pas) ; « La langue de la maison » (D14)
    //   S4  forme G : `meta_market_visibility_enabled`, `visibilityEnabled` et `signed_out` sont DÉCLARÉS (JsonUtility les lit)
    //   S5  E2a — « Mouvement réduit » (REUSE du canon `screen_14`) : le toucher bascule le réglage du joueur, le persiste et pose le niveau
    //       de la régie, dans les DEUX sens ; un autre toucher ne le change pas
    [Category("Reglages")]
    public class ReglagesPlayModeTests
    {
        private readonly List<GameObject> montes = new List<GameObject>();

        [TearDown]
        public void TearDown()
        {
            MouvementReduit.Stockage = new StockageMouvementReduitPlayerPrefs();
            MouvementReduit.LectureDuSysteme = () => false;
            RegieMouvement.Oublier();
            I18nCatalog.Oublier();
            foreach (GameObject g in montes) if (g != null) Object.DestroyImmediate(g);
            montes.Clear();
        }

        private SettingsScreenController Ecran(bool optOut, bool marche)
        {
            var go = new GameObject("Reglages", typeof(RectTransform));
            montes.Add(go);
            var e = go.AddComponent<SettingsScreenController>();
            e.RendrePourTest(new ProfilData { locale = "fr", meta_market_visibility_enabled = marche },
                             new TutorielData { tutorials_opt_out = optOut });
            return e;
        }

        private static Button Ligne(Component e, string nom) =>
            e.GetComponentsInChildren<Transform>(true).First(t => t.name == nom).GetComponent<Button>();

        private static string[] Textes(Component c) =>
            c.GetComponentsInChildren<TextMeshProUGUI>(true).Select(t => t.text).ToArray();

        [Test]
        public void S1_LaBasculeDesTutoriels_LaMemeQueCelleDe25_LesDeuxEtats()
        {
            foreach (bool optOut in new[] { false, true })
            {
                SettingsScreenController e = Ecran(optOut, true);
                Assert.AreEqual(MafiaCleanCity.Shell.BasculeTutoriels.Allumee(optOut), e.BasculeTutorielsAffichee,
                    "la même inversion que ㉕, par le même lieu");
                Assert.AreEqual(!optOut, e.BasculeTutorielsAffichee, $"opt-out {optOut} : bascule {(optOut ? "éteinte" : "allumée")}");
                CollectionAssert.Contains(Textes(e), "On vous explique encore");
                Ligne(e, "Bascule_Tutoriels").onClick.Invoke();
                Assert.AreEqual(!optOut, e.DernierOptOutDemande, $"opt-out {optOut} : le toucher envoie tutorials_opt_out = {!optOut}");
            }
        }

        [Test]
        public void S2_DireMesPrixAuMarche_LesDeuxEtats()
        {
            foreach (bool visible in new[] { true, false })
            {
                SettingsScreenController e = Ecran(false, visible);
                Assert.AreEqual(visible, e.BasculeMarcheAffichee, $"meta_market_visibility_enabled {visible} : bascule {visible}");
                CollectionAssert.Contains(Textes(e), "Dire mes prix au marché");
                Ligne(e, "Bascule_Marche").onClick.Invoke();
                Assert.AreEqual(!visible, e.DerniereVisibiliteDemandee, $"visible {visible} : le toucher envoie enabled = {!visible}");
            }
        }

        [Test]
        public void S3_FermerLeCoffreEstVivant_LesGestesNonServisRestentEteints()
        {
            SettingsScreenController e = Ecran(false, true);
            string[] t = Textes(e);
            CollectionAssert.Contains(t, "Fermer le coffre", "le mot RATIFIÉ (cadres 95-96)");
            CollectionAssert.Contains(t, "vous déconnecte · la partie reste sur cet appareil", "la sous-ligne dit ce que « fermer » fait");
            Assert.IsFalse(t.Contains("cette session seulement"));
            TextMeshProUGUI perte = e.GetComponentsInChildren<TextMeshProUGUI>(true).First(x => x.name == "PartieSurCetAppareil");
            Assert.AreEqual(8.5f * 1280f / 300f, perte.fontSize, 0.01f, "la perte de la partie se lit");
            Assert.AreEqual((Color32)Couleur("#d97a6a"), (Color32)perte.color);
            Assert.IsTrue(perte.enableWordWrapping, "à cette taille, la phrase passe à la ligne au lieu de sortir du cadre");
            Assert.IsFalse(t.Any(x => x.Contains("Se déconnecter") || x.Contains("la session se ferme avec l'appareil")),
                "« Se déconnecter — pas encore » était FAUX : `POST /v1/auth/signout` existe");
            Assert.IsFalse(t.Any(x => x.Contains("Les autres préférences")), "les deux préférences servies sont branchées");
            CollectionAssert.Contains(t, "Fermer partout", "L11 : dessiné, NON servi — éteint, dit vrai");
            CollectionAssert.Contains(t, "Tout effacer", "L10 : dessiné, NON servi — éteint, dit vrai");
            CollectionAssert.Contains(t, "La langue de la maison", "D14 : le mot ratifié, plus « LA LANGUE »");
            Assert.IsFalse(t.Contains("LA LANGUE"));

            Ligne(e, "FermerLeCoffre").onClick.Invoke();
            Assert.IsTrue(e.DeconnexionDemandee, "le geste part");
            Assert.IsFalse(e.CoffreFerme, "sans réponse `signed_out: true`, le coffre n'est PAS dit fermé (garde de valeur)");
        }

        private static Color Couleur(string hex)
        {
            Assert.IsTrue(ColorUtility.TryParseHtmlString(hex, out Color c));
            return c;
        }

        /// <summary>La couleur RENDUE au centre : le pixel central du sprite, teinté. Un contour a un centre transparent.</summary>
        private static Color AuCentre(Image i)
        {
            Texture2D t = i.sprite.texture;
            return t.GetPixel(t.width / 2, t.height / 2) * i.color;
        }

        [Test]
        public void D1_LeGesteDuCoffre_PlaqueOpaque_DistincteDeLaLangueActive()
        {
            SettingsScreenController e = Ecran(false, true);
            Image fond = Ligne(e, "FermerLeCoffre").GetComponent<Image>();
            Assert.AreEqual((Color32)Couleur("#241c11"), (Color32)AuCentre(fond), "fond `.lev`, OPAQUE");
            Image langue = e.GetComponentsInChildren<Transform>(true).First(x => x.name == "L_fr").GetComponent<Image>();
            Assert.Less(AuCentre(langue).a, 0.01f, "la langue active n'est qu'un contour : les deux ne se confondent plus");
            Image bord = fond.transform.Find("Bord").GetComponent<Image>();
            Assert.AreEqual((Color32)Couleur("#5a4a2a"), (Color32)bord.color, "bord `.lev`");
        }

        // 1280 unités : la largeur de référence d'un téléphone de 1080 px (`CanvasRacine`). 640 : étroit. 2400 : la sous-ligne à droite.
        [Test]
        public void D1_LibelleEtSousLigne_TiennentDansLeGeste(
            [Values(640f, 1280f, 2400f)] float largeur, [Values("fr", "en")] string langue)
        {
            if (langue == "en")
                I18nCatalog.ChargerPourTest("en", new Dictionary<string, string>
                {
                    { "reglages.bloc.fermer_le_coffre", "Close the vault" },
                    { "reglages.bloc.vous_deconnecte_la_partie_reste", "signs you out · your game stays on this device" },
                });
            var cadre = new GameObject("Cadre", typeof(RectTransform), typeof(Canvas));
            montes.Add(cadre);
            cadre.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
            ((RectTransform)cadre.transform).sizeDelta = new Vector2(largeur, 2276f);
            var go = new GameObject("Reglages", typeof(RectTransform));
            go.transform.SetParent(cadre.transform, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            var e = go.AddComponent<SettingsScreenController>();
            e.RendrePourTest(new ProfilData { locale = langue, meta_market_visibility_enabled = true }, new TutorielData());
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(rt);

            var geste = (RectTransform)Ligne(e, "FermerLeCoffre").transform;
            var l = geste.Find("L").GetComponent<TextMeshProUGUI>();
            var r = geste.Find("R").GetComponent<TextMeshProUGUI>();
            Assert.AreEqual(langue == "en" ? "Close the vault" : "Fermer le coffre", l.text, "le texte reste le mot servi : la casse est au rendu");
            Assert.AreEqual(FontStyles.UpperCase, l.fontStyle & FontStyles.UpperCase, "la maquette ratifiée écrit « FERMER LE COFFRE »");
            Assert.AreEqual((FontStyles)0, r.fontStyle & FontStyles.UpperCase, "la sous-ligne reste en minuscules");
            Rect cadreDuGeste = geste.rect, rl = DansLeGeste(geste, l), rr = DansLeGeste(geste, r);
            foreach ((TextMeshProUGUI t, Rect boite) in new[] { (l, rl), (r, rr) })
            {
                Assert.IsTrue(boite.xMin >= cadreDuGeste.xMin - 0.5f && boite.xMax <= cadreDuGeste.xMax + 0.5f
                              && boite.yMin >= cadreDuGeste.yMin - 0.5f && boite.yMax <= cadreDuGeste.yMax + 0.5f,
                    $"« {t.text} » sort du geste : {boite} hors de {cadreDuGeste}");
                Assert.Greater(boite.width, 0f);
                Assert.LessOrEqual(t.preferredHeight, boite.height + 0.5f, $"« {t.text} » est coupé");
            }
            Assert.IsFalse(rl.Overlaps(rr), "libellé et sous-ligne ne se chevauchent pas");
            if (largeur < 1000f) Assert.LessOrEqual(rr.yMax, rl.yMin + 0.5f, "étroit : la sous-ligne passe DESSOUS");
            if (largeur > 2000f) Assert.GreaterOrEqual(rr.xMin, rl.xMax, "large : la sous-ligne est à DROITE");
            Assert.GreaterOrEqual(cadreDuGeste.height, 2 * (int)(6f * 1280f / 300f) + l.fontSize + r.fontSize,
                "la cible tactile garde la hauteur de deux lignes empilées");
        }

        private static Rect DansLeGeste(RectTransform geste, TextMeshProUGUI t)
        {
            var coins = new Vector3[4];
            t.rectTransform.GetWorldCorners(coins);
            Vector2 bas = geste.InverseTransformPoint(coins[0]), haut = geste.InverseTransformPoint(coins[2]);
            return Rect.MinMaxRect(bas.x, bas.y, haut.x, haut.y);
        }

        [Test]
        public void S5_MouvementReduit_LeToucherBascule_Persiste_EtPoseLeNiveauDeLaRegie()
        {
            // E2a (design §5) — le réglage du joueur : la ligne reflète l'état STOCKÉ, le toucher l'inverse, le persiste (le stockage de test
            // tient la place de `PlayerPrefs`, que ce test ne touche jamais) et pose `Reduit` / `Plein` sur la régie
            var stockage = new StockageEnMemoire();
            MouvementReduit.Stockage = stockage;
            MouvementReduit.LectureDuSysteme = () => false;
            Regie regie = RegieMouvement.PourTest();
            foreach (bool depart in new[] { false, true })
            {
                stockage.Valeur = depart;
                SettingsScreenController e = Ecran(false, true);
                Assert.AreEqual(depart, e.BasculeMouvementReduitAffichee, $"réglage {depart} : la bascule le montre");
                CollectionAssert.Contains(Textes(e), "Mouvement réduit", "le mot du canon (`screen_14:208`)");

                Ligne(e, "Bascule_MouvementReduit").onClick.Invoke();
                Assert.AreEqual(!depart, stockage.Valeur, $"réglage {depart} : le toucher l'inverse ET le persiste");
                Assert.AreEqual(depart ? PolitiqueMouvement.Plein : PolitiqueMouvement.Reduit, regie.Politique, "et la régie est réglée tout de suite");
                Assert.AreEqual(!depart, e.BasculeMouvementReduitAffichee, "l'écran se redessine sur le nouvel état");
            }

            // contrôle négatif : une AUTRE bascule ne touche ni le réglage ni le niveau
            stockage.Valeur = false;
            MouvementReduit.Appliquer();
            SettingsScreenController autre = Ecran(false, true);
            Ligne(autre, "Bascule_Marche").onClick.Invoke();
            Assert.IsFalse(stockage.Valeur);
            Assert.AreEqual(PolitiqueMouvement.Plein, regie.Politique);
        }

        [Test]
        public void S4_FormeG_LesChampsServisSontDeclares()
        {
            ProfilData vrai = JsonUtility.FromJson<ProfilEnvelope>(
                "{\"payload\":{\"data\":{\"locale\":\"fr\",\"meta_market_visibility_enabled\":true}}}").payload.data;
            ProfilData faux = JsonUtility.FromJson<ProfilEnvelope>(
                "{\"payload\":{\"data\":{\"locale\":\"fr\",\"meta_market_visibility_enabled\":false}}}").payload.data;
            Assert.IsTrue(vrai.meta_market_visibility_enabled, "servi VRAI ⇒ lu VRAI (déclaré : JsonUtility ne le jette plus)");
            Assert.IsFalse(faux.meta_market_visibility_enabled);
            Assert.IsTrue(JsonUtility.FromJson<VisibiliteEnvelope>("{\"payload\":{\"data\":{\"visibilityEnabled\":true}}}").payload.data.visibilityEnabled);
            Assert.IsTrue(JsonUtility.FromJson<SortieEnvelope>("{\"payload\":{\"data\":{\"signed_out\":true}}}").payload.data.signed_out);
            Assert.IsFalse(JsonUtility.FromJson<SortieEnvelope>("{\"payload\":{\"data\":{}}}").payload.data.signed_out,
                "un corps sans `signed_out` n'est pas une sortie : la garde de valeur du client le refuse");
        }
    }
}
