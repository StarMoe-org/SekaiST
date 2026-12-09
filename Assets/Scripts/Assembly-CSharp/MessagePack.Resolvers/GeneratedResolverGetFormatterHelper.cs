using System;
using System.Collections.Generic;
using CP;
using MessagePack.Formatters;
using MessagePack.Formatters.CP;
using MessagePack.Formatters.Sekai;
using MessagePack.Formatters.Sekai.ApiData;
using MessagePack.Formatters.Sekai.ImageCache;
using Sekai;
using Sekai.ApiData;
using Sekai.ImageCache;
using Sekai.Live;
using Sekai.Mysekai;
using UnityEngine;

namespace MessagePack.Resolvers
{
	internal static class GeneratedResolverGetFormatterHelper
	{
		private static readonly global::System.Collections.Generic.Dictionary<global::System.Type, int> lookup;

		static GeneratedResolverGetFormatterHelper()
		{
			lookup = new global::System.Collections.Generic.Dictionary<global::System.Type, int>(2879)
			{
				{
					typeof(global::Sekai.UserResource[]),
					0
				},
				{
					typeof(global::Sekai.ClientErrorResponse),
					2787
				},
				{
					typeof(global::Sekai.PatchStoryEpisodeBookmarkRequest),
					1585
				},
				{
					typeof(global::Sekai.StoryEpisodeBookmarkResponse),
					1583
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMaterialExchangeCost>),
					1
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMaterialExchangeRelationChild>),
					2
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMaterialExchangeRelationParent>),
					3
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserStampFavoriteTab>),
					4
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserStampFavorite>),
					5
				},
				{
					typeof(global::System.Collections.Generic.List<int>),
					6
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserResource>),
					7
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserGamedata.PaidUnitPrice>),
					8
				},
				{
					typeof(global::Sekai.UserActionSet[]),
					9
				},
				{
					typeof(global::Sekai.UserAreaItem[]),
					10
				},
				{
					typeof(global::Sekai.UserArea[]),
					11
				},
				{
					typeof(global::Sekai.UserCardEpisode[]),
					12
				},
				{
					typeof(global::Sekai.UserCard[]),
					13
				},
				{
					typeof(global::Sekai.UserBonds[]),
					14
				},
				{
					typeof(global::Sekai.UserDeck[]),
					15
				},
				{
					typeof(global::Sekai.UserMusic[]),
					16
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserMusicVocal>),
					17
				},
				{
					typeof(global::Sekai.UserMusicResult[]),
					18
				},
				{
					typeof(global::Sekai.UserShop[]),
					20
				},
				{
					typeof(global::Sekai.UserPracticeTicket[]),
					21
				},
				{
					typeof(global::Sekai.UserSkillPracticeTicket[]),
					22
				},
				{
					typeof(global::Sekai.UserMaterial[]),
					23
				},
				{
					typeof(global::Sekai.ApiData.UserVirtualItem[]),
					24
				},
				{
					typeof(global::Sekai.ApiData.UserVirtualLiveTotalCheerPointReward[]),
					25
				},
				{
					typeof(global::Sekai.UserEpisodeStatus[]),
					28
				},
				{
					typeof(global::Sekai.UserUnit[]),
					29
				},
				{
					typeof(global::Sekai.UserCostume3DStatus[]),
					31
				},
				{
					typeof(global::Sekai.UserCharacterCostume3D[]),
					33
				},
				{
					typeof(global::Sekai.UserTopic[]),
					34
				},
				{
					typeof(global::Sekai.UserHomeBanner[]),
					35
				},
				{
					typeof(global::Sekai.UserMaterialExchange[]),
					36
				},
				{
					typeof(global::Sekai.UserStamp[]),
					41
				},
				{
					typeof(global::Sekai.UserStampFavoriteTabs[]),
					42
				},
				{
					typeof(global::Sekai.UserStampFavorite[]),
					43
				},
				{
					typeof(global::Sekai.UserCharacter[]),
					44
				},
				{
					typeof(global::Sekai.UserFixCostume[]),
					53
				},
				{
					typeof(global::Sekai.UserHonor[]),
					54
				},
				{
					typeof(global::Sekai.UserProfileHonor[]),
					56
				},
				{
					typeof(global::Sekai.UserChallengeLivePlayStatus[]),
					57
				},
				{
					typeof(global::Sekai.UserChallengeLiveSoloDeck[]),
					58
				},
				{
					typeof(global::Sekai.UserChallengeLiveSoloResult[]),
					59
				},
				{
					typeof(global::Sekai.UserChallengeLiveSoloStage[]),
					60
				},
				{
					typeof(global::Sekai.UserChallengeLiveHighScoreReward[]),
					61
				},
				{
					typeof(global::Sekai.UserCharacterLiveUsageCount[]),
					62
				},
				{
					typeof(global::Sekai.UserOneTimeBehavior[]),
					63
				},
				{
					typeof(global::Sekai.UserNews[]),
					64
				},
				{
					typeof(global::Sekai.UserVirtualShop[]),
					66
				},
				{
					typeof(global::Sekai.UserVirtualLiveScheduleStatus[]),
					67
				},
				{
					typeof(global::Sekai.UserArchiveVirtualLiveStatus[]),
					69
				},
				{
					typeof(global::Sekai.UserVirtualLiveReward[]),
					70
				},
				{
					typeof(global::Sekai.UserAvatarAccessory[]),
					75
				},
				{
					typeof(global::Sekai.UserAvatarCostume[]),
					76
				},
				{
					typeof(global::Sekai.UserAvatarSkinColor[]),
					77
				},
				{
					typeof(global::Sekai.UserAvatarCoordinate[]),
					78
				},
				{
					typeof(global::Sekai.UserAvatarMotion[]),
					79
				},
				{
					typeof(global::Sekai.UserAvatarMotionFavorite[]),
					80
				},
				{
					typeof(global::Sekai.UserPenlight[]),
					81
				},
				{
					typeof(global::Sekai.UserReleaseCondition[]),
					84
				},
				{
					typeof(global::Sekai.UserEvent[]),
					85
				},
				{
					typeof(global::Sekai.UserEventItem[]),
					86
				},
				{
					typeof(global::Sekai.UserEventEpisodeStatus[]),
					87
				},
				{
					typeof(global::Sekai.UserEventExchange[]),
					88
				},
				{
					typeof(global::Sekai.UserArchiveEventEpisodeStatus[]),
					90
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.PlayerFramePartsLayoutItem>),
					91
				},
				{
					typeof(global::Sekai.ApiData.UserPlayerFrame[]),
					92
				},
				{
					typeof(global::Sekai.UserMusicAchievement[]),
					100
				},
				{
					typeof(global::Sekai.UserStreamingLiveTicket[]),
					114
				},
				{
					typeof(global::Sekai.UserUsedStreamingLiveTickets[]),
					115
				},
				{
					typeof(global::Sekai.UserVirtualLivePamphlet[]),
					116
				},
				{
					typeof(global::Sekai.UserUnprocessedOrder[]),
					117
				},
				{
					typeof(global::Sekai.UserBondsHonor[]),
					123
				},
				{
					typeof(global::Sekai.UserBondsHonorWord[]),
					124
				},
				{
					typeof(global::Sekai.ApiData.UserHonorBackground[]),
					125
				},
				{
					typeof(global::Sekai.ApiData.UserHonorWord[]),
					126
				},
				{
					typeof(global::Sekai.UserRankMatchSeason[]),
					128
				},
				{
					typeof(global::Sekai.UserBlockData[]),
					132
				},
				{
					typeof(global::Sekai.UserMusicMyList[]),
					134
				},
				{
					typeof(global::Sekai.UserOfflineEvent[]),
					136
				},
				{
					typeof(global::Sekai.UserPaidVirtualLiveStatus[]),
					137
				},
				{
					typeof(global::Sekai.UserBookmarkedStory[]),
					139
				},
				{
					typeof(global::Sekai.UserEventArchiveCompleteReadReward[]),
					140
				},
				{
					typeof(global::Sekai.ApiData.UserSerialCodeItem[]),
					141
				},
				{
					typeof(global::Sekai.ApiData.UserWorldBloomSupportDeck[]),
					180
				},
				{
					typeof(global::Sekai.ApiData.UserWorldBloom[]),
					181
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserPlatforms>),
					182
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserVirtualLiveTransitionItem>),
					188
				},
				{
					typeof(global::Sekai.MasterVirtualLiveSetlist[]),
					193
				},
				{
					typeof(global::Sekai.MasterVirtualLiveSchedule[]),
					194
				},
				{
					typeof(global::Sekai.MasterVirtualLiveCharacter[]),
					196
				},
				{
					typeof(global::Sekai.MasterVirtualLiveReward[]),
					197
				},
				{
					typeof(global::Sekai.MasterVirtualLiveCheerPointReward[]),
					198
				},
				{
					typeof(global::Sekai.ApiData.MasterVirtualLiveTotalCheerPointReward[]),
					199
				},
				{
					typeof(global::Sekai.MasterVirtualItem[]),
					200
				},
				{
					typeof(global::Sekai.MasterVirtualLiveAppeal[]),
					201
				},
				{
					typeof(global::Sekai.MasterVirtualLiveBackgroundMusic[]),
					202
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLive>),
					203
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveSchedule>),
					204
				},
				{
					typeof(global::Sekai.MusicSelectMVFilterType[]),
					206
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, byte[]>),
					207
				},
				{
					typeof(global::System.Collections.Generic.List<string>),
					209
				},
				{
					typeof(global::System.Collections.Generic.KeyValuePair<int, int>),
					211
				},
				{
					typeof(global::Sekai.UserStoryEpisodeBookmark[]),
					212
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserPlayerFrameAttach>),
					216
				},
				{
					typeof(global::Sekai.MasterRankMatchSeasonPlayableTime[]),
					217
				},
				{
					typeof(global::Sekai.MasterRankMatchSeasonTierMusic[]),
					218
				},
				{
					typeof(global::Sekai.MasterRankMatchSeasonTierReward[]),
					219
				},
				{
					typeof(global::Sekai.MasterRankMatchSeasonTierMusicPlayLevels[]),
					220
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, string>),
					224
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicSettingData>),
					225
				},
				{
					typeof(global::System.Collections.Generic.List<long>),
					230
				},
				{
					typeof(global::Sekai.MasterSpecialStoryEpisode[]),
					233
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.UserDeck>),
					237
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserCharacterCostume3D>),
					238
				},
				{
					typeof(global::Sekai.MasterUnitStoryEpisode[]),
					241
				},
				{
					typeof(global::Sekai.MasterUnitStoryChapter[]),
					242
				},
				{
					typeof(global::System.Collections.Generic.HashSet<int>),
					245
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserStamp>),
					246
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetBundleElement>),
					248
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetBundleElement>>),
					249
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetBundleClientMetaElement>),
					250
				},
				{
					typeof(global::Sekai.RuleAgreements[]),
					251
				},
				{
					typeof(global::Sekai.MasterHonorLevel[]),
					252
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserStampUseHistory>),
					254
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<int>>),
					257
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.DeckCardOrderEntry>),
					258
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.DeckCardOrderEntry>>),
					259
				},
				{
					typeof(global::Sekai.CardRarityFilterType[]),
					264
				},
				{
					typeof(global::Sekai.SkillFilterType[]),
					265
				},
				{
					typeof(global::Sekai.CardList.FilterCostumeType[]),
					266
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.CharaTicketItemFilterDialog.SettingData>),
					267
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, int>),
					269
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, long>),
					270
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MVCacheEntry>),
					271
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<long, long>),
					273
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, bool>),
					275
				},
				{
					typeof(global::Sekai.VLVisibleAvatar?),
					281
				},
				{
					typeof(global::Sekai.VLQuality?),
					282
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserInvitation>),
					289
				},
				{
					typeof(global::Sekai.UnitUpdateExpResult[]),
					290
				},
				{
					typeof(global::Sekai.SystemAppVersion[]),
					291
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterIngameCutinCharacters>),
					292
				},
				{
					typeof(global::Sekai.MasterCardParameter[]),
					295
				},
				{
					typeof(global::Sekai.MasterSpecialTrainingCost[]),
					296
				},
				{
					typeof(global::Sekai.MasterMasterLessonAchieveResource[]),
					297
				},
				{
					typeof(global::Sekai.MasterCardExchangeResource[]),
					298
				},
				{
					typeof(global::Sekai.MasterPaidVirtualLiveShopCost[]),
					299
				},
				{
					typeof(global::Sekai.DeckCardUpdateExpResult[]),
					300
				},
				{
					typeof(global::Sekai.UserBondsUpdateExpResult[]),
					301
				},
				{
					typeof(global::Sekai.MasterMusicDifficulty[]),
					305
				},
				{
					typeof(global::Sekai.MasterMusicVocalCharacter[]),
					306
				},
				{
					typeof(global::Sekai.MasterMusicVocal[]),
					307
				},
				{
					typeof(global::Sekai.MasterMusicAchievement[]),
					308
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterMusicVideoCharacter>),
					309
				},
				{
					typeof(global::Sekai.ResourceBoxDetail[]),
					313
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<global::Sekai.CardSupplyType, bool>),
					317
				},
				{
					typeof(global::Sekai.UserMvDeck[]),
					318
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<string, int>),
					326
				},
				{
					typeof(global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<string, int>>),
					327
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserEvent>),
					336
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserEventItem>),
					337
				},
				{
					typeof(global::Sekai.MasterGameCharacter[]),
					348
				},
				{
					typeof(global::Sekai.MasterOutsideCharacter[]),
					349
				},
				{
					typeof(global::Sekai.MasterUnitProfile[]),
					350
				},
				{
					typeof(global::Sekai.MasterActionSet[]),
					351
				},
				{
					typeof(global::Sekai.MasterArea[]),
					352
				},
				{
					typeof(global::Sekai.MasterCharacter2D[]),
					353
				},
				{
					typeof(global::Sekai.MasterCard[]),
					354
				},
				{
					typeof(global::Sekai.MasterSkillEffectDetail[]),
					355
				},
				{
					typeof(global::Sekai.MasterSkillEffect[]),
					356
				},
				{
					typeof(global::Sekai.MasterSkill[]),
					357
				},
				{
					typeof(global::Sekai.MasterCardEpisode[]),
					358
				},
				{
					typeof(global::Sekai.MasterCardRarity[]),
					359
				},
				{
					typeof(global::Sekai.ApiData.MasterCardSupply[]),
					360
				},
				{
					typeof(global::Sekai.ApiData.MasterCardSupplyGroup[]),
					361
				},
				{
					typeof(global::Sekai.MasterMusic[]),
					362
				},
				{
					typeof(global::Sekai.MasterMusicArtist[]),
					363
				},
				{
					typeof(global::Sekai.MasterMusicTag[]),
					364
				},
				{
					typeof(global::Sekai.MasterMusicCollaboration[]),
					365
				},
				{
					typeof(global::Sekai.MasterMusicDanceMembers[]),
					366
				},
				{
					typeof(global::Sekai.MasterMusicVideoCharacter[]),
					367
				},
				{
					typeof(global::Sekai.MasterReleaseCondition[]),
					368
				},
				{
					typeof(global::Sekai.MasterPlayLevelScore[]),
					369
				},
				{
					typeof(global::Sekai.MasterShop[]),
					370
				},
				{
					typeof(global::Sekai.MasterCostume3DShopItem[]),
					372
				},
				{
					typeof(global::Sekai.MasterAreaItem[]),
					373
				},
				{
					typeof(global::Sekai.MasterAreaItemLevel[]),
					374
				},
				{
					typeof(global::Sekai.MasterMaterial[]),
					375
				},
				{
					typeof(global::Sekai.MasterIngamePlayLevels[]),
					376
				},
				{
					typeof(global::Sekai.MasterIngameCutins[]),
					380
				},
				{
					typeof(global::Sekai.MasterIngameCutinCharacters[]),
					381
				},
				{
					typeof(global::Sekai.MasterPracticeTicket[]),
					399
				},
				{
					typeof(global::Sekai.MasterSkillPracticeTicket[]),
					400
				},
				{
					typeof(global::Sekai.MasterLevel[]),
					401
				},
				{
					typeof(global::Sekai.MasterUnitStoryEpisodeGroup[]),
					402
				},
				{
					typeof(global::Sekai.MasterUnitStory[]),
					403
				},
				{
					typeof(global::Sekai.MasterSpecialStory[]),
					404
				},
				{
					typeof(Sekai.MasterConfig[]),
					405
				},
				{
					typeof(global::Sekai.MasterCostume3D[]),
					406
				},
				{
					typeof(global::Sekai.MasterCostume3DModel[]),
					407
				},
				{
					typeof(global::Sekai.ApiData.MasterCostume3dModelNotAvailablePattern[]),
					408
				},
				{
					typeof(global::Sekai.ApiData.MasterCostume3dModelDefaultHair[]),
					409
				},
				{
					typeof(global::Sekai.MasterCardCostume3D[]),
					410
				},
				{
					typeof(global::Sekai.ApiData.MasterCostume2d[]),
					411
				},
				{
					typeof(global::Sekai.MasterTopic[]),
					413
				},
				{
					typeof(global::Sekai.MasterRuleSlide[]),
					414
				},
				{
					typeof(global::Sekai.MasterLiveStage[]),
					415
				},
				{
					typeof(global::Sekai.MasterLessonCost[]),
					417
				},
				{
					typeof(global::Sekai.MasterMasterLesson[]),
					418
				},
				{
					typeof(global::Sekai.MasterMasterLessonReward[]),
					419
				},
				{
					typeof(global::Sekai.MasterCardSkillCost[]),
					420
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMaterialExchange>),
					421
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterMaterialExchangeSummary>),
					424
				},
				{
					typeof(global::Sekai.ApiData.MasterHomeExchangeButton[]),
					425
				},
				{
					typeof(global::Sekai.MasterJewelBehavior[]),
					426
				},
				{
					typeof(global::Sekai.ApiData.MasterGoogleAchievement[]),
					428
				},
				{
					typeof(global::Sekai.MasterStamp[]),
					429
				},
				{
					typeof(global::Sekai.CharacterRankAchieveResource[]),
					430
				},
				{
					typeof(global::Sekai.MasterCharacterRank[]),
					431
				},
				{
					typeof(global::Sekai.MasterSystemLive2D[]),
					433
				},
				{
					typeof(global::Sekai.MasterPenlight[]),
					444
				},
				{
					typeof(global::Sekai.MasterPenlightColor[]),
					445
				},
				{
					typeof(global::Sekai.MasterResourceBox[]),
					446
				},
				{
					typeof(global::Sekai.MasterAreaPlaylist[]),
					447
				},
				{
					typeof(global::Sekai.MasterTip[]),
					448
				},
				{
					typeof(global::Sekai.MasterPlayerRankReward[]),
					453
				},
				{
					typeof(global::Sekai.MasterCharacterProfile[]),
					454
				},
				{
					typeof(global::Sekai.MasterHonor[]),
					455
				},
				{
					typeof(global::Sekai.MasterHonorGroup[]),
					456
				},
				{
					typeof(global::Sekai.ChallengeLiveDetail[]),
					457
				},
				{
					typeof(global::Sekai.MasterChallengeLive[]),
					458
				},
				{
					typeof(global::Sekai.MasterChallengeLiveDeck[]),
					459
				},
				{
					typeof(global::Sekai.MasterChallengeLiveStage[]),
					460
				},
				{
					typeof(global::Sekai.MasterChallengeLiveStageEx[]),
					461
				},
				{
					typeof(global::Sekai.MasterChallengeLiveHighScoreReward[]),
					462
				},
				{
					typeof(global::Sekai.MasterChallengeLiveCharacter[]),
					463
				},
				{
					typeof(global::Sekai.MasterChallengeLivePlayDayReward[]),
					464
				},
				{
					typeof(global::Sekai.MasterChallengeLivePlayDayRewardPeriod[]),
					465
				},
				{
					typeof(global::Sekai.MasterVirtualLive[]),
					466
				},
				{
					typeof(global::Sekai.MasterVirtualLiveCheerMessage[]),
					467
				},
				{
					typeof(global::Sekai.MasterVirtualLiveCheerMessageDisplayLimit[]),
					473
				},
				{
					typeof(global::Sekai.MasterGameCharacterUnit[]),
					474
				},
				{
					typeof(global::Sekai.MasterWording[]),
					475
				},
				{
					typeof(global::Sekai.MasterAvatarAccessory[]),
					476
				},
				{
					typeof(global::Sekai.MasterAvatarCostume[]),
					477
				},
				{
					typeof(global::Sekai.MasterAvatarMotion[]),
					478
				},
				{
					typeof(global::Sekai.MasterAvatarSkinColor[]),
					479
				},
				{
					typeof(global::Sekai.MasterAvatarCoordinate[]),
					480
				},
				{
					typeof(global::Sekai.MasterVirtualShop[]),
					482
				},
				{
					typeof(global::Sekai.MasterNGWord[]),
					483
				},
				{
					typeof(global::Sekai.MasterCharacter3D[]),
					484
				},
				{
					typeof(global::Sekai.MasterBiilingProduct[]),
					488
				},
				{
					typeof(global::Sekai.MasterFacility[]),
					498
				},
				{
					typeof(global::Sekai.MasterEpisodeCharacter[]),
					500
				},
				{
					typeof(global::Sekai.MasterEpisodeBackgroundMusic[]),
					501
				},
				{
					typeof(global::Sekai.MasterEpisodeMusicVideoCostume[]),
					502
				},
				{
					typeof(global::Sekai.MasterEvent[]),
					503
				},
				{
					typeof(global::Sekai.MasterEventDeckBonus[]),
					510
				},
				{
					typeof(global::Sekai.ApiData.MasterEventShuffleUnitBonus[]),
					511
				},
				{
					typeof(global::Sekai.MasterEventRarityBonusRate[]),
					512
				},
				{
					typeof(global::Sekai.MasterEventItem[]),
					513
				},
				{
					typeof(global::Sekai.EventStoryEpisode[]),
					515
				},
				{
					typeof(global::Sekai.MasterEventStory[]),
					516
				},
				{
					typeof(global::Sekai.MasterEventExchangeSummary[]),
					517
				},
				{
					typeof(global::Sekai.MasterPreliminaryTournament[]),
					520
				},
				{
					typeof(global::Sekai.MasterEventStoryUnit[]),
					521
				},
				{
					typeof(global::Sekai.MasterEventCard[]),
					522
				},
				{
					typeof(global::Sekai.MasterEventMusic[]),
					523
				},
				{
					typeof(global::Sekai.ApiData.MasterEventBreakTime[]),
					524
				},
				{
					typeof(global::Sekai.MasterAppeal[]),
					528
				},
				{
					typeof(global::Sekai.MasterGameCharacterUnit3DMotion[]),
					529
				},
				{
					typeof(global::Sekai.MasterStreamingLiveBGM[]),
					530
				},
				{
					typeof(global::Sekai.MasterStreamingLiveTicket[]),
					543
				},
				{
					typeof(global::Sekai.MasterBondsHonorWord[]),
					544
				},
				{
					typeof(global::Sekai.ApiData.MasterHonorBackground[]),
					545
				},
				{
					typeof(global::Sekai.ApiData.MasterHonorWord[]),
					546
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterBondsHonorLevel>),
					555
				},
				{
					typeof(global::Sekai.MasterBondsHonor[]),
					556
				},
				{
					typeof(global::Sekai.MasterSpecialSeason[]),
					557
				},
				{
					typeof(global::Sekai.MasterSpecialSeasonArea[]),
					558
				},
				{
					typeof(global::Sekai.MasterBond[]),
					559
				},
				{
					typeof(global::Sekai.MasterBondsReward[]),
					560
				},
				{
					typeof(global::Sekai.MasterBondLive2d[]),
					561
				},
				{
					typeof(global::Sekai.MasterBondRankUpLive2d[]),
					562
				},
				{
					typeof(global::Sekai.MasterVirtualBoothShop[]),
					563
				},
				{
					typeof(global::Sekai.MasterClientConfig[]),
					564
				},
				{
					typeof(global::Sekai.MasterRankMatchPenalty[]),
					566
				},
				{
					typeof(global::Sekai.MasterRankMatchPlacement[]),
					567
				},
				{
					typeof(global::Sekai.MasterRankMatchBonusPointCondition[]),
					568
				},
				{
					typeof(global::Sekai.MasterRankMatchTier[]),
					569
				},
				{
					typeof(global::Sekai.MasterRankMatchGrade[]),
					570
				},
				{
					typeof(global::Sekai.MasterRankMatchClass[]),
					571
				},
				{
					typeof(global::Sekai.MasterRankMatchSeason[]),
					572
				},
				{
					typeof(global::Sekai.MasterRankMatchTierBonusPoint[]),
					573
				},
				{
					typeof(global::Sekai.MasterVirtualLivePamphlet[]),
					574
				},
				{
					typeof(global::Sekai.MasterMusicAssetVariant[]),
					575
				},
				{
					typeof(global::Sekai.ApiData.MasterMusicCategory[]),
					576
				},
				{
					typeof(global::Sekai.MasterMusicOriginal[]),
					577
				},
				{
					typeof(global::Sekai.MasterLimitedTitleScreen[]),
					578
				},
				{
					typeof(global::Sekai.MasterPaidVirtualLive[]),
					583
				},
				{
					typeof(global::Sekai.MasterStreamingLiveSetlist[]),
					584
				},
				{
					typeof(global::Sekai.MasterStreamingLiveArchive[]),
					585
				},
				{
					typeof(global::Sekai.MasterStreamingLiveCategory[]),
					587
				},
				{
					typeof(global::Sekai.ApiData.MasterLimitedTimeMusic[]),
					589
				},
				{
					typeof(global::Sekai.ApiData.MasterWorldBloom[]),
					590
				},
				{
					typeof(global::Sekai.MasterVirtualItemRelation[]),
					591
				},
				{
					typeof(global::Sekai.MasterVirtualLiveCheerMessageRelation[]),
					592
				},
				{
					typeof(global::Sekai.MasterAnother3dmvCutIn[]),
					593
				},
				{
					typeof(global::Sekai.ApiData.MasterWorldBloomSupportDeckCharacterBonus[]),
					594
				},
				{
					typeof(global::Sekai.ApiData.MasterWorldBloomSupportDeckMasterRankBonus[]),
					595
				},
				{
					typeof(global::Sekai.ApiData.MasterWorldBloomSupportDeckSkillLevelBonus[]),
					596
				},
				{
					typeof(global::Sekai.ApiData.MasterWorldBloomSupportDeckBonus[]),
					597
				},
				{
					typeof(Sekai.MasterCardExtra[]),
					599
				},
				{
					typeof(Sekai.MasterSubGameCharacter[]),
					600
				},
				{
					typeof(global::Sekai.ApiData.MasterMusicSoundTrack[]),
					601
				},
				{
					typeof(global::Sekai.ApiData.MasterMusicSoundTrackCategory[]),
					602
				},
				{
					typeof(global::Sekai.ApiData.MasterCharacterArchiveVoice[]),
					603
				},
				{
					typeof(global::Sekai.ApiData.MasterCharacterArchiveVoiceTag[]),
					604
				},
				{
					typeof(global::Sekai.ApiData.MasterLiveClearVoice[]),
					605
				},
				{
					typeof(global::Sekai.MasterMaterialAutoExchangeMusicVocals[]),
					607
				},
				{
					typeof(Sekai.MasterAreaSpiritWorldTreeReactionLottery[]),
					608
				},
				{
					typeof(Sekai.MasterAreaSpiritWorldTree[]),
					609
				},
				{
					typeof(global::Sekai.ApiData.MasterAreaDecoration[]),
					610
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterSerialCodeCampaignReward>),
					612
				},
				{
					typeof(global::Sekai.ApiData.MasterSerialCodeCampaign[]),
					613
				},
				{
					typeof(global::Sekai.ApiData.MasterSerialCodeItem[]),
					614
				},
				{
					typeof(global::Sekai.ApiData.MasterSubGameCharacterPenlightColor[]),
					618
				},
				{
					typeof(global::Sekai.ApiData.MasterWorldBloomSupportDeckUnitEventLimitedBonus[]),
					620
				},
				{
					typeof(global::Sekai.ApiData.MasterPlayerFrame[]),
					628
				},
				{
					typeof(global::Sekai.ApiData.MasterPlayerFrameGroup[]),
					629
				},
				{
					typeof(global::Sekai.ApiData.MasterPlayerFramePart[]),
					630
				},
				{
					typeof(global::Sekai.ApiData.MasterWorldBloomCostume2d[]),
					631
				},
				{
					typeof(global::Sekai.MasterOneTimeBehavior[]),
					632
				},
				{
					typeof(global::Sekai.ApiData.MasterEventHonorBonus[]),
					633
				},
				{
					typeof(global::Sekai.ApiData.MasterEventSkillScoreUpLimit[]),
					634
				},
				{
					typeof(global::Sekai.ApiData.MasterEventCardBonusLimit[]),
					635
				},
				{
					typeof(global::Sekai.ApiData.MasterEventTotalPowerLimit[]),
					637
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterVirtualLiveGroup>),
					638
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterVirtualLiveTransitionItem>),
					639
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterCollaborationMode>),
					640
				},
				{
					typeof(global::Sekai.ApiData.MasterPenlightUnit[]),
					678
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacter>),
					772
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterOutsideCharacter>),
					773
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitProfile>),
					774
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterActionSet>),
					775
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterArea>),
					776
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacter2D>),
					777
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCard>),
					778
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBond>),
					779
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBond>>),
					780
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsReward>),
					781
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSkill>),
					782
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCardEpisode>),
					783
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::Sekai.MasterCardRarity>),
					784
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardSupply>),
					785
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCardSupplyGroup>),
					786
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAll>),
					787
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicCollaboration>),
					788
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicDifficulty>),
					789
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<global::Sekai.MusicTag, global::Sekai.MasterMusicTag[]>),
					790
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterReleaseCondition>),
					791
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterPlayLevelScore>),
					792
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterPlayLevelScore>>),
					793
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShop>),
					794
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaItem>),
					796
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaItemLevel[]>),
					797
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMaterial>),
					798
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterIngamePlayLevels>),
					799
				},
				{
					typeof(global::System.Collections.Generic.KeyValuePair<int, float>),
					802
				},
				{
					typeof(global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, float>>),
					803
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterIngameCutins>),
					804
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPracticeTicket>),
					808
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSkillPracticeTicket>),
					809
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLevel>),
					810
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLevel>>),
					811
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterUnitStoryEpisodeGroup>),
					812
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitStory>),
					813
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterSpecialStory>),
					814
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterConfig>),
					815
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3D>),
					816
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DModel[]>),
					817
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DModel>),
					818
				},
				{
					typeof(global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>),
					819
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::Sekai.MasterCostume3DModel>),
					820
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCostume2d[]>),
					821
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterTopic>),
					823
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRuleSlide>),
					824
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLiveStage>),
					825
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterMasterLesson>),
					827
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::System.Collections.Generic.List<global::Sekai.MasterMasterLesson>>),
					828
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterMasterLessonReward>),
					829
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterMasterLessonReward>>),
					830
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCardSkillCost>),
					831
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterMaterialExchange>),
					832
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterJewelBehavior>),
					833
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterStamp>),
					835
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterRank>),
					836
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterCharacterRank>),
					837
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterCharacterRank>>),
					838
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicVocal>),
					840
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAchievement>),
					841
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicDanceMembers>),
					842
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterSystemLive2D>),
					843
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterSystemLive2D>>),
					844
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterBondLive2d>),
					845
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterBondLive2d>>),
					846
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterBondRankUpLive2d>),
					847
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterBondRankUpLive2d>>),
					848
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPenlight>),
					858
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPenlightColor>),
					859
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAreaPlaylist>),
					860
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPlayerRankReward>),
					863
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacterProfile>),
					864
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonor>),
					865
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterHonorGroup>),
					866
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLive>),
					867
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveDeck>),
					868
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveDeck>>),
					869
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStage>),
					870
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStage>>),
					871
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStageEx>),
					872
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStageEx>>),
					873
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveHighScoreReward>),
					874
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveHighScoreReward>>),
					875
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLiveCharacter>),
					876
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterChallengeLivePlayDayRewardPeriod>),
					877
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveCheerMessage>),
					878
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLiveCheerMessageDisplayLimit>),
					879
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterWording>),
					881
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarAccessory>),
					882
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarCostume>),
					883
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarMotion>),
					884
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarSkinColor>),
					885
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAvatarCoordinate>),
					886
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualShop>),
					887
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualItem>),
					889
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, global::Sekai.MasterGameCharacterUnit>),
					890
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, global::Sekai.MasterGameCharacterUnit>>),
					891
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacterUnit>),
					892
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacter3D>),
					893
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBiilingProduct>),
					897
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterFacility>),
					907
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterEpisodeCharacter>),
					909
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEpisodeCharacter>>),
					910
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<global::Sekai.StoryType, global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEpisodeCharacter>>>),
					911
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEpisodeBackgroundMusic>),
					912
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEpisodeMusicVideoCostume>),
					913
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEvent>),
					914
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterEventMusic>),
					915
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventMusic>>),
					916
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventDeckBonus>),
					924
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterEventDeckBonus>),
					925
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventDeckBonus>>),
					926
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventShuffleUnitBonus>),
					927
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterEventShuffleUnitBonus>),
					928
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterEventShuffleUnitBonus>>),
					929
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventRarityBonusRate>),
					930
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterEventRarityBonusRate>),
					931
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<global::Sekai.CardRarityType, global::System.Collections.Generic.List<global::Sekai.MasterEventRarityBonusRate>>),
					932
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventItem>),
					933
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventStory>),
					934
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.EventStoryEpisode>),
					935
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterEventExchangeSummary>),
					936
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterEventCard>),
					937
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEventCard>>),
					938
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventBreakTime>),
					939
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterAppeal>),
					944
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterGameCharacterUnit3DMotion>),
					945
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterStreamingLiveBGM>),
					946
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterStreamingLiveBGM>>),
					947
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterStreamingLiveTicket>),
					958
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsHonorWord>),
					959
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterHonorBackground>),
					960
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterHonorWord>),
					961
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBondsHonor>),
					971
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterSpecialSeasonArea>),
					972
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterSpecialSeasonArea>>),
					973
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterVirtualBoothShop>),
					974
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterVirtualBoothShop>>),
					975
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchPenalty>),
					977
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchPlacement>),
					978
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchBonusPointCondition>),
					979
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchTier>),
					980
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchGrade>),
					981
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchClass>),
					982
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeason>),
					983
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchTierBonusPoint>),
					984
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterVirtualLivePamphlet>),
					985
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterRankMatchSeasonTierMusicPlayLevels>),
					986
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPaidVirtualLive>),
					992
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCharacterArchiveVoice>),
					993
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCharacterArchiveVoiceTag>),
					994
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterLiveClearVoice>),
					995
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterEventTotalPowerLimit>),
					996
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterVirtualLiveGroup>),
					997
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterVirtualLiveTransitionItem>),
					998
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterCollaborationMode>),
					999
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.MasterPenlightUnit>),
					1062
				},
				{
					typeof(global::Sekai.AnotherUserCard[]),
					1096
				},
				{
					typeof(global::Sekai.AnotherUserCharacter[]),
					1097
				},
				{
					typeof(global::Sekai.AnotherUserChallengeLiveSoloStage[]),
					1098
				},
				{
					typeof(global::Sekai.AnotherUserMusicDifficultyClearCount[]),
					1099
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<string, global::Sekai.ImageCache.ImageCacheMeta>),
					1100
				},
				{
					typeof(global::Sekai.UserDeckUpdate[]),
					1102
				},
				{
					typeof(global::Sekai.UserWorldBloomSupportDeckUpdate[]),
					1103
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Vector3>),
					1114
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserOfflineEvent>),
					1115
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserStampUsage>),
					1124
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserAvatarMotionUsage>),
					1125
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserPenlightColorUsage>),
					1126
				},
				{
					typeof(global::Sekai.MusicPlay[]),
					1127
				},
				{
					typeof(global::Sekai.LoadingTime[]),
					1128
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.UserReportChat>),
					1130
				},
				{
					typeof(global::Sekai.MusicDifficulty[]),
					1141
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<string, object>),
					1142
				},
				{
					typeof(global::Sekai.UserObtainResourceResult[]),
					1143
				},
				{
					typeof(Sekai.UserObtainedMaterialAutoExchangeMusicVocal[]),
					1165
				},
				{
					typeof(global::Sekai.UserConvertedVirtualLiveTotalCheerPointSurplusReward[]),
					1167
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterResourceBox>),
					1168
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterResourceBox>>),
					1169
				},
				{
					typeof(global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DShopItem>),
					1170
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.UserProfileHonor>),
					1172
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.MasterLimitedTitleScreen>),
					1174
				},
				{
					typeof(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterAreaSpiritWorldTreeReactionLottery>),
					1181
				},
				{
					typeof(global::Sekai.UserGrantedChallengeLiveHighScoreReward[]),
					1187
				},
				{
					typeof(global::Sekai.UserReportVirtualLiveChat[]),
					1188
				},
				{
					typeof(global::Sekai.UserStoryMusicPlay[]),
					1193
				},
				{
					typeof(global::Sekai.SortOrderBy),
					1195
				},
				{
					typeof(global::Sekai.MusicSelectClearFilterType),
					1196
				},
				{
					typeof(global::Sekai.MusicSelectSortType),
					1197
				},
				{
					typeof(global::Sekai.MusicSelectMVFilterType),
					1198
				},
				{
					typeof(global::Sekai.MusicSelectMusicFilterType),
					1199
				},
				{
					typeof(global::Sekai.PublishedFilteredData.FilteredType),
					1213
				},
				{
					typeof(global::Sekai.MusicTag),
					1214
				},
				{
					typeof(global::Sekai.MusicDifficulty),
					1217
				},
				{
					typeof(global::Sekai.LiveMusicData.CollaborationModeState),
					1218
				},
				{
					typeof(global::Sekai.UnitType),
					1227
				},
				{
					typeof(global::Sekai.CardList.FilterUnit),
					1228
				},
				{
					typeof(global::Sekai.CardList.FilterAttribute),
					1229
				},
				{
					typeof(global::Sekai.CardList.FilterEpisode),
					1230
				},
				{
					typeof(global::Sekai.CardList.FilterAnotherCutIn),
					1231
				},
				{
					typeof(global::Sekai.CardRarityFilterType),
					1232
				},
				{
					typeof(global::Sekai.SkillFilterType),
					1233
				},
				{
					typeof(global::Sekai.CardList.FilterCostumeType),
					1234
				},
				{
					typeof(global::Sekai.CardList.SortKey),
					1235
				},
				{
					typeof(global::Sekai.CharaTicketItemFilterDialog.FilterAlreadyHave),
					1236
				},
				{
					typeof(global::Sekai.CardList.FilterType),
					1237
				},
				{
					typeof(global::Sekai.CategoryTabType),
					1238
				},
				{
					typeof(global::Sekai.MusicListViewMode),
					1239
				},
				{
					typeof(global::Sekai.PossessionState),
					1246
				},
				{
					typeof(global::Sekai.VLVisibleAvatar),
					1253
				},
				{
					typeof(global::Sekai.VLQuality),
					1254
				},
				{
					typeof(global::Sekai.CardSupplyType),
					1258
				},
				{
					typeof(global::Sekai.LiveSettingData.LiveModeType),
					1262
				},
				{
					typeof(global::Sekai.MVQualityType),
					1263
				},
				{
					typeof(global::Sekai.CardRarityType),
					1264
				},
				{
					typeof(global::Sekai.StoryType),
					1266
				},
				{
					typeof(global::Sekai.StampUtility.StampViewPage),
					1268
				},
				{
					typeof(global::Sekai.StampUtility.StampSortMode),
					1269
				},
				{
					typeof(global::Sekai.ScoreCalculateType),
					1274
				},
				{
					typeof(global::Sekai.MusicSelectionType),
					1275
				},
				{
					typeof(global::Sekai.MusicCacheNumType),
					1278
				},
				{
					typeof(global::Sekai.UserResource),
					1284
				},
				{
					typeof(global::Sekai.MasterCardEpisode),
					1285
				},
				{
					typeof(global::Sekai.ApiData.MasterWorldBloomSupportDeckCharacterBonus),
					1286
				},
				{
					typeof(global::Sekai.ApiData.MasterMaterialExchangeCost),
					1291
				},
				{
					typeof(global::Sekai.ApiData.MasterMaterialExchangeRelationChild),
					1292
				},
				{
					typeof(global::Sekai.ApiData.MasterMaterialExchangeRelationParent),
					1293
				},
				{
					typeof(global::Sekai.ApiData.MasterMaterialExchange),
					1294
				},
				{
					typeof(global::Sekai.ApiData.UserStampFavoriteTab),
					1296
				},
				{
					typeof(global::Sekai.UserStampFavorite),
					1297
				},
				{
					typeof(Sekai.ApiData.UserStampFavoriteResource),
					1298
				},
				{
					typeof(global::Sekai.UserRegistration),
					1302
				},
				{
					typeof(global::Sekai.UserGamedata),
					1303
				},
				{
					typeof(global::Sekai.UserGamedata.PaidUnitPrice),
					1304
				},
				{
					typeof(global::Sekai.ChargedCurrency),
					1305
				},
				{
					typeof(global::Sekai.UserConfig),
					1308
				},
				{
					typeof(global::Sekai.UserActionSet),
					1309
				},
				{
					typeof(global::Sekai.UserAreaItem),
					1310
				},
				{
					typeof(global::Sekai.UserAreaPlaylistStatus),
					1311
				},
				{
					typeof(global::Sekai.UserAreaStatus),
					1312
				},
				{
					typeof(global::Sekai.UserArea),
					1313
				},
				{
					typeof(global::Sekai.UserCardEpisode),
					1314
				},
				{
					typeof(global::Sekai.UserCard),
					1315
				},
				{
					typeof(global::Sekai.UserBonds),
					1316
				},
				{
					typeof(global::Sekai.UserDeck),
					1317
				},
				{
					typeof(global::Sekai.UserMusic),
					1318
				},
				{
					typeof(global::Sekai.UserMusicVocal),
					1319
				},
				{
					typeof(global::Sekai.UserMusicResult),
					1320
				},
				{
					typeof(global::Sekai.UserShop),
					1322
				},
				{
					typeof(global::Sekai.UserPracticeTicket),
					1323
				},
				{
					typeof(global::Sekai.UserSkillPracticeTicket),
					1324
				},
				{
					typeof(global::Sekai.UserMaterial),
					1325
				},
				{
					typeof(global::Sekai.ApiData.UserVirtualItem),
					1326
				},
				{
					typeof(global::Sekai.ApiData.UserVirtualLiveTotalCheerPointReward),
					1327
				},
				{
					typeof(global::Sekai.UserEpisodeStatus),
					1330
				},
				{
					typeof(global::Sekai.UserUnit),
					1331
				},
				{
					typeof(global::Sekai.UserCostume3DStatus),
					1333
				},
				{
					typeof(global::Sekai.UserCharacterCostume3D),
					1335
				},
				{
					typeof(global::Sekai.UserTopic),
					1336
				},
				{
					typeof(global::Sekai.UserHomeBanner),
					1337
				},
				{
					typeof(global::Sekai.UserMaterialExchange),
					1338
				},
				{
					typeof(global::Sekai.UserStamp),
					1343
				},
				{
					typeof(global::Sekai.UserStampFavoriteTabs),
					1344
				},
				{
					typeof(global::Sekai.UserCharacter),
					1345
				},
				{
					typeof(global::Sekai.UserFixCostume),
					1354
				},
				{
					typeof(global::Sekai.UserHonor),
					1355
				},
				{
					typeof(global::Sekai.UserProfileHonor),
					1357
				},
				{
					typeof(global::Sekai.UserProfile),
					1358
				},
				{
					typeof(global::Sekai.UserChallengeLivePlayStatus),
					1359
				},
				{
					typeof(global::Sekai.UserChallengeLivePlayDay),
					1360
				},
				{
					typeof(global::Sekai.UserChallengeLiveSoloDeck),
					1361
				},
				{
					typeof(global::Sekai.UserChallengeLiveSoloResult),
					1362
				},
				{
					typeof(global::Sekai.UserChallengeLiveSoloStage),
					1363
				},
				{
					typeof(global::Sekai.UserChallengeLiveHighScoreReward),
					1364
				},
				{
					typeof(global::Sekai.UserCharacterLiveUsageCount),
					1365
				},
				{
					typeof(global::Sekai.UserOneTimeBehavior),
					1366
				},
				{
					typeof(global::Sekai.UserNews),
					1367
				},
				{
					typeof(global::Sekai.UserVirtualShop),
					1369
				},
				{
					typeof(global::Sekai.UserVirtualLiveScheduleStatus),
					1370
				},
				{
					typeof(global::Sekai.UserArchiveVirtualLiveStatus),
					1372
				},
				{
					typeof(global::Sekai.UserVirtualLiveReward),
					1373
				},
				{
					typeof(global::Sekai.UserAvatar),
					1378
				},
				{
					typeof(global::Sekai.UserAvatarAccessory),
					1379
				},
				{
					typeof(global::Sekai.UserAvatarCostume),
					1380
				},
				{
					typeof(global::Sekai.UserAvatarSkinColor),
					1381
				},
				{
					typeof(global::Sekai.UserAvatarCoordinate),
					1382
				},
				{
					typeof(global::Sekai.UserAvatarMotion),
					1383
				},
				{
					typeof(global::Sekai.UserAvatarMotionFavorite),
					1384
				},
				{
					typeof(global::Sekai.UserPenlight),
					1385
				},
				{
					typeof(global::Sekai.UserReleaseCondition),
					1388
				},
				{
					typeof(global::Sekai.UserPlatformInherit),
					1389
				},
				{
					typeof(global::Sekai.UserInherit),
					1390
				},
				{
					typeof(global::Sekai.UserEvent),
					1391
				},
				{
					typeof(global::Sekai.UserEventItem),
					1392
				},
				{
					typeof(global::Sekai.UserEventEpisodeStatus),
					1393
				},
				{
					typeof(global::Sekai.UserEventExchange),
					1394
				},
				{
					typeof(global::Sekai.UserEventBreakTime),
					1395
				},
				{
					typeof(global::Sekai.UserAutoLive),
					1399
				},
				{
					typeof(global::Sekai.UserArchiveEventEpisodeStatus),
					1400
				},
				{
					typeof(global::Sekai.ApiData.PlayerFramePartsLayoutItem),
					1401
				},
				{
					typeof(global::Sekai.ApiData.UserPlayerFrame),
					1402
				},
				{
					typeof(global::Sekai.UserLoginStatus),
					1404
				},
				{
					typeof(global::Sekai.UserMusicAchievement),
					1413
				},
				{
					typeof(global::Sekai.ViewableAppeal),
					1414
				},
				{
					typeof(global::Sekai.UserStreamingLiveTicket),
					1432
				},
				{
					typeof(global::Sekai.UserUsedStreamingLiveTickets),
					1433
				},
				{
					typeof(global::Sekai.UserVirtualLivePamphlet),
					1434
				},
				{
					typeof(global::Sekai.UserUnprocessedOrder),
					1435
				},
				{
					typeof(global::Sekai.UserBondsHonor),
					1440
				},
				{
					typeof(global::Sekai.UserBondsHonorWord),
					1441
				},
				{
					typeof(global::Sekai.ApiData.UserHonorBackground),
					1442
				},
				{
					typeof(global::Sekai.ApiData.UserHonorWord),
					1443
				},
				{
					typeof(global::Sekai.UserRankMatchSeason),
					1445
				},
				{
					typeof(global::Sekai.UserBlockData),
					1450
				},
				{
					typeof(global::Sekai.UserMusicMyList),
					1452
				},
				{
					typeof(global::Sekai.UserOfflineEvent),
					1454
				},
				{
					typeof(global::Sekai.UserPaidVirtualLive),
					1456
				},
				{
					typeof(global::Sekai.UserPaidVirtualLiveStatus),
					1458
				},
				{
					typeof(global::Sekai.UserBookmarkedStory),
					1460
				},
				{
					typeof(global::Sekai.UserEventArchiveCompleteReadReward),
					1461
				},
				{
					typeof(global::Sekai.ApiData.UserSerialCodeItem),
					1462
				},
				{
					typeof(global::Sekai.ApiData.UserWorldBloomSupportDeck),
					1510
				},
				{
					typeof(global::Sekai.ApiData.UserWorldBloom),
					1511
				},
				{
					typeof(global::Sekai.ApiData.UserLiveCharacterArchiveVoice),
					1512
				},
				{
					typeof(global::Sekai.UserPlatforms),
					1514
				},
				{
					typeof(global::Sekai.ApiData.UserVirtualLiveTransitionItem),
					1520
				},
				{
					typeof(global::Sekai.SuiteUser),
					1528
				},
				{
					typeof(global::Sekai.MasterCharacterProfile),
					1531
				},
				{
					typeof(Sekai.MasterCardExtra),
					1532
				},
				{
					typeof(global::Sekai.ApiData.MasterCardSupplyGroup),
					1534
				},
				{
					typeof(global::Sekai.MasterMaterialAutoExchangeMusicVocals),
					1536
				},
				{
					typeof(global::Sekai.MasterVirtualLiveSetlist),
					1538
				},
				{
					typeof(global::Sekai.MasterVirtualLiveSchedule),
					1539
				},
				{
					typeof(global::Sekai.MasterVirtualLiveCharacter),
					1541
				},
				{
					typeof(global::Sekai.MasterVirtualLiveReward),
					1542
				},
				{
					typeof(global::Sekai.MasterVirtualLiveCheerPointReward),
					1543
				},
				{
					typeof(global::Sekai.ApiData.MasterVirtualLiveTotalCheerPointReward),
					1544
				},
				{
					typeof(global::Sekai.ApiData.MasterVirtualLiveTotalCheerPointSurplusReward),
					1545
				},
				{
					typeof(global::Sekai.VirtualLiveWaitingRoom),
					1546
				},
				{
					typeof(global::Sekai.MasterVirtualItem),
					1547
				},
				{
					typeof(global::Sekai.ApiData.MasterVirtualLiveVirtualItemOverrideCost),
					1548
				},
				{
					typeof(global::Sekai.MasterVirtualLiveAppeal),
					1549
				},
				{
					typeof(global::Sekai.MasterVirtualLiveBackgroundMusic),
					1550
				},
				{
					typeof(global::Sekai.MasterVirtualLiveInformation),
					1551
				},
				{
					typeof(global::Sekai.MasterVirtualLive),
					1552
				},
				{
					typeof(global::Sekai.MasterArea),
					1557
				},
				{
					typeof(global::Sekai.MusicSelectSortFilterSettingData),
					1562
				},
				{
					typeof(global::Sekai.MasterOutsideCharacter),
					1572
				},
				{
					typeof(global::Sekai.ApiData.MasterWorldBloomCostume2d),
					1573
				},
				{
					typeof(global::Sekai.MasterAvatarSkinColor),
					1577
				},
				{
					typeof(global::Sekai.MasterBondsReward),
					1580
				},
				{
					typeof(global::Sekai.UserStoryEpisodeBookmark),
					1581
				},
				{
					typeof(global::Sekai.PostStoryEpisodeBookmarkRequest),
					1582
				},
				{
					typeof(global::Sekai.PostStoryEpisodeBookmarkResponse),
					1584
				},
				{
					typeof(global::Sekai.ApiData.MasterMusicSoundTrack),
					1592
				},
				{
					typeof(global::Sekai.ApiData.UserPlayerFrameAttach),
					1603
				},
				{
					typeof(global::Sekai.MasterCardRarity),
					1605
				},
				{
					typeof(global::Sekai.MasterRankMatchSeasonPlayableTime),
					1606
				},
				{
					typeof(global::Sekai.MasterRankMatchSeasonTierMusic),
					1607
				},
				{
					typeof(global::Sekai.MasterRankMatchSeasonTierReward),
					1608
				},
				{
					typeof(global::Sekai.MasterRankMatchSeasonTierMusicPlayLevels),
					1609
				},
				{
					typeof(global::Sekai.MasterRankMatchSeason),
					1610
				},
				{
					typeof(global::Sekai.ApiData.MasterCardSupply),
					1612
				},
				{
					typeof(global::Sekai.MasterEventDeckBonus),
					1617
				},
				{
					typeof(global::Sekai.MusicSettingData),
					1648
				},
				{
					typeof(global::Sekai.MusicSettingDataList),
					1649
				},
				{
					typeof(global::Sekai.MasterVirtualBoothShop),
					1650
				},
				{
					typeof(Sekai.MasterConfig),
					1655
				},
				{
					typeof(global::Sekai.MasterMusicDanceMembers),
					1658
				},
				{
					typeof(global::Sekai.MasterBondRankUpLive2d),
					1676
				},
				{
					typeof(global::Sekai.MasterAreaItemLevel),
					1680
				},
				{
					typeof(global::Sekai.MasterStamp),
					1681
				},
				{
					typeof(global::Sekai.MasterSpecialStoryEpisode),
					1686
				},
				{
					typeof(global::Sekai.MasterSpecialStory),
					1687
				},
				{
					typeof(global::Sekai.UserCardList),
					1688
				},
				{
					typeof(global::Sekai.UpdateExpResult),
					1690
				},
				{
					typeof(global::Sekai.ApplicationLocalVersionData),
					1704
				},
				{
					typeof(global::Sekai.ApiData.MasterWorldBloomSupportDeckMasterRankBonus),
					1705
				},
				{
					typeof(global::Sekai.MasterCardExchangeResource),
					1706
				},
				{
					typeof(global::Sekai.ApiData.MasterCostume3dModelNotAvailablePattern),
					1713
				},
				{
					typeof(global::Sekai.MasterVirtualLiveStage),
					1716
				},
				{
					typeof(global::Sekai.MasterMusicCollaboration),
					1718
				},
				{
					typeof(global::Sekai.ApiData.MasterCostume3dModelDefaultHair),
					1722
				},
				{
					typeof(global::Sekai.MasterUnitStoryEpisode),
					1734
				},
				{
					typeof(global::Sekai.MasterUnitStoryChapter),
					1735
				},
				{
					typeof(global::Sekai.MasterUnitStory),
					1736
				},
				{
					typeof(global::Sekai.UserReportVirtualLiveChat),
					1739
				},
				{
					typeof(global::Sekai.ApiData.MasterMusicNewlyWrittenInstrumental),
					1746
				},
				{
					typeof(global::Sekai.ApiData.UserStreamingLiveLoadingTime),
					1754
				},
				{
					typeof(global::Sekai.ApiData.MasterEventBreakTime),
					1756
				},
				{
					typeof(global::Sekai.ApiData.MasterCollaborationMode),
					1759
				},
				{
					typeof(global::Sekai.CharacterRankBadgeSetting),
					1766
				},
				{
					typeof(global::Sekai.ReadHistoryData),
					1767
				},
				{
					typeof(global::Sekai.PublishedFilteredData),
					1768
				},
				{
					typeof(global::Sekai.MasterAreaPlaylist),
					1770
				},
				{
					typeof(global::Sekai.UsageHistoryData),
					1772
				},
				{
					typeof(global::Sekai.AssetBundleElement),
					1773
				},
				{
					typeof(global::Sekai.EditorAssetBundleInfo),
					1774
				},
				{
					typeof(global::Sekai.AssetBundleInfo),
					1775
				},
				{
					typeof(global::Sekai.AssetBundleClientMetaElement),
					1776
				},
				{
					typeof(global::Sekai.AssetBundleClientMetaInfo),
					1777
				},
				{
					typeof(global::Sekai.MasterOneTimeBehavior),
					1780
				},
				{
					typeof(global::Sekai.RuleAgreements),
					1781
				},
				{
					typeof(global::Sekai.MasterHonorLevel),
					1784
				},
				{
					typeof(global::Sekai.MasterHonor),
					1785
				},
				{
					typeof(global::Sekai.MasterHonorGroup),
					1786
				},
				{
					typeof(global::Sekai.ApiData.UserHomeCard),
					1787
				},
				{
					typeof(global::Sekai.MasterEventCard),
					1788
				},
				{
					typeof(global::Sekai.UserPracticeTicketList),
					1790
				},
				{
					typeof(global::Sekai.MasterCostume3DShopItem),
					1800
				},
				{
					typeof(global::Sekai.UserBondList),
					1801
				},
				{
					typeof(global::Sekai.ApiData.MasterEventHonorBonus),
					1804
				},
				{
					typeof(global::Sekai.UserStampUseHistory),
					1806
				},
				{
					typeof(global::Sekai.MasterUnitStoryEpisodeGroup),
					1813
				},
				{
					typeof(global::Sekai.ApiData.MasterCharacterArchiveVoice),
					1814
				},
				{
					typeof(global::Sekai.ApiData.MasterVirtualLiveGroup),
					1816
				},
				{
					typeof(global::Sekai.MusicCollaborationModeCacheData),
					1817
				},
				{
					typeof(global::Sekai.ApiData.MasterWorldBloomSupportDeckSkillLevelBonus),
					1818
				},
				{
					typeof(global::Sekai.DeckCardOrderEntry),
					1820
				},
				{
					typeof(global::Sekai.DeckCardOrderLocalSettings),
					1821
				},
				{
					typeof(global::Sekai.ApiData.MasterEventShuffleUnitBonus),
					1823
				},
				{
					typeof(global::Sekai.MasterEpisodeBackgroundMusic),
					1824
				},
				{
					typeof(global::Sekai.MasterCardCostume3D),
					1834
				},
				{
					typeof(global::Sekai.MasterTip),
					1835
				},
				{
					typeof(global::Sekai.MasterStreamingLiveCategory),
					1840
				},
				{
					typeof(global::Sekai.MasterWording),
					1841
				},
				{
					typeof(global::Sekai.MasterEventStoryUnit),
					1843
				},
				{
					typeof(global::Sekai.ApiData.MasterVirtualLiveTransitionItem),
					1844
				},
				{
					typeof(global::Sekai.UserRestrictInfo),
					1851
				},
				{
					typeof(global::Sekai.UserSkillPracticeTicketList),
					1853
				},
				{
					typeof(global::Sekai.UserReportReason),
					1854
				},
				{
					typeof(Sekai.MasterSubGameCharacter),
					1858
				},
				{
					typeof(global::Sekai.SortFilterSettingData),
					1859
				},
				{
					typeof(global::Sekai.CharaTicketItemFilterDialog.SettingData),
					1860
				},
				{
					typeof(global::Sekai.MusicSelectLastSettingData),
					1861
				},
				{
					typeof(global::Sekai.VolumeSettingData),
					1862
				},
				{
					typeof(global::Sekai.MVCacheEntry),
					1865
				},
				{
					typeof(global::Sekai.MVCacheSettingData),
					1866
				},
				{
					typeof(global::Sekai.ApplicationLocalSettings),
					1880
				},
				{
					typeof(global::Sekai.ApiData.MasterPlayerFramePart),
					1885
				},
				{
					typeof(global::Sekai.MasterEventExchangeSummary),
					1889
				},
				{
					typeof(global::Sekai.UserInvitation),
					1920
				},
				{
					typeof(global::Sekai.MasterAvatarCoordinate),
					1923
				},
				{
					typeof(global::Sekai.MasterJewelBehavior),
					1925
				},
				{
					typeof(global::Sekai.UserAreaList),
					1926
				},
				{
					typeof(global::Sekai.UnitUpdateExpResult),
					1927
				},
				{
					typeof(global::Sekai.MasterShop),
					1929
				},
				{
					typeof(global::Sekai.MasterPracticeTicket),
					1931
				},
				{
					typeof(global::Sekai.SystemResponse),
					1934
				},
				{
					typeof(global::Sekai.SystemAppVersion),
					1935
				},
				{
					typeof(global::Sekai.AppInfoResponse),
					1937
				},
				{
					typeof(global::Sekai.MasterLevel),
					1940
				},
				{
					typeof(global::Sekai.ApiData.MasterEventSkillScoreUpLimit),
					1942
				},
				{
					typeof(global::Sekai.UserBanInfo),
					1946
				},
				{
					typeof(global::Sekai.UserNameGameData),
					1963
				},
				{
					typeof(global::Sekai.UserAuth),
					1972
				},
				{
					typeof(global::Sekai.UserSNCParam),
					1975
				},
				{
					typeof(global::Sekai.MasterEpisodeCharacter),
					1978
				},
				{
					typeof(global::Sekai.MasterRankMatchTier),
					1979
				},
				{
					typeof(global::Sekai.MasterRankMatchGrade),
					1980
				},
				{
					typeof(global::Sekai.MasterRankMatchClass),
					1981
				},
				{
					typeof(global::Sekai.MasterCharacter3D),
					1982
				},
				{
					typeof(global::Sekai.MasterIngameCutinCharacters),
					1985
				},
				{
					typeof(global::Sekai.ApiData.MasterLimitedTimeMusic),
					1997
				},
				{
					typeof(global::Sekai.UserMusicList),
					1999
				},
				{
					typeof(global::Sekai.MasterAvatarMotion),
					2002
				},
				{
					typeof(global::Sekai.MasterVirtualLiveCheerMessageRelation),
					2006
				},
				{
					typeof(global::Sekai.MasterCardParameter),
					2007
				},
				{
					typeof(global::Sekai.MasterSpecialTrainingCost),
					2008
				},
				{
					typeof(global::Sekai.MasterMasterLessonAchieveResource),
					2009
				},
				{
					typeof(global::Sekai.MasterCard),
					2010
				},
				{
					typeof(global::Sekai.ApiData.MasterGoogleAchievement),
					2012
				},
				{
					typeof(global::Sekai.MasterEventMusic),
					2013
				},
				{
					typeof(global::Sekai.MasterSystemLive2D),
					2021
				},
				{
					typeof(global::Sekai.MasterPaidVirtualLiveShopCost),
					2024
				},
				{
					typeof(global::Sekai.DeckCardUpdateExpResult),
					2029
				},
				{
					typeof(global::Sekai.UserBondsUpdateExpResult),
					2030
				},
				{
					typeof(global::Sekai.UserLivePoint),
					2032
				},
				{
					typeof(global::Sekai.MasterRankMatchTierBonusPoint),
					2040
				},
				{
					typeof(global::Sekai.MasterRankMatchBonusPointCondition),
					2041
				},
				{
					typeof(global::Sekai.ApiData.MasterSerialCodeCampaignReward),
					2044
				},
				{
					typeof(global::Sekai.MasterMusic),
					2045
				},
				{
					typeof(global::Sekai.MasterMusicArtist),
					2046
				},
				{
					typeof(global::Sekai.MasterMusicDifficulty),
					2047
				},
				{
					typeof(global::Sekai.MasterMusicVocalCharacter),
					2048
				},
				{
					typeof(global::Sekai.MasterMusicVocal),
					2049
				},
				{
					typeof(global::Sekai.MasterMusicAchievement),
					2050
				},
				{
					typeof(global::Sekai.MasterMusicVideoCharacter),
					2051
				},
				{
					typeof(global::Sekai.MasterMusicAll),
					2052
				},
				{
					typeof(global::Sekai.ApiData.MasterMusicCategory),
					2061
				},
				{
					typeof(global::Sekai.ResourceBoxDetail),
					2073
				},
				{
					typeof(global::Sekai.MasterResourceBox),
					2074
				},
				{
					typeof(global::Sekai.MasterSkillPracticeTicket),
					2080
				},
				{
					typeof(global::Sekai.MasterIngamePlayLevels),
					2089
				},
				{
					typeof(global::Sekai.ImageCache.ImageCache),
					2090
				},
				{
					typeof(global::Sekai.MasterFacility),
					2093
				},
				{
					typeof(global::Sekai.MasterBond),
					2097
				},
				{
					typeof(global::Sekai.UserMvDeck),
					2099
				},
				{
					typeof(global::Sekai.UserMvDeckData),
					2100
				},
				{
					typeof(global::Sekai.PrivateRoomNumberPayload),
					2105
				},
				{
					typeof(global::Sekai.MasterReleaseCondition),
					2109
				},
				{
					typeof(global::Sekai.MasterPlayerRankReward),
					2112
				},
				{
					typeof(Sekai.ApiData.MasterCardExtra),
					2122
				},
				{
					typeof(global::Sekai.MasterRankMatchPenalty),
					2171
				},
				{
					typeof(global::Sekai.MasterStreamingLiveTicket),
					2177
				},
				{
					typeof(global::Sekai.ApiData.MasterPlayerFrameGroup),
					2185
				},
				{
					typeof(global::Sekai.MasterPaidVirtualLive),
					2200
				},
				{
					typeof(global::Sekai.ApiData.MasterCostume2d),
					2201
				},
				{
					typeof(global::Sekai.MasterBiilingProduct),
					2208
				},
				{
					typeof(global::Sekai.MasterSpecialSeason),
					2210
				},
				{
					typeof(global::Sekai.MasterSpecialSeasonArea),
					2211
				},
				{
					typeof(global::Sekai.ApiData.MasterLiveClearVoice),
					2212
				},
				{
					typeof(global::Sekai.ACLocalCacheData),
					2233
				},
				{
					typeof(global::Sekai.MasterMusicOriginal),
					2235
				},
				{
					typeof(global::Sekai.LiveSettingData),
					2236
				},
				{
					typeof(global::Sekai.MasterEvent),
					2246
				},
				{
					typeof(global::Sekai.MasterEventRarityBonusRate),
					2265
				},
				{
					typeof(global::Sekai.ApiData.MasterMaterialAutoExchangeMusicVocal),
					2266
				},
				{
					typeof(global::Sekai.MasterMusicTag),
					2268
				},
				{
					typeof(global::Sekai.UserPrivateRoomSettings),
					2279
				},
				{
					typeof(global::Sekai.UserMultiIngameCutins),
					2292
				},
				{
					typeof(global::Sekai.ApiData.MasterPlayerFrame),
					2299
				},
				{
					typeof(global::Sekai.UserAppeal),
					2301
				},
				{
					typeof(global::Sekai.MasterClientConfig),
					2303
				},
				{
					typeof(global::Sekai.MasterGameCharacter),
					2304
				},
				{
					typeof(global::Sekai.MasterUnitProfile),
					2305
				},
				{
					typeof(global::Sekai.MasterActionSet),
					2306
				},
				{
					typeof(global::Sekai.MasterCharacter2D),
					2307
				},
				{
					typeof(global::Sekai.MasterSkillEffectDetail),
					2308
				},
				{
					typeof(global::Sekai.MasterSkillEnhanceCondition),
					2309
				},
				{
					typeof(global::Sekai.MasterSkillEnhance),
					2310
				},
				{
					typeof(global::Sekai.MasterSkillEffect),
					2311
				},
				{
					typeof(global::Sekai.MasterSkill),
					2312
				},
				{
					typeof(global::Sekai.MasterPlayLevelScore),
					2313
				},
				{
					typeof(global::Sekai.MasterAreaItem),
					2314
				},
				{
					typeof(global::Sekai.MasterMaterial),
					2315
				},
				{
					typeof(global::Sekai.MasterIngameCutins),
					2318
				},
				{
					typeof(global::Sekai.MasterCostume3D),
					2328
				},
				{
					typeof(global::Sekai.MasterCostume3DModel),
					2329
				},
				{
					typeof(global::Sekai.MasterTopic),
					2331
				},
				{
					typeof(global::Sekai.MasterRuleSlide),
					2332
				},
				{
					typeof(global::Sekai.MasterLiveStage),
					2333
				},
				{
					typeof(global::Sekai.MasterLessonCost),
					2334
				},
				{
					typeof(global::Sekai.MasterMasterLesson),
					2335
				},
				{
					typeof(global::Sekai.MasterMasterLessonReward),
					2336
				},
				{
					typeof(global::Sekai.MasterCardSkillCost),
					2337
				},
				{
					typeof(global::Sekai.MasterMaterialExchangeSummary),
					2341
				},
				{
					typeof(global::Sekai.ApiData.MasterHomeExchangeButton),
					2342
				},
				{
					typeof(global::Sekai.CharacterRankAchieveResource),
					2344
				},
				{
					typeof(global::Sekai.MasterCharacterRank),
					2345
				},
				{
					typeof(global::Sekai.MasterPenlight),
					2351
				},
				{
					typeof(global::Sekai.MasterPenlightColor),
					2352
				},
				{
					typeof(global::Sekai.ChallengeLiveDetail),
					2358
				},
				{
					typeof(global::Sekai.MasterChallengeLive),
					2359
				},
				{
					typeof(global::Sekai.MasterChallengeLiveDeck),
					2360
				},
				{
					typeof(global::Sekai.MasterChallengeLiveStage),
					2361
				},
				{
					typeof(global::Sekai.MasterChallengeLiveStageEx),
					2362
				},
				{
					typeof(global::Sekai.MasterChallengeLiveHighScoreReward),
					2363
				},
				{
					typeof(global::Sekai.MasterChallengeLiveCharacter),
					2364
				},
				{
					typeof(global::Sekai.MasterChallengeLivePlayDayReward),
					2365
				},
				{
					typeof(global::Sekai.MasterChallengeLivePlayDayRewardPeriod),
					2366
				},
				{
					typeof(global::Sekai.MasterVirtualLiveCheerMessage),
					2367
				},
				{
					typeof(global::Sekai.MasterVirtualLiveCheerMessageDisplayLimit),
					2373
				},
				{
					typeof(global::Sekai.MasterGameCharacterUnit),
					2374
				},
				{
					typeof(global::Sekai.MasterAvatarAccessory),
					2375
				},
				{
					typeof(global::Sekai.MasterAvatarCostume),
					2376
				},
				{
					typeof(global::Sekai.MasterVirtualShop),
					2378
				},
				{
					typeof(global::Sekai.MasterNGWord),
					2379
				},
				{
					typeof(global::Sekai.MasterEpisodeMusicVideoCostume),
					2384
				},
				{
					typeof(global::Sekai.MasterEventItem),
					2391
				},
				{
					typeof(global::Sekai.EventStoryEpisode),
					2393
				},
				{
					typeof(global::Sekai.MasterEventStory),
					2394
				},
				{
					typeof(global::Sekai.MasterPreliminaryTournament),
					2397
				},
				{
					typeof(global::Sekai.MasterAppeal),
					2398
				},
				{
					typeof(global::Sekai.MasterGameCharacterUnit3DMotion),
					2399
				},
				{
					typeof(global::Sekai.MasterStreamingLiveBGM),
					2400
				},
				{
					typeof(global::Sekai.MasterBondsHonorWord),
					2408
				},
				{
					typeof(global::Sekai.ApiData.MasterHonorBackground),
					2409
				},
				{
					typeof(global::Sekai.ApiData.MasterHonorWord),
					2410
				},
				{
					typeof(global::Sekai.MasterBondsHonorLevel),
					2419
				},
				{
					typeof(global::Sekai.MasterBondsHonor),
					2420
				},
				{
					typeof(global::Sekai.MasterBondLive2d),
					2421
				},
				{
					typeof(global::Sekai.MasterRankMatchPlacement),
					2423
				},
				{
					typeof(global::Sekai.MasterVirtualLivePamphlet),
					2424
				},
				{
					typeof(global::Sekai.MasterMusicAssetVariant),
					2425
				},
				{
					typeof(global::Sekai.MasterLimitedTitleScreen),
					2426
				},
				{
					typeof(global::Sekai.MasterStreamingLiveSetlist),
					2430
				},
				{
					typeof(global::Sekai.MasterStreamingLiveArchive),
					2431
				},
				{
					typeof(global::Sekai.ApiData.MasterWorldBloom),
					2433
				},
				{
					typeof(global::Sekai.MasterVirtualItemRelation),
					2434
				},
				{
					typeof(global::Sekai.MasterAnother3dmvCutIn),
					2435
				},
				{
					typeof(global::Sekai.ApiData.MasterWorldBloomSupportDeckBonus),
					2436
				},
				{
					typeof(global::Sekai.ApiData.MasterMusicSoundTrackCategory),
					2438
				},
				{
					typeof(global::Sekai.ApiData.MasterCharacterArchiveVoiceTag),
					2439
				},
				{
					typeof(Sekai.MasterAreaSpiritWorldTreeReactionLottery),
					2440
				},
				{
					typeof(Sekai.MasterAreaSpiritWorldTree),
					2441
				},
				{
					typeof(global::Sekai.ApiData.MasterAreaDecoration),
					2442
				},
				{
					typeof(global::Sekai.ApiData.MasterSerialCodeCampaign),
					2443
				},
				{
					typeof(global::Sekai.ApiData.MasterSerialCodeItem),
					2444
				},
				{
					typeof(global::Sekai.ApiData.MasterSubGameCharacterPenlightColor),
					2448
				},
				{
					typeof(global::Sekai.ApiData.MasterWorldBloomSupportDeckUnitEventLimitedBonus),
					2449
				},
				{
					typeof(global::Sekai.ApiData.MasterEventCardBonusLimit),
					2452
				},
				{
					typeof(global::Sekai.ApiData.MasterEventTotalPowerLimit),
					2453
				},
				{
					typeof(global::Sekai.ApiData.MasterPenlightUnit),
					2464
				},
				{
					typeof(global::Sekai.SuiteMaster),
					2502
				},
				{
					typeof(global::Sekai.CachedMaserDataAll),
					2503
				},
				{
					typeof(global::Sekai.AnotherUser),
					2508
				},
				{
					typeof(global::Sekai.AnotherUserCard),
					2509
				},
				{
					typeof(global::Sekai.AnotherUserCharacter),
					2510
				},
				{
					typeof(global::Sekai.AnotherUserChallengeLiveSoloStage),
					2511
				},
				{
					typeof(global::Sekai.AnotherUserMusicDifficultyClearCount),
					2512
				},
				{
					typeof(global::Sekai.AnotherUserConfig),
					2513
				},
				{
					typeof(global::Sekai.AnotherTotalPower),
					2515
				},
				{
					typeof(global::CP.StorageLogSettings),
					2520
				},
				{
					typeof(global::Sekai.ImageCache.ImageCacheMeta),
					2521
				},
				{
					typeof(global::Sekai.ImageCache.ImageCacheMetaInfos),
					2522
				},
				{
					typeof(global::Sekai.StampLocalSetting),
					2524
				},
				{
					typeof(global::Sekai.StampViewLocalSetting),
					2525
				},
				{
					typeof(global::Sekai.UserDeckUpdate),
					2531
				},
				{
					typeof(global::Sekai.UserWorldBloomSupportDeckUpdate),
					2532
				},
				{
					typeof(global::Sekai.UpdatedResources),
					2586
				},
				{
					typeof(global::Sekai.UserLive),
					2589
				},
				{
					typeof(global::Sekai.UserStampUsage),
					2613
				},
				{
					typeof(global::Sekai.UserAvatarMotionUsage),
					2614
				},
				{
					typeof(global::Sekai.UserPenlightColorUsage),
					2615
				},
				{
					typeof(global::Sekai.UserVirtualLiveAction),
					2616
				},
				{
					typeof(global::Sekai.MusicPlay),
					2617
				},
				{
					typeof(global::Sekai.LoadingTime),
					2618
				},
				{
					typeof(global::Sekai.UserVirtualLiveLobbyAction),
					2625
				},
				{
					typeof(global::Sekai.ApiData.UserReportChat),
					2628
				},
				{
					typeof(global::Sekai.AccountDeviceIdData),
					2632
				},
				{
					typeof(global::Sekai.MasterStreamingLiveSetlistCharacter),
					2633
				},
				{
					typeof(global::Sekai.MasterStreamingLiveScriptableData),
					2643
				},
				{
					typeof(global::Sekai.UserOfflineEventEntry),
					2662
				},
				{
					typeof(Sekai.ApiData.UserObtainedMaterialAutoExchangeMusicVocal),
					2676
				},
				{
					typeof(global::Sekai.UserObtainResourceResult),
					2678
				},
				{
					typeof(global::Sekai.UserDeckList),
					2701
				},
				{
					typeof(global::Sekai.MasterCharacterRankReward),
					2710
				},
				{
					typeof(Sekai.UserObtainedMaterialAutoExchangeMusicVocal),
					2737
				},
				{
					typeof(global::Sekai.UserConvertedVirtualLiveTotalCheerPointSurplusReward),
					2739
				},
				{
					typeof(Sekai.ApiData.MasterAreaSpiritWorldTreeReactionLottery),
					2758
				},
				{
					typeof(global::Sekai.SnippetMasterResourceBoxCacheData),
					2759
				},
				{
					typeof(global::Sekai.UserData),
					2774
				},
				{
					typeof(Sekai.UserStampFavoriteResource),
					2779
				},
				{
					typeof(global::Sekai.MusicCacheSettingData),
					2788
				},
				{
					typeof(Sekai.ApiData.MasterSubGameCharacter),
					2790
				},
				{
					typeof(global::Sekai.ApiData.MasterUnitAsset),
					2800
				},
				{
					typeof(global::Sekai.ApiData.MasterCostume2dGroup),
					2817
				},
				{
					typeof(Sekai.ApiData.MasterAreaSpiritWorldTree),
					2819
				},
				{
					typeof(global::Sekai.UserChallengeLiveStageResult),
					2845
				},
				{
					typeof(global::Sekai.UserGrantedChallengeLiveHighScoreReward),
					2846
				},
				{
					typeof(global::Sekai.UserChallengeLiveHighScoreResult),
					2847
				},
				{
					typeof(global::Sekai.UserGrantedChallengeLiveHighScoreExpReward),
					2849
				},
				{
					typeof(global::Sekai.ApiData.UserHomeCardSetting),
					2858
				},
				{
					typeof(global::Sekai.UserStoryMusicPlay),
					2874
				}
			};
		}

		internal static object GetFormatter(global::System.Type t)
		{
			if (lookup.TryGetValue(t, out var value))
			{
				if ((uint)value <= 2878u)
				{
					return value switch
					{
						2874 => (object)new global::MessagePack.Formatters.Sekai.UserStoryMusicPlayFormatter(), 
						2858 => new global::MessagePack.Formatters.Sekai.ApiData.UserHomeCardSettingFormatter(), 
						2849 => new global::MessagePack.Formatters.Sekai.UserGrantedChallengeLiveHighScoreExpRewardFormatter(), 
						2847 => new global::MessagePack.Formatters.Sekai.UserChallengeLiveHighScoreResultFormatter(), 
						2846 => new global::MessagePack.Formatters.Sekai.UserGrantedChallengeLiveHighScoreRewardFormatter(), 
						2845 => new global::MessagePack.Formatters.Sekai.UserChallengeLiveStageResultFormatter(), 
						2819 => new MessagePack.Formatters.Sekai.ApiData.MasterAreaSpiritWorldTreeFormatter(), 
						2817 => new global::MessagePack.Formatters.Sekai.ApiData.MasterCostume2dGroupFormatter(), 
						2800 => new global::MessagePack.Formatters.Sekai.ApiData.MasterUnitAssetFormatter(), 
						2790 => new MessagePack.Formatters.Sekai.ApiData.MasterSubGameCharacterFormatter(), 
						2788 => new global::MessagePack.Formatters.Sekai.MusicCacheSettingDataFormatter(), 
						2779 => new MessagePack.Formatters.Sekai.UserStampFavoriteResourceFormatter(), 
						2774 => new global::MessagePack.Formatters.Sekai.UserDataFormatter(), 
						2759 => new global::MessagePack.Formatters.Sekai.SnippetMasterResourceBoxCacheDataFormatter(), 
						2758 => new MessagePack.Formatters.Sekai.ApiData.MasterAreaSpiritWorldTreeReactionLotteryFormatter(), 
						2739 => new global::MessagePack.Formatters.Sekai.UserConvertedVirtualLiveTotalCheerPointSurplusRewardFormatter(), 
						2737 => new MessagePack.Formatters.Sekai.UserObtainedMaterialAutoExchangeMusicVocalFormatter(), 
						2710 => new global::MessagePack.Formatters.Sekai.MasterCharacterRankRewardFormatter(), 
						2701 => new global::MessagePack.Formatters.Sekai.UserDeckListFormatter(), 
						2678 => new global::MessagePack.Formatters.Sekai.UserObtainResourceResultFormatter(), 
						2676 => new MessagePack.Formatters.Sekai.ApiData.UserObtainedMaterialAutoExchangeMusicVocalFormatter(), 
						2662 => new global::MessagePack.Formatters.Sekai.UserOfflineEventEntryFormatter(), 
						2643 => new global::MessagePack.Formatters.Sekai.MasterStreamingLiveScriptableDataFormatter(), 
						2633 => new global::MessagePack.Formatters.Sekai.MasterStreamingLiveSetlistCharacterFormatter(), 
						2632 => new global::MessagePack.Formatters.Sekai.AccountDeviceIdDataFormatter(), 
						2628 => new global::MessagePack.Formatters.Sekai.ApiData.UserReportChatFormatter(), 
						2625 => new global::MessagePack.Formatters.Sekai.UserVirtualLiveLobbyActionFormatter(), 
						2618 => new global::MessagePack.Formatters.Sekai.LoadingTimeFormatter(), 
						2617 => new global::MessagePack.Formatters.Sekai.MusicPlayFormatter(), 
						2616 => new global::MessagePack.Formatters.Sekai.UserVirtualLiveActionFormatter(), 
						2615 => new global::MessagePack.Formatters.Sekai.UserPenlightColorUsageFormatter(), 
						2614 => new global::MessagePack.Formatters.Sekai.UserAvatarMotionUsageFormatter(), 
						2613 => new global::MessagePack.Formatters.Sekai.UserStampUsageFormatter(), 
						2589 => new global::MessagePack.Formatters.Sekai.UserLiveFormatter(), 
						2586 => new global::MessagePack.Formatters.Sekai.UpdatedResourcesFormatter(), 
						2532 => new global::MessagePack.Formatters.Sekai.UserWorldBloomSupportDeckUpdateFormatter(), 
						2531 => new global::MessagePack.Formatters.Sekai.UserDeckUpdateFormatter(), 
						2525 => new global::MessagePack.Formatters.Sekai.StampViewLocalSettingFormatter(), 
						2524 => new global::MessagePack.Formatters.Sekai.StampLocalSettingFormatter(), 
						2522 => new global::MessagePack.Formatters.Sekai.ImageCache.ImageCacheMetaInfosFormatter(), 
						2521 => new global::MessagePack.Formatters.Sekai.ImageCache.ImageCacheMetaFormatter(), 
						2520 => new global::MessagePack.Formatters.CP.StorageLogSettingsFormatter(), 
						2515 => new global::MessagePack.Formatters.Sekai.AnotherTotalPowerFormatter(), 
						2513 => new global::MessagePack.Formatters.Sekai.AnotherUserConfigFormatter(), 
						2512 => new global::MessagePack.Formatters.Sekai.AnotherUserMusicDifficultyClearCountFormatter(), 
						2511 => new global::MessagePack.Formatters.Sekai.AnotherUserChallengeLiveSoloStageFormatter(), 
						2510 => new global::MessagePack.Formatters.Sekai.AnotherUserCharacterFormatter(), 
						2509 => new global::MessagePack.Formatters.Sekai.AnotherUserCardFormatter(), 
						2508 => new global::MessagePack.Formatters.Sekai.AnotherUserFormatter(), 
						2503 => new global::MessagePack.Formatters.Sekai.CachedMaserDataAllFormatter(), 
						2502 => new global::MessagePack.Formatters.Sekai.SuiteMasterFormatter(), 
						2464 => new global::MessagePack.Formatters.Sekai.ApiData.MasterPenlightUnitFormatter(), 
						2453 => new global::MessagePack.Formatters.Sekai.ApiData.MasterEventTotalPowerLimitFormatter(), 
						2452 => new global::MessagePack.Formatters.Sekai.ApiData.MasterEventCardBonusLimitFormatter(), 
						2449 => new global::MessagePack.Formatters.Sekai.ApiData.MasterWorldBloomSupportDeckUnitEventLimitedBonusFormatter(), 
						2448 => new global::MessagePack.Formatters.Sekai.ApiData.MasterSubGameCharacterPenlightColorFormatter(), 
						2444 => new global::MessagePack.Formatters.Sekai.ApiData.MasterSerialCodeItemFormatter(), 
						2443 => new global::MessagePack.Formatters.Sekai.ApiData.MasterSerialCodeCampaignFormatter(), 
						2442 => new global::MessagePack.Formatters.Sekai.ApiData.MasterAreaDecorationFormatter(), 
						2441 => new MessagePack.Formatters.Sekai.MasterAreaSpiritWorldTreeFormatter(), 
						2440 => new MessagePack.Formatters.Sekai.MasterAreaSpiritWorldTreeReactionLotteryFormatter(), 
						2439 => new global::MessagePack.Formatters.Sekai.ApiData.MasterCharacterArchiveVoiceTagFormatter(), 
						2438 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMusicSoundTrackCategoryFormatter(), 
						2436 => new global::MessagePack.Formatters.Sekai.ApiData.MasterWorldBloomSupportDeckBonusFormatter(), 
						2435 => new global::MessagePack.Formatters.Sekai.MasterAnother3dmvCutInFormatter(), 
						2434 => new global::MessagePack.Formatters.Sekai.MasterVirtualItemRelationFormatter(), 
						2433 => new global::MessagePack.Formatters.Sekai.ApiData.MasterWorldBloomFormatter(), 
						2431 => new global::MessagePack.Formatters.Sekai.MasterStreamingLiveArchiveFormatter(), 
						2430 => new global::MessagePack.Formatters.Sekai.MasterStreamingLiveSetlistFormatter(), 
						2426 => new global::MessagePack.Formatters.Sekai.MasterLimitedTitleScreenFormatter(), 
						2425 => new global::MessagePack.Formatters.Sekai.MasterMusicAssetVariantFormatter(), 
						2424 => new global::MessagePack.Formatters.Sekai.MasterVirtualLivePamphletFormatter(), 
						2423 => new global::MessagePack.Formatters.Sekai.MasterRankMatchPlacementFormatter(), 
						2421 => new global::MessagePack.Formatters.Sekai.MasterBondLive2dFormatter(), 
						2420 => new global::MessagePack.Formatters.Sekai.MasterBondsHonorFormatter(), 
						2419 => new global::MessagePack.Formatters.Sekai.MasterBondsHonorLevelFormatter(), 
						2410 => new global::MessagePack.Formatters.Sekai.ApiData.MasterHonorWordFormatter(), 
						2409 => new global::MessagePack.Formatters.Sekai.ApiData.MasterHonorBackgroundFormatter(), 
						2408 => new global::MessagePack.Formatters.Sekai.MasterBondsHonorWordFormatter(), 
						2400 => new global::MessagePack.Formatters.Sekai.MasterStreamingLiveBGMFormatter(), 
						2399 => new global::MessagePack.Formatters.Sekai.MasterGameCharacterUnit3DMotionFormatter(), 
						2398 => new global::MessagePack.Formatters.Sekai.MasterAppealFormatter(), 
						2397 => new global::MessagePack.Formatters.Sekai.MasterPreliminaryTournamentFormatter(), 
						2394 => new global::MessagePack.Formatters.Sekai.MasterEventStoryFormatter(), 
						2393 => new global::MessagePack.Formatters.Sekai.EventStoryEpisodeFormatter(), 
						2391 => new global::MessagePack.Formatters.Sekai.MasterEventItemFormatter(), 
						2384 => new global::MessagePack.Formatters.Sekai.MasterEpisodeMusicVideoCostumeFormatter(), 
						2379 => new global::MessagePack.Formatters.Sekai.MasterNGWordFormatter(), 
						2378 => new global::MessagePack.Formatters.Sekai.MasterVirtualShopFormatter(), 
						2376 => new global::MessagePack.Formatters.Sekai.MasterAvatarCostumeFormatter(), 
						2375 => new global::MessagePack.Formatters.Sekai.MasterAvatarAccessoryFormatter(), 
						2374 => new global::MessagePack.Formatters.Sekai.MasterGameCharacterUnitFormatter(), 
						2373 => new global::MessagePack.Formatters.Sekai.MasterVirtualLiveCheerMessageDisplayLimitFormatter(), 
						2367 => new global::MessagePack.Formatters.Sekai.MasterVirtualLiveCheerMessageFormatter(), 
						2366 => new global::MessagePack.Formatters.Sekai.MasterChallengeLivePlayDayRewardPeriodFormatter(), 
						2365 => new global::MessagePack.Formatters.Sekai.MasterChallengeLivePlayDayRewardFormatter(), 
						2364 => new global::MessagePack.Formatters.Sekai.MasterChallengeLiveCharacterFormatter(), 
						2363 => new global::MessagePack.Formatters.Sekai.MasterChallengeLiveHighScoreRewardFormatter(), 
						2362 => new global::MessagePack.Formatters.Sekai.MasterChallengeLiveStageExFormatter(), 
						2361 => new global::MessagePack.Formatters.Sekai.MasterChallengeLiveStageFormatter(), 
						2360 => new global::MessagePack.Formatters.Sekai.MasterChallengeLiveDeckFormatter(), 
						2359 => new global::MessagePack.Formatters.Sekai.MasterChallengeLiveFormatter(), 
						2358 => new global::MessagePack.Formatters.Sekai.ChallengeLiveDetailFormatter(), 
						2352 => new global::MessagePack.Formatters.Sekai.MasterPenlightColorFormatter(), 
						2351 => new global::MessagePack.Formatters.Sekai.MasterPenlightFormatter(), 
						2345 => new global::MessagePack.Formatters.Sekai.MasterCharacterRankFormatter(), 
						2344 => new global::MessagePack.Formatters.Sekai.CharacterRankAchieveResourceFormatter(), 
						2342 => new global::MessagePack.Formatters.Sekai.ApiData.MasterHomeExchangeButtonFormatter(), 
						2341 => new global::MessagePack.Formatters.Sekai.MasterMaterialExchangeSummaryFormatter(), 
						2337 => new global::MessagePack.Formatters.Sekai.MasterCardSkillCostFormatter(), 
						2336 => new global::MessagePack.Formatters.Sekai.MasterMasterLessonRewardFormatter(), 
						2335 => new global::MessagePack.Formatters.Sekai.MasterMasterLessonFormatter(), 
						2334 => new global::MessagePack.Formatters.Sekai.MasterLessonCostFormatter(), 
						2333 => new global::MessagePack.Formatters.Sekai.MasterLiveStageFormatter(), 
						2332 => new global::MessagePack.Formatters.Sekai.MasterRuleSlideFormatter(), 
						2331 => new global::MessagePack.Formatters.Sekai.MasterTopicFormatter(), 
						2329 => new global::MessagePack.Formatters.Sekai.MasterCostume3DModelFormatter(), 
						2328 => new global::MessagePack.Formatters.Sekai.MasterCostume3DFormatter(), 
						2318 => new global::MessagePack.Formatters.Sekai.MasterIngameCutinsFormatter(), 
						2315 => new global::MessagePack.Formatters.Sekai.MasterMaterialFormatter(), 
						2314 => new global::MessagePack.Formatters.Sekai.MasterAreaItemFormatter(), 
						2313 => new global::MessagePack.Formatters.Sekai.MasterPlayLevelScoreFormatter(), 
						2312 => new global::MessagePack.Formatters.Sekai.MasterSkillFormatter(), 
						2311 => new global::MessagePack.Formatters.Sekai.MasterSkillEffectFormatter(), 
						2310 => new global::MessagePack.Formatters.Sekai.MasterSkillEnhanceFormatter(), 
						2309 => new global::MessagePack.Formatters.Sekai.MasterSkillEnhanceConditionFormatter(), 
						2308 => new global::MessagePack.Formatters.Sekai.MasterSkillEffectDetailFormatter(), 
						2307 => new global::MessagePack.Formatters.Sekai.MasterCharacter2DFormatter(), 
						2306 => new global::MessagePack.Formatters.Sekai.MasterActionSetFormatter(), 
						2305 => new global::MessagePack.Formatters.Sekai.MasterUnitProfileFormatter(), 
						2304 => new global::MessagePack.Formatters.Sekai.MasterGameCharacterFormatter(), 
						2303 => new global::MessagePack.Formatters.Sekai.MasterClientConfigFormatter(), 
						2301 => new global::MessagePack.Formatters.Sekai.UserAppealFormatter(), 
						2299 => new global::MessagePack.Formatters.Sekai.ApiData.MasterPlayerFrameFormatter(), 
						2292 => new global::MessagePack.Formatters.Sekai.UserMultiIngameCutinsFormatter(), 
						2279 => new global::MessagePack.Formatters.Sekai.UserPrivateRoomSettingsFormatter(), 
						2268 => new global::MessagePack.Formatters.Sekai.MasterMusicTagFormatter(), 
						2266 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMaterialAutoExchangeMusicVocalFormatter(), 
						2265 => new global::MessagePack.Formatters.Sekai.MasterEventRarityBonusRateFormatter(), 
						2246 => new global::MessagePack.Formatters.Sekai.MasterEventFormatter(), 
						2236 => new global::MessagePack.Formatters.Sekai.LiveSettingDataFormatter(), 
						2235 => new global::MessagePack.Formatters.Sekai.MasterMusicOriginalFormatter(), 
						2233 => new global::MessagePack.Formatters.Sekai.ACLocalCacheDataFormatter(), 
						2212 => new global::MessagePack.Formatters.Sekai.ApiData.MasterLiveClearVoiceFormatter(), 
						2211 => new global::MessagePack.Formatters.Sekai.MasterSpecialSeasonAreaFormatter(), 
						2210 => new global::MessagePack.Formatters.Sekai.MasterSpecialSeasonFormatter(), 
						2208 => new global::MessagePack.Formatters.Sekai.MasterBiilingProductFormatter(), 
						2201 => new global::MessagePack.Formatters.Sekai.ApiData.MasterCostume2dFormatter(), 
						2200 => new global::MessagePack.Formatters.Sekai.MasterPaidVirtualLiveFormatter(), 
						2185 => new global::MessagePack.Formatters.Sekai.ApiData.MasterPlayerFrameGroupFormatter(), 
						2177 => new global::MessagePack.Formatters.Sekai.MasterStreamingLiveTicketFormatter(), 
						2171 => new global::MessagePack.Formatters.Sekai.MasterRankMatchPenaltyFormatter(), 
						2122 => new MessagePack.Formatters.Sekai.ApiData.MasterCardExtraFormatter(), 
						2112 => new global::MessagePack.Formatters.Sekai.MasterPlayerRankRewardFormatter(), 
						2109 => new global::MessagePack.Formatters.Sekai.MasterReleaseConditionFormatter(), 
						2105 => new global::MessagePack.Formatters.Sekai.PrivateRoomNumberPayloadFormatter(), 
						2100 => new global::MessagePack.Formatters.Sekai.UserMvDeckDataFormatter(), 
						2099 => new global::MessagePack.Formatters.Sekai.UserMvDeckFormatter(), 
						2097 => new global::MessagePack.Formatters.Sekai.MasterBondFormatter(), 
						2093 => new global::MessagePack.Formatters.Sekai.MasterFacilityFormatter(), 
						2090 => new global::MessagePack.Formatters.Sekai.ImageCache.ImageCacheFormatter(), 
						2089 => new global::MessagePack.Formatters.Sekai.MasterIngamePlayLevelsFormatter(), 
						2080 => new global::MessagePack.Formatters.Sekai.MasterSkillPracticeTicketFormatter(), 
						2074 => new global::MessagePack.Formatters.Sekai.MasterResourceBoxFormatter(), 
						2073 => new global::MessagePack.Formatters.Sekai.ResourceBoxDetailFormatter(), 
						2061 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMusicCategoryFormatter(), 
						2052 => new global::MessagePack.Formatters.Sekai.MasterMusicAllFormatter(), 
						2051 => new global::MessagePack.Formatters.Sekai.MasterMusicVideoCharacterFormatter(), 
						2050 => new global::MessagePack.Formatters.Sekai.MasterMusicAchievementFormatter(), 
						2049 => new global::MessagePack.Formatters.Sekai.MasterMusicVocalFormatter(), 
						2048 => new global::MessagePack.Formatters.Sekai.MasterMusicVocalCharacterFormatter(), 
						2047 => new global::MessagePack.Formatters.Sekai.MasterMusicDifficultyFormatter(), 
						2046 => new global::MessagePack.Formatters.Sekai.MasterMusicArtistFormatter(), 
						2045 => new global::MessagePack.Formatters.Sekai.MasterMusicFormatter(), 
						2044 => new global::MessagePack.Formatters.Sekai.ApiData.MasterSerialCodeCampaignRewardFormatter(), 
						2041 => new global::MessagePack.Formatters.Sekai.MasterRankMatchBonusPointConditionFormatter(), 
						2040 => new global::MessagePack.Formatters.Sekai.MasterRankMatchTierBonusPointFormatter(), 
						2032 => new global::MessagePack.Formatters.Sekai.UserLivePointFormatter(), 
						2030 => new global::MessagePack.Formatters.Sekai.UserBondsUpdateExpResultFormatter(), 
						2029 => new global::MessagePack.Formatters.Sekai.DeckCardUpdateExpResultFormatter(), 
						2024 => new global::MessagePack.Formatters.Sekai.MasterPaidVirtualLiveShopCostFormatter(), 
						2021 => new global::MessagePack.Formatters.Sekai.MasterSystemLive2DFormatter(), 
						2013 => new global::MessagePack.Formatters.Sekai.MasterEventMusicFormatter(), 
						2012 => new global::MessagePack.Formatters.Sekai.ApiData.MasterGoogleAchievementFormatter(), 
						2010 => new global::MessagePack.Formatters.Sekai.MasterCardFormatter(), 
						2009 => new global::MessagePack.Formatters.Sekai.MasterMasterLessonAchieveResourceFormatter(), 
						2008 => new global::MessagePack.Formatters.Sekai.MasterSpecialTrainingCostFormatter(), 
						2007 => new global::MessagePack.Formatters.Sekai.MasterCardParameterFormatter(), 
						2006 => new global::MessagePack.Formatters.Sekai.MasterVirtualLiveCheerMessageRelationFormatter(), 
						2002 => new global::MessagePack.Formatters.Sekai.MasterAvatarMotionFormatter(), 
						1999 => new global::MessagePack.Formatters.Sekai.UserMusicListFormatter(), 
						1997 => new global::MessagePack.Formatters.Sekai.ApiData.MasterLimitedTimeMusicFormatter(), 
						1985 => new global::MessagePack.Formatters.Sekai.MasterIngameCutinCharactersFormatter(), 
						1982 => new global::MessagePack.Formatters.Sekai.MasterCharacter3DFormatter(), 
						1981 => new global::MessagePack.Formatters.Sekai.MasterRankMatchClassFormatter(), 
						1980 => new global::MessagePack.Formatters.Sekai.MasterRankMatchGradeFormatter(), 
						1979 => new global::MessagePack.Formatters.Sekai.MasterRankMatchTierFormatter(), 
						1978 => new global::MessagePack.Formatters.Sekai.MasterEpisodeCharacterFormatter(), 
						1975 => new global::MessagePack.Formatters.Sekai.UserSNCParamFormatter(), 
						1972 => new global::MessagePack.Formatters.Sekai.UserAuthFormatter(), 
						1963 => new global::MessagePack.Formatters.Sekai.UserNameGameDataFormatter(), 
						1946 => new global::MessagePack.Formatters.Sekai.UserBanInfoFormatter(), 
						1942 => new global::MessagePack.Formatters.Sekai.ApiData.MasterEventSkillScoreUpLimitFormatter(), 
						1940 => new global::MessagePack.Formatters.Sekai.MasterLevelFormatter(), 
						1937 => new global::MessagePack.Formatters.Sekai.AppInfoResponseFormatter(), 
						1935 => new global::MessagePack.Formatters.Sekai.SystemAppVersionFormatter(), 
						1934 => new global::MessagePack.Formatters.Sekai.SystemResponseFormatter(), 
						1931 => new global::MessagePack.Formatters.Sekai.MasterPracticeTicketFormatter(), 
						1929 => new global::MessagePack.Formatters.Sekai.MasterShopFormatter(), 
						1927 => new global::MessagePack.Formatters.Sekai.UnitUpdateExpResultFormatter(), 
						1926 => new global::MessagePack.Formatters.Sekai.UserAreaListFormatter(), 
						1925 => new global::MessagePack.Formatters.Sekai.MasterJewelBehaviorFormatter(), 
						1923 => new global::MessagePack.Formatters.Sekai.MasterAvatarCoordinateFormatter(), 
						1920 => new global::MessagePack.Formatters.Sekai.UserInvitationFormatter(), 
						1889 => new global::MessagePack.Formatters.Sekai.MasterEventExchangeSummaryFormatter(), 
						1885 => new global::MessagePack.Formatters.Sekai.ApiData.MasterPlayerFramePartFormatter(), 
						1880 => new global::MessagePack.Formatters.Sekai.ApplicationLocalSettingsFormatter(), 
						1866 => new global::MessagePack.Formatters.Sekai.MVCacheSettingDataFormatter(), 
						1865 => new global::MessagePack.Formatters.Sekai.MVCacheEntryFormatter(), 
						1862 => new global::MessagePack.Formatters.Sekai.VolumeSettingDataFormatter(), 
						1861 => new global::MessagePack.Formatters.Sekai.MusicSelectLastSettingDataFormatter(), 
						1860 => new global::MessagePack.Formatters.Sekai.CharaTicketItemFilterDialog_SettingDataFormatter(), 
						1859 => new global::MessagePack.Formatters.Sekai.SortFilterSettingDataFormatter(), 
						1858 => new MessagePack.Formatters.Sekai.MasterSubGameCharacterFormatter(), 
						1854 => new global::MessagePack.Formatters.Sekai.UserReportReasonFormatter(), 
						1853 => new global::MessagePack.Formatters.Sekai.UserSkillPracticeTicketListFormatter(), 
						1851 => new global::MessagePack.Formatters.Sekai.UserRestrictInfoFormatter(), 
						1844 => new global::MessagePack.Formatters.Sekai.ApiData.MasterVirtualLiveTransitionItemFormatter(), 
						1843 => new global::MessagePack.Formatters.Sekai.MasterEventStoryUnitFormatter(), 
						1841 => new global::MessagePack.Formatters.Sekai.MasterWordingFormatter(), 
						1840 => new global::MessagePack.Formatters.Sekai.MasterStreamingLiveCategoryFormatter(), 
						1835 => new global::MessagePack.Formatters.Sekai.MasterTipFormatter(), 
						1834 => new global::MessagePack.Formatters.Sekai.MasterCardCostume3DFormatter(), 
						1824 => new global::MessagePack.Formatters.Sekai.MasterEpisodeBackgroundMusicFormatter(), 
						1823 => new global::MessagePack.Formatters.Sekai.ApiData.MasterEventShuffleUnitBonusFormatter(), 
						1821 => new global::MessagePack.Formatters.Sekai.DeckCardOrderLocalSettingsFormatter(), 
						1820 => new global::MessagePack.Formatters.Sekai.DeckCardOrderEntryFormatter(), 
						1818 => new global::MessagePack.Formatters.Sekai.ApiData.MasterWorldBloomSupportDeckSkillLevelBonusFormatter(), 
						1817 => new global::MessagePack.Formatters.Sekai.MusicCollaborationModeCacheDataFormatter(), 
						1816 => new global::MessagePack.Formatters.Sekai.ApiData.MasterVirtualLiveGroupFormatter(), 
						1814 => new global::MessagePack.Formatters.Sekai.ApiData.MasterCharacterArchiveVoiceFormatter(), 
						1813 => new global::MessagePack.Formatters.Sekai.MasterUnitStoryEpisodeGroupFormatter(), 
						1806 => new global::MessagePack.Formatters.Sekai.UserStampUseHistoryFormatter(), 
						1804 => new global::MessagePack.Formatters.Sekai.ApiData.MasterEventHonorBonusFormatter(), 
						1801 => new global::MessagePack.Formatters.Sekai.UserBondListFormatter(), 
						1800 => new global::MessagePack.Formatters.Sekai.MasterCostume3DShopItemFormatter(), 
						1790 => new global::MessagePack.Formatters.Sekai.UserPracticeTicketListFormatter(), 
						1788 => new global::MessagePack.Formatters.Sekai.MasterEventCardFormatter(), 
						1787 => new global::MessagePack.Formatters.Sekai.ApiData.UserHomeCardFormatter(), 
						1786 => new global::MessagePack.Formatters.Sekai.MasterHonorGroupFormatter(), 
						1785 => new global::MessagePack.Formatters.Sekai.MasterHonorFormatter(), 
						1784 => new global::MessagePack.Formatters.Sekai.MasterHonorLevelFormatter(), 
						1781 => new global::MessagePack.Formatters.Sekai.RuleAgreementsFormatter(), 
						1780 => new global::MessagePack.Formatters.Sekai.MasterOneTimeBehaviorFormatter(), 
						1777 => new global::MessagePack.Formatters.Sekai.AssetBundleClientMetaInfoFormatter(), 
						1776 => new global::MessagePack.Formatters.Sekai.AssetBundleClientMetaElementFormatter(), 
						1775 => new global::MessagePack.Formatters.Sekai.AssetBundleInfoFormatter(), 
						1774 => new global::MessagePack.Formatters.Sekai.EditorAssetBundleInfoFormatter(), 
						1773 => new global::MessagePack.Formatters.Sekai.AssetBundleElementFormatter(), 
						1772 => new global::MessagePack.Formatters.Sekai.UsageHistoryDataFormatter(), 
						1770 => new global::MessagePack.Formatters.Sekai.MasterAreaPlaylistFormatter(), 
						1768 => new global::MessagePack.Formatters.Sekai.PublishedFilteredDataFormatter(), 
						1767 => new global::MessagePack.Formatters.Sekai.ReadHistoryDataFormatter(), 
						1766 => new global::MessagePack.Formatters.Sekai.CharacterRankBadgeSettingFormatter(), 
						1759 => new global::MessagePack.Formatters.Sekai.ApiData.MasterCollaborationModeFormatter(), 
						1756 => new global::MessagePack.Formatters.Sekai.ApiData.MasterEventBreakTimeFormatter(), 
						1754 => new global::MessagePack.Formatters.Sekai.ApiData.UserStreamingLiveLoadingTimeFormatter(), 
						1746 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMusicNewlyWrittenInstrumentalFormatter(), 
						1739 => new global::MessagePack.Formatters.Sekai.UserReportVirtualLiveChatFormatter(), 
						1736 => new global::MessagePack.Formatters.Sekai.MasterUnitStoryFormatter(), 
						1735 => new global::MessagePack.Formatters.Sekai.MasterUnitStoryChapterFormatter(), 
						1734 => new global::MessagePack.Formatters.Sekai.MasterUnitStoryEpisodeFormatter(), 
						1722 => new global::MessagePack.Formatters.Sekai.ApiData.MasterCostume3dModelDefaultHairFormatter(), 
						1718 => new global::MessagePack.Formatters.Sekai.MasterMusicCollaborationFormatter(), 
						1716 => new global::MessagePack.Formatters.Sekai.MasterVirtualLiveStageFormatter(), 
						1713 => new global::MessagePack.Formatters.Sekai.ApiData.MasterCostume3dModelNotAvailablePatternFormatter(), 
						1706 => new global::MessagePack.Formatters.Sekai.MasterCardExchangeResourceFormatter(), 
						1705 => new global::MessagePack.Formatters.Sekai.ApiData.MasterWorldBloomSupportDeckMasterRankBonusFormatter(), 
						1704 => new global::MessagePack.Formatters.Sekai.ApplicationLocalVersionDataFormatter(), 
						1690 => new global::MessagePack.Formatters.Sekai.UpdateExpResultFormatter(), 
						1688 => new global::MessagePack.Formatters.Sekai.UserCardListFormatter(), 
						1687 => new global::MessagePack.Formatters.Sekai.MasterSpecialStoryFormatter(), 
						1686 => new global::MessagePack.Formatters.Sekai.MasterSpecialStoryEpisodeFormatter(), 
						1681 => new global::MessagePack.Formatters.Sekai.MasterStampFormatter(), 
						1680 => new global::MessagePack.Formatters.Sekai.MasterAreaItemLevelFormatter(), 
						1676 => new global::MessagePack.Formatters.Sekai.MasterBondRankUpLive2dFormatter(), 
						1658 => new global::MessagePack.Formatters.Sekai.MasterMusicDanceMembersFormatter(), 
						1655 => new global::MessagePack.Formatters.Sekai.MasterConfigFormatter(), 
						1650 => new global::MessagePack.Formatters.Sekai.MasterVirtualBoothShopFormatter(), 
						1649 => new global::MessagePack.Formatters.Sekai.MusicSettingDataListFormatter(), 
						1648 => new global::MessagePack.Formatters.Sekai.MusicSettingDataFormatter(), 
						1617 => new global::MessagePack.Formatters.Sekai.MasterEventDeckBonusFormatter(), 
						1612 => new global::MessagePack.Formatters.Sekai.ApiData.MasterCardSupplyFormatter(), 
						1610 => new global::MessagePack.Formatters.Sekai.MasterRankMatchSeasonFormatter(), 
						1609 => new global::MessagePack.Formatters.Sekai.MasterRankMatchSeasonTierMusicPlayLevelsFormatter(), 
						1608 => new global::MessagePack.Formatters.Sekai.MasterRankMatchSeasonTierRewardFormatter(), 
						1607 => new global::MessagePack.Formatters.Sekai.MasterRankMatchSeasonTierMusicFormatter(), 
						1606 => new global::MessagePack.Formatters.Sekai.MasterRankMatchSeasonPlayableTimeFormatter(), 
						1605 => new global::MessagePack.Formatters.Sekai.MasterCardRarityFormatter(), 
						1603 => new global::MessagePack.Formatters.Sekai.ApiData.UserPlayerFrameAttachFormatter(), 
						1592 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMusicSoundTrackFormatter(), 
						1584 => new global::MessagePack.Formatters.Sekai.PostStoryEpisodeBookmarkResponseFormatter(), 
						1582 => new global::MessagePack.Formatters.Sekai.PostStoryEpisodeBookmarkRequestFormatter(), 
						1581 => new global::MessagePack.Formatters.Sekai.UserStoryEpisodeBookmarkFormatter(), 
						1580 => new global::MessagePack.Formatters.Sekai.MasterBondsRewardFormatter(), 
						1577 => new global::MessagePack.Formatters.Sekai.MasterAvatarSkinColorFormatter(), 
						1573 => new global::MessagePack.Formatters.Sekai.ApiData.MasterWorldBloomCostume2dFormatter(), 
						1572 => new global::MessagePack.Formatters.Sekai.MasterOutsideCharacterFormatter(), 
						1562 => new global::MessagePack.Formatters.Sekai.MusicSelectSortFilterSettingDataFormatter(), 
						1557 => new global::MessagePack.Formatters.Sekai.MasterAreaFormatter(), 
						1552 => new global::MessagePack.Formatters.Sekai.MasterVirtualLiveFormatter(), 
						1551 => new global::MessagePack.Formatters.Sekai.MasterVirtualLiveInformationFormatter(), 
						1550 => new global::MessagePack.Formatters.Sekai.MasterVirtualLiveBackgroundMusicFormatter(), 
						1549 => new global::MessagePack.Formatters.Sekai.MasterVirtualLiveAppealFormatter(), 
						1548 => new global::MessagePack.Formatters.Sekai.ApiData.MasterVirtualLiveVirtualItemOverrideCostFormatter(), 
						1547 => new global::MessagePack.Formatters.Sekai.MasterVirtualItemFormatter(), 
						1546 => new global::MessagePack.Formatters.Sekai.VirtualLiveWaitingRoomFormatter(), 
						1545 => new global::MessagePack.Formatters.Sekai.ApiData.MasterVirtualLiveTotalCheerPointSurplusRewardFormatter(), 
						1544 => new global::MessagePack.Formatters.Sekai.ApiData.MasterVirtualLiveTotalCheerPointRewardFormatter(), 
						1543 => new global::MessagePack.Formatters.Sekai.MasterVirtualLiveCheerPointRewardFormatter(), 
						1542 => new global::MessagePack.Formatters.Sekai.MasterVirtualLiveRewardFormatter(), 
						1541 => new global::MessagePack.Formatters.Sekai.MasterVirtualLiveCharacterFormatter(), 
						1539 => new global::MessagePack.Formatters.Sekai.MasterVirtualLiveScheduleFormatter(), 
						1538 => new global::MessagePack.Formatters.Sekai.MasterVirtualLiveSetlistFormatter(), 
						1536 => new global::MessagePack.Formatters.Sekai.MasterMaterialAutoExchangeMusicVocalsFormatter(), 
						1534 => new global::MessagePack.Formatters.Sekai.ApiData.MasterCardSupplyGroupFormatter(), 
						1532 => new MessagePack.Formatters.Sekai.MasterCardExtraFormatter(), 
						1531 => new global::MessagePack.Formatters.Sekai.MasterCharacterProfileFormatter(), 
						1528 => new global::MessagePack.Formatters.Sekai.SuiteUserFormatter(), 
						1520 => new global::MessagePack.Formatters.Sekai.ApiData.UserVirtualLiveTransitionItemFormatter(), 
						1514 => new global::MessagePack.Formatters.Sekai.UserPlatformsFormatter(), 
						1512 => new global::MessagePack.Formatters.Sekai.ApiData.UserLiveCharacterArchiveVoiceFormatter(), 
						1511 => new global::MessagePack.Formatters.Sekai.ApiData.UserWorldBloomFormatter(), 
						1510 => new global::MessagePack.Formatters.Sekai.ApiData.UserWorldBloomSupportDeckFormatter(), 
						1462 => new global::MessagePack.Formatters.Sekai.ApiData.UserSerialCodeItemFormatter(), 
						1461 => new global::MessagePack.Formatters.Sekai.UserEventArchiveCompleteReadRewardFormatter(), 
						1460 => new global::MessagePack.Formatters.Sekai.UserBookmarkedStoryFormatter(), 
						1458 => new global::MessagePack.Formatters.Sekai.UserPaidVirtualLiveStatusFormatter(), 
						1456 => new global::MessagePack.Formatters.Sekai.UserPaidVirtualLiveFormatter(), 
						1454 => new global::MessagePack.Formatters.Sekai.UserOfflineEventFormatter(), 
						1452 => new global::MessagePack.Formatters.Sekai.UserMusicMyListFormatter(), 
						1450 => new global::MessagePack.Formatters.Sekai.UserBlockDataFormatter(), 
						1445 => new global::MessagePack.Formatters.Sekai.UserRankMatchSeasonFormatter(), 
						1443 => new global::MessagePack.Formatters.Sekai.ApiData.UserHonorWordFormatter(), 
						1442 => new global::MessagePack.Formatters.Sekai.ApiData.UserHonorBackgroundFormatter(), 
						1441 => new global::MessagePack.Formatters.Sekai.UserBondsHonorWordFormatter(), 
						1440 => new global::MessagePack.Formatters.Sekai.UserBondsHonorFormatter(), 
						1435 => new global::MessagePack.Formatters.Sekai.UserUnprocessedOrderFormatter(), 
						1434 => new global::MessagePack.Formatters.Sekai.UserVirtualLivePamphletFormatter(), 
						1433 => new global::MessagePack.Formatters.Sekai.UserUsedStreamingLiveTicketsFormatter(), 
						1432 => new global::MessagePack.Formatters.Sekai.UserStreamingLiveTicketFormatter(), 
						1414 => new global::MessagePack.Formatters.Sekai.ViewableAppealFormatter(), 
						1413 => new global::MessagePack.Formatters.Sekai.UserMusicAchievementFormatter(), 
						1404 => new global::MessagePack.Formatters.Sekai.UserLoginStatusFormatter(), 
						1402 => new global::MessagePack.Formatters.Sekai.ApiData.UserPlayerFrameFormatter(), 
						1401 => new global::MessagePack.Formatters.Sekai.ApiData.PlayerFramePartsLayoutItemFormatter(), 
						1400 => new global::MessagePack.Formatters.Sekai.UserArchiveEventEpisodeStatusFormatter(), 
						1399 => new global::MessagePack.Formatters.Sekai.UserAutoLiveFormatter(), 
						1395 => new global::MessagePack.Formatters.Sekai.UserEventBreakTimeFormatter(), 
						1394 => new global::MessagePack.Formatters.Sekai.UserEventExchangeFormatter(), 
						1393 => new global::MessagePack.Formatters.Sekai.UserEventEpisodeStatusFormatter(), 
						1392 => new global::MessagePack.Formatters.Sekai.UserEventItemFormatter(), 
						1391 => new global::MessagePack.Formatters.Sekai.UserEventFormatter(), 
						1390 => new global::MessagePack.Formatters.Sekai.UserInheritFormatter(), 
						1389 => new global::MessagePack.Formatters.Sekai.UserPlatformInheritFormatter(), 
						1388 => new global::MessagePack.Formatters.Sekai.UserReleaseConditionFormatter(), 
						1385 => new global::MessagePack.Formatters.Sekai.UserPenlightFormatter(), 
						1384 => new global::MessagePack.Formatters.Sekai.UserAvatarMotionFavoriteFormatter(), 
						1383 => new global::MessagePack.Formatters.Sekai.UserAvatarMotionFormatter(), 
						1382 => new global::MessagePack.Formatters.Sekai.UserAvatarCoordinateFormatter(), 
						1381 => new global::MessagePack.Formatters.Sekai.UserAvatarSkinColorFormatter(), 
						1380 => new global::MessagePack.Formatters.Sekai.UserAvatarCostumeFormatter(), 
						1379 => new global::MessagePack.Formatters.Sekai.UserAvatarAccessoryFormatter(), 
						1378 => new global::MessagePack.Formatters.Sekai.UserAvatarFormatter(), 
						1373 => new global::MessagePack.Formatters.Sekai.UserVirtualLiveRewardFormatter(), 
						1372 => new global::MessagePack.Formatters.Sekai.UserArchiveVirtualLiveStatusFormatter(), 
						1370 => new global::MessagePack.Formatters.Sekai.UserVirtualLiveScheduleStatusFormatter(), 
						1369 => new global::MessagePack.Formatters.Sekai.UserVirtualShopFormatter(), 
						1367 => new global::MessagePack.Formatters.Sekai.UserNewsFormatter(), 
						1366 => new global::MessagePack.Formatters.Sekai.UserOneTimeBehaviorFormatter(), 
						1365 => new global::MessagePack.Formatters.Sekai.UserCharacterLiveUsageCountFormatter(), 
						1364 => new global::MessagePack.Formatters.Sekai.UserChallengeLiveHighScoreRewardFormatter(), 
						1363 => new global::MessagePack.Formatters.Sekai.UserChallengeLiveSoloStageFormatter(), 
						1362 => new global::MessagePack.Formatters.Sekai.UserChallengeLiveSoloResultFormatter(), 
						1361 => new global::MessagePack.Formatters.Sekai.UserChallengeLiveSoloDeckFormatter(), 
						1360 => new global::MessagePack.Formatters.Sekai.UserChallengeLivePlayDayFormatter(), 
						1359 => new global::MessagePack.Formatters.Sekai.UserChallengeLivePlayStatusFormatter(), 
						1358 => new global::MessagePack.Formatters.Sekai.UserProfileFormatter(), 
						1357 => new global::MessagePack.Formatters.Sekai.UserProfileHonorFormatter(), 
						1355 => new global::MessagePack.Formatters.Sekai.UserHonorFormatter(), 
						1354 => new global::MessagePack.Formatters.Sekai.UserFixCostumeFormatter(), 
						1345 => new global::MessagePack.Formatters.Sekai.UserCharacterFormatter(), 
						1344 => new global::MessagePack.Formatters.Sekai.UserStampFavoriteTabsFormatter(), 
						1343 => new global::MessagePack.Formatters.Sekai.UserStampFormatter(), 
						1338 => new global::MessagePack.Formatters.Sekai.UserMaterialExchangeFormatter(), 
						1337 => new global::MessagePack.Formatters.Sekai.UserHomeBannerFormatter(), 
						1336 => new global::MessagePack.Formatters.Sekai.UserTopicFormatter(), 
						1335 => new global::MessagePack.Formatters.Sekai.UserCharacterCostume3DFormatter(), 
						1333 => new global::MessagePack.Formatters.Sekai.UserCostume3DStatusFormatter(), 
						1331 => new global::MessagePack.Formatters.Sekai.UserUnitFormatter(), 
						1330 => new global::MessagePack.Formatters.Sekai.UserEpisodeStatusFormatter(), 
						1327 => new global::MessagePack.Formatters.Sekai.ApiData.UserVirtualLiveTotalCheerPointRewardFormatter(), 
						1326 => new global::MessagePack.Formatters.Sekai.ApiData.UserVirtualItemFormatter(), 
						1325 => new global::MessagePack.Formatters.Sekai.UserMaterialFormatter(), 
						1324 => new global::MessagePack.Formatters.Sekai.UserSkillPracticeTicketFormatter(), 
						1323 => new global::MessagePack.Formatters.Sekai.UserPracticeTicketFormatter(), 
						1322 => new global::MessagePack.Formatters.Sekai.UserShopFormatter(), 
						1320 => new global::MessagePack.Formatters.Sekai.UserMusicResultFormatter(), 
						1319 => new global::MessagePack.Formatters.Sekai.UserMusicVocalFormatter(), 
						1318 => new global::MessagePack.Formatters.Sekai.UserMusicFormatter(), 
						1317 => new global::MessagePack.Formatters.Sekai.UserDeckFormatter(), 
						1316 => new global::MessagePack.Formatters.Sekai.UserBondsFormatter(), 
						1315 => new global::MessagePack.Formatters.Sekai.UserCardFormatter(), 
						1314 => new global::MessagePack.Formatters.Sekai.UserCardEpisodeFormatter(), 
						1313 => new global::MessagePack.Formatters.Sekai.UserAreaFormatter(), 
						1312 => new global::MessagePack.Formatters.Sekai.UserAreaStatusFormatter(), 
						1311 => new global::MessagePack.Formatters.Sekai.UserAreaPlaylistStatusFormatter(), 
						1310 => new global::MessagePack.Formatters.Sekai.UserAreaItemFormatter(), 
						1309 => new global::MessagePack.Formatters.Sekai.UserActionSetFormatter(), 
						1308 => new global::MessagePack.Formatters.Sekai.UserConfigFormatter(), 
						1305 => new global::MessagePack.Formatters.Sekai.ChargedCurrencyFormatter(), 
						1304 => new global::MessagePack.Formatters.Sekai.UserGamedata_PaidUnitPriceFormatter(), 
						1303 => new global::MessagePack.Formatters.Sekai.UserGamedataFormatter(), 
						1302 => new global::MessagePack.Formatters.Sekai.UserRegistrationFormatter(), 
						1298 => new MessagePack.Formatters.Sekai.ApiData.UserStampFavoriteResourceFormatter(), 
						1297 => new global::MessagePack.Formatters.Sekai.UserStampFavoriteFormatter(), 
						1296 => new global::MessagePack.Formatters.Sekai.ApiData.UserStampFavoriteTabFormatter(), 
						1294 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMaterialExchangeFormatter(), 
						1293 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMaterialExchangeRelationParentFormatter(), 
						1292 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMaterialExchangeRelationChildFormatter(), 
						1291 => new global::MessagePack.Formatters.Sekai.ApiData.MasterMaterialExchangeCostFormatter(), 
						1286 => new global::MessagePack.Formatters.Sekai.ApiData.MasterWorldBloomSupportDeckCharacterBonusFormatter(), 
						1285 => new global::MessagePack.Formatters.Sekai.MasterCardEpisodeFormatter(), 
						1284 => new global::MessagePack.Formatters.Sekai.UserResourceFormatter(), 
						1278 => new global::MessagePack.Formatters.Sekai.MusicCacheNumTypeFormatter(), 
						1275 => new global::MessagePack.Formatters.Sekai.MusicSelectionTypeFormatter(), 
						1274 => new global::MessagePack.Formatters.Sekai.ScoreCalculateTypeFormatter(), 
						1269 => new global::MessagePack.Formatters.Sekai.StampSortModeFormatter(), 
						1268 => new global::MessagePack.Formatters.Sekai.StampViewPageFormatter(), 
						1266 => new global::MessagePack.Formatters.Sekai.StoryTypeFormatter(), 
						1264 => new global::MessagePack.Formatters.Sekai.CardRarityTypeFormatter(), 
						1263 => new global::MessagePack.Formatters.Sekai.MVQualityTypeFormatter(), 
						1262 => new global::MessagePack.Formatters.Sekai.LiveModeTypeFormatter(), 
						1258 => new global::MessagePack.Formatters.Sekai.CardSupplyTypeFormatter(), 
						1254 => new global::MessagePack.Formatters.Sekai.VLQualityFormatter(), 
						1253 => new global::MessagePack.Formatters.Sekai.VLVisibleAvatarFormatter(), 
						1246 => new global::MessagePack.Formatters.Sekai.PossessionStateFormatter(), 
						1239 => new global::MessagePack.Formatters.Sekai.MusicListViewModeFormatter(), 
						1238 => new global::MessagePack.Formatters.Sekai.CategoryTabTypeFormatter(), 
						1237 => new global::MessagePack.Formatters.Sekai.FilterTypeFormatter(), 
						1236 => new global::MessagePack.Formatters.Sekai.FilterAlreadyHaveFormatter(), 
						1235 => new global::MessagePack.Formatters.Sekai.SortKeyFormatter(), 
						1234 => new global::MessagePack.Formatters.Sekai.FilterCostumeTypeFormatter(), 
						1233 => new global::MessagePack.Formatters.Sekai.SkillFilterTypeFormatter(), 
						1232 => new global::MessagePack.Formatters.Sekai.CardRarityFilterTypeFormatter(), 
						1231 => new global::MessagePack.Formatters.Sekai.FilterAnotherCutInFormatter(), 
						1230 => new global::MessagePack.Formatters.Sekai.FilterEpisodeFormatter(), 
						1229 => new global::MessagePack.Formatters.Sekai.FilterAttributeFormatter(), 
						1228 => new global::MessagePack.Formatters.Sekai.FilterUnitFormatter(), 
						1227 => new global::MessagePack.Formatters.Sekai.UnitTypeFormatter(), 
						1218 => new global::MessagePack.Formatters.Sekai.CollaborationModeStateFormatter(), 
						1217 => new global::MessagePack.Formatters.Sekai.MusicDifficultyFormatter(), 
						1214 => new global::MessagePack.Formatters.Sekai.MusicTagFormatter(), 
						1213 => new global::MessagePack.Formatters.Sekai.FilteredTypeFormatter(), 
						1199 => new global::MessagePack.Formatters.Sekai.MusicSelectMusicFilterTypeFormatter(), 
						1198 => new global::MessagePack.Formatters.Sekai.MusicSelectMVFilterTypeFormatter(), 
						1197 => new global::MessagePack.Formatters.Sekai.MusicSelectSortTypeFormatter(), 
						1196 => new global::MessagePack.Formatters.Sekai.MusicSelectClearFilterTypeFormatter(), 
						1195 => new global::MessagePack.Formatters.Sekai.SortOrderByFormatter(), 
						1193 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserStoryMusicPlay>(), 
						1188 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserReportVirtualLiveChat>(), 
						1187 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserGrantedChallengeLiveHighScoreReward>(), 
						1181 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MasterAreaSpiritWorldTreeReactionLottery>(), 
						1174 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterLimitedTitleScreen>(), 
						1172 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserProfileHonor>(), 
						1170 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterCostume3DShopItem>(), 
						1169 => new global::MessagePack.Formatters.DictionaryFormatter<string, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterResourceBox>>(), 
						1168 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterResourceBox>(), 
						1167 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserConvertedVirtualLiveTotalCheerPointSurplusReward>(), 
						1165 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserObtainedMaterialAutoExchangeMusicVocal>(), 
						1143 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserObtainResourceResult>(), 
						1142 => new global::MessagePack.Formatters.DictionaryFormatter<string, object>(), 
						1141 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MusicDifficulty>(), 
						1130 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserReportChat>(), 
						1128 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.LoadingTime>(), 
						1127 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MusicPlay>(), 
						1126 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserPenlightColorUsage>(), 
						1125 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserAvatarMotionUsage>(), 
						1124 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserStampUsage>(), 
						1115 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserOfflineEvent>(), 
						1114 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::UnityEngine.Vector3>(), 
						1103 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserWorldBloomSupportDeckUpdate>(), 
						1102 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserDeckUpdate>(), 
						1100 => new global::MessagePack.Formatters.DictionaryFormatter<string, global::Sekai.ImageCache.ImageCacheMeta>(), 
						1099 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.AnotherUserMusicDifficultyClearCount>(), 
						1098 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.AnotherUserChallengeLiveSoloStage>(), 
						1097 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.AnotherUserCharacter>(), 
						1096 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.AnotherUserCard>(), 
						1062 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterPenlightUnit>(), 
						999 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterCollaborationMode>(), 
						998 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterVirtualLiveTransitionItem>(), 
						997 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterVirtualLiveGroup>(), 
						996 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterEventTotalPowerLimit>(), 
						995 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterLiveClearVoice>(), 
						994 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterCharacterArchiveVoiceTag>(), 
						993 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterCharacterArchiveVoice>(), 
						992 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterPaidVirtualLive>(), 
						986 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterRankMatchSeasonTierMusicPlayLevels>(), 
						985 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterVirtualLivePamphlet>(), 
						984 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterRankMatchTierBonusPoint>(), 
						983 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterRankMatchSeason>(), 
						982 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterRankMatchClass>(), 
						981 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterRankMatchGrade>(), 
						980 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterRankMatchTier>(), 
						979 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterRankMatchBonusPointCondition>(), 
						978 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterRankMatchPlacement>(), 
						977 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterRankMatchPenalty>(), 
						975 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.MasterVirtualBoothShop>>(), 
						974 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterVirtualBoothShop>(), 
						973 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.MasterSpecialSeasonArea>>(), 
						972 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterSpecialSeasonArea>(), 
						971 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterBondsHonor>(), 
						961 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterHonorWord>(), 
						960 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterHonorBackground>(), 
						959 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterBondsHonorWord>(), 
						958 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterStreamingLiveTicket>(), 
						947 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.MasterStreamingLiveBGM>>(), 
						946 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterStreamingLiveBGM>(), 
						945 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterGameCharacterUnit3DMotion>(), 
						944 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterAppeal>(), 
						939 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterEventBreakTime>(), 
						938 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.MasterEventCard>>(), 
						937 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterEventCard>(), 
						936 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterEventExchangeSummary>(), 
						935 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.EventStoryEpisode>(), 
						934 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterEventStory>(), 
						933 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterEventItem>(), 
						932 => new global::MessagePack.Formatters.DictionaryFormatter<global::Sekai.CardRarityType, global::System.Collections.Generic.List<global::Sekai.MasterEventRarityBonusRate>>(), 
						931 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterEventRarityBonusRate>(), 
						930 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterEventRarityBonusRate>(), 
						929 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterEventShuffleUnitBonus>>(), 
						928 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MasterEventShuffleUnitBonus>(), 
						927 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterEventShuffleUnitBonus>(), 
						926 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.MasterEventDeckBonus>>(), 
						925 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterEventDeckBonus>(), 
						924 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterEventDeckBonus>(), 
						916 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.MasterEventMusic>>(), 
						915 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterEventMusic>(), 
						914 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterEvent>(), 
						913 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterEpisodeMusicVideoCostume>(), 
						912 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterEpisodeBackgroundMusic>(), 
						911 => new global::MessagePack.Formatters.DictionaryFormatter<global::Sekai.StoryType, global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterEpisodeCharacter>>>(), 
						910 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.MasterEpisodeCharacter>>(), 
						909 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterEpisodeCharacter>(), 
						907 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterFacility>(), 
						897 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterBiilingProduct>(), 
						893 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterCharacter3D>(), 
						892 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterGameCharacterUnit>(), 
						891 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, global::Sekai.MasterGameCharacterUnit>>(), 
						890 => new global::MessagePack.Formatters.DictionaryFormatter<global::Sekai.UnitType, global::Sekai.MasterGameCharacterUnit>(), 
						889 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterVirtualItem>(), 
						887 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterVirtualShop>(), 
						886 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterAvatarCoordinate>(), 
						885 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterAvatarSkinColor>(), 
						884 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterAvatarMotion>(), 
						883 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterAvatarCostume>(), 
						882 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterAvatarAccessory>(), 
						881 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterWording>(), 
						879 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterVirtualLiveCheerMessageDisplayLimit>(), 
						878 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterVirtualLiveCheerMessage>(), 
						877 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterChallengeLivePlayDayRewardPeriod>(), 
						876 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterChallengeLiveCharacter>(), 
						875 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveHighScoreReward>>(), 
						874 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterChallengeLiveHighScoreReward>(), 
						873 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStageEx>>(), 
						872 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterChallengeLiveStageEx>(), 
						871 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStage>>(), 
						870 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterChallengeLiveStage>(), 
						869 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveDeck>>(), 
						868 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterChallengeLiveDeck>(), 
						867 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterChallengeLive>(), 
						866 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterHonorGroup>(), 
						865 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterHonor>(), 
						864 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterCharacterProfile>(), 
						863 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterPlayerRankReward>(), 
						860 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterAreaPlaylist>(), 
						859 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterPenlightColor>(), 
						858 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterPenlight>(), 
						848 => new global::MessagePack.Formatters.DictionaryFormatter<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterBondRankUpLive2d>>(), 
						847 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterBondRankUpLive2d>(), 
						846 => new global::MessagePack.Formatters.DictionaryFormatter<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterBondLive2d>>(), 
						845 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterBondLive2d>(), 
						844 => new global::MessagePack.Formatters.DictionaryFormatter<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::System.Collections.Generic.List<global::Sekai.MasterSystemLive2D>>(), 
						843 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterSystemLive2D>(), 
						842 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterMusicDanceMembers>(), 
						841 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterMusicAchievement>(), 
						840 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterMusicVocal>(), 
						838 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.MasterCharacterRank>>(), 
						837 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterCharacterRank>(), 
						836 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterCharacterRank>(), 
						835 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterStamp>(), 
						833 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterJewelBehavior>(), 
						832 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterMaterialExchange>(), 
						831 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterCardSkillCost>(), 
						830 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.MasterMasterLessonReward>>(), 
						829 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterMasterLessonReward>(), 
						828 => new global::MessagePack.Formatters.DictionaryFormatter<global::Sekai.CardRarityType, global::System.Collections.Generic.List<global::Sekai.MasterMasterLesson>>(), 
						827 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterMasterLesson>(), 
						825 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterLiveStage>(), 
						824 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterRuleSlide>(), 
						823 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterTopic>(), 
						821 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterCostume2d[]>(), 
						820 => new global::MessagePack.Formatters.DictionaryFormatter<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UnitType>, global::Sekai.MasterCostume3DModel>(), 
						819 => new global::MessagePack.Formatters.KeyValuePairFormatter<int, global::Sekai.UnitType>(), 
						818 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterCostume3DModel>(), 
						817 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterCostume3DModel[]>(), 
						816 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterCostume3D>(), 
						815 => new global::MessagePack.Formatters.DictionaryFormatter<string, global::Sekai.MasterConfig>(), 
						814 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterSpecialStory>(), 
						813 => new global::MessagePack.Formatters.DictionaryFormatter<string, global::Sekai.MasterUnitStory>(), 
						812 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterUnitStoryEpisodeGroup>(), 
						811 => new global::MessagePack.Formatters.DictionaryFormatter<string, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLevel>>(), 
						810 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterLevel>(), 
						809 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterSkillPracticeTicket>(), 
						808 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterPracticeTicket>(), 
						804 => new global::MessagePack.Formatters.DictionaryFormatter<string, global::Sekai.MasterIngameCutins>(), 
						803 => new global::MessagePack.Formatters.ListFormatter<global::System.Collections.Generic.KeyValuePair<int, float>>(), 
						802 => new global::MessagePack.Formatters.KeyValuePairFormatter<int, float>(), 
						799 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterIngamePlayLevels>(), 
						798 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterMaterial>(), 
						797 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterAreaItemLevel[]>(), 
						796 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterAreaItem>(), 
						794 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterShop>(), 
						793 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterPlayLevelScore>>(), 
						792 => new global::MessagePack.Formatters.DictionaryFormatter<string, global::Sekai.MasterPlayLevelScore>(), 
						791 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterReleaseCondition>(), 
						790 => new global::MessagePack.Formatters.DictionaryFormatter<global::Sekai.MusicTag, global::Sekai.MasterMusicTag[]>(), 
						789 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterMusicDifficulty>(), 
						788 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterMusicCollaboration>(), 
						787 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterMusicAll>(), 
						786 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterCardSupplyGroup>(), 
						785 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.ApiData.MasterCardSupply>(), 
						784 => new global::MessagePack.Formatters.DictionaryFormatter<global::Sekai.CardRarityType, global::Sekai.MasterCardRarity>(), 
						783 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterCardEpisode>(), 
						782 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterSkill>(), 
						781 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterBondsReward>(), 
						780 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBond>>(), 
						779 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterBond>(), 
						778 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterCard>(), 
						777 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterCharacter2D>(), 
						776 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterArea>(), 
						775 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterActionSet>(), 
						774 => new global::MessagePack.Formatters.DictionaryFormatter<string, global::Sekai.MasterUnitProfile>(), 
						773 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterOutsideCharacter>(), 
						772 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterGameCharacter>(), 
						678 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterPenlightUnit>(), 
						640 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MasterCollaborationMode>(), 
						639 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MasterVirtualLiveTransitionItem>(), 
						638 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MasterVirtualLiveGroup>(), 
						637 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterEventTotalPowerLimit>(), 
						635 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterEventCardBonusLimit>(), 
						634 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterEventSkillScoreUpLimit>(), 
						633 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterEventHonorBonus>(), 
						632 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterOneTimeBehavior>(), 
						631 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterWorldBloomCostume2d>(), 
						630 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterPlayerFramePart>(), 
						629 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterPlayerFrameGroup>(), 
						628 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterPlayerFrame>(), 
						620 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterWorldBloomSupportDeckUnitEventLimitedBonus>(), 
						618 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterSubGameCharacterPenlightColor>(), 
						614 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterSerialCodeItem>(), 
						613 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterSerialCodeCampaign>(), 
						612 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MasterSerialCodeCampaignReward>(), 
						610 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterAreaDecoration>(), 
						609 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterAreaSpiritWorldTree>(), 
						608 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterAreaSpiritWorldTreeReactionLottery>(), 
						607 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMaterialAutoExchangeMusicVocals>(), 
						605 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterLiveClearVoice>(), 
						604 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterCharacterArchiveVoiceTag>(), 
						603 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterCharacterArchiveVoice>(), 
						602 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMusicSoundTrackCategory>(), 
						601 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMusicSoundTrack>(), 
						600 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterSubGameCharacter>(), 
						599 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCardExtra>(), 
						597 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterWorldBloomSupportDeckBonus>(), 
						596 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterWorldBloomSupportDeckSkillLevelBonus>(), 
						595 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterWorldBloomSupportDeckMasterRankBonus>(), 
						594 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterWorldBloomSupportDeckCharacterBonus>(), 
						593 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterAnother3dmvCutIn>(), 
						592 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterVirtualLiveCheerMessageRelation>(), 
						591 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterVirtualItemRelation>(), 
						590 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterWorldBloom>(), 
						589 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterLimitedTimeMusic>(), 
						587 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterStreamingLiveCategory>(), 
						585 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterStreamingLiveArchive>(), 
						584 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterStreamingLiveSetlist>(), 
						583 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterPaidVirtualLive>(), 
						578 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterLimitedTitleScreen>(), 
						577 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMusicOriginal>(), 
						576 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterMusicCategory>(), 
						575 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMusicAssetVariant>(), 
						574 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterVirtualLivePamphlet>(), 
						573 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterRankMatchTierBonusPoint>(), 
						572 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterRankMatchSeason>(), 
						571 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterRankMatchClass>(), 
						570 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterRankMatchGrade>(), 
						569 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterRankMatchTier>(), 
						568 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterRankMatchBonusPointCondition>(), 
						567 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterRankMatchPlacement>(), 
						566 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterRankMatchPenalty>(), 
						564 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterClientConfig>(), 
						563 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterVirtualBoothShop>(), 
						562 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterBondRankUpLive2d>(), 
						561 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterBondLive2d>(), 
						560 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterBondsReward>(), 
						559 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterBond>(), 
						558 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterSpecialSeasonArea>(), 
						557 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterSpecialSeason>(), 
						556 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterBondsHonor>(), 
						555 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterBondsHonorLevel>(), 
						546 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterHonorWord>(), 
						545 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterHonorBackground>(), 
						544 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterBondsHonorWord>(), 
						543 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterStreamingLiveTicket>(), 
						530 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterStreamingLiveBGM>(), 
						529 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterGameCharacterUnit3DMotion>(), 
						528 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterAppeal>(), 
						524 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterEventBreakTime>(), 
						523 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterEventMusic>(), 
						522 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterEventCard>(), 
						521 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterEventStoryUnit>(), 
						520 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterPreliminaryTournament>(), 
						517 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterEventExchangeSummary>(), 
						516 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterEventStory>(), 
						515 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.EventStoryEpisode>(), 
						513 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterEventItem>(), 
						512 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterEventRarityBonusRate>(), 
						511 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterEventShuffleUnitBonus>(), 
						510 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterEventDeckBonus>(), 
						503 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterEvent>(), 
						502 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterEpisodeMusicVideoCostume>(), 
						501 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterEpisodeBackgroundMusic>(), 
						500 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterEpisodeCharacter>(), 
						498 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterFacility>(), 
						488 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterBiilingProduct>(), 
						484 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCharacter3D>(), 
						483 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterNGWord>(), 
						482 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterVirtualShop>(), 
						480 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterAvatarCoordinate>(), 
						479 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterAvatarSkinColor>(), 
						478 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterAvatarMotion>(), 
						477 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterAvatarCostume>(), 
						476 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterAvatarAccessory>(), 
						475 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterWording>(), 
						474 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterGameCharacterUnit>(), 
						473 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterVirtualLiveCheerMessageDisplayLimit>(), 
						467 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterVirtualLiveCheerMessage>(), 
						466 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterVirtualLive>(), 
						465 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterChallengeLivePlayDayRewardPeriod>(), 
						464 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterChallengeLivePlayDayReward>(), 
						463 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterChallengeLiveCharacter>(), 
						462 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterChallengeLiveHighScoreReward>(), 
						461 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterChallengeLiveStageEx>(), 
						460 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterChallengeLiveStage>(), 
						459 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterChallengeLiveDeck>(), 
						458 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterChallengeLive>(), 
						457 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ChallengeLiveDetail>(), 
						456 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterHonorGroup>(), 
						455 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterHonor>(), 
						454 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCharacterProfile>(), 
						453 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterPlayerRankReward>(), 
						448 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterTip>(), 
						447 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterAreaPlaylist>(), 
						446 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterResourceBox>(), 
						445 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterPenlightColor>(), 
						444 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterPenlight>(), 
						433 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterSystemLive2D>(), 
						431 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCharacterRank>(), 
						430 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.CharacterRankAchieveResource>(), 
						429 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterStamp>(), 
						428 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterGoogleAchievement>(), 
						426 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterJewelBehavior>(), 
						425 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterHomeExchangeButton>(), 
						424 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterMaterialExchangeSummary>(), 
						421 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MasterMaterialExchange>(), 
						420 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCardSkillCost>(), 
						419 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMasterLessonReward>(), 
						418 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMasterLesson>(), 
						417 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterLessonCost>(), 
						415 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterLiveStage>(), 
						414 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterRuleSlide>(), 
						413 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterTopic>(), 
						411 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterCostume2d>(), 
						410 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCardCostume3D>(), 
						409 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterCostume3dModelDefaultHair>(), 
						408 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterCostume3dModelNotAvailablePattern>(), 
						407 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCostume3DModel>(), 
						406 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCostume3D>(), 
						405 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterConfig>(), 
						404 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterSpecialStory>(), 
						403 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterUnitStory>(), 
						402 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterUnitStoryEpisodeGroup>(), 
						401 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterLevel>(), 
						400 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterSkillPracticeTicket>(), 
						399 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterPracticeTicket>(), 
						381 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterIngameCutinCharacters>(), 
						380 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterIngameCutins>(), 
						376 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterIngamePlayLevels>(), 
						375 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMaterial>(), 
						374 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterAreaItemLevel>(), 
						373 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterAreaItem>(), 
						372 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCostume3DShopItem>(), 
						370 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterShop>(), 
						369 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterPlayLevelScore>(), 
						368 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterReleaseCondition>(), 
						367 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMusicVideoCharacter>(), 
						366 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMusicDanceMembers>(), 
						365 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMusicCollaboration>(), 
						364 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMusicTag>(), 
						363 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMusicArtist>(), 
						362 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMusic>(), 
						361 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterCardSupplyGroup>(), 
						360 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterCardSupply>(), 
						359 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCardRarity>(), 
						358 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCardEpisode>(), 
						357 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterSkill>(), 
						356 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterSkillEffect>(), 
						355 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterSkillEffectDetail>(), 
						354 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCard>(), 
						353 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCharacter2D>(), 
						352 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterArea>(), 
						351 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterActionSet>(), 
						350 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterUnitProfile>(), 
						349 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterOutsideCharacter>(), 
						348 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterGameCharacter>(), 
						337 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserEventItem>(), 
						336 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserEvent>(), 
						327 => new global::MessagePack.Formatters.ListFormatter<global::System.Collections.Generic.Dictionary<string, int>>(), 
						326 => new global::MessagePack.Formatters.DictionaryFormatter<string, int>(), 
						318 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserMvDeck>(), 
						317 => new global::MessagePack.Formatters.DictionaryFormatter<global::Sekai.CardSupplyType, bool>(), 
						313 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ResourceBoxDetail>(), 
						309 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MasterMusicVideoCharacter>(), 
						308 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMusicAchievement>(), 
						307 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMusicVocal>(), 
						306 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMusicVocalCharacter>(), 
						305 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMusicDifficulty>(), 
						301 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserBondsUpdateExpResult>(), 
						300 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.DeckCardUpdateExpResult>(), 
						299 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterPaidVirtualLiveShopCost>(), 
						298 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCardExchangeResource>(), 
						297 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterMasterLessonAchieveResource>(), 
						296 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterSpecialTrainingCost>(), 
						295 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterCardParameter>(), 
						292 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterIngameCutinCharacters>(), 
						291 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.SystemAppVersion>(), 
						290 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UnitUpdateExpResult>(), 
						289 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserInvitation>(), 
						282 => new global::MessagePack.Formatters.NullableFormatter<global::Sekai.VLQuality>(), 
						281 => new global::MessagePack.Formatters.NullableFormatter<global::Sekai.VLVisibleAvatar>(), 
						275 => new global::MessagePack.Formatters.DictionaryFormatter<int, bool>(), 
						273 => new global::MessagePack.Formatters.DictionaryFormatter<long, long>(), 
						271 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.MVCacheEntry>(), 
						270 => new global::MessagePack.Formatters.DictionaryFormatter<int, long>(), 
						269 => new global::MessagePack.Formatters.DictionaryFormatter<int, int>(), 
						267 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.CharaTicketItemFilterDialog.SettingData>(), 
						266 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.CardList.FilterCostumeType>(), 
						265 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.SkillFilterType>(), 
						264 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.CardRarityFilterType>(), 
						259 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<global::Sekai.DeckCardOrderEntry>>(), 
						258 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.DeckCardOrderEntry>(), 
						257 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::System.Collections.Generic.List<int>>(), 
						254 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserStampUseHistory>(), 
						252 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterHonorLevel>(), 
						251 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.RuleAgreements>(), 
						250 => new global::MessagePack.Formatters.DictionaryFormatter<string, global::Sekai.AssetBundleClientMetaElement>(), 
						249 => new global::MessagePack.Formatters.DictionaryFormatter<string, global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetBundleElement>>(), 
						248 => new global::MessagePack.Formatters.DictionaryFormatter<string, global::Sekai.AssetBundleElement>(), 
						246 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserStamp>(), 
						245 => new global::MessagePack.Formatters.HashSetFormatter<int>(), 
						242 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterUnitStoryChapter>(), 
						241 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterUnitStoryEpisode>(), 
						238 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserCharacterCostume3D>(), 
						237 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.UserDeck>(), 
						233 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterSpecialStoryEpisode>(), 
						230 => new global::MessagePack.Formatters.ListFormatter<long>(), 
						225 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MusicSettingData>(), 
						224 => new global::MessagePack.Formatters.DictionaryFormatter<int, string>(), 
						220 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterRankMatchSeasonTierMusicPlayLevels>(), 
						219 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterRankMatchSeasonTierReward>(), 
						218 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterRankMatchSeasonTierMusic>(), 
						217 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterRankMatchSeasonPlayableTime>(), 
						216 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserPlayerFrameAttach>(), 
						212 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserStoryEpisodeBookmark>(), 
						211 => new global::MessagePack.Formatters.KeyValuePairFormatter<int, int>(), 
						209 => new global::MessagePack.Formatters.ListFormatter<string>(), 
						207 => new global::MessagePack.Formatters.DictionaryFormatter<int, byte[]>(), 
						206 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MusicSelectMVFilterType>(), 
						204 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterVirtualLiveSchedule>(), 
						203 => new global::MessagePack.Formatters.DictionaryFormatter<int, global::Sekai.MasterVirtualLive>(), 
						202 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterVirtualLiveBackgroundMusic>(), 
						201 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterVirtualLiveAppeal>(), 
						200 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterVirtualItem>(), 
						199 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.MasterVirtualLiveTotalCheerPointReward>(), 
						198 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterVirtualLiveCheerPointReward>(), 
						197 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterVirtualLiveReward>(), 
						196 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterVirtualLiveCharacter>(), 
						194 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterVirtualLiveSchedule>(), 
						193 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.MasterVirtualLiveSetlist>(), 
						188 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserVirtualLiveTransitionItem>(), 
						182 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserPlatforms>(), 
						181 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserWorldBloom>(), 
						180 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserWorldBloomSupportDeck>(), 
						141 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserSerialCodeItem>(), 
						140 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserEventArchiveCompleteReadReward>(), 
						139 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserBookmarkedStory>(), 
						137 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserPaidVirtualLiveStatus>(), 
						136 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserOfflineEvent>(), 
						134 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserMusicMyList>(), 
						132 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserBlockData>(), 
						128 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserRankMatchSeason>(), 
						126 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserHonorWord>(), 
						125 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserHonorBackground>(), 
						124 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserBondsHonorWord>(), 
						123 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserBondsHonor>(), 
						117 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserUnprocessedOrder>(), 
						116 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserVirtualLivePamphlet>(), 
						115 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserUsedStreamingLiveTickets>(), 
						114 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserStreamingLiveTicket>(), 
						100 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserMusicAchievement>(), 
						92 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserPlayerFrame>(), 
						91 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.PlayerFramePartsLayoutItem>(), 
						90 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserArchiveEventEpisodeStatus>(), 
						88 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserEventExchange>(), 
						87 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserEventEpisodeStatus>(), 
						86 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserEventItem>(), 
						85 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserEvent>(), 
						84 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserReleaseCondition>(), 
						81 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserPenlight>(), 
						80 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserAvatarMotionFavorite>(), 
						79 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserAvatarMotion>(), 
						78 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserAvatarCoordinate>(), 
						77 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserAvatarSkinColor>(), 
						76 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserAvatarCostume>(), 
						75 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserAvatarAccessory>(), 
						70 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserVirtualLiveReward>(), 
						69 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserArchiveVirtualLiveStatus>(), 
						67 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserVirtualLiveScheduleStatus>(), 
						66 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserVirtualShop>(), 
						64 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserNews>(), 
						63 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserOneTimeBehavior>(), 
						62 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserCharacterLiveUsageCount>(), 
						61 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserChallengeLiveHighScoreReward>(), 
						60 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserChallengeLiveSoloStage>(), 
						59 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserChallengeLiveSoloResult>(), 
						58 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserChallengeLiveSoloDeck>(), 
						57 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserChallengeLivePlayStatus>(), 
						56 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserProfileHonor>(), 
						54 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserHonor>(), 
						53 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserFixCostume>(), 
						44 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserCharacter>(), 
						43 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserStampFavorite>(), 
						42 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserStampFavoriteTabs>(), 
						41 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserStamp>(), 
						36 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserMaterialExchange>(), 
						35 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserHomeBanner>(), 
						34 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserTopic>(), 
						33 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserCharacterCostume3D>(), 
						31 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserCostume3DStatus>(), 
						29 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserUnit>(), 
						28 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserEpisodeStatus>(), 
						25 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserVirtualLiveTotalCheerPointReward>(), 
						24 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.ApiData.UserVirtualItem>(), 
						23 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserMaterial>(), 
						22 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserSkillPracticeTicket>(), 
						21 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserPracticeTicket>(), 
						20 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserShop>(), 
						18 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserMusicResult>(), 
						17 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserMusicVocal>(), 
						16 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserMusic>(), 
						15 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserDeck>(), 
						14 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserBonds>(), 
						13 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserCard>(), 
						12 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserCardEpisode>(), 
						11 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserArea>(), 
						10 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserAreaItem>(), 
						9 => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserActionSet>(), 
						8 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserGamedata.PaidUnitPrice>(), 
						7 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserResource>(), 
						6 => new global::MessagePack.Formatters.ListFormatter<int>(), 
						5 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.UserStampFavorite>(), 
						4 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.UserStampFavoriteTab>(), 
						3 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MasterMaterialExchangeRelationParent>(), 
						2 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MasterMaterialExchangeRelationChild>(), 
						1 => new global::MessagePack.Formatters.ListFormatter<global::Sekai.ApiData.MasterMaterialExchangeCost>(), 
						2787 => new global::MessagePack.Formatters.Sekai.ClientErrorResponseFormatter(), 
						1585 => new global::MessagePack.Formatters.Sekai.PatchStoryEpisodeBookmarkRequestFormatter(), 
						1583 => new global::MessagePack.Formatters.Sekai.StoryEpisodeBookmarkResponseFormatter(), 
						_ => new global::MessagePack.Formatters.ArrayFormatter<global::Sekai.UserResource>(), 
					};
				}
				return null;
			}
			return null;
		}
	}
}
