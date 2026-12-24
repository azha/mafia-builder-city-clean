using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using MafiaCleanCity.Mouvements;
using MafiaCleanCity.Theme;
using TMPro;
using MafiaCleanCity.Shell;   // ProceduralUI (médaillon du marqueur), ShellChrome — assembly ShellContracts

namespace MafiaCleanCity.CityMap
{
    // W3.U2 C7 (design §3 C7, D9 — U-14 : le seam de jeton) + W3.U2 C8 (design §3 C8, D8 — U-9/U-15 :
    // l'écran). C7 a livré le point d'entrée data (SetSession + le fetch réel) ; CE chunk (C8) ajoute
    // IShellTenant + la construction visuelle (grille/socle/brume/hors-district/sol, §3.0 : "C7 ──> C8").
    //
    // Décision D9 (C7) : « le diorama expose SetSession(bearer, districtId), appelé par son montant —
    // le MÊME contrat que les 4 panneaux W3.U1 ». Cette classe n'appelle JAMAIS AuthClient.SignIn/
    // SignUp et ne porte AUCUN identifiant sérialisé — C7-F3 balaie CE fichier exact pour ça.
    //
    // Décision D8 (C8, U-15) : la donnée `day_phase` (4 quarts) est déjà projetée par le back (C2/B-6).
    // AMENDÉ JUGE-D1 (audit visuel, 2026-08-21 — Défaut 1, LE PLUS GRAVE : DAWN/DUSK = 50% du temps
    // de jeu sans aucun art, prouvé par `day-phase-quarter.ts` — 4 quarts ÉGAUX) : les 4 paliers
    // rendent DÉSORMAIS tous un fond héros — DAY/NIGHT sur leur fond dédié, DAWN/DUSK en PIS-ALLER
    // sur le fond du quart vers lequel ils MÈNENT (DAWN→jour, DUSK→nuit), dette consignée jusqu'à des
    // rendus DAWN/DUSK dédiés de l'atelier (implementation-notes.md § Deviations). Le repli DÉCLARÉ
    // ne couvre plus que `day_phase` INCONNU (5e valeur de fil, jamais un des 4 quarts nommés).
    //
    // SetSession et Render() sont DÉLIBÉRÉMENT NON couplés dans ce chunk — voir Tools/w3u2-c8-notes.md
    // § Deviations : aucune falsifiable C8 n'exige que le succès du fetch déclenche le rendu, et les
    // coupler aurait fait fuiter un Canvas orphelin dans le smoke test déjà fermé de C7 (dont le
    // TearDown ne nettoie que son propre host). Render() bâtit sa racine PARESSEUSEMENT, à son premier
    // appel — un futur chunk qui câble une navigation réelle vers cet écran appelle les deux
    // explicitement (SetSession puis Render, ou un petit wrapper), avec un TearDown pensé pour les deux.
    //
    // W3.U2 C9 (design §3 C9, §1.5 — U-10 : les 5 bindings lumineux) : chaque lumière est un FAIT du
    // back (engagement 3, "aucune lumière décorative"), jamais une décoration inconditionnelle. Les
    // noms de token portent leur binding dans leur PROPRE commentaire (DesignTokens.cs) :
    //   binding 1 (§1.5 ligne 1, "fenêtres ambre = possédé") : nightWindowLit, gardé par la PRÉSENCE de
    //     l'entrée (BuildBuildingCell n'est jamais appelée pour un bloc vide, C8/BuildEmptyCell) ;
    //   binding 2 (§1.5 ligne 2, "fenêtres éteintes = raid/saisie") : condition_band != SOUND ÉTEINT
    //     binding 1 — §1.1a/D3 : la colonne du raid est building_operational_state.structural_state
    //     (condition_band), JAMAIS shell_state (invariant en production, D2 v2 MINOR R9) ;
    //   binding 3 (§1.5 ligne 3, D3) : nightNeonGlow, la règle à 3 états EXACTE de D3 ;
    //   binding 4 (§1.5 ligne 4) : nightSmoke, gardé par activity_band == ACTIVE ;
    //   binding 5 (§1.5 ligne 5) : pas de token de nuit dédié (aucun n'a été ajouté en C5) — REUSE de
    //     accentWarning (token de base, déjà asset-backed, R2.3), gardé par lapse_phase_bucket ET
    //     maintenance_in_progress (mécanisme non prescrit par le design au-delà du nom du champ — voir
    //     Tools/w3u2-c9-notes.md § Deviations).
    //
    // W3.U2 C10 (design §3 C10, engagement 7 — U-12 : boucles ambiantes budgétées) : AU PLUS
    // MaxAmbientLoops (4) micro-animations actives simultanément, quel que soit le nombre de sources
    // qui les réclameraient. TryStartAmbientLoop est le SEUL point d'entrée qui attache
    // une piste d'ambiance de la régie (E2a : les trois boucles sont des entrées `Ambiance` du catalogue du HUD —
    // `CatalogueHud.Neon/Fumee/Scintillement` ; l'ancien composant à `Update` est supprimé) — les 3 bindings DYNAMIQUES déjà branchés à un fait du back (néon EARNING,
    // fumée ACTIVE, grésillement de maintenance) sont candidats, dans l'ORDRE où BuildBuildingCell
    // les construit déjà (déterministe — pas de tri ajouté). Binding 1+2 (fenêtre ambre, la
    // possession — l'état le plus commun et le moins événementiel) N'EST PAS candidat : l'intensité
    // du feedback doit être proportionnée à l'importance, pas uniforme (mécanisme non prescrit par le
    // design au-delà du nombre — voir Tools/w3u2-c10-notes.md § Deviations).
    //
    // U-11 (lieutenants visibles à leur affectation, C10-F1) — DÉBLOQUÉ par D10/§C2-bis (B-7, back
    // `mafia-w3u2` commit adf8d368) : `buildings[].lieutenant_ids: string[]` (poignées de ressources
    // possédées, R2.2 — jamais un scalaire brut ; `[]` si aucun, jamais `null`, trié par
    // lieutenant_id côté back). BuildLieutenantMarkers rend EXACTEMENT un marqueur par entrée, appariés
    // par bâtiment — AUCUN budget/plafond ne s'applique ici (contrairement à C10-F2/U-12 : le design
    // amendé (git show spec/w3.u2:…/2026-08-17-w3u2-district-nuit-design.md, section C10/C2-bis) ne
    // borne QUE les boucles ambiantes ; un marqueur de lieutenant est une PRÉSENCE, pas une boucle).
    // Le J0 (prémisse §3, re-mesuré par D10) affecte les 2 lieutenants COOK au MÊME bâtiment (le lab)
    // — le cas dégénéré que C10-F1 dimensionne : 2 marqueurs DISTINCTS sur 1 bâtiment, jamais 1.
    //
    // ══════════════════════════════════════════════════════════════════════════════════════════════
    // W3.U2 P3 — PIVOT « FOND PRÉ-RENDU » (Tools/pivot-fond-prerendu-design.md, §P3, gate ⊥ APPROVED
    // 2026-08-20). Remplace toute la grille procédurale par un fond pré-rendu 1:1 pixel-perfect + les
    // bâtiments joueur ancrés sur ce fond via une carte JSON produite par l'atelier (jamais dérivée en
    // C#, §4 : "Unity ne fait qu'une lecture ; il ne dérive rien").
    //
    // RETIRÉS (« plus aucune grille procédurale », §11 P3) — ambiant, rues, sol, socle-grille, bordure :
    // GridArea/GridFloors/GridBorder/Cell-comme-case-de-grille, FloorTint (3 tokens nightBackground/
    // nightFloorAlt/nightBase perdent leur SEUL consommateur — DÉLIBÉRÉMENT non supprimés du registre
    // DesignTokens, voir implementation-notes.md § Deviations), IsStreetCell/BuildAmbientCell/
    // BuildEmptyCell (l'ambiant est baqué dans le fond, §3 : "Ce que le fond porte : ... bâtiments
    // AMBIANTS ... Ce que le fond ne porte pas : aucun bâtiment sur une parcelle. Unity dessine
    // par-dessus, et RIEN D'AUTRE"), OutOfDistrictBackdrop + Haze (pp-F5 — le fond porte déjà sa ville
    // au loin et sa brume ; amendement NOMMÉ de DistrictInteriorDioramaPlayModeTests.cs:241,
    // childCount 4→2), `CellSize`/`MetresParBloc` et les 4 sites `k = CellSize/(MetresParBloc*56f)`
    // (§2.2 du design : l'échelle et la position viennent désormais du fond).
    //
    // AJOUTÉS : DistrictBackgroundSlots (registre profil→fond+ancre, REUSE du seam Resources.Load de
    // BuildingSpriteSlots/DesignTokens) ; DistrictBackgroundAnchorDto + DistrictBackgroundAnchor (DTO
    // JSON + helper PUR bloc→pixel→UI, DistrictBackgroundAnchorDto.cs) ; un fond Image en résolution
    // native compensée (pp-F1) ; chaque bâtiment joueur ancré sur SA parcelle via la carte JSON
    // (pp-F2/F-calage), sprite affiché à facteur 1,000 (pp-F3).
    //
    // DÉCISION NOMMÉE — le conteneur par bâtiment reste nommé `Cell_{x}_{y}` (inchangé) : ce n'est
    // plus une case de grille mais l'ancre du bâtiment sur le fond, MÊME rôle structurel (le support
    // qui porte Socle/BuildingSprite/les calques d'état/les marqueurs de lieutenant). Ce choix évite
    // tout changement à DistrictInteriorLightingPlayModeTests.cs, DistrictInteriorAmbientLoopsPlayModeTests.cs
    // et DistrictInteriorLieutenantMarkersPlayModeTests.cs (aucun des trois ne référence CellSize/
    // GridArea — seuls les COMPTES et l'appariement par nom `Cell_x_y` comptent) — l'option qui change
    // le moins de surface (règle du socle sur les imprévus non bloquants).
    //
    // Structure de root en art de nuit (pp-F5) : EXACTEMENT 3 enfants directs — DistrictSceneBackdrop,
    // DistrictTitle et DistrictScene (conteneur passe-plat qui porte le fond/placeholder + tous les
    // Cell_x_y). Le childCount de root reste donc FIXE à 3 quel que soit le nombre de bâtiments —
    // c'est ce qui rend l'amendement de :241 exact, pas 2+N. ⚠️ AMENDÉ 2026-08-21 : cette prose
    // annonçait encore « 2 » APRÈS que le backdrop a été sorti de la scène mobile — un texte laissé
    // intact dans un fichier corrigé devient faux dès que la correction déplace ce qu'il référence. AMENDÉ (nav-district) : l'ORDRE DE FRATRIE
    // n'est plus "Titre puis Scène" — DistrictTitle est repoussé en DERNIER sibling en fin de
    // RenderHeroDiorama (le titre est du chrome, il doit rester rendu AU-DESSUS d'un DistrictScene
    // que la navigation peut désormais paner/zoomer sous lui). Le COMPTE (2) est inchangé ; seul
    // l'ORDRE l'est — aucune falsifiable existante n'assertait l'ordre (childCount seul).
    public class DistrictInteriorScreenController : MonoBehaviour, MafiaCleanCity.Shell.IShellTenant
    {
        [Header("Backend")]
        private string baseUrlPose;   // posée par un appelant (tests, shell) ; sinon la source unique
        private string baseUrl { get => baseUrlPose ?? MafiaCleanCity.AdresseDuBack.Url; set => baseUrlPose = value; }
        // nav-hud-design-v1.md §3.4 (chunk 2) — les insets de chrome (0/0 hors shell, la valeur par
        // défaut de ces champs — les 46 falsifiables convergées d'avant ce chunk n'appellent jamais
        // SetSafeInsets et restent donc byte-identiques). Dans le shell, le chrome SUBSTITUE la
        // respiration au lieu de s'y ajouter — voir RenderNightDiorama pour l'arithmétique exacte.
        private float safeInsetTop;
        private float safeInsetBottom;

        /// <summary>§3.4 — posé par l'appelant (AppShell.EnterDistrict) AVANT le premier Render(),
        /// persiste à travers tous les Render() suivants (day_phase change, etc.). Jamais appelé
        /// hors shell ⇒ 0/0, l'arithmétique retombe sur l'historique (byte-identique).</summary>
        public void SetSafeInsets(float top, float bottom)
        {
            safeInsetTop = Mathf.Max(0f, top);
            safeInsetBottom = Mathf.Max(0f, bottom);
        }

        // ---- test hooks : data (C7) --------------------------------------------------------
        public DistrictInteriorDto LastFetch { get; private set; }
        public long LastErrorCode { get; private set; }
        public bool LastFetchSucceeded { get; private set; }

        // ---- test hooks : render (C8) -------------------------------------------------------
        /// <summary>La racine de l'écran (C8-F1) — un enfant EFFECTIF du parent de montage, jamais de
        /// la racine du Canvas. Null tant que Render() n'a pas été appelé une première fois.</summary>
        public Transform ScreenRoot => root;
        public DioramaArtPhase LastArtPhase { get; private set; } = DioramaArtPhase.Unknown;
        public int RenderedBuildingCount { get; private set; }
        // ---- test hooks : nav-district (pan+zoom) ---------------------------------------------
        /// <summary>Null pour un palier héros SANS fond réel (repli confiné, rien à borner/faire
        /// suivre) — sinon le composant attaché à DistrictScene pour CE rendu (recréé à chaque
        /// Render(), comme le reste de la scène).</summary>
        public DistrictMapNavigation MapNavigation { get; private set; }
        // ---- test hooks : les 5 bindings lumineux (C9) ---------------------------------------
        /// <summary>Binding 1+2 (§1.5 lignes 1-2) — fenêtres ambre allumées (condition_band == SOUND).</summary>
        public int RenderedWindowLightCount { get; private set; }
        /// <summary>Binding 3 (§1.5 ligne 3) — néons RÉELLEMENT allumés (revenue_band == EARNING) ;
        /// n'inclut PAS l'enseigne "présente mais sombre" (D3) — celle-ci n'émet aucune lumière.</summary>
        public int RenderedNeonGlowCount { get; private set; }
        /// <summary>Binding 4 (§1.5 ligne 4) — fumée d'opération active (activity_band == ACTIVE).</summary>
        public int RenderedSmokeCount { get; private set; }
        /// <summary>Binding 5 (§1.5 ligne 5) — enseigne de maintenance qui grésille.</summary>
        public int RenderedMaintenanceFlickerCount { get; private set; }
        /// <summary>Chaque texte rendu (C8-F3 — le corpus que le garde R2.2 scanne).</summary>
        public IReadOnlyList<string> RenderedTexts => renderedTexts;
        private readonly List<string> renderedTexts = new List<string>();
        // ---- test hooks : les boucles ambiantes budgétées (C10) ------------------------------
        /// <summary>U-12 (C10-F2, engagement 7) — le nombre de boucles ambiantes RÉELLEMENT
        /// démarrées ce rendu (jamais plus de <see cref="MaxAmbientLoops"/>, quel que soit le
        /// nombre de sources candidates). "cible : le compte à l'exécution" (C10-F2) — un compteur
        /// d'intention ne suffirait pas ; TryStartAmbientLoop attache une piste RÉELLE de la régie par unité
        /// comptée ici — quand une régie existe (un hôte nu compte les boucles que le budget admet, sans piste).</summary>
        public int ActiveAmbientLoopCount { get; private set; }
        /// <summary>Le budget lui-même — une PROPRIÉTÉ que le code fait tenir (C10-F2), pas une
        /// intention en prose. Exposé pour que le test ne duplique pas le nombre "4" en dur.</summary>
        public const int MaxAmbientLoops = 4;
        // ---- test hooks : U-11, les marqueurs de lieutenant (C10, D10/§C2-bis) ----------------
        /// <summary>C10-F1 — le nombre de marqueurs de lieutenant RENDUS ce rendu, sommé sur tous les
        /// bâtiments (compte total, pas par bâtiment — les falsifiables qui exigent une répartition
        /// par bâtiment lisent le DTO source directement, comme C9-F2 le fait pour les 5 bindings).
        /// AUCUN budget ne s'applique ici — un marqueur par entrée de `lieutenant_ids`, toujours.</summary>
        public int RenderedLieutenantMarkerCount { get; private set; }

        private CityProjectionsClient projections;
        private WorldApiClient world;
        private string sessionBearer;
        private bool initialized;
        private Transform mountParent;
        private RectTransform root;

        // W3.U1 C1 (design D2) — le parent de montage que l'AppShell renseigne AVANT Start() (voir
        // CityMapController.mountParent pour le mécanisme byte-identique).
        public void SetMountParent(Transform parent) => mountParent = parent;

        // IShellTenant conformance (B1, hud-session-arbitrages-design.md §1.2) — NO-OP ici, et sa
        // RAISON a changé (revue ⊥ round 2, C7) : depuis la fusion (item 0.4,
        // charpente-item0-4-design.md §1.6/§2.2), `EnterDistrict` appelle bien ce point
        // d'injection générique, comme tout autre locataire (via `ConstruireLocataire<T>`, même
        // corps que `MountTenant<T>`/`MonterLocataireEnSurimpression<T>`) — le jeton du shell est
        // donc bien PASSÉ ici, et sciemment ignoré. Ce contrôleur reçoit sa donnée réelle par un
        // canal SÉPARÉ, `SetSession(bearer, districtId)`, appelé par `EnterDistrictSequence` APRÈS
        // le montage (le jeton qui y circule vient du locataire carte sortant, voir `EnterDistrict`
        // ci-dessus — pas de ce point d'injection générique). Le no-op reste correct ; ce qui a
        // changé, c'est pourquoi.
        public void SetToken(string token) { }

        private void Start() => EnsureInitialized();

        private void EnsureInitialized()
        {
            if (initialized) return;
            initialized = true;
            projections = new CityProjectionsClient { BaseUrl = baseUrl };
            world = new WorldApiClient { BaseUrl = baseUrl };
        }

        /// <summary>U-14 (D9) — le seam d'injection : le montant fournit le porteur + le district
        /// cible ; cette méthode déclenche le VRAI fetch et ne se signe jamais elle-même.</summary>
        public IEnumerator SetSession(string bearer, int districtId)
        {
            EnsureInitialized();
            sessionBearer = bearer;
            // Une même instance peut être réutilisée après changement de joueur : une poignée de
            // planque appartient à la session qui l'a servie et ne doit jamais survivre au seam.
            ficheNumero++;
            RetenirLaPlanque(null, false);
            FicheDealerId = null;
            DerniereCollecte = null;
            DernierBlanchiment = null;
            LastFetchSucceeded = false;
            LastErrorCode = 0;
            // ⛔ SANS CETTE LIGNE, LE RÉSOLVEUR EST MUET ET PERSONNE NE LE VOIT — `Traduire` rend
            // la CLÉ BRUTE quand le catalogue est vide (contrat d'I18nCatalog) : la fiche
            // afficherait "game.fiction.building.name" au lieu d'un nom, et l'écran resterait
            // pourtant parfaitement affiché (repli sur `LibellesBatiment.Type` inchangé si le
            // bundle échoue — voir ResoudreNomBatiment). MÊME PATRON que le seul appelant existant
            // du dépôt, `ExceptionQueueController.cs:98` (« un repli qui marche trop bien masque
            // le fait qu'on est en train de replier »). Amorcé UNE fois par entrée de district
            // (SetSession n'est appelé qu'une fois par district, pas une fois par bâtiment) — et
            // AVANT le fetch de la scène pour être prêt au premier rendu des noms.
            // ⚠️ Le bon endroit STRUCTUREL serait le shell (un producteur, tous les locataires
            // servis) — délibérément PAS fait ici : AppShell.cs est hors périmètre de ce fichier et
            // partagé avec d'autres sessions en ce moment. Centralisation en dette.
            yield return MafiaCleanCity.I18n.I18nCatalog.Amorcer(
                new MafiaCleanCity.I18n.I18nClient { BaseUrl = baseUrl }, bearer);

            yield return projections.Interior(districtId, bearer,
                dto => { LastFetch = dto; LastFetchSucceeded = true; },
                code => LastErrorCode = code);

            // ①-1 (2026-09-23) : la chaleur de CE district (`GET …/district/:id/heat`, `district_bucket`) pour la case « CHALEUR
            // LOCALE » de la fiche — point 7 des arbitrages du 07/09, ratifié : le bucket du DISTRICT, le médaillon restant la
            // ville. Non bloquante : en échec, la case dit « — ».
            LastHeat = null;
            yield return world.GetDistrictHeat(districtId, bearer, h => LastHeat = h, e => { });
        }

        /// <summary>①-1 — la chaleur du district courant, null tant qu'elle n'est pas revenue (ou en échec).</summary>
        public DistrictHeatDto LastHeat { get; private set; }

        /// <summary>Couture de test : pose la chaleur sans réseau (même effet que le fetch de `SetSession`).</summary>
        public void PoserChaleurPourTest(DistrictHeatDto heat) => LastHeat = heat;

        // ①-3 (r9 M11) — le titre du district est posé dans le créneau du bandeau éphémère du canon (`top:78px`). Tant qu'un
        // bandeau parle, le titre se tait ; il revient quand le bandeau s'efface. Un `CanvasGroup` sur le titre lui-même :
        // aucun nœud ajouté (nav-district-F8 compte les enfants de root), et sa COULEUR ne bouge pas (les gardes la lisent).
        // ⚠️ La place du titre HORS bandeau reste celle d'aujourd'hui : le déplacer est une question de DA (le canon n'a pas
        // de titre du tout), posée à l'atelier.
        private CanvasGroup titreDistrictGroupe;
        private bool bandeauParle;

        /// <summary>Appelé par le shell à chaque apparition / effacement du bandeau (et après chaque rendu).</summary>
        public void CederLaPlaceAuBandeau(bool bandeauVisible)
        {
            bandeauParle = bandeauVisible;
            if (titreDistrictGroupe != null) titreDistrictGroupe.alpha = bandeauVisible ? 0f : 1f;
        }

        // ①-4 — la lueur du gyrophare de la scène, null quand elle ne s'allume pas (pas de descente, le jour, ou un fond dont la
        // voiture n'est pas relevée).
        private Gyrophare gyrophare;
        public bool GyrophareAllume => gyrophare != null;
        public RectTransform GyrophareRect => gyrophare != null ? (RectTransform)gyrophare.transform : null;

        /// <summary>Garde : le titre est-il tu en ce moment ?</summary>
        public bool TitreCedeAuBandeau => titreDistrictGroupe != null && titreDistrictGroupe.alpha == 0f;

        // ============================================================== C8 : le rendu

        /// <summary>U-9/U-15 — construit (ou reconstruit) l'écran pour un payload donné. Public et
        /// indépendant du fetch de SetSession : les falsifiables C8-F2..F5 pilotent des payloads soit
        /// FABRIQUÉS soit RÉ-ÉCRITS sur `day_phase` après un fetch réel — le design le dit lui-même
        /// pour C8-F5 (« nourrie par des payloads fabriqués par le test »). Bâtit sa racine
        /// PARESSEUSEMENT (au premier appel) plutôt qu'à Start()/EnsureInitialized — voir le
        /// commentaire de tête de fichier.</summary>
        public void Render(DistrictInteriorDto dto)
        {
            EnsureInitialized();
            if (root == null) BuildRoot();
            // ⛔ MÊME CLASSE DE DÉFAUT que ShopScreenController.cs:107-115 (« un locataire monté en
            // surimpression doit être le DERNIER enfant, sinon il est rendu dessous » — mesuré là,
            // 6 frères par-dessus l'écran). Le patron de Shop (SetAsLastSibling posé dans
            // SetMountParent + réaffirmé par OnTransformParentChanged) NE SE TRANSPOSE PAS ICI tel
            // quel : Shop EST son propre RectTransform de contenu, alors qu'ici le contenu vit dans
            // `root`, un GameObject SÉPARÉ créé paresseusement (BuildRoot) et parenté directement
            // sous ContentSlot — le host de ce contrôleur (celui que le shell reparente) ne porte
            // aucun visuel, donc `OnTransformParentChanged` dessus ne protégerait rien. `root` n'est
            // jamais re-parenté après sa création (rien ne le touche hors ce fichier), mais
            // `MonterLocataireEnSurimpression<T>` empile d'AUTRES locataires comme simples frères
            // sous ContentSlot SANS le vider (c'est le sens même de « en surimpression ») : on
            // réaffirme donc l'ordre à CHAQUE Render() plutôt qu'à un seul événement — idempotent,
            // sans coût, et ça couvre aussi bien la construction initiale que tout ré-rendu.
            root.SetAsLastSibling();
            dernierRendu = dto;   // lot 2 « acheter le local » : le panneau lit CET intérieur
            ClearContent();
            OublierLAchat();      // le panneau et l'entrée partent avec le décor
            renderedTexts.Clear();
            RenderedBuildingCount = 0;
            cellulesParBatiment.Clear();   // ①-5 — M6 : la sélection vise une cellule de CE rendu
            BatimentSelectionne = null;
            RenderedWindowLightCount = 0;
            RenderedNeonGlowCount = 0;
            RenderedSmokeCount = 0;
            RenderedMaintenanceFlickerCount = 0;
            ActiveAmbientLoopCount = 0;
            RenderedLieutenantMarkerCount = 0;

            LastArtPhase = ResolveArtPhase(dto.day_phase);
            if (LastArtPhase == DioramaArtPhase.NightHero)
            {
                RenderNightDiorama(dto);
            }
            else if (LastArtPhase == DioramaArtPhase.DayHero)
            {
                RenderDayDiorama(dto);
            }
            else
            {
                RenderNonHeroFallback();
            }

            // La fiche survit au vidage (voir `ClearContent`), mais le rendu ajoute ses enfants
            // APRÈS elle : sans ce rappel, le décor du tour suivant passerait PAR-DESSUS et la
            // fiche serait ouverte, présente dans l'arbre, et invisible — la pire des trois
            // (une garde d'existence resterait verte).
            if (ficheRoot != null) ficheRoot.SetAsLastSibling();
            RelireLaFacadeOuverte(dto);
        }

        /// <summary>La fiche restée ouverte suit la bande RELUE de son bâtiment : le geste, et le montant retenu avec lui.</summary>
        private void RelireLaFacadeOuverte(DistrictInteriorDto dto)
        {
            if (!FicheOuverte || dto.buildings == null) return;
            foreach (DistrictInteriorBuildingDto b in dto.buildings)
            {
                if (b == null || b.building != FicheBuildingId || b.condition_band == ficheConditionBand) continue;
                ficheConditionBand = b.condition_band;
                PoserAction(ficheBoutonBlanchir, BlanchirPossible(ficheOperationalType, ficheConditionBand));
                ficheNumero++;           // un devis parti avant ne publie plus rien
                EffacerLeMontant();
                LancerLaLectureDuDevis(chercher: true);
                return;
            }
        }

        /// <summary>D8/C8-F5, AMENDÉ (P4 puis JUGE-D1, périmètre écrit par le ⊥/le juge visuel) —
        /// mapping EXPLICITE sur les 4 quarts connus, LES 4 SUR UN PALIER HÉROS : NIGHT et DAY
        /// portent chacun un fond dédié (verge-a, vague 1) ; DAWN et DUSK — 50% du temps de jeu —
        /// N'ONT AUCUN ART DÉDIÉ produit par l'atelier, et REPRENDRE le repli confiné les aurait
        /// laissés sans fond réel la moitié du temps (JUGE Défaut 1, mesuré : `day-phase-quarter.ts`
        /// découpe le jour en 4 quarts ÉGAUX, DAWN et DUSK ne sont PAS des états rares). PIS-ALLER
        /// consigné (implementation-notes.md § Deviations, dette 2 rendus dédiés × N profils) :
        /// DAWN emprunte le fond JOUR (l'aube est le quart qui MÈNE au jour) et DUSK emprunte le
        /// fond NUIT (le crépuscule est le quart qui MÈNE à la nuit) — le rattachement chronologique
        /// le plus défendable entre les deux seuls fonds livrés, jamais un choix arbitraire. Toute
        /// valeur de fil qui n'est AUCUN des 4 quarts connus rend Unknown — jamais silencieusement
        /// confondue avec l'un des 4 quarts NOMMÉS (l'esprit du "résolveur exhaustif sans default"
        /// de D2/D8, transposé à un `switch` sur une chaîne de fil plutôt qu'un enum C#).</summary>
        private static DioramaArtPhase ResolveArtPhase(string dayPhase)
        {
            switch (dayPhase)
            {
                case "NIGHT": return DioramaArtPhase.NightHero;
                case "DUSK": return DioramaArtPhase.NightHero; // pis-aller — pas de fond DUSK dédié (JUGE D1)
                case "DAY": return DioramaArtPhase.DayHero;
                case "DAWN": return DioramaArtPhase.DayHero;   // pis-aller — pas de fond DAWN dédié (JUGE D1)
                default: return DioramaArtPhase.Unknown; // 5e valeur inattendue — jamais avalée par un des 4 quarts nommés
            }
        }

        /// <summary>Le repli DÉCLARÉ d'un `day_phase` INCONNU (aucun des 4 quarts nommés — donnée de
        /// fil malformée ou future 5e valeur, §0/JUGE-D1). Un état NOMMÉ, jamais un rendu vide —
        /// sinon indiscernable d'un bug. Depuis JUGE-D1, les 4 quarts connus rendent TOUS un palier
        /// héros (voir <see cref="ResolveArtPhase"/>) ; ce repli ne couvre plus que l'inconnu.</summary>
        private void RenderNonHeroFallback()
        {
            GameObject panel = NewUI("DayPhaseFallbackPanel", root);
            Stretch((RectTransform)panel.transform, Vector2.zero, Vector2.zero);
            panel.AddComponent<Image>().color = DesignTokens.Current.nightOutOfDistrictMuted;

            // JUGE-D5 (audit visuel, 2026-08-21) — chaîne traduite (était en anglais dans une
            // surface autrement française — ← Carte / ARGENT / JOUR N). Reformulée pour son nouveau
            // périmètre JUGE-D1 : ce repli ne couvre plus DAWN/DAY/DUSK (tous rendent un fond héros
            // désormais), seulement un `day_phase` inconnu.
            TextMeshProUGUI label = NewText("FallbackLabel", panel.transform,
                MafiaCleanCity.I18n.Libelle.De("district", "bloc", "La ville ne se laisse pas voir à cette heure — revenez dans un moment."),
                16, TextAlignmentOptions.Center);
            Stretch((RectTransform)label.transform, new Vector2(24, 24), new Vector2(-24, -24));
            label.color = DesignTokens.Current.onSurfaceSecondary;
            TrackText(label);
        }

        /// <summary>Palier héros NIGHT (D8, engagement 1) — délègue à <see cref="RenderHeroDiorama"/>
        /// avec le mode "nuit". Nom conservé pour ne pas toucher les commentaires/appelants
        /// existants qui le citent (P3, avant que "jour" n'existe).</summary>
        private void RenderNightDiorama(DistrictInteriorDto dto) => RenderHeroDiorama(dto, "nuit");

        /// <summary>Palier héros DAY (P4, périmètre ⊥) — même construction que NIGHT, fond `jour`
        /// à la place du fond `nuit`. Aucun sprite d'état "jour" n'existe (l'atelier n'a livré que
        /// des sprites `_nuit` — vague 1) : les bâtiments restent rendus avec leurs sprites de nuit,
        /// seul le FOND change. Consigné en Deviation (implementation-notes.md § ROUND P4).</summary>
        private void RenderDayDiorama(DistrictInteriorDto dto) => RenderHeroDiorama(dto, "jour");

        /// <summary>L'art héros, PARAMÉTRÉ par mode ("nuit" ou "jour") — P3 : un fond pré-rendu
        /// (DistrictBackgroundSlots, résolution native compensée — pp-F1) porte le sol/rues/ambiant/
        /// ville au loin/brume ; Unity ne dessine plus QUE les bâtiments joueur, ancrés sur le fond
        /// via la carte JSON (pp-F2/F-calage), et leurs calques d'état (C9/C10, inchangés — INDÉPENDANTS
        /// du mode, ils suivent les FAITS du bâtiment, pas l'heure du jour).</summary>
        private void RenderHeroDiorama(DistrictInteriorDto dto, string mode)
        {
            gyrophare = null;   // ①-4 — l'état d'un rendu précédent ne survit pas au suivant
            // Titre — construit en PREMIER (inchangé par P3, nav-F5 : le pivot ne touche ni la
            // position ni le mécanisme) mais repoussé en DERNIER sibling de `root` en fin de méthode
            // (nav-district) : la navigation panne/zoome DistrictScene, dont le fond/les bâtiments
            // peuvent désormais visuellement atteindre la bande du titre — repéré par mesure sur
            // `district_v2_starter_kit_4buildings.png` (le "Ver" tronqué). Le titre est du CHROME
            // (comme TopBar/TabBar), il ne doit JAMAIS pouvoir être recouvert par un geste de carte —
            // même mécanisme que la garde "TabBar/TopBar jamais traversés", étendu ici au titre parce
            // que lui seul, contrairement aux deux barres, vit DANS `root`/ContentSlot plutôt que dans
            // le shell (donc PAS protégé par l'ordre de fratrie du shell, AppShell.cs:29-33).
            var playerBuildingLocalPositions = new List<Vector2>();
            // ── Titre du district — cartouche de chrome (2026-08-21) ──────────────────────────────
            // Trois défauts MESURÉS sur la capture de livraison (Assets/Screenshots/
            // vue_principale_batiments_hud.png, 1200×1600), pas trois questions de goût :
            //
            //  (a) ROGNAGE — le titre commençait au pixel 1 : le « V » de « Verge-A » était coupé par
            //      le bord de l'écran. Cause mécanique : ancres étirées 0→1 avec `sizeDelta.x` NUL,
            //      donc la boîte de texte touchait littéralement les deux bords. Le bouton de retour
            //      du chrome, lui, commence à 15px sur la même capture. La marge reprend LA constante
            //      du chrome (`ShellChrome.GutterX`) au lieu d'un 16 recopié : si la
            //      gouttière du HUD bouge, le titre suit — les deux ne peuvent pas diverger en silence.
            //
            //  (b) FONTE — le titre était en sans-serif alors que la DA de ce corpus met les TITRES
            //      d'écran en serif (l'en-tête « LA FAMILLE » du même programme). `hudSerifFont` est
            //      déjà un token, déjà consommé par le HUD, chaîne de repli non vide.
            //
            //  (c) LISIBILITÉ — et c'est le seul des trois qui soit un vrai défaut fonctionnel.
            //      Contraste mesuré du glyphe (238,241,242) contre ce qui passe derrière lui :
            //        · silhouette sombre (34,38,49)  → 13,31:1   (confortable)
            //        · ciel pâle        (150,164,183) →  2,23:1   (SOUS le seuil de 3:1 des grands textes)
            //      Le fond est PEINT et il DÉFILE (pan/zoom/quart du jour/district) : aucune couleur de
            //      texte fixe n'est lisible sur les deux extrêmes — ce n'est pas réglable en changeant
            //      la teinte. L'ombre portée sombre résout la classe entière : elle place autour du
            //      glyphe un halo à 8,29:1 contre ce même ciel pâle, donc le voisinage EFFECTIF du
            //      glyphe cesse de dépendre de l'art. ⚠️ Elle est posée sur un matériau d'INSTANCE
            //      (`fontMaterial`, jamais `fontSharedMaterial`) : sur le partagé, elle contaminerait
            //      TOUS les textes serif du HUD (argent, heure-phase, valeur du manomètre).
            //
            // Aucun nœud ajouté : `DistrictTitle` reste le TextMeshProUGUI lui-même, donc le compte de
            // 3 enfants de root et l'ordre de fratrie (titre en DERNIER, nav-district-F8) sont
            // inchangés, et `anchoredPosition.y` reste byte-identique (nav-F5 le mesure).
            // ⛔ `name_canonical` RESTE UN IDENTIFIANT, PAS UN NOM D'AFFICHAGE — un juge visuel ⊥
            // l'avait relevé (« chaîne à allure d'identifiant, casse mixte + tiret ») quand c'était
            // la seule donnée disponible et le titre la mettait en forme (le tiret devenait une
            // espace) faute de mieux. **Depuis le 2026-09-02 le back sert `name`, le nom de fiction
            // du district** (mesuré : "La Lisière" pour d16) — le titre l'affiche en priorité.
            // `name_canonical`, mis en forme comme avant, ne sert plus que de REPLI EXPLICITE : un
            // environnement plus ancien qui ne sert pas encore `name` ne doit pas afficher un titre
            // vide. Voir Tools/district-pixelperfect-notes.md pour l'historique du MINOR que ce
            // champ ferme.
            string repliIdentifiant = string.IsNullOrEmpty(dto.name_canonical)
                ? "—" : dto.name_canonical.Replace('-', ' ');
            string libelleDistrict = string.IsNullOrEmpty(dto.name) ? repliIdentifiant : dto.name;
            TextMeshProUGUI title = NewText("DistrictTitle", root, libelleDistrict, 20, TextAlignmentOptions.TopLeft);
            title.font = DesignTokens.Current.hudSerifFont;
            title.characterSpacing = DistrictTitleCharacterSpacing;
            // juge ① r14 B5 : 20 unités de canvas rendaient une capitale de 1,2 % de la largeur ; le bandeau du canon (11,5 px) en fait 2,13 %.
            title.fontSize = FD(DistrictTitleCorpsCss);
            title.enableWordWrapping = false;
            RectTransform titleRt = (RectTransform)title.transform;
            titleRt.anchorMin = new Vector2(0f, 1f);
            titleRt.anchorMax = new Vector2(1f, 1f);
            titleRt.pivot = new Vector2(0.5f, 1f);
            titleRt.sizeDelta = new Vector2(-2f * MafiaCleanCity.Shell.ShellChrome.GutterX,
                Mathf.Max(32f, title.GetPreferredValues(title.text).y));   // la boîte suit le corps : « Acheter un local » pend sous elle
            titleRt.anchoredPosition = new Vector2(0, -(8f + safeInsetTop));
            // ⛔ `onSurfacePrimary` mesure (224,227,228) — un blanc froid HORS de la palette du
            // HUD, relevé comme tel par un juge visuel ⊥. Tout le chrome de cet écran est en crème.
            title.color = DesignTokens.Current.hudCreme;
            ApplyTitleShadow(title);
            TrackText(title);
            titreDistrictGroupe = title.gameObject.AddComponent<CanvasGroup>();
            titreDistrictGroupe.alpha = bandeauParle ? 0f : 1f;   // ①-3 — un rendu pendant un bandeau ne le recouvre pas
            // lot 2 « acheter le local de son choix » : l'entrée du geste, dans la TÊTE (sous le titre) — SEULEMENT si le back sert `purchase_options`
            // (forme G : clé absente ⇒ l'arbre d'avant, que les suites de cet écran mesurent)
            if (dto.PurchaseOptionsServies) ConstruireEntreeAchat(title.transform);

            // scaleFactor LU AU RUNTIME (design §2.1 : "la valeur 0,859375 n'est vraie qu'à 1100×577,
            // jamais en dur") — le MÊME facteur compense le fond ET chaque sprite joueur.
            Canvas canvas = root.GetComponentInParent<Canvas>();
            float scaleFactor = (canvas != null && canvas.scaleFactor > 0f) ? canvas.scaleFactor : 1f;

            // DistrictScene — le SEUL second enfant direct de root (pp-F5 : root.childCount == 2,
            // fixe, quel que soit le nombre de bâtiments — voir le commentaire de tête de fichier).
            GameObject sceneGo = NewUI("DistrictScene", root);
            RectTransform sceneRt = (RectTransform)sceneGo.transform;
            Stretch(sceneRt, Vector2.zero, Vector2.zero);

            GameObject cellsGo;          // le calque des cellules — voir les deux branches ci-dessous
            RectTransform cellsRt;
            DistrictBackgroundSlots bgSlots = DistrictBackgroundSlots.Current;
            DistrictBackgroundSlots.BackgroundEntry bg = bgSlots != null ? bgSlots.Resolve(dto.profile, mode) : null;
            DistrictBackgroundAnchorDto anchorMap = (bg != null && bg.ancre != null)
                ? JsonUtility.FromJson<DistrictBackgroundAnchorDto>(bg.ancre.text)
                : null;

            // nav-district (pan+zoom) — hissé hors du bloc `if` ci-dessous : DistrictMapNavigation a
            // besoin du RectTransform du fond APRÈS la construction des bâtiments (bornes de pan).
            // Reste `null` dans la branche repli (aucun fond réel, §Deviations nav-district #1) —
            // c'est ce qui décide, plus bas, de NE PAS attacher de navigation à un profil sans fond.
            RectTransform fondRt = null;

            if (bg != null && bg.fond != null)
            {
                // JUGE-D2 (audit visuel, 2026-08-21, Défaut 2 — le portrait n'a jamais été exercé) —
                // le fond est TOUJOURS dessiné en pixels écran NATIFS (pp-F1, ci-dessous) : sur tout
                // viewport dont les dimensions dépassent celles du fond (1080×1920), des bandes
                // NUES apparaissaient — mesuré : 0px à 1080×1920 (correspondance exacte), ~379px de
                // hauteur à 1080×2400 (20:9), ~360px de largeur à 1440×3200, TOUJOURS présentes à
                // 1280×720 (historique, ~100px de chaque côté — jamais remarqué faute de backdrop).
                // Un `ClampAxis` qui centre un contenu plus petit que le viewport (déjà le
                // comportement voulu, DistrictMapNavigation.ClampAxis) ne peut PAS, à lui seul,
                // empêcher un vide visible — il fallait un FOND à cette zone, pas un mécanisme de
                // pan de plus. Choix retenu (implementation-notes.md § Deviations, option
                // "complété" plutôt que "mis à l'échelle" — la bit-exactité du fond, certifiée à
                // 1080×1920/1280×720, reste donc INTACTE à TOUTE résolution, aucun état à
                // recertifier) : un backdrop plein-`DistrictScene`, couleur DÉCLARÉE (REUSE du
                // token du repli confiné ci-dessous, R2.3 — jamais une nouvelle couleur inventée),
                // posé EN PREMIER enfant (donc SOUS le fond et tout le reste — ordre de fratrie,
                // jamais un z-index). "Jamais de bandes nues sur du skybox brut" (JUGE) devient
                // "bandes remplies par un panneau désigné", à toute résolution, y compris au(x)
                // palier(s) de dézoom "district entier" (JUGE-D3, DistrictMapNavigation) qui peut
                // laisser voir au-delà du fond sur l'axe non contraignant.
                // ⚠️ CORRIGÉ 2026-08-21 (nav-district-F1 rouge à 1200×1600 : 160 px découverts) :
                // ce panneau était enfant de `sceneRt` — LA MÊME transformation que le pan/zoom
                // déplace. Il partait donc AVEC la scène et cessait de couvrir dès le premier
                // déplacement, ce qui est précisément ce qu'il existe pour empêcher. Il est
                // désormais enfant de `root` (immobile), posé EN PREMIER donc sous la scène :
                // sa couverture devient une propriété STRUCTURELLE, indépendante du pan, du zoom
                // et de la résolution.
                GameObject backdropGo = NewUI("DistrictSceneBackdrop", root);
                backdropGo.transform.SetAsFirstSibling();
                Stretch((RectTransform)backdropGo.transform, Vector2.zero, Vector2.zero);
                Image backdropImg = backdropGo.AddComponent<Image>();
                backdropImg.color = DesignTokens.Current.nightOutOfDistrictMuted;
                backdropImg.raycastTarget = false;

                // pp-F1 — résolution native : sizeDelta = texture/scaleFactor (JAMAIS `rect == tex`
                // — §2.1 : "pp-F1 vérifie rect × scaleFactor == tex, c'était le piège"). Ancré au
                // centre (F-cadre, §2.1 : "il n'y a pas de rescale... le fond est ancré au centre").
                GameObject fondGo = NewUI("DistrictBackgroundImage", sceneRt);
                fondRt = (RectTransform)fondGo.transform;
                fondRt.anchorMin = fondRt.anchorMax = fondRt.pivot = new Vector2(0.5f, 0.5f);
                fondRt.anchoredPosition = Vector2.zero;
                Texture2D tex = bg.fond.texture;
                fondRt.sizeDelta = new Vector2(tex.width, tex.height) / scaleFactor;
                // round 4 (verdict ⊥) — snap explicite au pixel écran entier, voir SnapToScreenPixel.
                SnapToScreenPixel(fondRt);

                // ── Le titre ne doit pas être à cheval sur la couture du letterbox ────────────────
                // Le fond fait 1080 de large dans un viewport de 1200 : deux bandes sombres de 60 px.
                // Le titre, lui, s'alignait sur le bord de l'ÉCRAN — donc 65 % de son encre tombait
                // sur la bande (contraste 7,31:1) et 35 % sur le ciel peint (2,70:1). **Une rupture
                // de contraste de ×3 au milieu du même mot**, relevée par le juge visuel : le titre
                // n'appartenait ni au bandeau ni à l'art, il chevauchait la frontière des deux.
                //
                // Il s'aligne désormais sur le bord du FOND, plus la même gouttière. Le `Max` compte :
                // à une résolution où le fond est PLUS LARGE que le viewport, la bande est nulle ou
                // négative et le titre doit rester sur le bord de l'écran — sans ce garde-fou, on le
                // pousserait hors champ pour corriger un défaut qui n'existe pas là.
                float bandeLetterbox = Mathf.Max(0f, (root.rect.width - fondRt.sizeDelta.x) * 0.5f);
                float margeTitre = MafiaCleanCity.Shell.ShellChrome.GutterX + bandeLetterbox;
                titleRt.offsetMin = new Vector2(margeTitre, titleRt.offsetMin.y);
                titleRt.offsetMax = new Vector2(-margeTitre, titleRt.offsetMax.y);

                Image fondImg = fondGo.AddComponent<Image>();
                fondImg.sprite = bg.fond;
                fondImg.raycastTarget = false; // pp-F6 — le fond est inerte : ni Button ni état.
                // pp-F6 : le fond ne porte AUCUN enfant — bâtiments et calques d'état sont des
                // FRÈRES sous DistrictScene (construits ci-dessous), jamais des enfants de fondGo.

                // ── DistrictCells — le calque des bâtiments, CALQUÉ SUR LE FOND (2026-08-22) ──────
                // Défaut qui l'a rendu nécessaire : le fond fait 1080 de large dans un viewport de
                // 1200, donc deux bandes de 60 px, et du contenu de district y était DESSINÉ —
                // 427 lignes mesurées jusqu'à x=0, dont un marqueur de lieutenant entièrement hors
                // cadre. La garde qui existait (`JugeD2`) est structurellement AVEUGLE à ça : elle
                // prouve que le backdrop est DERRIÈRE et COUVRE, jamais que le premier plan reste
                // DEDANS.
                //
                // Ce nœud recopie EXACTEMENT le rect du fond — y compris son `anchoredPosition` LU
                // APRÈS `SnapToScreenPixel`, jamais un delta recalculé. Le nœud du fond, lui, n'est
                // pas touché : la bit-exactitude du transport est préservée par construction.
                // Le `RectMask2D` est posé plus bas (chunk C3), après que les cellules existent.
                // ①-4 (M9/D5) — la descente se voit dans la ville : la lueur du gyrophare, FRÈRE du fond (pp-F6 : le fond ne
                // porte aucun enfant), posée AVANT les cellules pour passer sous les marqueurs. Voir `Gyrophare`.
                gyrophare = Gyrophare.DoitSAllumer(LastHeat != null && LastHeat.escalated, mode, tex)
                    ? Gyrophare.Poser(sceneRt, fondRt, tex, scaleFactor) : null;

                cellsGo = NewUI("DistrictCells", sceneRt);
                cellsRt = (RectTransform)cellsGo.transform;
                cellsRt.anchorMin = cellsRt.anchorMax = cellsRt.pivot = new Vector2(0.5f, 0.5f);
                cellsRt.sizeDelta = fondRt.sizeDelta;
                cellsRt.anchoredPosition = fondRt.anchoredPosition;
            }
            else
            {
                // Repli déclaré — AUCUN fond rendu pour ce profil en vague 1 (§6 : seul verge-a a
                // une scène). PAS de taille native (rien à ancrer au centre) : confiné entre les
                // deux barres, EXACTEMENT comme le titre évite le TopBar (mêmes insets) — jamais un
                // Stretch(0,0) plein-root, qui chevaucherait TopBarSlot/TabBarRoot en bornes brutes
                // (mesuré : root/ContentSlot couvre le MÊME espace que les barres, la non-occlusion
                // du shell tient par l'ORDRE DE FRATRIE, pas par un ContentSlot rétréci —
                // AppShell.cs:29-33). C'est ce qui rend nav-F4 (extension district 3, profil
                // "tidewater", sans fond) VERTE — voir NavigationPlayModeTests.cs.
                // +2px de marge sous l'inset : `safeInsetBottom` seul plaçait le bord bas du repli
                // PILE sur le bord haut de TabBarRoot (mesuré : les deux bornes coïncidaient à
                // -271.71) — un contact exact que Bounds.Intersects() compte comme un chevauchement
                // (intervalle fermé). La marge garantit un écart STRICT, pas un artefact de bord.
                GameObject placeholderGo = NewUI("DistrictBackgroundPlaceholder", sceneRt);
                Stretch((RectTransform)placeholderGo.transform,
                    new Vector2(0f, safeInsetBottom + 2f), new Vector2(0f, -(8f + safeInsetTop + 32f)));
                Image placeholderImg = placeholderGo.AddComponent<Image>();
                placeholderImg.color = DesignTokens.Current.nightOutOfDistrictMuted;
                placeholderImg.raycastTarget = false;

                // Repli : `DistrictCells` existe quand même (le site de construction des cellules
                // n'a pas à connaître de branche), mais en CLONE de DistrictScene et SANS masque —
                // il n'y a aucun rect de fond à découper, donc rien à promettre. Conséquence voulue :
                // son `anchoredPosition` y vaut (0,0), ce qui fait retomber la correction du cadrage
                // ci-dessous sur sa valeur historique PAR LA FORMULE, sans branche.
                cellsGo = NewUI("DistrictCells", sceneRt);
                cellsRt = (RectTransform)cellsGo.transform;
                Stretch(cellsRt, Vector2.zero, Vector2.zero);
            }

            // C8-F2 (amendée, §Deviations) : unité = le bloc, jointure bâtiment→bloc pour situer
            // chaque bâtiment sur SA parcelle. §3 du design : Unity ne dessine plus QUE les
            // bâtiments — plus de silhouette pour les blocs vides (baqués dans le fond).
            var blockByBlockId = new Dictionary<int, DistrictInteriorBlockDto>();
            if (dto.blocks != null)
                foreach (DistrictInteriorBlockDto b in dto.blocks) blockByBlockId[b.block_id] = b;

            if (dto.buildings != null)
            {
                // Tri (y,x) conservé par précaution de profondeur visuelle (héritage de la revue ⊥
                // r4/r5 — deux bâtiments dont les sprites déborderaient l'un sur l'autre restent
                // dessinés arrière→avant) ; aucune falsifiable de ce chunk ne l'exige (les parcelles
                // sont espacées de 6,5 m, §3 — un chevauchement entre DEUX bâtiments joueur est un
                // cas non observé au J0), donc c'est un choix conservateur, pas une propriété testée.
                var ordered = new List<DistrictInteriorBuildingDto>(dto.buildings);
                var blockOf = new Dictionary<DistrictInteriorBuildingDto, DistrictInteriorBlockDto>();
                foreach (DistrictInteriorBuildingDto b in ordered)
                    if (blockByBlockId.TryGetValue(b.block_id, out DistrictInteriorBlockDto blk)) blockOf[b] = blk;
                ordered.Sort((a, b) =>
                {
                    bool ha = blockOf.TryGetValue(a, out DistrictInteriorBlockDto ba);
                    bool hb = blockOf.TryGetValue(b, out DistrictInteriorBlockDto bb);
                    if (!ha || !hb) return 0;
                    return ba.y != bb.y ? ba.y.CompareTo(bb.y) : ba.x.CompareTo(bb.x);
                });

                // Un bloc → la liste ORDONNÉE des identifiants de bâtiments qui l'occupent.
                var rangsParBloc = new Dictionary<int, List<string>>();
                foreach (DistrictInteriorBuildingDto b2 in ordered)
                {
                    if (!rangsParBloc.TryGetValue(b2.block_id, out List<string> l))
                        rangsParBloc[b2.block_id] = l = new List<string>();
                    l.Add(b2.building);
                }
                foreach (List<string> l in rangsParBloc.Values)
                    l.Sort(System.StringComparer.Ordinal);
                // ①-5 (r9 B1) — les TYPES d'une ancre partagée, dans l'ordre des rangs : un seul libellé les dira tous.
                var typeParBatiment = new Dictionary<string, string>();
                foreach (DistrictInteriorBuildingDto b3 in ordered) typeParBatiment[b3.building] = b3.operational_type;

                ancragesParPivot = 0; ancragesParGrille = 0; ancrages.Clear(); identitesBadges.Clear();
                foreach (DistrictInteriorBuildingDto building in ordered)
                {
                    if (!blockByBlockId.TryGetValue(building.block_id, out DistrictInteriorBlockDto block))
                        continue; // D2 garantit l'appartenance ; défensif.
                    // ⛔ L'ordre DANS le bloc doit être STABLE d'un run à l'autre, sinon deux
                    //    captures du même compte échangent deux bâtiments et un juge lit un
                    //    déplacement là où rien n'a bougé. `ordered` est trié sur (y,x) du BLOC :
                    //    à l'intérieur d'un bloc ces deux clés sont égales, donc le tri ne départage
                    //    rien et l'ordre serait celui du serveur. On classe donc sur l'identifiant.
                    int total = rangsParBloc.TryGetValue(building.block_id, out var rangs) ? rangs.Count : 1;
                    int rang = rangs != null ? rangs.IndexOf(building.building) : 0;
                    List<string> typesDeLAncre = rangs != null
                        ? rangs.ConvertAll(id => typeParBatiment.TryGetValue(id, out string t) ? t : null) : null;
                    GameObject cell = BuildBuildingCell(cellsRt, block.x, block.y, building, anchorMap, scaleFactor,
                                                        rang < 0 ? 0 : rang, total, typesDeLAncre);
                    cellulesParBatiment[building.building] = (RectTransform)cell.transform;   // ①-5 — M6
                    // ⚠️ AVANT CE LOT, AUCUN BÂTIMENT N'ÉTAIT CLIQUABLE — mesuré, zéro `Button` et
                    // zéro `onClick` dans tout l'écran principal du jeu. Le badge de possession
                    // était décoratif.
                    // La capture, elle, est un `Image` transparent posé sur la cellule : c'est LUI
                    // qui reçoit le toucher, parce que le fond pré-rendu est une seule image et que
                    // les bâtiments n'y sont pas des objets séparés. La cellule EST donc la seule
                    // géométrie qui sait où est ce bâtiment.
                    DistrictInteriorBuildingDto capture = building;   // capture de boucle explicite
                    Image zone = cell.AddComponent<Image>();
                    Color invisible = Color.white; invisible.a = 0f;
                    zone.color = invisible;
                    zone.raycastTarget = true;
                    Button tap = Retour.NouveauBouton(cell);
                    tap.transition = Selectable.Transition.None;
                    tap.targetGraphic = zone;
                    tap.onClick.AddListener(() => ToucherBatiment(capture));   // G2 (a) : re-toucher le bâtiment ouvert referme
                    RenderedBuildingCount++;
                    // `DistrictMapNavigation.Configure` attend ce point dans l'espace de DistrictScene ;
                    // la cellule est désormais relative au centre de `DistrictCells`, c'est-à-dire au
                    // centre du FOND. L'offset entre les deux repères est lu VIVANT sur `cellsRt` —
                    // jamais recopié, jamais une constante. Dans la branche de repli il vaut (0,0) et
                    // la somme retombe sur la valeur historique sans qu'aucune branche ne l'écrive.
                    playerBuildingLocalPositions.Add(
                        cellsRt.anchoredPosition + ((RectTransform)cell.transform).anchoredPosition);
                }
                // juge ① r14 B4 : un libellé posé sur un toit clair tombait à 3,25:1. Fond sombre discret sous le mot, opacité DÉRIVÉE pour 4,5:1.
                Color voileMot = DesignTokens.Current.hudBarGlassBottom;
                voileMot.a = MafiaCleanCity.Shell.ProceduralUI.AlphaPourContrasteGaranti(
                    DesignTokens.Current.onSurfacePrimary, voileMot, 4.5f, out _, out _);
                DegagerLesLibelles(cellsRt, new Vector2(FD(LibelleFondMargeXCss), FD(LibelleFondMargeYCss)),
                    MafiaCleanCity.Shell.ProceduralUI.RoundedRectMask(FDi(LibelleFondRayonCss)), voileMot);

                // ⛔⛔ L'INVENTAIRE DE LA HIÉRARCHIE — le seul instrument qui puisse voir ce qu'aucun
                //    `grep` ne trouvera. Un juge ⊥ a mesuré les badges sur une maille de pas
                //    `hauteur d'écran / 10`, et le balayage du code rend ZÉRO partout : pas de
                //    `Screen.height`, pas de `/10`, pas de `GridLayoutGroup`, dans tout
                //    `Assets/Scripts`. Le modèle qui prédit les DIX abscisses mesurées aux deux
                //    résolutions, sans aucun paramètre libre, est un conteneur CARRÉ de côté égal à
                //    la hauteur d'écran, centré sur la demi-largeur, avec des enfants à ancres
                //    fractionnaires multiples de 0,1.
                //    ⇒ *Une fraction d'ancre vit dans le `RectTransform`, donc dans la scène — pas
                //      dans le code.* C'est précisément la classe de placement qu'une recherche
                //      textuelle ne peut pas voir, par construction. L'inventaire la confirme ou la
                //      réfute ; il ne la suppose pas.
                var pile = new System.Text.StringBuilder("[HIÉRARCHIE]");
                for (Transform t = cellsRt; t != null; t = t.parent)
                {
                    var r = t as RectTransform;
                    if (r == null) { pile.Append($" ← {t.name}(non-Rect)"); continue; }
                    pile.Append($" ← {t.name} anc[{r.anchorMin.x:0.###},{r.anchorMin.y:0.###}]"
                                + $"[{r.anchorMax.x:0.###},{r.anchorMax.y:0.###}]"
                                + $" sd[{r.sizeDelta.x:0.#},{r.sizeDelta.y:0.#}]"
                                + $" rect[{r.rect.width:0.#}x{r.rect.height:0.#}]"
                                + $" sc[{t.localScale.x:0.###}]");
                }
                Debug.Log(pile.ToString());
                Debug.Log($"[IDENTITÉ-BADGE] {identitesBadges.Count} badge(s) · {string.Join(" · ", identitesBadges)}");

                // ⛔⛔ LA GARDE DE BORNES — une PROPRIÉTÉ, pas un compte, et elle ferme la CLASSE.
                //    Mesuré le 2026-09-07 : 4 badges de possession sur 11 sont posés HORS CADRE
                //    (x = −83, −70, −71 ; y = −56,9). Construits, positionnés, invisibles. Un
                //    joueur qui possède ces bâtiments ne voit rien, et rien ne le lui dit.
                //    ⛔ AUCUNE falsifiable ne pouvait le voir : elles comptent des NŒUDS
                //    (« 2 affectations ⇒ 2 marqueurs »), jamais des PIXELS VISIBLES.
                //    ★★ Et c'est MOT POUR MOT le défaut que `BuildLieutenantMarkers` documente
                //    pour les MARQUEURS en août — « les trois falsifiables qui existaient étaient
                //    VERTES pendant ce temps » — jamais fermé du côté des BADGES. *Le correctif
                //    d'août a écrit sa propre classe dans son commentaire et ne l'a pas fermée ;
                //    personne n'est allé voir le jumeau.* Poser ici une garde sur les seuls badges
                //    referait la même faute un cran plus loin : la garde porte donc sur TOUT nœud
                //    d'interface positionné, quel qu'il soit.
                var canvasRt = cellsRt.GetComponentInParent<Canvas>()?.transform as RectTransform;
                if (canvasRt != null)
                {
                    // ⛔⛔ LE CADRE EST CELUI DU CANVAS, PAS `Screen` — et ma première version a fait
                    //    l'erreur exacte que ce fil passe la nuit à diagnostiquer chez les autres.
                    //    En batchmode `Screen` vaut 640×480 (la vue de jeu par défaut) pendant que
                    //    `CapturerA` rend hors écran à 1080×1920 : la garde a rapporté 66 puis
                    //    71 nœuds « hors cadre » qui sont parfaitement visibles sur la planche.
                    //    *Un instrument bâti sur la mauvaise grandeur accuse au hasard, et il accuse
                    //    beaucoup* — 71 faux positifs auraient noyé les 4 vrais.
                    //    ⇒ Le cadre qui compte est celui où le rendu a lieu : les coins du CANVAS.
                    Vector3[] coinsCadre = new Vector3[4];
                    canvasRt.GetWorldCorners(coinsCadre);
                    var cadre = new Rect(coinsCadre[0].x, coinsCadre[0].y,
                                         coinsCadre[2].x - coinsCadre[0].x,
                                         coinsCadre[2].y - coinsCadre[0].y);
                    horsCadre.Clear();
                    foreach (var rt in canvasRt.GetComponentsInChildren<RectTransform>(false))
                    {
                        var g = rt.GetComponent<UnityEngine.UI.Graphic>();
                        // ⚠️ On ne juge que ce qui DESSINE et qui est ACTIF : un conteneur vide hors
                        //    cadre ne trompe personne, et un objet désactivé n'est pas un défaut.
                        if (g == null || !g.enabled || !g.gameObject.activeInHierarchy) continue;
                        Vector3[] c = new Vector3[4];
                        rt.GetWorldCorners(c);
                        var r = new Rect(c[0].x, c[0].y, c[2].x - c[0].x, c[2].y - c[0].y);
                        // ⛔ ENTIÈREMENT dehors, jamais « déborde un peu » : un élément partiellement
                        //    coupé peut être voulu (défilement, animation d'entrée). Ce qui n'est
                        //    jamais voulu, c'est un objet dont AUCUN pixel n'atteint le cadre.
                        if (!r.Overlaps(cadre)) horsCadre.Add($"{rt.name}@[{r.x:0.#},{r.y:0.#}]");
                    }
                    Debug.Log($"[HORS-CADRE] {horsCadre.Count} nœud(s) dessinant ENTIÈREMENT hors du "
                              + $"cadre CANVAS [{cadre.width:0.#}x{cadre.height:0.#}] (et non `Screen`, "
                              + $"qui vaut {Screen.width}x{Screen.height} en batchmode)"
                              + (horsCadre.Count > 0 ? " ⚠️ invisibles pour le joueur : " + string.Join(" · ", horsCadre) : ""));
                }
                Debug.Log($"[HIÉRARCHIE] Screen={Screen.width}x{Screen.height} · scaleFactor={scaleFactor:0.######} "
                          + $"· un conteneur CARRÉ de côté H ferait rect[{Screen.height / scaleFactor:0.#}] en unités canvas");

                Debug.Log($"[ANCRAGE] {ancragesParPivot} cellule(s) posée(s) sur `pivot_px`, "
                          + $"{ancragesParGrille} sur la GRILLE DE SECOURS "
                          + $"(carte d'ancrage {(anchorMap?.parcelles == null ? "ABSENTE" : anchorMap.parcelles.Length + " parcelles")})"
                          + (ancragesParGrille > 0
                             ? " ⚠️ une cellule sur la grille de secours n'est PAS sur son bâtiment"
                             : "")
                          + $"\n[ANCRAGE] blocs distincts={new System.Collections.Generic.HashSet<string>(ancrages).Count} "
                          + $"sur {ancrages.Count} cellule(s) — deux cellules au MÊME bloc se superposent au pixel près"
                          + $"\n[ANCRAGE] {string.Join(" · ", ancrages)}");            }

            // nav-district — pièce manquante mesurée (le fond fait 1920px de haut, la fenêtre n'en
            // montre que 720, sans aucun mécanisme de défilement — Tools/district-v2-reimport-
            // implementation-notes.md §6 Défaut 2). Attaché sur DistrictScene lui-même : fond ET
            // bâtiments sont ses enfants directs/indirects, donc "suivent le fond" est une propriété
            // de la HIÉRARCHIE (une similitude 2D appliquée au parent commun), jamais une
            // synchronisation ajoutée après coup — voir DistrictMapNavigation.cs. AUCUNE navigation
            // n'est attachée si ce profil n'a pas de fond réel (fondRt == null, repli confiné,
            // §Deviations nav-district #1) : rien à borner, rien à faire suivre.
            MapNavigation = null;
            if (fondRt != null)
            {
                MapNavigation = sceneGo.AddComponent<DistrictMapNavigation>();
                // Cadrage initial (§ livrable 4) : barycentre des bâtiments du joueur s'il en a,
                // sinon le centre du fond (0,0 local — repli byte-identique à l'historique
                // pré-navigation, jamais un cadrage inventé sans donnée).
                Vector2 initialFocus = Vector2.zero;
                if (playerBuildingLocalPositions.Count > 0)
                {
                    Vector2 sum = Vector2.zero;
                    foreach (Vector2 p in playerBuildingLocalPositions) sum += p;
                    initialFocus = sum / playerBuildingLocalPositions.Count;
                }
                MapNavigation.Configure(fondRt, initialFocus);
                MapNavigation.OnToucheSol += QuandLeSolEstTouche;   // G2 (b) : toucher le sol referme la fiche
            }

            // nav-district — le titre est du CHROME (voir le commentaire au début de cette méthode) :
            // toujours DERNIER sibling de `root`, donc rendu AU-DESSUS de DistrictScene quel que soit
            // ce que la navigation lui fait faire visuellement. root.childCount reste 2 (pp-F5) — cet
            // appel réordonne, ne recompte pas.
            // ⛔⛔ LE TITRE N'AVAIT AUCUN FOND, et son contour ne pouvait pas en tenir lieu.
            // Mesuré le 2026-09-06 : le titre rend **1,70:1** sur son fond médian (1,59:1 au pire
            // cas) là où le plancher est 4,5:1 — un juge ⊥ avait mesuré 1,58:1, reproduit par un
            // instrument indépendant. Le contour EXISTE (l'anneau collé au glyphe rend ΔL = −6,9
            // vs l'art alentour, donc `ApplyTitleShadow` agit) et il est d'un ordre de grandeur
            // trop faible. Le durcir est le mauvais geste, déjà mesuré ailleurs dans ce dépôt : un
            // contour tracé à l'intérieur du bord ronge la lettre sans jamais devenir sombre.
            //
            // ⚠️⚠️ DEUX VERSIONS FAUSSES AVANT CELLE-CI, et toutes deux « complètes » à la lecture :
            //   (1) le voile posé en PREMIER frère — enterré sous l'art, qui est peint après ;
            //   (2) le voile dimensionné depuis les MÊMES constantes que le titre — il couvrait
            //       y 316..480 pour un titre à y 322..338, donc il était opaque AU-DESSUS du titre
            //       et transparent DESSUS.
            //   Les deux fois, le contraste est resté **1,70:1 au centième près**. *Le seul signe
            //   disponible était que le nombre ne bougeait pas du tout* — et il a fallu imprimer
            //   les DEUX rects en coordonnées monde pour le voir, au lieu de les déduire de leurs
            //   ancres. Le socle le dit : une grandeur qui existe comme objet se MESURE sur
            //   l'objet.
            // ⇒ D'où la forme retenue : le voile est ancré sur le RECT DU TITRE, jamais recalculé
            //   depuis ses constantes — il ne peut plus dériver de lui. Son opacité est DÉRIVÉE
            //   (la plus petite qui garantisse 4,5:1 à l'encre du titre sur le fond de référence le
            //   plus clair), jamais réglée jusqu'à ce que la garde passe.
            {
                Color voileTitre = DesignTokens.Current.hudBarGlassBottom;
                Color fondPireTitre; float contrasteTitre;
                voileTitre.a = MafiaCleanCity.Shell.ProceduralUI.AlphaPourContrasteGaranti(
                    DesignTokens.Current.hudCreme, voileTitre, 4.5f, out fondPireTitre, out contrasteTitre);
                Color evanoui = voileTitre; evanoui.a = 0f;

                var voileGo = new GameObject("TitreVoile", typeof(RectTransform), typeof(CanvasRenderer));
                voileGo.transform.SetParent(root.transform, false);
                var voileRt = (RectTransform)voileGo.transform;
                var titreRt2 = (RectTransform)title.transform;
                voileRt.anchorMin = new Vector2(0f, titreRt2.anchorMin.y);
                voileRt.anchorMax = new Vector2(1f, titreRt2.anchorMax.y);
                voileRt.pivot = titreRt2.pivot;
                // Pleine largeur (un voile qui s'arrête avant le bord rouvre l'interstice) et
                // débordant du titre d'une marge de chaque côté en hauteur.
                const float MargeVoileTitre = 10f;
                voileRt.sizeDelta = new Vector2(0f, titreRt2.rect.height + 2f * MargeVoileTitre);
                voileRt.anchoredPosition = new Vector2(0f, titreRt2.anchoredPosition.y + MargeVoileTitre);

                var voileImg = voileGo.AddComponent<Image>();
                // Plein sur toute la hauteur du titre, estompé sur les derniers 18 % seulement :
                // un fond franc là où l'encre est, un bord adouci pour ne pas trancher sur l'art.
                voileImg.sprite = MafiaCleanCity.Shell.ProceduralUI.VerticalGradientPalierEnHaut(
                    64, voileTitre, evanoui, 0.82f);
                voileImg.type = Image.Type.Simple;
                voileImg.color = Color.white;
                voileImg.raycastTarget = false;
                voileGo.AddComponent<LayoutElement>().ignoreLayout = true;
                Debug.Log($"[TITRE-VOILE] α dérivé={voileTitre.a:F4} pour 4,5:1 sur le fond le plus "
                          + $"clair ({fondPireTitre.r:F2},{fondPireTitre.g:F2},{fondPireTitre.b:F2}) "
                          + $"⇒ contraste garanti {contrasteTitre:F2}:1");
                // Le fond juste SOUS le titre, tous deux au-dessus de la scène : deux appels dans
                // cet ordre, et l'ORDRE est la garantie — pas un compte d'enfants.
                voileGo.transform.SetAsLastSibling();
            }
            title.transform.SetAsLastSibling();
            // Les DEUX rects imprimés, en coordonnées MONDE : la seule façon de savoir si le fond
            // couvre le titre. Les déduire de leurs ancres m'a fait poser deux versions fausses.
            {
                var cT = new Vector3[4]; ((RectTransform)title.transform).GetWorldCorners(cT);
                Debug.Log($"[TITRE-GEOM] titre monde y {cT[0].y:F1}..{cT[1].y:F1} x {cT[0].x:F1}..{cT[2].x:F1}");
                Transform vv = root.transform.Find("TitreVoile");
                if (vv != null) { var cV = new Vector3[4]; ((RectTransform)vv).GetWorldCorners(cV);
                    Debug.Log($"[TITRE-GEOM] voile monde y {cV[0].y:F1}..{cV[1].y:F1} x {cV[0].x:F1}..{cV[2].x:F1} · index {vv.GetSiblingIndex()}/{root.transform.childCount}"); }
                else Debug.Log("[TITRE-GEOM] voile ABSENT");
            }
        }

        // Alphas de COMPOSITE de l'ombre de contact (revue ⊥ r5 (a)) — publics : R2F2 mesure la
        // couleur COMPOSÉE Lerp(sol, socle, SocleCoreAlpha), jamais le token nu (une ombre
        // translucide rendrait sinon la garde verte sur une ombre invisible). Inchangés par P3.
        public const float SocleCoreAlpha = 0.45f;
        public const float SocleMidAlpha = 0.28f;
        public const float SocleOuterAlpha = 0.15f;

        /// <summary>P3 — construit l'ancre d'un bâtiment joueur : un conteneur `Cell_{x}_{y}` (nom
        /// INCHANGÉ, voir le commentaire de tête de fichier) dimensionné sur la taille NATIVE
        /// compensée du sprite lui-même (plus de grille uniforme — l'échelle et la position viennent
        /// du fond, §2.2) et positionné au pixel `pivot_px` lu dans <paramref name="anchorMap"/>
        /// (pp-F2/F-calage) — ou une grille de secours déterministe si ce bloc n'a pas d'ancre
        /// (profil sans fond en vague 1 : voir RenderNightDiorama et implementation-notes.md).</summary>
        // Compteurs de RÉGIME d'ancrage — remis à zéro à chaque rendu, imprimés après la boucle.
        private int ancragesParPivot, ancragesParGrille;
        private readonly System.Collections.Generic.List<string> ancrages = new System.Collections.Generic.List<string>();
        private readonly System.Collections.Generic.List<string> identitesBadges = new System.Collections.Generic.List<string>();
        /// <summary>Les nœuds qui DESSINENT entièrement hors du cadre — publié pour qu'une garde
        /// puisse l'asserter sans re-parcourir l'arbre, et pour que le compte soit lisible.</summary>
        private readonly System.Collections.Generic.List<string> horsCadre = new System.Collections.Generic.List<string>();
        public System.Collections.Generic.IReadOnlyList<string> NoeudsHorsCadre => horsCadre;

        private GameObject BuildBuildingCell(RectTransform sceneRt, int x, int y, DistrictInteriorBuildingDto building,
            DistrictBackgroundAnchorDto anchorMap, float scaleFactor, int rangDansBloc = 0, int totalDansBloc = 1,
            IList<string> typesDeLAncre = null)
        {
            BuildingSpriteSlots slots = BuildingSpriteSlots.Current;
            Sprite baseSprite = slots != null ? slots.Resolve(building.operational_type) : null;

            // Taille de l'ancre = taille NATIVE compensée du sprite (pp-F3 : facteur 1,000, le sceau
            // "échelle" r5-r6 transféré ici). Repli défensif à 64px SI Resolve() ne rend rien — table
            // TOTALE (C6-F4) donc en pratique jamais atteint tant que l'asset est chargé.
            Vector2 cellSize = baseSprite != null
                ? new Vector2(baseSprite.rect.width, baseSprite.rect.height) / scaleFactor
                : new Vector2(64f, 64f) / scaleFactor;

            Vector2? pivotLocal = DistrictBackgroundAnchor.PivotLocalForBlock(anchorMap, x, y, scaleFactor);
            // Repli déclaré si ce bloc n'a pas d'ancre — grille de secours DÉTERMINISTE, jamais
            // testée au pixel près (seul verge/district 16 porte pp-F2 — voir implementation-notes.md
            // § Deviations). Elle garde néanmoins C9/C10/lieutenant-markers vivants pour tout profil
            // synthétique de test (ex. "lattice") qui n'a pas de fond en vague 1.
            // ⛔⛔ UN DISPOSITIF CONDITIONNEL DOIT DÉCLARER SON RÉGIME. Mesuré le 2026-09-07 : un
            //    juge ⊥ a trouvé les 11 centres de badge EXACTEMENT sur une maille régulière
            //    (résidu 0,0000 px), pendant que l'atelier mesurait les 51 ancres du fichier à
            //    0,00 m de leur bâtiment. **Les deux mesures étaient justes** — et personne ne
            //    pouvait les départager, parce que RIEN ne disait quelle branche avait servi.
            //    Une régularité parfaite ne peut pas venir des pivots (mesuré : 51 abscisses
            //    distinctes, 20 pas différents) ; elle ne peut venir que de la grille ci-dessous.
            //    Le compte imprimé ferme la question en un run au lieu d'une hypothèse de plus.
            if (pivotLocal.HasValue) ancragesParPivot++; else ancragesParGrille++;
            // ⛔ ET LES VALEURS, PAS SEULEMENT LA BRANCHE. Déclarer quelle branche a servi laisse
            //    encore la moitié du chemin dans le noir : *une branche vérifiée avec des données
            //    non vérifiées ne prouve rien sur le résultat*. Deux lectures restaient compatibles
            //    avec « 13/13 sur pivot » — que les pivots lus soient eux-mêmes une maille, ou que
            //    l'objet mesuré ne soit pas la cellule. On imprime donc le bloc, le pivot LU et la
            //    position POSÉE, pour que la maille se voie ou s'infirme sans une hypothèse de plus.
            DistrictBackgroundParcelDto parcelleLue = DistrictBackgroundAnchor.FindParcel(anchorMap, x, y);
            ancrages.Add($"({x},{y})"
                         + (parcelleLue?.pivot_px != null && parcelleLue.pivot_px.Length >= 2
                            ? $" px[{parcelleLue.pivot_px[0]:0.0},{parcelleLue.pivot_px[1]:0.0}]"
                            : " GRILLE"));
            Vector2 localPos = pivotLocal ?? new Vector2(x * 100f, -y * 100f);
            float xAncre = localPos.x;   // ①-5 — le libellé d'une ancre partagée se centre sur L'ANCRE, pas sur une cellule étalée
            // ⛔ DEUX BÂTIMENTS D'UN MÊME BLOC PARTAGENT LEUR PIVOT — `FindParcel` est clé par (x,y).
            //    Mesuré en jeu le 2026-09-07 : 13 bâtiments pour 11 blocs distincts. Sans cet
            //    étalement ils se posent AU MÊME PIXEL : un seul bâtiment visible, les libellés en
            //    pâté, et les marqueurs de lieutenant de l'un empilés sur l'autre.
            //    ★ Aucun écart entre ANCRES ne peut réparer ça : la superposition est une propriété
            //      de la CLÉ, pas des ancres. Le semis d'ancres ne l'atteint donc pas.
            //    L'étalement est en pixels IMAGE : il se convertit par le même `scaleFactor` que le
            //    pivot, sinon il vaudrait autre chose à chaque résolution.
            localPos.x += DistrictBackgroundAnchor.EtalementDansParcelle(
                parcelleLue, rangDansBloc, totalDansBloc, cellSize.x * scaleFactor) / scaleFactor;

            // Le NOM doit rester unique, sinon l'appariement par nom cesse d'apparier sans le dire
            // (`DistrictInteriorLieutenantMarkersPlayModeTests` a dû cesser de prendre le premier
            // venu pour cette raison exacte). Le mono-occupant garde `Cell_x_y` mot pour mot : les
            // six sites de test qui le cherchent par ce nom ne bougent pas.
            string nomCellule = totalDansBloc > 1 && rangDansBloc > 0
                ? $"Cell_{x}_{y}_{rangDansBloc + 1}" : $"Cell_{x}_{y}";
            GameObject cell = NewUI(nomCellule, sceneRt);
            RectTransform cellRt = (RectTransform)cell.transform;
            cellRt.anchorMin = cellRt.anchorMax = new Vector2(0.5f, 0.5f);
            cellRt.pivot = new Vector2(0.5f, 0f); // bas-centre — §4 : "le pivot bas-centre du sprite s'y pose"
            cellRt.sizeDelta = cellSize;
            cellRt.anchoredPosition = localPos;
            // I2 (round 4, verdict ⊥) — `pivot_px` est fractionnaire (ex. 150.87, 547.45) et
            // PixelToFondLocal divise par scaleFactor sans arrondir : snap explicite au pixel écran
            // entier, MÊME mécanisme que le fond (SnapToScreenPixel), pour que l'ancrage du bâtiment
            // ne réintroduise pas la phase sous-pixel que le fond vient de corriger.
            SnapToScreenPixel(cellRt);

            float cellW = cellSize.x, cellH = cellSize.y;

            // Socle — plinthe/ombre de contact sous le bâtiment (survit au pivot — seul le facteur
            // `k` est retiré, §2.2). Largeur = 70% du FOOTPRINT réel (JUGE-D4, audit visuel
            // 2026-08-21, Défaut 4 — AMENDÉ : était 70% de cellW, la largeur du FICHIER. Pour un
            // sprite dont le contenu opaque ne couvre PAS toute cette largeur (annexe détachée avec
            // un grand vide entre les deux — mesuré sur "usine"/lab — ou une marge basse qui dépasse
            // la bande que Socle occupe — mesuré sur "residentiel3"/cash_safehouse, AUCUNE couverture
            // du tout), le Socle débordait dans le vide et devenait une plaque semi-transparente
            // flottante, screen-aligned, sans rapport avec aucune parcelle — voir
            // BuildingSpriteSlots.FootprintOverride pour les 4 mesures et implementation-notes.md.
            // `footprint.widthPx==0` (type non mesuré) retombe EXACTEMENT sur le calcul historique —
            // cellW porte déjà le repli défensif ci-dessus, offset/marge restent (0,0).
            BuildingSpriteSlots.FootprintOverride footprint = slots != null
                ? slots.ResolveFootprint(building.operational_type)
                : new BuildingSpriteSlots.FootprintOverride();
            float footprintW = footprint.widthPx > 0f ? footprint.widthPx / scaleFactor : cellW;
            float footprintOffsetX = footprint.centerOffsetPx / scaleFactor;
            float footprintBottomMargin = footprint.bottomMarginPx / scaleFactor;

            // Même raison que le sprite ci-dessous : une ombre de contact sous un bâtiment que le
            // fond peint déjà (avec SA propre ombre, cohérente avec la lumière du rendu) ne serait
            // qu'une tache posée à côté de la vraie.
            GameObject socle = NewUI("Socle", cell.transform);
            RectTransform socleRt = (RectTransform)socle.transform;
            socleRt.anchorMin = socleRt.anchorMax = new Vector2(0.5f, 0f);
            socleRt.pivot = new Vector2(0.5f, 0f);
            float socleW = footprintW * 0.7f;
            socleRt.sizeDelta = new Vector2(socleW, cellH * 0.2f);
            // Recentré sur le contenu opaque (footprintOffsetX) et remonté au-dessus de la marge
            // basse vide du fichier (footprintBottomMargin) — les deux valent 0 pour un type non
            // mesuré, byte-identique au Vector2.zero historique.
            socleRt.anchoredPosition = new Vector2(footprintOffsetX, footprintBottomMargin);
            Color socleTeinte = DesignTokens.Current.nightSocle;
            float aCouche1 = SocleOuterAlpha;
            float aCouche2 = 1f - (1f - SocleMidAlpha) / (1f - SocleOuterAlpha);
            float aCouche3 = 1f - (1f - SocleCoreAlpha) / (1f - SocleMidAlpha);
            var bandes = new (string nom, float wFrac, float hFrac, float aCouche)[]
            {
                ("SocleOuter", 1.00f, 1.00f, aCouche1),
                ("SocleMid",   0.72f, 0.80f, aCouche2),
                ("SocleCore",  0.45f, 0.60f, aCouche3),
            };
            foreach (var bande in bandes)
            {
                GameObject go = NewUI(bande.nom, socle.transform);
                RectTransform brt = (RectTransform)go.transform;
                brt.anchorMin = brt.anchorMax = new Vector2(0.5f, 0f);
                brt.pivot = new Vector2(0.5f, 0f);
                brt.sizeDelta = new Vector2(socleW * bande.wFrac, cellH * 0.2f * bande.hFrac);
                brt.anchoredPosition = Vector2.zero;
                Image bimg = go.AddComponent<Image>();
                bimg.color = new Color(socleTeinte.r, socleTeinte.g, socleTeinte.b, bande.aCouche);
                bimg.raycastTarget = false;
                bimg.enabled = !FondPorteDejaLesBatiments;  // le fond peint déjà SON ombre
            }

            // Sprite — pp-F3 : ZÉRO rescale, remplit SA propre ancre exactement (Cell est
            // dimensionnée sur le sprite lui-même) : le pivot bas-centre du sprite tombe donc PILE
            // sur pivot_px (§4), sans le décalage vertical `CellSize*0.18f` de l'ancien k.
            GameObject spriteGo = NewUI("BuildingSprite", cell.transform);
            RectTransform spriteRt = (RectTransform)spriteGo.transform;
            Image spriteImg = spriteGo.AddComponent<Image>();
            // ⛔ ARBITRAGE USER (2026-08-22) — « tout doit être construit, on n'est pas un city
            // builder », et plus tôt dans le même chantier : « garder la ville intacte, le sprite du
            // joueur se pose PAR-DESSUS le bâtiment existant ».
            //
            // Le fond livré porte désormais le rendu COMPLET du district (bâtiments présents), et non
            // plus la « plaque » dont `parcelles.py` avait retiré tout volume couvrant une parcelle.
            // Le bâtiment d'une parcelle est donc DÉJÀ peint, avec la bonne lumière, la bonne ombre
            // et le bon point de vue. Redessiner par-dessus un sprite re-rendu produisait deux
            // bâtiments au même endroit — mesuré : 7,26 % de la zone de jeu différait du fond, tout
            // entier concentré sur les 4 bâtiments du kit de départ.
            //
            // Ce que Unity dessine ici n'est donc plus le BÂTIMENT mais ce qui le qualifie :
            // possession, état, affectation de lieutenant. Le nœud reste en place (les gardes
            // structurelles le cherchent, et les calques d'état s'y accrochent) ; c'est son IMAGE
            // qui s'efface.
            spriteImg.enabled = !FondPorteDejaLesBatiments;
            if (baseSprite != null)
            {
                spriteImg.sprite = baseSprite;
                Stretch(spriteRt, Vector2.zero, Vector2.zero); // == Cell exactement (facteur 1,000, pp-F3)
            }
            else
            {
                Stretch(spriteRt, new Vector2(3, 3), new Vector2(-3, -3));
                spriteImg.preserveAspect = true;
            }

            // Libellé — quand l'art manque OU quand le sprite est le REPLI partagé (revue ⊥ r5,
            // IMPORTANT) : Resolve ne rend JAMAIS null (table totale C6-F4), donc la branche null
            // seule était morte, et 6 types tombant sur fallback rendaient le même sprite sans
            // aucun discriminant. Le libellé est le discriminant du repli. Inchangé par P3.
            // ⛔⛔ CETTE CONDITION ÉTAIT UN ÉNONCÉ DATÉ EN FORME DE `if` — corrigé le 2026-09-07.
            //    Écrite quand le sprite ÉTAIT dessiné, elle disait : « le libellé ne sert que pour
            //    le repli, les autres types se reconnaissent à leur image ». Vraie à sa date.
            //    Puis l'arbitrage user du 2026-08-22 a éteint l'image (`FondPorteDejaLesBatiments`,
            //    voir :832-841 — redessiner produisait deux bâtiments au même endroit), et
            //    personne n'est revenu ici : le prédicat est resté syntaxiquement valide et
            //    sémantiquement INVERSÉ. Mesuré : les 6 types SANS art portaient un libellé, et les
            //    7 types AVEC art — laboratoire, planque, serre, coffre, point de vente — n'avaient
            //    NI sprite NI libellé. À l'écran, le même bâtiment anonyme du fond.
            //    ⇒ *Aucune garde ne voit ça : la condition compile, et sa valeur de vérité a changé
            //      sous elle.* C'est la version EN CODE du piège de l'énoncé daté.
            //
            // ⇒ La condition exprime désormais la PROPRIÉTÉ et non le cas observé : le libellé est
            //    nécessaire dès que le sprite ne discrimine pas. Elle reste donc juste dans les DEUX
            //    régimes — si le drapeau rebascule un jour, le libellé se retire de lui-même pour
            //    les types qui redeviennent reconnaissables à leur image. C'est la forme
            //    auto-invalidante qui manquait, obtenue sans test parce qu'elle tient dans le
            //    prédicat lui-même.
            bool spriteDiscrimine = !FondPorteDejaLesBatiments
                                    && baseSprite != null
                                    && (slots == null || baseSprite != slots.fallback);
            // ①-5 (r9 B1) — UN libellé par ANCRE. Deux bâtiments d'un même bloc partagent leur pivot ; l'étalement
            // (`EtalementDansParcelle`) écarte leurs CELLULES dans la largeur de la parcelle, mais un libellé est plus large que
            // cet écart : les deux mots se chevauchaient toujours (le « pâté » de B03). Le premier rang porte donc le libellé
            // de l'ancre, qui nomme chaque type UNE fois (un par ligne) ; les autres rangs n'en portent pas.
            List<string> motsDeLAncre = LibellesDeLAncre(typesDeLAncre, building.operational_type, totalDansBloc);
            if (!spriteDiscrimine && rangDansBloc == 0)
            {
                TextMeshProUGUI label = NewText("TypeLabel", cell.transform, string.Join("\n", motsDeLAncre),
                    9, TextAlignmentOptions.Top);
                // ①-5 (r9 B3) — le corps était 9 unités de CANVAS, pas 9 px de maquette : capitale mesurée à 1,81 CSS (5 px),
                // 29 % des libellés du dock du canon (6,33 CSS). Le corps passe par `EchelleMaquette`, comme la fiche : 9 px
                // CSS (capitale ≈ 6,3 CSS, celle du dock). Une ligne par mot, jamais coupée : la boîte suit le texte.
                label.fontSize = FD(9f);
                label.enableWordWrapping = false;
                label.overflowMode = TextOverflowModes.Overflow;
                Vector2 encre = label.GetPreferredValues(label.text);
                float largeurLabel = Mathf.Max(cellW, encre.x);
                float hauteurLabel = Mathf.Max(cellH * 0.2f, encre.y);
                RectTransform labelRt = (RectTransform)label.transform;
                labelRt.anchorMin = labelRt.anchorMax = new Vector2(0.5f, 0f);
                labelRt.pivot = new Vector2(0.5f, 1f);
                labelRt.sizeDelta = new Vector2(largeurLabel, hauteurLabel);
                // ⛔ LE LIBELLÉ SE PLIE, L'ANCRE NON. Une parcelle du fond est à 2,66 px du bord
                //    (mesuré sur `VERGE_D_JOUR_FINAL.json`), et le semis en rapproche d'autres :
                //    un libellé centré sur elle sort du cadre et devient illisible. Borner le
                //    BÂTIMENT le sortirait de son ancre — c'est-à-dire défaire le troc de
                //    l'atelier (23 ancres remises sur la chaussée contre 4 libellés rognés).
                //    ★ L'ancre dit OÙ EST le bâtiment : une donnée du monde. Le libellé dit
                //      COMMENT ON LE NOMME : une contrainte de mise en page. Seul le second se plie.
                //    Le décalage est RELATIF à la cellule (le libellé en est enfant), donc on pose
                //    l'écart entre le centre replié et le centre réel.
                float demiCadreX = anchorMap?.image != null && scaleFactor > 0f
                    ? (anchorMap.image.w / scaleFactor) * 0.5f : 0f;
                float replieX = DistrictBackgroundAnchor.ReplierDansLeCadre(xAncre, largeurLabel, demiCadreX);
                // juge ① r13 A1 (22/12) : le badge est à l'ancre et ne bouge pas — c'est le mot qui passe DESSOUS (bord haut sous l'anneau de sélection).
                labelRt.anchoredPosition = new Vector2(replieX - localPos.x, HautDuLibelleY);
                label.color = DesignTokens.Current.onSurfacePrimary;
                TrackText(label);

                // ── LE GLYPHE DE TYPE, au-dessus du libellé (2026-09-07) ────────────────────────
                // Arbitrage de DA : LIBELLÉ D'ABORD, GLYPHE ENSUITE, JAMAIS GLYPHE SEUL. Sur les
                // 11 icônes produites, 2 seulement parlent d'elles-mêmes (l'épingle, la maison
                // pleine) — un hexagone ne dit pas « laboratoire », un écusson ne dit pas
                // « planque ». Le libellé NOMME, le glyphe fait RECONNAÎTRE au coup d'œil suivant :
                // ils se complètent, ils ne se remplacent pas. Le glyphe est donc ajouté SANS rien
                // retirer au libellé, et son absence n'enlève rien à ce qui est lisible.
                //
                // ⛔ `null` EST TRAITÉ EN MASQUANT, jamais par un repli partagé. `specialized_lab`
                //    n'a pas d'icône (couverture 11/12) : lui donner le glyphe d'un voisin
                //    remettrait deux types sous la même image — le défaut exact que le libellé
                //    ci-dessus existe pour réparer. Un glyphe faux est pire qu'un glyphe absent.
                // ①-5 — une ancre qui porte PLUSIEURS types n'a pas de glyphe : celui d'un seul mentirait sur les autres.
                Sprite glyphe = motsDeLAncre.Count == 1 ? BuildingIcons.Pour(building.operational_type) : null;
                if (glyphe != null)
                {
                    var iconGo = new GameObject("TypeIcon", typeof(RectTransform));
                    iconGo.transform.SetParent(cell.transform, false);
                    Image iconImg = iconGo.AddComponent<Image>();
                    iconImg.sprite = glyphe;
                    iconImg.preserveAspect = true;
                    iconImg.color = DesignTokens.Current.onSurfacePrimary;
                    // ⚠️ Carré, borné par la DEUX dimensions de la cellule : les cellules mesurées
                    //    vont de 105 à 460 px de large, et un glyphe dimensionné sur la seule
                    //    largeur déborderait la bande basse sur les cellules larges.
                    float cote = Mathf.Min(cellH * 0.22f, cellW * 0.45f);
                    RectTransform iconRt = (RectTransform)iconGo.transform;
                    iconRt.anchorMin = iconRt.anchorMax = new Vector2(0.5f, 0f);
                    iconRt.pivot = new Vector2(0.5f, 0f);
                    iconRt.sizeDelta = new Vector2(cote, cote);
                    // Au-dessus de l'ancre, à la hauteur d'une bande de libellé ; le libellé, lui, est sous l'ancre (juge ① r13 A1).
                    // … et jamais dans le badge ni dans la rangée de médaillons (agrandis, juge ① r14 B6).
                    float hautDesPastilles = building.lieutenant_ids != null && building.lieutenant_ids.Length > 0
                        ? BadgeDiametrePx * 1.75f + MarqueurDiametrePx : BadgeDiametrePx * 0.55f + BadgeDiametrePx;   // haut des médaillons, sinon du badge
                    iconRt.anchoredPosition = new Vector2(replieX - localPos.x, Mathf.Max(hauteurLabel, hautDesPastilles + LibelleEcartPx));
                }
            }

            // C9 (§3, §1.5 — U-10) : les 5 bindings lumineux. C10 (D10/§C2-bis) : les marqueurs de
            // lieutenant. INCHANGÉS par P3 — aucune des deux familles de falsifiables ne référence
            // CellSize/GridArea, seuls les comptes et l'appariement par nom `Cell_x_y` comptent.
            // Les 4 mesures d'empreinte suivent : depuis que le fond porte les bâtiments, ces
            // bindings ne peignent plus SUR le bâtiment, ils posent une pastille sur son badge — et
            // un badge s'aligne sur le BÂTIMENT, pas sur le rectangle de son fichier de sprite.
            BuildWindowLight(cell.transform, building, footprintW, footprintOffsetX, footprintBottomMargin, cellH);
            BuildRevenueSign(cell.transform, building, footprintW, footprintOffsetX, footprintBottomMargin, cellH);
            BuildActivitySmoke(cell.transform, building, footprintW, footprintOffsetX, footprintBottomMargin, cellH);
            BuildMaintenanceFlicker(cell.transform, building, footprintW, footprintOffsetX, footprintBottomMargin, cellH);
            // Les 4 mesures d'empreinte sont passées : un marqueur s'aligne sur le BÂTIMENT, pas sur
            // le rectangle de son fichier de sprite (voir BuildLieutenantMarkers).
            BuildLieutenantMarkers(cell.transform, building,
                footprintW, footprintOffsetX, footprintBottomMargin, cellH);  // U-11 (C10-F1, D10)
            return cell;
        }

        /// <summary>Bindings 1+2 (§1.5 lignes 1-2) — la fenêtre ambre. Binding 1 (possédé) : TOUT
        /// bâtiment reçu EST possédé (prémisse §2 — `buildings[]` ne porte que les bâtiments du
        /// joueur), donc le fait qui commande cette lumière est la simple PRÉSENCE de l'entrée —
        /// déjà garantie par l'appelant (`BuildBuildingCell` n'est jamais invoquée pour un bloc non
        /// possédé). Binding 2 (raid/saisie, "fenêtres éteintes") : `condition_band !=
        /// SOUND` ÉTEINT la lumière — §1.1a/D3 : la colonne qui porte le raid est
        /// `building_operational_state.structural_state` (`condition_band`), JAMAIS `shell_state`
        /// (invariant en production aujourd'hui, D2 v2 MINOR R9).</summary>
        private static Material additiveMat;
        private static Material AdditiveMat
        {
            get
            {
                if (additiveMat == null) additiveMat = Resources.Load<Material>("UIAdditive");
                return additiveMat;
            }
        }

        /// <summary>Revue ⊥ 2026-08-20 (BLOCKING 3) — un calque lumineux de l'atelier, aligné pixel à
        /// pixel sur le rect du sprite de base (les couches sont recadrées ENSEMBLE par sprites_post),
        /// en blend additif. Rend null si le calque manque pour ce type — l'appelant garde alors son
        /// rendu de repli (rectangle token), jamais un trou silencieux. P3 : remplit SA cellule
        /// exactement (plus de `k` — la cellule EST déjà la taille native compensée du sprite de
        /// base, et les calques sont recadrés pixel-à-pixel sur ce même sprite).</summary>
        // ── Le badge de possession et ses pastilles d'état (2026-08-22) ───────────────────────────
        //
        // POURQUOI ce dispositif remplace les couches d'art. Le fond porte désormais les bâtiments
        // (`FondPorteDejaLesBatiments`). Les quatre bindings d'état étaient des calques recadrés
        // PIXEL À PIXEL sur le sprite de base : sans ce sprite, le calque additif pose un VOILE BLANC
        // sur le bâtiment que le rendu a peint (+38/+33/+29 de R/G/B, mesuré), et sa branche de repli
        // pose un APLAT ORANGE en plein ciel — j'ai vu les deux sur la capture.
        //
        // ★ Ce qui NE change PAS, et c'est le point : le FAIT reste compté. Le commentaire de
        // `BuildWindowLight` l'avait écrit d'avance — « C9-F2 mesure l'ÉGALITÉ fait↔compte, jamais la
        // présence d'un objet précis ». Les compteurs (`RenderedWindowLightCount`, `RenderedNeonGlow
        // Count`, `RenderedSmokeCount`…) sont la propriété ; le dessin est libre. Ces bindings
        // changent donc de SUPPORT, pas de sémantique.
        //
        // ★★ Et le badge comble un manque que l'ancien dispositif masquait : un bâtiment POSSÉDÉ
        // n'était identifiable que par sa lumière, donc un bâtiment possédé, en mauvais état et
        // inactif était indiscernable des 55 bâtiments d'ambiance du rendu. Le badge est posé pour
        // TOUT bâtiment reçu — `buildings[]` ne porte que ceux du joueur (prémisse §2).
        // ⛔ DIAMÈTRE CONSTANT, PLUS DE PLAGE (2026-08-22, verdict du juge visuel).
        //
        // La version d'avant dérivait le diamètre de l'empreinte du bâtiment
        // (`footprintW * 0,10`, borné 12..22). Le juge a mesuré ce que ça produit à l'écran :
        // **quatre badges de quatre diamètres différents** — 20, 17, 15 et 12 px — alors que
        // les 60 parcelles de la carte d'ancrage portent TOUTES le même `largeur_px = 149,12`.
        // Rien dans les données n'explique la variation, et elle DÉCROÎT quand y augmente,
        // c'est-à-dire l'inverse d'un indice de profondeur. Un lecteur y cherche un sens qui
        // n'existe pas.
        // ⇒ Un badge dit « ce bâtiment est à vous ». Ça ne se dit pas plus fort sur un grand
        // bâtiment. Le diamètre est donc une constante d'INTERFACE, comme une puce de liste.
        // ★ Et il est désormais PLUS GRAND que le médaillon de lieutenant : le juge a relevé la
        // hiérarchie inversée — le marqueur secondaire (24 px) écrasait le primaire (12 à 20).
        // juge ① r14 B6 (22/12) : à 26 (et 18 pour le médaillon) les glyphes ne se lisaient pas. Le canon n'a pas cette couche : tailles
        // choisies ≈ 11 et 9,8 px CSS, le badge restant le plus grand des deux.
        private const float BadgeDiametrePx = 36f;
        private const int BadgeTextureResPx = 64;

        // juge ① r13 A1 : aucune pastille sur les lettres. Le libellé naît sous son badge (anneau de sélection compris) ; les parcelles sont assez
        // serrées pour qu'un badge ou un médaillon VOISIN tombe encore dedans ⇒ le libellé, et lui seul, descend jusqu'à être libre (d'un autre
        // libellé aussi). On mesure l'ENCRE, pas la boîte : la boîte a la largeur de la cellule, bien plus large que le mot.
        private const float LibelleEcartPx = 2f;
        private const float LibelleFondMargeXCss = 4f, LibelleFondMargeYCss = 2f, LibelleFondRayonCss = 4f;   // le fond du mot, px de maquette
        private const float HautDuLibelleY = BadgeDiametrePx * 0.55f - SelectionMargePx * 0.5f - LibelleEcartPx;

        private static void DegagerLesLibelles(RectTransform cellules, Vector2 air, Sprite forme, Color voile)
        {
            var pastilles = new List<Rect>();
            var libelles = new List<RectTransform>();
            foreach (Transform cellule in cellules)
                foreach (Transform t in cellule)
                {
                    if (t.name == "TypeLabel") libelles.Add((RectTransform)t);
                    bool badge = t.name == "OwnershipBadge";
                    if (!badge && !t.name.StartsWith("LieutenantMarker_")) continue;
                    Rect r = RectDans(cellules, (RectTransform)t);
                    float marge = badge ? SelectionMargePx * 0.5f : 0f;
                    pastilles.Add(Rect.MinMaxRect(r.xMin - marge, r.yMin - marge, r.xMax + marge, r.yMax + marge));
                }
            // du haut vers le bas : le mot du haut garde sa place, ceux d'en dessous lui cèdent — la descente ne s'enchaîne pas à rebours
            libelles.Sort((a, b) => RectDans(cellules, b).yMax.CompareTo(RectDans(cellules, a).yMax));
            foreach (RectTransform libelle in libelles)
            {
                Rect boite = RectDans(cellules, libelle);
                TextMeshProUGUI mot = libelle.GetComponent<TextMeshProUGUI>();
                Vector2 encre = mot.GetPreferredValues(mot.text);   // centrée dans la boîte, calée en haut
                // l'encombrement est celui du FOND du mot (l'encre et sa marge) : ni pastille ni voisin dessous
                Vector2 fond = encre + 2f * air;
                Rect r = new Rect(boite.center.x - fond.x * 0.5f, boite.yMax + air.y - fond.y, fond.x, fond.y);
                float descente = 0f;
                // Ne fait que descendre ⇒ termine ; on repart de zéro à chaque pas, une pastille déjà passée pouvant être plus haute que la suivante.
                for (int i = 0; i < pastilles.Count; i++)
                {
                    Rect p = pastilles[i];
                    if (!p.Overlaps(new Rect(r.x, r.y - descente, r.width, r.height))) continue;
                    descente = r.yMax - p.yMin + LibelleEcartPx;
                    i = -1;
                }
                libelle.anchoredPosition -= new Vector2(0f, descente);
                pastilles.Add(new Rect(r.x, r.y - descente, r.width, r.height));

                // Frère posé AVANT le mot (dessiné dessous) ; le libellé reste enfant direct de la cellule.
                GameObject go = NewUIRendu("TypeLabelFond", libelle.parent);
                go.transform.SetSiblingIndex(libelle.GetSiblingIndex());
                var rt = (RectTransform)go.transform;
                rt.anchorMin = rt.anchorMax = libelle.anchorMin;
                rt.pivot = libelle.pivot;
                rt.sizeDelta = fond;
                rt.anchoredPosition = libelle.anchoredPosition + new Vector2(0f, air.y);
                Image img = go.AddComponent<Image>();
                img.sprite = forme;
                img.type = Image.Type.Sliced;
                img.color = voile;
                img.raycastTarget = false;
            }
        }

        private static Rect RectDans(RectTransform espace, RectTransform rt)
        {
            var coins = new Vector3[4];
            rt.GetWorldCorners(coins);
            Vector2 min = espace.InverseTransformPoint(coins[0]), max = espace.InverseTransformPoint(coins[2]);
            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }

        /// <summary>Le badge de la cellule, créé au premier besoin. Placé sur l'EMPREINTE mesurée du
        /// bâtiment (mêmes valeurs que le socle et les marqueurs de lieutenant), au-dessus de la
        /// rangée de lieutenants pour ne pas la recouvrir.</summary>
        private RectTransform EnsureOwnershipBadge(Transform cell, float footprintW, float footprintOffsetX,
            float footprintBottomMargin, float cellH)
        {
            Transform deja = cell.Find("OwnershipBadge");
            if (deja != null) return (RectTransform)deja;

            float d = BadgeDiametrePx;
            GameObject go = NewUI("OwnershipBadge", cell);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.sizeDelta = new Vector2(d, d);
            // Au-dessus de la rangée de lieutenants (elle occupe `socleH` + son propre diamètre).
            // ⚠️ HAUTEUR REVUE (2026-08-22). L'empilement d'avant — marge basse + hauteur du socle
            // + un diamètre et demi de médaillon — datait de l'époque où la cellule ÉTAIT le sprite
            // du bâtiment : il fallait monter au-dessus du socle pour ne pas le recouvrir. Le sprite
            // et le socle ne sont plus dessinés, et l'ancre désigne désormais le POINT SOL d'un
            // bâtiment réel du rendu — mesurée sur un bâtiment 51 fois sur 51.
            // Monter de ~100px depuis ce point, c'est quitter le bâtiment par le haut : mesuré sur
            // la capture, 2 des 5 marqueurs atterrissaient sur un fond à 5,4 et 7,2 d'écart-type,
            // c'est-à-dire au-dessus du toit. Le badge se pose donc JUSTE au-dessus de l'ancre,
            // sur la façade basse — là où la mesure garantit qu'il y a du bâtiment.
            // ⛔⛔ NE PLUS UTILISER `footprintOffsetX` NI `footprintBottomMargin` ICI (2026-08-22,
            // second verdict du juge visuel). Ces deux valeurs décrivent l'empreinte opaque d'un
            // SPRITE DE BÂTIMENT que cet écran ne dessine plus (`FondPorteDejaLesBatiments`). Les
            // employer revient à piloter la position d'un marqueur par la géométrie d'un objet
            // INVISIBLE — et le décalage dépend du TYPE :
            //     lab −75 px en X / +40 en Y · stash +42 · front_shop +50 · cash_safehouse **+177**
            // Mesuré par le juge : au pivot, le minimum de l'instrument d'ancrage vaut 9,635 ; à la
            // position RÉELLE du badge il tombe à **0,413**, et 9 ancres sur 51 passent sous le seuil
            // certifié. Autrement dit : **j'ai validé la carte à un endroit où rien n'est dessiné.**
            // ★ Et mon propre commentaire d'hier — « monter de ~100 px, c'est quitter le bâtiment par
            //   le haut » — livrait `cash_safehouse` à +177, DAVANTAGE que ce qu'il retirait. Le
            //   défaut avait migré d'un cran, il n'était pas fermé.
            // Le badge se pose donc À L'ANCRE, au décalage près de son propre rayon.
            rt.anchoredPosition = new Vector2(0f, BadgeDiametrePx * 0.55f);

            // Même composition que le médaillon de lieutenant et que celui du bandeau : disque
            // sombre, anneau laiton. Texture générée GRANDE et affichée petite — un disque généré à
            // sa taille d'affichage rend un blob anguleux (défaut payé par le manomètre,
            // `TopBarController.cs:829-833`).
            Image disque = go.AddComponent<Image>();
            disque.sprite = ProceduralUI.RadialDisc(BadgeTextureResPx,
                DesignTokens.Current.hudGaugeFaceInner, DesignTokens.Current.hudGaugeFaceOuter);
            disque.color = Color.white;
            disque.raycastTarget = false;

            // ⚠️ L'ANNEAU EST RENTRÉ, ET C'EST UNE MESURE QUI LE COMMANDE — pas une préférence.
            // Contraste de l'anneau laiton contre le fond, sous les 12 premières ancres :
            //     jour  3,17:1      nuit  2,40:1
            // Le badge est donc MOINS visible la nuit que le jour, contre l'intuition : le rendu de
            // nuit a ses fenêtres allumées, et sa luminance médiane sous les ancres (0,332) est plus
            // HAUTE que celle du rendu de jour (0,263). À 2,40:1 l'anneau passe sous le seuil de 3:1
            // d'un élément d'interface contre son fond.
            // En le rentrant de 8 %, le bord SOMBRE du disque (`hudGaugeFaceOuter`, #0a0e16) fait une
            // bordure entre le laiton et l'art : l'œil voit alors laiton-sur-sombre (4,10:1, une
            // valeur qui ne dépend d'AUCUN art) au lieu de laiton-sur-décor. Même principe que le
            // halo du titre — intercaler une bande, plutôt que chercher une couleur qui tienne sur
            // tous les fonds, ce qui n'existe pas.
            // ⚠️ RETRAIT PORTÉ DE 8 % À 16 %. À 8 %, la bordure sombre ne faisait qu'environ 1 px à
            // l'affichage (23,5 px de diamètre réel), insuffisant : le juge a mesuré l'anneau à
            // **1,48:1 contre un toit pâle** et le disque à **1,19:1 contre une façade sombre** —
            // aucun élément du badge ne tenait sur les deux extrêmes, et le badge passait sous 3:1
            // sur **41 % de la carte d'ancrage**. Le laiton (L≈0,28) est précisément la valeur la
            // plus mal placée, à mi-chemin des deux. Une bordure sombre plus épaisse donne à l'anneau
            // un fond CONSTANT, qui ne dépend d'aucun art — le même remède que le halo du titre.
            const float retraitAnneau = 0.16f;
            GameObject anneauGo = NewUI("BadgeAnneau", go.transform);
            RectTransform anneauRt = (RectTransform)anneauGo.transform;
            anneauRt.anchorMin = Vector2.zero; anneauRt.anchorMax = Vector2.one;
            anneauRt.offsetMin = new Vector2(d * retraitAnneau, d * retraitAnneau);
            anneauRt.offsetMax = new Vector2(-d * retraitAnneau, -d * retraitAnneau);
            Image anneau = anneauGo.AddComponent<Image>();
            anneau.sprite = ProceduralUI.Ring(BadgeTextureResPx, BadgeTextureResPx * 0.12f,
                DesignTokens.Current.hudHairlineGold);
            anneau.color = Color.white;
            anneau.raycastTarget = false;
            return rt;
        }

        /// <summary>Une pastille d'état sur le badge. `rang` la place sur un petit arc autour du
        /// disque, pour que deux états simultanés restent DEUX objets distincts — même exigence que
        /// les marqueurs de lieutenant (C10-F1 : jamais confondus en un seul).</summary>
        private void BuildStatePip(Transform cell, string nom, int rang, Color teinte,
            float footprintW, float footprintOffsetX, float footprintBottomMargin, float cellH)
        {
            // ⛔ LA LIGNE D'IDENTITÉ — le dernier fait manquant du fil « maille ». Un juge ⊥ mesure
            //    11 anneaux dorés EXACTEMENT sur une maille de pas `hauteur de canvas / 10`, et
            //    l'inventaire a montré que les cellules sont posées sur des pivots IRRÉGULIERS.
            //    Les deux ne peuvent pas être vrais du même objet ⇒ la prémisse la plus faible est
            //    l'IDENTITÉ des anneaux, jamais mise à l'épreuve : *la taille est compatible, elle
            //    n'établit pas l'identité — deux objets de même diamètre restent deux objets.*
            //    ⇒ On imprime la position ÉCRAN du badge (Canvas ScreenSpaceOverlay ⇒ `position`
            //      EST en pixels d'écran). Si elle tombe sur la maille, ce SONT les badges et les
            //      cellules ne sont pas où le pivot dit ; sinon, il existe une seconde couche
            //      d'anneaux dorés que personne n'a encore nommée. Une ligne, et le fil se ferme.
            RectTransform badge = EnsureOwnershipBadge(cell, footprintW, footprintOffsetX,
                footprintBottomMargin, cellH);
            if (badge != null)
                identitesBadges.Add($"{cell.name}→écran[{badge.position.x:0.#},{badge.position.y:0.#}]");
            float d = badge.sizeDelta.x;
            GameObject go = NewUI(nom, badge);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            // ⚠️ LA PASTILLE PERÇAIT L'ANNEAU. Mesuré par le juge : à `r = 0,42·d` avec un rayon de
            // `0,15·d`, elle occupait r = 7,1 à 14,1 alors que l'anneau vit à r = 10,0 à 11,8 —
            // résultat, **l'anneau laiton n'était continu que sur 88 à 90 % de sa circonférence**,
            // le contour du marqueur primaire était troué à midi, et la pastille sur l'anneau
            // qu'elle perçait ne contrastait qu'à 1,79:1.
            // Elle rentre donc ENTIÈREMENT à l'intérieur : r + rayon < rayon intérieur de l'anneau.
            // Géométrie posée par le calcul, pas à l'œil — mon premier jet était encore trop grand
            // et la pastille touchait toujours l'anneau :
            //   rayon du badge            0,500·d
            //   rayon extérieur de l'anneau 0,500 − 0,16 = 0,340·d   (retrait de 16 %)
            //   épaisseur de l'anneau     0,12 × 0,68·d = 0,082·d
            //   rayon INTÉRIEUR           0,340 − 0,082 = 0,258·d    ← la pastille doit rester dedans
            // Avec un rayon de pastille de 0,08·d posée à 0,15·d du centre : elle occupe 0,07 à
            // 0,23·d, soit 0,028·d de marge sous l'anneau. Aucun contact possible.
            rt.sizeDelta = new Vector2(d * 0.16f, d * 0.16f);
            // 4 positions cardinales : haut, droite, bas, gauche — déterministes par rang.
            float r = d * 0.15f;
            float a = Mathf.PI * 0.5f * rang + Mathf.PI * 0.5f;
            rt.anchoredPosition = new Vector2(Mathf.Cos(a) * r, Mathf.Sin(a) * r);
            Image img = go.AddComponent<Image>();
            img.sprite = ProceduralUI.RadialDisc(BadgeTextureResPx, teinte, teinte);
            img.color = Color.white;
            img.raycastTarget = false;
        }

        private Image TryBuildOverlay(Transform cell, string name, string opType, string couche, Color tint)
        {
            BuildingSpriteSlots slots = BuildingSpriteSlots.Current;
            Sprite ov = slots != null ? slots.ResolveOverlay(opType, couche) : null;
            if (ov == null || AdditiveMat == null) return null;
            GameObject go = NewUI(name, cell);
            RectTransform rt = (RectTransform)go.transform;
            Stretch(rt, Vector2.zero, Vector2.zero);
            Image img = go.AddComponent<Image>();
            img.sprite = ov;
            img.material = AdditiveMat;
            img.color = tint;
            img.raycastTarget = false;
            return img;
        }

        // nav-district (mesure demandée, artefact de la capture starter kit) — deux gabarits
        // (`lab`←usine, `stash`←entrepot) n'ont JAMAIS eu de calque "fen" produit par l'atelier :
        // leurs seuls états livrés sont `base`/`actif` (0 fichier `_fen` dans
        // Assets/Art/District/Sprites/, mesuré). Leur art de BASE bake déjà l'éclairage (vérifié
        // visuellement — le rez-de-chaussée d'`usine_nuit_base` est chaud/éclairé dans le fichier
        // lui-même). Le repli générique ci-dessous (rectangle plein `nightWindowLit`) viole la
        // doctrine ratifiée (l'or jamais en aplat) ET double une information déjà portée par l'art
        // — décision prise (correctif dont la bonne réponse est lisible dans le code/l'art/la
        // doctrine, ne remonte pas à l'user). Un ancien câblage aliasait `fen := actif` pour ces
        // deux gabarits (un contournement déjà consigné comme défaut latent) ; le nuller
        // (BuildingSpriteSlots.asset, correctif du fantôme dupliqué) a démasqué ce repli plutôt que
        // de le créer. Dette consignée : un vrai état "fenêtres" pour ces deux gabarits se RENDRAIT
        // à l'atelier (sprites_batch.py n'a pas d'état `fen` pour eux), jamais bricolé ici — même
        // famille que le précédent `laverie` de ce dépôt.
        private static readonly HashSet<string> BakedLightingTemplates = new HashSet<string> { "lab", "stash" };

        private void BuildWindowLight(Transform cell, DistrictInteriorBuildingDto building,
            float footprintW, float footprintOffsetX, float footprintBottomMargin, float cellH)
        {
            if (building.condition_band != "SOUND") return; // éteinte — aucune lumière décorative (C9-F2)
            if (FondPorteDejaLesBatiments)
            {
                BuildStatePip(cell, "WindowLight", 0, DesignTokens.Current.nightWindowLit,
                    footprintW, footprintOffsetX, footprintBottomMargin, cellH);
                RenderedWindowLightCount++;
                return;
            }
            Image ov = TryBuildOverlay(cell, "WindowLight", building.operational_type, "fen", Color.white);
            if (ov == null && !BakedLightingTemplates.Contains(building.operational_type))
            {
                GameObject light = NewUI("WindowLight", cell);
                RectTransform rt = (RectTransform)light.transform;
                rt.anchorMin = new Vector2(0.2f, 0.55f);
                rt.anchorMax = new Vector2(0.8f, 0.75f);
                rt.offsetMin = rt.offsetMax = Vector2.zero;
                light.AddComponent<Image>().color = DesignTokens.Current.nightWindowLit;
            }
            // Le FAIT (binding 1+2 : possédé, condition SOUND) reste compté que la représentation
            // soit un calque texturé, le repli rectangle, OU l'art de base déjà éclairé — C9-F2
            // (DistrictInteriorLightingPlayModeTests) mesure l'ÉGALITÉ fait↔compte, jamais la
            // présence d'un objet précis ; changer ÇA romprait 3 falsifiables scellées pour un motif
            // sans rapport (comment le fait est DESSINÉ, pas s'il est VRAI).
            RenderedWindowLightCount++;
        }

        /// <summary>Binding 3 (§1.5 ligne 3, D3) — l'enseigne "ça rapporte". Les TROIS états prescrits
        /// par D3, exactement : néon allumé (`revenue_band == EARNING`) ; enseigne présente mais
        /// SOMBRE (`revenue_chain == WIRED` et `revenue_band == IDLE`) ; pas d'enseigne du tout
        /// (`revenue_chain == UNWIRED` — "le bâtiment lit comme un local occupé, pas comme un commerce
        /// éteint", D3). Seul le premier état compte comme une SOURCE lumineuse (C9-F2/F3 : "néon
        /// rendu" == binding 3 qui commande une lumière, pas une enseigne simplement présente).</summary>
        private void BuildRevenueSign(Transform cell, DistrictInteriorBuildingDto building,
            float footprintW, float footprintOffsetX, float footprintBottomMargin, float cellH)
        {
            if (building.revenue_chain != "WIRED") return; // pas d'enseigne du tout (D3)
            bool earning = building.revenue_band == "EARNING";
            // Revue ⊥ (BLOCKING 3 + IMPORTANT 9) : le calque neon de l'atelier porte la vraie lumière
            // (blanc chaud + halo) ; la teinte n'est plus qu'une INTENSITÉ — pleine si EARNING, blend
            // vers nightBase si IDLE (REUSE du patron FloorTint historique, R2.3).
            Color tint = earning ? Color.white : Color.Lerp(Color.white, DesignTokens.Current.nightBase, 0.75f);
            if (FondPorteDejaLesBatiments)
            {
                // La pastille n'existe QUE pour l'enseigne allumée : une enseigne présente mais sombre
                // est une ABSENCE de signal, et un badge n'a pas de place pour dire « rien ». Le
                // compteur suit la même règle qu'avant (seul EARNING est une source, C9-F2/F3).
                if (earning)
                {
                    BuildStatePip(cell, "RevenueSign", 1, DesignTokens.Current.nightNeonGlow,
                        footprintW, footprintOffsetX, footprintBottomMargin, cellH);
                    RenderedNeonGlowCount++;
                    TryStartAmbientLoop(cell.Find("OwnershipBadge/RevenueSign").gameObject, CatalogueHud.Neon);
                }
                return;
            }
            Image ov = TryBuildOverlay(cell, "RevenueSign", building.operational_type, "neon", tint);
            GameObject signGo;
            if (ov != null) signGo = ov.gameObject;
            else
            {
                signGo = NewUI("RevenueSign", cell);
                RectTransform rt = (RectTransform)signGo.transform;
                rt.anchorMin = new Vector2(0.05f, 0.78f);
                rt.anchorMax = new Vector2(0.35f, 0.92f);
                rt.offsetMin = rt.offsetMax = Vector2.zero;
                signGo.AddComponent<Image>().color = earning
                    ? DesignTokens.Current.nightNeonGlow
                    : Color.Lerp(DesignTokens.Current.nightNeonGlow, DesignTokens.Current.nightBase, 0.7f);
            }
            if (earning)
            {
                RenderedNeonGlowCount++;
                TryStartAmbientLoop(signGo, CatalogueHud.Neon); // C10-F2 — candidat : néon RÉELLEMENT allumé, pas l'enseigne sombre
            }
        }

        /// <summary>Binding 4 (§1.5 ligne 4) — la fumée "op active". `activity_band == ACTIVE` seul
        /// commande cette lumière (D2 v2 MAJOR R4 : `IDLE` est le défaut honnête pour tout bâtiment, y
        /// compris les 6 types qui ne peuvent JAMAIS opérer).</summary>
        private void BuildActivitySmoke(Transform cell, DistrictInteriorBuildingDto building,
            float footprintW, float footprintOffsetX, float footprintBottomMargin, float cellH)
        {
            if (building.activity_band != "ACTIVE") return;
            if (FondPorteDejaLesBatiments)
            {
                BuildStatePip(cell, "ActivitySmoke", 2, DesignTokens.Current.nightSmoke,
                    footprintW, footprintOffsetX, footprintBottomMargin, cellH);
                RenderedSmokeCount++;
                TryStartAmbientLoop(cell.Find("OwnershipBadge/ActivitySmoke").gameObject, CatalogueHud.Fumee);
                return;
            }
            Image ov = TryBuildOverlay(cell, "ActivitySmoke", building.operational_type, "actif", Color.white);
            GameObject smoke;
            if (ov != null) smoke = ov.gameObject;
            else
            {
                smoke = NewUI("ActivitySmoke", cell);
                RectTransform rt = (RectTransform)smoke.transform;
                rt.anchorMin = new Vector2(0.35f, 0.82f);
                rt.anchorMax = new Vector2(0.65f, 1.05f);
                rt.offsetMin = rt.offsetMax = Vector2.zero;
                Image img = smoke.AddComponent<Image>();
                img.color = DesignTokens.Current.nightSmoke;
                img.raycastTarget = false;
            }
            RenderedSmokeCount++;
            TryStartAmbientLoop(smoke, CatalogueHud.Fumee); // C10-F2 — candidat : opération active
        }

        /// <summary>Binding 5 (§1.5 ligne 5) — l'enseigne qui grésille, "maintenance en retard".
        /// Combine les DEUX clés que le DTO porte pour "binding 5" (D2 — `lapse_phase_bucket` ET
        /// `maintenance_in_progress`) plutôt que de laisser la seconde sans consommateur (socle : un
        /// champ sans consommateur ne survit pas) : le grésillement signale une dette EN RETARD ET NON
        /// PRISE EN CHARGE — dès qu'une réparation est en cours, l'alarme s'éteint, même si la phase
        /// n'a pas encore rattrapé son retard. Mécanisme non prescrit par le design au-delà du nom du
        /// champ — voir Tools/w3u2-c9-notes.md § Deviations pour la mesure qui fonde ce choix (imprévu
        /// non bloquant, option conservatrice : un seul état binaire, jamais un 3ᵉ palier inventé sans
        /// token pour le porter).</summary>
        private void BuildMaintenanceFlicker(Transform cell, DistrictInteriorBuildingDto building,
            float footprintW, float footprintOffsetX, float footprintBottomMargin, float cellH)
        {
            bool overdue = building.lapse_phase_bucket != "WITHIN_WINDOW";
            if (!overdue || building.maintenance_in_progress) return;
            if (FondPorteDejaLesBatiments)
            {
                BuildStatePip(cell, "MaintenanceFlicker", 3, DesignTokens.Current.accentWarning,
                    footprintW, footprintOffsetX, footprintBottomMargin, cellH);
                RenderedMaintenanceFlickerCount++;   // le FAIT se compte, quelle que soit sa forme
                TryStartAmbientLoop(cell.Find("OwnershipBadge/MaintenanceFlicker").gameObject, CatalogueHud.Scintillement);
                return;
            }
            GameObject flicker = NewUI("MaintenanceFlicker", cell);
            RectTransform rt = (RectTransform)flicker.transform;
            rt.anchorMin = new Vector2(0.7f, 0.78f);
            rt.anchorMax = new Vector2(0.95f, 0.92f);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            // REUSE d'un token de base déjà asset-backed (R2.3) — aucun token de nuit dédié n'a été
            // ajouté pour ce binding en C5 (DesignTokens.cs "District Night" n'en porte que 4).
            flicker.AddComponent<Image>().color = DesignTokens.Current.accentWarning;
            RenderedMaintenanceFlickerCount++;
            TryStartAmbientLoop(flicker, CatalogueHud.Scintillement); // C10-F2 — candidat : dette de maintenance en retard
        }

        /// <summary>U-11 (C10-F1, D10/§C2-bis) — un marqueur PAR ENTRÉE de `lieutenant_ids`, jamais un
        /// marqueur par bâtiment : le J0 affecte 2 lieutenants au MÊME bâtiment (prémisse §3, re-mesurée
        /// par D10) — c'est le cas dégénéré que la falsifiable dimensionne, et un rendu "1 marqueur si
        /// au moins 1 affecté" y échouerait. AUCUN budget (contrairement à TryStartAmbientLoop) — la
        /// clé porte déjà l'exhaustivité de l'affectation (D10 : `[]` jamais `null`), donc le compte
        /// rendu doit égaler EXACTEMENT `lieutenant_ids.Length`, pour chaque bâtiment. Défensif contre
        /// un null (JsonUtility peut laisser le champ à sa valeur par défaut C# si absent du JSON, même
        /// si le back garantit `[]` — jamais planter sur un payload malformé).</summary>
        /// <summary>Bornes du médaillon d'un marqueur. Un marqueur est une AFFORDANCE : il dit
        /// « un lieutenant est affecté ici ». Sa taille suit donc la lisibilité, pas la taille du
        /// bâtiment — sans borne, un gros bâtiment en obtenait un pavé et un petit un confetti.</summary>
        /// <summary>Le fond pré-rendu porte-t-il DÉJÀ les bâtiments de parcelle ?
        ///
        /// Depuis le 2026-08-22 : OUI. Le fond livré est le rendu COMPLET du district, plus la
        /// « plaque » dont l'atelier retirait tout volume couvrant une parcelle. Conséquence directe
        /// du ruling user « tout doit être construit, on n'est pas un city builder » — et de
        /// l'arbitrage plus ancien du même chantier, « garder la ville intacte, le sprite du joueur
        /// se pose par-dessus le bâtiment existant ».
        ///
        /// Ce drapeau est une CONSTANTE et pas un réglage : il décrit une propriété de l'art livré,
        /// pas un choix d'exécution. Le jour où un profil de district reviendrait à une plaque, c'est
        /// l'art qui changerait, et cette constante avec — délibérément visible, à un seul endroit,
        /// plutôt que dispersée en `if` dans le corps du rendu.</summary>
        private const bool FondPorteDejaLesBatiments = true;

        // Le médaillon de lieutenant est SECONDAIRE : il précise une affectation sur un bâtiment
        // dont la possession est déjà dite par le badge. Il est donc plus PETIT que lui (32 contre
        // 36) — le juge avait mesuré l'inverse, 24 contre 12 à 20, et un marqueur secondaire plus
        // gros que le primaire se lit comme une erreur de hiérarchie. Constante, pour la même
        // raison que le badge : la taille d'une affordance ne dépend pas de celle du bâtiment.
        private const float MarqueurDiametrePx = 32f;
        /// <summary>Résolution INTERNE des textures du médaillon — délibérément supérieure au
        /// diamètre affiché (jusqu'à 36 unités). Voir le commentaire au site d'usage : générer à la taille
        /// affichée rend un blob anguleux, défaut déjà payé par le manomètre du bandeau.</summary>
        private const int MarqueurTextureResPx = 64;

        /// <summary>La silhouette du médaillon (la silhouette de lieutenant de la maquette « LA FAMILLE », capuche depuis le chantier DA 2026-09-02), chargée
        /// PARESSEUSEMENT et mise en cache.
        ///
        /// ⚠️ Le chargement ne doit JAMAIS partir d'un initialiseur statique : `Resources.Load` jette
        /// en contexte de constructeur, et ce dépôt a déjà payé ce défaut (65 `static readonly Color`
        /// convertis en propriétés le 2026-08-20 — VERTS en run complet parce qu'un test antérieur
        /// chauffait le cache, ROUGES en run scopé à froid). Ici : appel depuis une méthode d'instance,
        /// et un ABSENT est traité comme un absent, pas comme une erreur.</summary>
        private static Sprite busteLieutenantCache;
        private static bool busteLieutenantCherche;
        private static Sprite BusteLieutenant()
        {
            if (busteLieutenantCherche) return busteLieutenantCache;
            busteLieutenantCherche = true;
            busteLieutenantCache = Resources.Load<Sprite>("Lieutenant/ui_element_buste_lieutenant");
            return busteLieutenantCache;
        }

        private void BuildLieutenantMarkers(Transform cell, DistrictInteriorBuildingDto building,
            float footprintW, float footprintOffsetX, float footprintBottomMargin, float cellH)
        {
            if (building.lieutenant_ids == null) return;
            int n = building.lieutenant_ids.Length;
            if (n == 0) return;

            // ⛔ RÉÉCRIT LE 2026-08-22 — LES MARQUEURS SORTAIENT DE L'ÉCRAN.
            //
            // L'ancienne mise en page les posait en fractions de la CELLULE, alignés à GAUCHE :
            // `xMin = 0,04 + i × 0,14`. Or la cellule fait la largeur du FICHIER de sprite, pas celle
            // du bâtiment : pour le lab (un sprite de 29,7 m sur une parcelle de 6,5 m), l'origine à
            // 4 % de la cellule tombe très à gauche de la parcelle. Sur un bâtiment au bord ouest du
            // district, ça met le premier marqueur ENTIÈREMENT hors du fond. Mesuré par C10-F3 sur le
            // monde J0 réel : `LieutenantMarker_0` à **165,5 px** au-delà du bord gauche du fond, et
            // le second rogné — un juge visuel n'en voyait qu'UN, large de 68 px là où il en fait 85.
            //
            // ★ Et les trois falsifiables qui existaient étaient VERTES pendant ce temps : elles
            // comptent des nœuds (« 2 affectations ⇒ 2 marqueurs »), aucune ne regardait OÙ ils
            // atterrissent. Même famille que l'aiguille inversée corrigée la veille.
            //
            // La correction ne consiste pas à recentrer sur la cellule : c'est de s'aligner sur
            // l'EMPREINTE RÉELLE du bâtiment — `footprintW`/`footprintOffsetX`, les mêmes valeurs
            // MESURÉES par type que le socle utilise déjà (`BuildingSpriteSlots.FootprintOverride`).
            // Un marqueur appartient au bâtiment, pas au rectangle de son fichier.
            float marqueurW = MarqueurDiametrePx;
            // ⚠️ ÉCART PORTÉ DE 0,25 À 0,70 DIAMÈTRE. Mesuré par le juge sur la capture : les deux
            // médaillons d'un bâtiment à 2 lieutenants étaient à **4 px bord à bord**, leurs anneaux
            // se touchaient, et avec le badge juste dessous les trois formaient **un seul composant
            // connexe de 927 px** — une silhouette à trois lobes, « la forme la plus voyante de
            // l'écran, et elle ne dit rien ». C'était PIRE qu'avant (6,5 px au verdict précédent).
            float ecart = MarqueurDiametrePx * 0.40f;   // ≈ le même vide qu'à 18 × 0,70
            float rangeeW = n * marqueurW + (n - 1) * ecart;
            // Un bâtiment très peuplé ne doit pas voir sa rangée déborder de sa PROPRE empreinte :
            // on rétrécit plutôt que de sortir. Sans ce garde-fou, le défaut reviendrait à
            // `n >= 8` — un cran plus bas, comme un correctif qui reproduit son défaut.
            if (rangeeW > footprintW && rangeeW > 0f)
            {
                float k = footprintW / rangeeW;
                marqueurW *= k; ecart *= k; rangeeW = footprintW;
            }
            // Un marqueur est une AFFORDANCE, pas de l'art : sa taille ne doit pas suivre celle du
            // bâtiment. Sans borne, le lab (empreinte large) en obtenait deux pavés de ~65px, ce que
            // la capture montrait comme deux rectangles flottants. Bornes choisies pour rester
            // lisibles au zoom ×1 sans écraser un petit bâtiment.
            rangeeW = n * marqueurW + (n - 1) * ecart;
            float socleH = cellH * 0.2f;   // REUSE — la hauteur que `Socle` occupe juste en dessous

            for (int i = 0; i < n; i++)
            {
                GameObject marker = NewUI($"LieutenantMarker_{i}", cell);
                RectTransform rt = (RectTransform)marker.transform;
                // Rangée CENTRÉE sur l'empreinte, posée juste au-dessus de l'ombre de contact.
                // Décalés par index pour rester VISUELLEMENT distincts (2 marqueurs sur le MÊME
                // bâtiment, C10-F1, ne doivent jamais se confondre en un seul).
                rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
                rt.pivot = new Vector2(0.5f, 0f);
                rt.sizeDelta = new Vector2(marqueurW, marqueurW);   // CARRÉ : c'est un médaillon
                float xCentre = -rangeeW * 0.5f + i * (marqueurW + ecart) + marqueurW * 0.5f;
                // Même raison que le badge ci-dessus : l'ancre est au SOL du bâtiment, et la rangée
                // de médaillons se pose juste au-dessus d'elle — jamais à la hauteur d'un socle qui
                // n'est plus dessiné.
                // Même raison que le badge : l'ancre est le point sol du bâtiment, et l'empreinte
                // d'un sprite qu'on ne dessine plus n'a rien à dire sur la position d'un marqueur.
                // Hauteur choisie par ARITHMÉTIQUE, pas à l'œil. Le juge a CALCULÉ (sans pouvoir
                // l'observer — aucun bâtiment de la capture n'a exactement 1 lieutenant) que le cas
                // à UN médaillon le place pile au-dessus du centre du badge : il faut donc que
                // l'écart vertical dépasse la somme des rayons.
                //   badge   : pied à 36×0,55 = 19,8, haut à 55,8
                //   médaillon : pied à 36×1,75 = 63 ⇒ marge 7,2
                rt.anchoredPosition = new Vector2(xCentre, BadgeDiametrePx * 1.75f);
                // ── L'APPARENCE (ruling user « fais mieux », 2026-08-22) ──────────────────────────
                // C'était un APLAT rectangulaire opaque. Deux d'entre eux, posés sur un bâtiment
                // peint, lisaient comme un défaut d'affichage — et ne disaient rien de ce qu'ils
                // signifient. La DA de ce programme a déjà son signe pour « un lieutenant est ici » :
                // le médaillon à silhouette de lieutenant de la maquette « LA FAMILLE », dont les bustes
                // sont DÉJÀ importés et vérifiés dans le dépôt (`Assets/Resources/Lieutenant/`).
                // Composition, du fond vers l'avant, exactement celle du médaillon du bandeau :
                // disque sombre → anneau laiton → silhouette. REUSE de `ProceduralUI` (descendu dans
                // ShellContracts pour ça) et des tokens existants — aucun token neuf.
                // ⚠️ La texture est générée à `MarqueurTextureResPx`, PAS au diamètre affiché.
                // `ProceduralUI.RadialDisc` produit une texture à la résolution EXACTE qu'on lui
                // demande : un disque de 20 texels n'a quasiment aucune marge d'anti-crénelage et
                // rend un blob anguleux. Le manomètre du bandeau a payé ce défaut et le contourne de
                // la même façon (`TopBarController.cs:829-833`, `NeedleCenterDotTextureResPx = 32`) —
                // générer GRAND, afficher petit. Le `RectTransform` garde la taille affichée.
                Image disque = marker.AddComponent<Image>();
                disque.sprite = ProceduralUI.RadialDisc(MarqueurTextureResPx,
                    DesignTokens.Current.hudGaugeFaceInner,   // REUSE — la face de médaillon de la
                    DesignTokens.Current.hudGaugeFaceOuter);  // doctrine (#2c3242 → #0a0e16), SOMBRE
                disque.color = Color.white;   // la teinte vit dans le sprite, pas dans un multiply
                disque.raycastTarget = false;

                // ★ Pourquoi une face SOMBRE et pas la teinte historique du marqueur : la silhouette
                // se pose DESSUS. Une face claire (l'ancien `nightLieutenantMarker`, beige) sous une
                // silhouette crème ne laisse rien voir — mesuré sur la capture, le médaillon rendait
                // un halo sans forme. Le signe distinctif est porté par l'ANNEAU laiton, pas par le
                // fond ; c'est exactement la composition du médaillon du bandeau.
                // Un bord sombre du disque s'interpose entre le laiton et l'art, pour la même mesure que le badge (anneau/fond
                // 2,40:1 la nuit). Retrait 0,08 (≈ 2,6 unités à 32, contre 2,9 à 0,16 × 18) : le reste va au buste (juge ① r14 B6).
                GameObject anneauGo = NewUI("Anneau", marker.transform);
                RectTransform anneauRt2 = (RectTransform)anneauGo.transform;
                anneauRt2.anchorMin = Vector2.zero; anneauRt2.anchorMax = Vector2.one;
                anneauRt2.offsetMin = new Vector2(marqueurW * 0.08f, marqueurW * 0.08f);
                anneauRt2.offsetMax = new Vector2(-marqueurW * 0.08f, -marqueurW * 0.08f);
                Image anneau = anneauGo.AddComponent<Image>();
                anneau.sprite = ProceduralUI.Ring(MarqueurTextureResPx,
                    MarqueurTextureResPx * 0.12f, DesignTokens.Current.hudHairlineGold);
                anneau.color = Color.white;
                anneau.raycastTarget = false;

                // La silhouette est un CONFORT, jamais une condition : si la ressource manque, le
                // médaillon reste un disque cerclé et le marqueur garde tout son sens. C'est pour ça
                // que le chargement est gardé et non asserté ici — la falsifiable porte sur la
                // PRÉSENCE et la POSITION du marqueur, pas sur son ornement.
                Sprite buste = BusteLieutenant();
                if (buste != null)
                {
                    GameObject busteGo = NewUI("Buste", marker.transform);
                    RectTransform brt = (RectTransform)busteGo.transform;
                    brt.anchorMin = brt.anchorMax = brt.pivot = new Vector2(0.5f, 0.5f);
                    brt.anchoredPosition = Vector2.zero;
                    brt.sizeDelta = new Vector2(marqueurW * 0.66f, marqueurW * 0.66f);
                    Image bi = busteGo.AddComponent<Image>();
                    bi.sprite = buste;
                    // ⚠️ BLANC, PAS UN TOKEN — même règle que LieutenantScreenController.BuildMedaillon :
                    // la couleur `#cfc4a6` est CUITE dans le PNG ; la teinter en `hudCreme` par-dessus
                    // multipliait deux couleurs (≈ (190,172,130), un crème viré au kaki). Le correctif du
                    // 2026-08-25 avait fermé l'INSTANCE (Famille) et laissé ce second porteur : fermé le
                    // 2026-09-02 avec le remplacement des silhouettes (chantier DA contemporain).
                    bi.color = Color.white;
                    bi.preserveAspect = true;
                    bi.raycastTarget = false;
                }
                RenderedLieutenantMarkerCount++;
            }
        }

        /// <summary>U-12 (C10-F2, engagement 7) — le budget d'ambiances : au plus MaxAmbientLoops
        /// boucles ACTIVES simultanément, quel que soit le nombre de sources qui la réclament (les 3
        /// bindings dynamiques déjà gardés par un fait du back — néon EARNING, fumée ACTIVE,
        /// grésillement de maintenance). Au-delà du budget, la source reste RENDUE (C9-F2 n'est pas
        /// dégradée — sa présence reste un fait) mais SANS micro-motion : ce que C10-F2 vérifie porte
        /// sur le compte de boucles ACTIVES, jamais sur le compte de lumières rendues. Ordre d'appel
        /// = ordre de construction (déterministe, pas de tri ajouté) : les 4 premiers candidats
        /// rencontrés gagnent le budget.
        /// E2a : la boucle est une piste `Ambiance` de la régie (`boucle` : néon, fumée ou scintillement du catalogue) posée sur la
        /// source ; elle ne règle que son `CanvasGroup` (le `Graphic.color.a` initial de la source n'est pas touché). Le compte du
        /// budget ne dépend PAS de la présence d'une régie (contrat épinglé) : sans régie la façade rend un handle nul, compté.</summary>
        private void TryStartAmbientLoop(GameObject source, Entree boucle)
        {
            if (ActiveAmbientLoopCount >= MaxAmbientLoops) return;
            // Déphasage par instance — sans lui, les boucles pulseraient À L'UNISSON, ce qui LIT comme un seul effet plein écran plutôt
            // que des sources indépendantes (engagement 7 : jamais un flash synchronisé global). Un `PhaseS` négatif = en avance.
            float avance = Random.Range(0f, boucle.Mouvement.PeriodeS);
            RegieMouvement.Attacher(boucle, (RectTransform)source.transform, Reglage.AvecPhase(-avance));
            ActiveAmbientLoopCount++;
        }

        // ----------------------------------------------------- operational_type -> libellé
        // REUSE du PATRON de BuildingCardController.TypeLabel (copie locale à ce fichier — chaque écran
        // porte les siennes dans ce dépôt, cf. LaunderingController.CleanlinessLabel : jamais une
        // dépendance croisée CityMap -> Operational.BuildingCard pour une chaîne d'affichage).

        // ⛔⛔ LES LIBELLÉS SONT FRANÇAIS DEPUIS LE 2026-09-03 — ratification rétroactive, ruling
        // fiction du 02/09 (`fr` = langue réelle du jeu). Et SEPT des treize ne sont pas de mon
        // invention : ils sont REPRIS de `LibellesBatiment.Type`, à côté dans ce même dossier, qui
        // portait DÉJÀ le français pour les mêmes concepts — `LAB`→Laboratoire, `GROW_HOUSE`→Serre,
        // `DISTRIBUTION_HUB`→Relais, `MONEY_HOLDING`→Coffre, `FRONT_SHOP`→Commerce-écran,
        // `OFFICE`→Bureau, `SAFEHOUSE`→Planque. Six seulement sont ratifiés ici : Cache, Raffinerie,
        // Laboratoire spécialisé, Atelier de presse, Point de vente, Terrain vague.
        // ⚠️ CE QUE J'AI FAILLI FAIRE : traduire les treize sans regarder l'autre table. Ce fichier
        // consomme LES DEUX (`LibellesBatiment.Type(b.operational_type)` en `:1802`, et ce
        // `TypeLabel` ici) sur des champs de casse différente — donc sur des CLÉS différentes mais
        // les MÊMES concepts. Deux traductions indépendantes auraient donné deux mots français pour
        // une seule chose, sur le même écran.
        // ★ Le commentaire au-dessus assume la copie (« chaque écran porte les siennes ») : c'est une
        //   convention de dépendances, pas une licence à diverger sur le VOCABULAIRE. Le jour où le
        //   même concept reçoit deux noms, la convention a coûté plus qu'elle n'a protégé.
        private static string TypeLabel(string t)
        {
            // ①-2 (2026-09-23) : UN mot par type pour ① et ② — `LibellesBatiment.Type` (clé `building.type.*`, décision de l'atelier
            // `22-…` §7.1 B). Seul le terrain vide garde son mot de carte.
            if (string.IsNullOrEmpty(t)) return MafiaCleanCity.I18n.Libelle.De("district", "type_batiment", "Terrain vague");
            return LibellesBatiment.Type(t);
        }

        // --------------------------------------------------------------- UI build (racine)

        private void BuildRoot()
        {
            Canvas canvas = MafiaCleanCity.Shell.CanvasRacine.Resoudre(transform, mountParent);
            // Pivot fond pré-rendu — DÉVIATION AMENDÉE (round 4, verdict ⊥ sur
            // Tools/pivot-fond-prerendu-p3-implementation-notes.md § ROUND 4). Un essai antérieur
            // avait ajouté ici un réglage Canvas au niveau de l'objet entier, dans l'espoir de
            // résorber un écart mesuré par la sonde de ressemblance. Mesuré AVANT/APRÈS cet essai :
            // aucune amélioration (l'écart a même légèrement augmenté). Root cause identifiée
            // ensuite par le ⊥ : une PHASE SOUS-PIXEL dépendante de la PARITÉ du viewport (une
            // hauteur d'écran impaire déplace le centrage vertical d'un demi-pixel) — confirmée par
            // une preuve à coût nul (viewport pair ⇒ écart nul immédiatement) et RÉFUTÉE pour ce
            // réglage Canvas précis (VERT/ROUGE ne suit pas son état ON/OFF, §ROUND 4 du fichier de
            // notes). Le correctif retenu est EXPLICITE, pas un réglage global : chaque position
            // écran calculée par ce contrôleur (fond ET ancres de bâtiment) est arrondie au pixel
            // entier APRÈS multiplication par `scaleFactor` — voir `SnapToScreenPixel` ci-dessous.
            Transform parent = mountParent != null ? mountParent : canvas.transform; // W3.U1 D2

            GameObject rootGo = NewUI("DistrictInteriorRoot", parent);
            root = (RectTransform)rootGo.transform;
            Stretch(root, Vector2.zero, Vector2.zero);

            // La fiche est construite UNE fois, masquée, et vit au-dessus de tout le décor : elle
            // est le DERNIER enfant de la racine. Construite ici plutôt qu'au premier clic, pour
            // que sa géométrie soit prête avant qu'un joueur ne la demande — et pour qu'une
            // falsifiable puisse l'inspecter sans avoir à simuler un toucher.
            BuildFiche(root);
        }

        private void ClearContent()
        {
            if (root == null) return;
            for (int i = root.childCount - 1; i >= 0; i--)
            {
                Transform enfant = root.GetChild(i);
                // ⛔ La fiche SURVIT au vidage du décor. Elle est construite UNE fois avec la
                // racine ; sans cette exclusion, le premier rendu la détruisait et `ficheRoot`
                // devenait un objet détruit — donc `OuvrirFiche` sortait en silence et un clic
                // sur un bâtiment n'ouvrait RIEN. Mesuré : la garde de capture a rougi
                // (« la fiche doit être ouverte ») là où l'écran, lui, ne signalait rien.
                // L'exclusion porte sur l'IDENTITÉ de l'objet, jamais sur son nom : un nom se
                // renomme, une référence non.
                if (ficheRoot != null && enfant == (Transform)ficheRoot) continue;
                RegieMouvement.DetacherSous(enfant);   // E2a : les pistes d'ambiance de ce sous-arbre s'en vont avec lui (la restitution ne peint plus rien)
                Destroy(enfant.gameObject);
            }
        }

        // --------------------------------------------------------------- helpers

        private void TrackText(TextMeshProUGUI t)
        {
            if (t != null && !string.IsNullOrEmpty(t.text)) renderedTexts.Add(t.text);
        }


        // ══════════════════════════════════════════════════════════════════════════════════════
        // LA FICHE BÂTIMENT — `hud-brennar.html` §5 « Fiche — verre fumé, un seul CTA »
        // ══════════════════════════════════════════════════════════════════════════════════════
        // Note de doctrine du canon, verbatim : « Plus sombre que la carte, filet laiton haut, titre
        // serif. Une seule action colorée : COLLECTER (l'or = l'argent) ; le reste en boutons-filets. »
        //
        // ⚠️ AVANT CE LOT, AUCUN BÂTIMENT N'ÉTAIT CLIQUABLE. Mesuré : zéro `Button`, zéro `onClick`
        // dans tout cet écran — les badges de possession étaient purement décoratifs. L'écran
        // principal du jeu n'avait donc AUCUNE interaction.
        //
        // ⚠️ ET CE QUE LA FICHE MONTRE N'EST PAS CE QUE LA MAQUETTE MONTRE, PARCE QUE LA DONNÉE
        // N'EXISTE PAS. Le canon affiche « $ 2 400 / $ 180/h / 12% » — trois SCALAIRES BRUTS. Or
        // (a) R2.2 les interdit en projection joueur, et (b) `DistrictInteriorBuildingDto` n'en
        // porte aucun : ses champs sont TOUS des bandes qualitatives. Les inventer serait fabriquer
        // de la donnée. Les trois cases gardent donc leur POSITION et leur RÔLE, et portent les
        // bandes réelles — même geste que l'archétype en position de nom sur l'écran « LA FAMILLE ».
        // ⛔ `300f` ÉTAIT UNE SUPPOSITION, PAS UNE LECTURE — et elle rendait la fiche 1,31× trop
        // grande. La maquette dit `.tel{width:min(392px,92vw)}`. La référence vit désormais dans
        // `EchelleMaquette`, UNE seule fois pour tout le client : le shell, lui, faisait la faute
        // INVERSE (valeurs CSS recopiées telles quelles, donc 3,27× trop petit). Deux écrans
        // voisins, deux échelles fausses en sens contraires — invisible à qui compare un élément
        // à son homologue, évident dès qu'on compare l'écran ENTIER à l'écran entier.

        /// <summary>Hauteur de `.fiche` MESURÉE sur la maquette (`getBoundingClientRect`), jamais
        /// estimée depuis les paddings : 169,19 px CSS pour un téléphone de 392 × 696,875.</summary>
        private const float FicheHauteurCss = 169.19f;

        /// <summary>Largeur de `.fiche` mesurée sur la maquette : 366,00 px CSS (392 − 2×13).</summary>
        private const float FicheLargeurCss = 366f;

        /// <summary>Retrait horizontal du contenu dans `.fiche` : 17,00 px CSS mesurés
        /// (`padding:13px 16px 14px` + 1 px de bordure).</summary>
        private const float FichePadX = 17f;

        private RectTransform ficheRoot;
        private TextMeshProUGUI ficheTitre, ficheType, ficheSortie;
        private TextMeshProUGUI[] ficheStatValeurs = new TextMeshProUGUI[3];
        private TextMeshProUGUI[] ficheStatLibelles = new TextMeshProUGUI[3];
        private string ficheOperationalType;
        private string ficheConditionBand;
        private bool collecteEnCours;
        private bool blanchimentEnCours;

        // Hooks du geste réel, lisibles par le test sans exposer les détails de rendu.
        public string FicheSafehouseId { get; private set; }
        public string FicheDealerId { get; private set; }
        public int FicheCollecteTentatives { get; private set; }
        public int FicheCollecteReussites { get; private set; }
        public DistrictCollectOutcome DerniereCollecte { get; private set; }
        public int FicheBlanchimentTentatives { get; private set; }
        public int FicheBlanchimentReussites { get; private set; }
        public DistrictLaunderOutcome DernierBlanchiment { get; private set; }

        /// <summary>Le bâtiment actuellement ouvert dans la fiche — `null` si elle est fermée.
        /// Test hook : une falsifiable peut vérifier QUEL bâtiment est ouvert, pas seulement qu'une
        /// fiche existe.</summary>
        public string FicheBuildingId { get; private set; }

        // ①-0 (2026-09-23, écart ① `e2bd7681` §0.2, décision de l'orchestrateur) — AMÉLIORER ouvre la fiche OPÉRATIONNELLE du
        // bâtiment AFFICHÉ (`IOuvreurDeFicheOperationnelle`, implémenté par le shell), où vit le bouton de palier. Avant : « ça se
        // fait sur la fiche du bâtiment » renvoyait vers un écran que rien n'ouvrait avec un bâtiment — la route morte.
        private GameObject ficheBoutonAmeliorer;
        /// <summary>Le bouton AMÉLIORER est-il montré pour le bâtiment de la fiche ?</summary>
        public bool FicheAmeliorerMontre => ficheBoutonAmeliorer != null && ficheBoutonAmeliorer.activeSelf;

        // Passe UX du 26/09 (rapport §G P4) — le bouton PRINCIPAL (doré) était « COLLECTER » sur une case « Rien à collecter » : un
        // appel à agir sur rien. Il n'est ACTIF que s'il y a de quoi ramasser (`harvest_band` AVAILABLE ou FULL) ; sinon il reste à sa
        // place (la rangée des trois actions du canon ne bouge pas) mais ESTOMPÉ et sans effet. Décidé (reco, 26/09) : désactiver
        // plutôt que masquer — un trou dans la rangée se lirait comme un bouton perdu.
        // Suite du §G P4 (26/09, ordre de l'orchestrateur) — Décidé (reco, 26/09) : chaque geste suit le TYPE du bâtiment. Le canon
        // (`hud-brennar.html`) ne dessine qu'UNE fiche, celle d'un bar, avec ses trois actions ; il ne dit rien des autres types. Un
        // bouton montré sur un bâtiment où il ne peut rien (« Collecte : choisissez un point de vente. ») est le même défaut que
        // COLLECTER sur « Rien » : il reste à sa place du canon, estompé et sans effet.
        //   · COLLECTER : un point de vente (`dealer_spot_front`) qui a de quoi ramasser ;
        //   · BLANCHIR  : un commerce de façade (`front_shop`) — la planque vide est dite au geste (table 63) ;
        //   · « Cuire »   : sur un bâtiment qui cuisine, la PREMIÈRE case change de rôle et mène au pupitre de ② (décision f2 du 23/12, AR-4). Elle ne
        //                  dépend que du type : l'état de la cuisson n'est pas connu de ① (seul `harvest_band` l'est).
        private GameObject ficheBoutonCollecter, ficheBoutonBlanchir;
        public const float CollecterEstompe = 0.35f;
        private TextMeshProUGUI ficheCollecterLibelle, ficheAmeliorerLibelle;
        /// <summary>Vrai si la 1ʳᵉ case est active EN TANT QUE COLLECTER sur la fiche ouverte.</summary>
        public bool FicheCollecterActif => Actif(ficheBoutonCollecter) && !CuirePossible(ficheOperationalType);
        /// <summary>Vrai si la 1ʳᵉ case est active EN TANT QUE « Cuire » sur la fiche ouverte.</summary>
        public bool FicheCuireActif => Actif(ficheBoutonCollecter) && CuirePossible(ficheOperationalType);
        /// <summary>Les types qui cuisent. Copie de `BuildingCardController.Cuisine` (assembly `Operational`, qui référence `CityMap` :
        /// le cycle interdit l'appel) ; la parité est gardée par un test.</summary>
        public static bool CuirePossible(string operationalType) =>
            operationalType == "lab" || operationalType == "specialized_lab" || operationalType == "refinery" || operationalType == "press_house";
        /// <summary>Vrai si BLANCHIR est actif sur la fiche ouverte.</summary>
        public bool FicheBlanchirActif => Actif(ficheBoutonBlanchir);
        private static bool Actif(GameObject go) => go != null && go.GetComponent<Button>() != null && go.GetComponent<Button>().interactable;
        /// <summary>Il y a de quoi ramasser : `harvest_band` AVAILABLE (prêt) ou FULL (plein, quelque chose s'est arrêté).</summary>
        public static bool ACollecter(string harvestBand) => harvestBand == "AVAILABLE" || harvestBand == "FULL";
        /// <summary>COLLECTER a un sens : un point de vente, avec de quoi ramasser.</summary>
        public static bool CollecterPossible(string operationalType, string harvestBand) =>
            operationalType == "dealer_spot_front" && ACollecter(harvestBand);
        /// <summary>BLANCHIR a un sens : un commerce de façade (le seul qui porte un nœud de blanchiment de tête) EN SERVICE.
        /// Hors service (`condition_band` servi et différent de SOUND) : le back refuse le dépôt ET le devis
        /// (409 LAUNDERING_FRONT_DOWN). Bande nulle ou vide : le type seul décide.</summary>
        public static bool BlanchirPossible(string operationalType, string conditionBand) =>
            operationalType == "front_shop" && (string.IsNullOrEmpty(conditionBand) || conditionBand == "SOUND");

        private static void PoserAction(GameObject bouton, bool actif)
        {
            if (bouton == null) return;
            Button b = bouton.GetComponent<Button>();
            if (b != null) b.interactable = actif;
            CanvasGroup g = bouton.GetComponent<CanvasGroup>();
            if (g == null) g = bouton.AddComponent<CanvasGroup>();
            g.alpha = actif ? 1f : CollecterEstompe;
        }
        /// <summary>L'id transmis à la dernière ouverture de la fiche opérationnelle (null avant).</summary>
        public string DerniereFicheOperationnelleDemandee { get; private set; }
        /// <summary>Couture de test : un ouvreur posé ici passe AVANT celui du shell (aucun shell étranger ne répond à sa place).</summary>
        public MafiaCleanCity.Shell.IOuvreurDeFicheOperationnelle OuvreurPourTest;

        /// <summary>Les types dont la fiche opérationnelle porte un bouton de palier (`BuildingCardController` : `specialized_lab`
        /// → `upgrade-tier`, `distribution_hub` → `upgrade-hub-tier`, `money_holding` → `upgrade-money-holding-tier`). AMÉLIORER
        /// est ABSENT sur tout autre type. ⚠️ `lab`, `refinery`, `press_house` ont une route côté back
        /// (`upgrade-equipment-tier`) que la fiche opérationnelle n'expose pas encore : absents ici tant qu'elle ne le fait pas
        /// (écart ①, lot suivant de ②), plutôt qu'un bouton qui mène à un écran sans bouton.</summary>
        public static bool AmeliorableDepuisLaFiche(string operationalType) =>
            operationalType == "specialized_lab" || operationalType == "distribution_hub" || operationalType == "money_holding";
        public bool FicheOuverte => ficheRoot != null && ficheRoot.gameObject.activeSelf;

        /// <summary>Une dimension EN PX CSS DE LA MAQUETTE, ramenée en unités de canvas.
        /// Délègue à `EchelleMaquette` — l'unique référence du client.</summary>
        private float FD(float valeurMaquette) => MafiaCleanCity.Shell.EchelleMaquette.Px(valeurMaquette, root);

        /// <summary>Variante planchée à 1, RÉSERVÉE aux traits et aux corps de texte.
        /// ⛔ Jamais sur une grandeur qui peut être négative (retrait, débord) : le plancher en
        /// retournerait le signe.</summary>
        private int FDi(float v) => MafiaCleanCity.Shell.EchelleMaquette.PxTrait(v, root);

        private void BuildFiche(Transform parent)
        {
            // `.fiche{margin:0 12px 12px}` — une feuille ANCRÉE EN BAS qui recouvre la ville, pas un
            // panneau dans le flux. Elle vit au-dessus du décor et sous le dock.
            GameObject go = NewUI("FicheBatiment", parent);
            ficheRoot = (RectTransform)go.transform;
            ficheRoot.anchorMin = new Vector2(0f, 0f);
            ficheRoot.anchorMax = new Vector2(1f, 0f);
            ficheRoot.pivot = new Vector2(0.5f, 0f);
            ficheRoot.offsetMin = new Vector2(FD(12f), MafiaCleanCity.Shell.ShellChrome.BottomInsetPx + FD(12f));
            ficheRoot.offsetMax = new Vector2(-FD(12f), 0f);
            // ⛔ 112 ÉTAIT UNE ESTIMATION, ET ELLE COUPAIT LES BOUTONS. Mesuré au navigateur sur
            // la maquette elle-même (`Tools/mesurer-maquette.py`, sortie commitée à côté) :
            //   `.fiche` = 366,00 × 169,19 px CSS, posée à (13,00 · 424,52) dans un `.tel` de
            //   392 × 696,875 — donc 34 % plus HAUTE que ce que j'avais posé. Les trois actions
            //   dépassaient par le bas et le masque les tranchait net.
            // *Une boîte plus PETITE que son contenu est le miroir de la boîte plus grande : l'une
            // ment sur la place prise, l'autre ampute — et aucune des deux ne lève d'erreur.*
            ficheRoot.sizeDelta = new Vector2(ficheRoot.sizeDelta.x, FD(FicheHauteurCss));

            // `background:linear-gradient(180deg,#0c1320ef,#080d17f6)` + `border-radius:14px`
            // La plaque est CLIPPÉE en rectangle arrondi (le dégradé peint un quad : sans masque,
            // les angles dépassent — défaut mesuré et fermé sur l'écran « LA FAMILLE »).
            Image masque = go.AddComponent<Image>();
            masque.sprite = MafiaCleanCity.Shell.ProceduralUI.RoundedRectMask(FDi(14f));
            masque.type = Image.Type.Sliced;
            masque.color = Color.white;
            Mask m = go.AddComponent<Mask>();
            m.showMaskGraphic = false;

            GameObject plaqueGo = NewUI("Plaque", go.transform);
            Stretch((RectTransform)plaqueGo.transform, Vector2.zero, Vector2.zero);
            Image plaque = plaqueGo.AddComponent<Image>();
            // ⛔ LA PLAQUE LAISSAIT PASSER 7,4× TROP DE FOND (mesuré par un juge visuel ⊥ :
            // transmittance apparente 0,029 au canon contre 0,214 en jeu). Trait d'identité perdu —
            // « la fiche est une plaque de verre FUMÉ, plus sombre que la carte » — et l'art (grues,
            // docks, eau) se lisait au travers.
            //   Cause : le navigateur compose en sRGB, le client en linéaire, et le mélange linéaire
            //   favorise la couleur claire. Ce n'est pas une erreur de valeur, c'est une erreur de
            //   MODÈLE — d'où six symptômes pour une cause.
            //   La plaque flotte sur l'ART, donc le fond est INCONNU : aucune solution exacte à une
            //   seule opacité n'existe. On rend donc un AJUSTEMENT déclaré, sur des fonds déclarés,
            //   avec son résidu — et ce qui rend l'ajustement crédible est une mesure : en résolvant
            //   conjointement l'opacité ET la teinte, l'optimum laisse la TEINTE INCHANGÉE.
            float residuHaut, residuBas;
            Color plaqueHaut = DesignTokens.Current.ficheGlassTop;
            Color plaqueBas = DesignTokens.Current.ficheGlassBottom;
            plaqueHaut.a = MafiaCleanCity.Shell.ProceduralUI.AlphaVoileSurFondQuelconque(
                plaqueHaut, plaqueHaut.a, out residuHaut);
            plaqueBas.a = MafiaCleanCity.Shell.ProceduralUI.AlphaVoileSurFondQuelconque(
                plaqueBas, plaqueBas.a, out residuBas);
            plaque.sprite = MafiaCleanCity.Shell.ProceduralUI.VerticalGradient(64, plaqueHaut, plaqueBas);
            plaque.type = Image.Type.Simple;
            plaque.color = Color.white;
            plaque.raycastTarget = false;

            // `.fiche::after` — le filet laiton du bord HAUT, qui s'estompe aux deux bouts
            // (`transparent, laiton 30%, laiton 70%, transparent`), en retrait de 14 de chaque côté.
            GameObject filetGo = NewUI("Filet", go.transform);
            RectTransform filetRt = (RectTransform)filetGo.transform;
            filetRt.anchorMin = new Vector2(0f, 1f);
            filetRt.anchorMax = new Vector2(1f, 1f);
            filetRt.pivot = new Vector2(0.5f, 1f);
            filetRt.offsetMin = new Vector2(FD(14f), -FD(1f));
            filetRt.offsetMax = new Vector2(-FD(14f), 0f);
            Image filet = filetGo.AddComponent<Image>();
            filet.sprite = MafiaCleanCity.Shell.ProceduralUI.HorizontalFade(256, 0.30f, 0f);
            filet.color = DesignTokens.Current.hudHairlineGold;
            filet.raycastTarget = false;

            GameObject corps = NewUI("Corps", go.transform);
            RectTransform corpsRt = (RectTransform)corps.transform;
            corpsRt.anchorMin = new Vector2(0f, 1f);
            corpsRt.anchorMax = new Vector2(1f, 1f);
            corpsRt.pivot = new Vector2(0.5f, 1f);
            corpsRt.offsetMin = new Vector2(FD(FichePadX), 0f);
            corpsRt.offsetMax = new Vector2(-FD(FichePadX), 0f);
            corpsRt.sizeDelta = new Vector2(corpsRt.sizeDelta.x, FD(FicheHauteurCss));

            // ⛔⛔ PLUS AUCUN `VerticalLayoutGroup` ICI, ET C'EST LE CORRECTIF, PAS UN DÉTAIL.
            // La pile était empilée par un layout avec des hauteurs ESTIMÉES (20 · 13 · 46 · 18 ·
            // 11 · 34 · 12). Un juge visuel ⊥ a mesuré le résultat : toute la pile comprimée et
            // calée en haut — filet→titre 20,7→16,3 · titre→sous-titre 10,6→5,9 · valeurs→libellés
            // 8,9→**3,3** · libellés→boutons 16,0→**7,2** — et le déficit cumulé (22,5) retrouvé
            // en bas, où **un quart de la plaque restait vide** (marge sous les boutons 15,0→42,9).
            //   Un layout ne peut pas restituer un rythme qu'on ne lui a pas donné : il répartit ce
            //   qu'on lui déclare. Les hauteurs déclarées étaient fausses, donc le rythme aussi.
            // ⇒ Chaque partie est désormais POSÉE à l'offset MESURÉ sur la maquette
            //   (`Tools/mesurer-maquette.py`, sortie commitée) :
            //       .titre .serif   y  17,00  h 17,00
            //       .titre .type    y  40,80  h 13,94
            //       .stats          y  64,73  h 37,64   (valeurs y 67,73 h 16,00 · libellés y 89,20 h 13,17)
            //       .actions        y 114,38  h 39,81
            //       marge basse     169,19 − (114,38 + 39,81) = 15,00
            //   Contrôle d'arithmétique du découpage : la somme rend la hauteur totale.

            // ── la TÊTE (titre + type) : le bouton de ① vers ② est le PARENT de ce que le joueur touche ───────────────
            // Retour d'appui v5, E-R5 (décision f2 du 11/11) : `Tete_OuvrirFiche` n'était qu'une zone α 0 posée PAR-DESSUS le titre et le
            // type, FRÈRE d'eux sous `Corps` ; rien ne peignait dans son sous-arbre, donc `Retour.Decider` ne trouvait ni matière (cas 1-2),
            // ni voile sur lui (cas 3), et le parent `Corps` (169,19 de haut, rapport d'aires 4,48 > 2) est refusé au cas 4 : `Aucun`, rouge
            // certain par construction. Le titre et le type sont désormais ses ENFANTS : la structure dit enfin ce que le joueur voit, et le
            // voile du cas 3 couvre la tête seule. AUCUN pixel ne bouge : la tête garde son rect (y 17,00 · h 37,74) et ses enfants sont
            // posés aux offsets recalculés dans SON repère (titre y 0 · h 17,00 ; type y 23,80 · h 13,94 — somme 40,80, bas 37,74 = bas de la tête).
            const float yTeteCss = 17.00f;
            GameObject tete = NewUI("Tete_OuvrirFiche", corps.transform);
            PoserDansFiche((RectTransform)tete.transform, yTeteCss, 40.80f + 13.94f - yTeteCss);

            // ── titre (`.fiche .titre .serif`) ────────────────────────────────────────────────
            ficheTitre = NewText("Titre", tete.transform, "", FDi(16f), TextAlignmentOptions.Center);
            ficheTitre.font = DesignTokens.Current.hudSerifFont;
            ficheTitre.characterSpacing = 13f;                       // `.13em`
            ficheTitre.color = DesignTokens.Current.hudMoneyGold;     // --or-vif
            // ①-2 : la maquette ÉCRIT le titre en capitales (« LE VERGE D'OR ») ; juge ⊥ r2 m5 « casse mixte ».
            ficheTitre.fontStyle = FontStyles.UpperCase;
            ficheTitre.fontFeatures.Clear();
            // ⛔⛔ UNE SEULE LIGNE, ET C'EST LA BOÎTE QUI L'IMPOSE — mesuré à l'exécution le
            // 2026-09-06 (`FicheTeteGeometriePlayModeTests`, run scopé `FicheTete`) :
            //     titre « Outillage Halde — La Lisière, îlot 1501 »  →  lignes = 2
            //     encre du titre à 8,80 px CSS du haut du panneau, pour une boîte posée à 17,00
            //     blanc titre → sous-titre = 1,76 px CSS  (le canon en donne 11,00)
            // Le repli par défaut de TMP est `Normal`, et `TextAlignmentOptions.Center` vaut
            // « MILIEU + centre », pas « centre horizontal » : un bloc de deux lignes centré dans
            // une boîte d'UNE ligne (17,00 CSS) déborde donc SYMÉTRIQUEMENT — vers le haut dans le
            // padding du panneau, vers le bas sur le sous-titre. **Un seul mécanisme produit les
            // deux nombres du juge.**
            // ★ Et c'est le SOUS-TITRE qui l'a prouvé avant toute mesure : il est posé à un offset
            //   ABSOLU (40,80 CSS, `PoserDansFiche`). Un padding faux ou une échelle fausse
            //   l'auraient déplacé LUI AUSSI, donc n'auraient pas pu rétrécir le blanc. Seule une
            //   encre qui descend plus bas le peut. Mesuré ensuite : échelle relative racine→titre
            //   = 1,000000, canvas 1280 u, boîte y=17,00 h=17,00 — l'échelle était innocente.
            // ⚠️ Ce que ce correctif NE ferme PAS : le titre occupe encore la largeur utile quand
            //   le nom servi est long (F2). Ce n'est pas un défaut de rendu — le canon montre une
            //   plaque de 42,7 % parce que son nom tient en deux mots, là où le back sert
            //   « enseigne — district, îlot N ». Raccourcir ce que la clé compose est un arbitrage
            //   de CONTENU, pas un réglage de texte.
            ficheTitre.textWrappingMode = TextWrappingModes.NoWrap;
            ficheTitre.enableAutoSizing = true;
            ficheTitre.fontSizeMax = FDi(16f);
            // ⛔ Le plancher n'est pas un ornement : sans lui, TMP réduit jusqu'à l'illisible sur
            // un nom très long. 10 px CSS est la hauteur des micro-libellés du bandeau — la plus
            // petite typographie que cette DA assume déjà ailleurs, donc un plancher MESURÉ sur le
            // dessin et non choisi. Si un nom l'atteint, le titre débordera de sa boîte en LARGEUR
            // (visible, donc jugeable) plutôt que de se replier en silence sur deux lignes.
            ficheTitre.fontSizeMin = FDi(10f);
            PoserDansFiche((RectTransform)ficheTitre.transform, 17.00f - yTeteCss, 17.00f);

            ficheType = NewText("Type", tete.transform, "", FDi(9f), TextAlignmentOptions.Center);
            ficheType.characterSpacing = 20f;                        // `.2em`
            ficheType.fontStyle = FontStyles.UpperCase;              // `.fiche .titre .type{text-transform:uppercase}` (①-2)
            ficheType.color = DesignTokens.Current.hudCremeSecondary;
            PoserDansFiche((RectTransform)ficheType.transform, 40.80f - yTeteCss, 13.94f);

            // B1 (passe UX 2026-09-24) — la TÊTE de la fiche (titre + type) ouvre la fiche opérationnelle ② du bâtiment AFFICHÉ,
            // quel que soit son type. AMÉLIORER, montré pour 3 types seulement, était le SEUL chemin vers ② : le kit d'un joueur
            // neuf (`lab`, `stash`, `front_shop`, `cash_safehouse`) n'y arrivait jamais, et la cuisson ne se lance que là.
            // Une zone de toucher transparente, comme la cellule du bâtiment (`tete`, créée plus haut, parent du titre et du type) ;
            // aucun trait nouveau n'est peint (le signe de l'affordance est à dessiner par l'atelier).
            Image zoneTete = tete.AddComponent<Image>();
            Color invisibleTete = Color.white; invisibleTete.a = 0f;
            zoneTete.color = invisibleTete;
            zoneTete.raycastTarget = true;
            Button tapTete = Retour.NouveauBouton(tete);
            tapTete.transition = Selectable.Transition.None;
            tapTete.targetGraphic = zoneTete;
            tapTete.onClick.AddListener(OuvrirFicheOperationnelle);
            // §G P4 (26/09) — « la tête est touchable mais rien ne le montre ». Décidé (reco, 26/09) : le titre du bâtiment est SOULIGNÉ,
            // le signe le plus discret d'un « ceci s'ouvre » — ni glyphe (garde G1 des Replis), ni couleur neuve, ni chrome. La tête reste
            // touchable : c'est le seul chemin de ① vers ② (et vers la cuisson) pour un labo, un stash, une planque.
            ficheTitre.fontStyle |= FontStyles.Underline;

            // ── les trois cases, en TIERS ÉGAUX ──────────────────────────────────────────────
            // ⛔ Elles étaient dimensionnées AU CONTENU (`childForceExpandWidth` sur des textes qui
            // portent une largeur préférée) : mesuré 125,5 · 116,2 · 94,0 au lieu de trois fois
            // 110,7, soit un rapport max/min de **1,34** — et la valeur centrale poussée à 16,3 CSS
            // HORS de l'axe de l'écran. Le canon donne trois colonnes strictement égales ; on les
            // pose donc par calcul, sans layout à convaincre.
            float largeurContenu = FicheLargeurCss - 2f * FichePadX;   // 366 − 34 = 332
            float colonne = largeurContenu / 3f;                        // 110,667
            for (int i = 0; i < 3; i++)
            {
                float x0 = i * colonne;

                // `.stats>div{border-right:1px solid #ffffff10}` — sauf la dernière.
                if (i < 2)
                {
                    GameObject sep = NewUI("Sep", corps.transform);
                    RectTransform sr = (RectTransform)sep.transform;
                    sr.anchorMin = new Vector2(0f, 1f);
                    sr.anchorMax = new Vector2(0f, 1f);
                    sr.pivot = new Vector2(0f, 1f);
                    sr.sizeDelta = new Vector2(FD(1f), FD(37.64f));
                    sr.anchoredPosition = new Vector2(FD(x0 + colonne), -FD(64.73f));
                    Image si = sep.AddComponent<Image>();
                    // `#ffffff10` sur la plaque — fond CONNU, donc résolution EXACTE par canal.
                    Color blanc = Color.white; blanc.a = 1f;
                    bool joignable;
                    si.color = MafiaCleanCity.Shell.ProceduralUI.CouleurPourMelangeLineaire(
                        blanc, DesignTokens.Current.ficheGlassTop, 0.063f, out joignable);
                    si.raycastTarget = false;
                }

                ficheStatValeurs[i] = NewText("Valeur", corps.transform, "—", FDi(14.5f), TextAlignmentOptions.Center);
                ficheStatValeurs[i].font = DesignTokens.Current.hudSerifFont;
                PoserColonne((RectTransform)ficheStatValeurs[i].transform, x0, colonne, 67.73f, 16.00f);

                ficheStatLibelles[i] = NewText("Libelle", corps.transform, "", FDi(8.5f), TextAlignmentOptions.Center);
                ficheStatLibelles[i].characterSpacing = 14f;          // `.14em`
                ficheStatLibelles[i].color = DesignTokens.Current.hudCremeSecondary;
                PoserColonne((RectTransform)ficheStatLibelles[i].transform, x0, colonne, 89.20f, 13.17f);
            }

            // ── les trois actions ─────────────────────────────────────────────────────────────
            // `.actions{gap:9px}` · `.btn{flex:1}` ⇒ (332 − 2×9) / 3 = 104,667 chacun.
            float largeurBouton = (largeurContenu - 2f * 9f) / 3f;
            BuildFicheBouton(corps.transform, "COLLECTER", string.Empty, or: true, action: () => ActionFiche("COLLECTER"),
                             x: 0f, largeur: largeurBouton);
            BuildFicheBouton(corps.transform, "BLANCHIR", string.Empty, or: false, action: () => ActionFiche("BLANCHIR"),
                             x: largeurBouton + 9f, largeur: largeurBouton);
            BuildFicheBouton(corps.transform, "AMÉLIORER", string.Empty, or: false, action: () => ActionFiche("AMÉLIORER"),
                             x: 2f * (largeurBouton + 9f), largeur: largeurBouton);
            Transform btnAmeliorer = corps.transform.Find("Btn_AMÉLIORER");
            ficheBoutonAmeliorer = btnAmeliorer != null ? btnAmeliorer.gameObject : null;
            ficheAmeliorerLibelle = btnAmeliorer != null ? btnAmeliorer.Find("Texte").GetComponent<TextMeshProUGUI>() : null;
            Transform btnCollecter = corps.transform.Find("Btn_COLLECTER");
            ficheBoutonCollecter = btnCollecter != null ? btnCollecter.gameObject : null;
            ficheCollecterLibelle = btnCollecter != null ? btnCollecter.Find("Texte").GetComponent<TextMeshProUGUI>() : null;
            Transform btnBlanchir = corps.transform.Find("Btn_BLANCHIR");
            ficheBoutonBlanchir = btnBlanchir != null ? btnBlanchir.gameObject : null;
            ficheBlanchirLibelle = btnBlanchir != null ? btnBlanchir.Find("Texte").GetComponent<TextMeshProUGUI>() : null;
            RetenirLaPlanque(FicheSafehouseId, FichePlanqueVide);   // le mot du bouton s'écrit là, et là seulement

            // Le retour d'une action. Posé EN SURIMPRESSION de la rangée d'actions plutôt qu'à sa
            // suite : dans le flux, il consommait de la hauteur en permanence pour un texte vide
            // 99 % du temps — et cette hauteur manquait au rythme du reste.
            ficheSortie = NewText("Sortie", corps.transform, "", FDi(9f), TextAlignmentOptions.Center);
            ficheSortie.color = DesignTokens.Current.hudCremeSecondary;
            PoserDansFiche((RectTransform)ficheSortie.transform, 155.0f, 14.0f);
            // La phrase d'après BLANCHIR (montant parti + filière) est longue : le corps se réduit, le cadre ne bouge pas.
            ficheSortie.enableAutoSizing = true;
            ficheSortie.fontSizeMax = FDi(9f);
            ficheSortie.fontSizeMin = FD(7.5f);

            go.SetActive(false);
        }

        /// <summary>Pose une partie sur toute la largeur du corps, à l'offset vertical MESURÉ sur
        /// la maquette (en px CSS depuis le haut de `.fiche`).</summary>
        private void PoserDansFiche(RectTransform rt, float yCss, float hauteurCss)
        {
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.offsetMin = new Vector2(0f, rt.offsetMin.y);
            rt.offsetMax = new Vector2(0f, rt.offsetMax.y);
            rt.sizeDelta = new Vector2(0f, FD(hauteurCss));
            rt.anchoredPosition = new Vector2(0f, -FD(yCss));
        }

        /// <summary>Pose une partie dans UNE colonne de tiers, à l'offset vertical mesuré.</summary>
        private void PoserColonne(RectTransform rt, float xCss, float largeurCss, float yCss, float hauteurCss)
        {
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.sizeDelta = new Vector2(FD(largeurCss), FD(hauteurCss));
            rt.anchoredPosition = new Vector2(FD(xCss), -FD(yCss));
        }

        private static void AjouterHauteur(GameObject go, float h)
        {
            LayoutElement le = go.GetComponent<LayoutElement>() ?? go.AddComponent<LayoutElement>();
            le.minHeight = h; le.preferredHeight = h; le.flexibleHeight = 0f;
        }

        /// <summary>Un bouton de la fiche. `.btn.or` = le SEUL coloré (dégradé d'or, encre sombre) ;
        /// `.btn.ligne` = un bouton-filet. Le canon insiste : « une seule action colorée ».</summary>
        private void BuildFicheBouton(Transform parent, string idStable, string libelle, bool or,
                                      UnityEngine.Events.UnityAction action, float x, float largeur)
        {
            GameObject go = NewUI($"Btn_{idStable}", parent);
            // `.actions` y=114,38 h=39,81 — mesuré au navigateur, posé, jamais réparti.
            PoserColonne((RectTransform)go.transform, x, largeur, 114.38f, 39.81f);
            // ⛔⛔ LE REMPLISSAGE PREND LA FORME DU TRACÉ, il ne se contente plus de vivre dessous.
            // Un juge ⊥ mesure sur COLLECTER « un remplissage doré à angles DROITS avec le tracé
            // arrondi dessiné DEDANS ⇒ quatre oreilles d'environ 5×5 CSS », retrait de coin **0,00
            // mesuré ×9** contre 8,67 → 2,67 au canon. La cause est structurelle : le fond était une
            // `Image` rectangulaire et l'arrondi un ENFANT posé par-dessus. *Un contour arrondi
            // dessiné sur un fond carré ne l'arrondit pas — il le souligne.*
            // ⇒ Le fond devient donc le GRAPHIQUE D'UN MASQUE à coins arrondis (le même rayon que le
            //   tracé, lu à la même source), et le remplissage — dégradé ou aplat — passe dans un
            //   enfant qu'il découpe. Appliqué aux DEUX variantes, pas seulement à celle que le juge
            //   a vue : l'aplat translucide a les mêmes oreilles, simplement moins visibles.
            // ⚠️ Le graphique du masque n'est pas affiché (`showMaskGraphic = false`) : il découpe,
            //   il ne peint pas. Et un `Image` EST un `MaskableGraphic`, donc l'enfant est bien
            //   atteint par le masque — la vérification que ce dépôt a déjà payée sur un `Graphic`
            //   nu qu'aucun masque ne pouvait toucher.
            Image fond = go.AddComponent<Image>();
            fond.sprite = MafiaCleanCity.Shell.ProceduralUI.RoundedRectMask(FDi(9f));
            fond.type = Image.Type.Sliced;
            fond.color = Color.white;
            fond.raycastTarget = false;
            var masque = go.AddComponent<Mask>();
            masque.showMaskGraphic = false;

            GameObject remplissageGo = NewUI("Remplissage", go.transform);
            Stretch((RectTransform)remplissageGo.transform, Vector2.zero, Vector2.zero);
            remplissageGo.AddComponent<LayoutElement>().ignoreLayout = true;
            Image fondPeint = remplissageGo.AddComponent<Image>();
            fondPeint.raycastTarget = false;
            if (or)
            {
                // `background:linear-gradient(180deg,#e9c56b,#c99a37); border:1px solid #8a611c`
                fondPeint.sprite = MafiaCleanCity.Shell.ProceduralUI.VerticalGradient(64,
                    DesignTokens.Current.ficheCtaOrHaut, DesignTokens.Current.ficheCtaOrBas);
                fondPeint.type = Image.Type.Simple;
                fondPeint.color = Color.white;
            }
            else
            {
                // `.btn.ligne{background:#ffffff0a}` — le juge l'a mesuré **×4,78 trop fort**.
                // Le fond est CONNU (la plaque de la fiche) ⇒ résolution EXACTE par canal, pas un
                // ajustement : trois équations, trois inconnues.
                bool atteignable;
                fondPeint.color = MafiaCleanCity.Shell.ProceduralUI.CouleurPourMelangeLineaire(
                    Color.white, DesignTokens.Current.ficheGlassTop, 0.039f, out atteignable);
            }

            GameObject masqueGo = NewUI("Coins", go.transform);
            Stretch((RectTransform)masqueGo.transform, Vector2.zero, Vector2.zero);
            masqueGo.AddComponent<LayoutElement>().ignoreLayout = true;
            Image trait = masqueGo.AddComponent<Image>();
            Color bord = DesignTokens.Current.ficheCtaOrBord;
            if (!or)
            {
                // `#ffffff2a` sur la plaque — mesuré ×2,11 trop fort. Fond connu ⇒ exact.
                bool atteignableBord;
                bord = MafiaCleanCity.Shell.ProceduralUI.CouleurPourMelangeLineaire(
                    Color.white, DesignTokens.Current.ficheGlassTop, 0.165f, out atteignableBord);
            }
            trait.sprite = MafiaCleanCity.Shell.ProceduralUI.RoundedRectOutline(FDi(9f), FD(1f), bord);
            trait.type = Image.Type.Sliced;
            trait.color = Color.white;
            trait.raycastTarget = false;

            TextMeshProUGUI t = NewText("Texte", go.transform, libelle, FDi(11.5f), TextAlignmentOptions.Center);
            t.characterSpacing = 12f;                                  // `.12em`
            t.fontStyle = FontStyles.Bold;                             // `font-weight:600`
            t.color = or ? DesignTokens.Current.ficheCtaOrEncre : DesignTokens.Current.hudCreme;
            Stretch((RectTransform)t.transform, Vector2.zero, Vector2.zero);
            t.raycastTarget = false;

            Button b = Retour.NouveauBouton(go, fondPeint);
            b.transition = Selectable.Transition.None;
            b.targetGraphic = fond;
            fond.raycastTarget = true;   // sans elle, le doigt traverse le geste de la fiche
            b.onClick.AddListener(action);
        }

        /// <summary>Le nom du bâtiment, résolu par le catalogue i18n — ou LA CLÉ, visible, jamais un
        /// texte inventé (contrat d'I18nCatalog.Traduire). MÊME PATRON que
        /// `BuildingCardController.NomDuBatiment` (mesuré le 2026-09-02, mais sur `…/interior` —
        /// forme des params NON réutilisée telle quelle, voir DistrictBuildingNameParamsDto). Repli
        /// sur `LibellesBatiment.Type` — déjà établi ICI, plus informatif qu'un libellé générique —
        /// tant que le back ne sert encore aucune clé pour ce bâtiment (environnement plus ancien,
        /// ou bâtiment que le lot fiction n'a pas encore couvert).</summary>
        /// <summary>①-1 — « À COLLECTER » : `district.harvest.<valeur>` (Rien / Prêt / Plein), hors domaine « — ».</summary>
        public static string ValeurACollecter(string harvestBand)
        {
            string repli;
            switch (harvestBand)
            {
                case "NOTHING": repli = "Rien"; break;
                case "AVAILABLE": repli = "Prêt"; break;
                case "FULL": repli = "Plein"; break;
                default: return "—";
            }
            return MafiaCleanCity.I18n.Libelle.ParValeur("district", "harvest", harvestBand, repli);
        }

        /// <summary>①-1 — or-vif quand il y a de quoi ramasser (l'argent), braise quand c'est plein (quelque chose s'est arrêté,
        /// `capacity-guard.service.ts:70-78`), crème-2 sinon.</summary>
        public static Color TeinteACollecter(string harvestBand) =>
            harvestBand == "AVAILABLE" ? DesignTokens.Current.hudMoneyGold
            : harvestBand == "FULL" ? DesignTokens.Current.hudGaugeArcHot
            : DesignTokens.Current.hudCremeSecondary;

        /// <summary>①-1 — « REVENUS » : `district.revenue.<valeur>` (Au repos / Rapporte), hors domaine « — ».</summary>
        public static string ValeurRevenus(string revenueBand)
        {
            string repli;
            switch (revenueBand)
            {
                case "IDLE": repli = "Au repos"; break;
                case "EARNING": repli = "Rapporte"; break;
                default: return "—";
            }
            return MafiaCleanCity.I18n.Libelle.ParValeur("district", "revenue", revenueBand, repli);
        }

        /// <summary>①-2 (2026-09-23, écart ① `e2bd7681` §2 M12, décision de l'orchestrateur) — le titre de la fiche est
        /// l'ENSEIGNE seule (`name_i18n.params.enseigne`, « Transit Marrek »), comme « LE VERGE D'OR » de la maquette : le nom
        /// COMPLET (« Mécanique Skeld — La Lisière, îlot 1501, n° 2 ») occupait 90 % de la plaque (juge ⊥ r9 m5, r3 F2) et
        /// forçait l'autosize vers son plancher. Le district et l'îlot restent dans le nom composé, ailleurs. Sans enseigne
        /// servie : le nom composé, puis le type — jamais un nom deviné.</summary>
        public static string TitreDeFiche(DistrictInteriorBuildingDto b)
        {
            if (b == null) return string.Empty;
            string enseigne = b.name_i18n != null && b.name_i18n.@params != null ? b.name_i18n.@params.enseigne : null;
            if (!string.IsNullOrWhiteSpace(enseigne)) return enseigne.Trim();
            return ResoudreNomBatiment(b);
        }

        /// <summary>①-2 — le sous-titre (`.fiche .titre .type`, « Bar · Quartier général » dans la maquette) : la ligne « type · lieu »
        /// de l'atelier (`district.fiche.type_lieu`, `.rang` quand le bâtiment a un rang ; `22-…` §7.1 B), `{type}` = le mot servi
        /// (`LibellesBatiment.Type`), `{district}`/`{block}`/`{rang}` = les params de `name_i18n`. Mise en capitales par le style.
        /// Sans lieu servi : le type seul. Elle remplace l'état de conversion (« OPÉRATIONNEL »), que la maquette ne montre pas.
        /// Le rôle « Quartier général » n'a aucune source (écart §0.3).</summary>
        public static string SousTitreDeFiche(DistrictInteriorBuildingDto b)
        {
            if (b == null) return string.Empty;
            string type = LibellesBatiment.Type(b.operational_type);
            DistrictBuildingNameParamsDto pr = b.name_i18n != null ? b.name_i18n.@params : null;
            if (pr == null || string.IsNullOrEmpty(pr.district) || string.IsNullOrEmpty(pr.block)) return type;
            var p = new Dictionary<string, string> { { "type", type }, { "district", pr.district }, { "block", pr.block } };
            if (string.IsNullOrEmpty(pr.rang))
                return MafiaCleanCity.I18n.Libelle.Gabarit("district.fiche.type_lieu", "{type} · {district}, îlot {block}", p);
            p["rang"] = pr.rang;
            return MafiaCleanCity.I18n.Libelle.Gabarit("district.fiche.type_lieu.rang",
                                                       "{type} · {district}, îlot {block}, n° {rang}", p);
        }

        /// <summary>Le mot d'une puce de parcelle : le nom servi (« Sille 12 »), sinon le numéro d'îlot (`block_id`), jamais « x,y ». Le prédicat porte sur CHAQUE
        /// param : un objet imbriqué non nul à champs vides imprimerait « {rue} {lot} ».</summary>
        public static string NomDeParcelle(DistrictInteriorBlockDto bloc)
        {
            BlockNameParamsDto pr = bloc.name_i18n != null ? bloc.name_i18n.@params : null;
            if (pr == null || string.IsNullOrEmpty(pr.rue) || string.IsNullOrEmpty(pr.lot))
                return bloc.block_id.ToString(System.Globalization.CultureInfo.InvariantCulture);
            var p = new Dictionary<string, string> { { "rue", pr.rue }, { "lot", pr.lot } };
            return MafiaCleanCity.I18n.Libelle.Gabarit("game.fiction.block.name", "{rue} {lot}", p);
        }

        private static string ResoudreNomBatiment(DistrictInteriorBuildingDto b)
        {
            if (b.name_i18n == null || string.IsNullOrEmpty(b.name_i18n.key))
                return LibellesBatiment.Type(b.operational_type);

            var p = new Dictionary<string, string>();
            DistrictBuildingNameParamsDto pr = b.name_i18n.@params;
            if (pr != null)
            {
                if (!string.IsNullOrEmpty(pr.enseigne)) p["enseigne"] = pr.enseigne;
                if (!string.IsNullOrEmpty(pr.district)) p["district"] = pr.district;
                if (!string.IsNullOrEmpty(pr.block))    p["block"] = pr.block;
                if (!string.IsNullOrEmpty(pr.rang))     p["rang"] = pr.rang;
            }
            return MafiaCleanCity.I18n.I18nCatalog.Traduire(b.name_i18n.key, p);
        }

        /// <summary>Ouvre la fiche sur un bâtiment. Les trois cases gardent la POSITION et le RÔLE
        /// du canon ; leur contenu est la bande RÉELLE, jamais un montant inventé.</summary>
        /// <summary>①-5 (r9 B1) — les mots du libellé d'une ancre : chaque type UNE fois, dans l'ordre des rangs. Une ancre seule
        /// (ou sans liste) : le mot de son bâtiment. Aucun chiffre (R2.2) : deux Labos sous une ancre disent « Labo ».</summary>
        public static List<string> LibellesDeLAncre(IList<string> typesDeLAncre, string typeDuBatiment, int total)
        {
            var mots = new List<string>();
            if (total > 1 && typesDeLAncre != null)
                foreach (string t in typesDeLAncre)
                {
                    string mot = TypeLabel(t);
                    if (!mots.Contains(mot)) mots.Add(mot);
                }
            if (mots.Count == 0) mots.Add(TypeLabel(typeDuBatiment));
            return mots;
        }

        // ①-5 (r9 M6) — le retour de sélection : la fiche ouverte dit de QUEL bâtiment elle parle. Un anneau crème autour du
        // badge du bâtiment, posé à l'ouverture, retiré à la fermeture. Le canon n'a ni marqueur ni sélection : c'est une
        // décision CLIENT, déclarée (crème et non or : l'or est l'argent ; plus large que le badge, pour ne pas le confondre
        // avec son anneau laiton).
        private readonly Dictionary<string, RectTransform> cellulesParBatiment = new Dictionary<string, RectTransform>();
        private const float SelectionMargePx = 10f, SelectionTraitPx = 2f;
        /// <summary>Le bâtiment dont la fiche est ouverte ET dont l'anneau de sélection est posé ; null sinon.</summary>
        public string BatimentSelectionne { get; private set; }

        private void Selectionner(string buildingId)
        {
            Deselectionner();
            if (string.IsNullOrEmpty(buildingId) || !cellulesParBatiment.TryGetValue(buildingId, out RectTransform cell)
                || cell == null) return;
            float d = BadgeDiametrePx + SelectionMargePx;
            GameObject go = NewUI("Selection", cell);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(d, d);
            // Centré sur le badge : son pied est à `BadgeDiametrePx * 0.55`, son centre un rayon plus haut.
            rt.anchoredPosition = new Vector2(0f, BadgeDiametrePx * 0.55f + BadgeDiametrePx * 0.5f);
            Image anneau = go.AddComponent<Image>();
            anneau.sprite = ProceduralUI.Ring(BadgeTextureResPx, BadgeTextureResPx * SelectionTraitPx / d,
                DesignTokens.Current.hudCreme);
            anneau.color = Color.white;
            anneau.raycastTarget = false;
            BatimentSelectionne = buildingId;
        }

        private void Deselectionner()
        {
            if (BatimentSelectionne != null && cellulesParBatiment.TryGetValue(BatimentSelectionne, out RectTransform cell)
                && cell != null)
            {
                Transform sel = cell.Find("Selection");
                if (sel != null) { sel.SetParent(null, false); Destroy(sel.gameObject); }   // détaché : pas deux « Selection » le temps d'une image
            }
            BatimentSelectionne = null;
        }

        public void OuvrirFiche(DistrictInteriorBuildingDto b)
        {
            if (ficheRoot == null || b == null) return;
            FermerAchat();   // revue ⊥ lot 2 B-2 : un bâtiment touché PENDANT l'achat ouvrait la fiche SOUS le panneau (deux feuilles ancrées en bas) — présente et invisible ; une seule surimpression à la fois
            FicheBuildingId = b.building;
            Selectionner(b.building);   // ①-5 — M6
            ficheOperationalType = b.operational_type;
            ficheConditionBand = b.condition_band;
            FicheDealerId = null;
            DerniereCollecte = null;
            ficheNumero++;
            EffacerLeMontant();

            ficheTitre.text = TitreDeFiche(b);
            ficheType.text = SousTitreDeFiche(b);
            if (ficheBoutonAmeliorer != null) ficheBoutonAmeliorer.SetActive(AmeliorableDepuisLaFiche(b.operational_type));

            // ①-1 (2026-09-23, écart ① `e2bd7681` §2 M14-M16 ; mots de l'atelier `22-…` §7.1 A) — les trois cases avaient GLISSÉ d'un
            // cran (REVENU · CHAÎNE · ÉTAT au lieu de À COLLECTER · REVENUS · HEAT LOCAL). Elles reprennent les titres du canon, et
            // chacune la bande SERVIE qui lui répond (R2.2 : jamais un montant, un débit ni un pourcentage) :
            //   1 « À COLLECTER »    = `harvest_band` (Rien / Prêt / Plein) — or-vif quand il y a de quoi ramasser, braise quand
            //                         quelque chose s'est ARRÊTÉ faute de collecte, crème-2 sinon ;
            //   2 « REVENUS »        = `revenue_band` (Au repos / Rapporte) ;
            //   3 « CHALEUR LOCALE » = le bucket du DISTRICT (point 7 du 07/09, ratifié), braise quand il est chaud ou brûlant.
            // `revenue_chain` et `condition_band` quittent la fiche : la carte porte déjà leur signal (néon, pastilles d'état).
            ficheStatLibelles[0].text = MafiaCleanCity.I18n.Libelle.De("district", "fiche", "À COLLECTER");
            ficheStatLibelles[1].text = MafiaCleanCity.I18n.Libelle.De("district", "fiche", "REVENUS");
            ficheStatLibelles[2].text = MafiaCleanCity.I18n.Libelle.De("district", "fiche", "CHALEUR LOCALE");
            ficheStatValeurs[0].text = ValeurACollecter(b.harvest_band);
            ficheStatValeurs[0].color = TeinteACollecter(b.harvest_band);
            bool cuire = CuirePossible(b.operational_type);
            // Le mot se repose à CHAQUE ouverture ; celui de « Cuire » est la clé de l'Accueil (`LaSuite`).
            if (ficheCollecterLibelle != null) ficheCollecterLibelle.text = cuire ? MafiaCleanCity.I18n.Libelle.Gabarit("accueil.suite.cuire", "Cuire") : MafiaCleanCity.I18n.Libelle.De("district", "bloc", "COLLECTER");
            if (ficheAmeliorerLibelle != null) ficheAmeliorerLibelle.text = MafiaCleanCity.I18n.Libelle.De("district", "bloc", "AMÉLIORER");
            PoserAction(ficheBoutonCollecter, cuire || CollecterPossible(b.operational_type, b.harvest_band));   // §G P4 : ni sur « Rien », ni hors d'un point de vente
            PoserAction(ficheBoutonBlanchir, BlanchirPossible(b.operational_type, b.condition_band));   // §G P4 : le geste suit le type, et la façade en service
            ficheStatValeurs[1].text = ValeurRevenus(b.revenue_band);
            ficheStatValeurs[1].color = DesignTokens.Current.hudCreme;
            string chaleur = LastHeat != null ? LastHeat.district_bucket : null;
            ficheStatValeurs[2].text = MafiaCleanCity.Shell.HeatBucketResolver.Label(chaleur);
            // La bande → teinte passe PAR LE RÉSOLVEUR (garde F2 : aucune correspondance bucket→apparence aliasée hors de lui).
            MafiaCleanCity.Shell.HeatBucketResolver.Rank rangChaleur = MafiaCleanCity.Shell.HeatBucketResolver.ResolveRank(chaleur);
            ficheStatValeurs[2].color = rangChaleur == MafiaCleanCity.Shell.HeatBucketResolver.Rank.Hot
                                        || rangChaleur == MafiaCleanCity.Shell.HeatBucketResolver.Rank.Burning
                ? DesignTokens.Current.hudGaugeArcHot : DesignTokens.Current.hudCreme;

            ficheSortie.text = "";
            ficheRoot.gameObject.SetActive(true);
            LancerLaLectureDuDevis(chercher: true);
        }

        /// <summary>Refait TOUTE la mise en page pour la résolution courante, et rouvre la fiche
        /// sur le bâtiment qu'elle portait.
        ///
        /// ⛔⛔ POURQUOI ÇA EXISTE, ET CE QUE ÇA RÉPARE — un défaut de MESURE, pas de rendu.
        /// Le fond est posé à `taille_native / scaleFactor` : c'est ce qui garantit qu'il occupe
        /// exactement ses pixels natifs, propriété certifiée bit-exacte. Mais `scaleFactor` est lu
        /// UNE fois, à la construction. Une capture hors écran qui bascule ensuite le canvas sur
        /// une cible d'une AUTRE taille change le `scaleFactor` sans refaire la mise en page :
        /// le fond garde sa `sizeDelta` d'avant et se retrouve rendu à un facteur parasite.
        ///   Mesuré : un juge visuel ⊥ a relevé l'art à **972 px de large sur 1080**, soit 0,9000
        ///   exactement, et l'a classé MAJEUR (« la ville n'est plus plein cadre »). Le 0,9 n'était
        ///   pas un choix de cadrage : c'est **0,84375 / 0,9375**, le rapport des `scaleFactor`
        ///   entre la cible de capture (1080) et la vue de jeu (1200) où la mise en page avait été
        ///   faite. *Une capture est une mesure DATÉE : la question n'est pas « que déclare le
        ///   commit », c'est « sous quel état a-t-elle été prise ».*
        /// ⇒ Toute capture à une résolution donnée doit REFAIRE la mise en page à cette
        ///   résolution, sinon elle mesure l'écran d'une autre.</summary>
        public void RebatirPourResolutionCourante()
        {
            string batiment = FicheBuildingId;
            DistrictInteriorDto dto = LastFetch;
            if (root != null)
            {
                Destroy(root.gameObject);
                root = null;
                ficheRoot = null;
                OublierLAchat();
                ficheTitre = null; ficheType = null; ficheSortie = null;
                for (int i = 0; i < 3; i++) { ficheStatValeurs[i] = null; ficheStatLibelles[i] = null; }
            }
            FicheBuildingId = null;
            if (dto == null) return;
            Render(dto);
            if (!string.IsNullOrEmpty(batiment) && dto.buildings != null)
                foreach (DistrictInteriorBuildingDto b in dto.buildings)
                    if (b != null && b.building == batiment) { OuvrirFiche(b); break; }
        }

        public void FermerFiche()
        {
            Deselectionner();   // ①-5 — M6
            FicheBuildingId = null;
            ficheOperationalType = null;
            ficheConditionBand = null;
            FicheDealerId = null;
            ficheNumero++;
            EffacerLeMontant();
            if (ficheRoot != null) ficheRoot.gameObject.SetActive(false);
        }

        // G2 (passe UX du 2026-09-24, reco (a)+(b) retenue par l'orchestrateur) — la fiche ne se fermait pas : `FermerFiche` n'avait
        // que des appelants de test, et le canon de ① (`hud-brennar.html`) la dessine en cadre statique, sans ✕ ni mot. Deux gestes,
        // sans chrome neuf : (a) re-toucher le bâtiment dont la fiche est ouverte la referme (un AUTRE bâtiment y bascule, comme
        // avant) ; (b) toucher le SOL la referme — signalé par `DistrictMapNavigation.OnToucheSol`, qui ne voit que les touchers nés
        // hors de tout `Selectable` et relâchés sans glisser.

        /// <summary>G2 (a) — le geste du bâtiment : ouvre sa fiche, ou la referme si c'est déjà la sienne qui est ouverte.</summary>
        public void ToucherBatiment(DistrictInteriorBuildingDto b)
        {
            if (b != null && FicheOuverte && FicheBuildingId == b.building) { FermerFiche(); return; }
            OuvrirFiche(b);
        }

        /// <summary>G2 (b) — un tap sur la carte referme la fiche, SI le point est bien le sol (voir `EstLeSol`).</summary>
        private void QuandLeSolEstTouche(Vector2 screenPos)
        {
            if (FicheOuverte && EstLeSol(screenPos)) FermerFiche();
            if (AchatOuvert && EstLeSol(screenPos)) FermerAchat();   // lot 2 : le toucher du sol referme aussi le panneau d'achat
        }

        /// <summary>Le sol, c'est ce que le PREMIER objet sous le doigt dit : rien (le fond et le décor sont inertes, pp-F6) ou un
        /// objet de CET écran hors de la fiche. ⛔ Un panneau posé au-dessus garde le toucher : la fiche elle-même (son fond n'est
        /// pas un `Selectable`, donc le pan s'y arme et le tap est signalé), le chrome du shell (`TopBarSlot` est raycastable) et
        /// une surimpression montée par-dessus le district (hors de `root`).</summary>
        private bool EstLeSol(Vector2 screenPos)
        {
            if (root == null || UnityEngine.EventSystems.EventSystem.current == null) return false;
            var ped = new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current) { position = screenPos };
            var touches = new List<UnityEngine.EventSystems.RaycastResult>();
            UnityEngine.EventSystems.EventSystem.current.RaycastAll(ped, touches);
            if (touches.Count == 0) return true;
            Transform premier = touches[0].gameObject.transform;
            return premier.IsChildOf(root) && (ficheRoot == null || !premier.IsChildOf(ficheRoot))
                   && (achatRoot == null || !premier.IsChildOf(achatRoot));   // lot 2 : un toucher sur le panneau d'achat n'est pas un toucher du sol
        }

        /// <summary>⚠️ CE QUE CHAQUE ACTION FAIT VRAIMENT, MESURÉ AVANT D'ÊTRE CÂBLÉ.
        ///   · COLLECTER  — `POST /v1/operational/dealer/:id/collect` existe et la projection
        ///     `/dealers` sert `dealer_spot_id` : la fiche joint donc le bâtiment touché au dealer,
        ///     découvre la planque possédée, puis poste les deux poignées réelles.
        ///   · BLANCHIR   — `POST /v1/operational/laundering/inject` existe et est joueur.
        ///     ⛔⛔ ÉNONCÉ PÉRIMÉ, RETIRÉ LE 2026-09-07 — et il ne trompait pas un lecteur, il
        /// DÉSARMAIT UN GESTE. Ce bloc affirmait, au présent et sans réserve, que la table des
        /// planques n'avait aucun écrivain de production. Re-mesuré statiquement dans le back :
        /// `onboarding-grant.service.ts:411` appelle `createSafehouse` DANS la transaction du don
        /// de bienvenue — donc tout joueur neuf en a une. Le lot planque a refermé ce maillon, et
        /// TROIS fichiers du client affirmaient encore l'inverse, chacun en éteignant son action.
        /// ★ C'est la forme la plus coûteuse de l'énoncé daté : il ne se contente pas de mentir,
        ///   il retire une action au joueur, et il a l'air rigoureux — daté, chiffré, sourcé.
        ///     Cet écran découvre désormais la planque par les projections joueur et poste le petit
        ///     lot depuis un commerce de façade ; aucun id de démo n'est codé en dur.
        ///   · AMÉLIORER  — l'upgrade de palier vit sur `BuildingCardController`, un autre écran.
        /// ⇒ Tant qu'une action n'a pas son chemin PROUVÉ de bout en bout, elle DIT son état au lieu
        /// de faire semblant. Un bouton qui ne fait rien est pire qu'un bouton absent — il promet
        /// une action ; un bouton qui NOMME ce qui lui manque est honnête et se referme tout seul
        /// le jour où le maillon arrive.</summary>
        private void ActionFiche(string laquelle)
        {
            if (ficheSortie == null) return;
            switch (laquelle)
            {
                case "COLLECTER":
                    // La même case, sur un bâtiment qui cuisine : « Cuire ». L'écouteur posé à la construction n'est PAS re-posé à chaque ouverture : il relit le
                    // type de la fiche au toucher, donc rien ne peut se cumuler (la fiche survit à `ClearContent`, construite une seule fois).
                    if (CuirePossible(ficheOperationalType))
                    {
                        DemanderFicheOperationnelle(MafiaCleanCity.I18n.Libelle.Gabarit("district.fiche.cuisson_indisponible_fiche", "La cuisson ne s\u2019ouvre pas ici."));
                        break;
                    }
                    if (ficheOperationalType != "dealer_spot_front")
                    {
                        ficheSortie.text = MafiaCleanCity.I18n.Libelle.Gabarit("district.fiche.collecte_choisissez_un_point_de_vente", "Pour ramasser, choisissez d\u2019abord un point de vente.");
                        break;
                    }
                    if (string.IsNullOrEmpty(sessionBearer) || string.IsNullOrEmpty(FicheBuildingId))
                    {
                        ficheSortie.text = MafiaCleanCity.I18n.Libelle.Gabarit("district.fiche.collecte_indisponible_session_absente", "Collecte impossible\u00a0: la connexion au jeu est perdue.");
                        break;
                    }
                    if (!collecteEnCours)
                        StartCoroutine(CollecterDepuisFiche());
                    break;
                case "BLANCHIR":
                    if (ficheOperationalType != "front_shop")
                    {
                        ficheSortie.text = MafiaCleanCity.I18n.Libelle.Gabarit("district.fiche.blanchiment_choisissez_un_commerce_de_facade", "Pour blanchir, choisissez d\u2019abord un commerce de fa\u00e7ade.");
                        break;
                    }
                    if (string.IsNullOrEmpty(sessionBearer) || string.IsNullOrEmpty(FicheBuildingId))
                    {
                        ficheSortie.text = MafiaCleanCity.I18n.Libelle.Gabarit("district.fiche.blanchiment_indisponible_session_absente", "Blanchiment impossible\u00a0: la connexion au jeu est perdue.");
                        break;
                    }
                    if (!blanchimentEnCours)
                        StartCoroutine(BlanchirDepuisFiche());
                    break;
                case "AMÉLIORER":
                    if (!AmeliorableDepuisLaFiche(ficheOperationalType)) break;
                    DemanderFicheOperationnelle(MafiaCleanCity.I18n.Libelle.De("district", "bloc", "Amélioration indisponible : la fiche du bâtiment ne s'ouvre pas ici."));
                    break;
            }
        }

        /// <summary>B1 — le toucher de la tête de la fiche : ouvre ② pour le bâtiment AFFICHÉ, quel que soit son type
        /// (le labo du kit y trouve sa cuisson). Sans fiche ouverte, rien ne part.</summary>
        public void OuvrirFicheOperationnelle()
        {
            if (!FicheOuverte) return;
            DemanderFicheOperationnelle(MafiaCleanCity.I18n.Libelle.De("district", "bloc", "La fiche du bâtiment ne s'ouvre pas ici."));
        }

        /// <summary>Le geste commun à la tête et à AMÉLIORER : l'ouvreur de test d'abord, sinon celui du shell ; le bâtiment
        /// transmis est celui de la fiche, jamais un autre.</summary>
        private void DemanderFicheOperationnelle(string siAucunOuvreur)
        {
            if (string.IsNullOrEmpty(FicheBuildingId)) return;
            var ouvreur = OuvreurPourTest ?? MafiaCleanCity.Shell.OuvreurDeFicheOperationnelleLocator.Find();
            if (ouvreur == null)
            {
                if (ficheSortie != null) ficheSortie.text = siAucunOuvreur;
                return;
            }
            DerniereFicheOperationnelleDemandee = FicheBuildingId;
            // Juge visuel 23/12, B1 : la fiche ① laissait une bande au titre tranché sous la feuille ②. Elle se ferme quand ② s'ouvre
            // (fermer ② remonte la racine du district, qui ne la rouvre pas) ; un refus d'ouvrir la laisse.
            if (ouvreur.OuvrirFicheOperationnelle(FicheBuildingId)) FermerFiche();
        }

        // ══════════════════════════════════════════════════════════════════════════════════════
        // LOT 2 « ACHETER LE LOCAL DE SON CHOIX » (page-codeur `2026-11-13-achat-local-choix` B1-B5) — le geste d'achat d'un bâtiment, sur ① déjà monté.
        //   · UN point d'entrée, dans la TÊTE de l'écran (sous le titre du district, souligné comme la tête de la fiche) : il n'existe QUE si le back sert
        //     `purchase_options` (forme G) — clé absente ⇒ l'arbre d'avant, octet pour octet, que les suites de cet écran mesurent ;
        //   · un panneau en SURIMPRESSION (patron `ficheRoot` : dernier frère de la racine, construit à l'ouverture et détruit à la fermeture — la racine
        //     garde ses nœuds nommés tant qu'il est fermé) : le TYPE (nom `building.type.*`) + sa BANDE de prix, puis les parcelles libres par leur nom servi, sinon leur numéro d'îlot ;
        //   · ⛔ AUCUNE cellule de parcelle sur le diorama (TD-1229) : la géométrie que 38 suites mesurent n'est pas touchée ;
        //   · l'achat passe par le CONTRAT `IAcheteurDeLocal` (le shell lance `BuildingCardClient`, que `CityMap` ne voit pas) ;
        //   · le coût est DIT avant l'appui (argent propre + la décision de structure du jour), sans montant (R2.2).
        // ══════════════════════════════════════════════════════════════════════════════════════
        private const float AchatEntreeLargeurCss = 170f, AchatEntreeHauteurCss = 39.81f;   // hauteur de `.btn` au canon (celle des boutons de la fiche)
        private const float AchatEntreeRayonCss = 9f, AchatEntreeTexteCss = 11.5f, AchatEntreeMargeCss = 16f, AchatEntreeBordAlpha = 0.165f;   // `.btn.ligne`
        private const float AchatMargeCss = 14f, AchatEspaceCss = 8f, AchatLigneCss = 30f, AchatBoutonCss = 40f;
        private const float AchatPuceLargeurCss = 62f, AchatPuceHauteurCss = 28f, AchatPuceEspaceCss = 6f;
        private const float AchatTailleTitreCss = 14f, AchatTailleCorpsCss = 12f, AchatTaillePetiteCss = 10f;
        private const int AchatColonnes = 5;
        private const float AchatPuceEncocheCss = 6f;

        private DistrictInteriorDto dernierRendu;
        private RectTransform achatRoot;
        private GameObject achatEntree;
        private TextMeshProUGUI achatSortie;
        private Button achatCta;
        // La fenêtre défilante des CHOIX (types, parcelles) : titre au-dessus, coût et action dessous, toujours à l'écran.
        private LayoutElement choixLe;
        private RectTransform choixContenu;
        private string achatType;
        private int achatBloc = -1;
        private bool achatEnCours;
        private readonly HashSet<int> blocsAchetes = new HashSet<int>();

        /// <summary>Couture de test : un acheteur posé ici passe AVANT celui du shell (aucun shell étranger ne répond à sa place, aucun réseau).</summary>
        public MafiaCleanCity.Shell.IAcheteurDeLocal AcheteurPourTest;
        /// <summary>Couture de test : la relecture de l'intérieur après un achat réussi (sans elle : `projections.Interior`, avec le jeton de la session).</summary>
        public System.Func<int, DistrictInteriorDto> RelecturePourTest;

        public bool AchatEntreeOfferte => achatEntree != null;
        public bool AchatOuvert => achatRoot != null && achatRoot.gameObject.activeSelf;
        public string AchatTypeChoisi => achatType;
        public int AchatBlocChoisi => achatBloc;
        public int AchatTentatives { get; private set; }
        public MafiaCleanCity.Shell.ResultatDAchat DernierAchat { get; private set; }
        /// <summary>La phrase que le panneau dit du dernier achat (succès ou refus), vide avant.</summary>
        public string AchatPhrase => achatSortie != null ? achatSortie.text : string.Empty;
        /// <summary>Le bouton d'achat est-il actionnable ? (non quand le jeton de structure est épuisé — `AchatDuLocal.JetonDisponible` — ou sans parcelle choisie.)</summary>
        public bool AchatActionnable => achatCta != null && achatCta.interactable;

        private static GameObject NewUIRendu(string name, Transform parent)
        {
            // un Graphic naît AVEC son CanvasRenderer : `AddComponent` à l'exécution ne l'honore pas toujours, et sans lui rien ne dessine, console muette
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer));
            go.transform.SetParent(parent, false);
            return go;
        }

        private TextMeshProUGUI NouveauTexteDAchat(string nom, Transform parent, string valeur, float tailleCss, TextAlignmentOptions alignement, Color couleur)
        {
            TextMeshProUGUI t = NewUIRendu(nom, parent).AddComponent<TextMeshProUGUI>();
            t.font = DesignTokens.Current.primaryFont;
            t.text = valeur;
            t.fontSize = FDi(tailleCss);
            t.alignment = alignement;
            t.color = couleur;
            t.raycastTarget = false;
            return t;
        }

        /// <summary>Un bouton du panneau : une zone qui peint (`fond`) et son texte ; créé par le guichet unique `Retour.NouveauBouton` (UN seul site pour
        /// l'entrée, les lignes, les puces et l'action — le retour d'appui est celui du client). `etat` (lignes et puces) : le fond ET le bord posés ENSEMBLE par
        /// `Filets.Etat`, des aplats OPAQUES — jamais un voile crème à faible alpha (composé en LINÉAIRE, α 0,24 rendait (124,118,106) : 2,86:1 sous l'or).</summary>
        private Button NouveauBoutonDAchat(Transform parent, string nom, string valeur, float tailleCss, TextAlignmentOptions alignement, Color encre, Color fond,
                                           UnityEngine.Events.UnityAction action, EtatDeBloc etat = null)
        {
            GameObject go = NewUIRendu(nom, parent);
            Image zone = go.AddComponent<Image>();
            zone.color = fond;
            zone.raycastTarget = true;
            if (etat != null) Filets.Etat((RectTransform)go.transform, zone, etat);
            TextMeshProUGUI t = NouveauTexteDAchat("Texte", go.transform, valeur, tailleCss, alignement, encre);
            Stretch((RectTransform)t.transform, new Vector2(FD(8f), 0f), new Vector2(-FD(8f), 0f));
            Button b = Retour.NouveauBouton(go, zone);
            b.targetGraphic = zone;
            b.onClick.AddListener(action);
            return b;
        }

        /// <summary>L'ÉTAT d'une ligne ou d'une puce — REUSE des recettes mesurées de la carte de choix de ㉛ (`.pl-choix`, cadre 68, `Etats.Loi`) : au repos le neutre
        /// (fond `#1e242b`, bord `#303a44`), CHOISI le teint or (fond `#2e2114`, bord `#8a6a22`). Encre : or sur le fond choisi (9,9:1), crème sur le neutre (≥ 12:1).</summary>
        private static EtatDeBloc EtatDAchat(bool choisi) => choisi ? DecorsDeScene.Etats.Loi.Risque : DecorsDeScene.Etats.Loi.Neutre;

        /// <summary>L'ENTRÉE : sous le titre du district (enfant du titre — la racine garde ses cinq nœuds nommés). Un seul `Button`, un seul `onClick`.</summary>
        private void ConstruireEntreeAchat(Transform titre)
        {
            // juge ① r13 B4 : la forme de `.btn.ligne` au canon (capitales, centré, rayon 9, filet, sans souligné), sur un fond OPAQUE — posé sur la
            // 3D, le voile `#ffffff0a` du canon ne portait pas le mot (juge r12 : 2,00:1). Le sprite arrondi EST le fond : aucun angle droit dessous.
            Color fond = DesignTokens.Current.ficheGlassTop;
            fond.a = 1f;
            Button b = NouveauBoutonDAchat(titre, "Entree_AcheterUnLocal", AchatDuLocal.MotBouton, AchatEntreeTexteCss,
                                           TextAlignmentOptions.Center, DesignTokens.Current.hudCreme, fond, BasculerAchat);
            achatEntree = b.gameObject;
            Image zone = achatEntree.GetComponent<Image>();
            zone.sprite = MafiaCleanCity.Shell.ProceduralUI.RoundedRectMask(FDi(AchatEntreeRayonCss));
            zone.type = Image.Type.Sliced;
            bool atteignable;
            Color bord = MafiaCleanCity.Shell.ProceduralUI.CouleurPourMelangeLineaire(Color.white, fond, AchatEntreeBordAlpha, out atteignable);
            Image filet = NewUIRendu("Filet", achatEntree.transform).AddComponent<Image>();
            filet.sprite = MafiaCleanCity.Shell.ProceduralUI.RoundedRectOutline(FDi(AchatEntreeRayonCss), FD(1f), bord);
            filet.type = Image.Type.Sliced;
            filet.raycastTarget = false;
            Stretch((RectTransform)filet.transform, Vector2.zero, Vector2.zero);

            TextMeshProUGUI mot = achatEntree.GetComponentInChildren<TextMeshProUGUI>();
            mot.fontStyle = FontStyles.UpperCase | FontStyles.Bold;
            mot.characterSpacing = 12f;                                  // `.12em`
            mot.enableWordWrapping = false;
            RectTransform rt = (RectTransform)achatEntree.transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.zero;
            rt.pivot = new Vector2(0f, 1f);
            // la largeur suit le mot (autre langue) sans jamais passer sous celle du canon
            float largeur = Mathf.Max(FD(AchatEntreeLargeurCss), mot.GetPreferredValues(mot.text).x + 2f * FD(AchatEntreeMargeCss));
            rt.sizeDelta = new Vector2(largeur, FD(AchatEntreeHauteurCss));
            rt.anchoredPosition = Vector2.zero;
        }

        /// <summary>Les `possedes` du panneau : ① ne charge pas `me/buildings` ⇒ vide, et l'union dégénère sur `interieur.buildings[]` (le prédicat du back pour
        /// ce district) ; seuls les blocs que CE panneau vient d'acheter s'y ajoutent, tant que la relecture n'a pas eu lieu.</summary>
        private List<MafiaCleanCity.Shell.BatimentPossedeDto> PossedesDuPanneau()
        {
            var l = new List<MafiaCleanCity.Shell.BatimentPossedeDto>();
            foreach (int b in blocsAchetes) l.Add(new MafiaCleanCity.Shell.BatimentPossedeDto { block_id = b });
            return l;
        }

        /// <summary>L'état de donnée du panneau pour le dernier rendu (voir `AchatDuLocal.Etat`).</summary>
        public AchatDuLocal.Etat EtatDeLAchat => AchatDuLocal.EtatDuPanneau(dernierRendu, PossedesDuPanneau());

        /// <summary>Le geste de l'entrée : ouvre le panneau, ou le referme s'il est ouvert.</summary>
        public void BasculerAchat()
        {
            if (AchatOuvert) FermerAchat(); else OuvrirAchat();
        }

        public void OuvrirAchat()
        {
            if (root == null || dernierRendu == null) return;
            AchatDuLocal.Etat etat = EtatDeLAchat;
            if (etat == AchatDuLocal.Etat.Absent) return;   // `purchase_options` non servie : le geste n'est pas offert
            if (ficheRoot != null && ficheRoot.gameObject.activeSelf) FermerFiche();   // revue ⊥ lot 2 B-2 : l'entrée vit dans la tête, donc cliquable fiche ouverte ; le panneau, dernier frère, la recouvrirait
            achatType = null; achatBloc = -1;
            if (etat == AchatDuLocal.Etat.Choix)
            {
                achatType = AchatDuLocal.Options(dernierRendu)[0].building_type;       // l'ordre servi
                achatBloc = AchatDuLocal.BlocsLibres(dernierRendu, PossedesDuPanneau())[0];
            }
            ConstruireAchat(etat);
        }

        public void FermerAchat()
        {
            if (achatRoot != null) { achatRoot.SetParent(null, false); Destroy(achatRoot.gameObject); }   // détaché : pas deux panneaux le temps d'une image
            achatRoot = null; achatSortie = null; achatCta = null;
            MontrerLEntreeDAchat(true);
            choixLe = null; choixContenu = null;
        }

        /// <summary>Un rendu neuf (`ClearContent`) détruit le panneau et l'entrée avec la racine : on oublie leurs références (l'achat en vol, lui, se finit).</summary>
        private void OublierLAchat()
        {
            achatRoot = null; achatSortie = null; achatCta = null; achatEntree = null;
            choixLe = null; choixContenu = null;
        }

        /// <summary>La feuille garde la hauteur de son contenu tant qu'il tient ; sinon elle s'arrête à 12 CSS sous le bandeau, et c'est la fenêtre `Choix`
        /// qui cède (elle défile). Sans effet hors de l'état `Choix`. Publique pour les gardes.</summary>
        public void BornerLAchat()
        {
            if (achatRoot == null || choixLe == null || choixContenu == null || root == null) return;
            float plafond = root.rect.height - MafiaCleanCity.Shell.ShellChrome.TopInsetPx;
            if (titreDistrictGroupe != null)   // juge r2 : le haut du panneau coupait le nom du quartier à mi-hauteur
            {
                var coins = new Vector3[4];
                ((RectTransform)titreDistrictGroupe.transform).GetWorldCorners(coins);
                plafond = Mathf.Min(plafond, root.InverseTransformPoint(coins[0]).y - root.rect.yMin);
            }
            float libre = plafond - MafiaCleanCity.Shell.ShellChrome.BottomInsetPx - 2f * FD(12f);
            float reste = LayoutUtility.GetPreferredHeight(achatRoot) - choixLe.preferredHeight;
            float voulue = Mathf.Clamp(libre - reste, 0f, LayoutUtility.GetPreferredHeight(choixContenu));
            if (Mathf.Abs(voulue - choixLe.preferredHeight) > 0.5f) choixLe.preferredHeight = voulue;
        }

        // Relu à chaque image tant que le panneau est ouvert : une phrase de refus peut faire trois lignes, et un appel semé à chaque écriture en oublierait un.
        // Elle lit la mise en page de l'image d'avant : une phrase qui s'allonge peut dépasser UNE image. Aucune allocation ici.
        private void LateUpdate()
        {
            if (AchatOuvert) BornerLAchat();
        }

        public void ChoisirLeType(string typeVise)
        {
            if (!AchatOuvert || string.IsNullOrEmpty(typeVise)) return;
            achatType = typeVise;
            ConstruireAchat(AchatDuLocal.Etat.Choix);
        }

        public void ChoisirLaParcelle(int blockId)
        {
            if (!AchatOuvert) return;
            achatBloc = blockId;
            ConstruireAchat(AchatDuLocal.Etat.Choix);
        }

        /// <summary>Juge visuel 23/12, B4 : l'entrée « Acheter un local » dépassait en pleine lumière au-dessus de son propre panneau. Elle s'efface tant qu'il est ouvert
        /// (sans quitter la mise en page de la tête).</summary>
        private void MontrerLEntreeDAchat(bool montree)
        {
            if (achatEntree == null) return;
            CanvasGroup g = achatEntree.GetComponent<CanvasGroup>();
            if (g == null) g = achatEntree.AddComponent<CanvasGroup>();
            g.alpha = montree ? 1f : 0f;
            g.blocksRaycasts = montree;
        }

        private void ConstruireAchat(AchatDuLocal.Etat etat)
        {
            MontrerLEntreeDAchat(false);
            // La position de la liste SURVIT à la reconstruction (toucher la 30ᵉ parcelle ne renvoie pas en haut) : lue avant de détruire.
            float positionGardee = choixContenu != null ? choixContenu.anchoredPosition.y : 0f;
            choixLe = null; choixContenu = null;
            if (achatRoot != null) { achatRoot.SetParent(null, false); Destroy(achatRoot.gameObject); }
            GameObject go = NewUIRendu("AchatDuLocal", root);
            achatRoot = (RectTransform)go.transform;
            // comme `ficheRoot` : une feuille ANCRÉE EN BAS qui recouvre la ville, au-dessus du décor et sous le dock ; sa hauteur est celle de son contenu
            achatRoot.anchorMin = new Vector2(0f, 0f);
            achatRoot.anchorMax = new Vector2(1f, 0f);
            achatRoot.pivot = new Vector2(0.5f, 0f);
            achatRoot.offsetMin = new Vector2(FD(12f), MafiaCleanCity.Shell.ShellChrome.BottomInsetPx + FD(12f));
            achatRoot.offsetMax = new Vector2(-FD(12f), 0f);
            Image plaque = go.AddComponent<Image>();
            // OPAQUE : la teinte de la plaque de la fiche (`ficheGlassBottom`, rgba(8,13,23,.965)) mais α = 1. En LINÉAIRE, α 0,965 laisse passer 3,5 % de ce qui est dessous : un
            // libellé de la ville (238) y reste lu à (50,52,56) sur (8,13,23) — le fantôme mesuré par le juge (52,52,55). La fiche, elle, garde son verre fumé (ajusté à .995,
            // résidu ≈ 11/255) : ici le panneau recouvre un décor de libellés, et la seule valeur qui ne laisse RIEN est 1.
            Color plaqueOpaque = DesignTokens.Current.ficheGlassBottom;
            plaqueOpaque.a = 1f;
            plaque.color = plaqueOpaque;
            plaque.raycastTarget = true;   // un toucher sur le panneau n'est pas un toucher du sol
            VerticalLayoutGroup pile = go.AddComponent<VerticalLayoutGroup>();
            int marge = FDi(AchatMargeCss);
            pile.padding = new RectOffset(marge, marge, marge, marge);
            pile.spacing = FD(AchatEspaceCss);
            pile.childControlWidth = true; pile.childControlHeight = true;
            pile.childForceExpandWidth = true; pile.childForceExpandHeight = false;
            go.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            TextMeshProUGUI titre = NouveauTexteDAchat("Titre", go.transform, AchatDuLocal.MotBouton, AchatTailleTitreCss,
                                                       TextAlignmentOptions.Left, DesignTokens.Current.hudMoneyGold);
            titre.font = DesignTokens.Current.hudSerifFont;
            if (etat != AchatDuLocal.Etat.Choix)
            {
                // les deux états VIDES (table 63) : dits, jamais un panneau muet
                string vide = etat == AchatDuLocal.Etat.RienNOuvre ? AchatDuLocal.MotRienNOuvre : AchatDuLocal.MotSansParcelle;
                NouveauTexteDAchat("Vide", go.transform, vide, AchatTailleCorpsCss, TextAlignmentOptions.Left, DesignTokens.Current.hudCreme);
                achatRoot.SetAsLastSibling();
                return;
            }

            // ── la fenêtre des CHOIX : elle prend ce que le titre, le coût et l'action laissent (`BornerLAchat`) et défile ──
            GameObject choix = NewUIRendu("Choix", go.transform);
            choixLe = choix.AddComponent<LayoutElement>();
            choixLe.minHeight = 0f; choixLe.preferredHeight = 0f; choixLe.flexibleHeight = 0f;
            choix.AddComponent<RectMask2D>();
            GameObject liste = NewUI("ChoixContenu", choix.transform);
            choixContenu = (RectTransform)liste.transform;
            choixContenu.anchorMin = new Vector2(0f, 1f);
            choixContenu.anchorMax = new Vector2(1f, 1f);
            choixContenu.pivot = new Vector2(0.5f, 1f);
            choixContenu.offsetMin = Vector2.zero;
            choixContenu.offsetMax = Vector2.zero;
            VerticalLayoutGroup colonne = liste.AddComponent<VerticalLayoutGroup>();
            colonne.spacing = FD(AchatEspaceCss);
            colonne.childControlWidth = true; colonne.childControlHeight = true;
            colonne.childForceExpandWidth = true; colonne.childForceExpandHeight = false;
            liste.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            MafiaCleanCity.Shell.ListeDefilante.Equiper((RectTransform)choix.transform, choixContenu, plaqueOpaque);

            // ── le TYPE, et sa BANDE de prix : seulement ce que `purchase_options` sert ──
            foreach (PurchaseOptionDto o in AchatDuLocal.Options(dernierRendu))
            {
                bool choisi = o.building_type == achatType;
                string ligne = LibellesBatiment.Type(o.building_type) + " \u00b7 " + AchatDuLocal.MotDuPrix(o);
                string typeVise = o.building_type;
                Button b = NouveauBoutonDAchat(liste.transform, "Type_" + typeVise, ligne, AchatTailleCorpsCss, TextAlignmentOptions.MidlineLeft,
                                               choisi ? DesignTokens.Current.hudMoneyGold : DesignTokens.Current.hudCreme, Color.white,
                                               () => ChoisirLeType(typeVise), EtatDAchat(choisi));
                b.GetComponentInChildren<TextMeshProUGUI>().font = DesignTokens.Current.hudSerifFont;   // le titre d'une carte de choix est en serif (㉛)
                AjouterHauteur(b.gameObject, FD(AchatLigneCss));
            }

            // ── les parcelles LIBRES, par leur NOM servi, sinon leur numéro d'ÎLOT (O13) : celui que portera le local acheté (« … , îlot {n} ») ; `x,y` désignait une grille que rien ne montre ──
            NouveauTexteDAchat("LibelleParcelles", liste.transform, MafiaCleanCity.I18n.Libelle.Gabarit("immobilier.parcelle.titre", "Terrains vagues, par numéro d’îlot"),
                               AchatTaillePetiteCss, TextAlignmentOptions.Left, DesignTokens.Current.hudCremeSecondary);
            GameObject grille = NewUI("Parcelles", liste.transform);
            GridLayoutGroup g = grille.AddComponent<GridLayoutGroup>();
            g.cellSize = new Vector2(FD(AchatPuceLargeurCss), FD(AchatPuceHauteurCss));
            g.spacing = new Vector2(FD(AchatPuceEspaceCss), FD(AchatPuceEspaceCss));
            g.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            g.constraintCount = AchatColonnes;
            foreach (int blockId in AchatDuLocal.BlocsLibres(dernierRendu, PossedesDuPanneau()))
            {
                DistrictInteriorBlockDto bloc = AchatDuLocal.Bloc(dernierRendu, blockId);
                bool choisie = blockId == achatBloc;
                int vise = blockId;
                Button puce = NouveauBoutonDAchat(grille.transform, "Parcelle_" + blockId, NomDeParcelle(bloc), AchatTailleCorpsCss, TextAlignmentOptions.Center,
                                    choisie ? DesignTokens.Current.hudMoneyGold : DesignTokens.Current.hudCreme, Color.white,
                                    () => ChoisirLaParcelle(vise), EtatDAchat(choisie));
                // Encoche propre à la puce (6 et non 8) : à 62 de large il faut 46,56 px CSS pour la plus longue étiquette (« Firth 63 »).
                Stretch((RectTransform)puce.GetComponentInChildren<TextMeshProUGUI>().transform,
                        new Vector2(FD(AchatPuceEncocheCss), 0f), new Vector2(-FD(AchatPuceEncocheCss), 0f));
            }

            // ── l'AVERTISSEMENT (rendez-vous Ash §4.5) : un labo spécialisé hors du Verre ne vendra jamais son Ash. Hors de la liste défilante, dit avant l'appui ;
            // l'achat reste permis. `profile` non servi ⇒ rien n'est affirmé.
            if (achatType == "specialized_lab" && !string.IsNullOrEmpty(dernierRendu.profile) && dernierRendu.profile != "glass")
            {
                TextMeshProUGUI horsVerre = NouveauTexteDAchat("LaboAshHorsVerre", go.transform,
                    MafiaCleanCity.I18n.Libelle.Gabarit("immobilier.phrase.labo_ash_hors_verre", "L\u2019Ash cuit ici ne se vend pas ici\u00a0: le client ne vient que dans les quartiers du Verre."),
                    AchatTaillePetiteCss, TextAlignmentOptions.TopLeft, DesignTokens.Current.hudCreme);
                horsVerre.textWrappingMode = TextWrappingModes.Normal;
            }

            // ── le COÛT, dit AVANT l'appui (argent propre + la décision de structure du jour ; aucun montant) ──
            TextMeshProUGUI cout = NouveauTexteDAchat("Cout", go.transform, AchatDuLocal.MotCout, AchatTaillePetiteCss,
                                                      TextAlignmentOptions.TopLeft, DesignTokens.Current.hudCremeSecondary);
            cout.textWrappingMode = TextWrappingModes.Normal;

            // ── l'ACTION : le seul bouton d'or du panneau ; estompé tant que le jeton de structure est épuisé (le back arbitre sinon, par son refus) ──
            achatCta = NouveauBoutonDAchat(go.transform, "Btn_AcheterLeLocal", AchatDuLocal.MotBouton, AchatTailleCorpsCss,
                                           TextAlignmentOptions.Center, DesignTokens.Current.ficheCtaOrEncre, DesignTokens.Current.ficheCtaOrBas, AcheterLeLocalChoisi);
            achatCta.GetComponentInChildren<TextMeshProUGUI>().fontStyle = FontStyles.Bold;
            AjouterHauteur(achatCta.gameObject, FD(AchatBoutonCss));
            PoserAction(achatCta.gameObject, AchatDuLocal.JetonDisponible && achatBloc >= 0 && !achatEnCours);

            achatSortie = NouveauTexteDAchat("Sortie", go.transform, string.Empty, AchatTaillePetiteCss, TextAlignmentOptions.TopLeft, DesignTokens.Current.hudCremeSecondary);
            achatSortie.textWrappingMode = TextWrappingModes.Normal;
            achatRoot.SetAsLastSibling();

            // Deux mises en page forcées : la première fait exister les hauteurs préférées, la seconde rend la feuille juste dès la première image.
            LayoutRebuilder.ForceRebuildLayoutImmediate(achatRoot);
            BornerLAchat();
            LayoutRebuilder.ForceRebuildLayoutImmediate(achatRoot);
            float course = Mathf.Max(0f, choixContenu.rect.height - ((RectTransform)choix.transform).rect.height);
            choixContenu.anchoredPosition = new Vector2(0f, Mathf.Clamp(positionGardee, 0f, course));
        }

        /// <summary>L'achat : le type et la parcelle CHOISIS, par le contrat du shell (ou la couture de test). Un achat à la fois ; sans acheteur, la phrase d'échec.</summary>
        public void AcheterLeLocalChoisi()
        {
            if (achatEnCours || achatBloc < 0 || string.IsNullOrEmpty(achatType) || !AchatDuLocal.JetonDisponible) return;
            var acheteur = AcheteurPourTest ?? MafiaCleanCity.Shell.AcheteurDeLocalLocator.Find();
            if (acheteur == null)
            {
                if (achatSortie != null) achatSortie.text = AchatDuLocal.MotEchec;
                return;
            }
            achatEnCours = true;
            AchatTentatives++;
            int bloc = achatBloc;
            acheteur.AcheterLocal(bloc, achatType, resultat => QuandLAchatRepond(bloc, resultat));
        }

        private void QuandLAchatRepond(int bloc, MafiaCleanCity.Shell.ResultatDAchat resultat)
        {
            achatEnCours = false;
            if (this == null) return;
            DernierAchat = resultat;
            if (resultat != null && resultat.Reussi)
            {
                // la décision de structure du jour est prise : le client sait qu'il en a PRIS une, pas s'il en reste (TD-1080 — jamais un cap fabriqué)
                MafiaCleanCity.Shell.JetonDeStructure.DepenseLocalement();
                blocsAchetes.Add(bloc);
                achatBloc = -1;
                if (AchatOuvert) ConstruireAchat(AchatDuLocal.Etat.Choix);   // revue ⊥ lot 2 M-3 : la puce du bloc acheté disparaît (BlocsLibres le soustrait) ; CTA estompé car achatBloc = −1
                string succes = MafiaCleanCity.Shell.Argent.AvecLeReste(AchatDuLocal.MotSucces, resultat.SoldeApresCents);
                if (achatSortie != null) achatSortie.text = succes;
                if (achatCta != null) PoserAction(achatCta.gameObject, false);
                StartCoroutine(RelireEtOuvrir(resultat.BuildingId, succes));
            }
            else
            {
                // la phrase SERVIE du refus (plafond de structure, fonds) ; sinon la nôtre — jamais le message de développeur
                if (achatSortie != null) achatSortie.text = AchatDuLocal.PhraseDeRefus(resultat);
                if (achatCta != null) PoserAction(achatCta.gameObject, AchatDuLocal.JetonDisponible);
            }
        }

        /// <summary>Le contrat ne rend que l'id du bâtiment acheté : l'intérieur est RELU (la route existante), rendu de nouveau, puis la fiche s'ouvre sur lui.
        /// Relecture impossible ou bâtiment absent ⇒ le panneau reste, avec sa phrase de succès : jamais une fiche bâtie sur des bandes inventées.</summary>
        private IEnumerator RelireEtOuvrir(string buildingId, string succes)
        {
            int quartier = dernierRendu != null ? dernierRendu.district_id : 0;
            DistrictInteriorDto frais = null;
            if (RelecturePourTest != null) frais = RelecturePourTest(quartier);
            else if (!string.IsNullOrEmpty(sessionBearer) && quartier > 0 && projections != null)
                yield return projections.Interior(quartier, sessionBearer, d => frais = d, _ => { });
            if (this == null || frais == null || string.IsNullOrEmpty(buildingId) || frais.buildings == null) yield break;
            DistrictInteriorBuildingDto achete = null;
            foreach (DistrictInteriorBuildingDto b in frais.buildings) if (b != null && b.building == buildingId) { achete = b; break; }
            if (achete == null) yield break;
            LastFetch = frais;
            Render(frais);            // le panneau, détruit avec le décor, laisse la place à la fiche
            OuvrirFiche(achete);
            if (ficheSortie != null) ficheSortie.text = succes;
        }

        /// <summary>Action réelle du CTA canonique « COLLECTER ». La jointure ne repose sur aucun
        /// id de démo : elle compare le bâtiment ouvert au `dealer_spot_id` servi au joueur.</summary>
        private string ficheDealerPrenom;   // TD-757 : le prénom SERVI du dealer de la liste lue, pour « La caisse de Dov est vide. »

        public IEnumerator CollecterDepuisFiche()
        {
            if (collecteEnCours) yield break;
            if (ficheOperationalType != "dealer_spot_front" || string.IsNullOrEmpty(FicheBuildingId) ||
                string.IsNullOrEmpty(sessionBearer)) yield break;

            collecteEnCours = true;
            FicheCollecteTentatives++;
            FicheDealerId = null;
            ficheDealerPrenom = null;
            DerniereCollecte = null;
            string dealerSpotId = FicheBuildingId, jeton = sessionBearer;   // retenus à l'entrée : la fiche peut changer pendant le geste
            DebutDuGeste();
            string planque = FicheSafehouseId;
            bool posteParti = false;
            try
            {
                Dire(dealerSpotId, MafiaCleanCity.I18n.Libelle.Gabarit("district.fiche.recherche_du_dealer_et_de_la_planque", "On cherche le dealer et la planque\u2026"));

                if (string.IsNullOrEmpty(planque))
                {
                    int numero = ficheNumero;
                    bool vide = false;
                    yield return ChercherUnePlanque(jeton, () => jeton != sessionBearer, (id, v) => { planque = id; vide = v; });
                    if (jeton != sessionBearer) yield break;
                    if (planque != null) RetenirLaPlanque(planque, vide && numero == ficheNumero);
                }

                if (string.IsNullOrEmpty(planque))
                {
                    Dire(dealerSpotId, MafiaCleanCity.I18n.Libelle.Gabarit("vente.refus.collecte_impossible_aucune_planque", "Collecte impossible\u00a0: vous n\u2019avez aucune planque."));
                    yield break;
                }

                DistrictDealerDto[] dealers = null;
                long dealersStatus = 0;
                bool listeIllisible = false;   // un 2xx au corps illisible rend `ok(null)` : ce n'est pas une liste vide
                yield return projections.Dealers(jeton, d => { dealers = d; listeIllisible = d == null; }, code => dealersStatus = code);
                if (dealers != null)
                {
                    foreach (DistrictDealerDto dealer in dealers)
                    {
                        if (dealer == null || dealer.dealer_spot_id != dealerSpotId) continue;
                        FicheDealerId = dealer.dealer;
                        ficheDealerPrenom = dealer.Prenom;
                        break;
                    }
                }

                if (string.IsNullOrEmpty(FicheDealerId))
                {
                    string refus = null;
                    if (dealersStatus == 401) refus = MafiaCleanCity.I18n.Libelle.Gabarit("vente.raison.connexion_expiree", "La connexion a expir\u00e9.");
                    else if (listeIllisible) refus = MafiaCleanCity.I18n.Libelle.Gabarit("vente.raison.reponse_illisible", "La r\u00e9ponse est illisible.");
                    if (refus != null)
                        Dire(dealerSpotId, MafiaCleanCity.I18n.Libelle.Gabarit("district.fiche.collecte_indisponible_raison", "Collecte refus\u00e9e. {raison}",
                            new Dictionary<string, string> { { "raison", refus } }));
                    else
                        Dire(dealerSpotId, MafiaCleanCity.I18n.Libelle.Gabarit("district.fiche.rien_a_ramasser_personne_ne_tient_ce_point_de_vente", "Rien \u00e0 ramasser\u00a0: personne ne tient ce point de vente."));
                    yield break;
                }

                DistrictCollectOutcome outcome = null;
                posteParti = true;
                yield return projections.CollectDealer(FicheDealerId, planque, jeton,
                    r => outcome = r, ficheDealerPrenom);
                DerniereCollecte = outcome;
                if (outcome != null && outcome.Ok)
                {
                    FicheCollecteReussites++;
                    // table 75 n° 1-2 : « Ramassé : … Encore chez … : … » ; un back antérieur au lot ne sert pas les bandes ⇒ la phrase d'avant
                    Dire(dealerSpotId, MafiaCleanCity.I18n.CollecteMots.PhraseDeSucces(outcome.CollectedBand, outcome.RemainingBand, outcome.Prenom ?? ficheDealerPrenom,
                                               MafiaCleanCity.Shell.Argent.Servi(outcome.CollectedCents), MafiaCleanCity.Shell.Argent.Servi(outcome.RemainingCents))
                                           ?? MafiaCleanCity.I18n.CollecteMots.PhraseDeSuccesSansBandes());
                }
                else
                {
                    // table 85 n° 1 : « Collecte refusée. {raison} » — la raison est une PHRASE (servie, ou `vente.raison.*`, ou la 75), jamais un
                    // fragment ; sans réponse du tout, la phrase de la table 84 n° 6 (même sens, même écran)
                    string raison = outcome != null && !string.IsNullOrEmpty(outcome.Message)
                        ? outcome.Message : MafiaCleanCity.I18n.Libelle.Gabarit("district.fiche.reponse_absente", "Aucune r\u00e9ponse n\u2019est arriv\u00e9e.");
                    Dire(dealerSpotId, MafiaCleanCity.I18n.Libelle.Gabarit("district.fiche.collecte_indisponible_raison", "Collecte refus\u00e9e. {raison}",
                        new Dictionary<string, string> { { "raison", raison } }));
                }
            }
            finally
            {
                collecteEnCours = false;
                FinDuGeste(posteParti ? planque : null, relire: true);
            }
        }

        /// <summary>Action réelle du bouton canonique « BLANCHIR ». La fiche garde exactement sa
        /// géométrie : seul son listener, auparavant informatif, rejoint maintenant l'endpoint
        /// opérationnel existant.</summary>
        public IEnumerator BlanchirDepuisFiche()
        {
            if (blanchimentEnCours) yield break;
            if (!BlanchirPossible(ficheOperationalType, ficheConditionBand) || string.IsNullOrEmpty(FicheBuildingId) ||
                string.IsNullOrEmpty(sessionBearer)) yield break;

            blanchimentEnCours = true;
            FicheBlanchimentTentatives++;
            DernierBlanchiment = null;
            string frontShopId = FicheBuildingId, jeton = sessionBearer;   // retenus à l'entrée : la fiche peut changer pendant le geste
            DebutDuGeste();
            string planque = FicheSafehouseId;
            bool vide = FichePlanqueVide, posteParti = false, arreteSurVide = false;
            try
            {
                Dire(frontShopId, MafiaCleanCity.I18n.Libelle.Gabarit("district.fiche.recherche_de_la_planque", "On cherche la planque\u2026"));

                if (string.IsNullOrEmpty(planque))
                {
                    int numero = ficheNumero;
                    yield return ChercherUnePlanque(jeton, () => jeton != sessionBearer, (id, v) => { planque = id; vide = v; });
                    if (jeton != sessionBearer) yield break;
                    vide &= numero == ficheNumero;   // un autre geste ou une autre fiche entre-temps : « vide » ne vaut plus, le back tranche
                    if (planque != null) RetenirLaPlanque(planque, vide);
                }

                if (string.IsNullOrEmpty(planque))
                {
                    Dire(frontShopId, MafiaCleanCity.I18n.Libelle.Gabarit("district.fiche.blanchiment_indisponible_aucune_planque", "Blanchiment impossible\u00a0: vous n\u2019avez aucune planque."));
                    yield break;
                }
                if (vide)
                {
                    arreteSurVide = true;
                    Dire(frontShopId, MessagePlanqueVide());
                    yield break;
                }

                DistrictLaunderOutcome outcome = null;
                posteParti = true;
                yield return projections.InjectLaundering(frontShopId, planque, jeton, r => outcome = r);
                DernierBlanchiment = outcome;
                if (outcome != null && outcome.Ok)
                {
                    FicheBlanchimentReussites++;
                    Dire(frontShopId, CityProjectionsClient.PhraseApresLeMontantParti(outcome.InjectedCents,
                        MafiaCleanCity.I18n.Libelle.Gabarit("blanchiment.etat.dans_la_filiere", "L\u2019argent est dans la fili\u00e8re, pas sur votre compte.")));
                }
                else
                {
                    // f2 (26/09) : la phrase par GABARIT (l'ordre des mots vient de la valeur, jamais d'une concaténation) ; la raison est déjà
                    // une phrase servie (RefusServi) ou du client — jamais le texte brut du back.
                    string raison = outcome != null && !string.IsNullOrEmpty(outcome.Message)
                        ? outcome.Message : MafiaCleanCity.I18n.Libelle.Gabarit("district.fiche.reponse_absente", "Aucune r\u00e9ponse n\u2019est arriv\u00e9e.");
                    // table 84 : « Blanchiment refusé. {raison} » — la raison est une PHRASE (servie, ou blanchiment.raison.*), jamais un fragment
                    Dire(frontShopId, MafiaCleanCity.I18n.Libelle.Gabarit("district.fiche.blanchiment_indisponible_raison",
                        "Blanchiment refus\u00e9. {raison}", new System.Collections.Generic.Dictionary<string, string> { { "raison", raison } }));
                }
            }
            finally
            {
                blanchimentEnCours = false;
                // Arrêté sur « planque vide » sans POST : rien n'a changé, aucun devis à relire, « vide » reste vrai.
                FinDuGeste(posteParti ? planque : null, relire: !arreteSurVide);
            }
        }

        // ── ① BLANCHIR : la planque retenue, « vide », le montant du devis et le mot du bouton changent ENSEMBLE, dans ce seul point ──

        private TextMeshProUGUI ficheBlanchirLibelle;
        private string ficheDevisCents;
        /// <summary>Augmente à chaque ouverture, fermeture, session et à chaque bord d'un geste : une lecture partie avant ne publie plus rien.</summary>
        private int ficheNumero;

        /// <summary>Sans `devisCents`, le bouton porte le mot seul. Un montant dit que la planque n'est pas vide.</summary>
        private void RetenirLaPlanque(string planque, bool vide, string devisCents = null)
        {
            FicheSafehouseId = planque;
            FichePlanqueVide = vide && devisCents == null;
            ficheDevisCents = devisCents;
            if (ficheBlanchirLibelle == null) return;
            string mot = MafiaCleanCity.I18n.Libelle.Gabarit("building.action.blanchir", "Blanchir").ToUpperInvariant();
            // Deux lignes : le bouton de ① est trop étroit pour « mot · montant ».
            ficheBlanchirLibelle.text = CityProjectionsClient.LibelleBlanchir(mot, ficheDevisCents).Replace(" \u00B7 ", "\n");
        }

        private void EffacerLeMontant() => RetenirLaPlanque(FicheSafehouseId, FichePlanqueVide);

        /// <summary>La phrase d'un geste ne s'écrit que si le bâtiment du geste est encore celui de la fiche.</summary>
        private void Dire(string batiment, string phrase)
        {
            if (ficheSortie != null && FicheBuildingId == batiment) ficheSortie.text = phrase;
        }

        private void DebutDuGeste()
        {
            ficheNumero++;
            EffacerLeMontant();
        }

        /// <summary>`planquePostee` : la planque d'un POST parti (son contenu a pu changer), null sinon.</summary>
        private void FinDuGeste(string planquePostee, bool relire)
        {
            ficheNumero++;
            if (planquePostee != null && planquePostee == FicheSafehouseId) RetenirLaPlanque(planquePostee, false);
            if (relire) LancerLaLectureDuDevis(chercher: false);
        }

        /// <summary>Lit le devis de la façade ouverte, sauf pendant un geste (sa fin le relira).</summary>
        private void LancerLaLectureDuDevis(bool chercher)
        {
            if (this == null || !isActiveAndEnabled || collecteEnCours || blanchimentEnCours) return;
            if (!FicheOuverte || !BlanchirPossible(ficheOperationalType, ficheConditionBand) || string.IsNullOrEmpty(sessionBearer)) return;
            StartCoroutine(LireLeDevisDeLaFiche(chercher));
        }

        /// <summary>Devis sur la planque connue ; à l'ouverture (`chercher`), sans planque ou sans montant : recherche, puis devis.</summary>
        private IEnumerator LireLeDevisDeLaFiche(bool chercher)
        {
            int numero = ficheNumero;
            string facade = FicheBuildingId, jeton = sessionBearer, planque = FicheSafehouseId;
            string cents = null;
            if (!string.IsNullOrEmpty(planque))
            {
                yield return projections.DevisBlanchiment(facade, planque, jeton, c => cents = c);
                if (numero != ficheNumero) yield break;
                if (cents != null) { RetenirLaPlanque(planque, false, cents); yield break; }
            }
            if (!chercher) yield break;

            string trouvee = null;
            bool vide = false;
            yield return ChercherUnePlanque(jeton, () => numero != ficheNumero, (id, v) => { trouvee = id; vide = v; });
            if (trouvee == null || numero != ficheNumero) yield break;
            RetenirLaPlanque(trouvee, vide);
            if (vide) yield break;
            yield return projections.DevisBlanchiment(facade, trouvee, jeton, c => cents = c);
            if (numero == ficheNumero) RetenirLaPlanque(trouvee, false, cents);
        }

        /// <summary>Privilégie le district déjà affiché, puis parcourt le monde servi si la planque du joueur vit ailleurs. REND son
        /// résultat à `rendre` (rien s'il n'y en a pas) et n'écrit rien. `abandonner` est relu après chaque lecture.</summary>
        private IEnumerator ChercherUnePlanque(string jeton, System.Func<bool> abandonner, System.Action<string, bool> rendre)
        {
            string trouvee = null, videVue = null;
            void Noter(string id, bool vide)
            {
                if (!vide) trouvee = id;
                else if (videVue == null) videVue = id;
            }
            int districtAffiche = LastFetch != null ? LastFetch.district_id : 0;
            if (districtAffiche > 0)
                yield return LirePlanqueDuDistrict(districtAffiche, jeton, Noter);
            if (abandonner()) yield break;

            if (trouvee == null)
            {
                List<DistrictDto> districts = null;
                yield return world.GetDistricts(d => districts = d, _ => { });
                if (abandonner() || districts == null) yield break;
                foreach (DistrictDto district in districts)
                {
                    if (district == null || district.id == districtAffiche) continue;
                    yield return LirePlanqueDuDistrict(district.id, jeton, Noter);
                    if (abandonner()) yield break;
                    if (trouvee != null) break;
                }
            }
            // Aucune planque qui tienne de l'argent : la première VIDE vue, déclarée comme telle (table 63, ①).
            if (trouvee != null) rendre(trouvee, false);
            else if (videVue != null) rendre(videVue, true);
        }

        // Table 63 (atelier, 2026-09-26), ① « BLANCHIR alors que la planque est vide » — la planque se lit dans `load_bucket` servi
        // (`StashLoadBucket` : EMPTY | LOW | NOMINAL | HIGH | FULL). Une planque NON vide passe avant une vide ; si toutes sont vides,
        // la fiche le DIT sans envoyer l'injection (qui rendrait un 409 dont la cause, fonds ou capacité, ne se lit pas).
        /// <summary>Vrai si la seule planque trouvée est VIDE (`load_bucket` EMPTY).</summary>
        public bool FichePlanqueVide { get; private set; }

        /// <summary>La planque à utiliser parmi celles d'un district : la première qui tient de l'argent ; sinon la première vide
        /// (`vide` = true) ; sinon rien.</summary>
        public static (string id, bool vide) ChoisirPlanque(IEnumerable<SafehouseDto> planques)
        {
            string videVue = null;
            if (planques != null)
                foreach (SafehouseDto p in planques)
                {
                    if (p == null || string.IsNullOrEmpty(p.safehouse_id)) continue;
                    if (p.load_bucket == "EMPTY") { if (videVue == null) videVue = p.safehouse_id; continue; }
                    return (p.safehouse_id, false);
                }
            return (videVue, videVue != null);
        }

        public static string MessagePlanqueVide() =>
            MafiaCleanCity.I18n.Libelle.De("building", "vide", "Rien à blanchir : la planque est vide.");

        private IEnumerator LirePlanqueDuDistrict(int districtId, string jeton, System.Action<string, bool> noter)
        {
            StashDto stash = null;
            yield return projections.Stash(districtId, jeton, s => stash = s, _ => { });
            if (stash?.safehouses == null) yield break;
            (string id, bool vide) = ChoisirPlanque(stash.safehouses);
            if (id != null) noter(id, vide);
        }

        private static GameObject NewUI(string name, Transform parent)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go;
        }

        // ── Titre de district : espacement et ombre portée (2026-08-21) ───────────────────────────
        // Constantes PUBLIQUES parce que les falsifiables les LISENT au lieu d'en recopier les
        // valeurs : un test qui redéclare 0,75 chez lui reste vert le jour où le code passe à 0.
        /// <summary>« titre serif ESPACÉ » — l'interlettrage de l'en-tête de la DA maison.</summary>
        public const float DistrictTitleCharacterSpacing = 6f;
        /// <summary>Corps du nom du district, en px de maquette : celui de `.bandeau-alerte` au canon.</summary>
        public const float DistrictTitleCorpsCss = 11.5f;
        /// <summary>Opacité du halo. Ce qui commande la valeur : le glyphe tombe à 2,19:1 contre le
        /// ciel pâle de l'art de jour (mesuré sur la capture de livraison). À 0 l'ombre est ACTIVE
        /// et ne fait rien — premier monde dégénéré.</summary>
        public const float DistrictTitleShadowAlpha = 1.0f;
        /// <summary>Épaississement du halo AU-DELÀ du glyphe — et c'est la constante qui porte TOUTE
        /// la propriété.
        ///
        /// ⚠️ Elle valait 0,2 dans la première version de ce correctif, et à 0,2 le halo NE PRODUIT
        /// AUCUN PIXEL. Mesuré deux fois, indépendamment : (a) deux captures identiques à la ligne
        /// d'appel près donnent une luminance d'anneau de 0,2709 sans halo contre 0,2712 avec — soit
        /// 0,0003 d'écart ; (b) balayage en rendu hors-écran sur fond du ciel pâle mesuré (150,164,
        /// 183), en comptant les pixels plus sombres que le fond :
        ///     dilate 0,0 → 0 px · 0,2 → 0 px · 0,4 → 94 · 0,6 → 204 · 0,8 → 299 · 1,0 → 340.
        /// À pleine opacité, le halo n'atteint le vrai noir qu'à 1,0 (luminance minimale : 0,481 à
        /// 0,4 · 0,369 à 0,6 · 0,187 à 0,8 · 0,000 à 1,0), en laissant 188 des 238 pixels clairs du
        /// glyphe — il protège sans manger la lettre.
        ///
        /// La leçon, elle, est plus large que le nombre : la version à 0,2 passait une falsifiable qui
        /// vérifiait les PARAMÈTRES du halo (activé ? opaque ? dilaté ?) — tous vrais — alors que le
        /// halo n'avait aucun EFFET. Un dispositif décoratif qui nomme un mécanisme réel est pire
        /// qu'aucun dispositif : un lecteur vérifie qu'il existe, le trouve, et conclut.</summary>
        public const float DistrictTitleShadowDilate = 1.0f;
        /// <summary>Adoucissement des bords — esthétique (un halo dur lit comme un contour de
        /// contrefaçon). Gardé BAS : la mesure ci-dessus est faite à 0, et adoucir éclaircit.
        ///
        /// ⚠️ Le CONTOUR (`_OutlineWidth`) a été essayé comme mécanisme concurrent et RÉFUTÉ par la
        /// même sonde : il est tracé À L'INTÉRIEUR du bord SDF, donc il ronge la lettre sans jamais
        /// devenir sombre — 195 puis 90 puis 28 pixels clairs restants pour des largeurs de 0,10 /
        /// 0,20 / 0,30, avec une luminance minimale qui ne descend qu'à 0,371. Le halo passe DERRIÈRE,
        /// c'est ce qui le rend seul capable de la propriété.</summary>
        // ⚠️ Le décalage est NUL sur les deux axes, délibérément : une ombre DIRECTIONNELLE ne protège
        // qu'un côté du glyphe, et l'art défile sous le titre — le côté non protégé finit par tomber
        // sur du clair. C'est le `dilate` (halo SYMÉTRIQUE) qui porte toute la propriété, pas l'offset.
        public const float DistrictTitleShadowSoftness = 0.05f;

        /// <summary>Pose l'ombre portée du titre sur un matériau D'INSTANCE. `fontMaterial` (par
        /// opposition à `fontSharedMaterial`) fait cloner le matériau par TMP au premier accès : sans
        /// ce clonage, activer l'ombre ici l'activerait sur l'asset de fonte serif lui-même, donc sur
        /// l'argent, l'heure-phase et la valeur du manomètre du HUD — un défaut à distance, dans un
        /// autre écran, que rien dans ce fichier ne laisserait soupçonner.</summary>
        private static void ApplyTitleShadow(TextMeshProUGUI title)
        {
            // Les `ID_*` sont des `Shader.PropertyToID` remplis PARESSEUSEMENT (TMP_ShaderUtilities.cs
            // :178-183, gardés par `isInitialized`). Les lire avant l'initialisation rendrait 0 —
            // c'est-à-dire un identifiant de propriété VALIDE qui désigne autre chose : l'ombre serait
            // « posée » en silence sur rien. L'appel est idempotent ; c'est le prix d'une ligne pour
            // ne pas dépendre de l'ordre d'éveil d'un autre composant.
            ShaderUtilities.GetShaderPropertyIDs();

            Material instance = title.fontMaterial;   // clone implicite — NE PAS remplacer par fontSharedMaterial
            instance.EnableKeyword(ShaderUtilities.Keyword_Underlay);
            instance.SetColor(ShaderUtilities.ID_UnderlayColor, new Color(0f, 0f, 0f, DistrictTitleShadowAlpha));
            instance.SetFloat(ShaderUtilities.ID_UnderlayOffsetX, 0f);
            instance.SetFloat(ShaderUtilities.ID_UnderlayOffsetY, 0f);
            instance.SetFloat(ShaderUtilities.ID_UnderlayDilate, DistrictTitleShadowDilate);
            instance.SetFloat(ShaderUtilities.ID_UnderlaySoftness, DistrictTitleShadowSoftness);
        }

        private static TextMeshProUGUI NewText(string name, Transform parent, string value, int size, TextAlignmentOptions anchor)
        {
            GameObject go = NewUI(name, parent);
            TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
            t.font = DesignTokens.Current.primaryFont;
            t.text = value;
            t.fontSize = size;
            t.alignment = anchor;
            t.color = DesignTokens.Current.onSurfacePrimary;
            t.raycastTarget = false;
            return t;
        }

        private static void Stretch(RectTransform rt, Vector2 offMin, Vector2 offMax)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = offMin;
            rt.offsetMax = offMax;
        }

        /// <summary>Round 4 (verdict ⊥, Tools/pivot-fond-prerendu-p3-implementation-notes.md
        /// § ROUND 4) — corrige la PHASE SOUS-PIXEL d'un point déjà positionné. Cause mesurée : une
        /// hauteur d'écran réelle IMPAIRE (ex. 577) déplace le centre du canvas d'un demi-pixel
        /// (577/2 = 288,5) ; ce demi-pixel se propage à tout ce qui est ancré relativement à ce
        /// centre, y compris quand `anchoredPosition` lui-même est un entier exact en unités canvas
        /// — le décalage apparaît à la PROJECTION écran, pas dans les unités locales. Preuve à coût
        /// nul (§ ROUND 4) : à hauteur PAIRE, l'écart mesuré tombe à 0,000 sans aucun autre
        /// changement de code. `RectTransform.position` (Canvas ScreenSpaceOverlay ⇒ coïncide avec
        /// les coordonnées écran) est arrondi au pixel entier, et la correction est réinjectée en
        /// unités LOCALES via `lossyScale` (qui vaut `scaleFactor` sur cette hiérarchie, §ROUND 1) —
        /// jamais un réglage global de Canvas (réfuté, voir le commentaire de `BuildRoot`).</summary>
        // nav-district (pan+zoom) — REUSE explicite : élargi de `private` à `internal` pour que
        // DistrictMapNavigation.cs (même assembly CityMap) puisse re-snapper le pan à l'échelle de
        // référence après chaque déplacement, plutôt que de dupliquer ce mécanisme (R9.3, généralisé
        // à "un mécanisme se réutilise, jamais ne se recopie"). Comportement INCHANGÉ.
        // ⛔⛔⛔ CETTE FONCTION ARRONDISSAIT UNE POSITION **MONDE** EN CROYANT ARRONDIR DES PIXELS
        //    D'ÉCRAN — corrigé le 2026-09-07. Sa justesse reposait sur une prémisse ÉCRITE juste
        //    au-dessus : « Canvas ScreenSpaceOverlay ⇒ `position` coïncide avec les coordonnées
        //    écran ». Vraie en Overlay, où 1 unité ≈ 1 px. **Fausse pendant une CAPTURE**, où le
        //    canvas bascule en `ScreenSpaceCamera` et où 1 unité vaut ~192 px : le même
        //    `Mathf.Round` quantifie alors sur une grille de 192.
        //    ⇒ MESURÉ sur 11 badges de district (TD-684) : déplacement médian **59 à 80 px**, max
        //      99 à 109, et **4 à 6 badges sur 11 finissent à plus d'une demi-largeur de bâtiment**
        //      de leur position vraie. Le modèle de grille est confirmé en x (`540 + wx·192`,
        //      5/5 des abscisses reproduites) — ce n'est pas une hypothèse.
        // ⇒ *Le nom disait « pixel d'écran » et le code lisait des unités de monde.* Un nom qui
        //   décrit l'INTENTION pendant que le code lit une AUTRE grandeur est le pire des deux :
        //   un lecteur vérifie que l'arrondi existe, le trouve, et conclut que c'est le bon.
        //
        // ⇒ LE CORRECTIF FAIT CE QUE LE NOM DIT, DANS LES DEUX MODES, plutôt que de borner le
        //   dégât à l'Overlay : on passe explicitement par l'espace ÉCRAN (`WorldToScreenPoint`),
        //   on y arrondit, et on revient en local par `ScreenPointToLocalPointInRectangle` —
        //   c'est-à-dire par la conversion inverse EXACTE, jamais par un ratio recalculé.
        //   *Une grandeur qui existe comme OBJET se mesure sur l'objet* : la caméra du canvas est
        //   lue sur le canvas, pas supposée.
        // ⚠️ CE QUE CE CORRECTIF NE FERME PAS, et il faut le dire : il rend l'arrondi juste **pour
        //    le mode actif AU MOMENT DE L'APPEL**. Si un appelant snappe en Overlay puis bascule en
        //    caméra pour capturer, l'arrondi reste celui de l'ancien mode — exactement comme avant.
        //    C'est pour ça que `DistrictMapNavigation` re-snappe après chaque pan, et c'est le même
        //    remède ici : re-snapper après une bascule, pas se fier au premier calcul.
        // ⚠️ TROIS OBJETS, CINQ SITES, TRAITEMENT UNIFORME — vérifié avant d'écrire : `fondRt`
        //    (:493), `cellRt` (:767) et `sceneRt` (nav :154/:171/:196). Aucun n'envoie une grandeur
        //    d'une autre nature, donc un correctif dans la fonction les couvre tous les cinq.
        //    *Quand une fonction devient générale, ses gardes restent celles du premier usage* —
        //    ici elles étaient celles de l'Overlay, et trois appelants sur cinq n'y sont pas.
        internal static void SnapToScreenPixel(RectTransform rt)
        {
            RectTransform parent = rt.parent as RectTransform;
            if (parent == null) return;
            Canvas canvas = rt.GetComponentInParent<Canvas>();
            // ⚠️ `null` EST la valeur juste en Overlay — `WorldToScreenPoint` l'exige, et lui passer
            //    une caméra là-bas rendrait un point faux sans le moindre avertissement.
            Camera cam = (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay)
                ? canvas.worldCamera : null;

            Vector2 ecran = RectTransformUtility.WorldToScreenPoint(cam, rt.position);
            Vector2 vise = new Vector2(Mathf.Round(ecran.x), Mathf.Round(ecran.y));
            if (vise == ecran) return;

            // Le retour en local passe par la conversion INVERSE exacte, appliquée aux DEUX points :
            // leur différence est le delta local cherché, sans aucun ratio recalculé.
            Vector2 localAvant, localApres;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, ecran, cam, out localAvant)) return;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, vise, cam, out localApres)) return;

            // ⛔ LE CONTRÔLE QUI PROUVE LE CORRECTIF, DANS LE MÊME APPEL — pas deux runs, pas une
            //    capture « qui a l'air mieux ». *Une amélioration visible n'atteste pas du
            //    correctif qu'on vient d'écrire* : ce dépôt a payé un espacement corrigé dans le
            //    mauvais conteneur, remesuré INCHANGÉ par le juge suivant.
            // ⇒ On calcule ce que l'ANCIEN code aurait posé (arrondi de la position MONDE) et on
            //   convertit son résultat en pixels d'ÉCRAN : la différence EST le déplacement que le
            //   défaut introduisait. Les deux nombres viennent de la même passe, du même objet, à
            //   la même frame — une seule variable, aucune capture à comparer.
            Vector3 posMonde = rt.position;
            Vector2 ecranAncien = RectTransformUtility.WorldToScreenPoint(
                cam, new Vector3(Mathf.Round(posMonde.x), Mathf.Round(posMonde.y), posMonde.z));
            // ⚠️ SILENCIEUX QUAND LE DÉFAUT NE MORD PAS : `DistrictMapNavigation` re-snappe à
            //    chaque pan, et journaliser en Overlay noierait le signal sous le bruit du jeu.
            //    Le journal ne parle que là où l'ancien code aurait déplacé de plus d'un pixel —
            //    c'est-à-dire exactement là où il fallait le voir, et nulle part ailleurs.
            if ((ecranAncien - ecran).magnitude > 1f)
            Debug.Log($"[SNAP-ECRAN] {rt.name} · mode {(cam == null ? "Overlay" : "Camera")}"
                      + $" · écran ({ecran.x:F2},{ecran.y:F2}) → ({vise.x:F0},{vise.y:F0})"
                      + $" · déplacement CORRIGÉ {(vise - ecran).magnitude:F2} px"
                      + $" · déplacement de l'ANCIEN code {(ecranAncien - ecran).magnitude:F2} px");

            rt.anchoredPosition += (localApres - localAvant);
        }
    }

    /// <summary>W3.U2/C8 (D8), AMENDÉ P4 puis JUGE-D1 — le résultat du mapping day_phase -> art. LES
    /// 4 quarts (NIGHT/DAY/DUSK/DAWN) obtiennent désormais un palier HÉROS — DUSK/DAWN en pis-aller
    /// sur NightHero/DayHero (aucun fond dédié livré, voir ResolveArtPhase). "Unknown" couvre toute
    /// valeur de fil qui n'est AUCUN des 4 quarts connus — jamais silencieusement confondue avec l'un
    /// des 4 quarts NOMMÉS (C8-F5/JUGE-D1 : le mapping doit être EXPLICITE). `NonHeroFallback` retiré
    /// (JUGE-D1) : plus aucun `day_phase` nommé n'y mène, un enum-membre inatteignable serait un
    /// dispositif décoratif — voir RenderNonHeroFallback (méthode conservée pour Unknown).</summary>
    public enum DioramaArtPhase { NightHero, DayHero, Unknown }
}
