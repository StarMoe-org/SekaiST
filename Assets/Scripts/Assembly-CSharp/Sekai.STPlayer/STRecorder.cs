using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using ReSekai;
using ReSekai.Audio;
using UnityEngine;
using UnityEngine.Rendering;
using Debug = UnityEngine.Debug;

namespace Sekai.STPlayer
{
	/// <summary>
	/// One-pass story recording that does not wait for the sound engine. The story plays in auto mode, one fixed
	/// step per video frame, as fast as the machine renders; CRI playback is virtual (<see cref="VirtualAtom"/>), so voices,
	/// BGM and SE follow the same step, lip sync reads the decoded voices, and the mix is rendered from the cue
	/// sheets once the episode ends. Frames go to the encoder while rendering; the sound is muxed in at the end.
	/// Started from the command line (-record), the remote tool record_story or the panel.
	/// </summary>
	public sealed class STRecorder : MonoBehaviour
	{
		private const int MaxReadbacksInFlight = 3;
		private const float StartTimeoutSec = 900f;

		public sealed class Options
		{
			public STEpisode Episode;
			/// <summary>
			/// Output .mp4; empty for Videos/&lt;product&gt;/&lt;name&gt;.mp4. Android: only the name counts, the video goes
			/// to the gallery (Movies/&lt;product&gt;); when done this holds where it went.
			/// </summary>
			public string Output;
			public int Fps = 30;
			/// <summary>Quit the app when done (command line), exit code 0 on success.</summary>
			public bool Quit;
			/// <summary>Test aid: keep the mix (.wav) and log the story line of every frame (.trace.csv).</summary>
			public bool Trace;
			/// <summary>The story's choices (.msk or game story), option numbers from 1 in order; after these (or without) the first option.</summary>
			public int[] Choices;
		}

		/// <summary>Recording works on this platform (desktop, with ffmpeg found at start).</summary>
#if UNITY_STANDALONE || UNITY_EDITOR || UNITY_ANDROID
		public static bool Supported => true;
#else
		public static bool Supported => false;
#endif

		/// <summary>The recording in progress, or null.</summary>
		public static STRecorder Current { get; private set; }

		/// <summary>
		/// Below High quality the game draws a story MV's main camera on even frames and its sub cameras on odd ones
		/// (30 fps each at its 60). A 30 fps recording would keep only every other picture, so there every frame draws both.
		/// </summary>
		public static bool DrawHalfRateCamera(bool oddFrames)
		{
			if (Current != null && Current.options != null && Current.options.Fps <= 30) return true;
			return (Time.frameCount & 1) == (oddFrames ? 1 : 0);
		}

		/// <summary>
		/// A game story's choice while recording (.msk stories answer through their session): the next given option,
		/// then the first. False when no recording runs.
		/// </summary>
		public static bool TryChooseStoryOption(int count, out int index)
		{
			index = 0;
			STRecorder r = Current;
			if (r == null || r.options?.Episode == null || r.options.Episode.Msk != null) return false;
			if (r.storyChoices.Count > 0) index = r.storyChoices.Dequeue() - 1;
			index = Mathf.Clamp(index, 0, Math.Max(0, count - 1));
			return true;
		}

		/// <summary>Path of the last finished video, or the error that stopped it ("错误：…").</summary>
		public static string LastResult { get; private set; }

		public string Status { get; private set; } = "准备录制…";
		public STEpisode Episode => options.Episode;
		public int CapturedFrames => captured;
		public double SpeedVsRealtime { get; private set; }

		private Options options;
		private readonly Queue<int> storyChoices = new Queue<int>();
		private ReSekaiFrameSink sink;
		private Material captureMaterial;
		private RenderTexture screenTarget;
		private RenderTexture flipTarget;
		private RenderTexture captureTarget;
		private readonly Queue<Readback> readbacks = new Queue<Readback>();
		private int captured;
		/// <summary>Main-thread time spent waiting for the GPU readback or the encoder.</summary>
		private readonly Stopwatch waitReadback = new Stopwatch();
		private readonly Stopwatch waitEncoder = new Stopwatch();
		private bool cancelRequested;
		private bool timeTaken;
		private float savedCaptureDelta;
		private int savedTargetFrameRate;
		private int savedVSync;
		private float savedMaxDelta;

		private sealed class Readback
		{
			public AsyncGPUReadbackRequest Request;
			public int Index;
			public byte[] Data;
			public bool Done;
			private readonly ReSekaiFrameSink sink;

			public Readback(ReSekaiFrameSink sink) => this.sink = sink;

			public void Take(AsyncGPUReadbackRequest r)
			{
				if (Done) return;
				Done = true;
				if (r.hasError) return;
				var data = r.GetData<byte>();
				Data = sink.Rent(data.Length);
				data.CopyTo(Data);
			}
		}

		// ------------------------------------------------------------------ entry points

		/// <summary>Starts a recording; returns an error, or null.</summary>
		public static string Begin(Options o)
		{
			if (Current != null) return "正在录制中（" + Current.Status + "）";
			if (o?.Episode == null) return "未选择剧情";
			if (o.Fps != 60 && o.Fps != 30) o.Fps = 30;
#if UNITY_ANDROID && !UNITY_EDITOR
			o.Output = string.IsNullOrEmpty(o.Output) ? FileName(o.Episode) : SafeName(Path.GetFileNameWithoutExtension(o.Output));
#elif !UNITY_STANDALONE && !UNITY_EDITOR
			return "此平台暂不支持录制";
#else
			if (ReSekaiFfmpegSink.FindExecutable() == null)
			{
				return Application.platform == RuntimePlatform.OSXPlayer
					? "没有找到 ffmpeg（可用 Homebrew 安装：brew install ffmpeg）"
					: "没有找到 ffmpeg：请将其放在程序旁边或加入 PATH";
			}
			// ReSekaiPaths.Videos is already Videos/<product>.
			if (string.IsNullOrEmpty(o.Output)) o.Output = Path.Combine(ReSekaiPaths.Videos, FileName(o.Episode) + ".mp4");
#endif
			var go = new GameObject("STRecorder");
			DontDestroyOnLoad(go);
			Current = go.AddComponent<STRecorder>();
			Current.options = o;
			Current.StartCoroutine(Current.Run());
			return null;
		}

		public static void Cancel()
		{
			if (Current != null) Current.cancelRequested = true;
		}

		/// <summary>
		/// -record unit:50001 | msk:story.msk [-record-choices 2,1] [-record-out path.mp4] [-record-fps 30|60] [-record-quit];
		/// the panel calls this once it is ready. A bare .msk name is looked for in the Studio folder.
		/// </summary>
		public static void StartFromCommandLine()
		{
			string[] args = CommandLine();
			int i = Array.IndexOf(args, "-record");
			if (i < 0 || i + 1 >= args.Length || commandLineUsed) return;
			commandLineUsed = true;
			bool quit = Array.IndexOf(args, "-record-quit") >= 0;
			string error = null;
			try
			{
				STEpisode episode;
				int[] choices = null;
				if (args[i + 1].StartsWith("msk:", StringComparison.OrdinalIgnoreCase))
				{
					string path = args[i + 1].Substring(4);
					if (!Path.IsPathRooted(path)) path = Path.Combine(Msk.MskFile.Folder, path);
					if (!File.Exists(path)) throw new ArgumentException("没有这个剧本：" + path);
					episode = Msk.MskFile.Episode(path);
					int c = Array.IndexOf(args, "-record-choices");
					if (c >= 0 && c + 1 < args.Length) choices = Array.ConvertAll(args[c + 1].Split(','), int.Parse);
				}
				else
				{
					string[] parts = args[i + 1].Split(':');
					if (parts.Length != 2 || !int.TryParse(parts[1], out int id)) throw new ArgumentException("-record 的格式是 种类:编号，如 unit:50001，或 msk:剧本.msk");
					episode = STCatalog.Find(ReSekaiRemote.ParseType(parts[0]).type, id) ?? throw new ArgumentException("没有这一话：" + args[i + 1]);
				}
				int o = Array.IndexOf(args, "-record-out");
				int f = Array.IndexOf(args, "-record-fps");
				error = Begin(new Options
				{
					Episode = episode,
					Output = o >= 0 && o + 1 < args.Length ? args[o + 1] : null,
					Fps = f >= 0 && f + 1 < args.Length && int.TryParse(args[f + 1], out int fps) ? fps : 30,
					Quit = quit,
					Choices = choices
				});
			}
			catch (Exception ex)
			{
				error = ex.Message;
			}
			if (error == null) return;
			LastResult = "错误：" + error;
			Debug.LogError("[STRecorder] " + error);
			if (quit) QuitSoon(2);
		}

		private static bool commandLineUsed;

		private static string[] CommandLine()
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			try
			{
				using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
				using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
				using (var intent = activity.Call<AndroidJavaObject>("getIntent"))
				{
					string extra = intent.Call<string>("getStringExtra", "unity");
					return string.IsNullOrEmpty(extra) ? new string[0] : extra.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
				}
			}
			catch (Exception)
			{
				return new string[0];
			}
#else
			return Environment.GetCommandLineArgs();
#endif
		}

		private static string FileName(STEpisode e)
		{
			if (e.Msk != null) return SafeName("studio_" + (string.IsNullOrEmpty(e.Title) ? "story" : e.Title));
			var sb = new StringBuilder();
			sb.Append(ReSekaiRemote.TypeName(e.Type)).Append('_').Append(e.Id);
			if (!string.IsNullOrEmpty(e.Title)) sb.Append('_').Append(e.Title);
			return SafeName(sb.ToString());
		}

		private static string SafeName(string name)
		{
			foreach (char c in Path.GetInvalidFileNameChars()) name = name.Replace(c, '_');
			return name.Length > 80 ? name.Substring(0, 80) : name;
		}

		/// <summary>Path without extension for the working files (picture-only video, mix, test traces).</summary>
		private string work;

		// ------------------------------------------------------------------ run

		private IEnumerator Run()
		{
			string error = null;
			IEnumerator body = Body();
			while (true)
			{
				object current;
				try
				{
					if (!body.MoveNext()) break;
					current = body.Current;
				}
				catch (Exception ex)
				{
					Debug.LogException(ex);
					error = ex.Message;
					break;
				}
				yield return current;
			}
			Cleanup(error != null);
			if (error != null)
			{
				LastResult = "错误：" + error;
				Status = LastResult;
				Debug.LogError("[STRecorder] " + error);
				if (STLaunch.Playing == options.Episode || STLaunch.Pending == options.Episode) STLaunch.Exit();
			}
			Current = null;
			Destroy(gameObject);
			if (options.Quit) QuitSoon(error == null ? 0 : 1);
		}

		private IEnumerator Body()
		{
			STEpisode episode = options.Episode;
			Status = "正在等待开始面板就绪…";
			float t0 = Time.realtimeSinceStartup;
			STBootDashboard panel;
			while ((panel = FindObjectOfType<STBootDashboard>()) == null || !panel.IsReady || panel.IsBusy)
			{
				if (Time.realtimeSinceStartup - t0 > StartTimeoutSec) throw new TimeoutException("开始面板长时间未就绪");
				yield return null;
			}

#if UNITY_ANDROID && !UNITY_EDITOR
			string folder = Path.Combine(Application.temporaryCachePath, "recording");
			Directory.CreateDirectory(folder);
			work = Path.Combine(folder, options.Output);
#else
			work = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(options.Output)) ?? ".", Path.GetFileNameWithoutExtension(options.Output));
#endif
			// The project settings and built-in cue sheets the mix needs may sit inside the APK, out of File's reach.
			foreach (string path in VirtualAtom.FilesToFetch())
			{
				using (var request = UnityEngine.Networking.UnityWebRequest.Get(Application.streamingAssetsPath + "/" + path.TrimStart('/')))
				{
					yield return request.SendWebRequest();
					if (request.result == UnityEngine.Networking.UnityWebRequest.Result.Success) VirtualAtom.SetFileData(path, request.downloadHandler.data);
					else Debug.LogWarning($"[STRecorder] {path} not readable ({request.error}): left out of the mix");
				}
			}

			// From here CRI starts nothing for real: what the story plays while loading starts at the first frame.
			// The game steps once per video frame: nothing in between would be seen.
			VirtualAtom.Begin(1.0 / options.Fps);
			STLaunch.PlayNext = false;
			string playError = panel.PlayOnce(episode);
			if (playError != null) throw new InvalidOperationException(playError);

			Status = "加载剧情…";
			ScenarioPlayer player = null;
			t0 = Time.realtimeSinceStartup;
			while (true)
			{
				if (cancelRequested) throw new OperationCanceledException("已取消");
				if (STLaunch.Playing == null && STLaunch.Pending == null && Time.realtimeSinceStartup - t0 > 3f)
					throw new InvalidOperationException(STLaunch.LastError ?? "剧情未能开始");
				if (Time.realtimeSinceStartup - t0 > StartTimeoutSec) throw new TimeoutException("剧情长时间未开始");
				player = STLaunch.Playing == episode ? FindObjectOfType<ScenarioPlayer>() : null;
				if (player != null && player.IsPlaying) break;
				yield return null;
			}
			player.ReSekaiSetAutoMode(true);
			if (Msk.MskSession.Current != null && options.Episode.Msk != null)
			{
				// No one to answer: choices go as given, then the first option.
				Msk.MskSession.Current.AutoChoose = true;
				foreach (int choice in options.Choices ?? new int[0]) Msk.MskSession.Current.AutoChoices.Enqueue(choice);
			}
			else
			{
				foreach (int choice in options.Choices ?? new int[0]) storyChoices.Enqueue(choice);
			}

			PrepareCapture();
			TakeEngineTime();
			VirtualAtom.StartClock();
			int startFrame = Time.frameCount;
			var endOfFrame = new WaitForEndOfFrame();
			float renderStart = Time.realtimeSinceStartup;
			Debug.Log($"[STRecorder] recording {ReSekaiRemote.TypeName(episode.Type)} {episode.Id} at {sinkWidth}x{sinkHeight} {options.Fps} fps -> {options.Output}");
			StringBuilder trace = options.Trace ? new StringBuilder("t,snippet,voice_rms\n") : null;
			var pace = Stopwatch.StartNew();
			while (true)
			{
				yield return endOfFrame;
				if (cancelRequested) throw new OperationCanceledException("已取消");
				// While a movie plays, no faster than real time: its decoder runs on its own threads at playback speed.
				if (VirtualMana.Playing > 0)
				{
					int wait = (int)(1000.0 / options.Fps - pace.Elapsed.TotalMilliseconds);
					if (wait > 0) Thread.Sleep(wait);
				}
				pace.Restart();
				int step = Time.frameCount - startFrame;
				if (trace != null && player != null)
					trace.Append((step / (double)options.Fps).ToString("F4", System.Globalization.CultureInfo.InvariantCulture)).Append(',').Append(player.CurrentSnippet != null ? player.CurrentSnippet.Index : -1).Append(',')
						.Append(VirtualAtom.VoiceRms().ToString("G5", System.Globalization.CultureInfo.InvariantCulture)).Append('\n');
				CaptureFrame(captured++);
				DrainReadbacks(MaxReadbacksInFlight);
				if (STLaunch.Playing != episode) break; // the story screen has closed
				if (captured % 30 == 0)
				{
					double videoSec = captured / (double)options.Fps;
					float real = Mathf.Max(0.01f, Time.realtimeSinceStartup - renderStart);
					SpeedVsRealtime = videoSec / real;
					Status = $"录制中 {Clock(videoSec)}  {SpeedVsRealtime:F1}× 实时";
				}
			}
			DrainReadbacks(0);
			GiveEngineTimeBack();

			double lengthSec = captured / (double)options.Fps;
			double virtualSec = VirtualAtom.End();
			Status = "混音…";
			yield return null;
			string wav = work + ".wav";
			AtomMixdown.Result mix = AtomMixdown.Render(wav, lengthSec, 44100, options.Trace ? work + ".cues.csv" : null, options.Trace ? work : null);
			Debug.Log($"[STRecorder] {captured} frames ({lengthSec:F2} s, virtual {virtualSec:F2} s) in {Time.realtimeSinceStartup - renderStart:F1} s; " +
				$"waited {waitReadback.Elapsed.TotalSeconds:F1} s for readbacks, {waitEncoder.Elapsed.TotalSeconds:F1} s for the encoder; " +
				$"mix {mix.Playbacks} playbacks ({mix.Silent} silent), peak {mix.Peak:F2} before the limiter, limited {mix.LimitedMs} ms; {mix.Summary}");
			if (trace != null) File.WriteAllText(work + ".trace.csv", trace.ToString());

			Status = "正在等待编码器完成写入…";
			sink.CompleteAdding();
			while (!sink.IsFinished)
			{
				if (sink.Error != null) throw new IOException(sink.Error);
				yield return null;
			}
			if (sink.Error != null) throw new IOException(sink.Error);
			string video = sink.OutputPath;
			sink.Dispose();
			sink = null;

			Status = "合成声音…";
#if UNITY_STANDALONE || UNITY_EDITOR
			string muxError = null;
			var mux = new Thread(() => muxError = Mux(video, wav, options.Output)) { IsBackground = true, Name = "STRecorderMux" };
			mux.Start();
			while (mux.IsAlive) yield return null;
			if (muxError != null) throw new IOException(muxError);
#elif UNITY_ANDROID && !UNITY_EDITOR
			string muxError = null, shown = null;
			var muxer = new ReSekaiAndroidAudioMux();
			var mux = new Thread(() =>
			{
				try { shown = muxer.Run(video, wav, options.Output); }
				catch (Exception ex) { muxError = ex.Message; }
			}) { IsBackground = true, Name = "STRecorderMux" };
			mux.Start();
			while (mux.IsAlive) yield return null;
			if (muxError != null) throw new IOException("合成声音失败：" + muxError);
			options.Output = shown;
#endif
			DeleteSoon(video);
			if (!options.Trace) DeleteSoon(wav);
			LastResult = options.Output;
			Status = "完成：" + options.Output;
			Debug.Log("[STRecorder] done: " + options.Output);
			if (STLaunch.Playing == null && !options.Quit) yield break;
		}

#if UNITY_STANDALONE || UNITY_EDITOR
		private static string Mux(string video, string wav, string output)
		{
			string ffmpeg = ReSekaiFfmpegSink.FindExecutable();
			string args = $"-y -hide_banner -loglevel error -i \"{video}\" -i \"{wav}\" -map 0:v -map 1:a -c:v copy -c:a aac -b:a 256k -movflags +faststart \"{output}\"";
			using (var p = ReSekaiChildProcess.Start(ffmpeg, args, false, false, true))
			{
				string errors = new StreamReader(p.StandardError).ReadToEnd();
				p.WaitForExit(-1);
				return p.ExitCode == 0 ? null : $"ffmpeg 合成失败（{p.ExitCode}）：{errors.Trim()}";
			}
		}
#endif

		// ------------------------------------------------------------------ time

		private void TakeEngineTime()
		{
			savedCaptureDelta = Time.captureDeltaTime;
			savedTargetFrameRate = Application.targetFrameRate;
			savedVSync = QualitySettings.vSyncCount;
			savedMaxDelta = Time.maximumDeltaTime;
			Time.captureDeltaTime = 1f / options.Fps;
			Time.maximumDeltaTime = 0.1f;
			QualitySettings.vSyncCount = 0;
			// Desktop: no cap. Phones default to 30 fps; ask for more (the display refresh still caps it).
			Application.targetFrameRate = Application.isMobilePlatform ? 1000 : -1;
			// DOVirtual.DelayedCall ignores the time scale by default: on wall-clock time its waits would not follow the step.
			global::DG.Tweening.Core.DOTweenComponent.IndependentUpdateFollowsGameTime = true;
			timeTaken = true;
		}

		private void GiveEngineTimeBack()
		{
			if (!timeTaken) return;
			timeTaken = false;
			Time.captureDeltaTime = savedCaptureDelta;
			Time.maximumDeltaTime = savedMaxDelta;
			QualitySettings.vSyncCount = savedVSync;
			Application.targetFrameRate = savedTargetFrameRate;
			global::DG.Tweening.Core.DOTweenComponent.IndependentUpdateFollowsGameTime = false;
		}

		// ------------------------------------------------------------------ frames

		private void PrepareCapture()
		{
			int width = Screen.width & ~3;
			int height = Screen.height & ~1;
			if (width < 64 || height < 64) throw new InvalidOperationException($"窗口太小（{Screen.width}×{Screen.height}）");
			var shader = Resources.Load<Shader>("resekai/capture");
			if (shader == null || !shader.isSupported) throw new InvalidOperationException("录制着色器不可用");
			captureMaterial = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
			Directory.CreateDirectory(Path.GetDirectoryName(work) ?? ".");
			string video = work + ".video.mp4";
#if UNITY_STANDALONE || UNITY_EDITOR
			var videoOptions = new ReSekaiVideoOptions { Codec = 0, Crf = 18, Preset = 0, Comment = ReSekaiApp.Product + ": " + FileName(options.Episode) };
			sink = new ReSekaiFfmpegSink(ReSekaiFfmpegSink.FindExecutable(), video, width, height, options.Fps, videoOptions, null);
#elif UNITY_ANDROID && !UNITY_EDITOR
			if (!ReSekaiAndroidVideoSink.CanEncode(width, height))
			{
				// The phone's encoder may not take the full screen: shrink to fit 1920×1080 (the capture pass filters).
				float k = Mathf.Min(1f, Mathf.Min(1920f / Mathf.Max(width, height), 1080f / Mathf.Min(width, height)));
				width = Mathf.RoundToInt(width * k) & ~15;
				height = Mathf.RoundToInt(height * k) & ~15;
				if (!ReSekaiAndroidVideoSink.CanEncode(width, height)) throw new InvalidOperationException($"此设备的视频编码器不支持 {width}×{height}");
			}
			sink = new ReSekaiAndroidVideoSink(options.Output, width, height, options.Fps, null, video);
#else
			throw new PlatformNotSupportedException("此平台暂不支持录制");
#endif
			screenTarget = new RenderTexture(Screen.width, Screen.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear) { name = "STRecorderScreen" };
			screenTarget.Create();
			if (SystemInfo.graphicsUVStartsAtTop)
			{
				flipTarget = new RenderTexture(Screen.width, Screen.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear) { name = "STRecorderFlip" };
				flipTarget.Create();
			}
			captureTarget = new RenderTexture(width / 4, height * 3 / 2, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear) { name = "STRecorderNv12", filterMode = FilterMode.Point };
			captureTarget.Create();
			sinkWidth = width;
			sinkHeight = height;
		}

		private int sinkWidth, sinkHeight;

		private void CaptureFrame(int index)
		{
			if (Screen.width != screenTarget.width || Screen.height != screenTarget.height) throw new InvalidOperationException("录制期间窗口大小发生了变化");
			ScreenCapture.CaptureScreenshotIntoRenderTexture(screenTarget);
			Texture source = screenTarget;
			if (flipTarget != null)
			{
				// The screenshot comes upside down where UVs start at the top (D3D, Metal, Vulkan).
				Graphics.Blit(screenTarget, flipTarget, new Vector2(1f, -1f), new Vector2(0f, 1f));
				source = flipTarget;
			}
			Configure(captureMaterial, source, sinkWidth, sinkHeight);
			Graphics.Blit(source, captureTarget, captureMaterial, 1);
			if (!SystemInfo.supportsAsyncGPUReadback) throw new InvalidOperationException("此设备不支持异步读回画面");
			var pending = new Readback(sink) { Index = index };
			pending.Request = AsyncGPUReadback.Request(captureTarget, 0, TextureFormat.RGBA32, pending.Take);
			readbacks.Enqueue(pending);
		}

		/// <summary>The capture shader's settings (as ReSekaiRenderQuality.Configure in the players): no fade, no dither.</summary>
		private static void Configure(Material material, Texture source, int outWidth, int outHeight)
		{
			float scale = Mathf.Max(source.width / (float)Mathf.Max(1, outWidth), source.height / (float)Mathf.Max(1, outHeight));
			int samples = Mathf.Clamp(Mathf.CeilToInt(scale - 0.01f), 1, 8);
			material.SetColor("_VLFade", Color.clear);
			material.SetVector("_VLSourceSize", new Vector4(source.width, source.height, 1f / source.width, 1f / source.height));
			material.SetVector("_VLOutputSize", new Vector4(outWidth, outHeight, 1f / outWidth, 1f / outHeight));
			material.SetVector("_VLParams", new Vector4(samples, 0f, 0f, 0f));
		}

		/// <summary>Frames leave in order; waits only when more than the allowed number are still on the GPU.</summary>
		private void DrainReadbacks(int allowedInFlight)
		{
			while (readbacks.Count > 0)
			{
				Readback next = readbacks.Peek();
				if (!next.Done)
				{
					if (readbacks.Count <= allowedInFlight) return;
					waitReadback.Start();
					next.Request.WaitForCompletion();
					waitReadback.Stop();
					next.Take(next.Request);
				}
				readbacks.Dequeue();
				if (next.Data == null) throw new IOException($"读取第 {next.Index} 帧失败");
				waitEncoder.Start();
				sink.Submit(next.Data, next.Index);
				waitEncoder.Stop();
			}
		}

		// ------------------------------------------------------------------ cleanup

		private void Cleanup(bool failed)
		{
			GiveEngineTimeBack();
			if (VirtualAtom.Active) VirtualAtom.End();
			while (readbacks.Count > 0)
			{
				Readback r = readbacks.Dequeue();
				if (!r.Done) r.Request.WaitForCompletion();
			}
			if (sink != null)
			{
				string video = sink.OutputPath;
#if UNITY_STANDALONE || UNITY_EDITOR
				if (sink is ReSekaiFfmpegSink ffmpeg && failed) ffmpeg.Kill();
#endif
				sink.Dispose();
				sink = null;
				if (failed) TryDelete(video);
				if (failed && !options.Trace && work != null) TryDelete(work + ".wav");
			}
			Release(ref screenTarget);
			Release(ref flipTarget);
			Release(ref captureTarget);
			if (captureMaterial != null) Destroy(captureMaterial);
		}

		private static void Release(ref RenderTexture rt)
		{
			if (rt == null) return;
			rt.Release();
			Destroy(rt);
			rt = null;
		}

		/// <summary>
		/// Deletes a work file the muxer just closed; Windows (or a virus scanner) can hold it open a moment longer, so a
		/// few more tries follow in the background.
		/// </summary>
		private static void DeleteSoon(string path)
		{
			if (string.IsNullOrEmpty(path)) return;
			new Thread(() =>
			{
				for (int i = 0; i < 20 && File.Exists(path); i++)
				{
					try
					{
						File.Delete(path);
					}
					catch (Exception)
					{
						Thread.Sleep(500);
					}
				}
			}) { IsBackground = true, Name = "STRecorderClean" }.Start();
		}

		private static void TryDelete(string path)
		{
			try
			{
				if (!string.IsNullOrEmpty(path) && File.Exists(path)) File.Delete(path);
			}
			catch (IOException)
			{
			}
		}

		/// <summary>
		/// Quits from a plain frame (a quit asked for inside the panel's sync task was lost), and leaves through
		/// Environment.Exit if the player is still there 10 s later: a command-line run must end.
		/// </summary>
		private static void QuitSoon(int code)
		{
			var go = new GameObject("STRecorderQuit");
			DontDestroyOnLoad(go);
			go.AddComponent<Quitter>().Code = code;
		}

		private sealed class Quitter : MonoBehaviour
		{
			public int Code;

			private IEnumerator Start()
			{
				yield return null;
				Debug.Log("[STRecorder] quitting, exit code " + Code);
				Application.Quit(Code);
				float t = Time.realtimeSinceStartup;
				while (Time.realtimeSinceStartup - t < 10f) yield return null;
				Debug.LogWarning("[STRecorder] still running 10 s after Application.Quit, leaving with Environment.Exit");
				Environment.Exit(Code);
			}
		}

		private static string Clock(double sec) => $"{(int)(sec / 60)}:{(int)(sec % 60):D2}";

		private void Update()
		{
			if (Input.GetKeyDown(KeyCode.Escape)) cancelRequested = true;
		}

		private void OnDestroy()
		{
			if (Current == this) Current = null;
		}
	}
}
