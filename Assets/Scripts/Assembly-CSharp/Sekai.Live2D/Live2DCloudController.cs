using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Live2D
{
	[global::UnityEngine.ExecuteInEditMode]
	public class Live2DCloudController : Live2DModelEffectBase
	{
		private global::UnityEngine.Material mat;

		private float shine;

		private float restTime;

		private global::DG.Tweening.Tweener tweener;

		private global::UnityEngine.Color subColor;

		private void Awake()
		{
			Setup();
		}

		public override void Setup()
		{
			if (mat == null)
			{
				global::UnityEngine.Material original = global::UnityEngine.Resources.Load<global::UnityEngine.Material>("Live2D/Materials/Live2DCloud");
				global::UnityEngine.UI.Graphic component = GetComponent<global::UnityEngine.UI.Graphic>();
				component.material = global::UnityEngine.Object.Instantiate(original);
				mat = component.material;
				mat.SetFloat(global::Sekai.ShaderPropertyID.SHINE_ID, shine);
				subColor = mat.GetColor(global::Sekai.ShaderPropertyID.SUB_COLOR_ID);
				restTime = 1f;
				UpdateParam();
				StartWeightAnimation();
			}
		}

		public void SetOffset(global::UnityEngine.Vector2 offset)
		{
			mat.SetTextureOffset(global::Sekai.ShaderPropertyID.SUB_TEX_ID, offset);
		}

		private void StartWeightAnimation()
		{
			this.tweener = global::DG.Tweening.DOTween.To(() => subColor.a, (float a) =>
			{
				subColor.a = a;
				mat.SetColor(global::Sekai.ShaderPropertyID.SUB_COLOR_ID, subColor);
			}, global::UnityEngine.Random.Range(0.1f, 0.3f), global::UnityEngine.Random.Range(1f, 3f));
			global::DG.Tweening.Tweener tweener = this.tweener.SetLoops(2, global::DG.Tweening.LoopType.Yoyo);
			global::DG.Tweening.Tweener tweener2 = this.tweener.SetDelay(global::UnityEngine.Random.Range(0f, 1f));
			this.tweener.OnComplete(StartWeightAnimation);
		}

		private void UpdateParam()
		{
			mat.SetFloat(global::Sekai.ShaderPropertyID.SHINE_ID, shine);
		}

		public override void Destroy()
		{
			base.Destroy();
			GetComponent<global::UnityEngine.UI.Graphic>().material = null;
		}
	}
}
