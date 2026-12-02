--
-- Table structure for table `char_campaign_ops`
-- (quest rework C5 CO5: a char's cleared-op tally, one row per op the char has cleared. `op_id` is the mission-log-8
--  id of the op (0-511, the nation encoded in the id: (B)=(S)+170, (W)=(S)+340); `clears` is how many times this char
--  has reported it. The x16 unlock reads the nation's server-wide all-time total, SUM(clears) over all chars for the
--  op_id. Written by the live ops host at a report (XI.Zone.LiveCampaignOps.AddCharClear); no rows exist until an op's
--  client id is decoded and the op becomes playable.)
--

DROP TABLE IF EXISTS `char_campaign_ops`;
CREATE TABLE IF NOT EXISTS `char_campaign_ops` (
  `charid`     int(10) unsigned NOT NULL,
  `op_id`      smallint(5) unsigned NOT NULL,
  `clears`     int(10) unsigned NOT NULL DEFAULT 0,
  `updated_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`charid`, `op_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
