// CRI HCA decoder: a C# port of clHCA from vgmstream (src/coding/libs/clhca.c, 2025), decode path only.
//
// clHCA: original decompilation and C++ decoder by nyaga, ported to C by kode54, cleaned up and
// re-reverse engineered for HCA v3 by bnnm (using Thealexbarney's VGAudio as reference).
//
// Copyright (c) 2008-2025 Adam Gashlin, Fastelbja, Ronny Elfert, bnnm, Christopher Snowhill,
// NicknineTheEagle, bxaimc, Thealexbarney, CyberBotX, EdnessP, et al
//
// Permission to use, copy, modify, and distribute this software for any purpose with or without fee is
// hereby granted, provided that the above copyright notice and this permission notice appear in all copies.
//
// THE SOFTWARE IS PROVIDED "AS IS" AND THE AUTHOR DISCLAIMS ALL WARRANTIES WITH REGARD TO THIS SOFTWARE
// INCLUDING ALL IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS. IN NO EVENT SHALL THE AUTHOR BE LIABLE FOR
// ANY SPECIAL, DIRECT, INDIRECT, OR CONSEQUENTIAL DAMAGES OR ANY DAMAGES WHATSOEVER RESULTING FROM LOSS OF USE,
// DATA OR PROFITS, WHETHER IN AN ACTION OF CONTRACT, NEGLIGENCE OR OTHER TORTIOUS ACTION, ARISING OUT OF OR IN
// CONNECTION WITH THE USE OR PERFORMANCE OF THIS SOFTWARE.
//
// Differences from clHCA: no CRC checks, no keyed (type 56) cipher, no v1.1 ATH curve, no key testing.
// Project Sekai's HCA files are v2.0 / v3.0 with cipher 0.

using System;
using System.IO;

namespace ReSekai.Audio
{
	public sealed class HcaDecoder
	{
		public const int SamplesPerFrame = 1024;
		private const int Subframes = 8;
		private const int SubframeSamples = 128;
		private const int MdctBits = 7;
		private const int V200 = 0x0200;

		private const int Discrete = 0, StereoPrimary = 1, StereoSecondary = 2;

		private static readonly float[] Scaling = Floats(HcaTables.ScalingTableHex);
		private static readonly float[] Range = Floats(HcaTables.RangeTableHex);
		private static readonly float[] ScaleConversion = Floats(HcaTables.ScaleConversionTableHex);
		private static readonly float[] IntensityRatio = Floats(HcaTables.IntensityRatioTableHex);
		private static readonly float[] SinTables = Floats(HcaTables.SinTablesHex);
		private static readonly float[] CosTables = Floats(HcaTables.CosTablesHex);
		private static readonly float[] Window = Floats(HcaTables.WindowHex);

		private sealed class Channel
		{
			public int Type;
			public int CodedCount;
			public readonly byte[] Intensity = new byte[Subframes];
			public readonly byte[] Scalefactors = new byte[SubframeSamples];
			public readonly byte[] Resolution = new byte[SubframeSamples];
			public readonly byte[] Noises = new byte[SubframeSamples];
			public int NoiseCount, ValidCount;
			public readonly float[] Gain = new float[SubframeSamples];
			public readonly float[][] Spectra = Jagged(Subframes, SubframeSamples);
			public float[] Temp = new float[SubframeSamples];
			public readonly float[] ImdctPrevious = new float[SubframeSamples];
			public readonly float[][] Wave = Jagged(Subframes, SubframeSamples);
		}

		private struct BitReader
		{
			private readonly byte[] data;
			private readonly int start;
			private readonly int size;
			public int Bit;

			public BitReader(byte[] data, int start, int sizeBytes)
			{
				this.data = data;
				this.start = start;
				size = sizeBytes * 8;
				Bit = 0;
			}

			public uint Peek(int bits)
			{
				int pos = Bit;
				int rem = pos & 7;
				if (pos + bits > size || bits == 0) return 0;
				int offset = bits + rem;
				int left = size - pos;
				int p = start + (pos >> 3);
				uint v;
				if (left >= 32 && offset >= 25)
				{
					v = (uint)data[p] << 24 | (uint)data[p + 1] << 16 | (uint)data[p + 2] << 8 | data[p + 3];
					v &= 0xFFFFFFFFu >> rem;
					v >>= 32 - rem - bits;
				}
				else if (left >= 24 && offset >= 17)
				{
					v = (uint)data[p] << 16 | (uint)data[p + 1] << 8 | data[p + 2];
					v &= 0xFFFFFFu >> rem;
					v >>= 24 - rem - bits;
				}
				else if (left >= 16 && offset >= 9)
				{
					v = (uint)data[p] << 8 | data[p + 1];
					v &= 0xFFFFu >> rem;
					v >>= 16 - rem - bits;
				}
				else
				{
					v = data[p];
					v &= 0xFFu >> rem;
					v >>= 8 - rem - bits;
				}
				return v;
			}

			public uint Read(int bits)
			{
				uint v = Peek(bits);
				Bit += bits;
				return v;
			}

			public void Skip(int bits) => Bit += bits;
		}

		// header
		public int Version { get; private set; }
		public int HeaderSize { get; private set; }
		public int Channels { get; private set; }
		public int SampleRate { get; private set; }
		public int FrameCount { get; private set; }
		public int EncoderDelay { get; private set; }
		public int EncoderPadding { get; private set; }
		public int FrameSize { get; private set; }
		public bool LoopFlag { get; private set; }
		public int LoopStartFrame { get; private set; }
		public int LoopEndFrame { get; private set; }
		public int LoopStartDelay { get; private set; }
		public int LoopEndPadding { get; private set; }

		public int SampleCount => FrameCount * SamplesPerFrame - EncoderDelay - EncoderPadding;
		public int LoopStartSample => LoopStartFrame * SamplesPerFrame - EncoderDelay + LoopStartDelay;
		public int LoopEndSample => LoopEndFrame * SamplesPerFrame - EncoderDelay + (SamplesPerFrame - LoopEndPadding);

		private int minResolution, maxResolution, trackCount, channelConfig, totalBandCount, baseBandCount;
		private int stereoBandCount, bandsPerHfrGroup, msStereo, athType, ciphType, hfrGroupCount;
		private readonly byte[] cipherTable = new byte[256];
		private uint random;
		private Channel[] channels;
		private readonly byte[] data;
		private readonly int dataStart;
		private readonly int dataLength;
		private byte[] frameBuffer;

		private HcaDecoder(byte[] data, int offset, int length)
		{
			this.data = data;
			dataStart = offset;
			dataLength = length;
		}

		/// <summary>Parses the header of the HCA file at data[offset..offset+length).</summary>
		public static HcaDecoder Open(byte[] data, int offset, int length)
		{
			var hca = new HcaDecoder(data, offset, length);
			hca.ParseHeader();
			return hca;
		}

		/// <summary>The whole stream as interleaved floats (encoder delay and padding removed).</summary>
		public float[] DecodeAll()
		{
			Reset();
			var pcm = new float[Math.Max(0, SampleCount) * Channels];
			int skip = EncoderDelay;
			int outIndex = 0;
			int limit = pcm.Length;
			for (int frame = 0; frame < FrameCount && outIndex < limit; frame++)
			{
				DecodeFrame(frame);
				for (int sf = 0; sf < Subframes; sf++)
				{
					for (int s = 0; s < SubframeSamples; s++)
					{
						if (skip > 0)
						{
							skip--;
							continue;
						}
						for (int c = 0; c < Channels && outIndex < limit; c++)
						{
							pcm[outIndex++] = channels[c].Wave[sf][s];
						}
					}
				}
			}
			return pcm;
		}

		/// <summary>Copies the last decoded frame (1024 samples per channel, interleaved) into dst.</summary>
		public void CopyFrame(float[] dst, int offset)
		{
			int o = offset;
			for (int sf = 0; sf < Subframes; sf++)
			{
				for (int s = 0; s < SubframeSamples; s++)
				{
					for (int c = 0; c < Channels; c++) dst[o++] = channels[c].Wave[sf][s];
				}
			}
		}

		public void Reset()
		{
			random = 1;
			foreach (Channel ch in channels) Array.Clear(ch.ImdctPrevious, 0, SubframeSamples);
		}

		// ------------------------------------------------------------------ header

		private static uint Masked(byte[] d, int p) =>
			((uint)d[p] << 24 | (uint)d[p + 1] << 16 | (uint)d[p + 2] << 8 | d[p + 3]) & 0x7F7F7F7Fu;

		private void ParseHeader()
		{
			byte[] d = data;
			int p = dataStart;
			int size = dataLength;
			if (size < 8 || Masked(d, p) != 0x48434100u) throw new InvalidDataException("not HCA");
			Version = d[p + 4] << 8 | d[p + 5];
			HeaderSize = d[p + 6] << 8 | d[p + 7];
			if (Version != 0x0101 && Version != 0x0102 && Version != 0x0103 && Version != 0x0200 && Version != 0x0300)
				throw new InvalidDataException($"HCA version {Version:X4}");
			if (size < HeaderSize) throw new InvalidDataException("HCA header truncated");
			p += 8;
			size -= 8;

			if (size >= 0x10 && Masked(d, p) == 0x666D7400u) // fmt
			{
				Channels = d[p + 4];
				SampleRate = d[p + 5] << 16 | d[p + 6] << 8 | d[p + 7];
				FrameCount = d[p + 8] << 24 | d[p + 9] << 16 | d[p + 10] << 8 | d[p + 11];
				EncoderDelay = d[p + 12] << 8 | d[p + 13];
				EncoderPadding = d[p + 14] << 8 | d[p + 15];
				if (Channels < 1 || Channels > 16 || FrameCount <= 0 || SampleRate < 1) throw new InvalidDataException("HCA fmt");
				p += 0x10;
				size -= 0x10;
			}
			else throw new InvalidDataException("HCA fmt missing");

			if (size >= 0x10 && Masked(d, p) == 0x636F6D70u) // comp
			{
				FrameSize = d[p + 4] << 8 | d[p + 5];
				minResolution = d[p + 6];
				maxResolution = d[p + 7];
				trackCount = d[p + 8];
				channelConfig = d[p + 9];
				totalBandCount = d[p + 10];
				baseBandCount = d[p + 11];
				stereoBandCount = d[p + 12];
				bandsPerHfrGroup = d[p + 13];
				msStereo = d[p + 14];
				p += 0x10;
				size -= 0x10;
			}
			else if (size >= 0x0c && Masked(d, p) == 0x64656300u) // dec
			{
				FrameSize = d[p + 4] << 8 | d[p + 5];
				minResolution = d[p + 6];
				maxResolution = d[p + 7];
				totalBandCount = d[p + 8] + 1;
				baseBandCount = d[p + 9] + 1;
				trackCount = d[p + 10] >> 4;
				channelConfig = d[p + 10] & 0xF;
				int stereoType = d[p + 11];
				if (stereoType == 0) baseBandCount = totalBandCount;
				stereoBandCount = totalBandCount - baseBandCount;
				bandsPerHfrGroup = 0;
				p += 0x0c;
				size -= 0x0c;
			}
			else throw new InvalidDataException("HCA comp missing");

			if (size >= 0x08 && Masked(d, p) == 0x76627200u) // vbr
			{
				p += 0x08;
				size -= 0x08;
				throw new InvalidDataException("HCA VBR not supported");
			}

			if (size >= 0x06 && Masked(d, p) == 0x61746800u) // ath (not consumed from size, as in clHCA)
			{
				athType = d[p + 4] << 8 | d[p + 5];
				p += 0x06;
			}
			else
			{
				athType = Version < V200 ? 1 : 0;
			}

			if (size >= 0x10 && Masked(d, p) == 0x6C6F6F70u) // loop
			{
				LoopStartFrame = d[p + 4] << 24 | d[p + 5] << 16 | d[p + 6] << 8 | d[p + 7];
				LoopEndFrame = d[p + 8] << 24 | d[p + 9] << 16 | d[p + 10] << 8 | d[p + 11];
				LoopStartDelay = d[p + 12] << 8 | d[p + 13];
				LoopEndPadding = d[p + 14] << 8 | d[p + 15];
				LoopFlag = true;
				if (LoopStartFrame < 0 || LoopStartFrame > LoopEndFrame || LoopEndFrame >= FrameCount) throw new InvalidDataException("HCA loop");
				p += 0x10;
				size -= 0x10;
			}

			if (size >= 0x06 && Masked(d, p) == 0x63697068u) // ciph
			{
				ciphType = d[p + 4] << 8 | d[p + 5];
			}

			if (FrameSize < 8) throw new InvalidDataException("HCA frame size");
			if (Version <= V200 ? (minResolution != 1 || maxResolution != 15) : (minResolution > maxResolution || maxResolution > 15))
				throw new InvalidDataException("HCA resolution");
			if (trackCount == 0) trackCount = 1;
			if (trackCount > Channels) throw new InvalidDataException("HCA tracks");
			if (totalBandCount > SubframeSamples || totalBandCount == 0 || baseBandCount + stereoBandCount > totalBandCount ||
				baseBandCount + stereoBandCount == 0 || stereoBandCount > baseBandCount || bandsPerHfrGroup > SubframeSamples)
				throw new InvalidDataException("HCA bands");
			if (athType != 0) throw new InvalidDataException("HCA ATH type " + athType + " not supported");
			if (msStereo != 0) throw new InvalidDataException("HCA MS stereo not supported");

			hfrGroupCount = Ceil2(totalBandCount - baseBandCount - stereoBandCount, bandsPerHfrGroup);

			int[] types = ChannelTypes(Channels, trackCount, channelConfig, stereoBandCount);
			channels = new Channel[Channels];
			for (int i = 0; i < Channels; i++)
			{
				channels[i] = new Channel
				{
					Type = types[i],
					CodedCount = baseBandCount + (types[i] == StereoSecondary ? 0 : stereoBandCount)
				};
			}

			switch (ciphType)
			{
				case 0:
					for (int i = 0; i < 256; i++) cipherTable[i] = (byte)i;
					break;
				case 1:
				{
					int v = 0;
					for (int i = 1; i < 255; i++)
					{
						v = (v * 13 + 11) & 0xFF;
						if (v == 0 || v == 0xFF) v = (v * 13 + 11) & 0xFF;
						cipherTable[i] = (byte)v;
					}
					cipherTable[0] = 0;
					cipherTable[0xFF] = 0xFF;
					break;
				}
				default:
					throw new InvalidDataException("HCA cipher " + ciphType + " not supported");
			}

			frameBuffer = new byte[FrameSize];
			random = 1;
		}

		private static int Ceil2(int a, int b) => b < 1 ? 0 : a / b + (a % b != 0 ? 1 : 0);

		private static int[] ChannelTypes(int channelCount, int tracks, int config, int stereoBands)
		{
			var ct = new int[channelCount];
			int perTrack = channelCount / tracks;
			if (stereoBands > 0 && perTrack > 1)
			{
				for (int t = 0; t < tracks; t++)
				{
					int o = t * perTrack;
					switch (perTrack)
					{
						case 2: Set(ct, o, StereoPrimary, StereoSecondary); break;
						case 3: Set(ct, o, StereoPrimary, StereoSecondary, Discrete); break;
						case 4:
							if (config == 0) Set(ct, o, StereoPrimary, StereoSecondary, StereoPrimary, StereoSecondary);
							else Set(ct, o, StereoPrimary, StereoSecondary, Discrete, Discrete);
							break;
						case 5:
							if (config <= 2) Set(ct, o, StereoPrimary, StereoSecondary, Discrete, StereoPrimary, StereoSecondary);
							else Set(ct, o, StereoPrimary, StereoSecondary, Discrete, Discrete, Discrete);
							break;
						case 6: Set(ct, o, StereoPrimary, StereoSecondary, Discrete, Discrete, StereoPrimary, StereoSecondary); break;
						case 7: Set(ct, o, StereoPrimary, StereoSecondary, Discrete, Discrete, StereoPrimary, StereoSecondary, Discrete); break;
						case 8: Set(ct, o, StereoPrimary, StereoSecondary, Discrete, Discrete, StereoPrimary, StereoSecondary, StereoPrimary, StereoSecondary); break;
					}
				}
			}
			return ct;
		}

		private static void Set(int[] ct, int o, params int[] v)
		{
			for (int i = 0; i < v.Length && o + i < ct.Length; i++) ct[o + i] = v[i];
		}

		// ------------------------------------------------------------------ frame

		public void DecodeFrame(int frame)
		{
			int offset = dataStart + HeaderSize + frame * FrameSize;
			if (offset + FrameSize > dataStart + dataLength) throw new InvalidDataException("HCA frame past the end");
			for (int i = 0; i < FrameSize; i++) frameBuffer[i] = cipherTable[data[offset + i]];
			// The sync word is checked before decryption in clHCA; cipher 0/1 keep 0xFF.
			var br = new BitReader(frameBuffer, 0, FrameSize);
			if (br.Read(16) != 0xFFFF) throw new InvalidDataException("HCA sync");

			uint acceptableNoiseLevel = br.Read(9);
			uint evaluationBoundary = br.Read(7);
			uint packedNoiseLevel = unchecked((acceptableNoiseLevel << 8) - evaluationBoundary);

			foreach (Channel ch in channels)
			{
				UnpackScalefactors(ch, ref br);
				UnpackIntensity(ch, ref br);
				CalculateResolution(ch, packedNoiseLevel);
				CalculateGain(ch);
			}
			for (int sf = 0; sf < Subframes; sf++)
			{
				foreach (Channel ch in channels) DequantizeCoefficients(ch, ref br, sf);
			}

			for (int sf = 0; sf < Subframes; sf++)
			{
				int hfrChannels = (channelConfig & 0x80) != 0 ? 1 : Channels;
				for (int c = 0; c < hfrChannels; c++)
				{
					ReconstructNoise(channels[c], sf);
					ReconstructHighFrequency(channels[c], sf);
				}
				if (stereoBandCount > 0)
				{
					for (int c = 0; c < Channels - 1; c++) ApplyIntensityStereo(channels[c], channels[c + 1], sf);
				}
				foreach (Channel ch in channels) ImdctTransform(ch, sf);
			}
		}

		private void UnpackScalefactors(Channel ch, ref BitReader br)
		{
			int csCount = ch.CodedCount;
			int deltaBits = (int)br.Read(3);
			int hsCount = ch.Type == StereoSecondary || hfrGroupCount == 0 || Version <= V200 ? 0 : hfrGroupCount;
			int sfCount = csCount + hsCount;
			byte[] sfs = ch.Scalefactors;

			if (deltaBits >= 6)
			{
				for (int i = 0; i < sfCount; i++) sfs[i] = (byte)br.Read(6);
			}
			else if (deltaBits > 0)
			{
				int expected = (1 << deltaBits) - 1;
				int value = (int)br.Read(6);
				sfs[0] = (byte)value;
				for (int i = 1; i < sfCount; i++)
				{
					int delta = (int)br.Read(deltaBits);
					if (delta == expected)
					{
						value = (int)br.Read(6);
					}
					else
					{
						int test = value + (delta - (expected >> 1));
						if (test < 0 || test >= 64) throw new InvalidDataException("HCA scalefactor");
						value = (value - (expected >> 1) + delta) & 0x3F;
					}
					sfs[i] = (byte)value;
				}
			}
			else
			{
				Array.Clear(sfs, 0, SubframeSamples);
			}

			for (int i = hsCount; i > 0; i--)
			{
				sfs[SubframeSamples - 1 - hsCount + i] = sfs[csCount - 1 + i];
			}
		}

		private void UnpackIntensity(Channel ch, ref BitReader br)
		{
			if (ch.Type == StereoSecondary)
			{
				if (Version <= V200)
				{
					int value = (int)br.Peek(4);
					ch.Intensity[0] = (byte)value;
					if (value < 15)
					{
						br.Skip(4);
						for (int i = 1; i < Subframes; i++) ch.Intensity[i] = (byte)br.Read(4);
					}
				}
				else
				{
					int value = (int)br.Peek(4);
					if (value < 15)
					{
						br.Skip(4);
						int deltaBits = (int)br.Read(2);
						ch.Intensity[0] = (byte)value;
						if (deltaBits == 3)
						{
							for (int i = 1; i < Subframes; i++) ch.Intensity[i] = (byte)br.Read(4);
						}
						else
						{
							int bmax = (2 << deltaBits) - 1;
							int bits = deltaBits + 1;
							for (int i = 1; i < Subframes; i++)
							{
								int delta = (int)br.Read(bits);
								if (delta == bmax)
								{
									value = (int)br.Read(4);
								}
								else
								{
									value = value - (bmax >> 1) + delta;
									if (value < 0 || value > 15) throw new InvalidDataException("HCA intensity");
								}
								ch.Intensity[i] = (byte)value;
							}
						}
					}
					else
					{
						br.Skip(4);
						for (int i = 0; i < Subframes; i++) ch.Intensity[i] = 7;
					}
				}
			}
			else if (Version <= V200)
			{
				int o = SubframeSamples - hfrGroupCount;
				for (int i = 0; i < hfrGroupCount; i++) ch.Scalefactors[o + i] = (byte)br.Read(6);
			}
		}

		private void CalculateResolution(Channel ch, uint packedNoiseLevel)
		{
			int count = ch.CodedCount;
			int noiseCount = 0, validCount = 0;
			for (int i = 0; i < count; i++)
			{
				int res = 0;
				int sf = ch.Scalefactors[i];
				if (sf > 0)
				{
					// ath curve is all zero (type 0)
					int noiseLevel = unchecked((int)((packedNoiseLevel + (uint)i) >> 8));
					int curve = noiseLevel + 1 - ((5 * sf) >> 1);
					if (curve < 0) res = 15;
					else if (curve <= 65) res = HcaTables.InvertTable[curve];
					else res = 0;
					if (res > maxResolution) res = maxResolution;
					else if (res < minResolution) res = minResolution;
					if (res < 1)
					{
						ch.Noises[noiseCount++] = (byte)i;
					}
					else
					{
						ch.Noises[SubframeSamples - 1 - validCount] = (byte)i;
						validCount++;
					}
				}
				ch.Resolution[i] = (byte)res;
			}
			ch.NoiseCount = noiseCount;
			ch.ValidCount = validCount;
			Array.Clear(ch.Resolution, count, SubframeSamples - count);
		}

		private static void CalculateGain(Channel ch)
		{
			for (int i = 0; i < ch.CodedCount; i++)
			{
				ch.Gain[i] = Scaling[ch.Scalefactors[i]] * Range[ch.Resolution[i]];
			}
		}

		private static void DequantizeCoefficients(Channel ch, ref BitReader br, int subframe)
		{
			int count = ch.CodedCount;
			float[] spectra = ch.Spectra[subframe];
			for (int i = 0; i < count; i++)
			{
				float qc;
				int res = ch.Resolution[i];
				int bits = HcaTables.MaxBitTable[res];
				uint code = br.Read(bits);
				if (res > 7)
				{
					int signedCode = (1 - (int)((code & 1) << 1)) * (int)(code >> 1);
					if (signedCode == 0) br.Skip(-1);
					qc = signedCode;
				}
				else
				{
					int index = (res << 4) + (int)code;
					br.Skip(HcaTables.ReadBitTable[index] - bits);
					qc = HcaTables.ReadValTable[index];
				}
				spectra[i] = ch.Gain[i] * qc;
			}
			Array.Clear(spectra, count, SubframeSamples - count);
		}

		private void ReconstructNoise(Channel ch, int subframe)
		{
			if (minResolution > 0) return;
			if (ch.ValidCount == 0 || ch.NoiseCount == 0) return;
			if (!(msStereo == 0 || ch.Type == StereoPrimary)) return;
			float[] spectra = ch.Spectra[subframe];
			uint r = random;
			for (int i = 0; i < ch.NoiseCount; i++)
			{
				r = unchecked(0x343FDu * r + 0x269EC3u);
				uint randomOut = (r >> 16) & 0x7FFF;
				int randomIndex = SubframeSamples - ch.ValidCount + (int)((randomOut * (uint)ch.ValidCount) >> 15);
				int target = ch.Noises[i];
				int source = ch.Noises[randomIndex];
				int diff = ch.Scalefactors[target] - ch.Scalefactors[source] + 62;
				int scIndex = diff & ~(diff >> 31);
				spectra[target] = ScaleConversion[scIndex] * spectra[source];
			}
			random = r;
		}

		private void ReconstructHighFrequency(Channel ch, int subframe)
		{
			if (bandsPerHfrGroup == 0) return;
			if (ch.Type == StereoSecondary) return;
			float[] spectra = ch.Spectra[subframe];
			int startBand = stereoBandCount + baseBandCount;
			int highband = startBand;
			int lowband = startBand - 1;
			int hfrScales = SubframeSamples - hfrGroupCount;
			int groupLimit = Version <= V200 ? hfrGroupCount : hfrGroupCount >> 1;
			for (int group = 0; group < hfrGroupCount; group++)
			{
				int lowbandAdjust = group < groupLimit ? -1 : 1;
				if (highband >= totalBandCount || lowband < 0) break;
				for (int i = 0; i < bandsPerHfrGroup; i++)
				{
					if (highband >= totalBandCount || lowband < 0) break;
					int sc = ch.Scalefactors[hfrScales + group] - ch.Scalefactors[lowband] + 63;
					sc &= ~(sc >> 31);
					spectra[highband] = ScaleConversion[sc] * spectra[lowband];
					highband += 1;
					lowband += lowbandAdjust;
				}
			}
			spectra[highband - 1] = 0f;
		}

		private void ApplyIntensityStereo(Channel left, Channel right, int subframe)
		{
			if (left.Type != StereoPrimary) return;
			float ratioL = IntensityRatio[right.Intensity[subframe]];
			float ratioR = 2.0f - ratioL;
			float[] spL = left.Spectra[subframe];
			float[] spR = right.Spectra[subframe];
			for (int band = baseBandCount; band < totalBandCount; band++)
			{
				float coefL = spL[band] * ratioL;
				float coefR = spL[band] * ratioR;
				spL[band] = coefL;
				spR[band] = coefR;
			}
		}

		private static void ImdctTransform(Channel ch, int subframe)
		{
			const int size = SubframeSamples;
			const int half = size / 2;

			// pre-rotation butterflies: spectra -> temp -> ... (7 passes, ends in temp)
			float[] src = ch.Spectra[subframe];
			float[] dst = ch.Temp;
			int count1 = 1, count2 = half;
			for (int i = 0; i < MdctBits; i++)
			{
				int s = 0;
				int d1 = 0, d2 = count2;
				for (int j = 0; j < count1; j++)
				{
					for (int k = 0; k < count2; k++)
					{
						float a = src[s++];
						float b = src[s++];
						dst[d1++] = a + b;
						dst[d2++] = a - b;
					}
					d1 += count2;
					d2 += count2;
				}
				float[] swap = src;
				src = dst;
				dst = swap;
				count1 <<= 1;
				count2 >>= 1;
			}

			// main DCT-IV twiddles: temp -> spectra -> ... (7 passes, ends in spectra)
			count1 = half;
			count2 = 1;
			for (int i = 0; i < MdctBits; i++)
			{
				int table = i * 64;
				int d1 = 0, d2 = count2 * 2 - 1;
				int s1 = 0, s2 = count2;
				for (int j = 0; j < count1; j++)
				{
					for (int k = 0; k < count2; k++)
					{
						float a = src[s1++];
						float b = src[s2++];
						float sin = SinTables[table];
						float cos = CosTables[table++];
						dst[d1++] = a * sin - b * cos;
						dst[d2--] = a * cos + b * sin;
					}
					s1 += count2;
					s2 += count2;
					d1 += count2;
					d2 += count2 * 3;
				}
				float[] swap = src;
				src = dst;
				dst = swap;
				count1 >>= 1;
				count2 <<= 1;
			}

			float[] dct = src; // == ch.Spectra[subframe]
			float[] prev = ch.ImdctPrevious;
			float[] wave = ch.Wave[subframe];
			for (int i = 0; i < half; i++)
			{
				wave[i] = Window[i] * dct[i + half] + prev[i];
				wave[i + half] = Window[i + half] * dct[size - 1 - i] - prev[i + half];
				prev[i] = Window[size - 1 - i] * dct[half - i - 1];
				prev[i + half] = Window[half - i - 1] * dct[i];
			}
		}

		// ------------------------------------------------------------------ helpers

		private static float[] Floats(uint[] hex)
		{
			var f = new float[hex.Length];
			for (int i = 0; i < hex.Length; i++) f[i] = BitConverter.ToSingle(BitConverter.GetBytes(hex[i]), 0);
			return f;
		}

		private static float[][] Jagged(int a, int b)
		{
			var r = new float[a][];
			for (int i = 0; i < a; i++) r[i] = new float[b];
			return r;
		}
	}
}
