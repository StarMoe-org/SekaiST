using System;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Live2D
{
	[global::UnityEngine.ExecuteInEditMode]
	public class Live2DBlurController : Live2DModelEffectBase
	{
		[global::UnityEngine.RangeAttribute(1f, 3f)]
		[global::UnityEngine.SerializeField]
		private float _intensity = 1f;

		private global::UnityEngine.Material _mat;

		private void Awake()
		{
			Setup();
		}

		public override void Setup()
		{
			if (_mat == null)
			{
				global::UnityEngine.Material original = global::UnityEngine.Resources.Load<global::UnityEngine.Material>("Live2D/Materials/Live2DBlur");
				global::UnityEngine.UI.Graphic component = GetComponent<global::UnityEngine.UI.Graphic>();
				component.material = UnityEngine.Object.Instantiate(original);
				_mat = component.material;
				UpdateParam();
			}
		}

		private void UpdateParam()
		{
			_mat.SetFloat("_Blur", _intensity);
		}

		public void SetBlurIntensity(float intensity)
		{
			if (!(_mat == null))
			{
				float intensity2;
				if (!(intensity < 1f))
				{
					float num = 3f;
					uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(intensity);
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
					intensity2 = ((intensity == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(intensity < num)) ? num : intensity))))));
				}
				else
				{
					intensity2 = 1f;
				}
				_intensity = intensity2;
				UpdateParam();
			}
		}

		public override void Destroy()
		{
			GetComponent<global::UnityEngine.UI.Graphic>().material = null;
			base.Destroy();
		}
	}
}
