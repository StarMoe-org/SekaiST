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
				SourceNames = new[] { "GitHub", "ghfast", "gh-proxy" },
				SourceUrls = new[]
				{
					EnvironmentConfig.DEFAULT_MASTER_DATA_BASE_URL, EnvironmentConfig.MIRROR_GHFAST_MASTER_DATA_BASE_URL,
					EnvironmentConfig.MIRROR_GHPROXY_MASTER_DATA_BASE_URL
				},
				Sync = force => SyncAsync(force).Forget(),
				CacheCleaned = () => CP.SingletonMonoBehaviour<AssetBundleManager>.Instance.ClearCache(),
				RemoteCan = "找剧情、播放（也能播 Story Studio 剧本）、录成视频、导出剧本、截图、点按翻页"
			});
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
				if (!string.IsNullOrEmpty(STLaunch.LastError)) launcher.Status = STLaunch.LastError;
				return;
			}
			started = true;
			SyncAsync(false).Forget();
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

		private async UniTaskVoid SyncAsync(bool forceCookie)
		{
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
					launcher.Status = why + "（第一次使用需要联网）";
					return;
				}
				launcher.Net = ReSekaiLauncher.NetState.Offline;
				launcher.Status = "离线：只能播放已下载的剧情。" + why;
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
				launcher.Status = $"就绪  数据 {EnvironmentConfig.VersionData.DataVersion}  {STCatalog.EpisodeCount} 话";
			}
			ready = true;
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
				launcher.Status = $"转换贴图 {done}/{total}（每个文件只做一次）";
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
				return launcher.Busy ? "正在忙：" + launcher.Status : "列表还没准备好";
			}
			AssetBundleManager bundles = CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;
			if (episode.Msk == null && !bundles.ExistsBundleFile(episode.Bundle))
			{
				launcher.Status = $"资源清单里没有这一话的剧情文件（{episode.Bundle}）";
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
			StartCoroutine(Msk.MskExport.ExportEpisode(episode, (path, error) =>
			{
				exporting = false;
				if (error != null)
				{
					launcher.Status = "导出失败：" + error;
					return;
				}
				// Android: also in the shared Documents folder, where Story Studio in a browser can open it.
				string shared = Msk.MskFile.Publish(path);
				launcher.Status = "已导出 Studio 剧本：" + (shared ?? Msk.MskFile.Shown(path)) + "（Studio 分类里也能直接播放）";
			}));
		}

		private void StartRecording(STEpisode episode)
		{
			if (!ready || launcher.Busy)
			{
				launcher.Status = launcher.Busy ? "正在忙：" + launcher.Status : "列表还没准备好";
				return;
			}
			string error = STRecorder.Begin(new STRecorder.Options { Episode = episode });
			launcher.Status = error ?? $"录制「{episode.Title}」：自动播放，跑得比实时快；按 Esc 取消";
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
			if (launcher.Page == 1)
			{
				launcher.DrawSettings(body);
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
				G.Text(view, ready ? "没有符合的剧情" : launcher.Busy ? "正在同步…" : "还没有剧情数据", 13, G.TextFaint, false, TextAnchor.MiddleCenter);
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
				G.Line(new Rect(tx, row.y + 7f, tw, 22f), g.Title, 14, G.TextColor, on);
				G.Line(new Rect(tx, row.y + 29f, tw, 18f), g.Sub, 12, on ? G.AccentColor : G.TextDim);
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
				G.Text(rect, ready ? "选择左边的剧情" : "同步完成后在这里选择要看的一话", 14, G.TextFaint, false, TextAnchor.MiddleCenter);
				if (launcher.Busy) launcher.DrawBusy(new Rect(rect.x + 24f, rect.yMax - 108f, rect.width - 48f, 84f));
				return;
			}
			bool compact = launcher.Compact || rect.height < 500f;
			float pad = compact ? 14f : 32f;

			// Header: kind, title, second line.
			float heroHeight = compact ? 72f : 120f;
			Rect hero = new Rect(rect.x, rect.y, rect.width, heroHeight);
			G.FadeRight(new Rect(hero.x + 1f, hero.y + 1f, hero.width - 2f, hero.height - 1f), G.Accent(0.1f), 17f);
			string kind = STCatalog.CategoryNames[(int)g.Category];
			float tagWidth = G.TagWidth(kind, 12);
			float top = compact ? 12f : 28f;
			G.Tag(new Rect(hero.x + pad, hero.y + top, tagWidth, 22f), kind, G.AccentColor, G.Accent(0.16f), 12);
			G.Line(new Rect(hero.x + pad + tagWidth + 10f, hero.y + top, hero.width - pad * 2f - tagWidth - 10f, 22f), g.Sub, 12, G.TextDim);
			G.Line(new Rect(hero.x + pad, hero.y + top + (compact ? 24f : 32f), hero.width - pad * 2f, compact ? 30f : 42f), g.Title, compact ? 19 : 26, G.TextColor, true);
			G.Fill(new Rect(hero.x + 1f, hero.yMax - 1f, hero.width - 2f, 1f), G.Hairline);

			// Bottom: play from the first episode, and whether to go on to the next.
			float barHeight = compact ? 68f : 96f;
			Rect bar = new Rect(rect.x + pad, rect.yMax - barHeight, rect.width - pad * 2f, barHeight);
			G.Fill(new Rect(bar.x, bar.y, bar.width, 1f), G.Hairline);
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
				G.Round(row, 12f, hover && !down ? G.ButtonColor : G.Raised);
				// Most labels are a number or 第N話; a few are words (オープニング), so the tile grows to fit them.
				Rect tile = new Rect(row.x + 12f, row.center.y - 16f, Mathf.Clamp(G.Measure(e.Label, 12, true) + 16f, 46f, 120f), 32f);
				G.Round(tile, 9f, G.Accent(0.16f));
				G.Line(new Rect(tile.x + 4f, tile.y, tile.width - 8f, tile.height), e.Label, 12, G.AccentColor, true, TextAnchor.MiddleCenter);
				Rect icon = new Rect(row.xMax - 44f, row.center.y - 16f, 32f, 32f);
				ReSekaiIcons.Draw(icon, ReSekaiIcon.Play, hover && !recHover && !expHover ? G.AccentColor : G.TextDim, 16f);
				float titleEnd = icon.x;
				if (STRecorder.Supported)
				{
					if (recHover) G.Round(rec, 9f, G.Accent(0.16f));
					ReSekaiIcons.Draw(rec, ReSekaiIcon.Record, recHover ? G.AccentColor : G.TextDim, 16f);
					titleEnd = rec.x;
				}
				if (!studio)
				{
					if (expHover) G.Round(exp, 9f, G.Accent(0.16f));
					ReSekaiIcons.Draw(exp, ReSekaiIcon.Upload, expHover ? G.AccentColor : G.TextDim, 16f);
					titleEnd = exp.x;
				}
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
#if UNITY_STANDALONE_WIN || UNITY_EDITOR
			float fw = G.ButtonWidth("打开文件夹", ReSekaiIcon.Folder, 15, h, null, ReSekaiIcon.None, null, true, 24f);
			x -= fw;
			if (G.Button(new Rect(x, r.center.y - h / 2f, fw, h), "打开文件夹", ReSekaiIcon.Folder, G.Look.Accent, false, null, null, 15))
			{
				System.IO.Directory.CreateDirectory(Msk.MskFile.Folder);
				Application.OpenURL("file:///" + Msk.MskFile.Folder.Replace('\\', '/'));
			}
			x -= 12f;
#endif
			float rw = G.ButtonWidth("刷新", ReSekaiIcon.Refresh, 15, h, null, ReSekaiIcon.None, null, true, 24f);
			x -= rw;
			if (G.Button(new Rect(x, r.center.y - h / 2f, rw, h), "刷新", ReSekaiIcon.Refresh, G.Look.Outline, false, null, null, 15)) RestoreGroup();
			GUI.enabled = was;
			float tw = x - r.x - 12f;
			if (Event.current.type != EventType.Repaint || tw < 80f) return;
			G.Line(new Rect(r.x, r.center.y - 20f, tw, 22f), g.Episodes.Count == 0 ? "还没有剧本" : $"{g.Episodes.Count} 个剧本", 14, G.TextColor, true);
#if UNITY_ANDROID && !UNITY_EDITOR
			const string hint = "导入 Story Studio 导出的 .msk 或剧本包；别的分类里每话右边的导出按钮会把它存成剧本（也放在 文档/SekaiST）";
#else
			const string hint = "把 Story Studio 导出的 .msk 或剧本包放进文件夹；别的分类里每话右边的导出按钮会把它存成剧本";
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
			bool next = G.Switch(toggle, playNext, 0x5001, "一话播完接着播同组的下一话；剧情菜单里的「連続再生」也能随时开关，跳过时可选「一覧に戻る」回到这里");
			if (next != playNext)
			{
				playNext = next;
				PlayerPrefs.SetInt(PrefNext, playNext ? 1 : 0);
				PlayerPrefs.Save();
			}
			GUI.enabled = was;
			float tx = toggle.xMax + 12f, tw = play.x - tx - 12f;
			if (Event.current.type != EventType.Repaint || tw < 80f) return;
			G.Line(new Rect(tx, r.center.y - 20f, tw, 22f), "连续播放", 14, G.TextColor, true);
			G.Line(new Rect(tx, r.center.y + 1f, tw, 18f), $"共 {g.Episodes.Count} 话 · 资源在进入后由剧情画面下载", 12, G.TextDim);
		}
	}
}
