using System.Collections.Generic;
using UnityEngine;

namespace Sekai
{
	public class ScenarioCueElementEffect
	{
		public enum ScreenEffect
		{
			None,
			FlashBack,
			Sepia
		}

		public ScenarioSnippetSpecialEffect FadeOutSnippet;

		public ScenarioSnippetSpecialEffect AmbientColor;

		public global::System.Collections.Generic.List<global::Sekai.ScenarioCueElementScenarioEffect> ScenarioEffects;

		public ScenarioSnippetSpecialEffect ScreenShake;

		public ScenarioSnippetSpecialEffect WindowShake;

		public ScreenEffect ScreenEffectValue;

		public float CameraZoom;

		public global::UnityEngine.Vector3 CameraPosition;

		public bool IsEnabledBackgroundBlur;

		public float DollyZoomBackgroundScale;

		public float DollyZoomBlurIntensity;

		public float DollyZoomDistortionStrength;

		public ScenarioCueElementEffect()
		{
			ScenarioEffects = new global::System.Collections.Generic.List<global::Sekai.ScenarioCueElementScenarioEffect>();
			FadeOutSnippet = null;
			AmbientColor = null;
			ScreenShake = null;
			WindowShake = null;
			ScreenEffectValue = ScreenEffect.None;
			CameraZoom = 1f;
			global::UnityEngine.Vector3 zero = global::UnityEngine.Vector3.zero;
			IsEnabledBackgroundBlur = false;
			DollyZoomBackgroundScale = 1f;
			DollyZoomBlurIntensity = 0f;
			CameraPosition = zero;
			DollyZoomDistortionStrength = 0f;
		}
	}
}
