using System;

namespace MatterLib;

public static class StringHelper
{
	public static string FormatWith(this string format, params object[] args)
	{
		int a_ = 1;
		string result = default;
		while (true)
		{
			if (true)
			{
			}
			bool flag = format == null;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flag)
					{
						num = 1;
						continue;
					}
					result = string.Format(format, args);
					num = 0;
					continue;
				case 1:
					throw new ArgumentNullException(Vector3FloatEx.b("뛏뷑ꛓ믕맗껙", a_));
				case 0:
					return result;
				}
				break;
			}
		}
	}

	public static string FormatWith(this string format, IFormatProvider provider, params object[] args)
	{
		int a_ = 13;
		string result = default;
		while (true)
		{
			bool flag = format == null;
			if (true)
			{
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 2;
						continue;
					}
					result = string.Format(provider, format, args);
					num = 0;
					continue;
				case 2:
					throw new ArgumentNullException(Vector3FloatEx.b("뫛뇝鋟迡藣鋥", a_));
				case 0:
					return result;
				}
				break;
			}
		}
	}
}
