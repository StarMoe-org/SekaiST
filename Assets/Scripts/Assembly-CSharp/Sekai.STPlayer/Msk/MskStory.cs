using System.Collections.Generic;

namespace Sekai.STPlayer.Msk
{
	/// <summary>
	/// A MoeSekai Script (.msk) story, the format Moesekai Story Studio writes: header, cast, variables and a graph of
	/// start / scene / choice / condition / end nodes. Written from the published language reference.
	/// </summary>
	public sealed class MskStory
	{
		public string Title = string.Empty;
		public string Region = "jp";
		public string Id;
		public string Author;
		public string Summary;
		public readonly List<MskVar> Vars = new List<MskVar>();
		public readonly List<MskCast> Cast = new List<MskCast>();
		public readonly Dictionary<string, MskNode> Nodes = new Dictionary<string, MskNode>();
		/// <summary>Nodes in the order they were written.</summary>
		public readonly List<MskNode> Order = new List<MskNode>();
		public string StartId;

		public MskCast FindCast(string key)
		{
			foreach (MskCast c in Cast)
			{
				if (c.Key == key) return c;
			}
			return null;
		}

		public MskVar FindVar(string idOrName)
		{
			foreach (MskVar v in Vars)
			{
				if (v.Id == idOrName) return v;
			}
			foreach (MskVar v in Vars)
			{
				if (v.Name == idOrName) return v;
			}
			return null;
		}
	}

	public sealed class MskVar
	{
		public string Id;
		public bool IsBool;
		public double Number;
		public bool Flag;
		public string Name;
	}

	public sealed class MskCast
	{
		public string Key;
		public string Name;
		public string Model;
		/// <summary>Game character id (1..26 and up), 0 when not given.</summary>
		public int CharacterId;
	}

	public enum MskNodeType { Start, Scene, Choice, Condition, End }

	public class MskNode
	{
		public string Id;
		public MskNodeType Type;
		public string Title = string.Empty;
		/// <summary>Start and scene: the next node.</summary>
		public string Next;
	}

	public sealed class MskScene : MskNode
	{
		/// <summary>null: inherit; "": clear; else the background asset.</summary>
		public string Background;
		public bool BackgroundSet;
		/// <summary>BGM: inherit when not set; Bgm "" with BgmSet stops it.</summary>
		public string Bgm;
		public bool BgmSet;
		public float BgmVolume = 0.75f;
		public string Place;
		public bool PlaceSet;
		public string Transition = "none";
		public float TransitionDuration = 0.4f;
		/// <summary>null: inherit; else the actors (empty: clear).</summary>
		public List<MskActor> CastSet;
		public bool CastFixed;
		public bool CastAfterTelop;
		public float CastDelay;
		public float CastDuration = -1f;
		public bool CastInstant;
		public readonly List<MskBeat> Beats = new List<MskBeat>();
	}

	public sealed class MskOption
	{
		public string Id;
		public string Text;
		public MskCondition Condition;
		public readonly List<MskVarOp> Effects = new List<MskVarOp>();
		public string Next;
	}

	public sealed class MskChoice : MskNode
	{
		public readonly List<MskOption> Options = new List<MskOption>();
	}

	public sealed class MskRule
	{
		public string Id;
		public string Label;
		/// <summary>null for else.</summary>
		public MskCondition Condition;
		public string Next;
	}

	public sealed class MskConditionNode : MskNode
	{
		public readonly List<MskRule> Rules = new List<MskRule>();
		public string Else;
	}

	public sealed class MskEnd : MskNode
	{
		public string Subtitle;
	}

	public sealed class MskCondition
	{
		public string Var;
		public string Op;
		/// <summary>Number or bool, as written.</summary>
		public string Value;
	}

	public sealed class MskVarOp
	{
		public string Var;
		/// <summary>"+=", "-=", "=" or "toggle".</summary>
		public string Op;
		public string Value;
	}

	/// <summary>An actor in a cast set or a stage action.</summary>
	public sealed class MskActor
	{
		public string Action; // cast set: null; stage: enter / move / pose / exit
		public string CastKey;
		public string Slot;
		public float? X;
		public float? Y;
		public float? Scale;
		public int? Z;
		public bool? Lock;
		public bool? Mirror;
		public bool Overlap;
		public string Motion;
		public string Facial;
		public float? Duration;
		public float? Delay;
		public bool Instant;
	}

	public enum MskBeatKind { Talk, Narration, Telop, Stage, Cue, Set }

	public sealed class MskVoice
	{
		public string Kind = "story";
		public string ScenarioId;
		public string VoiceId;
		public string Region;
		public float? Start;
		public float? End;
	}

	public sealed class MskReaction
	{
		public string CastKey;
		public string Motion;
		public string Facial;
	}

	public sealed class MskBeat
	{
		public MskBeatKind Kind;
		// talk
		public string SpeakerKey;
		public string SpeakerName;
		public string Body;
		public string Motion;
		public string Facial;
		public readonly List<MskReaction> Reactions = new List<MskReaction>();
		public MskVoice Voice;
		public string Se;
		public float SeVolume = 1f;
		// telop
		public string Actors;
		public string Position;
		// stage: one item, or several for sync
		public readonly List<MskActor> Stage = new List<MskActor>();
		public bool Parallel;
		// cue: se / flash / shake / wait
		public string CueType;
		public string Color;
		public float? Duration;
		// set
		public readonly List<MskVarOp> Ops = new List<MskVarOp>();
	}
}
