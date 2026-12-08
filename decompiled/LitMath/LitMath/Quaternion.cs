using System;

namespace LitMath;

public struct Quaternion(double x = 0.0, double y = 0.0, double z = 0.0, double w = 1.0)
{
	public double x = x;

	public double y = y;

	public double z = z;

	public double w = w;

	public double length => Math.Sqrt(x * x + y * y + z * z + w * w);

	public Quaternion normalized
	{
		get
		{
			double num = length;
			if (num != 0.0)
			{
				return new Quaternion(x / num, y / num, z / num, w / num);
			}
			return new Quaternion(x, y, z, w);
		}
	}

	public Quaternion inverse => new Quaternion(0.0 - x, 0.0 - y, 0.0 - z, w);

	public static Quaternion identity => new Quaternion(0.0, 0.0, 0.0, 1.0);

	public void Set(double x, double y, double z, double w)
	{
		this.x = x;
		this.y = y;
		this.z = z;
		this.w = w;
	}

	public void SetIdentity()
	{
		Set(0.0, 0.0, 0.0, 1.0);
	}

	public override string ToString()
	{
		return $"Quaternion({x}, {y}, {z}, {w})";
	}

	public void Normalize()
	{
		double num = length;
		if (num != 0.0)
		{
			x /= num;
			y /= num;
			z /= num;
			w /= num;
		}
	}

	public void Invert()
	{
		x = 0.0 - x;
		y = 0.0 - y;
		z = 0.0 - z;
	}

	public Matrix4 ToMatrix4()
	{
		return new Matrix4
		{
			m11 = 1.0 - 2.0 * (y * y + z * z),
			m12 = 2.0 * (x * y - z * w),
			m13 = 2.0 * (x * z + y * w),
			m14 = 0.0,
			m21 = 2.0 * (x * y + z * w),
			m22 = 1.0 - 2.0 * (x * x + z * z),
			m23 = 2.0 * (y * z - x * w),
			m24 = 0.0,
			m31 = 2.0 * (x * z - y * w),
			m32 = 2.0 * (y * z + x * w),
			m33 = 1.0 - 2.0 * (x * x + y * y),
			m34 = 0.0,
			m41 = 0.0,
			m42 = 0.0,
			m43 = 0.0,
			m44 = 1.0
		};
	}

	public static Quaternion AngleAxis(double angle, Vector3 axis)
	{
		return AngleAxisInRadian(Utils.DegreeToRadian(angle), axis);
	}

	public static Quaternion AngleAxisInRadian(double angle, Vector3 axis)
	{
		axis = axis.normalized;
		double num = Math.Sin(angle / 2.0);
		return new Quaternion
		{
			w = Math.Cos(angle / 2.0),
			x = axis.x * num,
			y = axis.y * num,
			z = axis.z * num
		};
	}

	public static Quaternion FromToRotation(Vector3 from, Vector3 to)
	{
		Vector3 a = from.normalized;
		Vector3 b = to.normalized;
		double num = Vector3.Dot(a, b);
		Vector3 axis = Vector3.Cross(a, b);
		if (axis.length == 0.0)
		{
			if (num >= 0.0)
			{
				return identity;
			}
			Vector3 vector = Vector3.Cross(a, new Vector3(1.0));
			if (Utils.IsEqualZero(vector.length))
			{
				vector = Vector3.Cross(a, new Vector3(0.0, 1.0));
			}
			return new Quaternion(vector.x, vector.y, vector.z, 0.0);
		}
		double angle = Math.Acos(num);
		return AngleAxisInRadian(angle, axis);
	}

	public static Quaternion operator *(Quaternion a, Quaternion b)
	{
		return new Quaternion(a.w * b.x + a.x * b.w + a.y * b.z - a.z * b.y, a.w * b.y - a.x * b.z + a.y * b.w + a.z * b.x, a.w * b.z + a.x * b.y - a.y * b.x + a.z * b.w, a.w * b.w - a.x * b.x - a.y * b.y - a.z * b.z);
	}

	public static Vector3 operator *(Quaternion q, Vector3 v)
	{
		double num = q.x;
		double num2 = q.y;
		double num3 = q.z;
		double num4 = q.w;
		double num5 = q.x * q.x;
		double num6 = q.y * q.y;
		double num7 = q.z * q.z;
		double num8 = q.w * q.w;
		return new Vector3((num5 + num8 - num6 - num7) * v.x + 2.0 * (num * num2 - num3 * num4) * v.y + 2.0 * (num * num3 + num2 * num4) * v.z, 2.0 * (num * num2 + num3 * num4) * v.x + (num8 - num5 + num6 - num7) * v.y + 2.0 * (num2 * num3 - num * num4) * v.z, 2.0 * (num * num3 - num2 * num4) * v.x + 2.0 * (num * num4 + num2 * num3) * v.y + (num8 - num5 - num6 + num7) * v.z);
	}
}
