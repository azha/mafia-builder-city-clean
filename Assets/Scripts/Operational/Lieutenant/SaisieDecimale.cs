using System.Globalization;

namespace MafiaCleanCity.Operational.Lieutenant
{
    /// <summary>La frappe d'un nombre et sa conversion (champs de valeur de l'éditeur de règles). Pure : la langue est passée par
    /// l'appelant (`Argent.LocaleCourante`), jamais la culture de l'appareil. Une saisie refusée rend VIDE — le DSL posté est alors
    /// une erreur de syntaxe certaine ; jamais le texte brut (le back le lirait en centimes), jamais d'arrondi.</summary>
    public static class SaisieDecimale
    {
        /// <summary>`onValidateInput` : seules les espaces tombent. Jeter un autre caractère ferait un montant faux sans erreur
        /// (« 1e3 » lu 13) : il entre, et la conversion rend vide.</summary>
        public static char Frappe(char c) => char.IsWhiteSpace(c) ? '\0' : c;

        /// <summary>L'écran (unités) vers le DSL (centimes entiers).</summary>
        public static string VersCentimes(string saisie)
        {
            // La borne garde le ×100 ET la conversion en entier.
            if (!Lire(saisie, out _, out int decimales, out decimal unites) || decimales > 2 || unites > long.MaxValue / 100m)
                return string.Empty;
            return ((long)(unites * 100m)).ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>Un nombre sans unité (la chaleur), avec un point et sous la forme que lit le lexeur du back (« ,5 » → « 0.5 »).</summary>
        public static string VersNombre(string saisie)
        {
            if (!Lire(saisie, out string nombre, out _, out _)) return string.Empty;
            if (nombre[0] == '.') nombre = "0" + nombre;
            return nombre.TrimEnd('.');
        }

        /// <summary>Des centimes du modèle vers le champ : « 500 », « 12,50 » ; ni séparateur de milliers ni symbole. Illisible : vide.</summary>
        public static string DepuisCentimes(string centimes, string locale)
        {
            if (!long.TryParse(centimes, NumberStyles.None, CultureInfo.InvariantCulture, out long c)) return string.Empty;
            string unites = (c / 100).ToString(CultureInfo.InvariantCulture);
            if (c % 100 == 0) return unites;
            return AvecSeparateur(unites + "." + (c % 100).ToString("00", CultureInfo.InvariantCulture), locale);
        }

        /// <summary>Le nombre du DSL avec le séparateur de la langue du jeu.</summary>
        public static string AvecSeparateur(string nombre, string locale)
        {
            string n = nombre ?? string.Empty;
            return locale == "en" ? n : n.Replace('.', ',');
        }

        // Des chiffres `0`-`9`, au plus UN séparateur (`,` ou `.`), au moins un chiffre. Les décimales se comptent sur le TEXTE :
        // « 1,000 » vaut 1, mais en a trois.
        private static bool Lire(string saisie, out string nombre, out int decimales, out decimal valeur)
        {
            nombre = (saisie ?? string.Empty).Replace(',', '.');
            decimales = 0;
            valeur = 0m;
            int chiffres = 0, separateurs = 0;
            foreach (char c in nombre)
            {
                if (c == '.') separateurs++;
                else if (c < '0' || c > '9') return false;
                else
                {
                    chiffres++;
                    if (separateurs > 0) decimales++;
                }
            }
            return chiffres > 0 && separateurs <= 1
                && decimal.TryParse(nombre, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out valeur);
        }
    }
}
