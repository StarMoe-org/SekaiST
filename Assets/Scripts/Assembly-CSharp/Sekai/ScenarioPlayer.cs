using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Beebyte.Obfuscator;
using CP;
using CriWare;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using DG.Tweening.Core;
using Sekai.Core;
using Sekai.Extensions;
using Sekai.Live2D;
using Sekai.Movie;
using Sekai.Rendering;
using Sekai.Scenario;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class ScenarioPlayer : global::UnityEngine.MonoBehaviour
	{
		private delegate global::System.Collections.IEnumerator SnippetActionHandler(ScenarioSnippet snippet);

		public enum BgType
		{
			Background,
			CardStill,
			BackgroundStill
		}

		public class SnippetParam
		{
			public enum SnippetStatus
			{
				None,
				Play,
				Abort
			}

			public SnippetStatus Status;

			public SnippetParam()
			{
				Status = SnippetStatus.None;
			}
		}

		public class WaitSkipCallBackParam
		{
			public global::System.Action<global::Sekai.ScenarioPlayer.WaitSkipCallBackParam> CallBack { get; set; }

			public ScenarioSnippet Snippet { get; set; }

			public object Obj { get; set; }
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec__DisplayClass225_0
		{
			public global::Sekai.Live2D.ScenarioModelView chara;

			internal void _003CSnippetActionTalk_003Eb__0()
			{
				chara.Model.Voice.Reset(isBlend: true);
			}
		}

		[global::UnityEngine.SerializeField]
		private SceneTransitionLoadingIndicator loadingIndicatorPrefab;

		private const string REPLACE_CODE_USERNAME = "{{playerName}}";

		private const string DEFAULT_EXPRESSION_NAME = "default";

		public const uint RESERVED_CHARACTER_ID_ALL = 900000u;

		public const float INFINITY_DURATION = 3600f;

		private readonly float playedWaitTime = 0.25f;

		private readonly float cleanUpSoundFadeTime = 1f;

		private readonly global::UnityEngine.Color modelColorNormal;

		private readonly global::UnityEngine.Color modelColorEvening;

		private readonly global::UnityEngine.Color modelColorNight;

		private readonly global::UnityEngine.Vector2 movieResolution;

		private readonly global::UnityEngine.Vector2 shakeWindowBasePosition;

		private DialogBase allSkipDialog;

		private InputNameDialog inputNameDialog;

		public static float[] LipLevels = new float[38]
		{
			0.12f, 0.24f, 0.9f, 1f, 0.5f, 0.24f, 0.1f, 0.24f, 0.45f, 0.8f,
			0.8f, 0.96f, 0.8f, 0.4f, 0.24f, 0.1f, 0.06f, 0.1f, 0.24f, 0.24f,
			0.5f, 0.7f, 0.96f, 0.9f, 0.8f, 0.24f, 0.24f, 0.1f, 0.06f, 0.1f,
			0.24f, 0.4f, 0.5f, 0.9f, 0.8f, 0.45f, 0.3f, 0.24f
		};

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform scenarioLayer;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform backLayer;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform foregroundLayer;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform frontLayer;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform uiLayer;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform uiCenterLayer;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform talkWidnowRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform scenarioRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform effectLayer;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform movieLayer;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject talkWindowPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject telopPlayerPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject sideFadePlayerPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject movieTexturePrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject sekaiTransitionPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject sekaiTransitionPrefab3anv;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject scenarioExecuterPrefab;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton menuButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup menuButtonCanvasGroup;

		[global::UnityEngine.SerializeField]
		private ScenarioMenu menu;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton showUIButton;

		[global::UnityEngine.SerializeField]
		private ColorFader backCoverFader;

		[global::UnityEngine.SerializeField]
		private ColorFader frontCoverFader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage backgroundImage;

		[global::UnityEngine.SerializeField]
		private ScenarioPlaceInfo placeInfo;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject outsideFillContent;

		private readonly global::Sekai.Scenario.ScenarioPlayerData playerData;

		private global::System.Action onFinishedScenraio;

		private TalkWindow talkWindow;

		private TalkLogWindowDialog talkLogWindow;

		private ScenarioTelopPlayer telopPlayer;

		private ScenarioSideFadePlayer sideFadePlayer;

		private ScenarioFullScreenTextDialog fullScreenText;

		private global::System.Collections.Generic.Dictionary<global::Sekai.ScenarioSnippet.ActionType, global::Sekai.ScenarioPlayer.SnippetActionHandler> actionMethods;

		private global::System.Collections.Generic.List<global::System.Collections.IEnumerator> actionCoroutines;

		private global::System.Collections.Generic.Dictionary<global::Sekai.ScenarioSnippet, global::Sekai.ScenarioPlayer.SnippetParam> executeSnippets;

		private global::System.Collections.IEnumerator playCoroutine;

		private global::System.Action changeBgFinished;

		private ScenarioSceneData scenarioScene;

		private int sequenceId;

		private ScenarioSnippet talkingSnippet;

		private int talkPlayMotionIndex;

		private global::System.Collections.IEnumerator talkMotionTimingCoroutine;

		private ScenarioSnippet currentSnippet;

		private bool isDebugMode;

		private bool showCoverStillBgloaded;

		private global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetManager.BundleElement> useAssetMap;

		private global::UnityEngine.Color modelAmbientColor;

		private float timeMultiplierInSkipMode;

		private bool isOnceSkipMode;

		private global::System.Collections.Generic.Dictionary<string, global::Sekai.ScenarioEffector> emitEffectMap;

		private int emitCounter;

		private global::System.Collections.IEnumerator talkingEffectCoroutine;

		private global::System.Collections.IEnumerator talkingSoundCoroutine;

		private int lipLevelIndex;

		private bool inputtedWaitSkip;

		private ScenarioCharacterLayoutMap layoutMap;

		private global::Sekai.Live2D.ScenarioModelView.AmbientColorType currentAmbientColorType;

		private global::UnityEngine.GameObject backFillCoverPrefab;

		private ScenarioStudio studio;

		private global::System.Collections.Generic.Dictionary<string, global::Sekai.UIMovieTexture> movieContainer;

		private global::DG.Tweening.Tweener screenShakeTweener;

		private global::DG.Tweening.Tweener windowShakeTweener;

		private global::DG.Tweening.Tweener bgmVolumeTweener;

		private global::System.Collections.Generic.Dictionary<string, uint> playSEDict;

		private uint currentBgmId;

		private global::System.Threading.CancellationTokenSource bgmBlockTokenSource;

		private ScenarioExecuter executer;

		private ScenarioLive2dResourceManager scenarioLive2dResourceManager;

		public global::System.Action<string> OnChangeScenarioScene;

		public global::System.Action<global::Sekai.ScenarioSnippet> OnChangeCurrentSnippet;

		public global::System.Collections.Generic.List<global::Sekai.ScenarioPlayer.WaitSkipCallBackParam> waitSkipCallBackList;

		private global::System.Collections.Generic.HashSet<int> busyLayoutCharacter;

		private global::UnityEngine.Color backCoverColorON;

		private global::UnityEngine.Color backCoverColorOFF;

		private global::Sekai.Live2D.ScenarioModelView lockedBackModelView;

		private global::Sekai.Live2D.ScenarioModelView lockedFrontModelView;

		private BookMarkService bookMarkService;

		private UIMovieTexture currentMovieTexture;

		private ScenarioSnippet currentMovieSnippet;

		public global::System.Action OnStoryEnd;

		public global::System.Action<global::Sekai.UserStoryLogSetting> OnStoryEndLog;

		private UserStoryLogSetting settingData;

		private AnswerChoiceDialog answerChoiceDialog;

		private ScenarioSnippetCharacterLayoutMode.ScenarioCharacterLayoutMode currentCharacterLayoutMode;

		private global::DG.Tweening.Tweener cameraZoomTweener;

		private global::DG.Tweening.Tweener dollyZoomTweener;

		private global::DG.Tweening.Tweener dollyZoomBlurTweener;

		private global::DG.Tweening.Tweener dollyZoomDistortionTweener;

		private global::UnityEngine.Material dollyZoomBlurMaterial;

		private global::DG.Tweening.Tweener bgCrossFadeTweener;

		private string backingBgBundleName;

		private global::UnityEngine.Material backgroundBlurMaterial;

		private bool isBackGroundBlurActive;

		private bool isConsecutiveScenarioPlay;

		public UserStoryEpisodeBookmark UserStoryEpisodeBookmark;

		private global::Sekai.Live2D.ScenarioModelView.ModelEffectType environmentModelEffectType;

		private readonly global::System.Collections.Generic.List<global::UnityEngine.UI.Graphic> hideTargetGraphics;

		private readonly global::System.Collections.Generic.List<global::UnityEngine.Renderer> hideTargetRenderers;

		private string currentBackgroundName;

		private global::UnityEngine.GameObject specialBackgroundObj;

		private ScenarioBackgroundMovie specialBackgroundMovie;

		private global::UnityEngine.GameObject specialForegroundObj;

		private AssetBundleUnit loadingBgInfo;

		private ScenarioBackgroundBuildData backgroundData;

		public int EpisodeId { get; set; }

		public global::UnityEngine.Color FirstCoverColor { get; set; }

		public bool IsMovieSkipEnable { get; set; }

		private bool IsSkipEnablePlayingMovie
		{
			get
			{
				if (IsMovieSkipEnable)
				{
					return IsPlayingMovie;
				}
				return false;
			}
		}

		private bool IsPlayingMovie => currentMovieTexture != null;

		public int BookmarkSequenceId { get; private set; }

		public bool IsConsecutiveScenarioPlay
		{
			get
			{
				return isConsecutiveScenarioPlay;
			}
			set
			{
				global::Sekai.Scenario.ScenarioPlayerData scenarioPlayerData = playerData;
				isConsecutiveScenarioPlay = value;
				scenarioPlayerData.IsConsecutiveScenarioPlay = value;
			}
		}

		public bool ContinuousPlayStart { get; set; }

		public ScenarioSceneData CurrentSceneData => scenarioScene;

		public int CurrentSequenceId => sequenceId;

		public ScenarioSnippet CurrentSnippet => currentSnippet;

		public int FirstViewCount => scenarioScene.FirstLayout.Length;

		public bool IsPlayVoice { get; set; }

		public string OverwriteBackgroundName { get; set; }

		public string OverwriteBackgroundFileName { get; set; }

		public bool IsPlaying => playCoroutine != null;

		public ScenarioLive2dResourceManager ScenarioLive2dResourceManager
		{
			get
			{
				return scenarioLive2dResourceManager;
			}
			set
			{
				scenarioLive2dResourceManager = value;
			}
		}

		public ActionSetPlayer ActionSetPlayer
		{
			set
			{
				scenarioLive2dResourceManager.ActionSetPlayer = value;
			}
		}

		public ScreenLayerScenario.PlayScenarioType PlayScenarioType
		{
			set
			{
				scenarioLive2dResourceManager.PlayScenarioType = value;
			}
		}

		private void Awake()
		{
			actionMethods = new global::System.Collections.Generic.Dictionary<global::Sekai.ScenarioSnippet.ActionType, global::Sekai.ScenarioPlayer.SnippetActionHandler>();
			executeSnippets = new global::System.Collections.Generic.Dictionary<global::Sekai.ScenarioSnippet, global::Sekai.ScenarioPlayer.SnippetParam>();
			useAssetMap = new global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetManager.BundleElement>();
			movieContainer = new global::System.Collections.Generic.Dictionary<string, global::Sekai.UIMovieTexture>();
			emitEffectMap = new global::System.Collections.Generic.Dictionary<string, global::Sekai.ScenarioEffector>();
			waitSkipCallBackList = new global::System.Collections.Generic.List<global::Sekai.ScenarioPlayer.WaitSkipCallBackParam>();
			playSEDict = new global::System.Collections.Generic.Dictionary<string, uint>();
			UserStoryLogSetting userStoryLogSetting = new UserStoryLogSetting();
			userStoryLogSetting.playedBackgroundMusicIds = new global::System.Collections.Generic.List<int>();
			settingData = userStoryLogSetting;
			FirstCoverColor = ColorUtility.BLACK_ALPHA_1;
			actionMethods.Add(ScenarioSnippet.ActionType.None, SnippetActionNone);
			actionMethods.Add(ScenarioSnippet.ActionType.Talk, SnippetActionTalk);
			actionMethods.Add(ScenarioSnippet.ActionType.CharacerLayout, SnippetActionCharacterLayout);
			actionMethods.Add(ScenarioSnippet.ActionType.InputName, SnippetActionInputName);
			actionMethods.Add(ScenarioSnippet.ActionType.CharacterMotion, SnippetActionChangeMotion);
			actionMethods.Add(ScenarioSnippet.ActionType.SpecialEffect, SnippetActionSpecialEffect);
			actionMethods.Add(ScenarioSnippet.ActionType.Sound, SnippetActionSound);
			actionMethods.Add(ScenarioSnippet.ActionType.CharacterLayoutMode, SnippetActionCharacterLayoutMode);
			global::System.Delegate obj = global::System.Delegate.Combine(OnChangeCurrentSnippet, new global::System.Action<global::Sekai.ScenarioSnippet>(OnChangeNextSnippet));
			if (obj is not null)
			{
				if (!(obj is global::System.Action<global::Sekai.ScenarioSnippet> onChangeCurrentSnippet))
				{
					throw new global::System.InvalidCastException();
				}
				OnChangeCurrentSnippet = onChangeCurrentSnippet;
				if (!(obj is global::System.Action<global::Sekai.ScenarioSnippet>))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				OnChangeCurrentSnippet = null;
			}
			OnChangeScenarioScene = null;
			talkingEffectCoroutine = null;
			talkingSoundCoroutine = null;
			bgmBlockTokenSource = null;
			float x = ScreenManager.Instance.ContentSize.x;
			ScreenManager instance = ScreenManager.Instance;
			ScenarioCharacterLayoutMap scenarioCharacterLayoutMap = layoutMap;
			float y = instance.ContentSize.y;
			scenarioCharacterLayoutMap.Initialize(new global::UnityEngine.Vector3
			{
				x = x * 0.5f + 819.2f,
				y = y * 0.5f + 819.2f
			});
			if (!frontCoverFader.IsFoundFadeTarget)
			{
				bool flag = frontCoverFader.FindFadeTarget();
			}
			if (!backCoverFader.IsFoundFadeTarget)
			{
				bool flag2 = backCoverFader.FindFadeTarget();
			}
			menuButton.RemoveAllAndAddListener(() =>
			{
				ShowMenuAndHideMenuButton();
			});
			showUIButton.RemoveAllAndAddListener(ShowUI);
		}

		private void Start()
		{
			if (scenarioScene != null && scenarioScene.Snippets.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			InitEffectLayer();
			InitializeMenu();
			placeInfo.Initialize();
			if (talkWindow == null)
			{
				global::UnityEngine.GameObject gameObject = global::CP.GameObjectUtility.Instantiate(talkWindowPrefab, talkWidnowRoot.transform);
				gameObject.name = "TalkWindow";
				talkWindow = gameObject.GetComponent<TalkWindow>();
				talkWindow.Init();
				talkWindow.OnStopAuto = OnClickTalkWindowStopAuto;
				talkWindow.CheckAutoModeTalkNext = CheckAutoModeTalkNext;
				talkWindow.transform.SetSiblingIndex(0);
				talkWindow.transform.SetAsFirstSibling();
			}
			InitializeTalkLogWindow();
			if (executer == null)
			{
				executer = global::CP.GameObjectUtility.Instantiate<ScenarioExecuter>(scenarioExecuterPrefab, null);
			}
		}

		private ScenarioSnippet PrevSnippet(int index)
		{
			return scenarioScene.Snippets.FirstOrDefault((ScenarioSnippet x) =>
			{
				int num = index;
				return x.Index == num + -1;
			});
		}

		private ScenarioSnippet NextSnippet(int index)
		{
			return scenarioScene.Snippets.FirstOrDefault((ScenarioSnippet x) =>
			{
				int num = index;
				return x.Index == num + 1;
			});
		}

		public void SetDebugMode(bool enableDebugMode)
		{
			TalkWindow talkWindow = this.talkWindow;
			isDebugMode = enableDebugMode;
			talkWindow.IsLocalDebug = enableDebugMode;
		}

		public void SetConfig(bool showCoverStillBgloaded)
		{
			this.showCoverStillBgloaded = showCoverStillBgloaded;
		}

		public void SetReferenceStudio(ScenarioStudio refStudio)
		{
			studio = refStudio;
		}

		public void AttachSceneData(ScenarioSceneData sceneData)
		{
			scenarioScene = sceneData;
			Init();
		}

		private void Init()
		{
			isOnceSkipMode = false;
			talkingSnippet = null;
			global::System.Collections.Generic.Dictionary<global::Sekai.ScenarioSnippet, global::Sekai.ScenarioPlayer.SnippetParam> dictionary = executeSnippets;
			sequenceId = 0;
			dictionary.Clear();
			useAssetMap.Clear();
			busyLayoutCharacter.Clear();
			playSEDict.Clear();
			currentBgmId = 0u;
			currentBackgroundName = string.Empty;
			backingBgBundleName = string.Empty;
			ColorFader colorFader = frontCoverFader;
			currentCharacterLayoutMode = ScenarioSnippetCharacterLayoutMode.ScenarioCharacterLayoutMode.DefaultMode;
			float b = FirstCoverColor.b;
			float g = FirstCoverColor.g;
			float r = FirstCoverColor.r;
			colorFader.Set(new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b
			});
			frontCoverFader.gameObject.SetActive(value: false);
			InitEffect();
			DestroyObjects();
			global::UnityEngine.Color color = modelColorNormal;
			environmentModelEffectType = global::Sekai.Live2D.ScenarioModelView.ModelEffectType.None;
			modelAmbientColor = color;
			SetAmbientColor(ScenarioSnippetSpecialEffect.SpecialEffectType.AmbientColorNormal);
			studio.StudioCamera.DetachEffect();
			InitializeMenu();
			placeInfo.Initialize();
			InitializeMovie();
			if (this.talkWindow != null)
			{
				this.talkWindow.Init();
				this.talkWindow.OnStopAuto = OnClickTalkWindowStopAuto;
				this.talkWindow.CheckAutoModeTalkNext = CheckAutoModeTalkNext;
				global::Sekai.Scenario.ScenarioPlayerData scenarioPlayerData = playerData;
				TalkWindow talkWindow = this.talkWindow;
				talkWindow.IsAutoMode = scenarioPlayerData.IsAutoMode;
				talkWindow.IsSkipMode = scenarioPlayerData.IsSkipMode;
			}
			InitializeTalkLogWindow();
			if (telopPlayer != null)
			{
				telopPlayer.Initialize();
			}
			if (fullScreenText != null)
			{
				fullScreenText.Close();
				fullScreenText = null;
			}
			global::CP.SystemUtility.StopCoroutine(this, playCoroutine);
			foreach (global::System.Collections.IEnumerator actionCoroutine in actionCoroutines)
			{
				global::CP.SystemUtility.StopCoroutine(this, actionCoroutine);
			}
			global::System.Collections.Generic.List<global::System.Collections.IEnumerator> list = actionCoroutines;
			int count = list.Count;
			list.Clear();
			cameraZoomTweener?.Kill();
			scenarioRoot.transform.localScale = global::UnityEngine.Vector3.one;
			dollyZoomTweener?.Kill();
			dollyZoomBlurTweener?.Kill();
			dollyZoomDistortionTweener?.Kill();
			backgroundImage.transform.parent.localScale = global::UnityEngine.Vector3.one;
			global::UnityEngine.Vector3 localPosition = studio.StudioCamera.transform.localPosition;
			studio.StudioCamera.CameraMove(new global::UnityEngine.Vector3
			{
				z = localPosition.z
			}, 0f);
			bgCrossFadeTweener?.Kill(complete: true);
			backgroundImage.material = null;
			executer.StopAllCoroutines();
		}

		private void InitializeMenu()
		{
			if (!(menu == null))
			{
				ScenarioMenu.ViewData viewData = new ScenarioMenu.ViewData(playerData, OnClickAutoMode, OnClickSkipMode, SwapHideUI, OnClickLog, OnClickAllSkip, OnClickConsecutivePlay, OnClickBookMark, () =>
				{
					HideMenuAndShowMenuButton();
				});
				menu.Setup(viewData);
				menu.Close(immediately: true);
			}
		}

		private void InitializeTalkLogWindow()
		{
			if (talkLogWindow == null)
			{
				CreateAndSetupTalkLogWindow();
			}
			else
			{
				talkLogWindow.ResetCells();
			}
		}

		private void CreateAndSetupTalkLogWindow()
		{
			talkLogWindow = ScreenManager.Instance.InstantiateDialog<TalkLogWindowDialog>(DialogType.TalkLogWindowDialog, DisplayLayerType.Layer_Dialog);
			talkLogWindow.Initialize(OnClickLogClose);
			if (talkWindow != null)
			{
				talkWindow.SetRefTalkLogWindow(talkLogWindow);
			}
			talkLogWindow.Open();
		}

		private void OnClickLogClose()
		{
			ShowMenuButton();
		}

		private void ShowMenuAndHideMenuButton(bool immediately = false)
		{
			HideMenuButton(immediately);
			menu.Open();
		}

		private void HideMenuButton(bool immediately = false)
		{
			if (immediately)
			{
				menuButtonCanvasGroup.alpha = 0f;
				menuButtonCanvasGroup.gameObject.SetActive(value: false);
				menuButton.SetActive(isActive: false);
			}
			else
			{
				int num = menuButtonCanvasGroup.DOKill(complete: true);
				menuButtonCanvasGroup.DOFade(0f, 0.1f).OnComplete(() =>
				{
					menuButtonCanvasGroup.gameObject.SetActive(value: false);
				});
			}
		}

		public void HideMenuAndShowMenuButton(bool immediately = false)
		{
			ShowMenuButton(immediately);
			if (menu.IsOpen)
			{
				menu.Close(immediately);
			}
		}

		public void CloseWithoutAnimation()
		{
			menu.CloseWithoutAnimation();
		}

		private void ShowMenuButton(bool immediately = false)
		{
			if (immediately)
			{
				menuButtonCanvasGroup.alpha = 1f;
				menuButtonCanvasGroup.gameObject.SetActive(value: true);
				menuButton.SetActive(isActive: true);
				return;
			}
			int num = menuButtonCanvasGroup.DOKill(complete: true);
			menuButtonCanvasGroup.DOFade(1f, 0.1f).OnStart(() =>
			{
				menuButtonCanvasGroup.gameObject.SetActive(value: true);
			}).OnComplete(() =>
			{
				menuButtonCanvasGroup.alpha = 1f;
			});
		}

		private void HideMenuAndMenuButton(bool immediately = false)
		{
			HideMenuButton(immediately);
			if (menu.IsOpen)
			{
				menu.Close(immediately);
			}
		}

		private void ShowMenuAndMenuButton(bool immediately = false)
		{
			ShowMenuButton(immediately);
			menu.Open(immediately);
		}

		private void InitializeMovie()
		{
			movieLayer.gameObject.SetActive(value: false);
		}

		public global::System.Collections.IEnumerator LoadMovie(global::System.Collections.Generic.List<string> backgroundMovieBundleNames)
		{
			ScenarioPlayer scenarioPlayer = this;
			global::System.Collections.Generic.List<global::Sekai.ScenarioSnippetSpecialEffect> list = new global::System.Collections.Generic.List<global::Sekai.ScenarioSnippetSpecialEffect>();
			scenarioPlayer.movieContainer.Clear();
			ScenarioSnippetSpecialEffect[] specialEffectData = scenarioPlayer.scenarioScene.SpecialEffectData;
			if (specialEffectData.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					ScenarioSnippetSpecialEffect scenarioSnippetSpecialEffect = specialEffectData[(nint)num];
					if (scenarioSnippetSpecialEffect.EffectType == ScenarioSnippetSpecialEffect.SpecialEffectType.Movie)
					{
						list.Add(scenarioSnippetSpecialEffect);
					}
					if (num2 + 1 >= specialEffectData.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			if (list.Count >= 1)
			{
				int num3 = 0;
				while (true)
				{
					ScenarioSnippetSpecialEffect scenarioSnippetSpecialEffect2 = list[num3];
					global::System.Collections.Generic.Dictionary<string, global::Sekai.UIMovieTexture> dictionary = scenarioPlayer.movieContainer;
					string stringVal = scenarioSnippetSpecialEffect2.StringVal;
					if (!dictionary.ContainsKey(stringVal))
					{
						UIMovieTexture uIMovieTexture = global::CP.GameObjectUtility.Instantiate<UIMovieTexture>(scenarioPlayer.movieTexturePrefab, scenarioPlayer.movieLayer.transform);
						uIMovieTexture.gameObject.SetActive(value: false);
						uIMovieTexture.Initialize();
						uIMovieTexture.RectTransform.sizeDelta = scenarioPlayer.movieResolution;
						scenarioPlayer.movieContainer.Add(stringVal, uIMovieTexture);
					}
					if (num3 + 1 >= list.Count)
					{
						break;
					}
					num3++;
				}
			}
			global::System.Collections.Generic.Dictionary<string, global::Sekai.UIMovieTexture>.KeyCollection.Enumerator enumerator = scenarioPlayer.movieContainer.Keys.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = ((global::System.Collections.Generic.Dictionary<string, global::Sekai.UIMovieTexture>.KeyCollection.Enumerator)enumerator).Current;
					yield return global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.Prefetch(AssetBundleNames.GetScenarioMovieName(current)).ToCoroutine();
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			if (backgroundMovieBundleNames == null)
			{
				yield break;
			}
			global::System.Collections.Generic.List<string>.Enumerator enumerator2 = backgroundMovieBundleNames.GetEnumerator();
			try
			{
				while (enumerator2.MoveNext())
				{
					string current2 = ((global::System.Collections.Generic.List<string>.Enumerator)enumerator2).Current;
					yield return global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.Prefetch(current2).ToCoroutine();
				}
			}
			finally
			{
				enumerator2.Dispose();
			}
		}

		private void OnClickTalkWindowStopAuto()
		{
			global::Sekai.Scenario.ScenarioPlayerData scenarioPlayerData = playerData;
			if (scenarioPlayerData.IsAutoMode)
			{
				OnClickAutoMode();
				scenarioPlayerData = playerData;
			}
			if (scenarioPlayerData.IsSkipMode)
			{
				OnClickSkipMode();
			}
		}

		private bool CheckAutoModeTalkNext()
		{
			foreach (ScenarioSnippet key in executeSnippets.Keys)
			{
				if (key.Action != ScenarioSnippet.ActionType.CharacerLayout)
				{
					continue;
				}
				return false;
			}
			global::Sekai.Live2D.ScenarioModelView[] allCharacters = scenarioLive2dResourceManager.GetAllCharacters();
			int num = allCharacters.Length;
			if (num >= 1)
			{
				bool flag = num > 0;
				int num2 = 0;
				long num3 = 0L;
				int num4;
				while (true)
				{
					global::Sekai.Live2D.ScenarioModelView scenarioModelView = allCharacters[(nint)num3];
					if (scenarioModelView.CurrentDisplayStatus == global::Sekai.Live2D.ScenarioModelView.DisplayStatus.Appear && scenarioModelView.Model.IsMotionLoop != global::CP.PlayableAnimatorLoopType.Loop && !scenarioModelView.Model.IsMotionFinished)
					{
						return !flag;
					}
					num4 = allCharacters.Length;
					if (num2 + 1 >= num4)
					{
						break;
					}
					ulong num5 = (uint)(num2 + 1);
					int num6 = num2 + 1;
					flag = num2 + 1 < num4;
					num2 = num6;
					num3 = (long)num5;
				}
				return !(num2 + 1 < num4);
			}
			return !(num > 0);
		}

		public void ChangeCurrentPlayMode()
		{
			global::Sekai.Scenario.ScenarioPlayerData scenarioPlayerData = playerData;
			if (scenarioPlayerData.IsHideUI)
			{
				SwapHideUI();
				scenarioPlayerData = playerData;
			}
			if (scenarioPlayerData.IsSkipMode)
			{
				OnClickSkipMode();
				scenarioPlayerData = playerData;
			}
			if (scenarioPlayerData.IsAutoMode)
			{
				OnClickAutoMode();
			}
		}

		public void InitCurrentPlayMode()
		{
			SetHideUI(isHide: false);
			global::Sekai.Scenario.ScenarioPlayerData scenarioPlayerData = playerData;
			scenarioPlayerData.IsAutoMode = false;
			scenarioPlayerData.IsSkipMode = false;
		}

		private void InitEffect()
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.ScenarioEffector> dictionary = emitEffectMap;
			emitCounter = 0;
			dictionary.Clear();
		}

		private void InitEffectLayer()
		{
			try
			{
				CleanupEffectObject();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void HideTalkLogWindow()
		{
			if (talkLogWindow != null && talkLogWindow.gameObject.activeSelf)
			{
				talkLogWindow.Hide();
			}
		}

		public void CloseDialog()
		{
			if (menu != null)
			{
				menu.Close();
			}
		}

		private void CleanupEffectObject()
		{
			global::UnityEngine.Transform target = effectLayer;
			try
			{
				global::CP.GameObjectUtility.DestroyInTransform(target);
				global::Sekai.Live2D.ScenarioModelView[] allCharacters = scenarioLive2dResourceManager.GetAllCharacters();
				if (allCharacters.Length < 1)
				{
					return;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					allCharacters[(nint)num].DetachEffectAll();
					if (num2 + 1 >= allCharacters.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void SetHideUI(bool isHide)
		{
			playerData.IsHideUI = isHide;
			if (isHide)
			{
				HideMenuAndMenuButton();
			}
			else
			{
				ShowMenuButton();
			}
			global::Sekai.Scenario.ScenarioPlayerData scenarioPlayerData = playerData;
			showUIButton.SetActive(scenarioPlayerData.IsHideUI);
		}

		/// <summary>ReSekai (SekaiST recording): auto mode on or off, as the menu's オート button does.</summary>
		public void ReSekaiSetAutoMode(bool on)
		{
			if (playerData != null && menu != null && playerData.IsAutoMode != on) OnClickAutoMode();
		}

		private void OnClickAutoMode()
		{
			global::Sekai.Scenario.ScenarioPlayerData scenarioPlayerData = playerData;
			scenarioPlayerData.IsAutoMode = (byte)(sbyte)((scenarioPlayerData.IsAutoMode ? 1u : 0u) ^ 1u) != 0;
			if (talkWindow != null)
			{
				global::Sekai.Scenario.ScenarioPlayerData scenarioPlayerData2 = playerData;
				talkWindow.SetAutoMode(scenarioPlayerData2.IsAutoMode);
			}
			if (telopPlayer != null)
			{
				global::Sekai.Scenario.ScenarioPlayerData scenarioPlayerData3 = playerData;
				telopPlayer.IsAuto = scenarioPlayerData3.IsAutoMode;
			}
			menu.Refresh(playerData);
		}

		private void OnClickSkipMode()
		{
			global::Sekai.Scenario.ScenarioPlayerData scenarioPlayerData = playerData;
			scenarioPlayerData.IsSkipMode = (byte)(sbyte)((scenarioPlayerData.IsSkipMode ? 1u : 0u) ^ 1u) != 0;
			scenarioPlayerData.IsOnceSkipMode = true;
			if (talkWindow != null)
			{
				global::Sekai.Scenario.ScenarioPlayerData scenarioPlayerData2 = playerData;
				talkWindow.SetSkipMode(scenarioPlayerData2.IsSkipMode);
				if (playerData.IsSkipMode)
				{
					isOnceSkipMode = true;
				}
			}
			if (telopPlayer != null)
			{
				global::Sekai.Scenario.ScenarioPlayerData scenarioPlayerData3 = playerData;
				telopPlayer.IsSkip = scenarioPlayerData3.IsSkipMode;
			}
			menu.Refresh(playerData);
		}

		private void OnClickAllSkip()
		{
			ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
			applicationLocalSettings.IsAutoScenario = playerData.IsAutoMode;
			ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
			global::Sekai.Scenario.ScenarioPlayerData scenarioPlayerData = playerData;
			if (scenarioPlayerData.IsAutoMode)
			{
				OnClickAutoMode();
				scenarioPlayerData = playerData;
			}
			if (scenarioPlayerData.IsSkipMode)
			{
				OnClickSkipMode();
			}
			DialogBase dialogBase;
			if (isConsecutiveScenarioPlay)
			{
				global::System.Collections.Generic.Dictionary<string, global::System.Action> dictionary = new global::System.Collections.Generic.Dictionary<string, global::System.Action>();
				dictionary.Add("Cancel", OnClickAllSkipCancel);
				dictionary.Add("Next", () =>
				{
					OnClickAllSkipOK();
					global::Sekai.Scenario.ScenarioPlayerData scenarioPlayerData2 = playerData;
					isConsecutiveScenarioPlay = true;
					scenarioPlayerData2.IsConsecutiveScenarioPlay = true;
				});
				dictionary.Add("Return", () =>
				{
					OnClickAllSkipOK();
					global::Sekai.Scenario.ScenarioPlayerData scenarioPlayerData2 = playerData;
					isConsecutiveScenarioPlay = false;
					scenarioPlayerData2.IsConsecutiveScenarioPlay = false;
				});
				dialogBase = ScreenManager.Instance.ShowMultiButtonDialog<ConsecutiveScenarioSkipDialog>(DialogType.ConsecutiveScenarioSkipDialog, dictionary, DisplayLayerType.Layer_Overlay);
			}
			else
			{
				dialogBase = ScreenManager.Instance.Show2ButtonDialog<ScenarioAllSkipConfirmDialog>(DialogType.ScenarioAllSkipConfirmDialog, "WORD_STORY_SKIP_TITLE", "MSG_STORY_SKIP_BODY", "WORD_SKIP", "WORD_CANCEL", OnClickAllSkipOK, OnClickAllSkipCancel, DisplayLayerType.Layer_Overlay);
			}
			allSkipDialog = dialogBase;
			if (IsPlayingMovie)
			{
				currentMovieTexture.Pause();
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.Pause();
			}
		}

		private void OnClickConsecutivePlay()
		{
			bool flag = isConsecutiveScenarioPlay;
			global::Sekai.Scenario.ScenarioPlayerData scenarioPlayerData = playerData;
			isConsecutiveScenarioPlay = (byte)(sbyte)((flag ? 1u : 0u) ^ 1u) != 0;
			scenarioPlayerData.IsConsecutiveScenarioPlay = (byte)(sbyte)((flag ? 1u : 0u) ^ 1u) != 0;
			menu.Refresh(scenarioPlayerData);
		}

		public void SetBookMarkService(BookMarkService bookMarkService)
		{
			this.bookMarkService = bookMarkService;
			global::Sekai.Scenario.ScenarioPlayerData scenarioPlayerData = playerData;
			if (scenarioPlayerData != null)
			{
				scenarioPlayerData.EnabledBookMark = bookMarkService != null;
			}
		}

		private void OnClickBookMark()
		{
			if (scenarioScene == null)
			{
				return;
			}
			bool isConsecutiveScenarioPlay = false;
			global::Sekai.Scenario.ScenarioPlayerData scenarioPlayerData = playerData;
			if (scenarioPlayerData != null)
			{
				if (scenarioPlayerData.IsAutoMode)
				{
					OnClickAutoMode();
					scenarioPlayerData = playerData;
				}
				if (scenarioPlayerData.IsSkipMode)
				{
					OnClickSkipMode();
					scenarioPlayerData = playerData;
				}
				if (isConsecutiveScenarioPlay = scenarioPlayerData.IsConsecutiveScenarioPlay)
				{
					OnClickConsecutivePlay();
				}
			}
			ScenarioSnippet scenarioSnippet = talkingSnippet;
			string text = ((scenarioSnippet == null) ? string.Empty : scenarioScene.TalkData[scenarioSnippet.ReferenceIndex].Body);
			HideMenuAndShowMenuButton();
			BookMarkUtility.CreateBookMark(text, EpisodeId, BookmarkSequenceId, bookMarkService, this, (UserStoryEpisodeBookmark userStoryEpisodeBookmark) =>
			{
				JumpBookMark(userStoryEpisodeBookmark).Forget();
			}, (APICore<PostStoryEpisodeBookmarkRequest, PostStoryEpisodeBookmarkResponse> apiCore) =>
			{
				if (apiCore.Result.State == APIState.SuccessComplete && menu != null)
				{
					ScenarioPlayer scenarioPlayer = this;
					if (scenarioPlayer.bookMarkService != null)
					{
						if (isConsecutiveScenarioPlay)
						{
							scenarioPlayer.OnClickConsecutivePlay();
							scenarioPlayer = this;
						}
						BookMarkService bookMarkService = scenarioPlayer.bookMarkService;
						int storyEpisodeId = scenarioPlayer.EpisodeId;
						int talkId = scenarioPlayer.BookmarkSequenceId;
						scenarioPlayer.playerData.IsSettingBookMark = bookMarkService.CreatedBookMark(talkId, storyEpisodeId);
						ScenarioPlayer scenarioPlayer2 = this;
						scenarioPlayer2.menu.Refresh(scenarioPlayer2.playerData);
					}
				}
			}, () =>
			{
				if (isConsecutiveScenarioPlay)
				{
					OnClickConsecutivePlay();
				}
			});
		}

		private async global::Cysharp.Threading.Tasks.UniTask JumpBookMark(UserStoryEpisodeBookmark userStoryEpisodeBookmark)
		{
			bool flag;
			if (userStoryEpisodeBookmark.storyEpisodeId == EpisodeId)
			{
				flag = IsPlayVoice;
			}
			else
			{
				StoryReadConfirmDialog dialog = ScreenManager.Instance.Show1ButtonDialog<StoryReadConfirmDialog>(DialogType.StoryReadConfirmDialog, "WORD_EPISODE_READ", "MSG_EPISODE_READ_CONFIRM", "WORD_CANCEL", null);
				StoryType selectStoryType = bookMarkService.SelectStoryType;
				ScenarioUtility.EpisodeInfo episodeInfo;
				StoryType storyType;
				if (selectStoryType == StoryType.event_story)
				{
					episodeInfo = ScenarioUtility.GetEpisodeInfo(StoryType.event_story, global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventStoryEpisode(userStoryEpisodeBookmark.storyEpisodeId), 1);
					storyType = StoryType.archive_event_story;
				}
				else
				{
					episodeInfo = ScenarioUtility.GetEpisodeInfo(selectStoryType, global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitStoryEpisode(userStoryEpisodeBookmark.storyEpisodeId), 1);
					storyType = StoryType.unit_story;
				}
				ScenarioUtility.EpisodeInfo bookMarkEpisodeInfo = ScenarioUtility.GetBookMarkEpisodeInfo(storyType, userStoryEpisodeBookmark);
				StoryReadConfirmDialog.ConfirmResult confirmResult = await dialog.SetupAsync(bookMarkService.SelectStoryType, userStoryEpisodeBookmark.storyEpisodeId, bookMarkEpisodeInfo.scenarioId, bookMarkEpisodeInfo.scenarioAssetBundleName, bookMarkEpisodeInfo.voiceAssetBundleName, ScenarioUtility.CanPlayNextStory(episodeInfo, storyType));
				if ((uint)confirmResult < 2u)
				{
					return;
				}
				if (dialog.EnableConsecutivePlayStory)
				{
					OnClickConsecutivePlay();
				}
				flag = confirmResult == StoryReadConfirmDialog.ConfirmResult.WithVoice;
			}
			global::Sekai.Scenario.ScenarioPlayerData scenarioPlayerData = playerData;
			UserStoryLogSetting userStoryLogSetting = settingData;
			bool isAutoMode = scenarioPlayerData.IsAutoMode;
			userStoryLogSetting.UseSkip = true;
			userStoryLogSetting.UseAuto = isAutoMode;
			userStoryLogSetting.AutoFinish = isAutoMode;
			userStoryLogSetting.UseFastRead = isOnceSkipMode;
			userStoryLogSetting.Voice = IsPlayVoice;
			userStoryLogSetting.FastForward = scenarioPlayerData.IsSkipMode;
			userStoryLogSetting.NumPages = talkWindow?.TapCount ?? 0;
			userStoryLogSetting.ContinuousPlayStart = ContinuousPlayStart;
			ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
			applicationLocalSettings.IsAutoScenario = playerData.IsAutoMode;
			ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
			IsPlayVoice = flag;
			UserStoryEpisodeBookmark = userStoryEpisodeBookmark;
			ExecuteAllSkip();
		}

		public void OnExecuteBackKeyProcess()
		{
			if (!(allSkipDialog != null) && !(inputNameDialog != null))
			{
				if (IsMovieSkipEnable && IsPlayingMovie)
				{
					ShowSkipMovieDialog();
				}
				else if (!ScreenManager.Instance.IsActiveDialog<BookMarkSettingDialog>() && !ScreenManager.Instance.IsActiveDialog<BookMarkListDialog>() && !ScreenManager.Instance.IsActiveDialog<BookMarkRenameDialog>() && !ScreenManager.Instance.IsActiveDialog<DeleteBookMarkDialog>() && !playerData.IsHideUI && !talkLogWindow.isActiveAndEnabled && fullScreenText == null && answerChoiceDialog == null && allSkipDialog == null && currentMovieTexture == null)
				{
					OnClickAllSkip();
				}
			}
		}

		private void OnClickAllSkipOK()
		{
			allSkipDialog = null;
			global::Sekai.Scenario.ScenarioPlayerData scenarioPlayerData = playerData;
			scenarioPlayerData.IsAllSkip = true;
			UserStoryLogSetting userStoryLogSetting = settingData;
			bool isAutoMode = scenarioPlayerData.IsAutoMode;
			userStoryLogSetting.UseSkip = true;
			userStoryLogSetting.UseAuto = isAutoMode;
			userStoryLogSetting.AutoFinish = isAutoMode;
			userStoryLogSetting.UseFastRead = isOnceSkipMode;
			userStoryLogSetting.Voice = IsPlayVoice;
			userStoryLogSetting.FastForward = scenarioPlayerData.IsOnceSkipMode;
			userStoryLogSetting.NumPages = talkWindow?.TapCount ?? 0;
			userStoryLogSetting.ContinuousPlayStart = ContinuousPlayStart;
			if (ExistsActionTypeAhead(ScenarioSnippet.ActionType.InputName))
			{
				ShowInputNameDialog(() =>
				{
					ExecuteAllSkip();
					inputNameDialog = null;
				});
				return;
			}
			int nextMovieSequenceId = GetNextMovieSequenceId(ScenarioSnippetSpecialEffect.SpecialEffectType.Movie);
			if (sequenceId < nextMovieSequenceId)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopSEAll();
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_DECIDE1");
				CleanupSounds();
				PlaySkipAt(nextMovieSequenceId, onFinishedScenraio);
			}
			else
			{
				ExecuteAllSkip();
			}
		}

		private bool ExistsActionTypeAhead(ScenarioSnippet.ActionType actionType)
		{
			if (currentSnippet != null)
			{
				ScenarioSnippet[] snippets = scenarioScene.Snippets;
				long num = sequenceId;
				int num2;
				while (true)
				{
					num2 = snippets.Length;
					if (num >= num2)
					{
						return num < num2;
					}
					if (snippets[(nint)num].Action == actionType)
					{
						break;
					}
					num++;
				}
				return num < num2;
			}
			return false;
		}

		private int GetNextMovieSequenceId(ScenarioSnippetSpecialEffect.SpecialEffectType effectType)
		{
			ScenarioSnippet scenarioSnippet = currentSnippet;
			int num = sequenceId;
			if (scenarioSnippet != null)
			{
				ScenarioSceneData scenarioSceneData = scenarioScene;
				ScenarioSnippet[] snippets = scenarioSceneData.Snippets;
				int num2 = snippets.Length;
				int num3 = num;
				long num4 = (uint)num;
				while (true)
				{
					if (num3 >= num2)
					{
						return num;
					}
					ScenarioSnippet scenarioSnippet2 = snippets[(nint)num4];
					if (scenarioSnippet2.Action == ScenarioSnippet.ActionType.SpecialEffect && scenarioSceneData.SpecialEffectData[scenarioSnippet2.ReferenceIndex].EffectType == effectType)
					{
						break;
					}
					if (snippets == null)
					{
						throw new global::System.NullReferenceException();
					}
					num4 = (uint)(num3 + 1);
					num3++;
				}
				num = num3;
			}
			return num;
		}

		public void ExecuteAllSkip()
		{
			Stop();
			onFinishedScenraio?.Invoke();
			if (telopPlayer != null)
			{
				telopPlayer.Hide();
			}
			if (fullScreenText != null)
			{
				fullScreenText.Close();
			}
			ReleaseMovie();
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.Resume();
			StopScenarioEffectAll(isForceStop: true);
			CleanupSounds();
			DestroyObjects();
			ExecuteStoryLog();
			executer.StopAllCoroutines();
		}

		private void ReleaseMovie()
		{
			if (IsPlayingMovie)
			{
				global::Cysharp.Threading.Tasks.UniTask uniTask = currentMovieTexture.Stop();
				currentMovieTexture.gameObject.SetActive(value: false);
				movieLayer.gameObject.SetActive(value: false);
				global::Cysharp.Threading.Tasks.UniTask uniTask2 = currentMovieTexture.Unload();
				UnityEngine.Object.Destroy(currentMovieTexture.gameObject);
				currentMovieTexture = null;
			}
		}

		private global::UnityEngine.Material GetOrCreateDollyZoomMaterial()
		{
			if (dollyZoomBlurMaterial == null)
			{
				global::UnityEngine.Material material = global::UnityEngine.Resources.Load<global::UnityEngine.Material>("Materials/UI/UIDollyZoomEffect");
				if (material == null)
				{
					global::CP.LogUtility.LogError("ドリーズームマテリアルの読み込みに失敗しました: Materials/UI/UIDollyZoomEffect");
					return null;
				}
				dollyZoomBlurMaterial = new global::UnityEngine.Material(material);
				return dollyZoomBlurMaterial;
			}
			return dollyZoomBlurMaterial;
		}

		private void DestroyObjects()
		{
			CleanupEffectObject();
			DestroySideFadePlayer();
			backgroundBlurMaterial = null;
			isBackGroundBlurActive = false;
			if (!(dollyZoomBlurMaterial != null))
			{
				return;
			}
			if (backgroundImage != null)
			{
				if (!(backgroundImage.material == dollyZoomBlurMaterial))
				{
					UnityEngine.Object.Destroy(dollyZoomBlurMaterial);
					dollyZoomBlurMaterial = null;
					return;
				}
				backgroundImage.material = null;
			}
			UnityEngine.Object.Destroy(dollyZoomBlurMaterial);
			dollyZoomBlurMaterial = null;
		}

		private void OnClickAllSkipCancel()
		{
			allSkipDialog = null;
			if (IsPlayingMovie)
			{
				currentMovieTexture.Resume();
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.Resume();
			}
		}

		private void ShowUI()
		{
			if (IsMovieSkipEnable && IsPlayingMovie)
			{
				ShowSkipMovieDialog();
			}
			else if (!IsPlayingMovie)
			{
				SwapHideUI();
			}
		}

		private void SwapHideUI()
		{
			SetHideUI(!playerData.IsHideUI);
			global::Sekai.Scenario.ScenarioPlayerData scenarioPlayerData = playerData;
			scenarioPlayerData.IsAutoMode = false;
			scenarioPlayerData.IsSkipMode = false;
			RefreshTalkWindow(scenarioPlayerData);
			RefreshMenu(scenarioPlayerData);
		}

		private void OnClickLog()
		{
			global::Sekai.Scenario.ScenarioPlayerData scenarioPlayerData = playerData;
			scenarioPlayerData.IsAutoMode = false;
			scenarioPlayerData.IsSkipMode = false;
			RefreshTalkWindow(scenarioPlayerData);
			RefreshMenu(scenarioPlayerData);
			HideMenuAndMenuButton();
			if (talkLogWindow != null)
			{
				talkLogWindow.Show();
			}
		}

		private void RefreshUIAll(global::Sekai.Scenario.ScenarioPlayerData playerData)
		{
			RefreshTalkWindow(playerData);
			RefreshMenu(playerData);
		}

		private void RefreshTalkWindow(global::Sekai.Scenario.ScenarioPlayerData playerData)
		{
			if (!(talkWindow == null))
			{
				talkWindow.RefreshMode(playerData);
				if (talkWindow.IsOpen)
				{
					talkWindow.SetVisible(!playerData.IsHideUI);
				}
			}
		}

		private void RefreshMenu(global::Sekai.Scenario.ScenarioPlayerData playerData)
		{
			if (menu != null)
			{
				menu.Refresh(playerData);
			}
		}

		private global::System.Collections.IEnumerator SnippetActionNone(ScenarioSnippet snippet)
		{
			yield return StartCoroutine(WaitDelaySnippet(snippet));
			FinishSnippet(snippet);
		}

		private void SetTalkCharacterLipSyncMode(global::Sekai.Live2D.ScenarioModelView chara, ScenarioSnippetTalk talkData)
		{
			global::Sekai.Live2D.ScenarioModel model = chara.Model;
			float num = talkData.TargetValueScale;
			global::Sekai.Live2D.Live2DVoice voice = model.Voice;
			float powK;
			if (num > 0f)
			{
				powK = talkData.TargetValueScale * global::Sekai.Live2D.Live2DVoice.DefaultPowKValue;
			}
			else
			{
				num = global::Sekai.Live2D.Live2DVoice.DefaultTargetValueScale;
				powK = global::Sekai.Live2D.Live2DVoice.DefaultPowKValue;
			}
			voice.SetLipSyncK(num, powK);
			switch (talkData.LipSync)
			{
			case ScenarioSnippetTalk.LipSyncMode.Voice:
			{
				global::Sekai.Live2D.Live2DVoice voice3 = chara.Model.Voice;
				if (!IsPlayVoice)
				{
					voice3.LipControlMode = global::Sekai.Live2D.Live2DVoice.LipMode.Manual;
				}
				else
				{
					voice3.LipControlMode = global::Sekai.Live2D.Live2DVoice.LipMode.SyncVoice;
				}
				break;
			}
			case ScenarioSnippetTalk.LipSyncMode.Close:
			{
				global::Sekai.Live2D.Live2DVoice voice2 = chara.Model.Voice;
				voice2.LipControlMode = global::Sekai.Live2D.Live2DVoice.LipMode.Manual;
				voice2.Reset(isBlend: true);
				break;
			}
			case ScenarioSnippetTalk.LipSyncMode.Text:
				chara.Model.Voice.LipControlMode = global::Sekai.Live2D.Live2DVoice.LipMode.Manual;
				break;
			}
		}

		private global::System.Collections.IEnumerator SnippetActionTalk(ScenarioSnippet snippet)
		{
			talkingSnippet = snippet;
			if (menu != null)
			{
				BookMarkService bookMarkService = this.bookMarkService;
				if (bookMarkService != null)
				{
					int talkId = BookmarkSequenceId;
					int storyEpisodeId = EpisodeId;
					playerData.IsSettingBookMark = bookMarkService.CreatedBookMark(talkId, storyEpisodeId);
					menu.Refresh(playerData);
				}
			}
			yield return StartCoroutine(WaitDelaySnippet(snippet));
			ScenarioSnippetTalk scenarioSnippetTalk = scenarioScene.TalkData[snippet.ReferenceIndex];
			talkPlayMotionIndex = 0;
			lipLevelIndex = 0;
			StopTalkMotionTimingCoroutine();
			ScenarioSnippetTalkCharacter[] talkCharacters = scenarioSnippetTalk.TalkCharacters;
			if (talkCharacters.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					ScenarioSnippetTalkCharacter scenarioSnippetTalkCharacter = talkCharacters[(nint)num];
					int character2dId = scenarioSnippetTalkCharacter.Character2dId;
					ScenarioLive2dResourceManager scenarioLive2dResourceManager = this.scenarioLive2dResourceManager;
					if (character2dId == 900000)
					{
						global::Sekai.Live2D.ScenarioModelView[] allCharacters = scenarioLive2dResourceManager.GetAllCharacters();
						if (allCharacters.Length >= 1)
						{
							long num3 = 0L;
							int num4 = 0;
							while (true)
							{
								global::Sekai.Live2D.ScenarioModelView scenarioModelView = allCharacters[(nint)num3];
								SetTalkCharacterLipSyncMode(scenarioModelView, scenarioSnippetTalk);
								scenarioModelView.Model.Voice.Reset();
								if (num4 + 1 >= allCharacters.Length)
								{
									break;
								}
								num3 = (uint)(num4 + 1);
								num4++;
							}
						}
					}
					else if (scenarioLive2dResourceManager.IsLoadedCharacterFromAssetBundle(character2dId))
					{
						global::Sekai.Live2D.ScenarioModelView scenarioModelView2 = this.scenarioLive2dResourceManager.LoadCharacter(scenarioSnippetTalkCharacter.Character2dId);
						SetCharacterDepth(scenarioModelView2.Character2dId, global::Sekai.Live2D.ScenarioModelView.DrawOrder.Front);
						SetTalkCharacterLipSyncMode(scenarioModelView2, scenarioSnippetTalk);
					}
					if (num2 + 1 >= talkCharacters.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			ScenarioSnippetTalkVoice[] voices = scenarioSnippetTalk.Voices;
			string text = string.Empty;
			if (voices != null)
			{
				int num5 = voices.Length;
				if (num5 != 0 && IsPlayVoice && num5 >= 1)
				{
					int num6 = 0;
					long num7 = 0L;
					string text2 = default;
					while (true)
					{
						ScenarioSnippetTalkVoice scenarioSnippetTalkVoice;
						try
						{
							if ((uint)num6 >= (uint)num5)
							{
								text2 = text;
								throw new global::System.IndexOutOfRangeException();
							}
							scenarioSnippetTalkVoice = voices[(nint)num7];
							if (scenarioSnippetTalkVoice == null)
							{
								text2 = text;
								throw new global::System.NullReferenceException();
							}
							int character2dId2 = scenarioSnippetTalkVoice.Character2dId;
							switch (character2dId2)
							{
							case 900000:
							{
								ScenarioLive2dResourceManager scenarioLive2dResourceManager4 = this.scenarioLive2dResourceManager;
								if (scenarioLive2dResourceManager4 is not null)
								{
									text2 = text;
									global::Sekai.Live2D.ScenarioModelView[] allCharacters2 = scenarioLive2dResourceManager4.GetAllCharacters();
									if (allCharacters2 != null)
									{
										if (allCharacters2.Length >= 1)
										{
											global::CriWare.CriAtomExPlayback? criAtomExPlayback = null;
											global::CriWare.CriAtomExPlayback? criAtomExPlayback2 = null;
											global::CriWare.CriAtomExPlayback? refPlayback = null;
											global::CriWare.CriAtomExOutputAnalyzer refAnalyzer = null;
											bool flag = false;
											long num8 = 0L;
											while (true)
											{
												text2 = text;
												text2 = text;
												_003C_003Ec__DisplayClass225_0 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass225_0();
												if ((ulong)num8 < (ulong)(uint)allCharacters2.Length)
												{
													if (CS_0024_003C_003E8__locals6 != null)
													{
														CS_0024_003C_003E8__locals6.chara = allCharacters2[(nint)num8];
														text2 = text;
														string voiceId2 = scenarioSnippetTalkVoice.VoiceId;
														text2 = text;
														if (!string.IsNullOrEmpty(voiceId2))
														{
															global::Sekai.Scenario.ScenarioPlayerData scenarioPlayerData = playerData;
															if (flag)
															{
																if (scenarioPlayerData == null)
																{
																	text2 = text;
																	throw new global::System.NullReferenceException();
																}
																if (!scenarioPlayerData.IsSkipMode)
																{
																	global::Sekai.Live2D.ScenarioModelView scenarioModelView4 = CS_0024_003C_003E8__locals6.chara;
																	text2 = text;
																	global::Sekai.Live2D.ScenarioModel model = scenarioModelView4.Model;
																	text2 = text;
																	global::Sekai.Live2D.Live2DVoice voice = model.Voice;
																	text2 = text;
																	global::System.Action onFinished = () =>
																	{
																		CS_0024_003C_003E8__locals6.chara.Model.Voice.Reset(isBlend: true);
																	};
																	text2 = text;
																	text2 = text;
																	text2 = text;
																	voice.PlayReference(refAnalyzer, refPlayback, onFinished);
																}
															}
															else
															{
																if (scenarioPlayerData == null)
																{
																	text2 = text;
																	throw new global::System.NullReferenceException();
																}
																global::CriWare.CriAtomExPlayback? criAtomExPlayback3;
																if (scenarioPlayerData.IsSkipMode)
																{
																	criAtomExPlayback3 = criAtomExPlayback;
																	criAtomExPlayback2 = null;
																}
																else
																{
																	global::Sekai.Live2D.ScenarioModelView scenarioModelView5 = CS_0024_003C_003E8__locals6.chara;
																	text2 = text;
																	PlayVoice(scenarioSnippetTalkVoice, scenarioModelView5);
																	global::Sekai.Live2D.ScenarioModelView scenarioModelView6 = CS_0024_003C_003E8__locals6.chara;
																	if (scenarioModelView6 is null)
																	{
																		text2 = text;
																		throw new global::System.NullReferenceException();
																	}
																	global::Sekai.Live2D.ScenarioModel model2 = scenarioModelView6.Model;
																	if (model2 is null)
																	{
																		text2 = text;
																		throw new global::System.NullReferenceException();
																	}
																	global::Sekai.Live2D.Live2DVoice voice2 = model2.Voice;
																	if (voice2 == null)
																	{
																		text2 = text;
																		throw new global::System.NullReferenceException();
																	}
																	refAnalyzer = voice2.CurrentAnalyzer;
																	criAtomExPlayback2 = voice2.CurrentPlayback;
																	criAtomExPlayback = criAtomExPlayback2;
																	criAtomExPlayback3 = criAtomExPlayback2;
																}
																text = scenarioSnippetTalkVoice.VoiceId;
																refPlayback = criAtomExPlayback;
																criAtomExPlayback = criAtomExPlayback3;
															}
														}
														if (num8 + 1L >= allCharacters2.Length)
														{
															break;
														}
														long num9 = num8 + 1L;
														flag = criAtomExPlayback2.HasValue;
														num8 = num9;
														continue;
													}
													text2 = text;
													throw new global::System.NullReferenceException();
												}
												text2 = text;
												throw new global::System.IndexOutOfRangeException();
											}
										}
										goto IL_0de0;
									}
									text2 = text;
									throw new global::System.NullReferenceException();
								}
								text2 = text;
								throw new global::System.NullReferenceException();
							}
							default:
							{
								ScenarioLive2dResourceManager scenarioLive2dResourceManager2 = this.scenarioLive2dResourceManager;
								if (scenarioLive2dResourceManager2 is not null)
								{
									text2 = text;
									if (scenarioLive2dResourceManager2.IsLoadedCharacterFromAssetBundle(character2dId2))
									{
										ScenarioLive2dResourceManager scenarioLive2dResourceManager3 = this.scenarioLive2dResourceManager;
										if (scenarioLive2dResourceManager3 is not null)
										{
											int character2dId3 = scenarioSnippetTalkVoice.Character2dId;
											text2 = text;
											global::Sekai.Live2D.ScenarioModelView scenarioModelView3 = scenarioLive2dResourceManager3.LoadCharacter(character2dId3);
											string voiceId = scenarioSnippetTalkVoice.VoiceId;
											text2 = text;
											if (string.IsNullOrEmpty(voiceId))
											{
												goto IL_0de0;
											}
											text2 = text;
											PlayVoice(scenarioSnippetTalkVoice, scenarioModelView3);
											break;
										}
										text2 = text;
										throw new global::System.NullReferenceException();
									}
									text2 = text;
									PlayVoice(scenarioSnippetTalkVoice);
									break;
								}
								text2 = text;
								throw new global::System.NullReferenceException();
							}
							case 0:
								text2 = text;
								PlayVoice(scenarioSnippetTalkVoice);
								break;
							}
						}
						catch (global::System.Exception ex)
						{
							global::CP.LogUtility.LogError("なんらかの理由によりボイスを再生できない Exception:" + ex.Message);
							text = text2;
							break;
						}
						text = scenarioSnippetTalkVoice.VoiceId;
						IL_0de0:
						num5 = voices.Length;
						if (num6 + 1 >= num5)
						{
							break;
						}
						num7 = (uint)(num6 + 1);
						num6++;
					}
				}
			}
			string words = CreateFinalSerifBody(scenarioSnippetTalk.Body);
			CreateFinalSerifBody(scenarioSnippetTalk.Body);
			int character2dId4 = scenarioSnippetTalk.TalkCharacters[0].Character2dId;
			talkWindow.SetWordsInfo(character2dId4, scenarioSnippetTalk.WindowDisplayName, words, text, BookmarkSequenceId, TalkWindow.EmotionType.Normal, OnFinishTalkWindow, OnTalkWindowOnLetter, OnTalkWindowOnHalfLetter, scenarioSnippetTalk.WhenFinishCloseWindow);
			ScenarioSnippetTalkMotion[] motions = scenarioSnippetTalk.Motions;
			if (motions != null)
			{
				int num10 = motions.Length;
				if (num10 != 0 && !playerData.IsSkipMode)
				{
					int num11 = talkPlayMotionIndex;
					long num12 = (uint)num11;
					while (true)
					{
						if ((uint)num11 >= (uint)num10)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						ScenarioSnippetTalkMotion scenarioSnippetTalkMotion = motions[(nint)num12];
						if (scenarioSnippetTalkMotion.TimingSyncValue != 0f)
						{
							break;
						}
						if (this.scenarioLive2dResourceManager.IsLoadedCharacterFromAssetBundle(scenarioSnippetTalkMotion.Character2dId))
						{
							PlayTalkSnippetMotion(this.scenarioLive2dResourceManager.LoadCharacter(scenarioSnippetTalkMotion.Character2dId), scenarioSnippetTalkMotion);
						}
						int num13 = talkPlayMotionIndex;
						talkPlayMotionIndex = num13 + 1;
						motions = scenarioSnippetTalk.Motions;
						num10 = motions.Length;
						if (num13 + 1 >= num10)
						{
							break;
						}
						num11 = num13 + 1;
						num12 = (uint)(num13 + 1);
					}
					if (scenarioSnippetTalk.MotionChangeFrom == ScenarioSnippetTalk.MotionChangeFactor.PlayTime)
					{
						talkMotionTimingCoroutine = TalkMotionChangeSyncVoiceTime(talkingSnippet);
						StartCoroutine(talkMotionTimingCoroutine);
					}
				}
			}
			if (scenarioSnippetTalk.RequirePlayEffect)
			{
				try
				{
					ScenarioSnippetSpecialEffect[] specialEffectData = scenarioScene.SpecialEffectData;
					if (specialEffectData != null)
					{
						int effectReferenceIdx = scenarioSnippetTalk.EffectReferenceIdx;
						if (effectReferenceIdx < specialEffectData.Length)
						{
							ScenarioSnippetSpecialEffect specialEff = specialEffectData[effectReferenceIdx];
							global::CP.SystemUtility.StopCoroutine(this, talkingEffectCoroutine);
							talkingEffectCoroutine = PlayTalkEffect(snippet, specialEff);
							StartCoroutine(talkingEffectCoroutine);
						}
					}
				}
				catch (global::System.Exception exception)
				{
					global::CP.LogUtility.LogException(exception);
				}
			}
			if (scenarioSnippetTalk.RequirePlaySound)
			{
				try
				{
					ScenarioSnippetSound[] soundData = scenarioScene.SoundData;
					if (soundData != null)
					{
						int soundReferenceIdx = scenarioSnippetTalk.SoundReferenceIdx;
						if (soundReferenceIdx < soundData.Length)
						{
							ScenarioSnippetSound sound = soundData[soundReferenceIdx];
							global::CP.SystemUtility.StopCoroutine(this, talkingSoundCoroutine);
							talkingSoundCoroutine = PlayTalkSound(snippet, sound);
							StartCoroutine(talkingSoundCoroutine);
						}
					}
				}
				catch (global::System.Exception exception2)
				{
					global::CP.LogUtility.LogException(exception2);
				}
			}
			talkWindow.Play();
		}

		private string CreateFinalSerifBody(string bodyText)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.ExistsInstance)
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information == null)
				{
					return bodyText;
				}
				if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata == null)
				{
					return bodyText;
				}
				return bodyText.Replace("{{playerName}}", global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.name);
			}
			return bodyText;
		}

		private void PlayVoice(ScenarioSnippetTalkVoice scenarioSnippetTalkVoice, global::Sekai.Live2D.ScenarioModelView scenarioModelView = null)
		{
			if (!playerData.IsSkipMode)
			{
				bool flag = scenarioModelView == null;
				SoundManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
				if (flag)
				{
					instance.PlayVoice(scenarioSnippetTalkVoice.VoiceId, scenarioSnippetTalkVoice.Volume, null, OnFinishVoice);
					return;
				}
				instance.StopVoiceAll();
				scenarioModelView.Model.Voice.Play(scenarioSnippetTalkVoice.VoiceId, scenarioSnippetTalkVoice.Volume, OnFinishVoice);
			}
		}

		private global::System.Collections.IEnumerator PlayTalkEffect(ScenarioSnippet snippet, ScenarioSnippetSpecialEffect specialEff)
		{
			yield return new global::UnityEngine.WaitForSeconds(specialEff.Duration);
			PlayScenarioEffect(snippet, specialEff);
			talkingEffectCoroutine = null;
		}

		private global::System.Collections.IEnumerator PlayTalkSound(ScenarioSnippet snippet, ScenarioSnippetSound sound)
		{
			yield return new global::UnityEngine.WaitForSeconds(sound.Duration);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot(sound.Se);
			talkingSoundCoroutine = null;
		}

		private void OnFinishVoice()
		{
			talkWindow.IsFinishVoice = true;
		}

		private void PlayTalkSnippetMotion(global::Sekai.Live2D.ScenarioModelView motionChara, ScenarioSnippetTalkMotion tm)
		{
			if (!string.IsNullOrEmpty(tm.MotionName))
			{
				motionChara.Model.ChangeMotion(tm.MotionName);
			}
			ChangeModelFacial(motionChara, tm.FacialName);
		}

		private void StopTalkMotionTimingCoroutine()
		{
			global::CP.SystemUtility.StopCoroutine(this, talkMotionTimingCoroutine);
		}

		private global::System.Collections.IEnumerator TalkMotionChangeSyncVoiceTime(ScenarioSnippet snippet)
		{
			ScenarioSnippetTalk talkData = scenarioScene.TalkData[snippet.ReferenceIndex];
			float time = 0f;
			while (true)
			{
				ScenarioSnippetTalkMotion[] motions = talkData.Motions;
				if (talkPlayMotionIndex >= motions.Length)
				{
					break;
				}
				float num = time;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				ScenarioSnippetTalk scenarioSnippetTalk = talkData;
				time = num + deltaTime;
				ScenarioSnippetTalkMotion scenarioSnippetTalkMotion = scenarioSnippetTalk.Motions[talkPlayMotionIndex];
				if (!(num + deltaTime >= scenarioSnippetTalkMotion.TimingSyncValue))
				{
					yield return null;
					continue;
				}
				if (scenarioLive2dResourceManager.IsLoadedCharacterFromAssetBundle(scenarioSnippetTalkMotion.Character2dId))
				{
					PlayTalkSnippetMotion(scenarioLive2dResourceManager.LoadCharacter(scenarioSnippetTalkMotion.Character2dId), scenarioSnippetTalkMotion);
				}
				talkPlayMotionIndex++;
				yield return null;
			}
		}

		private void CheckAndChangeCostume(int characterId, string costumeType)
		{
			if (!scenarioLive2dResourceManager.IsLoadedCharacterFromAssetBundle(characterId))
			{
				return;
			}
			global::Sekai.Live2D.ScenarioModelView cosChara = scenarioLive2dResourceManager.LoadCharacter(characterId);
			if (!(cosChara.CostumeType != costumeType) || string.IsNullOrEmpty(costumeType))
			{
				return;
			}
			string resourceKey = ScenarioCharacterResourceSet.GetResourceKey(characterId, costumeType);
			if (scenarioLive2dResourceManager.IsLoadedAndInstantiateCharacter(characterId))
			{
				cosChara.FadeOpacity(0f, 0f, 0f, () =>
				{
					cosChara.CurrentDisplayStatus = global::Sekai.Live2D.ScenarioModelView.DisplayStatus.Hide;
				});
				scenarioLive2dResourceManager.ChangeCostume(characterId, resourceKey);
			}
		}

		private void AddBusyLayoutCharacter(int character2dId)
		{
			if (!busyLayoutCharacter.Contains(character2dId))
			{
				busyLayoutCharacter.Add(character2dId);
			}
		}

		private void RemoveBusyLayoutCharacter(int character2dId)
		{
			if (busyLayoutCharacter.Contains(character2dId))
			{
				busyLayoutCharacter.Remove(character2dId);
			}
		}

		private global::System.Collections.IEnumerator SnippetActionCharacterLayout(ScenarioSnippet snippet)
		{
			yield return StartCoroutine(WaitDelaySnippet(snippet, enableTapSkip: true));
			ScenarioSceneData scenarioSceneData = scenarioScene;
			ScenarioSnippet scenarioSnippet = snippet;
			ScenarioSnippetCharacterLayout layoutData = scenarioSceneData.LayoutData[scenarioSnippet.ReferenceIndex];
			float timer = 0f;
			while (busyLayoutCharacter.Contains(layoutData.Character2dId))
			{
				float num = timer;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				timer = num + deltaTime;
				if (!(num + deltaTime >= 3f))
				{
					yield return null;
					continue;
				}
				RemoveBusyLayoutCharacter(layoutData.Character2dId);
				break;
			}
			AddBusyLayoutCharacter(layoutData.Character2dId);
			ScenarioSnippetCharacterLayout scenarioSnippetCharacterLayout = layoutData;
			CheckAndChangeCostume(scenarioSnippetCharacterLayout.Character2dId, scenarioSnippetCharacterLayout.CostumeType);
			if (!string.IsNullOrEmpty(layoutData.MotionName))
			{
				if (scenarioLive2dResourceManager.IsLoadedCharacterFromAssetBundle(layoutData.Character2dId))
				{
					yield return StartCoroutine(WaitCharacterLoadedThroughTimeOut(layoutData.Character2dId, 3f));
				}
				if (scenarioLive2dResourceManager.IsLoadedCharacterFromAssetBundle(layoutData.Character2dId))
				{
					global::Sekai.Live2D.ScenarioModelView chara = scenarioLive2dResourceManager.LoadCharacter(layoutData.Character2dId);
					global::Sekai.Live2D.ScenarioModelView scenarioModelView = chara;
					if (scenarioModelView.CurrentDisplayStatus != global::Sekai.Live2D.ScenarioModelView.DisplayStatus.Appear)
					{
						scenarioLive2dResourceManager.AddCantUnloadCharacter2dId(scenarioModelView.Character2dId);
						chara.Model.IsRender = true;
						chara.Model.ChangeMotionForce(layoutData.MotionName, 0f);
						yield return null;
						chara.Model.IsRender = false;
						scenarioLive2dResourceManager.RemoveCantUnloadCharacter2dId(chara.Character2dId);
					}
					else
					{
						scenarioModelView.Model.ChangeMotion(layoutData.MotionName);
					}
				}
			}
			if (!string.IsNullOrEmpty(layoutData.FacialName) && scenarioLive2dResourceManager.IsLoadedCharacterFromAssetBundle(layoutData.Character2dId))
			{
				yield return StartCoroutine(WaitCharacterLoadedThroughTimeOut(layoutData.Character2dId, 3f));
			}
			ScenarioSnippetCharacterLayout scenarioSnippetCharacterLayout2 = layoutData;
			ScenarioSnippetCharacterLayout.ActionType type = scenarioSnippetCharacterLayout2.Type;
			if ((uint)type > 6u)
			{
				yield break;
			}
			ScenarioSnippetCharacterLayout scenarioSnippetCharacterLayout7;
			int character2dId2;
			ScenarioCharacterLayout.Side sideTo;
			float sideToOffsetX;
			global::System.Action onFinished;
			int value;
			ScenarioSnippetCharacterLayout.LayoutMoveSpeedType moveSpeedType;
			int num2;
			switch (type)
			{
			case ScenarioSnippetCharacterLayout.ActionType.Layer:
			{
				ChangeLayoutFacial(scenarioSnippetCharacterLayout2, isForce: false);
				RemoveBusyLayoutCharacter(layoutData.Character2dId);
				if (!scenarioLive2dResourceManager.IsLoadedCharacterFromAssetBundle(layoutData.Character2dId))
				{
					yield return StartCoroutine(WaitCharacterLoaded(layoutData.Character2dId, OnErrorCharacterLoaded));
				}
				global::Sekai.Live2D.ScenarioModelView chara = scenarioLive2dResourceManager.LoadCharacter(layoutData.Character2dId);
				ScenarioSnippetCharacterLayout scenarioSnippetCharacterLayout8 = layoutData;
				global::Sekai.Live2D.ScenarioModelView scenarioModelView2 = chara;
				SetupCharaLayoutDepth(scenarioSnippetCharacterLayout8.DepthType, scenarioModelView2, scenarioModelView2.Character2dId);
				break;
			}
			case ScenarioSnippetCharacterLayout.ActionType.ShakeX:
			case ScenarioSnippetCharacterLayout.ActionType.ShakeY:
				ChangeLayoutFacial(scenarioSnippetCharacterLayout2, isForce: false);
				if (!scenarioLive2dResourceManager.IsLoadedCharacterFromAssetBundle(layoutData.Character2dId))
				{
					yield return StartCoroutine(WaitCharacterLoaded(layoutData.Character2dId, OnErrorCharacterLoaded));
				}
				RemoveBusyLayoutCharacter(layoutData.Character2dId);
				SetCharacterShake(layoutData, snippet, OnFinishShakeCharacter);
				yield break;
			case ScenarioSnippetCharacterLayout.ActionType.Hide:
			{
				ChangeLayoutFacial(scenarioSnippetCharacterLayout2, isForce: false);
				ScenarioSnippetCharacterLayout scenarioSnippetCharacterLayout12 = layoutData;
				if (scenarioSnippetCharacterLayout12.SideFrom != ScenarioCharacterLayout.Side.None)
				{
					global::Sekai.Live2D.ScenarioModelView chara = scenarioLive2dResourceManager.LoadCharacter(scenarioSnippetCharacterLayout12.Character2dId);
					ScenarioSnippetCharacterLayout scenarioSnippetCharacterLayout13 = layoutData;
					chara.SetTransformData(GetScenarioCharacterTransformData(scenarioSnippetCharacterLayout13.SideFrom, scenarioSnippetCharacterLayout13.SideFromOffsetX));
					scenarioSnippetCharacterLayout12 = layoutData;
				}
				if (scenarioSnippetCharacterLayout12.SideTo != scenarioSnippetCharacterLayout12.SideFrom)
				{
					SetCharacterDepth(scenarioSnippetCharacterLayout12.Character2dId, global::Sekai.Live2D.ScenarioModelView.DrawOrder.Front);
					scenarioSnippetCharacterLayout12 = layoutData;
				}
				CharacterMoveTo(scenarioSnippetCharacterLayout12.Character2dId, scenarioSnippetCharacterLayout12.SideTo, scenarioSnippetCharacterLayout12.SideToOffsetX, scenarioSnippetCharacterLayout12.MoveSpeedType switch
				{
					ScenarioSnippetCharacterLayout.LayoutMoveSpeedType.Slow => 0.75f, 
					ScenarioSnippetCharacterLayout.LayoutMoveSpeedType.Fast => 0.33f, 
					_ => 0.5f, 
				}, null);
				ScenarioSnippetCharacterLayout scenarioSnippetCharacterLayout14 = layoutData;
				ScenarioCharacterLayout.Side sideFrom = scenarioSnippetCharacterLayout14.SideFrom;
				ScenarioCharacterLayout.Side sideTo2 = scenarioSnippetCharacterLayout14.SideTo;
				float num3 = timeMultiplierInSkipMode;
				float delay = ((sideFrom != sideTo2) ? (num3 * scenarioSnippetCharacterLayout14.MoveSpeedType switch
				{
					ScenarioSnippetCharacterLayout.LayoutMoveSpeedType.Slow => 0.75f, 
					ScenarioSnippetCharacterLayout.LayoutMoveSpeedType.Fast => 0.33f, 
					_ => 0.5f, 
				} + -0.1f) : (num3 * 0.15f));
				RemoveBusyLayoutCharacter(scenarioSnippetCharacterLayout14.Character2dId);
				HideCharacter(layoutData.Character2dId, delay, () =>
				{
					FinishSnippet(snippet);
				});
				yield break;
			}
			case ScenarioSnippetCharacterLayout.ActionType.Apper:
			{
				ChangeLayoutFacial(scenarioSnippetCharacterLayout2, isForce: true);
				if (!scenarioLive2dResourceManager.IsLoadedCharacterFromAssetBundle(layoutData.Character2dId))
				{
					yield return StartCoroutine(WaitCharacterLoaded(layoutData.Character2dId, OnErrorCharacterLoaded));
				}
				RemoveBusyLayoutCharacter(layoutData.Character2dId);
				ScenarioSnippetCharacterLayout scenarioSnippetCharacterLayout6 = layoutData;
				AppearCharacter(scenarioSnippetCharacterLayout6.Character2dId, scenarioSnippetCharacterLayout6.SideFrom, scenarioSnippetCharacterLayout6.SideFromOffsetX, () =>
				{
					FinishSnippet(snippet);
				});
				scenarioSnippetCharacterLayout7 = layoutData;
				ScenarioSnippetCharacterLayout.LayoutDepthType depthType = scenarioSnippetCharacterLayout7.DepthType;
				int character2dId;
				global::Sekai.Live2D.ScenarioModelView.DrawOrder order;
				global::Sekai.Live2D.ScenarioModelView.DrawOrder order2;
				if (depthType != ScenarioSnippetCharacterLayout.LayoutDepthType.Front)
				{
					if (depthType != ScenarioSnippetCharacterLayout.LayoutDepthType.Back)
					{
						goto IL_10b7;
					}
					character2dId = scenarioSnippetCharacterLayout7.Character2dId;
					order = global::Sekai.Live2D.ScenarioModelView.DrawOrder.Back;
					order2 = global::Sekai.Live2D.ScenarioModelView.DrawOrder.Back;
				}
				else
				{
					character2dId = scenarioSnippetCharacterLayout7.Character2dId;
					order = global::Sekai.Live2D.ScenarioModelView.DrawOrder.Front;
					order2 = global::Sekai.Live2D.ScenarioModelView.DrawOrder.Front;
				}
				LockCharacterDepth(character2dId, order);
				SetCharacterDepth(layoutData.Character2dId, order2);
				scenarioSnippetCharacterLayout7 = layoutData;
				goto IL_10b7;
			}
			case ScenarioSnippetCharacterLayout.ActionType.Move:
			{
				ChangeLayoutFacial(scenarioSnippetCharacterLayout2, isForce: false);
				ScenarioSnippetCharacterLayout scenarioSnippetCharacterLayout9 = layoutData;
				if (scenarioSnippetCharacterLayout9.SideFrom != ScenarioCharacterLayout.Side.None)
				{
					global::Sekai.Live2D.ScenarioModelView chara = scenarioLive2dResourceManager.LoadCharacter(scenarioSnippetCharacterLayout9.Character2dId);
					ScenarioSnippetCharacterLayout scenarioSnippetCharacterLayout10 = layoutData;
					chara.SetTransformData(GetScenarioCharacterTransformData(scenarioSnippetCharacterLayout10.SideFrom, scenarioSnippetCharacterLayout10.SideFromOffsetX));
					scenarioSnippetCharacterLayout9 = layoutData;
				}
				SetCharacterDepth(scenarioSnippetCharacterLayout9.Character2dId, global::Sekai.Live2D.ScenarioModelView.DrawOrder.Front);
				RemoveBusyLayoutCharacter(layoutData.Character2dId);
				ScenarioSnippetCharacterLayout scenarioSnippetCharacterLayout11 = layoutData;
				character2dId2 = scenarioSnippetCharacterLayout11.Character2dId;
				sideTo = scenarioSnippetCharacterLayout11.SideTo;
				sideToOffsetX = scenarioSnippetCharacterLayout11.SideToOffsetX;
				ScenarioSnippetCharacterLayout.LayoutMoveSpeedType moveSpeedType2 = scenarioSnippetCharacterLayout11.MoveSpeedType;
				onFinished = () =>
				{
					FinishSnippet(snippet);
				};
				value = moveSpeedType2 switch
				{
					ScenarioSnippetCharacterLayout.LayoutMoveSpeedType.Slow => 1061158912, 
					ScenarioSnippetCharacterLayout.LayoutMoveSpeedType.Fast => 1051260355, 
					_ => 1056964608, 
				};
				goto IL_1333;
			}
			default:
				{
					RemoveBusyLayoutCharacter(scenarioSnippetCharacterLayout2.Character2dId);
					ScenarioSnippetCharacterLayout scenarioSnippetCharacterLayout3 = layoutData;
					if (scenarioSnippetCharacterLayout3.SideFrom == ScenarioCharacterLayout.Side.None)
					{
						break;
					}
					global::Sekai.Live2D.ScenarioModelView chara = scenarioLive2dResourceManager.LoadCharacter(scenarioSnippetCharacterLayout3.Character2dId);
					global::Sekai.Live2D.ScenarioModelView.DisplayStatus currentDisplayStatus = chara.CurrentDisplayStatus;
					ScenarioSnippetCharacterLayout scenarioSnippetCharacterLayout4 = layoutData;
					if ((uint)currentDisplayStatus <= 1u)
					{
						ChangeLayoutFacial(scenarioSnippetCharacterLayout4, isForce: true);
						ScenarioSnippetCharacterLayout scenarioSnippetCharacterLayout5 = layoutData;
						AppearCharacter(scenarioSnippetCharacterLayout5.Character2dId, scenarioSnippetCharacterLayout5.SideFrom, scenarioSnippetCharacterLayout5.SideFromOffsetX, () =>
						{
							FinishSnippet(snippet);
						});
						SetCharacterDepth(chara.Character2dId, global::Sekai.Live2D.ScenarioModelView.DrawOrder.Front);
						yield break;
					}
					chara.SetTransformData(GetScenarioCharacterTransformData(scenarioSnippetCharacterLayout4.SideFrom, scenarioSnippetCharacterLayout4.SideFromOffsetX));
					break;
				}
				IL_10b7:
				moveSpeedType = scenarioSnippetCharacterLayout7.MoveSpeedType;
				character2dId2 = scenarioSnippetCharacterLayout7.Character2dId;
				sideTo = scenarioSnippetCharacterLayout7.SideTo;
				sideToOffsetX = scenarioSnippetCharacterLayout7.SideToOffsetX;
				num2 = moveSpeedType switch
				{
					ScenarioSnippetCharacterLayout.LayoutMoveSpeedType.Slow => 1061158912, 
					ScenarioSnippetCharacterLayout.LayoutMoveSpeedType.Fast => 1051260355, 
					_ => 1056964608, 
				};
				onFinished = null;
				value = num2;
				goto IL_1333;
				IL_1333:
				CharacterMoveTo(character2dId2, sideTo, sideToOffsetX, global::System.BitConverter.Int32BitsToSingle(value), onFinished);
				yield break;
			}
			FinishSnippet(snippet);
		}

		private void SetupCharaLayoutDepth(ScenarioSnippetCharacterLayout.LayoutDepthType depthType, global::Sekai.Live2D.ScenarioModelView view, int character2dId)
		{
			global::Sekai.Live2D.ScenarioModelView.DrawOrder order;
			switch (depthType)
			{
			default:
				return;
			case ScenarioSnippetCharacterLayout.LayoutDepthType.Reset:
				ResetCharacterDepth(view);
				return;
			case ScenarioSnippetCharacterLayout.LayoutDepthType.Back:
				LockCharacterDepth(character2dId, global::Sekai.Live2D.ScenarioModelView.DrawOrder.Back);
				order = global::Sekai.Live2D.ScenarioModelView.DrawOrder.Back;
				break;
			case ScenarioSnippetCharacterLayout.LayoutDepthType.Front:
				LockCharacterDepth(character2dId, global::Sekai.Live2D.ScenarioModelView.DrawOrder.Front);
				order = global::Sekai.Live2D.ScenarioModelView.DrawOrder.Front;
				break;
			}
			SetCharacterDepth(character2dId, order);
		}

		private void SetCharacterShake(ScenarioSnippetCharacterLayout layoutData, ScenarioSnippet snippet, global::System.Action<global::Sekai.Live2D.ScenarioModelView> onFinished)
		{
			global::Sekai.Live2D.ScenarioModelView chara = scenarioLive2dResourceManager.LoadCharacter(layoutData.Character2dId);
			chara.ShakePosition = global::UnityEngine.Vector3.zero;
			chara.RefSnippet = snippet;
			ScenarioSnippetCharacterLayout.ActionType type = layoutData.Type;
			float duration;
			float strength;
			if (type != ScenarioSnippetCharacterLayout.ActionType.ShakeY && type != ScenarioSnippetCharacterLayout.ActionType.ShakeX)
			{
				duration = 0.25f;
				strength = 1f;
			}
			else
			{
				switch (layoutData.MoveSpeedType)
				{
				default:
					duration = 0.25f;
					strength = 1f;
					break;
				case ScenarioSnippetCharacterLayout.LayoutMoveSpeedType.Fast:
					duration = 0.75f;
					strength = 3f;
					break;
				case ScenarioSnippetCharacterLayout.LayoutMoveSpeedType.Normal:
					duration = 0.5f;
					strength = 2f;
					break;
				}
			}
			chara.ShakeTargetObject.transform.DOShakePosition(duration, strength).OnComplete(() =>
			{
				global::CP.SystemUtility.SafeCallback(onFinished, chara);
			});
		}

		private void OnFinishShakeCharacter(global::Sekai.Live2D.ScenarioModelView chara)
		{
			chara.ShakePosition = global::UnityEngine.Vector3.zero;
			FinishSnippet(chara.RefSnippet);
		}

		private global::System.Collections.IEnumerator SnippetActionInputName(ScenarioSnippet snippet)
		{
			yield return StartCoroutine(WaitDelaySnippet(snippet));
			ShowInputNameDialog(() =>
			{
				FinishSnippet(snippet);
				inputNameDialog = null;
			});
			global::Sekai.Scenario.ScenarioPlayerData scenarioPlayerData = playerData;
			if (scenarioPlayerData != null)
			{
				if (scenarioPlayerData.IsAutoMode)
				{
					OnClickAutoMode();
					scenarioPlayerData = playerData;
				}
				if (scenarioPlayerData.IsSkipMode)
				{
					OnClickSkipMode();
				}
			}
			HideTalkLogWindow();
		}

		private void ShowInputNameDialog(global::System.Action onFinishedInputName)
		{
			inputNameDialog = ScreenManager.Instance.Show1ButtonDialog<InputNameDialog>(DialogType.InputNameDialog, onFinishedInputName, DisplayLayerType.Layer_Dialog, DialogSize.Manual, allowCloseExternal: false);
			inputNameDialog.Setup(string.Empty);
		}

		private global::System.Collections.IEnumerator SnippetActionChangeMotion(ScenarioSnippet snippet)
		{
			yield return StartCoroutine(WaitDelaySnippet(snippet));
			SnippetParam snippetParam = GetSnippetParam(snippet);
			if (snippetParam == null || snippetParam.Status != SnippetParam.SnippetStatus.Abort)
			{
				ScenarioSnippetCharacterLayout scenarioSnippetCharacterLayout = scenarioScene.LayoutData[snippet.ReferenceIndex];
				if (scenarioLive2dResourceManager.IsLoadedCharacterFromAssetBundle(scenarioSnippetCharacterLayout.Character2dId))
				{
					global::Sekai.Live2D.ScenarioModelView scenarioModelView = scenarioLive2dResourceManager.LoadCharacter(scenarioSnippetCharacterLayout.Character2dId);
					if (!string.IsNullOrEmpty(scenarioSnippetCharacterLayout.MotionName))
					{
						scenarioModelView.Model.ChangeMotion(scenarioSnippetCharacterLayout.MotionName);
					}
					ChangeModelFacial(scenarioModelView, scenarioSnippetCharacterLayout.FacialName);
					if ((uint)scenarioSnippetCharacterLayout.Type >> 1 << 1 == 4)
					{
						SetCharacterShake(scenarioSnippetCharacterLayout, snippet, OnCharacterMotionShakeFinished);
					}
				}
			}
			FinishSnippet(snippet);
		}

		private void OnCharacterMotionShakeFinished(global::Sekai.Live2D.ScenarioModelView chara)
		{
			chara.ShakePosition = global::UnityEngine.Vector3.zero;
		}

		private void ChangeLayoutFacial(ScenarioSnippetCharacterLayout layoutData, bool isForce)
		{
			if (!string.IsNullOrEmpty(layoutData.FacialName))
			{
				global::Sekai.Live2D.ScenarioModelView chara = scenarioLive2dResourceManager.LoadCharacter(layoutData.Character2dId);
				string facialName = layoutData.FacialName;
				if (isForce)
				{
					ChangeModelFacialForce(chara, facialName);
				}
				else
				{
					ChangeModelFacial(chara, facialName);
				}
			}
		}

		private void ChangeModelFacial(global::Sekai.Live2D.ScenarioModelView chara, string facialName)
		{
			if (string.IsNullOrEmpty(facialName))
			{
				chara.Model.RemoveFacial(0.25f);
			}
			else if (facialName != "default")
			{
				chara.Model.ChangeFacial(facialName);
			}
		}

		private void ChangeModelFacialForce(global::Sekai.Live2D.ScenarioModelView chara, string facialName)
		{
			if (string.IsNullOrEmpty(facialName))
			{
				global::UnityEngine.Debug.LogWarning("指定された表情は存在しませんでした" + facialName + " 表情をOFFします");
				chara.Model.RemoveFacial(0f);
			}
			else if (facialName != "default")
			{
				chara.Model.ChangeFacialForce(facialName);
			}
		}

		private global::System.Collections.IEnumerator SnippetActionSpecialEffect(ScenarioSnippet snippet)
		{
			yield return StartCoroutine(WaitDelaySnippet(snippet, enableTapSkip: true));
			ScenarioSnippetSpecialEffect sEff = scenarioScene.SpecialEffectData[snippet.ReferenceIndex];
			ScenarioSnippetSpecialEffect scenarioSnippetSpecialEffect = sEff;
			global::Sekai.Scenario.ScenarioPlayerData scenarioPlayerData = playerData;
			float duration = scenarioSnippetSpecialEffect.Duration;
			float num = (scenarioPlayerData.IsSkipMode ? (duration * timeMultiplierInSkipMode) : duration);
			ScenarioSnippetSpecialEffect.SpecialEffectType effectType = scenarioSnippetSpecialEffect.EffectType;
			if ((uint)(effectType + -1) <= 44u)
			{
				string message;
				global::UnityEngine.GameObject prefab;
				ColorFader colorFader;
				global::System.Action onFinish;
				float r;
				float g;
				float b;
				float a;
				float delay;
				ScenarioSideFadePlayer scenarioSideFadePlayer;
				global::System.Action onFinished;
				ScenarioSideFadePlayer.FadeType fadeType;
				float x;
				float y;
				float z;
				float x2;
				float y2;
				float z2;
				float influence;
				global::Cysharp.Threading.Tasks.UniTask task;
				WaitSkipCallBackParam waitSkipCallBackParam;
				global::DG.Tweening.Tweener obj;
				switch (effectType + -1)
				{
				case ScenarioSnippetSpecialEffect.SpecialEffectType.BackGroundBlur:
				{
					ScenarioSnippetSpecialEffect.DollyZoomParams dollyZoomParams = new ScenarioSnippetSpecialEffect.DollyZoomParams(scenarioSnippetSpecialEffect.StringVal);
					if (!dollyZoomParams.hasZoom)
					{
						global::CP.LogUtility.LogError("ドリーズームのZoomパラメータが不正です。Zoomパラメータは必須のため、エフェクトを適用せずスニペットを終了します。");
						break;
					}
					global::DG.Tweening.Ease ease = (string.IsNullOrEmpty(sEff.StringValSub) ? global::DG.Tweening.Ease.Linear : ((!global::System.Enum.TryParse<global::DG.Tweening.Ease>(sEff.StringValSub, ignoreCase: true, out var result4)) ? global::DG.Tweening.Ease.Linear : result4));
					dollyZoomTweener?.Kill(complete: true);
					global::UnityEngine.Transform parent2 = backgroundImage.transform.parent;
					float duration2 = sEff.Duration;
					float y3 = global::UnityEngine.Vector3.one.y;
					float z3 = global::UnityEngine.Vector3.one.z;
					float x3 = global::UnityEngine.Vector3.one.x;
					dollyZoomTweener = parent2.DOScale(new global::UnityEngine.Vector3
					{
						x = dollyZoomParams.zoom * x3,
						y = dollyZoomParams.zoom * y3,
						z = dollyZoomParams.zoom * z3
					}, duration2).SetEase(ease);
					float num2 = (dollyZoomParams.hasDist ? (dollyZoomParams.hasZoom ? (dollyZoomParams.dist * -(dollyZoomParams.zoom + -1f)) : 0f) : 0f);
					if (dollyZoomParams.ShouldClearBlur(num2))
					{
						dollyZoomBlurTweener?.Kill(complete: true);
						dollyZoomDistortionTweener?.Kill(complete: true);
						if (dollyZoomBlurMaterial != null)
						{
							dollyZoomBlurMaterial.SetFloat("_SamplingDistance", 0f);
							dollyZoomBlurMaterial.SetFloat("_DistortionStrength", 0f);
						}
						if (backgroundImage.material == dollyZoomBlurMaterial)
						{
							if (isBackGroundBlurActive && backgroundBlurMaterial != null)
							{
								backgroundImage.material = backgroundBlurMaterial;
							}
							else
							{
								backgroundImage.material = null;
							}
						}
					}
					else
					{
						global::UnityEngine.Material orCreateDollyZoomMaterial = GetOrCreateDollyZoomMaterial();
						if (orCreateDollyZoomMaterial != null)
						{
							backgroundImage.material = orCreateDollyZoomMaterial;
							dollyZoomBlurTweener?.Kill(complete: true);
							dollyZoomBlurTweener = global::DG.Tweening.ShortcutExtensions.DOFloat(orCreateDollyZoomMaterial, dollyZoomParams.hasBlur ? dollyZoomParams.blur : 0f, "_SamplingDistance", sEff.Duration).SetEase(ease);
							dollyZoomDistortionTweener?.Kill(complete: true);
							dollyZoomDistortionTweener = orCreateDollyZoomMaterial.DOFloat(num2, "_DistortionStrength", sEff.Duration).SetEase(ease);
						}
					}
					break;
				}
				case ScenarioSnippetSpecialEffect.SpecialEffectType.CameraZoom:
				{
					if (bool.TryParse(scenarioSnippetSpecialEffect.StringVal, out var result5))
					{
						if (result5)
						{
							if (backgroundBlurMaterial == null)
							{
								backgroundBlurMaterial = global::UnityEngine.Resources.Load<global::UnityEngine.Material>("Materials/UI/UIGaussianBlur");
							}
							backgroundImage.material = backgroundBlurMaterial;
							isBackGroundBlurActive = true;
						}
						else
						{
							backgroundImage.material = null;
							isBackGroundBlurActive = false;
						}
					}
					else
					{
						global::UnityEngine.Debug.LogError("ブラー設定が不正です");
					}
					break;
				}
				case ScenarioSnippetSpecialEffect.SpecialEffectType.CameraMove:
				{
					if (float.TryParse(scenarioSnippetSpecialEffect.StringVal, out var result3))
					{
						cameraZoomTweener?.Kill(complete: true);
						cameraZoomTweener = scenarioRoot.transform.DOScale(duration: sEff.Duration, endValue: result3).OnComplete(() =>
						{
							FinishSnippet(snippet);
						});
						yield break;
					}
					message = "ズーム数値が不正です";
					goto IL_0ee2;
				}
				case ScenarioSnippetSpecialEffect.SpecialEffectType.SekaiOut3anv:
				{
					string[] array = scenarioSnippetSpecialEffect.StringVal.Split(',');
					if (array.Length != 2)
					{
						global::UnityEngine.Debug.LogError("座標設定が不正です");
					}
					if (float.TryParse(array[0], out var result) && float.TryParse(array[1], out var result2))
					{
						global::UnityEngine.Vector3 localPosition = studio.StudioCamera.transform.localPosition;
						studio.StudioCamera.CameraMove(duration: sEff.Duration, onFinished: () =>
						{
							FinishSnippet(snippet);
						}, position: new global::UnityEngine.Vector3
						{
							x = result,
							y = result2,
							z = localPosition.z
						});
						yield break;
					}
					message = "座標設定が不正です";
					goto IL_0ee2;
				}
				case ScenarioSnippetSpecialEffect.SpecialEffectType.SekaiIn3anv:
					frontCoverFader.Play(onFinish: () =>
					{
						FinishSnippet(snippet);
					}, targetColor: new global::UnityEngine.Color
					{
						r = 1f,
						g = 1f,
						b = 1f,
						a = 1f
					}, delay: 0.5f, duration: num);
					prefab = sekaiTransitionPrefab3anv;
					goto IL_163d;
				case ScenarioSnippetSpecialEffect.SpecialEffectType.BlurOut:
					frontCoverFader.Set(new global::UnityEngine.Color
					{
						r = 1f,
						g = 1f,
						b = 1f,
						a = 1f
					});
					colorFader = frontCoverFader;
					onFinish = () =>
					{
						FinishSnippet(snippet);
					};
					r = 1f;
					g = 1f;
					b = 1f;
					a = 0f;
					delay = 0.25f;
					goto IL_2699;
				case ScenarioSnippetSpecialEffect.SpecialEffectType.BlurIn:
					studio.StudioCamera.BlurOut(duration, () =>
					{
						FinishSnippet(snippet);
					});
					yield break;
				case ScenarioSnippetSpecialEffect.SpecialEffectType.MusicVideo:
					studio.StudioCamera.BlurIn(duration, () =>
					{
						FinishSnippet(snippet);
					});
					yield break;
				case ScenarioSnippetSpecialEffect.SpecialEffectType.BottomOut:
					PlayMusicVideo(snippet, scenarioSnippetSpecialEffect);
					yield break;
				case ScenarioSnippetSpecialEffect.SpecialEffectType.BottomIn:
					SetupSideFadePlayer();
					scenarioSideFadePlayer = sideFadePlayer;
					onFinished = () =>
					{
						FinishSnippet(snippet);
					};
					fadeType = ScenarioSideFadePlayer.FadeType.BottomOut;
					goto IL_134d;
				case ScenarioSnippetSpecialEffect.SpecialEffectType.TopOut:
					SetupSideFadePlayer();
					scenarioSideFadePlayer = sideFadePlayer;
					onFinished = () =>
					{
						FinishSnippet(snippet);
					};
					fadeType = ScenarioSideFadePlayer.FadeType.BottomIn;
					goto IL_134d;
				case ScenarioSnippetSpecialEffect.SpecialEffectType.TopIn:
					SetupSideFadePlayer();
					scenarioSideFadePlayer = sideFadePlayer;
					onFinished = () =>
					{
						FinishSnippet(snippet);
					};
					fadeType = ScenarioSideFadePlayer.FadeType.TopOut;
					goto IL_134d;
				case ScenarioSnippetSpecialEffect.SpecialEffectType.RightOut:
					SetupSideFadePlayer();
					scenarioSideFadePlayer = sideFadePlayer;
					onFinished = () =>
					{
						FinishSnippet(snippet);
					};
					fadeType = ScenarioSideFadePlayer.FadeType.TopIn;
					goto IL_134d;
				case ScenarioSnippetSpecialEffect.SpecialEffectType.RightIn:
					SetupSideFadePlayer();
					scenarioSideFadePlayer = sideFadePlayer;
					onFinished = () =>
					{
						FinishSnippet(snippet);
					};
					fadeType = ScenarioSideFadePlayer.FadeType.RightOut;
					goto IL_134d;
				case ScenarioSnippetSpecialEffect.SpecialEffectType.LeftOut:
					SetupSideFadePlayer();
					scenarioSideFadePlayer = sideFadePlayer;
					onFinished = () =>
					{
						FinishSnippet(snippet);
					};
					fadeType = ScenarioSideFadePlayer.FadeType.RightIn;
					goto IL_134d;
				case ScenarioSnippetSpecialEffect.SpecialEffectType.LeftIn:
					SetupSideFadePlayer();
					scenarioSideFadePlayer = sideFadePlayer;
					onFinished = () =>
					{
						FinishSnippet(snippet);
					};
					fadeType = ScenarioSideFadePlayer.FadeType.LeftOut;
					goto IL_134d;
				case ScenarioSnippetSpecialEffect.SpecialEffectType.SepiaOut:
					SetupSideFadePlayer();
					scenarioSideFadePlayer = sideFadePlayer;
					onFinished = () =>
					{
						FinishSnippet(snippet);
					};
					fadeType = ScenarioSideFadePlayer.FadeType.LeftIn;
					goto IL_134d;
				case ScenarioSnippetSpecialEffect.SpecialEffectType.SepiaIn:
					if (studio.StudioCamera is null)
					{
						throw new global::System.NullReferenceException();
					}
					goto IL_1b22;
				case ScenarioSnippetSpecialEffect.SpecialEffectType.StopShakeWindow:
					if (studio.StudioCamera is null)
					{
						throw new global::System.NullReferenceException();
					}
					x = 0.298912f;
					y = 0.586611f;
					z = 0.114478f;
					x2 = 1.07f;
					y2 = 0.74f;
					z2 = 0.43f;
					influence = 0.75f;
					goto IL_1baa;
				case ScenarioSnippetSpecialEffect.SpecialEffectType.StopShakeScreen:
					OnFinishShakeWindow(snippet);
					yield break;
				case ScenarioSnippetSpecialEffect.SpecialEffectType.FullScreenText:
				{
					global::DG.Tweening.Tweener tweener2 = screenShakeTweener;
					if (tweener2 != null && tweener2.IsActive())
					{
						tweener2.Kill(complete: true);
					}
					OnFinishShakeScreen(snippet);
					yield break;
				}
				case ScenarioSnippetSpecialEffect.SpecialEffectType.SimpleSelectable:
					task = PlayFullScreenText(snippet, scenarioSnippetSpecialEffect);
					goto IL_18ad;
				case ScenarioSnippetSpecialEffect.SpecialEffectType.AttachCharacterShader:
					ShowSimpleSelectable(snippet, scenarioSnippetSpecialEffect);
					yield break;
				case ScenarioSnippetSpecialEffect.SpecialEffectType.SekaiOut:
					StartCoroutine(SpecialEffectChangeCharacterShader(snippet, scenarioSnippetSpecialEffect));
					yield break;
				case ScenarioSnippetSpecialEffect.SpecialEffectType.SekaiIn:
					frontCoverFader.Play(onFinish: () =>
					{
						FinishSnippet(snippet);
					}, targetColor: new global::UnityEngine.Color
					{
						r = 1f,
						g = 1f,
						b = 1f,
						a = 1f
					}, delay: 0.5f, duration: num);
					prefab = sekaiTransitionPrefab;
					goto IL_163d;
				case ScenarioSnippetSpecialEffect.SpecialEffectType.Movie:
					frontCoverFader.Set(new global::UnityEngine.Color
					{
						r = 1f,
						g = 1f,
						b = 1f,
						a = 1f
					});
					colorFader = frontCoverFader;
					onFinish = () =>
					{
						FinishSnippet(snippet);
					};
					r = 1f;
					g = 1f;
					b = 1f;
					a = 0f;
					delay = 0.25f;
					goto IL_2699;
				case ScenarioSnippetSpecialEffect.SpecialEffectType.PlaceInfo:
				{
					global::Sekai.Live2D.ScenarioModelView[] allCharacters = scenarioLive2dResourceManager.GetAllCharacters();
					if (allCharacters.Length >= 1)
					{
						long num3 = 0L;
						int num4 = 0;
						while (true)
						{
							global::Sekai.Live2D.ScenarioModelView scenarioModelView = allCharacters[(nint)num3];
							if (scenarioModelView.CurrentDisplayStatus == global::Sekai.Live2D.ScenarioModelView.DisplayStatus.Appear)
							{
								HideCharacter(scenarioModelView.Character2dId, 0f, null);
							}
							if (num4 + 1 >= allCharacters.Length)
							{
								break;
							}
							num3 = (uint)(num4 + 1);
							num4++;
						}
					}
					task = PlayMovie(fadeOutStart: true, snippet, sEff);
					goto IL_18ad;
				}
				case ScenarioSnippetSpecialEffect.SpecialEffectType.ChangeBackgroundStill:
					placeInfo.Show(scenarioSnippetSpecialEffect.StringVal, null);
					break;
				case ScenarioSnippetSpecialEffect.SpecialEffectType.PlayScenarioEffect:
				{
					FinishSnippet(snippet);
					float duration4 = sEff.Duration;
					if (duration4 > 0f)
					{
						yield return StartCoroutine(WaitDelay(duration4));
					}
					StopScenarioEffect(snippet, sEff);
					yield break;
				}
				case ScenarioSnippetSpecialEffect.SpecialEffectType.AmbientColorNight:
				{
					FinishSnippet(snippet);
					float duration3 = sEff.Duration;
					if (duration3 > 0f)
					{
						yield return StartCoroutine(WaitDelay(duration3));
					}
					PlayScenarioEffect(snippet, sEff);
					yield break;
				}
				case ScenarioSnippetSpecialEffect.SpecialEffectType.ChangeCardStill:
				case ScenarioSnippetSpecialEffect.SpecialEffectType.AmbientColorNormal:
				case ScenarioSnippetSpecialEffect.SpecialEffectType.AmbientColorEvening:
					SetAmbientColor(effectType);
					break;
				case ScenarioSnippetSpecialEffect.SpecialEffectType.FlashbackIn:
					if (studio.StudioCamera is null)
					{
						throw new global::System.NullReferenceException();
					}
					goto IL_1b22;
				case ScenarioSnippetSpecialEffect.SpecialEffectType.Telop:
					if (studio.StudioCamera is null)
					{
						throw new global::System.NullReferenceException();
					}
					x = 0.5f;
					y = 0.5f;
					z = 0.5f;
					x2 = 0.5f;
					y2 = 0.5f;
					z2 = 0.5f;
					influence = 0.5f;
					goto IL_1baa;
				case ScenarioSnippetSpecialEffect.SpecialEffectType.ChangeBackground:
				{
					if (menu != null)
					{
						BookMarkService bookMarkService = this.bookMarkService;
						if (bookMarkService != null)
						{
							int talkId = BookmarkSequenceId;
							int storyEpisodeId = EpisodeId;
							playerData.IsSettingBookMark = bookMarkService.CreatedBookMark(talkId, storyEpisodeId);
							menu.Refresh(playerData);
						}
					}
					if (telopPlayer == null)
					{
						telopPlayer = global::CP.GameObjectUtility.Instantiate<ScenarioTelopPlayer>(telopPlayerPrefab, uiCenterLayer, "TelopPlayer");
						telopPlayer.transform.SetAsFirstSibling();
						if (talkWindow != null)
						{
							talkWindow.transform.SetAsFirstSibling();
						}
					}
					telopPlayer.Initialize();
					if (telopPlayer != null)
					{
						global::Sekai.Scenario.ScenarioPlayerData scenarioPlayerData2 = playerData;
						ScenarioTelopPlayer scenarioTelopPlayer = telopPlayer;
						scenarioTelopPlayer.IsAuto = scenarioPlayerData2.IsAutoMode;
						scenarioTelopPlayer.IsSkip = scenarioPlayerData2.IsSkipMode;
					}
					string stringVal = sEff.StringVal;
					telopPlayer.Play(stringVal, () =>
					{
						FinishSnippet(snippet);
					});
					yield break;
				}
				case ScenarioSnippetSpecialEffect.SpecialEffectType.ShakeWindow:
					ShowBackground(BgType.Background, AssetBundleNames.GetScenarioBackgroundName(scenarioSnippetSpecialEffect.StringVal), sEff.StringValSub, () =>
					{
						FinishSnippet(snippet);
					}, sEff.Duration);
					yield break;
				case ScenarioSnippetSpecialEffect.SpecialEffectType.ShakeScreen:
					SafeStopWindowShakeEffect();
					if (num < 3600f)
					{
						if (inputtedWaitSkip)
						{
							break;
						}
						windowShakeTweener = talkWindow.ShakeWindow(num);
						windowShakeTweener.OnComplete(() =>
						{
							OnFinishShakeWindow(snippet);
						});
						waitSkipCallBackParam = RegisterWaitSkipCallBack(snippet, (WaitSkipCallBackParam waitSkipCallBackParam2) =>
						{
							try
							{
								object obj2 = waitSkipCallBackParam2.Obj;
								if (obj2 != null && obj2 is global::DG.Tweening.Tweener)
								{
									global::DG.Tweening.Tweener t = obj2 as global::DG.Tweening.Tweener;
									if (t.IsActive())
									{
										t.Kill(complete: true);
									}
								}
							}
							catch (global::System.Exception exception)
							{
								global::CP.LogUtility.LogException(exception);
							}
						});
						obj = windowShakeTweener;
						goto IL_23ad;
					}
					WindowShakeInfinity();
					break;
				case ScenarioSnippetSpecialEffect.SpecialEffectType.WhiteOut:
				{
					global::DG.Tweening.Tweener tweener = screenShakeTweener;
					if (tweener != null && tweener.IsActive())
					{
						tweener.Kill(complete: true);
					}
					if (num < 3600f)
					{
						if (inputtedWaitSkip)
						{
							break;
						}
						global::UnityEngine.Transform parent = scenarioRoot.transform.parent;
						(parent as global::UnityEngine.RectTransform).anchoredPosition = shakeWindowBasePosition;
						((global::UnityEngine.RectTransform)parent).DOAnchorPosY(0f, num);
						screenShakeTweener = scenarioRoot.DOShakePosition(num, 10f, 16);
						screenShakeTweener.OnComplete(() =>
						{
							OnFinishShakeScreen(snippet);
						});
						waitSkipCallBackParam = RegisterWaitSkipCallBack(snippet, (WaitSkipCallBackParam waitSkipCallBackParam2) =>
						{
							try
							{
								object obj2 = waitSkipCallBackParam2.Obj;
								if (obj2 != null && obj2 is global::DG.Tweening.Tweener)
								{
									global::DG.Tweening.Tweener t = obj2 as global::DG.Tweening.Tweener;
									if (t.IsActive())
									{
										t.Kill(complete: true);
									}
								}
							}
							catch (global::System.Exception exception)
							{
								global::CP.LogUtility.LogException(exception);
							}
						});
						obj = screenShakeTweener;
						goto IL_23ad;
					}
					ScreenShakeInfinity();
					break;
				}
				case ScenarioSnippetSpecialEffect.SpecialEffectType.WhiteIn:
				{
					ColorFader colorFader3 = frontCoverFader;
					global::UnityEngine.Color currentColor2 = colorFader3.CurrentColor;
					colorFader3.Set(new global::UnityEngine.Color
					{
						r = 1f,
						g = 1f,
						b = 1f,
						a = currentColor2.a
					});
					colorFader = frontCoverFader;
					onFinish = () =>
					{
						FinishSnippet(snippet);
					};
					r = 1f;
					g = 1f;
					b = 1f;
					a = 1f;
					delay = 0f;
					goto IL_2699;
				}
				case ScenarioSnippetSpecialEffect.SpecialEffectType.BlackOut:
					frontCoverFader.Set(new global::UnityEngine.Color
					{
						r = 1f,
						g = 1f,
						b = 1f,
						a = 1f
					});
					colorFader = frontCoverFader;
					onFinish = () =>
					{
						FinishSnippet(snippet);
					};
					r = 1f;
					g = 1f;
					b = 1f;
					a = 0f;
					delay = 0f;
					goto IL_2699;
				case ScenarioSnippetSpecialEffect.SpecialEffectType.BlackIn:
				{
					ColorFader colorFader2 = frontCoverFader;
					global::UnityEngine.Color currentColor = colorFader2.CurrentColor;
					colorFader2.Set(new global::UnityEngine.Color
					{
						a = currentColor.a
					});
					colorFader = frontCoverFader;
					onFinish = () =>
					{
						FinishSnippet(snippet);
					};
					r = 0f;
					g = 0f;
					b = 0f;
					a = 1f;
					delay = 0f;
					goto IL_2699;
				}
				default:
					frontCoverFader.Set(new global::UnityEngine.Color
					{
						a = 1f
					});
					colorFader = frontCoverFader;
					onFinish = () =>
					{
						FinishSnippet(snippet);
					};
					r = 0f;
					g = 0f;
					b = 0f;
					a = 0f;
					delay = 0f;
					goto IL_2699;
				case ScenarioSnippetSpecialEffect.SpecialEffectType.FlashbackOut:
				case ScenarioSnippetSpecialEffect.SpecialEffectType.StopScenarioEffect:
					break;
					IL_18ad:
					task.Forget();
					yield break;
					IL_163d:
					global::CP.GameObjectUtility.Instantiate(prefab, effectLayer);
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_AREA_TRANSITION_SEKAI");
					yield break;
					IL_0ee2:
					global::UnityEngine.Debug.LogError(message);
					yield break;
					IL_1baa:
					// ReSekai: the decompiler lost the receiver (both jumps here check studio.StudioCamera first).
					studio.StudioCamera.SetColorEffect(new global::UnityEngine.Vector4
					{
						x = x,
						y = y,
						z = z,
						w = 1f
					}, new global::UnityEngine.Vector4
					{
						x = x2,
						y = y2,
						z = z2,
						w = 1f
					}, influence);
					break;
					IL_23ad:
					waitSkipCallBackParam.Obj = obj;
					yield break;
					IL_1b22:
					global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.PostEffectType = global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.EffectType.None;
					break;
					IL_134d:
					scenarioSideFadePlayer.Play(fadeType, num, onFinished);
					yield break;
					IL_2699:
					colorFader.Play(new global::UnityEngine.Color
					{
						r = r,
						g = g,
						b = b,
						a = a
					}, delay, num, onFinish);
					yield break;
				}
			}
			FinishSnippet(snippet);
		}

		private void ScreenShakeInfinity()
		{
			(scenarioRoot.transform as global::UnityEngine.RectTransform).anchoredPosition = shakeWindowBasePosition;
			screenShakeTweener = scenarioRoot.DOShakePosition(3600f, 10f, 16, 90f, snapping: false, fadeOut: false);
		}

		private void WindowShakeInfinity()
		{
			windowShakeTweener = talkWindow.ShakeWindow(3600f);
		}

		private void SetupSideFadePlayer()
		{
			if (sideFadePlayer == null)
			{
				sideFadePlayer = global::CP.GameObjectUtility.Instantiate<ScenarioSideFadePlayer>(sideFadePlayerPrefab, uiLayer, "SideFadePlayer");
				sideFadePlayer.Initialize();
				sideFadePlayer.transform.SetAsLastSibling();
			}
		}

		private void DestroySideFadePlayer()
		{
			if (sideFadePlayer != null)
			{
				UnityEngine.Object.Destroy(sideFadePlayer.gameObject);
				sideFadePlayer = null;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayFullScreenText(ScenarioSnippet snippet, ScenarioSnippetSpecialEffect sEff)
		{
			if (ScreenManager.Instance.GetLayerObject(DisplayLayerType.Layer_Dialog) == null)
			{
				FinishSnippet(snippet);
				return;
			}
			await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => ScreenManager.Instance.ExistsDialog(DisplayLayerType.Layer_Overlay));
			if (playerData.IsAllSkip)
			{
				return;
			}
			ScenarioSnippet scenarioSnippet = PrevSnippet(snippet.Index);
			ScenarioFullScreenTextDialog.ViewType viewType = ((scenarioSnippet != null) ? ScenarioFullScreenTextDialog.ViewType.Default : ScenarioFullScreenTextDialog.ViewType.First);
			if (scenarioSnippet != null && scenarioScene.SpecialEffectData[scenarioSnippet.ReferenceIndex].EffectType != ScenarioSnippetSpecialEffect.SpecialEffectType.FullScreenText)
			{
				viewType = ScenarioFullScreenTextDialog.ViewType.First;
			}
			ScenarioSnippet scenarioSnippet2 = NextSnippet(snippet.Index);
			if (scenarioSnippet2 == null || scenarioScene.SpecialEffectData[scenarioSnippet2.ReferenceIndex].EffectType != ScenarioSnippetSpecialEffect.SpecialEffectType.FullScreenText)
			{
				viewType |= ScenarioFullScreenTextDialog.ViewType.Last;
			}
			if ((byte)(sbyte)((byte)(sbyte)((uint)(byte)viewType >> (1 & 7)) & (byte)1) << 1 != 0)
			{
				fullScreenText = ScreenManager.Instance.ShowDialog<ScenarioFullScreenTextDialog>(DialogType.ScenarioFullScreenTextDialog, DisplayLayerType.Layer_Dialog, DialogSize.Manual, allowCloseExternal: false);
			}
			global::Sekai.Scenario.ScenarioPlayerData scenarioPlayerData = playerData;
			ScenarioFullScreenTextDialog scenarioFullScreenTextDialog = fullScreenText;
			scenarioFullScreenTextDialog.IsAuto = scenarioPlayerData.IsAutoMode;
			scenarioFullScreenTextDialog.IsFastForward = scenarioPlayerData.IsSkipMode;
			string voiceId = ((!IsPlayVoice) ? string.Empty : sEff.StringValSub);
			HideMenuAndShowMenuButton(immediately: true);
			menuButton.SetActive(isActive: false);
			string stringVal = sEff.StringVal;
			fullScreenText.Play(viewType, stringVal, voiceId, () =>
			{
				if ((byte)(sbyte)((byte)(sbyte)((uint)(byte)viewType >> (2 & 7)) & (byte)1) << 2 != 0)
				{
					fullScreenText.Close();
					fullScreenText = null;
				}
				FinishSnippet(snippet);
				ShowMenuButton(immediately: true);
			});
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayMovie(bool fadeOutStart, ScenarioSnippet snippet, ScenarioSnippetSpecialEffect specialEff)
		{
			SetHideUI(false);
			HideMenuAndMenuButton();
			if (fadeOutStart)
			{
				frontCoverFader.Play(ColorUtility.BLACK_ALPHA_1, 0f, 0.5f);
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => frontCoverFader.CurrentState == ColorFader.State.None);
			}
			frontCoverFader.Set(ColorUtility.BLACK_ALPHA_1);
			movieLayer.gameObject.SetActive(value: true);
			if (movieContainer.ContainsKey(specialEff.StringVal))
			{
				string assetBundleName = specialEff.StringVal;
				UIMovieTexture movieTexture = movieContainer[assetBundleName];
				movieTexture.gameObject.SetActive(value: true);
				global::Sekai.Movie.MovieLoadResult movieLoadResult = await movieTexture.Load(AssetBundleNames.GetScenarioMovieName(assetBundleName));
				if (movieLoadResult == global::Sekai.Movie.MovieLoadResult.Success)
				{
					frontCoverFader.Play(ColorUtility.BLACK_ALPHA_0, 0f, 0.5f);
					StartCoroutine(MonitoringMovieTexture(movieTexture));
					currentMovieTexture = movieTexture;
					currentMovieSnippet = snippet;
					await movieTexture.Play(0, isLoop: false, StopMovie);
				}
				else
				{
					global::CP.LogUtility.LogError($"シナリオ内フルムービーのロードに失敗したため再生を断念: ab={assetBundleName}, result={movieLoadResult}");
					frontCoverFader.Play(ColorUtility.BLACK_ALPHA_0, 0f, 0.5f);
					movieTexture.gameObject.SetActive(value: false);
					await movieTexture.Unload();
					movieLayer.gameObject.SetActive(value: false);
					FinishSnippet(snippet);
					SetHideUI(isHide: false);
				}
			}
			else
			{
				FinishSnippet(snippet);
				SetHideUI(isHide: false);
			}
		}

		private void StopMovie()
		{
			frontCoverFader.Set(ColorUtility.BLACK_ALPHA_1);
			frontCoverFader.Play(ColorUtility.BLACK_ALPHA_0, 0.5f, 0.5f);
			ReleaseMovie();
			movieLayer.gameObject.SetActive(value: false);
			ScenarioSnippet scenarioSnippet = currentMovieSnippet;
			if (scenarioSnippet != null)
			{
				FinishSnippet(scenarioSnippet);
				currentMovieSnippet = null;
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.Resume();
			SetHideUI(isHide: false);
		}

		private void PlayMusicVideo(ScenarioSnippet snippet, ScenarioSnippetSpecialEffect specialEff)
		{
			MasterEpisodeMusicVideoCostume masterEpisodeMusicVideoCostume = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEpisodeMusicVideoCostume(specialEff.IntVal);
			if (masterEpisodeMusicVideoCostume != null)
			{
				HideTalkLogWindow();
				MasterMusicVocal masterMusicVocal = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicVocal(masterEpisodeMusicVideoCostume.musicVocalId);
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicVideoLiveBootData = new MusicVideoLiveBootData(vocalId: masterMusicVocal.id, musicId: masterMusicVocal.musicId, episodeMaster: masterEpisodeMusicVideoCostume, fromEnter: MusicVideoFromEnter.None);
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicVideoLiveBootData.canSkipDisplayMusicInfo = true;
				EpisodeMusicVideoWatchedData episodeMusicVideoWatchedData = new EpisodeMusicVideoWatchedData();
				episodeMusicVideoWatchedData.musicVocalId = masterEpisodeMusicVideoCostume.musicVocalId;
				episodeMusicVideoWatchedData.category = MusicCategory.mv;
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.EpisodeMusicVideoWatchedData = episodeMusicVideoWatchedData;
				global::Sekai.Core.EntryPoint.PlayMode = Sekai.Core.PlayMode.MusicVideo;
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.OnPushedScene = OnPushedMusicVideoScene;
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.OnPoppedScene = (global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.OnPoppedScene = () =>
				{
					OnPoppedMusicVideoScene(snippet);
				});
				UIUtility.PlayLiveTransition(LiveTransitioner.TransitionType.Live, OnTransitionFinished);
			}
			else
			{
				FinishSnippet(snippet);
			}
			void OnTransitionFinished()
			{
				AddMusicVideoScene().Forget();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask AddMusicVideoScene()
		{
			CleanUpMainScene();
			global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.AddScene(SceneManager.Scene.Core);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.CurrentScene == SceneManager.Scene.Core);
			global::CP.GameObjectUtility.Instantiate(loadingIndicatorPrefab.gameObject);
			global::CP.SystemUtility.DelayInboke(1, () =>
			{
				global::Sekai.Core.ShaderPreloader.PreloadShadersInLive().Forget();
			});
		}

		private void CleanUpMainScene()
		{
			ScreenLayerTouchEffect layerComponent = ScreenManager.Instance.GetLayerComponent<ScreenLayerTouchEffect>(MenuScreenType.TouchEffect);
			if (layerComponent != null)
			{
				layerComponent.EndAllEffect();
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.FadeStopSE(cleanUpSoundFadeTime);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopBGM(cleanUpSoundFadeTime);
			CleanupSounds();
			CleanUpMemory();
		}

		private void ShowSkipMovieDialog()
		{
			if (IsMovieSkipEnable)
			{
				allSkipDialog = ScreenManager.Instance.Show2ButtonDialog<ScenarioMovieSkipConfirmDialog>(DialogType.ScenarioMovieSkipConfirmDialog, "WORD_MOVIE_SKIP_TITLE", "MSG_MOVIE_SKIP_BODY", "WORD_DECIDE", "WORD_CANCEL", OnClickAllSkipOKInMovie, OnClickAllSkipCancelInMovie);
				if (IsPlayingMovie)
				{
					currentMovieTexture.Pause();
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.Pause();
				}
			}
		}

		private void OnClickAllSkipOKInMovie()
		{
			StopMovie();
		}

		private void OnClickAllSkipCancelInMovie()
		{
			OnClickAllSkipCancel();
		}

		private void OnPushedMusicVideoScene()
		{
			CleanupEffectObject();
			CleanupSounds();
			if (allSkipDialog != null)
			{
				allSkipDialog.Close();
				OnClickAllSkipCancel();
			}
		}

		private void OnPoppedMusicVideoScene(ScenarioSnippet snippet)
		{
			CleanUpMainScene();
			ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
			if (applicationLocalSettings.SystemVolume == null)
			{
				applicationLocalSettings.SystemVolume = applicationLocalSettings.SetupSystemVolume();
			}
			SoundManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
			VolumeSettingData systemVolume = applicationLocalSettings.SystemVolume;
			instance.SetupVolume(1f, systemVolume.Bgm, systemVolume.Se, systemVolume.Voice);
			ScreenManager.Instance.FadeOut(0f, 0f);
			ScreenManager.Instance.FadeIn(0f, 1f, () =>
			{
				FinishSnippet(snippet);
			});
			ScreenLayerHeader layerComponent = ScreenManager.Instance.GetLayerComponent<ScreenLayerHeader>(MenuScreenType.Header);
			if (layerComponent != null)
			{
				layerComponent.SetupOnUpdateUserDataCallBack();
			}
		}

		private void CleanUpMemory()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.ClearUnloadIgnoreSoundBundle();
			global::UnityEngine.AsyncOperation asyncOperation = global::UnityEngine.Resources.UnloadUnusedAssets();
			global::CP.ExpandableCacheBase.CleanupAll();
			global::System.GC.Collect(0, global::System.GCCollectionMode.Optimized, blocking: true, compacting: true);
			global::System.GC.WaitForPendingFinalizers();
			global::System.GC.Collect(0, global::System.GCCollectionMode.Optimized, blocking: true, compacting: true);
		}

		private void StopBgm(float duration)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopBGM(duration);
		}

		private global::System.Collections.IEnumerator MonitoringMovieTexture(UIMovieTexture movieTexture)
		{
			float targetTime = movieTexture.TotalTime + -0.5f;
			UIMovieTexture uIMovieTexture;
			while (true)
			{
				uIMovieTexture = movieTexture;
				if (uIMovieTexture.CurrentStatus == UIMovieTextureBase.Status.Play)
				{
					break;
				}
				yield return null;
			}
			while (true)
			{
				if (uIMovieTexture.CurrentStatus != UIMovieTextureBase.Status.Play)
				{
					yield break;
				}
				if (uIMovieTexture.CurrentTime >= targetTime)
				{
					break;
				}
				yield return null;
				uIMovieTexture = movieTexture;
			}
			frontCoverFader.Play(ColorUtility.BLACK_ALPHA_1, 0f, 0.5f);
		}

		private void ShowSimpleSelectable(ScenarioSnippet snippet, ScenarioSnippetSpecialEffect specialEff)
		{
			// ReSekai: a .msk choice answered without the dialog (recording).
			if (global::Sekai.STPlayer.Msk.MskSession.TryAutoAnswer())
			{
				FinishSnippet(snippet);
				return;
			}
			HideMenuAndShowMenuButton();
			string[] array = specialEff.StringVal.Split('/');
			if (array != null)
			{
				if (array.Length <= 1)
				{
					FinishSnippet(snippet);
					return;
				}
				answerChoiceDialog = ScreenManager.Instance.Show1ButtonDialog<AnswerChoiceDialog>(DialogType.AnswerChoiceDialog, null, DisplayLayerType.Layer_Dialog, DialogSize.Manual, allowCloseExternal: false);
				answerChoiceDialog.Setup(array, (int index) =>
				{
					// ReSekai: a .msk story adds the picked branch here, before the player moves on.
					global::Sekai.STPlayer.Msk.MskSession.OnAnswer(index);
					ScenarioPlayer scenarioPlayer = this;
					scenarioPlayer.StartCoroutine(scenarioPlayer.onFinishAnswerDialog(snippet));
				});
				// ReSekai: while recording no one taps it: the choice shows for a moment, then the recording's option is picked.
				if (global::Sekai.STPlayer.STRecorder.TryChooseStoryOption(array.Length, out int pick)) StartCoroutine(ReSekaiAnswerLater(answerChoiceDialog, pick));
			}
			else
			{
				FinishSnippet(snippet);
			}
		}

		private global::System.Collections.IEnumerator ReSekaiAnswerLater(AnswerChoiceDialog dialog, int index)
		{
			yield return new global::UnityEngine.WaitForSeconds(1.5f);
			if (dialog != null && answerChoiceDialog == dialog) dialog.AnswerAt(index);
		}

		private global::System.Collections.IEnumerator onFinishAnswerDialog(ScenarioSnippet snippet)
		{
			yield return StartCoroutine(WaitDelay(0.5f));
			FinishSnippet(snippet);
			answerChoiceDialog = null;
		}

		private global::System.Collections.IEnumerator SpecialEffectChangeCharacterShader(ScenarioSnippet snippet, ScenarioSnippetSpecialEffect specialEff)
		{
			int intVal = specialEff.IntVal;
			int character2dId = intVal;
			if (!scenarioLive2dResourceManager.IsLoadedCharacterFromAssetBundle(intVal))
			{
				yield return StartCoroutine(WaitCharacterLoaded(character2dId, null));
				if (!scenarioLive2dResourceManager.IsLoadedCharacterFromAssetBundle(character2dId))
				{
					goto IL_05a8;
				}
			}
			try
			{
				global::Sekai.Live2D.ScenarioModelView scenarioModelView = scenarioLive2dResourceManager.LoadCharacter(character2dId);
				switch (specialEff.StringVal)
				{
				case "hologram":
					if (scenarioModelView.CurrentEffectType == global::Sekai.Live2D.ScenarioModelView.ModelEffectType.Hologram)
					{
						FinishSnippet(snippet);
						yield break;
					}
					AttachModelEffect(global::Sekai.Live2D.ScenarioModelView.ModelEffectType.Hologram, character2dId);
					AttachScenarioEffectToCharacter(character2dId, specialEff.StringValSub, snippet, specialEff);
					break;
				case "monitor":
					if (scenarioModelView.CurrentEffectType == global::Sekai.Live2D.ScenarioModelView.ModelEffectType.HologramMonitor)
					{
						FinishSnippet(snippet);
						yield break;
					}
					AttachModelEffect(global::Sekai.Live2D.ScenarioModelView.ModelEffectType.HologramMonitor, character2dId);
					break;
				case "blur":
				{
					if (scenarioModelView.CurrentEffectType == global::Sekai.Live2D.ScenarioModelView.ModelEffectType.Blur)
					{
						FinishSnippet(snippet);
						yield break;
					}
					bool flag = float.TryParse(specialEff.StringValSub, out var result);
					int character2dId2 = character2dId;
					if (flag)
					{
						AttachModelEffect(global::Sekai.Live2D.ScenarioModelView.ModelEffectType.Blur, character2dId2, result);
					}
					else
					{
						AttachModelEffect(global::Sekai.Live2D.ScenarioModelView.ModelEffectType.Blur, character2dId2);
					}
					break;
				}
				case "none":
					AttachModelEffect(global::Sekai.Live2D.ScenarioModelView.ModelEffectType.None, character2dId);
					DetachScenarioEffectToCharacter(character2dId);
					break;
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
			IL_05a8:
			FinishSnippet(snippet);
		}

		private void AttachScenarioEffectToCharacter(int character2dId, string assetBundleName, ScenarioSnippet snippet, ScenarioSnippetSpecialEffect specialEff)
		{
			try
			{
				if (scenarioLive2dResourceManager.IsLoadedCharacterFromAssetBundle(character2dId))
				{
					scenarioLive2dResourceManager.LoadCharacter(character2dId).AttachModelScenarioEffect(assetBundleName, snippet, specialEff);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void DetachScenarioEffectToCharacter(int character2dId)
		{
			try
			{
				if (scenarioLive2dResourceManager.IsLoadedCharacterFromAssetBundle(character2dId))
				{
					scenarioLive2dResourceManager.LoadCharacter(character2dId).DetachEffectAll();
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void PlayScenarioEffect(ScenarioSnippet snippet, ScenarioSnippetSpecialEffect specialEff)
		{
			emitCounter++;
			try
			{
				global::UnityEngine.GameObject prefab = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(specialEff.StringValSub).LoadResource<global::UnityEngine.GameObject>(specialEff.StringVal);
				string key = $"{specialEff.StringVal}_{emitCounter}";
				ScenarioEffector scenarioEffector = global::CP.GameObjectUtility.Instantiate<ScenarioEffector>(prefab, effectLayer, key);
				scenarioEffector.Setup(snippet, specialEff, specialEff.StringValSub);
				scenarioEffector.Play();
				bool flag = emitEffectMap.ContainsKey(key);
				global::System.Collections.Generic.Dictionary<string, global::Sekai.ScenarioEffector> dictionary = emitEffectMap;
				if (flag)
				{
					dictionary[key] = scenarioEffector;
				}
				else
				{
					dictionary.Add(key, scenarioEffector);
				}
				scenarioEffector.OnStop = OnStopScenarioEffect;
				scenarioEffector.OnDestroy = null;
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void StopScenarioEffect(ScenarioSnippet snippet, ScenarioSnippetSpecialEffect specialEff)
		{
			try
			{
				foreach (global::UnityEngine.Transform item in effectLayer.transform)
				{
					ScenarioEffector component = item.GetComponent<ScenarioEffector>();
					if (!(component == null) && component.SnippetSpecialEffect.StringVal == specialEff.StringVal)
					{
						if (playerData.IsSkipMode)
						{
							component.ForceStop();
						}
						else
						{
							component.Stop();
						}
					}
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void StopScenarioEffectAll(bool isForceStop)
		{
			try
			{
				foreach (global::UnityEngine.Transform item in effectLayer.transform)
				{
					ScenarioEffector component = item.GetComponent<ScenarioEffector>();
					if (!(component == null) && component.CurrentState == CommandAnimator.State.Play)
					{
						if (!isForceStop && !playerData.IsSkipMode)
						{
							component.Stop();
						}
						else
						{
							component.ForceStop();
						}
					}
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void DisposeAssetBundleForMemoryLeakFix(string bundleName)
		{
			if (ScenarioUtility.IsMemoryLeakFixEnabled && !string.IsNullOrEmpty(bundleName))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(bundleName);
			}
		}

		private void OnStopScenarioEffect(ScenarioEffector effector)
		{
			if (emitEffectMap.ContainsKey(effector.name))
			{
				bool flag = emitEffectMap.Remove(effector.name);
			}
			DisposeAssetBundleForMemoryLeakFix(effector.AssetBundleName);
		}

		public void SetAmbientColor(ScenarioSnippetSpecialEffect.SpecialEffectType specialEffectType)
		{
			if ((uint)(specialEffectType + -12) <= 2u)
			{
				ScenarioLive2dResourceManager scenarioLive2dResourceManager = this.scenarioLive2dResourceManager;
				currentAmbientColorType = (global::Sekai.Live2D.ScenarioModelView.AmbientColorType)(specialEffectType + -12);
				scenarioLive2dResourceManager.SetAmbientColor((global::Sekai.Live2D.ScenarioModelView.AmbientColorType)(specialEffectType + -12));
			}
		}

		public void DetachModelEffect()
		{
			ScenarioLive2dResourceManager scenarioLive2dResourceManager = this.scenarioLive2dResourceManager;
			environmentModelEffectType = global::Sekai.Live2D.ScenarioModelView.ModelEffectType.None;
			global::Sekai.Live2D.ScenarioModelView[] allCharacters = scenarioLive2dResourceManager.GetAllCharacters();
			if (allCharacters.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				allCharacters[(nint)num].DetachEffect();
				if (num2 + 1 >= allCharacters.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void AttachModelEffect(global::Sekai.Live2D.ScenarioModelView.ModelEffectType effectType)
		{
			environmentModelEffectType = effectType;
			if ((uint)effectType > 4u)
			{
				return;
			}
			switch (effectType)
			{
			case global::Sekai.Live2D.ScenarioModelView.ModelEffectType.ShadeTreeWide:
			{
				global::Sekai.Live2D.ScenarioModelView[] allCharacters3 = scenarioLive2dResourceManager.GetAllCharacters();
				if (allCharacters3.Length < 1)
				{
					break;
				}
				long num9 = 0L;
				int num10 = 0;
				while (true)
				{
					global::Sekai.Live2D.ScenarioModelView scenarioModelView3 = allCharacters3[(nint)num9];
					if (scenarioModelView3.CurrentDisplayStatus == global::Sekai.Live2D.ScenarioModelView.DisplayStatus.Appear)
					{
						global::Sekai.Live2D.Live2DShadeTreeWideController live2DShadeTreeWideController = scenarioModelView3.AttachEffect<global::Sekai.Live2D.Live2DShadeTreeWideController>(global::Sekai.Live2D.ScenarioModelView.ModelEffectType.ShadeTreeWide);
					}
					if (num10 + 1 >= allCharacters3.Length)
					{
						break;
					}
					num9 = (uint)(num10 + 1);
					num10++;
				}
				break;
			}
			case global::Sekai.Live2D.ScenarioModelView.ModelEffectType.Cloud:
			{
				global::Sekai.Live2D.ScenarioModelView[] allCharacters2 = scenarioLive2dResourceManager.GetAllCharacters();
				if (allCharacters2.Length < 1)
				{
					break;
				}
				long num5 = 0L;
				int num6 = 0;
				while (true)
				{
					global::Sekai.Live2D.ScenarioModelView scenarioModelView2 = allCharacters2[(nint)num5];
					if (scenarioModelView2.CurrentDisplayStatus == global::Sekai.Live2D.ScenarioModelView.DisplayStatus.Appear)
					{
						global::Sekai.Live2D.Live2DCloudController live2DCloudController = scenarioModelView2.AttachEffect<global::Sekai.Live2D.Live2DCloudController>(global::Sekai.Live2D.ScenarioModelView.ModelEffectType.Cloud);
						float num7 = UnityEngine.Random.Range(0f, 1f);
						float num8 = UnityEngine.Random.Range(0f, 1f);
						live2DCloudController.SetOffset(new global::UnityEngine.Vector2
						{
							x = num7 + 0f,
							y = num8 + 0f
						});
					}
					if (num6 + 1 >= allCharacters2.Length)
					{
						break;
					}
					num5 = (uint)(num6 + 1);
					num6++;
				}
				break;
			}
			case global::Sekai.Live2D.ScenarioModelView.ModelEffectType.LossLikely:
			{
				global::Sekai.Live2D.ScenarioModelView[] allCharacters4 = scenarioLive2dResourceManager.GetAllCharacters();
				if (allCharacters4.Length < 1)
				{
					break;
				}
				long num11 = 0L;
				int num12 = 0;
				while (true)
				{
					global::Sekai.Live2D.ScenarioModelView scenarioModelView4 = allCharacters4[(nint)num11];
					if (scenarioModelView4.CurrentDisplayStatus == global::Sekai.Live2D.ScenarioModelView.DisplayStatus.Appear)
					{
						global::Sekai.Live2D.Live2DLossLikelyController live2DLossLikelyController = scenarioModelView4.AttachEffect<global::Sekai.Live2D.Live2DLossLikelyController>(global::Sekai.Live2D.ScenarioModelView.ModelEffectType.LossLikely);
					}
					if (num12 + 1 >= allCharacters4.Length)
					{
						break;
					}
					num11 = (uint)(num12 + 1);
					num12++;
				}
				break;
			}
			case global::Sekai.Live2D.ScenarioModelView.ModelEffectType.ShadeTree:
			{
				global::Sekai.Live2D.ScenarioModelView[] allCharacters = scenarioLive2dResourceManager.GetAllCharacters();
				if (allCharacters.Length < 1)
				{
					break;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.Live2D.ScenarioModelView scenarioModelView = allCharacters[(nint)num];
					if (scenarioModelView.CurrentDisplayStatus == global::Sekai.Live2D.ScenarioModelView.DisplayStatus.Appear)
					{
						global::Sekai.Live2D.Live2DShadeTreeController live2DShadeTreeController = scenarioModelView.AttachEffect<global::Sekai.Live2D.Live2DShadeTreeController>(global::Sekai.Live2D.ScenarioModelView.ModelEffectType.ShadeTree);
						float num3 = UnityEngine.Random.Range(-0.5f, 0.5f);
						float num4 = UnityEngine.Random.Range(-0.5f, 0.5f);
						live2DShadeTreeController.SetMaskOffset(new global::UnityEngine.Vector2
						{
							x = num3 + 0.61f,
							y = num4 + 0.11f
						});
					}
					if (num2 + 1 >= allCharacters.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				break;
			}
			default:
				DetachModelEffect();
				break;
			}
		}

		public void AttachModelEffect(global::Sekai.Live2D.ScenarioModelView.ModelEffectType effectType, int character2dId, float intensity = 1f)
		{
			ScenarioLive2dResourceManager scenarioLive2dResourceManager = this.scenarioLive2dResourceManager;
			environmentModelEffectType = effectType;
			if (!scenarioLive2dResourceManager.IsLoadedCharacterFromAssetBundle(character2dId))
			{
				return;
			}
			global::Sekai.Live2D.ScenarioModelView scenarioModelView = this.scenarioLive2dResourceManager.LoadCharacter(character2dId);
			if (effectType != global::Sekai.Live2D.ScenarioModelView.ModelEffectType.None)
			{
				if ((uint)(effectType + -5) >= 2u)
				{
					if (effectType == global::Sekai.Live2D.ScenarioModelView.ModelEffectType.Blur)
					{
						scenarioModelView.AttachEffect<global::Sekai.Live2D.Live2DBlurController>(global::Sekai.Live2D.ScenarioModelView.ModelEffectType.Blur).SetBlurIntensity(intensity);
					}
				}
				else
				{
					scenarioModelView.AttachEffect<global::Sekai.Live2D.Live2DHologramController>(effectType);
				}
			}
			else
			{
				DetachModelEffect();
			}
		}

		private void OnFinishShakeScreen(ScenarioSnippet snippet)
		{
			scenarioRoot.parent.localPosition = global::UnityEngine.Vector3.zero;
			scenarioRoot.localPosition = global::UnityEngine.Vector3.zero;
			FinishSnippet(snippet);
		}

		private void OnFinishShakeWindow(ScenarioSnippet snippet)
		{
			global::DG.Tweening.Tweener tweener = windowShakeTweener;
			if (tweener != null)
			{
				if (!tweener.IsActive())
				{
					FinishSnippet(snippet);
					return;
				}
				tweener.Kill(complete: true);
			}
			FinishSnippet(snippet);
		}

		private void OnFinishTelopPlayer(ScenarioSnippet snippet)
		{
			FinishSnippet(snippet);
		}

		private global::System.Collections.IEnumerator SnippetActionSound(ScenarioSnippet snippet)
		{
			yield return StartCoroutine(WaitDelaySnippet(snippet, enableTapSkip: true));
			ScenarioSceneData scenarioSceneData = scenarioScene;
			ScenarioSnippetSound[] soundData = scenarioSceneData.SoundData;
			int referenceIndex = snippet.ReferenceIndex;
			_ = soundData.Length;
			ScenarioSnippetSound sound = soundData[referenceIndex];
			try
			{
				ScenarioSnippetSound scenarioSnippetSound = sound;
				ScenarioSnippetSound.SoundPlayMode playMode = scenarioSnippetSound.PlayMode;
				if ((uint)(playMode + -2) <= 4u)
				{
					switch (playMode + -2)
					{
					case ScenarioSnippetSound.SoundPlayMode.BgmVolume:
						if (currentBgmId != 0)
						{
							global::System.Threading.CancellationTokenSource cancellationTokenSource = bgmBlockTokenSource;
							if (cancellationTokenSource != null)
							{
								cancellationTokenSource.Cancel();
								bgmBlockTokenSource = null;
							}
							if (playerData.IsSkipMode)
							{
								global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.SetBGMBlockIndex(currentBgmId, sound.BgmBlockIndex);
								break;
							}
							SetBgmBlockIndex(sound.BgmBlockIndex).Forget();
						}
						break;
					case ScenarioSnippetSound.SoundPlayMode.Stop:
					{
						SoundManager instance3 = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
						ScenarioSnippetSound scenarioSnippetSound5 = sound;
						instance3.SetValueToBGMAISAC(scenarioSnippetSound5.Bgm, "BGM_VERTICAL", scenarioSnippetSound5.Volume);
						break;
					}
					case ScenarioSnippetSound.SoundPlayMode.SpecialSePlay:
					{
						bgmVolumeTweener.SafeKill(callOnComplete: false);
						if (playerData.IsSkipMode)
						{
							global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.SetAisacVolumeBGM(sound.Volume);
							break;
						}
						if (global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.BGMPlayer == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::DG.Tweening.Core.DOGetter<float> getter = () => global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.BGMPlayer.AisacVolume;
						global::DG.Tweening.Core.DOSetter<float> setter = (float vol) =>
						{
							global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.BGMPlayer.AisacVolume = vol;
						};
						ScenarioSnippetSound scenarioSnippetSound8 = sound;
						float volume3 = scenarioSnippetSound8.Volume;
						float duration2 = scenarioSnippetSound8.Duration;
						global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::DG.Tweening.DOTween).TypeHandle);
						bgmVolumeTweener = global::DG.Tweening.DOTween.To(getter, setter, volume3, duration2);
						break;
					}
					case ScenarioSnippetSound.SoundPlayMode.Stack:
						if (playSEDict.ContainsKey(scenarioSnippetSound.Se))
						{
							ScenarioSnippetSound scenarioSnippetSound6 = sound;
							uint id = playSEDict[scenarioSnippetSound6.Se];
							if (!(sound.Duration <= 0f))
							{
								global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.FadeStopSE(sound.Duration);
							}
							else
							{
								global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopSE(id);
							}
							ScenarioSnippetSound scenarioSnippetSound7 = sound;
							playSEDict.Remove(scenarioSnippetSound7.Se);
						}
						break;
					default:
					{
						if (string.IsNullOrEmpty(scenarioSnippetSound.Se))
						{
							break;
						}
						if (inputtedWaitSkip)
						{
							if (snippet.Delay > 0f)
							{
								FinishSnippet(snippet);
								yield break;
							}
						}
						ScenarioSnippetSound scenarioSnippetSound2 = sound;
						global::System.Collections.Generic.Dictionary<string, uint> dictionary = playSEDict;
						float duration = scenarioSnippetSound2.Duration;
						if (dictionary.ContainsKey(scenarioSnippetSound2.Se))
						{
							SoundManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
							float volume = sound.Volume;
							float num = 0f;
							float num2 = duration;
							uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
							uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
							instance.FadeSEVolume((num2 == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 & num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num4)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num3)) : ((!(num2 > num)) ? num : num2))))), volume);
						}
						else
						{
							SoundManager instance2 = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
							ScenarioSnippetSound scenarioSnippetSound3 = sound;
							string se = scenarioSnippetSound3.Se;
							float volume2 = scenarioSnippetSound3.Volume;
							float num5 = 0f;
							float num6 = duration;
							uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
							uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
							uint value = instance2.FadePlaySE(se, (num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 & num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num8)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num7)) : ((!(num6 > num5)) ? num5 : num6))))), volume2);
							ScenarioSnippetSound scenarioSnippetSound4 = sound;
							playSEDict.Add(scenarioSnippetSound4.Se, value);
						}
						break;
					}
					}
				}
				else
				{
					if (!string.IsNullOrEmpty(scenarioSnippetSound.Bgm))
					{
						float duration3 = sound.Duration;
						global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.SetFirstBGMBlockIndex(0);
						currentBgmId = PlayBgm(sound.Bgm, (duration3 != 0f) ? duration3 : 0.25f);
					}
					if (!string.IsNullOrEmpty(sound.Se))
					{
						if (inputtedWaitSkip)
						{
							if (snippet.Delay > 0f)
							{
								FinishSnippet(snippet);
								yield break;
							}
						}
						float duration4 = sound.Duration;
						if (duration4 > 0f)
						{
							StartCoroutine(WaitDelay(duration4, () =>
							{
								global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot(sound.Se);
							}, enableTapSkip: true));
						}
						else
						{
							global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot(sound.Se);
						}
					}
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
			FinishSnippet(snippet);
		}

		private global::System.Collections.IEnumerator SnippetActionCharacterLayoutMode(ScenarioSnippet snippet)
		{
			yield return StartCoroutine(WaitDelaySnippet(snippet, enableTapSkip: true));
			ScenarioSceneData scenarioSceneData = scenarioScene;
			currentCharacterLayoutMode = scenarioSceneData.ScenarioSnippetCharacterLayoutModes[snippet.ReferenceIndex].CharacterLayoutMode;
			FinishSnippet(snippet);
		}

		private void CleanupSounds()
		{
			global::System.Threading.CancellationTokenSource cancellationTokenSource = bgmBlockTokenSource;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
				bgmBlockTokenSource = null;
			}
			foreach (uint value in playSEDict.Values)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopSE(value);
			}
			playSEDict.Clear();
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.BGMPlayer.AisacVolume = 1f;
		}

		private uint PlayBgm(string bgmName, float fadeTime)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetCurrentBGMStack() == 0)
			{
				if (!(global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetCurrentBGMName() != string.Empty))
				{
					return global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayBGM(bgmName, fadeTime, isSameBGMRewind: true);
				}
				return global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PushBGM(bgmName, fadeTime, isSameBGMRewind: true);
			}
			return global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayBGM(bgmName, fadeTime, isSameBGMRewind: true);
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetBgmBlockIndex(int targetIdx)
		{
			if (currentBgmId == 0)
			{
				return;
			}
			global::CriWare.CriAtomExPlayback? playback = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetPlayback(currentBgmId);
			if (!((global::CriWare.CriAtomExPlayback?)playback).HasValue)
			{
				return;
			}
			if (bgmBlockTokenSource == null)
			{
				bgmBlockTokenSource = new global::System.Threading.CancellationTokenSource();
			}
			int currentBlockIndex = playback.Value.GetCurrentBlockIndex();
			if (currentBlockIndex - (int)((uint)((currentBlockIndex < 0) ? (currentBlockIndex + 1) : currentBlockIndex) >> 1 << 1) == 1)
			{
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (playback.Value.GetCurrentBlockIndex() & 1) == 0, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, bgmBlockTokenSource.Token);
			}
			int nextIdx = playback.Value.GetCurrentBlockIndex() + 1;
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.SetBGMBlockIndex(currentBgmId, nextIdx);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => playback.Value.GetCurrentBlockIndex() == nextIdx, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, bgmBlockTokenSource.Token);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.SetBGMBlockIndex(currentBgmId, targetIdx);
			bgmBlockTokenSource = null;
		}

		private void OnTalkWindowOnLetter(int characterId, bool isLastLetter)
		{
			ScenarioSnippet scenarioSnippet = talkingSnippet;
			if (scenarioSnippet == null)
			{
				return;
			}
			ScenarioSnippetTalk scenarioSnippetTalk = scenarioScene.TalkData[scenarioSnippet.ReferenceIndex];
			if (scenarioSnippetTalk.MotionChangeFrom != ScenarioSnippetTalk.MotionChangeFactor.Text)
			{
				return;
			}
			ScenarioSnippetTalkMotion[] motions = scenarioSnippetTalk.Motions;
			if (motions == null)
			{
				return;
			}
			int num = motions.Length;
			if (num == 0 || talkPlayMotionIndex >= num)
			{
				return;
			}
			int length = talkWindow.GetVisibleWords().Length;
			ScenarioSnippetTalkMotion[] motions2 = scenarioSnippetTalk.Motions;
			long num2 = (uint)talkPlayMotionIndex;
			while (true)
			{
				ScenarioSnippetTalkMotion scenarioSnippetTalkMotion = motions2[(nint)num2];
				if (scenarioSnippetTalkMotion.TimingSyncValue != (float)length)
				{
					break;
				}
				PlayTalkSnippetMotion(scenarioLive2dResourceManager.LoadCharacter(scenarioSnippetTalkMotion.Character2dId), scenarioSnippetTalkMotion);
				int num3 = talkPlayMotionIndex;
				talkPlayMotionIndex = num3 + 1;
				motions2 = scenarioSnippetTalk.Motions;
				if (num3 + 1 >= motions2.Length)
				{
					break;
				}
				num2 = (uint)(num3 + 1);
			}
		}

		private void OnTalkWindowOnHalfLetter(int characterId, bool isLastLetter)
		{
			ScenarioSnippet scenarioSnippet = talkingSnippet;
			if (scenarioSnippet == null)
			{
				return;
			}
			ScenarioSnippetTalk scenarioSnippetTalk = scenarioScene.TalkData[scenarioSnippet.ReferenceIndex];
			ScenarioSnippetTalkCharacter[] talkCharacters = scenarioSnippetTalk.TalkCharacters;
			int num = talkCharacters.Length;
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
				if (scenarioSnippetTalk.LipSync != ScenarioSnippetTalk.LipSyncMode.Close)
				{
					ScenarioSnippetTalkCharacter scenarioSnippetTalkCharacter = talkCharacters[(nint)num2];
					int character2dId = scenarioSnippetTalkCharacter.Character2dId;
					ScenarioLive2dResourceManager scenarioLive2dResourceManager = this.scenarioLive2dResourceManager;
					if (character2dId == 900000)
					{
						global::Sekai.Live2D.ScenarioModelView[] allCharacters = scenarioLive2dResourceManager.GetAllCharacters();
						if (allCharacters.Length >= 1)
						{
							long num4 = 0L;
							int num5 = 0;
							while (true)
							{
								global::Sekai.Live2D.Live2DVoice voice = allCharacters[(nint)num4].Model.Voice;
								if (voice.LipControlMode == global::Sekai.Live2D.Live2DVoice.LipMode.Manual && (scenarioSnippetTalk.LipSync == ScenarioSnippetTalk.LipSyncMode.Text || !IsPlayVoice))
								{
									if (isLastLetter)
									{
										voice.Reset(isBlend: true);
									}
									else
									{
										voice.SetValue(LipLevels[lipLevelIndex]);
									}
								}
								if (num5 + 1 >= allCharacters.Length)
								{
									break;
								}
								num4 = (uint)(num5 + 1);
								num5++;
							}
						}
						int num6 = lipLevelIndex;
						int num7 = LipLevels.Length;
						int num8 = num6 + 1;
						int num9 = num6 + 1;
						int num10 = num7;
						int num11 = num9;
						lipLevelIndex = num8 - num10 switch
						{
							0 => 0, 
							-1 => -num11, 
							_ => num11 / num10, 
						} * num7;
					}
					else if (scenarioLive2dResourceManager.IsLoadedCharacterFromAssetBundle(character2dId))
					{
						global::Sekai.Live2D.ScenarioModelView scenarioModelView = this.scenarioLive2dResourceManager.LoadCharacter(scenarioSnippetTalkCharacter.Character2dId);
						global::Sekai.Live2D.Live2DVoice voice2 = scenarioModelView.Model.Voice;
						if (voice2.LipControlMode == global::Sekai.Live2D.Live2DVoice.LipMode.Manual && (scenarioSnippetTalk.LipSync == ScenarioSnippetTalk.LipSyncMode.Text || !IsPlayVoice))
						{
							if (isLastLetter)
							{
								voice2.Reset(isBlend: true);
							}
							else
							{
								int num12 = lipLevelIndex;
								float[] lipLevels = LipLevels;
								int num13 = lipLevels.Length;
								int num14 = num12 + 1;
								int num15 = num12 + 1;
								int num16 = num13;
								int num17 = num15;
								lipLevelIndex = num14 - num16 switch
								{
									0 => 0, 
									-1 => -num17, 
									_ => num17 / num16, 
								} * num13;
								global::Sekai.Live2D.ScenarioModel model = scenarioModelView.Model;
								if (model is null)
								{
									throw new global::System.NullReferenceException();
								}
								int num18 = num12 + 1;
								int num19 = num12 + 1;
								int num20 = num13;
								int num21 = num19;
								if ((uint)(num18 - num20 switch
								{
									0 => 0, 
									-1 => -num21, 
									_ => num21 / num20, 
								} * num13) >= (uint)num13)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								global::Sekai.Live2D.Live2DVoice voice3 = model.Voice;
								if (voice3 == null)
								{
									throw new global::System.NullReferenceException();
								}
								int num22 = num12 + 1;
								int num23 = num12 + 1;
								int num24 = num13;
								int num25 = num23;
								voice3.SetValue(lipLevels[num22 - num24 switch
								{
									0 => 0, 
									-1 => -num25, 
									_ => num25 / num24, 
								} * num13]);
							}
						}
					}
				}
				int num26 = talkCharacters.Length;
				if (num2 + 1L >= num26)
				{
					break;
				}
				num2++;
				num3 = (uint)num26;
			}
		}

		private void OnFinishTalkWindow()
		{
			global::CP.SystemUtility.StopCoroutine(this, talkMotionTimingCoroutine);
			ScenarioPlaceInfo scenarioPlaceInfo = placeInfo;
			if (scenarioPlaceInfo.IsActive)
			{
				scenarioPlaceInfo.Hide(null);
			}
			if (talkingSnippet == null)
			{
				return;
			}
			foreach (ScenarioSnippet key in executeSnippets.Keys)
			{
				if (key.Action == ScenarioSnippet.ActionType.CharacterMotion)
				{
					SnippetParam snippetParam = GetSnippetParam(key);
					if (snippetParam != null)
					{
						snippetParam.Status = SnippetParam.SnippetStatus.Abort;
					}
				}
			}
			global::System.Collections.IEnumerator enumerator2 = talkingEffectCoroutine;
			if (enumerator2 != null)
			{
				StopCoroutine(enumerator2);
			}
			global::System.Collections.IEnumerator enumerator3 = talkingSoundCoroutine;
			if (enumerator3 != null)
			{
				StopCoroutine(enumerator3);
			}
			if (IsPlayVoice)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopVoiceAll();
			}
			FinishSnippet(talkingSnippet);
			talkingSnippet = null;
		}

		private void StopTargetCoroutine(global::System.Collections.IEnumerator targetCoroutine)
		{
			if (targetCoroutine != null)
			{
				StopCoroutine(targetCoroutine);
			}
		}

		private void FinishSnippet(ScenarioSnippet snippet)
		{
			if (executeSnippets.ContainsKey(snippet))
			{
				executeSnippets.Remove(snippet);
			}
			else
			{
				global::UnityEngine.Debug.LogError("[finisheSnippet]ERROR snippet is not execute. ");
			}
		}

		private global::System.Collections.IEnumerator WaitOtherFinished(ScenarioSnippet snippet)
		{
			if (snippet.ProgressBehavior == ScenarioSnippet.ProgressType.WaitFinished)
			{
				while (executeSnippets.Count > 0)
				{
					yield return null;
				}
			}
		}

		private global::System.Collections.IEnumerator WaitAllFinished()
		{
			while (executeSnippets.Count > 0)
			{
				yield return null;
			}
		}

		private global::System.Collections.IEnumerator WaitDelaySnippet(ScenarioSnippet snippet, bool enableTapSkip = false)
		{
			SnippetParam param = GetSnippetParam(snippet);
			inputtedWaitSkip = false;
			if (!(snippet.Delay > 0f))
			{
				yield break;
			}
			float time = 0f;
			while (true)
			{
				ScenarioSnippet scenarioSnippet = snippet;
				float num = time;
				if (!(num < scenarioSnippet.Delay) || playerData.IsSkipMode)
				{
					break;
				}
				float deltaTime = global::UnityEngine.Time.deltaTime;
				SnippetParam snippetParam = param;
				time = num + deltaTime;
				if (snippetParam != null && snippetParam.Status == SnippetParam.SnippetStatus.Abort)
				{
					break;
				}
				if (executeSnippets.Any((global::System.Collections.Generic.KeyValuePair<global::Sekai.ScenarioSnippet, global::Sekai.ScenarioPlayer.SnippetParam> pair) =>
				{
					ScenarioSnippet scenarioSnippet2 = snippet;
					return pair.Key.Index < scenarioSnippet2.Index;
				}))
				{
					yield return null;
					continue;
				}
				if (!enableTapSkip)
				{
					yield return null;
					continue;
				}
				if (inputtedWaitSkip)
				{
					break;
				}
				yield return null;
			}
		}

		private global::System.Collections.IEnumerator WaitDelay(float delayTime, bool enableTapSkip = false)
		{
			float num = delayTime;
			if (!(num > 0f))
			{
				yield break;
			}
			float num2;
			if (!enableTapSkip)
			{
				num2 = 0f;
			}
			else
			{
				inputtedWaitSkip = false;
				num2 = 0f;
			}
			while (num2 < num && !playerData.IsSkipMode)
			{
				float deltaTime = global::UnityEngine.Time.deltaTime;
				bool flag = enableTapSkip;
				float time = num2 + deltaTime;
				if (!flag)
				{
					yield return null;
				}
				else
				{
					if (inputtedWaitSkip)
					{
						break;
					}
					yield return null;
				}
				num2 = time;
				num = delayTime;
			}
		}

		private global::System.Collections.IEnumerator WaitDelay(float delayTime, global::System.Action onFinish, bool enableTapSkip = false)
		{
			float num = delayTime;
			if (num > 0f)
			{
				float num2;
				if (!enableTapSkip)
				{
					num2 = 0f;
				}
				else
				{
					inputtedWaitSkip = false;
					num2 = 0f;
				}
				while (num2 < num && !playerData.IsSkipMode)
				{
					float deltaTime = global::UnityEngine.Time.deltaTime;
					bool flag = enableTapSkip;
					float time = num2 + deltaTime;
					if (!flag)
					{
						yield return null;
					}
					else
					{
						if (inputtedWaitSkip)
						{
							break;
						}
						yield return null;
					}
					num2 = time;
					num = delayTime;
				}
			}
			global::CP.SystemUtility.SafeCallback(onFinish);
		}

		private global::System.Collections.IEnumerator WaitTime(float waitTime)
		{
			float num = waitTime;
			if (num > 0f)
			{
				float num2 = 0f;
				while (num2 < num)
				{
					float time = num2 + global::UnityEngine.Time.deltaTime;
					yield return null;
					num = waitTime;
					num2 = time;
				}
			}
		}

		public void OnClickWaitSkip()
		{
			global::System.Collections.Generic.List<global::Sekai.ScenarioPlayer.WaitSkipCallBackParam> list = waitSkipCallBackList;
			inputtedWaitSkip = true;
			foreach (WaitSkipCallBackParam item in list)
			{
				item.CallBack?.Invoke(item);
			}
			global::System.Collections.Generic.List<global::Sekai.ScenarioPlayer.WaitSkipCallBackParam> list2 = waitSkipCallBackList;
			int count = list2.Count;
			list2.Clear();
		}

		private WaitSkipCallBackParam RegisterWaitSkipCallBack(ScenarioSnippet snippet, global::System.Action<global::Sekai.ScenarioPlayer.WaitSkipCallBackParam> callback)
		{
			WaitSkipCallBackParam waitSkipCallBackParam = new WaitSkipCallBackParam();
			waitSkipCallBackParam.Snippet = snippet;
			waitSkipCallBackParam.CallBack = callback;
			waitSkipCallBackList.Add(waitSkipCallBackParam);
			return waitSkipCallBackParam;
		}

		public void CreateFirstLayout(global::System.Action onFinished)
		{
			StartCoroutine(CreateFirstLayoutCoroutine(onFinished));
		}

		private global::System.Collections.IEnumerator CreateFirstLayoutCoroutine(global::System.Action onFinished)
		{
			ShowMenuButton();
			if (ApplicationLocalSettings.LoadFromStorage().IsAutoScenario)
			{
				OnClickAutoMode();
			}
			InitBackground();
			int firstViewCount = scenarioScene.FirstLayout.Length;
			global::Sekai.Live2D.ScenarioModelView[] allCharacters = scenarioLive2dResourceManager.GetAllCharacters();
			if (allCharacters.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.Live2D.ScenarioModelView scenarioModelView = allCharacters[(nint)num];
					if (scenarioModelView.CurrentDisplayStatus == global::Sekai.Live2D.ScenarioModelView.DisplayStatus.Appear)
					{
						int num3 = firstViewCount;
						if (num3 < 1)
						{
							goto IL_032b;
						}
						ScenarioSceneData scenarioSceneData = scenarioScene;
						long num4 = 0L;
						int num5 = 0;
						while (true)
						{
							ScenarioCharacterLayout scenarioCharacterLayout = scenarioSceneData.FirstLayout[(nint)num4];
							if (scenarioModelView.Character2dId == scenarioCharacterLayout.Character2dId)
							{
								break;
							}
							if (num5 + 1 < num3)
							{
								num4 = (uint)(num5 + 1);
								num5++;
								continue;
							}
							goto IL_032b;
						}
					}
					IL_0353:
					if (num2 + 1 >= allCharacters.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
					continue;
					IL_032b:
					scenarioModelView.FadeOpacity(0f, 0f, null);
					scenarioModelView.CurrentDisplayStatus = global::Sekai.Live2D.ScenarioModelView.DisplayStatus.Hide;
					goto IL_0353;
				}
			}
			if (!string.IsNullOrEmpty(scenarioScene.FirstBgm))
			{
				if (!string.IsNullOrEmpty(scenarioScene.FirstAisacValue))
				{
					SoundManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
					ScenarioSceneData scenarioSceneData2 = scenarioScene;
					instance.SetValueToBGMAISAC(scenarioSceneData2.FirstBgm, "BGM_VERTICAL", float.Parse(scenarioSceneData2.FirstAisacValue));
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.SetFirstBGMBlockIndex(0);
				currentBgmId = PlayBgm(scenarioScene.FirstBgm, 0.25f);
			}
			ScenarioSnippetCharacterLayoutMode.ScenarioCharacterLayoutMode firstCharacterLayoutMode = scenarioScene.FirstCharacterLayoutMode;
			if (firstCharacterLayoutMode != ScenarioSnippetCharacterLayoutMode.ScenarioCharacterLayoutMode.DefaultMode)
			{
				currentCharacterLayoutMode = firstCharacterLayoutMode;
			}
			string bundleName;
			string fileName;
			if (string.IsNullOrEmpty(OverwriteBackgroundName))
			{
				if (string.IsNullOrEmpty(scenarioScene.FirstBackground))
				{
					goto IL_06ff;
				}
				ScreenManager instance2 = ScreenManager.Instance;
				float b = FirstCoverColor.b;
				float g = FirstCoverColor.g;
				float r = FirstCoverColor.r;
				instance2.SetScreenCoverDirect(new global::UnityEngine.Color
				{
					r = r,
					g = g,
					b = b,
					a = 1f
				});
				bundleName = AssetBundleNames.GetScenarioBackgroundName(scenarioScene.FirstBackground);
				fileName = scenarioScene.FirstBackground;
			}
			else
			{
				bundleName = OverwriteBackgroundName;
				fileName = OverwriteBackgroundFileName;
			}
			ShowBackground(BgType.Background, bundleName, fileName, OnFinishFirstBgLoaded);
			IL_06ff:
			OverwriteBackgroundName = string.Empty;
			OverwriteBackgroundFileName = string.Empty;
			if (firstViewCount == 0)
			{
				onFinished();
			}
			int completeCount = 0;
			int i = 0;
			int num6 = 0;
			long num7 = 0L;
			while (num6 < firstViewCount)
			{
				ScenarioCharacterLayout layout = scenarioScene.FirstLayout[(nint)num7];
				if (!scenarioLive2dResourceManager.IsLoadedCharacterFromAssetBundle(layout.Character2dId))
				{
					yield return StartCoroutine(WaitCharacterLoaded(layout.Character2dId, OnErrorCharacterLoaded));
				}
				ScenarioCharacterLayout scenarioCharacterLayout2 = layout;
				CheckAndChangeCostume(scenarioCharacterLayout2.Character2dId, scenarioCharacterLayout2.CostumeType);
				if (!string.IsNullOrEmpty(layout.MotionName))
				{
					scenarioLive2dResourceManager.LoadCharacter(layout.Character2dId).Model.IsRender = true;
					scenarioLive2dResourceManager.LoadCharacter(layout.Character2dId).Model.ChangeMotionForce(layout.MotionName, 0f);
					yield return null;
				}
				ScenarioCharacterLayout scenarioCharacterLayout3 = layout;
				AppearCharacter(scenarioCharacterLayout3.Character2dId, scenarioCharacterLayout3.PositionSide, scenarioCharacterLayout3.OffsetX, () =>
				{
					int num9 = completeCount;
					int num10 = firstViewCount;
					completeCount = num9 + 1;
					if (num9 + 1 >= num10)
					{
						global::CP.SystemUtility.SafeCallback(onFinished);
					}
				});
				ChangeModelFacial(scenarioLive2dResourceManager.LoadCharacter(layout.Character2dId), layout.FacialName);
				int num8 = i;
				i = num8 + 1;
				num6 = num8 + 1;
				num7 = (uint)(num8 + 1);
			}
		}

		private void OnFinishFirstBgLoaded()
		{
			ScreenManager.Instance.FadeIn(0f, 0.5f);
		}

		private void OnErrorCharacterLoaded(int characterId)
		{
			object[] array = new object[1];
			object obj = characterId;
			if (obj != null)
			{
				array[0] = obj;
				global::CP.LogUtility.LogError("onErrorCharacterLoaded! characterId={0}", array);
			}
			else
			{
				array[0] = obj;
				global::CP.LogUtility.LogError("onErrorCharacterLoaded! characterId={0}", array);
			}
		}

		private global::System.Collections.IEnumerator WaitCharacterLoaded(int characterId, global::System.Action<int> onError)
		{
			float time = 0f;
			while (true)
			{
				if (scenarioLive2dResourceManager.IsLoadedCharacterFromAssetBundle(characterId))
				{
					yield break;
				}
				float num = time;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				time = num + deltaTime;
				if (num + deltaTime >= 8f)
				{
					break;
				}
				yield return null;
			}
			onError?.Invoke(characterId);
		}

		private global::System.Collections.IEnumerator WaitCharacterLoadedThroughTimeOut(int characterId, float timeoutSecond)
		{
			float time = 0f;
			while (!scenarioLive2dResourceManager.IsLoadedCharacterFromAssetBundle(characterId))
			{
				float num = time;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				time = num + deltaTime;
				if (num + deltaTime >= timeoutSecond)
				{
					break;
				}
				yield return null;
			}
		}

		private void AppearCharacter(int characterId, ScenarioCharacterLayout.Side appearSide, float offsetX, global::System.Action onFinished)
		{
			global::Sekai.Live2D.ScenarioModelView scenarioModelView = scenarioLive2dResourceManager.LoadCharacter(characterId);
			ScenarioCharacterTransformData scenarioCharacterTransformData = GetScenarioCharacterTransformData(appearSide, offsetX);
			InitCharacterIfNoneApper(scenarioModelView);
			switch (scenarioModelView.CurrentDisplayStatus)
			{
			case global::Sekai.Live2D.ScenarioModelView.DisplayStatus.Hide:
				scenarioModelView.SetTransformData(scenarioCharacterTransformData);
				scenarioModelView.SetOpacity(0f);
				scenarioModelView.FadeOpacity(1f, 0.1f, onFinished);
				scenarioModelView.SetAmbientColor(currentAmbientColorType);
				scenarioModelView.CurrentDisplayStatus = global::Sekai.Live2D.ScenarioModelView.DisplayStatus.Appear;
				scenarioModelView.VisibleScenarioEffect(visible: true);
				break;
			default:
				global::CP.SystemUtility.SafeCallback(onFinished);
				break;
			case global::Sekai.Live2D.ScenarioModelView.DisplayStatus.Appear:
			{
				global::UnityEngine.Coroutine coroutine = StartCoroutine(CharacterMoveToCoroutine(characterId, appearSide, offsetX, 0.2f, onFinished));
				break;
			}
			}
			AttachModelEffect(environmentModelEffectType);
		}

		private void HideCharacter(int characterId, float delay, global::System.Action onFinished)
		{
			global::Sekai.Live2D.ScenarioModelView chara = scenarioLive2dResourceManager.LoadCharacter(characterId);
			global::Sekai.Live2D.ScenarioModelView scenarioModelView = chara;
			if (scenarioModelView.CurrentDisplayStatus == global::Sekai.Live2D.ScenarioModelView.DisplayStatus.Appear)
			{
				scenarioModelView.FadeOpacity(0f, 0.1f, delay, () =>
				{
					chara.CurrentDisplayStatus = global::Sekai.Live2D.ScenarioModelView.DisplayStatus.Hide;
					chara.VisibleScenarioEffect(visible: false);
					global::CP.SystemUtility.SafeCallback(onFinished);
				});
			}
			else
			{
				global::CP.SystemUtility.SafeCallback(onFinished);
			}
		}

		private void InitCharacterIfNoneApper(global::Sekai.Live2D.ScenarioModelView chara)
		{
			if (chara.CurrentDisplayStatus == global::Sekai.Live2D.ScenarioModelView.DisplayStatus.NoneAppear)
			{
				chara.CurrentDisplayStatus = global::Sekai.Live2D.ScenarioModelView.DisplayStatus.Hide;
			}
		}

		private ScenarioCharacterTransformData GetScenarioCharacterTransformData(ScenarioCharacterLayout.Side side, float offsetX)
		{
			ScenarioCharacterTransformData scenarioCharacterTransformData = layoutMap.FindBy(currentCharacterLayoutMode, ScenarioCharacterLayout.Side.Center);
			float z;
			float y;
			float num;
			if ((uint)(side + -1) > 11u)
			{
				ScenarioCharacterTransformData scenarioCharacterTransformData2 = scenarioCharacterTransformData;
				float x = scenarioCharacterTransformData2.Position.x;
				z = scenarioCharacterTransformData2.Position.z;
				y = 0f;
				num = x;
			}
			else
			{
				ScenarioCharacterLayoutMap scenarioCharacterLayoutMap2;
				ScenarioSnippetCharacterLayoutMode.ScenarioCharacterLayoutMode mode2;
				ScenarioCharacterLayout.Side side3;
				ScenarioCharacterLayoutMap scenarioCharacterLayoutMap;
				ScenarioSnippetCharacterLayoutMode.ScenarioCharacterLayoutMode mode;
				ScenarioCharacterLayout.Side side2;
				ScenarioCharacterTransformData scenarioCharacterTransformData3;
				ScenarioCharacterTransformData scenarioCharacterTransformData2;
				float x4;
				switch (side + -1)
				{
				case ScenarioCharacterLayout.Side.Right:
					scenarioCharacterLayoutMap2 = layoutMap;
					mode2 = currentCharacterLayoutMode;
					side3 = ScenarioCharacterLayout.Side.RightOver;
					goto IL_0175;
				case ScenarioCharacterLayout.Side.Center:
				case ScenarioCharacterLayout.Side.RightOver:
				case ScenarioCharacterLayout.Side.CenterUnder:
				case ScenarioCharacterLayout.Side.RightUnder:
					scenarioCharacterLayoutMap = layoutMap;
					mode = currentCharacterLayoutMode;
					side2 = ScenarioCharacterLayout.Side.Right;
					goto IL_01e6;
				case ScenarioCharacterLayout.Side.LeftInside:
				case ScenarioCharacterLayout.Side.LeftInsideUnder:
					scenarioCharacterLayoutMap = layoutMap;
					mode = currentCharacterLayoutMode;
					side2 = ScenarioCharacterLayout.Side.Center;
					goto IL_01e6;
				case ScenarioCharacterLayout.Side.Left:
					scenarioCharacterLayoutMap2 = layoutMap;
					mode2 = currentCharacterLayoutMode;
					side3 = ScenarioCharacterLayout.Side.LeftOver;
					goto IL_0175;
				default:
					{
						scenarioCharacterLayoutMap = layoutMap;
						mode = currentCharacterLayoutMode;
						side2 = ScenarioCharacterLayout.Side.Left;
						goto IL_01e6;
					}
					IL_01e6:
					scenarioCharacterTransformData3 = scenarioCharacterLayoutMap.FindBy(mode, side2);
					if ((uint)(side + -8) > 4u)
					{
						float x2 = scenarioCharacterTransformData3.Position.x;
						z = scenarioCharacterTransformData3.Position.z;
						y = 0f;
						num = x2;
					}
					else
					{
						ScenarioCharacterTransformData scenarioCharacterTransformData4 = layoutMap.FindBy(currentCharacterLayoutMode, ScenarioCharacterLayout.Side.LeftOver);
						float x3 = scenarioCharacterTransformData3.Position.x;
						float y2 = scenarioCharacterTransformData4.Position.y;
						z = scenarioCharacterTransformData3.Position.z;
						y = y2;
						num = x3;
					}
					break;
					IL_0175:
					scenarioCharacterTransformData2 = scenarioCharacterLayoutMap2.FindBy(mode2, side3);
					x4 = scenarioCharacterTransformData2.Position.x;
					z = scenarioCharacterTransformData2.Position.z;
					y = 0f;
					num = x4;
					break;
				}
			}
			ScenarioCharacterTransformData result = scenarioCharacterTransformData;
			result._Position = new global::UnityEngine.Vector3
			{
				x = num + offsetX,
				y = y,
				z = z
			};
			return result;
		}

		public void CharacterMoveTo(int characterId, ScenarioCharacterLayout.Side targetSide, float offsetX, float duration, global::System.Action onFinished)
		{
			StartCoroutine(CharacterMoveToCoroutine(characterId, targetSide, offsetX, duration, onFinished));
		}

		private global::System.Collections.IEnumerator CharacterMoveToCoroutine(int characterId, ScenarioCharacterLayout.Side targetSide, float offsetX, float duration, global::System.Action onFinished)
		{
			ScenarioPlayer scenarioPlayer = this;
			global::Sekai.Live2D.ScenarioModelView scenarioModelView = scenarioPlayer.scenarioLive2dResourceManager.LoadCharacter(characterId);
			ScenarioCharacterTransformData scenarioCharacterTransformData = scenarioPlayer.GetScenarioCharacterTransformData(targetSide, offsetX);
			if (scenarioPlayer.playerData.IsSkipMode)
			{
				duration *= scenarioPlayer.timeMultiplierInSkipMode;
			}
			scenarioModelView.MoveToSideHorizontal(scenarioCharacterTransformData.Position.x, duration, null);
			if (scenarioModelView.CurrentPosition.y != scenarioCharacterTransformData.Position.y)
			{
				scenarioModelView.MoveToSideVertical(scenarioCharacterTransformData.Position.y, duration, null);
			}
			yield return scenarioPlayer.StartCoroutine(scenarioPlayer.WaitTime(duration));
			global::CP.SystemUtility.SafeCallback(onFinished);
		}

		private void SetCharacterDepth(int characterId, global::Sekai.Live2D.ScenarioModelView.DrawOrder order)
		{
			global::Sekai.Live2D.ScenarioModelView scenarioModelView = scenarioLive2dResourceManager.LoadCharacter(characterId);
			int sibling;
			if (!(lockedBackModelView == scenarioModelView))
			{
				if (lockedFrontModelView == scenarioModelView)
				{
					sibling = scenarioLayer.childCount + -1;
				}
				else
				{
					bool flag = lockedBackModelView == null;
					if (order == global::Sekai.Live2D.ScenarioModelView.DrawOrder.Back && flag)
					{
						sibling = 0;
					}
					else
					{
						bool flag2 = lockedFrontModelView == null;
						int childCount = scenarioLayer.childCount;
						sibling = ((order != global::Sekai.Live2D.ScenarioModelView.DrawOrder.Front || !flag2) ? (childCount + -2) : (childCount + -1));
					}
				}
			}
			else
			{
				sibling = 0;
			}
			scenarioModelView.SetSibling(sibling);
		}

		private void LockCharacterDepth(int character2dId, global::Sekai.Live2D.ScenarioModelView.DrawOrder order)
		{
			global::Sekai.Live2D.ScenarioModelView scenarioModelView = scenarioLive2dResourceManager.LoadCharacter(character2dId);
			if (!(scenarioModelView == lockedBackModelView))
			{
				if (scenarioModelView == lockedFrontModelView)
				{
					global::UnityEngine.Debug.LogWarning("このキャラクターはすでにロックされています");
					return;
				}
				global::Sekai.Live2D.ScenarioModelView.DrawOrder drawOrder;
				switch (order)
				{
				case global::Sekai.Live2D.ScenarioModelView.DrawOrder.Back:
					if (lockedBackModelView != null)
					{
						drawOrder = global::Sekai.Live2D.ScenarioModelView.DrawOrder.Back;
						goto IL_014f;
					}
					lockedBackModelView = scenarioModelView;
					break;
				case global::Sekai.Live2D.ScenarioModelView.DrawOrder.Front:
					{
						if (lockedFrontModelView != null)
						{
							drawOrder = global::Sekai.Live2D.ScenarioModelView.DrawOrder.Front;
							goto IL_014f;
						}
						lockedFrontModelView = scenarioModelView;
						break;
					}
					IL_014f:
					global::UnityEngine.Debug.LogWarning("すでにロックされている場所にロックしようとしています。" + drawOrder);
					break;
				}
			}
			else
			{
				global::UnityEngine.Debug.LogWarning("このキャラクターはすでにロックされています");
			}
		}

		private void ResetCharacterDepth(global::Sekai.Live2D.ScenarioModelView view)
		{
			if (!(lockedBackModelView == view))
			{
				if (lockedFrontModelView == view)
				{
					lockedFrontModelView = null;
				}
			}
			else
			{
				lockedBackModelView = null;
			}
		}

		public void HideBackground()
		{
			backgroundImage.gameObject.SetActive(value: false);
			if (specialBackgroundObj != null)
			{
				specialBackgroundObj.SetActive(value: false);
			}
			if (specialForegroundObj != null)
			{
				specialForegroundObj.SetActive(value: false);
			}
		}

		public void SetupOutSideFill(bool isShow)
		{
			if (outsideFillContent != null)
			{
				outsideFillContent.SetActive(isShow);
			}
		}

		public void InitBackground()
		{
			backgroundImage.texture = null;
			backgroundData = null;
			if (specialBackgroundObj != null)
			{
				ReleaseAndDestroySpecialBackgroundAsync(specialBackgroundObj, specialBackgroundMovie).Forget();
				specialBackgroundObj = null;
				specialBackgroundMovie = null;
			}
			if (specialForegroundObj != null)
			{
				UnityEngine.Object.Destroy(specialForegroundObj);
				specialForegroundObj = null;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask ReleaseAndDestroySpecialBackgroundAsync(global::UnityEngine.GameObject backgroundObj, ScenarioBackgroundMovie backgroundMovie)
		{
			if (backgroundMovie != null)
			{
				HideSpecialBackgroundVisual(backgroundObj, backgroundMovie);
				if (!(await backgroundMovie.Release()))
				{
					backgroundMovie.RequestSelfDestruct(backgroundObj);
					return;
				}
			}
			if (backgroundObj != null)
			{
				UnityEngine.Object.Destroy(backgroundObj);
			}
		}

		private void HideSpecialBackgroundVisual(global::UnityEngine.GameObject backgroundObj, ScenarioBackgroundMovie backgroundMovie)
		{
			if (backgroundMovie != null)
			{
				backgroundMovie.HideVisual();
			}
			if (!(backgroundObj == null))
			{
				backgroundObj.GetComponentsInChildren(includeInactive: true, hideTargetGraphics);
				global::System.Collections.Generic.List<global::UnityEngine.UI.Graphic> list = hideTargetGraphics;
				for (int num = 0; num < list.Count; num++)
				{
					list[num].enabled = false;
					list = hideTargetGraphics;
				}
				list.Clear();
				backgroundObj.GetComponentsInChildren(includeInactive: true, hideTargetRenderers);
				global::System.Collections.Generic.List<global::UnityEngine.Renderer> list2 = hideTargetRenderers;
				for (int num2 = 0; num2 < list2.Count; num2++)
				{
					list2[num2].enabled = false;
					list2 = hideTargetRenderers;
				}
				list2.Clear();
			}
		}

		public void ShowBackground(BgType backgroundType, string bundleName, string fileName, global::System.Action onFinished = null, float duration = 0f)
		{
			changeBgFinished = onFinished;
			if (currentBackgroundName == bundleName)
			{
				global::CP.SystemUtility.SafeCallback(changeBgFinished);
				return;
			}
			loadingBgInfo = new AssetBundleUnit
			{
				BundleName = bundleName,
				FileName = fileName
			};
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(bundleName, (AssetBundleLoader loader) =>
			{
				OnFinishLoadBackground(loader, duration);
			});
		}

		private void OnFinishLoadBackground(AssetBundleLoader loader, float duration)
		{
			if (loader.AssetBundleLoadState == AssetLoader.LoadState.Done)
			{
				try
				{
					UnityEngine.Object[] array = loader.AB.LoadAllAssets();
					bgCrossFadeTweener?.Kill(complete: true);
					string text = backingBgBundleName;
					if (specialBackgroundObj != null)
					{
						ReleaseAndDestroySpecialBackgroundAsync(specialBackgroundObj, specialBackgroundMovie).Forget();
						specialBackgroundObj = null;
						specialBackgroundMovie = null;
					}
					if (specialForegroundObj != null)
					{
						UnityEngine.Object.Destroy(specialForegroundObj);
						specialForegroundObj = null;
					}
					backgroundData = null;
					if (loader.ExistsAsset("ScenarioBGData.asset"))
					{
						backgroundData = loader.LoadResource<ScenarioBackgroundBuildData>("ScenarioBGData.asset");
						if (backgroundData.ForegroundPrefab != null)
						{
							specialForegroundObj = global::CP.GameObjectUtility.Instantiate(backgroundData.ForegroundPrefab, foregroundLayer);
						}
						if (backgroundData.BackgroundPrefab != null)
						{
							ScenarioBackgroundBuildData scenarioBackgroundBuildData = backgroundData;
							specialBackgroundObj = global::CP.GameObjectUtility.Instantiate(scenarioBackgroundBuildData.BackgroundPrefab, backgroundImage.transform.parent);
							specialBackgroundMovie = specialBackgroundObj.GetComponentInChildren<ScenarioBackgroundMovie>();
							if (specialBackgroundMovie != null)
							{
								specialBackgroundMovie.Initialize(frontCoverFader);
								string movieAbName = specialBackgroundMovie.MovieAssetBundleName;
								int movieInstanceId = specialBackgroundMovie.GetInstanceID();
								specialBackgroundMovie.Play().Forget((global::System.Exception e) =>
								{
									global::CP.LogUtility.LogError((global::CP.LogFilterType)0, string.Format("特殊背景動画の再生に失敗: ab={0}, id={1}, {2}", movieAbName, movieInstanceId, e));
								});
							}
						}
						else if (!LoadSimpleBg(loader, duration))
						{
							OnBgLoadError();
							return;
						}
					}
					else if (!LoadSimpleBg(loader, duration))
					{
						OnBgLoadError();
						return;
					}
					if (currentBackgroundName != loader.BundleName && currentBackgroundName != text)
					{
						DisposeAssetBundleForMemoryLeakFix(currentBackgroundName);
					}
					currentBackgroundName = loader.BundleName;
					FinishLoadBgAfterProcess(null);
					global::CP.SystemUtility.SafeCallback(changeBgFinished);
					return;
				}
				catch (global::System.Exception exception)
				{
					global::CP.LogUtility.LogException(exception);
				}
			}
			OnBgLoadError();
		}

		private bool LoadSimpleBg(AssetBundleLoader loader, float duration)
		{
			if (duration > 0f)
			{
				global::UnityEngine.GameObject overRawImageObj = UnityEngine.Object.Instantiate(backgroundImage.gameObject, backgroundImage.transform);
				overRawImageObj.transform.SetParent(backgroundImage.transform.parent);
				global::Sekai.UI.CustomRawImage overRawImage = overRawImageObj.GetComponent<global::Sekai.UI.CustomRawImage>();
				overRawImage.color = new global::UnityEngine.Color
				{
					r = 1f,
					g = 1f,
					b = 1f
				};
				overRawImage.texture = loader.LoadResource<global::UnityEngine.Texture2D>(loadingBgInfo.FileName);
				if (!(backgroundImage.texture == null))
				{
					bgCrossFadeTweener?.Kill(complete: true);
					string disposeBgBundleName = backingBgBundleName;
					backingBgBundleName = loader.BundleName;
					bgCrossFadeTweener = overRawImage.DOFade(1f, duration).SetEase(global::DG.Tweening.Ease.Linear).OnComplete(() =>
					{
						ScenarioPlayer scenarioPlayer = this;
						global::Sekai.UI.CustomRawImage customRawImage = overRawImage;
						scenarioPlayer.backgroundImage.texture = customRawImage.texture;
						UnityEngine.Object.Destroy(overRawImageObj);
						DisposeAssetBundleForMemoryLeakFix(disposeBgBundleName);
						bgCrossFadeTweener = null;
					});
					return true;
				}
			}
			else
			{
				string bundleName = backingBgBundleName;
				backgroundImage.texture = loader.LoadResource<global::UnityEngine.Texture2D>(loadingBgInfo.FileName);
				if (!(backgroundImage.texture == null))
				{
					backingBgBundleName = loader.BundleName;
					DisposeAssetBundleForMemoryLeakFix(bundleName);
					return true;
				}
			}
			OnBgLoadError();
			return false;
		}

		public void Unload()
		{
			try
			{
				playerData.Initialize();
				bgCrossFadeTweener?.Kill(complete: true);
				foreach (AssetManager.BundleElement value in useAssetMap.Values)
				{
					if (value != null)
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(value.BundleName);
					}
				}
				useAssetMap.Clear();
				foreach (UIMovieTexture value2 in movieContainer.Values)
				{
					if (value2 != null)
					{
						global::Cysharp.Threading.Tasks.UniTask uniTask = value2.Unload();
					}
				}
				movieContainer.Clear();
				if (allSkipDialog != null)
				{
					allSkipDialog.Close();
				}
				talkWindow.Init();
				scenarioLive2dResourceManager.UnloadAll();
				if (talkLogWindow != null)
				{
					talkLogWindow.CloseImmediately();
					talkLogWindow = null;
				}
			}
			catch (global::System.Exception ex)
			{
				global::UnityEngine.Debug.LogError(ex.Message + ex.Source + ex.StackTrace);
			}
		}

		private bool IsSimpleBg()
		{
			if (backgroundData == null)
			{
				return true;
			}
			return backgroundData.BackgroundPrefab == null;
		}

		private void FinishLoadBgAfterProcess(string bundleName)
		{
			SetBackgroundImage();
			if (backgroundData != null)
			{
				ScenarioBackgroundBuildData scenarioBackgroundBuildData = backgroundData;
				global::Sekai.Live2D.ScenarioModelView.AmbientColorType ambientColor = scenarioBackgroundBuildData.AmbientColor;
				if ((uint)ambientColor <= 2u)
				{
					SetAmbientColor((ScenarioSnippetSpecialEffect.SpecialEffectType)(ambientColor + 12));
					scenarioBackgroundBuildData = backgroundData;
				}
				AttachModelEffect(scenarioBackgroundBuildData.ModelEffect);
			}
			else
			{
				SetAmbientColor(ScenarioSnippetSpecialEffect.SpecialEffectType.AmbientColorNormal);
			}
		}

		private void SetBackgroundImage()
		{
			bool active = IsSimpleBg();
			backgroundImage.gameObject.SetActive(active);
		}

		private void OnBgLoadError()
		{
			global::Sekai.UI.CustomRawImage customRawImage = backgroundImage;
			UnityEngine.Object obj = global::UnityEngine.Resources.Load("UI/fill");
			if (customRawImage is null)
			{
				throw new global::System.NullReferenceException();
			}
			if (obj is not null && !(obj is global::UnityEngine.Texture2D))
			{
				throw new global::System.InvalidCastException();
			}
			customRawImage.texture = obj as global::UnityEngine.Texture2D;
			backgroundImage.gameObject.SetActive(value: true);
			global::CP.SystemUtility.SafeCallback(changeBgFinished);
		}

		public void HideBgLayer(float duration, global::System.Action onFinished = null)
		{
			global::UnityEngine.CanvasGroup component = backLayer.GetComponent<global::UnityEngine.CanvasGroup>();
			if (!(duration <= 0f))
			{
				BgLayerAlphaFade(0f, duration, onFinished);
				return;
			}
			component.alpha = 0f;
			global::CP.SystemUtility.SafeCallback(onFinished);
		}

		public void ShowBgLayer(float duration, global::System.Action onFinished = null)
		{
			global::UnityEngine.CanvasGroup component = backLayer.GetComponent<global::UnityEngine.CanvasGroup>();
			if (!(duration <= 0f))
			{
				BgLayerAlphaFade(1f, duration, onFinished);
				return;
			}
			component.alpha = 1f;
			global::CP.SystemUtility.SafeCallback(onFinished);
		}

		public void AttachBgCover(float duration)
		{
			if (!(backCoverFader == null))
			{
				backCoverFader.gameObject.SetActive(value: true);
				ColorFader colorFader = backCoverFader;
				global::UnityEngine.Color targetColor = backCoverColorON;
				if (!(duration <= 0f))
				{
					colorFader.Play(targetColor, 0f, duration);
				}
				else
				{
					colorFader.Set(targetColor);
				}
			}
		}

		public void AttachBgCover(float duration, global::UnityEngine.Color color)
		{
			if (!(backCoverFader == null))
			{
				backCoverFader.gameObject.SetActive(value: true);
				ColorFader colorFader = backCoverFader;
				if (!(duration <= 0f))
				{
					colorFader.Play(color, 0f, duration);
				}
				else
				{
					colorFader.Set(color);
				}
			}
		}

		public void DetachBgCover(float duration)
		{
			if (!(backCoverFader == null))
			{
				ColorFader colorFader = backCoverFader;
				colorFader.IsAlphaZeroDeactive = true;
				global::UnityEngine.Color targetColor = backCoverColorOFF;
				if (!(duration <= 0f))
				{
					colorFader.Play(targetColor, 0f, duration);
					return;
				}
				colorFader.Set(targetColor);
				backCoverFader.gameObject.SetActive(value: false);
			}
		}

		private void BgLayerAlphaFade(float target, float duration, global::System.Action onFinished = null)
		{
			global::UnityEngine.CanvasGroup group = backLayer.GetComponent<global::UnityEngine.CanvasGroup>();
			((global::DG.Tweening.Tweener)global::DG.Tweening.DOTween.To(() => group.alpha, (float alpha) =>
			{
				group.alpha = alpha;
			}, target, duration)).OnComplete((global::DG.Tweening.TweenCallback)(() =>
			{
				global::CP.SystemUtility.SafeCallback(onFinished);
			}));
		}

		public void Play(global::System.Action onFinished)
		{
			onFinishedScenraio = onFinished;
			global::System.Collections.IEnumerator enumerator = playCoroutine;
			if (enumerator != null)
			{
				StopCoroutine(enumerator);
				playCoroutine = null;
			}
			playCoroutine = PlayCore(onFinished);
			global::UnityEngine.Coroutine coroutine = executer.StartCoroutine(playCoroutine);
		}

		private void SafeStopShakeEffect()
		{
			global::DG.Tweening.Tweener tweener = screenShakeTweener;
			if (tweener != null && tweener.IsActive())
			{
				tweener.Kill(complete: true);
			}
			screenShakeTweener = null;
			global::DG.Tweening.Tweener tweener2 = windowShakeTweener;
			if (tweener2 != null)
			{
				if (!tweener2.IsActive())
				{
					windowShakeTweener = null;
					return;
				}
				tweener2.Kill(complete: true);
			}
			windowShakeTweener = null;
		}

		private void SafeStopWindowShakeEffect()
		{
			global::DG.Tweening.Tweener tweener = windowShakeTweener;
			if (tweener != null && tweener.IsActive())
			{
				tweener.Kill(complete: true);
			}
		}

		public void Stop()
		{
			SafeStopShakeEffect();
			bgmVolumeTweener.SafeKill(callOnComplete: false);
			global::CP.SystemUtility.StopCoroutine(this, playCoroutine);
			foreach (global::System.Collections.IEnumerator actionCoroutine in actionCoroutines)
			{
				global::CP.SystemUtility.StopCoroutine(this, actionCoroutine);
			}
			global::System.Collections.Generic.List<global::System.Collections.IEnumerator> list = actionCoroutines;
			int count = list.Count;
			list.Clear();
		}

		public void PlaySkipAt(int restartSequenceId, global::System.Action onFinished)
		{
			if (IsPlayVoice)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopVoiceAll();
			}
			StopBgm(0f);
			Stop();
			Init();
			sequenceId = restartSequenceId;
			onFinishedScenraio = onFinished;
			Play(onFinished);
		}

		public void PlayUntil(int startSequenceId, global::System.Action onFinished)
		{
			executer.StartCoroutine(PlaySnippetUntil(startSequenceId, onFinished));
		}

		private int AdjustBookmarkSeaquenceId(int sequenceId)
		{
			int num;
			if (sequenceId < 1)
			{
				num = sequenceId;
				return num;
			}
			ScenarioSnippet[] snippets = scenarioScene.Snippets;
			int num2 = snippets.Length;
			ScenarioSnippet scenarioSnippet = snippets[(num2 >= sequenceId) ? sequenceId : (num2 + -1)];
			if (scenarioSnippet.Action != ScenarioSnippet.ActionType.Talk)
			{
				num = ((num2 >= sequenceId) ? sequenceId : (num2 + -1));
			}
			else if (!(scenarioSnippet.Delay > 0f))
			{
				num = ((num2 >= sequenceId) ? sequenceId : (num2 + -1));
			}
			else
			{
				if ((uint)(((num2 >= sequenceId) ? sequenceId : (num2 + -1)) + -1) >> 31 << 31 == 0)
				{
					ulong num3 = (uint)(((num2 >= sequenceId) ? sequenceId : (num2 + -1)) + -1);
					int num4 = ((num2 >= sequenceId) ? sequenceId : (num2 + -1)) + -1;
					num = ((num2 >= sequenceId) ? sequenceId : (num2 + -1));
					int num5 = num4;
					long num6 = (long)num3;
					while (true)
					{
						if ((uint)(((num2 >= sequenceId) ? sequenceId : (num2 + -1)) + -1) >= (uint)num2)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (snippets[(nint)num6].Action == ScenarioSnippet.ActionType.Talk)
						{
							long num7 = (uint)num;
							while (num <= ((num2 >= sequenceId) ? sequenceId : (num2 + -1)))
							{
								if (num2 == num)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if (snippets[(nint)num7].ProgressBehavior == ScenarioSnippet.ProgressType.WaitFinished)
								{
									goto end_IL_0258;
								}
								num7 = (uint)(num + 1);
								num++;
							}
						}
						if (num5 + -1 < 0)
						{
							num = ((num2 >= sequenceId) ? sequenceId : (num2 + -1));
							goto IL_042b;
						}
						num6 = (uint)(num5 + -1);
						num = num5;
						num5 += -1;
						continue;
						end_IL_0258:
						break;
					}
					return num;
				}
				num = ((num2 >= sequenceId) ? sequenceId : (num2 + -1));
			}
			IL_042b:
			while (!IsBookmarkableSnippet(scenarioSnippet))
			{
				if (num + -1 >= 0)
				{
					scenarioSnippet = scenarioScene.Snippets[num + -1];
					num += -1;
					continue;
				}
				num = 0;
				break;
			}
			return num;
		}

		private global::System.Collections.IEnumerator PlaySnippetUntil(int startSequenceId, global::System.Action onFinished)
		{
			ScenarioJumper scenarioJumper = new ScenarioJumper();
			scenarioJumper.Initialize(scenarioScene);
			int num = AdjustBookmarkSeaquenceId(startSequenceId);
			int targetSequenceId = num;
			ScenarioCueData cueData = scenarioJumper.Jump(num);
			ShowMenuAndHideMenuButton();
			if (ApplicationLocalSettings.LoadFromStorage().IsAutoScenario)
			{
				OnClickAutoMode();
			}
			InitBackground();
			yield return LoadLayoutFrom(cueData);
			if (menu != null)
			{
				BookMarkService bookMarkService = this.bookMarkService;
				if (bookMarkService != null)
				{
					int talkId = targetSequenceId;
					int storyEpisodeId = EpisodeId;
					playerData.IsSettingBookMark = bookMarkService.CreatedBookMark(talkId, storyEpisodeId);
					menu.Refresh(playerData);
				}
			}
			int num2 = targetSequenceId;
			isOnceSkipMode = true;
			sequenceId = num2;
			Play(onFinished);
		}

		private global::System.Collections.IEnumerator LoadLayoutFrom(ScenarioCueData cueData)
		{
			global::Sekai.Live2D.ScenarioModelView[] allCharacters = scenarioLive2dResourceManager.GetAllCharacters();
			if (allCharacters.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.Live2D.ScenarioModelView scenarioModelView = allCharacters[(nint)num];
					if (scenarioModelView.CurrentDisplayStatus == global::Sekai.Live2D.ScenarioModelView.DisplayStatus.Appear)
					{
						scenarioModelView.FadeOpacity(0f, 0f, null);
						scenarioModelView.CurrentDisplayStatus = global::Sekai.Live2D.ScenarioModelView.DisplayStatus.Hide;
					}
					if (num2 + 1 >= allCharacters.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			currentCharacterLayoutMode = cueData.LayoutMode;
			global::System.Collections.Generic.List<global::Sekai.Live2D.ScenarioModelView> hideCharacterList = LoadLayoutCharacter(cueData);
			LoadLayoutSound(cueData);
			LoadLayoutBackGround(cueData);
			LoadLayoutEffect(cueData);
			LoadLayoutTalkLog(cueData);
			yield return null;
			foreach (global::Sekai.Live2D.ScenarioModelView item in hideCharacterList)
			{
				HideCharacter(item.Character2dId, 0f, null);
				if (!(item.Model == null))
				{
					item.Model.IsRender = false;
				}
			}
		}

		private global::System.Collections.Generic.List<global::Sekai.Live2D.ScenarioModelView> LoadLayoutCharacter(ScenarioCueData cueData)
		{
			global::System.Collections.Generic.List<global::Sekai.Live2D.ScenarioModelView> list = new global::System.Collections.Generic.List<global::Sekai.Live2D.ScenarioModelView>();
			foreach (ScenarioCueElementCharacter item in cueData.Characters.Values.OrderBy((ScenarioCueElementCharacter x) => x.LastSeaquenceId))
			{
				ScenarioSnippetCharacterLayout layout = item.Layout;
				global::System.Collections.Generic.Dictionary<string, global::Sekai.ScenarioCueElementCharacterModel> models = item.models;
				int character2dId = layout.Character2dId;
				global::System.Collections.Generic.List<global::Sekai.ScenarioCueElementCharacterModel> list2 = models.Values.OrderBy((ScenarioCueElementCharacterModel x) => x.LastSeaquenceId).ToList();
				if (list2.IsNullOrEmpty())
				{
					continue;
				}
				scenarioLive2dResourceManager.SetupFirstCostume(character2dId, list2[0].CostumeType);
				foreach (ScenarioCueElementCharacterModel item2 in list2)
				{
					CheckAndChangeCostume(character2dId, item2.CostumeType);
					global::Sekai.Live2D.ScenarioModelView scenarioModelView = scenarioLive2dResourceManager.LoadCharacter(character2dId);
					scenarioModelView.Model.IsRender = true;
					if (!string.IsNullOrEmpty(item2.Motion))
					{
						scenarioModelView.Model.ChangeMotionForce(item2.Motion, 1f, 0f);
					}
					if (!string.IsNullOrEmpty(item2.Facial))
					{
						scenarioModelView.Model.ChangeFacial(item2.Facial);
					}
					ScenarioSnippetSpecialEffect specialEffect = item2.CharacterEffect.SpecialEffect;
					if (specialEffect == null)
					{
						continue;
					}
					switch (specialEffect.StringVal)
					{
					case "hologram":
					{
						AttachModelEffect(global::Sekai.Live2D.ScenarioModelView.ModelEffectType.Hologram, character2dId);
						ScenarioCueElementScenarioEffect characterEffect = item2.CharacterEffect;
						ScenarioSnippetSpecialEffect specialEffect2 = characterEffect.SpecialEffect;
						AttachScenarioEffectToCharacter(character2dId, specialEffect2.StringValSub, scenarioScene.Snippets[characterEffect.SeaquenceId], specialEffect2);
						break;
					}
					case "monitor":
						AttachModelEffect(global::Sekai.Live2D.ScenarioModelView.ModelEffectType.HologramMonitor, character2dId);
						break;
					case "blur":
					{
						if (float.TryParse(item2.CharacterEffect.SpecialEffect.StringValSub, out var result))
						{
							AttachModelEffect(global::Sekai.Live2D.ScenarioModelView.ModelEffectType.Blur, character2dId, result);
						}
						else
						{
							AttachModelEffect(global::Sekai.Live2D.ScenarioModelView.ModelEffectType.Blur, character2dId);
						}
						break;
					}
					case "none":
						AttachModelEffect(global::Sekai.Live2D.ScenarioModelView.ModelEffectType.None, character2dId);
						DetachScenarioEffectToCharacter(character2dId);
						break;
					}
				}
				global::Sekai.Live2D.ScenarioModelView scenarioModelView2 = scenarioLive2dResourceManager.LoadCharacter(character2dId);
				SetupCharaLayoutDepth(item.DepthType, scenarioModelView2, character2dId);
				if (item.DisplayStatus == global::Sekai.Live2D.ScenarioModelView.DisplayStatus.Appear)
				{
					ScenarioSnippetCharacterLayout layout2 = item.Layout;
					AppearCharacter(character2dId, layout2.SideTo, layout2.SideToOffsetX, null);
				}
				else
				{
					list.Add(scenarioModelView2);
				}
			}
			return list;
		}

		private void LoadLayoutBackGround(ScenarioCueData cueData)
		{
			if (string.IsNullOrEmpty(cueData.Background))
			{
				return;
			}
			ScreenManager instance = ScreenManager.Instance;
			float b = FirstCoverColor.b;
			float g = FirstCoverColor.g;
			float r = FirstCoverColor.r;
			instance.SetScreenCoverDirect(new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = 1f
			});
			ShowBackground(BgType.Background, AssetBundleNames.GetScenarioBackgroundName(cueData.Background), cueData.Background, () =>
			{
				OnFinishFirstBgLoaded();
				ScenarioSnippetSpecialEffect ambientColor = cueData.Effect.AmbientColor;
				if (ambientColor != null)
				{
					SetAmbientColor(ambientColor.EffectType);
				}
			});
		}

		private void LoadLayoutTalkLog(ScenarioCueData cueData)
		{
			foreach (ScenarioCueElementTalk talkLog in cueData.talkLogs)
			{
				ScenarioSnippetTalk snippet = talkLog.Snippet;
				ScenarioSnippetTalkVoice[] voices = snippet.Voices;
				string voieceId = string.Empty;
				if (voices != null && voices.Length != 0 && IsPlayVoice)
				{
					voieceId = voices[0].VoiceId;
				}
				ScenarioSnippetTalkCharacter scenarioSnippetTalkCharacter = snippet.TalkCharacters[0];
				talkWindow.AddLog(scenarioSnippetTalkCharacter.Character2dId, snippet.WindowDisplayName, CreateFinalSerifBody(snippet.Body), voieceId, talkLog.SeaquenceId);
			}
		}

		private void LoadLayoutSound(ScenarioCueData cueData)
		{
			if (!string.IsNullOrEmpty(cueData.Bgm.Name))
			{
				if (cueData.Bgm.AisacVolume >= 0f)
				{
					SoundManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
					ScenarioCueElementSound bgm = cueData.Bgm;
					instance.SetValueToBGMAISAC(bgm.Name, "BGM_VERTICAL", bgm.AisacVolume);
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.SetFirstBGMBlockIndex(cueData.Bgm.BlockIndex);
				currentBgmId = PlayBgm(cueData.Bgm.Name, 0.25f);
				if (cueData.Bgm.Volume < 1f)
				{
					SoundManager instance2 = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
					ScenarioCueElementSound bgm2 = cueData.Bgm;
					instance2.BGMPlayer.AisacVolume = bgm2.Volume;
				}
			}
			if (!string.IsNullOrEmpty(cueData.SpecialSE.Name))
			{
				ScenarioCueElementSound specialSE = cueData.SpecialSE;
				if (!playSEDict.ContainsKey(specialSE.Name))
				{
					SoundManager instance3 = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
					ScenarioCueElementSound specialSE2 = cueData.SpecialSE;
					uint value = instance3.FadePlaySE(specialSE2.Name, 0.25f, specialSE2.Volume);
					ScenarioCueElementSound specialSE3 = cueData.SpecialSE;
					playSEDict.Add(specialSE3.Name, value);
				}
			}
		}

		private void LoadLayoutEffect(ScenarioCueData cueData)
		{
			ScenarioCueElementEffect effect = cueData.Effect;
			switch (effect.ScreenEffectValue)
			{
			case ScenarioCueElementEffect.ScreenEffect.Sepia:
				studio.StudioCamera.AttachEffect(ScenarioStudioCamera.EffectType.Sepia);
				effect = cueData.Effect;
				break;
			case ScenarioCueElementEffect.ScreenEffect.FlashBack:
				studio.StudioCamera.AttachEffect(ScenarioStudioCamera.EffectType.Flashback);
				effect = cueData.Effect;
				break;
			}
			ScenarioSnippetSpecialEffect fadeOutSnippet = effect.FadeOutSnippet;
			if (fadeOutSnippet != null)
			{
				switch (fadeOutSnippet.EffectType)
				{
				case ScenarioSnippetSpecialEffect.SpecialEffectType.BlackOut:
				{
					ColorFader colorFader = frontCoverFader;
					float b = ColorUtility.BLACK_ALPHA_1.b;
					float a = ColorUtility.BLACK_ALPHA_1.a;
					float r = ColorUtility.BLACK_ALPHA_1.r;
					float g = ColorUtility.BLACK_ALPHA_1.g;
					colorFader.Set(new global::UnityEngine.Color
					{
						r = r,
						g = g,
						b = b,
						a = a
					});
					break;
				}
				case ScenarioSnippetSpecialEffect.SpecialEffectType.WhiteOut:
				case ScenarioSnippetSpecialEffect.SpecialEffectType.SekaiOut:
				{
					ColorFader colorFader = frontCoverFader;
					float a = ColorUtility.WHITE_ALPHA_1.a;
					float b = ColorUtility.WHITE_ALPHA_1.b;
					float g = ColorUtility.WHITE_ALPHA_1.g;
					float r = ColorUtility.WHITE_ALPHA_1.r;
					colorFader.Set(new global::UnityEngine.Color
					{
						r = r,
						g = g,
						b = b,
						a = a
					});
					break;
				}
				}
			}
			ScenarioCueElementEffect effect2 = cueData.Effect;
			if (effect2.ScreenShake != null)
			{
				ScreenShakeInfinity();
				effect2 = cueData.Effect;
			}
			if (effect2.WindowShake != null)
			{
				WindowShakeInfinity();
				effect2 = cueData.Effect;
			}
			foreach (ScenarioCueElementScenarioEffect scenarioEffect in effect2.ScenarioEffects)
			{
				PlayScenarioEffect(scenarioScene.Snippets[scenarioEffect.SeaquenceId], scenarioEffect.SpecialEffect);
			}
			ScenarioCueElementEffect effect3 = cueData.Effect;
			float x = effect3.CameraPosition.x;
			float y = effect3.CameraPosition.y;
			float z = effect3.CameraPosition.z;
			float x2 = global::UnityEngine.Vector3.zero.x;
			float y2 = global::UnityEngine.Vector3.zero.y;
			float z2 = global::UnityEngine.Vector3.zero.z;
			if (!((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2)) < 9.9999994E-11f))
			{
				ScenarioCueElementEffect effect4 = cueData.Effect;
				ScenarioStudioCamera studioCamera = studio.StudioCamera;
				float x3 = effect4.CameraPosition.x;
				float y3 = effect4.CameraPosition.y;
				global::UnityEngine.Vector3 localPosition = studioCamera.transform.localPosition;
				studio.StudioCamera.CameraMove(onFinished: () =>
				{
				}, position: new global::UnityEngine.Vector3
				{
					x = x3,
					y = y3,
					z = localPosition.z
				}, duration: 0f);
			}
			ScenarioCueElementEffect effect5 = cueData.Effect;
			float cameraZoom = effect5.CameraZoom;
			if (cameraZoom != 1f)
			{
				global::DG.Tweening.Tweener tweener = scenarioRoot.transform.DOScale(cameraZoom, 0f).OnComplete(() =>
				{
				});
				effect5 = cueData.Effect;
			}
			if (effect5.IsEnabledBackgroundBlur)
			{
				if (backgroundBlurMaterial == null)
				{
					backgroundBlurMaterial = global::UnityEngine.Resources.Load<global::UnityEngine.Material>("Materials/UI/UIGaussianBlur");
				}
				backgroundImage.material = backgroundBlurMaterial;
				isBackGroundBlurActive = true;
			}
			else
			{
				isBackGroundBlurActive = false;
				if (backgroundBlurMaterial != null && backgroundImage.material == backgroundBlurMaterial)
				{
					backgroundImage.material = null;
				}
			}
			global::UnityEngine.Transform parent = backgroundImage.transform.parent;
			float dollyZoomBackgroundScale = cueData.Effect.DollyZoomBackgroundScale;
			float y4 = global::UnityEngine.Vector3.one.y;
			float z3 = global::UnityEngine.Vector3.one.z;
			float x4 = global::UnityEngine.Vector3.one.x;
			parent.localScale = new global::UnityEngine.Vector3
			{
				x = dollyZoomBackgroundScale * x4,
				y = dollyZoomBackgroundScale * y4,
				z = dollyZoomBackgroundScale * z3
			};
			ScenarioCueElementEffect effect6 = cueData.Effect;
			if (!(effect6.DollyZoomBlurIntensity > 0f))
			{
				float dollyZoomDistortionStrength = effect6.DollyZoomDistortionStrength;
				if (dollyZoomDistortionStrength != 0f)
				{
					float num = dollyZoomDistortionStrength;
					float num2 = 0f;
					if (!(!(num >= num2) & !(num <= num2)))
					{
						goto IL_0a13;
					}
				}
				if (dollyZoomBlurMaterial != null && backgroundImage.material == dollyZoomBlurMaterial)
				{
					dollyZoomBlurMaterial.SetFloat("_SamplingDistance", 0f);
					dollyZoomBlurMaterial.SetFloat("_DistortionStrength", 0f);
					backgroundImage.material = null;
				}
				return;
			}
			IL_0a13:
			global::UnityEngine.Material orCreateDollyZoomMaterial = GetOrCreateDollyZoomMaterial();
			if (orCreateDollyZoomMaterial != null)
			{
				orCreateDollyZoomMaterial.SetFloat("_SamplingDistance", cueData.Effect.DollyZoomBlurIntensity);
				orCreateDollyZoomMaterial.SetFloat("_DistortionStrength", cueData.Effect.DollyZoomDistortionStrength);
				backgroundImage.material = orCreateDollyZoomMaterial;
			}
		}

		private global::System.Collections.IEnumerator PlayCore(global::System.Action onFinished)
		{
			int i = 0;
			yield return null;
			while (true)
			{
				int num = i;
				i = num + 1;
				if (num + 1 >= 10)
				{
					break;
				}
				yield return null;
			}
			while (true)
			{
				ScenarioSnippet[] snippets = scenarioScene.Snippets;
				int num2 = sequenceId;
				if (num2 >= snippets.Length)
				{
					break;
				}
				currentSnippet = snippets[num2];
				ScenarioSnippet snippet = currentSnippet;
				yield return executer.InternalProcess(WaitOtherFinished(snippet));
				if (executeSnippets.ContainsKey(currentSnippet))
				{
					global::CP.LogUtility.LogError("ERROR snippet is already register!! sequenceId:{0}", sequenceId);
				}
				else
				{
					executeSnippets.Add(currentSnippet, new SnippetParam());
				}
				OnChangeCurrentSnippet(currentSnippet);
				ScenarioSnippet scenarioSnippet = currentSnippet;
				global::System.Collections.IEnumerator enumerator = actionMethods[scenarioSnippet.Action](currentSnippet);
				bool flag = IsBookmarkableSnippet(currentSnippet);
				if (flag)
				{
					BookmarkSequenceId = sequenceId;
				}
				if (menu != null && bookMarkService != null)
				{
					global::Sekai.Scenario.ScenarioPlayerData scenarioPlayerData = playerData;
					scenarioPlayerData.CanBookMark = flag || talkingSnippet != null;
					menu.Refresh(scenarioPlayerData);
				}
				executer.Execute(enumerator);
				actionCoroutines.Add(enumerator);
				sequenceId++;
			}
			yield return StartCoroutine(WaitAllFinished());
			StopScenarioEffectAll(isForceStop: true);
			CleanupSounds();
			yield return global::CP.SystemUtility.WaitForSeconds(playedWaitTime);
			DestroyObjects();
			ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
			applicationLocalSettings.IsAutoScenario = playerData.IsAutoMode;
			ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
			onFinished?.Invoke();
			OnStoryEnd?.Invoke();
			ExecuteStoryLog();
			executer.StopAllCoroutines();
		}

		private bool IsBookmarkableSnippet(ScenarioSnippet snippet)
		{
			switch (snippet.Action)
			{
			case ScenarioSnippet.ActionType.SpecialEffect:
				if (scenarioScene.SpecialEffectData[snippet.ReferenceIndex].EffectType != ScenarioSnippetSpecialEffect.SpecialEffectType.Telop)
				{
					return false;
				}
				return true;
			default:
				return false;
			case ScenarioSnippet.ActionType.Talk:
				return true;
			}
		}

		private SnippetParam GetSnippetParam(ScenarioSnippet snippet)
		{
			if (executeSnippets.ContainsKey(snippet))
			{
				return executeSnippets[snippet];
			}
			return null;
		}

		private void OnChangeNextSnippet(ScenarioSnippet currentSnippet)
		{
		}

		public bool IsAllSkip()
		{
			return playerData.IsAllSkip;
		}

		private void ExecuteStoryLog()
		{
			UserStoryLogSetting userStoryLogSetting = settingData;
			if (!userStoryLogSetting.UseSkip)
			{
				global::Sekai.Scenario.ScenarioPlayerData scenarioPlayerData = playerData;
				userStoryLogSetting.AutoFinish = (userStoryLogSetting.UseAuto = scenarioPlayerData.IsAutoMode);
				userStoryLogSetting.UseSkip = scenarioPlayerData.IsAllSkip;
				userStoryLogSetting.UseFastRead = isOnceSkipMode;
				userStoryLogSetting.Voice = IsPlayVoice;
				userStoryLogSetting.FastForward = scenarioPlayerData.IsOnceSkipMode;
				userStoryLogSetting.NumPages = talkWindow?.TapCount ?? 0;
				userStoryLogSetting.ContinuousPlayStart = ContinuousPlayStart;
			}
			UserDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
			UserStoryLogSetting userStoryLogSetting2 = settingData;
			EpisodeMusicVideoWatchedData episodeMusicVideoWatchedData = instance.EpisodeMusicVideoWatchedData;
			userStoryLogSetting2.playMusicVideo = episodeMusicVideoWatchedData != null;
			if (episodeMusicVideoWatchedData != null)
			{
				int musicVocalId = episodeMusicVideoWatchedData.musicVocalId;
				MusicCategory category = episodeMusicVideoWatchedData.category;
				userStoryLogSetting2.musicVocalId = musicVocalId;
				userStoryLogSetting2.musicCategoryName = category;
				userStoryLogSetting2.musicVideoNoSkip = (byte)(sbyte)((episodeMusicVideoWatchedData.isSkip ? 1u : 0u) ^ 1u) != 0;
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.EpisodeMusicVideoWatchedData = null;
			OnStoryEndLog?.Invoke(settingData);
			UserStoryLogSetting userStoryLogSetting3 = new UserStoryLogSetting();
			userStoryLogSetting3.playedBackgroundMusicIds = new global::System.Collections.Generic.List<int>();
			settingData = userStoryLogSetting3;
		}

		public void UseConsecutivePlayButton(bool enable)
		{
			playerData.EnabledConsecutiveScenarioPlay = enable;
		}

		public void EnabledBookMarkButton(bool enabled)
		{
			playerData.EnabledBookMark = enabled;
		}

		private void DestroyExecuter()
		{
			if (!global::CP.GameObjectUtility.IsNull(executer))
			{
				UnityEngine.Object.Destroy(executer.gameObject);
				executer = null;
			}
		}

		private void OnDestroy()
		{
			DestroyExecuter();
		}

		public void PreloadLive2dModels(ScenarioSceneData useScenario)
		{
			scenarioLive2dResourceManager.PreLoadCharacters(useScenario);
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::System.Collections.Generic.Dictionary<int, global::Sekai.ScenarioSnippetTalk>> DebugGetTalkDatas()
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => scenarioScene != null);
			return scenarioScene.Snippets.Where((ScenarioSnippet snippet) => snippet.Action == ScenarioSnippet.ActionType.Talk).ToDictionary((ScenarioSnippet snippet) => snippet.Index, (ScenarioSnippet snippet) => scenarioScene.TalkData[snippet.ReferenceIndex]);
		}

		public void DebugAllSkip()
		{
			global::Sekai.Scenario.ScenarioPlayerData scenarioPlayerData = playerData;
			UserStoryLogSetting userStoryLogSetting = settingData;
			bool isAutoMode = scenarioPlayerData.IsAutoMode;
			userStoryLogSetting.UseSkip = true;
			userStoryLogSetting.UseAuto = isAutoMode;
			userStoryLogSetting.AutoFinish = isAutoMode;
			userStoryLogSetting.UseFastRead = isOnceSkipMode;
			userStoryLogSetting.Voice = IsPlayVoice;
			userStoryLogSetting.FastForward = scenarioPlayerData.IsSkipMode;
			userStoryLogSetting.NumPages = talkWindow?.TapCount ?? 0;
			userStoryLogSetting.ContinuousPlayStart = ContinuousPlayStart;
			ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
			applicationLocalSettings.IsAutoScenario = playerData.IsAutoMode;
			ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
			ExecuteAllSkip();
		}

		public void DebugRefreshScenarioData()
		{
			scenarioScene = null;
		}

		public ScenarioPlayer()
		{
			modelColorNormal.r = 1f;
			modelColorNormal.g = 1f;
			modelColorNormal.b = 1f;
			modelColorNormal.a = 1f;
			modelColorEvening.r = 0.99f;
			modelColorEvening.g = 0.9f;
			modelColorEvening.b = 0.8f;
			modelColorEvening.a = 1f;
			modelColorNight.r = 0.83f;
			modelColorNight.g = 0.86f;
			modelColorNight.b = 0.91f;
			modelColorNight.a = 1f;
			movieResolution.x = 2338f;
			movieResolution.y = 1080f;
			shakeWindowBasePosition.x = 0f;
			shakeWindowBasePosition.y = -8f;
			playerData = new global::Sekai.Scenario.ScenarioPlayerData();
			actionCoroutines = new global::System.Collections.Generic.List<global::System.Collections.IEnumerator>();
			showCoverStillBgloaded = true;
			timeMultiplierInSkipMode = 0.5f;
			layoutMap = new ScenarioCharacterLayoutMap();
			busyLayoutCharacter = new global::System.Collections.Generic.HashSet<int>();
			backCoverColorON = new global::UnityEngine.Color
			{
				r = 0.27f,
				g = 0.27f,
				b = 0.4f,
				a = 0.3f
			};
			backCoverColorOFF = new global::UnityEngine.Color
			{
				r = 0.27f,
				g = 0.27f,
				b = 0.4f,
				a = 0.3f
			};
			backingBgBundleName = string.Empty;
			hideTargetGraphics = new global::System.Collections.Generic.List<global::UnityEngine.UI.Graphic>();
			hideTargetRenderers = new global::System.Collections.Generic.List<global::UnityEngine.Renderer>();
			currentBackgroundName = string.Empty;
		}
	}
}
