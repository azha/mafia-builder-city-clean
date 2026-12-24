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
using MafiaCleanCity.Theme;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.CityMap.Tests
{
    // Entretien depuis la fiche (design 24/12). Lot C1a — LA LIGNE, sans réseau : corps BRUTS lus par `LireFiche` puis rendus.
    //   F1  une ligne « Entretien » exactement par hôte : fiche ordinaire, `lab` et `specialized_lab` sous pupitre ; aucune en écrin Ash
    //   F2  un travail en cours se dit « En cours… », sans prix, en ambre, AVANT l'échéance
    //   F3  sans vente possible (clé absente, vide, illisible, bâtiment pas en service) : l'échéance seule
    // Lot C1b — LE GESTE, contre un « back » local qui note chaque requête (méthode et chemin) :
    //   F4  le bouton : un par hôte, sous le geste du feu ; aucun en écrin, en cours, hors service ou sans prix
    //   F14 l'échéance et l'échec d'un geste lisent le catalogue ; F15 deux relectures chevauchées gardent le nom
    //   F16 les gestes de la banque, le titre du sélecteur, oui/non et le type non servi lisent le catalogue
    //   F5  pas en retard : un toucher ouvre l'annonce, le bouton qui paie refuse 0,6 s ; puis un seul POST, et la fiche relue
    //   F6  en retard : deux touchers pendant une relecture lente ⇒ un seul POST
    //   F7  fiche changée ou illisible ⇒ aucun POST, au premier comme au second toucher ; F8 autre bâtiment ; F9 refus du serveur
    //   F10 « Pas maintenant » pendant la relecture du toucher qui paie ⇒ aucun POST
    // Lot C1c — L'ARGENT
    //   F11 solde lu sous le prix ⇒ inactif et la raison ; prix, prix + 1, non lu ou illisible ⇒ actif ; prix absent ⇒ toujours aucun bouton
    //   F12 le solde tient pendant l'annonce ; F13 il vient du réseau (`LoadBuilding`, portefeuille servi), et c'est lui, pas la bande
    // Contrôles positifs du lot C1c (NON joués) : comparer avec `<=` ⇒ F11 rougit (« 120000 ») ; ne pas garder `cash_cents` ⇒ F13 rougit ;
    //   retirer `EntretienTropCher(relue)` du geste ⇒ F12 rougit (en retard, et « maintenant » retenu de l’annonce).
    // Contrôles positifs du lot, à jouer le jour de la machine (NON joués) :
    //   retirer le délai de 0,6 s ⇒ F5 rougit (« avant le délai ») ; poster sans relire ⇒ F7 rougit ;
    //   poster sur le champ `buildingId` sans le comparer à l’identifiant retenu ⇒ F8 rougit ;
    //   ne plus revérifier l’annonce après la relecture ⇒ F10 rougit.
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
            if (ecouteur != null) { ecouteur.Close(); ecouteur = null; }
            foreach (GameObject g in montes) if (g != null) Object.DestroyImmediate(g);
            montes.Clear();
            I18nCatalog.Oublier();
        }

        private static BuildingCardDto Carte(string type, string champs, bool enService = true, string echeance = "WITHIN_WINDOW", int jours = 5) =>
            BuildingCardClient.LireFiche(Fiche(type, champs, enService, echeance, jours));

        private static string Fiche(string type, string champs, bool enService = true, string echeance = "WITHIN_WINDOW", int jours = 5) =>
            "{\"payload\":{\"data\":{\"building\":\"b\",\"setup_state\":\"OPERATIONAL\",\"cover_band\":\"STANDARD\","
                + "\"operational\":" + (enService ? "true" : "false") + ",\"operational_type\":\"" + type + "\",\"structural_state\":\"OPERATIONAL\","
                + "\"raid_risk\":\"LOW\",\"lapse_phase_bucket\":\"" + echeance + "\",\"days_until_maintenance_due\":" + jours + champs + "}}}";

        /// <summary>Un hôte NEUF par rendu : `ClearRows` détruit en différé, un second rendu dans la même trame compterait double.</summary>
        private Transform Rendre(BuildingCardDto carte, bool cuisson = false, string rendezVous = null, string url = "http://127.0.0.1:9",
                                 string solde = null)
        {
            var hote = new GameObject("FicheHost", typeof(RectTransform), typeof(Canvas)); montes.Add(hote);
            var fiche = hote.AddComponent<BuildingCardController>();
            fiche.SetBaseUrl(url);
            fiche.SetMountParent(hote.transform);
            fiche.enabled = false;
            fiche.BuildingId = "b";
            fiche.SetToken("jeton");
            fiche.RendrePourTest(carte, lab: cuisson ? new LabCookDto { cook_stage_band = "IDLE", substance_type = "BRINDLE" } : null,
                rendezVous: rendezVous == null ? null : new AppointmentDto { appointment_id = "a-1", status = rendezVous, payout_band = "PENDING" },
                solde: solde);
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

        /// <summary>Lot C1-8b1 — l'échéance et l'échec d'un geste passent par `building.bloc.*` : un catalogue chargé est servi, le retard
        /// remplit `jours_retard` (positif).</summary>
        [Test]
        public void F14_EcheanceEtEchec_LisentLeCatalogue()
        {
            I18nCatalog.ChargerPourTest("en", new Dictionary<string, string>
            {
                { "building.bloc.dans_jours_j", "In {jours}d" }, { "building.bloc.a_jour", "Up to date" },
                { "building.bloc.en_retard_de_jours_j", "{jours_retard}d overdue" }, { "building.bloc.du_aujourd_hui", "Due today" },
                { "building.bloc.impossible_de_commander", "Cannot order" },
            });
            Assert.AreEqual("In 5d", Valeur(Rendre(Carte("front_shop", ""))).text);
            Assert.AreEqual("Up to date", Valeur(Rendre(Carte("front_shop", "", jours: 0))).text);
            Assert.AreEqual("3d overdue", Valeur(Rendre(Carte("front_shop", "", echeance: "HARD", jours: -3))).text);
            Assert.AreEqual("Due today", Valeur(Rendre(Carte("front_shop", "", echeance: "SOFT", jours: 0))).text);
            Assert.AreEqual("Cannot order.", BuildingCardController.LigneDeCommande(null));
        }

        /// <summary>Revue C1-8b1 I1 — deux relectures qui se chevauchent (banque) ne reposent pas le titre d'attente sur le nom ; un AUTRE
        /// bâtiment, si. Un `MoveNext` mène chaque lecture jusqu'à son GET, sans réseau.</summary>
        [Test]
        public void F15_DeuxRelecturesQuiSeChevauchent_LeNomReste()
        {
            I18nCatalog.ChargerPourTest("en", new Dictionary<string, string>
            {
                { "t.nom", "The Depot" }, { "building.bloc.batiment_operationnel", "OPERATIONAL BUILDING" },
            });
            BuildingCardDto carte = Carte("front_shop", "");
            carte.name_i18n = new BuildingNameI18nDto { key = "t.nom" };
            Transform hote = Rendre(carte);
            var fiche = hote.GetComponent<BuildingCardController>();
            TextMeshProUGUI titre = Tous(hote, "Title").Single().GetComponent<TextMeshProUGUI>();
            Assert.AreEqual("The Depot", titre.text, "précondition : la fiche est rendue");

            fiche.LoadBuilding("b").MoveNext();
            fiche.LoadBuilding("b").MoveNext();
            Assert.AreEqual("The Depot", titre.text);

            fiche.LoadBuilding("c").MoveNext();
            Assert.AreEqual("OPERATIONAL BUILDING", titre.text);
        }

        /// <summary>Lot C1-8b2 — les gestes, le titre du sélecteur et oui/non de la fiche lisent le catalogue. Le dépôt à la banque n'est
        /// PAS `inspection.bloc.deposer` (« File » : déposer un dossier).</summary>
        [Test]
        public void F16_GestesSelecteurEtOuiNon_LisentLeCatalogue()
        {
            I18nCatalog.ChargerPourTest("en", new Dictionary<string, string>
            {
                { "building.bloc.deposer", "Deposit" }, { "inspection.bloc.deposer", "File" }, { "famille.ecran.retirer", "Withdraw" },
                { "building.bloc.montant_moins", "- Amount" }, { "building.bloc.montant_plus", "+ Amount" },
                { "building.bloc.montant_du_transfert_la_banque_a_le_dernier_mot", "TRANSFER AMOUNT" },
                { "carte.panneau.oui", "yes" }, { "carte.panneau.non", "no" }, { "building.bloc.pas_encore_ouvert", "Not open yet" },
            });
            Transform hote = Rendre(Carte("money_holding", ""));
            string Mot(string geste) => Tous(hote, "Action_" + geste).Single().GetComponentInChildren<TextMeshProUGUI>().text;
            Assert.AreEqual("Deposit", Mot("deposer"));
            Assert.AreEqual("Withdraw", Mot("retirer"));
            Assert.AreEqual("- Amount", Mot("montant_moins"));
            Assert.AreEqual("+ Amount", Mot("montant_plus"));
            Assert.AreEqual("TRANSFER AMOUNT", Tous(hote, "Section").Single().GetComponent<TextMeshProUGUI>().text);
            string EnService(Transform t) => Tous(t, "Row_en_service").Single().Find("Value").GetComponent<TextMeshProUGUI>().text;
            Assert.AreEqual("yes", EnService(hote));
            Assert.AreEqual("no", EnService(Rendre(Carte("money_holding", "", enService: false))));
            Assert.AreEqual("Not open yet", BuildingCardController.TypeLabel(null));
        }

        // ───────────────────────────── lot C1b : le geste ─────────────────────────────

        private const string Route = "/v1/operational/building/b";
        private const string Paiement = "POST " + Route + "/schedule-maintenance";
        private const string Bouton = "faire_l_entretien", Maintenant = "faire_l_entretien_maintenant";
        private const string Changee = "La situation a changé. Ce geste n’a rien coûté.";
        private const string Echec = "Impossible de faire l’entretien.";
        private const string Programme = "Entretien programmé.";

        private HttpListener ecouteur;
        private readonly List<string> recues = new List<string>();
        private volatile string servie, servieApresPaiement, portefeuille;
        private volatile int codeDeLecture, codeDuPaiement, lenteurDeLecture;
        private volatile string corpsDuPaiement;

        /// <summary>Un « back » local : la fiche `servie` et le paiement ; chaque requête est notée, le reste répond 503.</summary>
        private string Servir(string fiche)
        {
            servie = fiche; servieApresPaiement = null; portefeuille = null; codeDeLecture = 200; codeDuPaiement = 200; lenteurDeLecture = 0;
            corpsDuPaiement = "{\"payload\":{\"data\":{\"scheduled\":true,\"cash_cents_after\":\"880000\"}}}";
            recues.Clear();
            LogAssert.ignoreFailingMessages = true;   // routes hors sujet en 503, relectures en échec voulues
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
                    int code = 503;
                    string corps = "";
                    if (requete == "GET " + Route)
                    {
                        if (lenteurDeLecture > 0) System.Threading.Thread.Sleep(lenteurDeLecture);
                        code = codeDeLecture; corps = servie;
                    }
                    else if (requete == "GET /v1/economy/wallet" && portefeuille != null)
                    {
                        code = 200; corps = portefeuille;
                    }
                    else if (requete == Paiement)
                    {
                        code = codeDuPaiement; corps = corpsDuPaiement;
                        if (servieApresPaiement != null) servie = servieApresPaiement;
                    }
                    byte[] octets = System.Text.Encoding.UTF8.GetBytes(corps);
                    ctx.Response.StatusCode = code;
                    ctx.Response.OutputStream.Write(octets, 0, octets.Length);
                    ctx.Response.Close();
                }
                catch (System.Exception) { }
            }
            Suivante();
            return url;
        }

        private int Recues(string requete) { lock (recues) return recues.Count(r => r == requete); }
        private List<string> Posts() { lock (recues) return recues.Where(r => r.StartsWith("POST ")).ToList(); }

        /// <summary>Une fiche `stash` (le moins de routes) servie par le back local et rendue telle quelle.</summary>
        private BuildingCardController Ouvrir(int jours, string champs = Prix)
        {
            string fiche = Fiche("stash", champs, jours: jours, echeance: jours < 0 ? "HARD" : "WITHIN_WINDOW");
            string url = Servir(fiche);
            return Rendre(BuildingCardClient.LireFiche(fiche), url: url).GetComponent<BuildingCardController>();
        }

        private static Button LeBouton(BuildingCardController f, string id) =>
            f.GetComponentsInChildren<Button>(true).SingleOrDefault(b => b.name == "Action_" + id);
        private static string Texte(BuildingCardController f, string nom) =>
            f.GetComponentsInChildren<TextMeshProUGUI>(true).SingleOrDefault(t => t.name == nom)?.text;

        private static IEnumerator Attendre(BuildingCardController f)
        {
            float fin = Time.realtimeSinceStartup + 10f;
            while (f.GesteEnVol && Time.realtimeSinceStartup < fin) yield return null;
            Assert.IsFalse(f.GesteEnVol, "le geste est resté en vol");
            yield return null;   // les boutons remplacés ne sont détruits qu'en fin de trame
        }

        private static IEnumerator Toucher(BuildingCardController f, string id)
        {
            LeBouton(f, id).onClick.Invoke();
            yield return Attendre(f);
        }

        [Test]
        public void F4_UnBoutonParHote_SousLeGesteDuFeu_AucunSansOffre()
        {
            string attendu = "Faire l’entretien · " + MafiaCleanCity.Shell.Argent.Servi("120000");
            foreach ((string type, bool cuisson) in new[] { ("front_shop", false), ("stash", false), ("lab", true), ("specialized_lab", true) })
            {
                var f = Rendre(Carte(type, Prix), cuisson: cuisson).GetComponent<BuildingCardController>();
                Button b = LeBouton(f, Bouton);
                Assert.IsNotNull(b, type);
                Assert.AreEqual(attendu, b.GetComponentInChildren<TextMeshProUGUI>().text, type);
                if (!cuisson) continue;
                Button feu = LeBouton(f, "allumer_le_feu");
                Assert.IsNotNull(feu, type + " : précondition, le geste du feu");
                Assert.Greater(b.transform.GetSiblingIndex(), feu.transform.GetSiblingIndex(), type);
                Assert.Less(b.GetComponent<LayoutElement>().minHeight, feu.GetComponent<LayoutElement>().minHeight, type + " : second rang");
            }

            var sans = new[]
            {
                ("écrin Ash", Rendre(Carte("specialized_lab", Prix), cuisson: true, rendezVous: "SCHEDULED")),
                ("en cours", Rendre(Carte("front_shop", ",\"maintenance_in_progress\":true" + Prix))),
                ("pas en service", Rendre(Carte("front_shop", Prix, enService: false))),
                ("prix absent", Rendre(Carte("front_shop", ""))),
                ("prix null", Rendre(Carte("front_shop", ",\"maintenance_cost_cents\":null"))),
                ("prix vide", Rendre(Carte("front_shop", ",\"maintenance_cost_cents\":\"\""))),
            };
            foreach ((string nom, Transform r) in sans)
                Assert.IsNull(LeBouton(r.GetComponent<BuildingCardController>(), Bouton), nom);
        }

        [UnityTest]
        public IEnumerator F5_PasEnRetard_UnToucherNePaiePas_LeSecondApresLeDelaiPaie()
        {
            foreach (int jours in new[] { 12, 0 })
            {
                BuildingCardController f = Ouvrir(jours);
                yield return Toucher(f, Bouton);
                Assert.AreEqual(0, Posts().Count, jours + " j : le premier toucher ne paie pas");
                Assert.IsNull(LeBouton(f, Bouton), "l'annonce remplace le bouton");
                Assert.AreEqual(BuildingCardController.PhraseEntretienPasEncoreDu(jours), Texte(f, "Annonce"));
                StringAssert.StartsWith(jours == 0 ? "L’échéance est aujourd’hui." : "Il reste 12 jours avant l’échéance.", Texte(f, "Annonce"));
                Button oui = LeBouton(f, Maintenant);
                Assert.AreEqual("Faire l’entretien maintenant · " + MafiaCleanCity.Shell.Argent.Servi("120000"),
                    oui.GetComponentInChildren<TextMeshProUGUI>().text, "le bouton qui paie porte le prix");
                Transform non = LeBouton(f, "pas_maintenant").transform, phrase = oui.transform.parent.Find("Annonce");
                Assert.AreSame(oui.transform.parent, non.parent);
                Assert.Less(non.GetSiblingIndex(), phrase.GetSiblingIndex(), "« Pas maintenant », puis la phrase");
                Assert.Less(phrase.GetSiblingIndex(), oui.transform.GetSiblingIndex(), "la phrase, puis le oui");

                yield return Toucher(f, Maintenant);   // double toucher : aussitôt ouverte
                Assert.AreEqual(0, Posts().Count, "avant le délai");

                yield return Toucher(f, "pas_maintenant");
                Assert.IsNull(LeBouton(f, Maintenant));
                yield return Toucher(f, Bouton);
                servieApresPaiement = Fiche("stash", ",\"maintenance_in_progress\":true", jours: jours);
                yield return new WaitForSecondsRealtime(BuildingCardController.DelaiAvantDePayerLEntretien + 0.1f);
                yield return Toucher(f, Maintenant);
                CollectionAssert.AreEqual(new[] { Paiement }, Posts());
                Assert.AreEqual(MafiaCleanCity.Shell.Argent.AvecLeReste(Programme, "880000"), Texte(f, "ActionStatus"));
                Assert.AreEqual(EnCours, Valeur(f.transform).text);
                Assert.IsNull(LeBouton(f, Bouton));
                Assert.IsNull(LeBouton(f, Maintenant));
                ecouteur.Close();
            }
        }

        [UnityTest]
        public IEnumerator F6_EnRetard_DeuxTouchers_UnSeulPaiement()
        {
            BuildingCardController f = Ouvrir(-3);
            lenteurDeLecture = 600;
            Button b = LeBouton(f, Bouton);
            b.onClick.Invoke();
            b.onClick.Invoke();
            yield return Attendre(f);
            CollectionAssert.AreEqual(new[] { Paiement }, Posts());
        }

        [UnityTest]
        public IEnumerator F7_FicheChangeeOuIllisible_AucunPaiement()
        {
            // trois touchers : en retard (celui qui paierait), pas en retard (celui qui annoncerait), et « maintenant » dans l'annonce
            foreach ((int jours, bool auSecond) in new[] { (-3, false), (12, false), (12, true) })
            {
                var cas = new (string nom, string relue, int code, string phrase)[]
                {
                    ("prix changé", Fiche("stash", ",\"maintenance_cost_cents\":\"130000\"", jours: jours), 200, Changee),
                    ("prix absent", Fiche("stash", "", jours: jours), 200, Changee),
                    ("échéance changée", Fiche("stash", Prix, jours: jours - 1), 200, Changee),
                    ("travail armé", Fiche("stash", Prix + ",\"maintenance_in_progress\":true", jours: jours), 200, Changee),
                    ("relecture en échec", "", 503, Echec),
                };
                foreach ((string nom, string relue, int code, string phrase) in cas)
                {
                    string ou = nom + " (" + jours + " j" + (auSecond ? ", second toucher)" : ")");
                    BuildingCardController f = Ouvrir(jours);
                    if (auSecond)
                    {
                        yield return Toucher(f, Bouton);
                        yield return new WaitForSecondsRealtime(BuildingCardController.DelaiAvantDePayerLEntretien + 0.1f);
                    }
                    servie = relue; codeDeLecture = code;
                    yield return Toucher(f, auSecond ? Maintenant : Bouton);
                    Assert.AreEqual(0, Posts().Count, ou);
                    Assert.AreEqual(phrase, Texte(f, "ActionStatus"), ou);
                    Assert.IsNull(LeBouton(f, Maintenant), ou + " : annonce fermée");
                    ecouteur.Close();
                }
            }
        }

        [UnityTest]
        public IEnumerator F8_UnAutreBatimentOuvertPendantLaRelecture_RienNePart()
        {
            BuildingCardController f = Ouvrir(-3);
            lenteurDeLecture = 600;
            LeBouton(f, Bouton).onClick.Invoke();
            f.BuildingId = "autre";
            yield return Attendre(f);
            Assert.AreEqual(0, Posts().Count);
            Assert.AreEqual("", Texte(f, "ActionStatus"), "aucune phrase");
        }

        [UnityTest]
        public IEnumerator F10_PasMaintenantPendantLaRelecture_RienNePart()
        {
            BuildingCardController f = Ouvrir(12);
            yield return Toucher(f, Bouton);
            yield return new WaitForSecondsRealtime(BuildingCardController.DelaiAvantDePayerLEntretien + 0.1f);
            lenteurDeLecture = 600;
            LeBouton(f, Maintenant).onClick.Invoke();
            LeBouton(f, "pas_maintenant").onClick.Invoke();
            yield return Attendre(f);
            Assert.AreEqual(2, Recues("GET " + Route), "précondition : le toucher qui paie a bien relu");
            Assert.AreEqual(0, Posts().Count);
            Assert.AreEqual("", Texte(f, "ActionStatus"), "aucune phrase");
            Assert.IsNull(LeBouton(f, Maintenant));
            Assert.IsNotNull(LeBouton(f, Bouton), "le bouton simple est revenu");
        }

        [UnityTest]
        public IEnumerator F9_RefusDuServeur_LaPhrase_PuisLaFicheRelue()
        {
            I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string> { { "error.funds.insufficient", "Pas assez d’argent pour ça." } });
            var cas = new (int statut, string cle, string phrase)[]
            {
                (409, "error.funds.insufficient", "Impossible de faire l’entretien — Pas assez d’argent pour ça."),
                (409, "error.resource.state_conflict", Echec),
            };
            foreach ((int statut, string cle, string phrase) in cas)
            {
                BuildingCardController f = Ouvrir(-3);
                codeDuPaiement = statut;
                corpsDuPaiement = "{\"payload\":{\"error\":{\"user_facing_i18n_key\":\"" + cle + "\"}}}";
                yield return Toucher(f, Bouton);
                Assert.AreEqual(phrase, Texte(f, "ActionStatus"), cle);
                Assert.AreEqual(2, Recues("GET " + Route), cle + " : relue avant d'agir, puis après le refus");
                ecouteur.Close();
            }
        }

        private static void AssertSansArgent(BuildingCardController f, string ou)
        {
            Button b = LeBouton(f, Bouton);
            Assert.IsFalse(b.interactable, ou);
            Assert.AreEqual("Faire l’entretien — pas assez d’argent", b.GetComponentInChildren<TextMeshProUGUI>().text, ou);
        }

        private static void AssertPayable(BuildingCardController f, string ou)
        {
            Button b = LeBouton(f, Bouton);
            Assert.IsTrue(b.interactable, ou);
            Assert.AreEqual("Faire l’entretien · " + MafiaCleanCity.Shell.Argent.Servi("120000"), b.GetComponentInChildren<TextMeshProUGUI>().text, ou);
        }

        [Test]
        public void F11_SoldeSousLePrix_InactifAvecLaRaison_SinonActif()
        {
            BuildingCardController Avec(string solde, string champs = Prix) =>
                Rendre(Carte("front_shop", champs), solde: solde).GetComponent<BuildingCardController>();

            AssertSansArgent(Avec("119999"), "prix − 1");
            CollectionAssert.Contains(Libelle.ClesEnRepli, "building.bloc.faire_l_entretien_pas_assez_d_argent");
            foreach (string solde in new[] { "120000", "120001", null, "", "abc", "1199.99" })
                AssertPayable(Avec(solde), "solde « " + solde + " »");
            Assert.IsNull(LeBouton(Avec("0", ""), Bouton), "prix absent : comme avant, aucun bouton");
        }

        [UnityTest]
        public IEnumerator F12_PendantLAnnonce_SoldeSousLePrix_RienNePart()
        {
            BuildingCardController f = Ouvrir(12);
            yield return Toucher(f, Bouton);
            Assert.IsNotNull(LeBouton(f, Maintenant), "précondition : l'annonce est ouverte");
            f.RendrePourTest(BuildingCardClient.LireFiche(servie), solde: "119999");
            yield return null;
            Assert.IsNull(LeBouton(f, Maintenant), "l'annonce ne propose pas de payer");
            AssertSansArgent(f, "pendant l'annonce");
            yield return Toucher(f, Bouton);   // un toucher forcé : `interactable` n'arrête pas `onClick.Invoke`
            Assert.IsNull(LeBouton(f, Maintenant));
            Assert.AreEqual(0, Posts().Count);
            ecouteur.Close();

            // Après la relecture, le geste revérifie le solde. En retard : sans cela, ce toucher paierait.
            f = Ouvrir(-3);
            f.RendrePourTest(BuildingCardClient.LireFiche(servie), solde: "119999");
            yield return null;
            yield return Toucher(f, Bouton);
            Assert.AreEqual(1, Recues("GET " + Route), "précondition : le geste a bien relu");
            Assert.AreEqual(0, Posts().Count, "en retard");
            AssertSansArgent(f, "en retard");
            ecouteur.Close();

            // Le « maintenant » de l'annonce, retenu avant le redessin (il n'est détruit qu'en fin de trame).
            f = Ouvrir(12);
            yield return Toucher(f, Bouton);
            yield return new WaitForSecondsRealtime(BuildingCardController.DelaiAvantDePayerLEntretien + 0.1f);
            Button oui = LeBouton(f, Maintenant);
            f.RendrePourTest(BuildingCardClient.LireFiche(servie), solde: "119999");
            oui.onClick.Invoke();
            yield return Attendre(f);
            Assert.AreEqual(2, Recues("GET " + Route), "précondition : le toucher qui paie a bien relu");
            Assert.AreEqual(0, Posts().Count, "pendant l'annonce");
            AssertSansArgent(f, "après la relecture, pendant l'annonce");
        }

        [UnityTest]
        public IEnumerator F13_LeSoldeVientDuReseau_PasDeLaBande()
        {
            foreach ((string solde, bool payable) in new[] { ("119999", false), ("120000", true) })
            {
                BuildingCardController f = Ouvrir(12);
                portefeuille = Corps(solde);
                AssertPayable(f, "avant toute lecture du portefeuille");
                yield return f.LoadBuilding("b");
                yield return null;   // les boutons remplacés ne sont détruits qu'en fin de trame
                Assert.AreEqual(1, Recues("GET /v1/economy/wallet"), solde);
                if (payable) AssertPayable(f, solde);
                else AssertSansArgent(f, solde);
                ecouteur.Close();
            }

            string Corps(string cents) => "{\"payload\":{\"data\":{\"cash_cents\":\"" + cents + "\",\"wallet_band\":\"FLUSH\"}}}";
        }
    }
}
