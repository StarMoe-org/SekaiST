using System.Collections.Generic;

namespace Sekai
{
	public class ScenarioCueData
	{
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ScenarioCueElementCharacter> Characters;

		public ScenarioCueElementEffect Effect;

		public ScenarioSnippetCharacterLayoutMode.ScenarioCharacterLayoutMode LayoutMode;

		public ScenarioCueElementSound SpecialSE;

		public global::System.Collections.Generic.List<global::Sekai.ScenarioCueElementTalk> talkLogs;

		public string Background;

		public ScenarioCueElementSound Bgm;

		public ScenarioCueData()
		{
			Characters = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ScenarioCueElementCharacter>();
			talkLogs = new global::System.Collections.Generic.List<global::Sekai.ScenarioCueElementTalk>();
			Effect = new ScenarioCueElementEffect();
			LayoutMode = ScenarioSnippetCharacterLayoutMode.ScenarioCharacterLayoutMode.DefaultMode;
			SpecialSE = new ScenarioCueElementSound();
			Bgm = new ScenarioCueElementSound();
			Background = string.Empty;
		}
	}
}
