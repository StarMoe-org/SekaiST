using System;
using System.Collections.Generic;
using System.Linq;
using Beebyte.Obfuscator;
using CP;
using Sekai.ApiData;

namespace Sekai
{
	public class ScenarioAssetInfo
	{
		private global::System.Collections.Generic.List<string> downloadFiles;

		private global::System.Collections.Generic.List<string> useAssetBundles;

		private global::System.Collections.Generic.List<string> useSoundBundles;

		private global::System.Collections.Generic.List<string> includeSoundDataBundles;

		private global::System.Collections.Generic.List<string> loadedSoundBundles;

		public global::System.Collections.Generic.List<string> DownloadFiles => downloadFiles;

		public global::System.Collections.Generic.List<string> UseAssetBundles => useAssetBundles;

		public global::System.Collections.Generic.List<string> UseSoundBundles => useSoundBundles;

		public global::System.Collections.Generic.List<string> IncludeSoundDataBundles => includeSoundDataBundles;

		public global::System.Collections.Generic.List<string> LoadedSoundBundles => loadedSoundBundles;

		public ActionSetData ActionSetData { get; set; }

		public ActionSetPlayer ActionSetPlayer { get; set; }

		public void CreateData(ScenarioSceneData scenarioData, ScreenLayerScenario.PlayScenarioType scenarioType)
		{
			downloadFiles = new global::System.Collections.Generic.List<string>();
			useAssetBundles = new global::System.Collections.Generic.List<string>();
			useSoundBundles = new global::System.Collections.Generic.List<string>();
			includeSoundDataBundles = new global::System.Collections.Generic.List<string>();
			loadedSoundBundles = new global::System.Collections.Generic.List<string>();
			EnqueueAssetBundles(scenarioData);
			CreateCharacterDownloadInfo(scenarioData, scenarioType);
		}

		public void AddVoicePackData(string bundleName)
		{
			useSoundBundles.Add(bundleName);
			if (loadedSoundBundles.Contains(bundleName))
			{
				loadedSoundBundles.Remove(bundleName);
			}
		}

		public void AddSePackData(string bundleName)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(bundleName))
			{
				useSoundBundles.Add(bundleName);
			}
		}

		public void AddUniqueScenarioSeData(string scenarioBundleName)
		{
			AddSePackData(AssetBundleNames.GetEventStoryScenarioSeName(scenarioBundleName));
		}

		public void FinalizeData()
		{
			foreach (string useSoundBundle in useSoundBundles)
			{
				downloadFiles.Add(useSoundBundle);
			}
			foreach (string useAssetBundle in useAssetBundles)
			{
				downloadFiles.Add(useAssetBundle);
			}
			foreach (string includeSoundDataBundle in includeSoundDataBundles)
			{
				downloadFiles.Add(includeSoundDataBundle);
			}
		}

		private void CreateCharacterDownloadInfo(ScenarioSceneData scenarioData, ScreenLayerScenario.PlayScenarioType scenarioType)
		{
			ScenarioCharacterResourceSet[] appearCharacters = scenarioData.AppearCharacters;
			if (appearCharacters.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				int character2dId = appearCharacters[(nint)num].Character2dId;
				string text = appearCharacters[(nint)num].CostumeType;
				int character2dId2 = ((character2dId == 0) ? 1 : character2dId);
				if (scenarioType == ScreenLayerScenario.PlayScenarioType.AreaTalk)
				{
					ActionSetDetail actionSetDetail = ActionSetPlayer.Data.Details.Where((ActionSetDetail x) => x.AreaCharacterId == character2dId2).FirstOrDefault();
					if (actionSetDetail != null)
					{
						global::Sekai.ApiData.MasterCostume2d masterCostume2d = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume2d(character2dId2, actionSetDetail.Costume2dGroupId, AreaController.AreaServerTime);
						if (masterCostume2d == null)
						{
							masterCostume2d = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume2d(1, 1, AreaController.AreaServerTime);
						}
						string live2dAssetbundleName = masterCostume2d.live2dAssetbundleName;
						text = ((!string.IsNullOrEmpty(live2dAssetbundleName)) ? live2dAssetbundleName : text);
					}
				}
				string live2DModelName = AssetBundleNames.GetLive2DModelName(text);
				if (!downloadFiles.Contains(live2DModelName))
				{
					downloadFiles.Add(live2DModelName);
				}
				string live2DMotionName = AssetBundleNames.GetLive2DMotionName($"{(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacter2D(character2dId2).assetName)}_motion_base");
				if (!downloadFiles.Contains(live2DMotionName))
				{
					downloadFiles.Add(live2DMotionName);
				}
				if (num + 1L >= appearCharacters.Length)
				{
					break;
				}
				num++;
			}
		}

		private void EnqueueAssetBundles(ScenarioSceneData scenario)
		{
			global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>();
			string[] needBundleNames = scenario.NeedBundleNames;
			if (needBundleNames != null)
			{
				int num = needBundleNames.Length;
				if (num >= 1)
				{
					long num2 = 0L;
					uint num3 = (uint)num;
					while (true)
					{
						if ((uint)num2 >= num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (hashSet == null)
						{
							throw new global::System.NullReferenceException();
						}
						string item = needBundleNames[(nint)num2];
						if (!hashSet.Contains(item))
						{
							useAssetBundles.Add(item);
							bool flag = hashSet.Add(item);
						}
						int num4 = needBundleNames.Length;
						if (num2 + 1L >= num4)
						{
							break;
						}
						num2++;
						num3 = (uint)num4;
					}
				}
			}
			if (!string.IsNullOrEmpty(scenario.FirstBackground))
			{
				string scenarioBackgroundName = AssetBundleNames.GetScenarioBackgroundName(scenario.FirstBackground);
				if (!useAssetBundles.Contains(scenarioBackgroundName))
				{
					useAssetBundles.Add(scenarioBackgroundName);
				}
			}
			ScenarioSnippetSpecialEffect[] specialEffectData = scenario.SpecialEffectData;
			if (specialEffectData != null && specialEffectData.Length >= 1)
			{
				long num5 = 0L;
				int num6 = 0;
				while (true)
				{
					ScenarioSnippetSpecialEffect scenarioSnippetSpecialEffect = specialEffectData[(nint)num5];
					ScenarioSnippetSpecialEffect.SpecialEffectType effectType = scenarioSnippetSpecialEffect.EffectType;
					if (effectType == ScenarioSnippetSpecialEffect.SpecialEffectType.ChangeBackground)
					{
						string scenarioBackgroundName2 = AssetBundleNames.GetScenarioBackgroundName(scenarioSnippetSpecialEffect.StringVal);
						if (!hashSet.Contains(scenarioBackgroundName2))
						{
							useAssetBundles.Add(scenarioBackgroundName2);
							bool flag2 = hashSet.Add(scenarioBackgroundName2);
						}
						effectType = scenarioSnippetSpecialEffect.EffectType;
					}
					if (effectType == ScenarioSnippetSpecialEffect.SpecialEffectType.Movie)
					{
						string scenarioMovieName = AssetBundleNames.GetScenarioMovieName(scenarioSnippetSpecialEffect.StringVal);
						if (!hashSet.Contains(scenarioMovieName))
						{
							useAssetBundles.Add(scenarioMovieName);
							bool flag3 = hashSet.Add(scenarioMovieName);
						}
					}
					if (num6 + 1 >= specialEffectData.Length)
					{
						break;
					}
					num5++;
					num6++;
				}
			}
			hashSet.Clear();
			string[] includeSoundDataBundleNames = scenario.IncludeSoundDataBundleNames;
			if (includeSoundDataBundleNames != null && includeSoundDataBundleNames.Length >= 1)
			{
				long num7 = 0L;
				while (true)
				{
					string item2 = includeSoundDataBundleNames[(nint)num7];
					if (!hashSet.Contains(item2))
					{
						includeSoundDataBundles.Add(item2);
						bool flag4 = hashSet.Add(item2);
					}
					if (num7 + 1L >= includeSoundDataBundleNames.Length)
					{
						break;
					}
					num7++;
				}
			}
			hashSet.Clear();
			if (!string.IsNullOrEmpty(scenario.FirstBgm))
			{
				string scenarioBgmName = AssetBundleNames.GetScenarioBgmName(scenario.FirstBgm.ToLower());
				useSoundBundles.Add(scenarioBgmName);
				bool flag5 = hashSet.Add(scenario.FirstBgm);
			}
			string scenarioSEName = AssetBundleNames.GetScenarioSEName("se_pack00001");
			useSoundBundles.Add(scenarioSEName);
			bool flag6 = hashSet.Add(scenarioSEName);
			string scenarioSEName2 = AssetBundleNames.GetScenarioSEName("se_pack00001_b");
			useSoundBundles.Add(scenarioSEName2);
			bool flag7 = hashSet.Add(scenarioSEName2);
			ScenarioSnippetSound[] soundData = scenario.SoundData;
			if (soundData != null && soundData.Length >= 1)
			{
				long num8 = 0L;
				int num9 = 0;
				while (true)
				{
					ScenarioSnippetSound scenarioSnippetSound = soundData[(nint)num8];
					if (!string.IsNullOrEmpty(scenarioSnippetSound.Bgm) && !hashSet.Contains(scenarioSnippetSound.Bgm))
					{
						string scenarioBgmName2 = AssetBundleNames.GetScenarioBgmName(scenarioSnippetSound.Bgm.ToLower());
						useSoundBundles.Add(scenarioBgmName2);
						bool flag8 = hashSet.Add(scenarioSnippetSound.Bgm);
					}
					if (!string.IsNullOrEmpty(scenarioSnippetSound.SeBundleName) && !hashSet.Contains(scenarioSnippetSound.SeBundleName))
					{
						useSoundBundles.Add(scenarioSnippetSound.SeBundleName);
						bool flag9 = hashSet.Add(scenarioSnippetSound.SeBundleName);
					}
					if (num9 + 1 >= soundData.Length)
					{
						break;
					}
					num8++;
					num9++;
				}
			}
			ScenarioCharacterResourceSet[] appearCharacters = scenario.AppearCharacters;
			int num10 = appearCharacters.Length;
			if (num10 >= 1)
			{
				long num11 = 0L;
				uint num12 = (uint)num10;
				while (true)
				{
					if ((uint)num11 >= num12)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					int character2dId = appearCharacters[(nint)num11].Character2dId;
					MasterCharacter2D masterCharacter2D = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacter2D(character2dId);
					string bundleName;
					if (masterCharacter2D != null && !(masterCharacter2D.characterType == "mob"))
					{
						MasterGameCharacter masterGameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterCharacter2D.characterId);
						if (masterGameCharacter != null)
						{
							if (masterGameCharacter.UnitType == UnitType.piapro)
							{
								string scenarioPartVoiceBundleName = AssetBundleNames.GetScenarioPartVoiceBundleName(string.Format("{0}_{1}", masterCharacter2D.assetName, masterCharacter2D.unit));
								if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(scenarioPartVoiceBundleName) && !hashSet.Contains(scenarioPartVoiceBundleName))
								{
									useSoundBundles.Add(scenarioPartVoiceBundleName);
									bool flag10 = hashSet.Add(scenarioPartVoiceBundleName);
								}
								bundleName = AssetBundleNames.GetPartVoiceAssetName(masterCharacter2D.assetName, masterCharacter2D.unit);
								goto IL_0ae4;
							}
						}
						else if (masterCharacter2D.characterType == "sub_game_character")
						{
							bundleName = AssetBundleNames.GetSubCharacterPartVoiceAssetName(masterCharacter2D.assetName);
							goto IL_0ae4;
						}
					}
					IL_0b77:
					int num13 = appearCharacters.Length;
					if (num11 + 1L >= num13)
					{
						break;
					}
					num11++;
					num12 = (uint)num13;
					continue;
					IL_0ae4:
					string scenarioStartAppPartVoiceBundleName = AssetBundleNames.GetScenarioStartAppPartVoiceBundleName(bundleName);
					if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(scenarioStartAppPartVoiceBundleName) && !hashSet.Contains(scenarioStartAppPartVoiceBundleName))
					{
						useSoundBundles.Add(scenarioStartAppPartVoiceBundleName);
						bool flag11 = hashSet.Add(scenarioStartAppPartVoiceBundleName);
					}
					goto IL_0b77;
				}
			}
			if (!string.IsNullOrEmpty(scenario.EpisodeMusicVideoId))
			{
				MasterEpisodeMusicVideoCostume masterEpisodeMusicVideoCostume = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEpisodeMusicVideoCostume(scenario.EpisodeMusicVideoId);
				if (masterEpisodeMusicVideoCostume != null)
				{
					MasterMusicVocal masterMusicVocal = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicVocal(masterEpisodeMusicVideoCostume.musicVocalId);
					MusicVideoLiveBootData musicVideoLiveBootData = new MusicVideoLiveBootData(vocalId: masterMusicVocal.id, musicId: masterMusicVocal.musicId, episodeMaster: masterEpisodeMusicVideoCostume, fromEnter: MusicVideoFromEnter.None);
					global::System.Collections.Generic.List<string> prePreDownloadAssetBundleNameList = BootAssetUtility.GetPrePreDownloadAssetBundleNameList(musicVideoLiveBootData);
					prePreDownloadAssetBundleNameList.AddRange(BootAssetUtility.GetEpisodeMusicVideoDownloadAssetBundleNameList(musicVideoLiveBootData));
					foreach (string item3 in prePreDownloadAssetBundleNameList)
					{
						if (!hashSet.Contains(item3))
						{
							useAssetBundles.Add(item3);
							bool flag12 = hashSet.Add(item3);
						}
					}
				}
			}
			string[] collection = CreateCharacterIconAssetBundleNames(scenario.TalkData);
			useAssetBundles.AddRange(collection);
			hashSet.Clear();
		}

		private string[] CreateCharacterIconAssetBundleNames(ScenarioSnippetTalk[] scenarioSnippetTalks)
		{
			return (from talkCharacter in (from talkCharacter in scenarioSnippetTalks.SelectMany((ScenarioSnippetTalk talk) => talk.TalkCharacters)
					where talkCharacter.Character2dId != 0
					select talkCharacter).Distinct((ScenarioSnippetTalkCharacter talkCharacter) => talkCharacter.Character2dId)
				select new Character2DModel(talkCharacter.Character2dId) into character2D
				where character2D.IsUseCharacterIconAssetBundle
				select new CharacterIconAtlasAssetBundleInfo(character2D).AtlasAssetBundleName).ToArray();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Clear()
		{
			global::System.Collections.Generic.List<string> list = downloadFiles;
			int count = list.Count;
			list.Clear();
			global::System.Collections.Generic.List<string> list2 = useAssetBundles;
			int count2 = list2.Count;
			list2.Clear();
			global::System.Collections.Generic.List<string> list3 = useSoundBundles;
			int count3 = list3.Count;
			list3.Clear();
			global::System.Collections.Generic.List<string> list4 = includeSoundDataBundles;
			int count4 = list4.Count;
			list4.Clear();
			global::System.Collections.Generic.List<string> list5 = loadedSoundBundles;
			int count5 = list5.Count;
			list5.Clear();
		}
	}
}
