using System;
using System.Collections.Generic;
using MafiaCleanCity.Account.Profile;
using MafiaCleanCity.Account.Settings;
using MafiaCleanCity.I18n;
using MafiaCleanCity.Shell;
using MafiaCleanCity.Shell.Tests;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Tests
{
    /// <summary>La langue qu'une capture DÉCLARE, image par image. `RepliLitteral` : aucun catalogue chargé, l'écran rend ses
    /// littéraux français — un état légitime, distinct d'un bundle `fr`.</summary>
    public enum Langue { Fr, En, RepliLitteral }

    /// <summary>K5 (spec 2026-11-12-locale-reglages §5.3) : la garde d'EFFET chez l'écrivain d'image. Les trois écrivains des
    /// helpers l'appellent juste avant d'écrire. Trois points, dans l'ordre : le bundle, l'argent, la langue du compte. Ce qui ne
    /// peut pas être jugé est IMPRIMÉ, jamais passé en silence.</summary>
    public static class LangueDeCapture
    {
        /// <summary>Les écrans où une grandeur visible suit la langue du COMPTE. Liste EXACTE : ⑲ (la pastille) et ㉒ (la ligne
        /// « Langue »).</summary>
        public static readonly IReadOnlyList<(Type type, Func<Object, string> langue)> LocatairesDeLaLangueDuCompte =
            new (Type, Func<Object, string>)[]
            {
                (typeof(SettingsScreenController), o => ((SettingsScreenController)o).LangueCourante),
                (typeof(ProfileScreenController), o => ((ProfileScreenController)o).Profil?.locale),
            };

        private const string Euro = "\u202F€";

        /// <summary>Échoue (message préfixé du point qui refuse) ou imprime. `shell` sert à confronter la langue lue sur le compte
        /// pour SON jeton ; null hors shell.</summary>
        public static void VerifierLaLangue(Langue attendue, string quoi, AppShell shell = null) =>
            VerifierLaLanguePourLeJeton(attendue, quoi, shell != null ? shell.Token : null);

        /// <summary>La même garde, le jeton du shell capturé donné nu : ce qui rend la confrontation de `LocaleDuCompteLue`
        /// contrôlable sans shell.</summary>
        public static void VerifierLaLanguePourLeJeton(Langue attendue, string quoi, string jeton)
        {
            VerifierLeBundle(attendue, quoi);
            VerifierLArgent(attendue, quoi);
            VerifierLeCompte(attendue, quoi, jeton);
        }

        private static string Code(Langue l)
        {
            if (l == Langue.En) return "en";
            return "fr";
        }

        private static void VerifierLeBundle(Langue attendue, string quoi)
        {
            bool conforme = attendue == Langue.RepliLitteral
                ? !I18nCatalog.Charge
                : I18nCatalog.Charge && I18nCatalog.Locale == Code(attendue);
            if (conforme) return;
            string trouve = I18nCatalog.Charge ? $"bundle « {I18nCatalog.Locale} » chargé" : "aucun bundle chargé";
            Assert.Fail($"[bundle] capture refusée ({quoi}) : déclarée {attendue}, trouvé {trouve}");
        }

        private static void VerifierLArgent(Langue attendue, string quoi)
        {
            TopBarController[] barres = Object.FindObjectsByType<TopBarController>(FindObjectsSortMode.None);
            if (barres.Length == 0) Debug.Log($"[LANGUE-CAPTURE] {quoi} : argent NON JUGÉ (pas de bandeau monté)");
            foreach (TopBarController barre in barres)
            {
                if (barre.CurrentWallet == null)
                {
                    Debug.Log($"[LANGUE-CAPTURE] {quoi} : argent NON JUGÉ (aucun portefeuille reçu)");
                    continue;
                }
                string texte = barre.RenderedCashText;
                if (string.IsNullOrEmpty(texte))
                {
                    Debug.Log($"[LANGUE-CAPTURE] {quoi} : argent NON JUGÉ (texte vide)");
                    continue;
                }
                // Portefeuille reçu, montant absent ou illisible : la barre dit « — », qui ne porte aucune langue.
                if (texte == Argent.Absent)
                {
                    Debug.Log($"[LANGUE-CAPTURE] {quoi} : argent NON JUGÉ (montant absent, « {Argent.Absent} »)");
                    continue;
                }
                bool finitParEuro = texte.EndsWith(Euro, StringComparison.Ordinal);
                // ⚠️ « contient », jamais « commence par » : un montant négatif rend `($850)`.
                bool conforme = attendue == Langue.En ? texte.Contains("$") && !finitParEuro : finitParEuro;
                if (conforme) continue;
                string format = attendue == Langue.En ? "un montant en « $ »" : "un montant qui finit par « € » précédé de U+202F";
                Assert.Fail($"[argent] capture refusée ({quoi}) : déclarée {attendue}, attendu {format}, trouvé « {texte} »");
            }
        }

        private static void VerifierLeCompte(Langue attendue, string quoi, string jeton)
        {
            string code = Code(attendue);
            bool expose = false;
            bool monte = false;
            foreach (var (type, langue) in LocatairesDeLaLangueDuCompte)
                foreach (Object locataire in Object.FindObjectsByType(type, FindObjectsSortMode.None))
                {
                    monte = true;
                    string valeur = langue(locataire);
                    if (string.IsNullOrEmpty(valeur))
                    {
                        Debug.Log($"[LANGUE-CAPTURE] {quoi} : langue du compte NON JUGÉE (locataire {type.Name}, grandeur nulle)");
                        continue;
                    }
                    expose = true;
                    if (valeur != code)
                        Assert.Fail($"[compte] capture refusée ({quoi}) : déclarée {attendue} (« {code} »), {type.Name} expose « {valeur} »");
                }
            if (!monte) Debug.Log($"[LANGUE-CAPTURE] {quoi} : langue du compte NON JUGÉE (aucun locataire ne l'expose)");
            // La valeur lue sur `GET /v1/me` n'est confrontée que si un locataire MONTRE une langue : sinon l'image n'en affiche aucune.
            if (!expose || string.IsNullOrEmpty(jeton) || string.IsNullOrEmpty(CaptureSousShell.LocaleDuCompteLue)
                || CaptureSousShell.JetonDeLaLocaleLue != jeton) return;
            if (CaptureSousShell.LocaleDuCompteLue != code)
                Assert.Fail($"[compte] capture refusée ({quoi}) : déclarée {attendue} (« {code} »), `GET /v1/me` a rendu "
                            + $"« {CaptureSousShell.LocaleDuCompteLue} »");
        }
    }
}
