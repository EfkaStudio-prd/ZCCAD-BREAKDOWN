using System;
using ClipperLib;

namespace MatterLib;

public static class IntPointHelper
{
	public static IntPoint Cross(this IntPoint left, IntPoint right)
	{
		if (true)
		{
		}
		IntPoint result = new IntPoint(left.Y * right.Z - left.Z * right.Y, left.Z * right.X - left.X * right.Z, left.X * right.Y - left.Y * right.X);
		result.Width = left.Width;
		result.Speed = left.Speed;
		return result;
	}

	public static long CrossXy(this IntPoint left, IntPoint right)
	{
		if (true)
		{
		}
		return left.X * right.Y - left.Y * right.X;
	}

	public static bool IsShorterThen(this IntPoint thisPoint, long len)
	{
		switch (0)
		{
		}
		bool result = default;
		bool flag2 = default;
		bool flag3 = default;
		bool flag = default;
		while (true)
		{
			int num = 11;
			while (true)
			{
				int num4;
				int num3;
				int num2;
				switch (num)
				{
				case 11:
					num = ((thisPoint.X > len) ? 3 : 9);
					continue;
				case 0:
					num = ((thisPoint.Y > len) ? 16 : 8);
					continue;
				case 18:
					num4 = 1;
					goto IL_01fa;
				case 8:
					num = 19;
					continue;
				case 19:
					num3 = ((thisPoint.Y < -len) ? 1 : 0);
					goto IL_019a;
				case 17:
					result = false;
					num = 13;
					continue;
				case 3:
					num2 = 1;
					goto IL_0179;
				case 9:
					num = 2;
					continue;
				case 2:
					num2 = ((thisPoint.X < -len) ? 1 : 0);
					goto IL_0179;
				case 15:
					result = false;
					num = 20;
					continue;
				case 16:
					num3 = 1;
					goto IL_019a;
				case 4:
					num = 21;
					continue;
				case 21:
					num4 = ((thisPoint.Z < -len) ? 1 : 0);
					goto IL_01fa;
				case 5:
					num = (flag2 ? 15 : 0);
					continue;
				case 7:
					num = ((!flag3) ? 14 : 10);
					continue;
				case 14:
					if (thisPoint.Z > len)
					{
						num = 18;
						continue;
					}
					if (true)
					{
					}
					num = 4;
					continue;
				case 10:
					result = false;
					num = 1;
					continue;
				case 12:
					if (!flag)
					{
						result = thisPoint.LengthSquared() <= len * len;
						num = 6;
					}
					else
					{
						num = 17;
					}
					continue;
				case 1:
				case 6:
				case 13:
				case 20:
					{
						return result;
					}
					IL_0179:
					flag2 = (byte)num2 != 0;
					num = 5;
					continue;
					IL_019a:
					flag3 = (byte)num3 != 0;
					num = 7;
					continue;
					IL_01fa:
					flag = (byte)num4 != 0;
					num = 12;
					continue;
				}
				break;
			}
		}
	}

	public static double LengthMm(this IntPoint thisPoint)
	{
		double num = (double)thisPoint.X / 1000.0;
		double num2 = (double)thisPoint.Y / 1000.0;
		double num3 = (double)thisPoint.Z / 1000.0;
		double result = Math.Sqrt(num * num + num2 * num2 + num3 * num3);
		if (true)
		{
		}
		return result;
	}

	public static bool LongerThen(this IntPoint p0, long len)
	{
		return !p0.ShorterThen(len);
	}

	public static IntPoint Normal(this IntPoint thisPoint, long len)
	{
		switch (0)
		{
		}
		IntPoint result = default;
		while (true)
		{
			long num = thisPoint.Length();
			bool flag = num < 1;
			int num2 = 3;
			while (true)
			{
				switch (num2)
				{
				case 3:
					if (flag)
					{
						num2 = 1;
						continue;
					}
					result = thisPoint * len / num;
					num2 = 0;
					continue;
				case 0:
					if (1 == 0)
					{
					}
					goto case 2;
				case 1:
				{
					IntPoint intPoint = new IntPoint(len, 0L, 0L);
					intPoint.Width = thisPoint.Width;
					intPoint.Speed = thisPoint.Speed;
					result = intPoint;
					num2 = 2;
					continue;
				}
				case 2:
					return result;
				}
				break;
			}
		}
	}

	public static string OutputInMm(this IntPoint thisPoint)
	{
		int a_ = 15;
		if (true)
		{
		}
		return string.Format(Vector3FloatEx.b("藝鯟틡駣쫥鏧\udbe9釫십误샱觳꯵", a_), (double)thisPoint.X / 1000.0, (double)thisPoint.Y / 1000.0, (double)thisPoint.Z / 1000.0);
	}

	public static IntPoint SetLength(this IntPoint thisPoint, long len)
	{
		switch (0)
		{
		}
		IntPoint result = default;
		while (true)
		{
			if (true)
			{
			}
			long num = thisPoint.Length();
			bool flag = num < 1;
			int num2 = 3;
			while (true)
			{
				switch (num2)
				{
				case 3:
					if (flag)
					{
						num2 = 1;
						continue;
					}
					result = thisPoint * len / num;
					num2 = 2;
					continue;
				case 1:
				{
					IntPoint intPoint = new IntPoint(len, 0L, 0L);
					intPoint.Width = thisPoint.Width;
					intPoint.Speed = thisPoint.Speed;
					result = intPoint;
					num2 = 0;
					continue;
				}
				case 0:
				case 2:
					return result;
				}
				break;
			}
		}
	}

	public static bool shorterThen(this IntPoint polygon, long length)
	{
		bool flag2 = default;
		bool result = default;
		bool flag = default;
		while (true)
		{
			int num = 4;
			while (true)
			{
				int num3;
				int num2;
				switch (num)
				{
				case 4:
					num = ((polygon.X > length) ? 7 : 11);
					continue;
				case 9:
					num = ((polygon.Y <= length) ? 8 : 0);
					continue;
				case 11:
					num = 13;
					continue;
				case 13:
					num3 = ((polygon.X < -length) ? 1 : 0);
					goto IL_00b7;
				case 1:
					num = (flag2 ? 2 : 9);
					continue;
				case 7:
					num3 = 1;
					goto IL_00b7;
				case 8:
					if (true)
					{
					}
					num = 14;
					continue;
				case 14:
					num2 = ((polygon.Y < -length) ? 1 : 0);
					goto IL_0110;
				case 5:
					result = false;
					num = 10;
					continue;
				case 12:
					if (!flag)
					{
						result = polygon.LengthSquared() <= length * length;
						num = 3;
					}
					else
					{
						num = 5;
					}
					continue;
				case 2:
					result = false;
					num = 6;
					continue;
				case 0:
					num2 = 1;
					goto IL_0110;
				case 3:
				case 6:
				case 10:
					{
						return result;
					}
					IL_00b7:
					flag2 = (byte)num3 != 0;
					num = 1;
					continue;
					IL_0110:
					flag = (byte)num2 != 0;
					num = 12;
					continue;
				}
				break;
			}
		}
	}

	public static bool ShorterThen(this IntPoint thisPoint, long len)
	{
		switch (0)
		{
		}
		bool result = default;
		bool flag3 = default;
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			int num = 19;
			while (true)
			{
				int num3;
				int num2;
				int num4;
				switch (num)
				{
				case 19:
					num = ((thisPoint.X > len) ? 1 : 2);
					continue;
				case 7:
					num = ((thisPoint.Y > len) ? 9 : 16);
					continue;
				case 11:
					num3 = 1;
					goto IL_01f7;
				case 16:
					if (true)
					{
					}
					num = 14;
					continue;
				case 14:
					num2 = ((thisPoint.Y < -len) ? 1 : 0);
					goto IL_01a2;
				case 5:
					result = false;
					num = 4;
					continue;
				case 1:
					num4 = 1;
					goto IL_0181;
				case 2:
					num = 8;
					continue;
				case 8:
					num4 = ((thisPoint.X < -len) ? 1 : 0);
					goto IL_0181;
				case 6:
					result = false;
					num = 15;
					continue;
				case 9:
					num2 = 1;
					goto IL_01a2;
				case 3:
					num = 18;
					continue;
				case 18:
					num3 = ((thisPoint.Z < -len) ? 1 : 0);
					goto IL_01f7;
				case 20:
					num = (flag3 ? 6 : 7);
					continue;
				case 17:
					num = ((!flag2) ? 21 : 12);
					continue;
				case 21:
					num = ((thisPoint.Z <= len) ? 3 : 11);
					continue;
				case 12:
					result = false;
					num = 10;
					continue;
				case 13:
					if (!flag)
					{
						result = thisPoint.LengthSquared() <= len * len;
						num = 0;
					}
					else
					{
						num = 5;
					}
					continue;
				case 0:
				case 4:
				case 10:
				case 15:
					{
						return result;
					}
					IL_01a2:
					flag2 = (byte)num2 != 0;
					num = 17;
					continue;
					IL_01f7:
					flag = (byte)num3 != 0;
					num = 13;
					continue;
					IL_0181:
					flag3 = (byte)num4 != 0;
					num = 20;
					continue;
				}
				break;
			}
		}
	}
}
