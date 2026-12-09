using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

namespace Sekai.STPlayer.Msk
{
	/// <summary>
	/// Plays a .msk story on the game's own story player: the graph's scenes become the game's story data (talk, layout,
	/// effects, sound) built just ahead of the player, a choice becomes the game's answer dialog (SimpleSelectable), and the
	/// branch picked there is added when it is picked. Variables, conditions and {{var}} text are worked out here.
	/// Not carried over (the game has no such thing): actor scale, y, mirror; telop actors=hide/dim and position; voice
	/// trims; voices from another server; custom voice files.
	/// </summary>
	public sealed class MskSession
	{
		/// <summary>The session of the story on screen (or about to start).</summary>
		public static MskSession Current { get; private set; }

		/// <summary>Stage x (-1 … 1 is the frame's half width) to the game's layout pixels.</summary>
		public const float PixelsPerUnit = 960f;
		private const int StepLimit = 4000;

		private static readonly Dictionary<string, float> SlotX = new Dictionary<string, float>
		{
			["farLeft"] = -0.75f, ["left"] = -0.365f, ["center"] = 0f, ["right"] = 0.365f, ["farRight"] = 0.75f,
		};
		private static readonly string[] SlotOrder = { "farLeft", "left", "center", "right", "farRight" };
		// The game's own framings for three, four and five actors on the standard slots.
		private static readonly float[] Trio = { -0.573f, 0f, 0.573f };
		private static readonly float[] Quartet = { -0.75f, -0.25f, 0.25f, 0.75f };
		private static readonly float[] Quintet = { -0.8f, -0.4f, 0f, 0.4f, 0.8f };

		public readonly MskStory Story;
		public readonly string ScenarioId;
		public readonly ScenarioSceneData Data;
		/// <summary>Voice bundles the story's lines use (loaded with the story).</summary>
		public readonly List<string> VoiceBundles = new List<string>();
		/// <summary>What could not be carried over, one line each (shown before playing).</summary>
		public readonly List<string> Notes = new List<string>();
		/// <summary>Choices to take without asking (recording): option numbers from 1, used in order; then the first.</summary>
		public readonly Queue<int> AutoChoices = new Queue<int>();
		public bool AutoChoose;
		/// <summary>The ending reached (title), null until then.</summary>
		public string Ending { get; private set; }

		private sealed class Actor
		{
			public string Key;
			public int Char2d;
			public string Model;
			public float X;
			public string Slot = "center";
			/// <summary>Placed with x= or lock: layout never moves it.</summary>
			public bool Pinned;
			/// <summary>Stands close to the other overlap actors (huddle).</summary>
			public bool Overlap;
			public bool New;
		}

		/// <summary>The scene's cast set was "fixed": actors stand exactly where written, no spreading.</summary>
		private bool fixedLayout;

		private readonly Dictionary<string, int> char2dOf = new Dictionary<string, int>();
		private readonly Dictionary<string, double> numbers = new Dictionary<string, double>();
		private readonly Dictionary<string, bool> flags = new Dictionary<string, bool>();
		private readonly Dictionary<string, Actor> stage = new Dictionary<string, Actor>();
		private readonly List<ScenarioSnippet> snippets = new List<ScenarioSnippet>();
		private readonly List<ScenarioSnippetTalk> talks = new List<ScenarioSnippetTalk>();
		private readonly List<ScenarioSnippetCharacterLayout> layouts = new List<ScenarioSnippetCharacterLayout>();
		private readonly List<ScenarioSnippetSpecialEffect> effects = new List<ScenarioSnippetSpecialEffect>();
		private readonly List<ScenarioSnippetSound> sounds = new List<ScenarioSnippetSound>();
		private List<MskOption> shownOptions;
		private string bgm;
		private bool started;

		private static MasterDataManager Master => CP.SingletonMonoBehaviour<MasterDataManager>.Instance;
		private static AssetBundleManager Bundles => CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;

		private MskSession(MskStory story)
		{
			Story = story;
			ScenarioId = "msk_" + (string.IsNullOrEmpty(story.Id) ? Math.Abs(story.Title.GetHashCode()).ToString(CultureInfo.InvariantCulture) : story.Id);
			Data = ScriptableObject.CreateInstance<ScenarioSceneData>();
			Data.name = ScenarioId;
			Data.ScenarioId = ScenarioId;
			Data.FirstBgm = string.Empty;
			Data.FirstBackground = string.Empty;
			Data.FirstAisacValue = string.Empty;
			Data.EpisodeMusicVideoId = string.Empty;
			Data.FirstLayout = new ScenarioCharacterLayout[0];
			Data.NeedBundleNames = new string[0];
			Data.IncludeSoundDataBundleNames = new string[0];
			Data.ScenarioSnippetCharacterLayoutModes = new ScenarioSnippetCharacterLayoutMode[0];
		}

		/// <summary>Reads the story and builds what plays up to the first choice. Throws with a message for the user.</summary>
		public static MskSession Open(MskStory story)
		{
			var session = new MskSession(story);
			session.ResolveCast();
			foreach (MskVar v in story.Vars)
			{
				if (v.IsBool) session.flags[v.Id] = v.Flag;
				else session.numbers[v.Id] = v.Number;
			}
			if (!string.Equals(story.Region, "jp", StringComparison.OrdinalIgnoreCase))
				session.Notes.Add($"剧本的服务器是 {story.Region}，这里用日服资源播放（日服没有的背景、语音会缺）");
			session.Preload();
			session.Append(story.StartId);
			Current = session;
			return session;
		}

		public static void Close(MskSession session)
		{
			if (Current == session) Current = null;
		}

		// ------------------------------------------------------------------ cast and assets

		/// <summary>Each cast member's game character (Character2d): the one whose asset name starts the model's name.</summary>
		private void ResolveCast()
		{
			List<MasterCharacter2D> all = Master.GetAllMasterCharacter2D() ?? new List<MasterCharacter2D>();
			var used = new HashSet<int>();
			foreach (MskCast cast in Story.Cast)
			{
				string m = cast.Model.StartsWith("v2_", StringComparison.Ordinal) ? cast.Model.Substring(3) : cast.Model;
				MasterCharacter2D best = null;
				foreach (MasterCharacter2D c in all)
				{
					if (string.IsNullOrEmpty(c.assetName) || !(m == c.assetName || m.StartsWith(c.assetName + "_", StringComparison.Ordinal))) continue;
					if (best == null || Better(c, best, cast, m, used)) best = c;
				}
				if (best == null && cast.CharacterId > 0) best = Master.GetMasterCharacter2D("game_character", cast.CharacterId);
				if (best == null) throw new FormatException($"角色 {cast.Key}：找不到模型 {cast.Model} 对应的游戏角色");
				if (used.Contains(best.id)) Notes.Add($"角色 {cast.Key} 和别的角色是同一个游戏角色（{best.assetName}），同时上场时会互相顶替");
				used.Add(best.id);
				char2dOf[cast.Key] = best.id;
				if (!Bundles.ExistsBundleFile(AssetBundleNames.GetLive2DModelName(cast.Model)))
					Notes.Add($"角色 {cast.Key}：资源里没有模型 {cast.Model}");
			}
		}

		private static bool Better(MasterCharacter2D c, MasterCharacter2D best, MskCast cast, string model, HashSet<int> used)
		{
			if (c.assetName.Length != best.assetName.Length) return c.assetName.Length > best.assetName.Length;
			if (used.Contains(best.id) != used.Contains(c.id)) return used.Contains(best.id);
			if (cast.CharacterId > 0 && (c.characterId == cast.CharacterId) != (best.characterId == cast.CharacterId)) return c.characterId == cast.CharacterId;
			bool cu = !string.IsNullOrEmpty(c.unit) && model.Contains(c.unit), bu = !string.IsNullOrEmpty(best.unit) && model.Contains(best.unit);
			if (cu != bu) return cu;
			return c.id < best.id;
		}

		/// <summary>
		/// Everything any branch may use goes into the data before loading (the game loads a story's assets from it once):
		/// all cast models, backgrounds, BGM and sound effects of every scene, the voice bundles. Snippets do not refer to
		/// these entries.
		/// </summary>
		private void Preload()
		{
			var characters = new List<ScenarioCharacterResourceSet>();
			foreach (MskCast cast in Story.Cast) characters.Add(new ScenarioCharacterResourceSet(char2dOf[cast.Key], cast.Model));
			Data.AppearCharacters = characters.ToArray();
			var backgrounds = new List<string>();
			foreach (MskNode node in Story.Order)
			{
				if (!(node is MskScene scene)) continue;
				if (!string.IsNullOrEmpty(scene.Background))
				{
					effects.Add(new ScenarioSnippetSpecialEffect { EffectType = ScenarioSnippetSpecialEffect.SpecialEffectType.ChangeBackground, StringVal = scene.Background, StringValSub = scene.Background });
					if (string.IsNullOrEmpty(Data.FirstBackground)) Data.FirstBackground = scene.Background;
					string bundle = "scenario/background/" + scene.Background;
					if (!backgrounds.Contains(bundle)) backgrounds.Add(bundle);
				}
				if (!string.IsNullOrEmpty(scene.Bgm)) sounds.Add(BgmSound(scene.Bgm, scene.BgmVolume));
				else if (scene.BgmSet) sounds.Add(BgmSound(SilentBgm, 1f));
				foreach (MskBeat beat in scene.Beats)
				{
					if (!string.IsNullOrEmpty(beat.Se)) sounds.Add(SeSound(beat.Se, beat.SeVolume));
					if (beat.Voice != null) VoiceBundle(beat.Voice);
				}
			}
			Data.NeedBundleNames = backgrounds.ToArray();
			Flush();
		}

		private string VoiceBundle(MskVoice v)
		{
			if (!string.IsNullOrEmpty(v.Region) && !string.Equals(v.Region, "jp", StringComparison.OrdinalIgnoreCase)) return null;
			string bundle;
			switch (v.Kind)
			{
				case "card": bundle = "sound/card_scenario/voice/" + v.ScenarioId; break;
				case "area": bundle = "sound/actionset/voice/" + v.ScenarioId; break;
				case "part": bundle = "sound/scenario/part_voice/" + v.ScenarioId; break;
				default: bundle = "sound/scenario/voice/" + v.ScenarioId; break;
			}
			if (!Bundles.ExistsBundleFile(bundle))
			{
				// Part voices live in either place: part_voice/<chara> or voice/part_voice_<chara>.
				bool prefixed = v.ScenarioId.StartsWith("part_voice_", StringComparison.Ordinal);
				string alt = v.Kind == "part" ? "sound/scenario/voice/" + (prefixed ? v.ScenarioId : "part_voice_" + v.ScenarioId)
					: v.Kind == "story" && prefixed ? "sound/scenario/part_voice/" + v.ScenarioId.Substring("part_voice_".Length) : null;
				if (alt == null || !Bundles.ExistsBundleFile(alt))
				{
					string note = $"语音包 {bundle} 不存在";
					if (!Notes.Contains(note)) Notes.Add(note);
					return null;
				}
				bundle = alt;
			}
			if (!VoiceBundles.Contains(bundle)) VoiceBundles.Add(bundle);
			return bundle;
		}

		/// <summary>Official episodes cross-fade to the new BGM over a second or so; silence is the empty bgm00000.</summary>
		public const string SilentBgm = "bgm00000";

		private static ScenarioSnippetSound BgmSound(string name, float volume) =>
			new ScenarioSnippetSound { PlayMode = ScenarioSnippetSound.SoundPlayMode.CrossFade, Bgm = name, Se = string.Empty, SeBundleName = string.Empty, Volume = volume, Duration = 1.5f };

		/// <summary>"se_pack00001_b/se0123" names its pack; a bare name comes from the packs every story loads.</summary>
		private static ScenarioSnippetSound SeSound(string path, float volume)
		{
			string pack = string.Empty, name = path;
			int slash = path.LastIndexOf('/');
			if (slash > 0)
			{
				name = path.Substring(slash + 1);
				string dir = path.Substring(0, slash);
				if (dir != "se_pack00001" && dir != "se_pack00001_b") pack = dir.StartsWith("sound/", StringComparison.Ordinal) ? dir : "sound/scenario/se/" + dir;
			}
			return new ScenarioSnippetSound { PlayMode = ScenarioSnippetSound.SoundPlayMode.CrossFade, Bgm = string.Empty, Se = name, SeBundleName = pack, Volume = volume };
		}

		// ------------------------------------------------------------------ the graph

		/// <summary>Builds from a node on until a choice (which waits for the answer) or an ending.</summary>
		private void Append(string nodeId)
		{
			for (int steps = 0; steps < StepLimit; steps++)
			{
				if (nodeId == null || !Story.Nodes.TryGetValue(nodeId, out MskNode node))
				{
					EndCard(null, null);
					break;
				}
				switch (node.Type)
				{
					case MskNodeType.Start:
						nodeId = node.Next;
						continue;
					case MskNodeType.Scene:
						Scene((MskScene)node);
						nodeId = node.Next;
						continue;
					case MskNodeType.Condition:
						nodeId = Evaluate((MskConditionNode)node);
						continue;
					case MskNodeType.Choice:
						Choice((MskChoice)node);
						Flush();
						return;
					case MskNodeType.End:
						EndCard(Text(node.Title), Text(((MskEnd)node).Subtitle));
						Ending = string.IsNullOrEmpty(node.Title) ? node.Id : node.Title;
						Flush();
						return;
				}
			}
			Flush();
		}

		private string Evaluate(MskConditionNode node)
		{
			foreach (MskRule rule in node.Rules)
			{
				if (Test(rule.Condition)) return rule.Next;
			}
			return node.Else;
		}

		private bool Test(MskCondition c)
		{
			if (c == null) return true;
			if (flags.TryGetValue(c.Var, out bool b) || flags.TryGetValue(Story.FindVar(c.Var)?.Id ?? string.Empty, out b))
			{
				bool want = c.Value == "true";
				return c.Op == "!=" ? b != want : b == want;
			}
			double n = Number(c.Var), v = double.Parse(c.Value, CultureInfo.InvariantCulture);
			switch (c.Op)
			{
				case "==": return n == v;
				case "!=": return n != v;
				case ">": return n > v;
				case ">=": return n >= v;
				case "<": return n < v;
				default: return n <= v;
			}
		}

		private double Number(string var) => numbers.TryGetValue(var, out double n) ? n : numbers.TryGetValue(Story.FindVar(var)?.Id ?? string.Empty, out n) ? n : 0.0;

		private void Apply(IEnumerable<MskVarOp> ops)
		{
			foreach (MskVarOp op in ops)
			{
				string id = Story.FindVar(op.Var)?.Id ?? op.Var;
				if (flags.ContainsKey(id))
				{
					flags[id] = op.Op == "toggle" ? !flags[id] : op.Value == "true";
					continue;
				}
				double v = op.Value != null ? double.Parse(op.Value, CultureInfo.InvariantCulture) : 0.0;
				double n = Number(id);
				numbers[id] = op.Op == "+=" ? n + v : op.Op == "-=" ? n - v : v;
			}
		}

		/// <summary>{{var}} → its value.</summary>
		private string Text(string s)
		{
			if (string.IsNullOrEmpty(s) || s.IndexOf("{{", StringComparison.Ordinal) < 0) return s ?? string.Empty;
			var sb = new StringBuilder();
			int i = 0;
			while (i < s.Length)
			{
				int open = s.IndexOf("{{", i, StringComparison.Ordinal);
				int close = open < 0 ? -1 : s.IndexOf("}}", open + 2, StringComparison.Ordinal);
				if (open < 0 || close < 0)
				{
					sb.Append(s, i, s.Length - i);
					break;
				}
				sb.Append(s, i, open - i);
				string name = s.Substring(open + 2, close - open - 2).Trim();
				MskVar v = Story.FindVar(name);
				if (v == null) sb.Append(s, open, close + 2 - open);
				else if (v.IsBool) sb.Append(flags[v.Id] ? "true" : "false");
				else sb.Append(numbers[v.Id].ToString("0.##", CultureInfo.InvariantCulture));
				i = close + 2;
			}
			return sb.ToString();
		}

		// ------------------------------------------------------------------ choices

		private void Choice(MskChoice node)
		{
			shownOptions = new List<MskOption>();
			var texts = new List<string>();
			foreach (MskOption o in node.Options)
			{
				// The game's dialog has no locked options: those whose condition fails are left out.
				if (!Test(o.Condition)) continue;
				shownOptions.Add(o);
				texts.Add(Text(o.Text).Replace('/', '／'));
			}
			if (shownOptions.Count == 0)
			{
				EndCard(null, null);
				return;
			}
			int fx = Effect(ScenarioSnippetSpecialEffect.SpecialEffectType.SimpleSelectable, string.Join("/", texts), 0f);
			Snip(ScenarioSnippet.ActionType.SpecialEffect, fx, ScenarioSnippet.ProgressType.WaitFinished);
			// The player stops once it has started the last snippet: this one waits for the answer, which adds the branch after it.
			Snip(ScenarioSnippet.ActionType.None, 0, ScenarioSnippet.ProgressType.WaitFinished);
		}

		/// <summary>ScenarioPlayer.ShowSimpleSelectable, before the dialog: true when this session answers by itself.</summary>
		public static bool TryAutoAnswer()
		{
			MskSession s = Current;
			if (s == null || s.shownOptions == null) return false;
			if (!(s.AutoChoose || s.AutoChoices.Count > 0))
			{
				s.choiceOpen = true;
				return false;
			}
			int pick = s.AutoChoices.Count > 0 ? s.AutoChoices.Dequeue() - 1 : 0;
			OnAnswer(Mathf.Clamp(pick, 0, s.shownOptions.Count - 1));
			return true;
		}

		/// <summary>The answer dialog's callback (option index): the picked branch goes in before the player moves on.</summary>
		public static void OnAnswer(int index)
		{
			MskSession s = Current;
			if (s == null || s.shownOptions == null || index < 0 || index >= s.shownOptions.Count) return;
			MskOption o = s.shownOptions[index];
			s.shownOptions = null;
			s.choiceOpen = false;
			s.Apply(o.Effects);
			s.Append(o.Next);
		}

		/// <summary>The options of the answer dialog on screen (remote status), or null.</summary>
		public IReadOnlyList<string> Waiting => choiceOpen ? shownOptions?.ConvertAll(o => Text(o.Text)) : null;

		private bool choiceOpen;

		// ------------------------------------------------------------------ scenes

		private void Scene(MskScene scene)
		{
			bool first = !started;
			started = true;
			bool fade = scene.Transition == "fadeBlack" || scene.Transition == "fadeWhite";
			bool white = scene.Transition == "fadeWhite";
			float half = Mathf.Max(0.05f, scene.TransitionDuration / 2f);
			if (fade && !first)
			{
				int cover = Effect(white ? ScenarioSnippetSpecialEffect.SpecialEffectType.WhiteOut : ScenarioSnippetSpecialEffect.SpecialEffectType.BlackOut, null, half);
				Snip(ScenarioSnippet.ActionType.SpecialEffect, cover, ScenarioSnippet.ProgressType.WaitFinished);
			}
			if (scene.BackgroundSet && !string.IsNullOrEmpty(scene.Background) && !(first && scene.Background == Data.FirstBackground))
			{
				// The bundle comes from StringVal, the file in it from StringValSub (same name for scenario backgrounds).
				int bg = Effect(ScenarioSnippetSpecialEffect.SpecialEffectType.ChangeBackground, scene.Background, 0f);
				effects[bg].StringValSub = scene.Background;
				Snip(ScenarioSnippet.ActionType.SpecialEffect, bg, ScenarioSnippet.ProgressType.WaitFinished);
			}
			if (scene.BgmSet)
			{
				if (string.IsNullOrEmpty(scene.Bgm))
				{
					if (!string.IsNullOrEmpty(bgm)) Snip(ScenarioSnippet.ActionType.Sound, Sound(BgmSound(SilentBgm, 1f)), ScenarioSnippet.ProgressType.WaitFinished);
					bgm = null;
				}
				else if (scene.Bgm != bgm)
				{
					// The first scene's BGM starts with the story, as official ones do (FirstBgm).
					if (first) Data.FirstBgm = scene.Bgm;
					else Snip(ScenarioSnippet.ActionType.Sound, Sound(BgmSound(scene.Bgm, scene.BgmVolume)), ScenarioSnippet.ProgressType.WaitFinished);
					bgm = scene.Bgm;
				}
			}
			if (scene.PlaceSet && !string.IsNullOrEmpty(scene.Place))
			{
				Snip(ScenarioSnippet.ActionType.SpecialEffect, Effect(ScenarioSnippetSpecialEffect.SpecialEffectType.PlaceInfo, Text(scene.Place), 0f));
			}
			int beat = 0;
			if (scene.CastSet != null && scene.CastAfterTelop)
			{
				// Actors come in after the leading telops (and the cues between them).
				while (beat < scene.Beats.Count && (scene.Beats[beat].Kind == MskBeatKind.Telop || scene.Beats[beat].Kind == MskBeatKind.Cue)) beat++;
			}
			if (scene.CastSet != null && !scene.CastAfterTelop) CastSet(scene);
			if (fade && !first)
			{
				int reveal = Effect(white ? ScenarioSnippetSpecialEffect.SpecialEffectType.WhiteIn : ScenarioSnippetSpecialEffect.SpecialEffectType.BlackIn, null, half);
				Snip(ScenarioSnippet.ActionType.SpecialEffect, reveal, ScenarioSnippet.ProgressType.WaitFinished);
			}
			for (int i = 0; i < scene.Beats.Count; i++)
			{
				if (i == beat && scene.CastSet != null && scene.CastAfterTelop) CastSet(scene);
				Beat(scene.Beats[i]);
			}
			if (beat >= scene.Beats.Count && scene.CastSet != null && scene.CastAfterTelop) CastSet(scene);
		}

		private void CastSet(MskScene scene)
		{
			var wanted = new HashSet<string>();
			foreach (MskActor a in scene.CastSet) wanted.Add(a.CastKey);
			foreach (string key in new List<string>(stage.Keys))
			{
				if (!wanted.Contains(key)) Exit(key, scene.CastInstant, ScenarioSnippet.ProgressType.Now);
			}
			fixedLayout = scene.CastFixed;
			var actors = new List<Actor>();
			var items = new Dictionary<Actor, MskActor>();
			foreach (MskActor a in scene.CastSet)
			{
				if (!char2dOf.ContainsKey(a.CastKey) || items.ContainsKey(StageActor(a.CastKey))) continue;
				Actor actor = Want(a, true);
				actors.Add(actor);
				items[actor] = a;
			}
			Dictionary<Actor, float> xs = Arrange(actors, new HashSet<Actor>(actors), true);
			foreach (Actor actor in actors)
			{
				Place(actor, items[actor], xs[actor], scene.CastInstant, ScenarioSnippet.ProgressType.Now);
			}
		}

		/// <summary>The stage's actor for that cast key, made (not yet shown) when it is not on stage.</summary>
		private Actor StageActor(string key)
		{
			if (!stage.TryGetValue(key, out Actor actor))
			{
				actor = new Actor { Key = key, Char2d = char2dOf[key], Model = Story.FindCast(key)?.Model, New = true };
				stage[key] = actor;
			}
			return actor;
		}

		/// <summary>An enter or move (or a cast set entry): where the actor wants to stand.</summary>
		private Actor Want(MskActor a, bool fresh)
		{
			Actor actor = StageActor(a.CastKey);
			if (a.Slot != null) actor.Slot = a.Slot;
			if (fresh || a.Overlap) actor.Overlap = a.Overlap;
			if (a.X != null)
			{
				actor.Pinned = true;
				actor.X = Mathf.Clamp(a.X.Value, -1.2f, 1.2f);
			}
			else
			{
				if (a.Lock == true) actor.Pinned = true;
				else if (a.Lock == false || fresh) actor.Pinned = false;
				if (!actor.Pinned) actor.X = SlotPos(actor.Slot);
			}
			return actor;
		}

		/// <summary>Shows a new actor at x, or moves one on stage there (with its motion and facial).</summary>
		private void Place(Actor actor, MskActor a, float x, bool instant, ScenarioSnippet.ProgressType progress)
		{
			float from = placed.TryGetValue(actor, out float shown) ? shown : actor.X;
			actor.X = x;
			if (actor.New)
			{
				actor.New = false;
				Layout(ScenarioSnippetCharacterLayout.ActionType.Apper, actor.Key, x, x, a);
				if (instant) layouts[layouts.Count - 1].MoveSpeedType = ScenarioSnippetCharacterLayout.LayoutMoveSpeedType.Fast;
				Snip(ScenarioSnippet.ActionType.CharacerLayout, layouts.Count - 1, progress, a?.Delay ?? 0f);
			}
			else if (Mathf.Abs(from - x) > 0.001f)
			{
				Layout(ScenarioSnippetCharacterLayout.ActionType.Move, actor.Key, from, x, a);
				Snip(ScenarioSnippet.ActionType.CharacerLayout, layouts.Count - 1, progress, a?.Delay ?? 0f);
			}
			else if (a != null && (a.Motion != null || a.Facial != null))
			{
				Pose(actor.Key, a.Motion, a.Facial, progress, a.Delay ?? 0f);
			}
			placed[actor] = x;
		}

		/// <summary>Where each actor last stood on screen (Want changes X before the layout runs).</summary>
		private readonly Dictionary<Actor, float> placed = new Dictionary<Actor, float>();

		// ------------------------------------------------------------------ stage layout

		private static float SlotPos(string slot) => SlotX.TryGetValue(slot ?? "center", out float x) ? x : 0f;

		private static int Rank(string slot)
		{
			int r = Array.IndexOf(SlotOrder, slot ?? "center");
			return r < 0 ? 2 : r;
		}

		private static float Gap(Actor a, Actor b, int n) => a.Overlap && b.Overlap ? 0.22f : n >= 5 ? 0.4f : 0.48f;

		private sealed class Spot
		{
			public Actor Actor;
			public float Anchor;
			public int Rank;
			public int Index;
			public bool Pinned;
			public bool Stationary;
		}

		/// <summary>
		/// Where the actors stand, as Story Studio's stage places them. A scene's cast set (initial): one actor at its slot,
		/// the standard slots in the game's framings, otherwise spread from the slots with a minimum gap between
		/// neighbours. An enter or move (incremental): pinned and standing actors stay, the moving ones go as near their
		/// slots as the gaps allow; when there is no room everyone shifts, standing actors 8× as reluctant. A fixed scene
		/// takes positions as written.
		/// </summary>
		private Dictionary<Actor, float> Arrange(List<Actor> actors, HashSet<Actor> moving, bool initial)
		{
			var result = new Dictionary<Actor, float>();
			int n = actors.Count;
			if (n == 0) return result;
			if (fixedLayout)
			{
				foreach (Actor a in actors) result[a] = moving.Contains(a) || !placed.TryGetValue(a, out float at) ? a.X : at;
				return result;
			}
			var spots = new List<Spot>();
			for (int i = 0; i < n; i++)
			{
				Actor a = actors[i];
				bool stationary = !initial && !a.Pinned && !moving.Contains(a) && placed.ContainsKey(a);
				spots.Add(new Spot
				{
					Actor = a, Index = i, Rank = Rank(a.Slot), Pinned = a.Pinned, Stationary = stationary,
					Anchor = a.Pinned ? a.X : stationary ? placed[a] : SlotPos(a.Slot),
				});
			}
			float edge = n >= 5 ? 0.8f : 0.75f;
			float[] xs = null;
			if (initial && !spots.Exists(sp => sp.Pinned))
			{
				spots.Sort((a, b) => a.Rank != b.Rank ? a.Rank.CompareTo(b.Rank) : a.Index.CompareTo(b.Index));
				if (n == 1)
				{
					xs = new[] { spots[0].Anchor };
				}
				else if (!spots.Exists(sp => sp.Actor.Overlap))
				{
					string slots = string.Join(",", spots.ConvertAll(sp => sp.Actor.Slot));
					xs = slots == "left,center,right" ? (float[])Trio.Clone() : slots == "farLeft,left,right,farRight" ? (float[])Quartet.Clone()
						: slots == "farLeft,left,center,right,farRight" ? (float[])Quintet.Clone() : null;
				}
				if (xs == null) xs = Solve(spots, sp => false, sp => 1f, edge, false, n);
			}
			else
			{
				spots.Sort((a, b) => a.Anchor != b.Anchor ? a.Anchor.CompareTo(b.Anchor) : a.Rank != b.Rank ? a.Rank.CompareTo(b.Rank) : a.Index.CompareTo(b.Index));
				if (n == 1) xs = new[] { spots[0].Anchor };
				if (xs == null && !initial) xs = Solve(spots, sp => sp.Pinned || sp.Stationary, sp => 1f, edge, true, n);
				if (xs == null) xs = Solve(spots, sp => sp.Pinned, sp => sp.Stationary ? 8f : 1f, edge, false, n);
			}
			for (int i = 0; i < n; i++) result[spots[i].Actor] = xs[i];
			return result;
		}

		/// <summary>
		/// Fixed spots stay at their anchors; each run of free spots between them goes as near its anchors as the minimum
		/// gaps allow (least squares, weighted), inside the stage edges. Strict: null when a run does not fit; otherwise
		/// the run's gaps shrink to fit.
		/// </summary>
		private static float[] Solve(List<Spot> spots, Func<Spot, bool> isFixed, Func<Spot, float> weightOf, float edge, bool strict, int n)
		{
			int count = spots.Count;
			var xs = new float[count];
			int i = 0;
			while (i < count)
			{
				if (isFixed(spots[i]))
				{
					xs[i] = spots[i].Anchor;
					i++;
					continue;
				}
				int s = i;
				while (i < count && !isFixed(spots[i])) i++;
				int m = i - s;
				float left = s > 0 ? spots[s - 1].Anchor + Gap(spots[s - 1].Actor, spots[s].Actor, n) : -edge;
				float right = i < count ? spots[i].Anchor - Gap(spots[i - 1].Actor, spots[i].Actor, n) : edge;
				var offset = new float[m];
				for (int k = 1; k < m; k++) offset[k] = offset[k - 1] + Gap(spots[s + k - 1].Actor, spots[s + k].Actor, n);
				float span = offset[m - 1];
				if (right - left < span - 0.0001f)
				{
					if (strict) return null;
					float scale = span > 0f ? Mathf.Max(0f, right - left) / span : 0f;
					for (int k = 0; k < m; k++) offset[k] *= scale;
					span = offset[m - 1];
				}
				// With z = x - offset the gaps become "z never decreases": pool neighbours that break it into their weighted mean.
				var first = new List<int>();
				var sum = new List<float>();
				var weight = new List<float>();
				for (int k = 0; k < m; k++)
				{
					float w = weightOf(spots[s + k]);
					first.Add(k);
					sum.Add(w * (spots[s + k].Anchor - offset[k]));
					weight.Add(w);
					while (first.Count >= 2)
					{
						int last = first.Count - 1;
						if (sum[last - 1] / weight[last - 1] <= sum[last] / weight[last]) break;
						sum[last - 1] += sum[last];
						weight[last - 1] += weight[last];
						first.RemoveAt(last);
						sum.RemoveAt(last);
						weight.RemoveAt(last);
					}
				}
				float hi = Mathf.Max(left, right - span);
				for (int b = 0; b < first.Count; b++)
				{
					float z = Mathf.Clamp(sum[b] / weight[b], left, hi);
					int end = b + 1 < first.Count ? first[b + 1] : m;
					for (int k = first[b]; k < end; k++) xs[s + k] = Mathf.Round((z + offset[k]) * 1000f) / 1000f;
				}
			}
			return xs;
		}

		// ------------------------------------------------------------------ beats

		private void Beat(MskBeat b)
		{
			switch (b.Kind)
			{
				case MskBeatKind.Talk:
				case MskBeatKind.Narration:
					Talk(b);
					break;
				case MskBeatKind.Telop:
					Snip(ScenarioSnippet.ActionType.SpecialEffect, Effect(ScenarioSnippetSpecialEffect.SpecialEffectType.Telop, Text(b.Body), 0f), ScenarioSnippet.ProgressType.WaitFinished);
					break;
				case MskBeatKind.Stage:
					StageWave(b.Stage, b.Parallel);
					break;
				case MskBeatKind.Cue:
					Cue(b);
					break;
				case MskBeatKind.Set:
					Apply(b.Ops);
					break;
			}
		}

		private void Talk(MskBeat b)
		{
			if (!string.IsNullOrEmpty(b.Se)) Snip(ScenarioSnippet.ActionType.Sound, Sound(SeSound(b.Se, b.SeVolume)), ScenarioSnippet.ProgressType.WaitFinished);
			var talk = new ScenarioSnippetTalk
			{
				Body = Text(b.Body),
				WindowDisplayName = string.Empty,
				// The player reads TalkCharacters[0] of every line; narration has character 0.
				TalkCharacters = new[] { new ScenarioSnippetTalkCharacter(0) },
				Motions = new ScenarioSnippetTalkMotion[0],
				Voices = new ScenarioSnippetTalkVoice[0],
				// As official episodes have them: speed and font size 0 (the defaults), motions follow play time.
				LipSync = ScenarioSnippetTalk.LipSyncMode.Text,
				MotionChangeFrom = ScenarioSnippetTalk.MotionChangeFactor.PlayTime,
			};
			if (b.Kind == MskBeatKind.Talk)
			{
				MskCast cast = b.SpeakerKey != null ? Story.FindCast(b.SpeakerKey) : null;
				talk.WindowDisplayName = Text(b.SpeakerName ?? cast?.Name ?? string.Empty);
				var motions = new List<ScenarioSnippetTalkMotion>();
				if (cast != null)
				{
					int id = char2dOf[cast.Key];
					talk.TalkCharacters = new[] { new ScenarioSnippetTalkCharacter(id) };
					if (stage.ContainsKey(cast.Key) && (b.Motion != null || b.Facial != null)) motions.Add(new ScenarioSnippetTalkMotion(id, b.Motion ?? string.Empty, b.Facial ?? string.Empty, 0f));
					string bundle = b.Voice != null ? VoiceBundle(b.Voice) : null;
					if (bundle != null)
					{
						talk.Voices = new[] { new ScenarioSnippetTalkVoice(id, b.Voice.VoiceId, 1f) };
						talk.LipSync = ScenarioSnippetTalk.LipSyncMode.Voice;
						if (b.Voice.Start != null || b.Voice.End != null) Note("语音截取（[start..end]）不支持，整段播放");
					}
				}
				foreach (MskReaction r in b.Reactions)
				{
					if (char2dOf.TryGetValue(r.CastKey, out int rid) && stage.ContainsKey(r.CastKey)) motions.Add(new ScenarioSnippetTalkMotion(rid, r.Motion ?? string.Empty, r.Facial ?? string.Empty, 0f));
				}
				talk.Motions = motions.ToArray();
			}
			talks.Add(talk);
			Snip(ScenarioSnippet.ActionType.Talk, talks.Count - 1, ScenarioSnippet.ProgressType.WaitFinished);
		}

		/// <summary>
		/// One stage beat (or a sync wave): exits, then poses, then enters and moves, laid out together. Its first step
		/// waits for what came before (unless parallel), the others start with it.
		/// </summary>
		private void StageWave(List<MskActor> items, bool parallel)
		{
			bool waited = parallel;
			ScenarioSnippet.ProgressType Next()
			{
				if (waited) return ScenarioSnippet.ProgressType.Now;
				waited = true;
				return ScenarioSnippet.ProgressType.WaitFinished;
			}
			foreach (MskActor a in items)
			{
				if (a.Action == "exit" && stage.ContainsKey(a.CastKey)) Exit(a.CastKey, a.Instant, Next(), a.Delay ?? 0f);
			}
			foreach (MskActor a in items)
			{
				if (a.Action != "pose" || !stage.TryGetValue(a.CastKey, out Actor actor)) continue;
				if (a.Lock != null) actor.Pinned = a.Lock.Value;
				Pose(a.CastKey, a.Motion, a.Facial, Next(), a.Delay ?? 0f);
			}
			var moving = new HashSet<Actor>();
			var wants = new Dictionary<Actor, MskActor>();
			foreach (MskActor a in items)
			{
				if (a.Action != "enter" && a.Action != "move" || !char2dOf.ContainsKey(a.CastKey)) continue;
				Actor actor = Want(a, a.Action == "enter" && !stage.ContainsKey(a.CastKey));
				moving.Add(actor);
				wants[actor] = a;
				if (a.Scale != null || a.Y != null || a.Mirror == true) Note("角色的 scale、y、mirror 游戏里没有，忽略");
			}
			if (moving.Count == 0) return;
			var actors = new List<Actor>(stage.Values);
			Dictionary<Actor, float> xs = Arrange(actors, moving, false);
			foreach (Actor actor in actors)
			{
				wants.TryGetValue(actor, out MskActor a);
				if (a == null && placed.TryGetValue(actor, out float at) && Mathf.Abs(at - xs[actor]) < 0.001f) continue;
				Place(actor, a, xs[actor], a?.Instant ?? false, Next());
			}
		}

		private ScenarioSnippetCharacterLayout Layout(ScenarioSnippetCharacterLayout.ActionType type, string key, float fromX, float toX, MskActor a)
		{
			MskCast cast = Story.FindCast(key);
			var l = new ScenarioSnippetCharacterLayout
			{
				Type = type,
				SideFrom = ScenarioCharacterLayout.Side.Center,
				SideFromOffsetX = fromX * PixelsPerUnit,
				SideTo = ScenarioCharacterLayout.Side.Center,
				SideToOffsetX = toX * PixelsPerUnit,
				Character2dId = char2dOf[key],
				CostumeType = cast?.Model ?? string.Empty,
				MotionName = a?.Motion ?? string.Empty,
				FacialName = a?.Facial ?? string.Empty,
				DepthType = a?.Z == null ? ScenarioSnippetCharacterLayout.LayoutDepthType.None : a.Z > 0 ? ScenarioSnippetCharacterLayout.LayoutDepthType.Front : ScenarioSnippetCharacterLayout.LayoutDepthType.Back,
				MoveSpeedType = Speed(a?.Duration),
			};
			layouts.Add(l);
			return l;
		}

		private static ScenarioSnippetCharacterLayout.LayoutMoveSpeedType Speed(float? seconds)
		{
			if (seconds == null) return ScenarioSnippetCharacterLayout.LayoutMoveSpeedType.Normal;
			return seconds <= 0.4f ? ScenarioSnippetCharacterLayout.LayoutMoveSpeedType.Fast : seconds >= 0.65f ? ScenarioSnippetCharacterLayout.LayoutMoveSpeedType.Slow : ScenarioSnippetCharacterLayout.LayoutMoveSpeedType.Normal;
		}

		private void Pose(string key, string motion, string facial, ScenarioSnippet.ProgressType progress, float delay)
		{
			if (!stage.TryGetValue(key, out Actor actor) || (motion == null && facial == null)) return;
			Layout(ScenarioSnippetCharacterLayout.ActionType.None, key, actor.X, actor.X, new MskActor { Motion = motion, Facial = facial });
			Snip(ScenarioSnippet.ActionType.CharacterMotion, layouts.Count - 1, progress, delay);
		}

		private void Exit(string key, bool instant, ScenarioSnippet.ProgressType progress, float delay = 0f)
		{
			if (!stage.TryGetValue(key, out Actor actor)) return;
			Layout(ScenarioSnippetCharacterLayout.ActionType.Hide, key, actor.X, actor.X, null);
			Snip(ScenarioSnippet.ActionType.CharacerLayout, layouts.Count - 1, progress, delay);
			stage.Remove(key);
			placed.Remove(actor);
		}

		private void Cue(MskBeat b)
		{
			switch (b.CueType)
			{
				case "se":
					Snip(ScenarioSnippet.ActionType.Sound, Sound(SeSound(b.Se, b.SeVolume)));
					break;
				case "flash":
				{
					bool white = b.Color != "black";
					float half = Mathf.Max(0.05f, (b.Duration ?? 0.3f) / 2f);
					Snip(ScenarioSnippet.ActionType.SpecialEffect, Effect(white ? ScenarioSnippetSpecialEffect.SpecialEffectType.WhiteOut : ScenarioSnippetSpecialEffect.SpecialEffectType.BlackOut, null, half), ScenarioSnippet.ProgressType.WaitFinished);
					Snip(ScenarioSnippet.ActionType.SpecialEffect, Effect(white ? ScenarioSnippetSpecialEffect.SpecialEffectType.WhiteIn : ScenarioSnippetSpecialEffect.SpecialEffectType.BlackIn, null, half), ScenarioSnippet.ProgressType.WaitFinished);
					break;
				}
				case "shake":
					Snip(ScenarioSnippet.ActionType.SpecialEffect, Effect(ScenarioSnippetSpecialEffect.SpecialEffectType.ShakeScreen, null, b.Duration ?? 0.5f));
					break;
				case "wait":
					Snip(ScenarioSnippet.ActionType.None, 0, ScenarioSnippet.ProgressType.WaitFinished, b.Duration ?? 0.5f);
					break;
			}
		}

		/// <summary>The ending: a telop with title and subtitle, then fade out.</summary>
		private void EndCard(string title, string subtitle)
		{
			string text = string.IsNullOrEmpty(subtitle) ? title : string.IsNullOrEmpty(title) ? subtitle : title + "\n" + subtitle;
			if (!string.IsNullOrEmpty(text)) Snip(ScenarioSnippet.ActionType.SpecialEffect, Effect(ScenarioSnippetSpecialEffect.SpecialEffectType.Telop, text, 0f), ScenarioSnippet.ProgressType.WaitFinished);
			Snip(ScenarioSnippet.ActionType.SpecialEffect, Effect(ScenarioSnippetSpecialEffect.SpecialEffectType.BlackOut, null, 2f), ScenarioSnippet.ProgressType.WaitFinished);
		}

		// ------------------------------------------------------------------ data

		private void Note(string text)
		{
			if (!Notes.Contains(text)) Notes.Add(text);
		}

		private int Effect(ScenarioSnippetSpecialEffect.SpecialEffectType type, string text, float duration)
		{
			effects.Add(new ScenarioSnippetSpecialEffect { EffectType = type, StringVal = text ?? string.Empty, StringValSub = string.Empty, Duration = duration });
			return effects.Count - 1;
		}

		private int Sound(ScenarioSnippetSound s)
		{
			sounds.Add(s);
			return sounds.Count - 1;
		}

		private void Snip(ScenarioSnippet.ActionType action, int reference, ScenarioSnippet.ProgressType progress = ScenarioSnippet.ProgressType.Now, float delay = 0f)
		{
			snippets.Add(new ScenarioSnippet { Index = snippets.Count, Action = action, ReferenceIndex = reference, ProgressBehavior = progress, Delay = delay });
		}

		/// <summary>New arrays into the data (the player reads them afresh at every step).</summary>
		private void Flush()
		{
			Data.Snippets = snippets.ToArray();
			Data.TalkData = talks.ToArray();
			Data.LayoutData = layouts.ToArray();
			Data.SpecialEffectData = effects.ToArray();
			Data.SoundData = sounds.ToArray();
		}
	}
}
