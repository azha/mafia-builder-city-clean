using System.Collections.Generic;
using System.Globalization;
using MafiaCleanCity.I18n;

namespace MafiaCleanCity.Shell
{
    /// <summary>LE SEUL FORMATEUR D'ARGENT DU CLIENT — point 10 des arbitrages du 07/09 (`Tools/juge-visuel/ARBITRAGES-user-2026-09-07.md`),
    /// ratifié par f2 sous le ruling user du 30/08 : « **9 627 820 €**, sans centimes, espace fine insécable ». Le canon des séries 1,
    /// 4 et 6 est à jour ; « $ 24 850 » dans les références d'avant est une maquette en retard (point 19).
    /// ⛔ POURQUOI UNE CLASSE À ELLE : le recensement du 23/09 trouve UN formateur (`TopBarController.FormatCash`, `"C"` en fr-FR ⇒
    /// « 24 850,00 € ») ; le corriger sur place laisserait la CLASSE ouverte, et le prochain écran qui montre un montant écrirait le
    /// sien. Ici, dans `ShellContracts`, tout écran y a accès ; la garde `ArgentPlayModeTests.A3` rougit sur tout autre formateur.
    /// ⛔ LES OCTETS, PAS « un espace » : U+202F (espace fine insécable) entre les milliers ET avant le symbole. On ne demande PAS le
    /// séparateur à `fr-FR` : selon le runtime il rend U+00A0 (Mono) ou U+202F (ICU), et le rendu changerait d'une machine à l'autre.
    /// ⚠️ PRIX EXACTS (ruling 22/12, plus récent) : prix, soldes dits en phrase et montants détenus montrent leurs centimes non nuls
    /// (`Servi`, `AuCentime`). « Sans centimes » ne vaut plus que pour les COMPTEURS de solde (barre du haut, tuile du Profil :
    /// `DepuisCentimes`), TRONQUÉS, jamais arrondis : un portefeuille à 24 850,75 y affiche 24 850.
    /// ⚠️ L'anglais n'est pas tranché par le point 10 : `en-US`, même règle (`C0` pour un montant rond ou un compteur, `C2` sinon).</summary>
    public static class Argent
    {
        public const string EspaceFine = " ";
        public const string Absent = "—";

        /// <summary>Des centimes SERVIS (chaîne BigInt, jamais un flottant) ⇒ le montant affiché ; « — » si absent ou illisible.
        /// `decimal` de bout en bout : au-delà de 2^53 le montant survit sans perte.</summary>
        public static string DepuisCentimes(string centimesServis, string locale)
        {
            if (string.IsNullOrEmpty(centimesServis)) return Absent;
            if (!decimal.TryParse(centimesServis, NumberStyles.Integer | NumberStyles.AllowLeadingSign,
                    CultureInfo.InvariantCulture, out decimal centimes))
                return Absent;
            return Montant(decimal.Truncate(centimes / 100m), locale);
        }

        private const string Francais = "fr", Anglais = "en";

        /// <summary>La langue du montant : celle du catalogue ; vide ⇒ le français de la maquette.</summary>
        public static string LocaleCourante => I18nCatalog.Locale == Anglais ? Anglais : Francais;

        /// <summary>PRIX EXACTS (ruling 22/12) — le montant SERVI, centimes non nuls compris, ou null quand la clé est absente ou illisible.
        /// ⛔ null ⇒ l'écran n'affiche AUCUN montant : ni « — », ni 0, ni un prix deviné. Un « 0 » servi est un montant.</summary>
        public static string Servi(string centimesServis) => AuCentime(centimesServis, LocaleCourante);

        /// <summary>Le même montant que `Servi` : les centimes non nuls s'affichent (« 37,50 € », « $37.50 » ; « 25 € »), car un montant
        /// tronqué n'est pas un prix exact (ruling 22/12). null quand la clé est absente ou illisible.</summary>
        public static string AuCentime(string centimesServis) => AuCentime(centimesServis, LocaleCourante);

        public static string AuCentime(string centimesServis, string locale)
        {
            if (string.IsNullOrEmpty(centimesServis)) return null;
            if (!decimal.TryParse(centimesServis, NumberStyles.Integer | NumberStyles.AllowLeadingSign,
                    CultureInfo.InvariantCulture, out decimal centimes))
                return null;
            decimal unites = centimes / 100m;
            if (unites == decimal.Truncate(unites)) return Montant(unites, locale);
            string signe = unites < 0m ? "-" : "";   // porté à part : le format monétaire négatif de `en-US` dépend du runtime
            decimal absolu = System.Math.Abs(unites);
            if (locale == Francais)
            {
                var nfi = (NumberFormatInfo)CultureInfo.InvariantCulture.NumberFormat.Clone();
                nfi.NumberGroupSeparator = EspaceFine;
                nfi.NumberDecimalSeparator = ",";
                return signe + absolu.ToString("#,0.00", nfi) + EspaceFine + "€";
            }
            return signe + absolu.ToString("C2", CultureInfo.GetCultureInfo("en-US"));
        }

        /// <summary>Un libellé suivi de son montant servi (« Laboratoire · 10 000 € ») ; sans montant servi, le libellé seul.</summary>
        public static string Suivi(string libelle, string centimesServis)
        {
            string montant = Servi(centimesServis);
            return montant == null ? libelle : libelle + " · " + montant;
        }

        /// <summary>APRÈS le geste : la phrase de succès, puis « Il vous reste {montant}. » (clé servie de ㉚) quand le solde est servi.</summary>
        public static string AvecLeReste(string phrase, string soldeApresCents)
        {
            string montant = Servi(soldeApresCents);
            if (montant == null) return phrase;
            string reste = Libelle.GabaritExigeant("appro.bloc.il_vous_reste", "Il vous reste {montant}.",
                new Dictionary<string, string> { { "montant", montant } }, "montant");
            if (string.IsNullOrEmpty(phrase)) return reste;
            return char.IsPunctuation(phrase[phrase.Length - 1]) ? phrase + " " + reste : phrase + ". " + reste;
        }

        /// <summary>Un montant en unités ENTIÈRES (déjà sans centimes) ⇒ « 24 850 € » en français (U+202F), « $24,850 » sinon.</summary>
        public static string Montant(decimal unites, string locale)
        {
            unites = decimal.Truncate(unites);
            if (locale == "fr")
            {
                var nfi = (NumberFormatInfo)CultureInfo.InvariantCulture.NumberFormat.Clone();
                nfi.NumberGroupSeparator = EspaceFine;
                return unites.ToString("#,0", nfi) + EspaceFine + "€";
            }
            return unites.ToString("C0", CultureInfo.GetCultureInfo("en-US"));
        }
    }
}
