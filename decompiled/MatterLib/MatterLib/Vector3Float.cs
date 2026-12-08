using System;
using System.Runtime.InteropServices;
using Newtonsoft.Json;

namespace MatterLib;

[Serializable]
public struct Vector3Float : IEquatable<Vector3Float>
{
	public float X;

	public float Y;

	public float Z;

	public static readonly Vector3Float UnitX;

	public static readonly Vector3Float UnitY;

	public static readonly Vector3Float UnitZ;

	public static readonly Vector3Float Zero;

	public static readonly Vector3Float One;

	public static readonly Vector3Float PositiveInfinity;

	public static readonly Vector3Float NegativeInfinity;

	public static readonly int SizeInBytes;

	public float this[int index]
	{
		get
		{
			float result = default;
			while (true)
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 3:
						switch (index)
						{
						case 2:
							result = Z;
							num = 6;
							continue;
						case 1:
							result = Y;
							num = 4;
							continue;
						case 0:
							result = X;
							num = 5;
							continue;
						}
						if (true)
						{
						}
						num = 2;
						continue;
					case 2:
						num = 0;
						continue;
					case 0:
						result = 0f;
						num = 1;
						continue;
					case 1:
					case 4:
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
							num = 1;
							continue;
						case 1:
							Y = value;
							num = 2;
							continue;
						case 0:
							X = value;
							num = 4;
							continue;
						}
						if (true)
						{
						}
						num = 0;
						continue;
					case 1:
						return;
					case 2:
						return;
					case 0:
						num = 3;
						continue;
					case 3:
						throw new Exception();
					case 4:
						return;
					}
					break;
				}
			}
		}
	}

	[JsonIgnore]
	public float Length
	{
		get
		{
			if (true)
			{
			}
			return (float)Math.Sqrt(X * X + Y * Y + Z * Z);
		}
	}

	[JsonIgnore]
	public float LengthSquared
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
			throw new NotImplementedException();
		}
	}

	public Vector3Float(double x, double y, double z)
		: this((float)x, (float)y, (float)z)
	{
	}

	public Vector3Float(float x, float y, float z)
	{
		X = x;
		Y = y;
		Z = z;
	}

	public Vector3Float(Vector2 v, double z = 0.0)
	{
		X = (float)v.X;
		Y = (float)v.Y;
		Z = (float)z;
	}

	public Vector3Float(Vector3Float v)
	{
		X = v.X;
		Y = v.Y;
		Z = v.Z;
	}

	public Vector3Float(float[] floatArray)
	{
		X = floatArray[0];
		Y = floatArray[1];
		Z = floatArray[2];
	}

	public Vector3Float(Vector4 v)
	{
		X = (float)v.X;
		Y = (float)v.Y;
		Z = (float)v.Z;
	}

	public Vector3Float(Vector3 position)
	{
		X = (float)position.X;
		Y = (float)position.Y;
		Z = (float)position.Z;
	}

	public Vector3 AsVector3()
	{
		return new Vector3(this);
	}

	public Vector3Float GetNormal()
	{
		Vector3Float vector3Float = this;
		vector3Float.Normalize();
		Vector3Float result = vector3Float;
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
		float num = 1f / Length;
		X *= num;
		Y *= num;
		Z *= num;
	}

	public float[] ToArray()
	{
		if (true)
		{
		}
		return new float[3] { X, Y, Z };
	}

	public static Vector3Float operator +(Vector3Float left, Vector3Float right)
	{
		left.X += right.X;
		left.Y += right.Y;
		left.Z += right.Z;
		Vector3Float result = left;
		if (true)
		{
		}
		return result;
	}

	public static Vector3Float operator -(Vector3Float left, Vector3Float right)
	{
		if (true)
		{
		}
		left.X -= right.X;
		left.Y -= right.Y;
		left.Z -= right.Z;
		return left;
	}

	public static Vector3Float operator -(Vector3Float vec)
	{
		vec.X = 0f - vec.X;
		vec.Y = 0f - vec.Y;
		vec.Z = 0f - vec.Z;
		Vector3Float result = vec;
		if (true)
		{
		}
		return result;
	}

	public static Vector3Float operator *(Vector3Float vecA, Vector3Float vecB)
	{
		if (true)
		{
		}
		vecA.X *= vecB.X;
		vecA.Y *= vecB.Y;
		vecA.Z *= vecB.Z;
		return vecA;
	}

	public static Vector3Float operator *(Vector3Float vec, double scale)
	{
		if (true)
		{
		}
		vec.X *= (float)scale;
		vec.Y *= (float)scale;
		vec.Z *= (float)scale;
		return vec;
	}

	public static Vector3Float operator *(float scale, Vector3Float vec)
	{
		if (true)
		{
		}
		vec.X *= scale;
		vec.Y *= scale;
		vec.Z *= scale;
		return vec;
	}

	public static Vector3Float operator /(float numerator, Vector3Float vec)
	{
		if (true)
		{
		}
		return new Vector3Float(numerator / vec.X, numerator / vec.Y, numerator / vec.Z);
	}

	public static Vector3Float operator /(Vector3Float vec, double scale)
	{
		if (true)
		{
		}
		float num = 1f / (float)scale;
		vec.X *= num;
		vec.Y *= num;
		vec.Z *= num;
		return vec;
	}

	public static bool operator ==(Vector3Float left, Vector3Float right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(Vector3Float left, Vector3Float right)
	{
		return !left.Equals(right);
	}

	public override string ToString()
	{
		int a_ = 14;
		if (true)
		{
		}
		return string.Format(Vector3FloatEx.b("蛜ꓞ퇠黢짤쟦鋨\udaea郬쏮퇰裲쟴諶ꓸ", a_), X, Y, Z);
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

	public override int GetHashCode()
	{
		if (true)
		{
		}
		return new global::_1712<float, float, float>(X, Y, Z).GetHashCode();
	}

	public override bool Equals(object obj)
	{
		bool result = default;
		while (true)
		{
			bool flag = !(obj is Vector3Float);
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
					result = Equals((Vector3Float)obj);
					num = 2;
					continue;
				case 1:
					result = false;
					num = 3;
					continue;
				case 2:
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

	public bool Equals(Vector3Float OtherVector, double ErrorValue)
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
					if ((double)X < (double)OtherVector.X + ErrorValue)
					{
						if (true)
						{
						}
						num = 1;
						continue;
					}
					goto IL_0079;
				case 16:
					num2 = 0;
					goto IL_00ff;
				case 7:
					num2 = 0;
					goto IL_00ff;
				case 13:
					num = 9;
					continue;
				case 9:
					if ((double)Y < (double)OtherVector.Y + ErrorValue)
					{
						num = 11;
						continue;
					}
					goto IL_0079;
				case 15:
					result = true;
					num = 4;
					continue;
				case 1:
					num = 5;
					continue;
				case 5:
					if ((double)X > (double)OtherVector.X - ErrorValue)
					{
						num = 13;
						continue;
					}
					goto IL_0079;
				case 10:
					if (flag)
					{
						num = 15;
						continue;
					}
					result = false;
					num = 3;
					continue;
				case 12:
					num = 14;
					continue;
				case 14:
					num2 = (((double)Z > (double)OtherVector.Z - ErrorValue) ? 1 : 0);
					goto IL_00ff;
				case 11:
					num = 8;
					continue;
				case 8:
					if ((double)Y > (double)OtherVector.Y - ErrorValue)
					{
						num = 2;
						continue;
					}
					goto IL_0079;
				case 2:
					num = 0;
					continue;
				case 0:
					num = (((double)Z < (double)OtherVector.Z + ErrorValue) ? 12 : 7);
					continue;
				case 3:
				case 4:
					{
						return result;
					}
					IL_0079:
					num = 16;
					continue;
					IL_00ff:
					flag = (byte)num2 != 0;
					num = 10;
					continue;
				}
				break;
			}
		}
	}

	public bool Equals(Vector3Float other)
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
						num = 3;
						continue;
					}
					goto IL_0045;
				case 1:
					num2 = 0;
					goto IL_0093;
				case 6:
					num = 5;
					continue;
				case 5:
					num2 = ((Z == other.Z) ? 1 : 0);
					goto IL_0093;
				case 3:
					if (true)
					{
					}
					num = 0;
					continue;
				case 0:
					if (Y == other.Y)
					{
						num = 6;
						continue;
					}
					goto IL_0045;
				case 4:
					{
						return result;
					}
					IL_0045:
					num = 1;
					continue;
					IL_0093:
					result = (byte)num2 != 0;
					num = 4;
					continue;
				}
				break;
			}
		}
	}

	static Vector3Float()
	{
		if (true)
		{
		}
		UnitX = new Vector3Float(1f, 0f, 0f);
		UnitY = new Vector3Float(0f, 1f, 0f);
		UnitZ = new Vector3Float(0f, 0f, 1f);
		Zero = new Vector3Float(0f, 0f, 0f);
		One = new Vector3Float(1f, 1f, 1f);
		PositiveInfinity = new Vector3Float(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);
		NegativeInfinity = new Vector3Float(float.NegativeInfinity, float.NegativeInfinity, float.NegativeInfinity);
		SizeInBytes = Marshal.SizeOf<Vector3Float>(default);
	}
}
