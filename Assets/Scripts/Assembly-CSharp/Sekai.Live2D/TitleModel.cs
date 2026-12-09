using System;
using Live2D.Cubism.Core;
using Live2D.Cubism.Framework;
using Live2D.Cubism.Rendering;
using ReSekai.Decompiler;
using UnityEngine;

namespace Sekai.Live2D
{
	public class TitleModel : Live2DModel
	{
		protected global::UnityEngine.Vector2Int textureSize = new global::UnityEngine.Vector2Int(1536, 1536);

		private float breathValue;

		private global::Live2D.Cubism.Core.CubismParameter refBreath;

		public global::Live2D.Cubism.Core.CubismParameter BreathParam => breathParam;

		public global::UnityEngine.Vector2Int TextureSize => textureSize;

		public override void Initialize(global::Live2D.Cubism.Core.CubismModel model)
		{
			base.Initialize(model);
		}

		public override void BuildModelComponent()
		{
			animator = gameObject.AddComponent<global::UnityEngine.Animator>();
			renderController = GetComponent<global::Live2D.Cubism.Rendering.CubismRenderController>();
			renderController.SortingMode = global::Live2D.Cubism.Rendering.CubismSortingMode.BackToFrontOrder;
			cubismEyeBlinkController = gameObject.AddComponent<global::Live2D.Cubism.Framework.CubismEyeBlinkController>();
			cubismEyeBlinkController.BlendMode = global::Live2D.Cubism.Framework.CubismParameterBlendMode.Override;
			global::Live2D.Cubism.Core.CubismParameter cubismParameter = Model.Parameters.FindById("PARAM_EYE_L_OPEN");
			if (cubismParameter != null && cubismParameter.GetComponent<global::Live2D.Cubism.Framework.CubismEyeBlinkParameter>() == null)
			{
				global::Live2D.Cubism.Framework.CubismEyeBlinkParameter cubismEyeBlinkParameter = cubismParameter.gameObject.AddComponent<global::Live2D.Cubism.Framework.CubismEyeBlinkParameter>();
			}
			global::Live2D.Cubism.Core.CubismParameter cubismParameter2 = Model.Parameters.FindById("PARAM_EYE_R_OPEN");
			if (cubismParameter2 != null && cubismParameter2.GetComponent<global::Live2D.Cubism.Framework.CubismEyeBlinkParameter>() == null)
			{
				global::Live2D.Cubism.Framework.CubismEyeBlinkParameter cubismEyeBlinkParameter2 = cubismParameter2.gameObject.AddComponent<global::Live2D.Cubism.Framework.CubismEyeBlinkParameter>();
			}
			eyeBlinkController = gameObject.AddComponent<Live2DEyeBlinkController>();
			Live2DEyeBlinkController live2DEyeBlinkController = eyeBlinkController;
			live2DEyeBlinkController.Mean = 3f;
			live2DEyeBlinkController.WakeUp();
			breathParam = Model.Parameters.FindById("PARAM_BREATH");
			if (breathParam != null)
			{
				breathDegree = UnityEngine.Random.Range(0, 360);
				SetBreathCycle(4f);
				breathInfluence = 1f;
			}
			refBreath = null;
		}

		public void SetBreathReference(TitleModel targetModel)
		{
			refBreath = targetModel.breathParam;
		}

		public void SetRenderTextureSize(global::UnityEngine.Vector2Int size)
		{
			textureSize = size;
		}

		public override void SetRenderStudioReference(Live2DRenderStudio renderStudio)
		{
			base.renderStudio = renderStudio;
			if (base.renderStudio != null)
			{
				renderStudio.ResizeTexture(((global::UnityEngine.Vector2Int)textureSize).x, ((global::UnityEngine.Vector2Int)textureSize).y);
				float x = global::UnityEngine.Vector3.one.x;
				float y = global::UnityEngine.Vector3.one.y;
				float z = global::UnityEngine.Vector3.one.z;
				renderStudio.SetStandScale(new global::UnityEngine.Vector3
				{
					x = x * 2.4f,
					y = y * 2.4f,
					z = z * 2.4f
				});
				renderStudio.SetStandPosition(new global::UnityEngine.Vector3
				{
					z = 1f
				});
				renderTexture = renderStudio.Texture;
			}
		}

		public void SetRenderStudioReference(Live2DRenderStudio renderStudio, global::UnityEngine.Vector2Int textureSize)
		{
			base.renderStudio = renderStudio;
			if (base.renderStudio != null)
			{
				renderStudio.ResizeTexture(textureSize.x, textureSize.y);
				renderStudio.SetStandScale(new global::UnityEngine.Vector3
				{
					x = 2.4f,
					y = 2.4f,
					z = 1f
				});
				renderStudio.SetStandPosition(new global::UnityEngine.Vector3
				{
					z = 1f
				});
				renderTexture = renderStudio.Texture;
			}
		}

		protected override void LateUpdate()
		{
			if (breathParam != null)
			{
				if (refBreath == null)
				{
					float num = breathDegree;
					float num2 = breathVector;
					float deltaTimeK = global::Sekai.SekaiSingletonManager.DeltaTimeK;
					breathDegree = ((num + num2 * deltaTimeK >= 360f) ? (num + num2 * deltaTimeK + -360f) : (num + num2 * deltaTimeK));
					float num3 = global::ReSekai.Decompiler.NativeImports.sinf(((num + num2 * deltaTimeK >= 360f) ? (num + num2 * deltaTimeK + -360f) : (num + num2 * deltaTimeK)) * ((float)3.141592653589793 / 180f));
					global::Live2D.Cubism.Core.CubismParameter cubismParameter = breathParam;
					breathValue = num3 * 0.5f + 0.5f;
					cubismParameter.Value = num3 * 0.5f + 0.5f;
				}
				else
				{
					global::Live2D.Cubism.Core.CubismParameter cubismParameter2 = refBreath;
					breathParam.Value = cubismParameter2.Value;
				}
			}
		}
	}
}
