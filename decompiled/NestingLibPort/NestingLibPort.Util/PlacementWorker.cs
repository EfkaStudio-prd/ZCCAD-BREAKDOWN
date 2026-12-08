using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Script.Serialization;
using ClipperLib;
using NestingLibPort.Data;
using NestingLibPort.Util.Coor;

namespace NestingLibPort.Util;

public class PlacementWorker
{
	public NestPath binPolygon;

	public Config config;

	public Dictionary<string, List<NestPath>> nfpCache;

	public PlacementWorker(NestPath binPolygon, Config config, Dictionary<string, List<NestPath>> nfpCache)
	{
		this.binPolygon = binPolygon;
		this.config = config;
		this.nfpCache = nfpCache;
	}

	public Result placePaths(List<NestPath> paths)
	{
		switch (0)
		{
		}
		bool flag12 = default;
		int num7 = default;
		List<NestPath> list5 = default;
		int num8 = default;
		int num22 = default;
		double num32 = default;
		bool flag9 = default;
		bool flag2 = default;
		List<NestPath> list2 = default;
		List<Vector> list3 = default;
		double num13 = default;
		double num11 = default;
		int num27 = default;
		bool flag30 = default;
		int num5 = default;
		bool flag15 = default;
		int num26 = default;
		string key = default;
		NestPath nestPath = default;
		bool flag16 = default;
		bool flag8 = default;
		int num6 = default;
		NestPath nestPath3 = default;
		Vector vector2 = default;
		bool flag4 = default;
		int num15 = default;
		List<NestPath> list7 = default;
		NestPath nestPath2 = default;
		bool flag35 = default;
		int num23 = default;
		int num24 = default;
		int num18 = default;
		bool flag33 = default;
		List<List<IntPoint>> list10 = default;
		double num9 = default;
		double num10 = default;
		bool flag28 = default;
		double num21 = default;
		Clipper clipper = default;
		List<List<IntPoint>> list4 = default;
		int num17 = default;
		bool flag20 = default;
		int num28 = default;
		bool flag17 = default;
		List<NestPath> list11 = default;
		bool flag7 = default;
		List<NestPath> list9 = default;
		int num19 = default;
		bool flag6 = default;
		int num33 = default;
		bool flag31 = default;
		bool flag36 = default;
		bool flag18 = default;
		Vector vector = default;
		bool flag32 = default;
		List<IntPoint> list8 = default;
		bool flag24 = default;
		bool flag34 = default;
		double num12 = default;
		Bound polygonBounds = default;
		bool flag26 = default;
		List<List<IntPoint>> list12 = default;
		int num25 = default;
		double num14 = default;
		bool flag29 = default;
		bool flag27 = default;
		bool flag21 = default;
		bool flag25 = default;
		bool flag23 = default;
		bool flag22 = default;
		int num16 = default;
		List<List<Vector>> list6 = default;
		bool flag19 = default;
		bool flag14 = default;
		bool flag13 = default;
		bool flag11 = default;
		bool flag10 = default;
		bool flag5 = default;
		bool flag3 = default;
		bool flag = default;
		Result result = default;
		while (true)
		{
			List<NestPath> list = new List<NestPath>();
			int num = 0;
			int num2 = 95;
			while (true)
			{
				int num31;
				int num4;
				int num30;
				int num3;
				int num29;
				int num20;
				switch (num2)
				{
				case 3:
				case 9:
					flag12 = num7 < list5.Count;
					num2 = 12;
					continue;
				case 12:
					if (!flag12)
					{
						num2 = 109;
						continue;
					}
					num8 = 0;
					num2 = 75;
					continue;
				case 46:
					num22++;
					num2 = 85;
					continue;
				case 49:
					num2 = 100;
					continue;
				case 100:
					num31 = ((num32 > 0.1 * (double)Config.CLIIPER_SCALE * (double)Config.CLIIPER_SCALE) ? 1 : 0);
					goto IL_0717;
				case 48:
				case 75:
					flag9 = num8 < list5[num7].size();
					num2 = 83;
					continue;
				case 83:
					num2 = (flag9 ? 137 : 62);
					continue;
				case 47:
				case 90:
					flag2 = paths.Count > 0;
					num2 = 20;
					continue;
				case 20:
					if (!flag2)
					{
						num2 = 18;
						continue;
					}
					list2 = new List<NestPath>();
					list3 = new List<Vector>();
					num13++;
					num11 = double.MaxValue;
					num27 = 0;
					num2 = 73;
					continue;
				case 136:
					num2 = 88;
					continue;
				case 139:
					if (flag30)
					{
						num2 = 136;
						continue;
					}
					num5 = 0;
					num2 = 122;
					continue;
				case 79:
					num5++;
					num2 = 113;
					continue;
				case 36:
				case 111:
					flag15 = num26 < list2.Count;
					num2 = 69;
					continue;
				case 69:
					if (!flag15)
					{
						num2 = 153;
						continue;
					}
					key = new JavaScriptSerializer().Serialize(new NfpKey(list2[num26].getId(), nestPath.getId(), inside: false, list2[num26].getRotation(), nestPath.getRotation()));
					flag16 = nfpCache.ContainsKey(key);
					num2 = 2;
					continue;
				case 6:
				case 143:
					flag8 = num6 < nestPath.size();
					num2 = 67;
					continue;
				case 67:
					if (!flag8)
					{
						num2 = 0;
						continue;
					}
					nestPath3.add(new Segment(nestPath.get(num6).x + vector2.x, nestPath.get(num6).y + vector2.y));
					num6++;
					num2 = 143;
					continue;
				case 101:
				case 103:
					flag4 = num15 < list7.Count;
					num2 = 144;
					continue;
				case 144:
					if (flag4)
					{
						nestPath2 = list7[num15];
						flag30 = Math.Abs(GeometryUtil.polygonArea(nestPath2)) < 2.0;
						num2 = 139;
					}
					else
					{
						num2 = 156;
					}
					continue;
				case 19:
				case 38:
					flag35 = num23 < list2[num24].size();
					num2 = 68;
					continue;
				case 68:
					if (!flag35)
					{
						num2 = 34;
						continue;
					}
					nestPath3.add(new Segment(list2[num24].get(num23).x + list3[num24].x, list2[num24].get(num23).y + list3[num24].y));
					num23++;
					num2 = 38;
					continue;
				case 104:
					num18++;
					num2 = 155;
					continue;
				case 72:
					flag33 = num11 != double.MinValue;
					num2 = 59;
					continue;
				case 59:
					if (flag33)
					{
						num2 = 22;
						continue;
					}
					goto case 96;
				case 34:
					num24++;
					num2 = 126;
					continue;
				case 54:
					num4 = ((list10.Count == 0) ? 1 : 0);
					goto IL_079b;
				case 134:
					num2 = 99;
					continue;
				case 102:
					num2 = 33;
					continue;
				case 33:
					num2 = ((!GeometryUtil.almostEqual(num9, num10)) ? 150 : 56);
					continue;
				case 64:
				case 85:
					flag28 = num22 < Enumerable.Count(list10);
					num2 = 116;
					continue;
				case 116:
					if (!flag28)
					{
						num2 = 146;
						continue;
					}
					num21 = Math.Abs(Clipper.Area(list10[num22]));
					num2 = 108;
					continue;
				case 114:
					num31 = 0;
					goto IL_0717;
				case 50:
					clipper = new Clipper();
					list4 = new List<List<IntPoint>>();
					num17 = 0;
					num2 = 76;
					continue;
				case 150:
					num30 = 0;
					goto IL_1377;
				case 43:
					num30 = 1;
					goto IL_1377;
				case 113:
				case 122:
					flag20 = num5 < nestPath2.size();
					num2 = 120;
					continue;
				case 120:
					if (!flag20)
					{
						num2 = 128;
						continue;
					}
					nestPath3 = new NestPath();
					num24 = 0;
					num2 = 147;
					continue;
				case 159:
					num28++;
					num2 = 10;
					continue;
				case 63:
					num2 = 118;
					continue;
				case 82:
					if (flag17)
					{
						num2 = 160;
						continue;
					}
					goto case 159;
				case 146:
					num2 = 25;
					continue;
				case 25:
					num2 = ((list10 != null) ? 1 : 70);
					continue;
				case 1:
					if (true)
					{
					}
					num2 = 54;
					continue;
				case 133:
					list11 = nfpCache[key];
					num2 = 97;
					continue;
				case 135:
					if (flag7)
					{
						num2 = 60;
						continue;
					}
					list9 = new List<NestPath>();
					num19 = 0;
					num2 = 129;
					continue;
				case 71:
				case 155:
					flag6 = num18 < list2.Count;
					num2 = 149;
					continue;
				case 149:
					if (!flag6)
					{
						num2 = 110;
						continue;
					}
					num33 = paths.IndexOf(list2[num18]);
					flag31 = num33 >= 0;
					num2 = 8;
					continue;
				case 106:
				case 153:
					flag36 = flag18;
					num2 = 78;
					continue;
				case 78:
					if (flag36)
					{
						num2 = 32;
						continue;
					}
					vector = null;
					flag32 = list2.Count == 0;
					num2 = 115;
					continue;
				case 137:
					num2 = ((vector == null) ? 127 : 41);
					continue;
				case 160:
					clipper.AddPath(list8, PolyType.ptSubject, Closed: true);
					num2 = 159;
					continue;
				case 27:
					num2 = 142;
					continue;
				case 142:
					if (!(num10 < num9))
					{
						num2 = 102;
						continue;
					}
					goto IL_0cc4;
				case 87:
					if (!flag24)
					{
						list10 = Clipper.CleanPolygons(list10, 0.0001 * (double)Config.CLIIPER_SCALE);
						num22 = 0;
						num2 = 64;
					}
					else
					{
						num2 = 134;
					}
					continue;
				case 123:
				case 129:
					flag34 = num19 < list10.Count;
					num2 = 105;
					continue;
				case 105:
					if (!flag34)
					{
						num2 = 86;
						continue;
					}
					list9.Add(toNestCoordinates(list10[num19]));
					num19++;
					num2 = 123;
					continue;
				case 141:
					paths.RemoveAt(num33);
					num2 = 104;
					continue;
				case 28:
					num7 = 0;
					num2 = 3;
					continue;
				case 41:
					num2 = 130;
					continue;
				case 130:
					num3 = ((list5[num7].get(num8).x - nestPath.get(0).x < vector.x) ? 1 : 0);
					goto IL_1189;
				case 52:
					num2 = 29;
					continue;
				case 29:
					num30 = ((vector2.x < num12) ? 1 : 0);
					goto IL_1377;
				case 0:
					polygonBounds = GeometryUtil.getPolygonBounds(nestPath3);
					num10 = polygonBounds.getWidth() * 2.0 + polygonBounds.getHeight();
					num2 = 80;
					continue;
				case 80:
					if (num9 != double.MinValue)
					{
						num2 = 27;
						continue;
					}
					goto IL_0cc4;
				case 109:
					list3.Add(vector);
					list2.Add(nestPath);
					num2 = 132;
					continue;
				case 15:
					list8 = Clipper.CleanPolygon(list8, 0.0001 * (double)Config.CLIIPER_SCALE);
					num32 = Math.Abs(Clipper.Area(list8));
					num2 = 131;
					continue;
				case 131:
					num2 = ((list8.Count > 2) ? 49 : 114);
					continue;
				case 56:
					num2 = 148;
					continue;
				case 148:
					num2 = ((num12 != double.MinValue) ? 52 : 43);
					continue;
				case 112:
					if (flag26)
					{
						num2 = 57;
						continue;
					}
					num28 = 0;
					num2 = 140;
					continue;
				case 115:
					if (!flag32)
					{
						list12 = new List<List<IntPoint>>();
						num25 = 0;
						num2 = 24;
					}
					else
					{
						num2 = 28;
					}
					continue;
				case 62:
					num7++;
					num2 = 9;
					continue;
				case 8:
					if (flag31)
					{
						num2 = 141;
						continue;
					}
					goto case 104;
				case 26:
					num2 = 42;
					continue;
				case 42:
					num29 = ((list3.Count > 0) ? 1 : 0);
					goto IL_0c40;
				case 22:
					num13 += num11 / num14;
					num2 = 96;
					continue;
				case 145:
					num2 = ((!flag29) ? 35 : 89);
					continue;
				case 57:
					num2 = 81;
					continue;
				case 65:
				case 73:
					flag27 = num27 < paths.Count;
					num2 = 91;
					continue;
				case 91:
					if (!flag27)
					{
						num2 = 72;
						continue;
					}
					nestPath = paths[num27];
					key = new JavaScriptSerializer().Serialize(new NfpKey(-1, nestPath.getId(), inside: true, 0.0, nestPath.getRotation()));
					flag21 = !nfpCache.ContainsKey(key);
					num2 = 66;
					continue;
				case 23:
				case 88:
					num15++;
					num2 = 103;
					continue;
				case 11:
					num30 = 1;
					goto IL_1377;
				case 45:
					num8++;
					num2 = 48;
					continue;
				case 55:
					num20 = 1;
					goto IL_1351;
				case 128:
					num2 = 23;
					continue;
				case 32:
					num2 = 53;
					continue;
				case 60:
					num2 = 121;
					continue;
				case 21:
				case 76:
					flag25 = num17 < list2.Count;
					num2 = 51;
					continue;
				case 51:
					if (flag25)
					{
						key = new JavaScriptSerializer().Serialize(new NfpKey(list2[num17].getId(), nestPath.getId(), inside: false, list2[num17].getRotation(), nestPath.getRotation()));
						list11 = nfpCache[key];
						flag26 = list11 == null;
						num2 = 112;
					}
					else
					{
						num2 = 138;
					}
					continue;
				case 93:
					num2 = 90;
					continue;
				case 138:
					flag23 = !clipper.Execute(ClipType.ctUnion, list4, PolyFillType.pftNonZero, PolyFillType.pftNonZero);
					num2 = 30;
					continue;
				case 30:
					if (!flag23)
					{
						list10 = new List<List<IntPoint>>();
						clipper = new Clipper();
						clipper.AddPaths(list4, PolyType.ptClip, closed: true);
						clipper.AddPaths(list12, PolyType.ptSubject, closed: true);
						flag24 = !clipper.Execute(ClipType.ctDifference, list10, PolyFillType.pftNonZero, PolyFillType.pftNonZero);
						num2 = 87;
					}
					else
					{
						num2 = 63;
					}
					continue;
				case 10:
				case 140:
					flag22 = num28 < list11.Count;
					num2 = 14;
					continue;
				case 14:
					if (flag22)
					{
						list8 = scaleUp2ClipperCoordinates(list11[num28]);
						num16 = 0;
						num2 = 40;
					}
					else
					{
						num2 = 84;
					}
					continue;
				case 96:
					num18 = 0;
					num2 = 71;
					continue;
				case 92:
					num29 = 0;
					goto IL_0c40;
				case 86:
					list7 = list9;
					num9 = double.MinValue;
					num12 = double.MaxValue;
					nestPath2 = null;
					num10 = double.MinValue;
					vector2 = null;
					num15 = 0;
					num2 = 101;
					continue;
				case 44:
					paths = list;
					list6 = new List<List<Vector>>();
					num13 = 0.0;
					num14 = Math.Abs(GeometryUtil.polygonArea(binPolygon));
					key = null;
					list11 = null;
					num2 = 47;
					continue;
				case 97:
					num26++;
					num2 = 36;
					continue;
				case 37:
					num2 = 74;
					continue;
				case 66:
					if (!flag21)
					{
						list5 = nfpCache[key];
						flag18 = false;
						num26 = 0;
						num2 = 111;
					}
					else
					{
						num2 = 16;
					}
					continue;
				case 156:
					flag19 = vector != null;
					num2 = 152;
					continue;
				case 152:
					if (flag19)
					{
						num2 = 58;
						continue;
					}
					goto case 37;
				case 2:
					if (!flag16)
					{
						flag18 = true;
						num2 = 106;
					}
					else
					{
						num2 = 133;
					}
					continue;
				case 108:
					num2 = ((list10[num22].Count >= 3) ? 98 : 55);
					continue;
				case 53:
				case 74:
				case 99:
				case 107:
				case 118:
				case 121:
				case 132:
					num27++;
					num2 = 65;
					continue;
				case 24:
				case 117:
					flag14 = num25 < list5.Count;
					num2 = 13;
					continue;
				case 13:
				{
					if (!flag14)
					{
						num2 = 50;
						continue;
					}
					NestPath polygon = list5[num25];
					list12.Add(scaleUp2ClipperCoordinates(polygon));
					num25++;
					num2 = 117;
					continue;
				}
				case 126:
				case 147:
					flag13 = num24 < list2.Count;
					num2 = 5;
					continue;
				case 5:
					if (!flag13)
					{
						num2 = 31;
						continue;
					}
					num23 = 0;
					num2 = 19;
					continue;
				case 39:
				case 95:
					flag11 = num < paths.Count;
					num2 = 158;
					continue;
				case 158:
					if (flag11)
					{
						NestPath nestPath4 = GeometryUtil.rotatePolygon2Polygon(paths[num], paths[num].getRotation());
						nestPath4.setRotation(paths[num].getRotation());
						nestPath4.setSource(paths[num].getSource());
						nestPath4.setId(paths[num].getId());
						list.Add(nestPath4);
						num++;
						num2 = 39;
					}
					else
					{
						num2 = 44;
					}
					continue;
				case 125:
					if (flag10)
					{
						num2 = 94;
						continue;
					}
					goto case 45;
				case 110:
					num2 = 77;
					continue;
				case 77:
					num2 = ((list3 != null) ? 26 : 92);
					continue;
				case 84:
					num2 = 151;
					continue;
				case 81:
				case 151:
					num17++;
					num2 = 21;
					continue;
				case 61:
					list10.RemoveAt(num22);
					num22--;
					num2 = 46;
					continue;
				case 98:
					num2 = 154;
					continue;
				case 154:
					num20 = ((num21 < 0.1 * (double)Config.CLIIPER_SCALE * (double)Config.CLIIPER_SCALE) ? 1 : 0);
					goto IL_1351;
				case 16:
					num2 = 107;
					continue;
				case 17:
				case 40:
					flag5 = num16 < list8.Count;
					num2 = 4;
					continue;
				case 4:
				{
					if (!flag5)
					{
						num2 = 15;
						continue;
					}
					long x = list8[num16].X;
					long y = list8[num16].Y;
					IntPoint value = list8[num16];
					value.X = x + (long)(list3[num17].x * (double)Config.CLIIPER_SCALE);
					value.Y = y + (long)(list3[num17].y * (double)Config.CLIIPER_SCALE);
					list8[num16] = value;
					num16++;
					num2 = 17;
					continue;
				}
				case 119:
					if (flag3)
					{
						num2 = 61;
						continue;
					}
					goto case 46;
				case 124:
					if (flag)
					{
						num2 = 7;
						continue;
					}
					goto case 79;
				case 18:
				case 35:
					num13 += (double)(2 * paths.Count);
					result = new Result(list6, num13, paths, num14);
					num2 = 157;
					continue;
				case 7:
					num9 = num10;
					num11 = polygonBounds.getWidth();
					vector = vector2;
					num12 = vector2.x;
					num2 = 79;
					continue;
				case 89:
					list6.Add(list3);
					num2 = 93;
					continue;
				case 94:
					vector = new Vector(list5[num7].get(num8).x - nestPath.get(0).x, list5[num7].get(num8).y - nestPath.get(0).y, nestPath.getId(), nestPath.getRotation());
					num2 = 45;
					continue;
				case 31:
					vector2 = new Vector(nestPath2.get(num5).x - nestPath.get(0).x, nestPath2.get(num5).y - nestPath.get(0).y, nestPath.getId(), nestPath.getRotation(), list4);
					num6 = 0;
					num2 = 6;
					continue;
				case 58:
					list2.Add(nestPath);
					list3.Add(vector);
					num2 = 37;
					continue;
				case 70:
					num4 = 1;
					goto IL_079b;
				case 127:
					num3 = 1;
					goto IL_1189;
				case 157:
					{
						return result;
					}
					IL_1377:
					flag = (byte)num30 != 0;
					num2 = 124;
					continue;
					IL_1351:
					flag3 = (byte)num20 != 0;
					num2 = 119;
					continue;
					IL_0c40:
					flag29 = (byte)num29 != 0;
					num2 = 145;
					continue;
					IL_0717:
					flag17 = (byte)num31 != 0;
					num2 = 82;
					continue;
					IL_079b:
					flag7 = (byte)num4 != 0;
					num2 = 135;
					continue;
					IL_1189:
					flag10 = (byte)num3 != 0;
					num2 = 125;
					continue;
					IL_0cc4:
					num2 = 11;
					continue;
				}
				break;
			}
		}
	}

	public static List<IntPoint> scaleUp2ClipperCoordinates(NestPath polygon)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			List<IntPoint> list = new List<IntPoint>();
			using (List<Segment>.Enumerator enumerator = polygon.getSegments().GetEnumerator())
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
							num = 1;
							continue;
						}
						Segment current = enumerator.Current;
						ClipperCoor clipperCoor = CommonUtil.toClipperCoor(current.x, current.y);
						list.Add(new IntPoint(clipperCoor.getX(), clipperCoor.getY(), 0L));
						num = 3;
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

	public static NestPath toNestCoordinates(List<IntPoint> polygon)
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
			int num2 = 1;
			while (true)
			{
				switch (num2)
				{
				case 2:
					result = nestPath;
					num2 = 0;
					continue;
				case 1:
				case 4:
					flag = num < polygon.Count;
					num2 = 3;
					continue;
				case 3:
				{
					if (!flag)
					{
						num2 = 2;
						continue;
					}
					if (true)
					{
					}
					Segment s = new Segment((double)polygon[num].X / (double)Config.CLIIPER_SCALE, (double)polygon[num].Y / (double)Config.CLIIPER_SCALE);
					nestPath.add(s);
					num++;
					num2 = 4;
					continue;
				}
				case 0:
					return result;
				}
				break;
			}
		}
	}
}
