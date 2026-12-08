using System;

namespace MatterLib;

public class Ray
{
	public enum Sign
	{
		negative = 1,
		positive = 0
	}

	public static double sameSurfaceOffset = 1E-05;

	public Vector3 origin;

	public Vector3 directionNormal;

	public double minDistanceToConsider;

	public double maxDistanceToConsider;

	public Vector3 oneOverDirection;

	public bool isShadowRay;

	public IntersectionType intersectionType;

	public Sign[] sign = new Sign[3];

	public Ray(Vector3 origin, Vector3 directionNormal, double minDistanceToConsider = 0.0, double maxDistanceToConsider = double.PositiveInfinity, IntersectionType intersectionType = IntersectionType.FrontFace)
	{
		this.origin = origin;
		this.directionNormal = directionNormal;
		this.minDistanceToConsider = minDistanceToConsider;
		this.maxDistanceToConsider = maxDistanceToConsider;
		this.intersectionType = intersectionType;
		oneOverDirection = 1.0 / directionNormal;
		sign[0] = ((oneOverDirection.X < 0.0) ? Sign.negative : Sign.positive);
		sign[1] = ((oneOverDirection.Y < 0.0) ? Sign.negative : Sign.positive);
		sign[2] = ((oneOverDirection.Z < 0.0) ? Sign.negative : Sign.positive);
	}

	public Ray(Ray rayToCopy)
	{
		origin = rayToCopy.origin;
		directionNormal = rayToCopy.directionNormal;
		minDistanceToConsider = rayToCopy.minDistanceToConsider;
		maxDistanceToConsider = rayToCopy.maxDistanceToConsider;
		oneOverDirection = rayToCopy.oneOverDirection;
		isShadowRay = rayToCopy.isShadowRay;
		intersectionType = rayToCopy.intersectionType;
		sign[0] = rayToCopy.sign[0];
		sign[1] = rayToCopy.sign[1];
		sign[2] = rayToCopy.sign[2];
	}

	public static Ray Transform(Ray ray, Matrix4X4 matrix)
	{
		if (true)
		{
		}
		Vector3 vector = ray.origin.TransformPosition(matrix);
		Vector3 vector2 = ray.directionNormal.TransformVector(matrix);
		return new Ray(vector, vector2, ray.minDistanceToConsider, ray.maxDistanceToConsider, ray.intersectionType);
	}

	public bool Intersect(AxisAlignedBoundingBox bounds, out double minDistFound, out double maxDistFound, out int minAxis, out int maxAxis)
	{
		switch (0)
		{
		}
		bool flag6 = default;
		bool flag3 = default;
		bool result = default;
		double num5 = default;
		double num6 = default;
		bool flag5 = default;
		bool flag4 = default;
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			minAxis = 0;
			maxAxis = 0;
			minDistFound = (bounds[(int)sign[0]].X - origin.X) * oneOverDirection.X;
			maxDistFound = (bounds[(int)(1 - sign[0])].X - origin.X) * oneOverDirection.X;
			double num = (bounds[(int)sign[1]].Y - origin.Y) * oneOverDirection.Y;
			double num2 = (bounds[(int)(1 - sign[1])].Y - origin.Y) * oneOverDirection.Y;
			int num3 = 7;
			while (true)
			{
				int num8;
				int num4;
				int num7;
				bool flag7;
				switch (num3)
				{
				case 7:
					num3 = ((minDistFound > num2) ? 6 : 22);
					continue;
				case 1:
					flag6 = num2 < maxDistFound;
					num3 = 10;
					continue;
				case 10:
					if (flag6)
					{
						num3 = 16;
						continue;
					}
					goto case 35;
				case 14:
					minAxis = 1;
					minDistFound = num;
					num3 = 1;
					continue;
				case 25:
					if (flag3)
					{
						num3 = 18;
						continue;
					}
					goto case 5;
				case 22:
					num3 = 24;
					continue;
				case 24:
					num8 = ((num > maxDistFound) ? 1 : 0);
					goto IL_037d;
				case 12:
					result = false;
					num3 = 28;
					continue;
				case 34:
					num3 = 32;
					continue;
				case 32:
					num4 = ((num5 > maxDistFound) ? 1 : 0);
					goto IL_03a0;
				case 29:
					if (true)
					{
					}
					num3 = 17;
					continue;
				case 17:
					num7 = ((maxDistFound > minDistanceToConsider) ? 1 : 0);
					goto IL_0443;
				case 4:
					num4 = 1;
					goto IL_03a0;
				case 31:
					result = false;
					num3 = 20;
					continue;
				case 6:
					num8 = 1;
					goto IL_037d;
				case 11:
					num7 = 1;
					goto IL_0443;
				case 35:
					num5 = (bounds[(int)sign[2]].Z - origin.Z) * oneOverDirection.Z;
					num6 = (bounds[(int)(1 - sign[2])].Z - origin.Z) * oneOverDirection.Z;
					num3 = 21;
					continue;
				case 21:
					num3 = ((!(minDistFound > num6)) ? 34 : 4);
					continue;
				case 26:
					if (flag5)
					{
						num3 = 14;
						continue;
					}
					goto case 1;
				case 30:
					num3 = 33;
					continue;
				case 33:
					num3 = ((!(maxDistFound < maxDistanceToConsider)) ? 9 : 29);
					continue;
				case 27:
					if (!flag4)
					{
						flag5 = num > minDistFound;
						num3 = 26;
					}
					else
					{
						num3 = 31;
					}
					continue;
				case 23:
					if (!flag2)
					{
						flag3 = num5 > minDistFound;
						num3 = 25;
					}
					else
					{
						num3 = 12;
					}
					continue;
				case 0:
					num3 = 2;
					continue;
				case 2:
					if (minDistFound < maxDistanceToConsider)
					{
						num3 = 8;
						continue;
					}
					goto case 30;
				case 18:
					minAxis = 2;
					minDistFound = num5;
					num3 = 5;
					continue;
				case 9:
					num7 = 0;
					goto IL_0443;
				case 8:
					num3 = 19;
					continue;
				case 19:
					num3 = ((!(minDistFound > minDistanceToConsider)) ? 30 : 11);
					continue;
				case 15:
					maxAxis = 2;
					maxDistFound = num6;
					num3 = 0;
					continue;
				case 16:
					maxAxis = 1;
					maxDistFound = num2;
					num3 = 35;
					continue;
				case 5:
					flag = num6 < maxDistFound;
					num3 = 3;
					continue;
				case 3:
					if (flag)
					{
						num3 = 15;
						continue;
					}
					goto case 0;
				case 13:
				case 20:
				case 28:
					{
						return result;
					}
					IL_03a0:
					flag2 = (byte)num4 != 0;
					num3 = 23;
					continue;
					IL_037d:
					flag4 = (byte)num8 != 0;
					num3 = 27;
					continue;
					IL_0443:
					flag7 = (byte)num7 != 0;
					result = flag7;
					num3 = 13;
					continue;
				}
				break;
			}
		}
	}

	public RayHitInfo GetClosestIntersection(AxisAlignedBoundingBox bounds)
	{
		switch (0)
		{
		}
		Vector3 normalAtHit2 = default;
		Vector3 normalAtHit = default;
		bool flag3 = default;
		RayHitInfo result = default;
		bool flag6 = default;
		bool flag5 = default;
		bool flag4 = default;
		bool flag2 = default;
		while (true)
		{
			RayHitInfo rayHitInfo = new RayHitInfo();
			bool flag = Intersect(bounds, out var minDistFound, out var maxDistFound, out var minAxis, out var _);
			int num = 7;
			while (true)
			{
				int num2;
				int num3;
				switch (num)
				{
				case 7:
					if (flag)
					{
						num = 3;
						continue;
					}
					goto case 2;
				case 28:
					normalAtHit2[minAxis] = ((sign[minAxis] == Sign.negative) ? 1 : (-1));
					rayHitInfo.NormalAtHit = normalAtHit2;
					rayHitInfo.DistanceToHit = minDistFound;
					num = 29;
					continue;
				case 25:
					num2 = 0;
					goto IL_02f2;
				case 12:
					num = 23;
					continue;
				case 23:
					num3 = ((minDistFound < maxDistanceToConsider) ? 1 : 0);
					goto IL_0249;
				case 13:
					normalAtHit[minAxis] = ((sign[minAxis] == Sign.negative) ? 1 : (-1));
					rayHitInfo.NormalAtHit = normalAtHit;
					rayHitInfo.DistanceToHit = maxDistFound;
					num = 8;
					continue;
				case 14:
					num = ((maxDistFound > minDistanceToConsider) ? 16 : 25);
					continue;
				case 5:
					rayHitInfo.HitType = IntersectionType.FrontFace;
					flag3 = isShadowRay;
					num = 11;
					continue;
				case 11:
					if (!flag3)
					{
						rayHitInfo.ClosestHitObject = bounds;
						rayHitInfo.HitPosition = origin + directionNormal * minDistFound;
						normalAtHit2 = default;
						num = 28;
					}
					else
					{
						num = 20;
					}
					continue;
				case 6:
				case 26:
					num = 2;
					continue;
				case 2:
					result = rayHitInfo;
					num = 9;
					continue;
				case 27:
					if (flag6)
					{
						num = 5;
						continue;
					}
					goto case 29;
				case 16:
					num = 21;
					continue;
				case 21:
					num2 = ((maxDistFound < maxDistanceToConsider) ? 1 : 0);
					goto IL_02f2;
				case 22:
					num = 1;
					continue;
				case 1:
					num = ((!(minDistFound > minDistanceToConsider)) ? 17 : 12);
					continue;
				case 20:
					result = rayHitInfo;
					num = 18;
					continue;
				case 17:
					num3 = 0;
					goto IL_0249;
				case 24:
					if (flag5)
					{
						num = 10;
						continue;
					}
					goto case 8;
				case 10:
					rayHitInfo.HitType = IntersectionType.BackFace;
					flag4 = isShadowRay;
					num = 19;
					continue;
				case 19:
					if (!flag4)
					{
						rayHitInfo.ClosestHitObject = bounds;
						rayHitInfo.HitPosition = origin + directionNormal * maxDistFound;
						normalAtHit = default;
						num = 13;
					}
					else
					{
						num = 0;
					}
					continue;
				case 0:
					if (true)
					{
					}
					result = rayHitInfo;
					num = 15;
					continue;
				case 8:
					num = 6;
					continue;
				case 3:
					flag2 = intersectionType == IntersectionType.FrontFace;
					num = 4;
					continue;
				case 4:
					num = (flag2 ? 22 : 14);
					continue;
				case 29:
					num = 26;
					continue;
				case 9:
				case 15:
				case 18:
					{
						return result;
					}
					IL_02f2:
					flag5 = (byte)num2 != 0;
					num = 24;
					continue;
					IL_0249:
					flag6 = (byte)num3 != 0;
					num = 27;
					continue;
				}
				break;
			}
		}
	}

	public bool Intersection(AxisAlignedBoundingBox bounds)
	{
		switch (0)
		{
		}
		bool flag3 = default;
		double num6 = default;
		bool flag7 = default;
		double num10 = default;
		bool flag4 = default;
		bool flag5 = default;
		bool result = default;
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			double num = (bounds[(int)sign[0]].X - origin.X) * oneOverDirection.X;
			double num2 = (bounds[(int)(1 - sign[0])].X - origin.X) * oneOverDirection.X;
			double num3 = (bounds[(int)sign[1]].Y - origin.Y) * oneOverDirection.Y;
			double num4 = (bounds[(int)(1 - sign[1])].Y - origin.Y) * oneOverDirection.Y;
			int num5 = 3;
			while (true)
			{
				int num7;
				int num9;
				int num8;
				bool flag6;
				switch (num5)
				{
				case 3:
					num5 = ((num > num4) ? 5 : 18);
					continue;
				case 25:
					if (flag3)
					{
						num5 = 23;
						continue;
					}
					goto case 7;
				case 10:
					num5 = 26;
					continue;
				case 26:
					num7 = ((num2 > minDistanceToConsider) ? 1 : 0);
					goto IL_02a2;
				case 11:
					num9 = 1;
					goto IL_037c;
				case 29:
					num2 = num4;
					num5 = 27;
					continue;
				case 5:
					num8 = 1;
					goto IL_02e1;
				case 23:
					num = num6;
					num5 = 7;
					continue;
				case 13:
					flag7 = num4 < num2;
					num5 = 0;
					continue;
				case 0:
					if (flag7)
					{
						num5 = 29;
						continue;
					}
					goto case 27;
				case 27:
					num6 = (bounds[(int)sign[2]].Z - origin.Z) * oneOverDirection.Z;
					num10 = (bounds[(int)(1 - sign[2])].Z - origin.Z) * oneOverDirection.Z;
					num5 = 30;
					continue;
				case 30:
					num5 = ((!(num > num10)) ? 12 : 11);
					continue;
				case 12:
					num5 = 19;
					continue;
				case 19:
					num9 = ((num6 > num2) ? 1 : 0);
					goto IL_037c;
				case 18:
					num5 = 17;
					continue;
				case 17:
					num8 = ((num3 > num2) ? 1 : 0);
					goto IL_02e1;
				case 15:
					if (flag4)
					{
						num5 = 9;
						continue;
					}
					flag5 = num3 > num;
					num5 = 24;
					continue;
				case 24:
					if (flag5)
					{
						num5 = 8;
						continue;
					}
					goto case 13;
				case 20:
					num2 = num10;
					num5 = 6;
					continue;
				case 6:
					num5 = 1;
					continue;
				case 1:
					num5 = ((!(num < maxDistanceToConsider)) ? 21 : 10);
					continue;
				case 28:
					result = false;
					num5 = 4;
					continue;
				case 22:
					if (!flag2)
					{
						flag3 = num6 > num;
						num5 = 25;
					}
					else
					{
						num5 = 28;
					}
					continue;
				case 21:
					if (true)
					{
					}
					num7 = 0;
					goto IL_02a2;
				case 9:
					result = false;
					num5 = 2;
					continue;
				case 8:
					num = num3;
					num5 = 13;
					continue;
				case 7:
					flag = num10 < num2;
					num5 = 14;
					continue;
				case 14:
					if (flag)
					{
						num5 = 20;
						continue;
					}
					goto case 6;
				case 2:
				case 4:
				case 16:
					{
						return result;
					}
					IL_02e1:
					flag4 = (byte)num8 != 0;
					num5 = 15;
					continue;
					IL_037c:
					flag2 = (byte)num9 != 0;
					num5 = 22;
					continue;
					IL_02a2:
					flag6 = (byte)num7 != 0;
					result = flag6;
					num5 = 16;
					continue;
				}
				break;
			}
		}
	}

	public void PerturbDirection(Random random)
	{
		if (true)
		{
		}
		directionNormal.X += 1E-05 * random.NextDouble();
		directionNormal.Y += 1E-05 * random.NextDouble();
		directionNormal.Z += 1E-05 * random.NextDouble();
	}
}
