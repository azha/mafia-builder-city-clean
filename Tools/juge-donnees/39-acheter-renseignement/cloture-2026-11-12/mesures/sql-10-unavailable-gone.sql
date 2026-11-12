-- BORNÉ au compte jetable : une enquête sur LA cible de l'avocat de ce player_id, puis discovered_at.
insert into ia_investigations (target_id, closes_at) values ('553878de-7f84-44d3-a82b-a506e35e0b9e', now() + interval '7 days');
update internal_affairs_targets set investigation_id = (select investigation_id from ia_investigations where target_id='553878de-7f84-44d3-a82b-a506e35e0b9e' limit 1),
       suspicion_level = 0.45, cooperators = '["01a1cfd0-4419-7a03-9a65-f91253c65c26"]'::jsonb, discovered_at = null
 where target_id = '553878de-7f84-44d3-a82b-a506e35e0b9e';
