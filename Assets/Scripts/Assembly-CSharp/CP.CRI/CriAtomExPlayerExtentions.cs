using System;
using System.Runtime.InteropServices;
using CriWare;

namespace CP.CRI
{
	public static class CriAtomExPlayerExtentions
	{
		[global::System.Runtime.InteropServices.DllImportAttribute("cri_ware_unity")]
		internal static extern uint criAtomExPlayer_Start(global::System.IntPtr player);

		public static uint StartWithoutPlayback(this global::CriWare.CriAtomExPlayer explayer)
		{
			return StartPlayer(explayer);
		}

		// ReSekai: while a recording runs, through CriAtomExPlayer.Start() so VirtualAtom catches these sounds too
		// (story sound effects come this way).
		internal static uint StartPlayer(global::CriWare.CriAtomExPlayer player)
		{
			if (global::ReSekai.Audio.VirtualAtom.Active) return player.Start().id;
			return criAtomExPlayer_Start(player.nativeHandle);
		}
	}
}
