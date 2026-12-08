using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace MatterLib;

public struct Plane
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜀ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Vector3 ᜁ;

	private const double ᜂ = 1E-09;

	public double DistanceFromOrigin
	{
		[CompilerGenerated]
		get
		{
			return ᜀ;
		}
		[CompilerGenerated]
		set
		{
			ᜀ = value;
		}
	}

	public Vector3 Normal
	{
		[CompilerGenerated]
		get
		{
			return ᜁ;
		}
		[CompilerGenerated]
		set
		{
			ᜁ = value;
		}
	}

	public double this[int index]
	{
		get
		{
			switch (0)
			{
			}
			double result = default;
			while (true)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 0:
						if ((uint)index > 2u)
						{
							num = 3;
							continue;
						}
						result = Normal[index];
						num = 4;
						continue;
					case 2:
						result = DistanceFromOrigin;
						num = 1;
						continue;
					case 4:
						if (1 == 0)
						{
						}
						goto case 1;
					case 3:
						num = 2;
						continue;
					case 1:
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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 2:
					{
						if ((uint)index > 2u)
						{
							num = 3;
							continue;
						}
						Vector3 normal = Normal;
						normal[index] = value;
						Normal = normal;
						num = 0;
						continue;
					}
					case 4:
						DistanceFromOrigin = value;
						num = 1;
						continue;
					case 1:
						return;
					case 0:
						return;
					case 3:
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

	public Plane(Vector3 planeNormal, double distanceFromOrigin)
	{
		Normal = planeNormal.GetNormal();
		DistanceFromOrigin = distanceFromOrigin;
	}

	public Plane(Vector3 point0, Vector3 point1, Vector3 point2)
	{
		Normal = (point1 - point0).Cross(point2 - point0).GetNormal();
		DistanceFromOrigin = Normal.Dot(point0);
	}

	public Plane(Vector3Float point0, Vector3Float point1, Vector3Float point2)
	{
		Normal = new Vector3((point1 - point0).Cross(point2 - point0).GetNormal());
		DistanceFromOrigin = Normal.Dot(new Vector3(point0));
	}

	public override string ToString()
	{
		int a_ = 10;
		if (true)
		{
		}
		return string.Format(Vector3FloatEx.b("鷘\ue1daꛜ\uefde\udbe0폢쯤쓦쫨죪郬쿮\ua7f0짲跴賶죸쇺췼퇾∀\u2002☄稆┈⬊琌琎⌐⤒└㤖㨘㠚㸜戞ഠ\u0322弤尦ᨨᄪᴬĮሰ\u1032ᘴ䨶", a_), DistanceFromOrigin, Normal.X, Normal.Y, Normal.Z);
	}

	public bool CrossedBy(AxisAlignedBoundingBox aabb, double error = 0.001)
	{
		if (true)
		{
		}
		Vector3 center = aabb.Center;
		Vector3 vector = aabb.MaxXYZ - center;
		double num = vector.X * Math.Abs(Normal.X) + vector.Y * Math.Abs(Normal.Y) + vector.Z * Math.Abs(Normal.Z);
		double value = Normal.Dot(center) - DistanceFromOrigin;
		return Math.Abs(value) <= num + error;
	}

	public Plane(Vector3 planeNormal, Vector3 pointOnPlane)
	{
		Normal = planeNormal.GetNormal();
		DistanceFromOrigin = planeNormal.Dot(pointOnPlane);
	}

	public override bool Equals(object obj)
	{
		bool result = default;
		while (true)
		{
			bool flag = !(obj is Plane);
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flag)
					{
						num = 3;
						continue;
					}
					result = Equals((Plane)obj);
					num = 1;
					continue;
				case 1:
					if (1 == 0)
					{
					}
					goto case 0;
				case 3:
					result = false;
					num = 0;
					continue;
				case 0:
					return result;
				}
				break;
			}
		}
	}

	public bool Equals(Plane otherPlane, double distanceErrorValue = 0.01, double normalErrorValue = 0.0001)
	{
		bool result = default;
		Vector3 normal = default;
		bool flag = default;
		while (true)
		{
			int num = 3;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 3:
					if (DistanceFromOrigin < otherPlane.DistanceFromOrigin + distanceErrorValue)
					{
						num = 4;
						continue;
					}
					goto IL_006c;
				case 1:
					result = true;
					if (true)
					{
					}
					num = 8;
					continue;
				case 6:
					num2 = 0;
					goto IL_00cf;
				case 4:
					num = 2;
					continue;
				case 2:
					if (DistanceFromOrigin > otherPlane.DistanceFromOrigin - distanceErrorValue)
					{
						num = 0;
						continue;
					}
					goto IL_006c;
				case 0:
					normal = Normal;
					num = 7;
					continue;
				case 7:
					num2 = (normal.Equals(otherPlane.Normal, normalErrorValue) ? 1 : 0);
					goto IL_00cf;
				case 5:
					if (!flag)
					{
						result = false;
						num = 9;
					}
					else
					{
						num = 1;
					}
					continue;
				case 8:
				case 9:
					{
						return result;
					}
					IL_006c:
					num = 6;
					continue;
					IL_00cf:
					flag = (byte)num2 != 0;
					num = 5;
					continue;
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
		return new global::ᜱ<double, double, double, double>(DistanceFromOrigin, Normal.X, Normal.Y, Normal.Z).GetHashCode();
	}

	public static bool operator ==(Plane left, Plane right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(Plane left, Plane right)
	{
		bool result = !left.Equals(right);
		if (true)
		{
		}
		return result;
	}

	public double GetDistanceFromPlane(Vector3Float positionToCheck)
	{
		return GetDistanceFromPlane(new Vector3(positionToCheck));
	}

	public double GetDistanceFromPlane(Vector3 positionToCheck)
	{
		if (true)
		{
		}
		double num = Normal.Dot(positionToCheck);
		return num - DistanceFromOrigin;
	}

	public bool ClipLine(ref Vector3 startPoint, ref Vector3 endPoint)
	{
		switch (0)
		{
		}
		bool flag2 = default;
		bool flag3 = default;
		bool result = default;
		while (true)
		{
			double distanceFromPlane = GetDistanceFromPlane(startPoint);
			double distanceFromPlane2 = GetDistanceFromPlane(endPoint);
			bool flag = distanceFromPlane < 0.0;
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
					flag2 = distanceFromPlane2 < 0.0;
					num = 6;
					continue;
				case 8:
				{
					Vector3 vector3 = endPoint - startPoint;
					double length2 = vector3.Length;
					Vector3 vector4 = vector3 / length2;
					double num3 = distanceFromPlane2 / (distanceFromPlane - distanceFromPlane2);
					endPoint += vector4 * (length2 * num3);
					num = 0;
					continue;
				}
				case 2:
					flag3 = distanceFromPlane2 < 0.0;
					num = 3;
					continue;
				case 3:
					if (!flag3)
					{
						Vector3 vector = startPoint - endPoint;
						double length = vector.Length;
						Vector3 vector2 = vector / length;
						double num2 = distanceFromPlane / (distanceFromPlane2 - distanceFromPlane);
						startPoint += vector2 * (length * num2);
						num = 9;
					}
					else
					{
						num = 5;
					}
					continue;
				case 0:
				case 9:
					result = true;
					num = 4;
					continue;
				case 5:
					result = false;
					num = 1;
					continue;
				case 1:
					if (1 == 0)
					{
					}
					goto case 4;
				case 6:
					if (flag2)
					{
						num = 8;
						continue;
					}
					goto case 0;
				case 4:
					return result;
				}
				break;
			}
		}
	}

	public Plane Transform(Matrix4X4 matrix)
	{
		return Transform(this, matrix);
	}

	public static Plane Transform(Plane inputPlane, Matrix4X4 matrix)
	{
		if (true)
		{
		}
		Vector3 normal = inputPlane.Normal;
		double distanceFromOrigin = inputPlane.DistanceFromOrigin;
		Plane result = default;
		result.Normal = normal.TransformVector(matrix).GetNormal();
		Vector3 vec = normal * distanceFromOrigin;
		Vector3 right = vec.Transform(matrix);
		result.DistanceFromOrigin = result.Normal.Dot(right);
		return result;
	}

	public double GetDistanceToIntersection(Ray ray, out bool inFront)
	{
		switch (0)
		{
		}
		bool flag2 = default;
		double result = default;
		bool flag = default;
		while (true)
		{
			inFront = false;
			double num = Normal.Dot(ray.directionNormal);
			int num2 = 3;
			while (true)
			{
				int num3;
				switch (num2)
				{
				case 3:
					num2 = ((!(num < 1E-09)) ? 8 : 6);
					continue;
				case 9:
					if (true)
					{
					}
					if (flag2)
					{
						num2 = 4;
						continue;
					}
					goto case 2;
				case 7:
					result = double.PositiveInfinity;
					num2 = 1;
					continue;
				case 8:
					num3 = 0;
					goto IL_012f;
				case 2:
					result = (DistanceFromOrigin - Normal.Dot(ray.origin)) / num;
					num2 = 5;
					continue;
				case 6:
					num2 = 0;
					continue;
				case 0:
					num3 = ((num > -1E-09) ? 1 : 0);
					goto IL_012f;
				case 4:
					inFront = true;
					num2 = 2;
					continue;
				case 10:
					if (!flag)
					{
						flag2 = num < 0.0;
						num2 = 9;
					}
					else
					{
						num2 = 7;
					}
					continue;
				case 1:
				case 5:
					{
						return result;
					}
					IL_012f:
					flag = (byte)num3 != 0;
					num2 = 10;
					continue;
				}
				break;
			}
		}
	}

	public double GetDistanceToIntersection(Vector3 pointOnLine, Vector3 lineDirection)
	{
		switch (0)
		{
		}
		double result = default;
		bool flag = default;
		while (true)
		{
			double num = Normal.Dot(lineDirection);
			int num2 = 4;
			while (true)
			{
				int num4;
				switch (num2)
				{
				case 4:
					if (num < 1E-09)
					{
						if (true)
						{
						}
						num2 = 3;
					}
					else
					{
						num2 = 2;
					}
					continue;
				case 1:
					result = double.PositiveInfinity;
					num2 = 5;
					continue;
				case 2:
					num4 = 0;
					goto IL_00d2;
				case 3:
					num2 = 7;
					continue;
				case 7:
					num4 = ((num > -1E-09) ? 1 : 0);
					goto IL_00d2;
				case 6:
					if (!flag)
					{
						double num3 = Normal.Dot(pointOnLine);
						result = (DistanceFromOrigin - num3) / num;
						num2 = 0;
					}
					else
					{
						num2 = 1;
					}
					continue;
				case 0:
				case 5:
					{
						return result;
					}
					IL_00d2:
					flag = (byte)num4 != 0;
					num2 = 6;
					continue;
				}
				break;
			}
		}
	}

	public bool RayHitPlane(Ray ray, out double distanceToHit, out bool hitFrontOfPlane)
	{
		switch (0)
		{
		}
		double num3 = default;
		bool flag3 = default;
		bool result = default;
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			distanceToHit = double.PositiveInfinity;
			hitFrontOfPlane = false;
			double num = Normal.Dot(ray.directionNormal);
			int num2 = 6;
			while (true)
			{
				int num4;
				switch (num2)
				{
				case 6:
					num2 = ((!(num < 1E-09)) ? 2 : 7);
					continue;
				case 5:
				{
					double num5 = Normal.Dot(ray.origin);
					num3 = DistanceFromOrigin - num5;
					bool flag4 = num3 < 0.0;
					bool flag5 = flag4 == hitFrontOfPlane;
					flag3 = !flag5;
					num2 = 4;
					continue;
				}
				case 4:
					if (flag3)
					{
						num2 = 8;
						continue;
					}
					distanceToHit = num3 / num;
					result = true;
					num2 = 12;
					continue;
				case 8:
					if (true)
					{
					}
					result = false;
					num2 = 13;
					continue;
				case 3:
					if (flag2)
					{
						num2 = 0;
						continue;
					}
					goto case 5;
				case 2:
					num4 = 0;
					goto IL_019d;
				case 7:
					num2 = 1;
					continue;
				case 1:
					num4 = ((num > -1E-09) ? 1 : 0);
					goto IL_019d;
				case 0:
					hitFrontOfPlane = true;
					num2 = 5;
					continue;
				case 10:
					result = false;
					num2 = 9;
					continue;
				case 11:
					if (!flag)
					{
						flag2 = num < 0.0;
						num2 = 3;
					}
					else
					{
						num2 = 10;
					}
					continue;
				case 9:
				case 12:
				case 13:
					{
						return result;
					}
					IL_019d:
					flag = (byte)num4 != 0;
					num2 = 11;
					continue;
				}
				break;
			}
		}
	}

	public void Normalize()
	{
		Normalize(ref this);
	}

	public static void Normalize(ref Plane plane)
	{
		if (true)
		{
		}
		double length = plane.Normal.Length;
		plane.Normal /= length;
		plane.DistanceFromOrigin /= length;
	}

	public bool LineHitPlane(Vector3 start, Vector3 end, out Vector3 intersectionPosition)
	{
		switch (0)
		{
		}
		double num3 = default;
		bool flag3 = default;
		bool result = default;
		bool flag2 = default;
		while (true)
		{
			if (true)
			{
			}
			double num = Normal.Dot(start);
			bool flag = num == 0.0;
			int num2 = 11;
			while (true)
			{
				int num4;
				switch (num2)
				{
				case 11:
					if (flag)
					{
						num2 = 15;
						continue;
					}
					num3 = Normal.Dot(end);
					flag3 = num3 == 0.0;
					num2 = 12;
					continue;
				case 18:
					num4 = 1;
					goto IL_01f8;
				case 4:
					num2 = 1;
					continue;
				case 1:
					num4 = ((num3 < 0.0) ? 1 : 0);
					goto IL_01f8;
				case 13:
					intersectionPosition = end;
					result = true;
					num2 = 14;
					continue;
				case 6:
				{
					Vector3 normal = (end - start).GetNormal();
					double num5 = num - DistanceFromOrigin;
					double num6 = num3 - DistanceFromOrigin;
					double num7 = num6 - num5;
					double num8 = num5 / num7;
					intersectionPosition = start + normal * num8;
					result = true;
					num2 = 3;
					continue;
				}
				case 12:
					num2 = ((!flag3) ? 16 : 13);
					continue;
				case 5:
					num2 = 8;
					continue;
				case 8:
					num2 = ((!(num > 0.0)) ? 9 : 4);
					continue;
				case 16:
					if (num < 0.0)
					{
						num2 = 2;
						continue;
					}
					goto case 5;
				case 0:
					if (!flag2)
					{
						intersectionPosition = Vector3.PositiveInfinity;
						result = false;
						num2 = 17;
					}
					else
					{
						num2 = 6;
					}
					continue;
				case 9:
					num4 = 0;
					goto IL_01f8;
				case 15:
					intersectionPosition = start;
					result = true;
					num2 = 10;
					continue;
				case 2:
					num2 = 7;
					continue;
				case 7:
					num2 = ((!(num3 > 0.0)) ? 5 : 18);
					continue;
				case 3:
				case 10:
				case 14:
				case 17:
					{
						return result;
					}
					IL_01f8:
					flag2 = (byte)num4 != 0;
					num2 = 0;
					continue;
				}
				break;
			}
		}
	}
}
