using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Threading;
using Cysharp.Threading.Tasks;
using ReSekai;
using Debug = UnityEngine.Debug;

namespace Sekai.STPlayer
{
	/// <summary>
	/// SekaiST's part of the shared sync (<see cref="ReSekaiSync"/>): which master tables it reads and how they become
	/// the game's master data.
	/// </summary>
	public static class STCdn
	{
		/// <summary>
		/// Large tables the story viewer never reads; they stay empty to keep the first sync small.
		/// (SekaiMV's list: the costume tables stay, the 3D MV at the end of a unit story reads them.)
		/// </summary>
		public static readonly HashSet<string> SkipTables = new HashSet<string>
		{
			"gachas", "resourceBoxes", "costume3dShopItems", "virtualLives", "bondsRewards",
			"ingameCutinCharacters", "liveMissions", "characterArchiveVoices",
			"systemLive2ds", "mysekaiCharacterTalks", "materialExchangeSummaries",
			"gachaCeilExchangeSummaries", "eventExchangeSummaries", "mysekaiCharacterTalkTweets", "shopItems",
			"panelMissionCampaigns", "mysekaiCharacterTalkPreActions", "characterArchiveMysekaiCharacterTalkGroups",
			"mysekaiBlueprintMysekaiMaterialCosts", "materialExchanges"
		};

		private static readonly ReSekaiSyncApp App = new ReSekaiSyncApp
		{
			Tag = "STCdn",
			Tables = MasterTables,
			SkipTables = SkipTables,
			PackName = "_master-st.msgpack",
			// STMock reads character3ds.json itself (the default costumes).
			KeepJsonOnPage = new[] { "character3ds" },
			ReloadAfterPagePack = true,
			LoadMaster = LoadMasterAsync,
			SetCookie = cookie => CP.SingletonMonoBehaviour<UserAccountManager>.Instance.SignedCookieSignature = cookie
		};

		public static bool IsReady => ReSekaiSync.IsReady;

		public static ReSekaiSync.VersionInfo Last => ReSekaiSync.Last;

		public static string MasterDir(string dataVersion) => ReSekaiSync.MasterDir(dataVersion);

		/// <summary>Master table names: the msgpack keys of SuiteMaster's fields.</summary>
		public static List<string> MasterTables()
		{
			var names = new List<string>();
			foreach (FieldInfo f in typeof(SuiteMaster).GetFields(BindingFlags.Public | BindingFlags.Instance))
			{
				var key = f.GetCustomAttribute<MessagePack.KeyAttribute>();
				string n = key?.StringKey ?? f.Name;
				if (!string.IsNullOrEmpty(n) && f.FieldType.IsArray) names.Add(n);
			}
			return names;
		}

		/// <summary>What the last sync left on disk; no network.</summary>
		public static UniTask<bool> LoadCachedAsync(Action<string> onStatus = null) => ReSekaiSync.LoadCachedAsync(App, onStatus);

		public static UniTask<bool> SyncAsync(bool force, Action<string> onStatus, CancellationToken ct) => ReSekaiSync.SyncAsync(App, force, onStatus, ct);

		public static List<string> GetMissingBundles(List<string> bundleNames) => ReSekaiSync.GetMissingBundles(bundleNames);

		public static UniTask DownloadBundlesAsync(List<string> needed, Action<string, float> onProgress, CancellationToken ct)
			=> ReSekaiSync.DownloadBundlesAsync(needed, onProgress, ct);

		public static List<string> GetStoragePaths(List<string> bundleNames) => ReSekaiSync.GetStoragePaths(bundleNames);

		private static async UniTask LoadMasterAsync(string dir, string dataVersion, Action<string> onStatus, CancellationToken ct)
		{
			SuiteMaster suite = await ReSekaiSync.ReadMasterAsync(App, dir, bytes => CP.BinarySerializer.Deserialize<SuiteMaster>(bytes), onStatus, ct);
			var update = Stopwatch.StartNew();
			CP.SingletonMonoBehaviour<MasterDataManager>.Instance.UpdateMasterData(suite, dataVersion);
			Debug.Log($"[STCdn] master data set up in {update.ElapsedMilliseconds} ms");
		}
	}
}
