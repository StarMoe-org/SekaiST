using UnityEngine;

namespace Sekai
{
	public struct ScenarioCharacterTransformData
	{
		internal global::UnityEngine.Vector3 _Position;

		internal global::UnityEngine.Vector3 _Scale;

		public readonly global::UnityEngine.Vector3 Position => _Position;

		public readonly global::UnityEngine.Vector3 Scale => _Scale;

		public ScenarioCharacterTransformData(global::UnityEngine.Vector3 position, global::UnityEngine.Vector3 scale)
		{
			this._Position = position;
			this._Scale = scale;
		}
	}
}
