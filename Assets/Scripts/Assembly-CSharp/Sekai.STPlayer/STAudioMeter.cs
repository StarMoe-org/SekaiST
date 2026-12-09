using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;
using CriWare;
using ReSekai.Audio;
using UnityEngine;

namespace Sekai.STPlayer
{
	/// <summary>
	/// Test aid for the recording mixdown: logs the real sound engine's bus levels every frame (RMS and peak per
	/// channel) with the story line on screen, so a real-time playback can be compared with a recording's mix.
	/// Remote tool audio_meter. Several buses: "MasterOut,REVERB"; the first has the plain column names, the others
	/// theirs prefixed with the bus name.
	/// </summary>
	public sealed class STAudioMeter : MonoBehaviour
	{
		public static STAudioMeter Current { get; private set; }

		private string[] buses;
		private string path;
		private string pendingEvent;
		private bool auto;
		private bool autoDone;
		private float t0;
		private int rows;
		private StringBuilder csv;
		private ScenarioPlayer player;

		public int Rows => rows;

		/// <summary>Returns an error, or null.</summary>
		public static string Begin(string busName, string outPath, bool autoMode)
		{
			if (Current != null) return "已经在测量";
			string[] names = busName.Split(',');
			var header = new StringBuilder("t,snippet");
			for (int i = 0; i < names.Length; i++)
			{
				names[i] = names[i].Trim();
				CriAtomExAsr.AttachBusAnalyzer(names[i], 20, 0);
				string p = i == 0 ? string.Empty : names[i] + "_";
				header.Append(',').Append(p).Append("rms_l,").Append(p).Append("rms_r,").Append(p).Append("peak_l,").Append(p).Append("peak_r");
			}
			var go = new GameObject("STAudioMeter");
			DontDestroyOnLoad(go);
			Current = go.AddComponent<STAudioMeter>();
			Current.buses = names;
			Current.csv = header.Append(",voice_rms,event\n");
			Current.path = outPath;
			Current.auto = autoMode;
			Current.t0 = Time.realtimeSinceStartup;
			return null;
		}

		/// <summary>Writes the log and returns its path, or null when not measuring.</summary>
		public static string End()
		{
			STAudioMeter m = Current;
			if (m == null) return null;
			foreach (string bus in m.buses) CriAtomExAsr.DetachBusAnalyzer(bus);
			Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(m.path)) ?? ".");
			File.WriteAllText(m.path, m.csv.ToString());
			Current = null;
			Destroy(m.gameObject);
			return m.path;
		}

		private void LateUpdate()
		{
			if (player == null || !player) player = FindObjectOfType<ScenarioPlayer>();
			if (auto && !autoDone && player != null && player.IsPlaying)
			{
				player.ReSekaiSetAutoMode(true);
				autoDone = true;
			}
			int snippet = player != null && player.CurrentSnippet != null ? player.CurrentSnippet.Index : -1;
			CultureInfo c = CultureInfo.InvariantCulture;
			csv.Append((Time.realtimeSinceStartup - t0).ToString("F4", c)).Append(',').Append(snippet);
			foreach (string bus in buses)
			{
				CriAtomExAsr.GetBusAnalyzerInfo(bus, out CriAtomExAsr.BusAnalyzerInfo info);
				if (info.rmsLevels == null || info.peakLevels == null)
				{
					csv.Append(",0,0,0,0");
					continue;
				}
				int right = info.numChannels > 1 ? 1 : 0;
				csv.Append(',').Append(info.rmsLevels[0].ToString("G5", c)).Append(',').Append(info.rmsLevels[right].ToString("G5", c))
					.Append(',').Append(info.peakLevels[0].ToString("G5", c)).Append(',').Append(info.peakLevels[right].ToString("G5", c));
			}
			csv.Append(',').Append(VirtualAtom.VoiceRms().ToString("G5", c)).Append(',').Append(pendingEvent).Append('\n');
			pendingEvent = null;
			rows++;
		}

		/// <summary>Marks the next row (as which cue the probe started).</summary>
		public static void Event(string text)
		{
			if (Current != null) Current.pendingEvent = text;
		}
	}

	/// <summary>
	/// Test aid for the effect buses: plays sound effect cues of the open story one after another, either for real
	/// with every bus measured (STAudioMeter), or virtually and mixed down with each bus's output written alone, so the
	/// two can be compared bus by bus. Remote tool audio_probe.
	/// </summary>
	public sealed class STAudioProbe : MonoBehaviour
	{
		public const string AllBuses = "MasterOut,REVERB,DELAY,REVERB_VL,REVERB_ROOM,REVERB_VL2";
		public static string State { get; private set; } = "idle";
		private static STAudioProbe current;

		/// <summary>Returns an error, or null.</summary>
		public static string Begin(string[] cues, float gap, bool virtualMode, string outPrefix)
		{
			if (current != null) return "已经在测";
			if (FindObjectOfType<ScenarioPlayer>() == null) return "要先打开一个剧情（剧情的音效包才会加载）";
			if (cues.Length == 0) return "要给 cues";
			var go = new GameObject("STAudioProbe");
			DontDestroyOnLoad(go);
			current = go.AddComponent<STAudioProbe>();
			State = "running";
			current.StartCoroutine(current.Run(cues, gap, virtualMode, outPrefix));
			return null;
		}

		private IEnumerator Run(string[] cues, float gap, bool virtualMode, string prefix)
		{
			Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(prefix)) ?? ".");
			var sound = global::CP.SingletonMonoBehaviour<SoundManager>.Instance;
			// Silence first: no story line moves on, nothing else plays (BGM, voice) to cover the effect tails.
			FindObjectOfType<ScenarioPlayer>()?.ReSekaiSetAutoMode(false);
			sound.StopAll();
			float quiet = Time.realtimeSinceStartup + 2f;
			while (Time.realtimeSinceStartup < quiet) yield return null;
			if (!virtualMode)
			{
				string error = STAudioMeter.Begin(AllBuses, prefix + ".real.csv", false);
				if (error != null)
				{
					Finish("error: " + error);
					yield break;
				}
				float t0 = Time.realtimeSinceStartup;
				for (int i = 0; i < cues.Length; i++)
				{
					while (Time.realtimeSinceStartup < t0 + i * gap) yield return null;
					sound.PlaySEOneShot(cues[i]);
					STAudioMeter.Event(cues[i]);
				}
				while (Time.realtimeSinceStartup < t0 + cues.Length * gap) yield return null;
				Finish("done: " + STAudioMeter.End());
				yield break;
			}

			const int fps = 60;
			VirtualAtom.Begin(1.0 / fps);
			VirtualAtom.StartClock();
			int f0 = Time.frameCount;
			for (int i = 0; i < cues.Length; i++)
			{
				while (Time.frameCount < f0 + Mathf.RoundToInt(i * gap * fps)) yield return null;
				sound.PlaySEOneShot(cues[i]);
			}
			while (Time.frameCount < f0 + Mathf.RoundToInt(cues.Length * gap * fps)) yield return null;
			double length = VirtualAtom.End();
			AtomMixdown.Result mix = AtomMixdown.Render(prefix + ".virtual.wav", length, 44100, prefix + ".virtual.cues.csv", prefix + ".virtual");
			Finish($"done: {prefix}.virtual.wav ({length:F2} s; {mix.Summary})");
		}

		private void Finish(string state)
		{
			State = state;
			current = null;
			Destroy(gameObject);
		}
	}
	/// <summary>
	/// Test aid for block-sequence BGMs (remote tool block_probe): in an open story, plays a BGM through the game's
	/// BGM path from a first block, sends block requests and AISAC values at set playback times, and logs every block
	/// change with the playback time. Real engine (plus the MasterOut levels) or virtual (plus the mix), to compare.
	/// </summary>
	public sealed class STBlockProbe : MonoBehaviour
	{
		public struct Step
		{
			public float At;
			public int Block;   // -1: none
			public float Aisac; // NaN: none
		}

		public static string State { get; private set; } = "idle";
		private static STBlockProbe current;

		/// <summary>Returns an error, or null.</summary>
		public static string Begin(string cue, int first, Step[] steps, float seconds, string control, bool virtualMode, string outPrefix)
		{
			if (current != null) return "已经在测";
			if (FindObjectOfType<ScenarioPlayer>() == null) return "要先打开用这首 BGM 的剧情（BGM 包才会加载）";
			if (!global::CP.SingletonMonoBehaviour<SoundManager>.Instance.ExistsCueName(cue)) return "没有加载这首 BGM：" + cue;
			var go = new GameObject("STBlockProbe");
			DontDestroyOnLoad(go);
			current = go.AddComponent<STBlockProbe>();
			State = "running";
			current.StartCoroutine(current.Run(cue, first, steps, seconds, control, virtualMode, outPrefix));
			return null;
		}

		private IEnumerator Run(string cue, int first, Step[] steps, float seconds, string control, bool virtualMode, string prefix)
		{
			Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(prefix)) ?? ".");
			var sound = global::CP.SingletonMonoBehaviour<SoundManager>.Instance;
			FindObjectOfType<ScenarioPlayer>()?.ReSekaiSetAutoMode(false);
			sound.StopAll();
			float quiet = Time.realtimeSinceStartup + 1f;
			while (Time.realtimeSinceStartup < quiet) yield return null;
			string mode = virtualMode ? "virtual" : "real";
			if (virtualMode)
			{
				VirtualAtom.Begin(1.0 / 60.0);
				VirtualAtom.StartClock();
			}
			else
			{
				string error = STAudioMeter.Begin("MasterOut", prefix + ".real.levels.csv", false);
				if (error != null)
				{
					Finish("error: " + error);
					yield break;
				}
			}
			var log = new StringBuilder("time_ms,event,value\n");
			sound.SetFirstBGMBlockIndex(first);
			uint id = sound.PlayBGM(cue, 0f, isSameBGMRewind: true);
			int next = 0, block = int.MinValue;
			long ms = 0;
			while (ms < seconds * 1000f)
			{
				CriAtomExPlayback? pb = sound.GetPlayback(id);
				if (pb.HasValue)
				{
					ms = pb.Value.GetTime();
					int now = pb.Value.GetCurrentBlockIndex();
					if (now != block)
					{
						log.Append(ms).Append(",block,").Append(now).Append('\n');
						block = now;
					}
					for (; next < steps.Length && ms >= steps[next].At * 1000f; next++)
					{
						if (steps[next].Block >= 0)
						{
							sound.SetBGMBlockIndex(id, steps[next].Block);
							log.Append(ms).Append(",request,").Append(steps[next].Block).Append('\n');
						}
						if (!float.IsNaN(steps[next].Aisac))
						{
							sound.SetValueToBGMAISAC(cue, control, steps[next].Aisac);
							log.Append(ms).Append(",aisac,").Append(steps[next].Aisac.ToString(CultureInfo.InvariantCulture)).Append('\n');
							if (!virtualMode) STAudioMeter.Event("aisac " + steps[next].Aisac.ToString(CultureInfo.InvariantCulture));
						}
					}
				}
				else if (Time.realtimeSinceStartup > quiet + 10f && ms == 0)
				{
					log.Append("0,error,no playback\n");
					break;
				}
				yield return null;
			}
			File.WriteAllText(prefix + "." + mode + ".blocks.csv", log.ToString());
			sound.StopAll();
			string result;
			if (virtualMode)
			{
				double length = VirtualAtom.End();
				AtomMixdown.Result mix = AtomMixdown.Render(prefix + ".virtual.wav", length, 44100, prefix + ".virtual.cues.csv");
				result = $"{prefix}.virtual.blocks.csv, {prefix}.virtual.wav ({length:F2} s; {mix.Summary})";
			}
			else result = $"{prefix}.real.blocks.csv; levels: {STAudioMeter.End()}";
			Finish("done: " + result);
		}

		private void Finish(string state)
		{
			State = state;
			current = null;
			Destroy(gameObject);
		}
	}
}
