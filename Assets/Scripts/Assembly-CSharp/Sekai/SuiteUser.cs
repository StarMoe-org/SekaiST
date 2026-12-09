using System;
using System.Collections.Generic;
using MessagePack;
using Sekai.ApiData;






namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class SuiteUser
	{
		[global::MessagePack.KeyAttribute("userRegistration")]
		public UserRegistration userRegistration;

		[global::MessagePack.KeyAttribute("userGamedata")]
		public UserGamedata userGamedata;

		[global::MessagePack.KeyAttribute("userChargedCurrency")]
		public ChargedCurrency userChargedCurrency;

		

		[global::MessagePack.KeyAttribute("refreshableTypes")]
		public string[] refreshableTypes;

		

		[global::MessagePack.KeyAttribute("userConfig")]
		public UserConfig userConfig;

		[global::MessagePack.KeyAttribute("userAreas")]
		public UserArea[] userAreas;

		[global::MessagePack.KeyAttribute("userCards")]
		public UserCard[] userCards;

		[global::MessagePack.KeyAttribute("userBonds")]
		public UserBonds[] userBonds;

		[global::MessagePack.KeyAttribute("userDecks")]
		public UserDeck[] userDecks;

		[global::MessagePack.KeyAttribute("userMusics")]
		public UserMusic[] userMusics;

		[global::MessagePack.KeyAttribute("userMusicVocals")]
		public global::System.Collections.Generic.List<global::Sekai.UserMusicVocal> userMusicVocals;

		[global::MessagePack.KeyAttribute("userMusicResults")]
		public UserMusicResult[] userMusicResults;

		[global::MessagePack.KeyAttribute("userShops")]
		public UserShop[] userShops;

		[global::MessagePack.KeyAttribute("userPracticeTickets")]
		public UserPracticeTicket[] userPracticeTickets;

		[global::MessagePack.KeyAttribute("userSkillPracticeTickets")]
		public UserSkillPracticeTicket[] userSkillPracticeTickets;

		[global::MessagePack.KeyAttribute("userMaterials")]
		public UserMaterial[] userMaterials;

		[global::MessagePack.KeyAttribute("userVirtualItems")]
		public global::Sekai.ApiData.UserVirtualItem[] userVirtualItems;

		[global::MessagePack.KeyAttribute("userVirtualLiveTotalCheerPointRewards")]
		public global::Sekai.ApiData.UserVirtualLiveTotalCheerPointReward[] userVirtualLiveTotalCheerPointRewards;

		

		

		[global::MessagePack.KeyAttribute("userUnitEpisodeStatuses")]
		public UserEpisodeStatus[] userUnitEpisodeStatuses;

		[global::MessagePack.KeyAttribute("userSpecialEpisodeStatuses")]
		public UserEpisodeStatus[] userSpecialEpisodeStatuses;

		[global::MessagePack.KeyAttribute("userCharacterProfileEpisodeStatuses")]
		public UserEpisodeStatus[] userCharacterProfileEpisodeStatuses;

		[global::MessagePack.KeyAttribute("userUnits")]
		public UserUnit[] userUnits;

		

		[global::MessagePack.KeyAttribute("userCostume3dStatuses")]
		public UserCostume3DStatus[] userCostume3dStatuses;

		

		[global::MessagePack.KeyAttribute("userCharacterCostume3ds")]
		public UserCharacterCostume3D[] userCharacterCostume3ds;

		[global::MessagePack.KeyAttribute("unreadUserTopics")]
		public UserTopic[] unreadUserTopics;

		[global::MessagePack.KeyAttribute("userHomeBanners")]
		public UserHomeBanner[] userHomeBanners;

		[global::MessagePack.KeyAttribute("userMaterialExchanges")]
		public UserMaterialExchange[] userMaterialExchanges;

		

		

		

		

		[global::MessagePack.KeyAttribute("userStamps")]
		public UserStamp[] userStamps;

		[global::MessagePack.KeyAttribute("userStampFavoriteTabs")]
		public UserStampFavoriteTabs[] UserStampFavoriteTabs;

		[global::MessagePack.KeyAttribute("userStampFavorites")]
		public UserStampFavorite[] userStampFavorites;

		[global::MessagePack.KeyAttribute("userCharacters")]
		public UserCharacter[] userCharacters;

		

		

		

		

		

		

		

		

		[global::MessagePack.KeyAttribute("userFixCostumes")]
		public UserFixCostume[] userFixCostumes;

		[global::MessagePack.KeyAttribute("userHonors")]
		public UserHonor[] userHonors;

		

		[global::MessagePack.KeyAttribute("userProfileHonors")]
		public UserProfileHonor[] userProfileHonors;

		[global::MessagePack.KeyAttribute("userProfile")]
		public UserProfile userProfile;

		[global::MessagePack.KeyAttribute("userChallengeLivePlayStatuses")]
		public UserChallengeLivePlayStatus[] userChallengeLivePlayStatuses;

		[global::MessagePack.KeyAttribute("userChallengeLivePlayDay")]
		public UserChallengeLivePlayDay userChallengeLivePlayDay;

		[global::MessagePack.KeyAttribute("userChallengeLiveSoloDecks")]
		public UserChallengeLiveSoloDeck[] userChallengeLiveSoloDecks;

		[global::MessagePack.KeyAttribute("userChallengeLiveSoloResults")]
		public UserChallengeLiveSoloResult[] userChallengeLiveSoloResults;

		[global::MessagePack.KeyAttribute("userChallengeLiveSoloStages")]
		public UserChallengeLiveSoloStage[] userChallengeLiveSoloStages;

		[global::MessagePack.KeyAttribute("userChallengeLiveSoloHighScoreRewards")]
		public UserChallengeLiveHighScoreReward[] userChallengeLiveSoloHighScoreRewards;

		[global::MessagePack.KeyAttribute("userCharacterLiveUsageCounts")]
		public UserCharacterLiveUsageCount[] userCharacterLiveUsageCounts;

		[global::MessagePack.KeyAttribute("userOneTimeBehaviors")]
		public UserOneTimeBehavior[] userOneTimeBehaviors;

		[global::MessagePack.KeyAttribute("userInformations")]
		[global::System.ObsoleteAttribute("GetUserInformationAPIのレスポンスかNewsUtility.ValidateDataを使用してください。")]
		public UserNews[] userNews;

		[global::MessagePack.KeyAttribute("userVirtualShops")]
		public UserVirtualShop[] userVirtualShops;

		[global::MessagePack.KeyAttribute("userVirtualLiveScheduleStatuses")]
		public UserVirtualLiveScheduleStatus[] userVirtualLiveScheduleStatuses;

		

		[global::MessagePack.KeyAttribute("userArchiveVirtualLiveStatuses")]
		public UserArchiveVirtualLiveStatus[] userArchiveVirtualLiveStatuses;

		[global::MessagePack.KeyAttribute("userVirtualLiveRewards")]
		public UserVirtualLiveReward[] userVirtualLiveRewards;

		

		

		

		

		[global::MessagePack.KeyAttribute("userAvatar")]
		public UserAvatar userAvatar;

		[global::MessagePack.KeyAttribute("userAvatarAccessories")]
		public UserAvatarAccessory[] userAvatarAccessories;

		[global::MessagePack.KeyAttribute("userAvatarCostumes")]
		public UserAvatarCostume[] userAvatarCostumes;

		[global::MessagePack.KeyAttribute("userAvatarSkinColors")]
		public UserAvatarSkinColor[] userAvatarSkinColors;

		[global::MessagePack.KeyAttribute("userAvatarCoordinates")]
		public UserAvatarCoordinate[] userAvatarCoordinates;

		[global::MessagePack.KeyAttribute("userAvatarMotions")]
		public UserAvatarMotion[] userAvatarMotions;

		[global::MessagePack.KeyAttribute("userAvatarMotionFavorites")]
		public UserAvatarMotionFavorite[] userAvatarMotionFavorites;

		[global::MessagePack.KeyAttribute("userPenlights")]
		public UserPenlight[] userPenlights;

		

		

		[global::MessagePack.KeyAttribute("userReleaseConditions")]
		public UserReleaseCondition[] userReleaseConditions;

		[global::MessagePack.KeyAttribute("newReleaseConditions")]
		public UserReleaseCondition[] newReleaseConditions;

		[global::MessagePack.KeyAttribute("userPlatformInheritIos")]
		public UserPlatformInherit userPlatformInheritIos;

		[global::MessagePack.KeyAttribute("userPlatformInheritAndroid")]
		public UserPlatformInherit userPlatformInheritAndroid;

		[global::MessagePack.KeyAttribute("userInherit")]
		public UserInherit userInherit;

		[global::MessagePack.KeyAttribute("userEvents")]
		public UserEvent[] userEvents;

		[global::MessagePack.KeyAttribute("userEventItems")]
		public UserEventItem[] userEventItems;

		[global::MessagePack.KeyAttribute("userEventEpisodeStatuses")]
		public UserEventEpisodeStatus[] userEventEpisodeStatuses;

		[global::MessagePack.KeyAttribute("userEventExchanges")]
		public UserEventExchange[] userEventExchanges;

		[global::MessagePack.KeyAttribute("userEventBreakTime")]
		public UserEventBreakTime userEventBreakTime;

		

		

		

		[global::MessagePack.KeyAttribute("userAutoLive")]
		public UserAutoLive userAutoLive;

		[global::MessagePack.KeyAttribute("now")]
		public long now;

		[global::MessagePack.KeyAttribute("userArchiveEventEpisodeStatuses")]
		public UserArchiveEventEpisodeStatus[] userArchiveEventEpisodeStatuses;

		

		

		

		

		

		

		

		

		[global::MessagePack.KeyAttribute("userMusicAchievements")]
		public UserMusicAchievement[] userMusicAchievements;

		[global::MessagePack.KeyAttribute("userViewableAppeal")]
		public ViewableAppeal viewableAppeal;

		

		

		

		

		[global::MessagePack.KeyAttribute("userVirtualLiveTickets")]
		public UserStreamingLiveTicket[] userStreamingLiveTickets;

		[global::MessagePack.KeyAttribute("userUsedVirtualLiveTickets")]
		public UserUsedStreamingLiveTickets[] userUsedStreamingLiveTickets;

		[global::MessagePack.KeyAttribute("userVirtualLivePamphlets")]
		public UserVirtualLivePamphlet[] userVirtualLivePamphlets;

		[global::MessagePack.KeyAttribute("userUnprocessedOrders")]
		public UserUnprocessedOrder[] userUnprocessedOrders;

		

		

		

		

		[global::MessagePack.KeyAttribute("userBondsHonors")]
		public UserBondsHonor[] userBondsHonors;

		[global::MessagePack.KeyAttribute("userBondsHonorWords")]
		public UserBondsHonorWord[] userBondsHonorWords;

		[global::MessagePack.KeyAttribute("userHonorBackgrounds")]
		public global::Sekai.ApiData.UserHonorBackground[] userHonorBackgrounds;

		[global::MessagePack.KeyAttribute("userHonorWords")]
		public global::Sekai.ApiData.UserHonorWord[] userHonorWords;

		

		[global::MessagePack.KeyAttribute("userRankMatchSeasons")]
		public UserRankMatchSeason[] userRankMatchSeasons;

		

		

		[global::MessagePack.KeyAttribute("userActionSets")]
		public UserActionSet[] userActionSets;

		

		

		[global::MessagePack.KeyAttribute("userBlocks")]
		public UserBlockData[] userBlocks;

		

		[global::MessagePack.KeyAttribute("userMyLists")]
		public UserMusicMyList[] userMusicMyList;

		

		[global::MessagePack.KeyAttribute("userOfflineEvents")]
		public UserOfflineEvent[] userOfflineEvents;

		

		[global::MessagePack.KeyAttribute("userPaidVirtualLives")]
		public UserPaidVirtualLive userPaidVirtualLives;

		

		[global::MessagePack.KeyAttribute("userPaidVirtualLiveStatuses")]
		public UserPaidVirtualLiveStatus[] userPaidVirtualLiveStatuses;

		

		[global::MessagePack.KeyAttribute("userBookmarkedStories")]
		public UserBookmarkedStory[] userBookmarkedStories;

		[global::MessagePack.KeyAttribute("userEventArchiveCompleteReadRewards")]
		public UserEventArchiveCompleteReadReward[] userEventArchiveCompleteReadRewards;

		[global::MessagePack.KeyAttribute("userSerialCodeItems")]
		public global::Sekai.ApiData.UserSerialCodeItem[] userSerialCodeItems;

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		[global::MessagePack.KeyAttribute("userWorldBloomSupportDecks")]
		public global::Sekai.ApiData.UserWorldBloomSupportDeck[] userWorldBloomSupportDecks;

		[global::MessagePack.KeyAttribute("userWorldBlooms")]
		public global::Sekai.ApiData.UserWorldBloom[] userWorldBlooms;

		[global::MessagePack.KeyAttribute("userLiveCharacterArchiveVoice")]
		public global::Sekai.ApiData.UserLiveCharacterArchiveVoice userLiveCharacterArchiveVoice;

		

		[global::MessagePack.KeyAttribute("userPlatforms")]
		public global::System.Collections.Generic.List<global::Sekai.UserPlatforms> userPlatforms;

		

		

		[global::MessagePack.KeyAttribute("userPlayerFrames")]
		public global::Sekai.ApiData.UserPlayerFrame[] userPlayerFrames;

		

		

		

		[global::MessagePack.KeyAttribute("userVirtualLiveTransitionItems")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserVirtualLiveTransitionItem> userVirtualLiveTransitionItems;

		

		

		

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime ServerDateTime => TimeUtility.TimestampToDateTime(now);
	}
}
