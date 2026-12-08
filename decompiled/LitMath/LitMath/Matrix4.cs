using System;

namespace LitMath;

public struct Matrix4(double m11 = 0.0, double m12 = 0.0, double m13 = 0.0, double m14 = 0.0, double m21 = 0.0, double m22 = 0.0, double m23 = 0.0, double m24 = 0.0, double m31 = 0.0, double m32 = 0.0, double m33 = 0.0, double m34 = 0.0, double m41 = 0.0, double m42 = 0.0, double m43 = 0.0, double m44 = 0.0)
{
	public double m11 = m11;

	public double m12 = m12;

	public double m13 = m13;

	public double m14 = m14;

	public double m21 = m21;

	public double m22 = m22;

	public double m23 = m23;

	public double m24 = m24;

	public double m31 = m31;

	public double m32 = m32;

	public double m33 = m33;

	public double m34 = m34;

	public double m41 = m41;

	public double m42 = m42;

	public double m43 = m43;

	public double m44 = m44;

	public double determinant
	{
		get
		{
			double num = m11 * m22 - m12 * m21;
			double num2 = m11 * m23 - m13 * m21;
			double num3 = m11 * m24 - m14 * m21;
			double num4 = m12 * m23 - m13 * m22;
			double num5 = m12 * m24 - m14 * m22;
			double num6 = m13 * m24 - m14 * m23;
			double num7 = m31 * m42 - m32 * m41;
			double num8 = m31 * m43 - m33 * m41;
			double num9 = m31 * m44 - m34 * m41;
			double num10 = m32 * m43 - m33 * m42;
			double num11 = m32 * m44 - m34 * m42;
			double num12 = m33 * m44 - m34 * m43;
			return num * num12 - num2 * num11 + num3 * num10 + num4 * num9 - num5 * num8 + num6 * num7;
		}
	}

	public Matrix4 inverse
	{
		get
		{
			double num = determinant;
			if (num == 0.0)
			{
				return identity;
			}
			return new Matrix4
			{
				m11 = (m23 * m34 * m42 - m24 * m33 * m42 + m24 * m32 * m43 - m22 * m34 * m43 - m23 * m32 * m44 + m22 * m33 * m44) / num,
				m12 = (m14 * m33 * m42 - m13 * m34 * m42 - m14 * m32 * m43 + m12 * m34 * m43 + m13 * m32 * m44 - m12 * m33 * m44) / num,
				m13 = (m13 * m24 * m42 - m14 * m23 * m42 + m14 * m22 * m43 - m12 * m24 * m43 - m13 * m22 * m44 + m12 * m23 * m44) / num,
				m14 = (m14 * m23 * m32 - m13 * m24 * m32 - m14 * m22 * m33 + m12 * m24 * m33 + m13 * m22 * m34 - m12 * m23 * m34) / num,
				m21 = (m24 * m33 * m41 - m23 * m34 * m41 - m24 * m31 * m43 + m21 * m34 * m43 + m23 * m31 * m44 - m21 * m33 * m44) / num,
				m22 = (m13 * m34 * m41 - m14 * m33 * m41 + m14 * m31 * m43 - m11 * m34 * m43 - m13 * m31 * m44 + m11 * m33 * m44) / num,
				m23 = (m14 * m23 * m41 - m13 * m24 * m41 - m14 * m21 * m43 + m11 * m24 * m43 + m13 * m21 * m44 - m11 * m23 * m44) / num,
				m24 = (m13 * m24 * m31 - m14 * m23 * m31 + m14 * m21 * m33 - m11 * m24 * m33 - m13 * m21 * m34 + m11 * m23 * m34) / num,
				m31 = (m22 * m34 * m41 - m24 * m32 * m41 + m24 * m31 * m42 - m21 * m34 * m42 - m22 * m31 * m44 + m21 * m32 * m44) / num,
				m32 = (m14 * m32 * m41 - m12 * m34 * m41 - m14 * m31 * m42 + m11 * m34 * m42 + m12 * m31 * m44 - m11 * m32 * m44) / num,
				m33 = (m12 * m24 * m41 - m14 * m22 * m41 + m14 * m21 * m42 - m11 * m24 * m42 - m12 * m21 * m44 + m11 * m22 * m44) / num,
				m34 = (m14 * m22 * m31 - m12 * m24 * m31 - m14 * m21 * m32 + m11 * m24 * m32 + m12 * m21 * m34 - m11 * m22 * m34) / num,
				m41 = (m23 * m32 * m41 - m22 * m33 * m41 - m23 * m31 * m42 + m21 * m33 * m42 + m22 * m31 * m43 - m21 * m32 * m43) / num,
				m42 = (m12 * m33 * m41 - m13 * m32 * m41 + m13 * m31 * m42 - m11 * m33 * m42 - m12 * m31 * m43 + m11 * m32 * m43) / num,
				m43 = (m13 * m22 * m41 - m12 * m23 * m41 - m13 * m21 * m42 + m11 * m23 * m42 + m12 * m21 * m43 - m11 * m22 * m43) / num,
				m44 = (m12 * m23 * m31 - m13 * m22 * m31 + m13 * m21 * m32 - m11 * m23 * m32 - m12 * m21 * m33 + m11 * m22 * m33) / num
			};
		}
	}

	public Matrix4 transpose => new Matrix4(m11, m21, m31, m41, m12, m22, m32, m42, m13, m23, m33, m43, m14, m24, m34, m44);

	public static Matrix4 identity => new Matrix4(1.0, 0.0, 0.0, 0.0, 0.0, 1.0, 0.0, 0.0, 0.0, 0.0, 1.0, 0.0, 0.0, 0.0, 0.0, 1.0);

	public static Matrix4 zero => new Matrix4(0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0);

	public void Set(double m11 = 0.0, double m12 = 0.0, double m13 = 0.0, double m14 = 0.0, double m21 = 0.0, double m22 = 0.0, double m23 = 0.0, double m24 = 0.0, double m31 = 0.0, double m32 = 0.0, double m33 = 0.0, double m34 = 0.0, double m41 = 0.0, double m42 = 0.0, double m43 = 0.0, double m44 = 0.0)
	{
		this.m11 = m11;
		this.m12 = m12;
		this.m13 = m13;
		this.m14 = m14;
		this.m21 = m21;
		this.m22 = m22;
		this.m23 = m23;
		this.m24 = m24;
		this.m31 = m31;
		this.m32 = m32;
		this.m33 = m33;
		this.m34 = m34;
		this.m41 = m41;
		this.m42 = m42;
		this.m43 = m43;
		this.m44 = m44;
	}

	public override string ToString()
	{
		return $"Matrix4(\r\n{m11,10:0.00}, {m12,10:0.00}, {m13,10:0.00}, {m14,10:0.00},\r\n{m21,10:0.00}, {m22,10:0.00}, {m23,10:0.00}, {m24,10:0.00},\r\n{m31,10:0.00}, {m32,10:0.00}, {m33,10:0.00}, {m34,10:0.00},\r\n{m41,10:0.00}, {m42,10:0.00}, {m43,10:0.00}, {m44,10:0.00}  )";
	}

	public Vector3 MultiplyPoint(Vector3 v)
	{
		return new Vector3(m11 * v.x + m12 * v.y + m13 * v.z + m14, m21 * v.x + m22 * v.y + m23 * v.z + m24, m31 * v.x + m32 * v.y + m33 * v.z + m34);
	}

	public Vector3 MultiplyVector(Vector3 v)
	{
		return new Vector3(m11 * v.x + m12 * v.y + m13 * v.z, m21 * v.x + m22 * v.y + m23 * v.z, m31 * v.x + m32 * v.y + m33 * v.z);
	}

	public static Matrix4 Translate(Vector3 v)
	{
		return new Matrix4(1.0, 0.0, 0.0, v.x, 0.0, 1.0, 0.0, v.y, 0.0, 0.0, 1.0, v.z, 0.0, 0.0, 0.0, 1.0);
	}

	public static Matrix4 RotateX(double angle)
	{
		return RotateXInRadian(Utils.DegreeToRadian(angle));
	}

	public static Matrix4 RotateXInRadian(double angle)
	{
		double num = Math.Cos(angle);
		double num2 = Math.Sin(angle);
		return new Matrix4(1.0, 0.0, 0.0, 0.0, 0.0, num, 0.0 - num2, 0.0, 0.0, num2, num, 0.0, 0.0, 0.0, 0.0, 1.0);
	}

	public static Matrix4 RotateY(double angle)
	{
		return RotateYInRadian(Utils.DegreeToRadian(angle));
	}

	public static Matrix4 RotateYInRadian(double angle)
	{
		double num = Math.Cos(angle);
		double num2 = Math.Sin(angle);
		return new Matrix4(num, 0.0, num2, 0.0, 0.0, 1.0, 0.0, 0.0, 0.0 - num2, 0.0, num, 0.0, 0.0, 0.0, 0.0, 1.0);
	}

	public static Matrix4 RotateZ(double angle)
	{
		return RotateZInRadian(Utils.DegreeToRadian(angle));
	}

	public static Matrix4 RotateZInRadian(double angle)
	{
		double num = Math.Cos(angle);
		double num2 = Math.Sin(angle);
		return new Matrix4(num, 0.0 - num2, 0.0, 0.0, num2, num, 0.0, 0.0, 0.0, 0.0, 1.0, 0.0, 0.0, 0.0, 0.0, 1.0);
	}

	public static Matrix4 Scale(Vector3 v)
	{
		return new Matrix4(v.x, 0.0, 0.0, 0.0, 0.0, v.y, 0.0, 0.0, 0.0, 0.0, v.z, 0.0, 0.0, 0.0, 0.0, 1.0);
	}

	public static Matrix4 AngleAxis(double angle, Vector3 axis)
	{
		return AngleAxisInRadian(Utils.DegreeToRadian(angle), axis);
	}

	public static Matrix4 AngleAxisInRadian(double angle, Vector3 axis)
	{
		Vector3 normalized = axis.normalized;
		double x = normalized.x;
		double y = normalized.y;
		double z = normalized.z;
		double num = Math.Sin(angle);
		double num2 = Math.Cos(angle);
		double num3 = 1.0 - num2;
		return new Matrix4
		{
			m11 = x * x * num3 + num2,
			m12 = x * y * num3 - z * num,
			m13 = x * z * num3 + y * num,
			m21 = y * x * num3 + z * num,
			m22 = y * y * num3 + num2,
			m23 = y * z * num3 - x * num,
			m31 = x * z * num3 - y * num,
			m32 = y * z * num3 + x * num,
			m33 = z * z * num3 + num2
		};
	}

	public static Matrix4 operator *(Matrix4 a, Matrix4 b)
	{
		return new Matrix4
		{
			m11 = a.m11 * b.m11 + a.m12 * b.m21 + a.m13 * b.m31 + a.m14 * b.m41,
			m12 = a.m11 * b.m12 + a.m12 * b.m22 + a.m13 * b.m32 + a.m14 * b.m42,
			m13 = a.m11 * b.m13 + a.m12 * b.m23 + a.m13 * b.m33 + a.m14 * b.m43,
			m14 = a.m11 * b.m14 + a.m12 * b.m24 + a.m13 * b.m34 + a.m14 * b.m44,
			m21 = a.m21 * b.m11 + a.m22 * b.m21 + a.m23 * b.m31 + a.m24 * b.m41,
			m22 = a.m21 * b.m12 + a.m22 * b.m22 + a.m23 * b.m32 + a.m24 * b.m42,
			m23 = a.m21 * b.m13 + a.m22 * b.m23 + a.m23 * b.m33 + a.m24 * b.m43,
			m24 = a.m21 * b.m14 + a.m22 * b.m24 + a.m23 * b.m34 + a.m24 * b.m44,
			m31 = a.m31 * b.m11 + a.m32 * b.m21 + a.m33 * b.m31 + a.m34 * b.m41,
			m32 = a.m31 * b.m12 + a.m32 * b.m22 + a.m33 * b.m32 + a.m34 * b.m42,
			m33 = a.m31 * b.m13 + a.m32 * b.m23 + a.m33 * b.m33 + a.m34 * b.m43,
			m34 = a.m31 * b.m14 + a.m32 * b.m24 + a.m33 * b.m34 + a.m34 * b.m44,
			m41 = a.m41 * b.m11 + a.m42 * b.m21 + a.m43 * b.m31 + a.m44 * b.m41,
			m42 = a.m41 * b.m12 + a.m42 * b.m22 + a.m43 * b.m32 + a.m44 * b.m42,
			m43 = a.m41 * b.m13 + a.m42 * b.m23 + a.m43 * b.m33 + a.m44 * b.m43,
			m44 = a.m41 * b.m14 + a.m42 * b.m24 + a.m43 * b.m34 + a.m44 * b.m44
		};
	}

	public static Vector3 operator *(Matrix4 m, Vector3 v)
	{
		return new Vector3(m.m11 * v.x + m.m12 * v.y + m.m13 * v.z + m.m14, m.m21 * v.x + m.m22 * v.y + m.m23 * v.z + m.m24, m.m31 * v.x + m.m32 * v.y + m.m33 * v.z + m.m34);
	}
}
