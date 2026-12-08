using LitCAD.DatabaseServices;

internal class ᜃ : ᜠ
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
			Arc arc = A_1 as Arc;
			bool flag = arc == null;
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
					_1759 obj = new _1759();
					result = obj.ᜀ(A_0.ᜄ(), arc);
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

	internal override bool ᜂ(ᜥ A_0, Entity A_1)
	{
		switch (0)
		{
		}
		bool result = default;
		while (true)
		{
			Arc arc = A_1 as Arc;
			bool flag = arc == null;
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
						num = 1;
						continue;
					}
					_1759 obj = new _1759();
					result = obj.ᜀ(A_0.ᜄ(), arc);
					num = 3;
					continue;
				}
				case 1:
					result = false;
					num = 2;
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
