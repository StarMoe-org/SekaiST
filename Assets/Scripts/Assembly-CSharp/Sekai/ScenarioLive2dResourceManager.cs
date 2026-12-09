using System;
using System.Collections.Generic;
using System.Linq;
using Beebyte.Obfuscator;
using CP;
using Sekai.Live2D;
using UnityEngine;

namespace Sekai
{
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class ScenarioLive2dResourceManager : global::UnityEngine.MonoBehaviour
	{
		private int poolSize;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject modelPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform scenarioLayer;

		private global::Sekai.Live2D.ScenarioModelView.AmbientColorType currentAmbientColorType;

		private global::System.Collections.Generic.List<global::Sekai.ScenarioLive2dResourceData> characterPool = new global::System.Collections.Generic.List<global::Sekai.ScenarioLive2dResourceData>();

		private global::System.Collections.Generic.Dictionary<int, string> modelCostumeMap = new global::System.Collections.Generic.Dictionary<int, string>();

		private global::System.Collections.Generic.List<int> cantUnloadCharacter2dIdList = new global::System.Collections.Generic.List<int>();

		private global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, string>, global::Sekai.ScenarioLive2dResourceHistory> live2dModelHistories = new global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, string>, global::Sekai.ScenarioLive2dResourceHistory>();

		public ActionSetPlayer ActionSetPlayer { get; set; }

		public ScreenLayerScenario.PlayScenarioType PlayScenarioType { get; set; }

		public void Initialize()
		{
			InitPoolSize();
			foreach (ScenarioLive2dResourceData item in characterPool)
			{
				item.ScenarioModelView.Destroy(isUnloadAB: true, immediate: true);
			}
			characterPool = new global::System.Collections.Generic.List<global::Sekai.ScenarioLive2dResourceData>();
			modelCostumeMap = new global::System.Collections.Generic.Dictionary<int, string>();
			live2dModelHistories = new global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, string>, global::Sekai.ScenarioLive2dResourceHistory>();
		}

		private void InitPoolSize()
		{
			if ((poolSize = ClientConfig.Scenario.LoadCharacterPoolSize) <= 0)
			{
				poolSize = 10;
				global::UnityEngine.Debug.LogError($"キャラクターのロード上限プールサイズをClientConfigから取得できなかったため{10}に設定しました");
			}
		}

		public void PreLoadCharacters(ScenarioSceneData scenario)
		{
			modelCostumeMap = new global::System.Collections.Generic.Dictionary<int, string>();
			ScenarioCharacterResourceSet[] appearCharacters = scenario.AppearCharacters;
			int num = appearCharacters.Length;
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
				global::System.Collections.Generic.Dictionary<int, string> dictionary = modelCostumeMap;
				if (dictionary == null)
				{
					throw new global::System.NullReferenceException();
				}
				int character2dId = appearCharacters[(nint)num2].Character2dId;
				ScenarioCharacterResourceSet scenarioCharacterResourceSet = appearCharacters[(nint)num2];
				string text = appearCharacters[(nint)num2].CostumeType;
				if (!dictionary.ContainsKey(character2dId))
				{
					if (character2dId == 0)
					{
						scenarioCharacterResourceSet = new ScenarioCharacterResourceSet
						{
							Character2dId = 1,
							CostumeType = text
						};
					}
					if (string.IsNullOrEmpty(text))
					{
						text = scenarioCharacterResourceSet.GetExceptionCostumeKey();
					}
					modelCostumeMap.Add(character2dId, text);
				}
				int num4 = appearCharacters.Length;
				if (num2 + 1L >= num4)
				{
					break;
				}
				num2++;
				num3 = (uint)num4;
			}
		}

		public global::Sekai.Live2D.ScenarioModelView LoadCharacter(int characterId)
		{
			global::Sekai.Live2D.ScenarioModelView scenarioModelView;
			if (characterPool.Any((ScenarioLive2dResourceData data) => data.CharacterId == characterId))
			{
				scenarioModelView = characterPool.First((ScenarioLive2dResourceData data) => data.CharacterId == characterId).ScenarioModelView;
			}
			else
			{
				string text = modelCostumeMap[characterId];
				MasterCharacter2D masterCharacter2D = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacter2D(characterId);
				global::Sekai.Live2D.Live2DModelLoader modelLoader = global::Sekai.Live2D.Live2DManager.Instance.GetModelLoader(text);
				LoadModelFromAB(modelLoader, characterId, text);
				string text2 = masterCharacter2D.id + "motion";
				string assetName = masterCharacter2D.assetName;
				global::Sekai.Live2D.Live2DMotionLoader motionLoader = global::Sekai.Live2D.Live2DManager.Instance.GetMotionLoader(text2);
				LoadMotionModelFromAB(motionLoader, assetName, text2);
				global::Sekai.Live2D.ScenarioModel scenarioModel = global::Sekai.Live2D.Live2DManager.Instance.InstantiateModel<global::Sekai.Live2D.ScenarioModel>(modelLoader);
				scenarioModel.SetupMotionOnDemand(modelLoader, motionLoader);
				int id = masterCharacter2D.id;
				global::System.Collections.Generic.KeyValuePair<int, string> keyValuePair = default;
				keyValuePair = new global::System.Collections.Generic.KeyValuePair<int, string>(id, text);
				global::Sekai.Live2D.ScenarioModelView.ModelEffectType effectType;
				global::System.Collections.Generic.List<global::Sekai.ScenarioLive2dResourceHistoryEffect> scenarioEffects;
				if (live2dModelHistories.ContainsKey(keyValuePair))
				{
					ScenarioLive2dResourceHistory scenarioLive2dResourceHistory = live2dModelHistories[keyValuePair];
					effectType = scenarioLive2dResourceHistory.EffectType;
					scenarioEffects = scenarioLive2dResourceHistory.ScenarioEffects;
					this.RestoreMotionDataFromHistory(scenarioModel, scenarioLive2dResourceHistory);
					bool flag = live2dModelHistories.Remove(keyValuePair);
				}
				else
				{
					effectType = global::Sekai.Live2D.ScenarioModelView.ModelEffectType.None;
					scenarioEffects = null;
				}
				scenarioModelView = LoadLive2dModel(masterCharacter2D).GetComponent<global::Sekai.Live2D.ScenarioModelView>();
				SetUpScenarioModelView(scenarioModelView, masterCharacter2D, text, scenarioModel);
				RestoreModelEffects(scenarioModelView, effectType, scenarioEffects);
				global::System.Collections.Generic.List<global::Sekai.ScenarioLive2dResourceData> list = characterPool;
				if (list.Count >= poolSize)
				{
					RemoveOldOnceFromPool();
					list = characterPool;
				}
				list.Add(new ScenarioLive2dResourceData(characterId, masterCharacter2D.id, scenarioModelView));
			}
			return scenarioModelView;
		}

		private void RestoreModelEffects(global::Sekai.Live2D.ScenarioModelView scenarioModelView, global::Sekai.Live2D.ScenarioModelView.ModelEffectType effectType, global::System.Collections.Generic.List<global::Sekai.ScenarioLive2dResourceHistoryEffect> scenarioEffects)
		{
			if ((uint)(effectType + -5) <= 1u)
			{
				global::Sekai.Live2D.Live2DHologramController live2DHologramController = scenarioModelView.AttachEffect<global::Sekai.Live2D.Live2DHologramController>(effectType);
			}
			if (scenarioEffects == null || scenarioEffects.Count < 1)
			{
				return;
			}
			foreach (ScenarioLive2dResourceHistoryEffect scenarioEffect in scenarioEffects)
			{
				scenarioModelView.AttachModelScenarioEffect(scenarioEffect.AssetBundleName, scenarioEffect.Snippet, scenarioEffect.ScenarioSnippetSpecialEffect);
			}
		}

		private void SetUpScenarioModelView(global::Sekai.Live2D.ScenarioModelView scenarioModelView, MasterCharacter2D character2d, string resourceKey, global::Sekai.Live2D.ScenarioModel model)
		{
			scenarioModelView.SetUp(character2d.id, resourceKey, model);
			scenarioModelView.SetOpacity(0f);
			scenarioModelView.CurrentDisplayStatus = global::Sekai.Live2D.ScenarioModelView.DisplayStatus.NoneAppear;
			scenarioModelView.SetAmbientColor(currentAmbientColorType);
		}

		private global::UnityEngine.GameObject LoadLive2dModel(MasterCharacter2D character2d)
		{
			float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
			global::UnityEngine.GameObject gameObject = global::CP.GameObjectUtility.Instantiate(modelPrefab, scenarioLayer);
			float realtimeSinceStartup2 = global::UnityEngine.Time.realtimeSinceStartup;
			gameObject.name = "Model" + character2d;
			return gameObject;
		}

		private void LoadModelFromAB(global::Sekai.Live2D.Live2DModelLoader modelLoader, int characterId, string resourceKey)
		{
			string assetBundleName;
			if (ScenarioUtility.IsMemoryLeakFixEnabled)
			{
				if (modelLoader.Status == global::Sekai.Live2D.Live2DLoaderStatus.Success)
				{
					return;
				}
				assetBundleName = LoadModelBundleName(characterId, resourceKey);
			}
			else
			{
				assetBundleName = LoadModelBundleName(characterId, resourceKey);
			}
			modelLoader.LoadAssetBundle(assetBundleName);
			if (modelLoader.Status == global::Sekai.Live2D.Live2DLoaderStatus.Error)
			{
				object[] array = new object[1];
				if (resourceKey != null)
				{
					array[0] = resourceKey;
					global::CP.LogUtility.LogError("ModelLoadError:{0}", array);
				}
				else
				{
					array[0] = resourceKey;
					global::CP.LogUtility.LogError("ModelLoadError:{0}", array);
				}
			}
		}

		private void LoadMotionModelFromAB(global::Sekai.Live2D.Live2DMotionLoader motionLoader, string motionAssetName, string motionKey)
		{
			if (ScenarioUtility.IsMemoryLeakFixEnabled && motionLoader.Status == global::Sekai.Live2D.Live2DLoaderStatus.Success)
			{
				return;
			}
			motionLoader.LoadAssetBundleSimple(AssetBundleNames.GetLive2DMotionName($"{motionAssetName}_motion_base"));
			if (motionLoader.Status == global::Sekai.Live2D.Live2DLoaderStatus.Error)
			{
				object[] array = new object[1];
				if (motionKey != null)
				{
					array[0] = motionKey;
					global::CP.LogUtility.LogError("MotionLoadError:{0}", array);
				}
				else
				{
					array[0] = motionKey;
					global::CP.LogUtility.LogError("MotionLoadError:{0}", array);
				}
			}
		}

		private string LoadModelBundleName(int characterId, string resourceKey)
		{
			string bundleName;
			if (PlayScenarioType == ScreenLayerScenario.PlayScenarioType.AreaTalk)
			{
				ActionSetDetail actionSetDetail = ActionSetPlayer.Data.Details.FirstOrDefault((ActionSetDetail actionSetDetail2) => actionSetDetail2.AreaCharacterId == characterId);
				if (actionSetDetail == null)
				{
					bundleName = resourceKey;
				}
				else
				{
					string live2dAssetbundleName = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume2d(characterId, actionSetDetail.Costume2dGroupId, AreaController.AreaServerTime).live2dAssetbundleName;
					bundleName = ((!string.IsNullOrEmpty(live2dAssetbundleName)) ? live2dAssetbundleName : resourceKey);
				}
			}
			else
			{
				bundleName = resourceKey;
			}
			return AssetBundleNames.GetLive2DModelName(bundleName);
		}

		private void RestoreMotionDataFromHistory(global::Sekai.Live2D.ScenarioModel model, ScenarioLive2dResourceHistory history)
		{
			model.ChangeMotionForce(history.MotionName, 1f, 0f);
			if (!string.IsNullOrEmpty(history.FacialMotionName))
			{
				model.ChangeFacial(history.FacialMotionName);
			}
		}

		private void RemoveOldOnceFromPool()
		{
			ScenarioLive2dResourceData scenarioLive2dResourceData = characterPool.First((ScenarioLive2dResourceData resourceData) => resourceData.ScenarioModelView.CurrentDisplayStatus != global::Sekai.Live2D.ScenarioModelView.DisplayStatus.Appear);
			string currentFacialName = scenarioLive2dResourceData.ScenarioModelView.Model.CurrentFacialName;
			string currentMotionName = scenarioLive2dResourceData.ScenarioModelView.Model.CurrentMotionName;
			global::Sekai.Live2D.ScenarioModelView scenarioModelView = scenarioLive2dResourceData.ScenarioModelView;
			ScenarioLive2dResourceHistory value = new ScenarioLive2dResourceHistory(currentFacialName, currentMotionName, scenarioModelView.CurrentEffectType, scenarioModelView.AttachEffects);
			global::Sekai.Live2D.ScenarioModelView scenarioModelView2 = scenarioLive2dResourceData.ScenarioModelView;
			int character2dId = scenarioLive2dResourceData.Character2dId;
			string costumeType = scenarioModelView2.CostumeType;
			global::System.Collections.Generic.KeyValuePair<int, string> keyValuePair = default;
			keyValuePair = new global::System.Collections.Generic.KeyValuePair<int, string>(character2dId, costumeType);
			bool flag = live2dModelHistories.ContainsKey(keyValuePair);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, string>, global::Sekai.ScenarioLive2dResourceHistory> dictionary = live2dModelHistories;
			if (flag)
			{
				dictionary[keyValuePair] = value;
			}
			else
			{
				dictionary.Add(keyValuePair, value);
			}
			Unload(scenarioLive2dResourceData.CharacterId);
		}

		public global::Sekai.Live2D.ScenarioModelView[] GetAllCharacters()
		{
			return characterPool.Select((ScenarioLive2dResourceData data) => data.ScenarioModelView).ToArray();
		}

		public bool IsLoadedCharacterFromAssetBundle(int characterId)
		{
			return modelCostumeMap.ContainsKey(characterId);
		}

		public global::Sekai.Live2D.ScenarioModelView ChangeCostume(int characterId, string key)
		{
			Unload(characterId);
			modelCostumeMap[characterId] = key;
			return LoadCharacter(characterId);
		}

		public void SetupFirstCostume(int characterId, string key)
		{
			modelCostumeMap[characterId] = key;
		}

		public bool IsLoadedAndInstantiateCharacter(int characterId)
		{
			return characterPool.Any((ScenarioLive2dResourceData data) => data.CharacterId == characterId);
		}

		public void UnloadAll()
		{
			foreach (ScenarioLive2dResourceData item in characterPool)
			{
				item.ScenarioModelView.Destroy(isUnloadAB: true, immediate: true);
			}
			global::System.Collections.Generic.List<global::Sekai.ScenarioLive2dResourceData> list = characterPool;
			int count = list.Count;
			list.Clear();
			modelCostumeMap.Clear();
			live2dModelHistories.Clear();
		}

		public void Unload(int characterId)
		{
			ScenarioLive2dResourceData scenarioLive2dResourceData = characterPool.Where((ScenarioLive2dResourceData data) => !cantUnloadCharacter2dIdList.Contains(data.Character2dId)).FirstOrDefault((ScenarioLive2dResourceData data) => data.CharacterId == characterId);
			if (scenarioLive2dResourceData == null)
			{
				return;
			}
			global::Sekai.Live2D.ScenarioModelView scenarioModelView = scenarioLive2dResourceData.ScenarioModelView;
			int character2dId = scenarioLive2dResourceData.Character2dId;
			string costumeType = scenarioModelView.CostumeType;
			global::System.Collections.Generic.KeyValuePair<int, string> keyValuePair = default;
			keyValuePair = new global::System.Collections.Generic.KeyValuePair<int, string>(character2dId, costumeType);
			string currentFacialName = scenarioLive2dResourceData.ScenarioModelView.Model.CurrentFacialName;
			string currentMotionName = scenarioLive2dResourceData.ScenarioModelView.Model.CurrentMotionName;
			global::Sekai.Live2D.ScenarioModelView scenarioModelView2 = scenarioLive2dResourceData.ScenarioModelView;
			ScenarioLive2dResourceHistory value = new ScenarioLive2dResourceHistory(currentFacialName, currentMotionName, scenarioModelView2.CurrentEffectType, scenarioModelView2.AttachEffects);
			bool flag = live2dModelHistories.ContainsKey(keyValuePair);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, string>, global::Sekai.ScenarioLive2dResourceHistory> dictionary = live2dModelHistories;
			if (flag)
			{
				dictionary[keyValuePair] = value;
			}
			else
			{
				dictionary.Add(keyValuePair, value);
			}
			string modelLoaderKey = null;
			int character2dId2 = 0;
			if (ScenarioUtility.IsMemoryLeakFixEnabled)
			{
				modelLoaderKey = scenarioLive2dResourceData.ScenarioModelView.CostumeType;
				character2dId2 = scenarioLive2dResourceData.Character2dId;
			}
			scenarioLive2dResourceData.ScenarioModelView.Destroy(isUnloadAB: true, immediate: true);
			bool flag2 = characterPool.Remove(scenarioLive2dResourceData);
			if (ScenarioUtility.IsMemoryLeakFixEnabled)
			{
				if (!characterPool.Any((ScenarioLive2dResourceData data) => data.ScenarioModelView.CostumeType == modelLoaderKey))
				{
					global::Sekai.Live2D.Live2DManager.Instance.DestroyModelLoader(modelLoaderKey);
				}
				if (!characterPool.Any((ScenarioLive2dResourceData data) => data.Character2dId == character2dId2))
				{
					global::Sekai.Live2D.Live2DManager.Instance.DestroyMotionLoader(character2dId2 + "motion");
				}
			}
		}

		public void SetAmbientColor(global::Sekai.Live2D.ScenarioModelView.AmbientColorType ambientColorType)
		{
			global::System.Collections.Generic.List<global::Sekai.ScenarioLive2dResourceData> list = characterPool;
			currentAmbientColorType = ambientColorType;
			foreach (ScenarioLive2dResourceData item in list)
			{
				global::Sekai.Live2D.ScenarioModelView scenarioModelView = item.ScenarioModelView;
				if (scenarioModelView.CurrentDisplayStatus == global::Sekai.Live2D.ScenarioModelView.DisplayStatus.Appear)
				{
					scenarioModelView.SetAmbientColor(ambientColorType);
				}
			}
		}

		public void AddCantUnloadCharacter2dId(int character2dId)
		{
			cantUnloadCharacter2dIdList.Add(character2dId);
		}

		public void RemoveCantUnloadCharacter2dId(int character2dId)
		{
			cantUnloadCharacter2dIdList.Remove(character2dId);
		}
	}
}
