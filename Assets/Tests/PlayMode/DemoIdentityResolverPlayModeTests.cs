using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using MafiaCleanCity.CityMap;

namespace MafiaCleanCity.CityMap.Tests
{
    // Surcharge d'identité de démo par éditeur (ruling user 2026-08-30 : « oui, livre-le »). Deux
    // éditeurs Unity en parallèle (un second worktree `~/project/mafia-unity-B`, branche
    // `pilote-B`) rejouent l'incident du 2026-08-21 (59/59 → 0/59, TD gouverneur "une décision
    // structurelle par session") s'ils partagent le MÊME compte de démo — voir le docstring de
    // `DemoIdentityResolver` (Assets/Scripts/CityMap/DemoIdentityResolver.cs) pour le mécanisme
    // complet.
    //
    // ⛔ NON EXÉCUTÉ (contrainte machine 2026-08-30) : un gate E2E à 5 shards tournait au moment de
    // ce lot ET l'éditeur de l'user était ouvert sur ce dossier (verrou de projet). Ces tests ne
    // touchent PAS le réseau ([Test] purs, pas [UnityTest]) donc rien n'en dépendait pour ÊTRE
    // écrits correctement — mais la consigne du contrôleur est absolue : aucun run, d'aucune sorte,
    // pendant cette session. Vérification par LECTURE seule (voir le commit de ce lot pour le détail
    // des comptes avant/après).
    //
    // RONDE 2 (revue ⊥, 2026-08-30, NOT_APPROVED 2 BLOCKING/3 IMPORTANT/7 MINOR) — MÊME CONTRAINTE
    // MACHINE, re-vérifiée : toujours aucun run possible. B1 fermé par PREUVE (oracle Python répliquant
    // exactement `ScanDirectory`/`CountLiteralOccurrences`, sur le brouillon final — voir le commit) :
    // l'instrument de la mesure et l'instrument de la garde sont désormais LE MÊME code, donc ne
    // peuvent plus diverger.
    //
    // RONDE 3 (revue ⊥ ronde 2, NOT_APPROVED 1 BLOCKING/3 IMPORTANT/4 MINOR) — MÊME CONTRAINTE
    // MACHINE, re-vérifiée avant et après : toujours aucun run possible. +268 lignes / 6 tests
    // neufs dans ce fichier (reclassification des 11 sites `SetIdentity`, garde d'ensemble sur le
    // second mécanisme de neutralisation, motifs `SigninUrl`/`SignupUrl`) — voir le commit et
    // `Tools/demo-identity-override-implementation-notes.md` § RONDE 3 pour le détail complet.
    //
    // RONDE 4 (commit de résidus après revue ⊥ ronde 3, APPROVED 0 BLOCKING/3 IMPORTANT/4 MINOR) —
    // MÊME CONTRAINTE MACHINE, re-vérifiée une 4ᵉ fois (verrou toujours tenu par l'éditeur de
    // l'user, même PID) : toujours aucun run possible. Résidus fermés ici, tous en classe et non en
    // défaut livré : épingle sur le compte PROPRE du fichier de garde (I2 — le trou d'exclusion),
    // 6ᵉ motif `allowEnvironmentOverride` (I3 — le second mécanisme qui neutralise la surcharge),
    // contrôle positif dédié pour `SignupUrl` (m4). Voir le commit et
    // `Tools/demo-identity-override-implementation-notes.md` § RONDE 4 pour le détail complet.
    //
    // ── Portée déclarée : Resolve() est de la LOGIQUE PURE (pas de réseau, pas de Unity API) — ces
    // tests l'exercent directement, indépendamment de tout compte réel. Les noms de variable
    // d'environnement utilisés ici sont FABRIQUÉS pour le test (jamais MAFIA_DEMO_IDENTIFIER /
    // MAFIA_CITYMAP_IDENTIFIER eux-mêmes) — Resolve() prend le NOM en paramètre, donc ce fichier n'a
    // besoin de toucher AUCUNE variable réellement consommée par un contrôleur de production, et ne
    // peut donc jamais corrompre l'environnement d'un autre test co-tenant du même process (leçon du
    // socle : "un contrôle positif qui écrit sur un état partagé contamine le dépôt" — ici il n'y a
    // pas d'état partagé À CONTAMINER, par construction).
    [Category("DemoIdentity")]
    public class DemoIdentityResolverResolveBehaviorTests
    {
        [Test]
        public void Resolve_NoEnvVar_ReturnsFallback_DefaultBehaviourUnchanged()
        {
            const string envVarId = "MAFIA_DEMO_IDENTITY_RESOLVER_TEST_ABSENT_ID";
            const string envVarPw = "MAFIA_DEMO_IDENTITY_RESOLVER_TEST_ABSENT_PW";
            Environment.SetEnvironmentVariable(envVarId, null);
            Environment.SetEnvironmentVariable(envVarPw, null);

            (string identifier, string password) = DemoIdentityResolver.Resolve(
                envVarId, envVarPw, "fallback@example.test", "fallback-pw");

            Assert.AreEqual("fallback@example.test", identifier,
                "§1 : aucun comportement existant ne bouge quand la variable est absente.");
            Assert.AreEqual("fallback-pw", password);
        }

        [Test]
        public void Resolve_EnvVarSet_OverridesFallback()
        {
            const string envVarId = "MAFIA_DEMO_IDENTITY_RESOLVER_TEST_SET_ID";
            const string envVarPw = "MAFIA_DEMO_IDENTITY_RESOLVER_TEST_SET_PW";
            try
            {
                Environment.SetEnvironmentVariable(envVarId, "pilote-b@example.test");
                Environment.SetEnvironmentVariable(envVarPw, "pilote-b-pw");

                (string identifier, string password) = DemoIdentityResolver.Resolve(
                    envVarId, envVarPw, "fallback@example.test", "fallback-pw");

                Assert.AreEqual("pilote-b@example.test", identifier,
                    "la variable d'environnement doit surcharger le [SerializeField] par défaut.");
                Assert.AreEqual("pilote-b-pw", password);
            }
            finally
            {
                Environment.SetEnvironmentVariable(envVarId, null);
                Environment.SetEnvironmentVariable(envVarPw, null);
            }
        }

        [Test]
        public void Resolve_EnvVarEmptyString_FallsBack_NeverSendsEmptyToBack()
        {
            const string envVarId = "MAFIA_DEMO_IDENTITY_RESOLVER_TEST_EMPTY_ID";
            const string envVarPwUnset = "MAFIA_DEMO_IDENTITY_RESOLVER_TEST_EMPTY_PW_UNSET";
            try
            {
                Environment.SetEnvironmentVariable(envVarId, string.Empty);

                (string identifier, string password) = DemoIdentityResolver.Resolve(
                    envVarId, envVarPwUnset, "fallback@example.test", "fallback-pw");

                Assert.AreEqual("fallback@example.test", identifier,
                    "une variable VIDÉE explicitement ne doit jamais produire un identifiant vide " +
                    "envoyé au back (Environment.GetEnvironmentVariable rend aussi bien null pour " +
                    "\"absente\" que pour \"vide\" — les deux retombent sur le fallback).");
                Assert.AreEqual("fallback-pw", password);
            }
            finally
            {
                Environment.SetEnvironmentVariable(envVarId, null);
            }
        }

        [Test]
        public void Resolve_EnvVarWhitespaceOnly_FallsBack()
        {
            // Revue ⊥ m6 : durci de IsNullOrEmpty à IsNullOrWhiteSpace — une variable réduite à des
            // espaces (fin de ligne oubliée dans un script de lancement, par ex.) doit retomber sur
            // le fallback plutôt que de partir au back telle quelle.
            const string envVarId = "MAFIA_DEMO_IDENTITY_RESOLVER_TEST_WHITESPACE_ID";
            const string envVarPwUnset = "MAFIA_DEMO_IDENTITY_RESOLVER_TEST_WHITESPACE_PW_UNSET";
            try
            {
                Environment.SetEnvironmentVariable(envVarId, "   ");

                (string identifier, string password) = DemoIdentityResolver.Resolve(
                    envVarId, envVarPwUnset, "fallback@example.test", "fallback-pw");

                Assert.AreEqual("fallback@example.test", identifier,
                    "une variable réduite à des espaces doit retomber sur le fallback, comme une " +
                    "variable absente ou vide.");
            }
            finally
            {
                Environment.SetEnvironmentVariable(envVarId, null);
            }
        }

        [Test]
        public void Resolve_ExplicitOverrideDisallowed_IgnoresEnvVar_FallbackWins()
        {
            // Revue ⊥ B2 : allowEnvironmentOverride=false est le rang 1 de la précédence (appel
            // EXPLICITE) — la variable d'environnement, même POSÉE, doit être ignorée.
            const string envVarId = "MAFIA_DEMO_IDENTITY_RESOLVER_TEST_EXPLICIT_ID";
            const string envVarPw = "MAFIA_DEMO_IDENTITY_RESOLVER_TEST_EXPLICIT_PW";
            try
            {
                Environment.SetEnvironmentVariable(envVarId, "should-never-win@example.test");
                Environment.SetEnvironmentVariable(envVarPw, "should-never-win-pw");

                (string identifier, string password) = DemoIdentityResolver.Resolve(
                    envVarId, envVarPw, "explicit@example.test", "explicit-pw",
                    allowEnvironmentOverride: false);

                Assert.AreEqual("explicit@example.test", identifier,
                    "un appel explicite (allowEnvironmentOverride: false) doit BATTRE une variable " +
                    "d'environnement posée — c'est exactement le défaut que B2 corrige.");
                Assert.AreEqual("explicit-pw", password);
            }
            finally
            {
                Environment.SetEnvironmentVariable(envVarId, null);
                Environment.SetEnvironmentVariable(envVarPw, null);
            }
        }

        [Test]
        public void OperationalAndCityMap_EnvVarNames_AreAllFourDistinct()
        {
            // Anti-collision : les DEUX identités (§ du design) ne doivent JAMAIS partager un nom de
            // variable — sinon surcharger l'une surchargerait l'autre par accident, et un éditeur qui
            // voulait ne décaler QUE l'identité operational déciderait aussi pour citymap.
            var names = new[]
            {
                DemoIdentityResolver.OperationalIdentifierEnvVar,
                DemoIdentityResolver.OperationalPasswordEnvVar,
                DemoIdentityResolver.CityMapIdentifierEnvVar,
                DemoIdentityResolver.CityMapPasswordEnvVar,
            };
            Assert.AreEqual(4, names.Distinct().Count(),
                "les 4 noms de variable d'environnement doivent être deux à deux distincts.");
        }
    }

    // ── LA GARDE D'ENSEMBLE ──────────────────────────────────────────────────────────────────────
    //
    // Mécanisme : DEUX motifs de balayage, chacun un point IMMÉDIATEMENT suivi du nom d'une méthode
    // d'INSTANCE d'`AuthClient` qui rend un jeton exploitable — `.SignIn(` et `.SignUp(` — quel que
    // soit le nom du receveur (`auth`, `this.auth`, `_auth`, `authClient`, …) :
    // Scan_DetectsAliasedReceiverForms le prouve sur 4 formes pour `.SignIn(`. Chaque motif exclut
    // structurellement les deux formes qui ne sont PAS le vrai appel réseau : la DÉCLARATION
    // (`public IEnumerator SignIn(...`/`SignUp(...`, précédée d'un espace, jamais d'un point) et le
    // nom de la méthode-résolveur elle-même, délibérément appelée `ResolveAndSignIn` et non
    // `SignIn` — un homonyme se serait inclus lui-même dans son propre motif (voir le docstring de
    // `DemoIdentityResolver`).
    //
    // RONDE 2 (revue ⊥, 2026-08-30) — `.SignUp(` est un AJOUT : `AuthClient.SignUp` (W3.U1 C2/C3)
    // rend lui aussi un `access_token` exploitable depuis `/v1/auth/signup`, et le motif `.SignIn(`
    // seul ne l'aurait jamais vu — un contrôleur de production qui l'appellerait directement
    // contournerait intégralement ce résolveur sans jamais écrire `.SignIn(`. Mesuré 2026-08-30 :
    // 0 occurrence sous `Assets/Scripts` aujourd'hui (la porte est ouverte, personne ne l'a
    // franchie) — la garde ferme la porte AVANT qu'elle ne serve, jamais après.
    //
    // Mesuré 2026-08-30 (oracle Python répliquant CE scanner EXACTEMENT — texte brut, sous-chaîne
    // littérale, aucune regex, portée Assets/Scripts) :
    //   `.SignIn(` — AVANT ce lot : 9 fichiers/9 occurrences (AppShell.cs + CityMapController.cs +
    //   les 7 contrôleurs Operational/*), chacun appelant `auth.SignIn(demoIdentifier, demoPassword,
    //   ...)` en dur, SANS lire l'environnement. APRÈS : 1 fichier/1 occurrence
    //   (CityMap/DemoIdentityResolver.cs, la seule ligne autorisée), et les 9 anciens sites appellent
    //   désormais `DemoIdentityResolver.ResolveAndSignIn(...)`.
    //   `.SignUp(` — AVANT et APRÈS ce lot : 0 fichier/0 occurrence sous Assets/Scripts (allowlist
    //   vide, délibérément — voir Scan_SignUpCalls_NeverOccurOutsideTests_ScopedToAssetsScripts).
    // Un `git diff --stat` du lot confirme le compte `.SignIn(`.
    [Category("DemoIdentity")]
    public class DemoIdentityResolverGuardPlayModeTests
    {
        private const string RealNetworkSignInAccess = ".SignIn(";
        private const string RealNetworkSignUpAccess = ".SignUp(";

        public readonly struct ScanResult
        {
            public readonly int TotalOccurrences;
            public readonly HashSet<string> FilesWithHits; // chemins relatifs, '/'

            /// <summary>⛔ LE DÉNOMINATEUR — nombre de fichiers .cs RÉELLEMENT LUS par le balayage.
            /// Sans lui, « 0 violation » est indiscernable de « 0 fichier regardé » : corriger le
            /// défaut qu'une garde surveille peut VIDER sa population, et le compte reste flatteur.
            /// La forme qui mord énonce « 0 sur N EXAMINÉS », jamais « 0 sur N fichiers ».</summary>
            public readonly int FilesExamined;

            public ScanResult(int total, HashSet<string> files, int filesExamined)
            {
                TotalOccurrences = total;
                FilesWithHits = files;
                FilesExamined = filesExamined;
            }
        }

        /// <summary>Compte les occurrences LITTÉRALES de <paramref name="literal"/> dans un texte —
        /// un décompte de sous-chaîne, jamais une regex à alternance (le socle : une alternance nue
        /// matche littéralement sur le proxy de mesure de ce dépôt et rend un zéro silencieux ; ici
        /// chaque appel ne porte qu'UN SEUL motif, donc `IndexOf` en boucle est à la fois suffisant
        /// et sans ce risque). UNE SEULE implémentation pour les DEUX motifs (`.SignIn(`/`.SignUp(`)
        /// — jamais deux fonctions de comptage qui pourraient diverger entre elles.</summary>
        private static int CountLiteralOccurrences(string text, string literal)
        {
            if (string.IsNullOrEmpty(text)) return 0;
            int count = 0, idx = 0;
            while ((idx = text.IndexOf(literal, idx, StringComparison.Ordinal)) != -1)
            {
                count++;
                idx += literal.Length;
            }
            return count;
        }

        private static int CountRealNetworkSignInAccess(string text) =>
            CountLiteralOccurrences(text, RealNetworkSignInAccess);

        private static int CountRealNetworkSignUpAccess(string text) =>
            CountLiteralOccurrences(text, RealNetworkSignUpAccess);

        /// <summary>Balaie récursivement tous les .cs sous `rootDirectory` et retourne le compte
        /// total + l'ensemble des fichiers touchés (chemin relatif à `rootDirectory`, séparateurs
        /// '/') pour le motif donné. UNE SEULE implémentation, utilisée à la fois par la mesure
        /// réelle (Assets/Scripts) et par le contrôle positif (répertoire temporaire fabriqué), pour
        /// les DEUX motifs — jamais deux chemins de calcul qui pourraient diverger entre eux
        /// (précédent maison : ChromeTabAccentAllowlistPlayModeTests.ScanDirectory).</summary>
        private static ScanResult ScanDirectory(string rootDirectory, string literal)
        {
            int total = 0;
            var files = new HashSet<string>();
            if (!Directory.Exists(rootDirectory)) return new ScanResult(0, files, 0);

            int examined = 0;
            foreach (string path in Directory.GetFiles(rootDirectory, "*.cs", SearchOption.AllDirectories))
            {
                examined++;
                int hits = CountLiteralOccurrences(File.ReadAllText(path), literal);
                if (hits <= 0) continue;
                total += hits;
                string rel = path.Substring(rootDirectory.Length)
                    .TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                    .Replace('\\', '/');
                files.Add(rel);
            }
            return new ScanResult(total, files, examined);
        }

        /// <summary>Comme <see cref="ScanDirectory"/>, MOINS un fichier (chemin relatif à
        /// <paramref name="rootDirectory"/>, mêmes séparateurs '/' que <see cref="ScanResult"/>).
        /// Nécessaire au SEUL motif de ce fichier dont la portée RÉELLE recouvre `Assets/Tests` tout
        /// entier (`.SetIdentity(`, ci-dessous — contrairement à `.SignIn(`/`.SignUp(`, scopés à
        /// `Assets/Scripts`) : les `[TestCase]` et fichiers fabriqués de CE fichier FABRIQUENT le
        /// motif pour prouver que le scanner le détecte (Scan_DetectsExplicitOverrideAliasedReceiverForms,
        /// Scan_NewExplicitOverrideSite_…) — sans cette exclusion, ce fichier se compterait
        /// LUI-MÊME, exactement le piège de citation du socle, version code plutôt que docstring.
        /// Portée volontairement étroite : exclut UN fichier nommé, jamais un répertoire entier —
        /// une vraie invocation de production écrite ailleurs sous Assets/Tests reste vue.</summary>
        private static ScanResult ScanDirectoryExcludingFile(string rootDirectory, string literal, string excludeRelativePath)
        {
            ScanResult raw = ScanDirectory(rootDirectory, literal);
            if (!raw.FilesWithHits.Contains(excludeRelativePath)) return raw;

            string excludedFullPath = Path.Combine(rootDirectory,
                excludeRelativePath.Replace('/', Path.DirectorySeparatorChar));
            int excludedHits = CountLiteralOccurrences(File.ReadAllText(excludedFullPath), literal);
            var files = new HashSet<string>(raw.FilesWithHits);
            files.Remove(excludeRelativePath);
            return new ScanResult(raw.TotalOccurrences - excludedHits, files, raw.FilesExamined);
        }

        // ── Robustesse à l'ALIAS du receveur — le motif vise la PROPRIÉTÉ (un appel réseau, quel
        // que soit le nom de la variable qui le porte), pas la tournure vue une seule fois dans le
        // code d'aujourd'hui. Les 9 sites mesurés utilisaient tous `auth`, mais un futur appelant
        // pourrait écrire `this.auth`, `_auth` (convention champ privé) ou renommer la variable —
        // les 4 formes ci-dessous doivent TOUTES compter exactement 1.

        [TestCase("yield return auth.SignIn(demoIdentifier, demoPassword, t => token = t, e => err = e);",
            TestName = "Forme (i) — variable locale nommée `auth`")]
        [TestCase("yield return this.auth.SignIn(demoIdentifier, demoPassword, t => token = t, e => err = e);",
            TestName = "Forme (ii) — accès explicite `this.auth`")]
        [TestCase("yield return _auth.SignIn(demoIdentifier, demoPassword, t => token = t, e => err = e);",
            TestName = "Forme (iii) — convention de champ privé `_auth`")]
        [TestCase("yield return authClient.SignIn(demoIdentifier, demoPassword, t => token = t, e => err = e);",
            TestName = "Forme (iv) — variable renommée `authClient`")]
        public void Scan_DetectsAliasedReceiverForms(string sourceLine)
        {
            Assert.AreEqual(1, CountRealNetworkSignInAccess(sourceLine),
                $"la forme '{sourceLine}' aurait dû être détectée exactement une fois — le motif " +
                "vise le POINT-D'ACCÈS (`.SignIn(`), indépendant du nom du receveur.");
        }

        [Test]
        public void Scan_ResolverEntryPointItself_IsNotMistakenForTheGuardedAccess()
        {
            // Contrôle NÉGATIF : le point d'entrée du résolveur s'appelle délibérément
            // `ResolveAndSignIn`, PAS `SignIn` — un homonyme se serait inclus dans son propre motif
            // et aurait rendu la garde inexploitable (elle n'aurait jamais pu distinguer "j'APPELLE
            // le résolveur" de "je CONTOURNE le résolveur").
            string callSite = "yield return DemoIdentityResolver.ResolveAndSignIn(auth, " +
                "DemoIdentityResolver.OperationalIdentifierEnvVar, DemoIdentityResolver.OperationalPasswordEnvVar, " +
                "demoIdentifier, demoPassword, t => token = t, e => err = e);";
            Assert.AreEqual(0, CountRealNetworkSignInAccess(callSite),
                "un appel AU résolveur ne doit JAMAIS compter comme un contournement du résolveur.");
        }

        [Test]
        public void Scan_DeclarationSite_IsNotMistakenForACall()
        {
            // Contrôle NÉGATIF : la déclaration de la méthode dans AuthClient.cs — un espace précède
            // `SignIn`, jamais un point — ne doit pas compter.
            string declaration = "public IEnumerator SignIn(string identifier, string password,";
            Assert.AreEqual(0, CountRealNetworkSignInAccess(declaration),
                "une DÉCLARATION de méthode n'est pas un APPEL — le motif ne doit pas la compter.");
        }

        // ── Même trio (alias / résolveur / déclaration) pour `.SignUp(` — ronde 2, revue ⊥ : « deux
        // formulations du même faux ⇒ deux motifs, avec un contrôle positif prouvant que le second
        // attrape sa forme ».

        [TestCase("yield return auth.SignUp(callsign, password, t => token = t, e => err = e);",
            TestName = "SignUp forme (i) — variable locale nommée `auth`")]
        [TestCase("yield return this.auth.SignUp(callsign, password, t => token = t, e => err = e);",
            TestName = "SignUp forme (ii) — accès explicite `this.auth`")]
        [TestCase("yield return _auth.SignUp(callsign, password, t => token = t, e => err = e);",
            TestName = "SignUp forme (iii) — convention de champ privé `_auth`")]
        [TestCase("yield return authClient.SignUp(callsign, password, t => token = t, e => err = e);",
            TestName = "SignUp forme (iv) — variable renommée `authClient`")]
        public void Scan_DetectsSignUpAliasedReceiverForms(string sourceLine)
        {
            Assert.AreEqual(1, CountRealNetworkSignUpAccess(sourceLine),
                $"la forme '{sourceLine}' aurait dû être détectée exactement une fois — le motif " +
                "vise le POINT-D'ACCÈS (`.SignUp(`), indépendant du nom du receveur.");
        }

        [Test]
        public void Scan_SignUpDeclarationSite_IsNotMistakenForACall()
        {
            // Contrôle NÉGATIF : la déclaration de la méthode dans AuthClient.cs — un espace précède
            // `SignUp`, jamais un point — ne doit pas compter.
            string declaration = "public IEnumerator SignUp(string callsign, string password,";
            Assert.AreEqual(0, CountRealNetworkSignUpAccess(declaration),
                "une DÉCLARATION de méthode n'est pas un APPEL — le motif ne doit pas la compter.");
        }

        // ── Contrôle positif obligatoire — sur un répertoire FABRIQUÉ, jamais sur Assets/Scripts
        // réel : la preuve que le mécanisme peut rougir/reverdir ne doit pas dépendre de, ni
        // polluer, l'arbre source livré (mode léger — aucune écriture dans Assets/).

        [Test]
        public void Scan_NewCallOutsideResolver_BreaksTheSet_ThenRemovalRestoresIt()
        {
            string tempDir = Path.Combine(Path.GetTempPath(), $"demo_identity_guard_scan_{Guid.NewGuid():N}");
            Directory.CreateDirectory(tempDir);
            try
            {
                string resolverFile = Path.Combine(tempDir, "DemoIdentityResolver.cs");
                File.WriteAllText(resolverFile,
                    "yield return auth.SignIn(identifier, password, onSuccess, onError);\n");

                ScanResult baseline = ScanDirectory(tempDir, RealNetworkSignInAccess);
                Assert.AreEqual(1, baseline.TotalOccurrences);
                CollectionAssert.AreEquivalent(new[] { "DemoIdentityResolver.cs" }, baseline.FilesWithHits);

                // Appel réseau NEUF, HORS résolveur — c'est précisément ce que le détecteur doit
                // attraper (un 10ᵉ contrôleur qui contournerait ResolveAndSignIn demain).
                string rogueFile = Path.Combine(tempDir, "RogueController.cs");
                File.WriteAllText(rogueFile,
                    "yield return auth.SignIn(demoIdentifier, demoPassword, t => token = t, e => err = e); " +
                    "// contournement non allowlisté\n");

                ScanResult withRogue = ScanDirectory(tempDir, RealNetworkSignInAccess);
                Assert.AreEqual(2, withRogue.TotalOccurrences,
                    "l'appel neuf hors résolveur aurait dû être compté (rouge attendu sur l'égalité " +
                    "d'ensembles de la mesure réelle).");
                CollectionAssert.AreNotEquivalent(baseline.FilesWithHits.ToList(), withRogue.FilesWithHits.ToList(),
                    "l'ensemble des fichiers porteurs doit changer quand un appel neuf apparaît — " +
                    "sinon l'assertion d'égalité d'ensembles ne rougirait jamais.");

                // Retrait — reverdit EXACTEMENT à la baseline (même total, même ensemble).
                File.Delete(rogueFile);
                ScanResult afterRemoval = ScanDirectory(tempDir, RealNetworkSignInAccess);
                Assert.AreEqual(baseline.TotalOccurrences, afterRemoval.TotalOccurrences);
                CollectionAssert.AreEquivalent(baseline.FilesWithHits, afterRemoval.FilesWithHits);
            }
            finally
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }

        [Test]
        public void Scan_NewSignUpCallOutsideResolver_IsDetected()
        {
            // Contrôle positif dédié à `.SignUp(` (ronde 2, revue ⊥) : sur un répertoire vide, un
            // SEUL appel `.SignUp(` HORS résolveur doit être détecté — la preuve que le second motif
            // n'est pas un no-op qui rendrait la garde verte à travers exactement le contournement
            // qu'elle prétend fermer (monde dégénéré n°1 de la revue).
            string tempDir = Path.Combine(Path.GetTempPath(), $"demo_identity_guard_signup_{Guid.NewGuid():N}");
            Directory.CreateDirectory(tempDir);
            try
            {
                ScanResult empty = ScanDirectory(tempDir, RealNetworkSignUpAccess);
                Assert.AreEqual(0, empty.TotalOccurrences, "un répertoire vide ne doit rien compter.");

                string rogueFile = Path.Combine(tempDir, "RogueSignupController.cs");
                File.WriteAllText(rogueFile,
                    "yield return auth.SignUp(callsign, password, t => token = t, e => err = e); " +
                    "// contournement total du résolveur, sans passer par le sign-in normal\n");

                ScanResult withRogue = ScanDirectory(tempDir, RealNetworkSignUpAccess);
                Assert.AreEqual(1, withRogue.TotalOccurrences,
                    "un appel `.SignUp(` neuf, hors résolveur, doit être détecté — c'est exactement " +
                    "le contournement que le motif `.SignIn(` seul ne peut pas voir.");
                CollectionAssert.AreEquivalent(new[] { "RogueSignupController.cs" }, withRogue.FilesWithHits);
            }
            finally
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }

        // ── La mesure réelle — Assets/Scripts, allowlist figée à UN SEUL fichier autorisé pour
        // `.SignIn(`, et VIDE pour `.SignUp(` (aucun appelant de production ne doit jamais l'utiliser
        // directement — le seul chemin de production vers un jeton est `ResolveAndSignIn`).

        // Portée déclarée : Assets/Scripts UNIQUEMENT (pas Assets/Tests — un test PEUT signer
        // directement via AuthClient/SessionClient pour ses propres besoins de fixture, ce n'est pas
        // le chemin de production que cette garde protège).
        private static readonly HashSet<string> ExpectedRealNetworkSignInSites = new HashSet<string>
        {
            "CityMap/DemoIdentityResolver.cs",
        };

        [Test]
        public void RealNetworkSignInCalls_LiveOnlyInsideTheResolver_ScopedToAssetsScripts()
        {
            // Anti-vacuité : l'allowlist elle-même n'est pas vide.
            Assert.IsNotEmpty(ExpectedRealNetworkSignInSites);

            string scriptsRoot = Path.Combine(Application.dataPath, "Scripts");
            Assert.IsTrue(Directory.Exists(scriptsRoot), $"Assets/Scripts introuvable à {scriptsRoot}");

            ScanResult scan = ScanDirectory(scriptsRoot, RealNetworkSignInAccess);

            Assert.AreEqual(ExpectedRealNetworkSignInSites.Count, scan.TotalOccurrences,
                $"attendu {ExpectedRealNetworkSignInSites.Count} appel(s) réseau réel(s) " +
                $"(`.SignIn(`), trouvé {scan.TotalOccurrences} — DEUX causes possibles (m3, revue ⊥ " +
                "ronde 2, ne pas se précipiter sur la première) : (a) un appelant a contourné " +
                "DemoIdentityResolver.ResolveAndSignIn sans mettre à jour cette allowlist, ou (b) un " +
                "COMMENTAIRE/docstring cite le motif `.SignIn(` littéralement quelque part sous " +
                "Assets/Scripts (c'est la cause RÉELLE de la dernière fois que cette garde a rougi — " +
                "voir B1, ronde 2) — élargir l'allowlist ne corrige QUE (a) et certifierait (b).");
            CollectionAssert.AreEquivalent(ExpectedRealNetworkSignInSites, scan.FilesWithHits,
                "l'ENSEMBLE des fichiers appelant `.SignIn(` directement a divergé de l'allowlist " +
                "déclarée — soit un nouveau contournement, soit le résolveur a été déplacé/renommé " +
                "sans mettre à jour cette liste.");
        }

        [Test]
        public void RealNetworkSignUpCalls_NeverOccurOutsideTests_ScopedToAssetsScripts()
        {
            // Ronde 2 (revue ⊥, monde dégénéré n°1) : `AuthClient.SignUp` rend AUSSI un jeton
            // exploitable — aucun appelant de production ne doit jamais l'utiliser DIRECTEMENT.
            // L'allowlist attendue est VIDE (contrairement à `.SignIn(`) : ce n'est pas encore un
            // patron autorisé quelque part dans Assets/Scripts, seulement dans Assets/Tests (hors
            // portée de cette garde, comme pour `.SignIn(`).
            string scriptsRoot = Path.Combine(Application.dataPath, "Scripts");
            Assert.IsTrue(Directory.Exists(scriptsRoot), $"Assets/Scripts introuvable à {scriptsRoot}");

            ScanResult scan = ScanDirectory(scriptsRoot, RealNetworkSignUpAccess);

            Assert.AreEqual(0, scan.TotalOccurrences,
                $"attendu 0 appel réseau réel (`.SignUp(`) sous Assets/Scripts, trouvé " +
                $"{scan.TotalOccurrences} — un appelant de production a contourné le résolveur via " +
                "SignUp directement (voir Scan_NewSignUpCallOutsideResolver_IsDetected pour la " +
                "preuve que ce motif SAIT détecter ce cas — ce zéro n'est donc pas un zéro aveugle).");
            CollectionAssert.IsEmpty(scan.FilesWithHits);
        }

        // ── RONDE 3 (revue ⊥ ronde 1 m4 puis ronde 2 m4 — 3ᵉ motif du monde dégénéré n°3) ───────
        //
        // `.SignIn(`/`.SignUp(` visent le POINT D'ACCÈS réseau ; ils ne voient pas un appelant qui
        // construit sa PROPRE requête vers `auth.SigninUrl`/`auth.SignupUrl` (les deux propriétés
        // sont PUBLIQUES, `AuthClient.cs:19-20`) — `new UnityWebRequest(auth.SigninUrl, …)`
        // obtiendrait un jeton sans jamais écrire `.SignIn(`/`.SignUp(`, invisible aux deux gardes
        // ci-dessus. Mesuré 2026-08-30 (oracle Python, substring littérale, portée Assets/Scripts) :
        // `SigninUrl` = 3/3 dans `CityMap/AuthClient.cs` (déclaration + son propre usage interne),
        // `SignupUrl` = 3/3, idem — 0 lecteur externe aujourd'hui : la porte est ouverte, personne ne
        // l'a franchie. Ce motif la ferme AVANT qu'elle ne serve, même patron que `.SignUp(` (m4).
        private const string SigninUrlToken = "SigninUrl";
        private const string SignupUrlToken = "SignupUrl";

        private static readonly HashSet<string> ExpectedDirectUrlAccessSites = new HashSet<string>
        {
            "CityMap/AuthClient.cs",
        };

        [TestCase(SigninUrlToken, TestName = "Scan_NewDirectUrlAccessSite_IsDetected — SigninUrl")]
        [TestCase(SignupUrlToken, TestName = "Scan_NewDirectUrlAccessSite_IsDetected — SignupUrl")]
        public void Scan_NewDirectUrlAccessSite_IsDetected(string token)
        {
            // Contrôle positif — répertoire FABRIQUÉ, jamais Assets/Scripts réel. RONDE 4 (revue ⊥
            // ronde 3, m4) : paramétré sur les DEUX tokens — seul `SigninUrl` avait jusqu'ici un
            // contrôle positif dédié, l'asymétrie avec `SignupUrl` n'était dite nulle part (le motif
            // `SignupUrl` n'était pas FAUX pour autant : il rend 3 sur l'arbre réel et partage le
            // même `ScanDirectory` déjà contrôlé par ce test — c'est sa preuve DÉDIÉE qui manquait).
            string tempDir = Path.Combine(Path.GetTempPath(), $"demo_identity_url_scan_{Guid.NewGuid():N}");
            Directory.CreateDirectory(tempDir);
            try
            {
                ScanResult empty = ScanDirectory(tempDir, token);
                Assert.AreEqual(0, empty.TotalOccurrences, "un répertoire vide ne doit rien compter.");

                string rogueFile = Path.Combine(tempDir, "RogueUrlController.cs");
                File.WriteAllText(rogueFile,
                    $"using (var req = new UnityWebRequest(auth.{token}, UnityWebRequest.kHttpVerbPOST)) " +
                    "{ /* contourne le résolveur entièrement */ }\n");

                ScanResult withRogue = ScanDirectory(tempDir, token);
                Assert.AreEqual(1, withRogue.TotalOccurrences,
                    $"un accès direct à `{token}` HORS AuthClient.cs doit être détecté — c'est " +
                    "exactement le contournement que les motifs réseau seuls ne peuvent pas voir.");
                CollectionAssert.AreEquivalent(new[] { "RogueUrlController.cs" }, withRogue.FilesWithHits);
            }
            finally
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }

        [Test]
        public void DirectUrlAccess_NeverOccursOutsideAuthClient_ScopedToAssetsScripts()
        {
            Assert.IsNotEmpty(ExpectedDirectUrlAccessSites);

            string scriptsRoot = Path.Combine(Application.dataPath, "Scripts");
            Assert.IsTrue(Directory.Exists(scriptsRoot), $"Assets/Scripts introuvable à {scriptsRoot}");

            foreach (string token in new[] { SigninUrlToken, SignupUrlToken })
            {
                ScanResult scan = ScanDirectory(scriptsRoot, token);
                CollectionAssert.AreEquivalent(ExpectedDirectUrlAccessSites, scan.FilesWithHits,
                    $"l'ENSEMBLE des fichiers référençant `{token}` a divergé de l'allowlist déclarée " +
                    "— un appelant construit sa propre requête vers cette URL sans passer par " +
                    "`.SignIn(`/`.SignUp(`, invisible aux deux gardes précédentes (m4).");
            }
        }

        // ── RONDE 3 (revue ⊥ ronde 2, I3 — « le monde dégénéré NEUF ») ──────────────────────────
        //
        // Les DEUX gardes ci-dessus pincent QUI atteint le réseau. Elles ne pincent PAS qui rend la
        // surcharge d'environnement INERTE pour un shell donné — un site qui appelle `SetIdentity`
        // (ou passe `allowEnvironmentOverride: false`) écrit zéro `.SignIn(`/`.SignUp(` HORS
        // résolveur : les deux gardes ci-dessus restent VERTES pendant que la surcharge ne mord
        // plus pour ce shell. C'est le mécanisme exact qui a fait entrer
        // `AccueilPanneauxGeometriePhotoPlayModeTests.cs:341` dans l'ensemble « désactive la
        // surcharge » SANS que personne s'en aperçoive (l'appel y était un NO-OP octet pour octet
        // AVANT B2 — fermé en ronde 3 en le retirant, voir le fichier).
        //
        // Motif : `.SetIdentity(` — même convention que `.SignIn(`/`.SignUp(` (un point IMMÉDIATEMENT
        // suivi du nom de la méthode ⇒ exclut structurellement la DÉCLARATION `public void
        // SetIdentity(string identifier, string password)` dans AppShell.cs, précédée d'un espace,
        // jamais d'un point). Portée : `Assets/Tests` — c'est là que vivent TOUS les appels
        // (`AppShell.SetIdentity` n'est invoqué par AUCUN contrôleur de production ; seule sa
        // DÉCLARATION vit sous `Assets/Scripts`, hors de la portée de cette garde, comme pour
        // `.SignIn(`/`.SignUp(`).
        private const string ExplicitIdentityOverride = ".SetIdentity(";

        private static int CountExplicitIdentityOverride(string text) =>
            CountLiteralOccurrences(text, ExplicitIdentityOverride);

        [Test]
        public void Scan_DeclarationSite_IsNotMistakenForAnExplicitOverrideCall()
        {
            // Contrôle NÉGATIF : la déclaration dans AppShell.cs — un espace précède `SetIdentity`,
            // jamais un point — ne doit pas compter.
            string declaration = "public void SetIdentity(string identifier, string password)";
            Assert.AreEqual(0, CountExplicitIdentityOverride(declaration),
                "une DÉCLARATION de méthode n'est pas un APPEL — le motif ne doit pas la compter.");
        }

        [TestCase("s.SetIdentity(\"citymap_demo@example.test\", \"citymap-demo-pw\");",
            TestName = "SetIdentity forme (i) — variable locale nommée `s`")]
        [TestCase("shell.SetIdentity(callsign, password);",
            TestName = "SetIdentity forme (ii) — variable locale nommée `shell`")]
        [TestCase("shellA.SetIdentity(citymapIdentifier, citymapPassword);",
            TestName = "SetIdentity forme (iii) — variable renommée `shellA`")]
        public void Scan_DetectsExplicitOverrideAliasedReceiverForms(string sourceLine)
        {
            Assert.AreEqual(1, CountExplicitIdentityOverride(sourceLine),
                $"la forme '{sourceLine}' aurait dû être détectée exactement une fois — le motif " +
                "vise le POINT-D'ACCÈS (`.SetIdentity(`), indépendant du nom du receveur.");
        }

        [Test]
        public void Scan_NewExplicitOverrideSite_BreaksTheSet_ThenRemovalRestoresIt()
        {
            // Contrôle positif — sur un répertoire FABRIQUÉ, jamais sur Assets/Tests réel (même
            // rationale que Scan_NewCallOutsideResolver_BreaksTheSet_ThenRemovalRestoresIt).
            string tempDir = Path.Combine(Path.GetTempPath(), $"demo_identity_override_scan_{Guid.NewGuid():N}");
            Directory.CreateDirectory(tempDir);
            try
            {
                string reviewedFile = Path.Combine(tempDir, "ReviewedTest.cs");
                File.WriteAllText(reviewedFile, "shell.SetIdentity(callsign, password);\n");

                ScanResult baseline = ScanDirectory(tempDir, ExplicitIdentityOverride);
                Assert.AreEqual(1, baseline.TotalOccurrences);
                CollectionAssert.AreEquivalent(new[] { "ReviewedTest.cs" }, baseline.FilesWithHits);

                // Site NEUF, NON REVU — précisément ce que la garde d'ensemble doit attraper : un
                // futur test qui pose une identité en dur (ou un no-op comme Accueil:341 hier) sans
                // passer par cette allowlist.
                string newFile = Path.Combine(tempDir, "NewUnreviewedTest.cs");
                File.WriteAllText(newFile, "shell.SetIdentity(\"some@example.test\", \"pw\"); // pas encore revu\n");

                ScanResult withNew = ScanDirectory(tempDir, ExplicitIdentityOverride);
                Assert.AreEqual(2, withNew.TotalOccurrences,
                    "le site neuf aurait dû être compté (rouge attendu sur l'égalité d'ensembles de " +
                    "la mesure réelle).");
                CollectionAssert.AreNotEquivalent(baseline.FilesWithHits.ToList(), withNew.FilesWithHits.ToList(),
                    "l'ensemble des fichiers porteurs doit changer quand un site neuf apparaît — " +
                    "sinon l'assertion d'égalité d'ensembles ne rougirait jamais.");

                File.Delete(newFile);
                ScanResult afterRemoval = ScanDirectory(tempDir, ExplicitIdentityOverride);
                Assert.AreEqual(baseline.TotalOccurrences, afterRemoval.TotalOccurrences);
                CollectionAssert.AreEquivalent(baseline.FilesWithHits, afterRemoval.FilesWithHits);
            }
            finally
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }

        // Population RÉELLE, remesurée après la convergence des captures du 2026-09-04 : 6 appels
        // `.SetIdentity(` répartis sur 4 fichiers, classés un par un (jamais seulement comptés) :
        //   A — identité délibérément INVALIDE (l'échec voulu doit survivre à tout environnement) :
        //       CharpenteOuvertureSessionOverlayPlayModeTests.cs (1), NavigationPlayModeTests.cs (1,
        //       NavF3).
        //   B — compte de démo PARTAGÉ "citymap_demo", désormais résolu via
        //       `DemoIdentityResolver.Resolve(CityMapIdentifierEnvVar, CityMapPasswordEnvVar, …)`
        //       AVANT l'appel explicite (ronde 3 — le littéral ne reste qu'un fallback, décalable
        //       par un second éditeur) : NavigationPlayModeTests.cs (1, MountShellAtCityTab, fan-out
        //       5 [UnityTest]), AppShellPlayModeTests.cs (2, shells A et B du même test).
        //   C — compte FRAIS créé par le test lui-même (signup, jetable, zéro risque de collision) :
        //       HudPlayModeTests.cs (1), CoffrePlayModeTests.cs (1, K2 — ajouté le 2026-09-23 : ce test fait une VRAIE
        //       sortie, qu'il ne doit jamais faire au compte de démo partagé), ParcoursJoueurNeufCapturePlayModeTests.cs (1,
        //       ClicheParcours — ajouté le 2026-09-26 : la passe UX photographie un JOUEUR NEUF ; le compte de démo et le compte
        //       de capture sont riches, et c'est précisément ce que ces planches ne doivent pas montrer).
        //       PlanchesParEcranCapturePlayModeTests.cs (1, P0/P1 — ajouté le 2026-11-11, chunk 3c b56d837e : le compte est
        //       INSCRIT par le test (`auth.SignUp`, SafeCallsign) juste avant `shell.SetIdentity` ; classe C, jamais le compte de démo).
        //       EntreesL1CapturePlayModeTests.cs (1, l.72 — ajouté le 2026-11-11, eebf0b71 L1 : `auth.SignUp` d'un SafeCallsign
        //       « entrees » juste avant ; classe C).
        //   D — compte JETABLE préparé HORS du test, nommé par l'environnement (tri de la suite, 12/11) :
        //       PlanchesParEcranCapturePlayModeTests.cs (2ᵉ site, l.237 `OuvrirSous` — dc54fd02 ㊴, 11/11 : les trois callsigns
        //       quiet / noticed / watched de MAFIA_DOSSIER_COMPTES, mot de passe dérivé ; l'état de chaque compte est POSÉ par SQL
        //       avant le run). L'identité explicite y est VOULUE : la surcharge d'environnement remplacerait le compte préparé par
        //       le compte de démo ou de capture, et la planche photographierait un autre état que celui qu'elle annonce.
        //   ⇒ 11 appels sur 8 fichiers (recomptés au grep le 12/11, hors ce fichier).
        //   C (ajout, intégration 23/12) — PlanchesGestesDuJourCapturePlayModeTests.cs (1 ; f7532227, 21/12) et
        //       AutonomyBipeurCapturePlayModeTests.cs (1 ; planches ㉔ du 22/12) : compte NEUF inscrit par le test
        //       (`SignUp` d'un SafeCallsign) juste avant `shell.SetIdentity`. L'identité explicite est voulue : la
        //       surcharge d'environnement ouvrirait le compte de démo au lieu du compte neuf.
        //   ⇒ 13 appels sur 10 fichiers (recomptés au grep le 23/12, hors ce fichier).
        // Les 4 appels de VuePrincipaleCapturePlayModeTests ont été retirés volontairement : les
        // captures doivent photographier le compte servi, pas quatre comptes frais et vides. La
        // garde n'avait pas été rebasée sur ce retrait pourtant explicite (146e5198).
        // Un 4ᵉ site (Accueil:341, ronde 2) posait le défaut sérialisé OCTET POUR OCTET — un no-op
        // devenu, sous B2, une désactivation silencieuse de la surcharge — RETIRÉ en ronde 3 plutôt
        // que reclassé : AccueilPanneauxGeometriePhotoPlayModeTests.cs n'appelle donc plus
        // `SetIdentity` du tout, et n'a pas sa place dans cette allowlist.
        private static readonly HashSet<string> ExpectedExplicitIdentitySites = new HashSet<string>
        {
            "PlayMode/NavigationPlayModeTests.cs",
            "PlayMode/AppShellPlayModeTests.cs",
            "PlayMode/CharpenteOuvertureSessionOverlayPlayModeTests.cs",
            "PlayMode/HudPlayModeTests.cs",
            "PlayMode/CoffrePlayModeTests.cs",
            "PlayMode/ParcoursJoueurNeufCapturePlayModeTests.cs",
            "PlayMode/PlanchesParEcranCapturePlayModeTests.cs",
            "PlayMode/EntreesL1CapturePlayModeTests.cs",
            "PlayMode/PlanchesGestesDuJourCapturePlayModeTests.cs",
            "PlayMode/AutonomyBipeurCapturePlayModeTests.cs",
        };

        private const int ExpectedExplicitIdentityOverrideCount = 13;

        // Chemin, relatif à Assets/Tests, du fichier hébergeant CE scanner et ses `[TestCase]`
        // fabriqués — voir ScanDirectoryExcludingFile ci-dessus.
        private const string SelfFileRelativePath = "PlayMode/DemoIdentityResolverPlayModeTests.cs";
        [Test]
        public void Scan_SelfExclusion_DoesNotBlindRealCallsElsewhere()
        {
            // Contrôle — l'exclusion est nommée (UN fichier), pas un répertoire : un vrai appel
            // écrit dans un AUTRE fichier sous Assets/Tests reste détecté malgré l'exclusion.
            string tempDir = Path.Combine(Path.GetTempPath(), $"demo_identity_self_exclusion_{Guid.NewGuid():N}");
            Directory.CreateDirectory(tempDir);
            try
            {
                string selfDir = Path.Combine(tempDir, "PlayMode");
                Directory.CreateDirectory(selfDir);
                File.WriteAllText(Path.Combine(selfDir, "DemoIdentityResolverPlayModeTests.cs"),
                    "\"shell.SetIdentity(callsign, password);\" // fixture du scanner, s'auto-cite\n");
                string otherFile = Path.Combine(selfDir, "SomeOtherRealTest.cs");
                File.WriteAllText(otherFile, "shell.SetIdentity(realCallsign, realPassword);\n");

                ScanResult excluded = ScanDirectoryExcludingFile(tempDir, ExplicitIdentityOverride, SelfFileRelativePath);

                Assert.AreEqual(1, excluded.TotalOccurrences,
                    "le hit du fichier EXCLU doit disparaître, celui de l'AUTRE fichier doit rester.");
                CollectionAssert.AreEquivalent(new[] { "PlayMode/SomeOtherRealTest.cs" }, excluded.FilesWithHits);
            }
            finally
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }

        // I2 (revue ⊥ ronde 3) : le test ci-dessus prouve que ScanDirectoryExcludingFile ne rend
        // PAS aveugle aux VRAIS contournements écrits AILLEURS sous Assets/Tests — il ne prouve PAS,
        // et ne peut pas prouver, que ce fichier-ci (celui que l'exclusion efface) est lui-même
        // couvert : par construction, il ne l'est pas. Seule une épingle sur le compte PROPRE de ce
        // fichier ferme ce trou en classe.

        [Test]
        public void ExplicitIdentityOverride_SelfFileOwnCount_IsPinned()
        {
            // I2 (revue ⊥ ronde 3) : voir le commentaire juste au-dessus. Recompté ligne par ligne
            // (jamais repris d'un rapport ⊥, jamais du message du commit qui l'introduit) : ce
            // fichier porte aujourd'hui exactement 13 occurrences du motif surveillé par
            // ExplicitIdentityOverride — toutes dans des chaînes/[TestCase] FABRIQUÉS ou des
            // citations en commentaire entre backticks, jamais un vrai appel réseau. Un 14ᵉ (ou un
            // compte qui bouge, dans un sens ou l'autre) fait ROUGIR cette assertion, même si les
            // deux gardes précédentes (l'ensemble et l'auto-exclusion) restent vertes.
            string selfPath = Path.Combine(Application.dataPath, "Tests",
                SelfFileRelativePath.Replace('/', Path.DirectorySeparatorChar));
            Assert.IsTrue(File.Exists(selfPath), $"fichier de garde introuvable à {selfPath}");

            Assert.AreEqual(13, CountExplicitIdentityOverride(File.ReadAllText(selfPath)),
                "le compte PROPRE du fichier de garde est épinglé — c'est le seul dispositif qui " +
                "couvre le trou d'exclusion (I2, revue ⊥ ronde 3) : ScanDirectoryExcludingFile " +
                "efface ce fichier de la mesure d'ensemble par construction, donc un vrai appel " +
                "écrit ICI ne serait sinon jamais vu, ni ici ni ailleurs.");
        }

        [Test]
        public void ExplicitIdentityOverrides_MatchTheReviewedAllowlist_ScopedToAssetsTests()
        {
            // Anti-vacuité : l'allowlist elle-même n'est pas vide.
            Assert.IsNotEmpty(ExpectedExplicitIdentitySites);

            string testsRoot = Path.Combine(Application.dataPath, "Tests");
            Assert.IsTrue(Directory.Exists(testsRoot), $"Assets/Tests introuvable à {testsRoot}");

            ScanResult scan = ScanDirectoryExcludingFile(testsRoot, ExplicitIdentityOverride, SelfFileRelativePath);

            Assert.AreEqual(ExpectedExplicitIdentityOverrideCount, scan.TotalOccurrences,
                $"attendu {ExpectedExplicitIdentityOverrideCount} appel(s) `.SetIdentity(` sous " +
                $"Assets/Tests, trouvé {scan.TotalOccurrences} — un site NEUF pose une identité " +
                "explicite (donc désactive la surcharge d'environnement, allowEnvironmentOverride: " +
                "!identityExplicitlySet) sans avoir été REVU : soit il a une raison réelle (identité " +
                "délibérément invalide, ou compte frais créé par LE TEST lui-même) et rejoint " +
                "l'allowlist ci-dessous avec sa classe documentée, soit c'est un no-op comme " +
                "Accueil:341 hier et il doit être RETIRÉ, jamais laissé muet.");
            CollectionAssert.AreEquivalent(ExpectedExplicitIdentitySites, scan.FilesWithHits,
                "l'ENSEMBLE des FICHIERS qui désactivent la surcharge d'environnement a divergé de " +
                "l'allowlist revue — même mécanisme que la garde `.SignIn(`/`.SignUp(` ci-dessus, " +
                "appliqué cette fois à la population « qui neutralise la surcharge » plutôt qu'à " +
                "« qui contourne le résolveur ».");
        }

        // ── RONDE 4 (revue ⊥ ronde 3, I3 — « le commentaire nomme DEUX mécanismes, le motif n'en
        // voyait qu'UN ») ────────────────────────────────────────────────────────────────────────
        //
        // Le motif ExplicitIdentityOverride (ci-dessus) ne voit que le PREMIER des deux mécanismes
        // documentés par ResolveAndSignIn (docstring de DemoIdentityResolver.cs) qui neutralisent la
        // surcharge d'environnement pour un shell donné : un site qui invoque la méthode d'instance
        // explicitement, OU un site qui passe directement `allowEnvironmentOverride: false` à
        // ResolveAndSignIn SANS l'appeler — une ligne comme `DemoIdentityResolver.ResolveAndSignIn(
        // auth, …, allowEnvironmentOverride: false)` désactive la surcharge tout aussi silencieusement
        // et n'écrit AUCUN des cinq motifs surveillés par ce fichier (mesuré 2026-08-30, revue ⊥
        // ronde 3 : les cinq rendent zéro sur cette ligne). Ce 6ᵉ motif ferme le second mécanisme —
        // même forme, même ScanDirectory, que la garde `SigninUrl`/`SignupUrl` ci-dessus.
        //
        // Population RÉELLE mesurée (oracle Python, substring littérale, identifiant complet
        // `allowEnvironmentOverride`, portée Assets/Scripts) : 16 au total (re-mesuré le 2026-09-22,
        // après la règle de capture ; 13 avant) — CityMap/DemoIdentityResolver.cs (14, la déclaration
        // du paramètre, son usage interne et la décision pure `ResoudreSansEnvironnement`),
        // Shell/AppShell.cs (2, le seul passeur de production, en accord avec
        // `!identityExplicitlySet`). Assets/Editor : 0.
        private const string AllowEnvironmentOverrideToken = "allowEnvironmentOverride";

        private static readonly HashSet<string> ExpectedAllowEnvironmentOverrideSites = new HashSet<string>
        {
            "CityMap/DemoIdentityResolver.cs",
            "Shell/AppShell.cs",
        };

        [Test]
        public void Scan_NewAllowEnvironmentOverrideSite_IsDetected()
        {
            // Contrôle positif — répertoire FABRIQUÉ, jamais Assets/Scripts réel.
            string tempDir = Path.Combine(Path.GetTempPath(), $"demo_identity_allowoverride_scan_{Guid.NewGuid():N}");
            Directory.CreateDirectory(tempDir);
            try
            {
                ScanResult empty = ScanDirectory(tempDir, AllowEnvironmentOverrideToken);
                Assert.AreEqual(0, empty.TotalOccurrences, "un répertoire vide ne doit rien compter.");

                string rogueFile = Path.Combine(tempDir, "RogueBypassController.cs");
                File.WriteAllText(rogueFile,
                    "yield return DemoIdentityResolver.ResolveAndSignIn(auth, idVar, pwVar, id, pw, " +
                    "onOk, onErr, allowEnvironmentOverride: false); // contourne la surcharge par le second mécanisme\n");

                ScanResult withRogue = ScanDirectory(tempDir, AllowEnvironmentOverrideToken);
                Assert.AreEqual(1, withRogue.TotalOccurrences,
                    "un site neuf hors allowlist qui neutralise la surcharge par ce second " +
                    "mécanisme doit être détecté — c'est exactement le contournement que la garde " +
                    "sur l'appel explicite ne peut pas voir.");
                CollectionAssert.AreEquivalent(new[] { "RogueBypassController.cs" }, withRogue.FilesWithHits);
            }
            finally
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }

        [Test]
        public void AllowEnvironmentOverrideSites_MatchTheReviewedAllowlist_ScopedToAssetsScripts()
        {
            Assert.IsNotEmpty(ExpectedAllowEnvironmentOverrideSites);

            string scriptsRoot = Path.Combine(Application.dataPath, "Scripts");
            Assert.IsTrue(Directory.Exists(scriptsRoot), $"Assets/Scripts introuvable à {scriptsRoot}");

            ScanResult scan = ScanDirectory(scriptsRoot, AllowEnvironmentOverrideToken);
            Assert.Greater(scan.FilesExamined, 0,
                $"dénominateur NUL : le balayage n'a lu AUCUN fichier sous {scriptsRoot}. Toute " +
                "conclusion d'ensemble tirée d'ici serait vraie à vide (N11).");
            CollectionAssert.AreEquivalent(ExpectedAllowEnvironmentOverrideSites, scan.FilesWithHits,
                $"[{scan.FilesExamined} fichiers EXAMINÉS] " +
                "l'ENSEMBLE des fichiers référençant ce paramètre a divergé de l'allowlist déclarée " +
                "— un site neuf neutralise la surcharge par le second mécanisme (I3, revue ⊥ " +
                "ronde 3), invisible à la garde ExplicitIdentityOverride ci-dessus.");
        }

        /// <summary>N9 — LA PORTÉE. Les gardes ci-dessus balaient `Assets/Scripts` et SONT AVEUGLES
        /// hors de lui. Or `Assets/Editor` COMPILE aussi : ses fichiers hors `AssetLint/` tombent dans
        /// l'assembly prédéfinie `Assembly-CSharp-Editor`, qui référence automatiquement les cinq
        /// asmdef de production (toutes `autoReferenced`). Ils PEUVENT donc appeler le résolveur, et
        /// aucun balayage ne les lisait. Mesuré le 2026-08-31 : 8 fichiers, 0 occurrence — « rien
        /// aujourd'hui », pas « rien par construction », donc une prose datée tant que rien ne la garde.
        /// ★ L'ironie qui désigne le geste : `MafiaCI.cs` est le point d'entrée du JUGE lui-même. Un
        /// appel d'identité posé là vivrait dans le seul fichier qui exécute les gardes.</summary>
        [Test]
        public void IdentityAccess_NeverOccursUnderAssetsEditor_WhichCompilesAndSeesProduction()
        {
            string editorRoot = Path.Combine(Application.dataPath, "Editor");
            Assert.IsTrue(Directory.Exists(editorRoot), $"Assets/Editor introuvable à {editorRoot}");

            foreach (string motif in new[] { RealNetworkSignInAccess, RealNetworkSignUpAccess,
                                             AllowEnvironmentOverrideToken })
            {
                ScanResult scan = ScanDirectory(editorRoot, motif);
                Assert.Greater(scan.FilesExamined, 0,
                    $"dénominateur NUL sur '{motif}' : 0 fichier lu sous Assets/Editor. Un zéro " +
                    "obtenu en n'ayant rien regardé est le faux le plus crédible de ce dépôt.");
                CollectionAssert.IsEmpty(scan.FilesWithHits,
                    $"[{scan.FilesExamined} fichiers EXAMINÉS] '{motif}' apparaît sous Assets/Editor — " +
                    "du code d'éditeur contournerait le résolveur, invisible aux gardes scopées à " +
                    "Assets/Scripts. S'il est légitime, l'ajouter EXPLICITEMENT à une allowlist ici.");
            }
        }

        /// <summary>Contrôle POSITIF de la garde ci-dessus : le même balayage, sur le même répertoire,
        /// DOIT trouver un motif dont on SAIT qu'il y est. Sans lui, les trois zéros ci-dessus peuvent
        /// être des zéros pour la mauvaise raison (mauvais chemin, motif mort, lecture vide) — et un
        /// balayage uniformément à zéro est le premier signe qu'on mesure autre chose.</summary>
        [Test]
        public void AssetsEditorScan_PositiveControl_FindsAKnownLiteralThere()
        {
            string editorRoot = Path.Combine(Application.dataPath, "Editor");
            ScanResult control = ScanDirectory(editorRoot, "using ");
            Assert.Greater(control.FilesExamined, 0, "0 fichier lu sous Assets/Editor.");
            Assert.IsNotEmpty(control.FilesWithHits,
                $"[{control.FilesExamined} fichiers EXAMINÉS] l'instrument ne trouve même pas " +
                "'using ' sous Assets/Editor : il ne LIT pas, et les zéros de la garde N9 ne " +
                "prouveraient rien.");
        }
    }
    /// <summary>⛔ LA PRÉCÉDENCE DES DEUX PAIRES D'IDENTITÉ DE CAPTURE, sur des entrées FABRIQUÉES.
    ///
    /// Elle existe parce qu'un seul nom désignait deux usages, et que la suite complète l'a montré
    /// des DEUX côtés le même jour : avec `MAFIA_DEMO_*`, 14 tests fonctionnels rougissent (le compte
    /// gelé n'a pas de bâtiment possédé) ; sans elle, 3 captures refusent d'écrire. **Aucune
    /// invocation ne pouvait satisfaire les deux familles**, et le compteur ne le disait jamais.
    ///
    /// ⚠️ Aucune vraie variable d'environnement n'est lue ni posée ici : la fonction sous test est
    /// PURE et reçoit ses quatre valeurs. C'est ce qui la rend essayable sans la porte Unity — et ce
    /// qui empêche ce contrôle de dépendre du régime sous lequel il tourne, défaut payé cette nuit
    /// même sur un contrôle qui partageait le processus de son sujet.</summary>
    [Category("DemoIdentity")]
    public class IdentiteDeCapturePrecedenceTests
    {
        private static (string id, string mdp, string regime) Resoudre(string ic, string mc, string id_, string md)
            => MafiaCleanCity.Shell.Tests.CaptureSousShell.ResoudreIdentiteDeCapture(ic, mc, id_, md);

        [Test]
        public void LaPaireDeCapture_GagneSurLaPaireDeDemo_EtLeRegimeEstDeclare()
        {
            var r = Resoudre("cap@x.test", "cap-pw", "demo@x.test", "demo-pw");
            Assert.AreEqual("cap@x.test", r.id, "la paire propre aux captures doit primer");
            Assert.AreEqual("MAFIA_CAPTURE_*", r.regime,
                "le régime doit être DÉCLARÉ : sans lui, une capture signée sous le repli ressemble " +
                "trait pour trait à une capture signée sous la paire propre");
        }

        [Test]
        public void SansPaireDeCapture_OnRetombeSurLaPaireDeDemo_ADDITIF()
        {
            var r = Resoudre(null, null, "demo@x.test", "demo-pw");
            Assert.AreEqual("demo@x.test", r.id,
                "le repli est ce qui rend ce lot ADDITIF : toute ligne de commande existante marche encore");
            Assert.AreEqual("MAFIA_DEMO_* (repli)", r.regime);
        }

        [Test]
        public void UnePaireÀMoitiéPosée_NeComptePas_EtLaisseLaMainAuRepli()
        {
            // La seconde direction que la garde d'origine ne couvrait pas : un `export` oublié.
            var r = Resoudre("cap@x.test", null, "demo@x.test", "demo-pw");
            Assert.AreEqual("demo@x.test", r.id,
                "un identifiant de capture SANS son mot de passe ne constitue pas une paire");
            var r2 = Resoudre(null, "cap-pw", "demo@x.test", "demo-pw");
            Assert.AreEqual("demo@x.test", r2.id, "et symétriquement, un mot de passe seul non plus");
        }

        [Test]
        public void AucunePaire_RendUnIdentifiantNul_PourQueLAppelantREFUSE()
        {
            var r = Resoudre(null, null, null, null);
            Assert.IsNull(r.id, "sans paire complète, la capture doit être REFUSÉE, jamais repliée en silence");
            Assert.AreEqual("AUCUNE", r.regime);
        }

        [Test]
        public void DesBlancs_ValentUneAbsence_JamaisUneIdentité()
        {
            var r = Resoudre("   ", "  ", "demo@x.test", "demo-pw");
            Assert.AreEqual("demo@x.test", r.id, "une variable posée mais vide n'est pas une identité");
            var r2 = Resoudre("   ", "  ", " ", " ");
            Assert.IsNull(r2.id, "et quatre blancs ne font pas une paire");
        }

        // ═══ 2026-09-22 — L'ANNONCE ET LA CONNEXION ONT UNE SEULE SOURCE ════════════════════════════
        // Le défaut mesuré par la DA (RECAPTURE §2.4) : la planche annonçait la paire de capture, le
        // shell signait avec MAFIA_DEMO_* ou le défaut. Ces tests sont PURS (aucune variable
        // d'environnement écrite) : ils comparent la règle que la capture ANNONCE à la décision que
        // le shell APPLIQUE, sur les mêmes entrées. Sur l'ancien code, le premier cas de la matrice
        // (capture complète + démo différente) rendait « cap » d'un côté et « demo » de l'autre.
        // `modeCapture` vaut vrai par défaut ici : les tests de cette section décrivent le rang 2a, qui n'existe qu'en mode
        // capture depuis la voie 1 (22/09) ; le cas HORS mode est la falsifiable qui suit.
        private static string Shell(string ic, string mc, string id_, string md, bool operationnelle = true, bool autorise = true,
                                    bool modeCapture = true)
            => DemoIdentityResolver.ResoudreSansEnvironnement(operationnelle, modeCapture, ic, mc, id_, md,
                   "defaut@x.test", "defaut-pw", autorise).identifier;

        // ═══ 2026-09-22 (voie 1) — LE RANG 2a N'EXISTE QU'EN MODE CAPTURE ═══════════════════════════════════
        // Mesuré : sans ce bornage, une paire de capture exportée faisait signer les suites FONCTIONNELLES de
        // lieutenants avec le compte gelé, sur lequel elles recrutent. La falsifiable, pure (aucune variable
        // d'environnement écrite) : hors mode, la paire ne change pas l'identité operational ; en mode, elle la prend.
        [Test]
        public void HorsModeCapture_UnePaireDeCaptureComplete_NeChangePasLIdentiteOperationnelle()
        {
            Assert.AreEqual("demo@x.test", Shell("cap@x.test", "cap-pw", "demo@x.test", "demo-pw", modeCapture: false),
                "hors mode capture, la paire MAFIA_DEMO_* garde l'identité operational malgré une paire de capture complète");
            Assert.AreEqual("defaut@x.test", Shell("cap@x.test", "cap-pw", null, null, modeCapture: false),
                "hors mode capture et sans MAFIA_DEMO_*, c'est le défaut — jamais le compte de capture");
            Assert.AreEqual("cap@x.test", Shell("cap@x.test", "cap-pw", "demo@x.test", "demo-pw", modeCapture: true),
                "en mode capture, la paire de capture complète prend l'identité operational (contrôle positif)");
            Assert.AreEqual("cap@x.test", Shell("cap@x.test", "cap-pw", null, null, modeCapture: true),
                "en mode capture, même sans MAFIA_DEMO_* (capture.env ne porte plus que MAFIA_CAPTURE_*)");
        }

        [Test]
        public void LeModeCapture_SePoseEtSeLeve_EtDeclareSonRegimeAuJournal()
        {
            bool avant = DemoIdentityResolver.ModeCapture;
            try
            {
                DemoIdentityResolver.SortirModeCapture("falsifiable");
                Assert.IsFalse(DemoIdentityResolver.ModeCapture, "levé, le mode capture doit être faux");
                UnityEngine.TestTools.LogAssert.Expect(LogType.Log,
                    new System.Text.RegularExpressions.Regex(@"\[DemoIdentityResolver\] régime capture ON \(falsifiable\)"));
                DemoIdentityResolver.EntrerModeCapture("falsifiable");
                Assert.IsTrue(DemoIdentityResolver.ModeCapture, "posé, le mode capture doit être vrai");
                DemoIdentityResolver.EntrerModeCapture("falsifiable");   // idempotent : aucune seconde ligne ON attendue
                UnityEngine.TestTools.LogAssert.Expect(LogType.Log,
                    new System.Text.RegularExpressions.Regex(@"\[DemoIdentityResolver\] régime capture OFF \(falsifiable\)"));
                DemoIdentityResolver.SortirModeCapture("falsifiable");
                Assert.IsFalse(DemoIdentityResolver.ModeCapture, "levé de nouveau, le mode capture doit être faux");
            }
            finally
            {
                if (avant) DemoIdentityResolver.EntrerModeCapture("restauration");
                else DemoIdentityResolver.SortirModeCapture("restauration");
            }
        }

        [Test]
        public void LAnnonceDeLaCapture_EstLIdentiteQueLeShellUtilisera_SurToutesLesEntrees()
        {
            string[] ids = { "cap@x.test", null, "  " };
            string[] mdps = { "cap-pw", null };
            string[] dids = { "demo@x.test", null };
            string[] dmdps = { "demo-pw", null };
            int compares = 0;
            foreach (var ic in ids) foreach (var mc in mdps) foreach (var id_ in dids) foreach (var md in dmdps)
            {
                var annonce = Resoudre(ic, mc, id_, md);
                if (annonce.id == null) continue;   // la capture REFUSE : rien n'est annoncé, rien à comparer
                Assert.AreEqual(annonce.id, Shell(ic, mc, id_, md),
                    $"entrées ({ic ?? "∅"}, {(mc == null ? "∅" : "…")}, {id_ ?? "∅"}, {(md == null ? "∅" : "…")}) : la planche "
                    + $"annonce « {annonce.id} » ({annonce.regime}) et le shell signerait avec un autre compte");
                compares++;
            }
            Assert.GreaterOrEqual(compares, 4, $"seulement {compares} comparaison(s) — la matrice ne mord pas");
        }

        [Test]
        public void LaPaireDeCapture_NeSertQuALIdentiteOperationnelle_JamaisALaCarte()
        {
            Assert.AreEqual("cap@x.test", Shell("cap@x.test", "cap-pw", "demo@x.test", "demo-pw"),
                "identité « operational » : la paire de capture complète passe devant MAFIA_DEMO_*");
            Assert.AreEqual("carte@x.test", Shell("cap@x.test", "cap-pw", "carte@x.test", "carte-pw", operationnelle: false),
                "identité de la carte (MAFIA_CITYMAP_*) : la capture ne la touche jamais");
        }

        [Test]
        public void UnAppelExplicite_BatLaPaireDeCapture()
        {
            Assert.AreEqual("defaut@x.test", Shell("cap@x.test", "cap-pw", "demo@x.test", "demo-pw", autorise: false),
                "rang 1 (appel explicite) : ni la capture ni la démo ne passent devant");
        }

        [Test]
        public void UneMoitieDePaireDeCapture_NeCapturePasLeShell()
        {
            Assert.AreEqual("demo@x.test", Shell("cap@x.test", null, "demo@x.test", "demo-pw"),
                "un identifiant de capture sans mot de passe n'est pas une paire : le shell reste sur la démo");
            Assert.IsFalse(DemoIdentityResolver.PaireComplete("cap@x.test", " "));
            Assert.IsTrue(DemoIdentityResolver.PaireComplete("cap@x.test", "cap-pw"));
        }
    }

}
