using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai
{
	public sealed class SuiteUserFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.SuiteUser>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public SuiteUserFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "userRegistration", 0 },
				{ "userGamedata", 1 },
				{ "userChargedCurrency", 2 },
				{ "userBoost", 3 },
				{ "refreshableTypes", 4 },
				{ "userTutorial", 5 },
				{ "userConfig", 6 },
				{ "userAreas", 7 },
				{ "userCards", 8 },
				{ "userBonds", 9 },
				{ "userDecks", 10 },
				{ "userMusics", 11 },
				{ "userMusicVocals", 12 },
				{ "userMusicResults", 13 },
				{ "userShops", 14 },
				{ "userPracticeTickets", 15 },
				{ "userSkillPracticeTickets", 16 },
				{ "userMaterials", 17 },
				{ "userVirtualItems", 18 },
				{ "userVirtualLiveTotalCheerPointRewards", 19 },
				{ "userGachas", 20 },
				{ "userGachaBonusPoints", 21 },
				{ "userUnitEpisodeStatuses", 22 },
				{ "userSpecialEpisodeStatuses", 23 },
				{ "userCharacterProfileEpisodeStatuses", 24 },
				{ "userUnits", 25 },
				{ "userPresents", 26 },
				{ "userCostume3dStatuses", 27 },
				{ "userCostume3dShopItems", 28 },
				{ "userCharacterCostume3ds", 29 },
				{ "unreadUserTopics", 30 },
				{ "userHomeBanners", 31 },
				{ "userMaterialExchanges", 32 },
				{ "userGachaCeilExchanges", 33 },
				{ "userGachaCeilItems", 34 },
				{ "userGachaCeilExchangeSubstituteCosts", 35 },
				{ "userBoostItems", 36 },
				{ "userStamps", 37 },
				{ "userStampFavoriteTabs", 38 },
				{ "userStampFavorites", 39 },
				{ "userCharacters", 40 },
				{ "userCharacterMissionV2s", 41 },
				{ "userCharacterMissionV2Statuses", 42 },
				{ "userMissionStatuses", 43 },
				{ "userNormalMissions", 44 },
				{ "userBeginnerMissions", 45 },
				{ "userBeginnerMissionV2s", 46 },
				{ "userLiveMissions", 47 },
				{ "userEventMissions", 48 },
				{ "userFixCostumes", 49 },
				{ "userHonors", 50 },
				{ "userHonorMissions", 51 },
				{ "userProfileHonors", 52 },
				{ "userProfile", 53 },
				{ "userChallengeLivePlayStatuses", 54 },
				{ "userChallengeLivePlayDay", 55 },
				{ "userChallengeLiveSoloDecks", 56 },
				{ "userChallengeLiveSoloResults", 57 },
				{ "userChallengeLiveSoloStages", 58 },
				{ "userChallengeLiveSoloHighScoreRewards", 59 },
				{ "userCharacterLiveUsageCounts", 60 },
				{ "userOneTimeBehaviors", 61 },
				{ "userInformations", 62 },
				{ "userVirtualShops", 63 },
				{ "userVirtualLiveScheduleStatuses", 64 },
				{ "userVirtualLiveBeginnerScheduleStatuses", 65 },
				{ "userArchiveVirtualLiveStatuses", 66 },
				{ "userVirtualLiveRewards", 67 },
				{ "userPanelMissionCampaigns", 68 },
				{ "userPanelMissions", 69 },
				{ "userPanelMissionSheets", 70 },
				{ "userPanelMissionAchievedElements", 71 },
				{ "userAvatar", 72 },
				{ "userAvatarAccessories", 73 },
				{ "userAvatarCostumes", 74 },
				{ "userAvatarSkinColors", 75 },
				{ "userAvatarCoordinates", 76 },
				{ "userAvatarMotions", 77 },
				{ "userAvatarMotionFavorites", 78 },
				{ "userPenlights", 79 },
				{ "userLoginBonuses", 80 },
				{ "userGachaTickets", 81 },
				{ "userReleaseConditions", 82 },
				{ "newReleaseConditions", 83 },
				{ "userPlatformInheritIos", 84 },
				{ "userPlatformInheritAndroid", 85 },
				{ "userInherit", 86 },
				{ "userEvents", 87 },
				{ "userEventItems", 88 },
				{ "userEventEpisodeStatuses", 89 },
				{ "userEventExchanges", 90 },
				{ "userEventBreakTime", 91 },
				{ "userMultiLivePenalty", 92 },
				{ "userBillingRefundPenalty", 93 },
				{ "userBillingRefunds", 94 },
				{ "userAutoLive", 95 },
				{ "now", 96 },
				{ "userArchiveEventEpisodeStatuses", 97 },
				{ "userFriends", 98 },
				{ "userCheerfulCarnivals", 99 },
				{ "userCheerfulCarnivalBehaviors", 100 },
				{ "userCheerfulCarnivalResultRewards", 101 },
				{ "userGachaWishes", 102 },
				{ "userBoostGranteds", 103 },
				{ "userBoostReceivables", 104 },
				{ "userBoostReceived", 105 },
				{ "userMusicAchievements", 106 },
				{ "userViewableAppeal", 107 },
				{ "userCustomProfiles", 108 },
				{ "userCustomProfileCards", 109 },
				{ "userCustomProfileResources", 110 },
				{ "userCustomProfileResourceUsages", 111 },
				{ "userVirtualLiveTickets", 112 },
				{ "userUsedVirtualLiveTickets", 113 },
				{ "userVirtualLivePamphlets", 114 },
				{ "userUnprocessedOrders", 115 },
				{ "userCustomProfileGachas", 116 },
				{ "userFriendInvitationCampaigns", 117 },
				{ "userFriendInvitationCampaignMissionRewardCounts", 118 },
				{ "userOmikujis", 119 },
				{ "userBondsHonors", 120 },
				{ "userBondsHonorWords", 121 },
				{ "userHonorBackgrounds", 122 },
				{ "userHonorWords", 123 },
				{ "userPreliminaryTournamentLiveResults", 124 },
				{ "userRankMatchSeasons", 125 },
				{ "userRankMatchResult", 126 },
				{ "userGiftGachaWishes", 127 },
				{ "userActionSets", 128 },
				{ "userCategorizedGachaWishes", 129 },
				{ "userGachaSelectCharacters", 130 },
				{ "userBlocks", 131 },
				{ "userAdRewards", 132 },
				{ "userMyLists", 133 },
				{ "userGachaFreeResources", 134 },
				{ "userOfflineEvents", 135 },
				{ "userColorfulPassV2", 136 },
				{ "userPaidVirtualLives", 137 },
				{ "userPaidVirtualLiveShopItems", 138 },
				{ "userPaidVirtualLiveStatuses", 139 },
				{ "userStoryFavorites", 140 },
				{ "userBookmarkedStories", 141 },
				{ "userEventArchiveCompleteReadRewards", 142 },
				{ "userSerialCodeItems", 143 },
				{ "userMysekaiTreasureBoxes", 144 },
				{ "userMysekaiMaterialPossession", 145 },
				{ "userMysekaiMaterials", 146 },
				{ "userMysekaiBlueprints", 147 },
				{ "userMysekaiItems", 148 },
				{ "userMysekaiTools", 149 },
				{ "userMysekaiFixtures", 150 },
				{ "userMysekaiColorfulPass", 151 },
				{ "userMysekaiCanvases", 152 },
				{ "userMysekaiHarvestMaps", 153 },
				{ "userMysekaiGamedata", 154 },
				{ "userMysekaiStamina", 155 },
				{ "userMysekaiSiteHousingLayouts", 156 },
				{ "userMysekaiGates", 157 },
				{ "userMysekaiGateSkin", 158 },
				{ "userMysekaiGateCharacters", 159 },
				{ "userMysekaiGateCommonInfo", 160 },
				{ "userMysekaiMusicRecords", 161 },
				{ "userMysekaiMusicPlayFixtureSettings", 162 },
				{ "userMysekaiConvertSlots", 163 },
				{ "userMysekaiConvertItemHistories", 164 },
				{ "userMysekaiPhenomenas", 165 },
				{ "userMysekaiPhotoDecorations", 166 },
				{ "userMysekaiPhotos", 167 },
				{ "userMysekaiSiteHousingPresetSlots", 168 },
				{ "userMysekaiNormalMissionSheet", 169 },
				{ "userMysekaiNormalMissions", 170 },
				{ "userMysekaiVisitSetting", 171 },
				{ "userMysekaiReleaseElements", 172 },
				{ "userMysekaiBlueprintShopItems", 173 },
				{ "userMysekaiShops", 174 },
				{ "userMysekaiBlueprintLendCraftCounts", 175 },
				{ "userBeginnerMissionBehavior", 176 },
				{ "userWorldBloomSupportDecks", 177 },
				{ "userWorldBlooms", 178 },
				{ "userLiveCharacterArchiveVoice", 179 },
				{ "userStoryMission", 180 },
				{ "userPlatforms", 181 },
				{ "userMysekaiFixtureGameCharacterPerformanceBonuses", 182 },
				{ "userMysekaiCharacterTalks", 183 },
				{ "userPlayerFrames", 184 },
				{ "userMysekaiHousingCompetitions", 185 },
				{ "userBirthdayParties", 186 },
				{ "userMysekaiSystemFixtureActions", 187 },
				{ "userVirtualLiveTransitionItems", 188 },
				{ "userCustomMusicScorePublisheds", 189 },
				{ "userCustomMusicScoreBookmarks", 190 },
				{ "userRateChoiceGachaWishes", 191 }
			};
			____stringByteKeys = new byte[192][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userRegistration"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userGamedata"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userChargedCurrency"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBoost"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("refreshableTypes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userTutorial"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userConfig"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userAreas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBonds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userDecks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMusics"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMusicVocals"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMusicResults"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userShops"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userPracticeTickets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userSkillPracticeTickets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMaterials"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userVirtualItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userVirtualLiveTotalCheerPointRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userGachas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userGachaBonusPoints"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userUnitEpisodeStatuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userSpecialEpisodeStatuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCharacterProfileEpisodeStatuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userUnits"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userPresents"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCostume3dStatuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCostume3dShopItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCharacterCostume3ds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("unreadUserTopics"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userHomeBanners"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMaterialExchanges"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userGachaCeilExchanges"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userGachaCeilItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userGachaCeilExchangeSubstituteCosts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBoostItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userStamps"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userStampFavoriteTabs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userStampFavorites"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCharacters"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCharacterMissionV2s"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCharacterMissionV2Statuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMissionStatuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userNormalMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBeginnerMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBeginnerMissionV2s"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userLiveMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userEventMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userFixCostumes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userHonors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userHonorMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userProfileHonors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userProfile"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userChallengeLivePlayStatuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userChallengeLivePlayDay"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userChallengeLiveSoloDecks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userChallengeLiveSoloResults"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userChallengeLiveSoloStages"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userChallengeLiveSoloHighScoreRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCharacterLiveUsageCounts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userOneTimeBehaviors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userInformations"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userVirtualShops"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userVirtualLiveScheduleStatuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userVirtualLiveBeginnerScheduleStatuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userArchiveVirtualLiveStatuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userVirtualLiveRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userPanelMissionCampaigns"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userPanelMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userPanelMissionSheets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userPanelMissionAchievedElements"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userAvatar"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userAvatarAccessories"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userAvatarCostumes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userAvatarSkinColors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userAvatarCoordinates"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userAvatarMotions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userAvatarMotionFavorites"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userPenlights"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userLoginBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userGachaTickets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userReleaseConditions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("newReleaseConditions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userPlatformInheritIos"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userPlatformInheritAndroid"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userInherit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userEvents"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userEventItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userEventEpisodeStatuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userEventExchanges"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userEventBreakTime"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMultiLivePenalty"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBillingRefundPenalty"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBillingRefunds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userAutoLive"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("now"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userArchiveEventEpisodeStatuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userFriends"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCheerfulCarnivals"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCheerfulCarnivalBehaviors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCheerfulCarnivalResultRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userGachaWishes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBoostGranteds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBoostReceivables"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBoostReceived"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMusicAchievements"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userViewableAppeal"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCustomProfiles"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCustomProfileCards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCustomProfileResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCustomProfileResourceUsages"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userVirtualLiveTickets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userUsedVirtualLiveTickets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userVirtualLivePamphlets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userUnprocessedOrders"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCustomProfileGachas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userFriendInvitationCampaigns"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userFriendInvitationCampaignMissionRewardCounts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userOmikujis"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBondsHonors"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBondsHonorWords"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userHonorBackgrounds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userHonorWords"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userPreliminaryTournamentLiveResults"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userRankMatchSeasons"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userRankMatchResult"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userGiftGachaWishes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userActionSets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCategorizedGachaWishes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userGachaSelectCharacters"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBlocks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userAdRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMyLists"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userGachaFreeResources"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userOfflineEvents"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userColorfulPassV2"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userPaidVirtualLives"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userPaidVirtualLiveShopItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userPaidVirtualLiveStatuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userStoryFavorites"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBookmarkedStories"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userEventArchiveCompleteReadRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userSerialCodeItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiTreasureBoxes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiMaterialPossession"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiMaterials"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiBlueprints"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiTools"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiFixtures"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiColorfulPass"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiCanvases"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiHarvestMaps"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiGamedata"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiStamina"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiSiteHousingLayouts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiGates"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiGateSkin"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiGateCharacters"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiGateCommonInfo"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiMusicRecords"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiMusicPlayFixtureSettings"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiConvertSlots"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiConvertItemHistories"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiPhenomenas"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiPhotoDecorations"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiPhotos"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiSiteHousingPresetSlots"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiNormalMissionSheet"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiNormalMissions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiVisitSetting"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiReleaseElements"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiBlueprintShopItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiShops"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiBlueprintLendCraftCounts"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBeginnerMissionBehavior"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userWorldBloomSupportDecks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userWorldBlooms"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userLiveCharacterArchiveVoice"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userStoryMission"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userPlatforms"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiFixtureGameCharacterPerformanceBonuses"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiCharacterTalks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userPlayerFrames"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiHousingCompetitions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userBirthdayParties"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userMysekaiSystemFixtureActions"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userVirtualLiveTransitionItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCustomMusicScorePublisheds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCustomMusicScoreBookmarks"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userRateChoiceGachaWishes")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.SuiteUser value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteMapHeader(ref bytes, offset, 192) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserRegistration>().Serialize(ref bytes, num, value.userRegistration, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserGamedata>().Serialize(ref bytes, num, value.userGamedata, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ChargedCurrency>().Serialize(ref bytes, num, value.userChargedCurrency, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<string[]>().Serialize(ref bytes, num, value.refreshableTypes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserConfig>().Serialize(ref bytes, num, value.userConfig, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserArea[]>().Serialize(ref bytes, num, value.userAreas, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserCard[]>().Serialize(ref bytes, num, value.userCards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserBonds[]>().Serialize(ref bytes, num, value.userBonds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserDeck[]>().Serialize(ref bytes, num, value.userDecks, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserMusic[]>().Serialize(ref bytes, num, value.userMusics, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserMusicVocal>>().Serialize(ref bytes, num, value.userMusicVocals, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserMusicResult[]>().Serialize(ref bytes, num, value.userMusicResults, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[14]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserShop[]>().Serialize(ref bytes, num, value.userShops, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[15]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserPracticeTicket[]>().Serialize(ref bytes, num, value.userPracticeTickets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[16]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserSkillPracticeTicket[]>().Serialize(ref bytes, num, value.userSkillPracticeTickets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[17]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserMaterial[]>().Serialize(ref bytes, num, value.userMaterials, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[18]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserVirtualItem[]>().Serialize(ref bytes, num, value.userVirtualItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[19]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserVirtualLiveTotalCheerPointReward[]>().Serialize(ref bytes, num, value.userVirtualLiveTotalCheerPointRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[20]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[21]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[22]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserEpisodeStatus[]>().Serialize(ref bytes, num, value.userUnitEpisodeStatuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[23]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserEpisodeStatus[]>().Serialize(ref bytes, num, value.userSpecialEpisodeStatuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[24]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserEpisodeStatus[]>().Serialize(ref bytes, num, value.userCharacterProfileEpisodeStatuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[25]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserUnit[]>().Serialize(ref bytes, num, value.userUnits, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[26]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[27]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserCostume3DStatus[]>().Serialize(ref bytes, num, value.userCostume3dStatuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[28]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[29]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserCharacterCostume3D[]>().Serialize(ref bytes, num, value.userCharacterCostume3ds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[30]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserTopic[]>().Serialize(ref bytes, num, value.unreadUserTopics, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[31]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserHomeBanner[]>().Serialize(ref bytes, num, value.userHomeBanners, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[32]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserMaterialExchange[]>().Serialize(ref bytes, num, value.userMaterialExchanges, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[33]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[34]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[35]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[36]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[37]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserStamp[]>().Serialize(ref bytes, num, value.userStamps, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[38]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserStampFavoriteTabs[]>().Serialize(ref bytes, num, value.UserStampFavoriteTabs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[39]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserStampFavorite[]>().Serialize(ref bytes, num, value.userStampFavorites, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[40]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserCharacter[]>().Serialize(ref bytes, num, value.userCharacters, formatterResolver);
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
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserFixCostume[]>().Serialize(ref bytes, num, value.userFixCostumes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[50]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserHonor[]>().Serialize(ref bytes, num, value.userHonors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[51]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[52]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserProfileHonor[]>().Serialize(ref bytes, num, value.userProfileHonors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[53]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserProfile>().Serialize(ref bytes, num, value.userProfile, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[54]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserChallengeLivePlayStatus[]>().Serialize(ref bytes, num, value.userChallengeLivePlayStatuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[55]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserChallengeLivePlayDay>().Serialize(ref bytes, num, value.userChallengeLivePlayDay, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[56]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserChallengeLiveSoloDeck[]>().Serialize(ref bytes, num, value.userChallengeLiveSoloDecks, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[57]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserChallengeLiveSoloResult[]>().Serialize(ref bytes, num, value.userChallengeLiveSoloResults, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[58]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserChallengeLiveSoloStage[]>().Serialize(ref bytes, num, value.userChallengeLiveSoloStages, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[59]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserChallengeLiveHighScoreReward[]>().Serialize(ref bytes, num, value.userChallengeLiveSoloHighScoreRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[60]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserCharacterLiveUsageCount[]>().Serialize(ref bytes, num, value.userCharacterLiveUsageCounts, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[61]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserOneTimeBehavior[]>().Serialize(ref bytes, num, value.userOneTimeBehaviors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[62]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserNews[]>().Serialize(ref bytes, num, value.userNews, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[63]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserVirtualShop[]>().Serialize(ref bytes, num, value.userVirtualShops, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[64]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserVirtualLiveScheduleStatus[]>().Serialize(ref bytes, num, value.userVirtualLiveScheduleStatuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[65]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[66]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserArchiveVirtualLiveStatus[]>().Serialize(ref bytes, num, value.userArchiveVirtualLiveStatuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[67]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserVirtualLiveReward[]>().Serialize(ref bytes, num, value.userVirtualLiveRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[68]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[69]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[70]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[71]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[72]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserAvatar>().Serialize(ref bytes, num, value.userAvatar, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[73]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserAvatarAccessory[]>().Serialize(ref bytes, num, value.userAvatarAccessories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[74]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserAvatarCostume[]>().Serialize(ref bytes, num, value.userAvatarCostumes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[75]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserAvatarSkinColor[]>().Serialize(ref bytes, num, value.userAvatarSkinColors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[76]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserAvatarCoordinate[]>().Serialize(ref bytes, num, value.userAvatarCoordinates, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[77]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserAvatarMotion[]>().Serialize(ref bytes, num, value.userAvatarMotions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[78]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserAvatarMotionFavorite[]>().Serialize(ref bytes, num, value.userAvatarMotionFavorites, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[79]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserPenlight[]>().Serialize(ref bytes, num, value.userPenlights, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[80]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[81]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[82]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserReleaseCondition[]>().Serialize(ref bytes, num, value.userReleaseConditions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[83]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserReleaseCondition[]>().Serialize(ref bytes, num, value.newReleaseConditions, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[84]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserPlatformInherit>().Serialize(ref bytes, num, value.userPlatformInheritIos, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[85]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserPlatformInherit>().Serialize(ref bytes, num, value.userPlatformInheritAndroid, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[86]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserInherit>().Serialize(ref bytes, num, value.userInherit, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[87]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserEvent[]>().Serialize(ref bytes, num, value.userEvents, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[88]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserEventItem[]>().Serialize(ref bytes, num, value.userEventItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[89]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserEventEpisodeStatus[]>().Serialize(ref bytes, num, value.userEventEpisodeStatuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[90]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserEventExchange[]>().Serialize(ref bytes, num, value.userEventExchanges, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[91]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserEventBreakTime>().Serialize(ref bytes, num, value.userEventBreakTime, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[92]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[93]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[94]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[95]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserAutoLive>().Serialize(ref bytes, num, value.userAutoLive, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[96]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.now);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[97]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserArchiveEventEpisodeStatus[]>().Serialize(ref bytes, num, value.userArchiveEventEpisodeStatuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[98]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[99]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[100]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[101]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[102]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[103]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[104]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[105]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[106]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserMusicAchievement[]>().Serialize(ref bytes, num, value.userMusicAchievements, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[107]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ViewableAppeal>().Serialize(ref bytes, num, value.viewableAppeal, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[108]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[109]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[110]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[111]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[112]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserStreamingLiveTicket[]>().Serialize(ref bytes, num, value.userStreamingLiveTickets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[113]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserUsedStreamingLiveTickets[]>().Serialize(ref bytes, num, value.userUsedStreamingLiveTickets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[114]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserVirtualLivePamphlet[]>().Serialize(ref bytes, num, value.userVirtualLivePamphlets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[115]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserUnprocessedOrder[]>().Serialize(ref bytes, num, value.userUnprocessedOrders, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[116]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[117]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[118]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[119]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[120]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserBondsHonor[]>().Serialize(ref bytes, num, value.userBondsHonors, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[121]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserBondsHonorWord[]>().Serialize(ref bytes, num, value.userBondsHonorWords, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[122]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserHonorBackground[]>().Serialize(ref bytes, num, value.userHonorBackgrounds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[123]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserHonorWord[]>().Serialize(ref bytes, num, value.userHonorWords, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[124]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[125]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserRankMatchSeason[]>().Serialize(ref bytes, num, value.userRankMatchSeasons, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[126]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[127]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[128]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserActionSet[]>().Serialize(ref bytes, num, value.userActionSets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[129]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[130]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[131]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserBlockData[]>().Serialize(ref bytes, num, value.userBlocks, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[132]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[133]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserMusicMyList[]>().Serialize(ref bytes, num, value.userMusicMyList, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[134]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[135]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserOfflineEvent[]>().Serialize(ref bytes, num, value.userOfflineEvents, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[136]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[137]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserPaidVirtualLive>().Serialize(ref bytes, num, value.userPaidVirtualLives, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[138]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[139]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserPaidVirtualLiveStatus[]>().Serialize(ref bytes, num, value.userPaidVirtualLiveStatuses, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[140]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[141]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserBookmarkedStory[]>().Serialize(ref bytes, num, value.userBookmarkedStories, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[142]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserEventArchiveCompleteReadReward[]>().Serialize(ref bytes, num, value.userEventArchiveCompleteReadRewards, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[143]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserSerialCodeItem[]>().Serialize(ref bytes, num, value.userSerialCodeItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[144]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[145]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[146]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[147]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[148]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[149]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[150]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[151]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[152]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[153]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[154]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[155]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[156]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[157]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[158]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[159]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[160]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[161]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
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
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserWorldBloomSupportDeck[]>().Serialize(ref bytes, num, value.userWorldBloomSupportDecks, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[178]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserWorldBloom[]>().Serialize(ref bytes, num, value.userWorldBlooms, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[179]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserLiveCharacterArchiveVoice>().Serialize(ref bytes, num, value.userLiveCharacterArchiveVoice, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[180]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[181]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserPlatforms>>().Serialize(ref bytes, num, value.userPlatforms, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[182]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[183]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[184]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserPlayerFrame[]>().Serialize(ref bytes, num, value.userPlayerFrames, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[185]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[186]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[187]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[188]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserVirtualLiveTransitionItem>>().Serialize(ref bytes, num, value.userVirtualLiveTransitionItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[189]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[190]);
			num += global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[191]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteNil(ref bytes, num);
		}

		public global::Sekai.SuiteUser Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.SuiteUser suiteUser;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				suiteUser = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.UserRegistration userRegistration;
				global::Sekai.UserGamedata userGamedata;
				global::Sekai.ChargedCurrency userChargedCurrency;
				string[] refreshableTypes;
				global::Sekai.UserConfig userConfig;
				global::Sekai.UserArea[] userAreas;
				global::Sekai.UserCard[] userCards;
				global::Sekai.UserBonds[] userBonds;
				global::Sekai.UserDeck[] userDecks;
				global::Sekai.UserMusic[] userMusics;
				global::System.Collections.Generic.List<global::Sekai.UserMusicVocal> userMusicVocals;
				global::Sekai.UserMusicResult[] userMusicResults;
				global::Sekai.UserShop[] userShops;
				global::Sekai.UserPracticeTicket[] userPracticeTickets;
				global::Sekai.UserSkillPracticeTicket[] userSkillPracticeTickets;
				global::Sekai.UserMaterial[] userMaterials;
				global::Sekai.ApiData.UserVirtualItem[] userVirtualItems;
				global::Sekai.ApiData.UserVirtualLiveTotalCheerPointReward[] userVirtualLiveTotalCheerPointRewards;
				global::Sekai.UserEpisodeStatus[] userUnitEpisodeStatuses;
				global::Sekai.UserEpisodeStatus[] userSpecialEpisodeStatuses;
				global::Sekai.UserEpisodeStatus[] userCharacterProfileEpisodeStatuses;
				global::Sekai.UserUnit[] userUnits;
				global::Sekai.UserCostume3DStatus[] userCostume3dStatuses;
				global::Sekai.UserCharacterCostume3D[] userCharacterCostume3ds;
				global::Sekai.UserTopic[] unreadUserTopics;
				global::Sekai.UserHomeBanner[] userHomeBanners;
				global::Sekai.UserMaterialExchange[] userMaterialExchanges;
				global::Sekai.UserStamp[] userStamps;
				global::Sekai.UserStampFavoriteTabs[] userStampFavoriteTabs;
				global::Sekai.UserStampFavorite[] userStampFavorites;
				global::Sekai.UserCharacter[] userCharacters;
				global::Sekai.UserFixCostume[] userFixCostumes;
				global::Sekai.UserHonor[] userHonors;
				global::Sekai.UserProfileHonor[] userProfileHonors;
				global::Sekai.UserProfile userProfile;
				global::Sekai.UserChallengeLivePlayStatus[] userChallengeLivePlayStatuses;
				global::Sekai.UserChallengeLivePlayDay userChallengeLivePlayDay;
				global::Sekai.UserChallengeLiveSoloDeck[] userChallengeLiveSoloDecks;
				global::Sekai.UserChallengeLiveSoloResult[] userChallengeLiveSoloResults;
				global::Sekai.UserChallengeLiveSoloStage[] userChallengeLiveSoloStages;
				global::Sekai.UserChallengeLiveHighScoreReward[] userChallengeLiveSoloHighScoreRewards;
				global::Sekai.UserCharacterLiveUsageCount[] userCharacterLiveUsageCounts;
				global::Sekai.UserOneTimeBehavior[] userOneTimeBehaviors;
				global::Sekai.UserNews[] userNews;
				global::Sekai.UserVirtualShop[] userVirtualShops;
				global::Sekai.UserVirtualLiveScheduleStatus[] userVirtualLiveScheduleStatuses;
				global::Sekai.UserArchiveVirtualLiveStatus[] userArchiveVirtualLiveStatuses;
				global::Sekai.UserVirtualLiveReward[] userVirtualLiveRewards;
				global::Sekai.UserAvatar userAvatar;
				global::Sekai.UserAvatarAccessory[] userAvatarAccessories;
				global::Sekai.UserAvatarCostume[] userAvatarCostumes;
				global::Sekai.UserAvatarSkinColor[] userAvatarSkinColors;
				global::Sekai.UserAvatarCoordinate[] userAvatarCoordinates;
				global::Sekai.UserAvatarMotion[] userAvatarMotions;
				global::Sekai.UserAvatarMotionFavorite[] userAvatarMotionFavorites;
				global::Sekai.UserPenlight[] userPenlights;
				global::Sekai.UserReleaseCondition[] userReleaseConditions;
				global::Sekai.UserReleaseCondition[] newReleaseConditions;
				global::Sekai.UserPlatformInherit userPlatformInheritIos;
				global::Sekai.UserPlatformInherit userPlatformInheritAndroid;
				global::Sekai.UserInherit userInherit;
				global::Sekai.UserEvent[] userEvents;
				global::Sekai.UserEventItem[] userEventItems;
				global::Sekai.UserEventEpisodeStatus[] userEventEpisodeStatuses;
				global::Sekai.UserEventExchange[] userEventExchanges;
				global::Sekai.UserEventBreakTime userEventBreakTime;
				global::Sekai.UserAutoLive userAutoLive;
				long now;
				global::Sekai.UserArchiveEventEpisodeStatus[] userArchiveEventEpisodeStatuses;
				global::Sekai.UserMusicAchievement[] userMusicAchievements;
				global::Sekai.ViewableAppeal viewableAppeal;
				global::Sekai.UserStreamingLiveTicket[] userStreamingLiveTickets;
				global::Sekai.UserUsedStreamingLiveTickets[] userUsedStreamingLiveTickets;
				global::Sekai.UserVirtualLivePamphlet[] userVirtualLivePamphlets;
				global::Sekai.UserUnprocessedOrder[] userUnprocessedOrders;
				global::Sekai.UserBondsHonor[] userBondsHonors;
				global::Sekai.UserBondsHonorWord[] userBondsHonorWords;
				global::Sekai.ApiData.UserHonorBackground[] userHonorBackgrounds;
				global::Sekai.ApiData.UserHonorWord[] userHonorWords;
				global::Sekai.UserRankMatchSeason[] userRankMatchSeasons;
				global::Sekai.UserActionSet[] userActionSets;
				global::Sekai.UserBlockData[] userBlocks;
				global::Sekai.UserMusicMyList[] userMusicMyList;
				global::Sekai.UserOfflineEvent[] userOfflineEvents;
				global::Sekai.UserPaidVirtualLive userPaidVirtualLives;
				global::Sekai.UserPaidVirtualLiveStatus[] userPaidVirtualLiveStatuses;
				global::Sekai.UserBookmarkedStory[] userBookmarkedStories;
				global::Sekai.UserEventArchiveCompleteReadReward[] userEventArchiveCompleteReadRewards;
				global::Sekai.ApiData.UserSerialCodeItem[] userSerialCodeItems;
				global::Sekai.ApiData.UserWorldBloomSupportDeck[] userWorldBloomSupportDecks;
				global::Sekai.ApiData.UserWorldBloom[] userWorldBlooms;
				global::Sekai.ApiData.UserLiveCharacterArchiveVoice userLiveCharacterArchiveVoice;
				global::System.Collections.Generic.List<global::Sekai.UserPlatforms> userPlatforms;
				global::Sekai.ApiData.UserPlayerFrame[] userPlayerFrames;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserVirtualLiveTransitionItem> userVirtualLiveTransitionItems;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					userRegistration = null;
					userGamedata = null;
					userChargedCurrency = null;
					refreshableTypes = null;
					userConfig = null;
					userAreas = null;
					userCards = null;
					userBonds = null;
					userDecks = null;
					userMusics = null;
					userMusicVocals = null;
					userMusicResults = null;
					userShops = null;
					userPracticeTickets = null;
					userSkillPracticeTickets = null;
					userMaterials = null;
					userVirtualItems = null;
					userVirtualLiveTotalCheerPointRewards = null;
					userUnitEpisodeStatuses = null;
					userSpecialEpisodeStatuses = null;
					userCharacterProfileEpisodeStatuses = null;
					userUnits = null;
					userCostume3dStatuses = null;
					userCharacterCostume3ds = null;
					unreadUserTopics = null;
					userHomeBanners = null;
					userMaterialExchanges = null;
					userStamps = null;
					userStampFavoriteTabs = null;
					userStampFavorites = null;
					userCharacters = null;
					userFixCostumes = null;
					userHonors = null;
					userProfileHonors = null;
					userProfile = null;
					userChallengeLivePlayStatuses = null;
					userChallengeLivePlayDay = null;
					userChallengeLiveSoloDecks = null;
					userChallengeLiveSoloResults = null;
					userChallengeLiveSoloStages = null;
					userChallengeLiveSoloHighScoreRewards = null;
					userCharacterLiveUsageCounts = null;
					userOneTimeBehaviors = null;
					userNews = null;
					userVirtualShops = null;
					userVirtualLiveScheduleStatuses = null;
					userArchiveVirtualLiveStatuses = null;
					userVirtualLiveRewards = null;
					userAvatar = null;
					userAvatarAccessories = null;
					userAvatarCostumes = null;
					userAvatarSkinColors = null;
					userAvatarCoordinates = null;
					userAvatarMotions = null;
					userAvatarMotionFavorites = null;
					userPenlights = null;
					userReleaseConditions = null;
					newReleaseConditions = null;
					userPlatformInheritIos = null;
					userPlatformInheritAndroid = null;
					userInherit = null;
					userEvents = null;
					userEventItems = null;
					userEventEpisodeStatuses = null;
					userEventExchanges = null;
					userEventBreakTime = null;
					userAutoLive = null;
					now = 0L;
					userArchiveEventEpisodeStatuses = null;
					userMusicAchievements = null;
					viewableAppeal = null;
					userStreamingLiveTickets = null;
					userUsedStreamingLiveTickets = null;
					userVirtualLivePamphlets = null;
					userUnprocessedOrders = null;
					userBondsHonors = null;
					userBondsHonorWords = null;
					userHonorBackgrounds = null;
					userHonorWords = null;
					userRankMatchSeasons = null;
					userActionSets = null;
					userBlocks = null;
					userMusicMyList = null;
					userOfflineEvents = null;
					userPaidVirtualLives = null;
					userPaidVirtualLiveStatuses = null;
					userBookmarkedStories = null;
					userEventArchiveCompleteReadRewards = null;
					userSerialCodeItems = null;
					userWorldBloomSupportDecks = null;
					userWorldBlooms = null;
					userLiveCharacterArchiveVoice = null;
					userPlatforms = null;
					userPlayerFrames = null;
					userVirtualLiveTransitionItems = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value))
						{
							if ((uint)value <= 191u)
							{
								switch (value)
								{
								case 191:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 190:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 189:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 188:
									userVirtualLiveTransitionItems = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserVirtualLiveTransitionItem>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
									userPlayerFrames = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserPlayerFrame[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 183:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 182:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 181:
									userPlatforms = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserPlatforms>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 180:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 179:
									userLiveCharacterArchiveVoice = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserLiveCharacterArchiveVoice>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 178:
									userWorldBlooms = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserWorldBloom[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 177:
									userWorldBloomSupportDecks = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserWorldBloomSupportDeck[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 162:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 161:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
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
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 156:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 155:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 154:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 153:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 152:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 151:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 150:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 149:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 148:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 147:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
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
									userSerialCodeItems = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserSerialCodeItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 142:
									userEventArchiveCompleteReadRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.UserEventArchiveCompleteReadReward[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 141:
									userBookmarkedStories = formatterResolver.GetFormatterWithVerify<global::Sekai.UserBookmarkedStory[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 140:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 139:
									userPaidVirtualLiveStatuses = formatterResolver.GetFormatterWithVerify<global::Sekai.UserPaidVirtualLiveStatus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 138:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 137:
									userPaidVirtualLives = formatterResolver.GetFormatterWithVerify<global::Sekai.UserPaidVirtualLive>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 136:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 135:
									userOfflineEvents = formatterResolver.GetFormatterWithVerify<global::Sekai.UserOfflineEvent[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 134:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 133:
									userMusicMyList = formatterResolver.GetFormatterWithVerify<global::Sekai.UserMusicMyList[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 132:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 131:
									userBlocks = formatterResolver.GetFormatterWithVerify<global::Sekai.UserBlockData[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 130:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 129:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 128:
									userActionSets = formatterResolver.GetFormatterWithVerify<global::Sekai.UserActionSet[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 127:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 126:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 125:
									userRankMatchSeasons = formatterResolver.GetFormatterWithVerify<global::Sekai.UserRankMatchSeason[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 124:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 123:
									userHonorWords = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserHonorWord[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 122:
									userHonorBackgrounds = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserHonorBackground[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 121:
									userBondsHonorWords = formatterResolver.GetFormatterWithVerify<global::Sekai.UserBondsHonorWord[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 120:
									userBondsHonors = formatterResolver.GetFormatterWithVerify<global::Sekai.UserBondsHonor[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 119:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 118:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 117:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 116:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 115:
									userUnprocessedOrders = formatterResolver.GetFormatterWithVerify<global::Sekai.UserUnprocessedOrder[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 114:
									userVirtualLivePamphlets = formatterResolver.GetFormatterWithVerify<global::Sekai.UserVirtualLivePamphlet[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 113:
									userUsedStreamingLiveTickets = formatterResolver.GetFormatterWithVerify<global::Sekai.UserUsedStreamingLiveTickets[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 112:
									userStreamingLiveTickets = formatterResolver.GetFormatterWithVerify<global::Sekai.UserStreamingLiveTicket[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 111:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 110:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 109:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 108:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 107:
									viewableAppeal = formatterResolver.GetFormatterWithVerify<global::Sekai.ViewableAppeal>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 106:
									userMusicAchievements = formatterResolver.GetFormatterWithVerify<global::Sekai.UserMusicAchievement[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 105:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 104:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 103:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 102:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 101:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 100:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 99:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 98:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 97:
									userArchiveEventEpisodeStatuses = formatterResolver.GetFormatterWithVerify<global::Sekai.UserArchiveEventEpisodeStatus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 96:
									now = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
									break;
								case 95:
									userAutoLive = formatterResolver.GetFormatterWithVerify<global::Sekai.UserAutoLive>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 94:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 93:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 92:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 91:
									userEventBreakTime = formatterResolver.GetFormatterWithVerify<global::Sekai.UserEventBreakTime>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 90:
									userEventExchanges = formatterResolver.GetFormatterWithVerify<global::Sekai.UserEventExchange[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 89:
									userEventEpisodeStatuses = formatterResolver.GetFormatterWithVerify<global::Sekai.UserEventEpisodeStatus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 88:
									userEventItems = formatterResolver.GetFormatterWithVerify<global::Sekai.UserEventItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 87:
									userEvents = formatterResolver.GetFormatterWithVerify<global::Sekai.UserEvent[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 86:
									userInherit = formatterResolver.GetFormatterWithVerify<global::Sekai.UserInherit>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 85:
									userPlatformInheritAndroid = formatterResolver.GetFormatterWithVerify<global::Sekai.UserPlatformInherit>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 84:
									userPlatformInheritIos = formatterResolver.GetFormatterWithVerify<global::Sekai.UserPlatformInherit>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 83:
									newReleaseConditions = formatterResolver.GetFormatterWithVerify<global::Sekai.UserReleaseCondition[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 82:
									userReleaseConditions = formatterResolver.GetFormatterWithVerify<global::Sekai.UserReleaseCondition[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 81:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 80:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 79:
									userPenlights = formatterResolver.GetFormatterWithVerify<global::Sekai.UserPenlight[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 78:
									userAvatarMotionFavorites = formatterResolver.GetFormatterWithVerify<global::Sekai.UserAvatarMotionFavorite[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 77:
									userAvatarMotions = formatterResolver.GetFormatterWithVerify<global::Sekai.UserAvatarMotion[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 76:
									userAvatarCoordinates = formatterResolver.GetFormatterWithVerify<global::Sekai.UserAvatarCoordinate[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 75:
									userAvatarSkinColors = formatterResolver.GetFormatterWithVerify<global::Sekai.UserAvatarSkinColor[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 74:
									userAvatarCostumes = formatterResolver.GetFormatterWithVerify<global::Sekai.UserAvatarCostume[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 73:
									userAvatarAccessories = formatterResolver.GetFormatterWithVerify<global::Sekai.UserAvatarAccessory[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 72:
									userAvatar = formatterResolver.GetFormatterWithVerify<global::Sekai.UserAvatar>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 71:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 70:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 69:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 68:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 67:
									userVirtualLiveRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.UserVirtualLiveReward[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 66:
									userArchiveVirtualLiveStatuses = formatterResolver.GetFormatterWithVerify<global::Sekai.UserArchiveVirtualLiveStatus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 65:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 64:
									userVirtualLiveScheduleStatuses = formatterResolver.GetFormatterWithVerify<global::Sekai.UserVirtualLiveScheduleStatus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 63:
									userVirtualShops = formatterResolver.GetFormatterWithVerify<global::Sekai.UserVirtualShop[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 62:
									userNews = formatterResolver.GetFormatterWithVerify<global::Sekai.UserNews[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 61:
									userOneTimeBehaviors = formatterResolver.GetFormatterWithVerify<global::Sekai.UserOneTimeBehavior[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 60:
									userCharacterLiveUsageCounts = formatterResolver.GetFormatterWithVerify<global::Sekai.UserCharacterLiveUsageCount[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 59:
									userChallengeLiveSoloHighScoreRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.UserChallengeLiveHighScoreReward[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 58:
									userChallengeLiveSoloStages = formatterResolver.GetFormatterWithVerify<global::Sekai.UserChallengeLiveSoloStage[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 57:
									userChallengeLiveSoloResults = formatterResolver.GetFormatterWithVerify<global::Sekai.UserChallengeLiveSoloResult[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 56:
									userChallengeLiveSoloDecks = formatterResolver.GetFormatterWithVerify<global::Sekai.UserChallengeLiveSoloDeck[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 55:
									userChallengeLivePlayDay = formatterResolver.GetFormatterWithVerify<global::Sekai.UserChallengeLivePlayDay>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 54:
									userChallengeLivePlayStatuses = formatterResolver.GetFormatterWithVerify<global::Sekai.UserChallengeLivePlayStatus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 53:
									userProfile = formatterResolver.GetFormatterWithVerify<global::Sekai.UserProfile>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 52:
									userProfileHonors = formatterResolver.GetFormatterWithVerify<global::Sekai.UserProfileHonor[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 51:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 50:
									userHonors = formatterResolver.GetFormatterWithVerify<global::Sekai.UserHonor[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 49:
									userFixCostumes = formatterResolver.GetFormatterWithVerify<global::Sekai.UserFixCostume[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
									userCharacters = formatterResolver.GetFormatterWithVerify<global::Sekai.UserCharacter[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 39:
									userStampFavorites = formatterResolver.GetFormatterWithVerify<global::Sekai.UserStampFavorite[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 38:
									userStampFavoriteTabs = formatterResolver.GetFormatterWithVerify<global::Sekai.UserStampFavoriteTabs[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 37:
									userStamps = formatterResolver.GetFormatterWithVerify<global::Sekai.UserStamp[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 36:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 35:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 34:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 33:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 32:
									userMaterialExchanges = formatterResolver.GetFormatterWithVerify<global::Sekai.UserMaterialExchange[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 31:
									userHomeBanners = formatterResolver.GetFormatterWithVerify<global::Sekai.UserHomeBanner[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 30:
									unreadUserTopics = formatterResolver.GetFormatterWithVerify<global::Sekai.UserTopic[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 29:
									userCharacterCostume3ds = formatterResolver.GetFormatterWithVerify<global::Sekai.UserCharacterCostume3D[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 28:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 27:
									userCostume3dStatuses = formatterResolver.GetFormatterWithVerify<global::Sekai.UserCostume3DStatus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 26:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 25:
									userUnits = formatterResolver.GetFormatterWithVerify<global::Sekai.UserUnit[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 24:
									userCharacterProfileEpisodeStatuses = formatterResolver.GetFormatterWithVerify<global::Sekai.UserEpisodeStatus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 23:
									userSpecialEpisodeStatuses = formatterResolver.GetFormatterWithVerify<global::Sekai.UserEpisodeStatus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 22:
									userUnitEpisodeStatuses = formatterResolver.GetFormatterWithVerify<global::Sekai.UserEpisodeStatus[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 21:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 20:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 19:
									userVirtualLiveTotalCheerPointRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserVirtualLiveTotalCheerPointReward[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 18:
									userVirtualItems = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserVirtualItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 17:
									userMaterials = formatterResolver.GetFormatterWithVerify<global::Sekai.UserMaterial[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 16:
									userSkillPracticeTickets = formatterResolver.GetFormatterWithVerify<global::Sekai.UserSkillPracticeTicket[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 15:
									userPracticeTickets = formatterResolver.GetFormatterWithVerify<global::Sekai.UserPracticeTicket[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 14:
									userShops = formatterResolver.GetFormatterWithVerify<global::Sekai.UserShop[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 13:
									userMusicResults = formatterResolver.GetFormatterWithVerify<global::Sekai.UserMusicResult[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 12:
									userMusicVocals = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserMusicVocal>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 11:
									userMusics = formatterResolver.GetFormatterWithVerify<global::Sekai.UserMusic[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 10:
									userDecks = formatterResolver.GetFormatterWithVerify<global::Sekai.UserDeck[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 9:
									userBonds = formatterResolver.GetFormatterWithVerify<global::Sekai.UserBonds[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 8:
									userCards = formatterResolver.GetFormatterWithVerify<global::Sekai.UserCard[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 7:
									userAreas = formatterResolver.GetFormatterWithVerify<global::Sekai.UserArea[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 6:
									userConfig = formatterResolver.GetFormatterWithVerify<global::Sekai.UserConfig>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 5:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 4:
									refreshableTypes = formatterResolver.GetFormatterWithVerify<string[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 3:
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									break;
								case 2:
									userChargedCurrency = formatterResolver.GetFormatterWithVerify<global::Sekai.ChargedCurrency>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								case 1:
									userGamedata = formatterResolver.GetFormatterWithVerify<global::Sekai.UserGamedata>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									break;
								default:
									userRegistration = formatterResolver.GetFormatterWithVerify<global::Sekai.UserRegistration>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					userRegistration = null;
					userGamedata = null;
					userChargedCurrency = null;
					refreshableTypes = null;
					userConfig = null;
					userAreas = null;
					userCards = null;
					userBonds = null;
					userDecks = null;
					userMusics = null;
					userMusicVocals = null;
					userMusicResults = null;
					userShops = null;
					userPracticeTickets = null;
					userSkillPracticeTickets = null;
					userMaterials = null;
					userVirtualItems = null;
					userVirtualLiveTotalCheerPointRewards = null;
					userUnitEpisodeStatuses = null;
					userSpecialEpisodeStatuses = null;
					userCharacterProfileEpisodeStatuses = null;
					userUnits = null;
					userCostume3dStatuses = null;
					userCharacterCostume3ds = null;
					unreadUserTopics = null;
					userHomeBanners = null;
					userMaterialExchanges = null;
					userStamps = null;
					userStampFavoriteTabs = null;
					userStampFavorites = null;
					userCharacters = null;
					userFixCostumes = null;
					userHonors = null;
					userProfileHonors = null;
					userProfile = null;
					userChallengeLivePlayStatuses = null;
					userChallengeLivePlayDay = null;
					userChallengeLiveSoloDecks = null;
					userChallengeLiveSoloResults = null;
					userChallengeLiveSoloStages = null;
					userChallengeLiveSoloHighScoreRewards = null;
					userCharacterLiveUsageCounts = null;
					userOneTimeBehaviors = null;
					userNews = null;
					userVirtualShops = null;
					userVirtualLiveScheduleStatuses = null;
					userArchiveVirtualLiveStatuses = null;
					userVirtualLiveRewards = null;
					userAvatar = null;
					userAvatarAccessories = null;
					userAvatarCostumes = null;
					userAvatarSkinColors = null;
					userAvatarCoordinates = null;
					userAvatarMotions = null;
					userAvatarMotionFavorites = null;
					userPenlights = null;
					userReleaseConditions = null;
					newReleaseConditions = null;
					userPlatformInheritIos = null;
					userPlatformInheritAndroid = null;
					userInherit = null;
					userEvents = null;
					userEventItems = null;
					userEventEpisodeStatuses = null;
					userEventExchanges = null;
					userEventBreakTime = null;
					userAutoLive = null;
					now = 0L;
					userArchiveEventEpisodeStatuses = null;
					userMusicAchievements = null;
					viewableAppeal = null;
					userStreamingLiveTickets = null;
					userUsedStreamingLiveTickets = null;
					userVirtualLivePamphlets = null;
					userUnprocessedOrders = null;
					userBondsHonors = null;
					userBondsHonorWords = null;
					userHonorBackgrounds = null;
					userHonorWords = null;
					userRankMatchSeasons = null;
					userActionSets = null;
					userBlocks = null;
					userMusicMyList = null;
					userOfflineEvents = null;
					userPaidVirtualLives = null;
					userPaidVirtualLiveStatuses = null;
					userBookmarkedStories = null;
					userEventArchiveCompleteReadRewards = null;
					userSerialCodeItems = null;
					userWorldBloomSupportDecks = null;
					userWorldBlooms = null;
					userLiveCharacterArchiveVoice = null;
					userPlatforms = null;
					userPlayerFrames = null;
					userVirtualLiveTransitionItems = null;
				}
				readSize = num7 - offset;
				suiteUser = new global::Sekai.SuiteUser();
				suiteUser.userRegistration = userRegistration;
				suiteUser.userGamedata = userGamedata;
				suiteUser.userChargedCurrency = userChargedCurrency;
				suiteUser.refreshableTypes = refreshableTypes;
				suiteUser.userConfig = userConfig;
				suiteUser.userAreas = userAreas;
				suiteUser.userCards = userCards;
				suiteUser.userBonds = userBonds;
				suiteUser.userDecks = userDecks;
				suiteUser.userMusics = userMusics;
				suiteUser.userMusicVocals = userMusicVocals;
				suiteUser.userMusicResults = userMusicResults;
				suiteUser.userShops = userShops;
				suiteUser.userPracticeTickets = userPracticeTickets;
				suiteUser.userSkillPracticeTickets = userSkillPracticeTickets;
				suiteUser.userMaterials = userMaterials;
				suiteUser.userVirtualItems = userVirtualItems;
				suiteUser.userVirtualLiveTotalCheerPointRewards = userVirtualLiveTotalCheerPointRewards;
				suiteUser.userUnitEpisodeStatuses = userUnitEpisodeStatuses;
				suiteUser.userSpecialEpisodeStatuses = userSpecialEpisodeStatuses;
				suiteUser.userCharacterProfileEpisodeStatuses = userCharacterProfileEpisodeStatuses;
				suiteUser.userUnits = userUnits;
				suiteUser.userCostume3dStatuses = userCostume3dStatuses;
				suiteUser.userCharacterCostume3ds = userCharacterCostume3ds;
				suiteUser.unreadUserTopics = unreadUserTopics;
				suiteUser.userHomeBanners = userHomeBanners;
				suiteUser.userMaterialExchanges = userMaterialExchanges;
				suiteUser.userStamps = userStamps;
				suiteUser.UserStampFavoriteTabs = userStampFavoriteTabs;
				suiteUser.userStampFavorites = userStampFavorites;
				suiteUser.userCharacters = userCharacters;
				suiteUser.userFixCostumes = userFixCostumes;
				suiteUser.userHonors = userHonors;
				suiteUser.userProfileHonors = userProfileHonors;
				suiteUser.userProfile = userProfile;
				suiteUser.userChallengeLivePlayStatuses = userChallengeLivePlayStatuses;
				suiteUser.userChallengeLivePlayDay = userChallengeLivePlayDay;
				suiteUser.userChallengeLiveSoloDecks = userChallengeLiveSoloDecks;
				suiteUser.userChallengeLiveSoloResults = userChallengeLiveSoloResults;
				suiteUser.userChallengeLiveSoloStages = userChallengeLiveSoloStages;
				suiteUser.userChallengeLiveSoloHighScoreRewards = userChallengeLiveSoloHighScoreRewards;
				suiteUser.userCharacterLiveUsageCounts = userCharacterLiveUsageCounts;
				suiteUser.userOneTimeBehaviors = userOneTimeBehaviors;
				suiteUser.userNews = userNews;
				suiteUser.userVirtualShops = userVirtualShops;
				suiteUser.userVirtualLiveScheduleStatuses = userVirtualLiveScheduleStatuses;
				suiteUser.userArchiveVirtualLiveStatuses = userArchiveVirtualLiveStatuses;
				suiteUser.userVirtualLiveRewards = userVirtualLiveRewards;
				suiteUser.userAvatar = userAvatar;
				suiteUser.userAvatarAccessories = userAvatarAccessories;
				suiteUser.userAvatarCostumes = userAvatarCostumes;
				suiteUser.userAvatarSkinColors = userAvatarSkinColors;
				suiteUser.userAvatarCoordinates = userAvatarCoordinates;
				suiteUser.userAvatarMotions = userAvatarMotions;
				suiteUser.userAvatarMotionFavorites = userAvatarMotionFavorites;
				suiteUser.userPenlights = userPenlights;
				suiteUser.userReleaseConditions = userReleaseConditions;
				suiteUser.newReleaseConditions = newReleaseConditions;
				suiteUser.userPlatformInheritIos = userPlatformInheritIos;
				suiteUser.userPlatformInheritAndroid = userPlatformInheritAndroid;
				suiteUser.userInherit = userInherit;
				suiteUser.userEvents = userEvents;
				suiteUser.userEventItems = userEventItems;
				suiteUser.userEventEpisodeStatuses = userEventEpisodeStatuses;
				suiteUser.userEventExchanges = userEventExchanges;
				suiteUser.userEventBreakTime = userEventBreakTime;
				suiteUser.userAutoLive = userAutoLive;
				suiteUser.now = now;
				suiteUser.userArchiveEventEpisodeStatuses = userArchiveEventEpisodeStatuses;
				suiteUser.userMusicAchievements = userMusicAchievements;
				suiteUser.viewableAppeal = viewableAppeal;
				suiteUser.userStreamingLiveTickets = userStreamingLiveTickets;
				suiteUser.userUsedStreamingLiveTickets = userUsedStreamingLiveTickets;
				suiteUser.userVirtualLivePamphlets = userVirtualLivePamphlets;
				suiteUser.userUnprocessedOrders = userUnprocessedOrders;
				suiteUser.userBondsHonors = userBondsHonors;
				suiteUser.userBondsHonorWords = userBondsHonorWords;
				suiteUser.userHonorBackgrounds = userHonorBackgrounds;
				suiteUser.userHonorWords = userHonorWords;
				suiteUser.userRankMatchSeasons = userRankMatchSeasons;
				suiteUser.userActionSets = userActionSets;
				suiteUser.userBlocks = userBlocks;
				suiteUser.userMusicMyList = userMusicMyList;
				suiteUser.userOfflineEvents = userOfflineEvents;
				suiteUser.userPaidVirtualLives = userPaidVirtualLives;
				suiteUser.userPaidVirtualLiveStatuses = userPaidVirtualLiveStatuses;
				suiteUser.userBookmarkedStories = userBookmarkedStories;
				suiteUser.userEventArchiveCompleteReadRewards = userEventArchiveCompleteReadRewards;
				suiteUser.userSerialCodeItems = userSerialCodeItems;
				suiteUser.userWorldBloomSupportDecks = userWorldBloomSupportDecks;
				suiteUser.userWorldBlooms = userWorldBlooms;
				suiteUser.userLiveCharacterArchiveVoice = userLiveCharacterArchiveVoice;
				suiteUser.userPlatforms = userPlatforms;
				suiteUser.userPlayerFrames = userPlayerFrames;
				suiteUser.userVirtualLiveTransitionItems = userVirtualLiveTransitionItems;
			}
			return suiteUser;
		}
	}
}
