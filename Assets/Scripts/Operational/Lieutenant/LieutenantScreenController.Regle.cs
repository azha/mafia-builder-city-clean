using System;
using System.Collections;
using UnityEngine;

namespace MafiaCleanCity.Operational.Lieutenant
{
    /// <summary>L'UNIQUE assembleur du script posté (design back 2026-12-22 §6.2) : on part du `script_source` SERVI, entier et verbatim —
    /// jamais des tranches par rangée, qui perdraient en silence les règles sans texte. Ajouter joint à la suite ; retirer ôte la tranche
    /// d'UNE rangée, et seulement si elle y est exactement une fois.</summary>
    public static class RegleSource
    {
        public static string Ajouter(string servi, string neuves)
        {
            if (string.IsNullOrEmpty(neuves)) return servi ?? string.Empty;
            if (string.IsNullOrWhiteSpace(servi)) return neuves;
            return servi + "\n" + neuves;
        }

        /// <summary>Null quand la tranche est absente du script, ou y figure deux fois : on ne sait pas quelle ligne ôter.</summary>
        public static string Retirer(string servi, string tranche)
        {
            if (string.IsNullOrEmpty(servi) || string.IsNullOrEmpty(tranche)) return null;
            int i = servi.IndexOf(tranche, StringComparison.Ordinal);
            if (i < 0 || servi.IndexOf(tranche, i + 1, StringComparison.Ordinal) >= 0) return null;
            return servi.Remove(i, tranche.Length);
        }
    }

    public partial class LieutenantScreenController
    {
        private bool gesteDeRegleEnCours;

        /// <summary>L'UNIQUE site d'attache de l'écran : RELIT le lieutenant (une carte « ajouter la règle » résolue ailleurs serait sinon
        /// écrasée), assemble sur CE corps, poste, relit. Une relecture en échec ne poste RIEN. `assembler` rend null pour renoncer.</summary>
        private IEnumerator PosterDepuisLeSourceServi(Func<LieutenantBands, string> assembler, Action onAttache,
            Action<long, DslDiagnostic[]> onRefus)
        {
            if (gesteDeRegleEnCours) yield break;
            gesteDeRegleEnCours = true;
            try
            {
                string id = LastRecruitedId;
                LieutenantBands servies = null;
                yield return client.GetBands(id, Token, b => servies = b,
                    (code, msg) => Debug.LogError($"[Lieutenant] attach re-read failed ({code}): {msg}"));
                if (Destroyed) yield break;
                if (servies == null) { SetOutcome(client.DernierePhraseDeRefus ?? Lib("Échec de l'état."), AccentSevere); yield break; }

                string source = assembler(servies);
                if (source == null) { yield return RefreshBands(); yield break; }

                bool attache = false;
                yield return client.AttachScript(id, source, Token,
                    onAttached: () =>
                    {
                        if (Destroyed) return;
                        attache = true;
                        onAttache?.Invoke();
                    },
                    onInvalid: (code, details, msg) =>
                    {
                        if (Destroyed) return;
                        Debug.LogError($"[Lieutenant] attach rejected ({code}): {msg}");
                        onRefus?.Invoke(code, details);
                    });

                // The POST is a network round-trip; bail before any further UI/coroutine if torn down by a teardown.
                if (Destroyed) yield break;
                if (attache) yield return RefreshBands();
                if (!Destroyed) yield return RafraichirBlocageRecrutement();   // TD-878 : la décision du jour a pu partir (ou le 409 le dit)
            }
            finally { gesteDeRegleEnCours = false; }
        }
    }
}
