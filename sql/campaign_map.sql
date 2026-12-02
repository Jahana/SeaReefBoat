-- MySQL dump 10.16  Distrib 10.2.8-MariaDB, for Win64 (AMD64)
--
-- Host: localhost    Database: dspdb
-- ------------------------------------------------------
-- Server version    10.2.8-MariaDB

--
-- Table structure for table `campaign_map`
--

DROP TABLE IF EXISTS `campaign_map`;
CREATE TABLE `campaign_map` (
  `id` tinyint(2) unsigned NOT NULL,
  `zoneid` smallint(3) unsigned NOT NULL DEFAULT 0,
  `isbattle` tinyint(1) unsigned NOT NULL DEFAULT 0,
  `nation` tinyint(2) unsigned NOT NULL DEFAULT 8,
  `heroism` tinyint(2) unsigned NOT NULL DEFAULT 0,
  `influence_sandoria` tinyint(3) unsigned NOT NULL DEFAULT 0,
  `influence_bastok` tinyint(3) unsigned NOT NULL DEFAULT 0,
  `influence_windurst` tinyint(3) unsigned NOT NULL DEFAULT 0,
  `influence_beastman` tinyint(3) unsigned NOT NULL DEFAULT 0,
  `current_fortifications` smallint(4) unsigned NOT NULL DEFAULT 0,
  `current_resources` smallint(4) unsigned NOT NULL DEFAULT 0,
  `max_fortifications` smallint(4) unsigned NOT NULL DEFAULT 0,
  `max_resources` smallint(4) unsigned NOT NULL DEFAULT 0,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `campaign_map`
--

-- The starting state: the retail campaign map of 2026-11-22 13:31 US Central (RetailTap capture
-- retailtap-20261122-113841, the 0x071 CAMPAIGN halves; tools/retailtap_campaign.py seed), ruling Q1 of 2026-11-23.
-- nation is xi.campaign.control (2 San d'Oria, 4 Bastok, 6 Windurst, 8 the region's beastmen). The battles start off.
-- The region flags that have no column are CampaignMap.SeedRegionFlags (src/XI.Map/CampaignMap.cs).
INSERT INTO `campaign_map` VALUES (0,80,0,2,0,250,0,0,0,300,283,300,300);
INSERT INTO `campaign_map` VALUES (1,81,0,2,15,227,0,0,37,108,76,137,100);
INSERT INTO `campaign_map` VALUES (2,82,0,2,9,250,0,0,13,146,100,150,100);
INSERT INTO `campaign_map` VALUES (3,83,0,8,12,250,0,0,84,117,100,150,100);
INSERT INTO `campaign_map` VALUES (4,84,0,2,11,250,0,0,18,108,94,150,100);
INSERT INTO `campaign_map` VALUES (5,85,0,8,0,0,0,0,250,300,219,300,219);
INSERT INTO `campaign_map` VALUES (6,175,0,2,10,250,0,0,4,130,78,142,100);
INSERT INTO `campaign_map` VALUES (7,87,0,4,0,0,250,0,0,281,24,300,100);
INSERT INTO `campaign_map` VALUES (8,88,0,4,9,0,237,0,22,121,82,148,100);
INSERT INTO `campaign_map` VALUES (9,89,0,4,6,0,250,0,0,150,129,150,129);
INSERT INTO `campaign_map` VALUES (10,90,0,8,18,0,245,0,103,117,133,135,133);
INSERT INTO `campaign_map` VALUES (11,91,0,4,7,0,250,0,0,145,99,150,100);
INSERT INTO `campaign_map` VALUES (12,92,0,8,0,0,0,0,250,300,277,300,277);
INSERT INTO `campaign_map` VALUES (13,171,0,4,14,0,233,0,53,64,141,102,141);
INSERT INTO `campaign_map` VALUES (14,94,0,6,0,0,0,250,0,292,95,300,100);
INSERT INTO `campaign_map` VALUES (15,95,0,6,10,0,0,217,84,103,115,148,118);
INSERT INTO `campaign_map` VALUES (16,96,0,6,8,0,0,235,19,131,109,149,142);
INSERT INTO `campaign_map` VALUES (17,97,0,8,15,0,0,109,214,141,78,144,100);
INSERT INTO `campaign_map` VALUES (18,98,0,8,8,0,0,84,250,150,139,150,149);
INSERT INTO `campaign_map` VALUES (19,99,0,8,0,0,0,24,250,300,275,300,275);
INSERT INTO `campaign_map` VALUES (20,164,0,6,7,0,0,242,12,141,0,141,100);
INSERT INTO `campaign_map` VALUES (21,136,0,8,7,0,0,0,250,200,84,200,100);
INSERT INTO `campaign_map` VALUES (22,137,0,8,5,0,0,0,250,183,114,204,138);
INSERT INTO `campaign_map` VALUES (23,138,0,8,5,0,0,5,250,250,250,250,250);
INSERT INTO `campaign_map` VALUES (24,155,0,8,2,0,0,0,250,250,250,250,250);
INSERT INTO `campaign_map` VALUES (25,156,0,6,2,0,0,244,131,41,58,64,58);

-- Dump completed on 2018-06-09 16:59:58
