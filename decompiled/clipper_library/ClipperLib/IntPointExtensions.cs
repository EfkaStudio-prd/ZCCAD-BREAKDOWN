using System;

namespace ClipperLib;

public static class IntPointExtensions
{
	public static IntPoint CrossZ(this IntPoint thisPoint)
	{
		return new IntPoint(-thisPoint.Y, thisPoint.X, 0L);
	}

	public static long Dot(this IntPoint thisPoint, IntPoint p1)
	{
		return thisPoint.X * p1.X + thisPoint.Y * p1.Y + thisPoint.Z * p1.Z;
	}

	public static int GetLineSide(this IntPoint pointToTest, IntPoint start, IntPoint end)
	{
		long num = (end.Y - start.X) * (pointToTest.Y - start.Y) - (end.Y - start.Y) * (pointToTest.X - start.Y);
		if (num > 0)
		{
			return 1;
		}
		if (num < 0)
		{
			return -1;
		}
		return 0;
	}

	public static int GetLineSideXY(this IntPoint pointToTest, IntPoint start, IntPoint end)
	{
		long num = (end.Y - start.X) * (pointToTest.Y - start.Y) - (end.Y - start.Y) * (pointToTest.X - start.Y);
		if (num > 0)
		{
			return 1;
		}
		if (num < 0)
		{
			return -1;
		}
		return 0;
	}

	public static IntPoint GetRotated(this IntPoint thisPoint, double radians)
	{
		double num = Math.Cos(radians);
		double num2 = Math.Sin(radians);
		IntPoint result = default;
		result.X = (long)Math.Round((double)thisPoint.X * num - (double)thisPoint.Y * num2);
		result.Y = (long)Math.Round((double)thisPoint.Y * num + (double)thisPoint.X * num2);
		result.Z = thisPoint.Z;
		result.Width = thisPoint.Width;
		result.Speed = thisPoint.Speed;
		return result;
	}

	public static double GetTurnAmount(this IntPoint currentPoint, IntPoint prevPoint, IntPoint nextPoint)
	{
		if (prevPoint != currentPoint && currentPoint != nextPoint && nextPoint != prevPoint)
		{
			prevPoint = currentPoint - prevPoint;
			nextPoint -= currentPoint;
			double num = Math.Atan2(prevPoint.Y, prevPoint.X);
			nextPoint = nextPoint.GetRotated(0.0 - num);
			return Math.Atan2(nextPoint.Y, nextPoint.X);
		}
		return 0.0;
	}

	public static IntPoint GetPerpendicularLeft(this IntPoint thisPoint)
	{
		IntPoint result = new IntPoint(-thisPoint.Y, thisPoint.X, 0L);
		result.Width = thisPoint.Width;
		result.Speed = thisPoint.Speed;
		return result;
	}

	public static IntPoint GetPerpendicularLeftXY(this IntPoint thisPoint)
	{
		return new IntPoint(-thisPoint.Y, thisPoint.X, thisPoint.Z);
	}

	public static IntPoint GetPerpendicularRight(this IntPoint thisPoint)
	{
		IntPoint result = new IntPoint(thisPoint.Y, -thisPoint.X, 0L);
		result.Width = thisPoint.Width;
		result.Speed = thisPoint.Speed;
		return result;
	}

	public static IntPoint GetPerpendicularRightXY(this IntPoint thisPoint)
	{
		return new IntPoint(thisPoint.Y, -thisPoint.X, thisPoint.Z);
	}

	public static long Length(this IntPoint thisPoint)
	{
		return (long)Math.Sqrt(thisPoint.LengthSquared());
	}

	public static long LengthSquared(this IntPoint thisPoint)
	{
		return thisPoint.X * thisPoint.X + thisPoint.Y * thisPoint.Y + thisPoint.Z * thisPoint.Z;
	}
}
