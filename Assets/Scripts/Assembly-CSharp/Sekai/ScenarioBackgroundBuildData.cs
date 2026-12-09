using Sekai.Live2D;
using UnityEngine;

namespace Sekai
{
	public class ScenarioBackgroundBuildData : global::UnityEngine.ScriptableObject
	{
		public global::Sekai.Live2D.ScenarioModelView.ModelEffectType ModelEffect;

		public global::Sekai.Live2D.ScenarioModelView.AmbientColorType AmbientColor;

		public global::UnityEngine.GameObject BackgroundPrefab;

		public global::UnityEngine.GameObject ForegroundPrefab;
	}
}
