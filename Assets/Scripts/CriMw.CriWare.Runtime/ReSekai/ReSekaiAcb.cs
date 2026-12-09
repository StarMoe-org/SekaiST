// CRI ACB cue sheets (@UTF tables) with memory or stream AWB (AFS2) waveforms: enough to find the HCA
// waveforms a cue plays. The reference walk (Cue > Sequence > Track > TrackEvent noteOn > Synth > Waveform)
// follows vgmstream's src/meta/acb.c (ISC-style licence, see ReSekaiHca.cs).

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ReSekai.Audio
{
	/// <summary>One CRI @UTF table over a byte array (big endian; strings and data are offsets into the array).</summary>
	public sealed class UtfTable
	{
		private struct Column
		{
			public string Name;
			public int Type;
			public int Flag;
			public int ConstOffset;
			public int RowOffset; // offset inside a row, -1 when the column is not stored per row
		}

		private readonly byte[] b;
		private readonly int baseOffset;
		private readonly int rowsOffset, stringsOffset, dataOffset, rowWidth;
		private readonly Column[] columns;
		private readonly Dictionary<string, int> byName = new Dictionary<string, int>();

		public string Name { get; }
		public int Rows { get; }

		public UtfTable(byte[] data, int offset)
		{
			b = data;
			if (offset + 0x20 > data.Length || data[offset] != '@' || data[offset + 1] != 'U' || data[offset + 2] != 'T' || data[offset + 3] != 'F')
				throw new InvalidDataException("not @UTF");
			baseOffset = offset + 8;
			rowsOffset = U16(baseOffset + 2);
			stringsOffset = (int)U32(baseOffset + 4);
			dataOffset = (int)U32(baseOffset + 8);
			Name = Str((int)U32(baseOffset + 12));
			int count = U16(baseOffset + 16);
			rowWidth = U16(baseOffset + 18);
			Rows = (int)U32(baseOffset + 20);
			columns = new Column[count];
			int p = offset + 0x20;
			int rowPos = 0;
			for (int i = 0; i < count; i++)
			{
				int flag = b[p];
				var c = new Column { Flag = flag, Type = flag & 0xF, Name = Str((int)U32(p + 1)), ConstOffset = -1, RowOffset = -1 };
				p += 5;
				if ((flag & 0x20) != 0)
				{
					c.ConstOffset = p;
					p += Size(c.Type);
				}
				else if ((flag & 0x40) != 0)
				{
					c.RowOffset = rowPos;
					rowPos += Size(c.Type);
				}
				columns[i] = c;
				byName[c.Name] = i;
			}
		}

		private static int Size(int type)
		{
			switch (type)
			{
				case 0: case 1: return 1;
				case 2: case 3: return 2;
				case 4: case 5: case 8: case 0xA: return 4;
				case 6: case 7: case 9: case 0xB: return 8;
				default: throw new InvalidDataException("@UTF column type " + type);
			}
		}

		public bool Has(string column) => byName.ContainsKey(column);

		private int ValueOffset(int row, string column, out int type)
		{
			type = -1;
			if (!byName.TryGetValue(column, out int i) || row < 0 || row >= Rows) return -1;
			Column c = columns[i];
			type = c.Type;
			if (c.ConstOffset >= 0) return c.ConstOffset;
			if (c.RowOffset >= 0) return baseOffset + rowsOffset + row * rowWidth + c.RowOffset;
			return -1;
		}

		public long GetLong(int row, string column, long fallback = 0)
		{
			int o = ValueOffset(row, column, out int t);
			if (o < 0) return fallback;
			switch (t)
			{
				case 0: return b[o];
				case 1: return (sbyte)b[o];
				case 2: return U16(o);
				case 3: return (short)U16(o);
				case 4: return U32(o);
				case 5: return (int)U32(o);
				case 6: case 7: return (long)(U32(o) << 32 | U32(o + 4));
				case 8: return (long)GetFloat(row, column);
				default: return fallback;
			}
		}

		public int GetInt(int row, string column, int fallback = 0) => (int)GetLong(row, column, fallback);

		public float GetFloat(int row, string column, float fallback = 0f)
		{
			int o = ValueOffset(row, column, out int t);
			if (o < 0 || t != 8) return fallback;
			byte[] f = { b[o + 3], b[o + 2], b[o + 1], b[o] };
			return BitConverter.ToSingle(f, 0);
		}

		public string GetString(int row, string column)
		{
			int o = ValueOffset(row, column, out int t);
			return o < 0 || t != 0xA ? null : Str((int)U32(o));
		}

		/// <summary>Offset and length (in the whole array) of a data column, or false when absent or empty.</summary>
		public bool TryGetData(int row, string column, out int offset, out int length)
		{
			offset = length = 0;
			int o = ValueOffset(row, column, out int t);
			if (o < 0 || t != 0xB) return false;
			offset = baseOffset + dataOffset + (int)U32(o);
			length = (int)U32(o + 4);
			return length > 0;
		}

		public UtfTable GetTable(int row, string column) =>
			TryGetData(row, column, out int o, out int n) && n >= 0x20 ? new UtfTable(b, o) : null;

		private string Str(int o)
		{
			int s = baseOffset + stringsOffset + o;
			int e = s;
			while (e < b.Length && b[e] != 0) e++;
			return Encoding.UTF8.GetString(b, s, e - s);
		}

		private int U16(int o) => b[o] << 8 | b[o + 1];
		private uint U32(int o) => (uint)(b[o] << 24 | b[o + 1] << 16 | b[o + 2] << 8 | b[o + 3]);
	}

	/// <summary>AFS2 (AWB) archive: waveform id -> byte range.</summary>
	public sealed class Afs2Archive
	{
		private readonly Dictionary<int, (int start, int end)> files = new Dictionary<int, (int, int)>();
		public byte[] Data { get; }
		public int Count => files.Count;

		public Afs2Archive(byte[] data, int offset, int length)
		{
			Data = data;
			if (length < 16 || data[offset] != 'A' || data[offset + 1] != 'F' || data[offset + 2] != 'S' || data[offset + 3] != '2')
				throw new InvalidDataException("not AFS2");
			int offsetSize = data[offset + 5];
			int idSize = data[offset + 6];
			int count = (int)LE(data, offset + 8, 4);
			int align = (int)LE(data, offset + 12, 2);
			if (align < 1) align = 1;
			int ids = offset + 16;
			int offs = ids + count * idSize;
			for (int i = 0; i < count; i++)
			{
				int id = (int)LE(data, ids + i * idSize, idSize);
				long s = LE(data, offs + i * offsetSize, offsetSize);
				long e = LE(data, offs + (i + 1) * offsetSize, offsetSize);
				s = (s + align - 1) / align * align;
				files[id] = (offset + (int)s, offset + (int)e);
			}
		}

		public bool TryGet(int id, out int start, out int length)
		{
			start = length = 0;
			if (!files.TryGetValue(id, out var r)) return false;
			start = r.start;
			length = r.end - r.start;
			return length > 0;
		}

		private static long LE(byte[] d, int o, int n)
		{
			long v = 0;
			for (int i = n - 1; i >= 0; i--) v = v << 8 | d[o + i];
			return v;
		}
	}

	/// <summary>A cue sheet: cue names, ids and the HCA waveforms each cue plays.</summary>
	public sealed class AcbFile
	{
		public sealed class Waveform
		{
			public int Index;
			public int AwbId;
			public bool Streaming;
			public int EncodeType;
			public int Channels;
			public int SampleRate;
			public int NumSamples;
			/// <summary>Product of the volume commands on the way from the cue (sequence, track, synth).</summary>
			public float Volume = 1f;
			/// <summary>Send level to the master bus.</summary>
			public float MasterSend = 1f;
			/// <summary>ACF category ids the waveform plays in.</summary>
			public int[] Categories = new int[0];
			/// <summary>Send levels to the other buses (reverbs, delay), by bus name.</summary>
			public KeyValuePair<string, float>[] Sends = new KeyValuePair<string, float>[0];
			/// <summary>Volume AISACs on the way from the cue (block-sequence cues only).</summary>
			public Aisac[] Aisacs = new Aisac[0];

			/// <summary>The sends as "REVERB 0.10; ..." (test logs); null when there are none.</summary>
			public string OtherSends => Sends.Length == 0 ? null : string.Join("; ", Array.ConvertAll(Sends, kv => kv.Key + " " + kv.Value.ToString("F2", System.Globalization.CultureInfo.InvariantCulture)));
		}

		/// <summary>A volume AISAC: the control that drives it and its graph.</summary>
		public sealed class Aisac
		{
			/// <summary>Control name ("#id" when the cue sheet does not name it).</summary>
			public string Control;
			public int ControlId;
			/// <summary>Control value while the player never set it.</summary>
			public float Default;
			public float[] X, Y;

			public float Gain(float value) => AtomConfig.GraphValue(X, Y, value);
		}

		/// <summary>A waveform a block starts at a time inside the block.</summary>
		public struct Note
		{
			public double At;
			public Waveform Wave;
		}

		/// <summary>One block of a block-sequence cue and what decides where playback goes after it.</summary>
		public sealed class Block
		{
			public double LengthSec;
			/// <summary>Plays again and again until a transition is requested (playback type 1, loop count -1).</summary>
			public bool Endless;
			/// <summary>Times the block plays again before it moves on (loop count).</summary>
			public int Loops;
			/// <summary>A requested transition waits for the end of one of this many equal parts (1 = the block end; 0 = at once).</summary>
			public int Divisions = 1;
			/// <summary>A transition keeps the division position reached (else the new block starts at its beginning).</summary>
			public bool KeepDivision;
			/// <summary>Where the block goes at its end with no request (playback type 2, in turn); null = the next block.</summary>
			public int[] Destinations;
			public readonly List<Note> Notes = new List<Note>();
		}

		/// <summary>Parameters collected on the way from a cue to a waveform.</summary>
		private struct PathParams
		{
			public float Volume;
			public float MasterSend;
			public int[] Categories;
			public KeyValuePair<string, float>[] Sends;
			public Aisac[] Aisacs;

			public static PathParams Default => new PathParams { Volume = 1f, MasterSend = 1f, Categories = new int[0], Sends = new KeyValuePair<string, float>[0], Aisacs = new Aisac[0] };

			/// <summary>
			/// Send levels multiply along the path, like volumes (a bus a level does not name counts as 1): measured
			/// against the engine with se_pack00001 se00281 (sequence REVERB_VL 0.2, synth 1.0 → 0.2). New array: paths share the old.
			/// </summary>
			public void SetSend(string bus, float level)
			{
				var list = new List<KeyValuePair<string, float>>(Sends);
				int i = list.FindIndex(kv => kv.Key == bus);
				if (i >= 0) list[i] = new KeyValuePair<string, float>(bus, list[i].Value * level);
				else list.Add(new KeyValuePair<string, float>(bus, level));
				list.RemoveAll(kv => kv.Value <= 0f);
				Sends = list.ToArray();
			}
		}

		public sealed class Cue
		{
			public int Index;
			public int Id;
			public string Name;
			/// <summary>Cue length in ms; -1 for an endless (looping) cue.</summary>
			public long LengthMs;
			public readonly List<Waveform> Waveforms = new List<Waveform>();
			/// <summary>Block-sequence cues: the blocks in order (Waveforms then holds every block's waveforms); else null.</summary>
			public List<Block> Blocks;
			public bool Loops => LengthMs < 0;
		}

		private readonly byte[] bytes;
		private readonly UtfTable header;
		private readonly UtfTable cueTable, cueNameTable, waveformTable, synthTable, sequenceTable, trackTable, trackEventTable;
		private readonly UtfTable seqCommands, trackCommands, synthCommands, strings;
		private readonly UtfTable blockSequenceTable, blockTable, aisacTable, graphTable;
		private readonly Dictionary<int, string> aisacNames = new Dictionary<int, string>();
		private readonly Afs2Archive memoryAwb;
		private readonly Afs2Archive streamAwb;
		private readonly Dictionary<string, int> cueIndexByName = new Dictionary<string, int>();
		private readonly Dictionary<int, int> cueIndexById = new Dictionary<int, int>();
		private readonly Cue[] cues;

		public string Name { get; }
		public int CueCount => cues.Length;

		/// <param name="acb">The ACB bytes.</param>
		/// <param name="awb">The stream AWB bytes, if the cue sheet has one; else null.</param>
		public AcbFile(byte[] acb, byte[] awb = null)
		{
			bytes = acb;
			header = new UtfTable(acb, 0);
			Name = header.GetString(0, "Name") ?? string.Empty;
			cueTable = header.GetTable(0, "CueTable");
			cueNameTable = header.GetTable(0, "CueNameTable");
			waveformTable = header.GetTable(0, "WaveformTable");
			synthTable = header.GetTable(0, "SynthTable");
			sequenceTable = header.GetTable(0, "SequenceTable");
			trackTable = header.GetTable(0, "TrackTable");
			trackEventTable = header.GetTable(0, "TrackEventTable") ?? header.GetTable(0, "CommandTable");
			seqCommands = header.GetTable(0, "SeqCommandTable");
			trackCommands = header.GetTable(0, "TrackCommandTable");
			synthCommands = header.GetTable(0, "SynthCommandTable");
			strings = header.GetTable(0, "StringValueTable");
			blockSequenceTable = header.GetTable(0, "BlockSequenceTable");
			blockTable = header.GetTable(0, "BlockTable");
			aisacTable = header.GetTable(0, "AisacTable");
			graphTable = header.GetTable(0, "GraphTable");
			UtfTable controlNames = header.GetTable(0, "AisacControlNameTable");
			for (int i = 0; i < (controlNames?.Rows ?? 0); i++)
				aisacNames[controlNames.GetInt(i, "AisacControlId")] = controlNames.GetString(i, "AisacControlName");
			if (header.TryGetData(0, "AwbFile", out int ao, out int an)) memoryAwb = new Afs2Archive(acb, ao, an);
			if (awb != null && awb.Length >= 16) streamAwb = new Afs2Archive(awb, 0, awb.Length);

			int n = cueTable?.Rows ?? 0;
			cues = new Cue[n];
			for (int i = 0; i < n; i++)
			{
				long length = cueTable.GetLong(i, "Length");
				cues[i] = new Cue { Index = i, Id = cueTable.GetInt(i, "CueId"), LengthMs = length == 0xFFFFFFFFL ? -1 : length };
				cueIndexById[cues[i].Id] = i;
			}
			for (int i = 0; i < (cueNameTable?.Rows ?? 0); i++)
			{
				string name = cueNameTable.GetString(i, "CueName");
				int index = cueNameTable.GetInt(i, "CueIndex");
				if (name == null || index < 0 || index >= n) continue;
				cueIndexByName[name] = index;
				cues[index].Name = name;
			}
			for (int i = 0; i < n; i++)
			{
				int type = cueTable.GetInt(i, "ReferenceType");
				int index = cueTable.GetInt(i, "ReferenceIndex");
				if (type == RefBlockSequence)
				{
					ReadBlocks(cues[i], index);
					continue;
				}
				var seen = new HashSet<int>();
				Walk(type, index, cues[i].Waveforms, seen, 0, PathParams.Default);
			}
		}

		public Cue FindByName(string name) => name != null && cueIndexByName.TryGetValue(name, out int i) ? cues[i] : null;
		public Cue FindById(int id) => cueIndexById.TryGetValue(id, out int i) ? cues[i] : null;
		public Cue FindByIndex(int index) => index >= 0 && index < cues.Length ? cues[index] : null;

		/// <summary>Opens an HCA waveform of this cue sheet, or returns null when its data is not available.</summary>
		public HcaDecoder OpenWaveform(Waveform w)
		{
			if (w.EncodeType != 2 && w.EncodeType != 6) return null; // HCA, HCA-MX
			Afs2Archive awb = w.Streaming ? streamAwb : memoryAwb;
			if (awb == null || !awb.TryGet(w.AwbId, out int start, out int length)) return null;
			return HcaDecoder.Open(awb.Data, start, length);
		}

		// ------------------------------------------------------------------ reference walk

		private const int RefWaveform = 1, RefSynth = 2, RefSequence = 3, RefBlockSequence = 8;

		private void Walk(int type, int index, List<Waveform> into, HashSet<int> seen, int depth, PathParams path)
		{
			if (depth > 8 || !seen.Add(type << 16 | index)) return;
			switch (type)
			{
				case RefWaveform:
					AddWaveform(index, into, path);
					break;
				case RefSynth:
					WalkSynth(index, into, seen, depth, Apply(synthCommands, synthTable, index, path));
					break;
				case RefSequence:
					WalkTracks(sequenceTable, index, "TrackIndex", sequenceTable?.GetInt(index, "Type") ?? 0, into, seen, depth, Apply(seqCommands, sequenceTable, index, path));
					break;
				case RefBlockSequence:
					WalkTracks(header.GetTable(0, "BlockSequenceTable"), index, "TrackIndex", 0, into, seen, depth, path);
					break;
			}
		}

		/// <summary>The command list of this row (CommandIndex into the given command table) applied to the path.</summary>
		private PathParams Apply(UtfTable commands, UtfTable table, int row, PathParams path)
		{
			if (commands == null || table == null || row < 0 || row >= table.Rows || !table.Has("CommandIndex")) return path;
			int index = table.GetInt(row, "CommandIndex", 0xFFFF);
			if (index < 0 || index >= commands.Rows || !commands.TryGetData(index, "Command", out int o, out int n)) return path;
			byte[] b = AcbBytes;
			foreach (var (code, offset, size) in AcbCommands.Read(b, o, n))
			{
				switch (code)
				{
					case AcbCommands.Volume when size >= 2:
						path.Volume *= AcbCommands.U16(b, offset) / 100f;
						break;
					case AcbCommands.Category when size >= 4:
						var ids = new List<int>(path.Categories);
						for (int k = 0; k + 4 <= size; k += 4)
						{
							int id = (int)AcbCommands.U32(b, offset + k);
							if (!ids.Contains(id)) ids.Add(id);
						}
						path.Categories = ids.ToArray();
						break;
					case AcbCommands.BusSend when size >= 4:
						int bus = AcbCommands.U16(b, offset);
						float level = AcbCommands.U16(b, offset + 2) / 10000f;
						string name = strings != null && bus < strings.Rows ? strings.GetString(bus, "StringValue") : "#" + bus;
						if (name == "MasterOut") path.MasterSend *= level;
						else path.SetSend(name, level);
						break;
				}
			}
			return path;
		}

		private void WalkTracks(UtfTable table, int index, string column, int sequenceType, List<Waveform> into, HashSet<int> seen, int depth, PathParams path)
		{
			if (table == null || !table.TryGetData(index, column, out int o, out int n)) return;
			int tracks = Math.Min(table.GetInt(index, "NumTracks", n / 2), n / 2);
			byte[] b = AcbBytes;
			// 0 = polyphonic (all tracks together); sequential / random kinds play one track per start: take the first.
			if (sequenceType != 0) tracks = Math.Min(tracks, 1);
			for (int t = 0; t < tracks; t++)
			{
				int track = (short)(b[o + t * 2] << 8 | b[o + t * 2 + 1]);
				if (trackTable == null || trackEventTable == null || track < 0 || track >= trackTable.Rows) continue;
				PathParams trackPath = Apply(trackCommands, trackTable, track, path);
				int ev = trackTable.GetInt(track, "EventIndex", 0xFFFF);
				if (ev == 0xFFFF || ev >= trackEventTable.Rows) continue;
				if (!trackEventTable.TryGetData(ev, "Command", out int co, out int cn)) continue;
				int p = 0;
				while (p + 3 <= cn)
				{
					int code = b[co + p] << 8 | b[co + p + 1];
					int size = b[co + p + 2];
					p += 3;
					if ((code == 2000 || code == 2003) && size >= 4)
					{
						int refType = b[co + p] << 8 | b[co + p + 1];
						int refIndex = b[co + p + 2] << 8 | b[co + p + 3];
						Walk(refType, refIndex, into, seen, depth + 1, trackPath);
					}
					p += size;
				}
			}
		}

		// ------------------------------------------------------------------ block sequences

		/// <summary>
		/// A block-sequence cue's blocks. The sequence's tracks are the layers: a block's tracks take, in order, the
		/// commands and AISACs of the sequence's tracks, then their own; their events start waveforms after waits.
		/// </summary>
		private void ReadBlocks(Cue cue, int index)
		{
			cue.Blocks = new List<Block>();
			if (blockSequenceTable == null || blockTable == null || index < 0 || index >= blockSequenceTable.Rows) return;
			PathParams path = WithAisacs(blockSequenceTable, index, Apply(seqCommands, blockSequenceTable, index, PathParams.Default));
			int[] layers = U16s(blockSequenceTable, index, "TrackIndex");
			var layerPaths = new PathParams[layers.Length];
			for (int i = 0; i < layers.Length; i++) layerPaths[i] = TrackPath(layers[i], path);
			foreach (int row in U16s(blockSequenceTable, index, "BlockIndex"))
			{
				if (row >= blockTable.Rows) continue;
				int type = blockTable.GetInt(row, "PlaybackType");
				int loops = blockTable.GetInt(row, "NumLoops");
				int timing = blockTable.GetInt(row, "TransitionTiming");
				var block = new Block
				{
					LengthSec = blockTable.GetLong(row, "Length") / 1000.0 + blockTable.GetLong(row, "LengthUs") / 1e6,
					Endless = type == 1 || loops == 0xFFFF,
					Loops = loops == 0xFFFF ? 0 : loops,
					// Transition timing: 0 at the block end, 1 at the end of a division (value = divisions), 2 at once.
					Divisions = timing == 1 ? Math.Max(1, blockTable.GetInt(row, "TransitionTimingValue")) : timing == 2 ? 0 : 1,
					KeepDivision = timing == 1 && blockTable.GetInt(row, "TransitionMode") == 1,
				};
				if (type == 2 && blockTable.GetInt(row, "NumDestinationBlocks") > 0) block.Destinations = U16s(blockTable, row, "DestinationBlocks");
				int[] tracks = U16s(blockTable, row, "TrackIndex");
				for (int i = 0; i < tracks.Length; i++) ReadNotes(tracks[i], TrackPath(tracks[i], i < layerPaths.Length ? layerPaths[i] : path), block.Notes);
				foreach (Note n in block.Notes) cue.Waveforms.Add(n.Wave);
				cue.Blocks.Add(block);
			}
		}

		private PathParams TrackPath(int track, PathParams path) =>
			trackTable == null || track < 0 || track >= trackTable.Rows ? path : WithAisacs(trackTable, track, Apply(trackCommands, trackTable, track, path));

		/// <summary>The waveforms a track's events start, each at its time: commands 2001 / 2005 wait (ms / µs), 2000 / 2003 start.</summary>
		private void ReadNotes(int track, PathParams path, List<Note> notes)
		{
			if (trackTable == null || trackEventTable == null || track < 0 || track >= trackTable.Rows) return;
			int ev = trackTable.GetInt(track, "EventIndex", 0xFFFF);
			if (ev == 0xFFFF || ev >= trackEventTable.Rows || !trackEventTable.TryGetData(ev, "Command", out int co, out int cn)) return;
			byte[] b = AcbBytes;
			double at = 0;
			int p = 0;
			while (p + 3 <= cn)
			{
				int code = b[co + p] << 8 | b[co + p + 1];
				int size = b[co + p + 2];
				p += 3;
				if (code == 2001 && size >= 4) at += AcbCommands.U32(b, co + p) / 1000.0;
				else if (code == 2005 && size >= 2) at += AcbCommands.U16(b, co + p) / 1e6;
				else if ((code == 2000 || code == 2003) && size >= 4)
				{
					var started = new List<Waveform>();
					Walk(AcbCommands.U16(b, co + p), AcbCommands.U16(b, co + p + 2), started, new HashSet<int>(), 1, path);
					foreach (Waveform w in started) notes.Add(new Note { At = at, Wave = w });
				}
				p += size;
			}
		}

		/// <summary>The row's own volume AISACs (LocalAisacs) added to the path.</summary>
		private PathParams WithAisacs(UtfTable table, int row, PathParams path)
		{
			if (aisacTable == null || graphTable == null || !table.Has("LocalAisacs")) return path;
			var list = new List<Aisac>(path.Aisacs);
			foreach (int a in U16s(table, row, "LocalAisacs"))
			{
				// Type 0 is a control the game sets; the others (auto modulation) are not driven here.
				if (a >= aisacTable.Rows || aisacTable.GetInt(a, "Type") != 0) continue;
				if (!AtomConfig.ReadVolumeGraph(AcbBytes, aisacTable, a, graphTable, out float[] xs, out float[] ys)) continue;
				int id = aisacTable.GetInt(a, "ControlId");
				list.Add(new Aisac
				{
					ControlId = id,
					Control = aisacNames.TryGetValue(id, out string name) ? name : "#" + id,
					Default = aisacTable.GetInt(a, "DefaultControlFlag") != 0 ? aisacTable.GetFloat(a, "DefaultControl") : 0f,
					X = xs,
					Y = ys,
				});
			}
			path.Aisacs = list.ToArray();
			return path;
		}

		/// <summary>A data column read as big-endian u16 values (track, block and AISAC index lists).</summary>
		private int[] U16s(UtfTable table, int row, string column)
		{
			if (table == null || !table.TryGetData(row, column, out int o, out int n)) return new int[0];
			var r = new int[n / 2];
			for (int i = 0; i < r.Length; i++) r[i] = AcbCommands.U16(AcbBytes, o + i * 2);
			return r;
		}

		private void WalkSynth(int index, List<Waveform> into, HashSet<int> seen, int depth, PathParams path)
		{
			if (synthTable == null || !synthTable.TryGetData(index, "ReferenceItems", out int o, out int n)) return;
			byte[] b = AcbBytes;
			int items = n / 4;
			// Type 0 plays every item; random / sequential kinds play one: take the first.
			if (synthTable.GetInt(index, "Type") != 0) items = Math.Min(items, 1);
			for (int i = 0; i < items; i++)
			{
				int type = b[o + i * 4] << 8 | b[o + i * 4 + 1];
				int idx = b[o + i * 4 + 2] << 8 | b[o + i * 4 + 3];
				if (type != 0) Walk(type, idx, into, seen, depth + 1, path);
			}
		}

		private void AddWaveform(int index, List<Waveform> into, PathParams path)
		{
			if (waveformTable == null || index < 0 || index >= waveformTable.Rows) return;
			int streaming = waveformTable.GetInt(index, "Streaming");
			int id;
			if (waveformTable.Has("MemoryAwbId"))
				id = streaming == 1 ? waveformTable.GetInt(index, "StreamAwbId") : waveformTable.GetInt(index, "MemoryAwbId");
			else
				id = waveformTable.GetInt(index, "Id");
			into.Add(new Waveform
			{
				Index = index,
				AwbId = id,
				Streaming = streaming == 1,
				EncodeType = waveformTable.GetInt(index, "EncodeType"),
				Channels = waveformTable.GetInt(index, "NumChannels"),
				SampleRate = waveformTable.GetInt(index, "SamplingRate"),
				NumSamples = waveformTable.GetInt(index, "NumSamples"),
				Volume = path.Volume,
				MasterSend = path.MasterSend,
				Categories = path.Categories,
				Sends = path.Sends,
				Aisacs = path.Aisacs,
			});
		}

		private byte[] AcbBytes => bytes;
	}
}
