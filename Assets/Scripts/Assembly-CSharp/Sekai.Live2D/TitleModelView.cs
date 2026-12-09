using UnityEngine;

namespace Sekai.Live2D
{
	public class TitleModelView : Live2DModelView<TitleModel>
	{
		protected override void Start()
		{
			coroutineExecutor = Live2DManager.Instance;
			TitleModel model = Model;
			global::UnityEngine.RectTransform rectTransform = base.rectTransform;
			global::UnityEngine.Vector2Int textureSize = model.TextureSize;
			rectTransform.sizeDelta = new global::UnityEngine.Vector2
			{
				x = textureSize.x,
				y = textureSize.y
			};
		}

		protected override void UpdateRenderOrientation()
		{
		}
	}
}
