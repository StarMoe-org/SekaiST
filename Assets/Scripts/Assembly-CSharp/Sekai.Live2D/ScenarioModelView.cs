using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CP;
using DG.Tweening;
using UnityEngine;

namespace Sekai.Live2D
{
	public class ScenarioModelView : Live2DModelView<ScenarioModel>
	{
		public enum DisplayStatus
		{
			NoneAppear,
			Hide,
			Appear
		}

		public enum DrawOrder
		{
			None,
			Front,
			Back
		}

		public enum ModelEffectType
		{
			None,
			ShadeTree,
			LossLikely,
			Cloud,
			ShadeTreeWide,
			Hologram,
			HologramMonitor,
			Blur
		}

		public enum AmbientColorType
		{
			Afternoon,
			Evening,
			Night
		}

		private readonly global::UnityEngine.Color modelColorAfternoon = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		private readonly global::UnityEngine.Color modelColorEvening = new global::UnityEngine.Color
		{
			r = 0.99f,
			g = 0.9f,
			b = 0.8f,
			a = 1f
		};

		private readonly global::UnityEngine.Color modelColorNight = new global::UnityEngine.Color
		{
			r = 0.83f,
			g = 0.86f,
			b = 0.91f,
			a = 1f
		};

		public const int DRAW_ORDER_TALK = 10;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject shakeTargetObject;

		private global::UnityEngine.Vector3 currentPosition;

		private global::UnityEngine.Vector3 baseScale = global::UnityEngine.Vector3.one;

		private global::UnityEngine.Vector3 currentScale = global::UnityEngine.Vector3.one;

		private int depthOffset;

		private int character2dId;

		private string costumeType;

		private DisplayStatus displayStatus;

		private global::UnityEngine.Vector3 shakePosition = global::UnityEngine.Vector3.zero;

		private global::UnityEngine.Vector3 backupPosition;

		private global::Sekai.ScenarioSnippet snippet;

		private global::System.Collections.Generic.Dictionary<string, global::Sekai.ScenarioEffector> attachEffects;

		private global::DG.Tweening.Tweener horizontalMoveTween;

		private global::DG.Tweening.Tweener verticalMoveTween;

		private Live2DModelEffectBase currentEffect;

		public global::System.Collections.Generic.Dictionary<string, global::Sekai.ScenarioEffector> AttachEffects => attachEffects;

		public global::UnityEngine.GameObject ShakeTargetObject => shakeTargetObject;

		public global::UnityEngine.Vector3 CurrentPosition => currentPosition;

		public int Character2dId => character2dId;

		public string CostumeType => costumeType;

		public DisplayStatus CurrentDisplayStatus
		{
			get
			{
				return displayStatus;
			}
			set
			{
				displayStatus = value;
				if (!(Model == null))
				{
					ScenarioModel model;
					bool isRender;
					switch (displayStatus)
					{
					default:
						return;
					case DisplayStatus.Appear:
						model = Model;
						isRender = true;
						break;
					case DisplayStatus.Hide:
						model = Model;
						isRender = false;
						break;
					}
					model.IsRender = isRender;
				}
			}
		}

		public global::Sekai.ScenarioSnippet RefSnippet { get; set; }

		public global::UnityEngine.Vector3 ShakePosition
		{
			get
			{
				return shakePosition;
			}
			set
			{
				shakePosition = value;
				UpdateLocalPosition();
			}
		}

		public global::UnityEngine.Texture ModelTexture => rawImage.texture;

		public ModelEffectType CurrentEffectType { get; private set; }

		protected override void Start()
		{
			base.Start();
		}

		public void SetUp(global::Sekai.ScenarioCharacterResourceSet resourceSet, ScenarioModel model)
		{
			character2dId = resourceSet.Character2dId;
			costumeType = resourceSet.CostumeType;
			attachEffects = new global::System.Collections.Generic.Dictionary<string, global::Sekai.ScenarioEffector>();
			BindModel(model);
			model.SetCharacterId(character2dId);
			DetachEffectAll();
		}

		public void SetUp(int character2dId, string costumeType, ScenarioModel model)
		{
			this.character2dId = character2dId;
			this.costumeType = costumeType;
			attachEffects = new global::System.Collections.Generic.Dictionary<string, global::Sekai.ScenarioEffector>();
			BindModel(model);
			model.SetCharacterId(this.character2dId);
			DetachEffectAll();
		}

		public void BackupPosition()
		{
			backupPosition = currentPosition;
		}

		public void RestorePosition()
		{
			currentPosition = backupPosition;
			UpdateLocalPosition();
		}

		public void SetPositionX(float x)
		{
			currentPosition.x = x;
			UpdateLocalPosition();
		}

		public void SetPositionY(float y)
		{
			currentPosition.y = y;
			UpdateLocalPosition();
		}

		public void SetPositionZ(float z)
		{
			currentPosition.z = z;
			UpdateLocalPosition();
		}

		public void SetSibling(int order)
		{
			rectTransform.SetSiblingIndex(order);
		}

		private void UpdateLocalPosition()
		{
			global::UnityEngine.RectTransform rectTransform = base.rectTransform;
			if (rectTransform is null)
			{
				throw new global::System.NullReferenceException();
			}
			float z = currentPosition.z;
			float z2 = shakePosition.z;
			float x = currentPosition.x;
			float y = currentPosition.y;
			float x2 = shakePosition.x;
			float y2 = shakePosition.y;
			rectTransform.anchoredPosition3D = new global::UnityEngine.Vector3
			{
				x = x + x2,
				y = y + y2,
				z = z + z2
			};
		}

		public void MoveToSideHorizontal(float targetX, float duration, global::System.Action onFinished)
		{
			horizontalMoveTween?.Kill();
			if (duration == 0f)
			{
				currentPosition.x = targetX;
				UpdateLocalPosition();
				onFinished?.Invoke();
				return;
			}
			horizontalMoveTween = global::DG.Tweening.DOTween.To(() => currentPosition.x, (float positionX) =>
			{
				ScenarioModelView scenarioModelView = this;
				scenarioModelView.currentPosition.x = positionX;
				scenarioModelView.UpdateLocalPosition();
			}, targetX, duration);
			global::DG.Tweening.Tweener tweener = horizontalMoveTween.SetEase(global::DG.Tweening.Ease.Linear);
			horizontalMoveTween.OnComplete(() =>
			{
				global::CP.SystemUtility.SafeCallback(onFinished);
			});
		}

		public void MoveToSideVertical(float targetY, float duration, global::System.Action onFinished)
		{
			verticalMoveTween?.Kill();
			if (duration == 0f)
			{
				currentPosition.y = targetY;
				UpdateLocalPosition();
				onFinished?.Invoke();
				return;
			}
			verticalMoveTween = global::DG.Tweening.DOTween.To(() => currentPosition.y, (float positionY) =>
			{
				ScenarioModelView scenarioModelView = this;
				scenarioModelView.currentPosition.y = positionY;
				scenarioModelView.UpdateLocalPosition();
			}, targetY, duration);
			global::DG.Tweening.Tweener tweener = verticalMoveTween.SetEase(global::DG.Tweening.Ease.Linear);
			verticalMoveTween.OnComplete(() =>
			{
				global::CP.SystemUtility.SafeCallback(onFinished);
			});
		}

		private void UpdatePositionX(float positionX)
		{
			currentPosition.x = positionX;
			UpdateLocalPosition();
		}

		private void UpdatePositionY(float positionY)
		{
			currentPosition.y = positionY;
			UpdateLocalPosition();
		}

		public void VisibleScenarioEffect(bool visible)
		{
			foreach (global::Sekai.ScenarioEffector value in attachEffects.Values)
			{
				value.gameObject.SetActive(visible);
			}
		}

		public void AttachEffect(string resourceName, global::Sekai.ScenarioEffector effector)
		{
			if (!attachEffects.ContainsKey(resourceName))
			{
				attachEffects.Add(resourceName, effector);
			}
		}

		public void DetachEffectAll()
		{
			string[] array = attachEffects.Keys.ToArray();
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				DetachEffect(array[(nint)num]);
				if (num + 1L >= array.Length)
				{
					break;
				}
				num++;
			}
		}

		public void DetachEffect(string resourceName)
		{
			if (attachEffects.ContainsKey(resourceName))
			{
				attachEffects[resourceName].ForceStop();
				attachEffects.Remove(resourceName);
			}
		}

		public override void Destroy(bool isUnloadAB, bool immediate = false, bool isDestroyGameObject = true)
		{
			base.Destroy(isUnloadAB: false, immediate, isDestroyGameObject);
		}

		public T AttachEffect<T>(ModelEffectType effectType) where T : Live2DModelEffectBase
		{
			DetachEffect();
			CurrentEffectType = effectType;
			T val2;
			if ((uint)(effectType + -1) <= 6u)
			{
				switch (effectType + -1)
				{
				case ModelEffectType.HologramMonitor:
					currentEffect = rawImage.gameObject.AddComponent<Live2DBlurController>();
					currentEffect.Setup();
					break;
				case ModelEffectType.ShadeTreeWide:
				case ModelEffectType.Hologram:
					currentEffect = rawImage.gameObject.AddComponent<Live2DHologramController>();
					currentEffect.Setup();
					break;
				case ModelEffectType.Cloud:
					currentEffect = rawImage.gameObject.AddComponent<Live2DShadeTreeWideController>();
					currentEffect.Setup();
					((Live2DShadeTreeWideController)currentEffect).ReferenceTransform = rectTransform;
					break;
				case ModelEffectType.LossLikely:
					currentEffect = rawImage.gameObject.AddComponent<Live2DCloudController>();
					currentEffect.Setup();
					break;
				case ModelEffectType.ShadeTree:
					currentEffect = rawImage.gameObject.AddComponent<Live2DLossLikelyController>();
					currentEffect.Setup();
					break;
				default:
					currentEffect = rawImage.gameObject.AddComponent<Live2DShadeTreeController>();
					currentEffect.Setup();
					break;
				}
				if (!(currentEffect is T val))
				{
					val2 = null;
				}
				else
				{
					val2 = val;
					if (val2 is null)
					{
						throw new global::System.InvalidCastException();
					}
				}
			}
			else
			{
				val2 = null;
			}
			return val2;
		}

		public void DetachEffect()
		{
			if (currentEffect != null)
			{
				currentEffect.Destroy();
			}
			CurrentEffectType = ModelEffectType.None;
			currentEffect = null;
		}

		public void SetAmbientColor(AmbientColorType colorType)
		{
			float r;
			float g;
			float b;
			switch (colorType)
			{
			default:
				return;
			case AmbientColorType.Afternoon:
				r = modelColorAfternoon.r;
				g = modelColorAfternoon.g;
				b = modelColorAfternoon.b;
				break;
			case AmbientColorType.Evening:
				r = modelColorEvening.r;
				g = modelColorEvening.g;
				b = modelColorEvening.b;
				break;
			case AmbientColorType.Night:
				r = modelColorNight.r;
				g = modelColorNight.g;
				b = modelColorNight.b;
				break;
			}
			SetColor(r, g, b);
		}

		public void AttachModelScenarioEffect(string assetBundleName, global::Sekai.ScenarioSnippet snippet, global::Sekai.ScenarioSnippetSpecialEffect specialEff)
		{
			global::Sekai.AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(assetBundleName);
			string fileNameWithoutExtension = global::System.IO.Path.GetFileNameWithoutExtension(assetBundleName);
			global::Sekai.ScenarioEffector scenarioEffector = global::CP.GameObjectUtility.Instantiate<global::Sekai.ScenarioEffector>(assetBundleLoader.LoadResource<global::UnityEngine.GameObject>(fileNameWithoutExtension), transform, $"{fileNameWithoutExtension}_{character2dId}");
			scenarioEffector.Setup(snippet, specialEff, assetBundleName);
			scenarioEffector.Play();
			scenarioEffector.OnStop = null;
			scenarioEffector.OnDestroy = null;
			AttachEffect(fileNameWithoutExtension, scenarioEffector);
			if (displayStatus != DisplayStatus.Appear)
			{
				VisibleScenarioEffect(visible: false);
			}
		}

		public void SetTransformData(global::Sekai.ScenarioCharacterTransformData data)
		{
			currentPosition.x = data.Position.x;
			UpdateLocalPosition();
			currentPosition.y = data.Position.y;
			UpdateLocalPosition();
			baseScale = new global::UnityEngine.Vector3
			{
				x = data.Scale.x,
				y = data.Scale.x
			};
			UpdateCurrentScale();
		}

		public void SetScale(float scaleX, float scaleY)
		{
			baseScale = new global::UnityEngine.Vector3
			{
				x = scaleX,
				y = scaleX
			};
			UpdateCurrentScale();
		}

		private void UpdateCurrentScale()
		{
			float y = global::Sekai.ScreenManager.Instance.ContentSize.y;
			float x = baseScale.x;
			currentScale = new global::UnityEngine.Vector3
			{
				x = y * x * (1f / 1024f),
				y = y * x * (1f / 1024f),
				z = 1f
			};
			UpdateScaleWithScreenSize(y * x * (1f / 1024f), y * x * (1f / 1024f));
		}
	}
}
