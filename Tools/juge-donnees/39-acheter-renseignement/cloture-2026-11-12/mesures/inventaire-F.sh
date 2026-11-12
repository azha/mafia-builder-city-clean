#!/bin/zsh
# Usages de CHAQUE champ de DTO, dans les fichiers de l'écran au commit b2e06399, avec le site.
# Contrôle POSITIF : `band` DOIT sortir ≥ 1 (site connu, ForensicScreenController.cs:204).
R=/home/erutheone/project/mafia-unity-C1-renseignement
S=b2e06399
FICH=(Assets/Scripts/Operational/Forensic/ForensicScreenController.cs Assets/Scripts/Operational/Forensic/ForensicClient.cs Assets/Scripts/Operational/Forensic/ForensicDtos.cs)
for ch in actorRef actorType status purchaseId band costCents intelCostCents PrixServiCents actor_type; do
  n=0
  for f in $FICH; do
    c=$(cd $R && git show $S:$f | grep -cE "[.{ ]$ch\b" )
    n=$((n+c))
    if [ "$c" -gt 0 ]; then
      (cd $R && git show $S:$f | grep -nE "[.{ ]$ch\b" | sed "s|^|$ch\t${f:t}:|")
    fi
  done
  echo "TOTAL\t$ch\t$n"
done
