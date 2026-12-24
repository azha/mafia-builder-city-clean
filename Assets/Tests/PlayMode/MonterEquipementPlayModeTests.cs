using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using MafiaCleanCity.I18n;
using MafiaCleanCity.Operational;
using Offre = MafiaCleanCity.Operational.BuildingCardController.OffreDeMontee;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.CityMap.Tests
{
    // Palier-équipement C2 (design `2026-12-24-palier-equipement.md` @a6615265, §4.3 et §4.4) :
    //   M1  §4.3, chaque condition retirée une à une ⇒ pas d'offre ; les durées "", "0", non numériques
    //   M2  rendu : raffinerie, délégué en 1→2 (`hold` absent / "NONE"), feu MID, au maximum, solde court
    //   M3  un toucher (ou deux) annonce sans payer ; la confirmation paie UNE fois, « upgrading » et le solde exact
    //   M4  refus du serveur ; fiche qui ne remplit plus §4.3 ; autre bâtiment pendant la relecture
    //   M5  commander depuis l'annonce la laisse ouverte, et le solde tombé sous le prix éteint le bouton qui paie
    //   M6  les places à l'écran : « Pas maintenant » prend celle d'« Améliorer » ; l'entretien payé ferme l'annonce de montée
    //       ; l'annonce d'entretien affichée retire « Améliorer », « Pas maintenant » le rend
    //   G   garde des débits : « Commander » arrivé sous le doigt après la montée ; entretien apparu ou disparu pendant la relecture
    // Contrôles positifs (NON joués) : lire `upgraded` ⇒ M3 rougit (« Amélioration lancée ») ; poster depuis le premier bouton ⇒ M3 rougit
    //   (0 POST) ; ignorer `hold` ⇒ M1 et M2 rougissent.
    [Category("FicheBatiment")]
    public class MonterEquipementPlayModeTests
    {
        private const string Ouvrir = "ameliorer_l_equipement", Payer = "arreter_le_labo_et_ameliorer";
        private const string Perdue = "La cuisson en cours sera perdue.";
        private const string Deux = "Ensuite, chaque cuisson demandera aussi de la Thalmite et du sel de grenat.";
        private const string Lieutenant = "Votre lieutenant les commandera après les travaux, si la caisse suit. Le labo attendra la livraison.";
        private const string Confiees = "Cette amélioration demande deux ingrédients de plus. Reprenez d’abord les commandes.";
        private const string Prix = "50000000";

        private readonly List<GameObject> montes = new List<GameObject>();

        [SetUp] public void SansCatalogue() => I18nCatalog.Oublier();

        [TearDown]
        public void Demonter()
        {
            LogAssert.ignoreFailingMessages = false;
            if (ecouteur != null) { ecouteur.Close(); ecouteur = null; }
            foreach (GameObject g in montes) if (g != null) Object.DestroyImmediate(g);
            montes.Clear();
            I18nCatalog.Oublier();
        }

        private static BuildingCardDto Carte() => new BuildingCardDto
        {
            building = "b", setup_state = "OPERATIONAL", operational = true, operational_type = "lab", structural_state = "OPERATIONAL",
            seized_amount = "NONE", repair_cost = "NONE", raid_risk = "LOW", cover_band = "WEAK", equipment_upgrade_state = "AVAILABLE",
            equipment_upgrade_offline_days = "7", next_tier_upgrade_cost_cents = Prix, secondary_precursors_need = "AFTER_UPGRADE",
        };

        private static SecondaryPrecursorDto[] LesDeux() => new[] { "THALMITE", "GARNET_SALT" }
            .Select(t => new SecondaryPrecursorDto { precursor_type = t, order_cost_cents_for_ten_units = "15000000" }).ToArray();

        private static GetMetaTaskCategoriesResponseDto Charges(string etat) => new GetMetaTaskCategoriesResponseDto
        {
            task_categories = new[] { new TaskCategoryRowDto { category_key = "SUPPLY_SOURCING", delegation_state = etat } },
        };

        // ----- M1

        [Test]
        public void M1_ChaqueConditionRetiree_PasDOffre()
        {
            Offre Juger(System.Action<BuildingCardDto> retirer = null, string feu = "IDLE", SecondaryPrecursorDto[] secondaires = null,
                        GetMetaTaskCategoriesResponseDto charges = null, string hold = null)
            {
                BuildingCardDto c = Carte();
                retirer?.Invoke(c);
                return BuildingCardController.MonteeProposee(c, feu, secondaires ?? LesDeux(), charges ?? Charges("SELF"), hold);
            }

            Assert.AreEqual(Offre.Bouton, Juger(), "précondition : tout est réuni");
            foreach (string feu in new[] { "DONE", "EARLY", "MID", "LATE" }) Assert.AreEqual(Offre.Bouton, Juger(feu: feu), feu);
            var sans = new (string nom, System.Action<BuildingCardDto> retirer)[]
            {
                ("raffinerie", c => c.operational_type = "refinery"), ("presse", c => c.operational_type = "press_house"),
                ("hors service", c => c.operational = false), ("en cours", c => c.equipment_upgrade_state = "IN_PROGRESS"),
                ("au maximum", c => c.equipment_upgrade_state = "AT_MAX"), ("sans objet", c => c.equipment_upgrade_state = "NOT_APPLICABLE"),
                ("vieux back", c => c.equipment_upgrade_state = ""), ("prix absent", c => c.next_tier_upgrade_cost_cents = null),
                ("prix illisible", c => c.next_tier_upgrade_cost_cents = "abc"), ("besoin NONE", c => c.secondary_precursors_need = "NONE"),
                ("besoin vide", c => c.secondary_precursors_need = ""),
            };
            foreach ((string nom, System.Action<BuildingCardDto> retirer) in sans) Assert.AreEqual(Offre.Aucune, Juger(retirer), nom);
            foreach (string jours in new[] { "", null, "0", "00", "-7", "7.5", "sept" })
                Assert.AreEqual(Offre.Aucune, Juger(c => c.equipment_upgrade_offline_days = jours), "durée « " + jours + " »");
            Assert.AreEqual(Offre.Bouton, Juger(c => c.equipment_upgrade_offline_days = "10"));
            foreach (string feu in new[] { "", null, "__HORS__" }) Assert.AreEqual(Offre.Aucune, Juger(feu: feu), "feu non lu");
            Assert.AreEqual(Offre.Aucune, Juger(secondaires: new SecondaryPrecursorDto[0]), "secondaires non servis");
            Assert.AreEqual(Offre.Aucune, Juger(secondaires: LesDeux().Take(1).ToArray()), "une seule ligne");
            Assert.AreEqual(Offre.Aucune, Juger(charges: new GetMetaTaskCategoriesResponseDto()), "charges non lues");

            foreach (string hold in new[] { null, "" })
                Assert.AreEqual(Offre.CommandesConfiees, Juger(charges: Charges("DELEGATED"), hold: hold), "délégué sans acheteur");
            foreach (string hold in new[] { "NONE", "LOW_CASH" })
                Assert.AreEqual(Offre.Bouton, Juger(charges: Charges("DELEGATED"), hold: hold), hold);

            // 2→3 et au-delà (NOW) : ni secondaires ni charges ne comptent.
            BuildingCardDto now = Carte();
            now.secondary_precursors_need = "NOW";
            Assert.AreEqual(Offre.Bouton, BuildingCardController.MonteeProposee(now, "IDLE", null, null, null));
        }

        // ----- M2

        private BuildingCardController Fiche(string url = "http://127.0.0.1:9")
        {
            var hote = new GameObject("FicheHost", typeof(RectTransform), typeof(Canvas)); montes.Add(hote);
            var fiche = hote.AddComponent<BuildingCardController>();
            fiche.enabled = false;
            fiche.SetBaseUrl(url);
            fiche.SetMountParent(hote.transform);
            fiche.BuildingId = "b";
            fiche.SetToken("jeton");
            return fiche;
        }

        private BuildingCardController Rendre(BuildingCardDto carte, string feu = "IDLE", string appro = "SELF", string hold = null,
                                              string solde = null)
        {
            BuildingCardController fiche = Fiche();
            fiche.RendrePourTest(carte, lab: new LabCookDto { building = "b", substance_type = "BRINDLE", cook_stage_band = feu },
                precursors: new GetOperationalPrecursorsResponseDto
                {
                    building = "b", precursor_type = "PYRALIN", stock_band = "LOW", cook_blocker = "NONE", secondary_precursors = LesDeux(),
                    delegated_supply = hold == null ? null : new DelegatedSupplyDto { hold = hold },
                }, charges: Charges(appro), solde: solde);
            return fiche;
        }

        private static Button LeBouton(BuildingCardController f, string id) =>
            f.GetComponentsInChildren<Button>(true).SingleOrDefault(b => b.name == "Action_" + id);
        private static string Mot(Button b) => b.GetComponentInChildren<TextMeshProUGUI>().text;
        private static string Texte(BuildingCardController f, string nom) =>
            f.GetComponentsInChildren<TextMeshProUGUI>(true).SingleOrDefault(t => t.name == nom)?.text;
        private static string[] Lignes(BuildingCardController f) =>
            f.GetComponentsInChildren<TextMeshProUGUI>(true).Where(t => t.name == "Bloc").Select(t => t.text).ToArray();

        [Test]
        public void M2_QuiVoitLeBouton()
        {
            Assert.AreEqual("Améliorer l’équipement", Mot(LeBouton(Rendre(Carte()), Ouvrir)));

            BuildingCardDto raffinerie = Carte();
            raffinerie.operational_type = "refinery";
            Assert.IsNull(LeBouton(Rendre(raffinerie), Ouvrir), "raffinerie : disponible et prix servi, pas de bouton");

            BuildingCardController sansAcheteur = Rendre(Carte(), appro: "DELEGATED");
            Assert.IsNull(LeBouton(sansAcheteur, Ouvrir));
            CollectionAssert.Contains(Lignes(sansAcheteur), Confiees);
            Assert.AreEqual(1, Lignes(sansAcheteur).Count(l => l.StartsWith("Reprendre la main")), "le renvoi vers la Famille");
            Assert.IsNotNull(LeBouton(Rendre(Carte(), appro: "DELEGATED", hold: "NONE"), Ouvrir), "`hold` à NONE est servi");
            // `delegated_supply` null sur le fil : JsonUtility rend un objet VIDE, pas null.
            Assert.IsNull(LeBouton(Rendre(Carte(), appro: "DELEGATED", hold: ""), Ouvrir), "objet vide : pas d'acheteur");

            BuildingCardDto maximum = Carte();
            maximum.equipment_upgrade_state = "AT_MAX";
            maximum.next_tier_upgrade_cost_cents = null;
            BuildingCardController plein = Rendre(maximum);
            Assert.IsNull(LeBouton(plein, Ouvrir));
            CollectionAssert.Contains(Lignes(plein), "L’équipement est au maximum.");

            Button court = LeBouton(Rendre(Carte(), solde: "49999999"), Ouvrir);
            Assert.IsFalse(court.interactable);
            Assert.AreEqual("Améliorer l’équipement — pas assez d’argent", Mot(court));
            foreach (string solde in new[] { Prix, null })
                Assert.IsTrue(LeBouton(Rendre(Carte(), solde: solde), Ouvrir).interactable, "solde " + (solde ?? "non lu"));
        }

        // ----- le « back » local

        private HttpListener ecouteur;
        private readonly List<string> recues = new List<string>();
        private volatile string servie, feuServi, approServi, holdServi, soldeServi, soldeApresCommande, corpsDuPaiement, champsApresPaiement;
        private volatile int codeDuPaiement, lenteurDeLecture;

        private const string Route = "/v1/operational/building/b";
        private const string Paiement = "POST " + Route + "/upgrade-equipment-tier";
        private const string Commande = "POST /v1/operational/precursors/order";
        private const string PaiementDEntretien = "POST " + Route + "/schedule-maintenance";

        private static string Data(string json) => "{\"payload\":{\"data\":" + json + "}}";

        private static string Corps(string besoin = "AFTER_UPGRADE", string jours = "7", string etat = "AVAILABLE", string champs = "") =>
            Data("{\"building\":\"b\",\"setup_state\":\"OPERATIONAL\",\"operational\":true,\"operational_type\":\"lab\","
                + "\"structural_state\":\"OPERATIONAL\",\"equipment_upgrade_state\":\"" + etat + "\",\"equipment_upgrade_offline_days\":\""
                + jours + "\",\"next_tier_upgrade_cost_cents\":\"" + Prix + "\",\"secondary_precursors_need\":\"" + besoin + "\"" + champs + "}");

        private string Servir()
        {
            servie = Corps(); feuServi = "IDLE"; approServi = "SELF"; holdServi = null; soldeServi = "60000000"; soldeApresCommande = null;
            codeDuPaiement = 200; lenteurDeLecture = 0; champsApresPaiement = "";
            corpsDuPaiement = Data("{\"upgrading\":true,\"upgrade_cost_cents\":\"" + Prix + "\",\"cash_cents_after\":\"10000000\"}");
            lock (recues) recues.Clear();
            LogAssert.ignoreFailingMessages = true;   // routes hors sujet en 503
            var libre = new TcpListener(IPAddress.Loopback, 0);
            libre.Start();
            string url = "http://127.0.0.1:" + ((IPEndPoint)libre.LocalEndpoint).Port;
            libre.Stop();
            var l = new HttpListener();
            l.Prefixes.Add(url + "/");
            l.Start();
            ecouteur = l;
            void Suivante() { try { l.BeginGetContext(Repondre, null); } catch (System.Exception) { } }
            void Repondre(System.IAsyncResult ar)
            {
                try
                {
                    HttpListenerContext ctx = l.EndGetContext(ar);
                    Suivante();
                    string requete = ctx.Request.HttpMethod + " " + ctx.Request.Url.AbsolutePath;
                    lock (recues) recues.Add(requete);
                    int code = 200;
                    string corps = "";
                    switch (requete)
                    {
                        case "GET " + Route:
                            if (lenteurDeLecture > 0) System.Threading.Thread.Sleep(lenteurDeLecture);
                            corps = servie;
                            break;
                        case "GET /v1/operational/lab/b":
                            corps = Data("{\"building\":\"b\",\"substance_type\":\"BRINDLE\",\"cook_stage_band\":\"" + feuServi + "\"}");
                            break;
                        case "GET /v1/operational/precursors":
                            corps = Data("{\"building\":\"b\",\"precursor_type\":\"PYRALIN\",\"stock_band\":\"LOW\",\"cook_blocker\":\"NONE\","
                                + (holdServi == null ? "" : "\"delegated_supply\":{\"hold\":\"" + holdServi + "\"},")
                                + "\"secondary_precursors\":[{\"precursor_type\":\"THALMITE\",\"order_cost_cents_for_ten_units\":\"15000000\"},"
                                + "{\"precursor_type\":\"GARNET_SALT\",\"order_cost_cents_for_ten_units\":\"15000000\"}]}");
                            break;
                        case "GET /v1/meta/task-categories":
                            corps = Data("{\"task_categories\":[{\"category_key\":\"SUPPLY_SOURCING\",\"delegation_state\":\"" + approServi + "\"}]}");
                            break;
                        case "GET /v1/economy/wallet":
                            corps = Data("{\"cash_cents\":\"" + soldeServi + "\",\"wallet_band\":\"FLUSH\"}");
                            break;
                        case Commande:
                            corps = Data("{\"order_id\":\"o-1\"}");
                            if (soldeApresCommande != null) soldeServi = soldeApresCommande;
                            break;
                        case Paiement:
                            code = codeDuPaiement; corps = corpsDuPaiement;
                            if (code == 200)
                            {
                                servie = Corps(etat: "IN_PROGRESS", jours: "", champs: champsApresPaiement);
                                feuServi = "IDLE";   // le vrai back : la cuisson en cours est abandonnée
                            }
                            break;
                        case PaiementDEntretien:
                            corps = Data("{\"scheduled\":true,\"cash_cents_after\":\"59880000\"}");
                            servie = Corps(champs: ",\"maintenance_in_progress\":true");
                            break;
                        default: code = 503; break;
                    }
                    byte[] octets = System.Text.Encoding.UTF8.GetBytes(corps);
                    ctx.Response.StatusCode = code;
                    ctx.Response.ContentType = "application/json";
                    ctx.Response.OutputStream.Write(octets, 0, octets.Length);
                    ctx.Response.Close();
                }
                catch (System.Exception) { }
            }
            Suivante();
            return url;
        }

        private int Recues(string requete) { lock (recues) return recues.Count(r => r == requete); }

        private static IEnumerator Attendre(BuildingCardController f)
        {
            float fin = Time.realtimeSinceStartup + 20f;
            while (f.GesteEnVol && Time.realtimeSinceStartup < fin) yield return null;
            Assert.IsFalse(f.GesteEnVol, "le geste est resté en vol");
            yield return null;   // les boutons remplacés ne sont détruits qu'en fin de trame
        }

        private static IEnumerator Toucher(BuildingCardController f, string id)
        {
            LeBouton(f, id).onClick.Invoke();
            yield return Attendre(f);
        }

        private static IEnumerator Delai()
        {
            yield return new WaitForSecondsRealtime(BuildingCardController.DelaiAvantDePayerLEntretien + 0.1f);
        }

        private IEnumerator Charger(BuildingCardController f)
        {
            yield return f.LoadBuilding("b");
            yield return null;
        }

        /// <summary>La place à l'écran, mise en page refaite (la feuille est ancrée en bas).</summary>
        private static Rect Place(Component c)
        {
            Canvas.ForceUpdateCanvases();
            var coins = new Vector3[4];
            ((RectTransform)c.transform).GetWorldCorners(coins);
            var place = Rect.MinMaxRect(coins[0].x, coins[0].y, coins[2].x, coins[2].y);
            Assert.Greater(place.height, 0f, "anti-vacuité : " + c.name + " n'est pas mis en page");
            return place;
        }

        private static void AssertMemePlace(Rect attendue, Component c)
        {
            Assert.AreEqual(attendue.center.y, Place(c).center.y, 1f, c.name);
            Assert.AreEqual(attendue.height, Place(c).height, 1f, c.name);
        }

        // ----- M3

        [UnityTest]
        public IEnumerator M3_Annoncer_NePaiePas_Confirmer_PaieUneFois()
        {
            BuildingCardController f = Fiche(Servir());
            feuServi = "MID";
            yield return Charger(f);

            Button ouvrir = LeBouton(f, Ouvrir);
            Rect placeDOuvrir = Place(ouvrir);
            ouvrir.onClick.Invoke();
            ouvrir.onClick.Invoke();
            yield return Attendre(f);
            Assert.AreEqual(0, Recues(Paiement), "deux touchers sur « Améliorer » : aucun POST");
            Assert.IsNull(LeBouton(f, Ouvrir), "l'annonce remplace le bouton");

            string phrase = Texte(f, "Annonce");
            StringAssert.StartsWith(MafiaCleanCity.Shell.Argent.Servi(Prix) + " partent du compte, et le labo s’arrête 7 jours.", phrase);
            StringAssert.Contains(Perdue, phrase);
            StringAssert.EndsWith(Deux, phrase);
            Button payer = LeBouton(f, Payer), non = LeBouton(f, "pas_maintenant");
            var annonce = (RectTransform)payer.transform.parent.Find("Annonce");
            Assert.Greater(Place(annonce).yMin, Place(LeBouton(f, "commander_thalmite")).yMax - 1f);
            Assert.Greater(Place(LeBouton(f, "commander_garnet_salt")).yMin, Place(payer).yMax - 1f,
                "la perte et les deux matières sont dites au-dessus du bouton qui paie");
            AssertMemePlace(placeDOuvrir, non);
            Assert.IsFalse(Place(payer).Overlaps(placeDOuvrir), "le bouton qui paie ne prend pas la place d'« Améliorer »");

            yield return Toucher(f, Payer);
            Assert.AreEqual(0, Recues(Paiement), "avant le délai");

            yield return Delai();
            payer = LeBouton(f, Payer);
            payer.onClick.Invoke();
            payer.onClick.Invoke();
            yield return Attendre(f);
            Assert.AreEqual(1, Recues(Paiement));
            Assert.AreEqual("Amélioration lancée. Il vous reste " + MafiaCleanCity.Shell.Argent.Servi("10000000") + ".",
                Texte(f, "ActionStatus"));
            Assert.IsNull(LeBouton(f, Payer), "l'annonce est fermée");
            Assert.IsNull(LeBouton(f, Ouvrir), "la fiche relue dit la montée en cours");
        }

        [UnityTest]
        public IEnumerator M3_DelegueAvecAcheteur_LaPhraseDuLieutenant_SansLignes()
        {
            BuildingCardController f = Fiche(Servir());
            approServi = "DELEGATED";
            holdServi = "NONE";
            yield return Charger(f);
            yield return Toucher(f, Ouvrir);
            CollectionAssert.Contains(Lignes(f), Lieutenant);
            Assert.IsNull(LeBouton(f, "commander_thalmite"));
            StringAssert.DoesNotContain(Perdue, Texte(f, "Annonce"), "feu éteint");

            yield return Toucher(f, "pas_maintenant");
            Assert.IsNull(LeBouton(f, Payer));
            Assert.IsNotNull(LeBouton(f, Ouvrir));
            Assert.AreEqual(0, Recues(Paiement));
        }

        [UnityTest]
        public IEnumerator M3_BesoinNow_AnnonceSansLesDeuxMatieres()
        {
            BuildingCardController f = Fiche(Servir());
            servie = Corps(besoin: "NOW");
            approServi = "DELEGATED";   // sans délégation, la phrase du lieutenant ne serait jamais écrite
            yield return Charger(f);
            yield return Toucher(f, Ouvrir);
            Assert.IsNotNull(LeBouton(f, Payer));
            StringAssert.DoesNotContain(Deux, Texte(f, "Annonce"));
            CollectionAssert.DoesNotContain(Lignes(f), Lieutenant);
        }

        [UnityTest]
        public IEnumerator M4_SoldeDevenuCourtALOuverture_RienNeSOuvre()
        {
            BuildingCardController f = Fiche(Servir());
            yield return Charger(f);
            soldeServi = "49999999";
            yield return Toucher(f, Ouvrir);
            Assert.IsNull(LeBouton(f, Payer));
            Assert.IsFalse(LeBouton(f, Ouvrir).interactable);
        }

        // ----- M4

        [UnityTest]
        public IEnumerator M4_Refus_LaPhrase_PuisUnNouveauGesteReste()
        {
            BuildingCardController f = Fiche(Servir());
            yield return Charger(f);
            yield return Toucher(f, Ouvrir);
            codeDuPaiement = 409;
            corpsDuPaiement = "{\"payload\":{\"error\":{\"user_facing_i18n_key\":\"error.resource.state_conflict\"}}}";
            yield return Delai();
            yield return Toucher(f, Payer);   // `Attendre` : le verrou est rendu
            Assert.AreEqual(1, Recues(Paiement));
            Assert.AreEqual("L’amélioration n’est pas partie.", Texte(f, "ActionStatus"));
            Assert.IsNull(LeBouton(f, Payer));
            Assert.IsNotNull(LeBouton(f, Ouvrir));
        }

        [UnityTest]
        public IEnumerator M4_FicheQuiNeRemplitPlus_RienNeSOuvre()
        {
            BuildingCardController f = Fiche(Servir());
            yield return Charger(f);
            servie = Corps(jours: "0");
            yield return Toucher(f, Ouvrir);
            Assert.IsNull(LeBouton(f, Payer));
            Assert.IsNull(LeBouton(f, Ouvrir));
            Assert.AreEqual(0, Recues(Paiement));
        }

        [UnityTest]
        public IEnumerator M4_UnAutreBatimentPendantLaRelecture_RienNeSOuvre()
        {
            BuildingCardController f = Fiche(Servir());
            yield return Charger(f);
            lenteurDeLecture = 600;
            LeBouton(f, Ouvrir).onClick.Invoke();
            f.BuildingId = "autre";
            yield return Attendre(f);
            Assert.IsNull(LeBouton(f, Payer));
            Assert.AreEqual(2, Recues("GET " + Route), "précondition : le toucher a relu, et rien de plus");
            Assert.AreEqual(0, Recues(Paiement));
        }

        // ----- M6

        [UnityTest]
        public IEnumerator M6_EntretienEnRetardPaye_AnnonceOuverte_LeSecondAppuiNeLancePasLaMontee()
        {
            BuildingCardController f = Fiche(Servir());
            servie = Corps(champs: ",\"maintenance_cost_cents\":\"120000\",\"days_until_maintenance_due\":-3,\"lapse_phase_bucket\":\"HARD\"");
            yield return Charger(f);
            Rect placeDOuvrir = Place(LeBouton(f, Ouvrir));
            yield return Toucher(f, Ouvrir);
            AssertMemePlace(placeDOuvrir, LeBouton(f, "pas_maintenant"));
            yield return Delai();

            Rect placeDeLEntretien = Place(LeBouton(f, "faire_l_entretien"));
            yield return Toucher(f, "faire_l_entretien");
            Assert.AreEqual(1, Recues(PaiementDEntretien), "précondition : en retard, ce toucher paie");
            Assert.IsNull(LeBouton(f, Payer), "l'annonce de montée est fermée");

            Button dessous = SousLeDoigt(f, placeDeLEntretien);
            Assert.AreEqual("Action_" + Ouvrir, dessous?.name, "« Améliorer » descend à la place de l'entretien");
            dessous.onClick.Invoke();
            yield return Attendre(f);
            Assert.AreEqual(0, Recues(Paiement));
        }

        [UnityTest]
        public IEnumerator M6_AnnonceDEntretienAffichee_PasDAmeliorer_PasMaintenantLeRend()
        {
            BuildingCardController f = Fiche(Servir());
            servie = Corps(champs: ",\"maintenance_cost_cents\":\"120000\",\"days_until_maintenance_due\":12");
            yield return Charger(f);
            Assert.IsTrue(LeBouton(f, Ouvrir).interactable, "précondition : éligible et payable");

            yield return Toucher(f, "faire_l_entretien");
            Assert.IsNotNull(LeBouton(f, "faire_l_entretien_maintenant"), "précondition : l'annonce d'entretien est affichée");
            Assert.IsNull(LeBouton(f, Ouvrir));

            yield return Toucher(f, "pas_maintenant");
            Assert.IsNull(LeBouton(f, "faire_l_entretien_maintenant"));
            Assert.IsNotNull(LeBouton(f, Ouvrir));
            Assert.AreEqual(0, Recues(PaiementDEntretien), "pas en retard : rien n'est payé");
            Assert.AreEqual(0, Recues(Paiement));
        }

        // ----- G (garde des débits)

        private static Button SousLeDoigt(BuildingCardController f, Rect place) =>
            f.GetComponentsInChildren<Button>().Where(b => b.name.StartsWith("Action_"))
                .SingleOrDefault(b => Place(b).Contains(place.center));

        private const string Entretien = ",\"maintenance_cost_cents\":\"120000\",\"days_until_maintenance_due\":12";
        private const string EntretienEnRetard =
            ",\"maintenance_cost_cents\":\"120000\",\"days_until_maintenance_due\":-3,\"lapse_phase_bucket\":\"HARD\"";

        private IEnumerator MonteePayee_LeSecondToucherNeCommandePas(bool entretienEncoreOffert)
        {
            BuildingCardController f = Fiche(Servir());
            feuServi = "MID";
            servie = Corps(champs: Entretien);
            champsApresPaiement = entretienEncoreOffert ? Entretien : "";
            yield return Charger(f);
            yield return Toucher(f, Ouvrir);
            yield return Delai();
            Rect placeDePayer = Place(LeBouton(f, Payer));
            yield return Toucher(f, Payer);
            Assert.AreEqual(1, Recues(Paiement), "précondition : la montée est payée");
            Assert.AreEqual(entretienEncoreOffert, LeBouton(f, "faire_l_entretien") != null, "précondition");

            Button dessous = SousLeDoigt(f, placeDePayer);
            Assert.IsNotNull(dessous, "anti-vacuité : un bouton est arrivé sous le doigt");
            StringAssert.StartsWith("Action_commander_", dessous.name);
            dessous.onClick.Invoke();
            yield return Attendre(f);
            Assert.AreEqual(0, Recues(Commande), "second toucher immédiat");

            yield return Delai();
            yield return Toucher(f, dessous.name.Substring("Action_".Length));
            Assert.AreEqual(1, Recues(Commande), "après le délai");

            yield return Toucher(f, "commander_thalmite");   // la commande redessine aussi : les lignes remontent
            Assert.AreEqual(1, Recues(Commande), "aussitôt après une commande");
        }

        [UnityTest]
        public IEnumerator G_MonteePayee_EntretienOffert_PasDeCommandeAussitot() => MonteePayee_LeSecondToucherNeCommandePas(true);

        [UnityTest]
        public IEnumerator G_MonteePayee_EntretienDisparu_PasDeCommandeAussitot() => MonteePayee_LeSecondToucherNeCommandePas(false);

        [UnityTest]
        public IEnumerator G_EntretienDisparuPendantLaRelecture_LAnnonceNeSOuvrePas()
        {
            BuildingCardController f = Fiche(Servir());
            servie = Corps(champs: Entretien);
            yield return Charger(f);
            Assert.IsNotNull(LeBouton(f, "faire_l_entretien"), "précondition");
            servie = Corps();
            yield return Toucher(f, Ouvrir);
            Assert.IsNull(LeBouton(f, Payer), "le bouton qui paie prendrait la place d'« Améliorer »");
            Assert.IsNull(LeBouton(f, "faire_l_entretien"));

            yield return Toucher(f, Ouvrir);
            Assert.IsNotNull(LeBouton(f, Payer), "l'offre n'a plus changé : l'annonce s'ouvre");
            Assert.AreEqual(0, Recues(Paiement));
        }

        [UnityTest]
        public IEnumerator G_EntretienEnRetardApparuPendantLaRelecture_LeSecondToucherNePaiePas()
        {
            BuildingCardController f = Fiche(Servir());
            yield return Charger(f);
            Rect placeDOuvrir = Place(LeBouton(f, Ouvrir));
            servie = Corps(champs: EntretienEnRetard);
            yield return Toucher(f, Ouvrir);
            Assert.IsNull(LeBouton(f, Payer), "l'annonce ne s'ouvre pas");

            Assert.AreEqual("Action_faire_l_entretien", SousLeDoigt(f, placeDOuvrir)?.name, "précondition : sous le doigt, et il paierait");
            yield return Toucher(f, "faire_l_entretien");
            Assert.AreEqual(0, Recues(PaiementDEntretien), "second toucher immédiat");

            yield return Delai();
            yield return Toucher(f, "faire_l_entretien");
            Assert.AreEqual(1, Recues(PaiementDEntretien), "après le délai");
            Assert.AreEqual(0, Recues(Paiement));
        }

        // ----- M5

        [UnityTest]
        public IEnumerator M5_CommanderDepuisLAnnonce_LaLaisseOuverte_LeSoldeEteintLeBouton()
        {
            BuildingCardController f = Fiche(Servir());
            yield return Charger(f);
            yield return Toucher(f, Ouvrir);
            Assert.IsTrue(LeBouton(f, Payer).interactable, "précondition");

            soldeApresCommande = "45000000";
            yield return Toucher(f, "commander_thalmite");
            Button payer = LeBouton(f, Payer);
            Assert.IsNotNull(payer, "l'annonce reste ouverte");
            Assert.IsFalse(payer.interactable);
            Assert.AreEqual("Améliorer l’équipement — pas assez d’argent", Mot(payer));

            yield return Delai();
            yield return Toucher(f, Payer);   // un toucher forcé : `interactable` n'arrête pas `onClick.Invoke`
            Assert.AreEqual(0, Recues(Paiement));
        }
    }
}
