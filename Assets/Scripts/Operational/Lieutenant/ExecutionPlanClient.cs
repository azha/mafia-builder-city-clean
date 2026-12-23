using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace MafiaCleanCity.Operational.Lieutenant
{
    /// <summary>⑧ PLANS D'EXÉCUTION (TD-1330) — les trois appels de la chaîne du palier de décision : lire la timeline d'un lieutenant, engager
    /// un cycle sur son ordre permanent, monter le palier. Même patron que <see cref="LieutenantClient"/>.</summary>
    public class ExecutionPlanClient
    {
        /// <summary>La phrase SERVIE du DERNIER refus de ce client, null sur un 2xx ou sans clé servie (voir `LieutenantClient`).
        /// ⚠️ Remise à jour par CHAQUE requête : la lire avant d'en envoyer une autre.</summary>
        public string DernierePhraseDeRefus { get; private set; }

        /// <summary>Crochet de test : l'URL et le corps de la DERNIÈRE création de plan envoyée ; null si aucune n'est partie.</summary>
        public string DerniereRequetePlan { get; private set; }

        public string BaseUrl = MafiaCleanCity.AdresseDuBack.Url;
        public int TimeoutSeconds = MafiaCleanCity.ClientHttp.DelaiParDefautS;

        private string Url(string leaf) => $"{BaseUrl.TrimEnd('/')}/v1/meta/horizon/{leaf}";

        /// <summary>`GET …/execution-plans?lieutenant_id=` — un lieutenant qui n'est pas au joueur rend une timeline VIDE, jamais un 404.</summary>
        public IEnumerator LireTimeline(string lieutenantId, string bearer,
            Action<ExecutionPlanTimelineProjection> onOk, Action<long, string> onErr)
        {
            using (UnityWebRequest req = UnityWebRequest.Get(Url("execution-plans?lieutenant_id=" + UnityWebRequest.EscapeURL(lieutenantId))))
                yield return Envoyer(req, bearer, t => JsonUtility.FromJson<ExecutionPlanTimelineEnvelope>(t)?.payload?.data, onOk, onErr);
        }

        /// <summary>`POST …/execution-plans` — engage `fenetre` cycle(s) sur l'ordre `ordreId`. 409 : l'ordre est échu, ou un plan court déjà
        /// (même code d'erreur, clé générique ⇒ aucune phrase servie : l'écran dit la sienne) ; 422 : fenêtre ou règle hors du palier.</summary>
        public IEnumerator CreerPlan(string ordreId, int fenetre, string regle, string bearer,
            Action<ExecutionPlanProjection> onOk, Action<long, string> onErr)
        {
            string url = Url("execution-plans");
            string body = JsonUtility.ToJson(new ExecutionPlanCreateRequest
                { standing_order_id = ordreId, execution_window = fenetre, deviation_rule = regle });
            DerniereRequetePlan = url + " " + body;
            using (UnityWebRequest req = Poster(url, body))
                yield return Envoyer(req, bearer, t => JsonUtility.FromJson<ExecutionPlanEnvelope>(t)?.payload?.data, onOk, onErr);
        }

        /// <summary>`POST …/advance-tier` — 422 : pas encore assez régulier ; 409 : déjà au palier le plus haut (phrases servies).</summary>
        public IEnumerator MonterLePalier(string lieutenantId, string bearer,
            Action<AdvanceTierResult> onOk, Action<long, string> onErr)
        {
            using (UnityWebRequest req = Poster(Url("advance-tier"), JsonUtility.ToJson(new AdvanceTierRequest { lieutenant_id = lieutenantId })))
                yield return Envoyer(req, bearer, t => JsonUtility.FromJson<AdvanceTierEnvelope>(t)?.payload?.data, onOk, onErr);
        }

        private UnityWebRequest Poster(string url, string body)
        {
            var req = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST);
            req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(body));
            req.downloadHandler = new DownloadHandlerBuffer();
            MafiaCleanCity.ClientHttp.Json(req);
            MafiaCleanCity.ClientHttp.Idempotent(req);
            MafiaCleanCity.ClientHttp.Delai(req, TimeoutSeconds);
            return req;
        }

        private IEnumerator Envoyer<T>(UnityWebRequest req, string bearer, Func<string, T> lire, Action<T> onOk, Action<long, string> onErr)
            where T : class
        {
            MafiaCleanCity.ClientHttp.Delai(req, TimeoutSeconds);
            MafiaCleanCity.ClientHttp.Authentifier(req, bearer);
            yield return req.SendWebRequest();
            string corps = req.downloadHandler != null ? req.downloadHandler.text : null;
            bool ok = req.result == UnityWebRequest.Result.Success;
            DernierePhraseDeRefus = ok ? null : MafiaCleanCity.I18n.RefusServi.Phrase(corps);
            if (!ok) { onErr?.Invoke(req.responseCode, LieutenantClient.ReadableError(req)); yield break; }

            T dto;
            try { dto = lire(corps); }
            catch (Exception ex) { onErr?.Invoke(req.responseCode, "parse error: " + ex.Message); yield break; }
            if (dto == null) { onErr?.Invoke(req.responseCode, "empty payload"); yield break; }
            onOk?.Invoke(dto);
        }
    }
}
