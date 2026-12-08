using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace MatterLib;

public class AxisAlignedBoundingBox
{
	public Vector3 MinXYZ;

	public Vector3 MaxXYZ;

	private double m_ᜀ = 0.0;

	private double ᜁ = 0.0;

	[JsonIgnore]
	public Vector3 Center => (MinXYZ + MaxXYZ) / 2.0;

	[JsonIgnore]
	public Vector3 Size => MaxXYZ - MinXYZ;

	[JsonIgnore]
	public double XSize => MaxXYZ.X - MinXYZ.X;

	[JsonIgnore]
	public double YSize => MaxXYZ.Y - MinXYZ.Y;

	[JsonIgnore]
	public double ZSize => MaxXYZ.Z - MinXYZ.Z;

	public Vector3 this[int index]
	{
		get
		{
			bool flag2 = default;
			Vector3 result = default;
			while (true)
			{
				bool flag = index == 0;
				int num = 4;
				while (true)
				{
					if (true)
					{
					}
					switch (num)
					{
					case 4:
						if (flag)
						{
							num = 1;
							continue;
						}
						flag2 = index == 1;
						num = 5;
						continue;
					case 2:
						result = MaxXYZ;
						num = 0;
						continue;
					case 5:
						if (flag2)
						{
							num = 2;
							continue;
						}
						throw new IndexOutOfRangeException();
					case 1:
						result = MinXYZ;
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
	}

	public static AxisAlignedBoundingBox Empty()
	{
		return new AxisAlignedBoundingBox(Vector3.PositiveInfinity, Vector3.NegativeInfinity);
	}

	public static AxisAlignedBoundingBox Zero()
	{
		return new AxisAlignedBoundingBox(Vector3.Zero, Vector3.Zero);
	}

	public static AxisAlignedBoundingBox CenteredBox(Vector3 size, Vector3 position)
	{
		if (true)
		{
		}
		return new AxisAlignedBoundingBox(position - size / 2.0, position + size / 2.0);
	}

	public static AxisAlignedBoundingBox CenteredHalfExtents(Vector3 halfsize, Vector3 position)
	{
		if (true)
		{
		}
		return new AxisAlignedBoundingBox(position - halfsize, position + halfsize);
	}

	public AxisAlignedBoundingBox()
	{
	}

	public AxisAlignedBoundingBox(double minX, double minY, double minZ, double maxX, double maxY, double maxZ)
		: this(new Vector3(minX, minY, minZ), new Vector3(maxX, maxY, maxZ))
	{
	}

	public AxisAlignedBoundingBox(Vector3 minXYZ, Vector3 maxXYZ)
	{
		MinXYZ = minXYZ;
		MaxXYZ = maxXYZ;
	}

	public AxisAlignedBoundingBox(Vector3Float minXYZ, Vector3Float maxXYZ)
		: this(new Vector3(minXYZ), new Vector3(maxXYZ))
	{
	}

	public AxisAlignedBoundingBox(IList<Vector3> verticesPoints)
	{
		if (verticesPoints.Count > 0)
		{
			MinXYZ = verticesPoints[0];
			MaxXYZ = verticesPoints[0];
			for (int i = 1; i < verticesPoints.Count; i++)
			{
				ExpandToInclude(verticesPoints[i]);
			}
		}
	}

	public Vector3 GetCenter()
	{
		return (MinXYZ + MaxXYZ) * 0.5;
	}

	public double GetCenterX()
	{
		return (MinXYZ.X + MaxXYZ.X) * 0.5;
	}

	public bool Equals(AxisAlignedBoundingBox bounds, double equalityTolerance = 0.0)
	{
		bool result = default;
		while (true)
		{
			int num = 3;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 3:
					num = (MinXYZ.Equals(bounds.MinXYZ, equalityTolerance) ? 1 : 2);
					continue;
				case 1:
					num = 0;
					continue;
				case 0:
					num2 = (MaxXYZ.Equals(bounds.MaxXYZ, equalityTolerance) ? 1 : 0);
					goto IL_006a;
				case 2:
					num2 = 0;
					goto IL_006a;
				case 4:
					{
						return result;
					}
					IL_006a:
					result = (byte)num2 != 0;
					if (true)
					{
					}
					num = 4;
					continue;
				}
				break;
			}
		}
	}

	public AxisAlignedBoundingBox NewTransformed(Matrix4X4 transform)
	{
		switch (0)
		{
		}
		AxisAlignedBoundingBox result = default;
		bool flag = default;
		while (true)
		{
			Vector3[] array = new Vector3[8]
			{
				new Vector3(this[0][0], this[0][1], this[0][2]),
				new Vector3(this[0][0], this[0][1], this[1][2]),
				new Vector3(this[0][0], this[1][1], this[0][2]),
				new Vector3(this[0][0], this[1][1], this[1][2]),
				new Vector3(this[1][0], this[0][1], this[0][2]),
				new Vector3(this[1][0], this[0][1], this[1][2]),
				new Vector3(this[1][0], this[1][1], this[0][2]),
				new Vector3(this[1][0], this[1][1], this[1][2])
			};
			array.Transform(transform);
			Vector3 minXYZ = new Vector3(double.MaxValue, double.MaxValue, double.MaxValue);
			Vector3 maxXYZ = new Vector3(double.MinValue, double.MinValue, double.MinValue);
			int num = 0;
			int num2 = 2;
			while (true)
			{
				switch (num2)
				{
				case 3:
					result = new AxisAlignedBoundingBox(minXYZ, maxXYZ);
					num2 = 0;
					continue;
				case 2:
				case 4:
					flag = num < 8;
					num2 = 1;
					continue;
				case 1:
					if (!flag)
					{
						num2 = 3;
						continue;
					}
					minXYZ.X = Math.Min(minXYZ.X, array[num].X);
					minXYZ.Y = Math.Min(minXYZ.Y, array[num].Y);
					minXYZ.Z = Math.Min(minXYZ.Z, array[num].Z);
					maxXYZ.X = Math.Max(maxXYZ.X, array[num].X);
					maxXYZ.Y = Math.Max(maxXYZ.Y, array[num].Y);
					maxXYZ.Z = Math.Max(maxXYZ.Z, array[num].Z);
					num++;
					if (true)
					{
					}
					num2 = 4;
					continue;
				case 0:
					return result;
				}
				break;
			}
		}
	}

	public void ExpandToInclude(AxisAlignedBoundingBox other)
	{
		if (true)
		{
		}
		MinXYZ.X = Math.Min(MinXYZ.X, other.MinXYZ.X);
		MinXYZ.Y = Math.Min(MinXYZ.Y, other.MinXYZ.Y);
		MinXYZ.Z = Math.Min(MinXYZ.Z, other.MinXYZ.Z);
		MaxXYZ.X = Math.Max(MaxXYZ.X, other.MaxXYZ.X);
		MaxXYZ.Y = Math.Max(MaxXYZ.Y, other.MaxXYZ.Y);
		MaxXYZ.Z = Math.Max(MaxXYZ.Z, other.MaxXYZ.Z);
	}

	public void Expand(double amount)
	{
		if (true)
		{
		}
		MinXYZ.X -= amount;
		MinXYZ.Y -= amount;
		MinXYZ.Z -= amount;
		MaxXYZ.X += amount;
		MaxXYZ.Y += amount;
		MaxXYZ.Z += amount;
	}

	public AxisAlignedBoundingBox GetIntersection(AxisAlignedBoundingBox other)
	{
		AxisAlignedBoundingBox result = default;
		bool flag = default;
		while (true)
		{
			AxisAlignedBoundingBox axisAlignedBoundingBox = new AxisAlignedBoundingBox();
			axisAlignedBoundingBox.MinXYZ.X = Math.Max(MinXYZ.X, other.MinXYZ.X);
			axisAlignedBoundingBox.MinXYZ.Y = Math.Max(MinXYZ.Y, other.MinXYZ.Y);
			axisAlignedBoundingBox.MinXYZ.Z = Math.Max(MinXYZ.Z, other.MinXYZ.Z);
			axisAlignedBoundingBox.MaxXYZ.X = Math.Min(MaxXYZ.X, other.MaxXYZ.X);
			axisAlignedBoundingBox.MaxXYZ.Y = Math.Min(MaxXYZ.Y, other.MaxXYZ.Y);
			axisAlignedBoundingBox.MaxXYZ.Z = Math.Min(MaxXYZ.Z, other.MaxXYZ.Z);
			int num = 9;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 9:
					if (!(axisAlignedBoundingBox.MinXYZ.X >= axisAlignedBoundingBox.MaxXYZ.X))
					{
						num = 2;
						continue;
					}
					goto IL_016a;
				case 4:
					if (true)
					{
					}
					result = Zero();
					num = 5;
					continue;
				case 7:
					num2 = 1;
					goto IL_01df;
				case 2:
					num = 1;
					continue;
				case 1:
					if (!(axisAlignedBoundingBox.MinXYZ.Y >= axisAlignedBoundingBox.MaxXYZ.Y))
					{
						num = 3;
						continue;
					}
					goto IL_016a;
				case 3:
					num = 6;
					continue;
				case 6:
					num2 = ((axisAlignedBoundingBox.MinXYZ.Z >= axisAlignedBoundingBox.MaxXYZ.Z) ? 1 : 0);
					goto IL_01df;
				case 8:
					if (!flag)
					{
						result = axisAlignedBoundingBox;
						num = 0;
					}
					else
					{
						num = 4;
					}
					continue;
				case 0:
				case 5:
					{
						return result;
					}
					IL_016a:
					num = 7;
					continue;
					IL_01df:
					flag = (byte)num2 != 0;
					num = 8;
					continue;
				}
				break;
			}
		}
	}

	public void Expand(double x, double y, double z)
	{
		if (true)
		{
		}
		MinXYZ.X -= x;
		MinXYZ.Y -= y;
		MinXYZ.Z -= z;
		MaxXYZ.X += x;
		MaxXYZ.Y += y;
		MaxXYZ.Z += z;
	}

	public void ExpandToInclude(Vector3 position)
	{
		if (true)
		{
		}
		MinXYZ.X = Math.Min(MinXYZ.X, position.X);
		MinXYZ.Y = Math.Min(MinXYZ.Y, position.Y);
		MinXYZ.Z = Math.Min(MinXYZ.Z, position.Z);
		MaxXYZ.X = Math.Max(MaxXYZ.X, position.X);
		MaxXYZ.Y = Math.Max(MaxXYZ.Y, position.Y);
		MaxXYZ.Z = Math.Max(MaxXYZ.Z, position.Z);
	}

	public void ExpandToInclude(Vector3Float position)
	{
		if (true)
		{
		}
		MinXYZ.X = Math.Min(MinXYZ.X, position.X);
		MinXYZ.Y = Math.Min(MinXYZ.Y, position.Y);
		MinXYZ.Z = Math.Min(MinXYZ.Z, position.Z);
		MaxXYZ.X = Math.Max(MaxXYZ.X, position.X);
		MaxXYZ.Y = Math.Max(MaxXYZ.Y, position.Y);
		MaxXYZ.Z = Math.Max(MaxXYZ.Z, position.Z);
	}

	public Vector3 GetBottomCorner(int quadrantIndex)
	{
		Vector3 result = default;
		while (true)
		{
			int num = 5;
			while (true)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 5:
					switch (quadrantIndex)
					{
					default:
						num = 6;
						break;
					case 3:
						result = new Vector3(MaxXYZ.X, MinXYZ.Y, MinXYZ.Z);
						num = 7;
						break;
					case 1:
						result = new Vector3(MinXYZ.X, MaxXYZ.Y, MinXYZ.Z);
						num = 2;
						break;
					case 0:
						result = new Vector3(MaxXYZ.X, MaxXYZ.Y, MinXYZ.Z);
						num = 4;
						break;
					case 2:
						result = new Vector3(MinXYZ.X, MinXYZ.Y, MinXYZ.Z);
						num = 0;
						break;
					}
					continue;
				case 6:
					num = 3;
					continue;
				case 3:
					result = Vector3.Zero;
					num = 1;
					continue;
				case 0:
				case 1:
				case 2:
				case 4:
				case 7:
					return result;
				}
				break;
			}
		}
	}

	public Vector3 GetTopCorner(int quadrantIndex)
	{
		Vector3 result = default;
		while (true)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					switch (quadrantIndex)
					{
					default:
						num = 3;
						break;
					case 3:
						if (true)
						{
						}
						result = new Vector3(MaxXYZ.X, MinXYZ.Y, MaxXYZ.Z);
						num = 0;
						break;
					case 1:
						result = new Vector3(MinXYZ.X, MaxXYZ.Y, MaxXYZ.Z);
						num = 5;
						break;
					case 0:
						result = new Vector3(MaxXYZ.X, MaxXYZ.Y, MaxXYZ.Z);
						num = 6;
						break;
					case 2:
						result = new Vector3(MinXYZ.X, MinXYZ.Y, MaxXYZ.Z);
						num = 7;
						break;
					}
					continue;
				case 3:
					num = 2;
					continue;
				case 2:
					result = Vector3.Zero;
					num = 4;
					continue;
				case 0:
				case 4:
				case 5:
				case 6:
				case 7:
					return result;
				}
				break;
			}
		}
	}

	public Vector3[] GetCorners()
	{
		if (true)
		{
		}
		return new Vector3[8]
		{
			GetTopCorner(0),
			GetTopCorner(1),
			GetTopCorner(2),
			GetTopCorner(3),
			GetBottomCorner(0),
			GetBottomCorner(1),
			GetBottomCorner(2),
			GetBottomCorner(3)
		};
	}

	public static double GetIntersectCost()
	{
		return 1.0;
	}

	public double GetVolume()
	{
		double result = default;
		while (true)
		{
			bool flag = this.m_ᜀ == 0.0;
			if (true)
			{
			}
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
					goto case 3;
				case 3:
					result = this.m_ᜀ;
					num = 2;
					continue;
				case 1:
					this.m_ᜀ = (MaxXYZ.X - MinXYZ.X) * (MaxXYZ.Y - MinXYZ.Y) * (MaxXYZ.Z - MinXYZ.Z);
					num = 3;
					continue;
				case 2:
					return result;
				}
				break;
			}
		}
	}

	public double GetSurfaceArea()
	{
		switch (0)
		{
		}
		double result = default;
		while (true)
		{
			bool flag = ᜁ == 0.0;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						if (true)
						{
						}
						num = 2;
						continue;
					}
					goto case 3;
				case 3:
					result = ᜁ;
					num = 1;
					continue;
				case 2:
				{
					double num2 = (MaxXYZ.X - MinXYZ.X) * (MaxXYZ.Z - MinXYZ.Z) * 2.0;
					double num3 = (MaxXYZ.Y - MinXYZ.Y) * (MaxXYZ.Z - MinXYZ.Z) * 2.0;
					double num4 = (MaxXYZ.X - MinXYZ.X) * (MaxXYZ.Y - MinXYZ.Y) * 2.0;
					ᜁ = num2 + num3 + num4;
					num = 3;
					continue;
				}
				case 1:
					return result;
				}
				break;
			}
		}
	}

	public static AxisAlignedBoundingBox operator +(AxisAlignedBoundingBox A, AxisAlignedBoundingBox B)
	{
		return Union(A, B);
	}

	public static AxisAlignedBoundingBox Union(AxisAlignedBoundingBox boundsA, AxisAlignedBoundingBox boundsB)
	{
		Vector3 minXYZ = new Vector3(Math.Min(boundsA.MinXYZ.X, boundsB.MinXYZ.X), Math.Min(boundsA.MinXYZ.Y, boundsB.MinXYZ.Y), Math.Min(boundsA.MinXYZ.Z, boundsB.MinXYZ.Z));
		Vector3 maxXYZ = new Vector3(Math.Max(boundsA.MaxXYZ.X, boundsB.MaxXYZ.X), Math.Max(boundsA.MaxXYZ.Y, boundsB.MaxXYZ.Y), Math.Max(boundsA.MaxXYZ.Z, boundsB.MaxXYZ.Z));
		AxisAlignedBoundingBox result = new AxisAlignedBoundingBox(minXYZ, maxXYZ);
		if (true)
		{
		}
		return result;
	}

	public bool Intersects(AxisAlignedBoundingBox bounds)
	{
		bool result = default;
		bool flag = default;
		while (true)
		{
			int num = 14;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 14:
					if (bounds.MinXYZ.X <= MaxXYZ.X)
					{
						num = 5;
						continue;
					}
					goto IL_01b9;
				case 7:
					result = true;
					num = 4;
					continue;
				case 8:
					if (true)
					{
					}
					num = 2;
					continue;
				case 2:
					if (bounds.MinXYZ.Z <= MaxXYZ.Z)
					{
						num = 3;
						continue;
					}
					goto IL_01b9;
				case 5:
					num = 9;
					continue;
				case 9:
					if (bounds.MaxXYZ.X >= MinXYZ.X)
					{
						num = 12;
						continue;
					}
					goto IL_01b9;
				case 12:
					num = 0;
					continue;
				case 0:
					if (bounds.MinXYZ.Y <= MaxXYZ.Y)
					{
						num = 6;
						continue;
					}
					goto IL_01b9;
				case 6:
					num = 11;
					continue;
				case 11:
					if (bounds.MaxXYZ.Y >= MinXYZ.Y)
					{
						num = 8;
						continue;
					}
					goto IL_01b9;
				case 3:
					num = 13;
					continue;
				case 13:
					num2 = ((bounds.MaxXYZ.Z >= MinXYZ.Z) ? 1 : 0);
					goto IL_0197;
				case 1:
					if (!flag)
					{
						result = false;
						num = 15;
					}
					else
					{
						num = 7;
					}
					continue;
				case 10:
					num2 = 0;
					goto IL_0197;
				case 4:
				case 15:
					{
						return result;
					}
					IL_0197:
					flag = (byte)num2 != 0;
					num = 1;
					continue;
					IL_01b9:
					num = 10;
					continue;
				}
				break;
			}
		}
	}

	public void Set(double minX, double minY, double minZ, double maxX, double maxY, double maxZ)
	{
		if (true)
		{
		}
		MinXYZ = new Vector3(minX, minY, minZ);
		MaxXYZ = new Vector3(maxX, maxY, maxZ);
	}

	public static AxisAlignedBoundingBox Intersection(AxisAlignedBoundingBox boundsA, AxisAlignedBoundingBox boundsB)
	{
		if (true)
		{
		}
		Vector3 minXYZ = new Vector3(Math.Max(boundsA.MinXYZ.X, boundsB.MinXYZ.X), Math.Max(boundsA.MinXYZ.Y, boundsB.MinXYZ.Y), Math.Max(boundsA.MinXYZ.Z, boundsB.MinXYZ.Z));
		return new AxisAlignedBoundingBox(maxXYZ: new Vector3(Math.Max(minXYZ.X, Math.Min(boundsA.MaxXYZ.X, boundsB.MaxXYZ.X)), Math.Max(minXYZ.Y, Math.Min(boundsA.MaxXYZ.Y, boundsB.MaxXYZ.Y)), Math.Max(minXYZ.Z, Math.Min(boundsA.MaxXYZ.Z, boundsB.MaxXYZ.Z))), minXYZ: minXYZ);
	}

	public static AxisAlignedBoundingBox Union(AxisAlignedBoundingBox bounds, Vector3 vertex)
	{
		Vector3 zero = Vector3.Zero;
		zero.X = Math.Min(bounds.MinXYZ.X, vertex.X);
		zero.Y = Math.Min(bounds.MinXYZ.Y, vertex.Y);
		zero.Z = Math.Min(bounds.MinXYZ.Z, vertex.Z);
		Vector3 zero2 = Vector3.Zero;
		zero2.X = Math.Max(bounds.MaxXYZ.X, vertex.X);
		zero2.Y = Math.Max(bounds.MaxXYZ.Y, vertex.Y);
		zero2.Z = Math.Max(bounds.MaxXYZ.Z, vertex.Z);
		AxisAlignedBoundingBox result = new AxisAlignedBoundingBox(zero, zero2);
		if (true)
		{
		}
		return result;
	}

	public void Clamp(ref Vector3 positionToClamp)
	{
		switch (0)
		{
		}
		bool flag4 = default;
		bool flag6 = default;
		bool flag5 = default;
		bool flag3 = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = positionToClamp.X < MinXYZ.X;
			int num = 17;
			while (true)
			{
				switch (num)
				{
				case 17:
					if (flag)
					{
						num = 2;
						continue;
					}
					flag4 = positionToClamp.X > MaxXYZ.X;
					num = 10;
					continue;
				case 5:
				case 11:
					flag6 = positionToClamp.Z < MinXYZ.Z;
					num = 1;
					continue;
				case 1:
					if (flag6)
					{
						num = 6;
						continue;
					}
					flag5 = positionToClamp.Z > MaxXYZ.Z;
					num = 12;
					continue;
				case 13:
					if (flag3)
					{
						num = 14;
						continue;
					}
					goto case 5;
				case 10:
					if (flag4)
					{
						num = 8;
						continue;
					}
					goto case 0;
				case 12:
					if (flag5)
					{
						num = 9;
						continue;
					}
					return;
				case 2:
					positionToClamp.X = MinXYZ.X;
					num = 15;
					continue;
				case 6:
					positionToClamp.Z = MinXYZ.Z;
					num = 7;
					continue;
				case 7:
					return;
				case 9:
					positionToClamp.Z = MaxXYZ.Z;
					num = 16;
					continue;
				case 16:
					return;
				case 4:
					positionToClamp.Y = MinXYZ.Y;
					num = 5;
					continue;
				case 8:
					positionToClamp.X = MaxXYZ.X;
					num = 0;
					continue;
				case 14:
					if (true)
					{
					}
					positionToClamp.Y = MaxXYZ.Y;
					num = 11;
					continue;
				case 0:
				case 15:
					flag2 = positionToClamp.Y < MinXYZ.Y;
					num = 3;
					continue;
				case 3:
					if (!flag2)
					{
						flag3 = positionToClamp.Y > MaxXYZ.Y;
						num = 13;
					}
					else
					{
						num = 4;
					}
					continue;
				}
				break;
			}
		}
	}

	public bool Contains(double x, double y, double z, double errorRange = 0.001)
	{
		if (true)
		{
		}
		return Contains(new Vector3(x, y, z), errorRange);
	}

	public bool Contains(Vector3 position, double errorRange = 0.001)
	{
		bool result = default;
		bool flag = default;
		while (true)
		{
			int num = 13;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 13:
					if (MinXYZ.X <= position.X + errorRange)
					{
						num = 11;
						continue;
					}
					goto IL_01a7;
				case 7:
					result = true;
					num = 8;
					continue;
				case 12:
					num = 0;
					continue;
				case 0:
					if (MinXYZ.Z <= position.Z + errorRange)
					{
						num = 6;
						continue;
					}
					goto IL_01a7;
				case 11:
					num = 1;
					continue;
				case 1:
					if (MaxXYZ.X >= position.X - errorRange)
					{
						num = 15;
						continue;
					}
					goto IL_01a7;
				case 15:
					num = 10;
					continue;
				case 10:
					if (MinXYZ.Y <= position.Y + errorRange)
					{
						num = 14;
						continue;
					}
					goto IL_01a7;
				case 14:
					num = 3;
					continue;
				case 3:
					if (MaxXYZ.Y >= position.Y - errorRange)
					{
						num = 12;
						continue;
					}
					goto IL_01a7;
				case 6:
					num = 4;
					continue;
				case 4:
					if (true)
					{
					}
					num2 = ((MaxXYZ.Z >= position.Z - errorRange) ? 1 : 0);
					goto IL_0185;
				case 5:
					if (!flag)
					{
						result = false;
						num = 2;
					}
					else
					{
						num = 7;
					}
					continue;
				case 9:
					num2 = 0;
					goto IL_0185;
				case 2:
				case 8:
					{
						return result;
					}
					IL_01a7:
					num = 9;
					continue;
					IL_0185:
					flag = (byte)num2 != 0;
					num = 5;
					continue;
				}
				break;
			}
		}
	}

	public bool Contains(AxisAlignedBoundingBox bounds)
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
					if (MinXYZ.X <= bounds.MinXYZ.X)
					{
						num = 6;
						continue;
					}
					goto IL_01b1;
				case 13:
					result = true;
					num = 15;
					continue;
				case 7:
					num = 9;
					continue;
				case 9:
					if (MinXYZ.Z <= bounds.MinXYZ.Z)
					{
						num = 1;
						continue;
					}
					goto IL_01b1;
				case 6:
					num = 2;
					continue;
				case 2:
					if (MaxXYZ.X >= bounds.MaxXYZ.X)
					{
						num = 3;
						continue;
					}
					goto IL_01b1;
				case 3:
					num = 12;
					continue;
				case 12:
					if (MinXYZ.Y <= bounds.MinXYZ.Y)
					{
						num = 4;
						continue;
					}
					goto IL_01b1;
				case 4:
					num = 14;
					continue;
				case 14:
					if (MaxXYZ.Y >= bounds.MaxXYZ.Y)
					{
						num = 7;
						continue;
					}
					goto IL_01b1;
				case 1:
					num = 11;
					continue;
				case 11:
					num2 = ((MaxXYZ.Z >= bounds.MaxXYZ.Z) ? 1 : 0);
					goto IL_018f;
				case 0:
					if (!flag)
					{
						result = false;
						num = 10;
					}
					else
					{
						num = 13;
					}
					continue;
				case 5:
					if (true)
					{
					}
					num2 = 0;
					goto IL_018f;
				case 10:
				case 15:
					{
						return result;
					}
					IL_01b1:
					num = 5;
					continue;
					IL_018f:
					flag = (byte)num2 != 0;
					num = 0;
					continue;
				}
				break;
			}
		}
	}

	public override string ToString()
	{
		int a_ = 0;
		string result = string.Format(Vector3FloatEx.b("ꋎ룐뷒\uf5d4곖\ue9d8ꛚ\ufddc\uf2de쇠転蓤鿦짨郪\udcec鋮", a_), MinXYZ, MaxXYZ);
		if (true)
		{
		}
		return result;
	}

	private bool ᜀ(double A_0, double A_1)
	{
		bool result = default;
		while (true)
		{
			if (true)
			{
			}
			int num = 1;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 1:
					num = (double.IsNaN(A_0) ? 2 : 0);
					continue;
				case 0:
					num = 3;
					continue;
				case 3:
					num2 = ((Math.Abs(A_0) < A_1) ? 1 : 0);
					goto IL_005d;
				case 2:
					num2 = 0;
					goto IL_005d;
				case 4:
					{
						return result;
					}
					IL_005d:
					result = (byte)num2 != 0;
					num = 4;
					continue;
				}
				break;
			}
		}
	}

	private bool ᜀ(Vector3 A_0, double A_1)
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
					if (ᜀ(A_0.X, A_1))
					{
						num = 6;
						continue;
					}
					goto IL_0046;
				case 4:
					num2 = 0;
					goto IL_0094;
				case 0:
					num = 3;
					continue;
				case 3:
					num2 = (ᜀ(A_0.Z, A_1) ? 1 : 0);
					goto IL_0094;
				case 6:
					num = 5;
					continue;
				case 5:
					if (ᜀ(A_0.Y, A_1))
					{
						if (true)
						{
						}
						num = 0;
						continue;
					}
					goto IL_0046;
				case 1:
					{
						return result;
					}
					IL_0046:
					num = 4;
					continue;
					IL_0094:
					result = (byte)num2 != 0;
					num = 1;
					continue;
				}
				break;
			}
		}
	}

	public bool Valid(double largestPossibleValue)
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
					num = ((!ᜀ(MinXYZ, largestPossibleValue)) ? 3 : 0);
					continue;
				case 0:
					num = 1;
					continue;
				case 1:
					num2 = (ᜀ(MaxXYZ, largestPossibleValue) ? 1 : 0);
					goto IL_0060;
				case 3:
					num2 = 0;
					goto IL_0060;
				case 4:
					{
						return result;
					}
					IL_0060:
					result = (byte)num2 != 0;
					if (true)
					{
					}
					num = 4;
					continue;
				}
				break;
			}
		}
	}
}
