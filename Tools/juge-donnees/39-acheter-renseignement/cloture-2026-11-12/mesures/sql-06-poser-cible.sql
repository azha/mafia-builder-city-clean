-- BORNÉ au compte jetable : target_npc_id = l'avocat de CE player_id, rien d'autre.
-- suspicion_level 0.45 ⇒ bande 'watching' (0.30 ≤ 0.45 < 0.60, ia.tunables : intelBandCutWatching / openInvestigationThreshold)
-- cooperators VIDE d'abord (pour mesurer la divergence liste/achat)
insert into internal_affairs_targets (target_type, target_npc_id, suspicion_level, cooperators, weight_per_player, last_weekly_decay_at)
values ('lawyer', 'd4beb312-1b7e-40bb-a0ab-3bbfc06bc0d5', 0.45, '[]'::jsonb, '{}'::jsonb, now());
