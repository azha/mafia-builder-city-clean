using System.Collections;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using MafiaCleanCity.CityMap;
using MafiaCleanCity.Operational.Marche;
using MafiaCleanCity.Shell;
using MafiaCleanCity.Shell.Tests;
using MafiaCleanCity.Tests;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Capture.Tests
{
    /// <summary>
    /// Planches de ㉑ « Le marché » pour le juge visuel : compte NEUF, entrée par le menu PLUS, puis données INJECTÉES (quartiers, lignes, prix)
    /// sous le vrai shell, aux deux résolutions portrait. Sortie : `MAFIA_PLANCHES_SORTIE`. ⚠️ Famille « Cliche » : hors du filtre MafiaCI,
    /// lancée à la demande. Les mots de ㉑ sont CHARGÉS (FR et EN, `string_table.ts` @2ef113bb) : la pile de dev sert encore les
    /// phrases précédentes, qui contrediraient le prix affiché. Le chrome est celui du bundle SERVI (`fr` épinglé) ; pour la planche EN, ses mots sont reposés sur le catalogue chargé.
    /// </summary>
    [MafiaCleanCity.Tests.PhotoSansEntree]
    public class PlanchesMarcheCapturePlayModeTests
    {
        // Tiré à chaque run : le compte est créé par ce test (`SignUp`), personne ne s'y reconnecte. Jamais de mot de passe écrit ici (dépôt public).
        private static readonly string MotDePasse = System.Guid.NewGuid().ToString("N");
        private static readonly (int largeur, int hauteur)[] Resolutions = { (1080, 2400), (1080, 1920) };
        private static int callsignSeq;

        private static readonly string[] Quartiers =
        {
            "Les Bassins", "Quai-Nord", "Sarnes", "La Colonne", "Hautes-Marches", "Verrier", "Saint-Brand", "Le Treillis", "Marne-Basse",
            "Orsel", "Les Entrepôts", "Dépôt-Est", "Le Verre", "Place des Comptes", "La Chancellerie", "La Lisière", "Les Friches", "Pont-Gris",
        };

        private GameObject shellGo;
        private AppShell shell;
        private string dossier, urlAvant;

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

        /// <summary>Trois lignes (LOW dispersée, MODERATE, HIGH) ou aucune, et les quatre prix (ash sans montant).</summary>
        private static string Corps(bool avecLignes) =>
            "{\"payload\":{\"data\":{\"lanes\":[" + (avecLignes
                ? Ligne(3, "crick", "LOW", "6750", "8250") + "," + Ligne(12, "brindle", "MODERATE", "2500", "2500") + "," + Ligne(1, "hush", "HIGH", "3750", "3750")
                : "") + "],\"prices\":[{\"substance_type\":\"brindle\",\"price_per_gram_cents\":\"2500\"},{\"substance_type\":\"crick\",\"price_per_gram_cents\":\"7500\"}," +
            "{\"substance_type\":\"hush\",\"price_per_gram_cents\":\"3750\"},{\"substance_type\":\"ash\",\"price_per_gram_cents\":null}]}}}";

        private static string Ligne(int d, string s, string b, string min, string max) =>
            "{\"district_id\":" + d + ",\"substance_type\":\"" + s + "\",\"lane_confidence_bucket\":\"" + b +
            "\",\"price_per_gram_min_cents\":\"" + min + "\",\"price_per_gram_max_cents\":\"" + max + "\"}";

        [UnityTest]
        [Category("ClicheMarche")]
        [Timeout(600000)]
        public IEnumerator Planches_Marche_CompteNeuf_DonneesInjectees()
        {
            string sortie = System.Environment.GetEnvironmentVariable("MAFIA_PLANCHES_SORTIE");
            dossier = !string.IsNullOrWhiteSpace(sortie) ? sortie.Trim()
                : Path.Combine("Logs", "planches-marche", System.DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
            Directory.CreateDirectory(dossier);

            var auth = new AuthClient();
            string callsign = SeederSupport.SafeCallsign("marche", ref callsignSeq);
            string err = null;
            yield return auth.SignUp(callsign, MotDePasse, _ => { }, e => err = e);
            Assert.IsNull(err, $"inscription du compte neuf : {err}");

            LogAssert.ignoreFailingMessages = true;
            shellGo = new GameObject("MarcheShell");
            shell = shellGo.AddComponent<AppShell>();
            shell.SetIdentity(callsign, MotDePasse);
            float fin = Time.realtimeSinceStartup + 45f;
            while (string.IsNullOrEmpty(shell.Token) && Time.realtimeSinceStartup < fin) yield return null;
            Assert.IsFalse(string.IsNullOrEmpty(shell.Token), "le shell n'a pas ouvert de session");
            yield return CaptureSousShell.ShellConnecteOuEchoue(shell, callsign, "cliche_marche");
            yield return CaptureSousShell.AlignerLaLangueDuCompte(shell, "fr");   // compte signé par le banc
            var echecs = new List<string>();
            yield return CaptureSousShell.AttendreUnShellCalme(shell, echecs);
            Assert.IsEmpty(echecs, string.Join(" · ", echecs));

            // les mots AVANT le montage : les libellés sont bâtis une fois
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("fr", MafiaCleanCity.Operational.Tests.MarchePlayModeTests.MotsFr());
            MarcheScreenController ecran = null;
            yield return Ouvrir(e => ecran = e, Corps(false));
            yield return Photographier("m1_ardoise_nue", ecran, null, Langue.Fr);
            yield return Recharger(ecran, Corps(true));
            yield return Photographier("m2_partielle_pied_ferme", ecran, null, Langue.Fr);
            ecran.Toucher(3, "crick");
            AsserterLaLangue(ecran, "quartier", "Le prix y change d’une vente à l’autre.");
            yield return Photographier("m3_pied_ligne_dispersee", ecran, (3, "crick"), Langue.Fr);
            yield return Photographier("m4_pied_jamais_ouverte", ecran, (15, "hush"), Langue.Fr);

            // en anglais : les libellés sont bâtis une fois, l'écran est donc remonté APRÈS le catalogue
            MafiaCleanCity.I18n.I18nCatalog.ChargerPourTest("en", MafiaCleanCity.Operational.Tests.MarchePlayModeTests.MotsEn());
            shell.ReappliquerLesMotsDuChrome();   // l'injection ne lève pas `ApresChargement` : sans cela le bandeau garde son montant en « € »
            yield return Ouvrir(e => ecran = e, Corps(true));
            ecran.Toucher(3, "crick");
            AsserterLaLangue(ecran, "district", "The price there shifts from one sale to the next.");
            yield return Photographier("m5_en_pied_ligne_dispersee", ecran, (3, "crick"), Langue.En);
        }

        /// <summary>L'en-tête dit la langue, la phrase du pied dit que ce sont les mots NEUFS.</summary>
        private void AsserterLaLangue(MarcheScreenController ecran, string colonne, string phraseNeuve)
        {
            StringAssert.StartsWith(colonne, shell.ContentSlot.Find("MarcheRoot/EnTete/Quartier").GetComponent<TMPro.TextMeshProUGUI>().text, "langue de la planche");
            StringAssert.Contains(phraseNeuve, ecran.PhraseDuPied, "les mots neufs de ㉑ sont à l'écran");
        }

        /// <summary>Le geste du joueur (menu PLUS → Le marché), puis les données injectées une fois le chargement réseau du locataire fini.</summary>
        private IEnumerator Ouvrir(System.Action<MarcheScreenController> rendre, string corps)
        {
            while (shell.SurimpressionOuverte) { shell.Depiler(); yield return null; }
            shell.ActivateTab(AppShell.Tab.More);
            yield return null; yield return null;
            Button entree = null;
            foreach (Button b in shell.ContentSlot.GetComponentsInChildren<Button>(true))
                if (b.name == "MenuPlus_le_marche") entree = b;
            Assert.IsNotNull(entree, "entrée « le marché » absente du menu PLUS");
            Assert.IsTrue(ProductionClickSupport.Click(entree), "l'entrée refuse le clic");
            yield return null;
            MarcheScreenController ecran = Object.FindFirstObjectByType<MarcheScreenController>();
            Assert.IsNotNull(ecran, "le marché n'est pas monté");
            float fin = Time.realtimeSinceStartup + 30f;
            while (ecran.RendusEffectues < 1 && Time.realtimeSinceStartup < fin) yield return null;   // sinon le rendu réseau écrase l'injecté
            Assert.GreaterOrEqual(ecran.RendusEffectues, 1, "le premier chargement n'est pas revenu");
            yield return Recharger(ecran, corps);
            rendre(ecran);
        }

        private IEnumerator Recharger(MarcheScreenController ecran, string corps)
        {
            var noms = new List<DistrictDto>();
            for (int i = 0; i < Quartiers.Length; i++) noms.Add(new DistrictDto { id = i + 1, name = Quartiers[i] });
            ecran.DistrictsPourTest = noms;
            ecran.ClientPourTest.ReponsePourTest = () => (200, corps);
            yield return ecran.Charger();
            yield return null;
        }

        private IEnumerator Photographier(string nom, MarcheScreenController ecran, (int quartier, string substance)? pied, Langue langue)
        {
            foreach (BandeauEphemere b in Object.FindObjectsByType<BandeauEphemere>(FindObjectsSortMode.None)) b.Effacer();
            yield return null;
            // rappelé à chaque résolution : idempotent, sinon le second appel refermerait le pied
            System.Action poser = () =>
            {
                if (ecran.CaseOuverte == pied) return;
                if (pied == null) ecran.Toucher(ecran.CaseOuverte.Value.quartier, ecran.CaseOuverte.Value.substance);
                else ecran.Toucher(pied.Value.quartier, pied.Value.substance);
            };
            foreach ((int largeur, int hauteur) in Resolutions)
                yield return CaptureSousShell.CapturerLeShell(shell, largeur, hauteur, Path.Combine(dossier, $"{nom}_{largeur}x{hauteur}.png"), langue, false, poser);
            Debug.Log($"[PLANCHES] {nom} · état {ecran.EtatRendu} · pied {ecran.TitreDuPied}");
        }
    }
}
