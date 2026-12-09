using System;
using System.Threading;
using Beebyte.Obfuscator;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class ScenarioTelopPlayer : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator animator;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Button tapButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh telopText;

		private bool isTaped;

		private global::System.Action onFinished;

		private bool isAuto;

		private bool isSkip;

		private global::System.Threading.CancellationTokenSource _cts;

		public bool IsAuto
		{
			get
			{
				return isAuto;
			}
			set
			{
				isAuto = value;
			}
		}

		public bool IsSkip
		{
			get
			{
				return isSkip;
			}
			set
			{
				global::UnityEngine.Animator animator = this.animator;
				isSkip = value;
				animator.speed = ((!value) ? 1f : 1.5f);
			}
		}

		public void Initialize()
		{
			gameObject.SetActive(value: false);
			tapButton.enabled = false;
			isTaped = false;
		}

		public void Play(string text, global::System.Action onFinished)
		{
			telopText.text = text;
			this.onFinished = onFinished;
			CancelCtsIfNeeded();
			_cts = global::System.Threading.CancellationTokenSource.CreateLinkedTokenSource(gameObject.GetCancellationTokenOnDestroy());
			PlayCore(_cts.Token).Forget();
		}

		public void Hide()
		{
			CancelCtsIfNeeded();
			_cts = null;
			gameObject.SetActive(value: false);
		}

		private void CancelCtsIfNeeded()
		{
			global::System.Threading.CancellationTokenSource cts = _cts;
			if (cts != null)
			{
				cts.Cancel();
				_cts?.Dispose();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayCore(global::System.Threading.CancellationToken cancellationToken)
		{
			gameObject.SetActive(value: true);
			await animator.PlayAsync("Show", cancellationToken);
			global::UnityEngine.UI.Button button = tapButton;
			isTaped = false;
			button.enabled = true;
			float t = 0f;
			while (!isTaped)
			{
				if (isAuto)
				{
					float num = t;
					float deltaTime = global::UnityEngine.Time.deltaTime;
					t = num + deltaTime;
					if (num + deltaTime >= 2f)
					{
						break;
					}
				}
				if (isSkip)
				{
					break;
				}
				await global::Cysharp.Threading.Tasks.UniTask.Yield(cancellationToken);
			}
			await animator.PlayAsync("Hide", cancellationToken);
			global::CP.SystemUtility.SafeCallback(onFinished);
			Hide();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickTapArea()
		{
			global::UnityEngine.UI.Button button = tapButton;
			isTaped = true;
			button.enabled = false;
		}
	}
}
