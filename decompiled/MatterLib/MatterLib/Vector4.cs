using System;
using System.Linq;
using System.Runtime.InteropServices;

namespace MatterLib;

[Serializable]
public struct Vector4 : IEquatable<Vector4>
{
	public double X;

	public double Y;

	public double Z;

	public double W;

	public static Vector4 UnitX;

	public static Vector4 UnitY;

	public static Vector4 UnitZ;

	public static Vector4 UnitW;

	public static Vector4 Zero;

	public static readonly Vector4 One;

	public static readonly int SizeInBytes;

	public double this[int index]
	{
		get
		{
			double result = default;
			while (true)
			{
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 6:
						switch (index)
						{
						default:
							num = 1;
							break;
						case 3:
							if (true)
							{
							}
							result = W;
							num = 4;
							break;
						case 1:
							result = Y;
							num = 5;
							break;
						case 0:
							result = X;
							num = 2;
							break;
						case 2:
							result = Z;
							num = 0;
							break;
						}
						continue;
					case 1:
						num = 7;
						continue;
					case 7:
						result = 0.0;
						num = 3;
						continue;
					case 0:
					case 2:
					case 3:
					case 4:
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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 6:
						switch (index)
						{
						default:
							num = 0;
							break;
						case 3:
							W = value;
							num = 3;
							break;
						case 1:
							Y = value;
							num = 4;
							break;
						case 0:
							X = value;
							num = 1;
							break;
						case 2:
							Z = value;
							num = 5;
							break;
						}
						continue;
					case 3:
						return;
					case 4:
						return;
					case 0:
						num = 2;
						continue;
					case 2:
						throw new Exception();
					case 1:
						if (1 == 0)
						{
						}
						return;
					case 5:
						return;
					}
					break;
				}
			}
		}
	}

	public double Length
	{
		get
		{
			double result = Math.Sqrt(X * X + Y * Y + Z * Z + W * W);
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
			double result = X * X + Y * Y + Z * Z + W * W;
			if (true)
			{
			}
			return result;
		}
	}

	public Vector2 Xy
	{
		get
		{
			return new Vector2(X, Y);
		}
		set
		{
			X = value.X;
			Y = value.Y;
		}
	}

	public Vector3 Xyz
	{
		get
		{
			if (true)
			{
			}
			return new Vector3(X, Y, Z);
		}
		set
		{
			if (true)
			{
			}
			X = value.X;
			Y = value.Y;
			Z = value.Z;
		}
	}

	public Vector4(double x, double y, double z, double w)
	{
		X = x;
		Y = y;
		Z = z;
		W = w;
	}

	public Vector4(Vector2 v)
	{
		X = v.X;
		Y = v.Y;
		Z = 0.0;
		W = 0.0;
	}

	public Vector4(Vector3 v)
	{
		X = v.X;
		Y = v.Y;
		Z = v.Z;
		W = 0.0;
	}

	public Vector4(Vector3 v, double w)
	{
		X = v.X;
		Y = v.Y;
		Z = v.Z;
		W = w;
	}

	public Vector4(Vector4 v)
	{
		X = v.X;
		Y = v.Y;
		Z = v.Z;
		W = v.W;
	}

	public static Vector4 Parse(string s)
	{
		switch (0)
		{
		}
		double[] array = default;
		int num2 = default;
		bool flag = default;
		Vector4 result = default;
		while (true)
		{
			Vector4 zero = Zero;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					array = s.Split(',').Select((string A_0) =>
					{
						double.TryParse(A_0, out var result2);
						return result2;
					}).ToArray();
					num2 = 0;
					num = 4;
					continue;
				case 2:
				case 4:
					if (true)
					{
					}
					flag = num2 < Math.Min(4, array.Length);
					num = 3;
					continue;
				case 3:
					if (!flag)
					{
						num = 5;
						continue;
					}
					zero[num2] = array[num2];
					num2++;
					num = 2;
					continue;
				case 5:
					result = zero;
					num = 0;
					continue;
				case 0:
					return result;
				}
				break;
			}
		}
	}

	public void Normalize()
	{
		if (true)
		{
		}
		double num = 1.0 / Length;
		X *= num;
		Y *= num;
		Z *= num;
		W *= num;
	}

	public bool IsValid()
	{
		bool result = default;
		bool flag = default;
		while (true)
		{
			int num = 1;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 1:
					if (!double.IsNaN(X))
					{
						num = 3;
						continue;
					}
					goto IL_0078;
				case 0:
					num2 = 1;
					goto IL_0119;
				case 2:
					num = 14;
					continue;
				case 14:
					if (!double.IsNaN(W))
					{
						num = 8;
						continue;
					}
					goto IL_0078;
				case 19:
					if (true)
					{
					}
					num = 13;
					continue;
				case 13:
					if (!double.IsNaN(Y))
					{
						num = 4;
						continue;
					}
					goto IL_0078;
				case 6:
					result = false;
					num = 11;
					continue;
				case 3:
					num = 10;
					continue;
				case 10:
					if (!double.IsInfinity(X))
					{
						num = 19;
						continue;
					}
					goto IL_0078;
				case 17:
					if (flag)
					{
						num = 6;
						continue;
					}
					result = true;
					num = 18;
					continue;
				case 16:
					num = 15;
					continue;
				case 15:
					if (!double.IsInfinity(Z))
					{
						num = 2;
						continue;
					}
					goto IL_0078;
				case 4:
					num = 9;
					continue;
				case 9:
					if (!double.IsInfinity(Y))
					{
						num = 5;
						continue;
					}
					goto IL_0078;
				case 8:
					num = 7;
					continue;
				case 7:
					num2 = (double.IsInfinity(W) ? 1 : 0);
					goto IL_0119;
				case 5:
					num = 12;
					continue;
				case 12:
					if (!double.IsNaN(Z))
					{
						num = 16;
						continue;
					}
					goto IL_0078;
				case 11:
				case 18:
					{
						return result;
					}
					IL_0078:
					num = 0;
					continue;
					IL_0119:
					flag = (byte)num2 != 0;
					num = 17;
					continue;
				}
				break;
			}
		}
	}

	public static Vector4 Add(Vector4 a, Vector4 b)
	{
		Add(ref a, ref b, out a);
		Vector4 result = a;
		if (true)
		{
		}
		return result;
	}

	public static void Add(ref Vector4 a, ref Vector4 b, out Vector4 result)
	{
		if (true)
		{
		}
		result = new Vector4(a.X + b.X, a.Y + b.Y, a.Z + b.Z, a.W + b.W);
	}

	public static Vector4 Subtract(Vector4 a, Vector4 b)
	{
		Subtract(ref a, ref b, out a);
		Vector4 result = a;
		if (true)
		{
		}
		return result;
	}

	public static void Subtract(ref Vector4 a, ref Vector4 b, out Vector4 result)
	{
		if (true)
		{
		}
		result = new Vector4(a.X - b.X, a.Y - b.Y, a.Z - b.Z, a.W - b.W);
	}

	public static Vector4 Multiply(Vector4 vector, double scale)
	{
		if (true)
		{
		}
		Multiply(ref vector, scale, out vector);
		return vector;
	}

	public static void Multiply(ref Vector4 vector, double scale, out Vector4 result)
	{
		if (true)
		{
		}
		result = new Vector4(vector.X * scale, vector.Y * scale, vector.Z * scale, vector.W * scale);
	}

	public static Vector4 Multiply(Vector4 vector, Vector4 scale)
	{
		if (true)
		{
		}
		Multiply(ref vector, ref scale, out vector);
		return vector;
	}

	public static void Multiply(ref Vector4 vector, ref Vector4 scale, out Vector4 result)
	{
		if (true)
		{
		}
		result = new Vector4(vector.X * scale.X, vector.Y * scale.Y, vector.Z * scale.Z, vector.W * scale.W);
	}

	public static Vector4 Divide(Vector4 vector, double scale)
	{
		if (true)
		{
		}
		Divide(ref vector, scale, out vector);
		return vector;
	}

	public static void Divide(ref Vector4 vector, double scale, out Vector4 result)
	{
		Multiply(ref vector, 1.0 / scale, out result);
	}

	public static Vector4 Divide(Vector4 vector, Vector4 scale)
	{
		Divide(ref vector, ref scale, out vector);
		Vector4 result = vector;
		if (true)
		{
		}
		return result;
	}

	public static void Divide(ref Vector4 vector, ref Vector4 scale, out Vector4 result)
	{
		if (true)
		{
		}
		result = new Vector4(vector.X / scale.X, vector.Y / scale.Y, vector.Z / scale.Z, vector.W / scale.W);
	}

	public static Vector4 Min(Vector4 a, Vector4 b)
	{
		Vector4 result = default;
		while (true)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					a.X = ((a.X < b.X) ? a.X : b.X);
					num = 4;
					continue;
				case 4:
					a.Y = ((a.Y < b.Y) ? a.Y : b.Y);
					num = 1;
					continue;
				case 1:
					a.Z = ((a.Z < b.Z) ? a.Z : b.Z);
					num = 3;
					continue;
				case 3:
					a.W = ((a.W < b.W) ? a.W : b.W);
					result = a;
					num = 0;
					continue;
				case 0:
					if (true)
					{
					}
					return result;
				}
				break;
			}
		}
	}

	public static void Min(ref Vector4 a, ref Vector4 b, out Vector4 result)
	{
		while (true)
		{
			if (true)
			{
			}
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					result.X = ((a.X < b.X) ? a.X : b.X);
					num = 0;
					continue;
				case 0:
					result.Y = ((a.Y < b.Y) ? a.Y : b.Y);
					num = 3;
					continue;
				case 3:
					result.Z = ((a.Z < b.Z) ? a.Z : b.Z);
					num = 1;
					continue;
				case 1:
					result.W = ((a.W < b.W) ? a.W : b.W);
					return;
				}
				break;
			}
		}
	}

	public static Vector4 Max(Vector4 a, Vector4 b)
	{
		Vector4 result = default;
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
					a.Y = ((a.Y > b.Y) ? a.Y : b.Y);
					num = 3;
					continue;
				case 3:
					a.Z = ((a.Z > b.Z) ? a.Z : b.Z);
					if (true)
					{
					}
					num = 0;
					continue;
				case 0:
					a.W = ((a.W > b.W) ? a.W : b.W);
					result = a;
					num = 4;
					continue;
				case 4:
					return result;
				}
				break;
			}
		}
	}

	public static void Max(ref Vector4 a, ref Vector4 b, out Vector4 result)
	{
		while (true)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					result.X = ((a.X > b.X) ? a.X : b.X);
					num = 2;
					continue;
				case 2:
					result.Y = ((a.Y > b.Y) ? a.Y : b.Y);
					num = 3;
					continue;
				case 3:
					result.Z = ((a.Z > b.Z) ? a.Z : b.Z);
					num = 0;
					continue;
				case 0:
					if (true)
					{
					}
					result.W = ((a.W > b.W) ? a.W : b.W);
					return;
				}
				break;
			}
		}
	}

	public static Vector4 Clamp(Vector4 vec, Vector4 min, Vector4 max)
	{
		Vector4 result = default;
		while (true)
		{
			if (true)
			{
			}
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					double x;
					if (vec.X < min.X)
					{
						x = min.X;
					}
					else
					{
						x = ((vec.X > max.X) ? max.X : vec.X);
					}
					vec.X = x;
					num = 0;
					continue;
				}
				case 0:
				{
					double y;
					if (vec.Y < min.Y)
					{
						y = min.Y;
					}
					else
					{
						y = ((vec.Y > max.Y) ? max.Y : vec.Y);
					}
					vec.Y = y;
					num = 1;
					continue;
				}
				case 1:
				{
					double z;
					if (vec.X < min.Z)
					{
						z = min.Z;
					}
					else
					{
						z = ((vec.Z > max.Z) ? max.Z : vec.Z);
					}
					vec.Z = z;
					num = 3;
					continue;
				}
				case 3:
				{
					double w;
					if (vec.Y < min.W)
					{
						w = min.W;
					}
					else
					{
						w = ((vec.W > max.W) ? max.W : vec.W);
					}
					vec.W = w;
					result = vec;
					num = 4;
					continue;
				}
				case 4:
					return result;
				}
				break;
			}
		}
	}

	public static void Clamp(ref Vector4 vec, ref Vector4 min, ref Vector4 max, out Vector4 result)
	{
		while (true)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					ref double x = ref result.X;
					double num5;
					if (vec.X < min.X)
					{
						num5 = min.X;
					}
					else
					{
						num5 = ((vec.X > max.X) ? max.X : vec.X);
					}
					x = num5;
					num = 2;
					continue;
				}
				case 2:
				{
					ref double y = ref result.Y;
					double num4;
					if (vec.Y < min.Y)
					{
						num4 = min.Y;
					}
					else
					{
						num4 = ((vec.Y > max.Y) ? max.Y : vec.Y);
					}
					y = num4;
					num = 0;
					continue;
				}
				case 0:
				{
					ref double z = ref result.Z;
					double num3;
					if (vec.X < min.Z)
					{
						num3 = min.Z;
					}
					else
					{
						num3 = ((vec.Z > max.Z) ? max.Z : vec.Z);
					}
					z = num3;
					if (true)
					{
					}
					num = 3;
					continue;
				}
				case 3:
				{
					ref double w = ref result.W;
					double num2;
					if (vec.Y < min.W)
					{
						num2 = min.W;
					}
					else
					{
						num2 = ((vec.W > max.W) ? max.W : vec.W);
					}
					w = num2;
					return;
				}
				}
				break;
			}
		}
	}

	public static Vector4 Normalize(Vector4 vec)
	{
		double num = 1.0 / vec.Length;
		vec.X *= num;
		vec.Y *= num;
		vec.Z *= num;
		vec.W *= num;
		Vector4 result = vec;
		if (true)
		{
		}
		return result;
	}

	public static void Normalize(ref Vector4 vec, out Vector4 result)
	{
		if (true)
		{
		}
		double num = 1.0 / vec.Length;
		result.X = vec.X * num;
		result.Y = vec.Y * num;
		result.Z = vec.Z * num;
		result.W = vec.W * num;
	}

	public static double Dot(Vector4 left, Vector4 right)
	{
		if (true)
		{
		}
		return left.X * right.X + left.Y * right.Y + left.Z * right.Z + left.W * right.W;
	}

	public static void Dot(ref Vector4 left, ref Vector4 right, out double result)
	{
		if (true)
		{
		}
		result = left.X * right.X + left.Y * right.Y + left.Z * right.Z + left.W * right.W;
	}

	public static Vector4 Lerp(Vector4 a, Vector4 b, double blend)
	{
		a.X = blend * (b.X - a.X) + a.X;
		a.Y = blend * (b.Y - a.Y) + a.Y;
		a.Z = blend * (b.Z - a.Z) + a.Z;
		a.W = blend * (b.W - a.W) + a.W;
		Vector4 result = a;
		if (true)
		{
		}
		return result;
	}

	public static void Lerp(ref Vector4 a, ref Vector4 b, double blend, out Vector4 result)
	{
		if (true)
		{
		}
		result.X = blend * (b.X - a.X) + a.X;
		result.Y = blend * (b.Y - a.Y) + a.Y;
		result.Z = blend * (b.Z - a.Z) + a.Z;
		result.W = blend * (b.W - a.W) + a.W;
	}

	public static Vector4 BaryCentric(Vector4 a, Vector4 b, Vector4 c, double u, double v)
	{
		if (true)
		{
		}
		return a + u * (b - a) + v * (c - a);
	}

	public static void BaryCentric(ref Vector4 a, ref Vector4 b, ref Vector4 c, double u, double v, out Vector4 result)
	{
		if (true)
		{
		}
		result = a;
		Vector4 a2 = b;
		Subtract(ref a2, ref a, out a2);
		Multiply(ref a2, u, out a2);
		Add(ref result, ref a2, out result);
		a2 = c;
		Subtract(ref a2, ref a, out a2);
		Multiply(ref a2, v, out a2);
		Add(ref result, ref a2, out result);
	}

	public static Vector4 Transform(Vector4 vec, Matrix4X4 mat)
	{
		if (true)
		{
		}
		Transform(vec, ref mat, out var result);
		return result;
	}

	public static void Transform(Vector4 vec, ref Matrix4X4 mat, out Vector4 result)
	{
		if (true)
		{
		}
		result = new Vector4(vec.X * mat.Row0.X + vec.Y * mat.Row1.X + vec.Z * mat.Row2.X + vec.W * mat.Row3.X, vec.X * mat.Row0.Y + vec.Y * mat.Row1.Y + vec.Z * mat.Row2.Y + vec.W * mat.Row3.Y, vec.X * mat.Row0.Z + vec.Y * mat.Row1.Z + vec.Z * mat.Row2.Z + vec.W * mat.Row3.Z, vec.X * mat.Row0.W + vec.Y * mat.Row1.W + vec.Z * mat.Row2.W + vec.W * mat.Row3.W);
	}

	public static Vector4 Transform(Vector4 vec, Quaternion quat)
	{
		Transform(ref vec, ref quat, out var result);
		Vector4 result2 = result;
		if (true)
		{
		}
		return result2;
	}

	public static void Transform(ref Vector4 vec, ref Quaternion quat, out Vector4 result)
	{
		if (true)
		{
		}
		Quaternion right = new Quaternion(vec.X, vec.Y, vec.Z, vec.W);
		Quaternion.Invert(ref quat, out var result2);
		Quaternion.Multiply(ref quat, ref right, out var result3);
		Quaternion.Multiply(ref result3, ref result2, out right);
		result = new Vector4(right.X, right.Y, right.Z, right.W);
	}

	public static Vector4 operator +(Vector4 left, Vector4 right)
	{
		if (true)
		{
		}
		left.X += right.X;
		left.Y += right.Y;
		left.Z += right.Z;
		left.W += right.W;
		return left;
	}

	public static Vector4 operator -(Vector4 left, Vector4 right)
	{
		left.X -= right.X;
		left.Y -= right.Y;
		left.Z -= right.Z;
		left.W -= right.W;
		Vector4 result = left;
		if (true)
		{
		}
		return result;
	}

	public static Vector4 operator -(Vector4 vec)
	{
		if (true)
		{
		}
		vec.X = 0.0 - vec.X;
		vec.Y = 0.0 - vec.Y;
		vec.Z = 0.0 - vec.Z;
		vec.W = 0.0 - vec.W;
		return vec;
	}

	public static Vector4 operator *(Vector4 vec, double scale)
	{
		vec.X *= scale;
		vec.Y *= scale;
		vec.Z *= scale;
		vec.W *= scale;
		Vector4 result = vec;
		if (true)
		{
		}
		return result;
	}

	public static Vector4 operator *(double scale, Vector4 vec)
	{
		vec.X *= scale;
		vec.Y *= scale;
		vec.Z *= scale;
		vec.W *= scale;
		Vector4 result = vec;
		if (true)
		{
		}
		return result;
	}

	public static Vector4 operator /(Vector4 vec, double scale)
	{
		double num = 1.0 / scale;
		vec.X *= num;
		vec.Y *= num;
		vec.Z *= num;
		vec.W *= num;
		Vector4 result = vec;
		if (true)
		{
		}
		return result;
	}

	public static bool operator ==(Vector4 left, Vector4 right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(Vector4 left, Vector4 right)
	{
		return !left.Equals(right);
	}

	public override string ToString()
	{
		int a_ = 7;
		if (true)
		{
		}
		return string.Format(Vector3FloatEx.b("귕\ue8d7ꟙ\uf0dbﻝ鯟폡駣쫥죧釩\udeeb鏭\udcef틱迳엵藷", a_), X, Y, Z, W);
	}

	public string ToString(string format = "")
	{
		int a_ = 19;
		if (true)
		{
		}
		return X.ToString(format) + Vector3FloatEx.b("컡쓣", a_) + Y.ToString(format) + Vector3FloatEx.b("컡쓣", a_) + Z.ToString(format) + Vector3FloatEx.b("컡쓣", a_) + W.ToString(format);
	}

	public override int GetHashCode()
	{
		if (true)
		{
		}
		return new global::ᜏ<double, double, double, double>(X, Y, Z, W).GetHashCode();
	}

	public static ulong GetLongHashCode(double data, ulong hash = 14695981039346656037uL)
	{
		return ComputeHash(BitConverter.GetBytes(data), hash);
	}

	public static ulong ComputeHash(byte[] bytes, ulong hash = 14695981039346656037uL)
	{
		ulong result = default;
		bool flag = default;
		while (true)
		{
			if (true)
			{
			}
			int num = 0;
			int num2 = 0;
			while (true)
			{
				switch (num2)
				{
				case 1:
					result = hash;
					num2 = 2;
					continue;
				case 0:
				case 4:
					flag = num < bytes.Length;
					num2 = 3;
					continue;
				case 3:
					if (!flag)
					{
						num2 = 1;
						continue;
					}
					hash ^= bytes[num];
					hash *= 1099511628211L;
					num++;
					num2 = 4;
					continue;
				case 2:
					return result;
				}
				break;
			}
		}
	}

	public ulong GetLongHashCode(ulong hash = 14695981039346656037uL)
	{
		if (true)
		{
		}
		hash = GetLongHashCode(X, hash);
		hash = GetLongHashCode(Y, hash);
		hash = GetLongHashCode(Z, hash);
		hash = GetLongHashCode(W, hash);
		return hash;
	}

	public override bool Equals(object obj)
	{
		bool result = default;
		while (true)
		{
			bool flag = !(obj is Vector4);
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 3;
						continue;
					}
					result = Equals((Vector4)obj);
					num = 0;
					continue;
				case 3:
					if (true)
					{
					}
					result = false;
					num = 2;
					continue;
				case 0:
				case 2:
					return result;
				}
				break;
			}
		}
	}

	public bool Equals(Vector4 OtherVector, double ErrorValue)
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
					if (X < OtherVector.X + ErrorValue)
					{
						num = 18;
						continue;
					}
					goto IL_0082;
				case 17:
					num2 = 0;
					goto IL_0180;
				case 4:
					num = 15;
					continue;
				case 15:
					num2 = ((W > OtherVector.W - ErrorValue) ? 1 : 0);
					goto IL_0180;
				case 14:
					num = 10;
					continue;
				case 10:
					if (Y > OtherVector.Y - ErrorValue)
					{
						num = 5;
						continue;
					}
					goto IL_0082;
				case 19:
					result = true;
					num = 3;
					continue;
				case 7:
					num = 12;
					continue;
				case 12:
					if (Y < OtherVector.Y + ErrorValue)
					{
						num = 14;
						continue;
					}
					goto IL_0082;
				case 2:
					num = 20;
					continue;
				case 20:
					num = ((!(W < OtherVector.W + ErrorValue)) ? 13 : 4);
					continue;
				case 5:
					num = 16;
					continue;
				case 16:
					if (Z < OtherVector.Z + ErrorValue)
					{
						num = 1;
						continue;
					}
					goto IL_0082;
				case 9:
					if (!flag)
					{
						result = false;
						num = 0;
					}
					else
					{
						num = 19;
					}
					continue;
				case 13:
					num2 = 0;
					goto IL_0180;
				case 18:
					num = 6;
					continue;
				case 6:
					if (X > OtherVector.X - ErrorValue)
					{
						if (true)
						{
						}
						num = 7;
						continue;
					}
					goto IL_0082;
				case 1:
					num = 11;
					continue;
				case 11:
					if (Z > OtherVector.Z - ErrorValue)
					{
						num = 2;
						continue;
					}
					goto IL_0082;
				case 0:
				case 3:
					{
						return result;
					}
					IL_0082:
					num = 17;
					continue;
					IL_0180:
					flag = (byte)num2 != 0;
					num = 9;
					continue;
				}
				break;
			}
		}
	}

	public bool Equals(Vector4 other)
	{
		bool result = default;
		while (true)
		{
			int num = 1;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 1:
					if (X == other.X)
					{
						num = 3;
						continue;
					}
					goto IL_004d;
				case 0:
					num2 = 0;
					goto IL_009b;
				case 8:
					num = 2;
					continue;
				case 2:
					num2 = ((W == other.W) ? 1 : 0);
					goto IL_009b;
				case 3:
					if (true)
					{
					}
					num = 6;
					continue;
				case 6:
					if (Y == other.Y)
					{
						num = 4;
						continue;
					}
					goto IL_004d;
				case 4:
					num = 7;
					continue;
				case 7:
					if (Z == other.Z)
					{
						num = 8;
						continue;
					}
					goto IL_004d;
				case 5:
					{
						return result;
					}
					IL_009b:
					result = (byte)num2 != 0;
					num = 5;
					continue;
					IL_004d:
					num = 0;
					continue;
				}
				break;
			}
		}
	}

	static Vector4()
	{
		if (true)
		{
		}
		UnitX = new Vector4(1.0, 0.0, 0.0, 0.0);
		UnitY = new Vector4(0.0, 1.0, 0.0, 0.0);
		UnitZ = new Vector4(0.0, 0.0, 1.0, 0.0);
		UnitW = new Vector4(0.0, 0.0, 0.0, 1.0);
		Zero = new Vector4(0.0, 0.0, 0.0, 0.0);
		One = new Vector4(1.0, 1.0, 1.0, 1.0);
		SizeInBytes = Marshal.SizeOf<Vector4>(default);
	}
}
