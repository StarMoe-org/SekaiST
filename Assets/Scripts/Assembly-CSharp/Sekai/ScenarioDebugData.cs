namespace Sekai
{
	public class ScenarioDebugData
	{
		public string ScenarioId;

		public string ScenarioVoiceBundleName;

		public string ScenarioBundleName;

		public bool ValidateData()
		{
			if (string.IsNullOrEmpty(ScenarioId))
			{
				return false;
			}
			return !string.IsNullOrEmpty(ScenarioBundleName);
		}
	}
}
