using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

namespace MafiaCleanCity.Account.Profile
{
    // ㉒ — `GET /v1/me` (`auth.controller.ts`, `MeController`, sous `JwtAuthGuard`).
    //
    // ⛔ POUR LE PROFIL LUI-MÊME, UNE SEULE ROUTE, EN LECTURE (les tuiles de la porte ont les leurs, plus bas, toutes en lecture). Mesuré le 2026-09-02 : il n'existe AUCUNE mutation de
    // profil — ni changement d'email, ni de mot de passe, ni TOTP (S10-c), et **aucune route
    // n'écrit `locale`** alors que le champ existe en base et EST projeté ici (S10-b, forme B :
    // la donnée est lue, jamais écrite). La langue ne se change donc pas, depuis nulle part.
    //
    // ⛔ Et le masquage d'email que le canon demande n'existe pas côté serveur : la route rend
    // l'adresse EN CLAIR. Le masquer à l'affichage est donc une décision du CLIENT, et elle ne
    // protège rien sur le fil — c'est écrit à l'écran plutôt que laissé croire.
    public class ProfileClient
    {
        public string BaseUrl = MafiaCleanCity.AdresseDuBack.Url;
        public int TimeoutSeconds = MafiaCleanCity.ClientHttp.DelaiParDefautS;

        /// <summary>GET /v1/me — les 5 champs projetés.</summary>
        public IEnumerator LireProfil(string bearer, Action<ProfilData> onOk, Action<long, string> onErr)
        {
            using (UnityWebRequest req = UnityWebRequest.Get($"{BaseUrl.TrimEnd('/')}/v1/me"))
            {
                MafiaCleanCity.ClientHttp.Delai(req, TimeoutSeconds);
                MafiaCleanCity.ClientHttp.Authentifier(req, bearer);
                yield return req.SendWebRequest();
                if (req.result != UnityWebRequest.Result.Success)
                { onErr?.Invoke(req.responseCode, req.error ?? "network error"); yield break; }
                ProfilData dto = null;
                try { dto = JsonUtility.FromJson<ProfilEnvelope>(req.downloadHandler.text)?.payload?.data; }
                catch (Exception ex) { onErr?.Invoke(req.responseCode, "parse error: " + ex.Message); yield break; }
                if (dto == null) { onErr?.Invoke(req.responseCode, "corps sans `payload.data`"); yield break; }
                onOk?.Invoke(dto);
            }
        }

        /// <summary>Une lecture de la porte : `payload.data` de la route, dans la forme commune <see cref="CoffreDonnees"/> (chaque route n'en remplit que ses champs).</summary>
        private IEnumerator LireDeLaPorte(UnityWebRequest requete, string bearer, Action<CoffreDonnees> onOk, Action<long, string> onErr)
        {
            using (UnityWebRequest req = requete)
            {
                MafiaCleanCity.ClientHttp.Authentifier(req, bearer);
                yield return req.SendWebRequest();
                if (req.result != UnityWebRequest.Result.Success)
                { onErr?.Invoke(req.responseCode, req.error ?? "network error"); yield break; }
                CoffreDonnees dto = null;
                try { dto = JsonUtility.FromJson<CoffreEnvelope>(req.downloadHandler.text)?.payload?.data; }
                catch (Exception ex) { onErr?.Invoke(req.responseCode, "parse error: " + ex.Message); yield break; }
                if (dto == null) { onErr?.Invoke(req.responseCode, "corps sans `payload.data`"); yield break; }
                onOk?.Invoke(dto);
            }
        }

        private UnityWebRequest Requete(string chemin)
        {
            UnityWebRequest req = UnityWebRequest.Get(BaseUrl.TrimEnd('/') + chemin);
            MafiaCleanCity.ClientHttp.Delai(req, TimeoutSeconds);
            return req;
        }

        public IEnumerator LireArgent(string bearer, Action<CoffreDonnees> onOk, Action<long, string> onErr) =>
            LireDeLaPorte(Requete("/v1/economy/wallet"), bearer, onOk, onErr);

        public IEnumerator LireMarks(string bearer, Action<CoffreDonnees> onOk, Action<long, string> onErr) =>
            LireDeLaPorte(Requete("/v1/me/iap/balance"), bearer, onOk, onErr);

        public IEnumerator LireExtras(string bearer, Action<CoffreDonnees> onOk, Action<long, string> onErr) =>
            LireDeLaPorte(Requete("/v1/me/iap/entitlements"), bearer, onOk, onErr);

        public IEnumerator LirePalier(string bearer, Action<CoffreDonnees> onOk, Action<long, string> onErr) =>
            LireDeLaPorte(Requete("/v1/progression"), bearer, onOk, onErr);
    }
}
