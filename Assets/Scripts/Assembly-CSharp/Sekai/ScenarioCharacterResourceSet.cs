using System;

namespace Sekai
{
	[global::System.SerializableAttribute]
	public struct ScenarioCharacterResourceSet
	{
		public int Character2dId;

		public string CostumeType;

		public ScenarioCharacterResourceSet(int character2dId, string costumeType)
		{
			Character2dId = character2dId;
			CostumeType = costumeType;
		}

		public static string GetResourceKey(int characterId, string costumeType)
		{
			return costumeType;
		}

		public string GetResourceKey()
		{
			return CostumeType;
		}

		public string GetExceptionCostumeKey()
		{
			return $"{Character2dId:D3}_casual";
		}
	}
}
