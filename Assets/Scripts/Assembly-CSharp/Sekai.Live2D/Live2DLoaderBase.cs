using UnityEngine;

namespace Sekai.Live2D
{
	public class Live2DLoaderBase
	{
		protected global::Sekai.AssetBundleLoader assetBundleLoader;

		public string KeyCode { get; protected set; }

		public Live2DLoaderStatus Status { get; protected set; }

		public global::Sekai.AssetBundleLoader Loader => assetBundleLoader;

		public Live2DLoaderBase(string keyCode)
		{
			KeyCode = keyCode;
		}

		protected void Unload<T>(T target) where T : global::UnityEngine.Object
		{
			if (target != null)
			{
				global::UnityEngine.Resources.UnloadAsset(target);
			}
		}
	}
}
