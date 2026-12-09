using System;

namespace Sekai
{
	[global::System.SerializableAttribute]
	public class ScenarioSnippetTalkMotion
	{
		public int Character2dId;

		public string MotionName;

		public string FacialName;

		public float TimingSyncValue;

		public ScenarioSnippetTalkMotion(int character2dId, string motionName, string expressionName, float timingSyncValue)
		{
			Character2dId = character2dId;
			MotionName = motionName;
			FacialName = expressionName;
			TimingSyncValue = timingSyncValue;
		}
	}
}
