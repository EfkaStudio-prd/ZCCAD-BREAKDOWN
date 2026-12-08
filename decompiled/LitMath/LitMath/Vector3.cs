using System;

namespace LitMath;

public struct Vector3(double x = 0.0, double y = 0.0, double z = 0.0)
{
	public double x = x;

	public double y = y;

	public double z = z;

	public double length => Math.Sqrt(x * x + y * y + z * z);

	public double lengthSqrd => x * x + y * y + z * z;

	public Vector3 normalized
	{
		get
		{
			double num = length;
			if (num != 0.0)
			{
				return new Vector3(x / num, y / num, z / num);
			}
			return this;
		}
	}

	public void Set(double newX, double newY, double newZ)
	{
		x = newX;
		y = newY;
		z = newZ;
	}

	public override string ToString()
	{
		return $"Vector3({x}, {y}, {z})";
	}

	public override bool Equals(object obj)
	{
		if (!(obj is Vector3))
		{
			return false;
		}
		return Equals((Vector3)obj);
	}

	public bool Equals(Vector3 rhs)
	{
		if (Utils.IsEqual(x, rhs.x) && Utils.IsEqual(y, rhs.y))
		{
			return Utils.IsEqual(z, rhs.z);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return x.GetHashCode() ^ y.GetHashCode() ^ z.GetHashCode();
	}

	public void Normalize()
	{
		double num = length;
		if (num != 0.0)
		{
			x /= num;
			y /= num;
			z /= num;
		}
	}

	public static double Dot(Vector3 a, Vector3 b)
	{
		return a.x * b.x + a.y * b.y + a.z * b.z;
	}

	public static Vector3 Cross(Vector3 a, Vector3 b)
	{
		return new Vector3(a.y * b.z - a.z * b.y, a.z * b.x - a.x * b.z, a.x * b.y - a.y * b.x);
	}

	public static double Angle(Vector3 a, Vector3 b)
	{
		return Utils.RadianToDegree(AngleInRadian(a, b));
	}

	public static double AngleInRadian(Vector3 a, Vector3 b)
	{
		double num = a.length * b.length;
		if (num == 0.0)
		{
			return 0.0;
		}
		double value = Dot(a, b) / num;
		return Math.Acos(Utils.Clamp(value, -1.0, 1.0));
	}

	public static double Distance(Vector3 a, Vector3 b)
	{
		return (b - a).length;
	}

	public static Vector3 operator +(Vector3 a, Vector3 b)
	{
		return new Vector3(a.x + b.x, a.y + b.y, a.z + b.z);
	}

	public static Vector3 operator -(Vector3 a, Vector3 b)
	{
		return new Vector3(a.x - b.x, a.y - b.y, a.z - b.z);
	}

	public static Vector3 operator -(Vector3 v)
	{
		return new Vector3(0.0 - v.x, 0.0 - v.y, 0.0 - v.z);
	}

	public static Vector3 operator *(Vector3 v, double d)
	{
		return new Vector3(v.x * d, v.y * d, v.z * d);
	}

	public static Vector3 operator *(double d, Vector3 v)
	{
		return new Vector3(v.x * d, v.y * d, v.z * d);
	}

	public static Vector3 operator /(Vector3 v, double d)
	{
		return new Vector3(v.x / d, v.y / d, v.z / d);
	}

	public static bool operator ==(Vector3 lhs, Vector3 rhs)
	{
		return lhs.Equals(rhs);
	}

	public static bool operator !=(Vector3 lhs, Vector3 rhs)
	{
		return !(lhs == rhs);
	}
}
