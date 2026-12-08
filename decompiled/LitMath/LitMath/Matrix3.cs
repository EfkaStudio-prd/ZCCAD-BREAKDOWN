using System;

namespace LitMath;

public struct Matrix3(double m11 = 0.0, double m12 = 0.0, double m13 = 0.0, double m21 = 0.0, double m22 = 0.0, double m23 = 0.0, double m31 = 0.0, double m32 = 0.0, double m33 = 0.0)
{
	public double m11 = m11;

	public double m12 = m12;

	public double m13 = m13;

	public double m21 = m21;

	public double m22 = m22;

	public double m23 = m23;

	public double m31 = m31;

	public double m32 = m32;

	public double m33 = m33;

	public double determinant => m11 * m22 * m33 + m12 * m23 * m31 + m13 * m21 * m32 - m11 * m23 * m32 - m12 * m21 * m33 - m13 * m22 * m31;

	public Matrix3 inverse
	{
		get
		{
			double num = determinant;
			if (num == 0.0)
			{
				return identity;
			}
			return new Matrix3
			{
				m11 = (m22 * m33 - m23 * m32) / num,
				m12 = (m13 * m32 - m12 * m33) / num,
				m13 = (m12 * m23 - m13 * m22) / num,
				m21 = (m23 * m31 - m21 * m33) / num,
				m22 = (m11 * m33 - m13 * m31) / num,
				m23 = (m13 * m21 - m11 * m23) / num,
				m31 = (m21 * m32 - m22 * m31) / num,
				m32 = (m12 * m31 - m11 * m32) / num,
				m33 = (m11 * m22 - m12 * m21) / num
			};
		}
	}

	public Matrix3 transpose => new Matrix3(m11, m21, m31, m12, m22, m32, m13, m23, m33);

	public static Matrix3 identity => new Matrix3(1.0, 0.0, 0.0, 0.0, 1.0, 0.0, 0.0, 0.0, 1.0);

	public static Matrix3 zero => new Matrix3(0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0);

	public void Set(double m11 = 0.0, double m12 = 0.0, double m13 = 0.0, double m21 = 0.0, double m22 = 0.0, double m23 = 0.0, double m31 = 0.0, double m32 = 0.0, double m33 = 0.0)
	{
		this.m11 = m11;
		this.m12 = m12;
		this.m13 = m13;
		this.m21 = m21;
		this.m22 = m22;
		this.m23 = m23;
		this.m31 = m31;
		this.m32 = m32;
		this.m33 = m33;
	}

	public override string ToString()
	{
		string format = "Matrix3(\r\n{0,10:0.00}, {1,10:0.00}, {2,10:0.00},\r\n{3,10:0.00}, {4,10:0.00}, {5,10:0.00},\r\n{6,10:0.00}, {7,10:0.00}, {8,10:0.00}  )";
		return string.Format(format, m11, m12, m13, m21, m22, m23, m31, m32, m33);
	}

	public Vector2 MultiplyPoint(Vector2 v)
	{
		return new Vector2(m11 * v.x + m12 * v.y + m13, m21 * v.x + m22 * v.y + m23);
	}

	public Vector2 MultiplyVector(Vector2 v)
	{
		return new Vector2(m11 * v.x + m12 * v.y, m21 * v.x + m22 * v.y);
	}

	public static Matrix3 Translate(Vector2 v)
	{
		return new Matrix3(1.0, 0.0, v.x, 0.0, 1.0, v.y, 0.0, 0.0, 1.0);
	}

	public static Matrix3 Rotate(double angle)
	{
		return RotateInRadian(Utils.DegreeToRadian(angle));
	}

	public static Matrix3 RotateInRadian(double angle)
	{
		double num = Math.Cos(angle);
		double num2 = Math.Sin(angle);
		return new Matrix3(num, 0.0 - num2, 0.0, num2, num, 0.0, 0.0, 0.0, 1.0);
	}

	public static Matrix3 Scale(Vector2 v)
	{
		return new Matrix3(v.x, 0.0, 0.0, 0.0, v.y, 0.0, 0.0, 0.0, 1.0);
	}

	public static Matrix3 operator *(Matrix3 a, Matrix3 b)
	{
		return new Matrix3
		{
			m11 = a.m11 * b.m11 + a.m12 * b.m21 + a.m13 * b.m31,
			m12 = a.m11 * b.m12 + a.m12 * b.m22 + a.m13 * b.m32,
			m13 = a.m11 * b.m13 + a.m12 * b.m23 + a.m13 * b.m33,
			m21 = a.m21 * b.m11 + a.m22 * b.m21 + a.m23 * b.m31,
			m22 = a.m21 * b.m12 + a.m22 * b.m22 + a.m23 * b.m32,
			m23 = a.m21 * b.m13 + a.m22 * b.m23 + a.m23 * b.m33,
			m31 = a.m31 * b.m11 + a.m32 * b.m21 + a.m33 * b.m31,
			m32 = a.m31 * b.m12 + a.m32 * b.m22 + a.m33 * b.m32,
			m33 = a.m31 * b.m13 + a.m32 * b.m23 + a.m33 * b.m33
		};
	}

	public static Vector2 operator *(Matrix3 m, Vector2 v)
	{
		return new Vector2(m.m11 * v.x + m.m12 * v.y + m.m13, m.m21 * v.x + m.m22 * v.y + m.m23);
	}
}
