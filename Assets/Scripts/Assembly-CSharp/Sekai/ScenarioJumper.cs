using System;
using System.Collections.Generic;
using System.Linq;
using Sekai.Live2D;
using UnityEngine;

namespace Sekai
{
	public class ScenarioJumper
	{
		private delegate void SnippetActionHandler(ScenarioSnippet snippet, int sequenceId);

		private global::System.Collections.Generic.Dictionary<global::Sekai.ScenarioSnippet.ActionType, global::Sekai.ScenarioJumper.SnippetActionHandler> actionMethods;

		private ScenarioSceneData scenarioData;

		private ScenarioCueData cueData;

		public ScenarioJumper()
		{
			actionMethods = new global::System.Collections.Generic.Dictionary<global::Sekai.ScenarioSnippet.ActionType, global::Sekai.ScenarioJumper.SnippetActionHandler>();
			actionMethods.Add(ScenarioSnippet.ActionType.None, SnippetActionNone);
			actionMethods.Add(ScenarioSnippet.ActionType.Talk, SnippetActionTalk);
			actionMethods.Add(ScenarioSnippet.ActionType.CharacerLayout, SnippetActionCharacterLayout);
			actionMethods.Add(ScenarioSnippet.ActionType.InputName, SnippetActionInputName);
			actionMethods.Add(ScenarioSnippet.ActionType.CharacterMotion, SnippetActionChangeMotion);
			actionMethods.Add(ScenarioSnippet.ActionType.SpecialEffect, SnippetActionSpecialEffect);
			actionMethods.Add(ScenarioSnippet.ActionType.Sound, SnippetActionSound);
			actionMethods.Add(ScenarioSnippet.ActionType.CharacterLayoutMode, SnippetActionCharacterLayoutMode);
		}

		public void Initialize(ScenarioSceneData scenarioData)
		{
			this.scenarioData = scenarioData;
		}

		public ScenarioCueData Jump(int sequenceId)
		{
			if (scenarioData == null)
			{
				return null;
			}
			cueData = new ScenarioCueData();
			SetupFirstLayout();
			if (sequenceId >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					ScenarioSnippet scenarioSnippet = scenarioData.Snippets[(nint)num];
					actionMethods[scenarioSnippet.Action](scenarioSnippet, num2);
					if (sequenceId == num2 + 1)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return cueData;
			}
			return cueData;
		}

		private void SetupFirstLayout()
		{
			if (!string.IsNullOrEmpty(scenarioData.FirstBackground))
			{
				ScenarioSceneData scenarioSceneData = scenarioData;
				cueData.Background = scenarioSceneData.FirstBackground;
			}
			if (!string.IsNullOrEmpty(scenarioData.FirstBgm))
			{
				ScenarioCueData scenarioCueData = cueData;
				ScenarioCueElementSound scenarioCueElementSound = new ScenarioCueElementSound();
				scenarioCueElementSound.Name = scenarioData.FirstBgm;
				scenarioCueElementSound.Duration = 0f;
				scenarioCueElementSound.Volume = 1f;
				scenarioCueData.Bgm = scenarioCueElementSound;
				if (!string.IsNullOrEmpty(scenarioData.FirstAisacValue))
				{
					ScenarioCueData scenarioCueData2 = cueData;
					string firstAisacValue = scenarioData.FirstAisacValue;
					scenarioCueData2.Bgm.AisacVolume = float.Parse(firstAisacValue);
				}
			}
			ScenarioSceneData scenarioSceneData2 = scenarioData;
			cueData.LayoutMode = scenarioSceneData2.FirstCharacterLayoutMode;
			ScenarioCharacterLayout[] firstLayout = scenarioSceneData2.FirstLayout;
			if (firstLayout.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				LayoutCharacter(firstLayout[(nint)num], 0);
				if (num + 1L >= firstLayout.Length)
				{
					break;
				}
				num++;
			}
		}

		private void LayoutCharacter(ScenarioCharacterLayout layout, int sequenceId)
		{
			ScenarioSnippetCharacterLayout scenarioSnippetCharacterLayout = new ScenarioSnippetCharacterLayout();
			int character2dId = layout.Character2dId;
			scenarioSnippetCharacterLayout.Type = ScenarioSnippetCharacterLayout.ActionType.Apper;
			scenarioSnippetCharacterLayout.Character2dId = character2dId;
			scenarioSnippetCharacterLayout.MotionName = layout.MotionName;
			scenarioSnippetCharacterLayout.FacialName = layout.FacialName;
			scenarioSnippetCharacterLayout.CostumeType = layout.CostumeType;
			scenarioSnippetCharacterLayout.SideTo = (scenarioSnippetCharacterLayout.SideFrom = layout.PositionSide);
			float offsetX = layout.OffsetX;
			scenarioSnippetCharacterLayout.DepthType = ScenarioSnippetCharacterLayout.LayoutDepthType.None;
			scenarioSnippetCharacterLayout.MoveSpeedType = ScenarioSnippetCharacterLayout.LayoutMoveSpeedType.Normal;
			scenarioSnippetCharacterLayout.SideFromOffsetX = offsetX;
			scenarioSnippetCharacterLayout.SideToOffsetX = offsetX;
			LayoutCharacter(scenarioSnippetCharacterLayout, sequenceId);
		}

		private void LayoutCharacter(ScenarioSnippetCharacterLayout layout, int sequenceId)
		{
			ScenarioSnippetCharacterLayout.ActionType type = layout.Type;
			if ((uint)type <= 6u)
			{
				switch (type)
				{
				default:
					return;
				case ScenarioSnippetCharacterLayout.ActionType.None:
					return;
				case ScenarioSnippetCharacterLayout.ActionType.Layer:
					cueData.Characters[layout.Character2dId].DepthType = layout.DepthType;
					break;
				case ScenarioSnippetCharacterLayout.ActionType.Hide:
					if (!cueData.Characters.ContainsKey(layout.Character2dId))
					{
						cueData.Characters.Add(layout.Character2dId, new ScenarioCueElementCharacter());
					}
					cueData.Characters[layout.Character2dId].DisplayStatus = global::Sekai.Live2D.ScenarioModelView.DisplayStatus.Hide;
					break;
				case ScenarioSnippetCharacterLayout.ActionType.Apper:
					if (!cueData.Characters.ContainsKey(layout.Character2dId))
					{
						cueData.Characters.Add(layout.Character2dId, new ScenarioCueElementCharacter());
					}
					cueData.Characters[layout.Character2dId].DepthType = layout.DepthType;
					cueData.Characters[layout.Character2dId].DisplayStatus = global::Sekai.Live2D.ScenarioModelView.DisplayStatus.Appear;
					break;
				case ScenarioSnippetCharacterLayout.ActionType.Move:
				case ScenarioSnippetCharacterLayout.ActionType.ShakeX:
				case ScenarioSnippetCharacterLayout.ActionType.ShakeY:
					if (!cueData.Characters.ContainsKey(layout.Character2dId))
					{
						cueData.Characters.Add(layout.Character2dId, new ScenarioCueElementCharacter());
					}
					break;
				}
			}
			ScenarioCueElementCharacter scenarioCueElementCharacter = cueData.Characters[layout.Character2dId];
			scenarioCueElementCharacter.Layout = layout;
			scenarioCueElementCharacter.LastSeaquenceId = sequenceId;
			bool flag = string.IsNullOrEmpty(layout.CostumeType);
			global::System.Collections.Generic.Dictionary<string, global::Sekai.ScenarioCueElementCharacterModel> models = scenarioCueElementCharacter.models;
			ScenarioCueElementCharacterModel scenarioCueElementCharacterModel2;
			if (flag)
			{
				ScenarioCueElementCharacterModel scenarioCueElementCharacterModel = models.Values.OrderByDescending((ScenarioCueElementCharacterModel x) => x.LastSeaquenceId).FirstOrDefault();
				if (scenarioCueElementCharacterModel == null)
				{
					return;
				}
				scenarioCueElementCharacterModel2 = scenarioCueElementCharacter.models[scenarioCueElementCharacterModel.CostumeType];
			}
			else if (!models.ContainsKey(layout.CostumeType))
			{
				scenarioCueElementCharacter.models.Add(layout.CostumeType, new ScenarioCueElementCharacterModel());
				scenarioCueElementCharacterModel2 = scenarioCueElementCharacter.models[layout.CostumeType];
			}
			else
			{
				scenarioCueElementCharacterModel2 = scenarioCueElementCharacter.models[layout.CostumeType];
			}
			scenarioCueElementCharacterModel2.LastSeaquenceId = sequenceId;
			if (!string.IsNullOrEmpty(layout.FacialName))
			{
				scenarioCueElementCharacterModel2.Facial = layout.FacialName;
			}
			if (!string.IsNullOrEmpty(layout.MotionName))
			{
				scenarioCueElementCharacterModel2.Motion = layout.MotionName;
			}
			if (!string.IsNullOrEmpty(layout.CostumeType))
			{
				scenarioCueElementCharacterModel2.CostumeType = layout.CostumeType;
			}
		}

		private void AddScenarioEffect(ScenarioSnippetSpecialEffect sEff, int sequenceId)
		{
			ScenarioSceneData scenarioSceneData = scenarioData;
			string stringVal = sEff.StringVal;
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				ScenarioSnippet[] snippets = scenarioSceneData.Snippets;
				int num3 = snippets.Length;
				if (sequenceId + num >= num3)
				{
					return;
				}
				if ((uint)(sequenceId + num) >= (uint)num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				ScenarioSnippet scenarioSnippet = snippets[(nint)((sequenceId & 0x1FFFFFFFFFFFFFFFL) + (num2 & 0x1FFFFFFFFFFFFFFFL))];
				if (scenarioSnippet.Action == ScenarioSnippet.ActionType.SpecialEffect)
				{
					ScenarioSnippetSpecialEffect scenarioSnippetSpecialEffect = scenarioSceneData.SpecialEffectData[scenarioSnippet.ReferenceIndex];
					if (scenarioSnippetSpecialEffect.StringVal == stringVal && scenarioSnippetSpecialEffect.EffectType == ScenarioSnippetSpecialEffect.SpecialEffectType.StopScenarioEffect)
					{
						break;
					}
				}
				scenarioSceneData = scenarioData;
				num++;
				num2++;
			}
			global::System.Collections.Generic.List<global::Sekai.ScenarioCueElementScenarioEffect> scenarioEffects = cueData.Effect.ScenarioEffects;
			ScenarioCueElementScenarioEffect scenarioCueElementScenarioEffect = new ScenarioCueElementScenarioEffect();
			scenarioCueElementScenarioEffect.SpecialEffect = sEff;
			scenarioCueElementScenarioEffect.SeaquenceId = sequenceId;
			scenarioEffects.Add(scenarioCueElementScenarioEffect);
		}

		private void RemoveScenarioEffect(ScenarioSnippetSpecialEffect sEff)
		{
			ScenarioCueData scenarioCueData = cueData;
			int num = 0;
			while (true)
			{
				global::System.Collections.Generic.List<global::Sekai.ScenarioCueElementScenarioEffect> scenarioEffects = scenarioCueData.Effect.ScenarioEffects;
				if (num >= scenarioEffects.Count)
				{
					return;
				}
				if (!(scenarioEffects[num].SpecialEffect.StringVal != sEff.StringVal))
				{
					break;
				}
				scenarioCueData = cueData;
				num++;
			}
			cueData.Effect.ScenarioEffects.RemoveAt(num);
		}

		private ScenarioCueElementCharacterModel GetCurrentCharacterLayoutModel(int character2dId)
		{
			if (cueData.Characters.ContainsKey(character2dId))
			{
				if (cueData.Characters[character2dId].models.Count < 1)
				{
					return null;
				}
				return cueData.Characters[character2dId].models.Values.OrderByDescending((ScenarioCueElementCharacterModel x) => x.LastSeaquenceId).First();
			}
			return null;
		}

		private void SnippetActionNone(ScenarioSnippet snippet, int sequenceId)
		{
		}

		private void SnippetActionTalk(ScenarioSnippet snippet, int sequenceId)
		{
			ScenarioSnippetTalk[] talkData = scenarioData.TalkData;
			int referenceIndex = snippet.ReferenceIndex;
			if ((uint)referenceIndex >= (uint)talkData.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::System.Collections.Generic.List<global::Sekai.ScenarioCueElementTalk> talkLogs = cueData.talkLogs;
			ScenarioSnippetTalk scenarioSnippetTalk = talkData[referenceIndex];
			ScenarioCueElementTalk scenarioCueElementTalk = new ScenarioCueElementTalk();
			scenarioCueElementTalk.Snippet = scenarioSnippetTalk;
			scenarioCueElementTalk.SeaquenceId = sequenceId;
			talkLogs.Add(scenarioCueElementTalk);
			ScenarioSnippetTalkMotion[] motions = scenarioSnippetTalk.Motions;
			if (motions != null)
			{
				int num = motions.Length;
				if (num != 0 && num >= 1)
				{
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						ScenarioSnippetTalkMotion scenarioSnippetTalkMotion = motions[(nint)num2];
						ScenarioCueElementCharacterModel currentCharacterLayoutModel = GetCurrentCharacterLayoutModel(scenarioSnippetTalkMotion.Character2dId);
						if (currentCharacterLayoutModel != null)
						{
							if (!string.IsNullOrEmpty(scenarioSnippetTalkMotion.MotionName))
							{
								currentCharacterLayoutModel.Motion = scenarioSnippetTalkMotion.MotionName;
							}
							if (!string.IsNullOrEmpty(scenarioSnippetTalkMotion.FacialName))
							{
								currentCharacterLayoutModel.Facial = scenarioSnippetTalkMotion.FacialName;
							}
						}
						if (num3 + 1 >= motions.Length)
						{
							break;
						}
						num2++;
						num3++;
					}
				}
			}
			if (scenarioSnippetTalk.RequirePlayEffect)
			{
				AddScenarioEffect(scenarioData.SpecialEffectData[scenarioSnippetTalk.EffectReferenceIdx], sequenceId);
			}
		}

		private void SnippetActionCharacterLayout(ScenarioSnippet snippet, int sequenceId)
		{
			LayoutCharacter(scenarioData.LayoutData[snippet.ReferenceIndex], sequenceId);
		}

		private void SnippetActionInputName(ScenarioSnippet snippet, int sequenceId)
		{
		}

		private void SnippetActionChangeMotion(ScenarioSnippet snippet, int sequenceId)
		{
			ScenarioSnippetCharacterLayout scenarioSnippetCharacterLayout = scenarioData.LayoutData[snippet.ReferenceIndex];
			ScenarioCueElementCharacterModel currentCharacterLayoutModel = GetCurrentCharacterLayoutModel(scenarioSnippetCharacterLayout.Character2dId);
			if (currentCharacterLayoutModel != null)
			{
				if (!string.IsNullOrEmpty(scenarioSnippetCharacterLayout.MotionName))
				{
					currentCharacterLayoutModel.Motion = scenarioSnippetCharacterLayout.MotionName;
				}
				if (!string.IsNullOrEmpty(scenarioSnippetCharacterLayout.FacialName))
				{
					currentCharacterLayoutModel.Facial = scenarioSnippetCharacterLayout.FacialName;
				}
			}
		}

		private void SnippetActionSpecialEffect(ScenarioSnippet snippet, int sequenceId)
		{
			ScenarioSnippetSpecialEffect scenarioSnippetSpecialEffect = scenarioData.SpecialEffectData[snippet.ReferenceIndex];
			ScenarioSnippetSpecialEffect.SpecialEffectType effectType = scenarioSnippetSpecialEffect.EffectType;
			if ((uint)(effectType + -1) > 44u)
			{
				return;
			}
			switch (effectType + -1)
			{
			case ScenarioSnippetSpecialEffect.SpecialEffectType.ChangeBackground:
				break;
			case ScenarioSnippetSpecialEffect.SpecialEffectType.FlashbackOut:
				break;
			case ScenarioSnippetSpecialEffect.SpecialEffectType.StopScenarioEffect:
				break;
			case ScenarioSnippetSpecialEffect.SpecialEffectType.ChangeBackgroundStill:
				break;
			case ScenarioSnippetSpecialEffect.SpecialEffectType.PlaceInfo:
				break;
			case ScenarioSnippetSpecialEffect.SpecialEffectType.AttachCharacterShader:
				break;
			case ScenarioSnippetSpecialEffect.SpecialEffectType.SimpleSelectable:
				break;
			case ScenarioSnippetSpecialEffect.SpecialEffectType.SepiaOut:
				break;
			case ScenarioSnippetSpecialEffect.SpecialEffectType.LeftIn:
				break;
			case ScenarioSnippetSpecialEffect.SpecialEffectType.LeftOut:
				break;
			case ScenarioSnippetSpecialEffect.SpecialEffectType.RightIn:
				break;
			case ScenarioSnippetSpecialEffect.SpecialEffectType.RightOut:
				break;
			case ScenarioSnippetSpecialEffect.SpecialEffectType.TopIn:
				break;
			case ScenarioSnippetSpecialEffect.SpecialEffectType.TopOut:
				break;
			case ScenarioSnippetSpecialEffect.SpecialEffectType.BottomIn:
				break;
			case ScenarioSnippetSpecialEffect.SpecialEffectType.BottomOut:
				break;
			case ScenarioSnippetSpecialEffect.SpecialEffectType.MusicVideo:
				break;
			case ScenarioSnippetSpecialEffect.SpecialEffectType.BlurIn:
				break;
			case ScenarioSnippetSpecialEffect.SpecialEffectType.BlurOut:
				break;
			case ScenarioSnippetSpecialEffect.SpecialEffectType.SekaiIn3anv:
				break;
			case ScenarioSnippetSpecialEffect.SpecialEffectType.BackGroundBlur:
			{
				string stringVal = scenarioSnippetSpecialEffect.StringVal;
				ScenarioSnippetSpecialEffect.DollyZoomParams dollyZoomParams = default;
				dollyZoomParams = new ScenarioSnippetSpecialEffect.DollyZoomParams(stringVal);
				if (dollyZoomParams.hasZoom)
				{
					ScenarioCueElementEffect effect = cueData.Effect;
					effect.DollyZoomBackgroundScale = dollyZoomParams.zoom;
					effect.DollyZoomBlurIntensity = (dollyZoomParams.hasBlur ? dollyZoomParams.blur : 0f);
					effect.DollyZoomDistortionStrength = dollyZoomParams.CalcDistortionStrength();
				}
				break;
			}
			case ScenarioSnippetSpecialEffect.SpecialEffectType.CameraZoom:
			{
				if (bool.TryParse(scenarioSnippetSpecialEffect.StringVal, out var result))
				{
					cueData.Effect.IsEnabledBackgroundBlur = result;
				}
				else
				{
					global::UnityEngine.Debug.LogError("ブラー設定が不正です");
				}
				break;
			}
			case ScenarioSnippetSpecialEffect.SpecialEffectType.CameraMove:
			{
				if (float.TryParse(scenarioSnippetSpecialEffect.StringVal, out var result2))
				{
					cueData.Effect.CameraZoom = result2;
				}
				else
				{
					global::UnityEngine.Debug.LogError("ズーム数値が不正です");
				}
				break;
			}
			case ScenarioSnippetSpecialEffect.SpecialEffectType.SekaiOut3anv:
			{
				string[] array = scenarioSnippetSpecialEffect.StringVal.Split(',');
				if (array.Length != 2)
				{
					global::UnityEngine.Debug.LogError("座標設定が不正です");
				}
				if (float.TryParse(array[0], out var result3))
				{
					if (!float.TryParse(array[1], out var result4))
					{
						global::UnityEngine.Debug.LogError("座標設定が不正です");
						break;
					}
					cueData.Effect.CameraPosition = new global::UnityEngine.Vector3
					{
						x = result3,
						y = result4
					};
				}
				else
				{
					global::UnityEngine.Debug.LogError("座標設定が不正です");
				}
				break;
			}
			case ScenarioSnippetSpecialEffect.SpecialEffectType.StopShakeWindow:
				cueData.Effect.ScreenEffectValue = ScenarioCueElementEffect.ScreenEffect.Sepia;
				break;
			case ScenarioSnippetSpecialEffect.SpecialEffectType.StopShakeScreen:
				cueData.Effect.WindowShake = null;
				break;
			case ScenarioSnippetSpecialEffect.SpecialEffectType.FullScreenText:
				cueData.Effect.ScreenShake = null;
				break;
			case ScenarioSnippetSpecialEffect.SpecialEffectType.SekaiOut:
			{
				ScenarioCueElementCharacterModel currentCharacterLayoutModel = GetCurrentCharacterLayoutModel(scenarioSnippetSpecialEffect.IntVal);
				if (currentCharacterLayoutModel != null)
				{
					switch (scenarioSnippetSpecialEffect.StringVal)
					{
					case "monitor":
						currentCharacterLayoutModel.CharacterEffect.SpecialEffect = scenarioSnippetSpecialEffect;
						break;
					case "blur":
						currentCharacterLayoutModel.CharacterEffect.SpecialEffect = scenarioSnippetSpecialEffect;
						break;
					case "none":
						currentCharacterLayoutModel.CharacterEffect.SpecialEffect = null;
						break;
					case "hologram":
						currentCharacterLayoutModel.CharacterEffect.SpecialEffect = scenarioSnippetSpecialEffect;
						break;
					}
				}
				break;
			}
			case ScenarioSnippetSpecialEffect.SpecialEffectType.PlayScenarioEffect:
				RemoveScenarioEffect(scenarioSnippetSpecialEffect);
				break;
			case ScenarioSnippetSpecialEffect.SpecialEffectType.AmbientColorNight:
				AddScenarioEffect(scenarioSnippetSpecialEffect, sequenceId);
				break;
			case ScenarioSnippetSpecialEffect.SpecialEffectType.ChangeCardStill:
			case ScenarioSnippetSpecialEffect.SpecialEffectType.AmbientColorNormal:
			case ScenarioSnippetSpecialEffect.SpecialEffectType.AmbientColorEvening:
				cueData.Effect.AmbientColor = scenarioSnippetSpecialEffect;
				break;
			case ScenarioSnippetSpecialEffect.SpecialEffectType.FlashbackIn:
			case ScenarioSnippetSpecialEffect.SpecialEffectType.SepiaIn:
				cueData.Effect.ScreenEffectValue = ScenarioCueElementEffect.ScreenEffect.None;
				break;
			case ScenarioSnippetSpecialEffect.SpecialEffectType.Telop:
				cueData.Effect.ScreenEffectValue = ScenarioCueElementEffect.ScreenEffect.FlashBack;
				break;
			case ScenarioSnippetSpecialEffect.SpecialEffectType.ShakeWindow:
			{
				cueData.Background = scenarioSnippetSpecialEffect.StringVal;
				ScenarioCueElementEffect effect2 = cueData.Effect;
				ScenarioSnippetSpecialEffect scenarioSnippetSpecialEffect2 = new ScenarioSnippetSpecialEffect();
				scenarioSnippetSpecialEffect2.EffectType = ScenarioSnippetSpecialEffect.SpecialEffectType.AmbientColorNormal;
				effect2.AmbientColor = scenarioSnippetSpecialEffect2;
				break;
			}
			case ScenarioSnippetSpecialEffect.SpecialEffectType.ShakeScreen:
				if (scenarioSnippetSpecialEffect.Duration >= 3600f)
				{
					cueData.Effect.WindowShake = scenarioSnippetSpecialEffect;
				}
				break;
			case ScenarioSnippetSpecialEffect.SpecialEffectType.WhiteOut:
				if (scenarioSnippetSpecialEffect.Duration >= 3600f)
				{
					cueData.Effect.ScreenShake = scenarioSnippetSpecialEffect;
				}
				break;
			case ScenarioSnippetSpecialEffect.SpecialEffectType.BlackIn:
			case ScenarioSnippetSpecialEffect.SpecialEffectType.WhiteIn:
			case ScenarioSnippetSpecialEffect.SpecialEffectType.SekaiIn:
				cueData.Effect.FadeOutSnippet = scenarioSnippetSpecialEffect;
				break;
			default:
				cueData.Effect.FadeOutSnippet = null;
				break;
			}
		}

		private void SnippetActionSound(ScenarioSnippet snippet, int sequenceId)
		{
			ScenarioSnippetSound scenarioSnippetSound = scenarioData.SoundData[snippet.ReferenceIndex];
			ScenarioSnippetSound.SoundPlayMode playMode = scenarioSnippetSound.PlayMode;
			if ((uint)(playMode + -2) <= 4u)
			{
				ScenarioCueElementSound scenarioCueElementSound;
				switch (playMode + -2)
				{
				case ScenarioSnippetSound.SoundPlayMode.BgmVolume:
					cueData.Bgm.BlockIndex = scenarioSnippetSound.BgmBlockIndex;
					return;
				case ScenarioSnippetSound.SoundPlayMode.Stop:
					cueData.Bgm.AisacVolume = scenarioSnippetSound.Volume;
					return;
				case ScenarioSnippetSound.SoundPlayMode.SpecialSePlay:
					scenarioCueElementSound = cueData.Bgm;
					break;
				case ScenarioSnippetSound.SoundPlayMode.Stack:
					cueData.SpecialSE.Snippet = null;
					cueData.SpecialSE.Name = string.Empty;
					return;
				default:
					if (string.IsNullOrEmpty(scenarioSnippetSound.Se))
					{
						return;
					}
					cueData.SpecialSE.Name = scenarioSnippetSound.Se;
					cueData.SpecialSE.Snippet = scenarioSnippetSound;
					scenarioCueElementSound = cueData.SpecialSE;
					scenarioCueElementSound.Duration = scenarioSnippetSound.Duration;
					break;
				}
				scenarioCueElementSound.Volume = scenarioSnippetSound.Volume;
			}
			else if (!string.IsNullOrEmpty(scenarioSnippetSound.Bgm))
			{
				cueData.Bgm.Name = scenarioSnippetSound.Bgm;
				cueData.Bgm.Snippet = scenarioSnippetSound;
				ScenarioCueElementSound bgm = cueData.Bgm;
				bgm.Duration = scenarioSnippetSound.Duration;
				float volume = scenarioSnippetSound.Volume;
				bgm.BlockIndex = 0;
				bgm.AisacVolume = -1f;
				bgm.Volume = volume;
			}
		}

		private void SnippetActionCharacterLayoutMode(ScenarioSnippet snippet, int sequenceId)
		{
			ScenarioSnippetCharacterLayoutMode scenarioSnippetCharacterLayoutMode = scenarioData.ScenarioSnippetCharacterLayoutModes[snippet.ReferenceIndex];
			cueData.LayoutMode = scenarioSnippetCharacterLayoutMode.CharacterLayoutMode;
		}
	}
}
