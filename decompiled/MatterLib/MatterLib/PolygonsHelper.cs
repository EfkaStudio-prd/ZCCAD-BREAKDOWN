using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ClipperLib;

namespace MatterLib;

public static class PolygonsHelper
{
	public enum LayerOperation
	{
		EvenOdd,
		UnionAll
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ᜀ
	{
		public Vector2 ᜀ;

		public long ᜁ;

		public Vector2 ᜂ;

		public long ᜃ;
	}

	public static void AddAll(this List<List<IntPoint>> polygons, List<List<IntPoint>> other)
	{
		bool flag = default;
		while (true)
		{
			int num = 0;
			if (true)
			{
			}
			int num2 = 3;
			while (true)
			{
				switch (num2)
				{
				case 0:
				case 3:
					flag = num < other.Count;
					num2 = 1;
					continue;
				case 1:
					if (!flag)
					{
						num2 = 2;
						continue;
					}
					polygons.Add(other[num]);
					num++;
					num2 = 0;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	public static (IntPoint normal, IntPoint perpendicular) GetPerpendicular(this List<List<IntPoint>> polygons)
	{
		switch (0)
		{
		}
		double num4 = default;
		bool flag3 = default;
		(IntPoint, IntPoint) result = default;
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			double num = 0.0;
			int index = 0;
			int num2 = 0;
			int num3 = 2;
			while (true)
			{
				switch (num3)
				{
				case 7:
					num2++;
					num3 = 4;
					continue;
				case 3:
					num = num4;
					index = num2;
					flag3 = num4 > 100000.0;
					num3 = 9;
					continue;
				case 9:
					if (!flag3)
					{
						if (true)
						{
						}
						num3 = 7;
					}
					else
					{
						num3 = 6;
					}
					continue;
				case 0:
				case 10:
				{
					IntPoint intPoint = polygons[index][1] - polygons[index][0];
					result = (intPoint, intPoint.GetPerpendicularLeft());
					num3 = 8;
					continue;
				}
				case 1:
					if (flag2)
					{
						num3 = 3;
						continue;
					}
					goto case 7;
				case 2:
				case 4:
					flag = num2 < polygons.Count;
					num3 = 5;
					continue;
				case 5:
					if (flag)
					{
						List<IntPoint> polygon = polygons[num2];
						num4 = polygon.PolygonLengthSquared(isClosed: false);
						flag2 = num4 > num;
						num3 = 1;
					}
					else
					{
						num3 = 0;
					}
					continue;
				case 6:
					num3 = 10;
					continue;
				case 8:
					return result;
				}
				break;
			}
		}
	}

	public static List<List<IntPoint>> MergeColinearLineSegments(this List<List<IntPoint>> polygons, long alongLineOverlap_um = 100L, long perpendicularOverlap = 100L)
	{
		switch (0)
		{
		}
		ᜀ A_ = default;
		IntPoint item = default;
		List<List<IntPoint>> list2 = default;
		List<List<IntPoint>>.Enumerator enumerator = default;
		bool flag3 = default;
		bool flag7 = default;
		Vector2 b = default;
		int num2 = default;
		List<IntPoint> list = default;
		int index = default;
		Vector2 b3 = default;
		bool flag6 = default;
		bool flag11 = default;
		List<List<IntPoint>> result = default;
		List<List<IntPoint>> list3 = default;
		Vector2 b4 = default;
		Vector2 b2 = default;
		bool flag10 = default;
		List<IntPoint> current = default;
		bool flag9 = default;
		bool flag8 = default;
		bool flag5 = default;
		bool flag4 = default;
		bool flag2 = default;
		while (true)
		{
			A_.ᜁ = alongLineOverlap_um;
			A_.ᜃ = perpendicularOverlap;
			bool flag = polygons.Count == 0;
			int num = 19;
			while (true)
			{
				int num4;
				int num5;
				int num3;
				switch (num)
				{
				case 19:
				{
					if (flag)
					{
						num = 34;
						continue;
					}
					(IntPoint normal, IntPoint perpendicular) perpendicular = polygons.GetPerpendicular();
					item = perpendicular.normal;
					IntPoint item2 = perpendicular.perpendicular;
					A_.ᜀ = ᜀ(item).GetNormal();
					A_.ᜂ = ᜀ(item2).GetNormal();
					list2 = new List<List<IntPoint>>(polygons);
					enumerator = list2.GetEnumerator();
					num = 1;
					continue;
				}
				case 18:
					flag3 = flag7;
					num = 2;
					continue;
				case 2:
					if (flag3)
					{
						num = 27;
						continue;
					}
					goto case 13;
				case 35:
					b = ᜀ(list2[num2][0] - list[index]);
					b3 = ᜀ(list2[num2][1] - list[index]);
					num = 39;
					continue;
				case 39:
					num = ((!(A_.ᜀ.Dot(b3) > 0.0)) ? 7 : 9);
					continue;
				case 38:
					flag6 = false;
					num2 = list2.Count - 1;
					num = 37;
					continue;
				case 10:
					num2--;
					num = 3;
					continue;
				case 8:
					flag6 = true;
					flag7 = true;
					list[index] = list2[num2][1];
					num = 18;
					continue;
				case 15:
					num = 6;
					continue;
				case 24:
					flag6 = true;
					flag7 = true;
					list[0] = list2[num2][0];
					num = 35;
					continue;
				case 0:
					num = ((!ᜀ(list2[num2], list, ref A_)) ? 16 : 14);
					continue;
				case 29:
					flag11 = flag6;
					num = 30;
					continue;
				case 30:
					if (!flag11)
					{
						num = 15;
						continue;
					}
					goto case 38;
				case 26:
					result = list3;
					num = 17;
					continue;
				case 32:
					flag7 = false;
					b4 = ᜀ(list2[num2][0] - list[0]);
					b2 = ᜀ(list2[num2][1] - list[0]);
					num = 5;
					continue;
				case 5:
					num = ((!(A_.ᜀ.Dot(b4) < 0.0)) ? 11 : 20);
					continue;
				case 34:
					result = polygons;
					num = 33;
					continue;
				case 16:
					num4 = 0;
					goto IL_058e;
				case 3:
				case 37:
					flag10 = num2 >= 0;
					num = 36;
					continue;
				case 36:
					if (flag10)
					{
						index = list.Count - 1;
						num = 0;
					}
					else
					{
						num = 29;
					}
					continue;
				case 27:
					list2.RemoveAt(num2);
					num = 13;
					continue;
				case 20:
					num = 4;
					continue;
				case 4:
					num5 = ((A_.ᜀ.Dot(b2) + (double)A_.ᜁ > 0.0) ? 1 : 0);
					goto IL_05b4;
				case 11:
					num5 = 0;
					goto IL_05b4;
				case 7:
					num3 = 0;
					goto IL_0644;
				case 14:
					num = 22;
					continue;
				case 22:
					num4 = (ᜁ(list2[num2], list, ref A_) ? 1 : 0);
					goto IL_058e;
				case 1:
					try
					{
						num = 7;
						while (true)
						{
							switch (num)
							{
							case 3:
							{
								IntPoint value = current[1];
								current[1] = current[0];
								current[0] = value;
								num = 4;
								continue;
							}
							default:
								num = 5;
								continue;
							case 5:
								if (!enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								current = enumerator.Current;
								flag9 = (current[1] - current[0]).Dot(item) < 0;
								num = 1;
								continue;
							case 1:
								if (flag9)
								{
									num = 3;
									continue;
								}
								goto case 4;
							case 4:
								num = 2;
								continue;
							case 0:
								num = 6;
								continue;
							case 6:
								break;
							}
							break;
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
					list3 = new List<List<IntPoint>>();
					num = 23;
					continue;
				case 13:
					num = 10;
					continue;
				case 21:
					if (flag8)
					{
						num = 32;
						continue;
					}
					goto case 10;
				case 28:
					if (flag5)
					{
						num = 24;
						continue;
					}
					goto case 35;
				case 25:
					if (flag4)
					{
						num = 8;
						continue;
					}
					goto case 18;
				case 9:
					num = 12;
					continue;
				case 12:
					num3 = ((A_.ᜀ.Dot(b) - (double)A_.ᜁ < 0.0) ? 1 : 0);
					goto IL_0644;
				case 6:
				case 23:
					flag2 = list2.Count > 0;
					num = 31;
					continue;
				case 31:
					if (flag2)
					{
						list = new List<IntPoint>(list2[0]);
						list2.RemoveAt(0);
						list3.Add(list);
						num = 38;
					}
					else
					{
						num = 26;
					}
					continue;
				case 17:
				case 33:
					{
						return result;
					}
					IL_0644:
					flag4 = (byte)num3 != 0;
					num = 25;
					continue;
					IL_05b4:
					flag5 = (byte)num5 != 0;
					if (true)
					{
					}
					num = 28;
					continue;
					IL_058e:
					flag8 = (byte)num4 != 0;
					num = 21;
					continue;
				}
				break;
			}
		}
	}

	public static void ApplyMatrix(this List<List<IntPoint>> polygons, PointMatrix matrix)
	{
		switch (0)
		{
		}
		bool flag2 = default;
		int num3 = default;
		bool flag = default;
		while (true)
		{
			int num = 0;
			int num2 = 0;
			while (true)
			{
				switch (num2)
				{
				case 1:
					num++;
					num2 = 5;
					continue;
				case 3:
				case 6:
					flag2 = num3 < polygons[num].Count;
					num2 = 2;
					continue;
				case 2:
					if (!flag2)
					{
						num2 = 1;
						continue;
					}
					polygons[num][num3] = matrix.apply(polygons[num][num3]);
					num3++;
					num2 = 3;
					continue;
				case 0:
				case 5:
					flag = num < polygons.Count;
					num2 = 7;
					continue;
				case 7:
					if (flag)
					{
						num3 = 0;
						num2 = 6;
					}
					else
					{
						num2 = 4;
					}
					continue;
				case 4:
					if (1 == 0)
					{
					}
					return;
				}
				break;
			}
		}
	}

	public static void ApplyTranslation(this List<List<IntPoint>> polygons, IntPoint translation)
	{
		switch (0)
		{
		}
		bool flag2 = default;
		int num3 = default;
		bool flag = default;
		while (true)
		{
			int num = 0;
			int num2 = 7;
			while (true)
			{
				switch (num2)
				{
				case 0:
					num++;
					num2 = 2;
					continue;
				case 3:
				case 6:
					flag2 = num3 < polygons[num].Count;
					num2 = 4;
					continue;
				case 4:
					if (!flag2)
					{
						num2 = 0;
						continue;
					}
					polygons[num][num3] = polygons[num][num3] + translation;
					num3++;
					num2 = 6;
					continue;
				case 2:
				case 7:
					if (true)
					{
					}
					flag = num < polygons.Count;
					num2 = 5;
					continue;
				case 5:
					if (flag)
					{
						num3 = 0;
						num2 = 3;
					}
					else
					{
						num2 = 1;
					}
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	public static List<List<IntPoint>> ConvertToLines(this List<List<IntPoint>> polygons, bool closedLoop, long minLengthRequired = 0L)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			List<List<IntPoint>> list = new List<List<IntPoint>>();
			using (List<List<IntPoint>>.Enumerator enumerator = polygons.GetEnumerator())
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						num = 2;
						continue;
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							num = 3;
							continue;
						}
						List<IntPoint> current = enumerator.Current;
						list.AddRange(current.ConvertToLines(closedLoop, minLengthRequired));
						num = 0;
						continue;
					}
					case 3:
						num = 4;
						continue;
					case 4:
						break;
					}
					break;
				}
			}
			return list;
		}
		}
	}

	public static List<IntPoint> CreateConvexHull(this List<List<IntPoint>> polygons)
	{
		List<IntPoint> result = polygons.SelectMany((List<IntPoint> A_0) => A_0).ToList().CreateConvexHull();
		if (true)
		{
		}
		return result;
	}

	public static List<List<IntPoint>> CreateDifference(this List<List<IntPoint>> polygons, List<List<IntPoint>> other)
	{
		List<List<IntPoint>> list = new List<List<IntPoint>>();
		Clipper clipper = new Clipper();
		clipper.AddPaths(polygons, PolyType.ptSubject, closed: true);
		clipper.AddPaths(other, PolyType.ptClip, closed: true);
		clipper.Execute(ClipType.ctDifference, list);
		List<List<IntPoint>> result = list;
		if (true)
		{
		}
		return result;
	}

	public static List<List<IntPoint>> CreateIntersection(this List<List<IntPoint>> polygons, List<List<IntPoint>> other)
	{
		if (true)
		{
		}
		List<List<IntPoint>> list = new List<List<IntPoint>>();
		Clipper clipper = new Clipper();
		clipper.AddPaths(polygons, PolyType.ptSubject, closed: true);
		clipper.AddPaths(other, PolyType.ptClip, closed: true);
		clipper.Execute(ClipType.ctIntersection, list);
		return list;
	}

	public static List<List<IntPoint>> CreateLineDifference(this List<List<IntPoint>> areaToRemove, List<List<IntPoint>> linePolygons)
	{
		Clipper clipper = new Clipper();
		clipper.AddPaths(linePolygons, PolyType.ptSubject, closed: false);
		clipper.AddPaths(areaToRemove, PolyType.ptClip, closed: true);
		PolyTree polytree = new PolyTree();
		clipper.Execute(ClipType.ctDifference, polytree);
		List<List<IntPoint>> result = Clipper.OpenPathsFromPolyTree(polytree);
		if (true)
		{
		}
		return result;
	}

	public static List<List<IntPoint>> CreateLineIntersections(this List<List<IntPoint>> areaToIntersect, List<List<IntPoint>> lines)
	{
		if (true)
		{
		}
		Clipper clipper = new Clipper();
		clipper.AddPaths(lines, PolyType.ptSubject, closed: false);
		clipper.AddPaths(areaToIntersect, PolyType.ptClip, closed: true);
		PolyTree polytree = new PolyTree();
		clipper.Execute(ClipType.ctIntersection, polytree);
		return Clipper.OpenPathsFromPolyTree(polytree);
	}

	public static List<List<IntPoint>> CreateLineIntersections(this List<List<IntPoint>> areaToIntersect, List<IntPoint> line)
	{
		if (true)
		{
		}
		Clipper clipper = new Clipper();
		clipper.AddPath(line, PolyType.ptSubject, Closed: false);
		clipper.AddPaths(areaToIntersect, PolyType.ptClip, closed: true);
		PolyTree polytree = new PolyTree();
		clipper.Execute(ClipType.ctIntersection, polytree);
		return Clipper.OpenPathsFromPolyTree(polytree);
	}

	public static List<List<IntPoint>> CreateUnion(this List<List<IntPoint>> polygons, List<List<IntPoint>> other)
	{
		if (true)
		{
		}
		Clipper clipper = new Clipper();
		clipper.AddPaths(polygons, PolyType.ptSubject, closed: true);
		clipper.AddPaths(other, PolyType.ptSubject, closed: true);
		List<List<IntPoint>> list = new List<List<IntPoint>>();
		clipper.Execute(ClipType.ctUnion, list, PolyFillType.pftNonZero, PolyFillType.pftNonZero);
		return list;
	}

	public static List<List<IntPoint>> DeepCopy(this List<List<IntPoint>> polygons)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			List<List<IntPoint>> list = new List<List<IntPoint>>();
			using (List<List<IntPoint>>.Enumerator enumerator = polygons.GetEnumerator())
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						num = 4;
						continue;
					case 4:
					{
						if (!enumerator.MoveNext())
						{
							num = 3;
							continue;
						}
						List<IntPoint> current = enumerator.Current;
						list.Add(new List<IntPoint>(current));
						num = 1;
						continue;
					}
					case 3:
						num = 2;
						continue;
					case 2:
						break;
					}
					break;
				}
			}
			return list;
		}
		}
	}

	public static List<List<IntPoint>> StitchPolygonsTogether(this List<List<IntPoint>> polygonsToStitch)
	{
		switch (0)
		{
		}
		List<IntPoint> list3 = default;
		bool flag4 = default;
		int index = default;
		IntPoint intPoint = default;
		IntPoint intPoint2 = default;
		bool flag5 = default;
		int num2 = default;
		List<IntPoint> list4 = default;
		bool flag2 = default;
		bool flag9 = default;
		bool flag8 = default;
		bool flag7 = default;
		bool flag6 = default;
		bool flag3 = default;
		bool flag = default;
		List<List<IntPoint>> result = default;
		while (true)
		{
			List<List<IntPoint>> list = new List<List<IntPoint>>(polygonsToStitch);
			List<List<IntPoint>> list2 = new List<List<IntPoint>>();
			int num = 33;
			while (true)
			{
				int num3;
				int num4;
				switch (num)
				{
				case 27:
					num3 = 1;
					goto IL_03bb;
				case 29:
					list3.Reverse();
					num = 6;
					continue;
				case 9:
					list3.Reverse();
					num = 3;
					continue;
				case 5:
					flag4 = list3[index] == intPoint;
					num = 15;
					continue;
				case 15:
					if (flag4)
					{
						num = 29;
						continue;
					}
					goto case 6;
				case 18:
					num = 12;
					continue;
				case 12:
					num3 = ((list3[index] == intPoint2) ? 1 : 0);
					goto IL_03bb;
				case 17:
				case 21:
					flag5 = num2 >= 0;
					num = 10;
					continue;
				case 10:
					if (!flag5)
					{
						num = 13;
						continue;
					}
					intPoint2 = list4[0];
					intPoint = list4[list4.Count - 1];
					list3 = list[num2];
					index = list3.Count - 1;
					num = 16;
					continue;
				case 6:
					list4.AddRange(list3);
					flag2 = true;
					num = 8;
					continue;
				case 0:
					num = ((list3[0] == intPoint) ? 24 : 34);
					continue;
				case 3:
					list4.InsertRange(0, list3);
					flag2 = true;
					num = 23;
					continue;
				case 34:
					num = 25;
					continue;
				case 25:
					num4 = ((list3[index] == intPoint) ? 1 : 0);
					goto IL_02e1;
				case 8:
				case 23:
					flag9 = flag2;
					num = 2;
					continue;
				case 2:
					if (flag9)
					{
						num = 11;
						continue;
					}
					num2--;
					num = 21;
					continue;
				case 20:
				case 33:
					if (true)
					{
					}
					flag8 = list.Count > 0;
					num = 26;
					continue;
				case 26:
				{
					if (!flag8)
					{
						num = 19;
						continue;
					}
					int index2 = list.Count - 1;
					list4 = new List<IntPoint>(list[index2]);
					list.RemoveAt(index2);
					list2.Add(list4);
					num = 4;
					continue;
				}
				case 24:
					num4 = 1;
					goto IL_02e1;
				case 28:
					flag7 = list3[0] == intPoint2;
					num = 14;
					continue;
				case 14:
					if (flag7)
					{
						num = 9;
						continue;
					}
					goto case 3;
				case 11:
					list.RemoveAt(num2);
					num = 31;
					continue;
				case 32:
					num = 20;
					continue;
				case 7:
					if (flag6)
					{
						num = 5;
						continue;
					}
					goto case 8;
				case 4:
					flag2 = false;
					num2 = list.Count - 1;
					num = 17;
					continue;
				case 16:
					num = ((!(list3[0] == intPoint2)) ? 18 : 27);
					continue;
				case 1:
					num = (flag3 ? 28 : 0);
					continue;
				case 13:
				case 31:
					flag = flag2;
					num = 30;
					continue;
				case 30:
					if (!flag)
					{
						num = 32;
						continue;
					}
					goto case 4;
				case 19:
					result = list2;
					num = 22;
					continue;
				case 22:
					{
						return result;
					}
					IL_03bb:
					flag3 = (byte)num3 != 0;
					num = 1;
					continue;
					IL_02e1:
					flag6 = (byte)num4 != 0;
					num = 7;
					continue;
				}
				break;
			}
		}
	}

	public static List<List<IntPoint>> ReversePolygons(this List<List<IntPoint>> polygonsToReverse)
	{
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			List<List<IntPoint>> list = new List<List<IntPoint>>(polygonsToReverse);
			list.Reverse();
			using (List<List<IntPoint>>.Enumerator enumerator = list.GetEnumerator())
			{
				int num = 4;
				while (true)
				{
					switch (num)
					{
					default:
						num = 3;
						continue;
					case 3:
					{
						if (!enumerator.MoveNext())
						{
							num = 1;
							continue;
						}
						List<IntPoint> current = enumerator.Current;
						current.ReversePolygon();
						num = 0;
						continue;
					}
					case 1:
						num = 2;
						continue;
					case 2:
						break;
					}
					break;
				}
			}
			return list;
		}
		}
	}

	public static List<List<IntPoint>> GetCorrectedWinding(this List<List<IntPoint>> polygonsToFix)
	{
		polygonsToFix = Clipper.CleanPolygons(polygonsToFix);
		List<IntPoint> list = new List<IntPoint>();
		IntRect bounds = ClipperBase.GetBounds(polygonsToFix);
		bounds.minX -= 10L;
		bounds.minY -= 10L;
		bounds.maxY += 10L;
		bounds.maxX += 10L;
		list.Add(new IntPoint(bounds.minX, bounds.minY, 0L));
		list.Add(new IntPoint(bounds.maxX, bounds.minY, 0L));
		list.Add(new IntPoint(bounds.maxX, bounds.maxY, 0L));
		list.Add(new IntPoint(bounds.minX, bounds.maxY, 0L));
		Clipper clipper = new Clipper();
		clipper.AddPaths(polygonsToFix, PolyType.ptSubject, closed: true);
		clipper.AddPath(list, PolyType.ptClip, Closed: true);
		PolyTree polytree = new PolyTree();
		clipper.Execute(ClipType.ctIntersection, polytree);
		List<List<IntPoint>> list2 = Clipper.ClosedPathsFromPolyTree(polytree);
		List<List<IntPoint>> result = list2;
		if (true)
		{
		}
		return result;
	}

	public static void OptimizePolygons(this List<List<IntPoint>> polygons)
	{
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			int num = 0;
			int num2 = 3;
			while (true)
			{
				switch (num2)
				{
				case 1:
					num++;
					num2 = 0;
					continue;
				case 0:
					if (1 == 0)
					{
					}
					goto case 3;
				case 2:
					polygons.RemoveAt(num);
					num--;
					num2 = 1;
					continue;
				case 4:
					if (flag2)
					{
						num2 = 2;
						continue;
					}
					goto case 1;
				case 3:
					flag = num < polygons.Count;
					num2 = 6;
					continue;
				case 6:
					if (flag)
					{
						polygons[num].OptimizePolygon();
						flag2 = polygons[num].Count < 3;
						num2 = 4;
					}
					else
					{
						num2 = 5;
					}
					continue;
				case 5:
					return;
				}
				break;
			}
		}
	}

	public static List<List<IntPoint>> ProcessEvenOdd(this List<List<IntPoint>> polygons)
	{
		List<List<IntPoint>> list = new List<List<IntPoint>>();
		Clipper clipper = new Clipper();
		clipper.AddPaths(polygons, PolyType.ptSubject, closed: true);
		clipper.Execute(ClipType.ctUnion, list);
		List<List<IntPoint>> result = list;
		if (true)
		{
		}
		return result;
	}

	public static List<List<List<IntPoint>>> ProcessIntoSeparateIslands(this List<List<IntPoint>> polygons)
	{
		if (true)
		{
		}
		List<List<List<IntPoint>>> list = new List<List<List<IntPoint>>>();
		Clipper clipper = new Clipper();
		PolyTree polyTree = new PolyTree();
		clipper.AddPaths(polygons, PolyType.ptSubject, closed: true);
		clipper.Execute(ClipType.ctUnion, polyTree);
		polygons.ᜀ(polyTree, list);
		return list;
	}

	public static void RemoveSmallAreas(this List<List<IntPoint>> polygons, long extrusionWidth)
	{
		switch (0)
		{
		}
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			double num = (double)extrusionWidth / 1000.0 * ((double)extrusionWidth / 1000.0);
			double num2 = num / 2.0;
			int num3 = polygons.Count - 1;
			int num4 = 4;
			while (true)
			{
				switch (num4)
				{
				case 0:
					num3--;
					num4 = 3;
					continue;
				case 2:
					polygons.RemoveAt(num3);
					num4 = 0;
					continue;
				case 6:
					if (true)
					{
					}
					if (flag2)
					{
						num4 = 2;
						continue;
					}
					goto case 0;
				case 3:
				case 4:
					flag = num3 >= 0;
					num4 = 1;
					continue;
				case 1:
					if (flag)
					{
						double num5 = 1.0;
						flag2 = num5 < num2;
						num4 = 6;
					}
					else
					{
						num4 = 5;
					}
					continue;
				case 5:
					return;
				}
				break;
			}
		}
	}

	public static void SaveToGCode(this List<List<IntPoint>> polygons, string filename)
	{
		int a_ = 15;
		switch (0)
		{
		}
		bool flag2 = default;
		int num9 = default;
		List<IntPoint> list = default;
		double num7 = default;
		double num8 = default;
		bool flag3 = default;
		bool flag = default;
		while (true)
		{
			double num = 1000.0;
			StreamWriter streamWriter = new StreamWriter(filename);
			streamWriter.Write(Vector3FloatEx.b("\ue5dd샟釡诣该跧쫩诫跭鿯雱釳훵賷闹\udcfb鋽濿洁漃★椇縉Ⰻ稍砏眑㐓稕礗挙礛氝\u001f儡䄣䄥䔧伩䈫娭䌯㠱", a_));
			int num2 = 0;
			double num3 = 0.0;
			double num4 = 0.0;
			int num5 = 0;
			int num6 = 0;
			while (true)
			{
				switch (num6)
				{
				case 1:
				case 6:
					flag2 = num9 < list.Count;
					num6 = 4;
					continue;
				case 4:
					if (!flag2)
					{
						num6 = 3;
						continue;
					}
					num7 = (double)list[num9].X / num;
					num8 = (double)list[num9].Y / num;
					flag3 = num9 == 0;
					num6 = 9;
					continue;
				case 5:
				case 10:
					num9++;
					num6 = 1;
					continue;
				case 9:
					if (flag3)
					{
						num6 = 7;
						continue;
					}
					if (true)
					{
					}
					streamWriter.Write(Vector3FloatEx.b("駝퇟싡볣鷥\ud8e7韩쳫럭误쏱觳훵뷷臹컻菽\u0aff", a_), num7, num8, ++num2);
					num6 = 10;
					continue;
				case 0:
				case 11:
					flag = num5 < polygons.Count;
					num6 = 8;
					continue;
				case 8:
					if (!flag)
					{
						num6 = 2;
						continue;
					}
					list = polygons[num5];
					num9 = 0;
					num6 = 6;
					continue;
				case 3:
					streamWriter.Write(Vector3FloatEx.b("駝퇟싡볣鷥\ud8e7韩쳫럭误쏱觳훵뷷臹컻菽\u0aff", a_), num3, num4, ++num2);
					num5++;
					num6 = 11;
					continue;
				case 7:
					num3 = num7;
					num4 = num8;
					streamWriter.Write(Vector3FloatEx.b("駝퇟싡볣鷥\ud8e7韩쳫럭误쏱觳ﳵ", a_), num7, num8);
					num6 = 5;
					continue;
				case 2:
					streamWriter.Close();
					return;
				}
				break;
			}
		}
	}

	public static void SaveToSvg(this List<List<IntPoint>> polygons, string filename)
	{
		int a_ = 12;
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			double num = 150.0;
			IntRect bounds = ClipperBase.GetBounds(polygons);
			long maxY = bounds.maxY;
			bounds.maxY = bounds.minY;
			bounds.minY = maxY;
			IntPoint intPoint = new IntPoint(bounds.maxX - bounds.minX, bounds.maxY - bounds.minY, 0L);
			double num2 = (double)Math.Max(intPoint.X, intPoint.Y) / num;
			int num3 = (int)Math.Abs((double)intPoint.X / num2);
			num3 += 10 - num3 % 10;
			int num4 = (int)Math.Abs((double)intPoint.Y / num2);
			num4 += 10 - num4 % 10;
			StreamWriter streamWriter = new StreamWriter(filename);
			try
			{
				List<IntPoint> list = default;
				int num8 = default;
				bool flag4 = default;
				int num10 = default;
				int num9 = default;
				bool flag7 = default;
				List<IntPoint> list2 = default;
				bool flag3 = default;
				bool flag2 = default;
				bool flag5 = default;
				int num11 = default;
				bool flag8 = default;
				int num7 = default;
				bool flag6 = default;
				bool flag = default;
				while (true)
				{
					streamWriter.WriteLine(Vector3FloatEx.b("퇚\ue1dc곞韠蓢엤鿦蓨蟪菬鳮쳰퓲鷴菶跸诺쟼탾⸀琂爄瀆✈簊㸌ℎ縐愒爔㠖⬘⬚ⴜ⼞ภ倢匤䀦ศପ嬬䨮䌰䀲尴堶圸غᨼ\u0e3e潀牂扄祆䍈䅊浌潎浐⁒⍔ざ祘筚╜扞䙠剢啤䁦䥨ቪ偬䡮䁰䍲剴坶\u0e78ቺ\u197c\u0b7e\ue980뺂ꊄﲆ릈\uf68aꪌ꾎戀\uf692ﲔ\uf096\uf198\uef9aꂜ뢞\udaa0銢\ud8a4肦覨쒪\udbac쪮쎰햲\ud9b4\ud8b6캸蚺骼즾\ua8c0냂계ꗆꗈ껊\ueacc\uf1ce\udbd0\uf3d2\uf5d4\uf7d6律\ue7da냜뻞鏠裢胤闦짨苪觬틮훰뻲鳴鏶듸髺迼链搀焂∄✆缈戊栌砎匐簒洔⨖㸘⬚㴜⼞ĠᘢԤሦศପ弬䨮地欲࠴\u1036ସᔺ࠼ᠾ慀ㅂ⁄ⅆ၈癊橌絎罐晒牔睖㑘㩚⽜㑞Ѡᅢつ०hὪṬ剮噰rŴնᙸၺ\u187c⡾\ue880\ue782\uf184\uef86꺈ꮊ\ue08c\uee8e\ue390\uf892\uf094\ue596캘\uf29a列\ueb9e즠麢芤銦躨讪사캮쎰\ud8b2킴얶\uf1b8\udeba풼\ud8be\ua9c0럂\uf8c4\ue0c6ﳈ\uecca\uedcc볎ꗐꇒ뫔볖볘\ue6da\ufadc돞裠蓢跤鏦诨蟪飬諮훰폲蛴菶诸铺雼髾Ⰰ琂氄挆紈挊「⠎㼐☒㈔㜖缘爚焜猞ᰠТ䬤䠦䜨个ਬ༮帰䄲尴制圸伺<ᠾ\u2040㙂ㅄ⡆湈畊䝌潎煐獒畔睖祘杚ⵜ㹞ᕠ\u0b62䕤\u0366周䱪\u206c佮䅰卲䕴坶㕸孺䡼彾뎀궂낄Ꞇ쒈ꮊ붌꾎꒐뎒\ud994랖겘뮚꾜놞钠蒢誤馦ꎨ讪趬辮醰農骴\udab6\ud8b8즺횼\udabe돀ﷂ쿄\ue7c6\ue9c8\uebca\uedcc\uf3ce뗐뛒돔ꓖ\ue7d8퇚\ufddc\uffde쇠쏢엤쟦헨鯪賬鯮藰雲蟴駶\ud9f8鋺駼싾☀瀂栄昆攈朊䨌紎砐眒㈔㜖渘爚礜欞䤠ḢȤᘦศପ䔬䨮堰吲崴䌶и\u1c3a\u0c3cᠾ慀㍂⑄㍆㵈⹊㽌ⅎѐ㵒㱔⍖⩘晚穜⩞በ٢ᝤ㑦ᥨ੪\u0e6c੮㹰ᵲ⁴Ѷᱸ屺䍼畾ꆀꎂꖄꞆꦈꮊ권꾎궐\ue392\uf494\ue396\uf198뮚列ꊞ蚠\ueea2薤隦覨鮪趬\ue3ae醰莲閴螶馸论鶼躾\ue6c0\ue3c2ꏄ껆ꗈꟊ\uf0cc\ue8ce뿐볒믔닖ﻘﯚ껜ꯞ鏠賢軤苦퓨쳪컬賮鋰郲틴ퟶ諸迺迼郾樀昂⠄瀆怈漊礌朎Ⱀ㐒└㤖⬘㰚㴜〞ἠ⤢Ԥܦनପബ༮ര\u1c32䔴嘶䴸伺堼䴾⽀終佄杆楈歊浌潎煐潒╔㙖ⵘ⽚㡜ⵞའ䍢\u0c64\u0366周䱪੬ᵮᡰ\u1772剴坶\u0e78ቺ\u197c\u0b7e\ue980뺂ꊄ뚆릈겊권\ue78e\uf490朗\uf294ﾖ\ued98Ꚛ몜꺞醠蒢薤\ud7a6좨\udfaa\ud9ac쪮쎰\uddb2\ue0b4\ud9b6킸쾺캼芾\ue6c0뛂뛄ꋆ믈飊뷌껎닐뛒體맖賘\ua8da룜\uf8de\udfe0\ue9e2엤쟦짨쯪췬쿮퇰폲짴藶鳸飺觼\udffe瘀樂愄猆愈㘊⨌㸎ℐ㐒㔔编簘爚稜眞唠ḢȤᘦ\u1928పബ䤮堰弲头ਸ਼Ḹ为似匾楀恂㙄⩆⡈❊⅌ࡎ⍐㩒ㅔ繖繘筚牜慞歠䍢䕤䝦䥨䭪䵬佮兰佲մᙶ൸፺嵼᭾벀ꒂ좄Ꞇ뢈뮊권뾎놐\udf92떔Ꞗ릘ꮚ붜꾞膠銢閤肦覨춪쒬쎮\uddb0躲銴\ud9b6횸햺\ud8bc颾\ue1c0냂뇄뗆ꛈꃊ\ua8cc\uf2ce\uf6d0\uf0d2뛔듖뫘ﳚ\ufddc곞闠釢諤賦賨웪髬蛮闰蟲鷴쫶\udef8쯺폼쯾☀⌂⨄㤆\u0308⬊ⴌ⼎ㄐ㌒㔔⬖㘘欚簜欞唠䘢圤䤦ᜨKബ༮ᄰጲᔴ᜶Ը嘺尼䴾⩀♂㝄杆⁈⽊灌桎ぐ⅒❔㡖⹘\u085a穜罞ౠɢᝤ౦౨ᥪ㩬ٮᕰݲᵴ䩶幸䩺䡼塾ꆀ\uee82\ue484\uf586\ue288\uee8aﾌ잎\uf490朗\uf294ﾖ\ued98Ꚛ몜꺞钠蒢薤햦첨춪\uf5ac銮隰芲鮴莶麸鮺쾼\udabeꟀ髂\uf8c4\ue0c6靖\uecca\uedccꃎꏐ뫒냔맖귘\ue6da\ufadc뻞铠韢諤샦짨蛪賬鷮髰雲蟴ꋶ韸鋺觼賾㰀␂瘄猆笈搊昌樎䘐稒焔挖焘㰚㴜椞䠠䘢判攦䘨匪\u102c\u082eİጲԴ᜶ସ\u0b3aᴼ\u0d3e煀摂筄䵆楈歊浌潎煐獒畔睖敘⭚㱜⭞ॠ䍢Ť婦乨♪嵬䍮䉰卲㥴䁶啸䵺嵼㍾뚀꾂떄Ꞇ\uf388겊권ꂎ꾐馒떔랖릘뮚붜뾞鶠貢좤욦\udba8삪좬\uddae辰릲閴鞶馸鮺鶼龾ﷀ껂꓄뗆ꋈ껊뿌\uefce룐럒\ue8d4\uf0d6룘\ua9da꿜냞雠ꛢ실쟦蓨諪鿬蓮铰臲ꋴ黶鷸迺闼싾☀㈂〄\u2006⤈昊氌紎稐瘒朔弖簘爚稜眞唠ḢȤᘦ\u1c28పബ崮吰唲洴ਸ਼Ḹ\u0e3aጼ\u093e晀捂㝄≆⽈ቊ灌桎扐瑒畔㡖⭘㉚㡜ㅞᕠ幢䉤٦ᱨὪɬ䡮兰ṲᑴնቸṺ\u0f7c⩾\uef80\uea82\uf184\uf486뒈겊ﺌﮎ\ue390ﲒﺔ\uf296캘\uf29a列\ueb9e즠蒢薤톦삨캪\udaac\uedae\udeb0쮲袴邶覸鮺趼龾\uf3c0\uf3c2\ue5c4\uf5c6杻\uecca\uf3cc엎\uf1d0\uf3d2\uf5d4\uf7d6律ﯚ\ufddc\uffde\udde0鏢蓤鏦臨쯪觬틮훰뻲열\udbf6째\udbfa뇼쿾ⴀ㔂┄䬆㸈✊㸌⼎欐㐒㔔㠖✘ᄚ㴜㼞Ġ\u0322ԤܦᔨЪ䀬丮䌰堲倴䔶\u0738ㄺᴼἾ慀捂祄框ⵈ⹊⭌㱎潐奒畔睖祘筚慜ⵞѠbᅤ䝦Ṩɪ६\u1b6eᥰ乲剴䙶䥸䭺塼塾ꆀ\ueb82\ue084\uee86\uee88\ue38a歷늎뚐ꊒꖔꞖ벘벚붜咽좠쾢즤骦躨\udeaa\udfac쎮馰邲튴얶킸\udfba钼颾\ue1c0곂뗄ꛆ\uaac8ꋊ만뛎\uecd0\uf4d2\ue5d4淪\uecd8ﳚ\ufddcꯞ鏠苢诤铦迨蓪鿬苮쳰퓲致藶飸闺軼鏾怀眂怄⼆㤈✊ⴌ㼎㠐㐒㔔㠖✘ᄚ\u171c㼞Ġ\u0322Ԥᬦ丨ପ䬬䘮崰弲ᠴ䔶䰸场堼Ⱦ晀♂㍄≆❈⑊⥌⭎癐獒♔⍖⁘㝚㡜扞䙠բ\u0c64୦ը兪䵬\u086eͰቲ\u0c74䱶奸ࡺॼൾ\uee80\ue882\ue084붆ꪈ뢊뺌벎ꪐ뎒\ue694\ue396\ueb98\uf49a\uf69c爵負풢첤쎦\udda8쎪鞬麮隰趲", a_), num3, num4);
					streamWriter.Write(Vector3FloatEx.b("ﯚ\ufddc\uffde쇠\udfe2闤蛦鷨菪췬苮郰臲黴鋶诸훺郼雾攀㸂∄爆笈朊┌Ⰾ尐稒焔娖砘椚瘜稞匠ਢȤܦ䴨ᘪਬ", a_));
					int num5 = 0;
					int num6 = 26;
					while (true)
					{
						switch (num6)
						{
						case 18:
						case 31:
							streamWriter.Write(Vector3FloatEx.b("ꃚ\ueddcꋞ췠飢퓤髦짨", a_), (double)(list[num8].X - bounds.minX) / num2, (double)(list[num8].Y - bounds.maxY) / num2);
							num8++;
							num6 = 1;
							continue;
						case 3:
							streamWriter.Write(Vector3FloatEx.b("雚", a_));
							num6 = 18;
							continue;
						case 8:
							if (flag4)
							{
								num6 = 7;
								continue;
							}
							streamWriter.Write(Vector3FloatEx.b("ﯚ\ufddc\uffde쇠\udfe2闤裦藨鋪臬蛮鿰雲헴髶飸觺雼髾猀⸂栄渆洈㘊⨌税挐缒㴔㐖吘爚礜刞䀠儢两䈦嬨Ȫਬ༮䄰尲尴夶䴸䠺<ᠾ", a_));
							num10 = 0;
							num6 = 17;
							continue;
						case 2:
						case 32:
							num9++;
							num6 = 6;
							continue;
						case 11:
							streamWriter.Write(Vector3FloatEx.b("臚", a_));
							num5++;
							num6 = 28;
							continue;
						case 17:
						case 23:
							flag7 = num10 < list2.Count;
							num6 = 5;
							continue;
						case 5:
							if (flag7)
							{
								streamWriter.Write(Vector3FloatEx.b("ꃚ\ueddcꋞ췠飢퓤髦짨", a_), (double)(list2[num10].X - bounds.minX) / num2, (double)(list2[num10].Y - bounds.maxY) / num2);
								num10++;
								num6 = 23;
							}
							else
							{
								num6 = 4;
							}
							continue;
						case 6:
						case 10:
							flag3 = num9 < polygons.Count;
							num6 = 29;
							continue;
						case 29:
							if (flag3)
							{
								list2 = polygons[num9];
								flag4 = list2.Count < 1;
								num6 = 8;
							}
							else
							{
								num6 = 27;
							}
							continue;
						case 1:
						case 14:
							flag2 = num8 < list.Count;
							num6 = 15;
							continue;
						case 15:
							if (!flag2)
							{
								num6 = 11;
								continue;
							}
							flag5 = num8 == 0;
							num6 = 0;
							continue;
						case 25:
							streamWriter.WriteLine(Vector3FloatEx.b("ﳚ\uf2dc\ue1de", a_));
							streamWriter.WriteLine(Vector3FloatEx.b("ﯚ\ufddc\uffde쇠\udfe2쫤胦ퟨ", a_));
							num11 = 0;
							num6 = 16;
							continue;
						case 4:
							streamWriter.WriteLine(Vector3FloatEx.b("ﳚ\ufddc곞闠髢觤苦퓨쳪诬蛮鷰鿲쿴ퟶ韸铺鏼髾㨀⌂瘄猆笈搊昌樎⬐愒瀔猖∘㬚渜欞匠䰢两䈦Ш尪䐬䬮䔰嬲༴\u0736\u1738࠺ᨼἾ湀終", a_));
							num6 = 2;
							continue;
						case 7:
							num6 = 32;
							continue;
						case 16:
						case 30:
							flag8 = num11 <= num3 / 10;
							num6 = 20;
							continue;
						case 20:
							if (flag8)
							{
								streamWriter.WriteLine(Vector3FloatEx.b("ﯚ\ufddc\uffde쇠\udfe2釤苦釨鿪췬韮쳰퓲軴쟶蓸\udcfa\uddfc蛾㰀␂⠄㘆⸈⬊縌笎栐缒瀔⨖㸘級琜猞䴠\u1922ԤЦ䬨䤪伬ᐮᄰ唲娴夶䴸ᘺ丼嘾㭀♂罄杆祈敊籌籎㑐㹒湔灖杘⁚汜≞嵠䱢ᅤɦᅨὪ卬", a_), num11 * 10 - 1, num11 * 10);
								num11++;
								num6 = 30;
							}
							else
							{
								num6 = 19;
							}
							continue;
						case 19:
							num7 = 1;
							num6 = 9;
							continue;
						case 12:
							num9 = 0;
							num6 = 10;
							continue;
						case 26:
						case 28:
							flag6 = num5 < polygons.Count;
							num6 = 21;
							continue;
						case 21:
							if (flag6)
							{
								list = polygons[num5];
								num8 = 0;
								num6 = 14;
							}
							else
							{
								num6 = 25;
							}
							continue;
						case 0:
							if (!flag5)
							{
								streamWriter.Write(Vector3FloatEx.b("韚", a_));
								num6 = 31;
							}
							else
							{
								num6 = 3;
							}
							continue;
						case 9:
						case 24:
							flag = num7 <= num4 / 10;
							num6 = 22;
							continue;
						case 22:
							if (flag)
							{
								streamWriter.WriteLine(Vector3FloatEx.b("ﯚ\ufddc\uffde쇠\udfe2釤苦釨鿪췬韮쳰퓲\ud8f4쏶ퟸ컺\udafc\udffe砀㸂∄簆㤈瘊⨌⼎成朒气笖簘☚㨜礞䠠伢䤤ᴦन\u082a伬䴮匰࠲ᔴ儶嘸唺䤼ሾ㉀⩂㽄≆獈歊経慎恐恒ご㩖托籚捜\u245e偠Ṣ奤䡦ᵨ\u0e6aᕬ\u1b6e佰", a_), num7 * 10, num7 * 10);
								num7++;
								num6 = 24;
							}
							else
							{
								num6 = 12;
							}
							continue;
						case 27:
							streamWriter.WriteLine(Vector3FloatEx.b("ﯚ\ufddc\ue3de컠郢鏤胦ퟨ", a_));
							streamWriter.WriteLine(Vector3FloatEx.b("\ue7da\uf2dc곞韠蓢\udbe4", a_));
							num6 = 13;
							continue;
						case 13:
							return;
						}
						break;
					}
				}
			}
			finally
			{
				int num6 = 0;
				while (true)
				{
					switch (num6)
					{
					default:
						if (streamWriter != null)
						{
							num6 = 1;
							continue;
						}
						break;
					case 1:
						((IDisposable)streamWriter).Dispose();
						num6 = 2;
						continue;
					case 2:
						break;
					}
					break;
				}
			}
		}
		}
	}

	public static bool SegmentTouching(this List<List<IntPoint>> polygons, IntPoint start, IntPoint end)
	{
		switch (0)
		{
		}
		bool flag = default;
		bool result = default;
		while (true)
		{
			int num = 0;
			int num2 = 3;
			while (true)
			{
				switch (num2)
				{
				case 0:
				case 3:
					flag = num < polygons.Count;
					num2 = 2;
					continue;
				case 2:
				{
					if (!flag)
					{
						num2 = 1;
						continue;
					}
					List<Tuple<int, IntPoint>> list = new List<Tuple<int, IntPoint>>();
					num++;
					num2 = 0;
					continue;
				}
				case 1:
					if (true)
					{
					}
					result = false;
					num2 = 4;
					continue;
				case 4:
					return result;
				}
				break;
			}
		}
	}

	public static int size(this List<List<IntPoint>> polygons)
	{
		return polygons.Count;
	}

	public static List<List<IntPoint>> Triangulate(this List<List<IntPoint>> polygons)
	{
		throw new NotImplementedException();
	}

	private static void ᜀ(this List<List<IntPoint>> A_0, PolyNode A_1, List<List<List<IntPoint>>> A_2)
	{
		switch (0)
		{
		}
		List<List<IntPoint>> list = default;
		bool flag2 = default;
		int num3 = default;
		PolyNode polyNode = default;
		bool flag = default;
		while (true)
		{
			int num = 0;
			int num2 = 7;
			while (true)
			{
				switch (num2)
				{
				case 0:
					A_2.Add(list);
					num++;
					num2 = 2;
					continue;
				case 1:
				case 6:
					flag2 = num3 < polyNode.ChildCount;
					num2 = 4;
					continue;
				case 4:
					if (!flag2)
					{
						num2 = 0;
						continue;
					}
					list.Add(polyNode.Childs[num3].Contour);
					A_0.ᜀ(polyNode.Childs[num3], A_2);
					num3++;
					num2 = 6;
					continue;
				case 2:
				case 7:
					flag = num < A_1.ChildCount;
					num2 = 3;
					continue;
				case 3:
					if (flag)
					{
						polyNode = A_1.Childs[num];
						list = new List<List<IntPoint>>();
						list.Add(polyNode.Contour);
						num3 = 0;
						num2 = 1;
					}
					else
					{
						num2 = 5;
					}
					continue;
				case 5:
					if (1 == 0)
					{
					}
					return;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	internal static Vector2 ᜀ(IntPoint A_0)
	{
		Vector2 result = new Vector2(A_0.X, A_0.Y);
		if (true)
		{
		}
		return result;
	}

	[CompilerGenerated]
	internal static bool ᜁ(List<IntPoint> A_0, List<IntPoint> A_1, ref ᜀ A_2)
	{
		switch (0)
		{
		}
		bool result = default;
		while (true)
		{
			if (true)
			{
			}
			double num = A_2.ᜀ.Dot(ᜀ(A_0[0]));
			double num2 = A_2.ᜀ.Dot(ᜀ(A_0[1]));
			double num3 = A_2.ᜀ.Dot(ᜀ(A_1[0]));
			double num4 = A_2.ᜀ.Dot(ᜀ(A_1[1]));
			bool flag = num4 + (double)A_2.ᜁ < num;
			bool flag2 = num2 + (double)A_2.ᜁ < num3;
			bool flag3 = flag | flag2;
			int num5 = 2;
			while (true)
			{
				switch (num5)
				{
				case 2:
					if (flag3)
					{
						num5 = 1;
						continue;
					}
					result = true;
					num5 = 0;
					continue;
				case 1:
					result = false;
					num5 = 3;
					continue;
				case 0:
				case 3:
					return result;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	internal static bool ᜀ(List<IntPoint> A_0, List<IntPoint> A_1, ref ᜀ A_2)
	{
		switch (0)
		{
		}
		bool result = default;
		bool flag = default;
		while (true)
		{
			double num = A_2.ᜂ.Dot(ᜀ(A_0[0]));
			double num2 = A_2.ᜂ.Dot(ᜀ(A_1[0]));
			int num3 = 2;
			while (true)
			{
				int num4;
				switch (num3)
				{
				case 2:
					num3 = ((!(num > num2 - (double)A_2.ᜃ)) ? 3 : 4);
					continue;
				case 7:
					result = true;
					num3 = 6;
					continue;
				case 3:
					num4 = 0;
					goto IL_00da;
				case 4:
					num3 = 5;
					continue;
				case 5:
					if (true)
					{
					}
					num4 = ((num < num2 + (double)A_2.ᜃ) ? 1 : 0);
					goto IL_00da;
				case 0:
					if (!flag)
					{
						result = false;
						num3 = 1;
					}
					else
					{
						num3 = 7;
					}
					continue;
				case 1:
				case 6:
					{
						return result;
					}
					IL_00da:
					flag = (byte)num4 != 0;
					num3 = 0;
					continue;
				}
				break;
			}
		}
	}
}
