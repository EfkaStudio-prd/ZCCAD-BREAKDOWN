using System;
using Newtonsoft.Json;

namespace MatterLib;

[Serializable]
public struct Matrix4X4 : IEquatable<Matrix4X4>
{
	public Vector4 Row0;

	public Vector4 Row1;

	public Vector4 Row2;

	public Vector4 Row3;

	public static readonly Matrix4X4 Identity = new Matrix4X4(Vector4.UnitX, Vector4.UnitY, Vector4.UnitZ, Vector4.UnitW);

	[JsonIgnore]
	public double Determinant
	{
		get
		{
			if (true)
			{
			}
			return Row0.X * Row1.Y * Row2.Z * Row3.W - Row0.X * Row1.Y * Row2.W * Row3.Z + Row0.X * Row1.Z * Row2.W * Row3.Y - Row0.X * Row1.Z * Row2.Y * Row3.W + Row0.X * Row1.W * Row2.Y * Row3.Z - Row0.X * Row1.W * Row2.Z * Row3.Y - Row0.Y * Row1.Z * Row2.W * Row3.X + Row0.Y * Row1.Z * Row2.X * Row3.W - Row0.Y * Row1.W * Row2.X * Row3.Z + Row0.Y * Row1.W * Row2.Z * Row3.X - Row0.Y * Row1.X * Row2.Z * Row3.W + Row0.Y * Row1.X * Row2.W * Row3.Z + Row0.Z * Row1.W * Row2.X * Row3.Y - Row0.Z * Row1.W * Row2.Y * Row3.X + Row0.Z * Row1.X * Row2.Y * Row3.W - Row0.Z * Row1.X * Row2.W * Row3.Y + Row0.Z * Row1.Y * Row2.W * Row3.X - Row0.Z * Row1.Y * Row2.X * Row3.W - Row0.W * Row1.X * Row2.Y * Row3.Z + Row0.W * Row1.X * Row2.Z * Row3.Y - Row0.W * Row1.Y * Row2.Z * Row3.X + Row0.W * Row1.Y * Row2.X * Row3.Z - Row0.W * Row1.Z * Row2.X * Row3.Y + Row0.W * Row1.Z * Row2.Y * Row3.X;
		}
	}

	public Vector3 Position => new Vector3(Row3);

	public Vector4 Column0
	{
		get
		{
			if (true)
			{
			}
			return new Vector4(Row0.X, Row1.X, Row2.X, Row3.X);
		}
	}

	public Vector4 Column1
	{
		get
		{
			Vector4 result = new Vector4(Row0.Y, Row1.Y, Row2.Y, Row3.Y);
			if (true)
			{
			}
			return result;
		}
	}

	public Vector4 Column2
	{
		get
		{
			Vector4 result = new Vector4(Row0.Z, Row1.Z, Row2.Z, Row3.Z);
			if (true)
			{
			}
			return result;
		}
	}

	public Vector4 Column3
	{
		get
		{
			Vector4 result = new Vector4(Row0.W, Row1.W, Row2.W, Row3.W);
			if (true)
			{
			}
			return result;
		}
	}

	public double M11
	{
		get
		{
			return Row0.X;
		}
		set
		{
			Row0.X = value;
		}
	}

	public double M12
	{
		get
		{
			return Row0.Y;
		}
		set
		{
			Row0.Y = value;
		}
	}

	public double M13
	{
		get
		{
			return Row0.Z;
		}
		set
		{
			Row0.Z = value;
		}
	}

	public double M14
	{
		get
		{
			return Row0.W;
		}
		set
		{
			Row0.W = value;
		}
	}

	public double M21
	{
		get
		{
			return Row1.X;
		}
		set
		{
			Row1.X = value;
		}
	}

	public double M22
	{
		get
		{
			return Row1.Y;
		}
		set
		{
			Row1.Y = value;
		}
	}

	public double M23
	{
		get
		{
			return Row1.Z;
		}
		set
		{
			Row1.Z = value;
		}
	}

	public double M24
	{
		get
		{
			return Row1.W;
		}
		set
		{
			Row1.W = value;
		}
	}

	public double M31
	{
		get
		{
			return Row2.X;
		}
		set
		{
			Row2.X = value;
		}
	}

	public double M32
	{
		get
		{
			return Row2.Y;
		}
		set
		{
			Row2.Y = value;
		}
	}

	public double M33
	{
		get
		{
			return Row2.Z;
		}
		set
		{
			Row2.Z = value;
		}
	}

	public double M34
	{
		get
		{
			return Row2.W;
		}
		set
		{
			Row2.W = value;
		}
	}

	public double M41
	{
		get
		{
			return Row3.X;
		}
		set
		{
			Row3.X = value;
		}
	}

	public double M42
	{
		get
		{
			return Row3.Y;
		}
		set
		{
			Row3.Y = value;
		}
	}

	public double M43
	{
		get
		{
			return Row3.Z;
		}
		set
		{
			Row3.Z = value;
		}
	}

	public double M44
	{
		get
		{
			return Row3.W;
		}
		set
		{
			Row3.W = value;
		}
	}

	public double this[int row, int column]
	{
		get
		{
			double result = default;
			while (true)
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 2:
						switch (row)
						{
						default:
							num = 0;
							break;
						case 3:
							result = Row3[column];
							num = 1;
							break;
						case 1:
							result = Row1[column];
							num = 5;
							break;
						case 0:
							result = Row0[column];
							num = 3;
							break;
						case 2:
							result = Row2[column];
							num = 6;
							break;
						}
						continue;
					case 0:
						if (true)
						{
						}
						num = 4;
						continue;
					case 4:
						throw new IndexOutOfRangeException();
					case 1:
					case 3:
					case 5:
					case 6:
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
						switch (row)
						{
						default:
							num = 5;
							break;
						case 3:
							Row3[column] = value;
							num = 4;
							break;
						case 1:
							Row1[column] = value;
							num = 6;
							break;
						case 0:
							Row0[column] = value;
							num = 2;
							break;
						case 2:
							Row2[column] = value;
							num = 1;
							break;
						}
						continue;
					case 5:
						if (true)
						{
						}
						num = 3;
						continue;
					case 4:
						return;
					case 6:
						return;
					case 3:
						throw new IndexOutOfRangeException();
					case 2:
						return;
					case 1:
						return;
					}
					break;
				}
			}
		}
	}

	public Matrix4X4 Inverted
	{
		get
		{
			if (true)
			{
			}
			Matrix4X4 result = this;
			result.Invert();
			return result;
		}
	}

	public Matrix4X4(Vector4 row0, Vector4 row1, Vector4 row2, Vector4 row3)
	{
		Row0 = row0;
		Row1 = row1;
		Row2 = row2;
		Row3 = row3;
	}

	public Matrix4X4(double m00, double m01, double m02, double m03, double m10, double m11, double m12, double m13, double m20, double m21, double m22, double m23, double m30, double m31, double m32, double m33)
	{
		Row0 = new Vector4(m00, m01, m02, m03);
		Row1 = new Vector4(m10, m11, m12, m13);
		Row2 = new Vector4(m20, m21, m22, m23);
		Row3 = new Vector4(m30, m31, m32, m33);
	}

	public Matrix4X4(double[] double16)
	{
		Row0 = new Vector4(double16[0], double16[1], double16[2], double16[3]);
		Row1 = new Vector4(double16[4], double16[5], double16[6], double16[7]);
		Row2 = new Vector4(double16[8], double16[9], double16[10], double16[11]);
		Row3 = new Vector4(double16[12], double16[13], double16[14], double16[15]);
	}

	public Matrix4X4(float[] float16)
	{
		Row0 = new Vector4(float16[0], float16[1], float16[2], float16[3]);
		Row1 = new Vector4(float16[4], float16[5], float16[6], float16[7]);
		Row2 = new Vector4(float16[8], float16[9], float16[10], float16[11]);
		Row3 = new Vector4(float16[12], float16[13], float16[14], float16[15]);
	}

	public Quaternion GetRotation()
	{
		switch (0)
		{
		}
		bool flag3 = default;
		bool flag2 = default;
		Quaternion result = default;
		while (true)
		{
			Quaternion identity = Quaternion.Identity;
			double num = M11 + M22 + M33;
			bool flag = num > 0.0;
			int num2 = 1;
			while (true)
			{
				switch (num2)
				{
				case 1:
					if (flag)
					{
						num2 = 6;
						continue;
					}
					flag3 = (M11 > M22) & (M11 > M33);
					num2 = 8;
					continue;
				case 2:
				{
					double num6 = Math.Sqrt(1.0 + M22 - M11 - M33) * 2.0;
					identity.W = (M13 - M31) / num6;
					identity.X = (M12 + M21) / num6;
					identity.Y = 0.25 * num6;
					identity.Z = (M23 + M32) / num6;
					num2 = 5;
					continue;
				}
				case 10:
				{
					if (flag2)
					{
						num2 = 2;
						continue;
					}
					double num5 = Math.Sqrt(1.0 + M33 - M11 - M22) * 2.0;
					identity.W = (M21 - M12) / num5;
					identity.X = (M13 + M31) / num5;
					identity.Y = (M23 + M32) / num5;
					identity.Z = 0.25 * num5;
					num2 = 3;
					continue;
				}
				case 8:
					if (!flag3)
					{
						flag2 = M22 > M33;
						num2 = 10;
					}
					else
					{
						num2 = 7;
					}
					continue;
				case 7:
				{
					if (true)
					{
					}
					double num4 = Math.Sqrt(1.0 + M11 - M22 - M33) * 2.0;
					identity.W = (M32 - M23) / num4;
					identity.X = 0.25 * num4;
					identity.Y = (M12 + M21) / num4;
					identity.Z = (M13 + M31) / num4;
					num2 = 4;
					continue;
				}
				case 0:
				case 3:
				case 4:
				case 5:
					result = identity;
					num2 = 9;
					continue;
				case 6:
				{
					double num3 = Math.Sqrt(num + 1.0) * 2.0;
					identity.W = 0.25 * num3;
					identity.X = (M32 - M23) / num3;
					identity.Y = (M13 - M31) / num3;
					identity.Z = (M21 - M12) / num3;
					num2 = 0;
					continue;
				}
				case 9:
					return result;
				}
				break;
			}
		}
	}

	public void Invert()
	{
		this = Invert(this);
	}

	public void Transpose()
	{
		this = Transpose(this);
	}

	public bool IsValid()
	{
		bool result = default;
		while (true)
		{
			int num = 4;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 4:
					if (Row0.IsValid())
					{
						num = 0;
						continue;
					}
					goto IL_004c;
				case 7:
					num2 = 0;
					goto IL_008e;
				case 5:
					num = 1;
					continue;
				case 1:
					num2 = (Row3.IsValid() ? 1 : 0);
					goto IL_008e;
				case 0:
					num = 2;
					continue;
				case 2:
					if (Row1.IsValid())
					{
						num = 8;
						continue;
					}
					goto IL_004c;
				case 8:
					if (true)
					{
					}
					num = 6;
					continue;
				case 6:
					if (Row2.IsValid())
					{
						num = 5;
						continue;
					}
					goto IL_004c;
				case 3:
					{
						return result;
					}
					IL_008e:
					result = (byte)num2 != 0;
					num = 3;
					continue;
					IL_004c:
					num = 7;
					continue;
				}
				break;
			}
		}
	}

	public static void CreateFromAxisAngle(Vector3 axis, double angle, out Matrix4X4 result)
	{
		if (true)
		{
		}
		double num = Math.Cos(0.0 - angle);
		double num2 = Math.Sin(0.0 - angle);
		double num3 = 1.0 - num;
		axis.Normalize();
		result = new Matrix4X4(num3 * axis.X * axis.X + num, num3 * axis.X * axis.Y - num2 * axis.Z, num3 * axis.X * axis.Z + num2 * axis.Y, 0.0, num3 * axis.X * axis.Y + num2 * axis.Z, num3 * axis.Y * axis.Y + num, num3 * axis.Y * axis.Z - num2 * axis.X, 0.0, num3 * axis.X * axis.Z - num2 * axis.Y, num3 * axis.Y * axis.Z + num2 * axis.X, num3 * axis.Z * axis.Z + num, 0.0, 0.0, 0.0, 0.0, 1.0);
	}

	public static Matrix4X4 CreateFromAxisAngle(Vector3 axis, double angle)
	{
		if (true)
		{
		}
		CreateFromAxisAngle(axis, angle, out var result);
		return result;
	}

	public static Matrix4X4 CreateRotation(Vector3 radians)
	{
		return CreateRotation(Quaternion.FromEulerAngles(radians));
	}

	public static void CreateRotationX(double angle, out Matrix4X4 result)
	{
		if (true)
		{
		}
		double num = Math.Cos(angle);
		double num2 = Math.Sin(angle);
		result.Row0 = Vector4.UnitX;
		result.Row1 = new Vector4(0.0, num, num2, 0.0);
		result.Row2 = new Vector4(0.0, 0.0 - num2, num, 0.0);
		result.Row3 = Vector4.UnitW;
	}

	public static Matrix4X4 CreateRotationX(double angle)
	{
		CreateRotationX(angle, out var result);
		return result;
	}

	public static void CreateRotationY(double angle, out Matrix4X4 result)
	{
		if (true)
		{
		}
		double num = Math.Cos(angle);
		double num2 = Math.Sin(angle);
		result.Row0 = new Vector4(num, 0.0, 0.0 - num2, 0.0);
		result.Row1 = Vector4.UnitY;
		result.Row2 = new Vector4(num2, 0.0, num, 0.0);
		result.Row3 = Vector4.UnitW;
	}

	public static Matrix4X4 CreateRotationY(double angle)
	{
		CreateRotationY(angle, out var result);
		return result;
	}

	public static void CreateRotationZ(double angle, out Matrix4X4 result)
	{
		if (true)
		{
		}
		double num = Math.Cos(angle);
		double num2 = Math.Sin(angle);
		result.Row0 = new Vector4(num, num2, 0.0, 0.0);
		result.Row1 = new Vector4(0.0 - num2, num, 0.0, 0.0);
		result.Row2 = Vector4.UnitZ;
		result.Row3 = Vector4.UnitW;
	}

	public static Matrix4X4 CreateRotationZ(double angle)
	{
		CreateRotationZ(angle, out var result);
		return result;
	}

	public static Matrix4X4 CreateRotation(Vector3 axis, double angle)
	{
		if (true)
		{
		}
		double num = Math.Cos(angle);
		double num2 = Math.Sin(angle);
		double num3 = 1.0 - num;
		axis.Normalize();
		Matrix4X4 result = default;
		result.Row0 = new Vector4(num3 * axis.X * axis.X + num, num3 * axis.X * axis.Y - num2 * axis.Z, num3 * axis.X * axis.Z + num2 * axis.Y, 0.0);
		result.Row1 = new Vector4(num3 * axis.X * axis.Y + num2 * axis.Z, num3 * axis.Y * axis.Y + num, num3 * axis.Y * axis.Z - num2 * axis.X, 0.0);
		result.Row2 = new Vector4(num3 * axis.X * axis.Z - num2 * axis.Y, num3 * axis.Y * axis.Z + num2 * axis.X, num3 * axis.Z * axis.Z + num, 0.0);
		result.Row3 = Vector4.UnitW;
		return result;
	}

	public static Matrix4X4 CreateRotation(Quaternion q)
	{
		q.ToAxisAngle(out var axis, out var angle);
		Matrix4X4 result = CreateRotation(axis, angle);
		if (true)
		{
		}
		return result;
	}

	public static Matrix4X4 CreateRotation(Vector3 startingDirection, Vector3 endingDirection)
	{
		if (true)
		{
		}
		Quaternion q = new Quaternion(startingDirection, endingDirection);
		return CreateRotation(q);
	}

	public static void CreateTranslation(double x, double y, double z, out Matrix4X4 result)
	{
		if (true)
		{
		}
		result = Identity;
		result.Row3 = new Vector4(x, y, z, 1.0);
	}

	public static void CreateTranslation(ref Vector3 vector, out Matrix4X4 result)
	{
		if (true)
		{
		}
		result = Identity;
		result.Row3 = new Vector4(vector.X, vector.Y, vector.Z, 1.0);
	}

	public static Matrix4X4 CreateTranslation(double x, double y, double z)
	{
		CreateTranslation(x, y, z, out var result);
		Matrix4X4 result2 = result;
		if (true)
		{
		}
		return result2;
	}

	public static Matrix4X4 CreateTranslation(Vector3 vector)
	{
		CreateTranslation(vector.X, vector.Y, vector.Z, out var result);
		Matrix4X4 result2 = result;
		if (true)
		{
		}
		return result2;
	}

	public static void CreateOrthographic(double width, double height, double zNear, double zFar, out Matrix4X4 result)
	{
		if (true)
		{
		}
		CreateOrthographicOffCenter((0.0 - width) / 2.0, width / 2.0, (0.0 - height) / 2.0, height / 2.0, zNear, zFar, out result);
	}

	public static Matrix4X4 CreateOrthographic(double width, double height, double zNear, double zFar)
	{
		CreateOrthographicOffCenter((0.0 - width) / 2.0, width / 2.0, (0.0 - height) / 2.0, height / 2.0, zNear, zFar, out var result);
		Matrix4X4 result2 = result;
		if (true)
		{
		}
		return result2;
	}

	public static void CreateOrthographicOffCenter(double left, double right, double bottom, double top, double zNear, double zFar, out Matrix4X4 result)
	{
		if (true)
		{
		}
		result = default;
		double num = 1.0 / (right - left);
		double num2 = 1.0 / (top - bottom);
		double num3 = 1.0 / (zFar - zNear);
		result.M11 = 2.0 * num;
		result.M22 = 2.0 * num2;
		result.M33 = -2.0 * num3;
		result.M41 = (0.0 - (right + left)) * num;
		result.M42 = (0.0 - (top + bottom)) * num2;
		result.M43 = (0.0 - (zFar + zNear)) * num3;
		result.M44 = 1.0;
	}

	public static Matrix4X4 CreateOrthographicOffCenter(double left, double right, double bottom, double top, double zNear, double zFar)
	{
		CreateOrthographicOffCenter(left, right, bottom, top, zNear, zFar, out var result);
		Matrix4X4 result2 = result;
		if (true)
		{
		}
		return result2;
	}

	public static void CreatePerspectiveFieldOfView(double fovYRadians, double aspectWidthOverHeight, double zNear, double zFar, out Matrix4X4 result)
	{
		int a_ = 5;
		switch (0)
		{
		}
		bool flag2 = default;
		bool flag4 = default;
		bool flag5 = default;
		bool flag3 = default;
		bool flag = default;
		while (true)
		{
			int num = 7;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 7:
					num = ((fovYRadians <= 0.0) ? 9 : 0);
					continue;
				case 0:
					num = 12;
					continue;
				case 12:
					num4 = ((fovYRadians > Math.PI) ? 1 : 0);
					goto IL_00a7;
				case 11:
					throw new ArgumentOutOfRangeException(Vector3FloatEx.b("닓맕껗ꏙ", a_));
				case 2:
					if (flag2)
					{
						num = 11;
						continue;
					}
					flag4 = aspectWidthOverHeight <= 0.0;
					num = 3;
					continue;
				case 3:
					if (flag4)
					{
						num = 4;
						continue;
					}
					flag5 = zNear <= 0.0;
					num = 8;
					continue;
				case 1:
					throw new ArgumentOutOfRangeException(Vector3FloatEx.b("껓飕뷗믙껛", a_));
				case 5:
					throw new ArgumentOutOfRangeException(Vector3FloatEx.b("껓郕맗꣙", a_));
				case 8:
					if (flag5)
					{
						num = 10;
						continue;
					}
					flag3 = zFar <= 0.0;
					num = 6;
					continue;
				case 4:
					throw new ArgumentOutOfRangeException(Vector3FloatEx.b("뗓ꗕ꣗뿙뿛ꫝ", a_));
				case 6:
					if (flag3)
					{
						num = 5;
						continue;
					}
					flag = zNear >= zFar;
					num = 13;
					continue;
				case 9:
					num4 = 1;
					goto IL_00a7;
				case 10:
					throw new ArgumentOutOfRangeException(Vector3FloatEx.b("껓飕뷗믙껛", a_));
				case 13:
					{
						if (flag)
						{
							num = 1;
							continue;
						}
						double num2 = zNear * Math.Tan(0.5 * fovYRadians);
						double num3 = 0.0 - num2;
						double left = num3 * aspectWidthOverHeight;
						double right = num2 * aspectWidthOverHeight;
						CreatePerspectiveOffCenter(left, right, num3, num2, zNear, zFar, out result);
						return;
					}
					IL_00a7:
					flag2 = (byte)num4 != 0;
					if (true)
					{
					}
					num = 2;
					continue;
				}
				break;
			}
		}
	}

	public static Matrix4X4 CreatePerspectiveFieldOfView(double fovYRadians, double aspectWidthOverHeight, double zNear, double zFar)
	{
		CreatePerspectiveFieldOfView(fovYRadians, aspectWidthOverHeight, zNear, zFar, out var result);
		Matrix4X4 result2 = result;
		if (true)
		{
		}
		return result2;
	}

	public static void CreatePerspectiveOffCenter(double left, double right, double bottom, double top, double zNear, double zFar, out Matrix4X4 result)
	{
		int a_ = 5;
		switch (0)
		{
		}
		bool flag2 = default;
		bool flag3 = default;
		while (true)
		{
			bool flag = zNear <= 0.0;
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (flag)
					{
						num = 1;
						continue;
					}
					flag2 = zFar <= 0.0;
					num = 2;
					continue;
				case 4:
				{
					if (flag3)
					{
						num = 5;
						continue;
					}
					double m = 2.0 * zNear / (right - left);
					double m2 = 2.0 * zNear / (top - bottom);
					double m3 = (right + left) / (right - left);
					double m4 = (top + bottom) / (top - bottom);
					double m5 = (0.0 - (zFar + zNear)) / (zFar - zNear);
					double m6 = (0.0 - 2.0 * zFar * zNear) / (zFar - zNear);
					result = new Matrix4X4(m, 0.0, 0.0, 0.0, 0.0, m2, 0.0, 0.0, m3, m4, m5, -1.0, 0.0, 0.0, m6, 0.0);
					return;
				}
				case 0:
					throw new ArgumentOutOfRangeException(Vector3FloatEx.b("껓郕맗꣙", a_));
				case 1:
					throw new ArgumentOutOfRangeException(Vector3FloatEx.b("껓飕뷗믙껛", a_));
				case 5:
					throw new ArgumentOutOfRangeException(Vector3FloatEx.b("껓飕뷗믙껛", a_));
				case 2:
					if (true)
					{
					}
					if (!flag2)
					{
						flag3 = zNear >= zFar;
						num = 4;
					}
					else
					{
						num = 0;
					}
					continue;
				}
				break;
			}
		}
	}

	public static Matrix4X4 CreatePerspectiveOffCenter(double left, double right, double bottom, double top, double zNear, double zFar)
	{
		if (true)
		{
		}
		CreatePerspectiveOffCenter(left, right, bottom, top, zNear, zFar, out var result);
		return result;
	}

	public static Matrix4X4 CreateScale(double scale)
	{
		return CreateScale(scale, scale, scale);
	}

	public static Matrix4X4 CreateScale(Vector3 scale)
	{
		if (true)
		{
		}
		return CreateScale(scale.X, scale.Y, scale.Z);
	}

	public static Matrix4X4 CreateScale(double x, double y, double z)
	{
		Matrix4X4 matrix4X = default;
		matrix4X.Row0 = Vector4.UnitX * x;
		matrix4X.Row1 = Vector4.UnitY * y;
		matrix4X.Row2 = Vector4.UnitZ * z;
		matrix4X.Row3 = Vector4.UnitW;
		Matrix4X4 result = matrix4X;
		if (true)
		{
		}
		return result;
	}

	public static Matrix4X4 LookAt(Vector3 eye, Vector3 target, Vector3 up)
	{
		if (true)
		{
		}
		Vector3 vector = Vector3.Normalize(eye - target);
		Vector3 right = Vector3.Normalize(up.Cross(vector));
		Vector3 vector2 = Vector3.Normalize(vector.Cross(right));
		Matrix4X4 matrix4X = new Matrix4X4(new Vector4(right.X, vector2.X, vector.X, 0.0), new Vector4(right.Y, vector2.Y, vector.Y, 0.0), new Vector4(right.Z, vector2.Z, vector.Z, 0.0), Vector4.UnitW);
		Matrix4X4 matrix4X2 = CreateTranslation(-eye);
		return matrix4X2 * matrix4X;
	}

	public static Matrix4X4 LookAt(double eyeX, double eyeY, double eyeZ, double targetX, double targetY, double targetZ, double upX, double upY, double upZ)
	{
		Matrix4X4 result = LookAt(new Vector3(eyeX, eyeY, eyeZ), new Vector3(targetX, targetY, targetZ), new Vector3(upX, upY, upZ));
		if (true)
		{
		}
		return result;
	}

	public static Matrix4X4 Frustum(double left, double right, double bottom, double top, double near, double far)
	{
		double num = 1.0 / (right - left);
		double num2 = 1.0 / (top - bottom);
		double num3 = 1.0 / (far - near);
		Matrix4X4 result = new Matrix4X4(new Vector4(2.0 * near * num, 0.0, 0.0, 0.0), new Vector4(0.0, 2.0 * near * num2, 0.0, 0.0), new Vector4((right + left) * num, (top + bottom) * num2, (0.0 - (far + near)) * num3, -1.0), new Vector4(0.0, 0.0, -2.0 * far * near * num3, 0.0));
		if (true)
		{
		}
		return result;
	}

	public static Matrix4X4 Perspective(double fovy, double aspect, double near, double far)
	{
		if (true)
		{
		}
		double num = near * Math.Tan(0.5 * fovy);
		double num2 = 0.0 - num;
		double left = num2 * aspect;
		double right = num * aspect;
		return Frustum(left, right, num2, num, near, far);
	}

	public static Matrix4X4 Mult(Matrix4X4 left, Matrix4X4 right)
	{
		if (true)
		{
		}
		Mult(ref left, ref right, out var result);
		return result;
	}

	public static void Mult(ref Matrix4X4 left, ref Matrix4X4 right, out Matrix4X4 result)
	{
		if (true)
		{
		}
		result = default;
		result.M11 = left.M11 * right.M11 + left.M12 * right.M21 + left.M13 * right.M31 + left.M14 * right.M41;
		result.M12 = left.M11 * right.M12 + left.M12 * right.M22 + left.M13 * right.M32 + left.M14 * right.M42;
		result.M13 = left.M11 * right.M13 + left.M12 * right.M23 + left.M13 * right.M33 + left.M14 * right.M43;
		result.M14 = left.M11 * right.M14 + left.M12 * right.M24 + left.M13 * right.M34 + left.M14 * right.M44;
		result.M21 = left.M21 * right.M11 + left.M22 * right.M21 + left.M23 * right.M31 + left.M24 * right.M41;
		result.M22 = left.M21 * right.M12 + left.M22 * right.M22 + left.M23 * right.M32 + left.M24 * right.M42;
		result.M23 = left.M21 * right.M13 + left.M22 * right.M23 + left.M23 * right.M33 + left.M24 * right.M43;
		result.M24 = left.M21 * right.M14 + left.M22 * right.M24 + left.M23 * right.M34 + left.M24 * right.M44;
		result.M31 = left.M31 * right.M11 + left.M32 * right.M21 + left.M33 * right.M31 + left.M34 * right.M41;
		result.M32 = left.M31 * right.M12 + left.M32 * right.M22 + left.M33 * right.M32 + left.M34 * right.M42;
		result.M33 = left.M31 * right.M13 + left.M32 * right.M23 + left.M33 * right.M33 + left.M34 * right.M43;
		result.M34 = left.M31 * right.M14 + left.M32 * right.M24 + left.M33 * right.M34 + left.M34 * right.M44;
		result.M41 = left.M41 * right.M11 + left.M42 * right.M21 + left.M43 * right.M31 + left.M44 * right.M41;
		result.M42 = left.M41 * right.M12 + left.M42 * right.M22 + left.M43 * right.M32 + left.M44 * right.M42;
		result.M43 = left.M41 * right.M13 + left.M42 * right.M23 + left.M43 * right.M33 + left.M44 * right.M43;
		result.M44 = left.M41 * right.M14 + left.M42 * right.M24 + left.M43 * right.M34 + left.M44 * right.M44;
	}

	public static Matrix4X4 Invert(Matrix4X4 mat)
	{
		int a_ = 0;
		switch (0)
		{
		}
		Matrix4X4 result = default;
		while (true)
		{
			if (true)
			{
			}
			double m = mat.M11;
			double m2 = mat.M21;
			double m3 = mat.M31;
			double m4 = mat.M41;
			double m5 = mat.M12;
			double m6 = mat.M22;
			double m7 = mat.M32;
			double m8 = mat.M42;
			double m9 = mat.M13;
			double m10 = mat.M23;
			double m11 = mat.M33;
			double m12 = mat.M43;
			double m13 = mat.M14;
			double m14 = mat.M24;
			double m15 = mat.M34;
			double m16 = mat.M44;
			double num = m11 * m16 - m12 * m15;
			double num2 = m10 * m16 - m12 * m14;
			double num3 = m10 * m15 - m11 * m14;
			double num4 = m9 * m16 - m12 * m13;
			double num5 = m9 * m15 - m11 * m13;
			double num6 = m9 * m14 - m10 * m13;
			double num7 = m6 * num - m7 * num2 + m8 * num3;
			double num8 = 0.0 - (m5 * num - m7 * num4 + m8 * num5);
			double num9 = m5 * num2 - m6 * num4 + m8 * num6;
			double num10 = 0.0 - (m5 * num3 - m6 * num5 + m7 * num6);
			double num11 = m * num7 + m2 * num8 + m3 * num9 + m4 * num10;
			bool flag = Math.Abs(num11) < double.Epsilon;
			int num12 = 1;
			while (true)
			{
				switch (num12)
				{
				case 1:
				{
					if (flag)
					{
						num12 = 0;
						continue;
					}
					double num13 = 1.0 / num11;
					Matrix4X4 matrix4X = new Matrix4X4
					{
						Row0 = new Vector4(num7, num8, num9, num10) * num13,
						Row1 = new Vector4(0.0 - (m2 * num - m3 * num2 + m4 * num3), m * num - m3 * num4 + m4 * num5, 0.0 - (m * num2 - m2 * num4 + m4 * num6), m * num3 - m2 * num5 + m3 * num6) * num13
					};
					double num14 = m7 * m16 - m8 * m15;
					double num15 = m6 * m16 - m8 * m14;
					double num16 = m6 * m15 - m7 * m14;
					double num17 = m5 * m16 - m8 * m13;
					double num18 = m5 * m15 - m7 * m13;
					double num19 = m5 * m14 - m6 * m13;
					matrix4X.Row2 = new Vector4(m2 * num14 - m3 * num15 + m4 * num16, 0.0 - (m * num14 - m3 * num17 + m4 * num18), m * num15 - m2 * num17 + m4 * num19, 0.0 - (m * num16 - m2 * num18 + m3 * num19)) * num13;
					double num20 = m7 * m12 - m8 * m11;
					double num21 = m6 * m12 - m8 * m10;
					double num22 = m6 * m11 - m7 * m10;
					double num23 = m5 * m12 - m8 * m9;
					double num24 = m5 * m11 - m7 * m9;
					double num25 = m5 * m10 - m6 * m9;
					matrix4X.Row3 = new Vector4(0.0 - (m2 * num20 - m3 * num21 + m4 * num22), m * num20 - m3 * num23 + m4 * num24, 0.0 - (m * num21 - m2 * num23 + m4 * num25), m * num22 - m2 * num24 + m3 * num25) * num13;
					result = matrix4X;
					num12 = 2;
					continue;
				}
				case 0:
					throw new InvalidOperationException(Vector3FloatEx.b("苎냐\ua7d2\ua7d4뻖ꇘﯚ드곞쇠郢賤触軨黪臬軮菰폲铴駶鷸\udbfa黼黾漀洂樄猆⤈椊栌⼎砐紒挔爖欘漚砜笞༠", a_));
				case 2:
					return result;
				}
				break;
			}
		}
	}

	public static Matrix4X4 Transpose(Matrix4X4 mat)
	{
		Matrix4X4 result = new Matrix4X4(mat.Column0, mat.Column1, mat.Column2, mat.Column3);
		if (true)
		{
		}
		return result;
	}

	public static void Transpose(ref Matrix4X4 mat, out Matrix4X4 result)
	{
		if (true)
		{
		}
		result.Row0 = mat.Column0;
		result.Row1 = mat.Column1;
		result.Row2 = mat.Column2;
		result.Row3 = mat.Column3;
	}

	public static Matrix4X4 operator *(Matrix4X4 left, Matrix4X4 right)
	{
		return Mult(left, right);
	}

	public static bool operator ==(Matrix4X4 left, Matrix4X4 right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(Matrix4X4 left, Matrix4X4 right)
	{
		return !left.Equals(right);
	}

	public override string ToString()
	{
		int a_ = 14;
		string result = string.Format(Vector3FloatEx.b("ꛜ\uefde鳠쿢엤쟦\ue3e8郪\udcec鋮\uddf0폲헴ﷶ苸짺胼폾℀⌂༄簆㨈瘊", a_), Row0, Row1, Row2, Row3);
		if (true)
		{
		}
		return result;
	}

	public static Matrix4X4 FromString(string values)
	{
		throw new NotImplementedException();
	}

	public override int GetHashCode()
	{
		int hashCode = new global::_1733<Vector4, Vector4, Vector4, Vector4>(Row0, Row1, Row2, Row3).GetHashCode();
		if (true)
		{
		}
		return hashCode;
	}

	public ulong GetLongHashCode(ulong hash = 14695981039346656037uL)
	{
		hash = Row0.GetLongHashCode(hash);
		hash = Row1.GetLongHashCode(hash);
		hash = Row2.GetLongHashCode(hash);
		hash = Row3.GetLongHashCode(hash);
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
			bool flag = !(obj is Matrix4X4);
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 0;
						continue;
					}
					result = Equals((Matrix4X4)obj);
					num = 3;
					continue;
				case 0:
					if (true)
					{
					}
					result = false;
					num = 2;
					continue;
				case 2:
				case 3:
					return result;
				}
				break;
			}
		}
	}

	public bool Equals(Matrix4X4 other)
	{
		bool result = default;
		while (true)
		{
			int num = 8;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 8:
					if (Row0 == other.Row0)
					{
						num = 3;
						continue;
					}
					goto IL_0052;
				case 7:
					if (true)
					{
					}
					num2 = 0;
					goto IL_00ab;
				case 0:
					num = 6;
					continue;
				case 6:
					num2 = ((Row3 == other.Row3) ? 1 : 0);
					goto IL_00ab;
				case 3:
					num = 5;
					continue;
				case 5:
					if (Row1 == other.Row1)
					{
						num = 2;
						continue;
					}
					goto IL_0052;
				case 2:
					num = 4;
					continue;
				case 4:
					if (Row2 == other.Row2)
					{
						num = 0;
						continue;
					}
					goto IL_0052;
				case 1:
					{
						return result;
					}
					IL_00ab:
					result = (byte)num2 != 0;
					num = 1;
					continue;
					IL_0052:
					num = 7;
					continue;
				}
				break;
			}
		}
	}

	public bool Equals(Matrix4X4 other, double errorRange)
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
					if (Row0.Equals(other.Row0, errorRange))
					{
						num = 2;
						continue;
					}
					goto IL_0053;
				case 7:
					if (true)
					{
					}
					num2 = 0;
					goto IL_00ae;
				case 0:
					num = 5;
					continue;
				case 5:
					num2 = (Row3.Equals(other.Row3, errorRange) ? 1 : 0);
					goto IL_00ae;
				case 2:
					num = 4;
					continue;
				case 4:
					if (Row1.Equals(other.Row1, errorRange))
					{
						num = 8;
						continue;
					}
					goto IL_0053;
				case 8:
					num = 1;
					continue;
				case 1:
					if (Row2.Equals(other.Row2, errorRange))
					{
						num = 0;
						continue;
					}
					goto IL_0053;
				case 3:
					{
						return result;
					}
					IL_00ae:
					result = (byte)num2 != 0;
					num = 3;
					continue;
					IL_0053:
					num = 7;
					continue;
				}
				break;
			}
		}
	}

	public float[] GetAsFloatArray()
	{
		if (true)
		{
		}
		return new float[16]
		{
			(float)Row0[0],
			(float)Row0[1],
			(float)Row0[2],
			(float)Row0[3],
			(float)Row1[0],
			(float)Row1[1],
			(float)Row1[2],
			(float)Row1[3],
			(float)Row2[0],
			(float)Row2[1],
			(float)Row2[2],
			(float)Row2[3],
			(float)Row3[0],
			(float)Row3[1],
			(float)Row3[2],
			(float)Row3[3]
		};
	}

	public double[] GetAsDoubleArray()
	{
		if (true)
		{
		}
		return new double[16]
		{
			Row0[0],
			Row0[1],
			Row0[2],
			Row0[3],
			Row1[0],
			Row1[1],
			Row1[2],
			Row1[3],
			Row2[0],
			Row2[1],
			Row2[2],
			Row2[3],
			Row3[0],
			Row3[1],
			Row3[2],
			Row3[3]
		};
	}
}
