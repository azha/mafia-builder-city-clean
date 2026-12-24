using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using MafiaCleanCity.CityMap;
using MafiaCleanCity.Operational;
using MafiaCleanCity.Shell;
using MafiaCleanCity.Shell.Tests;
using MafiaCleanCity.Tests;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Capture.Tests
{
    /// <summary>
    /// CLIENT-2 (23/12) — planches des trois lots jamais vus à l'écran : le retour « ‹ » de la coque (et la Famille qui n'a plus le sien),
    /// « Acheter un local » borné, « Cuire » sur la fiche ① d'un labo. Compte NEUF, gestes du joueur, les deux résolutions portrait.
    /// Sortie : `MAFIA_PLANCHES_SORTIE`. ⚠️ Catégorie de la famille « Cliche » : hors du filtre MafiaCI, lancée à la demande.
    /// </summary>
    [MafiaCleanCity.Tests.PhotoSansEntree]
    public class PlanchesTroisPointsCapturePlayModeTests
    {
        private const string MotDePasse = "trois-points-neuf-pw";
        private static readonly (int largeur, int hauteur)[] Resolutions = { (1080, 2400), (1080, 1920) };
        private static int callsignSeq;

        private GameObject shellGo;
        private AppShell shell;
        private string dossier, journal, urlAvant;

        [SetUp] public void SetUp() { urlAvant = CibleDuParcours.Appliquer(System.Environment.GetEnvironmentVariable("MAFIA_PARCOURS_BACK_URL")); MafiaCleanCity.I18n.I18nCatalog.EpinglerLaLangue("fr"); }

        [TearDown]
        public void TearDown()
        {
            DemoIdentityResolver.SortirModeCapture(GetType().Name);
            if (shell != null && shell.ShellCanvas != null) Object.DestroyImmediate(shell.ShellCanvas.gameObject);
            if (shellGo != null) Object.DestroyImmediate(shellGo);
            shell = null; shellGo = null;
            LogAssert.ignoreFailingMessages = false;
            MafiaCleanCity.I18n.I18nCatalog.Oublier();
            MafiaCleanCity.I18n.I18nCatalog.LeverLEpingle();
            MafiaCleanCity.I18n.I18nCatalog.LocaleVoulue = "en";
            CibleDuParcours.Restaurer(urlAvant);
        }

        [UnityTest]
        [Category("ClicheTroisPoints")]
        [Timeout(600000)]
        public IEnumerator Planches_Retour_AcheterUnLocal_Cuire_CompteNeuf()
        {
            string sortie = System.Environment.GetEnvironmentVariable("MAFIA_PLANCHES_SORTIE");
            dossier = !string.IsNullOrWhiteSpace(sortie) ? sortie.Trim()
                : Path.Combine("Logs", "planches-trois-points", System.DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
            Directory.CreateDirectory(dossier);
            journal = Path.Combine(dossier, "journal.tsv");
            File.WriteAllText(journal, "planche\tvu\n");

            var auth = new AuthClient();
            string callsign = SeederSupport.SafeCallsign("points", ref callsignSeq);
            string err = null;
            yield return auth.SignUp(callsign, MotDePasse, _ => { }, e => err = e);
            Assert.IsNull(err, $"inscription du compte neuf : {err}");

            LogAssert.ignoreFailingMessages = true;
            shellGo = new GameObject("TroisPointsShell");
            shell = shellGo.AddComponent<AppShell>();
            shell.SetIdentity(callsign, MotDePasse);
            float fin = Time.realtimeSinceStartup + 45f;
            while (string.IsNullOrEmpty(shell.Token) && Time.realtimeSinceStartup < fin) yield return null;
            Assert.IsFalse(string.IsNullOrEmpty(shell.Token), "le shell n'a pas ouvert de session");
            yield return CaptureSousShell.ShellConnecteOuEchoue(shell, callsign, "cliche_trois_points");
            yield return CaptureSousShell.AlignerLaLangueDuCompte(shell, "fr");   // compte signé par le banc
            var echecs = new List<string>();
            yield return CaptureSousShell.AttendreUnShellCalme(shell, echecs);
            Assert.IsEmpty(echecs, string.Join(" · ", echecs));

            // ── la Famille : le retour est celui de la coque ─────────────────────────────────────────
            while (shell.SurimpressionOuverte) { shell.Depiler(); yield return null; }
            shell.ActivateTab(AppShell.Tab.Org);
            yield return Attendre(6f);
            Assert.AreEqual(AppShell.Tab.Org, shell.CurrentTab, "la Famille n'est pas l'onglet actif");
            yield return Photographier("g1_famille");

            // ── le district du kit, puis « Acheter un local » ────────────────────────────────────────
            BatimentPossedeDto[] possedes = null; string errB = null;
            yield return new MesBatimentsClient().Lire(shell.Token, b => possedes = b, (c, m) => errB = $"{c} {m}");
            Assert.IsNull(errB, $"me/buildings : {errB}");
            BatimentPossedeDto labo = possedes.FirstOrDefault(b => b.operational_type == "lab") ?? possedes.FirstOrDefault(b => b.operational_type == "specialized_lab");
            Assert.IsNotNull(labo, "le kit du compte neuf ne porte aucun labo");

            shell.ActivateTab(AppShell.Tab.Empire);
            yield return null;
            shell.EnterDistrict(labo.district_id);
            DistrictInteriorScreenController district = null;
            fin = Time.realtimeSinceStartup + 30f;
            while ((district == null || district.RenderedBuildingCount == 0) && Time.realtimeSinceStartup < fin)
            {
                yield return null;
                district = Object.FindFirstObjectByType<DistrictInteriorScreenController>();
            }
            Assert.IsTrue(district != null && district.RenderedBuildingCount > 0, "le district du kit n'est pas rendu");
            yield return Attendre(2f);
            yield return Photographier("g0_district");

            Transform entree = Descendant(shell.ContentSlot, "Entree_AcheterUnLocal");
            Assert.IsNotNull(entree, "« Acheter un local » absent du district");
            Assert.IsTrue(ProductionClickSupport.Click(entree.GetComponent<Button>()), "« Acheter un local » refuse le clic");
            yield return Attendre(8f);   // le marché se lit par le réseau
            Assert.IsTrue(district.AchatOuvert, "le panneau d'achat n'est pas ouvert après le clic");
            // Le recuit de la capture RE-REND le district, qui détruit le panneau : on le rouvre avant chaque rendu (même geste, même état de départ).
            System.Action rouvrir = () =>
            {
                if (!district.AchatOuvert) district.OuvrirAchat();
                Canvas.ForceUpdateCanvases();
                district.BornerLAchat();
                Assert.IsTrue(district.AchatOuvert, "le panneau d'achat n'est pas là au moment du rendu");
            };
            yield return Photographier("g2_acheter", rouvrir);
            ScrollRect liste = shell.ContentSlot.GetComponentsInChildren<ScrollRect>(false)
                .LastOrDefault(s => s.content != null && s.content.rect.height > s.viewport.rect.height + 1f);
            if (liste != null)
            {
                Noter("g2_acheter", $"liste défilante : contenu {liste.content.rect.height:0} u, fenêtre {liste.viewport.rect.height:0} u");
                yield return Photographier("g2_acheter_bas", () =>
                {
                    rouvrir();
                    Canvas.ForceUpdateCanvases();
                    foreach (ScrollRect s in shell.ContentSlot.GetComponentsInChildren<ScrollRect>(false)) s.verticalNormalizedPosition = 0f;
                });
            }
            else Noter("g2_acheter", "aucune liste ne déborde à la résolution de jeu");

            // ── la fiche ① du labo : « Cuire », puis ce qu'il ouvre ──────────────────────────────────
            shell.ActivateTab(AppShell.Tab.Empire);
            while (shell.SurimpressionOuverte) { shell.Depiler(); yield return null; }
            yield return null;
            shell.EnterDistrict(labo.district_id);
            district = null;
            fin = Time.realtimeSinceStartup + 30f;
            while ((district == null || district.RenderedBuildingCount == 0) && Time.realtimeSinceStartup < fin)
            {
                yield return null;
                district = Object.FindFirstObjectByType<DistrictInteriorScreenController>();
            }
            Assert.IsTrue(district != null && district.RenderedBuildingCount > 0, "le district n'est pas revenu");
            DistrictInteriorBuildingDto bati = district.LastFetch.buildings.FirstOrDefault(b => b.building == labo.building);
            Assert.IsNotNull(bati, "le labo du kit n'est pas dans l'intérieur servi");
            district.OuvrirFiche(bati);
            yield return Attendre(3f);
            Assert.IsTrue(district.FicheOuverte, "la fiche ① ne s'est pas ouverte");
            yield return Photographier("g3_fiche_labo");
            Button cuire = Descendant(shell.ContentSlot, "Btn_COLLECTER")?.GetComponent<Button>();
            Assert.IsNotNull(cuire, "la 1ʳᵉ case de la fiche du labo est absente");
            Noter("g3_fiche_labo", $"1ʳᵉ case : «{cuire.GetComponentInChildren<TMPro.TextMeshProUGUI>(true)?.text}» · active={cuire.interactable}");
            Assert.IsTrue(ProductionClickSupport.Click(cuire), "« Cuire » refuse le clic");
            yield return Attendre(8f);
            // ② est une surimpression posée APRÈS la racine du district : le recuit repasse le district dessus, on remet ce qui était au-dessus.
            var auDessus = new List<Transform>();
            Transform repere = shell.ContentSlot.Find("DistrictInteriorRoot");
            if (repere != null)
                for (int k = repere.GetSiblingIndex() + 1; k < shell.ContentSlot.childCount; k++) auDessus.Add(shell.ContentSlot.GetChild(k));
            Noter("g4_apres_cuire", "au-dessus du district : " + string.Join(", ", auDessus.Select(t => t.name)));
            yield return Photographier("g4_apres_cuire", () => { foreach (Transform t in auDessus) if (t != null) t.SetAsLastSibling(); });

            // ── passe v3 O5 : la revue du jour sans rien à tenir — la phrase est un geste ─────────────
            while (shell.SurimpressionOuverte) { shell.Depiler(); yield return null; }
            shell.ActivateTab(AppShell.Tab.More);
            yield return Attendre(1f);
            Button revue = Descendant(shell.ContentSlot, "MenuPlus_la_revue_du_jour")?.GetComponent<Button>();
            Assert.IsNotNull(revue, "entrée « revue du jour » absente du menu PLUS");
            Assert.IsTrue(ProductionClickSupport.Click(revue), "l'entrée refuse le clic");
            yield return Attendre(6f);
            yield return Photographier("g5_revue_vide");

            // ── passe v3 O5 + O6 : la feuille de choix de la filière, rangée basse choisie, dock compris ──
            // ⚠️ La chaîne et les bâtiments sont FABRIQUÉS (un compte neuf n'a pas de quoi accrocher une étape) ; l'écran, le shell et la feuille sont les vrais.
            shell.ActivateTab(AppShell.Tab.Pipeline);
            yield return Attendre(6f);
            var filiere = Object.FindFirstObjectByType<FiliereScreenController>();
            Assert.IsNotNull(filiere, "l'écran de la filière n'est pas monté");
            string[] ids = Enumerable.Range(1, 9).Select(i => "b-" + i).ToArray();
            var chaine = new LaunderingPipelineDto
            {
                stages = new[] { new LaunderingStageDto { node = "n1", building_id = "b-0", stage_index = 1, cleanliness_band = "PARTIAL", terminal = true } },
                next_stage_candidates = ids, next_stage_blocked = new NextStageBlockedDto[0],
            };
            System.Action ouvrirLaFeuille = () =>
            {
                if (filiere.FeuilleOuverte) return;
                filiere.PoserLesPossedesPourTest(ids.Select(i => new BatimentPossedeDto { building = i, district_name = "La Lisière" }).ToArray());
                filiere.RendrePourTest(chaine, new LaunderingNodesDto { nodes = new[] { new LaunderingNodeRefDto { node = "n1", stage_index = 1, terminal = true } } }, null);
                filiere.OuvrirLaFeuille();
                Canvas.ForceUpdateCanvases();
                filiere.ChoisirLaRangee("b-7");
            };
            ouvrirLaFeuille();
            Assert.IsTrue(filiere.FeuilleOuverte, "la feuille ne s'est pas ouverte");
            // Le voile assombrit le bandeau (`bandeauSousVoile`). Les cotes de la feuille sont figées à sa construction : on la
            // rouvre après le recuit du chrome, à chaque résolution.
            foreach ((int largeur, int hauteur) in Resolutions)
                yield return CaptureSousShell.CapturerLeShell(shell, largeur, hauteur,
                    Path.Combine(dossier, $"g6_filiere_feuille_{largeur}x{hauteur}.png"), Langue.Fr, false,
                    () => { filiere.FermerLaFeuille(); ouvrirLaFeuille(); }, bandeauSousVoile: true);
            Noter("g6_filiere_feuille", $"rangée choisie : {filiere.ChoixDeLaFeuille}");
        }

        private static IEnumerator Attendre(float secondes)
        {
            for (float f = Time.realtimeSinceStartup + secondes; Time.realtimeSinceStartup < f;) yield return null;
        }

        private IEnumerator Photographier(string nom, System.Action avantRendu = null)
        {
            foreach (BandeauEphemere b in Object.FindObjectsByType<BandeauEphemere>(FindObjectsSortMode.None)) b.Effacer();
            yield return null;
            foreach ((int largeur, int hauteur) in Resolutions)
                yield return CaptureSousShell.CapturerLeShell(shell, largeur, hauteur, Path.Combine(dossier, $"{nom}_{largeur}x{hauteur}.png"), Langue.Fr, false, avantRendu);
            Noter(nom, $"onglet {shell.CurrentTab} · retour montré={shell.TopBar.RetourVisible} · locataire {shell.MountedTenantType?.Name}");
        }

        private void Noter(string planche, string vu)
        {
            File.AppendAllText(journal, $"{planche}\t{vu}\n");
            Debug.Log($"[PLANCHES] {planche} · {vu}");
        }

        private static Transform Descendant(Transform racine, string nom)
        {
            foreach (Transform t in racine.GetComponentsInChildren<Transform>(true))
                if (t.name == nom) return t;
            return null;
        }
    }
}
