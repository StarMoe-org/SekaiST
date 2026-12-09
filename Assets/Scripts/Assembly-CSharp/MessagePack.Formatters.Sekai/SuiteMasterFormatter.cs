using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai
{
	public sealed class SuiteMasterFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.SuiteMaster>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public SuiteMasterFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "mysekaiRankObtainedExps", 0 },
				{ "gameCharacters", 1 },
				{ "outsideCharacters", 2 },
				{ "unitProfiles", 3 },
				{ "actionSets", 4 },
				{ "areas", 5 },
				{ "character2ds", 6 },
				{ "cards", 7 },
				{ "skills", 8 },
				{ "cardEpisodes", 9 },
				{ "cardRarities", 10 },
				{ "cardSupplies", 11 },
				{ "cardSupplyGroups", 12 },
				{ "musics", 13 },
				{ "musicArtists", 14 },
				{ "musicTags", 15 },
				{ "musicCollaborations", 16 },
				{ "musicDifficulties", 17 },
				{ "musicVocals", 18 },
				{ "musicAchievements", 19 },
				{ "musicDanceMembers", 20 },
				{ "musicVideoCharacters", 21 },
				{ "releaseConditions", 22 },
				{ "playLevelScores", 23 },
				{ "shops", 24 },
				{ "shopItems", 25 },
				{ "costume3dShopItems", 26 },
				{ "areaItems", 27 },
				{ "areaItemLevels", 28 },
				{ "materials", 29 },
				{ "ingamePlayLevels", 30 },
				{ "ingameNotes", 31 },
				{ "ingameNoteJudges", 32 },
				{ "ingameCombos", 33 },
				{ "ingameCutins", 34 },
				{ "ingameCutinCharacters", 35 },
				{ "ingameJudgeFrames", 36 },
				{ "gachas", 37 },
				{ "gachaBonuses", 38 },
				{ "gachaBonusPoints", 39 },
				{ "gachaExtras", 40 },
				{ "gachaTabs", 41 },
				{ "gachaBonusItemReceivableRewards", 42 },
				{ "gachaBonusRewardItemGroups", 43 },
				{ "gachaFreebieGroups", 44 },
				{ "gachaCharacterBonuses", 45 },
				{ "rateChoiceGachaWishes", 46 },
				{ "customProfileGachaTabs", 47 },
				{ "giftGachaExchanges", 48 },
				{ "practiceTickets", 49 },
				{ "skillPracticeTickets", 50 },
				{ "levels", 51 },
				{ "unitStoryEpisodeGroups", 52 },
				{ "unitStories", 53 },
				{ "specialStories", 54 },
				{ "configs", 55 },
				{ "costume3ds", 56 },
				{ "costume3dModels", 57 },
				{ "costume3dModelNotAvailablePatterns", 58 },
				{ "costume3dModelDefaultHairs", 59 },
				{ "cardCostume3ds", 60 },
				{ "costume2ds", 61 },
				{ "customProfileCollectionResourceUnits", 62 },
				{ "topics", 63 },
				{ "ruleSlides", 64 },
				{ "liveStages", 65 },
				{ "multiLiveLobbies", 66 },
				{ "masterLessons", 67 },
				{ "masterLessonRewards", 68 },
				{ "cardSkillCosts", 69 },
				{ "cardExchangeResources", 70 },
				{ "materialExchangeSummaries", 71 },
				{ "homeExchangeButtons", 72 },
				{ "jewelBehaviors", 73 },
				{ "boostItems", 74 },
				{ "googleAchievements", 75 },
				{ "stamps", 76 },
				{ "characterRanks", 77 },
				{ "characterMissionTypeOrders", 78 },
				{ "systemLive2ds", 79 },
				{ "normalMissions", 80 },
				{ "beginnerMissions", 81 },
				{ "beginnerMissionV2s", 82 },
				{ "honorMissions", 83 },
				{ "honorMissionTypeOrders", 84 },
				{ "eventMissions", 85 },
				{ "eventMissionSelectableRewards", 86 },
				{ "liveMissions", 87 },
				{ "liveMissionPeriods", 88 },
				{ "penlights", 89 },
				{ "penlightColors", 90 },
				{ "resourceBoxes", 91 },
				{ "areaPlaylists", 92 },
				{ "tips", 93 },
				{ "gachaCeilItems", 94 },
				{ "gachaCeilExchangeSummaries", 95 },
				{ "playerRankRewards", 96 },
				{ "characterProfiles", 97 },
				{ "honors", 98 },
				{ "honorGroups", 99 },
				{ "challengeLives", 100 },
				{ "challengeLiveDecks", 101 },
				{ "challengeLiveStages", 102 },
				{ "challengeLiveStageExs", 103 },
				{ "challengeLiveHighScoreRewards", 104 },
				{ "challengeLiveCharacters", 105 },
				{ "challengeLivePlayDayRewardPeriods", 106 },
				{ "virtualLives", 107 },
				{ "virtualLiveCheerMessages", 108 },
				{ "panelMissionCampaigns", 109 },
				{ "virtualLiveCheerMessageDisplayLimits", 110 },
				{ "gameCharacterUnits", 111 },
				{ "wordings", 112 },
				{ "avatarAccessories", 113 },
				{ "avatarCostumes", 114 },
				{ "avatarMotions", 115 },
				{ "avatarSkinColors", 116 },
				{ "avatarCoordinates", 117 },
				{ "virtualShops", 118 },
				{ "virtualItems", 119 },
				{ "ngWords", 120 },
				{ "character3ds", 121 },
				{ "billingShopItems", 122 },
				{ "billingShopItemGroups", 123 },
				{ "billingShopItemExchangeCosts", 124 },
				{ "billingProducts", 125 },
				{ "colorfulPasses", 126 },
				{ "colorfulPassV2s", 127 },
				{ "liveMissionPasses", 128 },
				{ "loginBonuses", 129 },
				{ "beginnerLoginBonuses", 130 },
				{ "beginnerLoginBonusSummaries", 131 },
				{ "limitedLoginBonuses", 132 },
				{ "loginBonusLive2ds", 133 },
				{ "gachaTickets", 134 },
				{ "facilities", 135 },
				{ "boosts", 136 },
				{ "episodeCharacters", 137 },
				{ "episodeBackgroundMusics", 138 },
				{ "episodeMusicVideoCostumes", 139 },
				{ "events", 140 },
				{ "cheerfulCarnivalSummaries", 141 },
				{ "cheerfulCarnivalTeams", 142 },
				{ "cheerfulCarnivalPartyNames", 143 },
				{ "cheerfulCarnivalCharacterPartyNames", 144 },
				{ "cheerfulCarnivalLiveTeamPointBonuses", 145 },
				{ "cheerfulCarnivalResultRewards", 146 },
				{ "eventDeckBonuses", 147 },
				{ "eventShuffleUnitBonuses", 148 },
				{ "eventRarityBonusRates", 149 },
				{ "eventItems", 150 },
				{ "eventStories", 151 },
				{ "eventExchangeSummaries", 152 },
				{ "preliminaryTournaments", 153 },
				{ "eventStoryUnits", 154 },
				{ "eventCards", 155 },
				{ "eventMusics", 156 },
				{ "eventBreakTimes", 157 },
				{ "eventBreakTimeMysekaiStaminas", 158 },
				{ "boostPresents", 159 },
				{ "boostPresentCosts", 160 },
				{ "appeals", 161 },
				{ "gameCharacterUnit3dMotions", 162 },
				{ "streamingLiveBgms", 163 },
				{ "customProfileTextColors", 164 },
				{ "customProfilePlayerInfoResources", 165 },
				{ "customProfileGeneralBackgroundResources", 166 },
				{ "customProfileStoryBackgroundResources", 167 },
				{ "customProfileCollectionResources", 168 },
				{ "customProfileMemberStandingPictureResources", 169 },
				{ "customProfileShapeResources", 170 },
				{ "customProfileTextFonts", 171 },
				{ "customProfileMemberResourceExcludeCards", 172 },
				{ "customProfileEtcResources", 173 },
				{ "customProfileCharacterIconResources", 174 },
				{ "customProfileMaterialResources", 175 },
				{ "customProfileUserInterfaceIconResources", 176 },
				{ "customProfileGachas", 177 },
				{ "customProfileGachaShops", 178 },
				{ "collectionShopTabs", 179 },
				{ "virtualLiveTickets", 180 },
				{ "bondsHonorWords", 181 },
				{ "honorBackgrounds", 182 },
				{ "honorWords", 183 },
				{ "friendInvitationCampaigns", 184 },
				{ "omikujis", 185 },
				{ "omikujiGroups", 186 },
				{ "omikujiCosts", 187 },
				{ "omikujiRewards", 188 },
				{ "omikujiRates", 189 },
				{ "bondsHonors", 190 },
				{ "specialSeasons", 191 },
				{ "specialSeasonAreas", 192 },
				{ "bonds", 193 },
				{ "bondsRewards", 194 },
				{ "bondsLive2ds", 195 },
				{ "bondsRankUpLive2ds", 196 },
				{ "virtualBoothShops", 197 },
				{ "clientConfigs", 198 },
				{ "ingameNoteJudgeTechnicalScores", 199 },
				{ "rankMatchPenalties", 200 },
				{ "rankMatchPlacements", 201 },
				{ "rankMatchBonusPointConditions", 202 },
				{ "rankMatchTiers", 203 },
				{ "rankMatchGrades", 204 },
				{ "rankMatchClasses", 205 },
				{ "rankMatchSeasons", 206 },
				{ "rankMatchTierBonusPoints", 207 },
				{ "virtualLivePamphlets", 208 },
				{ "musicAssetVariants", 209 },
				{ "musicCategories", 210 },
				{ "musicOriginals", 211 },
				{ "limitedTitleScreens", 212 },
				{ "characterMissionV2s", 213 },
				{ "characterMissionV2ExJsons", 214 },
				{ "characterMissionV2ParameterGroups", 215 },
				{ "characterMissionV2AreaItems", 216 },
				{ "paidVirtualLives", 217 },
				{ "streamingLiveArchives", 218 },
				{ "paidVirtualLiveShopItems", 219 },
				{ "streamingLiveCategory", 220 },
				{ "paidVirtualLiveShopItemGroups", 221 },
				{ "limitedTimeMusics", 222 },
				{ "worldBlooms", 223 },
				{ "virtualItemRelations", 224 },
				{ "virtualLiveCheerMessageRelations", 225 },
				{ "another3dmvCutIns", 226 },
				{ "worldBloomSupportDeckBonuses", 227 },
				{ "worldBloomChapterRankingRewardRanges", 228 },
				{ "cardExtras", 229 },
				{ "subGameCharacters", 230 },
				{ "musicSoundTracks", 231 },
				{ "musicSoundTrackCategories", 232 },
				{ "characterArchiveVoices", 233 },
				{ "characterArchiveVoiceTags", 234 },
				{ "liveClearVoices", 235 },
				{ "adRewards", 236 },
				{ "materialAutoExchangeMusicVocals", 237 },
				{ "areaSpiritWorldTrees", 238 },
				{ "areaDecorations", 239 },
				{ "storyMissions", 240 },
				{ "serialCodeCampaigns", 241 },
				{ "serialCodeItems", 242 },
				{ "billingShopTabParents", 243 },
				{ "billingShopTabChildren", 244 },
				{ "virtualShopItemFirstPurchaseBonuses", 245 },
				{ "subGameCharacterPenlightColors", 246 },
				{ "characterArchiveMysekaiCharacterTalkGroups", 247 },
				{ "worldBloomSupportDeckUnitEventLimitedBonuses", 248 },
				{ "characterArchiveMysekaiCharacterTalkGroupTags", 249 },
				{ "birthdayParties", 250 },
				{ "birthdayPartyDeliveryRewards", 251 },
				{ "birthdayPartyDeliveryTotalRewards", 252 },
				{ "birthdayPartyDeliveryPointBonuses", 253 },
				{ "birthdayPartyMysekaiFixtures", 254 },
				{ "birthdayPartyScenarios", 255 },
				{ "playerFrames", 256 },
				{ "playerFrameGroups", 257 },
				{ "playerFrameParts", 258 },
				{ "worldBloomCostume2ds", 259 },
				{ "oneTimeBehaviors", 260 },
				{ "eventHonorBonuses", 261 },
				{ "eventSkillScoreUpLimits", 262 },
				{ "eventCardBonusLimits", 263 },
				{ "eventMysekaiFixtureGameCharacterPerformanceBonusLimits", 264 },
				{ "eventTotalPowerLimits", 265 },
				{ "virtualLiveGroups", 266 },
				{ "virtualLiveTransitionItems", 267 },
				{ "collaborationModes", 268 },
				{ "customMusicScoreTags", 269 },
				{ "customMusicScoreDifficultyPlayLevels", 270 },
				{ "customMusicScoreOfficialCreatorProfiles", 271 },
				{ "customMusicScoreOfficialCreators", 272 },
				{ "mysekaiSites", 273 },
				{ "mysekaiSiteLevels", 274 },
				{ "mysekaiSiteGroups", 275 },
				{ "mysekaiSiteLayouts", 276 },
				{ "mysekaiMaterials", 277 },
				{ "mysekaiItems", 278 },
				{ "mysekaiTools", 279 },
				{ "mysekaiBlueprints", 280 },
				{ "mysekaiBlueprintTerms", 281 },
				{ "mysekaiGameCharacterUnitGroups", 282 },
				{ "mysekaiReleaseConditionIcons", 283 },
				{ "mysekaiRankReleases", 284 },
				{ "mysekaiFixturePutLimitLevels", 285 },
				{ "mysekaiStaminas", 286 },
				{ "mysekaiStaminaRecovery", 287 },
				{ "mysekaiSiteBgms", 288 },
				{ "mysekaiPhenomenas", 289 },
				{ "mysekaiPhenomenaBackgroundColors", 290 },
				{ "mysekaiPhenomenaGroups", 291 },
				{ "mysekaiPhenomenaBgms", 292 },
				{ "mysekaiFixtures", 293 },
				{ "mysekaiFixturePlayerTimelines", 294 },
				{ "mysekaiSiteMysekaiPhenomenaSounds", 295 },
				{ "mysekaiCharacterTalkTweetAfterEditHousingLayouts", 296 },
				{ "mysekaiFixtureTags", 297 },
				{ "mysekaiFixtureTagGroups", 298 },
				{ "mysekaiFixtureTabViews", 299 },
				{ "mysekaiFixtureMainGenres", 300 },
				{ "mysekaiFixtureSubGenres", 301 },
				{ "mysekaiItemTabs", 302 },
				{ "mysekaiMaterialTabs", 303 },
				{ "mysekaiToolTabs", 304 },
				{ "mysekaiSystemFixtures", 305 },
				{ "mysekaiSystemFixtureTypeIcons", 306 },
				{ "penlightUnits", 307 },
				{ "mysekaiBlueprintMysekaiMaterialCosts", 308 },
				{ "mysekaiBlueprintTermMysekaiMaterialCosts", 309 },
				{ "mysekaiFixturePutSounds", 310 },
				{ "mysekaiSiteHarvestFixtures", 311 },
				{ "mysekaiSiteBulkHarvests", 312 },
				{ "mysekaiSiteBulkHarvestTargets", 313 },
				{ "mysekaiSiteBulkHarvestTargetGroups", 314 },
				{ "mysekaiShops", 315 },
				{ "mysekaiShopCosts", 316 },
				{ "mysekaiCharacterTalks", 317 },
				{ "mysekaiRefreshTimePeriods", 318 },
				{ "mysekaiTutorialTalks", 319 },
				{ "mysekaiTutorialCutScenes", 320 },
				{ "mysekaiTutorialMysekaiCharacterTalkFixtureUniques", 321 },
				{ "mysekaiCharacterTalkMotions", 322 },
				{ "mysekaiCharacterTalkNoTalkMysekaiFixtureActions", 323 },
				{ "mysekaiCutScenes", 324 },
				{ "mysekaiCharacterTalkTogetherCommunications", 325 },
				{ "mysekaiCharacterTalkTweets", 326 },
				{ "mysekaiCharacterTalkTweetGreetings", 327 },
				{ "mysekaiCharacterTalkTweetGreetingConditions", 328 },
				{ "mysekaiPhenomenaTimePeriodTypeIntValues", 329 },
				{ "mysekaiCharacterTalkTweetWithoutRelatedTalks", 330 },
				{ "mysekaiCharacterTalkTweetHousingRoomSiteEntries", 331 },
				{ "mysekaiCharacterTalkConditions", 332 },
				{ "mysekaiCharacterTalkConditionGroups", 333 },
				{ "mysekaiCharacterTalkFixtureCommonTweetGroups", 334 },
				{ "mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroups", 335 },
				{ "mysekaiCharacterTalkFixtureCommons", 336 },
				{ "mysekaiCharacterTalkFixtureTimelines", 337 },
				{ "mysekaiCharacterTalkSomeCharacterTalks", 338 },
				{ "mysekaiCharacterTalkPreActions", 339 },
				{ "mysekaiCharacterTalkTerms", 340 },
				{ "mysekaiCharacterTalkFixtureTogetherCommunications", 341 },
				{ "mysekaiPhotoGameCharacterUnitCalls", 342 },
				{ "mysekaiGates", 343 },
				{ "mysekaiGateLevels", 344 },
				{ "mysekaiGateMaterialGroups", 345 },
				{ "mysekaiGateCharacterVisitCountRates", 346 },
				{ "mysekaiGateCharacterLotteries", 347 },
				{ "mysekaiGateSkins", 348 },
				{ "mysekaiGateCommonSkins", 349 },
				{ "mysekaiGateUnitSkins", 350 },
				{ "mysekaiGateRefreshSchedules", 351 },
				{ "mysekaiCustomFixtures", 352 },
				{ "mysekaiFixturePlants", 353 },
				{ "mysekaiRanks", 354 },
				{ "mysekaiMusicRecords", 355 },
				{ "mysekaiMaterialGameCharacterRelations", 356 },
				{ "mysekaiBlueprintMysekaiCanvasRelations", 357 },
				{ "cardMysekaiCanvasBonuses", 358 },
				{ "mysekaiFixtureOnlyDisassembleMaterials", 359 },
				{ "mysekaiRecycleResources", 360 },
				{ "mysekaiSiteHousingPreset", 361 },
				{ "mysekaiSiteHousingLayoutUnavailableZones", 362 },
				{ "mysekaiSiteHousingPresetGroups", 363 },
				{ "mysekaiConvertItems", 364 },
				{ "mysekaiConvertItemTabs", 365 },
				{ "mysekaiConvertItemObtainMysekaiBlueprints", 366 },
				{ "mysekaiConvertItemObtainMysekaiMusicRecords", 367 },
				{ "mysekaiConvertItemObtainMysekaiBlueprintChoices", 368 },
				{ "mysekaiConvertFixtureLevelReleases", 369 },
				{ "mysekaiConvertFixtureSlot", 370 },
				{ "mysekaiMusicRecordCategories", 371 },
				{ "mysekaiFixturePossessions", 372 },
				{ "mysekaiMaterialPossessions", 373 },
				{ "mysekaiPhotoDecorations", 374 },
				{ "mysekaiPhotoEffects", 375 },
				{ "mysekaiNormalMissionSheets", 376 },
				{ "mysekaiNormalMissions", 377 },
				{ "mysekaiNormalMissionRewards", 378 },
				{ "mysekaiNormalMissionRewardMysekaiRankObtainedExps", 379 },
				{ "mysekaiColorfulPass", 380 },
				{ "mysekaiMissionPasses", 381 },
				{ "mysekaiLiveMissionRewardGameCharacters", 382 },
				{ "mysekaiLiveMissionRewardMysekaiFixtures", 383 },
				{ "mysekaiFixtureMysekaiFixtureLabelRelations", 384 },
				{ "mysekaiFixtureLabels", 385 },
				{ "mysekaiBlueprintShops", 386 },
				{ "mysekaiSiteFootsteps", 387 },
				{ "mysekaiFixtureFootsteps", 388 },
				{ "mysekaiCharacterTalkActionPoints", 389 },
				{ "mysekaiTutorialUseResources", 390 },
				{ "mysekaiTutorialMysekaiStaminaLimits", 391 },
				{ "mysekaiTutorialMysekaiSiteHarvestFixtureGroups", 392 },
				{ "mysekaiMissionMysekaiFixtureGroups", 393 },
				{ "mysekaiReleaseElements", 394 },
				{ "mysekaiFixtureGameCharacterGroupPerformanceBonuses", 395 },
				{ "mysekaiFixtureGameCharacterPerformanceBonusLimit", 396 },
				{ "mysekaiFixtureGameCharacterGroups", 397 },
				{ "mysekaiHousingExhibitions", 398 },
				{ "mysekaiCharacterTalkSoloActions", 399 },
				{ "mysekaiFixtureIdleTimelines", 400 },
				{ "mysekaiFixtureCharacter2ds", 401 },
				{ "mysekaiHousingCompetitions", 402 },
				{ "mysekaiHousingCompetitionLotteryHours", 403 },
				{ "mysekaiHousingCompetitionReviewRanks", 404 },
				{ "mysekaiFixtureDisassembleResources", 405 }
			};
			____stringByteKeys = new byte[406][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiRankObtainedExps"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacters"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("outsideCharacters"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("unitProfiles"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("actionSets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("areas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("character2ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("skills"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardEpisodes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardRarities"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardSupplies"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardSupplyGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musics"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicArtists"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicTags"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicCollaborations"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicDifficulties"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicVocals"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicAchievements"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicDanceMembers"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicVideoCharacters"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("releaseConditions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("playLevelScores"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("shops"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("shopItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costume3dShopItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("areaItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("areaItemLevels"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("materials"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingamePlayLevels"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingameNotes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingameNoteJudges"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingameCombos"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingameCutins"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingameCutinCharacters"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingameJudgeFrames"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaBonusPoints"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaExtras"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaTabs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaBonusItemReceivableRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaBonusRewardItemGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaFreebieGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaCharacterBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rateChoiceGachaWishes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileGachaTabs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("giftGachaExchanges"),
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
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costume3dModelDefaultHairs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardCostume3ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costume2ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileCollectionResourceUnits"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("topics"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ruleSlides"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("liveStages"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("multiLiveLobbies"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("masterLessons"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("masterLessonRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardSkillCosts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardExchangeResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("materialExchangeSummaries"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("homeExchangeButtons"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("jewelBehaviors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("boostItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("googleAchievements"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("stamps"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterRanks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterMissionTypeOrders"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("systemLive2ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("normalMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("beginnerMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("beginnerMissionV2s"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("honorMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("honorMissionTypeOrders"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventMissionSelectableRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("liveMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("liveMissionPeriods"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("penlights"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("penlightColors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("resourceBoxes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("areaPlaylists"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("tips"),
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
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLives"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveCheerMessages"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("panelMissionCampaigns"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveCheerMessageDisplayLimits"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnits"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("wordings"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("avatarAccessories"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("avatarCostumes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("avatarMotions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("avatarSkinColors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("avatarCoordinates"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualShops"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ngWords"),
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
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cheerfulCarnivalSummaries"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cheerfulCarnivalTeams"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cheerfulCarnivalPartyNames"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cheerfulCarnivalCharacterPartyNames"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cheerfulCarnivalLiveTeamPointBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cheerfulCarnivalResultRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventDeckBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventShuffleUnitBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventRarityBonusRates"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventStories"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventExchangeSummaries"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("preliminaryTournaments"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventStoryUnits"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventCards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventMusics"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventBreakTimes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventBreakTimeMysekaiStaminas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("boostPresents"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("boostPresentCosts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("appeals"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnit3dMotions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("streamingLiveBgms"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileTextColors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfilePlayerInfoResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileGeneralBackgroundResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileStoryBackgroundResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileCollectionResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileMemberStandingPictureResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileShapeResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileTextFonts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileMemberResourceExcludeCards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileEtcResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileCharacterIconResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileMaterialResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileUserInterfaceIconResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileGachas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customProfileGachaShops"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("collectionShopTabs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveTickets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bondsHonorWords"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("honorBackgrounds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("honorWords"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("friendInvitationCampaigns"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("omikujis"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("omikujiGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("omikujiCosts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("omikujiRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("omikujiRates"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bondsHonors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("specialSeasons"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("specialSeasonAreas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bonds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bondsRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bondsLive2ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bondsRankUpLive2ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualBoothShops"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("clientConfigs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ingameNoteJudgeTechnicalScores"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchPenalties"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchPlacements"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchBonusPointConditions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchTiers"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchGrades"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchClasses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchSeasons"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchTierBonusPoints"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLivePamphlets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicAssetVariants"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicCategories"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicOriginals"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("limitedTitleScreens"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterMissionV2s"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterMissionV2ExJsons"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterMissionV2ParameterGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterMissionV2AreaItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("paidVirtualLives"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("streamingLiveArchives"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("paidVirtualLiveShopItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("streamingLiveCategory"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("paidVirtualLiveShopItemGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("limitedTimeMusics"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("worldBlooms"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualItemRelations"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveCheerMessageRelations"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("another3dmvCutIns"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("worldBloomSupportDeckBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("worldBloomChapterRankingRewardRanges"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardExtras"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("subGameCharacters"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicSoundTracks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicSoundTrackCategories"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterArchiveVoices"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterArchiveVoiceTags"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("liveClearVoices"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("adRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("materialAutoExchangeMusicVocals"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("areaSpiritWorldTrees"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("areaDecorations"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("storyMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("serialCodeCampaigns"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("serialCodeItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("billingShopTabParents"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("billingShopTabChildren"),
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
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSites"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteLevels"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteLayouts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiMaterials"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiTools"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiBlueprints"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiBlueprintTerms"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGameCharacterUnitGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiReleaseConditionIcons"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiRankReleases"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixturePutLimitLevels"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiStaminas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiStaminaRecovery"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteBgms"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhenomenas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhenomenaBackgroundColors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhenomenaGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhenomenaBgms"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtures"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixturePlayerTimelines"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteMysekaiPhenomenaSounds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkTweetAfterEditHousingLayouts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureTags"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureTagGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureTabViews"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureMainGenres"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureSubGenres"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiItemTabs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiMaterialTabs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiToolTabs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSystemFixtures"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSystemFixtureTypeIcons"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("penlightUnits"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiBlueprintMysekaiMaterialCosts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiBlueprintTermMysekaiMaterialCosts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixturePutSounds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteHarvestFixtures"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteBulkHarvests"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteBulkHarvestTargets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteBulkHarvestTargetGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiShops"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiShopCosts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiRefreshTimePeriods"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiTutorialTalks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiTutorialCutScenes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiTutorialMysekaiCharacterTalkFixtureUniques"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkMotions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkNoTalkMysekaiFixtureActions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCutScenes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkTogetherCommunications"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkTweets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkTweetGreetings"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkTweetGreetingConditions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiPhenomenaTimePeriodTypeIntValues"),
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
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGates"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateLevels"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateMaterialGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateCharacterVisitCountRates"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateCharacterLotteries"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateSkins"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateCommonSkins"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateUnitSkins"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateRefreshSchedules"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCustomFixtures"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixturePlants"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiRanks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiMusicRecords"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiMaterialGameCharacterRelations"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiBlueprintMysekaiCanvasRelations"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardMysekaiCanvasBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureOnlyDisassembleMaterials"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiRecycleResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteHousingPreset"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteHousingLayoutUnavailableZones"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteHousingPresetGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiConvertItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiConvertItemTabs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiConvertItemObtainMysekaiBlueprints"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiConvertItemObtainMysekaiMusicRecords"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiConvertItemObtainMysekaiBlueprintChoices"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiConvertFixtureLevelReleases"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiConvertFixtureSlot"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiMusicRecordCategories"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixturePossessions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiMaterialPossessions"),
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
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkActionPoints"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiTutorialUseResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiTutorialMysekaiStaminaLimits"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiTutorialMysekaiSiteHarvestFixtureGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiMissionMysekaiFixtureGroups"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiReleaseElements"),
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

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.SuiteMaster value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteMapHeader(ref bytes, offset, 406) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGameCharacter[]>().Serialize(ref bytes, num, value.gameCharacters, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterOutsideCharacter[]>().Serialize(ref bytes, num, value.outsideCharacters, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterUnitProfile[]>().Serialize(ref bytes, num, value.unitProfiles, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterActionSet[]>().Serialize(ref bytes, num, value.actionSets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterArea[]>().Serialize(ref bytes, num, value.areas, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCharacter2D[]>().Serialize(ref bytes, num, value.character2ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCard[]>().Serialize(ref bytes, num, value.cards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSkill[]>().Serialize(ref bytes, num, value.skills, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardEpisode[]>().Serialize(ref bytes, num, value.cardEpisodes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardRarity[]>().Serialize(ref bytes, num, value.cardRarities, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCardSupply[]>().Serialize(ref bytes, num, value.cardSupplies, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCardSupplyGroup[]>().Serialize(ref bytes, num, value.cardSupplyGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusic[]>().Serialize(ref bytes, num, value.musics, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[14]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicArtist[]>().Serialize(ref bytes, num, value.musicArtists, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[15]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicTag[]>().Serialize(ref bytes, num, value.musicTags, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[16]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicCollaboration[]>().Serialize(ref bytes, num, value.musicCollaborations, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[17]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicDifficulty[]>().Serialize(ref bytes, num, value.musicDifficulties, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[18]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicVocal[]>().Serialize(ref bytes, num, value.musicVocals, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[19]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicAchievement[]>().Serialize(ref bytes, num, value.musicAchievements, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[20]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicDanceMembers[]>().Serialize(ref bytes, num, value.musicDanceMembers, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[21]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicVideoCharacter[]>().Serialize(ref bytes, num, value.musicVideoCharacters, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[22]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterReleaseCondition[]>().Serialize(ref bytes, num, value.releaseConditions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[23]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPlayLevelScore[]>().Serialize(ref bytes, num, value.playLevelScores, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[24]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterShop[]>().Serialize(ref bytes, num, value.shops, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[25]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[26]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCostume3DShopItem[]>().Serialize(ref bytes, num, value.costume3dShopItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[27]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAreaItem[]>().Serialize(ref bytes, num, value.areaItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[28]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAreaItemLevel[]>().Serialize(ref bytes, num, value.areaItemLevels, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[29]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMaterial[]>().Serialize(ref bytes, num, value.materials, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[30]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterIngamePlayLevels[]>().Serialize(ref bytes, num, value.ingamePlayLevels, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[31]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[32]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[33]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[34]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterIngameCutins[]>().Serialize(ref bytes, num, value.ingameCutins, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[35]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterIngameCutinCharacters[]>().Serialize(ref bytes, num, value.ingameCutinCharacters, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[36]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[37]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[38]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[39]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[40]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[41]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[42]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[43]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[44]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[45]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[46]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[47]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[48]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[49]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPracticeTicket[]>().Serialize(ref bytes, num, value.practiceTickets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[50]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSkillPracticeTicket[]>().Serialize(ref bytes, num, value.skillPracticeTickets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[51]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterLevel[]>().Serialize(ref bytes, num, value.levels, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[52]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterUnitStoryEpisodeGroup[]>().Serialize(ref bytes, num, value.unitStoryEpisodeGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[53]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterUnitStory[]>().Serialize(ref bytes, num, value.unitStories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[54]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSpecialStory[]>().Serialize(ref bytes, num, value.specialStories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[55]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterConfig[]>().Serialize(ref bytes, num, value.configs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[56]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCostume3D[]>().Serialize(ref bytes, num, value.costume3ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[57]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCostume3DModel[]>().Serialize(ref bytes, num, value.costume3dModels, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[58]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCostume3dModelNotAvailablePattern[]>().Serialize(ref bytes, num, value.costume3dModelNotAvailablePatterns, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[59]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCostume3dModelDefaultHair[]>().Serialize(ref bytes, num, value.costume3dModelDefaultHairs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[60]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardCostume3D[]>().Serialize(ref bytes, num, value.cardCostume3ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[61]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCostume2d[]>().Serialize(ref bytes, num, value.costume2ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[62]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[63]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterTopic[]>().Serialize(ref bytes, num, value.topics, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[64]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRuleSlide[]>().Serialize(ref bytes, num, value.ruleSlides, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[65]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterLiveStage[]>().Serialize(ref bytes, num, value.liveStages, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[66]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[67]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMasterLesson[]>().Serialize(ref bytes, num, value.masterLessons, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[68]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMasterLessonReward[]>().Serialize(ref bytes, num, value.masterLessonRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[69]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardSkillCost[]>().Serialize(ref bytes, num, value.cardSkillCosts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[70]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardExchangeResource[]>().Serialize(ref bytes, num, value.cardExchangeResources, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[71]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MasterMaterialExchangeSummary>>().Serialize(ref bytes, num, value.materialExchangeSummaries, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[72]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterHomeExchangeButton[]>().Serialize(ref bytes, num, value.homeExchangeButtons, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[73]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterJewelBehavior[]>().Serialize(ref bytes, num, value.jewelBehaviors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[74]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[75]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterGoogleAchievement[]>().Serialize(ref bytes, num, value.googleAchievements, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[76]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterStamp[]>().Serialize(ref bytes, num, value.stamps, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[77]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCharacterRank[]>().Serialize(ref bytes, num, value.characterRanks, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[78]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[79]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSystemLive2D[]>().Serialize(ref bytes, num, value.systemLive2ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[80]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[81]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[82]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[83]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[84]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[85]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[86]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[87]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[88]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[89]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPenlight[]>().Serialize(ref bytes, num, value.penlights, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[90]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPenlightColor[]>().Serialize(ref bytes, num, value.penlightColors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[91]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterResourceBox[]>().Serialize(ref bytes, num, value.resourceBoxes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[92]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAreaPlaylist[]>().Serialize(ref bytes, num, value.areaPlaylists, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[93]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterTip[]>().Serialize(ref bytes, num, value.tips, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[94]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[95]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[96]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPlayerRankReward[]>().Serialize(ref bytes, num, value.playerRankRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[97]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCharacterProfile[]>().Serialize(ref bytes, num, value.characterProfiles, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[98]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterHonor[]>().Serialize(ref bytes, num, value.honors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[99]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterHonorGroup[]>().Serialize(ref bytes, num, value.honorGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[100]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterChallengeLive[]>().Serialize(ref bytes, num, value.challengeLives, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[101]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterChallengeLiveDeck[]>().Serialize(ref bytes, num, value.challengeLiveDecks, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[102]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterChallengeLiveStage[]>().Serialize(ref bytes, num, value.challengeLiveStages, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[103]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterChallengeLiveStageEx[]>().Serialize(ref bytes, num, value.challengeLiveStageExs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[104]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterChallengeLiveHighScoreReward[]>().Serialize(ref bytes, num, value.challengeLiveHighScoreRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[105]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterChallengeLiveCharacter[]>().Serialize(ref bytes, num, value.challengeLiveCharacters, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[106]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterChallengeLivePlayDayRewardPeriod[]>().Serialize(ref bytes, num, value.challengeLivePlayDayRewardPeriods, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[107]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLive[]>().Serialize(ref bytes, num, value.virtualLives, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[108]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLiveCheerMessage[]>().Serialize(ref bytes, num, value.virtualLiveCheerMessages, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[109]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[110]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLiveCheerMessageDisplayLimit[]>().Serialize(ref bytes, num, value.virtualLiveCheerMessageDisplayLimits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[111]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGameCharacterUnit[]>().Serialize(ref bytes, num, value.gameCharacterUnits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[112]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterWording[]>().Serialize(ref bytes, num, value.wordings, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[113]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAvatarAccessory[]>().Serialize(ref bytes, num, value.avatarAccessories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[114]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAvatarCostume[]>().Serialize(ref bytes, num, value.avatarCostumes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[115]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAvatarMotion[]>().Serialize(ref bytes, num, value.avatarMotions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[116]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAvatarSkinColor[]>().Serialize(ref bytes, num, value.avatarSkinColors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[117]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAvatarCoordinate[]>().Serialize(ref bytes, num, value.avatarCoordinates, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[118]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualShop[]>().Serialize(ref bytes, num, value.virtualShops, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[119]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualItem[]>().Serialize(ref bytes, num, value.virtualItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[120]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterNGWord[]>().Serialize(ref bytes, num, value.ngWords, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[121]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCharacter3D[]>().Serialize(ref bytes, num, value.character3ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[122]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[123]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[124]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[125]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBiilingProduct[]>().Serialize(ref bytes, num, value.billingProducts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[126]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[127]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[128]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[129]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[130]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[131]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[132]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[133]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[134]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[135]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterFacility[]>().Serialize(ref bytes, num, value.facilities, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[136]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[137]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEpisodeCharacter[]>().Serialize(ref bytes, num, value.episodeCharacters, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[138]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEpisodeBackgroundMusic[]>().Serialize(ref bytes, num, value.episodeBackgroundMusics, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[139]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEpisodeMusicVideoCostume[]>().Serialize(ref bytes, num, value.episodeMusicVideoCostumes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[140]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEvent[]>().Serialize(ref bytes, num, value.events, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[141]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[142]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[143]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[144]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[145]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[146]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[147]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventDeckBonus[]>().Serialize(ref bytes, num, value.eventDeckBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[148]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventShuffleUnitBonus[]>().Serialize(ref bytes, num, value.eventShuffleUnitBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[149]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventRarityBonusRate[]>().Serialize(ref bytes, num, value.eventRarityBonusRates, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[150]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventItem[]>().Serialize(ref bytes, num, value.eventItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[151]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventStory[]>().Serialize(ref bytes, num, value.eventStories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[152]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventExchangeSummary[]>().Serialize(ref bytes, num, value.eventExchangeSummaries, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[153]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPreliminaryTournament[]>().Serialize(ref bytes, num, value.preliminaryTournaments, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[154]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventStoryUnit[]>().Serialize(ref bytes, num, value.eventStoryUnits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[155]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventCard[]>().Serialize(ref bytes, num, value.eventCards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[156]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventMusic[]>().Serialize(ref bytes, num, value.eventMusics, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[157]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventBreakTime[]>().Serialize(ref bytes, num, value.eventBreakTimes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[158]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[159]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[160]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[161]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAppeal[]>().Serialize(ref bytes, num, value.appeals, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[162]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGameCharacterUnit3DMotion[]>().Serialize(ref bytes, num, value.gameCharacterUnit3dMotions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[163]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterStreamingLiveBGM[]>().Serialize(ref bytes, num, value.streamingLiveBgms, formatterResolver);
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
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[173]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[174]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[175]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[176]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[177]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[178]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[179]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[180]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterStreamingLiveTicket[]>().Serialize(ref bytes, num, value.streamingLiveTickets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[181]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBondsHonorWord[]>().Serialize(ref bytes, num, value.bondsHonorWords, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[182]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterHonorBackground[]>().Serialize(ref bytes, num, value.honorBackgrounds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[183]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterHonorWord[]>().Serialize(ref bytes, num, value.honorWords, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[184]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[185]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[186]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[187]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[188]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[189]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[190]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBondsHonor[]>().Serialize(ref bytes, num, value.bondsHonors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[191]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSpecialSeason[]>().Serialize(ref bytes, num, value.specialSeasons, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[192]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSpecialSeasonArea[]>().Serialize(ref bytes, num, value.specialSeasonAreas, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[193]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBond[]>().Serialize(ref bytes, num, value.bonds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[194]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBondsReward[]>().Serialize(ref bytes, num, value.bondsRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[195]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBondLive2d[]>().Serialize(ref bytes, num, value.bondLive2ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[196]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBondRankUpLive2d[]>().Serialize(ref bytes, num, value.bondRankUpLive2ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[197]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualBoothShop[]>().Serialize(ref bytes, num, value.virtualBoothShops, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[198]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterClientConfig[]>().Serialize(ref bytes, num, value.clientConfigs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[199]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[200]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchPenalty[]>().Serialize(ref bytes, num, value.rankMatchPenalty, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[201]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchPlacement[]>().Serialize(ref bytes, num, value.rankMatchPlacement, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[202]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchBonusPointCondition[]>().Serialize(ref bytes, num, value.rankMatchBonusPointCondition, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[203]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchTier[]>().Serialize(ref bytes, num, value.rankMatchTier, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[204]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchGrade[]>().Serialize(ref bytes, num, value.rankMatchGrade, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[205]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchClass[]>().Serialize(ref bytes, num, value.rankMatchClass, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[206]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchSeason[]>().Serialize(ref bytes, num, value.rankMatchSeason, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[207]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchTierBonusPoint[]>().Serialize(ref bytes, num, value.rankMatchTierBonusPoints, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[208]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLivePamphlet[]>().Serialize(ref bytes, num, value.virtualLivePamphlets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[209]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicAssetVariant[]>().Serialize(ref bytes, num, value.musicAssetVariants, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[210]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMusicCategory[]>().Serialize(ref bytes, num, value.musicCategories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[211]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicOriginal[]>().Serialize(ref bytes, num, value.musicOriginals, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[212]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterLimitedTitleScreen[]>().Serialize(ref bytes, num, value.limitedTitleScreens, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[213]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[214]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[215]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[216]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[217]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPaidVirtualLive[]>().Serialize(ref bytes, num, value.paidVirtualLives, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[218]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterStreamingLiveArchive[]>().Serialize(ref bytes, num, value.streamingLiveArchives, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[219]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[220]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterStreamingLiveCategory[]>().Serialize(ref bytes, num, value.streamingLiveCategory, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[221]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[222]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterLimitedTimeMusic[]>().Serialize(ref bytes, num, value.limitedTimeMusics, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[223]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloom[]>().Serialize(ref bytes, num, value.worldBlooms, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[224]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualItemRelation[]>().Serialize(ref bytes, num, value.virtualItemRelations, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[225]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLiveCheerMessageRelation[]>().Serialize(ref bytes, num, value.virtualLiveCheerMessageRelations, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[226]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAnother3dmvCutIn[]>().Serialize(ref bytes, num, value.another3dmvCutIns, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[227]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloomSupportDeckBonus[]>().Serialize(ref bytes, num, value.worldBloomSupportDeckBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[228]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[229]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardExtra[]>().Serialize(ref bytes, num, value.cardExtras, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[230]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSubGameCharacter[]>().Serialize(ref bytes, num, value.subGameCharacters, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[231]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMusicSoundTrack[]>().Serialize(ref bytes, num, value.musicSoundTracks, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[232]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMusicSoundTrackCategory[]>().Serialize(ref bytes, num, value.musicSoundTrackCategories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[233]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCharacterArchiveVoice[]>().Serialize(ref bytes, num, value.characterArchiveVoices, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[234]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCharacterArchiveVoiceTag[]>().Serialize(ref bytes, num, value.characterArchiveVoiceTags, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[235]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterLiveClearVoice[]>().Serialize(ref bytes, num, value.liveClearVoices, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[236]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[237]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMaterialAutoExchangeMusicVocals[]>().Serialize(ref bytes, num, value.materialAutoExchangeMusicVocals, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[238]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAreaSpiritWorldTree[]>().Serialize(ref bytes, num, value.areaSpiritWorldTrees, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[239]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterAreaDecoration[]>().Serialize(ref bytes, num, value.areaDecorations, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[240]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[241]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterSerialCodeCampaign[]>().Serialize(ref bytes, num, value.serialCodeCampaigns, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[242]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterSerialCodeItem[]>().Serialize(ref bytes, num, value.serialCodeItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[243]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[244]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[245]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[246]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterSubGameCharacterPenlightColor[]>().Serialize(ref bytes, num, value.subGameCharacterPenlightColors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[247]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[248]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloomSupportDeckUnitEventLimitedBonus[]>().Serialize(ref bytes, num, value.worldBloomSupportDeckUnitEventLimitedBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[249]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[250]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[251]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[252]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[253]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[254]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[255]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[256]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterPlayerFrame[]>().Serialize(ref bytes, num, value.playerFrames, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[257]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterPlayerFrameGroup[]>().Serialize(ref bytes, num, value.playerFrameGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[258]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterPlayerFramePart[]>().Serialize(ref bytes, num, value.playerFrameParts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[259]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloomCostume2d[]>().Serialize(ref bytes, num, value.worldBloomCostume2ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[260]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterOneTimeBehavior[]>().Serialize(ref bytes, num, value.oneTimeBehaviors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[261]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventHonorBonus[]>().Serialize(ref bytes, num, value.eventHonorBonuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[262]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventSkillScoreUpLimit[]>().Serialize(ref bytes, num, value.eventSkillScoreUpLimits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[263]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventCardBonusLimit[]>().Serialize(ref bytes, num, value.eventCardBonusLimits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[264]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[265]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventTotalPowerLimit[]>().Serialize(ref bytes, num, value.eventTotalPowerLimits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[266]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MasterVirtualLiveGroup>>().Serialize(ref bytes, num, value.virtualLiveGroups, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[267]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MasterVirtualLiveTransitionItem>>().Serialize(ref bytes, num, value.virtualLiveTransitionItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[268]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MasterCollaborationMode>>().Serialize(ref bytes, num, value.collaborationModes, formatterResolver);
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
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterPenlightUnit[]>().Serialize(ref bytes, num, value.penlightUnits, formatterResolver);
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
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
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
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[396]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[397]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[398]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[399]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[400]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[401]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[402]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[403]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[404]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[405]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
		}

		public global::Sekai.SuiteMaster Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.SuiteMaster suiteMaster;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				suiteMaster = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.MasterGameCharacter[] gameCharacters;
				global::Sekai.MasterOutsideCharacter[] outsideCharacters;
				global::Sekai.MasterUnitProfile[] unitProfiles;
				global::Sekai.MasterActionSet[] actionSets;
				global::Sekai.MasterArea[] areas;
				global::Sekai.MasterCharacter2D[] character2ds;
				global::Sekai.MasterCard[] cards;
				global::Sekai.MasterSkill[] skills;
				global::Sekai.MasterCardEpisode[] cardEpisodes;
				global::Sekai.MasterCardRarity[] cardRarities;
				global::Sekai.ApiData.MasterCardSupply[] cardSupplies;
				global::Sekai.ApiData.MasterCardSupplyGroup[] cardSupplyGroups;
				global::Sekai.MasterMusic[] musics;
				global::Sekai.MasterMusicArtist[] musicArtists;
				global::Sekai.MasterMusicTag[] musicTags;
				global::Sekai.MasterMusicCollaboration[] musicCollaborations;
				global::Sekai.MasterMusicDifficulty[] musicDifficulties;
				global::Sekai.MasterMusicVocal[] musicVocals;
				global::Sekai.MasterMusicAchievement[] musicAchievements;
				global::Sekai.MasterMusicDanceMembers[] musicDanceMembers;
				global::Sekai.MasterMusicVideoCharacter[] musicVideoCharacters;
				global::Sekai.MasterReleaseCondition[] releaseConditions;
				global::Sekai.MasterPlayLevelScore[] playLevelScores;
				global::Sekai.MasterShop[] shops;
				global::Sekai.MasterCostume3DShopItem[] costume3dShopItems;
				global::Sekai.MasterAreaItem[] areaItems;
				global::Sekai.MasterAreaItemLevel[] areaItemLevels;
				global::Sekai.MasterMaterial[] materials;
				global::Sekai.MasterIngamePlayLevels[] ingamePlayLevels;
				global::Sekai.MasterIngameCutins[] ingameCutins;
				global::Sekai.MasterIngameCutinCharacters[] ingameCutinCharacters;
				global::Sekai.MasterPracticeTicket[] practiceTickets;
				global::Sekai.MasterSkillPracticeTicket[] skillPracticeTickets;
				global::Sekai.MasterLevel[] levels;
				global::Sekai.MasterUnitStoryEpisodeGroup[] unitStoryEpisodeGroups;
				global::Sekai.MasterUnitStory[] unitStories;
				global::Sekai.MasterSpecialStory[] specialStories;
				global::Sekai.MasterConfig[] configs;
				global::Sekai.MasterCostume3D[] costume3ds;
				global::Sekai.MasterCostume3DModel[] costume3dModels;
				global::Sekai.ApiData.MasterCostume3dModelNotAvailablePattern[] costume3dModelNotAvailablePatterns;
				global::Sekai.ApiData.MasterCostume3dModelDefaultHair[] costume3dModelDefaultHairs;
				global::Sekai.MasterCardCostume3D[] cardCostume3ds;
				global::Sekai.ApiData.MasterCostume2d[] costume2ds;
				global::Sekai.MasterTopic[] topics;
				global::Sekai.MasterRuleSlide[] ruleSlides;
				global::Sekai.MasterLiveStage[] liveStages;
				global::Sekai.MasterMasterLesson[] masterLessons;
				global::Sekai.MasterMasterLessonReward[] masterLessonRewards;
				global::Sekai.MasterCardSkillCost[] cardSkillCosts;
				global::Sekai.MasterCardExchangeResource[] cardExchangeResources;
				global::System.Collections.Generic.List<global::Sekai.MasterMaterialExchangeSummary> materialExchangeSummaries;
				global::Sekai.ApiData.MasterHomeExchangeButton[] homeExchangeButtons;
				global::Sekai.MasterJewelBehavior[] jewelBehaviors;
				global::Sekai.ApiData.MasterGoogleAchievement[] googleAchievements;
				global::Sekai.MasterStamp[] stamps;
				global::Sekai.MasterCharacterRank[] characterRanks;
				global::Sekai.MasterSystemLive2D[] systemLive2ds;
				global::Sekai.MasterPenlight[] penlights;
				global::Sekai.MasterPenlightColor[] penlightColors;
				global::Sekai.MasterResourceBox[] resourceBoxes;
				global::Sekai.MasterAreaPlaylist[] areaPlaylists;
				global::Sekai.MasterTip[] tips;
				global::Sekai.MasterPlayerRankReward[] playerRankRewards;
				global::Sekai.MasterCharacterProfile[] characterProfiles;
				global::Sekai.MasterHonor[] honors;
				global::Sekai.MasterHonorGroup[] honorGroups;
				global::Sekai.MasterChallengeLive[] challengeLives;
				global::Sekai.MasterChallengeLiveDeck[] challengeLiveDecks;
				global::Sekai.MasterChallengeLiveStage[] challengeLiveStages;
				global::Sekai.MasterChallengeLiveStageEx[] challengeLiveStageExs;
				global::Sekai.MasterChallengeLiveHighScoreReward[] challengeLiveHighScoreRewards;
				global::Sekai.MasterChallengeLiveCharacter[] challengeLiveCharacters;
				global::Sekai.MasterChallengeLivePlayDayRewardPeriod[] challengeLivePlayDayRewardPeriods;
				global::Sekai.MasterVirtualLive[] virtualLives;
				global::Sekai.MasterVirtualLiveCheerMessage[] virtualLiveCheerMessages;
				global::Sekai.MasterVirtualLiveCheerMessageDisplayLimit[] virtualLiveCheerMessageDisplayLimits;
				global::Sekai.MasterGameCharacterUnit[] gameCharacterUnits;
				global::Sekai.MasterWording[] wordings;
				global::Sekai.MasterAvatarAccessory[] avatarAccessories;
				global::Sekai.MasterAvatarCostume[] avatarCostumes;
				global::Sekai.MasterAvatarMotion[] avatarMotions;
				global::Sekai.MasterAvatarSkinColor[] avatarSkinColors;
				global::Sekai.MasterAvatarCoordinate[] avatarCoordinates;
				global::Sekai.MasterVirtualShop[] virtualShops;
				global::Sekai.MasterVirtualItem[] virtualItems;
				global::Sekai.MasterNGWord[] ngWords;
				global::Sekai.MasterCharacter3D[] character3ds;
				global::Sekai.MasterBiilingProduct[] billingProducts;
				global::Sekai.MasterFacility[] facilities;
				global::Sekai.MasterEpisodeCharacter[] episodeCharacters;
				global::Sekai.MasterEpisodeBackgroundMusic[] episodeBackgroundMusics;
				global::Sekai.MasterEpisodeMusicVideoCostume[] episodeMusicVideoCostumes;
				global::Sekai.MasterEvent[] events;
				global::Sekai.MasterEventDeckBonus[] eventDeckBonuses;
				global::Sekai.ApiData.MasterEventShuffleUnitBonus[] eventShuffleUnitBonuses;
				global::Sekai.MasterEventRarityBonusRate[] eventRarityBonusRates;
				global::Sekai.MasterEventItem[] eventItems;
				global::Sekai.MasterEventStory[] eventStories;
				global::Sekai.MasterEventExchangeSummary[] eventExchangeSummaries;
				global::Sekai.MasterPreliminaryTournament[] preliminaryTournaments;
				global::Sekai.MasterEventStoryUnit[] eventStoryUnits;
				global::Sekai.MasterEventCard[] eventCards;
				global::Sekai.MasterEventMusic[] eventMusics;
				global::Sekai.ApiData.MasterEventBreakTime[] eventBreakTimes;
				global::Sekai.MasterAppeal[] appeals;
				global::Sekai.MasterGameCharacterUnit3DMotion[] gameCharacterUnit3dMotions;
				global::Sekai.MasterStreamingLiveBGM[] streamingLiveBgms;
				global::Sekai.MasterStreamingLiveTicket[] streamingLiveTickets;
				global::Sekai.MasterBondsHonorWord[] bondsHonorWords;
				global::Sekai.ApiData.MasterHonorBackground[] honorBackgrounds;
				global::Sekai.ApiData.MasterHonorWord[] honorWords;
				global::Sekai.MasterBondsHonor[] bondsHonors;
				global::Sekai.MasterSpecialSeason[] specialSeasons;
				global::Sekai.MasterSpecialSeasonArea[] specialSeasonAreas;
				global::Sekai.MasterBond[] bonds;
				global::Sekai.MasterBondsReward[] bondsRewards;
				global::Sekai.MasterBondLive2d[] bondLive2ds;
				global::Sekai.MasterBondRankUpLive2d[] bondRankUpLive2ds;
				global::Sekai.MasterVirtualBoothShop[] virtualBoothShops;
				global::Sekai.MasterClientConfig[] clientConfigs;
				global::Sekai.MasterRankMatchPenalty[] rankMatchPenalty;
				global::Sekai.MasterRankMatchPlacement[] rankMatchPlacement;
				global::Sekai.MasterRankMatchBonusPointCondition[] rankMatchBonusPointCondition;
				global::Sekai.MasterRankMatchTier[] rankMatchTier;
				global::Sekai.MasterRankMatchGrade[] rankMatchGrade;
				global::Sekai.MasterRankMatchClass[] rankMatchClass;
				global::Sekai.MasterRankMatchSeason[] rankMatchSeason;
				global::Sekai.MasterRankMatchTierBonusPoint[] rankMatchTierBonusPoints;
				global::Sekai.MasterVirtualLivePamphlet[] virtualLivePamphlets;
				global::Sekai.MasterMusicAssetVariant[] musicAssetVariants;
				global::Sekai.ApiData.MasterMusicCategory[] musicCategories;
				global::Sekai.MasterMusicOriginal[] musicOriginals;
				global::Sekai.MasterLimitedTitleScreen[] limitedTitleScreens;
				global::Sekai.MasterPaidVirtualLive[] paidVirtualLives;
				global::Sekai.MasterStreamingLiveArchive[] streamingLiveArchives;
				global::Sekai.MasterStreamingLiveCategory[] streamingLiveCategory;
				global::Sekai.ApiData.MasterLimitedTimeMusic[] limitedTimeMusics;
				global::Sekai.ApiData.MasterWorldBloom[] worldBlooms;
				global::Sekai.MasterVirtualItemRelation[] virtualItemRelations;
				global::Sekai.MasterVirtualLiveCheerMessageRelation[] virtualLiveCheerMessageRelations;
				global::Sekai.MasterAnother3dmvCutIn[] another3dmvCutIns;
				global::Sekai.ApiData.MasterWorldBloomSupportDeckBonus[] worldBloomSupportDeckBonuses;
				global::Sekai.MasterCardExtra[] cardExtras;
				global::Sekai.MasterSubGameCharacter[] subGameCharacters;
				global::Sekai.ApiData.MasterMusicSoundTrack[] musicSoundTracks;
				global::Sekai.ApiData.MasterMusicSoundTrackCategory[] musicSoundTrackCategories;
				global::Sekai.ApiData.MasterCharacterArchiveVoice[] characterArchiveVoices;
				global::Sekai.ApiData.MasterCharacterArchiveVoiceTag[] characterArchiveVoiceTags;
				global::Sekai.ApiData.MasterLiveClearVoice[] liveClearVoices;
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
				global::Sekai.ApiData.MasterEventTotalPowerLimit[] eventTotalPowerLimits;
				global::System.Collections.Generic.List<global::Sekai.ApiData.MasterVirtualLiveGroup> virtualLiveGroups;
				global::System.Collections.Generic.List<global::Sekai.ApiData.MasterVirtualLiveTransitionItem> virtualLiveTransitionItems;
				global::System.Collections.Generic.List<global::Sekai.ApiData.MasterCollaborationMode> collaborationModes;
				global::Sekai.ApiData.MasterPenlightUnit[] penlightUnits;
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
					skills = null;
					cardEpisodes = null;
					cardRarities = null;
					cardSupplies = null;
					cardSupplyGroups = null;
					musics = null;
					musicArtists = null;
					musicTags = null;
					musicCollaborations = null;
					musicDifficulties = null;
					musicVocals = null;
					musicAchievements = null;
					musicDanceMembers = null;
					musicVideoCharacters = null;
					releaseConditions = null;
					playLevelScores = null;
					shops = null;
					costume3dShopItems = null;
					areaItems = null;
					areaItemLevels = null;
					materials = null;
					ingamePlayLevels = null;
					ingameCutins = null;
					ingameCutinCharacters = null;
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
					costume3dModelDefaultHairs = null;
					cardCostume3ds = null;
					costume2ds = null;
					topics = null;
					ruleSlides = null;
					liveStages = null;
					masterLessons = null;
					masterLessonRewards = null;
					cardSkillCosts = null;
					cardExchangeResources = null;
					materialExchangeSummaries = null;
					homeExchangeButtons = null;
					jewelBehaviors = null;
					googleAchievements = null;
					stamps = null;
					characterRanks = null;
					systemLive2ds = null;
					penlights = null;
					penlightColors = null;
					resourceBoxes = null;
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
					virtualLives = null;
					virtualLiveCheerMessages = null;
					virtualLiveCheerMessageDisplayLimits = null;
					gameCharacterUnits = null;
					wordings = null;
					avatarAccessories = null;
					avatarCostumes = null;
					avatarMotions = null;
					avatarSkinColors = null;
					avatarCoordinates = null;
					virtualShops = null;
					virtualItems = null;
					ngWords = null;
					character3ds = null;
					billingProducts = null;
					facilities = null;
					episodeCharacters = null;
					episodeBackgroundMusics = null;
					episodeMusicVideoCostumes = null;
					events = null;
					eventDeckBonuses = null;
					eventShuffleUnitBonuses = null;
					eventRarityBonusRates = null;
					eventItems = null;
					eventStories = null;
					eventExchangeSummaries = null;
					preliminaryTournaments = null;
					eventStoryUnits = null;
					eventCards = null;
					eventMusics = null;
					eventBreakTimes = null;
					appeals = null;
					gameCharacterUnit3dMotions = null;
					streamingLiveBgms = null;
					streamingLiveTickets = null;
					bondsHonorWords = null;
					honorBackgrounds = null;
					honorWords = null;
					bondsHonors = null;
					specialSeasons = null;
					specialSeasonAreas = null;
					bonds = null;
					bondsRewards = null;
					bondLive2ds = null;
					bondRankUpLive2ds = null;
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
					musicAssetVariants = null;
					musicCategories = null;
					musicOriginals = null;
					limitedTitleScreens = null;
					paidVirtualLives = null;
					streamingLiveArchives = null;
					streamingLiveCategory = null;
					limitedTimeMusics = null;
					worldBlooms = null;
					virtualItemRelations = null;
					virtualLiveCheerMessageRelations = null;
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
							if ((uint)value <= 405u)
							{
								switch (value)
								{
								case 405:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 404:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 403:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 402:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 401:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 400:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 399:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 398:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 397:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 396:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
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
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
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
									penlightUnits = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterPenlightUnit[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
									collaborationModes = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MasterCollaborationMode>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 267:
									virtualLiveTransitionItems = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MasterVirtualLiveTransitionItem>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 266:
									virtualLiveGroups = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.MasterVirtualLiveGroup>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 265:
									eventTotalPowerLimits = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventTotalPowerLimit[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 264:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 263:
									eventCardBonusLimits = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventCardBonusLimit[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 262:
									eventSkillScoreUpLimits = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventSkillScoreUpLimit[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 261:
									eventHonorBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventHonorBonus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 260:
									oneTimeBehaviors = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterOneTimeBehavior[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 259:
									worldBloomCostume2ds = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloomCostume2d[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 258:
									playerFrameParts = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterPlayerFramePart[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 257:
									playerFrameGroups = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterPlayerFrameGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 256:
									playerFrames = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterPlayerFrame[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 255:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 254:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 253:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 252:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 251:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 250:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 249:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 248:
									worldBloomSupportDeckUnitEventLimitedBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloomSupportDeckUnitEventLimitedBonus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 247:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 246:
									subGameCharacterPenlightColors = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterSubGameCharacterPenlightColor[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 245:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 244:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 243:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 242:
									serialCodeItems = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterSerialCodeItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 241:
									serialCodeCampaigns = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterSerialCodeCampaign[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 240:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 239:
									areaDecorations = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterAreaDecoration[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 238:
									areaSpiritWorldTrees = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAreaSpiritWorldTree[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 237:
									materialAutoExchangeMusicVocals = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMaterialAutoExchangeMusicVocals[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 236:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 235:
									liveClearVoices = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterLiveClearVoice[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 234:
									characterArchiveVoiceTags = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCharacterArchiveVoiceTag[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 233:
									characterArchiveVoices = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCharacterArchiveVoice[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 232:
									musicSoundTrackCategories = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMusicSoundTrackCategory[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 231:
									musicSoundTracks = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMusicSoundTrack[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 230:
									subGameCharacters = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSubGameCharacter[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 229:
									cardExtras = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardExtra[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 228:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 227:
									worldBloomSupportDeckBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloomSupportDeckBonus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 226:
									another3dmvCutIns = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAnother3dmvCutIn[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 225:
									virtualLiveCheerMessageRelations = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLiveCheerMessageRelation[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 224:
									virtualItemRelations = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualItemRelation[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 223:
									worldBlooms = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterWorldBloom[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 222:
									limitedTimeMusics = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterLimitedTimeMusic[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 221:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 220:
									streamingLiveCategory = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterStreamingLiveCategory[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 219:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 218:
									streamingLiveArchives = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterStreamingLiveArchive[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 217:
									paidVirtualLives = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPaidVirtualLive[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 216:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 215:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 214:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 213:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 212:
									limitedTitleScreens = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterLimitedTitleScreen[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 211:
									musicOriginals = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicOriginal[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 210:
									musicCategories = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterMusicCategory[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 209:
									musicAssetVariants = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicAssetVariant[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 208:
									virtualLivePamphlets = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLivePamphlet[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 207:
									rankMatchTierBonusPoints = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchTierBonusPoint[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 206:
									rankMatchSeason = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchSeason[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 205:
									rankMatchClass = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchClass[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 204:
									rankMatchGrade = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchGrade[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 203:
									rankMatchTier = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchTier[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 202:
									rankMatchBonusPointCondition = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchBonusPointCondition[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 201:
									rankMatchPlacement = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchPlacement[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 200:
									rankMatchPenalty = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchPenalty[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 199:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 198:
									clientConfigs = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterClientConfig[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 197:
									virtualBoothShops = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualBoothShop[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 196:
									bondRankUpLive2ds = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBondRankUpLive2d[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 195:
									bondLive2ds = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBondLive2d[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 194:
									bondsRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBondsReward[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 193:
									bonds = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBond[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 192:
									specialSeasonAreas = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSpecialSeasonArea[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 191:
									specialSeasons = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSpecialSeason[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 190:
									bondsHonors = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBondsHonor[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 189:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 188:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 187:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 186:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 185:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 184:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 183:
									honorWords = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterHonorWord[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 182:
									honorBackgrounds = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterHonorBackground[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 181:
									bondsHonorWords = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBondsHonorWord[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 180:
									streamingLiveTickets = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterStreamingLiveTicket[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 174:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 173:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 172:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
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
									streamingLiveBgms = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterStreamingLiveBGM[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 162:
									gameCharacterUnit3dMotions = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGameCharacterUnit3DMotion[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 161:
									appeals = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAppeal[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 160:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 159:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 158:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 157:
									eventBreakTimes = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventBreakTime[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 156:
									eventMusics = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventMusic[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 155:
									eventCards = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventCard[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 154:
									eventStoryUnits = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventStoryUnit[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 153:
									preliminaryTournaments = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPreliminaryTournament[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 152:
									eventExchangeSummaries = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventExchangeSummary[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 151:
									eventStories = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventStory[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 150:
									eventItems = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 149:
									eventRarityBonusRates = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventRarityBonusRate[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 148:
									eventShuffleUnitBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterEventShuffleUnitBonus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 147:
									eventDeckBonuses = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEventDeckBonus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 146:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 145:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 144:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 143:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 142:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 141:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 140:
									events = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEvent[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 139:
									episodeMusicVideoCostumes = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEpisodeMusicVideoCostume[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 138:
									episodeBackgroundMusics = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEpisodeBackgroundMusic[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 137:
									episodeCharacters = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterEpisodeCharacter[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 136:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 135:
									facilities = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterFacility[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 134:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 133:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 132:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 131:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 130:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 129:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 128:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 127:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 126:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 125:
									billingProducts = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterBiilingProduct[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
									character3ds = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCharacter3D[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 120:
									ngWords = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterNGWord[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 119:
									virtualItems = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 118:
									virtualShops = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualShop[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 117:
									avatarCoordinates = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAvatarCoordinate[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 116:
									avatarSkinColors = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAvatarSkinColor[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 115:
									avatarMotions = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAvatarMotion[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 114:
									avatarCostumes = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAvatarCostume[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 113:
									avatarAccessories = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAvatarAccessory[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 112:
									wordings = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterWording[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 111:
									gameCharacterUnits = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGameCharacterUnit[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 110:
									virtualLiveCheerMessageDisplayLimits = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLiveCheerMessageDisplayLimit[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 109:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 108:
									virtualLiveCheerMessages = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLiveCheerMessage[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 107:
									virtualLives = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLive[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 106:
									challengeLivePlayDayRewardPeriods = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterChallengeLivePlayDayRewardPeriod[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 105:
									challengeLiveCharacters = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterChallengeLiveCharacter[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 104:
									challengeLiveHighScoreRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterChallengeLiveHighScoreReward[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 103:
									challengeLiveStageExs = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterChallengeLiveStageEx[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 102:
									challengeLiveStages = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterChallengeLiveStage[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 101:
									challengeLiveDecks = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterChallengeLiveDeck[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 100:
									challengeLives = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterChallengeLive[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 99:
									honorGroups = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterHonorGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 98:
									honors = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterHonor[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 97:
									characterProfiles = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCharacterProfile[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 96:
									playerRankRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPlayerRankReward[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 95:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 94:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 93:
									tips = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterTip[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 92:
									areaPlaylists = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAreaPlaylist[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 91:
									resourceBoxes = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterResourceBox[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 90:
									penlightColors = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPenlightColor[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 89:
									penlights = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPenlight[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 88:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 87:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 86:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 85:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 84:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 83:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 82:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 81:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 80:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 79:
									systemLive2ds = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSystemLive2D[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 78:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 77:
									characterRanks = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCharacterRank[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 76:
									stamps = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterStamp[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 75:
									googleAchievements = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterGoogleAchievement[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 74:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 73:
									jewelBehaviors = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterJewelBehavior[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 72:
									homeExchangeButtons = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterHomeExchangeButton[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 71:
									materialExchangeSummaries = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.MasterMaterialExchangeSummary>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 70:
									cardExchangeResources = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardExchangeResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 69:
									cardSkillCosts = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardSkillCost[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 68:
									masterLessonRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMasterLessonReward[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 67:
									masterLessons = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMasterLesson[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 66:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 65:
									liveStages = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterLiveStage[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 64:
									ruleSlides = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRuleSlide[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 63:
									topics = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterTopic[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 62:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 61:
									costume2ds = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCostume2d[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 60:
									cardCostume3ds = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardCostume3D[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 59:
									costume3dModelDefaultHairs = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCostume3dModelDefaultHair[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 58:
									costume3dModelNotAvailablePatterns = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCostume3dModelNotAvailablePattern[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 57:
									costume3dModels = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCostume3DModel[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 56:
									costume3ds = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCostume3D[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 55:
									configs = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterConfig[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 54:
									specialStories = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSpecialStory[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 53:
									unitStories = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterUnitStory[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 52:
									unitStoryEpisodeGroups = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterUnitStoryEpisodeGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 51:
									levels = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterLevel[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 50:
									skillPracticeTickets = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSkillPracticeTicket[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 49:
									practiceTickets = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPracticeTicket[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 48:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 47:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 46:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 45:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 44:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 43:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 42:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 41:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 40:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 39:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 38:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 37:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 36:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 35:
									ingameCutinCharacters = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterIngameCutinCharacters[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 34:
									ingameCutins = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterIngameCutins[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 33:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 32:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 31:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 30:
									ingamePlayLevels = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterIngamePlayLevels[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 29:
									materials = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMaterial[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 28:
									areaItemLevels = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAreaItemLevel[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 27:
									areaItems = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterAreaItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 26:
									costume3dShopItems = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCostume3DShopItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 25:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 24:
									shops = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterShop[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 23:
									playLevelScores = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterPlayLevelScore[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 22:
									releaseConditions = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterReleaseCondition[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 21:
									musicVideoCharacters = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicVideoCharacter[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 20:
									musicDanceMembers = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicDanceMembers[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 19:
									musicAchievements = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicAchievement[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 18:
									musicVocals = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicVocal[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 17:
									musicDifficulties = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicDifficulty[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 16:
									musicCollaborations = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicCollaboration[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 15:
									musicTags = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicTag[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 14:
									musicArtists = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusicArtist[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 13:
									musics = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterMusic[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 12:
									cardSupplyGroups = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCardSupplyGroup[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 11:
									cardSupplies = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCardSupply[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 10:
									cardRarities = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardRarity[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 9:
									cardEpisodes = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCardEpisode[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 8:
									skills = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterSkill[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 7:
									cards = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCard[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 6:
									character2ds = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterCharacter2D[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 5:
									areas = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterArea[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 4:
									actionSets = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterActionSet[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 3:
									unitProfiles = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterUnitProfile[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 2:
									outsideCharacters = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterOutsideCharacter[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 1:
									gameCharacters = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterGameCharacter[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								default:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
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
					skills = null;
					cardEpisodes = null;
					cardRarities = null;
					cardSupplies = null;
					cardSupplyGroups = null;
					musics = null;
					musicArtists = null;
					musicTags = null;
					musicCollaborations = null;
					musicDifficulties = null;
					musicVocals = null;
					musicAchievements = null;
					musicDanceMembers = null;
					musicVideoCharacters = null;
					releaseConditions = null;
					playLevelScores = null;
					shops = null;
					costume3dShopItems = null;
					areaItems = null;
					areaItemLevels = null;
					materials = null;
					ingamePlayLevels = null;
					ingameCutins = null;
					ingameCutinCharacters = null;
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
					costume3dModelDefaultHairs = null;
					cardCostume3ds = null;
					costume2ds = null;
					topics = null;
					ruleSlides = null;
					liveStages = null;
					masterLessons = null;
					masterLessonRewards = null;
					cardSkillCosts = null;
					cardExchangeResources = null;
					materialExchangeSummaries = null;
					homeExchangeButtons = null;
					jewelBehaviors = null;
					googleAchievements = null;
					stamps = null;
					characterRanks = null;
					systemLive2ds = null;
					penlights = null;
					penlightColors = null;
					resourceBoxes = null;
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
					virtualLives = null;
					virtualLiveCheerMessages = null;
					virtualLiveCheerMessageDisplayLimits = null;
					gameCharacterUnits = null;
					wordings = null;
					avatarAccessories = null;
					avatarCostumes = null;
					avatarMotions = null;
					avatarSkinColors = null;
					avatarCoordinates = null;
					virtualShops = null;
					virtualItems = null;
					ngWords = null;
					character3ds = null;
					billingProducts = null;
					facilities = null;
					episodeCharacters = null;
					episodeBackgroundMusics = null;
					episodeMusicVideoCostumes = null;
					events = null;
					eventDeckBonuses = null;
					eventShuffleUnitBonuses = null;
					eventRarityBonusRates = null;
					eventItems = null;
					eventStories = null;
					eventExchangeSummaries = null;
					preliminaryTournaments = null;
					eventStoryUnits = null;
					eventCards = null;
					eventMusics = null;
					eventBreakTimes = null;
					appeals = null;
					gameCharacterUnit3dMotions = null;
					streamingLiveBgms = null;
					streamingLiveTickets = null;
					bondsHonorWords = null;
					honorBackgrounds = null;
					honorWords = null;
					bondsHonors = null;
					specialSeasons = null;
					specialSeasonAreas = null;
					bonds = null;
					bondsRewards = null;
					bondLive2ds = null;
					bondRankUpLive2ds = null;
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
					musicAssetVariants = null;
					musicCategories = null;
					musicOriginals = null;
					limitedTitleScreens = null;
					paidVirtualLives = null;
					streamingLiveArchives = null;
					streamingLiveCategory = null;
					limitedTimeMusics = null;
					worldBlooms = null;
					virtualItemRelations = null;
					virtualLiveCheerMessageRelations = null;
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
				suiteMaster = new global::Sekai.SuiteMaster();
				suiteMaster.gameCharacters = gameCharacters;
				suiteMaster.outsideCharacters = outsideCharacters;
				suiteMaster.unitProfiles = unitProfiles;
				suiteMaster.actionSets = actionSets;
				suiteMaster.areas = areas;
				suiteMaster.character2ds = character2ds;
				suiteMaster.cards = cards;
				suiteMaster.skills = skills;
				suiteMaster.cardEpisodes = cardEpisodes;
				suiteMaster.cardRarities = cardRarities;
				suiteMaster.cardSupplies = cardSupplies;
				suiteMaster.cardSupplyGroups = cardSupplyGroups;
				suiteMaster.musics = musics;
				suiteMaster.musicArtists = musicArtists;
				suiteMaster.musicTags = musicTags;
				suiteMaster.musicCollaborations = musicCollaborations;
				suiteMaster.musicDifficulties = musicDifficulties;
				suiteMaster.musicVocals = musicVocals;
				suiteMaster.musicAchievements = musicAchievements;
				suiteMaster.musicDanceMembers = musicDanceMembers;
				suiteMaster.musicVideoCharacters = musicVideoCharacters;
				suiteMaster.releaseConditions = releaseConditions;
				suiteMaster.playLevelScores = playLevelScores;
				suiteMaster.shops = shops;
				suiteMaster.costume3dShopItems = costume3dShopItems;
				suiteMaster.areaItems = areaItems;
				suiteMaster.areaItemLevels = areaItemLevels;
				suiteMaster.materials = materials;
				suiteMaster.ingamePlayLevels = ingamePlayLevels;
				suiteMaster.ingameCutins = ingameCutins;
				suiteMaster.ingameCutinCharacters = ingameCutinCharacters;
				suiteMaster.practiceTickets = practiceTickets;
				suiteMaster.skillPracticeTickets = skillPracticeTickets;
				suiteMaster.levels = levels;
				suiteMaster.unitStoryEpisodeGroups = unitStoryEpisodeGroups;
				suiteMaster.unitStories = unitStories;
				suiteMaster.specialStories = specialStories;
				suiteMaster.configs = configs;
				suiteMaster.costume3ds = costume3ds;
				suiteMaster.costume3dModels = costume3dModels;
				suiteMaster.costume3dModelNotAvailablePatterns = costume3dModelNotAvailablePatterns;
				suiteMaster.costume3dModelDefaultHairs = costume3dModelDefaultHairs;
				suiteMaster.cardCostume3ds = cardCostume3ds;
				suiteMaster.costume2ds = costume2ds;
				suiteMaster.topics = topics;
				suiteMaster.ruleSlides = ruleSlides;
				suiteMaster.liveStages = liveStages;
				suiteMaster.masterLessons = masterLessons;
				suiteMaster.masterLessonRewards = masterLessonRewards;
				suiteMaster.cardSkillCosts = cardSkillCosts;
				suiteMaster.cardExchangeResources = cardExchangeResources;
				suiteMaster.materialExchangeSummaries = materialExchangeSummaries;
				suiteMaster.homeExchangeButtons = homeExchangeButtons;
				suiteMaster.jewelBehaviors = jewelBehaviors;
				suiteMaster.googleAchievements = googleAchievements;
				suiteMaster.stamps = stamps;
				suiteMaster.characterRanks = characterRanks;
				suiteMaster.systemLive2ds = systemLive2ds;
				suiteMaster.penlights = penlights;
				suiteMaster.penlightColors = penlightColors;
				suiteMaster.resourceBoxes = resourceBoxes;
				suiteMaster.areaPlaylists = areaPlaylists;
				suiteMaster.tips = tips;
				suiteMaster.playerRankRewards = playerRankRewards;
				suiteMaster.characterProfiles = characterProfiles;
				suiteMaster.honors = honors;
				suiteMaster.honorGroups = honorGroups;
				suiteMaster.challengeLives = challengeLives;
				suiteMaster.challengeLiveDecks = challengeLiveDecks;
				suiteMaster.challengeLiveStages = challengeLiveStages;
				suiteMaster.challengeLiveStageExs = challengeLiveStageExs;
				suiteMaster.challengeLiveHighScoreRewards = challengeLiveHighScoreRewards;
				suiteMaster.challengeLiveCharacters = challengeLiveCharacters;
				suiteMaster.challengeLivePlayDayRewardPeriods = challengeLivePlayDayRewardPeriods;
				suiteMaster.virtualLives = virtualLives;
				suiteMaster.virtualLiveCheerMessages = virtualLiveCheerMessages;
				suiteMaster.virtualLiveCheerMessageDisplayLimits = virtualLiveCheerMessageDisplayLimits;
				suiteMaster.gameCharacterUnits = gameCharacterUnits;
				suiteMaster.wordings = wordings;
				suiteMaster.avatarAccessories = avatarAccessories;
				suiteMaster.avatarCostumes = avatarCostumes;
				suiteMaster.avatarMotions = avatarMotions;
				suiteMaster.avatarSkinColors = avatarSkinColors;
				suiteMaster.avatarCoordinates = avatarCoordinates;
				suiteMaster.virtualShops = virtualShops;
				suiteMaster.virtualItems = virtualItems;
				suiteMaster.ngWords = ngWords;
				suiteMaster.character3ds = character3ds;
				suiteMaster.billingProducts = billingProducts;
				suiteMaster.facilities = facilities;
				suiteMaster.episodeCharacters = episodeCharacters;
				suiteMaster.episodeBackgroundMusics = episodeBackgroundMusics;
				suiteMaster.episodeMusicVideoCostumes = episodeMusicVideoCostumes;
				suiteMaster.events = events;
				suiteMaster.eventDeckBonuses = eventDeckBonuses;
				suiteMaster.eventShuffleUnitBonuses = eventShuffleUnitBonuses;
				suiteMaster.eventRarityBonusRates = eventRarityBonusRates;
				suiteMaster.eventItems = eventItems;
				suiteMaster.eventStories = eventStories;
				suiteMaster.eventExchangeSummaries = eventExchangeSummaries;
				suiteMaster.preliminaryTournaments = preliminaryTournaments;
				suiteMaster.eventStoryUnits = eventStoryUnits;
				suiteMaster.eventCards = eventCards;
				suiteMaster.eventMusics = eventMusics;
				suiteMaster.eventBreakTimes = eventBreakTimes;
				suiteMaster.appeals = appeals;
				suiteMaster.gameCharacterUnit3dMotions = gameCharacterUnit3dMotions;
				suiteMaster.streamingLiveBgms = streamingLiveBgms;
				suiteMaster.streamingLiveTickets = streamingLiveTickets;
				suiteMaster.bondsHonorWords = bondsHonorWords;
				suiteMaster.honorBackgrounds = honorBackgrounds;
				suiteMaster.honorWords = honorWords;
				suiteMaster.bondsHonors = bondsHonors;
				suiteMaster.specialSeasons = specialSeasons;
				suiteMaster.specialSeasonAreas = specialSeasonAreas;
				suiteMaster.bonds = bonds;
				suiteMaster.bondsRewards = bondsRewards;
				suiteMaster.bondLive2ds = bondLive2ds;
				suiteMaster.bondRankUpLive2ds = bondRankUpLive2ds;
				suiteMaster.virtualBoothShops = virtualBoothShops;
				suiteMaster.clientConfigs = clientConfigs;
				suiteMaster.rankMatchPenalty = rankMatchPenalty;
				suiteMaster.rankMatchPlacement = rankMatchPlacement;
				suiteMaster.rankMatchBonusPointCondition = rankMatchBonusPointCondition;
				suiteMaster.rankMatchTier = rankMatchTier;
				suiteMaster.rankMatchGrade = rankMatchGrade;
				suiteMaster.rankMatchClass = rankMatchClass;
				suiteMaster.rankMatchSeason = rankMatchSeason;
				suiteMaster.rankMatchTierBonusPoints = rankMatchTierBonusPoints;
				suiteMaster.virtualLivePamphlets = virtualLivePamphlets;
				suiteMaster.musicAssetVariants = musicAssetVariants;
				suiteMaster.musicCategories = musicCategories;
				suiteMaster.musicOriginals = musicOriginals;
				suiteMaster.limitedTitleScreens = limitedTitleScreens;
				suiteMaster.paidVirtualLives = paidVirtualLives;
				suiteMaster.streamingLiveArchives = streamingLiveArchives;
				suiteMaster.streamingLiveCategory = streamingLiveCategory;
				suiteMaster.limitedTimeMusics = limitedTimeMusics;
				suiteMaster.worldBlooms = worldBlooms;
				suiteMaster.virtualItemRelations = virtualItemRelations;
				suiteMaster.virtualLiveCheerMessageRelations = virtualLiveCheerMessageRelations;
				suiteMaster.another3dmvCutIns = another3dmvCutIns;
				suiteMaster.worldBloomSupportDeckBonuses = worldBloomSupportDeckBonuses;
				suiteMaster.cardExtras = cardExtras;
				suiteMaster.subGameCharacters = subGameCharacters;
				suiteMaster.musicSoundTracks = musicSoundTracks;
				suiteMaster.musicSoundTrackCategories = musicSoundTrackCategories;
				suiteMaster.characterArchiveVoices = characterArchiveVoices;
				suiteMaster.characterArchiveVoiceTags = characterArchiveVoiceTags;
				suiteMaster.liveClearVoices = liveClearVoices;
				suiteMaster.materialAutoExchangeMusicVocals = materialAutoExchangeMusicVocals;
				suiteMaster.areaSpiritWorldTrees = areaSpiritWorldTrees;
				suiteMaster.areaDecorations = areaDecorations;
				suiteMaster.serialCodeCampaigns = serialCodeCampaigns;
				suiteMaster.serialCodeItems = serialCodeItems;
				suiteMaster.subGameCharacterPenlightColors = subGameCharacterPenlightColors;
				suiteMaster.worldBloomSupportDeckUnitEventLimitedBonuses = worldBloomSupportDeckUnitEventLimitedBonuses;
				suiteMaster.playerFrames = playerFrames;
				suiteMaster.playerFrameGroups = playerFrameGroups;
				suiteMaster.playerFrameParts = playerFrameParts;
				suiteMaster.worldBloomCostume2ds = worldBloomCostume2ds;
				suiteMaster.oneTimeBehaviors = oneTimeBehaviors;
				suiteMaster.eventHonorBonuses = eventHonorBonuses;
				suiteMaster.eventSkillScoreUpLimits = eventSkillScoreUpLimits;
				suiteMaster.eventCardBonusLimits = eventCardBonusLimits;
				suiteMaster.eventTotalPowerLimits = eventTotalPowerLimits;
				suiteMaster.virtualLiveGroups = virtualLiveGroups;
				suiteMaster.virtualLiveTransitionItems = virtualLiveTransitionItems;
				suiteMaster.collaborationModes = collaborationModes;
				suiteMaster.penlightUnits = penlightUnits;
			}
			return suiteMaster;
		}
	}
}
