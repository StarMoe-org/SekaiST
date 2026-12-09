using System;
using System.Collections.Generic;

namespace ReSekai.Audio
{
	/// <summary>
	/// The parts of the project's ACF the recording mixdown needs: category volumes and their volume AISACs,
	/// REACT ducking between categories, the master bus (volume, limiter) and the effect buses cues send to.
	/// </summary>
	public sealed class AtomConfig
	{
		public sealed class Category
		{
			public int Id;
			public string Name;
			/// <summary>The category's own volume in the ACF.</summary>
			public float Volume = 1f;
			/// <summary>Volume AISAC of the category: control name, value when never set, graph points.</summary>
			public string AisacControl;
			public float AisacDefault = 1f;
			public float[] GraphX;
			public float[] GraphY;

			/// <summary>Volume factor of the AISAC at this control value (linear between the graph points).</summary>
			public float AisacGain(float value) => GraphValue(GraphX, GraphY, value);
		}

		/// <summary>Ducking: while a cue of Source plays (or for HoldMs after it starts), Target goes down to Level.</summary>
		public sealed class React
		{
			public string Name;
			public int Source;
			public int Target;
			public float Level = 1f;
			/// <summary>Time to go down to Level, and back up to 1, in ms.</summary>
			public int DownMs;
			public int UpMs;
			/// <summary>False: held while the source plays; true: held for HoldMs from each start.</summary>
			public bool FixedHold;
			public int HoldMs;
		}

		/// <summary>A bus other than MasterOut: its effect, its volume and how much of it goes on to the master bus.</summary>
		public sealed class EffectBus
		{
			public string Name;
			public float Volume = 1f;
			/// <summary>Send level of the bus's links to MasterOut.</summary>
			public float ToMaster;
			/// <summary>DSP name of the bus's first effect, as CRIWARE/Reverb; null for none.</summary>
			public string Effect;
			public float[] Parameters = new float[0];
		}

		public readonly Dictionary<int, Category> Categories = new Dictionary<int, Category>();
		public readonly Dictionary<string, EffectBus> Buses = new Dictionary<string, EffectBus>();
		public readonly List<React> Reacts = new List<React>();
		public float MasterVolume = 1f;
		/// <summary>Peak limit of the master bus (linear); 1 when the bus has no limiter.</summary>
		public float LimiterThreshold = 1f;

		public Category FindCategory(string name)
		{
			if (string.IsNullOrEmpty(name)) return null;
			foreach (Category c in Categories.Values)
			{
				if (string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase)) return c;
			}
			return null;
		}

		public static AtomConfig Parse(byte[] acf)
		{
			var config = new AtomConfig();
			var header = new UtfTable(acf, 0);

			var aisacNames = new Dictionary<int, string>();
			UtfTable controlNames = header.GetTable(0, "AisacControlNameTable");
			for (int i = 0; i < (controlNames?.Rows ?? 0); i++)
				aisacNames[controlNames.GetInt(i, "AisacControlId")] = controlNames.GetString(i, "AisacControlName");

			UtfTable categories = header.GetTable(0, "CategoryTable");
			UtfTable categoryNames = header.GetTable(0, "CategoryNameTable");
			UtfTable commands = header.GetTable(0, "CommandTable");
			UtfTable aisacs = header.GetTable(0, "AisacTable");
			UtfTable graphs = header.GetTable(0, "GraphTable");
			for (int i = 0; i < (categoryNames?.Rows ?? 0); i++)
			{
				int row = categoryNames.GetInt(i, "Index");
				if (categories == null || row < 0 || row >= categories.Rows) continue;
				var c = new Category { Id = categories.GetInt(row, "Id"), Name = categoryNames.GetString(i, "Name") };
				int command = categories.GetInt(row, "CommandIndex", 0xFFFF);
				if (commands != null && command < commands.Rows && commands.TryGetData(command, "Command", out int co, out int cn))
				{
					foreach (var (code, offset, size) in AcbCommands.Read(acf, co, cn))
					{
						if (code == AcbCommands.Volume && size >= 2) c.Volume *= AcbCommands.U16(acf, offset) / 100f;
					}
				}
				if (aisacs != null && graphs != null && categories.TryGetData(row, "Aisacs", out int ao, out int an))
				{
					for (int k = 0; k + 1 < an && c.GraphX == null; k += 2)
					{
						int a = AcbCommands.U16(acf, ao + k);
						if (a >= aisacs.Rows) continue;
						ReadVolumeGraph(acf, aisacs, a, graphs, out c.GraphX, out c.GraphY);
						if (c.GraphX != null)
						{
							aisacNames.TryGetValue(aisacs.GetInt(a, "ControlId"), out c.AisacControl);
							if (aisacs.GetInt(a, "DefaultControlFlag") != 0) c.AisacDefault = aisacs.GetFloat(a, "DefaultControl");
						}
					}
				}
				config.Categories[c.Id] = c;
			}

			UtfTable reacts = header.GetTable(0, "ReactTable");
			for (int i = 0; i < (reacts?.Rows ?? 0); i++)
			{
				config.Reacts.Add(new React
				{
					Name = reacts.GetString(i, "REACTName"),
					Source = reacts.GetInt(i, "Src"),
					Target = reacts.GetInt(i, "Dest"),
					Level = reacts.GetFloat(i, "Level", 1f),
					DownMs = reacts.GetInt(i, "DecrementTime"),
					UpMs = reacts.GetInt(i, "IncrementTime"),
					FixedHold = reacts.GetInt(i, "HoldType") == 1,
					HoldMs = reacts.GetInt(i, "HoldTime"),
				});
			}

			UtfTable buses = header.GetTable(0, "BusTable");
			UtfTable busNames = header.GetTable(0, "BusNameTable");
			UtfTable fxs = header.GetTable(0, "DspFxTable");
			UtfTable links = header.GetTable(0, "BusLinkTable");
			for (int i = 0; i < (buses?.Rows ?? 0); i++)
			{
				int nameIndex = buses.GetInt(i, "BusNameIndex");
				if (busNames == null || nameIndex >= busNames.Rows) continue;
				string busName = busNames.GetString(nameIndex, "StringValue");
				if (busName != "MasterOut")
				{
					var bus = new EffectBus { Name = busName, Volume = buses.GetFloat(i, "Volume", 1f) };
					int l0 = buses.GetInt(i, "StartBusLinkIndex", 0xFFFF), nl = buses.GetInt(i, "NumBusLinks");
					for (int l = l0; links != null && l < l0 + nl && l < links.Rows; l++)
					{
						if (links.GetInt(l, "SendBusNo") == 0) bus.ToMaster += links.GetFloat(l, "SendLevel", 1f);
					}
					int f0 = buses.GetInt(i, "StartFxIndex", 0xFFFF);
					if (fxs != null && buses.GetInt(i, "NumFxs") > 0 && f0 < fxs.Rows && fxs.GetInt(f0, "Bypass") == 0)
					{
						bus.Effect = fxs.GetString(f0, "DspName");
						if (fxs.TryGetData(f0, "Parameters", out int po, out int pn))
						{
							bus.Parameters = new float[pn / 4];
							for (int k = 0; k < bus.Parameters.Length; k++) bus.Parameters[k] = AcbCommands.F32(acf, po + k * 4);
						}
					}
					if (!string.IsNullOrEmpty(busName)) config.Buses[busName] = bus;
					continue;
				}
				config.MasterVolume = buses.GetFloat(i, "Volume", 1f);
				int fx0 = buses.GetInt(i, "StartFxIndex"), nfx = buses.GetInt(i, "NumFxs");
				for (int f = fx0; fxs != null && f < fx0 + nfx && f < fxs.Rows; f++)
				{
					// CRIWARE/Limiter: the first parameter is the threshold (0.98855 = -0.1 dBFS in this project).
					if (fxs.GetString(f, "DspName") != "CRIWARE/Limiter" || !fxs.TryGetData(f, "Parameters", out int po, out int pn) || pn < 4) continue;
					float threshold = AcbCommands.F32(acf, po);
					if (threshold > 0f && threshold <= 1f) config.LimiterThreshold = threshold;
				}
			}
			return config;
		}

		/// <summary>The volume graph of AISAC row a (ACF and ACB share the layout): control values and volume factors; false when it has none.</summary>
		public static bool ReadVolumeGraph(byte[] b, UtfTable aisacs, int a, UtfTable graphs, out float[] xs, out float[] ys)
		{
			xs = ys = null;
			if (!aisacs.TryGetData(a, "GraphIndexes", out int go, out int gn)) return false;
			aisacs.TryGetData(a, "GraphTypeIndexes", out int to, out int tn);
			for (int g = 0; g * 2 + 1 < gn; g++)
			{
				// Graph type 0 is volume.
				if (tn > g && b[to + g] != 0) continue;
				int graph = AcbCommands.U16(b, go + g * 2);
				if (graph >= graphs.Rows) continue;
				if (!graphs.TryGetData(graph, "Controls", out int xo, out int xn) || !graphs.TryGetData(graph, "Destinations", out int yo, out int yn)) continue;
				int points = Math.Min(xn / 4, yn / 2);
				if (points == 0) continue;
				xs = new float[points];
				ys = new float[points];
				for (int p = 0; p < points; p++)
				{
					xs[p] = AcbCommands.F32(b, xo + p * 4);
					ys[p] = AcbCommands.U16(b, yo + p * 2) / 10000f;
				}
				return true;
			}
			return false;
		}

		/// <summary>A graph's value at x: linear between the points, flat beyond the ends; 1 without points.</summary>
		public static float GraphValue(float[] xs, float[] ys, float x)
		{
			if (xs == null || xs.Length == 0) return 1f;
			if (x <= xs[0]) return ys[0];
			for (int i = 1; i < xs.Length; i++)
			{
				if (x > xs[i]) continue;
				float span = xs[i] - xs[i - 1];
				float f = span > 0f ? (x - xs[i - 1]) / span : 1f;
				return ys[i - 1] + (ys[i] - ys[i - 1]) * f;
			}
			return ys[ys.Length - 1];
		}
	}

	/// <summary>The command lists of ACB and ACF tables: big-endian u16 code, u8 size, data.</summary>
	public static class AcbCommands
	{
		/// <summary>u32 category id (several in a row for several categories).</summary>
		public const int Category = 65;
		/// <summary>u16 volume in percent.</summary>
		public const int Volume = 87;
		/// <summary>u16 index into the string table (bus name), u16 send level in 1/10000.</summary>
		public const int BusSend = 111;

		public static IEnumerable<(int code, int offset, int size)> Read(byte[] b, int offset, int length)
		{
			int p = 0;
			while (p + 3 <= length)
			{
				int code = b[offset + p] << 8 | b[offset + p + 1];
				int size = b[offset + p + 2];
				p += 3;
				if (p + size > length) yield break;
				yield return (code, offset + p, size);
				p += size;
			}
		}

		public static int U16(byte[] b, int o) => b[o] << 8 | b[o + 1];
		public static uint U32(byte[] b, int o) => (uint)(b[o] << 24 | b[o + 1] << 16 | b[o + 2] << 8 | b[o + 3]);
		public static float F32(byte[] b, int o) => BitConverter.ToSingle(BitConverter.IsLittleEndian ? new[] { b[o + 3], b[o + 2], b[o + 1], b[o] } : new[] { b[o], b[o + 1], b[o + 2], b[o + 3] }, 0);
	}
}
