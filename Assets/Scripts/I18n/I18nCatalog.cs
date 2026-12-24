using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace MafiaCleanCity.I18n
{
    /// <summary>Le résolveur i18n du client — socle, item 0.6.
    ///
    /// ⛔ CE QU'IL FAIT, ET LA SEULE CHOSE QU'IL PROMET : rendre le texte du serveur pour une
    /// clé, et **rendre la CLÉ BRUTE, visible, quand il ne l'a pas**. Jamais un texte inventé,
    /// jamais un libellé « plausible ». Un écran qui affiche `game.fiction.building.name` dit au
    /// lecteur exactement où est le trou ; un écran qui affiche « Laboratoire » lui ment sur
    /// l'état du jeu et personne ne rouvrira le sujet.
    ///
    /// ⚠️ MESURE DU 2026-09-02, à relire avant de se réjouir d'un vert. Le bundle réel
    /// (`GET /v1/i18n/bundle`, compte de démo) sert **67 clés : 63 `error.*` et 4 `game.*`**. Les
    /// clés que les écrans reçoivent VRAIMENT sont `game.fiction.building.name` (fiche bâtiment,
    /// avec params `type/district/block/rank`) et `onboarding.preseed_exception.card` (file
    /// d'exceptions). **Aucune des deux n'est dans le bundle.**
    /// ⇒ Le recouvrement entre « ce que le client demande » et « ce que le bundle sert » est de
    ///   ZÉRO. Ce résolveur est donc correct et, aujourd'hui, il ne résoudra rien : il montrera
    ///   des clés. C'est le résultat attendu, pas une panne — et c'est ce qui rendra le manque
    ///   visible à l'écran au lieu de le laisser dormir dans une mesure.
    /// ★ Le bundle sert 67 clés que personne ne demande, et ne sert aucune des deux qu'on
    ///   demande. Compter « 67 clés servies » aurait donné l'impression d'un socle en place.
    ///   Ce qui compte n'est pas le nombre servi, c'est le RECOUVREMENT.</summary>
    public static class I18nCatalog
    {
        // ⛔ UNE LOCALE ACCEPTÉE NE PROUVE PAS UNE LANGUE EN PLACE. En septembre, le bundle français était presque entièrement de
        // l'anglais recopié, et une locale inconnue retombe toujours en silence sur « en » : un 200 de taille voisine ressemble à un
        // dictionnaire servi. Depuis, les deux bundles sont tenus à ensembles de clés égaux.
        // ⇒ Ce qui décide de la langue, c'est `LocaleVoulue` (ou l'épingle d'un banc), lue dans `Amorcer`.

        private static readonly Dictionary<string, string> Messages = new Dictionary<string, string>();

        public static string Locale { get; private set; }
        public static bool Charge { get; private set; }

        /// <summary>La langue que le jeu DEMANDE au prochain chargement. L'anglais est la langue du jeu, le français la 2ᵉ (ruling du
        /// 12/11) ; c'est l'unique littéral de défaut du client. Écrite par le boot (la langue du compte), le geste de ⑲ (l'écho du
        /// serveur) et la déconnexion — jamais remise par `Oublier()`.</summary>
        public static string LocaleVoulue { get; set; } = "en";

        /// <summary>RÉSERVÉ AUX BANCS — null en jeu. Lue DANS `Amorcer`, au point d'usage : elle gagne quel que soit l'ordre des
        /// écritures, donc le boot du shell ne peut pas l'écraser. Seul `LeverLEpingle()` la lève, jamais `Oublier()`.</summary>
        public static string LangueEpinglee { get; private set; }
        public static void EpinglerLaLangue(string code) => LangueEpinglee = code;
        public static void LeverLEpingle() => LangueEpinglee = null;

        /// <summary>La langue que le jeu veut MAINTENANT : l'épingle d'un banc, sinon `LocaleVoulue`.</summary>
        public static string LangueVoulue => LangueEpinglee ?? LocaleVoulue;

        // Le code DEMANDÉ du bundle chargé (pas celui que le serveur rend) ; null si rien n'est chargé ou si le bundle est injecté.
        private static string langueDemandee;
        private static bool injecte;

        /// <summary>Vrai si un bundle SERVI est chargé dans une autre langue que la voulue : `Amorcer` le redemandera. Toujours faux
        /// sur une injection de test, qui n'est jamais rechargée.</summary>
        public static bool ChargeDansUneAutreLangue => Charge && !injecte && langueDemandee != LangueVoulue;

        /// <summary>Levé à chaque chargement RÉUSSI (boot, geste, succès tardif) : le chrome persistant repose ses mots sur lui. La
        /// ré-application pend au chargement, pas à l'appelant — `Account` ne peut pas voir le shell.</summary>
        public static event Action ApresChargement;

        /// <summary>La langue de ce qui est AFFICHÉ, pour les formats (argent, milliers) : « en » si le catalogue est anglais, sinon
        /// « fr » — catalogue vide compris, puisque les écrans rendent alors leurs littéraux français. Un code de langue, pas un format.</summary>
        public static string LocaleDArgent() => Locale == "en" ? "en" : "fr";

        /// <summary>⛔ ATTRIBUTION (TD-576, 2026-09-23) — le contexte qui COURT, posé de l'extérieur (le lanceur de tests MafiaCI
        /// y écrit le nom du test au démarrage de chacun ; en jeu il reste null). Lu à la DEMANDE d'un chargement, pas à son
        /// arrivée : un chargement EN VOL demandé pendant le test A et arrivé pendant la classe B doit accuser A — la garde de
        /// sortie accusait B (mesuré : CarteVille, victime du shell abandonné d'AppShellPlayModeTests).</summary>
        public static string ContexteCourant { get; set; }
        /// <summary>Le contexte qui a DEMANDÉ le catalogue actuellement chargé (null s'il n'est pas chargé).</summary>
        public static string DemandePendant { get; private set; }
        /// <summary>Le contexte pendant lequel ce chargement est ARRIVÉ (différent de `DemandePendant` = il était en vol).</summary>
        public static string ArrivePendant { get; private set; }
        /// <summary>Nombre de clés servies — un compte, jamais une preuve de couverture.</summary>
        public static int NbClesServies => Messages.Count;

        /// <summary>Charge le bundle de la langue voulue, et ne fait rien s'il est déjà là : le recharger à chaque écran ferait
        /// dépendre l'affichage d'un aléa réseau. Au changement de langue, l'ancien bundle reste en place jusqu'à l'arrivée du
        /// nouveau (rien n'est vidé avant). Un bundle qui arrive dans une langue qui n'est plus voulue est jeté, et la voulue est
        /// redemandée. Un échec sort sans reprise.
        ///
        /// ⚠️ LA POLITIQUE EXACTE, parce que « cache par session » n'était pas tout à fait vrai :
        /// `Charge` ne passe à `true` qu'au SUCCÈS. Un bundle indisponible est donc **re-tenté par
        /// chaque écran** qui appelle cette méthode, jusqu'à ce qu'un appel aboutisse. C'est une
        /// reprise voulue — un serveur qui revient en cours de partie doit pouvoir servir — mais
        /// ce n'est pas un cache : c'est « au plus un succès, autant d'essais que nécessaire ».
        /// ⇒ Écrit ici parce qu'un lecteur qui lit « cache » n'attend pas N appels réseau.</summary>
        public static IEnumerator Amorcer(I18nClient client, string token)
        {
            string demande = ContexteCourant;   // à la DEMANDE : c'est elle qu'on attribue, même si la réponse arrive plus tard
            while (!Charge || ChargeDansUneAutreLangue)
            {
                string voulue = LangueVoulue;
                bool perime = false;
                client.Locale = voulue;
                yield return client.GetBundle(token,
                    (locale, messages) =>
                    {
                        if (injecte) return;   // injecté pendant le vol : le bundle du banc n'est pas écrasé
                        if (voulue != LangueVoulue) { perime = true; return; }
                        Locale = locale;
                        Messages.Clear();
                        foreach (KeyValuePair<string, string> kv in messages) Messages[kv.Key] = kv.Value;
                        Charge = true;
                        langueDemandee = voulue;
                        DemandePendant = demande;
                        ArrivePendant = ContexteCourant;
                        ApresChargement?.Invoke();
                    },
                    // ⛔⛔ CE MESSAGE DÉCRIVAIT UN SYMPTÔME QUI N'ARRIVE JAMAIS, et ça a coûté cher.
                    // Il annonçait des identifiants bruts à l'écran. Or `Libelle.De` rend
                    // `Connait(cle) ? Traduire(cle) : litteral` : catalogue vide ⇒ **le LITTÉRAL**.
                    // Un bundle en panne donne donc un écran parfaitement lisible en français, pas un
                    // écran couvert d'identifiants.
                    // ★ *Une documentation qui promet un symptôme plus spectaculaire que le vrai
                    //   apprend à chercher le mauvais signe — et son absence rassure.* Mesuré le
                    //   2026-09-04 : mes 7 écrans « convertis » n'amorçaient pas du tout ce
                    //   dictionnaire, donc leur i18n était INERTE depuis le début. Personne ne l'a
                    //   vu, parce que tout le monde guettait le symptôme annoncé ici — qui ne
                    //   pouvait pas se produire.
                    (code, msg) => Debug.LogWarning(
                        $"[i18n] bundle indisponible ({code} {msg}) — les écrans gardent le bundle déjà chargé, sinon " +
                        "rendent leur LITTÉRAL de repli (français, lisible), jamais un identifiant brut. " +
                        "⚠️ L'écran a donc l'air NORMAL : ce message est le seul signe. Aucune " +
                        "traduction n'est fabriquée, et un nouvel essai aura lieu au prochain écran."));
                if (!perime) yield break;
            }
        }

        /// <summary>Réinitialise le bundle chargé (changement de compte, tests). Ne touche NI `LocaleVoulue` NI l'épingle.</summary>
        public static void Oublier()
        {
            Messages.Clear(); Charge = false; Locale = null; DemandePendant = null; ArrivePendant = null;
            langueDemandee = null; injecte = false;
        }

        /// <summary>Injecte un bundle sans réseau — RÉSERVÉ AUX TESTS. Ne prouve jamais que le
        /// serveur émet ces clés, seulement ce que le résolveur en fait.</summary>
        public static void ChargerPourTest(string locale, Dictionary<string, string> messages)
            => ChargerPourTest(locale, messages, ContexteCourant);

        /// <summary>Même injection, avec le contexte de DEMANDE fourni — pour simuler un chargement demandé ailleurs
        /// (la sonde de la garde de sortie : demandé dans le test A, arrivé pendant la classe B).</summary>
        public static void ChargerPourTest(string locale, Dictionary<string, string> messages, string demandePendant)
        {
            Oublier();
            Locale = locale;
            if (messages != null) foreach (KeyValuePair<string, string> kv in messages) Messages[kv.Key] = kv.Value;
            Charge = true;
            injecte = true;
            DemandePendant = demandePendant;
            ArrivePendant = ContexteCourant;
        }

        /// <summary>La traduction, ou LA CLÉ. `cle` vide rend `""` — un écran qui n'a pas reçu de
        /// clé n'a rien à dire, et « — » serait déjà une interprétation.</summary>
        public static string Traduire(string cle, IDictionary<string, string> parametres = null)
        {
            if (string.IsNullOrEmpty(cle)) return string.Empty;
            string motif;
            if (!Messages.TryGetValue(cle, out motif) || motif == null) return cle;
            return IcuFormat.Formater(motif, parametres);
        }

        /// <summary>Vrai si la valeur SERVIE de `cle` porte le trou `{trou}` (simple, ou argument ICU `{trou, …}`). Faux si la clé
        /// n'est pas servie. Pour `Libelle.GabaritExigeant` (répliques nommées, table 64).</summary>
        public static bool PorteLeTrou(string cle, string trou)
        {
            if (string.IsNullOrEmpty(cle) || string.IsNullOrEmpty(trou)) return false;
            if (!Messages.TryGetValue(cle, out string motif) || motif == null) return false;
            return System.Text.RegularExpressions.Regex.IsMatch(motif,
                "\\{\\s*" + System.Text.RegularExpressions.Regex.Escape(trou) + "\\s*[},]");
        }

        /// <summary>Vrai si la clé est réellement servie — pour qu'un écran puisse DIRE qu'il
        /// montre une clé plutôt que de laisser croire à un nom.</summary>
        public static bool Connait(string cle) =>
            !string.IsNullOrEmpty(cle) && Messages.ContainsKey(cle);
    }

    /// <summary>Le sous-ensemble d'ICU réellement présent dans le bundle mesuré : substitution
    /// simple `{nom}`, `plural` (`=0`, `one`, `other`, et `#`), et `select` (cas nommés +
    /// `other`). Rien de plus — et ce qui n'est pas compris est rendu TEL QUEL plutôt que
    /// deviné.
    ///
    /// ⚠️ Écrit parce que le bundle en contient : `game.lieutenant.assignment.summary` est un
    /// `plural`, `game.lieutenant.recap.actions_taken` un `select` de genre imbriquant un
    /// `plural`. Un résolveur qui ferait seulement `Replace("{x}", v)` rendrait ces deux clés
    /// comme une bouillie d'accolades — pire qu'une clé brute, parce que ça RESSEMBLE à du
    /// texte.</summary>
    public static class IcuFormat
    {
        public static string Formater(string motif, IDictionary<string, string> p)
        {
            if (string.IsNullOrEmpty(motif)) return motif;
            var sortie = new StringBuilder();
            int i = 0;
            while (i < motif.Length)
            {
                if (motif[i] != '{') { sortie.Append(motif[i]); i++; continue; }
                int fin = FinDuBloc(motif, i);
                if (fin < 0) { sortie.Append(motif[i]); i++; continue; }   // accolade non fermée : littérale
                string corps = motif.Substring(i + 1, fin - i - 1);
                if (corps == "district" && p != null && p.TryGetValue(corps, out string quartier) && quartier != null) Contracter(sortie, quartier);
                else sortie.Append(Resoudre(corps, p));
                i = fin + 1;
            }
            return sortie.ToString();
        }

        /// <summary>La contraction française au remplissage du trou `{district}` (6 des 18 quartiers commencent par « Le », « Les » ou une voyelle) :
        /// « à Le X » → « au X », « de Les X » → « des X », « de Orsel » → « d’Orsel ». Seulement après « à » ou « de » en mot entier suivi d'une
        /// espace ; tout autre cas ajoute le nom tel quel. Une fois pour tous les gabarits, plutôt que de réécrire les valeurs servies.</summary>
        private static void Contracter(StringBuilder sortie, string nom)
        {
            string mot = MotFinal(sortie);
            if (mot != null && nom.Length > 0)
            {
                bool a = mot == "à" || mot == "À";
                bool majuscule = mot == "À" || mot == "De";
                string article = null, reste = null;
                if (nom.StartsWith("Le ", System.StringComparison.Ordinal)) { article = "du "; if (a) article = "au "; reste = nom.Substring(3); }
                else if (nom.StartsWith("Les ", System.StringComparison.Ordinal)) { article = "des "; if (a) article = "aux "; reste = nom.Substring(4); }
                else if (!a && CommenceParUneVoyelle(nom)) { article = "d\u2019"; reste = nom; }
                if (article != null)
                {
                    sortie.Length -= mot.Length + 1;
                    sortie.Append(majuscule ? char.ToUpperInvariant(article[0]) + article.Substring(1) : article).Append(reste);
                    return;
                }
            }
            sortie.Append(nom);
        }

        /// <summary>« à », « À », « de » ou « De » s'il est le dernier mot écrit, entier et suivi d'une espace ; sinon null.</summary>
        private static string MotFinal(StringBuilder s)
        {
            int n = s.Length;
            if (n < 2 || s[n - 1] != ' ') return null;
            int debut = n - 1;
            while (debut > 0 && (char.IsLetterOrDigit(s[debut - 1]) || s[debut - 1] == '-')) debut--;
            string mot = s.ToString(debut, n - 1 - debut);
            return mot == "à" || mot == "À" || mot == "de" || mot == "De" ? mot : null;
        }

        private static bool CommenceParUneVoyelle(string nom) =>
            "aeiou".IndexOf(char.ToLowerInvariant(nom.Normalize(NormalizationForm.FormD)[0])) >= 0;

        /// <summary>Index de l'accolade fermante correspondante, en comptant les imbrications.
        /// Sans ce comptage, un `select` contenant un `plural` serait coupé à la première `}`.</summary>
        private static int FinDuBloc(string s, int debut)
        {
            int profondeur = 0;
            for (int i = debut; i < s.Length; i++)
            {
                if (s[i] == '{') profondeur++;
                else if (s[i] == '}') { profondeur--; if (profondeur == 0) return i; }
            }
            return -1;
        }

        private static string Resoudre(string corps, IDictionary<string, string> p)
        {
            int v1 = corps.IndexOf(',');
            if (v1 < 0)
            {
                string nom = corps.Trim();
                string val;
                // ⛔ Un paramètre absent rend `{nom}` TEL QUEL : le trou reste visible dans le
                // texte au lieu de devenir un blanc qu'on lira comme une phrase finie.
                return (p != null && p.TryGetValue(nom, out val) && val != null) ? val : "{" + nom + "}";
            }

            string arg = corps.Substring(0, v1).Trim();
            int v2 = corps.IndexOf(',', v1 + 1);
            if (v2 < 0) return "{" + corps + "}";
            string genre = corps.Substring(v1 + 1, v2 - v1 - 1).Trim();
            string cas = corps.Substring(v2 + 1);

            string valeur = null;
            if (p != null) p.TryGetValue(arg, out valeur);

            if (genre == "select") return Choisir(cas, valeur ?? "other", null, p);
            if (genre == "plural")
            {
                long n;
                if (!long.TryParse(valeur, out n)) return "{" + corps + "}";
                string choisi = "=" + n.ToString(System.Globalization.CultureInfo.InvariantCulture);
                return Choisir(cas, choisi, n, p);
            }
            return "{" + corps + "}";
        }

        /// <summary>Prend la branche nommée, sinon `one`/`other` selon la règle, sinon `other`.
        /// Rend `""` si même `other` manque — un motif mal formé ne doit pas inventer de texte.</summary>
        private static string Choisir(string cas, string exact, long? n, IDictionary<string, string> p)
        {
            var branches = new Dictionary<string, string>();
            int i = 0;
            while (i < cas.Length)
            {
                while (i < cas.Length && cas[i] != '{' && !char.IsLetterOrDigit(cas[i]) && cas[i] != '=') i++;
                int debutNom = i;
                while (i < cas.Length && cas[i] != '{') i++;
                if (i >= cas.Length) break;
                string nom = cas.Substring(debutNom, i - debutNom).Trim();
                int fin = FinDuBloc(cas, i);
                if (fin < 0) break;
                branches[nom] = cas.Substring(i + 1, fin - i - 1);
                i = fin + 1;
            }

            string corps;
            if (!branches.TryGetValue(exact, out corps))
            {
                if (n.HasValue && n.Value == 1 && branches.TryGetValue("one", out corps)) { }
                else if (!branches.TryGetValue("other", out corps)) return string.Empty;
            }
            string rendu = Formater(corps, p);
            return n.HasValue ? rendu.Replace("#", Nombre(n.Value)) : rendu;
        }

        /// <summary>Le `#` d'un `plural` ICU est un NOMBRE FORMATÉ selon la locale, pas l'entier brut (planche M7 ㉓, f1 26/09 :
        /// « Liasse de 1 400 Marks » servi, puis « donne 1400 Marks » rendu par `#`). Groupement par milliers : l'espace fine
        /// insécable U+202F en français (la forme que le back sert, `boutique.sku.*`), la virgule en anglais. La langue est celle de
        /// l'AFFICHÉ (`LocaleDArgent`) : sans catalogue, les replis sont français ; le défaut du jeu, lui, est l'anglais. Public pour les gardes.</summary>
        public static string Nombre(long n)
        {
            string brut = System.Math.Abs(n).ToString(System.Globalization.CultureInfo.InvariantCulture);
            string sep = I18nCatalog.LocaleDArgent() == "en" ? "," : " ";   // U+202F réel
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < brut.Length; i++)
            {
                if (i > 0 && (brut.Length - i) % 3 == 0) sb.Append(sep);
                sb.Append(brut[i]);
            }
            return (n < 0 ? "-" : "") + sb;
        }
    }
}
