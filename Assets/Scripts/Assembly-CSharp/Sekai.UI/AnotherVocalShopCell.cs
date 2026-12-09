using System;
using System.Collections.Generic;
using CP;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.UI
{
	public class AnotherVocalShopCell : ListViewItem
	{
		[global::UnityEngine.SerializeField]
		private MusicShopCellView cellView;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform charaIconRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject charaIconPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject plusIcon;

		[global::UnityEngine.SerializeField]
		private CustomButton lockButton;

		[global::UnityEngine.SerializeField]
		private UIPartsReleaseConditionsBalloon transitionBalloon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsMVIconGroup mvIconGroup;

		

		private bool isBalloonHidden;

		

		public global::UnityEngine.Texture2D ImageTexture => cellView.ImageTexture;

		public global::System.Action<global::Sekai.UI.AnotherVocalShopCell> OnPurchase { get; set; }

		private void Awake()
		{
			cellView.Button.RemoveAllAndAddListener(OnClickCell);
			CustomButton button = cellView.Button;
			button.EnableLongPress = true;
			button.OnLongPressEvent = null;
			CustomButton button2 = cellView.Button;
			global::System.Delegate obj = global::System.Delegate.Combine(button2.OnLongPressEvent, new global::System.Action(OnLongClickCell));
			if (obj is not null)
			{
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
				button2.OnLongPressEvent = obj as global::System.Action;
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				button2.OnLongPressEvent = null;
			}
			lockButton.RemoveAllAndAddListener(OnClickLock);
		}

		

		private void OnClickCell()
		{
			
		}

		private void OnLongClickCell()
		{
			
		}

		private void OnClickLock()
		{
			
			
		}

		private void OnClickDetailOK()
		{
			global::CP.SystemUtility.SafeCallback(OnPurchase, this);
		}

		private void Update()
		{
			UIPartsReleaseConditionsBalloon uIPartsReleaseConditionsBalloon = transitionBalloon;
			lockButton.enabled = uIPartsReleaseConditionsBalloon.transform.position.y < 0.6f && transitionBalloon.transform.position.y > -0.8f;
			if (lockButton.enabled)
			{
				isBalloonHidden = false;
			}
			else if (!isBalloonHidden)
			{
				UIPartsReleaseConditionsBalloon uIPartsReleaseConditionsBalloon2 = transitionBalloon;
				isBalloonHidden = true;
				uIPartsReleaseConditionsBalloon2.Hide();
			}
		}
	}
}
