using System;
using System.Collections.Generic;
using System.Linq;
using MessagePack;
using Sekai.ApiData;


using Sekai.Extensions;

using UnityEngine;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class CachedMaserDataAll
	{
		[global::MessagePack.KeyAttribute("gameCharacters")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacter> gameCharacters;

		[global::MessagePack.KeyAttribute("outsideCharacters")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterOutsideCharacter> outsideCharacters;

		[global::MessagePack.KeyAttribute("unitProfiles")]
		public global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitProfile> unitProfiles;

		[global::MessagePack.KeyAttribute("actionSets")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterActionSet> actionSets;

		[global::MessagePack.KeyAttribute("areas")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterArea> areas;

		[global::MessagePack.KeyAttribute("character2ds")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacter2D> character2ds;

		[global::MessagePack.KeyAttribute("cards")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCard> cards;

		[global::MessagePack.KeyAttribute("bonds")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBond>> bonds;

		[global::MessagePack.KeyAttribute("bondRewards")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsReward> bondRewards;

		[global::MessagePack.KeyAttribute("skills")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSkill> skills;

		[global::MessagePack.KeyAttribute("cardEpisodes")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCardEpisode> cardEpisodes;

		[global::MessagePack.KeyAttribute("cardRarities")]
		public global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::Sekai.MasterCardRarity> cardRarities;

		[global::MessagePack.KeyAttribute("cardSupplies")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardSupply> cardSupplies;

		[global::MessagePack.KeyAttribute("cardSupplyGroups")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardSupplyGroup> cardSupplyGroups;

		[global::MessagePack.KeyAttribute("musicAlls")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAll> musicAlls;

		[global::MessagePack.KeyAttribute("musicCollaborations")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicCollaboration> musicCollaborations;

		[global::MessagePack.KeyAttribute("musicDifficulties")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicDifficulty> musicDifficulties;

		[global::MessagePack.KeyAttribute("musicTags")]
		public global::System.Collections.Generic.Dictionary<global::Sekai.MusicTag, global::Sekai.MasterMusicTag[]> musicTags;

		[global::MessagePack.KeyAttribute("releaseConditions")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterReleaseCondition> releaseConditions;

		[global::MessagePack.KeyAttribute("playLevelScores")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterPlayLevelScore>> playLevelScores;

		[global::MessagePack.KeyAttribute("shops")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShop> shops;

		

		

		[global::MessagePack.KeyAttribute("areaItems")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaItem> areaItems;

		[global::MessagePack.KeyAttribute("areaItemLevels")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaItemLevel[]> areaItemLevels;

		[global::MessagePack.KeyAttribute("materials")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMaterial> materials;

		[global::MessagePack.KeyAttribute("ingamePlayLevels")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterIngamePlayLevels> ingamePlayLevels;

		

		

		[global::MessagePack.KeyAttribute("ingameCombos")]
		public global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, float>> ingameComboScoreFactors = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, float>>();

		[global::MessagePack.KeyAttribute("ingameCutins")]
		public global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterIngameCutins> ingameCutins;

		

		

		

		

		[global::MessagePack.KeyAttribute("practiceTickets")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPracticeTicket> practiceTickets;

		[global::MessagePack.KeyAttribute("skillPracticeTickets")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSkillPracticeTicket> skillPracticeTickets;

		[global::MessagePack.KeyAttribute("levels")]
		public global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLevel>> levels;

		[global::MessagePack.KeyAttribute("unitStoryEpisodeGroups")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterUnitStoryEpisodeGroup> unitStoryEpisodeGroups;

		[global::MessagePack.KeyAttribute("unitStories")]
		public global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitStory> unitStories;

		[global::MessagePack.KeyAttribute("specialStories")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSpecialStory> specialStories;

		[global::MessagePack.KeyAttribute("configs")]
		public global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterConfig> configs;

		[global::MessagePack.KeyAttribute("costume3ds")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3D> costume3ds;

		[global::MessagePack.KeyAttribute("costume3dModels")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DModel[]> costume3dModels;

		[global::MessagePack.KeyAttribute("costume3dModelNotAvailablePatterns")]
		public global::Sekai.ApiData.MasterCostume3dModelNotAvailablePattern[] costume3dModelNotAvailablePatterns;

		

		[global::MessagePack.KeyAttribute("defaultAccessoryCostume3dModels")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DModel> defaultAccessoryCostume3dModels;

		[global::MessagePack.KeyAttribute("defaultAccessoryCostume3dModelsByIdAndUnitType")]
		public global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::Sekai.MasterCostume3DModel> defaultAccessoryCostume3dModelsByIdAndUnitType;

		[global::MessagePack.KeyAttribute("cardCostume3ds")]
		public MasterCardCostume3D[] cardCostume3ds;

		[global::MessagePack.KeyAttribute("costume2ds")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCostume2d[]> costume2ds;

		

		[global::MessagePack.KeyAttribute("topics")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterTopic> topics;

		[global::MessagePack.KeyAttribute("ruleSlides")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRuleSlide> ruleSlides;

		[global::MessagePack.KeyAttribute("liveStages")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveStage> liveStages;

		

		[global::MessagePack.KeyAttribute("masterLessons")]
		public MasterMasterLesson[] masterLessons;

		[global::MessagePack.KeyAttribute("masterLessonTableByRarity")]
		public global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::System.Collections.Generic.List<global::Sekai.MasterMasterLesson>> masterLessonTableByRarity;

		[global::MessagePack.KeyAttribute("masterLessonRewards")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterMasterLessonReward>> masterLessonRewards;

		[global::MessagePack.KeyAttribute("cardSkillCosts")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCardSkillCost> cardSkillCosts;

		[global::MessagePack.KeyAttribute("cardExchangeResources")]
		public MasterCardExchangeResource[] cardExchangeResources;

		[global::MessagePack.KeyAttribute("materialExchanges")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMaterialExchange> materialExchanges;

		[global::MessagePack.KeyAttribute("jewelBehavior")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterJewelBehavior> jewelBehaviors;

		

		[global::MessagePack.KeyAttribute("googleAchievements")]
		public global::Sekai.ApiData.MasterGoogleAchievement[] googleAchievements;

		[global::MessagePack.KeyAttribute("stamps")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterStamp> stamps;

		[global::MessagePack.KeyAttribute("characterRanks")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterRank> characterRanks;

		[global::MessagePack.KeyAttribute("characterRankTableByCharacterId")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterCharacterRank>> characterRankTableByCharacterId;

		

		[global::MessagePack.KeyAttribute("musicVocals")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicVocal> musicVocals;

		[global::MessagePack.KeyAttribute("musicAchievements")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAchievement> musicAchievements;

		[global::MessagePack.KeyAttribute("musicDanceMembers")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicDanceMembers> musicDanceMembers;

		[global::MessagePack.KeyAttribute("systemLive2ds")]
		public global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterSystemLive2D>> systemLive2ds;

		[global::MessagePack.KeyAttribute("bondsLive2ds")]
		public global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterBondLive2d>> bondLive2ds;

		[global::MessagePack.KeyAttribute("bondsRankUpLive2ds")]
		public global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterBondRankUpLive2d>> bondRankUpLive2ds;

		

		

		

		

		

		

		

		

		

		[global::MessagePack.KeyAttribute("penlights")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPenlight> penlights;

		[global::MessagePack.KeyAttribute("penlightColors")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPenlightColor> penlightColors;

		[global::MessagePack.IgnoreMemberAttribute]
		private SnippetMasterResourceBoxCacheData _resourceBoxData;

		[global::MessagePack.KeyAttribute("areaPlaylists")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaPlaylist> areaPlaylists;

		[global::MessagePack.KeyAttribute("tip")]
		public MasterTip[] tips;

		

		

		[global::MessagePack.KeyAttribute("playerRankRewards")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPlayerRankReward> playerRankRewards;

		[global::MessagePack.KeyAttribute("characterProfiles")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterProfile> characterProfiles;

		[global::MessagePack.KeyAttribute("honors")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonor> honors;

		[global::MessagePack.KeyAttribute("honorGroups")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonorGroup> honorGroups;

		[global::MessagePack.KeyAttribute("challengeLives")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLive> challengeLives;

		[global::MessagePack.KeyAttribute("challengeLiveDecks")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveDeck>> challengeLiveDecks;

		[global::MessagePack.KeyAttribute("challengeLiveStages")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStage>> challengeLiveStages;

		[global::MessagePack.KeyAttribute("challengeLiveStageExs")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStageEx>> challengeLiveStageExs;

		[global::MessagePack.KeyAttribute("challengeLiveHighScoreRewards")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveHighScoreReward>> challengeLiveHighScoreRewards;

		[global::MessagePack.KeyAttribute("challengeLiveCharacters")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLiveCharacter> challengeLiveCharacters;

		[global::MessagePack.KeyAttribute("challengeLivePlayDayRewardPeriods")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLivePlayDayRewardPeriod> challengeLivePlayDayRewardPeriods;

		

		[global::MessagePack.KeyAttribute("virtualLiveCheerMessages")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveCheerMessage> virtualLiveCheerMessages;

		[global::MessagePack.KeyAttribute("virtualLiveCheerMessageDisplayLimits")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveCheerMessageDisplayLimit> virtualLiveCheerMessageDisplayLimits;

		

		[global::MessagePack.KeyAttribute("wordings")]
		public global::System.Collections.Generic.List<global::Sekai.MasterWording> wordings;

		[global::MessagePack.KeyAttribute("avatarAccessories")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarAccessory> avatarAccessories;

		[global::MessagePack.KeyAttribute("avatarCostumes")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarCostume> avatarCostumes;

		[global::MessagePack.KeyAttribute("avatarMotions")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarMotion> avatarMotions;

		[global::MessagePack.KeyAttribute("avatarSkinColors")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarSkinColor> avatarSkinColors;

		[global::MessagePack.KeyAttribute("avatarCoordinates")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarCoordinate> avatarCoordinates;

		[global::MessagePack.KeyAttribute("virtualShops")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualShop> virtualShops;

		

		[global::MessagePack.KeyAttribute("virtualItems")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualItem> virtualItems;

		[global::MessagePack.KeyAttribute("gameCharacterUnits")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, global::Sekai.MasterGameCharacterUnit>> gameCharacterUnits;

		[global::MessagePack.KeyAttribute("ngWordsArray")]
		public string[] ngWordsArray;

		[global::MessagePack.KeyAttribute("gameCharacterUnitById")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacterUnit> gameCharacterUnitById;

		[global::MessagePack.KeyAttribute("gameCharacterUnitsCorrespondenceTableForGameCharacterId")]
		public global::System.Collections.Generic.Dictionary<int, int> gameCharacterUnitsCorrespondenceTableForGameCharacterId;

		[global::MessagePack.KeyAttribute("gameCharacterUnitsCorrespondenceTableForUnitType")]
		public global::System.Collections.Generic.Dictionary<int, string> gameCharacterUnitsCorrespondenceTableForUnitType;

		[global::MessagePack.KeyAttribute("character3ds")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacter3D> character3ds;

		

		

		

		[global::MessagePack.KeyAttribute("billingProducts")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBiilingProduct> billingProducts;

		

		

		

		

		

		

		

		

		

		[global::MessagePack.KeyAttribute("facilities")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterFacility> facilities;

		

		[global::MessagePack.KeyAttribute("episodeCharacters")]
		public global::System.Collections.Generic.Dictionary<global::Sekai.StoryType, global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEpisodeCharacter>>> episodeCharacters;

		[global::MessagePack.KeyAttribute("episodeBackgroundMusics")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEpisodeBackgroundMusic> episodeBackgroundMusics;

		[global::MessagePack.KeyAttribute("episodeMusicVideoCostumes")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEpisodeMusicVideoCostume> episodeMusicVideoCostumes;

		[global::MessagePack.KeyAttribute("events")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEvent> events;

		[global::MessagePack.KeyAttribute("eventMusics")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventMusic>> eventMusics;

		

		

		

		

		

		

		[global::MessagePack.KeyAttribute("eventDeckBonuses")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventDeckBonus> eventDeckBonuses;

		[global::MessagePack.KeyAttribute("eventCorrespondenceTableForEventDeckBonuses")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventDeckBonus>> eventCorrespondenceTableForEventDeckBonuses;

		[global::MessagePack.KeyAttribute("eventShuffleUnitBonuses")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventShuffleUnitBonus> eventShuffleUnitBonuses;

		[global::MessagePack.KeyAttribute("eventCorrespondenceTableForEventShuffleUnitBonuses")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterEventShuffleUnitBonus>> eventCorrespondenceTableForEventShuffleUnitBonuses;

		[global::MessagePack.KeyAttribute("eventRarityBonusRates")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventRarityBonusRate> eventRarityBonusRates;

		[global::MessagePack.KeyAttribute("eventRarityBonusRateCorrespondenceTableForBonusRates")]
		public global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::System.Collections.Generic.List<global::Sekai.MasterEventRarityBonusRate>> eventRarityBonusRateCorrespondenceTableForBonusRates;

		[global::MessagePack.KeyAttribute("eventItems")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventItem> eventItems;

		[global::MessagePack.KeyAttribute("eventStories")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventStory> eventStories;

		[global::MessagePack.KeyAttribute("eventStoryEpisodes")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.EventStoryEpisode> eventStoryEpisodes;

		[global::MessagePack.KeyAttribute("eventExchangeSummaries")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventExchangeSummary> eventExchangeSummaries;

		[global::MessagePack.KeyAttribute("preliminaryTournaments")]
		public MasterPreliminaryTournament[] preliminaryTournaments;

		[global::MessagePack.KeyAttribute("materialExchangeSummaries")]
		public global::System.Collections.Generic.List<global::Sekai.MasterMaterialExchangeSummary> materialExchangeSummaries;

		[global::MessagePack.KeyAttribute("homeExchangeButtons")]
		public global::Sekai.ApiData.MasterHomeExchangeButton[] homeExchangeButtons;

		[global::MessagePack.KeyAttribute("eventStoryUnits")]
		public MasterEventStoryUnit[] eventStoryUnits;

		[global::MessagePack.KeyAttribute("eventCards")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventCard>> eventCards;

		[global::MessagePack.KeyAttribute("eventBreakTimes")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventBreakTime> eventBreakTimes;

		

		

		

		[global::MessagePack.KeyAttribute("appeals")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAppeal> appeals;

		[global::MessagePack.KeyAttribute("gameCharacterUnit3dMotions")]
		public global::System.Collections.Generic.List<global::Sekai.MasterGameCharacterUnit3DMotion> gameCharacterUnit3dMotions;

		[global::MessagePack.KeyAttribute("streamingLiveBgms")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterStreamingLiveBGM>> streamingLiveBGMs;

		

		

		

		

		

		

		

		

		

		

		[global::MessagePack.KeyAttribute("streamingLiveTickets")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterStreamingLiveTicket> streamingLiveTickets;

		[global::MessagePack.KeyAttribute("bondsHonorWords")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsHonorWord> bondsHonorWords;

		[global::MessagePack.KeyAttribute("honorBackgrounds")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterHonorBackground> honorBackgrounds;

		[global::MessagePack.KeyAttribute("honorWords")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterHonorWord> honorWords;

		

		

		

		

		

		

		[global::MessagePack.KeyAttribute("bondsHonors")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsHonor> bondsHonors;

		[global::MessagePack.KeyAttribute("specialSeasons")]
		public MasterSpecialSeason[] specialSeasons;

		[global::MessagePack.KeyAttribute("specialSeasonAreas")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterSpecialSeasonArea>> specialSeasonAreas;

		[global::MessagePack.KeyAttribute("virtualBoothShops")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterVirtualBoothShop>> virtualBoothShops;

		

		[global::MessagePack.KeyAttribute("clientConfigs")]
		public MasterClientConfig[] clientConfigs;

		[global::MessagePack.KeyAttribute("rankMatchPenalties")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchPenalty> rankMatchPenalty;

		[global::MessagePack.KeyAttribute("rankMatchPlacements")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchPlacement> rankMatchPlacement;

		[global::MessagePack.KeyAttribute("rankMatchBonusPointConditiones")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchBonusPointCondition> rankMatchBonusPointCondition;

		[global::MessagePack.KeyAttribute("rankMatchTiers")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchTier> rankMatchTier;

		[global::MessagePack.KeyAttribute("rankMatchGrades")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchGrade> rankMatchGrade;

		[global::MessagePack.KeyAttribute("rankMatchClasses")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchClass> rankMatchClass;

		[global::MessagePack.KeyAttribute("rankMatchSeasons")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeason> rankMatchSeason;

		[global::MessagePack.KeyAttribute("rankMatchTierBonusPoints")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchTierBonusPoint> rankMatchTierBonusPoints;

		[global::MessagePack.KeyAttribute("virtualLivePamphlets")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLivePamphlet> virtualLivePamphlets;

		[global::MessagePack.KeyAttribute("rankMatchSeasonTierMusicPlayLevels")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeasonTierMusicPlayLevels> rankMatchSeasonTierMusicPlayLevels;

		[global::MessagePack.KeyAttribute("musicAssetVariants")]
		public MasterMusicAssetVariant[] musicAssetVariants;

		[global::MessagePack.KeyAttribute("musicCategories")]
		public global::Sekai.ApiData.MasterMusicCategory[] musicCategories;

		[global::MessagePack.KeyAttribute("musicOriginals")]
		public MasterMusicOriginal[] musicOriginals;

		[global::MessagePack.KeyAttribute("limitedTitleScreens")]
		public MasterLimitedTitleScreen[] limitedTitleScreens;

		

		

		

		

		[global::MessagePack.KeyAttribute("paidVirtualLives")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPaidVirtualLive> paidVirtualLiveMap;

		[global::MessagePack.KeyAttribute("streamingLiveArchives")]
		public MasterStreamingLiveArchive[] streamingLiveArchives;

		

		[global::MessagePack.KeyAttribute("streamingLiveCategory")]
		public MasterStreamingLiveCategory[] streamingLiveCategory;

		

		[global::MessagePack.KeyAttribute("limitedTimeMusics")]
		public global::Sekai.ApiData.MasterLimitedTimeMusic[] limitedTimeMusics;

		

		[global::MessagePack.KeyAttribute("virtualItemRelations")]
		public MasterVirtualItemRelation[] virtualItemRelations;

		[global::MessagePack.KeyAttribute("virtualLiveCheerMessageRelations")]
		public MasterVirtualLiveCheerMessageRelation[] virtualLiveCheerMessageRelations;

		[global::MessagePack.KeyAttribute("worldBlooms")]
		public global::Sekai.ApiData.MasterWorldBloom[] worldBlooms;

		[global::MessagePack.KeyAttribute("another3dmvCutIns")]
		public MasterAnother3dmvCutIn[] another3dmvCutIns;

		[global::MessagePack.KeyAttribute("worldBloomSupportDeckBonuses")]
		public global::Sekai.ApiData.MasterWorldBloomSupportDeckBonus[] worldBloomSupportDeckBonuses;

		[global::MessagePack.KeyAttribute("cardExtras")]
		public MasterCardExtra[] cardExtras;

		[global::MessagePack.KeyAttribute("subGameCharacters")]
		public MasterSubGameCharacter[] subGameCharacters;

		[global::MessagePack.KeyAttribute("musicSoundTracks")]
		public global::Sekai.ApiData.MasterMusicSoundTrack[] musicSoundTracks;

		[global::MessagePack.KeyAttribute("musicSoundTrackCategories")]
		public global::Sekai.ApiData.MasterMusicSoundTrackCategory[] musicSoundTrackCategories;

		

		[global::MessagePack.KeyAttribute("characterArchiveVoices")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCharacterArchiveVoice> characterArchiveVoices;

		[global::MessagePack.KeyAttribute("characterArchiveVoiceTags")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCharacterArchiveVoiceTag> characterArchiveVoiceTags;

		

		

		[global::MessagePack.KeyAttribute("liveClearVoices")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterLiveClearVoice> liveClearVoices;

		[global::MessagePack.KeyAttribute("materialAutoExchangeVocals")]
		public MasterMaterialAutoExchangeMusicVocals[] materialAutoExchangeMusicVocals;

		[global::MessagePack.KeyAttribute("areaSpiritWorldTrees")]
		public MasterAreaSpiritWorldTree[] areaSpiritWorldTrees;

		[global::MessagePack.KeyAttribute("areaDecorations")]
		public global::Sekai.ApiData.MasterAreaDecoration[] areaDecorations;

		

		[global::MessagePack.KeyAttribute("serialCodeCampaigns")]
		public global::Sekai.ApiData.MasterSerialCodeCampaign[] serialCodeCampaigns;

		[global::MessagePack.KeyAttribute("serialCodeItems")]
		public global::Sekai.ApiData.MasterSerialCodeItem[] serialCodeItems;

		

		[global::MessagePack.KeyAttribute("subGameCharacterPenlightColors")]
		public global::Sekai.ApiData.MasterSubGameCharacterPenlightColor[] subGameCharacterPenlightColors;

		

		[global::MessagePack.KeyAttribute("worldBloomSupportDeckUnitEventLimitedBonuses")]
		public global::Sekai.ApiData.MasterWorldBloomSupportDeckUnitEventLimitedBonus[] worldBloomSupportDeckUnitEventLimitedBonuses;

		

		

		

		

		

		

		

		[global::MessagePack.KeyAttribute("playerFrames")]
		public global::Sekai.ApiData.MasterPlayerFrame[] playerFrames;

		[global::MessagePack.KeyAttribute("playerFrameGroups")]
		public global::Sekai.ApiData.MasterPlayerFrameGroup[] playerFrameGroups;

		[global::MessagePack.KeyAttribute("playerFrameParts")]
		public global::Sekai.ApiData.MasterPlayerFramePart[] playerFrameParts;

		[global::MessagePack.KeyAttribute("worldBloomCostume2ds")]
		public global::Sekai.ApiData.MasterWorldBloomCostume2d[] worldBloomCostume2ds;

		[global::MessagePack.KeyAttribute("oneTimeBehaviors")]
		public MasterOneTimeBehavior[] oneTimeBehaviors;

		[global::MessagePack.KeyAttribute("eventHonorBonuses")]
		public global::Sekai.ApiData.MasterEventHonorBonus[] eventHonorBonuses;

		[global::MessagePack.KeyAttribute("eventSkillScoreUpLimits")]
		public global::Sekai.ApiData.MasterEventSkillScoreUpLimit[] eventSkillScoreUpLimits;

		[global::MessagePack.KeyAttribute("eventCardBonusLimits")]
		public global::Sekai.ApiData.MasterEventCardBonusLimit[] eventCardBonusLimits;

		

		[global::MessagePack.KeyAttribute("eventTotalPowerLimits")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventTotalPowerLimit> eventTotalPowerLimits;

		[global::MessagePack.KeyAttribute("virtualLiveGroups")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterVirtualLiveGroup> virtualLiveGroups;

		[global::MessagePack.KeyAttribute("virtualLiveTransitionItems")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterVirtualLiveTransitionItem> virtualLiveTransitionItems;

		[global::MessagePack.KeyAttribute("collaborationModes")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCollaborationMode> collaborationModes;

		

		

		

		

		

		[global::MessagePack.IgnoreMemberAttribute]
		private string snippetCachePath = string.Empty;

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		[global::MessagePack.KeyAttribute("penlightUnits")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterPenlightUnit> penlightUnits;

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		[global::MessagePack.IgnoreMemberAttribute]
		public SnippetMasterResourceBoxCacheData ResourceBoxData
		{
			get
			{
				SnippetMasterResourceBoxCacheData resourceBoxData = _resourceBoxData;
				if (resourceBoxData == null)
				{
					_resourceBoxData = SnippetMasterCacheUtility.LoadFromStorage<SnippetMasterResourceBoxCacheData>(snippetCachePath);
					resourceBoxData = _resourceBoxData;
					if (resourceBoxData != null)
					{
						return resourceBoxData;
					}
					_resourceBoxData = new SnippetMasterResourceBoxCacheData();
					resourceBoxData = _resourceBoxData;
				}
				return resourceBoxData;
			}
		}

		

		public CachedMaserDataAll()
		{
		}

		public CachedMaserDataAll(SuiteMaster masterDataAll, string snippetCachePath)
		{
			float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
			this.snippetCachePath = snippetCachePath;
			Create(masterDataAll);
			_ = global::UnityEngine.Time.realtimeSinceStartup;
		}

		public void SetSnippetCachePath(string snippetCachePath)
		{
			this.snippetCachePath = snippetCachePath;
		}

		public void DisposeSnippetCache()
		{
			_resourceBoxData?.Dispose();
			_resourceBoxData = null;
			
			
			
			
			
			
			
			
			
			
			global::System.GC.Collect(0, global::System.GCCollectionMode.Optimized, blocking: true, compacting: true);
		}

		public void Create(SuiteMaster masterDataAll)
		{
			gameCharacters = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacter>();
			MasterGameCharacter[] array = masterDataAll.gameCharacters;
			if (array != null && array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					MasterGameCharacter masterGameCharacter = array[(nint)num];
					gameCharacters.Add(masterGameCharacter.id, masterGameCharacter);
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			outsideCharacters = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterOutsideCharacter>();
			MasterOutsideCharacter[] array2 = masterDataAll.outsideCharacters;
			if (array2 != null && array2.Length >= 1)
			{
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					MasterOutsideCharacter masterOutsideCharacter = array2[(nint)num3];
					outsideCharacters.Add(masterOutsideCharacter.id, masterOutsideCharacter);
					if (num4 + 1 >= array2.Length)
					{
						break;
					}
					num3++;
					num4++;
				}
			}
			unitProfiles = new global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitProfile>();
			MasterUnitProfile[] array3 = masterDataAll.unitProfiles;
			if (array3 != null && array3.Length >= 1)
			{
				long num5 = 0L;
				int num6 = 0;
				while (true)
				{
					MasterUnitProfile masterUnitProfile = array3[(nint)num5];
					unitProfiles.Add(masterUnitProfile.unit, masterUnitProfile);
					if (num6 + 1 >= array3.Length)
					{
						break;
					}
					num5++;
					num6++;
				}
			}
			actionSets = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterActionSet>();
			MasterActionSet[] array4 = masterDataAll.actionSets;
			if (array4 != null && array4.Length >= 1)
			{
				long num7 = 0L;
				int num8 = 0;
				while (true)
				{
					MasterActionSet masterActionSet = array4[(nint)num7];
					actionSets.Add(masterActionSet.id, masterActionSet);
					if (num8 + 1 >= array4.Length)
					{
						break;
					}
					num7++;
					num8++;
				}
			}
			areas = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterArea>();
			MasterArea[] array5 = masterDataAll.areas;
			if (array5 != null && array5.Length >= 1)
			{
				long num9 = 0L;
				int num10 = 0;
				while (true)
				{
					MasterArea masterArea = array5[(nint)num9];
					areas.Add(masterArea.id, masterArea);
					if (num10 + 1 >= array5.Length)
					{
						break;
					}
					num9++;
					num10++;
				}
			}
			character2ds = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacter2D>();
			MasterCharacter2D[] array6 = masterDataAll.character2ds;
			if (array6 != null && array6.Length >= 1)
			{
				long num11 = 0L;
				int num12 = 0;
				while (true)
				{
					MasterCharacter2D masterCharacter2D = array6[(nint)num11];
					character2ds.Add(masterCharacter2D.id, masterCharacter2D);
					if (num12 + 1 >= array6.Length)
					{
						break;
					}
					num11++;
					num12++;
				}
			}
			cards = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCard>();
			MasterCard[] array7 = masterDataAll.cards;
			if (array7 != null && array7.Length >= 1)
			{
				long num13 = 0L;
				int num14 = 0;
				while (true)
				{
					MasterCard masterCard = array7[(nint)num13];
					cards.Add(masterCard.id, masterCard);
					if (num14 + 1 >= array7.Length)
					{
						break;
					}
					num13++;
					num14++;
				}
			}
			bonds = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBond>>();
			MasterBond[] array8 = masterDataAll.bonds;
			if (array8 != null && array8.Length >= 1)
			{
				long num15 = 0L;
				int num16 = 0;
				while (true)
				{
					MasterBond masterBond = array8[(nint)num15];
					if (!bonds.ContainsKey(masterBond.characterId1))
					{
						bonds[masterBond.characterId1] = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBond>();
					}
					bonds[masterBond.characterId1][masterBond.characterId2] = masterBond;
					if (num16 + 1 >= array8.Length)
					{
						break;
					}
					num15++;
					num16++;
				}
			}
			bondRewards = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsReward>();
			MasterBondsReward[] bondsRewards = masterDataAll.bondsRewards;
			if (bondsRewards != null && bondsRewards.Length >= 1)
			{
				long num17 = 0L;
				int num18 = 0;
				while (true)
				{
					MasterBondsReward masterBondsReward = bondsRewards[(nint)num17];
					bondRewards.Add(masterBondsReward.id, masterBondsReward);
					if (num18 + 1 >= bondsRewards.Length)
					{
						break;
					}
					num17++;
					num18++;
				}
			}
			skills = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSkill>();
			MasterSkill[] array9 = masterDataAll.skills;
			if (array9 != null && array9.Length >= 1)
			{
				long num19 = 0L;
				int num20 = 0;
				while (true)
				{
					MasterSkill masterSkill = array9[(nint)num19];
					skills.Add(masterSkill.id, masterSkill);
					if (num20 + 1 >= array9.Length)
					{
						break;
					}
					num19++;
					num20++;
				}
			}
			cardEpisodes = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCardEpisode>();
			MasterCardEpisode[] array10 = masterDataAll.cardEpisodes;
			if (array10 != null && array10.Length >= 1)
			{
				long num21 = 0L;
				int num22 = 0;
				while (true)
				{
					MasterCardEpisode masterCardEpisode = array10[(nint)num21];
					cardEpisodes.Add(masterCardEpisode.id, masterCardEpisode);
					if (num22 + 1 >= array10.Length)
					{
						break;
					}
					num21++;
					num22++;
				}
			}
			cardRarities = new global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::Sekai.MasterCardRarity>();
			MasterCardRarity[] array11 = masterDataAll.cardRarities;
			if (array11 != null && array11.Length >= 1)
			{
				long num23 = 0L;
				int num24 = 0;
				while (true)
				{
					MasterCardRarity masterCardRarity = array11[(nint)num23];
					cardRarities.Add(masterCardRarity.Type, masterCardRarity);
					if (num24 + 1 >= array11.Length)
					{
						break;
					}
					num23++;
					num24++;
				}
			}
			cardSupplies = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardSupply>();
			global::Sekai.ApiData.MasterCardSupply[] array12 = masterDataAll.cardSupplies;
			if (array12 != null && array12.Length >= 1)
			{
				long num25 = 0L;
				int num26 = 0;
				while (true)
				{
					global::Sekai.ApiData.MasterCardSupply masterCardSupply = array12[(nint)num25];
					cardSupplies.Add(masterCardSupply.id, masterCardSupply);
					if (num26 + 1 >= array12.Length)
					{
						break;
					}
					num25++;
					num26++;
				}
			}
			cardSupplyGroups = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardSupplyGroup>();
			global::Sekai.ApiData.MasterCardSupplyGroup[] array13 = masterDataAll.cardSupplyGroups;
			if (array13 != null && array13.Length >= 1)
			{
				long num27 = 0L;
				int num28 = 0;
				while (true)
				{
					global::Sekai.ApiData.MasterCardSupplyGroup masterCardSupplyGroup = array13[(nint)num27];
					cardSupplyGroups.Add(masterCardSupplyGroup.id, masterCardSupplyGroup);
					if (num28 + 1 >= array13.Length)
					{
						break;
					}
					num27++;
					num28++;
				}
			}
			musicTags = new global::System.Collections.Generic.Dictionary<global::Sekai.MusicTag, global::Sekai.MasterMusicTag[]>();
			if (masterDataAll.musicTags != null)
			{
				global::System.Collections.Generic.Dictionary<global::Sekai.MusicTag, global::System.Collections.Generic.List<global::Sekai.MasterMusicTag>> dictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.MusicTag, global::System.Collections.Generic.List<global::Sekai.MasterMusicTag>>();
				MasterMusicTag[] array14 = masterDataAll.musicTags;
				if (array14.Length >= 1)
				{
					long num29 = 0L;
					int num30 = 0;
					while (true)
					{
						MasterMusicTag masterMusicTag = array14[(nint)num29];
						if (dictionary.ContainsKey(masterMusicTag.MusicTag))
						{
							dictionary[masterMusicTag.MusicTag].Add(masterMusicTag);
						}
						else
						{
							global::System.Collections.Generic.List<global::Sekai.MasterMusicTag> list = new global::System.Collections.Generic.List<global::Sekai.MasterMusicTag>();
							list.Add(masterMusicTag);
							dictionary.Add(masterMusicTag.MusicTag, list);
						}
						if (num30 + 1 >= array14.Length)
						{
							break;
						}
						num29 = (uint)(num30 + 1);
						num30++;
					}
				}
				foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.MusicTag, global::System.Collections.Generic.List<global::Sekai.MasterMusicTag>> item in dictionary)
				{
					musicTags.Add(value: item.Value.ToArray(), key: item.Key);
				}
			}
			musicAlls = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAll>();
			MasterMusic[] musics = masterDataAll.musics;
			if (musics != null && musics.Length >= 1)
			{
				long num31 = 0L;
				while (true)
				{
					if ((uint)num31 >= (uint)musics.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					MasterMusic masterMusic = musics[(nint)num31];
					MasterMusicAll masterMusicAll = new MasterMusicAll();
					MasterMusic masterMusic2 = masterMusic;
					int id = masterMusic2.id;
					masterMusicAll.music = masterMusic2;
					masterMusicAll.id = id;
					masterMusicAll.musicArtist = masterDataAll.musicArtists?.FirstOrDefault((MasterMusicArtist x) =>
					{
						MasterMusic masterMusic7 = masterMusic;
						return x.id == masterMusic7.creatorArtistId;
					});
					if (masterDataAll.musicDifficulties != null)
					{
						global::System.Collections.Generic.List<global::Sekai.MasterMusicDifficulty> list2 = new global::System.Collections.Generic.List<global::Sekai.MasterMusicDifficulty>();
						MasterMusicDifficulty[] array15 = masterDataAll.musicDifficulties;
						if (array15.Length >= 1)
						{
							long num32 = 0L;
							int num33 = 0;
							while (true)
							{
								MasterMusicDifficulty masterMusicDifficulty = array15[(nint)num32];
								MasterMusic masterMusic3 = masterMusic;
								if (masterMusicDifficulty.musicId == masterMusic3.id)
								{
									list2.Add(masterMusicDifficulty);
								}
								if (num33 + 1 >= array15.Length)
								{
									break;
								}
								num32 = (uint)(num33 + 1);
								num33++;
							}
						}
						masterMusicAll.musicDifficulties = list2.ToArray();
					}
					if (masterDataAll.musicVocals != null)
					{
						global::System.Collections.Generic.List<global::Sekai.MasterMusicVocal> list3 = new global::System.Collections.Generic.List<global::Sekai.MasterMusicVocal>();
						MasterMusicVocal[] array16 = masterDataAll.musicVocals;
						if (array16.Length >= 1)
						{
							long num34 = 0L;
							int num35 = 0;
							while (true)
							{
								MasterMusicVocal masterMusicVocal = array16[(nint)num34];
								MasterMusic masterMusic4 = masterMusic;
								if (masterMusicVocal.musicId == masterMusic4.id)
								{
									list3.Add(masterMusicVocal);
								}
								if (num35 + 1 >= array16.Length)
								{
									break;
								}
								num34 = (uint)(num35 + 1);
								num35++;
							}
						}
						masterMusicAll.musicVocals = list3.ToArray();
					}
					if (masterDataAll.musicAchievements != null)
					{
						global::System.Collections.Generic.List<global::Sekai.MasterMusicAchievement> list4 = new global::System.Collections.Generic.List<global::Sekai.MasterMusicAchievement>();
						MasterMusicAchievement[] array17 = masterDataAll.musicAchievements;
						int num36 = array17.Length;
						if (num36 >= 1)
						{
							long num37 = 0L;
							uint num38 = (uint)num36;
							while (true)
							{
								if ((uint)num37 >= num38)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if (list4 == null)
								{
									throw new global::System.NullReferenceException();
								}
								list4.Add(array17[(nint)num37]);
								int num39 = array17.Length;
								if (num37 + 1L >= num39)
								{
									break;
								}
								num37++;
								num38 = (uint)num39;
							}
						}
						masterMusicAll.musicAchievements = list4.ToArray();
					}
					if (masterDataAll.musicVideoCharacters != null)
					{
						masterMusicAll.musicVideoCharacters = new global::System.Collections.Generic.List<global::Sekai.MasterMusicVideoCharacter>();
						MasterMusicVideoCharacter[] musicVideoCharacters = masterDataAll.musicVideoCharacters;
						if (musicVideoCharacters.Length >= 1)
						{
							long num40 = 0L;
							int num41 = 0;
							while (true)
							{
								MasterMusicVideoCharacter masterMusicVideoCharacter = musicVideoCharacters[(nint)num40];
								MasterMusic masterMusic5 = masterMusic;
								if (masterMusicVideoCharacter.musicId == masterMusic5.id)
								{
									masterMusicAll.musicVideoCharacters.Add(masterMusicVideoCharacter);
								}
								if (num41 + 1 >= musicVideoCharacters.Length)
								{
									break;
								}
								num40 = (uint)(num41 + 1);
								num41++;
							}
						}
					}
					if (!masterDataAll.limitedTimeMusics.IsNullOrEmpty())
					{
						masterMusicAll.isLimitedTimeMusic = masterDataAll.limitedTimeMusics.Any((global::Sekai.ApiData.MasterLimitedTimeMusic x) =>
						{
							MasterMusic masterMusic7 = masterMusic;
							return x.musicId == masterMusic7.id;
						});
					}
					MasterMusic masterMusic6 = masterMusic;
					musicAlls.Add(masterMusic6.id, masterMusicAll);
					if (num31 + 1L >= musics.Length)
					{
						break;
					}
					num31++;
				}
			}
			musicCollaborations = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicCollaboration>();
			MasterMusicCollaboration[] array18 = masterDataAll.musicCollaborations;
			if (array18 != null && array18.Length >= 1)
			{
				long num42 = 0L;
				int num43 = 0;
				while (true)
				{
					MasterMusicCollaboration masterMusicCollaboration = array18[(nint)num42];
					musicCollaborations.Add(masterMusicCollaboration.id, masterMusicCollaboration);
					if (num43 + 1 >= array18.Length)
					{
						break;
					}
					num42++;
					num43++;
				}
			}
			musicDifficulties = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicDifficulty>();
			MasterMusicDifficulty[] array19 = masterDataAll.musicDifficulties;
			if (array19 != null && array19.Length >= 1)
			{
				long num44 = 0L;
				int num45 = 0;
				while (true)
				{
					MasterMusicDifficulty masterMusicDifficulty2 = array19[(nint)num44];
					musicDifficulties.Add(masterMusicDifficulty2.id, masterMusicDifficulty2);
					if (num45 + 1 >= array19.Length)
					{
						break;
					}
					num44++;
					num45++;
				}
			}
			releaseConditions = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterReleaseCondition>();
			MasterReleaseCondition[] array20 = masterDataAll.releaseConditions;
			if (array20 != null && array20.Length >= 1)
			{
				long num46 = 0L;
				int num47 = 0;
				while (true)
				{
					MasterReleaseCondition masterReleaseCondition = array20[(nint)num46];
					releaseConditions.Add(masterReleaseCondition.id, masterReleaseCondition);
					if (num47 + 1 >= array20.Length)
					{
						break;
					}
					num46++;
					num47++;
				}
			}
			playLevelScores = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterPlayLevelScore>>();
			MasterPlayLevelScore[] array21 = masterDataAll.playLevelScores;
			if (array21 != null && array21.Length >= 1)
			{
				long num48 = 0L;
				int num49 = 0;
				while (true)
				{
					MasterPlayLevelScore masterPlayLevelScore = array21[(nint)num48];
					if (!playLevelScores.ContainsKey(masterPlayLevelScore.playLevel))
					{
						playLevelScores.Add(masterPlayLevelScore.playLevel, new global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterPlayLevelScore>());
					}
					playLevelScores[masterPlayLevelScore.playLevel].Add(masterPlayLevelScore.liveType, masterPlayLevelScore);
					if (num49 + 1 >= array21.Length)
					{
						break;
					}
					num48++;
					num49++;
				}
			}
			shops = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShop>();
			MasterShop[] array22 = masterDataAll.shops;
			if (array22 != null && array22.Length >= 1)
			{
				long num50 = 0L;
				int num51 = 0;
				while (true)
				{
					MasterShop masterShop = array22[(nint)num50];
					shops.Add(masterShop.id, masterShop);
					if (num51 + 1 >= array22.Length)
					{
						break;
					}
					num50++;
					num51++;
				}
			}
			
			
			
			MasterCostume3DShopItem[] costume3dShopItems = masterDataAll.costume3dShopItems;
			if (costume3dShopItems != null)
			{
				int num54 = costume3dShopItems.Length;
				if (num54 >= 1)
				{
					int num55 = 0;
					long num56 = 0L;
					while (true)
					{
						if ((uint)num55 >= (uint)num54)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						
						MasterCostume3DShopItem masterCostume3DShopItem = costume3dShopItems[(nint)num56];
						
						num54 = costume3dShopItems.Length;
						if (num55 + 1 >= num54)
						{
							break;
						}
						num55++;
						num56++;
					}
				}
			}
			
			areaItems = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaItem>();
			MasterAreaItem[] array24 = masterDataAll.areaItems;
			if (array24 != null && array24.Length >= 1)
			{
				long num57 = 0L;
				int num58 = 0;
				while (true)
				{
					MasterAreaItem masterAreaItem = array24[(nint)num57];
					areaItems.Add(masterAreaItem.id, masterAreaItem);
					if (num58 + 1 >= array24.Length)
					{
						break;
					}
					num57++;
					num58++;
				}
			}
			areaItemLevels = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaItemLevel[]>();
			if (masterDataAll.areaItemLevels != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterAreaItemLevel>> dictionary3 = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterAreaItemLevel>>();
				MasterAreaItemLevel[] array25 = masterDataAll.areaItemLevels;
				if (array25.Length >= 1)
				{
					long num59 = 0L;
					int num60 = 0;
					while (true)
					{
						MasterAreaItemLevel masterAreaItemLevel = array25[(nint)num59];
						if (!dictionary3.ContainsKey(masterAreaItemLevel.areaItemId))
						{
							dictionary3.Add(masterAreaItemLevel.areaItemId, new global::System.Collections.Generic.List<global::Sekai.MasterAreaItemLevel>());
						}
						dictionary3[masterAreaItemLevel.areaItemId].Add(masterAreaItemLevel);
						if (num60 + 1 >= array25.Length)
						{
							break;
						}
						num59 = (uint)(num60 + 1);
						num60++;
					}
				}
				foreach (global::System.Collections.Generic.KeyValuePair<int, global::System.Collections.Generic.List<global::Sekai.MasterAreaItemLevel>> item3 in dictionary3)
				{
					areaItemLevels.Add(value: item3.Value.ToArray(), key: item3.Key);
				}
			}
			materials = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMaterial>();
			if (masterDataAll.materialExchangeSummaries != null)
			{
				MasterMaterial[] array26 = masterDataAll.materials;
				if (array26.Length >= 1)
				{
					long num61 = 0L;
					int num62 = 0;
					while (true)
					{
						MasterMaterial masterMaterial = array26[(nint)num61];
						materials.Add(masterMaterial.id, masterMaterial);
						if (num62 + 1 >= array26.Length)
						{
							break;
						}
						num61 = (uint)(num62 + 1);
						num62++;
					}
				}
			}
			ingamePlayLevels = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterIngamePlayLevels>();
			MasterIngamePlayLevels[] array27 = masterDataAll.ingamePlayLevels;
			if (array27 != null && array27.Length >= 1)
			{
				long num63 = 0L;
				int num64 = 0;
				while (true)
				{
					MasterIngamePlayLevels masterIngamePlayLevels = array27[(nint)num63];
					ingamePlayLevels.Add(masterIngamePlayLevels.playLevel, masterIngamePlayLevels);
					if (num64 + 1 >= array27.Length)
					{
						break;
					}
					num63++;
					num64++;
				}
			}
			
			
			
			
			
			
			ingameComboScoreFactors = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, float>>();
			
			
			ingameCutins = new global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterIngameCutins>();
			MasterIngameCutins[] array30 = masterDataAll.ingameCutins;
			if (array30 != null && array30.Length >= 1)
			{
				long num71 = 0L;
				int num72 = 0;
				while (true)
				{
					MasterIngameCutins masterIngameCutins = array30[(nint)num71];
					ingameCutins.Add(masterIngameCutins.musicDifficulty, masterIngameCutins);
					if (num72 + 1 >= array30.Length)
					{
						break;
					}
					num71++;
					num72++;
				}
			}
			
			MasterIngameCutinCharacters[] ingameCutinCharacters = masterDataAll.ingameCutinCharacters;
			if (ingameCutinCharacters != null)
			{
				int num73 = ingameCutinCharacters.Length;
				if (num73 >= 1)
				{
					int num74 = 0;
					long num75 = 0L;
					while (true)
					{
						if ((uint)num74 >= (uint)num73)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						
						MasterIngameCutinCharacters masterIngameCutinCharacters = ingameCutinCharacters[(nint)num75];
						
						num73 = ingameCutinCharacters.Length;
						if (num74 + 1 >= num73)
						{
							break;
						}
						num74++;
						num75++;
					}
				}
			}
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			practiceTickets = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPracticeTicket>();
			MasterPracticeTicket[] array33 = masterDataAll.practiceTickets;
			if (array33 != null && array33.Length >= 1)
			{
				long num113 = 0L;
				int num114 = 0;
				while (true)
				{
					MasterPracticeTicket masterPracticeTicket = array33[(nint)num113];
					practiceTickets.Add(masterPracticeTicket.id, masterPracticeTicket);
					if (num114 + 1 >= array33.Length)
					{
						break;
					}
					num113++;
					num114++;
				}
			}
			skillPracticeTickets = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSkillPracticeTicket>();
			MasterSkillPracticeTicket[] array34 = masterDataAll.skillPracticeTickets;
			if (array34 != null && array34.Length >= 1)
			{
				long num115 = 0L;
				int num116 = 0;
				while (true)
				{
					MasterSkillPracticeTicket masterSkillPracticeTicket = array34[(nint)num115];
					skillPracticeTickets.Add(masterSkillPracticeTicket.id, masterSkillPracticeTicket);
					if (num116 + 1 >= array34.Length)
					{
						break;
					}
					num115++;
					num116++;
				}
			}
			levels = new global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLevel>>();
			MasterLevel[] array35 = masterDataAll.levels;
			if (array35 != null && array35.Length >= 1)
			{
				long num117 = 0L;
				int num118 = 0;
				while (true)
				{
					MasterLevel masterLevel = array35[(nint)num117];
					if (!levels.ContainsKey(masterLevel.levelType))
					{
						global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLevel> value = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLevel>();
						levels.Add(masterLevel.levelType, value);
					}
					if (!levels[masterLevel.levelType].ContainsKey(masterLevel.level))
					{
						levels[masterLevel.levelType].Add(masterLevel.level, masterLevel);
					}
					if (num118 + 1 >= array35.Length)
					{
						break;
					}
					num117++;
					num118++;
				}
			}
			unitStoryEpisodeGroups = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterUnitStoryEpisodeGroup>();
			MasterUnitStoryEpisodeGroup[] array36 = masterDataAll.unitStoryEpisodeGroups;
			if (array36 != null && array36.Length >= 1)
			{
				long num119 = 0L;
				int num120 = 0;
				while (true)
				{
					MasterUnitStoryEpisodeGroup masterUnitStoryEpisodeGroup = array36[(nint)num119];
					unitStoryEpisodeGroups.Add(masterUnitStoryEpisodeGroup.id, masterUnitStoryEpisodeGroup);
					if (num120 + 1 >= array36.Length)
					{
						break;
					}
					num119++;
					num120++;
				}
			}
			unitStories = new global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitStory>();
			MasterUnitStory[] array37 = masterDataAll.unitStories;
			if (array37 != null && array37.Length >= 1)
			{
				long num121 = 0L;
				int num122 = 0;
				while (true)
				{
					MasterUnitStory masterUnitStory = array37[(nint)num121];
					int unitStoryEpisodeGroupId = masterUnitStory.GetUnitStoryEpisodeGroupId();
					global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterUnitStoryEpisodeGroup> dictionary4 = unitStoryEpisodeGroups;
					unitStories.Add(dictionary4.Values.First((MasterUnitStoryEpisodeGroup group) => group.id == unitStoryEpisodeGroupId).unit, masterUnitStory);
					if (num122 + 1 >= array37.Length)
					{
						break;
					}
					num121++;
					num122++;
				}
			}
			specialStories = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSpecialStory>();
			MasterSpecialStory[] array38 = masterDataAll.specialStories;
			if (array38 != null && array38.Length >= 1)
			{
				long num123 = 0L;
				int num124 = 0;
				while (true)
				{
					MasterSpecialStory masterSpecialStory = array38[(nint)num123];
					specialStories.Add(masterSpecialStory.id, masterSpecialStory);
					if (num124 + 1 >= array38.Length)
					{
						break;
					}
					num123++;
					num124++;
				}
			}
			configs = new global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterConfig>();
			MasterConfig[] array39 = masterDataAll.configs;
			if (array39 != null && array39.Length >= 1)
			{
				long num125 = 0L;
				int num126 = 0;
				while (true)
				{
					MasterConfig masterConfig = array39[(nint)num125];
					configs.Add(masterConfig.configKey, masterConfig);
					if (num126 + 1 >= array39.Length)
					{
						break;
					}
					num125++;
					num126++;
				}
			}
			costume3ds = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3D>();
			MasterCostume3D[] array40 = masterDataAll.costume3ds;
			if (array40 != null && array40.Length >= 1)
			{
				long num127 = 0L;
				int num128 = 0;
				while (true)
				{
					MasterCostume3D masterCostume3D = array40[(nint)num127];
					costume3ds.Add(masterCostume3D.id, masterCostume3D);
					if (num128 + 1 >= array40.Length)
					{
						break;
					}
					num127++;
					num128++;
				}
			}
			defaultAccessoryCostume3dModels = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DModel>();
			defaultAccessoryCostume3dModelsByIdAndUnitType = new global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::Sekai.MasterCostume3DModel>();
			costume3dModels = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DModel[]>();
			if (masterDataAll.costume3dModels != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterCostume3DModel>> dictionary5 = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterCostume3DModel>>();
				MasterCostume3DModel[] array41 = masterDataAll.costume3dModels;
				if (array41.Length >= 1)
				{
					int num129 = 0;
					global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType> keyValuePair3 = default;
					long num130 = 0L;
					while (true)
					{
						MasterCostume3DModel masterCostume3DModel = array41[(nint)num130];
						if (!dictionary5.ContainsKey(masterCostume3DModel.costume3dId))
						{
							dictionary5.Add(masterCostume3DModel.costume3dId, new global::System.Collections.Generic.List<global::Sekai.MasterCostume3DModel>());
						}
						dictionary5[masterCostume3DModel.costume3dId].Add(masterCostume3DModel);
						int characterId = costume3ds[masterCostume3DModel.costume3dId].characterId;
						if (string.IsNullOrEmpty(masterCostume3DModel.assetbundleName) && !defaultAccessoryCostume3dModels.ContainsKey(characterId))
						{
							defaultAccessoryCostume3dModels.Add(characterId, masterCostume3DModel);
						}
						keyValuePair3 = new global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>(characterId, masterCostume3DModel.Unit);
						if (string.IsNullOrEmpty(masterCostume3DModel.assetbundleName) && !defaultAccessoryCostume3dModelsByIdAndUnitType.ContainsKey(keyValuePair3))
						{
							defaultAccessoryCostume3dModelsByIdAndUnitType.Add(keyValuePair3, masterCostume3DModel);
						}
						if (num129 + 1 >= array41.Length)
						{
							break;
						}
						num130 = (uint)(num129 + 1);
						num129++;
					}
				}
				foreach (global::System.Collections.Generic.KeyValuePair<int, global::System.Collections.Generic.List<global::Sekai.MasterCostume3DModel>> item4 in dictionary5)
				{
					costume3dModels.Add(value: item4.Value.ToArray(), key: item4.Key);
				}
			}
			costume3dModelNotAvailablePatterns = masterDataAll.costume3dModelNotAvailablePatterns;
			
			global::Sekai.ApiData.MasterCostume3dModelDefaultHair[] costume3dModelDefaultHairs = masterDataAll.costume3dModelDefaultHairs;
			if (costume3dModelDefaultHairs != null)
			{
				
			}
			
			cardCostume3ds = masterDataAll.cardCostume3ds;
			costume2ds = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCostume2d[]>();
			if (masterDataAll.costume2ds != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterCostume2d>> dictionary6 = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterCostume2d>>();
				global::Sekai.ApiData.MasterCostume2d[] array42 = masterDataAll.costume2ds;
				if (array42.Length >= 1)
				{
					long num131 = 0L;
					int num132 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterCostume2d masterCostume2d = array42[(nint)num131];
						if (!dictionary6.ContainsKey(masterCostume2d.character2dId))
						{
							dictionary6.Add(masterCostume2d.character2dId, new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterCostume2d>());
						}
						dictionary6[masterCostume2d.character2dId].Add(masterCostume2d);
						if (num132 + 1 >= array42.Length)
						{
							break;
						}
						num131 = (uint)(num132 + 1);
						num132++;
					}
				}
				foreach (global::System.Collections.Generic.KeyValuePair<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterCostume2d>> item5 in dictionary6)
				{
					costume2ds.Add(value: item5.Value.ToArray(), key: item5.Key);
				}
			}
			
			
			
			liveStages = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveStage>();
			MasterLiveStage[] array44 = masterDataAll.liveStages;
			if (array44 != null && array44.Length >= 1)
			{
				long num135 = 0L;
				int num136 = 0;
				while (true)
				{
					MasterLiveStage masterLiveStage = array44[(nint)num135];
					liveStages.Add(masterLiveStage.id, masterLiveStage);
					if (num136 + 1 >= array44.Length)
					{
						break;
					}
					num135++;
					num136++;
				}
			}
			topics = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterTopic>();
			MasterTopic[] array45 = masterDataAll.topics;
			if (array45 != null && array45.Length >= 1)
			{
				long num137 = 0L;
				int num138 = 0;
				while (true)
				{
					MasterTopic masterTopic = array45[(nint)num137];
					topics.Add(masterTopic.id, masterTopic);
					if (num138 + 1 >= array45.Length)
					{
						break;
					}
					num137++;
					num138++;
				}
			}
			ruleSlides = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRuleSlide>();
			MasterRuleSlide[] array46 = masterDataAll.ruleSlides;
			if (array46 != null && array46.Length >= 1)
			{
				long num139 = 0L;
				int num140 = 0;
				while (true)
				{
					MasterRuleSlide masterRuleSlide = array46[(nint)num139];
					ruleSlides.Add(masterRuleSlide.id, masterRuleSlide);
					if (num140 + 1 >= array46.Length)
					{
						break;
					}
					num139++;
					num140++;
				}
			}
			
			
			
			MasterMasterLesson[] array48 = masterDataAll.masterLessons;
			if (array48 != null)
			{
				masterLessons = array48;
				masterLessonTableByRarity = new global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::System.Collections.Generic.List<global::Sekai.MasterMasterLesson>>();
				MasterMasterLesson[] array49 = masterLessons;
				int num143 = 4;
				long num144 = 4L;
				global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::System.Collections.Generic.List<global::Sekai.MasterMasterLesson>> dictionary7;
				while (true)
				{
					int num145 = array49.Length;
					dictionary7 = masterLessonTableByRarity;
					if (num143 + -4 >= num145)
					{
						break;
					}
					if ((uint)(num143 + -4) >= (uint)num145)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (!dictionary7.ContainsKey(array49[(nint)(num144 + -4L)].CardRarityType))
					{
						MasterMasterLesson[] array50 = masterLessons;
						if ((uint)(num143 + -4) >= (uint)array50.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						MasterMasterLesson masterMasterLesson = array50[(nint)(num144 + -4L)];
						masterLessonTableByRarity.Add(masterMasterLesson.CardRarityType, new global::System.Collections.Generic.List<global::Sekai.MasterMasterLesson>());
					}
					MasterMasterLesson[] array51 = masterLessons;
					if ((uint)(num143 + -4) >= (uint)array51.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					MasterMasterLesson masterMasterLesson2 = array51[(nint)(num144 + -4L)];
					global::System.Collections.Generic.List<global::Sekai.MasterMasterLesson> list7 = masterLessonTableByRarity[masterMasterLesson2.CardRarityType];
					MasterMasterLesson[] array52 = masterLessons;
					if ((uint)(num143 + -4) >= (uint)array52.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (list7 == null)
					{
						throw new global::System.NullReferenceException();
					}
					list7.Add(array52[(nint)(num144 + -4L)]);
					array49 = masterLessons;
					num143++;
					num144++;
				}
				foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.CardRarityType, global::System.Collections.Generic.List<global::Sekai.MasterMasterLesson>> item6 in dictionary7)
				{
					global::System.Comparison<global::Sekai.MasterMasterLesson> comparison = (MasterMasterLesson a, MasterMasterLesson b) => a.masterRank - b.masterRank;
					item6.Value.Sort(comparison);
				}
			}
			masterLessonRewards = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterMasterLessonReward>>();
			MasterMasterLessonReward[] array53 = masterDataAll.masterLessonRewards;
			if (array53.Length >= 1)
			{
				long num146 = 0L;
				int num147 = 0;
				while (true)
				{
					MasterMasterLessonReward masterMasterLessonReward = array53[(nint)num146];
					if (!masterLessonRewards.ContainsKey(masterMasterLessonReward.cardId))
					{
						masterLessonRewards.Add(masterMasterLessonReward.cardId, new global::System.Collections.Generic.List<global::Sekai.MasterMasterLessonReward>());
					}
					masterLessonRewards[masterMasterLessonReward.cardId].Add(masterMasterLessonReward);
					if (num147 + 1 >= array53.Length)
					{
						break;
					}
					num146 = (uint)(num147 + 1);
					num147++;
				}
			}
			cardSkillCosts = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCardSkillCost>();
			MasterCardSkillCost[] array54 = masterDataAll.cardSkillCosts;
			if (array54 != null && array54.Length >= 1)
			{
				long num148 = 0L;
				int num149 = 0;
				while (true)
				{
					MasterCardSkillCost masterCardSkillCost = array54[(nint)num148];
					cardSkillCosts.Add(masterCardSkillCost.id, masterCardSkillCost);
					if (num149 + 1 >= array54.Length)
					{
						break;
					}
					num148++;
					num149++;
				}
			}
			MasterCardExchangeResource[] array55 = masterDataAll.cardExchangeResources;
			if (array55 != null)
			{
				cardExchangeResources = array55;
			}
			materialExchanges = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMaterialExchange>();
			global::System.Collections.Generic.List<global::Sekai.MasterMaterialExchangeSummary> list8 = masterDataAll.materialExchangeSummaries;
			if (list8 != null)
			{
				foreach (MasterMaterialExchangeSummary item7 in list8)
				{
					global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMaterialExchange> list9 = item7.MaterialExchanges;
					if (list9 == null)
					{
						continue;
					}
					foreach (global::Sekai.ApiData.MasterMaterialExchange item8 in list9)
					{
						materialExchanges.Add(item8.id, item8);
					}
				}
			}
			jewelBehaviors = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterJewelBehavior>();
			MasterJewelBehavior[] array56 = masterDataAll.jewelBehaviors;
			if (array56 != null && array56.Length >= 1)
			{
				long num150 = 0L;
				int num151 = 0;
				while (true)
				{
					MasterJewelBehavior masterJewelBehavior = array56[(nint)num150];
					jewelBehaviors.Add(masterJewelBehavior.id, masterJewelBehavior);
					if (num151 + 1 >= array56.Length)
					{
						break;
					}
					num150++;
					num151++;
				}
			}
			
			
			
			googleAchievements = masterDataAll.googleAchievements;
			stamps = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterStamp>();
			MasterStamp[] array58 = masterDataAll.stamps;
			if (array58 != null && array58.Length >= 1)
			{
				long num154 = 0L;
				int num155 = 0;
				while (true)
				{
					MasterStamp masterStamp = array58[(nint)num154];
					stamps.Add(masterStamp.id, masterStamp);
					if (num155 + 1 >= array58.Length)
					{
						break;
					}
					num154++;
					num155++;
				}
			}
			characterRanks = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterRank>();
			characterRankTableByCharacterId = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterCharacterRank>>();
			MasterCharacterRank[] array59 = masterDataAll.characterRanks;
			if (array59 != null && array59.Length >= 1)
			{
				long num156 = 0L;
				int num157 = 0;
				while (true)
				{
					MasterCharacterRank masterCharacterRank = array59[(nint)num156];
					characterRanks.Add(masterCharacterRank.id, masterCharacterRank);
					if (!characterRankTableByCharacterId.ContainsKey(masterCharacterRank.characterId))
					{
						characterRankTableByCharacterId.Add(masterCharacterRank.characterId, new global::System.Collections.Generic.List<global::Sekai.MasterCharacterRank>());
					}
					characterRankTableByCharacterId[masterCharacterRank.characterId].Add(masterCharacterRank);
					if (num157 + 1 >= array59.Length)
					{
						break;
					}
					num156++;
					num157++;
				}
			}
			
			
			
			musicVocals = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicVocal>();
			MasterMusicVocal[] array61 = masterDataAll.musicVocals;
			if (array61 != null && array61.Length >= 1)
			{
				long num160 = 0L;
				int num161 = 0;
				while (true)
				{
					MasterMusicVocal masterMusicVocal2 = array61[(nint)num160];
					musicVocals.Add(masterMusicVocal2.id, masterMusicVocal2);
					if (num161 + 1 >= array61.Length)
					{
						break;
					}
					num160++;
					num161++;
				}
			}
			musicAchievements = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAchievement>();
			MasterMusicAchievement[] array62 = masterDataAll.musicAchievements;
			if (array62 != null && array62.Length >= 1)
			{
				long num162 = 0L;
				int num163 = 0;
				while (true)
				{
					MasterMusicAchievement masterMusicAchievement = array62[(nint)num162];
					musicAchievements.Add(masterMusicAchievement.id, masterMusicAchievement);
					if (num163 + 1 >= array62.Length)
					{
						break;
					}
					num162++;
					num163++;
				}
			}
			musicDanceMembers = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicDanceMembers>();
			MasterMusicDanceMembers[] array63 = masterDataAll.musicDanceMembers;
			if (array63 != null && array63.Length >= 1)
			{
				long num164 = 0L;
				int num165 = 0;
				while (true)
				{
					MasterMusicDanceMembers masterMusicDanceMembers = array63[(nint)num164];
					musicDanceMembers.Add(masterMusicDanceMembers.id, masterMusicDanceMembers);
					if (num165 + 1 >= array63.Length)
					{
						break;
					}
					num164++;
					num165++;
				}
			}
			MasterSystemLive2D[] array64 = masterDataAll.systemLive2ds;
			if (array64 != null)
			{
				systemLive2ds = new global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterSystemLive2D>>(array64.Length);
				MasterSystemLive2D[] array65 = masterDataAll.systemLive2ds;
				if (array65.Length >= 1)
				{
					int num166 = 0;
					global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType> keyValuePair4 = default;
					long num167 = 0L;
					while (true)
					{
						MasterSystemLive2D masterSystemLive2D = array65[(nint)num167];
						keyValuePair4 = new global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>(masterSystemLive2D.characterId, masterSystemLive2D.UnitType);
						if (systemLive2ds.ContainsKey(keyValuePair4))
						{
							systemLive2ds[keyValuePair4].Add(masterSystemLive2D);
						}
						else
						{
							global::System.Collections.Generic.List<global::Sekai.MasterSystemLive2D> list10 = new global::System.Collections.Generic.List<global::Sekai.MasterSystemLive2D>();
							list10.Add(masterSystemLive2D);
							systemLive2ds.Add(keyValuePair4, list10);
						}
						if (num166 + 1 >= array65.Length)
						{
							break;
						}
						num167 = (uint)(num166 + 1);
						num166++;
					}
				}
			}
			bondLive2ds = new global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterBondLive2d>>();
			MasterBondLive2d[] array66 = masterDataAll.bondLive2ds;
			if (array66 != null && array66.Length >= 1)
			{
				int num168 = 0;
				global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType> keyValuePair5 = default;
				long num169 = 0L;
				while (true)
				{
					MasterBondLive2d masterBondLive2d = array66[(nint)num169];
					keyValuePair5 = new global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>(masterBondLive2d.characterId, masterBondLive2d.UnitType);
					if (bondLive2ds.ContainsKey(keyValuePair5))
					{
						bondLive2ds[keyValuePair5].Add(masterBondLive2d);
					}
					else
					{
						global::System.Collections.Generic.List<global::Sekai.MasterBondLive2d> list11 = new global::System.Collections.Generic.List<global::Sekai.MasterBondLive2d>();
						list11.Add(masterBondLive2d);
						bondLive2ds.Add(keyValuePair5, list11);
					}
					if (num168 + 1 >= array66.Length)
					{
						break;
					}
					num169++;
					num168++;
				}
			}
			bondRankUpLive2ds = new global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterBondRankUpLive2d>>();
			MasterBondRankUpLive2d[] array67 = masterDataAll.bondRankUpLive2ds;
			if (array67 != null && array67.Length >= 1)
			{
				int num170 = 0;
				global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType> keyValuePair6 = default;
				long num171 = 0L;
				while (true)
				{
					MasterBondRankUpLive2d masterBondRankUpLive2d = array67[(nint)num171];
					keyValuePair6 = new global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>(masterBondRankUpLive2d.characterId, masterBondRankUpLive2d.UnitType);
					if (bondRankUpLive2ds.ContainsKey(keyValuePair6))
					{
						bondRankUpLive2ds[keyValuePair6].Add(masterBondRankUpLive2d);
					}
					else
					{
						global::System.Collections.Generic.List<global::Sekai.MasterBondRankUpLive2d> list12 = new global::System.Collections.Generic.List<global::Sekai.MasterBondRankUpLive2d>();
						list12.Add(masterBondRankUpLive2d);
						bondRankUpLive2ds.Add(keyValuePair6, list12);
					}
					if (num170 + 1 >= array67.Length)
					{
						break;
					}
					num171++;
					num170++;
				}
			}
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			if (masterDataAll.resourceBoxes != null)
			{
				SnippetMasterResourceBoxCacheData snippetMasterResourceBoxCacheData = new SnippetMasterResourceBoxCacheData();
				MasterResourceBox[] resourceBoxes = masterDataAll.resourceBoxes;
				int num192 = resourceBoxes.Length;
				if (num192 >= 1)
				{
					int num193 = 0;
					long num194 = 0L;
					while (true)
					{
						if ((uint)num193 >= (uint)num192)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (snippetMasterResourceBoxCacheData == null)
						{
							throw new global::System.NullReferenceException();
						}
						MasterResourceBox masterResourceBox = resourceBoxes[(nint)num194];
						if (snippetMasterResourceBoxCacheData.resourceBoxes.ContainsKey(masterResourceBox.resourceBoxPurpose))
						{
							snippetMasterResourceBoxCacheData.resourceBoxes[masterResourceBox.resourceBoxPurpose][masterResourceBox.id] = masterResourceBox;
						}
						else
						{
							global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterResourceBox> dictionary8 = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterResourceBox>();
							dictionary8.Add(masterResourceBox.id, masterResourceBox);
							snippetMasterResourceBoxCacheData.resourceBoxes[masterResourceBox.resourceBoxPurpose] = dictionary8;
						}
						num192 = resourceBoxes.Length;
						if (num193 + 1 >= num192)
						{
							break;
						}
						num194 = (uint)(num193 + 1);
						num193++;
					}
				}
				SnippetMasterCacheUtility.SaveToStorage(snippetMasterResourceBoxCacheData, snippetCachePath);
			}
			areaPlaylists = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaPlaylist>();
			MasterAreaPlaylist[] array77 = masterDataAll.areaPlaylists;
			if (array77 != null && array77.Length >= 1)
			{
				long num195 = 0L;
				int num196 = 0;
				while (true)
				{
					MasterAreaPlaylist masterAreaPlaylist = array77[(nint)num195];
					areaPlaylists.Add(masterAreaPlaylist.id, masterAreaPlaylist);
					if (num196 + 1 >= array77.Length)
					{
						break;
					}
					num195++;
					num196++;
				}
			}
			penlights = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPenlight>();
			MasterPenlight[] array78 = masterDataAll.penlights;
			if (array78 != null && array78.Length >= 1)
			{
				long num197 = 0L;
				int num198 = 0;
				while (true)
				{
					MasterPenlight masterPenlight = array78[(nint)num197];
					penlights.Add(masterPenlight.id, masterPenlight);
					if (num198 + 1 >= array78.Length)
					{
						break;
					}
					num197++;
					num198++;
				}
			}
			penlightColors = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPenlightColor>();
			MasterPenlightColor[] array79 = masterDataAll.penlightColors;
			if (array79 != null && array79.Length >= 1)
			{
				long num199 = 0L;
				int num200 = 0;
				while (true)
				{
					MasterPenlightColor masterPenlightColor = array79[(nint)num199];
					penlightColors.Add(masterPenlightColor.id, masterPenlightColor);
					if (num200 + 1 >= array79.Length)
					{
						break;
					}
					num199++;
					num200++;
				}
			}
			if (masterDataAll.areaPlaylists != null)
			{
				tips = masterDataAll.tips;
			}
			
			
			
			
			
			
			playerRankRewards = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPlayerRankReward>();
			MasterPlayerRankReward[] array82 = masterDataAll.playerRankRewards;
			if (array82 != null && array82.Length >= 1)
			{
				long num205 = 0L;
				int num206 = 0;
				while (true)
				{
					MasterPlayerRankReward masterPlayerRankReward = array82[(nint)num205];
					playerRankRewards.Add(masterPlayerRankReward.id, masterPlayerRankReward);
					if (num206 + 1 >= array82.Length)
					{
						break;
					}
					num205++;
					num206++;
				}
			}
			characterProfiles = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterProfile>();
			MasterCharacterProfile[] array83 = masterDataAll.characterProfiles;
			if (array83 != null && array83.Length >= 1)
			{
				long num207 = 0L;
				int num208 = 0;
				while (true)
				{
					MasterCharacterProfile masterCharacterProfile = array83[(nint)num207];
					characterProfiles.Add(masterCharacterProfile.characterId, masterCharacterProfile);
					if (num208 + 1 >= array83.Length)
					{
						break;
					}
					num207++;
					num208++;
				}
			}
			honors = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonor>();
			MasterHonor[] array84 = masterDataAll.honors;
			if (array84 != null && array84.Length >= 1)
			{
				long num209 = 0L;
				int num210 = 0;
				while (true)
				{
					MasterHonor masterHonor = array84[(nint)num209];
					honors.Add(masterHonor.id, masterHonor);
					if (num210 + 1 >= array84.Length)
					{
						break;
					}
					num209++;
					num210++;
				}
			}
			honorGroups = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonorGroup>();
			MasterHonorGroup[] array85 = masterDataAll.honorGroups;
			if (array85 != null && array85.Length >= 1)
			{
				long num211 = 0L;
				int num212 = 0;
				while (true)
				{
					MasterHonorGroup masterHonorGroup = array85[(nint)num211];
					honorGroups.Add(masterHonorGroup.id, masterHonorGroup);
					if (num212 + 1 >= array85.Length)
					{
						break;
					}
					num211++;
					num212++;
				}
			}
			challengeLives = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLive>();
			MasterChallengeLive[] array86 = masterDataAll.challengeLives;
			if (array86 != null && array86.Length >= 1)
			{
				long num213 = 0L;
				int num214 = 0;
				while (true)
				{
					MasterChallengeLive masterChallengeLive = array86[(nint)num213];
					challengeLives.Add(masterChallengeLive.id, masterChallengeLive);
					if (num214 + 1 >= array86.Length)
					{
						break;
					}
					num213++;
					num214++;
				}
			}
			challengeLiveDecks = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveDeck>>();
			if (masterDataAll.challengeLives != null)
			{
				MasterChallengeLiveDeck[] array87 = masterDataAll.challengeLiveDecks;
				if (array87.Length >= 1)
				{
					long num215 = 0L;
					int num216 = 0;
					while (true)
					{
						MasterChallengeLiveDeck masterChallengeLiveDeck = array87[(nint)num215];
						if (!challengeLiveDecks.ContainsKey(masterChallengeLiveDeck.characterId))
						{
							challengeLiveDecks.Add(masterChallengeLiveDeck.characterId, new global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveDeck>());
						}
						challengeLiveDecks[masterChallengeLiveDeck.characterId].Add(masterChallengeLiveDeck);
						if (num216 + 1 >= array87.Length)
						{
							break;
						}
						num215 = (uint)(num216 + 1);
						num216++;
					}
				}
			}
			challengeLiveStages = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStage>>();
			MasterChallengeLiveStage[] array88 = masterDataAll.challengeLiveStages;
			if (array88 != null && array88.Length >= 1)
			{
				long num217 = 0L;
				int num218 = 0;
				while (true)
				{
					MasterChallengeLiveStage masterChallengeLiveStage = array88[(nint)num217];
					if (!challengeLiveStages.ContainsKey(masterChallengeLiveStage.characterId))
					{
						challengeLiveStages.Add(masterChallengeLiveStage.characterId, new global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStage>());
					}
					challengeLiveStages[masterChallengeLiveStage.characterId].Add(masterChallengeLiveStage);
					if (num218 + 1 >= array88.Length)
					{
						break;
					}
					num217++;
					num218++;
				}
			}
			challengeLiveStageExs = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStageEx>>();
			MasterChallengeLiveStageEx[] array89 = masterDataAll.challengeLiveStageExs;
			if (array89 != null && array89.Length >= 1)
			{
				long num219 = 0L;
				int num220 = 0;
				while (true)
				{
					MasterChallengeLiveStageEx masterChallengeLiveStageEx = array89[(nint)num219];
					if (!challengeLiveStageExs.ContainsKey(masterChallengeLiveStageEx.characterId))
					{
						challengeLiveStageExs.Add(masterChallengeLiveStageEx.characterId, new global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStageEx>());
					}
					challengeLiveStageExs[masterChallengeLiveStageEx.characterId].Add(masterChallengeLiveStageEx);
					if (num220 + 1 >= array89.Length)
					{
						break;
					}
					num219++;
					num220++;
				}
			}
			challengeLiveHighScoreRewards = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveHighScoreReward>>();
			MasterChallengeLiveHighScoreReward[] array90 = masterDataAll.challengeLiveHighScoreRewards;
			if (array90 != null && array90.Length >= 1)
			{
				long num221 = 0L;
				int num222 = 0;
				while (true)
				{
					MasterChallengeLiveHighScoreReward masterChallengeLiveHighScoreReward = array90[(nint)num221];
					if (!challengeLiveHighScoreRewards.ContainsKey(masterChallengeLiveHighScoreReward.characterId))
					{
						challengeLiveHighScoreRewards.Add(masterChallengeLiveHighScoreReward.characterId, new global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveHighScoreReward>());
					}
					challengeLiveHighScoreRewards[masterChallengeLiveHighScoreReward.characterId].Add(masterChallengeLiveHighScoreReward);
					if (num222 + 1 >= array90.Length)
					{
						break;
					}
					num221++;
					num222++;
				}
			}
			challengeLiveCharacters = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLiveCharacter>();
			MasterChallengeLiveCharacter[] array91 = masterDataAll.challengeLiveCharacters;
			if (array91 != null && array91.Length >= 1)
			{
				long num223 = 0L;
				int num224 = 0;
				while (true)
				{
					MasterChallengeLiveCharacter masterChallengeLiveCharacter = array91[(nint)num223];
					challengeLiveCharacters.Add(masterChallengeLiveCharacter.characterId, masterChallengeLiveCharacter);
					if (num224 + 1 >= array91.Length)
					{
						break;
					}
					num223++;
					num224++;
				}
			}
			challengeLivePlayDayRewardPeriods = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLivePlayDayRewardPeriod>();
			MasterChallengeLivePlayDayRewardPeriod[] array92 = masterDataAll.challengeLivePlayDayRewardPeriods;
			if (array92 != null && array92.Length >= 1)
			{
				long num225 = 0L;
				int num226 = 0;
				while (true)
				{
					MasterChallengeLivePlayDayRewardPeriod masterChallengeLivePlayDayRewardPeriod = array92[(nint)num225];
					challengeLivePlayDayRewardPeriods.Add(masterChallengeLivePlayDayRewardPeriod.id, masterChallengeLivePlayDayRewardPeriod);
					if (num226 + 1 >= array92.Length)
					{
						break;
					}
					num225++;
					num226++;
				}
			}
			
			MasterVirtualLive[] virtualLives = masterDataAll.virtualLives;
			if (virtualLives != null)
			{
				int num227 = virtualLives.Length;
				if (num227 >= 1)
				{
					int num228 = 0;
					long num229 = 0L;
					while (true)
					{
						if ((uint)num228 >= (uint)num227)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						
						MasterVirtualLive masterVirtualLive = virtualLives[(nint)num229];
						
						MasterVirtualLiveSchedule[] virtualLiveSchedules = masterVirtualLive.virtualLiveSchedules;
						if (virtualLiveSchedules.Length >= 1)
						{
							long num230 = 0L;
							int num231 = 0;
							while (true)
							{
								MasterVirtualLiveSchedule masterVirtualLiveSchedule = virtualLiveSchedules[(nint)num230];
								
								if (num231 + 1 >= virtualLiveSchedules.Length)
								{
									break;
								}
								num230 = (uint)(num231 + 1);
								num231++;
							}
						}
						
						
						num227 = virtualLives.Length;
						if (num228 + 1 >= num227)
						{
							break;
						}
						num229 = (uint)(num228 + 1);
						num228++;
					}
				}
			}
			
			virtualLiveCheerMessages = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveCheerMessage>();
			MasterVirtualLiveCheerMessage[] array93 = masterDataAll.virtualLiveCheerMessages;
			if (array93 != null && array93.Length >= 1)
			{
				long num234 = 0L;
				int num235 = 0;
				while (true)
				{
					MasterVirtualLiveCheerMessage masterVirtualLiveCheerMessage = array93[(nint)num234];
					virtualLiveCheerMessages.Add(masterVirtualLiveCheerMessage.id, masterVirtualLiveCheerMessage);
					if (num235 + 1 >= array93.Length)
					{
						break;
					}
					num234++;
					num235++;
				}
			}
			virtualLiveCheerMessageDisplayLimits = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveCheerMessageDisplayLimit>();
			MasterVirtualLiveCheerMessageDisplayLimit[] array94 = masterDataAll.virtualLiveCheerMessageDisplayLimits;
			if (array94 != null && array94.Length >= 1)
			{
				long num236 = 0L;
				int num237 = 0;
				while (true)
				{
					MasterVirtualLiveCheerMessageDisplayLimit masterVirtualLiveCheerMessageDisplayLimit = array94[(nint)num236];
					virtualLiveCheerMessageDisplayLimits.Add(masterVirtualLiveCheerMessageDisplayLimit.id, masterVirtualLiveCheerMessageDisplayLimit);
					if (num237 + 1 >= array94.Length)
					{
						break;
					}
					num236++;
					num237++;
				}
			}
			
			
			
			avatarCostumes = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarCostume>();
			MasterAvatarCostume[] array96 = masterDataAll.avatarCostumes;
			if (array96 != null && array96.Length >= 1)
			{
				long num240 = 0L;
				int num241 = 0;
				while (true)
				{
					MasterAvatarCostume masterAvatarCostume = array96[(nint)num240];
					avatarCostumes[masterAvatarCostume.id] = masterAvatarCostume;
					if (num241 + 1 >= array96.Length)
					{
						break;
					}
					num240++;
					num241++;
				}
			}
			avatarAccessories = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarAccessory>();
			MasterAvatarAccessory[] array97 = masterDataAll.avatarAccessories;
			if (array97 != null && array97.Length >= 1)
			{
				long num242 = 0L;
				int num243 = 0;
				while (true)
				{
					MasterAvatarAccessory masterAvatarAccessory = array97[(nint)num242];
					avatarAccessories[masterAvatarAccessory.id] = masterAvatarAccessory;
					if (num243 + 1 >= array97.Length)
					{
						break;
					}
					num242++;
					num243++;
				}
			}
			avatarMotions = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarMotion>();
			MasterAvatarMotion[] array98 = masterDataAll.avatarMotions;
			if (array98 != null && array98.Length >= 1)
			{
				long num244 = 0L;
				int num245 = 0;
				while (true)
				{
					MasterAvatarMotion masterAvatarMotion = array98[(nint)num244];
					avatarMotions[masterAvatarMotion.id] = masterAvatarMotion;
					if (num245 + 1 >= array98.Length)
					{
						break;
					}
					num244++;
					num245++;
				}
			}
			avatarSkinColors = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarSkinColor>();
			MasterAvatarSkinColor[] array99 = masterDataAll.avatarSkinColors;
			if (array99 != null && array99.Length >= 1)
			{
				long num246 = 0L;
				int num247 = 0;
				while (true)
				{
					MasterAvatarSkinColor masterAvatarSkinColor = array99[(nint)num246];
					avatarSkinColors[masterAvatarSkinColor.id] = masterAvatarSkinColor;
					if (num247 + 1 >= array99.Length)
					{
						break;
					}
					num246++;
					num247++;
				}
			}
			avatarCoordinates = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarCoordinate>();
			MasterAvatarCoordinate[] array100 = masterDataAll.avatarCoordinates;
			if (array100 != null && array100.Length >= 1)
			{
				long num248 = 0L;
				int num249 = 0;
				while (true)
				{
					MasterAvatarCoordinate masterAvatarCoordinate = array100[(nint)num248];
					avatarCoordinates[masterAvatarCoordinate.id] = masterAvatarCoordinate;
					if (num249 + 1 >= array100.Length)
					{
						break;
					}
					num248++;
					num249++;
				}
			}
			virtualShops = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualShop>();
			MasterVirtualShop[] array101 = masterDataAll.virtualShops;
			if (array101 != null && array101.Length >= 1)
			{
				long num250 = 0L;
				int num251 = 0;
				while (true)
				{
					MasterVirtualShop masterVirtualShop = array101[(nint)num250];
					virtualShops[masterVirtualShop.id] = masterVirtualShop;
					if (num251 + 1 >= array101.Length)
					{
						break;
					}
					num250++;
					num251++;
				}
			}
			
			MasterVirtualShop[] array102 = masterDataAll.virtualShops;
			if (array102 != null && array102.Length >= 1)
			{
				long num252 = 0L;
				int num253 = 0;
				while (true)
				{
					
					
					if (num253 + 1 >= array102.Length)
					{
						break;
					}
					num252 = (uint)(num253 + 1);
					num253++;
				}
			}
			virtualItems = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualItem>();
			MasterVirtualItem[] array104 = masterDataAll.virtualItems;
			if (array104 != null && array104.Length >= 1)
			{
				long num256 = 0L;
				int num257 = 0;
				while (true)
				{
					MasterVirtualItem masterVirtualItem = array104[(nint)num256];
					virtualItems[masterVirtualItem.id] = masterVirtualItem;
					if (num257 + 1 >= array104.Length)
					{
						break;
					}
					num256++;
					num257++;
				}
			}
			gameCharacterUnits = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, global::Sekai.MasterGameCharacterUnit>>();
			gameCharacterUnitsCorrespondenceTableForGameCharacterId = new global::System.Collections.Generic.Dictionary<int, int>();
			gameCharacterUnitsCorrespondenceTableForUnitType = new global::System.Collections.Generic.Dictionary<int, string>();
			MasterGameCharacterUnit[] array105 = masterDataAll.gameCharacterUnits;
			if (array105 != null && array105.Length >= 1)
			{
				long num258 = 0L;
				int num259 = 0;
				while (true)
				{
					MasterGameCharacterUnit masterGameCharacterUnit = array105[(nint)num258];
					if (!gameCharacterUnits.ContainsKey(masterGameCharacterUnit.gameCharacterId))
					{
						gameCharacterUnits.Add(masterGameCharacterUnit.gameCharacterId, new global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, global::Sekai.MasterGameCharacterUnit>());
					}
					gameCharacterUnits[masterGameCharacterUnit.gameCharacterId][masterGameCharacterUnit.UnitType] = masterGameCharacterUnit;
					gameCharacterUnitsCorrespondenceTableForGameCharacterId[masterGameCharacterUnit.id] = masterGameCharacterUnit.gameCharacterId;
					global::System.Collections.Generic.Dictionary<int, string> dictionary9 = gameCharacterUnitsCorrespondenceTableForUnitType;
					string unit = masterGameCharacterUnit.unit;
					dictionary9[masterGameCharacterUnit.id] = unit;
					if (num259 + 1 >= array105.Length)
					{
						break;
					}
					num258++;
					num259++;
				}
			}
			gameCharacterUnitById = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacterUnit>();
			MasterGameCharacterUnit[] array106 = masterDataAll.gameCharacterUnits;
			if (array106 != null && array106.Length >= 1)
			{
				long num260 = 0L;
				int num261 = 0;
				while (true)
				{
					MasterGameCharacterUnit masterGameCharacterUnit2 = array106[(nint)num260];
					gameCharacterUnitById[masterGameCharacterUnit2.id] = masterGameCharacterUnit2;
					if (num261 + 1 >= array106.Length)
					{
						break;
					}
					num260++;
					num261++;
				}
			}
			wordings = new global::System.Collections.Generic.List<global::Sekai.MasterWording>();
			MasterWording[] array107 = masterDataAll.wordings;
			if (array107 != null)
			{
				int num262 = array107.Length;
				if (num262 >= 1)
				{
					long num263 = 0L;
					uint num264 = (uint)num262;
					while (true)
					{
						if ((uint)num263 >= num264)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::System.Collections.Generic.List<global::Sekai.MasterWording> list13 = wordings;
						if (list13 == null)
						{
							throw new global::System.NullReferenceException();
						}
						list13.Add(array107[(nint)num263]);
						int num265 = array107.Length;
						if (num263 + 1L >= num265)
						{
							break;
						}
						num263++;
						num264 = (uint)num265;
					}
				}
			}
			MasterNGWord[] ngWords = masterDataAll.ngWords;
			if (ngWords != null)
			{
				ngWordsArray = new string[ngWords.Length];
				MasterNGWord[] ngWords2 = masterDataAll.ngWords;
				int num266 = 0;
				long num267 = 0L;
				while (true)
				{
					int num268 = ngWords2.Length;
					if (num266 >= num268)
					{
						break;
					}
					if ((uint)num266 >= (uint)num268)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					MasterNGWord masterNGWord = ngWords2[(nint)num267];
					if (masterNGWord == null)
					{
						throw new global::System.NullReferenceException();
					}
					string[] array108 = ngWordsArray;
					if ((uint)num266 >= (uint)array108.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array108[(nint)num267] = masterNGWord.word;
					ngWords2 = masterDataAll.ngWords;
					num266++;
					num267++;
				}
			}
			else
			{
				ngWordsArray = new string[0];
			}
			character3ds = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacter3D>();
			MasterCharacter3D[] array109 = masterDataAll.character3ds;
			if (array109 != null && array109.Length >= 1)
			{
				long num269 = 0L;
				int num270 = 0;
				while (true)
				{
					MasterCharacter3D masterCharacter3D = array109[(nint)num269];
					character3ds[masterCharacter3D.id] = masterCharacter3D;
					if (num270 + 1 >= array109.Length)
					{
						break;
					}
					num269++;
					num270++;
				}
			}
			
			
			
			
			
			
			
			
			
			billingProducts = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBiilingProduct>();
			MasterBiilingProduct[] array113 = masterDataAll.billingProducts;
			if (array113 != null && array113.Length >= 1)
			{
				long num277 = 0L;
				int num278 = 0;
				while (true)
				{
					MasterBiilingProduct masterBiilingProduct = array113[(nint)num277];
					billingProducts[masterBiilingProduct.id] = masterBiilingProduct;
					if (num278 + 1 >= array113.Length)
					{
						break;
					}
					num277++;
					num278++;
				}
			}
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			facilities = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterFacility>();
			MasterFacility[] array123 = masterDataAll.facilities;
			if (array123 != null && array123.Length >= 1)
			{
				long num297 = 0L;
				int num298 = 0;
				while (true)
				{
					MasterFacility masterFacility = array123[(nint)num297];
					facilities[masterFacility.id] = masterFacility;
					if (num298 + 1 >= array123.Length)
					{
						break;
					}
					num297++;
					num298++;
				}
			}
			
			
			
			episodeCharacters = new global::System.Collections.Generic.Dictionary<global::Sekai.StoryType, global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEpisodeCharacter>>>();
			MasterEpisodeCharacter[] array125 = masterDataAll.episodeCharacters;
			if (array125 != null && array125.Length >= 1)
			{
				long num301 = 0L;
				int num302 = 0;
				while (true)
				{
					MasterEpisodeCharacter masterEpisodeCharacter = array125[(nint)num301];
					if (!episodeCharacters.ContainsKey(masterEpisodeCharacter.StoryType))
					{
						episodeCharacters.Add(masterEpisodeCharacter.StoryType, new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEpisodeCharacter>>());
					}
					if (!episodeCharacters[masterEpisodeCharacter.StoryType].ContainsKey(masterEpisodeCharacter.episodeId))
					{
						global::System.Collections.Generic.List<global::Sekai.MasterEpisodeCharacter> value2 = new global::System.Collections.Generic.List<global::Sekai.MasterEpisodeCharacter>();
						episodeCharacters[masterEpisodeCharacter.StoryType].Add(masterEpisodeCharacter.episodeId, value2);
					}
					episodeCharacters[masterEpisodeCharacter.StoryType][masterEpisodeCharacter.episodeId].Add(masterEpisodeCharacter);
					if (num302 + 1 >= array125.Length)
					{
						break;
					}
					num301++;
					num302++;
				}
			}
			episodeBackgroundMusics = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEpisodeBackgroundMusic>();
			MasterEpisodeBackgroundMusic[] array126 = masterDataAll.episodeBackgroundMusics;
			if (array126 != null && array126.Length >= 1)
			{
				long num303 = 0L;
				int num304 = 0;
				while (true)
				{
					MasterEpisodeBackgroundMusic masterEpisodeBackgroundMusic = array126[(nint)num303];
					episodeBackgroundMusics.Add(masterEpisodeBackgroundMusic.id, masterEpisodeBackgroundMusic);
					if (num304 + 1 >= array126.Length)
					{
						break;
					}
					num303++;
					num304++;
				}
			}
			episodeMusicVideoCostumes = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEpisodeMusicVideoCostume>();
			MasterEpisodeMusicVideoCostume[] array127 = masterDataAll.episodeMusicVideoCostumes;
			if (array127 != null && array127.Length >= 1)
			{
				long num305 = 0L;
				int num306 = 0;
				while (true)
				{
					MasterEpisodeMusicVideoCostume masterEpisodeMusicVideoCostume = array127[(nint)num305];
					episodeMusicVideoCostumes.Add(masterEpisodeMusicVideoCostume.id, masterEpisodeMusicVideoCostume);
					if (num306 + 1 >= array127.Length)
					{
						break;
					}
					num305++;
					num306++;
				}
			}
			events = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEvent>();
			MasterEvent[] array128 = masterDataAll.events;
			if (array128 != null && array128.Length >= 1)
			{
				long num307 = 0L;
				int num308 = 0;
				while (true)
				{
					MasterEvent masterEvent = array128[(nint)num307];
					events.Add(masterEvent.id, masterEvent);
					if (num308 + 1 >= array128.Length)
					{
						break;
					}
					num307++;
					num308++;
				}
			}
			eventMusics = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventMusic>>();
			MasterEventMusic[] array129 = masterDataAll.eventMusics;
			if (array129 != null && array129.Length >= 1)
			{
				long num309 = 0L;
				int num310 = 0;
				while (true)
				{
					MasterEventMusic masterEventMusic = array129[(nint)num309];
					bool flag2 = eventMusics.ContainsKey(masterEventMusic.eventId);
					global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventMusic>> dictionary10 = eventMusics;
					int eventId = masterEventMusic.eventId;
					if (flag2)
					{
						dictionary10[eventId].Add(masterEventMusic);
					}
					else
					{
						dictionary10.Add(eventId, new global::System.Collections.Generic.List<global::Sekai.MasterEventMusic>(new MasterEventMusic[1] { masterEventMusic }));
					}
					if (num310 + 1 >= array129.Length)
					{
						break;
					}
					num309++;
					num310++;
				}
			}
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			eventDeckBonuses = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventDeckBonus>();
			eventCorrespondenceTableForEventDeckBonuses = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventDeckBonus>>();
			MasterEventDeckBonus[] array136 = masterDataAll.eventDeckBonuses;
			if (array136 != null && array136.Length >= 1)
			{
				long num323 = 0L;
				int num324 = 0;
				while (true)
				{
					MasterEventDeckBonus masterEventDeckBonus = array136[(nint)num323];
					eventDeckBonuses.Add(masterEventDeckBonus.id, masterEventDeckBonus);
					if (!eventCorrespondenceTableForEventDeckBonuses.ContainsKey(masterEventDeckBonus.eventId))
					{
						eventCorrespondenceTableForEventDeckBonuses.Add(masterEventDeckBonus.eventId, new global::System.Collections.Generic.List<global::Sekai.MasterEventDeckBonus>());
					}
					eventCorrespondenceTableForEventDeckBonuses[masterEventDeckBonus.eventId].Add(masterEventDeckBonus);
					if (num324 + 1 >= array136.Length)
					{
						break;
					}
					num323++;
					num324++;
				}
			}
			eventShuffleUnitBonuses = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventShuffleUnitBonus>();
			eventCorrespondenceTableForEventShuffleUnitBonuses = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterEventShuffleUnitBonus>>();
			global::Sekai.ApiData.MasterEventShuffleUnitBonus[] array137 = masterDataAll.eventShuffleUnitBonuses;
			if (array137 != null && array137.Length >= 1)
			{
				long num325 = 0L;
				int num326 = 0;
				while (true)
				{
					global::Sekai.ApiData.MasterEventShuffleUnitBonus masterEventShuffleUnitBonus = array137[(nint)num325];
					eventShuffleUnitBonuses.Add(masterEventShuffleUnitBonus.id, masterEventShuffleUnitBonus);
					if (!eventCorrespondenceTableForEventShuffleUnitBonuses.ContainsKey(masterEventShuffleUnitBonus.eventId))
					{
						eventCorrespondenceTableForEventShuffleUnitBonuses.Add(masterEventShuffleUnitBonus.eventId, new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterEventShuffleUnitBonus>());
					}
					eventCorrespondenceTableForEventShuffleUnitBonuses[masterEventShuffleUnitBonus.eventId].Add(masterEventShuffleUnitBonus);
					if (num326 + 1 >= array137.Length)
					{
						break;
					}
					num325++;
					num326++;
				}
			}
			eventRarityBonusRates = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventRarityBonusRate>();
			eventRarityBonusRateCorrespondenceTableForBonusRates = new global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::System.Collections.Generic.List<global::Sekai.MasterEventRarityBonusRate>>();
			MasterEventRarityBonusRate[] array138 = masterDataAll.eventRarityBonusRates;
			if (array138 != null && array138.Length >= 1)
			{
				long num327 = 0L;
				int num328 = 0;
				while (true)
				{
					MasterEventRarityBonusRate masterEventRarityBonusRate = array138[(nint)num327];
					eventRarityBonusRates.Add(masterEventRarityBonusRate.id, masterEventRarityBonusRate);
					if (!eventRarityBonusRateCorrespondenceTableForBonusRates.ContainsKey(masterEventRarityBonusRate.CardRarity))
					{
						eventRarityBonusRateCorrespondenceTableForBonusRates.Add(masterEventRarityBonusRate.CardRarity, new global::System.Collections.Generic.List<global::Sekai.MasterEventRarityBonusRate>());
					}
					eventRarityBonusRateCorrespondenceTableForBonusRates[masterEventRarityBonusRate.CardRarity].Add(masterEventRarityBonusRate);
					if (num328 + 1 >= array138.Length)
					{
						break;
					}
					num327++;
					num328++;
				}
			}
			eventItems = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventItem>();
			MasterEventItem[] array139 = masterDataAll.eventItems;
			if (array139 != null && array139.Length >= 1)
			{
				long num329 = 0L;
				int num330 = 0;
				while (true)
				{
					MasterEventItem masterEventItem = array139[(nint)num329];
					eventItems.Add(masterEventItem.id, masterEventItem);
					if (num330 + 1 >= array139.Length)
					{
						break;
					}
					num329++;
					num330++;
				}
			}
			eventStories = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventStory>();
			MasterEventStory[] array140 = masterDataAll.eventStories;
			if (array140 != null && array140.Length >= 1)
			{
				long num331 = 0L;
				int num332 = 0;
				while (true)
				{
					MasterEventStory masterEventStory = array140[(nint)num331];
					eventStories.Add(masterEventStory.id, masterEventStory);
					if (num332 + 1 >= array140.Length)
					{
						break;
					}
					num331++;
					num332++;
				}
			}
			eventStoryEpisodes = new global::System.Collections.Generic.Dictionary<int, global::Sekai.EventStoryEpisode>();
			MasterEventStory[] array141 = masterDataAll.eventStories;
			if (array141 != null && array141.Length >= 1)
			{
				long num333 = 0L;
				int num334 = 0;
				while (true)
				{
					EventStoryEpisode[] array142 = array141[(nint)num333].eventStoryEpisodes;
					if (array142.Length >= 1)
					{
						long num335 = 0L;
						int num336 = 0;
						while (true)
						{
							EventStoryEpisode eventStoryEpisode = array142[(nint)num335];
							eventStoryEpisodes.Add(eventStoryEpisode.id, eventStoryEpisode);
							if (num336 + 1 >= array142.Length)
							{
								break;
							}
							num335 = (uint)(num336 + 1);
							num336++;
						}
					}
					if (num334 + 1 >= array141.Length)
					{
						break;
					}
					num333 = (uint)(num334 + 1);
					num334++;
				}
			}
			eventExchangeSummaries = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventExchangeSummary>();
			MasterEventExchangeSummary[] array143 = masterDataAll.eventExchangeSummaries;
			if (array143 != null && array143.Length >= 1)
			{
				long num337 = 0L;
				int num338 = 0;
				while (true)
				{
					MasterEventExchangeSummary masterEventExchangeSummary = array143[(nint)num337];
					eventExchangeSummaries.Add(masterEventExchangeSummary.id, masterEventExchangeSummary);
					if (num338 + 1 >= array143.Length)
					{
						break;
					}
					num337++;
					num338++;
				}
			}
			MasterPreliminaryTournament[] array144 = masterDataAll.preliminaryTournaments;
			if (array144 != null)
			{
				preliminaryTournaments = array144;
			}
			global::System.Collections.Generic.List<global::Sekai.MasterMaterialExchangeSummary> list14 = masterDataAll.materialExchangeSummaries;
			if (list14 != null)
			{
				materialExchangeSummaries = list14;
			}
			global::Sekai.ApiData.MasterHomeExchangeButton[] array145 = masterDataAll.homeExchangeButtons;
			if (array145 != null)
			{
				homeExchangeButtons = array145;
			}
			MasterEventStoryUnit[] array146 = masterDataAll.eventStoryUnits;
			if (array146 != null)
			{
				eventStoryUnits = array146;
			}
			if (masterDataAll.eventCards != null)
			{
				eventCards = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventCard>>();
				MasterEventCard[] array147 = masterDataAll.eventCards;
				if (array147.Length >= 1)
				{
					long num339 = 0L;
					int num340 = 0;
					while (true)
					{
						MasterEventCard masterEventCard = array147[(nint)num339];
						if (!eventCards.ContainsKey(masterEventCard.eventId))
						{
							eventCards.Add(masterEventCard.eventId, new global::System.Collections.Generic.List<global::Sekai.MasterEventCard>());
						}
						eventCards[masterEventCard.eventId].Add(masterEventCard);
						if (num340 + 1 >= array147.Length)
						{
							break;
						}
						num339 = (uint)(num340 + 1);
						num340++;
					}
				}
			}
			if (masterDataAll.eventBreakTimes != null)
			{
				eventBreakTimes = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventBreakTime>();
				global::Sekai.ApiData.MasterEventBreakTime[] array148 = masterDataAll.eventBreakTimes;
				if (array148.Length >= 1)
				{
					long num341 = 0L;
					int num342 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterEventBreakTime masterEventBreakTime = array148[(nint)num341];
						eventBreakTimes.Add(masterEventBreakTime.id, masterEventBreakTime);
						if (num342 + 1 >= array148.Length)
						{
							break;
						}
						num341 = (uint)(num342 + 1);
						num342++;
					}
				}
			}
			
			
			
			if (masterDataAll.appeals != null)
			{
				appeals = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAppeal>();
				MasterAppeal[] array152 = masterDataAll.appeals;
				if (array152.Length >= 1)
				{
					long num349 = 0L;
					int num350 = 0;
					while (true)
					{
						MasterAppeal masterAppeal = array152[(nint)num349];
						appeals.Add(masterAppeal.id, masterAppeal);
						if (num350 + 1 >= array152.Length)
						{
							break;
						}
						num349 = (uint)(num350 + 1);
						num350++;
					}
				}
			}
			if (masterDataAll.gameCharacterUnit3dMotions != null)
			{
				gameCharacterUnit3dMotions = new global::System.Collections.Generic.List<global::Sekai.MasterGameCharacterUnit3DMotion>();
				MasterGameCharacterUnit3DMotion[] array153 = masterDataAll.gameCharacterUnit3dMotions;
				int num351 = array153.Length;
				if (num351 >= 1)
				{
					long num352 = 0L;
					uint num353 = (uint)num351;
					while (true)
					{
						if ((uint)num352 >= num353)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::System.Collections.Generic.List<global::Sekai.MasterGameCharacterUnit3DMotion> list15 = gameCharacterUnit3dMotions;
						if (list15 == null)
						{
							throw new global::System.NullReferenceException();
						}
						list15.Add(array153[(nint)num352]);
						int num354 = array153.Length;
						if (num352 + 1L >= num354)
						{
							break;
						}
						num352++;
						num353 = (uint)num354;
					}
				}
			}
			if (masterDataAll.streamingLiveBgms != null)
			{
				streamingLiveBGMs = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterStreamingLiveBGM>>();
				MasterStreamingLiveBGM[] streamingLiveBgms = masterDataAll.streamingLiveBgms;
				if (streamingLiveBgms.Length >= 1)
				{
					long num355 = 0L;
					int num356 = 0;
					while (true)
					{
						MasterStreamingLiveBGM masterStreamingLiveBGM = streamingLiveBgms[(nint)num355];
						if (!streamingLiveBGMs.ContainsKey(masterStreamingLiveBGM.virtualLiveId))
						{
							streamingLiveBGMs.Add(masterStreamingLiveBGM.virtualLiveId, new global::System.Collections.Generic.List<global::Sekai.MasterStreamingLiveBGM>());
						}
						streamingLiveBGMs[masterStreamingLiveBGM.virtualLiveId].Add(masterStreamingLiveBGM);
						if (num356 + 1 >= streamingLiveBgms.Length)
						{
							break;
						}
						num355 = (uint)(num356 + 1);
						num356++;
					}
				}
				foreach (global::System.Collections.Generic.List<global::Sekai.MasterStreamingLiveBGM> value3 in streamingLiveBGMs.Values)
				{
					value3.Sort((MasterStreamingLiveBGM x, MasterStreamingLiveBGM y) => x.seq - y.seq);
				}
			}
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			MasterBondsHonorWord[] array167 = masterDataAll.bondsHonorWords;
			if (array167 != null)
			{
				bondsHonorWords = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsHonorWord>(array167.Length);
				MasterBondsHonorWord[] array168 = masterDataAll.bondsHonorWords;
				int num365 = 0;
				long num366 = 0L;
				while (num365 < array168.Length)
				{
					MasterBondsHonorWord masterBondsHonorWord = array168[(nint)num366];
					bondsHonorWords.Add(masterBondsHonorWord.id, masterBondsHonorWord);
					array168 = masterDataAll.bondsHonorWords;
					num365++;
					num366++;
				}
			}
			global::Sekai.ApiData.MasterHonorBackground[] array169 = masterDataAll.honorBackgrounds;
			if (array169 != null)
			{
				honorBackgrounds = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterHonorBackground>(array169.Length);
				global::Sekai.ApiData.MasterHonorBackground[] array170 = masterDataAll.honorBackgrounds;
				int num367 = 0;
				long num368 = 0L;
				while (num367 < array170.Length)
				{
					global::Sekai.ApiData.MasterHonorBackground masterHonorBackground = array170[(nint)num368];
					honorBackgrounds.Add(masterHonorBackground.id, masterHonorBackground);
					array170 = masterDataAll.honorBackgrounds;
					num367++;
					num368++;
				}
			}
			global::Sekai.ApiData.MasterHonorWord[] array171 = masterDataAll.honorWords;
			if (array171 != null)
			{
				honorWords = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterHonorWord>(array171.Length);
				global::Sekai.ApiData.MasterHonorWord[] array172 = masterDataAll.honorWords;
				int num369 = 0;
				long num370 = 0L;
				while (num369 < array172.Length)
				{
					global::Sekai.ApiData.MasterHonorWord masterHonorWord = array172[(nint)num370];
					honorWords.Add(masterHonorWord.id, masterHonorWord);
					array172 = masterDataAll.honorWords;
					num369++;
					num370++;
				}
			}
			MasterBondsHonor[] array173 = masterDataAll.bondsHonors;
			if (array173 != null)
			{
				bondsHonors = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsHonor>(array173.Length);
				MasterBondsHonor[] array174 = masterDataAll.bondsHonors;
				int num371 = 0;
				long num372 = 0L;
				while (num371 < array174.Length)
				{
					MasterBondsHonor masterBondsHonor = array174[(nint)num372];
					bondsHonors.Add(masterBondsHonor.id, masterBondsHonor);
					array174 = masterDataAll.bondsHonors;
					num371++;
					num372++;
				}
			}
			specialSeasons = masterDataAll.specialSeasons;
			if (masterDataAll.specialSeasonAreas != null)
			{
				specialSeasonAreas = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterSpecialSeasonArea>>();
				MasterSpecialSeasonArea[] array175 = masterDataAll.specialSeasonAreas;
				if (array175.Length >= 1)
				{
					long num373 = 0L;
					int num374 = 0;
					while (true)
					{
						MasterSpecialSeasonArea masterSpecialSeasonArea = array175[(nint)num373];
						if (!specialSeasonAreas.ContainsKey(masterSpecialSeasonArea.areaId))
						{
							specialSeasonAreas.Add(masterSpecialSeasonArea.areaId, new global::System.Collections.Generic.List<global::Sekai.MasterSpecialSeasonArea>());
						}
						specialSeasonAreas[masterSpecialSeasonArea.areaId].Add(masterSpecialSeasonArea);
						if (num374 + 1 >= array175.Length)
						{
							break;
						}
						num373 = (uint)(num374 + 1);
						num374++;
					}
				}
			}
			MasterStreamingLiveTicket[] array176 = masterDataAll.streamingLiveTickets;
			if (array176 != null)
			{
				streamingLiveTickets = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterStreamingLiveTicket>(array176.Length);
				MasterStreamingLiveTicket[] array177 = masterDataAll.streamingLiveTickets;
				if (array177.Length >= 1)
				{
					long num375 = 0L;
					int num376 = 0;
					while (true)
					{
						MasterStreamingLiveTicket masterStreamingLiveTicket = array177[(nint)num375];
						streamingLiveTickets[masterStreamingLiveTicket.id] = masterStreamingLiveTicket;
						if (num376 + 1 >= array177.Length)
						{
							break;
						}
						num375 = (uint)(num376 + 1);
						num376++;
					}
				}
			}
			virtualLivePamphlets = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLivePamphlet>();
			MasterVirtualLivePamphlet[] array178 = masterDataAll.virtualLivePamphlets;
			if (array178 != null && array178.Length >= 1)
			{
				long num377 = 0L;
				int num378 = 0;
				while (true)
				{
					MasterVirtualLivePamphlet masterVirtualLivePamphlet = array178[(nint)num377];
					virtualLivePamphlets.Add(masterVirtualLivePamphlet.id, masterVirtualLivePamphlet);
					if (num378 + 1 >= array178.Length)
					{
						break;
					}
					num377++;
					num378++;
				}
			}
			
			
			
			
			
			
			
			
			
			
			
			MasterVirtualBoothShop[] array190 = masterDataAll.virtualBoothShops;
			if (array190 != null)
			{
				virtualBoothShops = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterVirtualBoothShop>>(array190.Length);
				MasterVirtualBoothShop[] array191 = masterDataAll.virtualBoothShops;
				if (array191.Length >= 1)
				{
					long num391 = 0L;
					int num392 = 0;
					while (true)
					{
						MasterVirtualBoothShop masterVirtualBoothShop = array191[(nint)num391];
						if (!virtualBoothShops.ContainsKey(masterVirtualBoothShop.virtualLiveId))
						{
							virtualBoothShops.Add(masterVirtualBoothShop.virtualLiveId, new global::System.Collections.Generic.List<global::Sekai.MasterVirtualBoothShop>());
						}
						virtualBoothShops[masterVirtualBoothShop.virtualLiveId].Add(masterVirtualBoothShop);
						if (num392 + 1 >= array191.Length)
						{
							break;
						}
						num391 = (uint)(num392 + 1);
						num392++;
					}
				}
			}
			
			MasterRankMatchTier[] array193 = masterDataAll.rankMatchTier;
			if (array193 != null)
			{
				rankMatchTier = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchTier>(array193.Length);
				MasterRankMatchTier[] array194 = masterDataAll.rankMatchTier;
				if (array194.Length >= 1)
				{
					long num395 = 0L;
					int num396 = 0;
					while (true)
					{
						MasterRankMatchTier masterRankMatchTier = array194[(nint)num395];
						if (!rankMatchTier.ContainsKey(masterRankMatchTier.id))
						{
							rankMatchTier.Add(masterRankMatchTier.id, masterRankMatchTier);
						}
						rankMatchTier[masterRankMatchTier.id] = masterRankMatchTier;
						if (num396 + 1 >= array194.Length)
						{
							break;
						}
						num395 = (uint)(num396 + 1);
						num396++;
					}
				}
			}
			MasterRankMatchPenalty[] array195 = masterDataAll.rankMatchPenalty;
			if (array195 != null)
			{
				rankMatchPenalty = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchPenalty>(array195.Length);
				MasterRankMatchPenalty[] array196 = masterDataAll.rankMatchPenalty;
				if (array196.Length >= 1)
				{
					long num397 = 0L;
					int num398 = 0;
					while (true)
					{
						MasterRankMatchPenalty masterRankMatchPenalty = array196[(nint)num397];
						if (!rankMatchPenalty.ContainsKey(masterRankMatchPenalty.id))
						{
							rankMatchPenalty.Add(masterRankMatchPenalty.id, masterRankMatchPenalty);
						}
						rankMatchPenalty[masterRankMatchPenalty.id] = masterRankMatchPenalty;
						if (num398 + 1 >= array196.Length)
						{
							break;
						}
						num397 = (uint)(num398 + 1);
						num398++;
					}
				}
			}
			MasterRankMatchPlacement[] array197 = masterDataAll.rankMatchPlacement;
			if (array197 != null)
			{
				rankMatchPlacement = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchPlacement>(array197.Length);
				MasterRankMatchPlacement[] array198 = masterDataAll.rankMatchPlacement;
				if (array198.Length >= 1)
				{
					long num399 = 0L;
					int num400 = 0;
					while (true)
					{
						MasterRankMatchPlacement masterRankMatchPlacement = array198[(nint)num399];
						if (!rankMatchPlacement.ContainsKey(masterRankMatchPlacement.id))
						{
							rankMatchPlacement.Add(masterRankMatchPlacement.id, masterRankMatchPlacement);
						}
						rankMatchPlacement[masterRankMatchPlacement.id] = masterRankMatchPlacement;
						if (num400 + 1 >= array198.Length)
						{
							break;
						}
						num399 = (uint)(num400 + 1);
						num400++;
					}
				}
			}
			MasterRankMatchBonusPointCondition[] array199 = masterDataAll.rankMatchBonusPointCondition;
			if (array199 != null)
			{
				rankMatchBonusPointCondition = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchBonusPointCondition>(array199.Length);
				MasterRankMatchBonusPointCondition[] array200 = masterDataAll.rankMatchBonusPointCondition;
				if (array200.Length >= 1)
				{
					long num401 = 0L;
					int num402 = 0;
					while (true)
					{
						MasterRankMatchBonusPointCondition masterRankMatchBonusPointCondition = array200[(nint)num401];
						if (!rankMatchBonusPointCondition.ContainsKey(masterRankMatchBonusPointCondition.id))
						{
							rankMatchBonusPointCondition.Add(masterRankMatchBonusPointCondition.id, masterRankMatchBonusPointCondition);
						}
						rankMatchBonusPointCondition[masterRankMatchBonusPointCondition.id] = masterRankMatchBonusPointCondition;
						if (num402 + 1 >= array200.Length)
						{
							break;
						}
						num401 = (uint)(num402 + 1);
						num402++;
					}
				}
			}
			MasterRankMatchGrade[] array201 = masterDataAll.rankMatchGrade;
			if (array201 != null)
			{
				rankMatchGrade = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchGrade>(array201.Length);
				MasterRankMatchGrade[] array202 = masterDataAll.rankMatchGrade;
				if (array202.Length >= 1)
				{
					long num403 = 0L;
					int num404 = 0;
					while (true)
					{
						MasterRankMatchGrade masterRankMatchGrade = array202[(nint)num403];
						if (!rankMatchGrade.ContainsKey(masterRankMatchGrade.id))
						{
							rankMatchGrade.Add(masterRankMatchGrade.id, masterRankMatchGrade);
						}
						rankMatchGrade[masterRankMatchGrade.id] = masterRankMatchGrade;
						if (num404 + 1 >= array202.Length)
						{
							break;
						}
						num403 = (uint)(num404 + 1);
						num404++;
					}
				}
			}
			MasterRankMatchClass[] array203 = masterDataAll.rankMatchClass;
			if (array203 != null)
			{
				rankMatchClass = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchClass>(array203.Length);
				MasterRankMatchClass[] array204 = masterDataAll.rankMatchClass;
				if (array204.Length >= 1)
				{
					long num405 = 0L;
					int num406 = 0;
					while (true)
					{
						MasterRankMatchClass masterRankMatchClass = array204[(nint)num405];
						if (!rankMatchClass.ContainsKey(masterRankMatchClass.id))
						{
							rankMatchClass.Add(masterRankMatchClass.id, masterRankMatchClass);
						}
						rankMatchClass[masterRankMatchClass.id] = masterRankMatchClass;
						if (num406 + 1 >= array204.Length)
						{
							break;
						}
						num405 = (uint)(num406 + 1);
						num406++;
					}
				}
			}
			MasterRankMatchSeason[] array205 = masterDataAll.rankMatchSeason;
			if (array205 != null)
			{
				rankMatchSeason = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeason>(array205.Length);
				MasterRankMatchSeason[] array206 = masterDataAll.rankMatchSeason;
				if (array206.Length >= 1)
				{
					long num407 = 0L;
					int num408 = 0;
					while (true)
					{
						MasterRankMatchSeason masterRankMatchSeason = array206[(nint)num407];
						if (!rankMatchSeason.ContainsKey(masterRankMatchSeason.id))
						{
							rankMatchSeason.Add(masterRankMatchSeason.id, masterRankMatchSeason);
						}
						rankMatchSeason[masterRankMatchSeason.id] = masterRankMatchSeason;
						if (num408 + 1 >= array206.Length)
						{
							break;
						}
						num407 = (uint)(num408 + 1);
						num408++;
					}
				}
			}
			MasterRankMatchTierBonusPoint[] array207 = masterDataAll.rankMatchTierBonusPoints;
			if (array207 != null)
			{
				rankMatchTierBonusPoints = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchTierBonusPoint>(array207.Length);
				MasterRankMatchTierBonusPoint[] array208 = masterDataAll.rankMatchTierBonusPoints;
				if (array208.Length >= 1)
				{
					long num409 = 0L;
					int num410 = 0;
					while (true)
					{
						MasterRankMatchTierBonusPoint masterRankMatchTierBonusPoint = array208[(nint)num409];
						if (!rankMatchTierBonusPoints.ContainsKey(masterRankMatchTierBonusPoint.rankMatchTierId))
						{
							rankMatchTierBonusPoints.Add(masterRankMatchTierBonusPoint.rankMatchTierId, masterRankMatchTierBonusPoint);
						}
						rankMatchTierBonusPoints[masterRankMatchTierBonusPoint.rankMatchTierId] = masterRankMatchTierBonusPoint;
						if (num410 + 1 >= array208.Length)
						{
							break;
						}
						num409 = (uint)(num410 + 1);
						num410++;
					}
				}
			}
			if (masterDataAll.rankMatchSeason != null)
			{
				rankMatchSeasonTierMusicPlayLevels = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeasonTierMusicPlayLevels>();
				MasterRankMatchSeason[] array209 = masterDataAll.rankMatchSeason;
				if (array209.Length >= 1)
				{
					long num411 = 0L;
					int num412 = 0;
					while (true)
					{
						MasterRankMatchSeasonTierMusicPlayLevels[] array210 = array209[(nint)num411].rankMatchSeasonTierMusicPlayLevels;
						if (array210 != null && array210.Length >= 1)
						{
							long num413 = 0L;
							int num414 = 0;
							while (true)
							{
								MasterRankMatchSeasonTierMusicPlayLevels masterRankMatchSeasonTierMusicPlayLevels = array210[(nint)num413];
								if (!rankMatchSeasonTierMusicPlayLevels.ContainsKey(masterRankMatchSeasonTierMusicPlayLevels.id))
								{
									rankMatchSeasonTierMusicPlayLevels.Add(masterRankMatchSeasonTierMusicPlayLevels.id, masterRankMatchSeasonTierMusicPlayLevels);
								}
								if (num414 + 1 >= array210.Length)
								{
									break;
								}
								num413++;
								num414++;
							}
						}
						if (num412 + 1 >= array209.Length)
						{
							break;
						}
						num411 = (uint)(num412 + 1);
						num412++;
					}
				}
			}
			MasterMusicAssetVariant[] array211 = masterDataAll.musicAssetVariants;
			if (array211 != null)
			{
				musicAssetVariants = array211;
			}
			global::Sekai.ApiData.MasterMusicCategory[] array212 = masterDataAll.musicCategories;
			if (array212 != null)
			{
				musicCategories = array212;
			}
			MasterMusicOriginal[] array213 = masterDataAll.musicOriginals;
			if (array213 != null)
			{
				musicOriginals = array213;
			}
			MasterLimitedTitleScreen[] array214 = masterDataAll.limitedTitleScreens;
			if (array214 != null)
			{
				limitedTitleScreens = array214;
			}
			
			
			
			
			
			
			
			
			MasterPaidVirtualLive[] paidVirtualLives = masterDataAll.paidVirtualLives;
			if (paidVirtualLives != null)
			{
				paidVirtualLiveMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPaidVirtualLive>(paidVirtualLives.Length);
				MasterPaidVirtualLive[] paidVirtualLives2 = masterDataAll.paidVirtualLives;
				if (paidVirtualLives2.Length >= 1)
				{
					long num423 = 0L;
					int num424 = 0;
					while (true)
					{
						MasterPaidVirtualLive masterPaidVirtualLive = paidVirtualLives2[(nint)num423];
						bool flag6 = paidVirtualLiveMap.ContainsKey(masterPaidVirtualLive.id);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPaidVirtualLive> dictionary14 = paidVirtualLiveMap;
						int id5 = masterPaidVirtualLive.id;
						if (flag6)
						{
							dictionary14[id5] = masterPaidVirtualLive;
						}
						else
						{
							dictionary14.Add(id5, masterPaidVirtualLive);
						}
						if (num424 + 1 >= paidVirtualLives2.Length)
						{
							break;
						}
						num423 = (uint)(num424 + 1);
						num424++;
					}
				}
			}
			MasterStreamingLiveArchive[] array215 = masterDataAll.streamingLiveArchives;
			if (array215 != null)
			{
				streamingLiveArchives = array215;
			}
			
			
			MasterStreamingLiveCategory[] array217 = masterDataAll.streamingLiveCategory;
			if (array217 != null)
			{
				streamingLiveCategory = array217;
			}
			
			
			global::Sekai.ApiData.MasterWorldBloom[] array219 = masterDataAll.worldBlooms;
			if (array219 != null)
			{
				worldBlooms = array219;
			}
			global::Sekai.ApiData.MasterLimitedTimeMusic[] array220 = masterDataAll.limitedTimeMusics;
			if (array220 != null)
			{
				limitedTimeMusics = array220;
			}
			MasterMusicAssetVariant[] array221 = masterDataAll.musicAssetVariants;
			if (array221 != null)
			{
				musicAssetVariants = array221;
			}
			global::Sekai.ApiData.MasterMusicCategory[] array222 = masterDataAll.musicCategories;
			if (array222 != null)
			{
				musicCategories = array222;
			}
			MasterMusicOriginal[] array223 = masterDataAll.musicOriginals;
			if (array223 != null)
			{
				musicOriginals = array223;
			}
			MasterLimitedTitleScreen[] array224 = masterDataAll.limitedTitleScreens;
			if (array224 != null)
			{
				limitedTitleScreens = array224;
			}
			MasterClientConfig[] array225 = masterDataAll.clientConfigs;
			if (array225 != null)
			{
				clientConfigs = array225;
			}
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			{
				
			}
			{
				
			}
			{
				
			}
			{
				
			}
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			global::Sekai.ApiData.MasterPenlightUnit[] array331 = masterDataAll.penlightUnits;
			if (array331 != null)
			{
				penlightUnits = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterPenlightUnit>(array331.Length);
				global::Sekai.ApiData.MasterPenlightUnit[] array332 = masterDataAll.penlightUnits;
				if (array332.Length >= 1)
				{
					long num529 = 0L;
					int num530 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterPenlightUnit masterPenlightUnit = array332[(nint)num529];
						bool flag40 = penlightUnits.ContainsKey(masterPenlightUnit.penlightId);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterPenlightUnit> dictionary48 = penlightUnits;
						int penlightId = masterPenlightUnit.penlightId;
						if (flag40)
						{
							dictionary48[penlightId] = masterPenlightUnit;
						}
						else
						{
							dictionary48.Add(penlightId, masterPenlightUnit);
						}
						if (num530 + 1 >= array332.Length)
						{
							break;
						}
						num529 = (uint)(num530 + 1);
						num530++;
					}
				}
			}
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			MasterVirtualItemRelation[] array413 = masterDataAll.virtualItemRelations;
			if (array413 != null)
			{
				virtualItemRelations = array413;
			}
			MasterVirtualLiveCheerMessageRelation[] array414 = masterDataAll.virtualLiveCheerMessageRelations;
			if (array414 != null)
			{
				virtualLiveCheerMessageRelations = array414;
			}
			MasterAnother3dmvCutIn[] array415 = masterDataAll.another3dmvCutIns;
			if (array415 != null)
			{
				another3dmvCutIns = array415;
			}
			global::Sekai.ApiData.MasterWorldBloomSupportDeckBonus[] array416 = masterDataAll.worldBloomSupportDeckBonuses;
			if (array416 != null)
			{
				worldBloomSupportDeckBonuses = array416;
			}
			
			
			MasterSubGameCharacter[] array418 = masterDataAll.subGameCharacters;
			if (array418 != null)
			{
				subGameCharacters = array418;
			}
			MasterCardExtra[] array419 = masterDataAll.cardExtras;
			if (array419 != null)
			{
				cardExtras = array419;
			}
			global::Sekai.ApiData.MasterMusicSoundTrack[] array420 = masterDataAll.musicSoundTracks;
			if (array420 != null)
			{
				musicSoundTracks = array420;
			}
			global::Sekai.ApiData.MasterMusicSoundTrackCategory[] array421 = masterDataAll.musicSoundTrackCategories;
			if (array421 != null)
			{
				musicSoundTrackCategories = array421;
			}
			
			
			global::Sekai.ApiData.MasterCharacterArchiveVoice[] array423 = masterDataAll.characterArchiveVoices;
			if (array423 != null)
			{
				characterArchiveVoices = array423.ToDictionary((global::Sekai.ApiData.MasterCharacterArchiveVoice master) => master.id, (global::Sekai.ApiData.MasterCharacterArchiveVoice master) => master);
			}
			global::Sekai.ApiData.MasterCharacterArchiveVoiceTag[] array424 = masterDataAll.characterArchiveVoiceTags;
			if (array424 != null)
			{
				characterArchiveVoiceTags = array424.ToDictionary((global::Sekai.ApiData.MasterCharacterArchiveVoiceTag master) => master.id, (global::Sekai.ApiData.MasterCharacterArchiveVoiceTag master) => master);
			}
			global::Sekai.ApiData.MasterLiveClearVoice[] array425 = masterDataAll.liveClearVoices;
			if (array425 != null)
			{
				liveClearVoices = array425.ToDictionary((global::Sekai.ApiData.MasterLiveClearVoice master) => master.id, (global::Sekai.ApiData.MasterLiveClearVoice master) => master);
			}
			
			
			
			
			MasterMaterialAutoExchangeMusicVocals[] array428 = masterDataAll.materialAutoExchangeMusicVocals;
			if (array428 != null)
			{
				materialAutoExchangeMusicVocals = array428;
			}
			MasterAreaSpiritWorldTree[] array429 = masterDataAll.areaSpiritWorldTrees;
			if (array429 != null)
			{
				areaSpiritWorldTrees = array429;
			}
			global::Sekai.ApiData.MasterAreaDecoration[] array430 = masterDataAll.areaDecorations;
			if (array430 != null)
			{
				areaDecorations = array430;
			}
			
			
			global::Sekai.ApiData.MasterSerialCodeCampaign[] array432 = masterDataAll.serialCodeCampaigns;
			if (array432 != null)
			{
				serialCodeCampaigns = array432;
			}
			global::Sekai.ApiData.MasterSerialCodeItem[] array433 = masterDataAll.serialCodeItems;
			if (array433 != null)
			{
				serialCodeItems = array433;
			}
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			global::Sekai.ApiData.MasterSubGameCharacterPenlightColor[] array440 = masterDataAll.subGameCharacterPenlightColors;
			if (array440 != null)
			{
				subGameCharacterPenlightColors = array440;
			}
			
			
			global::Sekai.ApiData.MasterWorldBloomSupportDeckUnitEventLimitedBonus[] array442 = masterDataAll.worldBloomSupportDeckUnitEventLimitedBonuses;
			if (array442 != null)
			{
				worldBloomSupportDeckUnitEventLimitedBonuses = array442;
			}
			
			
			global::Sekai.ApiData.MasterPlayerFrame[] array444 = masterDataAll.playerFrames;
			if (array444 != null)
			{
				playerFrames = array444;
			}
			global::Sekai.ApiData.MasterPlayerFrameGroup[] array445 = masterDataAll.playerFrameGroups;
			if (array445 != null)
			{
				playerFrameGroups = array445;
			}
			global::Sekai.ApiData.MasterPlayerFramePart[] array446 = masterDataAll.playerFrameParts;
			if (array446 != null)
			{
				playerFrameParts = array446;
			}
			
			
			
			
			global::Sekai.ApiData.MasterWorldBloomCostume2d[] array449 = masterDataAll.worldBloomCostume2ds;
			if (array449 != null)
			{
				worldBloomCostume2ds = array449;
			}
			MasterOneTimeBehavior[] array450 = masterDataAll.oneTimeBehaviors;
			if (array450 != null)
			{
				oneTimeBehaviors = array450;
			}
			global::Sekai.ApiData.MasterEventHonorBonus[] array451 = masterDataAll.eventHonorBonuses;
			if (array451 != null)
			{
				eventHonorBonuses = array451;
			}
			global::Sekai.ApiData.MasterEventSkillScoreUpLimit[] array452 = masterDataAll.eventSkillScoreUpLimits;
			if (array452 != null)
			{
				eventSkillScoreUpLimits = array452;
			}
			global::Sekai.ApiData.MasterEventCardBonusLimit[] array453 = masterDataAll.eventCardBonusLimits;
			if (array453 != null)
			{
				eventCardBonusLimits = array453;
			}
			
			
			global::Sekai.ApiData.MasterEventTotalPowerLimit[] array455 = masterDataAll.eventTotalPowerLimits;
			if (array455 != null)
			{
				eventTotalPowerLimits = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventTotalPowerLimit>(array455.Length);
				global::Sekai.ApiData.MasterEventTotalPowerLimit[] array456 = masterDataAll.eventTotalPowerLimits;
				if (array456.Length >= 1)
				{
					long num591 = 0L;
					int num592 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterEventTotalPowerLimit masterEventTotalPowerLimit = array456[(nint)num591];
						eventTotalPowerLimits[masterEventTotalPowerLimit.eventId] = masterEventTotalPowerLimit;
						if (num592 + 1 >= array456.Length)
						{
							break;
						}
						num591 = (uint)(num592 + 1);
						num592++;
					}
				}
			}
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			virtualLiveGroups = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterVirtualLiveGroup>();
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterVirtualLiveGroup> list18 = masterDataAll.virtualLiveGroups;
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterVirtualLiveTransitionItem> list19;
			if (list18 != null)
			{
				foreach (global::Sekai.ApiData.MasterVirtualLiveGroup item10 in list18)
				{
					virtualLiveGroups.Add(item10.id, item10);
				}
				virtualLiveTransitionItems = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterVirtualLiveTransitionItem>();
				list19 = masterDataAll.virtualLiveTransitionItems;
				if (list19 != null)
				{
					goto IL_1d7c5;
				}
			}
			else
			{
				virtualLiveTransitionItems = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterVirtualLiveTransitionItem>();
				list19 = masterDataAll.virtualLiveTransitionItems;
				if (list19 != null)
				{
					goto IL_1d7c5;
				}
			}
			goto IL_1d87f;
			IL_1d7c5:
			foreach (global::Sekai.ApiData.MasterVirtualLiveTransitionItem item11 in list19)
			{
				virtualLiveTransitionItems.Add(item11.id, item11);
			}
			IL_1d87f:
			collaborationModes = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCollaborationMode>();
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterCollaborationMode> list20 = masterDataAll.collaborationModes;
			if (list20 != null)
			{
				foreach (global::Sekai.ApiData.MasterCollaborationMode item12 in list20)
				{
					collaborationModes.Add(item12.id, item12);
				}
			}
			
			
			
			
			
			
			
			
			
			
			
			
			
			long num599 = 0L;
			int num600 = 0;

		}

		

		
	}
}
