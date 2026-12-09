using System.Collections.Generic;
using Sekai.ApiData;

namespace Sekai
{
	public class MusicSelectMusicCustomScoreData
	{
		public readonly int MusicId;

		

		

		public MusicSelectMusicCustomScoreData(int musicId)
		{
			MusicId = musicId;
			
			
		}

		public bool HasSelectedCustomMusicScore(MusicDifficulty difficulty)
		{
			
			return false;
		}

		public bool HasSelectableCustomMusicScore(MusicDifficulty difficulty)
		{
			
			return false;
		}
	}
}
