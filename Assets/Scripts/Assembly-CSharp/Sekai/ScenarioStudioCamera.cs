using System;
using DG.Tweening;
using Sekai.Rendering;
using UnityEngine;

namespace Sekai
{
	public class ScenarioStudioCamera : global::UnityEngine.MonoBehaviour
	{
		public enum EffectType
		{
			Sepia,
			Flashback,
			Grayscale
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Material material;

		private global::UnityEngine.Camera camera;

		private float fadeValue;

		private global::DG.Tweening.Tweener fadeTweener;

		private global::DG.Tweening.Tweener cameraMoveTweener;

		public global::UnityEngine.Camera Camera => camera;

		private void Awake()
		{
			camera = GetComponent<global::UnityEngine.Camera>();
			global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.PostEffectType = global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.EffectType.None;
			ScreenManager.Instance.AddToUICameraStack(camera, 0);
		}

		public void AttachEffect(EffectType type)
		{
			switch (type)
			{
			case EffectType.Sepia:
			{
				float x = 0.298912f;
				float y = 0.586611f;
				float z = 0.114478f;
				float x2 = 1.07f;
				float y2 = 0.74f;
				float z2 = 0.43f;
				SetColorEffect(new global::UnityEngine.Vector4
				{
					x = x,
					y = y,
					z = z,
					w = 1f
				}, new global::UnityEngine.Vector4
				{
					x = x2,
					y = y2,
					z = z2,
					w = 1f
				}, 0.75f);
				break;
			}
			case EffectType.Flashback:
			{
				float influence = 0.5f;
				float x = 0.5f;
				float y = 0.5f;
				float z = 0.5f;
				float x2 = 0.5f;
				float y2 = 0.5f;
				float z2 = 0.5f;
				SetColorEffect(new global::UnityEngine.Vector4
				{
					x = x,
					y = y,
					z = z,
					w = 1f
				}, new global::UnityEngine.Vector4
				{
					x = x2,
					y = y2,
					z = z2,
					w = 1f
				}, influence);
				break;
			}
			case EffectType.Grayscale:
			{
				float influence = 1f;
				float x = 0.5f;
				float y = 0.5f;
				float z = 0.5f;
				float x2 = 0.5f;
				float y2 = 0.5f;
				float z2 = 0.5f;
				SetColorEffect(new global::UnityEngine.Vector4
				{
					x = x,
					y = y,
					z = z,
					w = 1f
				}, new global::UnityEngine.Vector4
				{
					x = x2,
					y = y2,
					z = z2,
					w = 1f
				}, influence);
				break;
			}
			}
		}

		public void CameraMove(global::UnityEngine.Vector3 position, float duration, global::System.Action onFinished = null)
		{
			cameraMoveTweener?.Kill(complete: true);
			cameraMoveTweener = camera.transform.DOLocalMove(position, duration).OnComplete(() =>
			{
				onFinished?.Invoke();
			});
		}

		internal void SetColorEffect(global::UnityEngine.Vector4 monochrome, global::UnityEngine.Vector4 toneRatio, float influence)
		{
			global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.Monochrome = monochrome;
			global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.ToneRatio = toneRatio;
			global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.Influence = influence;
			global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.PostEffectType = global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.EffectType.Color;
		}

		private void SetBlurEffect(int iteration, float size, int downSample)
		{
			global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.Iterations = iteration;
			global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.DownSample = downSample;
			global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.Spread = size;
			global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.PostEffectType = global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.EffectType.Blur;
		}

		public void DetachEffect()
		{
			global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.PostEffectType = global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.EffectType.None;
		}

		public void AttachBlur(int iteration, float size, int downsample)
		{
			global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.Iterations = iteration;
			global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.DownSample = downsample;
			global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.Spread = size;
			global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.PostEffectType = global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.EffectType.Blur;
		}

		public void BlurFadeOut(float duration, global::System.Action onFinished = null)
		{
			fadeValue = 0f;
			global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.Iterations = 3;
			global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.Spread = 0.2f;
			global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.DownSample = 2;
			global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.PostEffectType = global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.EffectType.Blur;
			fadeTweener?.Kill();
			fadeTweener = global::DG.Tweening.DOTween.To(() => fadeValue, (float x) =>
			{
				if (this is null)
				{
					throw new global::System.NullReferenceException();
				}
				float num = duration;
				global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.Iterations = 3;
				float spread;
				if (!(x / num < 0f))
				{
					float num2 = x / num;
					float num3 = 1f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					spread = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4)))))) * 2.05f + 0.2f;
				}
				else
				{
					spread = 0.2f;
				}
				global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.Spread = spread;
				global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.DownSample = 2;
				global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.PostEffectType = global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.EffectType.Blur;
			}, 1f, duration);
			fadeTweener.OnComplete(() =>
			{
				onFinished?.Invoke();
			});
		}

		public void BlurFadeIn(float duration, global::System.Action onFinished = null)
		{
			fadeValue = 0f;
			global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.Iterations = 3;
			global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.Spread = 3f;
			global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.DownSample = 2;
			global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.PostEffectType = global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.EffectType.Blur;
			fadeTweener?.Kill();
			fadeTweener = global::DG.Tweening.DOTween.To(() => fadeValue, (float x) =>
			{
				if (this is null)
				{
					throw new global::System.NullReferenceException();
				}
				float num = duration;
				global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.Iterations = 3;
				float spread;
				if (!(x / num < 0f))
				{
					float num2 = x / num;
					float num3 = 1f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					spread = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4)))))) * -2.05f + 2.25f;
				}
				else
				{
					spread = 2.25f;
				}
				global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.Spread = spread;
				global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.DownSample = 2;
				global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.PostEffectType = global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.EffectType.Blur;
			}, 1f, duration);
			fadeTweener.OnComplete(() =>
			{
				onFinished?.Invoke();
			});
		}

		public void BlurOut(float duration, global::System.Action onFinished = null)
		{
			fadeValue = 0f;
			global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.Iterations = 3;
			global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.Spread = 3f;
			global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.DownSample = 2;
			global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.PostEffectType = global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.EffectType.Blur;
			fadeTweener?.Kill();
			fadeTweener = global::DG.Tweening.DOTween.To(() => fadeValue, (float x) =>
			{
				if (this is null)
				{
					throw new global::System.NullReferenceException();
				}
				float num = duration;
				global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.Iterations = 3;
				float spread;
				if (!(x / num < 0f))
				{
					float num2 = x / num;
					float num3 = 1f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					spread = 3f - ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4)))))) * 3f;
				}
				else
				{
					spread = 3f;
				}
				global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.Spread = spread;
				global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.DownSample = 2;
				global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.PostEffectType = global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.EffectType.Blur;
			}, 1f, duration);
			fadeTweener.OnComplete(() =>
			{
				if (this is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.PostEffectType = global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.EffectType.None;
				onFinished?.Invoke();
			});
		}

		public void BlurIn(float duration, global::System.Action onFinished = null)
		{
			fadeValue = 0f;
			global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.Iterations = 3;
			global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.Spread = 0f;
			global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.DownSample = 2;
			global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.PostEffectType = global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.EffectType.Blur;
			fadeTweener?.Kill();
			fadeTweener = global::DG.Tweening.DOTween.To(() => fadeValue, (float x) =>
			{
				if (this is null)
				{
					throw new global::System.NullReferenceException();
				}
				float num = duration;
				global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.Iterations = 3;
				float spread;
				if (!(x / num < 0f))
				{
					float num2 = x / num;
					float num3 = 1f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					spread = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4)))))) * 3f + 0f;
				}
				else
				{
					spread = 0f;
				}
				global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.Spread = spread;
				global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.DownSample = 2;
				global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.PostEffectType = global::Sekai.Rendering.ScenarioPostProcessRenderPass.Parameter.EffectType.Blur;
			}, 1f, duration);
			fadeTweener.OnComplete(() =>
			{
				onFinished?.Invoke();
			});
		}
	}
}
