using System;
using System.Collections.Generic;

namespace MatterLib;

public static class Vector3FloatEx
{
	public static Vector3Float Add(Vector3Float a, Vector3Float b)
	{
		if (true)
		{
		}
		Add(ref a, ref b, out a);
		return a;
	}

	public static void Add(ref Vector3Float a, ref Vector3Float b, out Vector3Float result)
	{
		if (true)
		{
		}
		result = new Vector3Float(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
	}

	public static Vector3Float Subtract(Vector3Float a, Vector3Float b)
	{
		Subtract(ref a, ref b, out a);
		Vector3Float result = a;
		if (true)
		{
		}
		return result;
	}

	public static void Subtract(ref Vector3Float a, ref Vector3Float b, out Vector3Float result)
	{
		if (true)
		{
		}
		result = new Vector3Float(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
	}

	public static Vector3Float Multiply(Vector3Float vector, float scale)
	{
		Multiply(ref vector, scale, out vector);
		Vector3Float result = vector;
		if (true)
		{
		}
		return result;
	}

	public static void Multiply(ref Vector3Float vector, float scale, out Vector3Float result)
	{
		if (true)
		{
		}
		result = new Vector3Float(vector.X * scale, vector.Y * scale, vector.Z * scale);
	}

	public static Vector3Float Multiply(Vector3Float vector, Vector3Float scale)
	{
		if (true)
		{
		}
		Multiply(ref vector, ref scale, out vector);
		return vector;
	}

	public static void Multiply(ref Vector3Float vector, ref Vector3Float scale, out Vector3Float result)
	{
		if (true)
		{
		}
		result = new Vector3Float(vector.X * scale.X, vector.Y * scale.Y, vector.Z * scale.Z);
	}

	public static Vector3Float Divide(Vector3Float vector, float scale)
	{
		if (true)
		{
		}
		Divide(ref vector, scale, out vector);
		return vector;
	}

	public static void Divide(ref Vector3Float vector, float scale, out Vector3Float result)
	{
		Multiply(ref vector, 1f / scale, out result);
	}

	public static Vector3Float Divide(Vector3Float vector, Vector3Float scale)
	{
		Divide(ref vector, ref scale, out vector);
		Vector3Float result = vector;
		if (true)
		{
		}
		return result;
	}

	public static void Divide(ref Vector3Float vector, ref Vector3Float scale, out Vector3Float result)
	{
		if (true)
		{
		}
		result = new Vector3Float(vector.X / scale.X, vector.Y / scale.Y, vector.Z / scale.Z);
	}

	public static float ComponentMin(this Vector3Float vector3)
	{
		if (true)
		{
		}
		return Math.Min(vector3.X, Math.Min(vector3.Y, vector3.Z));
	}

	public static float[] ToFloatArray(this List<Vector3Float> list)
	{
		switch (0)
		{
		}
		float[] result = default;
		bool flag = default;
		while (true)
		{
			float[] array = new float[list.Count * 3];
			int num = 0;
			if (true)
			{
			}
			int num2 = 2;
			while (true)
			{
				switch (num2)
				{
				case 4:
					result = array;
					num2 = 0;
					continue;
				case 1:
				case 2:
					flag = num < list.Count;
					num2 = 3;
					continue;
				case 3:
					if (!flag)
					{
						num2 = 4;
						continue;
					}
					array[num * 3] = list[num].X;
					array[num * 3 + 1] = list[num].Y;
					array[num * 3 + 2] = list[num].Z;
					num++;
					num2 = 1;
					continue;
				case 0:
					return result;
				}
				break;
			}
		}
	}

	public static Vector3Float ComponentMin(this Vector3Float a, Vector3Float b)
	{
		Vector3Float result = default;
		while (true)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					a.X = ((a.X < b.X) ? a.X : b.X);
					if (true)
					{
					}
					num = 2;
					continue;
				case 2:
					a.Y = ((a.Y < b.Y) ? a.Y : b.Y);
					num = 1;
					continue;
				case 1:
					a.Z = ((a.Z < b.Z) ? a.Z : b.Z);
					result = a;
					num = 3;
					continue;
				case 3:
					return result;
				}
				break;
			}
		}
	}

	public static void ComponentMin(this Vector3Float a, ref Vector3Float b, out Vector3Float result)
	{
		while (true)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					result.X = ((a.X < b.X) ? a.X : b.X);
					if (true)
					{
					}
					num = 1;
					continue;
				case 1:
					result.Y = ((a.Y < b.Y) ? a.Y : b.Y);
					num = 0;
					continue;
				case 0:
					result.Z = ((a.Z < b.Z) ? a.Z : b.Z);
					return;
				}
				break;
			}
		}
	}

	public static float ComponentMax(this Vector3Float vector3)
	{
		if (true)
		{
		}
		return Math.Max(vector3.X, Math.Max(vector3.Y, vector3.Z));
	}

	public static Vector3Float ComponentMax(this Vector3Float a, Vector3Float b)
	{
		Vector3Float result = default;
		while (true)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					a.X = ((a.X > b.X) ? a.X : b.X);
					num = 3;
					continue;
				case 3:
					a.Y = ((a.Y > b.Y) ? a.Y : b.Y);
					num = 1;
					continue;
				case 1:
					a.Z = ((a.Z > b.Z) ? a.Z : b.Z);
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

	public static void ComponentMax(this Vector3Float a, ref Vector3Float b, out Vector3Float result)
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
					num = 1;
					continue;
				case 1:
					result.Y = ((a.Y > b.Y) ? a.Y : b.Y);
					num = 0;
					continue;
				case 0:
					result.Z = ((a.Z > b.Z) ? a.Z : b.Z);
					return;
				}
				break;
			}
		}
	}

	public static Vector3Float Min(Vector3Float left, Vector3Float right)
	{
		Vector3Float result = default;
		while (true)
		{
			int num = 4;
			while (true)
			{
				Vector3Float vector3Float;
				switch (num)
				{
				case 4:
					num = ((left.LengthSquared < right.LengthSquared) ? 2 : 3);
					continue;
				case 3:
					num = 0;
					continue;
				case 0:
					vector3Float = right;
					goto IL_0055;
				case 2:
					vector3Float = left;
					goto IL_0055;
				case 1:
					{
						if (true)
						{
						}
						return result;
					}
					IL_0055:
					result = vector3Float;
					num = 1;
					continue;
				}
				break;
			}
		}
	}

	public static Vector3Float Max(Vector3Float left, Vector3Float right)
	{
		Vector3Float result = default;
		while (true)
		{
			if (true)
			{
			}
			int num = 4;
			while (true)
			{
				Vector3Float vector3Float;
				switch (num)
				{
				case 4:
					num = ((!(left.LengthSquared >= right.LengthSquared)) ? 3 : 0);
					continue;
				case 3:
					num = 2;
					continue;
				case 2:
					vector3Float = right;
					goto IL_005d;
				case 0:
					vector3Float = left;
					goto IL_005d;
				case 1:
					{
						return result;
					}
					IL_005d:
					result = vector3Float;
					num = 1;
					continue;
				}
				break;
			}
		}
	}

	public static Vector3Float Clamp(Vector3Float vec, Vector3Float min, Vector3Float max)
	{
		Vector3Float result = default;
		while (true)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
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
					if (true)
					{
					}
					num = 0;
					continue;
				}
				case 0:
				{
					float z;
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

	public static void Clamp(ref Vector3Float vec, ref Vector3Float min, ref Vector3Float max, out Vector3Float result)
	{
		if (true)
		{
		}
		while (true)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					ref float x = ref result.X;
					float num3;
					if (vec.X < min.X)
					{
						num3 = min.X;
					}
					else
					{
						num3 = ((vec.X > max.X) ? max.X : vec.X);
					}
					x = num3;
					num = 2;
					continue;
				}
				case 2:
				{
					ref float y = ref result.Y;
					float num4;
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
					ref float z = ref result.Z;
					float num2;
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

	public static Vector3Float Normalize(Vector3Float vec)
	{
		if (true)
		{
		}
		float num = 1f / vec.Length;
		vec.X *= num;
		vec.Y *= num;
		vec.Z *= num;
		return vec;
	}

	public static void Normalize(ref Vector3Float vec, out Vector3Float result)
	{
		if (true)
		{
		}
		float num = 1f / vec.Length;
		result.X = vec.X * num;
		result.Y = vec.Y * num;
		result.Z = vec.Z * num;
	}

	public static float Dot(this Vector3Float left, Vector3Float right)
	{
		float result = left.X * right.X + left.Y * right.Y + left.Z * right.Z;
		if (true)
		{
		}
		return result;
	}

	public static void Dot(this Vector3Float left, ref Vector3Float right, out float result)
	{
		if (true)
		{
		}
		result = left.X * right.X + left.Y * right.Y + left.Z * right.Z;
	}

	public static Vector3Float Cross(this Vector3Float left, Vector3Float right)
	{
		if (true)
		{
		}
		left.Cross(ref right, out var result);
		return result;
	}

	public static void Cross(this Vector3Float left, ref Vector3Float right, out Vector3Float result)
	{
		if (true)
		{
		}
		result = new Vector3Float(left.Y * right.Z - left.Z * right.Y, left.Z * right.X - left.X * right.Z, left.X * right.Y - left.Y * right.X);
	}

	public static bool Collinear(Vector3Float a, Vector3Float b, Vector3Float c, float epsilon = 1E-06f)
	{
		bool result = Math.Abs((b - a).Cross(c - a).Length) < epsilon;
		if (true)
		{
		}
		return result;
	}

	public static Vector3Float Lerp(Vector3Float a, Vector3Float b, float blend)
	{
		if (true)
		{
		}
		a.X = blend * (b.X - a.X) + a.X;
		a.Y = blend * (b.Y - a.Y) + a.Y;
		a.Z = blend * (b.Z - a.Z) + a.Z;
		return a;
	}

	public static void Lerp(ref Vector3Float a, ref Vector3Float b, float blend, out Vector3Float result)
	{
		if (true)
		{
		}
		result.X = blend * (b.X - a.X) + a.X;
		result.Y = blend * (b.Y - a.Y) + a.Y;
		result.Z = blend * (b.Z - a.Z) + a.Z;
	}

	public static Vector3Float BaryCentric(Vector3Float a, Vector3Float b, Vector3Float c, float u, float v)
	{
		Vector3Float result = a + u * (b - a) + v * (c - a);
		if (true)
		{
		}
		return result;
	}

	public static void BaryCentric(ref Vector3Float a, ref Vector3Float b, ref Vector3Float c, float u, float v, out Vector3Float result)
	{
		if (true)
		{
		}
		result = a;
		Vector3Float a2 = b;
		Subtract(ref a2, ref a, out a2);
		Multiply(ref a2, u, out a2);
		Add(ref result, ref a2, out result);
		a2 = c;
		Subtract(ref a2, ref a, out a2);
		Multiply(ref a2, v, out a2);
		Add(ref result, ref a2, out result);
	}

	public static Vector3Float TransformVector(this Vector3Float vec, Matrix4X4 mat)
	{
		Vector3Float result = new Vector3Float(vec.Dot(new Vector3Float(mat.Column0)), vec.Dot(new Vector3Float(mat.Column1)), vec.Dot(new Vector3Float(mat.Column2)));
		if (true)
		{
		}
		return result;
	}

	public static void TransformVector(this Vector3Float vec, ref Matrix4X4 mat, out Vector3Float result)
	{
		throw new NotImplementedException();
	}

	public static Vector3Float TransformNormal(this Vector3Float norm, Matrix4X4 mat)
	{
		mat.Invert();
		Vector3Float result = norm.TransformNormalInverse(mat);
		if (true)
		{
		}
		return result;
	}

	public static void TransformNormal(this Vector3Float norm, ref Matrix4X4 mat, out Vector3Float result)
	{
		if (true)
		{
		}
		Matrix4X4 invMat = Matrix4X4.Invert(mat);
		norm.TransformNormalInverse(ref invMat, out result);
	}

	public static Vector3Float TransformNormalInverse(this Vector3Float norm, Matrix4X4 invMat)
	{
		if (true)
		{
		}
		return new Vector3Float(norm.Dot(new Vector3Float(invMat.Row0)), norm.Dot(new Vector3Float(invMat.Row1)), norm.Dot(new Vector3Float(invMat.Row2)));
	}

	public static void TransformNormalInverse(this Vector3Float norm, ref Matrix4X4 invMat, out Vector3Float result)
	{
		throw new NotImplementedException();
	}

	public static Vector3Float TransformPosition(this Vector3Float pos, Matrix4X4 mat)
	{
		throw new NotImplementedException();
	}

	public static void TransformPosition(this Vector3Float pos, ref Matrix4X4 mat, out Vector3Float result)
	{
		throw new NotImplementedException();
	}

	public static void Transform(this Vector3Float[] vecArray, Matrix4X4 mat)
	{
		if (true)
		{
		}
		bool flag = default;
		while (true)
		{
			int num = 0;
			int num2 = 3;
			while (true)
			{
				switch (num2)
				{
				case 2:
				case 3:
					flag = num < vecArray.Length;
					num2 = 1;
					continue;
				case 1:
					if (!flag)
					{
						num2 = 0;
						continue;
					}
					vecArray[num] = vecArray[num].Transform(mat);
					num++;
					num2 = 2;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	public static Vector3Float Transform(this Vector3Float vec, Matrix4X4 mat)
	{
		if (true)
		{
		}
		vec.Transform(ref mat, out var result);
		return result;
	}

	public static void Transform(this Vector3Float inVec, ref Matrix4X4 mat, out Vector3Float result)
	{
		if (true)
		{
		}
		Vector3 vector = new Vector3(inVec);
		Vector4 result2 = new Vector4(vector.X, vector.Y, vector.Z, 1.0);
		Vector4.Transform(result2, ref mat, out result2);
		result = new Vector3Float(result2.Xyz);
	}

	public static Vector3Float Transform(this Vector3Float vec, Quaternion quat)
	{
		throw new NotImplementedException();
	}

	public static void Transform(this Vector3Float vec, ref Quaternion quat, out Vector3Float result)
	{
		throw new NotImplementedException();
	}

	public static void Transform(this Vector3Float[] vecArray, Quaternion rotationQuaternion)
	{
		bool flag = default;
		while (true)
		{
			if (true)
			{
			}
			int num = 0;
			int num2 = 2;
			while (true)
			{
				switch (num2)
				{
				case 2:
				case 3:
					flag = num < vecArray.Length;
					num2 = 1;
					continue;
				case 1:
					if (!flag)
					{
						num2 = 0;
						continue;
					}
					vecArray[num] = vecArray[num].Transform(rotationQuaternion);
					num++;
					num2 = 3;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	public static Vector3Float TransformPerspective(this Vector3Float vec, Matrix4X4 mat)
	{
		throw new NotImplementedException();
	}

	public static void TransformPerspective(this Vector3Float vec, ref Matrix4X4 mat, out Vector3Float result)
	{
		throw new NotImplementedException();
	}

	public static float CalculateAngle(this Vector3Float first, Vector3Float second)
	{
		float result = (float)Math.Acos(first.Dot(second) / (first.Length * second.Length));
		if (true)
		{
		}
		return result;
	}

	public static void CalculateAngle(this Vector3Float first, ref Vector3Float second, out float result)
	{
		if (true)
		{
		}
		first.Dot(ref second, out var result2);
		result = (float)Math.Acos(result2 / (first.Length * second.Length));
	}

	internal static string b(string A_0, int A_1)
	{
		char[] array = A_0.ToCharArray();
		int num = 1902820814 + A_1;
		int num2 = 0;
		if (num2 >= 1)
		{
			goto IL_0014;
		}
		goto IL_0047;
		IL_0014:
		int num3 = num2;
		char num4 = array[num3];
		byte b = (byte)((num4 & 0xFF) ^ num++);
		byte b2 = (byte)(((int)num4 >> 8) ^ num++);
		byte b3 = b2;
		b2 = b;
		b = b3;
		array[num3] = (char)((b2 << 8) | b);
		num2++;
		goto IL_0047;
		IL_0047:
		if (num2 >= array.Length)
		{
			return string.Intern(new string(array));
		}
		goto IL_0014;
	}
}
