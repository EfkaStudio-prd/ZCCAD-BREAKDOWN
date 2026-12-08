using System;
using System.Collections.Generic;
using System.Drawing;
using LitCAD;
using LitCAD.DatabaseServices;
using LitMath;
using OutPutG;

internal class ᜦ : ᜠ
{
	private double ᜀ(double A_0, double A_1, double A_2, double A_3)
	{
		if (true)
		{
		}
		double num = Math.Abs(A_0 - A_2);
		double num2 = Math.Abs(A_1 - A_3);
		return Math.Sqrt(num * num + num2 * num2);
	}

	private double ᜀ(double A_0, double A_1, double A_2, double A_3, double A_4, double A_5)
	{
		switch (0)
		{
		}
		double num7 = default;
		bool flag = default;
		bool flag2 = default;
		double num6 = default;
		double result = default;
		while (true)
		{
			PointF pointF = default;
			PointF pointF2 = default;
			pointF.X = (float)(A_2 - A_0);
			pointF.Y = (float)(A_3 - A_1);
			pointF2.X = (float)(A_0 - A_4);
			pointF2.Y = (float)(A_1 - A_5);
			double num = pointF.X * pointF2.Y - pointF.Y * pointF2.X;
			double num2 = pointF.X * pointF2.X + pointF.Y * pointF2.Y;
			double num3 = Math.Sqrt((pointF.X * pointF.X + pointF.Y * pointF.Y) * (pointF2.X * pointF2.X + pointF2.Y * pointF2.Y));
			int num4 = 4;
			while (true)
			{
				int num8;
				double num5;
				switch (num4)
				{
				case 4:
					if (!((double)Math.Abs(pointF.X) > 1E-06))
					{
						num4 = 11;
						continue;
					}
					goto case 12;
				case 2:
					num8 = 1;
					goto IL_01cf;
				case 14:
					num7 = 0.0 - num7;
					num4 = 18;
					continue;
				case 3:
					if (true)
					{
					}
					num8 = 0;
					goto IL_01cf;
				case 15:
					if (!flag)
					{
						num7 = 0.0;
						num4 = 16;
					}
					else
					{
						num4 = 0;
					}
					continue;
				case 19:
					num5 = 1.0;
					goto IL_0307;
				case 10:
					num4 = 9;
					continue;
				case 9:
					num8 = (((double)Math.Abs(pointF2.Y) > 1E-06) ? 1 : 0);
					goto IL_01cf;
				case 12:
					num4 = 13;
					continue;
				case 13:
					num4 = ((!((double)Math.Abs(pointF2.X) > 1E-06)) ? 10 : 2);
					continue;
				case 6:
				case 16:
					flag2 = num < 0.0;
					num4 = 8;
					continue;
				case 8:
					if (flag2)
					{
						num4 = 14;
						continue;
					}
					goto case 18;
				case 0:
					num6 = num2 / num3;
					num4 = 20;
					continue;
				case 20:
					num4 = ((!(num6 > 1.0)) ? 17 : 19);
					continue;
				case 11:
					num4 = 7;
					continue;
				case 7:
					num4 = (((double)Math.Abs(pointF.Y) > 1E-06) ? 12 : 3);
					continue;
				case 17:
					num4 = 1;
					continue;
				case 1:
					num5 = num6;
					goto IL_0307;
				case 18:
					result = num7;
					num4 = 5;
					continue;
				case 5:
					{
						return result;
					}
					IL_01cf:
					flag = (byte)num8 != 0;
					num4 = 15;
					continue;
					IL_0307:
					num6 = num5;
					num7 = Math.Acos(num6);
					num4 = 6;
					continue;
				}
				break;
			}
		}
	}

	public double ᜀ(double A_0, double A_1)
	{
		switch (0)
		{
		}
		bool flag7 = default;
		bool flag10 = default;
		bool flag9 = default;
		bool flag3 = default;
		bool flag6 = default;
		double result = default;
		bool flag11 = default;
		bool flag4 = default;
		bool flag5 = default;
		bool flag2 = default;
		bool flag8 = default;
		while (true)
		{
			double num = 5.0;
			double num2 = 1.0;
			bool flag = A_0 < 15.0;
			int num3 = 6;
			while (true)
			{
				switch (num3)
				{
				case 6:
					if (flag)
					{
						num3 = 19;
						continue;
					}
					flag7 = A_0 < 45.0;
					num3 = 27;
					continue;
				case 22:
					flag10 = A_1 < 80.0;
					num3 = 29;
					continue;
				case 29:
					if (flag10)
					{
						num3 = 35;
						continue;
					}
					num2 = A_1 / 4.0 * num;
					num3 = 32;
					continue;
				case 26:
					num2 = 10.0 * num;
					num3 = 21;
					continue;
				case 14:
					num2 = 10.0 * num;
					num3 = 33;
					continue;
				case 8:
					if (flag9)
					{
						num3 = 0;
						continue;
					}
					num2 = A_1 / 3.0 * num;
					num3 = 4;
					continue;
				case 23:
					num2 = 6.0 * num;
					num3 = 17;
					continue;
				case 5:
					if (!flag3)
					{
						flag9 = A_1 < 90.0;
						num3 = 8;
					}
					else
					{
						num3 = 22;
					}
					continue;
				case 3:
					flag6 = A_1 < 50.0;
					num3 = 38;
					continue;
				case 38:
					if (flag6)
					{
						num3 = 26;
						continue;
					}
					num2 = A_1 / 5.0 * num;
					num3 = 30;
					continue;
				case 0:
					num2 = 30.0 * num;
					num3 = 10;
					continue;
				case 7:
				case 11:
				case 16:
				case 24:
				case 39:
					result = num2;
					num3 = 12;
					continue;
				case 31:
					num2 = 6.0 * num;
					num3 = 2;
					continue;
				case 19:
					flag11 = A_1 < 10.0;
					num3 = 20;
					continue;
				case 20:
					if (flag11)
					{
						num3 = 15;
						continue;
					}
					flag4 = A_1 < 50.0;
					num3 = 13;
					continue;
				case 36:
					if (!flag5)
					{
						num2 = A_1 / 10.0 * num;
						num3 = 9;
					}
					else
					{
						num3 = 14;
					}
					continue;
				case 9:
				case 17:
				case 18:
				case 33:
					num3 = 39;
					continue;
				case 27:
					if (flag7)
					{
						num3 = 1;
						continue;
					}
					flag2 = A_0 < 90.0;
					num3 = 25;
					continue;
				case 28:
				case 32:
					num3 = 24;
					continue;
				case 35:
					num2 = 20.0 * num;
					num3 = 28;
					continue;
				case 2:
				case 34:
					num3 = 7;
					continue;
				case 21:
				case 30:
					num3 = 16;
					continue;
				case 1:
					flag8 = A_1 < 42.0;
					num3 = 37;
					continue;
				case 37:
					if (!flag8)
					{
						num2 = A_1 / 7.0 * num;
						num3 = 34;
					}
					else
					{
						num3 = 31;
					}
					continue;
				case 13:
					if (true)
					{
					}
					if (!flag4)
					{
						flag5 = A_1 < 100.0;
						num3 = 36;
					}
					else
					{
						num3 = 23;
					}
					continue;
				case 4:
				case 10:
					num3 = 11;
					continue;
				case 25:
					if (!flag2)
					{
						flag3 = A_0 < 135.0;
						num3 = 5;
					}
					else
					{
						num3 = 3;
					}
					continue;
				case 15:
					num2 = 3.0 * num;
					num3 = 18;
					continue;
				case 12:
					return result;
				}
				break;
			}
		}
	}

	public double ᜁ(double A_0, double A_1)
	{
		double result = default;
		while (true)
		{
			int num = 2;
			while (true)
			{
				double num2;
				switch (num)
				{
				case 2:
					num = ((A_1 == 0.0) ? 3 : 0);
					continue;
				case 0:
					num = 1;
					continue;
				case 1:
					num2 = A_0 / A_1;
					goto IL_005b;
				case 3:
					num2 = 0.0;
					goto IL_005b;
				case 4:
					{
						return result;
					}
					IL_005b:
					result = num2;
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

	public int ᜀ(double A_0)
	{
		return (int)(A_0 + 0.5);
	}

	private double ᜀ(int A_0, int A_1, double A_2, List<double> A_3, int A_4)
	{
		switch (0)
		{
		}
		bool flag3 = default;
		double result = default;
		bool flag2 = default;
		bool flag4 = default;
		while (true)
		{
			bool flag = A_1 == 1;
			int num = 16;
			while (true)
			{
				int num3;
				int num2;
				switch (num)
				{
				case 16:
					if (flag)
					{
						num = 18;
						continue;
					}
					flag3 = A_1 == 4;
					num = 5;
					continue;
				case 3:
					num3 = 0;
					goto IL_01e0;
				case 5:
					if (flag3)
					{
						num = 0;
						continue;
					}
					goto IL_0123;
				case 19:
					num2 = 0;
					goto IL_01bf;
				case 8:
					result = 1.0;
					num = 2;
					continue;
				case 1:
					num = 4;
					continue;
				case 4:
					num2 = ((A_2 < A_3[A_0 + 1]) ? 1 : 0);
					goto IL_01bf;
				case 13:
					num = 12;
					continue;
				case 12:
					num3 = ((A_2 == A_3[A_4]) ? 1 : 0);
					goto IL_01e0;
				case 9:
					if (!flag2)
					{
						result = 0.0;
						num = 6;
					}
					else
					{
						num = 7;
					}
					continue;
				case 15:
					if (flag4)
					{
						num = 8;
						continue;
					}
					goto IL_0123;
				case 0:
					num = 14;
					continue;
				case 14:
					num = ((A_0 == A_4) ? 13 : 3);
					continue;
				case 18:
					num = 11;
					continue;
				case 11:
					num = ((A_2 >= A_3[A_0]) ? 1 : 19);
					continue;
				case 7:
					result = 1.0;
					num = 17;
					continue;
				case 2:
				case 6:
				case 10:
				case 17:
					{
						return result;
					}
					IL_01bf:
					flag2 = (byte)num2 != 0;
					num = 9;
					continue;
					IL_0123:
					result = ᜁ(A_2 - A_3[A_0], A_3[A_0 + A_1 - 1] - A_3[A_0]) * ᜀ(A_0, A_1 - 1, A_2, A_3, A_4) + ᜁ(A_3[A_0 + A_1] - A_2, A_3[A_0 + A_1] - A_3[A_0 + 1]) * ᜀ(A_0 + 1, A_1 - 1, A_2, A_3, A_4);
					num = 10;
					continue;
					IL_01e0:
					flag4 = (byte)num3 != 0;
					if (true)
					{
					}
					num = 15;
					continue;
				}
				break;
			}
		}
	}

	public void ᜀ(List<GroupPoint> A_0, List<double> A_1, ref List<GroupPoint> A_2)
	{
		switch (0)
		{
		}
		int num16 = default;
		bool flag16 = default;
		bool flag12 = default;
		cncPoint cncPoint5 = default;
		bool flag15 = default;
		bool flag13 = default;
		bool flag3 = default;
		bool flag7 = default;
		bool flag6 = default;
		bool flag4 = default;
		bool flag18 = default;
		bool flag8 = default;
		cncPoint cncPoint6 = default;
		bool flag17 = default;
		bool flag11 = default;
		bool flag14 = default;
		int count2 = default;
		bool flag10 = default;
		bool flag9 = default;
		double num18 = default;
		cncPoint cncPoint4 = default;
		bool flag5 = default;
		bool flag2 = default;
		while (true)
		{
			int num = 0;
			int num2 = 0;
			double num3 = 0.0;
			double num4 = 0.0;
			double num5 = 0.0;
			double num6 = 0.0;
			bool flag = true;
			double num7 = 0.2;
			cncPoint cncPoint2 = new cncPoint();
			cncPoint cncPoint3 = new cncPoint();
			double num8 = 0.0;
			double num9 = 0.0;
			float num10 = 1f;
			double num11 = 0.0001;
			GroupPoint groupPoint = new GroupPoint();
			int count = A_0[0].Points.Count;
			int num12 = 0;
			int num13 = 66;
			while (true)
			{
				int num17;
				double num15;
				int num14;
				switch (num13)
				{
				case 68:
					num++;
					num13 = 30;
					continue;
				case 34:
					num16 = 1;
					num = 0;
					num13 = 1;
					continue;
				case 14:
					num13 = ((!flag16) ? 7 : 0);
					continue;
				case 13:
					if (!flag12)
					{
						double x = A_0[num12].Points[num2].X;
						double y = A_0[num12].Points[num2].Y;
						num5 += ᜀ(num2, 4, num3, A_1, count) * A_0[num12].Points[num2].X;
						num6 += ᜀ(num2, 4, num3, A_1, count) * A_0[num12].Points[num2].Y;
						num2++;
						num13 = 8;
					}
					else
					{
						num13 = 48;
					}
					continue;
				case 70:
					cncPoint5.Bright = 0;
					groupPoint.Points.Add(cncPoint5);
					num13 = 37;
					continue;
				case 43:
					num17 = 0;
					goto IL_05b9;
				case 12:
					num13 = 38;
					continue;
				case 38:
					num15 = num8;
					goto IL_0439;
				case 23:
					num++;
					num13 = 11;
					continue;
				case 48:
					num13 = 50;
					continue;
				case 61:
					num13 = 32;
					continue;
				case 32:
					num14 = ((num2 < count - 1) ? 1 : 0);
					goto IL_03e3;
				case 45:
					if (flag15)
					{
						num13 = 54;
						continue;
					}
					goto case 42;
				case 39:
				case 66:
					flag13 = num12 < A_0.Count;
					num13 = 22;
					continue;
				case 22:
					if (!flag13)
					{
						num13 = 64;
						continue;
					}
					flag3 = A_0[0].Points.Count >= 4;
					num13 = 10;
					continue;
				case 64:
					return;
				case 41:
					if (flag7)
					{
						num13 = 24;
						continue;
					}
					goto case 23;
				case 1:
				case 11:
					flag6 = num < count - 1;
					if (true)
					{
					}
					num13 = 2;
					continue;
				case 2:
					if (flag6)
					{
						flag7 = ᜀ(A_0[num12].Points[num].X, A_0[num12].Points[num].Y, A_0[num12].Points[num + 1].X, A_0[num12].Points[num + 1].Y) > num11;
						num13 = 41;
					}
					else
					{
						num13 = 9;
					}
					continue;
				case 8:
				case 35:
					flag4 = num2 <= num;
					num13 = 33;
					continue;
				case 33:
					if (flag4)
					{
						flag12 = num2 >= count;
						num13 = 13;
					}
					else
					{
						num13 = 59;
					}
					continue;
				case 40:
				case 52:
					flag18 = num3 < A_1[num + 1];
					num13 = 69;
					continue;
				case 69:
					if (flag18)
					{
						num5 = (num6 = 0.0);
						num2 = num - 3;
						num13 = 35;
					}
					else
					{
						num13 = 68;
					}
					continue;
				case 4:
				case 20:
				case 55:
					num10 = (float)ᜀ(num8, num9);
					num10 /= 2f;
					num7 = (num4 - num3) / (double)num10;
					num13 = 52;
					continue;
				case 3:
					if (flag8)
					{
						num13 = 53;
						continue;
					}
					goto case 57;
				case 47:
					cncPoint6 = new cncPoint((float)A_0[0].Points[0].X, (float)A_0[0].Points[0].Y);
					cncPoint5 = new cncPoint((float)A_0[0].Points[A_0.Count - 1].X, (float)A_0[0].Points[A_0.Count - 1].Y);
					flag17 = ᜀ(cncPoint6.X, cncPoint6.Y, cncPoint5.X, cncPoint5.Y) > num11;
					num13 = 60;
					continue;
				case 60:
					if (flag17)
					{
						num13 = 70;
						continue;
					}
					groupPoint.Points.Add(cncPoint6);
					num13 = 6;
					continue;
				case 49:
					if (!flag11)
					{
						flag16 = num3 > num4;
						num13 = 14;
					}
					else
					{
						num13 = 15;
					}
					continue;
				case 42:
					num13 = 29;
					continue;
				case 29:
					num13 = ((num2 > num - 3) ? 27 : 43);
					continue;
				case 18:
				case 30:
					flag14 = num < count2 - 1;
					num13 = 31;
					continue;
				case 31:
					if (!flag14)
					{
						num13 = 44;
						continue;
					}
					num8 = 0.0;
					num9 = 0.0;
					num3 = A_1[num];
					num4 = A_1[num + 1];
					num2 = num - 3;
					num13 = 36;
					continue;
				case 6:
				case 37:
					num13 = 5;
					continue;
				case 7:
					num13 = ((num2 <= num - 3) ? 21 : 61);
					continue;
				case 15:
					num13 = 55;
					continue;
				case 26:
				case 36:
					flag10 = num2 <= num;
					num13 = 63;
					continue;
				case 63:
					if (flag10)
					{
						flag11 = num2 >= count;
						num13 = 49;
					}
					else
					{
						num13 = 4;
					}
					continue;
				case 44:
					flag9 = A_0[0].Points.Count > 1;
					num13 = 58;
					continue;
				case 58:
					if (flag9)
					{
						num13 = 47;
						continue;
					}
					goto case 5;
				case 0:
					num13 = 20;
					continue;
				case 54:
					num18 = ᜀ(A_0[num12].Points[num2].X, A_0[num12].Points[num2].Y, A_0[num12].Points[num2 - 1].X, A_0[num12].Points[num2 - 1].Y, A_0[num12].Points[num2 + 1].X, A_0[num12].Points[num2 + 1].Y);
					num18 = Math.Abs(num18);
					num13 = 16;
					continue;
				case 16:
					num13 = ((num18 > num8) ? 25 : 12);
					continue;
				case 51:
				case 62:
					num3 += num7;
					num13 = 40;
					continue;
				case 50:
				case 59:
					cncPoint4 = new cncPoint();
					cncPoint4.X = num5;
					cncPoint4.Y = num6;
					flag5 = flag;
					num13 = 56;
					continue;
				case 56:
					if (flag5)
					{
						num13 = 19;
						continue;
					}
					cncPoint4.Bright = 1;
					groupPoint.Points.Add(cncPoint4);
					num13 = 62;
					continue;
				case 25:
					num15 = num18;
					goto IL_0439;
				case 65:
					cncPoint2 = A_0[num12].Points[0];
					cncPoint2 = A_0[num12].Points[count - 1];
					num13 = 28;
					continue;
				case 28:
					return;
				case 24:
					num16++;
					num13 = 23;
					continue;
				case 27:
					num13 = 46;
					continue;
				case 46:
					num17 = ((num2 <= num) ? 1 : 0);
					goto IL_05b9;
				case 10:
					if (flag3)
					{
						num13 = 34;
						continue;
					}
					goto case 17;
				case 17:
					count2 = A_1.Count;
					num = 3;
					num13 = 18;
					continue;
				case 9:
					flag2 = num16 <= 2;
					num13 = 67;
					continue;
				case 67:
					num13 = (flag2 ? 65 : 17);
					continue;
				case 53:
					num9 += ᜀ(A_0[num12].Points[num2].X, A_0[num12].Points[num2].Y, A_0[num12].Points[num2 - 1].X, A_0[num12].Points[num2 - 1].Y);
					num13 = 57;
					continue;
				case 21:
					num14 = 0;
					goto IL_03e3;
				case 5:
					A_2.Add(groupPoint);
					num12++;
					num13 = 39;
					continue;
				case 19:
					cncPoint4.Bright = 0;
					groupPoint.Points.Add(cncPoint4);
					flag = false;
					num13 = 51;
					continue;
				case 57:
					{
						num2++;
						num13 = 26;
						continue;
					}
					IL_0439:
					num8 = num15;
					num13 = 42;
					continue;
					IL_05b9:
					flag8 = (byte)num17 != 0;
					num13 = 3;
					continue;
					IL_03e3:
					flag15 = (byte)num14 != 0;
					num13 = 45;
					continue;
				}
				break;
			}
		}
	}

	internal static bool ᜀ(Bounding A_0, Line2 A_1)
	{
		switch (0)
		{
		}
		bool result = default;
		bool flag2 = default;
		while (true)
		{
			Bounding bounding = new Bounding(A_1.startPoint, A_1.endPoint);
			bool flag = !A_0.IntersectWith(bounding);
			int num = 8;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 8:
					if (flag)
					{
						num = 3;
						continue;
					}
					if (true)
					{
					}
					num = 2;
					continue;
				case 2:
					num = ((!A_0.Contains(A_1.startPoint)) ? 5 : 0);
					continue;
				case 5:
					num = 4;
					continue;
				case 4:
					num2 = (A_0.Contains(A_1.endPoint) ? 1 : 0);
					goto IL_0104;
				case 7:
					result = true;
					num = 10;
					continue;
				case 0:
					num2 = 1;
					goto IL_0104;
				case 3:
					result = false;
					num = 1;
					continue;
				case 6:
					if (!flag2)
					{
						result = false;
						num = 9;
					}
					else
					{
						num = 7;
					}
					continue;
				case 1:
				case 9:
				case 10:
					{
						return result;
					}
					IL_0104:
					flag2 = (byte)num2 != 0;
					num = 6;
					continue;
				}
				break;
			}
		}
	}

	private bool ᜀ(Bounding A_0, Bounding A_1)
	{
		bool result = default;
		bool flag = default;
		while (true)
		{
			int num = 7;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 7:
					if (A_0.left < A_1.left)
					{
						num = 3;
						continue;
					}
					goto IL_00c1;
				case 0:
					num = 1;
					continue;
				case 1:
					if (A_0.top > A_1.top)
					{
						num = 11;
						continue;
					}
					goto IL_00c1;
				case 11:
					num = 5;
					continue;
				case 5:
					num2 = ((A_0.right > A_1.right) ? 1 : 0);
					goto IL_00fa;
				case 2:
					result = true;
					num = 4;
					continue;
				case 4:
					if (1 == 0)
					{
					}
					goto case 6;
				case 8:
					num2 = 0;
					goto IL_00fa;
				case 3:
					num = 9;
					continue;
				case 9:
					if (A_0.bottom < A_1.bottom)
					{
						num = 0;
						continue;
					}
					goto IL_00c1;
				case 10:
					if (!flag)
					{
						result = false;
						num = 6;
					}
					else
					{
						num = 2;
					}
					continue;
				case 6:
					{
						return result;
					}
					IL_00c1:
					num = 8;
					continue;
					IL_00fa:
					flag = (byte)num2 != 0;
					num = 10;
					continue;
				}
				break;
			}
		}
	}

	internal override bool ᜂ(ᜥ A_0, Entity A_1)
	{
		switch (0)
		{
		}
		bool flag2 = default;
		bool result = default;
		while (true)
		{
			CombinateType combinateType = A_1 as CombinateType;
			bool flag = combinateType == null;
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					if (true)
					{
					}
					if (flag)
					{
						num = 2;
						continue;
					}
					Bounding a_ = A_0.ᜄ();
					Bounding bounding = combinateType.bounding;
					flag2 = ᜀ(bounding, a_);
					num = 0;
					continue;
				}
				case 6:
					result = true;
					num = 1;
					continue;
				case 0:
					if (flag2)
					{
						num = 6;
						continue;
					}
					result = false;
					num = 4;
					continue;
				case 2:
					result = false;
					num = 5;
					continue;
				case 1:
				case 4:
				case 5:
					return result;
				}
				break;
			}
		}
	}

	internal override bool ᜁ(ᜥ A_0, Entity A_1)
	{
		switch (0)
		{
		}
		Bounding a_ = default;
		int num3 = default;
		bool flag18 = default;
		int num4 = default;
		CombinateData lXPoint = default;
		GroupPoint groupPoint = default;
		bool flag12 = default;
		bool flag13 = default;
		bool result = default;
		bool flag3 = default;
		int num2 = default;
		bool flag14 = default;
		int num8 = default;
		bool flag17 = default;
		int num7 = default;
		List<GroupPoint> A_2 = default;
		Line2 a_2 = default;
		bool flag6 = default;
		bool flag11 = default;
		bool flag7 = default;
		bool flag5 = default;
		int num5 = default;
		bool flag19 = default;
		bool flag15 = default;
		bool flag16 = default;
		int num6 = default;
		bool flag8 = default;
		bool flag10 = default;
		bool flag9 = default;
		List<GroupPoint> list = default;
		bool flag4 = default;
		bool flag2 = default;
		while (true)
		{
			CombinateType combinateType = A_1 as CombinateType;
			bool flag = combinateType == null;
			int num = 25;
			while (true)
			{
				switch (num)
				{
				case 25:
					if (flag)
					{
						num = 37;
						continue;
					}
					a_ = A_0.ᜄ();
					num3 = 0;
					num = 26;
					continue;
				case 11:
				case 41:
					flag18 = num4 < lXPoint._vertices.Count;
					num = 55;
					continue;
				case 55:
				{
					if (!flag18)
					{
						num = 47;
						continue;
					}
					cncPoint cncPoint2 = new cncPoint();
					cncPoint2.X = lXPoint._vertices[num4].x;
					cncPoint2.Y = lXPoint._vertices[num4].y;
					groupPoint.Points.Add(cncPoint2);
					num4++;
					num = 11;
					continue;
				}
				case 13:
					num = 54;
					continue;
				case 39:
					if (flag12)
					{
						num = 3;
						continue;
					}
					flag13 = lXPoint.PointTyte == 3;
					num = 7;
					continue;
				case 60:
					result = true;
					num = 38;
					continue;
				case 63:
					result = true;
					num = 0;
					continue;
				case 30:
					num = 16;
					continue;
				case 20:
				case 40:
					flag3 = num2 < combinateType.GetLXPointCount(num3);
					num = 8;
					continue;
				case 8:
					if (!flag3)
					{
						num = 13;
						continue;
					}
					a_ = A_0.ᜄ();
					flag14 = ᜤ.ᜀ(A_1: new Line2(lXPoint._vertices[num2 - 1], lXPoint._vertices[num2]), A_0: a_);
					num = 48;
					continue;
				case 3:
					num8 = 1;
					num = 58;
					continue;
				case 46:
				case 50:
					flag17 = num7 < A_2[0].Points.Count;
					num = 52;
					continue;
				case 52:
				{
					if (!flag17)
					{
						num = 5;
						continue;
					}
					Vector2 startPnt = new Vector2(A_2[0].Points[num7 - 1].X, A_2[0].Points[num7 - 1].Y);
					Vector2 endPnt = new Vector2(A_2[0].Points[num7].X, A_2[0].Points[num7].Y);
					a_2 = new Line2(startPnt, endPnt);
					Vector2 vector = new Vector2(A_2[0].Points[num7 - 1].X - A_2[0].Points[num7].X, A_2[0].Points[num7 - 1].Y - A_2[0].Points[num7].Y);
					Vector2 vector2 = new Vector2(A_2[0].Points[num7 - 1].X - a_.center.x, A_2[0].Points[num7 - 1].Y - a_.center.y);
					Vector2 vector3 = new Vector2(a_.center.x - A_2[0].Points[num7].X, a_.center.y - A_2[0].Points[num7].Y);
					double num9 = Math.Sqrt(vector.x * vector.x + vector.y * vector.y);
					double num10 = Math.Sqrt(vector2.x * vector2.x + vector2.y * vector2.y);
					double num11 = Math.Sqrt(vector3.x * vector3.x + vector3.y * vector3.y);
					flag6 = Math.Abs(num10 + num11 - num9) < 1.0;
					num = 12;
					continue;
				}
				case 56:
					result = false;
					num = 27;
					continue;
				case 43:
					num = 19;
					continue;
				case 37:
					result = false;
					num = 35;
					continue;
				case 34:
					num = 51;
					continue;
				case 58:
					flag11 = num8 < combinateType.GetLXPointCount(num3);
					num = 6;
					continue;
				case 6:
				{
					if (!flag11)
					{
						num = 4;
						continue;
					}
					Circle a_3 = new Circle(lXPoint._vertices[num8 - 1], lXPoint.radius);
					result = ᜅ.ᜀ(A_0.ᜄ(), a_3);
					num = 31;
					continue;
				}
				case 5:
					num = 30;
					continue;
				case 12:
					if (flag6)
					{
						num = 33;
						continue;
					}
					flag7 = ᜤ.ᜀ(a_, a_2);
					num = 24;
					continue;
				case 64:
					flag5 = num5 < combinateType.GetLXPointCount(num3);
					num = 49;
					continue;
				case 49:
				{
					if (!flag5)
					{
						num = 43;
						continue;
					}
					Circle a_4 = new Circle(lXPoint._vertices[num5 - 1], lXPoint.radius);
					result = ᜅ.ᜀ(A_0.ᜄ(), a_4);
					num = 21;
					continue;
				}
				case 15:
					if (flag19)
					{
						num = 42;
						continue;
					}
					flag15 = lXPoint.PointTyte == 5;
					num = 32;
					continue;
				case 18:
					result = false;
					num = 14;
					continue;
				case 7:
					if (!flag13)
					{
						flag19 = lXPoint.PointTyte == 4;
						num = 15;
					}
					else
					{
						num = 9;
					}
					continue;
				case 24:
					if (flag7)
					{
						num = 60;
						continue;
					}
					num7++;
					num = 46;
					continue;
				case 4:
					num = 62;
					continue;
				case 9:
					num5 = 1;
					num = 64;
					continue;
				case 1:
				case 23:
					flag16 = num6 < combinateType.GetLXPointCount(num3);
					num = 28;
					continue;
				case 28:
					if (!flag16)
					{
						num = 34;
						continue;
					}
					flag8 = ᜤ.ᜀ(A_1: new Line2(lXPoint._vertices[num6 - 1], lXPoint._vertices[num6]), A_0: a_);
					num = 17;
					continue;
				case 32:
					if (flag15)
					{
						num = 2;
						continue;
					}
					goto case 16;
				case 42:
					num2 = 1;
					num = 20;
					continue;
				case 33:
					result = true;
					num = 59;
					continue;
				case 48:
					if (!flag14)
					{
						num2++;
						num = 40;
					}
					else
					{
						num = 36;
					}
					continue;
				case 16:
				case 19:
				case 51:
				case 54:
				case 62:
					num3++;
					num = 44;
					continue;
				case 22:
					num6 = 1;
					num = 1;
					continue;
				case 57:
					if (!flag10)
					{
						flag12 = lXPoint.PointTyte == 2;
						num = 39;
					}
					else
					{
						num = 22;
					}
					continue;
				case 26:
				case 44:
					flag9 = num3 < combinateType.NumberOfVertices;
					if (true)
					{
					}
					num = 45;
					continue;
				case 45:
					if (flag9)
					{
						lXPoint = combinateType.GetLXPoint(num3);
						flag10 = lXPoint.PointTyte == 0;
						num = 57;
					}
					else
					{
						num = 56;
					}
					continue;
				case 36:
					result = true;
					num = 10;
					continue;
				case 29:
					a_ = A_0.ᜄ();
					num7 = 1;
					num = 50;
					continue;
				case 17:
					if (!flag8)
					{
						num6++;
						num = 23;
					}
					else
					{
						num = 63;
					}
					continue;
				case 2:
				{
					list = new List<GroupPoint>();
					A_2 = new List<GroupPoint>();
					List<double> knot = new List<double>();
					groupPoint = new GroupPoint();
					flag4 = lXPoint._vertices.Count < 1;
					num = 61;
					continue;
				}
				case 61:
					if (flag4)
					{
						num = 18;
						continue;
					}
					num4 = 0;
					num = 41;
					continue;
				case 47:
				{
					list.Add(groupPoint);
					List<double> knot = lXPoint.knot;
					ᜀ(list, knot, ref A_2);
					flag2 = A_2.Count >= 1;
					num = 53;
					continue;
				}
				case 53:
					if (flag2)
					{
						num = 29;
						continue;
					}
					goto case 30;
				case 0:
				case 10:
				case 14:
				case 21:
				case 27:
				case 31:
				case 35:
				case 38:
				case 59:
					return result;
				}
				break;
			}
		}
	}
}
