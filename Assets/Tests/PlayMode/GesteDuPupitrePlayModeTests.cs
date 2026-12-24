using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using MafiaCleanCity.I18n;
using MafiaCleanCity.Operational;
using Geste = MafiaCleanCity.Operational.BuildingCardController.GesteDuPupitre;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.CityMap.Tests
{
    // ② lot 2 (2026-09-23, écart ② `c4520078`, cadres 39, 40, 41, 43) — UN GESTE SELON L'ÉTAT du pupitre, sans réseau :
    //   G1  la table des états (420 cas) : la cuisson prime (une cuve qui tourne n'appelle aucun geste, même étagère vide) ; à IDLE, et à
    //       DONE caisses vides, l'étagère décide ; DONE caisses pleines ⇒ faire sortir PUIS la cuisson suivante (G10 à G12) ;
    //       cuisson non lue ou hors domaine ⇒ aucun geste
    //   G2  étagère vide ⇒ UN bouton « Commander du {précurseur SERVI} » (la clé dérive du précurseur servi) + « il en faut avant de
    //       rallumer » ; pas d'« Allumer ». L'Ash commande AUSSI (le back accepte les 6 précurseurs, 23/09) ; le mot vient de la famille
    //       `building.commande.<precursor_type>`, jamais d'une composition « Commander » + nom (D12)
    //   G3  « Allumer le feu » : le `lab` Brindle sans passes ; le `specialized_lab` Ash avec sa réplique, « Passes » (4 crans = 0..3,
    //       tranché (e)) et « ça consomme un lot de lys de verre »
    //   G4  en cuisson : AUCUN bouton du pupitre, le refus DIT avant (« Rien à faire ici. », « Repassez quand ce sera tiré »)
    //   G5  prêt : « Faire sortir la marchandise », « vers le coin de vente » (l'envoi lui-même : FaireSortirPlayModeTests)
    //   G6  les passes : crans et compte suivent le réglage ; le compte passe par la clé ICU servie `building.bloc.passes_compte`
    //   G7  chaque état demande EXACTEMENT ses clés servies de la table 37 (aucune clé inventée par le client)
    //   G8  ② lot 3 (cadre 44) : la charge SUPPLY_SOURCING retirée au joueur (DELEGATED ou RETIRED : tout sauf SELF, comme le garde
    //       serveur) — lue dans `GET /v1/meta/task-categories` ; non lue ⇒ tenue par le joueur
    //   G9  étagère vide + approvisionnement délégué ⇒ AUCUN bouton « Commander », la réplique du lieutenant et « où reprendre la main » ;
    //       allumer et sortir restent au joueur
    [Category("FicheBatiment")]
    public class GesteDuPupitrePlayModeTests
    {
        private readonly List<GameObject> montes = new List<GameObject>();

        [SetUp] public void SansCatalogue() { I18nCatalog.Oublier(); Libelle.RemettreLesCompteurs(); }

        [TearDown]
        public void TearDown()
        {
            LogAssert.ignoreFailingMessages = false;
            foreach (GameObject g in montes) if (g != null) Object.DestroyImmediate(g);
            montes.Clear();
            I18nCatalog.Oublier();
        }

        private static BuildingCardDto Carte(string type) => new BuildingCardDto
        {
            building = "b-lab", setup_state = "OPERATIONAL", cover_band = "WEAK", operational = true, operational_type = type,
            structural_state = "OPERATIONAL", seized_amount = "NONE", repair_cost = "NONE", raid_risk = "LOW",
            lab_tier_band = type == "specialized_lab" ? "BASIC" : "NONE",
        };

        private (BuildingCardController fiche, Transform racine) Rendre(string type, string feu, string etagere, string precurseur,
                                                                       int passes = 0, string etatAppro = null, bool avecLieutenant = true, string produit = null,
                                                                       string devis = "120000", string cause = null, string montee = null,
                                                                       string besoin = null, SecondaryPrecursorDto[] secondaires = null)
        {
            var host = new GameObject("FicheHost", typeof(RectTransform), typeof(Canvas));   // un Canvas À NOUS : aucun ne fuit
            montes.Add(host);
            var fiche = host.AddComponent<BuildingCardController>();
            fiche.SetBaseUrl("http://127.0.0.1:9");
            fiche.SetMountParent(host.transform);
            fiche.SetRefiningPasses(passes);   // avant le rendu : le sélecteur lit ce réglage
            BuildingCardDto carte = Carte(type);
            carte.equipment_upgrade_state = montee;
            carte.secondary_precursors_need = besoin;
            fiche.RendrePourTest(carte, produit == null ? null : new StorageDto { building = "b-lab", product_band = produit },
                feu == null ? null : new LabCookDto { building = "b-lab", substance_type = type == "specialized_lab" ? "ASH" : "BRINDLE", cook_stage_band = feu },
                etagere == null ? null : new GetOperationalPrecursorsResponseDto { building = "b-lab", stock_band = etagere, precursor_type = precurseur,
                    order_cost_cents_for_ten_units = devis, cook_blocker = cause,
                    secondary_precursors = secondaires },
                charges: etatAppro == null ? null : Charges(("SUPPLY_SOURCING", etatAppro), ("ROUTE_ASSIGNMENT", "SELF")),
                // ② bulle : un lieutenant au pupitre par défaut — sans lui, aucune réplique n'est posée (BulleDuLieutenantPlayModeTests)
                lieutenant: avecLieutenant ? new LieutenantRowDto { lieutenant_id = "lt-1", name = "Lt. Vesk", archetype = "COOK" } : null);
            return (fiche, host.transform);
        }

        private static GetMetaTaskCategoriesResponseDto Charges(params (string cle, string etat)[] lignes) => new GetMetaTaskCategoriesResponseDto
        {
            task_categories = lignes.Select(l => new TaskCategoryRowDto { category_key = l.cle, delegation_state = l.etat }).ToArray(),
        };

        private static readonly string[] BoutonsDuPupitre = { "Action_commander", "Action_allumer_le_feu", "Action_faire_sortir_la_marchandise" };

        private static Transform[] Boutons(Transform r) =>
            r.GetComponentsInChildren<Transform>(true).Where(t => BoutonsDuPupitre.Contains(t.name)).ToArray();

        private static string Texte(Transform bouton) => bouton.Find("Label").GetComponent<TextMeshProUGUI>().text;

        private static string[] Lignes(Transform r, string nom) =>
            r.GetComponentsInChildren<TextMeshProUGUI>(true).Where(t => t.name == nom).Select(t => t.text).ToArray();

        // La table du 22/12/2026 (« recuire »), ÉCRITE À LA MAIN : (feu, produit) ⇒ premier geste, second geste. Une lettre par colonne,
        // étagère NONE, LOW, MEDIUM, HIGH, non lue, chacune tenue puis déléguée. A Allumer · C Commander · D délégué · K en cuisson ·
        // S faire sortir · « . » aucun.
        private static readonly (string feu, string produit, string geste, string second)[] Table =
        {
            ("EARLY", "NONE", "KKKKKKKKKK", ".........."),
            ("EARLY", "LOW", "KKKKKKKKKK", ".........."),
            ("EARLY", "MEDIUM", "KKKKKKKKKK", ".........."),
            ("EARLY", "HIGH", "KKKKKKKKKK", ".........."),
            ("EARLY", null, "KKKKKKKKKK", ".........."),
            ("EARLY", "__HORS__", "KKKKKKKKKK", ".........."),
            ("MID", "NONE", "KKKKKKKKKK", ".........."),
            ("MID", "LOW", "KKKKKKKKKK", ".........."),
            ("MID", "MEDIUM", "KKKKKKKKKK", ".........."),
            ("MID", "HIGH", "KKKKKKKKKK", ".........."),
            ("MID", null, "KKKKKKKKKK", ".........."),
            ("MID", "__HORS__", "KKKKKKKKKK", ".........."),
            ("LATE", "NONE", "KKKKKKKKKK", ".........."),
            ("LATE", "LOW", "KKKKKKKKKK", ".........."),
            ("LATE", "MEDIUM", "KKKKKKKKKK", ".........."),
            ("LATE", "HIGH", "KKKKKKKKKK", ".........."),
            ("LATE", null, "KKKKKKKKKK", ".........."),
            ("LATE", "__HORS__", "KKKKKKKKKK", ".........."),
            ("IDLE", "NONE", "CDAAAAAAAA", ".........."),
            ("IDLE", "LOW", "SSSSSSSSSS", "CDAAAAAAAA"),
            ("IDLE", "MEDIUM", "SSSSSSSSSS", "CDAAAAAAAA"),
            ("IDLE", "HIGH", "SSSSSSSSSS", "CDAAAAAAAA"),
            ("IDLE", null, "CDAAAAAAAA", ".........."),
            ("IDLE", "__HORS__", "CDAAAAAAAA", ".........."),
            ("DONE", "NONE", "CDAAAAAAAA", ".........."),
            ("DONE", "LOW", "SSSSSSSSSS", "CDAAAAAAAA"),
            ("DONE", "MEDIUM", "SSSSSSSSSS", "CDAAAAAAAA"),
            ("DONE", "HIGH", "SSSSSSSSSS", "CDAAAAAAAA"),
            ("DONE", null, "SSSSSSSSSS", "CDAAAAAAAA"),
            ("DONE", "__HORS__", "SSSSSSSSSS", "CDAAAAAAAA"),
            (null, "NONE", "..........", ".........."),
            (null, "LOW", "..........", ".........."),
            (null, "MEDIUM", "..........", ".........."),
            (null, "HIGH", "..........", ".........."),
            (null, null, "..........", ".........."),
            (null, "__HORS__", "..........", ".........."),
            ("__HORS__", "NONE", "..........", ".........."),
            ("__HORS__", "LOW", "..........", ".........."),
            ("__HORS__", "MEDIUM", "..........", ".........."),
            ("__HORS__", "HIGH", "..........", ".........."),
            ("__HORS__", null, "..........", ".........."),
            ("__HORS__", "__HORS__", "..........", ".........."),
        };

        [Test]
        public void G1_LaTableDesEtats()
        {
            string[] etageres = { "NONE", "LOW", "MEDIUM", "HIGH", null };
            var lettre = new Dictionary<char, Geste> { ['A'] = Geste.Allumer, ['C'] = Geste.Commander, ['D'] = Geste.ApprovisionnementDelegue,
                                                       ['K'] = Geste.EnCuisson, ['S'] = Geste.FaireSortir, ['.'] = Geste.Aucun };
            int cas = 0;
            foreach (var (feu, produit, geste, second) in Table)
            for (int c = 0; c < 10; c++, cas++)
            {
                string etagere = etageres[c / 2]; bool delegue = c % 2 == 1;
                string qui = $"feu {feu ?? "non lu"} · produit {produit ?? "non lu"} · étagère {etagere ?? "non lue"} · délégué {delegue}";
                Assert.AreEqual(lettre[geste[c]], BuildingCardController.GesteSelonLEtat(feu, etagere, produit, delegue, "", ""), qui);
                Assert.AreEqual(lettre[second[c]], BuildingCardController.SecondGeste(feu, etagere, produit, delegue, "", ""), "second · " + qui);
            }
            Assert.AreEqual(Geste.Aucun, BuildingCardController.GesteSelonLEtat("", "HIGH", "LOW", false, "", ""), "feu vide : non lu");
            Assert.AreEqual(Geste.Aucun, BuildingCardController.SecondGeste("", "HIGH", "LOW", false, "", ""));
            Assert.AreEqual(420, cas, "7 feux × 5 étagères × 6 produits × 2 délégations");
            Assert.AreEqual(42, Table.Select(l => (l.feu, l.produit)).Distinct().Count(), "aucune ligne en double");
        }

        [Test]
        public void G2_EtagereVide_UnSeulGeste_CommanderLePrecurseurServi()
        {
            var (fiche, r) = Rendre("lab", "IDLE", "NONE", "PYRALIN");
            Assert.AreEqual(Geste.Commander, fiche.GesteDuPupitreAffiche);
            Transform[] b = Boutons(r);
            Assert.AreEqual(1, b.Length, "UN geste");
            Assert.AreEqual("Action_commander", b[0].name);
            Assert.AreEqual("Commander du Pyralin", Texte(b[0]), "le mot du précurseur SERVI");
            Assert.IsTrue(Libelle.ClesEnRepli.Contains("building.commande.pyralin"), "la famille indexée par la valeur servie");
            CollectionAssert.Contains(Lignes(r, "Bloc"), "il en faut avant de rallumer");

            // L'Ash à étagère vide commande SON précurseur servi (GLASS_LILY), avec la clé de SA valeur.
            var (ash, ra) = Rendre("specialized_lab", "IDLE", "NONE", "GLASS_LILY");
            Assert.AreEqual(Geste.Commander, ash.GesteDuPupitreAffiche);
            Assert.AreEqual("Commander du lys de verre", Texte(Boutons(ra).Single()));
            Assert.IsTrue(Libelle.ClesEnRepli.Contains("building.commande.glass_lily"));
            Assert.IsFalse(Libelle.ClesEnRepli.Any(k => k.StartsWith("building.action.commander_du_")),
                "plus de clé dérivée « commander_du_<x> » : la famille est `building.commande.*`");
        }

        // Prix exacts (ruling 22/12) : le montant SERVI des 10 unités est dit AVANT le geste, en FR comme en EN ; sans lui, aucun geste.
        [Test]
        public void G2bis_LePrixEstDitAvantLeGeste_SansLui_PasDeBouton()
        {
            var (_, r) = Rendre("lab", "IDLE", "NONE", "PYRALIN", devis: "281000");
            CollectionAssert.Contains(Lignes(r, "Bloc"), "2" + MafiaCleanCity.Shell.Argent.EspaceFine + "810" + MafiaCleanCity.Shell.Argent.EspaceFine + "€ partent du compte.");

            I18nCatalog.ChargerPourTest("en", new Dictionary<string, string>
            {
                ["building.bloc.commande_part_du_compte"] = "{montant} leaves your account.",
            });
            var (_, en) = Rendre("lab", "IDLE", "NONE", "PYRALIN", devis: "281000");
            CollectionAssert.Contains(Lignes(en, "Bloc"), "$2,810 leaves your account.");

            // CONTRÔLE POSITIF : un trou mal nommé (`{amount}`) n'atteint jamais l'écran
            I18nCatalog.ChargerPourTest("en", new Dictionary<string, string>
            {
                ["building.bloc.commande_part_du_compte"] = "{amount} leaves your account.",
            });
            var (_, faux) = Rendre("lab", "IDLE", "NONE", "PYRALIN", devis: "281000");
            Assert.IsFalse(Lignes(faux, "Bloc").Any(t => t.Contains("{")), "aucune accolade à l'écran");

            I18nCatalog.Oublier();
            foreach (string absent in new[] { null, "" })
            {
                var (fiche, sans) = Rendre("lab", "IDLE", "NONE", "PYRALIN", devis: absent);
                Assert.AreEqual(Geste.Commander, fiche.GesteDuPupitreAffiche, "l'état commande toujours");
                Assert.IsEmpty(Boutons(sans), "sans prix servi, aucun bouton");
                CollectionAssert.AreEqual(new[] { "Le prix n’est pas arrivé. Pas de commande sans prix." }, Lignes(sans, "Bloc"));
            }
            var (_, second) = Rendre("lab", "DONE", "NONE", "PYRALIN", produit: "MEDIUM", devis: "281000");
            CollectionAssert.Contains(Lignes(second, "Bloc"), "2" + MafiaCleanCity.Shell.Argent.EspaceFine + "810" + MafiaCleanCity.Shell.Argent.EspaceFine + "€ partent du compte.",
                "le second geste (recuire) dit le prix aussi");
        }

        [Test]
        public void G3_Allumer_LeLaboSansPasses_LAshAvecSesPasses()
        {
            var (brindle, rb) = Rendre("lab", "IDLE", "LOW", "PYRALIN");
            Assert.AreEqual(Geste.Allumer, brindle.GesteDuPupitreAffiche);
            Assert.AreEqual("Allumer le feu", Texte(Boutons(rb).Single()));
            Assert.IsNull(rb.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "Row_passes"),
                "un lab Brindle n'a pas de passes (tranché (a) ; 422 au-delà de 0)");
            Assert.IsEmpty(Lignes(rb, "Replique"));
            Assert.IsEmpty(Lignes(rb, "Bloc"), "« ça consomme un lot de lys de verre » nomme le précurseur d'Ash : pas sur un lab");

            var (_, ra) = Rendre("specialized_lab", "IDLE", "MEDIUM", "GLASS_LILY");
            Assert.AreEqual("Allumer le feu", Texte(Boutons(ra).Single()));
            Transform passes = ra.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "Row_passes");
            Assert.IsNotNull(passes, "l'Ash choisit ses passes avant d'allumer");
            Assert.AreEqual("Passes", passes.Find("Label").GetComponent<TextMeshProUGUI>().text);
            Assert.AreEqual(4, passes.Find("Crans").childCount, "tranché (e) : 4 crans = le domaine 0..3");
            CollectionAssert.AreEqual(new[] { "«\u00A0L’étagère est refaite. Dites-moi combien de passes, et j’allume.\u00A0»" }, Lignes(ra, "Replique"));
            CollectionAssert.Contains(Lignes(ra, "Bloc"), "ça consomme un lot de lys de verre");
            Assert.IsFalse(ra.GetComponentsInChildren<TextMeshProUGUI>(true).Any(t => t.text.Contains("Refine") || t.text.Contains("PASSES DE")),
                "plus de « - Refine » / « PASSES DE RAFFINAGE » (anglais et FAUX à l'écart)");
        }

        [Test]
        public void G4_EnCuisson_AucunBouton_LeRefusDitAvant()
        {
            var (fiche, r) = Rendre("lab", "MID", "NONE", "PYRALIN");
            Assert.AreEqual(Geste.EnCuisson, fiche.GesteDuPupitreAffiche);
            Assert.IsEmpty(Boutons(r), "une cuve qui tourne : ni commande ni allumage — le 409 est dit, pas provoqué");
            CollectionAssert.AreEqual(new[] { "Rien à faire ici.", "Repassez quand ce sera tiré" }, Lignes(r, "Bloc"));
            CollectionAssert.AreEqual(new[] { "«\u00A0Ça monte comme il faut. Si j’ouvre maintenant, je perds tout.\u00A0»",
                                              "— et ne me lancez pas une deuxième cuve tant que celle-là tourne." }, Lignes(r, "Replique"));
        }

        [Test]
        public void G5_Pret_FaireSortir_VersLeCoinDeVente()
        {
            var (fiche, r) = Rendre("lab", "DONE", "LOW", "PYRALIN");
            Assert.AreEqual(Geste.FaireSortir, fiche.GesteDuPupitreAffiche);
            CollectionAssert.AreEqual(new[] { "Action_faire_sortir_la_marchandise", "Action_allumer_le_feu" }, Boutons(r).Select(b => b.name).ToArray(),
                "caisses non lues : faire sortir d'abord, et la cuisson suivante reste possible");
            Transform sortir = Boutons(r).First();
            Assert.AreEqual("Faire sortir la marchandise", Texte(sortir));
            Assert.IsTrue(sortir.GetComponent<Button>().interactable, "un geste vivant, jamais un bouton éteint");
            CollectionAssert.AreEqual(new[] { "vers le coin de vente" }, Lignes(r, "Bloc"));

            var (aucun, ra) = Rendre("lab", null, "LOW", "PYRALIN");
            Assert.AreEqual(Geste.Aucun, aucun.GesteDuPupitreAffiche);
            Assert.IsEmpty(Boutons(ra), "cuisson non lue : aucun geste proposé sur un état inconnu");
        }

        [Test]
        public void G6_LesPasses_CransEtCompteSuiventLeReglage()
        {
            CollectionAssert.AreEqual(new[] { "pas du tout", "1 passe", "2 passes", "3 passes" },
                Enumerable.Range(0, 4).Select(BuildingCardController.RefiningPassesLabel).ToArray());
            var (_, r) = Rendre("specialized_lab", "IDLE", "HIGH", "GLASS_LILY", passes: 2);
            Transform row = r.GetComponentsInChildren<Transform>(true).First(t => t.name == "Row_passes");
            Assert.AreEqual(3, row.Find("Crans").Cast<Transform>().Count(c => c.name == "CranAllume"), "2 passes : les crans 0, 1 et 2");
            Assert.AreEqual("2 passes", row.Find("Value").GetComponent<TextMeshProUGUI>().text);

            I18nCatalog.ChargerPourTest("en", new Dictionary<string, string>
            {
                ["building.bloc.passes_compte"] = "{passes, plural, =0 {not at all} one {# pass} other {# passes}}",
            });
            Assert.AreEqual("1 pass", BuildingCardController.RefiningPassesLabel(1), "le pluriel ICU servi");
            Assert.AreEqual("not at all", BuildingCardController.RefiningPassesLabel(0));
        }

        [Test]
        public void G7_ChaqueEtatDemandeExactementSesClesServies()
        {
            var attendues = new Dictionary<(string type, string feu, string etagere), string[]>
            {
                [("lab", "IDLE", "NONE")] = new[] { "building.commande.pyralin", "building.bloc.commande_part_du_compte", "building.bloc.il_en_faut_avant_de_rallumer" },
                [("specialized_lab", "IDLE", "NONE")] = new[] { "building.commande.glass_lily", "building.bloc.commande_part_du_compte", "building.bloc.il_en_faut_avant_de_rallumer" },
                [("lab", "IDLE", "LOW")] = new[] { "building.action.allumer_le_feu" },
                [("specialized_lab", "IDLE", "LOW")] = new[] { "building.action.allumer_le_feu", "famille.archetype.cuisinier",
                    "building.replique.l_etagere_est_refaite_dites_moi_combien_de_passes_et_j_allume",
                    "building.row.passes", "building.bloc.passes_compte", "building.bloc.ca_consomme_un_lot_de_lys_de_verre" },
                [("lab", "MID", "LOW")] = new[] { "building.bloc.rien_a_faire_ici", "building.bloc.repassez_quand_ce_sera_tire", "famille.archetype.cuisinier",
                    "building.replique.ca_monte_comme_il_faut_si_j_ouvre_maintenant_je_perds_tout",
                    "building.replique.et_ne_me_lancez_pas_une_deuxieme_cuve_tant_que_celle_la_tourne" },
                [("lab", "DONE", "LOW")] = new[] { "building.action.faire_sortir_la_marchandise", "building.action.allumer_le_feu", "building.bloc.vers_le_coin_de_vente", "famille.archetype.cuisinier",
                    "building.replique.c_est_tire_ca_ne_peut_pas_dormir_ici_chaque_nuit_que_ca_reste_c_est_une_nuit_de_trop" },
            };
            // Le FOND : les clés du reste de la fiche, mesurées sur la MÊME fiche sans cuisson lue (aucun geste), puis retirées ; seule
            // l'échelle « le feu » (absente du fond) est retirée par son nom.
            foreach (var kv in attendues)
            {
                string precurseur = kv.Key.type == "lab" ? "PYRALIN" : "GLASS_LILY";
                Libelle.RemettreLesCompteurs();
                Rendre(kv.Key.type, null, kv.Key.etagere, precurseur);
                var fond = new HashSet<string>(Libelle.ClesEnRepli);
                Libelle.RemettreLesCompteurs();
                Rendre(kv.Key.type, kv.Key.feu, kv.Key.etagere, precurseur);
                var propres = Libelle.ClesEnRepli.Where(k => !fond.Contains(k) && k != "building.row.le_feu"
                                                             && !k.StartsWith("building.cook_stage.")).ToArray();
                CollectionAssert.AreEquivalent(kv.Value, propres, $"{kv.Key} : les clés du geste, exactement");
            }

            // ② lot 3 : l'état délégué, mesuré contre le MÊME fond (même fiche, cuisson non lue)
            Libelle.RemettreLesCompteurs();
            Rendre("lab", null, "NONE", "PYRALIN", etatAppro: "DELEGATED");
            var fondDelegue = new HashSet<string>(Libelle.ClesEnRepli);
            Libelle.RemettreLesCompteurs();
            Rendre("lab", "IDLE", "NONE", "PYRALIN", etatAppro: "DELEGATED");
            CollectionAssert.AreEquivalent(new[]
            {
                "famille.archetype.cuisinier",
                "building.replique.l_approvisionnement_c_est_moi_maintenant_vous_me_l_avez_confie_je_commande_quand_il_faut",
                "building.bloc.vous_ne_passez_plus_les_commandes_vous_meme",
                "building.bloc.reprendre_la_main_se_fait_depuis_la_famille_pas_depuis_le_labo",
            }, Libelle.ClesEnRepli.Where(k => !fondDelegue.Contains(k) && k != "building.row.le_feu" && !k.StartsWith("building.cook_stage.")).ToArray(),
                "délégué : les clés du cadre 44, exactement — et PAS `building.commande.*`");

            // Palier C1 : montée en cours, lignes de secondaires, liste vide — contre le même fond.
            string[] Propres(string etagere, string cause, string montee, SecondaryPrecursorDto[] secondaires)
            {
                Libelle.RemettreLesCompteurs();
                Rendre("lab", null, etagere, "PYRALIN", montee: montee, besoin: "NOW", secondaires: secondaires);
                var socle = new HashSet<string>(Libelle.ClesEnRepli);
                Libelle.RemettreLesCompteurs();
                Rendre("lab", "IDLE", etagere, "PYRALIN", cause: cause, montee: montee, besoin: "NOW", secondaires: secondaires);
                return Libelle.ClesEnRepli.Where(k => !socle.Contains(k) && k != "building.row.le_feu" && !k.StartsWith("building.cook_stage.")).ToArray();
            }
            CollectionAssert.AreEquivalent(new[] { "building.bloc.labo_a_l_arret" },
                Propres("LOW", "NONE", "IN_PROGRESS", null), "à l'arrêt");
            CollectionAssert.AreEquivalent(new[] { "building.commande.thalmite", "building.bloc.commande_part_du_compte",
                    "building.bloc.ingredient_en_route", "building.precursor.garnet_salt" },
                Propres("LOW", "THALMITE", "AVAILABLE", new[]
                {
                    new SecondaryPrecursorDto { precursor_type = "THALMITE", order_cost_cents_for_ten_units = "15000000" },
                    new SecondaryPrecursorDto { precursor_type = "GARNET_SALT", has_pending_order = true },
                }), "un secondaire à commander, l'autre en route : aucune phrase d'ingrédient en plus");
            CollectionAssert.AreEquivalent(new[] { "building.commande.pyralin", "building.bloc.commande_part_du_compte",
                    "building.bloc.il_en_faut_avant_de_rallumer", "building.bloc.manque_un_ingredient" },
                Propres("NONE", "THALMITE", "AVAILABLE", null), "liste vide, étagère vide");
        }

        private static string[] Noms(Transform r) => Boutons(r).Select(b => b.name).ToArray();
        private const string CestTire = "«\u00A0C’est tiré. Ça ne peut pas dormir ici — chaque nuit que ça reste, c’est une nuit de trop.\u00A0»";

        // « Recuire » (22/12/2026) : DONE reste servi jusqu'à la cuisson suivante — sans ces gestes, un labo ne cuisait qu'une fois.
        [Test]
        public void G10_Pret_CaissesVides_LeLaboEstAuRepos_FeuEteint()
        {
            var (fiche, r) = Rendre("lab", "DONE", "LOW", "PYRALIN", produit: "NONE");
            CollectionAssert.AreEqual(new[] { "Action_allumer_le_feu" }, Noms(r));
            Assert.AreEqual(Geste.Aucun, fiche.SecondGesteAffiche);
            Transform feu = r.GetComponentsInChildren<Transform>(true).First(t => t.name == "Row_le_feu");
            Assert.AreEqual("Éteint", feu.Find("Value").GetComponent<TextMeshProUGUI>().text);
            Assert.AreEqual(1, feu.Find("Crans").Cast<Transform>().Count(c => c.name == "CranAllume"));
        }

        [Test]
        public void G11_Pret_CaissesPleines_FaireSortirPuisLaCuissonSuivante()
        {
            var (allume, ra) = Rendre("lab", "DONE", "LOW", "PYRALIN", produit: "MEDIUM");
            CollectionAssert.AreEqual(new[] { "Action_faire_sortir_la_marchandise", "Action_allumer_le_feu" }, Noms(ra));
            Assert.AreEqual(Geste.Allumer, allume.SecondGesteAffiche);

            var (_, rc) = Rendre("lab", "DONE", "NONE", "PYRALIN", produit: "MEDIUM");
            CollectionAssert.AreEqual(new[] { "Action_faire_sortir_la_marchandise", "Action_commander" }, Noms(rc));

            var (_, rd) = Rendre("lab", "DONE", "NONE", "PYRALIN", etatAppro: "DELEGATED", produit: "MEDIUM");
            CollectionAssert.AreEqual(new[] { "Action_faire_sortir_la_marchandise" }, Noms(rd), "la commande est au lieutenant");
            CollectionAssert.AreEqual(new[] { "vers le coin de vente", "Vous ne passez plus les commandes vous-même.",
                                              "Reprendre la main se fait depuis la Famille, pas depuis le labo." }, Lignes(rd, "Bloc"));
            CollectionAssert.AreEqual(new[] { CestTire }, Lignes(rd, "Replique"), "une seule voix par état : pas la réplique du second geste");
        }

        // Revue ⊥ r1 : la commande part ou non, mais la relecture échoue (port fermé) — aucun bouton de l'ancien état ne doit rester.
        [UnityTest]
        public IEnumerator G13_RelectureEnEchec_PlusAucunBouton_LaPhraseReste_UnSecondToucherEstIgnore()
        {
            LogAssert.ignoreFailingMessages = true;   // « [BuildingCard] load failed » est attendu
            var (fiche, r) = Rendre("lab", "IDLE", "NONE", "PYRALIN");
            fiche.enabled = false;   // pas de `Start` : il se connecterait
            Assert.AreEqual(1, Boutons(r).Length, "contrôle : « Commander » est posé");
            IEnumerator premier = fiche.OrderPrecursor("PYRALIN", 10), second = fiche.OrderPrecursor("PYRALIN", 10);
            Assert.IsTrue(premier.MoveNext(), "le premier toucher part");
            Assert.IsFalse(second.MoveNext(), "le second, dans la même trame, est ignoré");
            yield return premier.Current;
            while (premier.MoveNext()) yield return premier.Current;
            yield return null;   // l'ancienne barre d'actions est détruite en fin de trame
            Assert.IsNotNull(fiche.CardError, "contrôle : la relecture a échoué");
            Assert.IsEmpty(Boutons(r));
            Assert.AreEqual("Impossible de commander.", r.GetComponentsInChildren<TextMeshProUGUI>(true).Single(t => t.name == "ActionStatus").text);
            yield return new WaitForSecondsRealtime(BuildingCardController.DelaiAvantDePayerLEntretien + 0.1f);   // garde des débits
            IEnumerator apres = fiche.OrderPrecursor("PYRALIN", 10);
            Assert.IsTrue(apres.MoveNext(), "le verrou est retombé");
            (apres as System.IDisposable)?.Dispose();
        }

        [Test]
        public void G12_Ash_Pret_LesPassesSontOffertes_SansSecondeVoix()
        {
            var (_, r) = Rendre("specialized_lab", "DONE", "LOW", "GLASS_LILY", produit: "MEDIUM");
            CollectionAssert.AreEqual(new[] { "Action_allumer_le_feu" }, Noms(r), "l'Ash ne sort pas vers la rue");
            Assert.IsNotNull(r.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "Row_passes"), "les passes de la cuisson suivante");
            CollectionAssert.AreEqual(new[] { CestTire }, Lignes(r, "Replique"));

            // Palier C1 : IDLE avec des caisses — rien à poster vers la rue, et l'allumage reste en second.
            var (ash, ri) = Rendre("specialized_lab", "IDLE", "LOW", "GLASS_LILY", produit: "MEDIUM");
            Assert.AreEqual(Geste.FaireSortir, ash.GesteDuPupitreAffiche);
            Assert.AreEqual(Geste.Allumer, ash.SecondGesteAffiche);
            CollectionAssert.AreEqual(new[] { "Action_allumer_le_feu" }, Noms(ri), "aucun bouton d'envoi, donc aucun POST");
            Assert.IsNotNull(ri.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "Row_passes"));
        }

        // L2-b, ÉCRITE À LA MAIN : au repos, (cause servie) ⇒ le geste. Colonnes : étagère NONE tenue, NONE déléguée, LOW tenue, LOW
        // déléguée. A Allumer · C Commander · D délégué · I ingrédient manquant. Palier C1 : un secondaire délégué dit « délégué ».
        private static readonly (string cause, string repos)[] TableDesCauses =
        {
            ("NONE", "AAAA"),
            ("PRIMARY", "CDCD"),
            ("THALMITE", "CDID"),
            ("GARNET_SALT", "CDID"),
            ("", "CDAA"),
            (null, "CDAA"),
            ("__HORS__", "CDAA"),
        };

        [Test]
        public void G14_LaCauseRemplaceLAxeEtagere_LAxeDuFeuResteEnTete()
        {
            var lettre = new Dictionary<char, Geste> { ['A'] = Geste.Allumer, ['C'] = Geste.Commander,
                                                       ['D'] = Geste.ApprovisionnementDelegue, ['I'] = Geste.IngredientManquant };
            foreach (var (cause, repos) in TableDesCauses)
            for (int c = 0; c < 4; c++)
            {
                string etagere = c < 2 ? "NONE" : "LOW"; bool delegue = c % 2 == 1;
                Geste attendu = lettre[repos[c]];
                // (feu, produit) ⇒ premier geste, second geste
                foreach (var (feu, produit, geste, second) in new[]
                {
                    ("IDLE", "MEDIUM", Geste.FaireSortir, attendu),
                    ("IDLE", "NONE", attendu, Geste.Aucun),
                    ("DONE", "NONE", attendu, Geste.Aucun),
                    ("DONE", "MEDIUM", Geste.FaireSortir, attendu),
                    ("EARLY", "MEDIUM", Geste.EnCuisson, Geste.Aucun),
                    ("MID", "NONE", Geste.EnCuisson, Geste.Aucun),
                    ("LATE", "NONE", Geste.EnCuisson, Geste.Aucun),
                    ((string)null, "MEDIUM", Geste.Aucun, Geste.Aucun),
                    ("", "MEDIUM", Geste.Aucun, Geste.Aucun),
                })
                {
                    string qui = $"cause {cause ?? "null"} · feu {feu ?? "non lu"} · produit {produit} · étagère {etagere} · délégué {delegue}";
                    Assert.AreEqual(geste, BuildingCardController.GesteSelonLEtat(feu, etagere, produit, delegue, cause, ""), qui);
                    Assert.AreEqual(second, BuildingCardController.SecondGeste(feu, etagere, produit, delegue, cause, ""), "second · " + qui);
                }
            }
        }

        private const string IlManque = "Au repos\u00A0: il manque un ingrédient, pas de la matière première.";
        private const string IlManqueAvantDeRallumer = "Il manque un ingrédient avant de rallumer.";

        [Test]
        public void G15_IngredientSecondaireManquant_LaLigne_AucunBouton()
        {
            var (fiche, r) = Rendre("lab", "IDLE", "LOW", "PYRALIN", cause: "THALMITE");
            Assert.AreEqual(Geste.IngredientManquant, fiche.GesteDuPupitreAffiche);
            CollectionAssert.AreEqual(new[] { IlManque }, Lignes(r, "Bloc"));
            Assert.IsEmpty(Boutons(r), "ni « commander » ni « allumer_le_feu »");
            Assert.IsTrue(Libelle.ClesEnRepli.Contains("famille.vide.manque_un_ingredient"));

            var (pret, rp) = Rendre("lab", "DONE", "LOW", "PYRALIN", produit: "MEDIUM", cause: "GARNET_SALT");
            Assert.AreEqual(Geste.IngredientManquant, pret.SecondGesteAffiche);
            CollectionAssert.AreEqual(new[] { "Action_faire_sortir_la_marchandise" }, Noms(rp));
            CollectionAssert.AreEqual(new[] { "vers le coin de vente", IlManque }, Lignes(rp, "Bloc"));
        }

        // Épinglé : étagère NONE et secondaire manquant ⇒ le primaire manque aussi, « Commander » reste, avec la phrase du palier C1 et
        // jamais « pas de la matière première », qui serait fausse.
        [Test]
        public void G16_EtagereVideEtThalmite_OnCommandeLePrimaire_EtUnIngredientManqueEncore()
        {
            var (fiche, r) = Rendre("lab", "IDLE", "NONE", "PYRALIN", cause: "THALMITE");
            Assert.AreEqual(Geste.Commander, fiche.GesteDuPupitreAffiche);
            Assert.AreEqual("Commander du Pyralin", Texte(Boutons(r).Single()));
            CollectionAssert.DoesNotContain(Lignes(r, "Bloc"), IlManque);
            CollectionAssert.Contains(Lignes(r, "Bloc"), IlManqueAvantDeRallumer);

            var (delegue, rd) = Rendre("lab", "IDLE", "NONE", "PYRALIN", etatAppro: "DELEGATED", cause: "THALMITE");
            Assert.AreEqual(Geste.ApprovisionnementDelegue, delegue.GesteDuPupitreAffiche);
            CollectionAssert.DoesNotContain(Lignes(rd, "Bloc"), IlManque);
            CollectionAssert.Contains(Lignes(rd, "Bloc"), IlManqueAvantDeRallumer);
        }

        [Test]
        public void G8_LApprovisionnementDelegue_ToutSaufSelf_NonLuVautTenu()
        {
            Assert.IsFalse(BuildingCardController.ApprovisionnementDelegue(null), "charges non lues : tenu par le joueur");
            Assert.IsFalse(BuildingCardController.ApprovisionnementDelegue(new GetMetaTaskCategoriesResponseDto()));
            Assert.IsFalse(BuildingCardController.ApprovisionnementDelegue(Charges(("SUPPLY_SOURCING", "SELF"))));
            Assert.IsTrue(BuildingCardController.ApprovisionnementDelegue(Charges(("SUPPLY_SOURCING", "DELEGATED"))));
            Assert.IsTrue(BuildingCardController.ApprovisionnementDelegue(Charges(("SUPPLY_SOURCING", "RETIRED"))),
                "RETIRED aussi : le garde serveur refuse tout sauf SELF");
            Assert.IsFalse(BuildingCardController.ApprovisionnementDelegue(Charges(("ROUTE_ASSIGNMENT", "DELEGATED"), ("SUPPLY_SOURCING", "SELF"))),
                "une AUTRE charge déléguée ne retire pas la commande");
            Assert.IsFalse(BuildingCardController.ApprovisionnementDelegue(Charges(("SUPPLY_SOURCING", null))), "état absent : non lu");
        }

        [Test]
        public void G9_Delegue_AucunCommander_LeLieutenantParle_EtOnSaitOuReprendreLaMain()
        {
            var (fiche, r) = Rendre("lab", "IDLE", "NONE", "PYRALIN", etatAppro: "DELEGATED");
            Assert.AreEqual(Geste.ApprovisionnementDelegue, fiche.GesteDuPupitreAffiche);
            Assert.IsEmpty(Boutons(r), "la commande est au lieutenant : aucun bouton qui finirait en 409 CATEGORY_DELEGATED");
            CollectionAssert.AreEqual(new[] { "«\u00A0L’approvisionnement, c’est moi maintenant — vous me l’avez confié. Je commande quand il faut.\u00A0»" },
                Lignes(r, "Replique"));
            CollectionAssert.AreEqual(new[] { "Vous ne passez plus les commandes vous-même.",
                                              "Reprendre la main se fait depuis la Famille, pas depuis le labo." }, Lignes(r, "Bloc"));

            var (allume, ra) = Rendre("lab", "IDLE", "HIGH", "PYRALIN", etatAppro: "DELEGATED");
            Assert.AreEqual(Geste.Allumer, allume.GesteDuPupitreAffiche, "l'allumage n'est pas la charge déléguée");
            Assert.AreEqual("Allumer le feu", Texte(Boutons(ra).Single()));

            var (tenu, _) = Rendre("lab", "IDLE", "NONE", "PYRALIN", etatAppro: "SELF");
            Assert.AreEqual(Geste.Commander, tenu.GesteDuPupitreAffiche, "contrôle : SELF commande");
        }
    }
}
