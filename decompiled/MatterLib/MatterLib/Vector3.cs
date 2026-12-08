using System;
using System.Linq;
using System.Runtime.InteropServices;
using Newtonsoft.Json;

namespace MatterLib;

[Serializable]
[JsonObject]
public struct Vector3 : IEquatable<Vector3>
{
	public double X;

	public double Y;

	public double Z;

	public static readonly Vector3 UnitX;

	public static readonly Vector3 UnitY;

	public static readonly Vector3 UnitZ;

	public static readonly Vector3 Zero;

	public static readonly Vector3 One;

	public static readonly Vector3 PositiveInfinity;

	public static readonly Vector3 NegativeInfinity;

	public static readonly int SizeInBytes;

	public double this[int index]
	{
		get
		{
			double result = default;
			while (true)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 1:
						switch (index)
						{
						case 2:
							result = Z;
							num = 4;
							continue;
						case 1:
							result = Y;
							num = 5;
							continue;
						case 0:
							result = X;
							num = 0;
							continue;
						}
						if (true)
						{
						}
						num = 6;
						continue;
					case 6:
						num = 2;
						continue;
					case 2:
						result = 0.0;
						num = 3;
						continue;
					case 0:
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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 5:
						switch (index)
						{
						case 2:
							Z = value;
							num = 0;
							continue;
						case 1:
							Y = value;
							num = 2;
							continue;
						case 0:
							X = value;
							num = 1;
							continue;
						}
						if (true)
						{
						}
						num = 3;
						continue;
					case 0:
						return;
					case 2:
						return;
					case 3:
						num = 4;
						continue;
					case 4:
						throw new Exception();
					case 1:
						return;
					}
					break;
				}
			}
		}
	}

	[JsonIgnore]
	public double Length
	{
		get
		{
			double result = Math.Sqrt(X * X + Y * Y + Z * Z);
			if (true)
			{
			}
			return result;
		}
	}

	[JsonIgnore]
	public double LengthSquared
	{
		get
		{
			if (true)
			{
			}
			return X * X + Y * Y + Z * Z;
		}
	}

	[JsonIgnore]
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

	public Vector3(double x, double y, double z)
	{
		X = x;
		Y = y;
		Z = z;
	}

	public Vector3(Vector2 v, double z = 0.0)
	{
		X = v.X;
		Y = v.Y;
		Z = z;
	}

	public Vector3(Vector3 v)
	{
		X = v.X;
		Y = v.Y;
		Z = v.Z;
	}

	public Vector3(Vector3Float v)
	{
		X = v.X;
		Y = v.Y;
		Z = v.Z;
	}

	public Vector3(double[] doubleArray)
	{
		X = doubleArray[0];
		Y = doubleArray[1];
		Z = doubleArray[2];
	}

	public Vector3(Vector4 v)
	{
		X = v.X;
		Y = v.Y;
		Z = v.Z;
	}

	public void Set(double x, double y, double z)
	{
		if (true)
		{
		}
		X = x;
		Y = y;
		Z = z;
	}

	public double DistanceToSegment(Vector3 start, Vector3 end)
	{
		switch (0)
		{
		}
		bool flag2 = default;
		double result = default;
		bool flag = default;
		while (true)
		{
			Vector3 vector = end - start;
			double length = vector.Length;
			Vector3 normal = vector.GetNormal();
			Vector3 vector2 = this - start;
			double num = normal.Dot(vector2);
			int num2 = 7;
			while (true)
			{
				int num4;
				switch (num2)
				{
				case 7:
					num2 = ((!(num >= 0.0)) ? 10 : 2);
					continue;
				case 4:
					if (flag2)
					{
						num2 = 0;
						continue;
					}
					result = (this - end).Length;
					num2 = 1;
					continue;
				case 8:
				{
					Vector3 perpendicular = normal.GetPerpendicular(new Vector3(0.0, 0.0, 1.0));
					double num3 = Math.Abs(vector2.Dot(perpendicular));
					result = num3;
					num2 = 5;
					continue;
				}
				case 10:
					num4 = 0;
					goto IL_0181;
				case 2:
					if (true)
					{
					}
					num2 = 3;
					continue;
				case 3:
					num4 = ((num < length) ? 1 : 0);
					goto IL_0181;
				case 0:
					result = vector2.Length;
					num2 = 6;
					continue;
				case 9:
					if (!flag)
					{
						flag2 = num < 0.0;
						num2 = 4;
					}
					else
					{
						num2 = 8;
					}
					continue;
				case 1:
				case 5:
				case 6:
					{
						return result;
					}
					IL_0181:
					flag = (byte)num4 != 0;
					num2 = 9;
					continue;
				}
				break;
			}
		}
	}

	public Vector3 GetNormal()
	{
		if (true)
		{
		}
		Vector3 result = this;
		result.Normalize();
		return result;
	}

	public void Normalize()
	{
		while (true)
		{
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
					if (true)
					{
					}
					double num2 = 1.0 / Length;
					X *= num2;
					Y *= num2;
					Z *= num2;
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

	public bool IsValid()
	{
		bool result = default;
		bool flag = default;
		while (true)
		{
			int num = 2;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 2:
					if (!double.IsNaN(X))
					{
						num = 14;
						continue;
					}
					goto IL_016c;
				case 6:
					result = false;
					num = 8;
					continue;
				case 8:
					if (1 == 0)
					{
					}
					goto case 7;
				case 9:
					num = 15;
					continue;
				case 15:
					if (!double.IsNaN(Z))
					{
						num = 0;
						continue;
					}
					goto IL_016c;
				case 14:
					num = 3;
					continue;
				case 3:
					if (!double.IsInfinity(X))
					{
						num = 11;
						continue;
					}
					goto IL_016c;
				case 11:
					num = 13;
					continue;
				case 13:
					if (!double.IsNaN(Y))
					{
						num = 1;
						continue;
					}
					goto IL_016c;
				case 1:
					num = 12;
					continue;
				case 12:
					if (!double.IsInfinity(Y))
					{
						num = 9;
						continue;
					}
					goto IL_016c;
				case 0:
					num = 4;
					continue;
				case 4:
					num2 = (double.IsInfinity(Z) ? 1 : 0);
					goto IL_014a;
				case 5:
					if (!flag)
					{
						result = true;
						num = 7;
					}
					else
					{
						num = 6;
					}
					continue;
				case 10:
					num2 = 1;
					goto IL_014a;
				case 7:
					{
						return result;
					}
					IL_014a:
					flag = (byte)num2 != 0;
					num = 5;
					continue;
					IL_016c:
					num = 10;
					continue;
				}
				break;
			}
		}
	}

	public double[] ToArray()
	{
		double[] result = new double[3] { X, Y, Z };
		if (true)
		{
		}
		return result;
	}

	public static Vector3 Add(Vector3 a, Vector3 b)
	{
		if (true)
		{
		}
		Add(ref a, ref b, out a);
		return a;
	}

	public static void Add(ref Vector3 a, ref Vector3 b, out Vector3 result)
	{
		if (true)
		{
		}
		result = new Vector3(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
	}

	public static Vector3 Subtract(Vector3 a, Vector3 b)
	{
		if (true)
		{
		}
		Subtract(ref a, ref b, out a);
		return a;
	}

	public static void Subtract(ref Vector3 a, ref Vector3 b, out Vector3 result)
	{
		if (true)
		{
		}
		result = new Vector3(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
	}

	public static Vector3 Multiply(Vector3 vector, double scale)
	{
		if (true)
		{
		}
		Multiply(ref vector, scale, out vector);
		return vector;
	}

	public static void Multiply(ref Vector3 vector, double scale, out Vector3 result)
	{
		if (true)
		{
		}
		result = new Vector3(vector.X * scale, vector.Y * scale, vector.Z * scale);
	}

	public static Vector3 Multiply(Vector3 vector, Vector3 scale)
	{
		Multiply(ref vector, ref scale, out vector);
		Vector3 result = vector;
		if (true)
		{
		}
		return result;
	}

	public static void Multiply(ref Vector3 vector, ref Vector3 scale, out Vector3 result)
	{
		if (true)
		{
		}
		result = new Vector3(vector.X * scale.X, vector.Y * scale.Y, vector.Z * scale.Z);
	}

	public static Vector3 Divide(Vector3 vector, double scale)
	{
		Divide(ref vector, scale, out vector);
		Vector3 result = vector;
		if (true)
		{
		}
		return result;
	}

	public static void Divide(ref Vector3 vector, double scale, out Vector3 result)
	{
		Multiply(ref vector, 1.0 / scale, out result);
	}

	public static Vector3 Divide(Vector3 vector, Vector3 scale)
	{
		if (true)
		{
		}
		Divide(ref vector, ref scale, out vector);
		return vector;
	}

	public static void Divide(ref Vector3 vector, ref Vector3 scale, out Vector3 result)
	{
		if (true)
		{
		}
		result = new Vector3(vector.X / scale.X, vector.Y / scale.Y, vector.Z / scale.Z);
	}

	public static Vector3 ComponentMin(Vector3 a, Vector3 b)
	{
		Vector3 result = default;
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
					num = 3;
					continue;
				case 3:
					a.Z = ((a.Z < b.Z) ? a.Z : b.Z);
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

	public static Vector3 Parse(string s)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			double[] array = default;
			int num2 = default;
			bool flag = default;
			Vector3 result = default;
			while (true)
			{
				Vector3 zero = Zero;
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 3:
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
						flag = num2 < Math.Min(3, array.Length);
						num = 1;
						continue;
					case 1:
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
		}
	}

	public static void ComponentMin(ref Vector3 a, ref Vector3 b, out Vector3 result)
	{
		while (true)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					result.X = ((a.X < b.X) ? a.X : b.X);
					num = 2;
					continue;
				case 2:
					result.Y = ((a.Y < b.Y) ? a.Y : b.Y);
					num = 0;
					continue;
				case 0:
					if (true)
					{
					}
					result.Z = ((a.Z < b.Z) ? a.Z : b.Z);
					return;
				}
				break;
			}
		}
	}

	public static Vector3 ComponentMax(Vector3 a, Vector3 b)
	{
		Vector3 result = default;
		while (true)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					a.X = ((a.X > b.X) ? a.X : b.X);
					num = 0;
					continue;
				case 0:
					a.Y = ((a.Y > b.Y) ? a.Y : b.Y);
					num = 1;
					continue;
				case 1:
					a.Z = ((a.Z > b.Z) ? a.Z : b.Z);
					result = a;
					num = 3;
					continue;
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

	public static Vector3 ComponentMax(Vector3 a, double b)
	{
		Vector3 result = default;
		while (true)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					a.X = ((a.X > b) ? a.X : b);
					num = 3;
					continue;
				case 3:
					a.Y = ((a.Y > b) ? a.Y : b);
					num = 0;
					continue;
				case 0:
					a.Z = ((a.Z > b) ? a.Z : b);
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

	public static void ComponentMax(ref Vector3 a, ref Vector3 b, out Vector3 result)
	{
		while (true)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					result.X = ((a.X > b.X) ? a.X : b.X);
					if (true)
					{
					}
					num = 0;
					continue;
				case 0:
					result.Y = ((a.Y > b.Y) ? a.Y : b.Y);
					num = 1;
					continue;
				case 1:
					result.Z = ((a.Z > b.Z) ? a.Z : b.Z);
					return;
				}
				break;
			}
		}
	}

	public static Vector3 Min(Vector3 left, Vector3 right)
	{
		Vector3 result = default;
		while (true)
		{
			int num = 0;
			while (true)
			{
				Vector3 vector;
				switch (num)
				{
				case 0:
					num = ((left.LengthSquared < right.LengthSquared) ? 4 : 2);
					continue;
				case 2:
					num = 1;
					continue;
				case 1:
					vector = right;
					goto IL_005d;
				case 4:
					if (true)
					{
					}
					vector = left;
					goto IL_005d;
				case 3:
					{
						return result;
					}
					IL_005d:
					result = vector;
					num = 3;
					continue;
				}
				break;
			}
		}
	}

	public static Vector3 Max(Vector3 left, Vector3 right)
	{
		Vector3 result = default;
		while (true)
		{
			int num = 2;
			while (true)
			{
				Vector3 vector;
				switch (num)
				{
				case 2:
					num = ((!(left.LengthSquared >= right.LengthSquared)) ? 4 : 0);
					continue;
				case 4:
					num = 1;
					continue;
				case 1:
					vector = right;
					goto IL_0055;
				case 0:
					vector = left;
					goto IL_0055;
				case 3:
					{
						return result;
					}
					IL_0055:
					result = vector;
					if (true)
					{
					}
					num = 3;
					continue;
				}
				break;
			}
		}
	}

	public static Vector3 Clamp(Vector3 vec, Vector3 min, Vector3 max)
	{
		Vector3 result = default;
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
					if (true)
					{
					}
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
					if (vec.Z < min.Z)
					{
						z = min.Z;
					}
					else
					{
						z = ((vec.Z > max.Z) ? max.Z : vec.Z);
					}
					vec.Z = z;
					result = vec;
					num = 3;
					continue;
				}
				case 3:
					return result;
				}
				break;
			}
		}
	}

	public static void Clamp(ref Vector3 vec, ref Vector3 min, ref Vector3 max, out Vector3 result)
	{
		while (true)
		{
			int num = 0;
			while (true)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
				{
					ref double x = ref result.X;
					double num3;
					if (vec.X < min.X)
					{
						num3 = min.X;
					}
					else
					{
						num3 = ((vec.X > max.X) ? max.X : vec.X);
					}
					x = num3;
					num = 1;
					continue;
				}
				case 1:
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
					num = 2;
					continue;
				}
				case 2:
				{
					ref double z = ref result.Z;
					double num2;
					if (vec.Z < min.Z)
					{
						num2 = min.Z;
					}
					else
					{
						num2 = ((vec.Z > max.Z) ? max.Z : vec.Z);
					}
					z = num2;
					return;
				}
				}
				break;
			}
		}
	}

	public static Vector3 Normalize(Vector3 vec)
	{
		double num = 1.0 / vec.Length;
		vec.X *= num;
		vec.Y *= num;
		vec.Z *= num;
		Vector3 result = vec;
		if (true)
		{
		}
		return result;
	}

	public static void Normalize(ref Vector3 vec, out Vector3 result)
	{
		if (true)
		{
		}
		double num = 1.0 / vec.Length;
		result.X = vec.X * num;
		result.Y = vec.Y * num;
		result.Z = vec.Z * num;
	}

	public static bool Collinear(Vector3 a, Vector3 b, Vector3 c, double epsilon = 1E-06)
	{
		bool result = Math.Abs((b - a).Cross(c - a).Length) < epsilon;
		if (true)
		{
		}
		return result;
	}

	public static Vector3 Abs(Vector3 a)
	{
		Vector3 result = new Vector3(Math.Abs(a.X), Math.Abs(a.Y), Math.Abs(a.Z));
		if (true)
		{
		}
		return result;
	}

	public Vector3 GetPerpendicular()
	{
		switch (0)
		{
		}
		bool flag3 = default;
		Vector3 result = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = X != 0.0;
			int num = 9;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (true)
					{
					}
					if (flag)
					{
						num = 4;
						continue;
					}
					flag3 = Y != 0.0;
					num = 8;
					continue;
				case 5:
					result = new Vector3(1.0, 1.0, (0.0 - (X + Y)) / Z);
					num = 0;
					continue;
				case 3:
					result = new Vector3(1.0, (0.0 - (X + Z)) / Y, 1.0);
					num = 1;
					continue;
				case 4:
					result = new Vector3((0.0 - (Y + Z)) / X, 1.0, 1.0);
					num = 6;
					continue;
				case 8:
					if (flag3)
					{
						num = 3;
						continue;
					}
					flag2 = Z != 0.0;
					num = 7;
					continue;
				case 7:
					if (!flag2)
					{
						result = default;
						num = 2;
					}
					else
					{
						num = 5;
					}
					continue;
				case 0:
				case 1:
				case 2:
				case 6:
					return result;
				}
				break;
			}
		}
	}

	public Vector3 GetPerpendicular(Vector3 b)
	{
		return GetPerpendicular(this, b);
	}

	public static Vector3 GetPerpendicular(Vector3 a, Vector3 b)
	{
		switch (0)
		{
		}
		Vector3 vector2 = default;
		bool flag2 = default;
		Vector3 result = default;
		while (true)
		{
			bool flag = !Collinear(a, b, Zero);
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (flag)
					{
						num = 5;
						continue;
					}
					vector2 = new Vector3(0.0, 0.0, 100000.0);
					flag2 = !Collinear(a, b, vector2);
					num = 4;
					continue;
				case 0:
					result = (a - vector2).Cross(b - vector2);
					num = 6;
					continue;
				case 6:
					if (1 == 0)
					{
					}
					goto case 1;
				case 4:
				{
					if (flag2)
					{
						num = 0;
						continue;
					}
					Vector3 vector = new Vector3(1000000.0, 0.0, 0.0);
					result = (a - vector).Cross(b - vector);
					num = 2;
					continue;
				}
				case 5:
					result = a.Cross(b);
					num = 1;
					continue;
				case 1:
				case 2:
					return result;
				}
				break;
			}
		}
	}

	public static Vector3 Lerp(Vector3 a, Vector3 b, double blend)
	{
		if (true)
		{
		}
		bool flag2 = default;
		Vector3 result = default;
		while (true)
		{
			bool flag = blend == 0.0;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						num = 3;
						continue;
					}
					flag2 = blend == 1.0;
					num = 2;
					continue;
				case 6:
					result = b;
					num = 1;
					continue;
				case 2:
					if (flag2)
					{
						num = 6;
						continue;
					}
					a.X = blend * (b.X - a.X) + a.X;
					a.Y = blend * (b.Y - a.Y) + a.Y;
					a.Z = blend * (b.Z - a.Z) + a.Z;
					result = a;
					num = 4;
					continue;
				case 3:
					result = a;
					num = 5;
					continue;
				case 1:
				case 4:
				case 5:
					return result;
				}
				break;
			}
		}
	}

	public static void Lerp(ref Vector3 a, ref Vector3 b, double blend, out Vector3 result)
	{
		if (true)
		{
		}
		result.X = blend * (b.X - a.X) + a.X;
		result.Y = blend * (b.Y - a.Y) + a.Y;
		result.Z = blend * (b.Z - a.Z) + a.Z;
	}

	public static Vector3 BaryCentric(Vector3 a, Vector3 b, Vector3 c, double u, double v)
	{
		Vector3 result = a + u * (b - a) + v * (c - a);
		if (true)
		{
		}
		return result;
	}

	public static void BaryCentric(ref Vector3 a, ref Vector3 b, ref Vector3 c, double u, double v, out Vector3 result)
	{
		if (true)
		{
		}
		result = a;
		Vector3 a2 = b;
		Subtract(ref a2, ref a, out a2);
		Multiply(ref a2, u, out a2);
		Add(ref result, ref a2, out result);
		a2 = c;
		Subtract(ref a2, ref a, out a2);
		Multiply(ref a2, v, out a2);
		Add(ref result, ref a2, out result);
	}

	public static double CalculateAngle(Vector3 first, Vector3 second)
	{
		double result = Math.Acos(first.Dot(second) / (first.Length * second.Length));
		if (true)
		{
		}
		return result;
	}

	public static void CalculateAngle(ref Vector3 first, ref Vector3 second, out double result)
	{
		if (true)
		{
		}
		first.Dot(ref second, out var result2);
		result = Math.Acos(result2 / (first.Length * second.Length));
	}

	public static Vector3 operator +(Vector3 left, Vector3 right)
	{
		left.X += right.X;
		left.Y += right.Y;
		left.Z += right.Z;
		Vector3 result = left;
		if (true)
		{
		}
		return result;
	}

	public static Vector3 operator -(Vector3 left, Vector3 right)
	{
		if (true)
		{
		}
		left.X -= right.X;
		left.Y -= right.Y;
		left.Z -= right.Z;
		return left;
	}

	public static Vector3 operator -(Vector3 vec)
	{
		if (true)
		{
		}
		vec.X = 0.0 - vec.X;
		vec.Y = 0.0 - vec.Y;
		vec.Z = 0.0 - vec.Z;
		return vec;
	}

	public static Vector3 operator *(Vector3 vecA, Vector3 vecB)
	{
		if (true)
		{
		}
		vecA.X *= vecB.X;
		vecA.Y *= vecB.Y;
		vecA.Z *= vecB.Z;
		return vecA;
	}

	public static Vector3 operator *(Vector3 vec, double scale)
	{
		if (true)
		{
		}
		vec.X *= scale;
		vec.Y *= scale;
		vec.Z *= scale;
		return vec;
	}

	public static Vector3 operator *(double scale, Vector3 vec)
	{
		if (true)
		{
		}
		vec.X *= scale;
		vec.Y *= scale;
		vec.Z *= scale;
		return vec;
	}

	public static Vector3 operator /(double numerator, Vector3 vec)
	{
		Vector3 result = new Vector3(numerator / vec.X, numerator / vec.Y, numerator / vec.Z);
		if (true)
		{
		}
		return result;
	}

	public static Vector3 operator /(Vector3 vec, double scale)
	{
		double num = 1.0 / scale;
		vec.X *= num;
		vec.Y *= num;
		vec.Z *= num;
		Vector3 result = vec;
		if (true)
		{
		}
		return result;
	}

	public static bool operator ==(Vector3 left, Vector3 right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(Vector3 left, Vector3 right)
	{
		return !left.Equals(right);
	}

	public override string ToString()
	{
		int a_ = 10;
		string result = string.Format(string.Format(Vector3FloatEx.b("苘ꃚ\ueddc\ue5de퇠췢웤쓦쫨죪郬쏮퇰裲쓴췶째헺\udefc\udcfe∀\u2002砄⬆⤈瀊㼌㔎ℐ㴒㘔㐖㨘㠚怜䈞", a_), X, Y, Z));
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
		return new global::_1712<double, double, double>(X, Y, Z).GetHashCode();
	}

	public ulong GetLongHashCode(ulong hash = 14695981039346656037uL)
	{
		hash = Vector4.GetLongHashCode(X, hash);
		hash = Vector4.GetLongHashCode(Y, hash);
		hash = Vector4.GetLongHashCode(Z, hash);
		ulong result = hash;
		if (true)
		{
		}
		return result;
	}

	public override bool Equals(object obj)
	{
		bool result = default;
		while (true)
		{
			bool flag = !(obj is Vector3);
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						num = 3;
						continue;
					}
					result = Equals((Vector3)obj);
					if (true)
					{
					}
					num = 1;
					continue;
				case 3:
					result = false;
					num = 2;
					continue;
				case 1:
				case 2:
					return result;
				}
				break;
			}
		}
	}

	public bool Equals(Vector3 OtherVector, double ErrorValue)
	{
		bool result = default;
		bool flag = default;
		while (true)
		{
			int num = 6;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 6:
					if (X < OtherVector.X + ErrorValue)
					{
						num = 7;
						continue;
					}
					goto IL_006f;
				case 5:
					num2 = 0;
					goto IL_00f6;
				case 9:
					num2 = 0;
					goto IL_00f6;
				case 10:
					num = 0;
					continue;
				case 0:
					if (Y < OtherVector.Y + ErrorValue)
					{
						num = 16;
						continue;
					}
					goto IL_006f;
				case 11:
					result = true;
					num = 12;
					continue;
				case 7:
					if (true)
					{
					}
					num = 8;
					continue;
				case 8:
					if (X > OtherVector.X - ErrorValue)
					{
						num = 10;
						continue;
					}
					goto IL_006f;
				case 13:
					if (flag)
					{
						num = 11;
						continue;
					}
					result = false;
					num = 3;
					continue;
				case 15:
					num = 14;
					continue;
				case 14:
					num2 = ((Z > OtherVector.Z - ErrorValue) ? 1 : 0);
					goto IL_00f6;
				case 16:
					num = 4;
					continue;
				case 4:
					if (Y > OtherVector.Y - ErrorValue)
					{
						num = 1;
						continue;
					}
					goto IL_006f;
				case 1:
					num = 2;
					continue;
				case 2:
					num = ((Z < OtherVector.Z + ErrorValue) ? 15 : 9);
					continue;
				case 3:
				case 12:
					{
						return result;
					}
					IL_006f:
					num = 5;
					continue;
					IL_00f6:
					flag = (byte)num2 != 0;
					num = 13;
					continue;
				}
				break;
			}
		}
	}

	public bool Equals(Vector3 other)
	{
		bool result = default;
		while (true)
		{
			int num = 6;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 6:
					if (true)
					{
					}
					if (X == other.X)
					{
						num = 3;
						continue;
					}
					goto IL_004d;
				case 1:
					num2 = 0;
					goto IL_0093;
				case 5:
					num = 4;
					continue;
				case 4:
					num2 = ((Z == other.Z) ? 1 : 0);
					goto IL_0093;
				case 3:
					num = 2;
					continue;
				case 2:
					if (Y == other.Y)
					{
						num = 5;
						continue;
					}
					goto IL_004d;
				case 0:
					{
						return result;
					}
					IL_004d:
					num = 1;
					continue;
					IL_0093:
					result = (byte)num2 != 0;
					num = 0;
					continue;
				}
				break;
			}
		}
	}

	public TypeCode GetTypeCode()
	{
		throw new NotImplementedException();
	}

	public bool ToBoolean(IFormatProvider provider)
	{
		throw new NotImplementedException();
	}

	public char ToChar(IFormatProvider provider)
	{
		throw new NotImplementedException();
	}

	public sbyte ToSByte(IFormatProvider provider)
	{
		throw new NotImplementedException();
	}

	public byte ToByte(IFormatProvider provider)
	{
		throw new NotImplementedException();
	}

	public short ToInt16(IFormatProvider provider)
	{
		throw new NotImplementedException();
	}

	public ushort ToUInt16(IFormatProvider provider)
	{
		throw new NotImplementedException();
	}

	public int ToInt32(IFormatProvider provider)
	{
		throw new NotImplementedException();
	}

	public uint ToUInt32(IFormatProvider provider)
	{
		throw new NotImplementedException();
	}

	public long ToInt64(IFormatProvider provider)
	{
		throw new NotImplementedException();
	}

	public ulong ToUInt64(IFormatProvider provider)
	{
		throw new NotImplementedException();
	}

	public float ToSingle(IFormatProvider provider)
	{
		throw new NotImplementedException();
	}

	public double ToDouble(IFormatProvider provider)
	{
		throw new NotImplementedException();
	}

	public decimal ToDecimal(IFormatProvider provider)
	{
		throw new NotImplementedException();
	}

	public DateTime ToDateTime(IFormatProvider provider)
	{
		throw new NotImplementedException();
	}

	public string ToString(IFormatProvider provider)
	{
		throw new NotImplementedException();
	}

	public object ToType(Type conversionType, IFormatProvider provider)
	{
		throw new NotImplementedException();
	}

	public static double ComponentMax(Vector3 vector3)
	{
		if (true)
		{
		}
		return Math.Max(vector3.X, Math.Max(vector3.Y, vector3.Z));
	}

	public static double ComponentMin(Vector3 vector3)
	{
		double result = Math.Min(vector3.X, Math.Min(vector3.Y, vector3.Z));
		if (true)
		{
		}
		return result;
	}

	static Vector3()
	{
		if (true)
		{
		}
		UnitX = new Vector3(1.0, 0.0, 0.0);
		UnitY = new Vector3(0.0, 1.0, 0.0);
		UnitZ = new Vector3(0.0, 0.0, 1.0);
		Zero = new Vector3(0.0, 0.0, 0.0);
		One = new Vector3(1.0, 1.0, 1.0);
		PositiveInfinity = new Vector3(double.PositiveInfinity, double.PositiveInfinity, double.PositiveInfinity);
		NegativeInfinity = new Vector3(double.NegativeInfinity, double.NegativeInfinity, double.NegativeInfinity);
		SizeInBytes = Marshal.SizeOf<Vector3>(default);
	}
}
