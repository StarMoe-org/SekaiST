using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.Live;
using Sekai.Live2D;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class ScreenLayerScenario : ScreenLayer
	{
		public enum LoadStatus
		{
			Ready,
			LoadingScenario,
			LoadingScenarioFinish,
			Downloading,
			DownloadError,
			DownloadFinish,
			LoadBundles,
			LoadModels,
			AllFinish,
			Error
		}

		public enum PlayerMode
		{
			Normal,
			Demo
		}

		public enum PlayScenarioType
		{
			Normal,
			AreaTalk,
			LiveTalk,
			LoginStory
		}

		public enum ExitSoundPlayMode
		{
			Normal,
			Stop
		}

		public enum ExitTransitionMode
		{
			Normal,
			SekaiTransition,
			SekaiTransitionManual
		}

		public class ScenarioFileElement
		{
			public string ScenarioId;

			public string BundleName;

			public string FileName;

			public string VoiceBundleName;

			public int StartSequenceId;
		}

		[global::System.SerializableAttribute]
		public class ScenarioFileSimpleElement
		{
			public string ScenarioId;

			public string VoiceBundleName;

			public int StartSequenceId;
		}

		[global::UnityEngine.SerializeField]
		private ScenarioPlayer scenarioPlayer;

		[global::UnityEngine.SerializeField]
		private ScenarioLive2dResourceManager scenarioLive2dResourceManager;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject scenarioRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform backLayer;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform frontLayer;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform uiLayer;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject studioPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Dropdown effectDropDown;

		private global::System.Collections.Generic.List<global::Sekai.ScreenLayerScenario.ScenarioFileElement> scenarioFileList;

		private ScenarioAssetInfo scenarioAssetInfo;

		private int firstViewCharacter;

		private MasterActionSet masterActionSet;

		private global::System.Collections.IEnumerator loadCoroutine;

		private global::System.Collections.IEnumerator waitCoroutine;

		private global::System.Collections.Generic.Dictionary<string, global::Sekai.ScenarioSceneData> scenarioDatas;

		private LoadStatus loadStatus;

		private bool enablePutWorld;

		private string startScenarioId;

		private PlayerMode playMode;

		private PlayScenarioType playScenarioType;

		private int scenarioIndex;

		private string backupBgmName;

		private ScenarioStudio studio;

		private ActionSetPlayer actionSetPlayer;

		public global::System.Action OnStoryEnd;

		public global::System.Action<global::Sekai.UserStoryLogSetting> OnStoryEndLog;

		public bool IsAllSkip => scenarioPlayer.IsAllSkip();

		public global::System.Action OnScenarioLayerExitingStart { get; set; }

		public global::System.Action OnScenarioLayerExited { get; set; }

		public global::System.Action OnScenarioLayerUnloadAll { get; set; }

		public global::System.Action OnStartScenario { get; set; }

		public global::System.Action OnFinishScenario { get; set; }

		public global::System.Action OnDownloadErrorEvent { get; set; }

		public ExitSoundPlayMode ExitSoundPlay { get; set; }

		public ExitTransitionMode ExitTransition { get; set; }

		public bool IsDeleteVoicePack { get; set; }

		public UserStoryEpisodeBookmark UserStoryEpisodeBookmark
		{
			get
			{
				return scenarioPlayer.UserStoryEpisodeBookmark;
			}
			set
			{
				scenarioPlayer.UserStoryEpisodeBookmark = value;
			}
		}

		public PlayerMode PlayMode => playMode;

		protected override void Awake()
		{
			base.Awake();
			scenarioFileList = new global::System.Collections.Generic.List<global::Sekai.ScreenLayerScenario.ScenarioFileElement>();
			scenarioAssetInfo = new ScenarioAssetInfo();
			scenarioDatas = new global::System.Collections.Generic.Dictionary<string, global::Sekai.ScenarioSceneData>();
			scenarioIndex = 0;
			if (studio == null)
			{
				studio = global::CP.GameObjectUtility.Instantiate(studioPrefab, null).GetComponent<ScenarioStudio>();
				studio.name = "ScenarioStudio";
				studio.Disable();
			}
			scenarioLive2dResourceManager.Initialize();
			scenarioPlayer.ScenarioLive2dResourceManager = scenarioLive2dResourceManager;
			scenarioPlayer.SetReferenceStudio(studio);
		}

		protected override void OnBoot(BootArgBase bootArg)
		{
			OnDownloadErrorEvent = null;
			ScreenManager.Instance.DisableTapScreen(this, DisplayLayerType.Layer_UI);
			global::System.Collections.Generic.List<global::Sekai.ScreenLayerScenario.ScenarioFileElement> list = scenarioFileList;
			int count = list.Count;
			list.Clear();
			scenarioDatas.Clear();
			enablePutWorld = false;
			ExitSoundPlay = ExitSoundPlayMode.Normal;
			if (ScreenManager.Instance.IsActiveScreen(MenuScreenType.Header))
			{
				ScreenLayerHeader layerComponent = ScreenManager.Instance.GetLayerComponent<ScreenLayerHeader>(MenuScreenType.Header);
				if (layerComponent != null)
				{
					layerComponent.HideScreen();
				}
			}
			scenarioPlayer.UseConsecutivePlayButton(enable: false);
			scenarioPlayer.EnabledBookMarkButton(enabled: false);
			ScreenBootDone();
		}

		public void SetupAreaScenario(ActionSetPlayer actionSetPlayer, int actionSetId, string scenarioId)
		{
			startScenarioId = scenarioId;
			playMode = PlayerMode.Normal;
			playScenarioType = PlayScenarioType.AreaTalk;
			try
			{
				this.scenarioPlayer.OnStoryEnd = OnStoryEnd;
				this.scenarioPlayer.PlayScenarioType = playScenarioType;
				this.scenarioPlayer.ActionSetPlayer = actionSetPlayer;
				ScenarioPlayer scenarioPlayer = this.scenarioPlayer;
				scenarioPlayer.OverwriteBackgroundName = (scenarioPlayer.OverwriteBackgroundFileName = string.Empty);
				this.actionSetPlayer = actionSetPlayer;
				masterActionSet = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterActionSet(actionSetId);
				string text = string.Empty;
				if (OutGameController.Instance.LocalSettings.IsAdditionalVoice)
				{
					text = AssetBundleNames.GetActionSetScenarioVoiceName(scenarioId);
				}
				ScenarioFileElement scenarioFileElement = new ScenarioFileElement();
				scenarioFileElement.ScenarioId = scenarioId;
				scenarioFileElement.FileName = scenarioId;
				scenarioFileElement.BundleName = AssetBundleNames.GetActionSetScenarioName(actionSetId);
				scenarioFileElement.VoiceBundleName = text;
				scenarioFileList.Add(scenarioFileElement);
				this.scenarioPlayer.IsPlayVoice = !string.IsNullOrEmpty(text);
				this.scenarioPlayer.AttachBgCover(0f);
				this.scenarioPlayer.HideBackground();
				this.scenarioPlayer.SetupOutSideFill(isShow: false);
				SetupCommonParamators();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void SetupArchiveAreaScenario(ActionSetData actionSetData, int actionSetId, string scenarioId, string backgroundABName, string backgroundFileName)
		{
			startScenarioId = scenarioId;
			playMode = PlayerMode.Normal;
			playScenarioType = PlayScenarioType.AreaTalk;
			try
			{
				scenarioPlayer.OnStoryEnd = OnStoryEnd;
				scenarioPlayer.PlayScenarioType = playScenarioType;
				scenarioPlayer.OverwriteBackgroundName = backgroundABName;
				scenarioPlayer.OverwriteBackgroundFileName = backgroundFileName;
				ActionSetPlayer actionSetPlayer = new ActionSetPlayer();
				actionSetPlayer.Data = actionSetData;
				scenarioPlayer.ActionSetPlayer = actionSetPlayer;
				this.actionSetPlayer = actionSetPlayer;
				masterActionSet = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterActionSet(actionSetId);
				string text = string.Empty;
				if (OutGameController.Instance.LocalSettings.IsAdditionalVoice)
				{
					text = AssetBundleNames.GetActionSetScenarioVoiceName(scenarioId);
				}
				ScenarioFileElement scenarioFileElement = new ScenarioFileElement();
				scenarioFileElement.ScenarioId = scenarioId;
				scenarioFileElement.FileName = scenarioId;
				scenarioFileElement.BundleName = AssetBundleNames.GetActionSetScenarioName(actionSetId);
				scenarioFileElement.VoiceBundleName = text;
				scenarioFileList.Add(scenarioFileElement);
				scenarioPlayer.IsPlayVoice = !string.IsNullOrEmpty(text);
				scenarioPlayer.AttachBgCover(0f);
				scenarioPlayer.HideBackground();
				scenarioPlayer.SetupOutSideFill(isShow: true);
				SetupCommonParamators();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		/// <summary>ReSekai: story data made in code (a .msk story); the loader takes it instead of downloading.</summary>
		public void ReSekaiAddScenarioData(ScenarioSceneData data)
		{
			scenarioDatas[data.ScenarioId] = data;
		}

		public void SetupScenario(string scenarioId, string bundleName, string voiceBundleName, int bookmarkSeaquenceId = 0, int episodeId = 0, BookMarkService bookMarkService = null)
		{
			startScenarioId = scenarioId;
			playMode = PlayerMode.Normal;
			playScenarioType = PlayScenarioType.Normal;
			this.scenarioPlayer.OnStoryEnd = OnStoryEnd;
			this.scenarioPlayer.OnStoryEndLog = OnStoryEndLog;
			this.scenarioPlayer.PlayScenarioType = playScenarioType;
			ScenarioPlayer scenarioPlayer = this.scenarioPlayer;
			scenarioPlayer.OverwriteBackgroundName = (scenarioPlayer.OverwriteBackgroundFileName = string.Empty);
			ScenarioFileElement scenarioFileElement = new ScenarioFileElement();
			global::System.Collections.Generic.List<global::Sekai.ScreenLayerScenario.ScenarioFileElement> list = scenarioFileList;
			scenarioFileElement.ScenarioId = scenarioId;
			scenarioFileElement.FileName = scenarioId;
			scenarioFileElement.BundleName = bundleName;
			scenarioFileElement.VoiceBundleName = voiceBundleName;
			scenarioFileElement.StartSequenceId = bookmarkSeaquenceId;
			list.Add(scenarioFileElement);
			this.scenarioPlayer.IsPlayVoice = !string.IsNullOrEmpty(voiceBundleName);
			this.scenarioPlayer.AttachBgCover(0f, ColorUtility.BLACK_ALPHA_1);
			this.scenarioPlayer.HideBackground();
			this.scenarioPlayer.SetupOutSideFill(isShow: true);
			this.scenarioPlayer.SetBookMarkService(bookMarkService);
			this.scenarioPlayer.EpisodeId = episodeId;
			SetupCommonParamators();
		}

		public void SetupScenario(MasterSpecialStoryEpisode masterSpecialStoryEpisode)
		{
			MasterSpecialStoryEpisode masterSpecialStoryEpisode2 = masterSpecialStoryEpisode;
			SetupScenario(masterSpecialStoryEpisode2.scenarioId, AssetBundleNames.GetSpecialStoryScenarioBundleName(masterSpecialStoryEpisode2.assetbundleName), AssetBundleNames.GetSpecialStoryVoiceBundleName(masterSpecialStoryEpisode.scenarioId));
			ExitSoundPlay = ExitSoundPlayMode.Stop;
			IsDeleteVoicePack = false;
			MasterSpecialStoryEpisode masterSpecialStoryEpisode3 = masterSpecialStoryEpisode;
			scenarioPlayer.IsMovieSkipEnable = masterSpecialStoryEpisode3.isAbleSkip;
		}

		public void SetupLiveTalkScenario(string scenarioId, string bundleName, string voiceBundleName, string overwriteBackgroundName)
		{
			ScenarioPlayer scenarioPlayer = this.scenarioPlayer;
			playMode = PlayerMode.Normal;
			playScenarioType = PlayScenarioType.LiveTalk;
			scenarioPlayer.PlayScenarioType = PlayScenarioType.LiveTalk;
			startScenarioId = scenarioId;
			ScenarioFileElement scenarioFileElement = new ScenarioFileElement();
			global::System.Collections.Generic.List<global::Sekai.ScreenLayerScenario.ScenarioFileElement> list = scenarioFileList;
			scenarioFileElement.ScenarioId = scenarioId;
			scenarioFileElement.FileName = scenarioId;
			scenarioFileElement.BundleName = bundleName;
			scenarioFileElement.VoiceBundleName = voiceBundleName;
			list.Add(scenarioFileElement);
			this.scenarioPlayer.IsPlayVoice = !string.IsNullOrEmpty(voiceBundleName);
			this.scenarioPlayer.OverwriteBackgroundName = overwriteBackgroundName;
			this.scenarioPlayer.AttachBgCover(0f, ColorUtility.BLACK_ALPHA_1);
			this.scenarioPlayer.HideBackground();
			this.scenarioPlayer.SetupOutSideFill(isShow: true);
			SetupCommonParamators();
		}

		public void SetupScenarioDemo(global::System.Collections.Generic.List<global::Sekai.ScreenLayerScenario.ScenarioFileSimpleElement> scenarioElementList, int startIndex)
		{
			ScenarioPlayer scenarioPlayer = this.scenarioPlayer;
			playMode = PlayerMode.Demo;
			playScenarioType = PlayScenarioType.Normal;
			scenarioPlayer.PlayScenarioType = PlayScenarioType.Normal;
			ScenarioPlayer scenarioPlayer2 = this.scenarioPlayer;
			scenarioPlayer2.OverwriteBackgroundName = (scenarioPlayer2.OverwriteBackgroundFileName = string.Empty);
			scenarioIndex = startIndex;
			startScenarioId = scenarioElementList[startIndex].ScenarioId;
			ScenarioPlayer scenarioPlayer3 = this.scenarioPlayer;
			scenarioPlayer3.IsPlayVoice = false;
			scenarioPlayer3.DebugRefreshScenarioData();
			global::System.Collections.Generic.List<global::Sekai.ScreenLayerScenario.ScenarioFileElement> list = scenarioFileList;
			int count = list.Count;
			list.Clear();
			foreach (ScenarioFileSimpleElement scenarioElement in scenarioElementList)
			{
				ScenarioFileElement scenarioFileElement = new ScenarioFileElement();
				scenarioFileElement.ScenarioId = scenarioElement.ScenarioId;
				scenarioFileElement.FileName = scenarioElement.ScenarioId;
				scenarioFileElement.BundleName = string.Empty;
				scenarioFileElement.VoiceBundleName = scenarioElement.VoiceBundleName;
				int startSequenceId = scenarioElement.StartSequenceId;
				string voiceBundleName = scenarioFileElement.VoiceBundleName;
				scenarioFileElement.StartSequenceId = startSequenceId;
				if (!string.IsNullOrEmpty(voiceBundleName))
				{
					this.scenarioPlayer.IsPlayVoice = true;
				}
				scenarioFileList.Add(scenarioFileElement);
			}
			this.scenarioPlayer.AttachBgCover(0f, ColorUtility.BLACK_ALPHA_1);
			this.scenarioPlayer.HideBackground();
			this.scenarioPlayer.SetupOutSideFill(isShow: true);
			SetupCommonParamators();
		}

		private void SetupCommonParamators()
		{
			scenarioPlayer.FirstCoverColor = ColorUtility.BLACK_ALPHA_1;
			ExitTransition = ExitTransitionMode.Normal;
			IsDeleteVoicePack = false;
			OnScenarioLayerExitingStart = null;
			OnScenarioLayerExited = null;
			OnScenarioLayerUnloadAll = null;
			OnStartScenario = null;
			OnFinishScenario = null;
			OnStoryEnd = null;
		}

		public void SetFirstCoverColor(global::UnityEngine.Color color)
		{
			scenarioPlayer.FirstCoverColor = color;
		}

		public void SetMovieSkipEnable(bool movieSkipEnableFlag)
		{
			scenarioPlayer.IsMovieSkipEnable = movieSkipEnableFlag;
		}

		public void ClearStoryEndLogCallback()
		{
			if (scenarioPlayer != null)
			{
				scenarioPlayer.OnStoryEndLog = null;
			}
		}

		protected override void OnInitComponent()
		{
			studio.Enable();
			studio.AttachObject(scenarioRoot);
			global::CP.SystemUtility.StopCoroutine(this, waitCoroutine);
			global::CP.SystemUtility.StopCoroutine(this, loadCoroutine);
			loadStatus = LoadStatus.Ready;
			backupBgmName = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetCurrentBGMName();
			loadCoroutine = LoadScenarioSceneDataAsync();
			global::UnityEngine.Coroutine coroutine = StartCoroutine(loadCoroutine);
			ScreenManager instance = ScreenManager.Instance;
			global::System.Delegate obj = global::System.Delegate.Combine(instance.OnExecuteBackKeyProcess, new global::System.Action(scenarioPlayer.OnExecuteBackKeyProcess));
			if (obj is not null)
			{
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
				instance.OnExecuteBackKeyProcess = obj as global::System.Action;
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				instance.OnExecuteBackKeyProcess = null;
			}
			InvitationUtility.CancelNoticeView();
		}

		public void UseConsecutivePlayButton(bool enable)
		{
			scenarioPlayer.UseConsecutivePlayButton(enable);
		}

		public void EnabledBookMarkButton(bool enabled)
		{
			scenarioPlayer.EnabledBookMarkButton(enabled);
		}

		public int GetBookmarkSequenceId()
		{
			return scenarioPlayer.BookmarkSequenceId;
		}

		public bool GetIsPlayVoice()
		{
			return scenarioPlayer.IsPlayVoice;
		}

		private void StopAsyncMethods()
		{
			global::CP.SystemUtility.StopCoroutine(this, waitCoroutine);
			global::CP.SystemUtility.StopCoroutine(this, loadCoroutine);
		}

		private void Play()
		{
			SetupClearFlags();
			SetupUICamera();
			scenarioPlayer.Play(OnFinishPlayScenario);
			global::System.Action action = OnStartScenario;
			loadStatus = LoadStatus.AllFinish;
			action?.Invoke();
		}

		private void PlayUntil()
		{
			SetupClearFlags();
			SetupUICamera();
			int startSequenceId = scenarioFileList[scenarioIndex].StartSequenceId;
			scenarioPlayer.PlayUntil(startSequenceId, OnFinishPlayScenario);
			global::System.Action action = OnStartScenario;
			loadStatus = LoadStatus.AllFinish;
			action?.Invoke();
		}

		private void SetupUICamera()
		{
			ScreenLayerTouchEffect layerComponent = ScreenManager.Instance.GetLayerComponent<ScreenLayerTouchEffect>(MenuScreenType.TouchEffect);
			if (layerComponent != null)
			{
				layerComponent.SetEffectLayer();
				ScreenManager.Instance.AddEffectOverlayLayer();
			}
		}

		private void SetupClearFlags()
		{
			studio.StudioCamera.Camera.clearFlags = ((playScenarioType == PlayScenarioType.AreaTalk) ? global::UnityEngine.CameraClearFlags.Depth : global::UnityEngine.CameraClearFlags.Color);
		}

		public async global::Cysharp.Threading.Tasks.UniTask ForceFinishAsync()
		{
			while (true)
			{
				switch (loadStatus)
				{
				case LoadStatus.Error:
					return;
				default:
					await global::Cysharp.Threading.Tasks.UniTask.Yield();
					break;
				case LoadStatus.AllFinish:
					if (scenarioPlayer.IsPlaying)
					{
						scenarioPlayer.ExecuteAllSkip();
					}
					return;
				}
			}
		}

		private void OnFinishPlayScenario()
		{
			studio.StudioCamera.Camera.clearFlags = global::UnityEngine.CameraClearFlags.Depth;
			OnFinishScenario?.Invoke();
			ScreenManager.Instance.RemoveEffectOverlayLayer();
			ScreenLayerTouchEffect layerComponent = ScreenManager.Instance.GetLayerComponent<ScreenLayerTouchEffect>(MenuScreenType.TouchEffect);
			if (layerComponent != null)
			{
				layerComponent.SetDefaultLayer();
			}
			if (playMode == PlayerMode.Normal)
			{
				FinishScreen();
			}
		}

		private void OnFinishLoadScenario(AssetManager.BundleElement element)
		{
			if (element.LoadStatus == AssetManager.BundleElementLoadStatus.Success)
			{
				ScenarioFileElement scenarioFileElement = scenarioFileList.Where((ScenarioFileElement x) =>
				{
					AssetManager.BundleElement bundleElement2 = element;
					if (x.BundleName == bundleElement2.BundleName)
					{
						AssetManager.BundleElement bundleElement3 = element;
						return x.FileName == bundleElement3.FileName;
					}
					return false;
				}).FirstOrDefault();
				AssetManager.BundleElement bundleElement = element;
				global::System.Collections.Generic.Dictionary<string, global::Sekai.ScenarioSceneData> dictionary = scenarioDatas;
				UnityEngine.Object loadedResource = bundleElement.LoadedResource;
				dictionary.Add(scenarioFileElement.ScenarioId, (loadedResource is null) ? null : (loadedResource as ScenarioSceneData));
			}
			else
			{
				loadStatus = LoadStatus.Error;
			}
		}

		private global::System.Collections.IEnumerator LoadScenarioSceneDataAsync()
		{
			global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "[LoadScenarioSceneDataAsync] start");
			global::System.Collections.Generic.List<global::Sekai.ScreenLayerScenario.ScenarioFileElement> list = scenarioFileList;
			if (list.Count >= 1)
			{
				this.loadStatus = LoadStatus.LoadingScenario;
				foreach (ScenarioFileElement item in list)
				{
					if (!scenarioDatas.ContainsKey(item.ScenarioId))
					{
						if (string.IsNullOrEmpty(item.BundleName))
						{
							ScenarioSceneData value = global::UnityEngine.Resources.Load<ScenarioSceneData>("Scenario/ScenarioData/" + item.ScenarioId);
							scenarioDatas.Add(item.ScenarioId, value);
						}
						else
						{
							global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAndDownload(item.BundleName, item.FileName, doCache: false, showDLIndicator: true, OnFinishLoadScenario);
						}
					}
				}
				yield return StartCoroutine(global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.WaitForAllLoadBundleElementFinished());
			}
			else
			{
				this.loadStatus = LoadStatus.Error;
			}
			LoadStatus loadStatus = this.loadStatus;
			object[] args = global::System.Array.Empty<object>();
			if (loadStatus == LoadStatus.Error)
			{
				global::CP.LogUtility.LogError("[LoadEventDataAsync]シナリオデータロードエラー", args);
				ShowResourceErrorDialog();
				yield break;
			}
			global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "[LoadScenarioSceneDataAsync] download finish : scenario", args);
			ScenarioSceneData useScenario = scenarioDatas[startScenarioId];
			this.scenarioPlayer.AttachSceneData(useScenario);
			bool isFinish = true;
			if (!string.IsNullOrEmpty(useScenario.EpisodeMusicVideoId))
			{
				ScenarioMVAnotherCutAssetBundleNamesCreationResult creationResult = new ScenarioMVAnotherCutAssetBundleNamesCreationResult(isSucceeded: false, new global::System.Collections.Generic.List<string>());
				yield return ScenarioUtility.CreateScenarioAnotherCutAssetBundleNames(useScenario).ContinueWith((ScenarioMVAnotherCutAssetBundleNamesCreationResult result) =>
				{
					creationResult = result;
					return result;
				}).ToCoroutine();
				if (!((ScenarioMVAnotherCutAssetBundleNamesCreationResult)creationResult).IsSucceeded)
				{
					ShowDownloadFailedDialog(() =>
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
					});
					yield break;
				}
				if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.InitBundleListDownloadInfo(((ScenarioMVAnotherCutAssetBundleNamesCreationResult)creationResult).AssetBundleNames) >= 1)
				{
					isFinish = false;
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.StartBundleListDownload(((ScenarioMVAnotherCutAssetBundleNamesCreationResult)creationResult).AssetBundleNames, null, onFinish, null, 4);
				}
			}
			while (!isFinish)
			{
				yield return null;
			}
			global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "[LoadScenarioSceneDataAsync] download finish : mv");
			this.scenarioPlayer.PreloadLive2dModels(useScenario);
			PlayScenarioType playScenarioType = this.playScenarioType;
			ScenarioAssetInfo scenarioAssetInfo = this.scenarioAssetInfo;
			if (playScenarioType == PlayScenarioType.AreaTalk)
			{
				scenarioAssetInfo.ActionSetPlayer = actionSetPlayer;
			}
			else
			{
				scenarioAssetInfo.ActionSetPlayer = null;
			}
			this.scenarioAssetInfo.CreateData(useScenario, this.playScenarioType);
			if (!string.IsNullOrEmpty(this.scenarioPlayer.OverwriteBackgroundName))
			{
				ScenarioAssetInfo scenarioAssetInfo2 = this.scenarioAssetInfo;
				ScenarioPlayer scenarioPlayer = this.scenarioPlayer;
				scenarioAssetInfo2.UseAssetBundles.Add(scenarioPlayer.OverwriteBackgroundName);
			}
			foreach (ScenarioFileElement scenarioFile in scenarioFileList)
			{
				this.scenarioAssetInfo.AddUniqueScenarioSeData(scenarioFile.BundleName);
			}
			if (this.scenarioPlayer.IsPlayVoice)
			{
				foreach (ScenarioFileElement scenarioFile2 in scenarioFileList)
				{
					this.scenarioAssetInfo.AddVoicePackData(scenarioFile2.VoiceBundleName);
				}
				// ReSekai: a .msk story takes its lines from many stories' voice bundles.
				global::Sekai.STPlayer.Msk.MskSession msk = global::Sekai.STPlayer.Msk.MskSession.Current;
				if (msk != null && msk.ScenarioId == startScenarioId)
				{
					foreach (string bundle in msk.VoiceBundles)
					{
						if (!this.scenarioAssetInfo.UseSoundBundles.Contains(bundle)) this.scenarioAssetInfo.AddVoicePackData(bundle);
					}
				}
			}
			this.scenarioAssetInfo.FinalizeData();
			global::System.Collections.Generic.List<string> bgMovieBundleNames = new global::System.Collections.Generic.List<string>();
			this.loadStatus = LoadStatus.Downloading;
			int num = global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.InitBundleListDownloadInfo(this.scenarioAssetInfo.DownloadFiles);
			int needDownloadCount = num;
			global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, $"[LoadScenarioSceneDataAsync] download start : other, count = {num}");
			if (needDownloadCount >= 1)
			{
				yield return StartCoroutine(DownloadFileListWithLoadingScreen(this.scenarioAssetInfo.DownloadFiles));
				global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "[LoadScenarioSceneDataAsync] download finish : other");
				if (this.loadStatus == LoadStatus.DownloadError)
				{
					yield break;
				}
			}
			yield return StartCoroutine(CollectBackgroundMovieBundleNames(useScenario, bgMovieBundleNames));
			int bgMovieDownloadCount;
			bool isBgMovieFinish;
			if (bgMovieBundleNames.Count > 0)
			{
				int num2 = global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.InitBundleListDownloadInfo(bgMovieBundleNames);
				bgMovieDownloadCount = num2;
				if (num2 >= 1)
				{
					if (needDownloadCount >= 1)
					{
						isBgMovieFinish = false;
						global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.StartBundleListDownload(bgMovieBundleNames, null, onBgMovieFinish, OnDownloadError, 4);
						while (!isBgMovieFinish && this.loadStatus != LoadStatus.DownloadError)
						{
							yield return null;
						}
					}
					else
					{
						yield return StartCoroutine(DownloadFileListWithLoadingScreen(bgMovieBundleNames));
					}
					if (this.loadStatus == LoadStatus.DownloadError)
					{
						yield break;
					}
					global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "[LoadScenarioSceneDataAsync] download finish : background movie");
				}
			}
			else
			{
				bgMovieDownloadCount = 0;
			}
			if (needDownloadCount > 0 || bgMovieDownloadCount >= 1)
			{
				ScreenManager.Instance.FadeOut(0f, 0.5f);
				yield return new global::UnityEngine.WaitForSeconds(0.5f);
				ScreenManager.Instance.SetScreenCoverDirect(ColorUtility.BLACK_ALPHA_1);
				yield return null;
				ScreenManager.Instance.ReleaseLoadingScreen(this);
				ScreenManager.Instance.FadeIn(0f, 0.5f);
			}
			global::UnityEngine.Screen.sleepTimeout = -1;
			ScenarioAssetInfo scenarioAssetInfo3 = this.scenarioAssetInfo;
			this.loadStatus = LoadStatus.LoadBundles;
			global::System.Collections.Generic.List<string> useSoundBundles = scenarioAssetInfo3.UseSoundBundles;
			if (useSoundBundles.Count >= 1)
			{
				foreach (string item2 in useSoundBundles)
				{
					if (!this.scenarioAssetInfo.LoadedSoundBundles.Contains(item2))
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle(item2, unloadAssetLoader: false);
						this.scenarioAssetInfo.LoadedSoundBundles.Add(item2);
					}
				}
			}
			foreach (string includeSoundDataBundle in this.scenarioAssetInfo.IncludeSoundDataBundles)
			{
				AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(includeSoundDataBundle);
				if (assetBundleLoader != null && assetBundleLoader.ExistsAsset("SoundBundleBuildData") && !this.scenarioAssetInfo.LoadedSoundBundles.Contains(includeSoundDataBundle))
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle(includeSoundDataBundle, unloadAssetLoader: false);
					this.scenarioAssetInfo.LoadedSoundBundles.Add(includeSoundDataBundle);
				}
			}
			yield return StartCoroutine(global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.WaitForLoadSoundBundle());
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.UnlockWorkingNameForce();
			global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "[LoadScenarioSceneDataAsync] load finish : sound");
			yield return StartCoroutine(this.scenarioPlayer.LoadMovie(bgMovieBundleNames));
			global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "[LoadScenarioSceneDataAsync] load finish : movie");
			loadCoroutine = null;
			if (scenarioFileList[scenarioIndex].StartSequenceId > 0)
			{
				PlayUntil();
			}
			else
			{
				this.scenarioPlayer.CreateFirstLayout(Play);
			}
			void onBgMovieFinish(AssetBundleManager.DownloadInfo _)
			{
				isBgMovieFinish = true;
			}
			void onFinish(AssetBundleManager.DownloadInfo _)
			{
				isFinish = true;
			}
		}

		private void ShowDownloadFailedDialog(global::System.Action onClickOK)
		{
			Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "MSG_DOWNLOAD_ERROR", "WORD_OK", onClickOK);
		}

		private void OnDownloadFinished(AssetBundleManager.DownloadInfo downloadInfo)
		{
			if (downloadInfo.ResultCode == AssetBundleManager.DownloadResultCode.Success)
			{
				loadStatus = LoadStatus.DownloadFinish;
			}
		}

		private void OnDownloadError(AssetBundleManager.DownloadInfo downloadInfo)
		{
			ShowDownloadErrorDialogRetry(downloadInfo);
		}

		private global::System.Collections.IEnumerator DownloadFileListWithLoadingScreen(global::System.Collections.Generic.List<string> downloadFiles)
		{
			loadStatus = LoadStatus.Downloading;
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.StartBundleListDownload(downloadFiles, null, OnDownloadFinished, OnDownloadError, 4);
			while (loadStatus == LoadStatus.Downloading)
			{
				yield return null;
			}
		}

		private global::System.Collections.IEnumerator CollectBackgroundMovieBundleNames(ScenarioSceneData scenario, global::System.Collections.Generic.List<string> movieBundleNames)
		{
			ScreenLayerScenario screenLayerScenario = this;
			global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>();
			if (!string.IsNullOrEmpty(scenario.FirstBackground))
			{
				hashSet.Add(AssetBundleNames.GetScenarioBackgroundName(scenario.FirstBackground));
			}
			ScenarioSnippetSpecialEffect[] specialEffectData = scenario.SpecialEffectData;
			if (specialEffectData != null && specialEffectData.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					ScenarioSnippetSpecialEffect scenarioSnippetSpecialEffect = specialEffectData[(nint)num];
					if (scenarioSnippetSpecialEffect.EffectType == ScenarioSnippetSpecialEffect.SpecialEffectType.ChangeBackground && !string.IsNullOrEmpty(scenarioSnippetSpecialEffect.StringVal))
					{
						hashSet.Add(AssetBundleNames.GetScenarioBackgroundName(scenarioSnippetSpecialEffect.StringVal));
					}
					if (num2 + 1 >= specialEffectData.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			if (!string.IsNullOrEmpty(screenLayerScenario.scenarioPlayer.OverwriteBackgroundName))
			{
				hashSet.Add(screenLayerScenario.scenarioPlayer.OverwriteBackgroundName);
			}
			global::System.Collections.Generic.HashSet<string> uniqueMovieBundleNames = new global::System.Collections.Generic.HashSet<string>();
			global::System.Collections.Generic.HashSet<string>.Enumerator enumerator = hashSet.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string backgroundBundleName = ((global::System.Collections.Generic.HashSet<string>.Enumerator)enumerator).Current;
					AssetBundleLoader loader = null;
					bool isLoaded = false;
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(backgroundBundleName, (AssetBundleLoader l) =>
					{
						loader = l;
						isLoaded = true;
					});
					yield return new global::UnityEngine.WaitUntil(() => isLoaded);
					AssetBundleLoader assetBundleLoader = loader;
					if (assetBundleLoader != null && assetBundleLoader.ExistsAsset("ScenarioBGData.asset"))
					{
						ScenarioBackgroundBuildData scenarioBackgroundBuildData = loader.LoadResource<ScenarioBackgroundBuildData>("ScenarioBGData.asset");
						if (scenarioBackgroundBuildData != null && scenarioBackgroundBuildData.BackgroundPrefab != null)
						{
							ScenarioBackgroundMovie[] componentsInChildren = scenarioBackgroundBuildData.BackgroundPrefab.GetComponentsInChildren<ScenarioBackgroundMovie>(includeInactive: true);
							if (componentsInChildren.Length >= 1)
							{
								long num3 = 0L;
								int num4 = 0;
								while (true)
								{
									ScenarioBackgroundMovie scenarioBackgroundMovie = componentsInChildren[(nint)num3];
									if (!string.IsNullOrEmpty(scenarioBackgroundMovie.MovieAssetBundleName))
									{
										uniqueMovieBundleNames.Add(scenarioBackgroundMovie.MovieAssetBundleName);
									}
									if (num4 + 1 >= componentsInChildren.Length)
									{
										break;
									}
									num3 = (uint)(num4 + 1);
									num4++;
								}
							}
						}
					}
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(backgroundBundleName);
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			movieBundleNames.AddRange(uniqueMovieBundleNames);
		}

		private void ShowResourceErrorDialog()
		{
			Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_ERROR", "MSG_ERROR", "WORD_OK", () =>
			{
				ScreenManager.Instance.ReleaseLoadingScreen(this);
				FinishScreen();
			}, DisplayLayerType.Layer_Overlay);
		}

		private void ShowDownloadErrorDialogRetry(AssetBundleManager.DownloadInfo downloadInfo)
		{
			PlayScenarioType playScenarioType = this.playScenarioType;
			AssetBundleManager.DownloadInfo downloadInfo2 = downloadInfo;
			if (playScenarioType == PlayScenarioType.LoginStory)
			{
				downloadInfo2.ErrorAction = AssetBundleManager.DownloadErrorAction.Cancel;
				ScreenManager.Instance.ReleaseLoadingScreen(this);
				FinishScreen();
				return;
			}
			UIUtility.ShowDownloadErrorDialog(downloadInfo2, () =>
			{
				loadStatus = LoadStatus.DownloadError;
				downloadInfo.ErrorAction = AssetBundleManager.DownloadErrorAction.Cancel;
				ScreenManager.Instance.ReleaseLoadingScreen(this);
				global::Cysharp.Threading.Tasks.UniTask uniTask = FinishScreen();
				OnDownloadErrorEvent?.Invoke();
			});
		}

		protected override void OnScreenStart()
		{
			studio.FadeIn();
		}

		protected override void OnFinishStartAnimation()
		{
		}

		private async global::Cysharp.Threading.Tasks.UniTask FinishScreen()
		{
			switch (ExitTransition)
			{
			case ExitTransitionMode.SekaiTransitionManual:
				UIUtility.PlayLiveTransition(LiveTransitioner.TransitionType.VirtualArea, () =>
				{
					ScreenManager.Instance.RemoveScreen(MenuScreenType.Scenario);
				});
				break;
			case ExitTransitionMode.SekaiTransition:
				UIUtility.PlayLiveTransition(LiveTransitioner.TransitionType.VirtualArea, () =>
				{
					ScreenManager.Instance.RemoveScreen(MenuScreenType.Scenario);
				});
				break;
			case ExitTransitionMode.Normal:
				ScreenManager.Instance.RemoveScreen(MenuScreenType.Scenario);
				break;
			}
		}

		public void ResetScene()
		{
			Awake();
			OnBoot(null);
		}

		public void PlayNext()
		{
			OnInitComponent();
			ScreenManager.Instance.FadeIn(0f, 0.5f);
		}

		public override void OnWillExit()
		{
			ScreenManager instance = ScreenManager.Instance;
			global::System.Delegate obj = global::System.Delegate.Remove(instance.OnExecuteBackKeyProcess, new global::System.Action(scenarioPlayer.OnExecuteBackKeyProcess));
			if (obj is not null)
			{
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
				instance.OnExecuteBackKeyProcess = obj as global::System.Action;
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				instance.OnExecuteBackKeyProcess = null;
			}
			ScreenWillExitDone();
		}

		protected override void OnExitStart()
		{
			scenarioPlayer.CloseWithoutAnimation();
			ScenarioStudio scenarioStudio = studio;
			if (playScenarioType == PlayScenarioType.AreaTalk)
			{
				scenarioStudio.FadeOut();
			}
			else
			{
				scenarioStudio.Disable();
			}
			global::CP.SystemUtility.SafeCallback(OnScenarioLayerExitingStart);
			global::UnityEngine.Coroutine coroutine = ScreenManager.Instance.StartCoroutine(UnloadSoundBundle());
			if (ScreenManager.Instance.IsActiveScreen(MenuScreenType.Header))
			{
				ScreenLayerHeader layerComponent = ScreenManager.Instance.GetLayerComponent<ScreenLayerHeader>(MenuScreenType.Header);
				if (layerComponent != null)
				{
					layerComponent.ShowScreen();
				}
			}
		}

		protected override void OnExited()
		{
			studio.Disable();
			global::CP.SystemUtility.StopCoroutine(this, waitCoroutine);
			global::CP.SystemUtility.StopCoroutine(this, loadCoroutine);
			foreach (ScenarioSceneData value in scenarioDatas.Values)
			{
				global::UnityEngine.Resources.UnloadAsset(value);
			}
			scenarioDatas.Clear();
			foreach (ScenarioFileElement scenarioFile in scenarioFileList)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate(scenarioFile.BundleName, unloadLoadedAssets: true);
			}
			global::Sekai.Live2D.Live2DManager.Instance.DestroyLoaderAll();
			global::System.Collections.Generic.List<string> useAssetBundles = scenarioAssetInfo.UseAssetBundles;
			if (useAssetBundles != null && useAssetBundles.Count >= 1)
			{
				foreach (string item in useAssetBundles)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(item);
				}
			}
			global::System.Collections.Generic.Dictionary<string, global::Sekai.ScenarioSceneData> dictionary = scenarioDatas;
			string key = startScenarioId;
			string text = string.Empty;
			if (dictionary.ContainsKey(key))
			{
				text = scenarioDatas[startScenarioId].EpisodeMusicVideoId;
			}
			if (!string.IsNullOrEmpty(text))
			{
				MasterEpisodeMusicVideoCostume masterEpisodeMusicVideoCostume = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEpisodeMusicVideoCostume(text);
				MasterMusicVocal musicVocalData = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicVocal(masterEpisodeMusicVideoCostume.musicVocalId);
				ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
				MVCacheSettingData mVCacheSettingData = applicationLocalSettings.MVCacheSettingDataConfig;
				if (mVCacheSettingData == null)
				{
					mVCacheSettingData = applicationLocalSettings.SetupMVCacheSettingData();
				}
				MasterMusicVocal masterMusicVocal = musicVocalData;
				if (!mVCacheSettingData.Cache3DMVIds.Contains(masterMusicVocal.musicId))
				{
					global::Sekai.Live.LiveConfig.TimelineBundleNames.ForEach((string x, int i) =>
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.DeleteBundle(AssetBundleNames.GetLiveTimelinelName(musicVocalData.musicId, x));
					});
					MasterMusicVocal masterMusicVocal2 = musicVocalData;
					bool flag = mVCacheSettingData.Cache3DMVIds.Remove(masterMusicVocal2.musicId);
				}
				ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
			}
			scenarioPlayer.Unload();
			ScreenManager.Instance.EnableTapScreen(this, DisplayLayerType.Layer_UI);
			global::CP.SystemUtility.SafeCallback(OnScenarioLayerExited);
			if (playScenarioType == PlayScenarioType.Normal)
			{
				global::UnityEngine.AsyncOperation asyncOperation = global::UnityEngine.Resources.UnloadUnusedAssets();
				global::System.GC.Collect();
			}
			scenarioPlayer.IsMovieSkipEnable = false;
		}

		private global::System.Collections.IEnumerator UnloadSoundBundle()
		{
			if (backupBgmName != global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetCurrentBGMName())
			{
				switch (ExitSoundPlay)
				{
				case ExitSoundPlayMode.Normal:
				{
					int currentBGMStack2 = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetCurrentBGMStack();
					SoundManager instance2 = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
					if (currentBGMStack2 != 0)
					{
						instance2.PopBGM();
					}
					else
					{
						instance2.PlayBGM(backupBgmName);
					}
					break;
				}
				case ExitSoundPlayMode.Stop:
				{
					int currentBGMStack = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetCurrentBGMStack();
					SoundManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
					if (currentBGMStack != 0)
					{
						instance.PopBGM(0f);
						instance = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
					}
					instance.StopBGM(0.25f);
					break;
				}
				}
				yield return ScreenManager.Instance.StartCoroutine(global::CP.SystemUtility.WaitForSeconds(0.25f));
			}
			global::System.Collections.Generic.List<string> loadedSoundBundles = scenarioAssetInfo.LoadedSoundBundles;
			if (loadedSoundBundles != null)
			{
				foreach (string item in loadedSoundBundles)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.UnloadSoundBundle(item, unloadAssetLoader: true, unloadLoadedAsset: true);
				}
				scenarioAssetInfo.Clear();
			}
			if (scenarioPlayer.IsPlayVoice && IsDeleteVoicePack)
			{
				foreach (ScenarioFileElement scenarioFile in scenarioFileList)
				{
					if (!string.IsNullOrEmpty(scenarioFile.VoiceBundleName))
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.DeleteBundle(scenarioFile.VoiceBundleName);
					}
				}
			}
			OnScenarioLayerUnloadAll?.Invoke();
		}

		protected override void OnExitScene()
		{
			studio.Destroy();
		}

		public void OnBackButtonClick()
		{
			FinishScreen();
		}

		public void EnableConsecutivePlayScenario(bool enable)
		{
			scenarioPlayer.IsConsecutiveScenarioPlay = enable;
		}

		public void EnableContinuousPlayStart(bool enable)
		{
			scenarioPlayer.ContinuousPlayStart = enable;
		}

		public void SetStudioParent(global::UnityEngine.Transform parent)
		{
			studio.transform.parent = parent;
			global::UnityEngine.Transform transform = studio.transform;
			global::UnityEngine.RectTransform rectTransform = ((transform is null) ? null : (transform as global::UnityEngine.RectTransform));
			rectTransform.anchorMax = global::UnityEngine.Vector2.one;
			rectTransform.anchorMin = global::UnityEngine.Vector2.zero;
			rectTransform.anchoredPosition = global::UnityEngine.Vector2.zero;
			rectTransform.sizeDelta = global::UnityEngine.Vector2.zero;
			rectTransform.localScale = global::UnityEngine.Vector3.one;
		}

		public bool GetConsecutivePlayScenarioEnabled()
		{
			return scenarioPlayer.IsConsecutiveScenarioPlay;
		}

		private void Update()
		{
		}

		public void OnClickAfternoon()
		{
			scenarioPlayer.SetAmbientColor(ScenarioSnippetSpecialEffect.SpecialEffectType.AmbientColorNormal);
		}

		public void OnClickEvening()
		{
			scenarioPlayer.SetAmbientColor(ScenarioSnippetSpecialEffect.SpecialEffectType.AmbientColorEvening);
		}

		public void OnClickNight()
		{
			scenarioPlayer.SetAmbientColor(ScenarioSnippetSpecialEffect.SpecialEffectType.AmbientColorNight);
		}

		public void OnClickEffect()
		{
			ScenarioPlayer scenarioPlayer;
			global::Sekai.Live2D.ScenarioModelView.ModelEffectType effectType;
			switch (effectDropDown.captionText.text)
			{
			default:
				return;
			case "なし":
				this.scenarioPlayer.DetachModelEffect();
				return;
			case "雲・木漏れ日系":
				scenarioPlayer = this.scenarioPlayer;
				effectType = global::Sekai.Live2D.ScenarioModelView.ModelEffectType.ShadeTree;
				break;
			case "雲系":
				scenarioPlayer = this.scenarioPlayer;
				effectType = global::Sekai.Live2D.ScenarioModelView.ModelEffectType.Cloud;
				break;
			case "異常":
				scenarioPlayer = this.scenarioPlayer;
				effectType = global::Sekai.Live2D.ScenarioModelView.ModelEffectType.LossLikely;
				break;
			}
			scenarioPlayer.AttachModelEffect(effectType);
		}
	}
}
