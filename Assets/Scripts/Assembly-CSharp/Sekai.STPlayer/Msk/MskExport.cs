using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using System.Text;

namespace Sekai.STPlayer.Msk
{
	/// <summary>
	/// A game episode as a .msk story for Moesekai Story Studio: one linear graph, a new scene at each background or BGM
	/// change (Studio sets those per scene), lines with their official voices, actors entering, moving, posing and
	/// leaving, telops, sound effects, shakes and waits. Effects Studio has no counterpart for are left out.
	/// </summary>
	public static class MskExport
	{
		private const int MaxCast = 8;
		private const int MaxBeatsPerScene = 150;
		private const float PixelsPerUnit = MskSession.PixelsPerUnit;

		private sealed class Builder
		{
			public readonly StringBuilder Out = new StringBuilder();
			public readonly List<string> Scenes = new List<string>();
			public StringBuilder Scene;
			public int Beats;
			public string Bg, Bgm;
			public float BgmVolume = 0.75f;
			public string Place;
			/// <summary>A fade out not yet answered: "black" or "white" with its seconds.</summary>
			public string Fade;
			public float FadeSeconds;
		}

		/// <summary>
		/// Loads an episode's story data (downloading it when needed) and writes it as .msk into the Studio folder;
		/// done gets the file or an error.
		/// </summary>
		/// <remarks>
		/// Every step that can throw answers through done instead: an exception would end the coroutine without calling
		/// back, and the panel waited for an answer that never came (a write onto a full disk left its export at 正在导出
		/// and every later export was ignored). The yields stay outside the try blocks, as C# requires.
		/// </remarks>
		public static IEnumerator ExportEpisode(STEpisode episode, Action<string, string> done)
		{
			ScenarioSceneData data = null;
			string error = null;
			bool finished = false;
			try
			{
				string bundle = episode.Special != null ? AssetBundleNames.GetSpecialStoryScenarioBundleName(episode.Special.assetbundleName) : episode.Bundle;
				string file = episode.Special != null ? episode.Special.scenarioId : episode.ScenarioId;
				if (string.IsNullOrEmpty(bundle))
				{
					data = UnityEngine.Resources.Load<ScenarioSceneData>("Scenario/ScenarioData/" + file);
					finished = true;
				}
				else
				{
					CP.SingletonMonoBehaviour<AssetManager>.Instance.LoadAssetBundleAndDownload(bundle, file, false, false, element =>
					{
						if (element.LoadStatus == AssetManager.BundleElementLoadStatus.Success) data = element.LoadedResource as ScenarioSceneData;
						else error = "剧情数据下载失败";
						finished = true;
					});
				}
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogException(ex);
				done(null, "无法读取剧情数据：" + Reason(ex));
				yield break;
			}
			float until = UnityEngine.Time.realtimeSinceStartup + 120f;
			while (!finished && UnityEngine.Time.realtimeSinceStartup < until) yield return null;
			if (data == null)
			{
				done(null, error ?? "无法读取剧情数据");
				yield break;
			}
			string text;
			try
			{
				text = Export(data, episode.Title ?? data.ScenarioId, episode.Type == StoryType.card_story ? "card" : "story");
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogException(ex);
				done(null, "无法转换剧情数据：" + Reason(ex));
				yield break;
			}
			string path;
			try
			{
				string name = Global(episode.Type) + "_" + episode.Id + (string.IsNullOrEmpty(episode.Title) ? string.Empty : "_" + episode.Title);
				foreach (char c in Path.GetInvalidFileNameChars()) name = name.Replace(c, '_');
				Directory.CreateDirectory(MskFile.Folder);
				path = Path.Combine(MskFile.Folder, name + ".msk");
				File.WriteAllText(path, text, new UTF8Encoding(false));
			}
			catch (Exception ex)
			{
				// A full disk, no permission, a path too long.
				UnityEngine.Debug.LogException(ex);
				done(null, "无法写入剧本文件：" + Reason(ex));
				yield break;
			}
			// Outside the try: an exception of the caller's own callback is not reported as a failed write.
			done(path, null);
		}

		/// <summary>Why, in the user's words (ReSekaiErrors); the exception's own text when that gives none.</summary>
		private static string Reason(Exception ex)
		{
			string why = global::ReSekai.ReSekaiErrors.DescribeLocal(ex);
			return string.IsNullOrEmpty(why) ? ex.Message : why;
		}

		private static string Global(StoryType type) => global::ReSekai.ReSekaiRemote.TypeName(type);

		/// <param name="voiceKind">story / card / area / part: where the episode's voices live.</param>
		public static string Export(ScenarioSceneData data, string title, string voiceKind)
		{
			var master = CP.SingletonMonoBehaviour<MasterDataManager>.Instance;
			// Cast: everyone who appears, the ones with most lines first (Studio takes 8).
			var lines = new Dictionary<int, int>();
			var names = new Dictionary<int, string>();
			foreach (ScenarioSnippetTalk t in data.TalkData ?? new ScenarioSnippetTalk[0])
			{
				if (t.TalkCharacters == null || t.TalkCharacters.Length == 0) continue;
				int id = t.TalkCharacters[0].Character2dId;
				lines[id] = lines.TryGetValue(id, out int n) ? n + 1 : 1;
				if (!names.ContainsKey(id) && !string.IsNullOrEmpty(t.WindowDisplayName)) names[id] = t.WindowDisplayName;
			}
			var models = new Dictionary<int, string>();
			foreach (ScenarioCharacterResourceSet r in data.AppearCharacters ?? new ScenarioCharacterResourceSet[0])
			{
				if (!models.ContainsKey(r.Character2dId)) models[r.Character2dId] = r.CostumeType;
			}
			foreach (ScenarioSnippetCharacterLayout l in data.LayoutData ?? new ScenarioSnippetCharacterLayout[0])
			{
				if (!models.ContainsKey(l.Character2dId) && !string.IsNullOrEmpty(l.CostumeType)) models[l.Character2dId] = l.CostumeType;
			}
			var ids = new List<int>(models.Keys);
			ids.Sort((a, b) => (lines.TryGetValue(b, out int lb) ? lb : 0).CompareTo(lines.TryGetValue(a, out int la) ? la : 0));
			if (ids.Count > MaxCast) ids.RemoveRange(MaxCast, ids.Count - MaxCast);
			var keys = new Dictionary<int, string>();
			var b = new Builder();
			b.Out.Append("@story ").Append(Q(title)).Append(" region=jp id=").Append(Q("st_" + Id(data.ScenarioId))).Append('\n');
			foreach (int id in ids)
			{
				MasterCharacter2D c = master.GetMasterCharacter2D(id);
				string key = Id(c != null && !string.IsNullOrEmpty(c.assetName) ? c.assetName : "c" + id);
				while (keys.ContainsValue(key)) key += "_";
				keys[id] = key;
				b.Out.Append("@cast ").Append(key).Append(' ').Append(Q(names.TryGetValue(id, out string name) ? name : key))
					.Append(" model=").Append(Q(models[id]));
				if (c != null && c.characterType == "game_character" && c.characterId > 0) b.Out.Append(" char=").Append(c.characterId);
				b.Out.Append('\n');
			}
			b.Out.Append('\n');

			b.Bg = data.FirstBackground;
			b.Bgm = string.IsNullOrEmpty(data.FirstBgm) ? null : data.FirstBgm;
			var onStage = new Dictionary<int, float>();
			foreach (ScenarioCharacterLayout l in data.FirstLayout ?? new ScenarioCharacterLayout[0])
			{
				if (keys.ContainsKey(l.Character2dId)) onStage[l.Character2dId] = X(l.PositionSide, l.OffsetX);
			}
			NewScene(b, keys, onStage, data.FirstLayout);

			foreach (ScenarioSnippet s in data.Snippets ?? new ScenarioSnippet[0])
			{
				switch (s.Action)
				{
					case ScenarioSnippet.ActionType.Talk:
						Talk(b, data.TalkData[s.ReferenceIndex], keys, onStage, data.ScenarioId, voiceKind);
						break;
					case ScenarioSnippet.ActionType.CharacerLayout:
					case ScenarioSnippet.ActionType.CharacterMotion:
						Layout(b, data.LayoutData[s.ReferenceIndex], s.Action == ScenarioSnippet.ActionType.CharacterMotion, keys, onStage);
						break;
					case ScenarioSnippet.ActionType.SpecialEffect:
						Effect(b, data.SpecialEffectData[s.ReferenceIndex], keys, onStage);
						break;
					case ScenarioSnippet.ActionType.Sound:
						Sound(b, data.SoundData[s.ReferenceIndex], keys, onStage);
						break;
					case ScenarioSnippet.ActionType.None:
						if (s.Delay > 0.05f) Beat(b, "cue wait " + N(Math.Min(10f, s.Delay)));
						break;
				}
				if (b.Beats >= MaxBeatsPerScene) NewScene(b, keys, onStage, null);
			}
			EndScene(b, "end");
			b.Out.Append("start -> ").Append(b.Scenes.Count > 0 ? b.Scenes[0] : "end").Append("\n\n");
			b.Out.Append(b.Scene ?? new StringBuilder());
			b.Out.Append("end end ").Append(Q(title)).Append('\n');
			return b.Out.ToString();
		}

		// ------------------------------------------------------------------ scenes

		private static void NewScene(Builder b, Dictionary<int, string> keys, Dictionary<int, float> onStage, ScenarioCharacterLayout[] first)
		{
			string id = "s" + (b.Scenes.Count + 1);
			if (b.Scene != null) EndScene(b, id);
			b.Scenes.Add(id);
			var sb = b.Scene ?? new StringBuilder();
			b.Scene = sb;
			sb.Append("scene ").Append(id).Append(" {\n");
			sb.Append("  bg ").Append(string.IsNullOrEmpty(b.Bg) ? "clear" : "set " + Q(b.Bg)).Append('\n');
			sb.Append("  bgm ").Append(b.Bgm == null ? "stop" : "play " + Q(b.Bgm) + " vol=" + N(b.BgmVolume)).Append('\n');
			sb.Append("  place ").Append(string.IsNullOrEmpty(b.Place) ? "hide" : "set " + Q(b.Place)).Append('\n');
			// A fade out right before the scene change is the scene's transition.
			if (b.Fade != null) sb.Append("  transition ").Append(b.Fade == "white" ? "fadeWhite " : "fadeBlack ").Append(N(Math.Max(0.2f, Math.Min(3f, b.FadeSeconds * 2f)))).Append('\n');
			b.Fade = null;
			// Whoever is on stage carries over with fixed positions.
			sb.Append("  cast set fixed instant [");
			bool any = false;
			foreach (var kv in onStage)
			{
				sb.Append(any ? "; " : " ").Append(keys[kv.Key]).Append(" at center x=").Append(N(Clamp(kv.Value)));
				any = true;
			}
			sb.Append(any ? " ]\n" : "]\n");
			b.Beats = 0;
		}

		private static void EndScene(Builder b, string next)
		{
			if (b.Scene == null) return;
			if (b.Beats == 0) Beat(b, "cue wait 0.1");
			b.Scene.Append("} -> ").Append(next).Append("\n\n");
		}

		private static void Beat(Builder b, string text)
		{
			b.Scene.Append("  ").Append(text).Append('\n');
			b.Beats++;
		}

		// ------------------------------------------------------------------ snippets

		private static void Talk(Builder b, ScenarioSnippetTalk t, Dictionary<int, string> keys, Dictionary<int, float> onStage, string scenarioId, string voiceKind)
		{
			string body = Clip(t.Body ?? string.Empty, 500);
			int speaker = t.TalkCharacters != null && t.TalkCharacters.Length > 0 ? t.TalkCharacters[0].Character2dId : 0;
			var sb = new StringBuilder();
			if (speaker != 0 && keys.TryGetValue(speaker, out string key))
			{
				sb.Append("talk ").Append(key);
				if (!string.IsNullOrEmpty(t.WindowDisplayName)) sb.Append(" as ").Append(Q(Clip(t.WindowDisplayName, 40)));
				sb.Append(' ').Append(Q(body));
				int reactions = 0;
				foreach (ScenarioSnippetTalkMotion m in t.Motions ?? new ScenarioSnippetTalkMotion[0])
				{
					if (!keys.TryGetValue(m.Character2dId, out string mk) || !onStage.ContainsKey(m.Character2dId)) continue;
					if (m.Character2dId == speaker) sb.Append(Clips(m.MotionName, m.FacialName));
					else if (reactions++ < 4) sb.Append(" react(").Append(mk).Append(Clips(m.MotionName, m.FacialName)).Append(')');
				}
			}
			else if (!string.IsNullOrEmpty(t.WindowDisplayName))
			{
				sb.Append("talk ").Append(Q(Clip(t.WindowDisplayName, 40))).Append(' ').Append(Q(body));
			}
			else
			{
				Beat(b, "narration " + Q(body));
				return;
			}
			if (t.Voices != null && t.Voices.Length > 0 && !string.IsNullOrEmpty(t.Voices[0].VoiceId))
			{
				string voice = t.Voices[0].VoiceId;
				if (voice.StartsWith("partvoice", StringComparison.Ordinal))
				{
					// A virtual singer's stock line: from the character's part-voice set (<asset>_<unit>), as the game loads it.
					MasterCharacter2D c = CP.SingletonMonoBehaviour<MasterDataManager>.Instance.GetMasterCharacter2D(t.Voices[0].Character2dId);
					// Written as Studio writes them: v2_ / clb characters under story as part_voice_<chara>, the others as part.
					if (c != null)
					{
						string chara = c.assetName + (string.IsNullOrEmpty(c.unit) ? string.Empty : "_" + c.unit);
						bool story = chara.StartsWith("v2_", StringComparison.Ordinal) || chara.StartsWith("clb", StringComparison.Ordinal);
						sb.Append(story ? " voice(story:part_voice_" : " voice(part:").Append(chara).Append(':').Append(voice).Append(')');
					}
				}
				else
				{
					sb.Append(" voice(").Append(voiceKind).Append(':').Append(scenarioId).Append(':').Append(voice).Append(')');
				}
			}
			Beat(b, sb.ToString());
		}

		private static void Layout(Builder b, ScenarioSnippetCharacterLayout l, bool motionOnly, Dictionary<int, string> keys, Dictionary<int, float> onStage)
		{
			if (!keys.TryGetValue(l.Character2dId, out string key)) return;
			string clips = Clips(l.MotionName, l.FacialName);
			if (motionOnly || l.Type == ScenarioSnippetCharacterLayout.ActionType.None)
			{
				if (onStage.ContainsKey(l.Character2dId) && clips.Length > 0) Beat(b, "stage pose " + key + clips);
				return;
			}
			switch (l.Type)
			{
				case ScenarioSnippetCharacterLayout.ActionType.Apper:
				{
					if (onStage.Count >= 5 && !onStage.ContainsKey(l.Character2dId)) return;
					float x = Clamp(X(l.SideTo, l.SideToOffsetX));
					Beat(b, (onStage.ContainsKey(l.Character2dId) ? "stage move " : "stage enter ") + key + " at center x=" + N(x) + clips);
					onStage[l.Character2dId] = x;
					break;
				}
				case ScenarioSnippetCharacterLayout.ActionType.Move:
				{
					if (!onStage.ContainsKey(l.Character2dId)) return;
					float x = Clamp(X(l.SideTo, l.SideToOffsetX));
					Beat(b, "stage move " + key + " to center x=" + N(x) + Speed(l.MoveSpeedType) + clips);
					onStage[l.Character2dId] = x;
					break;
				}
				case ScenarioSnippetCharacterLayout.ActionType.Hide:
					if (!onStage.Remove(l.Character2dId)) return;
					Beat(b, "stage exit " + key);
					break;
				default:
					if (onStage.ContainsKey(l.Character2dId) && clips.Length > 0) Beat(b, "stage pose " + key + clips);
					break;
			}
		}

		private static void Effect(Builder b, ScenarioSnippetSpecialEffect e, Dictionary<int, string> keys, Dictionary<int, float> onStage)
		{
			switch (e.EffectType)
			{
				case ScenarioSnippetSpecialEffect.SpecialEffectType.ChangeBackground:
					if (string.IsNullOrEmpty(e.StringVal) || e.StringVal == b.Bg) return;
					b.Bg = e.StringVal;
					NewScene(b, keys, onStage, null);
					break;
				case ScenarioSnippetSpecialEffect.SpecialEffectType.Telop:
					if (!string.IsNullOrEmpty(e.StringVal)) Beat(b, "telop " + Q(Clip(e.StringVal, 120)));
					break;
				case ScenarioSnippetSpecialEffect.SpecialEffectType.PlaceInfo:
					b.Place = string.IsNullOrEmpty(e.StringVal) ? null : Clip(e.StringVal, 80);
					break;
				case ScenarioSnippetSpecialEffect.SpecialEffectType.BlackOut:
				case ScenarioSnippetSpecialEffect.SpecialEffectType.WhiteOut:
					// Becomes the next scene's transition, or a flash when it fades back in within the scene.
					b.Fade = e.EffectType == ScenarioSnippetSpecialEffect.SpecialEffectType.WhiteOut ? "white" : "black";
					b.FadeSeconds = Math.Max(0.1f, e.Duration);
					break;
				case ScenarioSnippetSpecialEffect.SpecialEffectType.BlackIn:
				case ScenarioSnippetSpecialEffect.SpecialEffectType.WhiteIn:
					if (b.Fade != null) Beat(b, "cue flash " + b.Fade + " " + N(Math.Max(0.2f, Math.Min(3f, b.FadeSeconds + Math.Max(0.1f, e.Duration)))));
					b.Fade = null;
					break;
				case ScenarioSnippetSpecialEffect.SpecialEffectType.ShakeScreen:
					Beat(b, "cue shake " + N(Math.Max(0.1f, Math.Min(10f, e.Duration > 0 ? e.Duration : 0.5f))));
					break;
			}
		}

		private static void Sound(Builder b, ScenarioSnippetSound s, Dictionary<int, string> keys, Dictionary<int, float> onStage)
		{
			if (!string.IsNullOrEmpty(s.Se))
			{
				string pack = string.IsNullOrEmpty(s.SeBundleName) ? string.Empty : s.SeBundleName.Substring(s.SeBundleName.LastIndexOf('/') + 1) + "/";
				Beat(b, "cue se " + Q(pack + s.Se) + (s.Volume > 0f && s.Volume < 1f ? " vol=" + N(s.Volume) : string.Empty));
			}
			if (s.PlayMode == ScenarioSnippetSound.SoundPlayMode.Stop && b.Bgm != null && string.IsNullOrEmpty(s.Se))
			{
				b.Bgm = null;
				NewScene(b, keys, onStage, null);
			}
			else if (!string.IsNullOrEmpty(s.Bgm) && s.Bgm != b.Bgm)
			{
				b.Bgm = s.Bgm;
				b.BgmVolume = s.Volume > 0f ? Math.Min(1f, s.Volume) : 0.75f;
				NewScene(b, keys, onStage, null);
			}
		}

		// ------------------------------------------------------------------ values

		/// <summary>The game's layout side and offset as Studio's stage x (half frame widths).</summary>
		private static float X(ScenarioCharacterLayout.Side side, float offset)
		{
			float px;
			switch (side)
			{
				case ScenarioCharacterLayout.Side.Left:
				case ScenarioCharacterLayout.Side.LeftInside:
				case ScenarioCharacterLayout.Side.LeftUnder:
				case ScenarioCharacterLayout.Side.LeftInsideUnder:
					px = -350f;
					break;
				case ScenarioCharacterLayout.Side.Right:
				case ScenarioCharacterLayout.Side.RightInside:
				case ScenarioCharacterLayout.Side.RightUnder:
				case ScenarioCharacterLayout.Side.RightInsideUnder:
					px = 350f;
					break;
				case ScenarioCharacterLayout.Side.LeftOver:
					px = -1100f;
					break;
				case ScenarioCharacterLayout.Side.RightOver:
					px = 1100f;
					break;
				default:
					px = 0f;
					break;
			}
			return (px + offset) / PixelsPerUnit;
		}

		private static float Clamp(float x) => Math.Max(-1.2f, Math.Min(1.2f, x));

		private static string Speed(ScenarioSnippetCharacterLayout.LayoutMoveSpeedType t) =>
			t == ScenarioSnippetCharacterLayout.LayoutMoveSpeedType.Fast ? " dur=0.33" : t == ScenarioSnippetCharacterLayout.LayoutMoveSpeedType.Slow ? " dur=0.75" : string.Empty;

		private static string Clips(string motion, string facial)
		{
			var sb = new StringBuilder();
			if (!string.IsNullOrEmpty(motion)) sb.Append(" motion=").Append(Q(motion.Trim()));
			if (!string.IsNullOrEmpty(facial)) sb.Append(" facial=").Append(Q(facial.Trim()));
			return sb.ToString();
		}

		private static string Clip(string s, int max) => s.Length <= max ? s : s.Substring(0, max);

		private static string N(float v) => v.ToString("0.###", CultureInfo.InvariantCulture);

		/// <summary>An id Studio accepts: [A-Za-z0-9_-], at most 32.</summary>
		private static string Id(string s)
		{
			var sb = new StringBuilder();
			foreach (char c in s ?? string.Empty) sb.Append(char.IsLetterOrDigit(c) && c < 128 || c == '_' || c == '-' ? c : '_');
			string id = sb.Length == 0 ? "x" : sb.ToString();
			return id.Length > 32 ? id.Substring(0, 32) : id;
		}

		private static string Q(string s)
		{
			var sb = new StringBuilder("\"");
			foreach (char c in s ?? string.Empty)
			{
				switch (c)
				{
					case '"': sb.Append("\\\""); break;
					case '\\': sb.Append("\\\\"); break;
					case '\n': sb.Append("\\n"); break;
					case '\r': break;
					case '\t': sb.Append("\\t"); break;
					default: sb.Append(c); break;
				}
			}
			return sb.Append('"').ToString();
		}
	}
}
