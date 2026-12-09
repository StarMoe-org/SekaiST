using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using CP;
using JetBrains.Annotations;
using Sekai.ApiData;

using Sekai.Constants;

using Sekai.Extensions;

using Sekai.Mysekai;



using UnityEngine;

namespace Sekai
{
	public class UserDataManager : global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>
	{
		public static bool LoginBonusStatus;

		private readonly UserInformationModel information = new UserInformationModel();

		public RefreshableType[] refreshableTypes;

		private UserAreaList areaList;

		private UserCardList cardList;

		private UserBondList bondList;

		private UserDeckList deckList;

		private UserMusicList musicList;

		private global::System.Collections.Generic.IReadOnlyDictionary<int, global::System.Collections.Generic.List<global::Sekai.UserMusicVocal>> _userMusicVocals;

		private global::System.Collections.Generic.IReadOnlyDictionary<int, global::System.Collections.Generic.IReadOnlyDictionary<global::Sekai.MusicDifficulty, global::System.Collections.Generic.List<global::Sekai.UserMusicResult>>> _userMusicResults;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UserShop> shopMap;

		private UserPracticeTicketList practiceTicketList;

		private UserSkillPracticeTicketList skillPracticeTicketList;

		

		

		

		

		

		

		private UserMaterial[] materialList;

		private global::Sekai.ApiData.UserVirtualItem[] virtualItemList;

		private global::System.Collections.Generic.Dictionary<string, global::Sekai.UserUnit> unitMap;

		

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEpisodeStatus> unitEspisodeStatusMap;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEpisodeStatus> specialEspisodeStatus;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEpisodeStatus> characterProfileEpisodeStatusMap;

		private UserTopic[] unreadTopics;

		private UserHomeBanner[] homeBanners;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UserMaterialExchange> materialExchangeMap;

		

		

		

		

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UserStamp> stampMap;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UserStampFavoriteTabs> _stampFavoriteTabsMap;

		private global::System.Collections.Generic.List<global::Sekai.UserStampFavorite> stampFavoriteMap;

		private UserCharacterCostume3D[] characterCostume3DList;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UserCostume3DStatus> costume3DStatusMap;

		

		

		public UserCharacter[] characters;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UserCharacter> characterMap;

		

		

		

		

		

		

		

		

		

		private global::System.Collections.Generic.List<global::Sekai.MasterAreaItemLevel> areaItemEffectList;

		private global::System.Collections.Generic.Dictionary<int, string> characterResourceConvertTable;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UserCard> cardMap;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UserBonds> bondMap;

		

		public UserFixCostume[] userFixCostumes;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserHonor> userHonors;

		public global::System.Collections.Generic.List<global::Sekai.UserProfileHonor> userProfileHonors;

		private UserProfile profile;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserChallengeLivePlayStatus> userChallengeLivePlayStatusMap;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserChallengeLiveSoloDeck> userChallengeLiveSoloDeckMap;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserChallengeLiveSoloResult> userChallengeLiveSoloResultMap;

		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.UserChallengeLiveSoloStage>> userChallengeLiveSoloStageMap;

		public UserChallengeLiveSoloStage[] userChallengeLiveSoloStages;

		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.UserChallengeLiveHighScoreReward>> userChallengeLiveSoloHighScoreRewardsMap;

		public UserChallengeLivePlayDay userChallengeLivePlayDay;

		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.UserCharacterLiveUsageCount>> userCharacterLiveUsageCountsMap;

		private UserNews[] news;

		private global::System.Collections.Generic.Dictionary<string, object> temporaryCacheMap;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserVirtualShop> virtualShopMap;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserVirtualLiveScheduleStatus> virtualLiveScheduleStatusMap;

		

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserArchiveVirtualLiveStatus> archiveVirtualLiveStatusMap;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserVirtualLiveReward> virtualLiveRewardMap;

		public UserAvatar avatar;

		public UserAvatarCostume[] avatarCostumes;

		public UserAvatarAccessory[] avatarAccessories;

		public UserAvatarSkinColor[] avatarSkinColors;

		public UserAvatarCoordinate[] avatarCoordinates;

		public UserAvatarMotion[] avatarMotions;

		public UserAvatarMotionFavorite[] avatarMotionFavorites;

		public UserPenlight[] penlights;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserReleaseCondition> userReleaseConditionMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserReleaseCondition>();

		public UserReleaseCondition[] newReleaseConditions;

		public global::System.Collections.Generic.Dictionary<global::Sekai.OneTimeBehaviorType, global::Sekai.UserOneTimeBehavior> userOneTimeBehaviorMap;

		private UserMultiIngameCutins userMultiIngameCutins;

		

		

		private UserPlatformInherit userPlatformInheritIos;

		private UserPlatformInherit userPlatformInheritAndroid;

		private UserInherit userInherit;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEvent> userEventMap;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEventItem> userEventItemMap;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEventExchange> userEventExchangeMap;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEventEpisodeStatus> userEventEpisodeStatusMap;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserArchiveEventEpisodeStatus> UserArchiveEventEpisodeStatuses;

		private UserEventBreakTime userEventBreakTime;

		

		

		

		

		public global::System.Collections.Generic.List<global::Sekai.UserBlockData> UserBlockList;

		

		

		

		

		

		

		

		

		

		

		

		public global::System.Collections.Generic.List<global::Sekai.UserStreamingLiveTicket> StreamingLiveTickets;

		public global::System.Collections.Generic.List<global::Sekai.UserVirtualLivePamphlet> VirtualLivePamphlets;

		public global::System.Collections.Generic.List<global::Sekai.UserUsedStreamingLiveTickets> UsedStreamingLiveTickets;

		

		

		

		

		

		

		

		

		

		private UserAutoLive autoLive;

		private global::System.Collections.Generic.List<global::Sekai.UserMusicAchievement> userMusicAchievements;

		private ViewableAppeal viewableAppeal;

		private UserUnprocessedOrder[] unprocessedOrders;

		

		private global::Sekai.ApiData.UserSerialCodeItem[] _userSerialCodeItems;

		

		public global::Sekai.ApiData.UserWorldBloom[] userWorldBlooms;

		public global::Sekai.ApiData.UserWorldBloomSupportDeck[] userWorldBloomSupportDecks;

		

		private UserActionSet[] userActionSets;

		public UserPaidVirtualLive userPaidVirtualLives;

		

		public UserPaidVirtualLiveStatus[] userPaidVirtualLiveStatuses;

		

		public UserBookmarkedStory[] userBookmarkedStories;

		public UserEventArchiveCompleteReadReward[] userEventArchiveCompleteReadRewards;

		

		

		private global::System.Collections.Generic.List<global::Sekai.UserPlatforms> _userPlatforms;

		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserVirtualLiveTransitionItem> _userVirtualLiveTransitionItems;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.UserVirtualLiveTotalCheerPointReward> _userVirtualLiveTotalCheerPointRewardMap;

		public long lastLoginAt;

		private int currentBoost;

		private int currentVirtualCoin;

		private int currentFreeJewel;

		private int currentPaidJewel;

		private int liveBeforeBoost;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserBondsHonor> userBondsHonors;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserBondsHonorWord> userBondsHonorWords;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.UserHonorBackground> userHonorBackgrounds;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.UserHonorWord> userHonorWords;

		

		

		

		private global::Sekai.ApiData.UserPlayerFrame[] _userPlayerFrames;

		public bool IsForceAllReloadOnlyMysekai = true;

		public string RankLiveJwtSecretKey { get; private set; }

		public global::System.Collections.Generic.List<global::Sekai.UserInvitation> UserInvitations { get; private set; }

		public UserConfig UserConfig { get; private set; }

		

		public UserRankMatchSeason[] userRankMatchSeason { get; set; }

		

		public UserMusicMyList[] UserMusicMyList { get; private set; }

		

		public UserOfflineEvent[] UserOfflineEvents { get; private set; }

		

		public global::Sekai.ApiData.UserLiveCharacterArchiveVoice UserLiveCharacterArchiveVoice { get; private set; }

		

		

		

		

		

		public int CurrentBoost
		{
			get
			{
				return currentBoost;
			}
			set
			{
				currentBoost = value;
				global::CP.SystemUtility.SafeCallback(this.OnUpdateUserInformation, information);
			}
		}

		public int CurrentVirtualCoin
		{
			get
			{
				return currentVirtualCoin;
			}
			set
			{
				currentVirtualCoin = value;
				global::CP.SystemUtility.SafeCallback(this.OnUpdateUserInformation, information);
			}
		}

		public int CurrentTotalJewel
		{
			get
			{
				int num = currentFreeJewel;
				return currentPaidJewel + num;
			}
		}

		public int CurrentPaidJewel => currentPaidJewel;

		public int LiveBeforeBoost
		{
			get
			{
				return liveBeforeBoost;
			}
			set
			{
				int num = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.currentBoost;
				liveBeforeBoost = ((value >= 0) ? ((num >= value) ? value : num) : 0);
			}
		}

		public FreeLiveBootData FreeLiveBootData { get; set; }

		

		

		

		

		

		

		public ChallengeLiveBootData ChallengeLiveBootData { get; set; }

		

		

		

		

		

		public MusicVideoLiveBootData MusicVideoLiveBootData { get; set; }

		

		public EpisodeMusicVideoWatchedData EpisodeMusicVideoWatchedData { get; set; }

		

		public UserInformationModel Information => information;

		

		public UserAreaList AreaList
		{
			get
			{
				return areaList;
			}
			set
			{
				areaList = value;
			}
		}

		public UserCardList CardList
		{
			get
			{
				return cardList;
			}
			set
			{
				cardList = value;
			}
		}

		public UserBondList BondList
		{
			get
			{
				return bondList;
			}
			set
			{
				bondList = value;
			}
		}

		public UserDeckList DeckList
		{
			get
			{
				return deckList;
			}
			set
			{
				deckList = value;
			}
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserShop> ShopMap => shopMap;

		public UserMusicList MusicList
		{
			get
			{
				return musicList;
			}
			set
			{
				musicList = value;
			}
		}

		

		

		

		

		public UserTopic[] UnreadTopics => unreadTopics;

		

		

		public UserHomeBanner[] HomeBanners => homeBanners;

		public UserPracticeTicketList PracticeTicketList
		{
			get
			{
				return practiceTicketList;
			}
			set
			{
				practiceTicketList = value;
			}
		}

		public UserSkillPracticeTicketList SkillPracticeTicketList
		{
			get
			{
				return skillPracticeTicketList;
			}
			set
			{
				skillPracticeTicketList = value;
			}
		}

		public UserMaterial[] MaterialList
		{
			get
			{
				return materialList;
			}
			set
			{
				materialList = value;
			}
		}

		public global::Sekai.ApiData.UserVirtualItem[] VirtualItemList
		{
			get
			{
				return virtualItemList;
			}
			set
			{
				virtualItemList = value;
			}
		}

		public global::System.Collections.Generic.List<global::Sekai.MasterAreaItemLevel> AreaItemEffectList
		{
			get
			{
				return areaItemEffectList;
			}
			set
			{
				areaItemEffectList = value;
			}
		}

		

		public UserNews[] News
		{
			get
			{
				return news;
			}
			set
			{
				news = value;
			}
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserCharacter> CharacterMap => characterMap;

		public UserProfile Profile => profile;

		public UserInherit UserInheritIdPass => userInherit;

		public UserPlatformInherit UserInheritAndroid => userPlatformInheritAndroid;

		public UserPlatformInherit UserInheritIOS => userPlatformInheritIos;

		public bool IsMultiLivePenalty
		{
			get
			{
				
				
				return false;
			}
		}

		

		

		

		public UserUnprocessedOrder[] UnprocessedOrders => unprocessedOrders;

		

		public int[] ObtainedBondsRewardIds { get; set; }

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		public int TodayMysekaiPhenomenaId { get; private set; }

		public int CurrentPhenomenaIndex { get; private set; }

		

		

		

		

		

		

		

		

		

		

		

		

		

		public bool MysekaiOwnerIdWhenEnabled { get; private set; }

		

		public long CurrentJoinSceneTimeStamp { get; private set; }

		public event global::System.Action<global::Sekai.UserInformationModel> OnUpdateUserInformation;

		public event global::System.Action OnUpdateUserCard;

		public event global::System.Action OnUpdateUserMusic;

		public event global::System.Action OnUpdateUserInvitation;

		public event global::System.Action OnUpdateFriend;

		

		public event global::System.Action<global::Sekai.UserEventItem[]> OnUpdateEventItem;

		public event global::System.Action OnUpdateMysekaiMission;

		public override void OnInitialize()
		{
			ResetUpdateHandler();
			CreateCharacterResourceTable();
			
			temporaryCacheMap = new global::System.Collections.Generic.Dictionary<string, object>();
			
			
		}

		public void ResetParameter()
		{
			OnInitialize();
			userChallengeLivePlayDay = null;
		}

		public void AddTemporaryCache(string key, object cache)
		{
			temporaryCacheMap[key] = cache;
		}

		public bool TryGetTemporaryCache<T>(string key, out T cacheObject)
		{
			cacheObject = default;
			if (temporaryCacheMap.TryGetValue(key, out var value))
			{
				if ((T)((value is T) ? value : null) != null)
				{
					T val;
					if (value != null)
					{
						val = (T)((value is T) ? value : null);
						if (val == null)
						{
							throw new global::System.InvalidCastException();
						}
					}
					else
					{
						val = default;
					}
					cacheObject = val;
					if (value != null && (T)((value is T) ? value : null) == null)
					{
						throw new global::System.InvalidCastException();
					}
					return true;
				}
				global::CP.LogUtility.LogError("指定した型情報が不正です．");
				return false;
			}
			return false;
		}

		public bool ContainsTemporaryCache(string key)
		{
			return temporaryCacheMap.ContainsKey(key);
		}

		public void RemoveTemporaryCache(string key)
		{
			if (ContainsTemporaryCache(key))
			{
				temporaryCacheMap.Remove(key);
			}
		}

		public void ClearAllTemporaryCache()
		{
			temporaryCacheMap.Clear();
		}

		public bool TryUseLocalJewel(int cost)
		{
			int num = currentFreeJewel;
			int num2 = currentPaidJewel;
			if (num2 + num >= cost)
			{
				if (num < cost)
				{
					currentFreeJewel = 0;
					currentPaidJewel = num - cost + num2;
				}
				else
				{
					currentFreeJewel = num - cost;
				}
				global::CP.SystemUtility.SafeCallback(this.OnUpdateUserInformation, information);
			}
			return num2 + num >= cost;
		}

		public bool HasPurchasedAnyColorfulPass()
		{
			
		 return default; }

		private void CreateCharacterResourceTable()
		{
			characterResourceConvertTable = new global::System.Collections.Generic.Dictionary<int, string>();
			characterResourceConvertTable.Add(21, "21");
			characterResourceConvertTable.Add(22, "22");
			characterResourceConvertTable.Add(23, "23");
			characterResourceConvertTable.Add(24, "24");
			characterResourceConvertTable.Add(25, "25");
			characterResourceConvertTable.Add(26, "26");
			characterResourceConvertTable.Add(13, "13");
			characterResourceConvertTable.Add(14, "14");
			characterResourceConvertTable.Add(15, "15");
			characterResourceConvertTable.Add(16, "16");
			characterResourceConvertTable.Add(5, "5");
			characterResourceConvertTable.Add(6, "6");
			characterResourceConvertTable.Add(7, "7");
			characterResourceConvertTable.Add(8, "8");
			characterResourceConvertTable.Add(9, "9");
			characterResourceConvertTable.Add(10, "10");
			characterResourceConvertTable.Add(11, "11");
			characterResourceConvertTable.Add(12, "12");
			characterResourceConvertTable.Add(1, "1");
			characterResourceConvertTable.Add(2, "2");
			characterResourceConvertTable.Add(3, "3");
			characterResourceConvertTable.Add(4, "4");
			characterResourceConvertTable.Add(17, "17");
			characterResourceConvertTable.Add(18, "18");
			characterResourceConvertTable.Add(19, "19");
			characterResourceConvertTable.Add(20, "20");
		}

		public string GetCharacterResourceName(int characterId)
		{
			if (characterResourceConvertTable.ContainsKey(characterId))
			{
				return characterResourceConvertTable[characterId];
			}
			return string.Empty;
		}

		public UserMusicAchievement[] GetMusicAchievementsOf(int musicId)
		{
			return userMusicAchievements.FindAll((UserMusicAchievement x) => x.musicId == musicId).ToArray();
		}

		public ViewableAppeal GetAppeal()
		{
			return viewableAppeal;
		}

		public int[] GetAppealIds()
		{
			return viewableAppeal?.appealIds;
		}

		public UserCard GetCard(int cardId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserCard> dictionary = cardMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(cardId))
				{
					return null;
				}
				return cardMap[cardId];
			}
			return null;
		}

		public UserBonds GetBond(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserBonds> dictionary = bondMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(id))
				{
					return null;
				}
				return bondMap[id];
			}
			return null;
		}

		public UserShop GetShop(int shopId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserShop> dictionary = shopMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(shopId))
				{
					return null;
				}
				return shopMap[shopId];
			}
			return null;
		}

		public bool IsPlatformLinked()
		{
			UserPlatformInherit userPlatformInherit = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userPlatformInheritAndroid;
			if (userPlatformInherit != null)
			{
				if (userPlatformInherit.userId != global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.information.userRegistration.userId)
				{
					return false;
				}
				return true;
			}
			return false;
		}

		public UserUnit GetUnit(UnitType unit)
		{
			return GetUnit(unit.ToString());
		}

		public UserUnit GetUnit(string unit)
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.UserUnit> dictionary = unitMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(unit))
				{
					return null;
				}
				return unitMap[unit];
			}
			return null;
		}

		public UserEpisodeStatus GetUnitEpisodeStatus(int episodeId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEpisodeStatus> dictionary = unitEspisodeStatusMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(episodeId))
				{
					return null;
				}
				return unitEspisodeStatusMap[episodeId];
			}
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEpisodeStatus> GetUnitEpisodeStatusMap()
		{
			return unitEspisodeStatusMap;
		}

		public bool CheckUnreadUnitStory()
		{
			string checkStatus = EpisodeStatus.unreleased.ToString();
			return unitEspisodeStatusMap.Values.Where((UserEpisodeStatus x) => x.status == checkStatus).FirstOrDefault() != null;
		}

		public bool CheckUnreadArchiveEventStory()
		{
			string checkStatus = EpisodeStatus.unreleased.ToString();
			return GetArchiveEventEpisodeStatuses().FirstOrDefault((UserArchiveEventEpisodeStatus x) => x.status == checkStatus) != null;
		}

		public UserEpisodeStatus GetSpecialEpisodeStatus(int episodeId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEpisodeStatus> dictionary = specialEspisodeStatus;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(episodeId))
				{
					return null;
				}
				return specialEspisodeStatus[episodeId];
			}
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEpisodeStatus> GetSpecialEpisodeStatusMap()
		{
			return specialEspisodeStatus;
		}

		public UserEpisodeStatus GetCharacterProfileEpisodeStatus(int episodeId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEpisodeStatus> dictionary = characterProfileEpisodeStatusMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(episodeId))
				{
					return null;
				}
				return characterProfileEpisodeStatusMap[episodeId];
			}
			return null;
		}

		public UserCharacterCostume3D GetCharacterCostume3D(int characterId, UnitType targetUnit)
		{
			return characterCostume3DList?.FirstOrDefault((UserCharacterCostume3D x) => x.characterId == characterId && x.UnitType == targetUnit);
		}

		

		public UserCostume3DStatus GetCostume3DStatus(int costume3dId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserCostume3DStatus> dictionary = costume3DStatusMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(costume3dId))
				{
					return null;
				}
				return costume3DStatusMap[costume3dId];
			}
			return null;
		}

		public MasterTopic[] GetUnreadTopics()
		{
			if (unreadTopics != null)
			{
				global::System.Collections.Generic.List<global::Sekai.MasterTopic> list = new global::System.Collections.Generic.List<global::Sekai.MasterTopic>();
				UserTopic[] array = unreadTopics;
				if (array.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						UserTopic userTopic = array[(nint)num];
						list.Add(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterTopic(userTopic.topicId));
						if (num2 + 1 >= array.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
					return list.ToArray();
				}
				return list.ToArray();
			}
			return null;
		}

		public MasterTopic[] GetUnreadRuleSlideTopics()
		{
			return GetUnreadTopics()?.Where((MasterTopic x) => x.topicType.Equals("rule_slide")).ToArray();
		}

		public MasterTopic[] GetUnreadTopics(string topicType)
		{
			return GetUnreadTopics()?.Where((MasterTopic x) => x.topicType.Equals(topicType)).ToArray();
		}

		public MasterTopic[] GetUnreadVirtualLiveRewardTopics()
		{
			return GetUnreadTopics()?.Where((MasterTopic x) => x.topicType.Equals("virtual_live_reward")).ToArray();
		}

		public MasterTopic GetUnreadVirtualLiveTutorialTopic()
		{
			return GetUnreadTopics()?.FirstOrDefault((MasterTopic x) => x.topicType.Equals("virtual_live_tutorial"));
		}

		public void ExecuteTopicAPIOfAllUnreadVirtualLiveTutorial()
		{
			MasterTopic[] array = GetUnreadTopics();
			if (array == null || array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				MasterTopic masterTopic = array[(nint)num];
				if (masterTopic.topicType.Equals("virtual_live_tutorial"))
				{
					UIUtility.ExecuteTopicAPI(masterTopic);
				}
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public UserMaterialExchange GetMaterialExchange(int materialExchageId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserMaterialExchange> dictionary = materialExchangeMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(materialExchageId))
				{
					return null;
				}
				return materialExchangeMap[materialExchageId];
			}
			return null;
		}

		

		

		

		

		public UserStamp GetStamp(int stampId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserStamp> dictionary = stampMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(stampId))
				{
					return null;
				}
				return stampMap[stampId];
			}
			return null;
		}

		public UserStamp[] GetStamps()
		{
			return stampMap?.Values.ToArray();
		}

		public UserStampFavoriteTabs[] GetFavoriteStampTabs()
		{
			return _stampFavoriteTabsMap?.Values.ToArray();
		}

		public global::System.Collections.Generic.List<global::Sekai.UserStampFavorite> GetFavoriteStamps()
		{
			return stampFavoriteMap;
		}

		public UserCharacter GetCharacter(int charaId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserCharacter> dictionary = characterMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(charaId))
				{
					return null;
				}
				return characterMap[charaId];
			}
			return null;
		}

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		public UnitType GetCostumeFixUnit(int masterGameCharacterId)
		{
			UserFixCostume[] array = userFixCostumes;
			if (array != null)
			{
				int num = array.Length;
				if (num < 1)
				{
					return UnitType.none;
				}
				long num2 = 0L;
				int num3 = 0;
				UserFixCostume userFixCostume;
				while (true)
				{
					userFixCostume = array[(nint)num2];
					if (userFixCostume.characterId == masterGameCharacterId)
					{
						break;
					}
					if (num3 + 1 < num)
					{
						num2++;
						num3++;
						continue;
					}
					return UnitType.none;
				}
				return global::CP.TextUtility.StringToEnum(userFixCostume.unit, UnitType.none);
			}
			return UnitType.none;
		}

		public bool IsFixCostume(int masterGameCharacterId, string unit)
		{
			UserFixCostume[] array = userFixCostumes;
			if (array != null)
			{
				int num = 0;
				long num2 = 0L;
				int num3;
				while (true)
				{
					num3 = array.Length;
					if (num >= num3)
					{
						return num < num3;
					}
					UserFixCostume userFixCostume = array[(nint)num2];
					if (userFixCostume.characterId == masterGameCharacterId)
					{
						if (userFixCostume.unit == unit)
						{
							break;
						}
						array = userFixCostumes;
					}
					num++;
					num2++;
				}
				return num < num3;
			}
			return false;
		}

		public UserHonor GetHonor(int honorId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserHonor> dictionary = userHonors;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(honorId))
				{
					return null;
				}
				return userHonors[honorId];
			}
			return null;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserHonor> GetHonors()
		{
			return userHonors;
		}

		public bool HasHonorBackground(int honorBackgroundId)
		{
			return userHonorBackgrounds?.ContainsKey(honorBackgroundId) ?? false;
		}

		public bool HasHonorWord(int honorWordId)
		{
			return userHonorWords?.ContainsKey(honorWordId) ?? false;
		}

		public UserChallengeLivePlayStatus GetChallengeLivePlayStatus(int characterId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserChallengeLivePlayStatus> dictionary = userChallengeLivePlayStatusMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(characterId))
				{
					return new UserChallengeLivePlayStatus(characterId);
				}
				return userChallengeLivePlayStatusMap[characterId];
			}
			return new UserChallengeLivePlayStatus(characterId);
		}

		

		public UserChallengeLivePlayDay GetChallengeLivePlayDay()
		{
			return userChallengeLivePlayDay;
		}

		public UserChallengeLiveSoloDeck GetChallengeLiveSoloDeck(int characterId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserChallengeLiveSoloDeck> dictionary = userChallengeLiveSoloDeckMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(characterId))
				{
					return new UserChallengeLiveSoloDeck(characterId);
				}
				return userChallengeLiveSoloDeckMap[characterId];
			}
			return new UserChallengeLiveSoloDeck(characterId);
		}

		public UserChallengeLiveSoloResult GetChallengeLiveSoloResult(int characterId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserChallengeLiveSoloResult> dictionary = userChallengeLiveSoloResultMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(characterId))
				{
					return new UserChallengeLiveSoloResult(characterId);
				}
				return userChallengeLiveSoloResultMap[characterId];
			}
			return new UserChallengeLiveSoloResult(characterId);
		}

		public UserChallengeLiveSoloResult[] GetChallengeLiveSoloResults()
		{
			return userChallengeLiveSoloResultMap?.Values.ToArray();
		}

		public global::System.Collections.Generic.List<global::Sekai.UserChallengeLiveSoloStage> GetChallengeLiveSoloStages(int characterId)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.UserChallengeLiveSoloStage>> dictionary = userChallengeLiveSoloStageMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(characterId))
				{
					return null;
				}
				return userChallengeLiveSoloStageMap[characterId];
			}
			return null;
		}

		public UserChallengeLiveSoloStage GetCurrentChallengeLiveSoloStages(int characterId)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.UserChallengeLiveSoloStage>> dictionary = userChallengeLiveSoloStageMap;
			UserChallengeLiveSoloStage result;
			if (dictionary == null || !dictionary.ContainsKey(characterId))
			{
				result = new UserChallengeLiveSoloStage(characterId);
			}
			else
			{
				try
				{
					global::System.Collections.Generic.List<global::Sekai.UserChallengeLiveSoloStage>.Enumerator enumerator = (from x in GetChallengeLiveSoloStages(characterId)
						where x.ChallengeLiveStageStatus == ChallengeLiveStageStatus.in_progress
						select x).ToList().GetEnumerator();
					result = null;
					try
					{
						while (enumerator.MoveNext())
						{
							UserChallengeLiveSoloStage current = enumerator.Current;
							if (current.ChallengeLiveStageType == ChallengeLiveStageType.normal)
							{
								result = current;
								break;
							}
							result = current;
						}
					}
					finally
					{
						enumerator.Dispose();
					}
				}
				catch (global::System.Exception exception)
				{
					global::CP.LogUtility.LogException(exception);
					result = new UserChallengeLiveSoloStage(characterId);
					return result;
				}
				return result;
			}
			return result;
		}

		public UserChallengeLiveSoloStage GetChallengeLiveSoloStage(int characterId, int stage)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.UserChallengeLiveSoloStage>> dictionary = userChallengeLiveSoloStageMap;
			if (dictionary != null && dictionary.ContainsKey(characterId))
			{
				try
				{
					return userChallengeLiveSoloStageMap[characterId].Where((UserChallengeLiveSoloStage x) => x.rank == stage).FirstOrDefault();
				}
				catch (global::System.Exception exception)
				{
					global::CP.LogUtility.LogException(exception);
				}
			}
			return new UserChallengeLiveSoloStage(characterId);
		}

		public global::System.Collections.Generic.List<global::Sekai.UserChallengeLiveHighScoreReward> GetChallengeLiveSoloHighScoreRewards(int characterId)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.UserChallengeLiveHighScoreReward>> dictionary = userChallengeLiveSoloHighScoreRewardsMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(characterId))
				{
					return null;
				}
				return userChallengeLiveSoloHighScoreRewardsMap[characterId];
			}
			return null;
		}

		public UserChallengeLiveHighScoreReward GetCurrentChallengeLiveSoloHighScoreReward(int characterId)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.UserChallengeLiveHighScoreReward>> dictionary = userChallengeLiveSoloHighScoreRewardsMap;
			if (dictionary != null && dictionary.ContainsKey(characterId))
			{
				try
				{
					return userChallengeLiveSoloHighScoreRewardsMap[characterId].Where((UserChallengeLiveHighScoreReward x) => x.ChallengeLiveHighStageStatus == ChallengeLiveStageStatus.in_progress).FirstOrDefault();
				}
				catch (global::System.Exception exception)
				{
					global::CP.LogUtility.LogException(exception);
				}
			}
			return new UserChallengeLiveHighScoreReward(characterId);
		}

		public bool CheckChallengeLivExStage(int characterId, int stage)
		{
			global::System.Collections.Generic.List<global::Sekai.UserChallengeLiveSoloStage> challengeLiveSoloStages = GetChallengeLiveSoloStages(characterId);
			int num = ((challengeLiveSoloStages == null) ? 1 : (challengeLiveSoloStages.Where((UserChallengeLiveSoloStage x) => x.ChallengeLiveStageStatus == ChallengeLiveStageStatus.complete && x.ChallengeLiveStageType == ChallengeLiveStageType.normal).ToList()?.Max((UserChallengeLiveSoloStage x) => x.rank) ?? 1));
			int num2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterChallengeLiveStages(characterId).Max((MasterChallengeLiveStage x) => x.rank);
			return stage == 101 && num >= num2;
		}

		

		

		public UserVirtualShop GetVirtualLiveShop(int virtualShopId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserVirtualShop> dictionary = virtualShopMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(virtualShopId))
				{
					return null;
				}
				return virtualShopMap[virtualShopId];
			}
			return null;
		}

		public UserVirtualLiveScheduleStatus GetVirtualLiveScheduleStatus(int virtualLiveScheduleId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserVirtualLiveScheduleStatus> dictionary = virtualLiveScheduleStatusMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(virtualLiveScheduleId))
				{
					return null;
				}
				return virtualLiveScheduleStatusMap[virtualLiveScheduleId];
			}
			return null;
		}

		

		public UserArchiveVirtualLiveStatus GetArchiveVirtualLiveStatus(int virtualLiveId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserArchiveVirtualLiveStatus> dictionary = archiveVirtualLiveStatusMap;
			if (dictionary == null)
			{
				return null;
			}
			UserArchiveVirtualLiveStatus value;
			return (!dictionary.TryGetValue(virtualLiveId, out value)) ? null : value;
		}

		public UserVirtualLiveReward GetVirtualLiveReward(int virtualLiveId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserVirtualLiveReward> dictionary = virtualLiveRewardMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(virtualLiveId))
				{
					return null;
				}
				return virtualLiveRewardMap[virtualLiveId];
			}
			return null;
		}

		public UserReleaseCondition GetReleaseCondition(int releaseConditionId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserReleaseCondition> dictionary = userReleaseConditionMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(releaseConditionId))
				{
					return null;
				}
				return userReleaseConditionMap[releaseConditionId];
			}
			return null;
		}

		public UserOneTimeBehavior GetUserOneTimeBehavior(OneTimeBehaviorType oneTimeBehaviorType)
		{
			global::System.Collections.Generic.Dictionary<global::Sekai.OneTimeBehaviorType, global::Sekai.UserOneTimeBehavior> dictionary = userOneTimeBehaviorMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(oneTimeBehaviorType))
				{
					return null;
				}
				return userOneTimeBehaviorMap[oneTimeBehaviorType];
			}
			return null;
		}

		public bool IsUserOneTimeBehavior(OneTimeBehaviorType oneTimeBehaviorType)
		{
			return userOneTimeBehaviorMap?.ContainsKey(oneTimeBehaviorType) ?? false;
		}

		public UserCharacterLiveUsageCount GetUserCharacterLiveUsageCount(int characterId, CharacterLiveUsageType characterLiveUsageType)
		{
			CharacterLiveUsageType characterLiveUsageType2 = characterLiveUsageType;
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.UserCharacterLiveUsageCount>> dictionary = userCharacterLiveUsageCountsMap;
			UserCharacterLiveUsageCount userCharacterLiveUsageCount;
			if (dictionary != null)
			{
				if (dictionary.ContainsKey(characterId))
				{
					userCharacterLiveUsageCount = userCharacterLiveUsageCountsMap[characterId].FirstOrDefault((UserCharacterLiveUsageCount x) => x.CharacterLiveUsageType == characterLiveUsageType2);
					if (userCharacterLiveUsageCount == null)
					{
						userCharacterLiveUsageCount = new UserCharacterLiveUsageCount(characterId, characterLiveUsageType2);
					}
				}
				else
				{
					userCharacterLiveUsageCount = new UserCharacterLiveUsageCount(characterId, characterLiveUsageType2);
				}
			}
			else
			{
				userCharacterLiveUsageCount = new UserCharacterLiveUsageCount(characterId, characterLiveUsageType);
			}
			return userCharacterLiveUsageCount;
		}

		public UserMultiIngameCutins GetUserMultiIngameCutins()
		{
			return userMultiIngameCutins;
		}

		

		public int GetBoostAutoRecoverMax()
		{
			int num = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("boost_recovery_max_count");
			
			
			return num;
		}

		public int GetAutoLiveDailyLimitCount()
		{
			int num = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("auto_live_daily_play_count_limit");
			
			
			return num;
		}

		

		

		public bool IsUnprocessedOrder(string productId)
		{
			UserUnprocessedOrder[] array = unprocessedOrders;
			if (array != null)
			{
				if (array.Length == 0)
				{
					return false;
				}
				return array.Any((UserUnprocessedOrder x) => x.productId == productId);
			}
			return false;
		}

		public UserUsedStreamingLiveTickets GetUserUsedStreamingLiveTickets(int virtualLiveId)
		{
			if (UsedStreamingLiveTickets.IsNullOrEmpty())
			{
				return null;
			}
			global::System.Collections.Generic.List<global::Sekai.UserUsedStreamingLiveTickets>.Enumerator enumerator = UsedStreamingLiveTickets.GetEnumerator();
			while (true)
			{
				try
				{
					if (enumerator.MoveNext())
					{
						if (enumerator.Current == null)
						{
							throw new global::System.NullReferenceException();
						}
						goto IL_00bf;
					}
				}
				catch (global::System.Exception ex)
				{
					enumerator.Dispose();
					if (ex == null)
					{
						break;
					}
					throw;
				}
				enumerator.Dispose();
				break;
				IL_00bf:
				if (enumerator.Current.virtualLiveId != virtualLiveId)
				{
					continue;
				}
				((global::System.Collections.Generic.List<global::Sekai.UserUsedStreamingLiveTickets>.Enumerator)enumerator).Dispose();
				return enumerator.Current;
			}
			return null;
		}

		public UserStreamingLiveTicket GetUserStreamingLiveTicket(int streamingLiveTicketId)
		{
			global::System.Collections.Generic.List<global::Sekai.UserStreamingLiveTicket> streamingLiveTickets = StreamingLiveTickets;
			if (streamingLiveTickets != null && !streamingLiveTickets.IsNullOrEmpty())
			{
				global::System.Collections.Generic.List<global::Sekai.UserStreamingLiveTicket>.Enumerator enumerator = StreamingLiveTickets.GetEnumerator();
				while (true)
				{
					try
					{
						if (enumerator.MoveNext())
						{
							if (enumerator.Current == null)
							{
								throw new global::System.NullReferenceException();
							}
							goto IL_00d2;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							break;
						}
						throw;
					}
					enumerator.Dispose();
					break;
					IL_00d2:
					if (enumerator.Current.streamingLiveTicketeId != streamingLiveTicketId)
					{
						continue;
					}
					((global::System.Collections.Generic.List<global::Sekai.UserStreamingLiveTicket>.Enumerator)enumerator).Dispose();
					return enumerator.Current;
				}
			}
			return null;
		}

		public UserVirtualLivePamphlet GetUserVirtualLivePamphlet(int virtualLivePamphletId)
		{
			global::System.Collections.Generic.List<global::Sekai.UserVirtualLivePamphlet> virtualLivePamphlets = VirtualLivePamphlets;
			if (virtualLivePamphlets != null && !virtualLivePamphlets.IsNullOrEmpty())
			{
				global::System.Collections.Generic.List<global::Sekai.UserVirtualLivePamphlet>.Enumerator enumerator = VirtualLivePamphlets.GetEnumerator();
				while (true)
				{
					try
					{
						if (enumerator.MoveNext())
						{
							if (enumerator.Current == null)
							{
								throw new global::System.NullReferenceException();
							}
							goto IL_00d2;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							break;
						}
						throw;
					}
					enumerator.Dispose();
					break;
					IL_00d2:
					if (enumerator.Current.virtualLivePamphletId != virtualLivePamphletId)
					{
						continue;
					}
					((global::System.Collections.Generic.List<global::Sekai.UserVirtualLivePamphlet>.Enumerator)enumerator).Dispose();
					return enumerator.Current;
				}
			}
			return null;
		}

		public UserEvent GetUserEvent(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEvent> dictionary = userEventMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(id))
				{
					return null;
				}
				return userEventMap[id];
			}
			return null;
		}

		public UserEventItem GetUserEventItem(int eventItemId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEventItem> dictionary = userEventItemMap;
			if (dictionary == null)
			{
				return null;
			}
			bool flag = dictionary.TryGetValue(eventItemId, out var value);
			return value;
		}

		public UserEventExchange GetUserEventExchange(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEventExchange> dictionary = userEventExchangeMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(id))
				{
					return null;
				}
				return userEventExchangeMap[id];
			}
			return null;
		}

		public UserEventEpisodeStatus GetUserEventEpisodeStatus(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEventEpisodeStatus> dictionary = userEventEpisodeStatusMap;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(id))
				{
					return null;
				}
				return userEventEpisodeStatusMap[id];
			}
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public UserEventBreakTime GetUserEventBreakTime()
		{
			return userEventBreakTime;
		}

		public void ResetUpdateHandler()
		{
			this.OnUpdateUserInformation = null;
			
			this.OnUpdateEventItem = null;
			this.OnUpdateMysekaiMission = null;
		}

		public void UpdateRefreshableTypes(string[] updateData)
		{
			if (updateData != null)
			{
				refreshableTypes = updateData.Select((string refreshableType) => global::CP.TextUtility.StringToEnum(refreshableType, RefreshableType.convert_gacha_ceil_item)).ToArray();
			}
		}

		

		/// <summary>Game method (d92359e6) without its Boost part: the Boost type went with the live-energy crop.</summary>
		public void UpdateUserInformation(UserRegistration userRegistration, UserGamedata userGamedata, ChargedCurrency chargedCurrency)
		{
			if (userRegistration != null)
			{
				information.SetUserRegistration(userRegistration);
			}
			bool changed = userRegistration != null;
			if (userGamedata != null)
			{
				information.SetUserGamedata(userGamedata);
				currentVirtualCoin = userGamedata.virtualCoin;
				lastLoginAt = userGamedata.lastLoginAt;
				changed = true;
			}
			if (chargedCurrency != null)
			{
				information.SetChargedCurrency(chargedCurrency);
				int paid = chargedCurrency.paid;
				currentFreeJewel = chargedCurrency.free;
				currentPaidJewel = paid;
				changed = true;
			}
			if (changed)
			{
				global::CP.SystemUtility.SafeCallback(this.OnUpdateUserInformation, information);
			}
		}

		

		private void UpdateConfig(UserConfig updateData)
		{
			if (updateData != null)
			{
				UserConfig = updateData;
			}
		}

		public void UpdateAreaList(UserArea[] updateData)
		{
			if (updateData != null)
			{
				UserAreaList userAreaList = areaList;
				if (userAreaList == null)
				{
					areaList = new UserAreaList();
					userAreaList = areaList;
				}
				userAreaList.userAreas = updateData;
				areaItemEffectList = DeckUtility.GetAreaItemBuffList();
			}
		}

		private void UpdateCardList(UserCard[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			UserCardList userCardList = cardList;
			if (userCardList == null)
			{
				cardList = new UserCardList();
				userCardList = cardList;
			}
			userCardList.userCards = updateData;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserCard> dictionary = cardMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				cardMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserCard>();
			}
			UserCard[] userCards = cardList.userCards;
			if (userCards.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					UserCard userCard = userCards[(nint)num];
					cardMap.Add(userCard.cardId, userCard);
					if (num2 + 1 >= userCards.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			this.OnUpdateUserCard?.Invoke();
		}

		private void UpdateBondList(UserBonds[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			UserBondList userBondList = bondList;
			if (userBondList == null)
			{
				bondList = new UserBondList();
				userBondList = bondList;
			}
			userBondList.userBonds = updateData;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserBonds> dictionary = bondMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				bondMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserBonds>();
			}
			UserBonds[] userBonds = bondList.userBonds;
			if (userBonds.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserBonds userBonds2 = userBonds[(nint)num];
				bondMap.Add(userBonds2.bondsGroupId, userBonds2);
				if (num2 + 1 >= userBonds.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void UpdateDeckList(UserDeck[] updateData)
		{
			if (updateData != null)
			{
				UserDeckList userDeckList = deckList;
				if (userDeckList == null)
				{
					deckList = new UserDeckList();
					userDeckList = deckList;
				}
				userDeckList.userDecks = updateData;
			}
		}

		private void UpdateMusicList(UserMusic[] updateData)
		{
			if (updateData != null)
			{
				UserMusicList userMusicList = musicList;
				if (userMusicList == null)
				{
					musicList = new UserMusicList();
					userMusicList = musicList;
				}
				userMusicList.userMusics = updateData;
				this.OnUpdateUserMusic?.Invoke();
			}
		}

		private void UpdateMusicResults(UserMusicResult[] updateData)
		{
			if (updateData != null)
			{
				UserMusicList userMusicList = musicList;
				if (userMusicList == null)
				{
					musicList = new UserMusicList();
					userMusicList = musicList;
				}
				userMusicList.userMusicResults = updateData;
				_userMusicResults = (from result in updateData
					group result by result.musicId).ToDictionary((global::System.Linq.IGrouping<int, global::Sekai.UserMusicResult> groupingResult) => groupingResult.Key, CreateMusicDifficultyMusicResult);
				this.OnUpdateUserMusic?.Invoke();
			}
		}

		private global::System.Collections.Generic.IReadOnlyDictionary<global::Sekai.MusicDifficulty, global::System.Collections.Generic.List<global::Sekai.UserMusicResult>> CreateMusicDifficultyMusicResult(global::System.Linq.IGrouping<int, global::Sekai.UserMusicResult> groupingResult)
		{
			global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, global::System.Collections.Generic.List<global::Sekai.UserMusicResult>> dictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, global::System.Collections.Generic.List<global::Sekai.UserMusicResult>>();
			foreach (UserMusicResult item in groupingResult)
			{
				MusicDifficulty musicDifficulty = item.MusicDifficulty;
				if (!dictionary.ContainsKey(musicDifficulty))
				{
					dictionary.Add(musicDifficulty, new global::System.Collections.Generic.List<global::Sekai.UserMusicResult>());
				}
				dictionary[musicDifficulty].Add(item);
			}
			return dictionary;
		}

		private void UpdateMusicVocals(global::System.Collections.Generic.List<global::Sekai.UserMusicVocal> updateData)
		{
			if (updateData != null)
			{
				_userMusicVocals = CreateMusicVocals(updateData);
			}
		}

		private global::System.Collections.Generic.IReadOnlyDictionary<int, global::System.Collections.Generic.List<global::Sekai.UserMusicVocal>> CreateMusicVocals(global::System.Collections.Generic.List<global::Sekai.UserMusicVocal> userMusicVocals)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.UserMusicVocal>> dictionary = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.UserMusicVocal>>();
			foreach (UserMusicVocal userMusicVocal in userMusicVocals)
			{
				int musicId = userMusicVocal.musicId;
				if (!dictionary.ContainsKey(musicId))
				{
					dictionary.Add(musicId, new global::System.Collections.Generic.List<global::Sekai.UserMusicVocal>());
				}
				dictionary[musicId].Add(userMusicVocal);
			}
			return dictionary;
		}

		private void UpdatePracticeTicketList(UserPracticeTicket[] updateData)
		{
			if (updateData != null)
			{
				UserPracticeTicketList userPracticeTicketList = practiceTicketList;
				if (userPracticeTicketList == null)
				{
					practiceTicketList = new UserPracticeTicketList();
					userPracticeTicketList = practiceTicketList;
				}
				userPracticeTicketList.userPracticeTickets = updateData;
			}
		}

		private void UpdateSkillPracticeTicketList(UserSkillPracticeTicket[] updateData)
		{
			if (updateData != null)
			{
				UserSkillPracticeTicketList userSkillPracticeTicketList = skillPracticeTicketList;
				if (userSkillPracticeTicketList == null)
				{
					skillPracticeTicketList = new UserSkillPracticeTicketList();
					userSkillPracticeTicketList = skillPracticeTicketList;
				}
				userSkillPracticeTicketList.userSkillPracticeTickets = updateData;
			}
		}

		

		

		

		private void UpdateShopList(UserShop[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserShop> dictionary = shopMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				shopMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserShop>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserShop userShop = updateData[(nint)num];
				shopMap.Add(userShop.shopId, userShop);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateMaterialList(UserMaterial[] updateData)
		{
			if (updateData != null)
			{
				materialList = updateData;
			}
		}

		private void UpdateVirtualItemList(global::Sekai.ApiData.UserVirtualItem[] updateData)
		{
			if (updateData != null)
			{
				virtualItemList = updateData;
			}
		}

		private void UpdateUnitList(UserUnit[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<string, global::Sekai.UserUnit> dictionary = unitMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				unitMap = new global::System.Collections.Generic.Dictionary<string, global::Sekai.UserUnit>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserUnit userUnit = updateData[(nint)num];
				unitMap.Add(userUnit.unit, userUnit);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		

		private void UpdateUnitEpisodeStatus(UserEpisodeStatus[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEpisodeStatus> dictionary = unitEspisodeStatusMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				unitEspisodeStatusMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEpisodeStatus>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserEpisodeStatus userEpisodeStatus = updateData[(nint)num];
				unitEspisodeStatusMap.Add(userEpisodeStatus.episodeId, userEpisodeStatus);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateSpecialEpisodeStatus(UserEpisodeStatus[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEpisodeStatus> dictionary = specialEspisodeStatus;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				specialEspisodeStatus = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEpisodeStatus>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserEpisodeStatus userEpisodeStatus = updateData[(nint)num];
				specialEspisodeStatus.Add(userEpisodeStatus.episodeId, userEpisodeStatus);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateCharacterProfileEpisodeStatus(UserEpisodeStatus[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEpisodeStatus> dictionary = characterProfileEpisodeStatusMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				characterProfileEpisodeStatusMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEpisodeStatus>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserEpisodeStatus userEpisodeStatus = updateData[(nint)num];
				characterProfileEpisodeStatusMap.Add(userEpisodeStatus.episodeId, userEpisodeStatus);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateUnreadTopics(UserTopic[] updateData)
		{
			if (updateData != null)
			{
				unreadTopics = updateData;
			}
		}

		private void UpdateHomeBanners(UserHomeBanner[] updateData)
		{
			if (updateData != null)
			{
				homeBanners = updateData;
			}
		}

		private void UpdateMaterialExchanges(UserMaterialExchange[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserMaterialExchange> dictionary = materialExchangeMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				materialExchangeMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserMaterialExchange>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserMaterialExchange userMaterialExchange = updateData[(nint)num];
				materialExchangeMap.Add(userMaterialExchange.materialExchangeId, userMaterialExchange);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		

		

		

		

		

		

		private void UpdateMusicMyList(UserMusicMyList[] updateData)
		{
			if (updateData != null)
			{
				UserMusicMyList = updateData;
			}
		}

		

		public void UpdateUserOfflineEvents(UserOfflineEvent[] updateData)
		{
			UserOfflineEvents = ((updateData == null) ? UserOfflineEvents : updateData);
		}

		

		

		private void UpdateStamps(UserStamp[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserStamp> dictionary = stampMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				stampMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserStamp>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserStamp userStamp = updateData[(nint)num];
				stampMap.Add(userStamp.stampId, userStamp);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateFavoriteStampTabs(UserStampFavoriteTabs[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserStampFavoriteTabs> stampFavoriteTabsMap = _stampFavoriteTabsMap;
			if (stampFavoriteTabsMap != null)
			{
				stampFavoriteTabsMap.Clear();
			}
			else
			{
				_stampFavoriteTabsMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserStampFavoriteTabs>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserStampFavoriteTabs userStampFavoriteTabs = updateData[(nint)num];
				_stampFavoriteTabsMap.Add(userStampFavoriteTabs.TabNum, userStampFavoriteTabs);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateFavoriteStamps(UserStampFavorite[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.UserStampFavorite> list = stampFavoriteMap;
			if (list != null)
			{
				int count = list.Count;
				list.Clear();
			}
			else
			{
				stampFavoriteMap = new global::System.Collections.Generic.List<global::Sekai.UserStampFavorite>();
			}
			int num = updateData.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			while (true)
			{
				if ((uint)num2 >= num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::System.Collections.Generic.List<global::Sekai.UserStampFavorite> list2 = stampFavoriteMap;
				if (list2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				list2.Add(updateData[(nint)num2]);
				int num4 = updateData.Length;
				if (num2 + 1L >= num4)
				{
					break;
				}
				num2++;
				num3 = (uint)num4;
			}
		}

		private void UpdateCharacterCostume3Ds(UserCharacterCostume3D[] updateData)
		{
			if (updateData != null)
			{
				characterCostume3DList = updateData;
			}
		}

		private void UpdateCostume3DStatuses(UserCostume3DStatus[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserCostume3DStatus> dictionary = costume3DStatusMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				costume3DStatusMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserCostume3DStatus>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserCostume3DStatus userCostume3DStatus = updateData[(nint)num];
				costume3DStatusMap.Add(userCostume3DStatus.costume3dId, userCostume3DStatus);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		

		private void UpdateCharacters(UserCharacter[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserCharacter> dictionary = characterMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				characterMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserCharacter>();
			}
			if (updateData.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					UserCharacter userCharacter = updateData[(nint)num];
					characterMap.Add(userCharacter.characterId, userCharacter);
					if (num2 + 1 >= updateData.Length)
					{
						break;
					}
					num++;
					num2++;
				}
				characters = updateData;
			}
			else
			{
				characters = updateData;
			}
		}

		

		

		

		

		

		

		

		

		

		private void UpdateFixCostume(UserFixCostume[] updateData)
		{
			if (updateData != null)
			{
				userFixCostumes = updateData;
			}
		}

		private void UpdateHonor(UserHonor[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			userHonors = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserHonor>();
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserHonor userHonor = updateData[(nint)num];
				userHonors.Add(userHonor.honorId, userHonor);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateBondsHonor(UserBondsHonor[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			userBondsHonors = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserBondsHonor>();
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserBondsHonor userBondsHonor = updateData[(nint)num];
				userBondsHonors.Add(userBondsHonor.bondsHonorId, userBondsHonor);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		

		private void UpdateBondsHonorWord(UserBondsHonorWord[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			userBondsHonorWords = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserBondsHonorWord>(updateData.Length);
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserBondsHonorWord userBondsHonorWord = updateData[(nint)num];
				userBondsHonorWords.Add(userBondsHonorWord.bondsHonorWordId, userBondsHonorWord);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateHonorBackground(global::Sekai.ApiData.UserHonorBackground[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			userHonorBackgrounds = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.UserHonorBackground>(updateData.Length);
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::Sekai.ApiData.UserHonorBackground userHonorBackground = updateData[(nint)num];
				userHonorBackgrounds.Add(userHonorBackground.honorBackgroundId, userHonorBackground);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateHonorWord(global::Sekai.ApiData.UserHonorWord[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			userHonorWords = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.UserHonorWord>(updateData.Length);
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::Sekai.ApiData.UserHonorWord userHonorWord = updateData[(nint)num];
				userHonorWords.Add(userHonorWord.honorWordId, userHonorWord);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateProfileHonor(UserProfileHonor[] updateData)
		{
			if (updateData != null)
			{
				userProfileHonors = new global::System.Collections.Generic.List<global::Sekai.UserProfileHonor>(updateData);
			}
		}

		private void UpdateProfile(UserProfile updateData)
		{
			if (updateData != null)
			{
				profile = updateData;
			}
		}

		private void UpdateChallengeLiveStatus(UserChallengeLivePlayStatus[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			userChallengeLivePlayStatusMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserChallengeLivePlayStatus>();
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserChallengeLivePlayStatus userChallengeLivePlayStatus = updateData[(nint)num];
				userChallengeLivePlayStatusMap.Add(userChallengeLivePlayStatus.characterId, userChallengeLivePlayStatus);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateChallengeLiveSoloDeck(UserChallengeLiveSoloDeck[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			userChallengeLiveSoloDeckMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserChallengeLiveSoloDeck>();
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserChallengeLiveSoloDeck userChallengeLiveSoloDeck = updateData[(nint)num];
				userChallengeLiveSoloDeckMap.Add(userChallengeLiveSoloDeck.characterId, userChallengeLiveSoloDeck);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateChallengeLiveSoloResult(UserChallengeLiveSoloResult[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			userChallengeLiveSoloResultMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserChallengeLiveSoloResult>();
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserChallengeLiveSoloResult userChallengeLiveSoloResult = updateData[(nint)num];
				userChallengeLiveSoloResultMap.Add(userChallengeLiveSoloResult.characterId, userChallengeLiveSoloResult);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateChallengeLiveSoloStage(UserChallengeLiveSoloStage[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			userChallengeLiveSoloStageMap = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.UserChallengeLiveSoloStage>>();
			int num = updateData.Length;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.UserChallengeLiveSoloStage>> dictionary = userChallengeLiveSoloStageMap;
					if (dictionary == null)
					{
						throw new global::System.NullReferenceException();
					}
					UserChallengeLiveSoloStage userChallengeLiveSoloStage = updateData[(nint)num3];
					if (!dictionary.Keys.Contains(userChallengeLiveSoloStage.characterId))
					{
						userChallengeLiveSoloStageMap[userChallengeLiveSoloStage.characterId] = new global::System.Collections.Generic.List<global::Sekai.UserChallengeLiveSoloStage>();
					}
					userChallengeLiveSoloStageMap[userChallengeLiveSoloStage.characterId].Add(userChallengeLiveSoloStage);
					num = updateData.Length;
					if (num2 + 1 >= num)
					{
						break;
					}
					num2++;
					num3++;
				}
				userChallengeLiveSoloStages = updateData;
			}
			else
			{
				userChallengeLiveSoloStages = updateData;
			}
		}

		private void UpdateChallengeLiveSoloHighScoreReward(UserChallengeLiveHighScoreReward[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			userChallengeLiveSoloHighScoreRewardsMap = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.UserChallengeLiveHighScoreReward>>();
			int num = updateData.Length;
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				if ((uint)num2 >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.UserChallengeLiveHighScoreReward>> dictionary = userChallengeLiveSoloHighScoreRewardsMap;
				if (dictionary == null)
				{
					throw new global::System.NullReferenceException();
				}
				UserChallengeLiveHighScoreReward userChallengeLiveHighScoreReward = updateData[(nint)num3];
				if (!dictionary.Keys.Contains(userChallengeLiveHighScoreReward.characterId))
				{
					userChallengeLiveSoloHighScoreRewardsMap[userChallengeLiveHighScoreReward.characterId] = new global::System.Collections.Generic.List<global::Sekai.UserChallengeLiveHighScoreReward>();
				}
				userChallengeLiveSoloHighScoreRewardsMap[userChallengeLiveHighScoreReward.characterId].Add(userChallengeLiveHighScoreReward);
				num = updateData.Length;
				if (num2 + 1 >= num)
				{
					break;
				}
				num2++;
				num3++;
			}
		}

		private void UpdateChallengeLivePlayDay(UserChallengeLivePlayDay updateData)
		{
			if (updateData != null)
			{
				userChallengeLivePlayDay = updateData;
			}
		}

		private void UpdateVirtualShops(UserVirtualShop[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserVirtualShop> dictionary = virtualShopMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				virtualShopMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserVirtualShop>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserVirtualShop userVirtualShop = updateData[(nint)num];
				virtualShopMap.Add(userVirtualShop.virtualShopId, userVirtualShop);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateVirtualLiveScheduleStatus(UserVirtualLiveScheduleStatus[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserVirtualLiveScheduleStatus> dictionary = virtualLiveScheduleStatusMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				virtualLiveScheduleStatusMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserVirtualLiveScheduleStatus>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserVirtualLiveScheduleStatus userVirtualLiveScheduleStatus = updateData[(nint)num];
				virtualLiveScheduleStatusMap.Add(userVirtualLiveScheduleStatus.virtualLiveScheduleId, userVirtualLiveScheduleStatus);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		

		private void UpdateArchiveVirtualLiveStatus(UserArchiveVirtualLiveStatus[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserArchiveVirtualLiveStatus> dictionary = archiveVirtualLiveStatusMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				archiveVirtualLiveStatusMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserArchiveVirtualLiveStatus>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserArchiveVirtualLiveStatus userArchiveVirtualLiveStatus = updateData[(nint)num];
				archiveVirtualLiveStatusMap[userArchiveVirtualLiveStatus.virtualLiveId] = userArchiveVirtualLiveStatus;
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateVirtualLiveReward(UserVirtualLiveReward[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserVirtualLiveReward> dictionary = virtualLiveRewardMap;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			else
			{
				virtualLiveRewardMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserVirtualLiveReward>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserVirtualLiveReward userVirtualLiveReward = updateData[(nint)num];
				virtualLiveRewardMap.Add(userVirtualLiveReward.virtualLiveId, userVirtualLiveReward);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateAvatar(UserAvatar updateData)
		{
			if (updateData != null)
			{
				avatar = updateData;
			}
		}

		private void UpdateAvatarCostumes(UserAvatarCostume[] updateData)
		{
			if (updateData != null)
			{
				avatarCostumes = updateData;
			}
		}

		private void UpdateAvatarAccessories(UserAvatarAccessory[] updateData)
		{
			if (updateData != null)
			{
				avatarAccessories = updateData;
			}
		}

		private void UpdateAvatarSkinColors(UserAvatarSkinColor[] updateData)
		{
			if (updateData != null)
			{
				avatarSkinColors = updateData;
			}
		}

		private void UpdateAvatarCoordinates(UserAvatarCoordinate[] updateData)
		{
			if (updateData != null)
			{
				avatarCoordinates = updateData;
			}
		}

		private void UpdateAvatarMotions(UserAvatarMotion[] updateData)
		{
			if (updateData != null)
			{
				avatarMotions = updateData;
			}
		}

		private void UpdateAvatarMotionFavorites(UserAvatarMotionFavorite[] updateData)
		{
			if (updateData != null)
			{
				avatarMotionFavorites = updateData;
			}
		}

		private void UpdatePenlights(UserPenlight[] updateData)
		{
			if (updateData != null)
			{
				penlights = updateData;
			}
		}

		public void UpdateReleaseConditions(UserReleaseCondition[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			userReleaseConditionMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserReleaseCondition>();
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserReleaseCondition userReleaseCondition = updateData[(nint)num];
				userReleaseConditionMap.Add(userReleaseCondition.releaseConditionId, userReleaseCondition);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateNewReleaseConditions(UserReleaseCondition[] updateData)
		{
			newReleaseConditions = updateData;
		}

		private void UpdateOneTimeBehaviors(UserOneTimeBehavior[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			userOneTimeBehaviorMap = new global::System.Collections.Generic.Dictionary<global::Sekai.OneTimeBehaviorType, global::Sekai.UserOneTimeBehavior>();
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserOneTimeBehavior userOneTimeBehavior = updateData[(nint)num];
				userOneTimeBehaviorMap.Add(userOneTimeBehavior.OneTimeBehaviorType, userOneTimeBehavior);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateCharacterLiveUsageCounts(UserCharacterLiveUsageCount[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			userCharacterLiveUsageCountsMap = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.UserCharacterLiveUsageCount>>();
			int num = updateData.Length;
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				if ((uint)num2 >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.UserCharacterLiveUsageCount>> dictionary = userCharacterLiveUsageCountsMap;
				if (dictionary == null)
				{
					throw new global::System.NullReferenceException();
				}
				UserCharacterLiveUsageCount userCharacterLiveUsageCount = updateData[(nint)num3];
				if (!dictionary.Keys.Contains(userCharacterLiveUsageCount.characterId))
				{
					userCharacterLiveUsageCountsMap[userCharacterLiveUsageCount.characterId] = new global::System.Collections.Generic.List<global::Sekai.UserCharacterLiveUsageCount>();
				}
				userCharacterLiveUsageCountsMap[userCharacterLiveUsageCount.characterId].Add(userCharacterLiveUsageCount);
				num = updateData.Length;
				if (num2 + 1 >= num)
				{
					break;
				}
				num2++;
				num3++;
			}
		}

		public void UpdateComboCutin(UserMultiIngameCutins updateData)
		{
			if (updateData != null)
			{
				userMultiIngameCutins = updateData;
			}
		}

		

		

		public void UpdateInherits(UserInherit updateDataIPass, UserPlatformInherit userDataAndroid, UserPlatformInherit userDataIOS)
		{
			if (updateDataIPass != null)
			{
				userInherit = updateDataIPass;
			}
			if (userDataAndroid != null)
			{
				userPlatformInheritAndroid = userDataAndroid;
			}
			if (userDataIOS != null)
			{
				userPlatformInheritIos = userDataIOS;
			}
		}

		private void UpdateEvent(UserEvent[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			userEventMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEvent>();
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserEvent userEvent = updateData[(nint)num];
				userEventMap.Add(userEvent.eventId, userEvent);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateEventItem(UserEventItem[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			userEventItemMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEventItem>();
			if (updateData.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					UserEventItem userEventItem = updateData[(nint)num];
					userEventItemMap.Add(userEventItem.eventItemId, userEventItem);
					if (num2 + 1 >= updateData.Length)
					{
						break;
					}
					num++;
					num2++;
				}
				global::CP.SystemUtility.SafeCallback(this.OnUpdateEventItem, updateData);
			}
			else
			{
				global::CP.SystemUtility.SafeCallback(this.OnUpdateEventItem, updateData);
			}
		}

		private void UpdateEvenExchange(UserEventExchange[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			userEventExchangeMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEventExchange>();
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserEventExchange userEventExchange = updateData[(nint)num];
				userEventExchangeMap.Add(userEventExchange.eventExchangeId, userEventExchange);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public void UpdateEvenEpisodeStatus(UserEventEpisodeStatus[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			userEventEpisodeStatusMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEventEpisodeStatus>();
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserEventEpisodeStatus userEventEpisodeStatus = updateData[(nint)num];
				userEventEpisodeStatusMap.Add(userEventEpisodeStatus.episodeId, userEventEpisodeStatus);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void UpdateArchiveEventEpisodeStatus(UserArchiveEventEpisodeStatus[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			UserArchiveEventEpisodeStatuses = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserArchiveEventEpisodeStatus>();
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserArchiveEventEpisodeStatus userArchiveEventEpisodeStatus = updateData[(nint)num];
				UserArchiveEventEpisodeStatuses.Add(userArchiveEventEpisodeStatus.episodeId, userArchiveEventEpisodeStatus);
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public void UpdateUserEventBreakTime(UserEventBreakTime updateData)
		{
			if (updateData != null)
			{
				userEventBreakTime = updateData;
			}
		}

		public UserArchiveEventEpisodeStatus[] GetArchiveEventEpisodeStatuses()
		{
			return UserArchiveEventEpisodeStatuses?.Values.ToArray();
		}

		public global::System.Collections.Generic.List<int> GetArchiveEventEpisodeIdByStatus(string status)
		{
			if (UserArchiveEventEpisodeStatuses != null)
			{
				global::System.Collections.Generic.List<global::Sekai.UserArchiveEventEpisodeStatus> list = new global::System.Collections.Generic.List<global::Sekai.UserArchiveEventEpisodeStatus>();
				foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UserArchiveEventEpisodeStatus> userArchiveEventEpisodeStatus in UserArchiveEventEpisodeStatuses)
				{
					if (userArchiveEventEpisodeStatus.Value.status == status)
					{
						list.Add(userArchiveEventEpisodeStatus.Value);
					}
				}
				return list.Select((UserArchiveEventEpisodeStatus e) => e.episodeId).ToList();
			}
			return null;
		}

		public UserArchiveEventEpisodeStatus GetArchiveEventEpisodeStatusByEpisodeId(int episodeId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserArchiveEventEpisodeStatus> userArchiveEventEpisodeStatuses = UserArchiveEventEpisodeStatuses;
			if (userArchiveEventEpisodeStatuses != null)
			{
				if (!userArchiveEventEpisodeStatuses.ContainsKey(episodeId))
				{
					return null;
				}
				return UserArchiveEventEpisodeStatuses[episodeId];
			}
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.UserMusicVocal> GetUserMusicVocals(int musicId)
		{
			return _userMusicVocals?.GetValueOrDefault(musicId);
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::System.Collections.Generic.IReadOnlyDictionary<global::Sekai.MusicDifficulty, global::System.Collections.Generic.List<global::Sekai.UserMusicResult>> GetUserMusicResults(int musicId)
		{
			global::System.Collections.Generic.IReadOnlyDictionary<int, global::System.Collections.Generic.IReadOnlyDictionary<global::Sekai.MusicDifficulty, global::System.Collections.Generic.List<global::Sekai.UserMusicResult>>> userMusicResults = _userMusicResults;
			global::System.Collections.Generic.IReadOnlyDictionary<global::Sekai.MusicDifficulty, global::System.Collections.Generic.List<global::Sekai.UserMusicResult>> value;
			if (userMusicResults != null)
			{
				return (!userMusicResults.TryGetValue(musicId, out value)) ? null : value;
			}
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public UserMusicResult GetUserMusicResult(int musicId, string difficulty, string playType)
		{
			if (_userMusicResults != null)
			{
				global::System.Collections.Generic.IReadOnlyDictionary<global::Sekai.MusicDifficulty, global::System.Collections.Generic.List<global::Sekai.UserMusicResult>> userMusicResults = GetUserMusicResults(musicId);
				if (userMusicResults == null)
				{
					return null;
				}
				if (global::System.Enum.TryParse<MusicDifficulty>(difficulty, out var result))
				{
					if (!userMusicResults.TryGetValue(result, out var value))
					{
						return null;
					}
					global::System.Collections.Generic.List<global::Sekai.UserMusicResult>.Enumerator enumerator = value.GetEnumerator();
					while (true)
					{
						bool flag;
						try
						{
							if (!enumerator.MoveNext())
							{
								break;
							}
							flag = enumerator.Current.playType == playType;
						}
						catch (global::System.Exception ex)
						{
							enumerator.Dispose();
							if (ex == null)
							{
								return null;
							}
							throw;
						}
						if (!flag)
						{
							continue;
						}
						((global::System.Collections.Generic.List<global::Sekai.UserMusicResult>.Enumerator)enumerator).Dispose();
						return enumerator.Current;
					}
					enumerator.Dispose();
					return null;
				}
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "難易度の種別が不正です > " + difficulty);
				return null;
			}
			return null;
		}

		

		

		

		private void UpdateStreamingLiveTickets(UserStreamingLiveTicket[] streamingLiveTickets)
		{
			global::System.Collections.Generic.List<global::Sekai.UserStreamingLiveTicket> streamingLiveTickets2;
			if (streamingLiveTickets != null)
			{
				streamingLiveTickets2 = ((!streamingLiveTickets.IsNullOrEmpty()) ? new global::System.Collections.Generic.List<global::Sekai.UserStreamingLiveTicket>(streamingLiveTickets) : new global::System.Collections.Generic.List<global::Sekai.UserStreamingLiveTicket>());
			}
			else
			{
				if (StreamingLiveTickets != null)
				{
					return;
				}
				streamingLiveTickets2 = new global::System.Collections.Generic.List<global::Sekai.UserStreamingLiveTicket>();
			}
			StreamingLiveTickets = streamingLiveTickets2;
		}

		private void UpdateVirtualLivePamphlets(UserVirtualLivePamphlet[] virtualLivePamphlets)
		{
			global::System.Collections.Generic.List<global::Sekai.UserVirtualLivePamphlet> virtualLivePamphlets2;
			if (virtualLivePamphlets != null)
			{
				virtualLivePamphlets2 = new global::System.Collections.Generic.List<global::Sekai.UserVirtualLivePamphlet>(virtualLivePamphlets);
			}
			else
			{
				if (VirtualLivePamphlets != null)
				{
					return;
				}
				virtualLivePamphlets2 = new global::System.Collections.Generic.List<global::Sekai.UserVirtualLivePamphlet>();
			}
			VirtualLivePamphlets = virtualLivePamphlets2;
		}

		private void UpdateUserUsedStreamingLiveTickets(UserUsedStreamingLiveTickets[] userUsedVirtualLiveTicketsArray)
		{
			if (userUsedVirtualLiveTicketsArray != null)
			{
				UsedStreamingLiveTickets = userUsedVirtualLiveTicketsArray.ToList();
			}
			else if (UsedStreamingLiveTickets == null)
			{
				UsedStreamingLiveTickets = new global::System.Collections.Generic.List<global::Sekai.UserUsedStreamingLiveTickets>();
			}
		}

		

		private void UpdateUserBlockList(UserBlockData[] updateData)
		{
			if (updateData != null)
			{
				UserBlockList = new global::System.Collections.Generic.List<global::Sekai.UserBlockData>(updateData);
			}
		}

		

		

		

		private void UpdateMusicAchievements(UserMusicAchievement[] achievements)
		{
			if (achievements == null && userMusicAchievements == null)
			{
				userMusicAchievements = new global::System.Collections.Generic.List<global::Sekai.UserMusicAchievement>();
			}
			else if (achievements != null)
			{
				userMusicAchievements = new global::System.Collections.Generic.List<global::Sekai.UserMusicAchievement>(achievements);
				this.OnUpdateUserMusic?.Invoke();
			}
		}

		private void UpdateViewableAppeal(ViewableAppeal updateData)
		{
			if (updateData != null)
			{
				viewableAppeal = updateData;
			}
		}

		

		

		

		

		

		

		

		

		

		

		private void UpdateAutoLive(UserAutoLive updateData)
		{
			if (updateData != null)
			{
				autoLive = updateData;
			}
		}

		public void UpdateUserActionSets(UserActionSet[] updateData)
		{
			if (updateData != null)
			{
				userActionSets = updateData;
			}
		}

		public UserAutoLive GetUserAutoLive()
		{
			return autoLive;
		}

		

		

		

		

		

		

		private void UpdateUnprocessedOrder(UserUnprocessedOrder[] updateData)
		{
			if (updateData != null)
			{
				unprocessedOrders = updateData;
			}
		}

		

		

		

		private void UpdateUserWorldBlooms(global::Sekai.ApiData.UserWorldBloom[] userWorldBlooms)
		{
			if (userWorldBlooms != null)
			{
				this.userWorldBlooms = userWorldBlooms;
			}
		}

		private void UpdateUserWorldBloomSupportDecks(global::Sekai.ApiData.UserWorldBloomSupportDeck[] userWorldBloomSupportDecks)
		{
			if (userWorldBloomSupportDecks != null)
			{
				this.userWorldBloomSupportDecks = userWorldBloomSupportDecks;
			}
		}

		

		public void UpdateUserInvitation(global::System.Collections.Generic.List<global::Sekai.UserInvitation> updateData)
		{
			UserInvitations = updateData;
			this.OnUpdateUserInvitation?.Invoke();
		}

		public void DeleteUserInvitation(string invitationId)
		{
			global::System.Collections.Generic.List<global::Sekai.UserInvitation> list = UserInvitations;
			if (list == null)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				if (num >= list.Count)
				{
					return;
				}
				if (list[num].invitationId == invitationId)
				{
					break;
				}
				list = UserInvitations;
				num++;
			}
			UserInvitations.RemoveAt(num);
			this.OnUpdateUserInvitation?.Invoke();
		}

		

		public void UpdateUserRankMatchSeason(UserRankMatchSeason[] data)
		{
			if (data != null)
			{
				userRankMatchSeason = data;
				if (userRankMatchSeason == null)
				{
					throw new global::System.NullReferenceException();
				}
			}
		}

		

		public void UpdateUserPaidVirtualLive(UserPaidVirtualLive data)
		{
			if (data != null)
			{
				userPaidVirtualLives = data;
			}
		}

		

		public void UpdateUserPaidVirtualLiveStatus(UserPaidVirtualLiveStatus[] data)
		{
			if (data != null)
			{
				userPaidVirtualLiveStatuses = data;
			}
		}

		public void UpdateUserEventArchiveCompleteReadRewards(UserEventArchiveCompleteReadReward[] data)
		{
			if (data != null)
			{
				userEventArchiveCompleteReadRewards = data;
			}
		}

		

		

		

		private void UpdateUserPlatforms(global::System.Collections.Generic.List<global::Sekai.UserPlatforms> userPlatforms)
		{
			if (userPlatforms != null)
			{
				_userPlatforms = userPlatforms;
			}
		}

		

		

		public void UpdateAll(SuiteUser updateData, bool isMysekaiForceReloadEnabled = true)
		{
			if (updateData == null)
			{
				return;
			}
			
			
			// SekaiMV: the crop removed this call with Boost (live energy); restored without the boost argument.
			UpdateUserInformation(updateData.userRegistration, updateData.userGamedata, updateData.userChargedCurrency);
			UpdateRefreshableTypes(updateData.refreshableTypes);
			
			
			UserConfig userConfig = updateData.userConfig;
			if (userConfig != null)
			{
				UserConfig = userConfig;
			}
			UpdateAreaList(updateData.userAreas);
			UpdateCardList(updateData.userCards);
			UpdateBondList(updateData.userBonds);
			UpdateDeckList(updateData.userDecks);
			UpdateMusicList(updateData.userMusics);
			UpdateMusicResults(updateData.userMusicResults);
			UpdateMusicVocals(updateData.userMusicVocals);
			UpdateShopList(updateData.userShops);
			UpdatePracticeTicketList(updateData.userPracticeTickets);
			UpdateSkillPracticeTicketList(updateData.userSkillPracticeTickets);
			UserMaterial[] userMaterials = updateData.userMaterials;
			if (userMaterials != null)
			{
				materialList = userMaterials;
			}
			global::Sekai.ApiData.UserVirtualItem[] userVirtualItems = updateData.userVirtualItems;
			if (userVirtualItems != null)
			{
				virtualItemList = userVirtualItems;
			}
			
			
			UpdateUnitEpisodeStatus(updateData.userUnitEpisodeStatuses);
			UpdateSpecialEpisodeStatus(updateData.userSpecialEpisodeStatuses);
			UpdateCharacterProfileEpisodeStatus(updateData.userCharacterProfileEpisodeStatuses);
			UpdateUnitList(updateData.userUnits);
			
			
			UserTopic[] unreadUserTopics = updateData.unreadUserTopics;
			if (unreadUserTopics != null)
			{
				unreadTopics = unreadUserTopics;
			}
			UserHomeBanner[] userHomeBanners = updateData.userHomeBanners;
			if (userHomeBanners != null)
			{
				homeBanners = userHomeBanners;
			}
			UpdateMaterialExchanges(updateData.userMaterialExchanges);
			
			
			
			
			
			
			
			UserMusicMyList[] userMusicMyList = updateData.userMusicMyList;
			if (userMusicMyList != null)
			{
				UserMusicMyList = userMusicMyList;
			}
			
			UpdateUserOfflineEvents(updateData.userOfflineEvents);
			
			
			UpdateStamps(updateData.userStamps);
			UpdateFavoriteStampTabs(updateData.UserStampFavoriteTabs);
			UpdateFavoriteStamps(updateData.userStampFavorites);
			UserCharacterCostume3D[] userCharacterCostume3ds = updateData.userCharacterCostume3ds;
			if (userCharacterCostume3ds != null)
			{
				characterCostume3DList = userCharacterCostume3ds;
			}
			UpdateCostume3DStatuses(updateData.userCostume3dStatuses);
			
			UpdateCharacters(updateData.userCharacters);
			
			
			
			
			
			
			
			
			
			UserFixCostume[] array2 = updateData.userFixCostumes;
			if (array2 != null)
			{
				userFixCostumes = array2;
			}
			UpdateHonor(updateData.userHonors);
			UpdateBondsHonor(updateData.userBondsHonors);
			UpdateBondsHonorWord(updateData.userBondsHonorWords);
			UpdateHonorBackground(updateData.userHonorBackgrounds);
			UpdateHonorWord(updateData.userHonorWords);
			UpdateProfileHonor(updateData.userProfileHonors);
			UserProfile userProfile = updateData.userProfile;
			if (userProfile != null)
			{
				profile = userProfile;
			}
			UpdateChallengeLiveStatus(updateData.userChallengeLivePlayStatuses);
			UpdateChallengeLiveSoloDeck(updateData.userChallengeLiveSoloDecks);
			UpdateChallengeLiveSoloStage(updateData.userChallengeLiveSoloStages);
			UpdateChallengeLiveSoloResult(updateData.userChallengeLiveSoloResults);
			UpdateChallengeLiveSoloHighScoreReward(updateData.userChallengeLiveSoloHighScoreRewards);
			UserChallengeLivePlayDay userChallengeLivePlayDay = updateData.userChallengeLivePlayDay;
			if (userChallengeLivePlayDay != null)
			{
				this.userChallengeLivePlayDay = userChallengeLivePlayDay;
			}
			UpdateVirtualShops(updateData.userVirtualShops);
			UpdateVirtualLiveScheduleStatus(updateData.userVirtualLiveScheduleStatuses);
			
			UpdateArchiveVirtualLiveStatus(updateData.userArchiveVirtualLiveStatuses);
			UpdateVirtualLiveReward(updateData.userVirtualLiveRewards);
			UserAvatar userAvatar = updateData.userAvatar;
			if (userAvatar != null)
			{
				avatar = userAvatar;
			}
			UserAvatarCostume[] userAvatarCostumes = updateData.userAvatarCostumes;
			if (userAvatarCostumes != null)
			{
				avatarCostumes = userAvatarCostumes;
			}
			UserAvatarAccessory[] userAvatarAccessories = updateData.userAvatarAccessories;
			if (userAvatarAccessories != null)
			{
				avatarAccessories = userAvatarAccessories;
			}
			UserAvatarSkinColor[] userAvatarSkinColors = updateData.userAvatarSkinColors;
			if (userAvatarSkinColors != null)
			{
				avatarSkinColors = userAvatarSkinColors;
			}
			UserAvatarCoordinate[] userAvatarCoordinates = updateData.userAvatarCoordinates;
			if (userAvatarCoordinates != null)
			{
				avatarCoordinates = userAvatarCoordinates;
			}
			UserAvatarMotion[] userAvatarMotions = updateData.userAvatarMotions;
			if (userAvatarMotions != null)
			{
				avatarMotions = userAvatarMotions;
			}
			UserAvatarMotionFavorite[] userAvatarMotionFavorites = updateData.userAvatarMotionFavorites;
			if (userAvatarMotionFavorites != null)
			{
				avatarMotionFavorites = userAvatarMotionFavorites;
			}
			UserPenlight[] userPenlights = updateData.userPenlights;
			if (userPenlights != null)
			{
				penlights = userPenlights;
			}
			
			
			
			
			UpdateReleaseConditions(updateData.userReleaseConditions);
			newReleaseConditions = updateData.newReleaseConditions;
			UpdateOneTimeBehaviors(updateData.userOneTimeBehaviors);
			UpdateCharacterLiveUsageCounts(updateData.userCharacterLiveUsageCounts);
			UpdateInherits(updateData.userInherit, updateData.userPlatformInheritAndroid, updateData.userPlatformInheritIos);
			
			
			
			
			
			
			UserAutoLive userAutoLive = updateData.userAutoLive;
			if (userAutoLive != null)
			{
				autoLive = userAutoLive;
			}
			
			UpdateMusicAchievements(updateData.userMusicAchievements);
			ViewableAppeal viewableAppeal = updateData.viewableAppeal;
			if (viewableAppeal != null)
			{
				this.viewableAppeal = viewableAppeal;
			}
			UserActionSet[] array6 = updateData.userActionSets;
			if (array6 != null)
			{
				userActionSets = array6;
			}
			
			
			UpdateUserBlockList(updateData.userBlocks);
			UpdateEvent(updateData.userEvents);
			UpdateEventItem(updateData.userEventItems);
			UpdateEvenExchange(updateData.userEventExchanges);
			UpdateEvenEpisodeStatus(updateData.userEventEpisodeStatuses);
			UpdateArchiveEventEpisodeStatus(updateData.userArchiveEventEpisodeStatuses);
			UserEventBreakTime userEventBreakTime = updateData.userEventBreakTime;
			if (userEventBreakTime != null)
			{
				this.userEventBreakTime = userEventBreakTime;
			}
			
			
			
			
			
			
			
			
			UpdateStreamingLiveTickets(updateData.userStreamingLiveTickets);
			UpdateVirtualLivePamphlets(updateData.userVirtualLivePamphlets);
			UpdateUserUsedStreamingLiveTickets(updateData.userUsedStreamingLiveTickets);
			UserUnprocessedOrder[] userUnprocessedOrders = updateData.userUnprocessedOrders;
			if (userUnprocessedOrders != null)
			{
				unprocessedOrders = userUnprocessedOrders;
			}
			
			
			
			
			
			
			
			
			
			
			UpdateUserRankMatchSeason(updateData.userRankMatchSeasons);
			
			
			UserPaidVirtualLive userPaidVirtualLive = updateData.userPaidVirtualLives;
			if (userPaidVirtualLive != null)
			{
				userPaidVirtualLives = userPaidVirtualLive;
			}
			
			
			UserPaidVirtualLiveStatus[] array9 = updateData.userPaidVirtualLiveStatuses;
			if (array9 != null)
			{
				userPaidVirtualLiveStatuses = array9;
			}
			UserEventArchiveCompleteReadReward[] array10 = updateData.userEventArchiveCompleteReadRewards;
			if (array10 != null)
			{
				userEventArchiveCompleteReadRewards = array10;
			}
			
			
			UserBookmarkedStory[] array12 = updateData.userBookmarkedStories;
			if (array12 != null)
			{
				userBookmarkedStories = array12;
			}
			
			
			global::Sekai.ApiData.UserWorldBloomSupportDeck[] array13 = updateData.userWorldBloomSupportDecks;
			if (array13 != null)
			{
				userWorldBloomSupportDecks = array13;
			}
			global::Sekai.ApiData.UserWorldBloom[] array14 = updateData.userWorldBlooms;
			if (array14 != null)
			{
				userWorldBlooms = array14;
			}
			global::Sekai.ApiData.UserLiveCharacterArchiveVoice userLiveCharacterArchiveVoice = updateData.userLiveCharacterArchiveVoice;
			if (userLiveCharacterArchiveVoice != null)
			{
				UserLiveCharacterArchiveVoice = userLiveCharacterArchiveVoice;
			}
			global::Sekai.ApiData.UserSerialCodeItem[] userSerialCodeItems = updateData.userSerialCodeItems;
			if (userSerialCodeItems != null)
			{
				_userSerialCodeItems = userSerialCodeItems;
			}
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			
			global::System.Collections.Generic.List<global::Sekai.UserPlatforms> userPlatforms = updateData.userPlatforms;
			if (userPlatforms != null)
			{
				_userPlatforms = userPlatforms;
			}
			global::Sekai.ApiData.UserLiveCharacterArchiveVoice userLiveCharacterArchiveVoice2 = updateData.userLiveCharacterArchiveVoice;
			if (userLiveCharacterArchiveVoice2 != null)
			{
				UserLiveCharacterArchiveVoice = userLiveCharacterArchiveVoice2;
			}
			
			
			
			
			
			
			global::Sekai.ApiData.UserPlayerFrame[] userPlayerFrames = updateData.userPlayerFrames;
			if (userPlayerFrames != null)
			{
				_userPlayerFrames = userPlayerFrames;
			}
			
			
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserVirtualLiveTransitionItem> userVirtualLiveTransitionItems = updateData.userVirtualLiveTransitionItems;
			if (userVirtualLiveTransitionItems != null)
			{
				_userVirtualLiveTransitionItems = userVirtualLiveTransitionItems;
			}
			UpdateUserVirtualLiveTotalCheerPointRewards(updateData.userVirtualLiveTotalCheerPointRewards);
			
			
			
			try
			{
				if (ScreenManager.ExistsInstance && ScreenManager.Instance.IsActiveScreen(MenuScreenType.InsertNoti))
				{
					
					
					
					
					
					
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				if (!isMysekaiForceReloadEnabled)
				{
					return;
				}
				goto IL_1eb8;
			}
			if (!isMysekaiForceReloadEnabled)
			{
				return;
			}
			IL_1eb8:
			IsForceAllReloadOnlyMysekai = true;
		}

		private void UpdateUserCharacterArchiveVoice(global::Sekai.ApiData.UserLiveCharacterArchiveVoice userLiveCharacterArchiveVoice)
		{
			if (userLiveCharacterArchiveVoice != null)
			{
				UserLiveCharacterArchiveVoice = userLiveCharacterArchiveVoice;
			}
		}

		public UserBondsHonor GetBondHonor(int bondsHonorID)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserBondsHonor> dictionary = userBondsHonors;
			if (dictionary != null)
			{
				if (!dictionary.ContainsKey(bondsHonorID))
				{
					return null;
				}
				return userBondsHonors[bondsHonorID];
			}
			return null;
		}

		public void SaveRankLiveJwtSecretKey(string ck)
		{
			RankLiveJwtSecretKey = ck;
		}

		

		public int GetEventStorySelectReturnData(bool dispose)
		{
			
			int result;
			{
				
				{
					result = 0;
				}
			}
			return result;
		}

		public MenuScreenType GetReturnScreenTypeFromMusicVideo()
		{
			
		 return default; }

		

		public UserActionSet[] GetUserActionSets()
		{
			if (userActionSets.IsNullOrEmpty())
			{
				return null;
			}
			return userActionSets;
		}

		

		

		public int GetUserFriendInvitationCampaignMissionRewardCount(int campaignGroupId, int countGroupId)
		{
			{
				
				
				
				int num2 = 0;
				long num3 = 0L;

				return 0;
			}
			return 0;
		}

		

		

		public UserMusicMyList GetMusicMyListData(int listId)
		{
			if (UserMusicMyList.IsNullOrEmpty())
			{
				return null;
			}
			return UserMusicMyList.FirstOrDefault((UserMusicMyList master) => master.listNo == listId);
		}

		public bool HasUserPaidVirtualLive(int paidVirtualLiveId)
		{
			return userPaidVirtualLives?.paidVirtualLiveIds.Contains(paidVirtualLiveId) ?? false;
		}

		public UserPaidVirtualLiveStatus GetUserPaidVirtualLiveStatus(int paidVirtualLiveId)
		{
			return userPaidVirtualLiveStatuses?.FirstOrDefault((UserPaidVirtualLiveStatus status) => status.paidVirtualLiveId == paidVirtualLiveId);
		}

		private void UpdateUserBookmarkedEventStory(UserBookmarkedStory[] userBookmarkedStories)
		{
			if (userBookmarkedStories != null)
			{
				this.userBookmarkedStories = userBookmarkedStories;
			}
		}

		

		

		

		

		private void UpdateUserVirtualLiveTransitionItems(global::System.Collections.Generic.List<global::Sekai.ApiData.UserVirtualLiveTransitionItem> updateData)
		{
			if (updateData != null)
			{
				_userVirtualLiveTransitionItems = updateData;
			}
		}

		private void UpdateUserVirtualLiveTotalCheerPointRewards(global::Sekai.ApiData.UserVirtualLiveTotalCheerPointReward[] updateData)
		{
			if (updateData == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.UserVirtualLiveTotalCheerPointReward> userVirtualLiveTotalCheerPointRewardMap = _userVirtualLiveTotalCheerPointRewardMap;
			if (userVirtualLiveTotalCheerPointRewardMap != null)
			{
				userVirtualLiveTotalCheerPointRewardMap.Clear();
			}
			else
			{
				_userVirtualLiveTotalCheerPointRewardMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.UserVirtualLiveTotalCheerPointReward>();
			}
			if (updateData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::Sekai.ApiData.UserVirtualLiveTotalCheerPointReward userVirtualLiveTotalCheerPointReward = updateData[(nint)num];
				_userVirtualLiveTotalCheerPointRewardMap[userVirtualLiveTotalCheerPointReward.virtualLiveId] = userVirtualLiveTotalCheerPointReward;
				if (num2 + 1 >= updateData.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		

		

		

		public void RemoveCustomMusicScorePublished(string userCustomMusicScoreId)
		{
			
		}

		public void RemoveCustomMusicScoreBookmark(string userCustomMusicScoreId)
		{
			
			
			
		}

		public void SetCustomMusicScoreBookmarkReviewed(string userCustomMusicScoreId)
		{
			
			
			
		}

		public void UpdateCustomMusicScorePlayResult([JetBrains.Annotations.NotNull] string customMusicScoreId, string playResult)
		{
			UpdateCustomMusicScoreUserPlayResult(customMusicScoreId, playResult);
			
		}

		private void UpdateCustomMusicScoreUserPlayResult([JetBrains.Annotations.NotNull] string customMusicScoreId, string playResult)
		{
			MusicClearStatus clearStatusFromPlayResult = MusicUtility.GetClearStatusFromPlayResult(playResult);
			
			
		}

		private void UpdateCustomMusicScoreBookmarkPlayResult([JetBrains.Annotations.NotNull] string customMusicScoreId, string playResult)
		{
			MusicClearStatus clearStatusFromPlayResult = MusicUtility.GetClearStatusFromPlayResult(playResult);
			
			int num;
			bool flag;
			{
				num = 0;
				flag = false;
			}
			
			if (flag)
			{
				
			}
		}

		

		public UserEventArchiveCompleteReadReward GetUserEventArchiveCompleteReadRewardByEventStoryId(int eventStoryId)
		{
			if (userEventArchiveCompleteReadRewards.IsNullOrEmpty())
			{
				return null;
			}
			return userEventArchiveCompleteReadRewards.FirstOrDefault((UserEventArchiveCompleteReadReward data) => data.eventStoryId == eventStoryId);
		}

		

		public global::Sekai.ApiData.UserWorldBloom GetUserWorldBloomByEventIdAndCharacterId(int eventId, int gameCharacterId)
		{
			if (userWorldBlooms.IsNullOrEmpty())
			{
				return null;
			}
			return userWorldBlooms.FirstOrDefault((global::Sekai.ApiData.UserWorldBloom data) => data.eventId == eventId && data.gameCharacterId == gameCharacterId);
		}

		public int GetObtainedStoryMissionCount()
		{
			
		 return default; }

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.UserPlatforms> GetUserPlatforms()
		{
			return _userPlatforms;
		}

		private void UpdateUserSerialCodeItems(global::Sekai.ApiData.UserSerialCodeItem[] userSerialCodeItems)
		{
			if (userSerialCodeItems != null)
			{
				_userSerialCodeItems = userSerialCodeItems;
			}
		}

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.ApiData.UserSerialCodeItem> GetUserSerialCodeItems()
		{
			return _userSerialCodeItems;
		}

		

		

		private void UpdateUserPlayerFrame(global::Sekai.ApiData.UserPlayerFrame[] userPlayerFrames)
		{
			if (userPlayerFrames != null)
			{
				_userPlayerFrames = userPlayerFrames;
			}
		}

		public global::Sekai.ApiData.UserPlayerFrame GetUserPlayerFrame(int frameId)
		{
			global::Sekai.ApiData.UserPlayerFrame[] userPlayerFrames = _userPlayerFrames;
			if (userPlayerFrames != null)
			{
				if (userPlayerFrames.Length == 0)
				{
					return null;
				}
				return userPlayerFrames.FirstOrDefault((global::Sekai.ApiData.UserPlayerFrame frame) => frame.playerFrameId == frameId);
			}
			return null;
		}

		public global::Sekai.ApiData.UserPlayerFrame GetUserPlayerFrame(PlayerFrameAttachStatus frameAttachStatus)
		{
			global::Sekai.ApiData.UserPlayerFrame[] userPlayerFrames = _userPlayerFrames;
			if (userPlayerFrames != null)
			{
				if (userPlayerFrames.Length == 0)
				{
					return null;
				}
				return userPlayerFrames.FirstOrDefault((global::Sekai.ApiData.UserPlayerFrame frame) => frame.PlayerFrameAttachStatus == frameAttachStatus);
			}
			return null;
		}

		public global::Sekai.ApiData.UserPlayerFrame[] GetUserPlayerFrames()
		{
			global::Sekai.ApiData.UserPlayerFrame[] userPlayerFrames = _userPlayerFrames;
			if (userPlayerFrames != null)
			{
				return (userPlayerFrames.Length != 0) ? userPlayerFrames : null;
			}
			return null;
		}

		

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.ApiData.UserVirtualLiveTransitionItem> GetUserVirtualLiveTransitionItems()
		{
			return _userVirtualLiveTransitionItems;
		}

		public global::Sekai.ApiData.UserVirtualLiveTransitionItem GetUserVirtualLiveTransitionItem(int virtualLiveTransitionItemId)
		{
			return _userVirtualLiveTransitionItems?.FirstOrDefault((global::Sekai.ApiData.UserVirtualLiveTransitionItem item) => item.virtualLiveTransitionItemId == virtualLiveTransitionItemId);
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.UserVirtualLiveTotalCheerPointReward GetUserVirtualLiveTotalCheerPointReward(int virtualLiveId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.UserVirtualLiveTotalCheerPointReward> userVirtualLiveTotalCheerPointRewardMap = _userVirtualLiveTotalCheerPointRewardMap;
			if (userVirtualLiveTotalCheerPointRewardMap == null)
			{
				return null;
			}
			global::Sekai.ApiData.UserVirtualLiveTotalCheerPointReward value;
			return (!userVirtualLiveTotalCheerPointRewardMap.TryGetValue(virtualLiveId, out value)) ? null : value;
		}

		

		

		

		

		

		public void AddMysekaiMissionHandler(global::System.Action handler)
		{
			OnUpdateMysekaiMission += handler;
		}

		public void RemoveMysekaiMissionHandler(global::System.Action handler)
		{
			OnUpdateMysekaiMission -= handler;
		}

		

		

		

		

		

		public int GetMysekaiBlueprintLendCraftCount(int mysekaiBlueprintTermId)
		{
			
			
			return 0;
		}

		

		

		

		

		

		

		

		

		

		

		

		

		

		public bool HasMysekaiMusicRecord(int mysekaiMusicRecordId)
		{
			
		 return default; }

		

		

		

		

		public void UpdateMysekaiTodayPhenomena(int phenomenaId)
		{
			if (phenomenaId != 0)
			{
				CurrentPhenomenaIndex = GetTodayCurrentPhenomenaIndex();
				TodayMysekaiPhenomenaId = phenomenaId;
			}
		}

		

		private int GetTodayCurrentPhenomenaIndex()
		{
			int num;
			{
				{
					
					
					
					num = 0;
					while (true)
					{
						
						num = -1;
						break;
					}
				}
			}
			return num;
		}

		

		

		

		

		

		

		

		

		public bool HasMysekaiBlueprint(int mysekaiBlueprintId)
		{
			
		 return default; }

		public bool HasMysekaiBlueprintByFixtureId(int mysekaiFixtureId)
		{
			
			
			
			return false;
		}

		public bool HasMysekaiFixture(int mysekaiFixtureId)
		{
			
			
			int num2;
			{
				num2 = 0;
			}
			
		 return default; }

		

		

		

		

		

		

		

		

		

		public void UpdateMissionRequireData()
		{
			try
			{
				
				
				
				
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void RegisterMissionRequirePutFixture(int fixtureId)
		{
			if (HasMysekaiFixture(fixtureId))
			{
				{
					
				}
				RegisterSpecificPutGenre(fixtureId);
			}
		}

		private void RegisterMissionRequirePutFixtureBySite(int fixtureId, int siteId)
		{
			if (HasMysekaiFixture(fixtureId))
			{
				{
					
				}
				{
					
				}
				RegisterSpecificPutGenre(fixtureId);
			}
		}

		private void RegisterPutGenre(int fixtureId)
		{
			
			{
				
			}
			{
				
			}
		}

		private void RegisterSpecificPutGenre(int fixtureId)
		{
			
			
			{
				
			}
			{
				
			}
		}

		private void RegisterMissionRequireFixture(int fixtureId)
		{
			{
				
			}
			if (HasMysekaiBlueprintByFixtureId(fixtureId))
			{
				
				{
					
				}
				{
					
				}
			}
		}

		private global::System.Collections.IEnumerator RegisterMissionTagFixtures(int targetTagId)
		{
			
			
			int interval = 0;
			
		 return default; }

		private global::System.Collections.IEnumerator RegisterPutMissionTagFixtures(int targetTagId, int siteId)
		{
			
			
			
			int interval = 0;
			int num = 0;
			int num2 = 0;
			long num3 = 0L;
			yield break; // MySekai fixtures cropped: nothing to register
		}

		

		

		

		

		

		

		public bool IsActionedSystemFixture(int systemFixtureId)
		{
			
			
			return false;
		}

		

		

		

		public void EnabledMysekai(bool mysekaiOwnerIdWhenEnabled)
		{
			MysekaiOwnerIdWhenEnabled = mysekaiOwnerIdWhenEnabled;
		}

		public void UpdateCurrentJoinSceneTimeStamp(long timestamp)
		{
			if (timestamp > 0L)
			{
				CurrentJoinSceneTimeStamp = timestamp;
			}
			else
			{
				global::CP.LogUtility.LogError("UpdateCurrentJoinSceneTimeStamp: Invalid timestamp value.");
			}
		}
	}
}
