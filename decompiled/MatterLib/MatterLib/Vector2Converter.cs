using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;

namespace MatterLib;

public class Vector2Converter : TypeConverter
{
	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
	{
		bool result = default;
		while (true)
		{
			if (true)
			{
			}
			int num = 1;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 1:
					num = ((sourceType == typeof(string)) ? 4 : 3);
					continue;
				case 3:
					num = 2;
					continue;
				case 2:
					num2 = (base.CanConvertFrom(context, sourceType) ? 1 : 0);
					goto IL_0066;
				case 4:
					num2 = 1;
					goto IL_0066;
				case 0:
					{
						return result;
					}
					IL_0066:
					result = (byte)num2 != 0;
					num = 0;
					continue;
				}
				break;
			}
		}
	}

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		switch (0)
		{
		}
		double[] array = default;
		int num3 = default;
		object result = default;
		bool flag = default;
		while (true)
		{
			string text = value as string;
			int num = 4;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 4:
					num = ((!string.IsNullOrEmpty(text)) ? 16 : 0);
					continue;
				case 2:
					text = text.Substring(1, text.Length - 2);
					num = 9;
					continue;
				case 9:
				{
					array = text.Split(',').Select((string A_0) =>
					{
						double.TryParse(A_0, out var result2);
						return result2;
					}).ToArray();
					int num2 = array.Length;
					num3 = num2;
					num = 3;
					continue;
				}
				case 15:
					num = 1;
					continue;
				case 1:
					if (num3 != 2)
					{
						if (true)
						{
						}
						num = 14;
					}
					else
					{
						result = new Vector2(array[0], array[1]);
						num = 5;
					}
					continue;
				case 16:
					num = 6;
					continue;
				case 6:
					num4 = ((text.Length > 3) ? 1 : 0);
					goto IL_01a6;
				case 10:
					num = 15;
					continue;
				case 3:
					if (num3 != 1)
					{
						num = 10;
						continue;
					}
					result = new Vector2(array[0], array[0]);
					num = 8;
					continue;
				case 0:
					num4 = 0;
					goto IL_01a6;
				case 11:
					if (!flag)
					{
						result = base.ConvertFrom(context, culture, value);
						num = 7;
					}
					else
					{
						num = 2;
					}
					continue;
				case 12:
					result = 0;
					num = 13;
					continue;
				case 14:
					num = 12;
					continue;
				case 5:
				case 7:
				case 8:
				case 13:
					{
						return result;
					}
					IL_01a6:
					flag = (byte)num4 != 0;
					num = 11;
					continue;
				}
				break;
			}
		}
	}
}
