namespace Sekai
{
	public class ScenarioLive2dResourceHistoryEffect
	{
		public string AssetBundleName { get; }

		public ScenarioSnippet Snippet { get; }

		public ScenarioSnippetSpecialEffect ScenarioSnippetSpecialEffect { get; }

		public ScenarioLive2dResourceHistoryEffect(string assetBundleName, ScenarioSnippet snippet, ScenarioSnippetSpecialEffect scenarioSnippetSpecialEffect)
		{
			AssetBundleName = assetBundleName;
			Snippet = snippet;
			ScenarioSnippetSpecialEffect = scenarioSnippetSpecialEffect;
		}
	}
}
