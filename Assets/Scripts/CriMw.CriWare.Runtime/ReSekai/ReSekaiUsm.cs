using System;
using System.IO;

namespace ReSekai.Audio
{
	/// <summary>
	/// The sound of a CRI movie (USM) for the recording mixdown: the main audio track's stream chunks (@SFA, channel 0)
	/// joined and decoded, ADX (standard, unencrypted) or HCA.
	/// </summary>
	public static class UsmAudio
	{
		/// <summary>The main audio track's bytes (an ADX or HCA stream), or null when the movie has none.</summary>
		public static byte[] Extract(byte[] usm)
		{
			var out_ = new MemoryStream();
			int p = 0;
			while (p + 0x20 <= usm.Length)
			{
				int size = (int)(usm[p + 4] << 24 | usm[p + 5] << 16 | usm[p + 6] << 8 | usm[p + 7]);
				if (size < 0x18 || p + 8 + size > usm.Length) break;
				// Chunk: signature, size, then (from +8) payload offset, padding, channel, ..., data type (0 = stream).
				bool audio = usm[p] == '@' && usm[p + 1] == 'S' && usm[p + 2] == 'F' && usm[p + 3] == 'A';
				if (audio && usm[p + 12] == 0 && (usm[p + 15] & 3) == 0)
				{
					int offset = usm[p + 8] << 8 | usm[p + 9];
					int padding = usm[p + 10] << 8 | usm[p + 11];
					int n = size - offset - padding;
					if (n > 0) out_.Write(usm, p + 8 + offset, n);
				}
				p += 8 + size;
			}
			return out_.Length > 0 ? out_.ToArray() : null;
		}

		/// <summary>The movie's sound decoded, or null (no audio track, or a kind this cannot decode).</summary>
		public static VirtualAtom.Pcm Decode(byte[] usm) => DecodeStream(Extract(usm));

		/// <summary>An audio stream from <see cref="Extract"/> decoded, or null.</summary>
		public static VirtualAtom.Pcm DecodeStream(byte[] a)
		{
			if (a == null || a.Length < 0x20) return null;
			if (a[0] == 0x80 && a[1] == 0x00) return DecodeAdx(a);
			if ((a[0] & 0x7F) == 'H' && (a[1] & 0x7F) == 'C' && (a[2] & 0x7F) == 'A')
			{
				HcaDecoder hca = HcaDecoder.Open(a, 0, a.Length);
				if (hca == null) return null;
				return new VirtualAtom.Pcm { Samples = hca.DecodeAll(), Channels = hca.Channels, Rate = hca.SampleRate, Frames = hca.SampleCount };
			}
			return null;
		}

		/// <summary>
		/// Standard ADX (encoding 3): 18-byte frames per channel, a 16-bit scale (+1) and 32 signed nibbles each,
		/// second-order prediction with coefficients from the high-pass frequency. Encrypted ADX is not decoded.
		/// </summary>
		public static VirtualAtom.Pcm DecodeAdx(byte[] a)
		{
			int dataStart = (a[2] << 8 | a[3]) + 4;
			int encoding = a[4], frameSize = a[5], bits = a[6], channels = a[7];
			int rate = a[8] << 24 | a[9] << 16 | a[10] << 8 | a[11];
			long total = (uint)(a[12] << 24 | a[13] << 16 | a[14] << 8 | a[15]);
			int highpass = a[16] << 8 | a[17];
			int flags = a[19];
			if (encoding != 3 || bits != 4 || frameSize < 3 || channels < 1 || channels > 8 || rate <= 0 || flags >= 8) return null;
			double z = Math.Cos(2.0 * Math.PI * highpass / rate);
			double ca = Math.Sqrt(2.0) - z, cb = Math.Sqrt(2.0) - 1.0;
			double c = (ca - Math.Sqrt((ca + cb) * (ca - cb))) / cb;
			int coef1 = (short)(c * 8192), coef2 = (short)(c * c * -4096);
			int perFrame = (frameSize - 2) * 2;
			long frames = (a.Length - dataStart) / (frameSize * channels);
			total = Math.Min(total, frames * perFrame);
			var samples = new float[total * channels];
			var hist1 = new int[channels];
			var hist2 = new int[channels];
			long written = 0;
			for (long f = 0; f < frames && written < total; f++)
			{
				int count = (int)Math.Min(perFrame, total - written);
				for (int ch = 0; ch < channels; ch++)
				{
					int o = dataStart + (int)((f * channels + ch) * frameSize);
					int scale = a[o] << 8 | a[o + 1];
					if (scale == 0x8001) return Pcm(samples, channels, rate, written); // end of stream
					scale += 1;
					for (int i = 0; i < count; i++)
					{
						int b = a[o + 2 + i / 2];
						int nibble = (i & 1) == 0 ? b >> 4 : b & 0xF;
						if (nibble >= 8) nibble -= 16;
						int s = nibble * scale + ((coef1 * hist1[ch] + coef2 * hist2[ch]) >> 12);
						if (s > 32767) s = 32767;
						else if (s < -32768) s = -32768;
						hist2[ch] = hist1[ch];
						hist1[ch] = s;
						samples[(written + i) * channels + ch] = s / 32768f;
					}
				}
				written += count;
			}
			return Pcm(samples, channels, rate, written);
		}

		private static VirtualAtom.Pcm Pcm(float[] samples, int channels, int rate, long frames)
		{
			if (frames * channels < samples.Length) Array.Resize(ref samples, (int)(frames * channels));
			return new VirtualAtom.Pcm { Samples = samples, Channels = channels, Rate = rate, Frames = (int)frames };
		}
	}
}
