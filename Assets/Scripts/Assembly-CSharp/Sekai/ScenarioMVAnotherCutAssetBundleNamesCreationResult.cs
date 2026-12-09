using System.Collections.Generic;

namespace Sekai
{
	public struct ScenarioMVAnotherCutAssetBundleNamesCreationResult
	{
		public bool IsSucceeded { get; }

		public global::System.Collections.Generic.List<string> AssetBundleNames { get; }

		public ScenarioMVAnotherCutAssetBundleNamesCreationResult(bool isSucceeded, global::System.Collections.Generic.List<string> assetBundleNames)
		{
			IsSucceeded = isSucceeded;
			AssetBundleNames = assetBundleNames;
		}
	}
}
