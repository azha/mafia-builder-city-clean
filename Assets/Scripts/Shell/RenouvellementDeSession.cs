using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MafiaCleanCity.Shell
{
    // LA SESSION DE 15 MINUTES (C3-1, design 2026-12-24 §3.1, §3.3, §3.4, §3.5, §3.6) — le refresh, l'état de la session renouvelable et la reprise.
    // Tout est en mémoire : jamais `PlayerPrefs`, jamais un journal.

    /// <summary>`POST /v1/auth/refresh`. Interface SÉPARÉE d'`IAuthDuCompte` : ses doubles n'ont pas à la porter.</summary>
    public interface ITransportDeRenouvellement
    {
        IEnumerator Renouveler(string refreshToken, string sessionId, Action<ReponseDAuth> fin);
    }

    /// <summary>Le transport réel : la route est publique (le refresh_token est la preuve), donc ni jeton d'accès ni clé d'idempotence
    /// (elle rejouerait un 200 périmé). `Poster` pose le type de contenu et le délai du client commun.</summary>
    public sealed partial class AuthDuCompteHttp : ITransportDeRenouvellement
    {
        [Serializable] private class RenouvellementDto { public string refresh_token; public string session_id; }

        public IEnumerator Renouveler(string refreshToken, string sessionId, Action<ReponseDAuth> fin) =>
            Poster("/v1/auth/refresh", JsonUtility.ToJson(new RenouvellementDto { refresh_token = refreshToken, session_id = sessionId }), null, fin);
    }

    /// <summary>L'état d'UNE session renouvelable (instance, jamais statique). L'heure est reçue, jamais lue ici.</summary>
    public sealed class SessionRenouvelable
    {
        /// <summary>Le renouvellement précède l'échéance de `Min(MargeMaxS, expires_in_s / DiviseurDeLaMarge)` secondes.</summary>
        public const int MargeMaxS = 120;
        public const int DiviseurDeLaMarge = 4;

        private readonly HashSet<string> anciens = new HashSet<string>(StringComparer.Ordinal);
        private string courant, refresh;

        public string SessionId { get; private set; }
        /// <summary>Fin de vie servie de l'accès : heure de l'ENVOI + `expires_in_s`. Null = rien de planifié.</summary>
        public DateTime? Echeance { get; private set; }
        /// <summary>Quand renouveler : avant l'échéance. Null = rien de planifié.</summary>
        public DateTime? Seuil { get; private set; }
        /// <summary>Change quand tout est jeté : une réponse partie dans une époque passée ne se pose plus.</summary>
        public int Epoque { get; private set; }

        /// <summary>Une session obtenue (authentification, refresh, signin de reprise). Le jeton remplacé entre dans la table des anciens.
        /// Sans `sessionId` servi, celui de l'authentification est gardé.</summary>
        public void Poser(string jeton, string refreshToken, string sessionId, int expiresInS, DateTime heureDEnvoi)
        {
            if (string.IsNullOrEmpty(jeton)) return;
            if (courant != null && courant != jeton) anciens.Add(courant);
            anciens.Remove(jeton);
            courant = jeton;
            refresh = string.IsNullOrEmpty(refreshToken) ? null : refreshToken;
            if (!string.IsNullOrEmpty(sessionId)) SessionId = sessionId;
            Echeance = null;
            Seuil = null;
            if (expiresInS <= 0) return;
            DateTime fin = heureDEnvoi.AddSeconds(expiresInS);
            Echeance = fin;
            Seuil = fin.AddSeconds(-Math.Min(MargeMaxS, expiresInS / (double)DiviseurDeLaMarge));
        }

        /// <summary>La règle du 401 (§3.4) : une session POSÉE, et de quoi la reprendre — un refresh_token (lu sans le prendre) ou la paire
        /// stockée. La paire seule n'arme pas : hors régime appareil, elle ferait changer d'identité une session d'éditeur ou de capture.</summary>
        public bool Armee(Func<IStockageDeCompte> stockage)
        {
            if (courant == null) return false;
            if (refresh != null) return true;
            IStockageDeCompte s = stockage();
            return !string.IsNullOrEmpty(s.Lire(CompteDeLAppareil.CleNom)) && !string.IsNullOrEmpty(s.Lire(CompteDeLAppareil.CleSecret));
        }

        /// <summary>Le refresh_token SORT de la mémoire à la prise : un second envoi est impossible (il révoquerait la session).</summary>
        public string PrendreLeRefresh()
        {
            string pris = refresh;
            refresh = null;
            return pris;
        }

        /// <summary>Coffre fermé : plus rien n'est gardé, et plus aucun ancien jeton ne mène à un nouveau.</summary>
        public void JeterTout()
        {
            anciens.Clear();
            courant = null;
            refresh = null;
            SessionId = null;
            Echeance = null;
            Seuil = null;
            Epoque++;
        }

        /// <summary>Un ancien jeton de l'époque ⇒ le courant ; tout autre ⇒ à l'identique.</summary>
        public string Substituer(string jeton) => jeton != null && anciens.Contains(jeton) ? courant : jeton;
    }

    /// <summary>LE VOL : un refresh, et sur tout échec un signin de repli ; un seul à la fois. Les dépendances sont lues à chaque usage
    /// (le shell et les tests les posent après la construction).</summary>
    public sealed class VolDeRenouvellement
    {
        private readonly SessionRenouvelable session;
        private readonly Func<ITransportDeRenouvellement> transport;
        private readonly Func<IAuthDuCompte> auth;
        private readonly Func<IStockageDeCompte> stockage;
        private readonly Func<DateTime> horloge;
        private readonly Func<bool> vivant;
        private readonly Action<string> poserLeJeton;
        private bool enVol;

        /// <summary>Un vol court, peut-être parti dans une époque passée.</summary>
        public bool EnVol => enVol;
        /// <summary>Ce que le dernier vol a tranché (`Connecte` = jeton neuf posé) ; null tant qu'aucun vol de la session n'a abouti.
        /// La réponse elle-même n'est pas gardée : son corps porte le refresh_token.</summary>
        public IssueDeReprise.Etat? DerniereIssue { get; private set; }
        /// <summary>La phrase servie d'une sanction, sinon null.</summary>
        public string PhraseServie { get; private set; }
        /// <summary>Refus, sanction, paire absente : répéter l'essai ne changerait rien — plus d'essai automatique.</summary>
        public bool EssaiAutomatiqueArrete => DerniereIssue == IssueDeReprise.Etat.Refuse
            || DerniereIssue == IssueDeReprise.Etat.Sanctionne || DerniereIssue == IssueDeReprise.Etat.SansPaire;

        public VolDeRenouvellement(SessionRenouvelable session, Func<ITransportDeRenouvellement> transport, Func<IAuthDuCompte> auth,
                                   Func<IStockageDeCompte> stockage, Func<DateTime> horloge, Func<bool> vivant, Action<string> poserLeJeton)
        {
            this.session = session;
            this.transport = transport;
            this.auth = auth;
            this.stockage = stockage;
            this.horloge = horloge;
            this.vivant = vivant;
            this.poserLeJeton = poserLeJeton;
        }

        /// <summary>Une nouvelle session (ou le coffre fermé) : les verdicts de la précédente ne valent plus.</summary>
        public void Oublier()
        {
            DerniereIssue = null;
            PhraseServie = null;
        }

        /// <summary>Renouvelle. Un appel pendant un vol attend sa fin et rend la main sans rien envoyer.</summary>
        public IEnumerator Voler()
        {
            if (enVol)
            {
                while (enVol) yield return null;
                yield break;
            }
            enVol = true;
            try
            {
                int epoque = session.Epoque;
                Func<bool> perime = () => !vivant() || session.Epoque != epoque;   // coffre fermé ou shell détruit : rien ne se pose
                string sessionId = session.SessionId;
                string refresh = session.PrendreLeRefresh();
                if (refresh != null)
                {
                    ReponseDAuth r = null;
                    DateTime envoi = horloge();
                    yield return Derouler(() => transport().Renouveler(refresh, sessionId, x => r = x));
                    if (perime()) yield break;
                    if (r != null && r.Ok) { Aboutir(r, envoi); yield break; }
                }
                IssueDeReprise reprise = null;
                DateTime envoiDuSignin = horloge();
                yield return Derouler(() => CompteDeLAppareil.SeReconnecter(auth(), stockage(), x => reprise = x));
                if (perime()) yield break;
                if (reprise != null && reprise.Quoi == IssueDeReprise.Etat.Connecte) { Aboutir(reprise.Reponse, envoiDuSignin); yield break; }
                DerniereIssue = reprise?.Quoi ?? IssueDeReprise.Etat.Ambigu;
                PhraseServie = reprise?.PhraseServie;
            }
            finally { enVol = false; }
        }

        private void Aboutir(ReponseDAuth r, DateTime envoi)
        {
            session.Poser(r.Jeton, r.Refresh, r.SessionId, r.ExpiresInS, envoi);
            DerniereIssue = IssueDeReprise.Etat.Connecte;
            PhraseServie = null;
            poserLeJeton(r.Jeton);
        }

        private static void Signaler(Exception e) => Debug.LogWarning("[Renouvellement] " + e.GetType().Name);

        /// <summary>Déroule à plat une coroutine reçue : imbriquée par Unity, elle lèverait sans jamais rendre la main à qui l'attend (le vol
        /// resterait en cours à vie). Une exception la termine, et ce qu'elle n'a pas rendu reste absent ; le journal n'en dit que le TYPE
        /// (un message peut porter un corps).</summary>
        private static IEnumerator Derouler(Func<IEnumerator> appel)
        {
            var pile = new Stack<IEnumerator>();
            try { pile.Push(appel()); }
            catch (Exception e) { Signaler(e); }
            while (pile.Count > 0)
            {
                object attendu;
                try
                {
                    if (!pile.Peek().MoveNext()) { pile.Pop(); continue; }
                    attendu = pile.Peek().Current;
                }
                catch (Exception e) { Signaler(e); break; }
                if (attendu is IEnumerator imbriquee) pile.Push(imbriquee);
                else yield return attendu;
            }
            foreach (IEnumerator reste in pile) (reste as IDisposable)?.Dispose();
        }
    }

    /// <summary>LA REPRISE (§3.6) : la seule fonction qu'appellent la minuterie et le 401. S1 est un vol ; sans rien de tranché, S2 le
    /// répète aux paliers, au premier plan seulement. L'épisode courant est le SEUL propriétaire du prochain essai.</summary>
    public sealed class RepriseDeSession
    {
        /// <summary>S2 : les attentes, en secondes, comptées depuis la FIN de l'essai précédent ; la dernière se répète sans fin.</summary>
        public static readonly int[] PaliersS = { 5, 10, 20, 40, 60 };
        /// <summary>Reprises réussies, chacune suivie d'un nouveau 401 sans lecture réussie entre elles, avant l'arrêt : une constante de
        /// résilience réseau (design §3.6), pas un réglage de jeu.</summary>
        public const int RefusApresRepriseMax = 3;

        /// <summary>Une reprise, de son entrée à son issue ; ce qu'elle a lu à l'entrée, le succès ne peut plus le relire (`Poser` remplace l'échéance).</summary>
        public sealed class Episode
        {
            internal int Epoque;
            internal DateTime? Echeance;
            internal bool Echue, Par401;
            /// <summary>S1 est finie ou jetée : qui l'attendait rend la main (S2, elle, n'est attendue par personne).</summary>
            public bool PremierVolFini { get; internal set; }
        }

        private readonly SessionRenouvelable session;
        private readonly VolDeRenouvellement vol;
        private readonly Action<IEnumerator> lancer;
        private readonly Func<bool> enArrierePlan;
        private readonly Func<DateTime> horloge;
        private readonly Func<float, object> attente;
        private readonly Action<bool> aboutie;
        private Episode courant;
        private bool relance;
        // Le compteur de §3.6 : `aConfirmer` = un jeton neuf qu'aucune lecture n'a encore confirmé.
        private bool aConfirmer, arretParCompteur;
        private int refus;

        /// <param name="lancer">le `StartCoroutine` DU SHELL : un hôte qui s'arrête laisserait le vol pris à vie.</param>
        /// <param name="attente">ce qui sépare deux essais de S2 : en production `WaitForSecondsRealtime`. Un `IEnumerator` est interruptible.</param>
        /// <param name="aboutie">appelé à CHAQUE succès ; vrai = le joueur a pu voir un refus (R2), l'écran est à remonter.</param>
        public RepriseDeSession(SessionRenouvelable session, VolDeRenouvellement vol, Action<IEnumerator> lancer, Func<bool> enArrierePlan,
                                Func<DateTime> horloge, Func<float, object> attente, Action<bool> aboutie)
        {
            this.session = session;
            this.vol = vol;
            this.lancer = lancer;
            this.enArrierePlan = enArrierePlan;
            this.horloge = horloge;
            this.attente = attente;
            this.aboutie = aboutie;
        }

        /// <summary>Une reprise de la session courante est ouverte (S1 ou S2).</summary>
        public bool EnCours => courant != null && courant.Epoque == session.Epoque;
        /// <summary>Plus d'essai automatique : le vol a tranché, ou le compteur de refus est plein.</summary>
        public bool Arretee => vol.EssaiAutomatiqueArrete || arretParCompteur;
        /// <summary>S2 (le premier vol n'a rien tranché) et l'échéance SERVIE est passée : l'accès est mort. Sans échéance : jamais.</summary>
        public bool EnS2Echue => EnCours && courant.PremierVolFini && (Passee(courant.Echeance) || Passee(session.Echeance));

        /// <summary>Le 401 du jeton courant. Pendant un épisode, rien n'est compté.</summary>
        public Episode Refuser401()
        {
            if (EnCours) return courant;
            if (aConfirmer)
            {
                aConfirmer = false;
                if (++refus >= RefusApresRepriseMax) arretParCompteur = true;
            }
            return Declencher(true);
        }

        /// <summary>Le jeton courant est accepté : le compteur repart. Un arrêt déjà pris reste : seul « Réessayer » le lève.</summary>
        public void LectureReussie()
        {
            aConfirmer = false;
            refus = 0;
        }

        /// <summary>« Réessayer » : arrêtée par le compteur, elle repart (la cause reste un 401) ; sinon l'essai en attente part.</summary>
        public void Reessayer()
        {
            if (!arretParCompteur) { Relancer(); return; }
            arretParCompteur = false;
            refus = 0;
            Declencher(true);
        }

        /// <summary>Ouvre une reprise, ou rend celle qui est déjà ouverte (sa cause ne change pas). Null : arrêtée, aucun essai.</summary>
        public Episode Declencher(bool par401)
        {
            if (EnCours) return courant;
            if (Arretee) return null;
            relance = false;
            DateTime? echeance = session.Echeance;
            Episode e = courant = new Episode { Epoque = session.Epoque, Echeance = echeance, Echue = Passee(echeance), Par401 = par401 };
            lancer(Mener(e));
            return e;
        }

        /// <summary>S2 : le barème repart du premier palier ; un essai en attente part tout de suite, un essai en vol n'en appelle
        /// pas un second. Hors S2 : rien.</summary>
        public void Relancer() => relance = courant != null && courant.PremierVolFini;

        /// <summary>Coffre fermé ou session neuve : cause, palier et S2 sont jetés, avec les verdicts du vol.</summary>
        public void Oublier()
        {
            courant = null;
            relance = false;
            aConfirmer = arretParCompteur = false;
            refus = 0;
            vol.Oublier();
        }

        private bool Passee(DateTime? echeance) => echeance.HasValue && echeance.Value <= horloge();
        private bool Jetee(Episode e) => courant != e || session.Epoque != e.Epoque;

        private IEnumerator Mener(Episode e)
        {
            for (int essai = 0; ; essai++)
            {
                while (vol.EnVol) yield return null;   // le vol d'une époque passée : le nôtre vient après lui
                if (Jetee(e)) break;                   // `Voler` prend son époque à l'entrée : la garder ici, avant CHAQUE envoi
                yield return vol.Voler();
                e.PremierVolFini = true;
                if (Jetee(e) || vol.DerniereIssue != IssueDeReprise.Etat.Ambigu) break;
                if (relance) { relance = false; essai = 0; }   // demandée pendant ce vol : il vient de partir
                object delai = attente(PaliersS[Math.Min(essai, PaliersS.Length - 1)]);
                if (delai is IEnumerator minuterie)
                    while (!relance && !Jetee(e) && minuterie.MoveNext()) yield return minuterie.Current;
                else yield return delai;
                while (!Jetee(e) && enArrierePlan()) yield return null;
                if (relance) { relance = false; essai = -1; }
            }
            e.PremierVolFini = true;
            if (Jetee(e)) yield break;
            courant = null;   // avant la remontée : si elle lève, la reprise suivante reste possible
            // R2 : l'écran n'est remonté que si le joueur a pu voir un refus. Le succès, lui, est toujours dit : un retour peut l'attendre.
            if (vol.DerniereIssue != IssueDeReprise.Etat.Connecte) yield break;
            aConfirmer = true;
            aboutie(e.Par401 || e.Echue || Passee(e.Echeance));
        }
    }

    /// <summary>Le transport de l'horloge, écouté : le 401 d'une session encore en place ⇒ `refuse`, une lecture réussie du jeton courant
    /// ⇒ `reussie`. Il transmet tout à l'identique et ne lit que le statut.</summary>
    public sealed class HorlogeSousSurveillance : ITransportDeLHorloge
    {
        private const long AccesRefuse = 401;

        private readonly ITransportDeLHorloge transport;
        private readonly SessionRenouvelable session;
        private readonly Func<string> jetonCourant;
        private readonly Func<IStockageDeCompte> stockage;
        private readonly Action refuse, reussie;

        public HorlogeSousSurveillance(ITransportDeLHorloge transport, SessionRenouvelable session, Func<string> jetonCourant,
                                       Func<IStockageDeCompte> stockage, Action refuse, Action reussie)
        {
            this.transport = transport;
            this.session = session;
            this.jetonCourant = jetonCourant;
            this.stockage = stockage;
            this.refuse = refuse;
            this.reussie = reussie;
        }

        public IEnumerator Lire(string jeton, Action<HorlogeLegereDto> ok, Action<long, string> echec)
        {
            int epoque = session.Epoque;   // AVANT la lecture : partie avant le coffre, elle ne déclenche rien
            return transport.Lire(jeton, horloge =>
            {
                // Un ancien jeton accepté ne prouve rien du neuf.
                if (session.Epoque == epoque && jeton == jetonCourant()) reussie();
                ok?.Invoke(horloge);
            }, (code, message) =>
            {
                echec?.Invoke(code, message);
                // Un jeton qui n'est plus le courant : la rotation a déjà eu lieu.
                if (code == AccesRefuse && session.Epoque == epoque && jeton == jetonCourant() && session.Armee(stockage)) refuse();
            });
        }
    }
}
