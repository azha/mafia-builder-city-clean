using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MafiaCleanCity.Shell
{
    // LA SESSION DE 15 MINUTES (C3-1, design 2026-12-24 §3.1, §3.3, §3.5) — socle : le refresh et l'état de la session renouvelable.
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
}
