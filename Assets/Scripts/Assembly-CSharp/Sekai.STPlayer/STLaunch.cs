using System;
using UnityEngine;

namespace Sekai.STPlayer
{
	/// <summary>
	/// What the start panel asked OutGame to do. OutGameController hands control here instead of building the home screen:
	/// play an episode on the game's own story screen, then go back to the panel.
	/// </summary>
	public static class STLaunch
	{
		/// <summary>The episode OutGame starts once it is up.</summary>
		public static STEpisode Pending { get; private set; }

		/// <summary>The episode on screen, null on the panel.</summary>
		public static STEpisode Playing { get; private set; }

		/// <summary>The episode played last, null before the first.</summary>
		public static STEpisode Last { get; private set; }

		/// <summary>Why the last episode came back early (download error), shown by the panel; null when it ended normally.</summary>
		public static string LastError { get; set; }

		/// <summary>
		/// Play the next episode of the group once this one ends. Only the start value comes from the panel: in the story it
		/// is the game's own 連続再生 toggle, and the skip dialog's Next / Return (see Play).
		/// </summary>
		public static bool PlayNext { get; set; }

		private static AssetBundleManager Bundles => CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;

		public static void RequestPlay(STEpisode episode)
		{
			Pending = episode;
			LastError = null;
			CP.SingletonMonoBehaviour<SceneManager>.Instance.RequestScene(SceneManager.Scene.OutGame);
		}

		/// <summary>Stop the chain, story toggle included: the remote exit (the story screen reads the toggle as it closes).</summary>
		public static void StopChain()
		{
			PlayNext = false;
			if (ScreenManager.Instance.IsInstantiatedScreen(MenuScreenType.Scenario))
			{
				ScreenManager.Instance.GetLayerComponent<ScreenLayerScenario>(MenuScreenType.Scenario)?.EnableConsecutivePlayScenario(false);
			}
		}

		/// <summary>Leave the story the way its own close does (unloads the episode); straight to the panel otherwise.</summary>
		public static void Exit()
		{
			if (!ScreenManager.ExistsInstance)
			{
				BackToPanel();
				return;
			}
			StopChain();
			if (ScreenManager.Instance.IsActiveScreen(MenuScreenType.Scenario)) ScreenManager.Instance.RemoveScreen(MenuScreenType.Scenario);
			else BackToPanel();
		}

		public static void BackToPanel()
		{
			Pending = null;
			Playing = null;
			CP.SingletonMonoBehaviour<SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
		}

		/// <summary>Called by OutGameController.CreateScreen once OutGame is up.</summary>
		public static void OnOutGameReady()
		{
			STEpisode episode = Pending;
			Pending = null;
			if (episode == null)
			{
				BackToPanel();
				return;
			}
			try
			{
				Play(episode);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				string why = global::ReSekai.ReSekaiErrors.Describe(ex);
				LastError = "播放失败：" + (string.IsNullOrEmpty(why) ? ex.Message : why);
				BackToPanel();
			}
		}

		/// <summary>
		/// The game's start of a story (ScenarioUtility.PlayScenario; special stories as ScreenLayerHome does with
		/// SetupScenario(MasterSpecialStoryEpisode)). Left out: the read log, rewards and bookmarks (server side).
		/// The voice bundle is passed only when the manifest has it, as the game's existsVoice checks do.
		/// </summary>
		private static void Play(STEpisode episode)
		{
			Playing = Last = episode;
			// The game always comes to a story with a BGM playing or stopped (name ""); the panel plays none (name null).
			// Without this the story pushes its BGM over the null name and the exit pops it back: ArgumentNullException in
			// BGMPlayer.PopPlay, and the next exit brings the previous story's BGM back on the panel.
			CP.SingletonMonoBehaviour<SoundManager>.Instance.StopBGM(0f);
			ScreenManager.Instance.HideBackground(null, isPlayArea: false);
			ScreenManager.Instance.FadeOutLayer(DisplayLayerType.Layer_UI, 0f, 0.2f);
			ScreenManager.Instance.FadeOutLayer(DisplayLayerType.Layer_BG, 0f, 0.2f);
			ScreenManager.Instance.AddScreen(MenuScreenType.Scenario);
			ScreenLayerScenario layer = ScreenManager.Instance.GetLayerComponent<ScreenLayerScenario>(MenuScreenType.Scenario);
			layer.OnDownloadErrorEvent = () =>
			{
				LastError = "剧情资源下载失败";
				PlayNext = false;
			};
			if (episode.Msk != null)
			{
				// Story data made from the .msk; the first voice bundle turns voices on, the loader adds the others.
				if (episode.MskPath != null && System.IO.File.Exists(episode.MskPath))
				{
					// Edited in Studio since the list was made: play what the file says now.
					try { episode.Msk = Msk.MskFile.Read(episode.MskPath); }
					catch (Exception ex) { Debug.LogWarning("[Msk] " + episode.MskPath + ": " + ex.Message); }
				}
				Msk.MskSession msk = Msk.MskSession.Open(episode.Msk);
				foreach (string note in msk.Notes) Debug.LogWarning("[Msk] " + note);
				layer.ReSekaiAddScenarioData(msk.Data);
				string voice = msk.VoiceBundles.Count > 0 ? msk.VoiceBundles[0] : string.Empty;
				layer.SetupScenario(msk.ScenarioId, "msk", voice);
				layer.ExitSoundPlay = ScreenLayerScenario.ExitSoundPlayMode.Stop;
			}
			else if (episode.Special != null)
			{
				layer.SetupScenario(episode.Special);
			}
			else
			{
				string voice = !string.IsNullOrEmpty(episode.Voice) && Bundles.ExistsBundleFile(episode.Voice) ? episode.Voice : string.Empty;
				layer.SetupScenario(episode.ScenarioId, episode.Bundle, voice);
				// Stop the BGM on exit, as the game's special-story setup does: there is no BGM to go back to.
				layer.ExitSoundPlay = ScreenLayerScenario.ExitSoundPlayMode.Stop;
			}
			// The game's ConsecutiveScenarioPlayer: the menu's 連続再生 toggle, shown only when there is a next episode; with it
			// on, the skip-all dialog asks Next / Return / Cancel (Return turns it off), and the toggle decides whether the next
			// episode follows. Read once the screen has closed: "Return" sets it after starting the skip, and Unload keeps it.
			bool hasNext = episode.Next != null;
			layer.UseConsecutivePlayButton(hasNext);
			layer.EnableConsecutivePlayScenario(hasNext && PlayNext);
			layer.OnScenarioLayerExited = () =>
			{
				if (hasNext) PlayNext = layer.GetConsecutivePlayScenarioEnabled();
				Finished(episode);
			};
		}

		/// <summary>The story screen has closed: the next episode of the group when asked for, otherwise the panel.</summary>
		private static void Finished(STEpisode episode)
		{
			if (episode.Msk != null) Msk.MskSession.Close(Msk.MskSession.Current);
			STEpisode next = PlayNext && LastError == null ? episode.Next : null;
			if (next != null)
			{
				RequestPlay(next);
				return;
			}
			BackToPanel();
		}
	}
}
