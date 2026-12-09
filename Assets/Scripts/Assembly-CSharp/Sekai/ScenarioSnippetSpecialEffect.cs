using System;
using UnityEngine;

namespace Sekai
{
	[global::System.SerializableAttribute]
	public class ScenarioSnippetSpecialEffect
	{
		public enum SpecialEffectType
		{
			None,
			BlackIn,
			BlackOut,
			WhiteIn,
			WhiteOut,
			ShakeScreen,
			ShakeWindow,
			ChangeBackground,
			Telop,
			FlashbackIn,
			FlashbackOut,
			ChangeCardStill,
			AmbientColorNormal,
			AmbientColorEvening,
			AmbientColorNight,
			PlayScenarioEffect,
			StopScenarioEffect,
			ChangeBackgroundStill,
			PlaceInfo,
			Movie,
			SekaiIn,
			SekaiOut,
			AttachCharacterShader,
			SimpleSelectable,
			FullScreenText,
			StopShakeScreen,
			StopShakeWindow,
			SepiaIn,
			SepiaOut,
			LeftIn,
			LeftOut,
			RightIn,
			RightOut,
			TopIn,
			TopOut,
			BottomIn,
			BottomOut,
			MusicVideo,
			BlurIn,
			BlurOut,
			SekaiIn3anv,
			SekaiOut3anv,
			CameraMove,
			CameraZoom,
			BackGroundBlur,
			DollyZoom
		}

		public struct DollyZoomParams
		{
			private const string ZOOM_KEY = "Zoom";

			private const string BLUR_KEY = "Blur";

			private const string DIST_KEY = "Dist";

			public bool hasZoom;

			public float zoom;

			public bool hasBlur;

			public float blur;

			public bool hasDist;

			public float dist;

			public DollyZoomParams(string stringVal)
			{
				this = default;
				string[] array = stringVal.Replace("：", ":").Split(',');
				if (array.Length < 1)
				{
					return;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					string[] array2 = array[(nint)num].Split(':');
					if (array2.Length == 2)
					{
						string a = array2[0].Trim();
						string s = array2[1].Trim();
						if (string.Equals(a, "Zoom", global::System.StringComparison.OrdinalIgnoreCase))
						{
							hasZoom = float.TryParse(s, out zoom);
						}
						else if (string.Equals(a, "Blur", global::System.StringComparison.OrdinalIgnoreCase))
						{
							hasBlur = float.TryParse(s, out blur);
						}
						else if (string.Equals(a, "Dist", global::System.StringComparison.OrdinalIgnoreCase))
						{
							hasDist = float.TryParse(s, out dist);
						}
					}
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}

			public float CalcDistortionStrength()
			{
				if (!hasDist)
				{
					return 0f;
				}
				if (!hasZoom)
				{
					return 0f;
				}
				float num = zoom;
				return dist * -(num + -1f);
			}

			public bool ShouldClearBlur(float distortionStrength)
			{
				bool flag = hasBlur;
				int num = (flag ? (((blur > global::UnityEngine.Mathf.Epsilon) ? 1 : 0) & 1) : (flag ? 1 : 0));
				bool flag2;
				if (hasDist)
				{
					float epsilon = global::UnityEngine.Mathf.Epsilon;
					flag2 = !(global::System.Math.Abs(distortionStrength) > epsilon);
				}
				else
				{
					flag2 = true;
				}
				return num == 0 && flag2;
			}
		}

		public const string CHARACTER_SHADER_TYPE_HOLOGRAM = "hologram";

		public const string CHARACTER_SHADER_TYPE_MONITOR = "monitor";

		public const string CHARACTER_SHADER_TYPE_BLUR = "blur";

		public const string CHARACTER_SHADER_TYPE_NONE = "none";

		public SpecialEffectType EffectType;

		public string StringVal;

		public string StringValSub;

		public float Duration;

		public int IntVal;
	}
}
