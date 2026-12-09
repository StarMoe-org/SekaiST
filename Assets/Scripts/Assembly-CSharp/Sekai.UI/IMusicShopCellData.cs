namespace Sekai.UI
{
	public interface IMusicShopCellData
	{
		global::Sekai.MasterMusicAllModel MusicAll { get; set; }

		

		bool IsNew { get; set; }

		int ShopId { get; set; }

		

		

		global::Sekai.MusicDifficulty SelectedMusicDifficulty { get; set; }

		global::Sekai.MasterMusicDifficultyModel MasterMusicDifficulty { get; }

		long PublishedAt { get; }

		
	}
}
