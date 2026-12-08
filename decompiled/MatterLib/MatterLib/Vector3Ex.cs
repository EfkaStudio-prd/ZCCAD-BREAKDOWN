using System.Collections.Generic;

namespace MatterLib;

public static class Vector3Ex
{
	public static double Dot(this Vector3 left, Vector3 right)
	{
		if (true)
		{
		}
		return left.X * right.X + left.Y * right.Y + left.Z * right.Z;
	}

	public static float[] ToFloatArray(this List<Vector3> list)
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
			int num2 = 3;
			while (true)
			{
				switch (num2)
				{
				case 3:
					if (1 == 0)
					{
					}
					goto case 2;
				case 1:
					result = array;
					num2 = 4;
					continue;
				case 2:
					flag = num < list.Count;
					num2 = 0;
					continue;
				case 0:
					if (!flag)
					{
						num2 = 1;
						continue;
					}
					array[num * 3] = (float)list[num].X;
					array[num * 3 + 1] = (float)list[num].Y;
					array[num * 3 + 2] = (float)list[num].Z;
					num++;
					num2 = 2;
					continue;
				case 4:
					return result;
				}
				break;
			}
		}
	}

	public static void Dot(this Vector3 left, ref Vector3 right, out double result)
	{
		if (true)
		{
		}
		result = left.X * right.X + left.Y * right.Y + left.Z * right.Z;
	}

	public static Vector3 Cross(this Vector3 left, Vector3 right)
	{
		left.Cross(ref right, out var result);
		Vector3 result2 = result;
		if (true)
		{
		}
		return result2;
	}

	public static void Cross(this Vector3 left, ref Vector3 right, out Vector3 result)
	{
		if (true)
		{
		}
		result = new Vector3(left.Y * right.Z - left.Z * right.Y, left.Z * right.X - left.X * right.Z, left.X * right.Y - left.Y * right.X);
	}

	public static Vector3 TransformVector(this Vector3 vec, Matrix4X4 mat)
	{
		if (true)
		{
		}
		return new Vector3(vec.Dot(new Vector3(mat.Column0)), vec.Dot(new Vector3(mat.Column1)), vec.Dot(new Vector3(mat.Column2)));
	}

	public static void TransformVector(this Vector3 vec, ref Matrix4X4 mat, out Vector3 result)
	{
		if (true)
		{
		}
		result.X = vec.X * mat.Row0.X + vec.Y * mat.Row1.X + vec.Z * mat.Row2.X;
		result.Y = vec.X * mat.Row0.Y + vec.Y * mat.Row1.Y + vec.Z * mat.Row2.Y;
		result.Z = vec.X * mat.Row0.Z + vec.Y * mat.Row1.Z + vec.Z * mat.Row2.Z;
	}

	public static Vector3 TransformNormal(this Vector3 normal, Matrix4X4 mat)
	{
		normal.TransformNormal(ref mat, out var result);
		Vector3 result2 = result;
		if (true)
		{
		}
		return result2;
	}

	public static void TransformNormal(this Vector3 normal, ref Matrix4X4 mat, out Vector3 result)
	{
		if (true)
		{
		}
		Matrix4X4 invMat = Matrix4X4.Invert(mat);
		normal.TransformNormalInverse(ref invMat, out result);
	}

	public static Vector3 TransformNormalInverse(this Vector3 normal, Matrix4X4 invMat)
	{
		Vector3 result = new Vector3(normal.Dot(new Vector3(invMat.Row0)), normal.Dot(new Vector3(invMat.Row1)), normal.Dot(new Vector3(invMat.Row2)));
		if (true)
		{
		}
		return result;
	}

	public static void TransformNormalInverse(this Vector3 normal, ref Matrix4X4 invMat, out Vector3 result)
	{
		if (true)
		{
		}
		result.X = normal.X * invMat.Row0.X + normal.Y * invMat.Row0.Y + normal.Z * invMat.Row0.Z;
		result.Y = normal.X * invMat.Row1.X + normal.Y * invMat.Row1.Y + normal.Z * invMat.Row1.Z;
		result.Z = normal.X * invMat.Row2.X + normal.Y * invMat.Row2.Y + normal.Z * invMat.Row2.Z;
	}

	public static Vector3 TransformPosition(this Vector3 pos, Matrix4X4 mat)
	{
		if (true)
		{
		}
		return new Vector3(pos.Dot(new Vector3(mat.Column0)) + mat.Row3.X, pos.Dot(new Vector3(mat.Column1)) + mat.Row3.Y, pos.Dot(new Vector3(mat.Column2)) + mat.Row3.Z);
	}

	public static void TransformPosition(this Vector3 pos, ref Matrix4X4 mat, out Vector3 result)
	{
		if (true)
		{
		}
		result.X = pos.X * mat.Row0.X + pos.Y * mat.Row1.X + pos.Z * mat.Row2.X + mat.Row3.X;
		result.Y = pos.X * mat.Row0.Y + pos.Y * mat.Row1.Y + pos.Z * mat.Row2.Y + mat.Row3.Y;
		result.Z = pos.X * mat.Row0.Z + pos.Y * mat.Row1.Z + pos.Z * mat.Row2.Z + mat.Row3.Z;
	}

	public static void Transform(this Vector3[] vecArray, Matrix4X4 mat)
	{
		bool flag = default;
		while (true)
		{
			int num = 0;
			if (true)
			{
			}
			int num2 = 2;
			while (true)
			{
				switch (num2)
				{
				case 1:
				case 2:
					flag = num < vecArray.Length;
					num2 = 3;
					continue;
				case 3:
					if (!flag)
					{
						num2 = 0;
						continue;
					}
					vecArray[num] = vecArray[num].Transform(mat);
					num++;
					num2 = 1;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	public static Vector3 Transform(this Vector3 vec, Matrix4X4 mat)
	{
		if (true)
		{
		}
		return new Vector3(vec.X * mat.Row0.X + vec.Y * mat.Row1.X + vec.Z * mat.Row2.X + mat.Row3.X, vec.X * mat.Row0.Y + vec.Y * mat.Row1.Y + vec.Z * mat.Row2.Y + mat.Row3.Y, vec.X * mat.Row0.Z + vec.Y * mat.Row1.Z + vec.Z * mat.Row2.Z + mat.Row3.Z);
	}

	public static void Transform(this Vector3 vec, ref Matrix4X4 mat, out Vector3 result)
	{
		if (true)
		{
		}
		result = new Vector3(vec.X * mat.Row0.X + vec.Y * mat.Row1.X + vec.Z * mat.Row2.X + mat.Row3.X, vec.X * mat.Row0.Y + vec.Y * mat.Row1.Y + vec.Z * mat.Row2.Y + mat.Row3.Y, vec.X * mat.Row0.Z + vec.Y * mat.Row1.Z + vec.Z * mat.Row2.Z + mat.Row3.Z);
	}

	public static Vector3 Transform(this Vector3 vec, Quaternion quat)
	{
		vec.Transform(ref quat, out var result);
		Vector3 result2 = result;
		if (true)
		{
		}
		return result2;
	}

	public static void Transform(this Vector3 vec, ref Quaternion quat, out Vector3 result)
	{
		if (true)
		{
		}
		Vector3 xyz = quat.Xyz;
		xyz.Cross(ref vec, out var result2);
		Vector3.Multiply(ref vec, quat.W, out var result3);
		Vector3.Add(ref result2, ref result3, out result2);
		xyz.Cross(ref result2, out result2);
		Vector3.Multiply(ref result2, 2.0, out result2);
		Vector3.Add(ref vec, ref result2, out result);
	}

	public static void Transform(this Vector3[] vecArray, Quaternion rotationQuaternion)
	{
		bool flag = default;
		while (true)
		{
			int num = 0;
			int num2 = 1;
			while (true)
			{
				switch (num2)
				{
				case 0:
				case 1:
					flag = num < vecArray.Length;
					num2 = 3;
					continue;
				case 3:
					if (!flag)
					{
						num2 = 2;
						continue;
					}
					vecArray[num] = vecArray[num].Transform(rotationQuaternion);
					num++;
					num2 = 0;
					continue;
				case 2:
					if (1 == 0)
					{
					}
					return;
				}
				break;
			}
		}
	}

	public static Vector3 TransformPerspective(this Vector3 vec, Matrix4X4 mat)
	{
		if (true)
		{
		}
		vec.TransformPerspective(ref mat, out var result);
		return result;
	}

	public static void TransformPerspective(this Vector3 vec, ref Matrix4X4 mat, out Vector3 result)
	{
		if (true)
		{
		}
		Vector4 result2 = new Vector4(vec);
		Vector4.Transform(result2, ref mat, out result2);
		result.X = result2.X / result2.W;
		result.Y = result2.Y / result2.W;
		result.Z = result2.Z / result2.W;
	}

	public static Vector3 Abs(this Vector3 a)
	{
		return Vector3.Abs(a);
	}
}
