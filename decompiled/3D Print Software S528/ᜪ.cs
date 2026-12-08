using LitCAD.DatabaseServices;

internal class ᜪ : ᝑ
{
	internal override bool ᜀ(Bounding A_0, Entity A_1)
	{
		switch (0)
		{
		}
		Bounding bounding = default;
		bool flag3 = default;
		bool result = default;
		bool flag2 = default;
		while (true)
		{
			Text text = A_1 as Text;
			bool flag = text == null;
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
					bounding = text.bounding;
					flag3 = A_0.Contains(bounding);
					num = 5;
					continue;
				case 0:
					if (true)
					{
					}
					result = true;
					num = 9;
					continue;
				case 3:
					result = true;
					num = 6;
					continue;
				case 1:
					result = false;
					num = 2;
					continue;
				case 5:
					if (flag3)
					{
						num = 3;
						continue;
					}
					flag2 = bounding.IntersectWith(A_0);
					num = 7;
					continue;
				case 7:
					if (!flag2)
					{
						result = false;
						num = 4;
					}
					else
					{
						num = 0;
					}
					continue;
				case 2:
				case 4:
				case 6:
				case 9:
					return result;
				}
				break;
			}
		}
	}
}
