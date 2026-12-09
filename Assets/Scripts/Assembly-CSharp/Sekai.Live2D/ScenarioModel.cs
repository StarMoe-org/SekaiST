using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Beebyte.Obfuscator;
using CP;
using Live2D.Cubism.Core;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.Live2D
{
	public class ScenarioModel : Live2DModel
	{
		public enum MotionTransitionType
		{
			Normal,
			Category
		}

		public enum MotionRegisterType
		{
			All,
			OnDemand
		}

		public const float FACIAL_MOTION_BLEND_TIME = 0.25f;

		private const string CATEGORY_NAME_RULE = "[a-z]{1}[-]{1}[a-zA-Z0-9]+[-]{1}[a-zA-Z0-9]+";

		private const float DefaultLipSyncPowKScale = 1f;

		private global::System.Collections.Generic.List<string> nextMotionQueue;

		private int character2dId;

		private MotionRegisterType motionRegisterType;

		private global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, global::Sekai.Live2D.Live2DCategoryBlendExtentionRule>> categoryBlendRules;

		private Live2DMotionLoader motionLoader;

		private Live2DModelLoader modelLoader;

		public string NextMotion
		{
			get
			{
				if (nextMotionQueue.IsNullOrEmpty())
				{
					return "";
				}
				return nextMotionQueue.FirstOrDefault();
			}
		}

		public MotionTransitionType BodyMotionTransitionType { get; set; }

		public bool IsMotionFinished
		{
			get
			{
				if (playableAnimator == null)
				{
					return true;
				}
				return playableAnimator.IsFinishedAnimation(0);
			}
		}

		public global::CP.PlayableAnimatorLoopType IsMotionLoop
		{
			get
			{
				if (playableAnimator == null)
				{
					return global::CP.PlayableAnimatorLoopType.Clamp;
				}
				return playableAnimator.GetLoopType(0);
			}
		}

		public static string GetMotionSyncFacialMotion(string motionName)
		{
			return motionName + "_f";
		}

		public static bool IsLinkMotion(string motionName)
		{
			return global::System.Text.RegularExpressions.Regex.IsMatch(motionName, string.Format("^{0}_to_{1}$", "[a-z]{1}[-]{1}[a-zA-Z0-9]+[-]{1}[a-zA-Z0-9]+", "[a-z]{1}[-]{1}[a-zA-Z0-9]+[-]{1}[a-zA-Z0-9]+"));
		}

		public override void Initialize(global::Live2D.Cubism.Core.CubismModel model)
		{
			motionRegisterType = MotionRegisterType.All;
			nextMotionQueue = new global::System.Collections.Generic.List<string>();
			categoryBlendRules = new global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, global::Sekai.Live2D.Live2DCategoryBlendExtentionRule>>();
			BodyMotionTransitionType = MotionTransitionType.Category;
			base.Initialize(model);
		}

		public void SetCharacterId(int character2dId)
		{
			this.character2dId = character2dId;
			SetLipSyncPowKValue(new global::Sekai.Character2DModel(character2dId));
		}

		private void SetLipSyncPowKValue(global::Sekai.Character2DModel character2D)
		{
			switch (character2D.CharacterType)
			{
			case global::Sekai.Character2DModel.Character2DType.game_character:
				SetGameCharacterLipSyncPowKValue(character2D.CharacterId);
				break;
			case global::Sekai.Character2DModel.Character2DType.sub_game_character:
				voice.SetLipSyncK(1f, Live2DVoice.DefaultPowKValue);
				break;
			}
		}

		private void SetGameCharacterLipSyncPowKValue(int gameCharacterId)
		{
			int id = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(gameCharacterId).id;
			Live2DVoice live2DVoice;
			float targetValueScale;
			if (id > 4)
			{
				if ((id | 4) == 12 || (uint)(id + -17) <= 1u)
				{
					goto IL_0108;
				}
				live2DVoice = voice;
				targetValueScale = 1f;
			}
			else
			{
				if (id == 1 || id == 4)
				{
					goto IL_0108;
				}
				live2DVoice = voice;
				targetValueScale = 1f;
			}
			IL_0121:
			live2DVoice.SetLipSyncK(targetValueScale, Live2DVoice.DefaultPowKValue);
			return;
			IL_0108:
			live2DVoice = voice;
			targetValueScale = 1.25f;
			goto IL_0121;
		}

		public new void SetupMotion(Live2DModelLoader modelLoader, Live2DMotionLoader motionLoader)
		{
			motionRegisterType = MotionRegisterType.All;
			this.motionLoader = motionLoader;
			this.modelLoader = modelLoader;
			base.SetupMotion(modelLoader, motionLoader);
			SetupBlendCategoryRule(modelLoader, motionLoader);
		}

		public void SetupMotionOnDemand(Live2DModelLoader modelLoader, Live2DMotionLoader motionLoader)
		{
			motionRegisterType = MotionRegisterType.OnDemand;
			this.motionLoader = motionLoader;
			this.modelLoader = modelLoader;
			base.SetupMotionSimple(null);
			SetupBlendCategoryRule(modelLoader, motionLoader);
		}

		private void SetupBlendCategoryRule(Live2DModelLoader modelLoader, Live2DMotionLoader motionLoader)
		{
			global::System.Collections.Generic.List<global::Sekai.Live2D.Live2DCategoryBlendExtentionRule> categoryRules = modelLoader.BuildData.CategoryRules;
			if (categoryRules == null || categoryRules.Count < 1)
			{
				return;
			}
			categoryBlendRules = new global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, global::Sekai.Live2D.Live2DCategoryBlendExtentionRule>>();
			foreach (Live2DCategoryBlendExtentionRule categoryRule in modelLoader.BuildData.CategoryRules)
			{
				global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, global::Sekai.Live2D.Live2DCategoryBlendExtentionRule>> dictionary = categoryBlendRules;
				string cagegoryFrom = categoryRule.CagegoryFrom;
				string cagegoryTo = categoryRule.CagegoryTo;
				if (dictionary.ContainsKey(cagegoryFrom))
				{
					bool flag = categoryBlendRules[cagegoryFrom].ContainsKey(cagegoryTo);
					global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, global::Sekai.Live2D.Live2DCategoryBlendExtentionRule>> dictionary2 = categoryBlendRules;
					if (flag)
					{
						dictionary2[cagegoryFrom][cagegoryTo] = categoryRule;
					}
					else
					{
						dictionary2[cagegoryFrom].Add(cagegoryTo, categoryRule);
					}
				}
				else
				{
					global::System.Collections.Generic.Dictionary<string, global::Sekai.Live2D.Live2DCategoryBlendExtentionRule> dictionary3 = new global::System.Collections.Generic.Dictionary<string, global::Sekai.Live2D.Live2DCategoryBlendExtentionRule>();
					dictionary3.Add(cagegoryTo, categoryRule);
					categoryBlendRules.Add(cagegoryFrom, dictionary3);
				}
			}
		}

		public void ChangeMotionForce(string motionName, float blendTime = -1f)
		{
			ChangeMotionCore(motionName, blendTime);
		}

		public void ChangeMotionForce(string motionName, float startTime, float blendTime = -1f)
		{
			ChangeMotionCore(motionName, blendTime, startTime);
			playableAnimator.ForceUpdate();
		}

		public override void ChangeMotion(string motionName)
		{
			if (BodyMotionTransitionType != MotionTransitionType.Category)
			{
				ChangeMotionCore(motionName);
				return;
			}
			string currentAnimationName = playableAnimator.GetCurrentAnimationName(0);
			string text = GetCategoryName(currentAnimationName);
			string categoryName = GetCategoryName(motionName);
			bool flag = IsLinkMotion(currentAnimationName);
			bool flag2 = playableAnimator.IsFinishedAnimation(0);
			bool flag3;
			if (flag)
			{
				text = GetLastCategoryName(currentAnimationName);
				global::System.Collections.Generic.List<string> list = nextMotionQueue;
				int count = list.Count;
				list.Clear();
				flag3 = !flag2;
			}
			else
			{
				flag3 = false;
			}
			if (!(text == categoryName) && !(text == string.Empty))
			{
				global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
				global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append(text);
				global::System.Text.StringBuilder stringBuilder3 = stringBuilder.Append("_to_");
				global::System.Text.StringBuilder stringBuilder4 = stringBuilder.Append(categoryName);
				string text2 = stringBuilder.ToString();
				if (playableAnimator.ExistsAnimation(text2))
				{
					if (flag3)
					{
						nextMotionQueue.Add(text2);
					}
					nextMotionQueue.Add(motionName);
					if (!flag3)
					{
						ChangeMotionCore(text2);
					}
				}
				else if (!flag3)
				{
					ChangeMotionCore(motionName);
				}
				else
				{
					nextMotionQueue.Add(motionName);
				}
			}
			else
			{
				global::System.Collections.Generic.List<string> list2 = nextMotionQueue;
				int count2 = list2.Count;
				list2.Clear();
				if (!flag3)
				{
					ChangeMotionCore(motionName);
				}
			}
		}

		private string GetCategoryName(string motionName)
		{
			if (string.IsNullOrEmpty(motionName))
			{
				return string.Empty;
			}
			return global::System.Text.RegularExpressions.Regex.Match(motionName, string.Format("^{0}", "[a-z]{1}[-]{1}[a-zA-Z0-9]+[-]{1}[a-zA-Z0-9]+")).Value;
		}

		private string GetLastCategoryName(string motionName)
		{
			if (string.IsNullOrEmpty(motionName))
			{
				return string.Empty;
			}
			return global::System.Text.RegularExpressions.Regex.Match(motionName, string.Format("{0}$", "[a-z]{1}[-]{1}[a-zA-Z0-9]+[-]{1}[a-zA-Z0-9]+")).Value;
		}

		private Live2DCategoryBlendExtentionRule GetCategoryBlendRule(string categoryFrom, string categoryTo)
		{
			if (categoryBlendRules.ContainsKey(categoryFrom))
			{
				if (!categoryBlendRules[categoryFrom].ContainsKey(categoryTo))
				{
					return null;
				}
				return categoryBlendRules[categoryFrom][categoryTo];
			}
			return null;
		}

		private void ChangeMotionCore(string motionName, float blendTime = -1f, float startTime = 0f)
		{
			if (motionRegisterType == MotionRegisterType.OnDemand)
			{
				RegisterMotion(modelLoader, motionLoader, MotionLayer.Body, motionName);
			}
			string currentAnimationName = base.playableAnimator.GetCurrentAnimationName(0);
			if (base.playableAnimator.ExistsAnimation(motionName))
			{
				string currentAnimationName2 = base.playableAnimator.GetCurrentAnimationName(0);
				bool flag = IsLinkMotion(motionName);
				bool flag2 = IsLinkMotion(currentAnimationName2);
				global::CP.PlayableAnimator playableAnimator;
				float blendTime2;
				if (!flag)
				{
					if (flag2)
					{
						playableAnimator = base.playableAnimator;
						blendTime2 = 0.125f;
					}
					else if (GetCategoryName(motionName) == GetCategoryName(currentAnimationName2))
					{
						playableAnimator = base.playableAnimator;
						blendTime2 = 0.125f;
					}
					else
					{
						playableAnimator = base.playableAnimator;
						blendTime2 = ((blendTime < 0f) ? GetBlendInTime(motionName, 0.5f) : blendTime);
					}
				}
				else
				{
					playableAnimator = base.playableAnimator;
					blendTime2 = 0.125f;
				}
				global::CP.PlayableAnimator.PlayableBlender playableBlender = playableAnimator.ChangeAnimation(0, motionName, blendTime2, global::CP.PlayableAnimatorLoopType.FollowAnimationClip, startTime);
			}
			else
			{
				OnFinishMotion(motionName, 0);
			}
			Live2DEyeBlinkController live2DEyeBlinkController = eyeBlinkController;
			Live2DEyeBlinkController.Status currentStatus = live2DEyeBlinkController.CurrentStatus;
			live2DEyeBlinkController.Sleep();
		}

		public override void ChangeFacial(string motionName, float blendTime, global::CP.PlayableAnimatorLoopType loopType)
		{
			if (motionRegisterType == MotionRegisterType.OnDemand)
			{
				RegisterMotion(modelLoader, motionLoader, MotionLayer.Face, motionName);
			}
			base.ChangeFacial(motionName, blendTime, loopType);
		}

		public override void ChangeFacial(string motionName, global::CP.PlayableAnimatorLoopType loopType)
		{
			if (motionRegisterType == MotionRegisterType.OnDemand)
			{
				RegisterMotion(modelLoader, motionLoader, MotionLayer.Face, motionName);
			}
			base.ChangeFacial(motionName, loopType);
		}

		public override void ChangeFacial(string motionName, float blendTime)
		{
			if (motionRegisterType == MotionRegisterType.OnDemand)
			{
				RegisterMotion(modelLoader, motionLoader, MotionLayer.Face, motionName);
			}
			base.ChangeFacial(motionName, blendTime);
		}

		public override void ChangeFacial(string motionName)
		{
			if (motionRegisterType == MotionRegisterType.OnDemand)
			{
				RegisterMotion(modelLoader, motionLoader, MotionLayer.Face, motionName);
			}
			base.ChangeFacial(motionName);
		}

		public override void ChangeFacialForce(string motionName)
		{
			if (motionRegisterType == MotionRegisterType.OnDemand)
			{
				RegisterMotion(modelLoader, motionLoader, MotionLayer.Face, motionName);
			}
			base.ChangeFacialForce(motionName);
		}

		protected override void OnFinishMotion(string motionName, int loopCount)
		{
			global::System.Collections.Generic.List<string> list = nextMotionQueue;
			if (list.Count >= 1)
			{
				string motionName2 = list[0];
				nextMotionQueue.RemoveAt(0);
				ChangeMotionCore(motionName2);
			}
			else if (playableAnimator != null)
			{
				global::UnityEngine.AnimationClip currentAnimationClip = playableAnimator.GetCurrentAnimationClip(0);
				if (currentAnimationClip != null && !currentAnimationClip.isLooping)
				{
					Live2DEyeBlinkController live2DEyeBlinkController = eyeBlinkController;
					Live2DEyeBlinkController.Status currentStatus = live2DEyeBlinkController.CurrentStatus;
					live2DEyeBlinkController.WakeUp();
				}
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		protected override void OnLive2DInvokeUserData(string parameter)
		{
			base.OnLive2DInvokeUserData(parameter);
		}

		public void SetAnimationNormalizeTime(int layerIndex, float time)
		{
			playableAnimator.SetAnimationNormalizeTime(layerIndex, time);
		}
	}
}
