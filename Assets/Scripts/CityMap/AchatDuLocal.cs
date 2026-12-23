using System.Collections.Generic;
using System.Linq;
using MafiaCleanCity.I18n;
using MafiaCleanCity.Shell;

namespace MafiaCleanCity.CityMap
{
    /// <summary>LOT 2 « ACHETER LE LOCAL DE SON CHOIX » (client, page-codeur `2026-11-13-achat-local-choix` B1-B5) — la part PURE du geste, testée
    /// hors réseau : quelles parcelles sont libres, dans quel état est le panneau, quels mots il dit. L'écran (① `DistrictInteriorScreenController`)
    /// ne fait que le dessiner et appeler le contrat `IAcheteurDeLocal` (ShellContracts) — jamais `BuildingCardClient` (`Operational`, que `CityMap` ne
    /// voit pas : `Operational` référence `CityMap`, l'inverse serait un cycle).</summary>
    public static class AchatDuLocal
    {
        // ───────────────────────────── les parcelles libres ─────────────────────────────

        /// <summary>Les `block_id` LIBRES de l'intérieur servi, DANS L'ORDRE SERVI : `blocks[]` moins l'union de deux sources — les bâtiments de `possedes`
        /// (`me/buildings`) ET ceux de `interieur.buildings[]` (le prédicat du back, `isBlockFreeForPlayer`, y porte ses deux termes). Liste VIDE quand
        /// `interieur?.blocks == null` (jamais null). `possedes` null ⇒ vide : l'union dégénère sur `interieur.buildings[]` (① ne charge pas `me/buildings`).</summary>
        public static List<int> BlocsLibres(DistrictInteriorDto interieur, IEnumerable<BatimentPossedeDto> possedes)
        {
            var libres = new List<int>();
            if (interieur?.blocks == null) return libres;
            var occupes = new HashSet<int>((possedes ?? Enumerable.Empty<BatimentPossedeDto>()).Where(b => b != null).Select(b => b.block_id));
            if (interieur.buildings != null)
                foreach (DistrictInteriorBuildingDto b in interieur.buildings) if (b != null) occupes.Add(b.block_id);
            foreach (DistrictInteriorBlockDto k in interieur.blocks) if (k != null && !occupes.Contains(k.block_id)) libres.Add(k.block_id);
            return libres;
        }

        /// <summary>Le bloc dont on lit les coordonnées `x,y` (celles du diorama), ou null.</summary>
        public static DistrictInteriorBlockDto Bloc(DistrictInteriorDto interieur, int blockId) =>
            interieur?.blocks == null ? null : interieur.blocks.FirstOrDefault(k => k != null && k.block_id == blockId);

        // ───────────────────────────── l'état du panneau ─────────────────────────────

        /// <summary>Ce que le panneau dit pour un intérieur servi. TROIS états de donnée, qu'un tableau null ne distingue pas (forme G) :
        /// `Absent` = le back ne sert pas `purchase_options` (le comportement d'avant : le geste n'est pas offert) · `RienNOuvre` = servi, vide ·
        /// `SansParcelle` = des types, mais aucun bloc libre · `Choix` = au moins un type ET une parcelle.</summary>
        public enum Etat { Absent, RienNOuvre, SansParcelle, Choix }

        public static Etat EtatDuPanneau(DistrictInteriorDto interieur, IEnumerable<BatimentPossedeDto> possedes)
        {
            if (interieur == null || !interieur.PurchaseOptionsServies) return Etat.Absent;
            if (Options(interieur).Count == 0) return Etat.RienNOuvre;
            return BlocsLibres(interieur, possedes).Count == 0 ? Etat.SansParcelle : Etat.Choix;
        }

        /// <summary>Les options servies, dans l'ordre servi, sans entrée vide.</summary>
        public static List<PurchaseOptionDto> Options(DistrictInteriorDto interieur) =>
            (interieur?.purchase_options ?? new PurchaseOptionDto[0])
                .Where(o => o != null && !string.IsNullOrEmpty(o.building_type)).ToList();

        // ───────────────────────────── le jeton de structure ─────────────────────────────

        /// <summary>Le jeton de structure du jour est-il LIBRE ? L'idiome de `ChaineDApproGestes.JetonDisponible` (Operational, invisible d'ici) : non publié
        /// (`!Connu`, hors shell) ⇒ DISPONIBLE ; publié, libre tant que le plafond n'est pas atteint. Après un achat réussi, `DepenseLocalement()` — jamais un cap fabriqué (TD-1080).</summary>
        public static bool JetonDisponible => !JetonDeStructure.Connu || !JetonDeStructure.PlafondAtteint;

        // ───────────────────────────── les mots ─────────────────────────────
        // Les 6 clés `immobilier.geste.*` : FR littéral côté client (ruling 08/10), SERVIES par le back (`string_table.ts`, 6 × 2 locales) — le repli ne
        // joue que tant qu'une clé n'est pas servie, et il se COMPTE (`Libelle`). Typographie FR : ’ U+2019, U+00A0 devant « : », U+202F devant « ; ? ! ».

        /// <summary>Les six clés (pour les tests et pour dire à quoi chaque `Mot…` répond) : à tenir égales aux littéraux ci-dessous — `AchatDuLocalPlayModeTests.M2` le prouve.</summary>
        public const string CleBouton = "immobilier.geste.acheter_un_local";
        public const string CleCout = "immobilier.geste.coute_de_l_argent_et_votre_decision_de_structure_du_jour_il_s_ouvre_ensuite_depuis_sa_fiche_et_en_demandera_une_autre_demain";
        public const string CleSucces = "immobilier.geste.local_achete_reste_a_l_ouvrir_depuis_sa_fiche";
        public const string CleEchec = "immobilier.geste.l_achat_n_a_pas_abouti";
        public const string CleSansParcelle = "immobilier.geste.aucune_parcelle_libre_dans_ce_quartier";
        public const string CleRienNOuvre = "immobilier.geste.rien_ne_s_ouvre_dans_ce_quartier";

        // Un site d'appel LITTÉRAL par mot (clé ET repli) : c'est ce que la garde statique de population des clés (`Tools/garde-population-cles.py`) lit — une clé passée
        // par une variable lui serait un site non classé. Le repli est le FR de la page-codeur B5, à l'octet (= la valeur FR servie par le back).
        public static string MotBouton => Libelle.Gabarit("immobilier.geste.acheter_un_local", "Acheter un local");
        public static string MotCout => Libelle.Gabarit("immobilier.geste.coute_de_l_argent_et_votre_decision_de_structure_du_jour_il_s_ouvre_ensuite_depuis_sa_fiche_et_en_demandera_une_autre_demain",
            "Coûte de l\u2019argent et votre décision de structure du jour\u202f; il s\u2019ouvre ensuite depuis sa fiche, et en demandera une autre, demain.");
        public static string MotSucces => Libelle.Gabarit("immobilier.geste.local_achete_reste_a_l_ouvrir_depuis_sa_fiche", "Local acheté. Reste à l\u2019ouvrir, depuis sa fiche.");
        public static string MotEchec => Libelle.Gabarit("immobilier.geste.l_achat_n_a_pas_abouti", "L\u2019achat n\u2019a pas abouti");
        public static string MotSansParcelle => Libelle.Gabarit("immobilier.geste.aucune_parcelle_libre_dans_ce_quartier", "Aucune parcelle libre dans ce quartier.");
        public static string MotRienNOuvre => Libelle.Gabarit("immobilier.geste.rien_ne_s_ouvre_dans_ce_quartier", "Rien ne s\u2019ouvre dans ce quartier.");

        /// <summary>La BANDE de prix d'achat (`acquisition_price_band` : MINOR | MODERATE | MAJOR) en mots. ⚠️ Aucune clé du lot ne la nomme : on REUTILISE les
        /// trois mots SERVIS de la bande de coût de réparation (`building.repair_cost.*`, le seul domaine MINOR/MODERATE/MAJOR servi) — point OUVERT pour
        /// l'atelier (« frais » dit-il un prix d'achat ?). Hors domaine : le mot de la famille, jamais la valeur brute.</summary>
        public static string MotDeLaBande(string bande)
        {
            switch (bande)
            {
                case "MINOR": return Libelle.ParValeur("building", "repair_cost", "MINOR", "petits frais");
                case "MODERATE": return Libelle.ParValeur("building", "repair_cost", "MODERATE", "frais moyens");
                case "MAJOR": return Libelle.ParValeur("building", "repair_cost", "MAJOR", "gros frais");
                default: return Repli.Etat(bande);   // hors domaine : le mot de la famille, jamais la valeur brute
            }
        }

        /// <summary>Le prix d'un type, dit AVANT l'appui : le montant EXACT servi ; à défaut (back antérieur), le mot de la bande.</summary>
        public static string MotDuPrix(PurchaseOptionDto o) =>
            MafiaCleanCity.Shell.Argent.Servi(o?.acquisition_price_cents) ?? MotDeLaBande(o?.acquisition_price_band);

        /// <summary>Le prix servi pour ce type dans cet intérieur (centimes), ou null. Une lecture pour ㉘ et ㉟ comme pour ㉒.</summary>
        public static string PrixServi(DistrictInteriorDto interieur, string type) =>
            Options(interieur).FirstOrDefault(o => o.building_type == type)?.acquisition_price_cents;

        /// <summary>La phrase d'un REFUS : la phrase SERVIE de sa clé (trous remplis par `payload_vars`) ; sans clé servie, ou clé GÉNÉRIQUE (la couche
        /// protocole ne nomme aucune cause) : « L’achat n’a pas abouti ». Jamais le message de développeur.</summary>
        public static string PhraseDeRefus(ResultatDAchat resultat)
        {
            string cle = RefusServi.EstGenerique(resultat?.CleI18n) ? null : resultat?.CleI18n;
            string servie = Libelle.Gabarit(cle, null, resultat?.Variables);
            return servie ?? MotEchec;
        }
    }
}
