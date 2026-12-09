using System.Collections.Generic;

using JsonFx.Json;

namespace CP
{
	public static class JWTSerializer
	{
		public class MyJsonSerializer 
		{
			public string Serialize(object obj)
			{
				return global::JsonFx.Json.JsonWriter.Serialize(obj);
			}

			public T Deserialize<T>(string json)
			{
				return JsonSerializer.FromJson<T>(json);
			}
		}

		public static void Initialize()
		{
			
		}

		

		public static string Decode(string token, string key)
		{
			
		 return default; }
	}
}
