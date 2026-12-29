using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using ReSekai;
using G = ReSekai.ReSekaiGui;

namespace Sekai.STPlayer
{
	/// <summary>
	/// Start screen (Title.unity): sync master data and the manifest, pick a kind of story, a group (unit story chapter,
	/// event, card, special story, the profiles) and an episode, then play it on the game's own story screen.
	/// The frame, the sync state and the settings page are ReSekaiLauncher's, as in the other ReSekai apps.
	/// </summary>
	public class STBootDashboard : MonoBehaviour
	{
		private const float GroupRowHeight = 58f;
		private const float EpisodeRowHeight = 54f;
		private const string PrefCategory = "LAST_CATEGORY";
		private const string PrefGroup = "LAST_GROUP_";
		private const string PrefNext = "PLAY_NEXT";

		/// <summary>Bundles the OutGame screens load synchronously; fetched before entering (as SekaiMV).</summary>
		private static readonly string[] PreloadPrefixes = { "font/", "ui/" };

		private static bool started;

		private ReSekaiLauncher launcher;
		private bool ready;
		private STCategory category;
		private string search = string.Empty;
		private string shownFor;
		private STCategory shownCategory;
		private readonly List<STGroup> shown = new List<STGroup>();
		private STGroup group;
		private Vector2 listScroll;
		private Vector2 episodeScroll;
		private bool playNext;

		/// <summary>
		/// The game's SceneEntryPoint.Awake loads the built-in wordings before it creates the singletons
		/// (ApplicationLogger reads its format strings when it starts). Title.unity has no SceneEntryPoint.
		/// </summary>
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void LoadBuiltInWordings()
		{
			WordingManager.Init();
		}

		private void Awake()
		{
			launcher = new ReSekaiLauncher(new ReSekaiLauncher.Host
			{
				Page = "剧情",
				MasterUrl = () => EnvironmentConfig.MasterDataBaseUrl,
				SetMasterUrl = url => EnvironmentConfig.MasterDataBaseUrl = url,
				SourceNames = EnvironmentConfig.MasterDataSourceNames,
				SourceUrls = EnvironmentConfig.MasterDataSourceUrls,
				Sync = force => SyncAsync(force, true).Forget(),
				CacheCleaned = () => CP.SingletonMonoBehaviour<AssetBundleManager>.Instance.ClearCache(),
				RemoteCan = "查找剧情、播放（含 Story Studio 剧本）、录制视频、导出剧本、截图、点按翻页",
				Downloads = new ReSekaiDownloadsPage.App
				{
					Unit = "个", Noun = "剧情", Playing = "播放剧情时",
					Shares = "和其他剧情共用的文件会保留。", Keeps = "播放时会重新下载。", LooseNote = "播放和取消的下载留下的",
					Queue = new ReSekaiDownloads.Host
					{
						List = STDownloads.List, Rough = STDownloads.Rough,
						Keep = name => PreloadPrefixes.Any(p => name.StartsWith(p, System.StringComparison.Ordinal))
					},
					Make = STDownloads.Make,
					Batches = STDownloads.Batches(() => shown.Count > 0 ? shown : STCatalog.Groups(category), () => category == STCategory.Studio ? string.Empty : $"（{STCatalog.CategoryNames[(int)category]}）")
				}
			});
			download = new ReSekaiDownloadButton(launcher);
		}

		private ReSekaiDownloadButton download;

		/// <summary>After a sync and on every return: what is here, and once what was played before there was a queue.</summary>
		private async UniTaskVoid CheckDownloadsAsync(STEpisode played)
		{
			await ReSekaiDownloads.CheckAsync();
			await ReSekaiDownloads.AdoptAsync(STDownloads.PlayedBefore);
			// The episode just played was downloaded by the story screen itself.
			ReSekaiDownloads.Item item = launcher.Downloads == null || played?.Group == null || STDownloads.Find(played.Group) != null ? null : STDownloads.StoryItem(played.Group, new[] { played });
			if (item == null) return;
			await ReSekaiDownloads.ListAsync(item, CancellationToken.None);
			ReSekaiDownloads.Adopt(item);
		}

		private void Start()
		{
			Screen.sleepTimeout = SleepTimeout.NeverSleep;
			category = (STCategory)Mathf.Clamp(PlayerPrefs.GetInt(PrefCategory, 0), 0, STCatalog.CategoryNames.Length - 1);
			playNext = PlayerPrefs.GetInt(PrefNext, 0) == 1;
			if (started && STCdn.IsReady)
			{
				// Back from a story: everything is still loaded.
				ready = true;
				// The mirror route never sets the game's bundle address: a finished sync is what counts there.
				bool online = ReSekaiSource.Mirror ? STCdn.Last != null : !string.IsNullOrEmpty(EnvironmentConfig.AssetBundleUrlBase);
				launcher.Net = online ? ReSekaiLauncher.NetState.Online : ReSekaiLauncher.NetState.Offline;
				RestoreGroup();
				CheckDownloadsAsync(string.IsNullOrEmpty(STLaunch.LastError) ? STLaunch.Last : null).Forget();
				if (!string.IsNullOrEmpty(STLaunch.LastError)) launcher.Status = STLaunch.LastError;
				return;
			}
			started = true;
			SyncAsync(false, false).Forget();
		}

		private void OnDestroy()
		{
			launcher.Dispose();
		}

		private void Update()
		{
			if (Input.GetKeyDown(KeyCode.Escape)) launcher.Back();
			ShowRecording();
			string imported = Msk.MskFile.TakeImport();
			if (imported != null)
			{
				if (imported.Length > 0) launcher.Status = imported;
				if (category == STCategory.Studio) RestoreGroup();
			}
		}

		// ------------------------------------------------------------------ work

		private void SetStatus(string text)
		{
			launcher.Status = text;
		}

		/// <summary>
		/// The sync was asked for by the user (the chip, the menu): its success is said in a message. That of a start is
		/// not (the header says 已同步), so no message lies over the top of the page each time the app opens; going
		/// offline, a failure or a warning is always said. As SekaiMV does.
		/// </summary>
		private bool syncAsked;

		private async UniTaskVoid SyncAsync(bool forceCookie, bool asked)
		{
			syncAsked = asked;
			await launcher.Run("正在同步", true, ct => SyncCore(forceCookie, ct));
		}

		private async UniTask SyncCore(bool forceCookie, CancellationToken ct)
		{
			ready = false;
			bool online = await STCdn.SyncAsync(forceCookie, SetStatus, ct);
			if (online)
			{
				launcher.Net = ReSekaiLauncher.NetState.Online;
			}
			else
			{
				ct.ThrowIfCancellationRequested();
				string why = launcher.Status;
				if (!await STCdn.LoadCachedAsync(SetStatus))
				{
					launcher.Net = ReSekaiLauncher.NetState.Failed;
					launcher.Status = why + "（首次使用需要联网）";
					return;
				}
				launcher.Net = ReSekaiLauncher.NetState.Offline;
				launcher.Status = "离线：仅可播放已下载的剧情。" + why;
			}
			// What TitleController did after loading master data: UI texts come from the wordings table.
			WordingManager.Init();
			WordingManager.AddMasterWording();
			STMock.Use(STCdn.MasterDir(EnvironmentConfig.VersionData.DataVersion));
			STCatalog.Build();
			RestoreGroup();
			if (online)
			{
				await PreloadAsync(ct);
				launcher.SetStatus($"就绪  数据 {EnvironmentConfig.VersionData.DataVersion}  {STCatalog.EpisodeCount} 话", syncAsked);
			}
			ready = true;
			CheckDownloadsAsync(null).Forget();
			STRecorder.StartFromCommandLine();
		}

		private async UniTask PreloadAsync(CancellationToken ct)
		{
			AssetBundleManager bundles = CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;
			List<string> names = bundles.GetServerBundleNamesStartingWith(PreloadPrefixes);
			List<string> missing = STCdn.GetMissingBundles(names);
			if (missing.Count > 0)
			{
				await STCdn.DownloadBundlesAsync(missing, (text, p) =>
				{
					launcher.Status = "下载基础资源 " + text;
					launcher.Progress = p * 0.8f;
				}, ct);
			}
			await ReSekaiBundlePatcher.PrepareAsync(STCdn.GetStoragePaths(names), (done, total) =>
			{
				launcher.Status = $"转换贴图 {done}/{total}（每个文件仅需转换一次）";
				launcher.Progress = 0.8f + 0.2f * done / Mathf.Max(1, total);
			}, ct);
		}

		private void SetCategory(STCategory value)
		{
			if (value == category) return;
			category = value;
			search = string.Empty;
			if (category == STCategory.Studio) STCatalog.ScanStudio();
			PlayerPrefs.SetInt(PrefCategory, (int)category);
			PlayerPrefs.Save();
			RestoreGroup();
		}

		/// <summary>The group last open in this kind, or its first.</summary>
		private void RestoreGroup()
		{
			shownFor = null;
			if (category == STCategory.Studio && STCatalog.IsBuilt) STCatalog.ScanStudio();
			List<STGroup> all = STCatalog.Groups(category);
			int id = PlayerPrefs.GetInt(PrefGroup + (int)category, int.MinValue);
			group = all.FirstOrDefault(g => g.Id == id) ?? all.FirstOrDefault();
			episodeScroll = Vector2.zero;
		}

		private void SelectGroup(STGroup g)
		{
			group = g;
			episodeScroll = Vector2.zero;
			PlayerPrefs.SetInt(PrefGroup + (int)category, g.Id);
			PlayerPrefs.Save();
		}

		/// <summary>Null when the episode starts, otherwise why not.</summary>
		private string Play(STEpisode episode, bool? next = null)
		{
			if (!ready || launcher.Busy)
			{
				return launcher.Busy ? "正在处理其他任务，请稍后再试" : "数据尚未同步完成，请稍后再试";
			}
			AssetBundleManager bundles = CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;
			if (episode.Msk == null && !bundles.ExistsBundleFile(episode.Bundle))
			{
				launcher.Status = $"资源清单中没有此话的剧情文件（{episode.Bundle}）";
				return launcher.Status;
			}
			STLaunch.PlayNext = next ?? playNext;
			STLaunch.RequestPlay(episode);
			return null;
		}

		/// <summary>One episode on its own (recording), the panel's toggle untouched. Null when it starts.</summary>
		public string PlayOnce(STEpisode episode) => Play(episode, false);

		private string recordShown;

		private bool exporting;

		/// <summary>The episode as a Story Studio script in the Studio folder.</summary>
		private void Export(STEpisode episode)
		{
			if (!ready || launcher.Busy || exporting) return;
			exporting = true;
			launcher.Status = $"正在导出「{episode.Title}」…";
			bool answered = false;
			void Done(string path, string error)
			{
				// Once: the guard answers as well when the export ended or threw without a word.
				if (answered) return;
				answered = true;
				exporting = false;
				if (error != null)
				{
					launcher.Status = "导出失败：" + error;
					return;
				}
				// Android: also in the shared Documents folder, where Story Studio in a browser can open it.
				string shared = Msk.MskFile.Publish(path);
				launcher.Status = "已导出 Studio 剧本：" + (shared ?? Msk.MskFile.Shown(path)) + "（可在 Studio 分类中直接播放）";
			}
			StartCoroutine(Guarded(Msk.MskExport.ExportEpisode(episode, Done), Done));
		}

		/// <summary>
		/// Runs the export so that it always answers: an exception inside a coroutine ends it without calling back, which
		/// left <see cref="exporting"/> set, every later export ignored and the status at 正在导出. The export answers
		/// through done itself; this answers only when it threw or ended without doing so.
		/// </summary>
		private static System.Collections.IEnumerator Guarded(System.Collections.IEnumerator run, System.Action<string, string> done)
		{
			while (true)
			{
				object step;
				try
				{
					if (!run.MoveNext()) break;
					step = run.Current;
				}
				catch (System.Exception ex)
				{
					Debug.LogException(ex);
					string why = ReSekaiErrors.Describe(ex);
					done(null, string.IsNullOrEmpty(why) ? ex.Message : why);
					yield break;
				}
				yield return step;
			}
			done(null, "导出未完成，请重试");
		}

		private void StartRecording(STEpisode episode)
		{
			if (!ready || launcher.Busy)
			{
				launcher.Status = launcher.Busy ? "正在处理其他任务，请稍后再试" : "数据尚未同步完成，请稍后再试";
				return;
			}
			string error = STRecorder.Begin(new STRecorder.Options { Episode = episode });
			launcher.Status = error ?? $"正在录制「{episode.Title}」：自动播放，速度快于实时；按 Esc 取消";
		}

		/// <summary>The recording's progress, then where the video went, on the panel's status line.</summary>
		private void ShowRecording()
		{
			if (STRecorder.Current != null)
			{
				launcher.Hold(STRecorder.Current.Status);   // mixing and muxing take a while after the story: keep it on screen
				return;
			}
			string result = STRecorder.LastResult;
			if (result == null || result == recordShown) return;
			recordShown = result;
			launcher.Status = result.StartsWith("错误") ? "录制失败：" + result.Substring(3) : "视频已保存：" + Msk.MskFile.Shown(result);
		}

		// ---- for the remote control (ReSekaiRemote)

		public bool IsBusy => launcher.Busy;

		public bool IsReady => ready;

		public string StatusLine => launcher.Status;

		public float Progress => launcher.Progress;

		/// <summary>The panel's own step: play the episode (and the ones after it in its group when asked). Null when it starts.</summary>
		public string RemotePlay(STEpisode episode, bool next)
		{
			playNext = next;
			return Play(episode);
		}

		// ------------------------------------------------------------------ drawing

		private void OnGUI()
		{
			Rect body = launcher.Begin();
			if (launcher.Page != 0)
			{
				launcher.DrawPage(body);
			}
			else if (body.width < 720f)
			{
				float h = Mathf.Round(body.height * 0.45f);
				DrawList(new Rect(body.x, body.y, body.width, h - 5f));
				DrawDetail(new Rect(body.x, body.y + h + 5f, body.width, body.height - h - 5f));
			}
			else
			{
				float gap = launcher.Compact ? 10f : 20f;
				float w = Mathf.Round(Mathf.Clamp(body.width * 0.405f, 280f, 620f));
				DrawList(new Rect(body.x, body.y, w, body.height));
				DrawDetail(new Rect(body.x + w + gap, body.y, body.width - w - gap, body.height));
			}
			launcher.End();
		}

		private void DrawList(Rect rect)
		{
			G.Panel(rect);
			bool compact = launcher.Compact;
			float pad = compact ? 12f : 20f;
			var col = new G.Column(rect.x + pad, rect.y + pad, rect.width - pad * 2f);
			bool was = GUI.enabled;
			GUI.enabled = was && ready;
			int picked = G.Segmented(col.Take(compact ? 38f : 44f, 12f), STCatalog.CategoryNames, (int)category, 13);
			if (picked >= 0 && !launcher.Busy) SetCategory((STCategory)picked);
			search = G.TextField(col.Take(compact ? 38f : 44f, 12f), "st-search", search, 40, "搜索标题、团体、角色或编号", ReSekaiIcon.Search);
			if (shownFor != search || shownCategory != category)
			{
				shownFor = search;
				shownCategory = category;
				shown.Clear();
				shown.AddRange(STCatalog.Find(category, search));
				listScroll = Vector2.zero;
			}

			Rect view = new Rect(col.X, col.Y, rect.xMax - col.X - 6f, rect.yMax - col.Y - (compact ? 8f : 14f));
			if (shown.Count == 0)
			{
				G.Text(view, ready ? "没有符合条件的剧情" : launcher.Busy ? "正在同步…" : "暂无剧情数据", 13, G.TextFaint, false, TextAnchor.MiddleCenter);
				GUI.enabled = was;
				return;
			}
			float width = Mathf.Min(G.BeginScroll(10, view, ref listScroll, shown.Count * GroupRowHeight), col.W);
			int first = Mathf.Max(0, Mathf.FloorToInt(listScroll.y / GroupRowHeight));
			int last = Mathf.Min(shown.Count - 1, Mathf.CeilToInt((listScroll.y + view.height) / GroupRowHeight));
			for (int i = first; i <= last; i++)
			{
				STGroup g = shown[i];
				bool on = g == group;
				Rect row = new Rect(0f, i * GroupRowHeight, width, GroupRowHeight - 4f);
				if (G.ListRow(row, on, g.Id * 8 + (int)g.Category) && !on && !launcher.Busy) SelectGroup(g);
				if (Event.current.type != EventType.Repaint) continue;
				string count = g.Episodes.Count.ToString();
				float countWidth = G.Measure(count, 12, false, ReSekaiFont.Mono) + 8f;
				float tx = row.x + 14f, tw = row.width - 28f - countWidth;
				if (launcher.Downloads != null && ReSekaiDownloadsPage.Mark(new Rect(row.xMax - 14f - countWidth - 18f, row.center.y - 9f, 18f, 18f), STDownloads.Find(g))) tw -= 24f;
				G.Line(new Rect(tx, row.y + 7f, tw, 22f), g.Title, 14, G.TextColor, on);
				G.Line(new Rect(tx, row.y + 29f, tw, 18f), g.Sub, 12, on ? G.AccentInk : G.TextDim);
				G.Text(new Rect(row.xMax - 14f - countWidth, row.y, countWidth, row.height), count, 12, G.TextFaint, false, TextAnchor.MiddleRight, false, ReSekaiFont.Mono);
			}
			G.EndScroll();
			GUI.enabled = was;
		}

		private void DrawDetail(Rect rect)
		{
			G.Panel(rect);
			STGroup g = group;
			if (g == null || !ready && !STCatalog.IsBuilt)
			{
				G.Text(rect, ready ? "请在左侧选择剧情" : "同步完成后可在此选择要观看的剧情", 14, G.TextFaint, false, TextAnchor.MiddleCenter);
				if (launcher.Busy) launcher.DrawBusy(new Rect(rect.x + 24f, rect.yMax - 108f, rect.width - 48f, 84f));
				return;
			}
			bool compact = launcher.Compact || rect.height < 500f;
			float pad = compact ? 14f : 32f;

			// Header: kind, title, second line.
			float heroHeight = compact ? 72f : 120f;
			Rect hero = new Rect(rect.x, rect.y, rect.width, heroHeight);
			G.HeaderBand(hero, 20f);
			string kind = STCatalog.CategoryNames[(int)g.Category];
			float tagWidth = G.TagWidth(kind, 12);
			float top = compact ? 12f : 28f;
			using (G.Slate())
			{
				G.Tag(new Rect(hero.x + pad, hero.y + top, tagWidth, 22f), kind, Color.white, G.Colors.Button, 12);
				G.Line(new Rect(hero.x + pad + tagWidth + 10f, hero.y + top, hero.width - pad * 2f - tagWidth - 10f, 22f), g.Sub, 12, G.TextDim);
				G.Line(new Rect(hero.x + pad, hero.y + top + (compact ? 24f : 32f), hero.width - pad * 2f, compact ? 30f : 42f), g.Title, compact ? 19 : 26, G.TextColor, true);
			}

			// Bottom: play from the first episode, and whether to go on to the next.
			float barHeight = compact ? 68f : 96f;
			Rect bar = new Rect(rect.x + pad, rect.yMax - barHeight, rect.width - pad * 2f, barHeight);
			// The bar is a shade off the panel (G.FootColor), under a hairline that runs the panel's width.
			G.RoundCorners(new Rect(rect.x, bar.y, rect.width, rect.yMax - bar.y), new Vector4(0f, 0f, 20f, 20f), G.FootColor);
			G.Fill(new Rect(rect.x, bar.y, rect.width, 1.5f), G.Hairline);
			Rect actions = compact ? new Rect(bar.x, bar.y + 10f, bar.width, 48f) : new Rect(bar.x, bar.y + 14f, bar.width, 68f);
			if (!launcher.DrawBusy(actions)) DrawActions(actions, g);

			// The episodes between the two.
			bool was = GUI.enabled;
			GUI.enabled = was && ready && !launcher.Busy;
			float listTop = hero.yMax + (compact ? 8f : 14f);
			Rect view = new Rect(rect.x + pad, listTop, rect.xMax - rect.x - pad - 8f, bar.y - listTop - 6f);
			float width = Mathf.Min(G.BeginScroll(20, view, ref episodeScroll, g.Episodes.Count * EpisodeRowHeight), rect.width - pad * 2f);
			int first = Mathf.Max(0, Mathf.FloorToInt(episodeScroll.y / EpisodeRowHeight));
			int last = Mathf.Min(g.Episodes.Count - 1, Mathf.CeilToInt((episodeScroll.y + view.height) / EpisodeRowHeight));
			STEpisode clicked = null, record = null, export = null;
			bool studio = g.Category == STCategory.Studio;
			// Only some of the episodes downloaded: which.
			ReSekaiDownloads.Item some = launcher.Downloads == null || studio ? null : STDownloads.Find(g);
			List<STEpisode> saved = some != null && some.State == ReSekaiDownloads.State.Done ? STDownloads.Episodes(some) : null;
			if (saved?.Count == g.Episodes.Count) saved = null;
			for (int i = first; i <= last; i++)
			{
				STEpisode e = g.Episodes[i];
				Rect row = new Rect(0f, i * EpisodeRowHeight, width, EpisodeRowHeight - 6f);
				bool playing = STLaunch.Playing == e;
				// The record and export buttons first: they take the press before the row does.
				Rect rec = new Rect(row.xMax - 84f, row.center.y - 16f, 32f, 32f);
				bool recHover = false;
				if (STRecorder.Supported && G.Click(rec, 0x5300 + i, out recHover, out bool _)) record = e;
				Rect exp = new Rect((STRecorder.Supported ? rec.x : row.xMax - 44f) - 40f, row.center.y - 16f, 32f, 32f);
				bool expHover = false;
				if (!studio && G.Click(exp, 0x5400 + i, out expHover, out bool _)) export = e;
				if (G.Click(row, 0x5100 + i, out bool hover, out bool down)) clicked = e;
				if (Event.current.type != EventType.Repaint) continue;
				G.Round(row, 14f, hover && !down ? G.SelectedColor : G.Raised);
				// Most labels are a number or 第N話; a few are words (オープニング), so the tile grows to fit them.
				Rect tile = new Rect(row.x + 12f, row.center.y - 16f, Mathf.Clamp(G.Measure(e.Label, 12, true) + 16f, 46f, 120f), 32f);
				G.Round(tile, 9f, G.Accent(0.16f));
				G.Line(new Rect(tile.x + 4f, tile.y, tile.width - 8f, tile.height), e.Label, 12, G.AccentInk, true, TextAnchor.MiddleCenter);
				Rect icon = new Rect(row.xMax - 44f, row.center.y - 16f, 32f, 32f);
				ReSekaiIcons.Draw(icon, ReSekaiIcon.Play, hover && !recHover && !expHover ? G.AccentInk : G.TextDim, 16f);
				float titleEnd = icon.x;
				if (STRecorder.Supported)
				{
					if (recHover) G.Round(rec, 9f, G.Accent(0.16f));
					ReSekaiIcons.Draw(rec, ReSekaiIcon.Record, recHover ? G.AccentInk : G.TextDim, 16f);
					titleEnd = rec.x;
				}
				if (!studio)
				{
					if (expHover) G.Round(exp, 9f, G.Accent(0.16f));
					ReSekaiIcons.Draw(exp, ReSekaiIcon.Upload, expHover ? G.AccentInk : G.TextDim, 16f);
					titleEnd = exp.x;
				}
				if (saved != null && saved.Contains(e) && ReSekaiDownloadsPage.Mark(new Rect(titleEnd - 24f, row.center.y - 9f, 18f, 18f), some)) titleEnd -= 26f;
				G.Line(new Rect(tile.xMax + 14f, row.y, titleEnd - tile.xMax - 22f, row.height), e.Title, 14, G.TextColor, playing);
			}
			G.EndScroll();
			GUI.enabled = was;
			if (record != null)
			{
				StartRecording(record);
			}
			else if (export != null)
			{
				Export(export);
			}
			else if (clicked != null)
			{
				string error = Play(clicked);
				if (error != null) launcher.Status = error;
			}
		}

		private void DrawStudioActions(Rect r, STGroup g)
		{
			const float h = 48f;
			bool was = GUI.enabled;
			GUI.enabled = was && ready;
			float x = r.xMax;
#if UNITY_ANDROID && !UNITY_EDITOR
			string importLabel = Msk.MskFile.Importing ? "正在选择…" : "导入剧本";
			float iw = G.ButtonWidth(importLabel, ReSekaiIcon.Download, 15, h, null, ReSekaiIcon.None, null, true, 24f);
			x -= iw;
			bool canImport = GUI.enabled && !Msk.MskFile.Importing;
			GUI.enabled = canImport;
			if (G.Button(new Rect(x, r.center.y - h / 2f, iw, h), importLabel, ReSekaiIcon.Download, G.Look.Accent, false, null, null, 15)) Msk.MskFile.Import();
			GUI.enabled = was && ready;
			x -= 12f;
#endif
#if UNITY_STANDALONE_WIN || UNITY_STANDALONE_OSX || UNITY_EDITOR
			// macOS too (2026-12-16): the hint says to put the files into the folder, and without the button its path was
			// only in the subtitle. The address through ReSekaiPaths.FolderUrl (a proper file URL on a Mac).
			float fw = G.ButtonWidth("打开文件夹", ReSekaiIcon.Folder, 15, h, null, ReSekaiIcon.None, null, true, 24f);
			x -= fw;
			if (G.Button(new Rect(x, r.center.y - h / 2f, fw, h), "打开文件夹", ReSekaiIcon.Folder, G.Look.Accent, false, null, null, 15))
			{
				System.IO.Directory.CreateDirectory(Msk.MskFile.Folder);
				Application.OpenURL(ReSekai.ReSekaiPaths.FolderUrl(Msk.MskFile.Folder));
			}
			x -= 12f;
#endif
			float rw = G.ButtonWidth("刷新", ReSekaiIcon.Refresh, 15, h, null, ReSekaiIcon.None, null, true, 24f);
			x -= rw;
			if (G.Button(new Rect(x, r.center.y - h / 2f, rw, h), "刷新", ReSekaiIcon.Refresh, G.Look.Outline, false, null, null, 15)) RestoreGroup();
			GUI.enabled = was;
			float tw = x - r.x - 12f;
			if (Event.current.type != EventType.Repaint || tw < 80f) return;
			G.Line(new Rect(r.x, r.center.y - 20f, tw, 22f), g.Episodes.Count == 0 ? "暂无剧本" : $"{g.Episodes.Count} 个剧本", 14, G.TextColor, true);
#if UNITY_ANDROID && !UNITY_EDITOR
			const string hint = "导入 Story Studio 导出的 .msk 或剧本包；其他分类中每话右侧的导出按钮可将其保存为剧本（同时存放于 文档/SekaiST）";
#else
			const string hint = "将 Story Studio 导出的 .msk 或剧本包放入文件夹；其他分类中每话右侧的导出按钮可将其保存为剧本";
#endif
			G.Line(new Rect(r.x, r.center.y + 1f, tw, 18f), hint, 12, G.TextDim);
		}

		private void DrawActions(Rect r, STGroup g)
		{
			if (g.Category == STCategory.Studio)
			{
				DrawStudioActions(r, g);
				return;
			}
			const float h = 48f;
			bool was = GUI.enabled;
			GUI.enabled = was && ready;
			string label = g.Episodes.Count > 1 ? "从第一话开始" : "播放";
			float width = G.ButtonWidth(label, ReSekaiIcon.Play, 15, h, null, ReSekaiIcon.None, null, true, 24f);
			Rect play = new Rect(r.xMax - width, r.center.y - h / 2f, width, h);
			if (G.Button(play, label, ReSekaiIcon.Play, G.Look.Accent, false, null, null, 15))
			{
				string error = Play(g.Episodes[0]);
				if (error != null) launcher.Status = error;
			}
			Rect toggle = new Rect(r.x, r.center.y - 12f, 44f, 24f);
			bool next = G.Switch(toggle, playNext, 0x5001, "一话播完后接着播放同组的下一话；也可随时通过剧情菜单中的「連続再生」开关，跳过时可选择「一覧に戻る」返回此处");
			if (next != playNext)
			{
				playNext = next;
				PlayerPrefs.SetInt(PrefNext, playNext ? 1 : 0);
				PlayerPrefs.Save();
			}
			GUI.enabled = was;
			float right = play.x;
			if (download.On)
			{
				bool online = launcher.Net == ReSekaiLauncher.NetState.Online;
				if (Event.current.type == EventType.Layout) download.Refresh(g.Category + "-" + g.Id, () => ready ? STDownloads.StoryItem(g) : null, ready && online && !launcher.Busy);
				// Where the words beside it would have no room left, its icon.
				float dw = ReSekaiDownloadButton.Width(G.LargeControlHeight);
				bool icon = right - toggle.xMax < dw + 120f;
				if (icon) dw = G.LargeControlHeight;
				right -= dw + 10f;
				download.Draw(new Rect(right, r.center.y - G.LargeControlHeight / 2f, dw, G.LargeControlHeight), online, () => STDownloads.StoryItem(g), icon);
			}
			float tx = toggle.xMax + 12f, tw = right - tx - 12f;
			if (Event.current.type != EventType.Repaint || tw < 80f) return;
			G.Line(new Rect(tx, r.center.y - 20f, tw, 22f), "连续播放", 14, G.TextColor, true);
			string line = download.On ? download.Line("播放") : "资源在进入后由剧情画面下载", count = $"共 {g.Episodes.Count} 话";
			G.Line(new Rect(tx, r.center.y + 1f, tw, 18f), string.IsNullOrEmpty(line) ? count : ReSekaiDownloadButton.Fit(tw, 12, count + " · " + line, line), 12, G.TextDim);
		}
	}
}
