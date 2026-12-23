using System;
using System.Collections.Generic;
using MafiaCleanCity.I18n;

namespace MafiaCleanCity.Shell
{
    /// <summary>Un geste qu'une carte offre : l'option à poster, son libellé et sa conséquence (chaîne vide : rien de servi, aucune ligne).</summary>
    public sealed class GesteDeCarte
    {
        public readonly int Option;
        public readonly string Libelle, Consequence;
        public GesteDeCarte(int option, string libelle, string consequence) { Option = option; Libelle = libelle; Consequence = consequence; }
    }

    /// <summary>LE SEUL producteur des gestes d'une carte, lu par ④ (carte de tête) et par ⑤ (le détail) : les deux écrans montrent la même carte, ils offrent les mêmes gestes
    /// (design 2026-12-23 « la décision du jour fait ce que son bouton dit »). Le plafond de structure n'est pas son affaire : chaque écran le lit dans son budget.</summary>
    public static class GestesDeLaCarte
    {
        public static bool EstCarteDesRapports(HlCardDto carte) =>
            carte != null && !string.IsNullOrEmpty(carte.decision_type_key)
            && carte.decision_type_key.EndsWith("AUTONOMY_REPORTS_PENDING", StringComparison.Ordinal);

        /// <summary>Dans l'ordre d'affichage : la carte des rapports, un seul geste (AGIR) ; exactement deux options servies, les deux (0 puis 1) ; toute autre, « Prendre acte » (option 1 : il n'agit pas).</summary>
        public static List<GesteDeCarte> Pour(HlCardDto carte)
        {
            var gestes = new List<GesteDeCarte>();
            if (carte == null) return gestes;
            DecisionOptionDto[] o = carte.options;
            if (EstCarteDesRapports(carte))
            {
                DecisionOptionDto lire = o != null && o.Length > 0 ? o[0] : null;
                bool servi = lire != null && !string.IsNullOrEmpty(lire.label) && Libelle.EstServie(lire.label);
                gestes.Add(new GesteDeCarte(HlCardClient.OptionAgir,
                    servi ? LibelleDe(lire) : Libelle.De("accueil", "carte", "Lire maintenant"), ConsequenceDe(lire)));
            }
            else if (o != null && o.Length == 2 && o[0] != null && o[1] != null)
            {
                gestes.Add(new GesteDeCarte(HlCardClient.OptionAgir, LibelleDe(o[0]), ConsequenceDe(o[0])));
                gestes.Add(new GesteDeCarte(HlCardClient.OptionLaisser, LibelleDe(o[1]), ConsequenceDe(o[1])));
            }
            else gestes.Add(new GesteDeCarte(HlCardClient.OptionLaisser, Libelle.De("accueil", "carte", "Prendre acte"), ""));
            return gestes;
        }

        public static string LibelleDe(DecisionOptionDto option) => Libelle.Gabarit(option.label, "—");

        /// <summary>LA CONSÉQUENCE servie d'une option : la clé SERVIE `projected_consequence` (à défaut `<label>.projected_consequence`) si le catalogue la SERT, sinon rien (jamais un repli inventé : une conséquence fausse vaut moins qu'une absence).</summary>
        public static string ConsequenceDe(DecisionOptionDto option)
        {
            if (option == null) return "";
            // V20 : la clé SERVIE (`projected_consequence`) ; la concaténation `<label>.projected_consequence` ne sert que si la réponse ne porte pas le champ
            string cle = !string.IsNullOrEmpty(option.projected_consequence) ? option.projected_consequence
                : string.IsNullOrEmpty(option.label) ? null : option.label + ".projected_consequence";
            if (string.IsNullOrEmpty(cle)) return "";
            if (!Libelle.EstServie(cle)) return "";
            return Libelle.Gabarit(cle, "");
        }
    }
}
