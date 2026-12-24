using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

namespace MafiaCleanCity.Operational
{
    // ecran_loi « La loi » (㉛) — « le parloir » — mesuré en direct sur la pile de dev le
    // 2026-09-03 (compte `operational_demo@example.test` ET un compte fraîchement signé, via
    // `rtk proxy curl` — un `curl` nu sur cet arbre rend un SCHÉMA DE TYPES au lieu du corps réel,
    // voir Tools/loi-implementation-notes.md § Deviations). Idiome enveloppe/payload/data +
    // Idempotency-Key sur les mutations, patron `DailyReviewClient`/`ReputationClient` (㊲, la
    // référence à deux juges). Routes couvertes :
    // GET /v1/me/legal                                (aucun paramètre)
    // POST /v1/me/legal/lawyers                         {tier: boutique|corruption_pipeline}
    // PUT /v1/me/legal/lawyers/:id/retainer              {active: bool} — MESURÉE PAR CE LOT, absente du brief
    // POST /v1/me/legal/cases/:id/lawyer                 {lawyer_id}
    // POST /v1/me/legal/cases/:id/plea                   câblée à la ligne d'affaire (« LE FAIRE PLAIDER ») ; forme recopiée du back, non mesurée
    // POST /v1/me/legal/cases/:id/payoff                 câblée à la ligne d'affaire (« FAIRE CLASSER L’AFFAIRE ») ; DÉBITE ; forme recopiée du back, non mesurée
    public class LoiClient
    {
        /// <summary>Garde de classe des refus (f2 2026-09-26) — la phrase SERVIE du DERNIER refus de ce client (clé + payload_vars
        /// résolues, `RefusServi`), posée après CHAQUE requête : null sur un 2xx, ou quand le corps ne porte pas de clé servie.
        /// ⛔ C'est la SEULE phrase de refus qu'un écran montre au joueur (sinon la sienne) ; le `message` d'onErr est TECHNIQUE.</summary>
        public string DernierePhraseDeRefus { get; private set; }
        /// <summary>Le `code` d'API du dernier refus (`RefusServi.Code`), posé par les deux routes qui débitent (`PostLegalLawyers`,
        /// `PostLegalCasesPayoff`) : il dit « envoi encore en vol » et sépare les 409 de l'embauche. Null sur un 2xx ou sans code.</summary>
        public string DernierCodeApi { get; private set; }

        public string BaseUrl = MafiaCleanCity.AdresseDuBack.Url;
        public int TimeoutSeconds = MafiaCleanCity.ClientHttp.DelaiParDefautS;

        /// <summary>PRIX EXACTS — les montants par élément, lus du corps brut et posés sur les DTO par identifiant. Pur.</summary>
        public static void PoserLesPrix(string corps, LawyerDto[] avocats, LegalCaseDto[] affaires)
        {
            foreach (var o in MafiaCleanCity.I18n.VariablesDeRefus.LireTableau(corps, "lawyerRoster"))
                foreach (LawyerDto a in avocats ?? new LawyerDto[0])
                    if (a != null && o.TryGetValue("lawyerId", out string id) && a.lawyerId == id)
                    {
                        a.PrixDEmbaucheCents = o.TryGetValue("hire_cost_cents", out string h) ? h : null;
                        a.TarifContracteCents = o.TryGetValue("retainer_monthly_cost_cents", out string r) ? r : null;
                    }
            foreach (var o in MafiaCleanCity.I18n.VariablesDeRefus.LireTableau(corps, "activeCases"))
                foreach (LegalCaseDto c in affaires ?? new LegalCaseDto[0])
                    if (c != null && o.TryGetValue("caseId", out string id) && c.caseId == id)
                        c.PrixDuClassementCents = o.TryGetValue("payoff_cost_cents", out string p) ? p : null;
        }

        /// <summary>PRIX EXACTS — `hire_cost_cents_by_tier` (racine du panneau) : palier → centimes. Champ absent ⇒ carte vide.</summary>
        private static System.Collections.Generic.Dictionary<string, string> LirePrixParPalier(string corps) =>
            MafiaCleanCity.I18n.VariablesDeRefus.LireObjetPlat(corps, "hire_cost_cents_by_tier");

        /// <summary>Le corps brut de `GET /v1/me/legal` → le DTO et ses montants. Pur.</summary>
        public static GetLegalResponseDto LirePanneau(string corps)
        {
            GetLegalResponseDto dto = JsonUtility.FromJson<GetLegalEnvelope>(corps)?.payload?.data;
            if (dto == null) return null;
            PoserLesPrix(corps, dto.lawyerRoster, dto.activeCases);
            dto.PrixParPalierCents = LirePrixParPalier(corps);
            return dto;
        }

        /// <summary>`cost_cents` / `cash_cents_after` à la racine de `data` ; absent ⇒ null.</summary>
        private static void LireLeDebit(string corps, out string debit, out string solde)
        {
            var racine = MafiaCleanCity.I18n.VariablesDeRefus.LireObjetPlat(corps, "data");
            racine.TryGetValue("cost_cents", out debit);
            racine.TryGetValue("cash_cents_after", out solde);
        }

        /// <summary>`GET /v1/me/legal` — mesuré (2026-09-03) : `{activeCases: [], lawyerRoster: [...]}`
        /// — l'état complet du parloir. `activeCases` mesuré VIDE sur les deux comptes sondés
        /// (démo ET frais).</summary>
        public IEnumerator GetLegal(string bearer,
                                     Action<GetLegalResponseDto> onOk, Action<long, string> onErr)
        {
            using (UnityWebRequest req = UnityWebRequest.Get(BaseUrl.TrimEnd('/') + "/v1/me/legal"))
            {
                MafiaCleanCity.ClientHttp.Delai(req, TimeoutSeconds);
                MafiaCleanCity.ClientHttp.Authentifier(req, bearer);
                yield return req.SendWebRequest();
                DernierePhraseDeRefus = req.result == UnityWebRequest.Result.Success ? null : MafiaCleanCity.I18n.RefusServi.Phrase(req.downloadHandler != null ? req.downloadHandler.text : null);
                if (req.result == UnityWebRequest.Result.Success)
                {
                    GetLegalResponseDto dto = null;
                    try { dto = LirePanneau(req.downloadHandler.text); }   // un 200 illisible ne doit pas lever sous un verrou d'envoi (relecture sur 409)
                    catch (Exception) { dto = null; }
                    if (dto == null) { onErr?.Invoke(0, "corps vide (GetLegal)"); yield break; }
                    onOk?.Invoke(dto);
                }
                else onErr?.Invoke(req.responseCode,
                                   $"GET /v1/me/legal a échoué ({req.responseCode}) {req.error}");
            }
        }

        /// <summary>`POST /v1/me/legal/lawyers` — corps mesuré par 422 (`tier must be 'boutique'
        /// or 'corruption_pipeline'.`) puis succès réel (201, compte de démo ET compte frais) :
        /// `{tier}`. Réponse = l'état COMPLET du parloir (même forme que `GetLegal`), pas un
        /// accusé. ⚠️ `corruption_pipeline` mesuré coûter 4 000 000 cents (402 PAYMENT_REQUIRED
        /// observé sur un compte frais) — `onErr` porte cette classe d'échec au même titre qu'un
        /// échec réseau. Idempotency-Key posée par défaut (l'`IdempotencyInterceptor` global du
        /// back l'honore) ; `cleIdempotence` la RÉÉMET (C2-4b : issue inconnue, le back rejoue au lieu de redébiter).</summary>
        public IEnumerator PostLegalLawyers(string bearer, PostLegalLawyersBody corps,
                                     Action<PostLegalLawyersResponseDto> onOk, Action<long, string> onErr,
                                     string cleIdempotence = null)
        {
            string json = corps != null ? JsonUtility.ToJson(corps) : "{}";
            using (var req = new UnityWebRequest(BaseUrl.TrimEnd('/') + "/v1/me/legal/lawyers", "POST"))
            {
                req.uploadHandler = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(json));
                req.downloadHandler = new DownloadHandlerBuffer();
                MafiaCleanCity.ClientHttp.Json(req);
                if (string.IsNullOrEmpty(cleIdempotence)) MafiaCleanCity.ClientHttp.Idempotent(req); else MafiaCleanCity.ClientHttp.IdempotentAvec(req, cleIdempotence);
                MafiaCleanCity.ClientHttp.Authentifier(req, bearer);
                MafiaCleanCity.ClientHttp.Delai(req, TimeoutSeconds);
                yield return req.SendWebRequest();
                DernierePhraseDeRefus = req.result == UnityWebRequest.Result.Success ? null : MafiaCleanCity.I18n.RefusServi.Phrase(req.downloadHandler != null ? req.downloadHandler.text : null);
                DernierCodeApi = req.result == UnityWebRequest.Result.Success ? null : MafiaCleanCity.I18n.RefusServi.Code(req.downloadHandler != null ? req.downloadHandler.text : null);
                if (req.result == UnityWebRequest.Result.Success)
                {
                    PostLegalLawyersResponseDto dto = null;
                    try   // un 2xx illisible est une issue INCONNUE (code 0), jamais une exception qui laisserait le verrou d'envoi pris
                    {
                        dto = JsonUtility.FromJson<PostLegalLawyersEnvelope>(req.downloadHandler.text)?.payload?.data;
                        if (dto != null)
                        {
                            PoserLesPrix(req.downloadHandler.text, dto.lawyerRoster, dto.activeCases);
                            dto.PrixParPalierCents = LirePrixParPalier(req.downloadHandler.text);
                            LireLeDebit(req.downloadHandler.text, out string debit, out string solde);
                            dto.DebitCents = debit; dto.SoldeApresCents = solde;
                        }
                    }
                    catch (Exception) { dto = null; }
                    if (dto == null) { onErr?.Invoke(0, "corps vide (PostLegalLawyers)"); yield break; }
                    onOk?.Invoke(dto);
                }
                else
                {
                    string corpsErr = req.downloadHandler != null ? req.downloadHandler.text : null;
                    onErr?.Invoke(req.responseCode,
                                  $"POST /v1/me/legal/lawyers a échoué ({req.responseCode}) {req.error} {corpsErr}");
                }
            }
        }

        /// <summary>`POST /v1/me/legal/cases/:id/lawyer {lawyer_id}` — confier une affaire à un avocat qu'on paie. 200 = le panneau (forme de
        /// `GetLegal`) ; 409 `LAWYER_UNAVAILABLE` / `RESOURCE_STATE_CONFLICT`. Patron de `PostLegalLawyers`.</summary>
        public IEnumerator ConfierAffaire(string bearer, string caseId, PostLegalCaseLawyerBody corps,
                                     Action<GetLegalResponseDto> onOk, Action<long, string> onErr)
        {
            string json = corps != null ? JsonUtility.ToJson(corps) : "{}";
            using (var req = new UnityWebRequest(BaseUrl.TrimEnd('/') + "/v1/me/legal/cases/" + UnityWebRequest.EscapeURL(caseId) + "/lawyer", "POST"))
            {
                req.uploadHandler = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(json));
                req.downloadHandler = new DownloadHandlerBuffer();
                MafiaCleanCity.ClientHttp.Json(req);
                MafiaCleanCity.ClientHttp.Idempotent(req);
                MafiaCleanCity.ClientHttp.Authentifier(req, bearer);
                MafiaCleanCity.ClientHttp.Delai(req, TimeoutSeconds);
                yield return req.SendWebRequest();
                DernierePhraseDeRefus = req.result == UnityWebRequest.Result.Success ? null : MafiaCleanCity.I18n.RefusServi.Phrase(req.downloadHandler != null ? req.downloadHandler.text : null);
                if (req.result == UnityWebRequest.Result.Success)
                {
                    GetLegalResponseDto dto = null;
                    try { dto = LirePanneau(req.downloadHandler.text); }
                    catch (Exception) { dto = null; }
                    if (dto == null) { onErr?.Invoke(0, "corps vide (ConfierAffaire)"); yield break; }
                    onOk?.Invoke(dto);
                }
                else
                {
                    string corpsErr = req.downloadHandler != null ? req.downloadHandler.text : null;
                    onErr?.Invoke(req.responseCode,
                                  $"POST /v1/me/legal/cases/:id/lawyer a échoué ({req.responseCode}) {req.error} {corpsErr}");
                }
            }
        }

        /// <summary>`PUT /v1/me/legal/lawyers/:id/retainer` — ⛔⛔ MESURÉE PAR CE LOT, le brief
        /// demandait explicitement cette mesure (« je ne l'ai pas appelé »). Corps mesuré par 422
        /// (corps vide → "active must be a boolean.") puis succès réel ALLER-RETOUR sur le
        /// compte de démo (`true` PUIS `false`, pour ne pas laisser l'état modifié) : `{active}`.
        /// Réponse = l'état COMPLET du parloir (même forme que `GetLegal`), avec
        /// `lawyerRoster[].retainer` mis à jour. C'est le SEUL geste qui reste au joueur une fois
        /// un avocat recruté (brief) — il porte donc l'écran.</summary>
        public IEnumerator PutLegalLawyersRetainer(string bearer, string id, PutLegalLawyersRetainerBody corps,
                                     Action<PutLegalLawyersRetainerResponseDto> onOk, Action<long, string> onErr)
        {
            string json = corps != null ? JsonUtility.ToJson(corps) : "{}";
            using (var req = new UnityWebRequest(
                BaseUrl.TrimEnd('/') + "/v1/me/legal/lawyers/" + UnityWebRequest.EscapeURL(id) + "/retainer", "PUT"))
            {
                req.uploadHandler = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(json));
                req.downloadHandler = new DownloadHandlerBuffer();
                MafiaCleanCity.ClientHttp.Json(req);
                MafiaCleanCity.ClientHttp.Idempotent(req);
                MafiaCleanCity.ClientHttp.Authentifier(req, bearer);
                MafiaCleanCity.ClientHttp.Delai(req, TimeoutSeconds);
                yield return req.SendWebRequest();
                DernierePhraseDeRefus = req.result == UnityWebRequest.Result.Success ? null : MafiaCleanCity.I18n.RefusServi.Phrase(req.downloadHandler != null ? req.downloadHandler.text : null);
                if (req.result == UnityWebRequest.Result.Success)
                {
                    PutLegalLawyersRetainerResponseDto dto = null;
                    try   // un 200 illisible ne doit pas lever sous le verrou d'envoi
                    {
                        dto = JsonUtility.FromJson<PutLegalLawyersRetainerEnvelope>(req.downloadHandler.text)?.payload?.data;
                        if (dto != null)
                        {
                            PoserLesPrix(req.downloadHandler.text, dto.lawyerRoster, dto.activeCases);
                            dto.PrixParPalierCents = LirePrixParPalier(req.downloadHandler.text);
                        }
                    }
                    catch (Exception) { dto = null; }
                    if (dto == null) { onErr?.Invoke(0, "corps vide (PutLegalLawyersRetainer)"); yield break; }
                    onOk?.Invoke(dto);
                }
                else
                {
                    string corpsErr = req.downloadHandler != null ? req.downloadHandler.text : null;
                    onErr?.Invoke(req.responseCode,
                                  $"PUT /v1/me/legal/lawyers/:id/retainer a échoué ({req.responseCode}) {req.error} {corpsErr}");
                }
            }
        }

        /// <summary>`POST /v1/me/legal/cases/:id/plea` — faire plaider : l'affaire se clôt. 200 = le panneau (forme de `GetLegal`).
        /// Sans bande vue, le corps est `{}` : le champ `plea_disclosure_seen` n'y figure pas du tout.</summary>
        public IEnumerator PostLegalCasesPlea(string bearer, string id, PostLegalCasesPleaBody corps,
                                     Action<PostLegalCasesPleaResponseDto> onOk, Action<long, string> onErr)
        {
            string json = corps == null || string.IsNullOrEmpty(corps.plea_disclosure_seen) ? "{}" : JsonUtility.ToJson(corps);
            using (var req = new UnityWebRequest(BaseUrl.TrimEnd('/') + "/v1/me/legal/cases/" + UnityWebRequest.EscapeURL(id) + "/plea", "POST"))
            {
                req.uploadHandler = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(json));
                req.downloadHandler = new DownloadHandlerBuffer();
                MafiaCleanCity.ClientHttp.Json(req);
                MafiaCleanCity.ClientHttp.Idempotent(req);
                MafiaCleanCity.ClientHttp.Authentifier(req, bearer);
                MafiaCleanCity.ClientHttp.Delai(req, TimeoutSeconds);
                yield return req.SendWebRequest();
                DernierePhraseDeRefus = req.result == UnityWebRequest.Result.Success ? null : MafiaCleanCity.I18n.RefusServi.Phrase(req.downloadHandler != null ? req.downloadHandler.text : null);
                if (req.result == UnityWebRequest.Result.Success)
                {
                    PostLegalCasesPleaResponseDto dto = null;
                    try
                    {
                        dto = JsonUtility.FromJson<PostLegalCasesPleaEnvelope>(req.downloadHandler.text)?.payload?.data;
                        if (dto != null)
                        {
                            PoserLesPrix(req.downloadHandler.text, dto.lawyerRoster, dto.activeCases);
                            dto.PrixParPalierCents = LirePrixParPalier(req.downloadHandler.text);
                        }
                    }
                    catch (Exception) { dto = null; }
                    if (dto == null) { onErr?.Invoke(0, "corps vide (PostLegalCasesPlea)"); yield break; }
                    onOk?.Invoke(dto);
                }
                else
                {
                    string corpsErr = req.downloadHandler != null ? req.downloadHandler.text : null;
                    onErr?.Invoke(req.responseCode,
                                  $"POST /v1/me/legal/cases/:id/plea a échoué ({req.responseCode}) {req.error} {corpsErr}");
                }
            }
        }

        /// <summary>`POST /v1/me/legal/cases/:id/payoff` — faire classer l'affaire : DÉBITE. 200 = le panneau, plus le débit et le solde.
        /// `cleIdempotence` RÉÉMET la clé d'un envoi à issue inconnue, comme `PostLegalLawyers`.</summary>
        public IEnumerator PostLegalCasesPayoff(string bearer, string id, PostLegalCasesPayoffBody corps,
                                     Action<PostLegalCasesPayoffResponseDto> onOk, Action<long, string> onErr,
                                     string cleIdempotence = null)
        {
            string json = corps != null ? JsonUtility.ToJson(corps) : "{}";
            using (var req = new UnityWebRequest(BaseUrl.TrimEnd('/') + "/v1/me/legal/cases/" + UnityWebRequest.EscapeURL(id) + "/payoff", "POST"))
            {
                req.uploadHandler = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(json));
                req.downloadHandler = new DownloadHandlerBuffer();
                MafiaCleanCity.ClientHttp.Json(req);
                if (string.IsNullOrEmpty(cleIdempotence)) MafiaCleanCity.ClientHttp.Idempotent(req); else MafiaCleanCity.ClientHttp.IdempotentAvec(req, cleIdempotence);
                MafiaCleanCity.ClientHttp.Authentifier(req, bearer);
                MafiaCleanCity.ClientHttp.Delai(req, TimeoutSeconds);
                yield return req.SendWebRequest();
                DernierePhraseDeRefus = req.result == UnityWebRequest.Result.Success ? null : MafiaCleanCity.I18n.RefusServi.Phrase(req.downloadHandler != null ? req.downloadHandler.text : null);
                DernierCodeApi = req.result == UnityWebRequest.Result.Success ? null : MafiaCleanCity.I18n.RefusServi.Code(req.downloadHandler != null ? req.downloadHandler.text : null);
                if (req.result == UnityWebRequest.Result.Success)
                {
                    PostLegalCasesPayoffResponseDto dto = null;
                    try   // un 2xx illisible est une issue INCONNUE (code 0), jamais une exception sous le verrou d'envoi
                    {
                        dto = JsonUtility.FromJson<PostLegalCasesPayoffEnvelope>(req.downloadHandler.text)?.payload?.data;
                        if (dto != null)
                        {
                            PoserLesPrix(req.downloadHandler.text, dto.lawyerRoster, dto.activeCases);
                            dto.PrixParPalierCents = LirePrixParPalier(req.downloadHandler.text);
                            LireLeDebit(req.downloadHandler.text, out string debit, out string solde);
                            dto.DebitCents = debit; dto.SoldeApresCents = solde;
                        }
                    }
                    catch (Exception) { dto = null; }
                    if (dto == null) { onErr?.Invoke(0, "corps vide (PostLegalCasesPayoff)"); yield break; }
                    onOk?.Invoke(dto);
                }
                else
                {
                    string corpsErr = req.downloadHandler != null ? req.downloadHandler.text : null;
                    onErr?.Invoke(req.responseCode,
                                  $"POST /v1/me/legal/cases/:id/payoff a échoué ({req.responseCode}) {req.error} {corpsErr}");
                }
            }
        }
    }
}
