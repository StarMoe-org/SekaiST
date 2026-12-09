using System;
using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class AnotherVocalPurchaseConfirmDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage itemImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh itemNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh artistNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh vocalText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform costThumbnailRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject resetTargetContent;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup toggle;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject[] pages;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh composer;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh lyricist;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh arranger;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject costPrefab;

		private string soundBundleName = string.Empty;

		private string soundFileName = string.Empty;

		private global::Sekai.UI.UITextureLoader texLoader;

		

		private MasterMusicAllModel musicAllData;

		

		private void OnChangeTab(int tabIndex)
		{
			if (pages.Count() < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				pages[(nint)num].SetActive(tabIndex == num2);
				if (num2 + 1 >= pages.Count())
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void OnFinishedLoadBGM(bool isSuccess)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PushBGM(soundFileName);
		}

		private void UpdateItemInfo()
		{
			
			global::Sekai.UI.CustomTextMesh customTextMesh = itemNameText;
			string value;
			{
				value = string.Empty;
			}
			
			if (string.IsNullOrEmpty(itemNameText.text))
			{
				global::UnityEngine.Debug.Log("data not found");
				return;
			}
			
			global::Sekai.UI.CustomTextMesh customTextMesh2 = artistNameText;
			string text;
			{
				text = string.Empty;
			}
			customTextMesh2.SetText(text);
			
			string value2 = string.Empty;
			
			vocalText.SetText(value2);
		}

		

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Close()
		{
			base.Close();
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.UnloadSoundBundle(soundBundleName, 0.25f);
			uint num = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PopBGM();
			OutGameController.Instance.SetupBeatSync();
		}

		protected override void OnClickOK()
		{
			
			
			
		}
	}
}
