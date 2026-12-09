using System;
using JetBrains.Annotations;


using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UserProfileView : global::UnityEngine.MonoBehaviour
	{
		public enum ViewType
		{
			Self,
			Other
		}

		public enum Page
		{
			UserInfo,
			GameData
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject root;

		

		

		

		

		

		

		

		

		

		

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton leftArrow;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton rightArrow;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject[] pages;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage[] carousels;

		

		public Page SelectPage { get; set; }

		

		

		public global::UnityEngine.GameObject Root => root;

		public void SetChangedPlayerNameAction(global::System.Action<string> action)
		{
			
		}

		

		

		public void Release()
		{
			
			
		}

		private void UpdatePageView(Page page)
		{
			SelectPage = page;
			UpdateCarousel(page);
			pages[0].SetActive(page == Page.UserInfo);
			pages[1].SetActive(page == Page.GameData);
			rightArrow.gameObject.SetActive(page == Page.UserInfo);
			leftArrow.gameObject.SetActive(page == Page.GameData);
		}

		private void UpdateCarousel(Page page)
		{
			if (carousels.Count() < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				carousels[(nint)num].SpriteName = ((page != (Page)num2) ? "carousel_h16_dbl" : "carousel_h16_pk");
				if (num2 + 1 >= carousels.Count())
				{
					break;
				}
				num++;
				num2++;
			}
		}
	}
}
