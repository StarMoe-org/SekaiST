using CP;

namespace Sekai.UI
{
	public class MusicShopCellViewData : MusicShopCellDataBase
	{
		public override long PublishedAt => MusicAll.Music.PublishedAt;

		public global::Sekai.MasterMusicCollaboration MusicCollaboration { get; private set; }

		
	}
}
