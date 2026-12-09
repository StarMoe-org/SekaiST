using System;

namespace Sekai
{
	[global::System.SerializableAttribute]
	public class ScenarioSnippet
	{
		public enum ActionType
		{
			None,
			Talk,
			CharacerLayout,
			InputName,
			CharacterMotion,
			Selectable,
			SpecialEffect,
			Sound,
			CharacterLayoutMode
		}

		public enum ProgressType
		{
			Now,
			WaitFinished
		}

		public int Index;

		public ActionType Action;

		public ProgressType ProgressBehavior;

		public int ReferenceIndex;

		public float Delay;
	}
}
