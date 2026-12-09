using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using CriWare;
using UnityEngine;

namespace ReSekai.Audio
{
	/// <summary>
	/// CRI Atom playback without the sound engine. While <see cref="Active"/>, players start virtual playbacks that
	/// follow the frame clock (one fixed step per rendered frame) instead of real time: status, play time, block
	/// index and analyzer levels are computed from the decoded waveforms, and every start, volume update, fade,
	/// pause and stop is kept so <see cref="AtomMixdown"/> can render the mix afterwards.
	/// Called from small hooks in CriAtomExPlayer, CriAtomExPlayback, CriAtomExOutputAnalyzer, CriAtomExAcb and
	/// CriAtomExCategory (both the SDK and the game-wrapper branches).
	/// </summary>
	public static class VirtualAtom
	{
		/// <summary>Virtual playback ids live in a range the native library does not hand out.</summary>
		private const uint IdMask = 0xFF000000u;
		private const uint IdTag = 0x7E000000u;

		public sealed class Pcm
		{
			public float[] Samples; // interleaved
			public int Channels;
			public int Rate;
			public int Frames;
			public bool Loops;
			public int LoopStart;
			public int LoopEnd;
		}

		/// <summary>A loaded cue sheet: its bytes (or paths) and the waveforms decoded so far.</summary>
		public sealed class AcbSource
		{
			public byte[] Data;
			public IntPtr Ptr;
			public int Size;
			public string AcbPath;
			public string AwbPath;
			private AcbFile file;
			private bool failed;
			private readonly Dictionary<int, Pcm> pcm = new Dictionary<int, Pcm>();

			public AcbFile File
			{
				get
				{
					if (file == null && !failed)
					{
						try
						{
							byte[] acb = Data ?? (Ptr != IntPtr.Zero ? Copy(Ptr, Size) : ReadFile(AcbPath));
							byte[] awb = string.IsNullOrEmpty(AwbPath) ? null : ReadFile(AwbPath);
							file = new AcbFile(acb, awb);
						}
						catch (Exception ex)
						{
							failed = true;
							Debug.LogWarning($"[VirtualAtom] cue sheet {AcbPath ?? "(memory)"} unreadable: {ex.Message}");
						}
					}
					return file;
				}
			}

			public Pcm GetPcm(AcbFile.Waveform w)
			{
				if (pcm.TryGetValue(w.Index, out Pcm p)) return p;
				p = null;
				try
				{
					HcaDecoder hca = File?.OpenWaveform(w);
					if (hca != null)
					{
						p = new Pcm
						{
							Samples = hca.DecodeAll(),
							Channels = hca.Channels,
							Rate = hca.SampleRate,
							Frames = hca.SampleCount,
							Loops = hca.LoopFlag,
							LoopStart = hca.LoopStartSample,
							LoopEnd = Math.Min(hca.LoopEndSample, hca.SampleCount)
						};
					}
				}
				catch (Exception ex)
				{
					Debug.LogWarning($"[VirtualAtom] waveform {w.Index} undecodable: {ex.Message}");
				}
				pcm[w.Index] = p;
				return p;
			}

			private static byte[] Copy(IntPtr ptr, int size)
			{
				var b = new byte[size];
				System.Runtime.InteropServices.Marshal.Copy(ptr, b, 0, size);
				return b;
			}

			private static byte[] ReadFile(string path)
			{
				if (string.IsNullOrEmpty(path)) return null;
				lock (acbLock)
				{
					if (fileData.TryGetValue(path, out byte[] fetched)) return fetched;
				}
				if (System.IO.File.Exists(path)) return System.IO.File.ReadAllBytes(path);
				string inStreaming = Path.Combine(Common.streamingAssetsPath, path);
				return System.IO.File.ReadAllBytes(inStreaming);
			}
		}

		public sealed class Player
		{
			public string Label = string.Empty;
			public AcbSource Acb;
			public string CueName;
			public int CueId = -1;
			public int CueIndex = -1;
			public float Volume = 1f;
			public long StartTimeMs;
			public int FadeInMs;
			public int FadeOutMs;
			public bool Fader;
			public int FirstBlock;
			/// <summary>AISAC control values set on the player, by control name ("#id" when set by id).</summary>
			public readonly Dictionary<string, float> Aisac = new Dictionary<string, float>();
			public readonly List<Playback> Playbacks = new List<Playback>();
			public Playback Last;
			public readonly List<CriAtomExOutputAnalyzer> Analyzers = new List<CriAtomExOutputAnalyzer>();
		}

		public sealed class Playback
		{
			public uint Id;
			public Player Owner;
			public string Label;
			public AcbSource Acb;
			public AcbFile.Cue Cue;
			public string CueText;
			public double StartAt;
			public long OffsetMs;
			public double PausedAt = -1;
			public bool Prepared;
			public readonly List<KeyValuePair<double, double>> Pauses = new List<KeyValuePair<double, double>>();
			public readonly List<KeyValuePair<double, float>> Gains = new List<KeyValuePair<double, float>>();
			public int FadeInMs;
			public double StopAt = -1;
			public int StopFadeMs;
			/// <summary>Play length in seconds; negative = endless.</summary>
			public double LengthSec;
			public int CurrentBlock;
			public double RemovedAt = -1;
			/// <summary>AISAC control values the playback took (at its start and on Update), in time order.</summary>
			public readonly List<(double At, string Control, float Value)> Aisac = new List<(double, string, float)>();
			/// <summary>Block cues: the block runs decided so far (see <see cref="AdvanceBlocks"/>).</summary>
			public readonly List<BlockRun> Runs = new List<BlockRun>();
			/// <summary>Block cues: the requested next block (-1 none) and the cue position of the request.</summary>
			public int NextBlock = -1;
			public double NextBlockAt;
			public int LoopsLeft;
			public int DestinationTurn;

			/// <summary>Seconds into the cue at virtual time t (start offset included, pauses excluded).</summary>
			public double PositionAt(double t)
			{
				if (t <= StartAt) return OffsetMs / 1000.0;
				double paused = 0;
				foreach (var p in Pauses) paused += Math.Max(0, Math.Min(p.Value, t) - Math.Min(p.Key, t));
				if (PausedAt >= 0 && t > PausedAt) paused += t - PausedAt;
				return OffsetMs / 1000.0 + (t - StartAt - paused);
			}

			/// <summary>When the playback is gone (natural end, or a stop plus its fade), or +inf while it runs.</summary>
			public double EndTime()
			{
				double end = double.PositiveInfinity;
				if (StopAt >= 0) end = StopAt + StopFadeMs / 1000.0;
				if (LengthSec >= 0 && PausedAt < 0)
				{
					// time when PositionAt reaches LengthSec
					double now = Now;
					double natural = now + (LengthSec - PositionAt(now));
					if (natural < end) end = natural;
				}
				if (RemovedAt >= 0 && RemovedAt < end) end = RemovedAt;
				return end;
			}

			public bool IsRemoved(double t)
			{
				if (RemovedAt >= 0 && t >= RemovedAt) return true;
				if (StopAt >= 0 && t >= StopAt + StopFadeMs / 1000.0) return true;
				if (LengthSec >= 0 && PositionAt(t) >= LengthSec) return true;
				return false;
			}

			public float GainAt(double t)
			{
				float g = 0f;
				foreach (var e in Gains)
				{
					if (e.Key > t) break;
					g = e.Value;
				}
				return g;
			}
		}

		/// <summary>A block cue plays Block from cue position At on, starting From seconds into the block; Block -1 = ended.</summary>
		public struct BlockRun
		{
			public double At;
			public int Block;
			public double From;
		}

		private static bool active;
		private static int startFrame;
		private static double stepSec = 1.0 / 60.0;
		private static uint nextId = 1;
		private static readonly Dictionary<IntPtr, AcbSource> acbs = new Dictionary<IntPtr, AcbSource>();
		private static readonly ConditionalWeakTable<CriAtomExPlayer, Player> players = new ConditionalWeakTable<CriAtomExPlayer, Player>();
		private static readonly ConditionalWeakTable<CriAtomExOutputAnalyzer, CriAtomExPlayer> analyzerPlayers = new ConditionalWeakTable<CriAtomExOutputAnalyzer, CriAtomExPlayer>();
		private static readonly Dictionary<uint, Playback> playbacks = new Dictionary<uint, Playback>();
		private static readonly List<Playback> log = new List<Playback>();
		private static readonly Dictionary<string, List<KeyValuePair<double, float>>> categoryValues = new Dictionary<string, List<KeyValuePair<double, float>>>();
		private static readonly Dictionary<string, float> categoryCurrent = new Dictionary<string, float>();
		private static readonly HashSet<string> warned = new HashSet<string>();
		private static string acfPath;
		/// <summary>Files the sound engine reads from inside the APK, fetched by the caller (Android).</summary>
		private static readonly Dictionary<string, byte[]> fileData = new Dictionary<string, byte[]>();
		private static byte[] acfData;
		private static AtomConfig config;
		private static bool configFailed;
		private static readonly object acbLock = new object();

		public static bool Active => active;

		/// <summary>Virtual seconds per engine frame.</summary>
		public static double StepSec => stepSec;

		/// <summary>Virtual seconds since <see cref="Begin"/>: one step per engine frame, so every caller in a frame sees the same time.</summary>
		public static double Now => active && Time.frameCount > startFrame ? (Time.frameCount - startFrame) * stepSec : 0.0;

		public static IReadOnlyList<Playback> Log => log;

		/// <summary>Category values (volume, AISAC) set while active, by "category/control".</summary>
		public static IReadOnlyDictionary<string, List<KeyValuePair<double, float>>> CategoryValues => categoryValues;

		/// <summary>
		/// Starts virtual playback: from now on nothing reaches the sound engine. The clock stays at 0 until
		/// <see cref="StartClock"/>, so what plays while a story loads starts with the first recorded frame.
		/// </summary>
		public static void Begin(double frameStepSec)
		{
			stepSec = frameStepSec;
			startFrame = int.MaxValue;
			playbacks.Clear();
			log.Clear();
			categoryValues.Clear();
			VirtualMana.Clear();
			// What was set before (sound settings, a story's BGM level) holds from the start.
			foreach (var kv in categoryCurrent)
				categoryValues[kv.Key] = new List<KeyValuePair<double, float>> { new KeyValuePair<double, float>(0.0, kv.Value) };
			warned.Clear();
			active = true;
			Debug.Log($"[VirtualAtom] on, step {frameStepSec * 1000.0:F3} ms, {acbs.Count} cue sheets known");
		}

		/// <summary>From this frame on, every engine frame is one step.</summary>
		public static void StartClock() => startFrame = Time.frameCount;

		/// <summary>Stops virtual playback; the log stays for the mixdown until the next Begin.</summary>
		public static double End()
		{
			double now = Now;
			foreach (Playback p in log)
			{
				if (p.RemovedAt < 0 && !p.IsRemoved(now)) p.RemovedAt = now;
			}
			foreach (VirtualMana.Movie m in VirtualMana.Log)
			{
				if (m.StopAt < 0) m.StopAt = now;
			}
			active = false;
			playbacks.Clear();
			Debug.Log($"[VirtualAtom] off after {now:F2} s, {log.Count} playbacks");
			return now;
		}

		public static bool IsVirtual(uint id) => (id & IdMask) == IdTag;

		private static Player Of(CriAtomExPlayer p) => players.GetValue(p, _ => new Player());

		private static void WarnOnce(string key, string message)
		{
			if (warned.Add(key)) Debug.LogWarning("[VirtualAtom] " + message);
		}

		// ------------------------------------------------------------------ project settings (ACF)

		public static void OnAcfRegistered(string path)
		{
			acfPath = path;
			acfData = null;
			config = null;
			configFailed = false;
		}

		public static void OnAcfRegistered(IntPtr data, int size)
		{
			if (data == IntPtr.Zero || size <= 0) return;
			var b = new byte[size];
			System.Runtime.InteropServices.Marshal.Copy(data, b, 0, size);
			OnAcfRegistered(b);
		}

		public static void OnAcfRegistered(byte[] data)
		{
			if (data == null) return;
			acfPath = null;
			acfData = (byte[])data.Clone();
			config = null;
			configFailed = false;
		}

		/// <summary>Category volumes, ducking and the master bus of the registered ACF; null when it cannot be read.</summary>
		public static AtomConfig Config
		{
			get
			{
				if (config != null || configFailed) return config;
				try
				{
					byte[] b = acfData;
					if (b == null && !string.IsNullOrEmpty(acfPath))
					{
						lock (acbLock) fileData.TryGetValue(acfPath, out b);
						if (b == null && File.Exists(acfPath)) b = File.ReadAllBytes(acfPath);
					}
					if (b == null) throw new FileNotFoundException("ACF not readable: " + (acfPath ?? "(none registered)"));
					config = AtomConfig.Parse(b);
				}
				catch (Exception ex)
				{
					configFailed = true;
					Debug.LogWarning("[VirtualAtom] project settings (ACF) unreadable, the mix leaves out category volumes and ducking: " + ex.Message);
				}
				return config;
			}
		}

		private static bool Readable(string path) =>
			File.Exists(path) || (!string.IsNullOrEmpty(Common.streamingAssetsPath) && File.Exists(Path.Combine(Common.streamingAssetsPath, path)));

		/// <summary>
		/// Paths the engine was given (ACF, cue sheets loaded from files) that File cannot open: on Android they
		/// are inside the APK. Fetch them (relative to StreamingAssets) and pass the bytes to <see cref="SetFileData"/>.
		/// </summary>
		public static List<string> FilesToFetch()
		{
			var paths = new List<string>();
			lock (acbLock)
			{
				if (acfData == null && !string.IsNullOrEmpty(acfPath) && !fileData.ContainsKey(acfPath) && !Readable(acfPath)) paths.Add(acfPath);
				foreach (AcbSource a in acbs.Values)
				{
					if (a.Data != null || a.Ptr != IntPtr.Zero) continue;
					foreach (string p in new[] { a.AcbPath, a.AwbPath })
					{
						if (!string.IsNullOrEmpty(p) && !fileData.ContainsKey(p) && !paths.Contains(p) && !Readable(p)) paths.Add(p);
					}
				}
			}
			return paths;
		}

		public static void SetFileData(string path, byte[] data)
		{
			lock (acbLock) fileData[path] = data;
			if (path == acfPath)
			{
				config = null;
				configFailed = false;
			}
		}

		// ------------------------------------------------------------------ cue sheets

		public static CriAtomExAcb OnAcbLoaded(CriAtomExAcb acb, byte[] data, string awbPath) =>
			Register(acb, new AcbSource { Data = data, AwbPath = awbPath });

		public static CriAtomExAcb OnAcbLoaded(CriAtomExAcb acb, IntPtr data, int size, string awbPath) =>
			Register(acb, new AcbSource { Ptr = data, Size = size, AwbPath = awbPath });

		public static CriAtomExAcb OnAcbLoadedFile(CriAtomExAcb acb, string acbPath, string awbPath) =>
			Register(acb, new AcbSource { AcbPath = acbPath, AwbPath = awbPath });

		private static CriAtomExAcb Register(CriAtomExAcb acb, AcbSource source)
		{
			if (acb == null) return null;
			lock (acbLock) acbs[acb.nativeHandle] = source;
			return acb;
		}

		/// <summary>May run on the finalizer thread.</summary>
		public static void OnAcbDisposed(IntPtr handle)
		{
			lock (acbLock) acbs.Remove(handle);
		}

		private static AcbSource Source(CriAtomExAcb acb)
		{
			if (acb == null) return null;
			lock (acbLock) return acbs.TryGetValue(acb.nativeHandle, out AcbSource s) ? s : null;
		}

		// ------------------------------------------------------------------ player parameters (always recorded)

		public static void SetLabel(CriAtomExPlayer player, string label)
		{
			if (player != null) Of(player).Label = label ?? string.Empty;
		}

		public static void OnSetCue(CriAtomExPlayer p, CriAtomExAcb acb, string name)
		{
			Player v = Of(p);
			v.Acb = Source(acb);
			v.CueName = name;
			v.CueId = -1;
			v.CueIndex = -1;
		}

		public static void OnSetCueId(CriAtomExPlayer p, CriAtomExAcb acb, int id)
		{
			Player v = Of(p);
			v.Acb = Source(acb);
			v.CueName = null;
			v.CueId = id;
			v.CueIndex = -1;
		}

		public static void OnSetCueIndex(CriAtomExPlayer p, CriAtomExAcb acb, int index)
		{
			Player v = Of(p);
			v.Acb = Source(acb);
			v.CueName = null;
			v.CueId = -1;
			v.CueIndex = index;
		}

		public static void OnSetVolume(CriAtomExPlayer p, float volume) => Of(p).Volume = volume;
		public static void OnSetStartTime(CriAtomExPlayer p, long ms) => Of(p).StartTimeMs = ms;
		public static void OnSetFadeInTime(CriAtomExPlayer p, int ms) => Of(p).FadeInMs = ms;
		public static void OnSetFadeOutTime(CriAtomExPlayer p, int ms) => Of(p).FadeOutMs = ms;
		public static void OnAttachFader(CriAtomExPlayer p, bool attached) => Of(p).Fader = attached;
		public static void OnSetFirstBlockIndex(CriAtomExPlayer p, int index) => Of(p).FirstBlock = index;
		public static void OnSetAisacControl(CriAtomExPlayer p, string control, float value) => Of(p).Aisac[control ?? string.Empty] = value;
		public static void OnSetAisacControl(CriAtomExPlayer p, uint controlId, float value) => Of(p).Aisac["#" + (controlId & 0xFFFF)] = value;

		public static void OnResetParameters(CriAtomExPlayer p)
		{
			Player v = Of(p);
			v.Volume = 1f;
			v.StartTimeMs = 0;
			v.FirstBlock = 0;
			v.Aisac.Clear();
		}

		/// <summary>Update / UpdateAll: running playbacks take the player's current volume and AISAC values.</summary>
		public static void OnUpdate(CriAtomExPlayer p, uint playbackId)
		{
			if (!active) return;
			Player v = Of(p);
			double now = Now;
			foreach (Playback pb in v.Playbacks)
			{
				if ((playbackId != uint.MaxValue && pb.Id != playbackId) || pb.IsRemoved(now)) continue;
				pb.Gains.Add(new KeyValuePair<double, float>(now, v.Volume));
				foreach (var kv in v.Aisac) pb.Aisac.Add((now, kv.Key, kv.Value));
			}
		}

		public static void OnCategoryValue(string category, string control, float value)
		{
			string key = (category ?? string.Empty) + "/" + (control ?? "volume");
			categoryCurrent[key] = value;
			if (!active) return;
			if (!categoryValues.TryGetValue(key, out var list)) categoryValues[key] = list = new List<KeyValuePair<double, float>>();
			list.Add(new KeyValuePair<double, float>(Now, value));
		}

		// ------------------------------------------------------------------ player control (active only)

		public static CriAtomExPlayback Start(CriAtomExPlayer p) => new CriAtomExPlayback(Create(p, false).Id);

		public static CriAtomExPlayback Prepare(CriAtomExPlayer p) => new CriAtomExPlayback(Create(p, true).Id);

		private static Playback Create(CriAtomExPlayer p, bool prepare)
		{
			Player v = Of(p);
			double now = Now;
			v.Playbacks.RemoveAll(x => x.IsRemoved(now));
			if (v.Fader)
			{
				// A player with a fader cross-fades: what it played before fades out as the new sound starts, and
				// one that was already fading out stops at once.
				foreach (Playback old in v.Playbacks)
				{
					if (old.StopAt >= 0) old.RemovedAt = now;
					else
					{
						old.StopAt = now;
						old.StopFadeMs = v.FadeOutMs;
					}
				}
				v.Playbacks.RemoveAll(x => x.IsRemoved(now));
			}
			AcbFile file = v.Acb?.File;
			AcbFile.Cue cue = file == null ? null : v.CueName != null ? file.FindByName(v.CueName) : v.CueId >= 0 ? file.FindById(v.CueId) : file.FindByIndex(v.CueIndex);
			string cueText = v.CueName ?? (v.CueId >= 0 ? "id " + v.CueId : "index " + v.CueIndex);
			var pb = new Playback
			{
				Id = IdTag | (nextId++ & ~IdMask),
				Owner = v,
				Label = v.Label,
				Acb = v.Acb,
				Cue = cue,
				CueText = cueText,
				StartAt = now,
				OffsetMs = v.StartTimeMs,
				FadeInMs = v.Fader ? v.FadeInMs : 0,
				CurrentBlock = v.FirstBlock,
				Prepared = prepare,
				PausedAt = prepare ? now : -1
			};
			pb.Gains.Add(new KeyValuePair<double, float>(now, v.Volume));
			foreach (var kv in v.Aisac) pb.Aisac.Add((now, kv.Key, kv.Value));
			if (cue?.Blocks != null && cue.Blocks.Count > 0)
			{
				int first = Math.Max(0, Math.Min(v.FirstBlock, cue.Blocks.Count - 1));
				pb.Runs.Add(new BlockRun { At = pb.OffsetMs / 1000.0, Block = first });
				pb.LoopsLeft = cue.Blocks[first].Loops;
				pb.CurrentBlock = first;
			}
			if (cue == null)
			{
				pb.LengthSec = 0;
				WarnOnce("cue:" + cueText, $"cue {cueText} not found ({(v.Acb == null ? "cue sheet unknown" : "not in cue sheet")}), silent");
			}
			else
			{
				// The cue's Length can be shorter than its waveform (whole seconds in some voice sheets); the sound
				// engine plays the waveform to its end.
				pb.LengthSec = cue.Loops ? -1 : Math.Max(cue.LengthMs / 1000.0, WaveSeconds(pb.Acb, cue));
				if (cue.Waveforms.Count == 0) WarnOnce("nowave:" + cueText, $"cue {cueText} has no waveform we can play");
			}
			v.Playbacks.Add(pb);
			v.Last = pb;
			playbacks[pb.Id] = pb;
			log.Add(pb);
			return pb;
		}

		/// <summary>Length of the cue's longest waveform as decoded (the table's sample count can be shorter than the data).</summary>
		public static double WaveSeconds(AcbSource acb, AcbFile.Cue cue)
		{
			double longest = 0;
			foreach (AcbFile.Waveform w in cue.Waveforms)
			{
				Pcm pcm = acb?.GetPcm(w);
				if (pcm != null && pcm.Rate > 0) longest = Math.Max(longest, pcm.Frames / (double)pcm.Rate);
				else if (w.SampleRate > 0) longest = Math.Max(longest, w.NumSamples / (double)w.SampleRate);
			}
			return longest;
		}

		public static void StopPlayer(CriAtomExPlayer p, bool ignoreRelease)
		{
			if (!active) return;
			Player v = Of(p);
			foreach (Playback pb in v.Playbacks) Stop(pb, ignoreRelease);
		}

		private static void Stop(Playback pb, bool ignoreRelease)
		{
			double now = Now;
			if (pb.StopAt >= 0 || pb.IsRemoved(now)) return;
			pb.StopAt = now;
			pb.StopFadeMs = !ignoreRelease && pb.Owner.Fader ? pb.Owner.FadeOutMs : 0;
		}

		public static void PausePlayer(CriAtomExPlayer p, bool pause)
		{
			if (!active) return;
			foreach (Playback pb in Of(p).Playbacks) Pause(pb, pause);
		}

		public static void ResumePlayer(CriAtomExPlayer p, CriAtomEx.ResumeMode mode)
		{
			if (!active) return;
			foreach (Playback pb in Of(p).Playbacks) Resume(pb, mode);
		}

		private static void Pause(Playback pb, bool pause)
		{
			double now = Now;
			if (pause)
			{
				if (pb.PausedAt < 0) pb.PausedAt = now;
			}
			else if (!pb.Prepared)
			{
				Unpause(pb, now);
			}
		}

		private static void Resume(Playback pb, CriAtomEx.ResumeMode mode)
		{
			double now = Now;
			if (pb.Prepared)
			{
				if (mode == CriAtomEx.ResumeMode.PausedPlayback) return;
				pb.Prepared = false;
				Unpause(pb, now);
			}
			else if (mode != CriAtomEx.ResumeMode.PreparedPlayback)
			{
				Unpause(pb, now);
			}
		}

		private static void Unpause(Playback pb, double now)
		{
			if (pb.PausedAt < 0) return;
			pb.Pauses.Add(new KeyValuePair<double, double>(pb.PausedAt, now));
			pb.PausedAt = -1;
		}

		public static bool IsPlayerPaused(CriAtomExPlayer p)
		{
			foreach (Playback pb in Of(p).Playbacks)
			{
				if (pb.PausedAt >= 0 && !pb.IsRemoved(Now)) return true;
			}
			return false;
		}

		public static CriAtomExPlayer.Status PlayerStatus(CriAtomExPlayer p)
		{
			double now = Now;
			bool any = false, prep = false;
			foreach (Playback pb in Of(p).Playbacks)
			{
				if (pb.IsRemoved(now)) continue;
				if (pb.Prepared) prep = true;
				else any = true;
			}
			if (any) return CriAtomExPlayer.Status.Playing;
			if (prep) return CriAtomExPlayer.Status.Prep;
			return Of(p).Last != null ? CriAtomExPlayer.Status.PlayEnd : CriAtomExPlayer.Status.Stop;
		}

		public static long PlayerTime(CriAtomExPlayer p)
		{
			Playback pb = Of(p).Last;
			return pb == null || pb.IsRemoved(Now) ? -1 : (long)Math.Round(pb.PositionAt(Now) * 1000.0);
		}

		public static CriAtomExPlayback LastPlayback(CriAtomExPlayer p)
		{
			Playback pb = Of(p).Last;
			return new CriAtomExPlayback(pb == null ? CriAtomExPlayback.invalidId : pb.Id);
		}

		// ------------------------------------------------------------------ playback (virtual ids)

		private static Playback Find(uint id) => playbacks.TryGetValue(id, out Playback pb) ? pb : null;

		public static void PlaybackStop(uint id, bool ignoreRelease)
		{
			Playback pb = Find(id);
			if (pb != null) Stop(pb, ignoreRelease);
		}

		public static void PlaybackPause(uint id, bool pause)
		{
			Playback pb = Find(id);
			if (pb != null) Pause(pb, pause);
		}

		public static void PlaybackResume(uint id, CriAtomEx.ResumeMode mode)
		{
			Playback pb = Find(id);
			if (pb != null) Resume(pb, mode);
		}

		public static bool PlaybackIsPaused(uint id)
		{
			Playback pb = Find(id);
			return pb != null && pb.PausedAt >= 0;
		}

		public static CriAtomExPlayback.Status PlaybackStatus(uint id)
		{
			Playback pb = Find(id);
			if (pb == null || pb.IsRemoved(Now)) return CriAtomExPlayback.Status.Removed;
			return pb.Prepared ? CriAtomExPlayback.Status.Prep : CriAtomExPlayback.Status.Playing;
		}

		public static long PlaybackTime(uint id)
		{
			Playback pb = Find(id);
			if (pb == null || pb.IsRemoved(Now)) return -1;
			return (long)Math.Round(pb.PositionAt(Now) * 1000.0);
		}

		public static bool PlaybackPlayedSamples(uint id, out long samples, out int rate)
		{
			samples = 0;
			rate = 44100;
			Playback pb = Find(id);
			if (pb == null || pb.IsRemoved(Now)) return false;
			if (pb.Cue != null && pb.Cue.Waveforms.Count > 0) rate = pb.Cue.Waveforms[0].SampleRate;
			samples = (long)Math.Round(pb.PositionAt(Now) * rate);
			return true;
		}

		public static int PlaybackBlock(uint id)
		{
			Playback pb = Find(id);
			if (pb == null) return -1;
			if (pb.Runs.Count > 0)
			{
				AdvanceBlocks(pb, pb.PositionAt(Now));
				pb.CurrentBlock = pb.Runs[pb.Runs.Count - 1].Block;
			}
			return pb.CurrentBlock;
		}

		/// <summary>Block cues: the request waits for the point the playing block allows (<see cref="AdvanceBlocks"/>).</summary>
		public static void PlaybackSetNextBlock(uint id, int index)
		{
			Playback pb = Find(id);
			if (pb == null) return;
			if (pb.Runs.Count == 0)
			{
				pb.CurrentBlock = index; // not a block cue: the engine has nothing to switch
				return;
			}
			double pos = pb.PositionAt(Now);
			AdvanceBlocks(pb, pos);
			pb.NextBlock = index;
			pb.NextBlockAt = pos;
		}

		/// <summary>
		/// Decides a block cue's runs up to cue position pos, the way the ADX block settings read: a requested block
		/// follows at the playing block's end, at the end of the division the request falls in, or at once (keeping
		/// the division position when the block says so); without a request a block loops (endless, or its loop
		/// count), then goes to its destination list or the next block, and the cue ends after the last block.
		/// </summary>
		public static void AdvanceBlocks(Playback pb, double pos)
		{
			List<AcbFile.Block> blocks = pb.Cue?.Blocks;
			if (blocks == null || pb.Runs.Count == 0) return;
			for (int guard = 0; guard < 1000000; guard++)
			{
				BlockRun run = pb.Runs[pb.Runs.Count - 1];
				if (run.Block < 0) return;
				AcbFile.Block b = blocks[run.Block];
				double len = Math.Max(b.LengthSec, 0.001);
				bool request = pb.NextBlock >= 0;
				double at, keep = 0;
				int next;
				if (request)
				{
					double inBlock = Math.Max(pb.NextBlockAt, run.At) - run.At + run.From;
					if (b.Divisions == 0) at = run.At + (inBlock - run.From);
					else
					{
						double part = len / b.Divisions;
						int k = Math.Min(b.Divisions, (int)Math.Floor(inBlock / part + 1e-9) + 1);
						at = run.At + (k * part - run.From);
						if (b.KeepDivision && k < b.Divisions) keep = k / (double)b.Divisions;
					}
					next = pb.NextBlock;
				}
				else
				{
					at = run.At + (len - run.From);
					if (b.Endless || pb.LoopsLeft > 0) next = run.Block;
					else if (b.Destinations != null && b.Destinations.Length > 0) next = b.Destinations[pb.DestinationTurn++ % b.Destinations.Length];
					else next = run.Block + 1;
				}
				if (at > pos) return;
				if (next < 0 || next >= blocks.Count) next = -1;
				if (request) pb.NextBlock = -1;
				if (!request && next == run.Block) pb.LoopsLeft--;
				else if (next >= 0) pb.LoopsLeft = blocks[next].Loops;
				pb.Runs.Add(new BlockRun { At = at, Block = next, From = next >= 0 ? keep * blocks[next].LengthSec : 0 });
			}
		}

		// ------------------------------------------------------------------ analyzers (lip sync)

		public static void OnAnalyzerAttach(CriAtomExOutputAnalyzer analyzer, CriAtomExPlayer player)
		{
			if (analyzer == null) return;
			analyzerPlayers.Remove(analyzer);
			if (player == null) return;
			analyzerPlayers.Add(analyzer, player);
			analyzerList.RemoveAll(r => !r.TryGetTarget(out CriAtomExOutputAnalyzer a) || a == analyzer);
			analyzerList.Add(new WeakReference<CriAtomExOutputAnalyzer>(analyzer));
		}

		private static readonly List<WeakReference<CriAtomExOutputAnalyzer>> analyzerList = new List<WeakReference<CriAtomExOutputAnalyzer>>();

		/// <summary>
		/// Test aid: the highest channel-0 RMS of the analyzers on voice players, as lip sync reads it (the real
		/// engine's while inactive, the virtual one while active).
		/// </summary>
		public static float VoiceRms()
		{
			float best = 0f;
			foreach (var r in analyzerList)
			{
				if (!r.TryGetTarget(out CriAtomExOutputAnalyzer a) || !analyzerPlayers.TryGetValue(a, out CriAtomExPlayer p)) continue;
				if (Of(p).Label.IndexOf("Voice", StringComparison.OrdinalIgnoreCase) < 0) continue;
				best = Math.Max(best, a.GetRms(0));
			}
			return best;
		}

		/// <summary>RMS of the analyzer's player over the last frame step, as the analyzer would report it.</summary>
		public static float AnalyzerRms(CriAtomExOutputAnalyzer analyzer, int channel)
		{
			if (!analyzerPlayers.TryGetValue(analyzer, out CriAtomExPlayer player)) return 0f;
			double now = Now;
			double window = Math.Max(stepSec, 1.0 / 60.0);
			double sum = 0;
			int count = 0;
			foreach (Playback pb in Of(player).Playbacks)
			{
				if (pb.IsRemoved(now) || pb.Prepared || pb.Cue == null) continue;
				float gain = pb.GainAt(now);
				foreach (AcbFile.Waveform w in pb.Cue.Waveforms)
				{
					Pcm pcm = pb.Acb.GetPcm(w);
					if (pcm == null) continue;
					int ch = Math.Min(channel, pcm.Channels - 1);
					long end = (long)(pb.PositionAt(now) * pcm.Rate);
					long begin = end - (long)(window * pcm.Rate);
					for (long i = Math.Max(0, begin); i < end && i < pcm.Frames; i++)
					{
						double s = pcm.Samples[i * pcm.Channels + ch] * gain;
						sum += s * s;
					}
					count = Math.Max(count, (int)(end - begin));
				}
			}
			return count > 0 ? (float)Math.Sqrt(sum / count) : 0f;
		}
	}
}
