using System;

namespace Sekai
{
	[global::System.SerializableAttribute]
	public class ScenarioSnippetTalkVoice
	{
		public int Character2dId;

		public string VoiceId;

		public float Volume;

		public ScenarioSnippetTalkVoice(int character2dId, string voiceId, float volume)
		{
			VoiceId = voiceId;
			Character2dId = character2dId;
			Volume = volume;
		}
	}
}
