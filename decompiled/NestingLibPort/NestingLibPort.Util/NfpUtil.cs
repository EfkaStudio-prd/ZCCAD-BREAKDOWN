using System;
using System.Collections.Generic;
using NestingLibPort.Data;

namespace NestingLibPort.Util;

public class NfpUtil
{
	public static ParallelData nfpGenerator(NfpPair pair, Config config)
	{
		switch (0)
		{
		}
		bool flag18 = default;
		Bound polygonBounds2 = default;
		int num13 = default;
		bool value = default;
		List<NestPath> list = default;
		int num2 = default;
		int num7 = default;
		int num6 = default;
		bool flag25 = default;
		bool flag23 = default;
		bool flag22 = default;
		List<NestPath> list2 = default;
		bool flag19 = default;
		int num3 = default;
		ParallelData result = default;
		bool flag16 = default;
		bool flag9 = default;
		bool flag5 = default;
		bool flag6 = default;
		bool flag13 = default;
		bool flag21 = default;
		bool flag26 = default;
		bool flag24 = default;
		Bound polygonBounds = default;
		bool flag20 = default;
		bool flag17 = default;
		bool flag15 = default;
		bool flag14 = default;
		bool flag12 = default;
		bool flag11 = default;
		bool flag10 = default;
		bool flag7 = default;
		bool flag8 = default;
		bool flag4 = default;
		while (true)
		{
			bool flag = config.isCONCAVE();
			bool flag2 = config.isUSE_HOLE();
			NestPath nestPath = GeometryUtil.rotatePolygon2Polygon(pair.getA(), pair.getKey().getArotation());
			NestPath nestPath2 = GeometryUtil.rotatePolygon2Polygon(pair.getB(), pair.getKey().getBrotation());
			bool flag3 = pair.getKey().isInside();
			int num = 0;
			while (true)
			{
				int num4;
				int num10;
				int num8;
				int num5;
				int num11;
				int num9;
				switch (num)
				{
				case 0:
				{
					if (flag3)
					{
						num = 52;
						continue;
					}
					int num12 = 0;
					flag18 = flag;
					num = 24;
					continue;
				}
				case 35:
					polygonBounds2 = GeometryUtil.getPolygonBounds(nestPath2);
					num13 = 0;
					num = 94;
					continue;
				case 43:
					value = GeometryUtil.pointInPolygon(list[num2].get(0), list[0]).Value;
					num = 85;
					continue;
				case 85:
					if (value)
					{
						num = 80;
						continue;
					}
					goto case 79;
				case 29:
				case 100:
					num = 54;
					continue;
				case 73:
					num7 = 0;
					num = 61;
					continue;
				case 86:
					num6 = 0;
					num = 37;
					continue;
				case 44:
					num4 = 0;
					goto IL_0b31;
				case 5:
					num13++;
					num = 53;
					continue;
				case 80:
					flag25 = GeometryUtil.polygonArea(list[num2]) < 0.0;
					num = 105;
					continue;
				case 105:
					if (flag25)
					{
						num = 76;
						continue;
					}
					goto case 71;
				case 39:
					list = GeometryUtil.noFitPolygon(nestPath, nestPath2, inside: false, flag);
					flag23 = list == null;
					num = 96;
					continue;
				case 96:
					if (flag23)
					{
						num = 106;
						continue;
					}
					goto case 28;
				case 48:
				case 61:
					flag22 = num7 < list2.Count;
					num = 17;
					continue;
				case 17:
					if (!flag22)
					{
						num = 101;
						continue;
					}
					flag19 = GeometryUtil.polygonArea(list2[num7]) < 0.0;
					num = 1;
					continue;
				case 19:
					num = 33;
					continue;
				case 107:
					list.RemoveAt(num3);
					result = null;
					num = 59;
					continue;
				case 52:
					flag16 = GeometryUtil.isRectangle(nestPath, 0.001);
					num = 92;
					continue;
				case 92:
					if (flag16)
					{
						num = 68;
						continue;
					}
					list = GeometryUtil.noFitPolygon(nestPath, nestPath2, inside: true, flag);
					num = 16;
					continue;
				case 83:
					num = 29;
					continue;
				case 81:
					num6++;
					num = 58;
					continue;
				case 106:
					num = 28;
					continue;
				case 101:
					num = 31;
					continue;
				case 72:
					num = 91;
					continue;
				case 91:
					num10 = ((list2.Count > 0) ? 1 : 0);
					goto IL_0515;
				case 95:
					num8 = 1;
					goto IL_0491;
				case 57:
					if (flag9)
					{
						num = 55;
						continue;
					}
					goto case 4;
				case 78:
				case 90:
					flag5 = num2 < list.Count;
					num = 69;
					continue;
				case 69:
					if (!flag5)
					{
						num = 13;
						continue;
					}
					flag6 = GeometryUtil.polygonArea(list[num2]) > 0.0;
					num = 63;
					continue;
				case 64:
					if (true)
					{
					}
					num5 = 1;
					goto IL_0bd9;
				case 11:
					if (flag13)
					{
						num = 73;
						continue;
					}
					goto case 31;
				case 21:
					num = 51;
					continue;
				case 51:
					num5 = ((list.Count == 0) ? 1 : 0);
					goto IL_0bd9;
				case 28:
					num = 65;
					continue;
				case 63:
					if (flag6)
					{
						num = 10;
						continue;
					}
					goto case 98;
				case 36:
					num = 70;
					continue;
				case 62:
					result = null;
					num = 77;
					continue;
				case 14:
					num11 = 0;
					goto IL_090e;
				case 103:
					num = 9;
					continue;
				case 9:
					num8 = ((num3 == 0) ? 1 : 0);
					goto IL_0491;
				case 97:
					list.Add(list2[num7]);
					num7++;
					num = 48;
					continue;
				case 20:
					if (flag21)
					{
						num = 25;
						continue;
					}
					goto case 81;
				case 68:
					list = GeometryUtil.noFitPolygonRectangle(nestPath, nestPath2);
					flag26 = list == null;
					num = 38;
					continue;
				case 38:
					if (flag26)
					{
						num = 36;
						continue;
					}
					goto case 70;
				case 53:
				case 94:
					flag24 = num13 < nestPath.getChildren().Count;
					num = 93;
					continue;
				case 93:
					if (!flag24)
					{
						num = 50;
						continue;
					}
					polygonBounds = GeometryUtil.getPolygonBounds(nestPath.getChildren()[num13]);
					num = 15;
					continue;
				case 65:
				case 88:
					num = 87;
					continue;
				case 87:
					num = ((list != null) ? 21 : 64);
					continue;
				case 25:
					list[num6].reverse();
					num = 81;
					continue;
				case 67:
					list2 = GeometryUtil.noFitPolygon(nestPath.getChildren()[num13], nestPath2, inside: true, flag);
					num = 84;
					continue;
				case 84:
					num = ((list2 == null) ? 102 : 72);
					continue;
				case 16:
				case 74:
					num = 46;
					continue;
				case 46:
					num = ((list == null) ? 32 : 45);
					continue;
				case 37:
				case 58:
					flag20 = num6 < list.Count;
					num = 40;
					continue;
				case 40:
					if (flag20)
					{
						flag21 = GeometryUtil.polygonArea(list[num6]) > 0.0;
						num = 20;
					}
					else
					{
						num = 83;
					}
					continue;
				case 42:
					num2++;
					num = 78;
					continue;
				case 49:
					result = null;
					num = 7;
					continue;
				case 41:
					list2[num7].reverse();
					num = 97;
					continue;
				case 12:
					num = 104;
					continue;
				case 104:
					num11 = ((polygonBounds.height > polygonBounds2.height) ? 1 : 0);
					goto IL_090e;
				case 1:
					if (flag19)
					{
						num = 41;
						continue;
					}
					goto case 97;
				case 31:
					num = 5;
					continue;
				case 24:
					if (!flag18)
					{
						list = GeometryUtil.minkowskiDifference(nestPath, nestPath2);
						num = 88;
					}
					else
					{
						num = 39;
					}
					continue;
				case 71:
					num = 79;
					continue;
				case 76:
					list[num2].reverse();
					num = 71;
					continue;
				case 32:
					num9 = 0;
					goto IL_0ad5;
				case 8:
					if (flag17)
					{
						num = 67;
						continue;
					}
					goto case 5;
				case 79:
					num = 42;
					continue;
				case 75:
				case 99:
					flag15 = num3 < list.Count;
					num = 89;
					continue;
				case 89:
					num = (flag15 ? 34 : 22);
					continue;
				case 4:
					num3++;
					num = 75;
					continue;
				case 22:
					flag14 = list.Count == 0;
					num = 2;
					continue;
				case 2:
					if (flag14)
					{
						num = 62;
						continue;
					}
					num2 = 0;
					num = 90;
					continue;
				case 13:
					num = 23;
					continue;
				case 23:
					num = (flag2 ? 6 : 44);
					continue;
				case 47:
					num = 18;
					continue;
				case 55:
					flag12 = Math.Abs(GeometryUtil.polygonArea(list[num3])) < Math.Abs(GeometryUtil.polygonArea(nestPath));
					num = 108;
					continue;
				case 108:
					num = (flag12 ? 107 : 4);
					continue;
				case 6:
					num = 82;
					continue;
				case 82:
					num4 = ((nestPath.getChildren().Count > 0) ? 1 : 0);
					goto IL_0b31;
				case 102:
					num10 = 0;
					goto IL_0515;
				case 98:
					flag11 = num2 > 0;
					num = 27;
					continue;
				case 27:
					if (flag11)
					{
						num = 43;
						continue;
					}
					goto case 42;
				case 45:
					num = 66;
					continue;
				case 66:
					num9 = ((list.Count > 0) ? 1 : 0);
					goto IL_0ad5;
				case 3:
					num = (flag10 ? 86 : 100);
					continue;
				case 70:
					num = 74;
					continue;
				case 34:
					num = (flag ? 103 : 95);
					continue;
				case 56:
					if (flag7)
					{
						num = 35;
						continue;
					}
					goto case 47;
				case 50:
					num = 47;
					continue;
				case 18:
				case 54:
					flag8 = list == null;
					num = 26;
					continue;
				case 26:
					if (flag8)
					{
						num = 19;
						continue;
					}
					goto case 33;
				case 15:
					num = ((polygonBounds.width > polygonBounds2.width) ? 12 : 14);
					continue;
				case 60:
					if (!flag4)
					{
						num3 = 0;
						num = 99;
					}
					else
					{
						num = 49;
					}
					continue;
				case 10:
					list[num2].reverse();
					num = 98;
					continue;
				case 33:
					result = new ParallelData(pair.getKey(), list);
					num = 30;
					continue;
				case 7:
				case 30:
				case 59:
				case 77:
					{
						return result;
					}
					IL_0bd9:
					flag4 = (byte)num5 != 0;
					num = 60;
					continue;
					IL_0b31:
					flag7 = (byte)num4 != 0;
					num = 56;
					continue;
					IL_0491:
					flag9 = (byte)num8 != 0;
					num = 57;
					continue;
					IL_0515:
					flag13 = (byte)num10 != 0;
					num = 11;
					continue;
					IL_0ad5:
					flag10 = (byte)num9 != 0;
					num = 3;
					continue;
					IL_090e:
					flag17 = (byte)num11 != 0;
					num = 8;
					continue;
				}
				break;
			}
		}
	}
}
