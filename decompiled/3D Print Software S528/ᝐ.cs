using LitCAD.DatabaseServices;

internal class ᝐ : ᝑ
{
	internal override bool ᜀ(Bounding A_0, Entity A_1)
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
						num = 0;
						continue;
					}
					result = ᜅ.ᜀ(A_0, circle);
					num = 1;
					continue;
				case 0:
					result = false;
					num = 3;
					continue;
				case 1:
				case 3:
					return result;
				}
				break;
			}
		}
	}
}
