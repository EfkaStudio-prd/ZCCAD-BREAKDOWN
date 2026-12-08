using System;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;

namespace MatterLib;

[Serializable]
[TypeConverter(typeof(Vector2Converter))]
public struct Vector2 : IEquatable<Vector2>
{
	public static readonly Vector2 PositiveInfinity;

	public static readonly Vector2 NegativeInfinity;

	public double X;

	public double Y;

	public static Vector2 UnitX;

	public static Vector2 UnitY;

	public static Vector2 Zero;

	public static readonly Vector2 One;

	public static readonly int SizeInBytes;

	public double this[int index]
	{
		get
		{
			double result = default;
			while (true)
			{
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 5:
						if (index != 0)
						{
							num = 0;
							continue;
						}
						result = X;
						num = 7;
						continue;
					case 0:
						if (true)
						{
						}
						num = 2;
						continue;
					case 3:
						num = 4;
						continue;
					case 4:
						result = 0.0;
						num = 1;
						continue;
					case 2:
						num = 8;
						continue;
					case 8:
						if (index == 1)
						{
							result = Y;
							num = 6;
						}
						else
						{
							num = 3;
						}
						continue;
					case 1:
					case 6:
					case 7:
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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 5:
						if (index != 0)
						{
							num = 3;
							continue;
						}
						X = value;
						num = 2;
						continue;
					case 3:
						if (true)
						{
						}
						num = 6;
						continue;
					case 7:
						return;
					case 4:
						num = 0;
						continue;
					case 0:
						throw new Exception();
					case 6:
						num = 1;
						continue;
					case 1:
						if (index == 1)
						{
							Y = value;
							num = 7;
						}
						else
						{
							num = 4;
						}
						continue;
					case 2:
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
			double result = Math.Sqrt(X * X + Y * Y);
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
			if (true)
			{
			}
			return X * X + Y * Y;
		}
	}

	public Vector2(double x, double y)
	{
		X = x;
		Y = y;
	}

	public Vector2(Vector3 vector)
	{
		X = vector.X;
		Y = vector.Y;
	}

	public Vector2(Vector3Float vector)
	{
		X = vector.X;
		Y = vector.Y;
	}

	public ulong GetLongHashCode(ulong hash = 14695981039346656037uL)
	{
		hash = Vector4.GetLongHashCode(X, hash);
		hash = Vector4.GetLongHashCode(Y, hash);
		ulong result = hash;
		if (true)
		{
		}
		return result;
	}

	public double GetDeltaAngle(Vector2 startPosition, Vector2 endPosition)
	{
		double num4 = default;
		double result = default;
		while (true)
		{
			startPosition -= this;
			double num = Math.Atan2(startPosition.Y, startPosition.X);
			int num2 = 0;
			while (true)
			{
				double num5;
				double num3;
				switch (num2)
				{
				case 0:
					num2 = ((num < 0.0) ? 1 : 3);
					continue;
				case 3:
					num2 = 2;
					continue;
				case 2:
					num5 = num;
					goto IL_008b;
				case 1:
					num5 = num + 6.2831854820251465;
					goto IL_008b;
				case 8:
					num2 = ((num4 < 0.0) ? 6 : 4);
					continue;
				case 4:
					num2 = 7;
					continue;
				case 7:
					num3 = num4;
					goto IL_00de;
				case 5:
					if (true)
					{
					}
					return result;
				case 6:
					{
						num3 = num4 + 6.2831854820251465;
						goto IL_00de;
					}
					IL_008b:
					num = num5;
					endPosition -= this;
					num4 = Math.Atan2(endPosition.Y, endPosition.X);
					num2 = 8;
					continue;
					IL_00de:
					num4 = num3;
					result = num4 - num;
					num2 = 5;
					continue;
				}
				break;
			}
		}
	}

	public double Distance(Vector2 p)
	{
		if (true)
		{
		}
		return (this - p).Length;
	}

	public void Rotate(double radians)
	{
		this = Rotate(this, radians);
	}

	public Vector2 GetRotated(double radians)
	{
		return Rotate(this, radians);
	}

	public double GetAngle()
	{
		return Math.Atan2(Y, X);
	}

	public double GetAngle0To2PI()
	{
		return MathHelper.Range0ToTau(GetAngle());
	}

	public Vector2 GetPerpendicularRight()
	{
		Vector2 result = new Vector2(Y, 0.0 - X);
		if (true)
		{
		}
		return result;
	}

	public Vector2 GetPerpendicularLeft()
	{
		if (true)
		{
		}
		return new Vector2(0.0 - Y, X);
	}

	public Vector2 GetNormal()
	{
		Vector2 vector = this;
		vector.Normalize();
		Vector2 result = vector;
		if (true)
		{
		}
		return result;
	}

	public void Normalize()
	{
		if (true)
		{
		}
		double num = 1.0 / Length;
		X *= num;
		Y *= num;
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
						num = 10;
						continue;
					}
					goto IL_00b6;
				case 7:
					num = 6;
					continue;
				case 6:
					if (!double.IsNaN(Y))
					{
						if (true)
						{
						}
						num = 4;
						continue;
					}
					goto IL_00b6;
				case 4:
					num = 5;
					continue;
				case 5:
					num2 = (double.IsInfinity(Y) ? 1 : 0);
					goto IL_00ec;
				case 11:
					result = false;
					num = 3;
					continue;
				case 8:
					num2 = 1;
					goto IL_00ec;
				case 10:
					num = 0;
					continue;
				case 0:
					if (!double.IsInfinity(X))
					{
						num = 7;
						continue;
					}
					goto IL_00b6;
				case 2:
					if (!flag)
					{
						result = true;
						num = 9;
					}
					else
					{
						num = 11;
					}
					continue;
				case 3:
				case 9:
					{
						return result;
					}
					IL_00b6:
					num = 8;
					continue;
					IL_00ec:
					flag = (byte)num2 != 0;
					num = 2;
					continue;
				}
				break;
			}
		}
	}

	public static Vector2 Add(Vector2 a, Vector2 b)
	{
		if (true)
		{
		}
		Add(ref a, ref b, out a);
		return a;
	}

	public static void Add(ref Vector2 a, ref Vector2 b, out Vector2 result)
	{
		if (true)
		{
		}
		result = new Vector2(a.X + b.X, a.Y + b.Y);
	}

	public static Vector2 Subtract(Vector2 a, Vector2 b)
	{
		if (true)
		{
		}
		Subtract(ref a, ref b, out a);
		return a;
	}

	public static void Subtract(ref Vector2 a, ref Vector2 b, out Vector2 result)
	{
		if (true)
		{
		}
		result = new Vector2(a.X - b.X, a.Y - b.Y);
	}

	public static Vector2 Multiply(Vector2 vector, double scale)
	{
		Multiply(ref vector, scale, out vector);
		Vector2 result = vector;
		if (true)
		{
		}
		return result;
	}

	public static void Multiply(ref Vector2 vector, double scale, out Vector2 result)
	{
		if (true)
		{
		}
		result = new Vector2(vector.X * scale, vector.Y * scale);
	}

	public static Vector2 Multiply(Vector2 vector, Vector2 scale)
	{
		Multiply(ref vector, ref scale, out vector);
		Vector2 result = vector;
		if (true)
		{
		}
		return result;
	}

	public static void Multiply(ref Vector2 vector, ref Vector2 scale, out Vector2 result)
	{
		if (true)
		{
		}
		result = new Vector2(vector.X * scale.X, vector.Y * scale.Y);
	}

	public static Vector2 Divide(Vector2 vector, double scale)
	{
		Divide(ref vector, scale, out vector);
		Vector2 result = vector;
		if (true)
		{
		}
		return result;
	}

	public static void Divide(ref Vector2 vector, double scale, out Vector2 result)
	{
		Multiply(ref vector, 1.0 / scale, out result);
	}

	public static Vector2 Divide(Vector2 vector, Vector2 scale)
	{
		Divide(ref vector, ref scale, out vector);
		Vector2 result = vector;
		if (true)
		{
		}
		return result;
	}

	public static void Divide(ref Vector2 vector, ref Vector2 scale, out Vector2 result)
	{
		if (true)
		{
		}
		result = new Vector2(vector.X / scale.X, vector.Y / scale.Y);
	}

	public static Vector2 Min(Vector2 a, Vector2 b)
	{
		Vector2 result = default;
		while (true)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					a.X = ((a.X < b.X) ? a.X : b.X);
					num = 2;
					continue;
				case 2:
					a.Y = ((a.Y < b.Y) ? a.Y : b.Y);
					result = a;
					if (true)
					{
					}
					num = 0;
					continue;
				case 0:
					return result;
				}
				break;
			}
		}
	}

	public static Vector2 Parse(string s)
	{
		switch (0)
		{
		}
		double[] array = default;
		int num2 = default;
		bool flag = default;
		Vector2 result = default;
		while (true)
		{
			Vector2 zero = Zero;
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 4:
					array = s.Split(',').Select((string A_0) =>
					{
						double result3 = default;
						while (true)
						{
							double result2 = 0.0;
							bool flag2 = double.TryParse(A_0, out result2);
							if (true)
							{
							}
							int num3 = 3;
							while (true)
							{
								switch (num3)
								{
								case 3:
									if (flag2)
									{
										num3 = 1;
									}
									else
									{
										result3 = 0.0;
										num3 = 0;
									}
									continue;
								case 1:
									result3 = double.Parse(A_0);
									num3 = 2;
									continue;
								case 0:
								case 2:
									return result3;
								}
								break;
							}
						}
					}).ToArray();
					num2 = 0;
					num = 5;
					continue;
				case 1:
				case 5:
					flag = num2 < Math.Min(2, array.Length);
					num = 0;
					continue;
				case 0:
					if (!flag)
					{
						num = 3;
						continue;
					}
					zero[num2] = array[num2];
					num2++;
					num = 1;
					continue;
				case 3:
					result = zero;
					num = 2;
					continue;
				case 2:
					if (true)
					{
					}
					return result;
				}
				break;
			}
		}
	}

	public static void Min(ref Vector2 a, ref Vector2 b, out Vector2 result)
	{
		if (true)
		{
		}
		result.X = ((a.X < b.X) ? a.X : b.X);
		result.Y = ((a.Y < b.Y) ? a.Y : b.Y);
	}

	public static Vector2 Max(Vector2 a, Vector2 b)
	{
		Vector2 result = default;
		while (true)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (true)
					{
					}
					a.X = ((a.X > b.X) ? a.X : b.X);
					num = 0;
					continue;
				case 0:
					a.Y = ((a.Y > b.Y) ? a.Y : b.Y);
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

	public static void Max(ref Vector2 a, ref Vector2 b, out Vector2 result)
	{
		if (true)
		{
		}
		result.X = ((a.X > b.X) ? a.X : b.X);
		result.Y = ((a.Y > b.Y) ? a.Y : b.Y);
	}

	public static Vector2 Clamp(Vector2 vec, Vector2 min, Vector2 max)
	{
		Vector2 result = default;
		while (true)
		{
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
					result = vec;
					if (true)
					{
					}
					num = 1;
					continue;
				}
				case 1:
					return result;
				}
				break;
			}
		}
	}

	public static void Clamp(ref Vector2 vec, ref Vector2 min, ref Vector2 max, out Vector2 result)
	{
		if (true)
		{
		}
		ref double x = ref result.X;
		double num;
		if (vec.X < min.X)
		{
			num = min.X;
		}
		else
		{
			num = ((vec.X > max.X) ? max.X : vec.X);
		}
		x = num;
		ref double y = ref result.Y;
		double num2;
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

	public static Vector2 Normalize(Vector2 vec)
	{
		if (true)
		{
		}
		double num = 1.0 / vec.Length;
		vec.X *= num;
		vec.Y *= num;
		return vec;
	}

	public static void Normalize(ref Vector2 vec, out Vector2 result)
	{
		if (true)
		{
		}
		double num = 1.0 / vec.Length;
		result.X = vec.X * num;
		result.Y = vec.Y * num;
	}

	public static double DistancePointToLine(Vector2 point, Vector2 lineStart, Vector2 lineEnd)
	{
		switch (0)
		{
		}
		double num2 = default;
		bool flag3 = default;
		double length = default;
		Vector2 normal = default;
		Vector2 b = default;
		bool flag2 = default;
		double result = default;
		bool flag4 = default;
		bool flag = default;
		while (true)
		{
			int num = 8;
			while (true)
			{
				int num4;
				int num3;
				switch (num)
				{
				case 8:
					num = ((point == lineStart) ? 10 : 12);
					continue;
				case 12:
					num = 16;
					continue;
				case 16:
					num4 = ((point == lineEnd) ? 1 : 0);
					goto IL_0199;
				case 5:
					num = ((!(num2 >= 0.0)) ? 1 : 0);
					continue;
				case 9:
					if (!flag3)
					{
						Vector2 vector = lineEnd - lineStart;
						length = vector.Length;
						normal = vector.GetNormal();
						b = point - lineStart;
						num2 = normal.Dot(b);
						num = 5;
					}
					else
					{
						num = 18;
					}
					continue;
				case 19:
					if (flag2)
					{
						num = 20;
						continue;
					}
					result = (point - lineEnd).Length;
					num = 7;
					continue;
				case 18:
					result = (point - lineStart).Length;
					num = 17;
					continue;
				case 20:
					result = b.Length;
					num = 14;
					continue;
				case 3:
					if (!flag4)
					{
						if (true)
						{
						}
						flag3 = lineStart == lineEnd;
						num = 9;
					}
					else
					{
						num = 2;
					}
					continue;
				case 10:
					num4 = 1;
					goto IL_0199;
				case 0:
					num = 4;
					continue;
				case 4:
					num3 = ((num2 <= length) ? 1 : 0);
					goto IL_025b;
				case 2:
					result = 0.0;
					num = 13;
					continue;
				case 6:
				{
					double value = normal.GetPerpendicularLeft().Dot(b);
					result = Math.Abs(value);
					num = 11;
					continue;
				}
				case 1:
					num3 = 0;
					goto IL_025b;
				case 15:
					if (!flag)
					{
						flag2 = num2 < 0.0;
						num = 19;
					}
					else
					{
						num = 6;
					}
					continue;
				case 7:
				case 11:
				case 13:
				case 14:
				case 17:
					{
						return result;
					}
					IL_025b:
					flag = (byte)num3 != 0;
					num = 15;
					continue;
					IL_0199:
					flag4 = (byte)num4 != 0;
					num = 3;
					continue;
				}
				break;
			}
		}
	}

	public static double Dot(Vector2 left, Vector2 right)
	{
		double result = left.X * right.X + left.Y * right.Y;
		if (true)
		{
		}
		return result;
	}

	public double Dot(Vector2 b)
	{
		double result = X * b.X + Y * b.Y;
		if (true)
		{
		}
		return result;
	}

	public static void Dot(ref Vector2 left, ref Vector2 right, out double result)
	{
		if (true)
		{
		}
		result = left.X * right.X + left.Y * right.Y;
	}

	public static double Cross(Vector2 left, Vector2 right)
	{
		if (true)
		{
		}
		return left.X * right.Y - left.Y * right.X;
	}

	public double Cross(Vector2 right)
	{
		if (true)
		{
		}
		return X * right.Y - Y * right.X;
	}

	public static Vector2 Rotate(Vector2 toRotate, double radians)
	{
		if (true)
		{
		}
		Rotate(ref toRotate, radians, out var output);
		return output;
	}

	public static void Rotate(ref Vector2 input, double radians, out Vector2 output)
	{
		if (true)
		{
		}
		double num = Math.Cos(radians);
		double num2 = Math.Sin(radians);
		output.X = input.X * num - input.Y * num2;
		output.Y = input.Y * num + input.X * num2;
	}

	public static Vector2 Lerp(Vector2 a, Vector2 b, double blend)
	{
		if (true)
		{
		}
		a.X = blend * (b.X - a.X) + a.X;
		a.Y = blend * (b.Y - a.Y) + a.Y;
		return a;
	}

	public static void Lerp(ref Vector2 a, ref Vector2 b, double blend, out Vector2 result)
	{
		if (true)
		{
		}
		result.X = blend * (b.X - a.X) + a.X;
		result.Y = blend * (b.Y - a.Y) + a.Y;
	}

	public static Vector2 BaryCentric(Vector2 a, Vector2 b, Vector2 c, double u, double v)
	{
		Vector2 result = a + u * (b - a) + v * (c - a);
		if (true)
		{
		}
		return result;
	}

	public static void BaryCentric(ref Vector2 a, ref Vector2 b, ref Vector2 c, double u, double v, out Vector2 result)
	{
		if (true)
		{
		}
		result = a;
		Vector2 a2 = b;
		Subtract(ref a2, ref a, out a2);
		Multiply(ref a2, u, out a2);
		Add(ref result, ref a2, out result);
		a2 = c;
		Subtract(ref a2, ref a, out a2);
		Multiply(ref a2, v, out a2);
		Add(ref result, ref a2, out result);
	}

	public static Vector2 Transform(Vector2 vec, Quaternion quat)
	{
		if (true)
		{
		}
		Transform(ref vec, ref quat, out var result);
		return result;
	}

	public static void Transform(ref Vector2 vec, ref Quaternion quat, out Vector2 result)
	{
		if (true)
		{
		}
		Quaternion right = new Quaternion(vec.X, vec.Y, 0.0, 0.0);
		Quaternion.Invert(ref quat, out var result2);
		Quaternion.Multiply(ref quat, ref right, out var result3);
		Quaternion.Multiply(ref result3, ref result2, out right);
		result = new Vector2(right.X, right.Y);
	}

	public static Vector2 ComponentMin(Vector2 a, Vector2 b)
	{
		Vector2 result = default;
		while (true)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					a.X = ((a.X < b.X) ? a.X : b.X);
					if (true)
					{
					}
					num = 0;
					continue;
				case 0:
					a.Y = ((a.Y < b.Y) ? a.Y : b.Y);
					result = a;
					num = 1;
					continue;
				case 1:
					return result;
				}
				break;
			}
		}
	}

	public static void ComponentMin(ref Vector2 a, ref Vector2 b, out Vector2 result)
	{
		if (true)
		{
		}
		result.X = ((a.X < b.X) ? a.X : b.X);
		result.Y = ((a.Y < b.Y) ? a.Y : b.Y);
	}

	public static Vector2 ComponentMax(Vector2 a, Vector2 b)
	{
		Vector2 result = default;
		while (true)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					a.X = ((a.X > b.X) ? a.X : b.X);
					if (true)
					{
					}
					num = 0;
					continue;
				case 0:
					a.Y = ((a.Y > b.Y) ? a.Y : b.Y);
					result = a;
					num = 1;
					continue;
				case 1:
					return result;
				}
				break;
			}
		}
	}

	public static void ComponentMax(ref Vector2 a, ref Vector2 b, out Vector2 result)
	{
		if (true)
		{
		}
		result.X = ((a.X > b.X) ? a.X : b.X);
		result.Y = ((a.Y > b.Y) ? a.Y : b.Y);
	}

	public static Vector2 operator +(Vector2 left, Vector2 right)
	{
		left.X += right.X;
		left.Y += right.Y;
		Vector2 result = left;
		if (true)
		{
		}
		return result;
	}

	public static Vector2 operator -(Vector2 left, Vector2 right)
	{
		left.X -= right.X;
		left.Y -= right.Y;
		Vector2 result = left;
		if (true)
		{
		}
		return result;
	}

	public static Vector2 operator -(Vector2 vec)
	{
		if (true)
		{
		}
		vec.X = 0.0 - vec.X;
		vec.Y = 0.0 - vec.Y;
		return vec;
	}

	public static Vector2 operator *(Vector2 vec, double f)
	{
		vec.X *= f;
		vec.Y *= f;
		Vector2 result = vec;
		if (true)
		{
		}
		return result;
	}

	public static Vector2 operator *(double f, Vector2 vec)
	{
		vec.X *= f;
		vec.Y *= f;
		Vector2 result = vec;
		if (true)
		{
		}
		return result;
	}

	public static Vector2 operator /(Vector2 vec, double f)
	{
		if (true)
		{
		}
		double num = 1.0 / f;
		vec.X *= num;
		vec.Y *= num;
		return vec;
	}

	public static Vector2 operator /(double f, Vector2 vec)
	{
		if (true)
		{
		}
		vec.X = f / vec.X;
		vec.Y = f / vec.Y;
		return vec;
	}

	public static bool operator ==(Vector2 left, Vector2 right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(Vector2 left, Vector2 right)
	{
		return !left.Equals(right);
	}

	public override string ToString()
	{
		int a_ = 14;
		if (true)
		{
		}
		return string.Format(Vector3FloatEx.b("\uf5dcꓞ퇠黢짤쟦鋨\udaea郬웮", a_), X, Y);
	}

	public override int GetHashCode()
	{
		int hashCode = new global::ᜧ<double, double>(X, Y).GetHashCode();
		if (true)
		{
		}
		return hashCode;
	}

	public override bool Equals(object obj)
	{
		bool result = default;
		while (true)
		{
			bool flag = !(obj is Vector2);
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (flag)
					{
						num = 2;
						continue;
					}
					result = Equals((Vector2)obj);
					num = 0;
					continue;
				case 2:
					result = false;
					if (true)
					{
					}
					num = 1;
					continue;
				case 0:
				case 1:
					return result;
				}
				break;
			}
		}
	}

	public bool Equals(Vector2 other)
	{
		if (true)
		{
		}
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
					num = ((X != other.X) ? 3 : 4);
					continue;
				case 4:
					num = 2;
					continue;
				case 2:
					num2 = ((Y == other.Y) ? 1 : 0);
					goto IL_0068;
				case 3:
					num2 = 0;
					goto IL_0068;
				case 0:
					{
						return result;
					}
					IL_0068:
					result = (byte)num2 != 0;
					num = 0;
					continue;
				}
				break;
			}
		}
	}

	public bool Equals(Vector2 other, double errorRange)
	{
		bool result = default;
		bool flag = default;
		while (true)
		{
			int num = 9;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 9:
					if (X < other.X + errorRange)
					{
						num = 12;
						continue;
					}
					goto IL_012b;
				case 4:
					result = true;
					num = 1;
					continue;
				case 10:
					num2 = 0;
					goto IL_0109;
				case 12:
					num = 6;
					continue;
				case 6:
					if (X > other.X - errorRange)
					{
						num = 8;
						continue;
					}
					goto IL_012b;
				case 8:
					if (true)
					{
					}
					num = 5;
					continue;
				case 5:
					num = ((!(Y < other.Y + errorRange)) ? 10 : 0);
					continue;
				case 0:
					num = 11;
					continue;
				case 11:
					num2 = ((Y > other.Y - errorRange) ? 1 : 0);
					goto IL_0109;
				case 2:
					if (!flag)
					{
						result = false;
						num = 7;
					}
					else
					{
						num = 4;
					}
					continue;
				case 3:
					num2 = 0;
					goto IL_0109;
				case 1:
				case 7:
					{
						return result;
					}
					IL_0109:
					flag = (byte)num2 != 0;
					num = 2;
					continue;
					IL_012b:
					num = 3;
					continue;
				}
				break;
			}
		}
	}

	static Vector2()
	{
		if (true)
		{
		}
		PositiveInfinity = new Vector2(double.PositiveInfinity, double.PositiveInfinity);
		NegativeInfinity = new Vector2(double.NegativeInfinity, double.NegativeInfinity);
		UnitX = new Vector2(1.0, 0.0);
		UnitY = new Vector2(0.0, 1.0);
		Zero = new Vector2(0.0, 0.0);
		One = new Vector2(1.0, 1.0);
		SizeInBytes = Marshal.SizeOf<Vector2>(default);
	}
}
