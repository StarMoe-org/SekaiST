using System.Collections.Generic;
using Sekai.Live2D;

namespace Sekai
{
	public class ScenarioCueElementCharacter
	{
		public int LastSeaquenceId;

		public ScenarioSnippetCharacterLayout Layout;

		public global::System.Collections.Generic.Dictionary<string, global::Sekai.ScenarioCueElementCharacterModel> models;

		public ScenarioSnippetCharacterLayout.LayoutDepthType DepthType;

		public global::Sekai.Live2D.ScenarioModelView.DisplayStatus DisplayStatus;

		public ScenarioCueElementCharacter()
		{
			LastSeaquenceId = 0;
			Layout = null;
			models = new global::System.Collections.Generic.Dictionary<string, global::Sekai.ScenarioCueElementCharacterModel>();
			DepthType = ScenarioSnippetCharacterLayout.LayoutDepthType.None;
			DisplayStatus = global::Sekai.Live2D.ScenarioModelView.DisplayStatus.NoneAppear;
		}
	}
}
