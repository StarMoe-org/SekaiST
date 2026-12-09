namespace Sekai
{
	public class ScenarioCueElementSound
	{
		public ScenarioSnippetSound Snippet;

		public string Name;

		public float Duration;

		public float Volume;

		public int BlockIndex;

		public float AisacVolume;

		public const float DEFAULT_AISAC_VOLUME = -1f;

		public ScenarioCueElementSound()
		{
			Snippet = null;
			Name = string.Empty;
			Duration = 0f;
			Volume = 0f;
			BlockIndex = 0;
			AisacVolume = -1f;
		}
	}
}
