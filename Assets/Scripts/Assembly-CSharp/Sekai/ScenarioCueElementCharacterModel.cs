namespace Sekai
{
	public class ScenarioCueElementCharacterModel
	{
		public int LastSeaquenceId;

		public string Motion;

		public string Facial;

		public string CostumeType;

		public ScenarioCueElementScenarioEffect CharacterEffect;

		public ScenarioCueElementCharacterModel()
		{
			LastSeaquenceId = 0;
			Motion = (Facial = (CostumeType = string.Empty));
			CharacterEffect = new ScenarioCueElementScenarioEffect();
		}
	}
}
