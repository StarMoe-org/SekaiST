using UnityEngine;

namespace Sekai.Live2D
{
	public class Live2DModelEffectBase : global::UnityEngine.MonoBehaviour
	{
		public virtual void Setup()
		{
		}

		public virtual void Destroy()
		{
			global::UnityEngine.Object.Destroy(this);
		}
	}
}
