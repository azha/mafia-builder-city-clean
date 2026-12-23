using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MafiaCleanCity.Shell
{
    /// <summary>LOT 2 « Acheter le local de son choix » (client, B1 de la page-codeur `2026-11-13-achat-local-choix`) — le RÉSULTAT d'un achat, à champs
    /// PRIMITIFS. `ActionOutcome` (qui porte le même contenu) vit dans `Operational`, que `CityMap` ne voit pas : il ne peut pas traverser. Le shell
    /// (qui voit les deux) mappe l'un vers l'autre ; `CleI18n` et `Variables` sont ceux du refus SERVI (`user_facing_i18n_key`, `payload_vars` résolues).</summary>
    public sealed class ResultatDAchat
    {
        /// <summary>2xx : le bâtiment est possédé (NON converti — « Ouvrir » sur sa fiche le convertit).</summary>
        public bool Reussi;
        /// <summary>L'id du bâtiment acheté (`building_id` servi) ; vide sur un refus.</summary>
        public string BuildingId;
        /// <summary>`user_facing_i18n_key` du refus ; vide sur un succès ou sans clé servie.</summary>
        public string CleI18n;
        /// <summary>DIAGNOSTIC seulement (le `message` de développeur) — jamais montré au joueur.</summary>
        public string Message;
        /// <summary>`payload_vars` du refus, RÉSOLUES ; null sur un succès.</summary>
        public Dictionary<string, string> Variables;
        /// <summary>Le prix débité et le solde après, en centimes SERVIS (chaînes BigInt) ; null si le back ne les sert pas.</summary>
        public string DebitCents;
        public string SoldeApresCents;
    }

    /// <summary>Acheter un bâtiment du type visé sur un bloc libre (`POST /v1/operational/building/purchase`), PAR LE SHELL : `BuildingCardClient`
    /// vit dans `Operational`, et `Operational` référence `CityMap` (l'inverse serait un cycle d'assemblies). ⛔ Pas de jeton dans le contrat :
    /// le shell possède la session (`AppShell.Token`) et lance lui-même la requête. `fini` est TOUJOURS appelé (succès, refus, session absente).</summary>
    public interface IAcheteurDeLocal
    {
        void AcheterLocal(int blockId, string buildingTypeTarget, System.Action<ResultatDAchat> fini);
    }

    /// <summary>Même localisateur par balayage que `OuvreurDeFicheOperationnelleLocator` : aucun registre à tenir, il suffit d'implémenter le
    /// contrat. Plusieurs vivants ⇒ le plus petit `GetInstanceID()` (ordre stable), comme lui.</summary>
    public static class AcheteurDeLocalLocator
    {
        public static IAcheteurDeLocal Find() =>
            Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
                .OfType<IAcheteurDeLocal>()
                .OrderBy(o => ((MonoBehaviour)o).GetInstanceID())
                .FirstOrDefault();
    }
}
