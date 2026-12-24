using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using MafiaCleanCity.I18n;
using MafiaCleanCity.CityMap;

namespace MafiaCleanCity.Tests
{
    // BLANCHIR, LES RAISONS D'UN REFUS (table 84 @1ce62e18, f2 26/09) — ㊵ affiche `o.Message` SEUL, ① derrière « Blanchiment refusé. » :
    // une raison est une PHRASE (majuscule, point), servie ou repli à l'octet de la table — jamais le fragment en minuscules d'avant
    // (« les fonds ou la capacité sont insuffisants »), jamais le `message` de développeur.
    //   B1  par code HTTP, sans clé servie : le repli EXACT de la table 84, et une phrase
    //   B2  une clé SPÉCIFIQUE servie passe devant ; une clé générique non ; le message de développeur jamais
    //   B3  ㊵ : `resultatBlanchir` ne reçoit que `o.Message` (la phrase de CityProjectionsClient) ou `ligneBlanchir` (elle-même null ou
    //       `PhraseApresBlanchir` précédée du montant parti) — garde de source, contrôles positifs
    [Category("PlanqueVide")]
    public class RaisonsDuBlanchimentPlayModeTests
    {
        [TearDown] public void Nettoyer() => I18nCatalog.Oublier();

        private static readonly Regex Phrase = new Regex(@"^\p{Lu}.*[.…!?]$");

        [Test]
        public void B1_ParCode_LeRepliDeLaTable_EtUnePhrase()
        {
            var attendu = new Dictionary<long, string>
            {
                { 401, "La connexion a expiré." },
                { 409, "Il manque de l’argent ou de la place." },
                { 422, "Ce lot n’est pas accepté." },
                { 500, "La filière ne répond pas pour l’instant." },
                { 0, "La filière ne répond pas pour l’instant." },
            };
            foreach (var kv in attendu)
            {
                string p = CityProjectionsClient.PhraseDuRefusDInject(kv.Key, null);
                Assert.AreEqual(kv.Value, p, $"code {kv.Key}");
                StringAssert.IsMatch(Phrase.ToString(), p, $"code {kv.Key} : une PHRASE, jamais un fragment");
            }
        }

        [Test]
        public void B2_LaPhraseServieDAbord_JamaisLeMessageDeDeveloppeur()
        {
            string generique = "{\"payload\":{\"error\":{\"code\":\"RESOURCE_STATE_CONFLICT\",\"user_facing_i18n_key\":\"error.resource.state_conflict\",\"message\":\"safehouse holds less than requested\"}}}";
            string specifique = "{\"payload\":{\"error\":{\"user_facing_i18n_key\":\"error.laundering.safehouse_short\",\"message\":\"dev\"}}}";
            I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string>
            {
                { "error.resource.state_conflict", "La situation a changé." },
                { "error.laundering.safehouse_short", "La planque ne tient pas assez." },
                { "blanchiment.raison.fonds_ou_place", "Il manque de l’argent ou de la place (servi)." },
            });
            Assert.AreEqual("Il manque de l’argent ou de la place (servi).", CityProjectionsClient.PhraseDuRefusDInject(409, generique),
                "clé générique : la phrase d'écran (servie), pas « La situation a changé »");
            Assert.AreEqual("La planque ne tient pas assez.", CityProjectionsClient.PhraseDuRefusDInject(409, specifique));
            StringAssert.DoesNotContain("safehouse", CityProjectionsClient.PhraseDuRefusDInject(409, generique));
        }

        private static readonly Regex AffectationDuResultat = new Regex(@"resultatBlanchir\.text\s*=\s*([^;]+);");

        // Lot « geste visible » : le succès pose `ligneBlanchir` dans le même nœud — ses affectations sont épinglées (instruction entière, `+=` et `??=` compris).
        private static readonly Regex AffectationDeLaLigne = new Regex(@"\bligneBlanchir\s*(?:\+|\?\?)?=(?!=)[^;]*;");
        private static readonly string[] LignesAdmises =
            { "ligneBlanchir = null;", "ligneBlanchir = MafiaCleanCity.CityMap.CityProjectionsClient.PhraseApresLeMontantParti(o.InjectedCents, PhraseApresBlanchir(avant, rendu, o.NodeId));" };

        [Test]
        public void B3_Filiere_NAfficheQueLaPhraseDuClient()
        {
            foreach (string fautive in new[] { "ligneBlanchir = o.Message;", "ligneBlanchir = \"les fonds\";", "ligneBlanchir += \".\";" })
            {
                Match vue = AffectationDeLaLigne.Match(fautive);
                Assert.IsTrue(vue.Success, "contrôle positif : l'affectation est VUE — " + fautive);
                CollectionAssert.DoesNotContain(LignesAdmises, vue.Value, "contrôle positif : et REFUSÉE — " + fautive);
            }
            Assert.AreEqual(1, AffectationDuResultat.Matches("if (resultatBlanchir != null) resultatBlanchir.text = \"les fonds\";").Count,
                "contrôle positif : une affectation est VUE");
            string source = File.ReadAllText(Path.Combine(Application.dataPath, "Scripts", "Operational", "Filiere", "FiliereScreenController.cs"));
            var valeurs = AffectationDuResultat.Matches(source).Cast<Match>().Select(m => m.Groups[1].Value.Trim()).ToList();
            Assert.IsNotEmpty(valeurs, "㊵ n'affiche plus le résultat de BLANCHIR ici : la garde ne voit rien");
            foreach (string v in valeurs)
                Assert.IsTrue(v == "o?.Message ?? \"\"" || v == "\"\"" || v == "ligneBlanchir",
                    $"㊵ affiche « {v} » : seule la phrase de CityProjectionsClient (o.Message) ou la ligne d'après BLANCHIR — jamais un littéral ni un fragment");
            var lignes = AffectationDeLaLigne.Matches(source).Cast<Match>().Select(m => m.Value).ToList();
            CollectionAssert.Contains(lignes, LignesAdmises[1], "le succès ne passe plus par PhraseApresBlanchir : l'épingle ne voit rien");
            foreach (string l in lignes)
                CollectionAssert.Contains(LignesAdmises, l, $"㊵ « {l} » : la ligne ne reçoit que null ou le montant parti suivi de PhraseApresBlanchir");
        }

        private static readonly Regex AffectationDuResultatAccrocher = new Regex(@"resultatAccrocher\.text\s*=\s*([^;]+);");

        // Lot ㊵ « accrocher » : la garde ci-dessus est liée au SYMBOLE resultatBlanchir ; la 2ᵉ ligne de résultat du pied a la sienne.
        [Test]
        public void B3_Filiere_Accrocher_NAfficheQueLigneDActionOuLeMotServi()
        {
            Assert.AreEqual(1, AffectationDuResultatAccrocher.Matches("resultatAccrocher.text = ligneAccrocher ?? \"\";").Count,
                "contrôle positif : une affectation est VUE");
            string source = File.ReadAllText(Path.Combine(Application.dataPath, "Scripts", "Operational", "Filiere", "FiliereScreenController.cs"));
            var valeurs = AffectationDuResultatAccrocher.Matches(source).Cast<Match>().Select(m => m.Groups[1].Value.Trim()).ToList();
            Assert.IsNotEmpty(valeurs, "㊵ n'affiche plus la ligne d'ajout d'étape : la garde ne voit rien");
            foreach (string v in valeurs)
                Assert.AreEqual("ligneAccrocher ?? \"\"", v, $"㊵ affiche « {v} » : seulement la ligne posée par le geste, jamais un fragment du back");
            int debut = source.IndexOf("string refus = ok ? null : BuildingCardController.LigneDAction(o, null,", System.StringComparison.Ordinal);
            Assert.GreaterOrEqual(debut, 0, "le refus de l'ajout ne passe plus par LigneDAction");
            int fin = source.IndexOf("PoserLeResultat();", debut, System.StringComparison.Ordinal);
            Assert.Greater(fin, debut);
            StringAssert.DoesNotContain("Message", source.Substring(debut, fin - debut),
                "la coroutine d'ajout ne lit jamais Message (prose de développeur), sous aucune forme (o.Message, o?.Message)");
        }
    }
}
