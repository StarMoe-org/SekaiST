using System;
using CP;
using Sekai.Constants;

using Sekai.UI.Dialog;

namespace Sekai.Utility
{
	public static class UseResourceUtility
	{
		public static string GetCostResourceName(Sekai.Constants.ResourceType costResourceType)
		{
			return global::Sekai.WordingManager.Get((costResourceType != Sekai.Constants.ResourceType.virtual_coin) ? "WORD_BOOST_RECOVER_METHOD_JEWEL" : "WORD_VIRTUAL_COIN");
		}

		

		

		

		

		

		public static void ShowDialog(string message, string positiveButtonText, int costResourceQuantity, Sekai.Constants.ResourceType costResourceType, int costResourceId, long endAt, global::System.Action onClickOk)
		{
			string cancelButtonLabel = global::Sekai.WordingManager.Get("WORD_CANCEL");
			int num;
			int? num2;
			global::System.Action onInsufficientAction;
			if ((uint)(costResourceType + -6) < 2u)
			{
				num = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.chargedCurrency.Total;
				int paid = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.chargedCurrency.paid;
				num2 = null;
				num2 = paid;
				onInsufficientAction = () =>
				{
					global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.CrystalShop);
				};
			}
			else
			{
				if (costResourceType == Sekai.Constants.ResourceType.virtual_coin)
				{
					num = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.virtualCoin;
					if (num < costResourceQuantity)
					{
						cancelButtonLabel = global::Sekai.WordingManager.Get("WORD_CLOSE");
					}
				}
				else
				{
					global::CP.LogUtility.LogError($"{costResourceType}は未対応のタイプです。");
					num = 0;
				}
				onInsufficientAction = null;
				num2 = null;
			}
			global::Sekai.UI.Dialog.CollectionUseResourceConfirmDialog.ViewData viewData = new global::Sekai.UI.Dialog.CollectionUseResourceConfirmDialog.ViewData(insufficientWarningMessage: string.Format(arg0: GetCostResourceName(costResourceType), format: global::Sekai.WordingManager.Get("MSG_NOT_ENOUGH_RESOURCE")), bodyMessage: message, cancelButtonLabel: cancelButtonLabel, okButtonLabel: positiveButtonText, inSufficientOkButtonLabel: global::Sekai.WordingManager.Get("WORD_CRYSTAL_SHOP"), needCostAmount: costResourceQuantity, costPossessionAmount: num, paidCostPossessionAmount: num2, costResourceType: costResourceType, costResourceId: costResourceId, endAt: endAt, onConfirmUseAction: onClickOk, onInsufficientAction: onInsufficientAction);
			global::Sekai.UI.Dialog.CollectionUseResourceConfirmDialog collectionUseResourceConfirmDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.UI.Dialog.CollectionUseResourceConfirmDialog>(global::Sekai.DialogType.CollectionUseResourceConfirmDialog, null, null);
			collectionUseResourceConfirmDialog.Setup(viewData);
			global::Sekai.UserGamedata userGamedata = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata;
			if (userGamedata == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (costResourceType == Sekai.Constants.ResourceType.virtual_coin && userGamedata.virtualCoin < costResourceQuantity)
			{
				collectionUseResourceConfirmDialog.DisablePositiveButton();
			}
		}
	}
}
