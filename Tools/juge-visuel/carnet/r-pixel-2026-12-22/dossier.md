# Dossier — ㉞ Les ordres du soir (carnet) — tour r-pixel 2026-12-22

Ecran : le carnet du soir, ou le joueur pose 4 à 8 ordres puis lance la soirée.

## Références (l'image fait autorité)
- Matière et structure : `ecrans-brennar-6.html` cadre 85 (index 0-based), rendu neuf à x3,6 depuis l'atelier c4612ce : `mesures/ref/cadre-85.png` (1080x2102). Cadres 86-91 idem (états bloqués, rejouer, ville, calendrier).
  Ecart avec `../reference-1080x2102.png` : limité à la bande sous y=2026 (bord bas du téléphone). Le rendu neuf fait foi.
- Etat vide (homologue de la capture, compte neuf) : `ecrans-brennar-34-composeur.html` cadre 0, maquette marquée « PROPOSÉ » dans l'atelier (25921f4) : `mesures/ref/composeur-0.png`.
- Echelle : 300 CSS = 1080 px, même largeur que les captures (px comparables 1:1).

## Captures (passe complète du 22/12, client ff2dc8a2, back 18101ae6, compte de test neuf)
`captures/` : 132 (principale) et 133 (bas), 081, 121 (avec annonce de bandeau), 014 (fixture hors chrome), en 1080x2400 et 1080x1920 (121 : 2400 seul). Tests PASSED selon l'INDEX de la passe. Unity non lancé.

## Assumés (mandat commun)
Bandeau et onglets (chrome commun), ronds d'onglets vides, valeurs servies différentes (0 ordre, Aube, 10 000 EUR, 5 cibles).

## Non fourni
Code, notes d'implémentation, rapports des tours précédents.
