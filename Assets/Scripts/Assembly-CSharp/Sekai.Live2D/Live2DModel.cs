using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Beebyte.Obfuscator;
using CP;
using Live2D.Cubism.Core;
using Live2D.Cubism.Framework;
using Live2D.Cubism.Framework.MouthMovement;
using Live2D.Cubism.Rendering;
using ReSekai.Decompiler;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.Live2D
{
	public class Live2DModel : global::UnityEngine.MonoBehaviour
	{
		public enum MotionEventType
		{
			eyeblink
		}

		public enum MotionLayer
		{
			Body,
			Face
		}

		protected readonly char[] eventArgsSplitParam = new char[1] { ',' };

		protected global::UnityEngine.Animator animator;

		protected global::CP.PlayableAnimator playableAnimator;

		protected global::Live2D.Cubism.Rendering.CubismRenderController renderController;

		protected Live2DEyeBlinkController eyeBlinkController;

		protected global::Live2D.Cubism.Framework.MouthMovement.CubismMouthController mouthController;

		protected global::Live2D.Cubism.Framework.CubismEyeBlinkController cubismEyeBlinkController;

		protected global::UnityEngine.RenderTexture renderTexture;

		protected Live2DRenderStudio renderStudio;

		protected bool isRender;

		protected global::System.Collections.Generic.Dictionary<string, global::Sekai.Live2D.Live2DBuildMotionMetaData> motionMetaMap;

		protected global::Live2D.Cubism.Core.CubismParameter breathParam;

		protected internal float breathDegree;

		protected float breathVector;

		protected float breathInfluence = 1f;

		protected Live2DVoice voice;

		protected RenderOrientation orientation;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float targetMouthValue = 0.5f;

		[global::UnityEngine.SerializeField]
		private float lipSyncK1 = 1f;

		[global::UnityEngine.SerializeField]
		private float lipSyncK2 = 1.75f;

		public string SourceBundleName { get; internal set; }

		public global::Live2D.Cubism.Core.CubismModel Model { get; protected set; }

		public global::UnityEngine.Animator Animator => animator;

		public bool IsRender
		{
			get
			{
				return isRender;
			}
			set
			{
				isRender = value;
				gameObject.SetActive(value);
				global::CP.SystemUtility.SafeCallback(this.OnChangeRenderActive, this);
			}
		}

		public Live2DRenderStudio RenderStudio => renderStudio;

		public global::UnityEngine.RenderTexture RenderTexture => renderTexture;

		public Live2DVoice Voice => voice;

		public RenderOrientation RenderOrientation
		{
			get
			{
				return orientation;
			}
			set
			{
				orientation = value;
				if (renderStudio != null)
				{
					renderStudio.ChangeRenderOrientation(orientation);
				}
			}
		}

		public string CurrentMotionName
		{
			get
			{
				if (playableAnimator == null)
				{
					return string.Empty;
				}
				return playableAnimator.GetCurrentAnimationName(0);
			}
		}

		public string CurrentFacialName
		{
			get
			{
				if (playableAnimator == null)
				{
					return string.Empty;
				}
				return playableAnimator.GetCurrentAnimationName(1);
			}
		}

		public event global::System.Action<global::Sekai.Live2D.Live2DModel> OnChangeRenderActive;

		public event global::System.Action<global::Sekai.Live2D.Live2DModel> OnDestroyModel;

		public virtual void Initialize(global::Live2D.Cubism.Core.CubismModel model)
		{
			motionMetaMap = new global::System.Collections.Generic.Dictionary<string, global::Sekai.Live2D.Live2DBuildMotionMetaData>();
			orientation = RenderOrientation.Landscape;
			Model = model;
			BuildModelComponent();
		}

		private void OnValidate()
		{
		}

		public void UpdateRenderOrientation()
		{
			if (renderStudio != null)
			{
				renderStudio.ChangeRenderOrientation(orientation);
			}
		}

		public virtual void BuildModelComponent()
		{
			animator = gameObject.AddComponent<global::UnityEngine.Animator>();
			playableAnimator = gameObject.AddComponent<global::CP.PlayableAnimator>();
			renderController = GetComponent<global::Live2D.Cubism.Rendering.CubismRenderController>();
			renderController.SortingMode = global::Live2D.Cubism.Rendering.CubismSortingMode.BackToFrontOrder;
			cubismEyeBlinkController = gameObject.AddComponent<global::Live2D.Cubism.Framework.CubismEyeBlinkController>();
			cubismEyeBlinkController.BlendMode = global::Live2D.Cubism.Framework.CubismParameterBlendMode.Multiply;
			global::Live2D.Cubism.Core.CubismParameter cubismParameter = Model.Parameters.FindById("PARAM_EYE_L_OPEN");
			if (cubismParameter == null)
			{
				cubismParameter = Model.Parameters.FindById("ParamEyeLOpen");
			}
			if (cubismParameter != null && cubismParameter.GetComponent<global::Live2D.Cubism.Framework.CubismEyeBlinkParameter>() == null)
			{
				global::Live2D.Cubism.Framework.CubismEyeBlinkParameter cubismEyeBlinkParameter = cubismParameter.gameObject.AddComponent<global::Live2D.Cubism.Framework.CubismEyeBlinkParameter>();
			}
			global::Live2D.Cubism.Core.CubismParameter cubismParameter2 = Model.Parameters.FindById("PARAM_EYE_R_OPEN");
			if (cubismParameter2 == null)
			{
				cubismParameter2 = Model.Parameters.FindById("ParamEyeROpen");
			}
			if (cubismParameter2 != null && cubismParameter2.GetComponent<global::Live2D.Cubism.Framework.CubismEyeBlinkParameter>() == null)
			{
				global::Live2D.Cubism.Framework.CubismEyeBlinkParameter cubismEyeBlinkParameter2 = cubismParameter2.gameObject.AddComponent<global::Live2D.Cubism.Framework.CubismEyeBlinkParameter>();
			}
			Live2DEyeBlinkController live2DEyeBlinkController = (eyeBlinkController = gameObject.AddComponent<Live2DEyeBlinkController>());
			Live2DEyeBlinkController live2DEyeBlinkController2 = eyeBlinkController;
			Live2DEyeBlinkController.Status currentStatus = live2DEyeBlinkController2.CurrentStatus;
			live2DEyeBlinkController2.Mean = 3f;
			live2DEyeBlinkController.Sleep();
			global::Live2D.Cubism.Core.CubismParameter cubismParameter3 = Model.Parameters.FindById("PARAM_MOUTH_OPEN_Y");
			if (cubismParameter3 == null)
			{
				cubismParameter3 = Model.Parameters.FindById("ParamMouthOpenY");
			}
			if (cubismParameter3 != null)
			{
				global::Live2D.Cubism.Framework.MouthMovement.CubismMouthParameter cubismMouthParameter = cubismParameter3.gameObject.AddComponent<global::Live2D.Cubism.Framework.MouthMovement.CubismMouthParameter>();
			}
			voice = new Live2DVoice();
			voice.SetUp(cubismParameter3);
			breathParam = Model.Parameters.FindById("PARAM_BREATH");
			if (breathParam == null)
			{
				breathParam = Model.Parameters.FindById("ParamBreath");
			}
			if (breathParam != null)
			{
				breathDegree = UnityEngine.Random.Range(0, 360);
				breathVector = 2f;
				breathInfluence = 0.5f;
			}
		}

		public virtual void SetupMotion(Live2DModelLoader modelLoader, Live2DMotionLoader motionLoader)
		{
			playableAnimator.Initialize(gameObject.name + "Graph", 3, global::CP.PlayableAnimator.InputPlayableUseType.Recycle, 8);
			playableAnimator.SetTimeUpdateMode(global::UnityEngine.Playables.DirectorUpdateMode.GameTime);
			if (motionLoader.Motions != null)
			{
				int num = motionLoader.Motions.Length;
				int num2 = 0;
				long num3 = 0L;
				while (num2 < num)
				{
					RegisterMotion(modelLoader, motionLoader, MotionLayer.Body, motionLoader.Motions[(nint)num3].Clip.name);
					num = motionLoader.Motions.Length;
					num2++;
					num3++;
				}
			}
			if (motionLoader.Facials != null)
			{
				int num4 = motionLoader.Facials.Length;
				int num5 = 0;
				long num6 = 0L;
				while (num5 < num4)
				{
					RegisterMotion(modelLoader, motionLoader, MotionLayer.Face, motionLoader.Facials[(nint)num6].Clip.name);
					num4 = motionLoader.Facials.Length;
					num5++;
					num6++;
				}
			}
			playableAnimator.FinalizeSetup(animator);
			playableAnimator.RegisterAnimationFinishCallBack(0, OnFinishMotion);
		}

		public void RegisterMotion(Live2DModelLoader modelLoader, Live2DMotionLoader motionLoader, MotionLayer layer, string motionName)
		{
			if (playableAnimator.ExistsAnimation(motionName))
			{
				return;
			}
			string text = motionName + ".anim";
			string text2 = motionName + ".asset";
			global::UnityEngine.AnimationClip animationClip;
			Live2DBuildMotionMetaData value;
			if (modelLoader.Loader.ExistsAsset(text))
			{
				animationClip = modelLoader.Loader.LoadResource<global::UnityEngine.AnimationClip>(text);
				value = modelLoader.Loader.LoadResource<Live2DBuildMotionMetaData>(text2);
			}
			else
			{
				animationClip = null;
				value = null;
			}
			if (animationClip == null)
			{
				animationClip = motionLoader.Loader.LoadResource<global::UnityEngine.AnimationClip>(text);
				if (animationClip == null)
				{
					global::CP.LogUtility.LogError("motionがみつかりません。" + text);
					return;
				}
				value = motionLoader.Loader.LoadResource<Live2DBuildMotionMetaData>(text2);
			}
			playableAnimator.RegisterAnimationClip((int)layer, animationClip);
			if (!motionMetaMap.ContainsKey(animationClip.name))
			{
				motionMetaMap.Add(animationClip.name, value);
			}
		}

		public virtual void SetupMotionSimple(Live2DMotionLoader motionLoader)
		{
			playableAnimator.Initialize(gameObject.name + "Graph", 3, global::CP.PlayableAnimator.InputPlayableUseType.Recycle, 8);
			playableAnimator.SetTimeUpdateMode(global::UnityEngine.Playables.DirectorUpdateMode.GameTime);
			playableAnimator.FinalizeSetup(animator);
			playableAnimator.RegisterAnimationFinishCallBack(0, OnFinishMotion);
		}

		protected virtual void OnFinishMotion(string motionName, int loopCount)
		{
			if (!playableAnimator.GetCurrentAnimationClip(0).isLooping)
			{
				Live2DEyeBlinkController live2DEyeBlinkController = eyeBlinkController;
				Live2DEyeBlinkController.Status currentStatus = live2DEyeBlinkController.CurrentStatus;
				live2DEyeBlinkController.WakeUp();
			}
		}

		public virtual void SetupAdditionalMotion(Live2DMotionLoader motionLoader)
		{
			int num = motionLoader.Motions.Length;
			int num2 = -1;
			while (num2 + 1 < num)
			{
				this.playableAnimator.RegisterAnimationClip(0, motionLoader.Motions[num2 + 1].Clip);
				bool flag = motionMetaMap.ContainsKey(motionLoader.Motions[num2 + 1].Clip.name);
				global::System.Collections.Generic.Dictionary<string, global::Sekai.Live2D.Live2DBuildMotionMetaData> dictionary = motionMetaMap;
				string key = motionLoader.Motions[num2 + 1].Clip.name;
				Live2DBuildMotionMetaData meta = motionLoader.Motions[num2 + 1].Meta;
				if (flag)
				{
					dictionary[key] = meta;
				}
				else
				{
					dictionary.Add(key, meta);
				}
				num = motionLoader.Motions.Length;
				num2++;
			}
			int num3 = motionLoader.Facials.Length;
			int num4 = 4;
			long num5 = 4L;
			while (true)
			{
				if (num4 + -4 >= num3)
				{
					return;
				}
				global::CP.PlayableAnimator playableAnimator = this.playableAnimator;
				Live2DBuildMotion[] facials = motionLoader.Facials;
				if ((uint)(num4 + -4) >= (uint)facials.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				playableAnimator.RegisterAnimationClip(1, facials[(nint)(num5 + -4L)].Clip);
				global::System.Collections.Generic.Dictionary<string, global::Sekai.Live2D.Live2DBuildMotionMetaData> dictionary2 = motionMetaMap;
				Live2DBuildMotion[] facials2 = motionLoader.Facials;
				if ((uint)(num4 + -4) >= (uint)facials2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (!dictionary2.ContainsKey(facials2[(nint)(num5 + -4L)].Clip.name))
				{
					global::System.Collections.Generic.Dictionary<string, global::Sekai.Live2D.Live2DBuildMotionMetaData> dictionary3 = motionMetaMap;
					Live2DBuildMotion[] facials3 = motionLoader.Facials;
					if ((uint)(num4 + -4) >= (uint)facials3.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					string key2 = facials3[(nint)(num5 + -4L)].Clip.name;
					Live2DBuildMotion[] facials4 = motionLoader.Facials;
					if ((uint)(num4 + -4) >= (uint)facials4.Length)
					{
						break;
					}
					dictionary3.Add(key2, facials4[(nint)(num5 + -4L)].Meta);
				}
				num3 = motionLoader.Facials.Length;
				num4++;
				num5++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		protected float GetBlendInTime(string motionName, float baseTime)
		{
			if (!motionMetaMap.ContainsKey(motionName))
			{
				return baseTime;
			}
			return motionMetaMap[motionName].FadeInTime;
		}

		protected float GetBlendOutTime(string motionName, float baseTime)
		{
			if (!motionMetaMap.ContainsKey(motionName))
			{
				return baseTime;
			}
			return motionMetaMap[motionName].FadeOutTime;
		}

		public virtual void ChangeMotion(string motionName, float blendTime, global::CP.PlayableAnimatorLoopType loopType)
		{
			global::CP.PlayableAnimator.PlayableBlender playableBlender = playableAnimator.ChangeAnimation(0, motionName, blendTime, loopType);
			Live2DEyeBlinkController live2DEyeBlinkController = eyeBlinkController;
			Live2DEyeBlinkController.Status currentStatus = live2DEyeBlinkController.CurrentStatus;
			live2DEyeBlinkController.Sleep();
		}

		public virtual void ChangeMotion(string motionName, global::CP.PlayableAnimatorLoopType loopType)
		{
			global::CP.PlayableAnimator.PlayableBlender playableBlender = playableAnimator.ChangeAnimation(0, motionName, GetBlendInTime(motionName, 1f), loopType);
			Live2DEyeBlinkController live2DEyeBlinkController = eyeBlinkController;
			Live2DEyeBlinkController.Status currentStatus = live2DEyeBlinkController.CurrentStatus;
			live2DEyeBlinkController.Sleep();
		}

		public virtual void ChangeMotion(string motionName, float blendTime)
		{
			global::CP.PlayableAnimator.PlayableBlender playableBlender = playableAnimator.ChangeAnimation(0, motionName, blendTime, global::CP.PlayableAnimatorLoopType.FollowAnimationClip, 0f, isSameAnimationRewind: false);
			Live2DEyeBlinkController live2DEyeBlinkController = eyeBlinkController;
			Live2DEyeBlinkController.Status currentStatus = live2DEyeBlinkController.CurrentStatus;
			live2DEyeBlinkController.Sleep();
		}

		public virtual void ChangeMotion(string motionName)
		{
			string currentAnimationName = playableAnimator.GetCurrentAnimationName(0);
			global::CP.PlayableAnimator.PlayableBlender playableBlender = playableAnimator.ChangeAnimation(0, motionName, GetBlendInTime(motionName, 0.5f), GetBlendOutTime(currentAnimationName, 0.5f));
			Live2DEyeBlinkController live2DEyeBlinkController = eyeBlinkController;
			Live2DEyeBlinkController.Status currentStatus = live2DEyeBlinkController.CurrentStatus;
			live2DEyeBlinkController.Sleep();
		}

		public virtual void ChangeFacial(string motionName, float blendTime, global::CP.PlayableAnimatorLoopType loopType)
		{
			playableAnimator.ChangeAnimation(1, motionName, blendTime, loopType);
		}

		public virtual void ChangeFacial(string motionName, global::CP.PlayableAnimatorLoopType loopType)
		{
			playableAnimator.ChangeAnimation(1, motionName, GetBlendInTime(motionName, 0.25f), loopType);
		}

		public virtual void ChangeFacial(string motionName, float blendTime)
		{
			playableAnimator.ChangeAnimation(1, motionName, blendTime, global::CP.PlayableAnimatorLoopType.FollowAnimationClip, 0f, isSameAnimationRewind: false);
		}

		public virtual void ChangeFacial(string motionName)
		{
			playableAnimator.ChangeAnimation(1, motionName, GetBlendInTime(motionName, 0.25f));
		}

		public virtual void ChangeFacialForce(string motionName)
		{
			playableAnimator.ChangeAnimation(1, motionName, 0f);
		}

		public virtual void ChangeArm(string motionName, float blendTime, global::CP.PlayableAnimatorLoopType loopType)
		{
			playableAnimator.ChangeAnimation(2, motionName, blendTime, loopType);
		}

		public virtual void ChangeArm(string motionName, global::CP.PlayableAnimatorLoopType loopType)
		{
			playableAnimator.ChangeAnimation(2, motionName, GetBlendInTime(motionName, 0.25f), loopType);
		}

		public virtual void ChangeArm(string motionName, float blendTime)
		{
			playableAnimator.ChangeAnimation(2, motionName, blendTime);
		}

		public virtual void RemoveArm(float blendTime)
		{
			playableAnimator.ChangeAnimationOff(2, blendTime);
		}

		public virtual void ChangeArm(string motionName)
		{
			playableAnimator.ChangeAnimation(2, motionName, GetBlendInTime(motionName, 0.25f));
		}

		public virtual void RemoveFacial(float blendTime)
		{
			playableAnimator.ChangeAnimationOff(1, blendTime);
		}

		public virtual bool ExistsMotion(string motionName)
		{
			return playableAnimator.ExistsAnimation(motionName);
		}

		public virtual void SetRenderStudioReference(Live2DRenderStudio renderStudio)
		{
			this.renderStudio = renderStudio;
			if (this.renderStudio != null)
			{
				renderTexture = renderStudio.Texture;
			}
		}

		public void SetBreathCycle(float second)
		{
			breathVector = 360f / (second * 60f);
		}

		public void SetBreathInfluence(float k)
		{
			breathInfluence = k;
		}

		protected virtual void LateUpdate()
		{
			voice.UpdateParam();
			if (breathParam != null)
			{
				float num = breathDegree;
				float num2 = breathVector;
				global::Live2D.Cubism.Core.CubismParameter cubismParameter = breathParam;
				float deltaTimeK = global::Sekai.SekaiSingletonManager.DeltaTimeK;
				breathDegree = ((num + num2 * deltaTimeK >= 360f) ? (num + num2 * deltaTimeK + -360f) : (num + num2 * deltaTimeK));
				if (cubismParameter is null)
				{
					throw new global::System.NullReferenceException();
				}
				cubismParameter.Value = (global::ReSekai.Decompiler.NativeImports.sinf(((num + num2 * deltaTimeK >= 360f) ? (num + num2 * deltaTimeK + -360f) : (num + num2 * deltaTimeK)) * ((float)3.141592653589793 / 180f)) * 0.5f + 0.5f) * breathInfluence;
			}
		}

		public void Destroy(bool immediate = false)
		{
			if (renderStudio != null)
			{
				renderStudio.CurrentStatus = Live2DRenderStudio.Status.Ready;
			}
			if (playableAnimator != null)
			{
				playableAnimator.Destroy();
			}
			global::UnityEngine.GameObject obj = gameObject;
			if (immediate)
			{
				UnityEngine.Object.DestroyImmediate(obj);
			}
			else
			{
				UnityEngine.Object.Destroy(obj);
			}
		}

		protected void OnDestroy()
		{
			global::CP.SystemUtility.SafeCallback(this.OnDestroyModel, this);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		protected virtual void OnLive2DInvokeUserData(string parameter)
		{
			try
			{
				string[] array = parameter.Split(eventArgsSplitParam);
				if (array != null)
				{
					if (array.Length == 0)
					{
						global::UnityEngine.Debug.LogError("イベントパラメータがありません");
					}
					else if (global::CP.TextUtility.StringToEnum(array[0], MotionEventType.eyeblink) == MotionEventType.eyeblink)
					{
						if (array.Length < 4)
						{
							global::UnityEngine.Debug.LogError("イベントパラメータが不足しています。");
						}
						bool flag = float.TryParse(array[1], out var result);
						bool flag2 = float.TryParse(array[2], out var result2);
						bool flag3 = float.TryParse(array[3], out var result3);
						eyeBlinkController.PlayCommand(result, result2, result3);
					}
				}
				else
				{
					global::UnityEngine.Debug.LogError("イベントパラメータがありません");
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}
	}
}
