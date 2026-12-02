-- MySQL dump 10.16  Distrib 10.2.8-MariaDB, for Win64 (AMD64)
--
-- Host: localhost    Database: dspdb
-- ------------------------------------------------------
-- Server version    10.2.8-MariaDB

--
-- Table structure for table `campaign_nation`
--

DROP TABLE IF EXISTS `campaign_nation`;
CREATE TABLE `campaign_nation` (
  `id` tinyint(2) unsigned NOT NULL,
  `reconnaissance` tinyint(2) unsigned NOT NULL DEFAULT 0,
  `morale` tinyint(3) unsigned NOT NULL DEFAULT 0,
  `prosperity` tinyint(2) unsigned NOT NULL DEFAULT 0,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `campaign_nation`
--

-- The starting state: the retail campaign map of 2026-11-22 13:31 US Central (RetailTap capture
-- retailtap-20261122-113841, the 0x071 CAMPAIGN halves; tools/retailtap_campaign.py seed), ruling Q1 of 2026-11-23.
-- The 14 bits of each army's 0x071 word that have no column: CampaignMap.SeedArmyUnknown (src/XI.Map/CampaignMap.cs).
INSERT INTO `campaign_nation` VALUES (0,2,95,98); -- Sandoria
INSERT INTO `campaign_nation` VALUES (1,10,95,98); -- Bastok
INSERT INTO `campaign_nation` VALUES (2,1,63,87); -- Windurst
INSERT INTO `campaign_nation` VALUES (3,10,95,98); -- Orcish
INSERT INTO `campaign_nation` VALUES (4,6,100,100); -- Quadav
INSERT INTO `campaign_nation` VALUES (5,2,100,100); -- Yagudo
INSERT INTO `campaign_nation` VALUES (6,9,100,100); -- Kindred

-- Dump completed on 2018-06-09 17:04:32
