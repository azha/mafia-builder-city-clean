from PIL import Image
R="/home/erutheone/project/mafia-builder-city-clean/Tools/juge-visuel/ecran-principal/r12-2026-12-22/"
ref=Image.open(R+"ecran-canon-propre.png"); c24=Image.open(R+"captures/district-1080x2400.png")
print("ref",ref.size,"c24",c24.size)
# haut gauche argent
ref.crop((0,0,400,200)).resize((800,400),Image.NEAREST).save(R+"mesures/c_ref_argent.png")
c24.crop((0,0,367,184)).resize((734,368),Image.NEAREST).save(R+"mesures/c_jeu_argent.png")
# bande district + lien
c24.crop((0,220,600,330)).resize((1200,220),Image.NEAREST).save(R+"mesures/c_jeu_bande_lien.png")
# libelles+badges
c24.crop((180,600,1000,980)).save(R+"mesures/c_jeu_libelles.png")
# dock
ref.crop((0,1850,1176,2091)).save(R+"mesures/c_ref_dock.png")
c24.crop((0,2150,1080,2400)).save(R+"mesures/c_jeu_dock.png")
