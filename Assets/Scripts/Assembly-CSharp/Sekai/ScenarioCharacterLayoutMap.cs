using System.Collections.Generic;
using UnityEngine;

namespace Sekai
{
	public class ScenarioCharacterLayoutMap
	{
		private global::System.Collections.Generic.Dictionary<global::Sekai.ScenarioSnippetCharacterLayoutMode.ScenarioCharacterLayoutMode, global::Sekai.ScenarioCharacterTransformMap> layoutMap = new global::System.Collections.Generic.Dictionary<global::Sekai.ScenarioSnippetCharacterLayoutMode.ScenarioCharacterLayoutMode, global::Sekai.ScenarioCharacterTransformMap>();

		private static readonly global::UnityEngine.Vector3 defaultModeScale = new global::UnityEngine.Vector3
		{
			x = 1f,
			y = 1f,
			z = 1f
		};

		private static readonly global::UnityEngine.Vector3 threeModescale = new global::UnityEngine.Vector3
		{
			x = 0.9f,
			y = 0.9f,
			z = 0.9f
		};

		public void Initialize(global::UnityEngine.Vector3 overPosition)
		{
			global::System.Collections.Generic.Dictionary<global::Sekai.ScenarioCharacterLayout.Side, global::Sekai.ScenarioCharacterTransformData> dictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.ScenarioCharacterLayout.Side, global::Sekai.ScenarioCharacterTransformData>();
			global::UnityEngine.Vector3 scale = defaultModeScale;
			dictionary.Add(ScenarioCharacterLayout.Side.Center, new ScenarioCharacterTransformData
			{
				_Scale = scale
			});
			global::UnityEngine.Vector3 scale2 = defaultModeScale;
			dictionary.Add(ScenarioCharacterLayout.Side.CenterUnder, new ScenarioCharacterTransformData
			{
				_Scale = scale2
			});
			global::UnityEngine.Vector3 scale3 = defaultModeScale;
			dictionary.Add(ScenarioCharacterLayout.Side.Left, new ScenarioCharacterTransformData
			{
				_Position = 
				{
					x = -350f
				},
				_Scale = scale3
			});
			global::UnityEngine.Vector3 scale4 = defaultModeScale;
			dictionary.Add(ScenarioCharacterLayout.Side.LeftInside, new ScenarioCharacterTransformData
			{
				_Position = 
				{
					x = -350f
				},
				_Scale = scale4
			});
			global::UnityEngine.Vector3 scale5 = defaultModeScale;
			dictionary.Add(ScenarioCharacterLayout.Side.LeftOver, new ScenarioCharacterTransformData
			{
				_Position = 
				{
					x = -overPosition.x,
					y = -overPosition.y
				},
				_Scale = scale5
			});
			global::UnityEngine.Vector3 scale6 = defaultModeScale;
			dictionary.Add(ScenarioCharacterLayout.Side.Right, new ScenarioCharacterTransformData
			{
				_Position = 
				{
					x = 350f
				},
				_Scale = scale6
			});
			global::UnityEngine.Vector3 scale7 = defaultModeScale;
			dictionary.Add(ScenarioCharacterLayout.Side.RightInside, new ScenarioCharacterTransformData
			{
				_Position = 
				{
					x = 350f
				},
				_Scale = scale7
			});
			global::UnityEngine.Vector3 scale8 = defaultModeScale;
			dictionary.Add(ScenarioCharacterLayout.Side.RightOver, new ScenarioCharacterTransformData
			{
				_Position = 
				{
					x = overPosition.x,
					y = -overPosition.y
				},
				_Scale = scale8
			});
			ScenarioCharacterTransformMap value = new ScenarioCharacterTransformMap(dictionary);
			global::System.Collections.Generic.Dictionary<global::Sekai.ScenarioCharacterLayout.Side, global::Sekai.ScenarioCharacterTransformData> dictionary2 = new global::System.Collections.Generic.Dictionary<global::Sekai.ScenarioCharacterLayout.Side, global::Sekai.ScenarioCharacterTransformData>();
			global::UnityEngine.Vector3 scale9 = threeModescale;
			dictionary2.Add(ScenarioCharacterLayout.Side.Center, new ScenarioCharacterTransformData
			{
				_Scale = scale9
			});
			global::UnityEngine.Vector3 scale10 = threeModescale;
			dictionary2.Add(ScenarioCharacterLayout.Side.CenterUnder, new ScenarioCharacterTransformData
			{
				_Scale = scale10
			});
			global::UnityEngine.Vector3 scale11 = threeModescale;
			dictionary2.Add(ScenarioCharacterLayout.Side.Left, new ScenarioCharacterTransformData
			{
				_Position = 
				{
					x = -550f
				},
				_Scale = scale11
			});
			global::UnityEngine.Vector3 scale12 = threeModescale;
			dictionary2.Add(ScenarioCharacterLayout.Side.LeftInside, new ScenarioCharacterTransformData
			{
				_Position = 
				{
					x = -550f
				},
				_Scale = scale12
			});
			global::UnityEngine.Vector3 scale13 = threeModescale;
			dictionary2.Add(ScenarioCharacterLayout.Side.LeftOver, new ScenarioCharacterTransformData
			{
				_Position = 
				{
					x = -overPosition.x,
					y = -overPosition.y
				},
				_Scale = scale13
			});
			global::UnityEngine.Vector3 scale14 = threeModescale;
			dictionary2.Add(ScenarioCharacterLayout.Side.Right, new ScenarioCharacterTransformData
			{
				_Position = 
				{
					x = 550f
				},
				_Scale = scale14
			});
			global::UnityEngine.Vector3 scale15 = threeModescale;
			dictionary2.Add(ScenarioCharacterLayout.Side.RightInside, new ScenarioCharacterTransformData
			{
				_Position = 
				{
					x = 550f
				},
				_Scale = scale15
			});
			global::UnityEngine.Vector3 scale16 = threeModescale;
			dictionary2.Add(ScenarioCharacterLayout.Side.RightOver, new ScenarioCharacterTransformData
			{
				_Position = 
				{
					x = overPosition.x,
					y = -overPosition.y
				},
				_Scale = scale16
			});
			ScenarioCharacterTransformMap value2 = new ScenarioCharacterTransformMap(dictionary2);
			layoutMap.Add(ScenarioSnippetCharacterLayoutMode.ScenarioCharacterLayoutMode.DefaultMode, value);
			layoutMap.Add(ScenarioSnippetCharacterLayoutMode.ScenarioCharacterLayoutMode.ThreeMode, value2);
		}

		public ScenarioCharacterTransformData FindBy(ScenarioSnippetCharacterLayoutMode.ScenarioCharacterLayoutMode mode, ScenarioCharacterLayout.Side side)
		{
			return layoutMap[mode].FindBy(side);
		}
	}
}
