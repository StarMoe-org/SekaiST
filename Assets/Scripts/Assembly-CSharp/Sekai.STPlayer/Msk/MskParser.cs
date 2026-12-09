using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Sekai.STPlayer.Msk
{
	/// <summary>
	/// Reads .msk text (written from the language reference: header directives, node blocks, beats). Throws
	/// <see cref="FormatException"/> with the line number on anything it cannot read.
	/// </summary>
	public static class MskParser
	{
		private enum T { Ident, Number, String, Sym, Newline, End }

		private struct Tok
		{
			public T Type;
			public string Text;
			public int Line;
			public override string ToString() => Type == T.String ? "\"" + Text + "\"" : Type == T.Newline ? "换行" : Text;
		}

		public static MskStory Parse(string source)
		{
			var tokens = Lex(source);
			var story = new MskStory();
			int p = 0;
			while (true)
			{
				SkipSeparators(tokens, ref p);
				if (tokens[p].Type == T.End) break;
				Tok head = tokens[p];
				if (head.Type == T.Sym && head.Text == "@")
				{
					List<Tok> st = Statement(tokens, ref p);
					Header(story, st);
					continue;
				}
				if (head.Type != T.Ident) throw Error(head, "这里应该是 @story、@var、@cast 或节点");
				switch (head.Text)
				{
					case "start":
						Start(story, Statement(tokens, ref p));
						break;
					case "scene":
					case "choice":
					case "condition":
						Block(story, tokens, ref p);
						break;
					case "end":
						End(story, Statement(tokens, ref p));
						break;
					default:
						throw Error(head, "不认识的语句 " + head.Text);
				}
			}
			if (story.StartId == null) throw new FormatException("没有 start 节点");
			return story;
		}

		// ------------------------------------------------------------------ lexer

		private static List<Tok> Lex(string s)
		{
			var list = new List<Tok>();
			int i = 0, line = 1;
			while (i < s.Length)
			{
				char c = s[i];
				if (c == '\n')
				{
					list.Add(new Tok { Type = T.Newline, Text = "\n", Line = line });
					line++;
					i++;
					continue;
				}
				if (c == ' ' || c == '\t' || c == '\r' || c == '﻿')
				{
					i++;
					continue;
				}
				if (c == '#' || (c == '/' && i + 1 < s.Length && s[i + 1] == '/'))
				{
					while (i < s.Length && s[i] != '\n') i++;
					continue;
				}
				if (c == '"')
				{
					var sb = new StringBuilder();
					int start = line;
					i++;
					while (true)
					{
						if (i >= s.Length) throw new FormatException($"第 {start} 行：字符串没有结束");
						char d = s[i++];
						if (d == '"') break;
						if (d == '\n') line++;
						if (d == '\\' && i < s.Length)
						{
							char e = s[i++];
							sb.Append(e == 'n' ? '\n' : e == 'r' ? '\r' : e == 't' ? '\t' : e);
							continue;
						}
						sb.Append(d);
					}
					list.Add(new Tok { Type = T.String, Text = sb.ToString(), Line = start });
					continue;
				}
				if (char.IsDigit(c) || (c == '-' && i + 1 < s.Length && char.IsDigit(s[i + 1]) && !PrevIsValue(list)))
				{
					// A number, unless letters follow (ids such as 001001_ichika01 or 01-ev).
					int j = i + (c == '-' ? 1 : 0);
					while (j < s.Length && char.IsDigit(s[j])) j++;
					if (j + 1 < s.Length && s[j] == '.' && char.IsDigit(s[j + 1]))
					{
						j++;
						while (j < s.Length && char.IsDigit(s[j])) j++;
					}
					if (c != '-' && j < s.Length && IsIdentChar(s, j))
					{
						int k = i;
						while (k < s.Length && IsIdentChar(s, k)) k++;
						list.Add(new Tok { Type = T.Ident, Text = s.Substring(i, k - i), Line = line });
						i = k;
						continue;
					}
					list.Add(new Tok { Type = T.Number, Text = s.Substring(i, j - i), Line = line });
					i = j;
					continue;
				}
				if (char.IsLetter(c) || c == '_')
				{
					int k = i;
					while (k < s.Length && IsIdentChar(s, k)) k++;
					list.Add(new Tok { Type = T.Ident, Text = s.Substring(i, k - i), Line = line });
					i = k;
					continue;
				}
				string two = i + 1 < s.Length ? s.Substring(i, 2) : null;
				if (two == "->" || two == "+=" || two == "-=" || two == "==" || two == "!=" || two == ">=" || two == "<=" || two == "..")
				{
					list.Add(new Tok { Type = T.Sym, Text = two, Line = line });
					i += 2;
					continue;
				}
				if ("{}[]()=,;:@<>".IndexOf(c) >= 0)
				{
					list.Add(new Tok { Type = T.Sym, Text = c.ToString(), Line = line });
					i++;
					continue;
				}
				throw new FormatException($"第 {line} 行：不认识的字符 {c}");
			}
			list.Add(new Tok { Type = T.End, Text = "(结尾)", Line = line });
			return list;
		}

		private static bool IsIdentChar(string s, int i)
		{
			char c = s[i];
			if (char.IsLetterOrDigit(c) || c == '_') return true;
			// '-' belongs to the id unless it starts -> or -=.
			return c == '-' && !(i + 1 < s.Length && (s[i + 1] == '>' || s[i + 1] == '='));
		}

		/// <summary>After a value a '-' is an operator, not a sign.</summary>
		private static bool PrevIsValue(List<Tok> list) => list.Count > 0 && (list[list.Count - 1].Type == T.Number || list[list.Count - 1].Type == T.Ident);

		// ------------------------------------------------------------------ statements

		private static void SkipSeparators(List<Tok> t, ref int p)
		{
			while (t[p].Type == T.Newline || (t[p].Type == T.Sym && t[p].Text == ";")) p++;
		}

		/// <summary>Tokens up to the end of the statement: a newline or ';' outside brackets, or a '}' that closes the block.</summary>
		private static List<Tok> Statement(List<Tok> t, ref int p)
		{
			var st = new List<Tok>();
			int depth = 0;
			while (true)
			{
				Tok k = t[p];
				if (k.Type == T.End) break;
				if (depth == 0 && (k.Type == T.Newline || (k.Type == T.Sym && (k.Text == ";" || k.Text == "}")))) break;
				if (k.Type == T.Sym && (k.Text == "[" || k.Text == "(")) depth++;
				if (k.Type == T.Sym && (k.Text == "]" || k.Text == ")")) depth--;
				st.Add(k);
				p++;
			}
			return st;
		}

		private static FormatException Error(Tok at, string message) => new FormatException($"第 {at.Line} 行：{message}（{at}）");

		private static FormatException Error(List<Tok> st, string message) => st.Count > 0 ? Error(st[0], message) : new FormatException(message);

		private sealed class Reader
		{
			private readonly List<Tok> t;
			public int P;

			public Reader(List<Tok> tokens, int start = 0)
			{
				t = tokens;
				P = start;
			}

			public bool Done => P >= t.Count;
			public Tok Peek => P < t.Count ? t[P] : new Tok { Type = T.End, Text = "(行尾)", Line = t.Count > 0 ? t[t.Count - 1].Line : 0 };
			public Tok Next() => P < t.Count ? t[P++] : Peek;

			public bool Is(string text) => !Done && (t[P].Type == T.Sym || t[P].Type == T.Ident) && t[P].Text == text;

			public bool Accept(string text)
			{
				if (!Is(text)) return false;
				P++;
				return true;
			}

			public void Expect(string text)
			{
				if (!Accept(text)) throw Error(Peek, "这里应该是 " + text);
			}

			public string Ident()
			{
				Tok k = Next();
				if (k.Type != T.Ident && k.Type != T.Number) throw Error(k, "这里应该是名字");
				return k.Text;
			}

			public string Str()
			{
				Tok k = Next();
				if (k.Type != T.String) throw Error(k, "这里应该是 \"文字\"");
				return k.Text;
			}

			public bool IsString => !Done && t[P].Type == T.String;
			public bool IsNumber => !Done && t[P].Type == T.Number;

			public float Num()
			{
				Tok k = Next();
				if (k.Type != T.Number) throw Error(k, "这里应该是数字");
				return float.Parse(k.Text, CultureInfo.InvariantCulture);
			}

			/// <summary>The value after '=': a string, number, true/false or a name.</summary>
			public string Value()
			{
				Tok k = Next();
				if (k.Type == T.String || k.Type == T.Number || k.Type == T.Ident) return k.Text;
				throw Error(k, "这里应该是值");
			}

			/// <summary>A run of tokens between matching brackets (the opening one already read).</summary>
			public List<Tok> Group(string open, string close)
			{
				var inner = new List<Tok>();
				int depth = 1;
				while (true)
				{
					if (Done) throw Error(Peek, "缺少 " + close);
					Tok k = Next();
					if (k.Type == T.Sym && k.Text == open) depth++;
					if (k.Type == T.Sym && k.Text == close && --depth == 0) break;
					inner.Add(k);
				}
				return inner;
			}

			public Tok At => Peek;
			public int Count => t.Count;
			public string TextAt(int i) => t[i].Text;
		}

		/// <summary>Splits tokens at ';', ',' or newlines (outside brackets), dropping empty parts.</summary>
		private static List<List<Tok>> Split(List<Tok> tokens, bool commas)
		{
			var parts = new List<List<Tok>>();
			var cur = new List<Tok>();
			int depth = 0;
			foreach (Tok k in tokens)
			{
				if (k.Type == T.Sym && (k.Text == "[" || k.Text == "(")) depth++;
				if (k.Type == T.Sym && (k.Text == "]" || k.Text == ")")) depth--;
				if (depth == 0 && (k.Type == T.Newline || (k.Type == T.Sym && (k.Text == ";" || (commas && k.Text == ",")))))
				{
					if (cur.Count > 0) parts.Add(cur);
					cur = new List<Tok>();
					continue;
				}
				if (k.Type != T.Newline) cur.Add(k);
			}
			if (cur.Count > 0) parts.Add(cur);
			return parts;
		}

		// ------------------------------------------------------------------ header

		private static void Header(MskStory story, List<Tok> st)
		{
			var r = new Reader(st);
			r.Expect("@");
			string what = r.Ident();
			switch (what)
			{
				case "story":
					story.Title = r.Str();
					while (!r.Done)
					{
						string key = r.Ident();
						r.Expect("=");
						string value = r.Value();
						if (key == "region") story.Region = value;
						else if (key == "id") story.Id = value;
						else if (key == "author") story.Author = value;
						else if (key == "summary") story.Summary = value;
					}
					break;
				case "var":
				{
					var v = new MskVar { Id = r.Ident() };
					r.Expect(":");
					string type = r.Ident();
					v.IsBool = type == "boolean";
					if (!v.IsBool && type != "number") throw Error(st, "变量类型只能是 number 或 boolean");
					r.Expect("=");
					string init = r.Value();
					if (v.IsBool) v.Flag = init == "true";
					else v.Number = double.Parse(init, CultureInfo.InvariantCulture);
					if (r.IsString) v.Name = r.Str();
					story.Vars.Add(v);
					break;
				}
				case "cast":
				{
					var c = new MskCast { Key = r.Ident(), Name = r.Str() };
					while (!r.Done)
					{
						string key = r.Ident();
						r.Expect("=");
						string value = r.Value();
						if (key == "model") c.Model = value;
						else if (key == "char") int.TryParse(value, out c.CharacterId);
					}
					if (string.IsNullOrEmpty(c.Model)) throw Error(st, "@cast 要有 model=");
					story.Cast.Add(c);
					break;
				}
				default:
					throw Error(st, "不认识的 @" + what);
			}
		}

		// ------------------------------------------------------------------ nodes

		/// <summary>Optional "title" and @pos(x, y) after a node id.</summary>
		private static void NodeTail(Reader r, MskNode node)
		{
			if (r.IsString) node.Title = r.Str();
			if (r.Is("@"))
			{
				r.Next();
				r.Ident(); // pos
				r.Expect("(");
				r.Group("(", ")");
			}
		}

		private static void Add(MskStory story, MskNode node, Tok at)
		{
			if (story.Nodes.ContainsKey(node.Id)) throw Error(at, "节点 id 重复：" + node.Id);
			story.Nodes[node.Id] = node;
			story.Order.Add(node);
		}

		private static void Start(MskStory story, List<Tok> st)
		{
			var r = new Reader(st);
			r.Expect("start");
			var node = new MskNode { Id = "start", Type = MskNodeType.Start };
			if (r.Accept("id"))
			{
				r.Expect("=");
				node.Id = r.Ident();
			}
			NodeTail(r, node);
			if (r.Accept("->")) node.Next = r.Ident();
			Add(story, node, st[0]);
			story.StartId = node.Id;
		}

		private static void End(MskStory story, List<Tok> st)
		{
			var r = new Reader(st);
			r.Expect("end");
			var node = new MskEnd { Id = r.Ident(), Type = MskNodeType.End };
			if (r.IsString) node.Title = r.Str();
			while (!r.Done)
			{
				if (r.Accept("subtitle"))
				{
					r.Expect("=");
					node.Subtitle = r.Str();
				}
				else if (r.Is("@")) NodeTail(r, node);
				else throw Error(r.At, "end 节点不认识的写法");
			}
			Add(story, node, st[0]);
		}

		/// <summary>scene / choice / condition: head, { body }, optional -> target after the brace.</summary>
		private static void Block(MskStory story, List<Tok> t, ref int p)
		{
			Tok head = t[p];
			// Head up to '{'.
			var headTokens = new List<Tok>();
			int depth = 0;
			while (!(depth == 0 && t[p].Type == T.Sym && t[p].Text == "{"))
			{
				if (t[p].Type == T.End) throw Error(head, "缺少 {");
				if (t[p].Type == T.Sym && t[p].Text == "(") depth++;
				if (t[p].Type == T.Sym && t[p].Text == ")") depth--;
				if (t[p].Type != T.Newline) headTokens.Add(t[p]);
				p++;
			}
			p++; // {
			var body = new List<List<Tok>>();
			while (true)
			{
				SkipSeparators(t, ref p);
				if (t[p].Type == T.End) throw Error(head, "缺少 }");
				if (t[p].Type == T.Sym && t[p].Text == "}")
				{
					p++;
					break;
				}
				List<Tok> st = Statement(t, ref p);
				if (st.Count > 0) body.Add(st);
			}
			string after = null;
			if (t[p].Type == T.Sym && t[p].Text == "->")
			{
				p++;
				after = t[p++].Text;
			}

			var r = new Reader(headTokens);
			string kind = r.Ident();
			MskNode node;
			if (kind == "scene") node = Scene(r.Ident(), body);
			else if (kind == "choice") node = Choice(r.Ident(), body);
			else node = Condition(r.Ident(), body);
			NodeTail(r, node);
			if (after != null) node.Next = after;
			Add(story, node, head);
		}

		private static MskScene Scene(string id, List<List<Tok>> body)
		{
			var scene = new MskScene { Id = id, Type = MskNodeType.Scene };
			foreach (List<Tok> st in body)
			{
				var r = new Reader(st);
				string word = r.Is("->") ? "->" : r.Ident();
				switch (word)
				{
					case "->":
						r.Next();
						scene.Next = r.Ident();
						break;
					case "bg":
					{
						string mode = r.Ident();
						scene.BackgroundSet = mode != "inherit";
						scene.Background = mode == "set" ? r.Str() : mode == "clear" ? string.Empty : null;
						break;
					}
					case "bgm":
					{
						string mode = r.Ident();
						scene.BgmSet = mode != "inherit";
						if (mode == "play")
						{
							scene.Bgm = r.Str();
							if (r.Accept("vol"))
							{
								r.Expect("=");
								scene.BgmVolume = r.Num();
							}
						}
						else if (mode == "stop") scene.Bgm = string.Empty;
						break;
					}
					case "place":
					{
						string mode = r.Ident();
						scene.PlaceSet = mode != "inherit";
						scene.Place = mode == "set" ? r.Str() : mode == "hide" ? string.Empty : null;
						break;
					}
					case "transition":
						scene.Transition = r.Ident();
						if (r.IsNumber) scene.TransitionDuration = r.Num();
						break;
					case "cast":
						CastSlot(scene, r);
						break;
					default:
						r.P--;
						scene.Beats.Add(Beat(r, st));
						break;
				}
			}
			return scene;
		}

		private static void CastSlot(MskScene scene, Reader r)
		{
			string mode = r.Ident();
			if (mode == "inherit") return;
			scene.CastSet = new List<MskActor>();
			if (mode == "clear") return;
			if (mode != "set") throw Error(r.At, "cast 只能 set / inherit / clear");
			while (!r.Done && !r.Is("["))
			{
				string word = r.Ident();
				if (word == "fixed") scene.CastFixed = true;
				else if (word == "afterTelop") scene.CastAfterTelop = true;
				else if (word == "instant") scene.CastInstant = true;
				else if (word == "delay")
				{
					r.Expect("=");
					scene.CastDelay = r.Num();
				}
				else if (word == "dur")
				{
					r.Expect("=");
					scene.CastDuration = r.Num();
				}
				else throw Error(r.At, "cast set 不认识的写法 " + word);
			}
			r.Expect("[");
			foreach (List<Tok> item in Split(r.Group("[", "]"), true))
			{
				var ir = new Reader(item);
				var actor = new MskActor { CastKey = ir.Ident() };
				ActorOptions(ir, actor);
				scene.CastSet.Add(actor);
			}
		}

		/// <summary>at/to slot and key=value / flag options of an actor.</summary>
		private static void ActorOptions(Reader r, MskActor a)
		{
			while (!r.Done)
			{
				string word = r.Ident();
				switch (word)
				{
					case "at":
					case "to":
						a.Slot = r.Ident();
						break;
					case "lock":
					case "mirror":
					{
						bool on = true;
						if (r.Accept("=")) on = r.Value() != "false";
						if (word == "lock") a.Lock = on;
						else a.Mirror = on;
						break;
					}
					case "overlap":
						a.Overlap = true;
						break;
					case "instant":
						a.Instant = true;
						break;
					case "parallel":
						break;
					default:
					{
						r.Expect("=");
						string v = r.Value();
						switch (word)
						{
							case "x": a.X = F(v); break;
							case "y": a.Y = F(v); break;
							case "scale": a.Scale = F(v); break;
							case "z": a.Z = (int)F(v); break;
							case "motion": a.Motion = v; break;
							case "facial": a.Facial = v; break;
							case "dur": a.Duration = F(v); break;
							case "delay": a.Delay = F(v); break;
						}
						break;
					}
				}
			}
		}

		private static float F(string v) => float.Parse(v, CultureInfo.InvariantCulture);

		private static MskBeat Beat(Reader r, List<Tok> st)
		{
			string word = r.Ident();
			var beat = new MskBeat();
			switch (word)
			{
				case "talk":
					beat.Kind = MskBeatKind.Talk;
					if (r.IsString)
					{
						beat.SpeakerName = r.Str();
					}
					else
					{
						beat.SpeakerKey = r.Ident();
						if (r.Accept("as")) beat.SpeakerName = r.Str();
					}
					beat.Body = r.Str();
					while (!r.Done)
					{
						string opt = r.Ident();
						if (opt == "react")
						{
							r.Expect("(");
							var rr = new Reader(r.Group("(", ")"));
							var reaction = new MskReaction { CastKey = rr.Ident() };
							while (!rr.Done)
							{
								string k = rr.Ident();
								rr.Expect("=");
								string v = rr.Value();
								if (k == "motion") reaction.Motion = v;
								else if (k == "facial") reaction.Facial = v;
							}
							beat.Reactions.Add(reaction);
						}
						else if (opt == "voice")
						{
							r.Expect("(");
							beat.Voice = Voice(r.Group("(", ")"));
						}
						else
						{
							r.Expect("=");
							string v = r.Value();
							if (opt == "motion") beat.Motion = v;
							else if (opt == "facial") beat.Facial = v;
							else if (opt == "se") beat.Se = v;
							else if (opt == "seVol") beat.SeVolume = F(v);
						}
					}
					break;
				case "narration":
					beat.Kind = MskBeatKind.Narration;
					beat.Body = r.Str();
					SeOptions(r, beat);
					break;
				case "telop":
					beat.Kind = MskBeatKind.Telop;
					beat.Body = r.Str();
					while (!r.Done)
					{
						string k = r.Ident();
						r.Expect("=");
						string v = r.Value();
						if (k == "actors") beat.Actors = v;
						else if (k == "pos") beat.Position = v;
					}
					break;
				case "stage":
					beat.Kind = MskBeatKind.Stage;
					Stage(r, beat);
					break;
				case "cue":
					beat.Kind = MskBeatKind.Cue;
					beat.CueType = r.Ident();
					if (beat.CueType == "se")
					{
						beat.Se = r.Str();
						if (r.Accept("vol"))
						{
							r.Expect("=");
							beat.SeVolume = r.Num();
						}
					}
					else
					{
						if (beat.CueType == "flash" && !r.Done && !r.IsNumber) beat.Color = r.Ident();
						if (r.IsNumber) beat.Duration = r.Num();
					}
					break;
				case "set":
					beat.Kind = MskBeatKind.Set;
					beat.Ops.AddRange(VarOps(new Reader(new List<Tok>(st.GetRange(r.P, st.Count - r.P)))));
					break;
				default:
					throw Error(st, "不认识的语句 " + word);
			}
			return beat;
		}

		private static void SeOptions(Reader r, MskBeat beat)
		{
			while (!r.Done)
			{
				string k = r.Ident();
				r.Expect("=");
				string v = r.Value();
				if (k == "se") beat.Se = v;
				else if (k == "seVol") beat.SeVolume = F(v);
			}
		}

		private static void Stage(Reader r, MskBeat beat)
		{
			string action = r.Ident();
			if (action == "sync")
			{
				r.Expect("[");
				var items = Split(r.Group("[", "]"), false);
				var wave = new MskActor();
				var rest = new List<Tok>();
				while (!r.Done) rest.Add(r.Next());
				if (rest.Exists(k => k.Text == "parallel")) beat.Parallel = true;
				ActorOptions(new Reader(rest), wave);
				foreach (List<Tok> item in items)
				{
					var ir = new Reader(item);
					var a = new MskActor { Action = ir.Ident(), CastKey = ir.Ident() };
					ActorOptions(ir, a);
					if (a.Duration == null) a.Duration = wave.Duration;
					if (a.Delay == null) a.Delay = wave.Delay;
					a.Instant |= wave.Instant;
					beat.Stage.Add(a);
				}
				return;
			}
			var actor = new MskActor { Action = action, CastKey = r.Ident() };
			for (int i = r.P; i < r.Count; i++)
			{
				if (r.TextAt(i) == "parallel") beat.Parallel = true;
			}
			ActorOptions(r, actor);
			beat.Stage.Add(actor);
		}

		private static MskVoice Voice(List<Tok> inner)
		{
			var r = new Reader(inner);
			var v = new MskVoice { Kind = r.Ident() };
			r.Expect(":");
			v.ScenarioId = r.Ident();
			r.Expect(":");
			v.VoiceId = r.Ident();
			if (r.Accept("["))
			{
				if (r.IsNumber) v.Start = r.Num();
				r.Expect("..");
				if (r.IsNumber) v.End = r.Num();
				r.Expect("]");
			}
			if (r.Accept("@")) v.Region = r.Ident();
			return v;
		}

		private static List<MskVarOp> VarOps(Reader r)
		{
			var ops = new List<MskVarOp>();
			while (!r.Done)
			{
				var op = new MskVarOp { Var = r.Ident() };
				if (r.Accept("toggle")) op.Op = "toggle";
				else
				{
					Tok k = r.Next();
					if (k.Text != "+=" && k.Text != "-=" && k.Text != "=") throw Error(k, "变量操作只能是 += -= = toggle");
					op.Op = k.Text;
					op.Value = r.Value();
				}
				ops.Add(op);
				r.Accept(",");
			}
			return ops;
		}

		private static MskCondition ConditionExpr(Reader r)
		{
			var c = new MskCondition { Var = r.Ident() };
			Tok k = r.Next();
			if (k.Type != T.Sym || Array.IndexOf(new[] { "==", "!=", ">", ">=", "<", "<=" }, k.Text) < 0) throw Error(k, "比较只能是 == != > >= < <=");
			c.Op = k.Text;
			c.Value = r.Value();
			return c;
		}

		private static MskChoice Choice(string id, List<List<Tok>> body)
		{
			var node = new MskChoice { Id = id, Type = MskNodeType.Choice };
			foreach (List<Tok> st in body)
			{
				var r = new Reader(st);
				var o = new MskOption { Id = "opt" + (node.Options.Count + 1) };
				if (!r.IsString)
				{
					o.Id = r.Ident();
					r.Expect(":");
				}
				o.Text = r.Str();
				while (!r.Done && !r.Is("->"))
				{
					if (r.Accept("if")) o.Condition = ConditionExpr(r);
					else if (r.Accept("["))
					{
						o.Effects.AddRange(VarOps(new Reader(r.Group("[", "]"))));
					}
					else throw Error(r.At, "选项不认识的写法");
				}
				r.Expect("->");
				o.Next = r.Ident();
				node.Options.Add(o);
			}
			return node;
		}

		private static MskConditionNode Condition(string id, List<List<Tok>> body)
		{
			var node = new MskConditionNode { Id = id, Type = MskNodeType.Condition };
			foreach (List<Tok> st in body)
			{
				var r = new Reader(st);
				if (r.Accept("else"))
				{
					r.Expect("->");
					node.Else = r.Ident();
					continue;
				}
				var rule = new MskRule { Id = "rule" + (node.Rules.Count + 1) };
				if (!r.Is("if"))
				{
					rule.Id = r.Ident();
					r.Expect(":");
				}
				r.Expect("if");
				rule.Condition = ConditionExpr(r);
				if (r.IsString) rule.Label = r.Str();
				r.Expect("->");
				rule.Next = r.Ident();
				node.Rules.Add(rule);
			}
			return node;
		}
	}
}
