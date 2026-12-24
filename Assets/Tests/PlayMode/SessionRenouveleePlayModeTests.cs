using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.TestTools;
using MafiaCleanCity;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Shell.Tests
{
    // LA SESSION DE 15 MINUTES, C3-1a puis C3-1b (design 2026-12-24 §6) — HORS RÉSEAU : transport, stockage et heure injectés (I-2 : un écouteur 127.0.0.1).
    //   F1   une copie périmée du jeton part avec le courant ; un inconnu part à l'identique ; vide ⇒ aucun en-tête
    //   F2   les DEUX dates, à 900 et à 300 ; à 0, rien de planifié
    //   F5   la reprise est un signin SEUL : 0 inscription, 0 écriture de la paire ; les cinq issues se distinguent
    //   F10  MafiaCI rend le statique à la sortie de chaque classe, hors des deux `if` conditionnés
    //   et : la prise unique du refresh_token, « jeter tout », la transmission des champs par `Acquerir`
    // Par le VRAI shell (C3-1b) : F2 (seuil, minuterie), F3 (un seul vol), F4 (repli), F6 (coffre), F10, F11, F15 (invisible) ; I-2 (le fil).
    // C3-1c1 : F3 (401), F6 (3 et 4, coffre pendant un vol ou l'acquisition), F8 sans écran (paliers), F15 (a), armement, D-3, D-4.
    // C3-1d : F2b, F8, F9, F12, F13, F14 (fin), lancement, robustesse — l'écran d'échec en cours de partie.
    // C3-1c2 : F7, F14, le retour dû (reprise, jour servi, refus, coffre), D-4 en S2 ; trous de la revue de c1 : I-1, I-2, D-1, D-2, D-7.
    [Category("SessionRenouvelee")]
    public class SessionRenouveleePlayModeTests
    {
        private static readonly DateTime Envoi = new DateTime(2026, 12, 24, 10, 0, 0, DateTimeKind.Utc);

        private sealed class Stockage : IStockageDeCompte
        {
            public readonly Dictionary<string, string> D = new Dictionary<string, string>();
            public int Ecritures;
            public string Lire(string cle) => D.TryGetValue(cle, out string v) ? v : null;
            public void Ecrire(string cle, string valeur) { Ecritures++; D[cle] = valeur; }
        }

        private sealed class Auth : IAuthDuCompte
        {
            public Func<ReponseDAuth> Signin, Signup;
            public int Signins, Signups;
            public IEnumerator SeConnecter(string id, string secret, Action<ReponseDAuth> fin) { Signins++; fin(Signin()); yield break; }
            public IEnumerator SInscrire(string nom, string secret, string cle, Action<ReponseDAuth> fin) { Signups++; fin(Signup()); yield break; }
        }

        private static ReponseDAuth Servie(string jeton) =>
            new ReponseDAuth { Http = 200, Jeton = jeton, Refresh = "r-" + jeton, SessionId = "s-" + jeton, ExpiresInS = 900 };
        private static ReponseDAuth Ko(long http, string code = null) => new ReponseDAuth { Http = http, Code = code };

        private static Stockage AvecPaire()
        {
            var s = new Stockage();
            s.D[CompteDeLAppareil.CleNom] = "Holm le Clou";
            s.D[CompteDeLAppareil.CleSecret] = "secret-stocke";
            return s;
        }

        private static void Derouler(IEnumerator racine)
        {
            var pile = new Stack<IEnumerator>(); pile.Push(racine);
            while (pile.Count > 0)
            {
                if (!pile.Peek().MoveNext()) { pile.Pop(); continue; }
                if (pile.Peek().Current is IEnumerator imbriquee) pile.Push(imbriquee);
            }
        }

        private static IssueDeReprise Reprendre(Auth a, Stockage s)
        {
            IssueDeReprise issue = null;
            Derouler(CompteDeLAppareil.SeReconnecter(a, s, x => issue = x));
            return issue;
        }

        private static IssueDuCompte Acquerir(Auth a, Stockage s)
        {
            IssueDuCompte issue = null;
            Derouler(CompteDeLAppareil.Acquerir(a, s, () => 1, () => "secret-neuf", () => "cle", x => issue = x, g => "Nom " + g));
            return issue;
        }

        private static string EnTetePose(string jeton)
        {
            using (var req = UnityWebRequest.Get("http://hote/x"))
            {
                ClientHttp.Authentifier(req, jeton);
                return req.GetRequestHeader(ClientHttp.EnTeteAutorisation);
            }
        }

        private string localeAvant;

        [SetUp]
        public void SetUp() => localeAvant = MafiaCleanCity.I18n.I18nCatalog.LocaleVoulue;

        [TearDown]
        public void TearDown()
        {
            if (shell != null && shell.ShellCanvas != null) Object.DestroyImmediate(shell.ShellCanvas.gameObject);
            if (shellGo != null) Object.DestroyImmediate(shellGo);
            shell = null; shellGo = null;
            if (racinesAvant != null)
                foreach (GameObject g in MafiaCleanCity.Operational.Tests.AdresseDuBackPlayModeTests.Racines()
                             .Where(g => g != null && !racinesAvant.Contains(g)).ToList())
                    Object.DestroyImmediate(g);
            racinesAvant = null;
            ecouteur?.Close();
            ecouteur = null;
            ClientHttp.Substitution = null;
            AdresseDuBack.Oublier();
            EtatPublieParLeShell.RendrePourTest();
            MafiaCleanCity.I18n.I18nCatalog.Oublier();
            MafiaCleanCity.I18n.I18nCatalog.LocaleVoulue = localeAvant;   // « Fermer le coffre » la repose
            LogAssert.ignoreFailingMessages = false;
        }

        // ── F1 ───────────────────────────────────────────────────────────────────────────────────────────────────────────────────
        [Test]
        public void F1_UneCopiePerimee_PartAvecLeJetonCourant_UnInconnuALIdentique()
        {
            var session = new SessionRenouvelable();
            session.Poser("jeton-1", "r1", "s1", 900, Envoi);
            session.Poser("jeton-2", "r2", "s1", 900, Envoi);
            StringAssert.EndsWith(" jeton-1", EnTetePose("jeton-1"), "POSITIF : sans délégué branché, l'ancien ressort inchangé");

            ClientHttp.Substitution = session.Substituer;
            StringAssert.EndsWith(" jeton-2", EnTetePose("jeton-1"), "ancien ⇒ courant");
            StringAssert.EndsWith(" jeton-2", EnTetePose("jeton-2"), "le courant reste le courant");
            StringAssert.EndsWith(" jeton-x", EnTetePose("jeton-x"), "inconnu ⇒ à l'identique");
            Assert.IsNull(EnTetePose(""), "vide : aucun en-tête");
            Assert.IsNull(EnTetePose(null), "null : aucun en-tête");

            var issue = Reprendre(new Auth { Signin = () => Servie("jeton-3") }, AvecPaire());
            ReponseDAuth r = issue.Reponse;
            session.Poser(r.Jeton, r.Refresh, r.SessionId, r.ExpiresInS, Envoi);
            StringAssert.EndsWith(" jeton-3", EnTetePose("jeton-1"), "après un signin de reprise, les anciens mènent encore au neuf");
            StringAssert.EndsWith(" jeton-3", EnTetePose("jeton-2"));

            ClientHttp.Substitution = _ => "";
            Assert.IsNull(EnTetePose("jeton-1"), "un résultat vide ne pose aucun en-tête");
        }

        // ── F2 ───────────────────────────────────────────────────────────────────────────────────────────────────────────────────
        [TestCase(900, 780)]
        [TestCase(300, 225)]
        public void F2_LesDeuxDates_SuiventLaDureeServie(int expiresInS, int seuilS)
        {
            var session = new SessionRenouvelable();
            session.Poser("jeton-1", "r1", "s1", expiresInS, Envoi);
            Assert.AreEqual(Envoi.AddSeconds(expiresInS), session.Echeance, "échéance = envoi + expires_in_s");
            Assert.AreEqual(Envoi.AddSeconds(seuilS), session.Seuil, "seuil = échéance − Min(120 s, expires_in_s / 4)");

            session.Poser("jeton-2", "r2", "s1", 0, Envoi);
            Assert.IsNull(session.Echeance, "expires_in_s = 0 : rien de planifié, même après une session planifiée");
            Assert.IsNull(session.Seuil);
        }

        // ── F5 ───────────────────────────────────────────────────────────────────────────────────────────────────────────────────
        [TestCase(401L, "AUTH_INVALID_CREDENTIALS", false)]
        [TestCase(404L, "ACCOUNT_NOT_FOUND", true)]
        public void F5_LaReprise_NInscritJamais_EtNeReecritPasLaPaire(long http, string code, bool acquerirChangeLeNom)
        {
            var auth = new Auth { Signin = () => Ko(http, code), Signup = () => Servie("jeton-neuf") };
            Stockage appareil = AvecPaire();
            var avant = new Dictionary<string, string>(appareil.D);

            Assert.AreEqual(IssueDeReprise.Etat.Refuse, Reprendre(auth, appareil).Quoi);
            Assert.AreEqual(1, auth.Signins);
            Assert.AreEqual(0, auth.Signups, "la reprise n'inscrit JAMAIS");
            Assert.AreEqual(0, appareil.Ecritures, "la paire n'est jamais réécrite");
            CollectionAssert.AreEquivalent(avant, appareil.D);

            // CONTRÔLE POSITIF, mêmes doubles : `Acquerir`, lui, inscrit (une fois) — et sur 404 change de paire.
            Acquerir(auth, appareil);
            Assert.AreEqual(1, auth.Signups, "les doubles voient bien une inscription quand il y en a une");
            Assert.AreEqual(acquerirChangeLeNom, appareil.D[CompteDeLAppareil.CleNom] != avant[CompteDeLAppareil.CleNom]);
        }

        [Test]
        public void F5_LesAutresIssuesDeLaReprise_SeDistinguent()
        {
            foreach (var reponse in new[] { Ko(0), Ko(503), Ko(200), Ko(429), Ko(403), null })
            {
                var auth = new Auth { Signin = () => reponse };
                Assert.AreEqual(IssueDeReprise.Etat.Ambigu, Reprendre(auth, AvecPaire()).Quoi, "rien de tranché : " + reponse?.Http);
                Assert.AreEqual(0, auth.Signups);
            }

            const string cle = "error.auth.account_banned", phrase = "Ce compte est fermé.";
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", new Dictionary<string, string> { { cle, phrase } });
            var sanction = new Auth { Signin = () => new ReponseDAuth { Http = 403, Code = "ACCOUNT_BANNED",
                Corps = "{\"payload\":{\"error\":{\"code\":\"ACCOUNT_BANNED\",\"user_facing_i18n_key\":\"" + cle + "\"}}}" } };
            var issue = Reprendre(sanction, AvecPaire());
            Assert.AreEqual(IssueDeReprise.Etat.Sanctionne, issue.Quoi);
            Assert.AreEqual(phrase, issue.PhraseServie, "la phrase servie accompagne la sanction");

            var sansPaire = new Auth();
            Assert.AreEqual(IssueDeReprise.Etat.SansPaire, Reprendre(sansPaire, new Stockage()).Quoi);
            Assert.AreEqual(0, sansPaire.Signins + sansPaire.Signups, "aucune paire : aucun appel");
        }

        // C3-1a après TD-1922 : la reprise suit la règle d'`Acquerir`. « Les deux codes connus ⇒ Refuse » est au premier F5.
        [TestCase(401L, null, null)]
        [TestCase(404L, null, "404 page not found")]
        [TestCase(404L, "RESOURCE_NOT_FOUND", null)]
        [TestCase(403L, null, null)]
        [TestCase(401L, "ACCOUNT_NOT_FOUND", null)]
        [TestCase(404L, "AUTH_INVALID_CREDENTIALS", null)]
        public void F5_SansRefusDuJeu_LaRepriseResteAmbigue(long http, string code, string corps)
        {
            var auth = new Auth { Signin = () => new ReponseDAuth { Http = http, Code = code, Corps = corps } };
            Stockage appareil = AvecPaire();
            var avant = new Dictionary<string, string>(appareil.D);

            Assert.AreEqual(IssueDeReprise.Etat.Ambigu, Reprendre(auth, appareil).Quoi);
            Assert.AreEqual(0, auth.Signups);
            Assert.AreEqual(0, appareil.Ecritures);
            CollectionAssert.AreEquivalent(avant, appareil.D);
        }

        [TestCase("ACCOUNT_SUSPENDED")]
        [TestCase("ACCOUNT_BANNED")]
        public void F5_LaSanction_ArreteLaReprise(string code)
        {
            var auth = new Auth { Signin = () => Ko(403, code) };
            Assert.AreEqual(IssueDeReprise.Etat.Sanctionne, Reprendre(auth, AvecPaire()).Quoi);
            Assert.AreEqual(0, auth.Signups);
        }

        // ── la transmission par `Acquerir` (ses trois sorties « connecté ») ─────────────────────────────────────────────────────
        [Test]
        public void Acquerir_TransmetLaSession_ParSesTroisSorties()
        {
            void Verifier(IssueDuCompte i, string jeton, string sortie)
            {
                Assert.AreEqual(IssueDuCompte.Etat.Connecte, i.Quoi, sortie);
                Assert.AreEqual(jeton, i.Jeton, sortie);
                Assert.AreEqual("r-" + jeton, i.Refresh, sortie);
                Assert.AreEqual("s-" + jeton, i.SessionId, sortie);
                Assert.AreEqual(900, i.ExpiresInS, sortie);
            }

            Verifier(Acquerir(new Auth { Signin = () => Servie("a") }, AvecPaire()), "a", "signin");
            Verifier(Acquerir(new Auth { Signup = () => Servie("b") }, new Stockage()), "b", "signup");
            Verifier(Acquerir(new Auth { Signup = () => Ko(409, "SIGNUP_CALLSIGN_TAKEN"), Signin = () => Servie("c") }, new Stockage()),
                "c", "signin après nom pris");
        }

        // ── la prise et le coffre ────────────────────────────────────────────────────────────────────────────────────────────────
        [Test]
        public void LeRefresh_NeSePrendQuUneFois()
        {
            var session = new SessionRenouvelable();
            session.Poser("jeton-1", "r1", "s1", 900, Envoi);
            Assert.AreEqual("r1", session.PrendreLeRefresh());
            Assert.IsNull(session.PrendreLeRefresh(), "un second envoi révoquerait la session");
            session.Poser("jeton-2", "r2", null, 900, Envoi);
            Assert.AreEqual("r2", session.PrendreLeRefresh(), "la session suivante en porte un neuf");
            Assert.AreEqual("s1", session.SessionId, "sans session_id servi, celui de l'authentification reste");
        }

        [Test]
        public void JeterTout_VideLaTable_EtChangeLEpoque()
        {
            var session = new SessionRenouvelable();
            session.Poser("jeton-1", "r1", "s1", 900, Envoi);
            session.Poser("jeton-2", "r2", "s1", 900, Envoi);
            int epoque = session.Epoque;
            Assert.AreEqual("jeton-2", session.Substituer("jeton-1"), "POSITIF : la table mène au courant avant de jeter");

            session.JeterTout();
            Assert.AreEqual("jeton-1", session.Substituer("jeton-1"), "la table est vide");
            Assert.AreEqual(epoque + 1, session.Epoque);
            Assert.IsNull(session.PrendreLeRefresh());
            Assert.IsNull(session.SessionId);
            Assert.IsNull(session.Echeance);
            Assert.IsNull(session.Seuil);

            session.Poser("jeton-3", "r3", "s3", 900, Envoi);
            Assert.AreEqual("jeton-2", session.Substituer("jeton-2"), "un jeton d'avant le coffre ne mène pas à la session neuve");
        }

        // ═══ C3-1b — le VRAI shell ═══════════════════════════════════════════════════════════════════════════════════════════════
        private sealed class AuthRetenue : IAuthDuCompte
        {
            public Func<ReponseDAuth> Signin, Signup = () => Ko(0);
            public bool Retenir, Leve;
            public int Signins, Signups;
            public List<string> Journal;
            public IEnumerator SeConnecter(string id, string secret, Action<ReponseDAuth> fin)
            {
                Signins++;
                Journal?.Add("signin");
                while (Retenir) yield return null;
                if (Leve) throw new InvalidOperationException("transport de test");
                fin(Signin());
            }
            public IEnumerator SInscrire(string nom, string secret, string cle, Action<ReponseDAuth> fin) { Signups++; fin(Signup()); yield break; }
        }

        private sealed class Renouvellement : ITransportDeRenouvellement
        {
            public Func<ReponseDAuth> Reponse;
            public bool Retenir, Leve;
            public readonly List<string> Envois = new List<string>();   // les refresh_token envoyés
            public readonly List<string> Sessions = new List<string>();  // le session_id de chacun
            public List<string> Journal;
            public IEnumerator Renouveler(string refreshToken, string sessionId, Action<ReponseDAuth> fin)
            {
                Journal.Add("refresh");
                Envois.Add(refreshToken);
                Sessions.Add(sessionId);
                while (Retenir) yield return null;
                if (Leve) throw new InvalidOperationException("transport de test " + refreshToken);
                fin(Reponse());
            }
        }

        /// <summary>La session de jeu : compte les `open` / `close` ; par défaut, jour de la famille SERVI et égal à celui de l'ouverture.</summary>
        private sealed class Jeu : ITransportDeSession
        {
            public int Ouvertures, Fermetures;
            /// <summary>Jours absents du corps ; jours différents (jusqu'au prochain `close`) ; `open` refusé.</summary>
            public bool SansJours, Ecart, EnEchec;
            /// <summary>Le PROCHAIN `open` seul attend `Relache` ; ce qu'il répondra est lu à son départ.</summary>
            public bool RetenirLaProchaine, Relache;
            public List<string> Journal;
            public IEnumerator Fermer(string jeton, Action<long, string> echec) { Fermetures++; Ecart = false; Journal.Add("close " + jeton); yield break; }
            public IEnumerator Ouvrir(string jeton, Action<SessionOpenDto> ok, Action<long, string> echec)
            {
                Ouvertures++;
                Journal.Add("open " + jeton);
                bool enEchec = EnEchec;
                var dto = new SessionOpenDto { session_id = "jeu", queue = new MafiaCleanCity.Operational.Exceptions.ExceptionCardDto[0] };
                if (!SansJours) { dto.JourDeFamille = 7; dto.JourDeFamilleALOuverture = Ecart ? 6 : 7; }
                if (RetenirLaProchaine) { RetenirLaProchaine = false; while (!Relache) yield return null; }
                if (enEchec) echec(500, "double");
                else ok(dto);
            }
        }

        private sealed class Sortie : IHorodatageDeSortie
        {
            private DateTime? v;
            public DateTime? Lire() => v;
            public void Ecrire(DateTime utc) => v = utc;
            public void Effacer() => v = null;
        }

        /// <summary>La route légère : 401 par défaut, 0 = les deux jours de la famille, égaux ; la réponse peut être retenue.</summary>
        private sealed class HorlogeDouble : ITransportDeLHorloge
        {
            public int Code = 401;
            public bool Retenir;
            /// <summary>La PROCHAINE lecture seule attend `Relache`, puis réussit.</summary>
            public bool RetenirLaProchaine, Relache;
            public readonly List<string> Jetons = new List<string>();
            public IEnumerator Lire(string jeton, Action<HorlogeLegereDto> ok, Action<long, string> echec)
            {
                Jetons.Add(jeton);
                if (RetenirLaProchaine)
                {
                    RetenirLaProchaine = false;
                    while (!Relache) yield return null;
                    ok(new HorlogeLegereDto { JourDeFamille = 7, JourDOuvertureDeFamille = 7 });
                    yield break;
                }
                while (Retenir) yield return null;
                if (Code == 0) ok(new HorlogeLegereDto { JourDeFamille = 7, JourDOuvertureDeFamille = 7 });
                else echec(Code, "double");
            }
        }

        private GameObject shellGo;
        private AppShell shell;
        private HorlogeDouble horlogeLegere;
        private readonly List<float> paliers = new List<float>();
        private int permis;   // le nombre d'attentes de S2 que le test laisse finir
        private HashSet<GameObject> racinesAvant;
        private DateTime maintenant;
        private AuthRetenue auth;
        private Renouvellement renouvellement;
        private Jeu jeu;
        private Sortie sortie;
        private readonly List<string> journal = new List<string>();   // l'ORDRE des signin, refresh, close et open

        /// <summary>Monte un shell en régime appareil ; `Start()` signe à la frame suivante, avec « jeton-1 ».</summary>
        private void Monter(int expiresInS = 900, float cadenceS = 3600f)
        {
            LogAssert.ignoreFailingMessages = true;   // port fermé : le réseau du reste du shell est un bruit attendu
            racinesAvant = new HashSet<GameObject>(MafiaCleanCity.Operational.Tests.AdresseDuBackPlayModeTests.Racines());
            AdresseDuBack.PoserPourTest("http://127.0.0.1:9");
            maintenant = Envoi;
            journal.Clear();
            auth = new AuthRetenue
            {
                Journal = journal,
                // L'aller-retour du lancement dure 30 s : l'échéance doit partir de l'ENVOI, pas de la réponse.
                Signin = () => { maintenant = maintenant.AddSeconds(30); var r = Servie("jeton-1"); r.ExpiresInS = expiresInS; return r; }
            };
            renouvellement = new Renouvellement { Reponse = () => Servie("jeton-2"), Journal = journal };
            jeu = new Jeu { Journal = journal };
            sortie = new Sortie();
            shellGo = new GameObject("AppShell_Session");
            shell = shellGo.AddComponent<AppShell>();
            shell.RegimeAppareilPourTest = true;
            shell.AuthDuComptePourTest = auth;
            shell.StockageDuComptePourTest = AvecPaire();
            shell.HorodatageDeSortie = sortie;
            shell.TransportDeSessionPourTest = jeu;
            shell.TransportDeRenouvellementPourTest = renouvellement;
            horlogeLegere = new HorlogeDouble();
            shell.TransportDeLHorlogePourTest = horlogeLegere;
            shell.CadenceDeLHorlogeS = 3600f;   // seules les lectures du test jouent
            paliers.Clear();
            permis = 0;
            shell.AttenteDeRepriseS = s => { paliers.Add(s); return Delai(); };
            shell.CadenceDuRenouvellementS = cadenceS;   // très haute par défaut : seuls les contrôles du test jouent
            shell.Horloge = () => maintenant;
        }

        private static IEnumerator Attendre(Func<bool> condition, float secondes = 20f)
        {
            float t0 = Time.realtimeSinceStartup;
            while (!condition() && Time.realtimeSinceStartup - t0 < secondes) yield return null;
            Assert.IsTrue(condition(), "attente non satisfaite");
        }

        private static IEnumerator Laisser(float secondes)
        {
            float t0 = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - t0 < secondes) yield return null;
        }

        /// <summary>Le lancement est fini quand un locataire vit et que plus rien ne se monte.</summary>
        private IEnumerator Lancement()
        {
            yield return Attendre(() => shell.Token != null && shell.MountedTenantGameObject != null);
            int vus = -1;
            while (vus != shell.MontagesEffectues) { vus = shell.MontagesEffectues; yield return Laisser(1f); }
        }

        private IEnumerator Suivre(Action fin)
        {
            yield return shell.UnControleDeRenouvellement();
            fin();
        }

        private IEnumerator Controle()
        {
            bool fini = false;
            shell.StartCoroutine(Suivre(() => fini = true));
            yield return Attendre(() => fini);
        }

        private IEnumerator Delai()
        {
            while (permis == 0) yield return null;
            permis--;
        }

        private IEnumerator SuivreLaLecture(Action fin)
        {
            yield return shell.UneLectureDeLHorloge();
            fin();
        }

        private IEnumerator Lecture()
        {
            bool fini = false;
            shell.StartCoroutine(SuivreLaLecture(() => fini = true));
            yield return Attendre(() => fini);
        }

        /// <summary>Laisse finir l'attente en cours : un signin de plus, puis le palier suivant.</summary>
        private IEnumerator Palier()
        {
            int signins = auth.Signins, vus = paliers.Count;
            permis = 1;
            yield return Attendre(() => auth.Signins == signins + 1 && paliers.Count == vus + 1, 5f);
        }

        /// <summary>Refresh sans réponse et signin 503 au seuil : la reprise est en S2, au premier palier.</summary>
        private IEnumerator EntrerEnS2(int secondes = 780)
        {
            yield return Lancement();
            renouvellement.Reponse = () => Ko(0);
            auth.Signin = () => Ko(503);
            maintenant = Envoi.AddSeconds(secondes);
            yield return Controle();
            CollectionAssert.AreEqual(new[] { 5f }, paliers, "en S2, au premier palier");
        }

        /// <summary>UNE remontée d'écran : l'instance a changé, et le compte de montages est celui d'un seul `RemonterLEcranCourant`.</summary>
        private void AssertUneRemontee(GameObject locataire, int montagesAvant)
        {
            Assert.AreEqual(1, shell.RemonteesDeReprise, "exactement une remontée");
            AssertUnMontage(locataire, montagesAvant);
        }

        /// <summary>UN remontage, quel que soit son auteur (par une session neuve, `RemonteesDeReprise` reste à 0).</summary>
        private void AssertUnMontage(GameObject locataire, int montagesAvant)
        {
            Assert.AreNotSame(locataire, shell.MountedTenantGameObject);
            int parLaReprise = shell.MontagesEffectues - montagesAvant, avant = shell.MontagesEffectues;
            shell.RemonterLEcranCourant();
            Assert.Greater(parLaReprise, 0);
            Assert.AreEqual(shell.MontagesEffectues - avant, parLaReprise);
        }

        // ── F2, par le shell ─────────────────────────────────────────────────────────────────────────────────────────────────────
        [UnityTest]
        public IEnumerator F2_Shell_UnEnvoiAuSeuil_RienAvant_NiEnArrierePlan([Values(900, 300)] int duree)
        {
            int seuilS = duree == 900 ? 780 : 225;
            Monter(duree);
            yield return Lancement();
            Assert.IsNull(shell.DerniereIssueDuCompte.Refresh, "I-1 : l'issue gardée ne porte plus le refresh_token");

            maintenant = Envoi.AddSeconds(seuilS - 1);
            yield return Controle();
            Assert.AreEqual(0, renouvellement.Envois.Count, "juste avant le seuil : rien");

            maintenant = Envoi.AddSeconds(seuilS);
            shellGo.SendMessage("OnApplicationPause", true);
            yield return Controle();
            Assert.AreEqual(0, renouvellement.Envois.Count, "en arrière-plan : rien");

            shellGo.SendMessage("OnApplicationPause", false);
            yield return Controle();
            CollectionAssert.AreEqual(new[] { "r-jeton-1" }, renouvellement.Envois, "au seuil : un envoi, avec le refresh du lancement");
            CollectionAssert.AreEqual(new[] { "s-jeton-1" }, renouvellement.Sessions, "et le session_id de l'authentification");
            Assert.AreEqual("jeton-2", shell.Token);
        }

        [UnityTest]
        public IEnumerator F2_Shell_DureeNulle_AucunEnvoi_Jamais()
        {
            Monter(0);
            yield return Lancement();
            int signins = auth.Signins;
            maintenant = Envoi.AddDays(1);
            yield return Controle();
            Assert.AreEqual(0, renouvellement.Envois.Count);
            Assert.AreEqual(signins, auth.Signins);
        }

        [UnityTest]
        public IEnumerator F2_Shell_LaMinuterie_PartDElleMeme_AuSeuil()
        {
            Monter(900, 0.1f);
            yield return Lancement();
            Assert.AreEqual(0, renouvellement.Envois.Count, "avant le seuil, la boucle sonde sans rien envoyer");
            maintenant = Envoi.AddSeconds(780);
            yield return Attendre(() => shell.Token == "jeton-2", 5f);
            yield return Laisser(0.5f);
            Assert.AreEqual(1, renouvellement.Envois.Count, "un seul envoi : la session neuve a son propre seuil");
        }

        // ── F3 : un seul vol ─────────────────────────────────────────────────────────────────────────────────────────────────────
        [UnityTest]
        public IEnumerator F3_DeuxControles_UnSeulEnvoi_LeSecondAttendLeJetonNeuf()
        {
            Monter();
            yield return Lancement();
            maintenant = Envoi.AddSeconds(780);
            renouvellement.Retenir = true;
            string luParLePremier = null, luParLeSecond = null;
            shell.StartCoroutine(Suivre(() => luParLePremier = shell.Token));
            shell.StartCoroutine(Suivre(() => luParLeSecond = shell.Token));
            yield return Laisser(0.2f);
            Assert.AreEqual(1, renouvellement.Envois.Count);
            Assert.IsNull(luParLeSecond, "le second ATTEND la fin du vol");
            Assert.AreEqual("jeton-1", shell.Token, "le jeton n'est jamais vidé pendant la reprise");

            renouvellement.Retenir = false;
            yield return Attendre(() => luParLePremier != null && luParLeSecond != null, 5f);
            Assert.AreEqual("jeton-2", luParLeSecond);
            Assert.AreEqual(1, renouvellement.Envois.Count);
        }

        // ── F4 : la réponse perdue ou refusée ────────────────────────────────────────────────────────────────────────────────────
        [UnityTest]
        public IEnumerator F4_RefreshSansReponseUtile_UnSigninDeRepli_JamaisUnSecondEnvoi([Values(0L, 503L, 200L, 401L)] long http)
        {
            Monter();
            yield return Lancement();
            int signins = auth.Signins;
            renouvellement.Reponse = () => Ko(http);
            auth.Signin = () => Servie("jeton-3");
            maintenant = Envoi.AddSeconds(780);
            yield return Controle();
            CollectionAssert.AreEqual(new[] { "r-jeton-1" }, renouvellement.Envois);
            Assert.AreEqual(signins + 1, auth.Signins);
            Assert.AreEqual(0, auth.Signups);
            Assert.AreEqual("jeton-3", shell.Token);
            Assert.AreEqual(IssueDeReprise.Etat.Connecte, shell.DerniereIssueDuRenouvellement);

            renouvellement.Reponse = () => Servie("jeton-4");
            maintenant = maintenant.AddSeconds(780);
            yield return Controle();
            CollectionAssert.AreEqual(new[] { "r-jeton-1", "r-jeton-3" }, renouvellement.Envois, "le premier n'est pas renvoyé");
            CollectionAssert.AreEqual(new[] { "s-jeton-1", "s-jeton-3" }, renouvellement.Sessions, "chacun avec la session de SON authentification");
            Assert.AreEqual("jeton-4", shell.Token);
        }

        [UnityTest]
        public IEnumerator F4_RepliSansJeton_AmbiguSeReessaie_RefusEtSanctionArretent([Values(503L, 401L, 403L)] long http)
        {
            string code = http == 401 ? "AUTH_INVALID_CREDENTIALS" : http == 403 ? "ACCOUNT_BANNED" : null;
            var attendu = http == 401 ? IssueDeReprise.Etat.Refuse : http == 403 ? IssueDeReprise.Etat.Sanctionne : IssueDeReprise.Etat.Ambigu;
            Monter();
            yield return Lancement();
            int signins = auth.Signins;
            renouvellement.Reponse = () => Ko(0);
            auth.Signin = () => Ko(http, code);
            maintenant = Envoi.AddSeconds(780);
            yield return Controle();
            yield return Controle();
            Assert.AreEqual(attendu, shell.DerniereIssueDuRenouvellement);
            Assert.AreEqual(signins + 1, auth.Signins, "le second contrôle n'ajoute rien, même sur `Ambigu`");
            if (attendu == IssueDeReprise.Etat.Ambigu) yield return Palier();
            else CollectionAssert.IsEmpty(paliers, "plus d'essai automatique");
            Assert.AreEqual(signins + (attendu == IssueDeReprise.Etat.Ambigu ? 2 : 1), auth.Signins);
            Assert.AreEqual(1, renouvellement.Envois.Count);
            Assert.AreEqual("jeton-1", shell.Token, "le jeton n'est jamais vidé");
        }

        [UnityTest]
        public IEnumerator UnTransportQuiLeve_RelacheLeVol()
        {
            Monter();
            yield return Lancement();
            int signins = auth.Signins;
            renouvellement.Leve = true;
            auth.Leve = true;
            maintenant = Envoi.AddSeconds(780);
            var avertissements = new List<string>();
            Application.LogCallback ecoute = (message, pile, type) =>
            {
                if (type == LogType.Warning && message.StartsWith("[Renouvellement]")) avertissements.Add(message);
            };
            Application.logMessageReceived += ecoute;
            try { yield return Controle(); }
            finally { Application.logMessageReceived -= ecoute; }
            // Les messages des exceptions portent le refresh_token : l'égalité exacte dit que seul le TYPE sort.
            CollectionAssert.AreEqual(new[] { "[Renouvellement] InvalidOperationException", "[Renouvellement] InvalidOperationException" },
                avertissements, "un avertissement par exception (refresh, signin), sans jeton");
            Assert.AreEqual(signins + 1, auth.Signins, "un refresh qui lève est un échec : signin de repli");
            Assert.AreEqual(IssueDeReprise.Etat.Ambigu, shell.DerniereIssueDuRenouvellement);

            auth.Leve = false;
            auth.Signin = () => Servie("jeton-3");
            permis = 1;
            yield return Attendre(() => shell.Token == "jeton-3", 5f);   // le vol a été relâché : le palier suivant agit
        }

        // ── F6 : le coffre pendant le vol ────────────────────────────────────────────────────────────────────────────────────────
        [UnityTest]
        public IEnumerator F6_CoffreFermePendantLeVol_LaReponseEstJetee([Values("refresh", "signin", "refreshEnEchec")] string cas)
        {
            bool pendantLeSignin = cas == "signin";
            Monter();
            yield return Lancement();
            maintenant = Envoi.AddSeconds(780);
            if (pendantLeSignin) { renouvellement.Reponse = () => Ko(0); auth.Retenir = true; auth.Signin = () => Servie("jeton-3"); }
            else renouvellement.Retenir = true;
            if (cas == "refreshEnEchec") renouvellement.Reponse = () => Ko(0);   // l'échec appellerait le repli : sous le coffre, rien ne part
            int avant = auth.Signins;
            bool fini = false;
            shell.StartCoroutine(Suivre(() => fini = true));
            yield return Laisser(0.2f);
            Assert.AreEqual(1, renouvellement.Envois.Count);
            Assert.AreEqual(avant + (pendantLeSignin ? 1 : 0), auth.Signins, "POSITIF : la requête retenue est bien partie");
            Assert.IsFalse(fini);
            int signins = auth.Signins;

            shell.CoffreFerme();
            renouvellement.Retenir = false;
            auth.Retenir = false;
            yield return Attendre(() => fini, 5f);
            Assert.IsNull(shell.Token);
            Assert.IsTrue(shell.CoffreFermeAffiche);
            Assert.AreEqual(1, renouvellement.Envois.Count);
            Assert.AreEqual(signins, auth.Signins, "aucun envoi de plus");
            Assert.IsNull(shell.SessionRenouvelablePourTest.PrendreLeRefresh());
            Assert.IsNull(shell.DerniereIssueDuCompte.Refresh);
            Assert.IsNull(shell.DerniereIssueDuRenouvellement, "une réponse jetée ne tranche rien");

            auth.Signin = () => Servie("jeton-5");
            renouvellement.Reponse = () => Servie("jeton-6");
            shell.RouvrirLeCoffre();
            yield return Lancement();
            Assert.AreEqual("jeton-5", shell.Token);
            maintenant = maintenant.AddSeconds(780);
            yield return Controle();
            Assert.AreEqual("r-jeton-5", renouvellement.Envois.Last());
            Assert.AreEqual("jeton-6", shell.Token, "après « Rouvrir le coffre », le renouvellement remarche");
        }

        [UnityTest]
        public IEnumerator F6_ApresUnRefus_LeCoffreRouvert_RenouvelleANouveau()
        {
            Monter();
            yield return Lancement();
            renouvellement.Reponse = () => Ko(401, "AUTH_INVALID_CREDENTIALS");
            auth.Signin = () => Ko(401, "AUTH_INVALID_CREDENTIALS");
            maintenant = Envoi.AddSeconds(780);
            yield return Controle();
            Assert.AreEqual(IssueDeReprise.Etat.Refuse, shell.DerniereIssueDuRenouvellement, "POSITIF : l'essai automatique est arrêté");

            shell.CoffreFerme();
            auth.Signin = () => Servie("jeton-5");
            renouvellement.Reponse = () => Servie("jeton-6");
            shell.RouvrirLeCoffre();
            yield return Lancement();
            maintenant = maintenant.AddSeconds(780);
            yield return Controle();
            CollectionAssert.AreEqual(new[] { "r-jeton-1", "r-jeton-5" }, renouvellement.Envois, "le refus de la session précédente ne vaut plus");
            Assert.AreEqual("jeton-6", shell.Token);
        }

        [UnityTest]
        public IEnumerator F2_Shell_LEcheancePartDeLHeureDEnvoi_DuRefreshEtDuRepli()
        {
            Monter();
            yield return Lancement();
            // Chaque réponse met 30 s à venir.
            renouvellement.Reponse = () => { maintenant = maintenant.AddSeconds(30); return Servie("jeton-2"); };
            DateTime envoiDuRefresh = maintenant = Envoi.AddSeconds(780);
            yield return Controle();
            Assert.AreEqual(envoiDuRefresh.AddSeconds(900), shell.SessionRenouvelablePourTest.Echeance, "refresh : heure d'envoi");

            renouvellement.Reponse = () => { maintenant = maintenant.AddSeconds(30); return Ko(0); };
            auth.Signin = () => { maintenant = maintenant.AddSeconds(30); return Servie("jeton-3"); };
            DateTime depart = maintenant = envoiDuRefresh.AddSeconds(780);
            yield return Controle();
            Assert.AreEqual("jeton-3", shell.Token);
            Assert.AreEqual(depart.AddSeconds(30 + 900), shell.SessionRenouvelablePourTest.Echeance, "repli : l'envoi du signin, après le refresh raté");
        }

        // ── F10 et F11 : le délégué ──────────────────────────────────────────────────────────────────────────────────────────────
        [Test]
        public void F10_LeShellDetruit_RendSonDelegue_PasCeluiDUnAutre()
        {
            racinesAvant = new HashSet<GameObject>(MafiaCleanCity.Operational.Tests.AdresseDuBackPlayModeTests.Racines());
            foreach (bool unAutre in new[] { false, true })
            {
                shellGo = new GameObject("AppShell_Session");
                shell = shellGo.AddComponent<AppShell>();
                shell.CoffreFerme();   // initialise sans réseau (`Start()` ne tourne pas : détruit dans la même frame)
                Assert.IsNotNull(ClientHttp.Substitution, "POSITIF : le shell a branché le sien");
                Func<string, string> autre = j => j;
                if (unAutre) ClientHttp.Substitution = autre;

                if (shell.ShellCanvas != null) Object.DestroyImmediate(shell.ShellCanvas.gameObject);
                Object.DestroyImmediate(shellGo);
                if (unAutre) Assert.AreSame(autre, ClientHttp.Substitution);
                else Assert.IsNull(ClientHttp.Substitution);
            }
        }

        [UnityTest]
        public IEnumerator F11_ApresRotation_UneCopieDuJetonPartAvecLeNeuf()
        {
            Monter();
            yield return Lancement();
            string copie = shell.Token;
            StringAssert.EndsWith(" jeton-1", EnTetePose(copie), "POSITIF : avant rotation, l'en-tête d'origine");
            maintenant = Envoi.AddSeconds(780);
            yield return Controle();
            StringAssert.EndsWith(" jeton-2", EnTetePose(copie));
        }

        // ── F15 : un renouvellement proactif est invisible ───────────────────────────────────────────────────────────────────────
        [UnityTest]
        public IEnumerator F15_RenouvellementProactif_Invisible([Values(false, true)] bool parLeRepli)
        {
            Monter();
            yield return Lancement();
            if (parLeRepli) { renouvellement.Reponse = () => Ko(0); auth.Signin = () => Servie("jeton-2"); }
            GameObject locataire = shell.MountedTenantGameObject;
            int montages = shell.MontagesEffectues, rouvertes = shell.SessionsRouvertesAuRetour;
            int ouvertures = jeu.Ouvertures, fermetures = jeu.Fermetures;

            maintenant = Envoi.AddSeconds(780);   // avant l'échéance (900) : l'accès vit
            yield return Controle();
            yield return Laisser(0.5f);
            Assert.AreEqual("jeton-2", shell.Token, "anti-vacuité : la session a bien été renouvelée");
            Assert.AreSame(locataire, shell.MountedTenantGameObject);
            Assert.AreEqual(montages, shell.MontagesEffectues);
            Assert.AreEqual(rouvertes, shell.SessionsRouvertesAuRetour);
            Assert.AreEqual(ouvertures, jeu.Ouvertures, "aucun session/open");
            Assert.AreEqual(fermetures, jeu.Fermetures, "aucun session/close");

            yield return shell.AuRetourAuPremierPlan();
            Assert.Greater(jeu.Ouvertures, ouvertures, "POSITIF : sur le même double, un vrai retour ouvre");
        }

        // ── C3-1c1 — le 401 (F3, F6, F15, armement) ──────────────────────────────────────────────────────────────────────────────
        [UnityTest]
        public IEnumerator F3_MinuterieEtAcces401_DansLaMemeFrame_UnSeulEnvoi()
        {
            Monter();
            yield return Lancement();
            maintenant = Envoi.AddSeconds(780);
            renouvellement.Retenir = true;
            bool controle = false, lecture = false;
            shell.StartCoroutine(Suivre(() => controle = true));
            shell.StartCoroutine(SuivreLaLecture(() => lecture = true));
            yield return Laisser(0.2f);
            Assert.AreEqual("jeton-1", horlogeLegere.Jetons.Single(), "POSITIF : la lecture refusée est bien partie");
            Assert.AreEqual(1, renouvellement.Envois.Count);

            renouvellement.Retenir = false;
            yield return Attendre(() => controle && lecture, 5f);
            yield return Laisser(0.3f);
            Assert.AreEqual("jeton-2", shell.Token);
            Assert.AreEqual(1, renouvellement.Envois.Count);
            Assert.AreEqual(0, shell.RemonteesDeReprise, "le 401 avalé ne change pas la cause : seuil, accès vivant");
        }

        [UnityTest]
        public IEnumerator F3_Un401DeLAncienJeton_NeFaitRien_CeluiDuCourant_UneReprise()
        {
            Monter();
            yield return Lancement();
            renouvellement.Reponse = () => Servie("jeton-" + (renouvellement.Envois.Count + 1));
            horlogeLegere.Retenir = true;
            bool lecture = false;
            shell.StartCoroutine(SuivreLaLecture(() => lecture = true));
            maintenant = Envoi.AddSeconds(780);
            yield return Controle();
            Assert.AreEqual("jeton-2", shell.Token, "POSITIF : S1 finie pendant la lecture retenue");
            int signins = auth.Signins;

            horlogeLegere.Retenir = false;
            yield return Attendre(() => lecture, 5f);
            yield return Laisser(0.3f);
            Assert.AreEqual(1, renouvellement.Envois.Count);
            Assert.AreEqual(signins, auth.Signins);
            Assert.AreEqual(0, shell.RemonteesDeReprise);

            GameObject locataire = shell.MountedTenantGameObject;
            int montages = shell.MontagesEffectues;
            yield return Lecture();
            Assert.AreEqual("jeton-2", horlogeLegere.Jetons.Last());
            yield return Attendre(() => shell.RemonteesDeReprise == 1, 5f);
            Assert.AreEqual(2, renouvellement.Envois.Count);
            Assert.AreEqual("jeton-3", shell.Token);
            AssertUneRemontee(locataire, montages);
        }

        [UnityTest]
        public IEnumerator F6_Un401DUneLecturePartieAvantLeCoffre_AucunEnvoi()
        {
            Monter();
            yield return Lancement();
            horlogeLegere.Retenir = true;
            bool lecture = false;
            shell.StartCoroutine(SuivreLaLecture(() => lecture = true));
            Assert.AreEqual(1, horlogeLegere.Jetons.Count, "la lecture est en vol");
            int signins = auth.Signins;

            shell.CoffreFerme();
            horlogeLegere.Retenir = false;
            yield return Attendre(() => lecture, 5f);
            yield return Laisser(0.3f);
            Assert.AreEqual(0, renouvellement.Envois.Count);
            Assert.AreEqual(signins, auth.Signins);
            Assert.IsNull(shell.Token);

            shell.RouvrirLeCoffre();
            yield return Lancement();
            yield return Lecture();
            yield return Attendre(() => renouvellement.Envois.Count == 1, 5f);   // POSITIF : le même 401, coffre ouvert
        }

        [UnityTest]
        public IEnumerator F6_CoffreFermeEntreDeuxPaliers_AucunEnvoi_PuisLeRenouvellementRemarche()
        {
            Monter();
            yield return EntrerEnS2();
            yield return Palier();   // POSITIF : un palier envoie
            int signins = auth.Signins;

            shell.CoffreFerme();
            permis = 1;
            yield return Laisser(0.3f);
            Assert.AreEqual(signins, auth.Signins);
            Assert.AreEqual(1, renouvellement.Envois.Count);
            Assert.IsNull(shell.Token);
            Assert.IsTrue(shell.CoffreFermeAffiche);

            auth.Signin = () => Servie("jeton-5");
            renouvellement.Reponse = () => Servie("jeton-6");
            shell.RouvrirLeCoffre();
            yield return Lancement();
            maintenant = maintenant.AddSeconds(780);
            yield return Controle();
            Assert.AreEqual("jeton-6", shell.Token);
        }

        [UnityTest]
        public IEnumerator CoffreRouvertPendantUnVolRetenu_LaSessionNeuveFaitSonPropreEnvoi([Values("seuil", "401")] string cause)
        {
            Monter();
            yield return Lancement();
            int rang = 0;
            renouvellement.Reponse = () => Servie(rang++ == 0 ? "jeton-2" : "jeton-6");
            renouvellement.Retenir = true;
            maintenant = Envoi.AddSeconds(780);
            shell.StartCoroutine(Suivre(() => { }));
            Assert.AreEqual(1, renouvellement.Envois.Count, "le vol de l'ancienne session est retenu");

            shell.CoffreFerme();
            auth.Signin = () => Servie("jeton-5");
            shell.RouvrirLeCoffre();
            yield return Lancement();
            maintenant = maintenant.AddSeconds(780);
            if (cause == "seuil") shell.StartCoroutine(Suivre(() => { }));
            else yield return Lecture();
            yield return Laisser(0.2f);
            Assert.AreEqual(1, renouvellement.Envois.Count, "rien tant que l'ancien vol court");
            Assert.AreEqual("jeton-5", shell.Token);

            renouvellement.Retenir = false;
            yield return Attendre(() => shell.Token == "jeton-6", 5f);
            yield return Laisser(0.3f);
            CollectionAssert.AreEqual(new[] { "r-jeton-1", "r-jeton-5" }, renouvellement.Envois);
            Assert.AreEqual(cause == "401" ? 1 : 0, shell.RemonteesDeReprise);
        }

        [UnityTest]
        public IEnumerator CoffreFermePendantLAcquisition_NiJetonNiEcran()
        {
            Monter();
            auth.Retenir = true;
            yield return Attendre(() => auth.Signins == 1);
            shell.CoffreFerme();
            auth.Retenir = false;
            yield return Laisser(1f);
            Assert.IsNull(shell.Token);
            Assert.IsNull(shell.MountedTenantGameObject);
            Assert.IsNull(shell.EchecDeDemarrage);
            Assert.IsTrue(shell.CoffreFermeAffiche);

            shell.RouvrirLeCoffre();
            yield return Lancement();
            Assert.AreEqual("jeton-1", shell.Token, "POSITIF : la même acquisition, coffre ouvert, pose le jeton");
        }

        [UnityTest]
        public IEnumerator F15_Un401AccesVivant_UneRemontee_SansSequenceDeRetour([Values("refresh", "refreshRefuse", "parS2")] string cas)
        {
            Monter();
            yield return Lancement();
            if (cas == "refreshRefuse") { renouvellement.Reponse = () => Ko(401, "AUTH_REFRESH_INVALID"); auth.Signin = () => Servie("jeton-2"); }
            if (cas == "parS2") { renouvellement.Reponse = () => Ko(0); auth.Signin = () => Ko(503); }
            GameObject locataire = shell.MountedTenantGameObject;
            int montages = shell.MontagesEffectues, ouvertures = jeu.Ouvertures, fermetures = jeu.Fermetures;

            maintenant = Envoi.AddSeconds(100);
            yield return Lecture();
            if (cas == "parS2")
            {
                yield return Attendre(() => paliers.Count == 1, 5f);
                auth.Signin = () => Servie("jeton-2");
                permis = 1;
            }
            yield return Attendre(() => shell.Token == "jeton-2", 5f);
            yield return Laisser(0.5f);
            Assert.AreEqual(1, renouvellement.Envois.Count);
            Assert.AreEqual(ouvertures, jeu.Ouvertures, "aucun session/open");
            Assert.AreEqual(fermetures, jeu.Fermetures, "aucun session/close");
            AssertUneRemontee(locataire, montages);
        }

        [UnityTest]
        public IEnumerator Armement_SansSessionPosee_LaPaireSeuleNEnvoieRien([Values(false, true)] bool posee)
        {
            Monter();
            yield return Lancement();
            // L'état d'une session d'éditeur : un jeton à l'écran, une paire qui traîne, rien de posé.
            if (!posee) shell.SessionRenouvelablePourTest.JeterTout();
            int signins = auth.Signins;
            yield return Lecture();
            yield return Laisser(0.3f);
            Assert.AreEqual("jeton-1", horlogeLegere.Jetons.Single(), "le 401 porte sur le jeton courant");
            Assert.AreEqual(posee ? 1 : 0, renouvellement.Envois.Count);
            Assert.AreEqual(signins, auth.Signins);
            Assert.AreEqual(posee ? "jeton-2" : "jeton-1", shell.Token);
        }

        [UnityTest]
        public IEnumerator ApresUnRefus_Un401NEnvoieRien()
        {
            Monter();
            yield return Lancement();
            int signins = auth.Signins;
            renouvellement.Reponse = () => Ko(401, "AUTH_REFRESH_INVALID");
            auth.Signin = () => Ko(401, "AUTH_INVALID_CREDENTIALS");
            maintenant = Envoi.AddSeconds(780);
            yield return Controle();
            Assert.AreEqual(IssueDeReprise.Etat.Refuse, shell.DerniereIssueDuRenouvellement);
            Assert.AreEqual(signins + 1, auth.Signins, "POSITIF : la reprise a bien essayé une fois");

            yield return Lecture();
            yield return Laisser(0.3f);
            Assert.AreEqual(signins + 1, auth.Signins);
            Assert.AreEqual(1, renouvellement.Envois.Count);
            CollectionAssert.IsEmpty(paliers);
            Assert.AreEqual(0, shell.RemonteesDeReprise);
        }

        [UnityTest]
        public IEnumerator UnCompteNeuf_NeSubstituePasLAncienJeton([Values(true, false)] bool neuf)
        {
            Monter();
            if (neuf) { shell.StockageDuComptePourTest = new Stockage(); auth.Signup = () => Servie("jeton-1"); }
            shell.SessionRenouvelablePourTest.Poser("jeton-0", "r0", "s0", 900, Envoi);
            yield return Lancement();
            Assert.AreEqual(neuf ? 1 : 0, auth.Signups);
            Assert.AreEqual(neuf ? "jeton-0" : "jeton-1", shell.SessionRenouvelablePourTest.Substituer("jeton-0"));
        }

        // ── C3-1c1 — F8 sans écran : S2 ──────────────────────────────────────────────────────────────────────────────────────────
        [UnityTest]
        public IEnumerator F8_Paliers_RienNeLesAccelere_UneRemonteeSeulementApresLEcheance([Values(false, true)] bool apresLEcheance)
        {
            Monter();
            yield return EntrerEnS2();
            int signins = auth.Signins;
            yield return Controle();
            yield return Lecture();
            yield return Laisser(0.3f);
            Assert.AreEqual(signins, auth.Signins, "ni la minuterie ni un 401 n'accélèrent le barème");
            for (int i = 0; i < 5; i++) yield return Palier();
            CollectionAssert.AreEqual(new[] { 5f, 10f, 20f, 40f, 60f, 60f }, paliers, "les essais continuent, à 60 s sans fin");

            GameObject locataire = shell.MountedTenantGameObject;
            int montages = shell.MontagesEffectues, ouvertures = jeu.Ouvertures, fermetures = jeu.Fermetures;
            maintenant = Envoi.AddSeconds(apresLEcheance ? 901 : 890);   // l'échéance servie est à 900
            auth.Signin = () => Servie("jeton-3");
            permis = 1;
            yield return Attendre(() => shell.Token == "jeton-3", 5f);
            yield return Laisser(0.5f);
            Assert.AreEqual(6, paliers.Count, "après le succès, plus d'attente");
            Assert.AreEqual(ouvertures, jeu.Ouvertures, "aucun session/open");
            Assert.AreEqual(fermetures, jeu.Fermetures, "aucun session/close");
            if (apresLEcheance) AssertUneRemontee(locataire, montages);
            else
            {
                Assert.AreEqual(0, shell.RemonteesDeReprise);
                Assert.AreSame(locataire, shell.MountedTenantGameObject);
                Assert.AreEqual(montages, shell.MontagesEffectues);
            }
        }

        [UnityTest]
        public IEnumerator F8_EnArrierePlan_AucunEssai()
        {
            Monter();
            yield return EntrerEnS2();
            int signins = auth.Signins;
            shellGo.SendMessage("OnApplicationPause", true);
            permis = 1;
            yield return Laisser(0.5f);
            Assert.AreEqual(signins, auth.Signins);
            shellGo.SendMessage("OnApplicationPause", false);
            yield return Attendre(() => auth.Signins == signins + 1, 5f);   // POSITIF : l'attente écoulée, l'essai part au premier plan
        }

        [UnityTest]
        public IEnumerator F8_Relancer_EssaieToutDeSuite_EtRepartDuPremierPalier()
        {
            Monter();
            yield return EntrerEnS2();
            yield return Palier();
            yield return Palier();
            int signins = auth.Signins;
            shell.RelancerLaReprise();
            yield return Attendre(() => auth.Signins == signins + 1 && paliers.Count == 4, 5f);
            CollectionAssert.AreEqual(new[] { 5f, 10f, 20f, 5f }, paliers);
        }

        // ── C3-1c1 — la boucle (D-3, D-4) ────────────────────────────────────────────────────────────────────────────────────────
        [UnityTest]
        public IEnumerator D3_ApresRouvrirLeCoffre_UneSeuleBoucle()
        {
            Monter();
            yield return Lancement();
            Assert.AreEqual(1, shell.BouclesDeRenouvellement, "POSITIF : avec un transport de test, la boucle part");
            shell.CoffreFerme();
            shell.RouvrirLeCoffre();
            yield return Lancement();
            Assert.AreEqual(1, shell.BouclesDeRenouvellement);
        }

        [UnityTest]
        public IEnumerator D4_EnBatchmodeSansTransportDeTest_LaBoucleNePartPas()
        {
            if (!Application.isBatchMode) Assert.Ignore("éditeur interactif : la boucle part toujours");
            Monter();
            shell.TransportDeRenouvellementPourTest = null;
            yield return Lancement();
            Assert.AreEqual(0, shell.BouclesDeRenouvellement);
        }

        // ── C3-1c2 — les trous de la revue de c1 ─────────────────────────────────────────────────────────────────────────────────
        [UnityTest]
        public IEnumerator I1_SeulUn401DeLHorlogeReprend([Values(404, 403, 500, -1)] int code)
        {
            Monter();
            yield return Lancement();
            int signins = auth.Signins, montages = shell.MontagesEffectues;
            horlogeLegere.Code = code;
            yield return Lecture();
            yield return Laisser(0.3f);
            Assert.AreEqual(0, renouvellement.Envois.Count);
            Assert.AreEqual(signins, auth.Signins);
            Assert.AreEqual(0, shell.RemonteesDeReprise);
            Assert.AreEqual(montages, shell.MontagesEffectues);

            horlogeLegere.Code = 401;
            yield return Lecture();
            yield return Attendre(() => renouvellement.Envois.Count == 1, 5f);   // POSITIF : le même chemin, en 401
        }

        [UnityTest]
        public IEnumerator I2_Un401PuisUnRefus_NeRemontePas([Values(401L, 403L)] long http)
        {
            Monter();
            yield return Lancement();
            int signins = auth.Signins, montages = shell.MontagesEffectues;
            renouvellement.Reponse = () => Ko(401, "AUTH_REFRESH_INVALID");
            auth.Signin = () => Ko(http, http == 401 ? "AUTH_INVALID_CREDENTIALS" : "ACCOUNT_BANNED");
            yield return Lecture();
            yield return Laisser(0.5f);
            Assert.AreEqual(signins + 1, auth.Signins, "POSITIF : la reprise a bien essayé");
            Assert.AreEqual(http == 401 ? IssueDeReprise.Etat.Refuse : IssueDeReprise.Etat.Sanctionne, shell.DerniereIssueDuRenouvellement);
            Assert.AreEqual(0, shell.RemonteesDeReprise);
            Assert.AreEqual(montages, shell.MontagesEffectues);
        }

        [UnityTest]
        public IEnumerator D1_SansRefreshServi_LaPaireStockeeArmeLaReprise()
        {
            Monter();
            auth.Signin = () => { var r = Servie("jeton-1"); r.Refresh = null; return r; };
            yield return Lancement();
            auth.Signin = () => Servie("jeton-3");
            int signins = auth.Signins, montages = shell.MontagesEffectues;
            GameObject locataire = shell.MountedTenantGameObject;
            yield return Lecture();
            yield return Attendre(() => shell.Token == "jeton-3", 5f);
            yield return Laisser(0.5f);
            Assert.AreEqual(0, renouvellement.Envois.Count);
            Assert.AreEqual(signins + 1, auth.Signins);
            AssertUneRemontee(locataire, montages);
        }

        [Test]
        public void D2_UneRemonteeQuiLeve_LaisseLaRepriseSuivantePartir()
        {
            var session = new SessionRenouvelable();
            session.Poser("jeton-1", "r1", "s1", 900, Envoi);
            var transport = new Renouvellement { Reponse = () => Servie("jeton-2"), Journal = journal };
            var vol = new VolDeRenouvellement(session, () => transport, () => null, AvecPaire, () => Envoi, () => true, _ => { });
            int succes = 0;
            var reprise = new RepriseDeSession(session, vol, Derouler, () => false, () => Envoi, _ => null,
                _ => { if (++succes == 1) throw new InvalidOperationException("remontée"); });
            Assert.Throws<InvalidOperationException>(() => reprise.Declencher(true), "POSITIF : la remontée lève");
            reprise.Declencher(true);
            Assert.AreEqual(2, succes);
            Assert.AreEqual(2, transport.Envois.Count);
        }

        [UnityTest]
        public IEnumerator D7_SousLeCoffre_RienNeSeRemonte([Values("onglet", "district")] string depuis)
        {
            Monter();
            yield return Lancement();
            if (depuis == "onglet") shell.ActivateTab(AppShell.Tab.Org);
            else shell.EnterDistrict(3);
            int montages = shell.MontagesEffectues;
            shell.RemonterLEcranCourant();
            Assert.Greater(shell.MontagesEffectues, montages, "POSITIF : coffre ouvert, la racine se remonte");

            shell.CoffreFerme();
            montages = shell.MontagesEffectues;
            shell.RemonterLEcranCourant();
            Assert.AreEqual(montages, shell.MontagesEffectues);
            Assert.IsNull(shell.MountedTenantGameObject);
        }

        // ── C3-1c2 — le retour au premier plan : dû, puis soldé après la reprise ─────────────────────────────────────────────────
        private void Pause(bool enPause) => shellGo.SendMessage("OnApplicationPause", enPause);

        private void Revenir() => shell.StartCoroutine(shell.AuRetourAuPremierPlan());

        [UnityTest]
        public IEnumerator F7_DeuxRetoursEtLaMinuterie_UnRefreshAvantLOuverture_UneSeuleSequence()
        {
            Monter();
            yield return Lancement();
            renouvellement.Retenir = true;
            maintenant = Envoi.AddSeconds(1000);   // accès échu
            GameObject locataire = shell.MountedTenantGameObject;
            int montages = shell.MontagesEffectues, ouvertures = jeu.Ouvertures;
            journal.Clear();
            Revenir();
            Revenir();
            shell.StartCoroutine(Suivre(() => { }));
            yield return Laisser(0.2f);
            CollectionAssert.AreEqual(new[] { "refresh" }, journal, "rien avant la reprise");

            renouvellement.Retenir = false;
            yield return Attendre(() => jeu.Ouvertures == ouvertures + 1, 5f);
            yield return Laisser(0.5f);
            CollectionAssert.AreEqual(new[] { "refresh", "open jeton-2" }, journal, "une séquence, avec le jeton NEUF");
            AssertUneRemontee(locataire, montages);

            yield return shell.AuRetourAuPremierPlan();
            Assert.AreEqual(ouvertures + 2, jeu.Ouvertures, "une 3ᵉ invocation agit encore (le drapeau est relâché)");

            int apres = jeu.Ouvertures;
            renouvellement.Reponse = () => Servie("jeton-3");
            maintenant = maintenant.AddSeconds(780);
            yield return Controle();
            yield return Laisser(0.3f);
            Assert.AreEqual("jeton-3", shell.Token, "anti-vacuité : le renouvellement proactif a eu lieu");
            Assert.AreEqual(apres, jeu.Ouvertures, "dette éteinte : 0 séquence");
        }

        [UnityTest]
        public IEnumerator F14_AbsenceLongue_UneSequenceApresLaReprise([Values(false, true)] bool joursDifferents)
        {
            Monter();
            if (!joursDifferents) jeu.SansJours = true;   // lu au lancement : le retour ne relira pas le jour, repli d'absence
            yield return Lancement();
            if (joursDifferents) jeu.Ecart = true;        // après le lancement, qui sinon jouerait close/open lui-même
            Pause(true);
            maintenant = maintenant.AddHours(5);
            GameObject locataire = shell.MountedTenantGameObject;
            int montages = shell.MontagesEffectues;
            journal.Clear();
            Pause(false);
            yield return Attendre(() => shell.MontagesEffectues > montages, 5f);
            yield return Laisser(0.5f);
            // Jour servi : `AuRetour` le relit par un `open` avant de fermer.
            var attendu = joursDifferents ? new[] { "refresh", "open jeton-2", "close jeton-2", "open jeton-2" }
                                          : new[] { "refresh", "close jeton-2", "open jeton-2" };
            CollectionAssert.AreEqual(attendu, journal);
            Assert.IsNull(sortie.Lire(), "horodatage consommé");
            Assert.AreEqual(0, shell.RemonteesDeReprise, "la session neuve remonte : pas de remontée explicite en plus");
            AssertUnMontage(locataire, montages);
        }

        [UnityTest]
        public IEnumerator F14_PremiereRepriseEnEchecOuEnVol_LAbsenceSurvit([Values("S1", "S2")] string quand)
        {
            Monter();
            jeu.SansJours = true;
            yield return Lancement();
            journal.Clear();
            Pause(true);
            DateTime parti = maintenant;
            maintenant = maintenant.AddHours(5);
            if (quand == "S1") renouvellement.Retenir = true;
            else { renouvellement.Reponse = () => Ko(0); auth.Signin = () => Ko(503); }
            GameObject locataire = shell.MountedTenantGameObject;
            int montages = shell.MontagesEffectues, ouvertures = jeu.Ouvertures, fermetures = jeu.Fermetures;
            Pause(false);
            if (quand == "S2") yield return Attendre(() => paliers.Count == 1, 5f);
            Assert.AreEqual(1, renouvellement.Envois.Count);
            Assert.AreEqual(parti, sortie.Lire(), "non consommé tant que la session n'est pas reprise");
            Assert.AreEqual(ouvertures, jeu.Ouvertures);
            Assert.AreEqual(fermetures, jeu.Fermetures);

            maintenant = maintenant.AddMinutes(1);
            Pause(true);
            Assert.AreEqual(parti, sortie.Lire(), "une 2ᵉ pause n'écrase pas une absence encore due");
            yield return shell.SurLectureDuJourServi(7, 6);
            Assert.AreEqual(fermetures, jeu.Fermetures, "un retour dû passe devant le jour servi");

            int signins = auth.Signins;
            Pause(false);
            if (quand == "S1") renouvellement.Retenir = false;
            else
            {
                yield return Attendre(() => auth.Signins == signins + 1 && paliers.Count == 2, 5f);
                auth.Signin = () => Servie("jeton-3");
                permis = 1;
            }
            yield return Attendre(() => shell.MontagesEffectues > montages, 5f);
            yield return Laisser(0.5f);
            Assert.AreEqual(fermetures + 1, jeu.Fermetures);
            Assert.AreEqual(ouvertures + 1, jeu.Ouvertures);
            CollectionAssert.AreEqual(quand == "S1" ? new[] { "refresh", "close jeton-2", "open jeton-2" }
                : new[] { "refresh", "signin", "signin", "signin", "close jeton-3", "open jeton-3" }, journal);
            Assert.IsNull(sortie.Lire());
            Assert.AreEqual(0, shell.RemonteesDeReprise);
            AssertUnMontage(locataire, montages);

            Pause(true);
            Assert.AreEqual(maintenant, sortie.Lire(), "POSITIF : absence consommée, la pause écrit");
        }

        [UnityTest]
        public IEnumerator SequenceSansSessionNeuve_UneRemonteeSeulementSiElleEtaitDue([Values("echu", "vivant", "openEnEchec")] string cas)
        {
            Monter();
            yield return Lancement();
            maintenant = Envoi.AddSeconds(cas == "vivant" ? 790 : 1000);   // le seuil est à 780, l'échéance à 900
            jeu.EnEchec = cas == "openEnEchec";
            GameObject locataire = shell.MountedTenantGameObject;
            int montages = shell.MontagesEffectues, ouvertures = jeu.Ouvertures, fermetures = jeu.Fermetures;
            yield return shell.AuRetourAuPremierPlan();
            yield return Attendre(() => jeu.Ouvertures == ouvertures + 1, 5f);
            yield return Laisser(0.5f);
            Assert.AreEqual(1, renouvellement.Envois.Count);
            Assert.AreEqual(fermetures, jeu.Fermetures);
            if (cas == "vivant")
            {
                Assert.AreEqual(0, shell.RemonteesDeReprise);
                Assert.AreSame(locataire, shell.MountedTenantGameObject);
                Assert.AreEqual(montages, shell.MontagesEffectues);
            }
            else AssertUneRemontee(locataire, montages);

            jeu.EnEchec = false;
            renouvellement.Reponse = () => Servie("jeton-3");
            maintenant = maintenant.AddSeconds(780);
            yield return Controle();
            yield return Laisser(0.3f);
            Assert.AreEqual("jeton-3", shell.Token);
            Assert.AreEqual(ouvertures + 1, jeu.Ouvertures, "dette éteinte, même quand `open` a échoué");
        }

        [UnityTest]
        public IEnumerator RetourPendantUnS1DeLaMinuterie_UnEnvoi_UneSequence()
        {
            Monter();
            yield return Lancement();
            renouvellement.Retenir = true;
            maintenant = Envoi.AddSeconds(780);
            int signins = auth.Signins, ouvertures = jeu.Ouvertures;
            shell.StartCoroutine(Suivre(() => { }));
            Revenir();
            yield return Laisser(0.2f);
            Assert.AreEqual(ouvertures, jeu.Ouvertures, "pas de séquence pendant la reprise");

            renouvellement.Retenir = false;
            yield return Attendre(() => jeu.Ouvertures == ouvertures + 1, 5f);
            yield return Laisser(0.3f);
            Assert.AreEqual(1, renouvellement.Envois.Count);
            Assert.AreEqual(signins, auth.Signins);
            Assert.AreEqual(ouvertures + 1, jeu.Ouvertures);
            Assert.AreEqual(0, shell.RemonteesDeReprise);
        }

        [UnityTest]
        public IEnumerator RetourPendantLeJourServi_SeSoldeAuRelachement([Values(false, true)] bool accesEchu)
        {
            Monter();
            yield return Lancement();
            maintenant = Envoi.AddSeconds(accesEchu ? 1000 : 100);
            GameObject locataire = shell.MountedTenantGameObject;
            int montages = shell.MontagesEffectues, ouvertures = jeu.Ouvertures, fermetures = jeu.Fermetures;
            jeu.RetenirLaProchaine = true;
            shell.StartCoroutine(shell.SurLectureDuJourServi(7, 6));
            yield return Attendre(() => jeu.Ouvertures == ouvertures + 1, 5f);
            Revenir();
            if (accesEchu) yield return Controle();   // une reprise R2 aboutit pendant que le drapeau est tenu
            yield return Laisser(0.2f);
            Assert.AreEqual(ouvertures + 1, jeu.Ouvertures);
            Assert.AreEqual(montages, shell.MontagesEffectues);

            jeu.Relache = true;
            yield return Attendre(() => jeu.Ouvertures == ouvertures + 2, 5f);
            yield return Laisser(0.5f);
            Assert.AreEqual(ouvertures + 2, jeu.Ouvertures);
            Assert.AreEqual(fermetures + 1, jeu.Fermetures);
            Assert.AreEqual(accesEchu ? 1 : 0, renouvellement.Envois.Count);
            Assert.AreEqual(0, shell.RemonteesDeReprise, "la session neuve a déjà remonté : jamais deux");
            AssertUnMontage(locataire, montages);
        }

        [UnityTest]
        public IEnumerator RetourApresUnRefus_NiEnvoiNiSequence_LAbsenceReste()
        {
            Monter();
            yield return Lancement();
            renouvellement.Reponse = () => Ko(401, "AUTH_REFRESH_INVALID");
            auth.Signin = () => Ko(401, "AUTH_INVALID_CREDENTIALS");
            maintenant = Envoi.AddSeconds(100);   // le seuil est encore futur
            yield return Lecture();
            yield return Laisser(0.3f);
            Assert.AreEqual(IssueDeReprise.Etat.Refuse, shell.DerniereIssueDuRenouvellement, "POSITIF : essai automatique arrêté");
            int signins = auth.Signins, ouvertures = jeu.Ouvertures, fermetures = jeu.Fermetures;

            Pause(true);
            DateTime parti = maintenant;
            maintenant = maintenant.AddMinutes(1);
            Pause(false);
            yield return Laisser(0.5f);
            Assert.AreEqual(1, renouvellement.Envois.Count);
            Assert.AreEqual(signins, auth.Signins);
            Assert.AreEqual(ouvertures, jeu.Ouvertures);
            Assert.AreEqual(fermetures, jeu.Fermetures);
            Assert.AreEqual(parti, sortie.Lire());
        }

        [UnityTest]
        public IEnumerator D4_EnS2_DeuxSignauxDeRetour_UnSeulSigninDePlus([Values("attente", "enVol")] string etat)
        {
            Monter();
            yield return EntrerEnS2();
            yield return Palier();
            yield return Palier();
            int signins = auth.Signins;
            if (etat == "enVol")
            {
                auth.Retenir = true;
                permis = 1;
                yield return Attendre(() => auth.Signins == signins + 1, 5f);
            }
            Revenir();
            Revenir();
            if (etat == "enVol")
            {
                yield return Laisser(0.2f);
                Assert.AreEqual(signins + 1, auth.Signins);
                auth.Retenir = false;
            }
            yield return Attendre(() => paliers.Count == 4, 5f);
            yield return Laisser(0.3f);
            Assert.AreEqual(signins + 1, auth.Signins);
            CollectionAssert.AreEqual(new[] { 5f, 10f, 20f, 5f }, paliers);
        }

        [UnityTest]
        public IEnumerator DetteEnS2_PuisCoffre_NeSuitPasLaSessionNeuve()
        {
            Monter();
            yield return EntrerEnS2();
            yield return shell.AuRetourAuPremierPlan();
            yield return Laisser(0.3f);
            shell.CoffreFerme();
            auth.Signin = () => Servie("jeton-5");
            renouvellement.Reponse = () => Servie("jeton-6");
            shell.RouvrirLeCoffre();
            yield return Lancement();
            int ouvertures = jeu.Ouvertures;
            maintenant = maintenant.AddSeconds(780);
            yield return Controle();
            yield return Laisser(0.5f);
            Assert.AreEqual("jeton-6", shell.Token, "anti-vacuité : un renouvellement a bien eu lieu");
            Assert.AreEqual(ouvertures, jeu.Ouvertures);
        }

        [UnityTest]
        public IEnumerator SortieDejaConsommee_LaPauseEcrit_MemeTantQueLeRetourEstDu()
        {
            Monter();
            jeu.SansJours = true;
            yield return Lancement();
            Pause(true);
            maintenant = maintenant.AddHours(5);
            jeu.RetenirLaProchaine = true;   // l'`open` de la séquence : la dette reste due, l'heure est consommée
            int ouvertures = jeu.Ouvertures;
            Pause(false);
            yield return Attendre(() => jeu.Ouvertures == ouvertures + 1, 5f);
            Assert.IsNull(sortie.Lire());

            maintenant = maintenant.AddMinutes(1);
            Pause(true);
            Assert.AreEqual(maintenant, sortie.Lire());
            jeu.Relache = true;
        }

        [UnityTest]
        public IEnumerator LeLancement_EteintLaDette()
        {
            Monter();
            yield return Lancement();
            renouvellement.Reponse = () => Ko(401, "AUTH_REFRESH_INVALID");
            auth.Signin = () => Ko(401, "AUTH_INVALID_CREDENTIALS");
            yield return Lecture();
            yield return Laisser(0.3f);
            Assert.AreEqual(IssueDeReprise.Etat.Refuse, shell.DerniereIssueDuRenouvellement, "POSITIF : la dette ne peut pas se solder");
            yield return shell.AuRetourAuPremierPlan();

            auth.Signin = () => Servie("jeton-5");
            renouvellement.Reponse = () => Servie("jeton-6");
            shell.StartCoroutine("AcquireSessionThenActivateHome");   // le lancement rejoué SANS coffre, qui éteindrait la dette avant lui
            yield return Attendre(() => shell.Token == "jeton-5", 5f);
            yield return Laisser(1f);
            int ouvertures = jeu.Ouvertures;
            maintenant = maintenant.AddSeconds(780);
            yield return Controle();
            yield return Laisser(0.5f);
            Assert.AreEqual("jeton-6", shell.Token, "anti-vacuité : un renouvellement a bien eu lieu");
            Assert.AreEqual(ouvertures, jeu.Ouvertures);
        }

        [UnityTest]
        public IEnumerator CoffreFermePendantLOuvertureDUneSequence_LaReponseEstJetee([Values(false, true)] bool rouvert)
        {
            Monter();
            yield return Lancement();
            maintenant = Envoi.AddSeconds(100);
            jeu.Ecart = true;
            jeu.RetenirLaProchaine = true;
            int ouvertures = jeu.Ouvertures, rouvertes = shell.SessionsRouvertesAuRetour;
            Revenir();
            Assert.AreEqual(ouvertures + 1, jeu.Ouvertures, "POSITIF : l'`open` de la séquence est parti");

            shell.CoffreFerme();
            if (rouvert)
            {
                auth.Signin = () => Servie("jeton-5");
                shell.RouvrirLeCoffre();
                yield return Lancement();
                yield return shell.AuRetourAuPremierPlan();   // dû, derrière la séquence encore en vol
            }
            int avant = jeu.Ouvertures, montages = shell.MontagesEffectues;
            jeu.Relache = true;
            yield return Laisser(1f);
            Assert.AreEqual(rouvertes, shell.SessionsRouvertesAuRetour);
            Assert.AreEqual(montages, shell.MontagesEffectues);
            if (rouvert)
                Assert.AreEqual(avant + 2, jeu.Ouvertures, "la fin de l'ancienne séquence, puis celle de la session rouverte");
            else
            {
                Assert.IsNull(shell.Token);
                Assert.IsNull(shell.MountedTenantGameObject);
            }
        }

        // ── Revue de C3-1c2 — ce qui ne doit pas perdre un retour ────────────────────────────────────────────────────────────────
        private IEnumerator SuivreLeRetour(Action fin)
        {
            yield return shell.AuRetourAuPremierPlan();
            fin();
        }

        [UnityTest]
        public IEnumerator UnSecondRetourPendantLaSequence_ResteDu([Values("repli", "servi")] string regime, [Values(false, true)] bool reponsePerdue)
        {
            Monter();
            jeu.SansJours = regime == "repli";
            yield return Lancement();
            if (regime == "repli") sortie.Ecrire(Envoi.AddHours(-2));
            maintenant = Envoi.AddSeconds(100);
            jeu.EnEchec = reponsePerdue;
            jeu.RetenirLaProchaine = true;
            int ouvertures = jeu.Ouvertures, fermetures = jeu.Fermetures;
            Revenir();
            yield return Attendre(() => jeu.Ouvertures == ouvertures + 1, 5f);
            jeu.EnEchec = false;
            Pause(true);
            Assert.AreEqual(maintenant, sortie.Lire(), "POSITIF : la seconde absence est notée");
            maintenant = maintenant.AddHours(5);
            Pause(false);
            Assert.AreEqual(ouvertures + 1, jeu.Ouvertures, "le premier retour tient le drapeau");

            jeu.Relache = true;
            yield return Attendre(() => jeu.Ouvertures == ouvertures + 2, 5f);
            yield return Laisser(0.5f);
            Assert.AreEqual(ouvertures + 2, jeu.Ouvertures);
            Assert.AreEqual(fermetures + (regime == "repli" ? 2 : 0), jeu.Fermetures);
            Assert.IsNull(sortie.Lire());
        }

        [UnityTest]
        public IEnumerator SequenceFinieEnFond_LeRetourSuivantEstJoue()
        {
            Monter();
            jeu.SansJours = true;
            yield return Lancement();
            sortie.Ecrire(Envoi.AddHours(-2));
            maintenant = Envoi.AddSeconds(100);
            jeu.RetenirLaProchaine = true;
            int fermetures = jeu.Fermetures;
            Revenir();
            yield return Attendre(() => jeu.Fermetures == fermetures + 1, 5f);
            Pause(true);
            DateTime parti = maintenant;
            jeu.Relache = true;
            yield return Laisser(1f);
            Assert.AreEqual(parti, sortie.Lire(), "rien ne se rejoue en fond");
            Assert.AreEqual(fermetures + 1, jeu.Fermetures);

            maintenant = maintenant.AddHours(5);
            Pause(false);
            yield return Attendre(() => jeu.Fermetures == fermetures + 2, 5f);
            yield return Laisser(0.5f);
            Assert.AreEqual(fermetures + 2, jeu.Fermetures);
            Assert.IsNull(sortie.Lire());
        }

        [UnityTest]
        public IEnumerator DeuxSignauxSansPause_UneSeuleSequence()
        {
            Monter();
            yield return Lancement();
            maintenant = Envoi.AddSeconds(100);
            jeu.RetenirLaProchaine = true;
            int ouvertures = jeu.Ouvertures;
            Revenir();
            yield return Attendre(() => jeu.Ouvertures == ouvertures + 1, 5f);   // POSITIF : la séquence est en vol
            Revenir();
            jeu.Relache = true;
            yield return Laisser(1f);
            Assert.AreEqual(ouvertures + 1, jeu.Ouvertures);

            renouvellement.Reponse = () => Servie("jeton-3");
            maintenant = maintenant.AddSeconds(780);
            yield return Controle();
            yield return Laisser(0.3f);
            Assert.AreEqual("jeton-3", shell.Token);
            Assert.AreEqual(ouvertures + 1, jeu.Ouvertures);
        }

        [UnityTest]
        public IEnumerator RepriseAboutieEnArrierePlan_NeConsommeRien()
        {
            Monter();
            jeu.SansJours = true;
            yield return Lancement();
            journal.Clear();
            Pause(true);
            DateTime parti = maintenant;
            maintenant = maintenant.AddHours(5);
            renouvellement.Retenir = true;
            Pause(false);
            maintenant = maintenant.AddMinutes(1);
            Pause(true);
            renouvellement.Retenir = false;
            yield return Attendre(() => shell.Token == "jeton-2", 5f);   // POSITIF : la reprise a abouti, en fond
            yield return Laisser(0.5f);
            CollectionAssert.AreEqual(new[] { "refresh" }, journal);
            Assert.AreEqual(parti, sortie.Lire());

            maintenant = maintenant.AddHours(5);
            Pause(false);
            yield return Attendre(() => sortie.Lire() == null, 5f);
            yield return Laisser(0.5f);
            CollectionAssert.AreEqual(new[] { "refresh", "refresh", "close jeton-2", "open jeton-2" }, journal);
        }

        [UnityTest]
        public IEnumerator RetourPendantUnS1DUn401_AttendLeJetonNeuf()
        {
            Monter();
            yield return Lancement();
            maintenant = Envoi.AddSeconds(100);   // accès vivant : le seuil ne garde rien ici
            renouvellement.Retenir = true;
            GameObject locataire = shell.MountedTenantGameObject;
            int montages = shell.MontagesEffectues, ouvertures = jeu.Ouvertures;
            journal.Clear();
            shell.StartCoroutine(SuivreLaLecture(() => { }));
            yield return Attendre(() => renouvellement.Envois.Count == 1, 5f);
            Revenir();
            yield return Laisser(0.2f);
            Assert.AreEqual(ouvertures, jeu.Ouvertures, "aucun `open` avec le jeton refusé");

            renouvellement.Retenir = false;
            yield return Attendre(() => jeu.Ouvertures == ouvertures + 1, 5f);
            yield return Laisser(0.5f);
            CollectionAssert.AreEqual(new[] { "refresh", "open jeton-2" }, journal);
            AssertUneRemontee(locataire, montages);
        }

        [UnityTest]
        public IEnumerator Un401ReprisPendantLaSequence_RemonteApresElle()
        {
            Monter();
            yield return Lancement();
            maintenant = Envoi.AddSeconds(100);
            jeu.RetenirLaProchaine = true;
            GameObject locataire = shell.MountedTenantGameObject;
            int montages = shell.MontagesEffectues;
            Revenir();
            yield return Lecture();
            yield return Laisser(0.3f);
            Assert.AreEqual("jeton-2", shell.Token, "POSITIF : la reprise a abouti pendant la séquence");
            Assert.AreEqual(montages, shell.MontagesEffectues);

            jeu.Relache = true;
            yield return Attendre(() => shell.MontagesEffectues > montages, 5f);
            yield return Laisser(0.5f);
            AssertUneRemontee(locataire, montages);
        }

        [UnityTest]
        public IEnumerator UneRemonteeDue_NeTraversePasLeCoffre()
        {
            Monter();
            yield return Lancement();
            maintenant = Envoi.AddSeconds(100);
            jeu.RetenirLaProchaine = true;
            Revenir();
            yield return Lecture();
            yield return Laisser(0.3f);
            Assert.AreEqual("jeton-2", shell.Token, "POSITIF : une remontée est due");

            shell.CoffreFerme();
            auth.Signin = () => Servie("jeton-5");
            shell.RouvrirLeCoffre();
            yield return Lancement();
            jeu.Relache = true;
            yield return Laisser(0.5f);
            int montages = shell.MontagesEffectues, ouvertures = jeu.Ouvertures;
            yield return shell.AuRetourAuPremierPlan();
            yield return Laisser(0.5f);
            Assert.AreEqual(ouvertures + 1, jeu.Ouvertures, "POSITIF : le retour de la session neuve se joue");
            Assert.AreEqual(montages, shell.MontagesEffectues);
            Assert.AreEqual(0, shell.RemonteesDeReprise);
        }

        [UnityTest]
        public IEnumerator CoffreRouvertPendantLeJourServi_LaReponseEstJetee()
        {
            Monter();
            yield return Lancement();
            jeu.RetenirLaProchaine = true;
            int ouvertures = jeu.Ouvertures;
            shell.StartCoroutine(shell.SurLectureDuJourServi(7, 6));
            yield return Attendre(() => jeu.Ouvertures == ouvertures + 1, 5f);
            shell.CoffreFerme();
            auth.Signin = () => Servie("jeton-5");
            shell.RouvrirLeCoffre();
            yield return Lancement();
            int montages = shell.MontagesEffectues, rouvertes = shell.SessionsRouvertesAuRetour;
            jeu.Relache = true;
            yield return Laisser(1f);
            Assert.AreEqual(rouvertes, shell.SessionsRouvertesAuRetour);
            Assert.AreEqual(montages, shell.MontagesEffectues);

            yield return shell.SurLectureDuJourServi(7, 6);
            Assert.AreEqual(rouvertes + 1, shell.SessionsRouvertesAuRetour, "POSITIF : la session neuve reçoit les siennes");
        }

        [UnityTest]
        public IEnumerator LeRetour_NeRendLaMainQuUneFoisLaSequenceFinie()
        {
            Monter();
            yield return Lancement();
            maintenant = Envoi.AddSeconds(100);
            jeu.RetenirLaProchaine = true;
            bool fini = false;
            shell.StartCoroutine(SuivreLeRetour(() => fini = true));
            yield return Laisser(0.2f);
            Assert.IsFalse(fini);
            jeu.Relache = true;
            yield return Attendre(() => fini, 5f);
        }

        // ── C3-1d — l'écran d'échec en cours de partie : il est posé, rien ne le quitte ni ne le recouvre, il part au succès ──────────
        private bool BarreActive()
        {
            CanvasGroup g = shell.TabBarRoot.GetComponent<CanvasGroup>();
            return g == null || (g.interactable && g.blocksRaycasts);
        }

        private int Ecrans() => shell.ContentSlot.GetComponentsInChildren<EcranEchecDeDemarrage>(true).Length;

        private void AssertEcran(bool bouton = true)
        {
            Assert.IsTrue(shell.EchecDeDemarrage != null, "l'écran d'échec");
            Assert.AreEqual(1, Ecrans(), "un seul");
            Assert.AreSame(shell.ContentSlot.GetChild(shell.ContentSlot.childCount - 1), shell.EchecDeDemarrage.transform, "au premier rang");
            CanvasGroup g = shell.TabBarRoot.GetComponent<CanvasGroup>();
            Assert.IsFalse(g.interactable);
            Assert.IsFalse(g.blocksRaycasts);
            Assert.AreEqual("racine", shell.ProchainRetour());
            Assert.AreEqual(bouton, shell.EchecDeDemarrage.BoutonReessayer != null, "« Réessayer »");
        }

        private void AssertSansEcran()
        {
            Assert.IsTrue(shell.EchecDeDemarrage == null);
            Assert.AreEqual(0, Ecrans());
            Assert.IsTrue(BarreActive(), "la barre est rendue");
        }

        private IEnumerator AttendreLEcran() => Attendre(() => shell.EchecDeDemarrage != null, 5f);
        private void Toucher() => shell.EchecDeDemarrage.BoutonReessayer.onClick.Invoke();

        /// <summary>S3 (refus) ou S4 (sanction) par un 401 d'horloge : refresh et signin refusés.</summary>
        private IEnumerator ArreterParRefus(ReponseDAuth signin = null)
        {
            renouvellement.Reponse = () => Ko(401, "AUTH_REFRESH_INVALID");
            ReponseDAuth reponse = signin ?? Ko(401, "AUTH_INVALID_CREDENTIALS");
            auth.Signin = () => reponse;
            horlogeLegere.Code = 401;
            yield return Lecture();
            yield return AttendreLEcran();
        }

        private IEnumerator UnRefusPuisUneReprise()
        {
            string avant = shell.Token;
            horlogeLegere.Code = 401;
            yield return Lecture();
            yield return Attendre(() => shell.Token != avant, 5f);
            yield return Laisser(0.2f);
        }

        private IEnumerator LectureAcceptee()
        {
            horlogeLegere.Code = 0;
            yield return Lecture();
        }

        private void ServirDesJetonsNeufs()
        {
            int n = 1;
            renouvellement.Reponse = () => Servie("jeton-" + (++n));
        }

        private IEnumerator ArreterParLeCompteur()
        {
            ServirDesJetonsNeufs();
            for (int i = 0; i < 3; i++) yield return UnRefusPuisUneReprise();
            AssertSansEcran();   // POSITIF : trois reprises réussies, aucun écran
            yield return Lecture();
            yield return AttendreLEcran();
        }

        private static ReponseDAuth Sanction() => new ReponseDAuth
        {
            Http = 403,
            Code = "ACCOUNT_SUSPENDED",
            Corps = "{\"payload\":{\"error\":{\"code\":\"ACCOUNT_SUSPENDED\",\"user_facing_i18n_key\":\"error.auth.account_suspended\"}}}",
        };

        [UnityTest]
        public IEnumerator F2b_LEcranAttendLEcheanceServie_PasLeSeuil([Values(900, 300)] int duree)
        {
            Monter(duree);
            yield return EntrerEnS2(duree == 900 ? 780 : 225);
            yield return Laisser(0.3f);
            AssertSansEcran();
            maintenant = Envoi.AddSeconds(duree - 1);
            yield return Laisser(0.3f);
            AssertSansEcran();

            int signins = auth.Signins;
            maintenant = Envoi.AddSeconds(duree);
            yield return AttendreLEcran();
            AssertEcran();
            Assert.AreEqual(signins, auth.Signins, "aucun palier ne s'est écoulé");
            CollectionAssert.AreEqual(new[] { 5f }, paliers);
        }

        [UnityTest]
        public IEnumerator F8_LEcranTientPendantLesEssais_EtSeRetireSeulAuSucces()
        {
            Monter();
            yield return EntrerEnS2();
            GameObject locataire = shell.MountedTenantGameObject;
            int montages = shell.MontagesEffectues, ouvertures = jeu.Ouvertures;
            maintenant = Envoi.AddSeconds(901);
            yield return AttendreLEcran();
            EcranEchecDeDemarrage ecran = shell.EchecDeDemarrage;
            yield return Palier();
            yield return Palier();
            Assert.AreSame(ecran, shell.EchecDeDemarrage, "les essais continuent sous le même écran");

            auth.Signin = () => Servie("jeton-3");
            auth.Retenir = true;
            int signins = auth.Signins;
            permis = 1;
            yield return Attendre(() => auth.Signins == signins + 1, 5f);
            yield return Laisser(0.3f);
            Assert.AreSame(ecran, shell.EchecDeDemarrage, "un essai en vol ne le retire pas");
            AssertEcran();

            auth.Retenir = false;
            yield return Attendre(() => shell.Token == "jeton-3", 5f);
            yield return Laisser(0.5f);
            AssertSansEcran();
            AssertUneRemontee(locataire, montages);
            Assert.AreEqual(ouvertures, jeu.Ouvertures, "aucun session/open");
        }

        [UnityTest]
        public IEnumerator F9_TroisReprisesSansLecture_Arretent_ReessayerRepartDeZero()
        {
            Monter();
            yield return Lancement();
            yield return ArreterParLeCompteur();
            AssertEcran();
            Assert.AreEqual(3, renouvellement.Envois.Count, "trois reprises au total");

            EcranEchecDeDemarrage ecran = shell.EchecDeDemarrage;
            yield return Lecture();                       // un 4ᵉ 401
            maintenant = Envoi.AddSeconds(800);           // au-delà du seuil
            yield return Controle();
            yield return LectureAcceptee();               // une lecture réussie ne lève pas l'arrêt
            yield return Laisser(0.3f);
            Assert.AreEqual(3, renouvellement.Envois.Count);
            Assert.AreSame(ecran, shell.EchecDeDemarrage);

            int remontees = shell.RemonteesDeReprise;
            renouvellement.Retenir = true;
            Toucher();
            yield return Laisser(0.3f);
            Assert.AreEqual(4, renouvellement.Envois.Count, "un essai, tout de suite");
            Assert.AreSame(ecran, shell.EchecDeDemarrage, "l'écran reste pendant l'essai");
            renouvellement.Retenir = false;
            yield return Attendre(() => shell.EchecDeDemarrage == null, 5f);
            yield return Laisser(0.2f);
            AssertSansEcran();
            Assert.AreEqual(remontees + 1, shell.RemonteesDeReprise, "une remontée de plus");

            yield return UnRefusPuisUneReprise();
            yield return UnRefusPuisUneReprise();
            AssertSansEcran();   // compteur reparti de zéro
        }

        [UnityTest]
        public IEnumerator F9_UneLectureReussie_RemetLeCompteurAZero()
        {
            Monter();
            yield return Lancement();
            ServirDesJetonsNeufs();
            for (int tour = 0; tour < 2; tour++)
            {
                for (int i = 0; i < 3; i++) yield return UnRefusPuisUneReprise();   // deux refus comptés : un de moins que l'arrêt
                yield return LectureAcceptee();
            }
            yield return Laisser(0.2f);
            AssertSansEcran();
            Assert.AreEqual(6, renouvellement.Envois.Count);
        }

        [UnityTest]
        public IEnumerator F9_Un401PendantLEpisode_EtLesEchecsReseau_NeComptentPas()
        {
            Monter();
            yield return Lancement();
            ServirDesJetonsNeufs();
            yield return UnRefusPuisUneReprise();
            renouvellement.Retenir = true;
            yield return Lecture();                       // compté : 1
            yield return Lecture();
            yield return Lecture();
            yield return Lecture();
            Assert.AreEqual(2, renouvellement.Envois.Count, "un seul épisode");
            renouvellement.Retenir = false;
            yield return Attendre(() => shell.Token == "jeton-3", 5f);
            yield return Laisser(0.2f);
            AssertSansEcran();

            Func<ReponseDAuth> neuf = renouvellement.Reponse;
            renouvellement.Reponse = () => Ko(0);
            auth.Signin = () => Ko(503);
            yield return Lecture();                       // compté : 2, puis S2
            yield return Palier();
            yield return Palier();
            yield return Palier();
            AssertSansEcran();
            auth.Signin = () => Servie("jeton-9");
            permis = 1;
            yield return Attendre(() => shell.Token == "jeton-9", 5f);
            yield return Laisser(0.2f);
            AssertSansEcran();
            renouvellement.Reponse = neuf;
            yield return Lecture();                       // compté : 3
            yield return AttendreLEcran();
        }

        [UnityTest]
        public IEnumerator F12_Verrous_PosesPuisRendus([Values("S2", "S3", "S4", "lancement", "lancementSanction")] string cas)
        {
            Monter();
            bool auLancement = cas.StartsWith("lancement", StringComparison.Ordinal);
            var messages = new Dictionary<string, string> { { "error.auth.account_suspended", "Compte suspendu." } };
            if (auLancement)
            {
                auth.Retenir = true;
                yield return Attendre(() => auth.Signins == 1, 5f);
            }
            else if (cas == "S2") yield return EntrerEnS2();
            else yield return Lancement();
            if (cas == "S4" || cas == "lancementSanction") MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("en", messages);

            Assert.IsTrue(shell.AnnoncerAuBandeau(true, "avant"), "POSITIF : hors écran, une annonce s'affiche");
            Assert.IsTrue(shell.TopBar.Bandeau.Visible);
            if (cas == "S2") { maintenant = Envoi.AddSeconds(901); yield return AttendreLEcran(); }
            else if (cas == "S3") yield return ArreterParRefus();
            else if (cas == "S4") yield return ArreterParRefus(Sanction());
            else
            {
                ReponseDAuth echec = cas == "lancement" ? Ko(503) : Sanction();
                auth.Signin = () => echec;
                auth.Retenir = false;
                yield return AttendreLEcran();
            }

            bool sanction = cas == "S4" || cas == "lancementSanction";
            AssertEcran(!sanction);
            if (sanction) Assert.AreEqual("Compte suspendu.", shell.EchecDeDemarrage.Phrase);
            Assert.IsFalse(shell.TopBar.Bandeau.Visible, "l'annonce d'avant est effacée");
            Assert.IsFalse(shell.AnnoncerAuBandeau(true, "pendant"), "refusée");
            Assert.IsFalse(shell.TopBar.Bandeau.Visible);
            int ouvertures = jeu.Ouvertures, fermetures = jeu.Fermetures;
            yield return shell.SurLectureDuJourServi(7, 6);
            Assert.AreEqual(ouvertures, jeu.Ouvertures, "le jour servi ne part pas sous l'écran");
            Assert.AreEqual(fermetures, jeu.Fermetures);

            auth.Signin = () => Servie("jeton-5");
            if (cas == "S2") permis = 1;
            else if (sanction)
            {
                shell.CoffreFerme();
                shell.RouvrirLeCoffre();
            }
            else Toucher();
            yield return Attendre(() => shell.Token == "jeton-5" && shell.EchecDeDemarrage == null, 5f);
            yield return Lancement();
            AssertSansEcran();
            Assert.IsTrue(shell.AnnoncerAuBandeau(true, "pendant"), "refusée sans signature : elle se redit");
        }

        [UnityTest]
        public IEnumerator F12_LeRetour_NeQuittePasLEcran([Values("onglet", "district", "surimpression")] string niveau)
        {
            Monter();
            yield return Lancement();
            if (niveau == "surimpression") Assert.AreEqual("surimpression", shell.ProchainRetour(), "l'Accueil du lancement");
            Action aller = () =>
            {
                if (niveau == "onglet") shell.ActivateTab(AppShell.Tab.Org);
                else if (niveau == "district") shell.EnterDistrict(3);
                else shell.ToucherLOnglet(AppShell.Tab.Empire);
            };
            if (niveau != "surimpression") aller();
            yield return Laisser(0.3f);
            var chevron = shell.TopBar.transform.Find("RetourDuShell").GetComponent<UnityEngine.UI.Button>();
            int montages = shell.MontagesEffectues;
            chevron.onClick.Invoke();
            Assert.Greater(shell.MontagesEffectues, montages, "POSITIF : hors écran, le chevron dépile");
            yield return Laisser(0.3f);
            aller();
            yield return Laisser(0.3f);
            Assert.AreEqual(niveau, shell.ProchainRetour());

            yield return ArreterParRefus();
            EcranEchecDeDemarrage ecran = shell.EchecDeDemarrage;
            montages = shell.MontagesEffectues;
            Assert.AreEqual("racine", shell.Depiler());
            chevron.onClick.Invoke();
            yield return Laisser(0.3f);
            Assert.AreSame(ecran, shell.EchecDeDemarrage);
            Assert.AreEqual(montages, shell.MontagesEffectues);
            Assert.IsFalse(shell.TopBar.RetourVisible);
            AssertEcran();
        }

        [UnityTest]
        public IEnumerator F13_EnS2_ReessayerEssaieToutDeSuite()
        {
            Monter();
            yield return EntrerEnS2();
            maintenant = Envoi.AddSeconds(901);
            yield return AttendreLEcran();
            int signins = auth.Signins;
            Toucher();
            yield return Attendre(() => auth.Signins == signins + 1, 5f);
            yield return Laisser(0.3f);
            Assert.AreEqual(signins + 1, auth.Signins);
            Assert.AreEqual(0, auth.Signups);
            AssertEcran();
        }

        [UnityTest]
        public IEnumerator F13_EnS3_ReessayerRejoueLeLancement_UneSeuleFois()
        {
            Monter();
            yield return Lancement();
            int aFroid = shell.MontagesEffectues;
            yield return ArreterParRefus();
            int montages = shell.MontagesEffectues, remontees = shell.RemonteesDeReprise, signins = auth.Signins;

            auth.Signin = () => Servie("jeton-5");
            auth.Retenir = true;
            UnityEngine.UI.Button bouton = shell.EchecDeDemarrage.BoutonReessayer;
            bouton.onClick.Invoke();
            bouton.onClick.Invoke();
            yield return Laisser(0.5f);
            Assert.AreEqual(signins + 1, auth.Signins, "deux touchers, un seul lancement");
            Assert.IsNull(shell.Token);
            AssertSansEcran();   // pas d'écran pendant l'acquisition

            auth.Retenir = false;
            yield return Lancement();
            Assert.AreEqual("jeton-5", shell.Token);
            Assert.AreEqual(aFroid, shell.MontagesEffectues - montages, "les montages d'un lancement à froid");
            Assert.AreEqual(remontees, shell.RemonteesDeReprise);
            AssertSansEcran();
        }

        [UnityTest]
        public IEnumerator F13_LancementRejoueQuiEchoue_MontreSonEcran_EtRepart()
        {
            Monter();
            yield return Lancement();
            yield return ArreterParRefus();
            auth.Signin = () => Ko(503);
            int signins = auth.Signins;
            Toucher();
            yield return Attendre(() => auth.Signins == signins + 1 && shell.EchecDeDemarrage != null, 5f);
            Assert.IsNull(shell.Token);
            AssertEcran();

            auth.Signin = () => Servie("jeton-5");
            Toucher();
            yield return Lancement();
            Assert.AreEqual("jeton-5", shell.Token);
            AssertSansEcran();
        }

        [UnityTest]
        public IEnumerator F14_RetourSousLeCompteur_DuPuisSoldeApresReessayer()
        {
            Monter();
            yield return Lancement();
            yield return ArreterParLeCompteur();
            int envois = renouvellement.Envois.Count, signins = auth.Signins, ouvertures = jeu.Ouvertures, fermetures = jeu.Fermetures;

            Pause(true);
            DateTime parti = maintenant;
            maintenant = maintenant.AddMinutes(1);   // le seuil est encore futur : seul l'arrêt retient la séquence
            Pause(false);
            yield return Laisser(0.5f);
            Assert.AreEqual(ouvertures, jeu.Ouvertures);
            Pause(true);
            maintenant = maintenant.AddHours(5);
            Pause(false);
            yield return Laisser(0.5f);
            Assert.AreEqual(envois, renouvellement.Envois.Count);
            Assert.AreEqual(signins, auth.Signins);
            Assert.AreEqual(ouvertures, jeu.Ouvertures);
            Assert.AreEqual(fermetures, jeu.Fermetures);
            Assert.AreEqual(parti, sortie.Lire(), "heure intacte");

            GameObject locataire = shell.MountedTenantGameObject;
            int montages = shell.MontagesEffectues;
            Toucher();
            yield return Attendre(() => jeu.Ouvertures == ouvertures + 1, 5f);
            yield return Laisser(1f);
            Assert.AreEqual(ouvertures + 1, jeu.Ouvertures, "une séquence");
            AssertUnMontage(locataire, montages);
            AssertSansEcran();
        }

        [UnityTest]
        public IEnumerator F14_RetourSousUnRefus_LeLancementConsommeLHeure()
        {
            Monter();
            yield return Lancement();
            yield return ArreterParRefus();
            Pause(true);
            maintenant = maintenant.AddHours(5);
            Pause(false);
            yield return Laisser(0.3f);
            Assert.IsNotNull(sortie.Lire());

            auth.Signin = () => Servie("jeton-5");
            Toucher();
            yield return Lancement();
            Assert.IsNull(sortie.Lire(), "consommée par le lancement");
            int ouvertures = jeu.Ouvertures;
            renouvellement.Reponse = () => Servie("jeton-2");
            maintenant = maintenant.AddSeconds(780);
            yield return Controle();
            yield return Laisser(0.5f);
            Assert.AreEqual("jeton-2", shell.Token, "POSITIF : le renouvellement suivant a eu lieu");
            Assert.AreEqual(ouvertures, jeu.Ouvertures, "aucune séquence");
        }

        [UnityTest]
        public IEnumerator Lancement_OngletTouchePendantLAcquisition_LEcranRepasseDevant_EtReessayerMonte()
        {
            Monter();
            auth.Retenir = true;
            yield return Attendre(() => auth.Signins == 1, 5f);
            shell.ActivateTab(AppShell.Tab.Org);
            auth.Signin = () => Ko(503);
            auth.Retenir = false;
            yield return AttendreLEcran();
            new GameObject("Tardif", typeof(RectTransform)).transform.SetParent(shell.ContentSlot, false);
            yield return null;
            yield return null;
            AssertEcran();

            auth.Signin = () => Servie("jeton-5");
            auth.Retenir = true;
            UnityEngine.UI.Button bouton = shell.EchecDeDemarrage.BoutonReessayer;
            bouton.onClick.Invoke();
            bouton.onClick.Invoke();
            yield return Laisser(0.3f);
            Assert.AreEqual(2, auth.Signins, "une seule acquisition");
            auth.Retenir = false;
            yield return Lancement();
            Assert.AreEqual("jeton-5", shell.Token);
            Assert.AreEqual(AppShell.Tab.Empire, shell.CurrentTab);
            AssertSansEcran();
        }

        [UnityTest]
        public IEnumerator Robustesse_EcranDetruitPuisSucces_LaBarreEstRendue()
        {
            Monter();
            yield return EntrerEnS2();
            maintenant = Envoi.AddSeconds(901);
            yield return AttendreLEcran();
            bool detruit = false;
            auth.Signin = () =>
            {
                Object.DestroyImmediate(shell.EchecDeDemarrage.gameObject);   // entre cette réponse et le succès, aucune image
                detruit = true;
                return Servie("jeton-3");
            };
            permis = 1;
            yield return Attendre(() => shell.Token == "jeton-3", 5f);
            Assert.IsTrue(detruit);
            AssertSansEcran();
        }

        [UnityTest]
        public IEnumerator Robustesse_EcranDetruitOuRecouvert_EstReposeAuPremierRang()
        {
            Monter();
            yield return Lancement();
            yield return ArreterParRefus();
            Object.DestroyImmediate(shell.EchecDeDemarrage.gameObject);
            yield return null;
            yield return null;
            AssertEcran();
            new GameObject("Tardif", typeof(RectTransform)).transform.SetParent(shell.ContentSlot, false);
            yield return null;
            yield return null;
            AssertEcran();
        }

        [UnityTest]
        public IEnumerator Robustesse_SequenceEnVol_NeRemontePasSousLEcran()
        {
            Monter();
            yield return Lancement();
            maintenant = Envoi.AddSeconds(100);
            jeu.Ecart = true;
            jeu.RetenirLaProchaine = true;
            int rouvertes = shell.SessionsRouvertesAuRetour;
            Revenir();
            yield return ArreterParRefus();
            GameObject locataire = shell.MountedTenantGameObject;
            EcranEchecDeDemarrage ecran = shell.EchecDeDemarrage;
            int montages = shell.MontagesEffectues;
            jeu.Relache = true;
            yield return Attendre(() => shell.SessionsRouvertesAuRetour == rouvertes + 1, 5f);
            yield return Laisser(1f);
            Assert.AreEqual(montages, shell.MontagesEffectues);
            Assert.AreSame(locataire, shell.MountedTenantGameObject);
            Assert.AreSame(ecran, shell.EchecDeDemarrage);
        }

        [UnityTest]
        public IEnumerator Robustesse_LeCoffreRetireLEcran_EtRienNeSeRepose()
        {
            Monter();
            yield return Lancement();
            yield return ArreterParRefus();
            shell.CoffreFerme();
            yield return Laisser(0.3f);
            Assert.IsTrue(shell.EchecDeDemarrage == null);
            Assert.AreEqual(0, Ecrans());
            Assert.IsFalse(BarreActive(), "le coffre garde la barre éteinte");

            auth.Signin = () => Servie("jeton-5");
            shell.RouvrirLeCoffre();
            yield return Lancement();
            AssertSansEcran();
        }

        // ── C3-1d, correctifs de revue ────────────────────────────────────────────────────────────────────────────────────────────
        [UnityTest]
        public IEnumerator F13_LAccueilOuvert_ApresReessayer_LeRetourNeMonteRien()
        {
            Monter();
            yield return Lancement();
            Assert.AreEqual("surimpression", shell.ProchainRetour(), "POSITIF : l'Accueil du lancement est ouvert");
            yield return ArreterParRefus();
            auth.Signin = () => Servie("jeton-5");
            auth.Retenir = true;
            Toucher();
            yield return Laisser(0.3f);
            int montages = shell.MontagesEffectues;
            Assert.AreEqual("racine", shell.ProchainRetour());
            Assert.AreEqual("racine", shell.Depiler());
            Assert.AreEqual(montages, shell.MontagesEffectues, "rien ne se monte sans jeton");

            auth.Retenir = false;
            yield return Lancement();
            Assert.AreEqual("jeton-5", shell.Token);
            Assert.AreEqual("surimpression", shell.ProchainRetour(), "l'Accueil est monté avec le jeton neuf");
        }

        [UnityTest]
        public IEnumerator F12_UnCanvasTrieSousContentSlot_PerdSonTri()
        {
            Monter();
            yield return Lancement();
            var feuille = new GameObject("Feuille", typeof(RectTransform));
            feuille.transform.SetParent(shell.ContentSlot, false);
            Canvas tri = feuille.AddComponent<Canvas>();
            tri.overrideSorting = true;
            yield return null;
            Assert.IsTrue(tri.overrideSorting, "POSITIF : hors écran, le tri reste");
            yield return ArreterParRefus();
            yield return null;
            Assert.IsFalse(tri.overrideSorting);
        }

        [UnityTest]
        public IEnumerator F2b_S1AuDelaDeLEcheance_AucunEcran()
        {
            Monter();
            yield return Lancement();
            renouvellement.Retenir = true;
            maintenant = Envoi.AddSeconds(950);
            shell.StartCoroutine(Suivre(() => { }));
            yield return Laisser(0.3f);
            Assert.AreEqual(1, renouvellement.Envois.Count, "POSITIF : le premier vol est en cours");
            AssertSansEcran();
            renouvellement.Retenir = false;
            yield return Attendre(() => shell.Token == "jeton-2", 5f);
            AssertSansEcran();
        }

        [UnityTest]
        public IEnumerator F12_SanctionArriveePendantS2_LeBoutonPart_LaPhraseServieVient()
        {
            Monter();
            yield return EntrerEnS2();
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("en", new Dictionary<string, string> { { "error.auth.account_suspended", "Compte suspendu." } });
            maintenant = Envoi.AddSeconds(901);
            yield return AttendreLEcran();
            AssertEcran();
            auth.Signin = () => Sanction();
            permis = 1;
            yield return Attendre(() => shell.DerniereIssueDuRenouvellement == IssueDeReprise.Etat.Sanctionne, 5f);
            yield return Laisser(0.2f);
            AssertEcran(false);
            Assert.AreEqual("Compte suspendu.", shell.EchecDeDemarrage.Phrase);
        }

        [UnityTest]
        public IEnumerator F13_LancementEchoue_DeuxTouchers_UneAcquisition_SansEcranEntreTemps()
        {
            Monter();
            auth.Signin = () => Ko(503);
            yield return AttendreLEcran();
            auth.Retenir = true;
            int signins = auth.Signins;
            Toucher();
            yield return Laisser(0.3f);
            if (shell.EchecDeDemarrage != null) Toucher();
            yield return Laisser(0.3f);
            Assert.AreEqual(signins + 1, auth.Signins, "une seule acquisition");
            AssertSansEcran();
            auth.Signin = () => Servie("jeton-5");
            auth.Retenir = false;
            yield return Lancement();
        }

        [UnityTest]
        public IEnumerator F13_SansPaire_ReessayerRejoueLeLancement()
        {
            Monter();
            yield return Lancement();
            shell.StockageDuComptePourTest = new Stockage();
            auth.Signup = () => Servie("jeton-5");
            yield return ArreterParRefus();
            Assert.AreEqual(IssueDeReprise.Etat.SansPaire, shell.DerniereIssueDuRenouvellement);
            Toucher();
            yield return Attendre(() => shell.Token == "jeton-5", 5f);
            yield return Lancement();
            Assert.AreEqual(1, auth.Signups);
            AssertSansEcran();
        }

        [UnityTest]
        public IEnumerator Lancement_QueueDeLAncien_NeMonteRien([Values("reessayer", "coffre")] string par)
        {
            Monter();
            jeu.RetenirLaProchaine = true;
            yield return Attendre(() => jeu.Ouvertures == 1, 5f);
            if (par == "reessayer") yield return ArreterParRefus();
            auth.Signin = () => Servie("jeton-5");
            auth.Retenir = true;
            if (par == "reessayer") Toucher();
            else
            {
                shell.CoffreFerme();
                shell.RouvrirLeCoffre();
            }
            yield return Laisser(0.3f);
            jeu.Relache = true;   // l'`open` de l'ancien lancement répond
            yield return Laisser(1f);
            Assert.IsNull(shell.Token, "POSITIF : le lancement rejoué acquiert encore");
            Assert.IsNull(shell.MountedTenantGameObject, "l'ancien lancement ne monte rien");

            auth.Retenir = false;
            yield return Lancement();
            Assert.AreEqual("jeton-5", shell.Token);
            Assert.AreEqual(AppShell.Tab.Empire, shell.CurrentTab);
            Assert.AreEqual("surimpression", shell.ProchainRetour(), "et le nouveau monte l'Accueil");
        }

        [UnityTest]
        public IEnumerator F9_ReessayerRemetLeCompteurAZero_SansLectureAcceptee()
        {
            Monter();
            yield return Lancement();
            yield return ArreterParLeCompteur();
            Toucher();
            yield return Attendre(() => shell.EchecDeDemarrage == null, 5f);
            yield return UnRefusPuisUneReprise();
            yield return UnRefusPuisUneReprise();
            AssertSansEcran();
        }

        [UnityTest]
        public IEnumerator F9_UneSessionNeuve_RepartDeZero()
        {
            Monter();
            yield return Lancement();
            ServirDesJetonsNeufs();
            for (int i = 0; i < 3; i++) yield return UnRefusPuisUneReprise();   // deux refus comptés
            auth.Signin = () => Servie("jeton-10");
            shell.CoffreFerme();
            shell.RouvrirLeCoffre();
            yield return Lancement();
            for (int i = 0; i < 3; i++) yield return UnRefusPuisUneReprise();
            AssertSansEcran();
        }

        [UnityTest]
        public IEnumerator F9_UneLectureTardive_NeConfirmeNiAncienJetonNiAncienneEpoque([Values("jeton", "epoque")] string ancien)
        {
            Monter();
            yield return Lancement();
            ServirDesJetonsNeufs();
            for (int i = 0; i < 3; i++) yield return UnRefusPuisUneReprise();   // deux refus comptés
            horlogeLegere.RetenirLaProchaine = true;
            shell.StartCoroutine(shell.UneLectureDeLHorloge());
            string parti = horlogeLegere.Jetons[horlogeLegere.Jetons.Count - 1];
            if (ancien == "jeton")
            {
                maintenant = Envoi.AddSeconds(850);
                yield return Controle();
                Assert.AreNotEqual(parti, shell.Token, "POSITIF : le jeton a tourné sous la lecture");
            }
            else
            {
                auth.Signin = () => Servie("jeton-1");
                shell.CoffreFerme();
                shell.RouvrirLeCoffre();
                yield return Lancement();
                ServirDesJetonsNeufs();
                for (int i = 0; i < 3; i++) yield return UnRefusPuisUneReprise();
                // La session neuve est revenue au MÊME jeton que la lecture retenue : seule l'époque les sépare.
                Assert.AreEqual(parti, shell.Token);
            }
            horlogeLegere.Relache = true;
            yield return Laisser(0.3f);
            horlogeLegere.Code = 401;
            yield return Lecture();
            yield return AttendreLEcran();   // le troisième refus : la lecture tardive n'a rien remis à zéro
        }

        // ── I-2 : le fil ─────────────────────────────────────────────────────────────────────────────────────────────────────────
        private HttpListener ecouteur;

        private sealed class Recue { public string Corps, Autorisation, Idempotence, Type; }

        private static int PortLibre()
        {
            var l = new TcpListener(IPAddress.Loopback, 0);
            l.Start();
            int p = ((IPEndPoint)l.LocalEndpoint).Port;
            l.Stop();
            return p;
        }

        /// <summary>Les enveloppes du back (`auth.service.ts` : `establishSession`, `rotateRefresh`), champs compris qu'on ne lit pas.</summary>
        private static void Servir(HttpListener l, Dictionary<string, Recue> recues)
        {
            l.BeginGetContext(ar =>
            {
                try
                {
                    HttpListenerContext ctx = l.EndGetContext(ar);
                    string route = ctx.Request.Url.AbsolutePath;
                    var recue = new Recue
                    {
                        Corps = new StreamReader(ctx.Request.InputStream, Encoding.UTF8).ReadToEnd(),
                        Autorisation = ctx.Request.Headers[ClientHttp.EnTeteAutorisation],
                        Idempotence = ctx.Request.Headers[ClientHttp.EnTeteIdempotence],
                        Type = ctx.Request.Headers[ClientHttp.EnTeteTypeDeContenu],
                    };
                    lock (recues) recues[route] = recue;
                    bool refresh = route == "/v1/auth/refresh";
                    string n = refresh ? "2" : "1";
                    string data = "{\"access_token\":\"acces-" + n + "\",\"token_type\":\"Bearer\",\"session_id\":\"session-" + n + "\",\"expires_in_s\":" +
                                  (refresh ? "300" : "900") + ",\"refresh_token\":\"refresh-" + n + "\",\"refresh_expires_in_s\":2592000" +
                                  (refresh ? "}" : ",\"account_kind\":\"PLAYER\",\"game_back_access_token\":null,\"game_back_session_id\":null}");
                    byte[] corps = Encoding.UTF8.GetBytes("{\"payload\":{\"data\":" + data + "}}");
                    ctx.Response.ContentType = ClientHttp.TypeJson;
                    ctx.Response.OutputStream.Write(corps, 0, corps.Length);
                    ctx.Response.Close();
                    Servir(l, recues);
                }
                catch (Exception) { }   // écouteur fermé au TearDown
            }, null);
        }

        [UnityTest]
        public IEnumerator I2_LeCorpsServiEstLu_EtLeCorpsDuRefreshEstExact()
        {
            var recues = new Dictionary<string, Recue>();
            string adresse = "http://127.0.0.1:" + PortLibre();
            ecouteur = new HttpListener();
            ecouteur.Prefixes.Add(adresse + "/");
            ecouteur.Start();
            Servir(ecouteur, recues);
            var http = new AuthDuCompteHttp { BaseUrl = adresse };

            void Lue(ReponseDAuth r, string n, int duree)
            {
                Assert.AreEqual("acces-" + n, r.Jeton);
                Assert.AreEqual("refresh-" + n, r.Refresh);
                Assert.AreEqual("session-" + n, r.SessionId);
                Assert.AreEqual(duree, r.ExpiresInS);
            }

            ReponseDAuth signin = null, inscription = null, refresh = null;
            yield return http.SeConnecter("nom", "secret", r => signin = r);
            Lue(signin, "1", 900);
            yield return http.SInscrire("nom", "secret", "cle-temoin", r => inscription = r);
            yield return http.Renouveler("ancien-refresh", "ancienne-session", r => refresh = r);
            Lue(refresh, "2", 300);

            Assert.AreEqual("cle-temoin", recues["/v1/auth/signup"].Idempotence, "POSITIF : l'écouteur voit un en-tête quand il part");
            Recue envoi = recues["/v1/auth/refresh"];
            CollectionAssert.AreEquivalent(new[] { "refresh_token", "session_id" },
                Regex.Matches(envoi.Corps, "\"(\\w+)\"\\s*:").Cast<Match>().Select(m => m.Groups[1].Value).ToArray(), envoi.Corps);
            StringAssert.Contains("\"ancien-refresh\"", envoi.Corps);
            StringAssert.Contains("\"ancienne-session\"", envoi.Corps);
            StringAssert.Contains(ClientHttp.TypeJson, envoi.Type);
            Assert.IsNull(envoi.Autorisation, "route publique : aucun jeton d'accès");
            Assert.IsNull(envoi.Idempotence, "aucune clé : elle rejouerait un 200 périmé");
        }

        // ── F10 ──────────────────────────────────────────────────────────────────────────────────────────────────────────────────
        private const string Remise = "ClientHttp.Substitution = null;";
        private const string CondCatalogue = "I18nCatalog.Charge)", CondEtatDuShell = "EtatPublieParLeShell.Vierge)";

        /// <summary>Le corps de `TestFinished` et la suite, commentaires de ligne retirés.</summary>
        private static string Crochet(string source)
        {
            int debut = source.IndexOf("public void TestFinished(", StringComparison.Ordinal);
            Assert.GreaterOrEqual(debut, 0, "MafiaCI.TestFinished introuvable");
            return Regex.Replace(source.Substring(debut), "//[^\n]*", "");
        }

        /// <summary>L'intervalle [ouvrante, fermante] du bloc qui suit la condition.</summary>
        private static (int debut, int fin) Bloc(string code, string condition)
        {
            int c = code.IndexOf(condition, StringComparison.Ordinal);
            Assert.GreaterOrEqual(c, 0, "condition introuvable : " + condition);
            int ouvrante = code.IndexOf('{', c), profondeur = 0;
            for (int i = ouvrante; i < code.Length; i++)
            {
                if (code[i] == '{') profondeur++;
                else if (code[i] == '}' && --profondeur == 0) return (ouvrante, i);
            }
            Assert.Fail("bloc non fermé : " + condition);
            return default;
        }

        /// <summary>Vrai si la remise à null est dans la branche « nœud de classe » (avant son `return;`) et hors des deux `if` conditionnés.</summary>
        private static bool RendueAChaqueSortieDeClasse(string source)
        {
            string code = Crochet(source);
            int r = code.IndexOf(Remise, StringComparison.Ordinal), retour = code.IndexOf("return;", StringComparison.Ordinal);
            if (r < 0 || r > retour) return false;
            foreach (string condition in new[] { CondCatalogue, CondEtatDuShell })
            {
                var (debut, fin) = Bloc(code, condition);
                if (r > debut && r < fin) return false;
            }
            return true;
        }

        [Test]
        public void F10_MafiaCIRendLeStatique_HorsDesDeuxIfConditionnes()
        {
            string ci = File.ReadAllText(Path.Combine(Application.dataPath, "Editor", "MafiaCI.cs"));
            Assert.IsTrue(RendueAChaqueSortieDeClasse(ci), "MafiaCI.TestFinished doit rendre ClientHttp.Substitution à CHAQUE sortie de classe");

            // CONTRÔLES POSITIFS : la même lecture, sur la source mutée.
            string sans = Crochet(ci).Replace(Remise, "");
            Assert.IsFalse(RendueAChaqueSortieDeClasse(sans), "remise retirée : vue");
            foreach (string condition in new[] { CondCatalogue, CondEtatDuShell })
                Assert.IsFalse(RendueAChaqueSortieDeClasse(sans.Insert(Bloc(sans, condition).debut + 1, Remise)),
                    "remise déplacée sous « " + condition + " » : vue");
        }
    }
}
