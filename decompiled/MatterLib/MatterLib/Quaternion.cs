using System;

namespace MatterLib;

[Serializable]
public struct Quaternion : IEquatable<Quaternion>
{
	private Vector3 xyz;

	private double w;

	public static readonly Quaternion Identity = new Quaternion(0.0, 0.0, 0.0, 1.0);

	public Vector3 Xyz
	{
		get
		{
			return xyz;
		}
		set
		{
			xyz = value;
		}
	}

	public double X
	{
		get
		{
			return xyz.X;
		}
		set
		{
			xyz.X = value;
		}
	}

	public double Y
	{
		get
		{
			return xyz.Y;
		}
		set
		{
			xyz.Y = value;
		}
	}

	public double Z
	{
		get
		{
			return xyz.Z;
		}
		set
		{
			xyz.Z = value;
		}
	}

	public double W
	{
		get
		{
			return w;
		}
		set
		{
			w = value;
		}
	}

	public double Length
	{
		get
		{
			double result = Math.Sqrt(W * W + Xyz.LengthSquared);
			if (true)
			{
			}
			return result;
		}
	}

	public double LengthSquared
	{
		get
		{
			double result = W * W + Xyz.LengthSquared;
			if (true)
			{
			}
			return result;
		}
	}

	public Quaternion(Vector3 v, double w)
	{
		xyz = v;
		this.w = w;
	}

	public Quaternion(double x, double y, double z, double w)
		: this(new Vector3(x, y, z), w)
	{
	}

	public Quaternion(Matrix4X4 m)
	{
		this = default;
		this = m.GetRotation();
	}

	private double ᜀ(double A_0, double A_1)
	{
		double result = default;
		while (true)
		{
			bool flag = A_1 < 0.0;
			int num = 0;
			while (true)
			{
				double num3;
				double num2;
				switch (num)
				{
				case 0:
					num = ((!flag) ? 2 : 11);
					continue;
				case 4:
					num = 6;
					continue;
				case 6:
					if (true)
					{
					}
					num3 = A_0;
					goto IL_009f;
				case 2:
					num = ((A_0 < 0.0) ? 10 : 4);
					continue;
				case 5:
					num = 1;
					continue;
				case 1:
					num2 = 0.0 - A_0;
					goto IL_00e1;
				case 11:
					num = 8;
					continue;
				case 8:
					num = ((A_0 < 0.0) ? 3 : 5);
					continue;
				case 10:
					num3 = 0.0 - A_0;
					goto IL_009f;
				case 3:
					num2 = A_0;
					goto IL_00e1;
				case 7:
				case 9:
					{
						return result;
					}
					IL_00e1:
					result = num2;
					num = 7;
					continue;
					IL_009f:
					result = num3;
					num = 9;
					continue;
				}
				break;
			}
		}
	}

	public Quaternion(Vector3 startingDirection, Vector3 endingDirection)
	{
		if ((endingDirection + startingDirection).LengthSquared == 0.0)
		{
			endingDirection += new Vector3(1E-07, 0.0, 0.0);
		}
		xyz = endingDirection.Cross(startingDirection);
		w = Math.Sqrt(Math.Pow(endingDirection.Length, 2.0) * Math.Pow(startingDirection.Length, 2.0)) + endingDirection.Dot(startingDirection);
		Normalize();
	}

	public Quaternion(Vector3Float startingDirection, Vector3Float endingDirection)
	{
		if ((endingDirection + startingDirection).LengthSquared == 0f)
		{
			endingDirection += new Vector3Float(1E-07, 0.0, 0.0);
		}
		xyz = new Vector3(endingDirection.Cross(startingDirection));
		w = Math.Sqrt(Math.Pow(endingDirection.Length, 2.0) * Math.Pow(startingDirection.Length, 2.0)) + (double)endingDirection.Dot(startingDirection);
		Normalize();
	}

	public void ToAxisAngle(out Vector3 axis, out double angle)
	{
		if (true)
		{
		}
		Vector4 vector = ToAxisAngle();
		axis = vector.Xyz;
		angle = vector.W;
	}

	public Vector4 ToAxisAngle()
	{
		switch (0)
		{
		}
		Vector4 result = default;
		double num2 = default;
		bool flag2 = default;
		while (true)
		{
			Vector4 vector = default;
			Quaternion quaternion = this;
			bool flag = quaternion.w > 1.0;
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (flag)
					{
						num = 2;
						continue;
					}
					goto case 5;
				case 1:
					vector.X = quaternion.X;
					vector.Y = quaternion.Y;
					vector.Z = quaternion.Z;
					num = 0;
					continue;
				case 2:
					quaternion.Normalize();
					num = 5;
					continue;
				case 0:
				case 6:
					result = vector;
					num = 4;
					continue;
				case 5:
					vector.W = 2.0 * Math.Acos(quaternion.w);
					num2 = Math.Sqrt(1.0 - quaternion.w * quaternion.w);
					flag2 = num2 < 0.001;
					if (true)
					{
					}
					num = 3;
					continue;
				case 3:
					if (!flag2)
					{
						vector.X = quaternion.X / num2;
						vector.Y = quaternion.Y / num2;
						vector.Z = quaternion.Z / num2;
						num = 6;
					}
					else
					{
						num = 1;
					}
					continue;
				case 4:
					return result;
				}
				break;
			}
		}
	}

	public void Normalize()
	{
		while (true)
		{
			if (true)
			{
			}
			double length = Length;
			bool flag = length != 0.0;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
				{
					double num2 = 1.0 / length;
					Xyz *= num2;
					W *= num2;
					num = 2;
					continue;
				}
				case 2:
					return;
				}
				break;
			}
		}
	}

	public void Conjugate()
	{
		Xyz = -Xyz;
	}

	public static Quaternion Add(Quaternion left, Quaternion right)
	{
		if (true)
		{
		}
		return new Quaternion(left.Xyz + right.Xyz, left.W + right.W);
	}

	public static void Add(ref Quaternion left, ref Quaternion right, out Quaternion result)
	{
		if (true)
		{
		}
		result = new Quaternion(left.Xyz + right.Xyz, left.W + right.W);
	}

	public static Quaternion Sub(Quaternion left, Quaternion right)
	{
		if (true)
		{
		}
		return new Quaternion(left.Xyz - right.Xyz, left.W - right.W);
	}

	public static void Sub(ref Quaternion left, ref Quaternion right, out Quaternion result)
	{
		if (true)
		{
		}
		result = new Quaternion(left.Xyz - right.Xyz, left.W - right.W);
	}

	[Obsolete("Use Multiply instead.")]
	public static Quaternion Mult(Quaternion left, Quaternion right)
	{
		if (true)
		{
		}
		return new Quaternion(right.W * left.Xyz + left.W * right.Xyz + left.Xyz.Cross(right.Xyz), left.W * right.W - left.Xyz.Dot(right.Xyz));
	}

	[Obsolete("Use Multiply instead.")]
	public static void Mult(ref Quaternion left, ref Quaternion right, out Quaternion result)
	{
		if (true)
		{
		}
		result = new Quaternion(right.W * left.Xyz + left.W * right.Xyz + left.Xyz.Cross(right.Xyz), left.W * right.W - left.Xyz.Dot(right.Xyz));
	}

	public static Quaternion Multiply(Quaternion left, Quaternion right)
	{
		if (true)
		{
		}
		Multiply(ref left, ref right, out var result);
		return result;
	}

	public static void Multiply(ref Quaternion left, ref Quaternion right, out Quaternion result)
	{
		if (true)
		{
		}
		result = new Quaternion(right.W * left.Xyz + left.W * right.Xyz + left.Xyz.Cross(right.Xyz), left.W * right.W - left.Xyz.Dot(right.Xyz));
	}

	public static void Multiply(ref Quaternion quaternion, double scale, out Quaternion result)
	{
		if (true)
		{
		}
		result = new Quaternion(quaternion.X * scale, quaternion.Y * scale, quaternion.Z * scale, quaternion.W * scale);
	}

	public static Quaternion Multiply(Quaternion quaternion, double scale)
	{
		if (true)
		{
		}
		return new Quaternion(quaternion.X * scale, quaternion.Y * scale, quaternion.Z * scale, quaternion.W * scale);
	}

	public static Quaternion Conjugate(Quaternion q)
	{
		Quaternion result = new Quaternion(-q.Xyz, q.W);
		if (true)
		{
		}
		return result;
	}

	public static void Conjugate(ref Quaternion q, out Quaternion result)
	{
		result = new Quaternion(-q.Xyz, q.W);
	}

	public static Quaternion Invert(Quaternion q)
	{
		Invert(ref q, out var result);
		return result;
	}

	public static void Invert(ref Quaternion q, out Quaternion result)
	{
		while (true)
		{
			double lengthSquared = q.LengthSquared;
			bool flag = lengthSquared != 0.0;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (true)
					{
					}
					if (flag)
					{
						num = 0;
						continue;
					}
					result = q;
					num = 1;
					continue;
				case 1:
					return;
				case 0:
				{
					double num2 = 1.0 / lengthSquared;
					result = new Quaternion(q.Xyz * (0.0 - num2), q.W * num2);
					num = 3;
					continue;
				}
				case 3:
					return;
				}
				break;
			}
		}
	}

	public static Quaternion Normalize(Quaternion q)
	{
		Normalize(ref q, out var result);
		return result;
	}

	public static void Normalize(ref Quaternion q, out Quaternion result)
	{
		if (true)
		{
		}
		double num = 1.0 / q.Length;
		result = new Quaternion(q.Xyz * num, q.W * num);
	}

	public static Quaternion FromEulerAngles(Vector3 rotation)
	{
		if (true)
		{
		}
		Quaternion quaternion = FromAxisAngle(Vector3.UnitX, rotation.X);
		Quaternion quaternion2 = FromAxisAngle(Vector3.UnitY, rotation.Y);
		Quaternion quaternion3 = FromAxisAngle(Vector3.UnitZ, rotation.Z);
		return quaternion3 * quaternion2 * quaternion;
	}

	public static Quaternion FromAxisAngle(Vector3 axis, double angle)
	{
		Quaternion result = default;
		while (true)
		{
			bool flag = axis.LengthSquared == 0.0;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					if (flag)
					{
						num = 1;
						continue;
					}
					Quaternion identity = Identity;
					angle *= 0.5;
					axis.Normalize();
					identity.Xyz = axis * Math.Sin(angle);
					identity.W = Math.Cos(angle);
					result = Normalize(identity);
					if (true)
					{
					}
					num = 0;
					continue;
				}
				case 1:
					result = Identity;
					num = 3;
					continue;
				case 0:
				case 3:
					return result;
				}
				break;
			}
		}
	}

	public static Quaternion Slerp(Quaternion q1, Quaternion q2, double blend)
	{
		switch (0)
		{
		}
		bool flag4 = default;
		double num4 = default;
		bool flag7 = default;
		double num2 = default;
		double num3 = default;
		Quaternion result = default;
		Quaternion q3 = default;
		bool flag3 = default;
		bool flag6 = default;
		bool flag2 = default;
		bool flag5 = default;
		while (true)
		{
			bool flag = q1.LengthSquared == 0.0;
			int num = 22;
			while (true)
			{
				int num8;
				switch (num)
				{
				case 22:
					if (flag)
					{
						num = 6;
						continue;
					}
					flag4 = q2.LengthSquared == 0.0;
					num = 16;
					continue;
				case 24:
					num8 = 1;
					goto IL_023f;
				case 5:
					num = 15;
					continue;
				case 15:
					num8 = ((num4 <= -1.0) ? 1 : 0);
					goto IL_023f;
				case 2:
					flag7 = num4 < 0.9900000095367432;
					num = 1;
					continue;
				case 1:
					if (flag7)
					{
						num = 8;
						continue;
					}
					num2 = 1.0 - blend;
					num3 = blend;
					num = 17;
					continue;
				case 9:
					result = q1;
					num = 3;
					continue;
				case 16:
					if (flag4)
					{
						num = 9;
						continue;
					}
					num4 = q1.W * q2.W + q1.Xyz.Dot(q2.Xyz);
					num = 10;
					continue;
				case 0:
				case 17:
					q3 = new Quaternion(num2 * q1.Xyz + num3 * q2.Xyz, num2 * q1.W + num3 * q2.W);
					flag3 = q3.LengthSquared > 0.0;
					num = 11;
					continue;
				case 11:
					if (flag3)
					{
						num = 18;
						continue;
					}
					result = Identity;
					num = 25;
					continue;
				case 10:
					num = ((!(num4 >= 1.0)) ? 5 : 24);
					continue;
				case 14:
					if (flag6)
					{
						num = 23;
						continue;
					}
					flag2 = num4 < 0.0;
					num = 21;
					continue;
				case 19:
					q2.Xyz = -q2.Xyz;
					q2.W = 0.0 - q2.W;
					num4 = 0.0 - num4;
					num = 2;
					continue;
				case 6:
					flag5 = q2.LengthSquared == 0.0;
					num = 12;
					continue;
				case 12:
					if (!flag5)
					{
						result = q2;
						num = 7;
					}
					else
					{
						num = 4;
					}
					continue;
				case 8:
				{
					double num5 = Math.Acos(num4);
					double num6 = Math.Sin(num5);
					double num7 = 1.0 / num6;
					num2 = Math.Sin(num5 * (1.0 - blend)) * num7;
					num3 = Math.Sin(num5 * blend) * num7;
					num = 0;
					continue;
				}
				case 23:
					result = q1;
					num = 20;
					continue;
				case 18:
					result = Normalize(q3);
					num = 13;
					continue;
				case 21:
					if (true)
					{
					}
					if (flag2)
					{
						num = 19;
						continue;
					}
					goto case 2;
				case 4:
					result = Identity;
					num = 26;
					continue;
				case 3:
				case 7:
				case 13:
				case 20:
				case 25:
				case 26:
					{
						return result;
					}
					IL_023f:
					flag6 = (byte)num8 != 0;
					num = 14;
					continue;
				}
				break;
			}
		}
	}

	public static Quaternion operator +(Quaternion left, Quaternion right)
	{
		if (true)
		{
		}
		left.Xyz += right.Xyz;
		left.W += right.W;
		return left;
	}

	public static Quaternion operator -(Quaternion left, Quaternion right)
	{
		left.Xyz -= right.Xyz;
		left.W -= right.W;
		Quaternion result = left;
		if (true)
		{
		}
		return result;
	}

	public static Quaternion operator *(Quaternion left, Quaternion right)
	{
		Multiply(ref left, ref right, out left);
		Quaternion result = left;
		if (true)
		{
		}
		return result;
	}

	public static Quaternion operator *(Quaternion quaternion, double scale)
	{
		Multiply(ref quaternion, scale, out quaternion);
		Quaternion result = quaternion;
		if (true)
		{
		}
		return result;
	}

	public static Quaternion operator *(double scale, Quaternion quaternion)
	{
		if (true)
		{
		}
		return new Quaternion(quaternion.X * scale, quaternion.Y * scale, quaternion.Z * scale, quaternion.W * scale);
	}

	public static bool operator ==(Quaternion left, Quaternion right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(Quaternion left, Quaternion right)
	{
		return !left.Equals(right);
	}

	public override string ToString()
	{
		int a_ = 16;
		string result = string.Format(Vector3FloatEx.b("觞\udbe0쏢黤ퟦ铨쟪췬룮쯰폲軴웶蓸", a_), Xyz, W);
		if (true)
		{
		}
		return result;
	}

	public override bool Equals(object other)
	{
		bool result = default;
		while (true)
		{
			bool flag = !(other is Quaternion);
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 2;
						continue;
					}
					result = this == (Quaternion)other;
					num = 3;
					continue;
				case 2:
					result = false;
					if (true)
					{
					}
					num = 0;
					continue;
				case 0:
				case 3:
					return result;
				}
				break;
			}
		}
	}

	public override int GetHashCode()
	{
		if (true)
		{
		}
		return new global::ᜏ<double, double, double, double>(Xyz.X, Xyz.Y, Xyz.Z, W).GetHashCode();
	}

	public bool Equals(Quaternion other)
	{
		if (true)
		{
		}
		bool result = default;
		while (true)
		{
			int num = 2;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 2:
					num = ((Xyz == other.Xyz) ? 3 : 0);
					continue;
				case 3:
					num = 1;
					continue;
				case 1:
					num2 = ((W == other.W) ? 1 : 0);
					goto IL_006f;
				case 0:
					num2 = 0;
					goto IL_006f;
				case 4:
					{
						return result;
					}
					IL_006f:
					result = (byte)num2 != 0;
					num = 4;
					continue;
				}
				break;
			}
		}
	}
}
