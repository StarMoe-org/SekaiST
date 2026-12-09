using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Live2D
{
	[global::UnityEngine.ExecuteInEditMode]
	public class Live2DHologramController : Live2DModelEffectBase
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color subColor;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float lineRateRange = 0.15f;

		private global::UnityEngine.Material mat;

		private global::DG.Tweening.Tweener tweener;

		private global::DG.Tweening.Tweener tweener2;

		private global::UnityEngine.Vector2 lineOffset = global::UnityEngine.Vector2.zero;

		private float amount;

		private float timeCount;

		private void Awake()
		{
			Setup();
		}

		public override void Setup()
		{
			if (mat == null)
			{
				global::UnityEngine.Material original = global::UnityEngine.Resources.Load<global::UnityEngine.Material>("Live2D/Materials/Live2DHologram");
				global::UnityEngine.UI.Graphic component = GetComponent<global::UnityEngine.UI.Graphic>();
				component.material = global::UnityEngine.Object.Instantiate(original);
				mat = component.material;
				subColor = mat.GetColor(global::Sekai.ShaderPropertyID.SUB_COLOR_ID);
				timeCount = global::UnityEngine.Random.Range(0f, 0.2f) + 0.05f;
			}
		}

		private void StartAlphaAnimation()
		{
			this.tweener = global::DG.Tweening.DOTween.To(() => subColor.a, (float a) =>
			{
				subColor.a = a;
				mat.SetColor(global::Sekai.ShaderPropertyID.SUB_COLOR_ID, subColor);
			}, global::UnityEngine.Random.Range(0.9f, 0.9f), global::UnityEngine.Random.Range(0.05f, 0.125f));
			global::DG.Tweening.Tweener tweener = this.tweener.SetLoops(2, global::DG.Tweening.LoopType.Yoyo);
			global::DG.Tweening.Tweener tweener2 = this.tweener.SetDelay(global::UnityEngine.Random.Range(0f, 0.1f));
			this.tweener.OnComplete(StartAlphaAnimation);
		}

		private void Update()
		{
			float num;
			if (global::UnityEngine.Random.Range(0, 10000) >= 150)
			{
				num = timeCount;
				if (!(num <= 0f))
				{
					goto IL_0160;
				}
			}
			mat.SetFloat(global::Sekai.ShaderPropertyID.LINE_ID, global::UnityEngine.Random.Range(0.6f, 0.8f));
			float a = global::UnityEngine.Random.Range(0.85f, 0.9f);
			global::UnityEngine.Material material = mat;
			subColor.a = a;
			float g = subColor.g;
			float b = subColor.b;
			float r = subColor.r;
			material.SetColor(global::Sekai.ShaderPropertyID.SUB_COLOR_ID, new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			});
			num = (timeCount = global::UnityEngine.Random.Range(0f, 0.5f));
			IL_0160:
			timeCount = num - global::UnityEngine.Time.deltaTime;
		}

		public override void Destroy()
		{
			global::DG.Tweening.Tweener tweener = this.tweener;
			if (tweener != null)
			{
				if (!tweener.IsActive())
				{
					tweener.Kill();
				}
			}
			else
			{
				tweener.Kill();
			}
			base.Destroy();
			GetComponent<global::UnityEngine.UI.Graphic>().material = null;
		}
	}
}
