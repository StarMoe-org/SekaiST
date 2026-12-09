using CP;
using UnityEngine;

namespace Sekai
{
	public class NotDataStampCardContent : BaseStampCardContent
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject cover;

		public override void SetupContent()
		{
			SetupCardNumber();
			SetupCover();
		}

		protected override void SetupCover()
		{
			
			
			
		}
	}
}
