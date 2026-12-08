using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using ClipperLib;
using LitCAD;
using LitCAD.ApplicationServices;
using LitCAD.Colors;
using LitCAD.DatabaseServices;
using LitCAD.Windows;
using LitMath;
using MatterLib;
using NestingLibPort;
using NestingLibPort.Data;
using NestingLibPort.Util;
using OutPutG;

internal class _171D : ᝑ
{
	internal override bool ᜀ(Bounding A_0, Entity A_1)
	{
		switch (0)
		{
		}
		bool flag3 = default;
		bool result = default;
		Line2 line1st4 = default;
		Line2 line2nd = default;
		LitMath.Vector2 intersection = default;
		Line2 line1st2 = default;
		Line2 line1st3 = default;
		bool flag4 = default;
		int num2 = default;
		Line2 line1st = default;
		bool flag2 = default;
		while (true)
		{
			PolySline polySline = A_1 as PolySline;
			bool flag = polySline == null;
			int num = 5;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 5:
				{
					if (flag)
					{
						num = 19;
						continue;
					}
					Bounding bounding = polySline.bounding;
					flag3 = A_0.Contains(bounding);
					num = 4;
					continue;
				}
				case 19:
					result = false;
					num = 11;
					continue;
				case 21:
					num = 13;
					continue;
				case 13:
					if (!Line2.Intersect(line1st4, line2nd, ref intersection))
					{
						num = 3;
						continue;
					}
					goto IL_02c2;
				case 2:
					if (!Line2.Intersect(line1st2, line2nd, ref intersection))
					{
						num = 18;
						continue;
					}
					goto IL_02c2;
				case 18:
					num = 9;
					continue;
				case 9:
					if (!Line2.Intersect(line1st3, line2nd, ref intersection))
					{
						num = 21;
						continue;
					}
					goto IL_02c2;
				case 17:
				case 20:
					flag4 = num2 < polySline.NumberOfVertices;
					num = 0;
					continue;
				case 0:
					if (flag4)
					{
						LitMath.Vector2 pointAt = polySline.GetPointAt(num2 - 1);
						LitMath.Vector2 pointAt2 = polySline.GetPointAt(num2);
						line2nd = new Line2(pointAt, pointAt2);
						intersection = default;
						if (true)
						{
						}
						num = 2;
					}
					else
					{
						num = 14;
					}
					continue;
				case 16:
					result = true;
					num = 10;
					continue;
				case 4:
				{
					if (flag3)
					{
						num = 16;
						continue;
					}
					Rectangle2 rectangle = new Rectangle2(new LitMath.Vector2(A_0.left, A_0.bottom), new LitMath.Vector2(A_0.right, A_0.top));
					line1st2 = new Line2(rectangle.leftBottom, rectangle.leftTop);
					line1st3 = new Line2(rectangle.leftTop, rectangle.rightTop);
					line1st4 = new Line2(rectangle.rightTop, rectangle.rightBottom);
					line1st = new Line2(rectangle.rightBottom, rectangle.leftBottom);
					num2 = 1;
					num = 17;
					continue;
				}
				case 14:
					result = false;
					num = 15;
					continue;
				case 3:
					num = 1;
					continue;
				case 1:
					num3 = (Line2.Intersect(line1st, line2nd, ref intersection) ? 1 : 0);
					goto IL_02d1;
				case 6:
					result = true;
					num = 7;
					continue;
				case 12:
					num3 = 1;
					goto IL_02d1;
				case 8:
					if (!flag2)
					{
						num2++;
						num = 20;
					}
					else
					{
						num = 6;
					}
					continue;
				case 7:
				case 10:
				case 11:
				case 15:
					{
						return result;
					}
					IL_02d1:
					flag2 = (byte)num3 != 0;
					num = 8;
					continue;
					IL_02c2:
					num = 12;
					continue;
				}
				break;
			}
		}
	}
}
internal class _173C : ᝑ
{
	internal override bool ᜀ(Bounding A_0, Entity A_1)
	{
		bool result = default;
		while (true)
		{
			Xline xline = A_1 as Xline;
			bool flag = xline == null;
			if (true)
			{
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						num = 1;
						continue;
					}
					result = ᝍ.ᜀ(A_0, xline);
					num = 2;
					continue;
				case 1:
					result = false;
					num = 3;
					continue;
				case 2:
				case 3:
					return result;
				}
				break;
			}
		}
	}
}
internal enum _171C
{
	ᜀ = 1,
	ᜁ
}
internal class _1734
{
	private _1757 m_ᜀ;

	private LitMath.Vector2 ᜁ;

	private Bitmap ᜂ;

	private int ᜃ;

	private int ᜄ;

	private int ᜅ;

	private int ᜆ;

	internal void ᜀ(int A_0, int A_1)
	{
		ᜃ = A_0;
		ᜄ = A_1;
	}

	internal _1734(_1757 A_0)
	{
		int a_ = 0;
		this.m_ᜀ = null;
		ᜁ = new LitMath.Vector2(0.0, 0.0);
		ᜂ = null;
		ᜃ = 500;
		ᜄ = 500;
		ᜅ = 20;
		ᜆ = 20;
		base._002Ector();
		this.m_ᜀ = A_0;
		ᜂ = new Bitmap(ᜃ + 22, ᜄ + 22);
		Font font = new Font(Selections.b("⍡ᙣཥ१٩", a_), 10f);
		System.Drawing.Color color = System.Drawing.Color.FromArgb(127, 0, 0);
		System.Drawing.Color color2 = System.Drawing.Color.FromArgb(127, 0, 0);
		Graphics graphics = Graphics.FromImage(ᜂ);
		graphics.Clear(System.Drawing.Color.Transparent);
		graphics.Dispose();
	}

	internal void ᜀ(Graphics A_0)
	{
		if (true)
		{
		}
		LitMath.Vector2 vector = this.m_ᜀ.ModelToCanvas(ᜁ);
		System.Drawing.Color a_ = System.Drawing.Color.FromArgb(127, 0, 0);
		LitMath.Vector2 pointInModel = new LitMath.Vector2(0.0, 0.0);
		LitMath.Vector2 pointInModel2 = new LitMath.Vector2(ᜃ);
		LitMath.Vector2 vector2 = this.m_ᜀ.ModelToCanvas(pointInModel);
		LitMath.Vector2 vector3 = this.m_ᜀ.ModelToCanvas(pointInModel2);
		A_0.DrawLine(ᜰ.ᜀ().ᜀ(a_, 0.0), (float)vector2.x, (float)vector2.y, (float)vector3.x, (float)vector3.y);
		LitMath.Vector2 pointInModel3 = new LitMath.Vector2(0.0, 0.0);
		LitMath.Vector2 pointInModel4 = new LitMath.Vector2(0.0, ᜄ);
		LitMath.Vector2 vector4 = this.m_ᜀ.ModelToCanvas(pointInModel3);
		LitMath.Vector2 vector5 = this.m_ᜀ.ModelToCanvas(pointInModel4);
		A_0.DrawLine(ᜰ.ᜀ().ᜀ(a_, 0.0), (float)vector4.x, (float)vector4.y, (float)vector5.x, (float)vector5.y);
		LitMath.Vector2 pointInModel5 = new LitMath.Vector2(ᜃ);
		LitMath.Vector2 pointInModel6 = new LitMath.Vector2(ᜃ, ᜄ);
		LitMath.Vector2 vector6 = this.m_ᜀ.ModelToCanvas(pointInModel5);
		LitMath.Vector2 vector7 = this.m_ᜀ.ModelToCanvas(pointInModel6);
		A_0.DrawLine(ᜰ.ᜀ().ᜀ(a_, 0.0), (float)vector6.x, (float)vector6.y, (float)vector7.x, (float)vector7.y);
		LitMath.Vector2 pointInModel7 = new LitMath.Vector2(0.0, ᜄ);
		LitMath.Vector2 pointInModel8 = new LitMath.Vector2(ᜃ, ᜄ);
		LitMath.Vector2 vector8 = this.m_ᜀ.ModelToCanvas(pointInModel7);
		LitMath.Vector2 vector9 = this.m_ᜀ.ModelToCanvas(pointInModel8);
		A_0.DrawLine(ᜰ.ᜀ().ᜀ(a_, 0.0), (float)vector8.x, (float)vector8.y, (float)vector9.x, (float)vector9.y);
		A_0.DrawImage(ᜂ, (float)vector.x - (float)ᜅ, (float)vector.y - (float)ᜂ.Height + (float)ᜆ, new RectangleF(0f, 0f, ᜂ.Width, ᜂ.Height), GraphicsUnit.Pixel);
	}
}
internal class _171B : IGraphicsDraw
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

	public _171B(_1757 A_0)
	{
		ᜃ = A_0;
	}

	public void DrawCombinateSPLine(List<CombinateData> ControlP, List<double> tension, int IsWorkOver)
	{
		switch (0)
		{
		}
		bool flag4 = default;
		bool flag5 = default;
		int num2 = default;
		bool flag7 = default;
		bool flag3 = default;
		bool flag8 = default;
		bool flag6 = default;
		int num3 = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = ControlP.Count > 0;
			int num = 18;
			while (true)
			{
				switch (num)
				{
				case 18:
					if (flag)
					{
						num = 4;
						continue;
					}
					return;
				case 8:
					num = 24;
					continue;
				case 23:
					if (flag4)
					{
						num = 21;
						continue;
					}
					flag5 = ControlP[num2].PointTyte == 3;
					num = 1;
					continue;
				case 0:
				case 15:
				case 17:
				case 22:
				case 24:
					num2++;
					num = 11;
					continue;
				case 11:
					if (1 == 0)
					{
					}
					goto case 14;
				case 12:
					if (!flag7)
					{
						flag4 = ControlP[num2].PointTyte == 1;
						num = 23;
					}
					else
					{
						num = 6;
					}
					continue;
				case 2:
					if (flag3)
					{
						num = 10;
						continue;
					}
					goto case 0;
				case 14:
					flag8 = num2 < ControlP.Count;
					num = 3;
					continue;
				case 3:
					if (flag8)
					{
						flag7 = ControlP[num2].PointTyte == 0;
						num = 12;
					}
					else
					{
						num = 20;
					}
					continue;
				case 25:
					if (!flag6)
					{
						flag3 = ControlP[num2].PointTyte == 5;
						num = 2;
					}
					else
					{
						num = 9;
					}
					continue;
				case 21:
					DrawArc(ControlP[num2]._vertices[0], ControlP[num2].radius, ControlP[num2].startAngle, ControlP[num2].endAngle);
					num = 0;
					continue;
				case 10:
					DrawSPLine(ControlP[num2]._vertices, ControlP[num2].knot, ControlP[num2].nStartP, ControlP[num2].nDYIndex, IsWorkOver);
					num = 17;
					continue;
				case 20:
					num = 7;
					continue;
				case 7:
					return;
				case 1:
					if (!flag5)
					{
						flag6 = ControlP[num2].PointTyte == 4;
						num = 25;
					}
					else
					{
						num = 5;
					}
					continue;
				case 4:
					num2 = 0;
					num = 14;
					continue;
				case 6:
					DrawLine(ControlP[num2]._vertices[0], ControlP[num2]._vertices[1]);
					num = 15;
					continue;
				case 5:
					DrawRectangle(ControlP[num2]._vertices[0], ControlP[num2].width, ControlP[num2].heighth);
					num = 22;
					continue;
				case 9:
					num3 = 0;
					num = 13;
					continue;
				case 13:
				case 19:
					flag2 = num3 < ControlP[num2]._vertices.Count - 1;
					num = 16;
					continue;
				case 16:
					if (flag2)
					{
						DrawLine(ControlP[num2]._vertices[num3], ControlP[num2]._vertices[num3 + 1]);
						num3++;
						num = 19;
					}
					else
					{
						num = 8;
					}
					continue;
				}
				break;
			}
		}
	}

	public void DrawSPLine(List<LitMath.Vector2> ControlPF, List<double> tension, int startp, int ndyindex, int IsWorkOver)
	{
		switch (0)
		{
		}
		int num4 = default;
		int num7 = default;
		bool flag = default;
		List<OutPutG.GroupPoint> A_ = default;
		LitMath.Vector2 pointInModel = default;
		PointF[] array = default;
		bool flag2 = default;
		Pen pen = default;
		int num6 = default;
		int num5 = default;
		bool flag8 = default;
		int num9 = default;
		bool flag6 = default;
		bool flag9 = default;
		LitMath.Vector2 vector = default;
		bool flag4 = default;
		bool flag7 = default;
		bool flag5 = default;
		bool flag3 = default;
		while (true)
		{
			List<OutPutG.GroupPoint> list = new List<OutPutG.GroupPoint>();
			OutPutG.GroupPoint groupPoint = new OutPutG.GroupPoint();
			List<LitMath.Vector2> list2 = new List<LitMath.Vector2>(ControlPF.Count);
			int num = 0;
			int num2 = 37;
			while (true)
			{
				int num10;
				int num8;
				int num3;
				switch (num2)
				{
				case 15:
					num4 = num7;
					num2 = 28;
					continue;
				case 2:
				case 34:
					flag = num7 < A_[0].Points.Count;
					num2 = 36;
					continue;
				case 36:
				{
					if (!flag)
					{
						num2 = 30;
						continue;
					}
					pointInModel = new LitMath.Vector2(A_[0].Points[num7].X, A_[0].Points[num7].Y);
					LitMath.Vector2 vector2 = ᜃ.ModelToCanvas(pointInModel);
					array[num7].X = (float)vector2.x;
					array[num7].Y = (float)vector2.y;
					flag2 = num4 == 0;
					num2 = 9;
					continue;
				}
				case 5:
				case 11:
					ᜅ().DrawLine(pen, array[num4], array[num6]);
					num2 = 24;
					continue;
				case 24:
					return;
				case 6:
					num6 = num5;
					num2 = 11;
					continue;
				case 33:
					num10 = 1;
					goto IL_060e;
				case 1:
				case 38:
					flag8 = num5 < array.Length;
					num2 = 39;
					continue;
				case 39:
					num2 = (flag8 ? 4 : 5);
					continue;
				case 17:
					num8 = 1;
					goto IL_02c2;
				case 25:
					num6 = num9;
					num2 = 42;
					continue;
				case 42:
					if (1 == 0)
					{
					}
					goto case 27;
				case 10:
					num3 = 0;
					goto IL_03ee;
				case 7:
					if (!flag6)
					{
						num5++;
						num2 = 1;
					}
					else
					{
						num2 = 6;
					}
					continue;
				case 26:
				case 31:
					flag9 = num9 < array.Length;
					num2 = 18;
					continue;
				case 18:
					num2 = (flag9 ? 23 : 27);
					continue;
				case 13:
					num5 = num4 + 1;
					num2 = 38;
					continue;
				case 28:
					num2 = 0;
					continue;
				case 19:
				{
					list.Add(groupPoint);
					vector = ControlPF[startp];
					int count = list2.Count;
					A_ = new List<OutPutG.GroupPoint>();
					ᜃ._1717(list, tension, ref A_);
					array = new PointF[A_[0].Points.Count];
					num4 = 0;
					num7 = 0;
					num2 = 34;
					continue;
				}
				case 23:
					num2 = ((!((double)Math.Abs(array[num4].X - array[num9].X) > 0.1)) ? 22 : 33);
					continue;
				case 21:
					if (flag4)
					{
						num2 = 15;
						continue;
					}
					goto case 28;
				case 0:
					num7++;
					num2 = 2;
					continue;
				case 27:
					ᜅ().DrawLine(pen, array[num4], array[num6]);
					num2 = 32;
					continue;
				case 32:
					return;
				case 30:
				{
					pen = new Pen(System.Drawing.Color.Green, 5f);
					pen.StartCap = LineCap.Round;
					pen.EndCap = LineCap.ArrowAnchor;
					SolidBrush solidBrush = new SolidBrush(System.Drawing.Color.Black);
					num6 = 0;
					flag7 = num4 + 1 <= array.Length;
					num2 = 20;
					continue;
				}
				case 20:
					if (!flag7)
					{
						num9 = num4 + 1;
						num2 = 31;
					}
					else
					{
						num2 = 13;
					}
					continue;
				case 14:
				case 37:
					flag5 = num < ControlPF.Count;
					num2 = 41;
					continue;
				case 41:
					if (flag5)
					{
						list2.Add(ControlPF[num]);
						OutPutG.cncPoint cncPoint2 = new OutPutG.cncPoint();
						cncPoint2.X = ControlPF[num].x;
						cncPoint2.Y = ControlPF[num].y;
						groupPoint.Points.Add(cncPoint2);
						num++;
						num2 = 14;
					}
					else
					{
						num2 = 19;
					}
					continue;
				case 9:
					if (flag2)
					{
						num2 = 29;
						continue;
					}
					goto case 0;
				case 29:
					num2 = 16;
					continue;
				case 16:
					num2 = ((Math.Abs(pointInModel.x - vector.x) < 0.1) ? 12 : 10);
					continue;
				case 22:
					num2 = 8;
					continue;
				case 8:
					num10 = (((double)Math.Abs(array[num4].Y - array[num9].Y) > 0.1) ? 1 : 0);
					goto IL_060e;
				case 3:
					if (flag3)
					{
						num2 = 25;
						continue;
					}
					num9++;
					num2 = 26;
					continue;
				case 35:
					num2 = 43;
					continue;
				case 43:
					num8 = (((double)Math.Abs(array[num4].Y - array[num5].Y) > 0.1) ? 1 : 0);
					goto IL_02c2;
				case 4:
					num2 = ((!((double)Math.Abs(array[num4].X - array[num5].X) > 0.1)) ? 35 : 17);
					continue;
				case 12:
					num2 = 40;
					continue;
				case 40:
					{
						num3 = ((Math.Abs(pointInModel.y - vector.y) < 0.1) ? 1 : 0);
						goto IL_03ee;
					}
					IL_03ee:
					flag4 = (byte)num3 != 0;
					num2 = 21;
					continue;
					IL_02c2:
					flag6 = (byte)num8 != 0;
					num2 = 7;
					continue;
					IL_060e:
					flag3 = (byte)num10 != 0;
					num2 = 3;
					continue;
				}
				break;
			}
		}
	}

	public void DrawLine(LitMath.Vector2 startPoint, LitMath.Vector2 endPoint)
	{
		int a_ = 9;
		if (true)
		{
		}
		Font font = new Font(Selections.b("⩪Ὤٮၰὲ", a_), 16f);
		SolidBrush solidBrush = new SolidBrush(System.Drawing.Color.Black);
		ᜅ().DrawLine(ᜁ, (float)startPoint.x, (float)startPoint.y, (float)endPoint.x, (float)endPoint.y);
	}

	public void DrawXLine(LitMath.Vector2 basePoint, LitMath.Vector2 direction)
	{
		switch (0)
		{
		}
		bool flag3 = default;
		LitMath.Vector2 vector3 = default;
		bool flag6 = default;
		bool flag5 = default;
		bool flag4 = default;
		LitMath.Vector2 vector = default;
		bool flag2 = default;
		while (true)
		{
			direction.Normalize();
			double num = double.MinValue;
			double num2 = double.MinValue;
			bool flag = direction.y != 0.0;
			int num3 = 21;
			while (true)
			{
				int num5;
				int num6;
				switch (num3)
				{
				case 21:
					if (flag)
					{
						num3 = 28;
						continue;
					}
					goto case 11;
				case 24:
					num3 = 12;
					continue;
				case 12:
					num3 = ((!(num > 0.0)) ? 23 : 0);
					continue;
				case 0:
					num5 = 1;
					goto IL_02da;
				case 27:
					num3 = 20;
					continue;
				case 20:
					num6 = ((direction.x * direction.y >= 0.0) ? 1 : 0);
					goto IL_036c;
				case 16:
					num6 = 0;
					goto IL_036c;
				case 4:
					num3 = ((num2 > 0.0) ? 29 : 3);
					continue;
				case 5:
					num5 = 0;
					goto IL_02da;
				case 30:
					direction = -direction;
					num3 = 8;
					continue;
				case 29:
					num6 = 1;
					goto IL_036c;
				case 28:
				{
					double num7 = basePoint.y / direction.y;
					num = basePoint.x - num7 * direction.x;
					num3 = 11;
					continue;
				}
				case 11:
					flag3 = direction.x != 0.0;
					num3 = 22;
					continue;
				case 22:
					if (flag3)
					{
						num3 = 19;
						continue;
					}
					goto case 24;
				case 8:
				{
					LitMath.Vector2 vector4 = vector3 + 10000.0 * direction;
					ᜅ().DrawLine(ᜁ, (float)vector3.x, (float)vector3.y, (float)vector4.x, (float)vector4.y);
					num3 = 18;
					continue;
				}
				case 18:
					return;
				case 1:
					vector3 = new LitMath.Vector2(num);
					flag6 = direction.y < 0.0;
					num3 = 14;
					continue;
				case 14:
					if (flag6)
					{
						num3 = 30;
						continue;
					}
					goto case 8;
				case 15:
					num3 = (flag5 ? 1 : 4);
					continue;
				case 3:
					num3 = 17;
					continue;
				case 17:
					num3 = ((num2 == 0.0) ? 27 : 16);
					continue;
				case 23:
					num3 = 10;
					continue;
				case 10:
					num3 = ((num == 0.0) ? 26 : 5);
					continue;
				case 6:
					direction = -direction;
					num3 = 2;
					continue;
				case 7:
					if (flag4)
					{
						num3 = 9;
						continue;
					}
					return;
				case 26:
					num3 = 25;
					continue;
				case 25:
					if (true)
					{
					}
					num5 = ((direction.x * direction.y >= 0.0) ? 1 : 0);
					goto IL_02da;
				case 2:
				{
					LitMath.Vector2 vector2 = vector + 10000.0 * direction;
					ᜅ().DrawLine(ᜁ, (float)vector.x, (float)vector.y, (float)vector2.x, (float)vector2.y);
					num3 = 31;
					continue;
				}
				case 31:
					return;
				case 9:
					vector = new LitMath.Vector2(0.0, num2);
					flag2 = direction.x < 0.0;
					num3 = 13;
					continue;
				case 13:
					if (flag2)
					{
						num3 = 6;
						continue;
					}
					goto case 2;
				case 19:
					{
						double num4 = basePoint.x / direction.x;
						num2 = basePoint.y - num4 * direction.y;
						num3 = 24;
						continue;
					}
					IL_036c:
					flag4 = (byte)num6 != 0;
					num3 = 7;
					continue;
					IL_02da:
					flag5 = (byte)num5 != 0;
					num3 = 15;
					continue;
				}
				break;
			}
		}
	}

	public void DrawRay(LitMath.Vector2 basePnt, LitMath.Vector2 dir)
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
			dir.Normalize();
			double num = double.MinValue;
			double num2 = double.MinValue;
			int num3 = 11;
			while (true)
			{
				int num6;
				int num5;
				switch (num3)
				{
				case 11:
					if (basePnt.x > 0.0)
					{
						num3 = 23;
						continue;
					}
					goto IL_0105;
				case 36:
					num6 = 0;
					goto IL_02e4;
				case 34:
					num3 = 15;
					continue;
				case 15:
					num3 = ((num2 != 0.0) ? 24 : 6);
					continue;
				case 39:
					num3 = 0;
					continue;
				case 17:
					num3 = 13;
					continue;
				case 5:
					num = basePnt.x + num7 * dir.x;
					num3 = 17;
					continue;
				case 21:
					num4 = (0.0 - basePnt.x) / dir.x;
					flag2 = num4 >= 0.0;
					num3 = 25;
					continue;
				case 25:
					if (flag2)
					{
						num3 = 20;
						continue;
					}
					goto case 4;
				case 0:
				case 29:
					num3 = 19;
					continue;
				case 19:
					if (!(num > 0.0))
					{
						num3 = 22;
						continue;
					}
					goto IL_01f5;
				case 35:
					num5 = 1;
					goto IL_041b;
				case 13:
					flag6 = dir.x != 0.0;
					num3 = 26;
					continue;
				case 26:
					if (flag6)
					{
						num3 = 21;
						continue;
					}
					goto case 39;
				case 7:
					num7 = (0.0 - basePnt.y) / dir.y;
					flag5 = num7 >= 0.0;
					num3 = 9;
					continue;
				case 9:
					if (flag5)
					{
						num3 = 5;
						continue;
					}
					goto case 17;
				case 10:
					num3 = 28;
					continue;
				case 28:
					if (!(dir.x * dir.y >= 0.0))
					{
						num3 = 8;
						continue;
					}
					goto IL_01f5;
				case 24:
					num5 = 0;
					goto IL_041b;
				case 4:
					num3 = 39;
					continue;
				case 2:
					if (flag3)
					{
						num3 = 1;
						continue;
					}
					if (true)
					{
					}
					flag4 = dir.y != 0.0;
					num3 = 18;
					continue;
				case 30:
					num3 = 12;
					continue;
				case 12:
					if (basePnt.y > 0.0)
					{
						num3 = 16;
						continue;
					}
					goto IL_0105;
				case 16:
					num3 = 37;
					continue;
				case 37:
					num6 = ((basePnt.y < 10000.0) ? 1 : 0);
					goto IL_02e4;
				case 23:
					num3 = 33;
					continue;
				case 33:
					if (basePnt.x < 10000.0)
					{
						num3 = 30;
						continue;
					}
					goto IL_0105;
				case 18:
					if (flag4)
					{
						num3 = 7;
						continue;
					}
					goto case 13;
				case 22:
					num3 = 38;
					continue;
				case 38:
					if (num == 0.0)
					{
						num3 = 10;
						continue;
					}
					goto case 8;
				case 6:
					num3 = 27;
					continue;
				case 27:
					num5 = ((dir.x * dir.y >= 0.0) ? 1 : 0);
					goto IL_041b;
				case 14:
					if (flag)
					{
						num3 = 3;
						continue;
					}
					return;
				case 20:
					num2 = basePnt.y + num4 * dir.y;
					num3 = 4;
					continue;
				case 8:
					num3 = 32;
					continue;
				case 32:
					if (!(num2 > 0.0))
					{
						num3 = 34;
						continue;
					}
					goto IL_01f5;
				case 3:
				{
					LitMath.Vector2 vector = basePnt + 10000.0 * dir;
					ᜅ().DrawLine(ᜁ, (float)basePnt.x, (float)basePnt.y, (float)vector.x, (float)vector.y);
					num3 = 31;
					continue;
				}
				case 31:
					return;
				case 1:
					{
						num = 1.0;
						num2 = 1.0;
						num3 = 29;
						continue;
					}
					IL_02e4:
					flag3 = (byte)num6 != 0;
					num3 = 2;
					continue;
					IL_0105:
					num3 = 36;
					continue;
					IL_041b:
					flag = (byte)num5 != 0;
					num3 = 14;
					continue;
					IL_01f5:
					num3 = 35;
					continue;
				}
				break;
			}
		}
	}

	public void DrawCircle(LitMath.Vector2 center, double radius)
	{
		if (true)
		{
		}
		ᜅ().DrawEllipse(ᜁ, (float)(center.x - radius), (float)(center.y - radius), (float)radius * 2f, (float)radius * 2f);
	}

	public void DrawArc(LitMath.Vector2 center, double radius, double startAngle, double endAngle)
	{
		switch (0)
		{
		}
		while (true)
		{
			if (true)
			{
			}
			double num = global::ᜅ.ᜀ(0.0 - startAngle);
			double num2 = global::ᜅ.ᜀ(0.0 - endAngle);
			double num3 = endAngle - startAngle;
			bool flag = endAngle < startAngle;
			int num4 = 2;
			while (true)
			{
				switch (num4)
				{
				case 2:
					if (flag)
					{
						num4 = 1;
						continue;
					}
					goto case 0;
				case 1:
					num3 += 6.2831852;
					num4 = 0;
					continue;
				case 0:
					ᜅ().DrawArc(ᜆ(), (float)(center.x - radius), (float)(center.y - radius), (float)radius * 2f, (float)radius * 2f, (float)(num * 180.0 / 3.1415926), 0f - (float)(num3 * 180.0 / 3.1415926));
					return;
				}
				break;
			}
		}
	}

	public void DrawRectangle(LitMath.Vector2 position, double width, double height)
	{
		if (true)
		{
		}
		ᜅ().DrawRectangle(ᜆ(), (float)position.x, (float)position.y, (float)width, (float)height);
	}

	public LitMath.Vector2 DrawText(LitMath.Vector2 position, string text, double height, string fontName, LitCAD.TextAlignment textAlign)
	{
		int a_ = 2;
		switch (0)
		{
		}
		Font font = default;
		StringFormat stringFormat = default;
		LitMath.Vector2 result = default;
		LitCAD.TextAlignment textAlignment = default;
		while (true)
		{
			int num = (int)height;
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
					num2 = ((!flag) ? 12 : 0);
					continue;
				case 2:
					text2 = Selections.b("╣ᑥŧ୩k", a_);
					goto IL_0293;
				case 12:
					if (fontName == "")
					{
						if (true)
						{
						}
						num2 = 2;
					}
					else
					{
						num2 = 18;
					}
					continue;
				case 4:
				case 5:
				case 6:
				case 8:
				case 9:
				case 10:
				case 13:
				case 15:
				case 16:
				case 17:
				{
					PointF pointF = new PointF((float)position.x, (float)position.y);
					ᜅ().DrawString(text, font, ᜂ, pointF, stringFormat);
					SizeF sizeF = ᜅ().MeasureString(text, font, pointF, stringFormat);
					result = new LitMath.Vector2(sizeF.Width, sizeF.Height);
					num2 = 14;
					continue;
				}
				case 18:
					num2 = 7;
					continue;
				case 7:
					text2 = fontName;
					goto IL_0293;
				case 3:
					num2 = 6;
					continue;
				case 0:
					result = new LitMath.Vector2(0.0, 0.0);
					num2 = 1;
					continue;
				case 11:
					switch (textAlignment)
					{
					case LitCAD.TextAlignment.CenterTop:
						stringFormat.Alignment = StringAlignment.Center;
						stringFormat.LineAlignment = StringAlignment.Near;
						num2 = 5;
						break;
					case LitCAD.TextAlignment.LeftTop:
						stringFormat.Alignment = StringAlignment.Near;
						stringFormat.LineAlignment = StringAlignment.Near;
						num2 = 16;
						break;
					case LitCAD.TextAlignment.RightMiddle:
						stringFormat.Alignment = StringAlignment.Far;
						stringFormat.LineAlignment = StringAlignment.Center;
						num2 = 4;
						break;
					case LitCAD.TextAlignment.CenterMiddle:
						stringFormat.Alignment = StringAlignment.Center;
						stringFormat.LineAlignment = StringAlignment.Center;
						num2 = 9;
						break;
					case LitCAD.TextAlignment.LeftMiddle:
						stringFormat.Alignment = StringAlignment.Near;
						stringFormat.LineAlignment = StringAlignment.Center;
						num2 = 8;
						break;
					case LitCAD.TextAlignment.RightTop:
						stringFormat.Alignment = StringAlignment.Far;
						stringFormat.LineAlignment = StringAlignment.Near;
						num2 = 13;
						break;
					case LitCAD.TextAlignment.RightBottom:
						stringFormat.Alignment = StringAlignment.Far;
						stringFormat.LineAlignment = StringAlignment.Far;
						num2 = 17;
						break;
					default:
						num2 = 3;
						break;
					case LitCAD.TextAlignment.LeftBottom:
						stringFormat.Alignment = StringAlignment.Near;
						stringFormat.LineAlignment = StringAlignment.Far;
						num2 = 10;
						break;
					case LitCAD.TextAlignment.CenterBottom:
						stringFormat.Alignment = StringAlignment.Center;
						stringFormat.LineAlignment = StringAlignment.Far;
						num2 = 15;
						break;
					}
					continue;
				case 1:
				case 14:
					{
						return result;
					}
					IL_0293:
					familyName = text2;
					style = FontStyle.Regular;
					font = new Font(familyName, num, style);
					stringFormat = new StringFormat();
					stringFormat.Alignment = StringAlignment.Near;
					stringFormat.LineAlignment = StringAlignment.Far;
					textAlignment = textAlign;
					num2 = 11;
					continue;
				}
				break;
			}
		}
	}
}
internal class _1757 : IPresenter
{
	public delegate void ᜂ(MachinePara A_0);

	public delegate void ᜁ(string A_0);

	public delegate void ᜆ(string A_0);

	public delegate void ᜇ(string A_0);

	public delegate void ᜃ(string A_0);

	public delegate void ᜀ(string A_0);

	public delegate void ᜅ();

	public delegate void ᜄ();

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private ᜂ m_ᜀ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private ᜁ m_ᜁ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private ᜁ m_ᜂ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private ᜁ m_ᜃ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private ᜃ m_ᜄ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private ᜀ m_ᜅ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private ᜅ m_ᜆ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private ᜄ m_ᜇ;

	private ICanvas ᜈ = null;

	private Document ᜉ = null;

	private ᝂ ᜊ = null;

	private _171E ᜋ = null;

	private MachinePara ᜌ = null;

	private ᜋ ᜍ = null;

	private _1734 ᜎ;

	private double ᜏ = 100.0;

	private LitCAD.Log ᜐ = null;

	private Bitmap ᜑ = null;

	private bool _1712 = true;

	private bool _1713 = false;

	private bool _1714 = false;

	private bool _1715 = false;

	private bool _1716 = false;

	private bool m__1717 = false;

	private bool m__1718 = false;

	private bool m__1719 = false;

	private int m__171A = 0;

	private LitMath.Vector2 m__171B = default;

	private LitMath.Vector2 m__171C = default;

	private float m__171D = 1f;

	private double m__171E = 1.0;

	private double m_ᜟ = 0.0001;

	private double m_ᜠ = 10000.0;

	private Entity m_ᜡ;

	public List<Entity> ᜢ = new List<Entity>();

	public List<List<Entity>> ᜣ = new List<List<Entity>>();

	private ᜫ m_ᜤ = null;

	private _171B m_ᜥ = null;

	private LitMath.Vector2 m_ᜦ = default;

	private ᜍ m_ᜧ = new ᜍ();

	[SpecialName]
	[CompilerGenerated]
	public void _1717(ᜂ A_0)
	{
		ᜂ ᜂ3 = default;
		while (true)
		{
			if (true)
			{
			}
			ᜂ ᜂ2 = this.m_ᜀ;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					ᜂ3 = ᜂ2;
					ᜂ value = (ᜂ)Delegate.Combine(ᜂ3, A_0);
					ᜂ2 = Interlocked.CompareExchange(ref this.m_ᜀ, value, ᜂ3);
					num = 2;
					continue;
				}
				case 2:
					if ((object)ᜂ2 == ᜂ3)
					{
						num = 0;
						continue;
					}
					goto case 1;
				case 0:
					return;
				}
				break;
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void _1718(ᜂ A_0)
	{
		ᜂ ᜂ3 = default;
		while (true)
		{
			if (true)
			{
			}
			ᜂ ᜂ2 = this.m_ᜀ;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					ᜂ3 = ᜂ2;
					ᜂ value = (ᜂ)Delegate.Remove(ᜂ3, A_0);
					ᜂ2 = Interlocked.CompareExchange(ref this.m_ᜀ, value, ᜂ3);
					num = 0;
					continue;
				}
				case 0:
					if ((object)ᜂ2 == ᜂ3)
					{
						num = 1;
						continue;
					}
					goto case 2;
				case 1:
					return;
				}
				break;
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void _171B(ᜁ A_0)
	{
		ᜁ ᜁ3 = default;
		while (true)
		{
			ᜁ ᜁ2 = this.m_ᜁ;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					ᜁ3 = ᜁ2;
					ᜁ value = (ᜁ)Delegate.Combine(ᜁ3, A_0);
					ᜁ2 = Interlocked.CompareExchange(ref this.m_ᜁ, value, ᜁ3);
					num = 2;
					continue;
				}
				case 2:
					if ((object)ᜁ2 == ᜁ3)
					{
						if (true)
						{
						}
						num = 0;
						continue;
					}
					goto case 1;
				case 0:
					return;
				}
				break;
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void _1718(ᜁ A_0)
	{
		ᜁ ᜁ3 = default;
		while (true)
		{
			ᜁ ᜁ2 = this.m_ᜁ;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					ᜁ3 = ᜁ2;
					ᜁ value = (ᜁ)Delegate.Remove(ᜁ3, A_0);
					ᜁ2 = Interlocked.CompareExchange(ref this.m_ᜁ, value, ᜁ3);
					num = 0;
					continue;
				}
				case 0:
					if ((object)ᜁ2 == ᜁ3)
					{
						num = 2;
						continue;
					}
					goto case 1;
				case 2:
					if (1 == 0)
					{
					}
					return;
				}
				break;
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void _1719(ᜁ A_0)
	{
		ᜁ ᜁ3 = default;
		while (true)
		{
			ᜁ ᜁ2 = this.m_ᜂ;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					ᜁ3 = ᜁ2;
					ᜁ value = (ᜁ)Delegate.Combine(ᜁ3, A_0);
					ᜁ2 = Interlocked.CompareExchange(ref this.m_ᜂ, value, ᜁ3);
					num = 0;
					continue;
				}
				case 0:
					if (true)
					{
					}
					if ((object)ᜁ2 == ᜁ3)
					{
						num = 1;
						continue;
					}
					goto case 2;
				case 1:
					return;
				}
				break;
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void _1717(ᜁ A_0)
	{
		ᜁ ᜁ3 = default;
		while (true)
		{
			if (true)
			{
			}
			ᜁ ᜁ2 = this.m_ᜂ;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					ᜁ3 = ᜁ2;
					ᜁ value = (ᜁ)Delegate.Remove(ᜁ3, A_0);
					ᜁ2 = Interlocked.CompareExchange(ref this.m_ᜂ, value, ᜁ3);
					num = 2;
					continue;
				}
				case 2:
					if ((object)ᜁ2 == ᜁ3)
					{
						num = 0;
						continue;
					}
					goto case 1;
				case 0:
					return;
				}
				break;
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void _171A(ᜁ A_0)
	{
		ᜁ ᜁ3 = default;
		while (true)
		{
			if (true)
			{
			}
			ᜁ ᜁ2 = this.m_ᜃ;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					ᜁ3 = ᜁ2;
					ᜁ value = (ᜁ)Delegate.Combine(ᜁ3, A_0);
					ᜁ2 = Interlocked.CompareExchange(ref this.m_ᜃ, value, ᜁ3);
					num = 1;
					continue;
				}
				case 1:
					if ((object)ᜁ2 == ᜁ3)
					{
						num = 0;
						continue;
					}
					goto case 2;
				case 0:
					return;
				}
				break;
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void _171C(ᜁ A_0)
	{
		ᜁ ᜁ3 = default;
		while (true)
		{
			ᜁ ᜁ2 = this.m_ᜃ;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					ᜁ3 = ᜁ2;
					ᜁ value = (ᜁ)Delegate.Remove(ᜁ3, A_0);
					ᜁ2 = Interlocked.CompareExchange(ref this.m_ᜃ, value, ᜁ3);
					if (true)
					{
					}
					num = 2;
					continue;
				}
				case 2:
					if ((object)ᜁ2 == ᜁ3)
					{
						num = 1;
						continue;
					}
					goto case 0;
				case 1:
					return;
				}
				break;
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void _1718(ᜃ A_0)
	{
		ᜃ ᜃ3 = default;
		while (true)
		{
			if (true)
			{
			}
			ᜃ ᜃ2 = this.m_ᜄ;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					ᜃ3 = ᜃ2;
					ᜃ value = (ᜃ)Delegate.Combine(ᜃ3, A_0);
					ᜃ2 = Interlocked.CompareExchange(ref this.m_ᜄ, value, ᜃ3);
					num = 1;
					continue;
				}
				case 1:
					if ((object)ᜃ2 == ᜃ3)
					{
						num = 2;
						continue;
					}
					goto case 0;
				case 2:
					return;
				}
				break;
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void _1717(ᜃ A_0)
	{
		ᜃ ᜃ3 = default;
		while (true)
		{
			ᜃ ᜃ2 = this.m_ᜄ;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					ᜃ3 = ᜃ2;
					ᜃ value = (ᜃ)Delegate.Remove(ᜃ3, A_0);
					ᜃ2 = Interlocked.CompareExchange(ref this.m_ᜄ, value, ᜃ3);
					num = 1;
					continue;
				}
				case 1:
					if ((object)ᜃ2 == ᜃ3)
					{
						if (true)
						{
						}
						num = 0;
						continue;
					}
					goto case 2;
				case 0:
					return;
				}
				break;
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void _1717(ᜀ A_0)
	{
		if (true)
		{
		}
		ᜀ ᜀ3 = default;
		while (true)
		{
			ᜀ ᜀ2 = this.m_ᜅ;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					ᜀ3 = ᜀ2;
					ᜀ value = (ᜀ)Delegate.Combine(ᜀ3, A_0);
					ᜀ2 = Interlocked.CompareExchange(ref this.m_ᜅ, value, ᜀ3);
					num = 1;
					continue;
				}
				case 1:
					if ((object)ᜀ2 == ᜀ3)
					{
						num = 2;
						continue;
					}
					goto case 0;
				case 2:
					return;
				}
				break;
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void _1718(ᜀ A_0)
	{
		ᜀ ᜀ3 = default;
		while (true)
		{
			ᜀ ᜀ2 = this.m_ᜅ;
			if (true)
			{
			}
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					ᜀ3 = ᜀ2;
					ᜀ value = (ᜀ)Delegate.Remove(ᜀ3, A_0);
					ᜀ2 = Interlocked.CompareExchange(ref this.m_ᜅ, value, ᜀ3);
					num = 0;
					continue;
				}
				case 0:
					if ((object)ᜀ2 == ᜀ3)
					{
						num = 1;
						continue;
					}
					goto case 2;
				case 1:
					return;
				}
				break;
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void _1718(ᜅ A_0)
	{
		ᜅ ᜅ3 = default;
		while (true)
		{
			if (true)
			{
			}
			ᜅ ᜅ2 = this.m_ᜆ;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					ᜅ3 = ᜅ2;
					ᜅ value = (ᜅ)Delegate.Combine(ᜅ3, A_0);
					ᜅ2 = Interlocked.CompareExchange(ref this.m_ᜆ, value, ᜅ3);
					num = 0;
					continue;
				}
				case 0:
					if ((object)ᜅ2 == ᜅ3)
					{
						num = 2;
						continue;
					}
					goto case 1;
				case 2:
					return;
				}
				break;
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void _1717(ᜅ A_0)
	{
		ᜅ ᜅ3 = default;
		while (true)
		{
			if (true)
			{
			}
			ᜅ ᜅ2 = this.m_ᜆ;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					ᜅ3 = ᜅ2;
					ᜅ value = (ᜅ)Delegate.Remove(ᜅ3, A_0);
					ᜅ2 = Interlocked.CompareExchange(ref this.m_ᜆ, value, ᜅ3);
					num = 0;
					continue;
				}
				case 0:
					if ((object)ᜅ2 == ᜅ3)
					{
						num = 2;
						continue;
					}
					goto case 1;
				case 2:
					return;
				}
				break;
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void _1717(ᜄ A_0)
	{
		ᜄ ᜄ3 = default;
		while (true)
		{
			ᜄ ᜄ2 = this.m_ᜇ;
			int num = 2;
			while (true)
			{
				ᜄ value;
				switch (num)
				{
				case 2:
					if (1 == 0)
					{
					}
					goto IL_002d;
				case 0:
					if ((object)ᜄ2 == ᜄ3)
					{
						num = 1;
						continue;
					}
					goto IL_002d;
				case 1:
					return;
					IL_002d:
					ᜄ3 = ᜄ2;
					value = (ᜄ)Delegate.Combine(ᜄ3, A_0);
					ᜄ2 = Interlocked.CompareExchange(ref this.m_ᜇ, value, ᜄ3);
					num = 0;
					continue;
				}
				break;
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void _1718(ᜄ A_0)
	{
		if (true)
		{
		}
		ᜄ ᜄ3 = default;
		while (true)
		{
			ᜄ ᜄ2 = this.m_ᜇ;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					ᜄ3 = ᜄ2;
					ᜄ value = (ᜄ)Delegate.Remove(ᜄ3, A_0);
					ᜄ2 = Interlocked.CompareExchange(ref this.m_ᜇ, value, ᜄ3);
					num = 2;
					continue;
				}
				case 2:
					if ((object)ᜄ2 == ᜄ3)
					{
						num = 1;
						continue;
					}
					goto case 0;
				case 1:
					return;
				}
				break;
			}
		}
	}

	[SpecialName]
	internal _171E _1738()
	{
		return ᜋ;
	}

	[SpecialName]
	internal ᜋ _1734()
	{
		return ᜍ;
	}

	[SpecialName]
	public IDocument get_document()
	{
		return ᜉ;
	}

	[SpecialName]
	public Selections _1739()
	{
		return ᜉ.selections;
	}

	[SpecialName]
	public ICanvas get_canvas()
	{
		return ᜈ;
	}

	[SpecialName]
	internal bool _1735()
	{
		return ᜊ.ᜋ();
	}

	[SpecialName]
	internal bool ᜠ()
	{
		return ᜊ.ᜆ();
	}

	[SpecialName]
	private LitMath.Vector2 _1717()
	{
		return this.m__171B + this.m__171C;
	}

	[SpecialName]
	public Entity ᜤ()
	{
		return this.m_ᜡ;
	}

	[SpecialName]
	public void _1719(Entity A_0)
	{
		this.m_ᜡ = A_0;
	}

	[SpecialName]
	public bool _171C()
	{
		return _1713;
	}

	[SpecialName]
	public void _1718(bool A_0)
	{
		_1713 = A_0;
	}

	[SpecialName]
	public bool ᜫ()
	{
		return this.m__1719;
	}

	[SpecialName]
	public void _1717(bool A_0)
	{
		this.m__1719 = A_0;
	}

	[SpecialName]
	public int _171A()
	{
		return this.m__171A;
	}

	[SpecialName]
	public void _1717(int A_0)
	{
		this.m__171A = A_0;
	}

	[SpecialName]
	public bool _1733()
	{
		return this.m__1717;
	}

	[SpecialName]
	public void _1719(bool A_0)
	{
		this.m__1717 = A_0;
	}

	[SpecialName]
	public bool _1737()
	{
		return this.m__1718;
	}

	[SpecialName]
	public void _171D(bool A_0)
	{
		this.m__1718 = A_0;
	}

	[SpecialName]
	public bool _1736()
	{
		return _1716;
	}

	[SpecialName]
	public void _171B(bool A_0)
	{
		_1716 = A_0;
	}

	[SpecialName]
	public bool _1718()
	{
		return _1714;
	}

	[SpecialName]
	public void _171E(bool A_0)
	{
		_1714 = A_0;
	}

	[SpecialName]
	public bool ᜭ()
	{
		return _1715;
	}

	[SpecialName]
	public void _171C(bool A_0)
	{
		_1715 = A_0;
	}

	[SpecialName]
	public ᜫ _1719()
	{
		return this.m_ᜤ;
	}

	[SpecialName]
	public _171B ᜮ()
	{
		return this.m_ᜥ;
	}

	[SpecialName]
	public Block _171B()
	{
		Block result = ᜉ.database.blockTable[ᜉ.currentBlockName] as Block;
		if (true)
		{
		}
		return result;
	}

	public void ᜰ()
	{
		int a_ = 16;
		string startupPath = Application.StartupPath;
		ᜐ = new LitCAD.Log(startupPath, Selections.b("ṱ\u1b73ᅵ", a_));
	}

	public void _1717(string A_0, string A_1)
	{
		while (true)
		{
			bool flag = ᜐ == null;
			if (true)
			{
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 0;
						continue;
					}
					ᜐ.WriteLog(A_0, A_1);
					num = 3;
					continue;
				case 3:
					return;
				case 0:
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	public void _1717(MachinePara A_0)
	{
		bool flag2 = default;
		while (true)
		{
			bool flag = A_0 == null;
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (flag)
					{
						num = 6;
						continue;
					}
					ᜌ = A_0;
					_1717(ᜌ.MachineSizeX, ᜌ.MachineSizeY);
					num = 4;
					continue;
				case 1:
					num = 3;
					continue;
				case 2:
					ᜌ = new MachinePara();
					ᜌ.MachineSizeX = 800;
					ᜌ.MachineSizeY = 800;
					_1717(ᜌ.MachineSizeX, ᜌ.MachineSizeY);
					num = 1;
					continue;
				case 6:
					flag2 = ᜌ == null;
					num = 0;
					continue;
				case 0:
					if (flag2)
					{
						num = 2;
						continue;
					}
					goto case 1;
				case 3:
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

	public _1757(ICanvas A_0, Document A_1)
	{
		ᜈ = A_0;
		ᜉ = A_1;
		ᜈ.SetPresenter(this);
		A_1.selections.changed += ᜱ;
		ᜊ = new ᝂ(this);
		ᜊ.ᜅ(_1718);
		ᜊ.ᜇ(_1717);
		ᜋ = new _171E(this);
		ᜍ = new ᜋ(this);
		ᜍ.ᜄ().ᜆ(_1717);
		ᜍ.ᜄ().ᜅ(_1717);
		ᜎ = new _1734(this);
		this.m_ᜤ = new ᜫ(this);
		this.m_ᜥ = new _171B(this);
	}

	public List<double> _1717(int A_0, double A_1, int A_2, List<double> A_3, List<double> A_4)
	{
		switch (0)
		{
		}
		bool flag6 = default;
		int num4 = default;
		int num10 = default;
		bool flag12 = default;
		bool flag5 = default;
		double num7 = default;
		List<double> list2 = default;
		int num6 = default;
		int num5 = default;
		bool flag2 = default;
		bool flag11 = default;
		int num9 = default;
		bool flag10 = default;
		int num8 = default;
		bool flag9 = default;
		bool flag7 = default;
		bool flag8 = default;
		bool flag4 = default;
		bool flag3 = default;
		bool flag = default;
		List<double> result = default;
		while (true)
		{
			int num = A_2 + A_0;
			List<double> list = new List<double>(num);
			int num2 = 0;
			int num3 = 5;
			while (true)
			{
				int num11;
				switch (num3)
				{
				case 26:
					num11 = 0;
					goto IL_019b;
				case 10:
				case 13:
					flag6 = num4 < num - 1;
					num3 = 45;
					continue;
				case 45:
					num3 = (flag6 ? 33 : 2);
					continue;
				case 2:
					if (true)
					{
					}
					num10 = 2;
					num3 = 23;
					continue;
				case 9:
					if (flag12)
					{
						num3 = 41;
						continue;
					}
					goto case 19;
				case 33:
					num3 = ((A_1 >= A_3[num4]) ? 4 : 26);
					continue;
				case 19:
					num4++;
					num3 = 10;
					continue;
				case 11:
					list[A_2 - 1] = 1.0;
					num3 = 16;
					continue;
				case 40:
					flag5 = num7 != 0.0;
					num3 = 32;
					continue;
				case 32:
					if (flag5)
					{
						num3 = 17;
						continue;
					}
					goto case 36;
				case 15:
					list2 = new List<double>(A_2);
					num6 = 0;
					num3 = 6;
					continue;
				case 17:
					num5 = 0;
					num3 = 3;
					continue;
				case 3:
				case 12:
					flag2 = num5 < A_2;
					num3 = 1;
					continue;
				case 1:
					if (flag2)
					{
						list2[num5] = list[num5] * A_4[num5] / num7;
						num5++;
						num3 = 12;
					}
					else
					{
						num3 = 37;
					}
					continue;
				case 41:
					list[num4] = 1.0;
					num3 = 19;
					continue;
				case 23:
				case 25:
					flag11 = num10 <= A_0;
					num3 = 22;
					continue;
				case 22:
					if (flag11)
					{
						num9 = 0;
						num3 = 39;
					}
					else
					{
						num3 = 46;
					}
					continue;
				case 31:
					list[num9] = (A_1 - A_3[num9]) * list[num9] / (A_3[num9 + num10 - 1] - A_3[num9]);
					num3 = 24;
					continue;
				case 28:
					num10++;
					num3 = 25;
					continue;
				case 4:
					num3 = 44;
					continue;
				case 44:
					num11 = ((A_1 < A_3[num4 + 1]) ? 1 : 0);
					goto IL_019b;
				case 7:
				case 34:
					flag10 = num8 < A_2;
					num3 = 14;
					continue;
				case 14:
					if (!flag10)
					{
						num3 = 15;
						continue;
					}
					num7 += list[num8] * A_4[num8];
					num8++;
					num3 = 34;
					continue;
				case 39:
				case 42:
					flag9 = num9 < num - num10;
					num3 = 8;
					continue;
				case 8:
					if (!flag9)
					{
						num3 = 28;
						continue;
					}
					flag7 = list[num9] != 0.0;
					num3 = 47;
					continue;
				case 20:
					list[num9] += (A_3[num9 + num10] - A_1) * list[num9 + 1] / (A_3[num9 + num10] - A_3[num9 + 1]);
					num3 = 43;
					continue;
				case 24:
					flag8 = list[num9 + 1] != 0.0;
					num3 = 30;
					continue;
				case 30:
					if (flag8)
					{
						num3 = 20;
						continue;
					}
					goto case 43;
				case 43:
					num9++;
					num3 = 42;
					continue;
				case 16:
					num7 = 0.0;
					num8 = 0;
					num3 = 7;
					continue;
				case 37:
					num3 = 36;
					continue;
				case 47:
					if (flag7)
					{
						num3 = 31;
						continue;
					}
					goto case 24;
				case 6:
				case 18:
					flag4 = num6 < num;
					num3 = 29;
					continue;
				case 29:
					if (flag4)
					{
						list2.Add(0.0);
						num6++;
						num3 = 18;
					}
					else
					{
						num3 = 40;
					}
					continue;
				case 46:
					flag3 = A_1 >= A_3[num - 1];
					num3 = 27;
					continue;
				case 27:
					if (flag3)
					{
						num3 = 11;
						continue;
					}
					goto case 16;
				case 5:
				case 38:
					flag = num2 < num;
					num3 = 0;
					continue;
				case 0:
					if (flag)
					{
						list.Add(0.0);
						num2++;
						num3 = 38;
					}
					else
					{
						num3 = 35;
					}
					continue;
				case 35:
					num4 = 0;
					num3 = 13;
					continue;
				case 36:
					result = list2;
					num3 = 21;
					continue;
				case 21:
					{
						return result;
					}
					IL_019b:
					flag12 = (byte)num11 != 0;
					num3 = 9;
					continue;
				}
				break;
			}
		}
	}

	public void _1718(int A_0, int A_1, int A_2, List<LitMath.Vector2> A_3, List<double> A_4, List<LitMath.Vector2> A_5)
	{
		switch (0)
		{
		}
		bool flag2 = default;
		int num7 = default;
		int num6 = default;
		List<double> list2 = default;
		double num4 = default;
		bool flag4 = default;
		double num5 = default;
		bool flag3 = default;
		bool flag = default;
		while (true)
		{
			int num = A_0 + A_1;
			List<double> list = new List<double>(A_0 + A_1);
			int num2 = 0;
			int num3 = 7;
			while (true)
			{
				switch (num3)
				{
				case 4:
				case 5:
					flag2 = num7 < A_0;
					num3 = 14;
					continue;
				case 14:
					if (!flag2)
					{
						num3 = 12;
						continue;
					}
					A_5[num6] += A_3[num7] * list2[num7];
					num7++;
					num3 = 5;
					continue;
				case 11:
					list2 = _1717(A_1, num4, A_0, list, A_4);
					num7 = 0;
					num3 = 4;
					continue;
				case 2:
				case 7:
					flag4 = num2 < A_0 + A_1;
					num3 = 13;
					continue;
				case 13:
					if (!flag4)
					{
						num3 = 0;
						continue;
					}
					list.Add(num2);
					num2++;
					num3 = 2;
					continue;
				case 12:
					num4 += num5;
					num6++;
					num3 = 3;
					continue;
				case 3:
				case 8:
					if (true)
					{
					}
					flag3 = num6 < A_5.Count;
					num3 = 6;
					continue;
				case 6:
					if (!flag3)
					{
						num3 = 10;
						continue;
					}
					flag = list[num - 1] - num4 < 5E-06;
					num3 = 1;
					continue;
				case 10:
					return;
				case 1:
					if (flag)
					{
						num3 = 9;
						continue;
					}
					goto case 11;
				case 0:
					num4 = list[0];
					num5 = (list[num - 1] - num4) / (double)(A_2 - 1);
					num6 = 0;
					num3 = 8;
					continue;
				case 9:
					num4 = list[num - 1];
					num3 = 11;
					continue;
				}
				break;
			}
		}
	}

	private double _1717(double A_0, double A_1, double A_2, double A_3)
	{
		double num = Math.Abs(A_0 - A_2);
		double num2 = Math.Abs(A_1 - A_3);
		double result = Math.Sqrt(num * num + num2 * num2);
		if (true)
		{
		}
		return result;
	}

	private double _1717(double A_0, double A_1, double A_2, double A_3, double A_4, double A_5)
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
			if (true)
			{
			}
			PointF pointF = default;
			PointF pointF2 = default;
			pointF.X = (float)(A_2 - A_0);
			pointF.Y = (float)(A_3 - A_1);
			pointF2.X = (float)(A_0 - A_4);
			pointF2.Y = (float)(A_1 - A_5);
			double num = pointF.X * pointF2.Y - pointF.Y * pointF2.X;
			double num2 = pointF.X * pointF2.X + pointF.Y * pointF2.Y;
			double num3 = Math.Sqrt((pointF.X * pointF.X + pointF.Y * pointF.Y) * (pointF2.X * pointF2.X + pointF2.Y * pointF2.Y));
			int num4 = 15;
			while (true)
			{
				int num8;
				double num5;
				switch (num4)
				{
				case 15:
					if (!((double)Math.Abs(pointF.X) > 1E-06))
					{
						num4 = 4;
						continue;
					}
					goto case 16;
				case 17:
					num8 = 1;
					goto IL_01cf;
				case 2:
					num7 = 0.0 - num7;
					num4 = 10;
					continue;
				case 20:
					num8 = 0;
					goto IL_01cf;
				case 9:
					if (!flag)
					{
						num7 = 0.0;
						num4 = 8;
					}
					else
					{
						num4 = 1;
					}
					continue;
				case 12:
					num5 = 1.0;
					goto IL_0307;
				case 13:
					num4 = 14;
					continue;
				case 14:
					num8 = (((double)Math.Abs(pointF2.Y) > 1E-06) ? 1 : 0);
					goto IL_01cf;
				case 16:
					num4 = 7;
					continue;
				case 7:
					num4 = ((!((double)Math.Abs(pointF2.X) > 1E-06)) ? 13 : 17);
					continue;
				case 8:
				case 18:
					flag2 = num < 0.0;
					num4 = 6;
					continue;
				case 6:
					if (flag2)
					{
						num4 = 2;
						continue;
					}
					goto case 10;
				case 1:
					num6 = num2 / num3;
					num4 = 11;
					continue;
				case 11:
					num4 = ((!(num6 > 1.0)) ? 19 : 12);
					continue;
				case 4:
					num4 = 0;
					continue;
				case 0:
					num4 = (((double)Math.Abs(pointF.Y) > 1E-06) ? 16 : 20);
					continue;
				case 19:
					num4 = 3;
					continue;
				case 3:
					num5 = num6;
					goto IL_0307;
				case 10:
					result = num7;
					num4 = 5;
					continue;
				case 5:
					{
						return result;
					}
					IL_01cf:
					flag = (byte)num8 != 0;
					num4 = 9;
					continue;
					IL_0307:
					num6 = num5;
					num7 = Math.Acos(num6);
					num4 = 18;
					continue;
				}
				break;
			}
		}
	}

	public double _1719(double A_0, double A_1)
	{
		switch (0)
		{
		}
		bool flag8 = default;
		bool flag10 = default;
		bool flag9 = default;
		bool flag3 = default;
		bool flag6 = default;
		double result = default;
		bool flag11 = default;
		bool flag4 = default;
		bool flag5 = default;
		bool flag2 = default;
		bool flag7 = default;
		while (true)
		{
			double num = 5.0;
			double num2 = 1.0;
			bool flag = A_0 < 15.0;
			int num3 = 13;
			while (true)
			{
				switch (num3)
				{
				case 13:
					if (flag)
					{
						num3 = 25;
						continue;
					}
					flag8 = A_0 < 45.0;
					num3 = 39;
					continue;
				case 28:
					flag10 = A_1 < 80.0;
					num3 = 18;
					continue;
				case 18:
					if (flag10)
					{
						num3 = 0;
						continue;
					}
					num2 = A_1 / 4.0 * num;
					num3 = 10;
					continue;
				case 2:
					num2 = 10.0 * num;
					num3 = 20;
					continue;
				case 24:
					num2 = 10.0 * num;
					num3 = 21;
					continue;
				case 27:
					if (flag9)
					{
						num3 = 7;
						continue;
					}
					num2 = A_1 / 3.0 * num;
					num3 = 23;
					continue;
				case 36:
					num2 = 6.0 * num;
					num3 = 5;
					continue;
				case 29:
					if (!flag3)
					{
						flag9 = A_1 < 90.0;
						num3 = 27;
					}
					else
					{
						num3 = 28;
					}
					continue;
				case 26:
					flag6 = A_1 < 50.0;
					num3 = 30;
					continue;
				case 30:
					if (flag6)
					{
						num3 = 2;
						continue;
					}
					num2 = A_1 / 5.0 * num;
					num3 = 33;
					continue;
				case 7:
					num2 = 30.0 * num;
					num3 = 19;
					continue;
				case 3:
				case 12:
				case 14:
				case 35:
				case 38:
					result = num2;
					num3 = 37;
					continue;
				case 31:
					num2 = 6.0 * num;
					num3 = 9;
					continue;
				case 25:
					flag11 = A_1 < 10.0;
					num3 = 4;
					continue;
				case 4:
					if (flag11)
					{
						num3 = 1;
						continue;
					}
					flag4 = A_1 < 50.0;
					num3 = 15;
					continue;
				case 22:
					if (!flag5)
					{
						num2 = A_1 / 10.0 * num;
						num3 = 6;
					}
					else
					{
						num3 = 24;
					}
					continue;
				case 5:
				case 6:
				case 11:
				case 21:
					num3 = 3;
					continue;
				case 39:
					if (flag8)
					{
						num3 = 17;
						continue;
					}
					flag2 = A_0 < 90.0;
					num3 = 16;
					continue;
				case 8:
				case 10:
					num3 = 35;
					continue;
				case 0:
					num2 = 20.0 * num;
					num3 = 8;
					continue;
				case 9:
				case 34:
					num3 = 12;
					continue;
				case 20:
				case 33:
					num3 = 38;
					continue;
				case 17:
					flag7 = A_1 < 42.0;
					num3 = 32;
					continue;
				case 32:
					if (true)
					{
					}
					if (!flag7)
					{
						num2 = A_1 / 7.0 * num;
						num3 = 34;
					}
					else
					{
						num3 = 31;
					}
					continue;
				case 15:
					if (!flag4)
					{
						flag5 = A_1 < 100.0;
						num3 = 22;
					}
					else
					{
						num3 = 36;
					}
					continue;
				case 19:
				case 23:
					num3 = 14;
					continue;
				case 16:
					if (!flag2)
					{
						flag3 = A_0 < 135.0;
						num3 = 29;
					}
					else
					{
						num3 = 26;
					}
					continue;
				case 1:
					num2 = 3.0 * num;
					num3 = 11;
					continue;
				case 37:
					return result;
				}
				break;
			}
		}
	}

	public double _171A(double A_0, double A_1)
	{
		double result = default;
		while (true)
		{
			int num = 0;
			while (true)
			{
				double num2;
				switch (num)
				{
				case 0:
					num = ((A_1 == 0.0) ? 2 : 3);
					continue;
				case 3:
					num = 4;
					continue;
				case 4:
					num2 = A_0 / A_1;
					goto IL_005b;
				case 2:
					num2 = 0.0;
					goto IL_005b;
				case 1:
					{
						if (true)
						{
						}
						return result;
					}
					IL_005b:
					result = num2;
					num = 1;
					continue;
				}
				break;
			}
		}
	}

	public int _1717(double A_0)
	{
		return (int)(A_0 + 0.5);
	}

	private double _1717(int A_0, int A_1, double A_2, List<double> A_3, int A_4)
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
			int num = 18;
			while (true)
			{
				int num3;
				int num2;
				switch (num)
				{
				case 18:
					if (flag)
					{
						num = 14;
						continue;
					}
					flag3 = A_1 == 4;
					num = 12;
					continue;
				case 17:
					num3 = 0;
					goto IL_01e0;
				case 12:
					if (flag3)
					{
						num = 15;
						continue;
					}
					goto IL_0123;
				case 5:
					num2 = 0;
					goto IL_01bf;
				case 9:
					result = 1.0;
					num = 19;
					continue;
				case 6:
					num = 3;
					continue;
				case 3:
					num2 = ((A_2 < A_3[A_0 + 1]) ? 1 : 0);
					goto IL_01bf;
				case 11:
					num = 2;
					continue;
				case 2:
					num3 = ((A_2 == A_3[A_4]) ? 1 : 0);
					goto IL_01e0;
				case 16:
					if (!flag2)
					{
						result = 0.0;
						num = 0;
					}
					else
					{
						num = 8;
					}
					continue;
				case 13:
					if (flag4)
					{
						num = 9;
						continue;
					}
					goto IL_0123;
				case 15:
					num = 10;
					continue;
				case 10:
					num = ((A_0 == A_4) ? 11 : 17);
					continue;
				case 14:
					num = 4;
					continue;
				case 4:
					if (true)
					{
					}
					num = ((A_2 >= A_3[A_0]) ? 6 : 5);
					continue;
				case 8:
					result = 1.0;
					num = 7;
					continue;
				case 0:
				case 1:
				case 7:
				case 19:
					{
						return result;
					}
					IL_01bf:
					flag2 = (byte)num2 != 0;
					num = 16;
					continue;
					IL_0123:
					result = _171A(A_2 - A_3[A_0], A_3[A_0 + A_1 - 1] - A_3[A_0]) * _1717(A_0, A_1 - 1, A_2, A_3, A_4) + _171A(A_3[A_0 + A_1] - A_2, A_3[A_0 + A_1] - A_3[A_0 + 1]) * _1717(A_0 + 1, A_1 - 1, A_2, A_3, A_4);
					num = 1;
					continue;
					IL_01e0:
					flag4 = (byte)num3 != 0;
					num = 13;
					continue;
				}
				break;
			}
		}
	}

	public void _1717(List<OutPutG.GroupPoint> A_0, List<double> A_1, ref List<OutPutG.GroupPoint> A_2)
	{
		switch (0)
		{
		}
		int num16 = default;
		bool flag16 = default;
		bool flag10 = default;
		OutPutG.cncPoint cncPoint5 = default;
		bool flag15 = default;
		bool flag13 = default;
		bool flag4 = default;
		bool flag6 = default;
		bool flag5 = default;
		bool flag3 = default;
		bool flag18 = default;
		bool flag8 = default;
		OutPutG.cncPoint cncPoint6 = default;
		bool flag17 = default;
		bool flag12 = default;
		bool flag14 = default;
		int count2 = default;
		bool flag11 = default;
		bool flag9 = default;
		double num18 = default;
		OutPutG.cncPoint cncPoint4 = default;
		bool flag7 = default;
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
			OutPutG.cncPoint cncPoint2 = new OutPutG.cncPoint();
			OutPutG.cncPoint cncPoint3 = new OutPutG.cncPoint();
			double num8 = 0.0;
			double num9 = 0.0;
			float num10 = 1f;
			double num11 = 0.0001;
			OutPutG.GroupPoint groupPoint = new OutPutG.GroupPoint();
			int count = A_0[0].Points.Count;
			int num12 = 0;
			int num13 = 34;
			while (true)
			{
				int num15;
				double num17;
				int num14;
				switch (num13)
				{
				case 52:
					num++;
					num13 = 16;
					continue;
				case 59:
					num16 = 1;
					num = 0;
					num13 = 21;
					continue;
				case 60:
					num13 = ((!flag16) ? 33 : 19);
					continue;
				case 43:
					if (!flag10)
					{
						double x = A_0[num12].Points[num2].X;
						double y = A_0[num12].Points[num2].Y;
						num5 += _1717(num2, 4, num3, A_1, count) * A_0[num12].Points[num2].X;
						num6 += _1717(num2, 4, num3, A_1, count) * A_0[num12].Points[num2].Y;
						num2++;
						num13 = 57;
					}
					else
					{
						num13 = 69;
					}
					continue;
				case 45:
					cncPoint5.Bright = 0;
					groupPoint.Points.Add(cncPoint5);
					num13 = 30;
					continue;
				case 36:
					num15 = 0;
					goto IL_05b9;
				case 17:
					num13 = 31;
					continue;
				case 31:
					num17 = num8;
					goto IL_0441;
				case 66:
					num++;
					num13 = 20;
					continue;
				case 69:
					num13 = 24;
					continue;
				case 68:
					num13 = 6;
					continue;
				case 6:
					num14 = ((num2 < count - 1) ? 1 : 0);
					goto IL_03e3;
				case 62:
					if (flag15)
					{
						num13 = 41;
						continue;
					}
					goto case 61;
				case 4:
				case 34:
					flag13 = num12 < A_0.Count;
					num13 = 70;
					continue;
				case 70:
					if (!flag13)
					{
						num13 = 29;
						continue;
					}
					flag4 = A_0[0].Points.Count >= 4;
					num13 = 38;
					continue;
				case 29:
					if (1 == 0)
					{
					}
					return;
				case 15:
					if (flag6)
					{
						num13 = 64;
						continue;
					}
					goto case 66;
				case 20:
				case 21:
					flag5 = num < count - 1;
					num13 = 11;
					continue;
				case 11:
					if (flag5)
					{
						flag6 = _1717(A_0[num12].Points[num].X, A_0[num12].Points[num].Y, A_0[num12].Points[num + 1].X, A_0[num12].Points[num + 1].Y) > num11;
						num13 = 15;
					}
					else
					{
						num13 = 18;
					}
					continue;
				case 10:
				case 57:
					flag3 = num2 <= num;
					num13 = 32;
					continue;
				case 32:
					if (flag3)
					{
						flag10 = num2 >= count;
						num13 = 43;
					}
					else
					{
						num13 = 25;
					}
					continue;
				case 8:
				case 54:
					flag18 = num3 < A_1[num + 1];
					num13 = 65;
					continue;
				case 65:
					if (flag18)
					{
						num5 = (num6 = 0.0);
						num2 = num - 3;
						num13 = 10;
					}
					else
					{
						num13 = 52;
					}
					continue;
				case 3:
				case 28:
				case 42:
					num10 = (float)_1719(num8, num9);
					num10 /= 2f;
					num7 = (num4 - num3) / (double)num10;
					num13 = 8;
					continue;
				case 37:
					if (flag8)
					{
						num13 = 46;
						continue;
					}
					goto case 0;
				case 1:
					cncPoint6 = new OutPutG.cncPoint((float)A_0[0].Points[0].X, (float)A_0[0].Points[0].Y);
					cncPoint5 = new OutPutG.cncPoint((float)A_0[0].Points[A_0.Count - 1].X, (float)A_0[0].Points[A_0.Count - 1].Y);
					flag17 = _1717(cncPoint6.X, cncPoint6.Y, cncPoint5.X, cncPoint5.Y) > num11;
					num13 = 39;
					continue;
				case 39:
					if (flag17)
					{
						num13 = 45;
						continue;
					}
					groupPoint.Points.Add(cncPoint6);
					num13 = 13;
					continue;
				case 50:
					if (!flag12)
					{
						flag16 = num3 > num4;
						num13 = 60;
					}
					else
					{
						num13 = 47;
					}
					continue;
				case 61:
					num13 = 14;
					continue;
				case 14:
					num13 = ((num2 > num - 3) ? 58 : 36);
					continue;
				case 16:
				case 56:
					flag14 = num < count2 - 1;
					num13 = 5;
					continue;
				case 5:
					if (!flag14)
					{
						num13 = 26;
						continue;
					}
					num8 = 0.0;
					num9 = 0.0;
					num3 = A_1[num];
					num4 = A_1[num + 1];
					num2 = num - 3;
					num13 = 22;
					continue;
				case 13:
				case 30:
					num13 = 9;
					continue;
				case 33:
					num13 = ((num2 <= num - 3) ? 63 : 68);
					continue;
				case 47:
					num13 = 28;
					continue;
				case 22:
				case 40:
					flag11 = num2 <= num;
					num13 = 53;
					continue;
				case 53:
					if (flag11)
					{
						flag12 = num2 >= count;
						num13 = 50;
					}
					else
					{
						num13 = 42;
					}
					continue;
				case 26:
					flag9 = A_0[0].Points.Count > 1;
					num13 = 23;
					continue;
				case 23:
					if (flag9)
					{
						num13 = 1;
						continue;
					}
					goto case 9;
				case 19:
					num13 = 3;
					continue;
				case 41:
					num18 = _1717(A_0[num12].Points[num2].X, A_0[num12].Points[num2].Y, A_0[num12].Points[num2 - 1].X, A_0[num12].Points[num2 - 1].Y, A_0[num12].Points[num2 + 1].X, A_0[num12].Points[num2 + 1].Y);
					num18 = Math.Abs(num18);
					num13 = 51;
					continue;
				case 51:
					num13 = ((num18 > num8) ? 35 : 17);
					continue;
				case 12:
				case 48:
					num3 += num7;
					num13 = 54;
					continue;
				case 24:
				case 25:
					cncPoint4 = new OutPutG.cncPoint();
					cncPoint4.X = num5;
					cncPoint4.Y = num6;
					flag7 = flag;
					num13 = 55;
					continue;
				case 55:
					if (flag7)
					{
						num13 = 7;
						continue;
					}
					cncPoint4.Bright = 1;
					groupPoint.Points.Add(cncPoint4);
					num13 = 48;
					continue;
				case 35:
					num17 = num18;
					goto IL_0441;
				case 49:
					cncPoint2 = A_0[num12].Points[0];
					cncPoint2 = A_0[num12].Points[count - 1];
					num13 = 44;
					continue;
				case 44:
					return;
				case 64:
					num16++;
					num13 = 66;
					continue;
				case 58:
					num13 = 27;
					continue;
				case 27:
					num15 = ((num2 <= num) ? 1 : 0);
					goto IL_05b9;
				case 38:
					if (flag4)
					{
						num13 = 59;
						continue;
					}
					goto case 2;
				case 2:
					count2 = A_1.Count;
					num = 3;
					num13 = 56;
					continue;
				case 18:
					flag2 = num16 <= 2;
					num13 = 67;
					continue;
				case 67:
					num13 = (flag2 ? 49 : 2);
					continue;
				case 46:
					num9 += _1717(A_0[num12].Points[num2].X, A_0[num12].Points[num2].Y, A_0[num12].Points[num2 - 1].X, A_0[num12].Points[num2 - 1].Y);
					num13 = 0;
					continue;
				case 63:
					num14 = 0;
					goto IL_03e3;
				case 9:
					A_2.Add(groupPoint);
					num12++;
					num13 = 4;
					continue;
				case 7:
					cncPoint4.Bright = 0;
					groupPoint.Points.Add(cncPoint4);
					flag = false;
					num13 = 12;
					continue;
				case 0:
					{
						num2++;
						num13 = 40;
						continue;
					}
					IL_05b9:
					flag8 = (byte)num15 != 0;
					num13 = 37;
					continue;
					IL_03e3:
					flag15 = (byte)num14 != 0;
					num13 = 62;
					continue;
					IL_0441:
					num8 = num17;
					num13 = 61;
					continue;
				}
				break;
			}
		}
	}

	public void _1717(int A_0, int A_1, int A_2, List<LitMath.Vector2> A_3, List<double> A_4, List<LitMath.Vector2> A_5)
	{
		switch (0)
		{
		}
		bool flag2 = default;
		int num7 = default;
		int num6 = default;
		List<double> list2 = default;
		double num4 = default;
		bool flag4 = default;
		double num5 = default;
		bool flag3 = default;
		bool flag = default;
		while (true)
		{
			int num = A_0 + A_1;
			List<double> list = new List<double>(A_0 + A_1);
			int num2 = 0;
			int num3 = 9;
			while (true)
			{
				switch (num3)
				{
				case 8:
				case 11:
					flag2 = num7 < A_0;
					num3 = 1;
					continue;
				case 1:
					if (!flag2)
					{
						num3 = 0;
						continue;
					}
					A_5[num6] += A_3[num7] * list2[num7];
					num7++;
					num3 = 11;
					continue;
				case 2:
					list2 = _1717(A_1, num4, A_0, list, A_4);
					num7 = 0;
					num3 = 8;
					continue;
				case 9:
				case 14:
					flag4 = num2 < A_0 + A_1;
					num3 = 5;
					continue;
				case 5:
					if (!flag4)
					{
						num3 = 7;
						continue;
					}
					list.Add(num2);
					num2++;
					num3 = 14;
					continue;
				case 0:
					num4 += num5;
					num6++;
					num3 = 6;
					continue;
				case 6:
				case 13:
					flag3 = num6 < A_5.Count;
					num3 = 12;
					continue;
				case 12:
					if (!flag3)
					{
						num3 = 3;
						continue;
					}
					flag = list[num - 1] - num4 < 5E-06;
					num3 = 4;
					continue;
				case 3:
					if (1 == 0)
					{
					}
					return;
				case 4:
					if (flag)
					{
						num3 = 10;
						continue;
					}
					goto case 2;
				case 7:
					num4 = A_1 - 1;
					num5 = (double)(A_0 - A_1 + 1) / (double)(A_2 - 1);
					num6 = 0;
					num3 = 13;
					continue;
				case 10:
					num4 = list[num - 1];
					num3 = 2;
					continue;
				}
				break;
			}
		}
	}

	public void _1717(double A_0, double A_1, double A_2, double A_3, int A_4)
	{
		int a_ = 10;
		switch (0)
		{
		}
		Entity current = default;
		LitMath.Vector2 translation2 = default;
		double right = default;
		double left = default;
		bool flag23 = default;
		bool flag8 = default;
		double top = default;
		double bottom = default;
		LitMath.Vector2 translation = default;
		double top2 = default;
		double bottom2 = default;
		double left2 = default;
		double right2 = default;
		bool flag14 = default;
		bool flag6 = default;
		int num11 = default;
		bool flag9 = default;
		bool flag13 = default;
		bool flag25 = default;
		bool flag7 = default;
		bool flag24 = default;
		bool flag22 = default;
		int num9 = default;
		bool flag21 = default;
		int num10 = default;
		bool flag20 = default;
		bool flag18 = default;
		bool flag19 = default;
		bool flag17 = default;
		bool flag11 = default;
		bool flag16 = default;
		bool flag15 = default;
		bool flag12 = default;
		IEnumerator<Entity> enumerator = default;
		bool flag10 = default;
		bool flag5 = default;
		bool flag4 = default;
		bool flag3 = default;
		bool flag2 = default;
		while (true)
		{
			ᜬ();
			_1717(0);
			NestPath nestPath = new NestPath();
			double num = (double)ᜌ.MachineSizeY - A_1;
			nestPath.add(0.0, 0.0);
			nestPath.add(A_0, 0.0);
			nestPath.add(A_0, num);
			nestPath.add(0.0, num);
			List<NestPath> list = new List<NestPath>();
			Block block = ᜉ.database.blockTable[Selections.b("Ⅻŭᑯ\u1771ᡳ╵ࡷ᭹ύ᭽", a_)] as Block;
			double num2 = (double)ᜌ.MachineSizeX - A_0;
			double num3 = (double)ᜌ.MachineSizeY - A_1;
			double num4 = 0.0;
			double num5 = 0.0;
			double num6 = 0.0;
			double num7 = 0.0;
			bool flag = block != null;
			int num8 = 3;
			while (true)
			{
				switch (num8)
				{
				case 3:
					if (flag)
					{
						num8 = 4;
						continue;
					}
					goto IL_0f3d;
				case 5:
					try
					{
						num8 = 39;
						while (true)
						{
							int num15;
							int num13;
							int num14;
							int num17;
							int num16;
							switch (num8)
							{
							case 6:
							{
								current.Translate(translation2);
								current.SetDYP(_171A());
								current.currentDYINdex = _171A();
								int num12 = _171A();
								_1717(num12 + 1);
								num8 = 27;
								continue;
							}
							case 46:
								num7 = right - left;
								num8 = 42;
								continue;
							case 29:
								num8 = 32;
								continue;
							case 25:
								num8 = 83;
								continue;
							case 89:
								num8 = 77;
								continue;
							case 80:
								if (flag23)
								{
									num8 = 46;
									continue;
								}
								goto case 42;
							case 16:
								if (flag8)
								{
									num8 = 28;
									continue;
								}
								goto case 62;
							case 41:
								num8 = ((!(num5 > A_1)) ? 44 : 84);
								continue;
							case 67:
								num8 = 37;
								continue;
							case 37:
								num8 = ((!(num5 + top - bottom + A_3 < num3)) ? 96 : 50);
								continue;
							case 78:
								num7 = right - left;
								num8 = 25;
								continue;
							case 30:
								translation = new LitMath.Vector2(num4 - right, num5 - bottom);
								num8 = 35;
								continue;
							case 35:
								num8 = ((!(num5 + (top - bottom + A_1) > A_1)) ? 72 : 7);
								continue;
							case 5:
								top2 = current.bounding.top;
								bottom2 = current.bounding.bottom;
								left2 = current.bounding.left;
								right2 = current.bounding.right;
								translation2 = new LitMath.Vector2(num2 - right2, num3 - top2);
								num8 = 60;
								continue;
							case 60:
								num8 = ((!(num2 - right2 + left2 > A_0)) ? 26 : 23);
								continue;
							case 84:
								num8 = 90;
								continue;
							case 90:
								num15 = ((num4 - (right - left) > A_0) ? 1 : 0);
								goto IL_0aeb;
							case 28:
								num7 = right2 - left2;
								num8 = 62;
								continue;
							case 32:
								num5 = num5 + top - bottom + A_3;
								flag14 = num5 > num3;
								num8 = 11;
								continue;
							case 11:
								if (flag14)
								{
									num8 = 76;
									continue;
								}
								flag6 = num7 < right - left;
								num8 = 0;
								continue;
							case 4:
							{
								current.Translate(translation);
								current.SetDYP(_171A());
								current.currentDYINdex = _171A();
								int num12 = _171A();
								_1717(num12 + 1);
								num5 = num5 + top - bottom + A_3;
								num7 = right - left;
								num8 = 49;
								continue;
							}
							case 93:
								num11 = 1;
								num4 = num2;
								num6 = 0.0;
								flag9 = num7 < right2 - left2;
								num8 = 97;
								continue;
							case 97:
								if (flag9)
								{
									num8 = 102;
									continue;
								}
								goto case 45;
							case 24:
								num8 = 94;
								continue;
							case 94:
								num13 = ((num4 - (right - left) > A_1) ? 1 : 0);
								goto IL_0e55;
							case 65:
								if (flag13)
								{
									num8 = 87;
									continue;
								}
								goto case 88;
							case 23:
								num8 = 68;
								continue;
							case 68:
								num14 = ((num3 - (top2 - bottom2) > A_1) ? 1 : 0);
								goto IL_09ee;
							case 102:
								num7 = right2 - left2;
								num8 = 45;
								continue;
							case 27:
								flag25 = num11 == 0;
								num8 = 15;
								continue;
							case 15:
								if (flag25)
								{
									num8 = 71;
									continue;
								}
								num5 = num - (top2 - bottom2 + A_3);
								flag7 = num5 < num3;
								num8 = 19;
								continue;
							case 36:
								flag24 = num5 < A_1;
								num8 = 61;
								continue;
							case 61:
								if (!flag24)
								{
									flag23 = num7 < right - left;
									num8 = 80;
								}
								else
								{
									num8 = 2;
								}
								continue;
							case 8:
								translation = new LitMath.Vector2(num4 - right, num5 - top);
								num8 = 43;
								continue;
							case 43:
								num8 = ((!(num5 - top + bottom > A_1)) ? 20 : 24);
								continue;
							case 14:
							case 100:
								flag22 = num11 == 0;
								num8 = 1;
								continue;
							case 1:
								num8 = (flag22 ? 67 : 41);
								continue;
							case 98:
							{
								num9 = 1;
								current.Translate(translation);
								current.SetDYP(_171A());
								current.currentDYINdex = _171A();
								int num12 = _171A();
								_1717(num12 + 1);
								flag21 = num7 < right - left;
								num8 = 10;
								continue;
							}
							case 10:
								if (flag21)
								{
									num8 = 70;
									continue;
								}
								goto case 33;
							case 22:
								num10++;
								flag20 = num10 == 1;
								num8 = 3;
								continue;
							case 3:
								if (flag20)
								{
									num8 = 5;
									continue;
								}
								top = current.bounding.top;
								bottom = current.bounding.bottom;
								left = current.bounding.left;
								right = current.bounding.right;
								translation = new LitMath.Vector2(num4 - right, num5 - top);
								flag18 = num11 == 1;
								num8 = 54;
								continue;
							case 87:
								num7 = right2 - left2;
								num8 = 88;
								continue;
							case 96:
								num17 = 0;
								goto IL_0b11;
							case 12:
							case 31:
								num8 = 63;
								continue;
							case 62:
								num4 = num2;
								num8 = 91;
								continue;
							case 51:
							case 63:
								num8 = 59;
								continue;
							case 76:
								num11 = 1;
								num4 = num4 - num7 - A_2;
								num7 = 0.0;
								num5 = num3;
								flag19 = num9 == 0;
								num8 = 66;
								continue;
							case 66:
								num8 = (flag19 ? 8 : 85);
								continue;
							case 54:
								if (!flag18)
								{
									translation = new LitMath.Vector2(num4 - right, num5 - bottom);
									num8 = 100;
								}
								else
								{
									num8 = 64;
								}
								continue;
							case 48:
							case 83:
								num8 = 51;
								continue;
							case 50:
								num8 = 99;
								continue;
							case 99:
								num17 = ((num4 - (right - left) > A_0) ? 1 : 0);
								goto IL_0b11;
							case 42:
								num8 = 31;
								continue;
							case 9:
								if (flag17)
								{
									num8 = 6;
									continue;
								}
								goto case 27;
							case 75:
								num7 = right - left;
								num8 = 29;
								continue;
							case 72:
								num16 = 0;
								goto IL_0c4c;
							case 7:
								num8 = 40;
								continue;
							case 40:
								num16 = ((num4 - (right - left) > A_0) ? 1 : 0);
								goto IL_0c4c;
							case 20:
								num13 = 0;
								goto IL_0e55;
							case 34:
							case 47:
								num8 = 12;
								continue;
							case 44:
								num15 = 0;
								goto IL_0aeb;
							case 26:
								num14 = 0;
								goto IL_09ee;
							case 38:
								if (flag11)
								{
									num8 = 22;
									continue;
								}
								goto case 89;
							case 81:
								if (flag16)
								{
									num8 = 98;
									continue;
								}
								goto case 36;
							case 82:
								if (flag15)
								{
									num8 = 17;
									continue;
								}
								goto case 32;
							case 64:
								num5 -= top - bottom + A_3;
								num8 = 14;
								continue;
							case 71:
								num5 = num3 - (top2 - bottom2) - A_3;
								flag12 = num3 - right2 + left2 + A_3 > A_1;
								num8 = 18;
								continue;
							case 18:
								if (!flag12)
								{
									flag13 = num7 < right2 - left2;
									num8 = 65;
								}
								else
								{
									num8 = 93;
								}
								continue;
							case 88:
								num4 = num2;
								num8 = 53;
								continue;
							case 69:
							{
								current.Translate(translation);
								current.SetDYP(_171A());
								current.currentDYINdex = _171A();
								int num12 = _171A();
								_1717(num12 + 1);
								num5 -= top - bottom + A_3;
								num7 = right - left;
								num8 = 55;
								continue;
							}
							case 52:
							case 56:
								num8 = 101;
								continue;
							default:
								num8 = 57;
								continue;
							case 57:
								if (enumerator.MoveNext())
								{
									current = enumerator.Current;
									num9 = 0;
									flag11 = ᜉ.selections.IsObjectSelected(current.id);
									num8 = 38;
								}
								else
								{
									num8 = 73;
								}
								continue;
							case 103:
								if (flag10)
								{
									num8 = 4;
									continue;
								}
								goto case 49;
							case 70:
								num7 = right - left;
								num8 = 33;
								continue;
							case 19:
								if (!flag7)
								{
									flag8 = num7 < right2 - left2;
									num8 = 16;
								}
								else
								{
									num8 = 21;
								}
								continue;
							case 0:
								if (flag6)
								{
									num8 = 78;
									continue;
								}
								goto case 25;
							case 21:
								num11 = 0;
								num4 = num2 - num7 - A_2;
								num7 = 0.0;
								num8 = 13;
								continue;
							case 13:
							case 91:
								num8 = 52;
								continue;
							case 2:
								num11 = 0;
								num4 = num4 - num7 - A_2;
								num6 = 0.0;
								num5 = A_1;
								flag5 = num9 == 0;
								num8 = 92;
								continue;
							case 92:
								num8 = (flag5 ? 30 : 34);
								continue;
							case 17:
							{
								num9 = 1;
								current.Translate(translation);
								current.SetDYP(_171A());
								current.currentDYINdex = _171A();
								int num12 = _171A();
								_1717(num12 + 1);
								flag4 = num7 < right - left;
								num8 = 79;
								continue;
							}
							case 79:
								if (flag4)
								{
									num8 = 75;
									continue;
								}
								goto case 29;
							case 49:
								num8 = 47;
								continue;
							case 33:
								num8 = 36;
								continue;
							case 55:
								num8 = 95;
								continue;
							case 45:
								num8 = 58;
								continue;
							case 53:
							case 58:
								num8 = 56;
								continue;
							case 59:
							case 101:
								num8 = 89;
								continue;
							case 85:
							case 95:
								num8 = 48;
								continue;
							case 74:
								if (flag3)
								{
									num8 = 69;
									continue;
								}
								goto case 55;
							case 73:
								num8 = 86;
								continue;
							case 86:
								break;
								IL_0e55:
								flag3 = (byte)num13 != 0;
								num8 = 74;
								continue;
								IL_0c4c:
								flag10 = (byte)num16 != 0;
								num8 = 103;
								continue;
								IL_0aeb:
								flag16 = (byte)num15 != 0;
								num8 = 81;
								continue;
								IL_0b11:
								flag15 = (byte)num17 != 0;
								num8 = 82;
								continue;
								IL_09ee:
								flag17 = (byte)num14 != 0;
								num8 = 9;
								continue;
							}
							break;
						}
					}
					finally
					{
						num8 = 0;
						while (true)
						{
							switch (num8)
							{
							default:
								if (enumerator != null)
								{
									num8 = 1;
									continue;
								}
								break;
							case 1:
								enumerator.Dispose();
								num8 = 2;
								continue;
							case 2:
								break;
							}
							break;
						}
					}
					num8 = 2;
					continue;
				case 4:
					flag2 = ᜉ.selections.Count > 0;
					num8 = 6;
					continue;
				case 6:
					if (flag2)
					{
						num8 = 0;
						continue;
					}
					goto case 2;
				case 2:
					num8 = 1;
					continue;
				case 1:
					if (1 == 0)
					{
					}
					goto IL_0f3d;
				case 0:
					{
						num9 = 0;
						num10 = 0;
						num11 = 0;
						enumerator = block.GetEnumerator();
						num8 = 5;
						continue;
					}
					IL_0f3d:
					ᜉ.selections.Clear();
					_171A(A_0: true);
					return;
				}
				break;
			}
		}
	}

	public void _1718(double A_0, double A_1, double A_2, double A_3, int A_4)
	{
		int a_ = 6;
		switch (0)
		{
		}
		double top = default;
		double bottom = default;
		int num7 = default;
		Entity current = default;
		LitMath.Vector2 translation = default;
		bool flag14 = default;
		double left = default;
		double right = default;
		double top2 = default;
		double bottom2 = default;
		bool flag6 = default;
		bool flag15 = default;
		bool flag11 = default;
		bool flag4 = default;
		bool flag24 = default;
		int num9 = default;
		double right2 = default;
		double left2 = default;
		bool flag18 = default;
		bool flag23 = default;
		bool flag19 = default;
		bool flag22 = default;
		bool flag21 = default;
		bool flag8 = default;
		bool flag20 = default;
		bool flag17 = default;
		bool flag16 = default;
		IEnumerator<Entity> enumerator = default;
		bool flag12 = default;
		bool flag13 = default;
		bool flag5 = default;
		LitMath.Vector2 translation2 = default;
		int num8 = default;
		bool flag10 = default;
		bool flag9 = default;
		bool flag7 = default;
		bool flag3 = default;
		bool flag2 = default;
		while (true)
		{
			if (true)
			{
			}
			ᜬ();
			_1717(0);
			NestPath nestPath = new NestPath();
			double num = (double)ᜌ.MachineSizeX - A_0;
			double y = (double)ᜌ.MachineSizeY - A_1;
			nestPath.add(0.0, 0.0);
			nestPath.add(num, 0.0);
			nestPath.add(num, y);
			nestPath.add(0.0, y);
			List<NestPath> list = new List<NestPath>();
			Block block = ᜉ.database.blockTable[Selections.b("╧թ\u086b୭ᱯⅱѳ\u1775᭷ό", a_)] as Block;
			double num2 = (double)ᜌ.MachineSizeY - A_1;
			double num3 = A_0;
			double num4 = 0.0;
			double num5 = 0.0;
			bool flag = block != null;
			int num6 = 0;
			while (true)
			{
				switch (num6)
				{
				case 0:
					if (flag)
					{
						num6 = 3;
						continue;
					}
					goto case 4;
				case 1:
					try
					{
						num6 = 52;
						while (true)
						{
							int num15;
							int num12;
							int num10;
							int num14;
							int num13;
							switch (num6)
							{
							case 51:
								num6 = 44;
								continue;
							case 44:
								num15 = ((num4 - (top - bottom) > A_1) ? 1 : 0);
								goto IL_05bf;
							case 64:
							{
								num7 = 1;
								current.Translate(translation);
								current.SetDYP(_171A());
								current.currentDYINdex = _171A();
								int num11 = _171A();
								_1717(num11 + 1);
								flag14 = num5 < top - bottom;
								num6 = 93;
								continue;
							}
							case 93:
								if (flag14)
								{
									num6 = 58;
									continue;
								}
								goto case 26;
							case 62:
								num6 = 50;
								continue;
							case 50:
								num12 = ((num4 - (top - bottom) > A_1) ? 1 : 0);
								goto IL_0454;
							case 53:
								num10 = 0;
								goto IL_06df;
							case 12:
								translation = new LitMath.Vector2(num3 - left, num4 - top);
								num6 = 54;
								continue;
							case 54:
								num6 = ((!(num3 + (right - left + A_0) < num)) ? 5 : 51);
								continue;
							case 4:
								num6 = 71;
								continue;
							case 71:
								num14 = ((num4 - (top - bottom) > A_1) ? 1 : 0);
								goto IL_0d87;
							case 73:
								num6 = 48;
								continue;
							case 11:
								num4 = num2;
								num6 = 92;
								continue;
							case 0:
								num6 = 29;
								continue;
							case 29:
								num13 = ((num2 - (top2 - bottom2) > A_1) ? 1 : 0);
								goto IL_0c55;
							case 83:
								if (flag6)
								{
									num6 = 72;
									continue;
								}
								goto case 85;
							case 78:
								if (flag15)
								{
									num6 = 35;
									continue;
								}
								goto case 6;
							case 34:
								num4 = num2;
								num6 = 36;
								continue;
							case 39:
								translation = new LitMath.Vector2(num3 - left, num4 - top);
								num6 = 19;
								continue;
							case 19:
								num6 = ((num3 + right - left <= num) ? 87 : 53);
								continue;
							case 32:
								if (flag11)
								{
									num6 = 49;
									continue;
								}
								goto case 88;
							case 55:
								num6 = 27;
								continue;
							case 70:
								num6 = 98;
								continue;
							case 81:
								if (flag4)
								{
									num6 = 76;
									continue;
								}
								goto case 20;
							case 84:
							case 98:
								num6 = 15;
								continue;
							case 24:
							case 36:
								num6 = 28;
								continue;
							case 90:
								flag24 = num9 == 0;
								num6 = 43;
								continue;
							case 43:
								if (flag24)
								{
									num6 = 97;
									continue;
								}
								num3 = num - (right2 - left2 + A_2);
								flag18 = num3 < A_0;
								num6 = 60;
								continue;
							case 10:
							case 28:
								num6 = 86;
								continue;
							case 72:
							{
								num7 = 1;
								current.Translate(translation);
								current.SetDYP(_171A());
								current.currentDYINdex = _171A();
								int num11 = _171A();
								_1717(num11 + 1);
								flag23 = num5 < top - bottom;
								num6 = 69;
								continue;
							}
							case 69:
								if (flag23)
								{
									num6 = 66;
									continue;
								}
								goto case 42;
							case 31:
								if (flag19)
								{
									num6 = 89;
									continue;
								}
								goto case 11;
							case 65:
								if (flag22)
								{
									num6 = 56;
									continue;
								}
								goto case 70;
							case 25:
								num5 = top - bottom;
								num9 = 0;
								num4 = num4 - num5 - A_3;
								num5 = 0.0;
								num3 = A_0;
								flag21 = num7 == 0;
								num6 = 82;
								continue;
							case 82:
								num6 = ((!flag21) ? 57 : 12);
								continue;
							case 5:
								num15 = 0;
								goto IL_05bf;
							case 1:
								num6 = ((!(num3 > A_0)) ? 45 : 4);
								continue;
							case 14:
								if (flag8)
								{
									num6 = 67;
									continue;
								}
								goto case 34;
							case 13:
								flag20 = num3 < A_0;
								num6 = 22;
								continue;
							case 22:
								if (flag20)
								{
									num6 = 25;
									continue;
								}
								flag17 = num5 < top - bottom;
								num6 = 21;
								continue;
							case 77:
								num12 = 0;
								goto IL_0454;
							case 58:
								num5 = top - bottom;
								num6 = 26;
								continue;
							case 7:
								num9 = 1;
								num4 = num2 - num5 - A_3;
								num5 = 0.0;
								num6 = 24;
								continue;
							case 48:
							case 99:
								num6 = 3;
								continue;
							case 60:
								if (!flag18)
								{
									flag19 = num5 < top2 - bottom2;
									num6 = 31;
								}
								else
								{
									num6 = 2;
								}
								continue;
							case 26:
								num6 = 13;
								continue;
							case 21:
								if (flag17)
								{
									num6 = 61;
									continue;
								}
								goto case 73;
							case 42:
								num6 = 85;
								continue;
							case 8:
								num9 = 1;
								num4 = num4 - num5 - A_3;
								num5 = 0.0;
								num3 = num - (right - left);
								flag16 = num7 == 0;
								num6 = 96;
								continue;
							case 96:
								num6 = (flag16 ? 39 : 84);
								continue;
							case 15:
							case 27:
								num6 = 23;
								continue;
							case 45:
								num14 = 0;
								goto IL_0d87;
							case 3:
							case 23:
								num6 = 75;
								continue;
							case 9:
								num6 = 46;
								continue;
							case 46:
								num6 = ((num3 + right - left + A_0 < num) ? 62 : 77);
								continue;
							case 33:
							case 57:
								num6 = 99;
								continue;
							case 6:
								num6 = 79;
								continue;
							case 92:
							case 95:
								num6 = 10;
								continue;
							default:
								num6 = 40;
								continue;
							case 40:
								if (enumerator.MoveNext())
								{
									current = enumerator.Current;
									num7 = 0;
									flag15 = ᜉ.selections.IsObjectSelected(current.id);
									num6 = 78;
								}
								else
								{
									num6 = 30;
								}
								continue;
							case 66:
								num5 = top - bottom;
								num6 = 42;
								continue;
							case 67:
								num5 = top2 - bottom2;
								num6 = 34;
								continue;
							case 88:
								translation = new LitMath.Vector2(num3 - left, num4 - top);
								flag12 = num9 == 0;
								num6 = 41;
								continue;
							case 41:
								num6 = ((!flag12) ? 1 : 9);
								continue;
							case 89:
								num5 = top2 - bottom2;
								num6 = 11;
								continue;
							case 20:
								num6 = 33;
								continue;
							case 85:
								num3 = num3 + right - left + A_2;
								flag13 = num3 > num;
								num6 = 80;
								continue;
							case 80:
								if (flag13)
								{
									num6 = 8;
									continue;
								}
								flag5 = num5 < top - bottom;
								num6 = 37;
								continue;
							case 75:
							case 86:
								num6 = 6;
								continue;
							case 49:
								num3 -= right - left + A_2;
								num6 = 88;
								continue;
							case 38:
							{
								current.Translate(translation2);
								current.SetDYP(_171A());
								current.currentDYINdex = _171A();
								int num11 = _171A();
								_1717(num11 + 1);
								num6 = 90;
								continue;
							}
							case 18:
								top2 = current.bounding.top;
								bottom2 = current.bounding.bottom;
								left2 = current.bounding.left;
								right2 = current.bounding.right;
								translation2 = new LitMath.Vector2(A_0 - left2, num2 - top2);
								num6 = 16;
								continue;
							case 16:
								num6 = ((!(A_0 + right2 - left2 < num)) ? 47 : 0);
								continue;
							case 35:
								num8++;
								flag10 = num8 == 1;
								num6 = 17;
								continue;
							case 17:
								if (!flag10)
								{
									top = current.bounding.top;
									bottom = current.bounding.bottom;
									left = current.bounding.left;
									right = current.bounding.right;
									flag11 = num9 == 1;
									num6 = 32;
								}
								else
								{
									num6 = 18;
								}
								continue;
							case 47:
								num13 = 0;
								goto IL_0c55;
							case 61:
								num5 = top - bottom;
								num6 = 73;
								continue;
							case 2:
								num9 = 0;
								num4 = num2 - num5 - A_3;
								num5 = 0.0;
								num6 = 95;
								continue;
							case 59:
								if (flag9)
								{
									num6 = 38;
									continue;
								}
								goto case 90;
							case 56:
							{
								current.Translate(translation);
								current.SetDYP(_171A());
								current.currentDYINdex = _171A();
								int num11 = _171A();
								_1717(num11 + 1);
								num6 = 70;
								continue;
							}
							case 97:
								num3 = A_0 + right2 - left2 + A_2;
								flag7 = num3 > num;
								num6 = 63;
								continue;
							case 63:
								if (!flag7)
								{
									flag8 = num5 < top2 - bottom2;
									num6 = 14;
								}
								else
								{
									num6 = 7;
								}
								continue;
							case 37:
								if (flag5)
								{
									num6 = 68;
									continue;
								}
								goto case 55;
							case 76:
							{
								current.Translate(translation);
								current.SetDYP(_171A());
								current.currentDYINdex = _171A();
								int num11 = _171A();
								_1717(num11 + 1);
								num3 = num3 + right - left + A_2;
								num6 = 20;
								continue;
							}
							case 94:
								if (flag3)
								{
									num6 = 64;
									continue;
								}
								goto case 13;
							case 68:
								num5 = top - bottom;
								num6 = 55;
								continue;
							case 87:
								num6 = 91;
								continue;
							case 91:
								num10 = ((num4 - (top - bottom) > A_1) ? 1 : 0);
								goto IL_06df;
							case 30:
								num6 = 74;
								continue;
							case 74:
								break;
								IL_0454:
								flag6 = (byte)num12 != 0;
								num6 = 83;
								continue;
								IL_0c55:
								flag9 = (byte)num13 != 0;
								num6 = 59;
								continue;
								IL_0d87:
								flag3 = (byte)num14 != 0;
								num6 = 94;
								continue;
								IL_05bf:
								flag4 = (byte)num15 != 0;
								num6 = 81;
								continue;
								IL_06df:
								flag22 = (byte)num10 != 0;
								num6 = 65;
								continue;
							}
							break;
						}
					}
					finally
					{
						num6 = 1;
						while (true)
						{
							switch (num6)
							{
							default:
								if (enumerator != null)
								{
									num6 = 0;
									continue;
								}
								break;
							case 0:
								enumerator.Dispose();
								num6 = 2;
								continue;
							case 2:
								break;
							}
							break;
						}
					}
					num6 = 6;
					continue;
				case 3:
					flag2 = ᜉ.selections.Count > 0;
					num6 = 2;
					continue;
				case 2:
					if (flag2)
					{
						num6 = 5;
						continue;
					}
					goto case 6;
				case 6:
					num6 = 4;
					continue;
				case 5:
					num7 = 0;
					num8 = 0;
					num9 = 0;
					enumerator = block.GetEnumerator();
					num6 = 1;
					continue;
				case 4:
					ᜉ.selections.Clear();
					_171A(A_0: true);
					return;
				}
				break;
			}
		}
	}

	public void ᜟ()
	{
		int a_ = 8;
		switch (0)
		{
		}
		bool flag6 = default;
		int num4 = default;
		int index2 = default;
		IEnumerator<Entity> enumerator = default;
		bool flag7 = default;
		bool flag8 = default;
		Entity current2 = default;
		bool flag9 = default;
		int num5 = default;
		IEnumerator<Entity> enumerator2 = default;
		bool flag5 = default;
		List<List<Placement>> list2 = default;
		int num2 = default;
		bool flag4 = default;
		int num3 = default;
		int index = default;
		Entity current = default;
		bool flag2 = default;
		bool flag3 = default;
		while (true)
		{
			NestPath nestPath = new NestPath();
			double x = ᜌ.MachineSizeX;
			double y = ᜌ.MachineSizeY;
			nestPath.add(0.0, 0.0);
			nestPath.add(x, 0.0);
			nestPath.add(x, y);
			nestPath.add(0.0, y);
			List<NestPath> list = new List<NestPath>();
			Block block = ᜉ.database.blockTable[Selections.b("❩\u036b੭ᕯṱ❳ٵ\u1977\u1979\u197b", a_)] as Block;
			bool flag = block != null;
			int num = 4;
			while (true)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 4:
					if (flag)
					{
						num = 2;
						continue;
					}
					goto case 8;
				case 11:
					if (!flag6)
					{
						num4 = 0;
						index2 = 0;
						int num6 = 0;
						enumerator = block.GetEnumerator();
						num = 0;
					}
					else
					{
						num = 5;
					}
					continue;
				case 9:
					try
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (flag7)
								{
									num = 6;
									continue;
								}
								flag8 = current2 is Polyline;
								num = 7;
								continue;
							case 7:
								if (flag8)
								{
									num = 9;
									continue;
								}
								flag9 = current2 is PolySline;
								num = 10;
								continue;
							case 6:
							{
								Line line = (Line)current2;
								NestPath nestPath4 = new NestPath();
								nestPath4.add(line.startPoint.x, line.startPoint.y);
								nestPath4.add(line.endPoint.x, line.endPoint.y);
								nestPath4.bid = num5;
								nestPath4.setRotation(0.0);
								list.Add(nestPath4);
								num = 3;
								continue;
							}
							case 10:
								if (flag9)
								{
									num = 12;
									continue;
								}
								goto case 0;
							default:
								num = 11;
								continue;
							case 11:
								if (enumerator2.MoveNext())
								{
									current2 = enumerator2.Current;
									num5++;
									flag7 = current2 is Line;
									num = 1;
								}
								else
								{
									num = 8;
								}
								continue;
							case 0:
							case 3:
							case 4:
								num = 13;
								continue;
							case 9:
							{
								Polyline polyline = (Polyline)current2;
								NestPath nestPath3 = new NestPath();
								nestPath3.add(polyline.bounding.left, polyline.bounding.bottom);
								nestPath3.add(polyline.bounding.left, polyline.bounding.top);
								nestPath3.add(polyline.bounding.right, polyline.bounding.top);
								nestPath3.add(polyline.bounding.right, polyline.bounding.bottom);
								nestPath3.bid = num5;
								nestPath3.setRotation(0.0);
								list.Add(nestPath3);
								num = 4;
								continue;
							}
							case 12:
							{
								PolySline polySline = (PolySline)current2;
								NestPath nestPath2 = new NestPath();
								nestPath2.add(polySline.bounding.left, polySline.bounding.bottom);
								nestPath2.add(polySline.bounding.left, polySline.bounding.top);
								nestPath2.add(polySline.bounding.right, polySline.bounding.top);
								nestPath2.add(polySline.bounding.right, polySline.bounding.bottom);
								nestPath2.bid = num5;
								nestPath2.setRotation(0.0);
								list.Add(nestPath2);
								num = 0;
								continue;
							}
							case 8:
								num = 5;
								continue;
							case 5:
								break;
							}
							break;
						}
					}
					finally
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							default:
								if (enumerator2 != null)
								{
									num = 1;
									continue;
								}
								break;
							case 1:
								enumerator2.Dispose();
								num = 0;
								continue;
							case 0:
								break;
							}
							break;
						}
					}
					num = 8;
					continue;
				case 5:
					num = 6;
					continue;
				case 6:
					return;
				case 3:
					return;
				case 8:
					flag5 = list.Count < 1;
					num = 1;
					continue;
				case 1:
					if (!flag5)
					{
						Config config = new Config();
						Console.WriteLine(Selections.b("⥩\u036bmᙯ\u1b71፳\u0375\u0a77፹ቻ\u197dꁿ첁\ue183\uf585ﲇ", a_));
						Nest nest = new Nest(nestPath, list, config, 2);
						list2 = nest.startNest();
						flag6 = list2.Count < 1;
						num = 11;
					}
					else
					{
						num = 7;
					}
					continue;
				case 2:
					num5 = 0;
					enumerator2 = block.GetEnumerator();
					num = 9;
					continue;
				case 0:
					try
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 3:
							case 12:
								num2++;
								num = 14;
								continue;
							case 0:
								if (flag4)
								{
									num = 1;
									continue;
								}
								num3++;
								num = 10;
								continue;
							case 4:
							{
								LitMath.Vector2 translation = new LitMath.Vector2(list2[index2][index].translate.x, list2[0][index].translate.y);
								current.Translate(translation);
								num4++;
								num = 9;
								continue;
							}
							case 1:
								index2 = num2;
								index = num3;
								num = 12;
								continue;
							case 14:
							case 15:
								flag2 = num2 < list2.Count;
								num = 6;
								continue;
							case 6:
								if (flag2)
								{
									num3 = 0;
									num = 7;
								}
								else
								{
									num = 4;
								}
								continue;
							case 7:
							case 10:
								flag3 = num3 < list2[num2].Count;
								num = 8;
								continue;
							case 8:
								if (flag3)
								{
									flag4 = list2[num2][num3].bid - 1 == num4;
									num = 0;
								}
								else
								{
									num = 3;
								}
								continue;
							default:
								num = 5;
								continue;
							case 5:
								if (enumerator.MoveNext())
								{
									current = enumerator.Current;
									index = 0;
									num2 = 0;
									num = 15;
								}
								else
								{
									num = 11;
								}
								continue;
							case 11:
								num = 13;
								continue;
							case 13:
								break;
							}
							break;
						}
					}
					finally
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								if (enumerator != null)
								{
									num = 1;
									continue;
								}
								break;
							case 1:
								enumerator.Dispose();
								num = 2;
								continue;
							case 2:
								break;
							}
							break;
						}
					}
					ᜉ.selections.Clear();
					_171A(A_0: true);
					num = 3;
					continue;
				case 7:
					num = 10;
					continue;
				case 10:
					return;
				}
				break;
			}
		}
	}

	public static double _1717(IntPoint A_0, IntPoint A_1)
	{
		double result = A_0.X * A_1.Y - A_1.X * A_0.Y;
		if (true)
		{
		}
		return result;
	}

	public static bool _1717(IntPoint A_0, List<IntPoint> A_1)
	{
		switch (0)
		{
		}
		bool result = default;
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			double num = 0.0;
			double num2 = 0.0;
			int count = A_1.Count;
			int num3 = 0;
			int num4 = 4;
			while (true)
			{
				int num5;
				switch (num4)
				{
				case 10:
					if (1 == 0)
					{
					}
					goto case 4;
				case 8:
					result = false;
					num4 = 1;
					continue;
				case 3:
					num4 = 2;
					continue;
				case 2:
					num5 = ((num3 > 0) ? 1 : 0);
					goto IL_018f;
				case 6:
					result = true;
					num4 = 11;
					continue;
				case 5:
					num4 = ((!(num * num2 < 0.0)) ? 9 : 3);
					continue;
				case 4:
					flag2 = num3 < count;
					num4 = 7;
					continue;
				case 7:
					if (flag2)
					{
						IntPoint intPoint = A_1[num3];
						IntPoint intPoint2 = A_1[(num3 + 1) % count];
						IntPoint a_ = new IntPoint(A_0.X - intPoint.X, A_0.Y - intPoint.Y, 0L);
						IntPoint a_2 = new IntPoint(intPoint2.X - intPoint.X, intPoint2.Y - intPoint.Y, 0L);
						num = _1717(a_, a_2);
						num2 = num;
						num4 = 5;
					}
					else
					{
						num4 = 6;
					}
					continue;
				case 0:
					if (!flag)
					{
						num3++;
						num4 = 10;
					}
					else
					{
						num4 = 8;
					}
					continue;
				case 9:
					num5 = 0;
					goto IL_018f;
				case 1:
				case 11:
					{
						return result;
					}
					IL_018f:
					flag = (byte)num5 != 0;
					num4 = 0;
					continue;
				}
				break;
			}
		}
	}

	public bool _1718(IntPoint A_0, List<IntPoint> A_1)
	{
		switch (0)
		{
		}
		double num5 = default;
		IntPoint intPoint2 = default;
		bool flag4 = default;
		bool result = default;
		bool flag6 = default;
		bool flag5 = default;
		bool flag2 = default;
		bool flag3 = default;
		bool flag = default;
		while (true)
		{
			int num = 0;
			int count = A_1.Count;
			IntPoint intPoint = A_1[0];
			int num2 = 1;
			int num3 = 14;
			while (true)
			{
				int num4;
				int num6;
				switch (num3)
				{
				case 17:
					num++;
					num3 = 8;
					continue;
				case 10:
					num5 = (A_0.Y - intPoint.Y) * (intPoint2.X - intPoint.X) / (intPoint2.Y - intPoint.Y) + intPoint.X;
					num3 = 18;
					continue;
				case 18:
					num3 = (((double)Math.Abs(intPoint.X - intPoint2.X) < 0.0001) ? 11 : 21);
					continue;
				case 1:
					flag4 = (double)Math.Abs(intPoint.Y - intPoint2.Y) > 0.01;
					num3 = 26;
					continue;
				case 26:
					if (flag4)
					{
						num3 = 10;
						continue;
					}
					goto case 22;
				case 21:
					num3 = 13;
					continue;
				case 13:
					num4 = (((double)A_0.X <= num5) ? 1 : 0);
					goto IL_0257;
				case 8:
					num3 = 22;
					continue;
				case 25:
					result = false;
					num3 = 24;
					continue;
				case 11:
					num4 = 1;
					goto IL_0257;
				case 0:
					flag6 = A_0.X <= Math.Max(intPoint.X, intPoint2.X);
					num3 = 3;
					continue;
				case 3:
					if (flag6)
					{
						num3 = 1;
						continue;
					}
					goto case 22;
				case 22:
					intPoint = intPoint2;
					num3 = 15;
					continue;
				case 15:
					if (1 == 0)
					{
					}
					goto IL_031e;
				case 4:
					flag5 = num % 2 == 0;
					num3 = 6;
					continue;
				case 6:
					if (flag5)
					{
						num3 = 25;
						continue;
					}
					result = true;
					num3 = 7;
					continue;
				case 23:
					if (flag2)
					{
						num3 = 17;
						continue;
					}
					goto case 8;
				case 19:
					num3 = 20;
					continue;
				case 20:
					num6 = ((A_0.Y <= Math.Max(intPoint.Y, intPoint2.Y)) ? 1 : 0);
					goto IL_02f8;
				case 16:
					num3 = ((A_0.Y <= Math.Min(intPoint.Y, intPoint2.Y)) ? 12 : 19);
					continue;
				case 12:
					num6 = 0;
					goto IL_02f8;
				case 9:
					if (flag3)
					{
						num3 = 0;
						continue;
					}
					goto IL_031e;
				case 5:
				case 14:
					flag = num2 <= count;
					num3 = 2;
					continue;
				case 2:
					if (flag)
					{
						intPoint2 = A_1[num2 % count];
						num3 = 16;
					}
					else
					{
						num3 = 4;
					}
					continue;
				case 7:
				case 24:
					{
						return result;
					}
					IL_0257:
					flag2 = (byte)num4 != 0;
					num3 = 23;
					continue;
					IL_02f8:
					flag3 = (byte)num6 != 0;
					num3 = 9;
					continue;
					IL_031e:
					num2++;
					num3 = 5;
					continue;
				}
				break;
			}
		}
	}

	public int _1717(List<IntPoint> A_0, List<IntPoint> A_1)
	{
		switch (0)
		{
		}
		bool flag2 = default;
		bool flag = default;
		int result = default;
		while (true)
		{
			int num = 0;
			int num2 = A_1.size();
			int num3 = A_0.size();
			int num4 = 0;
			int num5 = 1;
			while (true)
			{
				switch (num5)
				{
				case 1:
				case 6:
					flag2 = num4 < num3;
					num5 = 0;
					continue;
				case 0:
				{
					if (!flag2)
					{
						num5 = 2;
						continue;
					}
					IntPoint a_ = A_0[num4];
					bool flag3 = _1717(a_, A_1);
					flag = flag3;
					if (true)
					{
					}
					num5 = 5;
					continue;
				}
				case 5:
					if (!flag)
					{
						result = 0;
						num5 = 7;
					}
					else
					{
						num5 = 4;
					}
					continue;
				case 2:
					result = 1;
					num5 = 3;
					continue;
				case 4:
					num5 = 8;
					continue;
				case 8:
					num4++;
					num5 = 6;
					continue;
				case 3:
				case 7:
					return result;
				}
				break;
			}
		}
	}

	public void _1717(WorkData A_0)
	{
		int a_ = 4;
		switch (0)
		{
		}
		int num4 = default;
		bool flag3 = default;
		Polyline polyline = default;
		int num3 = default;
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			Block block = ᜉ.database.blockTable[Selections.b("⭥ݧ\u0e69५ɭ⍯ɱᕳᕵᵷ", a_)] as Block;
			List<Entity> list = new List<Entity>();
			int num = 0;
			int num2 = 8;
			while (true)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					num4 = 0;
					num2 = 7;
					continue;
				case 1:
				case 8:
					flag3 = num < A_0.pageVectorNOW.Count;
					num2 = 9;
					continue;
				case 9:
					if (!flag3)
					{
						num2 = 0;
						continue;
					}
					polyline = new Polyline();
					num3 = 0;
					num2 = 10;
					continue;
				case 7:
				case 11:
					flag2 = num4 < list.Count;
					num2 = 6;
					continue;
				case 6:
					if (!flag2)
					{
						num2 = 2;
						continue;
					}
					block.AppendEntity(list[num4]);
					num4++;
					num2 = 11;
					continue;
				case 2:
					return;
				case 5:
					list.Add(polyline);
					num++;
					num2 = 1;
					continue;
				case 3:
				case 10:
					flag = num3 < A_0.pageVectorNOW[num].Points.Count;
					num2 = 4;
					continue;
				case 4:
					if (flag)
					{
						polyline.AddVertexAt(point: new LitMath.Vector2(A_0.pageVectorNOW[num].Points[num3].X, A_0.pageVectorNOW[num].Points[num3].Y), index: polyline.NumberOfVertices);
						num3++;
						num2 = 3;
					}
					else
					{
						num2 = 5;
					}
					continue;
				}
				break;
			}
		}
	}

	public void _1717(double A_0, double A_1, double A_2, int A_3, int A_4, int A_5)
	{
		int a_ = 1;
		switch (0)
		{
		}
		int num81 = default;
		IEnumerator<Entity> enumerator2 = default;
		bool flag196 = default;
		bool flag195 = default;
		bool flag158 = default;
		int num42 = default;
		Line line11 = default;
		List<IntPoint> list17 = default;
		List<IntPoint> list29 = default;
		List<OutPutG.GroupPoint> list30 = default;
		OutPutG.GroupPoint groupPoint2 = default;
		int num62 = default;
		bool flag28 = default;
		bool flag16 = default;
		Line line4 = default;
		bool flag79 = default;
		List<List<IntPoint>> list21 = default;
		int num31 = default;
		bool flag111 = default;
		int num65 = default;
		List<OutPutG.GroupPoint> A_7 = default;
		int num28 = default;
		bool flag112 = default;
		bool flag73 = default;
		bool flag41 = default;
		List<CombinateData> list14 = default;
		int num26 = default;
		bool flag23 = default;
		Line line3 = default;
		int num4 = default;
		bool flag190 = default;
		int num70 = default;
		bool flag85 = default;
		bool flag179 = default;
		int num5 = default;
		bool flag92 = default;
		List<int> list25 = default;
		int num48 = default;
		int num45 = default;
		Line line = default;
		bool flag84 = default;
		bool flag150 = default;
		int num59 = default;
		List<OutPutG.GroupPoint> A_9 = default;
		int num53 = default;
		bool flag89 = default;
		Line line8 = default;
		int num64 = default;
		int num18 = default;
		bool flag133 = default;
		bool flag121 = default;
		int num32 = default;
		int num69 = default;
		LitMath.Vector2 vector13 = default;
		bool flag33 = default;
		bool flag105 = default;
		int num40 = default;
		LitMath.Vector2 vector8 = default;
		bool flag42 = default;
		bool flag90 = default;
		bool flag91 = default;
		int num49 = default;
		int num44 = default;
		Line line9 = default;
		int num20 = default;
		Line line7 = default;
		CombinateType combinateType = default;
		int num43 = default;
		bool flag69 = default;
		List<OutPutG.GroupPoint> A_6 = default;
		int num17 = default;
		bool flag70 = default;
		int num8 = default;
		bool flag45 = default;
		int num41 = default;
		LitMath.Vector2 vector10 = default;
		bool flag46 = default;
		bool flag39 = default;
		bool flag31 = default;
		bool flag20 = default;
		bool flag21 = default;
		int num23 = default;
		int num24 = default;
		List<IntPoint> list15 = default;
		int num16 = default;
		List<IntPoint> list11 = default;
		int num7 = default;
		int index = default;
		Line line2 = default;
		LitMath.Vector2 vector = default;
		bool flag182 = default;
		bool flag193 = default;
		int num3 = default;
		int num47 = default;
		LitMath.Vector2 vector16 = default;
		bool flag7 = default;
		bool flag192 = default;
		int num2 = default;
		int num51 = default;
		LitMath.Vector2 vector6 = default;
		bool flag2 = default;
		bool flag189 = default;
		int num22 = default;
		bool flag138 = default;
		int num27 = default;
		bool flag183 = default;
		int num57 = default;
		Line line10 = default;
		bool flag184 = default;
		bool flag178 = default;
		List<OutPutG.GroupPoint> list33 = default;
		OutPutG.GroupPoint groupPoint3 = default;
		PolySline polySline = default;
		bool flag174 = default;
		List<List<IntPoint>> list12 = default;
		List<IntPoint> list16 = default;
		Line line6 = default;
		int num10 = default;
		bool flag168 = default;
		int num60 = default;
		bool flag164 = default;
		int num74 = default;
		List<IntPoint> list28 = default;
		int num56 = default;
		bool flag123 = default;
		bool flag162 = default;
		bool flag149 = default;
		List<boundF> list22 = default;
		bool flag155 = default;
		Line line12 = default;
		List<List<IntPoint>> list27 = default;
		List<IntPoint> list9 = default;
		List<IntPoint> list31 = default;
		bool flag146 = default;
		bool flag147 = default;
		bool flag145 = default;
		bool flag141 = default;
		Polyline polyline = default;
		bool flag100 = default;
		int num21 = default;
		List<PointF> list18 = default;
		List<PointF> list10 = default;
		int num46 = default;
		List<IntPoint> list26 = default;
		bool flag136 = default;
		bool flag131 = default;
		int num66 = default;
		int num58 = default;
		LitMath.Vector2 vector12 = default;
		bool flag132 = default;
		bool flag104 = default;
		bool flag125 = default;
		bool flag120 = default;
		int num68 = default;
		List<LitMath.Vector2> sPlineVector = default;
		int num67 = default;
		bool flag116 = default;
		bool flag109 = default;
		bool flag102 = default;
		bool flag36 = default;
		bool flag96 = default;
		bool flag94 = default;
		Line line5 = default;
		int num52 = default;
		LitMath.Vector2 vector11 = default;
		bool flag88 = default;
		int num55 = default;
		bool flag35 = default;
		bool flag80 = default;
		bool flag81 = default;
		bool flag66 = default;
		bool flag67 = default;
		Entity current = default;
		bool flag63 = default;
		bool flag59 = default;
		int num25 = default;
		bool flag43 = default;
		bool flag51 = default;
		bool flag52 = default;
		bool flag26 = default;
		LitMath.Vector2 current2 = default;
		double num11 = default;
		double num14 = default;
		double num12 = default;
		List<LitMath.Vector2>.Enumerator enumerator = default;
		double num13 = default;
		boundF boundF2 = default;
		int num15 = default;
		bool flag34 = default;
		bool flag25 = default;
		List<IntPoint> list19 = default;
		int num39 = default;
		bool flag18 = default;
		bool flag19 = default;
		LitMath.Vector2 vector4 = default;
		bool flag12 = default;
		bool flag13 = default;
		bool flag9 = default;
		bool flag5 = default;
		bool flag4 = default;
		bool flag98 = default;
		int num72 = default;
		bool flag194 = default;
		bool flag74 = default;
		LitMath.Vector2 vector5 = default;
		bool flag191 = default;
		bool flag87 = default;
		OutPutG.GroupPoint groupPoint4 = default;
		bool flag188 = default;
		int num29 = default;
		bool flag187 = default;
		bool flag186 = default;
		bool flag177 = default;
		Clipper clipper3 = default;
		bool flag181 = default;
		bool flag180 = default;
		bool flag173 = default;
		bool flag176 = default;
		LitMath.Vector2 vector2 = default;
		bool flag47 = default;
		bool flag175 = default;
		bool flag106 = default;
		List<int> list24 = default;
		bool flag172 = default;
		bool flag171 = default;
		bool flag11 = default;
		bool flag170 = default;
		bool flag169 = default;
		bool flag167 = default;
		Clipper clipper4 = default;
		bool flag165 = default;
		bool flag163 = default;
		int num19 = default;
		bool flag127 = default;
		int num71 = default;
		bool flag8 = default;
		bool flag99 = default;
		bool flag161 = default;
		List<List<IntPoint>> list20 = default;
		bool flag160 = default;
		bool flag159 = default;
		int num9 = default;
		List<IntPoint> list13 = default;
		bool flag157 = default;
		bool flag156 = default;
		bool flag154 = default;
		bool flag77 = default;
		bool flag153 = default;
		OutPutG.GroupPoint groupPoint = default;
		List<OutPutG.GroupPoint> list23 = default;
		List<OutPutG.GroupPoint> list34 = default;
		Clipper clipper2 = default;
		bool flag151 = default;
		bool flag108 = default;
		bool flag68 = default;
		bool flag148 = default;
		bool flag119 = default;
		bool flag30 = default;
		int num30 = default;
		bool flag101 = default;
		bool flag129 = default;
		int num34 = default;
		bool flag144 = default;
		bool flag17 = default;
		bool flag143 = default;
		bool flag103 = default;
		int count2 = default;
		bool flag142 = default;
		bool flag140 = default;
		bool flag114 = default;
		bool flag139 = default;
		bool flag82 = default;
		bool flag137 = default;
		bool flag135 = default;
		bool flag134 = default;
		bool flag130 = default;
		bool flag128 = default;
		bool flag126 = default;
		bool flag124 = default;
		bool flag122 = default;
		bool flag118 = default;
		bool flag117 = default;
		bool flag115 = default;
		LitMath.Vector2 vector7 = default;
		bool flag113 = default;
		bool flag110 = default;
		bool flag107 = default;
		bool flag97 = default;
		bool flag95 = default;
		bool flag93 = default;
		bool flag86 = default;
		bool flag83 = default;
		bool flag78 = default;
		bool flag76 = default;
		bool flag75 = default;
		bool flag72 = default;
		bool flag71 = default;
		bool flag65 = default;
		bool flag64 = default;
		bool flag62 = default;
		bool flag61 = default;
		bool flag60 = default;
		bool flag48 = default;
		bool flag58 = default;
		bool flag57 = default;
		List<OutPutG.GroupPoint> A_8 = default;
		int count = default;
		bool flag56 = default;
		bool flag55 = default;
		bool flag54 = default;
		bool flag49 = default;
		bool flag53 = default;
		bool flag50 = default;
		bool flag44 = default;
		bool flag40 = default;
		bool flag38 = default;
		Clipper clipper = default;
		bool flag3 = default;
		bool flag32 = default;
		bool flag29 = default;
		bool flag27 = default;
		bool flag24 = default;
		bool flag22 = default;
		bool flag15 = default;
		bool flag14 = default;
		bool flag10 = default;
		bool flag6 = default;
		while (true)
		{
			Block block = ᜉ.database.blockTable[Selections.b("\u2e62\u0a64\u0366౨ݪ㹬Ὦၰ\u1072\u1074", a_)] as Block;
			List<Entity> list = new List<Entity>();
			List<List<IntPoint>> list2 = new List<List<IntPoint>>();
			List<List<IntPoint>> list3 = new List<List<IntPoint>>();
			List<List<IntPoint>> list4 = new List<List<IntPoint>>();
			List<IntPoint> list5 = new List<IntPoint>();
			List<List<IntPoint>> list6 = new List<List<IntPoint>>();
			List<List<IntPoint>> list7 = new List<List<IntPoint>>();
			List<List<IntPoint>> list8 = new List<List<IntPoint>>();
			bool flag = block != null;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						num = 2;
						continue;
					}
					goto case 3;
				case 3:
					num81 = 0;
					num = 7;
					continue;
				case 5:
					enumerator2 = block.GetEnumerator();
					num = 8;
					continue;
				case 2:
					flag196 = ᜉ.selections.Count > 0;
					num = 1;
					continue;
				case 1:
					if (flag196)
					{
						num = 5;
						continue;
					}
					goto case 9;
				case 9:
					num = 3;
					continue;
				case 4:
				case 7:
					flag195 = num81 < list.Count;
					num = 10;
					continue;
				case 10:
					if (flag195)
					{
						if (true)
						{
						}
						block.AppendEntity(list[num81]);
						num81++;
						num = 4;
					}
					else
					{
						num = 6;
					}
					continue;
				case 6:
					return;
				case 8:
					try
					{
						num = 302;
						while (true)
						{
							int num33;
							int num54;
							int num50;
							int num61;
							switch (num)
							{
							case 178:
								num33 = 1;
								goto IL_4b5e;
							case 505:
								flag158 = A_5 == 1;
								num = 282;
								continue;
							case 282:
								if (flag158)
								{
									num = 67;
									continue;
								}
								goto case 466;
							case 144:
								num42 = 0;
								num = 318;
								continue;
							case 278:
								line11._IsTCFlag = 1;
								num = 569;
								continue;
							case 474:
							case 663:
								list17 = new List<IntPoint>();
								list29 = new List<IntPoint>();
								list30 = new List<OutPutG.GroupPoint>();
								groupPoint2 = new OutPutG.GroupPoint();
								num62 = 0;
								num = 447;
								continue;
							case 313:
							case 430:
								flag28 = A_3 == 1;
								num = 354;
								continue;
							case 354:
								if (flag28)
								{
									num = 319;
									continue;
								}
								goto case 12;
							case 503:
								if (flag16)
								{
									num = 571;
									continue;
								}
								line4._IsTCFlag = 5;
								num = 429;
								continue;
							case 85:
								num = 511;
								continue;
							case 681:
								if (flag79)
								{
									num = 599;
									continue;
								}
								list21.Add(list2[num31]);
								num = 245;
								continue;
							case 50:
							case 272:
								flag111 = num65 < A_7[num28].Points.Count;
								num = 336;
								continue;
							case 336:
								if (!flag111)
								{
									num = 388;
									continue;
								}
								flag112 = num65 < A_7[num28].Points.Count;
								num = 368;
								continue;
							case 529:
							case 668:
								flag73 = A_3 == 1;
								num = 183;
								continue;
							case 183:
								if (flag73)
								{
									num = 222;
									continue;
								}
								goto case 18;
							case 206:
								flag41 = list14[num42].mColor == System.Drawing.Color.FromArgb(255, 0, 255, 255);
								num = 54;
								continue;
							case 54:
								num = ((!flag41) ? 453 : 79);
								continue;
							case 316:
								num26 = 1;
								num = 5;
								continue;
							case 630:
								if (flag23)
								{
									num = 157;
									continue;
								}
								line3._IsTCFlag = 4;
								num = 106;
								continue;
							case 404:
								num54 = 0;
								goto IL_37c4;
							case 93:
								num4++;
								num = 96;
								continue;
							case 276:
							case 337:
								flag190 = num70 < list14[num42]._vertices.Count;
								num = 371;
								continue;
							case 371:
								if (!flag190)
								{
									num = 307;
									continue;
								}
								flag85 = list14[num42].mColor == System.Drawing.Color.FromArgb(255, 255, 0, 255);
								num = 623;
								continue;
							case 425:
							case 493:
								flag179 = num5 < list14[num42]._vertices.Count;
								num = 53;
								continue;
							case 53:
								if (!flag179)
								{
									num = 188;
									continue;
								}
								flag92 = A_4 == 1;
								num = 643;
								continue;
							case 613:
								num = 392;
								continue;
							case 292:
								num = 329;
								continue;
							case 482:
								list25.Add(1);
								num = 161;
								continue;
							case 156:
								num48 = 0;
								num45 = 0;
								num = 243;
								continue;
							case 143:
								line.color = LitCAD.Colors.Color.FromRGB(200, 200, 200);
								num = 285;
								continue;
							case 297:
								if (flag84)
								{
									num = 464;
									continue;
								}
								goto case 675;
							case 462:
							case 627:
								flag150 = num59 < A_9[num53].Points.Count;
								num = 119;
								continue;
							case 119:
								if (!flag150)
								{
									num = 64;
									continue;
								}
								flag89 = num59 < A_9[num53].Points.Count;
								num = 198;
								continue;
							case 433:
								list.Add(line8);
								num64++;
								num = 636;
								continue;
							case 379:
								num = 492;
								continue;
							case 492:
								num33 = -1;
								goto IL_4b5e;
							case 574:
								num18++;
								num = 300;
								continue;
							case 283:
								list8.Clear();
								list29.Clear();
								num65 = 0;
								num = 50;
								continue;
							case 233:
								flag133 = A_4 == 1;
								num = 122;
								continue;
							case 122:
								if (flag133)
								{
									num = 237;
									continue;
								}
								goto case 293;
							case 355:
							case 478:
								flag121 = num32 < list3[num69].Count;
								num = 543;
								continue;
							case 543:
								if (!flag121)
								{
									num = 242;
									continue;
								}
								vector13 = new LitMath.Vector2((double)list3[num69][num32].X / ᜏ, (double)list3[num69][num32].Y / ᜏ);
								_1717(vector13.x.ToString(), vector13.y.ToString());
								flag33 = num32 == 0;
								num = 403;
								continue;
							case 128:
							case 607:
								flag105 = num40 < list3[num64].Count;
								num = 546;
								continue;
							case 546:
								if (!flag105)
								{
									num = 433;
									continue;
								}
								vector8 = new LitMath.Vector2((double)list3[num64][num40].X / ᜏ, (double)list3[num64][num40].Y / ᜏ);
								_1717(vector8.x.ToString(), vector8.y.ToString());
								flag42 = num40 == 0;
								num = 281;
								continue;
							case 655:
								if (flag90)
								{
									num = 411;
									continue;
								}
								flag91 = num49 == 1;
								num = 362;
								continue;
							case 602:
								num44++;
								num = 121;
								continue;
							case 428:
								line9.endPoint = vector13;
								num = 90;
								continue;
							case 373:
								list.Add(line4);
								num20++;
								num = 320;
								continue;
							case 41:
							case 419:
								line7.DYIndex = combinateType.DYIndex;
								num43 = 0;
								num = 383;
								continue;
							case 102:
							case 300:
								flag69 = num18 < A_6[num17].Points.Count;
								num = 182;
								continue;
							case 182:
								if (!flag69)
								{
									num = 423;
									continue;
								}
								flag70 = num18 < A_6[num17].Points.Count;
								num = 534;
								continue;
							case 367:
								line11.color = LitCAD.Colors.Color.FromRGB(byte.MaxValue, 102, 0);
								num = 552;
								continue;
							case 619:
								num8 = 0;
								num = 292;
								continue;
							case 383:
							case 562:
								flag45 = num43 < list3[num41].Count;
								num = 575;
								continue;
							case 575:
								if (!flag45)
								{
									num = 324;
									continue;
								}
								vector10 = new LitMath.Vector2((double)list3[num41][num43].X / ᜏ, (double)list3[num41][num43].Y / ᜏ);
								_1717(vector10.x.ToString(), vector10.y.ToString());
								flag46 = num43 == 0;
								num = 269;
								continue;
							case 339:
								if (flag39)
								{
									num = 485;
									continue;
								}
								goto case 347;
							case 49:
								if (flag31)
								{
									num = 94;
									continue;
								}
								line7._IsTCFlag = 4;
								num = 419;
								continue;
							case 644:
								if (flag20)
								{
									num = 327;
									continue;
								}
								flag21 = num23 * num24 < 0;
								num = 568;
								continue;
							case 597:
							{
								LitMath.Vector2 vector3 = new LitMath.Vector2(A_6[num17].Points[num18].X, A_6[num17].Points[num18].Y);
								IntPoint item = new IntPoint((long)Math.Round(A_6[num17].Points[num18].X * ᜏ), (long)Math.Round(A_6[num17].Points[num18].Y * ᜏ), 0L);
								list15.Add(item);
								_1717(item.X.ToString(), item.Y.ToString());
								num = 574;
								continue;
							}
							case 152:
								num16++;
								num = 469;
								continue;
							case 177:
								list6.Add(list11);
								_1717(Selections.b("\u0e62≤㝦㩨Ѫᡬᵮተᙲ╴ㅶ䩸⑺\u187cᅾ\ue580", a_), Selections.b("啢卤兦彨嵪", a_));
								num7++;
								num = 273;
								continue;
							case 507:
								index = num4;
								num = 677;
								continue;
							case 274:
								line2.endPoint = vector;
								num = 664;
								continue;
							case 517:
								if (flag182)
								{
									num = 619;
									continue;
								}
								goto case 292;
							case 251:
							case 280:
								flag193 = num3 < list3[num47].Count;
								num = 618;
								continue;
							case 618:
								if (!flag193)
								{
									num = 369;
									continue;
								}
								vector16 = new LitMath.Vector2((double)list3[num47][num3].X / ᜏ, (double)list3[num47][num3].Y / ᜏ);
								_1717(vector16.x.ToString(), vector16.y.ToString());
								flag7 = num3 == 0;
								num = 521;
								continue;
							case 25:
							case 415:
								flag192 = num2 < list3[num51].Count;
								num = 679;
								continue;
							case 679:
								if (!flag192)
								{
									num = 376;
									continue;
								}
								vector6 = new LitMath.Vector2((double)list3[num51][num2].X / ᜏ, (double)list3[num51][num2].Y / ᜏ);
								_1717(vector6.x.ToString(), vector6.y.ToString());
								flag2 = num2 == 0;
								num = 271;
								continue;
							case 510:
								num8 = 0;
								num = 398;
								continue;
							case 391:
							case 447:
								flag189 = num62 < list14[num22]._vertices.Count;
								num = 22;
								continue;
							case 22:
							{
								if (!flag189)
								{
									num = 563;
									continue;
								}
								OutPutG.cncPoint cncPoint4 = new OutPutG.cncPoint();
								cncPoint4.X = list14[num22]._vertices[num62].x;
								cncPoint4.Y = list14[num22]._vertices[num62].y;
								groupPoint2.Points.Add(cncPoint4);
								num62++;
								num = 391;
								continue;
							}
							case 293:
								flag138 = A_5 == 1;
								num = 598;
								continue;
							case 598:
								if (flag138)
								{
									num = 500;
									continue;
								}
								goto case 75;
							case 254:
								num27++;
								num = 473;
								continue;
							case 408:
							case 525:
							case 661:
								num70++;
								num = 337;
								continue;
							case 501:
							case 667:
								flag183 = num57 < list3.Count;
								num = 531;
								continue;
							case 531:
								if (!flag183)
								{
									num = 8;
									continue;
								}
								line10 = new Line();
								flag184 = A_3 == 0;
								num = 89;
								continue;
							case 399:
								flag178 = A_4 == 1;
								num = 83;
								continue;
							case 83:
								if (flag178)
								{
									num = 206;
									continue;
								}
								goto case 453;
							case 69:
							{
								list33.Add(groupPoint3);
								List<double> sPlineKnotVector = polySline.GetSPlineKnotVector();
								A_6 = new List<OutPutG.GroupPoint>();
								_1717(list33, sPlineKnotVector, ref A_6);
								num17 = 0;
								num = 252;
								continue;
							}
							case 365:
								line9.startPoint = vector13;
								num = 181;
								continue;
							case 423:
								_1717(Selections.b("\u0e62\u0a64ቦᵨ᭪㹬㽮\u2e70ᙲ᭴፶", a_), Selections.b("噢偤剦屨", a_));
								num17++;
								num = 386;
								continue;
							case 321:
								_1717(Selections.b("\u0e62≤㝦㩨Ѫᡬᵮተᙲ╴ㅶ䩸", a_), Selections.b("啢卤兦彨嵪", a_));
								num7 = 0;
								num = 604;
								continue;
							case 366:
								if (flag174)
								{
									num = 659;
									continue;
								}
								goto case 509;
							case 487:
								line8.endPoint = vector8;
								num = 499;
								continue;
							case 566:
								list12.Add(list16);
								num = 15;
								continue;
							case 222:
								line6.color = LitCAD.Colors.Color.FromRGB(200, 200, 200);
								num = 18;
								continue;
							case 438:
							case 565:
								num10++;
								num = 47;
								continue;
							case 309:
							case 491:
								flag168 = num60 < list3.Count;
								num = 279;
								continue;
							case 279:
								if (flag168)
								{
									line3 = new Line();
									flag23 = A_3 == 0;
									num = 630;
								}
								else
								{
									num = 637;
								}
								continue;
							case 142:
							case 632:
								flag164 = num74 < list14[num42]._vertices.Count;
								num = 350;
								continue;
							case 350:
								if (!flag164)
								{
									num = 196;
									continue;
								}
								list28.Add(new IntPoint
								{
									X = (int)list14[num42]._vertices[num74].x,
									Y = (int)list14[num42]._vertices[num74].y
								});
								num74++;
								num = 142;
								continue;
							case 456:
								num56++;
								num = 301;
								continue;
							case 166:
								if (flag123)
								{
									num = 65;
									continue;
								}
								flag162 = num10 == 1;
								num = 416;
								continue;
							case 269:
								if (flag46)
								{
									num = 27;
									continue;
								}
								flag149 = num43 == 1;
								num = 291;
								continue;
							case 494:
								if (list22[index].minx > list22[num4].minx)
								{
									num = 472;
									continue;
								}
								goto IL_29b5;
							case 95:
								flag155 = A_5 == 1;
								num = 34;
								continue;
							case 34:
								if (flag155)
								{
									num = 673;
									continue;
								}
								goto case 520;
							case 40:
							case 107:
								line12.DYIndex = combinateType.DYIndex;
								num3 = 0;
								num = 280;
								continue;
							case 174:
								list27.Add(list9);
								num = 417;
								continue;
							case 159:
								line4.color = LitCAD.Colors.Color.FromRGB(200, 200, 200);
								num = 152;
								continue;
							case 580:
								line2.color = LitCAD.Colors.Color.FromRGB(byte.MaxValue, 0, byte.MaxValue);
								num = 565;
								continue;
							case 376:
								list.Add(line6);
								num51++;
								num = 171;
								continue;
							case 192:
							case 263:
								num = 117;
								continue;
							case 298:
							case 524:
								line10.DYIndex = combinateType.DYIndex;
								num49 = 0;
								num = 551;
								continue;
							case 581:
								list25.Add(0);
								num = 120;
								continue;
							case 3:
								list2.Add(list31);
								list3.Clear();
								Infill.GenerateLinePaths(list2, list3, (long)(A_0 * ᜏ), (long)(A_1 * -1.0 * ᜏ), (long)A_2, 0L);
								num69 = 0;
								num = 70;
								continue;
							case 291:
								if (flag149)
								{
									num = 422;
									continue;
								}
								goto case 35;
							case 36:
								line7.color = LitCAD.Colors.Color.FromRGB(200, 200, 200);
								num = 685;
								continue;
							case 675:
							{
								int num73 = 0;
								flag146 = list25[num22] == 0;
								num = 409;
								continue;
							}
							case 409:
								if (flag146)
								{
									num = 665;
									continue;
								}
								flag147 = list25[num22] == 10;
								num = 325;
								continue;
							case 532:
								if (flag145)
								{
									num = 100;
									continue;
								}
								goto case 117;
							case 536:
								num = 400;
								continue;
							case 106:
							case 154:
								line3.DYIndex = combinateType.DYIndex;
								num44 = 0;
								num = 547;
								continue;
							case 445:
								flag141 = polyline.color == LitCAD.Colors.Color.FromRGB(0, 0, byte.MaxValue);
								num = 440;
								continue;
							case 440:
								if (flag141)
								{
									num = 536;
									continue;
								}
								flag100 = polyline.color == LitCAD.Colors.Color.FromRGB(byte.MaxValue, 0, byte.MaxValue);
								num = 249;
								continue;
							case 257:
								list2.Add(list15);
								_1717(Selections.b("ぢ㕤ࡦըቪ", a_), Selections.b("坢兤卦嵨", a_));
								list3.Clear();
								Infill.GenerateLinePaths(list2, list3, (long)(A_0 * ᜏ), (long)(A_1 * -1.0 * ᜏ), (long)A_2, 0L);
								num21 = 0;
								num = 323;
								continue;
							case 401:
								list18.Add(new PointF
								{
									X = (float)list14[num42]._vertices[num5].x,
									Y = (float)list14[num42]._vertices[num5].y
								});
								num = 170;
								continue;
							case 81:
								list10.Add(new PointF
								{
									X = (float)list14[index]._vertices[num46].x,
									Y = (float)list14[index]._vertices[num46].y
								});
								num = 60;
								continue;
							case 633:
							{
								LitMath.Vector2 vector17 = new LitMath.Vector2(A_9[num53].Points[num59].X, A_9[num53].Points[num59].Y);
								IntPoint item6 = new IntPoint((long)Math.Round(A_9[num53].Points[num59].X * ᜏ), (long)Math.Round(A_9[num53].Points[num59].Y * ᜏ), 0L);
								list26.Add(item6);
								_1717(item6.X.ToString(), item6.Y.ToString());
								num = 539;
								continue;
							}
							case 684:
								if (flag136)
								{
									num = 278;
									continue;
								}
								line11._IsTCFlag = 4;
								num = 241;
								continue;
							case 73:
							case 235:
								flag131 = num66 < list3[num58].Count;
								num = 380;
								continue;
							case 380:
								if (!flag131)
								{
									num = 363;
									continue;
								}
								vector12 = new LitMath.Vector2((double)list3[num58][num66].X / ᜏ, (double)list3[num58][num66].Y / ᜏ);
								_1717(vector12.x.ToString(), vector12.y.ToString());
								flag132 = num66 == 0;
								num = 140;
								continue;
							case 617:
								if (flag104)
								{
									num = 459;
									continue;
								}
								goto case 426;
							case 331:
								flag125 = list14[num42].mColor == System.Drawing.Color.FromArgb(255, 255, 102, 0);
								num = 6;
								continue;
							case 6:
								if (flag125)
								{
									num = 389;
									continue;
								}
								goto case 399;
							case 132:
							case 653:
								flag120 = num68 < sPlineVector.Count;
								num = 516;
								continue;
							case 516:
							{
								if (!flag120)
								{
									num = 69;
									continue;
								}
								OutPutG.cncPoint cncPoint2 = new OutPutG.cncPoint();
								cncPoint2.X = sPlineVector[num68].x;
								cncPoint2.Y = sPlineVector[num68].y;
								groupPoint3.Points.Add(cncPoint2);
								num68++;
								num = 653;
								continue;
							}
							case 127:
								num67--;
								num = 33;
								continue;
							case 483:
								if (flag116)
								{
									num = 191;
									continue;
								}
								goto case 138;
							case 541:
								if (flag109)
								{
									num = 303;
									continue;
								}
								goto case 43;
							case 161:
							case 450:
								num = 192;
								continue;
							case 213:
							case 636:
								flag102 = num64 < list3.Count;
								num = 378;
								continue;
							case 378:
								if (!flag102)
								{
									num = 645;
									continue;
								}
								line8 = new Line();
								flag36 = A_3 == 0;
								num = 635;
								continue;
							case 203:
								flag96 = list6.Count > 0;
								num = 377;
								continue;
							case 377:
								if (flag96)
								{
									num = 19;
									continue;
								}
								goto case 160;
							case 147:
								if (flag94)
								{
									num = 86;
									continue;
								}
								goto case 175;
							case 173:
								list.Add(line5);
								num52++;
								num = 444;
								continue;
							case 459:
								line4.endPoint = vector11;
								num = 426;
								continue;
							case 270:
								line10.color = LitCAD.Colors.Color.FromRGB(byte.MaxValue, 0, byte.MaxValue);
								num = 267;
								continue;
							case 301:
							case 489:
								flag88 = num56 < list14[num55]._vertices.Count;
								num = 31;
								continue;
							case 31:
								if (!flag88)
								{
									num = 80;
									continue;
								}
								flag35 = num55 != num42;
								num = 595;
								continue;
							case 623:
								if (flag85)
								{
									num = 439;
									continue;
								}
								goto case 331;
							case 303:
								line.endPoint = vector12;
								num = 43;
								continue;
							case 608:
								flag80 = num26 == 1;
								num = 561;
								continue;
							case 561:
								if (flag80)
								{
									num = 580;
									continue;
								}
								flag81 = num26 == 2;
								num = 410;
								continue;
							case 92:
								num = 156;
								continue;
							case 372:
								line.startPoint = vector12;
								num = 640;
								continue;
							case 568:
								if (flag21)
								{
									num = 581;
									continue;
								}
								goto case 120;
							case 184:
								line._IsTCFlag = 2;
								num = 250;
								continue;
							case 19:
								_1717(Selections.b("\u1062\u0a64୦ᱨὪѬnὰ㕲♴ቶ", a_), Selections.b("剢呤噦塨婪", a_));
								list3.Clear();
								Infill.GenerateLinePaths(list6, list3, (long)(A_0 * ᜏ), (long)(A_1 * -1.0 * ᜏ), (long)A_2, 0L);
								num60 = 0;
								num = 491;
								continue;
							case 327:
								list25.Add(1);
								num = 165;
								continue;
							case 118:
								num = 508;
								continue;
							case 508:
								if (list22[index].maxy < list22[num4].maxy)
								{
									num = 586;
									continue;
								}
								goto IL_29b5;
							case 506:
								if (flag66)
								{
									num = 275;
									continue;
								}
								flag67 = polyline.color == LitCAD.Colors.Color.FromRGB(byte.MaxValue, 102, 0);
								num = 284;
								continue;
							case 463:
								polySline = (PolySline)current;
								num26 = 0;
								flag63 = A_4 == 1;
								num = 522;
								continue;
							case 522:
								if (flag63)
								{
									num = 216;
									continue;
								}
								goto case 505;
							case 244:
								list3.Clear();
								Infill.GenerateLinePaths(list2, list3, (long)(A_0 * ᜏ), (long)(A_1 * -1.0 * ᜏ), (long)(180.0 - A_2), 0L);
								num51 = 0;
								num = 262;
								continue;
							case 39:
							case 518:
								num = 382;
								continue;
							case 436:
								num50 = 0;
								goto IL_6bfe;
							case 91:
							case 672:
								flag59 = A_3 == 0;
								num = 612;
								continue;
							case 612:
								if (flag59)
								{
									num = 270;
									continue;
								}
								goto case 267;
							case 2:
							case 470:
							case 544:
								num25++;
								num = 0;
								continue;
							case 502:
								list8 = new List<List<IntPoint>>();
								num = 126;
								continue;
							case 587:
								line4.startPoint = vector11;
								num = 471;
								continue;
							case 680:
								if (flag43)
								{
									num = 487;
									continue;
								}
								goto case 169;
							case 96:
							case 475:
								flag51 = num4 < list14.Count;
								num = 338;
								continue;
							case 338:
								if (!flag51)
								{
									num = 87;
									continue;
								}
								flag52 = num42 != num4;
								num = 288;
								continue;
							case 133:
								line6._IsTCFlag = 2;
								num = 414;
								continue;
							case 634:
								num = 259;
								continue;
							case 197:
								num45++;
								num = 614;
								continue;
							case 429:
							case 583:
								line4.DYIndex = polyline.DYIndex;
								num16 = 0;
								num = 449;
								continue;
							case 281:
								if (!flag42)
								{
									flag43 = num40 == 1;
									num = 680;
								}
								else
								{
									num = 48;
								}
								continue;
							case 621:
								if (flag26)
								{
									num = 218;
									continue;
								}
								goto case 254;
							case 315:
								try
								{
									num = 0;
									while (true)
									{
										double num36;
										double num37;
										double num38;
										double num35;
										switch (num)
										{
										case 8:
											num36 = current2.x;
											goto IL_2e3f;
										case 4:
											num37 = current2.y;
											goto IL_2db3;
										case 1:
											num = 5;
											continue;
										case 5:
											num38 = num11;
											goto IL_2d2a;
										case 17:
											num = 12;
											continue;
										case 12:
											num37 = num14;
											goto IL_2db3;
										case 3:
											num = ((current2.y < num12) ? 20 : 7);
											continue;
										case 16:
											num38 = current2.x;
											goto IL_2d2a;
										case 20:
											num35 = current2.y;
											goto IL_2e11;
										default:
											num = 14;
											continue;
										case 14:
											if (!enumerator.MoveNext())
											{
												num = 9;
												continue;
											}
											current2 = enumerator.Current;
											num = 10;
											continue;
										case 19:
											num = 15;
											continue;
										case 15:
											num36 = num13;
											goto IL_2e3f;
										case 10:
											num = ((!(current2.x < num11)) ? 1 : 16);
											continue;
										case 2:
											num = ((!(current2.x > num13)) ? 19 : 8);
											continue;
										case 13:
											num = ((!(current2.y > num14)) ? 17 : 4);
											continue;
										case 7:
											num = 18;
											continue;
										case 18:
											num35 = num12;
											goto IL_2e11;
										case 9:
											num = 11;
											continue;
										case 11:
											break;
											IL_2e3f:
											num13 = num36;
											num = 13;
											continue;
											IL_2d2a:
											num11 = num38;
											num = 3;
											continue;
											IL_2db3:
											num14 = num37;
											num = 6;
											continue;
											IL_2e11:
											num12 = num35;
											num = 2;
											continue;
										}
										break;
									}
								}
								finally
								{
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								}
								boundF2.minx = num11;
								boundF2.miny = num12;
								boundF2.maxx = num13;
								boundF2.maxy = num14;
								list22.Add(boundF2);
								num15++;
								num = 381;
								continue;
							case 24:
							case 68:
								line9.DYIndex = polyline.DYIndex;
								num32 = 0;
								num = 355;
								continue;
							case 596:
								line6.endPoint = vector6;
								num = 529;
								continue;
							case 403:
								if (flag33)
								{
									num = 365;
									continue;
								}
								flag34 = num32 == 1;
								num = 651;
								continue;
							case 434:
							case 473:
								flag25 = num27 < A_7[num28].Points.Count;
								num = 606;
								continue;
							case 606:
								if (flag25)
								{
									flag26 = num27 < A_7[num28].Points.Count;
									num = 621;
								}
								else
								{
									num = 634;
								}
								continue;
							case 247:
								list2.Add(list19);
								num = 647;
								continue;
							case 347:
								num39++;
								num = 148;
								continue;
							case 495:
								num = 204;
								continue;
							case 289:
							case 421:
								flag18 = num22 < list14.Count;
								num = 187;
								continue;
							case 187:
								if (!flag18)
								{
									num = 32;
									continue;
								}
								flag19 = list14[num22].PointTyte == 5;
								num = 658;
								continue;
							case 58:
								line5.startPoint = vector4;
								num = 175;
								continue;
							case 344:
								flag12 = current is Polyline;
								num = 62;
								continue;
							case 62:
								if (flag12)
								{
									num = 228;
									continue;
								}
								flag13 = current is PolySline;
								num = 384;
								continue;
							case 314:
								if (flag9)
								{
									num = 103;
									continue;
								}
								goto case 341;
							case 29:
							case 170:
							case 626:
								num5++;
								num = 493;
								continue;
							case 593:
								if (!flag5)
								{
									line._IsTCFlag = 5;
									num = 1;
								}
								else
								{
									num = 184;
								}
								continue;
							case 80:
								flag4 = list9.Count > 0;
								num = 545;
								continue;
							case 545:
								if (flag4)
								{
									num = 174;
									continue;
								}
								goto case 417;
							case 86:
								line5.endPoint = vector4;
								num = 477;
								continue;
							case 18:
								flag98 = num26 == 1;
								num = 560;
								continue;
							case 560:
								if (!flag98)
								{
									flag174 = num26 == 2;
									num = 366;
								}
								else
								{
									num = 370;
								}
								continue;
							case 348:
								num72++;
								flag194 = num72 == 1;
								num = 211;
								continue;
							case 211:
								num = (flag194 ? 507 : 494);
								continue;
							case 89:
								if (flag184)
								{
									num = 555;
									continue;
								}
								line10._IsTCFlag = 4;
								num = 298;
								continue;
							case 412:
								list12.Clear();
								list27.Clear();
								list28.Clear();
								num74 = 0;
								num = 632;
								continue;
							case 472:
								num = 45;
								continue;
							case 45:
								if (list22[index].miny > list22[num4].miny)
								{
									num = 330;
									continue;
								}
								goto IL_29b5;
							case 71:
								if (flag74)
								{
									num = 344;
									continue;
								}
								goto case 168;
							case 374:
								line11.startPoint = vector5;
								num = 145;
								continue;
							case 346:
								num = 622;
								continue;
							case 651:
								if (flag34)
								{
									num = 428;
									continue;
								}
								goto case 90;
							case 70:
							case 442:
								flag191 = num69 < list3.Count;
								num = 405;
								continue;
							case 405:
								if (!flag191)
								{
									num = 82;
									continue;
								}
								line9 = new Line();
								flag87 = A_3 == 0;
								num = 497;
								continue;
							case 359:
								line5.color = LitCAD.Colors.Color.FromRGB(200, 200, 200);
								num = 646;
								continue;
							case 389:
							{
								OutPutG.cncPoint cncPoint5 = new OutPutG.cncPoint();
								cncPoint5.X = list14[num42]._vertices[num70].x;
								cncPoint5.Y = list14[num42]._vertices[num70].y;
								groupPoint4.Points.Add(cncPoint5);
								num = 399;
								continue;
							}
							case 284:
								num = (flag67 ? 164 : 125);
								continue;
							case 563:
							{
								list30.Add(groupPoint2);
								List<double> knot3 = list14[num22].knot;
								A_7 = new List<OutPutG.GroupPoint>();
								_1717(list30, knot3, ref A_7);
								num28 = 0;
								num = 610;
								continue;
							}
							case 242:
								list.Add(line9);
								num69++;
								num = 442;
								continue;
							case 325:
								if (flag147)
								{
									num = 283;
									continue;
								}
								num67 = A_7[num28].Points.Count - 1;
								num = 657;
								continue;
							case 533:
								num = 626;
								continue;
							case 11:
							case 180:
								flag188 = num29 < list3.Count;
								num = 150;
								continue;
							case 150:
								if (flag188)
								{
									line11 = new Line();
									flag136 = A_3 == 0;
									num = 684;
								}
								else
								{
									num = 558;
								}
								continue;
							case 488:
							case 605:
								flag187 = num55 < list14.Count;
								num = 212;
								continue;
							case 212:
								if (flag187)
								{
									list9 = new List<IntPoint>();
									num56 = 0;
									num = 489;
								}
								else
								{
									num = 514;
								}
								continue;
							case 155:
								num = 572;
								continue;
							case 572:
								num50 = ((num8 == 1) ? 1 : 0);
								goto IL_6bfe;
							case 124:
							case 323:
								flag186 = num21 < list3.Count;
								num = 42;
								continue;
							case 42:
								if (!flag186)
								{
									num = 244;
									continue;
								}
								line2 = new Line();
								flag177 = A_3 == 0;
								num = 258;
								continue;
							case 573:
								line12.startPoint = vector16;
								num = 313;
								continue;
							case 416:
								if (flag162)
								{
									num = 274;
									continue;
								}
								goto case 454;
							case 393:
								num61 = 1;
								goto IL_70a3;
							case 126:
							{
								list8.Clear();
								bool flag185 = clipper3.Execute(ClipType.ctIntersection, list8, PolyFillType.pftEvenOdd, PolyFillType.pftEvenOdd);
								flag181 = list8.Count == 0;
								num = 326;
								continue;
							}
							case 326:
								if (!flag181)
								{
									num8 = 1;
									int num80 = _1717(list27[0], list12[0]);
									flag182 = num80 == 1;
									num = 517;
								}
								else
								{
									num = 510;
								}
								continue;
							case 620:
								if (flag180)
								{
									num = 348;
									continue;
								}
								goto case 642;
							case 414:
							case 676:
								line6.DYIndex = polySline.DYIndex;
								num2 = 0;
								num = 415;
								continue;
							case 258:
								if (flag177)
								{
									num = 193;
									continue;
								}
								line2._IsTCFlag = 4;
								num = 162;
								continue;
							case 98:
								if (flag173)
								{
									num = 648;
									continue;
								}
								goto case 127;
							case 665:
								num27 = 0;
								num = 434;
								continue;
							case 121:
							case 547:
								flag176 = num44 < list3[num60].Count;
								num = 656;
								continue;
							case 656:
								if (!flag176)
								{
									num = 345;
									continue;
								}
								vector2 = new LitMath.Vector2((double)list3[num60][num44].X / ᜏ, (double)list3[num60][num44].Y / ᜏ);
								_1717(vector2.x.ToString(), vector2.y.ToString());
								flag47 = num44 == 0;
								num = 554;
								continue;
							case 239:
							{
								combinateType = (CombinateType)current;
								list14 = new List<CombinateData>();
								list14 = combinateType.GetPolylineAV();
								int num75 = 1;
								list22 = new List<boundF>();
								List<int> list38 = new List<int>();
								double num76 = 0.0;
								double num77 = 0.0;
								double num78 = 0.0;
								double num79 = 0.0;
								List<List<int>> list39 = new List<List<int>>();
								list25 = new List<int>();
								num15 = 0;
								num = 585;
								continue;
							}
							case 0:
							case 265:
								flag175 = num25 < list14[num45]._vertices.Count;
								num = 357;
								continue;
							case 357:
								if (!flag175)
								{
									num = 484;
									continue;
								}
								flag106 = A_4 == 1;
								num = 443;
								continue;
							case 37:
								list24.Add(1);
								num = 474;
								continue;
							case 82:
								list3.Clear();
								Infill.GenerateLinePaths(list2, list3, (long)(A_0 * ᜏ), (long)(A_1 * -1.0 * ᜏ), (long)(180.0 - A_2), 0L);
								num20 = 0;
								num = 682;
								continue;
							case 33:
							case 657:
								flag172 = num67 >= 0;
								num = 111;
								continue;
							case 111:
								if (flag172)
								{
									flag173 = num67 < A_7[num28].Points.Count;
									num = 98;
								}
								else
								{
									num = 85;
								}
								continue;
							case 673:
								flag171 = list14[num22].mColor == System.Drawing.Color.FromArgb(255, 0, 0, 255);
								num = 528;
								continue;
							case 528:
								num = ((!flag171) ? 520 : 670);
								continue;
							case 361:
								list.Add(line11);
								num29++;
								num = 180;
								continue;
							case 660:
								list25.Add(0);
								num = 450;
								continue;
							case 435:
								num = 306;
								continue;
							case 345:
								list.Add(line3);
								num60++;
								num = 309;
								continue;
							case 341:
								flag11 = A_5 == 1;
								num = 296;
								continue;
							case 296:
								if (flag11)
								{
									num = 387;
									continue;
								}
								goto case 81;
							case 27:
								line7.startPoint = vector10;
								num = 221;
								continue;
							case 237:
								flag170 = list14[num22].mColor == System.Drawing.Color.FromArgb(255, 0, 255, 255);
								num = 240;
								continue;
							case 240:
								num = (flag170 ? 613 : 293);
								continue;
							case 537:
								num = 255;
								continue;
							case 23:
								flag169 = list14[num22].mColor == System.Drawing.Color.FromArgb(255, 0, 255, 255);
								num = 135;
								continue;
							case 135:
								num = ((!flag169) ? 95 : 21);
								continue;
							case 228:
								polyline = (Polyline)current;
								flag167 = A_4 == 1;
								num = 4;
								continue;
							case 4:
								if (flag167)
								{
									num = 261;
									continue;
								}
								goto case 125;
							case 38:
							{
								list8.Clear();
								bool flag166 = clipper4.Execute(ClipType.ctIntersection, list8, PolyFillType.pftEvenOdd, PolyFillType.pftEvenOdd);
								flag165 = list8.Count == 0;
								num = 97;
								continue;
							}
							case 97:
								if (flag165)
								{
									num = 266;
									continue;
								}
								num48 = 1;
								num = 662;
								continue;
							case 123:
								num = 139;
								continue;
							case 515:
								list24 = new List<int>();
								num22 = 0;
								num = 289;
								continue;
							case 158:
							case 603:
								flag163 = num19 < list14[num22]._vertices.Count;
								num = 479;
								continue;
							case 479:
								if (!flag163)
								{
									num = 247;
									continue;
								}
								flag127 = A_4 == 1;
								num = 431;
								continue;
							case 267:
								num49++;
								num = 432;
								continue;
							case 594:
							{
								List<LitMath.Vector2> list36 = new List<LitMath.Vector2>();
								List<LitMath.Vector2> list37 = new List<LitMath.Vector2>();
								list31 = new List<IntPoint>();
								num71 = 0;
								num = 631;
								continue;
							}
							case 51:
								num = 246;
								continue;
							case 246:
								if (list22[num42].maxx < list22[num4].maxx)
								{
									num = 253;
									continue;
								}
								goto IL_0f75;
							case 60:
							case 61:
							case 234:
								num46++;
								num = 84;
								continue;
							case 369:
								list.Add(line12);
								num47++;
								num = 356;
								continue;
							case 141:
							case 306:
							case 654:
								num = 168;
								continue;
							case 114:
								_1717(Selections.b("\u1062\u0a64୦ᱨὪѬnὰ㥲㵴⑶ᱸ", a_), Selections.b("兢坤啦孨", a_));
								list3.Clear();
								Infill.GenerateLinePaths(list7, list3, (long)(A_0 * ᜏ), (long)(A_1 * -1.0 * ᜏ), (long)A_2, 0L);
								num29 = 0;
								num = 11;
								continue;
							case 151:
							{
								int count3 = 1;
								num = 353;
								continue;
							}
							case 218:
							{
								LitMath.Vector2 vector18 = new LitMath.Vector2(A_7[num28].Points[num27].X, A_7[num28].Points[num27].Y);
								IntPoint item8 = new IntPoint((long)Math.Round(A_7[num28].Points[num27].X * ᜏ), (long)Math.Round(A_7[num28].Points[num27].Y * ᜏ), 0L);
								list17.Add(item8);
								num = 254;
								continue;
							}
							case 12:
								num3++;
								num = 251;
								continue;
							case 523:
								if (flag8)
								{
									num = 199;
									continue;
								}
								goto case 313;
							case 452:
								_1717(Selections.b("\u0e62≤㝦㩨Ѫᡬᵮተᙲ╴ㅶ䵸", a_), Selections.b("呢剤偦幨", a_));
								num53 = 0;
								num = 335;
								continue;
							case 160:
								flag99 = list7.Count > 0;
								num = 407;
								continue;
							case 407:
								if (flag99)
								{
									num = 114;
									continue;
								}
								goto case 435;
							case 87:
								flag161 = num72 == 0;
								num = 390;
								continue;
							case 390:
								if (!flag161)
								{
									flag145 = num72 > 0;
									num = 532;
								}
								else
								{
									num = 412;
								}
								continue;
							case 555:
								line10._IsTCFlag = 1;
								num = 524;
								continue;
							case 599:
								list20.Add(list2[num31]);
								num = 295;
								continue;
							case 264:
								num = 137;
								continue;
							case 558:
								list3.Clear();
								Infill.GenerateLinePaths(list7, list3, (long)(A_0 * ᜏ), (long)(A_1 * -1.0 * ᜏ), (long)(180.0 - A_2), 0L);
								num64 = 0;
								num = 213;
								continue;
							case 190:
								flag160 = groupPoint4.Points.Count > 0;
								num = 342;
								continue;
							case 342:
								if (flag160)
								{
									num = 215;
									continue;
								}
								goto case 156;
							case 370:
								line6.color = LitCAD.Colors.Color.FromRGB(byte.MaxValue, 0, byte.MaxValue);
								num = 509;
								continue;
							case 310:
								line8.color = LitCAD.Colors.Color.FromRGB(byte.MaxValue, 102, 0);
								num = 209;
								continue;
							case 223:
							case 299:
								flag159 = num9 < list14[num4]._vertices.Count;
								num = 364;
								continue;
							case 364:
								if (!flag159)
								{
									num = 72;
									continue;
								}
								list13.Add(new IntPoint
								{
									X = (int)list14[num4]._vertices[num9].x,
									Y = (int)list14[num4]._vertices[num9].y
								});
								num9++;
								num = 223;
								continue;
							case 394:
							case 576:
								flag157 = num58 < list3.Count;
								num = 219;
								continue;
							case 219:
								if (flag157)
								{
									line = new Line();
									flag5 = A_3 == 0;
									num = 593;
								}
								else
								{
									num = 264;
								}
								continue;
							case 362:
								if (flag91)
								{
									num = 683;
									continue;
								}
								goto case 91;
							case 84:
							case 88:
								flag156 = num46 < list14[index]._vertices.Count;
								num = 26;
								continue;
							case 26:
								if (flag156)
								{
									flag9 = A_4 == 1;
									num = 314;
								}
								else
								{
									num = 385;
								}
								continue;
							case 642:
								num = 93;
								continue;
							case 356:
							case 553:
								flag154 = num47 < list3.Count;
								num = 600;
								continue;
							case 600:
								if (!flag154)
								{
									num = 203;
									continue;
								}
								line12 = new Line();
								flag77 = A_3 == 0;
								num = 105;
								continue;
							case 78:
								line8._IsTCFlag = 1;
								num = 210;
								continue;
							case 318:
							case 601:
								flag153 = num42 < list14.Count;
								num = 591;
								continue;
							case 591:
								if (flag153)
								{
									num72 = 0;
									index = 0;
									List<int> list35 = new List<int>();
									list12 = new List<List<IntPoint>>();
									list27 = new List<List<IntPoint>>();
									list28 = new List<IntPoint>();
									list27.Clear();
									groupPoint = new OutPutG.GroupPoint();
									groupPoint4 = new OutPutG.GroupPoint();
									list23 = new List<OutPutG.GroupPoint>();
									list34 = new List<OutPutG.GroupPoint>();
									num70 = 0;
									num = 276;
								}
								else
								{
									num = 515;
								}
								continue;
							case 224:
							{
								list8.Clear();
								bool flag152 = clipper2.Execute(ClipType.ctIntersection, list8, PolyFillType.pftEvenOdd, PolyFillType.pftEvenOdd);
								flag151 = list8.Count == 0;
								num = 549;
								continue;
							}
							case 549:
								if (flag151)
								{
									num = 134;
									continue;
								}
								list25.Add(0);
								num = 312;
								continue;
							case 548:
								if (flag108)
								{
									num = 482;
									continue;
								}
								goto case 161;
							case 140:
								if (!flag132)
								{
									flag109 = num66 == 1;
									num = 541;
								}
								else
								{
									num = 372;
								}
								continue;
							case 368:
								if (flag112)
								{
									num = 30;
									continue;
								}
								goto case 671;
							case 410:
								if (flag81)
								{
									num = 669;
									continue;
								}
								goto case 438;
							case 179:
								line3.startPoint = vector2;
								num = 402;
								continue;
							case 652:
								if (flag68)
								{
									num = 239;
									continue;
								}
								goto case 141;
							case 117:
							case 639:
								num42++;
								num = 601;
								continue;
							case 17:
							case 444:
								flag148 = num52 < list3.Count;
								num = 208;
								continue;
							case 208:
								if (!flag148)
								{
									num = 397;
									continue;
								}
								line5 = new Line();
								flag119 = A_3 == 0;
								num = 317;
								continue;
							case 76:
								if (!flag30)
								{
									flag116 = num30 == 1;
									num = 483;
								}
								else
								{
									num = 374;
								}
								continue;
							case 66:
								line12._IsTCFlag = 2;
								num = 40;
								continue;
							case 311:
								num = ((!flag101) ? 594 : 123);
								continue;
							case 388:
								_1717(Selections.b("\u0e62⍤୦ࡨ౪㙬ٮⱰ", a_), Selections.b("偢噤呦婨", a_));
								list8.Add(list29);
								list3.Clear();
								Infill.GenerateLinePaths(list8, list3, (long)(A_0 * ᜏ), (long)(A_1 * -1.0 * ᜏ), (long)A_2, 0L);
								num41 = 0;
								num = 110;
								continue;
							case 358:
								num = 2;
								continue;
							case 422:
								line7.endPoint = vector10;
								num = 35;
								continue;
							case 641:
								line5._IsTCFlag = 1;
								num = 167;
								continue;
							case 195:
								if (!flag129)
								{
									flag94 = num34 == 1;
									num = 147;
								}
								else
								{
									num = 58;
								}
								continue;
							case 171:
							case 262:
								flag144 = num51 < list3.Count;
								num = 59;
								continue;
							case 59:
								if (!flag144)
								{
									num = 13;
									continue;
								}
								line6 = new Line();
								flag17 = A_3 == 0;
								num = 189;
								continue;
							case 671:
								num65++;
								num = 272;
								continue;
							case 449:
							case 469:
								flag143 = num16 < list3[num20].Count;
								num = 101;
								continue;
							case 101:
								if (!flag143)
								{
									num = 373;
									continue;
								}
								vector11 = new LitMath.Vector2((double)list3[num20][num16].X / ᜏ, (double)list3[num20][num16].Y / ᜏ);
								_1717(vector11.x.ToString(), vector11.y.ToString());
								flag103 = num16 == 0;
								num = 457;
								continue;
							case 215:
							{
								list34.Add(groupPoint4);
								List<double> knot2 = list14[num42].knot;
								A_9 = new List<OutPutG.GroupPoint>();
								_1717(list34, knot2, ref A_9);
								count2 = A_9.Count;
								flag142 = count2 > 0;
								num = 628;
								continue;
							}
							case 628:
								if (flag142)
								{
									num = 452;
									continue;
								}
								goto case 92;
							case 312:
							case 542:
								num = 639;
								continue;
							case 109:
								list.Add(line10);
								num57++;
								num = 501;
								continue;
							case 578:
								if (!flag140)
								{
									flag20 = num23 * num24 > 0;
									num = 644;
								}
								else
								{
									num = 46;
								}
								continue;
							case 43:
							case 640:
								flag114 = A_3 == 1;
								num = 629;
								continue;
							case 629:
								if (flag114)
								{
									num = 143;
									continue;
								}
								goto case 285;
							case 112:
								num = 29;
								continue;
							case 255:
								num = 190;
								continue;
							case 417:
								num55++;
								num = 605;
								continue;
							case 571:
								line4._IsTCFlag = 2;
								num = 583;
								continue;
							case 252:
							case 386:
								flag139 = num17 < A_6.Count;
								num = 624;
								continue;
							case 624:
							{
								if (!flag139)
								{
									num = 257;
									continue;
								}
								int count3 = A_6[num17].Points.Count;
								flag82 = A_6[num17].Points.Count < 100;
								num = 268;
								continue;
							}
							case 275:
								num = 446;
								continue;
							case 500:
								flag137 = list14[num22].mColor == System.Drawing.Color.FromArgb(255, 0, 0, 255);
								num = 458;
								continue;
							case 458:
								num = (flag137 ? 495 : 75);
								continue;
							case 5:
								flag135 = polySline.color == LitCAD.Colors.Color.FromRGB(byte.MaxValue, 102, 0);
								num = 115;
								continue;
							case 115:
								if (flag135)
								{
									num = 556;
									continue;
								}
								goto case 638;
							case 13:
								_1717(Selections.b("\u1062\u0a64୦ᱨὪѬnὰ䅲", a_), Selections.b("兢坤啦", a_));
								num = 141;
								continue;
							case 467:
								list3.Clear();
								Infill.GenerateLinePaths(list8, list3, (long)(A_0 * ᜏ), (long)(A_1 * -1.0 * ᜏ), (long)(180.0 - A_2), 0L);
								num58 = 0;
								num = 394;
								continue;
							case 439:
							{
								OutPutG.cncPoint cncPoint3 = new OutPutG.cncPoint();
								cncPoint3.X = list14[num42]._vertices[num70].x;
								cncPoint3.Y = list14[num42]._vertices[num70].y;
								groupPoint.Points.Add(cncPoint3);
								num = 331;
								continue;
							}
							case 137:
							case 259:
							case 511:
								num28++;
								num = 333;
								continue;
							case 131:
								flag134 = list14[num42].mColor == System.Drawing.Color.FromArgb(255, 0, 0, 255);
								num = 229;
								continue;
							case 229:
								num = ((!flag134) ? 513 : 666);
								continue;
							case 504:
								flag130 = list14[num5].mColor == System.Drawing.Color.FromArgb(255, 0, 0, 255);
								num = 56;
								continue;
							case 56:
								num = (flag130 ? 112 : 401);
								continue;
							case 360:
							case 584:
								flag128 = num34 < list3[num52].Count;
								num = 286;
								continue;
							case 286:
								if (flag128)
								{
									vector4 = new LitMath.Vector2((double)list3[num52][num34].X / ᜏ, (double)list3[num52][num34].Y / ᜏ);
									_1717(vector4.x.ToString(), vector4.y.ToString());
									flag129 = num34 == 0;
									num = 195;
								}
								else
								{
									num = 173;
								}
								continue;
							case 431:
								if (flag127)
								{
									num = 23;
									continue;
								}
								goto case 95;
							case 94:
								line7._IsTCFlag = 1;
								num = 41;
								continue;
							case 113:
								num = 470;
								continue;
							case 10:
							case 631:
								flag126 = num71 < polyline.NumberOfVertices;
								num = 406;
								continue;
							case 406:
							{
								if (!flag126)
								{
									num = 3;
									continue;
								}
								IntPoint item5 = new IntPoint((long)Math.Round(polyline.GetPointAt(num71).x * ᜏ), (long)Math.Round(polyline.GetPointAt(num71).y * ᜏ), 0L);
								list31.Add(item5);
								_1717(item5.X.ToString(), item5.Y.ToString());
								num71++;
								num = 10;
								continue;
							}
							case 136:
								num = 61;
								continue;
							case 324:
								list.Add(line7);
								num41++;
								num = 351;
								continue;
							case 453:
								flag124 = A_5 == 1;
								num = 287;
								continue;
							case 287:
								if (flag124)
								{
									num = 131;
									continue;
								}
								goto case 513;
							case 47:
							case 238:
								flag122 = num10 < list3[num21].Count;
								num = 332;
								continue;
							case 332:
								if (flag122)
								{
									vector = new LitMath.Vector2((double)list3[num21][num10].X / ᜏ, (double)list3[num21][num10].Y / ᜏ);
									_1717(vector.x.ToString(), vector.y.ToString());
									flag123 = num10 == 0;
									num = 166;
								}
								else
								{
									num = 396;
								}
								continue;
							case 317:
								if (!flag119)
								{
									line5._IsTCFlag = 4;
									num = 308;
								}
								else
								{
									num = 641;
								}
								continue;
							case 418:
								line9._IsTCFlag = 1;
								num = 24;
								continue;
							case 193:
								line2._IsTCFlag = 1;
								num = 55;
								continue;
							case 650:
								clipper4 = new Clipper();
								clipper4.AddPaths(list12, PolyType.ptSubject, closed: true);
								clipper4.AddPaths(list27, PolyType.ptClip, closed: true);
								flag118 = list8 == null;
								num = 99;
								continue;
							case 99:
								if (flag118)
								{
									num = 375;
									continue;
								}
								goto case 38;
							case 199:
								line12.endPoint = vector16;
								num = 430;
								continue;
							case 30:
							{
								LitMath.Vector2 vector15 = new LitMath.Vector2(A_7[num28].Points[num65].X, A_7[num28].Points[num65].Y);
								IntPoint item4 = new IntPoint((long)Math.Round(A_7[num28].Points[num65].X * ᜏ), (long)Math.Round(A_7[num28].Points[num65].Y * ᜏ), 0L);
								list17.Add(item4);
								list29.Add(item4);
								num = 671;
								continue;
							}
							case 202:
								_1717(Selections.b("\u0e62≤㝦㩨Ѫᡬᵮተᙲ╴ㅶ䵸⑺\u187cᅾ\ue580", a_), Selections.b("呢剤偦幨", a_));
								num = 92;
								continue;
							case 426:
							case 471:
								flag117 = A_3 == 1;
								num = 194;
								continue;
							case 194:
								if (flag117)
								{
									num = 159;
									continue;
								}
								goto case 152;
							case 245:
							case 295:
								num31++;
								num = 149;
								continue;
							case 638:
							{
								List<LitMath.Vector2> list32 = new List<LitMath.Vector2>();
								sPlineVector = polySline.GetSPlineVector();
								list15 = new List<IntPoint>();
								list33 = new List<OutPutG.GroupPoint>();
								groupPoint3 = new OutPutG.GroupPoint();
								num68 = 0;
								num = 132;
								continue;
							}
							case 552:
								num30++;
								num = 227;
								continue;
							case 28:
								num = 234;
								continue;
							case 648:
							{
								LitMath.Vector2 vector14 = new LitMath.Vector2(A_7[num28].Points[num67].X, A_7[num28].Points[num67].Y);
								IntPoint item3 = new IntPoint((long)Math.Round(A_7[num28].Points[num67].X * ᜏ), (long)Math.Round(A_7[num28].Points[num67].Y * ᜏ), 0L);
								list17.Add(item3);
								num = 127;
								continue;
							}
							case 100:
								list10 = new List<PointF>();
								num46 = 0;
								num = 88;
								continue;
							case 1:
							case 250:
								line.DYIndex = combinateType.DYIndex;
								num66 = 0;
								num = 235;
								continue;
							case 191:
								line11.endPoint = vector5;
								num = 138;
								continue;
							case 509:
							case 590:
								num2++;
								num = 25;
								continue;
							case 432:
							case 551:
								flag115 = num49 < list3[num57].Count;
								num = 611;
								continue;
							case 611:
								if (flag115)
								{
									vector7 = new LitMath.Vector2((double)list3[num57][num49].X / ᜏ, (double)list3[num57][num49].Y / ᜏ);
									_1717(vector7.x.ToString(), vector7.y.ToString());
									flag90 = num49 == 0;
									num = 655;
								}
								else
								{
									num = 109;
								}
								continue;
							case 72:
								list12.Add(list13);
								clipper3 = new Clipper();
								clipper3.AddPaths(list12, PolyType.ptSubject, closed: true);
								clipper3.AddPaths(list27, PolyType.ptClip, closed: true);
								flag113 = list8 == null;
								num = 395;
								continue;
							case 395:
								if (flag113)
								{
									num = 502;
									continue;
								}
								goto case 126;
							case 35:
							case 221:
								flag110 = A_3 == 1;
								num = 427;
								continue;
							case 427:
								if (flag110)
								{
									num = 36;
									continue;
								}
								goto case 685;
							case 385:
								list18 = new List<PointF>();
								num5 = 0;
								num = 425;
								continue;
							case 46:
								flag107 = num23 * num24 > 0;
								num = 413;
								continue;
							case 413:
								if (!flag107)
								{
									flag108 = num23 * num24 < 0;
									num = 548;
								}
								else
								{
									num = 660;
								}
								continue;
							case 157:
								line3._IsTCFlag = 1;
								num = 154;
								continue;
							case 443:
								if (flag106)
								{
									num = 570;
									continue;
								}
								goto case 451;
							case 120:
							case 165:
								num = 263;
								continue;
							case 669:
								line2.color = LitCAD.Colors.Color.FromRGB(byte.MaxValue, 102, 0);
								num = 438;
								continue;
							case 20:
								line3.color = LitCAD.Colors.Color.FromRGB(byte.MaxValue, 0, byte.MaxValue);
								num = 602;
								continue;
							case 457:
								if (!flag103)
								{
									flag104 = num16 == 1;
									num = 617;
								}
								else
								{
									num = 587;
								}
								continue;
							case 249:
								if (!flag100)
								{
									flag101 = polyline.color == LitCAD.Colors.Color.FromRGB(byte.MaxValue, 102, 0);
									num = 311;
								}
								else
								{
									num = 346;
								}
								continue;
							case 567:
								flag97 = list14[num42].mColor == System.Drawing.Color.FromArgb(255, 0, 0, 255);
								num = 108;
								continue;
							case 108:
								num = ((!flag97) ? 340 : 113);
								continue;
							case 353:
							{
								int num63 = 0;
								_1717(Selections.b("\u0e62\u0a64ቦᵨ᭪㹬㽮", a_), Selections.b("噢偤剦屨", a_));
								num18 = 0;
								num = 102;
								continue;
							}
							case 185:
								num = 153;
								continue;
							case 261:
								flag95 = polyline.color == LitCAD.Colors.Color.FromRGB(0, byte.MaxValue, byte.MaxValue);
								num = 557;
								continue;
							case 557:
								if (!flag95)
								{
									flag66 = polyline.color == LitCAD.Colors.Color.FromRGB(byte.MaxValue, 0, byte.MaxValue);
									num = 506;
								}
								else
								{
									num = 185;
								}
								continue;
							case 658:
								if (!flag19)
								{
									list19 = new List<IntPoint>();
									num19 = 0;
									num = 158;
								}
								else
								{
									num = 233;
								}
								continue;
							case 175:
							case 477:
								flag93 = A_3 == 1;
								num = 9;
								continue;
							case 9:
								if (flag93)
								{
									num = 359;
									continue;
								}
								goto case 646;
							case 253:
								num = 294;
								continue;
							case 294:
								if (list22[num42].maxy < list22[num4].maxy)
								{
									num = 615;
									continue;
								}
								goto IL_0f75;
							case 683:
								line10.endPoint = vector7;
								num = 672;
								continue;
							case 465:
								num = 582;
								continue;
							case 582:
								num61 = -1;
								goto IL_70a3;
							case 615:
								num = 616;
								continue;
							case 616:
								if (num48 == 1)
								{
									num = 455;
									continue;
								}
								goto IL_0f75;
							case 643:
								if (flag92)
								{
									num = 649;
									continue;
								}
								goto case 496;
							case 198:
								if (flag89)
								{
									num = 633;
									continue;
								}
								goto case 539;
							case 497:
								if (!flag87)
								{
									line9._IsTCFlag = 4;
									num = 68;
								}
								else
								{
									num = 418;
								}
								continue;
							case 307:
								list27.Add(list28);
								flag86 = groupPoint.Points.Count > 0;
								num = 564;
								continue;
							case 564:
								if (flag86)
								{
									num = 678;
									continue;
								}
								goto case 190;
							case 534:
								if (flag70)
								{
									num = 597;
									continue;
								}
								goto case 574;
							case 333:
							case 610:
								flag83 = num28 < A_7.Count;
								num = 480;
								continue;
							case 480:
								if (flag83)
								{
									int num6 = A_7[num28].Points.Count;
									flag84 = A_7[num28].Points.Count < 100;
									num = 297;
								}
								else
								{
									num = 334;
								}
								continue;
							case 268:
								if (flag82)
								{
									num = 151;
									continue;
								}
								goto case 353;
							case 149:
							case 420:
								flag78 = num31 < list2.Count;
								num = 530;
								continue;
							case 530:
								if (flag78)
								{
									flag79 = list24[num31] == 0;
									num = 681;
								}
								else
								{
									num = 304;
								}
								continue;
							case 105:
								if (flag77)
								{
									num = 66;
									continue;
								}
								line12._IsTCFlag = 5;
								num = 107;
								continue;
							case 196:
								list12.Add(list28);
								num55 = 0;
								num = 488;
								continue;
							case 340:
								list16.Add(new IntPoint
								{
									X = (int)list14[num45]._vertices[num25].x,
									Y = (int)list14[num45]._vertices[num25].y
								});
								num = 544;
								continue;
							case 210:
							case 519:
								line8.DYIndex = combinateType.DYIndex;
								num40 = 0;
								num = 607;
								continue;
							case 387:
								flag76 = list14[num46].mColor == System.Drawing.Color.FromArgb(255, 0, 0, 255);
								num = 588;
								continue;
							case 588:
								num = (flag76 ? 28 : 81);
								continue;
							case 32:
								flag75 = list2.Count > 1;
								num = 129;
								continue;
							case 129:
								if (!flag75)
								{
									list4 = list2;
									num = 200;
								}
								else
								{
									num = 328;
								}
								continue;
							default:
								num = 220;
								continue;
							case 220:
								if (enumerator2.MoveNext())
								{
									current = enumerator2.Current;
									Entity entity = (Entity)current.Clone();
									list2.Clear();
									flag74 = ᜉ.selections.IsObjectSelected(current.id);
									num = 71;
								}
								else
								{
									num = 460;
								}
								continue;
							case 130:
							case 335:
								flag72 = num53 < count2;
								num = 589;
								continue;
							case 589:
								if (!flag72)
								{
									num = 202;
									continue;
								}
								list26 = new List<IntPoint>();
								num59 = 0;
								num = 627;
								continue;
							case 363:
								list.Add(line);
								num58++;
								num = 576;
								continue;
							case 637:
								list3.Clear();
								Infill.GenerateLinePaths(list6, list3, (long)(A_0 * ᜏ), (long)(A_1 * -1.0 * ᜏ), (long)(180.0 - A_2), 0L);
								num57 = 0;
								num = 667;
								continue;
							case 176:
							case 402:
								flag71 = A_3 == 0;
								num = 559;
								continue;
							case 559:
								if (flag71)
								{
									num = 20;
									continue;
								}
								goto case 602;
							case 384:
								if (!flag13)
								{
									flag68 = current is CombinateType;
									num = 652;
								}
								else
								{
									num = 463;
								}
								continue;
							case 659:
								line6.color = LitCAD.Colors.Color.FromRGB(byte.MaxValue, 102, 0);
								num = 590;
								continue;
							case 329:
							case 398:
								num = 74;
								continue;
							case 74:
								if (list22[num42].minx > list22[num4].minx)
								{
									num = 230;
									continue;
								}
								goto IL_0f75;
							case 209:
								num40++;
								num = 128;
								continue;
							case 352:
								list9.Add(new IntPoint
								{
									X = (int)list14[num55]._vertices[num56].x,
									Y = (int)list14[num55]._vertices[num56].y
								});
								num = 456;
								continue;
							case 685:
								num43++;
								num = 562;
								continue;
							case 172:
							case 662:
								num4 = 0;
								num = 475;
								continue;
							case 455:
								num = 625;
								continue;
							case 625:
								num54 = ((num8 == 1) ? 1 : 0);
								goto IL_37c4;
							case 514:
								clipper2 = new Clipper();
								clipper2.AddPaths(list12, PolyType.ptSubject, closed: true);
								clipper2.AddPaths(list27, PolyType.ptClip, closed: true);
								flag65 = list8 == null;
								num = 437;
								continue;
							case 437:
								if (flag65)
								{
									num = 63;
									continue;
								}
								goto case 224;
							case 674:
								num = 654;
								continue;
							case 645:
								num = 435;
								continue;
							case 513:
								list28.Add(new IntPoint
								{
									X = (int)list14[num42]._vertices[num70].x,
									Y = (int)list14[num42]._vertices[num70].y
								});
								num = 408;
								continue;
							case 496:
								flag64 = A_5 == 1;
								num = 486;
								continue;
							case 486:
								if (flag64)
								{
									num = 504;
									continue;
								}
								goto case 401;
							case 64:
								list7.Add(list26);
								num53++;
								num = 130;
								continue;
							case 586:
								num = 57;
								continue;
							case 57:
								if (num48 == 1)
								{
									num = 155;
									continue;
								}
								goto IL_29b5;
							case 200:
							case 579:
								list3.Clear();
								Infill.GenerateLinePaths(list4, list3, (long)(A_0 * ᜏ), (long)(A_1 * -1.0 * ᜏ), (long)A_2, 0L);
								num52 = 0;
								num = 17;
								continue;
							case 520:
							{
								IntPoint item7 = new IntPoint((long)Math.Round(list14[num22]._vertices[num19].x * ᜏ), (long)Math.Round(list14[num22]._vertices[num19].y * ᜏ), 0L);
								list19.Add(item7);
								_1717(item7.X.ToString(), item7.Y.ToString());
								num = 592;
								continue;
							}
							case 134:
								list25.Add(10);
								num = 542;
								continue;
							case 75:
								flag62 = list14[num22].mColor == System.Drawing.Color.FromArgb(255, 0, 255, 255);
								num = 535;
								continue;
							case 535:
								if (flag62)
								{
									num = 37;
									continue;
								}
								list24.Add(0);
								num = 663;
								continue;
							case 570:
								flag61 = list14[num42].mColor == System.Drawing.Color.FromArgb(255, 0, 255, 255);
								num = 186;
								continue;
							case 186:
								num = ((!flag61) ? 451 : 358);
								continue;
							case 216:
								flag60 = polySline.color == LitCAD.Colors.Color.FromRGB(0, byte.MaxValue, byte.MaxValue);
								num = 448;
								continue;
							case 448:
								num = (flag60 ? 349 : 505);
								continue;
							case 266:
								num48 = 0;
								num = 172;
								continue;
							case 214:
								if (flag48)
								{
									num = 260;
									continue;
								}
								goto case 176;
							case 397:
								list3.Clear();
								Infill.GenerateLinePaths(list4, list3, (long)(A_0 * ᜏ), (long)(A_1 * -1.0 * ᜏ), (long)(180.0 - A_2), 0L);
								num47 = 0;
								num = 553;
								continue;
							case 65:
								line2.startPoint = vector;
								num = 454;
								continue;
							case 232:
								line6.startPoint = vector6;
								num = 668;
								continue;
							case 104:
							case 647:
								num = 441;
								continue;
							case 103:
								flag58 = list14[num46].mColor == System.Drawing.Color.FromArgb(255, 0, 255, 255);
								num = 236;
								continue;
							case 236:
								num = (flag58 ? 136 : 341);
								continue;
							case 382:
							case 677:
								num = 642;
								continue;
							case 484:
								flag57 = list16.Count > 0;
								num = 14;
								continue;
							case 14:
								if (flag57)
								{
									num = 566;
									continue;
								}
								goto case 15;
							case 319:
								line12.color = LitCAD.Colors.Color.FromRGB(200, 200, 200);
								num = 12;
								continue;
							case 164:
								num = 512;
								continue;
							case 646:
								num34++;
								num = 360;
								continue;
							case 241:
							case 569:
								line11.DYIndex = combinateType.DYIndex;
								num30 = 0;
								num = 217;
								continue;
							case 678:
							{
								list23.Add(groupPoint);
								List<double> knot = list14[num42].knot;
								A_8 = new List<OutPutG.GroupPoint>();
								_1717(list23, knot, ref A_8);
								count = A_8.Count;
								flag56 = count > 0;
								num = 44;
								continue;
							}
							case 44:
								if (flag56)
								{
									num = 321;
									continue;
								}
								goto case 255;
							case 79:
								num = 525;
								continue;
							case 288:
								if (flag52)
								{
									num = 77;
									continue;
								}
								goto case 93;
							case 52:
							case 148:
								flag55 = num39 < A_8[num7].Points.Count;
								num = 163;
								continue;
							case 163:
								if (flag55)
								{
									flag39 = num39 < A_8[num7].Points.Count;
									num = 339;
								}
								else
								{
									num = 177;
								}
								continue;
							case 476:
								line2.color = LitCAD.Colors.Color.FromRGB(200, 200, 200);
								num = 608;
								continue;
							case 243:
							case 614:
								flag54 = num45 < list14.Count;
								num = 16;
								continue;
							case 16:
								if (!flag54)
								{
									num = 650;
									continue;
								}
								flag49 = num42 != num45;
								num = 305;
								continue;
							case 168:
								num = 277;
								continue;
							case 454:
							case 664:
								flag53 = A_3 == 1;
								num = 205;
								continue;
							case 205:
								if (flag53)
								{
									num = 476;
									continue;
								}
								goto case 608;
							case 15:
								num = 197;
								continue;
							case 466:
								flag50 = polySline.color == LitCAD.Colors.Color.FromRGB(byte.MaxValue, 0, byte.MaxValue);
								num = 526;
								continue;
							case 526:
								if (flag50)
								{
									num = 316;
									continue;
								}
								goto case 5;
							case 305:
								if (flag49)
								{
									num = 490;
									continue;
								}
								goto case 197;
							case 285:
								num66++;
								num = 73;
								continue;
							case 554:
								if (!flag47)
								{
									flag48 = num44 == 1;
									num = 214;
								}
								else
								{
									num = 179;
								}
								continue;
							case 550:
								num = (flag44 ? 248 : 39);
								continue;
							case 230:
								num = 498;
								continue;
							case 498:
								if (list22[num42].miny > list22[num4].miny)
								{
									num = 51;
									continue;
								}
								goto IL_0f75;
							case 110:
							case 351:
								flag40 = num41 < list3.Count;
								num = 146;
								continue;
							case 146:
								if (flag40)
								{
									line7 = new Line();
									flag31 = A_3 == 0;
									num = 49;
								}
								else
								{
									num = 467;
								}
								continue;
							case 273:
							case 604:
								flag38 = num7 < count;
								num = 290;
								continue;
							case 290:
								if (flag38)
								{
									list11 = new List<IntPoint>();
									num39 = 0;
									num = 52;
								}
								else
								{
									num = 537;
								}
								continue;
							case 539:
								num59++;
								num = 462;
								continue;
							case 485:
							{
								LitMath.Vector2 vector9 = new LitMath.Vector2(A_8[num7].Points[num39].X, A_8[num7].Points[num39].Y);
								IntPoint item2 = new IntPoint((long)Math.Round(A_8[num7].Points[num39].X * ᜏ), (long)Math.Round(A_8[num7].Points[num39].Y * ᜏ), 0L);
								list11.Add(item2);
								_1717(item2.X.ToString(), item2.Y.ToString());
								num = 347;
								continue;
							}
							case 330:
								num = 527;
								continue;
							case 527:
								if (list22[index].maxx < list22[num4].maxx)
								{
									num = 118;
									continue;
								}
								goto IL_29b5;
							case 48:
								line8.startPoint = vector8;
								num = 169;
								continue;
							case 411:
								line10.startPoint = vector7;
								num = 91;
								continue;
							case 304:
							{
								clipper.AddPaths(list20, PolyType.ptSubject, closed: true);
								clipper.AddPaths(list21, PolyType.ptClip, closed: true);
								bool flag37 = clipper.Execute(ClipType.ctUnion, list4, PolyFillType.pftEvenOdd, PolyFillType.pftEvenOdd);
								num = 579;
								continue;
							}
							case 167:
							case 308:
								line5.DYIndex = combinateType.DYIndex;
								num34 = 0;
								num = 584;
								continue;
							case 538:
								if (flag3)
								{
									num = 596;
									continue;
								}
								goto case 529;
							case 635:
								if (!flag36)
								{
									line8._IsTCFlag = 4;
									num = 519;
								}
								else
								{
									num = 78;
								}
								continue;
							case 595:
								if (flag35)
								{
									num = 352;
									continue;
								}
								goto case 456;
							case 169:
							case 499:
								flag32 = A_3 == 0;
								num = 322;
								continue;
							case 322:
								if (flag32)
								{
									num = 310;
									continue;
								}
								goto case 209;
							case 328:
								clipper = new Clipper();
								list20 = new List<List<IntPoint>>();
								list21 = new List<List<IntPoint>>();
								num31 = 0;
								num = 420;
								continue;
							case 217:
							case 227:
								flag29 = num30 < list3[num29].Count;
								num = 231;
								continue;
							case 231:
								if (flag29)
								{
									vector5 = new LitMath.Vector2((double)list3[num29][num30].X / ᜏ, (double)list3[num29][num30].Y / ᜏ);
									_1717(vector5.x.ToString(), vector5.y.ToString());
									flag30 = num30 == 0;
									num = 76;
								}
								else
								{
									num = 361;
								}
								continue;
							case 343:
								num = 609;
								continue;
							case 138:
							case 145:
								flag27 = A_3 == 0;
								num = 461;
								continue;
							case 461:
								if (flag27)
								{
									num = 367;
									continue;
								}
								goto case 552;
							case 481:
								num = ((!(_1717(list18) > 0.0)) ? 379 : 178);
								continue;
							case 67:
								flag24 = polySline.color == LitCAD.Colors.Color.FromRGB(0, 0, byte.MaxValue);
								num = 226;
								continue;
							case 226:
								num = (flag24 ? 343 : 466);
								continue;
							case 334:
								list2.Add(list17);
								num = 104;
								continue;
							case 451:
								flag22 = A_5 == 1;
								num = 225;
								continue;
							case 225:
								if (flag22)
								{
									num = 567;
									continue;
								}
								goto case 340;
							case 556:
								num26 = 2;
								num = 638;
								continue;
							case 90:
							case 181:
								num32++;
								num = 478;
								continue;
							case 490:
								list16 = new List<IntPoint>();
								num25 = 0;
								num = 265;
								continue;
							case 63:
								list8 = new List<List<IntPoint>>();
								num = 224;
								continue;
							case 189:
								if (!flag17)
								{
									line6._IsTCFlag = 5;
									num = 676;
								}
								else
								{
									num = 133;
								}
								continue;
							case 204:
							case 392:
							case 441:
								num22++;
								num = 421;
								continue;
							case 396:
								list.Add(line2);
								num21++;
								num = 124;
								continue;
							case 8:
								num = 160;
								continue;
							case 248:
								index = num4;
								num = 518;
								continue;
							case 320:
							case 682:
								flag15 = num20 < list3.Count;
								num = 7;
								continue;
							case 7:
								if (flag15)
								{
									line4 = new Line();
									flag16 = A_3 == 0;
									num = 503;
								}
								else
								{
									num = 674;
								}
								continue;
							case 116:
							case 424:
							case 592:
								num19++;
								num = 603;
								continue;
							case 375:
								list8 = new List<List<IntPoint>>();
								num = 38;
								continue;
							case 381:
							case 585:
								flag14 = num15 < list14.Count;
								num = 256;
								continue;
							case 256:
								if (flag14)
								{
									num11 = double.MaxValue;
									num12 = double.MaxValue;
									num13 = double.MinValue;
									num14 = double.MinValue;
									boundF2 = new boundF();
									enumerator = list14[num15]._vertices.GetEnumerator();
									num = 315;
								}
								else
								{
									num = 144;
								}
								continue;
							case 55:
							case 162:
								line2.DYIndex = polySline.DYIndex;
								num10 = 0;
								num = 238;
								continue;
							case 260:
								line3.endPoint = vector2;
								num = 176;
								continue;
							case 649:
								flag10 = list14[num5].mColor == System.Drawing.Color.FromArgb(255, 0, 255, 255);
								num = 201;
								continue;
							case 201:
								num = (flag10 ? 533 : 496);
								continue;
							case 77:
								num8 = 0;
								list12.Clear();
								list13 = new List<IntPoint>();
								num9 = 0;
								num = 299;
								continue;
							case 188:
								num = 207;
								continue;
							case 207:
								num = ((!(_1717(list10) > 0.0)) ? 465 : 393);
								continue;
							case 464:
							{
								int num6 = 1;
								num = 675;
								continue;
							}
							case 21:
								num = 116;
								continue;
							case 349:
								num = 577;
								continue;
							case 521:
								if (!flag7)
								{
									flag8 = num3 == 1;
									num = 523;
								}
								else
								{
									num = 573;
								}
								continue;
							case 125:
								flag6 = A_5 == 1;
								num = 468;
								continue;
							case 468:
								if (flag6)
								{
									num = 445;
									continue;
								}
								goto case 594;
							case 666:
								num = 661;
								continue;
							case 271:
								if (!flag2)
								{
									flag3 = num2 == 1;
									num = 538;
								}
								else
								{
									num = 232;
								}
								continue;
							case 670:
								num = 424;
								continue;
							case 460:
								num = 540;
								continue;
							case 540:
								break;
								IL_6bfe:
								flag44 = (byte)num50 != 0;
								num = 550;
								continue;
								IL_29b5:
								num = 436;
								continue;
								IL_4b5e:
								num24 = num33;
								flag140 = num72 % 2 == 0;
								num = 578;
								continue;
								IL_0f75:
								num = 404;
								continue;
								IL_70a3:
								num23 = num61;
								num = 481;
								continue;
								IL_37c4:
								flag180 = (byte)num54 != 0;
								num = 620;
								continue;
							}
							break;
						}
					}
					finally
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							default:
								if (enumerator2 != null)
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								enumerator2.Dispose();
								num = 1;
								continue;
							case 1:
								break;
							}
							break;
						}
					}
					num = 9;
					continue;
				}
				break;
			}
		}
	}

	private double _1717(List<PointF> A_0)
	{
		if (true)
		{
		}
		switch (0)
		{
		}
		double result = default;
		bool flag = default;
		while (true)
		{
			double num = 0.0;
			int num2 = 0;
			int num3 = 3;
			while (true)
			{
				switch (num3)
				{
				case 1:
					result = num;
					num3 = 0;
					continue;
				case 3:
				case 4:
					flag = num2 < A_0.Count - 1;
					num3 = 2;
					continue;
				case 2:
					if (!flag)
					{
						num3 = 1;
						continue;
					}
					num += 0.5 * (double)(A_0[num2].X * A_0[num2 + 1].Y - A_0[num2 + 1].X * A_0[num2].Y);
					num2++;
					num3 = 4;
					continue;
				case 0:
					return result;
				}
				break;
			}
		}
	}

	public int _1717(LitMath.Vector2 A_0, LitMath.Vector2 A_1, LitMath.Vector2 A_2)
	{
		switch (0)
		{
		}
		bool flag2 = default;
		int result = default;
		while (true)
		{
			int num = 0;
			double num2 = (A_1.x - A_0.x) * (A_2.y - A_1.y);
			double num3 = (A_1.y - A_0.y) * (A_2.x - A_1.x);
			double num4 = num2 - num3;
			LitMath.Vector2 vector = new LitMath.Vector2(A_0.x - A_2.x, A_0.y - A_2.y);
			LitMath.Vector2 vector2 = new LitMath.Vector2(A_1.x - A_2.x, A_1.y - A_2.y);
			num2 = (A_0.x - A_2.x) * (A_1.y - A_2.y);
			num3 = (A_0.y - A_2.y) * (A_1.x - A_2.x);
			num4 = num2 - num3;
			bool flag = num4 > 0.0;
			int num5 = 1;
			while (true)
			{
				switch (num5)
				{
				case 1:
					if (flag)
					{
						num5 = 3;
						continue;
					}
					flag2 = num4 < 0.0;
					num5 = 2;
					continue;
				case 5:
					num = -1;
					num5 = 4;
					continue;
				case 3:
					num = 1;
					num5 = 7;
					continue;
				case 0:
				case 4:
				case 7:
					result = num;
					num5 = 6;
					continue;
				case 2:
					if (!flag2)
					{
						if (true)
						{
						}
						num = 0;
						num5 = 0;
					}
					else
					{
						num5 = 5;
					}
					continue;
				case 6:
					return result;
				}
				break;
			}
		}
	}

	public void _1719(double A_0)
	{
		int a_ = 14;
		switch (0)
		{
		}
		IEnumerator<Entity> enumerator = default;
		Entity current = default;
		bool flag3 = default;
		bool flag2 = default;
		while (true)
		{
			ᜬ();
			Block block = ᜉ.database.blockTable[Selections.b("㵯ᵱ\u1073፵ᑷ⥹౻ώ\ue37f\ue781", a_)] as Block;
			bool flag = block != null;
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (flag)
					{
						num = 2;
						continue;
					}
					goto case 1;
				case 5:
					try
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								num = 7;
								continue;
							case 7:
								if (!enumerator.MoveNext())
								{
									num = 5;
									continue;
								}
								current = enumerator.Current;
								flag3 = ᜉ.selections.IsObjectSelected(current.id);
								num = 2;
								continue;
							case 4:
							{
								LitMath.Vector2 startPnt = new LitMath.Vector2((current.bounding.left + current.bounding.right) / 2.0, (current.bounding.top + current.bounding.bottom) / 2.0);
								double num2 = (current.bounding.left + current.bounding.right) / 2.0;
								double num3 = (current.bounding.top + current.bounding.bottom) / 2.0;
								double x = num2 + 1.0;
								double y = num3;
								Matrix3 transform = global::ᜅ.ᜀ(new Line2(endPnt: new LitMath.Vector2(x, y), startPnt: startPnt), A_0);
								current.TransformBy(transform);
								num = 1;
								continue;
							}
							case 2:
								if (flag3)
								{
									num = 4;
									continue;
								}
								goto case 1;
							case 1:
								num = 3;
								continue;
							case 5:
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
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								if (enumerator != null)
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								enumerator.Dispose();
								num = 1;
								continue;
							case 1:
								break;
							}
							break;
						}
					}
					num = 3;
					continue;
				case 2:
					flag2 = ᜉ.selections.Count > 0;
					num = 0;
					continue;
				case 0:
					if (flag2)
					{
						num = 4;
						continue;
					}
					goto case 3;
				case 3:
					num = 1;
					continue;
				case 4:
					enumerator = block.GetEnumerator();
					if (true)
					{
					}
					num = 5;
					continue;
				case 1:
					_171A(A_0: true);
					return;
				}
				break;
			}
		}
	}

	public void ᜪ()
	{
		if (true)
		{
		}
		this.m__171E = 1.0;
		this.m__171D = 1f;
		ᜏ = 100.0;
		this.m__171B.Set(0.0, 0.0);
		ᜎ.ᜀ(ᜌ.MachineSizeX, ᜌ.MachineSizeY);
		_171A(A_0: true);
	}

	public void _171A(int A_0)
	{
		int a_ = 9;
		switch (0)
		{
		}
		bool flag7 = default;
		LitMath.Vector2 translation = default;
		double num4 = default;
		double num2 = default;
		double num5 = default;
		double num3 = default;
		IEnumerator<Entity> enumerator2 = default;
		Entity current2 = default;
		bool flag6 = default;
		bool flag4 = default;
		Entity current = default;
		IEnumerator<Entity> enumerator = default;
		int num6 = default;
		bool flag5 = default;
		bool flag3 = default;
		bool flag2 = default;
		while (true)
		{
			ᜬ();
			Block block = ᜉ.database.blockTable[Selections.b("♪ɬ୮ᑰὲ♴ݶᡸ\u187a\u187c", a_)] as Block;
			bool flag = block != null;
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (flag)
					{
						num = 1;
						continue;
					}
					goto case 3;
				case 0:
					try
					{
						num = 4;
						while (true)
						{
							switch (num)
							{
							case 5:
								if (!flag7)
								{
									translation = new LitMath.Vector2((double)(ᜌ.MachineSizeX / 2) - (num4 + num2) / 2.0, (double)(ᜌ.MachineSizeY / 2) - (num5 + num3) / 2.0);
									num = 7;
								}
								else
								{
									num = 0;
								}
								continue;
							default:
								num = 6;
								continue;
							case 6:
								if (enumerator2.MoveNext())
								{
									current2 = enumerator2.Current;
									flag7 = A_0 == 0;
									num = 5;
								}
								else
								{
									num = 8;
								}
								continue;
							case 3:
							case 7:
								current2.Translate(translation);
								num = 1;
								continue;
							case 0:
								translation = new LitMath.Vector2(0.0 - num2, 0.0 - num3);
								num = 3;
								continue;
							case 8:
								num = 2;
								continue;
							case 2:
								break;
							}
							break;
						}
					}
					finally
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							default:
								if (enumerator2 != null)
								{
									num = 1;
									continue;
								}
								break;
							case 1:
								enumerator2.Dispose();
								num = 0;
								continue;
							case 0:
								break;
							}
							break;
						}
					}
					num = 3;
					continue;
				case 2:
					try
					{
						num = 14;
						while (true)
						{
							switch (num)
							{
							case 13:
								if (flag6)
								{
									num = 2;
									continue;
								}
								flag4 = num2 > current.bounding.left;
								num = 20;
								continue;
							case 7:
								num2 = current.bounding.left;
								num = 1;
								continue;
							case 20:
								if (flag4)
								{
									num = 7;
									continue;
								}
								goto case 1;
							case 0:
								num4 = current.bounding.right;
								num = 17;
								continue;
							default:
								num = 19;
								continue;
							case 19:
								if (enumerator.MoveNext())
								{
									current = enumerator.Current;
									flag6 = num6 == 0;
									num = 13;
								}
								else
								{
									num = 9;
								}
								continue;
							case 4:
								num = 12;
								continue;
							case 17:
								flag5 = num3 > current.bounding.bottom;
								num = 16;
								continue;
							case 16:
								if (flag5)
								{
									num = 18;
									continue;
								}
								goto case 8;
							case 18:
								num3 = current.bounding.bottom;
								num = 8;
								continue;
							case 5:
								num5 = current.bounding.top;
								num = 4;
								continue;
							case 1:
								flag3 = num4 < current.bounding.right;
								num = 10;
								continue;
							case 10:
								if (flag3)
								{
									num = 0;
									continue;
								}
								goto case 17;
							case 2:
								num6++;
								num2 = current.bounding.left;
								num3 = current.bounding.bottom;
								num4 = current.bounding.right;
								num5 = current.bounding.top;
								num = 6;
								continue;
							case 6:
							case 12:
								num = 15;
								continue;
							case 8:
								flag2 = num5 < current.bounding.top;
								num = 3;
								continue;
							case 3:
								if (flag2)
								{
									num = 5;
									continue;
								}
								goto case 4;
							case 9:
								num = 11;
								continue;
							case 11:
								break;
							}
							break;
						}
					}
					finally
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								if (enumerator != null)
								{
									num = 1;
									continue;
								}
								break;
							case 1:
								enumerator.Dispose();
								num = 2;
								continue;
							case 2:
								break;
							}
							break;
						}
					}
					enumerator2 = block.GetEnumerator();
					if (true)
					{
					}
					num = 0;
					continue;
				case 1:
				{
					num2 = 0.0;
					num3 = 0.0;
					num4 = 0.0;
					num5 = 0.0;
					num6 = 0;
					CombinateType combinateType = new CombinateType();
					enumerator = block.GetEnumerator();
					num = 2;
					continue;
				}
				case 3:
					_171A(A_0: true);
					_1738().ᜂ();
					return;
				}
				break;
			}
		}
	}

	public void _1719(int A_0)
	{
		int a_ = 1;
		switch (0)
		{
		}
		IEnumerator<Entity> enumerator = default;
		double num4 = default;
		double num3 = default;
		double num5 = default;
		double num2 = default;
		int num6 = default;
		bool flag8 = default;
		IEnumerator<Entity> enumerator2 = default;
		Entity current2 = default;
		bool flag10 = default;
		LitMath.Vector2 translation = default;
		bool flag9 = default;
		bool flag5 = default;
		Entity current = default;
		bool flag3 = default;
		bool flag7 = default;
		bool flag6 = default;
		bool flag4 = default;
		bool flag2 = default;
		while (true)
		{
			ᜬ();
			Block block = ᜉ.database.blockTable[Selections.b("\u2e62\u0a64\u0366౨ݪ㹬Ὦၰ\u1072\u1074", a_)] as Block;
			bool flag = block != null;
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (flag)
					{
						num = 7;
						continue;
					}
					return;
				case 3:
				{
					CombinateType combinateType = new CombinateType();
					enumerator = block.GetEnumerator();
					num = 4;
					continue;
				}
				case 7:
					if (true)
					{
					}
					num4 = 0.0;
					num3 = 0.0;
					num5 = 0.0;
					num2 = 0.0;
					num6 = 0;
					flag8 = ᜉ.selections.Count > 0;
					num = 6;
					continue;
				case 6:
					if (flag8)
					{
						num = 3;
						continue;
					}
					goto case 0;
				case 1:
					try
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								num = 5;
								continue;
							case 5:
								if (!enumerator2.MoveNext())
								{
									num = 3;
									continue;
								}
								current2 = enumerator2.Current;
								flag10 = ᜉ.selections.IsObjectSelected(current2.id);
								num = 11;
								continue;
							case 8:
								num = 10;
								continue;
							case 7:
								translation = new LitMath.Vector2(0.0 - num4, 0.0 - num3);
								num = 6;
								continue;
							case 11:
								if (flag10)
								{
									num = 2;
									continue;
								}
								goto case 8;
							case 2:
								flag9 = A_0 == 0;
								num = 4;
								continue;
							case 4:
								if (flag9)
								{
									num = 7;
									continue;
								}
								translation = new LitMath.Vector2((double)(ᜌ.MachineSizeX / 2) - (num5 + num4) / 2.0, (double)(ᜌ.MachineSizeY / 2) - (num2 + num3) / 2.0);
								num = 0;
								continue;
							case 0:
							case 6:
								current2.Translate(translation);
								num = 8;
								continue;
							case 3:
								num = 9;
								continue;
							case 9:
								break;
							}
							break;
						}
					}
					finally
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								if (enumerator2 != null)
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								enumerator2.Dispose();
								num = 0;
								continue;
							case 0:
								break;
							}
							break;
						}
					}
					num = 0;
					continue;
				case 0:
					_171A(A_0: true);
					_1738().ᜂ();
					num = 2;
					continue;
				case 2:
					return;
				case 4:
					try
					{
						num = 9;
						while (true)
						{
							switch (num)
							{
							case 3:
								num = 1;
								continue;
							case 12:
								num = 6;
								continue;
							case 13:
								flag5 = num5 < current.bounding.right;
								num = 14;
								continue;
							case 14:
								if (flag5)
								{
									num = 7;
									continue;
								}
								goto case 8;
							case 20:
								num4 = current.bounding.left;
								num = 13;
								continue;
							case 23:
								flag3 = num2 < current.bounding.top;
								num = 21;
								continue;
							case 21:
								if (flag3)
								{
									num = 16;
									continue;
								}
								goto case 12;
							case 4:
								if (flag7)
								{
									num = 20;
									continue;
								}
								goto case 13;
							case 15:
								flag6 = num6 == 0;
								num = 5;
								continue;
							case 5:
								if (!flag6)
								{
									flag7 = num4 > current.bounding.left;
									num = 4;
								}
								else
								{
									num = 18;
								}
								continue;
							case 6:
							case 10:
								num = 3;
								continue;
							case 18:
								num6++;
								num4 = current.bounding.left;
								num3 = current.bounding.bottom;
								num5 = current.bounding.right;
								num2 = current.bounding.top;
								num = 10;
								continue;
							case 7:
								num5 = current.bounding.right;
								num = 8;
								continue;
							case 8:
								flag4 = num3 > current.bounding.bottom;
								num = 17;
								continue;
							case 17:
								if (flag4)
								{
									num = 0;
									continue;
								}
								goto case 23;
							case 16:
								num2 = current.bounding.top;
								num = 12;
								continue;
							case 11:
								if (flag2)
								{
									num = 15;
									continue;
								}
								goto case 3;
							case 0:
								num3 = current.bounding.bottom;
								num = 23;
								continue;
							default:
								num = 2;
								continue;
							case 2:
								if (enumerator.MoveNext())
								{
									current = enumerator.Current;
									flag2 = ᜉ.selections.IsObjectSelected(current.id);
									num = 11;
								}
								else
								{
									num = 22;
								}
								continue;
							case 22:
								num = 19;
								continue;
							case 19:
								break;
							}
							break;
						}
					}
					finally
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								if (enumerator != null)
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								enumerator.Dispose();
								num = 1;
								continue;
							case 1:
								break;
							}
							break;
						}
					}
					enumerator2 = block.GetEnumerator();
					num = 1;
					continue;
				}
				break;
			}
		}
	}

	public void _1732()
	{
		int a_ = 1;
		switch (0)
		{
		}
		DBObject dBObject = default;
		IEnumerator<Selection> enumerator = default;
		bool flag16 = default;
		bool flag3 = default;
		List<Entity> list = default;
		bool flag10 = default;
		int num5 = default;
		CombinateType combinateType = default;
		int num4 = default;
		PolySline polySline = default;
		CombinateData lXPoint = default;
		bool flag13 = default;
		bool flag5 = default;
		bool flag12 = default;
		int numberOfVertices = default;
		bool flag15 = default;
		List<double> knotVect = default;
		int num3 = default;
		bool flag11 = default;
		int num6 = default;
		Polyline polyline = default;
		bool flag8 = default;
		bool flag7 = default;
		bool flag14 = default;
		Entity current = default;
		bool flag9 = default;
		IEnumerator<Entity> enumerator2 = default;
		bool flag6 = default;
		int num2 = default;
		bool flag4 = default;
		bool flag2 = default;
		while (true)
		{
			ᜬ();
			Block block = ᜉ.database.blockTable[Selections.b("\u2e62\u0a64\u0366౨ݪ㹬Ὦၰ\u1072\u1074", a_)] as Block;
			bool flag = block != null;
			int num = 11;
			while (true)
			{
				switch (num)
				{
				case 11:
					if (flag)
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					try
					{
						num = 11;
						while (true)
						{
							int num7;
							switch (num)
							{
							case 7:
								num = 6;
								continue;
							case 6:
								num7 = ((dBObject is Entity) ? 1 : 0);
								goto IL_0149;
							case 2:
								num7 = 0;
								goto IL_0149;
							default:
								num = 8;
								continue;
							case 8:
							{
								if (!enumerator.MoveNext())
								{
									num = 10;
									continue;
								}
								Selection current2 = enumerator.Current;
								dBObject = ᜉ.database.GetObject(current2.objectId);
								num = 9;
								continue;
							}
							case 3:
								num = 5;
								continue;
							case 1:
								if (flag16)
								{
									num = 4;
									continue;
								}
								goto case 3;
							case 9:
								num = ((dBObject != null) ? 7 : 2);
								continue;
							case 4:
							{
								Entity entity = dBObject as Entity;
								entity.Erase();
								num = 3;
								continue;
							}
							case 10:
								num = 0;
								continue;
							case 0:
								break;
								IL_0149:
								flag16 = (byte)num7 != 0;
								num = 1;
								continue;
							}
							break;
						}
					}
					finally
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								if (enumerator != null)
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								enumerator.Dispose();
								num = 1;
								continue;
							case 1:
								break;
							}
							break;
						}
					}
					num = 3;
					continue;
				case 13:
					flag3 = list.Count > 0;
					num = 4;
					continue;
				case 4:
					if (flag3)
					{
						num = 0;
						continue;
					}
					goto case 3;
				case 14:
					try
					{
						num = 20;
						while (true)
						{
							switch (num)
							{
							case 17:
							case 37:
								flag10 = num5 < combinateType.GetLXPointCount(num4);
								num = 31;
								continue;
							case 31:
								if (!flag10)
								{
									num = 41;
									continue;
								}
								polySline.AddVertexAt(num5, lXPoint._vertices[num5]);
								num5++;
								num = 17;
								continue;
							case 34:
								if (flag13)
								{
									num = 10;
									continue;
								}
								flag5 = lXPoint.PointTyte == 4;
								num = 0;
								continue;
							case 8:
							case 39:
								flag12 = num4 < numberOfVertices;
								num = 7;
								continue;
							case 7:
								if (!flag12)
								{
									num = 21;
									continue;
								}
								lXPoint = combinateType.GetLXPoint(num4);
								flag15 = lXPoint.PointTyte == 0;
								num = 23;
								continue;
							case 41:
								knotVect = combinateType.GetKnotVect(num4);
								num3 = 0;
								num = 2;
								continue;
							case 10:
								polySline = new PolySline();
								num5 = 0;
								num = 37;
								continue;
							case 11:
							case 30:
								flag11 = num6 < combinateType.GetLXPointCount(num4);
								num = 40;
								continue;
							case 40:
								if (!flag11)
								{
									num = 35;
									continue;
								}
								polyline.AddVertexAt(num6, lXPoint._vertices[num6]);
								num6++;
								num = 11;
								continue;
							case 18:
								if (flag8)
								{
									num = 3;
									continue;
								}
								goto case 1;
							case 2:
							case 6:
								flag7 = num3 < combinateType.GetKnotCount(num4);
								num = 13;
								continue;
							case 13:
								if (!flag7)
								{
									num = 15;
									continue;
								}
								polySline.AddKnotVertexAt(knotVect[num3]);
								num3++;
								num = 6;
								continue;
							case 5:
							case 19:
							case 25:
							case 29:
							case 32:
								num4++;
								num = 39;
								continue;
							case 15:
								polySline.StartPIndex = lXPoint.nStartP;
								polySline.DYIndex = lXPoint.nDYIndex;
								polySline.color = LitCAD.Colors.Color.FromRGB(lXPoint.mColor.R, lXPoint.mColor.G, lXPoint.mColor.B);
								list.Add(polySline);
								num = 5;
								continue;
							case 24:
								num = 1;
								continue;
							case 23:
								if (!flag15)
								{
									flag13 = lXPoint.PointTyte == 5;
									num = 34;
								}
								else
								{
									num = 27;
								}
								continue;
							case 3:
								flag14 = current is CombinateType;
								num = 16;
								continue;
							case 16:
								if (flag14)
								{
									num = 9;
									continue;
								}
								goto case 24;
							case 1:
								num = 22;
								continue;
							case 27:
							{
								Line line = new Line();
								line.startPoint = lXPoint._vertices[0];
								line.endPoint = lXPoint._vertices[1];
								line.color = LitCAD.Colors.Color.FromRGB(lXPoint.mColor.R, lXPoint.mColor.G, lXPoint.mColor.B);
								line.DYIndex = lXPoint.nDYIndex;
								list.Add(line);
								num = 29;
								continue;
							}
							case 38:
							{
								Circle circle = new Circle();
								circle.center = lXPoint._vertices[0];
								circle.radius = lXPoint.radius;
								circle.color = LitCAD.Colors.Color.FromRGB(lXPoint.mColor.R, lXPoint.mColor.G, lXPoint.mColor.B);
								list.Add(circle);
								num = 32;
								continue;
							}
							case 9:
								combinateType = (CombinateType)current;
								numberOfVertices = combinateType.NumberOfVertices;
								num4 = 0;
								num = 8;
								continue;
							case 14:
								polyline = new Polyline();
								num6 = 0;
								num = 30;
								continue;
							case 12:
								if (flag9)
								{
									num = 38;
									continue;
								}
								goto case 5;
							case 35:
								polyline.DYIndex = lXPoint.nDYIndex;
								polyline.color = LitCAD.Colors.Color.FromRGB(lXPoint.mColor.R, lXPoint.mColor.G, lXPoint.mColor.B);
								list.Add(polyline);
								num = 19;
								continue;
							default:
								num = 33;
								continue;
							case 33:
								if (enumerator2.MoveNext())
								{
									current = enumerator2.Current;
									flag8 = ᜉ.selections.IsObjectSelected(current.id);
									num = 18;
								}
								else
								{
									num = 28;
								}
								continue;
							case 36:
							{
								Arc arc = new Arc();
								arc.center = lXPoint._vertices[0];
								arc.startAngle = lXPoint.startAngle;
								arc.endAngle = lXPoint.endAngle;
								arc.radius = lXPoint.radius;
								arc.DYIndex = lXPoint.nDYIndex;
								arc.color = LitCAD.Colors.Color.FromRGB(lXPoint.mColor.R, lXPoint.mColor.G, lXPoint.mColor.B);
								list.Add(arc);
								num = 25;
								continue;
							}
							case 21:
								num = 24;
								continue;
							case 26:
								if (!flag6)
								{
									flag9 = lXPoint.PointTyte == 1;
									num = 12;
								}
								else
								{
									num = 36;
								}
								continue;
							case 0:
								if (!flag5)
								{
									flag6 = lXPoint.PointTyte == 2;
									num = 26;
								}
								else
								{
									num = 14;
								}
								continue;
							case 28:
								num = 4;
								continue;
							case 4:
								break;
							}
							break;
						}
					}
					finally
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							default:
								if (enumerator2 != null)
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								enumerator2.Dispose();
								num = 1;
								continue;
							case 1:
								break;
							}
							break;
						}
					}
					num2 = 0;
					num = 12;
					continue;
				case 9:
					list = new List<Entity>();
					enumerator2 = block.GetEnumerator();
					num = 14;
					continue;
				case 5:
					num = 6;
					continue;
				case 6:
					return;
				case 10:
				case 12:
					flag4 = num2 < list.Count;
					num = 8;
					continue;
				case 8:
					if (true)
					{
					}
					if (!flag4)
					{
						num = 13;
						continue;
					}
					block.AppendEntity(list[num2]);
					num2++;
					num = 10;
					continue;
				case 3:
					ᜉ.selections.Clear();
					num = 5;
					continue;
				case 0:
					enumerator = ᜉ.selections.GetEnumerator();
					num = 1;
					continue;
				case 2:
					flag2 = ᜉ.selections.Count > 0;
					num = 7;
					continue;
				case 7:
					if (flag2)
					{
						num = 9;
						continue;
					}
					goto case 5;
				}
				break;
			}
		}
	}

	public void _1718(double A_0, double A_1)
	{
		int a_ = 0;
		switch (0)
		{
		}
		IEnumerator<Entity> enumerator = default;
		bool flag4 = default;
		int num2 = default;
		List<Entity> list = default;
		bool flag3 = default;
		Entity current = default;
		bool flag2 = default;
		while (true)
		{
			Block block = ᜉ.database.blockTable[Selections.b("⽡\u0b63ɥ൧٩㽫ṭᅯᅱᅳ", a_)] as Block;
			bool flag = block != null;
			int num = 10;
			while (true)
			{
				switch (num)
				{
				case 10:
					if (flag)
					{
						num = 9;
						continue;
					}
					return;
				case 0:
					enumerator = block.GetEnumerator();
					num = 4;
					continue;
				case 6:
				case 8:
					if (true)
					{
					}
					flag4 = num2 < list.Count;
					num = 5;
					continue;
				case 5:
					if (flag4)
					{
						block.AppendEntity(list[num2]);
						num2++;
						num = 8;
					}
					else
					{
						num = 1;
					}
					continue;
				case 9:
					list = new List<Entity>();
					flag3 = ᜉ.selections.Count > 0;
					num = 3;
					continue;
				case 3:
					if (flag3)
					{
						num = 0;
						continue;
					}
					goto case 2;
				case 2:
					num2 = 0;
					num = 6;
					continue;
				case 1:
					num = 7;
					continue;
				case 7:
					return;
				case 4:
					try
					{
						num = 3;
						while (true)
						{
							switch (num)
							{
							default:
								num = 2;
								continue;
							case 2:
								if (!enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								current = enumerator.Current;
								flag2 = ᜉ.selections.IsObjectSelected(current.id);
								num = 7;
								continue;
							case 4:
								num = 5;
								continue;
							case 7:
								if (flag2)
								{
									num = 1;
									continue;
								}
								goto case 4;
							case 1:
							{
								A_0 = 1.2;
								A_1 = 1.2;
								Entity entity = current.Clone() as Entity;
								entity.Scale(1.2, 1.2, entity.bounding.center);
								list.Add(entity);
								num = 4;
								continue;
							}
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
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								if (enumerator != null)
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								enumerator.Dispose();
								num = 1;
								continue;
							case 1:
								break;
							}
							break;
						}
					}
					num = 2;
					continue;
				}
				break;
			}
		}
	}

	public void _1717(ref WorkData A_0)
	{
		int a_ = 15;
		switch (0)
		{
		}
		int num7 = default;
		int num15 = default;
		bool flag29 = default;
		Polyline polyline = default;
		bool flag19 = default;
		bool flag40 = default;
		List<CombinateData> polylineAV = default;
		int num9 = default;
		bool flag12 = default;
		bool flag17 = default;
		bool flag18 = default;
		Entity current = default;
		OutPutG.GroupPoint groupPoint9 = default;
		bool flag49 = default;
		PolySline polySline = default;
		bool flag47 = default;
		List<OutPutG.GroupPoint> list4 = default;
		bool flag39 = default;
		int num21 = default;
		OutPutG.GroupPoint groupPoint = default;
		bool flag28 = default;
		bool flag11 = default;
		int num12 = default;
		OutPutG.GroupPoint groupPoint2 = default;
		OutPutG.GroupPoint groupPoint3 = default;
		List<OutPutG.GroupPoint> A_1 = default;
		bool flag9 = default;
		bool flag13 = default;
		bool flag48 = default;
		bool flag33 = default;
		bool flag46 = default;
		int num16 = default;
		bool flag21 = default;
		List<OutPutG.GroupPoint> list5 = default;
		OutPutG.GroupPoint groupPoint8 = default;
		OutPutG.cncPoint cncPoint7 = default;
		OutPutG.cncPoint cncPoint6 = default;
		Line line = default;
		bool flag24 = default;
		bool flag42 = default;
		bool flag37 = default;
		int num13 = default;
		bool flag27 = default;
		List<OutPutG.GroupPoint> list6 = default;
		int num8 = default;
		int num11 = default;
		int num20 = default;
		IEnumerator<Entity> enumerator = default;
		bool flag3 = default;
		bool flag26 = default;
		List<OutPutG.GroupPoint> A_2 = default;
		int num18 = default;
		bool flag15 = default;
		bool flag16 = default;
		OutPutG.GroupPoint groupPoint5 = default;
		bool flag10 = default;
		bool flag7 = default;
		Bounding bounding = default;
		bool flag23 = default;
		bool flag52 = default;
		bool flag32 = default;
		bool flag51 = default;
		bool flag50 = default;
		int num10 = default;
		OutPutG.GroupPoint groupPoint4 = default;
		bool flag45 = default;
		bool flag44 = default;
		List<OutPutG.GroupPoint> list10 = default;
		bool flag4 = default;
		int num3 = default;
		bool flag43 = default;
		OutPutG.cncPoint cncPoint9 = default;
		bool flag41 = default;
		bool flag38 = default;
		bool flag36 = default;
		List<OutPutG.GroupPoint> list9 = default;
		bool flag35 = default;
		int num6 = default;
		bool flag34 = default;
		int num5 = default;
		bool flag31 = default;
		bool flag30 = default;
		bool flag25 = default;
		OutPutG.GroupPoint groupPoint6 = default;
		List<double> a_2 = default;
		List<OutPutG.GroupPoint> list3 = default;
		int num14 = default;
		bool flag22 = default;
		bool flag20 = default;
		bool flag14 = default;
		bool flag8 = default;
		bool flag6 = default;
		bool flag5 = default;
		bool flag2 = default;
		while (true)
		{
			Block block = ᜉ.database.blockTable[Selections.b("㱰ᱲᅴቶᕸ⡺ർṾ\ue280\ue682", a_)] as Block;
			double num = 0.2;
			bool flag = block != null;
			int num2 = 1;
			while (true)
			{
				switch (num2)
				{
				case 1:
					if (flag)
					{
						num2 = 3;
						continue;
					}
					return;
				case 0:
					try
					{
						num2 = 60;
						while (true)
						{
							int num19;
							int num4;
							int num17;
							switch (num2)
							{
							case 123:
								num7 = num15;
								num2 = 24;
								continue;
							case 118:
								flag29 = polyline.color == LitCAD.Colors.Color.FromRGB(0, byte.MaxValue, 0);
								num2 = 89;
								continue;
							case 89:
								if (flag29)
								{
									num2 = 105;
									continue;
								}
								flag19 = polyline.color == LitCAD.Colors.Color.FromRGB(0, 0, byte.MaxValue);
								num2 = 149;
								continue;
							case 172:
								num2 = 146;
								continue;
							case 22:
								flag40 = polylineAV[num9].mColor == System.Drawing.Color.FromArgb(0, 255, 0);
								num2 = 117;
								continue;
							case 117:
								if (flag40)
								{
									num2 = 125;
									continue;
								}
								flag12 = polylineAV[num9].mColor == System.Drawing.Color.FromArgb(0, 0, 255);
								num2 = 138;
								continue;
							case 83:
								if (flag17)
								{
									num2 = 103;
									continue;
								}
								flag18 = current is Polyline;
								num2 = 8;
								continue;
							case 186:
								groupPoint9.nTCFlag = 6;
								num2 = 87;
								continue;
							case 26:
								flag49 = polySline.color == LitCAD.Colors.Color.FromRGB(0, byte.MaxValue, 0);
								num2 = 154;
								continue;
							case 154:
								if (flag49)
								{
									num2 = 64;
									continue;
								}
								flag47 = polySline.color == LitCAD.Colors.Color.FromRGB(0, 0, byte.MaxValue);
								num2 = 62;
								continue;
							case 160:
								A_0.pageVectorNOW.Add(list4[0]);
								num2 = 111;
								continue;
							case 4:
							case 63:
								flag39 = num21 < polylineAV[num9]._vertices.Count;
								num2 = 17;
								continue;
							case 17:
							{
								if (!flag39)
								{
									num2 = 169;
									continue;
								}
								OutPutG.cncPoint cncPoint11 = new OutPutG.cncPoint();
								cncPoint11.X = polylineAV[num9]._vertices[num21].x;
								cncPoint11.Y = polylineAV[num9]._vertices[num21].y;
								groupPoint.Points.Add(cncPoint11);
								num21++;
								num2 = 4;
								continue;
							}
							case 77:
								flag28 = polySline.color == LitCAD.Colors.Color.FromRGB(0, byte.MaxValue, byte.MaxValue);
								num2 = 95;
								continue;
							case 95:
								if (flag28)
								{
									num2 = 35;
									continue;
								}
								goto case 52;
							case 73:
							case 119:
								flag11 = num12 < polylineAV[num9]._vertices.Count;
								num2 = 135;
								continue;
							case 135:
							{
								if (!flag11)
								{
									num2 = 22;
									continue;
								}
								OutPutG.cncPoint cncPoint4 = new OutPutG.cncPoint();
								cncPoint4.X = polylineAV[num9]._vertices[num12].x;
								cncPoint4.Y = polylineAV[num9]._vertices[num12].y;
								groupPoint2.Points.Add(cncPoint4);
								num12++;
								num2 = 73;
								continue;
							}
							case 66:
								groupPoint3.Selected = A_1[0].Selected;
								groupPoint3.nDYIndex = polylineAV[num9].nDYIndex;
								groupPoint3.IndividualPoints = polylineAV[num9].IndividualPoints;
								flag9 = polylineAV[num9].mColor == System.Drawing.Color.FromArgb(0, 255, 0);
								num2 = 48;
								continue;
							case 48:
								if (flag9)
								{
									num2 = 142;
									continue;
								}
								flag13 = polylineAV[num9].mColor == System.Drawing.Color.FromArgb(0, 0, 255);
								num2 = 47;
								continue;
							case 112:
							case 184:
								A_0.pageVectorNOW.Add(groupPoint2);
								num2 = 129;
								continue;
							case 130:
							case 139:
								A_0.pageVectorNOW.Add(groupPoint);
								num2 = 58;
								continue;
							case 37:
								if (flag48)
								{
									num2 = 178;
									continue;
								}
								flag33 = current is CombinateType;
								num2 = 70;
								continue;
							case 51:
							case 174:
								flag46 = num16 < polyline.NumberOfVertices;
								num2 = 109;
								continue;
							case 109:
							{
								if (!flag46)
								{
									num2 = 118;
									continue;
								}
								OutPutG.cncPoint cncPoint12 = new OutPutG.cncPoint();
								cncPoint12.X = polyline.GetPointAt(num16).x;
								cncPoint12.Y = polyline.GetPointAt(num16).y;
								groupPoint9.Points.Add(cncPoint12);
								flag21 = polyline.color == LitCAD.Colors.Color.FromRGB(0, byte.MaxValue, byte.MaxValue);
								num2 = 27;
								continue;
							}
							case 147:
							{
								list5.Add(groupPoint8);
								List<double> list13 = new List<double>();
								list13 = polylineAV[num9].knot;
								cncPoint7 = list5[0].Points[polylineAV[num9].nStartP];
								_1717(list5, list13, ref A_1);
								num7 = 0;
								num15 = 0;
								num2 = 69;
								continue;
							}
							case 150:
								groupPoint2.nTCFlag = 6;
								num2 = 185;
								continue;
							case 114:
								num19 = 0;
								goto IL_133f;
							case 34:
								polylineAV[num9].mColor = System.Drawing.Color.FromArgb(0, 0, 100);
								num2 = 172;
								continue;
							case 183:
								cncPoint6.X = line.startPoint.x;
								cncPoint6.Y = line.startPoint.y;
								num2 = 134;
								continue;
							case 76:
								if (flag24)
								{
									num2 = 99;
									continue;
								}
								flag42 = polylineAV[num9].PointTyte == 5;
								num2 = 179;
								continue;
							case 125:
								groupPoint2.nTCFlag = 3;
								num2 = 74;
								continue;
							case 46:
							case 141:
								flag37 = num13 < 2;
								num2 = 175;
								continue;
							case 175:
								if (!flag37)
								{
									num2 = 113;
									continue;
								}
								cncPoint6 = new OutPutG.cncPoint();
								flag27 = num13 == 0;
								num2 = 181;
								continue;
							case 57:
								list6[0].Selected = true;
								num2 = 6;
								continue;
							case 24:
							case 29:
								groupPoint3 = new OutPutG.GroupPoint();
								num8 = num7;
								num2 = 28;
								continue;
							case 96:
								num2 = 168;
								continue;
							case 92:
								num11 = num20;
								num2 = 72;
								continue;
							default:
								num2 = 157;
								continue;
							case 157:
								if (!enumerator.MoveNext())
								{
									num2 = 144;
									continue;
								}
								current = enumerator.Current;
								flag3 = ᜉ.selections.IsObjectSelected(current.id);
								num2 = 55;
								continue;
							case 33:
							case 75:
								flag26 = num20 < A_2[0].Points.Count;
								num2 = 67;
								continue;
							case 67:
								num2 = (flag26 ? 151 : 132);
								continue;
							case 39:
								list5 = new List<OutPutG.GroupPoint>();
								A_1 = new List<OutPutG.GroupPoint>();
								list6 = new List<OutPutG.GroupPoint>();
								groupPoint8 = new OutPutG.GroupPoint();
								num18 = 0;
								num2 = 20;
								continue;
							case 25:
								num2 = 80;
								continue;
							case 164:
								current.color = LitCAD.Colors.Color.FromRGB(0, 0, 100);
								num2 = 50;
								continue;
							case 27:
								if (flag21)
								{
									num2 = 71;
									continue;
								}
								goto case 110;
							case 180:
								num2 = 161;
								continue;
							case 171:
								if (flag15)
								{
									num2 = 107;
									continue;
								}
								flag16 = polylineAV[num9].PointTyte == 3;
								num2 = 152;
								continue;
							case 107:
								num2 = 45;
								continue;
							case 113:
								groupPoint5.nDYIndex = line.DYIndex;
								groupPoint5.nTCFlag = line._IsTCFlag;
								A_0.pageVectorNOW.Add(groupPoint5);
								line.nIsWorkOver = 1;
								flag10 = line.color == LitCAD.Colors.Color.FromRGB(0, 0, 0);
								num2 = 137;
								continue;
							case 137:
								if (flag10)
								{
									num2 = 54;
									continue;
								}
								goto case 31;
							case 42:
								flag7 = polylineAV[num9].mColor == System.Drawing.Color.FromArgb(0, 0, 0);
								num2 = 145;
								continue;
							case 145:
								if (flag7)
								{
									num2 = 34;
									continue;
								}
								goto case 172;
							case 124:
								num2 = 7;
								continue;
							case 116:
								groupPoint2.Selected = true;
								num2 = 112;
								continue;
							case 78:
								bounding = current.bounding;
								num2 = 155;
								continue;
							case 155:
								num4 = ((bounding.bottom < 0.0) ? 1 : 0);
								goto IL_1229;
							case 94:
								if (flag23)
								{
									num2 = 59;
									continue;
								}
								goto case 19;
							case 179:
								if (flag42)
								{
									num2 = 39;
									continue;
								}
								goto case 45;
							case 108:
							{
								List<OutPutG.GroupPoint> list14 = new List<OutPutG.GroupPoint>();
								List<OutPutG.GroupPoint> list15 = new List<OutPutG.GroupPoint>();
								groupPoint2 = new OutPutG.GroupPoint();
								num12 = 0;
								num2 = 119;
								continue;
							}
							case 166:
								if (flag52)
								{
									num2 = 108;
									continue;
								}
								flag32 = polylineAV[num9].PointTyte == 1;
								num2 = 115;
								continue;
							case 45:
							case 58:
							case 129:
							case 146:
							case 161:
							case 177:
								num9++;
								num2 = 44;
								continue;
							case 44:
							case 100:
								flag51 = num9 < polylineAV.Count;
								num2 = 3;
								continue;
							case 3:
								if (flag51)
								{
									flag52 = polylineAV[num9].PointTyte == 0;
									num2 = 166;
								}
								else
								{
									num2 = 96;
								}
								continue;
							case 43:
							case 127:
								flag50 = num10 < A_2[0].Points.Count;
								num2 = 91;
								continue;
							case 91:
							{
								if (!flag50)
								{
									num2 = 18;
									continue;
								}
								OutPutG.cncPoint cncPoint13 = new OutPutG.cncPoint();
								cncPoint13.X = A_2[0].Points[num10].X;
								cncPoint13.Y = A_2[0].Points[num10].Y;
								groupPoint4.Points.Add(cncPoint13);
								num10++;
								num2 = 127;
								continue;
							}
							case 8:
								if (!flag18)
								{
									flag48 = current is PolySline;
									num2 = 37;
								}
								else
								{
									num2 = 41;
								}
								continue;
							case 62:
								if (flag47)
								{
									num2 = 165;
									continue;
								}
								goto case 9;
							case 59:
								groupPoint.nTCFlag = 6;
								num2 = 61;
								continue;
							case 64:
								groupPoint4.nTCFlag = 3;
								num2 = 9;
								continue;
							case 6:
							case 156:
								A_0.pageVectorNOW.Add(list6[0]);
								num2 = 42;
								continue;
							case 13:
							case 36:
								list6.Add(groupPoint3);
								flag45 = list6.Count > 0;
								num2 = 126;
								continue;
							case 126:
								if (flag45)
								{
									num2 = 136;
									continue;
								}
								goto case 42;
							case 38:
								num2 = 128;
								continue;
							case 74:
							case 185:
								flag44 = polylineAV[num9].mColor == System.Drawing.Color.FromArgb(0, 255, 255);
								num2 = 90;
								continue;
							case 90:
								if (flag44)
								{
									num2 = 116;
									continue;
								}
								groupPoint2.Selected = false;
								num2 = 184;
								continue;
							case 165:
								groupPoint4.nTCFlag = 6;
								num2 = 120;
								continue;
							case 104:
								A_0.pageVectorNOW.Add(list10[0]);
								num2 = 38;
								continue;
							case 142:
								groupPoint3.nTCFlag = 3;
								num2 = 36;
								continue;
							case 187:
								num2 = ((!(Math.Abs(A_1[0].Points[num15].X - cncPoint7.X) < 0.1)) ? 122 : 85);
								continue;
							case 173:
								if (!flag4)
								{
									num3++;
									flag17 = current is Line;
									num2 = 83;
								}
								else
								{
									num2 = 25;
								}
								continue;
							case 50:
								num2 = 21;
								continue;
							case 99:
							{
								List<OutPutG.GroupPoint> list11 = new List<OutPutG.GroupPoint>();
								List<OutPutG.GroupPoint> list12 = new List<OutPutG.GroupPoint>();
								groupPoint = new OutPutG.GroupPoint();
								num21 = 0;
								num2 = 63;
								continue;
							}
							case 54:
								current.color = LitCAD.Colors.Color.FromRGB(0, 0, 100);
								num2 = 31;
								continue;
							case 11:
								if (flag43)
								{
									num2 = 92;
									continue;
								}
								num20++;
								num2 = 75;
								continue;
							case 151:
								num2 = ((Math.Abs(A_2[0].Points[num20].X - cncPoint9.X) < 0.1) ? 131 : 114);
								continue;
							case 163:
								groupPoint3.nTCFlag = 6;
								num2 = 13;
								continue;
							case 9:
							case 120:
								groupPoint4.Selected = A_2[0].Selected;
								groupPoint4.nDYIndex = polySline.DYIndex;
								groupPoint4.IndividualPoints = A_2[0].IndividualPoints;
								list4.Add(groupPoint4);
								flag41 = list4.Count > 0;
								num2 = 106;
								continue;
							case 106:
								if (flag41)
								{
									num2 = 160;
									continue;
								}
								goto case 111;
							case 136:
								flag38 = polylineAV[num9].mColor == System.Drawing.Color.FromArgb(0, 255, 255);
								num2 = 65;
								continue;
							case 65:
								if (flag38)
								{
									num2 = 57;
									continue;
								}
								list6[0].Selected = false;
								num2 = 156;
								continue;
							case 122:
								num17 = 0;
								goto IL_1789;
							case 111:
								flag36 = polySline.color == LitCAD.Colors.Color.FromRGB(0, 0, 0);
								num2 = 14;
								continue;
							case 14:
								if (flag36)
								{
									num2 = 164;
									continue;
								}
								goto case 50;
							case 81:
								groupPoint9.nDYIndex = polyline.DYIndex;
								list9.Add(groupPoint9);
								flag35 = list10.Count > 0;
								num2 = 140;
								continue;
							case 140:
								if (flag35)
								{
									num2 = 104;
									continue;
								}
								goto case 38;
							case 21:
							case 101:
							case 128:
							case 168:
								num2 = 124;
								continue;
							case 148:
								num6 = 0;
								num2 = 102;
								continue;
							case 12:
							case 133:
								flag34 = num5 < num11;
								num2 = 49;
								continue;
							case 49:
							{
								if (!flag34)
								{
									num2 = 26;
									continue;
								}
								OutPutG.cncPoint cncPoint10 = new OutPutG.cncPoint();
								cncPoint10.X = A_2[0].Points[num5].X;
								cncPoint10.Y = A_2[0].Points[num5].Y;
								groupPoint4.Points.Add(cncPoint10);
								num5++;
								num2 = 133;
								continue;
							}
							case 41:
							{
								Polyline polyline2 = new Polyline();
								polyline = (Polyline)current;
								List<LitMath.Vector2> list7 = new List<LitMath.Vector2>(polyline.NumberOfVertices);
								polyline.nIsWorkOver = 1;
								PointF[] array2 = new PointF[polyline.NumberOfVertices];
								LitMath.Vector2 vector2 = default;
								List<LitMath.Vector2> list8 = new List<LitMath.Vector2>(list7.Count);
								list9 = new List<OutPutG.GroupPoint>();
								list10 = new List<OutPutG.GroupPoint>();
								groupPoint9 = new OutPutG.GroupPoint();
								num16 = 0;
								num2 = 174;
								continue;
							}
							case 170:
							{
								CombinateType combinateType = (CombinateType)current;
								polylineAV = combinateType.GetPolylineAV();
								num9 = 0;
								num2 = 100;
								continue;
							}
							case 167:
								groupPoint.Selected = true;
								num2 = 130;
								continue;
							case 82:
								num2 = 177;
								continue;
							case 105:
								groupPoint9.nTCFlag = 3;
								num2 = 98;
								continue;
							case 70:
								if (flag33)
								{
									num2 = 170;
									continue;
								}
								goto case 21;
							case 115:
								if (!flag32)
								{
									flag15 = polylineAV[num9].PointTyte == 2;
									num2 = 171;
								}
								else
								{
									num2 = 180;
								}
								continue;
							case 79:
								if (!flag31)
								{
									num15++;
									num2 = 30;
								}
								else
								{
									num2 = 123;
								}
								continue;
							case 87:
							case 98:
								flag30 = polyline.color == LitCAD.Colors.Color.FromRGB(0, 0, 0);
								num2 = 162;
								continue;
							case 162:
								if (flag30)
								{
									num2 = 23;
									continue;
								}
								goto case 81;
							case 131:
								num2 = 93;
								continue;
							case 93:
								num19 = ((Math.Abs(A_2[0].Points[num20].Y - cncPoint9.Y) < 0.1) ? 1 : 0);
								goto IL_133f;
							case 71:
								groupPoint9.Selected = true;
								num2 = 110;
								continue;
							case 181:
								if (!flag27)
								{
									cncPoint6.X = line.endPoint.x;
									cncPoint6.Y = line.endPoint.y;
									num2 = 88;
								}
								else
								{
									num2 = 183;
								}
								continue;
							case 20:
							case 68:
								flag25 = num18 < polylineAV[num9]._vertices.Count;
								num2 = 0;
								continue;
							case 0:
								if (flag25)
								{
									OutPutG.cncPoint cncPoint8 = new OutPutG.cncPoint();
									cncPoint8.X = polylineAV[num9]._vertices[num18].x;
									cncPoint8.Y = polylineAV[num9]._vertices[num18].y;
									groupPoint8.Points.Add(cncPoint8);
									num18++;
									num2 = 68;
								}
								else
								{
									num2 = 147;
								}
								continue;
							case 153:
								groupPoint.nTCFlag = 3;
								num2 = 19;
								continue;
							case 35:
								groupPoint6.Selected = true;
								num2 = 52;
								continue;
							case 178:
							{
								OutPutG.GroupPoint groupPoint7 = new OutPutG.GroupPoint();
								polySline = (PolySline)current;
								List<LitMath.Vector2> list = new List<LitMath.Vector2>(polySline.NumberOfVertices);
								a_2 = new List<double>();
								a_2 = polySline.GetSPlineKnotVector();
								PointF[] array = new PointF[polySline.NumberOfVertices];
								LitMath.Vector2 vector = default;
								List<LitMath.Vector2> list2 = new List<LitMath.Vector2>(list.Count);
								list3 = new List<OutPutG.GroupPoint>();
								A_2 = new List<OutPutG.GroupPoint>();
								list4 = new List<OutPutG.GroupPoint>();
								groupPoint6 = new OutPutG.GroupPoint();
								num14 = 0;
								num2 = 32;
								continue;
							}
							case 110:
								num16++;
								num2 = 51;
								continue;
							case 85:
								num2 = 182;
								continue;
							case 182:
								num17 = ((Math.Abs(A_1[0].Points[num15].Y - cncPoint7.Y) < 0.1) ? 1 : 0);
								goto IL_1789;
							case 88:
							case 134:
								groupPoint5.Points.Add(cncPoint6);
								num13++;
								num2 = 46;
								continue;
							case 152:
								if (!flag16)
								{
									flag24 = polylineAV[num9].PointTyte == 4;
									num2 = 76;
								}
								else
								{
									num2 = 82;
								}
								continue;
							case 169:
								flag22 = polylineAV[num9].mColor == System.Drawing.Color.FromArgb(0, 255, 0);
								num2 = 15;
								continue;
							case 15:
								if (!flag22)
								{
									flag23 = polylineAV[num9].mColor == System.Drawing.Color.FromArgb(0, 0, 255);
									num2 = 94;
								}
								else
								{
									num2 = 153;
								}
								continue;
							case 52:
								groupPoint6.nDYIndex = polySline.DYIndex;
								list3.Add(groupPoint6);
								cncPoint9 = list3[0].Points[polySline.StartPIndex];
								_1717(list3, a_2, ref A_2);
								num11 = 0;
								num20 = 0;
								num2 = 33;
								continue;
							case 10:
								num4 = 1;
								goto IL_1229;
							case 30:
							case 69:
								flag20 = num15 < A_1[0].Points.Count;
								num2 = 176;
								continue;
							case 176:
								num2 = ((!flag20) ? 29 : 187);
								continue;
							case 149:
								if (flag19)
								{
									num2 = 186;
									continue;
								}
								goto case 87;
							case 158:
								bounding = current.bounding;
								num2 = 86;
								continue;
							case 86:
								if (!(bounding.top > (double)ᜌ.MachineSizeY))
								{
									num2 = 78;
									continue;
								}
								goto IL_1b06;
							case 1:
							case 32:
								flag14 = num14 < polySline.NumberOfVertices;
								num2 = 40;
								continue;
							case 40:
								if (flag14)
								{
									OutPutG.cncPoint cncPoint5 = new OutPutG.cncPoint();
									cncPoint5.X = polySline.GetPointAt(num14).x;
									cncPoint5.Y = polySline.GetPointAt(num14).y;
									groupPoint6.Points.Add(cncPoint5);
									num14++;
									num2 = 1;
								}
								else
								{
									num2 = 77;
								}
								continue;
							case 47:
								if (flag13)
								{
									num2 = 163;
									continue;
								}
								goto case 13;
							case 138:
								if (flag12)
								{
									num2 = 150;
									continue;
								}
								goto case 74;
							case 31:
								num2 = 101;
								continue;
							case 103:
								line = (Line)current;
								groupPoint5 = new OutPutG.GroupPoint();
								num13 = 0;
								num2 = 141;
								continue;
							case 97:
								bounding = current.bounding;
								num2 = 143;
								continue;
							case 143:
								if (!(bounding.left < 0.0))
								{
									num2 = 121;
									continue;
								}
								goto IL_1b06;
							case 121:
								bounding = current.bounding;
								num2 = 159;
								continue;
							case 159:
								if (!(bounding.right > (double)ᜌ.MachineSizeX))
								{
									num2 = 158;
									continue;
								}
								goto IL_1b06;
							case 72:
							case 132:
								groupPoint4 = new OutPutG.GroupPoint();
								num10 = num11;
								num2 = 43;
								continue;
							case 28:
							case 84:
								flag8 = num8 < A_1[0].Points.Count;
								num2 = 16;
								continue;
							case 16:
								if (flag8)
								{
									OutPutG.cncPoint cncPoint3 = new OutPutG.cncPoint();
									cncPoint3.X = A_1[0].Points[num8].X;
									cncPoint3.Y = A_1[0].Points[num8].Y;
									groupPoint3.Points.Add(cncPoint3);
									num8++;
									num2 = 84;
								}
								else
								{
									num2 = 148;
								}
								continue;
							case 23:
								current.color = LitCAD.Colors.Color.FromRGB(0, 0, 100);
								num2 = 81;
								continue;
							case 2:
							case 102:
								flag6 = num6 < num7;
								num2 = 5;
								continue;
							case 5:
								if (flag6)
								{
									OutPutG.cncPoint cncPoint2 = new OutPutG.cncPoint();
									cncPoint2.X = A_1[0].Points[num6].X;
									cncPoint2.Y = A_1[0].Points[num6].Y;
									groupPoint3.Points.Add(cncPoint2);
									num6++;
									num2 = 2;
								}
								else
								{
									num2 = 66;
								}
								continue;
							case 18:
								num5 = 0;
								num2 = 12;
								continue;
							case 19:
							case 61:
								flag5 = polylineAV[num9].mColor == System.Drawing.Color.FromArgb(0, 255, 255);
								num2 = 56;
								continue;
							case 56:
								if (!flag5)
								{
									groupPoint.Selected = false;
									num2 = 139;
								}
								else
								{
									num2 = 167;
								}
								continue;
							case 55:
								if (flag3)
								{
									num2 = 97;
									continue;
								}
								goto case 124;
							case 144:
								num2 = 53;
								continue;
							case 53:
								break;
								IL_1229:
								flag4 = (byte)num4 != 0;
								num2 = 173;
								continue;
								IL_1b06:
								num2 = 10;
								continue;
								IL_1789:
								flag31 = (byte)num17 != 0;
								num2 = 79;
								continue;
								IL_133f:
								flag43 = (byte)num19 != 0;
								num2 = 11;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if (enumerator != null)
								{
									num2 = 1;
									continue;
								}
								break;
							case 1:
								enumerator.Dispose();
								num2 = 2;
								continue;
							case 2:
								break;
							}
							break;
						}
					}
					if (true)
					{
					}
					num2 = 6;
					continue;
				case 3:
					flag2 = ᜉ.selections.Count > 0;
					num2 = 4;
					continue;
				case 4:
					if (flag2)
					{
						num2 = 5;
						continue;
					}
					goto case 6;
				case 6:
					num2 = 2;
					continue;
				case 2:
					return;
				case 5:
					num3 = 0;
					A_0.pageVectorNOW = new List<OutPutG.GroupPoint>();
					enumerator = block.GetEnumerator();
					num2 = 0;
					continue;
				}
				break;
			}
		}
	}

	public void _1717(int A_0, int A_1)
	{
		if (true)
		{
		}
		ᜎ.ᜀ(A_0, A_1);
		_171A(A_0: true);
	}

	public void _1718(int A_0)
	{
		int a_ = 17;
		switch (0)
		{
		}
		bool flag9 = default;
		DBObject dBObject = default;
		IEnumerator<Selection> enumerator3 = default;
		int num8 = default;
		int num6 = default;
		IEnumerator<Entity> enumerator2 = default;
		bool flag11 = default;
		Entity current3 = default;
		Matrix3 transform = default;
		bool flag12 = default;
		IEnumerator<Entity> enumerator = default;
		bool flag8 = default;
		double x = default;
		double num2 = default;
		double num5 = default;
		double y = default;
		double num3 = default;
		double x2 = default;
		double y2 = default;
		double num4 = default;
		bool flag10 = default;
		Entity current = default;
		bool flag6 = default;
		bool flag3 = default;
		bool flag5 = default;
		bool flag7 = default;
		bool flag4 = default;
		bool flag2 = default;
		while (true)
		{
			List<Entity> list = new List<Entity>();
			Block block = ᜉ.database.blockTable[Selections.b("㹲\u1a74፶ᱸ\u177a\u2e7c\u0f7e\ue080\ue082\ue084", a_)] as Block;
			bool flag = block != null;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						num = 16;
						continue;
					}
					return;
				case 11:
					try
					{
						num = 2;
						while (true)
						{
							int num7;
							switch (num)
							{
							case 11:
								num7 = 0;
								goto IL_010f;
							case 6:
								if (flag9)
								{
									num = 8;
									continue;
								}
								goto case 0;
							case 0:
								num = 1;
								continue;
							case 7:
								num = 5;
								continue;
							case 5:
								num7 = ((dBObject is Entity) ? 1 : 0);
								goto IL_010f;
							case 4:
								num = ((dBObject != null) ? 7 : 11);
								continue;
							default:
								num = 3;
								continue;
							case 3:
								if (enumerator3.MoveNext())
								{
									Selection current2 = enumerator3.Current;
									dBObject = ᜉ.database.GetObject(current2.objectId);
									num = 4;
								}
								else
								{
									num = 9;
								}
								continue;
							case 8:
							{
								Entity entity = dBObject as Entity;
								entity.Erase();
								num = 0;
								continue;
							}
							case 9:
								num = 10;
								continue;
							case 10:
								break;
								IL_010f:
								flag9 = (byte)num7 != 0;
								num = 6;
								continue;
							}
							break;
						}
					}
					finally
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							default:
								if (true)
								{
								}
								if (enumerator3 != null)
								{
									num = 1;
									continue;
								}
								break;
							case 1:
								enumerator3.Dispose();
								num = 0;
								continue;
							case 0:
								break;
							}
							break;
						}
					}
					num8 = 0;
					num = 5;
					continue;
				case 1:
					num6 = 0;
					enumerator2 = block.GetEnumerator();
					num = 8;
					continue;
				case 13:
					enumerator3 = ᜉ.selections.GetEnumerator();
					num = 11;
					continue;
				case 4:
				case 5:
					flag11 = num8 < list.Count;
					num = 12;
					continue;
				case 12:
					if (flag11)
					{
						block.AppendEntity(list[num8]);
						num8++;
						num = 4;
					}
					else
					{
						num = 10;
					}
					continue;
				case 14:
					try
					{
						num = 6;
						while (true)
						{
							switch (num)
							{
							case 0:
							{
								Entity entity2 = current3.Clone() as Entity;
								entity2.TransformBy(transform);
								list.Add(entity2);
								num = 2;
								continue;
							}
							case 5:
								if (flag12)
								{
									num = 0;
									continue;
								}
								goto case 2;
							default:
								num = 4;
								continue;
							case 4:
								if (enumerator.MoveNext())
								{
									current3 = enumerator.Current;
									flag12 = ᜉ.selections.IsObjectSelected(current3.id);
									num = 5;
								}
								else
								{
									num = 3;
								}
								continue;
							case 2:
								num = 7;
								continue;
							case 3:
								num = 1;
								continue;
							case 1:
								break;
							}
							break;
						}
					}
					finally
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								if (enumerator != null)
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								enumerator.Dispose();
								num = 0;
								continue;
							case 0:
								break;
							}
							break;
						}
					}
					num = 13;
					continue;
				case 7:
					if (flag8)
					{
						num = 3;
						continue;
					}
					x = (num2 + num5) / 2.0;
					y = num3;
					x2 = (num2 + num5) / 2.0;
					y2 = num4;
					num = 2;
					continue;
				case 10:
					ᜉ.selections.Clear();
					_171A(A_0: true);
					num = 6;
					continue;
				case 6:
					return;
				case 16:
					num3 = 0.0;
					num4 = 0.0;
					num2 = 0.0;
					num5 = 0.0;
					flag10 = ᜉ.selections.Count > 0;
					num = 15;
					continue;
				case 15:
					if (flag10)
					{
						num = 1;
						continue;
					}
					goto case 13;
				case 8:
					try
					{
						num = 5;
						while (true)
						{
							switch (num)
							{
							case 19:
								num4 = current.bounding.bottom;
								num = 20;
								continue;
							case 18:
								num3 = current.bounding.top;
								num = 6;
								continue;
							case 8:
								num = 4;
								continue;
							case 6:
								flag6 = num4 > current.bounding.bottom;
								num = 3;
								continue;
							case 3:
								if (flag6)
								{
									num = 19;
									continue;
								}
								goto case 20;
							case 1:
								num = 11;
								continue;
							case 23:
								flag3 = num6 == 0;
								num = 0;
								continue;
							case 0:
								if (flag3)
								{
									num = 22;
									continue;
								}
								flag5 = num3 < current.bounding.top;
								num = 13;
								continue;
							case 16:
								if (flag7)
								{
									num = 23;
									continue;
								}
								goto case 1;
							default:
								num = 10;
								continue;
							case 10:
								if (enumerator2.MoveNext())
								{
									current = enumerator2.Current;
									flag7 = ᜉ.selections.IsObjectSelected(current.id);
									num = 16;
								}
								else
								{
									num = 21;
								}
								continue;
							case 13:
								if (flag5)
								{
									num = 18;
									continue;
								}
								goto case 6;
							case 22:
								num6++;
								num3 = current.bounding.top;
								num4 = current.bounding.bottom;
								num2 = current.bounding.left;
								num5 = current.bounding.right;
								num = 15;
								continue;
							case 9:
								num2 = current.bounding.left;
								num = 8;
								continue;
							case 20:
								flag4 = num5 < current.bounding.right;
								num = 17;
								continue;
							case 17:
								if (flag4)
								{
									num = 12;
									continue;
								}
								goto case 7;
							case 12:
								num5 = current.bounding.right;
								num = 7;
								continue;
							case 4:
							case 15:
								num = 1;
								continue;
							case 7:
								flag2 = num2 > current.bounding.left;
								num = 2;
								continue;
							case 2:
								if (flag2)
								{
									num = 9;
									continue;
								}
								goto case 8;
							case 21:
								num = 14;
								continue;
							case 14:
								break;
							}
							break;
						}
					}
					finally
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							default:
								if (enumerator2 != null)
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								enumerator2.Dispose();
								num = 1;
								continue;
							case 1:
								break;
							}
							break;
						}
					}
					x = 0.0;
					y = 0.0;
					x2 = 0.0;
					y2 = 0.0;
					flag8 = A_0 == 1;
					num = 7;
					continue;
				case 3:
					x = num2;
					y = (num3 + num4) / 2.0;
					x2 = num5;
					y2 = (num3 + num4) / 2.0;
					num = 9;
					continue;
				case 2:
				case 9:
				{
					LitMath.Vector2 startPnt = new LitMath.Vector2(x, y);
					LitMath.Vector2 endPnt = new LitMath.Vector2(x2, y2);
					transform = global::ᜅ.ᜀ(new Line2(startPnt, endPnt));
					enumerator = block.GetEnumerator();
					num = 14;
					continue;
				}
				}
				break;
			}
		}
	}

	public void ᜥ()
	{
		_1718(A_0: true);
	}

	public void ᜩ()
	{
		_1717(A_0: true);
		_1717(0);
	}

	public void _171B(ref bool A_0)
	{
		int a_ = 19;
		bool flag3 = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = !_1715;
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (flag)
					{
						num = 9;
						continue;
					}
					_1715 = false;
					flag3 = ᜌ.mLanguage == 0;
					num = 6;
					continue;
				case 0:
					this.m_ᜄ(Selections.b("៣ࠑ烨鈘", a_));
					num = 1;
					continue;
				case 6:
					if (flag3)
					{
						num = 0;
						continue;
					}
					this.m_ᜄ(Selections.b("╴ᙶ\u1778ṺᅼⱾ\ue480\uef82\ue084\ue486ﶈ좊\uec8c\ue18e\uf290\uf692璉", a_));
					num = 11;
					continue;
				case 2:
					this.m_ᜄ(Selections.b("៣ࠑ烨鈘", a_));
					num = 10;
					continue;
				case 1:
					num = 7;
					continue;
				case 9:
					_1715 = true;
					flag2 = ᜌ.mLanguage == 0;
					num = 3;
					continue;
				case 3:
					if (flag2)
					{
						num = 2;
						continue;
					}
					this.m_ᜄ(Selections.b("╴ᙶ\u1778ṺᅼⱾ\ue480\uef82\ue084\ue486ﶈ좊\uec8c\ue18e\uf290\uf692璉", a_));
					num = 4;
					continue;
				case 11:
					if (1 == 0)
					{
					}
					goto case 1;
				case 4:
				case 10:
					num = 8;
					continue;
				case 7:
				case 8:
					A_0 = _1715;
					return;
				}
				break;
			}
		}
	}

	public void _1717(ref bool A_0)
	{
		int a_ = 11;
		bool flag3 = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = !this.m__1718;
			int num = 11;
			while (true)
			{
				switch (num)
				{
				case 11:
					if (flag)
					{
						num = 6;
						continue;
					}
					this.m__1718 = false;
					flag3 = ᜌ.mLanguage == 0;
					num = 3;
					continue;
				case 1:
					this.m_ᜃ(Selections.b("幬佮蘣䤕", a_));
					num = 7;
					continue;
				case 3:
					if (flag3)
					{
						num = 1;
						continue;
					}
					this.m_ᜃ(Selections.b("幬佮ὰٲᡴ", a_));
					num = 10;
					continue;
				case 5:
					this.m_ᜃ(Selections.b("幬佮磠騐", a_));
					num = 9;
					continue;
				case 7:
				case 10:
					num = 8;
					continue;
				case 6:
					this.m__1718 = true;
					flag2 = ᜌ.mLanguage == 0;
					num = 2;
					continue;
				case 2:
					if (flag2)
					{
						num = 5;
						continue;
					}
					this.m_ᜃ(Selections.b("幬佮≰ᙲᥴቶ\u1a78\u0f7a", a_));
					num = 4;
					continue;
				case 4:
				case 9:
					num = 0;
					continue;
				case 0:
					if (1 == 0)
					{
					}
					goto case 8;
				case 8:
					A_0 = this.m__1718;
					return;
				}
				break;
			}
		}
	}

	public void _1718(ref bool A_0)
	{
		int a_ = 4;
		bool flag3 = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = !this.m__1717;
			int num = 8;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (flag)
					{
						num = 2;
						continue;
					}
					this.m__1717 = false;
					flag3 = ᜌ.mLanguage == 0;
					num = 3;
					continue;
				case 1:
					this.m_ᜂ(Selections.b("呥䡧鴺嘌", a_));
					num = 11;
					continue;
				case 3:
					if (flag3)
					{
						num = 1;
						continue;
					}
					this.m_ᜂ(Selections.b("呥䡧ѩᥫ\u036d", a_));
					num = 0;
					continue;
				case 4:
					this.m_ᜂ(Selections.b("呥䡧揹蔉", a_));
					num = 6;
					continue;
				case 6:
					if (1 == 0)
					{
					}
					goto case 5;
				case 0:
				case 11:
					num = 10;
					continue;
				case 2:
					this.m__1717 = true;
					flag2 = ᜌ.mLanguage == 0;
					num = 7;
					continue;
				case 7:
					if (flag2)
					{
						num = 4;
						continue;
					}
					this.m_ᜂ(Selections.b("呥䡧㥩५ɭᕯᅱsήᙷᵹ", a_));
					num = 5;
					continue;
				case 5:
					num = 9;
					continue;
				case 9:
				case 10:
					A_0 = this.m__1717;
					return;
				}
				break;
			}
		}
	}

	public void _171A(ref bool A_0)
	{
		int a_ = 10;
		bool flag3 = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = !_1714;
			int num = 9;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (flag)
					{
						if (true)
						{
						}
						num = 8;
					}
					else
					{
						_1714 = false;
						flag3 = ᜌ.mLanguage == 0;
						num = 11;
					}
					continue;
				case 3:
					this.m_ᜁ(Selections.b("다㇤秿鬓", a_));
					num = 1;
					continue;
				case 11:
					if (flag3)
					{
						num = 3;
						continue;
					}
					this.m_ᜁ(Selections.b("\u206b⑭㍯፱\u1a73ᕵᵷᙹ", a_));
					num = 0;
					continue;
				case 5:
					this.m_ᜁ(Selections.b("다㇤秿鬓", a_));
					num = 6;
					continue;
				case 0:
				case 1:
					num = 4;
					continue;
				case 8:
					_1714 = true;
					flag2 = ᜌ.mLanguage == 0;
					num = 10;
					continue;
				case 10:
					if (flag2)
					{
						num = 5;
						continue;
					}
					this.m_ᜁ(Selections.b("\u206b⑭㍯፱\u1a73ᕵᵷᙹ", a_));
					num = 2;
					continue;
				case 2:
				case 6:
					num = 7;
					continue;
				case 4:
				case 7:
					A_0 = _1714;
					return;
				}
				break;
			}
		}
	}

	public void _1719(ref bool A_0)
	{
		int a_ = 9;
		bool flag2 = default;
		bool flag3 = default;
		while (true)
		{
			bool flag = !_1716;
			int num = 8;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (flag)
					{
						num = 1;
						continue;
					}
					_1716 = false;
					flag2 = ᜌ.mLanguage == 0;
					num = 4;
					continue;
				case 7:
					this.m_ᜅ(Selections.b("\ufe34㤷曾頒", a_));
					num = 6;
					continue;
				case 4:
					if (flag2)
					{
						num = 7;
						continue;
					}
					this.m_ᜅ(Selections.b("⽪♬Ɱၰᵲᙴቶᕸ", a_));
					num = 10;
					continue;
				case 5:
					this.m_ᜅ(Selections.b("\ufe34㤷曾頒", a_));
					num = 2;
					continue;
				case 6:
				case 10:
					num = 9;
					continue;
				case 1:
					_1716 = true;
					flag3 = ᜌ.mLanguage == 0;
					num = 3;
					continue;
				case 3:
					if (flag3)
					{
						num = 5;
						continue;
					}
					this.m_ᜅ(Selections.b("⽪♬Ɱၰᵲᙴቶᕸ", a_));
					num = 0;
					continue;
				case 0:
				case 2:
					num = 11;
					continue;
				case 9:
				case 11:
					if (true)
					{
					}
					A_0 = _1716;
					return;
				}
				break;
			}
		}
	}

	public void _171D()
	{
		int a_ = 6;
		switch (0)
		{
		}
		IEnumerator<Entity> enumerator = default;
		bool flag3 = default;
		bool flag2 = default;
		while (true)
		{
			Block block = ᜉ.database.blockTable[Selections.b("╧թ\u086b୭ᱯⅱѳ\u1775᭷ό", a_)] as Block;
			bool flag = block != null;
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (flag)
					{
						num = 1;
						continue;
					}
					return;
				case 2:
					try
					{
						num = 2;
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
								Entity current = enumerator.Current;
								flag3 = current is Line;
								num = 7;
								continue;
							}
							case 0:
								num = 4;
								continue;
							case 7:
								if (flag3)
								{
									num = 0;
									continue;
								}
								goto case 4;
							case 4:
								num = 5;
								continue;
							case 1:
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
						num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								if (enumerator != null)
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								enumerator.Dispose();
								num = 0;
								continue;
							case 0:
								break;
							}
							break;
						}
					}
					num = 3;
					continue;
				case 1:
				{
					List<Entity> list = new List<Entity>();
					flag2 = ᜉ.selections.Count > 0;
					num = 0;
					continue;
				}
				case 0:
					if (true)
					{
					}
					if (flag2)
					{
						num = 6;
						continue;
					}
					goto case 3;
				case 3:
					num = 5;
					continue;
				case 5:
					return;
				case 6:
					enumerator = block.GetEnumerator();
					num = 2;
					continue;
				}
				break;
			}
		}
	}

	public void ᜧ()
	{
		int a_ = 0;
		switch (0)
		{
		}
		IEnumerator<Entity> enumerator = default;
		Entity current = default;
		bool flag4 = default;
		bool flag2 = default;
		bool flag3 = default;
		while (true)
		{
			Block block = ᜉ.database.blockTable[Selections.b("⽡\u0b63ɥ൧٩㽫ṭᅯᅱᅳ", a_)] as Block;
			List<Entity> list = new List<Entity>();
			bool flag = block != null;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					if (true)
					{
					}
					enumerator = block.GetEnumerator();
					num = 2;
					continue;
				case 2:
					try
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 10:
							{
								Line line = (Line)current;
								line.ChangeDir();
								num = 5;
								continue;
							}
							case 9:
							{
								PolySline polySline = (PolySline)current;
								polySline.ChangeFirstIndex();
								num = 4;
								continue;
							}
							default:
								num = 3;
								continue;
							case 3:
								if (!enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								current = enumerator.Current;
								flag4 = current is Line;
								num = 11;
								continue;
							case 7:
								num = 13;
								continue;
							case 11:
								if (flag4)
								{
									num = 10;
									continue;
								}
								flag2 = current is Polyline;
								num = 8;
								continue;
							case 4:
							case 5:
							case 13:
								num = 6;
								continue;
							case 12:
								if (flag3)
								{
									num = 9;
									continue;
								}
								goto case 4;
							case 8:
								if (!flag2)
								{
									flag3 = current is PolySline;
									num = 12;
								}
								else
								{
									num = 7;
								}
								continue;
							case 1:
								num = 2;
								continue;
							case 2:
								break;
							}
							break;
						}
					}
					finally
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							default:
								if (enumerator != null)
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								enumerator.Dispose();
								num = 1;
								continue;
							case 1:
								break;
							}
							break;
						}
					}
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	public List<LitMath.Vector2> _1717(List<LitMath.Vector2> A_0)
	{
		switch (0)
		{
		}
		bool flag5 = default;
		int num5 = default;
		int count = default;
		List<double> list3 = default;
		int num6 = default;
		bool flag3 = default;
		bool flag2 = default;
		List<LitMath.Vector2> list2 = default;
		int num4 = default;
		List<LitMath.Vector2> result = default;
		int num3 = default;
		bool flag4 = default;
		bool flag = default;
		while (true)
		{
			List<LitMath.Vector2> list = new List<LitMath.Vector2>(A_0.Count);
			int num = 0;
			int num2 = 12;
			while (true)
			{
				switch (num2)
				{
				case 4:
				case 13:
					flag5 = num5 < count + 1;
					num2 = 3;
					continue;
				case 3:
					if (!flag5)
					{
						num2 = 8;
						continue;
					}
					list3.Add(1.0);
					num5++;
					num2 = 4;
					continue;
				case 14:
					count = list.Count;
					num6 = 2 * count;
					list3 = new List<double>(count + 1);
					num5 = 0;
					num2 = 13;
					continue;
				case 19:
					if (true)
					{
					}
					flag3 = A_0[0] == list[A_0.Count - 1];
					num2 = 2;
					continue;
				case 2:
					if (flag3)
					{
						num2 = 17;
						continue;
					}
					goto case 14;
				case 10:
				case 12:
					flag2 = num < A_0.Count;
					num2 = 6;
					continue;
				case 6:
					if (!flag2)
					{
						num2 = 19;
						continue;
					}
					list.Add(A_0[num]);
					num++;
					num2 = 10;
					continue;
				case 8:
					list2 = new List<LitMath.Vector2>(num6);
					num4 = 0;
					num2 = 5;
					continue;
				case 1:
					_1717(count, 4, num6, list, list3, list2);
					result = list2;
					num2 = 0;
					continue;
				case 9:
					num2 = 14;
					continue;
				case 17:
					num3 = 0;
					num2 = 18;
					continue;
				case 5:
				case 7:
					flag4 = num4 < num6;
					num2 = 11;
					continue;
				case 11:
					if (flag4)
					{
						list2.Add(default);
						num4++;
						num2 = 7;
					}
					else
					{
						num2 = 1;
					}
					continue;
				case 15:
				case 18:
					flag = num3 < 3;
					num2 = 16;
					continue;
				case 16:
					if (flag)
					{
						list.Add(A_0[num3]);
						num3++;
						num2 = 15;
					}
					else
					{
						num2 = 9;
					}
					continue;
				case 0:
					return result;
				}
				break;
			}
		}
	}

	public void ᜦ()
	{
		int a_ = 13;
		switch (0)
		{
		}
		bool flag8 = default;
		int num2 = default;
		int num3 = default;
		Polyline polyline = default;
		LitMath.Vector2 translation = default;
		int num6 = default;
		Polyline polyline2 = default;
		List<IntPoint> list6 = default;
		bool flag5 = default;
		int num5 = default;
		List<LitMath.Vector2> sPlineVector = default;
		List<IntPoint> list7 = default;
		bool flag4 = default;
		int num4 = default;
		Entity current = default;
		bool flag6 = default;
		bool flag3 = default;
		IEnumerator<Entity> enumerator = default;
		bool flag12 = default;
		bool flag10 = default;
		bool flag9 = default;
		bool flag7 = default;
		bool flag2 = default;
		while (true)
		{
			if (true)
			{
			}
			ᜬ();
			ᜰ();
			List<List<IntPoint>> list = new List<List<IntPoint>>();
			List<List<IntPoint>> list2 = new List<List<IntPoint>>();
			List<List<IntPoint>> list3 = new List<List<IntPoint>>();
			List<List<IntPoint>> list4 = new List<List<IntPoint>>();
			Clipper clipper = new Clipper();
			Block block = ᜉ.database.blockTable[Selections.b("≮Ṱ\u1772\u1074᭶⩸\u0b7aᱼ᱾\ue480", a_)] as Block;
			List<Entity> list5 = new List<Entity>();
			bool flag = block != null;
			int num = 8;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (flag)
					{
						num = 13;
						continue;
					}
					goto case 18;
				case 5:
				case 7:
					flag8 = num2 < list.Count;
					num = 1;
					continue;
				case 1:
					if (!flag8)
					{
						num = 2;
						continue;
					}
					num3 = 0;
					num = 23;
					continue;
				case 0:
					list5.Add(polyline);
					translation = new LitMath.Vector2(-10.0, -10.0);
					num6 = 0;
					num = 22;
					continue;
				case 11:
					try
					{
						num = 14;
						while (true)
						{
							switch (num)
							{
							case 12:
								polyline2.SetLJState(LJState: true);
								list4.Add(list6);
								num = 1;
								continue;
							case 4:
							case 9:
								flag5 = num5 < sPlineVector.Count;
								num = 7;
								continue;
							case 7:
							{
								if (!flag5)
								{
									num = 3;
									continue;
								}
								IntPoint item2 = new IntPoint((long)(sPlineVector[num5].x * ᜏ), (long)(sPlineVector[num5].y * ᜏ), 0L);
								list7.Add(item2);
								num5++;
								num = 9;
								continue;
							}
							case 8:
							case 13:
								flag4 = num4 < polyline2.NumberOfVertices;
								num = 6;
								continue;
							case 6:
							{
								if (!flag4)
								{
									num = 12;
									continue;
								}
								IntPoint item = new IntPoint((long)(polyline2.GetPointAt(num4).x * ᜏ), (long)(polyline2.GetPointAt(num4).y * ᜏ), 0L);
								list6.Add(item);
								num4++;
								num = 13;
								continue;
							}
							case 18:
								polyline2 = (Polyline)current;
								list6 = new List<IntPoint>();
								num4 = 0;
								num = 8;
								continue;
							case 1:
							case 16:
								num = 15;
								continue;
							case 2:
								if (flag6)
								{
									num = 10;
									continue;
								}
								goto case 1;
							case 10:
							{
								PolySline polySline = (PolySline)current;
								sPlineVector = polySline.GetSPlineVector();
								list7 = new List<IntPoint>();
								num5 = 0;
								num = 4;
								continue;
							}
							case 3:
								list3.Add(list7);
								num = 16;
								continue;
							case 17:
								if (!flag3)
								{
									flag6 = current is PolySline;
									num = 2;
								}
								else
								{
									num = 18;
								}
								continue;
							default:
								num = 0;
								continue;
							case 0:
								if (enumerator.MoveNext())
								{
									current = enumerator.Current;
									flag3 = current is Polyline;
									num = 17;
								}
								else
								{
									num = 5;
								}
								continue;
							case 5:
								num = 11;
								continue;
							case 11:
								break;
							}
							break;
						}
					}
					finally
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								if (enumerator != null)
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								enumerator.Dispose();
								num = 2;
								continue;
							case 2:
								break;
							}
							break;
						}
					}
					num = 6;
					continue;
				case 16:
					num2++;
					num = 7;
					continue;
				case 4:
				case 22:
					flag12 = num6 < list5.Count;
					num = 15;
					continue;
				case 15:
					if (!flag12)
					{
						num = 24;
						continue;
					}
					list5[num6].Translate(translation);
					block.AppendEntity(list5[num6]);
					num6++;
					num = 4;
					continue;
				case 24:
					num = 3;
					continue;
				case 18:
					clipper.AddPaths(list3, PolyType.ptSubject, closed: true);
					clipper.AddPaths(list4, PolyType.ptClip, closed: true);
					flag10 = list == null;
					num = 12;
					continue;
				case 12:
					if (flag10)
					{
						num = 19;
						continue;
					}
					goto case 14;
				case 13:
					flag9 = ᜉ.selections.Count > 0;
					num = 17;
					continue;
				case 17:
					if (flag9)
					{
						num = 21;
						continue;
					}
					goto case 6;
				case 6:
					num = 18;
					continue;
				case 21:
				{
					CombinateType combinateType = new CombinateType();
					enumerator = block.GetEnumerator();
					num = 11;
					continue;
				}
				case 19:
					list = new List<List<IntPoint>>();
					num = 14;
					continue;
				case 2:
					flag7 = list.Count > 0;
					num = 20;
					continue;
				case 20:
					if (flag7)
					{
						num = 0;
						continue;
					}
					goto case 3;
				case 10:
				case 23:
					flag2 = num3 < list[num2].Count;
					num = 9;
					continue;
				case 9:
					if (flag2)
					{
						LitMath.Vector2 point = new LitMath.Vector2((double)list[num2][num3].X / ᜏ, (double)list[num2][num3].Y / ᜏ);
						_1717(point.x.ToString(), point.y.ToString());
						polyline.AddVertexAt(num3, point);
						num3++;
						num = 10;
					}
					else
					{
						num = 16;
					}
					continue;
				case 14:
				{
					list.Clear();
					bool flag11 = clipper.Execute(ClipType.ctUnion, list, PolyFillType.pftEvenOdd, PolyFillType.pftEvenOdd);
					polyline = new Polyline();
					num2 = 0;
					num = 5;
					continue;
				}
				case 3:
					ᜉ.selections.Clear();
					_171A(A_0: true);
					return;
				}
				break;
			}
		}
	}

	public void ᜡ()
	{
		int a_ = 7;
		switch (0)
		{
		}
		bool flag2 = default;
		bool flag23 = default;
		Entity current = default;
		bool flag57 = default;
		Polyline polyline = default;
		int num10 = default;
		bool flag59 = default;
		bool flag69 = default;
		LitMath.Vector2 vector3 = default;
		int index3 = default;
		bool flag20 = default;
		int num17 = default;
		bool flag62 = default;
		bool flag54 = default;
		LitMath.Vector2 vector4 = default;
		int index4 = default;
		bool flag34 = default;
		int num13 = default;
		bool flag19 = default;
		bool flag10 = default;
		double num28 = default;
		bool flag40 = default;
		double num26 = default;
		bool flag71 = default;
		bool flag64 = default;
		int num2 = default;
		int num53 = default;
		bool flag56 = default;
		bool flag53 = default;
		bool flag51 = default;
		int num46 = default;
		bool flag45 = default;
		bool flag42 = default;
		bool flag36 = default;
		int num30 = default;
		bool flag30 = default;
		bool flag28 = default;
		bool flag21 = default;
		bool flag15 = default;
		int num9 = default;
		bool flag8 = default;
		bool flag6 = default;
		bool flag3 = default;
		int num64 = default;
		bool flag72 = default;
		bool flag70 = default;
		bool flag68 = default;
		int num60 = default;
		bool flag67 = default;
		bool flag66 = default;
		bool flag65 = default;
		int num57 = default;
		bool flag63 = default;
		bool flag61 = default;
		bool flag60 = default;
		bool flag58 = default;
		PolySline polySline = default;
		int num8 = default;
		bool flag5 = default;
		bool flag43 = default;
		LitMath.Vector2 vector = default;
		int index = default;
		bool flag55 = default;
		int num51 = default;
		bool flag52 = default;
		bool flag50 = default;
		LitMath.Vector2 vector2 = default;
		int index2 = default;
		bool flag49 = default;
		int num47 = default;
		bool flag48 = default;
		bool flag47 = default;
		double num3 = default;
		bool flag46 = default;
		double num4 = default;
		bool flag44 = default;
		bool flag41 = default;
		int num7 = default;
		int num42 = default;
		bool flag39 = default;
		bool flag38 = default;
		bool flag37 = default;
		int num37 = default;
		bool flag35 = default;
		bool flag33 = default;
		bool flag32 = default;
		int num32 = default;
		bool flag31 = default;
		bool flag29 = default;
		bool flag27 = default;
		bool flag26 = default;
		int num23 = default;
		bool flag25 = default;
		bool flag24 = default;
		bool flag22 = default;
		int num21 = default;
		bool flag18 = default;
		bool flag17 = default;
		bool flag16 = default;
		int num16 = default;
		bool flag14 = default;
		bool flag13 = default;
		bool flag12 = default;
		int num12 = default;
		bool flag11 = default;
		bool flag9 = default;
		bool flag7 = default;
		bool flag4 = default;
		IEnumerator<Entity> enumerator = default;
		while (true)
		{
			Block block = ᜉ.database.blockTable[Selections.b("⑨Ѫ६੮ᵰ\u2072մᙶ\u1a78Ṻ", a_)] as Block;
			List<Entity> list = new List<Entity>();
			bool flag = block != null;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flag)
					{
						num = 0;
						continue;
					}
					return;
				case 3:
					try
					{
						num = 180;
						while (true)
						{
							int num33;
							int num62;
							int num44;
							int num24;
							int num59;
							int num55;
							int num48;
							int num41;
							int num35;
							int num25;
							int num19;
							int num14;
							int num65;
							int num63;
							int num61;
							int num58;
							int num56;
							int num54;
							int num52;
							int num50;
							int num49;
							int num45;
							int num43;
							int num38;
							int num36;
							int num34;
							int num31;
							int num29;
							int num27;
							int num22;
							int num20;
							int num18;
							int num15;
							int num11;
							switch (num)
							{
							case 72:
								if (flag2)
								{
									num = 225;
									continue;
								}
								flag23 = current is Polyline;
								num = 138;
								continue;
							case 225:
							{
								Line line = (Line)current;
								num = 209;
								continue;
							}
							case 138:
								if (flag23)
								{
									num = 275;
									continue;
								}
								flag57 = current is PolySline;
								num = 135;
								continue;
							case 275:
								polyline = (Polyline)current;
								num10 = 0;
								num = 82;
								continue;
							case 202:
								if (flag59)
								{
									num = 70;
									continue;
								}
								flag69 = num10 == polyline.NumberOfVertices - 1;
								num = 117;
								continue;
							case 70:
								vector3 = polyline.GetPointAt(num10 + 1) - polyline.GetPointAt(num10);
								index3 = num10 + 1;
								num = 295;
								continue;
							case 295:
								num = ((!(Math.Abs(vector3.x) < 0.1)) ? 161 : 260);
								continue;
							case 260:
								num = 280;
								continue;
							case 280:
								num33 = ((Math.Abs(vector3.y) < 0.1) ? 1 : 0);
								goto IL_080b;
							case 161:
								num33 = 0;
								goto IL_080b;
							case 116:
								if (flag20)
								{
									num = 173;
									continue;
								}
								goto case 354;
							case 173:
								num17 = num10 + 1;
								num = 114;
								continue;
							case 278:
								num = ((Math.Abs(vector3.x) > 0.1) ? 331 : 92);
								continue;
							case 92:
								num = 308;
								continue;
							case 308:
								num62 = ((Math.Abs(vector3.y) > 0.1) ? 1 : 0);
								goto IL_08c5;
							case 331:
								num62 = 1;
								goto IL_08c5;
							case 59:
								if (flag62)
								{
									num = 109;
									continue;
								}
								num17++;
								num = 375;
								continue;
							case 109:
								index3 = num17;
								num = 20;
								continue;
							case 114:
							case 375:
								flag54 = num17 < polyline.NumberOfVertices;
								num = 171;
								continue;
							case 171:
								if (flag54)
								{
									vector3 = polyline.GetPointAt(num17) - polyline.GetPointAt(num10);
									num = 278;
								}
								else
								{
									num = 335;
								}
								continue;
							case 20:
							case 335:
								num = 354;
								continue;
							case 354:
								vector4 = polyline.GetPointAt(polyline.NumberOfVertices - 1) - polyline.GetPointAt(num10);
								index4 = polyline.NumberOfVertices - 1;
								num = 160;
								continue;
							case 160:
								num = ((!(Math.Abs(vector4.x) < 0.1)) ? 348 : 43);
								continue;
							case 43:
								num = 226;
								continue;
							case 226:
								num44 = ((Math.Abs(vector4.y) < 0.1) ? 1 : 0);
								goto IL_09da;
							case 348:
								num44 = 0;
								goto IL_09da;
							case 207:
								if (flag34)
								{
									num = 55;
									continue;
								}
								goto case 39;
							case 55:
								num13 = polyline.NumberOfVertices - 2;
								num = 248;
								continue;
							case 287:
								num = ((Math.Abs(vector4.x) > 0.1) ? 270 : 46);
								continue;
							case 46:
								num = 201;
								continue;
							case 201:
								num24 = ((Math.Abs(vector4.y) > 0.1) ? 1 : 0);
								goto IL_0a99;
							case 270:
								num24 = 1;
								goto IL_0a99;
							case 122:
								if (flag19)
								{
									num = 249;
									continue;
								}
								num13--;
								num = 361;
								continue;
							case 249:
								index4 = num13;
								num = 342;
								continue;
							case 248:
							case 361:
								flag10 = num13 > 0;
								num = 326;
								continue;
							case 326:
								if (flag10)
								{
									vector4 = polyline.GetPointAt(num13) - polyline.GetPointAt(num10);
									num = 287;
								}
								else
								{
									num = 317;
								}
								continue;
							case 317:
							case 342:
								num = 39;
								continue;
							case 39:
								num28 = vector3.x * vector4.x + vector3.y * vector4.y;
								flag40 = num28 >= 0.0;
								num = 193;
								continue;
							case 193:
								if (flag40)
								{
									num = 50;
									continue;
								}
								goto case 199;
							case 50:
							{
								double num39 = (polyline.GetPointAt(num10).x - polyline.GetPointAt(index4).x) * (polyline.GetPointAt(index3).y - polyline.GetPointAt(num10).y);
								double num40 = (polyline.GetPointAt(num10).y - polyline.GetPointAt(index4).y) * (polyline.GetPointAt(index3).x - polyline.GetPointAt(num10).x);
								num26 = num39 - num40;
								flag71 = num26 > 0.0;
								num = 339;
								continue;
							}
							case 339:
								num = ((!flag71) ? 199 : 300);
								continue;
							case 300:
							{
								LitMath.Vector2 pointAt3 = polyline.GetPointAt(num10);
								polyline.SetFirstP(pointAt3);
								num = 48;
								continue;
							}
							case 199:
								num = 93;
								continue;
							case 117:
								if (flag69)
								{
									num = 23;
									continue;
								}
								vector3 = polyline.GetPointAt(num10 + 1) - polyline.GetPointAt(num10);
								index3 = num10 + 1;
								num = 363;
								continue;
							case 23:
								vector3 = polyline.GetPointAt(0) - polyline.GetPointAt(num10);
								index3 = 0;
								num = 167;
								continue;
							case 167:
								num = ((!(Math.Abs(vector3.x) < 0.1)) ? 24 : 196);
								continue;
							case 196:
								num = 143;
								continue;
							case 143:
								num59 = ((Math.Abs(vector3.y) < 0.1) ? 1 : 0);
								goto IL_0d14;
							case 24:
								num59 = 0;
								goto IL_0d14;
							case 95:
								if (flag64)
								{
									num = 150;
									continue;
								}
								goto case 186;
							case 150:
								num2 = 0;
								num53 = num10 + 1;
								num = 204;
								continue;
							case 140:
								num = ((Math.Abs(vector3.x) > 0.1) ? 9 : 323);
								continue;
							case 323:
								num = 162;
								continue;
							case 162:
								num55 = ((Math.Abs(vector3.y) > 0.1) ? 1 : 0);
								goto IL_0dd1;
							case 9:
								num55 = 1;
								goto IL_0dd1;
							case 312:
								if (flag56)
								{
									num = 298;
									continue;
								}
								num53++;
								num = 208;
								continue;
							case 298:
								index3 = num53;
								num2 = 1;
								num = 205;
								continue;
							case 204:
							case 208:
								flag53 = num53 < polyline.NumberOfVertices;
								num = 185;
								continue;
							case 185:
								if (flag53)
								{
									vector3 = polyline.GetPointAt(num53) - polyline.GetPointAt(num10);
									num = 140;
								}
								else
								{
									num = 272;
								}
								continue;
							case 205:
							case 272:
								flag51 = num2 == 0;
								num = 357;
								continue;
							case 357:
								if (flag51)
								{
									num = 132;
									continue;
								}
								goto case 307;
							case 132:
								num46 = 0;
								num = 273;
								continue;
							case 362:
								num = ((Math.Abs(vector3.x) > 0.1) ? 253 : 299);
								continue;
							case 299:
								num = 240;
								continue;
							case 240:
								num48 = ((Math.Abs(vector3.y) > 0.1) ? 1 : 0);
								goto IL_0f06;
							case 253:
								num48 = 1;
								goto IL_0f06;
							case 108:
								if (flag45)
								{
									num = 238;
									continue;
								}
								num46++;
								num = 334;
								continue;
							case 238:
								index3 = num46;
								num = 49;
								continue;
							case 273:
							case 334:
								flag42 = num46 < num10;
								num = 36;
								continue;
							case 36:
								if (flag42)
								{
									vector3 = polyline.GetPointAt(num46) - polyline.GetPointAt(num10);
									num = 362;
								}
								else
								{
									num = 332;
								}
								continue;
							case 49:
							case 332:
								num = 307;
								continue;
							case 307:
								num = 186;
								continue;
							case 186:
								vector4 = polyline.GetPointAt(num10 - 1) - polyline.GetPointAt(num10);
								index4 = num10 - 1;
								num = 301;
								continue;
							case 301:
								num = ((!(Math.Abs(vector4.x) < 0.1)) ? 120 : 80);
								continue;
							case 80:
								num = 281;
								continue;
							case 281:
								num41 = ((Math.Abs(vector4.y) < 0.1) ? 1 : 0);
								goto IL_101b;
							case 120:
								num41 = 0;
								goto IL_101b;
							case 51:
								if (flag36)
								{
									num = 75;
									continue;
								}
								goto case 263;
							case 75:
								num30 = num10 - 1;
								num = 15;
								continue;
							case 187:
								num = ((Math.Abs(vector4.x) > 0.1) ? 369 : 286);
								continue;
							case 286:
								num = 222;
								continue;
							case 222:
								num35 = ((Math.Abs(vector4.y) > 0.1) ? 1 : 0);
								goto IL_10d5;
							case 369:
								num35 = 1;
								goto IL_10d5;
							case 89:
								if (flag30)
								{
									num = 254;
									continue;
								}
								num30--;
								num = 343;
								continue;
							case 254:
								index4 = num30;
								num = 133;
								continue;
							case 15:
							case 343:
								flag28 = num30 > 0;
								num = 257;
								continue;
							case 257:
								if (flag28)
								{
									vector4 = polyline.GetPointAt(num30) - polyline.GetPointAt(num10);
									num = 187;
								}
								else
								{
									num = 64;
								}
								continue;
							case 64:
							case 133:
								num = 263;
								continue;
							case 263:
							{
								num28 = vector3.x * vector4.x + vector3.y * vector4.y;
								double num39 = (polyline.GetPointAt(num10).x - polyline.GetPointAt(index4).x) * (polyline.GetPointAt(index3).y - polyline.GetPointAt(num10).y);
								double num40 = (polyline.GetPointAt(num10).y - polyline.GetPointAt(index4).y) * (polyline.GetPointAt(index3).x - polyline.GetPointAt(num10).x);
								num26 = num39 - num40;
								num = 247;
								continue;
							}
							case 247:
								num = ((!(num28 >= 0.0)) ? 17 : 224);
								continue;
							case 224:
								num = 30;
								continue;
							case 30:
								num25 = ((num26 > 0.0) ? 1 : 0);
								goto IL_1247;
							case 17:
								num25 = 0;
								goto IL_1247;
							case 113:
								num = ((!flag21) ? 371 : 327);
								continue;
							case 327:
							{
								LitMath.Vector2 pointAt = polyline.GetPointAt(num10);
								polyline.SetFirstP(pointAt);
								num = 134;
								continue;
							}
							case 363:
								num = ((!(Math.Abs(vector3.x) < 0.1)) ? 121 : 163);
								continue;
							case 163:
								num = 31;
								continue;
							case 31:
								num19 = ((Math.Abs(vector3.y) < 0.1) ? 1 : 0);
								goto IL_1327;
							case 121:
								num19 = 0;
								goto IL_1327;
							case 146:
								if (flag15)
								{
									num = 40;
									continue;
								}
								goto case 341;
							case 40:
								num2 = 0;
								num9 = num10 + 1;
								num = 351;
								continue;
							case 235:
								num = ((Math.Abs(vector3.x) > 0.1) ? 61 : 325);
								continue;
							case 325:
								num = 212;
								continue;
							case 212:
								num14 = ((Math.Abs(vector3.y) > 0.1) ? 1 : 0);
								goto IL_13e4;
							case 61:
								num14 = 1;
								goto IL_13e4;
							case 85:
								if (flag8)
								{
									num = 175;
									continue;
								}
								num9++;
								num = 329;
								continue;
							case 175:
								index3 = num9;
								num2 = 1;
								num = 373;
								continue;
							case 329:
							case 351:
								flag6 = num9 < polyline.NumberOfVertices;
								num = 336;
								continue;
							case 336:
								if (flag6)
								{
									vector3 = polyline.GetPointAt(num9) - polyline.GetPointAt(num10);
									num = 235;
								}
								else
								{
									num = 41;
								}
								continue;
							case 41:
							case 373:
								flag3 = num2 == 0;
								num = 285;
								continue;
							case 285:
								if (flag3)
								{
									num = 319;
									continue;
								}
								goto case 292;
							case 319:
								num64 = 0;
								num = 38;
								continue;
							case 35:
								num = ((Math.Abs(vector3.x) > 0.1) ? 305 : 90);
								continue;
							case 90:
								num = 252;
								continue;
							case 252:
								num65 = ((Math.Abs(vector3.y) > 0.1) ? 1 : 0);
								goto IL_1519;
							case 305:
								num65 = 1;
								goto IL_1519;
							case 259:
								if (flag72)
								{
									num = 219;
									continue;
								}
								num64++;
								num = 256;
								continue;
							case 219:
								index3 = num64;
								num = 102;
								continue;
							case 38:
							case 256:
								flag70 = num64 < num10;
								num = 29;
								continue;
							case 29:
								if (flag70)
								{
									vector3 = polyline.GetPointAt(num64) - polyline.GetPointAt(num10);
									num = 35;
								}
								else
								{
									num = 296;
								}
								continue;
							case 102:
							case 296:
								num = 292;
								continue;
							case 292:
								num = 341;
								continue;
							case 341:
								vector4 = polyline.GetPointAt(num10 - 1) - polyline.GetPointAt(num10);
								index4 = num10 - 1;
								num = 366;
								continue;
							case 366:
								num = ((!(Math.Abs(vector4.x) < 0.1)) ? 328 : 302);
								continue;
							case 302:
								num = 269;
								continue;
							case 269:
								num63 = ((Math.Abs(vector4.y) < 0.1) ? 1 : 0);
								goto IL_162e;
							case 328:
								num63 = 0;
								goto IL_162e;
							case 350:
								if (flag68)
								{
									num = 105;
									continue;
								}
								goto case 172;
							case 105:
								num2 = 0;
								num60 = num10 - 1;
								num = 12;
								continue;
							case 22:
								num = ((Math.Abs(vector4.x) > 0.1) ? 218 : 86);
								continue;
							case 86:
								num = 221;
								continue;
							case 221:
								num61 = ((Math.Abs(vector4.y) > 0.1) ? 1 : 0);
								goto IL_16eb;
							case 218:
								num61 = 1;
								goto IL_16eb;
							case 151:
								if (flag67)
								{
									num = 192;
									continue;
								}
								num60--;
								num = 3;
								continue;
							case 192:
								index4 = num60;
								num2 = 1;
								num = 142;
								continue;
							case 3:
							case 12:
								flag66 = num60 > 0;
								num = 28;
								continue;
							case 28:
								if (flag66)
								{
									vector4 = polyline.GetPointAt(num60) - polyline.GetPointAt(num10);
									num = 22;
								}
								else
								{
									num = 291;
								}
								continue;
							case 142:
							case 291:
								flag65 = num2 == 0;
								num = 268;
								continue;
							case 268:
								if (flag65)
								{
									num = 144;
									continue;
								}
								goto case 338;
							case 144:
								num57 = polyline.NumberOfVertices - 1;
								num = 4;
								continue;
							case 74:
								num = ((Math.Abs(vector3.x) > 0.1) ? 364 : 26);
								continue;
							case 26:
								num = 315;
								continue;
							case 315:
								num58 = ((Math.Abs(vector3.y) > 0.1) ? 1 : 0);
								goto IL_1822;
							case 364:
								num58 = 1;
								goto IL_1822;
							case 372:
								if (flag63)
								{
									num = 215;
									continue;
								}
								num57--;
								num = 355;
								continue;
							case 215:
								index4 = num57;
								num = 242;
								continue;
							case 4:
							case 355:
								flag61 = num57 > num10;
								num = 158;
								continue;
							case 158:
								if (flag61)
								{
									vector3 = polyline.GetPointAt(num57) - polyline.GetPointAt(num10);
									num = 74;
								}
								else
								{
									num = 230;
								}
								continue;
							case 230:
							case 242:
								num = 338;
								continue;
							case 338:
								num = 172;
								continue;
							case 172:
							{
								num28 = vector3.x * vector4.x + vector3.y * vector4.y;
								double num39 = (polyline.GetPointAt(num10).x - polyline.GetPointAt(index4).x) * (polyline.GetPointAt(index3).y - polyline.GetPointAt(num10).y);
								double num40 = (polyline.GetPointAt(num10).y - polyline.GetPointAt(index4).y) * (polyline.GetPointAt(index3).x - polyline.GetPointAt(num10).x);
								num26 = num39 - num40;
								num = 267;
								continue;
							}
							case 267:
								num = ((!(num28 >= 0.0)) ? 284 : 353);
								continue;
							case 353:
								num = 274;
								continue;
							case 274:
								num56 = ((num26 > 0.0) ? 1 : 0);
								goto IL_19a4;
							case 284:
								num56 = 0;
								goto IL_19a4;
							case 177:
								num = ((!flag60) ? 206 : 67);
								continue;
							case 67:
							{
								LitMath.Vector2 pointAt2 = polyline.GetPointAt(num10);
								polyline.SetFirstP(pointAt2);
								num = 68;
								continue;
							}
							case 93:
							case 206:
							case 371:
								num10++;
								num = 14;
								continue;
							case 14:
							case 82:
								flag58 = num10 < polyline.NumberOfVertices;
								num = 359;
								continue;
							case 359:
								if (flag58)
								{
									vector3 = default;
									vector4 = default;
									num28 = 0.0;
									num26 = 0.0;
									double num39 = 0.0;
									double num40 = 0.0;
									index3 = 0;
									index4 = 0;
									num2 = 0;
									flag59 = num10 == 0;
									num = 202;
								}
								else
								{
									num = 99;
								}
								continue;
							case 48:
							case 68:
							case 99:
							case 134:
								num = 145;
								continue;
							case 135:
								if (flag57)
								{
									num = 188;
									continue;
								}
								goto case 145;
							case 188:
								polySline = (PolySline)current;
								num8 = 0;
								num = 21;
								continue;
							case 115:
								if (flag5)
								{
									num = 2;
									continue;
								}
								flag43 = num8 == polySline.NumberOfVertices - 1;
								num = 154;
								continue;
							case 2:
								vector = polySline.GetPointAt(num8 + 1) - polySline.GetPointAt(num8);
								index = num8 + 1;
								num = 344;
								continue;
							case 344:
								num = ((!(Math.Abs(vector.x) < 0.1)) ? 1 : 58);
								continue;
							case 58:
								num = 266;
								continue;
							case 266:
								num54 = ((Math.Abs(vector.y) < 0.1) ? 1 : 0);
								goto IL_1b8c;
							case 1:
								num54 = 0;
								goto IL_1b8c;
							case 244:
								if (flag55)
								{
									num = 107;
									continue;
								}
								goto case 37;
							case 107:
								num51 = num8 + 1;
								num = 232;
								continue;
							case 100:
								num = ((Math.Abs(vector.x) > 0.1) ? 32 : 33);
								continue;
							case 33:
								num = 25;
								continue;
							case 25:
								num52 = ((Math.Abs(vector.y) > 0.1) ? 1 : 0);
								goto IL_1c46;
							case 32:
								num52 = 1;
								goto IL_1c46;
							case 229:
								if (flag52)
								{
									num = 78;
									continue;
								}
								num51++;
								num = 345;
								continue;
							case 78:
								index = num51;
								num = 179;
								continue;
							case 232:
							case 345:
								flag50 = num51 < polySline.NumberOfVertices;
								num = 71;
								continue;
							case 71:
								if (flag50)
								{
									vector = polySline.GetPointAt(num51) - polySline.GetPointAt(num8);
									num = 100;
								}
								else
								{
									num = 276;
								}
								continue;
							case 179:
							case 276:
								num = 37;
								continue;
							case 37:
								vector2 = polySline.GetPointAt(polySline.NumberOfVertices - 1) - polySline.GetPointAt(num8);
								index2 = polySline.NumberOfVertices - 1;
								num = 124;
								continue;
							case 124:
								num = ((!(Math.Abs(vector2.x) < 0.1)) ? 200 : 352);
								continue;
							case 352:
								num = 255;
								continue;
							case 255:
								num50 = ((Math.Abs(vector2.y) < 0.1) ? 1 : 0);
								goto IL_1d5b;
							case 200:
								num50 = 0;
								goto IL_1d5b;
							case 11:
								if (flag49)
								{
									num = 136;
									continue;
								}
								goto case 289;
							case 136:
								num47 = polySline.NumberOfVertices - 2;
								num = 279;
								continue;
							case 337:
								num = ((Math.Abs(vector2.x) > 0.1) ? 159 : 310);
								continue;
							case 310:
								num = 103;
								continue;
							case 103:
								num49 = ((Math.Abs(vector2.y) > 0.1) ? 1 : 0);
								goto IL_1e1a;
							case 159:
								num49 = 1;
								goto IL_1e1a;
							case 360:
								if (flag48)
								{
									num = 250;
									continue;
								}
								num47--;
								num = 189;
								continue;
							case 250:
								index2 = num47;
								num = 101;
								continue;
							case 189:
							case 279:
								flag47 = num47 > 0;
								num = 10;
								continue;
							case 10:
								if (flag47)
								{
									vector2 = polySline.GetPointAt(num47) - polySline.GetPointAt(num8);
									num = 337;
								}
								else
								{
									num = 8;
								}
								continue;
							case 8:
							case 101:
								num = 289;
								continue;
							case 289:
								num3 = vector.x * vector2.x + vector.y * vector2.y;
								flag46 = num3 >= 0.0;
								num = 182;
								continue;
							case 182:
								if (flag46)
								{
									num = 152;
									continue;
								}
								goto case 358;
							case 152:
							{
								double num5 = (polySline.GetPointAt(num8).x - polySline.GetPointAt(index2).x) * (polySline.GetPointAt(index).y - polySline.GetPointAt(num8).y);
								double num6 = (polySline.GetPointAt(num8).y - polySline.GetPointAt(index2).y) * (polySline.GetPointAt(index).x - polySline.GetPointAt(num8).x);
								num4 = num5 - num6;
								flag44 = num4 > 0.0;
								num = 231;
								continue;
							}
							case 231:
								num = ((!flag44) ? 358 : 330);
								continue;
							case 330:
								polySline.StartPIndex = num8;
								num = 178;
								continue;
							case 358:
								num = 324;
								continue;
							case 154:
								if (flag43)
								{
									num = 123;
									continue;
								}
								vector = polySline.GetPointAt(num8 + 1) - polySline.GetPointAt(num8);
								index = num8 + 1;
								num = 96;
								continue;
							case 123:
								vector = polySline.GetPointAt(0) - polySline.GetPointAt(num8);
								index = 0;
								num = 306;
								continue;
							case 306:
								num = ((!(Math.Abs(vector.x) < 0.1)) ? 16 : 264);
								continue;
							case 264:
								num = 322;
								continue;
							case 322:
								num45 = ((Math.Abs(vector.y) < 0.1) ? 1 : 0);
								goto IL_208a;
							case 16:
								num45 = 0;
								goto IL_208a;
							case 45:
								if (flag41)
								{
									num = 303;
									continue;
								}
								goto case 234;
							case 303:
								num7 = 0;
								num42 = num8 + 1;
								num = 97;
								continue;
							case 174:
								num = ((Math.Abs(vector.x) > 0.1) ? 195 : 118);
								continue;
							case 118:
								num = 340;
								continue;
							case 340:
								num43 = ((Math.Abs(vector.y) > 0.1) ? 1 : 0);
								goto IL_2147;
							case 195:
								num43 = 1;
								goto IL_2147;
							case 112:
								if (flag39)
								{
									num = 333;
									continue;
								}
								num42++;
								num = 34;
								continue;
							case 333:
								index = num42;
								num7 = 1;
								num = 347;
								continue;
							case 34:
							case 97:
								flag38 = num42 < polySline.NumberOfVertices;
								num = 203;
								continue;
							case 203:
								if (flag38)
								{
									vector = polySline.GetPointAt(num42) - polySline.GetPointAt(num8);
									num = 174;
								}
								else
								{
									num = 293;
								}
								continue;
							case 293:
							case 347:
								flag37 = num7 == 0;
								num = 110;
								continue;
							case 110:
								if (flag37)
								{
									num = 7;
									continue;
								}
								goto case 84;
							case 7:
								num37 = 0;
								num = 147;
								continue;
							case 258:
								num = ((Math.Abs(vector.x) > 0.1) ? 63 : 220);
								continue;
							case 220:
								num = 111;
								continue;
							case 111:
								num38 = ((Math.Abs(vector.y) > 0.1) ? 1 : 0);
								goto IL_227c;
							case 63:
								num38 = 1;
								goto IL_227c;
							case 265:
								if (flag35)
								{
									num = 128;
									continue;
								}
								num37++;
								num = 304;
								continue;
							case 128:
								index = num37;
								num = 127;
								continue;
							case 147:
							case 304:
								flag33 = num37 < num8;
								num = 104;
								continue;
							case 104:
								if (flag33)
								{
									vector = polySline.GetPointAt(num37) - polySline.GetPointAt(num8);
									num = 258;
								}
								else
								{
									num = 294;
								}
								continue;
							case 127:
							case 294:
								num = 84;
								continue;
							case 84:
								num = 234;
								continue;
							case 234:
								vector2 = polySline.GetPointAt(num8 - 1) - polySline.GetPointAt(num8);
								index2 = num8 - 1;
								num = 19;
								continue;
							case 19:
								num = ((!(Math.Abs(vector2.x) < 0.1)) ? 367 : 166);
								continue;
							case 166:
								num = 87;
								continue;
							case 87:
								num36 = ((Math.Abs(vector2.y) < 0.1) ? 1 : 0);
								goto IL_2391;
							case 367:
								num36 = 0;
								goto IL_2391;
							case 129:
								if (flag32)
								{
									num = 214;
									continue;
								}
								goto case 153;
							case 214:
								num32 = num8 - 1;
								num = 288;
								continue;
							case 79:
								num = ((Math.Abs(vector2.x) > 0.1) ? 197 : 81);
								continue;
							case 81:
								num = 233;
								continue;
							case 233:
								num34 = ((Math.Abs(vector2.y) > 0.1) ? 1 : 0);
								goto IL_244b;
							case 197:
								num34 = 1;
								goto IL_244b;
							case 356:
								if (flag31)
								{
									num = 217;
									continue;
								}
								num32--;
								num = 374;
								continue;
							case 217:
								index2 = num32;
								num = 94;
								continue;
							case 288:
							case 374:
								flag29 = num32 > 0;
								num = 66;
								continue;
							case 66:
								if (flag29)
								{
									vector2 = polySline.GetPointAt(num32) - polySline.GetPointAt(num8);
									num = 79;
								}
								else
								{
									num = 83;
								}
								continue;
							case 83:
							case 94:
								num = 153;
								continue;
							case 153:
							{
								num3 = vector.x * vector2.x + vector.y * vector2.y;
								double num5 = (polySline.GetPointAt(num8).x - polySline.GetPointAt(index2).x) * (polySline.GetPointAt(index).y - polySline.GetPointAt(num8).y);
								double num6 = (polySline.GetPointAt(num8).y - polySline.GetPointAt(index2).y) * (polySline.GetPointAt(index).x - polySline.GetPointAt(num8).x);
								num4 = num5 - num6;
								num = 53;
								continue;
							}
							case 53:
								num = ((!(num3 >= 0.0)) ? 156 : 76);
								continue;
							case 76:
								num = 314;
								continue;
							case 314:
								num31 = ((num4 > 0.0) ? 1 : 0);
								goto IL_25bd;
							case 156:
								num31 = 0;
								goto IL_25bd;
							case 130:
								num = ((!flag27) ? 56 : 126);
								continue;
							case 126:
								polySline.StartPIndex = num8;
								num = 139;
								continue;
							case 96:
								num = ((!(Math.Abs(vector.x) < 0.1)) ? 191 : 91);
								continue;
							case 91:
								num = 60;
								continue;
							case 60:
								num29 = ((Math.Abs(vector.y) < 0.1) ? 1 : 0);
								goto IL_2692;
							case 191:
								num29 = 0;
								goto IL_2692;
							case 164:
								if (flag26)
								{
									num = 277;
									continue;
								}
								goto case 6;
							case 277:
								num7 = 0;
								num23 = num8 + 1;
								num = 283;
								continue;
							case 271:
								num = ((Math.Abs(vector.x) > 0.1) ? 349 : 365);
								continue;
							case 365:
								num = 5;
								continue;
							case 5:
								num27 = ((Math.Abs(vector.y) > 0.1) ? 1 : 0);
								goto IL_274f;
							case 349:
								num27 = 1;
								goto IL_274f;
							case 168:
								if (flag25)
								{
									num = 228;
									continue;
								}
								num23++;
								num = 223;
								continue;
							case 228:
								index = num23;
								num7 = 1;
								num = 318;
								continue;
							case 223:
							case 283:
								flag24 = num23 < polySline.NumberOfVertices;
								num = 169;
								continue;
							case 169:
								if (flag24)
								{
									vector = polySline.GetPointAt(num23) - polySline.GetPointAt(num8);
									num = 271;
								}
								else
								{
									num = 0;
								}
								continue;
							case 0:
							case 318:
								flag22 = num7 == 0;
								num = 137;
								continue;
							case 137:
								if (flag22)
								{
									num = 183;
									continue;
								}
								goto case 165;
							case 183:
								num21 = 0;
								num = 251;
								continue;
							case 98:
								num = ((Math.Abs(vector.x) > 0.1) ? 157 : 88);
								continue;
							case 88:
								num = 210;
								continue;
							case 210:
								num22 = ((Math.Abs(vector.y) > 0.1) ? 1 : 0);
								goto IL_2884;
							case 157:
								num22 = 1;
								goto IL_2884;
							case 237:
								if (flag18)
								{
									num = 320;
									continue;
								}
								num21++;
								num = 262;
								continue;
							case 320:
								index = num21;
								num = 54;
								continue;
							case 251:
							case 262:
								flag17 = num21 < num8;
								num = 316;
								continue;
							case 316:
								if (flag17)
								{
									vector = polySline.GetPointAt(num21) - polySline.GetPointAt(num8);
									num = 98;
								}
								else
								{
									num = 211;
								}
								continue;
							case 54:
							case 211:
								num = 165;
								continue;
							case 165:
								num = 6;
								continue;
							case 6:
								vector2 = polySline.GetPointAt(num8 - 1) - polySline.GetPointAt(num8);
								index2 = num8 - 1;
								num = 346;
								continue;
							case 346:
								num = ((!(Math.Abs(vector2.x) < 0.1)) ? 213 : 47);
								continue;
							case 47:
								num = 149;
								continue;
							case 149:
								num20 = ((Math.Abs(vector2.y) < 0.1) ? 1 : 0);
								goto IL_2999;
							case 213:
								num20 = 0;
								goto IL_2999;
							case 282:
								if (flag16)
								{
									num = 155;
									continue;
								}
								goto case 119;
							case 155:
								num7 = 0;
								num16 = num8 - 1;
								num = 241;
								continue;
							case 18:
								num = ((Math.Abs(vector2.x) > 0.1) ? 73 : 190);
								continue;
							case 190:
								num = 245;
								continue;
							case 245:
								num18 = ((Math.Abs(vector2.y) > 0.1) ? 1 : 0);
								goto IL_2a56;
							case 73:
								num18 = 1;
								goto IL_2a56;
							case 261:
								if (flag14)
								{
									num = 57;
									continue;
								}
								num16--;
								num = 236;
								continue;
							case 57:
								index2 = num16;
								num7 = 1;
								num = 44;
								continue;
							case 236:
							case 241:
								flag13 = num16 > 0;
								num = 321;
								continue;
							case 321:
								if (flag13)
								{
									vector2 = polySline.GetPointAt(num16) - polySline.GetPointAt(num8);
									num = 18;
								}
								else
								{
									num = 297;
								}
								continue;
							case 44:
							case 297:
								flag12 = num7 == 0;
								num = 13;
								continue;
							case 13:
								if (flag12)
								{
									num = 148;
									continue;
								}
								goto case 309;
							case 148:
								num12 = polySline.NumberOfVertices - 1;
								num = 170;
								continue;
							case 176:
								num = ((Math.Abs(vector.x) > 0.1) ? 290 : 216);
								continue;
							case 216:
								num = 125;
								continue;
							case 125:
								num15 = ((Math.Abs(vector.y) > 0.1) ? 1 : 0);
								goto IL_2b8d;
							case 290:
								num15 = 1;
								goto IL_2b8d;
							case 198:
								if (flag11)
								{
									num = 65;
									continue;
								}
								num12--;
								num = 311;
								continue;
							case 65:
								index2 = num12;
								num = 131;
								continue;
							case 170:
							case 311:
								flag9 = num12 > num8;
								num = 313;
								continue;
							case 313:
								if (flag9)
								{
									vector = polySline.GetPointAt(num12) - polySline.GetPointAt(num8);
									num = 176;
								}
								else
								{
									num = 42;
								}
								continue;
							case 42:
							case 131:
								num = 309;
								continue;
							case 309:
								num = 119;
								continue;
							case 119:
							{
								num3 = vector.x * vector2.x + vector.y * vector2.y;
								double num5 = (polySline.GetPointAt(num8).x - polySline.GetPointAt(index2).x) * (polySline.GetPointAt(index).y - polySline.GetPointAt(num8).y);
								double num6 = (polySline.GetPointAt(num8).y - polySline.GetPointAt(index2).y) * (polySline.GetPointAt(index).x - polySline.GetPointAt(num8).x);
								num4 = num5 - num6;
								num = 27;
								continue;
							}
							case 27:
								num = ((!(num3 >= 0.0)) ? 194 : 69);
								continue;
							case 69:
								num = 184;
								continue;
							case 184:
								num11 = ((num4 > 0.0) ? 1 : 0);
								goto IL_2d0f;
							case 194:
								num11 = 0;
								goto IL_2d0f;
							case 77:
								num = ((!flag7) ? 370 : 62);
								continue;
							case 62:
								polySline.StartPIndex = num8;
								num = 243;
								continue;
							case 56:
							case 324:
							case 370:
								num8++;
								num = 227;
								continue;
							case 21:
							case 227:
								flag4 = num8 < polySline.NumberOfVertices;
								num = 239;
								continue;
							case 239:
								if (flag4)
								{
									vector = default;
									vector2 = default;
									num3 = 0.0;
									num4 = 0.0;
									double num5 = 0.0;
									double num6 = 0.0;
									index = 0;
									index2 = 0;
									num7 = 0;
									flag5 = num8 == 0;
									num = 115;
								}
								else
								{
									num = 181;
								}
								continue;
							case 139:
							case 178:
							case 181:
							case 243:
								num = 368;
								continue;
							case 145:
							case 209:
							case 368:
								num = 141;
								continue;
							default:
								num = 246;
								continue;
							case 246:
								if (enumerator.MoveNext())
								{
									current = enumerator.Current;
									flag2 = current is Line;
									num = 72;
								}
								else
								{
									num = 52;
								}
								continue;
							case 52:
								num = 106;
								continue;
							case 106:
								break;
								IL_2d0f:
								flag7 = (byte)num11 != 0;
								num = 77;
								continue;
								IL_2b8d:
								flag11 = (byte)num15 != 0;
								num = 198;
								continue;
								IL_13e4:
								flag8 = (byte)num14 != 0;
								num = 85;
								continue;
								IL_2a56:
								flag14 = (byte)num18 != 0;
								num = 261;
								continue;
								IL_2999:
								flag16 = (byte)num20 != 0;
								num = 282;
								continue;
								IL_1327:
								flag15 = (byte)num19 != 0;
								num = 146;
								continue;
								IL_2884:
								flag18 = (byte)num22 != 0;
								num = 237;
								continue;
								IL_1247:
								flag21 = (byte)num25 != 0;
								num = 113;
								continue;
								IL_274f:
								flag25 = (byte)num27 != 0;
								num = 168;
								continue;
								IL_2692:
								flag26 = (byte)num29 != 0;
								num = 164;
								continue;
								IL_0a99:
								flag19 = (byte)num24 != 0;
								num = 122;
								continue;
								IL_25bd:
								flag27 = (byte)num31 != 0;
								num = 130;
								continue;
								IL_244b:
								flag31 = (byte)num34 != 0;
								num = 356;
								continue;
								IL_10d5:
								flag30 = (byte)num35 != 0;
								num = 89;
								continue;
								IL_2391:
								flag32 = (byte)num36 != 0;
								num = 129;
								continue;
								IL_227c:
								flag35 = (byte)num38 != 0;
								num = 265;
								continue;
								IL_101b:
								flag36 = (byte)num41 != 0;
								num = 51;
								continue;
								IL_2147:
								flag39 = (byte)num43 != 0;
								num = 112;
								continue;
								IL_208a:
								flag41 = (byte)num45 != 0;
								num = 45;
								continue;
								IL_09da:
								flag34 = (byte)num44 != 0;
								num = 207;
								continue;
								IL_0f06:
								flag45 = (byte)num48 != 0;
								num = 108;
								continue;
								IL_1e1a:
								flag48 = (byte)num49 != 0;
								num = 360;
								continue;
								IL_080b:
								flag20 = (byte)num33 != 0;
								num = 116;
								continue;
								IL_1d5b:
								flag49 = (byte)num50 != 0;
								num = 11;
								continue;
								IL_1c46:
								flag52 = (byte)num52 != 0;
								num = 229;
								continue;
								IL_1b8c:
								flag55 = (byte)num54 != 0;
								num = 244;
								continue;
								IL_0dd1:
								flag56 = (byte)num55 != 0;
								num = 312;
								continue;
								IL_19a4:
								flag60 = (byte)num56 != 0;
								num = 177;
								continue;
								IL_1822:
								flag63 = (byte)num58 != 0;
								num = 372;
								continue;
								IL_0d14:
								flag64 = (byte)num59 != 0;
								num = 95;
								continue;
								IL_16eb:
								flag67 = (byte)num61 != 0;
								num = 151;
								continue;
								IL_162e:
								flag68 = (byte)num63 != 0;
								num = 350;
								continue;
								IL_08c5:
								flag62 = (byte)num62 != 0;
								num = 59;
								continue;
								IL_1519:
								flag72 = (byte)num65 != 0;
								num = 259;
								continue;
							}
							break;
						}
					}
					finally
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								if (enumerator != null)
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								enumerator.Dispose();
								num = 1;
								continue;
							case 1:
								break;
							}
							break;
						}
					}
					if (true)
					{
					}
					num = 1;
					continue;
				case 0:
					enumerator = block.GetEnumerator();
					num = 3;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	public void ᜯ()
	{
		int a_ = 3;
		switch (0)
		{
		}
		int num13 = default;
		bool flag6 = default;
		int num6 = default;
		List<LitMath.Vector2> sPlineVector = default;
		int num3 = default;
		List<LitMath.Vector2> list2 = default;
		bool flag14 = default;
		bool flag3 = default;
		bool flag11 = default;
		PolySline polySline = default;
		bool flag12 = default;
		bool flag16 = default;
		bool flag9 = default;
		int num9 = default;
		bool flag23 = default;
		bool flag18 = default;
		int num7 = default;
		int num4 = default;
		bool flag13 = default;
		bool flag10 = default;
		Entity current = default;
		IEnumerator<Entity> enumerator = default;
		bool flag8 = default;
		bool flag4 = default;
		int num5 = default;
		int num8 = default;
		int num2 = default;
		bool flag25 = default;
		int num10 = default;
		bool flag24 = default;
		bool flag22 = default;
		bool flag21 = default;
		int num11 = default;
		bool flag20 = default;
		bool flag19 = default;
		bool flag17 = default;
		bool flag15 = default;
		bool flag7 = default;
		bool flag5 = default;
		bool flag2 = default;
		while (true)
		{
			Block block = ᜉ.database.blockTable[Selections.b("⡤ࡦ൨\u0e6aŬ㱮Űቲᙴቶ", a_)] as Block;
			List<Entity> list = new List<Entity>();
			bool flag = block != null;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 0;
						continue;
					}
					return;
				case 2:
					try
					{
						num = 80;
						while (true)
						{
							int num14;
							int num12;
							switch (num)
							{
							case 73:
								num13--;
								num = 77;
								continue;
							case 5:
							case 44:
								flag6 = num6 < 4;
								num = 84;
								continue;
							case 84:
							{
								if (!flag6)
								{
									num = 2;
									continue;
								}
								LitMath.Vector2 vector3 = default;
								vector3 = sPlineVector[num3];
								list2.Add(vector3);
								num6++;
								num = 5;
								continue;
							}
							case 39:
							case 97:
								flag14 = sPlineVector[num3] == sPlineVector[num3 + 1];
								num = 49;
								continue;
							case 49:
								if (flag14)
								{
									num = 15;
									continue;
								}
								flag3 = num3 == 0;
								num = 56;
								continue;
							case 42:
							case 67:
								flag11 = num3 < polySline.NumberOfVertices - 1;
								num = 45;
								continue;
							case 45:
								if (!flag11)
								{
									num = 46;
									continue;
								}
								flag12 = num3 == 0;
								num = 11;
								continue;
							case 40:
								num = (flag16 ? 47 : 99);
								continue;
							case 31:
							case 72:
								flag9 = num9 < 4;
								num = 13;
								continue;
							case 13:
							{
								if (!flag9)
								{
									num = 9;
									continue;
								}
								LitMath.Vector2 vector5 = default;
								vector5 = sPlineVector[num3];
								list2.Add(vector5);
								num9++;
								num = 31;
								continue;
							}
							case 24:
							case 66:
								num = 23;
								continue;
							case 63:
								if (flag23)
								{
									num = 50;
									continue;
								}
								flag18 = num7 == polySline.NumberOfVertices - 1;
								num = 90;
								continue;
							case 4:
							case 23:
								num3++;
								num = 42;
								continue;
							case 55:
								num4++;
								num = 88;
								continue;
							case 6:
								if (flag13)
								{
									num = 94;
									continue;
								}
								flag10 = current is PolySline;
								num = 1;
								continue;
							case 18:
							case 95:
								num = 89;
								continue;
							case 28:
								num = 24;
								continue;
							case 46:
								num = 14;
								continue;
							case 14:
								num = ((num4 >= 4) ? 92 : 96);
								continue;
							default:
								num = 81;
								continue;
							case 81:
								if (enumerator.MoveNext())
								{
									current = enumerator.Current;
									flag13 = current is Line;
									num = 6;
								}
								else
								{
									num = 3;
								}
								continue;
							case 32:
								num = (flag8 ? 55 : 51);
								continue;
							case 16:
							case 93:
								flag4 = num5 < 4;
								num = 91;
								continue;
							case 91:
								if (flag4)
								{
									LitMath.Vector2 vector2 = default;
									vector2 = sPlineVector[0];
									list2.Add(vector2);
									num5++;
									num = 16;
								}
								else
								{
									num = 70;
								}
								continue;
							case 47:
								num4++;
								num = 73;
								continue;
							case 48:
								num = 8;
								continue;
							case 64:
								num = 65;
								continue;
							case 65:
								num14 = ((num4 > 0) ? 1 : 0);
								goto IL_0b1f;
							case 85:
							{
								LitMath.Vector2 vector7 = default;
								vector7 = sPlineVector[num3];
								list2.Add(vector7);
								num4 = 1;
								num8 = num2;
								num = 74;
								continue;
							}
							case 52:
							case 74:
								flag25 = num8 > 0;
								num = 86;
								continue;
							case 86:
								if (flag25)
								{
									flag8 = sPlineVector[num3] == sPlineVector[num8];
									num = 32;
								}
								else
								{
									num = 0;
								}
								continue;
							case 27:
								num9 = num4;
								num = 72;
								continue;
							case 50:
							{
								LitMath.Vector2 vector6 = default;
								vector6 = sPlineVector[num3];
								list2.Add(vector6);
								num10++;
								num = 33;
								continue;
							}
							case 38:
								num4 = 1;
								num13 = num2;
								num = 54;
								continue;
							case 41:
								num = 18;
								continue;
							case 53:
								polySline = (PolySline)current;
								list2 = new List<LitMath.Vector2>();
								sPlineVector = polySline.GetSPlineVector();
								num2 = 0;
								num4 = 0;
								num3 = 0;
								num = 67;
								continue;
							case 78:
							case 87:
								flag24 = num10 < 4;
								num = 21;
								continue;
							case 21:
								if (flag24)
								{
									num = 76;
									continue;
								}
								goto case 28;
							case 9:
								num = 58;
								continue;
							case 76:
								num6 = num10;
								num = 44;
								continue;
							case 34:
							case 35:
								flag22 = num7 <= polySline.NumberOfVertices - 1;
								num = 12;
								continue;
							case 12:
								if (flag22)
								{
									flag23 = sPlineVector[num3] == sPlineVector[num7];
									num = 63;
								}
								else
								{
									num = 78;
								}
								continue;
							case 60:
							case 79:
								num = 4;
								continue;
							case 70:
								num = 61;
								continue;
							case 30:
							case 75:
								flag21 = num11 < list2.Count;
								num = 19;
								continue;
							case 19:
								if (flag21)
								{
									polySline.AddIndex(list2[num11]);
									num11++;
									num = 30;
								}
								else
								{
									num = 41;
								}
								continue;
							case 59:
								num14 = 0;
								goto IL_0b1f;
							case 68:
							case 99:
								num = 36;
								continue;
							case 83:
								num10++;
								num = 82;
								continue;
							case 58:
							case 62:
								num = 79;
								continue;
							case 29:
								flag20 = sPlineVector[num3] == sPlineVector[0];
								num = 71;
								continue;
							case 71:
								if (flag20)
								{
									num = 83;
									continue;
								}
								goto case 82;
							case 94:
							{
								Line line = (Line)current;
								num = 95;
								continue;
							}
							case 82:
								flag19 = sPlineVector[num3] == sPlineVector[1];
								num = 69;
								continue;
							case 69:
								if (flag19)
								{
									num = 101;
									continue;
								}
								goto case 48;
							case 90:
								if (flag18)
								{
									num = 29;
									continue;
								}
								num3 = num7 - 1;
								num = 87;
								continue;
							case 15:
								flag17 = sPlineVector[num3] == sPlineVector[num2];
								num = 100;
								continue;
							case 100:
								if (flag17)
								{
									num = 85;
									continue;
								}
								num10 = 0;
								num7 = num3 + 1;
								num = 35;
								continue;
							case 54:
							case 77:
								flag15 = num13 > 0;
								num = 26;
								continue;
							case 26:
								if (flag15)
								{
									flag16 = sPlineVector[num3] == sPlineVector[num13];
									num = 40;
								}
								else
								{
									num = 68;
								}
								continue;
							case 11:
								if (!flag12)
								{
									num2 = num3 - 1;
									num = 39;
								}
								else
								{
									num = 57;
								}
								continue;
							case 96:
								num = 37;
								continue;
							case 37:
								num12 = ((num4 > 0) ? 1 : 0);
								goto IL_0c02;
							case 92:
								num12 = 0;
								goto IL_0c02;
							case 8:
								num = 17;
								continue;
							case 1:
								if (flag10)
								{
									num = 53;
									continue;
								}
								goto case 18;
							case 61:
								polySline.Clrear();
								num11 = 0;
								num = 75;
								continue;
							case 101:
								num10++;
								num = 48;
								continue;
							case 36:
								num = 22;
								continue;
							case 22:
								num = ((num4 < 4) ? 64 : 59);
								continue;
							case 88:
								num8--;
								num = 52;
								continue;
							case 17:
							case 33:
								num7++;
								num = 34;
								continue;
							case 10:
								if (!flag7)
								{
									LitMath.Vector2 vector4 = default;
									vector4 = sPlineVector[num3];
									list2.Add(vector4);
									num = 62;
								}
								else
								{
									num = 27;
								}
								continue;
							case 2:
								num = 28;
								continue;
							case 20:
								num5 = num4;
								num = 93;
								continue;
							case 0:
							case 51:
								num = 66;
								continue;
							case 43:
								flag5 = sPlineVector[num3] == sPlineVector[num2];
								num = 25;
								continue;
							case 25:
								if (flag5)
								{
									num = 38;
									continue;
								}
								goto case 36;
							case 56:
								if (!flag3)
								{
									LitMath.Vector2 vector = default;
									vector = sPlineVector[num3];
									list2.Add(vector);
									num = 60;
								}
								else
								{
									num = 43;
								}
								continue;
							case 57:
								num2 = polySline.NumberOfVertices - 1;
								num = 97;
								continue;
							case 98:
								if (flag2)
								{
									num = 20;
									continue;
								}
								goto case 61;
							case 3:
								num = 7;
								continue;
							case 7:
								break;
								IL_0c02:
								flag2 = (byte)num12 != 0;
								num = 98;
								continue;
								IL_0b1f:
								flag7 = (byte)num14 != 0;
								num = 10;
								continue;
							}
							break;
						}
					}
					finally
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								if (enumerator != null)
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								enumerator.Dispose();
								num = 0;
								continue;
							case 0:
								break;
							}
							break;
						}
					}
					if (true)
					{
					}
					_171A(A_0: true);
					num = 3;
					continue;
				case 0:
				{
					CombinateType combinateType = new CombinateType();
					enumerator = block.GetEnumerator();
					num = 2;
					continue;
				}
				case 3:
					return;
				}
				break;
			}
		}
	}

	public void _1717(double A_0, int A_1, int A_2)
	{
		int a_ = 15;
		switch (0)
		{
		}
		double num16 = default;
		double num2 = default;
		List<Entity> list8 = default;
		int num23 = default;
		Block block = default;
		List<List<IntPoint>> list2 = default;
		List<List<IntPoint>> list = default;
		bool flag37 = default;
		bool flag39 = default;
		bool flag40 = default;
		bool flag38 = default;
		IEnumerator<Entity> enumerator = default;
		bool flag17 = default;
		int num11 = default;
		LitMath.Vector2 point3 = default;
		int num12 = default;
		bool flag15 = default;
		int num19 = default;
		Polyline polyline3 = default;
		LitMath.Vector2 point = default;
		int num4 = default;
		int num10 = default;
		List<OutPutG.GroupPoint> list10 = default;
		OutPutG.GroupPoint groupPoint2 = default;
		PolySline polySline = default;
		List<OutPutG.GroupPoint> A_4 = default;
		int num21 = default;
		bool flag25 = default;
		int num20 = default;
		List<LitMath.Vector2> sPlineVector = default;
		Polyline polyline4 = default;
		bool flag12 = default;
		LitMath.Vector2 vector3 = default;
		bool flag13 = default;
		int num5 = default;
		Polyline polyline2 = default;
		int num3 = default;
		LitMath.Vector2 point2 = default;
		bool flag20 = default;
		bool flag32 = default;
		bool flag29 = default;
		int num7 = default;
		List<OutPutG.GroupPoint> A_3 = default;
		int num8 = default;
		List<IntPoint> list4 = default;
		bool flag24 = default;
		LitMath.Vector2 vector = default;
		bool flag4 = default;
		List<IntPoint> list7 = default;
		bool flag21 = default;
		int num17 = default;
		List<LitMath.Vector2> polylineAV2 = default;
		Polyline polyline = default;
		bool flag10 = default;
		bool flag11 = default;
		List<CombinateData> polylineAV = default;
		bool flag7 = default;
		int num6 = default;
		CombinateType combinateType = default;
		Entity current = default;
		bool flag36 = default;
		bool flag35 = default;
		bool flag34 = default;
		int num22 = default;
		bool flag33 = default;
		List<IntPoint> list6 = default;
		bool flag31 = default;
		bool flag30 = default;
		int num14 = default;
		int num15 = default;
		LitMath.Vector2 vector4 = default;
		int num18 = default;
		bool flag28 = default;
		bool flag27 = default;
		bool flag26 = default;
		bool flag23 = default;
		int num13 = default;
		OutPutG.GroupPoint groupPoint = default;
		bool flag6 = default;
		bool flag22 = default;
		bool flag19 = default;
		int num9 = default;
		List<OutPutG.GroupPoint> list3 = default;
		bool flag18 = default;
		bool flag16 = default;
		bool flag14 = default;
		bool flag9 = default;
		bool flag8 = default;
		bool flag5 = default;
		bool flag2 = default;
		bool flag3 = default;
		while (true)
		{
			bool flag = A_2 == 0;
			int num = 15;
			while (true)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 15:
					if (flag)
					{
						num = 4;
						continue;
					}
					A_0 = -1.0 * Math.Abs(A_0);
					num = 12;
					continue;
				case 0:
				{
					LitMath.Vector2 translation2 = new LitMath.Vector2(0.0, num16 + num2 + 10.0);
					list8[num23].Translate(translation2);
					list8[num23].color = LitCAD.Colors.Color.FromRGB(100, 0, 0);
					block.AppendEntity(list8[num23]);
					num = 1;
					continue;
				}
				case 16:
					num23 = 0;
					num = 18;
					continue;
				case 7:
				case 12:
				{
					ᜬ();
					ᜰ();
					list2 = new List<List<IntPoint>>();
					list = new List<List<IntPoint>>();
					num16 = 0.0;
					num2 = 0.0;
					List<List<List<IntPoint>>> list12 = new List<List<List<IntPoint>>>();
					block = ᜉ.database.blockTable[Selections.b("㱰ᱲᅴቶᕸ⡺ർṾ\ue280\ue682", a_)] as Block;
					list8 = new List<Entity>();
					flag37 = block != null;
					num = 11;
					continue;
				}
				case 11:
					if (flag37)
					{
						num = 5;
						continue;
					}
					goto case 9;
				case 1:
				case 13:
					num23++;
					num = 3;
					continue;
				case 6:
				{
					if (flag39)
					{
						num = 0;
						continue;
					}
					LitMath.Vector2 translation = new LitMath.Vector2(0.0, (num16 + num2 + 10.0) * 2.0);
					list8[num23].Translate(translation);
					list8[num23].color = LitCAD.Colors.Color.FromRGB(0, 0, 100);
					block.AppendEntity(list8[num23]);
					num = 13;
					continue;
				}
				case 8:
					num = 9;
					continue;
				case 5:
					flag40 = ᜉ.selections.Count > 0;
					num = 2;
					continue;
				case 2:
					if (flag40)
					{
						num = 10;
						continue;
					}
					goto case 16;
				case 3:
				case 18:
					flag38 = num23 < list8.Count;
					num = 17;
					continue;
				case 17:
					if (flag38)
					{
						flag39 = (double)A_1 > 0.1;
						num = 6;
					}
					else
					{
						num = 8;
					}
					continue;
				case 10:
				{
					CombinateType combinateType2 = new CombinateType();
					enumerator = block.GetEnumerator();
					num = 14;
					continue;
				}
				case 4:
					A_0 = Math.Abs(A_0);
					num = 7;
					continue;
				case 14:
					try
					{
						num = 3;
						while (true)
						{
							switch (num)
							{
							case 36:
							case 93:
								flag17 = num11 < list.Count;
								num = 104;
								continue;
							case 104:
								if (!flag17)
								{
									num = 43;
									continue;
								}
								point3 = default;
								num12 = 0;
								num = 32;
								continue;
							case 57:
							case 69:
								flag15 = num19 < list.Count;
								num = 12;
								continue;
							case 12:
								if (!flag15)
								{
									num = 15;
									continue;
								}
								polyline3 = new Polyline();
								point = default;
								num4 = 0;
								num = 68;
								continue;
							case 74:
							case 127:
								num10++;
								num = 28;
								continue;
							case 98:
							{
								list10.Add(groupPoint2);
								List<double> sPlineKnotVector = polySline.GetSPlineKnotVector();
								A_4 = new List<OutPutG.GroupPoint>();
								_1717(list10, sPlineKnotVector, ref A_4);
								num21 = 0;
								num = 94;
								continue;
							}
							case 6:
							case 87:
								flag25 = num20 < sPlineVector.Count;
								num = 81;
								continue;
							case 81:
							{
								if (!flag25)
								{
									num = 98;
									continue;
								}
								OutPutG.cncPoint cncPoint3 = new OutPutG.cncPoint();
								cncPoint3.X = sPlineVector[num20].x;
								cncPoint3.Y = sPlineVector[num20].y;
								groupPoint2.Points.Add(cncPoint3);
								num20++;
								num = 87;
								continue;
							}
							case 5:
								list8.Add(polyline4);
								num = 80;
								continue;
							case 32:
							case 60:
								flag12 = num12 < list[num11].Count;
								num = 9;
								continue;
							case 9:
								if (!flag12)
								{
									num = 63;
									continue;
								}
								vector3 = new LitMath.Vector2((double)list[num11][num12].X / ᜏ, (double)list[num11][num12].Y / ᜏ);
								_1717(vector3.x.ToString(), vector3.y.ToString());
								flag13 = num12 == 0;
								num = 95;
								continue;
							case 22:
								num5++;
								num = 2;
								continue;
							case 43:
								_1717(Selections.b("ɰᱲᥴɶ൸ቺቼᅾ", a_), Selections.b("䉰䁲䙴", a_));
								num5 = 0;
								num = 20;
								continue;
							case 110:
								polyline2.AddVertexAt(list[num3].Count, point2);
								num3++;
								num = 35;
								continue;
							case 89:
								if (flag20)
								{
									num = 96;
									continue;
								}
								goto case 14;
							case 65:
								flag32 = num2 < polySline.bounding.height;
								num = 39;
								continue;
							case 39:
								if (flag32)
								{
									num = 41;
									continue;
								}
								goto case 86;
							case 88:
							case 118:
								flag29 = num7 < A_3[num8].Points.Count;
								num = 17;
								continue;
							case 17:
							{
								if (!flag29)
								{
									num = 115;
									continue;
								}
								IntPoint item3 = new IntPoint((long)Math.Round(A_3[num8].Points[num7].X * ᜏ), (long)Math.Round(A_3[num8].Points[num7].Y * ᜏ), 0L);
								list4.Add(item3);
								_1717(item3.X.ToString(), item3.Y.ToString());
								num7++;
								num = 118;
								continue;
							}
							case 86:
								list10 = new List<OutPutG.GroupPoint>();
								groupPoint2 = new OutPutG.GroupPoint();
								num20 = 0;
								num = 6;
								continue;
							case 4:
							case 68:
								flag24 = num4 < list[num19].Count;
								num = 72;
								continue;
							case 72:
								if (!flag24)
								{
									num = 100;
									continue;
								}
								vector = new LitMath.Vector2((double)list[num19][num4].X / ᜏ, (double)list[num19][num4].Y / ᜏ);
								_1717(vector.x.ToString(), vector.y.ToString());
								flag4 = num4 == 0;
								num = 0;
								continue;
							case 58:
								list2.Add(list7);
								list = list2.Offset((long)(A_0 * ᜏ));
								polyline4 = new Polyline();
								_1717(Selections.b("ɰᱲᥴɶ൸ቺቼᅾ뎀", a_), Selections.b("䍰䅲䝴", a_));
								num11 = 0;
								num = 36;
								continue;
							case 113:
								num = 83;
								continue;
							case 45:
							case 112:
								flag21 = num17 < polylineAV2.Count;
								num = 122;
								continue;
							case 122:
							{
								if (!flag21)
								{
									num = 58;
									continue;
								}
								IntPoint item = new IntPoint((long)Math.Round(polylineAV2[num17].x * ᜏ), (long)Math.Round(polylineAV2[num17].y * ᜏ), 0L);
								list7.Add(item);
								_1717(item.X.ToString(), item.Y.ToString());
								num17++;
								num = 45;
								continue;
							}
							case 101:
								list2.Add(list4);
								num = 74;
								continue;
							case 97:
								num16 = polyline.bounding.top;
								num = 116;
								continue;
							case 95:
								if (flag13)
								{
									num = 128;
									continue;
								}
								goto case 123;
							case 64:
								if (flag10)
								{
									num = 106;
									continue;
								}
								flag11 = polylineAV[num10].PointTyte == 5;
								num = 120;
								continue;
							case 1:
							case 38:
								flag7 = num6 < list2[num5].Count;
								num = 129;
								continue;
							case 129:
								if (flag7)
								{
									LitMath.Vector2 vector2 = new LitMath.Vector2(list2[num5][num6].X, list2[num5][num6].Y);
									_1717(vector2.x.ToString(), vector2.y.ToString());
									num6++;
									num = 1;
								}
								else
								{
									num = 22;
								}
								continue;
							case 0:
								if (flag4)
								{
									num = 70;
									continue;
								}
								goto case 48;
							case 70:
								point = vector;
								num = 48;
								continue;
							case 100:
								polyline3.AddVertexAt(list[num19].Count, point);
								list8.Add(polyline3);
								num19++;
								num = 69;
								continue;
							case 128:
								point3 = vector3;
								num = 123;
								continue;
							case 103:
								num2 = combinateType.bounding.height;
								num = 25;
								continue;
							case 56:
							{
								list2.Clear();
								list.Clear();
								combinateType = (CombinateType)current;
								List<LitMath.Vector2> list11 = new List<LitMath.Vector2>();
								polylineAV = combinateType.GetPolylineAV();
								_1717(Selections.b("ɰᱲᥴɶ൸ቺቼᅾ", a_), Selections.b("䁰䉲䑴", a_));
								flag36 = num16 < combinateType.bounding.top;
								num = 126;
								continue;
							}
							case 126:
								if (flag36)
								{
									num = 99;
									continue;
								}
								goto case 50;
							case 50:
								flag35 = num2 < combinateType.bounding.height;
								num = 42;
								continue;
							case 42:
								if (flag35)
								{
									num = 103;
									continue;
								}
								goto case 25;
							case 84:
							case 94:
								flag34 = num21 < A_4.Count;
								num = 117;
								continue;
							case 117:
								if (!flag34)
								{
									num = 85;
									continue;
								}
								num22 = 0;
								num = 34;
								continue;
							case 21:
							case 34:
								flag33 = num22 < A_4[num21].Points.Count;
								num = 61;
								continue;
							case 61:
							{
								if (!flag33)
								{
									num = 67;
									continue;
								}
								IntPoint item4 = new IntPoint((long)Math.Round(A_4[num21].Points[num22].X * ᜏ), (long)Math.Round(A_4[num21].Points[num22].Y * ᜏ), 0L);
								list6.Add(item4);
								_1717(item4.X.ToString(), item4.Y.ToString());
								num22++;
								num = 21;
								continue;
							}
							case 85:
								_1717(Selections.b("ɰᱲᥴɶ൸ቺቼᅾ", a_), Selections.b("䁰䉲䑴", a_));
								list2.Add(list6);
								list = list2.Offset((long)(A_0 * ᜏ));
								polyline2 = new Polyline();
								_1717(Selections.b("ɰᱲᥴɶ൸ቺቼᅾ뎀", a_), Selections.b("䍰䅲䝴", a_));
								num3 = 0;
								num = 59;
								continue;
							case 49:
							case 80:
								flag31 = current is CombinateType;
								num = 46;
								continue;
							case 46:
								if (flag31)
								{
									num = 56;
									continue;
								}
								goto case 107;
							case 11:
							case 124:
								flag30 = num14 < list2[num15].Count;
								num = 40;
								continue;
							case 40:
							{
								if (!flag30)
								{
									num = 75;
									continue;
								}
								LitMath.Vector2 vector5 = new LitMath.Vector2(list2[num15][num14].X, list2[num15][num14].Y);
								_1717(vector5.x.ToString(), vector5.y.ToString());
								num14++;
								num = 124;
								continue;
							}
							case 96:
								point2 = vector4;
								num = 14;
								continue;
							case 67:
								num21++;
								num = 84;
								continue;
							case 106:
								num18 = 0;
								num = 66;
								continue;
							case 7:
							case 28:
								flag28 = num10 < polylineAV.Count;
								num = 33;
								continue;
							case 33:
								if (flag28)
								{
									list4 = new List<IntPoint>();
									flag10 = polylineAV[num10].PointTyte < 5;
									num = 64;
								}
								else
								{
									num = 24;
								}
								continue;
							case 99:
								num16 = combinateType.bounding.top;
								num = 50;
								continue;
							case 123:
								polyline4.AddVertexAt(num12, vector3);
								num12++;
								num = 60;
								continue;
							case 73:
							{
								list2.Clear();
								list.Clear();
								polyline = (Polyline)current;
								List<LitMath.Vector2> list9 = new List<LitMath.Vector2>();
								polylineAV2 = polyline.GetPolylineAV();
								list7 = new List<IntPoint>();
								flag27 = num16 < polyline.bounding.top;
								num = 78;
								continue;
							}
							case 78:
								if (flag27)
								{
									num = 97;
									continue;
								}
								goto case 116;
							case 44:
								_1717(Selections.b("ɰᱲᥴɶ൸ቺቼᅾ", a_), Selections.b("䁰䉲䑴", a_));
								num17 = 0;
								num = 112;
								continue;
							case 83:
								flag26 = current is Line;
								num = 92;
								continue;
							case 92:
								if (flag26)
								{
									num = 76;
									continue;
								}
								goto case 10;
							case 51:
							case 114:
								flag23 = num13 < polylineAV[num10]._vertices.Count;
								num = 19;
								continue;
							case 19:
							{
								if (!flag23)
								{
									num = 30;
									continue;
								}
								OutPutG.cncPoint cncPoint2 = new OutPutG.cncPoint();
								cncPoint2.X = polylineAV[num10]._vertices[num13].x;
								cncPoint2.Y = polylineAV[num10]._vertices[num13].y;
								groupPoint.Points.Add(cncPoint2);
								num13++;
								num = 114;
								continue;
							}
							case 120:
								if (flag11)
								{
									num = 23;
									continue;
								}
								goto case 74;
							case 41:
								num2 = polySline.bounding.height;
								num = 86;
								continue;
							case 55:
								list8.Add(polyline2);
								num = 49;
								continue;
							case 24:
								list = list2.Offset((long)(A_0 * ᜏ));
								_1717(Selections.b("ɰᱲᥴɶ൸ቺቼᅾ뎀", a_), Selections.b("䍰䅲䝴", a_));
								num19 = 0;
								num = 57;
								continue;
							case 119:
								num = (flag6 ? 113 : 18);
								continue;
							case 76:
							{
								Line line = (Line)current;
								num = 10;
								continue;
							}
							case 62:
							case 66:
								flag22 = num18 < polylineAV[num10]._vertices.Count;
								num = 47;
								continue;
							case 47:
								if (flag22)
								{
									IntPoint item2 = new IntPoint((long)Math.Round(polylineAV[num10]._vertices[num18].x * ᜏ), (long)Math.Round(polylineAV[num10]._vertices[num18].y * ᜏ), 0L);
									list4.Add(item2);
									_1717(item2.X.ToString(), item2.Y.ToString());
									num18++;
									num = 62;
								}
								else
								{
									num = 27;
								}
								continue;
							case 54:
							case 105:
								flag19 = num9 < list[num3].Count;
								num = 82;
								continue;
							case 82:
								if (flag19)
								{
									vector4 = new LitMath.Vector2((double)list[num3][num9].X / ᜏ, (double)list[num3][num9].Y / ᜏ);
									_1717(vector4.x.ToString(), vector4.y.ToString());
									flag20 = num9 == 0;
									num = 89;
								}
								else
								{
									num = 110;
								}
								continue;
							case 14:
								polyline2.AddVertexAt(num9, vector4);
								num9++;
								num = 54;
								continue;
							case 25:
								num10 = 0;
								num = 7;
								continue;
							case 63:
								polyline4.AddVertexAt(list[num11].Count, point3);
								num11++;
								num = 93;
								continue;
							case 75:
								num15++;
								num = 109;
								continue;
							case 115:
								num8++;
								num = 91;
								continue;
							case 30:
							{
								list3.Add(groupPoint);
								List<double> knot = polylineAV[num10].knot;
								A_3 = new List<OutPutG.GroupPoint>();
								_1717(list3, knot, ref A_3);
								num8 = 0;
								num = 26;
								continue;
							}
							case 125:
							{
								list2.Clear();
								list.Clear();
								polySline = (PolySline)current;
								List<LitMath.Vector2> list5 = new List<LitMath.Vector2>();
								sPlineVector = polySline.GetSPlineVector();
								list6 = new List<IntPoint>();
								flag18 = num16 < polySline.bounding.top;
								num = 90;
								continue;
							}
							case 90:
								if (flag18)
								{
									num = 13;
									continue;
								}
								goto case 65;
							case 48:
								polyline3.AddVertexAt(num4, vector);
								num4++;
								num = 4;
								continue;
							case 27:
								list2.Add(list4);
								num = 127;
								continue;
							case 15:
								_1717(Selections.b("ɰᱲᥴɶ൸ቺቼᅾ", a_), Selections.b("䉰䁲䙴", a_));
								num15 = 0;
								num = 31;
								continue;
							case 2:
							case 20:
								flag16 = num5 < list2.Count;
								num = 108;
								continue;
							case 108:
								if (flag16)
								{
									num6 = 0;
									num = 38;
								}
								else
								{
									num = 5;
								}
								continue;
							case 13:
								num16 = polySline.bounding.top;
								num = 65;
								continue;
							case 31:
							case 109:
								flag14 = num15 < list2.Count;
								num = 37;
								continue;
							case 37:
								if (flag14)
								{
									num14 = 0;
									num = 11;
								}
								else
								{
									num = 8;
								}
								continue;
							case 23:
								list3 = new List<OutPutG.GroupPoint>();
								groupPoint = new OutPutG.GroupPoint();
								num13 = 0;
								num = 51;
								continue;
							case 107:
								num = 79;
								continue;
							case 35:
							case 59:
								flag9 = num3 < list.Count;
								num = 77;
								continue;
							case 77:
								if (!flag9)
								{
									num = 55;
									continue;
								}
								point2 = default;
								num9 = 0;
								num = 105;
								continue;
							case 26:
							case 91:
								flag8 = num8 < A_3.Count;
								num = 111;
								continue;
							case 111:
								if (flag8)
								{
									num7 = 0;
									num = 88;
								}
								else
								{
									num = 101;
								}
								continue;
							case 8:
								num = 107;
								continue;
							default:
								num = 52;
								continue;
							case 52:
								if (enumerator.MoveNext())
								{
									current = enumerator.Current;
									flag6 = ᜉ.selections.IsObjectSelected(current.id);
									num = 119;
								}
								else
								{
									num = 53;
								}
								continue;
							case 10:
								flag5 = current is Polyline;
								num = 16;
								continue;
							case 16:
								if (flag5)
								{
									num = 73;
									continue;
								}
								flag2 = current is PolySline;
								num = 29;
								continue;
							case 116:
								flag3 = num2 < polyline.bounding.height;
								num = 102;
								continue;
							case 102:
								if (flag3)
								{
									num = 121;
									continue;
								}
								goto case 44;
							case 29:
								if (flag2)
								{
									num = 125;
									continue;
								}
								goto case 49;
							case 121:
								num2 = polyline.bounding.height;
								num = 44;
								continue;
							case 53:
								num = 71;
								continue;
							case 71:
								break;
							}
							break;
						}
					}
					finally
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								if (enumerator != null)
								{
									num = 1;
									continue;
								}
								break;
							case 1:
								enumerator.Dispose();
								num = 2;
								continue;
							case 2:
								break;
							}
							break;
						}
					}
					num = 16;
					continue;
				case 9:
					_171A(A_0: true);
					return;
				}
				break;
			}
		}
	}

	public void _1718(double A_0)
	{
		int a_ = 5;
		switch (0)
		{
		}
		int num2 = default;
		IEnumerator<Entity> enumerator = default;
		bool flag4 = default;
		bool flag3 = default;
		Entity current = default;
		bool flag2 = default;
		while (true)
		{
			Block block = ᜉ.database.blockTable[Selections.b("⩦٨ཪ\u086c\u036e≰Ͳᑴᑶᱸ", a_)] as Block;
			List<Entity> list = new List<Entity>();
			bool flag = block != null;
			int num = 10;
			while (true)
			{
				switch (num)
				{
				case 10:
					if (flag)
					{
						num = 4;
						continue;
					}
					goto case 8;
				case 8:
					num2 = 0;
					num = 3;
					continue;
				case 9:
				{
					CombinateType combinateType = new CombinateType();
					enumerator = block.GetEnumerator();
					num = 2;
					continue;
				}
				case 0:
					if (1 == 0)
					{
					}
					goto case 3;
				case 4:
					flag4 = ᜉ.selections.Count > 0;
					num = 5;
					continue;
				case 5:
					if (flag4)
					{
						num = 9;
						continue;
					}
					goto case 7;
				case 7:
					num = 8;
					continue;
				case 3:
					flag3 = num2 < list.Count;
					num = 6;
					continue;
				case 6:
					if (flag3)
					{
						block.AppendEntity(list[num2]);
						num2++;
						num = 0;
					}
					else
					{
						num = 1;
					}
					continue;
				case 1:
					return;
				case 2:
					try
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								num = 5;
								continue;
							case 5:
								if (!enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								current = enumerator.Current;
								flag2 = current is Line;
								num = 3;
								continue;
							case 7:
								num = 6;
								continue;
							case 3:
								if (flag2)
								{
									num = 1;
									continue;
								}
								goto case 7;
							case 1:
							{
								Line line = (Line)current;
								List<LitMath.Vector2> list2 = new List<LitMath.Vector2>();
								List<LitMath.Vector2> list3 = new List<LitMath.Vector2>();
								list2.Add(line.startPoint);
								list2.Add(line.endPoint);
								list3 = _1717(list2, A_0);
								Line line2 = new Line();
								line2.startPoint = list3[0];
								line2.endPoint = list3[1];
								list.Add(line2);
								num = 7;
								continue;
							}
							case 2:
								num = 4;
								continue;
							case 4:
								break;
							}
							break;
						}
					}
					finally
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								if (enumerator != null)
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								enumerator.Dispose();
								num = 2;
								continue;
							case 2:
								break;
							}
							break;
						}
					}
					num = 7;
					continue;
				}
				break;
			}
		}
	}

	public List<LitMath.Vector2> _1718(List<LitMath.Vector2> A_0, double A_1 = -2.0)
	{
		switch (0)
		{
		}
		int count = default;
		int num5 = default;
		int num6 = default;
		int num2 = default;
		LitMath.Vector2 vector2 = default;
		LitMath.Vector2 vector3 = default;
		bool flag4 = default;
		bool flag5 = default;
		double num3 = default;
		bool flag22 = default;
		int num24 = default;
		bool flag19 = default;
		LitMath.Vector2 vector = default;
		bool flag2 = default;
		double num15 = default;
		double num19 = default;
		double num21 = default;
		double num16 = default;
		double num20 = default;
		int num17 = default;
		int num8 = default;
		int num14 = default;
		int num25 = default;
		LitMath.Vector2 item = default;
		LitMath.Vector2 A_3 = default;
		bool flag3 = default;
		bool flag16 = default;
		bool flag14 = default;
		double num9 = default;
		double num12 = default;
		double num10 = default;
		double num13 = default;
		double num11 = default;
		bool flag9 = default;
		LitMath.Vector2 A_2 = default;
		List<LitMath.Vector2> result = default;
		bool flag6 = default;
		double num29 = default;
		double num31 = default;
		double num27 = default;
		bool flag25 = default;
		double num22 = default;
		bool flag8 = default;
		bool flag24 = default;
		bool flag23 = default;
		bool flag18 = default;
		bool flag21 = default;
		bool flag20 = default;
		int num4 = default;
		bool flag17 = default;
		bool flag15 = default;
		bool flag7 = default;
		bool flag13 = default;
		bool flag12 = default;
		bool flag11 = default;
		bool flag10 = default;
		while (true)
		{
			List<LitMath.Vector2> list = new List<LitMath.Vector2>();
			bool flag = Math.Abs(A_1) < 0.001;
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 6:
				{
					if (flag)
					{
						num = 75;
						continue;
					}
					count = A_0.Count;
					num5 = 0;
					num6 = 0;
					int num7 = 0;
					num2 = 0;
					num = 44;
					continue;
				}
				case 7:
				case 71:
					num = 15;
					continue;
				case 66:
					vector2 = A_0[num2];
					num = 3;
					continue;
				case 3:
					vector3 = A_0[(num2 != 0) ? (num2 - 1) : (count - 1)];
					num = 62;
					continue;
				case 58:
					if (flag4)
					{
						num = 18;
						continue;
					}
					flag5 = num3 < 0.0;
					num = 27;
					continue;
				case 20:
					if (flag22)
					{
						num = 30;
						continue;
					}
					num24--;
					num = 56;
					continue;
				case 82:
					if (flag19)
					{
						num = 64;
						continue;
					}
					goto case 66;
				case 28:
					num = 34;
					continue;
				case 62:
				{
					vector = A_0[(num2 != count - 1) ? (num2 + 1) : 0];
					num6 = 0;
					num5 = 0;
					int num7 = 0;
					flag2 = num2 == 0;
					num = 86;
					continue;
				}
				case 73:
					num15 = num19 / num21;
					num16 = num20 / num21;
					num = 0;
					continue;
				case 61:
					num17 = 0;
					num = 21;
					continue;
				case 30:
					vector3 = A_0[num24];
					num8 = 1;
					num = 70;
					continue;
				case 45:
				case 63:
				case 77:
					num2++;
					num = 49;
					continue;
				case 48:
					vector = A_0[num14];
					num25 = 1;
					num = 85;
					continue;
				case 24:
					num25 = 0;
					num14 = num5;
					num = 43;
					continue;
				case 79:
					item = A_3;
					num = 83;
					continue;
				case 40:
					if (!flag3)
					{
						num5 = num2 + 1;
						num = 37;
					}
					else
					{
						num = 10;
					}
					continue;
				case 16:
					num = 57;
					continue;
				case 34:
					num19 = vector3.x - vector2.x;
					num20 = vector3.y - vector2.y;
					num21 = Math.Sqrt(num19 * num19 + num20 * num20);
					num15 = 0.0;
					num16 = 0.0;
					flag16 = Math.Abs(num21) > 0.001;
					num = 88;
					continue;
				case 88:
					num = ((!flag16) ? 45 : 73);
					continue;
				case 57:
					flag14 = vector2 == vector;
					num = 41;
					continue;
				case 41:
					if (flag14)
					{
						num = 24;
						continue;
					}
					goto case 34;
				case 37:
				case 53:
					num6 = num2 - 1;
					num = 32;
					continue;
				case 10:
					num5 = 0;
					num = 53;
					continue;
				case 14:
					num9 *= -1.0;
					num12 *= -1.0;
					num15 *= -1.0;
					num16 *= -1.0;
					num = 55;
					continue;
				case 0:
					num10 = vector.x - vector2.x;
					num13 = vector.y - vector2.y;
					num11 = Math.Sqrt(num10 * num10 + num13 * num13);
					num9 = 0.0;
					num12 = 0.0;
					flag9 = Math.Abs(num11) > 0.001;
					num = 11;
					continue;
				case 11:
					num = ((!flag9) ? 63 : 42);
					continue;
				case 13:
					item = A_2;
					num = 52;
					continue;
				case 2:
					result = list;
					num = 80;
					continue;
				case 18:
					flag6 = num3 < 0.0;
					num = 46;
					continue;
				case 46:
					if (flag6)
					{
						num = 79;
						continue;
					}
					item = A_2;
					num = 87;
					continue;
				case 55:
				{
					num29 = num15 + num9;
					num31 = num16 + num12;
					num27 = Math.Sqrt(num29 * num29 + num31 * num31);
					double num26 = 0.0;
					double num28 = 0.0;
					double num30 = 0.0;
					item = default;
					flag25 = Math.Abs(num27) > 0.001;
					num = 23;
					continue;
				}
				case 23:
				{
					if (flag25)
					{
						num = 90;
						continue;
					}
					LitMath.Vector2 vector4 = default;
					LitMath.Vector2 vector5 = default;
					A_2 = default;
					A_3 = default;
					vector4 = vector3;
					vector5 = vector2;
					_1717(vector4, vector5, num22, ref A_2, ref A_3);
					double num32 = vector5.x - vector4.x;
					double num33 = vector5.y - vector4.y;
					double num34 = A_2.x - vector4.x;
					double num35 = A_2.y - vector4.y;
					num3 = num32 * num35 - num33 * num34;
					flag8 = Math.Abs(num3) < 0.001;
					num = 84;
					continue;
				}
				case 90:
				{
					double num26 = num22 / num27;
					double num28 = num29 * num26;
					double num30 = num31 * num26;
					item.x = num28 + vector2.x;
					item.y = num30 + vector2.y;
					num = 54;
					continue;
				}
				case 51:
				case 56:
					flag24 = num24 > 0;
					num = 47;
					continue;
				case 47:
					if (flag24)
					{
						flag22 = vector2 != A_0[num24];
						num = 20;
					}
					else
					{
						num = 5;
					}
					continue;
				case 74:
					vector = A_0[num17];
					num25 = 1;
					num = 91;
					continue;
				case 44:
				case 49:
					flag23 = num2 < count;
					num = 60;
					continue;
				case 60:
					if (flag23)
					{
						flag19 = num2 == 30;
						num = 82;
					}
					else
					{
						num = 68;
					}
					continue;
				case 59:
					if (!flag18)
					{
						num17++;
						num = 31;
					}
					else
					{
						num = 74;
					}
					continue;
				case 68:
					result = list;
					num = 33;
					continue;
				case 27:
					if (flag5)
					{
						num = 13;
						continue;
					}
					item = A_3;
					num = 1;
					continue;
				case 69:
				case 91:
					num = 28;
					continue;
				case 22:
				case 85:
					flag21 = num25 == 0;
					num = 39;
					continue;
				case 39:
					if (flag21)
					{
						num = 61;
						continue;
					}
					goto case 28;
				case 35:
					num8 = 0;
					num24 = num6;
					num = 51;
					continue;
				case 67:
				{
					num22 = (0.0 - A_1) / Math.Sqrt((1.0 - (num15 * num9 + num16 * num12)) / 2.0);
					double num23 = num19 * num13 + -1.0 * num20 * num10;
					flag20 = num19 * num13 + -1.0 * num20 * num10 < 0.0;
					num = 17;
					continue;
				}
				case 17:
					if (flag20)
					{
						num = 14;
						continue;
					}
					goto case 55;
				case 75:
					result = list;
					num = 4;
					continue;
				case 78:
					vector3 = A_0[num4];
					num = 38;
					continue;
				case 64:
				{
					int num18 = 0;
					num = 66;
					continue;
				}
				case 21:
				case 31:
					flag17 = num17 < num5;
					num = 65;
					continue;
				case 65:
					if (flag17)
					{
						flag18 = vector2 != A_0[num17];
						num = 59;
					}
					else
					{
						num = 69;
					}
					continue;
				case 1:
				case 52:
					num = 7;
					continue;
				case 12:
				case 76:
					flag15 = num4 > 0;
					num = 19;
					continue;
				case 19:
					if (!flag15)
					{
						num = 36;
						continue;
					}
					flag7 = vector2 != A_0[num4];
					num = 81;
					continue;
				case 8:
					if (!flag13)
					{
						num14++;
						num = 50;
					}
					else
					{
						num = 48;
					}
					continue;
				case 83:
				case 87:
					if (true)
					{
					}
					num = 71;
					continue;
				case 15:
				case 54:
					list.Add(item);
					num = 77;
					continue;
				case 26:
					num6 = count - 1;
					num5 = num2 + 1;
					num = 25;
					continue;
				case 43:
				case 50:
					flag12 = num14 < count;
					num = 9;
					continue;
				case 9:
					if (flag12)
					{
						flag13 = vector2 != A_0[num14];
						num = 8;
					}
					else
					{
						num = 22;
					}
					continue;
				case 25:
				case 32:
					flag11 = vector2 == vector3;
					num = 29;
					continue;
				case 29:
					if (flag11)
					{
						num = 35;
						continue;
					}
					goto case 57;
				case 42:
					num9 = num10 / num11;
					num12 = num13 / num11;
					num = 67;
					continue;
				case 5:
				case 70:
					flag10 = num8 == 0;
					num = 89;
					continue;
				case 89:
					if (flag10)
					{
						num = 72;
						continue;
					}
					goto case 16;
				case 84:
					if (!flag8)
					{
						flag4 = A_1 > 0.0;
						num = 58;
					}
					else
					{
						num = 2;
					}
					continue;
				case 72:
					num4 = count - 1;
					num = 76;
					continue;
				case 36:
				case 38:
					num = 16;
					continue;
				case 81:
					if (!flag7)
					{
						num4--;
						num = 12;
					}
					else
					{
						num = 78;
					}
					continue;
				case 86:
					if (!flag2)
					{
						flag3 = num2 == count - 1;
						num = 40;
					}
					else
					{
						num = 26;
					}
					continue;
				case 4:
				case 33:
				case 80:
					return result;
				}
				break;
			}
		}
	}

	private bool _1717(LitMath.Vector2 A_0, LitMath.Vector2 A_1, double A_2, ref LitMath.Vector2 A_3, ref LitMath.Vector2 A_4)
	{
		switch (0)
		{
		}
		bool flag4 = default;
		bool flag2 = default;
		bool result = default;
		bool flag3 = default;
		while (true)
		{
			if (true)
			{
			}
			bool flag = Math.Abs(A_2) < 0.001;
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (flag)
					{
						num = 2;
						continue;
					}
					flag4 = Math.Sqrt((A_0.x - A_1.x) * (A_0.x - A_1.x) + (A_0.y - A_1.y) * (A_0.y - A_1.y)) < 0.001;
					num = 9;
					continue;
				case 13:
					A_3.x = A_1.x;
					A_3.y = A_1.y - A_2;
					A_4.x = A_1.x;
					A_4.y = A_1.y + A_2;
					num = 11;
					continue;
				case 12:
					A_3.x = A_1.x + A_2;
					A_3.y = A_1.y;
					A_4.x = A_1.x - A_2;
					A_4.y = A_1.y;
					num = 8;
					continue;
				case 9:
					if (flag4)
					{
						num = 4;
						continue;
					}
					flag2 = Math.Abs(A_0.x - A_1.x) < 0.001;
					num = 0;
					continue;
				case 2:
					result = false;
					num = 7;
					continue;
				case 10:
					if (!flag3)
					{
						double num2 = (A_0.y - A_1.y) / (A_0.x - A_1.x);
						double num3 = -1.0 / num2;
						double num4 = num3;
						double num5 = A_1.y - num4 * A_1.x;
						double x = A_1.x;
						double y = A_1.y;
						double num6 = 1.0 + num4 * num4;
						double num7 = 2.0 * num4 * num5 - 2.0 * y * num4 - 2.0 * x;
						double num8 = num5 * num5 - 2.0 * y * num5 + x * x + y * y - A_2 * A_2;
						double num9 = (0.0 - num7 - Math.Sqrt(num7 * num7 - 4.0 * num6 * num8)) / (2.0 * num6);
						double y2 = num4 * num9 + num5;
						double num10 = (0.0 - num7 + Math.Sqrt(num7 * num7 - 4.0 * num6 * num8)) / (2.0 * num6);
						double y3 = num4 * num10 + num5;
						A_3.x = num9;
						A_3.y = y2;
						A_4.x = num10;
						A_4.y = y3;
						num = 6;
					}
					else
					{
						num = 13;
					}
					continue;
				case 6:
				case 8:
				case 11:
					result = true;
					num = 5;
					continue;
				case 0:
					if (!flag2)
					{
						flag3 = Math.Abs(A_0.y - A_1.y) < 0.001;
						num = 10;
					}
					else
					{
						num = 12;
					}
					continue;
				case 4:
					result = false;
					num = 1;
					continue;
				case 1:
				case 5:
				case 7:
					return result;
				}
				break;
			}
		}
	}

	public void ᜨ()
	{
		int a_ = 8;
		switch (0)
		{
		}
		CombinateType combinateType = default;
		IEnumerator<Entity> enumerator = default;
		bool flag14 = default;
		Entity entity = default;
		DBObject dBObject = default;
		bool flag12 = default;
		bool flag13 = default;
		IEnumerator<Selection> enumerator2 = default;
		bool flag5 = default;
		int num2 = default;
		PolySline polySline = default;
		CombinateData combinateData = default;
		Entity current = default;
		bool flag8 = default;
		bool flag3 = default;
		CombinateData combinateData2 = default;
		Polyline polyline = default;
		bool flag10 = default;
		bool flag7 = default;
		bool flag4 = default;
		bool closed = default;
		bool flag11 = default;
		int num5 = default;
		bool flag9 = default;
		int num3 = default;
		List<double> sPlineKnotVector = default;
		bool flag2 = default;
		bool flag6 = default;
		while (true)
		{
			ᜬ();
			Block block = ᜉ.database.blockTable[Selections.b("❩\u036b੭ᕯṱ❳ٵ\u1977\u1979\u197b", a_)] as Block;
			bool flag = block != null;
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (flag)
					{
						num = 2;
						continue;
					}
					goto case 3;
				case 0:
				{
					int num4 = 0;
					combinateType = new CombinateType();
					enumerator = block.GetEnumerator();
					num = 7;
					continue;
				}
				case 2:
					flag14 = ᜉ.selections.Count > 0;
					num = 1;
					continue;
				case 1:
					if (flag14)
					{
						num = 0;
						continue;
					}
					goto case 4;
				case 6:
				{
					try
					{
						num = 6;
						while (true)
						{
							int num6;
							switch (num)
							{
							case 8:
								entity = dBObject as Entity;
								flag12 = entity is CombinateType;
								num = 2;
								continue;
							case 2:
								if (flag12)
								{
									num = 5;
									continue;
								}
								entity.Erase();
								num = 0;
								continue;
							case 4:
								num = ((dBObject == null) ? 7 : 11);
								continue;
							case 5:
								if (true)
								{
								}
								num = 12;
								continue;
							case 7:
								num6 = 0;
								goto IL_0263;
							case 0:
								num = 1;
								continue;
							case 13:
								if (flag13)
								{
									num = 8;
									continue;
								}
								goto case 0;
							default:
								num = 3;
								continue;
							case 3:
								if (enumerator2.MoveNext())
								{
									Selection current2 = enumerator2.Current;
									dBObject = ᜉ.database.GetObject(current2.objectId);
									num = 4;
								}
								else
								{
									num = 9;
								}
								continue;
							case 11:
								num = 10;
								continue;
							case 10:
								num6 = ((dBObject is Entity) ? 1 : 0);
								goto IL_0263;
							case 9:
								num = 14;
								continue;
							case 14:
								break;
								IL_0263:
								flag13 = (byte)num6 != 0;
								num = 13;
								continue;
							}
							break;
						}
					}
					finally
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								if (enumerator2 != null)
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								enumerator2.Dispose();
								num = 1;
								continue;
							case 1:
								break;
							}
							break;
						}
					}
					block.AppendEntity(combinateType);
					ᜉ.selections.Clear();
					Selection sel = new Selection
					{
						objectId = combinateType.id
					};
					_1739().Add(sel);
					num = 4;
					continue;
				}
				case 4:
					num = 3;
					continue;
				case 7:
					try
					{
						num = 13;
						while (true)
						{
							switch (num)
							{
							case 16:
							case 24:
								flag5 = num2 < polySline.NumberOfVertices;
								num = 38;
								continue;
							case 38:
								if (!flag5)
								{
									num = 30;
									continue;
								}
								combinateData._vertices.Add(polySline.GetPointAt(num2));
								num2++;
								num = 16;
								continue;
							case 25:
							{
								int num4 = 1;
								polySline = (PolySline)current;
								combinateData = new CombinateData();
								num2 = 0;
								num = 24;
								continue;
							}
							case 5:
							{
								int num4 = 1;
								Circle circle = (Circle)current;
								CombinateData combinateData3 = new CombinateData();
								combinateData3._vertices.Add(circle.center);
								combinateData3.radius = circle.radius;
								combinateData3.mColor = System.Drawing.Color.FromArgb(circle.color.r, circle.color.g, circle.color.b);
								combinateData3.PointTyte = 1;
								combinateType.AddVertexAt(combinateType.NumberOfVertices, combinateData3);
								num = 28;
								continue;
							}
							case 14:
								flag8 = current is Line;
								num = 36;
								continue;
							case 36:
								if (flag8)
								{
									num = 0;
									continue;
								}
								flag3 = current is PolySline;
								num = 3;
								continue;
							case 31:
								combinateData2._vertices.Add(polyline.GetPointAt(0));
								num = 40;
								continue;
							case 17:
							{
								int num4 = 1;
								Arc arc = (Arc)current;
								CombinateData combinateData5 = new CombinateData();
								combinateData5._vertices.Add(arc.center);
								combinateData5.radius = arc.radius;
								combinateData5.endAngle = arc.endAngle;
								combinateData5.startAngle = arc.startAngle;
								combinateData5.mColor = System.Drawing.Color.FromArgb(arc.color.r, arc.color.g, arc.color.b);
								combinateData5.PointTyte = 2;
								combinateType.AddVertexAt(combinateType.NumberOfVertices, combinateData5);
								num = 6;
								continue;
							}
							case 32:
								if (flag10)
								{
									num = 5;
									continue;
								}
								flag7 = current is Arc;
								num = 7;
								continue;
							case 7:
								if (flag7)
								{
									num = 17;
									continue;
								}
								goto case 6;
							case 6:
							case 11:
							case 20:
							case 21:
							case 28:
								num = 1;
								continue;
							case 3:
								if (flag3)
								{
									num = 25;
									continue;
								}
								flag4 = current is Polyline;
								num = 12;
								continue;
							case 29:
								closed = polyline.closed;
								num = 8;
								continue;
							case 8:
								if (closed)
								{
									num = 23;
									continue;
								}
								goto case 18;
							case 9:
								combinateData.mColor = System.Drawing.Color.FromArgb(255, polySline.color.r, polySline.color.g, polySline.color.b);
								combinateData.nStartP = polySline.StartPIndex;
								combinateData.PointTyte = 5;
								combinateData.nDYIndex = polySline.DYIndex;
								combinateType.AddVertexAt(combinateType.NumberOfVertices, combinateData);
								num = 21;
								continue;
							case 15:
							case 27:
								flag11 = num5 < polyline.NumberOfVertices;
								num = 39;
								continue;
							case 39:
								if (!flag11)
								{
									num = 29;
									continue;
								}
								combinateData2._vertices.Add(polyline.GetPointAt(num5));
								num5++;
								num = 15;
								continue;
							case 0:
							{
								int num4 = 1;
								Line line = (Line)current;
								CombinateData combinateData4 = new CombinateData();
								combinateData4._vertices.Add(line.startPoint);
								combinateData4._vertices.Add(line.endPoint);
								combinateData4.PointTyte = 0;
								combinateData4.mColor = System.Drawing.Color.FromArgb(line.color.r, line.color.g, line.color.b);
								combinateType.AddVertexAt(combinateType.NumberOfVertices, combinateData4);
								num = 20;
								continue;
							}
							case 18:
								combinateData2._closed = polyline.closed;
								combinateData2.PointTyte = 4;
								combinateData2.mColor = System.Drawing.Color.FromArgb(255, polyline.color.r, polyline.color.g, polyline.color.b);
								combinateType.AddVertexAt(combinateType.NumberOfVertices, combinateData2);
								num = 11;
								continue;
							case 12:
								if (!flag4)
								{
									flag10 = current is Circle;
									num = 32;
								}
								else
								{
									num = 2;
								}
								continue;
							case 35:
							case 37:
								flag9 = num3 < sPlineKnotVector.Count;
								num = 19;
								continue;
							case 19:
								if (flag9)
								{
									combinateData.knot.Add(sPlineKnotVector[num3]);
									num3++;
									num = 37;
								}
								else
								{
									num = 9;
								}
								continue;
							case 2:
							{
								int num4 = 1;
								polyline = (Polyline)current;
								combinateData2 = new CombinateData();
								num5 = 0;
								num = 27;
								continue;
							}
							case 40:
								num = 18;
								continue;
							default:
								num = 22;
								continue;
							case 22:
								if (!enumerator.MoveNext())
								{
									num = 10;
									continue;
								}
								current = enumerator.Current;
								flag2 = ᜉ.selections.IsObjectSelected(current.id);
								num = 26;
								continue;
							case 30:
								sPlineKnotVector = polySline.GetSPlineKnotVector();
								num3 = 0;
								num = 35;
								continue;
							case 23:
								flag6 = polyline.NumberOfVertices > 0;
								num = 34;
								continue;
							case 34:
								if (flag6)
								{
									num = 31;
									continue;
								}
								goto case 40;
							case 1:
							case 4:
								num = 41;
								continue;
							case 26:
								num = (flag2 ? 14 : 4);
								continue;
							case 10:
								num = 33;
								continue;
							case 33:
								break;
							}
							break;
						}
					}
					finally
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							default:
								if (enumerator != null)
								{
									num = 1;
									continue;
								}
								break;
							case 1:
								enumerator.Dispose();
								num = 0;
								continue;
							case 0:
								break;
							}
							break;
						}
					}
					enumerator2 = ᜉ.selections.GetEnumerator();
					num = 6;
					continue;
				case 3:
					_171A(A_0: true);
					_1738().ᜂ();
					return;
				}
				break;
			}
		}
	}

	public void _171E()
	{
	}

	public void _1717(Graphics A_0, Entity A_1, Pen A_2 = null)
	{
		if (true)
		{
		}
		while (true)
		{
			this.m_ᜤ.ᜄ(A_0);
			this.m_ᜤ.ᜄ(_1717(A_1));
			bool flag = A_1 is Text;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 0;
						continue;
					}
					goto case 2;
				case 0:
					this.m_ᜤ.ᜄ(_1718(A_1));
					num = 2;
					continue;
				case 2:
					A_1.Draw(this.m_ᜤ);
					return;
				}
				break;
			}
		}
	}

	protected Pen _1717(Entity A_0)
	{
		switch (0)
		{
		}
		bool flag2 = default;
		Layer layer = default;
		bool flag3 = default;
		Pen result = default;
		while (true)
		{
			bool flag = A_0.database != null;
			int num = 9;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (flag)
					{
						num = 8;
						continue;
					}
					flag2 = A_0.color.colorMethod == ColorMethod.ByLayer;
					if (true)
					{
					}
					num = 6;
					continue;
				case 4:
				{
					Database database = (get_document() as Document).database;
					layer = database.GetObject(A_0.layerId) as Layer;
					flag3 = layer != null;
					num = 2;
					continue;
				}
				case 2:
					if (!flag3)
					{
						result = global::ᜰ.ᜀ().ᜀ(A_0.colorValue, 1.0);
						num = 3;
					}
					else
					{
						num = 5;
					}
					continue;
				case 8:
					result = global::ᜰ.ᜀ().ᜀ(A_0.colorValue, 1.0);
					num = 7;
					continue;
				case 6:
					if (!flag2)
					{
						result = global::ᜰ.ᜀ().ᜀ(A_0.colorValue, 1.0);
						num = 0;
					}
					else
					{
						num = 4;
					}
					continue;
				case 5:
					result = global::ᜰ.ᜀ().ᜀ(layer.colorValue, 1.0);
					num = 1;
					continue;
				case 0:
				case 1:
				case 3:
				case 7:
					return result;
				}
				break;
			}
		}
	}

	protected Brush _1718(Entity A_0)
	{
		switch (0)
		{
		}
		bool flag2 = default;
		Layer layer = default;
		bool flag3 = default;
		Brush result = default;
		while (true)
		{
			bool flag = A_0.database != null;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						num = 3;
						continue;
					}
					flag2 = A_0.color.colorMethod == ColorMethod.ByLayer;
					if (true)
					{
					}
					num = 4;
					continue;
				case 1:
				{
					Database database = (get_document() as Document).database;
					layer = database.GetObject(A_0.layerId) as Layer;
					flag3 = layer != null;
					num = 9;
					continue;
				}
				case 9:
					if (!flag3)
					{
						result = global::ᜰ.ᜀ().ᜀ(A_0.colorValue);
						num = 2;
					}
					else
					{
						num = 6;
					}
					continue;
				case 3:
					result = global::ᜰ.ᜀ().ᜀ(A_0.colorValue);
					num = 7;
					continue;
				case 4:
					if (!flag2)
					{
						result = global::ᜰ.ᜀ().ᜀ(A_0.colorValue);
						num = 8;
					}
					else
					{
						num = 1;
					}
					continue;
				case 6:
					result = global::ᜰ.ᜀ().ᜀ(layer.colorValue);
					num = 5;
					continue;
				case 2:
				case 5:
				case 7:
				case 8:
					return result;
				}
				break;
			}
		}
	}

	public void _171A(Entity A_0)
	{
		int a_ = 3;
		if (true)
		{
		}
		Block block = ᜉ.database.blockTable[Selections.b("⡤ࡦ൨\u0e6aŬ㱮Űቲᙴቶ", a_)] as Block;
		block.AppendEntity(A_0);
	}

	public void OnPaintCanvas(PaintEventArgs e)
	{
		int a_ = 7;
		switch (0)
		{
		}
		bool flag6 = default;
		Entity current2 = default;
		bool flag7 = default;
		IEnumerator<Entity> enumerator2 = default;
		bool flag5 = default;
		Block block = default;
		bool flag9 = default;
		bool flag8 = default;
		Entity current = default;
		bool flag3 = default;
		bool flag4 = default;
		bool flag2 = default;
		IEnumerator<Entity> enumerator = default;
		while (true)
		{
			int width = (int)ᜈ.width;
			int height = (int)ᜈ.height;
			Rectangle rectangle = e.ClipRectangle;
			Rectangle rectangle2 = new Rectangle(0, 0, width, height);
			bool flag = ᜑ == null;
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (flag)
					{
						num = 9;
						continue;
					}
					goto case 2;
				case 10:
					try
					{
						num = 12;
						while (true)
						{
							switch (num)
							{
							case 14:
								if (flag6)
								{
									num = 11;
									continue;
								}
								this.m_ᜤ.ᜄ(_1717(current2));
								flag7 = current2 is Text;
								num = 13;
								continue;
							case 1:
								this.m_ᜤ.ᜄ(global::ᜰ.ᜀ().ᜁ(current2));
								num = 2;
								continue;
							case 2:
								current2.Draw(this.m_ᜤ);
								num = 9;
								continue;
							case 13:
								if (flag7)
								{
									num = 10;
									continue;
								}
								goto case 4;
							default:
								num = 7;
								continue;
							case 7:
								if (enumerator2.MoveNext())
								{
									current2 = enumerator2.Current;
									flag6 = ᜉ.selections.IsObjectSelected(current2.id);
									num = 14;
								}
								else
								{
									num = 0;
								}
								continue;
							case 8:
							case 9:
								num = 3;
								continue;
							case 10:
								this.m_ᜤ.ᜄ(_1718(current2));
								num = 4;
								continue;
							case 11:
								this.m_ᜤ.ᜄ(global::ᜰ.ᜀ().ᜀ(current2));
								flag5 = current2 is Text;
								num = 6;
								continue;
							case 6:
								if (flag5)
								{
									num = 1;
									continue;
								}
								goto case 2;
							case 4:
								current2.Draw(this.m_ᜤ);
								num = 8;
								continue;
							case 0:
								num = 5;
								continue;
							case 5:
								break;
							}
							break;
						}
					}
					finally
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								if (enumerator2 != null)
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								enumerator2.Dispose();
								num = 2;
								continue;
							case 2:
								break;
							}
							break;
						}
					}
					num = 4;
					continue;
				case 3:
				{
					_1712 = false;
					Graphics graphics = Graphics.FromImage(ᜑ);
					graphics.SmoothingMode = SmoothingMode.AntiAlias;
					graphics.Clear(System.Drawing.Color.FromArgb(255, 255, 255));
					this.m_ᜤ.ᜄ(graphics);
					this.m_ᜥ.ᜄ(graphics);
					block = ᜉ.database.blockTable[Selections.b("⑨Ѫ६੮ᵰ\u2072մᙶ\u1a78Ṻ䱼", a_)] as Block;
					flag9 = block != null;
					num = 0;
					continue;
				}
				case 0:
					if (flag9)
					{
						num = 8;
						continue;
					}
					goto case 1;
				case 2:
					flag8 = _1712;
					if (true)
					{
					}
					num = 11;
					continue;
				case 11:
					if (flag8)
					{
						num = 3;
						continue;
					}
					goto case 4;
				case 1:
				{
					Block block2 = ᜉ.database.blockTable[ᜉ.currentBlockName] as Block;
					enumerator2 = block2.GetEnumerator();
					num = 10;
					continue;
				}
				case 4:
					this.m_ᜤ.ᜄ(e.Graphics);
					this.m_ᜥ.ᜄ(e.Graphics);
					e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
					e.Graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
					e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;
					e.Graphics.DrawImage(ᜑ, rectangle, rectangle, GraphicsUnit.Pixel);
					ᜊ.ᜄ(e.Graphics);
					ᜎ.ᜀ(e.Graphics);
					ᜋ.ᜀ(e.Graphics);
					num = 5;
					continue;
				case 5:
					return;
				case 7:
					try
					{
						num = 11;
						while (true)
						{
							switch (num)
							{
							case 10:
								this.m_ᜤ.ᜄ(global::ᜰ.ᜀ().ᜁ(current));
								num = 13;
								continue;
							case 14:
								this.m_ᜤ.ᜄ(global::ᜰ.ᜀ().ᜀ(current));
								flag3 = current is Text;
								num = 9;
								continue;
							case 9:
								if (flag3)
								{
									num = 10;
									continue;
								}
								goto case 13;
							case 0:
							case 1:
								num = 6;
								continue;
							case 13:
								current.Draw(this.m_ᜤ);
								num = 1;
								continue;
							case 3:
								if (flag4)
								{
									num = 7;
									continue;
								}
								goto case 8;
							case 2:
								if (!flag2)
								{
									this.m_ᜤ.ᜄ(_1717(current));
									flag4 = current is Text;
									num = 3;
								}
								else
								{
									num = 14;
								}
								continue;
							case 8:
								current.Draw(this.m_ᜤ);
								num = 0;
								continue;
							case 7:
								this.m_ᜤ.ᜄ(_1718(current));
								num = 8;
								continue;
							default:
								num = 4;
								continue;
							case 4:
								if (enumerator.MoveNext())
								{
									current = enumerator.Current;
									flag2 = ᜉ.selections.IsObjectSelected(current.id);
									num = 2;
								}
								else
								{
									num = 12;
								}
								continue;
							case 12:
								num = 5;
								continue;
							case 5:
								break;
							}
							break;
						}
					}
					finally
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								if (enumerator != null)
								{
									num = 1;
									continue;
								}
								break;
							case 1:
								enumerator.Dispose();
								num = 2;
								continue;
							case 2:
								break;
							}
							break;
						}
					}
					num = 1;
					continue;
				case 9:
					rectangle = rectangle2;
					ᜑ = new Bitmap(width, height);
					_1712 = true;
					num = 2;
					continue;
				case 8:
					enumerator = block.GetEnumerator();
					num = 7;
					continue;
				}
				break;
			}
		}
	}

	internal void _171A(bool A_0 = false)
	{
		while (true)
		{
			bool flag = A_0;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flag)
					{
						num = 1;
						continue;
					}
					goto case 0;
				case 1:
					_1712 = true;
					if (true)
					{
					}
					num = 0;
					continue;
				case 0:
					ᜈ.Repaint();
					return;
				}
				break;
			}
		}
	}

	private static double _1717(double A_0, double A_1)
	{
		if (true)
		{
		}
		return Math.Sqrt(A_0 * A_0 + A_1 * A_1);
	}

	public static List<LitMath.Vector2> _1717(List<LitMath.Vector2> A_0, double A_1)
	{
		switch (0)
		{
		}
		LitMath.Vector2 vector3 = default;
		LitMath.Vector2 vector = default;
		bool flag = default;
		List<LitMath.Vector2> result = default;
		while (true)
		{
			List<LitMath.Vector2> list = new List<LitMath.Vector2>();
			int count = A_0.Count;
			int num = 0;
			int num2 = 5;
			while (true)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 4:
					vector3 = A_0[(num == 0) ? (count - 1) : (num - 1)];
					num2 = 0;
					continue;
				case 0:
				{
					LitMath.Vector2 vector2 = A_0[(num != count - 1) ? (num + 1) : 0];
					double num3 = vector3.x - vector.x;
					double num4 = vector3.y - vector.y;
					double num5 = _1717(num3, num4);
					num3 /= num5;
					num4 /= num5;
					double num6 = vector2.x - vector.x;
					double num7 = vector2.y - vector.y;
					double num8 = _1717(num6, num7);
					num6 /= num8;
					num7 /= num8;
					double num9 = (0.0 - A_1) / Math.Sqrt((1.0 - (num3 * num6 + num4 * num7)) / 2.0);
					double num10 = num3 + num6;
					double num11 = num4 + num7;
					double num12 = num9 / _1717(num10, num11);
					num10 *= num12;
					num11 *= num12;
					list.Add(new LitMath.Vector2(num10 + vector.x, num11 + vector.y));
					num++;
					num2 = 1;
					continue;
				}
				case 1:
				case 5:
					flag = num < count;
					num2 = 3;
					continue;
				case 3:
					if (flag)
					{
						vector = A_0[num];
						num2 = 4;
					}
					else
					{
						num2 = 6;
					}
					continue;
				case 6:
					result = list;
					num2 = 2;
					continue;
				case 2:
					return result;
				}
				break;
			}
		}
	}

	public void OnResize(EventArgs e)
	{
		ᜑ = null;
		_171A(A_0: true);
	}

	public void OnMouseDown(MouseEventArgs e)
	{
		bool flag2 = default;
		while (true)
		{
			_1752 obj = ᜋ.ᜂ(e);
			this.m_ᜦ.x = e.X;
			this.m_ᜦ.y = e.Y;
			bool flag = ᜊ.ᜉ() != null;
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (flag)
					{
						num = 4;
						continue;
					}
					flag2 = obj != null;
					num = 2;
					continue;
				case 6:
					ᜬ();
					ᜊ.ᜄ(obj);
					_171A(false);
					num = 1;
					continue;
				case 2:
					if (flag2)
					{
						num = 6;
						continue;
					}
					goto case 1;
				case 4:
					ᜊ.ᜅ(e);
					_171A(A_0: true);
					num = 5;
					continue;
				case 1:
					num = 0;
					continue;
				case 0:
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

	public void OnMouseUp(MouseEventArgs e)
	{
		bool flag2 = default;
		while (true)
		{
			ᜋ.ᜃ(e);
			bool flag = e.Button == MouseButtons.Middle;
			int num = 5;
			while (true)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 5:
					if (flag)
					{
						num = 2;
						continue;
					}
					flag2 = ᜊ.ᜉ() != null;
					num = 4;
					continue;
				case 0:
					ᜊ.ᜆ(e);
					_171A(false);
					num = 3;
					continue;
				case 3:
					return;
				case 4:
					if (flag2)
					{
						num = 0;
						continue;
					}
					return;
				case 2:
					this.m__171B += this.m__171C;
					this.m__171C.x = 0.0;
					this.m__171C.y = 0.0;
					_171A(A_0: true);
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	public void OnMouseMove(MouseEventArgs e)
	{
		bool flag2 = default;
		while (true)
		{
			ᜋ.ᜁ(e);
			ᜍ.ᜄ(e);
			bool flag = e.Button == MouseButtons.Middle;
			if (true)
			{
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 2;
						continue;
					}
					flag2 = ᜊ.ᜉ() != null;
					num = 5;
					continue;
				case 3:
					ᜊ.ᜄ(e);
					_171A(false);
					num = 4;
					continue;
				case 4:
					return;
				case 5:
					if (flag2)
					{
						num = 3;
						continue;
					}
					return;
				case 2:
				{
					LitMath.Vector2 vector = new LitMath.Vector2(e.X, e.Y);
					this.m__171C = vector - this.m_ᜦ;
					_171A(A_0: true);
					num = 0;
					continue;
				}
				case 0:
					return;
				}
				break;
			}
		}
	}

	public void OnMouseDoubleClick(MouseEventArgs e)
	{
		ᜋ.ᜀ(e);
	}

	public void OnMouseWheel(MouseEventArgs e)
	{
		switch (0)
		{
		}
		bool flag4 = default;
		bool flag3 = default;
		bool flag2 = default;
		while (true)
		{
			LitMath.Vector2 mousePosition = ᜈ.GetMousePosition();
			LitMath.Vector2 a_ = CanvasToModel(mousePosition);
			float num = 1.25f * (float)Math.Abs(e.Delta) / 120f;
			bool flag = e.Delta < 0;
			int num2 = 7;
			while (true)
			{
				switch (num2)
				{
				case 7:
					if (flag)
					{
						num2 = 12;
						continue;
					}
					flag4 = this.m__171E <= this.m_ᜠ;
					num2 = 13;
					continue;
				case 13:
					if (flag4)
					{
						num2 = 5;
						continue;
					}
					goto case 9;
				case 11:
					flag3 = (double)Math.Abs(num) < 0.001;
					num2 = 14;
					continue;
				case 14:
					if (flag3)
					{
						num2 = 6;
						continue;
					}
					this.m__171E /= num;
					num2 = 3;
					continue;
				case 6:
					if (true)
					{
					}
					this.m__171E /= 1.0;
					num2 = 10;
					continue;
				case 5:
					this.m__171E *= num;
					num2 = 9;
					continue;
				case 12:
					flag2 = this.m__171E >= this.m_ᜟ;
					num2 = 1;
					continue;
				case 1:
					if (!flag2)
					{
						this.m__171E = this.m_ᜟ;
						num2 = 0;
					}
					else
					{
						num2 = 11;
					}
					continue;
				case 0:
				case 8:
					num2 = 2;
					continue;
				case 9:
					num2 = 4;
					continue;
				case 3:
				case 10:
					num2 = 8;
					continue;
				case 2:
				case 4:
					_1717(a_, mousePosition);
					_171A(A_0: true);
					return;
				}
				break;
			}
		}
	}

	public void ᜬ()
	{
		int a_ = 9;
		switch (0)
		{
		}
		List<Entity> list = default;
		IEnumerator<Entity> enumerator = default;
		bool flag2 = default;
		while (true)
		{
			Block block = ᜉ.database.blockTable[Selections.b("♪ɬ୮ᑰὲ♴ݶᡸ\u187a\u187c", a_)] as Block;
			bool flag = block != null;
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
					return;
				case 0:
					if (true)
					{
					}
					list = new List<Entity>();
					ᜢ.Clear();
					enumerator = block.GetEnumerator();
					num = 6;
					continue;
				case 2:
					ᜣ.Add(list);
					num = 7;
					continue;
				case 3:
					if (flag2)
					{
						num = 2;
						continue;
					}
					ᜣ.Add(list);
					ᜣ.RemoveAt(0);
					num = 5;
					continue;
				case 6:
					try
					{
						num = 0;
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
								Entity current = enumerator.Current;
								Entity item = current.Clone() as Entity;
								ᜢ.Add(item);
								list.Add(item);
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
					finally
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								if (enumerator != null)
								{
									num = 1;
									continue;
								}
								break;
							case 1:
								enumerator.Dispose();
								num = 2;
								continue;
							case 2:
								break;
							}
							break;
						}
					}
					flag2 = ᜣ.Count < 5;
					num = 3;
					continue;
				case 5:
				case 7:
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	public void OnKeyDown(KeyEventArgs e)
	{
		int a_ = 5;
		switch (0)
		{
		}
		bool flag7 = default;
		bool flag9 = default;
		bool flag6 = default;
		int count = default;
		int count2 = default;
		bool flag16 = default;
		bool flag24 = default;
		bool flag21 = default;
		bool flag13 = default;
		bool flag12 = default;
		bool flag5 = default;
		bool flag27 = default;
		bool flag29 = default;
		int num5 = default;
		Block block = default;
		bool flag28 = default;
		bool flag26 = default;
		bool flag25 = default;
		bool flag18 = default;
		bool flag23 = default;
		bool flag14 = default;
		bool flag22 = default;
		bool flag20 = default;
		bool flag19 = default;
		bool flag17 = default;
		bool flag15 = default;
		bool flag11 = default;
		bool flag10 = default;
		bool flag8 = default;
		bool flag4 = default;
		bool flag3 = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = ᜊ.ᜉ() != null;
			int num = 5;
			while (true)
			{
				int num3;
				int num8;
				int num7;
				int num6;
				int num4;
				switch (num)
				{
				case 5:
					if (flag)
					{
						num = 77;
						continue;
					}
					flag7 = ᜍ.ᜄ(e);
					num = 97;
					continue;
				case 27:
				case 66:
					num = 99;
					continue;
				case 19:
					flag9 = ᜌ.mLanguage == 0;
					num = 29;
					continue;
				case 29:
					if (flag9)
					{
						num = 91;
						continue;
					}
					this.m_ᜃ(Selections.b("呦䥨╪ᡬɮ", a_));
					num = 47;
					continue;
				case 43:
					ᜨ();
					num = 49;
					continue;
				case 39:
					num = 25;
					continue;
				case 26:
					num = 103;
					continue;
				case 103:
					num3 = ((e.KeyCode == Keys.E) ? 1 : 0);
					goto IL_0841;
				case 62:
					if (flag6)
					{
						num = 82;
						continue;
					}
					ᜢ = ᜣ[count - 1];
					count2 = ᜢ.Count;
					flag16 = count2 > 0;
					num = 36;
					continue;
				case 110:
					ᜤ().color = LitCAD.Colors.Color.FromRGB(0, 0, 0);
					_1739().Clear();
					_171A(A_0: true);
					num = 71;
					continue;
				case 54:
					num = ((e.Modifiers != Keys.Control) ? 112 : 4);
					continue;
				case 87:
					num = 15;
					continue;
				case 15:
					num8 = ((e.KeyCode == Keys.L) ? 1 : 0);
					goto IL_0602;
				case 25:
					num = 1;
					continue;
				case 21:
					flag24 = _1714;
					num = 80;
					continue;
				case 80:
					if (flag24)
					{
						num = 110;
						continue;
					}
					goto case 71;
				case 24:
					_1713 = false;
					num = 68;
					continue;
				case 83:
					num = 63;
					continue;
				case 109:
					num = 2;
					continue;
				case 2:
					num7 = ((e.KeyCode == Keys.K) ? 1 : 0);
					goto IL_0893;
				case 13:
				{
					_1738 cmd = new _1738();
					OnCommand(cmd);
					num = 94;
					continue;
				}
				case 108:
					flag21 = this.m_ᜅ != null;
					num = 111;
					continue;
				case 111:
					if (flag21)
					{
						num = 6;
						continue;
					}
					goto case 99;
				case 40:
				case 53:
				case 63:
					num = 9;
					continue;
				case 9:
					return;
				case 81:
				case 86:
					num = 108;
					continue;
				case 65:
					num = 60;
					continue;
				case 60:
					num6 = ((e.KeyCode == Keys.Z) ? 1 : 0);
					goto IL_07dc;
				case 72:
					if (flag13)
					{
						num = 44;
						continue;
					}
					goto case 40;
				case 59:
				case 90:
					num = 75;
					continue;
				case 37:
					if (!flag12)
					{
						flag13 = e.KeyCode == Keys.Delete;
						num = 72;
					}
					else
					{
						num = 113;
					}
					continue;
				case 61:
					flag5 = this.m__1719;
					num = 84;
					continue;
				case 84:
					if (!flag5)
					{
						count = ᜣ.Count;
						flag6 = count < 0;
						num = 62;
					}
					else
					{
						num = 76;
					}
					continue;
				case 3:
					this.m_ᜅ(Selections.b("\uf238㴳봹\ue501", a_));
					num = 66;
					continue;
				case 76:
				{
					ᜤ().currentDYINdex = 0;
					int num2 = _171A();
					_1717(num2 - 1);
					ᜤ().SetDYP(ᜤ().currentDYINdex);
					_1739().Clear();
					_171A(A_0: true);
					num = 51;
					continue;
				}
				case 51:
					return;
				case 1:
				case 11:
				case 49:
				case 67:
				case 98:
					num = 40;
					continue;
				case 89:
					num = ((!flag27) ? 10 : 43);
					continue;
				case 64:
					this.m_ᜂ(Selections.b("啦䥨鰹國", a_));
					num = 59;
					continue;
				case 48:
				case 85:
					flag29 = num5 < count2;
					num = 16;
					continue;
				case 16:
					if (!flag29)
					{
						num = 102;
						continue;
					}
					block.AppendEntity(ᜢ[num5]);
					num5++;
					num = 85;
					continue;
				case 17:
					flag28 = _1713;
					num = 96;
					continue;
				case 96:
					if (flag28)
					{
						num = 24;
						continue;
					}
					goto case 68;
				case 78:
					flag26 = ᜌ.mLanguage == 0;
					num = 28;
					continue;
				case 28:
					if (!flag26)
					{
						this.m_ᜁ(Selections.b("啦䥨╪ᡬɮ", a_));
						num = 90;
					}
					else
					{
						num = 64;
					}
					continue;
				case 97:
					if (!flag7)
					{
						flag12 = e.KeyCode == Keys.Escape;
						num = 37;
					}
					else
					{
						num = 45;
					}
					continue;
				case 46:
					num7 = 0;
					goto IL_0893;
				case 93:
					flag25 = ᜌ.mLanguage == 0;
					num = 33;
					continue;
				case 33:
					if (flag25)
					{
						num = 56;
						continue;
					}
					this.m_ᜁ(Selections.b("⭦⍨⡪౬Ůተᙲᥴ", a_));
					num = 81;
					continue;
				case 10:
					num = ((e.Modifiers == Keys.Control) ? 109 : 46);
					continue;
				case 23:
					num = ((!flag18) ? 8 : 21);
					continue;
				case 99:
					flag23 = this.m_ᜄ != null;
					num = 50;
					continue;
				case 50:
					if (flag23)
					{
						num = 88;
						continue;
					}
					goto case 17;
				case 58:
					num8 = 0;
					goto IL_0602;
				case 20:
					num = (flag14 ? 70 : 54);
					continue;
				case 92:
				case 95:
					if (true)
					{
					}
					num = 17;
					continue;
				case 42:
				case 47:
					num = 101;
					continue;
				case 34:
					num = ((!flag22) ? 106 : 31);
					continue;
				case 8:
					num = ((e.Modifiers == Keys.Control) ? 87 : 58);
					continue;
				case 113:
					ᜉ.selections.Clear();
					_1714 = false;
					_1716 = false;
					this.m__1717 = false;
					this.m__1718 = false;
					_1715 = false;
					flag20 = this.m_ᜂ != null;
					num = 41;
					continue;
				case 41:
					if (flag20)
					{
						num = 78;
						continue;
					}
					goto case 75;
				case 75:
					flag19 = this.m_ᜃ != null;
					num = 0;
					continue;
				case 0:
					if (flag19)
					{
						num = 19;
						continue;
					}
					goto case 101;
				case 6:
					flag17 = ᜌ.mLanguage == 0;
					num = 57;
					continue;
				case 57:
					if (!flag17)
					{
						this.m_ᜅ(Selections.b("⍦≨⡪౬Ůተᙲᥴ", a_));
						num = 27;
					}
					else
					{
						num = 3;
					}
					continue;
				case 4:
					num = 14;
					continue;
				case 14:
					num4 = ((e.KeyCode == Keys.S) ? 1 : 0);
					goto IL_0ab2;
				case 45:
					num = 55;
					continue;
				case 55:
					num = ((e.Modifiers != Keys.Control) ? 38 : 65);
					continue;
				case 70:
					this.m_ᜆ();
					num = 67;
					continue;
				case 36:
					if (flag16)
					{
						num = 52;
						continue;
					}
					goto case 25;
				case 94:
					num = 53;
					continue;
				case 82:
					num = 32;
					continue;
				case 32:
					return;
				case 38:
					num6 = 0;
					goto IL_07dc;
				case 35:
					block.ClearEntity();
					num5 = 0;
					num = 48;
					continue;
				case 104:
					if (flag15)
					{
						num = 100;
						continue;
					}
					goto case 1;
				case 102:
					_171A(A_0: true);
					ᜢ.Clear();
					ᜣ.RemoveAt(ᜣ.Count - 1);
					num = 39;
					continue;
				case 106:
					num = ((e.Modifiers != Keys.Control) ? 107 : 26);
					continue;
				case 91:
					this.m_ᜃ(Selections.b("呦䥨鰹國", a_));
					num = 42;
					continue;
				case 7:
					ᜤ().color = LitCAD.Colors.Color.FromRGB(0, 0, byte.MaxValue);
					_1739().Clear();
					_171A(A_0: true);
					num = 61;
					continue;
				case 31:
					_1732();
					num = 98;
					continue;
				case 112:
					num4 = 0;
					goto IL_0ab2;
				case 100:
					this.m_ᜇ();
					num = 11;
					continue;
				case 52:
				{
					block = ᜉ.database.blockTable[Selections.b("⩦٨ཪ\u086c\u036e≰Ͳᑴᑶᱸ", a_)] as Block;
					List<Entity> list = new List<Entity>();
					flag11 = block != null;
					num = 79;
					continue;
				}
				case 79:
					if (flag11)
					{
						num = 35;
						continue;
					}
					goto case 39;
				case 18:
					this.m__1719 = false;
					this.m__171A = 0;
					num = 83;
					continue;
				case 44:
					ᜬ();
					flag10 = (get_document() as Document).selections.Count > 0;
					num = 12;
					continue;
				case 12:
					if (flag10)
					{
						num = 13;
						continue;
					}
					goto case 94;
				case 101:
					flag8 = this.m_ᜁ != null;
					num = 74;
					continue;
				case 74:
					if (flag8)
					{
						num = 93;
						continue;
					}
					goto case 108;
				case 77:
					ᜊ.ᜄ(e);
					num = 105;
					continue;
				case 105:
					return;
				case 69:
					this.m_ᜄ(Selections.b("ױᘏ봹\ue501", a_));
					num = 92;
					continue;
				case 107:
					num3 = 0;
					goto IL_0841;
				case 88:
					flag4 = ᜌ.mLanguage == 0;
					num = 22;
					continue;
				case 22:
					if (!flag4)
					{
						this.m_ᜄ(Selections.b("㝦ࡨժ\u086c\u036e㉰ቲ᭴ᑶᱸ\u177a", a_));
						num = 95;
					}
					else
					{
						num = 69;
					}
					continue;
				case 71:
					flag3 = _1715;
					num = 73;
					continue;
				case 73:
					if (flag3)
					{
						num = 7;
						continue;
					}
					goto case 61;
				case 68:
					flag2 = this.m__1719;
					num = 30;
					continue;
				case 30:
					if (flag2)
					{
						num = 18;
						continue;
					}
					goto case 83;
				case 56:
					{
						this.m_ᜁ(Selections.b("맩㛡봹\ue501", a_));
						num = 86;
						continue;
					}
					IL_0841:
					flag14 = (byte)num3 != 0;
					num = 20;
					continue;
					IL_0ab2:
					flag15 = (byte)num4 != 0;
					num = 104;
					continue;
					IL_07dc:
					flag18 = (byte)num6 != 0;
					num = 23;
					continue;
					IL_0893:
					flag22 = (byte)num7 != 0;
					num = 34;
					continue;
					IL_0602:
					flag27 = (byte)num8 != 0;
					num = 89;
					continue;
				}
				break;
			}
		}
	}

	private void _1717(_1736 A_0, ᜌ A_1)
	{
		switch (0)
		{
		}
		_1752 obj3 = default;
		bool flag = default;
		while (true)
		{
			_1735 obj = A_1.ᜂ();
			_1735 obj2 = obj;
			int num = 8;
			while (true)
			{
				switch (num)
				{
				case 8:
					switch (obj2)
					{
					default:
						num = 7;
						break;
					case global::_1735.ᜁ:
						num = 4;
						break;
					case global::_1735.ᜀ:
					{
						global::_1737<string> obj4 = A_1 as global::_1737<string>;
						obj3 = this.m_ᜧ.ᜀ(obj4.ᜁ().ToLower());
						flag = obj3 != null;
						num = 1;
						break;
					}
					case global::_1735.ᜂ:
						num = 0;
						break;
					}
					continue;
				case 4:
					return;
				case 5:
					num = 3;
					continue;
				case 3:
					if (1 == 0)
					{
					}
					return;
				case 1:
					if (flag)
					{
						num = 2;
						continue;
					}
					goto case 5;
				case 9:
					num = 6;
					continue;
				case 6:
					return;
				case 7:
					num = 9;
					continue;
				case 0:
					return;
				case 2:
					OnCommand(obj3);
					num = 5;
					continue;
				}
				break;
			}
		}
	}

	public void OnKeyUp(KeyEventArgs e)
	{
		while (true)
		{
			bool flag = ᜊ != null;
			int num = 1;
			while (true)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					ᜊ.ᜅ(e);
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	public void OnCommand(ICommand cmd)
	{
		ᜊ.ᜄ(cmd as _1752);
	}

	public void _1718(_1752 A_0)
	{
		_171A(A_0: true);
	}

	public void _1717(_1752 A_0)
	{
		_171A(false);
	}

	public void ᜱ()
	{
		ᜋ.ᜂ();
		_171A(A_0: true);
	}

	public void _1717(Graphics A_0, Pen A_1, LitMath.Vector2 A_2, LitMath.Vector2 A_3, _171C A_4 = global::_171C.ᜀ)
	{
		while (true)
		{
			bool flag = A_4 == global::_171C.ᜀ;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					if (flag)
					{
						num = 2;
						continue;
					}
					A_0.DrawLine(A_1, (float)A_2.x, (float)A_2.y, (float)A_3.x, (float)A_3.y);
					num = 1;
					continue;
				case 1:
					return;
				case 2:
				{
					LitMath.Vector2 vector = ModelToCanvas(A_2);
					LitMath.Vector2 vector2 = ModelToCanvas(A_3);
					A_0.DrawLine(A_1, (float)vector.x, (float)vector.y, (float)vector2.x, (float)vector2.y);
					num = 3;
					continue;
				}
				case 3:
					return;
				}
				break;
			}
		}
	}

	public void _1717(Graphics A_0, Pen A_1, LitMath.Vector2 A_2, double A_3, _171C A_4 = global::_171C.ᜀ)
	{
		if (true)
		{
		}
		while (true)
		{
			bool flag = A_4 == global::_171C.ᜀ;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						num = 3;
						continue;
					}
					A_0.DrawEllipse(A_1, (float)(A_2.x - A_3), (float)(A_2.y - A_3), (float)A_3 * 2f, (float)A_3 * 2f);
					num = 2;
					continue;
				case 2:
					return;
				case 3:
				{
					LitMath.Vector2 vector = ModelToCanvas(A_2);
					double num2 = ModelToCanvas(A_3);
					A_0.DrawEllipse(A_1, (float)(vector.x - num2), (float)(vector.y - num2), (float)num2 * 2f, (float)num2 * 2f);
					num = 1;
					continue;
				}
				case 1:
					return;
				}
				break;
			}
		}
	}

	public void _1717(Graphics A_0, Pen A_1, LitMath.Vector2 A_2, double A_3, double A_4, double A_5, _171C A_6 = global::_171C.ᜀ)
	{
		switch (0)
		{
		}
		while (true)
		{
			if (true)
			{
			}
			bool flag = A_6 == global::_171C.ᜀ;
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
					_1717(A_0, A_1, A_2, A_3, A_4, A_4);
					num = 1;
					continue;
				case 1:
					return;
				case 3:
				{
					LitMath.Vector2 a_ = ModelToCanvas(A_2);
					double a_2 = ModelToCanvas(A_3);
					double a_3 = 360.0 - A_5;
					double a_4 = 360.0 - A_4;
					_1717(A_0, A_1, a_, a_2, a_3, a_4);
					num = 0;
					continue;
				}
				case 0:
					return;
				}
				break;
			}
		}
	}

	private void _1717(Graphics A_0, Pen A_1, LitMath.Vector2 A_2, double A_3, double A_4, double A_5)
	{
		while (true)
		{
			bool flag = A_5 < A_4;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flag)
					{
						if (true)
						{
						}
						num = 1;
						continue;
					}
					goto case 0;
				case 1:
					A_5 += 360.0;
					num = 0;
					continue;
				case 0:
					A_0.DrawArc(A_1, (float)(A_2.x - A_3), (float)(A_2.y - A_3), (float)A_3 * 2f, (float)A_3 * 2f, (float)A_4, (float)(A_5 - A_4));
					return;
				}
				break;
			}
		}
	}

	public void _1717(Graphics A_0, Pen A_1, LitMath.Vector2 A_2, double A_3, double A_4, _171C A_5 = global::_171C.ᜀ)
	{
		switch (0)
		{
		}
		while (true)
		{
			bool flag = A_5 == global::_171C.ᜀ;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flag)
					{
						if (true)
						{
						}
						num = 0;
					}
					else
					{
						A_0.DrawRectangle(A_1, (float)A_2.x, (float)A_2.y, (float)A_3, (float)A_4);
						num = 1;
					}
					continue;
				case 1:
					return;
				case 0:
				{
					double num2 = ModelToCanvas(A_3);
					double num3 = ModelToCanvas(A_4);
					LitMath.Vector2 vector = ModelToCanvas(A_2);
					vector.y -= num3;
					A_0.DrawRectangle(A_1, (float)vector.x, (float)vector.y, (float)num2, (float)num3);
					num = 3;
					continue;
				}
				case 3:
					return;
				}
				break;
			}
		}
	}

	public void _1717(Graphics A_0, Pen A_1, Rectangle2 A_2, _171C A_3 = global::_171C.ᜀ)
	{
		if (true)
		{
		}
		_1717(A_0, A_1, A_2.location, A_2.width, A_2.height, A_3);
	}

	public void _1717(Graphics A_0, Pen A_1, double A_2, double A_3, double A_4, double A_5, _171C A_6 = global::_171C.ᜀ)
	{
		if (true)
		{
		}
		_1717(A_0, A_1, new LitMath.Vector2(A_2, A_3), A_4, A_5, A_6);
	}

	public void _1717(Graphics A_0, Brush A_1, LitMath.Vector2 A_2)
	{
	}

	public LitMath.Vector2 _1717(Graphics A_0, Brush A_1, string A_2, string A_3, double A_4, LitCAD.TextAlignment A_5, LitMath.Vector2 A_6, _171C A_7 = global::_171C.ᜀ)
	{
		switch (0)
		{
		}
		double num2 = default;
		double num3 = default;
		bool flag2 = default;
		LitMath.Vector2 result = default;
		while (true)
		{
			bool flag = A_7 == global::_171C.ᜀ;
			int num = 0;
			while (true)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					if (flag)
					{
						num = 2;
						continue;
					}
					goto case 5;
				case 3:
					num2 = CanvasToModel(num2);
					num3 = CanvasToModel(num3);
					num = 4;
					continue;
				case 5:
				{
					SizeF sizeF = _1717(A_0, A_1, A_2, A_3, (int)A_4, A_5, (float)A_6.x, (float)A_6.y);
					num2 = sizeF.Width;
					num3 = sizeF.Height;
					flag2 = A_7 == global::_171C.ᜀ;
					num = 1;
					continue;
				}
				case 1:
					if (flag2)
					{
						num = 3;
						continue;
					}
					goto case 4;
				case 2:
					A_4 = (int)ModelToCanvas(A_4);
					A_6 = ModelToCanvas(A_6);
					num = 5;
					continue;
				case 4:
					result = new LitMath.Vector2(num2, num3);
					num = 6;
					continue;
				case 6:
					return result;
				}
				break;
			}
		}
	}

	public SizeF _1717(Graphics A_0, Brush A_1, string A_2, string A_3, int A_4, LitCAD.TextAlignment A_5, float A_6, float A_7)
	{
		switch (0)
		{
		}
		Font font = default;
		StringFormat stringFormat = default;
		LitCAD.TextAlignment textAlignment = default;
		SizeF result = default;
		while (true)
		{
			bool flag = A_4 <= 0;
			int num = 9;
			while (true)
			{
				switch (num)
				{
				case 9:
				{
					if (flag)
					{
						num = 15;
						continue;
					}
					FontStyle style = FontStyle.Regular;
					font = new Font(A_3, A_4, style);
					stringFormat = new StringFormat();
					textAlignment = A_5;
					num = 7;
					continue;
				}
				case 12:
					num = 6;
					continue;
				case 7:
					switch (textAlignment)
					{
					case LitCAD.TextAlignment.RightBottom:
						stringFormat.Alignment = StringAlignment.Far;
						stringFormat.LineAlignment = StringAlignment.Far;
						num = 3;
						break;
					case LitCAD.TextAlignment.CenterBottom:
						stringFormat.Alignment = StringAlignment.Center;
						stringFormat.LineAlignment = StringAlignment.Far;
						num = 11;
						break;
					case LitCAD.TextAlignment.RightTop:
						stringFormat.Alignment = StringAlignment.Far;
						stringFormat.LineAlignment = StringAlignment.Near;
						num = 4;
						break;
					default:
						num = 12;
						break;
					case LitCAD.TextAlignment.CenterTop:
						stringFormat.Alignment = StringAlignment.Center;
						stringFormat.LineAlignment = StringAlignment.Near;
						num = 8;
						break;
					case LitCAD.TextAlignment.LeftTop:
						stringFormat.Alignment = StringAlignment.Near;
						stringFormat.LineAlignment = StringAlignment.Near;
						num = 5;
						break;
					case LitCAD.TextAlignment.LeftBottom:
						stringFormat.Alignment = StringAlignment.Near;
						stringFormat.LineAlignment = StringAlignment.Far;
						num = 14;
						break;
					case LitCAD.TextAlignment.RightMiddle:
						stringFormat.Alignment = StringAlignment.Far;
						stringFormat.LineAlignment = StringAlignment.Center;
						num = 13;
						break;
					case LitCAD.TextAlignment.CenterMiddle:
						stringFormat.Alignment = StringAlignment.Center;
						stringFormat.LineAlignment = StringAlignment.Center;
						num = 0;
						break;
					case LitCAD.TextAlignment.LeftMiddle:
						if (true)
						{
						}
						stringFormat.Alignment = StringAlignment.Near;
						stringFormat.LineAlignment = StringAlignment.Center;
						num = 10;
						break;
					}
					continue;
				case 0:
				case 3:
				case 4:
				case 5:
				case 6:
				case 8:
				case 10:
				case 11:
				case 13:
				case 14:
				{
					PointF pointF = new PointF(A_6, A_7);
					A_0.DrawString(A_2, font, A_1, pointF, stringFormat);
					SizeF sizeF = A_0.MeasureString(A_2, font, pointF, stringFormat);
					result = sizeF;
					num = 1;
					continue;
				}
				case 15:
					result = new SizeF(0f, 0f);
					num = 2;
					continue;
				case 1:
				case 2:
					return result;
				}
				break;
			}
		}
	}

	public void _1718(Graphics A_0, Brush A_1, LitMath.Vector2 A_2, double A_3, double A_4, _171C A_5 = global::_171C.ᜀ)
	{
		switch (0)
		{
		}
		while (true)
		{
			bool flag = A_5 == global::_171C.ᜀ;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						if (true)
						{
						}
						num = 3;
					}
					else
					{
						A_0.FillRectangle(A_1, (float)A_2.x, (float)A_2.y, (float)A_3, (float)A_4);
						num = 1;
					}
					continue;
				case 1:
					return;
				case 3:
				{
					double num2 = ModelToCanvas(A_3);
					double num3 = ModelToCanvas(A_4);
					LitMath.Vector2 vector = ModelToCanvas(A_2);
					vector.y -= num3;
					A_0.FillRectangle(A_1, (float)vector.x, (float)vector.y, (float)num2, (float)num3);
					num = 2;
					continue;
				}
				case 2:
					return;
				}
				break;
			}
		}
	}

	public void _1717(Graphics A_0, Brush A_1, Rectangle2 A_2, _171C A_3 = global::_171C.ᜀ)
	{
		if (true)
		{
		}
		_1718(A_0, A_1, A_2.location, A_2.width, A_2.height, A_3);
	}

	public void _1717(Graphics A_0, Brush A_1, double A_2, double A_3, double A_4, double A_5, _171C A_6 = global::_171C.ᜀ)
	{
		if (true)
		{
		}
		_1718(A_0, A_1, new LitMath.Vector2(A_2, A_3), A_4, A_5, A_6);
	}

	public void _1717(Graphics A_0, Brush A_1, LitMath.Vector2 A_2, double A_3, double A_4, _171C A_5 = global::_171C.ᜀ)
	{
		switch (0)
		{
		}
		while (true)
		{
			bool flag = A_5 == global::_171C.ᜀ;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						num = 2;
						continue;
					}
					A_0.FillEllipse(A_1, (float)A_2.x, (float)A_2.y, (float)A_3, (float)A_4);
					num = 1;
					continue;
				case 1:
					return;
				case 2:
				{
					LitMath.Vector2 vector = ModelToCanvas(A_2);
					double num2 = ModelToCanvas(A_3);
					double num3 = ModelToCanvas(A_4);
					A_0.FillEllipse(A_1, (float)vector.x, (float)vector.y, (float)num2, (float)num3);
					if (true)
					{
					}
					num = 3;
					continue;
				}
				case 3:
					return;
				}
				break;
			}
		}
	}

	public void _1717(Graphics A_0, Brush A_1, List<LitMath.Vector2> A_2, _171C A_3 = global::_171C.ᜀ)
	{
		switch (0)
		{
		}
		PointF[] array2 = default;
		int num4 = default;
		bool flag4 = default;
		int num2 = default;
		PointF[] array = default;
		List<LitMath.Vector2> list = default;
		bool flag3 = default;
		int num3 = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = A_3 == global::_171C.ᜀ;
			int num = 12;
			while (true)
			{
				switch (num)
				{
				case 12:
					if (flag)
					{
						num = 9;
						continue;
					}
					array2 = new PointF[A_2.Count];
					num4 = 0;
					num = 11;
					continue;
				case 0:
				case 1:
					flag4 = num2 < A_2.Count;
					num = 8;
					continue;
				case 8:
					if (!flag4)
					{
						num = 5;
						continue;
					}
					array[0] = new PointF((float)list[num2].x, (float)list[num2].y);
					num2++;
					num = 0;
					continue;
				case 4:
				case 11:
					flag3 = num4 < A_2.Count;
					num = 10;
					continue;
				case 10:
					if (!flag3)
					{
						num = 15;
						continue;
					}
					if (true)
					{
					}
					array2[num4] = new PointF((float)A_2[num4].x, (float)A_2[num4].y);
					num4++;
					num = 4;
					continue;
				case 9:
					list = new List<LitMath.Vector2>(A_2.Count);
					num3 = 0;
					num = 3;
					continue;
				case 15:
					A_0.FillPolygon(A_1, array2);
					num = 6;
					continue;
				case 6:
					return;
				case 3:
				case 7:
					flag2 = num3 < A_2.Count;
					num = 14;
					continue;
				case 14:
					if (flag2)
					{
						list.Add(ModelToCanvas(A_2[num3]));
						num3++;
						num = 7;
					}
					else
					{
						num = 13;
					}
					continue;
				case 5:
					A_0.FillPolygon(A_1, array);
					num = 2;
					continue;
				case 2:
					return;
				case 13:
					array = new PointF[A_2.Count];
					num2 = 0;
					num = 1;
					continue;
				}
				break;
			}
		}
	}

	public void _1717(Graphics A_0, ᝎ A_1)
	{
		while (true)
		{
			System.Drawing.Color a_ = System.Drawing.Color.White;
			bool flag = A_1.ᜁ() == ᝎ.ᜀ.ᜀ;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flag)
					{
						num = 1;
						continue;
					}
					a_ = System.Drawing.Color.Blue;
					num = 0;
					continue;
				case 1:
					if (true)
					{
					}
					a_ = System.Drawing.Color.Green;
					num = 3;
					continue;
				case 0:
				case 3:
					global::_1718.ᜀ(A_0, global::_1718.ᜀ.ᜂ, a_, 1, A_1.ᜀ(), A_1.ᜂ());
					return;
				}
				break;
			}
		}
	}

	private void _1717(LitMath.Vector2 A_0, LitMath.Vector2 A_1)
	{
		if (true)
		{
		}
		LitMath.Vector2 vector = ModelToCanvas(A_0);
		this.m__171B += A_1 - vector;
	}

	public double ModelToCanvas(double value)
	{
		double result = value * (double)this.m__171D * this.m__171E;
		if (true)
		{
		}
		return result;
	}

	public LitMath.Vector2 ModelToCanvas(LitMath.Vector2 pointInModel)
	{
		switch (0)
		{
		}
		bool flag4 = default;
		bool flag3 = default;
		bool flag2 = default;
		bool flag = default;
		LitMath.Vector2 result = default;
		while (true)
		{
			LitMath.Vector2 vector = _1717();
			if (true)
			{
			}
			int num = 10;
			while (true)
			{
				int num3;
				int num2;
				int num4;
				int num5;
				switch (num)
				{
				case 10:
					num = (double.IsNaN(vector.x) ? 28 : 13);
					continue;
				case 15:
					pointInModel.x = 1.0;
					num = 19;
					continue;
				case 23:
					num = 22;
					continue;
				case 22:
					num3 = (double.IsInfinity(vector.y) ? 1 : 0);
					goto IL_016f;
				case 14:
					vector.x = 1.0;
					num = 20;
					continue;
				case 24:
					num2 = 1;
					goto IL_020d;
				case 9:
					num3 = 1;
					goto IL_016f;
				case 20:
					num = 11;
					continue;
				case 11:
					num = ((!double.IsNaN(vector.y)) ? 23 : 9);
					continue;
				case 3:
					if (flag4)
					{
						num = 16;
						continue;
					}
					goto case 18;
				case 17:
					num4 = 1;
					goto IL_01bd;
				case 13:
					num = 26;
					continue;
				case 26:
					num5 = (double.IsInfinity(vector.x) ? 1 : 0);
					goto IL_0270;
				case 4:
					if (flag3)
					{
						num = 15;
						continue;
					}
					goto case 19;
				case 18:
					num = 1;
					continue;
				case 1:
					num = ((!double.IsNaN(pointInModel.x)) ? 12 : 17);
					continue;
				case 2:
					if (flag2)
					{
						num = 6;
						continue;
					}
					goto case 27;
				case 16:
					vector.y = 1.0;
					num = 18;
					continue;
				case 6:
					pointInModel.y = 1.0;
					num = 27;
					continue;
				case 8:
					if (flag)
					{
						num = 14;
						continue;
					}
					goto case 20;
				case 28:
					num5 = 1;
					goto IL_0270;
				case 27:
				{
					double x = pointInModel.x * (double)this.m__171D * this.m__171E + vector.x;
					double y = ᜈ.height - pointInModel.y * (double)this.m__171D * this.m__171E + vector.y;
					result = new LitMath.Vector2(x, y);
					num = 0;
					continue;
				}
				case 12:
					num = 7;
					continue;
				case 7:
					num4 = (double.IsInfinity(pointInModel.x) ? 1 : 0);
					goto IL_01bd;
				case 19:
					num = 25;
					continue;
				case 25:
					num = ((!double.IsNaN(pointInModel.y)) ? 5 : 24);
					continue;
				case 5:
					num = 21;
					continue;
				case 21:
					num2 = (double.IsInfinity(pointInModel.y) ? 1 : 0);
					goto IL_020d;
				case 0:
					{
						return result;
					}
					IL_020d:
					flag2 = (byte)num2 != 0;
					num = 2;
					continue;
					IL_016f:
					flag4 = (byte)num3 != 0;
					num = 3;
					continue;
					IL_0270:
					flag = (byte)num5 != 0;
					num = 8;
					continue;
					IL_01bd:
					flag3 = (byte)num4 != 0;
					num = 4;
					continue;
				}
				break;
			}
		}
	}

	public double CanvasToModel(double value)
	{
		if (true)
		{
		}
		return value / ((double)this.m__171D * this.m__171E);
	}

	public LitMath.Vector2 CanvasToModel(LitMath.Vector2 pointInCanvas)
	{
		LitMath.Vector2 vector = _1717();
		double x = pointInCanvas.x - vector.x;
		double y = ᜈ.height - (pointInCanvas.y - vector.y);
		LitMath.Vector2 result = new LitMath.Vector2(x, y) / ((double)this.m__171D * this.m__171E);
		if (true)
		{
		}
		return result;
	}
}
internal class _1759 : ᝑ
{
	internal override bool ᜀ(Bounding A_0, Entity A_1)
	{
		switch (0)
		{
		}
		Bounding bounding = default;
		bool flag4 = default;
		bool flag6 = default;
		double num2 = default;
		bool flag5 = default;
		LitMath.Vector2 current = default;
		Circle circle = default;
		LitMath.Vector2 vector2 = default;
		bool flag7 = default;
		bool result = default;
		List<LitMath.Vector2>.Enumerator enumerator = default;
		bool flag3 = default;
		bool flag2 = default;
		while (true)
		{
			Arc arc = A_1 as Arc;
			bool flag = arc == null;
			int num = 9;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (flag)
					{
						num = 5;
						continue;
					}
					bounding = arc.bounding;
					flag4 = A_0.Contains(bounding);
					num = 0;
					continue;
				case 12:
					try
					{
						num = 10;
						while (true)
						{
							switch (num)
							{
							case 0:
								flag6 = ᜀ(num2, arc.startAngle, arc.endAngle);
								num = 11;
								continue;
							case 11:
								num = (flag6 ? 1 : 5);
								continue;
							case 2:
								if (flag5)
								{
									num = 9;
									continue;
								}
								goto case 5;
							case 13:
								num2 = Math.PI * 2.0 - num2;
								num = 0;
								continue;
							case 9:
							{
								LitMath.Vector2 vector3 = current - circle.center;
								num2 = LitMath.Vector2.AngleInRadian(vector2, vector3);
								flag7 = LitMath.Vector2.Cross(vector2, vector3) < 0.0;
								num = 6;
								continue;
							}
							case 6:
								if (flag7)
								{
									num = 13;
									continue;
								}
								goto case 0;
							case 1:
								result = true;
								num = 7;
								continue;
							case 7:
								break;
							default:
								num = 4;
								continue;
							case 4:
								if (enumerator.MoveNext())
								{
									current = enumerator.Current;
									flag5 = LitMath.Vector2.Distance(current, circle.center) >= circle.radius;
									num = 2;
								}
								else
								{
									num = 8;
								}
								continue;
							case 5:
								num = 12;
								continue;
							case 8:
								num = 3;
								continue;
							case 3:
								goto IL_0303;
							}
							break;
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
					goto case 1;
				case 4:
					if (true)
					{
					}
					if (flag3)
					{
						num = 8;
						continue;
					}
					result = false;
					num = 3;
					continue;
				case 0:
					if (flag4)
					{
						num = 11;
						continue;
					}
					flag2 = !A_0.IntersectWith(bounding);
					num = 10;
					continue;
				case 5:
					result = false;
					num = 6;
					continue;
				case 7:
					result = false;
					num = 13;
					continue;
				case 11:
					result = true;
					num = 2;
					continue;
				case 8:
				{
					double left = A_0.left;
					double right = A_0.right;
					double top = A_0.top;
					double bottom = A_0.bottom;
					List<LitMath.Vector2> list = new List<LitMath.Vector2>();
					list.Add(new LitMath.Vector2(left, top));
					list.Add(new LitMath.Vector2(left, bottom));
					list.Add(new LitMath.Vector2(right, top));
					list.Add(new LitMath.Vector2(right, bottom));
					vector2 = new LitMath.Vector2(1.0);
					enumerator = list.GetEnumerator();
					num = 12;
					continue;
				}
				case 10:
					if (!flag2)
					{
						circle = new Circle(arc.center, arc.radius);
						LitMath.Vector2 vector = new LitMath.Vector2(Math.Max(A_0.left, Math.Min(circle.center.x, A_0.right)), Math.Max(A_0.bottom, Math.Min(circle.center.y, A_0.top)));
						flag3 = LitMath.Vector2.Distance(vector, circle.center) <= circle.radius;
						num = 4;
					}
					else
					{
						num = 7;
					}
					continue;
				case 1:
				case 2:
				case 3:
				case 6:
				case 13:
					{
						return result;
					}
					IL_0303:
					result = false;
					num = 1;
					continue;
				}
				break;
			}
		}
	}

	private bool ᜀ(double A_0, double A_1, double A_2)
	{
		bool result = default;
		while (true)
		{
			bool flag = A_2 >= A_1;
			int num = 7;
			while (true)
			{
				int num3;
				int num2;
				switch (num)
				{
				case 7:
					if (flag)
					{
						num = 6;
						continue;
					}
					if (true)
					{
					}
					num = 10;
					continue;
				case 4:
					num = 1;
					continue;
				case 1:
					num3 = ((A_0 <= A_2) ? 1 : 0);
					goto IL_009d;
				case 10:
					num = ((A_0 >= A_1) ? 5 : 4);
					continue;
				case 8:
					num = 11;
					continue;
				case 11:
					num2 = ((A_0 <= A_2) ? 1 : 0);
					goto IL_00d6;
				case 6:
					num = 0;
					continue;
				case 0:
					num = ((!(A_0 >= A_1)) ? 2 : 8);
					continue;
				case 5:
					num3 = 1;
					goto IL_009d;
				case 2:
					num2 = 0;
					goto IL_00d6;
				case 3:
				case 9:
					{
						return result;
					}
					IL_009d:
					result = (byte)num3 != 0;
					num = 9;
					continue;
					IL_00d6:
					result = (byte)num2 != 0;
					num = 3;
					continue;
				}
				break;
			}
		}
	}
}
internal static class _1718
{
	internal enum ᜀ
	{
		ᜀ,
		ᜁ,
		ᜂ,
		ᜃ,
		ᜄ
	}

	private static int m_ᜀ;

	private static int ᜁ;

	private static int ᜂ;

	public static void ᜀ(Graphics A_0, ᜀ A_1, System.Drawing.Color A_2, int A_3, LitMath.Vector2 A_4, LitMath.Vector2 A_5)
	{
		if (true)
		{
		}
		IntPtr hdc = A_0.GetHdc();
		IntPtr intPtr = CreatePen(A_1, A_3, ᜀ(A_2.R, A_2.G, A_2.B));
		SetBkMode(hdc, ᜂ);
		SetROP2(hdc, ᜁ);
		IntPtr a_ = SelectObject(hdc, intPtr);
		IntPtr a_2 = SelectObject(hdc, GetStockObject(_1718.m_ᜀ));
		Rectangle(hdc, (int)A_4.x, (int)A_4.y, (int)A_5.x, (int)A_5.y);
		SelectObject(hdc, a_2);
		SelectObject(hdc, a_);
		DeleteObject(intPtr);
		A_0.ReleaseHdc(hdc);
	}

	public static void ᜀ(Graphics A_0, IntPtr A_1, LitMath.Vector2 A_2, LitMath.Vector2 A_3)
	{
		if (true)
		{
		}
		IntPtr hdc = A_0.GetHdc();
		SetBkMode(hdc, ᜂ);
		SetROP2(hdc, ᜁ);
		IntPtr a_ = SelectObject(hdc, A_1);
		IntPtr a_2 = SelectObject(hdc, GetStockObject(_1718.m_ᜀ));
		Rectangle(hdc, (int)A_2.x, (int)A_2.y, (int)A_3.x, (int)A_3.y);
		SelectObject(hdc, a_2);
		SelectObject(hdc, a_);
		A_0.ReleaseHdc(hdc);
	}

	[DllImport("gdi32.dll")]
	private static extern int SetROP2(IntPtr A_0, int A_1);

	[DllImport("gdi32.dll")]
	public static extern int SetBkMode(IntPtr A_0, int A_1);

	[DllImport("gdi32.dll")]
	internal static extern IntPtr CreatePen(ᜀ A_0, int A_1, int A_2);

	[DllImport("gdi32.dll")]
	private static extern bool DeleteObject(IntPtr A_0);

	[DllImport("gdi32.dll")]
	private static extern IntPtr SelectObject(IntPtr A_0, IntPtr A_1);

	[DllImport("gdi32.dll")]
	private static extern void Rectangle(IntPtr A_0, int A_1, int A_2, int A_3, int A_4);

	[DllImport("gdi32.dll")]
	private static extern IntPtr GetStockObject(int A_0);

	internal static int ᜀ(int A_0, int A_1, int A_2)
	{
		int result = A_0 | (A_1 << 8) | (A_2 << 16);
		if (true)
		{
		}
		return result;
	}

	static _1718()
	{
		_1718.m_ᜀ = 5;
		ᜁ = 7;
		ᜂ = 1;
	}
}
internal class _1758
{
	private const string ᜀ = "File";

	private const string ᜁ = "New";
}
internal abstract class _1736
{
	public delegate void ᜀ(_1736 A_0, ᜌ A_1);

	protected _1757 ᜀ = null;

	protected List<Control> ᜁ = new List<Control>();

	protected Label ᜂ = null;

	private bool ᜃ = false;

	protected LitMath.Vector2 ᜄ = new LitMath.Vector2(0.0, 0.0);

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private ᜀ m_ᜅ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private ᜀ m_ᜆ;

	[SpecialName]
	public bool ᜉ()
	{
		return ᜃ;
	}

	[SpecialName]
	public void ᜅ(bool A_0)
	{
		ᜃ = A_0;
	}

	[SpecialName]
	public virtual LitMath.Vector2 ᜈ()
	{
		return ᜄ;
	}

	[SpecialName]
	public virtual void ᜅ(LitMath.Vector2 A_0)
	{
		ᜄ = A_0;
		_1715();
	}

	public abstract void _1715();

	[SpecialName]
	public void ᜆ(string A_0)
	{
		ᜂ.Text = A_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void ᜆ(ᜀ A_0)
	{
		ᜀ ᜀ3 = default;
		while (true)
		{
			if (true)
			{
			}
			ᜀ ᜀ2 = this.m_ᜅ;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					ᜀ3 = ᜀ2;
					ᜀ value = (ᜀ)Delegate.Combine(ᜀ3, A_0);
					ᜀ2 = Interlocked.CompareExchange(ref this.m_ᜅ, value, ᜀ3);
					num = 0;
					continue;
				}
				case 0:
					if ((object)ᜀ2 == ᜀ3)
					{
						num = 1;
						continue;
					}
					goto case 2;
				case 1:
					return;
				}
				break;
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void ᜈ(ᜀ A_0)
	{
		ᜀ ᜀ3 = default;
		while (true)
		{
			if (true)
			{
			}
			ᜀ ᜀ2 = this.m_ᜅ;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					ᜀ3 = ᜀ2;
					ᜀ value = (ᜀ)Delegate.Remove(ᜀ3, A_0);
					ᜀ2 = Interlocked.CompareExchange(ref this.m_ᜅ, value, ᜀ3);
					num = 0;
					continue;
				}
				case 0:
					if ((object)ᜀ2 == ᜀ3)
					{
						num = 2;
						continue;
					}
					goto case 1;
				case 2:
					return;
				}
				break;
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void ᜅ(ᜀ A_0)
	{
		ᜀ ᜀ3 = default;
		while (true)
		{
			ᜀ ᜀ2 = this.m_ᜆ;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					ᜀ3 = ᜀ2;
					ᜀ value = (ᜀ)Delegate.Combine(ᜀ3, A_0);
					ᜀ2 = Interlocked.CompareExchange(ref this.m_ᜆ, value, ᜀ3);
					num = 1;
					continue;
				}
				case 1:
					if ((object)ᜀ2 == ᜀ3)
					{
						if (true)
						{
						}
						num = 0;
						continue;
					}
					goto case 2;
				case 0:
					return;
				}
				break;
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void ᜇ(ᜀ A_0)
	{
		ᜀ ᜀ3 = default;
		while (true)
		{
			ᜀ ᜀ2 = this.m_ᜆ;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					ᜀ3 = ᜀ2;
					ᜀ value = (ᜀ)Delegate.Remove(ᜀ3, A_0);
					ᜀ2 = Interlocked.CompareExchange(ref this.m_ᜆ, value, ᜀ3);
					num = 1;
					continue;
				}
				case 1:
					if ((object)ᜀ2 == ᜀ3)
					{
						num = 2;
						continue;
					}
					goto case 0;
				case 2:
					if (1 == 0)
					{
					}
					return;
				}
				break;
			}
		}
	}

	public _1736(_1757 A_0)
	{
		this.ᜀ = A_0;
		ᜂ = new Label();
		ᜂ.BackColor = System.Drawing.Color.FromArgb(153, 153, 153);
		ᜂ.ForeColor = System.Drawing.Color.Black;
		ᜂ.TextAlign = ContentAlignment.MiddleLeft;
		ᜂ.Padding = new Padding(3, 3, 3, 3);
		ᜂ.AutoSize = true;
		ᜁ.Add(ᜂ);
	}

	protected virtual void ᜇ()
	{
		List<Control>.Enumerator enumerator = ᜁ.GetEnumerator();
		try
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = 4;
					break;
				case 4:
					if (enumerator.MoveNext())
					{
						Control current = enumerator.Current;
						this.ᜀ.get_canvas().AddChild(current);
						num = 2;
					}
					else
					{
						num = 3;
					}
					break;
				case 3:
					num = 0;
					break;
				case 0:
					return;
				}
			}
		}
		finally
		{
			if (true)
			{
			}
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	protected virtual void ᜊ()
	{
		using List<Control>.Enumerator enumerator = ᜁ.GetEnumerator();
		int num = 3;
		while (true)
		{
			switch (num)
			{
			default:
				if (true)
				{
				}
				num = 2;
				break;
			case 2:
				if (enumerator.MoveNext())
				{
					Control current = enumerator.Current;
					this.ᜀ.get_canvas().RemoveChild(current);
					num = 4;
				}
				else
				{
					num = 0;
				}
				break;
			case 0:
				num = 1;
				break;
			case 1:
				return;
			}
		}
	}

	public virtual void _1716()
	{
		ᜇ();
	}

	public virtual void _1717()
	{
		while (true)
		{
			if (true)
			{
			}
			ᜊ();
			bool flag = this.m_ᜅ != null;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					this.m_ᜅ(this, _1718());
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	[SpecialName]
	protected abstract ᜌ _1718();

	public virtual void _1719()
	{
		while (true)
		{
			ᜊ();
			bool flag = this.m_ᜆ != null;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					this.m_ᜆ(this, _171A());
					if (true)
					{
					}
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	[SpecialName]
	protected abstract ᜌ _171A();
}
internal class _1732 : global::ᝁ<int>
{
	protected override bool _1714()
	{
		if (true)
		{
		}
		return int.TryParse(ᜀ.Text, out ᜁ);
	}

	public _1732(_1757 A_0, int A_1)
		: base(A_0, A_1.ToString())
	{
	}
}
internal class _1737<ᜀ> : ᜌ
{
	protected new ᜀ ᜀ;

	[SpecialName]
	public ᜀ ᜁ()
	{
		return this.ᜀ;
	}

	public _1737(_1735 A_0, ᜀ A_1)
		: base(A_0)
	{
		this.ᜀ = A_1;
	}
}
internal enum _1735
{
	ᜀ,
	ᜁ,
	ᜂ
}
internal class _1739 : ᜠ
{
	internal override bool ᜁ(ᜥ A_0, Entity A_1)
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
			LitCAD.DatabaseServices.Ray ray = A_1 as LitCAD.DatabaseServices.Ray;
			bool flag = ray == null;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					if (flag)
					{
						num = 2;
						continue;
					}
					Bounding a_ = A_0.ᜄ();
					result = ᜀ(a_, ray);
					num = 3;
					continue;
				}
				case 2:
					result = false;
					num = 1;
					continue;
				case 1:
				case 3:
					return result;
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
		bool result = default;
		while (true)
		{
			LitCAD.DatabaseServices.Ray ray = A_1 as LitCAD.DatabaseServices.Ray;
			bool flag = ray == null;
			if (true)
			{
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					if (flag)
					{
						num = 3;
						continue;
					}
					Bounding a_ = A_0.ᜄ();
					result = ᜀ(a_, ray);
					num = 2;
					continue;
				}
				case 3:
					result = false;
					num = 1;
					continue;
				case 1:
				case 2:
					return result;
				}
				break;
			}
		}
	}

	internal static bool ᜀ(Bounding A_0, LitCAD.DatabaseServices.Ray A_1)
	{
		switch (0)
		{
		}
		double num2 = default;
		double num3 = default;
		double num5 = default;
		double num6 = default;
		bool result = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = !A_1.bounding.IntersectWith(A_0);
			int num = 4;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 4:
				{
					if (flag)
					{
						num = 9;
						continue;
					}
					LitMath.Vector2 vector = new LitMath.Vector2(A_0.left, A_0.bottom);
					LitMath.Vector2 vector2 = new LitMath.Vector2(A_0.left, A_0.top);
					LitMath.Vector2 vector3 = new LitMath.Vector2(A_0.right, A_0.top);
					LitMath.Vector2 vector4 = new LitMath.Vector2(A_0.right, A_0.bottom);
					num2 = LitMath.Vector2.Cross(vector - A_1.basePoint, A_1.direction);
					num3 = LitMath.Vector2.Cross(vector2 - A_1.basePoint, A_1.direction);
					num5 = LitMath.Vector2.Cross(vector3 - A_1.basePoint, A_1.direction);
					num6 = LitMath.Vector2.Cross(vector4 - A_1.basePoint, A_1.direction);
					num = 5;
					continue;
				}
				case 5:
					if (!(num2 * num3 <= 0.0))
					{
						num = 10;
						continue;
					}
					goto IL_01eb;
				case 12:
					result = true;
					num = 7;
					continue;
				case 1:
					num = 3;
					continue;
				case 3:
					num4 = ((num2 * num6 <= 0.0) ? 1 : 0);
					goto IL_0202;
				case 9:
					result = false;
					num = 11;
					continue;
				case 10:
					num = 8;
					continue;
				case 8:
					if (!(num2 * num5 <= 0.0))
					{
						num = 1;
						continue;
					}
					goto IL_01eb;
				case 0:
					if (true)
					{
					}
					num4 = 1;
					goto IL_0202;
				case 2:
					if (!flag2)
					{
						result = false;
						num = 6;
					}
					else
					{
						num = 12;
					}
					continue;
				case 6:
				case 7:
				case 11:
					{
						return result;
					}
					IL_01eb:
					num = 0;
					continue;
					IL_0202:
					flag2 = (byte)num4 != 0;
					num = 2;
					continue;
				}
				break;
			}
		}
	}
}
internal class _1714 : ᜠ
{
	internal override bool ᜁ(ᜥ A_0, Entity A_1)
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
			Text text = A_1 as Text;
			bool flag = text == null;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					if (flag)
					{
						num = 3;
						continue;
					}
					ᜪ ᜪ2 = new ᜪ();
					result = ᜪ2.ᜀ(A_0.ᜄ(), text);
					num = 2;
					continue;
				}
				case 3:
					result = false;
					num = 1;
					continue;
				case 1:
				case 2:
					return result;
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
		bool result = default;
		while (true)
		{
			Text text = A_1 as Text;
			bool flag = text == null;
			if (true)
			{
			}
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					if (flag)
					{
						num = 2;
						continue;
					}
					ᜪ ᜪ2 = new ᜪ();
					result = ᜪ2.ᜀ(A_0.ᜄ(), text);
					num = 0;
					continue;
				}
				case 2:
					result = false;
					num = 1;
					continue;
				case 0:
				case 1:
					return result;
				}
				break;
			}
		}
	}
}
internal class _173F : ᜠ
{
	internal override bool ᜁ(ᜥ A_0, Entity A_1)
	{
		bool result = default;
		while (true)
		{
			Circle circle = A_1 as Circle;
			bool flag = circle == null;
			if (true)
			{
			}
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
					result = ᜅ.ᜀ(A_0.ᜄ(), circle);
					num = 0;
					continue;
				case 3:
					result = false;
					num = 1;
					continue;
				case 0:
				case 1:
					return result;
				}
				break;
			}
		}
	}

	internal override bool ᜂ(ᜥ A_0, Entity A_1)
	{
		bool result = default;
		while (true)
		{
			Circle circle = A_1 as Circle;
			bool flag = circle == null;
			if (true)
			{
			}
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flag)
					{
						num = 1;
						continue;
					}
					result = ᜅ.ᜀ(A_0.ᜄ(), circle);
					num = 0;
					continue;
				case 1:
					result = false;
					num = 3;
					continue;
				case 0:
				case 3:
					return result;
				}
				break;
			}
		}
	}
}
internal class _1719 : ᜠ
{
	private bool ᜀ(Bounding A_0, Bounding A_1)
	{
		bool result = default;
		bool flag = default;
		while (true)
		{
			int num = 8;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 8:
					if (A_0.left < A_1.left)
					{
						num = 9;
						continue;
					}
					goto IL_00c4;
				case 10:
					num = 3;
					continue;
				case 3:
					if (true)
					{
					}
					if (A_0.top > A_1.top)
					{
						num = 1;
						continue;
					}
					goto IL_00c4;
				case 1:
					num = 5;
					continue;
				case 5:
					num2 = ((A_0.right > A_1.right) ? 1 : 0);
					goto IL_00fd;
				case 7:
					result = true;
					num = 11;
					continue;
				case 4:
					num2 = 0;
					goto IL_00fd;
				case 9:
					num = 2;
					continue;
				case 2:
					if (A_0.bottom < A_1.bottom)
					{
						num = 10;
						continue;
					}
					goto IL_00c4;
				case 0:
					if (!flag)
					{
						result = false;
						num = 6;
					}
					else
					{
						num = 7;
					}
					continue;
				case 6:
				case 11:
					{
						return result;
					}
					IL_00c4:
					num = 4;
					continue;
					IL_00fd:
					flag = (byte)num2 != 0;
					num = 0;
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
			Polyline polyline = A_1 as Polyline;
			bool flag = polyline == null;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						if (true)
						{
						}
						num = 2;
					}
					else
					{
						Bounding a_ = A_0.ᜄ();
						Bounding bounding = polyline.bounding;
						flag2 = ᜀ(bounding, a_);
						num = 3;
					}
					continue;
				case 1:
					result = true;
					num = 6;
					continue;
				case 3:
					if (flag2)
					{
						num = 1;
						continue;
					}
					result = false;
					num = 4;
					continue;
				case 2:
					result = false;
					num = 5;
					continue;
				case 4:
				case 5:
				case 6:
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
		int num2 = default;
		bool flag3 = default;
		bool flag4 = default;
		Line2 a_2 = default;
		bool flag2 = default;
		bool result = default;
		while (true)
		{
			Polyline polyline = A_1 as Polyline;
			bool flag = polyline == null;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flag)
					{
						num = 8;
						continue;
					}
					a_ = A_0.ᜄ();
					num2 = 1;
					num = 5;
					continue;
				case 11:
					if (!flag3)
					{
						num2++;
						num = 4;
					}
					else
					{
						num = 0;
					}
					continue;
				case 4:
				case 5:
					flag4 = num2 < polyline.NumberOfVertices;
					num = 3;
					continue;
				case 3:
				{
					if (!flag4)
					{
						num = 10;
						continue;
					}
					a_2 = new Line2(polyline.GetPointAt(num2 - 1), polyline.GetPointAt(num2));
					LitMath.Vector2 pointAt = polyline.GetPointAt(num2 - 1);
					LitMath.Vector2 pointAt2 = polyline.GetPointAt(num2);
					LitMath.Vector2 vector = new LitMath.Vector2(pointAt.x - pointAt2.x, pointAt.y - pointAt2.y);
					LitMath.Vector2 vector2 = new LitMath.Vector2(pointAt.x - a_.center.x, pointAt.y - a_.center.y);
					LitMath.Vector2 vector3 = new LitMath.Vector2(a_.center.x - pointAt2.x, a_.center.y - pointAt2.y);
					double num3 = Math.Sqrt(vector.x * vector.x + vector.y * vector.y);
					double num4 = Math.Sqrt(vector2.x * vector2.x + vector2.y * vector2.y);
					double num5 = Math.Sqrt(vector3.x * vector3.x + vector3.y * vector3.y);
					flag2 = Math.Abs(num4 + num5 - num3) < 0.1;
					num = 13;
					continue;
				}
				case 8:
					result = false;
					num = 12;
					continue;
				case 0:
					result = true;
					num = 6;
					continue;
				case 10:
					result = false;
					num = 1;
					continue;
				case 7:
					result = true;
					if (true)
					{
					}
					num = 9;
					continue;
				case 13:
					if (!flag2)
					{
						flag3 = ᜤ.ᜀ(a_, a_2);
						num = 11;
					}
					else
					{
						num = 7;
					}
					continue;
				case 1:
				case 6:
				case 9:
				case 12:
					return result;
				}
				break;
			}
		}
	}
}
internal class _171E
{
	internal enum ᜀ
	{
		ᜀ,
		ᜁ,
		ᜂ,
		ᜃ
	}

	private _1757 m_ᜀ = null;

	private ᜀ m_ᜁ = _171E.ᜀ.ᜀ;

	private LitMath.Vector2 m_ᜂ = new LitMath.Vector2(0.0, 0.0);

	private LitMath.Vector2 m_ᜃ = new LitMath.Vector2(0.0, 0.0);

	private ᜥ m_ᜄ = null;

	private ᝎ m_ᜅ = null;

	private ᜬ m_ᜆ = null;

	private ᜢ m_ᜇ = null;

	private ᜈ m_ᜈ = null;

	private bool m_ᜉ = true;

	private Bitmap ᜊ = null;

	[SpecialName]
	internal ᜀ ᜉ()
	{
		return this.m_ᜁ;
	}

	[SpecialName]
	internal void ᜀ(ᜀ A_0)
	{
		while (true)
		{
			if (true)
			{
			}
			bool flag = this.m_ᜁ != A_0;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					this.m_ᜁ = A_0;
					ᜁ();
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	[SpecialName]
	internal LitMath.Vector2 ᜅ()
	{
		return this.m_ᜂ;
	}

	[SpecialName]
	internal void ᜀ(LitMath.Vector2 A_0)
	{
		this.m_ᜂ = A_0;
	}

	[SpecialName]
	internal LitMath.Vector2 ᜃ()
	{
		return this.m_ᜃ;
	}

	[SpecialName]
	internal int ᜆ()
	{
		return this.m_ᜄ.ᜁ();
	}

	[SpecialName]
	internal void ᜁ(int A_0)
	{
		while (true)
		{
			if (true)
			{
			}
			bool flag = this.m_ᜄ.ᜁ() != A_0;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					this.m_ᜄ.ᜀ(A_0);
					ᜁ();
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	[SpecialName]
	internal int ᜄ()
	{
		return this.m_ᜆ.ᜀ();
	}

	[SpecialName]
	internal void ᜀ(int A_0)
	{
		while (true)
		{
			bool flag = this.m_ᜆ.ᜀ() != A_0;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					this.m_ᜆ.ᜀ(A_0);
					ᜁ();
					if (true)
					{
					}
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	[SpecialName]
	internal bool ᜈ()
	{
		return this.m_ᜉ;
	}

	[SpecialName]
	internal void ᜀ(bool A_0)
	{
		bool flag2 = default;
		while (true)
		{
			bool flag = this.m_ᜉ != A_0;
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (flag)
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					num = 3;
					continue;
				case 3:
					return;
				case 5:
					this.m_ᜈ.ᜂ();
					num = 1;
					continue;
				case 2:
					this.m_ᜈ.ᜄ();
					this.m_ᜉ = A_0;
					flag2 = this.m_ᜉ;
					num = 0;
					continue;
				case 0:
					if (true)
					{
					}
					if (flag2)
					{
						num = 5;
						continue;
					}
					goto case 1;
				}
				break;
			}
		}
	}

	private void ᜁ()
	{
		switch (0)
		{
		}
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			ᜊ = new Bitmap(this.m_ᜆ.ᜀ(), this.m_ᜆ.ᜀ());
			Graphics graphics = Graphics.FromImage(ᜊ);
			Pen pen = ᜰ.ᜀ().ᜀ(System.Drawing.Color.Black, 1.0);
			int num = 5;
			while (true)
			{
				int num2;
				int num3;
				switch (num)
				{
				case 5:
					num = ((this.m_ᜁ == _171E.ᜀ.ᜀ) ? 10 : 12);
					continue;
				case 7:
					num2 = 1;
					goto IL_00fb;
				case 3:
					num = 0;
					continue;
				case 0:
					num = ((this.m_ᜁ != _171E.ᜀ.ᜀ) ? 1 : 7);
					continue;
				case 10:
					num3 = 1;
					goto IL_0227;
				case 4:
					if (flag2)
					{
						num = 6;
						continue;
					}
					return;
				case 12:
					num = 13;
					continue;
				case 13:
					num3 = ((this.m_ᜁ == _171E.ᜀ.ᜁ) ? 1 : 0);
					goto IL_0227;
				case 1:
					num = 8;
					continue;
				case 8:
					num2 = ((this.m_ᜁ == _171E.ᜀ.ᜂ) ? 1 : 0);
					goto IL_00fb;
				case 6:
					if (true)
					{
					}
					graphics.DrawLine(pen, ᜊ.Width / 2, 0, ᜊ.Width / 2, ᜊ.Height);
					graphics.DrawLine(pen, 0, ᜊ.Height / 2, ᜊ.Width, ᜊ.Height / 2);
					num = 9;
					continue;
				case 9:
					return;
				case 2:
					graphics.DrawRectangle(pen, (ᜊ.Width - this.m_ᜄ.ᜁ()) / 2, (ᜊ.Height - this.m_ᜄ.ᜁ()) / 2, this.m_ᜄ.ᜁ(), this.m_ᜄ.ᜁ());
					num = 3;
					continue;
				case 11:
					{
						if (flag)
						{
							num = 2;
							continue;
						}
						goto case 3;
					}
					IL_0227:
					flag = (byte)num3 != 0;
					num = 11;
					continue;
					IL_00fb:
					flag2 = (byte)num2 != 0;
					num = 4;
					continue;
				}
				break;
			}
		}
	}

	internal _171E(_1757 A_0)
	{
		this.m_ᜀ = A_0;
		this.m_ᜄ = new ᜥ(this.m_ᜀ);
		this.m_ᜄ.ᜀ(20);
		this.m_ᜆ = new ᜬ(this.m_ᜀ);
		this.m_ᜆ.ᜀ(60);
		this.m_ᜇ = new ᜢ(this.m_ᜀ);
		this.m_ᜈ = new ᜈ(this.m_ᜀ);
		ᜁ();
	}

	internal _1752 ᜂ(MouseEventArgs A_0)
	{
		switch (0)
		{
		}
		bool flag9 = default;
		bool flag8 = default;
		bool flag7 = default;
		bool flag20 = default;
		List<Selection> list = default;
		Entity entity6 = default;
		IEnumerator<Selection> enumerator2 = default;
		bool flag32 = default;
		Selection current = default;
		List<Selection>.Enumerator enumerator = default;
		Selections selections = default;
		bool flag19 = default;
		bool flag5 = default;
		bool flag35 = default;
		List<Selection> list4 = default;
		List<Selection> list2 = default;
		bool flag36 = default;
		bool flag17 = default;
		bool flag23 = default;
		bool flag30 = default;
		bool flag31 = default;
		bool flag27 = default;
		bool flag28 = default;
		Entity entity3 = default;
		bool flag22 = default;
		bool flag16 = default;
		bool flag10 = default;
		bool flag3 = default;
		bool flag4 = default;
		bool flag37 = default;
		bool flag14 = default;
		bool flag24 = default;
		List<Selection> list3 = default;
		bool flag6 = default;
		bool flag34 = default;
		bool flag33 = default;
		bool flag26 = default;
		bool flag21 = default;
		bool flag29 = default;
		bool flag18 = default;
		bool flag25 = default;
		bool flag2 = default;
		bool flag15 = default;
		bool flag13 = default;
		bool flag12 = default;
		bool flag11 = default;
		_1752 result = default;
		bool flag = default;
		while (true)
		{
			this.m_ᜂ.x = A_0.X;
			this.m_ᜂ.y = A_0.Y;
			_1752 obj = null;
			ᜀ ᜀ2 = this.m_ᜁ;
			ᜀ ᜀ3 = ᜀ2;
			int num = 53;
			while (true)
			{
				switch (num)
				{
				case 53:
					switch (ᜀ3)
					{
					default:
						num = 118;
						break;
					case _171E.ᜀ.ᜁ:
						flag9 = A_0.Button == MouseButtons.Left;
						num = 108;
						break;
					case _171E.ᜀ.ᜃ:
						flag8 = A_0.Button == MouseButtons.Left;
						num = 74;
						break;
					case _171E.ᜀ.ᜂ:
						this.m_ᜃ = this.m_ᜇ.ᜀ(this.m_ᜂ);
						num = 20;
						break;
					case _171E.ᜀ.ᜀ:
						flag7 = A_0.Button == MouseButtons.Left;
						num = 54;
						break;
					}
					continue;
				case 116:
					num = 98;
					continue;
				case 17:
				case 52:
				case 68:
					num = 31;
					continue;
				case 23:
				case 25:
				case 29:
				case 32:
				case 33:
				case 57:
				case 69:
				case 109:
					flag20 = ᜀ();
					num = 34;
					continue;
				case 34:
					if (flag20)
					{
						num = 6;
						continue;
					}
					(this.m_ᜀ.get_document() as Document).selections.Add(list);
					num = 19;
					continue;
				case 110:
				{
					this.m_ᜀ.ᜬ();
					Database database9 = (this.m_ᜀ.get_document() as Document).database;
					Entity entity9 = database9.GetObject(list[0].objectId) as Entity;
					entity9.color = LitCAD.Colors.Color.FromRGB(byte.MaxValue, 0, byte.MaxValue);
					this.m_ᜀ._1719(entity9);
					num = 25;
					continue;
				}
				case 81:
					entity6.currentDYINdex = this.m_ᜀ._171A();
					entity6.SetDYP(this.m_ᜀ._171A());
					this.m_ᜀ._171A(A_0: true);
					num = 116;
					continue;
				case 119:
					try
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 3:
								try
								{
									num = 2;
									while (true)
									{
										switch (num)
										{
										default:
											num = 0;
											continue;
										case 0:
										{
											if (!enumerator2.MoveNext())
											{
												num = 5;
												continue;
											}
											Selection current2 = enumerator2.Current;
											flag32 = current.objectId == current2.objectId;
											num = 7;
											continue;
										}
										case 3:
										{
											ᝅ ᝅ2 = new ᝅ();
											obj = ᝅ2;
											num = 6;
											continue;
										}
										case 7:
											num = (flag32 ? 3 : 4);
											continue;
										case 5:
										case 6:
											num = 1;
											continue;
										case 1:
											break;
										}
										break;
									}
								}
								finally
								{
									num = 2;
									while (true)
									{
										switch (num)
										{
										default:
											if (enumerator2 != null)
											{
												num = 1;
												continue;
											}
											break;
										case 1:
											enumerator2.Dispose();
											num = 0;
											continue;
										case 0:
											break;
										}
										break;
									}
								}
								num = 1;
								continue;
							default:
								num = 4;
								continue;
							case 4:
								if (enumerator.MoveNext())
								{
									current = enumerator.Current;
									enumerator2 = selections.GetEnumerator();
									num = 3;
								}
								else
								{
									num = 5;
								}
								continue;
							case 5:
								num = 2;
								continue;
							case 2:
								break;
							}
							break;
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
					num = 95;
					continue;
				case 45:
				case 101:
					num = 105;
					continue;
				case 19:
				case 86:
					num = 87;
					continue;
				case 79:
					flag19 = this.m_ᜈ.ᜃ() == null;
					num = 117;
					continue;
				case 117:
					if (flag19)
					{
						num = 107;
						continue;
					}
					goto case 66;
				case 104:
					num = 18;
					continue;
				case 114:
					num = 65;
					continue;
				case 118:
					num = 122;
					continue;
				case 46:
				{
					this.m_ᜀ.ᜬ();
					LitMath.Vector2 vector = this.m_ᜀ.CanvasToModel(this.m_ᜂ);
					Database database = (this.m_ᜀ.get_document() as Document).database;
					Entity entity = database.GetObject(list[0].objectId) as Entity;
					_1757 obj2 = this.m_ᜀ;
					int num2 = obj2._171A();
					obj2._1717(num2 + 1);
					entity.currentDYINdex = this.m_ᜀ._171A();
					entity.SetDYP(this.m_ᜀ._171A());
					this.m_ᜀ._171A(A_0: true);
					num = 29;
					continue;
				}
				case 39:
					if (flag5)
					{
						num = 123;
						continue;
					}
					flag35 = this.m_ᜀ._171C();
					num = 60;
					continue;
				case 88:
					enumerator = list4.GetEnumerator();
					num = 119;
					continue;
				case 41:
					(this.m_ᜀ.get_document() as Document).selections.Remove(list2);
					num = 120;
					continue;
				case 90:
					flag36 = this.m_ᜀ._1718();
					num = 10;
					continue;
				case 10:
					if (flag36)
					{
						num = 14;
						continue;
					}
					flag17 = this.m_ᜀ.ᜭ();
					num = 96;
					continue;
				case 36:
					if (flag23)
					{
						num = 90;
						continue;
					}
					goto case 31;
				case 8:
					num = 16;
					continue;
				case 5:
					num = 125;
					continue;
				case 6:
					(this.m_ᜀ.get_document() as Document).selections.Remove(list);
					num = 86;
					continue;
				case 83:
				case 120:
					num = 38;
					continue;
				case 77:
					if (flag30)
					{
						num = 5;
						continue;
					}
					flag31 = this.m_ᜀ.ᜫ();
					num = 2;
					continue;
				case 59:
					num = 75;
					continue;
				case 44:
					if (flag27)
					{
						num = 59;
						continue;
					}
					flag28 = this.m_ᜀ.ᜭ();
					num = 61;
					continue;
				case 64:
				{
					this.m_ᜀ.ᜬ();
					LitMath.Vector2 firstP = this.m_ᜀ.CanvasToModel(this.m_ᜂ);
					entity3.SetFirstP(firstP);
					this.m_ᜀ._171A(A_0: true);
					num = 68;
					continue;
				}
				case 62:
					flag22 = this.m_ᜈ.ᜃ() == null;
					num = 3;
					continue;
				case 3:
					if (!flag22)
					{
						Database database3 = (this.m_ᜀ.get_document() as Document).database;
						entity3 = database3.GetObject(this.m_ᜈ.ᜀ()) as Entity;
						flag23 = entity3 != null;
						num = 36;
					}
					else
					{
						num = 4;
					}
					continue;
				case 30:
					if (flag16)
					{
						num = 50;
						continue;
					}
					flag10 = this.m_ᜀ._171C();
					num = 82;
					continue;
				case 12:
					if (true)
					{
					}
					num = 103;
					continue;
				case 108:
					if (flag9)
					{
						num = 124;
						continue;
					}
					goto case 9;
				case 67:
				case 87:
					num = 101;
					continue;
				case 74:
					if (flag8)
					{
						num = 79;
						continue;
					}
					goto case 104;
				case 71:
					if (!flag3)
					{
						flag5 = this.m_ᜀ.ᜫ();
						num = 39;
					}
					else
					{
						num = 37;
					}
					continue;
				case 4:
				{
					this.m_ᜄ.ᜀ(this.m_ᜂ);
					Selections a_ = this.m_ᜀ._1739();
					list = this.m_ᜄ.ᜁ(this.m_ᜀ._171B(), a_);
					flag4 = list.Count > 0;
					num = 70;
					continue;
				}
				case 70:
					if (!flag4)
					{
						flag27 = this.m_ᜀ._1718();
						num = 44;
					}
					else
					{
						num = 102;
					}
					continue;
				case 61:
					if (!flag28)
					{
						flag30 = this.m_ᜀ._1736();
						num = 77;
					}
					else
					{
						num = 89;
					}
					continue;
				case 37:
				{
					this.m_ᜀ.ᜬ();
					Database database10 = (this.m_ᜀ.get_document() as Document).database;
					Entity entity10 = database10.GetObject(list[0].objectId) as Entity;
					entity10.color = LitCAD.Colors.Color.FromRGB(byte.MaxValue, 102, 0);
					this.m_ᜀ._1719(entity10);
					num = 69;
					continue;
				}
				case 78:
					flag37 = ᜀ();
					num = 106;
					continue;
				case 106:
					if (flag37)
					{
						num = 41;
						continue;
					}
					(this.m_ᜀ.get_document() as Document).selections.Add(list2);
					num = 83;
					continue;
				case 111:
					if (flag14)
					{
						num = 27;
						continue;
					}
					flag24 = this.m_ᜀ._1736();
					num = 58;
					continue;
				case 60:
					num = ((!flag35) ? 57 : 46);
					continue;
				case 22:
				{
					Database database8 = (this.m_ᜀ.get_document() as Document).database;
					Entity entity8 = database8.GetObject(list3[list3.Count - 1].objectId) as Entity;
					this.m_ᜀ.ᜬ();
					LitMath.Vector2 vector5 = this.m_ᜀ.CanvasToModel(this.m_ᜂ);
					_1757 obj6 = this.m_ᜀ;
					int num2 = obj6._171A();
					obj6._1717(num2 - 1);
					entity8.currentDYINdex = this.m_ᜀ._171A();
					entity8.SetDYP(this.m_ᜀ._171A());
					this.m_ᜀ._171A(A_0: true);
					num = 8;
					continue;
				}
				case 2:
					if (flag31)
					{
						num = 84;
						continue;
					}
					flag6 = this.m_ᜀ._171C();
					num = 63;
					continue;
				case 9:
					num = 115;
					continue;
				case 13:
				case 105:
					num = 43;
					continue;
				case 107:
					this.m_ᜄ.ᜀ(this.m_ᜂ);
					selections = this.m_ᜀ._1739();
					list4 = this.m_ᜄ.ᜁ(this.m_ᜀ._171B(), selections);
					flag34 = list4.Count > 0;
					num = 99;
					continue;
				case 99:
					num = ((!flag34) ? 28 : 88);
					continue;
				case 123:
				{
					Database database7 = (this.m_ᜀ.get_document() as Document).database;
					Entity entity7 = database7.GetObject(list[list.Count - 1].objectId) as Entity;
					this.m_ᜀ.ᜬ();
					LitMath.Vector2 vector4 = this.m_ᜀ.CanvasToModel(this.m_ᜂ);
					_1757 obj5 = this.m_ᜀ;
					int num2 = obj5._171A();
					obj5._1717(num2 + 1);
					entity7.currentDYINdex = this.m_ᜀ._171A();
					entity7.SetDYP(this.m_ᜀ._171A());
					this.m_ᜀ._171A(A_0: true);
					num = 33;
					continue;
				}
				case 47:
					flag33 = this.m_ᜈ.ᜃ() == null;
					num = 73;
					continue;
				case 73:
				{
					if (flag33)
					{
						num = 113;
						continue;
					}
					Database database6 = (this.m_ᜀ.get_document() as Document).database;
					entity6 = database6.GetObject(this.m_ᜈ.ᜀ()) as Entity;
					flag26 = entity6 != null;
					num = 24;
					continue;
				}
				case 14:
					num = 48;
					continue;
				case 92:
				{
					this.m_ᜀ.ᜬ();
					Database database5 = (this.m_ᜀ.get_document() as Document).database;
					Entity entity5 = database5.GetObject(list[0].objectId) as Entity;
					entity5.color = LitCAD.Colors.Color.FromRGB(0, byte.MaxValue, 0);
					this.m_ᜀ._1719(entity5);
					num = 23;
					continue;
				}
				case 7:
				case 16:
					num = 13;
					continue;
				case 85:
					if (flag21)
					{
						num = 47;
						continue;
					}
					goto case 13;
				case 15:
					if (!flag29)
					{
						flag16 = this.m_ᜀ._1737();
						num = 30;
					}
					else
					{
						num = 26;
					}
					continue;
				case 126:
					if (!flag18)
					{
						flag29 = this.m_ᜀ._1733();
						num = 15;
					}
					else
					{
						num = 55;
					}
					continue;
				case 26:
					num = 121;
					continue;
				case 31:
					num = 45;
					continue;
				case 28:
				case 95:
					num = 66;
					continue;
				case 50:
					num = 72;
					continue;
				case 55:
					num = 97;
					continue;
				case 24:
					if (flag26)
					{
						num = 11;
						continue;
					}
					goto case 91;
				case 113:
				{
					this.m_ᜄ.ᜀ(this.m_ᜂ);
					Selections a_3 = this.m_ᜀ._1739();
					list3 = this.m_ᜄ.ᜁ(this.m_ᜀ._171B(), a_3);
					flag25 = list3.Count > 0;
					num = 0;
					continue;
				}
				case 0:
					if (flag25)
					{
						num = 22;
						continue;
					}
					goto case 8;
				case 112:
				{
					this.m_ᜀ.ᜬ();
					Database database4 = (this.m_ᜀ.get_document() as Document).database;
					Entity entity4 = database4.GetObject(list[0].objectId) as Entity;
					entity4.color = LitCAD.Colors.Color.FromRGB(0, byte.MaxValue, byte.MaxValue);
					this.m_ᜀ._1719(entity4);
					num = 32;
					continue;
				}
				case 58:
					if (flag24)
					{
						num = 92;
						continue;
					}
					flag2 = this.m_ᜀ._1733();
					num = 100;
					continue;
				case 54:
					if (!flag7)
					{
						flag21 = A_0.Button == MouseButtons.Right;
						num = 85;
					}
					else
					{
						num = 62;
					}
					continue;
				case 89:
					num = 42;
					continue;
				case 96:
					if (!flag17)
					{
						flag18 = this.m_ᜀ._1736();
						num = 126;
					}
					else
					{
						num = 114;
					}
					continue;
				case 124:
					this.m_ᜄ.ᜀ(this.m_ᜂ);
					list2 = this.m_ᜄ.ᜀ(this.m_ᜀ._171B());
					flag15 = list2.Count > 0;
					num = 56;
					continue;
				case 56:
					if (!flag15)
					{
						this.m_ᜅ = new ᝎ(this.m_ᜀ);
						ᝎ ᝎ3 = this.m_ᜅ;
						LitMath.Vector2 a_2;
						this.m_ᜅ.ᜀ(a_2 = this.m_ᜂ);
						ᝎ3.ᜁ(a_2);
						num = 35;
					}
					else
					{
						num = 78;
					}
					continue;
				case 91:
					num = 7;
					continue;
				case 98:
					num = 91;
					continue;
				case 93:
				{
					this.m_ᜀ.ᜬ();
					LitMath.Vector2 vector3 = this.m_ᜀ.CanvasToModel(this.m_ᜂ);
					_1757 obj4 = this.m_ᜀ;
					int num2 = obj4._171A();
					obj4._1717(num2 + 1);
					entity3.currentDYINdex = this.m_ᜀ._171A();
					entity3.SetDYP(this.m_ᜀ._171A());
					this.m_ᜀ._171A(A_0: true);
					num = 17;
					continue;
				}
				case 102:
					flag13 = this.m_ᜀ._1718();
					num = 49;
					continue;
				case 49:
					if (!flag13)
					{
						flag14 = this.m_ᜀ.ᜭ();
						num = 111;
					}
					else
					{
						num = 112;
					}
					continue;
				case 27:
				{
					this.m_ᜀ.ᜬ();
					Database database2 = (this.m_ᜀ.get_document() as Document).database;
					Entity entity2 = database2.GetObject(list[0].objectId) as Entity;
					entity2.color = LitCAD.Colors.Color.FromRGB(0, 0, byte.MaxValue);
					this.m_ᜀ._1719(entity2);
					num = 109;
					continue;
				}
				case 1:
				{
					this.m_ᜀ.ᜬ();
					LitMath.Vector2 vector2 = this.m_ᜀ.CanvasToModel(this.m_ᜂ);
					_1757 obj3 = this.m_ᜀ;
					int num2 = obj3._171A();
					obj3._1717(num2 - 1);
					flag12 = this.m_ᜀ._171A() >= 0;
					num = 40;
					continue;
				}
				case 40:
					if (flag12)
					{
						num = 81;
						continue;
					}
					goto case 116;
				case 80:
					num = (flag11 ? 93 : 52);
					continue;
				case 82:
					if (!flag10)
					{
						flag11 = this.m_ᜀ.ᜫ();
						num = 80;
					}
					else
					{
						num = 64;
					}
					continue;
				case 63:
					if (!flag6)
					{
						this.m_ᜅ = new ᝎ(this.m_ᜀ);
						ᝎ ᝎ2 = this.m_ᜅ;
						LitMath.Vector2 a_2;
						this.m_ᜅ.ᜀ(a_2 = this.m_ᜂ);
						ᝎ2.ᜁ(a_2);
						this.m_ᜀ._1739().Clear();
						num = 67;
					}
					else
					{
						num = 12;
					}
					continue;
				case 35:
				case 38:
					num = 9;
					continue;
				case 84:
					num = 51;
					continue;
				case 122:
					num = 76;
					continue;
				case 66:
					num = 104;
					continue;
				case 100:
					if (!flag2)
					{
						flag3 = this.m_ᜀ._1737();
						num = 71;
					}
					else
					{
						num = 110;
					}
					continue;
				case 18:
				case 20:
				case 42:
				case 43:
				case 48:
				case 51:
				case 65:
				case 72:
				case 75:
				case 76:
				case 97:
				case 103:
				case 115:
				case 121:
				case 125:
					result = obj;
					num = 21;
					continue;
				case 11:
					flag = this.m_ᜀ.ᜫ();
					num = 94;
					continue;
				case 94:
					if (flag)
					{
						num = 1;
						continue;
					}
					goto case 98;
				case 21:
					return result;
				}
				break;
			}
		}
	}

	internal void ᜃ(MouseEventArgs A_0)
	{
		switch (0)
		{
		}
		List<Selection> list = default;
		bool flag4 = default;
		bool flag3 = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = A_0.Button == MouseButtons.Left;
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (flag)
					{
						num = 3;
						continue;
					}
					return;
				case 4:
				case 12:
					num = 8;
					continue;
				case 8:
					if (1 == 0)
					{
					}
					goto IL_0140;
				case 0:
					list = this.m_ᜅ.ᜀ(this.m_ᜀ._171B());
					flag4 = list.Count > 0;
					num = 2;
					continue;
				case 2:
					if (flag4)
					{
						num = 7;
						continue;
					}
					goto IL_0140;
				case 9:
					this.m_ᜅ = null;
					num = 1;
					continue;
				case 1:
					return;
				case 3:
					flag3 = this.m_ᜅ != null;
					num = 6;
					continue;
				case 6:
					if (flag3)
					{
						num = 0;
						continue;
					}
					goto case 9;
				case 10:
					(this.m_ᜀ.get_document() as Document).selections.Remove(list);
					num = 4;
					continue;
				case 7:
					flag2 = ᜀ();
					num = 11;
					continue;
				case 11:
					{
						if (!flag2)
						{
							(this.m_ᜀ.get_document() as Document).selections.Add(list);
							num = 12;
						}
						else
						{
							num = 10;
						}
						continue;
					}
					IL_0140:
					num = 9;
					continue;
				}
				break;
			}
		}
	}

	internal void ᜁ(MouseEventArgs A_0)
	{
		switch (0)
		{
		}
		bool flag16 = default;
		bool flag = default;
		bool flag17 = default;
		bool flag14 = default;
		bool flag18 = default;
		bool flag19 = default;
		Selections selections = default;
		List<Selection> list = default;
		bool flag11 = default;
		bool flag9 = default;
		bool flag12 = default;
		bool flag8 = default;
		bool flag4 = default;
		bool flag5 = default;
		bool flag2 = default;
		bool flag13 = default;
		bool flag3 = default;
		bool flag7 = default;
		bool flag15 = default;
		bool flag10 = default;
		bool flag6 = default;
		while (true)
		{
			this.m_ᜂ.x = A_0.X;
			this.m_ᜂ.y = A_0.Y;
			_1752 obj = null;
			ᜀ ᜀ2 = this.m_ᜁ;
			ᜀ ᜀ3 = ᜀ2;
			int num = 35;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 35:
					switch (ᜀ3)
					{
					default:
						num = 56;
						break;
					case _171E.ᜀ.ᜀ:
						flag16 = A_0.Button == MouseButtons.Left;
						num = 61;
						break;
					case _171E.ᜀ.ᜂ:
						this.m_ᜃ = this.m_ᜇ.ᜀ(this.m_ᜂ);
						num = 50;
						break;
					case _171E.ᜀ.ᜁ:
						flag = this.m_ᜅ != null;
						num = 43;
						break;
					case _171E.ᜀ.ᜃ:
						num = 21;
						break;
					}
					continue;
				case 16:
					if (flag17)
					{
						num = 57;
						continue;
					}
					flag14 = this.m_ᜀ._1737();
					num = 69;
					continue;
				case 53:
					num = 20;
					continue;
				case 38:
					num = 22;
					continue;
				case 15:
					if (flag18)
					{
						num = 47;
						continue;
					}
					flag19 = this.m_ᜀ._1733();
					num = 40;
					continue;
				case 52:
					num = 6;
					continue;
				case 5:
					num = 19;
					continue;
				case 19:
					num2 = ((selections.Count > 0) ? 1 : 0);
					goto IL_02a5;
				case 28:
					num = ((list.Count <= 0) ? 29 : 5);
					continue;
				case 0:
					if (flag11)
					{
						num = 33;
						continue;
					}
					goto case 25;
				case 70:
					if (!flag9)
					{
						flag17 = this.m_ᜀ._1733();
						num = 16;
					}
					else
					{
						num = 52;
					}
					continue;
				case 2:
					this.m_ᜅ.ᜀ(this.m_ᜂ);
					this.m_ᜀ._171A(false);
					num = 7;
					continue;
				case 33:
				{
					this.m_ᜀ.ᜬ();
					ᝅ ᝅ2 = new ᝅ();
					obj = ᝅ2;
					this.m_ᜀ.OnCommand(obj);
					num = 25;
					continue;
				}
				case 60:
					num = 45;
					continue;
				case 69:
					if (flag14)
					{
						num = 30;
						continue;
					}
					flag12 = this.m_ᜀ.ᜫ();
					num = 34;
					continue;
				case 41:
					this.m_ᜅ.ᜀ(this.m_ᜂ);
					this.m_ᜀ._171A(false);
					num = 27;
					continue;
				case 14:
					if (!flag8)
					{
						flag9 = this.m_ᜀ._1736();
						num = 70;
					}
					else
					{
						num = 38;
					}
					continue;
				case 47:
					num = 13;
					continue;
				case 26:
					this.m_ᜄ.ᜀ(this.m_ᜂ);
					selections = this.m_ᜀ._1739();
					list = this.m_ᜄ.ᜀ(this.m_ᜀ._171B(), selections);
					flag4 = this.m_ᜀ._1718();
					num = 8;
					continue;
				case 8:
					if (flag4)
					{
						num = 65;
						continue;
					}
					flag5 = this.m_ᜀ.ᜭ();
					num = 18;
					continue;
				case 18:
					if (!flag5)
					{
						flag18 = this.m_ᜀ._1736();
						num = 15;
					}
					else
					{
						num = 32;
					}
					continue;
				case 56:
					num = 4;
					continue;
				case 40:
					if (flag19)
					{
						num = 44;
						continue;
					}
					flag2 = this.m_ᜀ._1737();
					num = 31;
					continue;
				case 29:
					num2 = 0;
					goto IL_02a5;
				case 11:
					num = 58;
					continue;
				case 12:
					if (!flag13)
					{
						this.m_ᜀ.ᜬ();
						ᝅ ᝅ3 = new ᝅ();
						obj = ᝅ3;
						this.m_ᜀ.OnCommand(obj);
						num = 54;
					}
					else
					{
						num = 11;
					}
					continue;
				case 23:
					num = 1;
					continue;
				case 9:
					if (flag3)
					{
						num = 53;
						continue;
					}
					flag7 = this.m_ᜀ._171C();
					num = 67;
					continue;
				case 57:
					num = 51;
					continue;
				case 61:
					if (flag16)
					{
						num = 3;
						continue;
					}
					goto case 10;
				case 3:
					if (true)
					{
					}
					flag15 = this.m_ᜈ.ᜃ() == null;
					num = 62;
					continue;
				case 62:
					if (flag15)
					{
						num = 26;
						continue;
					}
					flag10 = this.m_ᜀ._1718();
					num = 64;
					continue;
				case 34:
					if (!flag12)
					{
						flag13 = this.m_ᜀ._171C();
						num = 12;
					}
					else
					{
						num = 23;
					}
					continue;
				case 64:
					if (!flag10)
					{
						flag8 = this.m_ᜀ.ᜭ();
						num = 14;
					}
					else
					{
						num = 48;
					}
					continue;
				case 25:
					num = 63;
					continue;
				case 67:
					num = (flag7 ? 60 : 28);
					continue;
				case 30:
					num = 68;
					continue;
				case 44:
					num = 37;
					continue;
				case 27:
				case 59:
					num = 42;
					continue;
				case 10:
					flag6 = this.m_ᜅ != null;
					num = 55;
					continue;
				case 55:
					if (!flag6)
					{
						this.m_ᜃ = this.m_ᜈ.ᜀ(this.m_ᜂ);
						num = 59;
					}
					else
					{
						num = 41;
					}
					continue;
				case 31:
					if (!flag2)
					{
						flag3 = this.m_ᜀ.ᜫ();
						num = 9;
					}
					else
					{
						num = 24;
					}
					continue;
				case 7:
					num = 17;
					continue;
				case 43:
					if (flag)
					{
						num = 2;
						continue;
					}
					goto case 7;
				case 48:
					num = 36;
					continue;
				case 32:
					num = 46;
					continue;
				case 24:
					num = 66;
					continue;
				case 4:
					num = 49;
					continue;
				case 54:
				case 63:
					num = 10;
					continue;
				case 65:
					num = 39;
					continue;
				case 1:
				case 6:
				case 13:
				case 17:
				case 20:
				case 21:
				case 22:
				case 36:
				case 37:
				case 39:
				case 42:
				case 45:
				case 46:
				case 49:
				case 50:
				case 51:
				case 58:
				case 66:
				case 68:
					{
						this.m_ᜀ._171A(false);
						return;
					}
					IL_02a5:
					flag11 = (byte)num2 != 0;
					num = 0;
					continue;
				}
				break;
			}
		}
	}

	internal void ᜀ(MouseEventArgs A_0)
	{
		switch (0)
		{
		}
		bool flag3 = default;
		bool flag4 = default;
		List<Selection>.Enumerator enumerator = default;
		List<Selection> list = default;
		DBObject dBObject = default;
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			ᜀ ᜀ2 = ᜉ();
			ᜀ ᜀ3 = ᜀ2;
			int num = 13;
			while (true)
			{
				switch (num)
				{
				case 13:
					if (ᜀ3 != _171E.ᜀ.ᜀ)
					{
						num = 10;
						continue;
					}
					flag3 = A_0.Button == MouseButtons.Left;
					num = 11;
					continue;
				case 6:
					num = 4;
					continue;
				case 4:
					if (1 == 0)
					{
					}
					goto IL_014d;
				case 9:
					flag4 = this.m_ᜈ.ᜃ() == null;
					num = 7;
					continue;
				case 7:
					if (flag4)
					{
						num = 12;
						continue;
					}
					goto IL_014d;
				case 1:
					num = 8;
					continue;
				case 8:
					return;
				case 11:
					if (flag3)
					{
						num = 9;
						continue;
					}
					goto case 1;
				case 14:
					num = 2;
					continue;
				case 2:
					return;
				case 5:
					enumerator = list.GetEnumerator();
					num = 3;
					continue;
				case 10:
					num = 14;
					continue;
				case 3:
					try
					{
						num = 7;
						while (true)
						{
							int num2;
							switch (num)
							{
							case 0:
								num = ((dBObject == null) ? 8 : 9);
								continue;
							case 8:
								num2 = 0;
								goto IL_0212;
							case 9:
								num = 3;
								continue;
							case 3:
								num2 = ((dBObject is Text) ? 1 : 0);
								goto IL_0212;
							case 10:
								if (flag2)
								{
									num = 1;
									continue;
								}
								goto case 4;
							default:
								num = 6;
								continue;
							case 6:
								if (enumerator.MoveNext())
								{
									Selection current = enumerator.Current;
									dBObject = (this.m_ᜀ.get_document() as Document).database.GetObject(current.objectId);
									num = 0;
								}
								else
								{
									num = 5;
								}
								continue;
							case 4:
								num = 11;
								continue;
							case 1:
								(this.m_ᜀ.get_document() as Document).selections.Clear();
								num = 4;
								continue;
							case 5:
								num = 2;
								continue;
							case 2:
								break;
								IL_0212:
								flag2 = (byte)num2 != 0;
								num = 10;
								continue;
							}
							break;
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
					num = 6;
					continue;
				case 12:
					this.m_ᜄ.ᜀ(this.m_ᜂ);
					list = this.m_ᜄ.ᜀ(this.m_ᜀ._171B());
					flag = list.Count > 0;
					num = 0;
					continue;
				case 0:
					{
						if (flag)
						{
							num = 5;
							continue;
						}
						goto case 6;
					}
					IL_014d:
					num = 1;
					continue;
				}
				break;
			}
		}
	}

	internal bool ᜀ(KeyEventArgs A_0)
	{
		return false;
	}

	internal bool ᜁ(KeyEventArgs A_0)
	{
		return false;
	}

	internal void ᜀ(Graphics A_0)
	{
		switch (0)
		{
		}
		ᜀ ᜀ2 = default;
		bool flag3 = default;
		bool flag2 = default;
		bool flag4 = default;
		while (true)
		{
			bool flag = this.m_ᜉ;
			int num = 16;
			while (true)
			{
				switch (num)
				{
				case 16:
					if (flag)
					{
						num = 11;
						continue;
					}
					goto case 19;
				case 1:
				case 14:
					num = 6;
					continue;
				case 6:
					return;
				case 19:
				{
					ᜀ ᜀ3 = this.m_ᜁ;
					ᜀ2 = ᜀ3;
					num = 2;
					continue;
				}
				case 2:
					switch (ᜀ2)
					{
					default:
						num = 10;
						break;
					case _171E.ᜀ.ᜂ:
					{
						LitMath.Vector2 vector = this.m_ᜀ.ModelToCanvas(this.m_ᜃ);
						A_0.DrawImage(ᜊ, (float)(vector.x - (double)(ᜊ.Width / 2)), (float)(vector.y - (double)(ᜊ.Height / 2)));
						this.m_ᜀ.ᜮ().ᜄ(A_0);
						this.m_ᜇ.ᜀ(this.m_ᜀ.ᜮ());
						num = 21;
						break;
					}
					case _171E.ᜀ.ᜃ:
						num = 5;
						break;
					case _171E.ᜀ.ᜀ:
						flag3 = this.m_ᜅ != null;
						num = 7;
						break;
					case _171E.ᜀ.ᜁ:
						flag2 = this.m_ᜅ != null;
						num = 8;
						break;
					}
					continue;
				case 21:
					return;
				case 12:
					this.m_ᜅ.ᜀ(A_0);
					num = 13;
					continue;
				case 0:
					num = 4;
					continue;
				case 4:
					return;
				case 9:
					num = 19;
					continue;
				case 5:
					return;
				case 13:
				case 20:
					num = 15;
					continue;
				case 15:
					return;
				case 7:
					if (!flag3)
					{
						LitMath.Vector2 vector2 = this.m_ᜀ.ModelToCanvas(this.m_ᜃ);
						A_0.DrawImage(ᜊ, (float)(vector2.x - (double)(ᜊ.Width / 2)), (float)(vector2.y - (double)(ᜊ.Height / 2)));
						num = 14;
					}
					else
					{
						num = 17;
					}
					continue;
				case 11:
					flag4 = this.m_ᜀ._171C();
					num = 3;
					continue;
				case 3:
					if (flag4)
					{
						num = 18;
						continue;
					}
					goto case 9;
				case 18:
					if (true)
					{
					}
					this.m_ᜈ.ᜀ(A_0);
					num = 9;
					continue;
				case 10:
					num = 0;
					continue;
				case 17:
					this.m_ᜅ.ᜀ(A_0);
					num = 1;
					continue;
				case 8:
					if (!flag2)
					{
						A_0.DrawImage(ᜊ, (float)(this.m_ᜂ.x - (double)(ᜊ.Width / 2)), (float)(this.m_ᜂ.y - (double)(ᜊ.Height / 2)));
						num = 20;
					}
					else
					{
						num = 12;
					}
					continue;
				}
				break;
			}
		}
	}

	internal void ᜂ()
	{
		if (true)
		{
		}
		while (true)
		{
			bool flag = this.m_ᜉ;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					this.m_ᜈ.ᜂ();
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	internal void ᜇ()
	{
		while (true)
		{
			this.m_ᜈ.ᜄ();
			bool flag = this.m_ᜉ;
			if (true)
			{
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					this.m_ᜈ.ᜂ();
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	[SpecialName]
	private bool ᜀ()
	{
		return (Control.ModifierKeys & Keys.Shift) == Keys.Shift;
	}
}
internal class _1716
{
	public static string ᜀ;

	public static string ᜁ;

	public static string ᜂ;

	public static string ᜃ;

	public static string ᜄ;

	public static string ᜅ;

	public static string ᜆ;

	public static string ᜇ;

	public static string ᜈ;

	public static string ᜉ;

	public static string ᜊ;

	public static string ᜋ;

	public static string ᜌ;

	public static string ᜍ;

	public static string ᜎ;

	public static string ᜏ;

	public static string ᜐ;

	public static string ᜑ;

	public static string _1712;

	public static string _1713;

	public static string _1714;

	public static string _1715;

	static _1716()
	{
		int a_ = 14;
		if (true)
		{
		}
		ᜀ = Selections.b("ᱯ\u1b71\u1a73፵", a_);
		ᜁ = Selections.b("\u086fṱᵳᡵᵷ", a_);
		ᜂ = Selections.b("ɯ፱൳", a_);
		ᜃ = Selections.b("oᵱᡳ\u0f75ᑷ፹ቻ᭽", a_);
		ᜄ = Selections.b("oᵱᡳ\u0f75ίᕹቻ", a_);
		ᜅ = Selections.b("ɯ\u1771\u1773ɵ\u1977ᑹ᭻ች\ue57f", a_);
		ᜆ = Selections.b("፯\u1b71ٳᕵᑷό", a_);
		ᜇ = Selections.b("ᅯq\u1773", a_);
		ᜈ = Selections.b("፯ࡱᥳή\u0a77ࡹ፻౽", a_);
		ᜉ = Selections.b("ᑯqᕳŵ❷\u1779፻ࡽ\ue57f", a_);
		ᜊ = Selections.b("ᑯqᕳŵ❷ṹ\u0f7b", a_);
		ᜋ = Selections.b("ᑯqᕳŵ❷ၹᑻ", a_);
		ᜌ = Selections.b("ᑯqᕳŵ❷\u0b79\u187bᱽ\uea7f", a_);
		ᜍ = Selections.b("ᑯqᕳŵ❷ॹ౻\u137d\ue97f\uf081\uf683\ue985慎", a_);
		ᜎ = Selections.b("ᑯqᕳŵ❷ॹѻᱽ\uea7f", a_);
		ᜏ = Selections.b("ɯ\u1771\u1073\u1975", a_);
		ᜐ = Selections.b("կᱱ\u1073\u1975", a_);
		ᜑ = Selections.b("ᑯ\u1771ᡳ፵౷ό", a_);
		_1712 = Selections.b("፯ᵱѳ\u0f75", a_);
		_1713 = Selections.b("ᵯ\u1b71ٳѵ\u1777ࡹ", a_);
		_1714 = Selections.b("Ὧᑱታյᵷ\u0e79", a_);
		_1715 = Selections.b("ᵯᵱɳ፵", a_);
	}
}
internal abstract class _1752 : ICommand
{
	public class ᜀ
	{
		public ᜁ ᜀ = _1752.ᜁ.ᜀ;

		public object ᜁ = null;

		[SpecialName]
		public static ᜀ ᜃ()
		{
			if (true)
			{
			}
			ᜀ ᜀ2 = new ᜀ();
			ᜀ2.ᜀ = _1752.ᜁ.ᜂ;
			return ᜀ2;
		}

		[SpecialName]
		public static ᜀ ᜂ()
		{
			if (true)
			{
			}
			ᜀ ᜀ2 = new ᜀ();
			ᜀ2.ᜀ = _1752.ᜁ.ᜁ;
			return ᜀ2;
		}
	}

	public enum ᜁ
	{
		ᜀ,
		ᜁ,
		ᜂ
	}

	protected ᝂ ᜀ = null;

	protected _171E.ᜀ ᜁ;

	protected bool ᜂ;

	[SpecialName]
	internal ᝂ ᜈ()
	{
		return this.ᜀ;
	}

	[SpecialName]
	internal void ᜀ(ᝂ A_0)
	{
		this.ᜀ = A_0;
	}

	[SpecialName]
	internal _1757 ᜉ()
	{
		return this.ᜀ.ᜊ();
	}

	[SpecialName]
	internal Document ᜇ()
	{
		return this.ᜀ.ᜊ().get_document() as Document;
	}

	[SpecialName]
	internal Database ᜋ()
	{
		try
		{
			object obj = _341060250._52341595(this, MethodBase.GetCurrentMethod(), _160452272: true)?.Invoke(this, new object[1] { this });
			_341060250._52341595(null, MethodBase.GetCurrentMethod(), _160452272: false);
			return (Database)obj;
		}
		catch (Exception ex)
		{
			Exception innerException = ex.InnerException;
			if (innerException == null)
			{
				throw;
			}
			throw innerException;
		}
	}

	[SpecialName]
	internal _171E ᜊ()
	{
		return this.ᜀ.ᜊ()._1738();
	}

	[SpecialName]
	internal ᜋ ᜆ()
	{
		return this.ᜀ.ᜊ()._1734();
	}

	public virtual void ᜃ()
	{
		if (true)
		{
		}
		this.ᜁ = ᜊ().ᜉ();
		ᜂ = ᜊ().ᜈ();
		ᜊ().ᜀ(A_0: false);
	}

	public virtual void ᜑ()
	{
		try
		{
			_341060250._52341595(this, MethodBase.GetCurrentMethod(), _160452272: true)?.Invoke(this, new object[1] { this });
			_341060250._52341595(null, MethodBase.GetCurrentMethod(), _160452272: false);
		}
		catch (Exception ex)
		{
			Exception innerException = ex.InnerException;
			if (innerException == null)
			{
				throw;
			}
			throw innerException;
		}
	}

	public virtual void ᜍ()
	{
		ᜅ();
	}

	public virtual void ᜎ()
	{
		try
		{
			_341060250._52341595(this, MethodBase.GetCurrentMethod(), _160452272: true)?.Invoke(this, new object[1] { this });
			_341060250._52341595(null, MethodBase.GetCurrentMethod(), _160452272: false);
		}
		catch (Exception ex)
		{
			Exception innerException = ex.InnerException;
			if (innerException == null)
			{
				throw;
			}
			throw innerException;
		}
	}

	public virtual void ᜏ()
	{
		ᜄ();
		ᜑ();
	}

	public virtual void ᜐ()
	{
		try
		{
			_341060250._52341595(this, MethodBase.GetCurrentMethod(), _160452272: true)?.Invoke(this, new object[1] { this });
			_341060250._52341595(null, MethodBase.GetCurrentMethod(), _160452272: false);
		}
		catch (Exception ex)
		{
			Exception innerException = ex.InnerException;
			if (innerException == null)
			{
				throw;
			}
			throw innerException;
		}
	}

	protected virtual void ᜄ()
	{
	}

	protected virtual void ᜅ()
	{
	}

	public virtual ᜀ ᜆ(MouseEventArgs A_0)
	{
		return _1752.ᜀ.ᜃ();
	}

	public virtual ᜀ ᜇ(MouseEventArgs A_0)
	{
		return _1752.ᜀ.ᜃ();
	}

	public virtual ᜀ ᜈ(MouseEventArgs A_0)
	{
		return _1752.ᜀ.ᜃ();
	}

	public virtual ᜀ ᜀ(MouseEventArgs A_0)
	{
		return _1752.ᜀ.ᜃ();
	}

	public virtual ᜀ ᜉ(KeyEventArgs A_0)
	{
		return _1752.ᜀ.ᜃ();
	}

	public virtual ᜀ ᜊ(KeyEventArgs A_0)
	{
		return _1752.ᜀ.ᜃ();
	}

	public virtual void ᜋ(Graphics A_0)
	{
		try
		{
			_341060250._52341595(this, MethodBase.GetCurrentMethod(), _160452272: true)?.Invoke(this, new object[2] { this, A_0 });
			_341060250._52341595(null, MethodBase.GetCurrentMethod(), _160452272: false);
		}
		catch (Exception ex)
		{
			Exception innerException = ex.InnerException;
			if (innerException == null)
			{
				throw;
			}
			throw innerException;
		}
	}
}
internal class _1713 : _1752
{
	private new Text m_ᜀ = null;

	private new Text ᜁ = null;

	private new Text ᜂ = null;

	[SpecialName]
	internal new void ᜀ(Text A_0)
	{
		if (true)
		{
		}
		this.m_ᜀ = A_0;
		ᜁ = this.m_ᜀ.Clone() as Text;
		ᜂ = this.m_ᜀ.Clone() as Text;
	}

	public override void ᜃ()
	{
		if (true)
		{
		}
		base.ᜃ();
		base.ᜀ.ᜊ()._1739().Clear();
		ᜊ().ᜀ(A_0: false);
	}

	public override void ᜑ()
	{
		if (true)
		{
		}
		base.ᜀ.ᜊ()._1739().Clear();
		base.ᜑ();
	}

	protected override void ᜄ()
	{
		if (true)
		{
		}
		this.m_ᜀ.text = ᜂ.text;
		this.m_ᜀ.font = ᜂ.font;
		this.m_ᜀ.height = ᜂ.height;
		this.m_ᜀ.alignment = ᜂ.alignment;
	}

	protected override void ᜅ()
	{
		if (true)
		{
		}
		this.m_ᜀ.text = ᜁ.text;
		this.m_ᜀ.font = ᜁ.font;
		this.m_ᜀ.height = ᜁ.height;
		this.m_ᜀ.alignment = ᜁ.alignment;
	}
}
internal class _1754 : ᜟ
{
	private new class ᜁ
	{
		public List<Entity> ᜀ = new List<Entity>();
	}

	private new enum ᜀ
	{
		ᜀ = 1,
		ᜁ,
		ᜂ
	}

	private new List<Entity> m_ᜀ = new List<Entity>();

	private new List<Entity> m_ᜁ = new List<Entity>();

	private new LitMath.Vector2 m_ᜂ = default;

	private new double m_ᜆ = 0.0;

	private new double m_ᜇ = 0.0;

	private new double m_ᜈ = 0.0;

	private new double m_ᜉ = 0.0;

	private new double m_ᜊ = 1.0;

	private new double m_ᜋ = 1.0;

	private List<ᜁ> ᜌ = new List<ᜁ>();

	private ᜀ _1712 = _1754.ᜀ.ᜀ;

	private Line2 _1713 = default;

	public new void ᜀ(double A_0, double A_1)
	{
		this.m_ᜊ = A_0;
		this.m_ᜋ = A_1;
	}

	private new void ᜂ()
	{
		switch (0)
		{
		}
		if (true)
		{
		}
		Document document = ((_1752)this).ᜀ.ᜊ().get_document() as Document;
		int value = 0;
		IEnumerator<Selection> enumerator = ((_1752)this).ᜀ.ᜊ()._1739().GetEnumerator();
		try
		{
			int num = 20;
			DBObject dBObject = default;
			Entity entity = default;
			bool flag2 = default;
			bool flag3 = default;
			bool flag6 = default;
			bool flag4 = default;
			bool flag5 = default;
			bool flag = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 12:
					num2 = 0;
					goto IL_0276;
				case 19:
					num = 0;
					continue;
				case 22:
					num = 21;
					continue;
				case 21:
					num2 = ((dBObject is Entity) ? 1 : 0);
					goto IL_0276;
				case 17:
					entity = dBObject as Entity;
					flag2 = (double)Math.Abs(value) < 0.1;
					num = 8;
					continue;
				case 8:
					if (flag2)
					{
						num = 11;
						continue;
					}
					flag3 = this.m_ᜆ > entity.bounding.left;
					num = 14;
					continue;
				case 3:
					this.m_ᜈ = entity.bounding.top;
					num = 16;
					continue;
				case 11:
					this.m_ᜆ = entity.bounding.left;
					this.m_ᜇ = entity.bounding.right;
					this.m_ᜈ = entity.bounding.top;
					this.m_ᜉ = entity.bounding.bottom;
					value = 1;
					num = 18;
					continue;
				case 0:
				case 18:
					this.m_ᜀ.Add(entity);
					num = 7;
					continue;
				case 5:
					this.m_ᜉ = entity.bounding.bottom;
					num = 19;
					continue;
				case 7:
					num = 26;
					continue;
				case 16:
					flag6 = this.m_ᜉ > entity.bounding.bottom;
					num = 9;
					continue;
				case 9:
					if (flag6)
					{
						num = 5;
						continue;
					}
					goto case 19;
				case 15:
					if (flag4)
					{
						num = 17;
						continue;
					}
					goto case 7;
				case 23:
					this.m_ᜇ = entity.bounding.right;
					num = 1;
					continue;
				case 14:
					if (flag3)
					{
						num = 13;
						continue;
					}
					goto case 10;
				case 10:
					flag5 = this.m_ᜇ < entity.bounding.right;
					num = 2;
					continue;
				case 2:
					if (flag5)
					{
						num = 23;
						continue;
					}
					goto case 1;
				case 24:
					num = ((dBObject != null) ? 22 : 12);
					continue;
				default:
					num = 6;
					continue;
				case 6:
					if (enumerator.MoveNext())
					{
						Selection current = enumerator.Current;
						dBObject = document.database.GetObject(current.objectId);
						num = 24;
					}
					else
					{
						num = 25;
					}
					continue;
				case 1:
					flag = this.m_ᜈ < entity.bounding.top;
					num = 4;
					continue;
				case 4:
					if (flag)
					{
						num = 3;
						continue;
					}
					goto case 16;
				case 13:
					this.m_ᜆ = entity.bounding.left;
					num = 10;
					continue;
				case 25:
					num = 27;
					continue;
				case 27:
					break;
					IL_0276:
					flag4 = (byte)num2 != 0;
					num = 15;
					continue;
				}
				break;
			}
		}
		finally
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (enumerator != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					enumerator.Dispose();
					num = 0;
					continue;
				case 0:
					break;
				}
				break;
			}
		}
		this.m_ᜂ.x = (this.m_ᜆ + this.m_ᜇ) / 2.0;
		this.m_ᜂ.y = (this.m_ᜈ + this.m_ᜉ) / 2.0;
	}

	private new void ᜁ()
	{
		switch (0)
		{
		}
		if (true)
		{
		}
		ᜁ ᜁ2 = new ᜁ();
		using (List<Entity>.Enumerator enumerator = this.m_ᜀ.GetEnumerator())
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				default:
					num = 1;
					continue;
				case 1:
					if (enumerator.MoveNext())
					{
						Entity current = enumerator.Current;
						Entity item = current.Clone() as Entity;
						ᜁ2.ᜀ.Add(item);
						num = 0;
					}
					else
					{
						num = 4;
					}
					continue;
				case 4:
					num = 2;
					continue;
				case 2:
					break;
				}
				break;
			}
		}
		ᜌ.Add(ᜁ2);
	}

	[SpecialName]
	private new LitMath.Vector2 ᜀ()
	{
		LitMath.Vector2 result = _1713.endPoint - _1713.startPoint;
		if (true)
		{
		}
		return result;
	}

	public override void ᜃ()
	{
		while (true)
		{
			base.ᜃ();
			bool flag = ᜉ()._1739().Count > 0;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flag)
					{
						num = 0;
						continue;
					}
					ᜊ().ᜀ(_171E.ᜀ.ᜁ);
					num = 3;
					continue;
				case 3:
					return;
				case 0:
					ᜂ();
					((_1752)this).ᜀ.ᜇ();
					if (true)
					{
					}
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	protected override void ᜄ()
	{
		List<Entity>.Enumerator enumerator = this.m_ᜀ.GetEnumerator();
		try
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = 4;
					break;
				case 4:
					if (enumerator.MoveNext())
					{
						Entity current = enumerator.Current;
						current.Scale(this.m_ᜊ, this.m_ᜋ, this.m_ᜂ);
						num = 0;
					}
					else
					{
						num = 2;
					}
					break;
				case 2:
					num = 3;
					break;
				case 3:
					return;
				}
			}
		}
		finally
		{
			if (true)
			{
			}
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	protected override void ᜅ()
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			using List<ᜁ>.Enumerator enumerator = ᜌ.GetEnumerator();
			int num = 5;
			List<Entity>.Enumerator enumerator2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					try
					{
						num = 4;
						while (true)
						{
							switch (num)
							{
							default:
								num = 0;
								continue;
							case 0:
							{
								if (!enumerator2.MoveNext())
								{
									num = 3;
									continue;
								}
								Entity current2 = enumerator2.Current;
								current2.Erase();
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
					finally
					{
						((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
					}
					num = 1;
					break;
				default:
					num = 4;
					break;
				case 4:
				{
					if (!enumerator.MoveNext())
					{
						num = 3;
						break;
					}
					ᜁ current = enumerator.Current;
					enumerator2 = current.ᜀ.GetEnumerator();
					num = 0;
					break;
				}
				case 3:
					num = 2;
					break;
				case 2:
					return;
				}
			}
		}
		}
	}

	public override _1752.ᜀ ᜆ(MouseEventArgs A_0)
	{
		return _1752.ᜀ.ᜂ();
	}

	public override _1752.ᜀ ᜇ(MouseEventArgs A_0)
	{
		bool flag2 = default;
		_1752.ᜀ result = default;
		while (true)
		{
			bool flag = A_0.Button == MouseButtons.Right;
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
					goto case 1;
				case 4:
				case 5:
					num = 1;
					continue;
				case 2:
					flag2 = ((_1752)this).ᜀ.ᜊ()._1739().Count > 0;
					num = 6;
					continue;
				case 6:
					if (true)
					{
					}
					if (!flag2)
					{
						((_1752)this).ᜀ.ᜈ();
						num = 5;
					}
					else
					{
						num = 0;
					}
					continue;
				case 1:
					result = _1752.ᜀ.ᜂ();
					num = 3;
					continue;
				case 0:
					ᜂ();
					((_1752)this).ᜀ.ᜇ();
					num = 4;
					continue;
				case 3:
					return result;
				}
				break;
			}
		}
	}

	public override _1752.ᜀ ᜈ(MouseEventArgs A_0)
	{
		return _1752.ᜀ.ᜂ();
	}

	public override _1752.ᜀ ᜉ(KeyEventArgs A_0)
	{
		_1752.ᜀ result = default;
		while (true)
		{
			if (true)
			{
			}
			bool flag = A_0.KeyCode == Keys.Escape;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flag)
					{
						num = 1;
						continue;
					}
					goto case 0;
				case 0:
					result = _1752.ᜀ.ᜂ();
					num = 3;
					continue;
				case 1:
					((_1752)this).ᜀ.ᜈ();
					num = 0;
					continue;
				case 3:
					return result;
				}
				break;
			}
		}
	}

	public override _1752.ᜀ ᜊ(KeyEventArgs A_0)
	{
		return _1752.ᜀ.ᜂ();
	}

	public override void ᜋ(Graphics A_0)
	{
	}
}
internal class _1753 : ᜟ
{
	private new class ᜁ
	{
		public List<Entity> ᜀ = new List<Entity>();

		public Line2 ᜁ = default;
	}

	private new enum ᜀ
	{
		ᜀ = 1,
		ᜁ,
		ᜂ
	}

	private new List<Entity> m_ᜀ = new List<Entity>();

	private new List<Entity> m_ᜁ = new List<Entity>();

	private new List<ᜁ> m_ᜂ = new List<ᜁ>();

	private new ᜀ m_ᜆ = _1753.ᜀ.ᜀ;

	private new Line2 m_ᜇ = default;

	private new void ᜂ()
	{
		try
		{
			_341060250._52341595(this, MethodBase.GetCurrentMethod(), _160452272: true)?.Invoke(this, new object[1] { this });
			_341060250._52341595(null, MethodBase.GetCurrentMethod(), _160452272: false);
		}
		catch (Exception ex)
		{
			Exception innerException = ex.InnerException;
			if (innerException == null)
			{
				throw;
			}
			throw innerException;
		}
	}

	private new void ᜁ()
	{
		try
		{
			_341060250._52341595(this, MethodBase.GetCurrentMethod(), _160452272: true)?.Invoke(this, new object[1] { this });
			_341060250._52341595(null, MethodBase.GetCurrentMethod(), _160452272: false);
		}
		catch (Exception ex)
		{
			Exception innerException = ex.InnerException;
			if (innerException == null)
			{
				throw;
			}
			throw innerException;
		}
	}

	[SpecialName]
	private new LitMath.Vector2 ᜀ()
	{
		LitMath.Vector2 result = this.m_ᜇ.endPoint - this.m_ᜇ.startPoint;
		if (true)
		{
		}
		return result;
	}

	public override void ᜃ()
	{
		while (true)
		{
			base.ᜃ();
			bool flag = ᜉ()._1739().Count > 0;
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (flag)
					{
						num = 0;
						continue;
					}
					this.m_ᜆ = _1753.ᜀ.ᜀ;
					ᜊ().ᜀ(_171E.ᜀ.ᜁ);
					num = 1;
					continue;
				case 1:
					return;
				case 0:
					this.m_ᜆ = _1753.ᜀ.ᜁ;
					ᜂ();
					ᜊ().ᜀ(_171E.ᜀ.ᜂ);
					if (true)
					{
					}
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	protected override void ᜄ()
	{
		try
		{
			_341060250._52341595(this, MethodBase.GetCurrentMethod(), _160452272: true)?.Invoke(this, new object[1] { this });
			_341060250._52341595(null, MethodBase.GetCurrentMethod(), _160452272: false);
		}
		catch (Exception ex)
		{
			Exception innerException = ex.InnerException;
			if (innerException == null)
			{
				throw;
			}
			throw innerException;
		}
	}

	protected override void ᜅ()
	{
		try
		{
			_341060250._52341595(this, MethodBase.GetCurrentMethod(), _160452272: true)?.Invoke(this, new object[1] { this });
			_341060250._52341595(null, MethodBase.GetCurrentMethod(), _160452272: false);
		}
		catch (Exception ex)
		{
			Exception innerException = ex.InnerException;
			if (innerException == null)
			{
				throw;
			}
			throw innerException;
		}
	}

	public override _1752.ᜀ ᜆ(MouseEventArgs A_0)
	{
		try
		{
			object obj = _341060250._52341595(this, MethodBase.GetCurrentMethod(), _160452272: true)?.Invoke(this, new object[2] { this, A_0 });
			_341060250._52341595(null, MethodBase.GetCurrentMethod(), _160452272: false);
			return (_1752.ᜀ)obj;
		}
		catch (Exception ex)
		{
			Exception innerException = ex.InnerException;
			if (innerException == null)
			{
				throw;
			}
			throw innerException;
		}
	}

	public override _1752.ᜀ ᜇ(MouseEventArgs A_0)
	{
		switch (0)
		{
		}
		bool flag2 = default;
		_1752.ᜀ result = default;
		bool flag = default;
		while (true)
		{
			ᜀ ᜀ2 = this.m_ᜆ;
			ᜀ ᜀ3 = ᜀ2;
			int num = 8;
			while (true)
			{
				switch (num)
				{
				case 8:
					switch (ᜀ3)
					{
					default:
						num = 7;
						break;
					case _1753.ᜀ.ᜁ:
						num = 5;
						break;
					case _1753.ᜀ.ᜀ:
						flag2 = A_0.Button == MouseButtons.Right;
						num = 2;
						break;
					case _1753.ᜀ.ᜂ:
						num = 4;
						break;
					}
					continue;
				case 11:
				case 13:
					if (true)
					{
					}
					num = 3;
					continue;
				case 2:
					if (flag2)
					{
						num = 6;
						continue;
					}
					goto case 3;
				case 10:
					num = 14;
					continue;
				case 7:
					num = 10;
					continue;
				case 1:
				case 4:
				case 5:
				case 14:
					result = _1752.ᜀ.ᜂ();
					num = 9;
					continue;
				case 6:
					flag = ((_1752)this).ᜀ.ᜊ()._1739().Count > 0;
					num = 0;
					continue;
				case 0:
					if (!flag)
					{
						((_1752)this).ᜀ.ᜈ();
						num = 13;
					}
					else
					{
						num = 12;
					}
					continue;
				case 3:
					num = 1;
					continue;
				case 12:
					this.m_ᜆ = _1753.ᜀ.ᜁ;
					ᜂ();
					ᜊ().ᜀ(_171E.ᜀ.ᜂ);
					num = 11;
					continue;
				case 9:
					return result;
				}
				break;
			}
		}
	}

	public override _1752.ᜀ ᜈ(MouseEventArgs A_0)
	{
		switch (0)
		{
		}
		LitMath.Vector2 translation = default;
		List<Entity>.Enumerator enumerator = default;
		_1752.ᜀ result = default;
		while (true)
		{
			ᜀ ᜀ2 = this.m_ᜆ;
			ᜀ ᜀ3 = ᜀ2;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					switch (ᜀ3)
					{
					default:
						num = 0;
						break;
					case _1753.ᜀ.ᜀ:
						num = 7;
						break;
					case _1753.ᜀ.ᜂ:
					{
						if (true)
						{
						}
						LitMath.Vector2 vector = ᜀ();
						this.m_ᜇ.endPoint = ᜊ().ᜃ();
						translation = ᜀ() - vector;
						enumerator = this.m_ᜁ.GetEnumerator();
						num = 5;
						break;
					}
					case _1753.ᜀ.ᜁ:
						num = 4;
						break;
					}
					continue;
				case 5:
					try
					{
						num = 3;
						while (true)
						{
							switch (num)
							{
							default:
								num = 0;
								continue;
							case 0:
							{
								if (!enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								Entity current = enumerator.Current;
								current.Translate(translation);
								num = 4;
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
					finally
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
					num = 8;
					continue;
				case 3:
					num = 6;
					continue;
				case 0:
					num = 3;
					continue;
				case 4:
				case 6:
				case 7:
				case 8:
					result = _1752.ᜀ.ᜂ();
					num = 2;
					continue;
				case 2:
					return result;
				}
				break;
			}
		}
	}

	public override _1752.ᜀ ᜉ(KeyEventArgs A_0)
	{
		try
		{
			object obj = _341060250._52341595(this, MethodBase.GetCurrentMethod(), _160452272: true)?.Invoke(this, new object[2] { this, A_0 });
			_341060250._52341595(null, MethodBase.GetCurrentMethod(), _160452272: false);
			return (_1752.ᜀ)obj;
		}
		catch (Exception ex)
		{
			Exception innerException = ex.InnerException;
			if (innerException == null)
			{
				throw;
			}
			throw innerException;
		}
	}

	public override _1752.ᜀ ᜊ(KeyEventArgs A_0)
	{
		return _1752.ᜀ.ᜂ();
	}

	public override void ᜋ(Graphics A_0)
	{
		try
		{
			_341060250._52341595(this, MethodBase.GetCurrentMethod(), _160452272: true)?.Invoke(this, new object[2] { this, A_0 });
			_341060250._52341595(null, MethodBase.GetCurrentMethod(), _160452272: false);
		}
		catch (Exception ex)
		{
			Exception innerException = ex.InnerException;
			if (innerException == null)
			{
				throw;
			}
			throw innerException;
		}
	}
}
internal class _1738 : ᜟ
{
	private new List<Entity> m_ᜀ = new List<Entity>();

	private new void ᜀ()
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			Document document = ((_1752)this).ᜀ.ᜊ().get_document() as Document;
			IEnumerator<Selection> enumerator = ((_1752)this).ᜀ.ᜊ()._1739().GetEnumerator();
			try
			{
				int num = 6;
				DBObject dBObject = default;
				bool flag = default;
				while (true)
				{
					int num2;
					switch (num)
					{
					case 3:
						num = 9;
						break;
					case 9:
						num2 = ((dBObject is Entity) ? 1 : 0);
						goto IL_0130;
					case 10:
						num = 1;
						break;
					case 8:
						num = ((dBObject == null) ? 5 : 3);
						break;
					case 4:
					{
						Entity item = dBObject as Entity;
						this.m_ᜀ.Add(item);
						num = 10;
						break;
					}
					default:
						num = 2;
						break;
					case 2:
						if (enumerator.MoveNext())
						{
							Selection current = enumerator.Current;
							dBObject = document.database.GetObject(current.objectId);
							num = 8;
						}
						else
						{
							num = 0;
						}
						break;
					case 11:
						if (flag)
						{
							num = 4;
							break;
						}
						goto case 10;
					case 5:
						num2 = 0;
						goto IL_0130;
					case 0:
						num = 7;
						break;
					case 7:
						return;
						IL_0130:
						flag = (byte)num2 != 0;
						num = 11;
						break;
					}
				}
			}
			finally
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (enumerator != null)
						{
							num = 2;
							continue;
						}
						break;
					case 2:
						enumerator.Dispose();
						num = 1;
						continue;
					case 1:
						break;
					}
					break;
				}
			}
		}
		}
	}

	public override void ᜃ()
	{
		while (true)
		{
			base.ᜃ();
			bool flag = ((_1752)this).ᜀ.ᜊ()._1739().Count > 0;
			if (true)
			{
			}
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flag)
					{
						num = 1;
						continue;
					}
					ᜊ().ᜀ(_171E.ᜀ.ᜁ);
					num = 3;
					continue;
				case 3:
					return;
				case 1:
					ᜀ();
					((_1752)this).ᜀ.ᜇ();
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	protected override void ᜄ()
	{
		using (List<Entity>.Enumerator enumerator = this.m_ᜀ.GetEnumerator())
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				default:
					num = 1;
					continue;
				case 1:
					if (enumerator.MoveNext())
					{
						Entity current = enumerator.Current;
						current.Erase();
						num = 2;
					}
					else
					{
						num = 3;
					}
					continue;
				case 3:
					num = 0;
					continue;
				case 0:
					break;
				}
				break;
			}
		}
		if (1 == 0)
		{
		}
	}

	protected override void ᜅ()
	{
		using (List<Entity>.Enumerator enumerator = this.m_ᜀ.GetEnumerator())
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = 3;
					continue;
				case 3:
					if (enumerator.MoveNext())
					{
						Entity current = enumerator.Current;
						((_1752)this).ᜀ.ᜊ()._171A(current);
						num = 4;
					}
					else
					{
						num = 2;
					}
					continue;
				case 2:
					num = 0;
					continue;
				case 0:
					break;
				}
				break;
			}
		}
		if (1 == 0)
		{
		}
	}

	public override ᜀ ᜆ(MouseEventArgs A_0)
	{
		return _1752.ᜀ.ᜂ();
	}

	public override ᜀ ᜇ(MouseEventArgs A_0)
	{
		bool flag2 = default;
		ᜀ result = default;
		while (true)
		{
			bool flag = A_0.Button == MouseButtons.Right;
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (flag)
					{
						num = 6;
						continue;
					}
					goto case 1;
				case 0:
				case 2:
					num = 1;
					continue;
				case 6:
					flag2 = ((_1752)this).ᜀ.ᜊ()._1739().Count > 0;
					num = 5;
					continue;
				case 5:
					if (!flag2)
					{
						((_1752)this).ᜀ.ᜈ();
						num = 2;
					}
					else
					{
						num = 7;
					}
					continue;
				case 7:
					if (true)
					{
					}
					ᜀ();
					((_1752)this).ᜀ.ᜇ();
					num = 0;
					continue;
				case 1:
					result = _1752.ᜀ.ᜂ();
					num = 3;
					continue;
				case 3:
					return result;
				}
				break;
			}
		}
	}

	public override ᜀ ᜈ(MouseEventArgs A_0)
	{
		return _1752.ᜀ.ᜂ();
	}

	public override ᜀ ᜉ(KeyEventArgs A_0)
	{
		ᜀ result = default;
		while (true)
		{
			bool flag = A_0.KeyCode == Keys.Escape;
			if (true)
			{
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						num = 3;
						continue;
					}
					goto case 2;
				case 2:
					result = _1752.ᜀ.ᜂ();
					num = 1;
					continue;
				case 3:
					((_1752)this).ᜀ.ᜈ();
					num = 2;
					continue;
				case 1:
					return result;
				}
				break;
			}
		}
	}

	public override ᜀ ᜊ(KeyEventArgs A_0)
	{
		return _1752.ᜀ.ᜂ();
	}

	public override void ᜋ(Graphics A_0)
	{
	}
}
internal abstract class _1717
{
	[SpecialName]
	public abstract Entity _1712();

	public abstract bool _1713(double A_0, LitMath.Vector2 A_1);
}
internal class _1755 : _1717
{
	private Arc ᜃ = null;

	private Arc ᜄ = null;

	[SpecialName]
	public override Entity _1712()
	{
		return ᜄ;
	}

	public _1755(Entity A_0)
	{
		ᜃ = A_0 as Arc;
		if (ᜃ != null)
		{
			ᜄ = ᜃ.Clone() as Arc;
		}
	}

	public override bool _1713(double A_0, LitMath.Vector2 A_1)
	{
		switch (0)
		{
		}
		bool result = default;
		bool flag2 = default;
		bool flag3 = default;
		bool flag = default;
		while (true)
		{
			int num = 11;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 11:
					num = ((ᜃ == null) ? 8 : 7);
					continue;
				case 12:
					ᜄ.radius = ᜃ.radius;
					result = false;
					num = 2;
					continue;
				case 5:
					if (true)
					{
					}
					ᜄ.radius = ᜃ.radius + Math.Abs(A_0);
					num = 4;
					continue;
				case 8:
					num2 = 1;
					goto IL_0190;
				case 7:
					num = 14;
					continue;
				case 14:
					num2 = ((ᜄ == null) ? 1 : 0);
					goto IL_0190;
				case 3:
					if (!flag2)
					{
						ᜄ.radius = ᜃ.radius - Math.Abs(A_0);
						num = 13;
					}
					else
					{
						num = 12;
					}
					continue;
				case 4:
				case 13:
					result = true;
					num = 10;
					continue;
				case 0:
					result = false;
					num = 1;
					continue;
				case 9:
				{
					if (flag3)
					{
						num = 0;
						continue;
					}
					double length = (ᜃ.center - A_1).length;
					flag = length > ᜃ.radius;
					num = 6;
					continue;
				}
				case 6:
					if (!flag)
					{
						flag2 = ᜃ.radius <= Math.Abs(A_0);
						num = 3;
					}
					else
					{
						num = 5;
					}
					continue;
				case 1:
				case 2:
				case 10:
					{
						return result;
					}
					IL_0190:
					flag3 = (byte)num2 != 0;
					num = 9;
					continue;
				}
				break;
			}
		}
	}
}
internal class _171A : _1717
{
	private Circle ᜁ = null;

	private Circle ᜂ = null;

	[SpecialName]
	public override Entity _1712()
	{
		return ᜂ;
	}

	public _171A(Entity A_0)
	{
		ᜁ = A_0 as Circle;
		if (ᜁ != null)
		{
			ᜂ = ᜁ.Clone() as Circle;
		}
	}

	public override bool _1713(double A_0, LitMath.Vector2 A_1)
	{
		switch (0)
		{
		}
		bool result = default;
		bool flag2 = default;
		bool flag3 = default;
		bool flag = default;
		while (true)
		{
			int num = 6;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 6:
					num = ((ᜁ != null) ? 5 : 0);
					continue;
				case 10:
					ᜂ.radius = ᜁ.radius;
					result = false;
					num = 12;
					continue;
				case 7:
					if (true)
					{
					}
					ᜂ.radius = ᜁ.radius + Math.Abs(A_0);
					num = 3;
					continue;
				case 0:
					num2 = 1;
					goto IL_0190;
				case 5:
					num = 2;
					continue;
				case 2:
					num2 = ((ᜂ == null) ? 1 : 0);
					goto IL_0190;
				case 1:
					if (!flag2)
					{
						ᜂ.radius = ᜁ.radius - Math.Abs(A_0);
						num = 9;
					}
					else
					{
						num = 10;
					}
					continue;
				case 3:
				case 9:
					result = true;
					num = 4;
					continue;
				case 13:
					result = false;
					num = 11;
					continue;
				case 8:
				{
					if (flag3)
					{
						num = 13;
						continue;
					}
					double length = (ᜁ.center - A_1).length;
					flag = length > ᜁ.radius;
					num = 14;
					continue;
				}
				case 14:
					if (!flag)
					{
						flag2 = ᜁ.radius <= Math.Abs(A_0);
						num = 1;
					}
					else
					{
						num = 7;
					}
					continue;
				case 4:
				case 11:
				case 12:
					{
						return result;
					}
					IL_0190:
					flag3 = (byte)num2 != 0;
					num = 8;
					continue;
				}
				break;
			}
		}
	}
}
internal class _173A : _1717
{
	private Line ᜂ = null;

	private Line ᜃ = null;

	private LitMath.Vector2 ᜄ = new LitMath.Vector2(0.0, 0.0);

	private LitMath.Vector2 ᜅ = new LitMath.Vector2(0.0, 0.0);

	private LitMath.Vector2 ᜆ = new LitMath.Vector2(0.0, 0.0);

	private double ᜇ = 0.0;

	[SpecialName]
	public override Entity _1712()
	{
		return ᜃ;
	}

	public _173A(Entity A_0)
	{
		ᜂ = A_0 as Line;
		if (ᜂ != null)
		{
			ᜃ = ᜂ.Clone() as Line;
			ᜄ = (ᜂ.endPoint - ᜂ.startPoint).normalized;
			ᜅ = new LitMath.Vector2(ᜄ.y, 0.0 - ᜄ.x);
			ᜆ = new LitMath.Vector2(0.0 - ᜄ.y, ᜄ.x);
			ᜇ = LitMath.Vector2.Cross(ᜄ, ᜅ);
		}
	}

	public override bool _1713(double A_0, LitMath.Vector2 A_1)
	{
		bool flag2 = default;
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
					num = ((ᜂ == null) ? 8 : 3);
					continue;
				case 11:
					ᜃ.startPoint = ᜂ.startPoint + ᜅ * Math.Abs(A_0);
					ᜃ.endPoint = ᜂ.endPoint + ᜅ * Math.Abs(A_0);
					num = 9;
					continue;
				case 9:
					if (1 == 0)
					{
					}
					goto case 0;
				case 4:
					if (flag2)
					{
						num = 11;
						continue;
					}
					ᜃ.startPoint = ᜂ.startPoint + ᜆ * Math.Abs(A_0);
					ᜃ.endPoint = ᜂ.endPoint + ᜆ * Math.Abs(A_0);
					num = 0;
					continue;
				case 8:
					num2 = 1;
					goto IL_01d2;
				case 0:
					result = true;
					num = 7;
					continue;
				case 3:
					num = 6;
					continue;
				case 6:
					num2 = ((ᜃ == null) ? 1 : 0);
					goto IL_01d2;
				case 5:
					result = false;
					num = 2;
					continue;
				case 1:
					if (!flag)
					{
						flag2 = ᜇ * LitMath.Vector2.Cross(ᜄ, A_1 - ᜂ.startPoint) > 0.0;
						num = 4;
					}
					else
					{
						num = 5;
					}
					continue;
				case 2:
				case 7:
					{
						return result;
					}
					IL_01d2:
					flag = (byte)num2 != 0;
					num = 1;
					continue;
				}
				break;
			}
		}
	}
}
internal class _1756 : ᜐ
{
	private new enum ᜁ
	{
		ᜀ,
		ᜁ
	}

	private new enum ᜀ
	{
		ᜀ = 1,
		ᜁ,
		ᜂ,
		ᜃ
	}

	private new Polyline m_ᜀ = null;

	private new uint m_ᜁ = 5u;

	private new LitMath.Vector2 ᜂ = new LitMath.Vector2(0.0, 0.0);

	private new LitMath.Vector2 m_ᜆ = new LitMath.Vector2(0.0, 0.0);

	private new ᜁ m_ᜇ = _1756.ᜁ.ᜁ;

	private new ᜀ m_ᜈ = _1756.ᜀ.ᜀ;

	[SpecialName]
	protected override IEnumerable<Entity> ᜌ()
	{
		if (true)
		{
		}
		return new Polyline[1] { this.m_ᜀ };
	}

	private new void ᜀ()
	{
		switch (0)
		{
		}
		bool flag2 = default;
		int num5 = default;
		LitMath.Vector2 vector2 = default;
		bool flag4 = default;
		int num6 = default;
		bool flag3 = default;
		int num4 = default;
		double num2 = default;
		ᜁ ᜁ2 = default;
		LitMath.Vector2 v = default;
		while (true)
		{
			bool flag = this.m_ᜀ == null;
			int num = 8;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (flag)
					{
						num = 22;
						continue;
					}
					goto case 16;
				case 17:
					num = 7;
					continue;
				case 19:
					num = 16;
					continue;
				case 15:
					if (1 == 0)
					{
					}
					goto case 5;
				case 1:
				case 14:
					flag2 = num5 < this.m_ᜁ;
					num = 4;
					continue;
				case 4:
				{
					if (!flag2)
					{
						num = 17;
						continue;
					}
					LitMath.Vector2 vector = LitMath.Vector2.Rotate(vector2, 360.0 / (double)this.m_ᜁ * (double)num5);
					this.m_ᜀ.SetPointAt(num5, ᜂ + vector);
					num5++;
					num = 1;
					continue;
				}
				case 11:
					num = 20;
					continue;
				case 13:
					num = 9;
					continue;
				case 0:
				case 21:
					flag4 = num6 < this.m_ᜁ;
					num = 12;
					continue;
				case 12:
					if (flag4)
					{
						this.m_ᜀ.AddVertexAt(num6, new LitMath.Vector2(0.0, 0.0));
						num6++;
						num = 0;
					}
					else
					{
						num = 19;
					}
					continue;
				case 5:
					flag3 = num4 < this.m_ᜁ;
					num = 6;
					continue;
				case 6:
					if (flag3)
					{
						LitMath.Vector2 vector3 = LitMath.Vector2.RotateInRadian(v, num2 * (double)num4);
						this.m_ᜀ.SetPointAt(num4, ᜂ + vector3);
						num4++;
						num = 15;
					}
					else
					{
						num = 11;
					}
					continue;
				case 3:
					num = 10;
					continue;
				case 22:
					this.m_ᜀ = new Polyline();
					this.m_ᜀ.closed = true;
					num6 = 0;
					num = 21;
					continue;
				case 16:
				{
					ᜁ ᜁ3 = this.m_ᜇ;
					ᜁ2 = ᜁ3;
					num = 18;
					continue;
				}
				case 18:
					if (ᜁ2 == _1756.ᜁ.ᜀ)
					{
						vector2 = this.m_ᜆ - ᜂ;
						this.m_ᜀ.SetPointAt(0, ᜂ + vector2);
						num5 = 1;
						num = 14;
					}
					else
					{
						num = 3;
					}
					continue;
				case 10:
					num = 2;
					continue;
				case 2:
					if (ᜁ2 == _1756.ᜁ.ᜁ)
					{
						double length = (this.m_ᜆ - ᜂ).length;
						num2 = 6.2831852 / (double)this.m_ᜁ;
						double num3 = length / Math.Cos(num2 / 2.0);
						v = (this.m_ᜆ - ᜂ).normalized * num3;
						v = LitMath.Vector2.RotateInRadian(v, num2 / 2.0);
						this.m_ᜀ.SetPointAt(0, ᜂ + v);
						num4 = 1;
						num = 5;
					}
					else
					{
						num = 13;
					}
					continue;
				case 7:
				case 9:
				case 20:
					this.m_ᜀ.layerId = ᜇ().currentLayerId;
					this.m_ᜀ.color = ᜇ().currentColor;
					return;
				}
				break;
			}
		}
	}

	public override void ᜃ()
	{
		int a_ = 1;
		if (true)
		{
		}
		base.ᜃ();
		this.m_ᜈ = _1756.ᜀ.ᜀ;
		ᜊ().ᜀ(_171E.ᜀ.ᜂ);
		_1732 obj = new _1732(ᜉ(), 5);
		obj.ᜆ(Selections.b("\uf0ed5\udee9ᤍ兪䵬", a_));
		ᜆ().ᜄ(obj);
		obj.ᜆ(ᜁ);
		obj.ᜅ(ᜁ);
	}

	private new void ᜁ(_1736 A_0, ᜌ A_1)
	{
		int a_ = 7;
		bool flag = default;
		while (true)
		{
			global::_1737<int> obj = A_1 as global::_1737<int>;
			int num = 2;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 2:
					num = ((obj == null) ? 4 : 0);
					continue;
				case 7:
				{
					this.m_ᜁ = (uint)obj.ᜁ();
					this.m_ᜈ = _1756.ᜀ.ᜁ;
					ᜯ ᜯ2 = new ᜯ(ᜉ(), Selections.b("\u2068", a_));
					ᜯ2.ᜆ(Selections.b("\ufae7\u0e3b擼ᛶ⩰\uf623퀗露缯卺㑼噾꺀闛苖\u09c8迟ꎊ캌Ꚏ첐ꦒ떔", a_));
					ᜆ().ᜄ(ᜯ2);
					ᜯ2.ᜆ(ᜀ);
					ᜯ2.ᜅ(ᜀ);
					num = 1;
					continue;
				}
				case 4:
					num2 = 0;
					goto IL_0117;
				case 0:
					num = 6;
					continue;
				case 6:
					num2 = ((obj.ᜂ() == _1735.ᜀ) ? 1 : 0);
					goto IL_0117;
				case 3:
					if (true)
					{
					}
					if (!flag)
					{
						((_1752)this).ᜀ.ᜈ();
						num = 5;
					}
					else
					{
						num = 7;
					}
					continue;
				case 1:
				case 5:
					{
						A_0.ᜈ(ᜁ);
						A_0.ᜇ(ᜁ);
						return;
					}
					IL_0117:
					flag = (byte)num2 != 0;
					num = 3;
					continue;
				}
				break;
			}
		}
	}

	private new void ᜀ(_1736 A_0, ᜌ A_1)
	{
		int a_ = 3;
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			global::_1737<string> obj = A_1 as global::_1737<string>;
			int num = 0;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 0:
					num = ((obj == null) ? 1 : 4);
					continue;
				case 10:
					this.m_ᜇ = _1756.ᜁ.ᜀ;
					num = 9;
					continue;
				case 1:
					num2 = 0;
					goto IL_012c;
				case 4:
					num = 11;
					continue;
				case 11:
					num2 = ((obj.ᜂ() == _1735.ᜀ) ? 1 : 0);
					goto IL_012c;
				case 3:
				case 9:
					this.m_ᜈ = _1756.ᜀ.ᜂ;
					num = 5;
					continue;
				case 8:
					if (true)
					{
					}
					flag2 = obj.ᜁ().Trim().ToUpper() == Selections.b("Ɽ", a_);
					num = 6;
					continue;
				case 6:
					if (!flag2)
					{
						this.m_ᜇ = _1756.ᜁ.ᜁ;
						num = 3;
					}
					else
					{
						num = 10;
					}
					continue;
				case 2:
					if (!flag)
					{
						((_1752)this).ᜀ.ᜈ();
						num = 7;
					}
					else
					{
						num = 8;
					}
					continue;
				case 5:
				case 7:
					{
						A_0.ᜈ(ᜀ);
						A_0.ᜇ(ᜀ);
						return;
					}
					IL_012c:
					flag = (byte)num2 != 0;
					num = 2;
					continue;
				}
				break;
			}
		}
	}

	public override _1752.ᜀ ᜆ(MouseEventArgs A_0)
	{
		switch (0)
		{
		}
		bool flag = default;
		bool flag2 = default;
		_1752.ᜀ result = default;
		while (true)
		{
			ᜀ ᜀ2 = this.m_ᜈ;
			ᜀ ᜀ3 = ᜀ2;
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (ᜀ3 != _1756.ᜀ.ᜂ)
					{
						num = 14;
						continue;
					}
					flag = A_0.Button == MouseButtons.Left;
					num = 4;
					continue;
				case 6:
					this.m_ᜆ = ᜊ().ᜃ();
					ᜀ();
					((_1752)this).ᜀ.ᜇ();
					num = 13;
					continue;
				case 5:
					num = 10;
					continue;
				case 10:
					if (1 == 0)
					{
					}
					goto case 2;
				case 11:
					num = 1;
					continue;
				case 1:
					if (ᜀ3 != _1756.ᜀ.ᜃ)
					{
						num = 0;
						continue;
					}
					flag2 = A_0.Button == MouseButtons.Left;
					num = 8;
					continue;
				case 13:
					num = 7;
					continue;
				case 14:
					num = 11;
					continue;
				case 8:
					if (flag2)
					{
						num = 6;
						continue;
					}
					goto case 13;
				case 2:
				case 7:
					result = _1752.ᜀ.ᜂ();
					num = 9;
					continue;
				case 4:
					if (flag)
					{
						num = 12;
						continue;
					}
					goto case 5;
				case 0:
					num = 2;
					continue;
				case 12:
					ᜂ = ᜊ().ᜃ();
					this.m_ᜈ = _1756.ᜀ.ᜃ;
					num = 5;
					continue;
				case 9:
					return result;
				}
				break;
			}
		}
	}

	public override _1752.ᜀ ᜇ(MouseEventArgs A_0)
	{
		return _1752.ᜀ.ᜂ();
	}

	public override _1752.ᜀ ᜈ(MouseEventArgs A_0)
	{
		bool flag2 = default;
		_1752.ᜀ result = default;
		while (true)
		{
			bool flag = A_0.Button == MouseButtons.Middle;
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (flag)
					{
						if (true)
						{
						}
						num = 1;
					}
					else
					{
						flag2 = this.m_ᜈ == _1756.ᜀ.ᜃ;
						num = 0;
					}
					continue;
				case 3:
					this.m_ᜆ = ᜊ().ᜃ();
					ᜀ();
					num = 6;
					continue;
				case 0:
					if (flag2)
					{
						num = 3;
						continue;
					}
					goto case 6;
				case 1:
					result = _1752.ᜀ.ᜂ();
					num = 2;
					continue;
				case 6:
					result = _1752.ᜀ.ᜂ();
					num = 5;
					continue;
				case 2:
				case 5:
					return result;
				}
				break;
			}
		}
	}

	public override void ᜋ(Graphics A_0)
	{
		while (true)
		{
			bool flag = this.m_ᜀ != null;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					if (true)
					{
					}
					ᜉ()._1717(A_0, this.m_ᜀ);
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}
}
internal class _173D : ᜐ
{
	private new enum ᜀ
	{
		ᜀ = 1,
		ᜁ
	}

	private new List<LitCAD.DatabaseServices.Ray> m_ᜀ = new List<LitCAD.DatabaseServices.Ray>();

	private new LitCAD.DatabaseServices.Ray ᜁ = null;

	private new ᜀ ᜂ = _173D.ᜀ.ᜀ;

	private new ᝊ m_ᜆ = null;

	[SpecialName]
	protected override IEnumerable<Entity> ᜌ()
	{
		return this.m_ᜀ.ToArray();
	}

	private new void ᜀ(ᜀ A_0)
	{
		int a_ = 15;
		while (true)
		{
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (A_0 != _173D.ᜀ.ᜀ)
					{
						if (true)
						{
						}
						num = 2;
					}
					else
					{
						ᜊ().ᜀ(_171E.ᜀ.ᜂ);
						this.m_ᜆ.ᜆ(Selections.b("瘓\ue929찄䵶奸", a_));
						ᜆ().ᜄ(this.m_ᜆ);
						num = 5;
					}
					continue;
				case 0:
					num = 3;
					continue;
				case 2:
					num = 6;
					continue;
				case 6:
					num = 4;
					continue;
				case 4:
					if (A_0 == _173D.ᜀ.ᜁ)
					{
						ᜊ().ᜀ(_171E.ᜀ.ᜂ);
						this.m_ᜆ.ᜆ(Selections.b("瘓\ue929濤냹쀈䅺嵼", a_));
						ᜆ().ᜄ(this.m_ᜆ);
						num = 1;
					}
					else
					{
						num = 0;
					}
					continue;
				case 1:
				case 3:
				case 5:
					ᜂ = A_0;
					return;
				}
				break;
			}
		}
	}

	public override void ᜃ()
	{
		if (true)
		{
		}
		base.ᜃ();
		this.m_ᜆ = new ᝊ(ᜉ(), new LitMath.Vector2(0.0, 0.0));
		this.m_ᜆ.ᜆ(ᜀ);
		this.m_ᜆ.ᜅ(ᜀ);
		ᜀ(_173D.ᜀ.ᜀ);
	}

	public override void ᜑ()
	{
		if (true)
		{
		}
		this.m_ᜆ.ᜈ(ᜀ);
		this.m_ᜆ.ᜇ(ᜀ);
		base.ᜑ();
	}

	public override _1752.ᜀ ᜆ(MouseEventArgs A_0)
	{
		switch (0)
		{
		}
		bool flag3 = default;
		LitMath.Vector2 normalized = default;
		bool flag2 = default;
		bool flag = default;
		_1752.ᜀ result = default;
		while (true)
		{
			ᜀ ᜀ2 = ᜂ;
			ᜀ ᜀ3 = ᜀ2;
			int num = 19;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 19:
					if (ᜀ3 != _173D.ᜀ.ᜀ)
					{
						num = 21;
						continue;
					}
					flag3 = A_0.Button == MouseButtons.Left;
					num = 8;
					continue;
				case 8:
					if (flag3)
					{
						num = 9;
						continue;
					}
					goto case 6;
				case 11:
					num = 13;
					continue;
				case 14:
					ᜁ.direction = normalized;
					ᜁ.layerId = ᜇ().currentLayerId;
					ᜁ.color = ᜇ().currentColor;
					this.m_ᜀ.Add(ᜁ);
					ᜁ = ᜁ.Clone() as LitCAD.DatabaseServices.Ray;
					num = 7;
					continue;
				case 6:
					num = 12;
					continue;
				case 3:
					if (flag2)
					{
						num = 16;
						continue;
					}
					goto case 11;
				case 1:
					num2 = 1;
					goto IL_02b4;
				case 5:
					num = 0;
					continue;
				case 15:
					num = 4;
					continue;
				case 4:
					if (ᜀ3 == _173D.ᜀ.ᜁ)
					{
						flag2 = A_0.Button == MouseButtons.Left;
						num = 3;
					}
					else
					{
						num = 5;
					}
					continue;
				case 7:
					num = 11;
					continue;
				case 9:
					ᜁ = new LitCAD.DatabaseServices.Ray();
					ᜁ.basePoint = ᜊ().ᜃ();
					ᜁ.layerId = ᜇ().currentLayerId;
					ᜁ.color = ᜇ().currentColor;
					ᜀ(_173D.ᜀ.ᜁ);
					num = 6;
					continue;
				case 16:
					normalized = (ᜊ().ᜃ() - ᜁ.basePoint).normalized;
					num = 2;
					continue;
				case 2:
					num = ((normalized.x != 0.0) ? 1 : 10);
					continue;
				case 21:
					num = 15;
					continue;
				case 20:
					if (true)
					{
					}
					if (flag)
					{
						num = 14;
						continue;
					}
					goto case 7;
				case 10:
					num = 18;
					continue;
				case 18:
					num2 = ((normalized.y != 0.0) ? 1 : 0);
					goto IL_02b4;
				case 0:
				case 12:
				case 13:
					result = _1752.ᜀ.ᜂ();
					num = 17;
					continue;
				case 17:
					{
						return result;
					}
					IL_02b4:
					flag = (byte)num2 != 0;
					num = 20;
					continue;
				}
				break;
			}
		}
	}

	public override _1752.ᜀ ᜇ(MouseEventArgs A_0)
	{
		return _1752.ᜀ.ᜂ();
	}

	public override _1752.ᜀ ᜈ(MouseEventArgs A_0)
	{
		switch (0)
		{
		}
		_1752.ᜀ result = default;
		bool flag3 = default;
		LitMath.Vector2 normalized = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = A_0.Button == MouseButtons.Middle;
			int num = 9;
			while (true)
			{
				int num3;
				int num2;
				switch (num)
				{
				case 9:
					num = (flag ? 1 : 11);
					continue;
				case 1:
					result = _1752.ᜀ.ᜂ();
					num = 8;
					continue;
				case 0:
					num3 = 0;
					goto IL_00c6;
				case 10:
					num = 6;
					continue;
				case 6:
					num3 = ((ᜂ == _173D.ᜀ.ᜁ) ? 1 : 0);
					goto IL_00c6;
				case 3:
					if (flag3)
					{
						num = 12;
						continue;
					}
					goto case 4;
				case 4:
					result = _1752.ᜀ.ᜂ();
					num = 14;
					continue;
				case 16:
					ᜁ.direction = normalized;
					num = 17;
					continue;
				case 15:
					num2 = ((normalized.y != 0.0) ? 1 : 0);
					goto IL_0196;
				case 12:
					normalized = (ᜊ().ᜃ() - ᜁ.basePoint).normalized;
					num = 2;
					continue;
				case 2:
					num = ((normalized.x != 0.0) ? 13 : 7);
					continue;
				case 7:
					if (true)
					{
					}
					num = 15;
					continue;
				case 5:
					if (flag2)
					{
						num = 16;
						continue;
					}
					goto case 17;
				case 11:
					num = ((ᜁ != null) ? 10 : 0);
					continue;
				case 13:
					num2 = 1;
					goto IL_0196;
				case 17:
					num = 4;
					continue;
				case 8:
				case 14:
					{
						return result;
					}
					IL_00c6:
					flag3 = (byte)num3 != 0;
					num = 3;
					continue;
					IL_0196:
					flag2 = (byte)num2 != 0;
					num = 5;
					continue;
				}
				break;
			}
		}
	}

	public override _1752.ᜀ ᜉ(KeyEventArgs A_0)
	{
		bool flag2 = default;
		_1752.ᜀ result = default;
		while (true)
		{
			bool flag = A_0.KeyCode == Keys.Escape;
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (flag)
					{
						num = 0;
						continue;
					}
					goto case 1;
				case 4:
				case 5:
					if (true)
					{
					}
					num = 1;
					continue;
				case 0:
					flag2 = this.m_ᜀ.Count > 0;
					num = 3;
					continue;
				case 3:
					if (!flag2)
					{
						((_1752)this).ᜀ.ᜈ();
						num = 5;
					}
					else
					{
						num = 2;
					}
					continue;
				case 1:
					result = _1752.ᜀ.ᜂ();
					num = 7;
					continue;
				case 2:
					((_1752)this).ᜀ.ᜇ();
					num = 4;
					continue;
				case 7:
					return result;
				}
				break;
			}
		}
	}

	public override _1752.ᜀ ᜊ(KeyEventArgs A_0)
	{
		return _1752.ᜀ.ᜂ();
	}

	public override void ᜋ(Graphics A_0)
	{
		switch (0)
		{
		}
		bool flag = default;
		while (true)
		{
			List<LitCAD.DatabaseServices.Ray>.Enumerator enumerator = this.m_ᜀ.GetEnumerator();
			int num = 5;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 3:
					num2 = 0;
					goto IL_0138;
				case 2:
					num = 1;
					continue;
				case 1:
					num2 = ((ᜂ == _173D.ᜀ.ᜁ) ? 1 : 0);
					goto IL_0138;
				case 0:
				{
					_1757 obj = ((_1752)this).ᜀ.ᜊ();
					obj._1717(A_0, ᜁ);
					num = 6;
					continue;
				}
				case 6:
					return;
				case 5:
					try
					{
						num = 4;
						while (true)
						{
							switch (num)
							{
							default:
								num = 0;
								continue;
							case 0:
							{
								if (!enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								LitCAD.DatabaseServices.Ray current = enumerator.Current;
								_1757 obj2 = ((_1752)this).ᜀ.ᜊ();
								obj2._1717(A_0, current);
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
					finally
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
					num = 7;
					continue;
				case 4:
					if (flag)
					{
						num = 0;
						continue;
					}
					return;
				case 7:
					{
						if (ᜁ == null)
						{
							if (true)
							{
							}
							num = 3;
						}
						else
						{
							num = 2;
						}
						continue;
					}
					IL_0138:
					flag = (byte)num2 != 0;
					num = 4;
					continue;
				}
				break;
			}
		}
	}

	private new void ᜀ(_1736 A_0, ᜌ A_1)
	{
		switch (0)
		{
		}
		LitMath.Vector2 normalized = default;
		bool flag3 = default;
		ᜀ ᜀ2 = default;
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			global::_1737<LitMath.Vector2> obj = A_1 as global::_1737<LitMath.Vector2>;
			int num = 9;
			while (true)
			{
				int num3;
				int num2;
				switch (num)
				{
				case 9:
					num = ((obj == null) ? 4 : 20);
					continue;
				case 19:
					ᜀ(_173D.ᜀ.ᜁ);
					num = 1;
					continue;
				case 20:
					num = 18;
					continue;
				case 18:
					num3 = ((obj.ᜂ() == _1735.ᜀ) ? 1 : 0);
					goto IL_0370;
				case 4:
					num3 = 0;
					goto IL_0370;
				case 23:
					num2 = 1;
					goto IL_01c8;
				case 6:
					num = ((normalized.x == 0.0) ? 17 : 23);
					continue;
				case 15:
					num = 21;
					continue;
				case 13:
					if (flag3)
					{
						num = 0;
						continue;
					}
					goto case 19;
				case 12:
				{
					ᜀ ᜀ3 = ᜂ;
					ᜀ2 = ᜀ3;
					num = 25;
					continue;
				}
				case 25:
					if (ᜀ2 == _173D.ᜀ.ᜀ)
					{
						ᜁ = new LitCAD.DatabaseServices.Ray();
						ᜁ.basePoint = obj.ᜁ();
						ᜁ.layerId = ᜇ().currentLayerId;
						ᜁ.color = ᜇ().currentColor;
						ᜀ(_173D.ᜀ.ᜁ);
						num = 8;
					}
					else
					{
						num = 10;
					}
					continue;
				case 26:
					((_1752)this).ᜀ.ᜇ();
					num = 2;
					continue;
				case 1:
				case 8:
				case 21:
					num = 11;
					continue;
				case 11:
					return;
				case 0:
					if (true)
					{
					}
					ᜁ.direction = normalized;
					ᜁ.layerId = ᜇ().currentLayerId;
					ᜁ.color = ᜇ().currentColor;
					this.m_ᜀ.Add(ᜁ);
					ᜁ = ᜁ.Clone() as LitCAD.DatabaseServices.Ray;
					num = 19;
					continue;
				case 5:
					num = 3;
					continue;
				case 3:
					if (ᜀ2 == _173D.ᜀ.ᜁ)
					{
						normalized = (obj.ᜁ() - ᜁ.basePoint).normalized;
						num = 6;
					}
					else
					{
						num = 15;
					}
					continue;
				case 14:
					if (!flag2)
					{
						((_1752)this).ᜀ.ᜈ();
						num = 7;
					}
					else
					{
						num = 26;
					}
					continue;
				case 17:
					num = 22;
					continue;
				case 22:
					num2 = ((normalized.y != 0.0) ? 1 : 0);
					goto IL_01c8;
				case 2:
				case 7:
					num = 24;
					continue;
				case 24:
					return;
				case 16:
					if (!flag)
					{
						flag2 = this.m_ᜀ.Count > 0;
						num = 14;
					}
					else
					{
						num = 12;
					}
					continue;
				case 10:
					{
						num = 5;
						continue;
					}
					IL_01c8:
					flag3 = (byte)num2 != 0;
					num = 13;
					continue;
					IL_0370:
					flag = (byte)num3 != 0;
					num = 16;
					continue;
				}
				break;
			}
		}
	}
}
internal class _1715 : ᜐ
{
	private new enum ᜀ
	{
		ᜀ = 1,
		ᜁ
	}

	private new Polyline m_ᜀ = null;

	private new LitMath.Vector2 ᜁ = new LitMath.Vector2(0.0, 0.0);

	private new LitMath.Vector2 ᜂ = new LitMath.Vector2(0.0, 0.0);

	private new ᜀ m_ᜆ = _1715.ᜀ.ᜀ;

	[SpecialName]
	protected override IEnumerable<Entity> ᜌ()
	{
		if (true)
		{
		}
		return new Polyline[1] { this.m_ᜀ };
	}

	private new void ᜀ()
	{
		int num2 = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = this.m_ᜀ == null;
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (flag)
					{
						num = 2;
						continue;
					}
					goto case 6;
				case 2:
					if (true)
					{
					}
					this.m_ᜀ = new Polyline();
					this.m_ᜀ.closed = true;
					num2 = 0;
					num = 1;
					continue;
				case 1:
				case 4:
					flag2 = num2 < 4;
					num = 0;
					continue;
				case 0:
					if (!flag2)
					{
						num = 3;
						continue;
					}
					this.m_ᜀ.AddVertexAt(0, new LitMath.Vector2(0.0, 0.0));
					num2++;
					num = 4;
					continue;
				case 3:
					num = 6;
					continue;
				case 6:
					this.m_ᜀ.SetPointAt(0, ᜁ);
					this.m_ᜀ.SetPointAt(1, new LitMath.Vector2(ᜂ.x, ᜁ.y));
					this.m_ᜀ.SetPointAt(2, ᜂ);
					this.m_ᜀ.SetPointAt(3, new LitMath.Vector2(ᜁ.x, ᜂ.y));
					this.m_ᜀ.layerId = ᜇ().currentLayerId;
					this.m_ᜀ.color = ᜇ().currentColor;
					return;
				}
				break;
			}
		}
	}

	public override void ᜃ()
	{
		if (true)
		{
		}
		base.ᜃ();
		this.m_ᜆ = _1715.ᜀ.ᜀ;
		ᜊ().ᜀ(_171E.ᜀ.ᜂ);
	}

	public override _1752.ᜀ ᜆ(MouseEventArgs A_0)
	{
		switch (0)
		{
		}
		bool flag = default;
		bool flag2 = default;
		_1752.ᜀ result = default;
		while (true)
		{
			ᜀ ᜀ2 = this.m_ᜆ;
			ᜀ ᜀ3 = ᜀ2;
			int num = 9;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (ᜀ3 != _1715.ᜀ.ᜀ)
					{
						num = 13;
						continue;
					}
					flag = A_0.Button == MouseButtons.Left;
					num = 5;
					continue;
				case 3:
					ᜂ = ᜊ().ᜃ();
					ᜀ();
					((_1752)this).ᜀ.ᜇ();
					num = 14;
					continue;
				case 1:
					num = 11;
					continue;
				case 12:
					num = 10;
					continue;
				case 10:
					if (ᜀ3 != _1715.ᜀ.ᜁ)
					{
						num = 4;
						continue;
					}
					flag2 = A_0.Button == MouseButtons.Left;
					num = 8;
					continue;
				case 14:
					num = 6;
					continue;
				case 13:
					num = 12;
					continue;
				case 8:
					if (flag2)
					{
						num = 3;
						continue;
					}
					goto case 14;
				case 6:
				case 7:
				case 11:
					result = _1752.ᜀ.ᜂ();
					num = 0;
					continue;
				case 5:
					if (flag)
					{
						num = 2;
						continue;
					}
					goto case 1;
				case 2:
					if (true)
					{
					}
					ᜁ = ᜊ().ᜃ();
					this.m_ᜆ = _1715.ᜀ.ᜁ;
					num = 1;
					continue;
				case 4:
					num = 7;
					continue;
				case 0:
					return result;
				}
				break;
			}
		}
	}

	public override _1752.ᜀ ᜇ(MouseEventArgs A_0)
	{
		return _1752.ᜀ.ᜂ();
	}

	public override _1752.ᜀ ᜈ(MouseEventArgs A_0)
	{
		bool flag2 = default;
		_1752.ᜀ result = default;
		while (true)
		{
			bool flag = A_0.Button == MouseButtons.Middle;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						num = 4;
						continue;
					}
					flag2 = this.m_ᜆ == _1715.ᜀ.ᜁ;
					num = 2;
					continue;
				case 2:
					if (flag2)
					{
						num = 3;
						continue;
					}
					goto case 1;
				case 3:
					if (true)
					{
					}
					ᜂ = ᜊ().ᜃ();
					ᜀ();
					num = 1;
					continue;
				case 4:
					result = _1752.ᜀ.ᜂ();
					num = 6;
					continue;
				case 1:
					result = _1752.ᜀ.ᜂ();
					num = 5;
					continue;
				case 5:
				case 6:
					return result;
				}
				break;
			}
		}
	}

	public override void ᜋ(Graphics A_0)
	{
		while (true)
		{
			if (true)
			{
			}
			bool flag = this.m_ᜀ != null;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					ᜉ()._1717(A_0, this.m_ᜀ);
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}
}
internal class _173E : ᜐ
{
	private new enum ᜀ
	{
		ᜀ = 1,
		ᜁ
	}

	private new Polyline m_ᜀ = null;

	private new Line ᜁ = null;

	private new ᜀ ᜂ = _173E.ᜀ.ᜀ;

	[SpecialName]
	protected override IEnumerable<Entity> ᜌ()
	{
		if (true)
		{
		}
		return new Polyline[1] { this.m_ᜀ };
	}

	public override void ᜃ()
	{
		if (true)
		{
		}
		base.ᜃ();
		ᜂ = _173E.ᜀ.ᜀ;
		ᜊ().ᜀ(_171E.ᜀ.ᜂ);
	}

	public override _1752.ᜀ ᜆ(MouseEventArgs A_0)
	{
		switch (0)
		{
		}
		bool flag = default;
		bool flag2 = default;
		_1752.ᜀ result = default;
		while (true)
		{
			ᜀ ᜀ2 = ᜂ;
			ᜀ ᜀ3 = ᜀ2;
			int num = 12;
			while (true)
			{
				switch (num)
				{
				case 12:
					if (ᜀ3 != _173E.ᜀ.ᜀ)
					{
						num = 4;
						continue;
					}
					flag = A_0.Button == MouseButtons.Left;
					num = 11;
					continue;
				case 6:
					this.m_ᜀ.AddVertexAt(this.m_ᜀ.NumberOfVertices, ᜊ().ᜃ());
					ᜁ.startPoint = ᜊ().ᜃ();
					num = 5;
					continue;
				case 13:
					num = 7;
					continue;
				case 3:
					num = 10;
					continue;
				case 10:
					if (ᜀ3 != _173E.ᜀ.ᜁ)
					{
						num = 2;
						continue;
					}
					flag2 = A_0.Button == MouseButtons.Left;
					num = 9;
					continue;
				case 5:
					num = 1;
					continue;
				case 4:
					num = 3;
					continue;
				case 9:
					if (flag2)
					{
						num = 6;
						continue;
					}
					goto case 5;
				case 1:
				case 7:
				case 8:
					result = _1752.ᜀ.ᜂ();
					num = 14;
					continue;
				case 11:
					if (flag)
					{
						if (true)
						{
						}
						num = 0;
						continue;
					}
					goto case 13;
				case 2:
					num = 8;
					continue;
				case 0:
				{
					this.m_ᜀ = new Polyline();
					this.m_ᜀ.AddVertexAt(this.m_ᜀ.NumberOfVertices, ᜊ().ᜃ());
					ᜁ = new Line();
					Line line = ᜁ;
					LitMath.Vector2 startPoint = (ᜁ.endPoint = ᜊ().ᜃ());
					line.startPoint = startPoint;
					ᜂ = _173E.ᜀ.ᜁ;
					num = 13;
					continue;
				}
				case 14:
					return result;
				}
				break;
			}
		}
	}

	public override _1752.ᜀ ᜇ(MouseEventArgs A_0)
	{
		return _1752.ᜀ.ᜂ();
	}

	public override _1752.ᜀ ᜈ(MouseEventArgs A_0)
	{
		switch (0)
		{
		}
		ᜀ ᜀ2 = default;
		_1752.ᜀ result = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = A_0.Button == MouseButtons.Middle;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					if (flag)
					{
						num = 14;
						continue;
					}
					ᜀ ᜀ3 = ᜂ;
					ᜀ2 = ᜀ3;
					num = 2;
					continue;
				}
				case 7:
					ᜁ.endPoint = ᜊ().ᜃ();
					num = 13;
					continue;
				case 2:
					num = ((ᜀ2 != _173E.ᜀ.ᜀ) ? 11 : 9);
					continue;
				case 13:
					num = 10;
					continue;
				case 14:
					result = _1752.ᜀ.ᜂ();
					num = 8;
					continue;
				case 6:
					if (flag2)
					{
						num = 7;
						continue;
					}
					goto case 13;
				case 4:
				case 9:
				case 10:
					result = _1752.ᜀ.ᜂ();
					num = 3;
					continue;
				case 5:
					num = 1;
					continue;
				case 1:
					if (ᜀ2 == _173E.ᜀ.ᜁ)
					{
						flag2 = ᜁ != null;
						num = 6;
						continue;
					}
					if (true)
					{
					}
					num = 12;
					continue;
				case 11:
					num = 5;
					continue;
				case 12:
					num = 4;
					continue;
				case 3:
				case 8:
					return result;
				}
				break;
			}
		}
	}

	public override _1752.ᜀ ᜉ(KeyEventArgs A_0)
	{
		bool flag2 = default;
		_1752.ᜀ result = default;
		while (true)
		{
			bool flag = A_0.KeyCode == Keys.Escape;
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (flag)
					{
						num = 5;
						continue;
					}
					goto case 3;
				case 0:
				case 1:
					num = 3;
					continue;
				case 5:
					flag2 = this.m_ᜀ.NumberOfVertices > 1;
					num = 2;
					continue;
				case 2:
					if (!flag2)
					{
						((_1752)this).ᜀ.ᜈ();
						num = 0;
					}
					else
					{
						num = 6;
					}
					continue;
				case 6:
					if (true)
					{
					}
					this.m_ᜀ.layerId = ᜇ().currentLayerId;
					this.m_ᜀ.color = ᜇ().currentColor;
					((_1752)this).ᜀ.ᜇ();
					num = 1;
					continue;
				case 3:
					result = _1752.ᜀ.ᜂ();
					num = 7;
					continue;
				case 7:
					return result;
				}
				break;
			}
		}
	}

	public override _1752.ᜀ ᜊ(KeyEventArgs A_0)
	{
		return _1752.ᜀ.ᜂ();
	}

	public override void ᜋ(Graphics A_0)
	{
		bool flag2 = default;
		while (true)
		{
			bool flag = this.m_ᜀ != null;
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (flag)
					{
						if (true)
						{
						}
						num = 4;
						continue;
					}
					goto case 1;
				case 2:
					((_1752)this).ᜀ.ᜊ()._1717(A_0, ᜁ);
					num = 0;
					continue;
				case 0:
					return;
				case 1:
					flag2 = ᜁ != null;
					num = 3;
					continue;
				case 3:
					if (flag2)
					{
						num = 2;
						continue;
					}
					return;
				case 4:
					((_1752)this).ᜀ.ᜊ()._1717(A_0, this.m_ᜀ);
					num = 1;
					continue;
				}
				break;
			}
		}
	}
}
internal static class _173B
{
	[STAThread]
	private static void ᜀ()
	{
		_341060266._52341825();
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(defaultValue: false);
		Application.Run(MainWin.Instance);
		_341060266._52341826();
	}
}
