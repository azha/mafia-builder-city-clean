#!/bin/zsh
# Mesure CROISÉE statut (GET /v1/me/internal-affairs/actors) × bande (POST …/intel) par niveau de
# soupçon, BORNÉE au compte jetable : UPDATE sur LA cible de l'avocat de CE player_id uniquement,
# caisse regarnie entre deux achats (800000 débités par achat).
PID=$1; LAW=$2; T=$3
psql_q() { docker exec mafia-clean-city-pg-1 psql -U mafia -d mafia_clean_city -t -A -c "$1"; }
echo "susp|coop|inv|disc|status_GET|http_POST|band_ou_code_POST"
tour() {
  psql_q "update internal_affairs_targets set suspicion_level=$1, cooperators='$2'::jsonb, investigation_id=$3, discovered_at=$4 where target_npc_id='$LAW';" >/dev/null
  psql_q "update economy_states set cash_cents=1000000 where player_id='$PID';" >/dev/null
  ST=$(curl -s -H "Authorization: Bearer $T" http://localhost/v1/me/internal-affairs/actors | python3 -c "import json,sys;a=json.load(sys.stdin)['payload']['data']['actors'];print(a[0]['status'] if a else 'VIDE')")
  K=$(python3 -c 'import uuid;print(uuid.uuid4())')
  R=$(curl -s -w '|%{http_code}' -X POST "http://localhost/v1/me/internal-affairs/actors/$LAW/intel" -H 'Content-Type: application/json' -H "Idempotency-Key: $K" -H "Authorization: Bearer $T" -d '{"actor_type":"lawyer"}')
  HTTP=${R##*|}; BODY=${R%|*}
  BAND=$(printf '%s' "$BODY" | python3 -c "import json,sys;d=json.load(sys.stdin)['payload'];print(d['data']['band'] if 'data' in d else d['error']['code'])")
  echo "$1|$2|$3|$4|$ST|$HTTP|$BAND"
}
tour 0.10 "[\"$PID\"]" null null
tour 0.29 "[\"$PID\"]" null null
tour 0.30 "[\"$PID\"]" null null
tour 0.45 "[]"         null null
tour 0.59 "[\"$PID\"]" null null
tour 0.60 "[\"$PID\"]" null null
tour 0.84 "[\"$PID\"]" null null
tour 0.85 "[\"$PID\"]" null null
