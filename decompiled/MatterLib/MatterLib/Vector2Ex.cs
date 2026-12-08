using System;
using System.Collections.Generic;

namespace MatterLib;

public static class Vector2Ex
{
	public static double PolygonLength(this List<Vector2> polygon, bool isClosed = true)
	{
		switch (0)
		{
		}
		double result = default;
		Vector2 vector2 = default;
		bool flag3 = default;
		bool flag2 = default;
		int num4 = default;
		while (true)
		{
			double num = 0.0;
			bool flag = polygon.Count > 1;
			int num2 = 6;
			while (true)
			{
				int num3;
				switch (num2)
				{
				case 6:
					if (flag)
					{
						num2 = 10;
						continue;
					}
					goto case 12;
				case 12:
					result = num;
					num2 = 4;
					continue;
				case 7:
					num3 = 0;
					goto IL_010b;
				case 10:
					vector2 = polygon[0];
					flag3 = isClosed;
					num2 = 11;
					continue;
				case 11:
					if (flag3)
					{
						num2 = 14;
						continue;
					}
					goto case 8;
				case 8:
					num2 = 3;
					continue;
				case 3:
					if (isClosed)
					{
						if (true)
						{
						}
						num2 = 7;
					}
					else
					{
						num2 = 13;
					}
					continue;
				case 14:
					vector2 = polygon[polygon.Count - 1];
					num2 = 8;
					continue;
				case 2:
					num2 = 12;
					continue;
				case 0:
				case 9:
					flag2 = num4 < polygon.Count;
					num2 = 1;
					continue;
				case 1:
				{
					if (!flag2)
					{
						num2 = 2;
						continue;
					}
					Vector2 vector = polygon[num4];
					num += (vector2 - vector).Length;
					vector2 = vector;
					num4++;
					num2 = 0;
					continue;
				}
				case 13:
					num2 = 5;
					continue;
				case 5:
					num3 = 1;
					goto IL_010b;
				case 4:
					{
						return result;
					}
					IL_010b:
					num4 = num3;
					num2 = 9;
					continue;
				}
				break;
			}
		}
	}

	public static double LengthTo(this List<Vector2> polygon, int index, bool isClosed = true)
	{
		switch (0)
		{
		}
		double result = default;
		bool flag = default;
		while (true)
		{
			double num = 0.0;
			index = Math.Max(0, Math.Min(polygon.Count - 1, index));
			int num2 = 1;
			int num3 = 2;
			while (true)
			{
				switch (num3)
				{
				case 2:
					if (1 == 0)
					{
					}
					goto case 0;
				case 3:
					result = num;
					num3 = 1;
					continue;
				case 0:
					flag = num2 <= index;
					num3 = 4;
					continue;
				case 4:
					if (!flag)
					{
						num3 = 3;
						continue;
					}
					num += (polygon[num2] - polygon[num2 - 1]).Length;
					num2++;
					num3 = 0;
					continue;
				case 1:
					return result;
				}
				break;
			}
		}
	}

	public static Vector2 GetPositionAt(this List<Vector2> polygon, double lengthFromStart, bool closed = true)
	{
		switch (0)
		{
		}
		bool flag4 = default;
		bool flag7 = default;
		int num4 = default;
		int count = default;
		Vector2 vector = default;
		Vector2 vector3 = default;
		double num3 = default;
		bool flag3 = default;
		Vector2 vector2 = default;
		double length = default;
		bool flag2 = default;
		Vector2 result = default;
		bool flag6 = default;
		bool flag5 = default;
		while (true)
		{
			double num = polygon.PolygonLength();
			bool flag = lengthFromStart > num;
			int num2 = 23;
			while (true)
			{
				switch (num2)
				{
				case 23:
					if (flag)
					{
						num2 = 17;
						continue;
					}
					flag4 = lengthFromStart <= 0.0;
					num2 = 3;
					continue;
				case 4:
				case 24:
					num2 = 18;
					continue;
				case 18:
					flag7 = num4 < ((!closed) ? count : (count + 1));
					num2 = 13;
					continue;
				case 15:
					vector = polygon[0];
					vector3 = polygon[0];
					count = polygon.Count;
					num4 = 1;
					num2 = 4;
					continue;
				case 7:
					num2 = 12;
					continue;
				case 8:
					num2 = 10;
					continue;
				case 12:
					vector = default;
					num3 = 0.0;
					flag3 = polygon.Count > 1;
					num2 = 2;
					continue;
				case 2:
					if (flag3)
					{
						num2 = 15;
						continue;
					}
					goto case 10;
				case 3:
					if (flag4)
					{
						num2 = 16;
						continue;
					}
					goto case 12;
				case 13:
					if (!flag7)
					{
						num2 = 8;
						continue;
					}
					vector2 = polygon[(count + num4) % count];
					length = (vector2 - vector3).Length;
					flag2 = num3 + length > lengthFromStart;
					num2 = 19;
					continue;
				case 10:
					result = vector;
					num2 = 25;
					continue;
				case 17:
					flag6 = closed;
					num2 = 1;
					continue;
				case 1:
					if (!flag6)
					{
						result = polygon[polygon.Count - 1];
						num2 = 22;
					}
					else
					{
						num2 = 9;
					}
					continue;
				case 16:
					flag5 = closed;
					num2 = 14;
					continue;
				case 14:
					if (!flag5)
					{
						result = polygon[0];
						num2 = 11;
					}
					else
					{
						num2 = 0;
					}
					continue;
				case 9:
				{
					double num9 = lengthFromStart / num;
					int num10 = (int)num9;
					double num11 = num9 - (double)num10;
					lengthFromStart = num11 * num;
					num2 = 7;
					continue;
				}
				case 6:
					num2 = 20;
					continue;
				case 20:
					if (1 == 0)
					{
					}
					goto case 12;
				case 21:
				{
					double num8 = lengthFromStart - num3;
					Vector2 vector4 = (vector2 - vector3) * num8 / length;
					result = vector3 + vector4;
					num2 = 5;
					continue;
				}
				case 0:
				{
					double num5 = lengthFromStart / num;
					int num6 = (int)num5;
					double num7 = num5 - (double)num6;
					lengthFromStart = (1.0 + num7) * num;
					num2 = 6;
					continue;
				}
				case 19:
					if (!flag2)
					{
						vector = vector2;
						num3 += length;
						vector3 = vector2;
						num4++;
						num2 = 24;
					}
					else
					{
						num2 = 21;
					}
					continue;
				case 5:
				case 11:
				case 22:
				case 25:
					return result;
				}
				break;
			}
		}
	}

	public static double GetTurnAmount(this Vector2 currentPoint, Vector2 prevPoint, Vector2 nextPoint)
	{
		switch (0)
		{
		}
		double result = default;
		bool flag = default;
		while (true)
		{
			int num = 3;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 3:
					if (prevPoint != currentPoint)
					{
						num = 6;
						continue;
					}
					goto IL_00bd;
				case 2:
				{
					prevPoint = currentPoint - prevPoint;
					nextPoint -= currentPoint;
					double num2 = Math.Atan2(prevPoint.Y, prevPoint.X);
					Vector2 rotated = prevPoint.GetRotated(0.0 - num2);
					nextPoint = nextPoint.GetRotated(0.0 - num2);
					double num3 = Math.Atan2(nextPoint.Y, nextPoint.X);
					result = num3;
					num = 8;
					continue;
				}
				case 0:
					num4 = 0;
					goto IL_011d;
				case 6:
					num = 5;
					continue;
				case 5:
					if (currentPoint != nextPoint)
					{
						num = 7;
						continue;
					}
					goto IL_00bd;
				case 7:
					num = 9;
					continue;
				case 9:
					num4 = ((nextPoint != prevPoint) ? 1 : 0);
					goto IL_011d;
				case 4:
					if (!flag)
					{
						result = 0.0;
						num = 1;
					}
					else
					{
						num = 2;
					}
					continue;
				case 1:
				case 8:
					{
						return result;
					}
					IL_00bd:
					num = 0;
					continue;
					IL_011d:
					flag = (byte)num4 != 0;
					if (true)
					{
					}
					num = 4;
					continue;
				}
				break;
			}
		}
	}
}
