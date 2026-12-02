import mariadb

# quest rework C5 CO1 follow-up (dbtool campaign-reset carry): deliver the CO1 retail campaign
# seed (sql/campaign_map.sql, sql/campaign_nation.sql; RetailTap 2026-11-22) to a database still
# on the pre-CO1 all-zeros shipped state. This is paired with adding campaign_map/campaign_nation
# to dbtool.py's player_data protected list: once protected, dbtool update no longer re-imports
# the seed, so this migration is the one-time refresh path for an existing database. It is guarded
# to run ONLY against the old all-zeros state, so it never clobbers a live war (CO2 writes these
# tables at run time) and is a no-op on an already-seeded database.

# (id, zoneid, isbattle, nation, heroism, influence_sandoria, influence_bastok, influence_windurst,
#  influence_beastman, current_fortifications, current_resources, max_fortifications, max_resources)
CAMPAIGN_MAP = (
    (0, 80, 0, 2, 0, 250, 0, 0, 0, 300, 283, 300, 300),
    (1, 81, 0, 2, 15, 227, 0, 0, 37, 108, 76, 137, 100),
    (2, 82, 0, 2, 9, 250, 0, 0, 13, 146, 100, 150, 100),
    (3, 83, 0, 8, 12, 250, 0, 0, 84, 117, 100, 150, 100),
    (4, 84, 0, 2, 11, 250, 0, 0, 18, 108, 94, 150, 100),
    (5, 85, 0, 8, 0, 0, 0, 0, 250, 300, 219, 300, 219),
    (6, 175, 0, 2, 10, 250, 0, 0, 4, 130, 78, 142, 100),
    (7, 87, 0, 4, 0, 0, 250, 0, 0, 281, 24, 300, 100),
    (8, 88, 0, 4, 9, 0, 237, 0, 22, 121, 82, 148, 100),
    (9, 89, 0, 4, 6, 0, 250, 0, 0, 150, 129, 150, 129),
    (10, 90, 0, 8, 18, 0, 245, 0, 103, 117, 133, 135, 133),
    (11, 91, 0, 4, 7, 0, 250, 0, 0, 145, 99, 150, 100),
    (12, 92, 0, 8, 0, 0, 0, 0, 250, 300, 277, 300, 277),
    (13, 171, 0, 4, 14, 0, 233, 0, 53, 64, 141, 102, 141),
    (14, 94, 0, 6, 0, 0, 0, 250, 0, 292, 95, 300, 100),
    (15, 95, 0, 6, 10, 0, 0, 217, 84, 103, 115, 148, 118),
    (16, 96, 0, 6, 8, 0, 0, 235, 19, 131, 109, 149, 142),
    (17, 97, 0, 8, 15, 0, 0, 109, 214, 141, 78, 144, 100),
    (18, 98, 0, 8, 8, 0, 0, 84, 250, 150, 139, 150, 149),
    (19, 99, 0, 8, 0, 0, 0, 24, 250, 300, 275, 300, 275),
    (20, 164, 0, 6, 7, 0, 0, 242, 12, 141, 0, 141, 100),
    (21, 136, 0, 8, 7, 0, 0, 0, 250, 200, 84, 200, 100),
    (22, 137, 0, 8, 5, 0, 0, 0, 250, 183, 114, 204, 138),
    (23, 138, 0, 8, 5, 0, 0, 5, 250, 250, 250, 250, 250),
    (24, 155, 0, 8, 2, 0, 0, 0, 250, 250, 250, 250, 250),
    (25, 156, 0, 6, 2, 0, 0, 244, 131, 41, 58, 64, 58),
)

# (id, reconnaissance, morale, prosperity)  -- Sandoria, Bastok, Windurst, Orcish, Quadav, Yagudo, Kindred
CAMPAIGN_NATION = (
    (0, 2, 95, 98),
    (1, 10, 95, 98),
    (2, 1, 63, 87),
    (3, 10, 95, 98),
    (4, 6, 100, 100),
    (5, 2, 100, 100),
    (6, 9, 100, 100),
)

# The nine war-state columns. The pre-CO1 shipped seed has all nine = 0 in every region; the CO1
# seed and any CO2-mutated live war have at least one nonzero. That is the guard signature.
_NONZERO_PREDICATE = (
    "heroism<>0 OR influence_sandoria<>0 OR influence_bastok<>0 OR influence_windurst<>0 "
    "OR influence_beastman<>0 OR current_fortifications<>0 OR current_resources<>0 "
    "OR max_fortifications<>0 OR max_resources<>0"
)


def migration_name():
    return "Seeding the CO1 retail campaign map on a pre-CO1 all-zeros database (quest rework C5 CO1 follow-up)"


def check_preconditions(cur):
    return


def needs_to_run(cur):
    cur.execute("SELECT COUNT(*) FROM campaign_map")
    (rows,) = cur.fetchone()
    if rows != len(CAMPAIGN_MAP):
        return False
    cur.execute("SELECT COUNT(*) FROM campaign_map WHERE " + _NONZERO_PREDICATE)
    (nonzero,) = cur.fetchone()
    return nonzero == 0


def migrate(cur, db):
    try:
        for row in CAMPAIGN_MAP:
            (rid, zoneid, isbattle, nation, heroism, inf_s, inf_b, inf_w, inf_x,
             cur_fort, cur_res, max_fort, max_res) = row
            cur.execute(
                "UPDATE `campaign_map` SET `zoneid`=?, `isbattle`=?, `nation`=?, `heroism`=?, "
                "`influence_sandoria`=?, `influence_bastok`=?, `influence_windurst`=?, "
                "`influence_beastman`=?, `current_fortifications`=?, `current_resources`=?, "
                "`max_fortifications`=?, `max_resources`=? WHERE `id`=?",
                (zoneid, isbattle, nation, heroism, inf_s, inf_b, inf_w, inf_x,
                 cur_fort, cur_res, max_fort, max_res, rid),
            )
        for (nid, recon, morale, prosperity) in CAMPAIGN_NATION:
            cur.execute(
                "UPDATE `campaign_nation` SET `reconnaissance`=?, `morale`=?, `prosperity`=? "
                "WHERE `id`=?",
                (recon, morale, prosperity, nid),
            )
        db.commit()
    except mariadb.Error as err:
        print("Something went wrong: {}".format(err))
