using System;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class ScenarioPlaceInfo : global::UnityEngine.MonoBehaviour
	{
		private enum Status
		{
			None,
			SlideIn,
			Active,
			SlideOut
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform rt;

		[global::UnityEngine.SerializeField]
		private ScreenSlideInOut slideInOut;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh placeNameText;

		private bool reserveClose;

		private Status status;

		public bool IsActive { get; set; }

		private float DefaultPosX
		{
			get
			{
				global::UnityEngine.Vector3 position = rt.position;
				global::UnityEngine.Rect rect = rt.rect;
				return -(position.x + rect.width);
			}
		}

		public void Initialize()
		{
			slideInOut.Setup(gameObject);
			Reset();
		}

		public void Reset()
		{
			global::UnityEngine.RectTransform rectTransform = rt;
			float defaultPosX = DefaultPosX;
			global::UnityEngine.Vector2 anchoredPosition = rt.anchoredPosition;
			rectTransform.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = defaultPosX,
				y = anchoredPosition.y
			};
			SetActive(isActive: false);
			reserveClose = false;
			status = Status.None;
		}

		private void SetActive(bool isActive)
		{
			gameObject.SetActive(isActive);
		}

		public void Show(string placeName, global::System.Action onFinished)
		{
			SetActive(isActive: true);
			placeNameText.text = placeName;
			global::UnityEngine.RectTransform rectTransform = rt;
			status = Status.SlideIn;
			IsActive = true;
			global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
			Play(callback: () =>
			{
				OnFinishedSlideIn(onFinished);
			}, fromX: anchoredPosition.x, toX: 0f);
		}

		public void Hide(global::System.Action onFinished)
		{
			if (reserveClose)
			{
				return;
			}
			Status status = this.status;
			switch (status)
			{
			case Status.SlideIn:
				reserveClose = (status & (Status)0xFF) != 0;
				break;
			case Status.Active:
			{
				global::UnityEngine.RectTransform rectTransform = rt;
				this.status = Status.SlideOut;
				IsActive = false;
				global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
				Play(toX: DefaultPosX, callback: () =>
				{
					SetActive(isActive: false);
					onFinished?.Invoke();
				}, fromX: anchoredPosition.x);
				break;
			}
			}
		}

		private void Play(float fromX, float toX, global::System.Action callback)
		{
			global::UnityEngine.Transform transform = base.transform;
			global::UnityEngine.Vector2 anchoredPosition = (transform as global::UnityEngine.RectTransform).anchoredPosition;
			global::UnityEngine.Vector2 anchoredPosition2 = ((global::UnityEngine.RectTransform)transform).anchoredPosition;
			slideInOut.SetVector(new global::UnityEngine.Vector3
			{
				x = fromX,
				y = anchoredPosition.y
			}, new global::UnityEngine.Vector3
			{
				x = toX,
				y = anchoredPosition2.y
			});
			slideInOut.Play().ContinueWith(callback);
		}

		private void OnFinishedSlideIn(global::System.Action onFinished)
		{
			status = Status.Active;
			global::CP.SystemUtility.SafeCallback(onFinished);
			if (reserveClose)
			{
				reserveClose = false;
				Hide(onFinished);
			}
		}

		private void SetPlaceName(string text)
		{
			placeNameText.text = text;
		}
	}
}
