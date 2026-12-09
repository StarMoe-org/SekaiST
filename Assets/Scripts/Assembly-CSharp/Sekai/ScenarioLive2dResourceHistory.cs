using System.Collections.Generic;
using Sekai.Live2D;

namespace Sekai
{
	public class ScenarioLive2dResourceHistory
	{
		public string FacialMotionName { get; }

		public string MotionName { get; }

		public global::Sekai.Live2D.ScenarioModelView.ModelEffectType EffectType { get; }

		public global::System.Collections.Generic.List<global::Sekai.ScenarioLive2dResourceHistoryEffect> ScenarioEffects { get; }

		public ScenarioLive2dResourceHistory(string facialMotionName, string motionName, global::Sekai.Live2D.ScenarioModelView.ModelEffectType effectType, global::System.Collections.Generic.Dictionary<string, global::Sekai.ScenarioEffector> attachEffects)
		{
			FacialMotionName = facialMotionName;
			MotionName = motionName;
			ScenarioEffects = null;
			EffectType = effectType;
			if (attachEffects == null || attachEffects.Count < 1)
			{
				return;
			}
			ScenarioEffects = new global::System.Collections.Generic.List<global::Sekai.ScenarioLive2dResourceHistoryEffect>();
			foreach (ScenarioEffector value in attachEffects.Values)
			{
				ScenarioLive2dResourceHistoryEffect item = new ScenarioLive2dResourceHistoryEffect(scenarioSnippetSpecialEffect: value.SnippetSpecialEffect, assetBundleName: value.AssetBundleName, snippet: value.Snippet);
				ScenarioEffects.Add(item);
			}
		}
	}
}
