using System;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public abstract class SelectedUseResourceConfirmDialogBase : UseCurrencyDialog
	{
		private const float ANIMATION_DURATION = 0.3f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _empty;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _appealRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _appealText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _selectButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.LayoutElement _contentRootLayoutElement;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.LayoutElement _selectedViewLayoutElement;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _selectedViewCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _bottomUIPartsRect;

		[global::UnityEngine.SerializeField]
		private float _openContentBaseHeight;

		[global::UnityEngine.SerializeField]
		private float _closeContentBaseHeight;

		[global::UnityEngine.SerializeField]
		private float _selectedViewHeight;

		[global::UnityEngine.SerializeField]
		private float _appealTextHeight;

		[global::UnityEngine.SerializeField]
		private float _messageBodyAnchorDelta;

		[global::UnityEngine.SerializeField]
		private float _messageBodyAnchorDeltaNonSelected;

		[global::UnityEngine.SerializeField]
		private float _selectedViewAnchorDelta;

		[global::UnityEngine.SerializeField]
		private float _bottomUIPartsAnchorDelta;

		[global::UnityEngine.SerializeField]
		private float _bottomUIPartsAnchorDeltaNonSelected;

		protected bool _isSelected;

		private bool _isNeedSelectedViewAnimation;

		private bool _isReachSelectedBonusWithoutPaidOption;

		protected abstract bool GetIsReachSelectedBonusWithoutPaidOption();

		protected abstract bool GetIsSelected();

		protected abstract bool GetEnableExecuteGachaBehavior(bool useJewel);

		protected abstract string GetAppealText(int gachaBonusBorderPoint);

		

		protected abstract void SetupSelectedThumbnail();

		

		public void RemoveAllAndAddSelectButtonListener(global::System.Action action)
		{
			_selectButton.RemoveAllAndAddListener(action);
		}

		public override void OnClickCheckBox(bool useJewel)
		{
			
			bool enableExecuteGachaBehavior = GetEnableExecuteGachaBehavior(useJewel);
			bool isEnoughCost = IsEnoughCost;
			bool isNeedSelectedViewAnimation = _isNeedSelectedViewAnimation;
			IsExecutable = enableExecuteGachaBehavior && isEnoughCost;
			int num;
			if (!isNeedSelectedViewAnimation)
			{
				num = (isEnoughCost ? 1 : 0);
			}
			else
			{
				ExecuteSelectedViewAnimation(!_selectedViewCanvasGroup.gameObject.activeSelf, 0.3f);
				num = (IsEnoughCost ? 1 : 0);
			}
			if (num != 0)
			{
				positiveButton.enabled = enableExecuteGachaBehavior;
			}
			SetBalloon();
		}

		protected override void SetBalloon()
		{
			limitView.Enable = false;
			
			
			
			bool enableExecuteGachaBehavior = GetEnableExecuteGachaBehavior(paidJewelPriorityUsecheck.Check);
			
		}

		private async global::Cysharp.Threading.Tasks.UniTask WaitSetupLayout(global::System.Action onFinish)
		{
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
			onFinish?.Invoke();
		}

		private void ExecuteSelectedViewAnimation(bool isOpen, float duration = 0f)
		{
			OnInitialSelectedViewAnimation();
			global::DG.Tweening.Sequence s = global::DG.Tweening.DOTween.Sequence().Join(GetContentHeightAnimationTween(isOpen, duration)).Join(GetMessageBodyAnchorYTween(isOpen, duration))
				.Join(GetSelectedViewAnchorYTween(isOpen, duration));
			bool isSelected = _isSelected;
			global::UnityEngine.RectTransform bottomUIPartsRect = _bottomUIPartsRect;
			float bottomUIPartsAnchorDeltaNonSelected = _bottomUIPartsAnchorDeltaNonSelected;
			float bottomUIPartsAnchorDelta = _bottomUIPartsAnchorDelta;
			s.Join(GetContentAnchorYAnimationTween(bottomUIPartsRect, isOpen ? (-(isSelected ? bottomUIPartsAnchorDelta : bottomUIPartsAnchorDeltaNonSelected)) : (isSelected ? bottomUIPartsAnchorDelta : bottomUIPartsAnchorDeltaNonSelected), duration)).Join(GetSelectedViewFadeTween(isOpen, duration)).OnComplete(() =>
			{
				OnCompleteSelectedViewAnimation(isOpen);
			})
				.Play();
		}

		private void OnInitialSelectedViewAnimation()
		{
			paidJewelPriorityUsecheck.enabled = false;
			contentLayoutGroup.enabled = false;
			_selectedViewCanvasGroup.gameObject.SetActive(value: true);
			_selectedViewCanvasGroup.interactable = false;
		}

		private DG.Tweening.Tween GetSelectedViewFadeTween(bool isOpen, float duration)
		{
			return _selectedViewCanvasGroup.DOFade((!isOpen) ? 0f : 1f, duration * 0.3f).SetDelay((!isOpen) ? 0f : (duration - duration * 0.3f + -0.05f)).SetEase(global::DG.Tweening.Ease.Linear);
		}

		private DG.Tweening.Tween GetContentHeightAnimationTween(bool isOpen, float duration)
		{
			float openContentBaseHeight = _openContentBaseHeight;
			float closeContentBaseHeight = _closeContentBaseHeight;
			return global::DG.Tweening.DOTween.To(() => _contentRootLayoutElement.preferredHeight, (float x) =>
			{
				_contentRootLayoutElement.preferredHeight = x;
			}, (!isOpen) ? closeContentBaseHeight : openContentBaseHeight, duration).SetEase(global::DG.Tweening.Ease.OutCubic);
		}

		private DG.Tweening.Tween GetMessageBodyAnchorYTween(bool isOpen, float duration)
		{
			bool isSelected = _isSelected;
			global::Sekai.UI.CustomTextMesh customTextMesh = messageBodyTextMesh;
			float messageBodyAnchorDeltaNonSelected = _messageBodyAnchorDeltaNonSelected;
			float messageBodyAnchorDelta = _messageBodyAnchorDelta;
			return GetContentAnchorYAnimationTween(customTextMesh.rectTransform, isOpen ? (-(isSelected ? messageBodyAnchorDelta : messageBodyAnchorDeltaNonSelected)) : (isSelected ? messageBodyAnchorDelta : messageBodyAnchorDeltaNonSelected), duration);
		}

		private DG.Tweening.Tween GetSelectedViewAnchorYTween(bool isOpen, float duration)
		{
			global::UnityEngine.CanvasGroup selectedViewCanvasGroup = _selectedViewCanvasGroup;
			float selectedViewAnchorDelta = _selectedViewAnchorDelta;
			global::UnityEngine.Transform transform = selectedViewCanvasGroup.transform;
			if (transform is not null && !(transform is global::UnityEngine.RectTransform))
			{
				throw new global::System.InvalidCastException();
			}
			return GetContentAnchorYAnimationTween(transform as global::UnityEngine.RectTransform, (!isOpen) ? selectedViewAnchorDelta : (-selectedViewAnchorDelta), duration);
		}

		private DG.Tweening.Tween GetBottomUIPartsAnchorYTween(bool isOpen, float duration)
		{
			bool isSelected = _isSelected;
			float bottomUIPartsAnchorDeltaNonSelected = _bottomUIPartsAnchorDeltaNonSelected;
			float bottomUIPartsAnchorDelta = _bottomUIPartsAnchorDelta;
			return GetContentAnchorYAnimationTween(_bottomUIPartsRect, isOpen ? (-(isSelected ? bottomUIPartsAnchorDelta : bottomUIPartsAnchorDeltaNonSelected)) : (isSelected ? bottomUIPartsAnchorDelta : bottomUIPartsAnchorDeltaNonSelected), duration);
		}

		private DG.Tweening.Tween GetContentAnchorYAnimationTween(global::UnityEngine.RectTransform rectTransform, float deltaY, float duration)
		{
			return rectTransform.DOAnchorPosY(rectTransform.anchoredPosition.y + deltaY, duration).SetEase(global::DG.Tweening.Ease.OutCubic);
		}

		private void OnCompleteSelectedViewAnimation(bool isOpen)
		{
			paidJewelPriorityUsecheck.enabled = true;
			contentLayoutGroup.enabled = true;
			_selectedViewCanvasGroup.interactable = isOpen;
			_selectedViewCanvasGroup.gameObject.SetActive(isOpen);
		}
	}
}
