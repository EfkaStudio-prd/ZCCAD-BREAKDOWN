using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using LitCAD;
using LitCAD.ApplicationServices;
using LitMath;
using OutPutG;

internal class ᜫ : IGraphicsDraw
{
	private Graphics ᜀ = null;

	private Pen ᜁ = null;

	private Brush ᜂ = null;

	private _1757 ᜃ = null;

	[SpecialName]
	public Graphics ᜅ()
	{
		return ᜀ;
	}

	[SpecialName]
	public void ᜄ(Graphics A_0)
	{
		ᜀ = A_0;
	}

	[SpecialName]
	public Pen ᜆ()
	{
		return ᜁ;
	}

	[SpecialName]
	public void ᜄ(Pen A_0)
	{
		ᜁ = A_0;
	}

	[SpecialName]
	public Brush ᜇ()
	{
		return ᜂ;
	}

	[SpecialName]
	public void ᜄ(Brush A_0)
	{
		ᜂ = A_0;
	}

	[SpecialName]
	public _1757 ᜄ()
	{
		return ᜃ;
	}

	public ᜫ(_1757 A_0)
	{
		ᜃ = A_0;
	}

	public void DrawSPLine(List<Vector2> ControlPF, List<double> tension, int startp, int DYIndex, int IsWorkOver)
	{
		int a_ = 1;
		switch (0)
		{
		}
		bool flag12 = default;
		Font font = default;
		SolidBrush brush = default;
		PointF[] array = default;
		bool flag5 = default;
		int num4 = default;
		int num3 = default;
		int num7 = default;
		Vector2 pointInModel = default;
		Vector2 vector = default;
		bool flag8 = default;
		int num9 = default;
		bool flag3 = default;
		Pen pen = default;
		int num6 = default;
		bool flag14 = default;
		bool flag13 = default;
		bool flag11 = default;
		List<GroupPoint> A_ = default;
		bool flag10 = default;
		bool flag9 = default;
		bool flag7 = default;
		bool flag6 = default;
		bool flag4 = default;
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			List<GroupPoint> list = new List<GroupPoint>();
			GroupPoint groupPoint = new GroupPoint();
			List<Vector2> list2 = new List<Vector2>(ControlPF.Count);
			int num = 0;
			int num2 = 18;
			while (true)
			{
				int num10;
				int num5;
				int num11;
				switch (num2)
				{
				case 5:
					num2 = 19;
					continue;
				case 19:
					return;
				case 60:
					if (flag12)
					{
						num2 = 14;
						continue;
					}
					goto case 52;
				case 40:
					ᜅ().DrawString(DYIndex.ToString(), font, brush, array[0]);
					num2 = 35;
					continue;
				case 23:
				case 41:
					flag5 = num4 < array.Length;
					num2 = 11;
					continue;
				case 11:
					num2 = (flag5 ? 15 : 44);
					continue;
				case 36:
					num3 = 0;
					num2 = 24;
					continue;
				case 48:
					num2 = 43;
					continue;
				case 43:
					num10 = (((double)Math.Abs(array[num3].Y - array[num7].Y) > 0.1) ? 1 : 0);
					goto IL_02f6;
				case 14:
					num2 = 21;
					continue;
				case 21:
					num2 = ((!(Math.Abs(pointInModel.x - vector.x) < 0.1)) ? 46 : 7);
					continue;
				case 46:
					num5 = 0;
					goto IL_065e;
				case 42:
					if (flag8)
					{
						num2 = 20;
						continue;
					}
					num7++;
					num2 = 45;
					continue;
				case 29:
					num3 = num9;
					num2 = 32;
					continue;
				case 28:
					if (1 == 0)
					{
					}
					goto case 5;
				case 18:
				case 56:
					flag3 = num < ControlPF.Count;
					num2 = 17;
					continue;
				case 17:
				{
					if (!flag3)
					{
						num2 = 0;
						continue;
					}
					list2.Add(ControlPF[num]);
					cncPoint cncPoint2 = new cncPoint();
					cncPoint2.X = ControlPF[num].x;
					cncPoint2.Y = ControlPF[num].y;
					groupPoint.Points.Add(cncPoint2);
					num++;
					num2 = 56;
					continue;
				}
				case 6:
					num2 = 13;
					continue;
				case 13:
					num11 = (((double)Math.Abs(array[num3].Y - array[num4].Y) > 0.1) ? 1 : 0);
					goto IL_0885;
				case 34:
					num11 = 1;
					goto IL_0885;
				case 15:
					num2 = ((!((double)Math.Abs(array[num3].X - array[num4].X) > 0.1)) ? 6 : 34);
					continue;
				case 3:
				case 47:
					ᜅ().DrawLine(pen, array[num3], array[num6]);
					num2 = 53;
					continue;
				case 58:
					flag14 = array.Length <= 1;
					num2 = 37;
					continue;
				case 37:
					if (!flag14)
					{
						ᜅ().DrawLines(ᜁ, array);
						num2 = 28;
					}
					else
					{
						num2 = 39;
					}
					continue;
				case 39:
					num2 = 5;
					continue;
				case 9:
					num2 = (((double)Math.Abs(array[num3].X - array[num7].X) > 0.1) ? 30 : 48);
					continue;
				case 20:
					num6 = num7;
					num2 = 47;
					continue;
				case 52:
					num9++;
					num2 = 16;
					continue;
				case 25:
				case 45:
					flag13 = num7 < array.Length;
					num2 = 38;
					continue;
				case 38:
					num2 = ((!flag13) ? 3 : 9);
					continue;
				case 32:
					num2 = 52;
					continue;
				case 8:
				case 16:
					flag11 = num9 < A_[0].Points.Count;
					num2 = 51;
					continue;
				case 51:
					if (flag11)
					{
						pointInModel = new Vector2(A_[0].Points[num9].X, A_[0].Points[num9].Y);
						Vector2 vector3 = ᜃ.ModelToCanvas(pointInModel);
						array[num9].X = (float)vector3.x;
						array[num9].Y = (float)vector3.y;
						flag12 = num3 == -1;
						num2 = 60;
					}
					else
					{
						num2 = 31;
					}
					continue;
				case 22:
					if (flag10)
					{
						num2 = 29;
						continue;
					}
					goto case 32;
				case 44:
				case 55:
					ᜅ().DrawLine(pen, array[num3], array[num6]);
					num2 = 49;
					continue;
				case 59:
					num2 = 50;
					continue;
				case 50:
					return;
				case 49:
				case 53:
				{
					Vector2 pointInModel2 = ControlPF[startp];
					Vector2 vector2 = ᜃ.ModelToCanvas(pointInModel2);
					font = new Font(Selections.b("≢ᝤ\u0e66ࡨݪ", a_), 16f);
					Color color = default;
					brush = new SolidBrush(Color.Black);
					flag9 = ᜃ.ᜫ();
					num2 = 12;
					continue;
				}
				case 12:
					if (flag9)
					{
						num2 = 1;
						continue;
					}
					goto case 58;
				case 30:
					num10 = 1;
					goto IL_02f6;
				case 10:
					num4 = num3 + 1;
					num2 = 41;
					continue;
				case 0:
				{
					list.Add(groupPoint);
					vector = ControlPF[startp];
					int count = list2.Count;
					A_ = new List<GroupPoint>();
					ᜃ._1717(list, tension, ref A_);
					flag7 = A_.Count < 1;
					num2 = 4;
					continue;
				}
				case 4:
					if (!flag7)
					{
						array = new PointF[A_[0].Points.Count];
						num3 = -1;
						int num8 = 0;
						num9 = 0;
						num2 = 8;
					}
					else
					{
						num2 = 59;
					}
					continue;
				case 35:
					num2 = 58;
					continue;
				case 24:
					num6 = 0;
					flag6 = num3 + 1 < array.Length;
					num2 = 27;
					continue;
				case 27:
					if (!flag6)
					{
						num7 = 0;
						num2 = 25;
					}
					else
					{
						num2 = 10;
					}
					continue;
				case 2:
					num6 = num4;
					num2 = 55;
					continue;
				case 7:
					num2 = 33;
					continue;
				case 33:
					num5 = ((Math.Abs(pointInModel.y - vector.y) < 0.1) ? 1 : 0);
					goto IL_065e;
				case 26:
					if (!flag4)
					{
						num4++;
						num2 = 23;
					}
					else
					{
						num2 = 2;
					}
					continue;
				case 31:
					pen = new Pen(Color.Green, 7f);
					pen.StartCap = LineCap.Round;
					pen.EndCap = LineCap.ArrowAnchor;
					flag2 = num3 == -1;
					num2 = 57;
					continue;
				case 57:
					if (flag2)
					{
						num2 = 36;
						continue;
					}
					goto case 24;
				case 1:
					flag = array.Length != 0;
					num2 = 54;
					continue;
				case 54:
					{
						if (flag)
						{
							num2 = 40;
							continue;
						}
						goto case 35;
					}
					IL_065e:
					flag10 = (byte)num5 != 0;
					num2 = 22;
					continue;
					IL_02f6:
					flag8 = (byte)num10 != 0;
					num2 = 42;
					continue;
					IL_0885:
					flag4 = (byte)num11 != 0;
					num2 = 26;
					continue;
				}
				break;
			}
		}
	}

	public void DrawCombinateSPLine(List<CombinateData> ControlP, List<double> tension, int isworkover)
	{
		switch (0)
		{
		}
		bool flag7 = default;
		bool flag3 = default;
		int num2 = default;
		bool flag8 = default;
		bool flag6 = default;
		bool flag5 = default;
		bool flag4 = default;
		int num3 = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = ControlP.Count > 0;
			int num = 20;
			while (true)
			{
				switch (num)
				{
				case 20:
					if (flag)
					{
						num = 25;
						continue;
					}
					return;
				case 13:
					num = 23;
					continue;
				case 6:
					if (flag7)
					{
						num = 14;
						continue;
					}
					flag3 = ControlP[num2].PointTyte == 3;
					num = 17;
					continue;
				case 4:
				case 10:
				case 18:
				case 21:
				case 23:
					num2++;
					num = 8;
					continue;
				case 9:
					if (!flag8)
					{
						flag7 = ControlP[num2].PointTyte == 1;
						num = 6;
					}
					else
					{
						num = 11;
					}
					continue;
				case 19:
					if (flag6)
					{
						num = 12;
						continue;
					}
					goto case 4;
				case 0:
				case 8:
					flag5 = num2 < ControlP.Count;
					num = 24;
					continue;
				case 24:
					if (flag5)
					{
						flag8 = ControlP[num2].PointTyte == 0;
						if (true)
						{
						}
						num = 9;
					}
					else
					{
						num = 22;
					}
					continue;
				case 3:
					if (!flag4)
					{
						flag6 = ControlP[num2].PointTyte == 5;
						num = 19;
					}
					else
					{
						num = 1;
					}
					continue;
				case 14:
					DrawArc(ControlP[num2]._vertices[0], ControlP[num2].radius, ControlP[num2].startAngle, ControlP[num2].endAngle);
					num = 18;
					continue;
				case 12:
					ᜁ.Color = ControlP[num2].mColor;
					DrawSPLine(ControlP[num2]._vertices, ControlP[num2].knot, ControlP[num2].nStartP, ControlP[num2].nDYIndex, isworkover);
					num = 4;
					continue;
				case 22:
					num = 16;
					continue;
				case 16:
					return;
				case 17:
					if (!flag3)
					{
						flag4 = ControlP[num2].PointTyte == 4;
						num = 3;
					}
					else
					{
						num = 2;
					}
					continue;
				case 25:
					num2 = 0;
					num = 0;
					continue;
				case 11:
					DrawLine(ControlP[num2]._vertices[0], ControlP[num2]._vertices[1]);
					num = 10;
					continue;
				case 2:
					DrawRectangle(ControlP[num2]._vertices[0], ControlP[num2].width, ControlP[num2].heighth);
					num = 21;
					continue;
				case 1:
					ᜁ.Color = ControlP[num2].mColor;
					num3 = 0;
					num = 5;
					continue;
				case 5:
				case 7:
					flag2 = num3 < ControlP[num2]._vertices.Count - 1;
					num = 15;
					continue;
				case 15:
					if (flag2)
					{
						DrawLine(ControlP[num2]._vertices[num3], ControlP[num2]._vertices[num3 + 1]);
						num3++;
						num = 7;
					}
					else
					{
						num = 13;
					}
					continue;
				}
				break;
			}
		}
	}

	public void DrawLine(Vector2 startPoint, Vector2 endPoint)
	{
		int a_ = 10;
		if (true)
		{
		}
		Font font = new Font(Selections.b("\u2d6bᱭ\u196f፱ᡳ", a_), 16f);
		SolidBrush solidBrush = new SolidBrush(Color.White);
		float num = 0f;
		float num2 = 0f;
		Vector2 vector = ᜃ.ModelToCanvas(startPoint);
		new AdjustableArrowCap(8f, 8f, isFilled: false);
		Vector2 vector2 = ᜃ.ModelToCanvas(startPoint);
		Vector2 vector3 = ᜃ.ModelToCanvas(endPoint);
		ᜅ().DrawLine(ᜁ, (float)vector2.x, (float)vector2.y, (float)vector3.x, (float)vector3.y);
	}

	public void DrawXLine(Vector2 basePoint, Vector2 direction)
	{
		switch (0)
		{
		}
		bool flag3 = default;
		Vector2 vector6 = default;
		bool flag6 = default;
		bool flag5 = default;
		bool flag4 = default;
		Vector2 vector4 = default;
		bool flag2 = default;
		while (true)
		{
			Vector2 vector = ᜃ.ModelToCanvas(basePoint);
			Vector2 vector2 = ᜃ.ModelToCanvas(basePoint + direction);
			Vector2 vector3 = (vector2 - vector).normalized;
			double num = double.MinValue;
			double num2 = double.MinValue;
			bool flag = vector3.y != 0.0;
			int num3 = 14;
			while (true)
			{
				int num5;
				int num6;
				switch (num3)
				{
				case 14:
					if (flag)
					{
						num3 = 12;
						continue;
					}
					goto case 1;
				case 19:
					num3 = 8;
					continue;
				case 8:
					num3 = ((num > 0.0) ? 6 : 30);
					continue;
				case 6:
					num5 = 1;
					goto IL_0308;
				case 2:
					num3 = 15;
					continue;
				case 15:
					num6 = ((vector3.x * vector3.y >= 0.0) ? 1 : 0);
					goto IL_039a;
				case 3:
					num6 = 0;
					goto IL_039a;
				case 18:
					num3 = ((num2 > 0.0) ? 31 : 29);
					continue;
				case 9:
					num5 = 0;
					goto IL_0308;
				case 16:
					vector3 = -vector3;
					num3 = 4;
					continue;
				case 31:
					num6 = 1;
					goto IL_039a;
				case 12:
				{
					double num7 = vector.y / vector3.y;
					num = vector.x - num7 * vector3.x;
					num3 = 1;
					continue;
				}
				case 1:
					flag3 = vector3.x != 0.0;
					num3 = 5;
					continue;
				case 5:
					if (flag3)
					{
						num3 = 25;
						continue;
					}
					goto case 19;
				case 4:
				{
					Vector2 vector7 = vector6 + 10000.0 * vector3;
					ᜅ().DrawLine(ᜁ, (float)vector6.x, (float)vector6.y, (float)vector7.x, (float)vector7.y);
					num3 = 28;
					continue;
				}
				case 28:
					return;
				case 10:
					vector6 = new Vector2(num);
					flag6 = vector3.y < 0.0;
					num3 = 21;
					continue;
				case 21:
					if (flag6)
					{
						num3 = 16;
						continue;
					}
					goto case 4;
				case 20:
					num3 = (flag5 ? 10 : 18);
					continue;
				case 29:
					num3 = 22;
					continue;
				case 22:
					num3 = ((num2 == 0.0) ? 2 : 3);
					continue;
				case 30:
					num3 = 26;
					continue;
				case 26:
					num3 = ((num == 0.0) ? 23 : 9);
					continue;
				case 0:
					vector3 = -vector3;
					num3 = 24;
					continue;
				case 11:
					if (flag4)
					{
						num3 = 27;
						continue;
					}
					return;
				case 23:
					num3 = 7;
					continue;
				case 7:
					if (true)
					{
					}
					num5 = ((vector3.x * vector3.y >= 0.0) ? 1 : 0);
					goto IL_0308;
				case 24:
				{
					Vector2 vector5 = vector4 + 10000.0 * vector3;
					ᜅ().DrawLine(ᜁ, (float)vector4.x, (float)vector4.y, (float)vector5.x, (float)vector5.y);
					num3 = 17;
					continue;
				}
				case 17:
					return;
				case 27:
					vector4 = new Vector2(0.0, num2);
					flag2 = vector3.x < 0.0;
					num3 = 13;
					continue;
				case 13:
					if (flag2)
					{
						num3 = 0;
						continue;
					}
					goto case 24;
				case 25:
					{
						double num4 = vector.x / vector3.x;
						num2 = vector.y - num4 * vector3.y;
						num3 = 19;
						continue;
					}
					IL_039a:
					flag4 = (byte)num6 != 0;
					num3 = 11;
					continue;
					IL_0308:
					flag5 = (byte)num5 != 0;
					num3 = 20;
					continue;
				}
				break;
			}
		}
	}

	public void DrawRay(Vector2 basePoint, Vector2 direction)
	{
		switch (0)
		{
		}
		double num7 = default;
		double num4 = default;
		bool flag2 = default;
		bool flag6 = default;
		bool flag5 = default;
		bool flag3 = default;
		bool flag4 = default;
		bool flag = default;
		while (true)
		{
			Vector2 vector = ᜃ.ModelToCanvas(basePoint);
			Vector2 vector2 = ᜃ.ModelToCanvas(basePoint + direction);
			Vector2 normalized = (vector2 - vector).normalized;
			double num = double.MinValue;
			double num2 = double.MinValue;
			int num3 = 38;
			while (true)
			{
				int num6;
				int num5;
				switch (num3)
				{
				case 38:
					if (vector.x > 0.0)
					{
						num3 = 2;
						continue;
					}
					goto IL_012f;
				case 28:
					num6 = 0;
					goto IL_030f;
				case 4:
					num3 = 21;
					continue;
				case 21:
					num3 = ((num2 != 0.0) ? 7 : 14);
					continue;
				case 31:
					num3 = 15;
					continue;
				case 39:
					num3 = 12;
					continue;
				case 34:
					num = vector.x + num7 * normalized.x;
					num3 = 39;
					continue;
				case 5:
					num4 = (0.0 - vector.x) / normalized.x;
					flag2 = num4 >= 0.0;
					num3 = 30;
					continue;
				case 30:
					if (flag2)
					{
						num3 = 36;
						continue;
					}
					goto case 27;
				case 15:
				case 20:
					num3 = 23;
					continue;
				case 23:
					if (!(num > 0.0))
					{
						num3 = 29;
						continue;
					}
					goto IL_0220;
				case 1:
					num5 = 1;
					goto IL_044a;
				case 12:
					flag6 = normalized.x != 0.0;
					num3 = 17;
					continue;
				case 17:
					if (flag6)
					{
						num3 = 5;
						continue;
					}
					goto case 31;
				case 3:
					num7 = (0.0 - vector.y) / normalized.y;
					flag5 = num7 >= 0.0;
					num3 = 22;
					continue;
				case 22:
					if (flag5)
					{
						num3 = 34;
						continue;
					}
					goto case 39;
				case 26:
					num3 = 24;
					continue;
				case 24:
					if (!(normalized.x * normalized.y >= 0.0))
					{
						num3 = 0;
						continue;
					}
					goto IL_0220;
				case 7:
					num5 = 0;
					goto IL_044a;
				case 27:
					num3 = 31;
					continue;
				case 18:
					if (flag3)
					{
						num3 = 19;
						continue;
					}
					if (true)
					{
					}
					flag4 = normalized.y != 0.0;
					num3 = 16;
					continue;
				case 37:
					num3 = 32;
					continue;
				case 32:
					if (vector.y > 0.0)
					{
						num3 = 8;
						continue;
					}
					goto IL_012f;
				case 8:
					num3 = 25;
					continue;
				case 25:
					num6 = ((vector.y < 10000.0) ? 1 : 0);
					goto IL_030f;
				case 2:
					num3 = 11;
					continue;
				case 11:
					if (vector.x < 10000.0)
					{
						num3 = 37;
						continue;
					}
					goto IL_012f;
				case 16:
					if (flag4)
					{
						num3 = 3;
						continue;
					}
					goto case 12;
				case 29:
					num3 = 9;
					continue;
				case 9:
					if (num == 0.0)
					{
						num3 = 26;
						continue;
					}
					goto case 0;
				case 14:
					num3 = 35;
					continue;
				case 35:
					num5 = ((normalized.x * normalized.y >= 0.0) ? 1 : 0);
					goto IL_044a;
				case 33:
					if (flag)
					{
						num3 = 6;
						continue;
					}
					return;
				case 36:
					num2 = vector.y + num4 * normalized.y;
					num3 = 27;
					continue;
				case 0:
					num3 = 10;
					continue;
				case 10:
					if (!(num2 > 0.0))
					{
						num3 = 4;
						continue;
					}
					goto IL_0220;
				case 6:
				{
					Vector2 vector3 = vector + 10000.0 * normalized;
					ᜅ().DrawLine(ᜁ, (float)vector.x, (float)vector.y, (float)vector3.x, (float)vector3.y);
					num3 = 13;
					continue;
				}
				case 13:
					return;
				case 19:
					{
						num = 1.0;
						num2 = 1.0;
						num3 = 20;
						continue;
					}
					IL_030f:
					flag3 = (byte)num6 != 0;
					num3 = 18;
					continue;
					IL_012f:
					num3 = 28;
					continue;
					IL_044a:
					flag = (byte)num5 != 0;
					num3 = 33;
					continue;
					IL_0220:
					num3 = 1;
					continue;
				}
				break;
			}
		}
	}

	public void DrawCircle(Vector2 center, double radius)
	{
		if (true)
		{
		}
		Vector2 vector = ᜃ.ModelToCanvas(center);
		double num = ᜃ.ModelToCanvas(radius);
		ᜅ().DrawEllipse(ᜁ, (float)(vector.x - num), (float)(vector.y - num), (float)num * 2f, (float)num * 2f);
	}

	public void DrawArc(Vector2 center, double radius, double startAngle, double endAngle)
	{
		switch (0)
		{
		}
		bool flag2 = default;
		while (true)
		{
			Vector2 vector = ᜃ.ModelToCanvas(center);
			double num = ᜃ.ModelToCanvas(radius);
			double num2 = global::ᜅ.ᜀ(0.0 - startAngle);
			double num3 = global::ᜅ.ᜀ(0.0 - endAngle);
			double num4 = endAngle - startAngle;
			bool flag = endAngle < startAngle;
			int num5 = 4;
			while (true)
			{
				switch (num5)
				{
				case 4:
					if (true)
					{
					}
					if (flag)
					{
						num5 = 5;
						continue;
					}
					goto case 1;
				case 2:
					ᜅ().DrawArc(ᜆ(), (float)(vector.x - num), (float)(vector.y - num), (float)num * 2f, (float)num * 2f, (float)(num2 * 180.0 / 3.1415926), 0f - (float)(num4 * 180.0 / 3.1415926));
					num5 = 0;
					continue;
				case 0:
					return;
				case 1:
					flag2 = num > 0.0;
					num5 = 3;
					continue;
				case 3:
					if (flag2)
					{
						num5 = 2;
						continue;
					}
					return;
				case 5:
					num4 += 6.2831852;
					num5 = 1;
					continue;
				}
				break;
			}
		}
	}

	public void DrawRectangle(Vector2 position, double width, double height)
	{
		if (true)
		{
		}
		double num = ᜃ.ModelToCanvas(width);
		double num2 = ᜃ.ModelToCanvas(height);
		Vector2 vector = ᜃ.ModelToCanvas(position);
		vector.y -= num2;
		ᜅ().DrawRectangle(ᜆ(), (float)vector.x, (float)vector.y, (float)num, (float)num2);
	}

	public Vector2 DrawText(Vector2 position, string text, double height, string fontName, TextAlignment textAlign)
	{
		int a_ = 12;
		switch (0)
		{
		}
		Font font = default;
		StringFormat stringFormat = default;
		Vector2 result = default;
		TextAlignment textAlignment = default;
		while (true)
		{
			int num = (int)ᜃ.ModelToCanvas(height);
			bool flag = num <= 0;
			int num2 = 19;
			while (true)
			{
				string text2;
				string familyName;
				FontStyle style;
				switch (num2)
				{
				case 19:
					if (flag)
					{
						num2 = 7;
						continue;
					}
					position = ᜃ.ModelToCanvas(position);
					num2 = 2;
					continue;
				case 11:
					text2 = Selections.b("⽭ɯ\u1b71ᕳ\u1a75", a_);
					goto IL_02cd;
				case 2:
					if (fontName == "")
					{
						if (true)
						{
						}
						num2 = 11;
					}
					else
					{
						num2 = 5;
					}
					continue;
				case 0:
				case 4:
				case 6:
				case 8:
				case 9:
				case 13:
				case 15:
				case 16:
				case 17:
				case 18:
				{
					PointF pointF = new PointF((float)position.x, (float)position.y);
					ᜅ().DrawString(text, font, ᜂ, pointF, stringFormat);
					SizeF sizeF = ᜅ().MeasureString(text, font, pointF, stringFormat);
					double x = ᜃ.CanvasToModel(sizeF.Width);
					double y = ᜃ.CanvasToModel(sizeF.Height);
					result = new Vector2(x, y);
					num2 = 1;
					continue;
				}
				case 5:
					num2 = 10;
					continue;
				case 10:
					text2 = fontName;
					goto IL_02cd;
				case 12:
					num2 = 13;
					continue;
				case 7:
					result = new Vector2(0.0, 0.0);
					num2 = 3;
					continue;
				case 14:
					switch (textAlignment)
					{
					case TextAlignment.CenterTop:
						stringFormat.Alignment = StringAlignment.Center;
						stringFormat.LineAlignment = StringAlignment.Near;
						num2 = 16;
						break;
					case TextAlignment.LeftTop:
						stringFormat.Alignment = StringAlignment.Near;
						stringFormat.LineAlignment = StringAlignment.Near;
						num2 = 17;
						break;
					case TextAlignment.RightMiddle:
						stringFormat.Alignment = StringAlignment.Far;
						stringFormat.LineAlignment = StringAlignment.Center;
						num2 = 8;
						break;
					case TextAlignment.CenterMiddle:
						stringFormat.Alignment = StringAlignment.Center;
						stringFormat.LineAlignment = StringAlignment.Center;
						num2 = 18;
						break;
					case TextAlignment.LeftMiddle:
						stringFormat.Alignment = StringAlignment.Near;
						stringFormat.LineAlignment = StringAlignment.Center;
						num2 = 6;
						break;
					case TextAlignment.RightTop:
						stringFormat.Alignment = StringAlignment.Far;
						stringFormat.LineAlignment = StringAlignment.Near;
						num2 = 15;
						break;
					case TextAlignment.RightBottom:
						stringFormat.Alignment = StringAlignment.Far;
						stringFormat.LineAlignment = StringAlignment.Far;
						num2 = 9;
						break;
					default:
						num2 = 12;
						break;
					case TextAlignment.LeftBottom:
						stringFormat.Alignment = StringAlignment.Near;
						stringFormat.LineAlignment = StringAlignment.Far;
						num2 = 0;
						break;
					case TextAlignment.CenterBottom:
						stringFormat.Alignment = StringAlignment.Center;
						stringFormat.LineAlignment = StringAlignment.Far;
						num2 = 4;
						break;
					}
					continue;
				case 1:
				case 3:
					{
						return result;
					}
					IL_02cd:
					familyName = text2;
					style = FontStyle.Regular;
					font = new Font(familyName, num, style);
					stringFormat = new StringFormat();
					stringFormat.Alignment = StringAlignment.Near;
					stringFormat.LineAlignment = StringAlignment.Far;
					textAlignment = textAlign;
					num2 = 14;
					continue;
				}
				break;
			}
		}
	}
}
