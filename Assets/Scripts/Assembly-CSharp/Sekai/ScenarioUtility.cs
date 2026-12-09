using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai
{
	public static class ScenarioUtility
	{
		public class ScenarioEpisodeSet
		{
			public int episodeId;

			public string scenarioId;
		}

		internal enum PreDownloadResult
		{
			Success,
			Cancel,
			Progress
		}

		public class EpisodeInfo
		{
			public StoryType storyType;

			public IMasterStoryEpisode episode;

			public string scenarioAssetBundleName;

			public string voiceAssetBundleName;

			public EpisodeStatus episodeStatus;

			public string scenarioId;
		}

		public static bool IsMemoryLeakFixEnabled => ClientConfig.Scenario.IsMemoryLeakFixEnabled;

		public static async global::Cysharp.Threading.Tasks.UniTask<bool> GetDownloadInfo(string scenarioId, string scenarioBundleName, string voiceBundleName, bool existsVoice, global::System.Action<long> onFinishedDownloadInfo)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			list.Add(scenarioBundleName);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.InitBundleListDownloadInfo(list) >= 1)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DownloadAssetBundle(scenarioBundleName, showDLIndicator: false, null);
				await new global::UnityEngine.WaitUntil(() => !global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.IsDownloading);
			}
			AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(scenarioBundleName);
			PreDownloadResult result;
			ScenarioMVAnotherCutAssetBundleNamesCreationResult creationResult;
			bool result2;
			if (assetBundleLoader.ExistsAsset(scenarioId))
			{
				ScenarioSceneData scenarioData = assetBundleLoader.LoadResource<ScenarioSceneData>(scenarioId);
				result = PreDownloadResult.Success;
				if (!string.IsNullOrEmpty(scenarioData.EpisodeMusicVideoId))
				{
					creationResult = await CreateScenarioAnotherCutAssetBundleNames(scenarioData);
					if (!((ScenarioMVAnotherCutAssetBundleNamesCreationResult)creationResult).IsSucceeded)
					{
						result2 = false;
						goto IL_0708;
					}
					if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.InitBundleListDownloadInfo(((ScenarioMVAnotherCutAssetBundleNamesCreationResult)creationResult).AssetBundleNames) >= 1)
					{
						result = PreDownloadResult.Progress;
						global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.StartBundleListDownload(((ScenarioMVAnotherCutAssetBundleNamesCreationResult)creationResult).AssetBundleNames, null, onFinished, onError, 4);
					}
				}
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => result != PreDownloadResult.Progress);
				if (result != PreDownloadResult.Cancel)
				{
					ScenarioAssetInfo scenarioAssetInfo = new ScenarioAssetInfo();
					scenarioAssetInfo.CreateData(scenarioData, ScreenLayerScenario.PlayScenarioType.Normal);
					if (existsVoice)
					{
						scenarioAssetInfo.AddVoicePackData(voiceBundleName);
					}
					scenarioAssetInfo.FinalizeData();
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.InitBundleListDownloadInfo(scenarioAssetInfo.DownloadFiles);
					global::CP.SystemUtility.SafeCallback(onFinishedDownloadInfo, global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.TotalDownloadFileSize);
					result2 = true;
					goto IL_0708;
				}
			}
			else
			{
				global::CP.SystemUtility.SafeCallback(onFinishedDownloadInfo, 0L);
			}
			result2 = false;
			IL_0708:
			return result2;
			void onCancel()
			{
				result = PreDownloadResult.Cancel;
			}
			void onError(AssetBundleManager.DownloadInfo _)
			{
				showErrorDialog();
			}
			void onFinished(AssetBundleManager.DownloadInfo _)
			{
				result = PreDownloadResult.Success;
			}
			void onRetry()
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.StartBundleListDownload(((ScenarioMVAnotherCutAssetBundleNamesCreationResult)creationResult).AssetBundleNames, null, onFinished, onError, 4);
			}
			void showErrorDialog()
			{
				Common2ButtonDialog common2ButtonDialog = ScreenManager.Instance.Show2ButtonDialog<Common2ButtonDialog>(DialogType.Common2ButtonDialog, "WORD_API_ERROR", "MSG_NETWORK_CONNECTION_ERROR", "WORD_RETRY", "WORD_CANCEL", onRetry, onCancel);
			}
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.ScenarioSceneData> GetScenarioData(string scenarioId, string scenarioBundleName)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			list.Add(scenarioBundleName);
			int num = global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.InitBundleListDownloadInfo(list);
			bool isSuccess = true;
			if (num >= 1)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DownloadAssetBundle(scenarioBundleName, showDLIndicator: false, (AssetManager.BundleElement e) =>
				{
					if (e.LoadStatus != AssetManager.BundleElementLoadStatus.Success)
					{
						isSuccess = false;
					}
				});
				await new global::UnityEngine.WaitUntil(() => !global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.IsDownloading);
			}
			return (!isSuccess) ? null : global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(scenarioBundleName).LoadResource<ScenarioSceneData>(scenarioId);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::System.Collections.Generic.List<global::Sekai.ScenarioSceneData>> GetScenarioData(global::System.Collections.Generic.List<global::Sekai.ScenarioUtility.ScenarioEpisodeSet> scenarioSets, string scenarioBundleName)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			list.Add(scenarioBundleName);
			int num = global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.InitBundleListDownloadInfo(list);
			bool isSuccess = true;
			if (num >= 1)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DownloadAssetBundle(scenarioBundleName, showDLIndicator: false, (AssetManager.BundleElement e) =>
				{
					if (e.LoadStatus != AssetManager.BundleElementLoadStatus.Success)
					{
						isSuccess = false;
					}
				});
				await new global::UnityEngine.WaitUntil(() => !global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.IsDownloading);
			}
			global::System.Collections.Generic.List<global::Sekai.ScenarioSceneData> list2;
			if (isSuccess)
			{
				AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(scenarioBundleName);
				list2 = new global::System.Collections.Generic.List<global::Sekai.ScenarioSceneData>();
				foreach (ScenarioEpisodeSet scenarioSet in scenarioSets)
				{
					list2.Add(assetBundleLoader.LoadResource<ScenarioSceneData>(scenarioSet.scenarioId));
				}
			}
			else
			{
				list2 = null;
			}
			return list2;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::System.Collections.Generic.List<global::Sekai.MasterCharacter2D>> GetScenarioCharacters(StoryType storyType, int episodeId, string scenarioId, string scenarioBundleName)
		{
			global::System.Collections.Generic.List<global::Sekai.MasterCharacter2D> list = new global::System.Collections.Generic.List<global::Sekai.MasterCharacter2D>();
			if (storyType == StoryType.archive_event_story)
			{
				storyType = StoryType.event_story;
			}
			global::System.Collections.Generic.List<global::Sekai.MasterEpisodeCharacter> masterEpisodeCharacters = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEpisodeCharacters(storyType, episodeId);
			if (masterEpisodeCharacters != null)
			{
				foreach (MasterEpisodeCharacter item in masterEpisodeCharacters.OrderBy((MasterEpisodeCharacter x) => x.seq))
				{
					list.Add(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacter2D(item.character2dId));
				}
			}
			else
			{
				global::System.Collections.Generic.List<global::Sekai.MasterCharacter2D> scenarioCharacters = GetScenarioCharacters(await GetScenarioData(scenarioId, scenarioBundleName), global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetAllMasterCharacter2D());
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate(scenarioBundleName, unloadLoadedAssets: true);
				string gameCharacterString = Character2DModel.Character2DType.game_character.ToString();
				list = (from x in scenarioCharacters.Where((MasterCharacter2D master) => master.characterType == gameCharacterString).Distinct((MasterCharacter2D x) =>
					{
						if (x == null)
						{
							throw new global::System.NullReferenceException();
						}
						return x.characterId + x.unit;
					})
					orderby x.characterId
					select x).ThenBy((MasterCharacter2D x) =>
				{
					MasterUnitProfile masterUnitProfile = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitProfile(x.unit);
					int? num;
					if (masterUnitProfile != null)
					{
						int seq = masterUnitProfile.seq;
						num = null;
						num = seq;
					}
					else
					{
						num = null;
					}
					return num;
				}).ToList();
				string subGameCharacterString = Character2DModel.Character2DType.sub_game_character.ToString();
				list.AddRange(from masterSeqPair in scenarioCharacters.Where((MasterCharacter2D master) => master.characterType == subGameCharacterString).Select((MasterCharacter2D master, int seq) => new
					{
						master = master,
						seq = (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSubGameCharacter(master.characterId)?.seq ?? int.MaxValue)
					})
					orderby masterSeqPair.seq
					select masterSeqPair.master);
			}
			return list;
		}

		public static global::System.Collections.Generic.List<global::Sekai.MasterCharacter2D> GetScenarioCharacters(ScenarioSceneData scenarioData, global::System.Collections.Generic.IEnumerable<global::Sekai.MasterCharacter2D> allCharacter2Ds)
		{
			global::System.Collections.Generic.List<global::Sekai.MasterCharacter2D> list = new global::System.Collections.Generic.List<global::Sekai.MasterCharacter2D>();
			if (!(scenarioData == null))
			{
				string[] source = new string[2]
				{
					Character2DModel.Character2DType.game_character.ToString(),
					Character2DModel.Character2DType.sub_game_character.ToString()
				};
				ScenarioSnippetTalk[] talkData = scenarioData.TalkData;
				if (talkData == null)
				{
					return list;
				}
				if (talkData.Length < 1)
				{
					return list;
				}
				long num = 0L;
				while (true)
				{
					if ((uint)num >= (uint)talkData.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					ScenarioSnippetTalk talk = talkData[(nint)num];
					if (!list.Any((MasterCharacter2D character) =>
					{
						if (character == null)
						{
							throw new global::System.NullReferenceException();
						}
						ScenarioSnippetTalkCharacter scenarioSnippetTalkCharacter = talk.TalkCharacters[0];
						return character.id == scenarioSnippetTalkCharacter.Character2dId;
					}))
					{
						ScenarioSnippetTalkCharacter[] talkCharacters = talk.TalkCharacters;
						if (talkCharacters.Length <= 1)
						{
							ScenarioSnippetTalkCharacter talkCharacter = talkCharacters[0];
							if (talkCharacter.Character2dId != 0)
							{
								MasterCharacter2D masterCharacter2D = allCharacter2Ds.FirstOrDefault((MasterCharacter2D x) =>
								{
									ScenarioSnippetTalkCharacter scenarioSnippetTalkCharacter = talkCharacter;
									return x.id == scenarioSnippetTalkCharacter.Character2dId;
								});
								if (masterCharacter2D != null && source.Contains(masterCharacter2D.characterType))
								{
									list.Add(masterCharacter2D);
								}
							}
						}
					}
					if (num + 1L >= talkData.Length)
					{
						break;
					}
					num++;
				}
				return list;
			}
			return list;
		}

		

		public static async global::Cysharp.Threading.Tasks.UniTask<global::System.Collections.Generic.List<global::Sekai.MasterCharacter2D>> GetScenarioCharacters(StoryType storyType, global::System.Collections.Generic.List<global::Sekai.ScenarioUtility.ScenarioEpisodeSet> scenarioSets, string scenarioBundleName)
		{
			global::System.Collections.Generic.List<global::Sekai.MasterCharacter2D> characters = new global::System.Collections.Generic.List<global::Sekai.MasterCharacter2D>();
			global::System.Collections.Generic.List<global::Sekai.ScenarioUtility.ScenarioEpisodeSet> list = new global::System.Collections.Generic.List<global::Sekai.ScenarioUtility.ScenarioEpisodeSet>();
			foreach (ScenarioEpisodeSet scenarioSet in scenarioSets)
			{
				global::System.Collections.Generic.List<global::Sekai.MasterEpisodeCharacter> masterEpisodeCharacters = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEpisodeCharacters(storyType, scenarioSet.episodeId);
				if (masterEpisodeCharacters == null)
				{
					continue;
				}
				foreach (MasterEpisodeCharacter item in masterEpisodeCharacters.OrderBy((MasterEpisodeCharacter x) => x.seq))
				{
					characters.Add(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacter2D(item.character2dId));
				}
				list.Add(scenarioSet);
			}
			if (list.Count >= 1)
			{
				foreach (ScenarioEpisodeSet item2 in list)
				{
					scenarioSets.Remove(item2);
				}
			}
			global::System.Collections.Generic.List<global::Sekai.MasterCharacter2D> result;
			if (scenarioSets.Count >= 1)
			{
				global::System.Collections.Generic.List<global::Sekai.ScenarioSceneData> list2 = await GetScenarioData(scenarioSets, scenarioBundleName);
				if (list2 == null)
				{
					result = characters;
					return result;
				}
				foreach (ScenarioSceneData item3 in list2)
				{
					ScenarioCharacterResourceSet[] appearCharacters = item3.AppearCharacters;
					if (appearCharacters == null || appearCharacters.Length < 1)
					{
						continue;
					}
					long num = 0L;
					while (true)
					{
						int character2dId = appearCharacters[(nint)num].Character2dId;
						MasterCharacter2D masterCharacter2D = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacter2D(character2dId);
						if (!(masterCharacter2D.characterType != "game_character") && ExistsTalk(masterCharacter2D, item3))
						{
							characters.Add(masterCharacter2D);
						}
						if (num + 1L >= appearCharacters.Length)
						{
							break;
						}
						num++;
					}
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate(scenarioBundleName, unloadLoadedAssets: true);
			}
			result = (from x in characters.Distinct((MasterCharacter2D x) =>
				{
					if (x == null)
					{
						throw new global::System.NullReferenceException();
					}
					return x.characterId + x.unit;
				})
				orderby x.characterId
				select x).ThenBy((MasterCharacter2D x) =>
			{
				MasterUnitProfile masterUnitProfile = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitProfile(x.unit);
				int? num2;
				if (masterUnitProfile != null)
				{
					int seq = masterUnitProfile.seq;
					num2 = null;
					num2 = seq;
				}
				else
				{
					num2 = null;
				}
				return num2;
			}).ToList();
			return result;
		}

		public static void PlaySpecialStoryEpisode(MasterSpecialStoryEpisode masterSpecialStoryEpisode)
		{
			ScreenManager.Instance.BootArgObject = new HomeBootData(masterSpecialStoryEpisode);
			MenuScreenType currentUIScreenType = ScreenManager.Instance.GetCurrentUIScreenType();
			ScreenManager instance = ScreenManager.Instance;
			if (currentUIScreenType == MenuScreenType.Home)
			{
				instance.RebuildScreen(MenuScreenType.Home, null, isFoward: true, isClearBootDataOnExitCancel: true);
			}
			else
			{
				instance.ChangeUIScreen(MenuScreenType.Home);
			}
		}

		private static bool ExistsTalk(MasterCharacter2D chara, ScenarioSceneData scenarioData)
		{
			ScenarioSnippetTalk[] talkData = scenarioData.TalkData;
			bool flag;
			if (talkData != null)
			{
				if (talkData.Length < 1)
				{
					flag = false;
				}
				else
				{
					long num = 0L;
					int num2 = 0;
					global::System.Func<global::Sekai.ScenarioSnippetTalkCharacter, bool> func2 = default;
					while (true)
					{
						ScenarioSnippetTalk scenarioSnippetTalk = talkData[(nint)num];
						global::System.Func<global::Sekai.ScenarioSnippetTalkCharacter, bool> func = func2;
						ScenarioSnippetTalkCharacter[] talkCharacters = scenarioSnippetTalk.TalkCharacters;
						if (func == null)
						{
							func = (func2 = (ScenarioSnippetTalkCharacter x) =>
							{
								MasterCharacter2D masterCharacter2D = chara;
								return x.Character2dId == masterCharacter2D.id;
							});
						}
						flag = talkCharacters.Any(func);
						if (flag || num2 + 1 >= talkData.Length)
						{
							break;
						}
						num++;
						num2++;
					}
				}
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		public static ScreenLayerScenario PlayScenario(string scenarioAssetBundleName, string voiceAssetBundleName, string scenarioId, global::System.Action onFinished = null, global::System.Action<global::Sekai.UserStoryLogSetting> onStoryEndLog = null, BookMarkService bookMarkService = null, int episodeId = 0, int bookmarkSeaquenceId = 0, global::System.Action onDownloadErrorEvent = null)
		{
			global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "ScenarioUtility.PlayScenario > scenarioAssetBundleName : " + scenarioAssetBundleName + ", voiceAssetBundleName : " + voiceAssetBundleName + ", scenarioId : " + scenarioId);
			ScreenLayerHeader layerComponent = ScreenManager.Instance.GetLayerComponent<ScreenLayerHeader>(MenuScreenType.Header);
			if (layerComponent != null)
			{
				layerComponent.HideScreen();
			}
			ScreenManager.Instance.HideBackground(null, isPlayArea: false);
			ScreenManager.Instance.ActiveArea(isActive: false);
			ScreenManager.Instance.FadeOutLayer(DisplayLayerType.Layer_UI, 0f, 0.2f);
			ScreenManager.Instance.FadeOutLayer(DisplayLayerType.Layer_BG, 0f, 0.2f);
			ScreenManager.Instance.AddScreen(MenuScreenType.Scenario);
			ScreenLayerScenario layerComponent2 = ScreenManager.Instance.GetLayerComponent<ScreenLayerScenario>(MenuScreenType.Scenario);
			layerComponent2.OnDownloadErrorEvent = onDownloadErrorEvent;
			layerComponent2.OnStoryEndLog = onStoryEndLog;
			layerComponent2.SetupScenario(scenarioId, scenarioAssetBundleName, voiceAssetBundleName, bookmarkSeaquenceId, episodeId, bookMarkService);
			layerComponent2.OnScenarioLayerExitingStart = () =>
			{
				OnExitStartScenario(onFinished);
			};
			return layerComponent2;
		}

		private static void OnExitStartScenario(global::System.Action onFinished)
		{
			ScreenLayerHeader layerComponent = ScreenManager.Instance.GetLayerComponent<ScreenLayerHeader>(MenuScreenType.Header);
			if (layerComponent != null)
			{
				layerComponent.ShowScreen();
			}
			ScreenManager.Instance.PlayArea();
			ScreenManager.Instance.FadeInLayer(DisplayLayerType.Layer_UI, 0f, 0.2f);
			ScreenManager.Instance.FadeInLayer(DisplayLayerType.Layer_BG, 0f, 0.2f);
			onFinished?.Invoke();
		}

		public static EpisodeInfo GetEpisodeInfo(StoryType storyType, IMasterStoryEpisode episode, int offSetEpisodeNo = 0)
		{
			EpisodeInfo episodeInfo = new EpisodeInfo();
			episodeInfo.storyType = storyType;
			MasterDataManager instance;
			EventStoryEpisode episodeFromEpisodeNo;
			EpisodeStatus episodeStatus;
			if (storyType != StoryType.archive_event_story)
			{
				if (storyType != StoryType.event_story)
				{
					if (storyType == StoryType.unit_story)
					{
						if (episode == null)
						{
							instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
							throw new global::System.NullReferenceException();
						}
						if (!(episode is MasterUnitStoryEpisode))
						{
							throw new global::System.InvalidCastException();
						}
						MasterUnitStoryEpisode masterUnitStoryEpisode = episode as MasterUnitStoryEpisode;
						MasterUnitStoryEpisodeGroup masterUnitStoryEpisodeGroup = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitStoryEpisodeGroup(masterUnitStoryEpisode.unitStoryEpisodeGroupId);
						string assetbundleName = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitStory(masterUnitStoryEpisodeGroup.unit).chapters[0].assetbundleName;
						MasterUnitStoryEpisode masterUnitStoryEpisode2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitStoryEpisode(((IMasterStoryEpisode)masterUnitStoryEpisode).EpisodeNo + offSetEpisodeNo, masterUnitStoryEpisodeGroup.UnitType, masterUnitStoryEpisodeGroup.UnitEpisodeCategoryType);
						if (masterUnitStoryEpisode2 == null)
						{
							episodeInfo = null;
							return episodeInfo;
						}
						bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUnitEpisodeStatusMap().TryGetValue(masterUnitStoryEpisode2.id, out var value);
						episodeInfo.episodeStatus = value?.Status ?? EpisodeStatus.unreleased;
						episodeInfo.scenarioAssetBundleName = AssetBundleNames.GetUnitStoryScenarioBundleName(assetbundleName);
						episodeInfo.voiceAssetBundleName = AssetBundleNames.GetUnitStoryVoiceBundleName(masterUnitStoryEpisode2.scenarioId);
						episodeInfo.episode = masterUnitStoryEpisode2;
						episodeInfo.scenarioId = masterUnitStoryEpisode2.scenarioId;
					}
					return episodeInfo;
				}
				if (episode != null)
				{
					if (!(episode is EventStoryEpisode))
					{
						throw new global::System.InvalidCastException();
					}
					EventStoryEpisode eventStoryEpisode = episode as EventStoryEpisode;
					MasterEventStory masterEventStory = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventStory(eventStoryEpisode.eventStoryId);
					episodeInfo.scenarioAssetBundleName = AssetBundleNames.GetEventStoryScenarioName(masterEventStory.assetbundleName);
					episodeFromEpisodeNo = masterEventStory.GetEpisodeFromEpisodeNo(eventStoryEpisode.episodeNo + offSetEpisodeNo);
					if (episodeFromEpisodeNo == null)
					{
						episodeInfo = null;
						return episodeInfo;
					}
					UserEventEpisodeStatus userEventEpisodeStatus = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserEventEpisodeStatus(episodeFromEpisodeNo.id);
					if (userEventEpisodeStatus == null)
					{
						episodeStatus = EpisodeStatus.unreleased;
						goto IL_04ee;
					}
					episodeStatus = userEventEpisodeStatus.Status;
					goto IL_04ee;
				}
			}
			else if (episode != null)
			{
				if (!(episode is EventStoryEpisode))
				{
					throw new global::System.InvalidCastException();
				}
				EventStoryEpisode eventStoryEpisode2 = episode as EventStoryEpisode;
				MasterEventStory masterEventStory2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventStory(eventStoryEpisode2.eventStoryId);
				episodeInfo.scenarioAssetBundleName = AssetBundleNames.GetEventStoryScenarioName(masterEventStory2.assetbundleName);
				episodeFromEpisodeNo = masterEventStory2.GetEpisodeFromEpisodeNo(eventStoryEpisode2.episodeNo + offSetEpisodeNo);
				if (episodeFromEpisodeNo == null)
				{
					episodeInfo = null;
					return episodeInfo;
				}
				UserArchiveEventEpisodeStatus archiveEventEpisodeStatusByEpisodeId = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetArchiveEventEpisodeStatusByEpisodeId(episodeFromEpisodeNo.id);
				if (archiveEventEpisodeStatusByEpisodeId == null)
				{
					episodeStatus = EpisodeStatus.unreleased;
					goto IL_04ee;
				}
				episodeStatus = archiveEventEpisodeStatusByEpisodeId.Status;
				goto IL_04ee;
			}
			instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
			throw new global::System.NullReferenceException();
			IL_04ee:
			episodeInfo.episodeStatus = episodeStatus;
			episodeInfo.voiceAssetBundleName = AssetBundleNames.GetEventStoryVoiceBundleName(episodeFromEpisodeNo.scenarioId);
			episodeInfo.episode = episodeFromEpisodeNo;
			episodeInfo.scenarioId = episodeFromEpisodeNo.scenarioId;
			return episodeInfo;
		}

		public static EpisodeInfo GetBookMarkEpisodeInfo(StoryType storyType, UserStoryEpisodeBookmark userStoryEpisodeBookmark)
		{
			EpisodeInfo episodeInfo = new EpisodeInfo();
			episodeInfo.storyType = storyType;
			switch (storyType)
			{
			case StoryType.unit_story:
			{
				MasterUnitStoryEpisode masterUnitStoryEpisode = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitStoryEpisode(userStoryEpisodeBookmark.storyEpisodeId);
				MasterUnitStoryEpisodeGroup masterUnitStoryEpisodeGroup = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitStoryEpisodeGroup(masterUnitStoryEpisode.unitStoryEpisodeGroupId);
				string assetbundleName = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitStory(masterUnitStoryEpisodeGroup.unit).chapters[0].assetbundleName;
				bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUnitEpisodeStatusMap().TryGetValue(masterUnitStoryEpisode.id, out var value);
				episodeInfo.episodeStatus = value?.Status ?? EpisodeStatus.unreleased;
				episodeInfo.scenarioAssetBundleName = AssetBundleNames.GetUnitStoryScenarioBundleName(assetbundleName);
				episodeInfo.voiceAssetBundleName = AssetBundleNames.GetUnitStoryVoiceBundleName(masterUnitStoryEpisode.scenarioId);
				episodeInfo.episode = masterUnitStoryEpisode;
				episodeInfo.scenarioId = masterUnitStoryEpisode.scenarioId;
				break;
			}
			case StoryType.archive_event_story:
			{
				EventStoryEpisode masterEventStoryEpisode = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventStoryEpisode(userStoryEpisodeBookmark.storyEpisodeId);
				episodeInfo.scenarioAssetBundleName = AssetBundleNames.GetEventStoryScenarioName(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventStory(masterEventStoryEpisode.eventStoryId).assetbundleName);
				episodeInfo.episodeStatus = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetArchiveEventEpisodeStatusByEpisodeId(masterEventStoryEpisode.id)?.Status ?? EpisodeStatus.unreleased;
				episodeInfo.voiceAssetBundleName = AssetBundleNames.GetEventStoryVoiceBundleName(masterEventStoryEpisode.scenarioId);
				episodeInfo.episode = masterEventStoryEpisode;
				episodeInfo.scenarioId = masterEventStoryEpisode.scenarioId;
				break;
			}
			}
			return episodeInfo;
		}

		public static bool CheckSameCategory(EpisodeInfo episodeInfo, UnitEpisodeCategoryType categoryType = UnitEpisodeCategoryType.none)
		{
			if (episodeInfo != null)
			{
				if (categoryType == UnitEpisodeCategoryType.none)
				{
					return episodeInfo != null;
				}
				if (episodeInfo.storyType != StoryType.unit_story)
				{
					return episodeInfo != null;
				}
				return (episodeInfo.episode as MasterUnitStoryEpisode).UnitEpisodeCategory == categoryType;
			}
			return episodeInfo != null;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.ScenarioMVAnotherCutAssetBundleNamesCreationResult> CreateScenarioAnotherCutAssetBundleNames(ScenarioSceneData scenarioData)
		{
			MasterEpisodeMusicVideoCostume masterEpisodeMusicVideoCostume = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEpisodeMusicVideoCostume(scenarioData.EpisodeMusicVideoId);
			ScenarioMVAnotherCutAssetBundleNamesCreationResult result;
			if (masterEpisodeMusicVideoCostume != null)
			{
				MasterMusicVocal masterMusicVocal = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicVocal(masterEpisodeMusicVideoCostume.musicVocalId);
				MusicVideoLiveBootData liveBootData = new MusicVideoLiveBootData(vocalId: masterMusicVocal.id, musicId: masterMusicVocal.musicId, episodeMaster: masterEpisodeMusicVideoCostume, fromEnter: MusicVideoFromEnter.None);
				int id = liveBootData.MusicData.Music.id;
				int musicId = id;
				string musicVideoAssetBundleName = AssetBundleNames.GetMusicVideoDataBundleName(id);
				global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
				list.Add(musicVideoAssetBundleName);
				if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.InitBundleListDownloadInfo(list) >= 1)
				{
					global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, $"MusicVideoDataが未ダウンロードなのでダウンロードを実行します > musicId : {musicId}");
					bool isFinishedDownload = false;
					bool isError = false;
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.StartBundleListDownload(list, null, (AssetBundleManager.DownloadInfo _) =>
					{
						isFinishedDownload = true;
					}, (AssetBundleManager.DownloadInfo _) =>
					{
						isFinishedDownload = true;
						isError = true;
					}, 4);
					await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFinishedDownload);
					global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "MusicVideoDataのダウンロード終了 > musicId : " + musicId);
					if (isError)
					{
						global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MusicVideoDataのダウンロードに失敗 : " + musicVideoAssetBundleName);
						result = new ScenarioMVAnotherCutAssetBundleNamesCreationResult(isSucceeded: false, new global::System.Collections.Generic.List<string>());
						return result;
					}
				}
				result = new ScenarioMVAnotherCutAssetBundleNamesCreationResult(isSucceeded: true, BootAssetUtility.GetPreDownloadAssetBundleNameList(liveBootData));
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "シナリオ中MV鑑賞データが存在しません > EpisodeMusicVideoId : " + scenarioData.EpisodeMusicVideoId);
				result = new ScenarioMVAnotherCutAssetBundleNamesCreationResult(isSucceeded: false, new global::System.Collections.Generic.List<string>());
			}
			return result;
		}

		public static global::System.Collections.Generic.List<string> CreateEpisodeMusicVideoPreDownloadAssetBundleNameList(ScenarioSceneData scenarioData)
		{
			MasterEpisodeMusicVideoCostume masterEpisodeMusicVideoCostume = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEpisodeMusicVideoCostume(scenarioData.EpisodeMusicVideoId);
			if (masterEpisodeMusicVideoCostume != null)
			{
				MasterMusicVocal masterMusicVocal = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicVocal(masterEpisodeMusicVideoCostume.musicVocalId);
				return BootAssetUtility.GetPreDownloadAssetBundleNameList(new MusicVideoLiveBootData(vocalId: masterMusicVocal.id, musicId: masterMusicVocal.musicId, episodeMaster: masterEpisodeMusicVideoCostume, fromEnter: MusicVideoFromEnter.None));
			}
			return new global::System.Collections.Generic.List<string>();
		}

		public static bool NeedsDownloadMusicVideo(string scenarioId, string scenarioBundleName)
		{
			AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(scenarioBundleName);
			if (assetBundleLoader.ExistsAsset(scenarioId))
			{
				return !string.IsNullOrEmpty(assetBundleLoader.LoadResource<ScenarioSceneData>(scenarioId).EpisodeMusicVideoId);
			}
			return false;
		}

		public static bool CanPlayNextStory(EpisodeInfo info, StoryType type)
		{
			if (info != null)
			{
				EpisodeStatus episodeStatus = info.episodeStatus;
				int num;
				int num2;
				if (type == StoryType.unit_story)
				{
					IMasterStoryEpisode episode = info.episode;
					MasterUnitStoryEpisode masterUnitStoryEpisode = ((episode == null) ? null : (episode as MasterUnitStoryEpisode));
					if (StoryUtility.IsLimitedTimeReleaseEpisode(episode))
					{
						num = ((episodeStatus != EpisodeStatus.can_not_read) ? 1 : 0) & 1;
						num2 = 1;
					}
					else
					{
						bool flag = ReleaseConditionUtility.IsClear(masterUnitStoryEpisode.releaseConditionId);
						int andReleaseConditionId = masterUnitStoryEpisode.andReleaseConditionId;
						num2 = (((andReleaseConditionId != 0) ? (flag & ReleaseConditionUtility.IsClear(andReleaseConditionId)) : flag) ? 1 : 0);
						num = ((type == StoryType.unit_story) ? (((episodeStatus != EpisodeStatus.can_not_read) ? 1 : 0) & 1) : 0);
					}
				}
				else
				{
					num = ((episodeStatus != EpisodeStatus.can_not_read) ? 1 : 0) & 1;
					num2 = 1;
				}
				return (num2 & num) != 0;
			}
			return false;
		}

		public static bool IsStillBg(string fileName)
		{
			if (global::System.Text.RegularExpressions.Regex.IsMatch(fileName, "bg_s\\d{6}"))
			{
				return true;
			}
			return global::System.Text.RegularExpressions.Regex.IsMatch(fileName, "bg_a0000\\d{2}");
		}
	}
}
