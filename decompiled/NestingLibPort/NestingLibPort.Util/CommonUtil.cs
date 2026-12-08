using System;
using System.Collections.Generic;
using ClipperLib;
using NestingLibPort.Data;
using NestingLibPort.Util.Coor;

namespace NestingLibPort.Util;

public class CommonUtil
{
	public static NestPath Path2NestPath(List<IntPoint> path)
	{
		switch (0)
		{
		}
		NestPath result = default;
		bool flag = default;
		while (true)
		{
			NestPath nestPath = new NestPath();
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
					result = nestPath;
					num2 = 3;
					continue;
				case 0:
				case 2:
					flag = num < path.Count;
					num2 = 1;
					continue;
				case 1:
				{
					if (!flag)
					{
						num2 = 4;
						continue;
					}
					IntPoint intPoint = path[num];
					NestCoor nestCoor = toNestCoor(intPoint.X, intPoint.Y);
					nestPath.add(new Segment(nestCoor.getX(), nestCoor.getY()));
					num++;
					num2 = 0;
					continue;
				}
				case 3:
					return result;
				}
				break;
			}
		}
	}

	public static List<IntPoint> NestPath2Path(NestPath nestPath)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			List<IntPoint> list = new List<IntPoint>();
			using (List<Segment>.Enumerator enumerator = nestPath.getSegments().GetEnumerator())
			{
				int num = 2;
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
							num = 1;
							continue;
						}
						Segment current = enumerator.Current;
						ClipperCoor clipperCoor = toClipperCoor(current.getX(), current.getY());
						IntPoint item = new IntPoint(clipperCoor.getX(), clipperCoor.getY(), 0L);
						list.Add(item);
						num = 0;
						continue;
					}
					case 1:
						num = 3;
						continue;
					case 3:
						break;
					}
					break;
				}
			}
			return list;
		}
		}
	}

	public static ClipperCoor toClipperCoor(double x, double y)
	{
		ClipperCoor result = new ClipperCoor((long)(x * (double)Config.CLIIPER_SCALE), (long)(y * (double)Config.CLIIPER_SCALE));
		if (true)
		{
		}
		return result;
	}

	public static NestCoor toNestCoor(long x, long y)
	{
		NestCoor result = new NestCoor((double)x / (double)Config.CLIIPER_SCALE, (double)y / (double)Config.CLIIPER_SCALE);
		if (true)
		{
		}
		return result;
	}

	private static void ᜀ(long A_0, long A_1, List<IntPoint> A_2)
	{
		if (true)
		{
		}
		IntPoint item = new IntPoint(A_0, A_1, 0L);
		A_2.Add(item);
	}

	public static void ChangePosition(NestPath binPath, List<NestPath> polys)
	{
	}

	public static int toTree(List<NestPath> list, int idstart)
	{
		switch (0)
		{
		}
		int num4 = default;
		bool flag8 = default;
		int num7 = default;
		bool flag10 = default;
		int num6 = default;
		bool flag2 = default;
		int num5 = default;
		int result = default;
		NestPath nestPath = default;
		bool flag7 = default;
		bool flag4 = default;
		bool flag11 = default;
		bool flag9 = default;
		bool flag6 = default;
		bool flag5 = default;
		bool flag3 = default;
		bool flag = default;
		while (true)
		{
			List<NestPath> list2 = new List<NestPath>();
			int num = idstart;
			int num2 = 0;
			int num3 = 35;
			while (true)
			{
				switch (num3)
				{
				case 12:
					list.RemoveAt(num4);
					num4--;
					num3 = 3;
					continue;
				case 34:
					if (flag8)
					{
						num3 = 36;
						continue;
					}
					goto case 2;
				case 18:
					num3 = 9;
					continue;
				case 13:
					num7 = 0;
					num3 = 11;
					continue;
				case 6:
				case 31:
					flag10 = num6 < list2.Count;
					num3 = 1;
					continue;
				case 1:
					if (flag10)
					{
						flag8 = list2[num6].getChildren().Count > 0;
						num3 = 34;
					}
					else
					{
						num3 = 30;
					}
					continue;
				case 4:
					if (flag2)
					{
						if (true)
						{
						}
						num3 = 12;
						continue;
					}
					goto case 3;
				case 9:
				case 33:
					num5++;
					num3 = 24;
					continue;
				case 36:
					num = toTree(list2[num6].getChildren(), num);
					num3 = 2;
					continue;
				case 30:
					result = num;
					num3 = 0;
					continue;
				case 23:
					list2.Add(nestPath);
					num3 = 15;
					continue;
				case 10:
					list[num5].getChildren().Add(nestPath);
					nestPath.setParent(list[num5]);
					flag7 = true;
					num3 = 25;
					continue;
				case 22:
					num3 = (flag4 ? 10 : 33);
					continue;
				case 25:
				case 32:
					flag11 = !flag7;
					num3 = 28;
					continue;
				case 28:
					if (flag11)
					{
						num3 = 23;
						continue;
					}
					goto case 15;
				case 19:
					num6 = 0;
					num3 = 31;
					continue;
				case 11:
				case 26:
					flag9 = num7 < list2.Count;
					num3 = 21;
					continue;
				case 21:
					if (flag9)
					{
						list2[num7].setId(num);
						num++;
						num7++;
						num3 = 26;
					}
					else
					{
						num3 = 19;
					}
					continue;
				case 7:
				case 35:
					flag6 = num2 < list.Count;
					num3 = 14;
					continue;
				case 14:
					if (flag6)
					{
						nestPath = list[num2];
						flag7 = false;
						num5 = 0;
						num3 = 20;
					}
					else
					{
						num3 = 17;
					}
					continue;
				case 15:
					num2++;
					num3 = 7;
					continue;
				case 3:
					num4++;
					num3 = 27;
					continue;
				case 20:
				case 24:
					flag5 = num5 < list.Count;
					num3 = 5;
					continue;
				case 5:
					if (!flag5)
					{
						num3 = 32;
						continue;
					}
					flag3 = num5 == num2;
					num3 = 16;
					continue;
				case 16:
					if (!flag3)
					{
						flag4 = GeometryUtil.pointInPolygon(nestPath.getSegments()[0], list[num5]) == true;
						num3 = 22;
					}
					else
					{
						num3 = 18;
					}
					continue;
				case 2:
					num6++;
					num3 = 6;
					continue;
				case 17:
					num4 = 0;
					num3 = 29;
					continue;
				case 27:
				case 29:
					flag = num4 < list.Count;
					num3 = 8;
					continue;
				case 8:
					if (flag)
					{
						flag2 = list2.IndexOf(list[num4]) < 0;
						num3 = 4;
					}
					else
					{
						num3 = 13;
					}
					continue;
				case 0:
					return result;
				}
				break;
			}
		}
	}

	public static NestPath clipperToNestPath(List<IntPoint> polygon)
	{
		switch (0)
		{
		}
		NestPath result = default;
		bool flag = default;
		while (true)
		{
			NestPath nestPath = new NestPath();
			int num = 0;
			if (true)
			{
			}
			int num2 = 1;
			while (true)
			{
				switch (num2)
				{
				case 0:
					result = nestPath;
					num2 = 2;
					continue;
				case 1:
				case 3:
					flag = num < polygon.Count;
					num2 = 4;
					continue;
				case 4:
				{
					if (!flag)
					{
						num2 = 0;
						continue;
					}
					NestCoor nestCoor = toNestCoor(polygon[num].X, polygon[num].Y);
					nestPath.add(new Segment(nestCoor.getX(), nestCoor.getY()));
					num++;
					num2 = 3;
					continue;
				}
				case 2:
					return result;
				}
				break;
			}
		}
	}

	public static void offsetTree(List<NestPath> t, double offset)
	{
		switch (0)
		{
		}
		List<NestPath> list = default;
		List<Segment>.Enumerator enumerator = default;
		bool flag2 = default;
		bool flag3 = default;
		bool flag = default;
		while (true)
		{
			int num = 0;
			int num2 = 4;
			while (true)
			{
				switch (num2)
				{
				case 6:
					offsetTree(t[num].getChildren(), 0.0 - offset);
					num2 = 1;
					continue;
				case 5:
				{
					t[num].clear();
					NestPath nestPath = list[0];
					enumerator = nestPath.getSegments().GetEnumerator();
					num2 = 10;
					continue;
				}
				case 1:
					num++;
					num2 = 9;
					continue;
				case 2:
					if (flag2)
					{
						if (true)
						{
						}
						num2 = 5;
						continue;
					}
					goto case 7;
				case 7:
					flag3 = t[num].getChildren().Count > 0;
					num2 = 3;
					continue;
				case 3:
					if (flag3)
					{
						num2 = 6;
						continue;
					}
					goto case 1;
				case 4:
				case 9:
					flag = num < t.Count;
					num2 = 8;
					continue;
				case 8:
					if (flag)
					{
						list = polygonOffset(t[num], offset);
						flag2 = list.Count == 1;
						num2 = 2;
					}
					else
					{
						num2 = 0;
					}
					continue;
				case 0:
					return;
				case 10:
					try
					{
						num2 = 2;
						while (true)
						{
							switch (num2)
							{
							default:
								num2 = 3;
								continue;
							case 3:
							{
								if (!enumerator.MoveNext())
								{
									num2 = 1;
									continue;
								}
								Segment current = enumerator.Current;
								t[num].add(current);
								num2 = 4;
								continue;
							}
							case 1:
								num2 = 0;
								continue;
							case 0:
								break;
							}
							break;
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
					num2 = 7;
					continue;
				}
				break;
			}
		}
	}

	public static List<NestPath> polygonOffset(NestPath polygon, double offset)
	{
		switch (0)
		{
		}
		NestPath nestPath = default;
		bool flag3 = default;
		List<Segment>.Enumerator enumerator = default;
		List<IntPoint> list2 = default;
		List<List<IntPoint>> solution = default;
		int num2 = default;
		List<NestPath> result = default;
		bool flag4 = default;
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			List<NestPath> list = new List<NestPath>();
			int num = 17;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 17:
					num = ((offset == 0.0) ? 3 : 10);
					continue;
				case 4:
					nestPath = list[0];
					flag3 = GeometryUtil.polygonArea(nestPath) > 0.0;
					num = 5;
					continue;
				case 5:
					if (flag3)
					{
						if (true)
						{
						}
						num = 16;
						continue;
					}
					goto case 15;
				case 8:
				{
					try
					{
						num = 4;
						while (true)
						{
							switch (num)
							{
							default:
								num = 1;
								continue;
							case 1:
							{
								if (!enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								Segment current = enumerator.Current;
								ClipperCoor clipperCoor = toClipperCoor(current.getX(), current.getY());
								list2.Add(new IntPoint(clipperCoor.getX(), clipperCoor.getY(), 0L));
								num = 2;
								continue;
							}
							case 0:
								num = 3;
								continue;
							case 3:
								break;
							}
							break;
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
					int num3 = 2;
					ClipperOffset clipperOffset = new ClipperOffset(num3, Config.CURVE_TOLERANCE * (double)Config.CLIIPER_SCALE);
					clipperOffset.AddPath(list2, JoinType.jtRound, EndType.etClosedPolygon);
					solution = new List<List<IntPoint>>();
					clipperOffset.Execute(ref solution, offset * (double)Config.CLIIPER_SCALE);
					num2 = 0;
					num = 1;
					continue;
				}
				case 15:
					nestPath.add(nestPath.get(0));
					nestPath.getSegments().RemoveAt(0);
					num = 12;
					continue;
				case 3:
					num4 = 1;
					goto IL_0259;
				case 10:
					num = 11;
					continue;
				case 11:
					num4 = (GeometryUtil.almostEqual(offset, 0.0) ? 1 : 0);
					goto IL_0259;
				case 12:
					result = list;
					num = 7;
					continue;
				case 9:
					result = list;
					num = 14;
					continue;
				case 18:
					flag4 = offset > 0.0;
					num = 0;
					continue;
				case 0:
					if (flag4)
					{
						num = 4;
						continue;
					}
					goto case 12;
				case 13:
					if (!flag2)
					{
						list2 = new List<IntPoint>();
						enumerator = polygon.getSegments().GetEnumerator();
						num = 8;
					}
					else
					{
						num = 9;
					}
					continue;
				case 1:
				case 6:
					flag = num2 < solution.Count;
					num = 2;
					continue;
				case 2:
					if (!flag)
					{
						num = 18;
						continue;
					}
					list.Add(clipperToNestPath(solution[num2]));
					num2++;
					num = 6;
					continue;
				case 16:
					nestPath.reverse();
					num = 15;
					continue;
				case 7:
				case 14:
					{
						return result;
					}
					IL_0259:
					flag2 = (byte)num4 != 0;
					num = 13;
					continue;
				}
				break;
			}
		}
	}

	public static List<NestPath> BuildTree(List<NestPath> parts, double curve_tolerance)
	{
		switch (0)
		{
		}
		NestPath nestPath = default;
		List<NestPath> result = default;
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			List<NestPath> list = new List<NestPath>();
			int num = 0;
			int num2 = 8;
			while (true)
			{
				int num3;
				switch (num2)
				{
				case 3:
					num++;
					num2 = 2;
					continue;
				case 4:
					nestPath.setSource(num);
					list.Add(nestPath);
					num2 = 3;
					continue;
				case 0:
					num2 = 10;
					continue;
				case 10:
					num3 = ((Math.Abs(GeometryUtil.polygonArea(nestPath)) > curve_tolerance * curve_tolerance) ? 1 : 0);
					goto IL_013a;
				case 5:
					toTree(list, 0);
					result = list;
					num2 = 1;
					continue;
				case 6:
					num2 = ((nestPath.size() <= 2) ? 11 : 0);
					continue;
				case 2:
				case 8:
					flag2 = num < parts.Count;
					num2 = 9;
					continue;
				case 9:
					if (flag2)
					{
						nestPath = NestPath.cleanNestPath(parts[num]);
						nestPath.bid = parts[num].bid;
						num2 = 6;
					}
					else
					{
						num2 = 5;
					}
					continue;
				case 7:
					if (flag)
					{
						num2 = 4;
						continue;
					}
					goto case 3;
				case 11:
					num3 = 0;
					goto IL_013a;
				case 1:
					{
						return result;
					}
					IL_013a:
					flag = (byte)num3 != 0;
					if (true)
					{
					}
					num2 = 7;
					continue;
				}
				break;
			}
		}
	}
}
