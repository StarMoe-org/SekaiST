using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Live2D
{
	[global::UnityEngine.ExecuteInEditMode]
	public class Live2DShadeTreeWideController : Live2DModelEffectBase
	{
		public enum Status
		{
			Ready,
			Animation
		}

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float baseWeight;

		private global::UnityEngine.Material mat;

		private float shine = 0.55f;

		private float restTime;

		private global::UnityEngine.Vector2 offset = global::UnityEngine.Vector2.zero;

		public float BaseWeight
		{
			get
			{
				return baseWeight;
			}
			set
			{
				baseWeight = value;
				mat.SetFloat(global::Sekai.ShaderPropertyID.WEIGHT_ID, baseWeight);
			}
		}

		public global::UnityEngine.RectTransform ReferenceTransform { get; set; }

		private void Awake()
		{
			Setup();
		}

		public override void Setup()
		{
			if (mat == null)
			{
				global::UnityEngine.Material original = global::UnityEngine.Resources.Load<global::UnityEngine.Material>("Live2D/Materials/Live2DShadeTreeWide");
				global::UnityEngine.UI.Graphic component = GetComponent<global::UnityEngine.UI.Graphic>();
				component.material = global::UnityEngine.Object.Instantiate(original);
				mat = component.material;
				mat.SetFloat(global::Sekai.ShaderPropertyID.BLACK_ID, 0.6f);
				mat.SetFloat(global::Sekai.ShaderPropertyID.SHINE_ID, shine);
				mat.SetFloat(global::Sekai.ShaderPropertyID.WEIGHT_ID, baseWeight);
				restTime = 1f;
				UpdateParam();
			}
		}

		public void SetMaskOffset(global::UnityEngine.Vector2 offset)
		{
			mat.SetTextureOffset(global::Sekai.ShaderPropertyID.MASK_TEX_ID, offset);
		}

		private void Update()
		{
			baseWeight = global::UnityEngine.Random.Range(-0.075f, 0f);
			if (global::UnityEngine.Random.Range(0, 10000) <= 1250)
			{
				UpdateParam();
			}
			if (ReferenceTransform != null)
			{
				global::UnityEngine.Vector3 anchoredPosition3D = ReferenceTransform.anchoredPosition3D;
				float x = global::Sekai.ScreenManager.Instance.ContentSize.x;
				offset = new global::UnityEngine.Vector2
				{
					x = anchoredPosition3D.x / x
				};
				SetMaskOffset(new global::UnityEngine.Vector2
				{
					x = anchoredPosition3D.x / x
				});
			}
		}

		private void UpdateParam()
		{
			mat.SetFloat(global::Sekai.ShaderPropertyID.WEIGHT_ID, baseWeight);
		}

		public override void Destroy()
		{
			base.Destroy();
			GetComponent<global::UnityEngine.UI.Graphic>().material = null;
		}
	}
}
