using System;
using System.Collections.Generic;
using System.Drawing;
using LitCAD.DatabaseServices;
using LitMath;
using OutPutG;

internal class ᜣ : ᜠ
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
			int num4 = 12;
			while (true)
			{
				int num8;
				double num5;
				switch (num4)
				{
				case 12:
					if (!((double)Math.Abs(pointF.X) > 1E-06))
					{
						num4 = 5;
						continue;
					}
					goto case 13;
				case 14:
					num8 = 1;
					goto IL_01cf;
				case 2:
					num7 = 0.0 - num7;
					num4 = 9;
					continue;
				case 8:
					if (true)
					{
					}
					num8 = 0;
					goto IL_01cf;
				case 20:
					if (!flag)
					{
						num7 = 0.0;
						num4 = 17;
					}
					else
					{
						num4 = 18;
					}
					continue;
				case 16:
					num5 = 1.0;
					goto IL_0307;
				case 3:
					num4 = 0;
					continue;
				case 0:
					num8 = (((double)Math.Abs(pointF2.Y) > 1E-06) ? 1 : 0);
					goto IL_01cf;
				case 13:
					num4 = 4;
					continue;
				case 4:
					num4 = ((!((double)Math.Abs(pointF2.X) > 1E-06)) ? 3 : 14);
					continue;
				case 1:
				case 17:
					flag2 = num < 0.0;
					num4 = 15;
					continue;
				case 15:
					if (flag2)
					{
						num4 = 2;
						continue;
					}
					goto case 9;
				case 18:
					num6 = num2 / num3;
					num4 = 6;
					continue;
				case 6:
					num4 = ((!(num6 > 1.0)) ? 10 : 16);
					continue;
				case 5:
					num4 = 19;
					continue;
				case 19:
					num4 = (((double)Math.Abs(pointF.Y) > 1E-06) ? 13 : 8);
					continue;
				case 10:
					num4 = 7;
					continue;
				case 7:
					num5 = num6;
					goto IL_0307;
				case 9:
					result = num7;
					num4 = 11;
					continue;
				case 11:
					{
						return result;
					}
					IL_01cf:
					flag = (byte)num8 != 0;
					num4 = 20;
					continue;
					IL_0307:
					num6 = num5;
					num7 = Math.Acos(num6);
					num4 = 1;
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
			int num3 = 17;
			while (true)
			{
				switch (num3)
				{
				case 17:
					if (flag)
					{
						num3 = 20;
						continue;
					}
					flag7 = A_0 < 45.0;
					num3 = 11;
					continue;
				case 38:
					flag10 = A_1 < 80.0;
					num3 = 28;
					continue;
				case 28:
					if (flag10)
					{
						num3 = 1;
						continue;
					}
					num2 = A_1 / 4.0 * num;
					num3 = 14;
					continue;
				case 23:
					num2 = 10.0 * num;
					num3 = 8;
					continue;
				case 39:
					num2 = 10.0 * num;
					num3 = 0;
					continue;
				case 25:
					if (flag9)
					{
						num3 = 30;
						continue;
					}
					num2 = A_1 / 3.0 * num;
					num3 = 34;
					continue;
				case 5:
					num2 = 6.0 * num;
					num3 = 26;
					continue;
				case 10:
					if (!flag3)
					{
						flag9 = A_1 < 90.0;
						num3 = 25;
					}
					else
					{
						num3 = 38;
					}
					continue;
				case 19:
					flag6 = A_1 < 50.0;
					num3 = 35;
					continue;
				case 35:
					if (flag6)
					{
						num3 = 23;
						continue;
					}
					num2 = A_1 / 5.0 * num;
					num3 = 31;
					continue;
				case 30:
					num2 = 30.0 * num;
					num3 = 27;
					continue;
				case 18:
				case 22:
				case 29:
				case 33:
				case 36:
					result = num2;
					num3 = 7;
					continue;
				case 16:
					num2 = 6.0 * num;
					num3 = 15;
					continue;
				case 20:
					flag11 = A_1 < 10.0;
					num3 = 4;
					continue;
				case 4:
					if (flag11)
					{
						num3 = 24;
						continue;
					}
					flag4 = A_1 < 50.0;
					num3 = 3;
					continue;
				case 12:
					if (!flag5)
					{
						num2 = A_1 / 10.0 * num;
						num3 = 32;
					}
					else
					{
						num3 = 39;
					}
					continue;
				case 0:
				case 9:
				case 26:
				case 32:
					num3 = 29;
					continue;
				case 11:
					if (flag7)
					{
						num3 = 13;
						continue;
					}
					flag2 = A_0 < 90.0;
					num3 = 37;
					continue;
				case 2:
				case 14:
					num3 = 33;
					continue;
				case 1:
					num2 = 20.0 * num;
					num3 = 2;
					continue;
				case 15:
				case 21:
					num3 = 18;
					continue;
				case 8:
				case 31:
					num3 = 22;
					continue;
				case 13:
					flag8 = A_1 < 42.0;
					num3 = 6;
					continue;
				case 6:
					if (!flag8)
					{
						num2 = A_1 / 7.0 * num;
						num3 = 21;
					}
					else
					{
						num3 = 16;
					}
					continue;
				case 3:
					if (true)
					{
					}
					if (!flag4)
					{
						flag5 = A_1 < 100.0;
						num3 = 12;
					}
					else
					{
						num3 = 5;
					}
					continue;
				case 27:
				case 34:
					num3 = 36;
					continue;
				case 37:
					if (!flag2)
					{
						flag3 = A_0 < 135.0;
						num3 = 10;
					}
					else
					{
						num3 = 19;
					}
					continue;
				case 24:
					num2 = 3.0 * num;
					num3 = 9;
					continue;
				case 7:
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
			int num = 1;
			while (true)
			{
				double num2;
				switch (num)
				{
				case 1:
					num = ((A_1 == 0.0) ? 4 : 3);
					continue;
				case 3:
					num = 0;
					continue;
				case 0:
					num2 = A_0 / A_1;
					goto IL_005b;
				case 4:
					num2 = 0.0;
					goto IL_005b;
				case 2:
					{
						return result;
					}
					IL_005b:
					result = num2;
					if (true)
					{
					}
					num = 2;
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
			int num = 6;
			while (true)
			{
				int num3;
				int num2;
				switch (num)
				{
				case 6:
					if (flag)
					{
						num = 12;
						continue;
					}
					flag3 = A_1 == 4;
					num = 16;
					continue;
				case 11:
					num3 = 0;
					goto IL_01e0;
				case 16:
					if (flag3)
					{
						num = 7;
						continue;
					}
					goto IL_0123;
				case 17:
					num2 = 0;
					goto IL_01bf;
				case 18:
					result = 1.0;
					num = 14;
					continue;
				case 8:
					num = 1;
					continue;
				case 1:
					num2 = ((A_2 < A_3[A_0 + 1]) ? 1 : 0);
					goto IL_01bf;
				case 13:
					num = 15;
					continue;
				case 15:
					num3 = ((A_2 == A_3[A_4]) ? 1 : 0);
					goto IL_01e0;
				case 10:
					if (!flag2)
					{
						result = 0.0;
						num = 2;
					}
					else
					{
						num = 19;
					}
					continue;
				case 4:
					if (flag4)
					{
						num = 18;
						continue;
					}
					goto IL_0123;
				case 7:
					num = 9;
					continue;
				case 9:
					num = ((A_0 == A_4) ? 13 : 11);
					continue;
				case 12:
					num = 5;
					continue;
				case 5:
					num = ((A_2 >= A_3[A_0]) ? 8 : 17);
					continue;
				case 19:
					result = 1.0;
					num = 0;
					continue;
				case 0:
				case 2:
				case 3:
				case 14:
					{
						return result;
					}
					IL_01bf:
					flag2 = (byte)num2 != 0;
					num = 10;
					continue;
					IL_0123:
					result = ᜁ(A_2 - A_3[A_0], A_3[A_0 + A_1 - 1] - A_3[A_0]) * ᜀ(A_0, A_1 - 1, A_2, A_3, A_4) + ᜁ(A_3[A_0 + A_1] - A_2, A_3[A_0 + A_1] - A_3[A_0 + 1]) * ᜀ(A_0 + 1, A_1 - 1, A_2, A_3, A_4);
					num = 3;
					continue;
					IL_01e0:
					flag4 = (byte)num3 != 0;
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
			int num13 = 64;
			while (true)
			{
				int num17;
				double num15;
				int num14;
				switch (num13)
				{
				case 54:
					num++;
					num13 = 52;
					continue;
				case 42:
					num16 = 1;
					num = 0;
					num13 = 0;
					continue;
				case 69:
					num13 = ((!flag16) ? 31 : 23);
					continue;
				case 57:
					if (!flag12)
					{
						double x = A_0[num12].Points[num2].X;
						double y = A_0[num12].Points[num2].Y;
						num5 += ᜀ(num2, 4, num3, A_1, count) * A_0[num12].Points[num2].X;
						num6 += ᜀ(num2, 4, num3, A_1, count) * A_0[num12].Points[num2].Y;
						num2++;
						num13 = 65;
					}
					else
					{
						num13 = 61;
					}
					continue;
				case 55:
					cncPoint5.Bright = 0;
					groupPoint.Points.Add(cncPoint5);
					num13 = 4;
					continue;
				case 25:
					num17 = 0;
					goto IL_05b9;
				case 45:
					num13 = 11;
					continue;
				case 11:
					num15 = num8;
					goto IL_0439;
				case 24:
					num++;
					num13 = 66;
					continue;
				case 61:
					num13 = 20;
					continue;
				case 47:
					num13 = 6;
					continue;
				case 6:
					num14 = ((num2 < count - 1) ? 1 : 0);
					goto IL_03e3;
				case 22:
					if (flag15)
					{
						num13 = 32;
						continue;
					}
					goto case 26;
				case 59:
				case 64:
					flag13 = num12 < A_0.Count;
					num13 = 68;
					continue;
				case 68:
					if (!flag13)
					{
						num13 = 15;
						continue;
					}
					flag3 = A_0[0].Points.Count >= 4;
					num13 = 1;
					continue;
				case 15:
					return;
				case 18:
					if (flag7)
					{
						num13 = 3;
						continue;
					}
					goto case 24;
				case 0:
				case 66:
					flag6 = num < count - 1;
					if (true)
					{
					}
					num13 = 12;
					continue;
				case 12:
					if (flag6)
					{
						flag7 = ᜀ(A_0[num12].Points[num].X, A_0[num12].Points[num].Y, A_0[num12].Points[num + 1].X, A_0[num12].Points[num + 1].Y) > num11;
						num13 = 18;
					}
					else
					{
						num13 = 36;
					}
					continue;
				case 46:
				case 65:
					flag4 = num2 <= num;
					num13 = 19;
					continue;
				case 19:
					if (flag4)
					{
						flag12 = num2 >= count;
						num13 = 57;
					}
					else
					{
						num13 = 43;
					}
					continue;
				case 13:
				case 49:
					flag18 = num3 < A_1[num + 1];
					num13 = 58;
					continue;
				case 58:
					if (flag18)
					{
						num5 = (num6 = 0.0);
						num2 = num - 3;
						num13 = 46;
					}
					else
					{
						num13 = 54;
					}
					continue;
				case 8:
				case 51:
				case 67:
					num10 = (float)ᜀ(num8, num9);
					num10 /= 2f;
					num7 = (num4 - num3) / (double)num10;
					num13 = 13;
					continue;
				case 16:
					if (flag8)
					{
						num13 = 21;
						continue;
					}
					goto case 28;
				case 30:
					cncPoint6 = new cncPoint((float)A_0[0].Points[0].X, (float)A_0[0].Points[0].Y);
					cncPoint5 = new cncPoint((float)A_0[0].Points[A_0.Count - 1].X, (float)A_0[0].Points[A_0.Count - 1].Y);
					flag17 = ᜀ(cncPoint6.X, cncPoint6.Y, cncPoint5.X, cncPoint5.Y) > num11;
					num13 = 35;
					continue;
				case 35:
					if (flag17)
					{
						num13 = 55;
						continue;
					}
					groupPoint.Points.Add(cncPoint6);
					num13 = 7;
					continue;
				case 33:
					if (!flag11)
					{
						flag16 = num3 > num4;
						num13 = 69;
					}
					else
					{
						num13 = 41;
					}
					continue;
				case 26:
					num13 = 37;
					continue;
				case 37:
					num13 = ((num2 > num - 3) ? 62 : 25);
					continue;
				case 52:
				case 60:
					flag14 = num < count2 - 1;
					num13 = 63;
					continue;
				case 63:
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
					num13 = 38;
					continue;
				case 4:
				case 7:
					num13 = 27;
					continue;
				case 31:
					num13 = ((num2 <= num - 3) ? 50 : 47);
					continue;
				case 41:
					num13 = 67;
					continue;
				case 34:
				case 38:
					flag10 = num2 <= num;
					num13 = 2;
					continue;
				case 2:
					if (flag10)
					{
						flag11 = num2 >= count;
						num13 = 33;
					}
					else
					{
						num13 = 51;
					}
					continue;
				case 44:
					flag9 = A_0[0].Points.Count > 1;
					num13 = 10;
					continue;
				case 10:
					if (flag9)
					{
						num13 = 30;
						continue;
					}
					goto case 27;
				case 23:
					num13 = 8;
					continue;
				case 32:
					num18 = ᜀ(A_0[num12].Points[num2].X, A_0[num12].Points[num2].Y, A_0[num12].Points[num2 - 1].X, A_0[num12].Points[num2 - 1].Y, A_0[num12].Points[num2 + 1].X, A_0[num12].Points[num2 + 1].Y);
					num18 = Math.Abs(num18);
					num13 = 29;
					continue;
				case 29:
					num13 = ((num18 > num8) ? 39 : 45);
					continue;
				case 9:
				case 48:
					num3 += num7;
					num13 = 49;
					continue;
				case 20:
				case 43:
					cncPoint4 = new cncPoint();
					cncPoint4.X = num5;
					cncPoint4.Y = num6;
					flag5 = flag;
					num13 = 56;
					continue;
				case 56:
					if (flag5)
					{
						num13 = 5;
						continue;
					}
					cncPoint4.Bright = 1;
					groupPoint.Points.Add(cncPoint4);
					num13 = 9;
					continue;
				case 39:
					num15 = num18;
					goto IL_0439;
				case 17:
					cncPoint2 = A_0[num12].Points[0];
					cncPoint2 = A_0[num12].Points[count - 1];
					num13 = 14;
					continue;
				case 14:
					return;
				case 3:
					num16++;
					num13 = 24;
					continue;
				case 62:
					num13 = 53;
					continue;
				case 53:
					num17 = ((num2 <= num) ? 1 : 0);
					goto IL_05b9;
				case 1:
					if (flag3)
					{
						num13 = 42;
						continue;
					}
					goto case 40;
				case 40:
					count2 = A_1.Count;
					num = 3;
					num13 = 60;
					continue;
				case 36:
					flag2 = num16 <= 2;
					num13 = 70;
					continue;
				case 70:
					num13 = (flag2 ? 17 : 40);
					continue;
				case 21:
					num9 += ᜀ(A_0[num12].Points[num2].X, A_0[num12].Points[num2].Y, A_0[num12].Points[num2 - 1].X, A_0[num12].Points[num2 - 1].Y);
					num13 = 28;
					continue;
				case 50:
					num14 = 0;
					goto IL_03e3;
				case 27:
					A_2.Add(groupPoint);
					num12++;
					num13 = 59;
					continue;
				case 5:
					cncPoint4.Bright = 0;
					groupPoint.Points.Add(cncPoint4);
					flag = false;
					num13 = 48;
					continue;
				case 28:
					{
						num2++;
						num13 = 34;
						continue;
					}
					IL_0439:
					num8 = num15;
					num13 = 26;
					continue;
					IL_05b9:
					flag8 = (byte)num17 != 0;
					num13 = 16;
					continue;
					IL_03e3:
					flag15 = (byte)num14 != 0;
					num13 = 22;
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
			int num = 10;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 10:
					if (A_0.left < A_1.left)
					{
						num = 0;
						continue;
					}
					goto IL_00c4;
				case 11:
					num = 4;
					continue;
				case 4:
					if (true)
					{
					}
					if (A_0.top > A_1.top)
					{
						num = 6;
						continue;
					}
					goto IL_00c4;
				case 6:
					num = 7;
					continue;
				case 7:
					num2 = ((A_0.right > A_1.right) ? 1 : 0);
					goto IL_00fd;
				case 8:
					result = true;
					num = 5;
					continue;
				case 2:
					num2 = 0;
					goto IL_00fd;
				case 0:
					num = 9;
					continue;
				case 9:
					if (A_0.bottom < A_1.bottom)
					{
						num = 11;
						continue;
					}
					goto IL_00c4;
				case 1:
					if (!flag)
					{
						result = false;
						num = 3;
					}
					else
					{
						num = 8;
					}
					continue;
				case 3:
				case 5:
					{
						return result;
					}
					IL_00c4:
					num = 2;
					continue;
					IL_00fd:
					flag = (byte)num2 != 0;
					num = 1;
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
			PolySline polySline = A_1 as PolySline;
			bool flag = polySline == null;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					if (flag)
					{
						num = 0;
						continue;
					}
					Bounding a_ = A_0.ᜄ();
					Bounding bounding = polySline.bounding;
					flag2 = ᜀ(bounding, a_);
					num = 3;
					continue;
				}
				case 6:
					result = true;
					num = 5;
					continue;
				case 3:
					if (true)
					{
					}
					if (flag2)
					{
						num = 6;
						continue;
					}
					result = false;
					num = 1;
					continue;
				case 0:
					result = false;
					num = 4;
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
		List<GroupPoint> list = default;
		List<GroupPoint> A_2 = default;
		GroupPoint groupPoint = default;
		bool flag3 = default;
		bool result = default;
		bool flag6 = default;
		bool flag7 = default;
		Bounding a_ = default;
		Line2 a_2 = default;
		bool flag5 = default;
		int num3 = default;
		int num2 = default;
		bool flag4 = default;
		bool flag2 = default;
		while (true)
		{
			PolySline polySline = A_1 as PolySline;
			bool flag = polySline == null;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					if (flag)
					{
						num = 8;
						continue;
					}
					list = new List<GroupPoint>();
					A_2 = new List<GroupPoint>();
					List<double> list2 = new List<double>();
					groupPoint = new GroupPoint();
					flag3 = polySline.NumberOfVertices < 1;
					num = 22;
					continue;
				}
				case 4:
					result = true;
					num = 3;
					continue;
				case 23:
					if (flag6)
					{
						num = 20;
						continue;
					}
					flag7 = ᜤ.ᜀ(a_, a_2);
					num = 9;
					continue;
				case 7:
				case 15:
					flag5 = num3 < A_2[0].Points.Count;
					num = 6;
					continue;
				case 6:
					if (flag5)
					{
						Vector2 startPnt = new Vector2(A_2[0].Points[num3 - 1].X, A_2[0].Points[num3 - 1].Y);
						Vector2 endPnt = new Vector2(A_2[0].Points[num3].X, A_2[0].Points[num3].Y);
						a_2 = new Line2(startPnt, endPnt);
						Vector2 vector = new Vector2(A_2[0].Points[num3 - 1].X - A_2[0].Points[num3].X, A_2[0].Points[num3 - 1].Y - A_2[0].Points[num3].Y);
						Vector2 vector2 = new Vector2(A_2[0].Points[num3 - 1].X - a_.center.x, A_2[0].Points[num3 - 1].Y - a_.center.y);
						Vector2 vector3 = new Vector2(a_.center.x - A_2[0].Points[num3].X, a_.center.y - A_2[0].Points[num3].Y);
						double num4 = Math.Sqrt(vector.x * vector.x + vector.y * vector.y);
						double num5 = Math.Sqrt(vector2.x * vector2.x + vector2.y * vector2.y);
						double num6 = Math.Sqrt(vector3.x * vector3.x + vector3.y * vector3.y);
						flag6 = Math.Abs(num5 + num6 - num4) < 1.0;
						num = 23;
					}
					else
					{
						num = 2;
					}
					continue;
				case 22:
					if (!flag3)
					{
						num2 = 0;
						if (true)
						{
						}
						num = 13;
					}
					else
					{
						num = 18;
					}
					continue;
				case 9:
					if (flag7)
					{
						num = 4;
						continue;
					}
					num3++;
					num = 7;
					continue;
				case 12:
					a_ = A_0.ᜄ();
					num3 = 1;
					num = 15;
					continue;
				case 18:
					result = false;
					num = 19;
					continue;
				case 2:
					result = false;
					num = 1;
					continue;
				case 11:
				case 13:
					flag4 = num2 < polySline.NumberOfVertices;
					num = 10;
					continue;
				case 10:
				{
					if (!flag4)
					{
						num = 17;
						continue;
					}
					cncPoint cncPoint2 = new cncPoint();
					cncPoint2.X = polySline.GetPointAt(num2).x;
					cncPoint2.Y = polySline.GetPointAt(num2).y;
					groupPoint.Points.Add(cncPoint2);
					num2++;
					num = 11;
					continue;
				}
				case 8:
					result = false;
					num = 16;
					continue;
				case 17:
				{
					list.Add(groupPoint);
					List<double> list2 = polySline.GetSPlineKnotVector();
					ᜀ(list, list2, ref A_2);
					flag2 = A_2.Count >= 1;
					num = 21;
					continue;
				}
				case 21:
					if (!flag2)
					{
						result = false;
						num = 14;
					}
					else
					{
						num = 12;
					}
					continue;
				case 20:
					result = true;
					num = 5;
					continue;
				case 1:
				case 3:
				case 5:
				case 14:
				case 16:
				case 19:
					return result;
				}
				break;
			}
		}
	}
}
