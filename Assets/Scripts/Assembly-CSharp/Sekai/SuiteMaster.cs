using System.Collections.Generic;
using MessagePack;
using Sekai.ApiData;




namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class SuiteMaster
	{
		[global::MessagePack.KeyAttribute("gameCharacters")]
		public MasterGameCharacter[] gameCharacters;

		[global::MessagePack.KeyAttribute("outsideCharacters")]
		public MasterOutsideCharacter[] outsideCharacters;

		[global::MessagePack.KeyAttribute("unitProfiles")]
		public MasterUnitProfile[] unitProfiles;

		[global::MessagePack.KeyAttribute("actionSets")]
		public MasterActionSet[] actionSets;

		[global::MessagePack.KeyAttribute("areas")]
		public MasterArea[] areas;

		[global::MessagePack.KeyAttribute("character2ds")]
		public MasterCharacter2D[] character2ds;

		[global::MessagePack.KeyAttribute("cards")]
		public MasterCard[] cards;

		[global::MessagePack.KeyAttribute("skills")]
		public MasterSkill[] skills;

		[global::MessagePack.KeyAttribute("cardEpisodes")]
		public MasterCardEpisode[] cardEpisodes;

		[global::MessagePack.KeyAttribute("cardRarities")]
		public MasterCardRarity[] cardRarities;

		[global::MessagePack.KeyAttribute("cardSupplies")]
		public global::Sekai.ApiData.MasterCardSupply[] cardSupplies;

		[global::MessagePack.KeyAttribute("cardSupplyGroups")]
		public global::Sekai.ApiData.MasterCardSupplyGroup[] cardSupplyGroups;

		[global::MessagePack.KeyAttribute("musics")]
		public MasterMusic[] musics;

		[global::MessagePack.KeyAttribute("musicArtists")]
		public MasterMusicArtist[] musicArtists;

		[global::MessagePack.KeyAttribute("musicTags")]
		public MasterMusicTag[] musicTags;

		[global::MessagePack.KeyAttribute("musicCollaborations")]
		public MasterMusicCollaboration[] musicCollaborations;

		[global::MessagePack.KeyAttribute("musicDifficulties")]
		public MasterMusicDifficulty[] musicDifficulties;

		[global::MessagePack.KeyAttribute("musicVocals")]
		public MasterMusicVocal[] musicVocals;

		[global::MessagePack.KeyAttribute("musicAchievements")]
		public MasterMusicAchievement[] musicAchievements;

		[global::MessagePack.KeyAttribute("musicDanceMembers")]
		public MasterMusicDanceMembers[] musicDanceMembers;

		[global::MessagePack.KeyAttribute("musicVideoCharacters")]
		public MasterMusicVideoCharacter[] musicVideoCharacters;

		[global::MessagePack.KeyAttribute("releaseConditions")]
		public MasterReleaseCondition[] releaseConditions;

		[global::MessagePack.KeyAttribute("playLevelScores")]
		public MasterPlayLevelScore[] playLevelScores;

		[global::MessagePack.KeyAttribute("shops")]
		public MasterShop[] shops;

		

		[global::MessagePack.KeyAttribute("costume3dShopItems")]
		public MasterCostume3DShopItem[] costume3dShopItems;

		[global::MessagePack.KeyAttribute("areaItems")]
		public MasterAreaItem[] areaItems;

		[global::MessagePack.KeyAttribute("areaItemLevels")]
		public MasterAreaItemLevel[] areaItemLevels;

		[global::MessagePack.KeyAttribute("materials")]
		public MasterMaterial[] materials;

		[global::MessagePack.KeyAttribute("ingamePlayLevels")]
		public MasterIngamePlayLevels[] ingamePlayLevels;

		

		

		

		[global::MessagePack.KeyAttribute("ingameCutins")]
		public MasterIngameCutins[] ingameCutins;

		[global::MessagePack.KeyAttribute("ingameCutinCharacters")]
		public MasterIngameCutinCharacters[] ingameCutinCharacters;

		

		

		

		

		

		

		

		

		

		

		

		

		

		[global::MessagePack.KeyAttribute("practiceTickets")]
		public MasterPracticeTicket[] practiceTickets;

		[global::MessagePack.KeyAttribute("skillPracticeTickets")]
		public MasterSkillPracticeTicket[] skillPracticeTickets;

		[global::MessagePack.KeyAttribute("levels")]
		public MasterLevel[] levels;

		[global::MessagePack.KeyAttribute("unitStoryEpisodeGroups")]
		public MasterUnitStoryEpisodeGroup[] unitStoryEpisodeGroups;

		[global::MessagePack.KeyAttribute("unitStories")]
		public MasterUnitStory[] unitStories;

		[global::MessagePack.KeyAttribute("specialStories")]
		public MasterSpecialStory[] specialStories;

		[global::MessagePack.KeyAttribute("configs")]
		public MasterConfig[] configs;

		[global::MessagePack.KeyAttribute("costume3ds")]
		public MasterCostume3D[] costume3ds;

		[global::MessagePack.KeyAttribute("costume3dModels")]
		public MasterCostume3DModel[] costume3dModels;

		[global::MessagePack.KeyAttribute("costume3dModelNotAvailablePatterns")]
		public global::Sekai.ApiData.MasterCostume3dModelNotAvailablePattern[] costume3dModelNotAvailablePatterns;

		[global::MessagePack.KeyAttribute("costume3dModelDefaultHairs")]
		public global::Sekai.ApiData.MasterCostume3dModelDefaultHair[] costume3dModelDefaultHairs;

		[global::MessagePack.KeyAttribute("cardCostume3ds")]
		public MasterCardCostume3D[] cardCostume3ds;

		[global::MessagePack.KeyAttribute("costume2ds")]
		public global::Sekai.ApiData.MasterCostume2d[] costume2ds;

		

		[global::MessagePack.KeyAttribute("topics")]
		public MasterTopic[] topics;

		[global::MessagePack.KeyAttribute("ruleSlides")]
		public MasterRuleSlide[] ruleSlides;

		[global::MessagePack.KeyAttribute("liveStages")]
		public MasterLiveStage[] liveStages;

		

		[global::MessagePack.KeyAttribute("masterLessons")]
		public MasterMasterLesson[] masterLessons;

		[global::MessagePack.KeyAttribute("masterLessonRewards")]
		public MasterMasterLessonReward[] masterLessonRewards;

		[global::MessagePack.KeyAttribute("cardSkillCosts")]
		public MasterCardSkillCost[] cardSkillCosts;

		[global::MessagePack.KeyAttribute("cardExchangeResources")]
		public MasterCardExchangeResource[] cardExchangeResources;

		[global::MessagePack.KeyAttribute("materialExchangeSummaries")]
		public global::System.Collections.Generic.List<global::Sekai.MasterMaterialExchangeSummary> materialExchangeSummaries;

		[global::MessagePack.KeyAttribute("homeExchangeButtons")]
		public global::Sekai.ApiData.MasterHomeExchangeButton[] homeExchangeButtons;

		[global::MessagePack.KeyAttribute("jewelBehaviors")]
		public MasterJewelBehavior[] jewelBehaviors;

		

		[global::MessagePack.KeyAttribute("googleAchievements")]
		public global::Sekai.ApiData.MasterGoogleAchievement[] googleAchievements;

		[global::MessagePack.KeyAttribute("stamps")]
		public MasterStamp[] stamps;

		[global::MessagePack.KeyAttribute("characterRanks")]
		public MasterCharacterRank[] characterRanks;

		

		[global::MessagePack.KeyAttribute("systemLive2ds")]
		public MasterSystemLive2D[] systemLive2ds;

		

		

		

		

		

		

		

		

		

		[global::MessagePack.KeyAttribute("penlights")]
		public MasterPenlight[] penlights;

		[global::MessagePack.KeyAttribute("penlightColors")]
		public MasterPenlightColor[] penlightColors;

		[global::MessagePack.KeyAttribute("resourceBoxes")]
		public MasterResourceBox[] resourceBoxes;

		[global::MessagePack.KeyAttribute("areaPlaylists")]
		public MasterAreaPlaylist[] areaPlaylists;

		[global::MessagePack.KeyAttribute("tips")]
		public MasterTip[] tips;

		

		

		[global::MessagePack.KeyAttribute("playerRankRewards")]
		public MasterPlayerRankReward[] playerRankRewards;

		[global::MessagePack.KeyAttribute("characterProfiles")]
		public MasterCharacterProfile[] characterProfiles;

		[global::MessagePack.KeyAttribute("honors")]
		public MasterHonor[] honors;

		[global::MessagePack.KeyAttribute("honorGroups")]
		public MasterHonorGroup[] honorGroups;

		[global::MessagePack.KeyAttribute("challengeLives")]
		public MasterChallengeLive[] challengeLives;

		[global::MessagePack.KeyAttribute("challengeLiveDecks")]
		public MasterChallengeLiveDeck[] challengeLiveDecks;

		[global::MessagePack.KeyAttribute("challengeLiveStages")]
		public MasterChallengeLiveStage[] challengeLiveStages;

		[global::MessagePack.KeyAttribute("challengeLiveStageExs")]
		public MasterChallengeLiveStageEx[] challengeLiveStageExs;

		[global::MessagePack.KeyAttribute("challengeLiveHighScoreRewards")]
		public MasterChallengeLiveHighScoreReward[] challengeLiveHighScoreRewards;

		[global::MessagePack.KeyAttribute("challengeLiveCharacters")]
		public MasterChallengeLiveCharacter[] challengeLiveCharacters;

		[global::MessagePack.KeyAttribute("challengeLivePlayDayRewardPeriods")]
		public MasterChallengeLivePlayDayRewardPeriod[] challengeLivePlayDayRewardPeriods;

		[global::MessagePack.KeyAttribute("virtualLives")]
		public MasterVirtualLive[] virtualLives;

		[global::MessagePack.KeyAttribute("virtualLiveCheerMessages")]
		public MasterVirtualLiveCheerMessage[] virtualLiveCheerMessages;

		

		[global::MessagePack.KeyAttribute("virtualLiveCheerMessageDisplayLimits")]
		public MasterVirtualLiveCheerMessageDisplayLimit[] virtualLiveCheerMessageDisplayLimits;

		[global::MessagePack.KeyAttribute("gameCharacterUnits")]
		public MasterGameCharacterUnit[] gameCharacterUnits;

		[global::MessagePack.KeyAttribute("wordings")]
		public MasterWording[] wordings;

		[global::MessagePack.KeyAttribute("avatarAccessories")]
		public MasterAvatarAccessory[] avatarAccessories;

		[global::MessagePack.KeyAttribute("avatarCostumes")]
		public MasterAvatarCostume[] avatarCostumes;

		[global::MessagePack.KeyAttribute("avatarMotions")]
		public MasterAvatarMotion[] avatarMotions;

		[global::MessagePack.KeyAttribute("avatarSkinColors")]
		public MasterAvatarSkinColor[] avatarSkinColors;

		[global::MessagePack.KeyAttribute("avatarCoordinates")]
		public MasterAvatarCoordinate[] avatarCoordinates;

		[global::MessagePack.KeyAttribute("virtualShops")]
		public MasterVirtualShop[] virtualShops;

		[global::MessagePack.KeyAttribute("virtualItems")]
		public MasterVirtualItem[] virtualItems;

		[global::MessagePack.KeyAttribute("ngWords")]
		public MasterNGWord[] ngWords;

		[global::MessagePack.KeyAttribute("character3ds")]
		public MasterCharacter3D[] character3ds;

		

		

		

		[global::MessagePack.KeyAttribute("billingProducts")]
		public MasterBiilingProduct[] billingProducts;

		

		

		

		

		

		

		

		

		

		[global::MessagePack.KeyAttribute("facilities")]
		public MasterFacility[] facilities;

		

		[global::MessagePack.KeyAttribute("episodeCharacters")]
		public MasterEpisodeCharacter[] episodeCharacters;

		[global::MessagePack.KeyAttribute("episodeBackgroundMusics")]
		public MasterEpisodeBackgroundMusic[] episodeBackgroundMusics;

		[global::MessagePack.KeyAttribute("episodeMusicVideoCostumes")]
		public MasterEpisodeMusicVideoCostume[] episodeMusicVideoCostumes;

		[global::MessagePack.KeyAttribute("events")]
		public MasterEvent[] events;

		

		

		

		

		

		

		[global::MessagePack.KeyAttribute("eventDeckBonuses")]
		public MasterEventDeckBonus[] eventDeckBonuses;

		[global::MessagePack.KeyAttribute("eventShuffleUnitBonuses")]
		public global::Sekai.ApiData.MasterEventShuffleUnitBonus[] eventShuffleUnitBonuses;

		[global::MessagePack.KeyAttribute("eventRarityBonusRates")]
		public MasterEventRarityBonusRate[] eventRarityBonusRates;

		[global::MessagePack.KeyAttribute("eventItems")]
		public MasterEventItem[] eventItems;

		[global::MessagePack.KeyAttribute("eventStories")]
		public MasterEventStory[] eventStories;

		[global::MessagePack.KeyAttribute("eventExchangeSummaries")]
		public MasterEventExchangeSummary[] eventExchangeSummaries;

		[global::MessagePack.KeyAttribute("preliminaryTournaments")]
		public MasterPreliminaryTournament[] preliminaryTournaments;

		[global::MessagePack.KeyAttribute("eventStoryUnits")]
		public MasterEventStoryUnit[] eventStoryUnits;

		[global::MessagePack.KeyAttribute("eventCards")]
		public MasterEventCard[] eventCards;

		[global::MessagePack.KeyAttribute("eventMusics")]
		public MasterEventMusic[] eventMusics;

		[global::MessagePack.KeyAttribute("eventBreakTimes")]
		public global::Sekai.ApiData.MasterEventBreakTime[] eventBreakTimes;

		

		

		

		[global::MessagePack.KeyAttribute("appeals")]
		public MasterAppeal[] appeals;

		[global::MessagePack.KeyAttribute("gameCharacterUnit3dMotions")]
		public MasterGameCharacterUnit3DMotion[] gameCharacterUnit3dMotions;

		[global::MessagePack.KeyAttribute("streamingLiveBgms")]
		public MasterStreamingLiveBGM[] streamingLiveBgms;

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		[global::MessagePack.KeyAttribute("virtualLiveTickets")]
		public MasterStreamingLiveTicket[] streamingLiveTickets;

		[global::MessagePack.KeyAttribute("bondsHonorWords")]
		public MasterBondsHonorWord[] bondsHonorWords;

		[global::MessagePack.KeyAttribute("honorBackgrounds")]
		public global::Sekai.ApiData.MasterHonorBackground[] honorBackgrounds;

		[global::MessagePack.KeyAttribute("honorWords")]
		public global::Sekai.ApiData.MasterHonorWord[] honorWords;

		

		

		

		

		

		

		[global::MessagePack.KeyAttribute("bondsHonors")]
		public MasterBondsHonor[] bondsHonors;

		[global::MessagePack.KeyAttribute("specialSeasons")]
		public MasterSpecialSeason[] specialSeasons;

		[global::MessagePack.KeyAttribute("specialSeasonAreas")]
		public MasterSpecialSeasonArea[] specialSeasonAreas;

		[global::MessagePack.KeyAttribute("bonds")]
		public MasterBond[] bonds;

		[global::MessagePack.KeyAttribute("bondsRewards")]
		public MasterBondsReward[] bondsRewards;

		[global::MessagePack.KeyAttribute("bondsLive2ds")]
		public MasterBondLive2d[] bondLive2ds;

		[global::MessagePack.KeyAttribute("bondsRankUpLive2ds")]
		public MasterBondRankUpLive2d[] bondRankUpLive2ds;

		[global::MessagePack.KeyAttribute("virtualBoothShops")]
		public MasterVirtualBoothShop[] virtualBoothShops;

		[global::MessagePack.KeyAttribute("clientConfigs")]
		public MasterClientConfig[] clientConfigs;

		

		[global::MessagePack.KeyAttribute("rankMatchPenalties")]
		public MasterRankMatchPenalty[] rankMatchPenalty;

		[global::MessagePack.KeyAttribute("rankMatchPlacements")]
		public MasterRankMatchPlacement[] rankMatchPlacement;

		[global::MessagePack.KeyAttribute("rankMatchBonusPointConditions")]
		public MasterRankMatchBonusPointCondition[] rankMatchBonusPointCondition;

		[global::MessagePack.KeyAttribute("rankMatchTiers")]
		public MasterRankMatchTier[] rankMatchTier;

		[global::MessagePack.KeyAttribute("rankMatchGrades")]
		public MasterRankMatchGrade[] rankMatchGrade;

		[global::MessagePack.KeyAttribute("rankMatchClasses")]
		public MasterRankMatchClass[] rankMatchClass;

		[global::MessagePack.KeyAttribute("rankMatchSeasons")]
		public MasterRankMatchSeason[] rankMatchSeason;

		[global::MessagePack.KeyAttribute("rankMatchTierBonusPoints")]
		public MasterRankMatchTierBonusPoint[] rankMatchTierBonusPoints;

		[global::MessagePack.KeyAttribute("virtualLivePamphlets")]
		public MasterVirtualLivePamphlet[] virtualLivePamphlets;

		[global::MessagePack.KeyAttribute("musicAssetVariants")]
		public MasterMusicAssetVariant[] musicAssetVariants;

		[global::MessagePack.KeyAttribute("musicCategories")]
		public global::Sekai.ApiData.MasterMusicCategory[] musicCategories;

		[global::MessagePack.KeyAttribute("musicOriginals")]
		public MasterMusicOriginal[] musicOriginals;

		[global::MessagePack.KeyAttribute("limitedTitleScreens")]
		public MasterLimitedTitleScreen[] limitedTitleScreens;

		

		

		

		

		[global::MessagePack.KeyAttribute("paidVirtualLives")]
		public MasterPaidVirtualLive[] paidVirtualLives;

		[global::MessagePack.KeyAttribute("streamingLiveArchives")]
		public MasterStreamingLiveArchive[] streamingLiveArchives;

		

		[global::MessagePack.KeyAttribute("streamingLiveCategory")]
		public MasterStreamingLiveCategory[] streamingLiveCategory;

		

		[global::MessagePack.KeyAttribute("limitedTimeMusics")]
		public global::Sekai.ApiData.MasterLimitedTimeMusic[] limitedTimeMusics;

		[global::MessagePack.KeyAttribute("worldBlooms")]
		public global::Sekai.ApiData.MasterWorldBloom[] worldBlooms;

		[global::MessagePack.KeyAttribute("virtualItemRelations")]
		public MasterVirtualItemRelation[] virtualItemRelations;

		[global::MessagePack.KeyAttribute("virtualLiveCheerMessageRelations")]
		public MasterVirtualLiveCheerMessageRelation[] virtualLiveCheerMessageRelations;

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
		public global::Sekai.ApiData.MasterCharacterArchiveVoice[] characterArchiveVoices;

		[global::MessagePack.KeyAttribute("characterArchiveVoiceTags")]
		public global::Sekai.ApiData.MasterCharacterArchiveVoiceTag[] characterArchiveVoiceTags;

		[global::MessagePack.KeyAttribute("liveClearVoices")]
		public global::Sekai.ApiData.MasterLiveClearVoice[] liveClearVoices;

		

		[global::MessagePack.KeyAttribute("materialAutoExchangeMusicVocals")]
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
		public global::Sekai.ApiData.MasterEventTotalPowerLimit[] eventTotalPowerLimits;

		[global::MessagePack.KeyAttribute("virtualLiveGroups")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterVirtualLiveGroup> virtualLiveGroups;

		[global::MessagePack.KeyAttribute("virtualLiveTransitionItems")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterVirtualLiveTransitionItem> virtualLiveTransitionItems;

		[global::MessagePack.KeyAttribute("collaborationModes")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterCollaborationMode> collaborationModes;

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		[global::MessagePack.KeyAttribute("penlightUnits")]
		public global::Sekai.ApiData.MasterPenlightUnit[] penlightUnits;

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		public void SetMasterDataResponseIfNeeded(SuiteMaster cacheMaster)
		{
			if (gameCharacters == null)
			{
				gameCharacters = cacheMaster.gameCharacters;
			}
			if (outsideCharacters == null)
			{
				outsideCharacters = cacheMaster.outsideCharacters;
			}
			if (unitProfiles == null)
			{
				unitProfiles = cacheMaster.unitProfiles;
			}
			if (actionSets == null)
			{
				actionSets = cacheMaster.actionSets;
			}
			if (areas == null)
			{
				areas = cacheMaster.areas;
			}
			if (character2ds == null)
			{
				character2ds = cacheMaster.character2ds;
			}
			if (cards == null)
			{
				cards = cacheMaster.cards;
			}
			if (skills == null)
			{
				skills = cacheMaster.skills;
			}
			if (cardEpisodes == null)
			{
				cardEpisodes = cacheMaster.cardEpisodes;
			}
			if (cardRarities == null)
			{
				cardRarities = cacheMaster.cardRarities;
			}
			if (cardSupplies == null)
			{
				cardSupplies = cacheMaster.cardSupplies;
			}
			if (cardSupplyGroups == null)
			{
				cardSupplyGroups = cacheMaster.cardSupplyGroups;
			}
			if (musics == null)
			{
				musics = cacheMaster.musics;
			}
			if (musicTags == null)
			{
				musicTags = cacheMaster.musicTags;
			}
			if (musicCollaborations == null)
			{
				musicCollaborations = cacheMaster.musicCollaborations;
			}
			if (musicDifficulties == null)
			{
				musicDifficulties = cacheMaster.musicDifficulties;
			}
			if (musicVocals == null)
			{
				musicVocals = cacheMaster.musicVocals;
			}
			if (musicAchievements == null)
			{
				musicAchievements = cacheMaster.musicAchievements;
			}
			if (musicArtists == null)
			{
				musicArtists = cacheMaster.musicArtists;
			}
			if (limitedTimeMusics == null)
			{
				limitedTimeMusics = cacheMaster.limitedTimeMusics;
			}
			if (musicDanceMembers == null)
			{
				musicDanceMembers = cacheMaster.musicDanceMembers;
			}
			if (musicVideoCharacters == null)
			{
				musicVideoCharacters = cacheMaster.musicVideoCharacters;
			}
			if (releaseConditions == null)
			{
				releaseConditions = cacheMaster.releaseConditions;
			}
			if (playLevelScores == null)
			{
				playLevelScores = cacheMaster.playLevelScores;
			}
			if (shops == null)
			{
				shops = cacheMaster.shops;
			}
			
			if (costume3dShopItems == null)
			{
				costume3dShopItems = cacheMaster.costume3dShopItems;
			}
			if (areaItems == null)
			{
				areaItems = cacheMaster.areaItems;
			}
			if (areaItemLevels == null)
			{
				areaItemLevels = cacheMaster.areaItemLevels;
			}
			if (materials == null)
			{
				materials = cacheMaster.materials;
			}
			if (ingamePlayLevels == null)
			{
				ingamePlayLevels = cacheMaster.ingamePlayLevels;
			}
			
			
			
			if (ingameCutins == null)
			{
				ingameCutins = cacheMaster.ingameCutins;
			}
			if (ingameCutinCharacters == null)
			{
				ingameCutinCharacters = cacheMaster.ingameCutinCharacters;
			}
			
			
			
			
			
			
			
			
			
			
			
			
			if (practiceTickets == null)
			{
				practiceTickets = cacheMaster.practiceTickets;
			}
			if (skillPracticeTickets == null)
			{
				skillPracticeTickets = cacheMaster.skillPracticeTickets;
			}
			if (levels == null)
			{
				levels = cacheMaster.levels;
			}
			if (unitStoryEpisodeGroups == null)
			{
				unitStoryEpisodeGroups = cacheMaster.unitStoryEpisodeGroups;
			}
			if (unitStories == null)
			{
				unitStories = cacheMaster.unitStories;
			}
			if (specialStories == null)
			{
				specialStories = cacheMaster.specialStories;
			}
			if (configs == null)
			{
				configs = cacheMaster.configs;
			}
			if (costume3ds == null)
			{
				costume3ds = cacheMaster.costume3ds;
			}
			if (costume3dModels == null)
			{
				costume3dModels = cacheMaster.costume3dModels;
			}
			if (costume3dModelNotAvailablePatterns == null)
			{
				costume3dModelNotAvailablePatterns = cacheMaster.costume3dModelNotAvailablePatterns;
			}
			if (costume3dModelDefaultHairs == null)
			{
				costume3dModelDefaultHairs = cacheMaster.costume3dModelDefaultHairs;
			}
			if (cardCostume3ds == null)
			{
				cardCostume3ds = cacheMaster.cardCostume3ds;
			}
			if (costume2ds == null)
			{
				costume2ds = cacheMaster.costume2ds;
			}
			
			if (topics == null)
			{
				topics = cacheMaster.topics;
			}
			if (ruleSlides == null)
			{
				ruleSlides = cacheMaster.ruleSlides;
			}
			if (liveStages == null)
			{
				liveStages = cacheMaster.liveStages;
			}
			
			if (masterLessons == null)
			{
				masterLessons = cacheMaster.masterLessons;
			}
			if (masterLessonRewards == null)
			{
				masterLessonRewards = cacheMaster.masterLessonRewards;
			}
			if (cardSkillCosts == null)
			{
				cardSkillCosts = cacheMaster.cardSkillCosts;
			}
			if (cardExchangeResources == null)
			{
				cardExchangeResources = cacheMaster.cardExchangeResources;
			}
			if (materialExchangeSummaries == null)
			{
				materialExchangeSummaries = cacheMaster.materialExchangeSummaries;
			}
			if (homeExchangeButtons == null)
			{
				homeExchangeButtons = cacheMaster.homeExchangeButtons;
			}
			if (jewelBehaviors == null)
			{
				jewelBehaviors = cacheMaster.jewelBehaviors;
			}
			
			if (googleAchievements == null)
			{
				googleAchievements = cacheMaster.googleAchievements;
			}
			if (stamps == null)
			{
				stamps = cacheMaster.stamps;
			}
			if (characterRanks == null)
			{
				characterRanks = cacheMaster.characterRanks;
			}
			
			if (systemLive2ds == null)
			{
				systemLive2ds = cacheMaster.systemLive2ds;
			}
			
			
			
			
			
			
			
			
			
			if (penlights == null)
			{
				penlights = cacheMaster.penlights;
			}
			if (penlightColors == null)
			{
				penlightColors = cacheMaster.penlightColors;
			}
			if (resourceBoxes == null)
			{
				resourceBoxes = cacheMaster.resourceBoxes;
			}
			if (areaPlaylists == null)
			{
				areaPlaylists = cacheMaster.areaPlaylists;
			}
			if (tips == null)
			{
				tips = cacheMaster.tips;
			}
			
			
			if (playerRankRewards == null)
			{
				playerRankRewards = cacheMaster.playerRankRewards;
			}
			if (characterProfiles == null)
			{
				characterProfiles = cacheMaster.characterProfiles;
			}
			if (honors == null)
			{
				honors = cacheMaster.honors;
			}
			if (honorGroups == null)
			{
				honorGroups = cacheMaster.honorGroups;
			}
			if (challengeLives == null)
			{
				challengeLives = cacheMaster.challengeLives;
			}
			if (challengeLiveDecks == null)
			{
				challengeLiveDecks = cacheMaster.challengeLiveDecks;
			}
			if (challengeLiveStages == null)
			{
				challengeLiveStages = cacheMaster.challengeLiveStages;
			}
			if (challengeLiveStageExs == null)
			{
				challengeLiveStageExs = cacheMaster.challengeLiveStageExs;
			}
			if (challengeLiveHighScoreRewards == null)
			{
				challengeLiveHighScoreRewards = cacheMaster.challengeLiveHighScoreRewards;
			}
			if (challengeLiveCharacters == null)
			{
				challengeLiveCharacters = cacheMaster.challengeLiveCharacters;
			}
			if (challengeLivePlayDayRewardPeriods == null)
			{
				challengeLivePlayDayRewardPeriods = cacheMaster.challengeLivePlayDayRewardPeriods;
			}
			if (virtualLives == null)
			{
				virtualLives = cacheMaster.virtualLives;
			}
			if (virtualLiveGroups == null)
			{
				virtualLiveGroups = cacheMaster.virtualLiveGroups;
			}
			if (virtualLiveCheerMessages == null)
			{
				virtualLiveCheerMessages = cacheMaster.virtualLiveCheerMessages;
			}
			if (virtualLiveTransitionItems == null)
			{
				virtualLiveTransitionItems = cacheMaster.virtualLiveTransitionItems;
			}
			
			if (virtualLiveCheerMessageDisplayLimits == null)
			{
				virtualLiveCheerMessageDisplayLimits = cacheMaster.virtualLiveCheerMessageDisplayLimits;
			}
			if (gameCharacterUnits == null)
			{
				gameCharacterUnits = cacheMaster.gameCharacterUnits;
			}
			if (wordings == null)
			{
				wordings = cacheMaster.wordings;
			}
			if (avatarAccessories == null)
			{
				avatarAccessories = cacheMaster.avatarAccessories;
			}
			if (avatarCostumes == null)
			{
				avatarCostumes = cacheMaster.avatarCostumes;
			}
			if (avatarMotions == null)
			{
				avatarMotions = cacheMaster.avatarMotions;
			}
			if (avatarSkinColors == null)
			{
				avatarSkinColors = cacheMaster.avatarSkinColors;
			}
			if (avatarCoordinates == null)
			{
				avatarCoordinates = cacheMaster.avatarCoordinates;
			}
			if (virtualShops == null)
			{
				virtualShops = cacheMaster.virtualShops;
			}
			if (virtualItems == null)
			{
				virtualItems = cacheMaster.virtualItems;
			}
			if (ngWords == null)
			{
				ngWords = cacheMaster.ngWords;
			}
			if (character3ds == null)
			{
				character3ds = cacheMaster.character3ds;
			}
			
			
			
			if (billingProducts == null)
			{
				billingProducts = cacheMaster.billingProducts;
			}
			
			
			
			
			
			
			
			
			
			if (facilities == null)
			{
				facilities = cacheMaster.facilities;
			}
			
			if (episodeCharacters == null)
			{
				episodeCharacters = cacheMaster.episodeCharacters;
			}
			if (episodeBackgroundMusics == null)
			{
				episodeBackgroundMusics = cacheMaster.episodeBackgroundMusics;
			}
			if (episodeMusicVideoCostumes == null)
			{
				episodeMusicVideoCostumes = cacheMaster.episodeMusicVideoCostumes;
			}
			if (events == null)
			{
				events = cacheMaster.events;
			}
			
			
			
			
			
			
			if (eventDeckBonuses == null)
			{
				eventDeckBonuses = cacheMaster.eventDeckBonuses;
			}
			if (eventShuffleUnitBonuses == null)
			{
				eventShuffleUnitBonuses = cacheMaster.eventShuffleUnitBonuses;
			}
			if (eventRarityBonusRates == null)
			{
				eventRarityBonusRates = cacheMaster.eventRarityBonusRates;
			}
			if (eventItems == null)
			{
				eventItems = cacheMaster.eventItems;
			}
			if (eventStories == null)
			{
				eventStories = cacheMaster.eventStories;
			}
			if (eventExchangeSummaries == null)
			{
				eventExchangeSummaries = cacheMaster.eventExchangeSummaries;
			}
			if (preliminaryTournaments == null)
			{
				preliminaryTournaments = cacheMaster.preliminaryTournaments;
			}
			if (eventStoryUnits == null)
			{
				eventStoryUnits = cacheMaster.eventStoryUnits;
			}
			if (eventCards == null)
			{
				eventCards = cacheMaster.eventCards;
			}
			if (eventMusics == null)
			{
				eventMusics = cacheMaster.eventMusics;
			}
			if (eventBreakTimes == null)
			{
				eventBreakTimes = cacheMaster.eventBreakTimes;
			}
			
			
			
			if (appeals == null)
			{
				appeals = cacheMaster.appeals;
			}
			if (gameCharacterUnit3dMotions == null)
			{
				gameCharacterUnit3dMotions = cacheMaster.gameCharacterUnit3dMotions;
			}
			if (streamingLiveBgms == null)
			{
				streamingLiveBgms = cacheMaster.streamingLiveBgms;
			}
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			if (streamingLiveTickets == null)
			{
				streamingLiveTickets = cacheMaster.streamingLiveTickets;
			}
			if (bondsHonorWords == null)
			{
				bondsHonorWords = cacheMaster.bondsHonorWords;
			}
			if (honorBackgrounds == null)
			{
				honorBackgrounds = cacheMaster.honorBackgrounds;
			}
			if (honorWords == null)
			{
				honorWords = cacheMaster.honorWords;
			}
			
			
			
			
			
			
			if (bondsHonors == null)
			{
				bondsHonors = cacheMaster.bondsHonors;
			}
			if (specialSeasons == null)
			{
				specialSeasons = cacheMaster.specialSeasons;
			}
			if (specialSeasonAreas == null)
			{
				specialSeasonAreas = cacheMaster.specialSeasonAreas;
			}
			if (bonds == null)
			{
				bonds = cacheMaster.bonds;
			}
			if (bondsRewards == null)
			{
				bondsRewards = cacheMaster.bondsRewards;
			}
			if (bondLive2ds == null)
			{
				bondLive2ds = cacheMaster.bondLive2ds;
			}
			if (bondRankUpLive2ds == null)
			{
				bondRankUpLive2ds = cacheMaster.bondRankUpLive2ds;
			}
			if (virtualBoothShops == null)
			{
				virtualBoothShops = cacheMaster.virtualBoothShops;
			}
			if (clientConfigs == null)
			{
				clientConfigs = cacheMaster.clientConfigs;
			}
			
			if (rankMatchPenalty == null)
			{
				rankMatchPenalty = cacheMaster.rankMatchPenalty;
			}
			if (rankMatchPlacement == null)
			{
				rankMatchPlacement = cacheMaster.rankMatchPlacement;
			}
			if (rankMatchBonusPointCondition == null)
			{
				rankMatchBonusPointCondition = cacheMaster.rankMatchBonusPointCondition;
			}
			if (rankMatchTier == null)
			{
				rankMatchTier = cacheMaster.rankMatchTier;
			}
			if (rankMatchGrade == null)
			{
				rankMatchGrade = cacheMaster.rankMatchGrade;
			}
			if (rankMatchClass == null)
			{
				rankMatchClass = cacheMaster.rankMatchClass;
			}
			if (rankMatchSeason == null)
			{
				rankMatchSeason = cacheMaster.rankMatchSeason;
			}
			if (rankMatchTierBonusPoints == null)
			{
				rankMatchTierBonusPoints = cacheMaster.rankMatchTierBonusPoints;
			}
			if (virtualLivePamphlets == null)
			{
				virtualLivePamphlets = cacheMaster.virtualLivePamphlets;
			}
			if (musicAssetVariants == null)
			{
				musicAssetVariants = cacheMaster.musicAssetVariants;
			}
			if (musicCategories == null)
			{
				musicCategories = cacheMaster.musicCategories;
			}
			if (musicOriginals == null)
			{
				musicOriginals = cacheMaster.musicOriginals;
			}
			if (limitedTitleScreens == null)
			{
				limitedTitleScreens = cacheMaster.limitedTitleScreens;
			}
			
			
			
			
			if (paidVirtualLives == null)
			{
				paidVirtualLives = cacheMaster.paidVirtualLives;
			}
			if (streamingLiveArchives == null)
			{
				streamingLiveArchives = cacheMaster.streamingLiveArchives;
			}
			
			if (streamingLiveCategory == null)
			{
				streamingLiveCategory = cacheMaster.streamingLiveCategory;
			}
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			if (penlightUnits == null)
			{
				penlightUnits = cacheMaster.penlightUnits;
			}
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			if (virtualItemRelations == null)
			{
				virtualItemRelations = cacheMaster.virtualItemRelations;
			}
			if (virtualLiveCheerMessageRelations == null)
			{
				virtualLiveCheerMessageRelations = cacheMaster.virtualLiveCheerMessageRelations;
			}
			if (worldBlooms == null)
			{
				worldBlooms = cacheMaster.worldBlooms;
			}
			if (another3dmvCutIns == null)
			{
				another3dmvCutIns = cacheMaster.another3dmvCutIns;
			}
			if (worldBloomSupportDeckBonuses == null)
			{
				worldBloomSupportDeckBonuses = cacheMaster.worldBloomSupportDeckBonuses;
			}
			
			if (subGameCharacters == null)
			{
				subGameCharacters = cacheMaster.subGameCharacters;
			}
			if (cardExtras == null)
			{
				cardExtras = cacheMaster.cardExtras;
			}
			if (musicSoundTracks == null)
			{
				musicSoundTracks = cacheMaster.musicSoundTracks;
			}
			if (musicSoundTrackCategories == null)
			{
				musicSoundTrackCategories = cacheMaster.musicSoundTrackCategories;
			}
			
			if (characterArchiveVoices == null)
			{
				characterArchiveVoices = cacheMaster.characterArchiveVoices;
			}
			if (characterArchiveVoiceTags == null)
			{
				characterArchiveVoiceTags = cacheMaster.characterArchiveVoiceTags;
			}
			if (liveClearVoices == null)
			{
				liveClearVoices = cacheMaster.liveClearVoices;
			}
			
			
			if (materialAutoExchangeMusicVocals == null)
			{
				materialAutoExchangeMusicVocals = cacheMaster.materialAutoExchangeMusicVocals;
			}
			if (areaSpiritWorldTrees == null)
			{
				areaSpiritWorldTrees = cacheMaster.areaSpiritWorldTrees;
			}
			if (areaDecorations == null)
			{
				areaDecorations = cacheMaster.areaDecorations;
			}
			
			
			
			
			if (serialCodeCampaigns == null)
			{
				serialCodeCampaigns = cacheMaster.serialCodeCampaigns;
			}
			if (serialCodeItems == null)
			{
				serialCodeItems = cacheMaster.serialCodeItems;
			}
			
			
			
			if (subGameCharacterPenlightColors == null)
			{
				subGameCharacterPenlightColors = cacheMaster.subGameCharacterPenlightColors;
			}
			
			if (worldBloomSupportDeckUnitEventLimitedBonuses == null)
			{
				worldBloomSupportDeckUnitEventLimitedBonuses = cacheMaster.worldBloomSupportDeckUnitEventLimitedBonuses;
			}
			if (playerFrames == null)
			{
				playerFrames = cacheMaster.playerFrames;
			}
			if (playerFrameGroups == null)
			{
				playerFrameGroups = cacheMaster.playerFrameGroups;
			}
			if (playerFrameParts == null)
			{
				playerFrameParts = cacheMaster.playerFrameParts;
			}
			
			
			if (worldBloomCostume2ds == null)
			{
				worldBloomCostume2ds = cacheMaster.worldBloomCostume2ds;
			}
			if (oneTimeBehaviors == null)
			{
				oneTimeBehaviors = cacheMaster.oneTimeBehaviors;
			}
			if (eventHonorBonuses == null)
			{
				eventHonorBonuses = cacheMaster.eventHonorBonuses;
			}
			if (eventSkillScoreUpLimits == null)
			{
				eventSkillScoreUpLimits = cacheMaster.eventSkillScoreUpLimits;
			}
			if (eventCardBonusLimits == null)
			{
				eventCardBonusLimits = cacheMaster.eventCardBonusLimits;
			}
			
			if (eventTotalPowerLimits == null)
			{
				eventTotalPowerLimits = cacheMaster.eventTotalPowerLimits;
			}
			
			
			
			
			
			
			
			
			
			
			if (collaborationModes == null)
			{
				collaborationModes = cacheMaster.collaborationModes;
			}
			
			
			
			
		}
	}
}
