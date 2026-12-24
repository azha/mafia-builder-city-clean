using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MafiaCleanCity.Shell
{
    // LA SESSION DE 15 MINUTES (C3-1, design 2026-12-24 §3.1, §3.3, §3.5) — socle : le refresh et l'état de la session renouvelable.
    // Tout est en mémoire : jamais `PlayerPrefs`, jamais un journal. Rien ici n'est encore branché par le shell.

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
}
