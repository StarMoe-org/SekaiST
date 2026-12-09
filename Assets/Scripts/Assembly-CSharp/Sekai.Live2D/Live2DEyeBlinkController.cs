using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CP;
using DG.Tweening;
using Live2D.Cubism.Framework;
using ReSekai.Decompiler;
using UnityEngine;

namespace Sekai.Live2D
{
	public class Live2DEyeBlinkController : global::UnityEngine.MonoBehaviour
	{
		public enum Status
		{
			Ready,
			Closing,
			Opening,
			Sleep
		}

		public enum PlayMode
		{
			Auto,
			Command
		}

		public enum PlayStatus
		{
			None,
			Playing,
			Finish
		}

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(1f, 10f)]
		private float mean = 2.5f;

		[global::UnityEngine.RangeAttribute(0.5f, 5f)]
		[global::UnityEngine.SerializeField]
		private float maximumDeviation = 2f;

		[global::UnityEngine.RangeAttribute(1f, 20f)]
		[global::UnityEngine.SerializeField]
		private float speed = 10f;

		private global::Live2D.Cubism.Framework.CubismEyeBlinkController eyeBlinkController;

		private float untilTime;

		private float blinkRadian;

		private float lastValue;

		private Status status;

		private PlayMode playMode;

		private PlayStatus playStatus;

		private bool doSleep;

		private global::System.Collections.Generic.Dictionary<global::Sekai.Live2D.Live2DEyeBlinkController.PlayMode, global::System.Action> updateProcess;

		private float eyeValue;

		public Status CurrentStatus => status;

		public float Mean
		{
			get
			{
				return mean;
			}
			set
			{
				mean = value;
			}
		}

		public float MaximumDeviation
		{
			get
			{
				return maximumDeviation;
			}
			set
			{
				maximumDeviation = value;
			}
		}

		public float Speed
		{
			get
			{
				return speed;
			}
			set
			{
				speed = value;
			}
		}

		public void Reset()
		{
			untilTime = 0f;
			blinkRadian = 0f;
		}

		public void Sleep()
		{
			if (status == Status.Ready)
			{
				status = Status.Sleep;
			}
			PlayMode playMode = this.playMode;
			doSleep = true;
			if (playMode != PlayMode.Command)
			{
				this.playMode = PlayMode.Auto;
			}
		}

		public void WakeUp()
		{
			if (status == Status.Sleep)
			{
				status = Status.Ready;
				doSleep = false;
			}
			playMode = PlayMode.Auto;
		}

		private void Awake()
		{
			updateProcess = new global::System.Collections.Generic.Dictionary<global::Sekai.Live2D.Live2DEyeBlinkController.PlayMode, global::System.Action>();
			updateProcess.Add(PlayMode.Auto, PlayAutoMode);
			updateProcess.Add(PlayMode.Command, PlayCommandMode);
			playMode = PlayMode.Auto;
		}

		private void Start()
		{
			eyeBlinkController = GetComponent<global::Live2D.Cubism.Framework.CubismEyeBlinkController>();
		}

		public void PlayCommand(float closingTime, float closedTime, float openingTime)
		{
			if (playStatus == PlayStatus.Playing)
			{
				return;
			}
			playMode = PlayMode.Command;
			playStatus = PlayStatus.Playing;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::DG.Tweening.DOTween).TypeHandle);
			try
			{
				global::DG.Tweening.Sequence t = global::DG.Tweening.DOTween.Sequence();
				global::DG.Tweening.Sequence sequence = t.OnStart(() =>
				{
					eyeValue = eyeBlinkController.EyeOpening;
				}).Append(global::DG.Tweening.DOTween.To(EveValueGetter, EveValueSetter, 0f, closingTime).SetEase(global::DG.Tweening.Ease.Linear)).Insert(closingTime + closedTime, global::DG.Tweening.DOTween.To(EveValueGetter, EveValueSetter, 1f, openingTime).SetEase(global::DG.Tweening.Ease.Linear).OnComplete(() =>
				{
					playStatus = PlayStatus.Finish;
				}));
				global::DG.Tweening.Sequence sequence2 = t.Play();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private float EveValueGetter()
		{
			return eyeValue;
		}

		private void EveValueSetter(float v)
		{
			eyeValue = v;
		}

		private void LateUpdate()
		{
			if (!(eyeBlinkController == null))
			{
				updateProcess[playMode]();
			}
		}

		private void PlayAutoMode()
		{
			float num2;
			switch (this.status)
			{
			case Status.Sleep:
				return;
			default:
				num2 = blinkRadian;
				break;
			case Status.Ready:
			{
				float num = untilTime;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				untilTime = num - deltaTime;
				if (!(num - deltaTime < 0f))
				{
					return;
				}
				blinkRadian = -(float)3.141592653589793 / 2f;
				lastValue = 1f;
				this.status = Status.Closing;
				num2 = -(float)3.141592653589793 / 2f;
				break;
			}
			}
			float deltaTime2 = global::UnityEngine.Time.deltaTime;
			float num3 = speed;
			blinkRadian = num2 + deltaTime2 * num3;
			float value = global::ReSekai.Decompiler.NativeImports.sinf(num2 + deltaTime2 * num3);
			Status status = this.status;
			eyeValue = global::System.Math.Abs(value);
			switch (status)
			{
			default:
			{
				float eyeOpening = global::System.Math.Abs(value);
				eyeBlinkController.EyeOpening = eyeOpening;
				lastValue = eyeOpening;
				break;
			}
			case Status.Closing:
			{
				float num8 = lastValue;
				if (!(global::System.Math.Abs(value) > num8))
				{
					float eyeOpening = global::System.Math.Abs(value);
					eyeBlinkController.EyeOpening = eyeOpening;
					lastValue = eyeOpening;
				}
				else
				{
					this.status = Status.Opening;
					float eyeOpening = global::System.Math.Abs(value);
					eyeBlinkController.EyeOpening = eyeOpening;
					lastValue = eyeOpening;
				}
				break;
			}
			case Status.Opening:
			{
				float num4 = lastValue;
				float eyeOpening;
				if (!(global::System.Math.Abs(value) < num4))
				{
					eyeOpening = global::System.Math.Abs(value);
					eyeBlinkController.EyeOpening = eyeOpening;
					lastValue = eyeOpening;
					break;
				}
				bool flag = doSleep;
				float num5 = mean;
				float num6 = maximumDeviation;
				eyeValue = 1f;
				this.status = (flag ? Status.Sleep : Status.Ready);
				float num7 = UnityEngine.Random.Range(-num6, num6);
				eyeOpening = eyeValue;
				untilTime = num5 + num7;
				eyeBlinkController.EyeOpening = eyeOpening;
				lastValue = eyeOpening;
				break;
			}
			}
		}

		private void PlayCommandMode()
		{
			if (playStatus == PlayStatus.Finish)
			{
				playMode = PlayMode.Auto;
			}
			lastValue = (eyeBlinkController.EyeOpening = eyeValue);
		}
	}
}
