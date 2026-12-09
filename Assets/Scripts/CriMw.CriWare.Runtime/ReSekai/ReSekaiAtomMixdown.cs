using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ReSekai.Audio
{
	/// <summary>
	/// Renders what <see cref="VirtualAtom"/> logged into a 16-bit stereo WAV, the way the project's ACF mixes:
	/// player volume × cue volumes (sequence, track, synth) × master send × per category (ACF volume, game
	/// volume, volume AISAC, REACT ducking) × master bus volume; sends to the effect buses (reverbs, delay) go
	/// through <see cref="BusEffect"/> stand-ins and back to the master bus; then the master bus limiter.
	/// Sends to a bus with no stand-in effect are left out (counted in the summary).
	/// </summary>
	public static class AtomMixdown
	{
		/// <summary>Mono waveforms go to both channels at this gain: centre pan at -3 dB, as measured against the engine.</summary>
		public static float MonoGain = 0.70710678f;

		/// <summary>Release of the master limiter.</summary>
		private const double LimiterReleaseSec = 0.05;

		public struct Result
		{
			public int Playbacks;
			public int Silent;
			/// <summary>Highest sample before the limiter.</summary>
			public float Peak;
			/// <summary>Milliseconds the limiter turned the mix down by more than 0.1 dB.</summary>
			public long LimitedMs;
			public long Frames;
			/// <summary>One line: playbacks per category, sends per effect bus, ACF state.</summary>
			public string Summary;
		}

		private sealed class Item
		{
			public VirtualAtom.Playback Pb;
			public int[] Categories;
			public List<(double t0, double t1, double pos0)> Segments;
		}

		/// <param name="cuesPath">Test aid: when given, a CSV of what played when (start, end, categories, cue, gains).</param>
		/// <param name="busPrefix">Test aid: when given, each effect bus's output alone goes to busPrefix.BUS.wav.</param>
		public static Result Render(string wavPath, double lengthSec, int rate = 44100, string cuesPath = null, string busPrefix = null)
		{
			long frames = Math.Max(1, (long)Math.Ceiling(lengthSec * rate));
			var mix = new float[frames * 2];
			var result = new Result { Frames = frames };
			AtomConfig config = VirtualAtom.Config;
			int totalMs = (int)Math.Ceiling(lengthSec * 1000.0) + 2;

			var items = new List<Item>();
			var perCategory = new SortedDictionary<string, int>();
			var buses = new Dictionary<string, BusInput>();
			if (config != null)
			{
				foreach (var kv in config.Buses) buses[kv.Key] = new BusInput(kv.Value);
			}
			var unknownBuses = new SortedDictionary<string, int>();
			foreach (VirtualAtom.Playback pb in VirtualAtom.Log)
			{
				result.Playbacks++;
				if (pb.Cue == null || pb.Acb == null || pb.Cue.Waveforms.Count == 0)
				{
					result.Silent++;
					continue;
				}
				var item = new Item { Pb = pb, Categories = CategoriesOf(pb, config) };
				double longest = VirtualAtom.WaveSeconds(pb.Acb, pb.Cue);
				foreach (AcbFile.Waveform w in pb.Cue.Waveforms)
				{
					foreach (var send in w.Sends)
					{
						if (buses.TryGetValue(send.Key, out BusInput bus)) bus.Sends++;
						else unknownBuses[send.Key] = unknownBuses.TryGetValue(send.Key, out int u) ? u + 1 : 1;
					}
				}
				double playLen = pb.LengthSec >= 0 ? Math.Min(pb.LengthSec, longest > 0 ? longest : pb.LengthSec) : double.PositiveInfinity;
				item.Segments = Segments(pb, lengthSec, playLen);
				items.Add(item);
				string key = item.Categories.Length == 0 ? "(none)" : string.Join("+", Array.ConvertAll(item.Categories, c => config != null && config.Categories.TryGetValue(c, out var cat) ? cat.Name : "#" + c));
				perCategory[key] = perCategory.TryGetValue(key, out int n) ? n + 1 : 1;
			}

			Dictionary<int, float[]> factors = CategoryFactors(items, config, totalMs);
			if (cuesPath != null) WriteCues(cuesPath, items, config);
			foreach (Item item in items)
			{
				if (!Add(item, factors, mix, rate, config, buses)) result.Silent++;
			}
			int movies = AddMovies(mix, rate, config?.MasterVolume ?? 1f);
			var sent = new StringBuilder();
			foreach (BusInput bus in buses.Values)
			{
				if (bus.Sends == 0) continue;
				float[] busOut = busPrefix != null ? new float[mix.Length] : null;
				if (!bus.RenderInto(mix, rate, config.MasterVolume, busOut))
				{
					unknownBuses[bus.Bus.Name + " (" + bus.Bus.Effect + ")"] = bus.Sends;
					continue;
				}
				sent.Append(sent.Length > 0 ? ", " : string.Empty).Append(bus.Bus.Name).Append(' ').Append(bus.Sends);
				if (busOut != null)
				{
					var ignored = new Result();
					Write(busPrefix + "." + bus.Bus.Name + ".wav", busOut, rate, ref ignored);
				}
			}
			Limit(mix, rate, config?.LimiterThreshold ?? 1f, ref result);
			Write(wavPath, mix, rate, ref result);

			var sb = new StringBuilder();
			foreach (var kv in perCategory) sb.Append(sb.Length > 0 ? ", " : string.Empty).Append(kv.Key).Append(' ').Append(kv.Value);
			if (sent.Length > 0) sb.Append("; sends ").Append(sent);
			foreach (var kv in unknownBuses) sb.Append("; ").Append(kv.Value).Append(" sends to ").Append(kv.Key).Append(" left out");
			if (movies > 0) sb.Append("; movies ").Append(movies);
			if (config == null) sb.Append("; no ACF (category volumes and ducking left out)");
			result.Summary = sb.ToString();
			return result;
		}

		// ------------------------------------------------------------------ what plays when

		/// <summary>ACF categories of the cue; from the player's label when the cue names none.</summary>
		private static int[] CategoriesOf(VirtualAtom.Playback pb, AtomConfig config)
		{
			var ids = new List<int>();
			foreach (AcbFile.Waveform w in pb.Cue.Waveforms)
			{
				foreach (int c in w.Categories)
				{
					if (!ids.Contains(c)) ids.Add(c);
				}
			}
			if (ids.Count == 0 && config != null)
			{
				AtomConfig.Category c = config.FindCategory(CategoryOfLabel(pb.Label));
				if (c != null) ids.Add(c.Id);
			}
			return ids.ToArray();
		}

		private static string CategoryOfLabel(string label)
		{
			if (string.IsNullOrEmpty(label)) return null;
			if (label.IndexOf("BGM", StringComparison.OrdinalIgnoreCase) >= 0) return "BGM";
			if (label.IndexOf("Voice", StringComparison.OrdinalIgnoreCase) >= 0) return "VOX_SCENARIO";
			if (label.IndexOf("SE", StringComparison.Ordinal) >= 0) return "SE_SCENARIO";
			return null;
		}

		/// <summary>Running stretches of a playback (no pauses), with the cue position at each start, up to its end.</summary>
		private static List<(double, double, double)> Segments(VirtualAtom.Playback pb, double lengthSec, double playLen)
		{
			var segments = new List<(double, double, double)>();
			var cuts = new List<KeyValuePair<double, double>>(pb.Pauses);
			if (pb.PausedAt >= 0) cuts.Add(new KeyValuePair<double, double>(pb.PausedAt, double.PositiveInfinity));
			cuts.Sort((a, b) => a.Key.CompareTo(b.Key));
			double end = lengthSec;
			if (pb.RemovedAt >= 0) end = Math.Min(end, pb.RemovedAt);
			if (pb.StopAt >= 0) end = Math.Min(end, pb.StopAt + pb.StopFadeMs / 1000.0);
			double segStart = pb.StartAt;
			double pos = pb.OffsetMs / 1000.0;
			int c = 0;
			while (segStart < end && pos < playLen)
			{
				double segEnd = end;
				double nextResume = double.NaN;
				while (c < cuts.Count && cuts[c].Value <= segStart) c++;
				if (c < cuts.Count && cuts[c].Key < segEnd)
				{
					segEnd = Math.Max(segStart, cuts[c].Key);
					nextResume = cuts[c].Value;
				}
				if (pos + (segEnd - segStart) >= playLen)
				{
					segments.Add((segStart, segStart + (playLen - pos), pos));
					break;
				}
				if (segEnd > segStart) segments.Add((segStart, segEnd, pos));
				pos += segEnd - segStart;
				if (double.IsNaN(nextResume)) break;
				segStart = nextResume;
			}
			return segments;
		}

		// ------------------------------------------------------------------ categories

		/// <summary>Per category in use, its gain each millisecond: ACF volume × game volume × volume AISAC × REACT.</summary>
		private static Dictionary<int, float[]> CategoryFactors(List<Item> items, AtomConfig config, int totalMs)
		{
			var used = new HashSet<int>();
			foreach (Item item in items) used.UnionWith(item.Categories);
			var factors = new Dictionary<int, float[]>();
			foreach (int id in used)
			{
				var f = new float[totalMs];
				AtomConfig.Category cat = null;
				config?.Categories.TryGetValue(id, out cat);
				string name = cat?.Name ?? "#" + id;
				var volume = new Steps(Values(name, "volume"), 1f);
				Steps aisac = cat?.AisacControl != null ? new Steps(Values(name, cat.AisacControl), cat.AisacDefault) : null;
				for (int k = 0; k < totalMs; k++)
				{
					double t = k / 1000.0;
					float g = (cat?.Volume ?? 1f) * volume.At(t);
					if (aisac != null) g *= cat.AisacGain(aisac.At(t));
					f[k] = g;
				}
				factors[id] = f;
			}
			if (config == null) return factors;

			foreach (AtomConfig.React react in config.Reacts)
			{
				if (!factors.TryGetValue(react.Target, out float[] target)) continue;
				var active = new bool[totalMs];
				bool any = false;
				foreach (Item item in items)
				{
					if (Array.IndexOf(item.Categories, react.Source) < 0 || item.Segments.Count == 0) continue;
					any = true;
					if (react.FixedHold)
					{
						double s = item.Segments[0].t0;
						Mark(active, s, s + react.HoldMs / 1000.0);
					}
					else
					{
						foreach (var seg in item.Segments) Mark(active, seg.t0, seg.t1);
					}
				}
				if (!any) continue;
				// Linear ramps between 1 and Level at the REACT's own speeds.
				float level = react.Level, v = 1f;
				float down = react.DownMs > 0 ? (1f - level) / react.DownMs : float.MaxValue;
				float up = react.UpMs > 0 ? (1f - level) / react.UpMs : float.MaxValue;
				for (int k = 0; k < totalMs; k++)
				{
					float want = active[k] ? level : 1f;
					v = want < v ? Math.Max(want, v - down) : Math.Min(want, v + up);
					target[k] *= v;
				}
			}
			return factors;
		}

		private static void Mark(bool[] active, double t0, double t1)
		{
			int a = Math.Max(0, (int)Math.Floor(t0 * 1000.0));
			int b = Math.Min(active.Length, (int)Math.Ceiling(t1 * 1000.0));
			for (int k = a; k < b; k++) active[k] = true;
		}

		private static List<KeyValuePair<double, float>> Values(string category, string control)
		{
			foreach (var kv in VirtualAtom.CategoryValues)
			{
				int slash = kv.Key.IndexOf('/');
				if (string.Equals(kv.Key.Substring(0, slash), category, StringComparison.OrdinalIgnoreCase) &&
					string.Equals(kv.Key.Substring(slash + 1), control, StringComparison.OrdinalIgnoreCase)) return kv.Value;
			}
			return new List<KeyValuePair<double, float>>();
		}

		/// <summary>A step function read at increasing times.</summary>
		private sealed class Steps
		{
			private readonly List<KeyValuePair<double, float>> events;
			private int next;
			private float value;

			public Steps(List<KeyValuePair<double, float>> events, float initial)
			{
				this.events = events;
				value = initial;
			}

			public float At(double t)
			{
				while (next < events.Count && events[next].Key <= t) value = events[next++].Value;
				return value;
			}
		}

		// ------------------------------------------------------------------ rendering

		private static bool Add(Item item, Dictionary<int, float[]> factors, float[] mix, int rate, AtomConfig config, Dictionary<string, BusInput> buses)
		{
			VirtualAtom.Playback pb = item.Pb;
			bool any = false;
			var ctx = new MixContext { Pb = pb, Mix = mix, Rate = rate, Master = config?.MasterVolume ?? 1f, Buses = buses };
			foreach (int c in item.Categories)
			{
				if (factors.TryGetValue(c, out float[] f)) ctx.CategoryArrays.Add(f);
			}

			if (pb.Cue.Blocks != null)
			{
				// Block cues: each run plays its block's notes, from their start in the block; a run ends what the block played.
				if (item.Segments.Count == 0) return false;
				var lastSeg = item.Segments[item.Segments.Count - 1];
				VirtualAtom.AdvanceBlocks(pb, lastSeg.pos0 + (lastSeg.t1 - lastSeg.t0));
				foreach (var (t0, t1, pos0) in item.Segments)
				{
					double pos1 = pos0 + (t1 - t0);
					for (int r = 0; r < pb.Runs.Count; r++)
					{
						VirtualAtom.BlockRun run = pb.Runs[r];
						double a = Math.Max(run.At, pos0);
						double b = Math.Min(r + 1 < pb.Runs.Count ? pb.Runs[r + 1].At : double.PositiveInfinity, pos1);
						if (b <= a || run.Block < 0) continue;
						double inBlock = run.From + (a - run.At);
						foreach (AcbFile.Note note in pb.Cue.Blocks[run.Block].Notes)
							any |= MixWave(ctx, note.Wave, t0 + (a - pos0), t0 + (b - pos0), inBlock - note.At, blockNote: true);
					}
				}
				return any;
			}

			foreach (AcbFile.Waveform w in pb.Cue.Waveforms)
			{
				foreach (var (t0, t1, pos0) in item.Segments) any |= MixWave(ctx, w, t0, t1, pos0, blockNote: false);
			}
			return any;
		}

		private sealed class MixContext
		{
			public VirtualAtom.Playback Pb;
			public readonly List<float[]> CategoryArrays = new List<float[]>();
			public float[] Mix;
			public int Rate;
			public float Master;
			public Dictionary<string, BusInput> Buses;
		}

		/// <summary>
		/// Adds waveform w from time t0 to t1, src0 seconds into the waveform at t0 (negative: it starts later). Plain
		/// cues loop the waveform while the cue is endless; a block's note loops only a looped waveform and stops at its end.
		/// </summary>
		private static bool MixWave(MixContext ctx, AcbFile.Waveform w, double t0, double t1, double src0, bool blockNote)
		{
			VirtualAtom.Playback pb = ctx.Pb;
			VirtualAtom.Pcm pcm = pb.Acb.GetPcm(w);
			if (pcm == null || pcm.Frames <= 0) return false;
			float[] mix = ctx.Mix;
			int rate = ctx.Rate;
			bool wrap = blockNote ? pcm.Loops : pb.LengthSec < 0;
			int loopStart = pcm.Loops ? pcm.LoopStart : 0;
			int loopEnd = pcm.Loops ? pcm.LoopEnd : pcm.Frames;
			if (loopEnd <= loopStart) loopEnd = pcm.Frames;
			float fixedGain = w.Volume;
			float toMaster = w.MasterSend * ctx.Master;
			var sends = new List<KeyValuePair<BusInput, float>>();
			foreach (var send in w.Sends)
			{
				if (ctx.Buses.TryGetValue(send.Key, out BusInput bus)) sends.Add(new KeyValuePair<BusInput, float>(bus, send.Value));
			}
			var gains = new Steps(pb.Gains, 0f);
			var aisacs = new AisacRamp[w.Aisacs.Length];
			for (int k = 0; k < aisacs.Length; k++) aisacs[k] = new AisacRamp(pb, w.Aisacs[k]);
			int ch = pcm.Channels;
			long n0 = (long)Math.Ceiling(t0 * rate);
			long n1 = Math.Min((long)Math.Ceiling(t1 * rate), mix.Length / 2);
			for (long n = n0; n < n1; n++)
			{
				double t = (double)n / rate;
				double src = (src0 + (t - t0)) * pcm.Rate;
				if (src < 0) continue;
				if (src >= loopEnd)
				{
					if (!wrap) break;
					src = loopStart + (src - loopStart) % (loopEnd - loopStart);
				}
				long i = (long)src;
				if (i >= pcm.Frames) break;
				float frac = (float)(src - i);
				long j = i + 1;
				if (j >= loopEnd) j = wrap ? loopStart : i;
				if (j >= pcm.Frames) j = pcm.Frames - 1;

				float g = gains.At(t) * fixedGain;
				int ms = (int)(t * 1000.0);
				foreach (float[] f in ctx.CategoryArrays) g *= f[Math.Min(ms, f.Length - 1)];
				for (int k = 0; k < aisacs.Length; k++) g *= aisacs[k].Gain(t);
				if (pb.FadeInMs > 0) g *= (float)Math.Min(1.0, (t - pb.StartAt) / (pb.FadeInMs / 1000.0));
				if (pb.StopAt >= 0 && t > pb.StopAt)
				{
					if (pb.StopFadeMs <= 0) break;
					g *= (float)Math.Max(0.0, 1.0 - (t - pb.StopAt) / (pb.StopFadeMs / 1000.0));
				}
				if (g == 0f) continue;

				float l0 = pcm.Samples[i * ch], l1 = pcm.Samples[j * ch];
				float l = l0 + (l1 - l0) * frac;
				float r;
				if (ch >= 2)
				{
					float r0 = pcm.Samples[i * ch + 1], r1 = pcm.Samples[j * ch + 1];
					r = r0 + (r1 - r0) * frac;
				}
				else
				{
					l *= MonoGain;
					r = l;
				}
				mix[n * 2] += l * g * toMaster;
				mix[n * 2 + 1] += r * g * toMaster;
				for (int k = 0; k < sends.Count; k++)
				{
					float gs = g * sends[k].Value;
					sends[k].Key.Add(n, l * gs, r * gs);
				}
			}
			return true;
		}

		/// <summary>
		/// A volume AISAC's gain over time, read at increasing times: the control values the playback took, each
		/// change gliding over 10 ms (the engine applies parameter changes per audio frame, not as a click; not measured).
		/// </summary>
		private sealed class AisacRamp
		{
			private const double GlideSec = 0.01;
			private readonly AcbFile.Aisac aisac;
			private readonly List<KeyValuePair<double, float>> values = new List<KeyValuePair<double, float>>();
			private int next;
			private float from, to;
			private double since = double.NegativeInfinity;

			public AisacRamp(VirtualAtom.Playback pb, AcbFile.Aisac aisac)
			{
				this.aisac = aisac;
				string byId = "#" + aisac.ControlId;
				foreach (var e in pb.Aisac)
				{
					if (e.Control == aisac.Control || e.Control == byId) values.Add(new KeyValuePair<double, float>(e.At, e.Value));
				}
				from = to = aisac.Default;
			}

			public float Gain(double t)
			{
				while (next < values.Count && values[next].Key <= t)
				{
					from = Value(values[next].Key);
					to = values[next].Value;
					since = values[next].Key;
					next++;
				}
				return aisac.Gain(Value(t));
			}

			private float Value(double t) => t - since >= GlideSec ? to : from + (to - from) * (float)((t - since) / GlideSec);
		}

		// ------------------------------------------------------------------ movies

		/// <summary>
		/// The movies' sound (<see cref="VirtualMana"/>): the audio track from movie time 0 at the movie's start, through
		/// its pauses, to its stop, at the movie's volume on the master bus (looped movies loop their sound).
		/// </summary>
		private static int AddMovies(float[] mix, int rate, float master)
		{
			int added = 0;
			double mixEnd = mix.Length / 2 / (double)rate;
			foreach (VirtualMana.Movie m in VirtualMana.Log)
			{
				if (m.Audio == null || m.StartAt < 0) continue;
				VirtualAtom.Pcm pcm = UsmAudio.DecodeStream(m.Audio);
				if (pcm == null || pcm.Frames <= 0) continue;
				added++;
				var cuts = new List<KeyValuePair<double, double>>(m.Pauses);
				if (m.PausedAt >= 0) cuts.Add(new KeyValuePair<double, double>(m.PausedAt, double.PositiveInfinity));
				cuts.Sort((a, b) => a.Key.CompareTo(b.Key));
				double end = m.StopAt >= 0 ? Math.Min(m.StopAt, mixEnd) : mixEnd;
				double t = m.StartAt, pos = 0;
				int c = 0;
				while (t < end)
				{
					double segEnd = end, resume = double.NaN;
					while (c < cuts.Count && cuts[c].Value <= t) c++;
					if (c < cuts.Count && cuts[c].Key < segEnd)
					{
						segEnd = Math.Max(t, cuts[c].Key);
						resume = cuts[c].Value;
					}
					MixPcm(pcm, mix, rate, t, segEnd, pos, m.Loop, m.Volume * master);
					pos += segEnd - t;
					if (double.IsNaN(resume)) break;
					t = resume;
				}
			}
			return added;
		}

		/// <summary>Adds pcm from time t0 to t1, pos seconds into it at t0 (linear resampling); stops at its end unless looped.</summary>
		private static void MixPcm(VirtualAtom.Pcm pcm, float[] mix, int rate, double t0, double t1, double pos, bool loop, float gain)
		{
			int ch = pcm.Channels;
			long n0 = Math.Max(0, (long)Math.Ceiling(t0 * rate));
			long n1 = Math.Min((long)Math.Ceiling(t1 * rate), mix.Length / 2);
			for (long n = n0; n < n1; n++)
			{
				double src = (pos + ((double)n / rate - t0)) * pcm.Rate;
				if (src < 0) continue;
				if (src >= pcm.Frames - 1)
				{
					if (!loop) break;
					src %= pcm.Frames - 1;
				}
				long i = (long)src;
				float f = (float)(src - i);
				float l = pcm.Samples[i * ch] + (pcm.Samples[(i + 1) * ch] - pcm.Samples[i * ch]) * f;
				float r = ch >= 2 ? pcm.Samples[i * ch + 1] + (pcm.Samples[(i + 1) * ch + 1] - pcm.Samples[i * ch + 1]) * f : l * MonoGain;
				if (ch < 2) l *= MonoGain;
				mix[n * 2] += l * gain;
				mix[n * 2 + 1] += r * gain;
			}
		}

		/// <summary>The master bus limiter: instant attack, short release, never above the threshold.</summary>
		private static void Limit(float[] mix, int rate, float threshold, ref Result result)
		{
			float release = (float)Math.Exp(-1.0 / (LimiterReleaseSec * rate));
			float g = 1f;
			long limited = 0;
			for (long n = 0; n + 1 < mix.Length; n += 2)
			{
				float peak = Math.Max(Math.Abs(mix[n]), Math.Abs(mix[n + 1]));
				if (peak > result.Peak) result.Peak = peak;
				float need = peak > threshold ? threshold / peak : 1f;
				g = need < g ? need : need + (g - need) * release;
				if (g < 0.9886f) limited++;
				mix[n] *= g;
				mix[n + 1] *= g;
			}
			result.LimitedMs = limited * 1000 / rate;
		}

		private static void WriteCues(string path, List<Item> items, AtomConfig config)
		{
			var c = System.Globalization.CultureInfo.InvariantCulture;
			var sb = new StringBuilder("start,end,categories,cue,channels,cue_volume,master_send,player_volume,other_sends,cue_ms,waves,table_s,decoded_s\n");
			foreach (Item item in items)
			{
				if (item.Segments.Count == 0) continue;
				AcbFile.Waveform w = item.Pb.Cue.Waveforms[0];
				string cats = string.Join("+", Array.ConvertAll(item.Categories, id => config != null && config.Categories.TryGetValue(id, out var cat) ? cat.Name : "#" + id));
				sb.Append(item.Segments[0].t0.ToString("F3", c)).Append(',').Append(item.Segments[item.Segments.Count - 1].t1.ToString("F3", c)).Append(',')
					.Append(cats).Append(',').Append(item.Pb.CueText ?? item.Pb.Cue.Name).Append(',').Append(w.Channels).Append(',')
					.Append(w.Volume.ToString("F3", c)).Append(',').Append(w.MasterSend.ToString("F3", c)).Append(',')
					.Append(item.Pb.GainAt(item.Segments[0].t0).ToString("F3", c)).Append(',').Append(w.OtherSends ?? string.Empty).Append(',')
					.Append(item.Pb.Cue.LengthMs).Append(',').Append(item.Pb.Cue.Waveforms.Count).Append(',')
					.Append(w.SampleRate > 0 ? (w.NumSamples / (double)w.SampleRate).ToString("F3", c) : "").Append(',')
					.Append(VirtualAtom.WaveSeconds(item.Pb.Acb, item.Pb.Cue).ToString("F3", c)).Append('\n');
			}
			File.WriteAllText(path, sb.ToString());
		}

		private static void Write(string path, float[] mix, int rate, ref Result result)
		{
			string dir = Path.GetDirectoryName(path);
			if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
			int dataBytes = mix.Length * 2;
			using (var s = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None, 1 << 16))
			using (var w = new BinaryWriter(s))
			{
				w.Write(new[] { (byte)'R', (byte)'I', (byte)'F', (byte)'F' });
				w.Write(dataBytes + 36);
				w.Write(new[] { (byte)'W', (byte)'A', (byte)'V', (byte)'E', (byte)'f', (byte)'m', (byte)'t', (byte)' ' });
				w.Write(16);
				w.Write((short)1);
				w.Write((short)2);
				w.Write(rate);
				w.Write(rate * 4);
				w.Write((short)4);
				w.Write((short)16);
				w.Write(new[] { (byte)'d', (byte)'a', (byte)'t', (byte)'a' });
				w.Write(dataBytes);
				var buf = new byte[1 << 16];
				int k = 0;
				foreach (float v in mix)
				{
					float clamped = v > 1f ? 1f : v < -1f ? -1f : v;
					short sv = (short)Math.Round(clamped * 32767f);
					buf[k++] = (byte)sv;
					buf[k++] = (byte)(sv >> 8);
					if (k == buf.Length)
					{
						s.Write(buf, 0, k);
						k = 0;
					}
				}
				if (k > 0) s.Write(buf, 0, k);
			}
		}
	}
}
