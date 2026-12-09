using System;
using System.Collections.Generic;
using CP;
using Live2D.Cubism.Core;
using Live2D.Cubism.Framework.Json;
using Live2D.Cubism.Framework.Physics;
using Live2D.Cubism.Framework.UserData;
using Live2D.Cubism.Rendering;
using Live2D.Cubism.Rendering.Masking;
using UnityEngine;

namespace Sekai.Live2D
{
	public class Live2DManager : global::UnityEngine.MonoBehaviour
	{
		private const int DEFAULT_RENDERER_UNIT = 40;

		private const int DEFAULT_PARAMETER_PROCESS_UNIT = 40;

		private const int DEFAULT_PARTS_PROCESS_UNIT = 15;

		private const int DEFAULT_DRAWABLE_PROCESS_UNIT = 40;

		private static Live2DManager instance;

		private global::System.Collections.Generic.Dictionary<string, global::Sekai.Live2D.Live2DModelLoader> modelLoaders;

		private global::System.Collections.Generic.Dictionary<string, global::Sekai.Live2D.Live2DMotionLoader> motionLoaders;

		private global::UnityEngine.GameObject studioPrefab;

		private int initializeStuioCount = 2;

		private global::System.Collections.Generic.List<global::Sekai.Live2D.Live2DRenderStudio> renderStudios;

		private int nextAttachStudioIndex;

		private global::Live2D.Cubism.Rendering.Masking.CubismMaskCommandBuffer cubismMaskCommandBuffer;

		private static readonly global::System.Collections.Generic.Dictionary<string, int> bundleUserCounts = new global::System.Collections.Generic.Dictionary<string, int>();

		public static Live2DManager Instance => instance;

		public static bool Exists => instance != null;

		public static global::UnityEngine.Material MaterialPicker(global::Live2D.Cubism.Core.CubismDrawable drawable)
		{
			bool isDoubleSided = drawable.IsDoubleSided;
			bool blendAdditive = drawable.BlendAdditive;
			if (isDoubleSided)
			{
				if (blendAdditive)
				{
					if (drawable.IsMasked)
					{
						if (drawable.IsInverted)
						{
							return global::Live2D.Cubism.Rendering.CubismBuiltinMaterials.UnlitAdditiveMaskedInverted;
						}
						return global::Live2D.Cubism.Rendering.CubismBuiltinMaterials.UnlitAdditiveMasked;
					}
					return global::Live2D.Cubism.Rendering.CubismBuiltinMaterials.UnlitAdditive;
				}
				bool multiplyBlend = drawable.MultiplyBlend;
				bool isMasked = drawable.IsMasked;
				if (multiplyBlend)
				{
					if (isMasked)
					{
						if (drawable.IsInverted)
						{
							return global::Live2D.Cubism.Rendering.CubismBuiltinMaterials.UnlitMultiplyMaskedInverted;
						}
						return global::Live2D.Cubism.Rendering.CubismBuiltinMaterials.UnlitMultiplyMasked;
					}
					return global::Live2D.Cubism.Rendering.CubismBuiltinMaterials.UnlitMultiply;
				}
				if (isMasked)
				{
					if (drawable.IsInverted)
					{
						return global::Live2D.Cubism.Rendering.CubismBuiltinMaterials.UnlitMaskedInverted;
					}
					return global::Live2D.Cubism.Rendering.CubismBuiltinMaterials.UnlitMasked;
				}
				return global::Live2D.Cubism.Rendering.CubismBuiltinMaterials.Unlit;
			}
			if (blendAdditive)
			{
				if (drawable.IsMasked)
				{
					if (drawable.IsInverted)
					{
						return global::Live2D.Cubism.Rendering.CubismBuiltinMaterials.UnlitAdditiveMaskedInvertedCulling;
					}
					return global::Live2D.Cubism.Rendering.CubismBuiltinMaterials.UnlitAdditiveMaskedCulling;
				}
				return global::Live2D.Cubism.Rendering.CubismBuiltinMaterials.UnlitAdditiveCulling;
			}
			bool multiplyBlend2 = drawable.MultiplyBlend;
			bool isMasked2 = drawable.IsMasked;
			if (multiplyBlend2)
			{
				if (isMasked2)
				{
					if (drawable.IsInverted)
					{
						return global::Live2D.Cubism.Rendering.CubismBuiltinMaterials.UnlitMultiplyMaskedInvertedCulling;
					}
					return global::Live2D.Cubism.Rendering.CubismBuiltinMaterials.UnlitMultiplyMaskedCulling;
				}
				return global::Live2D.Cubism.Rendering.CubismBuiltinMaterials.UnlitMultiplyCulling;
			}
			if (isMasked2)
			{
				if (drawable.IsInverted)
				{
					return global::Live2D.Cubism.Rendering.CubismBuiltinMaterials.UnlitMaskedInvertedCulling;
				}
				return global::Live2D.Cubism.Rendering.CubismBuiltinMaterials.UnlitMaskedCulling;
			}
			return global::Live2D.Cubism.Rendering.CubismBuiltinMaterials.UnlitCulling;
		}

		public static global::UnityEngine.Texture2D TexturePicker(global::UnityEngine.Texture2D[] textures, global::Live2D.Cubism.Core.CubismDrawable drawable)
		{
			return textures[drawable.TextureIndex];
		}

		public void Initialize()
		{
			Live2DManager live2DManager = instance;
			try
			{
				if (live2DManager != null)
				{
					instance.Destroy();
				}
				instance = this;
				modelLoaders = new global::System.Collections.Generic.Dictionary<string, global::Sekai.Live2D.Live2DModelLoader>();
				motionLoaders = new global::System.Collections.Generic.Dictionary<string, global::Sekai.Live2D.Live2DMotionLoader>();
				studioPrefab = global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("Live2D/Prefabs/Live2DRenderStudio");
				renderStudios = new global::System.Collections.Generic.List<global::Sekai.Live2D.Live2DRenderStudio>();
				int num = initializeStuioCount;
				nextAttachStudioIndex = 0;
				if (num >= 1)
				{
					int num2 = 0;
					while (true)
					{
						Live2DRenderStudio component = global::CP.GameObjectUtility.Instantiate(studioPrefab, null).GetComponent<Live2DRenderStudio>();
						component.Initialize(num2);
						renderStudios.Add(component);
						if (num2 + 1 >= initializeStuioCount)
						{
							break;
						}
						num2++;
					}
				}
				global::UnityEngine.GameObject gameObject = global::CP.GameObjectUtility.Instantiate(global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("Live2D/Prefabs/PreloadSet"), null);
				EnableMaskCommandBuffer(enable: true);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public Live2DModelLoader GetModelLoader(string keyCode)
		{
			if (modelLoaders.ContainsKey(keyCode))
			{
				Live2DModelLoader live2DModelLoader = modelLoaders[keyCode];
				global::System.Collections.Generic.Dictionary<string, global::Sekai.Live2D.Live2DModelLoader> dictionary = modelLoaders;
				if (live2DModelLoader != null)
				{
					return dictionary[keyCode];
				}
				bool flag = dictionary.Remove(keyCode);
			}
			Live2DModelLoader live2DModelLoader2 = new Live2DModelLoader(keyCode);
			modelLoaders.Add(keyCode, live2DModelLoader2);
			return live2DModelLoader2;
		}

		public Live2DMotionLoader GetMotionLoader(string keyCode)
		{
			if (motionLoaders.ContainsKey(keyCode))
			{
				Live2DMotionLoader live2DMotionLoader = motionLoaders[keyCode];
				global::System.Collections.Generic.Dictionary<string, global::Sekai.Live2D.Live2DMotionLoader> dictionary = motionLoaders;
				if (live2DMotionLoader != null)
				{
					return dictionary[keyCode];
				}
				bool flag = dictionary.Remove(keyCode);
			}
			Live2DMotionLoader live2DMotionLoader2 = new Live2DMotionLoader(keyCode);
			motionLoaders.Add(keyCode, live2DMotionLoader2);
			return live2DMotionLoader2;
		}

		public void DestroyLoader(Live2DLoaderBase loader)
		{
			string keyCode = loader.KeyCode;
			if (loader.GetType() == typeof(Live2DModelLoader))
			{
				if (modelLoaders.ContainsKey(keyCode) && modelLoaders[keyCode] != null)
				{
					modelLoaders[keyCode].Destroy();
					modelLoaders.Remove(keyCode);
				}
			}
			else if (loader.GetType() == typeof(Live2DMotionLoader) && motionLoaders.ContainsKey(keyCode) && motionLoaders[keyCode] != null)
			{
				motionLoaders[keyCode].Destroy();
				motionLoaders.Remove(keyCode);
			}
		}

		public void DestroyModelLoader(string key)
		{
			if (modelLoaders.ContainsKey(key) && modelLoaders[key] != null)
			{
				modelLoaders[key].Destroy();
				modelLoaders.Remove(key);
			}
		}

		public void DestroyMotionLoader(string key)
		{
			if (motionLoaders.ContainsKey(key) && motionLoaders[key] != null)
			{
				motionLoaders[key].Destroy();
				motionLoaders.Remove(key);
			}
		}

		private static void RegisterBundleUser(string bundleName)
		{
			if (!string.IsNullOrEmpty(bundleName))
			{
				bool flag = bundleUserCounts.TryGetValue(bundleName, out var value);
				bundleUserCounts[bundleName] = value + 1;
			}
		}

		private static void UnregisterBundleUser(string bundleName)
		{
			if (!string.IsNullOrEmpty(bundleName) && bundleUserCounts.TryGetValue(bundleName, out var value))
			{
				global::System.Collections.Generic.Dictionary<string, int> dictionary = bundleUserCounts;
				if (value > 1)
				{
					dictionary[bundleName] = value + -1;
				}
				else
				{
					bool flag = dictionary.Remove(bundleName);
				}
			}
		}

		public static bool IsBundleInUse(string bundleName)
		{
			if (string.IsNullOrEmpty(bundleName))
			{
				return false;
			}
			return bundleUserCounts.ContainsKey(bundleName);
		}

		public T InstantiateModel<T>(Live2DModelLoader modelLoader) where T : Live2DModel
		{
			T val = default;
			try
			{
				val = null;
				global::UnityEngine.TextAsset moc3Asset = modelLoader.Moc3Asset;
				val = null;
				val = null;
				byte[] bytes = moc3Asset.bytes;
				val = null;
				global::Live2D.Cubism.Core.CubismMoc moc = global::Live2D.Cubism.Core.CubismMoc.CreateFrom(bytes);
				val = null;
				global::Live2D.Cubism.Core.CubismModel cubismModel = global::Live2D.Cubism.Core.CubismModel.InstantiateFrom(moc);
				val = null;
				string keyCode = modelLoader.KeyCode;
				val = null;
				cubismModel.name = keyCode;
				val = null;
				SetupCubism(modelLoader, cubismModel);
				val = null;
				global::UnityEngine.GameObject gameObject = cubismModel.gameObject;
				val = null;
				val = null;
				val = gameObject.AddComponent<T>();
				val.Initialize(cubismModel);
				global::System.Action<global::Sekai.Live2D.Live2DModel> value = OnModelChangeRenderActive;
				val.OnChangeRenderActive += value;
				global::System.Action<global::Sekai.Live2D.Live2DModel> value2 = OnDestroyModel;
				val.OnDestroyModel += value2;
				string sourceBundleName = modelLoader.Loader?.BundleName;
				val.SourceBundleName = sourceBundleName;
				RegisterBundleUser(val.SourceBundleName);
				cubismModel.ForceUpdateNow();
				val.IsRender = false;
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				if (!(val != null))
				{
					val = null;
				}
				else
				{
					UnregisterBundleUser(val.SourceBundleName);
					global::System.Action<global::Sekai.Live2D.Live2DModel> value3 = OnModelChangeRenderActive;
					val.OnChangeRenderActive -= value3;
					global::System.Action<global::Sekai.Live2D.Live2DModel> value4 = OnDestroyModel;
					val.OnDestroyModel -= value4;
					if (val.Model != null)
					{
						if (!(val.Model.Moc != null))
						{
							UnityEngine.Object.Destroy(val.gameObject);
							val = null;
						}
						else
						{
							UnityEngine.Object.Destroy(val.Model.Moc);
							UnityEngine.Object.Destroy(val.gameObject);
							val = null;
						}
					}
					else
					{
						UnityEngine.Object.Destroy(val.gameObject);
						val = null;
					}
				}
			}
			return val;
		}

		private void SetupCubism(Live2DModelLoader modelLoader, global::Live2D.Cubism.Core.CubismModel model)
		{
			global::Live2D.Cubism.Rendering.CubismRenderer[] renderers = model.gameObject.AddComponent<global::Live2D.Cubism.Rendering.CubismRenderController>().Renderers;
			global::Live2D.Cubism.Core.CubismDrawable[] drawables = model.Drawables;
			if (renderers.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					renderers[(nint)num].Material = MaterialPicker(drawables[(nint)num]);
					if ((uint)num2 >= (uint)renderers.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Texture2D[] textures = modelLoader.Textures;
					global::Live2D.Cubism.Core.CubismDrawable drawable = drawables[(nint)num];
					renderers[(nint)num].MainTexture = TexturePicker(textures, drawable);
					if (num2 + 1 >= renderers.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			if (drawables.Length >= 1)
			{
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					if (!drawables[(nint)num3].IsMasked)
					{
						if (num4 + 1 >= drawables.Length)
						{
							break;
						}
						num3 = (uint)(num4 + 1);
						num4++;
						continue;
					}
					global::Live2D.Cubism.Rendering.Masking.CubismMaskController cubismMaskController = model.gameObject.AddComponent<global::Live2D.Cubism.Rendering.Masking.CubismMaskController>();
					break;
				}
			}
			if (modelLoader.PhysicsAsset != null)
			{
				global::Live2D.Cubism.Framework.Json.CubismPhysics3Json cubismPhysics3Json = global::Live2D.Cubism.Framework.Json.CubismPhysics3Json.LoadFrom(modelLoader.PhysicsAsset.text);
				global::Live2D.Cubism.Framework.Physics.CubismPhysicsController cubismPhysicsController = model.gameObject.GetComponent<global::Live2D.Cubism.Framework.Physics.CubismPhysicsController>();
				if (cubismPhysicsController == null)
				{
					cubismPhysicsController = model.gameObject.AddComponent<global::Live2D.Cubism.Framework.Physics.CubismPhysicsController>();
				}
				cubismPhysicsController.Initialize(cubismPhysics3Json.ToRig());
			}
			if (modelLoader.UserDataAsset != null)
			{
				global::Live2D.Cubism.Framework.UserData.CubismUserDataBody[] array = global::Live2D.Cubism.Framework.Json.CubismUserData3Json.LoadFrom(modelLoader.UserDataAsset.text).ToBodyArray(global::Live2D.Cubism.Framework.UserData.CubismUserDataTargetType.ArtMesh);
				if (drawables.Length < 1)
				{
					global::CP.GameObjectUtility.ChangeLayer(model.gameObject, global::UnityEngine.LayerMask.NameToLayer("Live2D"), includeChildren: true);
					return;
				}
				long num5 = 0L;
				int num6 = 0;
				while (true)
				{
					int bodyIndexById = GetBodyIndexById(array, drawables[(nint)num5].Id);
					if ((uint)bodyIndexById >> 31 << 31 == 0)
					{
						global::Live2D.Cubism.Framework.UserData.CubismUserDataTag cubismUserDataTag = drawables[(nint)num5].gameObject.GetComponent<global::Live2D.Cubism.Framework.UserData.CubismUserDataTag>();
						if (cubismUserDataTag == null)
						{
							cubismUserDataTag = drawables[(nint)num5].gameObject.AddComponent<global::Live2D.Cubism.Framework.UserData.CubismUserDataTag>();
						}
						int num7 = array.Length;
						cubismUserDataTag.Initialize(array[bodyIndexById]);
					}
					if (num6 + 1 >= drawables.Length)
					{
						break;
					}
					num5 = (uint)(num6 + 1);
					num6++;
				}
				global::CP.GameObjectUtility.ChangeLayer(model.gameObject, global::UnityEngine.LayerMask.NameToLayer("Live2D"), includeChildren: true);
			}
			else
			{
				global::CP.GameObjectUtility.ChangeLayer(model.gameObject, global::UnityEngine.LayerMask.NameToLayer("Live2D"), includeChildren: true);
			}
		}

		private void OnModelChangeRenderActive(Live2DModel l2dModel)
		{
			bool isRender = l2dModel.IsRender;
			Live2DRenderStudio renderStudio = l2dModel.RenderStudio;
			if (isRender)
			{
				if (renderStudio == null)
				{
					GetReadyStudio().AttachModel(l2dModel, l2dModel.RenderOrientation);
				}
			}
			else if (renderStudio != null)
			{
				l2dModel.RenderStudio.DetachModel();
			}
		}

		public Live2DRenderStudio GetReadyStudio()
		{
			Live2DRenderStudio live2DRenderStudio = renderStudios[nextAttachStudioIndex];
			Live2DRenderStudio.Status currentStatus = live2DRenderStudio.CurrentStatus;
			global::System.Collections.Generic.List<global::Sekai.Live2D.Live2DRenderStudio> list = renderStudios;
			int num16;
			if (currentStatus != Live2DRenderStudio.Status.Ready)
			{
				int num = -1;
				while (true)
				{
					int count = list.Count;
					if (num + 1 < count)
					{
						int num2 = nextAttachStudioIndex;
						int num3 = num2 + 1;
						int num4 = num2 + 1;
						int num5 = count;
						int num6 = num4;
						nextAttachStudioIndex = num3 - num5 switch
						{
							0 => 0, 
							-1 => -num6, 
							_ => num6 / num5, 
						} * count;
						global::System.Collections.Generic.List<global::Sekai.Live2D.Live2DRenderStudio> list2 = list;
						int num7 = num2 + 1;
						int num8 = num2 + 1;
						int num9 = count;
						int num10 = num8;
						live2DRenderStudio = list2[num7 - num9 switch
						{
							0 => 0, 
							-1 => -num10, 
							_ => num10 / num9, 
						} * count];
						if (live2DRenderStudio.CurrentStatus != Live2DRenderStudio.Status.Ready)
						{
							list = renderStudios;
							num++;
							continue;
						}
						global::System.Collections.Generic.List<global::Sekai.Live2D.Live2DRenderStudio> list3 = renderStudios;
						int num11 = nextAttachStudioIndex;
						int count2 = list3.Count;
						int num12 = num11 + 1;
						int num13 = num11 + 1;
						int num14 = count2;
						int num15 = num13;
						num16 = num12 - num14 switch
						{
							0 => 0, 
							-1 => -num15, 
							_ => num15 / num14, 
						} * count2;
						break;
					}
					live2DRenderStudio = global::CP.GameObjectUtility.Instantiate(studioPrefab, null).GetComponent<Live2DRenderStudio>();
					global::System.Collections.Generic.List<global::Sekai.Live2D.Live2DRenderStudio> list4 = renderStudios;
					live2DRenderStudio.Initialize(list4[list4.Count + -1].Index + 1);
					renderStudios.Add(live2DRenderStudio);
					num16 = 0;
					break;
				}
			}
			else
			{
				int num17 = nextAttachStudioIndex;
				int count3 = list.Count;
				int num18 = num17 + 1;
				int num19 = num17 + 1;
				int num20 = count3;
				int num21 = num19;
				num16 = num18 - num20 switch
				{
					0 => 0, 
					-1 => -num21, 
					_ => num21 / num20, 
				} * count3;
			}
			nextAttachStudioIndex = num16;
			return live2DRenderStudio;
		}

		public void CleanupRenderStudios()
		{
			try
			{
				if (renderStudios.Count <= initializeStuioCount)
				{
					return;
				}
				global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
				global::System.Collections.Generic.List<global::Sekai.Live2D.Live2DRenderStudio> list2 = renderStudios;
				for (int num = initializeStuioCount; num < list2.Count; num++)
				{
					if (list2[num].CurrentStatus == Live2DRenderStudio.Status.Ready)
					{
						renderStudios[num].Destroy();
						list.Add(num);
					}
					list2 = renderStudios;
				}
				int count = list.Count;
				bool flag = (uint)(count + -1) >> 31 != 0;
				int num2 = count + -1;
				bool flag2 = flag;
				global::System.Collections.Generic.List<global::Sekai.Live2D.Live2DRenderStudio> list3;
				while (true)
				{
					list3 = renderStudios;
					if (flag2)
					{
						break;
					}
					list3.RemoveAt(list[num2]);
					bool flag3 = (uint)(num2 + -1) >> 31 != 0;
					num2 += -1;
					flag2 = flag3;
				}
				for (int num3 = initializeStuioCount; num3 < list3.Count; num3++)
				{
					list3[num3].UpdateIndex(num3);
					list3 = renderStudios;
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return;
			}
			nextAttachStudioIndex = 0;
		}

		private void DestroyRenderStudios()
		{
			try
			{
				global::System.Collections.Generic.List<global::Sekai.Live2D.Live2DRenderStudio> list = renderStudios;
				for (int num = 0; num < list.Count; num++)
				{
					list[num].Destroy();
					renderStudios[num] = null;
					list = renderStudios;
				}
				list.Clear();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void OnDestroyModel(Live2DModel l2dModel)
		{
			UnregisterBundleUser(l2dModel.SourceBundleName);
			if (l2dModel.Model.Moc != null)
			{
				UnityEngine.Object.Destroy(l2dModel.Model.Moc);
			}
			l2dModel.OnChangeRenderActive -= OnModelChangeRenderActive;
			l2dModel.OnDestroyModel -= OnDestroyModel;
		}

		private int GetBodyIndexById(global::Live2D.Cubism.Framework.UserData.CubismUserDataBody[] bodies, string id)
		{
			int num2;
			if (bodies.Length >= 1)
			{
				long num = 0L;
				num2 = 0;
				while (!(bodies[(nint)num].Id == id))
				{
					if (num + 1L < bodies.Length)
					{
						num++;
						num2++;
						continue;
					}
					num2 = -1;
					break;
				}
			}
			else
			{
				num2 = -1;
			}
			return num2;
		}

		public void Destroy()
		{
			DestroyLoaderAll();
			DestroyRenderStudios();
			instance = null;
		}

		public void DestroyLoaderAll()
		{
			foreach (Live2DModelLoader value in modelLoaders.Values)
			{
				value?.Destroy();
			}
			modelLoaders.Clear();
			foreach (Live2DMotionLoader value2 in motionLoaders.Values)
			{
				value2?.Destroy();
			}
			motionLoaders.Clear();
		}

		private void EnableMaskCommandBuffer(bool enable)
		{
			if (cubismMaskCommandBuffer == null)
			{
				global::UnityEngine.GameObject gameObject = global::UnityEngine.GameObject.Find("cubism_MaskCommandBuffer");
				if (gameObject != null)
				{
					cubismMaskCommandBuffer = gameObject.GetComponent<global::Live2D.Cubism.Rendering.Masking.CubismMaskCommandBuffer>();
				}
			}
			if (!(cubismMaskCommandBuffer == null))
			{
				cubismMaskCommandBuffer.enabled = enable;
			}
		}
	}
}
