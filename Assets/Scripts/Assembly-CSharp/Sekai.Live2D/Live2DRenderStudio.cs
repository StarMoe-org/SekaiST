using UnityEngine;

namespace Sekai.Live2D
{
	public class Live2DRenderStudio : global::UnityEngine.MonoBehaviour
	{
		public enum Status
		{
			Ready,
			InUse
		}

		private readonly global::UnityEngine.Vector3 standPositionLandscape;

		private readonly global::UnityEngine.Vector3 standPositionPortrait;

		private readonly global::UnityEngine.Vector3 fixedStagePosition;

		private const float cameraSizeLandscape = 1.5f;

		private const float cameraSizePortrait = 1.2f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform stageRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform backstageRoot;

		private global::UnityEngine.RenderTexture renderTexture;

		private global::UnityEngine.Vector3 standScale = new global::UnityEngine.Vector3
		{
			x = 2.8f,
			y = 2.8f,
			z = 1f
		};

		private Status currentStatus;

		private Live2DModel model;

		private RenderOrientation orientation;

		private global::UnityEngine.Vector2Int textureSize;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Camera renderCamera;

		public Status CurrentStatus
		{
			get
			{
				return currentStatus;
			}
			set
			{
				currentStatus = value;
				global::UnityEngine.GameObject gameObject;
				bool active;
				switch (value)
				{
				default:
					return;
				case Status.Ready:
					gameObject = base.gameObject;
					active = false;
					break;
				case Status.InUse:
					gameObject = base.gameObject;
					active = true;
					break;
				}
				gameObject.SetActive(active);
			}
		}

		public global::UnityEngine.RenderTexture Texture => renderTexture;

		public Live2DModel Model => model;

		public int Index { get; set; }

		public RenderOrientation RenderOrientation => orientation;

		public global::UnityEngine.Camera RenderCamera => renderCamera;

		private void Awake()
		{
			CurrentStatus = Status.Ready;
			model = null;
			orientation = RenderOrientation.Landscape;
		}

		public void Initialize(int index)
		{
			int height;
			int width;
			switch (orientation)
			{
			case RenderOrientation.Landscape:
			{
				global::UnityEngine.Vector2Int vector2Int2 = textureSize;
				int x2 = vector2Int2.x;
				int y2 = vector2Int2.y;
				float num = 1.5f;
				int num2 = y2;
				float num3 = 1.5f;
				int num4 = x2;
				float num12 = (float)num4 * num3;
				uint num13 = ((num12 == num12) ? ((!(num12 < 2.1474836E+09f)) ? 2147483647u : ((num12 > -2.1474836E+09f) ? ((uint)(int)num12) : 2147483648u)) : 0u);
				float num14 = (float)num4 * num3;
				int num15 = (int)num13 ^ ((((num14 == num14) ? ((!(num14 < 2.1474836E+09f)) ? int.MaxValue : ((num14 > -2.1474836E+09f) ? ((int)num14) : int.MinValue)) : 0) ^ int.MinValue) & (((float)num4 * num3 == float.PositiveInfinity) ? (-1) : 0));
				float num16 = (float)num2 * num;
				uint num17 = ((num16 == num16) ? ((!(num16 < 2.1474836E+09f)) ? 2147483647u : ((num16 > -2.1474836E+09f) ? ((uint)(int)num16) : 2147483648u)) : 0u);
				float num18 = (float)num2 * num;
				height = (int)num17 ^ ((((num18 == num18) ? ((!(num18 < 2.1474836E+09f)) ? int.MaxValue : ((num18 > -2.1474836E+09f) ? ((int)num18) : int.MinValue)) : 0) ^ int.MinValue) & (((float)num2 * num == float.PositiveInfinity) ? (-1) : 0));
				width = num15;
				break;
			}
			default:
				width = 0;
				height = 0;
				break;
			case RenderOrientation.Portrait:
			{
				global::UnityEngine.Vector2Int vector2Int = textureSize;
				int x = vector2Int.x;
				int y = vector2Int.y;
				float num = 1.2f;
				int num2 = y;
				float num3 = 1.2f;
				int num4 = x;
				float num5 = (float)num4 * num3;
				uint num6 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? 2147483647u : ((num5 > -2.1474836E+09f) ? ((uint)(int)num5) : 2147483648u)) : 0u);
				float num7 = (float)num4 * num3;
				int num8 = (int)num6 ^ ((((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0) ^ int.MinValue) & (((float)num4 * num3 == float.PositiveInfinity) ? (-1) : 0));
				float num9 = (float)num2 * num;
				uint num10 = ((num9 == num9) ? ((!(num9 < 2.1474836E+09f)) ? 2147483647u : ((num9 > -2.1474836E+09f) ? ((uint)(int)num9) : 2147483648u)) : 0u);
				float num11 = (float)num2 * num;
				height = (int)num10 ^ ((((num11 == num11) ? ((!(num11 < 2.1474836E+09f)) ? int.MaxValue : ((num11 > -2.1474836E+09f) ? ((int)num11) : int.MinValue)) : 0) ^ int.MinValue) & (((float)num2 * num == float.PositiveInfinity) ? (-1) : 0));
				width = num8;
				break;
			}
			}
			renderTexture = new global::UnityEngine.RenderTexture(width, height, 0, global::UnityEngine.RenderTextureFormat.ARGB32);
			renderCamera.targetTexture = renderTexture;
			UpdateIndex(index);
		}

		public void ResizeTexture(int width, int height)
		{
			if (((global::UnityEngine.Vector2Int)textureSize).x != width || ((global::UnityEngine.Vector2Int)textureSize).y != height)
			{
				if (renderTexture != null)
				{
					renderTexture.Release();
					renderTexture = null;
				}
				renderTexture = new global::UnityEngine.RenderTexture(width, height, 0, global::UnityEngine.RenderTextureFormat.ARGB32);
				renderCamera.targetTexture = renderTexture;
			}
		}

		public void SetStandPosition(global::UnityEngine.Vector3 position)
		{
			model.transform.localPosition = position;
		}

		public void SetStandScale(global::UnityEngine.Vector3 scale)
		{
			model.transform.localScale = scale;
		}

		public void UpdateIndex(int index)
		{
			Index = index;
			transform.position = new global::UnityEngine.Vector3
			{
				x = (float)index * 4f + 5f
			};
			gameObject.name = $"Live2DRenderStudio{index + 1}";
		}

		private void UpdateRenderOrientation()
		{
			switch (orientation)
			{
			case RenderOrientation.Landscape:
			{
				model.transform.localPosition = standPositionLandscape;
				renderCamera.orthographicSize = 1.5f;
				global::UnityEngine.Camera camera = renderCamera;
				global::UnityEngine.Transform transform = stageRoot;
				float y = fixedStagePosition.y;
				float z = fixedStagePosition.z;
				float x = fixedStagePosition.x;
				float orthographicSize = camera.orthographicSize;
				transform.localPosition = new global::UnityEngine.Vector3
				{
					x = x * orthographicSize,
					y = y * orthographicSize,
					z = z * orthographicSize
				};
				break;
			}
			case RenderOrientation.Portrait:
				model.transform.localPosition = standPositionPortrait;
				renderCamera.orthographicSize = 1.2f;
				break;
			}
		}

		public void ChangeRenderOrientation(RenderOrientation renderOrientation)
		{
			orientation = renderOrientation;
			UpdateRenderOrientation();
		}

		public void AttachModel(Live2DModel attachModel, RenderOrientation renderOrientation = RenderOrientation.Landscape)
		{
			if (model != null)
			{
				DetachModel();
			}
			model = attachModel;
			model.transform.parent = stageRoot;
			orientation = renderOrientation;
			UpdateRenderOrientation();
			model.transform.localScale = standScale;
			model.SetRenderStudioReference(this);
			CurrentStatus = Status.InUse;
		}

		public void DetachModel()
		{
			if (model != null)
			{
				model.transform.parent = backstageRoot;
				model.transform.parent = null;
				model.SetRenderStudioReference(null);
				model = null;
			}
			CurrentStatus = Status.Ready;
		}

		public void Destroy()
		{
			if (renderTexture != null)
			{
				renderTexture.Release();
				renderTexture = null;
			}
			if (model != null)
			{
				model.transform.parent = null;
			}
			global::UnityEngine.Object.Destroy(gameObject);
		}

		public Live2DRenderStudio()
		{
			fixedStagePosition.z = 0f;
			standPositionLandscape.x = 0f;
			standPositionLandscape.y = 0.383f;
			standPositionLandscape.z = 0f;
			standPositionPortrait.x = 0f;
			standPositionPortrait.y = 0.697f;
			standPositionPortrait.z = 0f;
			fixedStagePosition.x = 0f;
			fixedStagePosition.y = -1f;
			textureSize = new global::UnityEngine.Vector2Int(1536, 1024);
		}
	}
}
