using CP;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai
{
	public class SelectedCardUseResourceConfirmDialog : SelectedUseResourceConfirmDialogBase
	{
		

		protected override bool GetIsReachSelectedBonusWithoutPaidOption()
		{
			
		 return default; }

		protected override bool GetIsSelected()
		{
			
		 return default; }

		protected override bool GetEnableExecuteGachaBehavior(bool useJewel)
		{
			
			
		 return default; }

		protected override string GetAppealText(int gachaBonusBorderPoint)
		{
			object[] array = new object[1];
			object obj = gachaBonusBorderPoint;
			if (obj != null)
			{
				array[0] = obj;
				return WordingManager.GetFormat("MSG_RECOLLECTION_APPEAL_SELECT_CARD", array);
			}
			array[0] = obj;
			return WordingManager.GetFormat("MSG_RECOLLECTION_APPEAL_SELECT_CARD", array);
		}

		

		protected override void SetupSelectedThumbnail()
		{
			
			
			
			
			
		}
	}
}
