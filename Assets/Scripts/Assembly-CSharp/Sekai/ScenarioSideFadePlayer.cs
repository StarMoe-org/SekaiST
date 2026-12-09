using System;
using CP;
using DG.Tweening;
using UnityEngine;

namespace Sekai
{
	public class ScenarioSideFadePlayer : global::UnityEngine.MonoBehaviour
	{
		public enum FadeType
		{
			LeftOut,
			LeftIn,
			RightOut,
			RightIn,
			TopOut,
			TopIn,
			BottomOut,
			BottomIn
		}

		private FadeType fadeType;

		public void Initialize()
		{
			gameObject.SetActive(value: false);
		}

		public void Play(FadeType fadeType, float duration, global::System.Action onFinished)
		{
			this.fadeType = fadeType;
			try
			{
				ScreenManager instance = ScreenManager.Instance;
				if (instance is null)
				{
					throw new global::System.NullReferenceException();
				}
				float num;
				float num2;
				float x2;
				float y2;
				if ((uint)fadeType <= 7u)
				{
					float x = instance.ContentSize.x;
					float y = instance.ContentSize.y;
					switch (fadeType)
					{
					case FadeType.BottomIn:
						num = global::UnityEngine.Vector2.zero.x;
						num2 = global::UnityEngine.Vector2.zero.y;
						x2 = 0f;
						y2 = y + 512f;
						break;
					case FadeType.BottomOut:
						num2 = -(y + 512f);
						num = 0f;
						x2 = global::UnityEngine.Vector2.zero.x;
						y2 = global::UnityEngine.Vector2.zero.y;
						break;
					case FadeType.TopIn:
						y2 = -(y + 512f);
						x2 = 0f;
						num = global::UnityEngine.Vector2.zero.x;
						num2 = global::UnityEngine.Vector2.zero.y;
						break;
					case FadeType.TopOut:
						num2 = y + 512f;
						num = 0f;
						x2 = global::UnityEngine.Vector2.zero.x;
						y2 = global::UnityEngine.Vector2.zero.y;
						break;
					case FadeType.RightIn:
					{
						float num3 = -(x + 512f);
						y2 = 0f;
						x2 = num3;
						num = global::UnityEngine.Vector2.zero.x;
						num2 = global::UnityEngine.Vector2.zero.y;
						break;
					}
					case FadeType.RightOut:
						num = x + 512f;
						num2 = 0f;
						x2 = global::UnityEngine.Vector2.zero.x;
						y2 = global::UnityEngine.Vector2.zero.y;
						break;
					case FadeType.LeftIn:
						num = global::UnityEngine.Vector2.zero.x;
						num2 = global::UnityEngine.Vector2.zero.y;
						x2 = x + 512f;
						y2 = 0f;
						break;
					default:
						num = -(x + 512f);
						num2 = 0f;
						x2 = global::UnityEngine.Vector2.zero.x;
						y2 = global::UnityEngine.Vector2.zero.y;
						break;
					}
				}
				else
				{
					num = global::UnityEngine.Vector2.zero.x;
					num2 = global::UnityEngine.Vector2.zero.y;
					x2 = num;
					y2 = num2;
				}
				global::UnityEngine.Transform transform = base.transform;
				gameObject.SetActive(value: true);
				(transform as global::UnityEngine.RectTransform).anchoredPosition = new global::UnityEngine.Vector2
				{
					x = num,
					y = num2
				};
				global::DG.Tweening.Tweener tweener = ((global::UnityEngine.RectTransform)transform).DOAnchorPos(new global::UnityEngine.Vector2
				{
					x = x2,
					y = y2
				}, duration, snapping: true).OnComplete(() =>
				{
					OnPlayFinished(onFinished);
				});
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				OnPlayFinished(onFinished);
			}
		}

		private void OnPlayFinished(global::System.Action onFinished)
		{
			FadeType fadeType = this.fadeType;
			if ((uint)fadeType <= 7u && (((((uint)(1 << (int)fadeType) >> 1) & 1) << 1) | ((((uint)(1 << (int)fadeType) >> 3) & 1) << 3) | ((((uint)(1 << (int)fadeType) >> 5) & 1) << 5) | ((((uint)(1 << (int)fadeType) >> 7) & 1) << 7)) != 0)
			{
				gameObject.SetActive(value: false);
			}
			onFinished?.Invoke();
		}
	}
}
