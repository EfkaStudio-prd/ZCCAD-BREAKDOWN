using LitCAD.DatabaseServices;
using LitMath;

internal class ᜁ : ᝑ
{
	internal override bool ᜀ(Bounding A_0, Entity A_1)
	{
		switch (0)
		{
		}
		bool flag4 = default;
		bool result = default;
		int num4 = default;
		Line2 line1st3 = default;
		Line2 line1st2 = default;
		Line2 line1st4 = default;
		Line2 line1st = default;
		bool flag3 = default;
		int num2 = default;
		Line2 line2nd = default;
		Vector2 intersection = default;
		bool flag5 = default;
		bool flag2 = default;
		while (true)
		{
			CombinateType combinateType = A_1 as CombinateType;
			bool flag = combinateType == null;
			int num = 21;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 21:
				{
					if (flag)
					{
						num = 0;
						continue;
					}
					if (true)
					{
					}
					Bounding bounding = combinateType.bounding;
					flag4 = A_0.Contains(bounding);
					num = 7;
					continue;
				}
				case 1:
					result = true;
					num = 8;
					continue;
				case 16:
					num3 = 1;
					goto IL_034d;
				case 12:
					num4++;
					num = 20;
					continue;
				case 7:
					if (!flag4)
					{
						Rectangle2 rectangle = new Rectangle2(new Vector2(A_0.left, A_0.bottom), new Vector2(A_0.right, A_0.top));
						line1st3 = new Line2(rectangle.leftBottom, rectangle.leftTop);
						line1st2 = new Line2(rectangle.leftTop, rectangle.rightTop);
						line1st4 = new Line2(rectangle.rightTop, rectangle.rightBottom);
						line1st = new Line2(rectangle.rightBottom, rectangle.leftBottom);
						num4 = 0;
						num = 17;
					}
					else
					{
						num = 14;
					}
					continue;
				case 17:
				case 20:
					flag3 = num4 < combinateType.NumberOfVertices;
					num = 11;
					continue;
				case 11:
					if (!flag3)
					{
						num = 24;
						continue;
					}
					num2 = 1;
					num = 3;
					continue;
				case 9:
					num = 25;
					continue;
				case 25:
					if (!Line2.Intersect(line1st4, line2nd, ref intersection))
					{
						num = 10;
						continue;
					}
					goto IL_00c6;
				case 3:
				case 13:
					flag5 = num2 < combinateType.GetLXPointCount(num4);
					num = 15;
					continue;
				case 15:
				{
					if (!flag5)
					{
						num = 12;
						continue;
					}
					Vector2 pointAt = combinateType.GetPointAt(num4, num2 - 1);
					Vector2 pointAt2 = combinateType.GetPointAt(num4, num2);
					line2nd = new Line2(pointAt, pointAt2);
					intersection = default;
					num = 19;
					continue;
				}
				case 24:
					result = false;
					num = 22;
					continue;
				case 19:
					if (!Line2.Intersect(line1st3, line2nd, ref intersection))
					{
						num = 18;
						continue;
					}
					goto IL_00c6;
				case 0:
					result = false;
					num = 23;
					continue;
				case 14:
					result = true;
					num = 6;
					continue;
				case 18:
					num = 4;
					continue;
				case 4:
					if (!Line2.Intersect(line1st2, line2nd, ref intersection))
					{
						num = 9;
						continue;
					}
					goto IL_00c6;
				case 10:
					num = 2;
					continue;
				case 2:
					num3 = (Line2.Intersect(line1st, line2nd, ref intersection) ? 1 : 0);
					goto IL_034d;
				case 5:
					if (!flag2)
					{
						num2++;
						num = 13;
					}
					else
					{
						num = 1;
					}
					continue;
				case 6:
				case 8:
				case 22:
				case 23:
					{
						return result;
					}
					IL_034d:
					flag2 = (byte)num3 != 0;
					num = 5;
					continue;
					IL_00c6:
					num = 16;
					continue;
				}
				break;
			}
		}
	}
}
