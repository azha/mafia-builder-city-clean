using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace MafiaCleanCity.Operational
{
    // screen_b7 « Forensic » — squelette généré par Tools/nouvel-ecran.py, MÉTIER ICI partout où
    // le corps RÉEL n'a pas encore été mesuré. Idiome enveloppe/payload/data + Idempotency-Key
    // sur les mutations, patron `DailyReviewClient`/`ReputationClient` (㊲, la référence à deux
    // juges). Routes couvertes :
    // GET /v1/me/forensic
    // GET /v1/me/internal-affairs/actors
    // GET /v1/me/legal            (les NOMS des avocats du roster : Q1)
    public class ForensicClient
    {
        public string BaseUrl = MafiaCleanCity.AdresseDuBack.Url;
        public int TimeoutSeconds = MafiaCleanCity.ClientHttp.DelaiParDefautS;

        /// <summary>Le nombre de requêtes ENVOYÉES par ce client (une par appel de route, succès ou non) : le compteur des gardes
        /// « un geste éteint n'émet AUCUNE requête » (㊴, DESIGN v5.2 §6) — il doit d'abord BOUGER au chargement.</summary>
        public int RequetesEmises { get; private set; }

        /// <summary>`GET /v1/me/forensic` → TODO(MÉTIER ICI) : corps de réponse réel non mesuré —
        /// dériver `GetForensicResponseDto` du CORPS RÉEL (juge-données), jamais de l'interface
        /// TypeScript back lue seule.</summary>
        public IEnumerator GetForensic(string bearer,
                                     Action<GetForensicResponseDto> onOk, Action<long, string> onErr)
        {
            using (UnityWebRequest req = UnityWebRequest.Get(BaseUrl.TrimEnd('/') + "/v1/me/forensic"))
            {
                MafiaCleanCity.ClientHttp.Delai(req, TimeoutSeconds);
                MafiaCleanCity.ClientHttp.Authentifier(req, bearer);
                RequetesEmises++;
                yield return req.SendWebRequest();
                if (req.result == UnityWebRequest.Result.Success)
                {
                    GetForensicResponseDto dto =
                        JsonUtility.FromJson<GetForensicEnvelope>(req.downloadHandler.text)?.payload?.data;
                    if (dto == null) { onErr?.Invoke(0, "corps vide (GetForensic)"); yield break; }
                    onOk?.Invoke(dto);
                }
                else onErr?.Invoke(req.responseCode,
                                   $"GET /v1/me/forensic a échoué ({req.responseCode}) {req.error}");
            }
        }

        /// <summary>`GET /v1/me/internal-affairs/actors` → `payload.data.actors[]` (le roster du joueur : `actorRef`, `actorType`, `status`).
        /// Une liste VIDE est un succès (aucun acteur), pas une erreur.</summary>
        /// `onPrix` (TD-891) : le prix SERVI du renseignement (`intelCostCents`), null s'il ne l'est pas — appelé avant `onOk`.
        public IEnumerator GetActeurs(string bearer, Action<ActeurDto[]> onOk, Action<long, string> onErr, Action<long?> onPrix = null)
        {
            using (UnityWebRequest req = UnityWebRequest.Get(BaseUrl.TrimEnd('/') + "/v1/me/internal-affairs/actors"))
            {
                MafiaCleanCity.ClientHttp.Delai(req, TimeoutSeconds);
                MafiaCleanCity.ClientHttp.Authentifier(req, bearer);
                RequetesEmises++;
                yield return req.SendWebRequest();
                if (req.result == UnityWebRequest.Result.Success)
                {
                    GetActeursResponseDto dto = JsonUtility.FromJson<GetActeursEnvelope>(req.downloadHandler.text)?.payload?.data;
                    if (dto == null || dto.actors == null) { onErr?.Invoke(0, "corps sans `payload.data.actors` (GetActeurs)"); yield break; }
                    onPrix?.Invoke(dto.PrixServiCents);
                    onOk?.Invoke(dto.actors);
                }
                else onErr?.Invoke(req.responseCode,
                                   $"GET /v1/me/internal-affairs/actors a échoué ({req.responseCode}) {req.error}");
            }
        }

        /// <summary>⛔ RÉSERVÉ AUX TESTS hors réseau (patron `MarcheClient.ReponsePourTest`) : (statut, corps) à la place du back pour le POST
        /// d'achat. Le corps passe par le MÊME chemin de lecture que la réponse réseau — seul le transport est remplacé, et la requête est COMPTÉE
        /// (`RequetesEmises`) comme si elle partait.</summary>
        public Func<(long statut, string corps)> ReponseDAchatPourTest { set { substitutDuTransport = value; } }
        /// <summary>Le substitut posé par la couture ci-dessus : le code de production lit CE champ, jamais la couture nommée `…PourTest` (garde « aucun appel hors tests »).</summary>
        private Func<(long statut, string corps)> substitutDuTransport;

        /// <summary>㊴ TD-988 — `POST /v1/me/internal-affairs/actors/:ref/intel`, corps `{ actor_type }` (patron `ReputationClient.DeclareHouseRule`,
        /// en-têtes par `ClientHttp` seulement). Succès ⇒ `onOk(dto)` ; échec ⇒ `onErr(statut, corps)` — le CORPS tel quel, que l'appelant lit par
        /// `RefusServi.Code` / `.Phrase` (le code discrimine, jamais le message de dev).</summary>
        public IEnumerator AcheterRenseignement(string bearer, string actorRef, string actorType,
                                                Action<AchatRenseignementDto> onOk, Action<long, string> onErr)
        {
            long statut; string texte; bool succes;
            RequetesEmises++;   // AVANT l'envoi : une requête partie compte, qu'elle aboutisse ou non
            if (substitutDuTransport != null)
            {
                (statut, texte) = substitutDuTransport();
                succes = statut >= 200 && statut < 300;
            }
            else
            {
                string body = JsonUtility.ToJson(new AchatRenseignementCorps { actor_type = actorType });
                string url = BaseUrl.TrimEnd('/') + "/v1/me/internal-affairs/actors/" + Uri.EscapeDataString(actorRef ?? "") + "/intel";
                using (var req = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST))
                {
                    req.uploadHandler = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(body));
                    req.downloadHandler = new DownloadHandlerBuffer();
                    MafiaCleanCity.ClientHttp.Json(req);
                    MafiaCleanCity.ClientHttp.Idempotent(req);
                    MafiaCleanCity.ClientHttp.Authentifier(req, bearer);
                    MafiaCleanCity.ClientHttp.Delai(req, TimeoutSeconds);
                    yield return req.SendWebRequest();
                    statut = req.responseCode;
                    succes = req.result == UnityWebRequest.Result.Success;
                    texte = req.downloadHandler != null ? req.downloadHandler.text : null;
                }
            }
            if (!succes) { onErr?.Invoke(statut, texte); yield break; }
            AchatRenseignementDto dto = null;
            try { dto = JsonUtility.FromJson<AchatRenseignementEnvelope>(texte)?.payload?.data; }
            catch (Exception) { dto = null; }
            if (dto == null || string.IsNullOrEmpty(dto.band)) { onErr?.Invoke(statut, texte); yield break; }
            onOk?.Invoke(dto);
        }

        /// <summary>`GET /v1/me/legal` → `{ lawyerId → nom de la personne }` (Q1 : la ligne d'un acteur `lawyer` porte son NOM, pas un
        /// identifiant). Le nom est `lawyerNameI18n.params.nom` ; vide ou sentinelle `unknown_lawyer` ⇒ l'avocat n'est PAS dans le
        /// dictionnaire (l'écran retombe sur la référence). Une erreur ne casse rien d'autre : l'appelant garde les références.</summary>
        public IEnumerator GetNomsAvocats(string bearer, Action<Dictionary<string, string>> onOk, Action<long, string> onErr)
        {
            using (UnityWebRequest req = UnityWebRequest.Get(BaseUrl.TrimEnd('/') + "/v1/me/legal"))
            {
                MafiaCleanCity.ClientHttp.Delai(req, TimeoutSeconds);
                MafiaCleanCity.ClientHttp.Authentifier(req, bearer);
                RequetesEmises++;
                yield return req.SendWebRequest();
                if (req.result == UnityWebRequest.Result.Success)
                {
                    GetLegalResponseDto dto = JsonUtility.FromJson<GetLegalEnvelope>(req.downloadHandler.text)?.payload?.data;
                    if (dto == null) { onErr?.Invoke(0, "corps vide (GetNomsAvocats)"); yield break; }
                    onOk?.Invoke(DossierCalculs.NomsDesAvocats(dto.lawyerRoster));
                }
                else onErr?.Invoke(req.responseCode,
                                   $"GET /v1/me/legal a échoué ({req.responseCode}) {req.error}");
            }
        }
    }
}
