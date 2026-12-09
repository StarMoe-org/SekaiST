using System;
using CP;
using CriWare;
using Live2D.Cubism.Core;
using ReSekai.Decompiler;

namespace Sekai.Live2D
{
	public class Live2DVoice
	{
		public enum LipMode
		{
			SyncVoice,
			Manual
		}

		public enum LipSyncStatus
		{
			None,
			Ready,
			Sync,
			Finished
		}

		public enum UseVoiceResourceType
		{
			Unique,
			Reference
		}

		private global::Live2D.Cubism.Core.CubismParameter mouthParam;

		private float targetValue;

		private float currentValue;

		private float prevValue;

		private float initializeParam;

		private LipSyncStatus currentLipSyncStatus;

		private UseVoiceResourceType useVoiceResourceType;

		private global::CriWare.CriAtomExOutputAnalyzer analyzer;

		private global::CriWare.CriAtomExPlayback? playback;

		private float lipSyncScale = 1f;

		private bool isExecuteBlend;

		private float targetValueScale;

		private float powK;

		public static readonly float DefaultTargetValueScale = 1f;

		public static readonly float DefaultPowKValue = 1.75f;

		public LipMode LipControlMode { get; set; }

		public LipSyncStatus CurrentLipSuncStatus => currentLipSyncStatus;

		public UseVoiceResourceType VoiceResourceType => useVoiceResourceType;

		public global::CriWare.CriAtomExPlayback? CurrentPlayback => playback;

		public global::CriWare.CriAtomExOutputAnalyzer CurrentAnalyzer => analyzer;

		public void SetUp(global::Live2D.Cubism.Core.CubismParameter targetParam)
		{
			if (!(targetParam == null))
			{
				mouthParam = targetParam;
				float value = mouthParam.Value;
				lipSyncScale = 1f;
				initializeParam = value;
				targetValue = value;
				currentValue = value;
			}
		}

		public void SetValue(float value)
		{
			targetValue = value;
			isExecuteBlend = true;
		}

		public void Reset(bool isBlend = false)
		{
			float num = initializeParam;
			isExecuteBlend = isBlend;
			targetValue = num;
		}

		public void Play(string voiceId, float volume, global::System.Action onFinished)
		{
			useVoiceResourceType = UseVoiceResourceType.Unique;
			uint playBackId = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayVoice(voiceId, volume, (global::CriWare.CriAtomExOutputAnalyzer a) =>
			{
				analyzer = a;
			}, onFinished);
			currentLipSyncStatus = (((global::CriWare.CriAtomExPlayback?)(playback = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetPlayback(playBackId))).HasValue ? LipSyncStatus.Ready : LipSyncStatus.Finished);
		}

		public void StopVoice()
		{
			if (((global::CriWare.CriAtomExPlayback?)playback).HasValue)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopVoice(playback.Value.id);
			}
		}

		public void PlayReference(global::CriWare.CriAtomExOutputAnalyzer refAnalyzer, global::CriWare.CriAtomExPlayback? refPlayback, global::System.Action onFinished = null)
		{
			analyzer = refAnalyzer;
			useVoiceResourceType = UseVoiceResourceType.Reference;
			playback = refPlayback;
			bool hasValue = ((global::CriWare.CriAtomExPlayback?)playback).HasValue;
			currentLipSyncStatus = LipSyncStatus.Ready;
			if (!hasValue)
			{
				currentLipSyncStatus = LipSyncStatus.Finished;
				global::CP.SystemUtility.SafeCallback(onFinished);
			}
		}

		public void SetLipSyncK(float targetValueScale, float powK)
		{
			this.targetValueScale = targetValueScale;
			this.powK = powK;
		}

		protected bool LipSync()
		{
			float rms = analyzer.GetRms(0);
			float num = targetValueScale;
			float num2 = global::ReSekai.Decompiler.NativeImports.powf(rms * num + 1f, powK);
			targetValue = rms * num * num2;
			if (!(rms * num * num2 < 0.06f))
			{
				if (rms * num * num2 > 0f)
				{
					float num8;
					if (!(rms * num * num2 < 0.2f))
					{
						float num3 = rms * num * num2;
						float num4 = 1f;
						float num5 = num3;
						uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
						uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
						num8 = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5))))));
					}
					else
					{
						num8 = 0.2f;
					}
					targetValue = num8;
				}
			}
			else
			{
				targetValue = 0f;
			}
			global::CriWare.CriAtomExPlayback.Status status = playback.Value.GetStatus();
			if (status == global::CriWare.CriAtomExPlayback.Status.Removed)
			{
				targetValue = initializeParam;
			}
			return status == global::CriWare.CriAtomExPlayback.Status.Removed;
		}

		public void UpdateParam()
		{
			if (mouthParam == null)
			{
				return;
			}
			LipMode lipMode = LipControlMode;
			if (lipMode == LipMode.SyncVoice)
			{
				LipSyncStatus lipSyncStatus = currentLipSyncStatus;
				if (lipSyncStatus != LipSyncStatus.Finished)
				{
					if (lipSyncStatus == LipSyncStatus.Sync)
					{
						isExecuteBlend = true;
						goto IL_014b;
					}
					if (lipSyncStatus == LipSyncStatus.Ready)
					{
						isExecuteBlend = false;
						global::CriWare.CriAtomExPlayback.Status status = playback.Value.GetStatus();
						if (status != global::CriWare.CriAtomExPlayback.Status.Removed)
						{
							if (status == global::CriWare.CriAtomExPlayback.Status.Playing)
							{
								currentLipSyncStatus = LipSyncStatus.Sync;
								goto IL_014b;
							}
							lipMode = LipControlMode;
						}
						else
						{
							currentLipSyncStatus = LipSyncStatus.Finished;
							lipMode = LipControlMode;
						}
					}
					else
					{
						lipMode = LipControlMode;
					}
				}
				else
				{
					currentLipSyncStatus = LipSyncStatus.None;
					isExecuteBlend = false;
					lipMode = LipControlMode;
				}
			}
			IL_01fb:
			if (lipMode == LipMode.Manual && !isExecuteBlend)
			{
				targetValue = mouthParam.Value;
			}
			float num = targetValue;
			float num2 = currentValue;
			float num3 = prevValue;
			int value;
			int value2;
			if (num2 < 0.1f)
			{
				value = 1058642330;
				value2 = 1053609165;
			}
			else
			{
				int num4 = ((!(global::System.Math.Abs(num - num3) < 0.1f)) ? 1048576000 : 1045220557);
				value2 = ((!(global::System.Math.Abs(num - num3) < 0.1f)) ? 1061158912 : 1061997773);
				value = num4;
			}
			global::Live2D.Cubism.Core.CubismParameter cubismParameter = mouthParam;
			currentValue = num * global::System.BitConverter.Int32BitsToSingle(value) + num3 * global::System.BitConverter.Int32BitsToSingle(value2);
			prevValue = num * global::System.BitConverter.Int32BitsToSingle(value) + num3 * global::System.BitConverter.Int32BitsToSingle(value2);
			cubismParameter.Value = num * global::System.BitConverter.Int32BitsToSingle(value) + num3 * global::System.BitConverter.Int32BitsToSingle(value2);
			return;
			IL_014b:
			if (LipSync())
			{
				currentLipSyncStatus = LipSyncStatus.Finished;
				lipMode = LipControlMode;
			}
			else
			{
				lipMode = LipControlMode;
			}
			goto IL_01fb;
		}

		public Live2DVoice()
		{
			float defaultTargetValueScale = DefaultTargetValueScale;
			float defaultPowKValue = DefaultPowKValue;
			targetValueScale = defaultTargetValueScale;
			powK = defaultPowKValue;
		}
	}
}
