using System;
using System.Runtime.InteropServices;

namespace MatterLib;

[Serializable]
public struct Vector2Float : IEquatable<Vector2Float>
{
	public float X;

	public float Y;

	public static Vector2Float UnitX;

	public static Vector2Float UnitY;

	public static Vector2Float Zero;

	public static readonly Vector2Float One;

	public static readonly int SizeInBytes;

	public float this[int index]
	{
		get
		{
			float result = default;
			while (true)
			{
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 6:
						if (index != 0)
						{
							num = 3;
							continue;
						}
						result = X;
						num = 2;
						continue;
					case 3:
						if (true)
						{
						}
						num = 4;
						continue;
					case 1:
						num = 8;
						continue;
					case 8:
						result = 0f;
						num = 5;
						continue;
					case 4:
						num = 7;
						continue;
					case 7:
						if (index == 1)
						{
							result = Y;
							num = 0;
						}
						else
						{
							num = 1;
						}
						continue;
					case 0:
					case 2:
					case 5:
						return result;
					}
					break;
				}
			}
		}
		set
		{
			while (true)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (index != 0)
						{
							num = 7;
							continue;
						}
						X = value;
						num = 3;
						continue;
					case 7:
						if (true)
						{
						}
						num = 4;
						continue;
					case 1:
						return;
					case 5:
						num = 6;
						continue;
					case 6:
						throw new Exception();
					case 4:
						num = 2;
						continue;
					case 2:
						if (index == 1)
						{
							Y = value;
							num = 1;
						}
						else
						{
							num = 5;
						}
						continue;
					case 3:
						return;
					}
					break;
				}
			}
		}
	}

	public float Length
	{
		get
		{
			if (true)
			{
			}
			return (float)Math.Sqrt(X * X + Y * Y);
		}
	}

	public double LengthSquared
	{
		get
		{
			if (true)
			{
			}
			return X * X + Y * Y;
		}
	}

	public Vector2Float(double x, double y)
	{
		X = (float)x;
		Y = (float)y;
	}

	public Vector2Float(Vector3 vector)
	{
		X = (float)vector.X;
		Y = (float)vector.Y;
	}

	public Vector2Float(Vector2 vector)
	{
		X = (float)vector.X;
		Y = (float)vector.Y;
	}

	public Vector2Float(Vector3Float vector)
	{
		X = vector.X;
		Y = vector.Y;
	}

	public double GetDeltaAngle(Vector2Float startPosition, Vector2Float endPosition)
	{
		double num4 = default;
		double result = default;
		while (true)
		{
			startPosition -= this;
			double num = Math.Atan2(startPosition.Y, startPosition.X);
			int num2 = 7;
			while (true)
			{
				double num5;
				double num3;
				switch (num2)
				{
				case 7:
					num2 = ((!(num < 0.0)) ? 1 : 0);
					continue;
				case 1:
					num2 = 6;
					continue;
				case 6:
					num5 = num;
					goto IL_008d;
				case 0:
					num5 = num + 6.2831854820251465;
					goto IL_008d;
				case 8:
					num2 = ((num4 < 0.0) ? 5 : 4);
					continue;
				case 4:
					num2 = 2;
					continue;
				case 2:
					num3 = num4;
					goto IL_00e2;
				case 5:
					num3 = num4 + 6.2831854820251465;
					goto IL_00e2;
				case 3:
					{
						return result;
					}
					IL_00e2:
					num4 = num3;
					result = num4 - num;
					if (true)
					{
					}
					num2 = 3;
					continue;
					IL_008d:
					num = num5;
					endPosition -= this;
					num4 = Math.Atan2(endPosition.Y, endPosition.X);
					num2 = 8;
					continue;
				}
				break;
			}
		}
	}

	public void Rotate(double radians)
	{
		this = Rotate(this, radians);
	}

	public double GetAngle()
	{
		if (true)
		{
		}
		return Math.Atan2(Y, X);
	}

	public double GetAngle0To2PI()
	{
		return MathHelper.Range0ToTau(GetAngle());
	}

	public Vector2Float GetPerpendicularRight()
	{
		if (true)
		{
		}
		return new Vector2Float(Y, 0f - X);
	}

	public Vector2Float GetPerpendicularLeft()
	{
		Vector2Float result = new Vector2Float(0f - Y, X);
		if (true)
		{
		}
		return result;
	}

	public Vector2Float GetNormal()
	{
		if (true)
		{
		}
		Vector2Float result = this;
		result.Normalize();
		return result;
	}

	public void Normalize()
	{
		if (true)
		{
		}
		float num = 1f / Length;
		X *= num;
		Y *= num;
	}

	public static Vector2Float Add(Vector2Float a, Vector2Float b)
	{
		if (true)
		{
		}
		Add(ref a, ref b, out a);
		return a;
	}

	public static void Add(ref Vector2Float a, ref Vector2Float b, out Vector2Float result)
	{
		if (true)
		{
		}
		result = new Vector2Float(a.X + b.X, a.Y + b.Y);
	}

	public static Vector2Float Subtract(Vector2Float a, Vector2Float b)
	{
		if (true)
		{
		}
		Subtract(ref a, ref b, out a);
		return a;
	}

	public static void Subtract(ref Vector2Float a, ref Vector2Float b, out Vector2Float result)
	{
		if (true)
		{
		}
		result = new Vector2Float(a.X - b.X, a.Y - b.Y);
	}

	public static Vector2Float Multiply(Vector2Float vector, double scale)
	{
		if (true)
		{
		}
		Multiply(ref vector, scale, out vector);
		return vector;
	}

	public static void Multiply(ref Vector2Float vector, double scale, out Vector2Float result)
	{
		if (true)
		{
		}
		result = new Vector2Float((double)vector.X * scale, (double)vector.Y * scale);
	}

	public static Vector2Float Multiply(Vector2Float vector, Vector2Float scale)
	{
		Multiply(ref vector, ref scale, out vector);
		Vector2Float result = vector;
		if (true)
		{
		}
		return result;
	}

	public static void Multiply(ref Vector2Float vector, ref Vector2Float scale, out Vector2Float result)
	{
		if (true)
		{
		}
		result = new Vector2Float(vector.X * scale.X, vector.Y * scale.Y);
	}

	public static Vector2Float Divide(Vector2Float vector, double scale)
	{
		Divide(ref vector, scale, out vector);
		Vector2Float result = vector;
		if (true)
		{
		}
		return result;
	}

	public static void Divide(ref Vector2Float vector, double scale, out Vector2Float result)
	{
		Multiply(ref vector, 1.0 / scale, out result);
	}

	public static Vector2Float Divide(Vector2Float vector, Vector2Float scale)
	{
		if (true)
		{
		}
		Divide(ref vector, ref scale, out vector);
		return vector;
	}

	public static void Divide(ref Vector2Float vector, ref Vector2Float scale, out Vector2Float result)
	{
		if (true)
		{
		}
		result = new Vector2Float(vector.X / scale.X, vector.Y / scale.Y);
	}

	public static Vector2Float Min(Vector2Float a, Vector2Float b)
	{
		Vector2Float result = default;
		while (true)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					a.X = ((a.X < b.X) ? a.X : b.X);
					num = 2;
					continue;
				case 2:
					a.Y = ((a.Y < b.Y) ? a.Y : b.Y);
					result = a;
					if (true)
					{
					}
					num = 1;
					continue;
				case 1:
					return result;
				}
				break;
			}
		}
	}

	public static void Min(ref Vector2Float a, ref Vector2Float b, out Vector2Float result)
	{
		if (true)
		{
		}
		result.X = ((a.X < b.X) ? a.X : b.X);
		result.Y = ((a.Y < b.Y) ? a.Y : b.Y);
	}

	public static Vector2Float Max(Vector2Float a, Vector2Float b)
	{
		Vector2Float result = default;
		while (true)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					a.X = ((a.X > b.X) ? a.X : b.X);
					num = 0;
					continue;
				case 0:
					a.Y = ((a.Y > b.Y) ? a.Y : b.Y);
					result = a;
					if (true)
					{
					}
					num = 2;
					continue;
				case 2:
					return result;
				}
				break;
			}
		}
	}

	public static void Max(ref Vector2Float a, ref Vector2Float b, out Vector2Float result)
	{
		if (true)
		{
		}
		result.X = ((a.X > b.X) ? a.X : b.X);
		result.Y = ((a.Y > b.Y) ? a.Y : b.Y);
	}

	public static Vector2Float Clamp(Vector2Float vec, Vector2Float min, Vector2Float max)
	{
		Vector2Float result = default;
		while (true)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					float x;
					if (vec.X < min.X)
					{
						x = min.X;
					}
					else
					{
						x = ((vec.X > max.X) ? max.X : vec.X);
					}
					vec.X = x;
					num = 1;
					continue;
				}
				case 1:
				{
					float y;
					if (vec.Y < min.Y)
					{
						y = min.Y;
					}
					else
					{
						y = ((vec.Y > max.Y) ? max.Y : vec.Y);
					}
					vec.Y = y;
					result = vec;
					if (true)
					{
					}
					num = 2;
					continue;
				}
				case 2:
					return result;
				}
				break;
			}
		}
	}

	public static void Clamp(ref Vector2Float vec, ref Vector2Float min, ref Vector2Float max, out Vector2Float result)
	{
		if (true)
		{
		}
		ref float x = ref result.X;
		float num;
		if (vec.X < min.X)
		{
			num = min.X;
		}
		else
		{
			num = ((vec.X > max.X) ? max.X : vec.X);
		}
		x = num;
		ref float y = ref result.Y;
		float num2;
		if (vec.Y < min.Y)
		{
			num2 = min.Y;
		}
		else
		{
			num2 = ((vec.Y > max.Y) ? max.Y : vec.Y);
		}
		y = num2;
	}

	public static Vector2Float Normalize(Vector2Float vec)
	{
		float num = 1f / vec.Length;
		vec.X *= num;
		vec.Y *= num;
		Vector2Float result = vec;
		if (true)
		{
		}
		return result;
	}

	public static void Normalize(ref Vector2Float vec, out Vector2Float result)
	{
		if (true)
		{
		}
		float num = 1f / vec.Length;
		result.X = vec.X * num;
		result.Y = vec.Y * num;
	}

	public static double Dot(Vector2Float left, Vector2Float right)
	{
		if (true)
		{
		}
		return left.X * right.X + left.Y * right.Y;
	}

	public static void Dot(ref Vector2Float left, ref Vector2Float right, out double result)
	{
		if (true)
		{
		}
		result = left.X * right.X + left.Y * right.Y;
	}

	public static double Cross(Vector2Float left, Vector2Float right)
	{
		double result = left.X * right.Y - left.Y * right.X;
		if (true)
		{
		}
		return result;
	}

	public static Vector2Float Rotate(Vector2Float toRotate, double radians)
	{
		if (true)
		{
		}
		Rotate(ref toRotate, radians, out var output);
		return output;
	}

	public static void Rotate(ref Vector2Float input, double radians, out Vector2Float output)
	{
		if (true)
		{
		}
		float num = (float)Math.Cos(radians);
		float num2 = (float)Math.Sin(radians);
		output.X = input.X * num - input.Y * num2;
		output.Y = input.Y * num + input.X * num2;
	}

	public static Vector2Float Lerp(Vector2Float a, Vector2Float b, float blend)
	{
		a.X = blend * (b.X - a.X) + a.X;
		a.Y = blend * (b.Y - a.Y) + a.Y;
		Vector2Float result = a;
		if (true)
		{
		}
		return result;
	}

	public static void Lerp(ref Vector2Float a, ref Vector2Float b, float blend, out Vector2Float result)
	{
		if (true)
		{
		}
		result.X = blend * (b.X - a.X) + a.X;
		result.Y = blend * (b.Y - a.Y) + a.Y;
	}

	public static Vector2Float BaryCentric(Vector2Float a, Vector2Float b, Vector2Float c, float u, float v)
	{
		if (true)
		{
		}
		return a + u * (b - a) + v * (c - a);
	}

	public static void BaryCentric(ref Vector2Float a, ref Vector2Float b, ref Vector2Float c, double u, double v, out Vector2Float result)
	{
		if (true)
		{
		}
		result = a;
		Vector2Float a2 = b;
		Subtract(ref a2, ref a, out a2);
		Multiply(ref a2, u, out a2);
		Add(ref result, ref a2, out result);
		a2 = c;
		Subtract(ref a2, ref a, out a2);
		Multiply(ref a2, v, out a2);
		Add(ref result, ref a2, out result);
	}

	public static Vector2Float Transform(Vector2Float vec, Quaternion quat)
	{
		if (true)
		{
		}
		Transform(ref vec, ref quat, out var result);
		return result;
	}

	public static void Transform(ref Vector2Float vec, ref Quaternion quat, out Vector2Float result)
	{
		if (true)
		{
		}
		Quaternion right = new Quaternion(vec.X, vec.Y, 0.0, 0.0);
		Quaternion.Invert(ref quat, out var result2);
		Quaternion.Multiply(ref quat, ref right, out var result3);
		Quaternion.Multiply(ref result3, ref result2, out right);
		result = new Vector2Float(right.X, right.Y);
	}

	public static Vector2Float ComponentMin(Vector2Float a, Vector2Float b)
	{
		Vector2Float result = default;
		while (true)
		{
			if (true)
			{
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					a.X = ((a.X < b.X) ? a.X : b.X);
					num = 0;
					continue;
				case 0:
					a.Y = ((a.Y < b.Y) ? a.Y : b.Y);
					result = a;
					num = 2;
					continue;
				case 2:
					return result;
				}
				break;
			}
		}
	}

	public static void ComponentMin(ref Vector2Float a, ref Vector2Float b, out Vector2Float result)
	{
		if (true)
		{
		}
		result.X = ((a.X < b.X) ? a.X : b.X);
		result.Y = ((a.Y < b.Y) ? a.Y : b.Y);
	}

	public static Vector2Float ComponentMax(Vector2Float a, Vector2Float b)
	{
		Vector2Float result = default;
		while (true)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					a.X = ((a.X > b.X) ? a.X : b.X);
					num = 2;
					continue;
				case 2:
					if (true)
					{
					}
					a.Y = ((a.Y > b.Y) ? a.Y : b.Y);
					result = a;
					num = 0;
					continue;
				case 0:
					return result;
				}
				break;
			}
		}
	}

	public static void ComponentMax(ref Vector2Float a, ref Vector2Float b, out Vector2Float result)
	{
		if (true)
		{
		}
		result.X = ((a.X > b.X) ? a.X : b.X);
		result.Y = ((a.Y > b.Y) ? a.Y : b.Y);
	}

	public static Vector2Float operator +(Vector2Float left, Vector2Float right)
	{
		if (true)
		{
		}
		left.X += right.X;
		left.Y += right.Y;
		return left;
	}

	public static Vector2Float operator -(Vector2Float left, Vector2Float right)
	{
		if (true)
		{
		}
		left.X -= right.X;
		left.Y -= right.Y;
		return left;
	}

	public static Vector2Float operator -(Vector2Float vec)
	{
		if (true)
		{
		}
		vec.X = 0f - vec.X;
		vec.Y = 0f - vec.Y;
		return vec;
	}

	public static Vector2Float operator *(Vector2Float vec, float f)
	{
		if (true)
		{
		}
		vec.X *= f;
		vec.Y *= f;
		return vec;
	}

	public static Vector2Float operator *(float f, Vector2Float vec)
	{
		if (true)
		{
		}
		vec.X *= f;
		vec.Y *= f;
		return vec;
	}

	public static Vector2Float operator /(Vector2Float vec, float f)
	{
		float num = 1f / f;
		vec.X *= num;
		vec.Y *= num;
		Vector2Float result = vec;
		if (true)
		{
		}
		return result;
	}

	public static Vector2Float operator /(float f, Vector2Float vec)
	{
		vec.X = f / vec.X;
		vec.Y = f / vec.Y;
		Vector2Float result = vec;
		if (true)
		{
		}
		return result;
	}

	public static bool operator ==(Vector2Float left, Vector2Float right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(Vector2Float left, Vector2Float right)
	{
		return !left.Equals(right);
	}

	public override string ToString()
	{
		int a_ = 7;
		string result = string.Format(Vector3FloatEx.b("ﻕꏗ\uead9ꇛ\uf2dd샟駡헣鯥쇧", a_), X, Y);
		if (true)
		{
		}
		return result;
	}

	public override int GetHashCode()
	{
		if (true)
		{
		}
		return new global::ᜧ<float, float>(X, Y).GetHashCode();
	}

	public override bool Equals(object obj)
	{
		bool result = default;
		while (true)
		{
			bool flag = !(obj is Vector2Float);
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						num = 2;
						continue;
					}
					result = Equals((Vector2Float)obj);
					num = 1;
					continue;
				case 2:
					result = false;
					num = 3;
					continue;
				case 1:
				case 3:
					if (true)
					{
					}
					return result;
				}
				break;
			}
		}
	}

	public bool Equals(Vector2Float other)
	{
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
					if (X == other.X)
					{
						num = 1;
						continue;
					}
					if (true)
					{
					}
					num = 4;
					continue;
				case 1:
					num = 0;
					continue;
				case 0:
					num2 = ((Y == other.Y) ? 1 : 0);
					goto IL_0068;
				case 4:
					num2 = 0;
					goto IL_0068;
				case 3:
					{
						return result;
					}
					IL_0068:
					result = (byte)num2 != 0;
					num = 3;
					continue;
				}
				break;
			}
		}
	}

	public bool Equals(Vector2Float other, double errorRange)
	{
		bool result = default;
		bool flag = default;
		while (true)
		{
			int num = 8;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 8:
					if ((double)X < (double)other.X + errorRange)
					{
						num = 5;
						continue;
					}
					goto IL_0130;
				case 3:
					result = true;
					num = 10;
					continue;
				case 1:
					num2 = 0;
					goto IL_010e;
				case 5:
					if (true)
					{
					}
					num = 9;
					continue;
				case 9:
					if ((double)X > (double)other.X - errorRange)
					{
						num = 6;
						continue;
					}
					goto IL_0130;
				case 6:
					num = 7;
					continue;
				case 7:
					num = ((!((double)Y < (double)other.Y + errorRange)) ? 1 : 2);
					continue;
				case 2:
					num = 0;
					continue;
				case 0:
					num2 = (((double)Y > (double)other.Y - errorRange) ? 1 : 0);
					goto IL_010e;
				case 11:
					if (!flag)
					{
						result = false;
						num = 4;
					}
					else
					{
						num = 3;
					}
					continue;
				case 12:
					num2 = 0;
					goto IL_010e;
				case 4:
				case 10:
					{
						return result;
					}
					IL_0130:
					num = 12;
					continue;
					IL_010e:
					flag = (byte)num2 != 0;
					num = 11;
					continue;
				}
				break;
			}
		}
	}

	static Vector2Float()
	{
		if (true)
		{
		}
		UnitX = new Vector2Float(1.0, 0.0);
		UnitY = new Vector2Float(0.0, 1.0);
		Zero = new Vector2Float(0.0, 0.0);
		One = new Vector2Float(1.0, 1.0);
		SizeInBytes = Marshal.SizeOf<Vector2Float>(default);
	}
}
