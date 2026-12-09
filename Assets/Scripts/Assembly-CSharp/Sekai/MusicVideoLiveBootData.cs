using System;
using System.Collections.Generic;
using CP;

namespace Sekai
{
	public class MusicVideoLiveBootData : LiveBootDataBase
	{
		public MusicVideoFromEnter FromEnter { get; set; }

		public MusicVideoLiveBootData(int musicId, string difficulty, int vocalId, int deckId, int[] formationIndexes, MusicVideoFromEnter fromEnter, bool isOriginalMember = false, bool is6MemberMv = false)
			: base(musicId, difficulty, vocalId, deckId, LiveType.solo, LiveMusicData.CollaborationModeState.Off, is6MemberMv)
		{
			LivePlayMode = LivePlayMode.MusicVideo;
			FromEnter = fromEnter;
			MVQualityType qualityType = LiveSettingData.LoadFromStorage().QualityType;
			LiveDeckData deckData = DeckData;
			MVQualityType = qualityType;
			deckData.AttachFormationInfo(formationIndexes);
			LiveModelData = ((!isOriginalMember) ? new LiveModelData(DeckData) : new LiveModelData(isOriginalMember: true));
		}

		public MusicVideoLiveBootData(int musicId, int vocalId, int[] characterIds, MusicVideoFromEnter fromEnter)
			: base(musicId, "easy", vocalId, LiveType.solo, LiveMusicData.CollaborationModeState.Off)
		{
			LivePlayMode = LivePlayMode.MusicVideo;
			FromEnter = MusicVideoFromEnter.Scenario;
			MVQualityType = LiveSettingData.LoadFromStorage().QualityType;
			global::System.Collections.Generic.List<global::Sekai.LiveCharacterModelData> list = new global::System.Collections.Generic.List<global::Sekai.LiveCharacterModelData>();
			MasterDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
			int num = characterIds.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				uint num3 = (uint)num;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (instance is null)
					{
						throw new global::System.NullReferenceException();
					}
					list.Add(new LiveCharacterModelData(instance.GetCharacter3D(characterIds[(nint)num2])));
					int num4 = characterIds.Length;
					if (num2 + 1L >= num4)
					{
						break;
					}
					num2++;
					num3 = (uint)num4;
				}
				LiveModelData = new LiveModelData(list.ToArray());
			}
			else
			{
				LiveModelData = new LiveModelData(list.ToArray());
			}
		}

		public MusicVideoLiveBootData(int musicId, int vocalId, MasterEpisodeMusicVideoCostume episodeMaster, MusicVideoFromEnter fromEnter)
			: base(musicId, "easy", vocalId, LiveType.solo, LiveMusicData.CollaborationModeState.Off)
		{
			LivePlayMode = LivePlayMode.MusicVideo;
			FromEnter = MusicVideoFromEnter.Scenario;
			MVQualityType = LiveSettingData.LoadFromStorage().QualityType;
			MasterDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
			int[] episodeMusicVideoCostumeCharacter3DIdList = instance.GetEpisodeMusicVideoCostumeCharacter3DIdList(episodeMaster);
			global::System.Collections.Generic.List<global::Sekai.LiveCharacterModelData> list = new global::System.Collections.Generic.List<global::Sekai.LiveCharacterModelData>();
			if (episodeMusicVideoCostumeCharacter3DIdList.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					list.Add(new LiveCharacterModelData(instance.GetCharacter3D(episodeMusicVideoCostumeCharacter3DIdList[(nint)num])));
					if (num + 1L >= episodeMusicVideoCostumeCharacter3DIdList.Length)
					{
						break;
					}
					num++;
				}
				LiveModelData = new LiveModelData(list.ToArray());
			}
			else
			{
				LiveModelData = new LiveModelData(list.ToArray());
			}
		}

}
}
