using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CP;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsGroupMusicDifficultyClearStatus : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		protected MusicDifficultyClearStatusInfo[] _difficultyClearStatusInfoArray;

		public void Setup(MusicViewDataBase viewData)
		{
			MusicDifficultyClearStatusInfo[] difficultyClearStatusInfoArray = _difficultyClearStatusInfoArray;
			if (difficultyClearStatusInfoArray.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				difficultyClearStatusInfoArray[(nint)num].Setup(viewData);
				if (num2 + 1 >= difficultyClearStatusInfoArray.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void Setup(global::Sekai.UI.MusicSelectCellBase.ViewData viewData)
		{
			MusicDifficultyClearStatusInfo[] difficultyClearStatusInfoArray = _difficultyClearStatusInfoArray;
			if (difficultyClearStatusInfoArray.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				difficultyClearStatusInfoArray[(nint)num].Setup(viewData);
				if (num2 + 1 >= difficultyClearStatusInfoArray.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void Setup(MasterMusicAllModel masterMusicAllModel)
		{
			MusicDifficultyClearStatusInfo[] difficultyClearStatusInfoArray = _difficultyClearStatusInfoArray;
			if (difficultyClearStatusInfoArray.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				MusicDifficultyClearStatusInfo musicDifficultyClearStatusInfo = difficultyClearStatusInfoArray[(nint)num];
				musicDifficultyClearStatusInfo.Setup(masterMusicAllModel, MusicUtility.GetClearStatus(masterMusicAllModel, musicDifficultyClearStatusInfo.MusicDifficulty));
				if (num2 + 1 >= difficultyClearStatusInfoArray.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		

		private static global::System.Collections.Generic.Dictionary<string, global::Sekai.MusicClearStatus> BuildCustomScoreClearStatusDic()
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.MusicClearStatus> dictionary = new global::System.Collections.Generic.Dictionary<string, global::Sekai.MusicClearStatus>();
			
			
			
			return dictionary;
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}
	}
}
