#!/usr/bin/env python3
"""Quels écrans bâtissent leurs PARTIES sous `mountParent` — et sous QUOI le shell le leur donne-t-il ?

Depuis TD-955, `AppShell.ConstruireLocataire` injecte l'HÔTE (`hostRect`, le `Tenant_<T>` étiré) via
`tenant.SetMountParent(...)`, et plus `ContentSlot`. Bâtir sous `mountParent` = bâtir SOUS l'hôte :
les parties ne sont plus des frères de l'hôte, elles sont ses enfants. Avant le lot, le même motif
décrivait des FRÈRES ; la liste ci-dessous reste donc celle des écrans qui bâtissent sous
`mountParent` (le motif est inchangé), et c'est la PROPRIÉTÉ du shell qui dit où cela tombe.

⛔⛔ POURQUOI — trois sessions ont payé le même angle mort le 2026-09-02, séparément :
   · f1 : « frère 6 sur 11 », corrigé trois fois le mauvais objet ;
   · moi : ma sonde a accusé `[LaunderingBackdrop, LaunderingSheet]` — les propres parties de
     l'écran qu'elle mesurait ;
   · 85 : « frère 0 sur 3 », qui s'est révélé être `LieutenantBackdrop` + `LieutenantSheet`.
   Chaque fois : une garde de RANG DE FRATRIE lit « ce qui vient après moi » et compte l'écran
   comme son propre fossoyeur. *« Ce qui est après moi dans la fratrie » n'est pas « ce qui
   m'enterre ».*

⇒ Ce n'est pas un cas isolé : l'outil en imprime le compte (un par écran). Toute garde de rang les rencontrera, et
  chaque test qui se réécrit sa propre liste d'exclusion la fera incomplète — un producteur,
  N citations, jamais N listes.

⚠️ ET LA MESURE A DEUX MOTIFS FAUX DERRIÈRE ELLE, ce qui justifie le contrôle positif :
   `SetParent\\((root|mountParent)` rend **0 partout** (les parties sont créées par un helper
   `NewUI(nom, root)`, pas par un `SetParent` explicite). Un balayage UNIFORME à zéro ne dit pas
   « il n'y en a pas », il dit « je ne mesure pas ça ».

Sortie : un écran par ligne, avec le nom de ses parties. Code 1 si le témoin échoue.

RETIRÉ (TD-955, 12/11) : la seconde question de cet outil (« quels locataires n'ajoutent PAS de
`RectTransform` à leur host — un cast dur y jette `InvalidCastException` ? ») reposait sur un host
NU (`new GameObject($"Tenant_{T}")`). `AppShell.ConstruireLocataire` crée désormais l'hôte AVEC un
`RectTransform` : aucun de ces casts ne peut jeter, et la liste imprimée aurait été une fausse mesure.
"""
import glob, os, re, sys

RACINE = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..')
APPSHELL = os.path.join(RACINE, 'Assets/Scripts/Shell/AppShell.cs')


def montage_du_shell():
    """TÉMOIN = la PROPRIÉTÉ, pas le motif : que donne `AppShell` à `tenant.SetMountParent(...)` ?

    ⇒ (arguments, ok). `ok` = au moins un appel, tous sur `hostRect`, aucun sur `ContentSlot`.
    Rougit si `tenant.SetMountParent(ContentSlot` revient (les parties redeviendraient des frères
    de l'hôte et le titre de cet outil, faux)."""
    t = open(APPSHELL, encoding='utf-8', errors='replace').read()
    args = re.findall(r'tenant\.SetMountParent\(\s*([^)]*?)\s*\)', t)
    ok = bool(args) and all(a == 'hostRect' for a in args)
    return args, ok


def balayer():
    trouve = {}
    for f in glob.glob(os.path.join(RACINE, 'Assets/Scripts/**/*Controller.cs'), recursive=True):
        t = open(f, encoding='utf-8', errors='replace').read()
        m = re.search(r'Transform\s+(\w+)\s*=\s*mountParent\s*!=\s*null\s*\?\s*mountParent', t)
        if not m:
            continue
        parties = re.findall(r'NewUI\(\s*"([^"]+)"\s*,\s*' + m.group(1) + r'\s*\)', t)
        if parties:
            trouve[os.path.basename(f)[:-3]] = parties
    return trouve


def main():
    ecrans = balayer()
    # ⚠️ ANTI-VACUITÉ : un balayage qui ne voit pas l'arbre rendrait « 0 écran » — vert pour
    #    n'avoir rien regardé, exactement le mode d'échec des deux motifs qui ont précédé celui-ci.
    if len(ecrans) < 3:
        print(f"⛔ {len(ecrans)} écran(s) seulement : le motif ne voit pas l'arbre, son résultat ne vaut rien.")
        return 2
    args, ok = montage_du_shell()
    if not ok:
        print(f"✗ TÉMOIN ÉCHOUÉ : AppShell appelle tenant.SetMountParent({', '.join(args) or '∅'}) ; "
              f"attendu : uniquement `hostRect` (TD-955). Si `ContentSlot` est revenu, les parties "
              f"sont de nouveau des FRÈRES de l'hôte : cet outil et les gardes de rang sont à revoir.")
        return 1
    print(f"  {len(ecrans)} écran(s) bâtissent leurs parties sous `mountParent` ⇒ ENFANTS de l'hôte (TD-955) :")
    for n in sorted(ecrans):
        print(f"    {n:<38} {', '.join(ecrans[n])}")
    print(f"\n  ✓ témoin : AppShell monte les locataires sous {args[0]} (jamais ContentSlot).")
    print("  ⇒ Une garde de rang de fratrie sous l'hôte DOIT exclure ces noms avant de conclure "
          "qu'un écran est recouvert.")

    return 0


if __name__ == '__main__':
    sys.exit(main())
