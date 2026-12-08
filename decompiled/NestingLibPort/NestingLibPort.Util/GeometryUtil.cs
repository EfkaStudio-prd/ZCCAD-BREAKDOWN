using System;
using System.Collections.Generic;
using System.Linq;
using ClipperLib;
using NestingLibPort.Algorithm;
using NestingLibPort.Data;

namespace NestingLibPort.Util;

public class GeometryUtil
{
	public class DataExchange
	{
		internal Segment ᜀ;

		internal Segment ᜁ;

		internal Segment ᜂ;

		internal double ᜃ;

		internal double ᜄ;

		internal double ᜅ;

		internal double ᜆ;

		internal double ᜇ;

		internal double ᜈ;

		internal int ᜉ;

		internal bool ᜊ;

		public DataExchange(Segment p1, Segment p2, double rx, double ry, double angle, double largearc, int sweep, bool flag)
		{
			ᜀ = p1;
			ᜁ = p2;
			ᜃ = rx;
			ᜄ = ry;
			ᜇ = angle;
			ᜈ = largearc;
			ᜉ = sweep;
			ᜊ = flag;
		}

		public DataExchange(Segment center, double rx, double ry, double theta, double extent, double angle, bool flag)
		{
			ᜂ = center;
			ᜃ = rx;
			ᜄ = ry;
			ᜅ = theta;
			ᜆ = extent;
			ᜇ = angle;
			ᜊ = flag;
		}

		public override string ToString()
		{
			int a_ = 13;
			string result = default;
			while (true)
			{
				string text = "";
				bool flag = ᜊ;
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 1:
						num = ((!flag) ? 4 : 0);
						continue;
					case 0:
						if (true)
						{
						}
						text = text + Individual.b("쏢闤훦짨훪췬", a_) + ᜀ.ToString() + Individual.b("쏢闤헦짨훪췬", a_) + ᜁ.ToString() + Individual.b("\ue9e2엤闦釨쯪탬쿮", a_) + ᜃ + Individual.b("쏢韤黦짨훪췬", a_) + ᜄ + Individual.b("쏢蓤触軨蟪裬쿮쳰폲", a_) + ᜇ + Individual.b("쏢觤蛦鯨質裬軮菰郲헴쫶\ud9f8", a_) + ᜈ + Individual.b("쏢雤郦賨軪鷬쿮쳰폲", a_) + ᜉ;
						num = 2;
						continue;
					case 4:
						text = text + Individual.b("쏢蛤苦蟨鿪裬鷮퇰컲헴", a_) + ᜂ?.ToString() + Individual.b("\ue9e2엤闦釨쯪탬쿮", a_) + ᜃ + Individual.b("쏢韤黦짨훪췬", a_) + ᜄ + Individual.b("쏢釤迦賨鿪賬쿮쳰폲", a_) + ᜅ + Individual.b("쏢胤鿦鷨軪菬鯮퇰컲헴", a_) + ᜆ + Individual.b("쏢蓤触軨蟪裬쿮쳰폲", a_) + ᜇ;
						num = 3;
						continue;
					case 2:
					case 3:
						result = text;
						num = 5;
						continue;
					case 5:
						return result;
					}
					break;
				}
			}
		}
	}

	private static double ᜀ = Math.Pow(10.0, -2.0);

	public static bool almostEqual(double a, double b)
	{
		if (true)
		{
		}
		return Math.Abs(a - b) < ᜀ;
	}

	public static bool almostEqual(double a, double b, double tolerance)
	{
		if (true)
		{
		}
		return Math.Abs(a - b) < tolerance;
	}

	public static double polygonArea(NestPath polygon)
	{
		switch (0)
		{
		}
		double result = default;
		bool flag = default;
		while (true)
		{
			double num = 0.0;
			int num2 = 0;
			int index = polygon.size() - 1;
			int num3 = 4;
			while (true)
			{
				switch (num3)
				{
				case 3:
					result = 0.5 * num;
					num3 = 0;
					continue;
				case 1:
				case 4:
					flag = num2 < polygon.size();
					num3 = 2;
					continue;
				case 2:
				{
					if (!flag)
					{
						num3 = 3;
						continue;
					}
					if (true)
					{
					}
					Segment segment = polygon.getSegments()[num2];
					Segment segment2 = polygon.getSegments()[index];
					num += (segment2.getX() + segment.getX()) * (segment2.getY() - segment.getY());
					index = num2++;
					num3 = 1;
					continue;
				}
				case 0:
					return result;
				}
				break;
			}
		}
	}

	public static bool onSegment(Segment A, Segment B, Segment p)
	{
		switch (0)
		{
		}
		double num5 = default;
		double num6 = default;
		bool flag5 = default;
		bool result = default;
		bool flag7 = default;
		bool flag = default;
		bool flag8 = default;
		bool flag9 = default;
		bool flag6 = default;
		bool flag4 = default;
		bool flag3 = default;
		bool flag2 = default;
		while (true)
		{
			int num = 44;
			while (true)
			{
				int num10;
				int num8;
				int num11;
				int num7;
				int num4;
				int num2;
				int num9;
				int num3;
				switch (num)
				{
				case 44:
					num = ((!almostEqual(A.x, B.x)) ? 46 : 30);
					continue;
				case 21:
					num = 61;
					continue;
				case 61:
					num10 = ((p.y > Math.Min(B.y, A.y)) ? 1 : 0);
					goto IL_0854;
				case 26:
					num = 77;
					continue;
				case 77:
					num8 = (almostEqual(num5, num6) ? 1 : 0);
					goto IL_0215;
				case 47:
					num = 0;
					continue;
				case 0:
					if (!almostEqual(p.x, A.x))
					{
						num = 39;
						continue;
					}
					goto IL_026f;
				case 5:
					if (flag5)
					{
						num = 82;
						continue;
					}
					result = true;
					num = 17;
					continue;
				case 43:
					result = false;
					num = 9;
					continue;
				case 65:
					num = 48;
					continue;
				case 48:
					num11 = ((p.y > B.y) ? 1 : 0);
					goto IL_0504;
				case 25:
					num7 = 0;
					goto IL_0713;
				case 46:
					num4 = 0;
					goto IL_02b4;
				case 24:
					num11 = 1;
					goto IL_0504;
				case 54:
					num10 = 0;
					goto IL_0854;
				case 34:
					num = ((!flag7) ? 57 : 76);
					continue;
				case 12:
					num = 15;
					continue;
				case 15:
					num = ((!(p.y > A.y)) ? 32 : 65);
					continue;
				case 27:
					num = 4;
					continue;
				case 4:
					num7 = ((p.x > Math.Min(B.x, A.x)) ? 1 : 0);
					goto IL_0713;
				case 37:
					result = false;
					num = 41;
					continue;
				case 31:
					result = true;
					num = 6;
					continue;
				case 39:
					num = 63;
					continue;
				case 63:
					if (p.x < Math.Max(B.x, A.x))
					{
						num = 27;
						continue;
					}
					goto IL_026f;
				case 50:
					num2 = 1;
					goto IL_0415;
				case 76:
					num = 52;
					continue;
				case 52:
					if (!almostEqual(p.y, B.y))
					{
						num = 72;
						continue;
					}
					goto IL_02a2;
				case 66:
					num = 56;
					continue;
				case 56:
					num = ((!almostEqual(p.y, A.y)) ? 42 : 50);
					continue;
				case 33:
					num2 = 0;
					goto IL_0415;
				case 18:
				{
					if (flag)
					{
						num = 37;
						continue;
					}
					double value = (p.y - A.y) * (B.x - A.x) - (p.x - A.x) * (B.y - A.y);
					flag8 = Math.Abs(value) > ᜀ;
					num = 14;
					continue;
				}
				case 32:
					num11 = 0;
					goto IL_0504;
				case 42:
					num = 3;
					continue;
				case 3:
					num = (almostEqual(p.x, B.x) ? 67 : 33);
					continue;
				case 45:
					num = 53;
					continue;
				case 53:
					if (!(p.x < B.x))
					{
						num = 10;
						continue;
					}
					goto IL_0290;
				case 85:
					num = 80;
					continue;
				case 80:
					num9 = (almostEqual(num5, 0.0) ? 1 : 0);
					goto IL_0745;
				case 1:
					num = 40;
					continue;
				case 40:
					if (!almostEqual(p.x, B.x))
					{
						num = 47;
						continue;
					}
					goto IL_026f;
				case 60:
					num = ((!flag9) ? 62 : 43);
					continue;
				case 28:
					result = true;
					num = 55;
					continue;
				case 69:
					result = false;
					num = 75;
					continue;
				case 67:
					num = 78;
					continue;
				case 78:
					num2 = (almostEqual(p.y, B.y) ? 1 : 0);
					goto IL_0415;
				case 74:
					num8 = 1;
					goto IL_0215;
				case 23:
					num = 73;
					continue;
				case 73:
					if (!(p.x > B.x))
					{
						num = 7;
						continue;
					}
					goto IL_0290;
				case 19:
					num = ((num5 < 0.0) ? 51 : 85);
					continue;
				case 64:
					num3 = 0;
					goto IL_07a8;
				case 10:
					num = 2;
					continue;
				case 2:
					if (p.x > A.x)
					{
						num = 23;
						continue;
					}
					goto case 7;
				case 58:
					num = 22;
					continue;
				case 22:
					if (p.y < Math.Max(B.y, A.y))
					{
						num = 21;
						continue;
					}
					goto IL_02a2;
				case 14:
					if (!flag8)
					{
						num5 = (p.x - A.x) * (B.x - A.x) + (p.y - A.y) * (B.y - A.y);
						num = 19;
					}
					else
					{
						num = 69;
					}
					continue;
				case 83:
					if (!flag6)
					{
						result = false;
						num = 49;
					}
					else
					{
						num = 28;
					}
					continue;
				case 51:
					num9 = 1;
					goto IL_0745;
				case 29:
					if (flag4)
					{
						num = 8;
						continue;
					}
					num6 = (B.x - A.x) * (B.x - A.x) + (B.y - A.y) * (B.y - A.y);
					num = 70;
					continue;
				case 8:
					result = false;
					num = 79;
					continue;
				case 7:
					num = 81;
					continue;
				case 81:
					if (p.y < A.y)
					{
						num = 11;
						continue;
					}
					goto case 12;
				case 84:
					num = (flag3 ? 1 : 71);
					continue;
				case 70:
					num = ((!(num5 > num6)) ? 26 : 74);
					continue;
				case 82:
					result = false;
					num = 59;
					continue;
				case 13:
					if (true)
					{
					}
					if (!flag2)
					{
						result = false;
						num = 36;
					}
					else
					{
						num = 31;
					}
					continue;
				case 30:
					num = 20;
					continue;
				case 20:
					num4 = (almostEqual(p.x, A.x) ? 1 : 0);
					goto IL_02b4;
				case 11:
					num = 68;
					continue;
				case 68:
					if (!(p.y < B.y))
					{
						num = 12;
						continue;
					}
					goto IL_0290;
				case 38:
					num = 16;
					continue;
				case 16:
					num3 = (almostEqual(p.y, A.y) ? 1 : 0);
					goto IL_07a8;
				case 71:
					if (p.x < A.x)
					{
						num = 45;
						continue;
					}
					goto case 10;
				case 57:
					num = (almostEqual(A.y, B.y) ? 38 : 64);
					continue;
				case 72:
					num = 35;
					continue;
				case 35:
					if (!almostEqual(p.y, A.y))
					{
						num = 58;
						continue;
					}
					goto IL_02a2;
				case 62:
					if (almostEqual(p.x, A.x))
					{
						num = 66;
						continue;
					}
					goto case 42;
				case 6:
				case 9:
				case 17:
				case 36:
				case 41:
				case 49:
				case 55:
				case 59:
				case 75:
				case 79:
					{
						return result;
					}
					IL_026f:
					num = 25;
					continue;
					IL_02a2:
					num = 54;
					continue;
					IL_0415:
					flag = (byte)num2 != 0;
					num = 18;
					continue;
					IL_0215:
					flag5 = (byte)num8 != 0;
					num = 5;
					continue;
					IL_07a8:
					flag3 = (byte)num3 != 0;
					num = 84;
					continue;
					IL_02b4:
					flag7 = (byte)num4 != 0;
					num = 34;
					continue;
					IL_0713:
					flag6 = (byte)num7 != 0;
					num = 83;
					continue;
					IL_0504:
					flag9 = (byte)num11 != 0;
					num = 60;
					continue;
					IL_0745:
					flag4 = (byte)num9 != 0;
					num = 29;
					continue;
					IL_0290:
					num = 24;
					continue;
					IL_0854:
					flag2 = (byte)num10 != 0;
					num = 13;
					continue;
				}
				break;
			}
		}
	}

	public static bool? pointInPolygon(Segment point, NestPath polygon)
	{
		switch (0)
		{
		}
		bool flag7 = default;
		double num4 = default;
		double num5 = default;
		double num6 = default;
		double num7 = default;
		bool flag4 = default;
		bool? result = default;
		bool flag6 = default;
		bool flag3 = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = false;
			double offsetX = polygon.offsetX;
			double offsetY = polygon.offsetY;
			int num = 0;
			int i = polygon.size() - 1;
			int num2 = 13;
			while (true)
			{
				int num3;
				int num8;
				int num9;
				bool flag5;
				switch (num2)
				{
				case 4:
				case 13:
					flag7 = num < polygon.size();
					num2 = 8;
					continue;
				case 8:
					if (!flag7)
					{
						num2 = 22;
						continue;
					}
					num4 = polygon.get(num).x + offsetX;
					num5 = polygon.get(num).y + offsetY;
					num6 = polygon.get(i).x + offsetX;
					num7 = polygon.get(i).y + offsetY;
					num2 = 20;
					continue;
				case 17:
					num2 = ((!almostEqual(num4, num6)) ? 27 : 15);
					continue;
				case 29:
					num2 = (flag4 ? 10 : 17);
					continue;
				case 9:
					num2 = 28;
					continue;
				case 28:
					num3 = ((point.x < (num6 - num4) * (point.y - num5) / (num7 - num5) + num4) ? 1 : 0);
					goto IL_037f;
				case 5:
				case 6:
					i = num++;
					num2 = 4;
					continue;
				case 23:
					num2 = 6;
					continue;
				case 10:
					result = null;
					num2 = 2;
					continue;
				case 15:
					num2 = 0;
					continue;
				case 0:
					num8 = (almostEqual(num5, num7) ? 1 : 0);
					goto IL_0228;
				case 21:
					flag = !flag;
					num2 = 23;
					continue;
				case 16:
					num2 = ((num5 > point.y == num7 > point.y) ? 1 : 9);
					continue;
				case 25:
					num2 = (flag6 ? 26 : 16);
					continue;
				case 19:
					num9 = 0;
					goto IL_031d;
				case 18:
					num2 = 7;
					continue;
				case 7:
					num9 = (almostEqual(num5, point.y) ? 1 : 0);
					goto IL_031d;
				case 27:
					num8 = 0;
					goto IL_0228;
				case 22:
					result = flag;
					num2 = 14;
					continue;
				case 14:
					if (1 == 0)
					{
					}
					goto case 2;
				case 20:
					num2 = (almostEqual(num4, point.x) ? 18 : 19);
					continue;
				case 11:
					if (!flag3)
					{
						flag4 = onSegment(new Segment(num4, num5), new Segment(num6, num7), point);
						num2 = 29;
					}
					else
					{
						num2 = 24;
					}
					continue;
				case 24:
					result = null;
					num2 = 3;
					continue;
				case 26:
					num2 = 5;
					continue;
				case 1:
					num3 = 0;
					goto IL_037f;
				case 12:
					if (flag2)
					{
						num2 = 21;
						continue;
					}
					goto case 23;
				case 2:
				case 3:
					{
						return result;
					}
					IL_037f:
					flag5 = (byte)num3 != 0;
					flag2 = flag5;
					num2 = 12;
					continue;
					IL_031d:
					flag3 = (byte)num9 != 0;
					num2 = 11;
					continue;
					IL_0228:
					flag6 = (byte)num8 != 0;
					num2 = 25;
					continue;
				}
				break;
			}
		}
	}

	public static Bound getPolygonBounds(NestPath polygon)
	{
		switch (0)
		{
		}
		double y = default;
		double x = default;
		bool flag3 = default;
		bool flag4 = default;
		bool flag2 = default;
		Bound result = default;
		bool flag5 = default;
		bool flag = default;
		while (true)
		{
			double num = polygon.getSegments()[0].getX();
			double num2 = polygon.getSegments()[0].getX();
			double num3 = polygon.getSegments()[0].getY();
			double num4 = polygon.getSegments()[0].getY();
			int num5 = 1;
			int num6 = 11;
			while (true)
			{
				switch (num6)
				{
				case 10:
					num3 = y;
					num6 = 15;
					continue;
				case 6:
					num4 = y;
					num6 = 5;
					continue;
				case 9:
					num2 = x;
					num6 = 13;
					continue;
				case 11:
				case 12:
					if (true)
					{
					}
					flag3 = num5 < polygon.getSegments().Count;
					num6 = 1;
					continue;
				case 1:
					if (!flag3)
					{
						num6 = 0;
						continue;
					}
					x = polygon.getSegments()[num5].getX();
					y = polygon.getSegments()[num5].getY();
					flag4 = x > num2;
					num6 = 4;
					continue;
				case 4:
					if (flag4)
					{
						num6 = 9;
						continue;
					}
					flag2 = x < num;
					num6 = 7;
					continue;
				case 5:
				case 15:
					num5++;
					num6 = 12;
					continue;
				case 0:
					result = new Bound(num, num3, num2 - num, num4 - num3);
					num6 = 14;
					continue;
				case 13:
				case 16:
					flag5 = y > num4;
					num6 = 3;
					continue;
				case 3:
					if (flag5)
					{
						num6 = 6;
						continue;
					}
					flag = y < num3;
					num6 = 2;
					continue;
				case 7:
					if (flag2)
					{
						num6 = 8;
						continue;
					}
					goto case 13;
				case 2:
					if (flag)
					{
						num6 = 10;
						continue;
					}
					goto case 5;
				case 8:
					num = x;
					num6 = 16;
					continue;
				case 14:
					return result;
				}
				break;
			}
		}
	}

	public static Bound rotatePolygon(NestPath polygon, double angle)
	{
		switch (0)
		{
		}
		double num3 = default;
		NestPath nestPath = default;
		int num2 = default;
		Bound result = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = angle == 0.0;
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (flag)
					{
						num = 0;
						continue;
					}
					num3 = angle * Math.PI / 180.0;
					nestPath = new NestPath();
					num2 = 0;
					num = 2;
					continue;
				case 0:
					if (true)
					{
					}
					result = getPolygonBounds(polygon);
					num = 3;
					continue;
				case 2:
				case 7:
					flag2 = num2 < polygon.size();
					num = 6;
					continue;
				case 6:
				{
					if (!flag2)
					{
						num = 5;
						continue;
					}
					double x = polygon.get(num2).x;
					double y = polygon.get(num2).y;
					double x2 = x * Math.Cos(num3) - y * Math.Sin(num3);
					double y2 = x * Math.Sin(num3) + y * Math.Cos(num3);
					nestPath.add(x2, y2);
					num2++;
					num = 7;
					continue;
				}
				case 5:
				{
					Bound polygonBounds = getPolygonBounds(nestPath);
					result = polygonBounds;
					num = 1;
					continue;
				}
				case 1:
				case 3:
					return result;
				}
				break;
			}
		}
	}

	public static NestPath rotatePolygon2Polygon(NestPath polygon, double degrees)
	{
		switch (0)
		{
		}
		bool flag2 = default;
		int num4 = default;
		bool flag3 = default;
		NestPath result = default;
		bool flag = default;
		while (true)
		{
			NestPath nestPath = new NestPath();
			double num = degrees * Math.PI / 180.0;
			int num2 = 0;
			int num3 = 7;
			while (true)
			{
				switch (num3)
				{
				case 6:
				case 11:
					flag2 = num4 < polygon.getChildren().Count;
					num3 = 4;
					continue;
				case 4:
					if (!flag2)
					{
						num3 = 9;
						continue;
					}
					nestPath.getChildren().Add(rotatePolygon2Polygon(polygon.getChildren()[num4], degrees));
					num4++;
					num3 = 11;
					continue;
				case 0:
				case 7:
					flag3 = num2 < polygon.size();
					num3 = 2;
					continue;
				case 2:
				{
					if (!flag3)
					{
						num3 = 10;
						continue;
					}
					if (true)
					{
					}
					double x = polygon.get(num2).x;
					double y = polygon.get(num2).y;
					double x2 = x * Math.Cos(num) - y * Math.Sin(num);
					double y2 = x * Math.Sin(num) + y * Math.Cos(num);
					nestPath.add(new Segment(x2, y2));
					num2++;
					num3 = 0;
					continue;
				}
				case 1:
					result = nestPath;
					num3 = 5;
					continue;
				case 9:
					num3 = 1;
					continue;
				case 3:
					num4 = 0;
					num3 = 6;
					continue;
				case 10:
					nestPath.bid = polygon.bid;
					nestPath.setId(polygon.getId());
					nestPath.setSource(polygon.getSource());
					flag = polygon.getChildren().Count > 0;
					num3 = 8;
					continue;
				case 8:
					if (flag)
					{
						num3 = 3;
						continue;
					}
					goto case 1;
				case 5:
					return result;
				}
				break;
			}
		}
	}

	public static bool isRectangle(NestPath poly, double tolerance)
	{
		switch (0)
		{
		}
		bool result = default;
		bool flag = default;
		bool flag2 = default;
		bool flag3 = default;
		while (true)
		{
			Bound polygonBounds = getPolygonBounds(poly);
			int num = 0;
			int num2 = 13;
			while (true)
			{
				int num3;
				int num4;
				switch (num2)
				{
				case 1:
					result = false;
					num2 = 0;
					continue;
				case 3:
					num2 = 15;
					continue;
				case 15:
					num3 = ((!almostEqual(poly.get(num).y, polygonBounds.getYmin() + polygonBounds.getHeight(), tolerance)) ? 1 : 0);
					goto IL_0132;
				case 12:
					if (true)
					{
					}
					num4 = 0;
					goto IL_019f;
				case 13:
				case 16:
					flag = num < poly.size();
					num2 = 2;
					continue;
				case 2:
					num2 = (flag ? 6 : 4);
					continue;
				case 8:
					num2 = 14;
					continue;
				case 14:
					num4 = ((!almostEqual(poly.get(num).x, polygonBounds.getXmin() + polygonBounds.getWidth(), tolerance)) ? 1 : 0);
					goto IL_019f;
				case 10:
					if (flag2)
					{
						num2 = 1;
						continue;
					}
					num++;
					num2 = 16;
					continue;
				case 4:
					result = true;
					num2 = 18;
					continue;
				case 17:
					num2 = (almostEqual(poly.get(num).y, polygonBounds.getYmin(), tolerance) ? 5 : 3);
					continue;
				case 7:
					num2 = (flag3 ? 11 : 17);
					continue;
				case 5:
					num3 = 0;
					goto IL_0132;
				case 6:
					num2 = ((!almostEqual(poly.get(num).x, polygonBounds.getXmin(), tolerance)) ? 8 : 12);
					continue;
				case 11:
					result = false;
					num2 = 9;
					continue;
				case 0:
				case 9:
				case 18:
					{
						return result;
					}
					IL_0132:
					flag2 = (byte)num3 != 0;
					num2 = 10;
					continue;
					IL_019f:
					flag3 = (byte)num4 != 0;
					num2 = 7;
					continue;
				}
				break;
			}
		}
	}

	public static List<NestPath> noFitPolygon(NestPath A, NestPath B, bool inside, bool searchEdges)
	{
		switch (0)
		{
		}
		bool flag14 = default;
		bool flag15 = default;
		bool flag28 = default;
		int num17 = default;
		bool flag11 = default;
		bool flag10 = default;
		Segment segment2 = default;
		bool flag2 = default;
		List<NestPath> list = default;
		int num13 = default;
		int num23 = default;
		bool flag26 = default;
		bool flag23 = default;
		int num26 = default;
		List<SegmentRelation> list2 = default;
		bool flag21 = default;
		int num24 = default;
		bool flag17 = default;
		bool flag13 = default;
		NestPath nestPath2 = default;
		int num9 = default;
		int num8 = default;
		int num7 = default;
		int num10 = default;
		int num11 = default;
		bool flag35 = default;
		bool flag34 = default;
		Segment segment3 = default;
		Segment segment9 = default;
		Segment segment4 = default;
		Segment segment5 = default;
		Segment segment11 = default;
		Segment segment19 = default;
		bool flag33 = default;
		bool flag32 = default;
		Segment segment6 = default;
		double num20 = default;
		int num27 = default;
		bool flag31 = default;
		Segment segment = default;
		bool flag30 = default;
		bool flag29 = default;
		double? num28 = default;
		double num37 = default;
		double? num34 = default;
		double? num35 = default;
		double? num36 = default;
		double? num30 = default;
		double num31 = default;
		bool flag27 = default;
		bool flag25 = default;
		bool flag24 = default;
		bool flag22 = default;
		double num21 = default;
		bool flag20 = default;
		bool flag19 = default;
		NestPath nestPath = default;
		bool flag18 = default;
		double num3 = default;
		double num4 = default;
		double b = default;
		double b2 = default;
		bool flag16 = default;
		bool flag8 = default;
		bool flag12 = default;
		int num15 = default;
		bool flag9 = default;
		bool flag7 = default;
		bool flag6 = default;
		int num5 = default;
		bool flag5 = default;
		bool flag4 = default;
		bool flag3 = default;
		bool flag = default;
		List<NestPath> result = default;
		while (true)
		{
			A.setOffsetX(0.0);
			A.setOffsetY(0.0);
			double y = A.get(0).y;
			int i = 0;
			double x = A.get(0).x;
			double y2 = B.get(0).y;
			int i2 = 0;
			int num = 1;
			int num2 = 135;
			while (true)
			{
				int num39;
				int num45;
				int num43;
				int num38;
				int num14;
				int num6;
				int num47;
				int num46;
				int num44;
				int num42;
				double? num33;
				int num32;
				int num29;
				int num25;
				int num22;
				int num18;
				int num16;
				int num12;
				switch (num2)
				{
				case 51:
					num2 = ((!almostEqual(A.get(num).y, y)) ? 147 : 42);
					continue;
				case 42:
					num2 = 133;
					continue;
				case 133:
					num39 = ((A.get(num).x < x) ? 1 : 0);
					goto IL_03ce;
				case 147:
					num39 = 0;
					goto IL_03ce;
				case 49:
					if (flag14)
					{
						num2 = 166;
						continue;
					}
					flag15 = A.get(num).y < y;
					num2 = 5;
					continue;
				case 166:
					y = A.get(num).y;
					i = num;
					x = A.get(num).x;
					num2 = 124;
					continue;
				case 5:
					if (flag15)
					{
						num2 = 46;
						continue;
					}
					goto case 67;
				case 46:
					y = A.get(num).y;
					i = num;
					x = A.get(num).x;
					num2 = 67;
					continue;
				case 67:
				case 124:
					num++;
					num2 = 126;
					continue;
				case 126:
				case 135:
					flag28 = num < A.size();
					num2 = 131;
					continue;
				case 131:
					if (flag28)
					{
						A.get(num).marked = false;
						num2 = 51;
					}
					else
					{
						num2 = 160;
					}
					continue;
				case 160:
					num17 = 1;
					num2 = 66;
					continue;
				case 110:
					if (flag11)
					{
						num2 = 55;
						continue;
					}
					goto case 82;
				case 55:
					y2 = B.get(num17).y;
					i2 = num17;
					num2 = 82;
					continue;
				case 82:
					num17++;
					num2 = 109;
					continue;
				case 66:
				case 109:
					flag10 = num17 < B.size();
					num2 = 177;
					continue;
				case 177:
					if (flag10)
					{
						B.get(num17).marked = false;
						flag11 = B.get(num17).y > y2;
						num2 = 110;
					}
					else
					{
						num2 = 62;
					}
					continue;
				case 62:
					segment2 = null;
					flag2 = !inside;
					num2 = 142;
					continue;
				case 142:
					if (flag2)
					{
						num2 = 100;
						continue;
					}
					segment2 = searchStartPoint(A, B, inside: true, null);
					num2 = 0;
					continue;
				case 100:
					segment2 = new Segment(A.get(i).x - B.get(i2).x, A.get(i).y - B.get(i2).y);
					num2 = 57;
					continue;
				case 0:
				case 57:
					list = new List<NestPath>();
					num2 = 106;
					continue;
				case 59:
					num2 = ((num13 == A.size() - 1) ? 41 : 2);
					continue;
				case 2:
					num2 = 35;
					continue;
				case 35:
					num45 = num13 + 1;
					goto IL_071b;
				case 41:
					num45 = 0;
					goto IL_071b;
				case 122:
					num2 = ((num23 == B.size() - 1) ? 34 : 123);
					continue;
				case 123:
					num2 = 20;
					continue;
				case 20:
					num43 = num23 + 1;
					goto IL_0779;
				case 34:
					num43 = 0;
					goto IL_0779;
				case 107:
					num2 = ((!almostEqual(A.get(num13).x, B.get(num23).x + B.offsetX)) ? 14 : 176);
					continue;
				case 176:
					num2 = 151;
					continue;
				case 151:
					num38 = (almostEqual(A.get(num13).y, B.get(num23).y + B.offsetY) ? 1 : 0);
					goto IL_0800;
				case 14:
					num38 = 0;
					goto IL_0800;
				case 115:
					if (flag26)
					{
						num2 = 12;
						continue;
					}
					flag23 = onSegment(A.get(num13), A.get(num26), new Segment(B.get(num23).x + B.offsetX, B.get(num23).y + B.offsetY));
					num2 = 170;
					continue;
				case 12:
					list2.Add(new SegmentRelation(0, num13, num23));
					num2 = 144;
					continue;
				case 170:
					if (flag23)
					{
						num2 = 157;
						continue;
					}
					flag21 = onSegment(new Segment(B.get(num23).x + B.offsetX, B.get(num23).y + B.offsetY), new Segment(B.get(num24).x + B.offsetX, B.get(num24).y + B.offsetY), A.get(num13));
					num2 = 141;
					continue;
				case 157:
					list2.Add(new SegmentRelation(1, num26, num23));
					num2 = 153;
					continue;
				case 141:
					if (flag21)
					{
						num2 = 95;
						continue;
					}
					goto case 1;
				case 95:
					list2.Add(new SegmentRelation(2, num13, num24));
					num2 = 1;
					continue;
				case 1:
				case 144:
				case 153:
					num23++;
					num2 = 105;
					continue;
				case 105:
				case 173:
					flag17 = num23 < B.size();
					num2 = 156;
					continue;
				case 156:
					num2 = ((!flag17) ? 178 : 122);
					continue;
				case 178:
					num13++;
					num2 = 137;
					continue;
				case 102:
				case 137:
					flag13 = num13 < A.size();
					num2 = 36;
					continue;
				case 36:
					num2 = ((!flag13) ? 119 : 59);
					continue;
				case 119:
					nestPath2 = new NestPath();
					num9 = 0;
					num2 = 11;
					continue;
				case 54:
					num2 = ((num8 < 0) ? 83 : 182);
					continue;
				case 182:
					num2 = 90;
					continue;
				case 90:
					num14 = num8;
					goto IL_0a9c;
				case 83:
					num14 = A.size() - 1;
					goto IL_0a9c;
				case 10:
					num2 = ((num7 >= A.size()) ? 91 : 89);
					continue;
				case 89:
					num2 = 53;
					continue;
				case 53:
					num6 = num7;
					goto IL_0ae1;
				case 91:
					num6 = 0;
					goto IL_0ae1;
				case 162:
					num2 = ((num10 < 0) ? 15 : 81);
					continue;
				case 81:
					num2 = 88;
					continue;
				case 88:
					num47 = num10;
					goto IL_0b76;
				case 15:
					num47 = B.size() - 1;
					goto IL_0b76;
				case 45:
					num2 = ((num11 >= B.size()) ? 85 : 47);
					continue;
				case 47:
					num2 = 48;
					continue;
				case 48:
					num46 = num11;
					goto IL_0bbb;
				case 85:
					num46 = 0;
					goto IL_0bbb;
				case 168:
					if (flag35)
					{
						num2 = 64;
						continue;
					}
					flag34 = list2[num9].type == 1;
					num2 = 171;
					continue;
				case 64:
				{
					Segment segment15 = new Segment(segment3.x - segment9.x, segment3.y - segment9.y);
					segment15.start = segment9;
					segment15.end = segment3;
					Segment segment16 = new Segment(segment4.x - segment9.x, segment4.y - segment9.y);
					segment16.start = segment9;
					segment16.end = segment4;
					Segment segment17 = new Segment(segment5.x - segment11.x, segment5.y - segment11.y);
					segment17.start = segment11;
					segment17.end = segment5;
					Segment segment18 = new Segment(segment5.x - segment19.x, segment5.y - segment19.y);
					segment18.start = segment19;
					segment18.end = segment5;
					nestPath2.add(segment15);
					nestPath2.add(segment16);
					nestPath2.add(segment17);
					nestPath2.add(segment18);
					num2 = 80;
					continue;
				}
				case 171:
					if (flag34)
					{
						num2 = 180;
						continue;
					}
					flag33 = list2[num9].type == 2;
					num2 = 44;
					continue;
				case 180:
				{
					Segment segment13 = new Segment(segment9.x - (segment5.x + B.offsetX), segment9.y - (segment5.y + B.offsetY));
					segment13.start = segment3;
					segment13.end = segment9;
					Segment segment14 = new Segment(segment3.x - (segment5.x + B.offsetX), segment3.y - (segment5.y + B.offsetY));
					segment14.start = segment9;
					segment14.end = segment3;
					nestPath2.add(segment13);
					nestPath2.add(segment14);
					num2 = 125;
					continue;
				}
				case 44:
					if (flag33)
					{
						num2 = 97;
						continue;
					}
					goto case 80;
				case 97:
				{
					Segment segment10 = new Segment(segment9.x - (segment5.x + B.offsetX), segment9.y - (segment5.y + B.offsetY));
					segment10.start = segment11;
					segment10.end = segment5;
					Segment segment12 = new Segment(segment9.x - (segment11.x + B.offsetX), segment9.y - (segment11.y + B.offsetY));
					segment12.start = segment5;
					segment12.end = segment11;
					nestPath2.add(segment10);
					nestPath2.add(segment12);
					num2 = 143;
					continue;
				}
				case 80:
				case 125:
				case 143:
					num9++;
					num2 = 175;
					continue;
				case 11:
				case 175:
					flag32 = num9 < list2.Count;
					num2 = 161;
					continue;
				case 161:
					if (flag32)
					{
						segment9 = A.get(list2[num9].A);
						segment9.marked = true;
						num8 = list2[num9].A - 1;
						num7 = list2[num9].A + 1;
						num2 = 54;
					}
					else
					{
						num2 = 113;
					}
					continue;
				case 113:
					segment6 = null;
					num20 = 0.0;
					num27 = 0;
					num2 = 98;
					continue;
				case 136:
					num2 = ((!almostEqual(nestPath2.get(num27).x, 0.0)) ? 158 : 148);
					continue;
				case 148:
					num2 = 114;
					continue;
				case 114:
					num44 = (almostEqual(nestPath2.get(num27).y, 0.0) ? 1 : 0);
					goto IL_0fba;
				case 158:
					num44 = 0;
					goto IL_0fba;
				case 94:
					num2 = ((!flag31) ? 139 : 128);
					continue;
				case 128:
					num2 = 18;
					continue;
				case 139:
					num2 = ((segment == null) ? 31 : 32);
					continue;
				case 32:
					num2 = 7;
					continue;
				case 7:
					num42 = ((nestPath2.get(num27).y * segment.y + nestPath2.get(num27).x * segment.x < 0.0) ? 1 : 0);
					goto IL_105f;
				case 31:
					num42 = 0;
					goto IL_105f;
				case 3:
					if (flag30)
					{
						num2 = 26;
						continue;
					}
					goto case 24;
				case 26:
				{
					double num40 = Math.Sqrt(nestPath2.get(num27).x * nestPath2.get(num27).x + nestPath2.get(num27).y * nestPath2.get(num27).y);
					Segment segment7 = new Segment(nestPath2.get(num27).x / num40, nestPath2.get(num27).y / num40);
					double num41 = Math.Sqrt(segment.x * segment.x + segment.y * segment.y);
					Segment segment8 = new Segment(segment.x / num41, segment.y / num41);
					flag29 = Math.Abs(segment7.y * segment8.x - segment7.x * segment8.y) < 0.0001;
					num2 = 150;
					continue;
				}
				case 150:
					num2 = ((!flag29) ? 24 : 155);
					continue;
				case 155:
					num2 = 164;
					continue;
				case 24:
					num28 = polygonSlideDistance(A, B, nestPath2.get(num27), ignoreNegative: true);
					num37 = nestPath2.get(num27).x * nestPath2.get(num27).x + nestPath2.get(num27).y * nestPath2.get(num27).y;
					num2 = 149;
					continue;
				case 149:
					num2 = ((!num28.HasValue) ? 87 : 16);
					continue;
				case 16:
					num34 = num28;
					num35 = num28;
					num2 = 112;
					continue;
				case 112:
					num2 = ((num34.HasValue & num35.HasValue) ? 76 : 145);
					continue;
				case 145:
					num36 = null;
					num2 = 134;
					continue;
				case 134:
					num33 = num36;
					goto IL_1282;
				case 76:
					num33 = num34.GetValueOrDefault() * num35.GetValueOrDefault();
					goto IL_1282;
				case 70:
					num32 = ((num30 > num31) ? 1 : 0);
					goto IL_12b8;
				case 87:
					num32 = 1;
					goto IL_12b8;
				case 9:
					if (flag27)
					{
						num2 = 61;
						continue;
					}
					goto case 117;
				case 61:
				{
					double value = Math.Sqrt(nestPath2.get(num27).x * nestPath2.get(num27).x + nestPath2.get(num27).y * nestPath2.get(num27).y);
					num28 = value;
					num2 = 117;
					continue;
				}
				case 117:
					num2 = 52;
					continue;
				case 52:
					num2 = ((!num28.HasValue) ? 103 : 78);
					continue;
				case 78:
					num30 = num28;
					num31 = num20;
					num2 = 22;
					continue;
				case 22:
					num29 = ((num30 > num31) ? 1 : 0);
					goto IL_138e;
				case 103:
					num29 = 0;
					goto IL_138e;
				case 17:
					if (flag25)
					{
						num2 = 130;
						continue;
					}
					goto case 121;
				case 130:
					num20 = num28.Value;
					segment6 = nestPath2.get(num27);
					num2 = 121;
					continue;
				case 121:
					num2 = 140;
					continue;
				case 18:
				case 140:
				case 164:
					num27++;
					num2 = 38;
					continue;
				case 38:
				case 98:
					flag24 = num27 < nestPath2.size();
					num2 = 116;
					continue;
				case 116:
					num2 = ((!flag24) ? 43 : 136);
					continue;
				case 43:
					num2 = 37;
					continue;
				case 37:
					num2 = ((segment6 == null) ? 6 : 65);
					continue;
				case 65:
					num2 = 84;
					continue;
				case 84:
					num25 = (almostEqual(num20, 0.0) ? 1 : 0);
					goto IL_146f;
				case 6:
					num25 = 1;
					goto IL_146f;
				case 86:
					if (flag22)
					{
						num2 = 30;
						continue;
					}
					segment6.start.marked = true;
					segment6.end.marked = true;
					segment = segment6;
					num21 = segment6.x * segment6.x + segment6.y * segment6.y;
					num2 = 104;
					continue;
				case 30:
					flag20 = segment6 == null;
					num2 = 118;
					continue;
				case 118:
					if (flag20)
					{
						num2 = 77;
						continue;
					}
					goto case 73;
				case 77:
					num2 = 73;
					continue;
				case 73:
					flag19 = almostEqual(num20, 0.0);
					num2 = 165;
					continue;
				case 165:
					if (flag19)
					{
						num2 = 101;
						continue;
					}
					goto case 71;
				case 101:
					num2 = 71;
					continue;
				case 71:
					nestPath = null;
					num2 = 72;
					continue;
				case 104:
					num2 = ((!(num20 * num20 < num21)) ? 129 : 63);
					continue;
				case 63:
					num2 = 79;
					continue;
				case 79:
					num22 = ((!almostEqual(num20 * num20, num21)) ? 1 : 0);
					goto IL_15aa;
				case 129:
					num22 = 0;
					goto IL_15aa;
				case 111:
					if (flag18)
					{
						num2 = 25;
						continue;
					}
					goto case 75;
				case 25:
				{
					double num19 = Math.Sqrt(num20 * num20 / num21);
					segment6.x *= num19;
					segment6.y *= num19;
					num2 = 75;
					continue;
				}
				case 75:
					num3 += segment6.x;
					num4 += segment6.y;
					num2 = 13;
					continue;
				case 13:
					num2 = ((!almostEqual(num3, b)) ? 19 : 50);
					continue;
				case 50:
					num2 = 167;
					continue;
				case 167:
					num18 = (almostEqual(num4, b2) ? 1 : 0);
					goto IL_166c;
				case 19:
					num18 = 0;
					goto IL_166c;
				case 179:
					if (flag16)
					{
						num2 = 185;
						continue;
					}
					flag8 = false;
					flag12 = nestPath.size() > 0;
					num2 = 120;
					continue;
				case 185:
					if (true)
					{
					}
					num2 = 27;
					continue;
				case 120:
					if (flag12)
					{
						num2 = 93;
						continue;
					}
					goto case 23;
				case 93:
					num15 = 0;
					num2 = 146;
					continue;
				case 154:
					num2 = ((!almostEqual(num3, nestPath.get(num15).x)) ? 174 : 183);
					continue;
				case 183:
					num2 = 163;
					continue;
				case 163:
					num16 = (almostEqual(num4, nestPath.get(num15).y) ? 1 : 0);
					goto IL_174f;
				case 174:
					num16 = 0;
					goto IL_174f;
				case 33:
					if (flag9)
					{
						num2 = 28;
						continue;
					}
					goto case 169;
				case 28:
					flag8 = true;
					num2 = 169;
					continue;
				case 169:
					num15++;
					num2 = 68;
					continue;
				case 68:
				case 146:
					flag7 = num15 < nestPath.size() - 1;
					num2 = 152;
					continue;
				case 152:
					num2 = ((!flag7) ? 39 : 154);
					continue;
				case 39:
					num2 = 23;
					continue;
				case 23:
					flag6 = flag8;
					num2 = 29;
					continue;
				case 29:
					if (flag6)
					{
						num2 = 56;
						continue;
					}
					nestPath.add(new Segment(num3, num4));
					B.offsetX += segment6.x;
					B.offsetY += segment6.y;
					num5++;
					num2 = 58;
					continue;
				case 56:
					num2 = 138;
					continue;
				case 21:
				case 58:
					flag5 = num5 < 10 * (A.size() + B.size());
					num2 = 172;
					continue;
				case 172:
					if (flag5)
					{
						list2 = new List<SegmentRelation>();
						num13 = 0;
						num2 = 102;
					}
					else
					{
						num2 = 184;
					}
					continue;
				case 27:
				case 72:
				case 138:
				case 184:
					num2 = 4;
					continue;
				case 4:
					num2 = ((nestPath == null) ? 181 : 108);
					continue;
				case 108:
					num2 = 96;
					continue;
				case 96:
					num12 = ((nestPath.size() > 0) ? 1 : 0);
					goto IL_18d4;
				case 181:
					num12 = 0;
					goto IL_18d4;
				case 159:
					if (flag4)
					{
						num2 = 99;
						continue;
					}
					goto case 69;
				case 99:
					list.Add(nestPath);
					num2 = 69;
					continue;
				case 69:
					flag3 = !searchEdges;
					num2 = 132;
					continue;
				case 132:
					if (flag3)
					{
						num2 = 127;
						continue;
					}
					segment2 = searchStartPoint(A, B, inside, list);
					num2 = 92;
					continue;
				case 127:
					num2 = 60;
					continue;
				case 92:
				case 106:
					flag = segment2 != null;
					num2 = 8;
					continue;
				case 8:
					if (flag)
					{
						segment = null;
						B.setOffsetX(segment2.x);
						B.setOffsetY(segment2.y);
						nestPath = new NestPath();
						nestPath.add(new Segment(B.get(0).x + B.getOffsetX(), B.get(0).y + B.getOffsetY()));
						num3 = B.get(0).x + B.getOffsetX();
						num4 = B.get(0).y + B.getOffsetY();
						b = num3;
						b2 = num4;
						num5 = 0;
						num2 = 21;
					}
					else
					{
						num2 = 40;
					}
					continue;
				case 40:
				case 60:
					result = list;
					num2 = 74;
					continue;
				case 74:
					{
						return result;
					}
					IL_0ae1:
					num7 = num6;
					segment3 = A.get(num8);
					segment4 = A.get(num7);
					segment5 = B.get(list2[num9].B);
					num10 = list2[num9].B - 1;
					num11 = list2[num9].B + 1;
					num2 = 162;
					continue;
					IL_18d4:
					flag4 = (byte)num12 != 0;
					num2 = 159;
					continue;
					IL_0a9c:
					num8 = num14;
					num2 = 10;
					continue;
					IL_174f:
					flag9 = (byte)num16 != 0;
					num2 = 33;
					continue;
					IL_166c:
					flag16 = (byte)num18 != 0;
					num2 = 179;
					continue;
					IL_15aa:
					flag18 = (byte)num22 != 0;
					num2 = 111;
					continue;
					IL_146f:
					flag22 = (byte)num25 != 0;
					num2 = 86;
					continue;
					IL_138e:
					flag25 = (byte)num29 != 0;
					num2 = 17;
					continue;
					IL_12b8:
					flag27 = (byte)num32 != 0;
					num2 = 9;
					continue;
					IL_1282:
					num30 = num33;
					num31 = num37;
					num2 = 70;
					continue;
					IL_0800:
					flag26 = (byte)num38 != 0;
					num2 = 115;
					continue;
					IL_105f:
					flag30 = (byte)num42 != 0;
					num2 = 3;
					continue;
					IL_0779:
					num24 = num43;
					num2 = 107;
					continue;
					IL_0fba:
					flag31 = (byte)num44 != 0;
					num2 = 94;
					continue;
					IL_071b:
					num26 = num45;
					num23 = 0;
					num2 = 173;
					continue;
					IL_0bbb:
					num11 = num46;
					segment11 = B.get(num10);
					segment19 = B.get(num11);
					flag35 = list2[num9].type == 0;
					num2 = 168;
					continue;
					IL_03ce:
					flag14 = (byte)num39 != 0;
					num2 = 49;
					continue;
					IL_0b76:
					num10 = num47;
					num2 = 45;
					continue;
				}
				break;
			}
		}
	}

	public static Segment searchStartPoint(NestPath CA, NestPath CB, bool inside, List<NestPath> NFP)
	{
		switch (0)
		{
		}
		bool flag12 = default;
		double? num9 = default;
		Segment result = default;
		Segment segment = default;
		bool flag8 = default;
		int num7 = default;
		bool? flag9 = default;
		bool hasValue2 = default;
		double? num10 = default;
		double num19 = default;
		bool? flag4 = default;
		bool flag14 = default;
		int num5 = default;
		bool flag7 = default;
		bool flag13 = default;
		bool flag10 = default;
		double? num11 = default;
		bool flag11 = default;
		bool flag5 = default;
		int num8 = default;
		bool? flag6 = default;
		bool hasValue = default;
		double? num2 = default;
		double num3 = default;
		bool flag18 = default;
		double num13 = default;
		double num14 = default;
		double? num22 = default;
		bool flag17 = default;
		bool flag2 = default;
		double? num16 = default;
		double? num17 = default;
		bool flag16 = default;
		bool flag15 = default;
		int num6 = default;
		bool flag3 = default;
		while (true)
		{
			NestPath nestPath = new NestPath(CA);
			NestPath nestPath2 = new NestPath(CB);
			bool flag = nestPath.get(0) != nestPath.get(nestPath.size() - 1);
			int num = 80;
			while (true)
			{
				int num18;
				int num21;
				int num4;
				int num23;
				int num20;
				double? num15;
				switch (num)
				{
				case 80:
					if (flag)
					{
						num = 11;
						continue;
					}
					goto case 64;
				case 64:
					flag12 = nestPath2.get(0) != nestPath2.get(nestPath2.size() - 1);
					num = 82;
					continue;
				case 82:
					if (flag12)
					{
						num = 17;
						continue;
					}
					goto case 87;
				case 94:
					num = 91;
					continue;
				case 91:
					num18 = ((!num9.HasValue) ? 1 : 0);
					goto IL_03df;
				case 29:
					if (true)
					{
					}
					result = segment;
					num = 58;
					continue;
				case 4:
				case 71:
					flag8 = num7 < nestPath2.size();
					num = 25;
					continue;
				case 25:
					if (!flag8)
					{
						num = 44;
						continue;
					}
					flag9 = pointInPolygon(new Segment(nestPath2.get(num7).x + nestPath2.offsetX, nestPath2.get(num7).y + nestPath2.offsetY), nestPath);
					hasValue2 = flag9.HasValue;
					num = 72;
					continue;
				case 81:
					num = 74;
					continue;
				case 74:
					num21 = ((!almostEqual(num10.Value * num10.Value, num19)) ? 1 : 0);
					goto IL_0821;
				case 95:
					num = 14;
					continue;
				case 14:
					if (!inside)
					{
						num = 66;
						continue;
					}
					goto IL_0708;
				case 23:
					num = 13;
					continue;
				case 13:
					if (!flag4.Value)
					{
						num = 95;
						continue;
					}
					goto IL_0708;
				case 0:
				case 76:
				case 78:
				case 93:
					num = 7;
					continue;
				case 7:
					if (num10.HasValue)
					{
						num = 26;
						continue;
					}
					goto IL_04b8;
				case 17:
					nestPath2.add(nestPath2.get(0));
					num = 87;
					continue;
				case 32:
				case 77:
					flag14 = num5 < nestPath.size() - 1;
					num = 34;
					continue;
				case 34:
					if (!flag14)
					{
						num = 62;
						continue;
					}
					flag7 = !nestPath.get(num5).marked;
					num = 89;
					continue;
				case 85:
					if (flag13)
					{
						num = 88;
						continue;
					}
					flag10 = !num11.HasValue;
					num = 75;
					continue;
				case 50:
					result = null;
					num = 55;
					continue;
				case 96:
					if (!flag11)
					{
						num10 = Math.Min(num11.Value, num9.Value);
						num = 0;
					}
					else
					{
						num = 49;
					}
					continue;
				case 10:
				case 47:
					flag5 = num8 < nestPath2.size();
					num = 48;
					continue;
				case 48:
					if (!flag5)
					{
						num = 63;
						continue;
					}
					flag6 = pointInPolygon(new Segment(nestPath2.get(num8).x + nestPath2.offsetX, nestPath2.get(num8).y + nestPath2.offsetY), nestPath);
					hasValue = flag6.HasValue;
					num = 53;
					continue;
				case 24:
					num4 = 0;
					goto IL_072d;
				case 37:
					num = 18;
					continue;
				case 45:
					num = 15;
					continue;
				case 15:
					num23 = ((!inNfp(segment, NFP)) ? 1 : 0);
					goto IL_05c8;
				case 53:
					if (!hasValue)
					{
						num8++;
						num = 10;
					}
					else
					{
						num = 83;
					}
					continue;
				case 83:
					flag4 = flag6;
					num = 20;
					continue;
				case 87:
					num5 = 0;
					num = 77;
					continue;
				case 57:
					num = 90;
					continue;
				case 28:
					num2 = num10;
					num3 = 0.0;
					num = 31;
					continue;
				case 31:
					num4 = ((num2 > num3) ? 1 : 0);
					goto IL_072d;
				case 69:
					if (flag18)
					{
						num = 29;
						continue;
					}
					num13 = nestPath.get(num5 + 1).x - nestPath.get(num5).x;
					num14 = nestPath.get(num5 + 1).y - nestPath.get(num5).y;
					num11 = polygonProjectionDistance(nestPath, nestPath2, new Segment(num13, num14));
					num9 = polygonProjectionDistance(nestPath2, nestPath, new Segment(0.0 - num13, 0.0 - num14));
					num10 = null;
					num = 54;
					continue;
				case 60:
					num = 19;
					continue;
				case 19:
					num20 = ((!inNfp(segment, NFP)) ? 1 : 0);
					goto IL_06bf;
				case 72:
					if (hasValue2)
					{
						num = 41;
						continue;
					}
					num7++;
					num = 4;
					continue;
				case 43:
					num23 = 0;
					goto IL_05c8;
				case 88:
					num = 76;
					continue;
				case 36:
					num22 = null;
					num = 9;
					continue;
				case 9:
					num15 = num22;
					goto IL_0bf6;
				case 33:
					num = ((!flag17) ? 30 : 6);
					continue;
				case 62:
					result = null;
					num = 73;
					continue;
				case 5:
					num21 = 0;
					goto IL_0821;
				case 39:
					num20 = 0;
					goto IL_06bf;
				case 6:
					result = segment;
					num = 3;
					continue;
				case 27:
					num = (flag2 ? 57 : 46);
					continue;
				case 90:
					num19 = num13 * num13 + num14 * num14;
					num16 = num10;
					num17 = num10;
					num = 79;
					continue;
				case 79:
					num = ((num16.HasValue & num17.HasValue) ? 16 : 36);
					continue;
				case 52:
					num10 = num9;
					num = 78;
					continue;
				case 8:
				case 44:
					flag16 = !flag4.HasValue;
					num = 59;
					continue;
				case 59:
					if (flag16)
					{
						num = 50;
						continue;
					}
					segment = new Segment(nestPath2.offsetX, nestPath2.offsetY);
					num = 21;
					continue;
				case 40:
					num = 92;
					continue;
				case 92:
					if (!flag4.HasValue)
					{
						num = 51;
						continue;
					}
					goto IL_067f;
				case 18:
					num5++;
					num = 32;
					continue;
				case 67:
					if (flag15)
					{
						num = 70;
						continue;
					}
					goto case 61;
				case 49:
					num10 = num11;
					num = 93;
					continue;
				case 68:
					nestPath.get(num5).marked = true;
					num6 = 0;
					num = 38;
					continue;
				case 11:
					nestPath.add(nestPath.get(0));
					num = 64;
					continue;
				case 20:
				case 63:
					segment = new Segment(nestPath2.offsetX, nestPath2.offsetY);
					num = 35;
					continue;
				case 35:
					if (!(flag4.Value & inside))
					{
						num = 23;
						continue;
					}
					goto case 66;
				case 26:
					num = 84;
					continue;
				case 84:
					if (!almostEqual(num10.Value, 0.0))
					{
						num = 28;
						continue;
					}
					goto IL_04b8;
				case 12:
					num = 56;
					continue;
				case 56:
					if (!intersect(nestPath, nestPath2))
					{
						num = 45;
						continue;
					}
					goto IL_067f;
				case 30:
				case 46:
					num6++;
					num = 22;
					continue;
				case 51:
					num = 1;
					continue;
				case 1:
					if (!inside)
					{
						num = 12;
						continue;
					}
					goto IL_067f;
				case 65:
					num18 = 0;
					goto IL_03df;
				case 16:
					num15 = num16.GetValueOrDefault() * num17.GetValueOrDefault();
					goto IL_0bf6;
				case 70:
				{
					double num12 = Math.Sqrt(num13 * num13 + num14 * num14);
					num13 *= num10.Value / num12;
					num14 *= num10.Value / num12;
					num = 61;
					continue;
				}
				case 21:
					if (!(flag4.HasValue & inside))
					{
						num = 40;
						continue;
					}
					goto case 12;
				case 61:
					nestPath2.offsetX += num13;
					nestPath2.offsetY += num14;
					num8 = 0;
					num = 47;
					continue;
				case 54:
					num = ((!num11.HasValue) ? 94 : 65);
					continue;
				case 41:
					flag4 = flag9;
					num = 8;
					continue;
				case 75:
					if (!flag10)
					{
						flag11 = !num9.HasValue;
						num = 96;
					}
					else
					{
						num = 52;
					}
					continue;
				case 66:
					num = 2;
					continue;
				case 2:
					if (!intersect(nestPath, nestPath2))
					{
						num = 60;
						continue;
					}
					goto IL_0708;
				case 89:
					if (flag7)
					{
						num = 68;
						continue;
					}
					goto case 18;
				case 22:
				case 38:
					flag3 = num6 < nestPath2.size();
					num = 86;
					continue;
				case 86:
					if (flag3)
					{
						nestPath2.offsetX = nestPath.get(num5).x - nestPath2.get(num6).x;
						nestPath2.offsetY = nestPath.get(num5).y - nestPath2.get(num6).y;
						flag4 = null;
						num7 = 0;
						num = 71;
					}
					else
					{
						num = 37;
					}
					continue;
				case 42:
					num = ((num2 < num3) ? 81 : 5);
					continue;
				case 3:
				case 55:
				case 58:
				case 73:
					{
						return result;
					}
					IL_072d:
					flag2 = (byte)num4 != 0;
					num = 27;
					continue;
					IL_067f:
					num = 43;
					continue;
					IL_03df:
					flag13 = (byte)num18 != 0;
					num = 85;
					continue;
					IL_04b8:
					num = 24;
					continue;
					IL_0bf6:
					num2 = num15;
					num3 = num19;
					num = 42;
					continue;
					IL_06bf:
					flag17 = (byte)num20 != 0;
					num = 33;
					continue;
					IL_0708:
					num = 39;
					continue;
					IL_0821:
					flag15 = (byte)num21 != 0;
					num = 67;
					continue;
					IL_05c8:
					flag18 = (byte)num23 != 0;
					num = 69;
					continue;
				}
				break;
			}
		}
	}

	public static bool inNfp(Segment p, List<NestPath> nfp)
	{
		switch (0)
		{
		}
		int num4 = default;
		int num2 = default;
		bool flag3 = default;
		bool flag4 = default;
		bool result = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = nfp == null;
			int num = 3;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 3:
					if (flag)
					{
						num = 18;
						continue;
					}
					num4 = 0;
					num = 8;
					continue;
				case 15:
					num = 6;
					continue;
				case 6:
					num3 = (almostEqual(p.y, nfp[num4].get(num2).y) ? 1 : 0);
					goto IL_0116;
				case 5:
				case 8:
					flag3 = num4 < nfp.Count;
					if (true)
					{
					}
					num = 9;
					continue;
				case 9:
					if (flag3)
					{
						num2 = 0;
						num = 12;
					}
					else
					{
						num = 1;
					}
					continue;
				case 11:
					num4++;
					num = 5;
					continue;
				case 4:
					if (flag4)
					{
						num = 7;
						continue;
					}
					num2++;
					num = 14;
					continue;
				case 0:
					num3 = 0;
					goto IL_0116;
				case 2:
					num = (almostEqual(p.x, nfp[num4].get(num2).x) ? 15 : 0);
					continue;
				case 18:
					result = false;
					num = 13;
					continue;
				case 1:
					result = false;
					num = 17;
					continue;
				case 7:
					result = true;
					num = 16;
					continue;
				case 12:
				case 14:
					flag2 = num2 < nfp[num4].size();
					num = 10;
					continue;
				case 10:
					num = ((!flag2) ? 11 : 2);
					continue;
				case 13:
				case 16:
				case 17:
					{
						return result;
					}
					IL_0116:
					flag4 = (byte)num3 != 0;
					num = 4;
					continue;
				}
				break;
			}
		}
	}

	public static double? polygonProjectionDistance(NestPath CA, NestPath CB, Segment direction)
	{
		switch (0)
		{
		}
		int num7 = default;
		double? num3 = default;
		double? num4 = default;
		double? num5 = default;
		double? num6 = default;
		bool flag6 = default;
		NestPath nestPath4 = default;
		Segment segment = default;
		NestPath nestPath3 = default;
		int num8 = default;
		Segment segment2 = default;
		Segment segment3 = default;
		bool flag2 = default;
		bool flag3 = default;
		double? num2 = default;
		double? result = default;
		bool flag5 = default;
		bool flag7 = default;
		bool flag4 = default;
		while (true)
		{
			double offsetX = CB.offsetX;
			double offsetY = CB.offsetY;
			double offsetX2 = CA.offsetX;
			double offsetY2 = CA.offsetY;
			NestPath nestPath = new NestPath(CA);
			NestPath nestPath2 = new NestPath(CB);
			bool flag = nestPath.get(0) != nestPath.get(nestPath.size() - 1);
			int num = 14;
			while (true)
			{
				int num10;
				int num9;
				switch (num)
				{
				case 14:
					if (flag)
					{
						num = 7;
						continue;
					}
					goto case 18;
				case 15:
					nestPath2.add(nestPath2.get(0));
					num = 34;
					continue;
				case 17:
				case 38:
					num7++;
					num = 28;
					continue;
				case 2:
					num3 = num4;
					num5 = num6;
					num = 1;
					continue;
				case 1:
					num10 = ((num3 > num5) ? 1 : 0);
					goto IL_02f8;
				case 3:
				case 28:
					flag6 = num7 < nestPath4.size() - 1;
					num = 4;
					continue;
				case 4:
					if (!flag6)
					{
						num = 33;
						continue;
					}
					segment = new Segment(nestPath3.get(num8).x + offsetX, nestPath3.get(num8).y + offsetY);
					segment2 = new Segment(nestPath4.get(num7).x + offsetX2, nestPath4.get(num7).y + offsetY2);
					segment3 = new Segment(nestPath4.get(num7 + 1).x + offsetX2, nestPath4.get(num7 + 1).y + offsetY2);
					flag2 = Math.Abs((segment3.y - segment2.y) * direction.x - (segment3.x - segment2.x) * direction.y) < ᜀ;
					num = 31;
					continue;
				case 11:
					num9 = 0;
					goto IL_0294;
				case 20:
					if (true)
					{
					}
					num9 = 1;
					goto IL_0294;
				case 12:
				case 16:
					flag3 = num8 < nestPath3.size();
					num = 26;
					continue;
				case 26:
					if (flag3)
					{
						num4 = null;
						Segment segment4 = null;
						num7 = 0;
						num = 3;
					}
					else
					{
						num = 36;
					}
					continue;
				case 8:
				{
					num4 = num2;
					Segment segment4 = segment;
					num = 35;
					continue;
				}
				case 19:
					num10 = 1;
					goto IL_02f8;
				case 36:
					result = num6;
					num = 5;
					continue;
				case 21:
					num10 = 0;
					goto IL_02f8;
				case 13:
					if (flag5)
					{
						num = 8;
						continue;
					}
					goto case 35;
				case 25:
					num = (num2.HasValue ? 29 : 11);
					continue;
				case 37:
					if (flag7)
					{
						num = 30;
						continue;
					}
					goto case 32;
				case 32:
					num8++;
					num = 12;
					continue;
				case 27:
					num5 = num2;
					num3 = num4;
					num = 0;
					continue;
				case 0:
					num9 = ((num5 < num3) ? 1 : 0);
					goto IL_0294;
				case 34:
					nestPath4 = nestPath;
					nestPath3 = nestPath2;
					num6 = null;
					segment3 = null;
					num2 = null;
					num8 = 0;
					num = 16;
					continue;
				case 35:
					num = 38;
					continue;
				case 9:
					num = 22;
					continue;
				case 22:
					num = (num6.HasValue ? 2 : 19);
					continue;
				case 29:
					num = 6;
					continue;
				case 6:
					num = (num4.HasValue ? 27 : 20);
					continue;
				case 18:
					flag4 = nestPath2.get(0) != nestPath2.get(nestPath2.size() - 1);
					num = 24;
					continue;
				case 24:
					if (flag4)
					{
						num = 15;
						continue;
					}
					goto case 34;
				case 33:
					num = 23;
					continue;
				case 23:
					num = (num4.HasValue ? 9 : 21);
					continue;
				case 10:
					num = 17;
					continue;
				case 30:
					num6 = num4;
					num = 32;
					continue;
				case 7:
					nestPath.add(nestPath.get(0));
					num = 18;
					continue;
				case 31:
					if (!flag2)
					{
						num2 = pointDistance(segment, segment2, segment3, direction, null);
						num = 25;
					}
					else
					{
						num = 10;
					}
					continue;
				case 5:
					{
						return result;
					}
					IL_0294:
					flag5 = (byte)num9 != 0;
					num = 13;
					continue;
					IL_02f8:
					flag7 = (byte)num10 != 0;
					num = 37;
					continue;
				}
				break;
			}
		}
	}

	public static bool intersect(NestPath CA, NestPath CB)
	{
		switch (0)
		{
		}
		int num3 = default;
		int num6 = default;
		bool flag29 = default;
		int num4 = default;
		bool flag20 = default;
		int num8 = default;
		bool flag12 = default;
		int num7 = default;
		bool flag4 = default;
		Segment point = default;
		Segment point2 = default;
		Segment point3 = default;
		Segment point4 = default;
		Segment segment = default;
		Segment segment2 = default;
		Segment segment3 = default;
		bool flag28 = default;
		bool? flag26 = default;
		bool? flag25 = default;
		Segment segment4 = default;
		bool flag27 = default;
		bool? flag6 = default;
		bool flag7 = default;
		bool flag24 = default;
		bool result = default;
		bool flag23 = default;
		bool? flag21 = default;
		bool? flag19 = default;
		bool flag22 = default;
		bool flag18 = default;
		bool flag17 = default;
		bool? flag15 = default;
		bool? flag14 = default;
		bool flag16 = default;
		bool flag13 = default;
		bool flag11 = default;
		bool flag3 = default;
		bool? flag9 = default;
		bool? flag8 = default;
		bool flag10 = default;
		bool flag5 = default;
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			double offsetX = CA.offsetX;
			double offsetY = CA.offsetY;
			double offsetX2 = CB.offsetX;
			double offsetY2 = CB.offsetY;
			NestPath nestPath = new NestPath(CA);
			NestPath nestPath2 = new NestPath(CB);
			int num = 0;
			int num2 = 142;
			while (true)
			{
				int num21;
				int num5;
				int num22;
				int num14;
				int num30;
				int num27;
				int num23;
				int num19;
				int num16;
				int num11;
				int num9;
				int num31;
				int num29;
				int num28;
				int num26;
				int num25;
				int num24;
				int num20;
				int num18;
				int num17;
				int num15;
				int num13;
				int num12;
				int num10;
				switch (num2)
				{
				case 107:
					num2 = ((num3 == 0) ? 67 : 162);
					continue;
				case 162:
					num2 = 8;
					continue;
				case 8:
					num21 = num3 - 1;
					goto IL_0480;
				case 67:
					num21 = nestPath2.size() - 1;
					goto IL_0480;
				case 181:
					num2 = ((num == 0) ? 82 : 64);
					continue;
				case 64:
					num2 = 25;
					continue;
				case 25:
					num5 = num - 1;
					goto IL_04c9;
				case 82:
					num5 = nestPath.size() - 1;
					goto IL_04c9;
				case 20:
					num2 = ((num3 + 1 == nestPath2.size() - 1) ? 70 : 123);
					continue;
				case 123:
					num2 = 91;
					continue;
				case 91:
					num22 = num3 + 2;
					goto IL_0515;
				case 70:
					num22 = 0;
					goto IL_0515;
				case 62:
					num2 = ((num + 1 == nestPath.size() - 1) ? 166 : 188);
					continue;
				case 188:
					num2 = 29;
					continue;
				case 29:
					num14 = num + 2;
					goto IL_0561;
				case 166:
					num14 = 0;
					goto IL_0561;
				case 2:
					num2 = ((nestPath2.get(num6) == nestPath2.get(num3)) ? 49 : 191);
					continue;
				case 191:
					num2 = 179;
					continue;
				case 179:
					num2 = ((!almostEqual(nestPath2.get(num6).x, nestPath2.get(num3).x)) ? 37 : 3);
					continue;
				case 3:
					num2 = 1;
					continue;
				case 1:
					num30 = (almostEqual(nestPath2.get(num6).y, nestPath2.get(num3).y) ? 1 : 0);
					goto IL_0620;
				case 37:
					num30 = 0;
					goto IL_0620;
				case 49:
					num30 = 1;
					goto IL_0620;
				case 158:
					if (flag29)
					{
						num2 = 111;
						continue;
					}
					goto case 121;
				case 111:
					num2 = 103;
					continue;
				case 103:
					num2 = ((num6 == 0) ? 81 : 115);
					continue;
				case 115:
					num2 = 106;
					continue;
				case 106:
					num27 = num6 - 1;
					goto IL_0688;
				case 81:
					num27 = nestPath2.size() - 1;
					goto IL_0688;
				case 121:
					num2 = 57;
					continue;
				case 57:
					num2 = ((nestPath.get(num4) == nestPath.get(num)) ? 140 : 83);
					continue;
				case 83:
					num2 = 113;
					continue;
				case 113:
					num2 = ((!almostEqual(nestPath.get(num4).x, nestPath.get(num).x)) ? 21 : 178);
					continue;
				case 178:
					num2 = 192;
					continue;
				case 192:
					num23 = (almostEqual(nestPath.get(num4).y, nestPath.get(num).y) ? 1 : 0);
					goto IL_0756;
				case 21:
					num23 = 0;
					goto IL_0756;
				case 140:
					num23 = 1;
					goto IL_0756;
				case 84:
					if (flag20)
					{
						num2 = 31;
						continue;
					}
					goto case 15;
				case 31:
					num2 = 59;
					continue;
				case 59:
					num2 = ((num4 == 0) ? 135 : 86);
					continue;
				case 86:
					num2 = 161;
					continue;
				case 161:
					num19 = num4 - 1;
					goto IL_07be;
				case 135:
					num19 = nestPath.size() - 1;
					goto IL_07be;
				case 15:
					num2 = 34;
					continue;
				case 34:
					num2 = ((nestPath2.get(num8) == nestPath2.get(num3 + 1)) ? 27 : 75);
					continue;
				case 75:
					num2 = 149;
					continue;
				case 149:
					num2 = ((!almostEqual(nestPath2.get(num8).x, nestPath2.get(num3 + 1).x)) ? 110 : 14);
					continue;
				case 14:
					num2 = 173;
					continue;
				case 173:
					num16 = (almostEqual(nestPath2.get(num8).y, nestPath2.get(num3 + 1).y) ? 1 : 0);
					goto IL_0892;
				case 110:
					num16 = 0;
					goto IL_0892;
				case 27:
					num16 = 1;
					goto IL_0892;
				case 197:
					if (flag12)
					{
						num2 = 96;
						continue;
					}
					goto case 79;
				case 96:
					num2 = 42;
					continue;
				case 42:
					num2 = ((num8 == nestPath2.size() - 1) ? 172 : 175);
					continue;
				case 175:
					num2 = 168;
					continue;
				case 168:
					num11 = num8 + 1;
					goto IL_08fb;
				case 172:
					num11 = 0;
					goto IL_08fb;
				case 79:
					num2 = 200;
					continue;
				case 200:
					num2 = ((nestPath.get(num7) == nestPath.get(num + 1)) ? 63 : 129);
					continue;
				case 129:
					num2 = 55;
					continue;
				case 55:
					num2 = ((!almostEqual(nestPath.get(num7).x, nestPath.get(num + 1).x)) ? 28 : 141);
					continue;
				case 141:
					num2 = 187;
					continue;
				case 187:
					num9 = (almostEqual(nestPath.get(num7).y, nestPath.get(num + 1).y) ? 1 : 0);
					goto IL_09cf;
				case 28:
					num9 = 0;
					goto IL_09cf;
				case 63:
					num9 = 1;
					goto IL_09cf;
				case 97:
					if (true)
					{
					}
					if (flag4)
					{
						num2 = 131;
						continue;
					}
					goto case 152;
				case 131:
					num2 = 56;
					continue;
				case 56:
					num2 = ((num7 == nestPath.size() - 1) ? 171 : 39);
					continue;
				case 39:
					num2 = 159;
					continue;
				case 159:
					num31 = num7 + 1;
					goto IL_0a40;
				case 171:
					num31 = 0;
					goto IL_0a40;
				case 152:
					point = new Segment(nestPath.get(num4).x + offsetX, nestPath.get(num4).y + offsetY);
					point2 = new Segment(nestPath2.get(num6).x + offsetX2, nestPath2.get(num6).y + offsetY2);
					point3 = new Segment(nestPath.get(num7).x + offsetX, nestPath.get(num7).y + offsetY);
					point4 = new Segment(nestPath2.get(num8).x + offsetX2, nestPath2.get(num8).y + offsetY2);
					num2 = 143;
					continue;
				case 143:
					num2 = (onSegment(segment, segment2, segment3) ? 144 : 186);
					continue;
				case 186:
					num2 = 74;
					continue;
				case 74:
					num2 = ((!almostEqual(segment.x, segment3.x, 0.01)) ? 89 : 128);
					continue;
				case 128:
					num2 = 182;
					continue;
				case 182:
					num29 = (almostEqual(segment.y, segment3.y, 0.01) ? 1 : 0);
					goto IL_0b99;
				case 89:
					num29 = 0;
					goto IL_0b99;
				case 144:
					num29 = 1;
					goto IL_0b99;
				case 10:
					num2 = ((!flag28) ? 124 : 90);
					continue;
				case 90:
					flag26 = pointInPolygon(point2, nestPath);
					flag25 = pointInPolygon(segment4, nestPath);
					num2 = 156;
					continue;
				case 156:
					num2 = ((!flag26.HasValue) ? 6 : 199);
					continue;
				case 199:
					num2 = 151;
					continue;
				case 151:
					num28 = ((!flag25.HasValue) ? 1 : 0);
					goto IL_0c1d;
				case 6:
					num28 = 1;
					goto IL_0c1d;
				case 68:
					if (flag27)
					{
						num2 = 117;
						continue;
					}
					flag6 = flag26;
					flag7 = true;
					num2 = 53;
					continue;
				case 117:
					num2 = 85;
					continue;
				case 53:
					if (flag6 == flag7)
					{
						num2 = 167;
						continue;
					}
					goto case 66;
				case 167:
					flag6 = flag25;
					flag7 = false;
					num2 = 136;
					continue;
				case 136:
					num2 = ((flag6 == flag7) ? 150 : 66);
					continue;
				case 66:
					flag6 = flag26;
					flag7 = false;
					num2 = 24;
					continue;
				case 24:
					num2 = ((flag6 != flag7) ? 184 : 137);
					continue;
				case 137:
					flag6 = flag25;
					flag7 = true;
					num2 = 51;
					continue;
				case 51:
					num26 = ((flag6 == flag7) ? 1 : 0);
					goto IL_0d39;
				case 184:
					num26 = 0;
					goto IL_0d39;
				case 150:
					num26 = 1;
					goto IL_0d39;
				case 17:
					num2 = ((!flag24) ? 139 : 185);
					continue;
				case 185:
					result = true;
					num2 = 60;
					continue;
				case 124:
					num2 = (onSegment(segment, segment2, segment4) ? 18 : 120);
					continue;
				case 120:
					num2 = 194;
					continue;
				case 194:
					num2 = ((!almostEqual(segment2.x, segment4.x)) ? 163 : 130);
					continue;
				case 130:
					num2 = 40;
					continue;
				case 40:
					num25 = (almostEqual(segment2.y, segment4.y) ? 1 : 0);
					goto IL_0e17;
				case 163:
					num25 = 0;
					goto IL_0e17;
				case 18:
					num25 = 1;
					goto IL_0e17;
				case 126:
					num2 = ((!flag23) ? 183 : 23);
					continue;
				case 23:
					flag21 = pointInPolygon(segment3, nestPath);
					flag19 = pointInPolygon(point4, nestPath);
					num2 = 95;
					continue;
				case 95:
					num2 = ((!flag21.HasValue) ? 145 : 105);
					continue;
				case 105:
					num2 = 125;
					continue;
				case 125:
					num24 = ((!flag19.HasValue) ? 1 : 0);
					goto IL_0e9b;
				case 145:
					num24 = 1;
					goto IL_0e9b;
				case 73:
					if (flag22)
					{
						num2 = 196;
						continue;
					}
					flag6 = flag21;
					flag7 = true;
					num2 = 61;
					continue;
				case 196:
					num2 = 157;
					continue;
				case 61:
					if (flag6 == flag7)
					{
						num2 = 127;
						continue;
					}
					goto case 190;
				case 127:
					flag6 = flag19;
					flag7 = false;
					num2 = 122;
					continue;
				case 122:
					num2 = ((flag6 == flag7) ? 13 : 190);
					continue;
				case 190:
					flag6 = flag21;
					flag7 = false;
					num2 = 146;
					continue;
				case 146:
					num2 = ((flag6 != flag7) ? 99 : 26);
					continue;
				case 26:
					flag6 = flag19;
					flag7 = true;
					num2 = 65;
					continue;
				case 65:
					num20 = ((flag6 == flag7) ? 1 : 0);
					goto IL_0fb7;
				case 99:
					num20 = 0;
					goto IL_0fb7;
				case 13:
					num20 = 1;
					goto IL_0fb7;
				case 44:
					num2 = ((!flag18) ? 30 : 180);
					continue;
				case 180:
					result = true;
					num2 = 170;
					continue;
				case 183:
					num2 = (onSegment(segment3, segment4, segment) ? 98 : 116);
					continue;
				case 116:
					num2 = 32;
					continue;
				case 32:
					num2 = ((!almostEqual(segment.x, segment4.x)) ? 47 : 169);
					continue;
				case 169:
					num2 = 109;
					continue;
				case 109:
					num18 = (almostEqual(segment.y, segment4.y) ? 1 : 0);
					goto IL_1095;
				case 47:
					num18 = 0;
					goto IL_1095;
				case 98:
					num18 = 1;
					goto IL_1095;
				case 52:
					num2 = ((!flag17) ? 46 : 102);
					continue;
				case 102:
					flag15 = pointInPolygon(point, nestPath2);
					flag14 = pointInPolygon(segment2, nestPath2);
					num2 = 36;
					continue;
				case 36:
					num2 = ((!flag15.HasValue) ? 43 : 189);
					continue;
				case 189:
					num2 = 147;
					continue;
				case 147:
					num17 = ((!flag14.HasValue) ? 1 : 0);
					goto IL_1119;
				case 43:
					num17 = 1;
					goto IL_1119;
				case 88:
					if (flag16)
					{
						num2 = 87;
						continue;
					}
					flag6 = flag15;
					flag7 = true;
					num2 = 38;
					continue;
				case 87:
					num2 = 154;
					continue;
				case 38:
					if (flag6 == flag7)
					{
						num2 = 94;
						continue;
					}
					goto case 195;
				case 94:
					flag6 = flag14;
					flag7 = false;
					num2 = 155;
					continue;
				case 155:
					num2 = ((flag6 == flag7) ? 69 : 195);
					continue;
				case 195:
					flag6 = flag15;
					flag7 = false;
					num2 = 58;
					continue;
				case 58:
					num2 = ((flag6 != flag7) ? 54 : 50);
					continue;
				case 50:
					flag6 = flag14;
					flag7 = true;
					num2 = 4;
					continue;
				case 4:
					num15 = ((flag6 == flag7) ? 1 : 0);
					goto IL_1235;
				case 54:
					num15 = 0;
					goto IL_1235;
				case 69:
					num15 = 1;
					goto IL_1235;
				case 11:
					num2 = ((!flag13) ? 138 : 165);
					continue;
				case 165:
					result = true;
					num2 = 35;
					continue;
				case 46:
					num2 = (onSegment(segment3, segment4, segment2) ? 76 : 134);
					continue;
				case 134:
					num2 = 16;
					continue;
				case 16:
					num2 = ((!almostEqual(segment2.x, segment3.x)) ? 193 : 164);
					continue;
				case 164:
					num2 = 19;
					continue;
				case 19:
					num13 = (almostEqual(segment2.y, segment3.y) ? 1 : 0);
					goto IL_1313;
				case 193:
					num13 = 0;
					goto IL_1313;
				case 76:
					num13 = 1;
					goto IL_1313;
				case 148:
				{
					if (flag11)
					{
						num2 = 12;
						continue;
					}
					Segment a = segment3;
					Segment b = segment4;
					Segment e = segment;
					Segment f = segment2;
					flag6 = null;
					Segment segment5 = lineIntersect(a, b, e, f, flag6);
					flag3 = segment5 != null;
					num2 = 176;
					continue;
				}
				case 12:
					flag9 = pointInPolygon(segment, nestPath2);
					flag8 = pointInPolygon(point3, nestPath2);
					num2 = 93;
					continue;
				case 93:
					num2 = ((!flag9.HasValue) ? 119 : 0);
					continue;
				case 0:
					num2 = 101;
					continue;
				case 101:
					num12 = ((!flag8.HasValue) ? 1 : 0);
					goto IL_1397;
				case 119:
					num12 = 1;
					goto IL_1397;
				case 7:
					if (flag10)
					{
						num2 = 33;
						continue;
					}
					flag6 = flag9;
					flag7 = true;
					num2 = 153;
					continue;
				case 33:
					num2 = 48;
					continue;
				case 153:
					if (flag6 == flag7)
					{
						num2 = 41;
						continue;
					}
					goto case 112;
				case 41:
					flag6 = flag8;
					flag7 = false;
					num2 = 108;
					continue;
				case 108:
					num2 = ((flag6 == flag7) ? 71 : 112);
					continue;
				case 112:
					flag6 = flag9;
					flag7 = false;
					num2 = 114;
					continue;
				case 114:
					num2 = ((flag6 != flag7) ? 77 : 133);
					continue;
				case 133:
					flag6 = flag8;
					flag7 = true;
					num2 = 45;
					continue;
				case 45:
					num10 = ((flag6 == flag7) ? 1 : 0);
					goto IL_14b3;
				case 77:
					num10 = 0;
					goto IL_14b3;
				case 71:
					num10 = 1;
					goto IL_14b3;
				case 174:
					num2 = ((!flag5) ? 5 : 160);
					continue;
				case 160:
					result = true;
					num2 = 72;
					continue;
				case 176:
					num2 = ((!flag3) ? 198 : 80);
					continue;
				case 80:
					result = true;
					num2 = 22;
					continue;
				case 5:
				case 30:
				case 48:
				case 85:
				case 138:
				case 139:
				case 154:
				case 157:
				case 198:
					num3++;
					num2 = 92;
					continue;
				case 92:
				case 104:
					flag2 = num3 < nestPath2.size() - 1;
					num2 = 132;
					continue;
				case 132:
					if (flag2)
					{
						segment = new Segment(nestPath.get(num).x + offsetX, nestPath.get(num).y + offsetY);
						segment2 = new Segment(nestPath.get(num + 1).x + offsetX, nestPath.get(num + 1).y + offsetY);
						segment3 = new Segment(nestPath2.get(num3).x + offsetX2, nestPath2.get(num3).y + offsetY2);
						segment4 = new Segment(nestPath2.get(num3 + 1).x + offsetX2, nestPath2.get(num3 + 1).y + offsetY2);
						num2 = 107;
					}
					else
					{
						num2 = 9;
					}
					continue;
				case 9:
					num++;
					num2 = 100;
					continue;
				case 100:
				case 142:
					flag = num < nestPath.size() - 1;
					num2 = 177;
					continue;
				case 177:
					if (flag)
					{
						num3 = 0;
						num2 = 104;
					}
					else
					{
						num2 = 78;
					}
					continue;
				case 78:
					result = false;
					num2 = 118;
					continue;
				case 22:
				case 35:
				case 60:
				case 72:
				case 118:
				case 170:
					{
						return result;
					}
					IL_04c9:
					num4 = num5;
					num2 = 20;
					continue;
					IL_09cf:
					flag4 = (byte)num9 != 0;
					num2 = 97;
					continue;
					IL_14b3:
					flag5 = (byte)num10 != 0;
					num2 = 174;
					continue;
					IL_1397:
					flag10 = (byte)num12 != 0;
					num2 = 7;
					continue;
					IL_08fb:
					num8 = num11;
					num2 = 79;
					continue;
					IL_1313:
					flag11 = (byte)num13 != 0;
					num2 = 148;
					continue;
					IL_1235:
					flag13 = (byte)num15 != 0;
					num2 = 11;
					continue;
					IL_0892:
					flag12 = (byte)num16 != 0;
					num2 = 197;
					continue;
					IL_0561:
					num7 = num14;
					num2 = 2;
					continue;
					IL_1119:
					flag16 = (byte)num17 != 0;
					num2 = 88;
					continue;
					IL_1095:
					flag17 = (byte)num18 != 0;
					num2 = 52;
					continue;
					IL_07be:
					num4 = num19;
					num2 = 15;
					continue;
					IL_0fb7:
					flag18 = (byte)num20 != 0;
					num2 = 44;
					continue;
					IL_0e9b:
					flag22 = (byte)num24 != 0;
					num2 = 73;
					continue;
					IL_0756:
					flag20 = (byte)num23 != 0;
					num2 = 84;
					continue;
					IL_0e17:
					flag23 = (byte)num25 != 0;
					num2 = 126;
					continue;
					IL_0515:
					num8 = num22;
					num2 = 62;
					continue;
					IL_0d39:
					flag24 = (byte)num26 != 0;
					num2 = 17;
					continue;
					IL_0688:
					num6 = num27;
					num2 = 121;
					continue;
					IL_0480:
					num6 = num21;
					num2 = 181;
					continue;
					IL_0c1d:
					flag27 = (byte)num28 != 0;
					num2 = 68;
					continue;
					IL_0b99:
					flag28 = (byte)num29 != 0;
					num2 = 10;
					continue;
					IL_0a40:
					num7 = num31;
					num2 = 152;
					continue;
					IL_0620:
					flag29 = (byte)num30 != 0;
					num2 = 158;
					continue;
				}
				break;
			}
		}
	}

	public static Segment lineIntersect(Segment A, Segment B, Segment E, Segment F, bool? infinite)
	{
		switch (0)
		{
		}
		bool flag5 = default;
		Segment result = default;
		bool flag3 = default;
		bool flag2 = default;
		bool flag6 = default;
		bool flag4 = default;
		bool flag = default;
		while (true)
		{
			double num = B.y - A.y;
			double num2 = A.x - B.x;
			double num3 = B.x * A.y - A.x * B.y;
			double num4 = F.y - E.y;
			double num5 = E.x - F.x;
			double num6 = F.x * E.y - E.x * F.y;
			double num7 = num * num5 - num4 * num2;
			double num8 = (num2 * num6 - num5 * num3) / num7;
			double num9 = (num4 * num3 - num * num6) / num7;
			int num10 = 3;
			while (true)
			{
				int num15;
				int num12;
				int num13;
				int num16;
				int num14;
				int num11;
				switch (num10)
				{
				case 3:
					num10 = (double.IsInfinity(num8) ? 27 : 63);
					continue;
				case 63:
					num10 = 52;
					continue;
				case 52:
					num15 = (double.IsInfinity(num9) ? 1 : 0);
					goto IL_0235;
				case 27:
					num15 = 1;
					goto IL_0235;
				case 76:
					num10 = ((!flag5) ? 9 : 12);
					continue;
				case 12:
					result = null;
					num10 = 15;
					continue;
				case 9:
					num10 = ((!infinite.HasValue) ? 61 : 70);
					continue;
				case 70:
					num10 = 19;
					continue;
				case 19:
					num12 = ((!infinite.Value) ? 1 : 0);
					goto IL_02b4;
				case 61:
					num12 = 1;
					goto IL_02b4;
				case 34:
					if (flag3)
					{
						num10 = 13;
						continue;
					}
					goto case 58;
				case 13:
					num10 = 6;
					continue;
				case 6:
					num10 = ((!(Math.Abs(A.x - B.x) > ᜀ)) ? 32 : 65);
					continue;
				case 65:
					num10 = 17;
					continue;
				case 17:
					num10 = ((A.x < B.x) ? 68 : 71);
					continue;
				case 71:
					num10 = 28;
					continue;
				case 28:
					num10 = ((num8 > A.x) ? 49 : 41);
					continue;
				case 41:
					num10 = 8;
					continue;
				case 8:
					num13 = ((num8 < B.x) ? 1 : 0);
					goto IL_03df;
				case 49:
					num13 = 1;
					goto IL_03df;
				case 68:
					num10 = ((num8 < A.x) ? 73 : 43);
					continue;
				case 43:
					num10 = 31;
					continue;
				case 31:
					num13 = ((num8 > B.x) ? 1 : 0);
					goto IL_03df;
				case 73:
					num13 = 1;
					goto IL_03df;
				case 32:
					num13 = 0;
					goto IL_03df;
				case 10:
					num10 = ((!flag2) ? 66 : 26);
					continue;
				case 26:
					result = null;
					num10 = 69;
					continue;
				case 66:
					num10 = ((!(Math.Abs(A.y - B.y) > ᜀ)) ? 57 : 37);
					continue;
				case 37:
					num10 = 20;
					continue;
				case 20:
					if (!(A.y < B.y))
					{
						num10 = 55;
						continue;
					}
					if (true)
					{
					}
					num10 = 72;
					continue;
				case 55:
					num10 = 0;
					continue;
				case 0:
					num10 = ((num9 > A.y) ? 30 : 44);
					continue;
				case 44:
					num10 = 42;
					continue;
				case 42:
					num16 = ((num9 < B.y) ? 1 : 0);
					goto IL_0522;
				case 30:
					num16 = 1;
					goto IL_0522;
				case 72:
					num10 = ((num9 < A.y) ? 25 : 22);
					continue;
				case 22:
					num10 = 11;
					continue;
				case 11:
					num16 = ((num9 > B.y) ? 1 : 0);
					goto IL_0522;
				case 25:
					num16 = 1;
					goto IL_0522;
				case 57:
					num16 = 0;
					goto IL_0522;
				case 36:
					num10 = ((!flag6) ? 59 : 64);
					continue;
				case 64:
					result = null;
					num10 = 40;
					continue;
				case 59:
					num10 = ((!(Math.Abs(E.x - F.x) > ᜀ)) ? 45 : 33);
					continue;
				case 33:
					num10 = 2;
					continue;
				case 2:
					num10 = ((E.x < F.x) ? 56 : 51);
					continue;
				case 51:
					num10 = 60;
					continue;
				case 60:
					num10 = ((num8 > E.x) ? 24 : 50);
					continue;
				case 50:
					num10 = 78;
					continue;
				case 78:
					num14 = ((num8 < F.x) ? 1 : 0);
					goto IL_065d;
				case 24:
					num14 = 1;
					goto IL_065d;
				case 56:
					num10 = ((num8 < E.x) ? 48 : 7);
					continue;
				case 7:
					num10 = 14;
					continue;
				case 14:
					num14 = ((num8 > F.x) ? 1 : 0);
					goto IL_065d;
				case 48:
					num14 = 1;
					goto IL_065d;
				case 45:
					num14 = 0;
					goto IL_065d;
				case 1:
					num10 = ((!flag4) ? 53 : 39);
					continue;
				case 39:
					result = null;
					num10 = 47;
					continue;
				case 53:
					num10 = ((!(Math.Abs(E.y - F.y) > ᜀ)) ? 62 : 4);
					continue;
				case 4:
					num10 = 16;
					continue;
				case 16:
					num10 = ((E.y < F.y) ? 23 : 18);
					continue;
				case 18:
					num10 = 35;
					continue;
				case 35:
					num10 = ((num9 > E.y) ? 38 : 29);
					continue;
				case 29:
					num10 = 21;
					continue;
				case 21:
					num11 = ((num9 < F.y) ? 1 : 0);
					goto IL_0798;
				case 38:
					num11 = 1;
					goto IL_0798;
				case 23:
					num10 = ((num9 < E.y) ? 74 : 5);
					continue;
				case 5:
					num10 = 54;
					continue;
				case 54:
					num11 = ((num9 > F.y) ? 1 : 0);
					goto IL_0798;
				case 74:
					num11 = 1;
					goto IL_0798;
				case 62:
					num11 = 0;
					goto IL_0798;
				case 67:
					num10 = ((!flag) ? 58 : 77);
					continue;
				case 77:
					result = null;
					num10 = 46;
					continue;
				case 58:
					result = new Segment(num8, num9);
					num10 = 75;
					continue;
				case 15:
				case 40:
				case 46:
				case 47:
				case 69:
				case 75:
					{
						return result;
					}
					IL_02b4:
					flag3 = (byte)num12 != 0;
					num10 = 34;
					continue;
					IL_0798:
					flag = (byte)num11 != 0;
					num10 = 67;
					continue;
					IL_03df:
					flag2 = (byte)num13 != 0;
					num10 = 10;
					continue;
					IL_065d:
					flag4 = (byte)num14 != 0;
					num10 = 1;
					continue;
					IL_0235:
					flag5 = (byte)num15 != 0;
					num10 = 76;
					continue;
					IL_0522:
					flag6 = (byte)num16 != 0;
					num10 = 36;
					continue;
				}
				break;
			}
		}
	}

	public static double? polygonSlideDistance(NestPath TA, NestPath TB, Segment direction, bool ignoreNegative)
	{
		switch (0)
		{
		}
		bool flag3 = default;
		double? num7 = default;
		double? num3 = default;
		double num8 = default;
		bool flag6 = default;
		int num5 = default;
		NestPath nestPath3 = default;
		Segment segment = default;
		Segment segment2 = default;
		Segment segment3 = default;
		NestPath nestPath4 = default;
		int num6 = default;
		Segment segment4 = default;
		double? num4 = default;
		Segment segment5 = default;
		double? result = default;
		double? num11 = default;
		bool flag7 = default;
		bool flag5 = default;
		bool flag4 = default;
		bool flag2 = default;
		while (true)
		{
			double offsetX = TA.offsetX;
			double offsetY = TA.offsetY;
			double offsetX2 = TB.offsetX;
			double offsetY2 = TB.offsetY;
			NestPath nestPath = new NestPath(TA);
			NestPath nestPath2 = new NestPath(TB);
			bool flag = nestPath.get(0) != nestPath.get(nestPath.size() - 1);
			int num = 30;
			while (true)
			{
				int num9;
				int num2;
				int num10;
				switch (num)
				{
				case 30:
					if (flag)
					{
						if (true)
						{
						}
						num = 41;
						continue;
					}
					goto case 35;
				case 24:
					num = 9;
					continue;
				case 35:
					flag3 = nestPath2.get(0) != nestPath2.get(nestPath2.size() - 1);
					num = 19;
					continue;
				case 19:
					if (flag3)
					{
						num = 31;
						continue;
					}
					goto case 33;
				case 10:
					num9 = 0;
					goto IL_063e;
				case 21:
					num7 = num3;
					num8 = 0.0;
					num = 12;
					continue;
				case 12:
					if (!(num7 > num8))
					{
						num = 45;
						continue;
					}
					goto IL_03d7;
				case 16:
				case 32:
					flag6 = num5 < nestPath3.size() - 1;
					num = 4;
					continue;
				case 4:
					if (!flag6)
					{
						num = 22;
						continue;
					}
					segment = new Segment(nestPath3.get(num5).x + offsetX, nestPath3.get(num5).y + offsetY);
					segment2 = new Segment(nestPath3.get(num5 + 1).x + offsetX, nestPath3.get(num5 + 1).y + offsetY);
					segment3 = new Segment(nestPath4.get(num6).x + offsetX2, nestPath4.get(num6).y + offsetY2);
					segment4 = new Segment(nestPath4.get(num6 + 1).x + offsetX2, nestPath4.get(num6 + 1).y + offsetY2);
					num = 37;
					continue;
				case 13:
					num2 = 1;
					goto IL_0504;
				case 29:
					num = ((!num3.HasValue) ? 1 : 15);
					continue;
				case 33:
				{
					nestPath3 = nestPath;
					nestPath4 = nestPath2;
					num4 = null;
					segment5 = normalizeVector(direction);
					Segment segment6 = new Segment(segment5.y, 0.0 - segment5.x);
					Segment segment7 = new Segment(0.0 - segment5.x, 0.0 - segment5.y);
					segment4 = null;
					num6 = 0;
					num = 43;
					continue;
				}
				case 45:
					num = 39;
					continue;
				case 39:
					num10 = (almostEqual(num3.Value, 0.0) ? 1 : 0);
					goto IL_0541;
				case 25:
					num9 = 1;
					goto IL_063e;
				case 26:
					num = 28;
					continue;
				case 42:
					result = num4;
					num = 0;
					continue;
				case 6:
					num11 = num3;
					num7 = num4;
					num = 14;
					continue;
				case 14:
					num2 = ((num11 < num7) ? 1 : 0);
					goto IL_0504;
				case 31:
					nestPath2.add(nestPath2.get(0));
					num = 33;
					continue;
				case 38:
					num = 27;
					continue;
				case 27:
					num = ((!almostEqual(segment.y, segment2.y)) ? 2 : 25);
					continue;
				case 36:
					num10 = 1;
					goto IL_0541;
				case 40:
					num = 24;
					continue;
				case 11:
					num = 20;
					continue;
				case 20:
					if (ignoreNegative)
					{
						num = 21;
						continue;
					}
					goto IL_03d7;
				case 22:
					num6++;
					num = 5;
					continue;
				case 7:
					num = 46;
					continue;
				case 46:
					num9 = (almostEqual(segment3.y, segment4.y) ? 1 : 0);
					goto IL_063e;
				case 15:
					num = 8;
					continue;
				case 8:
					num = (num4.HasValue ? 6 : 13);
					continue;
				case 9:
				case 28:
					num5++;
					num = 16;
					continue;
				case 5:
				case 43:
					flag7 = num6 < nestPath4.size() - 1;
					num = 23;
					continue;
				case 23:
					if (flag7)
					{
						num5 = 0;
						num = 32;
					}
					else
					{
						num = 42;
					}
					continue;
				case 2:
					num = 3;
					continue;
				case 3:
					num = (almostEqual(segment3.x, segment4.x) ? 7 : 10);
					continue;
				case 44:
					if (flag5)
					{
						num = 11;
						continue;
					}
					goto case 24;
				case 18:
					num4 = num3;
					num = 40;
					continue;
				case 34:
					if (flag4)
					{
						num = 18;
						continue;
					}
					goto case 40;
				case 37:
					if (almostEqual(segment.x, segment2.x))
					{
						num = 38;
						continue;
					}
					goto case 2;
				case 17:
					if (!flag2)
					{
						num3 = segmentDistance(segment, segment2, segment3, segment4, segment5);
						num = 29;
					}
					else
					{
						num = 26;
					}
					continue;
				case 1:
					num2 = 0;
					goto IL_0504;
				case 41:
					nestPath.add(nestPath.get(0));
					num = 35;
					continue;
				case 0:
					{
						return result;
					}
					IL_0504:
					flag5 = (byte)num2 != 0;
					num = 44;
					continue;
					IL_03d7:
					num = 36;
					continue;
					IL_063e:
					flag2 = (byte)num9 != 0;
					num = 17;
					continue;
					IL_0541:
					flag4 = (byte)num10 != 0;
					num = 34;
					continue;
				}
				break;
			}
		}
	}

	public static Segment normalizeVector(Segment v)
	{
		switch (0)
		{
		}
		Segment result = default;
		while (true)
		{
			bool flag = almostEqual(v.x * v.x + v.y * v.y, 1.0);
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					if (flag)
					{
						num = 1;
						continue;
					}
					double num2 = Math.Sqrt(v.x * v.x + v.y * v.y);
					double num3 = 1.0 / num2;
					result = new Segment(v.x * num3, v.y * num3);
					num = 3;
					continue;
				}
				case 1:
					result = v;
					if (true)
					{
					}
					num = 0;
					continue;
				case 0:
				case 3:
					return result;
				}
				break;
			}
		}
	}

	public static double? segmentDistance(Segment A, Segment B, Segment E, Segment F, Segment direction)
	{
		switch (0)
		{
		}
		bool flag2 = default;
		double? num20 = default;
		double? result = default;
		bool flag15 = default;
		bool flag23 = default;
		double num24 = default;
		double a2 = default;
		double a = default;
		bool flag17 = default;
		List<double?> list = default;
		bool flag4 = default;
		Segment segment2 = default;
		Segment segment3 = default;
		bool flag12 = default;
		double num28 = default;
		bool flag10 = default;
		bool flag8 = default;
		bool flag5 = default;
		bool flag25 = default;
		double? item4 = default;
		bool flag24 = default;
		double? num47 = default;
		double num25 = default;
		bool flag22 = default;
		bool hasValue4 = default;
		bool flag21 = default;
		bool flag20 = default;
		bool flag19 = default;
		double? item3 = default;
		bool flag18 = default;
		double? num35 = default;
		bool flag16 = default;
		bool hasValue3 = default;
		bool flag14 = default;
		double? item2 = default;
		bool flag13 = default;
		double? num30 = default;
		bool flag11 = default;
		bool hasValue2 = default;
		bool flag9 = default;
		double? item = default;
		bool flag7 = default;
		double? num23 = default;
		bool flag6 = default;
		bool hasValue = default;
		bool flag3 = default;
		double num19 = default;
		List<double?>.Enumerator enumerator = default;
		double value = default;
		bool flag = default;
		while (true)
		{
			double num = 0.001;
			Segment segment = new Segment(direction.y, 0.0 - direction.x);
			Segment normal = new Segment(0.0 - direction.x, 0.0 - direction.y);
			double num2 = A.x * segment.x + A.y * segment.y;
			double num3 = B.x * segment.x + B.y * segment.y;
			double num4 = E.x * segment.x + E.y * segment.y;
			double num5 = F.x * segment.x + F.y * segment.y;
			double num6 = A.x * direction.x + A.y * direction.y;
			double num7 = B.x * direction.x + B.y * direction.y;
			double num8 = E.x * direction.x + E.y * direction.y;
			double num9 = F.x * direction.x + F.y * direction.y;
			double num10 = Math.Min(num6, num7);
			double num11 = Math.Max(num6, num7);
			double num12 = Math.Max(num8, num9);
			double num13 = Math.Min(num8, num9);
			double num14 = Math.Min(num2, num3);
			double num15 = Math.Max(num2, num3);
			double num16 = Math.Max(num4, num5);
			double num17 = Math.Min(num4, num5);
			int num18 = 135;
			while (true)
			{
				int num21;
				int num39;
				int num48;
				int num40;
				int num32;
				int num50;
				int num49;
				int num46;
				int num41;
				int num38;
				int num34;
				int num33;
				int num31;
				int num29;
				int num27;
				int num26;
				int num22;
				switch (num18)
				{
				case 135:
					num18 = (almostEqual(num15, num17, num) ? 38 : 69);
					continue;
				case 69:
					num18 = 47;
					continue;
				case 47:
					num21 = (almostEqual(num14, num16, num) ? 1 : 0);
					goto IL_0462;
				case 38:
					num21 = 1;
					goto IL_0462;
				case 4:
					num18 = ((!flag2) ? 149 : 103);
					continue;
				case 103:
					num20 = null;
					result = num20;
					num18 = 73;
					continue;
				case 149:
					num18 = ((num15 < num17) ? 10 : 30);
					continue;
				case 30:
					num18 = 66;
					continue;
				case 66:
					num39 = ((num14 > num16) ? 1 : 0);
					goto IL_04e3;
				case 10:
					num39 = 1;
					goto IL_04e3;
				case 44:
					num18 = ((!flag15) ? 127 : 92);
					continue;
				case 92:
					num20 = null;
					result = num20;
					num18 = 7;
					continue;
				case 127:
					if (num15 > num16)
					{
						num18 = 8;
						continue;
					}
					goto case 22;
				case 8:
					num18 = 98;
					continue;
				case 98:
					num18 = ((num14 < num17) ? 26 : 22);
					continue;
				case 22:
					num18 = 158;
					continue;
				case 158:
					num18 = ((!(num16 > num15)) ? 43 : 137);
					continue;
				case 137:
					num18 = 67;
					continue;
				case 67:
					num48 = ((num17 < num14) ? 1 : 0);
					goto IL_05b5;
				case 43:
					num48 = 0;
					goto IL_05b5;
				case 26:
					num48 = 1;
					goto IL_05b5;
				case 76:
				{
					if (flag23)
					{
						num18 = 109;
						continue;
					}
					double num42 = Math.Min(num15, num16);
					double num43 = Math.Max(num14, num17);
					double num44 = Math.Max(num15, num16);
					double num45 = Math.Min(num14, num17);
					num24 = (num42 - num43) / (num44 - num45);
					num18 = 77;
					continue;
				}
				case 109:
					num24 = 1.0;
					num18 = 0;
					continue;
				case 0:
				case 77:
					a2 = (E.y - A.y) * (B.x - A.x) - (E.x - A.x) * (B.y - A.y);
					a = (F.y - A.y) * (B.x - A.x) - (F.x - A.x) * (B.y - A.y);
					num18 = 124;
					continue;
				case 124:
					num18 = ((!almostEqual(a2, 0.0)) ? 17 : 19);
					continue;
				case 19:
					num18 = 152;
					continue;
				case 152:
					num40 = (almostEqual(a, 0.0) ? 1 : 0);
					goto IL_0704;
				case 17:
					num40 = 0;
					goto IL_0704;
				case 129:
					if (flag17)
					{
						num18 = 18;
						continue;
					}
					list = new List<double?>();
					flag4 = almostEqual(num2, num4);
					num18 = 11;
					continue;
				case 18:
				{
					segment2 = new Segment(B.y - A.y, A.x - B.x);
					segment3 = new Segment(F.y - E.y, E.x - F.x);
					double num36 = Math.Sqrt(segment2.x * segment2.x + segment2.y * segment2.y);
					segment2.x /= num36;
					segment2.y /= num36;
					double num37 = Math.Sqrt(segment3.x * segment3.x + segment3.y * segment3.y);
					segment3.x /= num37;
					segment3.y /= num37;
					num18 = 88;
					continue;
				}
				case 88:
					num18 = ((!(Math.Abs(segment2.y * segment3.x - segment2.x * segment3.y) < num)) ? 40 : 157);
					continue;
				case 157:
					num18 = 20;
					continue;
				case 20:
					num32 = ((segment2.y * segment3.y + segment2.x * segment3.x < 0.0) ? 1 : 0);
					goto IL_087e;
				case 40:
					num32 = 0;
					goto IL_087e;
				case 21:
					if (flag12)
					{
						num18 = 146;
						continue;
					}
					goto case 131;
				case 146:
					num28 = segment2.y * direction.y + segment2.x * direction.x;
					flag10 = almostEqual(num28, 0.0, num);
					num18 = 59;
					continue;
				case 59:
					if (flag10)
					{
						num18 = 53;
						continue;
					}
					flag8 = num28 < 0.0;
					num18 = 70;
					continue;
				case 53:
					num20 = null;
					result = num20;
					num18 = 6;
					continue;
				case 70:
					num18 = ((!flag8) ? 131 : 114);
					continue;
				case 114:
					result = 0.0;
					num18 = 139;
					continue;
				case 131:
					num20 = null;
					result = num20;
					num18 = 28;
					continue;
				case 11:
					if (flag4)
					{
						num18 = 151;
						continue;
					}
					flag5 = almostEqual(num2, num5);
					num18 = 35;
					continue;
				case 151:
					list.Add(num6 - num8);
					num18 = 138;
					continue;
				case 35:
					num18 = ((!flag5) ? 94 : 37);
					continue;
				case 37:
					list.Add(num6 - num9);
					num18 = 86;
					continue;
				case 94:
					num18 = ((!(num2 > num17)) ? 13 : 36);
					continue;
				case 36:
					num18 = 68;
					continue;
				case 68:
					num50 = ((num2 < num16) ? 1 : 0);
					goto IL_0a6f;
				case 13:
					num50 = 0;
					goto IL_0a6f;
				case 142:
					if (flag25)
					{
						num18 = 31;
						continue;
					}
					goto case 46;
				case 31:
					item4 = pointDistance(A, E, F, normal, false);
					num18 = 141;
					continue;
				case 141:
					num18 = ((!item4.HasValue) ? 125 : 80);
					continue;
				case 80:
					num18 = 85;
					continue;
				case 85:
					num49 = (almostEqual(item4.Value, 0.0) ? 1 : 0);
					goto IL_0b02;
				case 125:
					num49 = 0;
					goto IL_0b02;
				case 27:
					if (flag24)
					{
						num18 = 112;
						continue;
					}
					goto case 12;
				case 112:
					num47 = pointDistance(B, E, F, normal, true);
					num20 = num47;
					num25 = 0.0;
					num18 = 87;
					continue;
				case 87:
					num18 = ((num20 < num25) ? 71 : 134);
					continue;
				case 134:
					num18 = 83;
					continue;
				case 83:
					num46 = (almostEqual(num47.Value * num24, 0.0) ? 1 : 0);
					goto IL_0bab;
				case 71:
					num46 = 1;
					goto IL_0bab;
				case 58:
					if (flag22)
					{
						num18 = 91;
						continue;
					}
					goto case 140;
				case 91:
					item4 = null;
					num18 = 140;
					continue;
				case 140:
					num18 = 12;
					continue;
				case 12:
					hasValue4 = item4.HasValue;
					num18 = 104;
					continue;
				case 104:
					if (hasValue4)
					{
						num18 = 72;
						continue;
					}
					goto case 65;
				case 72:
					list.Add(item4);
					num18 = 65;
					continue;
				case 65:
					num18 = 46;
					continue;
				case 46:
				case 86:
				case 138:
					flag21 = almostEqual(num3, num4);
					num18 = 117;
					continue;
				case 117:
					if (flag21)
					{
						num18 = 143;
						continue;
					}
					flag20 = almostEqual(num3, num5);
					num18 = 123;
					continue;
				case 143:
					list.Add(num7 - num8);
					num18 = 147;
					continue;
				case 123:
					num18 = ((!flag20) ? 61 : 41);
					continue;
				case 41:
					list.Add(num7 - num9);
					num18 = 2;
					continue;
				case 61:
					num18 = ((!(num3 > num17)) ? 60 : 105);
					continue;
				case 105:
					num18 = 5;
					continue;
				case 5:
					num41 = ((num3 < num16) ? 1 : 0);
					goto IL_0d21;
				case 60:
					num41 = 0;
					goto IL_0d21;
				case 154:
					if (flag19)
					{
						num18 = 144;
						continue;
					}
					goto case 2;
				case 144:
					item3 = pointDistance(B, E, F, normal, false);
					num18 = 100;
					continue;
				case 100:
					num18 = ((!item3.HasValue) ? 29 : 101);
					continue;
				case 101:
					num18 = 107;
					continue;
				case 107:
					num38 = (almostEqual(item3.Value, 0.0) ? 1 : 0);
					goto IL_0dac;
				case 29:
					num38 = 0;
					goto IL_0dac;
				case 126:
					if (flag18)
					{
						num18 = 95;
						continue;
					}
					goto case 90;
				case 95:
					num35 = pointDistance(A, E, F, normal, true);
					num20 = num35;
					num25 = 0.0;
					num18 = 106;
					continue;
				case 106:
					num18 = ((num20 < num25) ? 116 : 148);
					continue;
				case 148:
					num18 = 55;
					continue;
				case 55:
					num34 = (almostEqual(num35.Value * num24, 0.0) ? 1 : 0);
					goto IL_0e55;
				case 116:
					num34 = 1;
					goto IL_0e55;
				case 108:
					if (flag16)
					{
						num18 = 63;
						continue;
					}
					goto case 1;
				case 63:
					item3 = null;
					num18 = 1;
					continue;
				case 1:
					num18 = 90;
					continue;
				case 90:
					hasValue3 = item3.HasValue;
					num18 = 150;
					continue;
				case 150:
					if (hasValue3)
					{
						num18 = 89;
						continue;
					}
					goto case 51;
				case 89:
					list.Add(item3);
					num18 = 51;
					continue;
				case 51:
					num18 = 25;
					continue;
				case 2:
				case 25:
				case 147:
					num18 = 24;
					continue;
				case 24:
					num18 = ((!(num4 > num14)) ? 78 : 75);
					continue;
				case 75:
					num18 = 122;
					continue;
				case 122:
					num33 = ((num4 < num15) ? 1 : 0);
					goto IL_0f2f;
				case 78:
					num33 = 0;
					goto IL_0f2f;
				case 34:
					if (flag14)
					{
						num18 = 49;
						continue;
					}
					goto case 48;
				case 49:
					item2 = pointDistance(E, A, B, direction, false);
					num18 = 84;
					continue;
				case 84:
					num18 = ((!item2.HasValue) ? 156 : 82);
					continue;
				case 82:
					num18 = 16;
					continue;
				case 16:
					num31 = (almostEqual(item2.Value, 0.0) ? 1 : 0);
					goto IL_0fbb;
				case 156:
					num31 = 0;
					goto IL_0fbb;
				case 159:
					if (flag13)
					{
						num18 = 113;
						continue;
					}
					goto case 54;
				case 113:
					num30 = pointDistance(F, A, B, direction, true);
					num20 = num30;
					num25 = 0.0;
					num18 = 133;
					continue;
				case 133:
					num18 = ((num20 < num25) ? 9 : 64);
					continue;
				case 64:
					num18 = 50;
					continue;
				case 50:
					num29 = (almostEqual(num30.Value * num24, 0.0) ? 1 : 0);
					goto IL_1065;
				case 9:
					num29 = 1;
					goto IL_1065;
				case 97:
					if (flag11)
					{
						num18 = 96;
						continue;
					}
					goto case 130;
				case 96:
					item2 = null;
					num18 = 130;
					continue;
				case 130:
					num18 = 54;
					continue;
				case 54:
					hasValue2 = item2.HasValue;
					num18 = 56;
					continue;
				case 56:
					if (hasValue2)
					{
						num18 = 33;
						continue;
					}
					goto case 42;
				case 33:
					list.Add(item2);
					num18 = 42;
					continue;
				case 42:
					num18 = 48;
					continue;
				case 48:
					num18 = 153;
					continue;
				case 153:
					num18 = ((!(num5 > num14)) ? 93 : 128);
					continue;
				case 128:
					num18 = 39;
					continue;
				case 39:
					num27 = ((num5 < num15) ? 1 : 0);
					goto IL_113f;
				case 93:
					num27 = 0;
					goto IL_113f;
				case 120:
					if (flag9)
					{
						num18 = 62;
						continue;
					}
					goto case 3;
				case 62:
					item = pointDistance(F, A, B, direction, false);
					num18 = 14;
					continue;
				case 14:
					num18 = ((!item.HasValue) ? 119 : 121);
					continue;
				case 121:
					num18 = 118;
					continue;
				case 118:
					num26 = (almostEqual(item.Value, 0.0) ? 1 : 0);
					goto IL_11cb;
				case 119:
					num26 = 0;
					goto IL_11cb;
				case 79:
					if (flag7)
					{
						num18 = 74;
						continue;
					}
					goto case 99;
				case 74:
					num23 = pointDistance(E, A, B, direction, true);
					num20 = num23;
					num25 = 0.0;
					num18 = 102;
					continue;
				case 102:
					num18 = ((num20 < num25) ? 57 : 15);
					continue;
				case 15:
					num18 = 111;
					continue;
				case 111:
					num22 = (almostEqual(num23.Value * num24, 0.0) ? 1 : 0);
					goto IL_1275;
				case 57:
					num22 = 1;
					goto IL_1275;
				case 110:
					if (flag6)
					{
						num18 = 52;
						continue;
					}
					goto case 81;
				case 52:
					item = null;
					num18 = 81;
					continue;
				case 81:
					num18 = 99;
					continue;
				case 99:
					hasValue = item.HasValue;
					num18 = 32;
					continue;
				case 32:
					if (hasValue)
					{
						num18 = 23;
						continue;
					}
					goto case 132;
				case 23:
					list.Add(item);
					num18 = 132;
					continue;
				case 132:
					num18 = 3;
					continue;
				case 3:
					flag3 = list.Count == 0;
					num18 = 45;
					continue;
				case 45:
					if (flag3)
					{
						num18 = 115;
						continue;
					}
					num19 = double.MaxValue;
					enumerator = list.GetEnumerator();
					num18 = 155;
					continue;
				case 115:
					num20 = null;
					result = num20;
					num18 = 145;
					continue;
				case 155:
					try
					{
						num18 = 5;
						while (true)
						{
							switch (num18)
							{
							case 2:
								num19 = value;
								num18 = 4;
								continue;
							default:
								num18 = 3;
								continue;
							case 3:
								if (!enumerator.MoveNext())
								{
									num18 = 1;
									continue;
								}
								num20 = enumerator.Current;
								value = num20.Value;
								flag = value < num19;
								num18 = 6;
								continue;
							case 4:
								num18 = 7;
								continue;
							case 6:
								if (flag)
								{
									num18 = 2;
									continue;
								}
								goto case 4;
							case 1:
								num18 = 0;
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
					result = num19;
					num18 = 136;
					continue;
				case 6:
				case 7:
				case 28:
				case 73:
				case 136:
				case 139:
				case 145:
					{
						return result;
					}
					IL_0462:
					flag2 = (byte)num21 != 0;
					num18 = 4;
					continue;
					IL_1275:
					flag6 = (byte)num22 != 0;
					num18 = 110;
					continue;
					IL_11cb:
					flag7 = (byte)num26 != 0;
					num18 = 79;
					continue;
					IL_113f:
					flag9 = (byte)num27 != 0;
					num18 = 120;
					continue;
					IL_1065:
					flag11 = (byte)num29 != 0;
					num18 = 97;
					continue;
					IL_0fbb:
					flag13 = (byte)num31 != 0;
					num18 = 159;
					continue;
					IL_087e:
					flag12 = (byte)num32 != 0;
					num18 = 21;
					continue;
					IL_0f2f:
					flag14 = (byte)num33 != 0;
					num18 = 34;
					continue;
					IL_0e55:
					flag16 = (byte)num34 != 0;
					num18 = 108;
					continue;
					IL_0dac:
					flag18 = (byte)num38 != 0;
					num18 = 126;
					continue;
					IL_0d21:
					flag19 = (byte)num41 != 0;
					num18 = 154;
					continue;
					IL_0704:
					flag17 = (byte)num40 != 0;
					num18 = 129;
					continue;
					IL_04e3:
					flag15 = (byte)num39 != 0;
					num18 = 44;
					continue;
					IL_0bab:
					flag22 = (byte)num46 != 0;
					num18 = 58;
					continue;
					IL_0b02:
					flag24 = (byte)num49 != 0;
					num18 = 27;
					continue;
					IL_05b5:
					flag23 = (byte)num48 != 0;
					num18 = 76;
					continue;
					IL_0a6f:
					flag25 = (byte)num50 != 0;
					if (true)
					{
					}
					num18 = 142;
					continue;
				}
				break;
			}
		}
	}

	public static double? pointDistance(Segment p, Segment s1, Segment s2, Segment normal, bool? infinite)
	{
		switch (0)
		{
		}
		double? result = default;
		bool flag3 = default;
		bool flag4 = default;
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			normal = normalizeVector(normal);
			Segment segment = new Segment(normal.y, 0.0 - normal.x);
			double num = p.x * segment.x + p.y * segment.y;
			double num2 = s1.x * segment.x + s1.y * segment.y;
			double num3 = s2.x * segment.x + s2.y * segment.y;
			double num4 = p.x * normal.x + p.y * normal.y;
			double num5 = s1.x * normal.x + s1.y * normal.y;
			double num6 = s2.x * normal.x + s2.y * normal.y;
			int num7 = 26;
			while (true)
			{
				int num11;
				int num9;
				int num8;
				int num10;
				switch (num7)
				{
				case 26:
					num7 = ((!infinite.HasValue) ? 52 : 16);
					continue;
				case 46:
					num7 = 32;
					continue;
				case 32:
					num7 = ((num > num3) ? 14 : 9);
					continue;
				case 43:
					result = 0.0 - (num4 - num5 + (num5 - num6) * (num2 - num) / (num2 - num3));
					num7 = 18;
					continue;
				case 2:
					num11 = ((num4 < num6) ? 1 : 0);
					goto IL_05b7;
				case 23:
					num9 = 0;
					goto IL_0391;
				case 25:
					num11 = 0;
					goto IL_05b7;
				case 9:
					num7 = 48;
					continue;
				case 48:
					num8 = (almostEqual(num, num3) ? 1 : 0);
					goto IL_035c;
				case 37:
					num7 = 29;
					continue;
				case 29:
					if (almostEqual(num, num3))
					{
						num7 = 0;
						continue;
					}
					goto IL_023f;
				case 11:
					num7 = 3;
					continue;
				case 3:
					if (almostEqual(num, num3))
					{
						num7 = 7;
						continue;
					}
					goto IL_0251;
				case 19:
					num8 = 0;
					goto IL_035c;
				case 51:
					result = null;
					num7 = 10;
					continue;
				case 14:
					num8 = 1;
					goto IL_035c;
				case 0:
					num7 = 28;
					continue;
				case 28:
					num7 = ((!(num4 > num5)) ? 30 : 4);
					continue;
				case 15:
					if (almostEqual(num, num2))
					{
						num7 = 37;
						continue;
					}
					goto IL_023f;
				case 27:
					num7 = (flag3 ? 51 : 15);
					continue;
				case 12:
					num7 = ((!flag4) ? 21 : 39);
					continue;
				case 17:
					num7 = 42;
					continue;
				case 42:
					if (!(num < num3))
					{
						num7 = 31;
						continue;
					}
					goto IL_04f7;
				case 20:
					num7 = 24;
					continue;
				case 24:
					num7 = (almostEqual(num, num2) ? 46 : 19);
					continue;
				case 21:
					if (almostEqual(num, num2))
					{
						num7 = 11;
						continue;
					}
					goto IL_0251;
				case 16:
					num7 = 45;
					continue;
				case 45:
					num10 = ((!infinite.Value) ? 1 : 0);
					goto IL_057f;
				case 41:
					num11 = 0;
					goto IL_05b7;
				case 8:
					result = 0.0 - Math.Min(num5 - num4, num6 - num4);
					num7 = 49;
					continue;
				case 4:
					num7 = 13;
					continue;
				case 13:
					num9 = ((num4 > num6) ? 1 : 0);
					goto IL_0391;
				case 52:
					num10 = 1;
					goto IL_057f;
				case 44:
					num7 = 40;
					continue;
				case 40:
					if (!(num > num2))
					{
						num7 = 20;
						continue;
					}
					goto case 46;
				case 39:
					result = Math.Min(num4 - num5, num4 - num6);
					num7 = 33;
					continue;
				case 38:
					num8 = 1;
					goto IL_035c;
				case 35:
					num7 = 47;
					continue;
				case 47:
					if (!(num < num2))
					{
						num7 = 34;
						continue;
					}
					goto case 17;
				case 34:
					num7 = 1;
					continue;
				case 1:
					if (almostEqual(num, num2))
					{
						num7 = 17;
						continue;
					}
					goto case 44;
				case 31:
					num7 = 50;
					continue;
				case 50:
					if (!almostEqual(num, num3))
					{
						num7 = 44;
						continue;
					}
					goto IL_04f7;
				case 6:
					if (flag2)
					{
						num7 = 35;
						continue;
					}
					goto case 43;
				case 30:
					num9 = 0;
					goto IL_0391;
				case 22:
					num7 = (flag ? 8 : 43);
					continue;
				case 7:
					num7 = 36;
					continue;
				case 36:
					num7 = ((num4 < num5) ? 5 : 41);
					continue;
				case 5:
					if (true)
					{
					}
					num7 = 2;
					continue;
				case 10:
				case 18:
				case 33:
				case 49:
					{
						return result;
					}
					IL_0251:
					num7 = 25;
					continue;
					IL_023f:
					num7 = 23;
					continue;
					IL_057f:
					flag2 = (byte)num10 != 0;
					num7 = 6;
					continue;
					IL_035c:
					flag3 = (byte)num8 != 0;
					num7 = 27;
					continue;
					IL_04f7:
					num7 = 38;
					continue;
					IL_0391:
					flag4 = (byte)num9 != 0;
					num7 = 12;
					continue;
					IL_05b7:
					flag = (byte)num11 != 0;
					num7 = 22;
					continue;
				}
				break;
			}
		}
	}

	public static List<NestPath> noFitPolygonRectangle(NestPath A, NestPath B)
	{
		switch (0)
		{
		}
		double y4 = default;
		int num3 = default;
		double y3 = default;
		bool flag4 = default;
		double x3 = default;
		double x4 = default;
		bool flag = default;
		bool flag7 = default;
		bool flag2 = default;
		List<NestPath> result = default;
		bool flag12 = default;
		bool flag11 = default;
		bool flag10 = default;
		bool flag9 = default;
		bool flag8 = default;
		bool flag6 = default;
		bool flag5 = default;
		bool flag3 = default;
		while (true)
		{
			double x = A.get(0).x;
			double y = A.get(0).y;
			double x2 = A.get(0).x;
			double y2 = A.get(0).y;
			int num = 1;
			int num2 = 8;
			while (true)
			{
				switch (num2)
				{
				case 17:
					y4 = B.get(num3).y;
					num2 = 2;
					continue;
				case 35:
					y3 = B.get(num3).y;
					num2 = 37;
					continue;
				case 16:
					x2 = A.get(num).x;
					num2 = 7;
					continue;
				case 19:
					if (true)
					{
					}
					flag4 = x3 - x4 > x2 - x;
					num2 = 38;
					continue;
				case 38:
				{
					if (flag4)
					{
						num2 = 21;
						continue;
					}
					double num4 = y4 - y3;
					double num5 = y2 - y;
					flag = num4 > num5;
					num2 = 6;
					continue;
				}
				case 30:
					flag7 = A.get(num).y < y;
					num2 = 32;
					continue;
				case 32:
					if (flag7)
					{
						num2 = 24;
						continue;
					}
					goto case 14;
				case 15:
					flag2 = B.get(num3).y > y4;
					num2 = 26;
					continue;
				case 26:
					if (flag2)
					{
						num2 = 17;
						continue;
					}
					goto case 2;
				case 10:
					result = null;
					num2 = 4;
					continue;
				case 31:
					flag12 = B.get(num3).y < y3;
					num2 = 5;
					continue;
				case 5:
					if (flag12)
					{
						num2 = 35;
						continue;
					}
					goto case 37;
				case 7:
					flag11 = A.get(num).y > y2;
					num2 = 0;
					continue;
				case 0:
					if (flag11)
					{
						num2 = 18;
						continue;
					}
					goto case 36;
				case 21:
					result = null;
					num2 = 28;
					continue;
				case 8:
				case 11:
					flag10 = num < A.size();
					num2 = 1;
					continue;
				case 1:
					if (!flag10)
					{
						num2 = 25;
						continue;
					}
					flag9 = A.get(num).x < x;
					num2 = 23;
					continue;
				case 23:
					if (flag9)
					{
						num2 = 33;
						continue;
					}
					goto case 30;
				case 14:
					flag8 = A.get(num).x > x2;
					num2 = 22;
					continue;
				case 22:
					if (flag8)
					{
						num2 = 16;
						continue;
					}
					goto case 7;
				case 24:
					y = A.get(num).y;
					num2 = 14;
					continue;
				case 36:
					num++;
					num2 = 11;
					continue;
				case 3:
				case 13:
					flag6 = num3 < B.size();
					num2 = 29;
					continue;
				case 29:
					if (!flag6)
					{
						num2 = 19;
						continue;
					}
					flag5 = B.get(num3).x < x4;
					num2 = 9;
					continue;
				case 2:
					num3++;
					num2 = 3;
					continue;
				case 9:
					if (flag5)
					{
						num2 = 12;
						continue;
					}
					goto case 31;
				case 25:
					x4 = B.get(0).x;
					y3 = B.get(0).y;
					x3 = B.get(0).x;
					y4 = B.get(0).y;
					num3 = 1;
					num2 = 13;
					continue;
				case 37:
					flag3 = B.get(num3).x > x3;
					num2 = 34;
					continue;
				case 34:
					if (flag3)
					{
						num2 = 20;
						continue;
					}
					goto case 15;
				case 18:
					y2 = A.get(num).y;
					num2 = 36;
					continue;
				case 33:
					x = A.get(num).x;
					num2 = 30;
					continue;
				case 6:
					if (!flag)
					{
						List<NestPath> list = new List<NestPath>();
						NestPath nestPath = new NestPath();
						nestPath.add(x - x4 + B.get(0).x, y - y3 + B.get(0).y);
						nestPath.add(x2 - x3 + B.get(0).x, y - y3 + B.get(0).y);
						nestPath.add(x2 - x3 + B.get(0).x, y2 - y4 + B.get(0).y);
						nestPath.add(x - x4 + B.get(0).x, y2 - y4 + B.get(0).y);
						list.Add(nestPath);
						result = list;
						num2 = 27;
					}
					else
					{
						num2 = 10;
					}
					continue;
				case 12:
					x4 = B.get(num3).x;
					num2 = 31;
					continue;
				case 20:
					x3 = B.get(num3).x;
					num2 = 15;
					continue;
				case 4:
				case 27:
				case 28:
					return result;
				}
				break;
			}
		}
	}

	public static List<NestPath> minkowskiDifference(NestPath A, NestPath B)
	{
		switch (0)
		{
		}
		int num6 = default;
		int num3 = default;
		bool flag2 = default;
		bool flag4 = default;
		NestPath nestPath2 = default;
		List<NestPath> result = default;
		NestPath nestPath = default;
		double num5 = default;
		double num4 = default;
		List<List<IntPoint>> list2 = default;
		bool flag3 = default;
		bool flag = default;
		while (true)
		{
			List<IntPoint> pattern = PlacementWorker.scaleUp2ClipperCoordinates(A);
			List<IntPoint> list = PlacementWorker.scaleUp2ClipperCoordinates(B);
			int num = 0;
			int num2 = 5;
			while (true)
			{
				switch (num2)
				{
				case 7:
					num6 = 0;
					num2 = 15;
					continue;
				case 14:
					num3++;
					num2 = 11;
					continue;
				case 5:
				case 10:
					flag2 = num < list.Count;
					num2 = 3;
					continue;
				case 3:
				{
					if (!flag2)
					{
						num2 = 13;
						continue;
					}
					long x = list[num].X;
					long y = list[num].Y;
					IntPoint value = list[num];
					value.X = -1 * x;
					value.Y = -1 * y;
					list[num] = value;
					num++;
					num2 = 10;
					continue;
				}
				case 8:
				case 15:
					flag4 = num6 < nestPath2.size();
					num2 = 1;
					continue;
				case 1:
					if (!flag4)
					{
						num2 = 2;
						continue;
					}
					nestPath2.get(num6).x += B.get(0).x;
					nestPath2.get(num6).y += B.get(0).y;
					num6++;
					num2 = 8;
					continue;
				case 2:
				{
					List<NestPath> list3 = new List<NestPath>();
					list3.Add(nestPath2);
					result = list3;
					num2 = 4;
					continue;
				}
				case 4:
					if (true)
					{
					}
					return result;
				case 0:
					nestPath2 = nestPath;
					num5 = num4;
					num2 = 14;
					continue;
				case 13:
					list2 = Clipper.MinkowskiSum(pattern, list, pathIsClosed: true);
					num5 = double.MaxValue;
					nestPath2 = null;
					num3 = 0;
					num2 = 12;
					continue;
				case 11:
				case 12:
					flag3 = num3 < list2.Count;
					num2 = 9;
					continue;
				case 9:
					if (!flag3)
					{
						num2 = 7;
						continue;
					}
					nestPath = PlacementWorker.toNestCoordinates(list2[num3]);
					num4 = polygonArea(nestPath);
					flag = num5 > num4;
					num2 = 6;
					continue;
				case 6:
					if (flag)
					{
						num2 = 0;
						continue;
					}
					goto case 14;
				}
				break;
			}
		}
	}

	public static NestPath linearize(Segment p1, Segment p2, double rx, double ry, double angle, int laregearc, int sweep, double tol)
	{
		switch (0)
		{
		}
		bool flag = default;
		DataExchange dataExchange2 = default;
		bool flag2 = default;
		NestPath result = default;
		while (true)
		{
			NestPath nestPath = new NestPath();
			nestPath.add(p2);
			DataExchange dataExchange = ConvertToCenter(p1, p2, rx, ry, angle, laregearc, sweep);
			global::ᜂ<DataExchange> ᜂ2 = new global::ᜂ<DataExchange>();
			ᜂ2.ᜃ(dataExchange);
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 4:
				case 8:
					flag = ᜂ2.get_Count() > 0;
					num = 5;
					continue;
				case 5:
				{
					if (!flag)
					{
						num = 2;
						continue;
					}
					dataExchange = ᜂ2.First();
					dataExchange2 = ConvertToSvg(dataExchange.ᜂ, dataExchange.ᜃ, dataExchange.ᜄ, dataExchange.ᜅ, dataExchange.ᜆ, dataExchange.ᜇ);
					DataExchange dataExchange3 = ConvertToSvg(dataExchange.ᜂ, dataExchange.ᜃ, dataExchange.ᜄ, dataExchange.ᜅ, 0.5 * dataExchange.ᜆ, dataExchange.ᜇ);
					Segment ᜁ = dataExchange3.ᜁ;
					Segment p3 = new Segment(0.5 * (dataExchange2.ᜀ.x + dataExchange2.ᜁ.x), 0.5 * (dataExchange2.ᜀ.y + dataExchange2.ᜁ.y));
					flag2 = withinDistance(p3, ᜁ, tol);
					num = 0;
					continue;
				}
				case 0:
					if (!flag2)
					{
						DataExchange a_ = new DataExchange(new Segment(dataExchange.ᜂ), dataExchange.ᜃ, dataExchange.ᜄ, dataExchange.ᜅ, 0.5 * dataExchange.ᜆ, dataExchange.ᜇ, flag: false);
						DataExchange a_2 = new DataExchange(new Segment(dataExchange.ᜂ), dataExchange.ᜃ, dataExchange.ᜄ, dataExchange.ᜅ + 0.5 * dataExchange.ᜆ, 0.5 * dataExchange.ᜆ, dataExchange.ᜇ, flag: false);
						ᜂ2.ᜎ();
						ᜂ2.ᜅ(a_2);
						ᜂ2.ᜅ(a_);
						num = 7;
					}
					else
					{
						num = 1;
					}
					continue;
				case 2:
					result = nestPath;
					num = 3;
					continue;
				case 1:
					nestPath.reverse();
					nestPath.add(new Segment(dataExchange2.ᜁ));
					nestPath.reverse();
					ᜂ2.ᜎ();
					if (true)
					{
					}
					num = 6;
					continue;
				case 6:
				case 7:
					num = 8;
					continue;
				case 3:
					return result;
				}
				break;
			}
		}
	}

	public static DataExchange ConvertToSvg(Segment center, double rx, double ry, double theta1, double extent, double angleDegrees)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			DataExchange result = default;
			int num10 = default;
			while (true)
			{
				double angle = theta1 + extent;
				theta1 = degreesToRadians(theta1);
				angle = degreesToRadians(angle);
				double num = degreesToRadians(angleDegrees);
				double num2 = Math.Cos(num);
				double num3 = Math.Sin(num);
				double num4 = Math.Cos(theta1);
				double num5 = Math.Sin(theta1);
				double num6 = Math.Cos(angle);
				double num7 = Math.Sin(angle);
				double x = center.x + num2 * rx * num4 + (0.0 - num3) * ry * num5;
				double y = center.y + num3 * rx * num4 + num2 * ry * num5;
				double x2 = center.x + num2 * rx * num6 + (0.0 - num3) * ry * num7;
				double y2 = center.y + num3 * rx * num6 + num2 * ry * num7;
				int num8 = 8;
				while (true)
				{
					int num11;
					int num9;
					int sweep;
					List<Segment> list;
					switch (num8)
					{
					case 8:
						num8 = ((extent > 180.0) ? 1 : 7);
						continue;
					case 7:
						num8 = 0;
						continue;
					case 0:
						num11 = 0;
						goto IL_012d;
					case 1:
						num11 = 1;
						goto IL_012d;
					case 3:
						num8 = ((extent > 0.0) ? 6 : 4);
						continue;
					case 4:
						num8 = 2;
						continue;
					case 2:
						num9 = 0;
						goto IL_0165;
					case 6:
						num9 = 1;
						goto IL_0165;
					case 5:
						{
							return result;
						}
						IL_0165:
						sweep = num9;
						list = new List<Segment>();
						list.Add(new Segment(x, y));
						list.Add(new Segment(x2, y2));
						result = new DataExchange(new Segment(x, y), new Segment(x2, y2), rx, ry, num, num10, sweep, flag: true);
						num8 = 5;
						continue;
						IL_012d:
						num10 = num11;
						num8 = 3;
						continue;
					}
					break;
				}
			}
		}
		}
	}

	public static DataExchange ConvertToCenter(Segment p1, Segment p2, double rx, double ry, double angleDgrees, int largearc, int sweep)
	{
		switch (0)
		{
		}
		double num15 = default;
		double num23 = default;
		double num22 = default;
		double num25 = default;
		double num24 = default;
		bool flag3 = default;
		bool flag2 = default;
		double x = default;
		double y = default;
		DataExchange result = default;
		double num19 = default;
		double num26 = default;
		double num27 = default;
		double num13 = default;
		double num16 = default;
		while (true)
		{
			Segment segment = new Segment(0.5 * (p1.x + p2.x), 0.5 * (p1.y + p2.y));
			Segment segment2 = new Segment(0.5 * (p2.x - p1.x), 0.5 * (p2.y - p1.y));
			double num = degreesToRadians(angleDgrees);
			double num2 = Math.Cos(num);
			double num3 = Math.Sin(num);
			double num4 = num2 * segment2.x + num3 * segment2.y;
			double num5 = (0.0 - num3) * segment2.x + num2 * segment2.y;
			rx = Math.Abs(rx);
			ry = Math.Abs(ry);
			double num6 = rx * rx;
			double num7 = ry * ry;
			double num8 = num4 * num4;
			double num9 = num5 * num5;
			double num10 = num8 / num6 + num9 / num7;
			double num11 = Math.Sqrt(num10);
			bool flag = num10 > 1.0;
			int num12 = 25;
			while (true)
			{
				int num29;
				double num14;
				int num31;
				int num30;
				int num28;
				int num17;
				double num18;
				double num20;
				double num21;
				switch (num12)
				{
				case 25:
					if (flag)
					{
						num12 = 4;
						continue;
					}
					goto case 21;
				case 4:
					rx = num11 * rx;
					ry = num11 * ry;
					num6 = rx * rx;
					num7 = ry * ry;
					num12 = 21;
					continue;
				case 21:
					num12 = 2;
					continue;
				case 2:
					num12 = ((largearc != sweep) ? 6 : 19);
					continue;
				case 19:
					num12 = 8;
					continue;
				case 8:
					num29 = 1;
					goto IL_021a;
				case 6:
					num29 = -1;
					goto IL_021a;
				case 16:
					num12 = ((num15 < 0.0) ? 24 : 33);
					continue;
				case 33:
					num12 = 31;
					continue;
				case 31:
					num14 = num15;
					goto IL_028a;
				case 24:
					num14 = 0.0;
					goto IL_028a;
				case 1:
					num12 = ((num23 < 0.0) ? 3 : 29);
					continue;
				case 29:
					num12 = 32;
					continue;
				case 32:
					num31 = 1;
					goto IL_0356;
				case 3:
					num31 = -1;
					goto IL_0356;
				case 13:
					num12 = ((num22 * num25 - num23 * num24 < 0.0) ? 28 : 23);
					continue;
				case 23:
					num12 = 22;
					continue;
				case 22:
					num30 = 1;
					goto IL_03ea;
				case 28:
					num30 = -1;
					goto IL_03ea;
				case 20:
					num12 = ((sweep != 1) ? 27 : 0);
					continue;
				case 0:
					num12 = 9;
					continue;
				case 9:
					num28 = ((num13 > 0.0) ? 1 : 0);
					goto IL_044e;
				case 27:
					num28 = 0;
					goto IL_044e;
				case 18:
					num12 = ((!flag3) ? 15 : 5);
					continue;
				case 5:
					num13 -= 360.0;
					num12 = 26;
					continue;
				case 15:
					if (true)
					{
					}
					num12 = ((sweep != 0) ? 12 : 17);
					continue;
				case 17:
					num12 = 30;
					continue;
				case 30:
					num17 = ((num13 < 0.0) ? 1 : 0);
					goto IL_04df;
				case 12:
					num17 = 0;
					goto IL_04df;
				case 11:
					if (flag2)
					{
						num12 = 14;
						continue;
					}
					goto case 7;
				case 14:
					num13 += 360.0;
					num12 = 7;
					continue;
				case 7:
				case 26:
				{
					num13 %= 360.0;
					num16 %= 360.0;
					List<Segment> list = new List<Segment>();
					list.Add(new Segment(x, y));
					result = new DataExchange(new Segment(x, y), rx, ry, num16, num13, angleDgrees, flag: false);
					num12 = 10;
					continue;
				}
				case 10:
					{
						return result;
					}
					IL_04df:
					flag2 = (byte)num17 != 0;
					num12 = 11;
					continue;
					IL_028a:
					num15 = num14;
					num18 = num19 * Math.Sqrt(num15);
					num20 = num18 * (rx * num5 / ry);
					num21 = num18 * (0.0 - ry * num4 / rx);
					x = segment.x + (num2 * num20 - num3 * num21);
					y = segment.y + (num3 * num20 + num2 * num21);
					num22 = (num4 - num20) / rx;
					num23 = (num5 - num21) / ry;
					num24 = (0.0 - num4 - num20) / rx;
					num25 = (0.0 - num5 - num21) / ry;
					num26 = Math.Sqrt(num22 * num22 + num23 * num23);
					num27 = num22;
					num12 = 1;
					continue;
					IL_044e:
					flag3 = (byte)num28 != 0;
					num12 = 18;
					continue;
					IL_03ea:
					num19 = num30;
					num13 = num19 * Math.Acos(num27 / num26);
					num13 = radiansToDegree(num13);
					num12 = 20;
					continue;
					IL_021a:
					num19 = num29;
					num15 = (num6 * num7 - num6 * num9 - num7 * num8) / (num6 * num9 + num7 * num8);
					num12 = 16;
					continue;
					IL_0356:
					num19 = num31;
					num16 = num19 * Math.Acos(num27 / num26);
					num16 = radiansToDegree(num16);
					num26 = Math.Sqrt((num22 * num22 + num23 * num23) * (num24 * num24 + num25 * num25));
					num27 = num22 * num24 + num23 * num25;
					num12 = 13;
					continue;
				}
				break;
			}
		}
	}

	public static double degreesToRadians(double angle)
	{
		return angle * (Math.PI / 180.0);
	}

	public static double radiansToDegree(double angle)
	{
		return angle * (180.0 / Math.PI);
	}

	public static bool withinDistance(Segment p1, Segment p2, double distance)
	{
		double num = p1.x - p2.x;
		double num2 = p1.y - p2.y;
		bool result = num * num + num2 * num2 < distance * distance;
		if (true)
		{
		}
		return result;
	}
}
