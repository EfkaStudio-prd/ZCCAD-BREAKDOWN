using LitCAD.DatabaseServices;
using LitMath;

internal class ᜤ : ᜠ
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
			Line line = A_1 as Line;
			bool flag = line == null;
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
					result = ᜀ(a_, new Line2(line.startPoint, line.endPoint));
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
			Line line = A_1 as Line;
			bool flag = line == null;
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
					Bounding a_ = A_0.ᜄ();
					result = ᜀ(a_, new Line2(line.startPoint, line.endPoint));
					num = 1;
					continue;
				}
				case 2:
					result = false;
					num = 0;
					continue;
				case 0:
				case 1:
					return result;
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
			int num = 3;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 3:
					num = ((!flag) ? 8 : 10);
					continue;
				case 8:
					num = (A_0.Contains(A_1.startPoint) ? 4 : 7);
					continue;
				case 7:
					num = 5;
					continue;
				case 5:
					num2 = (A_0.Contains(A_1.endPoint) ? 1 : 0);
					goto IL_00fc;
				case 0:
					result = true;
					num = 9;
					continue;
				case 4:
					num2 = 1;
					goto IL_00fc;
				case 10:
					result = false;
					num = 1;
					continue;
				case 2:
					if (!flag2)
					{
						result = false;
						num = 6;
					}
					else
					{
						num = 0;
					}
					continue;
				case 1:
				case 6:
				case 9:
					{
						return result;
					}
					IL_00fc:
					flag2 = (byte)num2 != 0;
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
}
