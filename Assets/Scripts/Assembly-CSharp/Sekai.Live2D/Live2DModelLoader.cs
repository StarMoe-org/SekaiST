using System;
using System.Collections;
using System.IO;
using System.Runtime.CompilerServices;
using CP;
using UnityEngine;

namespace Sekai.Live2D
{
	public class Live2DModelLoader : Live2DLoaderBase
	{
		public Live2DBuildModelData BuildData { get; private set; }

		public global::UnityEngine.TextAsset Moc3Asset { get; private set; }

		public global::UnityEngine.TextAsset PhysicsAsset { get; private set; }

		public global::UnityEngine.TextAsset UserDataAsset { get; private set; }

		public global::UnityEngine.Texture2D[] Textures { get; private set; }

		public Live2DModelLoader(string keyCode)
			: base(keyCode)
		{
		}

		public void LoadResource(string resourcePath)
		{
			Status = Live2DLoaderStatus.Loading;
			try
			{
				BuildData = global::UnityEngine.Resources.Load<Live2DBuildModelData>(resourcePath);
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::System.IO.Path).TypeHandle);
				string text = global::System.IO.Path.GetDirectoryName(resourcePath) + "/";
				string text2 = text + global::System.IO.Path.GetFileNameWithoutExtension(BuildData.Moc3FileName);
				Moc3Asset = global::UnityEngine.Resources.Load<global::UnityEngine.TextAsset>(text2);
				PhysicsAsset = null;
				UserDataAsset = null;
				Textures = null;
				if (Moc3Asset == null)
				{
					Status = Live2DLoaderStatus.Error;
					global::CP.LogUtility.LogError("LoadModel Error:{0}", text2);
					return;
				}
				Live2DBuildModelData live2DBuildModelData = BuildData;
				string[] textureNames = live2DBuildModelData.TextureNames;
				if (textureNames != null)
				{
					Textures = new global::UnityEngine.Texture2D[textureNames.Length];
					live2DBuildModelData = BuildData;
					long num = 0L;
					while (true)
					{
						string[] textureNames2 = live2DBuildModelData.TextureNames;
						if (num >= textureNames2.Length)
						{
							break;
						}
						string path = textureNames2[(nint)num];
						global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::System.IO.Path).TypeHandle);
						string text3 = text + global::System.IO.Path.GetDirectoryName(path) + "/" + global::System.IO.Path.GetFileNameWithoutExtension(BuildData.TextureNames[(nint)num]);
						Textures[(nint)num] = global::UnityEngine.Resources.Load<global::UnityEngine.Texture2D>(text3);
						if (Textures[(nint)num] == null)
						{
							global::CP.LogUtility.LogError("LoadTexture Error:{0}", text3);
						}
						live2DBuildModelData = BuildData;
						num++;
					}
				}
				if (!string.IsNullOrEmpty(live2DBuildModelData.PhysicsFileName))
				{
					string physicsFileName = BuildData.PhysicsFileName;
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::System.IO.Path).TypeHandle);
					string text4 = text + global::System.IO.Path.GetFileNameWithoutExtension(physicsFileName);
					PhysicsAsset = global::UnityEngine.Resources.Load<global::UnityEngine.TextAsset>(text4);
					if (PhysicsAsset == null)
					{
						object[] array = new object[1];
						if (text4 != null)
						{
							array[0] = text4;
							global::CP.LogUtility.LogError("LoadPhysics Error:{0}", array);
						}
						else
						{
							array[0] = text4;
							global::CP.LogUtility.LogError("LoadPhysics Error:{0}", array);
						}
					}
				}
				if (!string.IsNullOrEmpty(BuildData.UserDataFileName))
				{
					string userDataFileName = BuildData.UserDataFileName;
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::System.IO.Path).TypeHandle);
					string text5 = text + global::System.IO.Path.GetFileNameWithoutExtension(userDataFileName);
					UserDataAsset = global::UnityEngine.Resources.Load<global::UnityEngine.TextAsset>(text5);
					if (UserDataAsset == null)
					{
						object[] array2 = new object[1];
						if (text5 != null)
						{
							array2[0] = text5;
							global::CP.LogUtility.LogError("LoadUserData Error:{0}", array2);
						}
						else
						{
							array2[0] = text5;
							global::CP.LogUtility.LogError("LoadUserData Error:{0}", array2);
						}
					}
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
			BuildData = global::UnityEngine.Resources.Load<Live2DBuildModelData>(resourcePath);
			string directoryName = global::System.IO.Path.GetDirectoryName(resourcePath) + "/";
			string moc3Path = directoryName + global::System.IO.Path.GetFileNameWithoutExtension(BuildData.Moc3FileName);
			global::UnityEngine.ResourceRequest resourceRequest = global::UnityEngine.Resources.LoadAsync<global::UnityEngine.TextAsset>(moc3Path);
			yield return resourceRequest;
			UnityEngine.Object asset = resourceRequest.asset;
			if (this == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (asset is not null)
			{
				bool flag = asset is global::UnityEngine.TextAsset;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
			}
			Moc3Asset = asset as global::UnityEngine.TextAsset;
			PhysicsAsset = null;
			UserDataAsset = null;
			Textures = null;
			if (Moc3Asset == null)
			{
				Status = Live2DLoaderStatus.Error;
				global::CP.LogUtility.LogError("LoadModel Error:{0}", moc3Path);
				yield break;
			}
			Live2DBuildModelData live2DBuildModelData = BuildData;
			string[] textureNames = live2DBuildModelData.TextureNames;
			if (textureNames != null)
			{
				Textures = new global::UnityEngine.Texture2D[textureNames.Length];
				int i = 0;
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					live2DBuildModelData = BuildData;
					string[] textureNames2 = live2DBuildModelData.TextureNames;
					int num3 = textureNames2.Length;
					if (num >= num3)
					{
						break;
					}
					if ((uint)num >= (uint)num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					string filename = directoryName + global::System.IO.Path.GetDirectoryName(textureNames2[(nint)num2]) + "/" + global::System.IO.Path.GetFileNameWithoutExtension(BuildData.TextureNames[i]);
					resourceRequest = global::UnityEngine.Resources.LoadAsync<global::UnityEngine.Texture2D>(filename);
					yield return resourceRequest;
					global::UnityEngine.ResourceRequest resourceRequest2 = resourceRequest;
					global::UnityEngine.Texture2D[] array = Textures;
					int num4 = i;
					UnityEngine.Object asset2 = resourceRequest2.asset;
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (asset2 is not null && !(asset2 is global::UnityEngine.Texture2D))
					{
						throw new global::System.InvalidCastException();
					}
					array[num4] = asset2 as global::UnityEngine.Texture2D;
					if (Textures[i] == null)
					{
						global::CP.LogUtility.LogError("LoadTexture Error:{0}", filename);
					}
					int num5 = i;
					i = num5 + 1;
					num = num5 + 1;
					num2 = (uint)(num5 + 1);
				}
			}
			if (!string.IsNullOrEmpty(live2DBuildModelData.PhysicsFileName))
			{
				string filename = global::System.IO.Path.GetFileNameWithoutExtension(BuildData.PhysicsFileName);
				resourceRequest = global::UnityEngine.Resources.LoadAsync<global::UnityEngine.TextAsset>(filename);
				yield return resourceRequest;
				UnityEngine.Object asset3 = resourceRequest.asset;
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (asset3 is not null)
				{
					bool flag2 = asset3 is global::UnityEngine.TextAsset;
					if (!flag2)
					{
						throw new global::System.InvalidCastException();
					}
					if (!flag2)
					{
						throw new global::System.InvalidCastException();
					}
				}
				PhysicsAsset = asset3 as global::UnityEngine.TextAsset;
				if (PhysicsAsset == null)
				{
					global::CP.LogUtility.LogError("LoadPhysics Error:{0}", filename);
				}
			}
			if (!string.IsNullOrEmpty(BuildData.UserDataFileName))
			{
				string filename = global::System.IO.Path.GetFileNameWithoutExtension(BuildData.UserDataFileName);
				resourceRequest = global::UnityEngine.Resources.LoadAsync<global::UnityEngine.TextAsset>(filename);
				yield return resourceRequest;
				UnityEngine.Object asset4 = resourceRequest.asset;
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (asset4 is not null)
				{
					bool flag3 = asset4 is global::UnityEngine.TextAsset;
					if (!flag3)
					{
						throw new global::System.InvalidCastException();
					}
					if (!flag3)
					{
						throw new global::System.InvalidCastException();
					}
				}
				UserDataAsset = asset4 as global::UnityEngine.TextAsset;
				if (UserDataAsset == null)
				{
					global::CP.LogUtility.LogError("LoadUserData Error:{0}", filename);
				}
			}
			Status = Live2DLoaderStatus.Success;
			yield return null;
		}

		public void LoadAssetBundle(string assetBundleName)
		{
			Status = Live2DLoaderStatus.Loading;
			base.assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(assetBundleName);
			global::Sekai.AssetBundleLoader assetBundleLoader = base.assetBundleLoader;
			object[] array;
			string formatMessage;
			if (assetBundleLoader != null)
			{
				BuildData = assetBundleLoader.LoadResource<Live2DBuildModelData>("BuildModelData.asset");
				if (!(BuildData == null))
				{
					LoadAssetBundle(base.assetBundleLoader, BuildData);
					return;
				}
				array = new object[1];
				if (assetBundleName != null)
				{
					if (!(assetBundleName is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[0] = assetBundleName;
					formatMessage = "Load Live2DModel BuildData Error:{0}";
				}
				else
				{
					array[0] = assetBundleName;
					formatMessage = "Load Live2DModel BuildData Error:{0}";
				}
			}
			else
			{
				array = new object[1];
				if (assetBundleName != null)
				{
					if (!(assetBundleName is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[0] = assetBundleName;
					formatMessage = "LoadAssetBundle Error:{0}";
				}
				else
				{
					array[0] = assetBundleName;
					formatMessage = "LoadAssetBundle Error:{0}";
				}
			}
			global::CP.LogUtility.LogError(formatMessage, array);
			return;
		}

		public void LoadAssetBundle(global::Sekai.AssetBundleLoader loader, Live2DBuildModelData buildData)
		{
			base.assetBundleLoader = loader;
			BuildData = buildData;
			Live2DBuildModelData live2DBuildModelData = BuildData;
			global::Sekai.AssetBundleLoader assetBundleLoader = base.assetBundleLoader;
			string moc3FileName = live2DBuildModelData.Moc3FileName;
			Moc3Asset = assetBundleLoader.LoadResource<global::UnityEngine.TextAsset>(moc3FileName);
			PhysicsAsset = null;
			UserDataAsset = null;
			Textures = null;
			if (Moc3Asset == null)
			{
				Status = Live2DLoaderStatus.Error;
				object[] array = new object[1];
				if (moc3FileName != null)
				{
					array[0] = moc3FileName;
					global::CP.LogUtility.LogError("LoadModel Error:{0}", array);
				}
				else
				{
					array[0] = moc3FileName;
					global::CP.LogUtility.LogError("LoadModel Error:{0}", array);
				}
				return;
			}
			Live2DBuildModelData live2DBuildModelData2 = BuildData;
			string[] textureNames = live2DBuildModelData2.TextureNames;
			if (textureNames != null)
			{
				Textures = new global::UnityEngine.Texture2D[textureNames.Length];
				live2DBuildModelData2 = BuildData;
				long num = 0L;
				while (true)
				{
					string[] textureNames2 = live2DBuildModelData2.TextureNames;
					if (num >= textureNames2.Length)
					{
						break;
					}
					string fileName = global::System.IO.Path.GetFileName(textureNames2[(nint)num]);
					global::Sekai.AssetBundleLoader assetBundleLoader2 = base.assetBundleLoader;
					Textures[(nint)num] = assetBundleLoader2.LoadResource<global::UnityEngine.Texture2D>(fileName);
					if (Textures[(nint)num] == null)
					{
						global::CP.LogUtility.LogError("LoadTexture Error:{0}", fileName);
					}
					live2DBuildModelData2 = BuildData;
					num++;
				}
			}
			if (!string.IsNullOrEmpty(live2DBuildModelData2.PhysicsFileName))
			{
				string fileName2 = global::System.IO.Path.GetFileName(BuildData.PhysicsFileName);
				PhysicsAsset = base.assetBundleLoader.LoadResource<global::UnityEngine.TextAsset>(fileName2);
				if (PhysicsAsset == null)
				{
					object[] array2 = new object[1];
					if (fileName2 != null)
					{
						array2[0] = fileName2;
						global::CP.LogUtility.LogError("LoadPhysics Error:{0}", array2);
					}
					else
					{
						array2[0] = fileName2;
						global::CP.LogUtility.LogError("LoadPhysics Error:{0}", array2);
					}
				}
			}
			if (!string.IsNullOrEmpty(BuildData.UserDataFileName))
			{
				string fileName3 = global::System.IO.Path.GetFileName(BuildData.UserDataFileName);
				UserDataAsset = base.assetBundleLoader.LoadResource<global::UnityEngine.TextAsset>(fileName3);
				if (!(UserDataAsset == null))
				{
					Status = Live2DLoaderStatus.Success;
					return;
				}
				object[] array3 = new object[1];
				if (fileName3 != null)
				{
					array3[0] = fileName3;
					global::CP.LogUtility.LogError("LoadPhysics Error:{0}", array3);
				}
				else
				{
					array3[0] = fileName3;
					global::CP.LogUtility.LogError("LoadPhysics Error:{0}", array3);
				}
			}
			Status = Live2DLoaderStatus.Success;
		}

		public global::System.Collections.IEnumerator LoadAssetBundleAsync(string assetBundleName)
		{
			Status = Live2DLoaderStatus.Loading;
			global::UnityEngine.MonoBehaviour executor = Live2DManager.Instance;
			base.assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(assetBundleName, null);
			global::Sekai.AssetBundleLoader assetBundleLoader = base.assetBundleLoader;
			object[] array2;
			string formatMessage;
			if (assetBundleLoader != null)
			{
				yield return executor.StartCoroutine(assetBundleLoader.WaitForLoadedAssetBundle());
				BuildData = base.assetBundleLoader.LoadResource<Live2DBuildModelData>("BuildModelData.asset");
				if (!(BuildData == null))
				{
					string mocFileName = global::System.IO.Path.GetFileName(BuildData.Moc3FileName);
					base.assetBundleLoader.LoadResourceAsync(mocFileName, executor, (global::UnityEngine.TextAsset x) =>
					{
						Moc3Asset = x;
					});
					yield return executor.StartCoroutine(base.assetBundleLoader.WaitForLoadedResource());
					PhysicsAsset = null;
					UserDataAsset = null;
					Textures = null;
					if (!(Moc3Asset == null))
					{
						string[] textureNames = BuildData.TextureNames;
						if (textureNames != null)
						{
							Textures = new global::UnityEngine.Texture2D[textureNames.Length];
							string[] textureNames2 = BuildData.TextureNames;
							int i = 0;
							int num = 0;
							long num2 = 0L;
							while (true)
							{
								string[] array = textureNames2;
								if (num >= array.Length)
								{
									break;
								}
								string filename = global::System.IO.Path.GetFileName(array[(nint)num2]);
								base.assetBundleLoader.LoadResourceAsync<global::UnityEngine.Texture2D>(filename, executor, null);
								yield return executor.StartCoroutine(base.assetBundleLoader.WaitForLoadedResource());
								Textures[i] = base.assetBundleLoader?.GetAsyncLoadedResource<global::UnityEngine.Texture2D>(filename);
								if (Textures[i] == null && !(BuildData == null))
								{
									global::CP.LogUtility.LogError("LoadTexture Error:{0}", filename);
								}
								int num3 = i;
								i = num3 + 1;
								num = num3 + 1;
								num2 = (uint)(num3 + 1);
							}
						}
						if (!string.IsNullOrEmpty(BuildData?.PhysicsFileName))
						{
							string filename = global::System.IO.Path.GetFileName(BuildData.PhysicsFileName);
							base.assetBundleLoader.LoadResourceAsync(filename, executor, (global::UnityEngine.TextAsset x) =>
							{
								PhysicsAsset = x;
							});
							yield return executor.StartCoroutine(base.assetBundleLoader.WaitForLoadedResource());
							if (!(BuildData == null) && PhysicsAsset == null)
							{
								global::CP.LogUtility.LogError("LoadPhysics Error:{0}", filename);
							}
						}
						if (!string.IsNullOrEmpty(BuildData?.UserDataFileName))
						{
							string filename = global::System.IO.Path.GetFileName(BuildData.UserDataFileName);
							base.assetBundleLoader.LoadResourceAsync(filename, executor, (global::UnityEngine.TextAsset x) =>
							{
								UserDataAsset = x;
							});
							yield return executor.StartCoroutine(base.assetBundleLoader.WaitForLoadedResource());
							if (!(BuildData == null) && UserDataAsset == null)
							{
								global::CP.LogUtility.LogError("LoadPhysics Error:{0}", filename);
							}
						}
						Status = Live2DLoaderStatus.Success;
						yield break;
					}
					Status = Live2DLoaderStatus.Error;
					array2 = new object[1];
					string text = mocFileName;
					if (text != null && !(text is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array2[0] = text;
					formatMessage = "LoadModel Error:{0}";
				}
				else
				{
					array2 = new object[1];
					if (assetBundleName != null && !(assetBundleName is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array2[0] = assetBundleName;
					formatMessage = "Load Live2DModel BuildData Error:{0}";
				}
			}
			else
			{
				array2 = new object[1];
				if (assetBundleName != null && !(assetBundleName is object))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array2[0] = assetBundleName;
				formatMessage = "LoadAssetBundleAsyc Error:{0}";
			}
			global::CP.LogUtility.LogError(formatMessage, array2);
			yield break;
			throw new global::System.ArrayTypeMismatchException();
		}

		public void Destroy()
		{
			global::Sekai.AssetBundleLoader assetBundleLoader = base.assetBundleLoader;
			if (assetBundleLoader != null)
			{
				bool flag = Live2DManager.IsBundleInUse(assetBundleLoader.BundleName);
				if (flag)
				{
					object[] array = new object[1];
					string bundleName = base.assetBundleLoader.BundleName;
					if (bundleName != null)
					{
						array[0] = bundleName;
						global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "[Live2DModelLoader] Destroy: 生存モデルが使用中のためロード済みアセットを保持します bundle={0}", array);
					}
					else
					{
						array[0] = bundleName;
						global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "[Live2DModelLoader] Destroy: 生存モデルが使用中のためロード済みアセットを保持します bundle={0}", array);
					}
				}
				global::Sekai.AssetManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance;
				global::Sekai.AssetBundleLoader assetBundleLoader2 = base.assetBundleLoader;
				if (instance is null)
				{
					throw new global::System.NullReferenceException();
				}
				instance.DisposeImmediate(assetBundleLoader2.BundleName, !flag);
				base.assetBundleLoader = null;
				Moc3Asset = null;
				Textures = null;
				PhysicsAsset = null;
				UserDataAsset = null;
				BuildData = null;
				return;
			}
			Unload(Moc3Asset);
			Moc3Asset = null;
			global::UnityEngine.Texture2D[] array2 = Textures;
			if (array2 != null)
			{
				if (array2.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						Unload(array2[(nint)num]);
						if (num + 1L >= array2.Length)
						{
							break;
						}
						num++;
					}
					Textures = null;
				}
				else
				{
					Textures = null;
				}
			}
			Unload(PhysicsAsset);
			PhysicsAsset = null;
			Unload(UserDataAsset);
			UserDataAsset = null;
			if (!(BuildData != null))
			{
				BuildData = null;
				return;
			}
			Live2DBuildMotion[] additionalMotionData = BuildData.AdditionalMotionData;
			if (additionalMotionData.Length < 1)
			{
				BuildData = null;
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				Unload(additionalMotionData[(nint)num2].Clip);
				if (num3 + 1 >= additionalMotionData.Length)
				{
					break;
				}
				num2 = (uint)(num3 + 1);
				num3++;
			}
			BuildData = null;
		}
	}
}
