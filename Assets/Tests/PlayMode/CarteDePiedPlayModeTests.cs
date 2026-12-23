using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using MafiaCleanCity.CityMap;
using MafiaCleanCity.I18n;
using MafiaCleanCity.Operational.Tests;   // AdresseDuBackPlayModeTests.Racines

namespace MafiaCleanCity.Shell.Tests
{
    /// <summary>③ la carte de pied (cadres 23/24) et l'approche « chez vous » — gardes STRUCTURELLES, hors réseau.</summary>
    [Category("CartePresence")]   // catégorie déjà inscrite à MafiaCI : ces gardes partent avec la présence
    public class CarteDePiedPlayModeTests
    {
        private GameObject hote;
        private HashSet<GameObject> racinesAvant;

        [SetUp]
        public void SetUp()
        {
            racinesAvant = new HashSet<GameObject>(AdresseDuBackPlayModeTests.Racines());
            I18nCatalog.Oublier();
        }

        [TearDown]
        public void TearDown()
        {
            if (hote != null) Object.DestroyImmediate(hote);
            hote = null;
            foreach (GameObject g in AdresseDuBackPlayModeTests.Racines().Where(g => g != null && !racinesAvant.Contains(g)).ToList())
                Object.DestroyImmediate(g);
            racinesAvant = null;
            I18nCatalog.Oublier();
            Libelle.RemettreLesCompteurs();
        }

        private static DistrictDto District(int id, string canon, string nom) => new DistrictDto
        {
            id = id, profile = "verge", index = id.ToString(), name_canonical = canon, name = nom, block_count = 40,
            bank_side = "south", control_state = "UNCONTESTED",
        };

        private CityMapController Monter()
        {
            hote = new GameObject("CartePied");
            CityMapController c = hote.AddComponent<CityMapController>();
            c.MonterPourTest(new List<DistrictDto> { District(1, "Verge-A", "La Lisière"), District(2, "Tidewater-1", "Le Port") });
            Assert.IsTrue(c.VillePeinteMontee, "précondition : la ville peinte est montée");
            c.AppliquerPresence(new Dictionary<int, int> { { 1, 4 } });
            Canvas.ForceUpdateCanvases();
            return c;
        }

        private static RectTransform Panneau(CityMapController c) =>
            (RectTransform)c.VillePeinteRect.GetComponentInParent<Canvas>().rootCanvas.transform.Find("DetailPanel");

        private static Rect Monde(RectTransform rt)
        {
            var coins = new Vector3[4];
            rt.GetWorldCorners(coins);
            return Rect.MinMaxRect(coins[0].x, coins[0].y, coins[2].x, coins[2].y);
        }

        [Test]
        public void CP1_ChezVous_Approche_UnAutreQuartierNon_LaFermetureRecule()
        {
            CityMapController c = Monter();
            c.SelectDistrict(2);
            Assert.IsFalse(c.EstApproche, "contrôle : un quartier sans bâtiment n'approche pas (cadre 23)");
            c.SelectDistrict(1);
            Assert.IsTrue(c.EstApproche, "chez vous approche (cadre 24)");
            Assert.AreEqual(CityMapController.EchelleApproche, c.VillePeinteRect.parent.localScale.x, 1e-3f);
            c.HideDetail();
            Assert.IsFalse(c.EstApproche);
            Assert.AreEqual(1f, c.VillePeinteRect.parent.localScale.x, 1e-3f, "fermer recule");
        }

        [Test]
        public void CP2_LaCarteEstEnPied_PresquePleineLargeur_SansRecouvrirLeQuartier_EtSonTexteTient()
        {
            CityMapController c = Monter();
            c.SelectDistrict(1);
            RectTransform p = Panneau(c);
            LayoutRebuilder.ForceRebuildLayoutImmediate(p);
            Canvas.ForceUpdateCanvases();
            Rect carte = Monde(p), ecran = Monde((RectTransform)p.parent);
            Assert.GreaterOrEqual(carte.width / ecran.width, 0.9f, "carte de pied, pas une colonne");
            Assert.LessOrEqual(carte.height / ecran.height, 0.35f, "elle reste en pied");
            Vector2 marqueur = c.Cells.First(x => x.Model.id == 1).transform.position;
            Assert.IsFalse(carte.Contains(marqueur), "le quartier décrit reste visible");
            foreach (TextMeshProUGUI t in p.GetComponentsInChildren<TextMeshProUGUI>())
                Assert.GreaterOrEqual(t.rectTransform.rect.height + 1f, t.preferredHeight, $"{t.name} : texte plus haut que sa boîte");
            StringAssert.Contains("chez vous", p.Find("Content/Title").GetComponent<TextMeshProUGUI>().text);
        }
    }
}
