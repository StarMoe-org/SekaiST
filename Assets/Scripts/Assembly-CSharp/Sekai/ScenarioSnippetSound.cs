using System;

namespace Sekai
{
	[global::System.SerializableAttribute]
	public class ScenarioSnippetSound
	{
		public enum SoundPlayMode
		{
			CrossFade,
			Stack,
			SpecialSePlay,
			Stop,
			BgmVolume,
			BgmAisacVolume,
			BgmAisacIndex
		}

		public SoundPlayMode PlayMode;

		public string Bgm;

		public string Se;

		public float Volume;

		public string SeBundleName;

		public float Duration;

		public int BgmBlockIndex;
	}
}
