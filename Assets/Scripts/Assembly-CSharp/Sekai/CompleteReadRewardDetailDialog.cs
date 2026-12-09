using System.Linq;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class CompleteReadRewardDetailDialog : CommonPhaseRewardDetailDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _obtaindedStampCountText;

		public void Setup()
		{
			int obtainedStoryMissionCount = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetObtainedStoryMissionCount();
			_obtaindedStampCountText.text = $"{obtainedStoryMissionCount}";
			
			_rankCellPrefab.gameObject.SetActive(value: false);
			SetFocusCell();
		}
	}
}
