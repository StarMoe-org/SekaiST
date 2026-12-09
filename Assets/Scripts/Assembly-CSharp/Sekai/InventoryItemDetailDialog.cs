using System;
using System.Collections.Generic;
using CP;
using Cysharp.Threading.Tasks;

using Sekai.ApiData;
using Sekai.Constants;
using Sekai.Extensions;


using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class InventoryItemDetailDialog : Common2ButtonDialog
	{
		private const int USABLE_PADDING_BOTTOM = 150;

		private const float USABLE_SPACING = -30f;

		[global::UnityEngine.SerializeField]
		private UIPartsIcon icon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh descriptionText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh itemNameText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject areaItemNameRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh areaItemNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh areaItemLevelText;

		[global::UnityEngine.SerializeField]
		private DialogSetting _dialogSetting;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.VerticalLayoutGroup _layoutGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsSelectCost _selectCost;

		private bool _isUsableItem;

		public int SelectedCost => _selectCost.SliderValue;

		protected override void OnCloseExternal()
		{
			base.OnCloseExternal();
			Close();
		}

		

		

		public void SetupAreaItem(int id)
		{
			MasterAreaItem masterAreaItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAreaItem(id);
			UserResource userResource = new UserResource(masterAreaItem.id, global::Sekai.Constants.ResourceType.area_item, 1, 1);
			global::System.Collections.Generic.List<global::Sekai.MasterAreaItemLevel> list = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.AreaItemEffectList.FindAll((MasterAreaItemLevel x) => x.areaItemId == id);
			if (list.Count != 0)
			{
				string value = AreaItemUtility.CombineAreaItemSentence(list);
				icon.Setup(userResource, UIPartsIcon.IconSetting.InventoryAreaItemSetting);
				descriptionText.SetText(value);
				MasterAreaItemLevel masterAreaItemLevel = list[0];
				global::Sekai.UI.CustomTextMesh customTextMesh = itemNameText;
				int level = masterAreaItemLevel.level;
				customTextMesh.gameObject.SetActive(value: false);
				areaItemNameRoot.SetActive(value: true);
				areaItemNameText.SetText(masterAreaItem.name);
				global::Sekai.UI.CustomTextMesh customTextMesh2 = areaItemLevelText;
				object[] array = new object[1];
				object obj = level;
				if (obj != null)
				{
					array[0] = obj;
					customTextMesh2.SetWordingText("FORMAT_LEVEL", array);
					
				}
				else
				{
					array[0] = obj;
					customTextMesh2.SetWordingText("FORMAT_LEVEL", array);
					
				}
			}
			else
			{
				object[] array2 = new object[1];
				object obj2 = id;
				if (obj2 != null)
				{
					array2[0] = obj2;
					global::CP.LogUtility.LogError("設置済みエリアアイテムの効果行がありません。 areaItemId.{0}", array2);
					Close();
				}
				else
				{
					array2[0] = obj2;
					global::CP.LogUtility.LogError("設置済みエリアアイテムの効果行がありません。 areaItemId.{0}", array2);
					Close();
				}
			}
		}

		private void SetupUsableItem(bool isUsableItem, int max)
		{
			if (isUsableItem)
			{
				_dialogSetting.SetSize(DialogSize.Large);
				negativeButtonLabelMesh.SetWordingText("WORD_CANCEL");
				_selectCost.SetActive(active: true);
				_selectCost.Setup(new global::Sekai.UI.UIPartsSelectCost.ViewData(0, 0, max, UpdateView));
				UpdateView(_selectCost.SliderValue);
			}
		}

		private void UpdateView(int slideValue)
		{
			positiveButton.enabled = slideValue > 0;
		}

		

		

		private async global::Cysharp.Threading.Tasks.UniTask OpenInventoryPamphletDetail(string assetBundleName)
		{
			ScreenManager.Instance.DisableTapScreen(this);
			
			bool finishedDownload = false;
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DownloadAssetBundle(assetBundleName, showDLIndicator: true, (AssetManager.BundleElement bundleElement) =>
			{
				finishedDownload = true;
			});
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => finishedDownload);
			
			
			
		}

		

		
	}
}
