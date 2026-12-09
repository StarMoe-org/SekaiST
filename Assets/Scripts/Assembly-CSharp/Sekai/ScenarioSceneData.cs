using UnityEngine;

namespace Sekai
{
	public class ScenarioSceneData : global::UnityEngine.ScriptableObject
	{
		public string ScenarioId;

		public ScenarioCharacterResourceSet[] AppearCharacters;

		public ScenarioCharacterLayout[] FirstLayout;

		public string FirstBgm;

		public string EpisodeMusicVideoId;

		public string FirstBackground;

		public string FirstAisacValue;

		public ScenarioSnippetCharacterLayoutMode.ScenarioCharacterLayoutMode FirstCharacterLayoutMode;

		public ScenarioSnippet[] Snippets;

		public ScenarioSnippetTalk[] TalkData;

		public ScenarioSnippetCharacterLayout[] LayoutData;

		public ScenarioSnippetSpecialEffect[] SpecialEffectData;

		public ScenarioSnippetSound[] SoundData;

		public string[] NeedBundleNames;

		public string[] IncludeSoundDataBundleNames;

		public ScenarioSnippetCharacterLayoutMode[] ScenarioSnippetCharacterLayoutModes;
	}
}
