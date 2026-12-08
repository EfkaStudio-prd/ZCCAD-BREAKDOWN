using System;

namespace ClipperLib;

[Serializable]
public struct IntPoint
{
	public long X;

	public long Y;

	public long Width;

	public long Speed;

	public long Z;

	public IntPoint(long x, long y, long z = 0L)
	{
		X = x;
		Y = y;
		Z = z;
		Width = 0L;
		Speed = 0L;
	}

	public IntPoint(double x, double y, double z = 0.0)
	{
		X = (long)x;
		Y = (long)y;
		Z = (long)z;
		Width = 0L;
		Speed = 0L;
	}

	public IntPoint(IntPoint inPoint, double z = 0.0)
	{
		X = inPoint.X;
		Y = inPoint.Y;
		Z = (long)z;
		Width = inPoint.Width;
		Speed = inPoint.Speed;
	}

	public IntPoint(DoublePoint dp)
	{
		X = (long)dp.X;
		Y = (long)dp.Y;
		Z = 0L;
		Width = 0L;
		Speed = 0L;
	}

	public IntPoint(IntPoint pt)
	{
		X = pt.X;
		Y = pt.Y;
		Z = pt.Z;
		Width = pt.Width;
		Speed = pt.Speed;
	}

	public override string ToString()
	{
		return $"x:{X}, y:{Y}, z:{Z}, width:{Width}, speed:{Speed}";
	}

	public static IntPoint operator +(IntPoint p0, IntPoint p1)
	{
		IntPoint result = new IntPoint(p0.X + p1.X, p0.Y + p1.Y, p0.Z + p1.Z);
		result.Width = p0.Width;
		result.Speed = p0.Speed;
		return result;
	}

	public static IntPoint operator -(IntPoint p0, IntPoint p1)
	{
		IntPoint result = new IntPoint(p0.X - p1.X, p0.Y - p1.Y, p0.Z - p1.Z);
		result.Width = p0.Width;
		result.Speed = p0.Speed;
		return result;
	}

	public static IntPoint operator *(IntPoint p0, long i)
	{
		IntPoint result = new IntPoint(p0.X * i, p0.Y * i, p0.Z * i);
		result.Width = p0.Width;
		result.Speed = p0.Speed;
		return result;
	}

	public static IntPoint operator /(IntPoint p0, long i)
	{
		IntPoint result = new IntPoint(p0.X / i, p0.Y / i, p0.Z / i);
		result.Width = p0.Width;
		result.Speed = p0.Speed;
		return result;
	}

	public static bool operator ==(IntPoint a, IntPoint b)
	{
		return a.X == b.X && a.Y == b.Y && a.Z == b.Z;
	}

	public static bool operator !=(IntPoint a, IntPoint b)
	{
		return a.X != b.X || a.Y != b.Y || a.Z != b.Z;
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (obj is IntPoint intPoint)
		{
			return X == intPoint.X && Y == intPoint.Y && Z == intPoint.Z;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
