using System;
using System.Collections;
using CP;
using UnityEngine;

namespace Sekai.Live2D
{
	public class Live2DMotionLoader : Live2DLoaderBase
	{
		public Live2DBuildMotionData BuildData { get; private set; }

		public Live2DBuildMotion[] Motions
		{
			get
			{
				if (BuildData == null)
				{
					return null;
				}
				return BuildData.Motions;
			}
		}

		public Live2DBuildMotion[] Facials
		{
			get
			{
				if (BuildData == null)
				{
					return null;
				}
				return BuildData.Facials;
			}
		}

		public Live2DBuildMotion[] Arms
		{
			get
			{
				if (BuildData == null)
				{
					return null;
				}
				return BuildData.Arms;
			}
		}

		public Live2DBuildMotion[] Poses
		{
			get
			{
				if (BuildData == null)
				{
					return null;
				}
				return BuildData.Poses;
			}
		}

		public Live2DMotionLoader(string keyCode)
			: base(keyCode)
		{
		}

		public void LoadResource(string resourcePath)
		{
			Status = Live2DLoaderStatus.Loading;
			try
			{
				BuildData = global::UnityEngine.Resources.Load<Live2DBuildMotionData>(resourcePath);
				if (BuildData == null)
				{
					Status = Live2DLoaderStatus.Error;
					global::CP.LogUtility.LogError("Load Live2DBuildMotionData Error:{0}", resourcePath);
					return;
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return;
			}
			Status = Live2DLoaderStatus.Success;
		}

		public global::System.Collections.IEnumerator LoadResourceAsync(string resourcePath)
		{
			Status = Live2DLoaderStatus.Loading;
			global::UnityEngine.ResourceRequest resourceRequest = global::UnityEngine.Resources.LoadAsync<Live2DBuildMotionData>(resourcePath);
			yield return resourceRequest;
			UnityEngine.Object asset = resourceRequest.asset;
			if (this == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (asset is not null)
			{
				bool flag = asset is Live2DBuildMotionData;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
			}
			BuildData = asset as Live2DBuildMotionData;
			if (BuildData == null)
			{
				Status = Live2DLoaderStatus.Error;
				global::CP.LogUtility.LogError("Load Live2DBuildMotionData Error:{0}", resourcePath);
			}
			else
			{
				Status = Live2DLoaderStatus.Success;
			}
		}

		public void LoadAssetBundle(string assetBundleName)
		{
			Status = Live2DLoaderStatus.Loading;
			try
			{
				base.assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(assetBundleName);
				global::Sekai.AssetBundleLoader assetBundleLoader = base.assetBundleLoader;
				if (assetBundleLoader == null)
				{
					global::CP.LogUtility.LogError("LoadAssetBundle Error:{0}", assetBundleName);
					return;
				}
				BuildData = assetBundleLoader.LoadResource<Live2DBuildMotionData>("BuildMotionData.asset");
				if (BuildData == null)
				{
					Status = Live2DLoaderStatus.Error;
					global::CP.LogUtility.LogError("LoadAssetBundle Live2DBuildMotionData Error:{0}", assetBundleName);
					return;
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return;
			}
			Status = Live2DLoaderStatus.Success;
		}

		public global::System.Collections.IEnumerator LoadAssetBundleAsync(string assetBundleName)
		{
			Live2DManager instance = Live2DManager.Instance;
			Status = Live2DLoaderStatus.Loading;
			base.assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(assetBundleName, null);
			yield return instance.StartCoroutine(base.assetBundleLoader.WaitForLoadedAssetBundle());
			global::Sekai.AssetBundleLoader assetBundleLoader = base.assetBundleLoader;
			Live2DLoaderStatus status;
			object[] array;
			string formatMessage;
			if (assetBundleLoader != null)
			{
				BuildData = assetBundleLoader.LoadResource<Live2DBuildMotionData>("BuildMotionData.asset");
				if (!(BuildData == null))
				{
					Live2DBuildMotionData live2DBuildMotionData = BuildData;
					Live2DBuildMotion[] motions = live2DBuildMotionData.Motions;
					if (motions != null)
					{
						int num = 0;
						long num2 = 0L;
						while (num < motions.Length)
						{
							if (motions[(nint)num2].Clip == null)
							{
								Live2DBuildMotion live2DBuildMotion = BuildData.Motions[(nint)num2];
								string clipAssetName = live2DBuildMotion.ClipAssetName;
								live2DBuildMotion.Clip = base.assetBundleLoader.LoadResource<global::UnityEngine.AnimationClip>(clipAssetName + ".anim");
							}
							live2DBuildMotionData = BuildData;
							motions = live2DBuildMotionData.Motions;
							num2 = (uint)(num + 1);
							num++;
						}
					}
					Live2DBuildMotion[] facials = live2DBuildMotionData.Facials;
					if (facials != null)
					{
						int num3 = 0;
						long num4 = 0L;
						while (num3 < facials.Length)
						{
							if (facials[(nint)num4].Clip == null)
							{
								Live2DBuildMotion live2DBuildMotion2 = BuildData.Facials[(nint)num4];
								string clipAssetName2 = live2DBuildMotion2.ClipAssetName;
								live2DBuildMotion2.Clip = base.assetBundleLoader.LoadResource<global::UnityEngine.AnimationClip>(clipAssetName2 + ".anim");
							}
							live2DBuildMotionData = BuildData;
							facials = live2DBuildMotionData.Facials;
							num4 = (uint)(num3 + 1);
							num3++;
						}
					}
					if (!(live2DBuildMotionData == null))
					{
						status = Live2DLoaderStatus.Success;
						goto IL_072c;
					}
					Status = Live2DLoaderStatus.Error;
					global::CP.LogUtility.LogError("LoadAssetBundleAsync Live2DBuildMotionData Error:{0}", assetBundleName);
					yield break;
				}
				array = new object[1];
				if (assetBundleName != null && !(assetBundleName is object))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array[0] = assetBundleName;
				formatMessage = "BuildMotionData null:{0}";
			}
			else
			{
				array = new object[1];
				if (assetBundleName != null && !(assetBundleName is object))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array[0] = assetBundleName;
				formatMessage = "LoadAssetBundleAsync Error:{0}";
			}
			global::CP.LogUtility.LogError(formatMessage, array);
			status = Live2DLoaderStatus.Error;
			IL_072c:
			Status = status;
			yield break;
			throw new global::System.ArrayTypeMismatchException();
		}

		public void LoadAssetBundleSimple(string assetBundleName)
		{
			Status = Live2DLoaderStatus.Loading;
			try
			{
				assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(assetBundleName);
				if (assetBundleLoader == null)
				{
					object[] array = new object[1];
					if (assetBundleName != null)
					{
						array[0] = assetBundleName;
						global::CP.LogUtility.LogError("LoadAssetBundle Error:{0}", array);
					}
					else
					{
						array[0] = assetBundleName;
						global::CP.LogUtility.LogError("LoadAssetBundle Error:{0}", array);
					}
					return;
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return;
			}
			Status = Live2DLoaderStatus.Success;
		}

		public global::System.Collections.IEnumerator LoadAssetBundleSimpleAsync(string assetBundleName)
		{
			Live2DManager instance = Live2DManager.Instance;
			Status = Live2DLoaderStatus.Loading;
			assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(assetBundleName, null);
			yield return instance.StartCoroutine(assetBundleLoader.WaitForLoadedAssetBundle());
			Live2DLoaderStatus status;
			if (assetBundleLoader != null)
			{
				status = Live2DLoaderStatus.Success;
			}
			else
			{
				global::CP.LogUtility.LogError("LoadAssetBundleAsync Error:{0}", assetBundleName);
				status = Live2DLoaderStatus.Error;
			}
			Status = status;
		}

		public void Destroy()
		{
			if (assetBundleLoader != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate(assetBundleLoader.BundleName, unloadLoadedAssets: true);
				assetBundleLoader = null;
				BuildData = null;
				return;
			}
			if (!(BuildData != null))
			{
				BuildData = null;
				return;
			}
			Live2DBuildMotion[] motions = BuildData.Motions;
			if (motions.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					Unload(motions[(nint)num].Clip);
					if (num2 + 1 >= motions.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			Live2DBuildMotion[] facials = BuildData.Facials;
			if (facials.Length >= 1)
			{
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					Unload(facials[(nint)num3].Clip);
					if (num4 + 1 >= facials.Length)
					{
						break;
					}
					num3 = (uint)(num4 + 1);
					num4++;
				}
			}
			Live2DBuildMotion[] poses = BuildData.Poses;
			if (poses.Length < 1)
			{
				BuildData = null;
				return;
			}
			long num5 = 0L;
			int num6 = 0;
			while (true)
			{
				Unload(poses[(nint)num5].Clip);
				if (num6 + 1 >= poses.Length)
				{
					break;
				}
				num5 = (uint)(num6 + 1);
				num6++;
			}
			BuildData = null;
		}
	}
}
