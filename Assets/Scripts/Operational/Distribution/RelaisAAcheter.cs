using System.Collections.Generic;
using System.Linq;
using MafiaCleanCity.CityMap;
using MafiaCleanCity.Shell;

namespace MafiaCleanCity.Operational.Distribution
{
    /// <summary>㉘ — LE GESTE « ACHETER UN RELAIS » (f2 26/09, table 71 client 5354fa88), sur le modèle de B3 (㉟). Pur, testé hors réseau.
    ///
    /// Un relais (`distribution_hub`) s'achète sur un bloc libre (`POST /v1/operational/building/purchase`, `building_type_target`),
    /// puis s'ouvre depuis sa fiche (convert). La garde est à l'OUVERTURE, pas à l'achat : `convert` refuse un distribution_hub hors
    /// des districts Tidewater/Stack (back real-estate.service.ts:377-392, 422). Acheter ailleurs, c'est acheter un relais qui ne
    /// s'ouvrira jamais ⇒ le bloc se cherche DANS un district dont le profil SERVI (`world/districts.profile`) est ouvrable.
    /// ✅ TD-762 FERMÉE (lot 2 « acheter le local de son choix », B2) : le back sert `openable_types` sur `world/districts` — la liste des
    ///   types qui peuvent s'ouvrir dans le district. Quand elle est SERVIE (`DistrictDto.TypesOuvrablesServis`, forme G), elle gagne ;
    ///   `ProfilsOuvrables`, qui RECOPIE la garde du back, n'est plus qu'un REPLI pour un back qui ne la sert pas.</summary>
    public static class RelaisAAcheter
    {
        public const string TypeRelais = "distribution_hub";

        /// <summary>REPLI (TD-762, fermée par `openable_types`) — les profils où un relais peut s'OUVRIR (recopie de real-estate.service.ts:377-392),
        /// lus seulement quand le back ne sert pas `openable_types`.</summary>
        public static readonly string[] ProfilsOuvrables = { "tidewater", "stack" };

        /// <summary>Les districts servis où un relais s'ouvre, dans l'ordre servi.</summary>
        public static List<int> QuartiersOuvrables(IEnumerable<DistrictDto> districts) =>
            (districts ?? Enumerable.Empty<DistrictDto>())
                .Where(d => d != null && d.id > 0 && UnRelaisSOuvre(d))
                .Select(d => d.id).ToList();

        /// <summary>Un relais s'ouvre-t-il dans ce district ? La liste SERVIE d'abord (servie et vide ⇒ non : « rien ne s'ouvre »), le profil seulement à défaut.</summary>
        public static bool UnRelaisSOuvre(DistrictDto d) =>
            d != null && (d.TypesOuvrablesServis
                ? d.openable_types != null && d.openable_types.Contains(TypeRelais)
                : ProfilsOuvrables.Contains(d.profile));

        /// <summary>Vrai quand le joueur a DÉJÀ acheté un relais pas encore ouvert (servi par le lot achat-ouvrable :
        /// `purchased_type` = distribution_hub, `operational_type` vide) — le geste d'achat ne se repropose pas.</summary>
        public static bool DejaUnRelaisAOuvrir(IEnumerable<BatimentPossedeDto> possedes) =>
            (possedes ?? Enumerable.Empty<BatimentPossedeDto>())
                .Any(b => b != null && b.purchased_type == TypeRelais && string.IsNullOrEmpty(b.operational_type));
    }
}
