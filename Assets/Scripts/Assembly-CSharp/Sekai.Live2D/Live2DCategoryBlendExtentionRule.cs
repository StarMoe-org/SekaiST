using System;

namespace Sekai.Live2D
{
	[global::System.SerializableAttribute]
	public class Live2DCategoryBlendExtentionRule
	{
		public enum BlendType
		{
			ThroughNutral,
			Direct
		}

		public string CagegoryFrom;

		public string CagegoryTo;

		public BlendType NoLinkBlendRule;
	}
}
