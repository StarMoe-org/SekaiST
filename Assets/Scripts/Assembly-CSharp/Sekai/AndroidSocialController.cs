using System;
using System.Collections;
using System.Collections.Generic;
using CP;
using Cysharp.Threading.Tasks;




using UnityEngine;

namespace Sekai
{
	public class AndroidSocialController : global::CP.SocialController
	{
		public struct GooglePlayGamesSignature
		{
			public string AuthCode { get; set; }

			public string Sub { get; set; }
		}

		private GooglePlayGamesSignature gpgsSignature;

		public override void Initialize()
		{
			base.Initialize();
			gpgsSignature = default;
			
			
			
			
			
			
		}

		public override void GetSignature(global::System.Action<bool> onFinished)
		{
			GetAuthCodeAsync().Forget();
			async global::Cysharp.Threading.Tasks.UniTask GetAuthCodeAsync()
			{
				try
				{
					
					global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "GPGS GetSignature::Success");
					AndroidSocialController androidSocialController = this;
					
					
					onFinished?.Invoke(obj: true);
				}
				catch (global::System.Exception)
				{
					global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "GPGS GetSignature::Failed");
					onFinished?.Invoke(obj: false);
				}
			}
		}

		public override void Login(global::System.Action<bool> onFinished)
		{
			CurrentLoginStatus = global::CP.SocialController.LoginStatus.Login;
			LoginAsync().Forget();
			async global::Cysharp.Threading.Tasks.UniTask LoginAsync()
			{
				try
				{
					
					global::Cysharp.Threading.Tasks.UniTaskCompletionSource<bool> tcs = new global::Cysharp.Threading.Tasks.UniTaskCompletionSource<bool>();
					GetSignature((bool success) =>
					{
						tcs.TrySetResult(success);
					});
					if (!(await tcs.Task))
					{
						throw new global::System.Exception("Google Play Games Auth Failed");
					}
					global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "GPGS Authenticate::Success");
					
					
					AndroidSocialController androidSocialController = this;
					string authCode = ((GooglePlayGamesSignature)androidSocialController.gpgsSignature).AuthCode;
					androidSocialController.CurrentLoginStatus = global::CP.SocialController.LoginStatus.GetSignature;
					string text = await androidSocialController.GetSub(authCode);
					gpgsSignature.Sub = text;
					PlatformCredentialId = text;
					CurrentLoginStatus = global::CP.SocialController.LoginStatus.Complete;
					onFinished?.Invoke(obj: true);
				}
				catch (global::System.Exception arg)
				{
					global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, $"GPGS Authenticate::Failed error: {arg}");
					AndroidSocialController androidSocialController2 = this;
					androidSocialController2.CurrentLoginStatus = global::CP.SocialController.LoginStatus.Failed;
					androidSocialController2.SocialId = string.Empty;
					onFinished?.Invoke(obj: false);
				}
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask<string> GetSub(string authCode)
		{
			global::Cysharp.Threading.Tasks.UniTaskCompletionSource<string> tcs = new global::Cysharp.Threading.Tasks.UniTaskCompletionSource<string>();
			
			
			string text = await tcs.Task;
			bool flag = string.IsNullOrEmpty(text);
			if (flag)
			{
				throw new global::System.Exception("GetSub API failed!!");
			}
			return (!flag) ? text : null;
			
		}

		public override void Logout(global::System.Action<bool> onFinished)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SocialManager>.Instance.StartCoroutine(LogoutCore(onFinished));
		}

		private global::System.Collections.IEnumerator LogoutCore(global::System.Action<bool> onFinished)
		{
			CurrentLoginStatus = global::CP.SocialController.LoginStatus.Logout;
			yield return new global::UnityEngine.WaitForSecondsRealtime(2f);
			CurrentLoginStatus = global::CP.SocialController.LoginStatus.None;
			onFinished?.Invoke(obj: true);
		}

		public override string GetInheritVerifyToken()
		{
			global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "Application.identifier:{0}", global::UnityEngine.Application.identifier);
			string text;
			if (IsLoginCompleted)
			{
				global::System.Collections.Generic.Dictionary<string, object> dictionary = new global::System.Collections.Generic.Dictionary<string, object>();
				dictionary.Add("authCode", ((GooglePlayGamesSignature)gpgsSignature).AuthCode);
				dictionary.Add("sub", ((GooglePlayGamesSignature)gpgsSignature).Sub);
				
				object[] array = new object[1];
				{
					
					global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "InheritVerifyToken:{0}", array);
				}
			}
			else
			{
				text = string.Empty;
			}
			
		 return default; }
	}
}
