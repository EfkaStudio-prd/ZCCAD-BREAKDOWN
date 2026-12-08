using LitCAD.DatabaseServices;
using LitMath;

internal class ᜄ : ᝑ
{
	internal override bool ᜀ(Bounding A_0, Entity A_1)
	{
		switch (0)
		{
		}
		bool flag3 = default;
		Line2 line1st4 = default;
		Line2 line2nd = default;
		Vector2 intersection = default;
		Line2 line1st = default;
		Line2 line1st3 = default;
		Line2 line1st2 = default;
		bool result = default;
		bool flag2 = default;
		while (true)
		{
			Line line = A_1 as Line;
			bool flag = line == null;
			int num = 11;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 11:
				{
					if (flag)
					{
						num = 7;
						continue;
					}
					Bounding bounding = line.bounding;
					flag3 = A_0.Contains(bounding);
					num = 1;
					continue;
				}
				case 17:
					num2 = 1;
					goto IL_012b;
				case 9:
					num = 5;
					continue;
				case 5:
					if (!Line2.Intersect(line1st4, line2nd, ref intersection))
					{
						num = 16;
						continue;
					}
					goto IL_0088;
				case 16:
					if (true)
					{
					}
					num = 3;
					continue;
				case 1:
				{
					if (flag3)
					{
						num = 10;
						continue;
					}
					Rectangle2 rectangle = new Rectangle2(new Vector2(A_0.left, A_0.bottom), new Vector2(A_0.right, A_0.top));
					line1st = new Line2(rectangle.leftBottom, rectangle.leftTop);
					line1st3 = new Line2(rectangle.leftTop, rectangle.rightTop);
					line1st4 = new Line2(rectangle.rightTop, rectangle.rightBottom);
					line1st2 = new Line2(rectangle.rightBottom, rectangle.leftBottom);
					line2nd = new Line2(line.startPoint, line.endPoint);
					intersection = default;
					num = 13;
					continue;
				}
				case 12:
					result = true;
					num = 8;
					continue;
				case 7:
					result = false;
					num = 6;
					continue;
				case 2:
					if (flag2)
					{
						num = 12;
						continue;
					}
					result = false;
					num = 4;
					continue;
				case 14:
					num = 0;
					continue;
				case 0:
					if (!Line2.Intersect(line1st3, line2nd, ref intersection))
					{
						num = 9;
						continue;
					}
					goto IL_0088;
				case 10:
					result = true;
					num = 15;
					continue;
				case 3:
					num2 = (Line2.Intersect(line1st2, line2nd, ref intersection) ? 1 : 0);
					goto IL_012b;
				case 13:
					if (!Line2.Intersect(line1st, line2nd, ref intersection))
					{
						num = 14;
						continue;
					}
					goto IL_0088;
				case 4:
				case 6:
				case 8:
				case 15:
					{
						return result;
					}
					IL_012b:
					flag2 = (byte)num2 != 0;
					num = 2;
					continue;
					IL_0088:
					num = 17;
					continue;
				}
				break;
			}
		}
	}
}
