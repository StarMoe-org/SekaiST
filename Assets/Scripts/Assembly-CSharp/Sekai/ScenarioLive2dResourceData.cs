using Sekai.Live2D;

namespace Sekai
{
	public class ScenarioLive2dResourceData
	{
		public int CharacterId { get; }

		public int Character2dId { get; }

		public global::Sekai.Live2D.ScenarioModelView ScenarioModelView { get; }

		public ScenarioLive2dResourceData(int characterId, int character2dId, global::Sekai.Live2D.ScenarioModelView scenarioModelView)
		{
			ScenarioModelView = scenarioModelView;
			CharacterId = characterId;
			Character2dId = character2dId;
		}
	}
}
