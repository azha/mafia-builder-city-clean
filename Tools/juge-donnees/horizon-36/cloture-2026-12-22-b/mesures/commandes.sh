#!/usr/bin/env bash
# Juge données ⊥ — ㊱ L'horizon des possibles — clôture — 2026-12-22 (dossier b)
# Stack locale de dev, /health 200, back git_sha 64537793ca928205ab61b50e3226110b6f21e243 (built_at 2026-12-21T21:59:52Z,
# lu dans response_meta.server_build_ref de CHAQUE corps de ce répertoire).
# ⚠️ Aucun jeton, callsign ni player_id n'est écrit dans ce répertoire : $TOKEN et $CS vivent dans le scratchpad de session.

set -e
SCR="$HOME/.cache/claude-tmp/.../scratchpad"   # hors dépôt
D="$(cd "$(dirname "$0")" && pwd)"

# 1) compte frais — Idempotency-Key REQUIS (auth.controller.ts:257 `@Idempotent({ required: true })`) ;
#    jeton à payload.data.access_token (c'est là que le client le lit, AuthClient.cs:50).
KEY=$(python3 -c 'import uuid;print(uuid.uuid4())'); CS="jd36b$(date +%s)"
# ⚠️ FIDÉLITÉ DE LA TRACE : la session a d'abord lancé, par erreur, un POST signup parasite avec la MÊME
#    `Idempotency-Key` et un corps bidon (`--form-string x=y`), sortie jetée dans /dev/null. Il est consigné
#    plutôt que gommé : la clé d'idempotence ayant déjà été vue par le back, le 201 ci-dessous pourrait en
#    théorie être un REJEU. Il ne l'est pas — le corps rendu porte le `callsign` demandé et le compte créé
#    est à `rule_vocabulary_tier = 1` avec 0 carte, l'état d'un compte neuf. Pour rejouer proprement :
#    supprimer cette ligne de commentaire et n'émettre QUE le curl ci-dessous.
curl -s -X POST http://localhost/v1/auth/signup -H 'Content-Type: application/json' \
  -H "Idempotency-Key: $KEY" -d "{\"callsign\":\"$CS\",\"password\":\"pw-$CS-9xQ\"}" -o "$SCR/signup.json" -w 'HTTP=%{http_code}\n'
# -> HTTP=201
python3 -c "import json;print(json.load(open('$SCR/signup.json'))['payload']['data']['access_token'])" > "$SCR/token.txt"
TOKEN=$(cat "$SCR/token.txt")

# 2) session/open — client_version REQUIS (session.controller.ts:60-72). C'est le SEUL déclencheur de surfaçage
#    des cartes (HorizonCardSurfacingService.onApplicationBootstrap -> bus.onSessionOpened, :90-99).
curl -s -X POST http://localhost/v1/session/open -H 'Content-Type: application/json' \
  -H "Authorization: Bearer $TOKEN" -d '{"client_version":"jd-36b"}' -o "$SCR/session-open.json" -w 'HTTP=%{http_code}\n'
# -> HTTP=200

# 3) les routes de LECTURE joueur du domaine, sur ce compte frais
for r in "meta/horizon-feed" "meta/complexity-budget" "meta/capability-debts" "meta/pressure" \
         "meta/benchmark" "meta/horizon/execution-plans" "meta/task-categories" "exceptions/queue"; do
  f=$(echo "$r" | tr '/' '-')
  curl -s -H "Authorization: Bearer $TOKEN" "http://localhost/v1/$r" -o "$D/$f.json" -w "$r HTTP=%{http_code}\n"
done
# -> meta/horizon-feed HTTP=200                 {"cards": []}
#    meta/complexity-budget HTTP=200            cap / free_units / delegation_hints
#    meta/capability-debts HTTP=200
#    meta/pressure HTTP=200                     decisions_remaining / decisions_this_session_display / pressure_tier
#    meta/benchmark HTTP=200                    metrics / quota_max / quota_remaining
#    meta/horizon/execution-plans HTTP=422      (GET avec @Query obligatoire — voir rapport.md §Non vérifié)
#    meta/task-categories HTTP=200              delegated / structural_decisions / task_categories
#    exceptions/queue HTTP=200                  exceptions=1 (descriptor onboarding.preseed_exception.card),
#                                               backlog_badge=false, queue_pressure_band=normal.
#       ⚠️ exceptions-queue.json a été SUPPRIMÉ de ce répertoire : cette route n'appartient pas au domaine de
#          l'écran (mesurée seulement pour dimensionner le feed vide) et son corps porte des identifiants
#          d'entités — borne du dossier « aucun identifiant dans les fichiers du dossier ». Le compte ci-dessus
#          est la seule chose qui sert au rapport. Aucun corps n'a été retouché : le fichier est retiré, pas maquillé.

# 4) relecture du feed (2e GET) — contrôle de la transition unseen->seen : corps IDENTIQUE, cards toujours [].
curl -s -H "Authorization: Bearer $TOKEN" http://localhost/v1/meta/horizon-feed | python3 -c 'import json,sys;print(json.load(sys.stdin)["payload"]["data"])'
# -> {'cards': []}   (meta-horizon-feed.json est ce 2e corps ; le 1er, identique, n'a pas été conservé)

# 5) le bundle i18n, dans les DEUX locales des captures
for L in en fr; do
  curl -s -H "Authorization: Bearer $TOKEN" "http://localhost/v1/i18n/bundle?locale=$L" -o "$D/i18n-bundle-$L.json"
done
# -> 2365 clés servies dans chaque locale ; locale rendue = en / fr respectivement.
#    20 clés capability.* servies (vocab_tier_3..6 : name/desc + 3 predicate.*)
#    30 clés horizon.* servies
#    7 clés demandées par HorizonScreenController.cs ABSENTES des deux bundles — voir rapport.md §Défauts D1/D2.

# 6) SQL — SELECT seul (borne du dossier). Rôle `mafia` (docker-compose.yml:21).
Q() { docker exec mafia-clean-city-pg-1 psql -U mafia -d mafia_clean_city -At -c "$1"; }
Q "SELECT rule_vocabulary_tier FROM player_progression_state WHERE player_id='<PID masqué>'"
# -> 1        (compte frais ; aucune capacité LIVE n'a son CURRENT_VOCAB_TIER_IS satisfait : T3 exige 2)
Q "SELECT count(*) FROM possibility_horizon_cards WHERE player_id='<PID masqué>'"
# -> 0
Q "SELECT view_status, count(*) FROM possibility_horizon_cards GROUP BY 1 ORDER BY 1"
# -> unseen|6  seen|12  deferred|5  adopted|41        (64 lignes, TOUS joueurs confondus)
Q "SELECT count(*) FROM possibility_horizon_cards WHERE deferred_until_game_day IS NOT NULL"
# -> 0        (la colonne de la mig 0225 n'a encore AUCUNE ligne écrite)
Q "SELECT column_name FROM information_schema.columns WHERE table_name='possibility_horizon_cards' ORDER BY ordinal_position"
# -> card_id player_id capability_id surfaced_at view_status adopted_at predicate_regressed dismissed_at
#    surfaced_predicate_snapshot deferred_until_game_day        (10 colonnes)
Q "SELECT column_name FROM information_schema.columns WHERE table_name='capability_adoptions' ORDER BY ordinal_position"
# -> player_id capability_id adopted_at card_id free_units_at_adoption game_tick        (6 colonnes)
