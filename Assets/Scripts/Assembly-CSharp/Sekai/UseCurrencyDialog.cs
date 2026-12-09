using System;
using System.Linq;
using Beebyte.Obfuscator;
using CP;
using Sekai.Constants;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class UseCurrencyDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private UIPartsUseResourceAmount uiPartsUseResourceAmount;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.UI.VerticalLayoutGroup contentLayoutGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject paidOptionConent;

		[global::UnityEngine.SerializeField]
		protected UIPartsCheckBox paidJewelPriorityUsecheck;

		[global::UnityEngine.SerializeField]
		protected UIPartsBalloon limitView;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject remainExecutableCountView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh remainExecutableCountText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton specifiedCommercialTransactionLawArticleButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh notEnoughText;

		private global::UnityEngine.Vector2 windowNormalSize;

		private global::UnityEngine.Vector2 windowBigSize;

		private bool validPaidOption;

		private bool paidJewelPriorityUsecheckBackup;

		

		

		

		private ApplicationLocalSettings _settings;

		public bool IsExecutable { get; protected internal set; }

		public bool IsEnoughCost { get; private set; }

		public bool IsPriorityPaidJewelGacha { get; private set; }

		

		protected ApplicationLocalSettings LocalSettings
		{
			get
			{
				ApplicationLocalSettings applicationLocalSettings = _settings;
				if (applicationLocalSettings == null)
				{
					applicationLocalSettings = (_settings = ApplicationLocalSettings.LoadFromStorage());
				}
				return applicationLocalSettings;
			}
		}

		

		

		

		private void SetupExecutable(int cost, int current, string resourceName, global::Sekai.Constants.ResourceType resourceType)
		{
			IsEnoughCost = current >= cost;
			notEnoughText.text = string.Format(WordingManager.Get("MSG_GACHA_SHORT_RESOURCE"), resourceName);
			notEnoughText.gameObject.SetActive(!IsEnoughCost);
			if (!IsEnoughCost)
			{
				global::UnityEngine.GameObject gameObject = positiveButton.gameObject;
				if (resourceType == global::Sekai.Constants.ResourceType.gacha_ticket)
				{
					gameObject.SetActive(value: false);
					global::UnityEngine.Transform transform = negativeButton.transform;
					global::UnityEngine.Vector3 localPosition = negativeButton.transform.localPosition;
					transform.localPosition = new global::UnityEngine.Vector3
					{
						y = localPosition.y
					};
				}
				else
				{
					gameObject.SetActive(value: true);
					positiveButton.GetComponent<global::Sekai.UI.UIPartsCommonButton>().SetImage(global::Sekai.UI.UIPartsCommonButton.DisplayTypeEnum.Normal);
					positiveButtonLabelMesh.SetWordingKey("WORD_COLORFUL_PASS_OK");
				}
			}
		}

		

		

		

		private void SetupPaidOption(int masterGachaId)
		{
			paidOptionConent.SetActive(validPaidOption);
			paidJewelPriorityUsecheck.OnCheckValueChanged = OnClickCheckBox;
			global::UnityEngine.RectOffset padding;
			int top;
			if (validPaidOption)
			{
				paidJewelPriorityUsecheck.Check = LocalSettings.IsPriorityPaidJewelGacha(masterGachaId);
				bool check = paidJewelPriorityUsecheck.Check;
				global::UnityEngine.UI.VerticalLayoutGroup verticalLayoutGroup = contentLayoutGroup;
				paidJewelPriorityUsecheckBackup = check;
				padding = verticalLayoutGroup.padding;
				top = -80;
			}
			else
			{
				padding = contentLayoutGroup.padding;
				top = -16;
			}
			padding.top = top;
		}

		protected override void OnClickOK()
		{
			if (validPaidOption)
			{
				{
					bool check = paidJewelPriorityUsecheck.Check;
					bool flag = paidJewelPriorityUsecheckBackup;
					IsPriorityPaidJewelGacha = check;
					if (flag != check)
					{
						ApplicationLocalSettings localSettings = LocalSettings;
						
						
						ApplicationLocalSettings.SaveToStorage(LocalSettings);
					}
				}
			}
			else
			{
				IsPriorityPaidJewelGacha = false;
			}
			base.OnClickOK();
		}

		public virtual void OnClickCheckBox(bool useJewel)
		{
			
			
			
			IsExecutable = IsEnoughCost;
		}

		

		[global::Beebyte.Obfuscator.SkipAttribute]
		private void OnClickSpecifiedCommercialTransactionLawArticle12()
		{
			
		}

		protected virtual void SetBalloon()
		{
			limitView.Enable = false;
			
			
			
			
		}

		public UseCurrencyDialog()
		{
			windowNormalSize.x = 1120f;
			windowNormalSize.y = 700f;
			windowBigSize.x = 1120f;
			windowBigSize.y = 820f;
		}
	}
}
