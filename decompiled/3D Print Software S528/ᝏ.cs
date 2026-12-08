using LitCAD.DatabaseServices;

internal class ᝏ : ᝑ
{
	internal override bool ᜀ(Bounding A_0, Entity A_1)
	{
		bool result = default;
		while (true)
		{
			Ray ray = A_1 as Ray;
			bool flag = ray == null;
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
					result = _1739.ᜀ(A_0, ray);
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
