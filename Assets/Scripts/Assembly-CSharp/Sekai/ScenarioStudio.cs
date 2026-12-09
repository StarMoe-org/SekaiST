using UnityEngine;

namespace Sekai
{
	public class ScenarioStudio : SubScreenStudio
	{
		[global::UnityEngine.SerializeField]
		private ScenarioStudioCamera scenarioCamera;

		public ScenarioStudioCamera StudioCamera => scenarioCamera;

		public global::UnityEngine.GameObject ScenarioObject => attachObject;

		protected override void Awake()
		{
			base.Awake();
		}
	}
}
