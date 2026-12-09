using System;
using System.Collections.Generic;
using CP;

using Sekai.Extensions;

namespace Sekai.Utility
{
	public static class CrystalShopUtility
	{
		

		

		

		

		public static string GetExpiredAtText(global::System.DateTime expiredAt)
		{
			(global::Sekai.Extensions.TimeSpanType, int) tuple = (expiredAt - global::Sekai.TimeUtility.GetCurrentTime()).ToDisplayTypeInt();
			object[] array;
			int num;
			string key;
			object obj3;
			if ((uint)(tuple.Item1 + -1) <= 3u)
			{
				switch (tuple.Item1 + -1)
				{
				case global::Sekai.Extensions.TimeSpanType.minutes:
					array = new object[1];
					num = 1;
					goto IL_00d6;
				case global::Sekai.Extensions.TimeSpanType.hours:
					array = new object[1];
					num = tuple.Item2;
					goto IL_00d6;
				case global::Sekai.Extensions.TimeSpanType.days:
				{
					array = new object[1];
					object obj = tuple.Item2;
					if (obj != null)
					{
						if (!(obj is object))
						{
							goto IL_022a;
						}
						array[0] = obj;
						key = "MSG_COLORFUL_PASS_EXPIRED_UNTIL_HOUR";
					}
					else
					{
						array[0] = obj;
						key = "MSG_COLORFUL_PASS_EXPIRED_UNTIL_HOUR";
					}
					goto IL_025a;
				}
				default:
					{
						return GetExpiredDayText(expiredAt);
					}
					IL_00d6:
					obj3 = num;
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (obj3 != null)
					{
						if (((!array.GetType().GetElementType().IsInstanceOfType(obj3)) ? null : obj3) == null)
						{
							goto IL_022a;
						}
						array[0] = obj3;
						key = "MSG_COLORFUL_PASS_EXPIRED_UNTIL_MINUTE";
					}
					else
					{
						array[0] = obj3;
						key = "MSG_COLORFUL_PASS_EXPIRED_UNTIL_MINUTE";
					}
					goto IL_025a;
					IL_022a:
					throw new global::System.ArrayTypeMismatchException();
					IL_025a:
					return global::Sekai.WordingManager.GetFormat(key, array);
				}
			}
			global::CP.LogUtility.LogError($"想定外のTimeSpanType: {tuple.Item1}");
			return string.Empty;
		}

		private static string GetExpiredDayText(global::System.DateTime expiredAt)
		{
			string text = ((global::System.DateTime)expiredAt).ToString("MM/dd");
			object[] array = new object[1];
			if (text != null)
			{
				array[0] = text;
				return global::Sekai.WordingManager.GetFormat("WORD_COLORFUL_PASS_BALLOON_EXPIRED_AT", array);
			}
			array[0] = text;
			return global::Sekai.WordingManager.GetFormat("WORD_COLORFUL_PASS_BALLOON_EXPIRED_AT", array);
		}
	}
}
