using System.Collections.Generic;
using System.Linq;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Dialog
{
	public class ChangeFreeLiveMusicScoreSubWindowDialog : global::Sekai.SubWindowDialog
	{
		private const int OFFICIAL_CELL_INDEX = -1;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.ListView _listView;

		

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _emptyOfficialMusicScoreView;

		

		private int _selectIndex;

		private string _defaultScoreId = string.Empty;

		public string SelectMusicScoreId
		{
			get
			{
				int selectIndex = _selectIndex;
				if (selectIndex != -1)
				{
					
				}
				return string.Empty;
			}
		}

		

		private void OnInstantiate(global::Sekai.UI.ListViewItem item)
		{
			
			{
				
			}
		}

		

		

		private void OnCellSelectedOff(global::Sekai.UI.ListViewItem item, int _)
		{
			
		}

		private void OnCreateCell(global::Sekai.UI.ListViewItem item, int index)
		{
			
			
			
		}
	}
}
