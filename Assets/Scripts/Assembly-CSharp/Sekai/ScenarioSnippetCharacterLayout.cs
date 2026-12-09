using System;

namespace Sekai
{
	[global::System.SerializableAttribute]
	public class ScenarioSnippetCharacterLayout
	{
		public enum ActionType
		{
			None,
			Move,
			Apper,
			Hide,
			ShakeX,
			ShakeY,
			Layer
		}

		public enum LayoutMoveSpeedType
		{
			Normal,
			Fast,
			Slow
		}

		public enum LayoutDepthType
		{
			None,
			Front,
			Back,
			Reset
		}

		public ActionType Type;

		public ScenarioCharacterLayout.Side SideFrom;

		public float SideFromOffsetX;

		public ScenarioCharacterLayout.Side SideTo;

		public float SideToOffsetX;

		public LayoutDepthType DepthType;

		public int Character2dId;

		public string CostumeType;

		public string MotionName;

		public string FacialName;

		public LayoutMoveSpeedType MoveSpeedType;

		public float MoveSpeed => MoveSpeedType switch
		{
			LayoutMoveSpeedType.Slow => 0.75f, 
			LayoutMoveSpeedType.Fast => 0.33f, 
			_ => 0.5f, 
		};

		public ScenarioSnippetCharacterLayout()
		{
		}

		public ScenarioSnippetCharacterLayout(int Character2dId, ActionType type, ScenarioCharacterLayout.Side sideFrom, ScenarioCharacterLayout.Side sideTo, LayoutMoveSpeedType moveSpeedType)
		{
			MotionName = string.Empty;
			Type = type;
			SideFrom = sideFrom;
			SideTo = sideTo;
			this.Character2dId = Character2dId;
			MoveSpeedType = moveSpeedType;
		}
	}
}
