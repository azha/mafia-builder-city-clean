# -*- coding: utf-8 -*-
"""m2 — LA mesure demandée : l'espace entre le dernier bloc du pied et le bas du cerne doré.

Usage : python3 m2_pied.py <ref140.png> <ref137.png> <cap2400.png> <cap1920.png>

Ce que dit la CSS de l'atelier (`.bln6`, bloc <style> de la série 6) :
    .bln6 .pied{flex:none;padding:9px 13px 14px}      ← 14 px CSS sous le dernier bloc
    .bln6 .cerne{position:absolute;inset:5px;border:1px solid #b08d3e}
⇒ dernier bloc (bord extérieur bas) → bord EXTÉRIEUR bas du cerne = 14 − 5 = **9 px CSS**.

Témoins :
  • REF140 — pied SANS note : le dernier bloc est le CTA. C'est le contrôle POSITIF (doit valoir 9).
  • REF137 — pied AVEC `.note6` : homologue exact du pied de la capture (dossier.md:84, Q2),
    où le dernier bloc est la note.
  • CONTRÔLE NÉGATIF : CTA→cerne dans la capture (la note est au milieu) doit être ≫ 9.
"""
from outils import ouvrir, lignes_or, bandes_encre, css, argv, mediane, contraste, etendue_x, f_cap, f_ref

CH = [("REF140", argv(1, f_ref("ref-140-1080.png"))),
      ("REF137", argv(2, f_ref("ref-137-1080.png"))),
      ("CAP2400", argv(3, f_cap("E10_Filire_1080x2400.png"))),
      ("CAP1920", argv(4, f_cap("E10_Filire_1080x1920.png")))]
print("== images ouvertes ==")
imgs = {n: ouvrir(p, n) for n, p in CH}

print("\n== bords mesurés (bandes OR pleine largeur, seuil 450) ==")
res = {}
for n, im in imgs.items():
    runs = lignes_or(im, seuil=450)
    cta_haut, cta_bas, cerne_bas = runs[-3], runs[-2], runs[-1]
    # bord EXTÉRIEUR = dernière ligne de la bande + 1
    cta_ext = cta_bas[1] + 1
    cerne_ext = cerne_bas[1] + 1
    # encre de la note, entre le CTA et le cerne
    note = bandes_encre(im, 70, 1010, cta_ext + 2, cerne_bas[0] - 1, seuil=18, mini=3)
    note_bas = max(b for _, b in note) + 1 if note else None
    res[n] = (cta_ext, cerne_ext, note, note_bas)
    print("  %-8s CTA bandes %s %s | cerne bas %s | bord ext. CTA %d  cerne %d"
          % (n, cta_haut, cta_bas, cerne_bas, cta_ext, cerne_ext))
    print("           encre sous le CTA (bandes y) : %s" % (note if note else "AUCUNE"))

print("\n== l'espace demandé ==")
print("  %-8s %-34s %8s %10s" % ("image", "mesure", "px", "px CSS"))
for n in ("REF140", "REF137", "CAP2400", "CAP1920"):
    cta_ext, cerne_ext, note, note_bas = res[n]
    d = cerne_ext - cta_ext
    print("  %-8s %-34s %8d %10.2f" % (n, "CTA (bord ext.) → cerne (bord ext.)", d, css(d)))
    if note_bas:
        d2 = cerne_ext - note_bas
        print("  %-8s %-34s %8d %10.2f" % ("", "note (bas d'encre) → cerne ext.", d2, css(d2)))

print("\n  CONTRÔLE POSITIF — REF140 (pas de note, dernier bloc = CTA) attendu 9,00 px CSS : %.2f"
      % css(res["REF140"][1] - res["REF140"][0]))
print("  CONTRÔLE NÉGATIF — CAP2400 CTA→cerne, note intercalée, doit être ≫ 9 : %.2f px CSS"
      % css(res["CAP2400"][1] - res["CAP2400"][0]))
print("  HOMOLOGUE      — REF137 (pied AVEC note) note→cerne %.2f px CSS ; CAP2400 %.2f ; Δ %.2f"
      % (css(res["REF137"][1] - res["REF137"][3]),
         css(res["CAP2400"][1] - res["CAP2400"][3]),
         css((res["CAP2400"][1] - res["CAP2400"][3]) - (res["REF137"][1] - res["REF137"][3]))))
print("  HOMOLOGUE      — REF137 CTA→cerne %.2f px CSS ; CAP2400 %.2f ; Δ %.2f"
      % (css(res["REF137"][1] - res["REF137"][0]), css(res["CAP2400"][1] - res["CAP2400"][0]),
         css((res["CAP2400"][1] - res["CAP2400"][0]) - (res["REF137"][1] - res["REF137"][0]))))

print("\n== la note est-elle rendue proprement ? (centrage + contraste WCAG) ==")
for n, ybande in (("REF137", None), ("CAP2400", None), ("CAP1920", None)):
    im = imgs[n]
    _, _, note, note_bas = res[n]
    y0, y1 = min(a for a, _ in note), max(b for _, b in note) + 1
    e = etendue_x(im, y0, y1, 60, 1020, seuil=18)
    cx = (e[0] + e[1]) / 2.0
    # fond : médiane sous la note, hors encre
    fond = mediane(im, 540, y1 + 6, 4)
    # encre : pixel le plus clair de la note
    px = im.load()
    enc = max(((px[x, y], sum(px[x, y])) for y in range(y0, y1) for x in range(e[0], e[1])),
              key=lambda t: t[1])[0]
    print("  %-8s encre x %d..%d (centre %.1f, centre image 540) ; fond %s ; encre %s ; contraste %.2f:1"
          % (n, e[0], e[1], cx, fond, enc, contraste(enc, fond)))
