using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using ReSekai;
using D = ReSekai.ReSekaiDownloads;
using P = ReSekai.ReSekaiDownloadsPage;

namespace Sekai.STPlayer
{
	/// <summary>
	/// What SekaiST downloads ahead (<see cref="ReSekaiDownloads"/>): stories, whole or some episodes of them. The files are
	/// worked out from the story data with the game's own functions (ScreenLayerScenario.LoadScenarioSceneDataAsync).
	/// </summary>
	public static class STDownloads
	{
		public const string Story = "story";

		private const string All = "episodes=all", Some = "episodes=";

		private static AssetBundleManager Bundles => CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;

		private static string Key(STGroup g) => g.Category.ToString().ToLowerInvariant() + "-" + g.Id;

		public static D.Item Find(STGroup g) => D.Find(Story, Key(g));

		public static STGroup GroupOf(string key)
		{
			string[] parts = (key ?? string.Empty).Split('-');
			if (parts.Length != 2 || !Enum.TryParse(parts[0], true, out STCategory category) || !int.TryParse(parts[1], out int id)) return null;
			return category == STCategory.Studio ? null : STCatalog.Groups(category).FirstOrDefault(g => g.Id == id);
		}

		/// <summary>The episodes there are files for: a few old stories are in the tables only.</summary>
		private static List<STEpisode> Available(STGroup g) => g.Episodes.Where(e => Bundles.ExistsBundleFile(e.Bundle)).ToList();

		/// <summary>Null for the user's own stories, which are files here already, and for none of the episodes.</summary>
		public static D.Item StoryItem(STGroup g, IEnumerable<STEpisode> episodes = null)
		{
			if (g == null || g.Category == STCategory.Studio) return null;
			List<STEpisode> there = Available(g), some = (episodes ?? there).Intersect(there).OrderBy(e => e.Index).ToList();
			if (some.Count == 0) return null;
			bool all = some.Count == there.Count;
			string kind = STCatalog.CategoryNames[(int)g.Category];
			return new D.Item
			{
				// Several characters have a card of the same name.
				kind = Story, key = Key(g), title = g.Category == STCategory.Card ? $"{g.Title}（{g.Sub}）" : g.Title,
				note = kind + (all ? $" · 共 {there.Count} 话" : $" · {there.Count} 话中的 {some.Count} 话"),
				options = all ? All : Some + string.Join(",", some.Select(e => e.Id))
			};
		}

		public static List<STEpisode> Episodes(D.Item item)
		{
			STGroup g = GroupOf(item?.key);
			if (g == null) return new List<STEpisode>();
			if (item.options == All || item.options?.StartsWith(Some, StringComparison.Ordinal) != true) return Available(g);
			var ids = new HashSet<string>(item.options.Substring(Some.Length).Split(','));
			return g.Episodes.Where(e => ids.Contains(e.Id.ToString())).ToList();
		}

		public static async UniTask<List<string>> List(D.Item item, Func<List<string>, UniTask> fetch, CancellationToken ct)
		{
			List<STEpisode> episodes = Episodes(item);
			if (episodes.Count == 0) throw new Exception("没有这个剧情");
			// The story data says what the rest is; the episodes of a story share a bundle or two.
			List<string> data = episodes.Select(e => e.Bundle).Where(Bundles.ExistsBundleFile).Distinct().ToList();
			if (data.Count == 0) throw new Exception("资源清单中没有这个剧情的文件");
			await fetch(data);
			ct.ThrowIfCancellationRequested();
			// A card's story is in the bundle of its pictures: converted on worker threads, not while it is opened below.
			await ReSekaiBundlePatcher.PrepareAsync(data.Select(Bundles.GetServerBundlePath).Where(p => p != null).ToList(), null, ct);
			// The game's menu sounds: the scene loads them on the way to every story.
			var names = new HashSet<string>(data) { AssetBundleNames.MENU_SE_NAME };
			// Each opened once: they are counted, and closed once below.
			var open = new Dictionary<string, AssetBundleLoader>();
			try
			{
				foreach (STEpisode e in episodes)
				{
					if (!data.Contains(e.Bundle)) continue;
					if (!open.TryGetValue(e.Bundle, out AssetBundleLoader loader)) open.Add(e.Bundle, loader = AssetManager.LoadAssetBundle(e.Bundle));
					ScenarioSceneData scenario = loader != null && loader.ExistsAsset(e.ScenarioId) ? loader.LoadResource<ScenarioSceneData>(e.ScenarioId) : null;
					if (scenario == null) throw new Exception($"无法读取「{e.Title}」的剧情数据");
					await AddEpisodeAsync(names, e, scenario, fetch);
					ct.ThrowIfCancellationRequested();
				}
			}
			finally
			{
				foreach (string bundle in open.Keys) AssetManager.Dispose(bundle);
			}
			return names.ToList();
		}

		/// <summary>
		/// A card's story data is in the bundle of the card's pictures (2 to 3 MB each, 2.9 GB for all): neither fetched
		/// nor converted to tell a size. Sure are that bundle, the voices and the sounds every story loads.
		/// </summary>
		public static List<string> Rough(D.Item item)
		{
			List<STEpisode> episodes = Episodes(item);
			List<string> data = episodes.Select(e => e.Bundle).Where(Bundles.ExistsBundleFile).Distinct().ToList();
			// The other stories have a bundle of a few KB for it; and here and ready to be opened, the list costs nothing either.
			if (GroupOf(item.key)?.Category != STCategory.Card || data.All(b => D.IsHere(b) && ReSekaiBundlePatcher.IsPrepared(Bundles.GetServerBundlePath(b)))) return null;
			return data.Concat(episodes.Select(e => e.Voice).Where(v => !string.IsNullOrEmpty(v) && Bundles.ExistsBundleFile(v)))
				.Append(AssetBundleNames.MENU_SE_NAME).Append(AssetBundleNames.GetScenarioSEName("se_pack00001")).Append(AssetBundleNames.GetScenarioSEName("se_pack00001_b"))
				.Where(Bundles.ExistsBundleFile).Distinct().ToList();
		}

		private static AssetManager AssetManager => CP.SingletonMonoBehaviour<AssetManager>.Instance;

		/// <summary>What the story screen downloads for an episode, in its own steps.</summary>
		private static async UniTask AddEpisodeAsync(HashSet<string> names, STEpisode e, ScenarioSceneData scenario, Func<List<string>, UniTask> fetch)
		{
			if (!string.IsNullOrEmpty(scenario.EpisodeMusicVideoId))
			{
				// An MV inside the story: its data bundle says which cuts there are.
				MasterDataManager master = CP.SingletonMonoBehaviour<MasterDataManager>.Instance;
				MasterEpisodeMusicVideoCostume costume = master.GetMasterEpisodeMusicVideoCostume(scenario.EpisodeMusicVideoId);
				MasterMusicVocal vocal = costume != null ? master.GetMasterMusicVocal(costume.musicVocalId) : null;
				if (vocal != null)
				{
					string video = AssetBundleNames.GetMusicVideoDataBundleName(vocal.musicId);
					await fetch(new List<string> { video });
					names.Add(video);
					names.UnionWith(ScenarioUtility.CreateEpisodeMusicVideoPreDownloadAssetBundleNameList(scenario));
				}
			}
			var info = new ScenarioAssetInfo();
			info.CreateData(scenario, ScreenLayerScenario.PlayScenarioType.Normal);
			info.AddUniqueScenarioSeData(e.Bundle);
			if (!string.IsNullOrEmpty(e.Voice) && Bundles.ExistsBundleFile(e.Voice)) info.AddVoicePackData(e.Voice);
			info.FinalizeData();
			names.UnionWith(info.DownloadFiles.Where(n => !string.IsNullOrEmpty(n)));
			// A background that plays a movie names it in its prefab (CollectBackgroundMovieBundleNames); all of them (three in
			// 7.2.0) name the movie like themselves, so the background need not be here to know.
			const string backgrounds = "scenario/background/";
			names.UnionWith(info.DownloadFiles.Where(n => n != null && n.StartsWith(backgrounds, StringComparison.Ordinal)).Select(n => AssetBundleNames.GetScenarioMovieName(n.Substring(backgrounds.Length))).Where(Bundles.ExistsBundleFile));
		}

		public static D.Item Make(string kind, string key) => kind == Story ? StoryItem(GroupOf(key)) : null;

		/// <summary>Stories played before there was a queue: the episodes whose voices are here.</summary>
		public static IEnumerable<D.Item> PlayedBefore()
		{
			return Enumerable.Range(0, (int)STCategory.Studio).SelectMany(c => STCatalog.Groups((STCategory)c))
				.Select(g => StoryItem(g, g.Episodes.Where(Played))).Where(i => i != null).ToList();
		}

		private static bool Played(STEpisode e) => !string.IsNullOrEmpty(e.Voice) && Bundles.ExistsBundleFile(e.Voice) && D.IsHere(e.Voice);

		/// <summary>批量下载's ranges; the list page says which stories it lists.</summary>
		public static P.Batch[] Batches(Func<IEnumerable<STGroup>> shown, Func<string> shownName)
		{
			List<D.Item> Stories(IEnumerable<STGroup> list) => list.Select(g => StoryItem(g)).Where(i => i != null).ToList();
			P.Range Kind(STCategory c, string name) => new P.Range { Name = () => name, Items = () => Stories(STCatalog.Groups(c)) };
			return new[]
			{
				new P.Batch
				{
					Name = "剧情", Unit = "个", Nothing = "这个范围里的剧情都已下载或在队列里",
					Ranges = new[]
					{
						new P.Range { Name = () => "剧情页当前列表" + shownName(), Items = () => Stories(shown()) },
						Kind(STCategory.Unit, "全部主线剧情"), Kind(STCategory.Event, "全部活动剧情"),
						Kind(STCategory.Card, "全部卡面剧情"), Kind(STCategory.Special, "全部特别剧情")
					}
				}
			};
		}
	}
}
