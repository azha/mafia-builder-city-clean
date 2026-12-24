using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using MafiaCleanCity.Account.Profile;
using MafiaCleanCity.I18n;

namespace MafiaCleanCity.CityMap.Tests
{
    // ㉒ — BRUT (passe UX 2026-09-26, table 63 v2) : l'état du compte s'affichait « Active », la langue « fr », et 8 caractères de
    // l'identifiant du compte. Désormais des MOTS, par la valeur servie (ParValeur), replis de la table. Hors réseau, catalogue vide.
    [Category("ProfilEnMots")]
    public class ProfilEnMotsPlayModeTests
    {
        [TearDown] public void Oublier() => I18nCatalog.Oublier();

        [Test]
        public void M1_EtatEtLangue_EnMots()
        {
            I18nCatalog.Oublier();
            Assert.AreEqual("en règle", ProfileScreenController.EtatDuCompte("ACTIVE"));
            Assert.AreEqual("Français", ProfileScreenController.LangueDuCompte("fr"));
            Assert.AreEqual("English", ProfileScreenController.LangueDuCompte("en"));
            Assert.AreEqual("—", ProfileScreenController.EtatDuCompte(null));
            Assert.AreEqual("—", ProfileScreenController.LangueDuCompte(""));
        }

        // Aucune récupération de compte n'existe : avec ou sans adresse, le tiroir dit que la partie vit sur l'appareil.
        [TestCase(null)]
        [TestCase("lea@exemple.fr")]
        public void M2_LeTiroirAdresse_DitOuVitLaPartie(string adresse)
        {
            I18nCatalog.Oublier();
            var cadre = new GameObject("Cadre", typeof(RectTransform), typeof(Canvas));
            cadre.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
            var go = new GameObject("Profil", typeof(RectTransform));
            go.transform.SetParent(cadre.transform, false);
            try
            {
                var e = go.AddComponent<ProfileScreenController>();
                e.RendrePourTest(new ProfilData { locale = "fr", handle = "Holm", email = adresse });
                Transform tiroir = e.GetComponentsInChildren<Transform>(true).First(x => x.name == "C_Adresse");
                var sous = tiroir.Find("Lab/N").GetComponent<TextMeshProUGUI>();
                Assert.AreEqual("Votre partie vit sur cet appareil\u00A0: désinstaller l’appli l’efface.", sous.text);
                Assert.IsTrue(sous.enableWordWrapping);
                Assert.IsFalse(e.GetComponentsInChildren<TextMeshProUGUI>(true).Any(x =>
                        x.text.Contains("personne ne peut vous rendre le coffre") || x.text.Contains("de quoi vous retrouver")),
                    "ces deux phrases promettaient une récupération qui n'existe pas");
            }
            finally { Object.DestroyImmediate(cadre); }
        }
    }
}
