using System;
using System.Collections.Generic;

namespace ReSekai.Audio
{
	/// <summary>
	/// Offline stand-ins for the CRI bus effects story sounds send to. CRI's algorithms are not public: both reverbs
	/// are a feedback delay network set from the ACF parameters (decay time, room size, pre-delay, cut-offs; I3DL2's
	/// levels and high-frequency decay), the delay is a multi-tap line. Output levels are calibrated against the real
	/// engine's bus analyzers (the Level fields).
	/// </summary>
	public abstract class BusEffect
	{
		// Levels measured against the engine's bus analyzers (remote audio_probe, scripts/resekai-st/probecmp.py):
		// CRIWARE/Reverb came out about 1 dB loud with unit energy, I3DL2 about 8.6 dB quiet with its own levels.

		/// <summary>Output level of CRIWARE/Reverb (impulse response of unit energy times this).</summary>
		public static float ReverbLevel = 0.89f;
		/// <summary>Extra factor on CRIWARE/I3DL2Reverb's own levels (room, reflections, reverb).</summary>
		public static float I3dl2Level = 2.7f;
		public static float DelayLevel = 1f;

		/// <summary>Adds the effect's output for the given stereo frames (interleaved) into output.</summary>
		public abstract void Process(float[] input, float[] output, int frames);

		/// <summary>Frames after the last input until the output is silent.</summary>
		public abstract int TailFrames { get; }

		public abstract void Clear();

		/// <summary>The effect of a bus, or null when it has none the mixdown knows.</summary>
		public static BusEffect For(AtomConfig.EffectBus bus, int rate)
		{
			float[] p = bus.Parameters;
			float P(int i, float fallback) => i < p.Length ? p[i] : fallback;
			switch (bus.Effect)
			{
				case "CRIWARE/Reverb":
					// Reverb time [ms], room size [m], pre-delay [ms], low cut [Hz], high cut [Hz].
					return new FdnReverb(rate, P(0, 2000f) / 1000f, P(1, 30f), P(2, 20f) / 1000f, P(3, 0f), P(4, 0f), ReverbLevel);
				case "CRIWARE/I3DL2Reverb":
				{
					// Room, room HF [mB], decay time [s], decay HF ratio, reflections [mB], reflections delay [s], reverb [mB],
					// reverb delay [s], diffusion [%], density [%], HF reference [Hz], then per-channel input/output levels.
					float room = MilliBel(P(0, -1000f)) * I3dl2Level;
					var reverb = new FdnReverb(rate, P(2, 1.49f), FdnReverb.DefaultRoom, P(5, 0.007f) + P(7, 0.011f), 0f, 0f,
						room * MilliBel(P(6, 200f)), P(3, 0.83f), P(10, 5000f), MilliBel(P(1, -100f)));
					reverb.SetEarly(P(5, 0.007f), room * MilliBel(P(4, -2602f)));
					return reverb;
				}
				case "CRIWARE/MultiTapDelay":
					return new MultiTapDelay(rate, p, DelayLevel);
			}
			return null;
		}

		internal static float MilliBel(float mB) => (float)Math.Pow(10.0, mB / 2000.0);

		/// <summary>
		/// Coefficient a of y = (1 - a)·x + a·y' (gain 1 at DC) whose gain at the given frequency is r (0 &lt; r &lt; 1).
		/// </summary>
		internal static float OnePoleFor(float r, float hz, int rate)
		{
			if (r >= 0.9999f || hz <= 0f || hz >= rate * 0.5f) return 0f;
			double c = Math.Cos(2.0 * Math.PI * hz / rate), r2 = r * (double)r;
			double qa = r2 - 1.0, qb = 2.0 * (1.0 - r2 * c);
			double d = Math.Sqrt(Math.Max(0.0, qb * qb - 4.0 * qa * qa));
			foreach (double a in new[] { (-qb + d) / (2.0 * qa), (-qb - d) / (2.0 * qa) })
			{
				if (a >= 0.0 && a < 1.0) return (float)a;
			}
			return 0f;
		}
	}

	/// <summary>Eight delay lines mixed through a Hadamard matrix; optional early reflections (I3DL2).</summary>
	internal sealed class FdnReverb : BusEffect
	{
		public const float DefaultRoom = 25f;
		private const int N = 8;
		private static readonly double[] Ratios = { 1.000, 1.137, 1.271, 1.395, 1.511, 1.628, 1.754, 1.873 };
		private static readonly float[] SignL = { 1, -1, 1, -1, 1, -1, 1, -1 };
		private static readonly float[] SignR = { 1, 1, -1, -1, 1, 1, -1, -1 };
		private static readonly float[] SignIn = { 1, 1, 1, 1, -1, -1, -1, -1 };
		private static readonly double[] EarlyMs = { 0.0, 3.1, 7.3, 11.9, 17.3, 23.5 };
		private static readonly float[] EarlyGain = { 1f, 0.85f, 0.72f, 0.61f, 0.52f, 0.44f };

		private readonly int rate;
		private readonly float[][] lines = new float[N][];
		private readonly int[] pos = new int[N];
		private readonly float[] gain = new float[N];
		private readonly float[] damp = new float[N];
		private readonly float[] dampState = new float[N];
		private readonly float[] y = new float[N];
		private readonly float[] o = new float[N];
		private float[] history;
		private int historyPos;
		private readonly int lateDelay;
		private int[] earlyTaps = new int[0];
		private float[] earlyL = new float[0], earlyR = new float[0];
		private readonly float inA;
		private float inState;
		private readonly float hiB, loB;
		private float hiL, hiR, loL, loR;
		private readonly float late;
		private float lateNorm = 1f;
		private readonly double decaySec;
		private int tail;

		public FdnReverb(int rate, float decaySec, float roomMeters, float lateDelaySec, float lowCut, float highCut, float level,
			float hfRatio = 1f, float hfReference = 5000f, float inputHf = 1f)
		{
			this.rate = rate;
			this.decaySec = Math.Max(0.05, decaySec);
			late = level;
			// Line lengths from the room: about the time sound takes to cross it, kept where the echoes stay dense.
			double baseMs = Math.Max(8.0, Math.Min(60.0, roomMeters / 343.0 * 1000.0 * 0.6));
			for (int i = 0; i < N; i++)
			{
				int len = Math.Max(16, (int)(baseMs * Ratios[i] * rate / 1000.0) | 1);
				lines[i] = new float[len];
				double seconds = len / (double)rate;
				gain[i] = (float)Math.Pow(10.0, -3.0 * seconds / this.decaySec);
				if (hfRatio > 0f && hfRatio < 1f)
				{
					// High frequencies die out in decay × ratio.
					float hfGain = (float)Math.Pow(10.0, -3.0 * seconds / (this.decaySec * hfRatio));
					damp[i] = OnePoleFor(hfGain / gain[i], hfReference, rate);
				}
			}
			inA = OnePoleFor(inputHf, hfReference, rate);
			hiB = highCut > 0f && highCut < rate * 0.5f ? (float)(1.0 - Math.Exp(-2.0 * Math.PI * highCut / rate)) : 0f;
			loB = lowCut > 0f ? (float)(1.0 - Math.Exp(-2.0 * Math.PI * lowCut / rate)) : 0f;
			lateDelay = Math.Max(0, (int)(lateDelaySec * rate));
			history = new float[lateDelay + 2];
			UpdateTail();
			lateNorm = Normalize();
		}

		/// <summary>Early reflections: a few taps from delaySec on, at the given level (unit energy times level).</summary>
		public void SetEarly(float delaySec, float level)
		{
			if (level <= 0f) return;
			int n = EarlyMs.Length;
			earlyTaps = new int[n];
			earlyL = new float[n];
			earlyR = new float[n];
			double energy = 0;
			foreach (float g in EarlyGain) energy += g * g;
			float norm = level / (float)Math.Sqrt(energy);
			for (int k = 0; k < n; k++)
			{
				earlyTaps[k] = (int)((delaySec + EarlyMs[k] / 1000.0) * rate);
				// Alternate sides, a little of each in the other.
				float main = EarlyGain[k] * norm * 1.2f, other = EarlyGain[k] * norm * 0.5f;
				earlyL[k] = k % 2 == 0 ? main : other;
				earlyR[k] = k % 2 == 0 ? other : main;
			}
			int longest = Math.Max(lateDelay, earlyTaps[n - 1]);
			if (history.Length < longest + 2) history = new float[longest + 2];
			historyPos = 0;
			UpdateTail();
		}

		public override int TailFrames => tail;

		private void UpdateTail()
		{
			int longest = 0;
			foreach (float[] line in lines) longest = Math.Max(longest, line.Length);
			// -90 dB after 1.5 decay times.
			tail = history.Length + longest + (int)(decaySec * 1.5 * rate);
		}

		public override void Clear()
		{
			foreach (float[] line in lines) Array.Clear(line, 0, line.Length);
			Array.Clear(pos, 0, N);
			Array.Clear(dampState, 0, N);
			Array.Clear(history, 0, history.Length);
			historyPos = 0;
			inState = hiL = hiR = loL = loR = 0f;
		}

		/// <summary>1 / RMS of the late part's impulse response, so its energy is 1 before the level.</summary>
		private float Normalize()
		{
			double energy = 0;
			int frames = (int)(decaySec * 1.5 * rate) + 1;
			for (int n = 0; n < frames; n++)
			{
				float l = Step(n == 0 ? 1f : 0f, out _);
				energy += l * (double)l;
			}
			Clear();
			return energy > 0 ? (float)(1.0 / Math.Sqrt(energy)) : 0f;
		}

		/// <summary>One sample through the delay network: returns the left output, right in r (no level, no filters).</summary>
		private float Step(float input, out float r)
		{
			for (int i = 0; i < N; i++)
			{
				float v = lines[i][pos[i]];
				o[i] = v;
				float d = damp[i];
				if (d > 0f)
				{
					dampState[i] = v + (dampState[i] - v) * d;
					v = dampState[i];
				}
				y[i] = v * gain[i];
			}
			// Hadamard 8, scaled to keep energy.
			for (int h = 1; h < N; h <<= 1)
			{
				for (int i = 0; i < N; i += h << 1)
				{
					for (int j = i; j < i + h; j++)
					{
						float a = y[j], b = y[j + h];
						y[j] = a + b;
						y[j + h] = a - b;
					}
				}
			}
			const float scale = 0.35355339f;
			float l = 0f;
			r = 0f;
			for (int i = 0; i < N; i++)
			{
				float[] line = lines[i];
				line[pos[i]] = y[i] * scale + input * SignIn[i];
				if (++pos[i] == line.Length) pos[i] = 0;
				l += o[i] * SignL[i];
				r += o[i] * SignR[i];
			}
			return l;
		}

		public override void Process(float[] input, float[] output, int frames)
		{
			int hl = history.Length;
			for (int f = 0; f < frames; f++)
			{
				float x = (input[f * 2] + input[f * 2 + 1]) * 0.5f;
				if (inA > 0f)
				{
					inState = x + (inState - x) * inA;
					x = inState;
				}
				history[historyPos] = x;
				int lateAt = historyPos - lateDelay;
				float lateIn = history[lateAt < 0 ? lateAt + hl : lateAt];
				float el = 0f, er = 0f;
				for (int k = 0; k < earlyTaps.Length; k++)
				{
					int at = historyPos - earlyTaps[k];
					float v = history[at < 0 ? at + hl : at];
					el += v * earlyL[k];
					er += v * earlyR[k];
				}
				if (++historyPos == hl) historyPos = 0;

				float l = Step(lateIn, out float r);
				float k2 = late * lateNorm;
				l = l * k2 + el;
				r = r * k2 + er;
				if (hiB > 0f)
				{
					hiL += (l - hiL) * hiB;
					hiR += (r - hiR) * hiB;
					l = hiL;
					r = hiR;
				}
				if (loB > 0f)
				{
					loL += (l - loL) * loB;
					loR += (r - loR) * loB;
					l -= loL;
					r -= loR;
				}
				output[f * 2] += l;
				output[f * 2 + 1] += r;
			}
		}
	}

	/// <summary>Taps of (delay [ms], level, angle [degrees], feedback) on one line.</summary>
	internal sealed class MultiTapDelay : BusEffect
	{
		private readonly int[] delays;
		private readonly float[] left, right, feedback;
		private readonly float[] line;
		private int pos;
		private readonly int tail;

		public MultiTapDelay(int rate, float[] p, float level)
		{
			int n = p.Length / 4;
			delays = new int[n];
			left = new float[n];
			right = new float[n];
			feedback = new float[n];
			int longest = 1;
			float totalFeedback = 0f;
			for (int k = 0; k < n; k++)
			{
				delays[k] = Math.Max(1, (int)(p[k * 4] * rate / 1000f));
				longest = Math.Max(longest, delays[k]);
				// Constant-power pan from the angle (rear angles fold onto the two sides).
				double pan = Math.Sin(p[k * 4 + 2] * Math.PI / 180.0);
				double t = (pan + 1.0) * Math.PI / 4.0;
				left[k] = (float)Math.Cos(t) * p[k * 4 + 1] * level;
				right[k] = (float)Math.Sin(t) * p[k * 4 + 1] * level;
				feedback[k] = p[k * 4 + 3];
				totalFeedback += Math.Abs(feedback[k]);
			}
			if (totalFeedback > 0.95f)
			{
				for (int k = 0; k < n; k++) feedback[k] *= 0.95f / totalFeedback;
				totalFeedback = 0.95f;
			}
			line = new float[longest + 1];
			// Until the repeats are 80 dB down (at most 10 s).
			double repeats = totalFeedback > 0f ? Math.Log(1e-4) / Math.Log(totalFeedback) : 1.0;
			tail = (int)Math.Min(10.0 * rate, (repeats + 1.0) * longest);
		}

		public override int TailFrames => tail;

		public override void Clear()
		{
			Array.Clear(line, 0, line.Length);
			pos = 0;
		}

		public override void Process(float[] input, float[] output, int frames)
		{
			int len = line.Length;
			for (int f = 0; f < frames; f++)
			{
				float x = (input[f * 2] + input[f * 2 + 1]) * 0.5f;
				float l = 0f, r = 0f, back = 0f;
				for (int k = 0; k < delays.Length; k++)
				{
					int at = pos - delays[k];
					float v = line[at < 0 ? at + len : at];
					l += v * left[k];
					r += v * right[k];
					back += v * feedback[k];
				}
				line[pos] = x + back;
				if (++pos == len) pos = 0;
				output[f * 2] += l;
				output[f * 2 + 1] += r;
			}
		}
	}

	/// <summary>What the sounds send to one effect bus: stereo blocks, allocated only where something is sent.</summary>
	public sealed class BusInput
	{
		public const int BlockFrames = 4096;
		public readonly AtomConfig.EffectBus Bus;
		/// <summary>Waveforms that send here.</summary>
		public int Sends;
		private readonly Dictionary<long, float[]> blocks = new Dictionary<long, float[]>();
		private long lastIndex = -1;
		private float[] last;

		public BusInput(AtomConfig.EffectBus bus)
		{
			Bus = bus;
		}

		public void Add(long frame, float l, float r)
		{
			long b = frame / BlockFrames;
			if (b != lastIndex)
			{
				if (!blocks.TryGetValue(b, out last))
				{
					last = new float[BlockFrames * 2];
					blocks[b] = last;
				}
				lastIndex = b;
			}
			int k = (int)(frame - b * BlockFrames) * 2;
			last[k] += l;
			last[k + 1] += r;
		}

		/// <summary>
		/// Runs the bus effect over what was sent and adds its output, times the bus volume and its send to the master
		/// bus, into mix. Returns false when the bus has no effect the mixdown knows (nothing added).
		/// </summary>
		/// <param name="busOut">Test aid: receives the bus's output alone (same length as mix), or null.</param>
		public bool RenderInto(float[] mix, int rate, float master, float[] busOut)
		{
			BusEffect fx = BusEffect.For(Bus, rate);
			if (fx == null) return false;
			if (blocks.Count == 0) return true;
			float gain = Bus.Volume * Bus.ToMaster * master;
			var keys = new List<long>(blocks.Keys);
			keys.Sort();
			long frames = mix.Length / 2;
			var zero = new float[BlockFrames * 2];
			var output = new float[BlockFrames * 2];
			long tailBlocks = fx.TailFrames / BlockFrames + 1;
			int next = 0;
			long quietAfter = -1;
			long b = keys[0];
			while (b * BlockFrames < frames)
			{
				float[] input;
				if (next < keys.Count && keys[next] == b)
				{
					input = blocks[b];
					next++;
					quietAfter = b + tailBlocks;
				}
				else if (b > quietAfter)
				{
					// The tail has died away: skip to the next block anything was sent in.
					if (next >= keys.Count) break;
					fx.Clear();
					b = keys[next];
					continue;
				}
				else
				{
					input = zero;
				}
				Array.Clear(output, 0, output.Length);
				fx.Process(input, output, BlockFrames);
				long f0 = b * BlockFrames;
				int n = (int)Math.Min(BlockFrames, frames - f0) * 2;
				long at = f0 * 2;
				for (int i = 0; i < n; i++)
				{
					float v = output[i] * gain;
					mix[at + i] += v;
					if (busOut != null) busOut[at + i] = v;
				}
				b++;
			}
			return true;
		}
	}
}
