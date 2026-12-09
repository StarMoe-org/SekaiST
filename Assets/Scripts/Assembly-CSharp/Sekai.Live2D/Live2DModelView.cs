using System;
using System.Collections;
using CP;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Live2D
{
	public class Live2DModelView<T> : global::UnityEngine.MonoBehaviour where T : Live2DModel
	{
		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.UI.RawImage rawImage;

		protected global::UnityEngine.Vector2 imageSize = global::UnityEngine.Vector2.zero;

		protected global::UnityEngine.Color textureColor;

		protected global::System.Collections.IEnumerator colorCoroutine;

		protected global::System.Collections.IEnumerator opacityCoroutine;

		protected global::UnityEngine.MonoBehaviour coroutineExecutor;

		protected global::UnityEngine.RectTransform rectTransform;

		private global::System.Action prevOpacitycallback;

		public T Model { get; set; }

		public global::UnityEngine.Color ModelColor => rawImage.color;

		public RenderOrientation RenderOrientation
		{
			get
			{
				if (Model != null)
				{
					return Model.RenderOrientation;
				}
				return RenderOrientation.Landscape;
			}
		}

		protected virtual void Awake()
		{
			rectTransform = rawImage.GetComponent<global::UnityEngine.RectTransform>();
			textureColor = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			};
		}

		protected virtual void Start()
		{
			coroutineExecutor = Live2DManager.Instance;
		}

		protected virtual void UpdateRenderOrientation()
		{
			if (!(Model == null))
			{
				float num;
				switch (Model.RenderOrientation)
				{
				default:
					return;
				case RenderOrientation.Landscape:
					rectTransform.anchorMin = new global::UnityEngine.Vector2
					{
						x = 0.5f
					};
					rectTransform.anchorMax = new global::UnityEngine.Vector2
					{
						x = 0.5f
					};
					rectTransform.anchoredPosition = global::UnityEngine.Vector2.zero;
					rectTransform.localRotation = global::UnityEngine.Quaternion.identity;
					num = global::Sekai.ScreenManager.Instance.ContentSize.y;
					break;
				case RenderOrientation.Portrait:
					rectTransform.anchorMin = new global::UnityEngine.Vector2
					{
						x = 1f,
						y = 0.5f
					};
					rectTransform.anchorMax = new global::UnityEngine.Vector2
					{
						x = 1f,
						y = 0.5f
					};
					rectTransform.anchoredPosition = global::UnityEngine.Vector2.zero;
					rectTransform.localRotation = global::UnityEngine.Quaternion.Euler(0f, 0f, 90f);
					num = global::Sekai.ScreenManager.Instance.ContentSize.x;
					break;
				}
				UpdateScaleWithScreenSize(num * (1f / 1024f), num * (1f / 1024f));
			}
		}

		protected void UpdateScaleWithScreenSize(float targetScaleX, float targetScaleY)
		{
			rectTransform.localScale = new global::UnityEngine.Vector3
			{
				x = targetScaleX,
				y = targetScaleY,
				z = 1f
			};
		}

		protected void OnChangeRenderActive(Live2DModel model)
		{
			bool isRender = model.IsRender;
			global::UnityEngine.UI.RawImage rawImage = this.rawImage;
			if (isRender)
			{
				rawImage.texture = Model.RenderTexture;
				this.rawImage.enabled = true;
				int width = this.rawImage.texture.width;
				global::UnityEngine.UI.RawImage rawImage2 = this.rawImage;
				imageSize.x = width;
				int height = rawImage2.texture.height;
				global::UnityEngine.RectTransform rectTransform = this.rectTransform;
				imageSize.y = height;
				float x = imageSize.x;
				rectTransform.sizeDelta = new global::UnityEngine.Vector2
				{
					x = x,
					y = height
				};
				T val = Model;
				val.UpdateRenderOrientation();
			}
			else
			{
				rawImage.texture = null;
				this.rawImage.enabled = false;
			}
		}

		public void BindModel(T model)
		{
			Model = model;
			T val = Model;
			global::System.Action<global::Sekai.Live2D.Live2DModel> value = OnChangeRenderActive;
			val.OnChangeRenderActive += value;
			UpdateRenderOrientation();
		}

		public void ChangeRenderOrientation(RenderOrientation orientation)
		{
			T val = Model;
			val.RenderOrientation = orientation;
			UpdateRenderOrientation();
		}

		public void SetColor(float r, float g, float b)
		{
			global::UnityEngine.UI.RawImage rawImage = this.rawImage;
			textureColor.r = r;
			textureColor.g = g;
			textureColor.b = b;
			float a = textureColor.a;
			rawImage.color = new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			};
		}

		public void FadeColor(float r, float g, float b, float duration, global::System.Action callback)
		{
			global::CP.SystemUtility.StopCoroutine(coroutineExecutor, colorCoroutine);
			colorCoroutine = FadeColorCoroutine(r, g, b, duration, callback);
			coroutineExecutor.StartCoroutine(colorCoroutine);
		}

		private global::System.Collections.IEnumerator FadeColorCoroutine(float targetR, float targetG, float targetB, float duration, global::System.Action callback)
		{
			float time = 0f;
			global::UnityEngine.Color startColor = textureColor;
			for (float num = 0f; num < duration; num = time)
			{
				float r = startColor.r;
				float num7;
				if (!(num / duration < 0f))
				{
					float num2 = num / duration;
					float num3 = 1f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
				}
				else
				{
					num7 = 0f;
				}
				textureColor.r = r + num7 * (targetR - r);
				float g = startColor.g;
				float b = startColor.b;
				global::UnityEngine.UI.RawImage rawImage = this.rawImage;
				float num8 = targetG - g;
				float num14;
				if (!(num / duration < 0f))
				{
					float num9 = num / duration;
					float num10 = 1f;
					float num11 = num9;
					uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
					uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
					num14 = ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 < num10)) ? num10 : num11))))));
				}
				else
				{
					num14 = 0f;
				}
				textureColor.g = g + num8 * num14;
				float num15 = targetB - b;
				float num21;
				if (!(num / duration < 0f))
				{
					float num16 = num / duration;
					float num17 = 1f;
					float num18 = num16;
					uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
					uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
					num21 = ((num18 == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | num20)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : ((!(num18 < num17)) ? num17 : num18))))));
				}
				else
				{
					num21 = 0f;
				}
				textureColor.b = b + num15 * num21;
				float a = textureColor.a;
				global::UnityEngine.Color color = default;
				float num27;
				if (!(num / duration < 0f))
				{
					float num22 = num / duration;
					float num23 = 1f;
					float num24 = num22;
					uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
					uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
					num27 = ((num24 == num23) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | num26)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : ((!(num24 < num23)) ? num23 : num24))))));
				}
				else
				{
					num27 = 0f;
				}
				color.r = r + num27 * (targetR - r);
				float num28 = targetG - g;
				float num34;
				if (!(num / duration < 0f))
				{
					float num29 = num / duration;
					float num30 = 1f;
					float num31 = num29;
					uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(num31);
					uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(num30);
					num34 = ((num31 == num30) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | num33)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : ((!(num31 < num30)) ? num30 : num31))))));
				}
				else
				{
					num34 = 0f;
				}
				color.g = g + num28 * num34;
				float num35 = targetB - b;
				float num41;
				if (!(num / duration < 0f))
				{
					float num36 = num / duration;
					float num37 = 1f;
					float num38 = num36;
					uint num39 = (uint)global::System.BitConverter.SingleToInt32Bits(num38);
					uint num40 = (uint)global::System.BitConverter.SingleToInt32Bits(num37);
					num41 = ((num38 == num37) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | num40)) : (((num39 & 0x7FFFFFFF) > 2139095040 && (num39 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num40 & 0x7FFFFFFF) > 2139095040 && (num40 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num40 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : ((!(num38 < num37)) ? num37 : num38))))));
				}
				else
				{
					num41 = 0f;
				}
				color.b = b + num35 * num41;
				color.a = a;
				rawImage.color = color;
				time += global::UnityEngine.Time.deltaTime;
				yield return null;
			}
			SetColor(targetR, targetG, targetB);
			global::CP.SystemUtility.SafeCallback(callback);
			colorCoroutine = null;
		}

		public void SetOpacity(float opacity)
		{
			global::UnityEngine.UI.RawImage rawImage = this.rawImage;
			textureColor.a = opacity;
			float g = textureColor.g;
			float b = textureColor.b;
			float r = textureColor.r;
			rawImage.color = new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = opacity
			};
		}

		public void FadeOpacity(float target, float duration, global::System.Action callback)
		{
			global::System.Collections.IEnumerator coroutine;
			if (opacityCoroutine != null)
			{
				prevOpacitycallback?.Invoke();
				prevOpacitycallback = null;
				coroutine = opacityCoroutine;
			}
			else
			{
				coroutine = null;
			}
			global::CP.SystemUtility.StopCoroutine(this, coroutine);
			opacityCoroutine = FadeOpacityCoroutine(target, duration, 0f, callback);
			prevOpacitycallback = callback;
			StartCoroutine(opacityCoroutine);
		}

		public void FadeOpacity(float target, float duration, float delay, global::System.Action callback)
		{
			global::System.Collections.IEnumerator coroutine;
			if (opacityCoroutine != null)
			{
				prevOpacitycallback?.Invoke();
				prevOpacitycallback = null;
				coroutine = opacityCoroutine;
			}
			else
			{
				coroutine = null;
			}
			global::CP.SystemUtility.StopCoroutine(this, coroutine);
			opacityCoroutine = FadeOpacityCoroutine(target, duration, delay, callback);
			prevOpacitycallback = callback;
			StartCoroutine(opacityCoroutine);
		}

		private global::System.Collections.IEnumerator FadeOpacityCoroutine(float target, float duration, float delay, global::System.Action callback)
		{
			yield return new global::UnityEngine.WaitForSeconds(delay);
			float time = 0f;
			float start = textureColor.a;
			for (float num = 0f; num < duration; num = time)
			{
				float num2 = start;
				global::UnityEngine.UI.RawImage rawImage = this.rawImage;
				float num8;
				if (!(num / duration < 0f))
				{
					float num3 = num / duration;
					float num4 = 1f;
					float num5 = num3;
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
					uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					num8 = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5))))));
				}
				else
				{
					num8 = 0f;
				}
				textureColor.a = num2 + num8 * (target - num2);
				float g = textureColor.g;
				float b = textureColor.b;
				float r = textureColor.r;
				global::UnityEngine.Color color = new global::UnityEngine.Color
				{
					r = r,
					g = g,
					b = b
				};
				float num14;
				if (!(num / duration < 0f))
				{
					float num9 = num / duration;
					float num10 = 1f;
					float num11 = num9;
					uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
					uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
					num14 = ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 < num10)) ? num10 : num11))))));
				}
				else
				{
					num14 = 0f;
				}
				color.a = num2 + num14 * (target - num2);
				rawImage.color = color;
				time += global::UnityEngine.Time.deltaTime;
				yield return null;
			}
			textureColor.a = target;
			if (this.rawImage != null)
			{
				this.rawImage.color = textureColor;
			}
			global::CP.SystemUtility.SafeCallback(callback);
			prevOpacitycallback = null;
			opacityCoroutine = null;
		}

		public virtual void Destroy(bool isUnloadAB, bool immediate = false, bool isDestroyGameObject = true)
		{
			if (Model != null)
			{
				T val = Model;
				global::System.Action<global::Sekai.Live2D.Live2DModel> value = OnChangeRenderActive;
				val.OnChangeRenderActive -= value;
				T val2 = Model;
				val2.Destroy(immediate);
				Model = null;
			}
			if (isDestroyGameObject)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
		}
	}
}
