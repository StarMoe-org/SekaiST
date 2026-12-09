using System;
using CP;

namespace Sekai
{
	[global::System.SerializableAttribute]
	public class ScenarioSnippetCharacterLayoutMode
	{
		public enum ScenarioCharacterLayoutMode
		{
			DefaultMode = 0,
			ThreeMode = 3
		}

		public ScenarioCharacterLayoutMode CharacterLayoutMode;

		public static ScenarioCharacterLayoutMode ConvertFrom(string str)
		{
			if (!(str == "MODE_DEFAULT"))
			{
				if (str == "MODE_THREE")
				{
					return ScenarioCharacterLayoutMode.ThreeMode;
				}
				global::CP.LogUtility.LogError("指定されたCharacterLayoutModeは存在しませんでした\n指定されたモード：" + str + "\n自動的にデフォルトモードに設定します");
				return ScenarioCharacterLayoutMode.DefaultMode;
			}
			return ScenarioCharacterLayoutMode.DefaultMode;
		}
	}
}
