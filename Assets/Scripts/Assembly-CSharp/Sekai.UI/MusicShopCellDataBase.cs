using CP;

namespace Sekai.UI
{
	public abstract class MusicShopCellDataBase : IMusicShopCellData
	{
		protected global::Sekai.MasterResourceBox resourceBox;

		public abstract long PublishedAt { get; }

		public global::Sekai.MasterMusicAllModel MusicAll { get; set; }

		

		public bool IsNew { get; set; }

		public int ShopId { get; set; }

		

		

		public global::Sekai.MusicDifficulty SelectedMusicDifficulty { get; set; }

		public global::Sekai.MasterMusicDifficultyModel MasterMusicDifficulty => MusicAll.GetMasterMusicDifficulty(SelectedMusicDifficulty);

		
	}
}
