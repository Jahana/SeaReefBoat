import mariadb

# quest rework C5 CO7: the two San d'Oria campaign instanced ops' instance_list rows (Everbloom Hollow, zone 86). The
# C# InstanceScripts BraveDawnI (8603) / PitSpiderI (8604) bind to these rows; InstanceScript registration refuses a
# script whose instanceid has no instance_list row, so an existing database needs these inserted. Idempotent: it adds
# only the rows that are missing, matching sql/instance_list.sql.

ROWS = (
    # (instanceid, instance_name, instance_zone, entrance_zone, overlay_id, time_limit,
    #  start_x, start_y, start_z, start_rot, music_day, music_night, battlesolo, battlemulti)
    (8603, "brave_dawn_i", 86, 80, None, 30, 420.310, -0.840, 379.570, 0, None, None, None, None),
    (8604, "pit_spider_i", 86, 80, None, 30, -293.900, 10.130, -98.980, 0, None, None, None, None),
)

IDS = tuple(r[0] for r in ROWS)


def migration_name():
    return "Adding the campaign instanced-ops instance_list rows (quest rework C5 CO7: Brave Dawn I 8603, Pit Spider I 8604)"


def check_preconditions(cur):
    return


def needs_to_run(cur):
    cur.execute(
        "SELECT COUNT(*) FROM instance_list WHERE instanceid IN (%s)"
        % ",".join(str(i) for i in IDS)
    )
    (present,) = cur.fetchone()
    return present < len(IDS)


def migrate(cur, db):
    try:
        for row in ROWS:
            cur.execute(
                "INSERT IGNORE INTO `instance_list` "
                "(`instanceid`,`instance_name`,`instance_zone`,`entrance_zone`,`overlay_id`,`time_limit`,"
                "`start_x`,`start_y`,`start_z`,`start_rot`,`music_day`,`music_night`,`battlesolo`,`battlemulti`) "
                "VALUES (?,?,?,?,?,?,?,?,?,?,?,?,?,?)",
                row,
            )
        db.commit()
    except mariadb.Error as err:
        print("Something went wrong: {}".format(err))
