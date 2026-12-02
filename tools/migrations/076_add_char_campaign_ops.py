import os
import re

import mariadb

TABLES = ("char_campaign_ops",)


def migration_name():
    return "Adding char_campaign_ops (quest rework C5 CO5: a char's cleared-op tally for the x16 unlocks)"


def check_preconditions(cur):
    return


def needs_to_run(cur):
    for table in TABLES:
        cur.execute("SHOW TABLES LIKE '" + table + "'")
        if not cur.fetchone():
            return True
    return False


# dbtool's migrate does not import sql/triggers.sql, so this brings an existing database's char_delete up to date
def char_delete_trigger():
    path = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "sql", "triggers.sql")
    with open(path, encoding="utf-8") as f:
        return re.search(r"CREATE TRIGGER char_delete\b.*?\bEND\b", f.read(), re.S).group(0)


def migrate(cur, db):
    try:
        cur.execute(
            """CREATE TABLE IF NOT EXISTS `char_campaign_ops` (
  `charid`     int(10) unsigned NOT NULL,
  `op_id`      smallint(5) unsigned NOT NULL,
  `clears`     int(10) unsigned NOT NULL DEFAULT 0,
  `updated_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`charid`, `op_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;"""
        )
        cur.execute("DROP TRIGGER IF EXISTS char_delete")
        cur.execute(char_delete_trigger())
        db.commit()
    except mariadb.Error as err:
        print("Something went wrong: {}".format(err))
