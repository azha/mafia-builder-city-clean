using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using MafiaCleanCity.CoreLoops.Compression;
using MafiaCleanCity.I18n;
using MafiaCleanCity.Operational;
using UnityEngine;

namespace MafiaCleanCity.Shell
{
    // RÉP-P (O19, design 2026-12-23 §5) — ce que le menu « Plus » dit attendre un geste : la revue du jour, les ordres à lancer, la
    // semaine (cadres 20-21). Ici les lectures et la décision, sans rendu ; le rendu est dans `AppShell`.

    /// <summary>D'où le menu tient son état. Le shell prend la source réseau ; un test pose la sienne (hors réseau). Une lecture qui
    /// échoue n'appelle pas `ok`.</summary>
    public interface ILecturesDuMenuPlus
    {
        IEnumerator Revue(string jeton, Action<FlagReviewResponseDto> ok);
        IEnumerator Pile(string jeton, Action<CarnetCourantDto> ok);
        IEnumerator Semaine(string jeton, Action<EtatData> ok);
        IEnumerator Tableau(string jeton, Action<BoardData> ok);
    }

    /// <summary>La source réseau : les clients des écrans que ces rangées ouvrent. L'erreur technique va au journal, jamais à l'écran.</summary>
    public sealed class LecturesDuMenuPlusReseau : ILecturesDuMenuPlus
    {
        public string BaseUrl = MafiaCleanCity.AdresseDuBack.Url;

        public IEnumerator Revue(string jeton, Action<FlagReviewResponseDto> ok) =>
            new DailyReviewClient { BaseUrl = BaseUrl }.GetFlagReview(jeton, ok, Journal("flag-review"));

        public IEnumerator Pile(string jeton, Action<CarnetCourantDto> ok) =>
            new CarnetClient { BaseUrl = BaseUrl }.GetCarnetCourant(jeton, ok, Journal("cue-stack/current"));

        public IEnumerator Semaine(string jeton, Action<EtatData> ok) =>
            new CompressionClient { BaseUrl = BaseUrl }.LireEtat(jeton, ok, Journal("compression/state"));

        public IEnumerator Tableau(string jeton, Action<BoardData> ok) =>
            new CompressionClient { BaseUrl = BaseUrl }.LireTableau(jeton, ok, Journal("compression/board"));

        private static Action<long, string> Journal(string route) =>
            (code, message) => Debug.LogWarning($"[MenuPlus] {route} indisponible : {code} {message}");
    }

    public enum LisereDuMenu { Aucun, Or, Rouge }

    /// <summary>Ce qu'une rangée marquée ajoute à son nom. `Compteur` à 0 : pas de compteur.</summary>
    public sealed class MarqueDuMenuPlus
    {
        public string SousLigne;
        public int Compteur;
        public LisereDuMenu Lisere;
        public bool Decisions;   // la sous-ligne compte des décisions : sa fin se met en gras (`.objet small b`)
    }

    public static class MenuPlusAttentes
    {
        public const string IdRevue = "la_revue_du_jour", IdOrdres = "les_ordres_du_soir", IdSemaine = "la_semaine";

        /// <summary>Les rangées qui peuvent porter une sous-ligne : elles sont plus hautes dès le montage (§5 P3).</summary>
        public static bool EstMarquable(string idStable) => idStable == IdRevue || idStable == IdOrdres || idStable == IdSemaine;

        // ── la décision (§5 P2), pure : null = le menu n'affirme rien ───────────────────────────────────────────────────────

        public static MarqueDuMenuPlus Revue(FlagReviewResponseDto r)
        {
            if (r?.cards == null || r.routine_pending_count < 0) return null;
            int n = r.cards.Length, m = r.routine_pending_count;
            string routines = null;
            if (m > 0)
                routines = Libelle.Gabarit("plus.attend.n_routines_a_confirmer",
                    "{n, plural, one {# routine \u00E0 confirmer} other {# routines \u00E0 confirmer}}", N(m));
            if (n > 0)
            {
                string signalements = Libelle.Gabarit("plus.attend.n_signalements",
                    "{n, plural, one {# signalement} other {# signalements}}", N(n));
                if (routines != null) signalements += " · " + routines;
                return new MarqueDuMenuPlus { SousLigne = signalements, Compteur = n };
            }
            if (routines != null) return new MarqueDuMenuPlus { SousLigne = routines };
            return new MarqueDuMenuPlus { SousLigne = Libelle.Gabarit("plus.attend.rien_a_signaler", "rien \u00E0 signaler") };
        }

        public static MarqueDuMenuPlus Ordres(CarnetCourantDto pile)
        {
            if (pile?.slots == null) return null;   // corps sans `data` : JsonUtility rend un objet vide, sans `slots`
            if (string.IsNullOrEmpty(pile.state)) return AucunOrdre();   // pas de pile : `state` null, que JsonUtility rend ""
            if (pile.state == "committed" || pile.state == "executing")
                return new MarqueDuMenuPlus { SousLigne = Libelle.Gabarit("plus.attend.lances_en_cours", "lanc\u00E9s, en cours") };
            if (pile.state != "pending") return null;
            int n = pile.slots.Length;
            if (n == 0) return AucunOrdre();
            return new MarqueDuMenuPlus
            {
                SousLigne = Libelle.Gabarit("plus.attend.n_ordres_a_lancer",
                    "{n, plural, one {# ordre \u00E0 lancer} other {# ordres \u00E0 lancer}}", N(n)),
                Compteur = n,
            };
        }

        private static MarqueDuMenuPlus AucunOrdre() =>
            new MarqueDuMenuPlus { SousLigne = Libelle.Gabarit("plus.attend.aucun_ordre_prepare", "aucun ordre pr\u00E9par\u00E9") };

        /// <summary>`tableau` n'est lu que pendant une semaine `active` ; null (non lu) ou sans décision restante : le mot servi de la semaine.</summary>
        public static MarqueDuMenuPlus Semaine(EtatData etat, BoardData tableau)
        {
            if (etat == null) return null;
            if (etat.week_state == "none") return new MarqueDuMenuPlus { SousLigne = MotDeLaSemaine(etat.week_state) };
            if (etat.week_state == "warning")
            {
                string sous;
                if (etat.deferral_available)
                    sous = Libelle.Gabarit("plus.attend.semaine_reporter_ou_ouvrir", "la semaine s\u2019annonce\u00A0: reporter, ou ouvrir");
                else sous = MotDeLaSemaine(etat.week_state);
                return new MarqueDuMenuPlus { SousLigne = sous, Lisere = LisereDuMenu.Or };
            }
            if (etat.week_state != "active") return null;
            int n = tableau == null ? 0 : tableau.decisions_remaining;
            if (n <= 0) return new MarqueDuMenuPlus { SousLigne = MotDeLaSemaine(etat.week_state), Lisere = LisereDuMenu.Rouge };
            return new MarqueDuMenuPlus
            {
                SousLigne = Libelle.Gabarit("plus.attend.semaine_n_decisions",
                    "{n, plural, one {semaine en cours\u00A0: # d\u00E9cision restante} other {semaine en cours\u00A0: # d\u00E9cisions restantes}}", N(n)),
                Compteur = n,
                Lisere = LisereDuMenu.Rouge,
                Decisions = true,
            };
        }

        /// <summary>Le titre de la plaque de laiton (§5 P4) : « semaine en cours » sur une semaine `active` seulement.</summary>
        public static string TitreDeLaPlaque(string weekState)
        {
            if (weekState == "active")
                return Libelle.Gabarit("plus.plaque.le_bureau_semaine_en_cours", "Le Bureau \u2014 semaine en cours");
            return Libelle.Gabarit("plus.plaque.le_bureau", "Le Bureau \u2014 tout le reste");
        }

        private static string MotDeLaSemaine(string weekState) => MotsDesEnumeres.Dire(MotsDesEnumeres.Semaine, weekState);

        private static Dictionary<string, string> N(int n) =>
            new Dictionary<string, string> { { "n", n.ToString(CultureInfo.InvariantCulture) } };

        // ── l'orchestration ─────────────────────────────────────────────────────────────────────────────────────────────────

        /// <summary>Trois lectures ensemble ; chaque rangée se pose dès que la sienne est finie. Le tableau ne part que sur une semaine
        /// `active`, et la rangée de la semaine l'attend : jamais deux textes à la suite. `perime` : le menu qui a demandé n'est plus
        /// là — rien ne se pose, rien d'autre ne part.</summary>
        public static IEnumerator Lire(ILecturesDuMenuPlus lectures, string jeton, Func<bool> perime,
            Action<string, MarqueDuMenuPlus> poser, Action<string> titrer)
        {
            yield return SourceDeLaSuiteReseau.EnParallele(
                LireLaRevue(lectures, jeton, perime, poser),
                LireLesOrdres(lectures, jeton, perime, poser),
                LireLaSemaine(lectures, jeton, perime, poser, titrer));
        }

        private static IEnumerator LireLaRevue(ILecturesDuMenuPlus lectures, string jeton, Func<bool> perime,
            Action<string, MarqueDuMenuPlus> poser)
        {
            FlagReviewResponseDto revue = null;
            yield return Muet(lectures.Revue(jeton, r => revue = r), "flag-review");
            if (!perime()) poser(IdRevue, Revue(revue));
        }

        private static IEnumerator LireLesOrdres(ILecturesDuMenuPlus lectures, string jeton, Func<bool> perime,
            Action<string, MarqueDuMenuPlus> poser)
        {
            CarnetCourantDto pile = null;
            yield return Muet(lectures.Pile(jeton, p => pile = p), "cue-stack/current");
            if (!perime()) poser(IdOrdres, Ordres(pile));
        }

        private static IEnumerator LireLaSemaine(ILecturesDuMenuPlus lectures, string jeton, Func<bool> perime,
            Action<string, MarqueDuMenuPlus> poser, Action<string> titrer)
        {
            EtatData etat = null;
            yield return Muet(lectures.Semaine(jeton, e => etat = e), "compression/state");
            if (perime()) yield break;
            titrer(TitreDeLaPlaque(etat?.week_state));
            BoardData tableau = null;
            if (etat?.week_state == "active")
                yield return Muet(lectures.Tableau(jeton, t => tableau = t), "compression/board");
            if (!perime()) poser(IdSemaine, Semaine(etat, tableau));
        }

        /// <summary>Un corps illisible lève dans le client (`JsonUtility`) : sans cette garde, l'exception arrêterait les trois lectures
        /// et irait au journal en erreur. Les clients n'attendent que leur requête : rien d'imbriqué n'échappe à la garde.</summary>
        private static IEnumerator Muet(IEnumerator lecture, string route)
        {
            while (true)
            {
                bool encore;
                try { encore = lecture.MoveNext(); }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[MenuPlus] {route} illisible : {ex.Message}");
                    yield break;
                }
                if (!encore) yield break;
                yield return lecture.Current;
            }
        }
    }
}
