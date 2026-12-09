using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;

using UnityEngine;

namespace Sekai
{
	public static class MusicDialogUtility
	{
		public static void ShowLinkOriginDialog(int musicId, global::System.Action onClickCancel = null)
		{
			Common2ButtonDialog common2ButtonDialog = ScreenManager.Instance.Show2ButtonDialog<Common2ButtonDialog>(DialogType.Common2ButtonDialog, "WORD_CONFIRM", "MSG_MUSIC_ORIGIN_CONFIRM", "WORD_MUSIC_ORIGIN_MOVE_OK", "WORD_CANCEL", async () =>
			{
				UnityEngine.Object emptyCommandObject = new UnityEngine.Object();
				MasterMusicOriginal masterMusicOriginal = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicOriginalByMusicId(musicId);
				try
				{
					ScreenManager.Instance.DisableTapScreen(emptyCommandObject);
					await new LinkClickLogService().PostOriginalMusicLinkClickLogAsync(musicId);
				}
				finally
				{
					ScreenManager.Instance.EnableTapScreen(emptyCommandObject);
					global::UnityEngine.Application.OpenURL(masterMusicOriginal.videoLink);
				}
			}, onClickCancel);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ReceiveMusicFromPresentBox(int musicId, global::System.Action onReceived)
		{
			
			
			
			global::System.Collections.Generic.List<global::Sekai.UserResource> list = new global::System.Collections.Generic.List<global::Sekai.UserResource>();
			
			if (list == null)
			{
				throw new global::System.NullReferenceException();
			}
			
			UIUtility.ShowRewardDialog(list.ToArray(), "MSG_RECEIVED_PRESENT_MUSIC", global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUnreadTopics(), onReceived);
		}
	}
}
