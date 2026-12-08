using LitCAD.DatabaseServices;
using LitMath;

internal class ᝇ : ᝑ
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
		Vector2 intersection = default;
		Line2 line1st2 = default;
		Line2 line1st3 = default;
		bool flag4 = default;
		int num2 = default;
		Line2 line1st = default;
		bool flag2 = default;
		while (true)
		{
			Polyline polyline = A_1 as Polyline;
			bool flag = polyline == null;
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
						num = 1;
						continue;
					}
					Bounding bounding = polyline.bounding;
					flag3 = A_0.Contains(bounding);
					num = 3;
					continue;
				}
				case 1:
					result = false;
					num = 10;
					continue;
				case 9:
					num = 11;
					continue;
				case 11:
					if (!Line2.Intersect(line1st4, line2nd, ref intersection))
					{
						num = 2;
						continue;
					}
					goto IL_02c2;
				case 7:
					if (!Line2.Intersect(line1st2, line2nd, ref intersection))
					{
						num = 13;
						continue;
					}
					goto IL_02c2;
				case 13:
					num = 16;
					continue;
				case 16:
					if (!Line2.Intersect(line1st3, line2nd, ref intersection))
					{
						num = 9;
						continue;
					}
					goto IL_02c2;
				case 6:
				case 18:
					flag4 = num2 < polyline.NumberOfVertices;
					num = 12;
					continue;
				case 12:
					if (flag4)
					{
						Vector2 pointAt = polyline.GetPointAt(num2 - 1);
						Vector2 pointAt2 = polyline.GetPointAt(num2);
						line2nd = new Line2(pointAt, pointAt2);
						intersection = default;
						if (true)
						{
						}
						num = 7;
					}
					else
					{
						num = 19;
					}
					continue;
				case 15:
					result = true;
					num = 8;
					continue;
				case 3:
				{
					if (flag3)
					{
						num = 15;
						continue;
					}
					Rectangle2 rectangle = new Rectangle2(new Vector2(A_0.left, A_0.bottom), new Vector2(A_0.right, A_0.top));
					line1st2 = new Line2(rectangle.leftBottom, rectangle.leftTop);
					line1st3 = new Line2(rectangle.leftTop, rectangle.rightTop);
					line1st4 = new Line2(rectangle.rightTop, rectangle.rightBottom);
					line1st = new Line2(rectangle.rightBottom, rectangle.leftBottom);
					num2 = 1;
					num = 6;
					continue;
				}
				case 19:
					result = false;
					num = 20;
					continue;
				case 2:
					num = 4;
					continue;
				case 4:
					num3 = (Line2.Intersect(line1st, line2nd, ref intersection) ? 1 : 0);
					goto IL_02d1;
				case 0:
					result = true;
					num = 21;
					continue;
				case 14:
					num3 = 1;
					goto IL_02d1;
				case 17:
					if (!flag2)
					{
						num2++;
						num = 18;
					}
					else
					{
						num = 0;
					}
					continue;
				case 8:
				case 10:
				case 20:
				case 21:
					{
						return result;
					}
					IL_02d1:
					flag2 = (byte)num3 != 0;
					num = 17;
					continue;
					IL_02c2:
					num = 14;
					continue;
				}
				break;
			}
		}
	}
}
