using System;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace Sekai.STPlayer.Msk
{
	/// <summary>Opening what Story Studio exports: a .msk file, or its bundle (.zip with story.msk inside).</summary>
	public static class MskFile
	{
		/// <summary>Where Studio stories are looked for: Documents/SekaiST/Studio (Android: the app's documents folder).</summary>
		public static string Folder => Path.Combine(global::ReSekai.ReSekaiPaths.Documents, "Studio");

		public static MskStory Read(string path)
		{
			string text;
			if (path.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
			{
				using (ZipArchive zip = ZipFile.OpenRead(path))
				{
					ZipArchiveEntry entry = zip.GetEntry("story.msk");
					if (entry == null)
					{
						foreach (ZipArchiveEntry e in zip.Entries)
						{
							if (e.FullName.EndsWith(".msk", StringComparison.OrdinalIgnoreCase)) entry = e;
						}
					}
					if (entry == null) throw new FormatException("压缩包里没有 .msk 剧本");
					using (var reader = new StreamReader(entry.Open(), Encoding.UTF8)) text = reader.ReadToEnd();
				}
			}
			else
			{
				text = File.ReadAllText(path, Encoding.UTF8);
			}
			return MskParser.Parse(text);
		}

		/// <summary>
		/// A path as the panel shows it: the user's own folders by name (文档、视频), the app's folder as 应用文件, so no
		/// account name shows on screen.
		/// </summary>
		public static string Shown(string path)
		{
			if (string.IsNullOrEmpty(path)) return path;
			var roots = new[]
			{
#if UNITY_ANDROID && !UNITY_EDITOR
				(Folder, "应用文件/Studio"),   // Android: scripts live in the app's own folder (imported through the system picker)
#endif
				// ReSekaiPaths.SystemFolder: on a Mac ~/Documents and ~/Movies (Mono reports the home folder and ~/Videos).
				(global::ReSekai.ReSekaiPaths.SystemFolder(Environment.SpecialFolder.MyDocuments), "文档"),
				(global::ReSekai.ReSekaiPaths.SystemFolder(Environment.SpecialFolder.MyVideos), "视频"),
				(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "图片"),
				(UnityEngine.Application.persistentDataPath, "应用文件"),
				(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "用户文件夹"),
			};
			foreach ((string root, string name) in roots)
			{
				string r = root?.TrimEnd('\\', '/');
				if (string.IsNullOrEmpty(r)) continue;   // Android: the user folders are "" or "/"
				if (path.StartsWith(r, StringComparison.OrdinalIgnoreCase) && (path.Length == r.Length || path[r.Length] == '\\' || path[r.Length] == '/'))
					return name + path.Substring(r.Length);
			}
			return path;
		}

#if UNITY_ANDROID && !UNITY_EDITOR
		private sealed class PickCallback : UnityEngine.AndroidJavaProxy
		{
			public PickCallback() : base("com.resekai.story.STFiles$Callback")
			{
			}

			// Java's UI or worker thread: only hands the answer over.
			public void done(string result)
			{
				imported = result ?? "cancel";
			}
		}

		private static volatile string imported;

		private static UnityEngine.AndroidJavaObject Activity()
		{
			using (var player = new UnityEngine.AndroidJavaClass("com.unity3d.player.UnityPlayer"))
				return player.GetStatic<UnityEngine.AndroidJavaObject>("currentActivity");
		}
#endif

		/// <summary>True while the system file picker is open (Android).</summary>
		public static bool Importing { get; private set; }

		/// <summary>Android: the system file picker; the .msk and .zip picked are copied into the Studio folder.</summary>
		public static void Import()
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			if (Importing) return;
			Directory.CreateDirectory(Folder);
			imported = null;
			Importing = true;
			try
			{
				using (var files = new UnityEngine.AndroidJavaClass("com.resekai.story.STFiles"))
				using (UnityEngine.AndroidJavaObject activity = Activity())
					files.CallStatic("pick", activity, Folder, new PickCallback());
			}
			catch (Exception ex)
			{
				imported = "error:" + ex.Message;
			}
#endif
		}

		/// <summary>
		/// The picker's answer once it is in (null before): how many were copied, which were skipped, or why not.
		/// "" when cancelled.
		/// </summary>
		public static string TakeImport()
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			string r = imported;
			if (r == null) return null;
			imported = null;
			Importing = false;
			if (r == "cancel") return string.Empty;
			if (r.StartsWith("error:", StringComparison.Ordinal))
			{
				UnityEngine.Debug.LogWarning("[Msk] import: " + r.Substring(6));
				return "导入失败：" + global::ReSekai.ReSekaiErrors.Describe(r.Substring(6));
			}
			string[] lines = r.Split('\n');
			string[] counts = lines[0].Split('|');
			int copied = int.Parse(counts[0]), skipped = counts.Length > 1 ? int.Parse(counts[1]) : 0;
			string text = copied == 0 ? "未导入任何文件：仅支持 .msk 和剧本包 .zip" : copied == 1 ? "已导入 " + lines[1] : $"已导入 {copied} 个剧本";
			return skipped > 0 && copied > 0 ? text + $"（已跳过 {skipped} 个其他文件）" : text;
#else
			return null;
#endif
		}

		/// <summary>
		/// Android 10 and later: a copy of the exported script in the shared Documents/SekaiST folder (where a browser
		/// or file manager finds it). Returns that path, or null.
		/// </summary>
		public static string Publish(string path)
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			try
			{
				using (var files = new UnityEngine.AndroidJavaClass("com.resekai.story.STFiles"))
				using (UnityEngine.AndroidJavaObject activity = Activity())
				{
					string shown = files.CallStatic<string>("publish", activity, path, global::ReSekai.ReSekaiApp.Product);
					return string.IsNullOrEmpty(shown) ? null : shown;
				}
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogWarning("[Msk] publish: " + ex.Message);
				return null;
			}
#else
			return null;
#endif
		}

		/// <summary>An episode the panel, the remote and the recorder can play.</summary>
		public static STEpisode Episode(string path)
		{
			MskStory story = Read(path);
			return new STEpisode
			{
				Type = StoryType.special_story,
				Id = 0,
				Label = "Studio",
				Title = string.IsNullOrEmpty(story.Title) ? Path.GetFileNameWithoutExtension(path) : story.Title,
				ScenarioId = "msk",
				Msk = story,
				MskPath = path,
			};
		}
	}
}
