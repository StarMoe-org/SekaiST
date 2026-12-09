using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai
{
	public sealed class CachedMaserDataAllFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.CachedMaserDataAll>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public CachedMaserDataAllFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "gameCharacters", 0 },
				{ "outsideCharacters", 1 },
				{ "unitProfiles", 2 },
				{ "actionSets", 3 },
				{ "areas", 4 },
				{ "character2ds", 5 },
				{ "cards", 6 },
				{ "bonds", 7 },
				{ "bondRewards", 8 },
				{ "skills", 9 },
				{ "cardEpisodes", 10 },
				{ "cardRarities", 11 },
				{ "cardSupplies", 12 },
				{ "cardSupplyGroups", 13 },
				{ "musicAlls", 14 },
				{ "musicCollaborations", 15 },
				{ "musicDifficulties", 16 },
				{ "musicTags", 17 },
				{ "releaseConditions", 18 },
				{ "playLevelScores", 19 },
				{ "shops", 20 },
				{ "shopItems", 21 },
				{ "areaItems", 22 },
				{ "areaItemLevels", 23 },
				{ "materials", 24 },
				{ "ingamePlayLevels", 25 },
				{ "ingameNotes", 26 },
				{ "ingameNoteJudges", 27 },
				{ "ingameCombos", 28 },
				{ "ingameCutins", 29 },
				{ "ingameJudgeFrames", 30 },
				{ "customProfileGachaTabs", 31 },
				{ "practiceTickets", 32 },
				{ "skillPracticeTickets", 33 },
				{ "levels", 34 },
				{ "unitStoryEpisodeGroups", 35 },
				{ "unitStories", 36 },
				{ "specialStories", 37 },
				{ "configs", 38 },
				{ "costume3ds", 39 },
				{ "costume3dModels", 40 },
				{ "costume3dModelNotAvailablePatterns", 41 },
				{ "defaultAccessoryCostume3dModels", 42 },
				{ "defaultAccessoryCostume3dModelsByIdAndUnitType", 43 },
				{ "cardCostume3ds", 44 },
				{ "costume2ds", 45 },
				{ "customProfileCollectionResourceUnits", 46 },
				{ "topics", 47 },
				{ "ruleSlides", 48 },
				{ "liveStages", 49 },
				{ "multiLiveLobbies", 50 },
				{ "masterLessons", 51 },
				{ "masterLessonTableByRarity", 52 },
				{ "masterLessonRewards", 53 },
				{ "cardSkillCosts", 54 },
				{ "cardExchangeResources", 55 },
				{ "materialExchanges", 56 },
				{ "jewelBehavior", 57 },
				{ "boostItems", 58 },
				{ "googleAchievements", 59 },
				{ "stamps", 60 },
				{ "characterRanks", 61 },
				{ "characterRankTableByCharacterId", 62 },
				{ "characterMissionTypeOrders", 63 },
				{ "musicVocals", 64 },
				{ "musicAchievements", 65 },
				{ "musicDanceMembers", 66 },
				{ "systemLive2ds", 67 },
				{ "bondsLive2ds", 68 },
				{ "bondsRankUpLive2ds", 69 },
				{ "normalMissions", 70 },
				{ "beginnerMissions", 71 },
				{ "beginnerMissionV2s", 72 },
				{ "honorMissions", 73 },
				{ "honorMissionTypeOrders", 74 },
				{ "liveMissions", 75 },
				{ "eventMissions", 76 },
				{ "eventMissionSelectableRewards", 77 },
				{ "liveMissionPeriods", 78 },
				{ "penlights", 79 },
				{ "penlightColors", 80 },
				{ "areaPlaylists", 81 },
				{ "tip", 82 },
				{ "gachaCeilItems", 83 },
				{ "gachaCeilExchangeSummaries", 84 },
				{ "playerRankRewards", 85 },
				{ "characterProfiles", 86 },
				{ "honors", 87 },
				{ "honorGroups", 88 },
				{ "challengeLives", 89 },
				{ "challengeLiveDecks", 90 },
				{ "challengeLiveStages", 91 },
				{ "challengeLiveStageExs", 92 },
				{ "challengeLiveHighScoreRewards", 93 },
				{ "challengeLiveCharacters", 94 },
				{ "challengeLivePlayDayRewardPeriods", 95 },
				{ "virtualLiveCheerMessages", 96 },
				{ "virtualLiveCheerMessageDisplayLimits", 97 },
				{ "panelMissionCampaigns", 98 },
				{ "wordings", 99 },
				{ "avatarAccessories", 100 },
				{ "avatarCostumes", 101 },
				{ "avatarMotions", 102 },
				{ "avatarSkinColors", 103 },
				{ "avatarCoordinates", 104 },
				{ "virtualShops", 105 },
				{ "virtualShopItems", 106 },
				{ "virtualItems", 107 },
				{ "gameCharacterUnits", 108 },
				{ "ngWordsArray", 109 },
				{ "gameCharacterUnitById", 110 },
				{ "gameCharacterUnitsCorrespondenceTableForGameCharacterId", 111 },
				{ "gameCharacterUnitsCorrespondenceTableForUnitType", 112 },
				{ "character3ds", 113 },
				{ "billingShopItems", 114 },
				{ "billingShopItemGroups", 115 },
				{ "billingShopItemExchangeCosts", 116 },
				{ "billingProducts", 117 },
				{ "colorfulPasses", 118 },
				{ "colorfulPassV2s", 119 },
				{ "liveMissionPasses", 120 },
				{ "loginBonuses", 121 },
				{ "beginnerLoginBonuses", 122 },
				{ "beginnerLoginBonusSummaries", 123 },
				{ "limitedLoginBonuses", 124 },
				{ "loginBonusLive2ds", 125 },
				{ "gachaTickets", 126 },
				{ "facilities", 127 },
				{ "boosts", 128 },
				{ "episodeCharacters", 129 },
				{ "episodeBackgroundMusics", 130 },
				{ "episodeMusicVideoCostumes", 131 },
				{ "events", 132 },
				{ "eventMusics", 133 },
				{ "cheerfulCarnivalSummaries", 134 },
				{ "cheerfulCarnivalTeams", 135 },
				{ "cheerfulCarnivalPartyNames", 136 },
				{ "cheerfulCarnivalCharacterPartyNames", 137 },
				{ "cheerfulCarnivalLiveTeamPointBonuses", 138 },
				{ "cheerfulCarnivalResultRewards", 139 },
				{ "eventDeckBonuses", 140 },
				{ "eventCorrespondenceTableForEventDeckBonuses", 141 },
				{ "eventShuffleUnitBonuses", 142 },
				{ "eventCorrespondenceTableForEventShuffleUnitBonuses", 143 },
				{ "eventRarityBonusRates", 144 },
				{ "eventRarityBonusRateCorrespondenceTableForBonusRates", 145 },
				{ "eventItems", 146 },
				{ "eventStories", 147 },
				{ "eventStoryEpisodes", 148 },
				{ "eventExchangeSummaries", 149 },
				{ "preliminaryTournaments", 150 },
				{ "materialExchangeSummaries", 151 },
				{ "homeExchangeButtons", 152 },
				{ "eventStoryUnits", 153 },
				{ "eventCards", 154 },
				{ "eventBreakTimes", 155 },
				{ "eventBreakTimeMysekaiStaminas", 156 },
				{ "boostPresents", 157 },
				{ "boostPresentCosts", 158 },
				{ "appeals", 159 },
				{ "gameCharacterUnit3dMotions", 160 },
				{ "streamingLiveBgms", 161 },
				{ "customProfileTextColors", 162 },
				{ "customProfileResourcesTable", 163 },
				{ "customProfileCharacterIconResources", 164 },
				{ "customProfileMaterialResources", 165 },
				{ "customProfileUserInterfaceIconResources", 166 },
				{ "customProfileMemberResourceExcludeCards", 167 },
				{ "customProfileTextFonts", 168 },
				{ "customProfileGachas", 169 },
				{ "customProfileGachaShops", 170 },
				{ "collectionShopTabs", 171 },
				{ "streamingLiveTickets", 172 },
				{ "bondsHonorWords", 173 },
				{ "honorBackgrounds", 174 },
				{ "honorWords", 175 },
				{ "friendInvitationCampaigns", 176 },
				{ "omikujis", 177 },
				{ "omikujiGroups", 178 },
				{ "omikujiCosts", 179 },
				{ "omikujiRates", 180 },
				{ "omikujiRewards", 181 },
				{ "bondsHonors", 182 },
				{ "specialSeasons", 183 },
				{ "specialSeasonAreas", 184 },
				{ "virtualBoothShops", 185 },
				{ "ingameNoteJudgeTechnicalScores", 186 },
				{ "clientConfigs", 187 },
				{ "rankMatchPenalties", 188 },
				{ "rankMatchPlacements", 189 },
				{ "rankMatchBonusPointConditiones", 190 },
				{ "rankMatchTiers", 191 },
				{ "rankMatchGrades", 192 },
				{ "rankMatchClasses", 193 },
				{ "rankMatchSeasons", 194 },
				{ "rankMatchTierBonusPoints", 195 },
				{ "virtualLivePamphlets", 196 },
				{ "rankMatchSeasonTierMusicPlayLevels", 197 },
				{ "musicAssetVariants", 198 },
				{ "musicCategories", 199 },
				{ "musicOriginals", 200 },
				{ "limitedTitleScreens", 201 },
				{ "characterMissionV2s", 202 },
				{ "characterMissionV2ExJsons", 203 },
				{ "characterMissionV2ParameterGroup", 204 },
				{ "characterMissionV2AreaItem", 205 },
				{ "paidVirtualLives", 206 },
				{ "streamingLiveArchives", 207 },
				{ "paidVirtualLiveShopItems", 208 },
				{ "streamingLiveCategory", 209 },
				{ "paidVirtualLiveShopItemGroups", 210 },
				{ "limitedTimeMusics", 211 },
				{ "worldBloomChapterRankingRewardRanges", 212 },
				{ "virtualItemRelations", 213 },
				{ "virtualLiveCheerMessageRelations", 214 },
				{ "worldBlooms", 215 },
				{ "another3dmvCutIns", 216 },
				{ "worldBloomSupportDeckBonuses", 217 },
				{ "cardExtras", 218 },
				{ "subGameCharacters", 219 },
				{ "musicSoundTracks", 220 },
				{ "musicSoundTrackCategories", 221 },
				{ "adRewards", 222 },
				{ "characterArchiveVoices", 223 },
				{ "characterArchiveVoiceTags", 224 },
				{ "billingShopTabParents", 225 },
				{ "billingShopTabChildren", 226 },
				{ "liveClearVoices", 227 },
				{ "materialAutoExchangeVocals", 228 },
				{ "areaSpiritWorldTrees", 229 },
				{ "areaDecorations", 230 },
				{ "storyMissions", 231 },
				{ "serialCodeCampaigns", 232 },
				{ "serialCodeItems", 233 },
				{ "virtualShopItemFirstPurchaseBonuses", 234 },
				{ "subGameCharacterPenlightColors", 235 },
				{ "characterArchiveMysekaiCharacterTalkGroups", 236 },
				{ "worldBloomSupportDeckUnitEventLimitedBonuses", 237 },
				{ "characterArchiveMysekaiCharacterTalkGroupTags", 238 },
				{ "birthdayParties", 239 },
				{ "birthdayPartyDeliveryRewards", 240 },
				{ "birthdayPartyDeliveryTotalRewards", 241 },
				{ "birthdayPartyDeliveryPointBonuses", 242 },
				{ "birthdayPartyMysekaiFixtures", 243 },
				{ "birthdayPartyScenarios", 244 },
				{ "playerFrames", 245 },
				{ "playerFrameGroups", 246 },
				{ "playerFrameParts", 247 },
				{ "worldBloomCostume2ds", 248 },
				{ "oneTimeBehaviors", 249 },
				{ "eventHonorBonuses", 250 },
				{ "eventSkillScoreUpLimits", 251 },
				{ "eventCardBonusLimits", 252 },
				{ "eventMysekaiFixtureGameCharacterPerformanceBonusLimits", 253 },
				{ "eventTotalPowerLimits", 254 },
				{ "virtualLiveGroups", 255 },
				{ "virtualLiveTransitionItems", 256 },
				{ "collaborationModes", 257 },
				{ "customMusicScoreTags", 258 },
				{ "customMusicScoreDifficultyPlayLevels", 259 },
				{ "customMusicScoreOfficialCreatorProfiles", 260 },
				{ "customMusicScoreOfficialCreators", 261 },
				{ "mysekaiSystemFixtures", 262 },
				{ "mysekaiSystemFixtureTypeIcons", 263 },
				{ "mysekaiFixtures", 264 },
				{ "mysekaiCustomFixtures", 265 },
				{ "mysekaiFixturePlants", 266 },
				{ "mysekaiFixtureTags", 267 },
				{ "mysekaiFixtureTagGroups", 268 },
				{ "mysekaiFixtureTabViews", 269 },
				{ "mysekaiFixtureMainGenres", 270 },
				{ "mysekaiFixtureSubGenres", 271 },
				{ "mysekaiFixturePlayerTimelines", 272 },
				{ "mysekaiSiteMysekaiPhenomenaSounds", 273 },
				{ "mysekaiCharacterTalkTweetAfterEditHousingLayouts", 274 },
				{ "mysekaiItemTabs", 275 },
				{ "mysekaiMaterialTabs", 276 },
				{ "mysekaiToolTabs", 277 },
				{ "mysekaiMaterials", 278 },
				{ "mysekaiSites", 279 },
				{ "mysekaiSiteLevels", 280 },
				{ "mysekaiSiteGroups", 281 },
				{ "mysekaiSiteLayouts", 282 },
				{ "mysekaiSiteBgms", 283 },
				{ "mysekaiPhenomenas", 284 },
				{ "mysekaiPhenomenaBackgroundColors", 285 },
				{ "mysekaiPhenomenaGroups", 286 },
				{ "mysekaiPhenomenaBgms", 287 },
				{ "mysekaiFixturePutSounds", 288 },
				{ "mysekaiRefreshTimePeriods", 289 },
				{ "mysekaiReleaseConditionIcons", 290 },
				{ "mysekaiRankReleases", 291 },
				{ "mysekaiFixturePutLimitLevels", 292 },
				{ "mysekaiSiteHarvestFixtures", 293 },
				{ "mysekaiSiteBulkHarvests", 294 },
				{ "mysekaiSiteBulkHarvestTargets", 295 },
				{ "mysekaiSiteBulkHarvestTargetGroups", 296 },
				{ "mysekaiShops", 297 },
				{ "mysekaiShopCosts", 298 },
				{ "mysekaiStaminas", 299 },
				{ "mysekaiStaminaRecovery", 300 },
				{ "mysekaiCharacterTalks", 301 },
				{ "mysekaiTutorialTalks", 302 },
				{ "mysekaiTutorialCutScenes", 303 },
				{ "mysekaiTutorialMysekaiCharacterTalkFixtureUniques", 304 },
				{ "mysekaiCutScenes", 305 },
				{ "mysekaiCharacterTalkTogetherCommunications", 306 },
				{ "mysekaiCharacterTalkMotions", 307 },
				{ "mysekaiCharacterTalkNoTalkMysekaiFixtureActions", 308 },
				{ "mysekaiCharacterTalkActionPoints", 309 },
				{ "mysekaiCharacterTalkTweets", 310 },
				{ "mysekaiCharacterTalkTweetGreetings", 311 },
				{ "mysekaiPhenomenaTimePeriodTypeIntValues", 312 },
				{ "mysekaiCharacterTalkTweetGreetingConditions", 313 },
				{ "mysekaiCharacterTalkTweetWithoutRelatedTalks", 314 },
				{ "mysekaiCharacterTalkTweetHousingRoomSiteEntries", 315 },
				{ "mysekaiCharacterTalkConditions", 316 },
				{ "mysekaiCharacterTalkConditionGroups", 317 },
				{ "mysekaiCharacterTalkFixtureCommonTweetGroups", 318 },
				{ "mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups", 319 },
				{ "mysekaiCharacterTalkFixtureCommons", 320 },
				{ "mysekaiCharacterTalkFixtureTimelines", 321 },
				{ "mysekaiCharacterTalkSomeCharacterTalks", 322 },
				{ "mysekaiCharacterTalkPreActions", 323 },
				{ "mysekaiCharacterTalkTerms", 324 },
				{ "mysekaiCharacterTalkFixtureTogetherCommunications", 325 },
				{ "mysekaiPhotoGameCharacterUnitCalls", 326 },
				{ "mysekaiBlueprints", 327 },
				{ "mysekaiBlueprintTerms", 328 },
				{ "mysekaiBlueprintMysekaiMaterialCosts", 329 },
				{ "mysekaiBlueprintTermMysekaiMaterialCosts", 330 },
				{ "penlightUnits", 331 },
				{ "mysekaiGameCharacterUnitGroups", 332 },
				{ "mysekaiTools", 333 },
				{ "mysekaiItems", 334 },
				{ "mysekaiGates", 335 },
				{ "mysekaiGateLevels", 336 },
				{ "mysekaiGateMaterialGroups", 337 },
				{ "mysekaiGateCharacterVisitCountRates", 338 },
				{ "mysekaiGateCharacterLotteries", 339 },
				{ "mysekaiGateSkins", 340 },
				{ "mysekaiGateCommonSkins", 341 },
				{ "mysekaiGateUnitSkins", 342 },
				{ "mysekaiGateRefreshSchedules", 343 },
				{ "mysekaiRanks", 344 },
				{ "mysekaiMusicRecords", 345 },
				{ "mysekaiMaterialGameCharacterRelations", 346 },
				{ "mysekaiBlueprintMysekaiCanvasRelations", 347 },
				{ "cardMysekaiCanvasBonuses", 348 },
				{ "mysekaiFixtureOnlyDisassembleMaterials", 349 },
				{ "mysekaiRecycleResources", 350 },
				{ "mysekaiSiteHousingPresetGroups", 351 },
				{ "mysekaiSiteHousingPreset", 352 },
				{ "mysekaiSiteHousingLayoutUnavailableZones", 353 },
				{ "mysekaiConvertItems", 354 },
				{ "mysekaiConvertItemTabs", 355 },
				{ "mysekaiConvertItemObtainMysekaiBlueprints", 356 },
				{ "mysekaiConvertItemObtainMysekaiMusicRecords", 357 },
				{ "mysekaiConvertItemObtainMysekaiBlueprintChoices", 358 },
				{ "mysekaiConvertFixtureLevelReleases", 359 },
				{ "mysekaiConvertFixtureSlot", 360 },
				{ "mysekaiMusicRecordCategories", 361 },
				{ "mysekaiMaterialPossessions", 362 },
				{ "mysekaiFixturePossessions", 363 },
				{ "mysekaiPhotoDecorations", 364 },
				{ "mysekaiPhotoEffects", 365 },
				{ "mysekaiNormalMissionSheets", 366 },
				{ "mysekaiNormalMissions", 367 },
				{ "mysekaiNormalMissionRewards", 368 },
				{ "mysekaiNormalMissionRewardMysekaiRankObtainedExps", 369 },
				{ "mysekaiColorfulPass", 370 },
				{ "mysekaiMissionPasses", 371 },
				{ "mysekaiLiveMissionRewardGameCharacters", 372 },
				{ "mysekaiLiveMissionRewardMysekaiFixtures", 373 },
				{ "mysekaiFixtureMysekaiFixtureLabelRelations", 374 },
				{ "mysekaiFixtureLabels", 375 },
				{ "mysekaiBlueprintShops", 376 },
				{ "mysekaiSiteFootsteps", 377 },
				{ "mysekaiFixtureFootsteps", 378 },
				{ "mysekaiTutorialUseResources", 379 },
				{ "mysekaiMissionMysekaiFixtureGroups", 380 },
				{ "mysekaiReleaseElements", 381 },
				{ "mysekaiTutorialMysekaiStaminaLimits", 382 },
				{ "mysekaiTutorialMysekaiSiteHarvestFixtureGroups", 383 },
				{ "mysekaiRankObtainedExps", 384 },
				{ "mysekaiFixtureGameCharacterGroupPerformanceBonuses", 385 },
				{ "mysekaiFixtureGameCharacterPerformanceBonusLimit", 386 },
				{ "mysekaiFixtureGameCharacterGroups", 387 },
				{ "mysekaiHousingExhibitions", 388 },
				{ "mysekaiCharacterTalkSoloActions", 389 },
				{ "mysekaiFixtureIdleTimelines", 390 },
				{ "mysekaiFixtureCharacter2ds", 391 },
				{ "mysekaiHousingCompetitions", 392 },
				{ "mysekaiHousingCompetitionLotteryHours", 393 },
				{ "mysekaiHousingCompetitionReviewRanks", 394 },
				{ "mysekaiFixtureDisassembleResources", 395 }
			};
			____stringByteKeys = new byte[396][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacters"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("outsideCharacters"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("unitProfiles"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("actionSets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("areas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("character2ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bonds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bondRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("skills"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardEpisodes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardRarities"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardSupplies"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardSupplyGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicAlls"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicCollaborations"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicDifficulties"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicTags"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("releaseConditions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("playLevelScores"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("shops"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("shopItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("areaItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("areaItemLevels"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("materials"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingamePlayLevels"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingameNotes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingameNoteJudges"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingameCombos"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingameCutins"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingameJudgeFrames"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileGachaTabs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("practiceTickets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("skillPracticeTickets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("levels"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("unitStoryEpisodeGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("unitStories"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("specialStories"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("configs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costume3ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costume3dModels"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costume3dModelNotAvailablePatterns"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("defaultAccessoryCostume3dModels"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("defaultAccessoryCostume3dModelsByIdAndUnitType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardCostume3ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costume2ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileCollectionResourceUnits"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("topics"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ruleSlides"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("liveStages"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("multiLiveLobbies"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("masterLessons"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("masterLessonTableByRarity"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("masterLessonRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardSkillCosts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardExchangeResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("materialExchanges"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("jewelBehavior"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("boostItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("googleAchievements"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("stamps"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterRanks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterRankTableByCharacterId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterMissionTypeOrders"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicVocals"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicAchievements"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicDanceMembers"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("systemLive2ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bondsLive2ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bondsRankUpLive2ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("normalMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("beginnerMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("beginnerMissionV2s"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("honorMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("honorMissionTypeOrders"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("liveMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventMissionSelectableRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("liveMissionPeriods"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("penlights"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("penlightColors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("areaPlaylists"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("tip"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaCeilItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaCeilExchangeSummaries"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("playerRankRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterProfiles"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("honors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("honorGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("challengeLives"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("challengeLiveDecks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("challengeLiveStages"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("challengeLiveStageExs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("challengeLiveHighScoreRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("challengeLiveCharacters"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("challengeLivePlayDayRewardPeriods"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveCheerMessages"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveCheerMessageDisplayLimits"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("panelMissionCampaigns"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("wordings"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("avatarAccessories"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("avatarCostumes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("avatarMotions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("avatarSkinColors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("avatarCoordinates"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualShops"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualShopItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnits"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ngWordsArray"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnitById"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnitsCorrespondenceTableForGameCharacterId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnitsCorrespondenceTableForUnitType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("character3ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("billingShopItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("billingShopItemGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("billingShopItemExchangeCosts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("billingProducts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("colorfulPasses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("colorfulPassV2s"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("liveMissionPasses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("loginBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("beginnerLoginBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("beginnerLoginBonusSummaries"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("limitedLoginBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("loginBonusLive2ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaTickets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("facilities"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("boosts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("episodeCharacters"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("episodeBackgroundMusics"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("episodeMusicVideoCostumes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("events"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventMusics"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cheerfulCarnivalSummaries"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cheerfulCarnivalTeams"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cheerfulCarnivalPartyNames"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cheerfulCarnivalCharacterPartyNames"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cheerfulCarnivalLiveTeamPointBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cheerfulCarnivalResultRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventDeckBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventCorrespondenceTableForEventDeckBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventShuffleUnitBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventCorrespondenceTableForEventShuffleUnitBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventRarityBonusRates"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventRarityBonusRateCorrespondenceTableForBonusRates"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventStories"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventStoryEpisodes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventExchangeSummaries"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("preliminaryTournaments"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("materialExchangeSummaries"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("homeExchangeButtons"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventStoryUnits"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventCards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventBreakTimes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventBreakTimeMysekaiStaminas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("boostPresents"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("boostPresentCosts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("appeals"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnit3dMotions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("streamingLiveBgms"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileTextColors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileResourcesTable"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileCharacterIconResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileMaterialResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileUserInterfaceIconResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileMemberResourceExcludeCards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileTextFonts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileGachas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileGachaShops"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("collectionShopTabs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("streamingLiveTickets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bondsHonorWords"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("honorBackgrounds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("honorWords"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("friendInvitationCampaigns"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("omikujis"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("omikujiGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("omikujiCosts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("omikujiRates"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("omikujiRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bondsHonors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("specialSeasons"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("specialSeasonAreas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualBoothShops"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingameNoteJudgeTechnicalScores"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("clientConfigs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchPenalties"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchPlacements"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchBonusPointConditiones"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchTiers"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchGrades"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchClasses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchSeasons"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchTierBonusPoints"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLivePamphlets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchSeasonTierMusicPlayLevels"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicAssetVariants"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicCategories"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicOriginals"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("limitedTitleScreens"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterMissionV2s"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterMissionV2ExJsons"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterMissionV2ParameterGroup"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterMissionV2AreaItem"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("paidVirtualLives"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("streamingLiveArchives"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("paidVirtualLiveShopItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("streamingLiveCategory"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("paidVirtualLiveShopItemGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("limitedTimeMusics"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("worldBloomChapterRankingRewardRanges"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualItemRelations"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveCheerMessageRelations"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("worldBlooms"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("another3dmvCutIns"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("worldBloomSupportDeckBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardExtras"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("subGameCharacters"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicSoundTracks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicSoundTrackCategories"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("adRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterArchiveVoices"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterArchiveVoiceTags"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("billingShopTabParents"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("billingShopTabChildren"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("liveClearVoices"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("materialAutoExchangeVocals"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("areaSpiritWorldTrees"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("areaDecorations"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("storyMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("serialCodeCampaigns"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("serialCodeItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualShopItemFirstPurchaseBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("subGameCharacterPenlightColors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterArchiveMysekaiCharacterTalkGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("worldBloomSupportDeckUnitEventLimitedBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterArchiveMysekaiCharacterTalkGroupTags"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("birthdayParties"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("birthdayPartyDeliveryRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("birthdayPartyDeliveryTotalRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("birthdayPartyDeliveryPointBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("birthdayPartyMysekaiFixtures"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("birthdayPartyScenarios"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("playerFrames"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("playerFrameGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("playerFrameParts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("worldBloomCostume2ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("oneTimeBehaviors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventHonorBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventSkillScoreUpLimits"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventCardBonusLimits"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventMysekaiFixtureGameCharacterPerformanceBonusLimits"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventTotalPowerLimits"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveTransitionItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("collaborationModes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customMusicScoreTags"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customMusicScoreDifficultyPlayLevels"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customMusicScoreOfficialCreatorProfiles"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customMusicScoreOfficialCreators"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSystemFixtures"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSystemFixtureTypeIcons"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtures"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCustomFixtures"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixturePlants"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureTags"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureTagGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureTabViews"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureMainGenres"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureSubGenres"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixturePlayerTimelines"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteMysekaiPhenomenaSounds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkTweetAfterEditHousingLayouts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiItemTabs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiMaterialTabs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiToolTabs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiMaterials"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSites"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteLevels"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteLayouts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteBgms"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhenomenas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhenomenaBackgroundColors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhenomenaGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhenomenaBgms"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixturePutSounds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiRefreshTimePeriods"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiReleaseConditionIcons"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiRankReleases"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixturePutLimitLevels"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteHarvestFixtures"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteBulkHarvests"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteBulkHarvestTargets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteBulkHarvestTargetGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiShops"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiShopCosts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiStaminas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiStaminaRecovery"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiTutorialTalks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiTutorialCutScenes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiTutorialMysekaiCharacterTalkFixtureUniques"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCutScenes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkTogetherCommunications"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkMotions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkNoTalkMysekaiFixtureActions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkActionPoints"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkTweets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkTweetGreetings"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhenomenaTimePeriodTypeIntValues"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkTweetGreetingConditions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkTweetWithoutRelatedTalks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkTweetHousingRoomSiteEntries"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkConditions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkConditionGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkFixtureCommonTweetGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkFixtureCommons"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkFixtureTimelines"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkSomeCharacterTalks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkPreActions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkTerms"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkFixtureTogetherCommunications"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhotoGameCharacterUnitCalls"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiBlueprints"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiBlueprintTerms"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiBlueprintMysekaiMaterialCosts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiBlueprintTermMysekaiMaterialCosts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("penlightUnits"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGameCharacterUnitGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiTools"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGates"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateLevels"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateMaterialGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateCharacterVisitCountRates"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateCharacterLotteries"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateSkins"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateCommonSkins"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateUnitSkins"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateRefreshSchedules"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiRanks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiMusicRecords"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiMaterialGameCharacterRelations"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiBlueprintMysekaiCanvasRelations"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardMysekaiCanvasBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureOnlyDisassembleMaterials"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiRecycleResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteHousingPresetGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteHousingPreset"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteHousingLayoutUnavailableZones"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiConvertItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiConvertItemTabs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiConvertItemObtainMysekaiBlueprints"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiConvertItemObtainMysekaiMusicRecords"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiConvertItemObtainMysekaiBlueprintChoices"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiConvertFixtureLevelReleases"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiConvertFixtureSlot"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiMusicRecordCategories"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiMaterialPossessions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixturePossessions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhotoDecorations"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhotoEffects"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiNormalMissionSheets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiNormalMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiNormalMissionRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiNormalMissionRewardMysekaiRankObtainedExps"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiColorfulPass"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiMissionPasses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiLiveMissionRewardGameCharacters"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiLiveMissionRewardMysekaiFixtures"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureMysekaiFixtureLabelRelations"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureLabels"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiBlueprintShops"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteFootsteps"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureFootsteps"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiTutorialUseResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiMissionMysekaiFixtureGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiReleaseElements"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiTutorialMysekaiStaminaLimits"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiTutorialMysekaiSiteHarvestFixtureGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiRankObtainedExps"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureGameCharacterGroupPerformanceBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureGameCharacterPerformanceBonusLimit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureGameCharacterGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiHousingExhibitions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkSoloActions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureIdleTimelines"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureCharacter2ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiHousingCompetitions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiHousingCompetitionLotteryHours"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiHousingCompetitionReviewRanks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureDisassembleResources")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.CachedMaserDataAll value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteMapHeader(ref bytes, offset, 396) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacter>>().Serialize(ref bytes, num, value.gameCharacters, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterOutsideCharacter>>().Serialize(ref bytes, num, value.outsideCharacters, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitProfile>>().Serialize(ref bytes, num, value.unitProfiles, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterActionSet>>().Serialize(ref bytes, num, value.actionSets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterArea>>().Serialize(ref bytes, num, value.areas, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacter2D>>().Serialize(ref bytes, num, value.character2ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCard>>().Serialize(ref bytes, num, value.cards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBond>>>().Serialize(ref bytes, num, value.bonds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsReward>>().Serialize(ref bytes, num, value.bondRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSkill>>().Serialize(ref bytes, num, value.skills, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCardEpisode>>().Serialize(ref bytes, num, value.cardEpisodes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::Sekai.MasterCardRarity>>().Serialize(ref bytes, num, value.cardRarities, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardSupply>>().Serialize(ref bytes, num, value.cardSupplies, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardSupplyGroup>>().Serialize(ref bytes, num, value.cardSupplyGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[14]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAll>>().Serialize(ref bytes, num, value.musicAlls, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[15]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicCollaboration>>().Serialize(ref bytes, num, value.musicCollaborations, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[16]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicDifficulty>>().Serialize(ref bytes, num, value.musicDifficulties, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[17]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::Sekai.MusicTag, global::Sekai.MasterMusicTag[]>>().Serialize(ref bytes, num, value.musicTags, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[18]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterReleaseCondition>>().Serialize(ref bytes, num, value.releaseConditions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[19]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterPlayLevelScore>>>().Serialize(ref bytes, num, value.playLevelScores, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[20]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShop>>().Serialize(ref bytes, num, value.shops, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[21]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[22]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaItem>>().Serialize(ref bytes, num, value.areaItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[23]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaItemLevel[]>>().Serialize(ref bytes, num, value.areaItemLevels, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[24]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMaterial>>().Serialize(ref bytes, num, value.materials, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[25]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterIngamePlayLevels>>().Serialize(ref bytes, num, value.ingamePlayLevels, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[26]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[27]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[28]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, float>>>().Serialize(ref bytes, num, value.ingameComboScoreFactors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[29]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterIngameCutins>>().Serialize(ref bytes, num, value.ingameCutins, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[30]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[31]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[32]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPracticeTicket>>().Serialize(ref bytes, num, value.practiceTickets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[33]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSkillPracticeTicket>>().Serialize(ref bytes, num, value.skillPracticeTickets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[34]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLevel>>>().Serialize(ref bytes, num, value.levels, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[35]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterUnitStoryEpisodeGroup>>().Serialize(ref bytes, num, value.unitStoryEpisodeGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[36]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitStory>>().Serialize(ref bytes, num, value.unitStories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[37]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSpecialStory>>().Serialize(ref bytes, num, value.specialStories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[38]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterConfig>>().Serialize(ref bytes, num, value.configs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[39]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3D>>().Serialize(ref bytes, num, value.costume3ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[40]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DModel[]>>().Serialize(ref bytes, num, value.costume3dModels, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[41]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCostume3dModelNotAvailablePattern[]>().Serialize(ref bytes, num, value.costume3dModelNotAvailablePatterns, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[42]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DModel>>().Serialize(ref bytes, num, value.defaultAccessoryCostume3dModels, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[43]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::Sekai.MasterCostume3DModel>>().Serialize(ref bytes, num, value.defaultAccessoryCostume3dModelsByIdAndUnitType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[44]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardCostume3D[]>().Serialize(ref bytes, num, value.cardCostume3ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[45]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCostume2d[]>>().Serialize(ref bytes, num, value.costume2ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[46]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[47]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterTopic>>().Serialize(ref bytes, num, value.topics, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[48]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRuleSlide>>().Serialize(ref bytes, num, value.ruleSlides, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[49]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveStage>>().Serialize(ref bytes, num, value.liveStages, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[50]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[51]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMasterLesson[]>().Serialize(ref bytes, num, value.masterLessons, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[52]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::System.Collections.Generic.List<global::Sekai.MasterMasterLesson>>>().Serialize(ref bytes, num, value.masterLessonTableByRarity, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[53]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterMasterLessonReward>>>().Serialize(ref bytes, num, value.masterLessonRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[54]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCardSkillCost>>().Serialize(ref bytes, num, value.cardSkillCosts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[55]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardExchangeResource[]>().Serialize(ref bytes, num, value.cardExchangeResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[56]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMaterialExchange>>().Serialize(ref bytes, num, value.materialExchanges, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[57]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterJewelBehavior>>().Serialize(ref bytes, num, value.jewelBehaviors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[58]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[59]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterGoogleAchievement[]>().Serialize(ref bytes, num, value.googleAchievements, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[60]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterStamp>>().Serialize(ref bytes, num, value.stamps, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[61]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterRank>>().Serialize(ref bytes, num, value.characterRanks, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[62]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterCharacterRank>>>().Serialize(ref bytes, num, value.characterRankTableByCharacterId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[63]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[64]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicVocal>>().Serialize(ref bytes, num, value.musicVocals, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[65]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAchievement>>().Serialize(ref bytes, num, value.musicAchievements, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[66]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicDanceMembers>>().Serialize(ref bytes, num, value.musicDanceMembers, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[67]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterSystemLive2D>>>().Serialize(ref bytes, num, value.systemLive2ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[68]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterBondLive2d>>>().Serialize(ref bytes, num, value.bondLive2ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[69]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterBondRankUpLive2d>>>().Serialize(ref bytes, num, value.bondRankUpLive2ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[70]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[71]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[72]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[73]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[74]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[75]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[76]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[77]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[78]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[79]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPenlight>>().Serialize(ref bytes, num, value.penlights, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[80]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPenlightColor>>().Serialize(ref bytes, num, value.penlightColors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[81]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaPlaylist>>().Serialize(ref bytes, num, value.areaPlaylists, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[82]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterTip[]>().Serialize(ref bytes, num, value.tips, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[83]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[84]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[85]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPlayerRankReward>>().Serialize(ref bytes, num, value.playerRankRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[86]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterProfile>>().Serialize(ref bytes, num, value.characterProfiles, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[87]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonor>>().Serialize(ref bytes, num, value.honors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[88]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonorGroup>>().Serialize(ref bytes, num, value.honorGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[89]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLive>>().Serialize(ref bytes, num, value.challengeLives, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[90]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveDeck>>>().Serialize(ref bytes, num, value.challengeLiveDecks, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[91]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStage>>>().Serialize(ref bytes, num, value.challengeLiveStages, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[92]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStageEx>>>().Serialize(ref bytes, num, value.challengeLiveStageExs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[93]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveHighScoreReward>>>().Serialize(ref bytes, num, value.challengeLiveHighScoreRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[94]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLiveCharacter>>().Serialize(ref bytes, num, value.challengeLiveCharacters, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[95]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLivePlayDayRewardPeriod>>().Serialize(ref bytes, num, value.challengeLivePlayDayRewardPeriods, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[96]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveCheerMessage>>().Serialize(ref bytes, num, value.virtualLiveCheerMessages, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[97]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveCheerMessageDisplayLimit>>().Serialize(ref bytes, num, value.virtualLiveCheerMessageDisplayLimits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[98]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[99]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MasterWording>>().Serialize(ref bytes, num, value.wordings, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[100]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarAccessory>>().Serialize(ref bytes, num, value.avatarAccessories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[101]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarCostume>>().Serialize(ref bytes, num, value.avatarCostumes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[102]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarMotion>>().Serialize(ref bytes, num, value.avatarMotions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[103]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarSkinColor>>().Serialize(ref bytes, num, value.avatarSkinColors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[104]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarCoordinate>>().Serialize(ref bytes, num, value.avatarCoordinates, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[105]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualShop>>().Serialize(ref bytes, num, value.virtualShops, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[106]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[107]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualItem>>().Serialize(ref bytes, num, value.virtualItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[108]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, global::Sekai.MasterGameCharacterUnit>>>().Serialize(ref bytes, num, value.gameCharacterUnits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[109]);
			num += formatterResolver.GetFormatterWithVerify<string[]>().Serialize(ref bytes, num, value.ngWordsArray, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[110]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacterUnit>>().Serialize(ref bytes, num, value.gameCharacterUnitById, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[111]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, int>>().Serialize(ref bytes, num, value.gameCharacterUnitsCorrespondenceTableForGameCharacterId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[112]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, string>>().Serialize(ref bytes, num, value.gameCharacterUnitsCorrespondenceTableForUnitType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[113]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacter3D>>().Serialize(ref bytes, num, value.character3ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[114]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[115]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[116]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[117]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBiilingProduct>>().Serialize(ref bytes, num, value.billingProducts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[118]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[119]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[120]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[121]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[122]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[123]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[124]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[125]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[126]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[127]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterFacility>>().Serialize(ref bytes, num, value.facilities, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[128]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[129]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::Sekai.StoryType, global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEpisodeCharacter>>>>().Serialize(ref bytes, num, value.episodeCharacters, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[130]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEpisodeBackgroundMusic>>().Serialize(ref bytes, num, value.episodeBackgroundMusics, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[131]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEpisodeMusicVideoCostume>>().Serialize(ref bytes, num, value.episodeMusicVideoCostumes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[132]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEvent>>().Serialize(ref bytes, num, value.events, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[133]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventMusic>>>().Serialize(ref bytes, num, value.eventMusics, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[134]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[135]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[136]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[137]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[138]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[139]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[140]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventDeckBonus>>().Serialize(ref bytes, num, value.eventDeckBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[141]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventDeckBonus>>>().Serialize(ref bytes, num, value.eventCorrespondenceTableForEventDeckBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[142]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventShuffleUnitBonus>>().Serialize(ref bytes, num, value.eventShuffleUnitBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[143]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterEventShuffleUnitBonus>>>().Serialize(ref bytes, num, value.eventCorrespondenceTableForEventShuffleUnitBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[144]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventRarityBonusRate>>().Serialize(ref bytes, num, value.eventRarityBonusRates, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[145]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::System.Collections.Generic.List<global::Sekai.MasterEventRarityBonusRate>>>().Serialize(ref bytes, num, value.eventRarityBonusRateCorrespondenceTableForBonusRates, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[146]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventItem>>().Serialize(ref bytes, num, value.eventItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[147]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventStory>>().Serialize(ref bytes, num, value.eventStories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[148]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.EventStoryEpisode>>().Serialize(ref bytes, num, value.eventStoryEpisodes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[149]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventExchangeSummary>>().Serialize(ref bytes, num, value.eventExchangeSummaries, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[150]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPreliminaryTournament[]>().Serialize(ref bytes, num, value.preliminaryTournaments, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[151]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MasterMaterialExchangeSummary>>().Serialize(ref bytes, num, value.materialExchangeSummaries, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[152]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterHomeExchangeButton[]>().Serialize(ref bytes, num, value.homeExchangeButtons, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[153]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventStoryUnit[]>().Serialize(ref bytes, num, value.eventStoryUnits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[154]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventCard>>>().Serialize(ref bytes, num, value.eventCards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[155]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventBreakTime>>().Serialize(ref bytes, num, value.eventBreakTimes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[156]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[157]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[158]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[159]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAppeal>>().Serialize(ref bytes, num, value.appeals, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[160]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MasterGameCharacterUnit3DMotion>>().Serialize(ref bytes, num, value.gameCharacterUnit3dMotions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[161]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterStreamingLiveBGM>>>().Serialize(ref bytes, num, value.streamingLiveBGMs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[162]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[163]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[164]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[165]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[166]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[167]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[168]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[169]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[170]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[171]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[172]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterStreamingLiveTicket>>().Serialize(ref bytes, num, value.streamingLiveTickets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[173]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsHonorWord>>().Serialize(ref bytes, num, value.bondsHonorWords, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[174]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterHonorBackground>>().Serialize(ref bytes, num, value.honorBackgrounds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[175]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterHonorWord>>().Serialize(ref bytes, num, value.honorWords, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[176]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[177]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[178]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[179]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[180]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[181]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[182]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsHonor>>().Serialize(ref bytes, num, value.bondsHonors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[183]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSpecialSeason[]>().Serialize(ref bytes, num, value.specialSeasons, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[184]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterSpecialSeasonArea>>>().Serialize(ref bytes, num, value.specialSeasonAreas, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[185]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterVirtualBoothShop>>>().Serialize(ref bytes, num, value.virtualBoothShops, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[186]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[187]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterClientConfig[]>().Serialize(ref bytes, num, value.clientConfigs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[188]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchPenalty>>().Serialize(ref bytes, num, value.rankMatchPenalty, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[189]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchPlacement>>().Serialize(ref bytes, num, value.rankMatchPlacement, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[190]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchBonusPointCondition>>().Serialize(ref bytes, num, value.rankMatchBonusPointCondition, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[191]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchTier>>().Serialize(ref bytes, num, value.rankMatchTier, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[192]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchGrade>>().Serialize(ref bytes, num, value.rankMatchGrade, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[193]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchClass>>().Serialize(ref bytes, num, value.rankMatchClass, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[194]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeason>>().Serialize(ref bytes, num, value.rankMatchSeason, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[195]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchTierBonusPoint>>().Serialize(ref bytes, num, value.rankMatchTierBonusPoints, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[196]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLivePamphlet>>().Serialize(ref bytes, num, value.virtualLivePamphlets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[197]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeasonTierMusicPlayLevels>>().Serialize(ref bytes, num, value.rankMatchSeasonTierMusicPlayLevels, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[198]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicAssetVariant[]>().Serialize(ref bytes, num, value.musicAssetVariants, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[199]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMusicCategory[]>().Serialize(ref bytes, num, value.musicCategories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[200]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicOriginal[]>().Serialize(ref bytes, num, value.musicOriginals, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[201]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterLimitedTitleScreen[]>().Serialize(ref bytes, num, value.limitedTitleScreens, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[202]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[203]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[204]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[205]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[206]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPaidVirtualLive>>().Serialize(ref bytes, num, value.paidVirtualLiveMap, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[207]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterStreamingLiveArchive[]>().Serialize(ref bytes, num, value.streamingLiveArchives, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[208]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[209]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterStreamingLiveCategory[]>().Serialize(ref bytes, num, value.streamingLiveCategory, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[210]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[211]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterLimitedTimeMusic[]>().Serialize(ref bytes, num, value.limitedTimeMusics, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[212]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[213]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualItemRelation[]>().Serialize(ref bytes, num, value.virtualItemRelations, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[214]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLiveCheerMessageRelation[]>().Serialize(ref bytes, num, value.virtualLiveCheerMessageRelations, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[215]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloom[]>().Serialize(ref bytes, num, value.worldBlooms, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[216]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAnother3dmvCutIn[]>().Serialize(ref bytes, num, value.another3dmvCutIns, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[217]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloomSupportDeckBonus[]>().Serialize(ref bytes, num, value.worldBloomSupportDeckBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[218]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardExtra[]>().Serialize(ref bytes, num, value.cardExtras, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[219]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSubGameCharacter[]>().Serialize(ref bytes, num, value.subGameCharacters, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[220]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMusicSoundTrack[]>().Serialize(ref bytes, num, value.musicSoundTracks, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[221]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMusicSoundTrackCategory[]>().Serialize(ref bytes, num, value.musicSoundTrackCategories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[222]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[223]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCharacterArchiveVoice>>().Serialize(ref bytes, num, value.characterArchiveVoices, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[224]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCharacterArchiveVoiceTag>>().Serialize(ref bytes, num, value.characterArchiveVoiceTags, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[225]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[226]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[227]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterLiveClearVoice>>().Serialize(ref bytes, num, value.liveClearVoices, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[228]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMaterialAutoExchangeMusicVocals[]>().Serialize(ref bytes, num, value.materialAutoExchangeMusicVocals, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[229]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAreaSpiritWorldTree[]>().Serialize(ref bytes, num, value.areaSpiritWorldTrees, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[230]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterAreaDecoration[]>().Serialize(ref bytes, num, value.areaDecorations, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[231]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[232]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterSerialCodeCampaign[]>().Serialize(ref bytes, num, value.serialCodeCampaigns, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[233]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterSerialCodeItem[]>().Serialize(ref bytes, num, value.serialCodeItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[234]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[235]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterSubGameCharacterPenlightColor[]>().Serialize(ref bytes, num, value.subGameCharacterPenlightColors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[236]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[237]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloomSupportDeckUnitEventLimitedBonus[]>().Serialize(ref bytes, num, value.worldBloomSupportDeckUnitEventLimitedBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[238]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[239]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[240]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[241]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[242]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[243]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[244]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[245]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterPlayerFrame[]>().Serialize(ref bytes, num, value.playerFrames, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[246]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterPlayerFrameGroup[]>().Serialize(ref bytes, num, value.playerFrameGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[247]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterPlayerFramePart[]>().Serialize(ref bytes, num, value.playerFrameParts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[248]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloomCostume2d[]>().Serialize(ref bytes, num, value.worldBloomCostume2ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[249]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterOneTimeBehavior[]>().Serialize(ref bytes, num, value.oneTimeBehaviors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[250]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventHonorBonus[]>().Serialize(ref bytes, num, value.eventHonorBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[251]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventSkillScoreUpLimit[]>().Serialize(ref bytes, num, value.eventSkillScoreUpLimits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[252]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventCardBonusLimit[]>().Serialize(ref bytes, num, value.eventCardBonusLimits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[253]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[254]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventTotalPowerLimit>>().Serialize(ref bytes, num, value.eventTotalPowerLimits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[255]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterVirtualLiveGroup>>().Serialize(ref bytes, num, value.virtualLiveGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[256]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterVirtualLiveTransitionItem>>().Serialize(ref bytes, num, value.virtualLiveTransitionItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[257]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCollaborationMode>>().Serialize(ref bytes, num, value.collaborationModes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[258]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[259]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[260]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[261]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[262]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[263]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[264]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[265]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[266]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[267]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[268]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[269]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[270]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[271]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[272]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[273]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[274]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[275]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[276]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[277]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[278]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[279]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[280]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[281]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[282]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[283]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[284]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[285]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[286]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[287]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[288]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[289]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[290]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[291]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[292]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[293]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[294]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[295]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[296]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[297]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[298]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[299]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[300]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[301]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[302]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[303]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[304]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[305]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[306]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[307]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[308]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[309]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[310]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[311]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[312]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[313]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[314]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[315]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[316]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[317]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[318]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[319]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[320]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[321]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[322]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[323]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[324]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[325]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[326]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[327]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[328]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[329]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[330]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[331]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterPenlightUnit>>().Serialize(ref bytes, num, value.penlightUnits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[332]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[333]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[334]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[335]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[336]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[337]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[338]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[339]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[340]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[341]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[342]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[343]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[344]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[345]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[346]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[347]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[348]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[349]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[350]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[351]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[352]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[353]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[354]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[355]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[356]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[357]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[358]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[359]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[360]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[361]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[362]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[363]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[364]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[365]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[366]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[367]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[368]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[369]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[370]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[371]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[372]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[373]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[374]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[375]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[376]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[377]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[378]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[379]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[380]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[381]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[382]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[383]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[384]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[385]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[386]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[387]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[388]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[389]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[390]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[391]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[392]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[393]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[394]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[395]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
		}

		public global::Sekai.CachedMaserDataAll Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.CachedMaserDataAll cachedMaserDataAll;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				cachedMaserDataAll = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacter> gameCharacters;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterOutsideCharacter> outsideCharacters;
				global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitProfile> unitProfiles;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterActionSet> actionSets;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterArea> areas;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacter2D> character2ds;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCard> cards;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBond>> bonds;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsReward> bondRewards;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSkill> skills;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCardEpisode> cardEpisodes;
				global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::Sekai.MasterCardRarity> cardRarities;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardSupply> cardSupplies;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardSupplyGroup> cardSupplyGroups;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAll> musicAlls;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicCollaboration> musicCollaborations;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicDifficulty> musicDifficulties;
				global::System.Collections.Generic.Dictionary<global::Sekai.MusicTag, global::Sekai.MasterMusicTag[]> musicTags;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterReleaseCondition> releaseConditions;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterPlayLevelScore>> playLevelScores;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShop> shops;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaItem> areaItems;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaItemLevel[]> areaItemLevels;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMaterial> materials;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterIngamePlayLevels> ingamePlayLevels;
				global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, float>> ingameComboScoreFactors;
				global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterIngameCutins> ingameCutins;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPracticeTicket> practiceTickets;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSkillPracticeTicket> skillPracticeTickets;
				global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLevel>> levels;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterUnitStoryEpisodeGroup> unitStoryEpisodeGroups;
				global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitStory> unitStories;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSpecialStory> specialStories;
				global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterConfig> configs;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3D> costume3ds;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DModel[]> costume3dModels;
				global::Sekai.ApiData.MasterCostume3dModelNotAvailablePattern[] costume3dModelNotAvailablePatterns;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DModel> defaultAccessoryCostume3dModels;
				global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::Sekai.MasterCostume3DModel> defaultAccessoryCostume3dModelsByIdAndUnitType;
				global::Sekai.MasterCardCostume3D[] cardCostume3ds;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCostume2d[]> costume2ds;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterTopic> topics;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRuleSlide> ruleSlides;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveStage> liveStages;
				global::Sekai.MasterMasterLesson[] masterLessons;
				global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::System.Collections.Generic.List<global::Sekai.MasterMasterLesson>> masterLessonTableByRarity;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterMasterLessonReward>> masterLessonRewards;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCardSkillCost> cardSkillCosts;
				global::Sekai.MasterCardExchangeResource[] cardExchangeResources;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMaterialExchange> materialExchanges;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterJewelBehavior> jewelBehaviors;
				global::Sekai.ApiData.MasterGoogleAchievement[] googleAchievements;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterStamp> stamps;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterRank> characterRanks;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterCharacterRank>> characterRankTableByCharacterId;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicVocal> musicVocals;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAchievement> musicAchievements;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicDanceMembers> musicDanceMembers;
				global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterSystemLive2D>> systemLive2ds;
				global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterBondLive2d>> bondLive2ds;
				global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterBondRankUpLive2d>> bondRankUpLive2ds;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPenlight> penlights;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPenlightColor> penlightColors;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaPlaylist> areaPlaylists;
				global::Sekai.MasterTip[] tips;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPlayerRankReward> playerRankRewards;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterProfile> characterProfiles;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonor> honors;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonorGroup> honorGroups;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLive> challengeLives;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveDeck>> challengeLiveDecks;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStage>> challengeLiveStages;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStageEx>> challengeLiveStageExs;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveHighScoreReward>> challengeLiveHighScoreRewards;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLiveCharacter> challengeLiveCharacters;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLivePlayDayRewardPeriod> challengeLivePlayDayRewardPeriods;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveCheerMessage> virtualLiveCheerMessages;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveCheerMessageDisplayLimit> virtualLiveCheerMessageDisplayLimits;
				global::System.Collections.Generic.List<global::Sekai.MasterWording> wordings;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarAccessory> avatarAccessories;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarCostume> avatarCostumes;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarMotion> avatarMotions;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarSkinColor> avatarSkinColors;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarCoordinate> avatarCoordinates;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualShop> virtualShops;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualItem> virtualItems;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, global::Sekai.MasterGameCharacterUnit>> gameCharacterUnits;
				string[] ngWordsArray;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacterUnit> gameCharacterUnitById;
				global::System.Collections.Generic.Dictionary<int, int> gameCharacterUnitsCorrespondenceTableForGameCharacterId;
				global::System.Collections.Generic.Dictionary<int, string> gameCharacterUnitsCorrespondenceTableForUnitType;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacter3D> character3ds;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBiilingProduct> billingProducts;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterFacility> facilities;
				global::System.Collections.Generic.Dictionary<global::Sekai.StoryType, global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEpisodeCharacter>>> episodeCharacters;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEpisodeBackgroundMusic> episodeBackgroundMusics;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEpisodeMusicVideoCostume> episodeMusicVideoCostumes;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEvent> events;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventMusic>> eventMusics;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventDeckBonus> eventDeckBonuses;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventDeckBonus>> eventCorrespondenceTableForEventDeckBonuses;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventShuffleUnitBonus> eventShuffleUnitBonuses;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterEventShuffleUnitBonus>> eventCorrespondenceTableForEventShuffleUnitBonuses;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventRarityBonusRate> eventRarityBonusRates;
				global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::System.Collections.Generic.List<global::Sekai.MasterEventRarityBonusRate>> eventRarityBonusRateCorrespondenceTableForBonusRates;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventItem> eventItems;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventStory> eventStories;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.EventStoryEpisode> eventStoryEpisodes;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventExchangeSummary> eventExchangeSummaries;
				global::Sekai.MasterPreliminaryTournament[] preliminaryTournaments;
				global::System.Collections.Generic.List<global::Sekai.MasterMaterialExchangeSummary> materialExchangeSummaries;
				global::Sekai.ApiData.MasterHomeExchangeButton[] homeExchangeButtons;
				global::Sekai.MasterEventStoryUnit[] eventStoryUnits;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventCard>> eventCards;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventBreakTime> eventBreakTimes;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAppeal> appeals;
				global::System.Collections.Generic.List<global::Sekai.MasterGameCharacterUnit3DMotion> gameCharacterUnit3dMotions;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterStreamingLiveBGM>> streamingLiveBGMs;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterStreamingLiveTicket> streamingLiveTickets;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsHonorWord> bondsHonorWords;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterHonorBackground> honorBackgrounds;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterHonorWord> honorWords;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsHonor> bondsHonors;
				global::Sekai.MasterSpecialSeason[] specialSeasons;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterSpecialSeasonArea>> specialSeasonAreas;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterVirtualBoothShop>> virtualBoothShops;
				global::Sekai.MasterClientConfig[] clientConfigs;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchPenalty> rankMatchPenalty;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchPlacement> rankMatchPlacement;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchBonusPointCondition> rankMatchBonusPointCondition;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchTier> rankMatchTier;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchGrade> rankMatchGrade;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchClass> rankMatchClass;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeason> rankMatchSeason;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchTierBonusPoint> rankMatchTierBonusPoints;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLivePamphlet> virtualLivePamphlets;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeasonTierMusicPlayLevels> rankMatchSeasonTierMusicPlayLevels;
				global::Sekai.MasterMusicAssetVariant[] musicAssetVariants;
				global::Sekai.ApiData.MasterMusicCategory[] musicCategories;
				global::Sekai.MasterMusicOriginal[] musicOriginals;
				global::Sekai.MasterLimitedTitleScreen[] limitedTitleScreens;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPaidVirtualLive> paidVirtualLiveMap;
				global::Sekai.MasterStreamingLiveArchive[] streamingLiveArchives;
				global::Sekai.MasterStreamingLiveCategory[] streamingLiveCategory;
				global::Sekai.ApiData.MasterLimitedTimeMusic[] limitedTimeMusics;
				global::Sekai.MasterVirtualItemRelation[] virtualItemRelations;
				global::Sekai.MasterVirtualLiveCheerMessageRelation[] virtualLiveCheerMessageRelations;
				global::Sekai.ApiData.MasterWorldBloom[] worldBlooms;
				global::Sekai.MasterAnother3dmvCutIn[] another3dmvCutIns;
				global::Sekai.ApiData.MasterWorldBloomSupportDeckBonus[] worldBloomSupportDeckBonuses;
				global::Sekai.MasterCardExtra[] cardExtras;
				global::Sekai.MasterSubGameCharacter[] subGameCharacters;
				global::Sekai.ApiData.MasterMusicSoundTrack[] musicSoundTracks;
				global::Sekai.ApiData.MasterMusicSoundTrackCategory[] musicSoundTrackCategories;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCharacterArchiveVoice> characterArchiveVoices;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCharacterArchiveVoiceTag> characterArchiveVoiceTags;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterLiveClearVoice> liveClearVoices;
				global::Sekai.MasterMaterialAutoExchangeMusicVocals[] materialAutoExchangeMusicVocals;
				global::Sekai.MasterAreaSpiritWorldTree[] areaSpiritWorldTrees;
				global::Sekai.ApiData.MasterAreaDecoration[] areaDecorations;
				global::Sekai.ApiData.MasterSerialCodeCampaign[] serialCodeCampaigns;
				global::Sekai.ApiData.MasterSerialCodeItem[] serialCodeItems;
				global::Sekai.ApiData.MasterSubGameCharacterPenlightColor[] subGameCharacterPenlightColors;
				global::Sekai.ApiData.MasterWorldBloomSupportDeckUnitEventLimitedBonus[] worldBloomSupportDeckUnitEventLimitedBonuses;
				global::Sekai.ApiData.MasterPlayerFrame[] playerFrames;
				global::Sekai.ApiData.MasterPlayerFrameGroup[] playerFrameGroups;
				global::Sekai.ApiData.MasterPlayerFramePart[] playerFrameParts;
				global::Sekai.ApiData.MasterWorldBloomCostume2d[] worldBloomCostume2ds;
				global::Sekai.MasterOneTimeBehavior[] oneTimeBehaviors;
				global::Sekai.ApiData.MasterEventHonorBonus[] eventHonorBonuses;
				global::Sekai.ApiData.MasterEventSkillScoreUpLimit[] eventSkillScoreUpLimits;
				global::Sekai.ApiData.MasterEventCardBonusLimit[] eventCardBonusLimits;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventTotalPowerLimit> eventTotalPowerLimits;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterVirtualLiveGroup> virtualLiveGroups;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterVirtualLiveTransitionItem> virtualLiveTransitionItems;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCollaborationMode> collaborationModes;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterPenlightUnit> penlightUnits;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					gameCharacters = null;
					outsideCharacters = null;
					unitProfiles = null;
					actionSets = null;
					areas = null;
					character2ds = null;
					cards = null;
					bonds = null;
					bondRewards = null;
					skills = null;
					cardEpisodes = null;
					cardRarities = null;
					cardSupplies = null;
					cardSupplyGroups = null;
					musicAlls = null;
					musicCollaborations = null;
					musicDifficulties = null;
					musicTags = null;
					releaseConditions = null;
					playLevelScores = null;
					shops = null;
					areaItems = null;
					areaItemLevels = null;
					materials = null;
					ingamePlayLevels = null;
					ingameComboScoreFactors = null;
					ingameCutins = null;
					practiceTickets = null;
					skillPracticeTickets = null;
					levels = null;
					unitStoryEpisodeGroups = null;
					unitStories = null;
					specialStories = null;
					configs = null;
					costume3ds = null;
					costume3dModels = null;
					costume3dModelNotAvailablePatterns = null;
					defaultAccessoryCostume3dModels = null;
					defaultAccessoryCostume3dModelsByIdAndUnitType = null;
					cardCostume3ds = null;
					costume2ds = null;
					topics = null;
					ruleSlides = null;
					liveStages = null;
					masterLessons = null;
					masterLessonTableByRarity = null;
					masterLessonRewards = null;
					cardSkillCosts = null;
					cardExchangeResources = null;
					materialExchanges = null;
					jewelBehaviors = null;
					googleAchievements = null;
					stamps = null;
					characterRanks = null;
					characterRankTableByCharacterId = null;
					musicVocals = null;
					musicAchievements = null;
					musicDanceMembers = null;
					systemLive2ds = null;
					bondLive2ds = null;
					bondRankUpLive2ds = null;
					penlights = null;
					penlightColors = null;
					areaPlaylists = null;
					tips = null;
					playerRankRewards = null;
					characterProfiles = null;
					honors = null;
					honorGroups = null;
					challengeLives = null;
					challengeLiveDecks = null;
					challengeLiveStages = null;
					challengeLiveStageExs = null;
					challengeLiveHighScoreRewards = null;
					challengeLiveCharacters = null;
					challengeLivePlayDayRewardPeriods = null;
					virtualLiveCheerMessages = null;
					virtualLiveCheerMessageDisplayLimits = null;
					wordings = null;
					avatarAccessories = null;
					avatarCostumes = null;
					avatarMotions = null;
					avatarSkinColors = null;
					avatarCoordinates = null;
					virtualShops = null;
					virtualItems = null;
					gameCharacterUnits = null;
					ngWordsArray = null;
					gameCharacterUnitById = null;
					gameCharacterUnitsCorrespondenceTableForGameCharacterId = null;
					gameCharacterUnitsCorrespondenceTableForUnitType = null;
					character3ds = null;
					billingProducts = null;
					facilities = null;
					episodeCharacters = null;
					episodeBackgroundMusics = null;
					episodeMusicVideoCostumes = null;
					events = null;
					eventMusics = null;
					eventDeckBonuses = null;
					eventCorrespondenceTableForEventDeckBonuses = null;
					eventShuffleUnitBonuses = null;
					eventCorrespondenceTableForEventShuffleUnitBonuses = null;
					eventRarityBonusRates = null;
					eventRarityBonusRateCorrespondenceTableForBonusRates = null;
					eventItems = null;
					eventStories = null;
					eventStoryEpisodes = null;
					eventExchangeSummaries = null;
					preliminaryTournaments = null;
					materialExchangeSummaries = null;
					homeExchangeButtons = null;
					eventStoryUnits = null;
					eventCards = null;
					eventBreakTimes = null;
					appeals = null;
					gameCharacterUnit3dMotions = null;
					streamingLiveBGMs = null;
					streamingLiveTickets = null;
					bondsHonorWords = null;
					honorBackgrounds = null;
					honorWords = null;
					bondsHonors = null;
					specialSeasons = null;
					specialSeasonAreas = null;
					virtualBoothShops = null;
					clientConfigs = null;
					rankMatchPenalty = null;
					rankMatchPlacement = null;
					rankMatchBonusPointCondition = null;
					rankMatchTier = null;
					rankMatchGrade = null;
					rankMatchClass = null;
					rankMatchSeason = null;
					rankMatchTierBonusPoints = null;
					virtualLivePamphlets = null;
					rankMatchSeasonTierMusicPlayLevels = null;
					musicAssetVariants = null;
					musicCategories = null;
					musicOriginals = null;
					limitedTitleScreens = null;
					paidVirtualLiveMap = null;
					streamingLiveArchives = null;
					streamingLiveCategory = null;
					limitedTimeMusics = null;
					virtualItemRelations = null;
					virtualLiveCheerMessageRelations = null;
					worldBlooms = null;
					another3dmvCutIns = null;
					worldBloomSupportDeckBonuses = null;
					cardExtras = null;
					subGameCharacters = null;
					musicSoundTracks = null;
					musicSoundTrackCategories = null;
					characterArchiveVoices = null;
					characterArchiveVoiceTags = null;
					liveClearVoices = null;
					materialAutoExchangeMusicVocals = null;
					areaSpiritWorldTrees = null;
					areaDecorations = null;
					serialCodeCampaigns = null;
					serialCodeItems = null;
					subGameCharacterPenlightColors = null;
					worldBloomSupportDeckUnitEventLimitedBonuses = null;
					playerFrames = null;
					playerFrameGroups = null;
					playerFrameParts = null;
					worldBloomCostume2ds = null;
					oneTimeBehaviors = null;
					eventHonorBonuses = null;
					eventSkillScoreUpLimits = null;
					eventCardBonusLimits = null;
					eventTotalPowerLimits = null;
					virtualLiveGroups = null;
					virtualLiveTransitionItems = null;
					collaborationModes = null;
					penlightUnits = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value))
						{
							if ((uint)value <= 395u)
							{
								switch (value)
								{
								case 395:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 394:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 393:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 392:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 391:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 390:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 389:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 388:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 387:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 386:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 385:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 384:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 383:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 382:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 381:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 380:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 379:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 378:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 377:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 376:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 375:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 374:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 373:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 372:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 371:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 370:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 369:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 368:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 367:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 366:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 365:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 364:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 363:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 362:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 361:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 360:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 359:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 358:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 357:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 356:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 355:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 354:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 353:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 352:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 351:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 350:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 349:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 348:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 347:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 346:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 345:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 344:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 343:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 342:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 341:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 340:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 339:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 338:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 337:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 336:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 335:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 334:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 333:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 332:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 331:
									penlightUnits = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterPenlightUnit>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 330:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 329:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 328:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 327:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 326:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 325:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 324:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 323:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 322:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 321:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 320:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 319:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 318:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 317:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 316:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 315:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 314:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 313:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 312:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 311:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 310:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 309:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 308:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 307:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 306:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 305:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 304:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 303:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 302:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 301:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 300:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 299:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 298:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 297:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 296:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 295:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 294:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 293:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 292:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 291:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 290:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 289:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 288:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 287:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 286:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 285:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 284:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 283:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 282:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 281:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 280:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 279:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 278:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 277:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 276:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 275:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 274:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 273:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 272:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 271:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 270:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 269:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 268:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 267:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 266:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 265:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 264:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 263:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 262:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 261:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 260:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 259:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 258:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 257:
									collaborationModes = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCollaborationMode>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 256:
									virtualLiveTransitionItems = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterVirtualLiveTransitionItem>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 255:
									virtualLiveGroups = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterVirtualLiveGroup>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 254:
									eventTotalPowerLimits = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventTotalPowerLimit>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 253:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 252:
									eventCardBonusLimits = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventCardBonusLimit[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 251:
									eventSkillScoreUpLimits = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventSkillScoreUpLimit[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 250:
									eventHonorBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventHonorBonus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 249:
									oneTimeBehaviors = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterOneTimeBehavior[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 248:
									worldBloomCostume2ds = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloomCostume2d[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 247:
									playerFrameParts = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterPlayerFramePart[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 246:
									playerFrameGroups = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterPlayerFrameGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 245:
									playerFrames = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterPlayerFrame[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 244:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 243:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 242:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 241:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 240:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 239:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 238:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 237:
									worldBloomSupportDeckUnitEventLimitedBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloomSupportDeckUnitEventLimitedBonus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 236:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 235:
									subGameCharacterPenlightColors = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterSubGameCharacterPenlightColor[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 234:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 233:
									serialCodeItems = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterSerialCodeItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 232:
									serialCodeCampaigns = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterSerialCodeCampaign[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 231:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 230:
									areaDecorations = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterAreaDecoration[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 229:
									areaSpiritWorldTrees = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAreaSpiritWorldTree[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 228:
									materialAutoExchangeMusicVocals = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMaterialAutoExchangeMusicVocals[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 227:
									liveClearVoices = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterLiveClearVoice>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 226:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 225:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 224:
									characterArchiveVoiceTags = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCharacterArchiveVoiceTag>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 223:
									characterArchiveVoices = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCharacterArchiveVoice>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 222:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 221:
									musicSoundTrackCategories = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMusicSoundTrackCategory[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 220:
									musicSoundTracks = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMusicSoundTrack[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 219:
									subGameCharacters = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSubGameCharacter[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 218:
									cardExtras = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardExtra[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 217:
									worldBloomSupportDeckBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloomSupportDeckBonus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 216:
									another3dmvCutIns = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAnother3dmvCutIn[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 215:
									worldBlooms = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloom[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 214:
									virtualLiveCheerMessageRelations = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLiveCheerMessageRelation[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 213:
									virtualItemRelations = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualItemRelation[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 212:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 211:
									limitedTimeMusics = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterLimitedTimeMusic[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 210:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 209:
									streamingLiveCategory = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterStreamingLiveCategory[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 208:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 207:
									streamingLiveArchives = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterStreamingLiveArchive[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 206:
									paidVirtualLiveMap = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPaidVirtualLive>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 205:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 204:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 203:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 202:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 201:
									limitedTitleScreens = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterLimitedTitleScreen[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 200:
									musicOriginals = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicOriginal[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 199:
									musicCategories = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMusicCategory[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 198:
									musicAssetVariants = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicAssetVariant[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 197:
									rankMatchSeasonTierMusicPlayLevels = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeasonTierMusicPlayLevels>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 196:
									virtualLivePamphlets = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLivePamphlet>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 195:
									rankMatchTierBonusPoints = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchTierBonusPoint>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 194:
									rankMatchSeason = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeason>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 193:
									rankMatchClass = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchClass>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 192:
									rankMatchGrade = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchGrade>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 191:
									rankMatchTier = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchTier>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 190:
									rankMatchBonusPointCondition = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchBonusPointCondition>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 189:
									rankMatchPlacement = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchPlacement>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 188:
									rankMatchPenalty = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchPenalty>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 187:
									clientConfigs = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterClientConfig[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 186:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 185:
									virtualBoothShops = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterVirtualBoothShop>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 184:
									specialSeasonAreas = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterSpecialSeasonArea>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 183:
									specialSeasons = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSpecialSeason[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 182:
									bondsHonors = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsHonor>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 181:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 180:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 179:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 178:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 177:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 176:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 175:
									honorWords = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterHonorWord>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 174:
									honorBackgrounds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterHonorBackground>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 173:
									bondsHonorWords = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsHonorWord>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 172:
									streamingLiveTickets = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterStreamingLiveTicket>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 171:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 170:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 169:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 168:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 167:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 166:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 165:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 164:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 163:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 162:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 161:
									streamingLiveBGMs = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterStreamingLiveBGM>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 160:
									gameCharacterUnit3dMotions = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MasterGameCharacterUnit3DMotion>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 159:
									appeals = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAppeal>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 158:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 157:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 156:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 155:
									eventBreakTimes = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventBreakTime>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 154:
									eventCards = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventCard>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 153:
									eventStoryUnits = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventStoryUnit[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 152:
									homeExchangeButtons = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterHomeExchangeButton[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 151:
									materialExchangeSummaries = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MasterMaterialExchangeSummary>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 150:
									preliminaryTournaments = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPreliminaryTournament[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 149:
									eventExchangeSummaries = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventExchangeSummary>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 148:
									eventStoryEpisodes = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.EventStoryEpisode>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 147:
									eventStories = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventStory>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 146:
									eventItems = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventItem>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 145:
									eventRarityBonusRateCorrespondenceTableForBonusRates = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::System.Collections.Generic.List<global::Sekai.MasterEventRarityBonusRate>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 144:
									eventRarityBonusRates = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventRarityBonusRate>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 143:
									eventCorrespondenceTableForEventShuffleUnitBonuses = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterEventShuffleUnitBonus>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 142:
									eventShuffleUnitBonuses = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventShuffleUnitBonus>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 141:
									eventCorrespondenceTableForEventDeckBonuses = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventDeckBonus>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 140:
									eventDeckBonuses = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventDeckBonus>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 139:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 138:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 137:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 136:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 135:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 134:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 133:
									eventMusics = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventMusic>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 132:
									events = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEvent>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 131:
									episodeMusicVideoCostumes = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEpisodeMusicVideoCostume>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 130:
									episodeBackgroundMusics = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEpisodeBackgroundMusic>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 129:
									episodeCharacters = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::Sekai.StoryType, global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEpisodeCharacter>>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 128:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 127:
									facilities = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterFacility>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 126:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 125:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 124:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 123:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 122:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 121:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 120:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 119:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 118:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 117:
									billingProducts = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBiilingProduct>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 116:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 115:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 114:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 113:
									character3ds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacter3D>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 112:
									gameCharacterUnitsCorrespondenceTableForUnitType = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, string>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 111:
									gameCharacterUnitsCorrespondenceTableForGameCharacterId = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, int>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 110:
									gameCharacterUnitById = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacterUnit>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 109:
									ngWordsArray = formatterResolver.GetFormatterWithVerify<string[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 108:
									gameCharacterUnits = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, global::Sekai.MasterGameCharacterUnit>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 107:
									virtualItems = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualItem>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 106:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 105:
									virtualShops = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualShop>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 104:
									avatarCoordinates = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarCoordinate>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 103:
									avatarSkinColors = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarSkinColor>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 102:
									avatarMotions = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarMotion>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 101:
									avatarCostumes = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarCostume>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 100:
									avatarAccessories = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarAccessory>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 99:
									wordings = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MasterWording>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 98:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 97:
									virtualLiveCheerMessageDisplayLimits = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveCheerMessageDisplayLimit>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 96:
									virtualLiveCheerMessages = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveCheerMessage>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 95:
									challengeLivePlayDayRewardPeriods = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLivePlayDayRewardPeriod>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 94:
									challengeLiveCharacters = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLiveCharacter>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 93:
									challengeLiveHighScoreRewards = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveHighScoreReward>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 92:
									challengeLiveStageExs = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStageEx>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 91:
									challengeLiveStages = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStage>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 90:
									challengeLiveDecks = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveDeck>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 89:
									challengeLives = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLive>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 88:
									honorGroups = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonorGroup>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 87:
									honors = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonor>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 86:
									characterProfiles = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterProfile>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 85:
									playerRankRewards = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPlayerRankReward>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 84:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 83:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 82:
									tips = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterTip[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 81:
									areaPlaylists = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaPlaylist>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 80:
									penlightColors = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPenlightColor>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 79:
									penlights = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPenlight>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 78:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 77:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 76:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 75:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 74:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 73:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 72:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 71:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 70:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 69:
									bondRankUpLive2ds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterBondRankUpLive2d>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 68:
									bondLive2ds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterBondLive2d>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 67:
									systemLive2ds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterSystemLive2D>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 66:
									musicDanceMembers = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicDanceMembers>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 65:
									musicAchievements = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAchievement>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 64:
									musicVocals = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicVocal>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 63:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 62:
									characterRankTableByCharacterId = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterCharacterRank>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 61:
									characterRanks = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterRank>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 60:
									stamps = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterStamp>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 59:
									googleAchievements = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterGoogleAchievement[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 58:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 57:
									jewelBehaviors = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterJewelBehavior>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 56:
									materialExchanges = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMaterialExchange>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 55:
									cardExchangeResources = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardExchangeResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 54:
									cardSkillCosts = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCardSkillCost>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 53:
									masterLessonRewards = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterMasterLessonReward>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 52:
									masterLessonTableByRarity = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::System.Collections.Generic.List<global::Sekai.MasterMasterLesson>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 51:
									masterLessons = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMasterLesson[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 50:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 49:
									liveStages = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveStage>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 48:
									ruleSlides = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRuleSlide>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 47:
									topics = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterTopic>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 46:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 45:
									costume2ds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCostume2d[]>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 44:
									cardCostume3ds = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardCostume3D[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 43:
									defaultAccessoryCostume3dModelsByIdAndUnitType = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::Sekai.MasterCostume3DModel>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 42:
									defaultAccessoryCostume3dModels = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DModel>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 41:
									costume3dModelNotAvailablePatterns = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCostume3dModelNotAvailablePattern[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 40:
									costume3dModels = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DModel[]>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 39:
									costume3ds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3D>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 38:
									configs = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterConfig>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 37:
									specialStories = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSpecialStory>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 36:
									unitStories = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitStory>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 35:
									unitStoryEpisodeGroups = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterUnitStoryEpisodeGroup>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 34:
									levels = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLevel>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 33:
									skillPracticeTickets = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSkillPracticeTicket>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 32:
									practiceTickets = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPracticeTicket>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 31:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 30:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 29:
									ingameCutins = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterIngameCutins>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 28:
									ingameComboScoreFactors = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, float>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 27:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 26:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 25:
									ingamePlayLevels = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterIngamePlayLevels>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 24:
									materials = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMaterial>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 23:
									areaItemLevels = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaItemLevel[]>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 22:
									areaItems = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaItem>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 21:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 20:
									shops = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShop>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 19:
									playLevelScores = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterPlayLevelScore>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 18:
									releaseConditions = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterReleaseCondition>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 17:
									musicTags = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::Sekai.MusicTag, global::Sekai.MasterMusicTag[]>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 16:
									musicDifficulties = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicDifficulty>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 15:
									musicCollaborations = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicCollaboration>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 14:
									musicAlls = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAll>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 13:
									cardSupplyGroups = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardSupplyGroup>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 12:
									cardSupplies = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardSupply>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 11:
									cardRarities = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::Sekai.MasterCardRarity>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 10:
									cardEpisodes = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCardEpisode>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 9:
									skills = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSkill>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 8:
									bondRewards = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsReward>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 7:
									bonds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBond>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 6:
									cards = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCard>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 5:
									character2ds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacter2D>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 4:
									areas = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterArea>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 3:
									actionSets = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterActionSet>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 2:
									unitProfiles = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitProfile>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 1:
									outsideCharacters = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterOutsideCharacter>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								default:
									gameCharacters = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacter>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								}
							}
							else
							{
								readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
						}
						num6 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num3 = num6 + (num5 + num3);
						num4++;
					}
					num7 = num6 + (num5 + num3);
				}
				else
				{
					num7 = num2 + offset;
					gameCharacters = null;
					outsideCharacters = null;
					unitProfiles = null;
					actionSets = null;
					areas = null;
					character2ds = null;
					cards = null;
					bonds = null;
					bondRewards = null;
					skills = null;
					cardEpisodes = null;
					cardRarities = null;
					cardSupplies = null;
					cardSupplyGroups = null;
					musicAlls = null;
					musicCollaborations = null;
					musicDifficulties = null;
					musicTags = null;
					releaseConditions = null;
					playLevelScores = null;
					shops = null;
					areaItems = null;
					areaItemLevels = null;
					materials = null;
					ingamePlayLevels = null;
					ingameComboScoreFactors = null;
					ingameCutins = null;
					practiceTickets = null;
					skillPracticeTickets = null;
					levels = null;
					unitStoryEpisodeGroups = null;
					unitStories = null;
					specialStories = null;
					configs = null;
					costume3ds = null;
					costume3dModels = null;
					costume3dModelNotAvailablePatterns = null;
					defaultAccessoryCostume3dModels = null;
					defaultAccessoryCostume3dModelsByIdAndUnitType = null;
					cardCostume3ds = null;
					costume2ds = null;
					topics = null;
					ruleSlides = null;
					liveStages = null;
					masterLessons = null;
					masterLessonTableByRarity = null;
					masterLessonRewards = null;
					cardSkillCosts = null;
					cardExchangeResources = null;
					materialExchanges = null;
					jewelBehaviors = null;
					googleAchievements = null;
					stamps = null;
					characterRanks = null;
					characterRankTableByCharacterId = null;
					musicVocals = null;
					musicAchievements = null;
					musicDanceMembers = null;
					systemLive2ds = null;
					bondLive2ds = null;
					bondRankUpLive2ds = null;
					penlights = null;
					penlightColors = null;
					areaPlaylists = null;
					tips = null;
					playerRankRewards = null;
					characterProfiles = null;
					honors = null;
					honorGroups = null;
					challengeLives = null;
					challengeLiveDecks = null;
					challengeLiveStages = null;
					challengeLiveStageExs = null;
					challengeLiveHighScoreRewards = null;
					challengeLiveCharacters = null;
					challengeLivePlayDayRewardPeriods = null;
					virtualLiveCheerMessages = null;
					virtualLiveCheerMessageDisplayLimits = null;
					wordings = null;
					avatarAccessories = null;
					avatarCostumes = null;
					avatarMotions = null;
					avatarSkinColors = null;
					avatarCoordinates = null;
					virtualShops = null;
					virtualItems = null;
					gameCharacterUnits = null;
					ngWordsArray = null;
					gameCharacterUnitById = null;
					gameCharacterUnitsCorrespondenceTableForGameCharacterId = null;
					gameCharacterUnitsCorrespondenceTableForUnitType = null;
					character3ds = null;
					billingProducts = null;
					facilities = null;
					episodeCharacters = null;
					episodeBackgroundMusics = null;
					episodeMusicVideoCostumes = null;
					events = null;
					eventMusics = null;
					eventDeckBonuses = null;
					eventCorrespondenceTableForEventDeckBonuses = null;
					eventShuffleUnitBonuses = null;
					eventCorrespondenceTableForEventShuffleUnitBonuses = null;
					eventRarityBonusRates = null;
					eventRarityBonusRateCorrespondenceTableForBonusRates = null;
					eventItems = null;
					eventStories = null;
					eventStoryEpisodes = null;
					eventExchangeSummaries = null;
					preliminaryTournaments = null;
					materialExchangeSummaries = null;
					homeExchangeButtons = null;
					eventStoryUnits = null;
					eventCards = null;
					eventBreakTimes = null;
					appeals = null;
					gameCharacterUnit3dMotions = null;
					streamingLiveBGMs = null;
					streamingLiveTickets = null;
					bondsHonorWords = null;
					honorBackgrounds = null;
					honorWords = null;
					bondsHonors = null;
					specialSeasons = null;
					specialSeasonAreas = null;
					virtualBoothShops = null;
					clientConfigs = null;
					rankMatchPenalty = null;
					rankMatchPlacement = null;
					rankMatchBonusPointCondition = null;
					rankMatchTier = null;
					rankMatchGrade = null;
					rankMatchClass = null;
					rankMatchSeason = null;
					rankMatchTierBonusPoints = null;
					virtualLivePamphlets = null;
					rankMatchSeasonTierMusicPlayLevels = null;
					musicAssetVariants = null;
					musicCategories = null;
					musicOriginals = null;
					limitedTitleScreens = null;
					paidVirtualLiveMap = null;
					streamingLiveArchives = null;
					streamingLiveCategory = null;
					limitedTimeMusics = null;
					virtualItemRelations = null;
					virtualLiveCheerMessageRelations = null;
					worldBlooms = null;
					another3dmvCutIns = null;
					worldBloomSupportDeckBonuses = null;
					cardExtras = null;
					subGameCharacters = null;
					musicSoundTracks = null;
					musicSoundTrackCategories = null;
					characterArchiveVoices = null;
					characterArchiveVoiceTags = null;
					liveClearVoices = null;
					materialAutoExchangeMusicVocals = null;
					areaSpiritWorldTrees = null;
					areaDecorations = null;
					serialCodeCampaigns = null;
					serialCodeItems = null;
					subGameCharacterPenlightColors = null;
					worldBloomSupportDeckUnitEventLimitedBonuses = null;
					playerFrames = null;
					playerFrameGroups = null;
					playerFrameParts = null;
					worldBloomCostume2ds = null;
					oneTimeBehaviors = null;
					eventHonorBonuses = null;
					eventSkillScoreUpLimits = null;
					eventCardBonusLimits = null;
					eventTotalPowerLimits = null;
					virtualLiveGroups = null;
					virtualLiveTransitionItems = null;
					collaborationModes = null;
					penlightUnits = null;
				}
				readSize = num7 - offset;
				cachedMaserDataAll = new global::Sekai.CachedMaserDataAll();
				cachedMaserDataAll.gameCharacters = gameCharacters;
				cachedMaserDataAll.outsideCharacters = outsideCharacters;
				cachedMaserDataAll.unitProfiles = unitProfiles;
				cachedMaserDataAll.actionSets = actionSets;
				cachedMaserDataAll.areas = areas;
				cachedMaserDataAll.character2ds = character2ds;
				cachedMaserDataAll.cards = cards;
				cachedMaserDataAll.bonds = bonds;
				cachedMaserDataAll.bondRewards = bondRewards;
				cachedMaserDataAll.skills = skills;
				cachedMaserDataAll.cardEpisodes = cardEpisodes;
				cachedMaserDataAll.cardRarities = cardRarities;
				cachedMaserDataAll.cardSupplies = cardSupplies;
				cachedMaserDataAll.cardSupplyGroups = cardSupplyGroups;
				cachedMaserDataAll.musicAlls = musicAlls;
				cachedMaserDataAll.musicCollaborations = musicCollaborations;
				cachedMaserDataAll.musicDifficulties = musicDifficulties;
				cachedMaserDataAll.musicTags = musicTags;
				cachedMaserDataAll.releaseConditions = releaseConditions;
				cachedMaserDataAll.playLevelScores = playLevelScores;
				cachedMaserDataAll.shops = shops;
				cachedMaserDataAll.areaItems = areaItems;
				cachedMaserDataAll.areaItemLevels = areaItemLevels;
				cachedMaserDataAll.materials = materials;
				cachedMaserDataAll.ingamePlayLevels = ingamePlayLevels;
				cachedMaserDataAll.ingameComboScoreFactors = ingameComboScoreFactors;
				cachedMaserDataAll.ingameCutins = ingameCutins;
				cachedMaserDataAll.practiceTickets = practiceTickets;
				cachedMaserDataAll.skillPracticeTickets = skillPracticeTickets;
				cachedMaserDataAll.levels = levels;
				cachedMaserDataAll.unitStoryEpisodeGroups = unitStoryEpisodeGroups;
				cachedMaserDataAll.unitStories = unitStories;
				cachedMaserDataAll.specialStories = specialStories;
				cachedMaserDataAll.configs = configs;
				cachedMaserDataAll.costume3ds = costume3ds;
				cachedMaserDataAll.costume3dModels = costume3dModels;
				cachedMaserDataAll.costume3dModelNotAvailablePatterns = costume3dModelNotAvailablePatterns;
				cachedMaserDataAll.defaultAccessoryCostume3dModels = defaultAccessoryCostume3dModels;
				cachedMaserDataAll.defaultAccessoryCostume3dModelsByIdAndUnitType = defaultAccessoryCostume3dModelsByIdAndUnitType;
				cachedMaserDataAll.cardCostume3ds = cardCostume3ds;
				cachedMaserDataAll.costume2ds = costume2ds;
				cachedMaserDataAll.topics = topics;
				cachedMaserDataAll.ruleSlides = ruleSlides;
				cachedMaserDataAll.liveStages = liveStages;
				cachedMaserDataAll.masterLessons = masterLessons;
				cachedMaserDataAll.masterLessonTableByRarity = masterLessonTableByRarity;
				cachedMaserDataAll.masterLessonRewards = masterLessonRewards;
				cachedMaserDataAll.cardSkillCosts = cardSkillCosts;
				cachedMaserDataAll.cardExchangeResources = cardExchangeResources;
				cachedMaserDataAll.materialExchanges = materialExchanges;
				cachedMaserDataAll.jewelBehaviors = jewelBehaviors;
				cachedMaserDataAll.googleAchievements = googleAchievements;
				cachedMaserDataAll.stamps = stamps;
				cachedMaserDataAll.characterRanks = characterRanks;
				cachedMaserDataAll.characterRankTableByCharacterId = characterRankTableByCharacterId;
				cachedMaserDataAll.musicVocals = musicVocals;
				cachedMaserDataAll.musicAchievements = musicAchievements;
				cachedMaserDataAll.musicDanceMembers = musicDanceMembers;
				cachedMaserDataAll.systemLive2ds = systemLive2ds;
				cachedMaserDataAll.bondLive2ds = bondLive2ds;
				cachedMaserDataAll.bondRankUpLive2ds = bondRankUpLive2ds;
				cachedMaserDataAll.penlights = penlights;
				cachedMaserDataAll.penlightColors = penlightColors;
				cachedMaserDataAll.areaPlaylists = areaPlaylists;
				cachedMaserDataAll.tips = tips;
				cachedMaserDataAll.playerRankRewards = playerRankRewards;
				cachedMaserDataAll.characterProfiles = characterProfiles;
				cachedMaserDataAll.honors = honors;
				cachedMaserDataAll.honorGroups = honorGroups;
				cachedMaserDataAll.challengeLives = challengeLives;
				cachedMaserDataAll.challengeLiveDecks = challengeLiveDecks;
				cachedMaserDataAll.challengeLiveStages = challengeLiveStages;
				cachedMaserDataAll.challengeLiveStageExs = challengeLiveStageExs;
				cachedMaserDataAll.challengeLiveHighScoreRewards = challengeLiveHighScoreRewards;
				cachedMaserDataAll.challengeLiveCharacters = challengeLiveCharacters;
				cachedMaserDataAll.challengeLivePlayDayRewardPeriods = challengeLivePlayDayRewardPeriods;
				cachedMaserDataAll.virtualLiveCheerMessages = virtualLiveCheerMessages;
				cachedMaserDataAll.virtualLiveCheerMessageDisplayLimits = virtualLiveCheerMessageDisplayLimits;
				cachedMaserDataAll.wordings = wordings;
				cachedMaserDataAll.avatarAccessories = avatarAccessories;
				cachedMaserDataAll.avatarCostumes = avatarCostumes;
				cachedMaserDataAll.avatarMotions = avatarMotions;
				cachedMaserDataAll.avatarSkinColors = avatarSkinColors;
				cachedMaserDataAll.avatarCoordinates = avatarCoordinates;
				cachedMaserDataAll.virtualShops = virtualShops;
				cachedMaserDataAll.virtualItems = virtualItems;
				cachedMaserDataAll.gameCharacterUnits = gameCharacterUnits;
				cachedMaserDataAll.ngWordsArray = ngWordsArray;
				cachedMaserDataAll.gameCharacterUnitById = gameCharacterUnitById;
				cachedMaserDataAll.gameCharacterUnitsCorrespondenceTableForGameCharacterId = gameCharacterUnitsCorrespondenceTableForGameCharacterId;
				cachedMaserDataAll.gameCharacterUnitsCorrespondenceTableForUnitType = gameCharacterUnitsCorrespondenceTableForUnitType;
				cachedMaserDataAll.character3ds = character3ds;
				cachedMaserDataAll.billingProducts = billingProducts;
				cachedMaserDataAll.facilities = facilities;
				cachedMaserDataAll.episodeCharacters = episodeCharacters;
				cachedMaserDataAll.episodeBackgroundMusics = episodeBackgroundMusics;
				cachedMaserDataAll.episodeMusicVideoCostumes = episodeMusicVideoCostumes;
				cachedMaserDataAll.events = events;
				cachedMaserDataAll.eventMusics = eventMusics;
				cachedMaserDataAll.eventDeckBonuses = eventDeckBonuses;
				cachedMaserDataAll.eventCorrespondenceTableForEventDeckBonuses = eventCorrespondenceTableForEventDeckBonuses;
				cachedMaserDataAll.eventShuffleUnitBonuses = eventShuffleUnitBonuses;
				cachedMaserDataAll.eventCorrespondenceTableForEventShuffleUnitBonuses = eventCorrespondenceTableForEventShuffleUnitBonuses;
				cachedMaserDataAll.eventRarityBonusRates = eventRarityBonusRates;
				cachedMaserDataAll.eventRarityBonusRateCorrespondenceTableForBonusRates = eventRarityBonusRateCorrespondenceTableForBonusRates;
				cachedMaserDataAll.eventItems = eventItems;
				cachedMaserDataAll.eventStories = eventStories;
				cachedMaserDataAll.eventStoryEpisodes = eventStoryEpisodes;
				cachedMaserDataAll.eventExchangeSummaries = eventExchangeSummaries;
				cachedMaserDataAll.preliminaryTournaments = preliminaryTournaments;
				cachedMaserDataAll.materialExchangeSummaries = materialExchangeSummaries;
				cachedMaserDataAll.homeExchangeButtons = homeExchangeButtons;
				cachedMaserDataAll.eventStoryUnits = eventStoryUnits;
				cachedMaserDataAll.eventCards = eventCards;
				cachedMaserDataAll.eventBreakTimes = eventBreakTimes;
				cachedMaserDataAll.appeals = appeals;
				cachedMaserDataAll.gameCharacterUnit3dMotions = gameCharacterUnit3dMotions;
				cachedMaserDataAll.streamingLiveBGMs = streamingLiveBGMs;
				cachedMaserDataAll.streamingLiveTickets = streamingLiveTickets;
				cachedMaserDataAll.bondsHonorWords = bondsHonorWords;
				cachedMaserDataAll.honorBackgrounds = honorBackgrounds;
				cachedMaserDataAll.honorWords = honorWords;
				cachedMaserDataAll.bondsHonors = bondsHonors;
				cachedMaserDataAll.specialSeasons = specialSeasons;
				cachedMaserDataAll.specialSeasonAreas = specialSeasonAreas;
				cachedMaserDataAll.virtualBoothShops = virtualBoothShops;
				cachedMaserDataAll.clientConfigs = clientConfigs;
				cachedMaserDataAll.rankMatchPenalty = rankMatchPenalty;
				cachedMaserDataAll.rankMatchPlacement = rankMatchPlacement;
				cachedMaserDataAll.rankMatchBonusPointCondition = rankMatchBonusPointCondition;
				cachedMaserDataAll.rankMatchTier = rankMatchTier;
				cachedMaserDataAll.rankMatchGrade = rankMatchGrade;
				cachedMaserDataAll.rankMatchClass = rankMatchClass;
				cachedMaserDataAll.rankMatchSeason = rankMatchSeason;
				cachedMaserDataAll.rankMatchTierBonusPoints = rankMatchTierBonusPoints;
				cachedMaserDataAll.virtualLivePamphlets = virtualLivePamphlets;
				cachedMaserDataAll.rankMatchSeasonTierMusicPlayLevels = rankMatchSeasonTierMusicPlayLevels;
				cachedMaserDataAll.musicAssetVariants = musicAssetVariants;
				cachedMaserDataAll.musicCategories = musicCategories;
				cachedMaserDataAll.musicOriginals = musicOriginals;
				cachedMaserDataAll.limitedTitleScreens = limitedTitleScreens;
				cachedMaserDataAll.paidVirtualLiveMap = paidVirtualLiveMap;
				cachedMaserDataAll.streamingLiveArchives = streamingLiveArchives;
				cachedMaserDataAll.streamingLiveCategory = streamingLiveCategory;
				cachedMaserDataAll.limitedTimeMusics = limitedTimeMusics;
				cachedMaserDataAll.virtualItemRelations = virtualItemRelations;
				cachedMaserDataAll.virtualLiveCheerMessageRelations = virtualLiveCheerMessageRelations;
				cachedMaserDataAll.worldBlooms = worldBlooms;
				cachedMaserDataAll.another3dmvCutIns = another3dmvCutIns;
				cachedMaserDataAll.worldBloomSupportDeckBonuses = worldBloomSupportDeckBonuses;
				cachedMaserDataAll.cardExtras = cardExtras;
				cachedMaserDataAll.subGameCharacters = subGameCharacters;
				cachedMaserDataAll.musicSoundTracks = musicSoundTracks;
				cachedMaserDataAll.musicSoundTrackCategories = musicSoundTrackCategories;
				cachedMaserDataAll.characterArchiveVoices = characterArchiveVoices;
				cachedMaserDataAll.characterArchiveVoiceTags = characterArchiveVoiceTags;
				cachedMaserDataAll.liveClearVoices = liveClearVoices;
				cachedMaserDataAll.materialAutoExchangeMusicVocals = materialAutoExchangeMusicVocals;
				cachedMaserDataAll.areaSpiritWorldTrees = areaSpiritWorldTrees;
				cachedMaserDataAll.areaDecorations = areaDecorations;
				cachedMaserDataAll.serialCodeCampaigns = serialCodeCampaigns;
				cachedMaserDataAll.serialCodeItems = serialCodeItems;
				cachedMaserDataAll.subGameCharacterPenlightColors = subGameCharacterPenlightColors;
				cachedMaserDataAll.worldBloomSupportDeckUnitEventLimitedBonuses = worldBloomSupportDeckUnitEventLimitedBonuses;
				cachedMaserDataAll.playerFrames = playerFrames;
				cachedMaserDataAll.playerFrameGroups = playerFrameGroups;
				cachedMaserDataAll.playerFrameParts = playerFrameParts;
				cachedMaserDataAll.worldBloomCostume2ds = worldBloomCostume2ds;
				cachedMaserDataAll.oneTimeBehaviors = oneTimeBehaviors;
				cachedMaserDataAll.eventHonorBonuses = eventHonorBonuses;
				cachedMaserDataAll.eventSkillScoreUpLimits = eventSkillScoreUpLimits;
				cachedMaserDataAll.eventCardBonusLimits = eventCardBonusLimits;
				cachedMaserDataAll.eventTotalPowerLimits = eventTotalPowerLimits;
				cachedMaserDataAll.virtualLiveGroups = virtualLiveGroups;
				cachedMaserDataAll.virtualLiveTransitionItems = virtualLiveTransitionItems;
				cachedMaserDataAll.collaborationModes = collaborationModes;
				cachedMaserDataAll.penlightUnits = penlightUnits;
			}
			return cachedMaserDataAll;
		}
	}
}
