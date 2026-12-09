using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Beebyte.Obfuscator;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.RectTransform))]
	public class ScenarioFullScreenTextDialog : DialogBase
	{
		private enum PlayStatus
		{
			None,
			Play,
			Wait,
			End
		}

		public enum PlayMode
		{
			Normal,
			Auto,
			Skip
		}

		[global::System.FlagsAttribute]
		public enum ViewType
		{
			Default = 1,
			First = 2,
			Last = 4
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Button tapButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.TextAppearFade textAppearFade;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform topCinemascope;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform bottomCinemascope;

		private static readonly float cinemascopeHeight = 240f;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage baseCinemascope;

		private static readonly float playDuration = 1f;

		private bool isTaped;

		private string voiceId;

		private bool isVoiceFinish;

		private global::System.Action onFinished;

		private PlayStatus playStatus;

		private global::System.Threading.CancellationTokenSource cancellationTokenSource = new global::System.Threading.CancellationTokenSource();

		private ViewType viewType;

		public override bool EnableBlur => false;

		public bool IsAuto { get; set; }

		public bool IsFastForward { get; set; }

		protected override void InitializeAnimation()
		{
		}

		protected override void OpenAnimation()
		{
			OnFinishOpenAnimation();
		}

		protected override void CloseAnimation()
		{
			DestroyMyself();
		}

		public void Initialize()
		{
			gameObject.SetActive(value: false);
			tapButton.enabled = false;
		}

		public void Play(ViewType viewType, string text, string voiceId, global::System.Action onFinished)
		{
			global::Sekai.UI.TextAppearFade textAppearFade = this.textAppearFade;
			this.viewType = viewType;
			textAppearFade.Initialize(text.TrimStartLine());
			this.voiceId = voiceId;
			this.onFinished = onFinished;
			playStatus = PlayStatus.Play;
			gameObject.SetActive(value: true);
			PlayCore().Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayCore()
		{
			if ((byte)(sbyte)((byte)(sbyte)((uint)(byte)viewType >> (1 & 7)) & (byte)1) << 1 != 0)
			{
				await PlayCinemascope(show: true);
				await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(0.5));
			}
			string value = voiceId;
			isVoiceFinish = false;
			if (!string.IsNullOrEmpty(value) && !IsFastForward)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayVoice(voiceId, 1f, null, () =>
				{
					isVoiceFinish = true;
				});
			}
			else
			{
				isVoiceFinish = true;
			}
			tapButton.enabled = true;
			if (IsFastForward)
			{
				textAppearFade.ShowAll();
			}
			else
			{
				try
				{
					cancellationTokenSource = new global::System.Threading.CancellationTokenSource();
					await textAppearFade.Play(cancellationTokenSource);
				}
				catch (global::System.Exception ex)
				{
					if (!(ex is global::System.OperationCanceledException))
					{
						throw ex;
					}
					textAppearFade.ShowAll();
				}
			}
			isTaped = false;
			playStatus = PlayStatus.Wait;
			float waitTime = 0f;
			while (!isVoiceFinish)
			{
				float num = waitTime;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				waitTime = num + deltaTime;
				if (num + deltaTime >= 10f || isTaped)
				{
					break;
				}
				await global::Cysharp.Threading.Tasks.UniTask.Yield();
			}
			bool flag = IsFastForward;
			float targetWait = (flag ? 0f : 1f);
			if (!flag)
			{
				float num2 = 0f;
				float num3 = 1f;
				while (num2 < num3)
				{
					waitTime = num2 + global::UnityEngine.Time.deltaTime;
					if (isTaped)
					{
						if (!isVoiceFinish)
						{
							global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopVoiceAll();
						}
						break;
					}
					await global::Cysharp.Threading.Tasks.UniTask.Yield();
					num2 = waitTime;
					num3 = targetWait;
				}
			}
			if ((byte)(sbyte)((byte)(sbyte)((uint)(byte)viewType >> (2 & 7)) & (byte)1) << 2 != 0)
			{
				await global::Cysharp.Threading.Tasks.UniTask.WhenAll(textAppearFade.FadeOutAll(playDuration), PlayCinemascope(show: false));
			}
			else
			{
				textAppearFade.HideAll();
			}
			global::System.Action action = onFinished;
			playStatus = PlayStatus.End;
			action?.Invoke();
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayCinemascope(bool show)
		{
			baseCinemascope.Alpha = (show ? 0f : 0.5f);
			global::UnityEngine.RectTransform rectTransform = topCinemascope;
			global::UnityEngine.Rect rect = rectTransform.rect;
			float y = ((!show) ? cinemascopeHeight : 0f);
			rectTransform.sizeDelta = new global::UnityEngine.Vector2
			{
				x = rect.width,
				y = y
			};
			global::UnityEngine.RectTransform rectTransform2 = bottomCinemascope;
			global::UnityEngine.Rect rect2 = rectTransform2.rect;
			float y2 = ((!show) ? cinemascopeHeight : 0f);
			rectTransform2.sizeDelta = new global::UnityEngine.Vector2
			{
				x = rect2.width,
				y = y2
			};
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::DG.Tweening.DOTween).TypeHandle);
			global::DG.Tweening.Sequence sequence = global::DG.Tweening.DOTween.Sequence();
			bool flag = show;
			sequence.Append(baseCinemascope.DOFade(duration: playDuration, endValue: flag ? 0.5f : 0f));
			global::UnityEngine.RectTransform rectTransform3 = topCinemascope;
			global::UnityEngine.Rect rect3 = rectTransform3.rect;
			float y3 = ((!show) ? 0f : cinemascopeHeight);
			sequence.Join(global::DG.Tweening.ShortcutExtensions46.DOSizeDelta(duration: playDuration, target: rectTransform3, endValue: new global::UnityEngine.Vector2
			{
				x = rect3.width,
				y = y3
			}));
			global::UnityEngine.RectTransform rectTransform4 = bottomCinemascope;
			global::UnityEngine.Rect rect4 = rectTransform4.rect;
			float y4 = ((!show) ? 0f : cinemascopeHeight);
			sequence.Join(global::DG.Tweening.ShortcutExtensions46.DOSizeDelta(duration: playDuration, target: rectTransform4, endValue: new global::UnityEngine.Vector2
			{
				x = rect4.width,
				y = y4
			}));
			await sequence.Play().ToAwaiter();
		}

		private void OnDestroy()
		{
			cancellationTokenSource.Dispose();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickTapArea()
		{
			if (!cancellationTokenSource.IsCancellationRequested)
			{
				cancellationTokenSource.Cancel();
			}
			isTaped = true;
		}
	}
}
