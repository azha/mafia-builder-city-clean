using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace MafiaCleanCity.I18n
{
    /// <summary>LES VARIABLES D'UN REFUS SERVI — `payload.error.payload_vars`, lues du corps brut, puis RÉSOLUES en mots (lot des refus,
    /// f2 2026-09-26).
    ///
    /// Le back sert une phrase de refus par clé (`user_facing_i18n_key`) et ses trous par `payload_vars`. Exemple convenu :
    /// `error.production.precursor_missing` avec `{ precursor_type: "pyralin", precursor_key: "building.precursor.pyralin" }` — la phrase
    /// porte `{precursor_type}`, qui doit recevoir le MOT (« la Pyraline »), jamais l'identifiant (`pyralin`).
    /// ⇒ LA FORME GÉNÉRALE : toute variable nommée `<racine>_key` porte une clé i18n SERVIE ; elle est résolue en mot par le catalogue
    ///   (`Libelle.Gabarit`, le repli compté), et ce mot est injecté dans les paramètres de même racine (`<racine>`, `<racine>_type`…). Le client ne CONCATÈNE jamais une clé
    ///   lui-même : il ne lit que celle que le back a écrite. Une variable qui ne finit pas par `_key` passe telle quelle.
    /// ⚠️ `JsonUtility` ne lit pas un objet à clés libres : `Lire` est un petit lecteur d'objet PLAT (chaînes, nombres, booléens) ; une
    ///   valeur imbriquée (objet, tableau) est sautée, jamais devinée.</summary>
    public static class VariablesDeRefus
    {
        public const string SuffixeCle = "_key";

        /// <summary>`payload_vars` du corps d'erreur brut → dictionnaire (vide si absent ou illisible). Pur.</summary>
        public static Dictionary<string, string> Lire(string corps) => LireObjetPlat(corps, "payload_vars");

        /// <summary>L'objet PLAT à clés libres nommé `racine` → dictionnaire (vide si absent ou illisible : visible, jamais deviné). `JsonUtility`
        /// ne lit AUCUNE carte à clés ouvertes et ne le dit pas : c'est la voie de `conversion_cost_cents_by_type`. Pur.</summary>
        public static Dictionary<string, string> LireObjetPlat(string corps, string racine)
        {
            var vars = new Dictionary<string, string>();
            if (string.IsNullOrEmpty(corps) || string.IsNullOrEmpty(racine)) return vars;
            int i = corps.IndexOf("\"" + racine + "\"", System.StringComparison.Ordinal);
            if (i < 0) return vars;
            i = corps.IndexOf(':', i);
            if (i < 0) return vars;
            i = Blancs(corps, i + 1);
            if (i >= corps.Length || corps[i] != '{') return vars;
            LireDepuis(corps, i + 1, vars);
            return vars;
        }

        /// <summary>Les objets du tableau nommé `racine`, chacun lu comme un objet PLAT (l'imbriqué est sauté) ; liste vide si absent ou
        /// illisible. Sert aux montants par élément que `JsonUtility` confondrait : un nombre absent ou `null` y vaut 0. Pur.</summary>
        public static List<Dictionary<string, string>> LireTableau(string corps, string racine)
        {
            var objets = new List<Dictionary<string, string>>();
            if (string.IsNullOrEmpty(corps) || string.IsNullOrEmpty(racine)) return objets;
            int i = corps.IndexOf("\"" + racine + "\"", System.StringComparison.Ordinal);
            if (i < 0) return objets;
            i = corps.IndexOf(':', i);
            if (i < 0) return objets;
            i = Blancs(corps, i + 1);
            if (i >= corps.Length || corps[i] != '[') return objets;
            i++;
            while (true)
            {
                i = Blancs(corps, i);
                if (i >= corps.Length) return objets;
                if (corps[i] == ',') { i++; continue; }
                if (corps[i] != '{') return objets;
                var o = new Dictionary<string, string>();
                LireDepuis(corps, i + 1, o);
                objets.Add(o);
                i = SauterImbrique(corps, i);
                if (i < 0) return objets;
            }
        }

        /// <summary>Les paires d'un objet plat, `i` juste après son accolade ouvrante.</summary>
        private static void LireDepuis(string corps, int i, Dictionary<string, string> vars)
        {
            while (true)
            {
                i = Blancs(corps, i);
                if (i >= corps.Length || corps[i] == '}') return;
                if (corps[i] == ',') { i++; continue; }
                if (corps[i] != '"') return;
                string nom = Chaine(corps, ref i);
                if (nom == null) return;
                i = Blancs(corps, i);
                if (i >= corps.Length || corps[i] != ':') return;
                i = Blancs(corps, i + 1);
                if (i >= corps.Length) return;
                char c = corps[i];
                if (c == '"')
                {
                    string v = Chaine(corps, ref i);
                    if (v == null) return;
                    vars[nom] = v;
                }
                else if (c == '{' || c == '[')
                {
                    i = SauterImbrique(corps, i);   // non plat : sauté, jamais deviné
                    if (i < 0) return;
                }
                else
                {
                    int d = i;
                    while (i < corps.Length && corps[i] != ',' && corps[i] != '}' && !char.IsWhiteSpace(corps[i])) i++;
                    string brut = corps.Substring(d, i - d);
                    if (brut != "null") vars[nom] = brut;
                }
            }
        }

        /// <summary>La résolution : pour chaque `<racine>_key`, le mot servi de sa clé va dans les paramètres de MÊME RACINE — `<racine>`
        /// et tout `<racine>_<suffixe>` autre que `_key` (le cas convenu : `precursor_key` → `precursor_type`). S'il n'y en a aucun, dans
        /// `<racine>`. Sans mot servi, chaque paramètre garde la valeur que le back y a posée (repli compté par `Libelle`). Pur.
        /// ⛔ Mesuré au créneau du 26/09 : la v1 n'écrivait que `<racine>` — `precursor_type` gardait « pyralin ». *« Même racine »
        ///   désigne les FRÈRES du nom, pas le nom tronqué.*</summary>
        public static Dictionary<string, string> Resoudre(IDictionary<string, string> vars)
        {
            var r = new Dictionary<string, string>();
            if (vars == null) return r;
            foreach (KeyValuePair<string, string> kv in vars) r[kv.Key] = kv.Value;
            foreach (KeyValuePair<string, string> kv in vars)
            {
                if (!kv.Key.EndsWith(SuffixeCle, System.StringComparison.Ordinal) || kv.Key.Length == SuffixeCle.Length) continue;
                if (string.IsNullOrEmpty(kv.Value)) continue;
                string racine = kv.Key.Substring(0, kv.Key.Length - SuffixeCle.Length);
                var cibles = new List<string>();
                foreach (string nom in vars.Keys)
                    if (nom != kv.Key && (nom == racine || nom.StartsWith(racine + "_", System.StringComparison.Ordinal))
                        && !nom.EndsWith(SuffixeCle, System.StringComparison.Ordinal))
                        cibles.Add(nom);
                if (cibles.Count == 0) cibles.Add(racine);
                foreach (string cible in cibles)
                {
                    vars.TryGetValue(cible, out string deja);
                    string mot = Libelle.Gabarit(kv.Value, deja);
                    if (!string.IsNullOrEmpty(mot)) r[cible] = mot;
                }
            }
            return r;
        }

        private static int Blancs(string s, int i)
        {
            while (i < s.Length && char.IsWhiteSpace(s[i])) i++;
            return i;
        }

        /// <summary>Une chaîne JSON à partir de `i` (sur le guillemet ouvrant) ; `i` finit après le guillemet fermant. Null si mal formée.</summary>
        private static string Chaine(string s, ref int i)
        {
            var b = new StringBuilder();
            int k = i + 1;
            while (k < s.Length)
            {
                char c = s[k];
                if (c == '"') { i = k + 1; return b.ToString(); }
                if (c == '\\' && k + 1 < s.Length)
                {
                    char e = s[k + 1];
                    switch (e)
                    {
                        case 'n': b.Append('\n'); break;
                        case 't': b.Append('\t'); break;
                        case 'r': b.Append('\r'); break;
                        case 'b': b.Append('\b'); break;
                        case 'f': b.Append('\f'); break;
                        case 'u':
                            if (k + 5 < s.Length && int.TryParse(s.Substring(k + 2, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int u))
                            { b.Append((char)u); k += 4; }
                            break;
                        default: b.Append(e); break;
                    }
                    k += 2;
                    continue;
                }
                b.Append(c);
                k++;
            }
            return null;
        }

        private static int SauterImbrique(string s, int i)
        {
            int profondeur = 0;
            for (int k = i; k < s.Length; k++)
            {
                char c = s[k];
                if (c == '"') { int j = k; if (Chaine(s, ref j) == null) return -1; k = j - 1; continue; }
                if (c == '{' || c == '[') profondeur++;
                else if (c == '}' || c == ']') { profondeur--; if (profondeur == 0) return k + 1; }
            }
            return -1;
        }
    }
}
