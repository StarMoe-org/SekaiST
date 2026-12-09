using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class ShowStampCardLayerButton : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _uiTextureLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject badge;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject inSessionIcon;

		[global::UnityEngine.SerializeField]
		private TweenRotation inSessionIconTweenRotation;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject newIcon;

		[global::UnityEngine.SerializeField]
		private TweenRotation newIconTweenRotation;

		private AssetBundleLoader buttonIconAssetBundleLoader;

		private AssetBundleLoader assetBundleLoader;

		

		public void Setup(global::System.Action callBack)
		{
			{
				
				
				
				
				button.gameObject.SetActive(value: false);
				
				button.onClick.RemoveAllListeners();
				button.onClick.AddListener(() =>
				{
					callBack();
					ShowStampMissionScreen();
				});
				UpdateAccessoryView();
				LoadButtonIconAsync(OnLoadButtonIconFinished, this.GetCancellationTokenOnDestroy()).Forget();
			}
		}

		private void OnLoadButtonIconFinished()
		{
			button.gameObject.SetActive(value: true);
		}

		private void UpdateAccessoryView()
		{
			bool hasReceiveReward = HasReceiveReward();
			ShowAttentionBadgeIfNeeded(hasReceiveReward);
			ShowStampMissionIcon(hasReceiveReward);
		}

		private async global::Cysharp.Threading.Tasks.UniTaskVoid LoadButtonIconAsync(global::System.Action onLoadFinished, global::System.Threading.CancellationToken cancellationToken)
		{
			string stampMissionButtonIconBundleName = AssetBundleNames.GetStampMissionButtonIconBundleName();
			
			
			if (_uiTextureLoader.RawImage == null)
			{
				
				return;
			}
			_uiTextureLoader.RawImage.SetNativeSize();
			onLoadFinished?.Invoke();
		}

		private void ShowStampMissionScreen()
		{
			if (global::UnityEngine.Application.internetReachability != global::UnityEngine.NetworkReachability.NotReachable)
			{
				
				{
					Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_NOTICE", "MSG_STAMP_MISSION_EVENT_END", "WORD_OK", () =>
					{
						
						global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.OutGame);
					});
				}
			}
			else
			{
				ShowNetworkErrorDialog();
			}
		}

		private async void OnDownloadFinished(AssetBundleManager.DownloadInfo info)
		{
			if (info.ResultCode == AssetBundleManager.DownloadResultCode.Success)
			{
				
				
				await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => assetBundleLoader == null);
				ScreenManager.Instance.ReleaseNetworkIndicatorScreen(this);
				ScreenManager.Instance.EnableTapScreen(this);
				ShowStampMissionLayer();
			}
		}

		private void ShowNetworkErrorDialog()
		{
			Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_API_ERROR", "MSG_STAMP_MISSION_INTERNET_NOT_REACHABLE", "WORD_CLOSE", null);
		}

		private void ShowStampMissionLayer()
		{
			if (ScreenManager.Instance.BootArgObject != null)
			{
				ScreenManager.Instance.BootArgObject = null;
			}
			ScreenManager.Instance.PushUIScreen(MenuScreenType.StampMission);
			
		}

		private void OnDownloadError(AssetBundleManager.DownloadInfo info)
		{
			UIUtility.ShowDownloadErrorDialog(info, () =>
			{
			});
		}

		private void ShowAttentionBadgeIfNeeded(bool hasReceiveReward)
		{
			badge.gameObject.SetActive(hasReceiveReward);
		}

		private void ShowStampMissionIcon(bool hasReceiveReward)
		{
			bool flag = IsClearAllMission();
			bool flag2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.IsStampMissionProgressInSession();
			ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
			
			global::UnityEngine.GameObject gameObject = newIcon;
			if (gameObject is null)
			{
				throw new global::System.NullReferenceException();
			}
			
			global::UnityEngine.GameObject gameObject2 = inSessionIcon;
			if (gameObject2 is null)
			{
				throw new global::System.NullReferenceException();
			}
			
			if (flag2 && !(flag || hasReceiveReward))
			{
				{
					newIconTweenRotation.Restart();
				}
			}
		}

		private bool IsClearAllMission()
		{
			
			
			
			
			return true;
		}

		private bool HasReceiveReward()
		{
			
			bool result;
			{
				result = false;
			}
			return result;
		}
	}
}
