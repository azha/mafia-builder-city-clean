using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using MafiaCleanCity.Shell;

namespace MafiaCleanCity.CityMap.Tests
{
    // Point 10 (arbitrages du 07/09, ratifié) — « 9 627 820 € », sans centimes, espace fine insécable :
    //   A1  la VALEUR, octet par octet (U+202F entre les milliers ET avant le symbole), tronquée, jamais arrondie
    //   A2  au-delà de 2^53 le montant survit sans perte ; « — » pour une valeur absente ou illisible ; la barre délègue
    //   A4  le prix au gramme garde ses centimes non nuls (ruling 22/12) ; absent ou illisible ⇒ null
    //   A5  `Servi`, `Suivi` et `AvecLeReste` aussi, dans la langue du catalogue ; le compteur (`DepuisCentimes`) reste tronqué
    //   A3  AUCUN autre formateur d'argent dans `Assets/Scripts` que `Argent` (garde structurelle, contrôles positif et négatif)
    [Category("EcranDistrict")]
    public class ArgentPlayModeTests
    {
        private static string Octets(string s) => string.Join(" ", Encoding.UTF8.GetBytes(s).Select(b => b.ToString("x2")));

        [Test]
        public void A1_LaValeur_OctetParOctet()
        {
            const string fine = " ";
            Assert.AreEqual(Octets("24" + fine + "850" + fine + "€"), Octets(Argent.Montant(24850m, "fr")),
                "« 24 850 € » : U+202F (e2 80 af) entre les milliers et avant le symbole");
            Assert.AreEqual("9 627 820 €", Argent.Montant(9627820m, "fr"), "l'exemple du point 10");
            Assert.AreEqual("24 850 €", Argent.DepuisCentimes("2485075", "fr"),
                "24 850,75 ⇒ 24 850 : le compteur est tronqué, il ne montre jamais de l'argent qu'on n'a pas");
            Assert.AreEqual("0 €", Argent.DepuisCentimes("99", "fr"));
            Assert.AreEqual("-1 500 €", Argent.DepuisCentimes("-150000", "fr"));
            Assert.AreEqual("850 €", Argent.Montant(850m, "fr"), "sous mille : aucun séparateur");
            Assert.IsFalse(Argent.Montant(24850m, "fr").Contains(","), "aucune virgule : le compteur n'a pas de centimes");
            Assert.IsFalse(Argent.Montant(24850m, "fr").Contains(" "), "pas l'espace insécable de Mono (U+00A0)");
            Assert.AreEqual("$24,850", Argent.Montant(24850m, "en"), "l'anglais : en-US, sans centimes");
        }

        [Test]
        public void A2_SansPerte_Absent_EtLaBarreDelegue()
        {
            Assert.AreEqual("9 007 199 254 740 993 123 €",
                Argent.DepuisCentimes("900719925474099312345", "fr"), "au-delà de 2^53, sans perte");
            Assert.AreEqual("—", Argent.DepuisCentimes(null, "fr"));
            Assert.AreEqual("—", Argent.DepuisCentimes("", "fr"));
            Assert.AreEqual("—", Argent.DepuisCentimes("douze", "fr"));
            Assert.AreEqual(Argent.DepuisCentimes("2485000", "fr"), TopBarController.FormatCash("2485000", "fr"),
                "la barre ne formate pas elle-même : elle délègue");
        }

        [Test]
        public void A4_AuCentime_GardeLesCentimesNonNuls()
        {
            const string fine = Argent.EspaceFine;
            Assert.AreEqual("37,50" + fine + "€", Argent.AuCentime("3750", "fr"));
            Assert.AreEqual("$37.50", Argent.AuCentime("3750", "en"));
            Assert.AreEqual("25" + fine + "€", Argent.AuCentime("2500", "fr"), "sans centimes quand ils sont nuls");
            Assert.AreEqual("$25", Argent.AuCentime("2500", "en"));
            Assert.AreEqual("0" + fine + "€", Argent.AuCentime("0", "fr"), "un « 0 » servi est un montant");
            Assert.AreEqual("-0,50" + fine + "€", Argent.AuCentime("-50", "fr"), "le signe survit à une partie entière nulle");
            Assert.AreEqual("-37,50" + fine + "€", Argent.AuCentime("-3750", "fr"));
            Assert.AreEqual("9" + fine + "007" + fine + "199" + fine + "254" + fine + "740" + fine + "993" + fine + "123,45" + fine + "€",
                Argent.AuCentime("900719925474099312345", "fr"), "au-delà de 2^53, sans perte");
            Assert.IsNull(Argent.AuCentime(null, "fr"));
            Assert.IsNull(Argent.AuCentime("", "fr"), "un `null` servi, lu vide par `JsonUtility`");
            Assert.IsNull(Argent.AuCentime("douze", "fr"));
        }

        [Test]
        public void A5_Servi_MontreLesCentimes_LeCompteurLesTronque()
        {
            const string fine = Argent.EspaceFine;
            try
            {
                MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string>());
                Assert.AreEqual("762,60" + fine + "€", Argent.Servi("76260"));
                Assert.AreEqual("762" + fine + "€", Argent.Servi("76200"), "sans centimes quand ils sont nuls");
                Assert.AreEqual("0" + fine + "€", Argent.Servi("0"));
                Assert.IsNull(Argent.Servi(null));
                Assert.IsNull(Argent.Servi(""));
                Assert.IsNull(Argent.Servi("douze"));
                Assert.AreEqual("Réparer · 762,60" + fine + "€", Argent.Suivi("Réparer", "76260"));
                Assert.AreEqual("Il vous reste 5" + fine + "487,50" + fine + "€.", Argent.AvecLeReste(null, "548750"));
                Assert.AreEqual("762" + fine + "€", Argent.DepuisCentimes("76260", "fr"), "le contrat des compteurs : tronqué");

                MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("en", new Dictionary<string, string>());
                Assert.AreEqual("$762.60", Argent.Servi("76260"));
            }
            finally { MafiaCleanCity.I18n.I18nCatalog.Oublier(); }
        }

        // Les formes d'un formateur d'argent : un spécificateur monétaire `C` (ToString / interpolation / String.Format), le
        // symbole de monnaie de la culture, ou le signe « € » écrit dans le code.
        private static readonly Regex[] Formes =
        {
            new Regex(@"ToString\(\s*""[Cc]\d*"""),
            new Regex(@"\{[^}]*:[Cc]\d*\}"),
            new Regex(@"CurrencySymbol"),
            new Regex("€"),
        };

        internal static List<string> Formateurs(string texte, string nom)
        {
            var trouves = new List<string>();
            string[] lignes = texte.Split('\n');
            for (int i = 0; i < lignes.Length; i++)
            {
                string l = lignes[i].TrimStart();
                if (l.StartsWith("//") || l.StartsWith("*") || l.StartsWith("/*")) continue;
                string code = Regex.Replace(lignes[i], @"//.*$", "");
                if (Formes.Any(f => f.IsMatch(code))) trouves.Add($"{nom}:{i + 1}  {lignes[i].Trim()}");
            }
            return trouves;
        }

        [Test]
        public void A3_AucunAutreFormateurDArgent()
        {
            // Contrôles de l'instrument, AVANT le balayage : il doit voir les trois formes, et ne pas voir un compte.
            Assert.AreEqual(1, Formateurs("x = major.ToString(\"C\", culture);", "pos").Count, "contrôle positif : `\"C\"`");
            Assert.AreEqual(1, Formateurs("x = $\"{v:C0}\";", "pos").Count, "contrôle positif : interpolation `:C0`");
            Assert.AreEqual(1, Formateurs("x = v.ToString(\"N2\") + \" €\";", "pos").Count, "contrôle positif : `N2` suivi de « € »");
            Assert.AreEqual(0, Formateurs("x = n.ToString(CultureInfo.InvariantCulture);", "neg").Count, "contrôle négatif : un compte");
            Assert.AreEqual(0, Formateurs("// ToString(\"C\") en commentaire", "neg").Count, "contrôle négatif : un commentaire");

            string racine = Path.Combine(Application.dataPath, "Scripts");
            string[] fichiers = Directory.GetFiles(racine, "*.cs", SearchOption.AllDirectories);
            Assert.Greater(fichiers.Length, 100, "anti-vacuité : le balayage voit le client");
            var hors = new List<string>();
            int dansArgent = 0;
            foreach (string f in fichiers)
            {
                List<string> t = Formateurs(File.ReadAllText(f), Path.GetFileName(f));
                if (Path.GetFileName(f) == "Argent.cs") dansArgent += t.Count;
                else hors.AddRange(t);
            }
            Assert.Greater(dansArgent, 0, "anti-vacuité : l'instrument voit le formateur unique lui-même");
            Assert.IsEmpty(hors, "un formateur d'argent hors de `Argent` : " + string.Join(" · ", hors));
        }
    }
}
