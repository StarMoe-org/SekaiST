using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CriWare.CriMana;
using UnityEngine;

namespace ReSekai.Audio
{
	/// <summary>
	/// CRI movies (Mana) while <see cref="VirtualAtom"/> is active: the picture follows the frame clock (manual timer,
	/// one frame step per engine frame), the movie's own sound is muted, and its start, pauses and stop are kept so
	/// <see cref="AtomMixdown"/> adds the movie's audio track at the same times. Called from small hooks in
	/// CriWare.CriMana.Player (both the SDK and the game-wrapper branches).
	/// </summary>
	public static class VirtualMana
	{
		public sealed class Movie
		{
			public string Path;
			/// <summary>The movie's main audio stream (ADX or HCA), read when it started; null when it has none.</summary>
			public byte[] Audio;
			/// <summary>Virtual time of movie time 0 (-1 until the first frame plays).</summary>
			public double StartAt = -1;
			public readonly List<KeyValuePair<double, double>> Pauses = new List<KeyValuePair<double, double>>();
			public double PausedAt = -1;
			public double StopAt = -1;
			public bool Loop;
			public float Volume = 1f;
		}

		private sealed class State
		{
			public string Path;
			public float Volume = 1f;
			public bool Loop;
			public bool Manual;
			public Player.TimerType SavedTimer = Player.TimerType.Audio;
			public Movie Current;
		}

		private static readonly ConditionalWeakTable<Player, State> states = new ConditionalWeakTable<Player, State>();
		private static readonly List<Movie> log = new List<Movie>();

		public static IReadOnlyList<Movie> Log => log;

		/// <summary>Movies whose picture is moving now (the recorder keeps real-time pace for the decoder meanwhile).</summary>
		public static int Playing
		{
			get
			{
				int n = 0;
				foreach (Movie m in log)
				{
					if (m.StopAt < 0 && m.PausedAt < 0) n++;
				}
				return n;
			}
		}

		internal static void Clear() => log.Clear();

		private static State Of(Player p) => states.GetValue(p, _ => new State());

		public static void OnSetFile(Player p, string path) => Of(p).Path = path;
		public static void OnLoop(Player p, bool loop) => Of(p).Loop = loop;

		/// <summary>The volume to pass on: the movie's own sound stays silent while recording (it is mixed in afterwards).</summary>
		public static float OnSetVolume(Player p, float volume)
		{
			Of(p).Volume = volume;
			return VirtualAtom.Active ? 0f : volume;
		}

		/// <summary>Prepare / Start: while recording, switch the player to the manual timer before it starts.</summary>
		public static void OnPrepareOrStart(Player p, bool start)
		{
			State st = Of(p);
			if (!VirtualAtom.Active)
			{
				if (st.Manual)
				{
					st.Manual = false;
					p.SetMasterTimerType(st.SavedTimer);
					p.SetVolume(st.Volume);
				}
				return;
			}
			if (!st.Manual)
			{
				st.Manual = true;
				st.SavedTimer = p.timerType;
				p.SetMasterTimerType(Player.TimerType.Manual);
				int fps = (int)Math.Round(1.0 / VirtualAtom.StepSec);
				p.SetManualTimerUnit(1, (ulong)Math.Max(1, fps));
				p.SetVolume(st.Volume);
			}
			if (!start || (st.Current != null && st.Current.StopAt < 0)) return;
			var movie = new Movie { Path = st.Path, Volume = st.Volume, Loop = st.Loop };
			try
			{
				if (!string.IsNullOrEmpty(st.Path)) movie.Audio = UsmAudio.Extract(System.IO.File.ReadAllBytes(st.Path));
			}
			catch (Exception ex)
			{
				Debug.LogWarning($"[VirtualMana] movie {st.Path} unreadable, its sound is left out: {ex.Message}");
			}
			st.Current = movie;
			log.Add(movie);
		}

		/// <summary>Update: true when handled here (manual timer: one frame step per engine frame while not paused).</summary>
		public static bool OnUpdate(Player p)
		{
			if (!states.TryGetValue(p, out State st) || !st.Manual) return false;
			// The timer moves only while the picture plays (not while preparing or paused): movie time 0 is the first frame.
			if (p.status == Player.Status.Playing && !p.IsPaused()) p.UpdateWithManualTimeAdvanced();
			else p.InternalUpdate();
			Movie m = st.Current;
			if (m != null && m.StartAt < 0 && m.StopAt < 0 && p.status == Player.Status.Playing)
				m.StartAt = VirtualAtom.Now - p.GetTime() / 1e6;
			if (m != null && m.StopAt < 0 && p.status == Player.Status.PlayEnd) m.StopAt = VirtualAtom.Now;
			return true;
		}

		public static void OnPause(Player p, bool pause)
		{
			if (!states.TryGetValue(p, out State st) || st.Current == null || st.Current.StopAt >= 0) return;
			Movie m = st.Current;
			double now = VirtualAtom.Now;
			if (pause && m.PausedAt < 0) m.PausedAt = now;
			else if (!pause && m.PausedAt >= 0)
			{
				m.Pauses.Add(new KeyValuePair<double, double>(m.PausedAt, now));
				m.PausedAt = -1;
			}
		}

		public static void OnStop(Player p)
		{
			if (states.TryGetValue(p, out State st) && st.Current != null && st.Current.StopAt < 0) st.Current.StopAt = VirtualAtom.Now;
		}
	}
}
