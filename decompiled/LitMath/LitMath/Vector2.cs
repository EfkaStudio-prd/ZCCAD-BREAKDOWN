using System;

namespace LitMath;

public struct Vector2(double x = 0.0, double y = 0.0)
{
	public double x = x;

	public double y = y;

	public double length => Math.Sqrt(x * x + y * y);

	public double lengthSqrd => x * x + y * y;

	public Vector2 normalized
	{
		get
		{
			double num = length;
			if (num != 0.0)
			{
				return new Vector2(x / num, y / num);
			}
			return this;
		}
	}

	public void Set(double newX, double newY)
	{
		x = newX;
		y = newY;
	}

	public override string ToString()
	{
		return $"Vector2({x}, {y})";
	}

	public override bool Equals(object obj)
	{
		if (!(obj is Vector2))
		{
			return false;
		}
		return Equals((Vector2)obj);
	}

	public bool Equals(Vector2 rhs)
	{
		if (Utils.IsEqual(x, rhs.x))
		{
			return Utils.IsEqual(y, rhs.y);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return x.GetHashCode() ^ y.GetHashCode();
	}

	public void Normalize()
	{
		double num = length;
		if (num != 0.0)
		{
			x /= num;
			y /= num;
		}
	}

	public static double Dot(Vector2 a, Vector2 b)
	{
		return a.x * b.x + a.y * b.y;
	}

	public static double Cross(Vector2 a, Vector2 b)
	{
		return a.x * b.y - a.y * b.x;
	}

	public static double Angle(Vector2 a, Vector2 b)
	{
		return Utils.RadianToDegree(AngleInRadian(a, b));
	}

	public static double AngleInRadian(Vector2 a, Vector2 b)
	{
		double num = a.length * b.length;
		if (num == 0.0)
		{
			return 0.0;
		}
		double value = Dot(a, b) / num;
		return Math.Acos(Utils.Clamp(value, -1.0, 1.0));
	}

	public static double SignedAngle(Vector2 from, Vector2 to)
	{
		return Utils.RadianToDegree(SignedAngleInRadian(from, to));
	}

	public static double SignedAngleInRadian(Vector2 from, Vector2 to)
	{
		double num = AngleInRadian(from, to);
		if (Cross(from, to) < 0.0)
		{
			num = 0.0 - num;
		}
		return num;
	}

	public static double Distance(Vector2 a, Vector2 b)
	{
		return (b - a).length;
	}

	public static Vector2 Rotate(Vector2 v, double angle)
	{
		return RotateInRadian(v, Utils.DegreeToRadian(angle));
	}

	public static Vector2 Rotate(Vector2 point, Vector2 basePoint, double angle)
	{
		return RotateInRadian(point, basePoint, Utils.DegreeToRadian(angle));
	}

	public static Vector2 RotateInRadian(Vector2 v, double rad)
	{
		double num = v.x * Math.Cos(rad) - v.y * Math.Sin(rad);
		double num2 = v.x * Math.Sin(rad) + v.y * Math.Cos(rad);
		return new Vector2(num, num2);
	}

	public static Vector2 RotateInRadian(Vector2 point, Vector2 basePoint, double rad)
	{
		double num = Math.Cos(rad);
		double num2 = Math.Sin(rad);
		double num3 = point.x * num - point.y * num2 + basePoint.x * (1.0 - num) + basePoint.y * num2;
		double num4 = point.x * num2 + point.y * num + basePoint.y * (1.0 - num) + basePoint.x * num2;
		return new Vector2(num3, num4);
	}

	public static Vector2 operator +(Vector2 a, Vector2 b)
	{
		return new Vector2(a.x + b.x, a.y + b.y);
	}

	public static Vector2 operator -(Vector2 a, Vector2 b)
	{
		return new Vector2(a.x - b.x, a.y - b.y);
	}

	public static Vector2 operator -(Vector2 a)
	{
		return new Vector2(0.0 - a.x, 0.0 - a.y);
	}

	public static Vector2 operator *(Vector2 a, double d)
	{
		return new Vector2(a.x * d, a.y * d);
	}

	public static Vector2 operator *(double d, Vector2 a)
	{
		return new Vector2(a.x * d, a.y * d);
	}

	public static Vector2 operator /(Vector2 a, double d)
	{
		return new Vector2(a.x / d, a.y / d);
	}

	public static bool operator ==(Vector2 lhs, Vector2 rhs)
	{
		return lhs.Equals(rhs);
	}

	public static bool operator !=(Vector2 lhs, Vector2 rhs)
	{
		return !(lhs == rhs);
	}
}
