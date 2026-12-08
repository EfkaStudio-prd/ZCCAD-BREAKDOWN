using System;
using ClipperLib;

namespace MatterLib;

public static class IntPointExtensions
{
	public static IntPoint CrossZ(this IntPoint thisPoint)
	{
		if (true)
		{
		}
		return new IntPoint(-thisPoint.Y, thisPoint.X, 0L);
	}

	public static long Dot(this IntPoint thisPoint, IntPoint p1)
	{
		if (true)
		{
		}
		return thisPoint.X * p1.X + thisPoint.Y * p1.Y + thisPoint.Z * p1.Z;
	}

	public static int GetLineSide(this IntPoint pointToTest, IntPoint start, IntPoint end)
	{
		switch (0)
		{
		}
		bool flag2 = default;
		int result = default;
		while (true)
		{
			long num = (end.Y - start.X) * (pointToTest.Y - start.Y) - (end.Y - start.Y) * (pointToTest.X - start.Y);
			bool flag = num > 0;
			int num2 = 5;
			while (true)
			{
				switch (num2)
				{
				case 5:
					if (flag)
					{
						num2 = 2;
						continue;
					}
					flag2 = num < 0;
					num2 = 4;
					continue;
				case 3:
					result = -1;
					num2 = 6;
					continue;
				case 4:
					if (flag2)
					{
						num2 = 3;
						continue;
					}
					result = 0;
					num2 = 1;
					continue;
				case 2:
					result = 1;
					num2 = 0;
					continue;
				case 0:
					if (1 == 0)
					{
					}
					goto case 1;
				case 1:
				case 6:
					return result;
				}
				break;
			}
		}
	}

	public static int GetLineSideXY(this IntPoint pointToTest, IntPoint start, IntPoint end)
	{
		switch (0)
		{
		}
		bool flag2 = default;
		int result = default;
		while (true)
		{
			long num = (end.Y - start.X) * (pointToTest.Y - start.Y) - (end.Y - start.Y) * (pointToTest.X - start.Y);
			bool flag = num > 0;
			int num2 = 2;
			while (true)
			{
				switch (num2)
				{
				case 2:
					if (flag)
					{
						num2 = 5;
						continue;
					}
					flag2 = num < 0;
					num2 = 3;
					continue;
				case 1:
					result = -1;
					num2 = 0;
					continue;
				case 3:
					if (flag2)
					{
						num2 = 1;
						continue;
					}
					if (true)
					{
					}
					result = 0;
					num2 = 4;
					continue;
				case 5:
					result = 1;
					num2 = 6;
					continue;
				case 0:
				case 4:
				case 6:
					return result;
				}
				break;
			}
		}
	}

	public static IntPoint GetRotated(this IntPoint thisPoint, double radians)
	{
		double num = Math.Cos(radians);
		double num2 = Math.Sin(radians);
		IntPoint intPoint = default;
		intPoint.X = (long)Math.Round((double)thisPoint.X * num - (double)thisPoint.Y * num2);
		intPoint.Y = (long)Math.Round((double)thisPoint.Y * num + (double)thisPoint.X * num2);
		intPoint.Z = thisPoint.Z;
		intPoint.Width = thisPoint.Width;
		intPoint.Speed = thisPoint.Speed;
		IntPoint result = intPoint;
		if (true)
		{
		}
		return result;
	}

	public static double GetTurnAmount(this IntPoint currentPoint, IntPoint prevPoint, IntPoint nextPoint)
	{
		switch (0)
		{
		}
		double result = default;
		bool flag = default;
		while (true)
		{
			int num = 7;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 7:
					if (prevPoint != currentPoint)
					{
						num = 6;
						continue;
					}
					goto IL_00bd;
				case 0:
				{
					if (true)
					{
					}
					prevPoint = currentPoint - prevPoint;
					nextPoint -= currentPoint;
					double num2 = Math.Atan2(prevPoint.Y, prevPoint.X);
					nextPoint = nextPoint.GetRotated(0.0 - num2);
					double num3 = Math.Atan2(nextPoint.Y, nextPoint.X);
					result = num3;
					num = 8;
					continue;
				}
				case 1:
					num4 = 0;
					goto IL_011c;
				case 6:
					num = 5;
					continue;
				case 5:
					if (currentPoint != nextPoint)
					{
						num = 4;
						continue;
					}
					goto IL_00bd;
				case 4:
					num = 2;
					continue;
				case 2:
					num4 = ((nextPoint != prevPoint) ? 1 : 0);
					goto IL_011c;
				case 9:
					if (!flag)
					{
						result = 0.0;
						num = 3;
					}
					else
					{
						num = 0;
					}
					continue;
				case 3:
				case 8:
					{
						return result;
					}
					IL_00bd:
					num = 1;
					continue;
					IL_011c:
					flag = (byte)num4 != 0;
					num = 9;
					continue;
				}
				break;
			}
		}
	}

	public static IntPoint GetPerpendicularLeft(this IntPoint thisPoint)
	{
		if (true)
		{
		}
		IntPoint result = new IntPoint(-thisPoint.Y, thisPoint.X, 0L);
		result.Width = thisPoint.Width;
		result.Speed = thisPoint.Speed;
		return result;
	}

	public static IntPoint GetPerpendicularLeftXY(this IntPoint thisPoint)
	{
		IntPoint result = new IntPoint(-thisPoint.Y, thisPoint.X, thisPoint.Z);
		if (true)
		{
		}
		return result;
	}

	public static IntPoint GetPerpendicularRight(this IntPoint thisPoint)
	{
		if (true)
		{
		}
		IntPoint result = new IntPoint(thisPoint.Y, -thisPoint.X, 0L);
		result.Width = thisPoint.Width;
		result.Speed = thisPoint.Speed;
		return result;
	}

	public static IntPoint GetPerpendicularRightXY(this IntPoint thisPoint)
	{
		IntPoint result = new IntPoint(thisPoint.Y, -thisPoint.X, thisPoint.Z);
		if (true)
		{
		}
		return result;
	}

	public static long Length(this IntPoint thisPoint)
	{
		return (long)Math.Sqrt(thisPoint.LengthSquared());
	}

	public static long LengthSquared(this IntPoint thisPoint)
	{
		if (true)
		{
		}
		return thisPoint.X * thisPoint.X + thisPoint.Y * thisPoint.Y + thisPoint.Z * thisPoint.Z;
	}
}
