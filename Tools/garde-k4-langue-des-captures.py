#!/usr/bin/env python3
"""Port hors porte de K4 (`Assets/Tests/PlayMode/CategoriesDeCapturePlayModeTests.cs`, spec 2026-11-12-locale-reglages §5.3).

K4 est un test PlayMode : il ne tourne que sous la porte Unity. Ce script rejoue les mêmes règles sur le même dépôt.
  K4a  un `VerifierLaLangue(` avant CHAQUE écriture d'image, dans le même corps de méthode (sous `Assets/Tests`)
  K4b  cet appel porte une langue DÉCLARÉE (`Langue.Fr|En|RepliLitteral`, une expression qui en contient une, un paramètre `Langue`)
  K4c  les fichiers de `Assets/Scripts` qui lisent `.locale` = locataires de K5 ∪ `LecteursDeLocaleHorsEcran`, exactement
Les trois listes exactes sont LUES dans les `.cs` ; les motifs sont recopiés (un motif changé là-bas se change ici).

rc=0 conforme ; rc=1 violations nommées. `--controle` : sources synthétiques (a)(b)(c) + témoin, rc=0 seulement si les
trois rougissent et que le témoin passe.
"""
import re
import sys
from pathlib import Path

RACINE = Path(__file__).resolve().parent.parent
GARDE = RACINE / "Assets/Tests/PlayMode/CategoriesDeCapturePlayModeTests.cs"
LANGUE = RACINE / "Assets/Tests/PlayMode/LangueDeCapture.cs"

API = re.compile(r"\bWriteAllBytes\s*\(|\bScreenCapture\s*\.\s*CaptureScreenshot\s*\(")
VERIFICATEUR = re.compile(r"\bVerifierLaLangue\s*\(")
LANGUE_NOMMEE = re.compile(r"\bLangue\s*\.\s*(?:Fr|En|RepliLitteral)\b")
PARAMETRE_LANGUE = re.compile(r"\bLangue\s+(\w+)\s*[,)=]")
LIT_LA_LOCALE = re.compile(r"\.locale\b")
DECLARATION = re.compile(
    r"(?:(?:public|private|internal|protected|static|async|override|virtual)\s+)+[\w<>\[\],\.\s]+?\s(\w+)\s*"
    r"(?:<[\w,\s]+>\s*)?\([^;{]*?\)\s*(?:where[^{]*)?\{")


def nettoye(s):
    """Même longueur : commentaires et contenu des chaînes remplacés par des espaces."""
    def blanc(m):
        return re.sub(r"[^\n]", " ", m.group(0))
    s = re.sub(r"/\*.*?\*/", blanc, s, flags=re.S)
    s = re.sub(r"//[^\n]*", blanc, s)
    return re.sub(r'@?"(?:[^"\\\n]|\\.)*"', lambda m: '"' + " " * (len(m.group(0)) - 2) + '"', s)


def lire(racine):
    return [(f.name, nettoye(f.read_text(encoding="utf-8-sig"))) for f in sorted(racine.rglob("*.cs"))]


def corps_des_methodes(code):
    for m in DECLARATION.finditer(code):
        debut, d = m.end() - 1, 0
        for j in range(debut, len(code)):
            if code[j] == "{":
                d += 1
            elif code[j] == "}":
                d -= 1
                if d == 0:
                    yield m.group(1), debut, j, m.group(0)
                    break


def premier_argument(code, depuis):
    profondeur, j = 0, depuis
    while j < len(code):
        c = code[j]
        if c in "([{":
            profondeur += 1
        elif c in ")]}":
            if profondeur == 0:
                break
            profondeur -= 1
        elif c == "," and profondeur == 0:
            break
        j += 1
    return code[depuis:j].strip()


def ecritures(sources):
    """(fichier, méthode, premier argument de l'appel qui précède ou None, paramètres typés Langue, ligne)."""
    for nom, code in sources:
        corps = list(corps_des_methodes(code))
        for a in API.finditer(code):
            ligne = code.count("\n", 0, a.start()) + 1
            dedans = sorted((c for c in corps if c[1] < a.start() < c[2]), key=lambda c: -c[1])
            if not dedans:
                yield nom, "?", None, set(), ligne
                continue
            methode, debut, _, signature = dedans[0]
            avant = code[debut:a.start()]
            precedentes = list(API.finditer(avant))
            depuis = precedentes[-1].end() if precedentes else 0
            appels = [v for v in VERIFICATEUR.finditer(avant) if v.start() >= depuis]
            appel = premier_argument(avant, appels[-1].end()) if appels else None
            yield nom, methode, appel, set(PARAMETRE_LANGUE.findall(signature)), ligne


def violations_k4a(vues, exceptions):
    return [f"{f}:{m} (l.{l})" for f, m, appel, _, l in vues if appel is None and f"{f}:{m}" not in exceptions]


def violations_k4b(vues):
    return [f"{f}:{m} (l.{l}) [{appel}]" for f, m, appel, params, l in vues
            if appel is not None and not LANGUE_NOMMEE.search(appel) and appel not in params]


def violations_k4c(scripts, inscrits):
    lecteurs = {nom for nom, code in scripts if LIT_LA_LOCALE.search(code)}
    return ([f"{f} : lit `.locale` sans être inscrit" for f in sorted(lecteurs - inscrits)]
            + [f"{f} : inscrit, ne lit plus `.locale`" for f in sorted(inscrits - lecteurs)])


def liste_exacte(nom):
    brut = GARDE.read_text(encoding="utf-8-sig")
    m = re.search(nom + r"\s*=\s*new HashSet<string>\s*\{(.*?)\};", brut, re.S)
    if not m:
        sys.exit(f"liste `{nom}` introuvable dans {GARDE.name}")
    return set(re.findall(r'"([^"]+)"', re.sub(r"//[^\n]*", "", m.group(1))))


def locataires():
    brut = LANGUE.read_text(encoding="utf-8-sig")
    m = re.search(r"LocatairesDeLaLangueDuCompte\s*=.*?\{(.*?)\};", brut, re.S)
    types = re.findall(r"typeof\((\w+)\)", m.group(1)) if m else []
    if not types:
        sys.exit(f"`LocatairesDeLaLangueDuCompte` introuvable dans {LANGUE.name}")
    return {t + ".cs" for t in types}


def controle():
    def une(nom, brut):
        return nom, nettoye(brut)
    synth = [
        une("SansAppel.cs", 'public class A {\n public void Muette() { System.IO.File.WriteAllBytes("a", null); }\n}'),
        une("Deux.cs", 'public class B {\n public void UnSeulAppel() { LangueDeCapture.VerifierLaLangue(Langue.Fr, "a"); '
                       'System.IO.File.WriteAllBytes("a", null); System.IO.File.WriteAllBytes("b", null); }\n}'),
        une("Defaut.cs", 'public class C {\n public void Indeclaree() { LangueDeCapture.VerifierLaLangue(default, "a"); '
                         'System.IO.File.WriteAllBytes("a", null); }\n}'),
        une("Temoin.cs", 'public class D {\n private void Conforme(string l, Langue p) { VerifierLaLangue(l == "fr" ? Langue.Fr : '
                         'Langue.En, "a"); System.IO.File.WriteAllBytes("a", null); VerifierLaLangue(p, "b"); '
                         'UnityEngine.ScreenCapture.CaptureScreenshot("b"); }\n}'),
    ]
    vues = list(ecritures(synth))
    a = [v.split(" (")[0] for v in violations_k4a(vues, set())]
    b = [v.split(" (")[0] for v in violations_k4b(vues)]
    resultats = {
        "(a) écriture sans appel remontée par K4a": "SansAppel.cs:Muette" in a,
        "(b) deux écritures, un appel : la seconde remontée par K4a": a.count("Deux.cs:UnSeulAppel") == 1,
        "(c) `default` remonté par K4b": b == ["Defaut.cs:Indeclaree"],
        "témoin conforme : rien": not any(v.startswith("Temoin.cs") for v in a + b) and len(a) == 2,
    }
    for nom, ok in resultats.items():
        print(f"{'OK ' if ok else 'RATÉ'} {nom}")
    return 0 if all(resultats.values()) else 1


def main():
    if "--controle" in sys.argv[1:]:
        return controle()
    exceptions = liste_exacte("EcrituresSansLangue")
    inscrits = liste_exacte("LecteursDeLocaleHorsEcran") | locataires()
    vues = list(ecritures(lire(RACINE / "Assets/Tests")))
    scripts = lire(RACINE / "Assets/Scripts")
    fichiers = {v[0] for v in vues}
    connues = {f"{v[0]}:{v[1]}" for v in vues}
    a = violations_k4a(vues, exceptions) + [f"{x} : exception qui ne désigne plus aucune écriture" for x in sorted(exceptions - connues)]
    b = violations_k4b(vues)
    c = violations_k4c(scripts, inscrits)
    lecteurs = sum(1 for _, code in scripts if LIT_LA_LOCALE.search(code))
    print(f"K4a : {len(vues)} écritures dans {len(fichiers)} fichiers, {len(a)} violation(s)")
    print(f"K4b : {sum(1 for v in vues if v[2] is not None)} appels appariés, {len(b)} violation(s)")
    print(f"K4c : {lecteurs} lecteurs de `.locale`, {len(inscrits)} inscrits, {len(c)} violation(s)")
    if len(vues) < 30 or len(fichiers) < 25 or lecteurs < 2:
        print("ANTI-VACUITÉ : moins de 30 écritures, 25 fichiers ou 2 lecteurs")
        return 1
    for regle, liste in (("K4a", a), ("K4b", b), ("K4c", c)):
        for v in liste:
            print(f"  {regle} {v}")
    return 1 if a or b or c else 0


if __name__ == "__main__":
    sys.exit(main())
