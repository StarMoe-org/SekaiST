using System;
using System.Collections.Generic;
using UnityEngine;

namespace Sekai.Live2D
{
	[global::System.SerializableAttribute]
	public class Live2DBuildModelData : global::UnityEngine.ScriptableObject
	{
		public string Moc3FileName;

		public string[] TextureNames;

		public string PhysicsFileName;

		public string UserDataFileName;

		public Live2DBuildMotion[] AdditionalMotionData;

		public global::System.Collections.Generic.List<global::Sekai.Live2D.Live2DCategoryBlendExtentionRule> CategoryRules;
	}
}
