using System.Collections.Generic;

namespace Sekai
{
	public class ScenarioCharacterTransformMap
	{
		private global::System.Collections.Generic.Dictionary<global::Sekai.ScenarioCharacterLayout.Side, global::Sekai.ScenarioCharacterTransformData> transformMap = new global::System.Collections.Generic.Dictionary<global::Sekai.ScenarioCharacterLayout.Side, global::Sekai.ScenarioCharacterTransformData>();

		public ScenarioCharacterTransformMap(global::System.Collections.Generic.Dictionary<global::Sekai.ScenarioCharacterLayout.Side, global::Sekai.ScenarioCharacterTransformData> map)
		{
			transformMap = map;
		}

		public ScenarioCharacterTransformData FindBy(ScenarioCharacterLayout.Side side)
		{
			return transformMap[side];
		}
	}
}
