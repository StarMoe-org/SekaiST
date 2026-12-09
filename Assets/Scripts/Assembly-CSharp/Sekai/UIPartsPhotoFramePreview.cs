using CP;
using CP.Extensions;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public sealed class UIPartsPhotoFramePreview : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _rootCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _photoLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _frameLoader;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _frameCanvasGroup;

		public void Setup(global::UnityEngine.Texture2D photoTexture, int frameId)
		{
			SetupPhoto(photoTexture);
			RefreshFrame(frameId);
		}

		private void SetupPhoto(global::UnityEngine.Texture2D photoTexture)
		{
			bool flag = photoTexture == null;
			_photoLoader.RawImage.texture = ((!flag) ? photoTexture : null);
			_photoLoader.RawImage.enabled = !flag;
		}

		public void RefreshFrame(int frameId)
		{
			
			{
				global::CP.LogUtility.LogError($"MasterMysekaiPhotoFilm is null. frameId: {frameId}");
			}
		}

		public void Show()
		{
			if (_rootCanvasGroup != null)
			{
				_rootCanvasGroup.alpha = 1f;
			}
		}

		public void Hide()
		{
			if (_rootCanvasGroup != null)
			{
				_rootCanvasGroup.alpha = 0f;
			}
		}

		public void ShowFrame()
		{
			if (_frameCanvasGroup != null)
			{
				_frameCanvasGroup.alpha = 1f;
			}
		}

		public void HideFrame()
		{
			if (_frameCanvasGroup != null)
			{
				_frameCanvasGroup.alpha = 0f;
			}
		}
	}
}
