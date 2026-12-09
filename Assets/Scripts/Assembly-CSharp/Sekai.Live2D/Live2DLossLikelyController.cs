using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Live2D
{
	[global::UnityEngine.ExecuteInEditMode]
	public class Live2DLossLikelyController : Live2DModelEffectBase
	{
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float lineRate = 0.65f;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float lineRateRange = 0.15f;

		private global::UnityEngine.Material mat;

		private global::DG.Tweening.Tweener tweener;

		private global::DG.Tweening.Tweener tweener2;

		private global::UnityEngine.Vector2 lineOffset = global::UnityEngine.Vector2.zero;

		private global::UnityEngine.Color subColor;

		private float amount;

		private float timeCount;

		public float LineRate
		{
			get
			{
				return lineRate;
			}
			set
			{
				lineRate = value;
			}
		}

		private void Awake()
		{
			Setup();
		}

		public override void Setup()
		{
			if (mat == null)
			{
				global::UnityEngine.Material original = global::UnityEngine.Resources.Load<global::UnityEngine.Material>("Live2D/Materials/Live2DLossLikely");
				global::UnityEngine.UI.Graphic component = GetComponent<global::UnityEngine.UI.Graphic>();
				component.material = global::UnityEngine.Object.Instantiate(original);
				mat = component.material;
				subColor.r = 0.8f;
				subColor = mat.GetColor(global::Sekai.ShaderPropertyID.SUB_COLOR_ID);
				StartAlphaAnimation();
				timeCount = global::UnityEngine.Random.Range(0f, 0.2f) + 0.05f;
			}
		}

		private void StartAlphaAnimation()
		{
			this.tweener = global::DG.Tweening.DOTween.To(() => subColor.a, (float a) =>
			{
				subColor.a = a;
				mat.SetColor(global::Sekai.ShaderPropertyID.SUB_COLOR_ID, subColor);
			}, global::UnityEngine.Random.Range(0.7f, 0.85f), global::UnityEngine.Random.Range(0.1f, 0.25f));
			global::DG.Tweening.Tweener tweener = this.tweener.SetLoops(2, global::DG.Tweening.LoopType.Yoyo);
			global::DG.Tweening.Tweener tweener2 = this.tweener.SetDelay(global::UnityEngine.Random.Range(0f, 1.5f));
			this.tweener.OnComplete(StartAlphaAnimation);
		}

		private void Update()
		{
			if (global::UnityEngine.Random.Range(0, 100) <= 49)
			{
				float x = global::UnityEngine.Random.Range(0f, 1f);
				lineOffset.x = x;
				mat.SetTextureOffset(global::Sekai.ShaderPropertyID.SUB_TEX_ID, lineOffset);
			}
			float num;
			if (global::UnityEngine.Random.Range(0, 10000) >= 150 && !(timeCount <= 0f))
			{
				mat.SetFloat(global::Sekai.ShaderPropertyID.AMOUNT_ID, 0f);
				num = timeCount;
			}
			else
			{
				float num2 = lineRate;
				float r = global::UnityEngine.Random.Range(num2, num2 + lineRateRange);
				subColor.r = r;
				mat.SetFloat(global::Sekai.ShaderPropertyID.AMOUNT_ID, global::UnityEngine.Random.Range(0.05f, 0.15f));
				num = (timeCount = global::UnityEngine.Random.Range(3f, 5f));
			}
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
