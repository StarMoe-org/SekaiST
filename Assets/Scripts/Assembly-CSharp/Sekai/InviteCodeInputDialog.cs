using System;
using CP;
using CP.Extensions;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class InviteCodeInputDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomInputFieldTextMesh customInputField;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh placeHolder;

		private bool isExecutingAPI;

		private int campaignId;

		

		private global::System.Action onCancelFriendInviteConfirm;

		

		private void Initialize(string initText = null)
		{
			Initialize(DialogSize.Manual, true);
			global::Sekai.UI.CustomInputFieldTextMesh customInputFieldTextMesh = customInputField;
			currentState = DialogState.Initialized;
			customInputFieldTextMesh.onEndEdit.RemoveAllListeners();
			customInputField.onEndEdit.AddListener((string text) =>
			{
				positiveButton.enabled = text.Length > 0;
			});
			bool flag = initText.IsNullOrEmpty();
			if (!flag)
			{
				customInputField.text = initText;
			}
			positiveButton.enabled = !flag;
			positiveButton.RemoveAllAndAddListener(OnClickOK);
			negativeButton.RemoveAllAndAddListener(OnClickCancel);
		}

		protected override void OnClickOK()
		{
			global::Sekai.UI.CustomInputFieldTextMesh customInputFieldTextMesh = customInputField;
			if (customInputFieldTextMesh.text.Length < customInputFieldTextMesh.characterLimit)
			{
				ScreenManager.Instance.ShowSubWindowDialog<SubWindowDialog>(WordingManager.Get("MSG_FRIEND_INVITE_ERROR_INPUT_MIN"));
			}
			else if (!isExecutingAPI)
			{
				ExecuteAPI();
			}
		}

		private void ExecuteAPI()
		{
			string text = customInputField.text;
			if (text.Length <= 0)
			{
				text = placeHolder.text;
			}
			isExecutingAPI = true;
			
			
		}

		
	}
}
