using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using MafiaCleanCity.I18n;
using MafiaCleanCity.Operational;
using MafiaCleanCity.Theme;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.CityMap.Tests
{
    // Entretien depuis la fiche, lot C1a (design 24/12) — LA LIGNE, sans réseau : corps BRUTS lus par `LireFiche` puis rendus.
    //   F1  une ligne « Entretien » exactement par hôte : fiche ordinaire, `lab` et `specialized_lab` sous pupitre ; aucune en écrin Ash
    //   F2  un travail en cours se dit « En cours… », sans prix, en ambre, AVANT l'échéance
    //   F3  sans vente possible (clé absente, vide, illisible, bâtiment pas en service) : l'échéance seule
    [Category("FicheBatiment")]
    public class EntretienFichePlayModeTests
    {
        private const string EnCours = "En cours, fini à la prochaine aube";
        private const string Prix = ",\"maintenance_cost_cents\":\"120000\"";

        private readonly List<GameObject> montes = new List<GameObject>();

        [SetUp] public void SansCatalogue() { I18nCatalog.Oublier(); Libelle.RemettreLesCompteurs(); }

        [TearDown]
        public void Demonter()
        {
            foreach (GameObject g in montes) if (g != null) Object.DestroyImmediate(g);
            montes.Clear();
            I18nCatalog.Oublier();
        }

        private static BuildingCardDto Carte(string type, string champs, bool enService = true, string echeance = "WITHIN_WINDOW", int jours = 5) =>
            BuildingCardClient.LireFiche("{\"payload\":{\"data\":{\"building\":\"b\",\"setup_state\":\"OPERATIONAL\",\"cover_band\":\"STANDARD\","
                + "\"operational\":" + (enService ? "true" : "false") + ",\"operational_type\":\"" + type + "\",\"structural_state\":\"OPERATIONAL\","
                + "\"raid_risk\":\"LOW\",\"lapse_phase_bucket\":\"" + echeance + "\",\"days_until_maintenance_due\":" + jours + champs + "}}}");

        /// <summary>Un hôte NEUF par rendu : `ClearRows` détruit en différé, un second rendu dans la même trame compterait double.</summary>
        private Transform Rendre(BuildingCardDto carte, bool cuisson = false, string rendezVous = null)
        {
            var hote = new GameObject("FicheHost", typeof(RectTransform), typeof(Canvas)); montes.Add(hote);
            var fiche = hote.AddComponent<BuildingCardController>();
            fiche.SetBaseUrl("http://127.0.0.1:9");
            fiche.SetMountParent(hote.transform);
            fiche.enabled = false;
            fiche.RendrePourTest(carte, lab: cuisson ? new LabCookDto { cook_stage_band = "IDLE" } : null,
                rendezVous: rendezVous == null ? null : new AppointmentDto { appointment_id = "a-1", status = rendezVous, payout_band = "PENDING" });
            return hote.transform;
        }

        private static Transform[] Tous(Transform r, string nom) => r.GetComponentsInChildren<Transform>(true).Where(t => t.name == nom).ToArray();
        private static TextMeshProUGUI Valeur(Transform r) => Tous(r, "Row_entretien").Single().Find("Value").GetComponent<TextMeshProUGUI>();

        [Test]
        public void F1_UneLigneParHote_AucuneEnEcrinAsh()
        {
            string attendu = "Dans 5 j · " + MafiaCleanCity.Shell.Argent.Servi("120000");
            Transform ordinaire = Rendre(Carte("front_shop", Prix));
            Assert.AreEqual(attendu, Valeur(ordinaire).text);

            foreach (string type in new[] { "lab", "specialized_lab" })
            {
                Transform pupitre = Rendre(Carte(type, Prix), cuisson: true);
                Transform bloc = Tous(pupitre, "PupitreLaboratoire").Single();   // précondition : bien sous pupitre
                Assert.AreEqual(attendu, Valeur(pupitre).text, type);
                Transform ligne = Tous(pupitre, "Row_entretien").Single();
                Assert.AreSame(bloc.parent, ligne.parent, type + " : dans la zone d'état, pas dans le pupitre");
                Assert.AreEqual(bloc.GetSiblingIndex() + 1, ligne.GetSiblingIndex(), type + " : juste sous le pupitre");

                Assert.AreEqual(1, Tous(Rendre(Carte(type, Prix)), "Row_entretien").Length, type + " : cuisson non lue, la fiche ordinaire");
            }

            Transform ecrin = Rendre(Carte("specialized_lab", Prix), cuisson: true, rendezVous: "SCHEDULED");
            Assert.AreEqual(1, Tous(ecrin, "EcrinAsh").Length, "précondition : l'écrin est ouvert");
            Assert.IsEmpty(Tous(ecrin, "Row_entretien"));
        }

        [Test]
        public void F2_UnTravailEnCours_PasseAvantLEcheance_SansPrix()
        {
            const string travail = ",\"maintenance_in_progress\":true" + Prix;
            foreach ((string bande, int jours) in new[] { ("HARD", -20), ("CRITICAL", -40) })   // CRITICAL : sa couleur d'échéance n'est pas l'ambre
            {
                TextMeshProUGUI v = Valeur(Rendre(Carte("front_shop", travail, echeance: bande, jours: jours)));
                Assert.AreEqual(EnCours, v.text, bande);
                Assert.AreEqual(DesignTokens.Current.accentWarning, v.color, bande);
            }
            Assert.AreEqual(EnCours, Valeur(Rendre(Carte("lab", travail, echeance: "HARD", jours: -20), cuisson: true)).text, "sous pupitre aussi");
            CollectionAssert.Contains(Libelle.ClesEnRepli, "building.bloc.en_cours_fini_a_la_prochaine_aube");
        }

        [Test]
        public void F3_SansVentePossible_LEcheanceSeule()
        {
            var cas = new[]
            {
                ("clé absente", Carte("front_shop", "")),
                ("clé vide", Carte("front_shop", ",\"maintenance_cost_cents\":\"\"")),
                ("clé illisible", Carte("front_shop", ",\"maintenance_cost_cents\":\"abc\"")),
                ("pas en service", Carte("front_shop", Prix, enService: false)),
            };
            foreach ((string nom, BuildingCardDto carte) in cas)
            {
                Assert.IsNull(BuildingCardController.PrixEntretien(carte), nom);
                Assert.AreEqual("Dans 5 j", Valeur(Rendre(carte)).text, nom);
            }
            Assert.AreEqual("120000", BuildingCardController.PrixEntretien(Carte("front_shop", Prix)), "en service et prix servi");
        }
    }
}
