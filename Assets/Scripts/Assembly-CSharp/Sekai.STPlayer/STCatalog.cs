using System;
using System.Collections.Generic;
using System.Linq;

namespace Sekai.STPlayer
{
	/// <summary>The story kinds of the start panel, in its order.</summary>
	public enum STCategory
	{
		Unit,
		Event,
		Card,
		Special,
		Profile,
		/// <summary>Moesekai Story Studio stories (.msk) from the Studio folder.</summary>
		Studio
	}

	/// <summary>One playable episode: what ScreenLayerScenario.SetupScenario needs, named the way the game names it.</summary>
	public sealed class STEpisode
	{
		public StoryType Type;

		/// <summary>The master id of the episode (card episode id; the character id for a profile).</summary>
		public int Id;

		/// <summary>Short label before the title: 第 1 话, 前篇…</summary>
		public string Label;

		public string Title;

		public string ScenarioId;

		/// <summary>The scenario bundle (several episodes share one).</summary>
		public string Bundle;

		/// <summary>The voice bundle; whether it exists is checked against the manifest at play time.</summary>
		public string Voice;

		/// <summary>Special stories go through SetupScenario(MasterSpecialStoryEpisode) (skip flag, exit sound).</summary>
		public MasterSpecialStoryEpisode Special;

		/// <summary>A Moesekai Story Studio story (.msk) instead of a game episode; each play opens a new session.</summary>
		public Msk.MskStory Msk;

		/// <summary>The .msk file, read again at each play so changes made in Studio show.</summary>
		public string MskPath;

		public STGroup Group;

		/// <summary>Position in its group.</summary>
		public int Index;

		public STEpisode Next => Group != null && Index + 1 < Group.Episodes.Count ? Group.Episodes[Index + 1] : null;
	}

	/// <summary>Episodes that belong together: a unit story chapter, an event, a card, a special story, the profiles.</summary>
	public sealed class STGroup
	{
		public STCategory Category;

		/// <summary>Master id of the chapter, event story, card or special story (0 for the profiles).</summary>
		public int Id;

		public string Title;

		/// <summary>Second line: unit, event period, character…</summary>
		public string Sub;

		/// <summary>Text the search looks in besides the title.</summary>
		public string Search;

		public readonly List<STEpisode> Episodes = new List<STEpisode>();
	}

	/// <summary>
	/// Every story in the master data, grouped for the start panel. Bundle names come from the game's own AssetBundleNames
	/// calls at the places that start each kind (ScenarioUtility.GetEpisodeInfo for unit and event stories,
	/// ScreenLayerCardDetail for card stories, CharacterProfileContent for profiles, SetupScenario(MasterSpecialStoryEpisode)).
	/// </summary>
	public static class STCatalog
	{
		public static readonly string[] CategoryNames = { "主线", "活动", "卡面", "特别", "角色", "Studio" };

		private static readonly Dictionary<string, string> UnitNames = new Dictionary<string, string>
		{
			{ "piapro", "VIRTUAL SINGER" },
			{ "light_sound", "Leo/need" },
			{ "idol", "MORE MORE JUMP!" },
			{ "street", "Vivid BAD SQUAD" },
			{ "theme_park", "ワンダーランズ×ショウタイム" },
			{ "school_refusal", "25時、ナイトコードで。" }
		};

		private static readonly Dictionary<STCategory, List<STGroup>> groups = new Dictionary<STCategory, List<STGroup>>();

		private static MasterDataManager M => CP.SingletonMonoBehaviour<MasterDataManager>.Instance;

		public static bool IsBuilt { get; private set; }

		public static int EpisodeCount { get; private set; }

		public static List<STGroup> Groups(STCategory category) => groups.TryGetValue(category, out List<STGroup> list) ? list : new List<STGroup>();

		public static string UnitName(string unit) => unit != null && UnitNames.TryGetValue(unit, out string name) ? name : unit ?? string.Empty;

		public static string CharacterName(int characterId)
		{
			MasterGameCharacter c = M.GetMasterGameCharacter(characterId);
			return c == null ? "?" : (c.firstName ?? string.Empty) + (c.givenName ?? string.Empty);
		}

		/// <summary>Reads the loaded master data; a kind whose tables are missing stays empty and is logged.</summary>
		public static void Build()
		{
			groups.Clear();
			Add(STCategory.Unit, UnitStories);
			Add(STCategory.Event, EventStories);
			Add(STCategory.Card, CardStories);
			Add(STCategory.Special, SpecialStories);
			Add(STCategory.Profile, Profiles);
			EpisodeCount = groups.Values.Sum(l => l.Sum(g => g.Episodes.Count));
			ScanStudio();
			IsBuilt = true;
		}

		/// <summary>
		/// The Studio kind: one group with the .msk files and bundles (.zip) in the Studio folder, newest first. The group is
		/// there even when the folder is empty, so the panel can say where to put them.
		/// </summary>
		public static void ScanStudio()
		{
			string folder = Msk.MskFile.Folder;
			var g = new STGroup { Category = STCategory.Studio, Id = 1, Title = "Story Studio 剧本", Sub = Msk.MskFile.Shown(folder) };
			int broken = 0;
			try
			{
				System.IO.Directory.CreateDirectory(folder);
				var files = new System.IO.DirectoryInfo(folder).GetFiles()
					.Where(f => f.Extension.Equals(".msk", StringComparison.OrdinalIgnoreCase) || f.Extension.Equals(".zip", StringComparison.OrdinalIgnoreCase))
					.OrderByDescending(f => f.LastWriteTimeUtc);
				foreach (System.IO.FileInfo f in files)
				{
					try
					{
						STEpisode e = Msk.MskFile.Episode(f.FullName);
						e.Label = f.Extension.Equals(".zip", StringComparison.OrdinalIgnoreCase) ? "剧本包" : "剧本";
						e.Group = g;
						e.Index = g.Episodes.Count;
						g.Episodes.Add(e);
					}
					catch (Exception ex)
					{
						broken++;
						UnityEngine.Debug.LogWarning($"[SekaiST] {f.Name}: {ex.Message}");
					}
				}
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError($"[SekaiST] studio folder: {ex}");
			}
			if (broken > 0) g.Sub = $"{broken} 个文件无法读取 · {Msk.MskFile.Shown(folder)}";
			groups[STCategory.Studio] = new List<STGroup> { g };
		}

		private static void Add(STCategory category, Func<IEnumerable<STGroup>> build)
		{
			var list = new List<STGroup>();
			try
			{
				foreach (STGroup g in build())
				{
					if (g.Episodes.Count == 0) continue;
					g.Category = category;
					for (int i = 0; i < g.Episodes.Count; i++)
					{
						g.Episodes[i].Group = g;
						g.Episodes[i].Index = i;
					}
					list.Add(g);
				}
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError($"[SekaiST] catalog {category}: {ex}");
			}
			groups[category] = list;
		}

		/// <summary>The groups whose title, second line or episode titles contain the query (or an id that equals it).</summary>
		public static List<STGroup> Find(STCategory category, string query)
		{
			query = (query ?? string.Empty).Trim();
			List<STGroup> all = Groups(category);
			if (query.Length == 0) return all.ToList();
			return all.Where(g => g.Id.ToString() == query || Has(g.Title, query) || Has(g.Sub, query) || Has(g.Search, query)
				|| g.Episodes.Any(e => Has(e.Title, query))).ToList();
		}

		private static bool Has(string text, string query) => !string.IsNullOrEmpty(text) && text.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;

		/// <summary>The episode of that kind and master id.</summary>
		public static STEpisode Find(StoryType type, int id)
		{
			foreach (List<STGroup> list in groups.Values)
			{
				foreach (STGroup g in list)
				{
					foreach (STEpisode e in g.Episodes)
					{
						if (e.Type == type && e.Id == id) return e;
					}
				}
			}
			return null;
		}

		// ------------------------------------------------------------------ kinds

		/// <summary>
		/// Unit stories, one group per chapter. ScenarioUtility.GetEpisodeInfo takes the bundle of the unit story of the
		/// episode's group (its first chapter), not the chapter's own field.
		/// </summary>
		private static IEnumerable<STGroup> UnitStories()
		{
			Dictionary<string, MasterUnitStory> map = M.GetMasterUnitStoryMap();
			if (map == null) yield break;
			foreach (KeyValuePair<string, MasterUnitStory> pair in map.OrderBy(p => p.Value.seq))
			{
				foreach (MasterUnitStoryChapter chapter in (pair.Value.chapters ?? new MasterUnitStoryChapter[0]).OrderBy(c => c.chapterNo))
				{
					var g = new STGroup { Id = chapter.id, Title = chapter.title, Sub = UnitName(chapter.unit), Search = chapter.unit };
					foreach (MasterUnitStoryEpisode e in (chapter.episodes ?? new MasterUnitStoryEpisode[0]).OrderBy(e => e.episodeNo))
					{
						MasterUnitStoryEpisodeGroup group = M.GetMasterUnitStoryEpisodeGroup(e.unitStoryEpisodeGroupId);
						MasterUnitStory story = group != null ? M.GetMasterUnitStory(group.unit) : pair.Value;
						string bundle = story?.chapters != null && story.chapters.Length > 0 ? story.chapters[0].assetbundleName : chapter.assetbundleName;
						g.Episodes.Add(new STEpisode
						{
							Type = StoryType.unit_story,
							Id = e.id,
							Label = string.IsNullOrEmpty(e.episodeNoLabel) ? e.episodeNo.ToString() : e.episodeNoLabel,
							Title = e.title,
							ScenarioId = e.scenarioId,
							Bundle = AssetBundleNames.GetUnitStoryScenarioBundleName(bundle),
							Voice = AssetBundleNames.GetUnitStoryVoiceBundleName(e.scenarioId)
						});
					}
					yield return g;
				}
			}
		}

		/// <summary>Event stories of events that have started, newest first.</summary>
		private static IEnumerable<STGroup> EventStories()
		{
			long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
			var stories = new List<(MasterEventStory story, MasterEvent ev)>();
			foreach (MasterEventStory s in M.GetMasterEventStories() ?? new MasterEventStory[0])
			{
				MasterEvent ev = M.GetMasterEvent(s.eventId);
				if (ev != null && ev.startAt > now) continue;
				stories.Add((s, ev));
			}
			foreach ((MasterEventStory s, MasterEvent ev) in stories.OrderByDescending(x => x.ev?.startAt ?? 0L).ThenByDescending(x => x.story.eventId))
			{
				var g = new STGroup
				{
					Id = s.id,
					Title = ev?.name ?? $"活动 {s.eventId}",
					Sub = ev != null ? $"活动 {s.eventId} · {DateTimeOffset.FromUnixTimeMilliseconds(ev.startAt).ToOffset(TimeSpan.FromHours(9)):yyyy-MM-dd}" : $"活动 {s.eventId}",
					Search = s.outline
				};
				string bundle = AssetBundleNames.GetEventStoryScenarioName(s.assetbundleName);
				foreach (EventStoryEpisode e in (s.eventStoryEpisodes ?? new EventStoryEpisode[0]).OrderBy(e => e.episodeNo))
				{
					g.Episodes.Add(new STEpisode
					{
						Type = StoryType.event_story,
						Id = e.id,
						Label = e.episodeNo.ToString(),
						Title = e.title,
						ScenarioId = e.scenarioId,
						Bundle = bundle,
						Voice = AssetBundleNames.GetEventStoryVoiceBundleName(e.scenarioId)
					});
				}
				yield return g;
			}
		}

		/// <summary>Card side stories (前篇・后篇), one group per released card, newest first.</summary>
		private static IEnumerable<STGroup> CardStories()
		{
			long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
			Dictionary<int, MasterCardEpisode> map = M.GetMasterCardEpisodeMap();
			if (map == null) yield break;
			foreach (IGrouping<int, MasterCardEpisode> byCard in map.Values.GroupBy(e => e.cardId))
			{
				MasterCard card = M.GetMasterCard(byCard.Key);
				if (card == null || card.releaseAt > now) continue;
				string who = CharacterName(card.characterId);
				var g = new STGroup { Id = card.id, Title = card.prefix, Sub = who, Search = who };
				string bundle = AssetBundleNames.GetCardStoryScenarioBundleName(card.assetbundleName);
				foreach (MasterCardEpisode e in byCard.OrderBy(e => e.CardEpisodePartType).ThenBy(e => e.id))
				{
					g.Episodes.Add(new STEpisode
					{
						Type = StoryType.card_story,
						Id = e.id,
						Label = e.CardEpisodePartType == CardEpisodePartType.first_part ? "前篇" : "后篇",
						Title = e.title,
						ScenarioId = e.scenarioId,
						Bundle = bundle,
						Voice = AssetBundleNames.GetCardStoryVoiceBundleName(e.scenarioId)
					});
				}
				yield return g;
			}
		}

		/// <summary>Special stories (anniversaries, collaborations…), newest first; the master has no title of its own.</summary>
		private static IEnumerable<STGroup> SpecialStories()
		{
			long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
			Dictionary<int, MasterSpecialStory> map = M.GetMasterSpecialStoryMap();
			if (map == null) yield break;
			foreach (MasterSpecialStory s in map.Values.Where(s => s.startAt <= now).OrderByDescending(s => s.startAt).ThenByDescending(s => s.id))
			{
				MasterSpecialStoryEpisode[] episodes = (s.episodes ?? new MasterSpecialStoryEpisode[0]).OrderBy(e => e.episodeNo).ToArray();
				var g = new STGroup
				{
					Id = s.id,
					Title = episodes.Length > 0 ? episodes[0].title : $"特别剧情 {s.id}",
					Sub = $"特别剧情 {s.id} · {DateTimeOffset.FromUnixTimeMilliseconds(s.startAt).ToOffset(TimeSpan.FromHours(9)):yyyy-MM-dd}"
				};
				foreach (MasterSpecialStoryEpisode e in episodes)
				{
					g.Episodes.Add(new STEpisode
					{
						Type = StoryType.special_story,
						Id = e.id,
						Label = e.episodeNo.ToString(),
						Title = e.title,
						ScenarioId = e.scenarioId,
						Bundle = AssetBundleNames.GetSpecialStoryScenarioBundleName(e.assetbundleName),
						Voice = AssetBundleNames.GetSpecialStoryVoiceBundleName(e.scenarioId),
						Special = e
					});
				}
				yield return g;
			}
		}

		/// <summary>The self-introduction of each character (CharacterProfileContent), one group.</summary>
		private static IEnumerable<STGroup> Profiles()
		{
			var g = new STGroup { Id = 0, Title = "角色自我介绍", Sub = "角色档案" };
			foreach (MasterCharacterProfile p in (M.GetMasterCharacterProfileList() ?? new List<MasterCharacterProfile>()).OrderBy(p => p.characterId))
			{
				if (string.IsNullOrEmpty(p.scenarioId)) continue;
				g.Episodes.Add(new STEpisode
				{
					Type = StoryType.character_profile_story,
					Id = p.characterId,
					Label = p.characterId.ToString(),
					Title = CharacterName(p.characterId),
					ScenarioId = p.scenarioId,
					Bundle = AssetBundleNames.GetProfileStoryScenarioBundleName(),
					Voice = AssetBundleNames.GetProfileStoryVoiceBundleName(p.scenarioId)
				});
			}
			yield return g;
		}
	}
}
