using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using MafiaCleanCity.Operational;
using MafiaCleanCity.Operational.Lieutenant;
using MafiaCleanCity.Operational.Selling;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Shell.Tests
{
    // « LA SUITE » (cadre 4 de ④, table 72 de l'atelier, 26/09) — la DÉCISION par état, hors réseau. Les mots attendus sont RECOPIÉS de
    // la table 72 (colonne fr), jamais relus du code (anti-tautologie).
    // C4-9a : les titres du labo et de la caisse, et « Sans ça… », recopiés de la valeur FR SERVIE (string_table.ts, c81ea5bb7).
    //   S1  A1 : labo au repos, sans stock, rien en route ⇒ « Pyralin : le labo en attend » · COMMANDER
    //   S2  A2 : une commande en route, pas arrivée ⇒ « Pyralin : en route », sans geste
    //   S3  A3 : du stock, labo au repos ⇒ « Pyralin : c’est arrivé » · CUIRE ; A3 l'emporte sur A2 (le geste avant l'attente)
    //   S4  B : aucun dealer au travail (et aucun dealer) ⇒ « Personne ne vend encore » · VOIR LA VENTE ; un dealer WORKING l'éteint
    //   S5  C : une caisse à ramasser REMPLACE B, la plus pleine d'abord, son prénom servi
    //   S6  D : tous les lieutenants sans règle (et au moins un) ⇒ « Vos lieutenants attendent une consigne » · ÉCRIRE UNE RÈGLE
    //   S7  le bloc : ordre A · B|C · D, au plus 3 ; disparaît avec une carte de tête, au palier 2, palier inconnu, rien de vrai
    //   S8  une lecture manquée n'affirme rien ; un précurseur hors domaine ne s'écrit jamais brut
    //   S9  les gestes ouvrent PAR LE SHELL : ㉚, ② (avec le labo), ㉟, ⑧
    //   S10 le panneau : premier geste doré, A2 sans bouton, rien de vrai ⇒ rien de rendu et `Rendue(false)`
    //   S12 UNE seule définition du rang de charge (`ChargeDePlanque.Rang`) dans Assets/Scripts ; LaSuite et ㊵ y délèguent ;
    //       contrôle positif : une copie fabriquée est vue
    //   S11 table 76, ligne E : planque LOW à HIGH ⇒ « De l'argent attend » ; FULL ⇒ « La planque est pleine » ET la ligne C se retire
    //       (épinglé sur la valeur servie) ; EMPTY, hors domaine, non lue ⇒ rien ; ordre A · B|C · E · D, au plus 3 ; geste ㊵
    //   C-1 S : cuisson DONE ou IDLE, des caisses (LOW|MEDIUM|HIGH), substance servie ≠ ASH, un dealer au travail ⇒ « La marchandise attend au
    //       labo » · FAIRE SORTIR, avec ou sans précurseur en stock
    //   C-2 chaque condition manquante, une par une ⇒ jamais S
    //   C-3 le geste FAIRE SORTIR ouvre la fiche de CE labo
    //   K1-K5 L2-b, `CauseDuRefus` (`cook_blocker`), au repos seulement : NONE ⇒ A3 ; PRIMARY ⇒ A1 ou A2 ; secondaire sans liste ⇒ ni A1,
    //       ni A2, ni A3 (S reste) ; non lue ⇒ la règle du stock
    //   P1-P5 palier C3 : secondaire manquant ⇒ A4 « Il manque un ingrédient au labo », qui ouvre la FICHE ; couverts ⇒ A1 ou rien ;
    //       montée `IN_PROGRESS` ⇒ ni A2 ni A3 ; S aussi à IDLE ; la source réseau lit la liste et la montée
    //   K6  TD-1937 : PRIMARY, commande en route ET une livraison passée, au repos ⇒ A2 ; cause non lue ⇒ aucune ligne de labo
    //   K7-K8 `cook_blocker` se lit sur le DTO precursors, puis par `SourceDeLaSuiteReseau.Lire` (écouteur local)
    //   C4-7 `garnet_salt` se nomme ; la source réseau retient le bâtiment que ㉚ retient (raffinerie seule ; labo avant une presse)
    [Category("LaSuite")]
    public class LaSuitePlayModeTests
    {
        /// <summary>Le nom d'un dealer TEL QUE LE BACK LE SERT : un objet `{key, params:{prenom}}` (TD-757 — les tests posaient une chaîne à la main).</summary>
        private static DealerNomI18nDto Nom(string prenom) =>
            new DealerNomI18nDto { key = "game.fiction.dealer.name", @params = new DealerNomParamsDto { prenom = prenom } };

        [SetUp] public void SetUp() => MafiaCleanCity.I18n.I18nCatalog.Oublier();
        [TearDown] public void TearDown() => MafiaCleanCity.I18n.I18nCatalog.Oublier();

        private static EtatDeLaSuite Neuf() => new EtatDeLaSuite
        {
            Palier = 1, LaboId = "labo-1", Cuisson = "IDLE", PrecurseurType = "PYRALIN", Stock = "NONE",
            Dealers = new DealerDto[0],
            Lieutenants = new[] { new RosterRow { lieutenant_id = "lt-1", name = "Lt. Tull", rule_count_band = "NONE" } },
        };

        private static List<string> Ids(EtatDeLaSuite e) => LaSuite.Lignes(e).Select(l => l.Id).ToList();

        [Test]
        public void S1_A1_LeLaboAttendDuPyralin_Commander()
        {
            LigneDeLaSuite a = LaSuite.Lignes(Neuf()).First();
            Assert.AreEqual("A1", a.Id);
            Assert.AreEqual("Pyralin\u00a0: le labo en attend", a.Titre);
            Assert.AreEqual("Sans ça, rien ne cuit.", a.Phrase);
            Assert.AreEqual(GesteDeLaSuite.Commander, a.Geste);
            Assert.AreEqual("Commander", a.MotDuGeste);
        }

        [Test]
        public void S2_A2_EnRoute_SansGeste()
        {
            EtatDeLaSuite e = Neuf(); e.CommandeEnRoute = true;
            LigneDeLaSuite a = LaSuite.Lignes(e).First();
            Assert.AreEqual("A2", a.Id);
            Assert.AreEqual("Pyralin\u00a0: en route", a.Titre);
            Assert.AreEqual("À son arrivée, lancez la cuisson.", a.Phrase);
            Assert.AreEqual(GesteDeLaSuite.Aucun, a.Geste, "rien à faire qu'attendre");
            e.CommandeArrivee = true;
            Assert.IsFalse(Ids(e).Any(i => i.StartsWith("A")), "arrivée mais pas encore en stock : ni A1 (commande passée), ni A2");
        }

        [Test]
        public void S3_A3_LePyralinEstLa_Cuire_EtLEmporteSurA2()
        {
            EtatDeLaSuite e = Neuf(); e.Stock = "LOW";
            LigneDeLaSuite a = LaSuite.Lignes(e).First();
            Assert.AreEqual("A3", a.Id);
            Assert.AreEqual("Pyralin\u00a0: c’est arrivé", a.Titre);
            Assert.AreEqual("Lancez la cuisson.", a.Phrase);
            Assert.AreEqual(GesteDeLaSuite.Cuire, a.Geste);
            Assert.AreEqual("Cuire", a.MotDuGeste);
            e.CommandeEnRoute = true;
            Assert.AreEqual("A3", LaSuite.Lignes(e).First().Id, "du stock ET une commande en route : le geste possible d'abord");
            e.Cuisson = "MID";
            Assert.IsFalse(Ids(e).Any(i => i == "A3" || i == "A1"), "une cuisson en cours éteint A1 et A3");
        }

        [Test]
        public void S3bis_ApresUneCuisson_LeLaboRecuit()
        {
            EtatDeLaSuite e = Neuf(); e.Cuisson = "DONE";
            Assert.AreEqual("A1", LaSuite.Lignes(e).First().Id, "cuisson tirée, étagère vide : commander");
            e.CommandeEnRoute = true;
            Assert.AreEqual("A2", LaSuite.Lignes(e).First().Id, "commande en route : attendre");
            e.CommandeEnRoute = false; e.Stock = "LOW";
            Assert.AreEqual("A3", LaSuite.Lignes(e).First().Id, "cuisson tirée, du stock : cuire");
        }

        [Test]
        public void S4_B_PersonneNeVend_UnDealerAuTravailLEteint()
        {
            LigneDeLaSuite b = LaSuite.Lignes(Neuf()).Single(l => l.Id == "B");
            Assert.AreEqual("Personne ne vend encore", b.Titre);
            Assert.AreEqual("Un dealer sur un coin de vente, et la marchandise part.", b.Phrase);
            Assert.AreEqual(GesteDeLaSuite.VoirLaVente, b.Geste);
            Assert.AreEqual("Voir la vente", b.MotDuGeste);

            EtatDeLaSuite e = Neuf();
            e.Dealers = new[] { new DealerDto { dealer = "d1", activity_band = "IDLE", cash_band = "NONE" } };
            Assert.Contains("B", Ids(e), "un dealer au repos : personne ne vend encore");
            e.Dealers = new[] { new DealerDto { dealer = "d1", activity_band = "WORKING", cash_band = "LOW" } };
            Assert.IsFalse(Ids(e).Contains("B"), "un dealer au travail éteint B");
        }

        [Test]
        public void S5_C_LaCaisseLaPlusPleine_RemplaceB()
        {
            EtatDeLaSuite e = Neuf();
            e.Dealers = new[]
            {
                new DealerDto { dealer = "d1", name_i18n = Nom("Mirko"), activity_band = "WORKING", cash_band = "MODERATE" },
                new DealerDto { dealer = "d2", name_i18n = Nom("Sacha"), activity_band = "IDLE", cash_band = "FULL" },
            };
            List<LigneDeLaSuite> l = LaSuite.Lignes(e);
            Assert.IsFalse(l.Any(x => x.Id == "B"), "C remplace B");
            LigneDeLaSuite c = l.Single(x => x.Id == "C");
            Assert.AreEqual("La caisse se remplit chez Sacha", c.Titre, "la plus pleine d'abord");
            Assert.AreEqual("Ramassez-la : elle rejoint la planque.", c.Phrase, "espace insécable de la table, à l'octet");
            Assert.AreEqual(GesteDeLaSuite.Ramasser, c.Geste);
            Assert.AreEqual("Ramasser", c.MotDuGeste);
            e.Dealers[1].cash_band = "LOW";
            Assert.AreEqual("La caisse se remplit chez Mirko", LaSuite.Lignes(e).Single(x => x.Id == "C").Titre);
        }

        [Test]
        public void S6_D_TousSansRegle_EtAuMoinsUn()
        {
            LigneDeLaSuite d = LaSuite.Lignes(Neuf()).Single(l => l.Id == "D");
            Assert.AreEqual("Vos lieutenants attendent une consigne", d.Titre);
            Assert.AreEqual("Une première règle, et ils tiennent sans vous.", d.Phrase);
            Assert.AreEqual(GesteDeLaSuite.EcrireUneRegle, d.Geste);
            Assert.AreEqual("Écrire une règle", d.MotDuGeste);

            EtatDeLaSuite e = Neuf();
            e.Lieutenants = new[] { e.Lieutenants[0], new RosterRow { lieutenant_id = "lt-2", rule_count_band = "FEW" } };
            Assert.IsFalse(Ids(e).Contains("D"), "un lieutenant qui a une règle éteint D");
            e.Lieutenants = new RosterRow[0];
            Assert.IsFalse(Ids(e).Contains("D"), "sans lieutenant, personne n'attend de consigne");
        }

        [Test]
        public void S7_LeBloc_Ordre_AuPlusTrois_EtSesDisparitions()
        {
            CollectionAssert.AreEqual(new[] { "A1", "B", "D" }, Ids(Neuf()), "le joueur neuf de ux_vide_2609 : A1, B, D, dans l'ordre");
            Assert.LessOrEqual(Ids(Neuf()).Count, LaSuite.LignesAuPlus);

            EtatDeLaSuite carte = Neuf(); carte.CarteDeTete = true;
            Assert.IsEmpty(Ids(carte), "jamais au-dessus (ni à la place) d'une carte à fort levier");
            EtatDeLaSuite palier2 = Neuf(); palier2.Palier = 2;
            Assert.IsEmpty(Ids(palier2), "disparaît au palier 2");
            EtatDeLaSuite inconnu = Neuf(); inconnu.Palier = null;
            Assert.IsEmpty(Ids(inconnu), "palier non lu : rien");
            var rien = new EtatDeLaSuite
            {
                Palier = 1, LaboId = "labo-1", Cuisson = "MID", PrecurseurType = "PYRALIN", Stock = "LOW",
                Dealers = new[] { new DealerDto { dealer = "d1", activity_band = "WORKING", cash_band = "LOW" } },
                Lieutenants = new[] { new RosterRow { lieutenant_id = "lt-1", rule_count_band = "MANY" } },
            };
            Assert.IsEmpty(Ids(rien), "rien de vrai : le bloc disparaît");
            Assert.IsEmpty(LaSuite.Lignes(null));
        }

        [Test]
        public void S8_UneLectureManquee_NAffirmeRien_UnPrecurseurInconnuNonPlus()
        {
            var e = new EtatDeLaSuite { Palier = 1 };
            Assert.IsEmpty(Ids(e), "ni labo, ni dealers, ni lieutenants lus : aucune ligne (pas de « personne ne vend » sur une panne)");
            EtatDeLaSuite x = Neuf(); x.PrecurseurType = "UNOBTANIUM";
            Assert.IsFalse(Ids(x).Any(i => i.StartsWith("A")), "précurseur hors domaine : la ligne du labo se tait (jamais la valeur brute)");
            EtatDeLaSuite servi = Neuf();
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string>
            {
                { "building.precursor.pyralin", "§Pyr" }, { "accueil.suite.le_labo_attend_du_precurseur", "L:{precurseur}" },
            });
            Assert.AreEqual("L:§Pyr", LaSuite.Lignes(servi).First().Titre, "la clé servie de la table 72, et le nom servi du précurseur");
        }

        /// <summary>L'état qui rend S : les mots attendus sont ceux du design « geste visible » §5 (colonne FR, à l'octet).</summary>
        private static EtatDeLaSuite MarchandiseAuLabo()
        {
            EtatDeLaSuite e = Neuf();
            e.Cuisson = "DONE"; e.Caisses = "LOW"; e.SubstanceDesCaisses = "BRINDLE";
            e.Dealers = new[] { new DealerDto { dealer = "d1", activity_band = "WORKING", cash_band = "LOW" } };
            return e;
        }

        [Test]
        public void C1_S_LaMarchandiseAttendAuLabo_AvecOuSansStock()
        {
            foreach (string stock in new[] { "NONE", "LOW" })
                foreach (string caisses in new[] { "LOW", "MEDIUM", "HIGH" })
                {
                    EtatDeLaSuite e = MarchandiseAuLabo(); e.Stock = stock; e.Caisses = caisses;
                    LigneDeLaSuite s = LaSuite.Lignes(e).First();
                    Assert.AreEqual("S", s.Id, $"stock {stock}, caisses {caisses}");
                    Assert.AreEqual("La marchandise attend au labo", s.Titre);
                    Assert.AreEqual("Envoyez-la au coin de vente\u00a0: c’est là qu’elle se vend.", s.Phrase);
                    Assert.AreEqual(GesteDeLaSuite.FaireSortir, s.Geste);
                    Assert.AreEqual("Faire sortir", s.MotDuGeste);
                    Assert.IsFalse(Ids(e).Any(i => i.StartsWith("A")), "S occupe la place A");
                }
            EtatDeLaSuite sansPrecurseur = MarchandiseAuLabo(); sansPrecurseur.Stock = null; sansPrecurseur.PrecurseurType = null;
            Assert.AreEqual("S", LaSuite.Lignes(sansPrecurseur).First().Id, "S ne dépend ni du stock ni du précurseur");
        }

        [Test]
        public void C2_S_ChaqueConditionManquante_LEteint()
        {
            Assert.Contains("S", Ids(MarchandiseAuLabo()), "contrôle positif : l'état de départ rend S");
            var manques = new Dictionary<string, Action<EtatDeLaSuite>>
            {
                { "caisses NONE", e => e.Caisses = "NONE" },
                { "caisses non lues", e => e.Caisses = null },
                { "caisses hors domaine", e => e.Caisses = "FULL" },
                { "substance ASH", e => e.SubstanceDesCaisses = "ASH" },
                { "substance non servie", e => e.SubstanceDesCaisses = null },
                { "aucun dealer", e => e.Dealers = new DealerDto[0] },
                { "dealers non lus", e => e.Dealers = null },
                { "dealer au repos", e => e.Dealers[0].activity_band = "IDLE" },
                { "dealer retiré", e => e.Dealers[0].withdrawn = true },
                { "cuisson en cours", e => e.Cuisson = "MID" },
                { "cuisson non lue", e => e.Cuisson = null },
                { "pas de labo", e => e.LaboId = null },
            };
            foreach (var manque in manques)
            {
                EtatDeLaSuite e = MarchandiseAuLabo(); manque.Value(e);
                Assert.IsFalse(Ids(e).Contains("S"), manque.Key);
            }
        }

        private static EtatDeLaSuite Bloque(string cause, string stock, string cuisson = "IDLE", bool enRoute = false)
        {
            EtatDeLaSuite e = Neuf(); e.CauseDuRefus = cause; e.Stock = stock; e.Cuisson = cuisson; e.CommandeEnRoute = enRoute;
            return e;
        }

        /// <summary>La ligne du labo rendue (S, A1, A2, A3), ou null.</summary>
        private static string DuLabo(EtatDeLaSuite e) => Ids(e).FirstOrDefault(i => i == "S" || i.StartsWith("A"));

        [Test]
        public void K1_DeQuoiCuire_OuLePrimaireManque_QuelQueSoitLeStock()
        {
            foreach (string cuisson in new[] { "IDLE", "DONE" })
                foreach (string stock in new[] { "NONE", "LOW" })
                {
                    Assert.AreEqual("A3", DuLabo(Bloque("NONE", stock, cuisson)), $"NONE, {cuisson}, stock {stock}");
                    Assert.AreEqual("A3", DuLabo(Bloque("NONE", stock, cuisson, enRoute: true)), "le geste avant l'attente");
                    Assert.AreEqual("A1", DuLabo(Bloque("PRIMARY", stock, cuisson)), $"PRIMARY, {cuisson}, stock {stock}");
                    Assert.AreEqual("A2", DuLabo(Bloque("PRIMARY", stock, cuisson, enRoute: true)), "commande en route : attendre");
                }
        }

        [Test]
        public void K2_UnSecondaireManque_AucuneLigneDeLabo_LeResteDemeure()
        {
            foreach (string cause in new[] { "THALMITE", "GARNET_SALT" })
                foreach (string cuisson in new[] { "IDLE", "DONE" })
                    foreach (string stock in new[] { "NONE", "LOW" })
                        foreach (bool enRoute in new[] { false, true })
                            CollectionAssert.AreEqual(new[] { "B", "D" }, Ids(Bloque(cause, stock, cuisson, enRoute)),
                                $"{cause}, {cuisson}, stock {stock}, en route {enRoute}");
        }

        [Test]
        public void K3_DoneEtSecondaireManquant_LaLigneFaireSortirReste()
        {
            foreach (string cause in new[] { "THALMITE", "GARNET_SALT" })
            {
                EtatDeLaSuite e = MarchandiseAuLabo(); e.CauseDuRefus = cause;
                LigneDeLaSuite s = LaSuite.Lignes(e).First();
                Assert.AreEqual("S", s.Id, cause);
                Assert.AreEqual(GesteDeLaSuite.FaireSortir, s.Geste);
                Assert.IsFalse(LaSuite.Lignes(e).Any(l => l.Geste == GesteDeLaSuite.Cuire), "seul le geste de cuisson disparaît");
            }
        }

        [Test]
        public void K4_CauseNonLueOuInconnue_LaRegleDuStock()
        {
            foreach (string cause in new[] { null, "", "INCONNUE" })
            {
                foreach (string cuisson in new[] { "IDLE", "DONE" })
                {
                    Assert.AreEqual("A1", DuLabo(Bloque(cause, "NONE", cuisson)), $"« {cause} », {cuisson}, stock NONE");
                    Assert.AreEqual("A2", DuLabo(Bloque(cause, "NONE", cuisson, enRoute: true)));
                    Assert.AreEqual("A3", DuLabo(Bloque(cause, "LOW", cuisson)));
                    Assert.AreEqual("A3", DuLabo(Bloque(cause, "LOW", cuisson, enRoute: true)));
                }
                Assert.IsNull(DuLabo(Bloque(cause, "LOW", "MID")));
            }
        }

        [Test]
        public void K5_HorsRepos_LaCauseNeDecideRien()
        {
            foreach (string cause in new[] { "NONE", "PRIMARY", "THALMITE", "GARNET_SALT" })
            {
                Assert.IsNull(DuLabo(Bloque(cause, "LOW", "MID")), $"{cause} : une cuisson en cours");
                Assert.AreEqual("A2", DuLabo(Bloque(cause, "NONE", "MID", enRoute: true)), $"{cause} : la ligne d'avant");
            }
        }

        [Test]
        public void K6_PrimaireEnRoute_ApresUnePremiereLivraison_A2()
        {
            foreach (string cuisson in new[] { "IDLE", "DONE" })
                foreach (string stock in new[] { "NONE", "LOW" })
                {
                    EtatDeLaSuite e = Bloque("PRIMARY", stock, cuisson, enRoute: true); e.CommandeArrivee = true;
                    Assert.AreEqual("A2", DuLabo(e), $"PRIMARY, {cuisson}, stock {stock}");
                }
            foreach (string cause in new[] { null, "", "INCONNUE", "NONE" })
            {
                EtatDeLaSuite e = Bloque(cause, "NONE", enRoute: true); e.CommandeArrivee = true;
                Assert.AreEqual(cause == "NONE" ? "A3" : null, DuLabo(e), $"« {cause} » : inchangé");
            }
            EtatDeLaSuite enCours = Bloque("PRIMARY", "NONE", "MID", enRoute: true); enCours.CommandeArrivee = true;
            Assert.IsNull(DuLabo(enCours), "cuisson en cours : inchangé");
        }

        private const string CorpsDesPrecurseurs = "{\"payload\":{\"data\":{\"building\":\"b-lab\",\"precursor_type\":\"PYRALIN\",\"stock_band\":\"LOW\"," +
            "\"cook_blocker\":\"PRIMARY\",\"has_pending_order\":true,\"has_arrived_order\":true}}}";

        [Test]
        public void K7_LeBlocageSeLitSurLeDtoDesPrecurseurs()
        {
            Assert.AreEqual("PRIMARY", JsonUtility.FromJson<GetOperationalPrecursorsEnvelope>(CorpsDesPrecurseurs).payload.data.cook_blocker);
            Assert.IsNull(JsonUtility.FromJson<GetOperationalPrecursorsEnvelope>(CorpsDesPrecurseurs.Replace("\"cook_blocker\":\"PRIMARY\",", ""))
                .payload.data.cook_blocker, "non servi : non lu");
        }

        [UnityTest]
        public IEnumerator K8_LaSourceReseauPorteLeBlocageJusquaLEtat()
        {
            HttpListener ecouteur = Ecouter(out string url);
            try
            {
                Servir(ecouteur);
                EtatDeLaSuite e = null;
                yield return new SourceDeLaSuiteReseau { BaseUrl = url }.Lire("jeton", false, lu => e = lu);
                Assert.IsNotNull(e);
                Assert.AreEqual("b-lab", e.LaboId, "anti-vacuité : le labo est découvert");
                Assert.AreEqual("PRIMARY", e.CauseDuRefus);
                Assert.AreEqual("A2", DuLabo(e), "stock LOW, mais le primaire manque et une commande est en route");
            }
            finally { ecouteur.Close(); }
        }

        // ── Palier C3 ──────────────────────────────────────────────────────────────────────────────────────────────────────────
        // Contrôles positifs (spec C3), chacun doit rougir : décider par la liste sans la cause ⇒ P2 (palier 1) ; ouvrir ㉚ depuis la
        // ligne d'ingrédient ⇒ P1 ; ignorer `equipment_upgrade_state` ⇒ P3 (et P5 par la source réseau).

        private static SecondaryPrecursorDto Secondaire(string type, bool suffit = false, bool enRoute = false) =>
            new SecondaryPrecursorDto { precursor_type = type, enough_for_batch = suffit, has_pending_order = enRoute };

        private static SecondaryPrecursorDto[] UnManque() => new[] { Secondaire("THALMITE", suffit: true), Secondaire("GARNET_SALT") };

        private static EtatDeLaSuite AvecListe(string cause, string stock, SecondaryPrecursorDto[] liste, bool enRoute = false,
            string cuisson = "IDLE")
        {
            EtatDeLaSuite e = Bloque(cause, stock, cuisson, enRoute); e.Secondaires = liste;
            return e;
        }

        [Test]
        public void P1_SecondaireManquant_LaLigneDIngredient_OuvreLaFiche_JamaisLAppro()
        {
            foreach (string cause in new[] { "THALMITE", "GARNET_SALT" })
                foreach (string cuisson in new[] { "IDLE", "DONE" })
                    foreach (string stock in new[] { "NONE", "LOW" })
                        foreach (bool enRoute in new[] { false, true })
                            Assert.AreEqual("A4", DuLabo(AvecListe(cause, stock, UnManque(), enRoute, cuisson)), $"{cause} {cuisson} {stock} {enRoute}");

            LigneDeLaSuite a = LaSuite.Lignes(AvecListe("THALMITE", "LOW", UnManque())).First();
            Assert.AreEqual("Il manque un ingrédient au labo", a.Titre);
            Assert.AreEqual("Sans ça, rien ne cuit.", a.Phrase);
            Assert.AreEqual("Commander", a.MotDuGeste);
            Assert.AreEqual(GesteDeLaSuite.CommanderSurLaFiche, a.Geste);

            var nav = new NavigateurQuiMonte();
            try
            {
                MonoBehaviour ouvert = LaSuitePanelController.OuvrirPar(nav, a.Geste, "labo-7");
                Assert.IsInstanceOf<MafiaCleanCity.Operational.BuildingCardController>(ouvert, "la fiche, jamais ㉚");
                Assert.AreEqual("labo-7", ((MafiaCleanCity.Operational.BuildingCardController)ouvert).BuildingId);
                Assert.AreEqual(1, nav.Montes.Count);
            }
            finally { foreach (GameObject g in nav.Montes) Object.DestroyImmediate(g); }
        }

        [Test]
        public void P2_Palier1_CauseNone_DeuxEntreesInsuffisantes_A3_AucuneLigneDIngredient()
        {
            var deux = new[] { Secondaire("THALMITE"), Secondaire("GARNET_SALT") };
            Assert.AreEqual("A3", DuLabo(AvecListe("NONE", "LOW", deux)));
            foreach (string cause in new[] { "NONE", "PRIMARY", null, "", "INCONNUE" })
                Assert.IsFalse(Ids(AvecListe(cause, "LOW", deux)).Contains("A4"), $"cause « {cause} » : la liste seule ne décide pas");
            Assert.IsNull(DuLabo(AvecListe("THALMITE", "LOW", deux, cuisson: "MID")), "hors repos la cause ne décide rien");
        }

        [Test]
        public void P2bis_SecondairesCouverts_A1SeulementEtagereVideSansCommande()
        {
            var listes = new[]
            {
                new[] { Secondaire("THALMITE", enRoute: true), Secondaire("GARNET_SALT", enRoute: true) },
                new[] { Secondaire("THALMITE", suffit: true), Secondaire("GARNET_SALT", suffit: true) },
                new[] { Secondaire("THALMITE", suffit: true), Secondaire("GARNET_SALT", enRoute: true) },
            };
            foreach (SecondaryPrecursorDto[] liste in listes)
            {
                Assert.AreEqual("A1", DuLabo(AvecListe("THALMITE", "NONE", liste)), "étagère vide, primaire pas en route");
                Assert.IsNull(DuLabo(AvecListe("THALMITE", "NONE", liste, enRoute: true)), "primaire en route : aucune ligne");
                Assert.IsNull(DuLabo(AvecListe("THALMITE", "LOW", liste)), "étagère garnie : aucune ligne");
            }
            Assert.IsNull(DuLabo(AvecListe("THALMITE", "NONE", new SecondaryPrecursorDto[0])), "liste vide : comme avant");
        }

        [Test]
        public void P3_MonteeEnCours_NiA2NiA3_LeResteDemeure()
        {
            EtatDeLaSuite Montee(EtatDeLaSuite e, string montee = "IN_PROGRESS") { e.Montee = montee; return e; }

            Assert.IsNull(DuLabo(Montee(Bloque("NONE", "LOW"))), "pas de « Cuire »");
            Assert.IsNull(DuLabo(Montee(Bloque("NONE", "NONE", enRoute: true))), "pas de « lancez la cuisson »");
            Assert.IsNull(DuLabo(Montee(Bloque("NONE", "NONE", "MID", enRoute: true))), "ni hors repos");
            Assert.AreEqual("A1", DuLabo(Montee(Bloque("PRIMARY", "NONE"))), "commander marche pendant la montée");
            Assert.AreEqual("A4", DuLabo(Montee(AvecListe("THALMITE", "LOW", UnManque()))));
            Assert.AreEqual("S", DuLabo(Montee(MarchandiseAuLabo())));
            foreach (string montee in new[] { null, "", "AVAILABLE", "AT_MAX", "NOT_APPLICABLE" })
            {
                Assert.AreEqual("A3", DuLabo(Montee(Bloque("NONE", "LOW"), montee)), $"« {montee} » : inchangé");
                Assert.AreEqual("A2", DuLabo(Montee(Bloque("NONE", "NONE", "MID", enRoute: true), montee)), $"« {montee} » : inchangé");
            }
        }

        [Test]
        public void P4_IdleEtMedium_LaLigneFaireSortir()
        {
            EtatDeLaSuite e = MarchandiseAuLabo(); e.Cuisson = "IDLE"; e.Caisses = "MEDIUM";
            Assert.AreEqual("S", LaSuite.Lignes(e).First().Id);
        }

        [UnityTest]
        public IEnumerator P5_LaSourceReseauLitLesSecondairesEtLaMontee()
        {
            const string precurseurs = "{\"payload\":{\"data\":{\"building\":\"b-lab\",\"precursor_type\":\"PYRALIN\",\"stock_band\":\"LOW\"," +
                "\"cook_blocker\":\"THALMITE\",\"secondary_precursors\":[{\"precursor_type\":\"THALMITE\",\"has_pending_order\":false," +
                "\"enough_for_batch\":false}]}}}";
            const string fiche = "{\"payload\":{\"data\":{\"building\":\"b-lab\",\"equipment_upgrade_state\":\"IN_PROGRESS\"}}}";
            HttpListener ecouteur = Ecouter(out string url);
            try
            {
                Servir(ecouteur, precurseurs: precurseurs, fiche: fiche);
                EtatDeLaSuite e = null;
                yield return new SourceDeLaSuiteReseau { BaseUrl = url }.Lire("jeton", false, lu => e = lu);
                Assert.IsNotNull(e);
                Assert.AreEqual("IN_PROGRESS", e.Montee);
                Assert.AreEqual(1, e.Secondaires.Length);
                Assert.AreEqual("A4", DuLabo(e));
            }
            finally { ecouteur.Close(); }
        }

        [Test]
        public void C47_LeSelDeGrenat_SeNomme()
        {
            Assert.AreEqual("Sel de grenat", LaSuite.NomDuPrecurseur("GARNET_SALT"));
        }

        /// <summary>Le choix lui-même est gardé côté ㉚ (`BatimentQuiCuisine`) ; ici, que la source réseau le SUIT.</summary>
        [UnityTest]
        public IEnumerator C47_LaSourceReseauRetientLeBatimentQuiCuisine()
        {
            var cas = new[]
            {
                (servis: "{\"building\":\"b-ref\",\"operational_type\":\"refinery\"}", retenu: "b-ref"),
                (servis: "{\"building\":\"b-presse\",\"operational_type\":\"press_house\"},{\"building\":\"b-lab\",\"operational_type\":\"lab\"}",
                    retenu: "b-lab"),
            };
            foreach (var c in cas)
            {
                HttpListener ecouteur = Ecouter(out string url);
                try
                {
                    Servir(ecouteur, c.servis, c.retenu);
                    EtatDeLaSuite e = null;
                    yield return new SourceDeLaSuiteReseau { BaseUrl = url }.Lire("jeton", false, lu => e = lu);
                    Assert.IsNotNull(e);
                    Assert.AreEqual(c.retenu, e.LaboId, c.servis);
                    Assert.AreEqual("IDLE", e.Cuisson, "la cuisson lue est celle du bâtiment retenu");
                }
                finally { ecouteur.Close(); }
            }
        }

        private static HttpListener Ecouter(out string url)
        {
            var sonde = new TcpListener(IPAddress.Loopback, 0);
            sonde.Start();
            int port = ((IPEndPoint)sonde.LocalEndpoint).Port;
            sonde.Stop();
            url = "http://127.0.0.1:" + port;
            var ecouteur = new HttpListener();
            ecouteur.Prefixes.Add(url + "/");
            ecouteur.Start();
            return ecouteur;
        }

        /// <summary>Les routes que la source lit pour le labo ; toute autre rend 503 (sa donnée reste non lue). `servis` : les bâtiments
        /// de me/buildings ; `cuisine` : le seul dont la route `lab/:id` répond.</summary>
        private static void Servir(HttpListener ecouteur, string servis = "{\"building\":\"b-lab\",\"operational_type\":\"lab\"}",
            string cuisine = "b-lab", string precurseurs = CorpsDesPrecurseurs, string fiche = null)
        {
            ecouteur.BeginGetContext(ar =>
            {
                try
                {
                    HttpListenerContext ctx = ecouteur.EndGetContext(ar);
                    string reponse = null;
                    string chemin = ctx.Request.Url.AbsolutePath;
                    if (chemin == "/v1/operational/lab/" + cuisine)
                        reponse = "{\"payload\":{\"data\":{\"building\":\"" + cuisine + "\",\"cook_stage_band\":\"IDLE\"}}}";
                    if (chemin == "/v1/operational/building/" + cuisine) reponse = fiche;
                    switch (chemin)
                    {
                        case "/v1/progression": reponse = "{\"payload\":{\"data\":{\"vocabulary_tier\":1}}}"; break;
                        case "/v1/me/buildings": reponse = "{\"payload\":{\"data\":{\"buildings\":[" + servis + "]}}}"; break;
                        case "/v1/operational/precursors": reponse = precurseurs; break;
                    }
                    byte[] octets = System.Text.Encoding.UTF8.GetBytes(reponse ?? "");
                    ctx.Response.StatusCode = reponse == null ? 503 : 200;
                    ctx.Response.ContentType = "application/json";
                    ctx.Response.OutputStream.Write(octets, 0, octets.Length);
                    ctx.Response.Close();
                    Servir(ecouteur, servis, cuisine, precurseurs, fiche);
                }
                catch (Exception) { }   // écouteur fermé : fin du test
            }, null);
        }

        /// <summary>Monte un composant INERTE (objet désactivé : ni Awake ni Start, aucun réseau) — on lit ce que le geste lui a posé.</summary>
        private sealed class NavigateurQuiMonte : IShellNavigator
        {
            public readonly List<GameObject> Montes = new List<GameObject>();
            public T MonterLocataireEnSurimpression<T>() where T : MonoBehaviour, IShellTenant
            {
                var go = new GameObject(typeof(T).Name);
                go.SetActive(false);
                Montes.Add(go);
                return go.AddComponent<T>();
            }
        }

        [Test]
        public void C3_FaireSortir_OuvreLaFicheDeCeLabo()
        {
            var nav = new NavigateurQuiMonte();
            try
            {
                MonoBehaviour ouvert = LaSuitePanelController.OuvrirPar(nav, GesteDeLaSuite.FaireSortir, "labo-7");
                Assert.IsInstanceOf<MafiaCleanCity.Operational.BuildingCardController>(ouvert);
                Assert.AreEqual("labo-7", ((MafiaCleanCity.Operational.BuildingCardController)ouvert).BuildingId);
                Assert.IsNull(LaSuitePanelController.OuvrirPar(nav, GesteDeLaSuite.FaireSortir, null), "jamais sans labo");
                Assert.AreEqual(1, nav.Montes.Count);
            }
            finally { foreach (GameObject g in nav.Montes) Object.DestroyImmediate(g); }
        }

        private sealed class NavigateurTemoin : IShellNavigator
        {
            public readonly List<Type> Montes = new List<Type>();
            public T MonterLocataireEnSurimpression<T>() where T : MonoBehaviour, IShellTenant { Montes.Add(typeof(T)); return null; }
        }

        [Test]
        public void S9_LesGestes_OuvrentParLeShell()
        {
            var nav = new NavigateurTemoin();
            LaSuitePanelController.OuvrirPar(nav, GesteDeLaSuite.Commander, "labo-1");
            LaSuitePanelController.OuvrirPar(nav, GesteDeLaSuite.Cuire, "labo-1");
            LaSuitePanelController.OuvrirPar(nav, GesteDeLaSuite.VoirLaVente, "labo-1");
            LaSuitePanelController.OuvrirPar(nav, GesteDeLaSuite.Ramasser, "labo-1");
            LaSuitePanelController.OuvrirPar(nav, GesteDeLaSuite.EcrireUneRegle, "labo-1");
            LaSuitePanelController.OuvrirPar(nav, GesteDeLaSuite.Blanchir, "labo-1");
            LaSuitePanelController.OuvrirPar(nav, GesteDeLaSuite.Cuire, null);
            LaSuitePanelController.OuvrirPar(nav, GesteDeLaSuite.Aucun, "labo-1");
            LaSuitePanelController.OuvrirPar(nav, GesteDeLaSuite.CommanderSurLaFiche, "labo-1");
            CollectionAssert.AreEqual(new[]
            {
                typeof(MafiaCleanCity.Operational.ChaineDApproScreenController),
                typeof(MafiaCleanCity.Operational.BuildingCardController),
                typeof(SellingScreenController), typeof(SellingScreenController),
                typeof(LieutenantScreenController),
                typeof(MafiaCleanCity.Operational.FiliereScreenController),
                typeof(MafiaCleanCity.Operational.BuildingCardController),
            }, nav.Montes, "㉚ · ② (avec son labo, jamais sans) · ㉟ · ㉟ · ⑧ · ㊵ — rien pour « aucun » — puis ② (ingrédient)");
        }

        [Test]
        public void S11_LaPlanque_E_EtLaCaisseQuiSeRetireQuandElleEstPleine()
        {
            EtatDeLaSuite e = Neuf(); e.ChargePlanque = "NOMINAL";
            LigneDeLaSuite planque = LaSuite.Lignes(e).Single(l => l.Id == "E");
            Assert.AreEqual("De l’argent attend dans la planque", planque.Titre);
            Assert.AreEqual("Blanchissez-le\u00a0: il ne rapporte rien tant qu’il dort.", planque.Phrase, "insécable et apostrophe de la table 76, à l'octet");
            Assert.AreEqual(GesteDeLaSuite.Blanchir, planque.Geste);
            Assert.AreEqual("Blanchir", planque.MotDuGeste);
            CollectionAssert.AreEqual(new[] { "A1", "B", "E" }, Ids(e), "ordre A · B|C · E · D, au plus 3 : D tombe");

            // FULL : la variante, ET la caisse (C) se retire — « Ramassez-la » pousserait vers un refus.
            EtatDeLaSuite plein = Neuf();
            plein.Dealers = new[] { new DealerDto { dealer = "d1", name_i18n = Nom("Sacha"), activity_band = "WORKING", cash_band = "FULL" } };
            Assert.Contains("C", Ids(plein), "précondition : une caisse à ramasser, planque non lue");
            plein.ChargePlanque = "FULL";
            List<LigneDeLaSuite> l = LaSuite.Lignes(plein);
            Assert.IsFalse(l.Any(x => x.Id == "C"), "planque FULL (valeur servie) : la ligne C n'est pas montrée");
            LigneDeLaSuite pleine = l.Single(x => x.Id == "E-pleine");
            Assert.AreEqual("La planque est pleine", pleine.Titre);
            Assert.AreEqual("Blanchissez\u00a0: sinon, la caisse des dealers ne peut plus s’y vider.", pleine.Phrase);
            CollectionAssert.AreEqual(new[] { "A1", "E-pleine", "D" }, l.Select(x => x.Id).ToList());
            plein.ChargePlanque = "HIGH";
            Assert.Contains("C", Ids(plein), "HIGH n'est pas FULL : la caisse se ramasse encore");

            foreach (string rien in new[] { "EMPTY", "ZZZ", null })
            {
                EtatDeLaSuite x = Neuf(); x.ChargePlanque = rien;
                Assert.IsFalse(Ids(x).Any(i => i.StartsWith("E")), $"planque « {rien ?? "non lue"} » : aucune ligne E");
            }
            Assert.AreEqual(4, LaSuite.RangDeCharge("FULL"));
            Assert.AreEqual(-1, LaSuite.RangDeCharge("ZZZ"));
        }

        /// <summary>Le motif d'une DÉFINITION du rang : un aiguillage qui rend un entier pour « NOMINAL ».</summary>
        private static readonly System.Text.RegularExpressions.Regex DefinitionDuRang =
            new System.Text.RegularExpressions.Regex(@"case\s+""NOMINAL""\s*:\s*return\s+\d");

        [Test]
        public void S12_UneSeuleDefinitionDuRangDeCharge()
        {
            Assert.IsTrue(DefinitionDuRang.IsMatch("switch (c) { case \"NOMINAL\": return 2; }"), "contrôle positif : une copie fabriquée est vue");
            string racine = System.IO.Path.Combine(Application.dataPath, "Scripts");
            var sites = System.IO.Directory.GetFiles(racine, "*.cs", System.IO.SearchOption.AllDirectories)
                .Where(f => DefinitionDuRang.IsMatch(System.IO.File.ReadAllText(f)))
                .Select(System.IO.Path.GetFileName).ToList();
            CollectionAssert.AreEqual(new[] { "ChargeDePlanque.cs" }, sites,
                "la règle « planque la plus chargée » n'a qu'UNE définition ; les autres sites délèguent à ChargeDePlanque.Rang");
            foreach (string v in new[] { "EMPTY", "LOW", "NOMINAL", "HIGH", "FULL", "ZZZ", null })
                Assert.AreEqual(ChargeDePlanque.Rang(v), LaSuite.RangDeCharge(v), $"LaSuite délègue ({v ?? "null"})");
        }

        // S13 (f1 26/09, run VPS : 8 requêtes enchaînées) — l'ordonnanceur parallèle : toutes les tâches finissent, elles AVANCENT ENSEMBLE
        // (entrelacées, pas l'une après l'autre), les coroutines imbriquées sont suivies, une tâche nulle est ignorée.
        private static IEnumerator Tache(List<string> journal, string nom, int etapes)
        {
            for (int i = 0; i < etapes; i++) { journal.Add(nom + i); yield return null; }
        }
        private static IEnumerator Imbriquee(List<string> journal) { journal.Add("i-avant"); yield return Tache(journal, "n", 2); journal.Add("i-apres"); }

        [Test]
        public void S13_EnParallele_LesTachesAvancentEnsemble()
        {
            var j = new List<string>();
            IEnumerator e = SourceDeLaSuiteReseau.EnParallele(Tache(j, "a", 3), null, Tache(j, "b", 3), Imbriquee(j));
            int frames = 0;
            while (e.MoveNext()) frames++;
            CollectionAssert.IsSubsetOf(new[] { "a0", "a1", "a2", "b0", "b1", "b2", "i-avant", "n0", "n1", "i-apres" }, j, "toutes les étapes ont eu lieu");
            Assert.Less(j.IndexOf("b0"), j.IndexOf("a1"), "ENTRELACÉES : b commence avant que a ait fini (pas séquentiel)");
            Assert.Less(j.IndexOf("n1"), j.IndexOf("i-apres"), "l'imbriquée est suivie jusqu'au bout avant de reprendre son parent");
            Assert.LessOrEqual(frames, 5, $"3 étapes en parallèle ⇒ ~3-4 frames, pas 3+3+4 ({frames})");
        }

        // R1 (juge ⊥ r4) — l'EFFET, hors réseau (demandé par la relecture de 86 : V10 épinglait des valeurs et restait vert si on remettait `childForceExpandHeight = true`) :
        // une rangée chargée, puis les TROIS boutons ont la MÊME hauteur de 110 u, ne sont pas étirés à la hauteur de leur rangée, et chacun CONTIENT son libellé.
        [Test]
        public void S14_R1_LesTroisBoutons_MemeHauteur_ContiennentLeurLibelle()
        {
            var hote = new GameObject("LaSuiteEffet", typeof(RectTransform));
            try
            {
                ((RectTransform)hote.transform).sizeDelta = new Vector2(1288f, 1700f);
                LaSuitePanelController p = hote.AddComponent<LaSuitePanelController>();
                p.Rendre(Neuf());
                Canvas.ForceUpdateCanvases();
                foreach (var g in hote.GetComponentsInChildren<UnityEngine.UI.LayoutGroup>(true).Reverse())
                    UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)g.transform);
                var gestes = hote.GetComponentsInChildren<Transform>(true).Where(t => t.name.StartsWith("Geste_")).Select(t => (RectTransform)t).ToList();
                Assert.GreaterOrEqual(gestes.Count, 3, $"anti-vacuité : trois gestes rendus ({gestes.Count})");
                foreach (RectTransform g in gestes)
                {
                    Assert.AreEqual(LaSuitePanelController.HauteurDuGeste, g.rect.height, 0.5f, $"{g.name} : 110 u FIXES, pas la hauteur de sa rangée (119 et 133 px au r4)");
                    var mot = g.GetComponentInChildren<TMPro.TextMeshProUGUI>(true);
                    float besoin = mot.GetPreferredValues(mot.text).x + 2f * LaSuitePanelController.RembourrageDuGeste;
                    Assert.GreaterOrEqual(g.rect.width + 0.5f, besoin, $"{g.name} : le bouton ({g.rect.width:0.#} u) contient « {mot.text} » + rembourrages ({besoin:0.#} u)");
                }
                Assert.AreEqual(1, gestes.Select(g => Mathf.Round(g.rect.height)).Distinct().Count(), "les trois ont la MÊME hauteur");
            }
            finally { Object.DestroyImmediate(hote); }
        }

        [Test]
        public void S10_LePanneau_PremierGesteDore_A2SansBouton_RienDeVraiRienDeRendu()
        {
            var hote = new GameObject("LaSuite", typeof(RectTransform));
            try
            {
                LaSuitePanelController p = hote.AddComponent<LaSuitePanelController>();
                var vus = new List<bool>();
                p.Rendue += v => vus.Add(v);

                EtatDeLaSuite e = Neuf(); e.CommandeEnRoute = true;   // A2 (sans geste), B, D
                p.Rendre(e);
                CollectionAssert.AreEqual(new[] { "A2", "B", "D" }, p.LignesRendues.Select(l => l.Id).ToList());
                Transform[] tout = hote.GetComponentsInChildren<Transform>(true);
                Assert.IsFalse(tout.Any(t => t.name.StartsWith("Geste_") && t.parent.name == "Ligne_A2"), "A2 : aucun bouton");
                Transform vente = tout.Single(t => t.name == "Geste_VoirLaVente");
                Transform regle = tout.Single(t => t.name == "Geste_EcrireUneRegle");
                Assert.AreEqual(MafiaCleanCity.Theme.DesignTokens.Current.ficheCtaOrBas, vente.GetComponent<UnityEngine.UI.Image>().color,
                    "le PREMIER geste montré est doré (A2 n'en a pas : c'est B)");
                Assert.AreNotEqual(MafiaCleanCity.Theme.DesignTokens.Current.ficheCtaOrBas, regle.GetComponent<UnityEngine.UI.Image>().color,
                    "les suivants ne le sont pas");
                var textes = hote.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true).Select(t => t.text).ToList();
                Assert.Contains("LA SUITE", textes, "l'intitulé du bloc, en capitales");
                Assert.IsEmpty(textes.Where(AccueilCanonPlayModeTests.TexteDeDeveloppeur).ToList(), "aucun texte de développeur");

                EtatDeLaSuite palier2 = Neuf(); palier2.Palier = 2;
                p.Rendre(palier2);
                Assert.IsFalse(p.Visible);
                CollectionAssert.AreEqual(new[] { true, false }, vus, "le shell apprend chaque rendu : montré, puis éteint");
            }
            finally { Object.DestroyImmediate(hote); }
        }
    }
}
