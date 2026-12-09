using UnityEngine;

namespace Sekai.Live2D
{
	public class UIModelView : Live2DModelView<ScenarioModel>
	{
		private global::UnityEngine.Vector2 currentPosition;

		private int depthOffset;

		private int character2dId;

		private string costumeType;

		public global::UnityEngine.Vector3 CurrentPosition
		{
			get
			{
				float x = currentPosition.x;
				float y = currentPosition.y;
				return new global::UnityEngine.Vector3
				{
					x = x,
					y = y
				};
			}
		}

		public int Character2dId => character2dId;

		public string CostumeType => costumeType;

		protected override void Start()
		{
			base.Start();
			currentPosition = global::UnityEngine.Vector2.zero;
		}

		public void SetUp(int character2dId, string costumeType, ScenarioModel model)
		{
			this.character2dId = character2dId;
			this.costumeType = costumeType;
			BindModel(model);
			model.SetCharacterId(this.character2dId);
		}

		private void UpdateLocalPosition()
		{
			rectTransform.anchoredPosition = currentPosition;
		}

		public override void Destroy(bool isUnloadAB, bool immediate = false, bool destroyGameObject = true)
		{
			base.Destroy(isUnloadAB: false, immediate, destroyGameObject);
		}

		public void DestroyModelOnly(bool isUnloadAB, bool immediate = false)
		{
			if (Model != null)
			{
				Model.OnChangeRenderActive -= OnChangeRenderActive;
				Model.Destroy(immediate);
				Model = null;
			}
		}
	}
}
