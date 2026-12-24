using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using MafiaCleanCity.I18n;
using MafiaCleanCity.Shell;
using MafiaCleanCity.Theme;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MafiaCleanCity.Operational.Lieutenant
{
    /// <summary>L'UNIQUE assembleur du script posté (design back 2026-12-22 §6.2) : on part du `script_source` SERVI, entier et verbatim —
    /// jamais des tranches par rangée, qui perdraient en silence les règles sans texte. Ajouter joint à la suite ; retirer ôte la tranche
    /// d'UNE rangée, et seulement si elle y est exactement une fois.</summary>
    public static class RegleSource
    {
        /// <summary>Null quand il n'y a RIEN de neuf (rien à ajouter, ou tout est déjà au script) : on ne poste pas. Une règle que le
        /// script porte déjà n'est jamais jointe : le back accepte le doublon, puis ne sert plus de tranche à aucune des deux jumelles.</summary>
        public static string Ajouter(string servi, string neuves)
        {
            var vues = new HashSet<string>(Regles(servi).Select(r => r.Signature));
            string[] ajouts = Regles(neuves).Where(r => vues.Add(r.Signature)).Select(r => r.Texte).ToArray();
            if (ajouts.Length == 0) return null;
            string ajout = string.Join("\n", ajouts);
            return string.IsNullOrWhiteSpace(servi) ? ajout : servi + "\n" + ajout;
        }

        /// <summary>Une signature par règle du script, dans l'ordre du script.</summary>
        public static string[] Signatures(string source) => Regles(source).Select(r => r.Signature).ToArray();

        /// <summary>Le script privé d'UNE des règles jumelles (la dernière) ; null quand il n'y en a pas au moins deux.</summary>
        public static string RetirerUneJumelle(string servi, string signature)
        {
            var jumelles = Regles(servi).Where(r => r.Signature == signature).ToList();
            if (jumelles.Count < 2) return null;
            var derniere = jumelles[jumelles.Count - 1];
            return servi.Remove(derniere.Debut, derniere.Texte.Length);
        }

        // Les jetons du lexeur du back (`dsl/parser.service.ts`), commentaires compris pour être sautés.
        private static readonly Regex Jeton =
            new Regex(@"//[^\n]*|\{\{.*?\}\}|-?[0-9]+(\.[0-9]*)?|[A-Za-z_][A-Za-z0-9_]*|<=|>=|!=|==|\S");

        /// <summary>Les règles d'un script, chacune avec ce que le back en retient : sans blancs ni commentaires, `==` lu `=`, les nombres
        /// par leur valeur, la zone de pair par défaut omise.</summary>
        private static List<(string Signature, string Texte, int Debut)> Regles(string source)
        {
            var res = new List<(string, string, int)>();
            var jetons = new List<string>();
            int debut = 0, fin = 0;
            void Clore()
            {
                if (jetons.Count > 0) res.Add((string.Join(" ", jetons).Replace(" @ same_zone", ""), source.Substring(debut, fin - debut), debut));
                jetons.Clear();
            }
            foreach (Match m in Jeton.Matches(source ?? string.Empty))
            {
                string j = m.Value;
                if (j.StartsWith("//", StringComparison.Ordinal)) continue;
                if (j == "WHEN") { Clore(); debut = m.Index; }
                else if (jetons.Count == 0) continue;
                if (j == "==") j = "=";
                else if (char.IsDigit(j[0]) || (j.Length > 1 && j[0] == '-'))
                    j = double.Parse(j, CultureInfo.InvariantCulture).ToString("R", CultureInfo.InvariantCulture);
                jetons.Add(j);
                fin = m.Index + m.Length;
            }
            Clore();
            return res;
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
        /// <summary>Crochet de test : une attache (relecture, envoi, relecture) est en cours — un second geste est ignoré.</summary>
        public bool GesteDeRegleEnCours => gesteDeRegleEnCours;

        /// <summary>L'UNIQUE site d'attache de l'écran : RELIT le lieutenant (une carte « ajouter la règle » résolue ailleurs serait sinon
        /// écrasée), assemble sur CE corps, poste, relit. Une relecture en échec ne poste RIEN. `assembler` rend null pour renoncer.
        /// Le joueur peut ouvrir un AUTRE lieutenant pendant l'aller-retour : `onAttache` et `onRefus` (ce que la fiche affirme) ne
        /// courent que si la fiche est encore celle du lieutenant visé ; `onPoste` (les règles quittent l'éditeur) court au succès, et
        /// aussi à l'échec quand la fiche a changé, sinon la règle de A partirait sur B.</summary>
        private IEnumerator PosterDepuisLeSourceServi(Func<LieutenantBands, string> assembler, Action onAttache,
            Action<long, DslDiagnostic[]> onRefus, Action onPoste = null, Action onRienDeNeuf = null)
        {
            if (gesteDeRegleEnCours) yield break;
            gesteDeRegleEnCours = true;
            try
            {
                string id = LastRecruitedId;
                refusDeLaPhrase = null;
                LieutenantBands servies = null;
                yield return client.GetBands(id, Token, b => servies = b,
                    (code, msg) => Debug.LogError($"[Lieutenant] attach re-read failed ({code}): {msg}"));
                if (Destroyed) yield break;
                if (servies == null)
                {
                    if (id != LastRecruitedId) onPoste?.Invoke();
                    DireLEchec(id, client.DernierePhraseDeRefus);
                    yield break;
                }

                string source = assembler(servies);
                if (source == null)
                {
                    onRienDeNeuf?.Invoke();
                    if (id == LastRecruitedId) yield return RefreshBands();
                    if (!Destroyed) yield return RafraichirBlocageRecrutement();   // un POST resté sans réponse a pu prendre la décision
                    yield break;
                }

                bool attache = false, sansReponse = false;
                yield return client.AttachScript(id, source, Token,
                    onAttached: () =>
                    {
                        if (Destroyed) return;
                        attache = true;
                        onPoste?.Invoke();
                        if (id == LastRecruitedId) onAttache?.Invoke();
                    },
                    onInvalid: (code, details, msg) =>
                    {
                        if (Destroyed) return;
                        sansReponse = code == 0;   // le POST a pu aboutir : seule la relecture le sait
                        Debug.LogError($"[Lieutenant] attach rejected ({code}): {msg}");
                        if (id == LastRecruitedId) onRefus?.Invoke(code, details);
                        else onPoste?.Invoke();
                    });

                // The POST is a network round-trip; bail before any further UI/coroutine if torn down by a teardown.
                if (Destroyed) yield break;
                if ((attache || sansReponse) && id == LastRecruitedId) yield return RefreshBands();
                // Sans réponse, mais la relecture porte le script posté : c'est pris, l'échec annoncé serait faux.
                if (!Destroyed && sansReponse && id == LastRecruitedId && bandesDe == id && CurrentBands?.script_source == source)
                {
                    refusDeLaPhrase = null;
                    onPoste?.Invoke();
                    onAttache?.Invoke();
                    RendreLaFeuille();
                }
                if (!Destroyed) yield return RafraichirBlocageRecrutement();   // TD-878 : la décision du jour a pu partir (ou le 409 le dit)
            }
            finally { gesteDeRegleEnCours = false; }
        }

        /// <summary>Un échec se dit DANS la feuille (le texte du panneau de recrutement est replié), et sur la seule fiche visée.</summary>
        private void DireLEchec(string id, string phraseServie)
        {
            if (id != LastRecruitedId) return;
            refusDeLaPhrase = phraseServie ?? Libelle.Gabarit("famille.ecran.echec_de_la_decision", "Échec de la décision.");
            SetOutcome(refusDeLaPhrase, AccentSevere);
            RendreLaFeuille();
        }

        private void RetirerDeLEditeur(List<RuleRow> postees)
        {
            rules.RemoveAll(postees.Contains);
            if (!Destroyed) RenderRuleRows();
        }

        // ==================================================================== ⑧ LA FEUILLE « écrire une règle » (design §4-§5)
        // Montée dans la fiche. Trois blocs : les avertissements, la phrase à attacher, « Ce qu'il fera ». Aucun mot de situation ni de geste
        // n'est écrit ici : ils viennent tous du `rule_vocabulary` servi (références `….label_key`). Les mots de l'écran passent par
        // `Libelle.Gabarit` en clair (et non par un helper) : `garde-population-cles.py` ne suit un helper que dans SON fichier.

        /// <summary>`maxRulesPerScript` du back (`dsl-tunables.ts:49`) : au-delà, l'attache prend un 422.</summary>
        public const int ReglesMax = 20;

        private RectTransform regleSection;
        private string bandesDe;          // le lieutenant dont `CurrentBands` est la lecture (un autre ⇒ rien à montrer)
        private string feuillePour;       // le lieutenant de l'état ci-dessous
        private int choixPrincipal;
        private readonly HashSet<string> optionsCochees = new HashSet<string>();
        private bool composeurOuvert, modeAvance, rosterLu, feuilleDemandee, personne, defilerVersLaFeuille;
        private string refusDeLaPhrase;
        private string retraitASaisir;    // la clé de la rangée dont la saisie de retrait est ouverte (null : aucune)
        private Func<string, string> oterASaisir;   // ce que cette saisie ôte du script relu
        private bool saisieDeRetraitAActiver;
        private Retour_ retour;           // l'état B : ce qui vient d'être pris

        private sealed class Retour_
        {
            public List<string> Phrases = new List<string>();   // vide après un retrait
            public bool Premiere;
        }

        /// <summary>Crochet de test : la feuille est-elle montée ?</summary>
        public bool FeuilleDeRegleVisible => regleSection != null && regleSection.gameObject.activeSelf;

        /// <summary>L'Accueil (« Écrire une règle ») : ouvrir la fiche du premier lieutenant sans règle QUI A des mots.</summary>
        public void OuvrirLaFeuilleDeRegle()
        {
            feuilleDemandee = true;
            if (rosterLu) StartCoroutine(ChoisirLaFiche());
        }

        private IEnumerator ChoisirLaFiche()
        {
            feuilleDemandee = false;
            if (CurrentRoster.Length == 0) { personne = true; RendreLaFeuille(); yield break; }
            // L'ordre du roster ne départage pas les deux recrues du kit : on prend la première qui a des mots, pas la première tout court.
            foreach (RosterRow ligne in CurrentRoster.Where(r => r.rule_count_band == "NONE").ToArray())
            {
                LieutenantBands b = null;
                yield return client.GetBands(ligne.lieutenant_id, Token, x => b = x,
                    (code, msg) => Debug.LogWarning($"[Lieutenant] rule sheet pick failed ({code}): {msg}"));
                if (Destroyed || !string.IsNullOrEmpty(LastRecruitedId)) yield break;   // le joueur a ouvert quelqu'un entre-temps
                if (b?.rule_vocabulary?.situations == null || b.rule_vocabulary.situations.Length == 0) continue;
                defilerVersLaFeuille = true;
                OpenLieutenant(ligne.lieutenant_id);
                yield break;
            }
        }

        private void ConstruireLaFeuille(Transform parent)
        {
            GameObject section = NewUI("RegleSection", parent);
            VerticalLayoutGroup v = section.AddComponent<VerticalLayoutGroup>();
            v.spacing = 8;
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            AddLayoutElement(section, flexibleHeight: 0);
            regleSection = (RectTransform)section.transform;
            section.SetActive(false);
        }

        private RegleVocabulaireDto VocabulaireCourant =>
            !string.IsNullOrEmpty(LastRecruitedId) && bandesDe == LastRecruitedId ? CurrentBands?.rule_vocabulary : null;

        private static bool AvecMots(RegleVocabulaireDto v) =>
            v?.situations != null && v.situations.Length > 0 && !string.IsNullOrEmpty(v.phrase_key) && Libelle.EstServie(v.phrase_key);

        private static RegleRangeeDto[] Rangees(RegleVocabulaireDto v) => v?.rules ?? Array.Empty<RegleRangeeDto>();

        private void RendreLaFeuille()
        {
            if (Destroyed || regleSection == null) return;
            if (feuillePour != LastRecruitedId)
            {
                feuillePour = LastRecruitedId;
                choixPrincipal = 0;
                optionsCochees.Clear();
                composeurOuvert = modeAvance = false;
                retour = null;
                refusDeLaPhrase = null;
                retraitASaisir = null;
            }
            ViderLaFeuille();

            if (personne && string.IsNullOrEmpty(LastRecruitedId))
            {
                regleSection.gameObject.SetActive(true);
                Ecrire(regleSection, "RegleVide", Libelle.Gabarit("regle.vide.personne_a_qui_parler", "Personne n\u2019est encore en délégation."), 15, TextPrimary);
                return;
            }

            RegleVocabulaireDto voc = VocabulaireCourant;
            bool mots = AvecMots(voc);
            MajVisibiliteDeLEditeur(mots);
            RegleRangeeDto[] rangees = Rangees(voc);
            regleSection.gameObject.SetActive(mots || rangees.Length > 0 || !string.IsNullOrEmpty(refusDeLaPhrase));
            if (!regleSection.gameObject.activeSelf) return;

            // Les rangées que la prochaine attache PERD, nommées AVANT tout geste (feuille comme éditeur avancé).
            for (int i = 0; i < rangees.Length; i++)
                if (rangees[i].kind == "ORPHELINE")
                    Ecrire(regleSection, "RegleAvertissement", Libelle.Gabarit("regle.avertissement.consigne_sans_texte",
                        "La consigne n°{n} n\u2019a pas de texte\u00A0: l\u2019attacher la supprimera.", Numero(i)), 13, AccentSevere);

            // Après le retrait de la DERNIÈRE règle, la confirmation reste et le composeur revient avec elle.
            bool retraitDeLaDerniere = retour != null && retour.Phrases.Count == 0 && rangees.Length == 0;
            bool compose = mots && (retour == null || retraitDeLaDerniere) && (rangees.Length == 0 || composeurOuvert);
            if (retour != null) RendreLeRetour();
            if (compose) RendreLeComposeur(voc, rangees);
            if (!string.IsNullOrEmpty(refusDeLaPhrase)) Ecrire(regleSection, "RegleRefus", refusDeLaPhrase, 13, AccentSevere);
            if (rangees.Length > 0) RendreLaListe(voc, rangees);
            if (mots)
            {
                if (!compose && rangees.Length > 0 && Offres(voc).Any())
                {
                    Button plus = Geste(regleSection, "feuille_ajouter", Libelle.Gabarit("regle.action.ajouter_une_regle", "+ Ajouter une règle"),
                        () => { composeurOuvert = true; retour = null; RendreLaFeuille(); });
                    GriserBouton(plus, BudgetStructurelDepense || rangees.Length >= ReglesMax);
                }
                Ecrire(regleSection, "RegleSuite", Libelle.Gabarit("regle.suite.d_autres_mots_plus_tard", "D\u2019autres mots s\u2019ouvrent plus tard."), 13,
                    DesignTokens.Current.onSurfaceSecondaryAlt);
                Geste(regleSection, "feuille_avancee", Libelle.Gabarit("regle.action.ecrire_une_regle_avancee", "Écrire une règle avancée"),
                    () => { modeAvance = !modeAvance; RendreLaFeuille(); });
            }
            if (BudgetStructurelDepense && (compose || rangees.Length > 0))
                Ecrire(regleSection, "RegleBlocage", PhraseDeBlocage(BlocageRecrutement.BudgetDepense), 13, AccentModerate);

            if (defilerVersLaFeuille) { defilerVersLaFeuille = false; StartCoroutine(DefilerVersLaFeuille()); }
        }

        private static Dictionary<string, string> Numero(int i) =>
            new Dictionary<string, string> { { "n", (i + 1).ToString() } };

        /// <summary>Sur le chemin joueur, l'éditeur, le script brut et « Rafraîchir » sont rangés derrière « Écrire une règle avancée ».
        /// Sans mots (autre métier, back d'avant le lot), l'écran reste celui d'avant.</summary>
        private void MajVisibiliteDeLEditeur(bool mots)
        {
            bool avance = !mots || modeAvance;
            if (builderSection != null) builderSection.gameObject.SetActive(avance || ModeOrdre);   // l'ordre permanent vit dans l'éditeur
            if (refreshButton != null) refreshButton.gameObject.SetActive(avance);
            if (scriptSourceText != null)
            {
                scriptSourceText.gameObject.SetActive(avance);
                int i = scriptSourceText.transform.GetSiblingIndex();
                if (i > 0) scriptSourceText.transform.parent.GetChild(i - 1).gameObject.SetActive(avance);   // son intertitre
            }
        }

        // ----- la phrase

        private struct Offre { public RegleSituationDto Situation; public RegleGesteDto Geste; }

        /// <summary>Les paires servies que le script ne porte pas déjà, dans l'ordre servi.</summary>
        private static List<Offre> Offres(RegleVocabulaireDto v)
        {
            var res = new List<Offre>();
            foreach (RegleSituationDto s in v.situations)
            {
                if (Rangees(v).Any(r => r.kind == "PHRASE" && r.situation_key == s.key)) continue;
                RegleGesteDto g = (v.gestes ?? Array.Empty<RegleGesteDto>())
                    .FirstOrDefault(x => x.situations != null && x.situations.Contains(s.key));
                if (g != null) res.Add(new Offre { Situation = s, Geste = g });
            }
            return res;
        }

        private Offre? Principale(RegleVocabulaireDto v)
        {
            List<Offre> p = Offres(v).Where(o => string.IsNullOrEmpty(o.Situation.requires_geste)).ToList();
            return p.Count == 0 ? (Offre?)null : p[choixPrincipal % p.Count];
        }

        /// <summary>Une option (« Et quand… ») ne se coche que si le geste qu'elle suppose est au brouillon ou déjà attaché.</summary>
        private static bool Satisfaite(string requis, Offre? principale, RegleRangeeDto[] rangees) =>
            principale?.Geste.key == requis || rangees.Any(r => r.geste_key == requis);

        private List<Offre> ARattacher(RegleVocabulaireDto v)
        {
            Offre? p = Principale(v);
            var res = new List<Offre>();
            if (p != null) res.Add(p.Value);
            foreach (Offre o in Offres(v))
                if (!string.IsNullOrEmpty(o.Situation.requires_geste) && optionsCochees.Contains(o.Situation.key)
                    && Satisfaite(o.Situation.requires_geste, p, Rangees(v)))
                    res.Add(o);
            return res;
        }

        private static string Phrase(RegleVocabulaireDto v, RegleSituationDto s, RegleGesteDto g) =>
            I18nCatalog.Traduire(v.phrase_key, new Dictionary<string, string>
            {
                { "situation", I18nCatalog.Traduire(s.label_key) },
                { "geste", I18nCatalog.Traduire(g.label_key) },
            });

        /// <summary>La phrase d'option : la réplique servie « Et quand… » de cette situation quand elle existe, sinon le gabarit.</summary>
        private static string PhraseDOption(RegleVocabulaireDto v, Offre o)
        {
            string label = o.Situation.label_key ?? string.Empty;
            string cle = "regle.frein." + "et_quand_" + label.Substring(label.LastIndexOf('.') + 1);
            string phrase = Phrase(v, o.Situation, o.Geste);
            return Libelle.EstServie(cle) ? Libelle.Gabarit(cle, phrase) : phrase;
        }

        private void RendreLeComposeur(RegleVocabulaireDto v, RegleRangeeDto[] rangees)
        {
            List<Offre> offres = Offres(v);
            if (offres.Count == 0) return;
            TextMeshProUGUI titre = Ecrire(regleSection, "RegleTitre",
                Libelle.Gabarit("regle.titre.une_regle_en_une_phrase", "Une règle, en une phrase"), 15, DesignTokens.Current.onSurfaceSecondaryAlt);
            titre.fontStyle = FontStyles.Bold | FontStyles.UpperCase;

            Offre? principale = Principale(v);
            if (principale != null) RendreLaPhrase(v, principale.Value, offres.Count(o => string.IsNullOrEmpty(o.Situation.requires_geste)) > 1);

            foreach (Offre o in offres.Where(x => !string.IsNullOrEmpty(x.Situation.requires_geste)))
            {
                string cle = o.Situation.key;
                bool possible = Satisfaite(o.Situation.requires_geste, principale, rangees);
                Button b = Geste(regleSection, "feuille_option_" + cle, PhraseDOption(v, o), () =>
                {
                    if (!optionsCochees.Remove(cle)) optionsCochees.Add(cle);
                    RendreLaFeuille();
                });
                Case(b, possible && optionsCochees.Contains(cle));
                GriserBouton(b, !possible);
            }

            int n = ARattacher(v).Count;
            Button attacher = Geste(regleSection, "feuille_attacher",
                Libelle.Gabarit("regle.action.attacher", "Attacher") + " — "
                    + Libelle.Gabarit("regle.action.attacher_sous_titre", "votre décision du jour"),
                () => StartCoroutine(AttacherLaPhrase()));
            GriserBouton(attacher, n == 0 || BudgetStructurelDepense || rangees.Length + n > ReglesMax);
        }

        /// <summary>Le gabarit servi, découpé autour de ses deux jetons : une rangée par moitié, la ponctuation reste contre la sienne.</summary>
        private void RendreLaPhrase(RegleVocabulaireDto v, Offre o, bool choisir)
        {
            string motif = I18nCatalog.Traduire(v.phrase_key,
                new Dictionary<string, string> { { "situation", "{situation}" }, { "geste", "{geste}" } });
            string[] bouts = Regex.Split(motif, @"(\{situation\}|\{geste\})");
            for (int i = 1; i < bouts.Length; i += 2)
            {
                bool situation = bouts[i] == "{situation}";
                string nomRang = "RegleAlors", nomGeste = "feuille_geste", nomBoite = "RegleGeste";
                if (situation) { nomRang = "RegleQuand"; nomGeste = "feuille_situation"; nomBoite = "RegleSituation"; }
                GameObject rang = NewUI(nomRang, regleSection);
                HorizontalLayoutGroup h = rang.AddComponent<HorizontalLayoutGroup>();
                h.spacing = 6;
                h.childControlWidth = true;
                h.childControlHeight = true;
                h.childForceExpandWidth = false;
                h.childForceExpandHeight = true;
                AddLayoutElement(rang, minHeight: 44, flexibleHeight: 0);

                if (i == 1 && bouts[0].Trim().Length > 0) Ecrire(rang.transform, "RegleLien", bouts[0].Trim(), 15, TextPrimary);
                string mot = I18nCatalog.Traduire(o.Geste.label_key);
                if (situation) mot = I18nCatalog.Traduire(o.Situation.label_key);
                GameObject boite;
                if (choisir)
                    boite = Geste(rang.transform, nomGeste, mot,
                        () => { choixPrincipal++; optionsCochees.Clear(); RendreLaFeuille(); }).gameObject;
                else
                {
                    boite = NewUI(nomBoite, rang.transform);
                    Image fond = boite.AddComponent<Image>();
                    fond.color = DesignTokens.Current.surfaceRaised;
                    fond.raycastTarget = false;
                    AddLayoutElement(boite, minHeight: 44);
                    TextMeshProUGUI t = NewText("Mot", boite.transform, mot, 15, TextAlignmentOptions.Center);
                    t.textWrappingMode = TextWrappingModes.Normal;
                    Stretch((RectTransform)t.transform, new Vector2(8, 2), new Vector2(-8, -2));
                }
                boite.GetComponent<LayoutElement>().flexibleWidth = 1;
                if (bouts[i + 1].Trim().Length > 0) Ecrire(rang.transform, "RegleLien", bouts[i + 1].Trim(), 15, TextPrimary);
            }
        }

        /// <summary>Attache la phrase composée (et les options cochées) en UN attachement. PUBLIC : la garde le pilote.</summary>
        public IEnumerator AttacherLaPhrase()
        {
            RegleVocabulaireDto v = VocabulaireCourant;
            if (!AvecMots(v) || BudgetStructurelDepense) yield break;
            List<Offre> offres = ARattacher(v);
            if (offres.Count == 0) yield break;
            string neuves = RuleModel.SerializeRules(offres.Select(o => new RuleRow(
                o.Situation.trigger_kind, o.Situation.key, o.Situation.comparator, o.Situation.value, o.Geste.key, o.Geste.priority)).ToList());
            var pris = new Retour_ { Phrases = offres.Select(o => Phrase(v, o.Situation, o.Geste)).ToList() };
            string id = LastRecruitedId;

            yield return PosterDepuisLeSourceServi(
                servies =>
                {
                    pris.Premiere = string.IsNullOrWhiteSpace(servies.script_source);   // premier script : aucune fenêtre de reprise (§5.1)
                    return RegleSource.Ajouter(servies.script_source, neuves);
                },
                onAttache: () => { retour = pris; composeurOuvert = false; optionsCochees.Clear(); },
                onRefus: (code, details) => DireLEchec(id, code == 422
                    ? Libelle.Gabarit("regle.refus.cette_phrase_ne_se_dit_pas_encore", "Cette phrase ne se dit pas encore.")
                    : client.DernierePhraseDeRefus));
        }

        private void RendreLeRetour()
        {
            Ecrire(regleSection, "RegleRetour", Libelle.Gabarit("regle.retour.c_est_pris", "C\u2019est pris."), 17, TextPrimary);
            foreach (string phrase in retour.Phrases) Ecrire(regleSection, "RegleRetourPhrase", phrase, 15, TextPrimary);
            // Un script vidé reste « valide » au back : la fenêtre de reprise s'ouvre quand même, et seul l'état SERVI le dit.
            bool deSuite = retour.Premiere && CurrentBands?.op_state_band != "SETTLING";
            Ecrire(regleSection, "RegleRetourQuand", deSuite
                ? Libelle.Gabarit("regle.retour.il_s_y_tient_a_partir_de_maintenant", "Il s\u2019y tient à partir de maintenant.")
                : Libelle.Gabarit("regle.retour.il_reprend_ses_marques", "Il reprend ses marques, puis s\u2019y tient."), 13,
                DesignTokens.Current.onSurfaceSecondaryAlt);
            if (retour.Phrases.Count > 0)
                Ecrire(regleSection, "RegleRetourMatiere",
                    Libelle.Gabarit("regle.retour.tant_qu_il_a_de_la_matiere", "Il cuira tant qu\u2019il a de la matière."), 13,
                    DesignTokens.Current.onSurfaceSecondaryAlt);
        }

        // ----- « Ce qu'il fera »

        private void RendreLaListe(RegleVocabulaireDto v, RegleRangeeDto[] rangees)
        {
            Ecrire(regleSection, "RegleListeTitre", Libelle.Gabarit("regle.liste.ce_qu_il_fera", "Ce qu\u2019il fera"), 15,
                DesignTokens.Current.onSurfaceSecondaryAlt).fontStyle = FontStyles.Bold | FontStyles.UpperCase;
            // Les rangées suivent l'ordre du script : rangée i = règle i, tant qu'aucune n'est sans règle prouvée et que le compte y est.
            // C'est la seule prise sur deux jumelles déjà stockées, à qui le back ne sert aucune tranche.
            string[] signatures = RegleSource.Signatures(CurrentBands.script_source);
            bool alignees = signatures.Length == rangees.Length && rangees.All(x => x.kind == "PHRASE" || x.kind == "AVANCEE");
            for (int i = 0; i < rangees.Length; i++)
            {
                RegleRangeeDto r = rangees[i];
                GameObject rang = NewUI("RegleRangee", regleSection);
                VerticalLayoutGroup vl = rang.AddComponent<VerticalLayoutGroup>();
                vl.spacing = 2;
                vl.childControlWidth = true;
                vl.childControlHeight = true;
                vl.childForceExpandWidth = true;
                vl.childForceExpandHeight = false;
                AddLayoutElement(rang, minHeight: 44, flexibleHeight: 0);

                RegleSituationDto s = r.kind == "PHRASE" ? v.situations?.FirstOrDefault(x => x.key == r.situation_key) : null;
                RegleGesteDto g = r.kind == "PHRASE" ? v.gestes?.FirstOrDefault(x => x.key == r.geste_key) : null;
                if (s != null && g != null && !string.IsNullOrEmpty(v.phrase_key))
                    Ecrire(rang.transform, "RegleTexte", (i + 1) + ". " + Phrase(v, s, g), 15, TextPrimary);
                else if (!string.IsNullOrEmpty(r.source_text))
                {
                    Ecrire(rang.transform, "RegleTexte", (i + 1) + ". " + Libelle.Gabarit("regle.liste.regle_avancee", "Règle avancée"), 15, TextPrimary);
                    Ecrire(rang.transform, "RegleScript", r.source_text, 13, DesignTokens.Current.onSurfaceSecondaryAlt).richText = false;
                }
                else
                    Ecrire(rang.transform, "RegleTexte", Libelle.Gabarit("regle.liste.ligne_non_lisible",
                        "Consigne n°{n} — texte non lisible ici.", Numero(i)), 15, LockedDim);

                // « Retirer » : appui long, et seulement quand on sait QUELLE ligne ôter.
                string cle = r.source_text, signature = alignees ? signatures[i] : null;
                Func<string, string> oter = servi => RegleSource.Retirer(servi, r.source_text);
                if (string.IsNullOrEmpty(cle) && signature != null && signatures.Count(x => x == signature) > 1)
                {
                    cle = "jumelle " + i;
                    oter = servi => RegleSource.RetirerUneJumelle(servi, signature);
                }
                bool offert = !BudgetStructurelDepense && oter(CurrentBands.script_source) != null;
                Button b = Geste(rang.transform, "feuille_retirer_" + i, Libelle.Gabarit("regle.action.retirer", "Retirer"), () => { });
                GriserBouton(b, !offert);
                if (!offert) continue;
                LongPressButton appui = b.gameObject.AddComponent<LongPressButton>();
                appui.OnLongPressCompleted += () => StartCoroutine(RetirerDuScript(oter));
                // Canon (global_conventions_core.md:135-138) : l'alternative par saisie est obligatoire, un appui court ne retire jamais.
                appui.OnShortTap += () => RevelerLeRetraitParSaisie(cle);
                if (retraitASaisir != cle) continue;
                oterASaisir = oter;
                RendreLaSaisieDeRetrait(rang.transform, cle);
            }
        }

        /// <summary>Le mot-clé : le libellé MÊME du geste, en capitales, dans la langue de l'interface.</summary>
        public static string MotCleDeRetrait => Libelle.Gabarit("regle.action.retirer", "Retirer").ToUpperInvariant();

        private void RevelerLeRetraitParSaisie(string tranche)
        {
            retraitASaisir = retraitASaisir == tranche ? null : tranche;   // un second appui court la referme
            saisieDeRetraitAActiver = retraitASaisir != null;
            RendreLaFeuille();
        }

        private void RendreLaSaisieDeRetrait(Transform rang, string tranche)
        {
            GameObject go = NewUI("RegleSaisieDeRetrait", rang);
            go.AddComponent<CanvasRenderer>();
            Image fond = go.AddComponent<Image>();
            fond.color = DesignTokens.Current.lieutenantMutedDeep;
            AddLayoutElement(go, minHeight: 44, flexibleHeight: 0);
            go.AddComponent<RectMask2D>();
            TextMeshProUGUI texte = NewText("Texte", go.transform, string.Empty, 15, TextAlignmentOptions.Left);
            texte.richText = false;
            Stretch(texte.rectTransform, new Vector2(10, 2), new Vector2(-10, -2));
            TextMeshProUGUI invite = NewText("Invite", go.transform, Libelle.Gabarit("accueil.carte.tapez_mot", "tapez {mot}",
                new Dictionary<string, string> { { "mot", MotCleDeRetrait } }), 15, TextAlignmentOptions.Left);
            invite.color = DesignTokens.Current.onSurfaceSecondaryAlt;
            invite.fontStyle = FontStyles.Italic;
            Stretch(invite.rectTransform, new Vector2(10, 2), new Vector2(-10, -2));
            TMP_InputField champ = go.AddComponent<TMP_InputField>();
            champ.targetGraphic = fond;
            champ.textViewport = (RectTransform)go.transform;
            champ.textComponent = texte;
            champ.placeholder = invite;
            champ.lineType = TMP_InputField.LineType.SingleLine;
            champ.onSubmit.AddListener(mot => ConfirmerLeRetraitParSaisie(tranche, mot));
            if (saisieDeRetraitAActiver) champ.ActivateInputField();
            saisieDeRetraitAActiver = false;
        }

        /// <summary>L'alternative par saisie : le mot exact (casse et blancs ignorés) retire, par le MÊME chemin que l'appui long ;
        /// tout autre mot ne retire rien. Rend vrai si le retrait est demandé. PUBLIC : la garde le pilote.</summary>
        public bool ConfirmerLeRetraitParSaisie(string tranche, string mot)
        {
            if (retraitASaisir != tranche || BudgetStructurelDepense) return false;
            if (!string.Equals((mot ?? "").Trim(), MotCleDeRetrait, StringComparison.OrdinalIgnoreCase)) return false;
            retraitASaisir = null;
            Func<string, string> oter = oterASaisir;
            RendreLaFeuille();
            StartCoroutine(RetirerDuScript(oter));
            return true;
        }

        /// <summary>Retire la règle dont le script porte `tranche` : le script RELU, privé d'elle. PUBLIC : la garde le pilote.</summary>
        public IEnumerator RetirerLaRegle(string tranche) => RetirerDuScript(servi => RegleSource.Retirer(servi, tranche));

        private IEnumerator RetirerDuScript(Func<string, string> oter)
        {
            if (BudgetStructurelDepense) yield break;
            string id = LastRecruitedId;
            yield return PosterDepuisLeSourceServi(
                servies => oter(servies.script_source),
                onAttache: () => { retour = new Retour_(); composeurOuvert = false; },
                onRefus: (code, details) => DireLEchec(id, client.DernierePhraseDeRefus));
        }

        // ----- briques

        private TextMeshProUGUI Ecrire(Transform parent, string nom, string texte, int taille, Color couleur)
        {
            TextMeshProUGUI t = NewText(nom, parent, texte, taille, TextAlignmentOptions.Left);
            t.color = couleur;
            t.textWrappingMode = TextWrappingModes.Normal;
            t.overflowMode = TextOverflowModes.Overflow;
            AddLayoutElement(t.gameObject, minHeight: 18, flexibleHeight: 0);
            return t;
        }

        private Button Geste(Transform parent, string id, string libelle, UnityEngine.Events.UnityAction action)
        {
            Button b = AddActionButton(parent, id, libelle, action);
            b.GetComponent<LayoutElement>().minHeight = 44;
            TextMeshProUGUI l = b.GetComponentInChildren<TextMeshProUGUI>();
            l.textWrappingMode = TextWrappingModes.Normal;
            return b;
        }

        /// <summary>La case d'une option : un carré dessiné (aucun glyphe de police), plein quand elle est cochée.</summary>
        private static void Case(Button b, bool cochee)
        {
            GameObject cadre = NewUI("Case", b.transform);
            Image fond = cadre.AddComponent<Image>();
            fond.color = DesignTokens.Current.onSurfaceSecondaryAlt;
            fond.raycastTarget = false;
            RectTransform rt = (RectTransform)cadre.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 0.5f);
            rt.anchoredPosition = new Vector2(10f, 0f);
            rt.sizeDelta = new Vector2(18f, 18f);
            GameObject dedans = NewUI("Vide", cadre.transform);
            if (cochee) dedans.name = "Cochee";
            Image im = dedans.AddComponent<Image>();
            im.color = cochee ? TextPrimary : DesignTokens.Current.surfaceRaised;
            im.raycastTarget = false;
            Stretch((RectTransform)dedans.transform, new Vector2(3, 3), new Vector2(-3, -3));
            RectTransform label = (RectTransform)b.GetComponentInChildren<TextMeshProUGUI>().transform;
            Stretch(label, new Vector2(36, 2), new Vector2(-8, -2));
        }

        private void ViderLaFeuille()
        {
            for (int i = regleSection.childCount - 1; i >= 0; i--)
            {
                GameObject enfant = regleSection.GetChild(i).gameObject;
                foreach (TextMeshProUGUI t in enfant.GetComponentsInChildren<TextMeshProUGUI>(true))
                    if (textComponents.Remove(t)) renderedTexts.Remove(t.text);
                enfant.SetActive(false);   // `Destroy` est différé : rien ne doit lire l'ancienne feuille d'ici là
                Destroy(enfant);
            }
        }

        private IEnumerator DefilerVersLaFeuille()
        {
            yield return null;   // le temps d'une mise en page
            ScrollRect sr = defilementFeuille;
            if (Destroyed || sr == null || sr.content == null || !FeuilleDeRegleVisible) yield break;
            Canvas.ForceUpdateCanvases();
            RectTransform vue = sr.viewport != null ? sr.viewport : (RectTransform)sr.transform;
            float course = sr.content.rect.height - vue.rect.height;
            if (course <= 0f) yield break;
            var coins = new Vector3[4];
            regleSection.GetWorldCorners(coins);
            float depuisLeHaut = sr.content.rect.yMax - sr.content.InverseTransformPoint(coins[1]).y;
            sr.verticalNormalizedPosition = Mathf.Clamp01(1f - depuisLeHaut / course);
        }
    }
}
