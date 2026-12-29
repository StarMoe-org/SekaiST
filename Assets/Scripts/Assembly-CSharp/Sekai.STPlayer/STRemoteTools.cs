using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEngine;
using Sekai;
using Sekai.STPlayer;

namespace ReSekai
{
	/// <summary>
	/// SekaiST's part of the remote control: the panel's story list (list_stories, play_story, exit_story), status, and the
	/// screen as a person sees and touches it (screenshot, ui; from SekaiCP). The story itself is the game's own screen:
	/// it is read and driven through ui, like a finger would.
	/// Picture coordinates: pixels of a picture <c>width</c> wide (default 960), origin top left, as in screenshot.
	/// </summary>
	public sealed partial class ReSekaiRemote
	{
		private const string AgentName = "SekaiST（世界计划剧情浏览器）";

		private const string McpInstructions = "SekaiST：世界计划（Project SEKAI）的剧情浏览器，用游戏自己的剧情画面播放主线、活动、卡面、特别剧情和角色自我介绍。"
			+ "完整说明请调用 help 工具（同 GET /help）。先调用 status。开始面板用 list_stories 找剧情、play_story 播放、record_story 录成视频、export_msk 导出成 Story Studio 剧本、play_msk 播放剧本；播放中用 screenshot 看画面、ui 点按（点画面空白处翻页）、exit_story 回到面板。";

		private const int DefaultWidth = 960;

		private readonly List<STRemoteInput.Item> lastScan = new List<STRemoteInput.Item>();

		/// <summary>The touches of the ui tool go through the real input path.</summary>
		static partial void OnCreated(GameObject go)
		{
			go.AddComponent<STRemoteInput>();
		}

		/// <summary>No badge in the pictures the UI scan takes, nor in recorded videos.</summary>
		static partial void HideBadge(ref bool hide)
		{
			hide |= STRemoteInput.Capturing || STRecorder.Current != null;
		}

		// ------------------------------------------------------------------ tool list

		private static List<Tool> Tools()
		{
			if (tools != null)
			{
				return tools;
			}
			const string widthArg = "\"width\":{\"type\":\"integer\",\"default\":960,\"description\":\"画面坐标按多宽的图片算（同 screenshot 的 width）\"}";
			const string typeArg = "\"type\":{\"type\":\"string\",\"enum\":[\"unit\",\"event\",\"card\",\"special\",\"profile\"],\"description\":\"unit 主线、event 活动、card 卡面、special 特别、profile 角色自我介绍\"}";
			tools = new List<Tool>
			{
				new Tool { Name = "help", Run = (r, c) => r.Help(c), Schema = Schema("{}"),
					Description = "完整使用说明（同 GET /help）：调用方式、剧情种类和编号、坐标、工作流程、限制。第一次使用先读。" },
				new Tool { Name = "status", Run = (r, c) => r.Status(c), Schema = Schema("{}"),
					Description = "当前状态：在开始面板（list）、剧情里（story）还是剧情中的 3D MV（mv）；正在播放的剧情、打开的对话框、下载进度。" },
				new Tool { Name = "list_stories", Run = (r, c) => r.ListStories(c),
					Schema = Schema("{" + typeArg + ",\"query\":{\"type\":\"string\",\"description\":\"标题、团体、角色、活动名或编号的一部分\"},"
						+ "\"limit\":{\"type\":\"integer\",\"default\":20},\"episodes\":{\"type\":\"boolean\",\"default\":true,\"description\":\"同时列出每组的各话（编号、标题）\"}}", "type"),
					Description = "在开始面板查找剧情：按种类列出分组（主线的章节、活动、卡面、特别剧情、角色），附各话的编号和标题。播放用各话的 id。" },
				new Tool { Name = "play_story", Run = (r, c) => r.PlayStory(c),
					Schema = Schema("{" + typeArg + ",\"id\":{\"type\":\"integer\",\"description\":\"这一话的编号（list_stories 的 episodes[].id）\"},"
						+ "\"next\":{\"type\":\"boolean\",\"default\":false,\"description\":\"播完接着播同组的下一话\"}}", "type", "id"),
					Description = "从开始面板播放一话（缺资源会先下载）。立刻返回，用 status 看进度：screen 变成 story 后用 screenshot 看、ui 点画面翻页。" },
				new Tool { Name = "play_msk", Run = (r, c) => r.PlayMsk(c),
					Schema = Schema("{\"path\":{\"type\":\"string\",\"description\":\"Story Studio 导出的 .msk 或剧本包 .zip（本机路径）；只给文件名则在 文档/SekaiST/Studio 里找\"},"
						+ "\"record\":{\"type\":\"boolean\",\"default\":false,\"description\":\"录成视频（同 record_story）\"},"
						+ "\"choices\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"},\"description\":\"录制时依次选的选项（从 1 起），之后选第一个\"},"
						+ "\"out\":{\"type\":\"string\"},\"fps\":{\"type\":\"integer\",\"enum\":[30,60],\"default\":30},\"trace\":{\"type\":\"boolean\",\"default\":false}}", "path"),
					Description = "播放或录制 Moesekai Story Studio 的剧本（.msk / 剧本包 .zip）：用游戏自己的剧情画面、Live2D、语音播放，选项用游戏的选择对话框（ui 点选项）。立刻返回，用 status 看进度（msk 字段：等待中的选项、结局）。" },
				new Tool { Name = "export_msk", Run = (r, c) => r.ExportMsk(c),
					Schema = Schema("{" + typeArg + ",\"id\":{\"type\":\"integer\",\"description\":\"这一话的编号（list_stories 的 episodes[].id）\"}}", "type", "id"),
					Description = "把一话导出成 Story Studio 的剧本（.msk，写到 文档/SekaiST/Studio），可以在 Studio 里打开改编。" },
				new Tool { Name = "exit_story", Run = (r, c) => r.ExitStory(c), Schema = Schema("{}"), Description = "结束正在播放的剧情，回到开始面板。" },
				new Tool { Name = "record_story", Run = (r, c) => r.RecordStory(c),
					Schema = Schema("{" + typeArg + ",\"id\":{\"type\":\"integer\",\"description\":\"这一话的编号（list_stories 的 episodes[].id）\"},"
						+ "\"fps\":{\"type\":\"integer\",\"enum\":[30,60],\"default\":30},\"out\":{\"type\":\"string\",\"description\":\"输出 mp4 路径；不给则放在 视频/SekaiST\"},"
						+ "\"cancel\":{\"type\":\"boolean\",\"default\":false,\"description\":\"取消正在进行的录制\"},"
						+ "\"trace\":{\"type\":\"boolean\",\"default\":false,\"description\":\"排查用：保留混音 wav，并逐帧记下当前台词（.trace.csv）\"}}", "type", "id"),
					Description = "录制一话为视频（自动播放，固定 60 步/秒跑得比实时快，声音事后从音频文件混出，不用等声音引擎）。立刻返回，用 status 的 recording 看进度和结果。只在开始面板可用；需要 ffmpeg。" },
				new Tool { Name = "audio_meter", Run = (r, c) => r.AudioMeter(c),
					Schema = Schema("{\"action\":{\"type\":\"string\",\"enum\":[\"start\",\"stop\"]},\"out\":{\"type\":\"string\",\"description\":\"start：csv 路径\"},"
						+ "\"bus\":{\"type\":\"string\",\"default\":\"MasterOut\"},\"auto\":{\"type\":\"boolean\",\"default\":true,\"description\":\"剧情开始后打开自动播放\"}}", "action"),
					Description = "排查用：逐帧记录声音引擎总线电平（RMS、峰值）和当前台词，用来和录制的混音对比。" },
				new Tool { Name = "audio_probe", Run = (r, c) => r.AudioProbe(c),
					Schema = Schema("{\"action\":{\"type\":\"string\",\"enum\":[\"start\",\"status\"],\"default\":\"start\"},"
						+ "\"cues\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"音效 cue 名，按顺序播放\"},"
						+ "\"gap\":{\"type\":\"number\",\"default\":6,\"description\":\"每个 cue 间隔几秒\"},"
						+ "\"virtual\":{\"type\":\"boolean\",\"default\":false,\"description\":\"false：真实声音引擎，逐帧测各总线；true：虚拟播放后混音，各效果总线单独出 wav\"},"
						+ "\"out\":{\"type\":\"string\",\"description\":\"输出路径前缀\"}}"),
					Description = "排查用：在打开的剧情里按间隔播放几个音效，测混响、延迟等效果总线（真实引擎）或混出来（虚拟），用来校准录制的混响。立刻返回，用 action=status 看结果。" },
				new Tool { Name = "block_probe", Run = (r, c) => r.BlockProbe(c),
					Schema = Schema("{\"action\":{\"type\":\"string\",\"enum\":[\"start\",\"status\"],\"default\":\"start\"},"
						+ "\"cue\":{\"type\":\"string\",\"description\":\"分段 BGM 的 cue 名，如 bgm90001\"},"
						+ "\"first\":{\"type\":\"integer\",\"default\":0,\"description\":\"起始段\"},"
						+ "\"steps\":{\"type\":\"array\",\"items\":{\"type\":\"object\"},\"description\":\"按播放时间发出的请求：{t:秒, block:段号} 或 {t:秒, aisac:值}\"},"
						+ "\"control\":{\"type\":\"string\",\"default\":\"BGM_VERTICAL\",\"description\":\"aisac 请求用的控制名\"},"
						+ "\"seconds\":{\"type\":\"number\",\"default\":60,\"description\":\"播放多少秒（播放时间）\"},"
						+ "\"virtual\":{\"type\":\"boolean\",\"default\":false,\"description\":\"false：真实声音引擎（另记 MasterOut 电平）；true：虚拟播放后混音\"},"
						+ "\"out\":{\"type\":\"string\",\"description\":\"输出路径前缀\"}}"),
					Description = "排查用：在打开的剧情里播放一首分段 BGM，按时间切段、设 AISAC，记下每次换段的播放时间（真实引擎或虚拟），用来对照录制的分段播放。立刻返回，用 action=status 看结果。" },
				new Tool { Name = "story_data", Run = (r, c) => r.StoryData(c),
					Schema = Schema("{\"out\":{\"type\":\"string\",\"description\":\"写到这个 json 文件；不给则直接返回（可能很长）\"}}"),
					Description = "排查用：正在播放的剧情的完整数据（游戏的 ScenarioSceneData，JSON）。" },
				new Tool { Name = "debug_story", Run = (r, c) => r.DebugStory(c), Schema = Schema("{}"),
					Description = "排查用：剧情画面、剧情播放器和资源加载器的内部状态（加载到哪一步、当前片段、正在加载的资源包）。" },
				new Tool { Name = "screenshot", Run = (r, c) => r.Screenshot(c),
					Schema = Schema("{" + widthArg + ",\"ui\":{\"type\":\"boolean\",\"default\":false,\"description\":\"同时返回能点的界面元素（同 ui action=list）\"}}"),
					Description = "截取程序画面（JPG，含界面），和用户看到的一样。HTTP 返回图片地址，MCP 直接返回图片。" },
				new Tool { Name = "ui", Run = (r, c) => r.Ui(c),
					Schema = Schema("{\"action\":{\"type\":\"string\",\"enum\":[\"list\",\"tap\",\"double_tap\",\"long_press\",\"drag\",\"pinch\",\"scroll\",\"type\",\"back\"],\"default\":\"list\"},"
						+ "\"target\":{\"description\":\"list 返回的编号，或界面上的文字（取第一个包含它的元素）；和 x、y 二选一\"},"
						+ "\"x\":{\"type\":\"number\"},\"y\":{\"type\":\"number\",\"description\":\"画面坐标，左上角为原点\"},"
						+ "\"to\":{\"type\":\"array\",\"items\":{\"type\":\"number\"},\"description\":\"drag 的终点 [x,y]\"},"
						+ "\"dx\":{\"type\":\"number\"},\"dy\":{\"type\":\"number\",\"description\":\"drag 的位移，可代替 to\"},"
						+ "\"duration\":{\"type\":\"number\",\"description\":\"秒：long_press 按住多久（默认 1），drag/pinch 移动用多久（默认 0.3/0.4）\"},"
						+ "\"hold\":{\"type\":\"number\",\"default\":0,\"description\":\"drag 开始前先按住几秒\"},"
						+ "\"scale\":{\"type\":\"number\",\"default\":1,\"description\":\"pinch：两指距离变成几倍（放大 >1）\"},"
						+ "\"angle\":{\"type\":\"number\",\"default\":0,\"description\":\"pinch：两指转多少度，正数顺时针\"},"
						+ "\"radius\":{\"type\":\"number\",\"default\":80,\"description\":\"pinch：两指离中心多远（画面像素）\"},"
						+ "\"amount\":{\"type\":\"number\",\"default\":-3,\"description\":\"scroll：滚轮格数，正数向上\"},"
						+ "\"text\":{\"type\":\"string\",\"description\":\"type：要填入的文字（整段替换）\"},\"submit\":{\"type\":\"boolean\",\"default\":true,\"description\":\"type：填完后确认（同回车）\"},"
						+ "\"filter\":{\"type\":\"string\",\"description\":\"list：只要文字或名字包含它的\"},"
						+ "\"wait\":{\"type\":\"number\",\"default\":0.5,\"description\":\"动作后等几秒再返回（等动画）\"},"
						+ "\"shot\":{\"type\":\"boolean\",\"default\":false,\"description\":\"动作后附一张截图\"}," + widthArg + "}"),
					Description = "像人一样操作游戏的剧情画面：list 列出现在能点的按钮、开关、输入框、列表（编号、文字、位置）；tap 点按（点画面空白处翻到下一句）、double_tap、long_press、drag、pinch、scroll、type、back。"
						+ "触摸走游戏本身的输入，和真手指一样。" }
			};
			tools.AddRange(DownloadTools("story（类型-编号，如 event-150、unit-1、card-1201、special-30）"));
			return tools;
		}

		// ------------------------------------------------------------------ where are we

		private static string SceneName() => UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;

		private static bool OnTitle() => FindObjectOfType<STBootDashboard>() != null;

		/// <summary>list, story, mv, loading or other.</summary>
		private static string ScreenName()
		{
			if (OnTitle())
			{
				return "list";
			}
			if (FindObjectOfType<Sekai.Core.Live.MusicVideoController>() != null)
			{
				return "mv";
			}
			if (!ScreenManager.ExistsInstance)
			{
				return "loading";
			}
			if (ScreenManager.Instance.IsActiveScreen(MenuScreenType.Scenario))
			{
				return "story";
			}
			return STLaunch.Pending != null || STLaunch.Playing != null ? "loading" : "other";
		}

		/// <summary>Open dialogs and sub windows, by type name.</summary>
		private static JArray Dialogs()
		{
			var names = new SortedSet<string>();
			foreach (MonoBehaviour b in FindObjectsOfType<MonoBehaviour>())
			{
				string n = b.GetType().Name;
				if (b.isActiveAndEnabled && (n.EndsWith("Dialog", StringComparison.Ordinal) || n.EndsWith("SubWindow", StringComparison.Ordinal)))
				{
					names.Add(n);
				}
			}
			return new JArray(names.Cast<object>().ToArray());
		}

		internal static string TypeName(StoryType type)
		{
			switch (type)
			{
			case StoryType.unit_story: return "unit";
			case StoryType.event_story: return "event";
			case StoryType.card_story: return "card";
			case StoryType.special_story: return "special";
			default: return "profile";
			}
		}

		internal static (STCategory category, StoryType type) ParseType(string name)
		{
			switch (name)
			{
			case "unit": return (STCategory.Unit, StoryType.unit_story);
			case "event": return (STCategory.Event, StoryType.event_story);
			case "card": return (STCategory.Card, StoryType.card_story);
			case "special": return (STCategory.Special, StoryType.special_story);
			case "profile": return (STCategory.Profile, StoryType.character_profile_story);
			default: throw new ArgumentException("type 只能是 unit、event、card、special 或 profile");
			}
		}

		private static JObject Describe(STEpisode e) => e == null ? null : new JObject
		{
			["type"] = TypeName(e.Type),
			["id"] = e.Id,
			["label"] = e.Label,
			["title"] = e.Title,
			["group"] = e.Group?.Title,
			["scenario_id"] = e.ScenarioId
		};

		// ------------------------------------------------------------------ status

		private IEnumerator Status(Call c)
		{
			AssetBundleManager bundles = CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;
			STBootDashboard d = FindObjectOfType<STBootDashboard>();
			var o = new JObject
			{
				["app"] = "SekaiST " + appVersion,
				["update"] = ReSekaiUpdate.ToJson(),
				["screen"] = ScreenName(),
				["scene"] = SceneName(),
				["dialogs"] = Dialogs(),
				["window"] = new JArray(Screen.width, Screen.height),
				["focused"] = Application.isFocused,
				["downloading"] = bundles != null ? bundles.OnDemandCount : 0,
				["converting"] = ReSekaiBundlePatcher.PreparingCount,
				["longest_frame"] = Math.Round(longestFrame, 2)
			};
			longestFrame = 0f;
			if (d != null)
			{
				o["ready"] = d.IsReady;
				o["busy"] = d.IsBusy;
				o["message"] = d.StatusLine;
				if (d.IsBusy) o["progress"] = Math.Round(d.Progress, 2);
			}
			if (STLaunch.Playing != null) o["story"] = Describe(STLaunch.Playing);
			if (STLaunch.Playing != null) o["play_next"] = STLaunch.PlayNext;
			if (!string.IsNullOrEmpty(STLaunch.LastError)) o["last_error"] = STLaunch.LastError;
			Sekai.STPlayer.Msk.MskSession msk = Sekai.STPlayer.Msk.MskSession.Current;
			if (msk != null)
			{
				var m = new JObject { ["title"] = msk.Story.Title, ["notes"] = new JArray(msk.Notes.ToArray()) };
				if (msk.Waiting != null) m["choices"] = new JArray(msk.Waiting.ToArray());
				if (msk.Ending != null) m["ending"] = msk.Ending;
				o["msk"] = m;
			}
			if (STRecorder.Current != null) o["recording"] = new JObject { ["status"] = STRecorder.Current.Status, ["frames"] = STRecorder.Current.CapturedFrames, ["speed"] = Math.Round(STRecorder.Current.SpeedVsRealtime, 2) };
			else if (STRecorder.LastResult != null) o["recording"] = new JObject { ["result"] = STRecorder.LastResult };
			c.Json(o);
			yield break;
		}

		// ------------------------------------------------------------------ list page

		private static STBootDashboard ListScreen()
		{
			STBootDashboard d = FindObjectOfType<STBootDashboard>();
			if (d == null || !d.IsReady) throw new InvalidOperationException("数据尚未同步完成，请在 status 的 ready 为 true 后再试");
			return d;
		}

		private IEnumerator ListStories(Call c)
		{
			ListScreen();
			(STCategory category, StoryType _) = ParseType((string)c.Args["type"]);
			int limit = Mathf.Clamp((int?)c.Args["limit"] ?? 20, 1, 500);
			bool episodes = (bool?)c.Args["episodes"] ?? true;
			List<STGroup> found = STCatalog.Find(category, (string)c.Args["query"]);
			var list = new JArray();
			foreach (STGroup g in found.Take(limit))
			{
				var o = new JObject { ["id"] = g.Id, ["title"] = g.Title, ["sub"] = g.Sub, ["count"] = g.Episodes.Count };
				if (episodes)
				{
					o["episodes"] = new JArray(g.Episodes.Select(e => (object)new JObject { ["id"] = e.Id, ["label"] = e.Label, ["title"] = e.Title }).ToArray());
				}
				list.Add(o);
			}
			c.Json(new JObject { ["total"] = found.Count, ["shown"] = list.Count, ["groups"] = list });
			yield break;
		}

		private IEnumerator PlayStory(Call c)
		{
			if (!OnTitle()) throw new InvalidOperationException("不在开始面板（正在播放时先 exit_story）");
			STBootDashboard d = ListScreen();
			(STCategory _, StoryType type) = ParseType((string)c.Args["type"]);
			int id = (int?)c.Args["id"] ?? throw new ArgumentException("要给 id（list_stories 的 episodes[].id）");
			STEpisode episode = STCatalog.Find(type, id) ?? throw new ArgumentException($"没有这一话：{c.Args["type"]} {id}（用 list_stories 查）");
			string error = d.RemotePlay(episode, (bool?)c.Args["next"] ?? false);
			if (error != null) throw new InvalidOperationException(error);
			c.Text("已开始（缺资源会先下载），用 status 查看进度。");
			yield break;
		}

		private IEnumerator RecordStory(Call c)
		{
			if ((bool?)c.Args["cancel"] ?? false)
			{
				STRecorder.Cancel();
				c.Text(STRecorder.Current != null ? "正在取消。" : "没有在录制。");
				yield break;
			}
			if (!OnTitle()) throw new InvalidOperationException("不在开始面板（正在播放时先 exit_story）");
			(STCategory _, StoryType type) = ParseType((string)c.Args["type"]);
			int id = (int?)c.Args["id"] ?? throw new ArgumentException("要给 id（list_stories 的 episodes[].id）");
			STEpisode episode = STCatalog.Find(type, id) ?? throw new ArgumentException($"没有这一话：{c.Args["type"]} {id}（用 list_stories 查）");
			string error = STRecorder.Begin(new STRecorder.Options { Episode = episode, Fps = (int?)c.Args["fps"] ?? 30, Output = (string)c.Args["out"], Trace = (bool?)c.Args["trace"] ?? false });
			if (error != null) throw new InvalidOperationException(error);
			c.Text("已开始录制，用 status 的 recording 查看进度。");
			yield break;
		}

		private IEnumerator PlayMsk(Call c)
		{
			if (!OnTitle()) throw new InvalidOperationException("不在开始面板（正在播放时先 exit_story）");
			string path = (string)c.Args["path"] ?? throw new ArgumentException("要给 path");
			if (!System.IO.Path.IsPathRooted(path)) path = System.IO.Path.Combine(Sekai.STPlayer.Msk.MskFile.Folder, path);
			if (!System.IO.File.Exists(path)) throw new ArgumentException("没有这个文件：" + path);
			STEpisode episode;
			try
			{
				episode = Sekai.STPlayer.Msk.MskFile.Episode(path);
			}
			catch (FormatException ex)
			{
				throw new ArgumentException("无法读取剧本：" + ex.Message);
			}
			string error;
			if ((bool?)c.Args["record"] ?? false)
			{
				var choices = new List<int>();
				if (c.Args["choices"] is JArray list) foreach (JToken t in list) choices.Add((int)t);
				error = STRecorder.Begin(new STRecorder.Options { Episode = episode, Fps = (int?)c.Args["fps"] ?? 30, Output = (string)c.Args["out"], Trace = (bool?)c.Args["trace"] ?? false, Choices = choices.ToArray() });
			}
			else
			{
				error = ListScreen().RemotePlay(episode, false);
			}
			if (error != null) throw new InvalidOperationException(error);
			c.Text($"已开始：{episode.Title}。用 status 查看进度。");
			yield break;
		}

		private IEnumerator ExportMsk(Call c)
		{
			(STCategory _, StoryType type) = ParseType((string)c.Args["type"]);
			int id = (int?)c.Args["id"] ?? throw new ArgumentException("要给 id（list_stories 的 episodes[].id）");
			STEpisode episode = STCatalog.Find(type, id) ?? throw new ArgumentException($"没有这一话：{c.Args["type"]} {id}（用 list_stories 查）");
			string path = null, error = null;
			yield return Sekai.STPlayer.Msk.MskExport.ExportEpisode(episode, (p, e) => { path = p; error = e; });
			if (error != null) throw new InvalidOperationException(error);
			c.Text("已导出：" + path);
		}

		private IEnumerator ExitStory(Call c)
		{
			if (OnTitle()) throw new InvalidOperationException("没有在播放剧情");
			STLaunch.StopChain();
			if (ScreenName() == "story")
			{
				// The story screen's own close (as its skip-all does): unloads the episode, then STLaunch goes back to the panel.
				ScreenManager.Instance.RemoveScreen(MenuScreenType.Scenario);
			}
			else
			{
				STLaunch.BackToPanel();
			}
			c.Text("正在回到开始面板。");
			yield break;
		}

		// ------------------------------------------------------------------ debug

		/// <summary>Plain fields of an object (numbers, enums, strings, flags; collections as counts; other objects as their type or null).</summary>
		private static JObject DumpFields(object o)
		{
			var d = new JObject();
			if (o == null) return d;
			for (Type t = o.GetType(); t != null && t != typeof(MonoBehaviour) && t != typeof(object); t = t.BaseType)
			{
				foreach (System.Reflection.FieldInfo f in t.GetFields(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.DeclaredOnly))
				{
					if (d.ContainsKey(f.Name)) continue;
					object v;
					try { v = f.GetValue(o); } catch (Exception ex) { d[f.Name] = "!" + ex.GetType().Name; continue; }
					if (v == null || (v is UnityEngine.Object uo && uo == null)) d[f.Name] = null;
					else if (v is string str) d[f.Name] = str.Length > 120 ? str.Substring(0, 120) : str;
					else if (v is bool || v is int || v is long || v is float || v is double) d[f.Name] = JToken.FromObject(v);
					else if (v is Enum) d[f.Name] = v.ToString();
					else if (v is System.Collections.ICollection col) d[f.Name] = $"{v.GetType().Name}[{col.Count}]";
					else d[f.Name] = "<" + v.GetType().Name + ">";
				}
			}
			return d;
		}

		private static string Path(Transform t)
		{
			string path = t.name;
			for (Transform p = t.parent; p != null; p = p.parent) path = p.name + "/" + path;
			return path;
		}

		private IEnumerator AudioMeter(Call c)
		{
			if ((string)c.Args["action"] == "stop")
			{
				int rows = STAudioMeter.Current?.Rows ?? 0;
				string path = STAudioMeter.End();
				c.Text(path != null ? $"已写入 {path}（{rows} 帧）" : "没有在测量");
				yield break;
			}
			string error = STAudioMeter.Begin((string)c.Args["bus"] ?? "MasterOut", (string)c.Args["out"] ?? throw new ArgumentException("要给 out"), (bool?)c.Args["auto"] ?? true);
			if (error != null) throw new InvalidOperationException(error);
			c.Text("开始测量。");
			yield break;
		}

		private IEnumerator AudioProbe(Call c)
		{
			if ((string)c.Args["action"] == "status")
			{
				c.Text(STAudioProbe.State);
				yield break;
			}
			var cues = new List<string>();
			if (c.Args["cues"] is JArray list) foreach (JToken t in list) cues.Add((string)t);
			string error = STAudioProbe.Begin(cues.ToArray(), (float?)c.Args["gap"] ?? 6f, (bool?)c.Args["virtual"] ?? false,
				(string)c.Args["out"] ?? throw new ArgumentException("要给 out"));
			if (error != null) throw new InvalidOperationException(error);
			c.Text("开始。");
			yield break;
		}

		private IEnumerator BlockProbe(Call c)
		{
			if ((string)c.Args["action"] == "status")
			{
				c.Text(STBlockProbe.State);
				yield break;
			}
			var steps = new List<STBlockProbe.Step>();
			if (c.Args["steps"] is JArray list)
			{
				foreach (JToken t in list)
					steps.Add(new STBlockProbe.Step { At = (float?)t["t"] ?? 0f, Block = (int?)t["block"] ?? -1, Aisac = (float?)t["aisac"] ?? float.NaN });
			}
			steps.Sort((a, b) => a.At.CompareTo(b.At));
			string error = STBlockProbe.Begin((string)c.Args["cue"] ?? throw new ArgumentException("要给 cue"), (int?)c.Args["first"] ?? 0, steps.ToArray(),
				(float?)c.Args["seconds"] ?? 60f, (string)c.Args["control"] ?? "BGM_VERTICAL", (bool?)c.Args["virtual"] ?? false,
				(string)c.Args["out"] ?? throw new ArgumentException("要给 out"));
			if (error != null) throw new InvalidOperationException(error);
			c.Text("开始。");
			yield break;
		}

		private IEnumerator StoryData(Call c)
		{
			ScenarioPlayer player = FindObjectOfType<ScenarioPlayer>();
			var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
			if (!(player != null && typeof(ScenarioPlayer).GetField("scenarioScene", flags)?.GetValue(player) is ScenarioSceneData scene))
				throw new InvalidOperationException("没有在播放剧情");
			string json = JsonUtility.ToJson(scene, true);
			string path = (string)c.Args["out"];
			if (string.IsNullOrEmpty(path))
			{
				c.Text(json);
				yield break;
			}
			System.IO.File.WriteAllText(path, json);
			c.Text($"已写入 {path}（{json.Length} 字）");
		}

		private IEnumerator DebugStory(Call c)
		{
			var o = new JObject { ["screen"] = ScreenName() };
			ScreenLayerScenario layer = FindObjectOfType<ScreenLayerScenario>();
			o["layer"] = DumpFields(layer);
			if (layer != null)
			{
				object player = typeof(ScreenLayerScenario).GetField("scenarioPlayer", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)?.GetValue(layer);
				o["player"] = DumpFields(player);
				if (player is ScenarioPlayer sp && sp.CurrentSnippet != null) o["snippet"] = DumpFields(sp.CurrentSnippet);
				var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
				if (player != null && typeof(ScenarioPlayer).GetField("scenarioScene", flags)?.GetValue(player) is ScenarioSceneData scene)
				{
					// The snippets with what each refers to: effects by type and value, talk by speaker and text.
					var list = new JArray();
					foreach (ScenarioSnippet n in scene.Snippets ?? new ScenarioSnippet[0])
					{
						var item = new JObject { ["i"] = n.Index, ["action"] = n.Action.ToString() };
						if (n.Action == ScenarioSnippet.ActionType.SpecialEffect && n.ReferenceIndex >= 0 && n.ReferenceIndex < scene.SpecialEffectData.Length)
						{
							ScenarioSnippetSpecialEffect e = scene.SpecialEffectData[n.ReferenceIndex];
							item["effect"] = e.EffectType.ToString();
							if (!string.IsNullOrEmpty(e.StringVal)) item["str"] = e.StringVal.Length > 40 ? e.StringVal.Substring(0, 40) : e.StringVal;
							item["dur"] = e.Duration;
						}
						else if (n.Action == ScenarioSnippet.ActionType.Talk && n.ReferenceIndex >= 0 && n.ReferenceIndex < scene.TalkData.Length)
						{
							ScenarioSnippetTalk t = scene.TalkData[n.ReferenceIndex];
							item["talk"] = (t.WindowDisplayName ?? string.Empty) + "：" + ((t.Body ?? string.Empty).Length > 24 ? t.Body.Substring(0, 24) : t.Body);
						}
						list.Add(item);
					}
					o["snippets"] = list;
				}
				foreach (string fader in new[] { "frontCoverFader", "backCoverFader" })
				{
					object f = typeof(ScenarioPlayer).GetField(fader, flags)?.GetValue(player);
					if (f is Component fc)
					{
						var g = fc.GetComponent<UnityEngine.UI.Graphic>();
						o[fader] = new JObject { ["active"] = fc.gameObject.activeInHierarchy, ["color"] = g != null ? g.color.ToString() : null, ["state"] = (f as ColorFader)?.CurrentState.ToString() };
					}
				}
				o["post"] = $"{Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.PostEffectType} influence={Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.Influence} mono={Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.Monochrome} tone={Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.ToneRatio}";
			}
			AssetManager assets = CP.SingletonMonoBehaviour<AssetManager>.Instance;
			if (assets != null)
			{
				var a = DumpFields(assets);
				a["BundleElementAllLoadingCount"] = assets.BundleElementAllLoadingCount;
				o["assets"] = a;
			}
			if (ScreenManager.ExistsInstance) o["ui_layer_working"] = ScreenManager.Instance.IsUILayerWorking;
			var cams = new JArray();
			foreach (Camera cam in Camera.allCameras.OrderBy(x => x.depth))
			{
				cams.Add($"{Path(cam.transform)} depth={cam.depth} clear={cam.clearFlags} bg={cam.backgroundColor} rect={cam.rect} mask={cam.cullingMask:x} rt={(cam.targetTexture != null ? cam.targetTexture.name : "-")}");
			}
			o["cameras"] = cams;
			// Opaque, light UI graphics that cover most of the screen: what can hide the whole picture.
			var covers = new JArray();
			foreach (UnityEngine.UI.Graphic g in FindObjectsOfType<UnityEngine.UI.Graphic>())
			{
				if (!g.isActiveAndEnabled || g.color.a < 0.5f || g.canvas == null) continue;
				Rect r = STRemoteInput.ScreenRectOf(g.rectTransform);
				if (r.width * r.height < Screen.width * Screen.height * 0.6f) continue;
				covers.Add($"{Path(g.transform)} {g.GetType().Name} color={g.color} canvas={g.canvas.name}/{g.canvas.renderMode}/order={g.canvas.sortingOrder} tex={(g.mainTexture != null ? g.mainTexture.name : "-")}");
			}
			o["covers"] = covers;
			c.Json(o);
			yield break;
		}

		// ------------------------------------------------------------------ coordinates

		private static float PictureHeight(int width) => Mathf.Round(width * (float)Screen.height / Screen.width);

		/// <summary>Screen rect (origin bottom left) to [x, y, w, h] in picture pixels (origin top left).</summary>
		private static JArray PictureRect(Rect r, int width)
		{
			float k = (float)width / Screen.width;
			return new JArray(Mathf.Round(r.xMin * k), Mathf.Round((Screen.height - r.yMax) * k), Mathf.Round(r.width * k), Mathf.Round(r.height * k));
		}

		private static Vector2 ScreenPoint(float x, float y, int width)
		{
			float k = Screen.width / (float)width;
			return new Vector2(x * k, Screen.height - y * k);
		}

		private static int Width(Call c) => Mathf.Clamp((int?)c.Args["width"] ?? DefaultWidth, 160, 3840);

		private IEnumerator Screenshot(Call c)
		{
			int width = Width(c);
			Rect? rect = null;
			byte[] jpg = null;
			int w = 0, h = 0;
			yield return STRemoteInput.Capture(width, rect, (data, pw, ph) =>
			{
				jpg = data;
				w = pw;
				h = ph;
			});
			if (jpg == null)
			{
				throw new InvalidOperationException("截图失败（窗口最小化或用户会话断开时画不出来）");
			}
			c.Image(jpg);
			var o = new JObject { ["width"] = w, ["height"] = h, ["screen"] = ScreenName(), ["dialogs"] = Dialogs() };
			if (rect == null && ((bool?)c.Args["ui"] ?? false))
			{
				o["ui"] = ScanJson(width, null);
			}
			c.Json(o);
		}

		// ------------------------------------------------------------------ ui

		private JArray ScanJson(int width, string filter)
		{
			lastScan.Clear();
			lastScan.AddRange(STRemoteInput.Scan());
			var items = new JArray();
			for (int i = 0; i < lastScan.Count; i++)
			{
				STRemoteInput.Item item = lastScan[i];
				string name = item.Target.gameObject.name;
				if (!string.IsNullOrEmpty(filter) && item.Text.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0 && name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0)
				{
					continue;
				}
				var o = new JObject { ["id"] = i + 1, ["kind"] = item.Kind, ["text"] = item.Text, ["name"] = name, ["rect"] = PictureRect(item.ScreenRect, width) };
				if (item.Target is UnityEngine.UI.Toggle toggle)
				{
					o["on"] = toggle.isOn;
				}
				items.Add(o);
			}
			return items;
		}

		/// <summary>The point to touch: x/y, or the centre of <c>target</c> (an id from the last list, or text on screen).</summary>
		private Vector2 TouchPoint(Call c, int width, out Component target)
		{
			target = null;
			JToken t = c.Args["target"];
			if (t != null && t.Type != JTokenType.Null)
			{
				if (t.Type == JTokenType.Integer)
				{
					int id = (int)t;
					if (id < 1 || id > lastScan.Count || lastScan[id - 1].Target == null || !lastScan[id - 1].Target.gameObject.activeInHierarchy)
					{
						throw new ArgumentException($"没有编号 {id} 的元素（编号来自最近一次 ui list，画面变了就重新 list）");
					}
					target = lastScan[id - 1].Target;
				}
				else
				{
					string text = t.ToString();
					List<STRemoteInput.Item> found = STRemoteInput.Scan();
					STRemoteInput.Item hit = found.FirstOrDefault(i => i.Text == text)
						?? found.FirstOrDefault(i => i.Text.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0)
						?? found.FirstOrDefault(i => i.Target.gameObject.name.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0);
					if (hit == null)
					{
						throw new ArgumentException($"画面上没有能点的“{text}”（ui list 看现有元素）");
					}
					target = hit.Target;
				}
				return STRemoteInput.ScreenRectOf((RectTransform)target.transform).center;
			}
			if (c.Args["x"] == null || c.Args["y"] == null)
			{
				throw new ArgumentException("要给 target，或者 x 和 y（画面坐标）");
			}
			return ScreenPoint((float)c.Args["x"], (float)c.Args["y"], width);
		}

		private IEnumerator Ui(Call c)
		{
			string action = (string)c.Args["action"] ?? "list";
			int width = Width(c);
			if (action == "list")
			{
				c.Json(new JObject { ["width"] = width, ["height"] = PictureHeight(width), ["screen"] = ScreenName(), ["dialogs"] = Dialogs(), ["items"] = ScanJson(width, (string)c.Args["filter"]) });
				yield break;
			}
			STRemoteInput input = STRemoteInput.Instance;
			if (input == null)
			{
				throw new InvalidOperationException("输入模块没有启动");
			}
			if (OnTitle())
			{
				throw new InvalidOperationException("开始面板不是游戏界面，不能点：用 list_stories 找剧情、play_story 播放");
			}
			float k = Screen.width / (float)width;
			Vector2 p;
			Component target;
			switch (action)
			{
			case "tap":
				p = TouchPoint(c, width, out _);
				yield return input.Tap(p);
				break;
			case "double_tap":
				p = TouchPoint(c, width, out _);
				yield return input.Tap(p, 2);
				break;
			case "long_press":
				p = TouchPoint(c, width, out _);
				yield return input.Hold(p, Mathf.Clamp((float?)c.Args["duration"] ?? 1f, 0.1f, 10f));
				break;
			case "drag":
			{
				p = TouchPoint(c, width, out _);
				Vector2 to;
				if (c.Args["to"] is JArray end && end.Count == 2)
				{
					to = ScreenPoint((float)end[0], (float)end[1], width);
				}
				else if (c.Args["dx"] != null || c.Args["dy"] != null)
				{
					to = p + new Vector2(((float?)c.Args["dx"] ?? 0f) * k, -((float?)c.Args["dy"] ?? 0f) * k);
				}
				else
				{
					throw new ArgumentException("drag 要给 to:[x,y] 或 dx/dy");
				}
				yield return input.Drag(p, to, Mathf.Clamp((float?)c.Args["duration"] ?? 0.3f, 0f, 10f), Mathf.Clamp((float?)c.Args["hold"] ?? 0f, 0f, 5f));
				break;
			}
			case "pinch":
				p = TouchPoint(c, width, out _);
				// Picture angles turn clockwise; the screen's y axis points up, so the screen angle is the opposite.
				yield return input.Pinch(p, Mathf.Max(10f, ((float?)c.Args["radius"] ?? 80f) * k), Mathf.Clamp((float?)c.Args["scale"] ?? 1f, 0.05f, 20f),
					-((float?)c.Args["angle"] ?? 0f), Mathf.Clamp((float?)c.Args["duration"] ?? 0.4f, 0f, 10f));
				break;
			case "scroll":
				p = TouchPoint(c, width, out _);
				yield return input.Wheel(p, Mathf.Clamp((float?)c.Args["amount"] ?? -3f, -50f, 50f));
				break;
			case "type":
			{
				string text = (string)c.Args["text"] ?? throw new ArgumentException("type 要给 text");
				target = null;
				if (c.Args["target"] != null || c.Args["x"] != null)
				{
					// Touch the field first, as a person would; the field opens for editing.
					p = TouchPoint(c, width, out target);
					yield return input.Tap(p);
					yield return null;
				}
				GameObject selected = UnityEngine.EventSystems.EventSystem.current != null ? UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject : null;
				TMPro.TMP_InputField tmp = (target as TMPro.TMP_InputField) ?? (selected != null ? selected.GetComponent<TMPro.TMP_InputField>() : null);
				UnityEngine.UI.InputField legacy = (target as UnityEngine.UI.InputField) ?? (selected != null ? selected.GetComponent<UnityEngine.UI.InputField>() : null);
				bool submit = (bool?)c.Args["submit"] ?? true;
				if (tmp != null)
				{
					tmp.text = text;
					if (submit)
					{
						tmp.onEndEdit.Invoke(tmp.text);
						tmp.onSubmit.Invoke(tmp.text);
						tmp.DeactivateInputField();
					}
				}
				else if (legacy != null)
				{
					legacy.text = text;
					if (submit)
					{
						legacy.onEndEdit.Invoke(legacy.text);
						legacy.DeactivateInputField();
					}
				}
				else
				{
					throw new InvalidOperationException("没有选中的输入框：给 target（输入框的编号或文字），或先 tap 它");
				}
				break;
			}
			case "back":
			{
				// The header registers its back button for the Android back key; otherwise look for one by name.
				Component back = ScreenManager.ExistsInstance ? ScreenManager.Instance.BackKeyChecker?.BackButton : null;
				if (back == null || !((MonoBehaviour)back).isActiveAndEnabled)
				{
					back = STRemoteInput.Scan().FirstOrDefault(i => i.Target.gameObject.name.IndexOf("back", StringComparison.OrdinalIgnoreCase) >= 0)?.Target;
				}
				if (back == null)
				{
					throw new InvalidOperationException("这个画面没有返回按钮（对话框请点它自己的按钮）");
				}
				yield return input.Tap(STRemoteInput.ScreenRectOf((RectTransform)back.transform).center);
				break;
			}
			default:
				throw new ArgumentException("不认识的 action：" + action);
			}
			float wait = Mathf.Clamp((float?)c.Args["wait"] ?? 0.5f, 0f, 10f);
			float until = Time.unscaledTime + wait;
			while (Time.unscaledTime < until)
			{
				yield return null;
			}
			var o = new JObject { ["done"] = action, ["screen"] = ScreenName(), ["dialogs"] = Dialogs() };
			if ((bool?)c.Args["shot"] ?? false)
			{
				byte[] jpg = null;
				yield return STRemoteInput.Capture(width, null, (data, pw, ph) => jpg = data);
				if (jpg != null)
				{
					c.Image(jpg);
				}
			}
			c.Json(o);
		}
	}
}
