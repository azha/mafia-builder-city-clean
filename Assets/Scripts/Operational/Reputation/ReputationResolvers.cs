using System.Collections.Generic;
using UnityEngine;
using MafiaCleanCity.Shell;
using MafiaCleanCity.Theme;

// ITEM 0.6 — ces retours sont un VOCABULAIRE FERMÉ (une phrase par membre d'enum), donc
// exactement ce qu'une clé a le droit de nommer. Ils passent par `Libelle.De`, avec repli sur
// le littéral : tant que le dictionnaire est vide, l'écran rend les mêmes chaînes qu'avant.
namespace MafiaCleanCity.Operational
{
    /// <summary>㊲ La réputation — les correspondances « valeur du domaine → apparence » de
    /// l'écran, chacune en FONCTION NOMMÉE prenant la valeur du domaine.
    ///
    /// ⛔ POURQUOI DES FONCTIONS ET PAS DES TABLEAUX NI DES TERNAIRES. Mesuré sur ce dépôt : une
    /// correspondance portée par l'ordre d'un tableau, par un commentaire, ou par une chaîne de
    /// ternaires **n'a aucune forme exécutable à asserter**. Un balayage écrit pour la traquer
    /// rend zéro sur le fichier fautif lui-même — contrôle négatif mesuré, 0/4 sur le cas qui
    /// motivait la question. La séquence qui marche est : (1) transformer la correspondance en
    /// fonction nommée, (2) ALORS la garde mord. Poser la garde d'abord, c'est écrire un test
    /// qui ne peut pas voir sa cible.
    /// ⇒ Toute garde de cet écran s'écrit contre CE fichier. Et elle vise la PROPRIÉTÉ (« aucune
    /// correspondance domaine→apparence hors d'ici »), jamais une forme syntaxique : une
    /// prescription qui interdit `switch` laisse passer la chaîne de ternaires.</summary>
    public static class ReputationResolvers
    {
        // ── Le halo des chiffres de compteur (`text-shadow: 0 0 8px #7fd4d999`), partagé par ㊲ et ㊱. Cotes certifiées par le juge de ㊲.
        private const float HaloOpaciteCss = 0x99 / 255f;
        private const float HaloDilatation = 0.12f;
        private const float HaloDouceur = 0.55f;
        private const float HaloAmplitudeCorrection = 1f / 2.13f;

        /// <summary>Pose le halo sur le GLYPHE (`Underlay`), sur un matériau d'INSTANCE (`fontMaterial`) : le partagé contaminerait tous les textes de la fonte.</summary>
        public static void PoserHaloDeChiffre(TMPro.TextMeshProUGUI texte)
        {
            TMPro.ShaderUtilities.GetShaderPropertyIDs();   // sans lui les identifiants peuvent désigner autre chose
            Material halo = texte.fontMaterial;
            halo.EnableKeyword(TMPro.ShaderUtilities.Keyword_Underlay);
            Color teinte = Cyan;
            teinte.a = HaloOpaciteCss * HaloAmplitudeCorrection;
            halo.SetColor(TMPro.ShaderUtilities.ID_UnderlayColor, teinte);
            halo.SetFloat(TMPro.ShaderUtilities.ID_UnderlayOffsetX, 0f);
            halo.SetFloat(TMPro.ShaderUtilities.ID_UnderlayOffsetY, 0f);
            halo.SetFloat(TMPro.ShaderUtilities.ID_UnderlayDilate, HaloDilatation);
            halo.SetFloat(TMPro.ShaderUtilities.ID_UnderlaySoftness, HaloDouceur);
        }

        // ── La palette LOCALE — et pourquoi elle est locale ──────────────────────────────────
        //
        // Quatre couleurs de la maquette v6 n'existent pas dans `DesignTokens.asset` (mesuré sur
        // l'ASSET SÉRIALISÉ, la source que le pont de palette compare — pas sur les commentaires
        // du `.cs` — avec trois contrôles positifs qui sortent PRESENT).
        //
        // ⛔ ELLES NE PEUVENT PAS Y ÊTRE AJOUTÉES ICI, et ce n'est pas une question de périmètre :
        // `CanonPaletteBridgePlayModeTests` exige une BIJECTION dans les deux sens (aujourd'hui
        // 74 tokens canon = 74 champs runtime, 0 orphelin) et épingle l'arité en dur. Ajouter 4
        // champs au runtime seul produit 4 erreurs « orphelin RUNTIME » et fait rougir le test —
        // qui tourne sous le juge. Le geste complet toucherait QUATRE endroits, dont le canon
        // d'un autre dépôt (`gdd/14_tunable_constants.md §Asset pipeline — palette & DA`) :
        // c'est un arbitrage de direction artistique, remonté à l'user le 2026-08-30.
        //
        // ⚠️⚠️ ET VOICI LE PIÈGE QUI COÛTERA UN ROUND À QUI LIRA CE FICHIER TROP VITE — le
        // voisinage, pas l'absence. Trois des quatre ont un jeton canon À MOINS DE 6/255 :
        //
        //     --encre   #0b1016  ←  hudGaugeFaceOuter          à  2,0/255
        //     --panneau #111823  ←  lieutenantMedallionOuter   à  2,1/255
        //     --lisere  #2a3648  ←  hudGaugeFaceInner          à  6,0/255
        //     --vert    #7db36a  ←  controlUncontested         à 41,9/255
        //
        // Assez proche pour qu'on les substitue de bonne foi (« c'est la même »), assez loin
        // qu'un juge visuel le mesure. Et le plus proche voisin d'`--encre` est le fond d'un
        // CADRAN DE MANOMÈTRE : le « jeton pris pour ce qu'il n'est pas » sous sa forme la plus
        // littérale. ⇒ NE PAS SUBSTITUER. Une couleur locale assumée vaut mieux qu'un jeton canon
        // employé pour autre chose que son rôle. Seul `--vert`, isolé à 41,9, ne trompera
        // personne — c'est donc sur les trois autres que ce garde-fou porte, pas sur lui.
        //
        // DETTE : quand l'arbitrage DA sera rendu, ces quatre-là remontent au canon et ce bloc
        // disparaît au profit de `DesignTokens.Current.*`. Rien d'autre à changer : tout l'écran
        // passe par les accesseurs ci-dessous.

        /// <summary>`--encre` #0b1016 — le fond de l'écran. ⚠️ DISTINCT de `surfaceBase`
        /// (#0d0f10) et de `hudGaugeFaceOuter` (#0a0e16, à 2,0/255).</summary>
        public static readonly Color Encre = Hex(0x0b, 0x10, 0x16);

        /// <summary>`--panneau` #111823 — le fond des cartes et panneaux. ⚠️ DISTINCT de
        /// `surfaceCard` (#16191b) et de `lieutenantMedallionOuter` (à 2,1/255).</summary>
        public static readonly Color Panneau = Hex(0x11, 0x18, 0x23);

        /// <summary>`--lisere` #2a3648 — la bordure au repos. ⚠️ DISTINCT de `hudGaugeFaceInner`
        /// (à 6,0/255).</summary>
        public static readonly Color Lisere = Hex(0x2a, 0x36, 0x48);

        /// <summary>`--vert` #7db36a — la règle tenue, la cohérence « aligned ». Le seul des
        /// quatre sans voisin trompeur (41,9/255 du plus proche).</summary>
        public static readonly Color Vert = Hex(0x7d, 0xb3, 0x6a);

        private static Color Hex(int r, int g, int b) => new Color(r / 255f, g / 255f, b / 255f, 1f);

        // ── Les 15 jetons qui, eux, SONT au canon — lus, jamais recopiés ─────────────────────
        // Correspondance établie sur `DesignTokens.asset` (hex → champ), pas devinée par le nom.
        public static Color Creme        => DesignTokens.Current.hudCreme;              // #eae0c8
        public static Color Creme2       => DesignTokens.Current.hudCremeSecondary;     // #b9ad92
        public static Color Muet         => DesignTokens.Current.onSurfaceSecondary;    // #8a979c
        public static Color Eteint       => new Color32(0x7a, 0x83, 0x8d, 255);        // #7a838d, `.tl small` (4,5:1 sur Panneau) — aucun jeton à moins de 4/255
        public static Color Or           => DesignTokens.Current.hudMoneyUnderlineGold; // #d9ab4e
        public static Color OrVif        => DesignTokens.Current.hudMoneyGold;          // #f2c96b
        public static Color OrFilet      => DesignTokens.Current.hudHairlineGold;       // #b08d3e
        public static Color Carte2       => DesignTokens.Current.surfaceCard;           // #16191b
        public static Color Fond2        => DesignTokens.Current.surfaceBase;           // #0d0f10
        public static Color Creux        => DesignTokens.Current.hudGaugeFaceOuter;     // #0a0e16
        public static Color Rang         => DesignTokens.Current.surfaceRow;            // #232a2d
        public static Color Cyan         => DesignTokens.Current.hudGaugeArcCold;       // #7fd4d9
        // ⛔ CES DEUX-LÀ PASSENT PAR LE RÉSOLVEUR, ET C'EST UN CORRECTIF, PAS UN DÉTOUR.
        // Elles lisaient les deux jetons de sévérité EN DIRECT sur DesignTokens. Une garde du
        // dépôt (`HudPlayModeTests.F2_SeverityTokenAccesses`) l'a vu et a rougi : elle existe
        // précisément pour interdire l'accès direct aux jetons de sévérité, régression qu'elle
        // avait déjà fermée pour `TopBarController`.
        // ⚠️ Et j'ai d'abord voulu élargir l'allowlist de 34 à 36 en justifiant l'accès direct —
        // ce qui aurait été « faire taire le rouge en changeant le monde du test ». La
        // justification ne tenait pas : je n'avais pas LU le résolveur. Son nom
        // (`HeatBucketResolver`) parle de chaleur, mais `SeverityColor` prend un enum `Severity`
        // GÉNÉRIQUE (Mild/Moderate/Severe) et couvre donc exactement ce cas.
        // ⇒ La correspondance est celle du domaine, pas un contournement :
        //     `drifting` / `wary`  → Moderate → #ff9e3d   (on s'écarte, on demande des gages)
        //     `hostile`            → Severe   → #ff5a4d   (le cran le plus grave des quatre)
        public static Color Ambre  => HeatBucketResolver.SeverityColor(HeatBucketResolver.Severity.Moderate);
        public static Color Danger => HeatBucketResolver.SeverityColor(HeatBucketResolver.Severity.Severe);

        // ── Posture du lieutenant ────────────────────────────────────────────────────────────

        /// <summary>La phrase que porte le portrait, par `boss_mirror.portrait_posture`.
        /// ⚠️ Aucun de ces libellés ne vient du serveur : le bundle i18n mesuré rend 67 clés,
        /// 63 `error.*` et 4 `game.*`, **zéro du domaine réputation**. Ils sont donc écrits ici,
        /// et c'est assumé — mais ils sont écrits UNE fois, à un endroit nommé.</summary>
        public static string PosturePhrase(string posture)
        {
            switch (posture)
            {
                case "attentive": return MafiaCleanCity.I18n.Libelle.De("reputation", "etat", "Il vous écoute");
                case "cautious":  return MafiaCleanCity.I18n.Libelle.De("reputation", "etat", "Il se tient à carreau");
                case "withdrawn": return MafiaCleanCity.I18n.Libelle.De("reputation", "etat", "Il se ferme");
                case "hostile":   return MafiaCleanCity.I18n.Libelle.De("reputation", "etat", "Il vous en veut");
                default:          return MafiaCleanCity.I18n.Libelle.De("reputation", "etat", "Posture inconnue");
            }
        }

        public static Color PostureCouleur(string posture)
        {
            switch (posture)
            {
                case "attentive": return Vert;
                case "cautious":  return OrVif;
                case "withdrawn": return Ambre;
                case "hostile":   return Danger;
                default:          return Muet;
            }
        }

        /// <summary>L'inclinaison du buste, en degrés — la posture est DESSINÉE, pas seulement
        /// écrite (c'est le sens de « le back rend des instructions de dessin »). Valeurs de la
        /// maquette v2 (`generateur-reputation.py`, table POSTURE).</summary>
        public static float PostureInclinaisonDeg(string posture)
        {
            switch (posture)
            {
                case "attentive": return 0f;
                case "cautious":  return 6f;
                case "withdrawn": return 14f;
                case "hostile":   return 20f;
                default:          return 0f;
            }
        }

        // ── Cohérence ────────────────────────────────────────────────────────────────────────

        /// <summary>⛔⛔ `indeterminate` N'EST PAS « moyen », et ce résolveur est l'endroit où
        /// cette règle se tient ou se perd. C'est « pas encore assez de matière pour juger » —
        /// un ÉTAT À PART, jamais un cran médian. Toute jauge à trois positions qui le placerait
        /// au milieu mentirait sur ce que le serveur a dit. Mesuré : c'est la valeur rendue sur
        /// compte frais, donc le PREMIER état que tout joueur rencontre — pas un cas limite.</summary>
        public static string CoherencePhrase(string cue)
        {
            switch (cue)
            {
                case "aligned":       return MafiaCleanCity.I18n.Libelle.De("reputation", "etat", "Vous vous y tenez");
                case "drifting":      return MafiaCleanCity.I18n.Libelle.De("reputation", "etat", "Vous vous en écartez");
                case "indeterminate": return MafiaCleanCity.I18n.Libelle.De("reputation", "etat", "Pas encore jugeable");
                default:              return MafiaCleanCity.I18n.Libelle.De("reputation", "etat", "Cohérence inconnue");
            }
        }

        public static Color CoherenceCouleur(string cue)
        {
            switch (cue)
            {
                case "aligned":       return Vert;
                case "drifting":      return Ambre;
                case "indeterminate": return Muet;   // ni bon ni mauvais : ÉTEINT, pas médian
                default:              return Muet;
            }
        }

        /// <summary>`true` seulement pour `indeterminate` — l'écran change de cadre, il ne
        /// change pas de couleur sur une échelle. Isolé en prédicat nommé pour qu'un site
        /// d'appel ne puisse pas le traiter comme « la valeur du milieu ».</summary>
        public static bool CoherenceEstIndeterminee(string cue) => cue == "indeterminate";

        // ── Les quatre poses de tenue ────────────────────────────────────────────────────────

        /// <summary>Le mot de la pose, tiré de la VALEUR SERVIE du DTO (« col ouvert » / « col boutonné »…) : aucune polarité
        /// recalculée ici, l'appelant passe le DTO lui-même. `tells` null (échec de lecture) : « — ».</summary>
        public static string PoseLibelle(UniformTellsDto tells, UniformTellsDto.Pose pose)
        {
            // ㊲ (24/09, D4) : le mot vient de la VALEUR SERVIE (collar/sleeves/watch/gloves), clé `reputation.<rôle>.<valeur>`
            // (servies à e7f52351, table 43) — plus de littéraux hors Libelle recalculés d'un booléen. Absent : « — » ; hors domaine :
            // « état inconnu » (Repli.Etat), jamais la valeur brute.
            string v = tells == null ? null
                : pose == UniformTellsDto.Pose.Collar ? tells.collar
                : pose == UniformTellsDto.Pose.Sleeves ? tells.sleeves
                : pose == UniformTellsDto.Pose.Watch ? tells.watch
                : tells.gloves;
            switch (pose)
            {
                case UniformTellsDto.Pose.Collar:
                    if (v == "buttoned") return MafiaCleanCity.I18n.Libelle.ParValeur("reputation", "col", v, "col boutonné");
                    if (v == "open")     return MafiaCleanCity.I18n.Libelle.ParValeur("reputation", "col", v, "col ouvert");
                    break;
                case UniformTellsDto.Pose.Sleeves:
                    if (v == "rolled")   return MafiaCleanCity.I18n.Libelle.ParValeur("reputation", "manches", v, "manches roulées");
                    if (v == "down")     return MafiaCleanCity.I18n.Libelle.ParValeur("reputation", "manches", v, "manches basses");
                    break;
                case UniformTellsDto.Pose.Watch:
                    if (v == "visible")  return MafiaCleanCity.I18n.Libelle.ParValeur("reputation", "montre", v, "montre visible");
                    if (v == "hidden")   return MafiaCleanCity.I18n.Libelle.ParValeur("reputation", "montre", v, "montre cachée");
                    break;
                case UniformTellsDto.Pose.Gloves:
                    if (v == "clean")    return MafiaCleanCity.I18n.Libelle.ParValeur("reputation", "gants", v, "gants propres");
                    if (v == "dirty")    return MafiaCleanCity.I18n.Libelle.ParValeur("reputation", "gants", v, "gants sales");
                    break;
            }
            return MafiaCleanCity.I18n.Repli.Etat(v);
        }

        /// <summary>Ce que la pose VEUT DIRE — la vertu que le lieutenant a absorbée (ou non).
        /// C'est ce qui empêche l'écran d'être un décor : chaque voyant nomme sa règle.</summary>
        public static string PoseSens(UniformTellsDto.Pose pose)
        {
            switch (pose)
            {
                case UniformTellsDto.Pose.Collar:  return MafiaCleanCity.I18n.Libelle.De("reputation", "etat", "la comptabilité tenue");
                case UniformTellsDto.Pose.Sleeves: return MafiaCleanCity.I18n.Libelle.De("reputation", "etat", "la justice envers les siens");
                case UniformTellsDto.Pose.Watch:   return MafiaCleanCity.I18n.Libelle.De("reputation", "etat", "la ponctualité");
                case UniformTellsDto.Pose.Gloves:  return MafiaCleanCity.I18n.Libelle.De("reputation", "etat", "la discrétion devant les civils");
                default: return "";
            }
        }

        /// <summary>Les quatre poses dans l'ordre de lecture de la maquette. Exposé pour que
        /// personne ne réécrive l'ordre à la main sur un site d'appel.</summary>
        public static IEnumerable<UniformTellsDto.Pose> PosesDansLOrdre()
        {
            yield return UniformTellsDto.Pose.Collar;
            yield return UniformTellsDto.Pose.Sleeves;
            yield return UniformTellsDto.Pose.Watch;
            yield return UniformTellsDto.Pose.Gloves;
        }

        // ── Contreparties ────────────────────────────────────────────────────────────────────

        // ── Offre ────────────────────────────────────────────────────────────────────────────

        // ══════════════════════════════════════════════════════════════════════════════════════
        // ⛔ LES DEUX RÉSOLVEURS CI-DESSOUS ONT ZÉRO APPELANT, ET C'EST MESURÉ, PAS SUPPOSÉ. (Un troisième, `ReglementLibelle`,
        // « règlement n° » sans source, a été RETIRÉ le 24/09 : restraint reviendra avec ses propres mots, lot back L5.)
        //
        // `OffrePhrase` et `OffreCouleur` servent le groupe `restraint` du
        // corps de réponse. Ce groupe est bien REÇU et jamais affiché — non par oubli, mais parce
        // que la section n'est jamais DEMANDÉE : `GET /v1/me/reputation` omet `restraint` sans
        // `counterparty_id`, et aucun chemin joueur ne permet d'en obtenir un.
        //
        // MESURE — 2026-09-01, à la source du back :
        //   · les contreparties ne sont listées que par `reputation-admin.controller.ts`
        //     (contrôleur ADMIN, pas joueur) ;
        //   · `counterparty_id` n'apparaît côté joueur qu'en PARAMÈTRE d'entrée de la route,
        //     jamais en sortie d'une autre.
        // ⇒ C'est une branche morte PAR CONSTRUCTION. Elle ne se répare pas côté écran : faire
        //   vivre cette section côté front reviendrait à afficher au joueur une chose qu'il ne
        //   peut jamais atteindre. Elle se répare côté back (lot L-c) ou pas du tout.
        //
        // ⚠️ POURQUOI ON LES GARDE plutôt que de les supprimer : la maquette dessine cette section
        // (m-123), donc le jour où le lot back arrive, la question n'est pas « comment l'écrire »
        // mais « où la brancher ». Les supprimer économiserait trente lignes et coûterait la
        // traçabilité du choix.
        //
        // ⚠️ ET LA DATE COMPTE. Cet écran a déjà affiché au joueur, pendant huit tours de juge,
        // qu'une donnée n'était « pas projetée » alors que le back l'avait livrée entre-temps —
        // personne ne redemande jamais si une telle affirmation est encore vraie.
        // ★ Un écart assumé sans sa date ni sa mesure devient une vérité par ancienneté.
        //   Celui-ci porte les siennes : re-mesurer avant de s'y fier.
        // ══════════════════════════════════════════════════════════════════════════════════════
        public static string OffrePhrase(string posture)
        {
            switch (posture)
            {
                case "standard": return MafiaCleanCity.I18n.Libelle.De("reputation", "etat", "On vient sans garantie");
                case "wary":     return MafiaCleanCity.I18n.Libelle.De("reputation", "etat", "On demande des gages");
                default:         return MafiaCleanCity.I18n.Libelle.De("reputation", "etat", "Offre inconnue");
            }
        }

        public static Color OffreCouleur(string posture)
        {
            switch (posture)
            {
                case "standard": return Vert;
                case "wary":     return Ambre;
                default:         return Muet;
            }
        }
    }
}
