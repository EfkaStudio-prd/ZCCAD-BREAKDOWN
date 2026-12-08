using LitCAD.DatabaseServices;
using LitMath;

internal class ᝍ : ᜠ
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
			Xline xline = A_1 as Xline;
			bool flag = xline == null;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					if (flag)
					{
						num = 3;
						continue;
					}
					Bounding a_ = A_0.ᜄ();
					result = ᜀ(a_, xline);
					num = 1;
					continue;
				}
				case 3:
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

	internal override bool ᜂ(ᜥ A_0, Entity A_1)
	{
		switch (0)
		{
		}
		bool result = default;
		while (true)
		{
			Xline xline = A_1 as Xline;
			bool flag = xline == null;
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
						num = 1;
						continue;
					}
					Bounding a_ = A_0.ᜄ();
					result = ᜀ(a_, xline);
					num = 0;
					continue;
				}
				case 1:
					result = false;
					num = 2;
					continue;
				case 0:
				case 2:
					return result;
				}
				break;
			}
		}
	}

	internal static bool ᜀ(Bounding A_0, Xline A_1)
	{
		switch (0)
		{
		}
		bool result = default;
		bool flag = default;
		while (true)
		{
			Vector2 vector = new Vector2(A_0.left, A_0.bottom);
			Vector2 vector2 = new Vector2(A_0.left, A_0.top);
			Vector2 vector3 = new Vector2(A_0.right, A_0.top);
			Vector2 vector4 = new Vector2(A_0.right, A_0.bottom);
			double num = Vector2.Cross(vector - A_1.basePoint, A_1.direction);
			double num2 = Vector2.Cross(vector2 - A_1.basePoint, A_1.direction);
			double num3 = Vector2.Cross(vector3 - A_1.basePoint, A_1.direction);
			double num4 = Vector2.Cross(vector4 - A_1.basePoint, A_1.direction);
			int num5 = 4;
			while (true)
			{
				int num6;
				switch (num5)
				{
				case 4:
					if (!(num * num2 <= 0.0))
					{
						num5 = 6;
						continue;
					}
					goto IL_0137;
				case 7:
					result = true;
					num5 = 3;
					continue;
				case 1:
					num6 = 1;
					goto IL_01a3;
				case 6:
					num5 = 5;
					continue;
				case 5:
					if (!(num * num3 <= 0.0))
					{
						num5 = 2;
						continue;
					}
					goto IL_0137;
				case 2:
					num5 = 9;
					continue;
				case 9:
					num6 = ((num * num4 <= 0.0) ? 1 : 0);
					goto IL_01a3;
				case 8:
					if (!flag)
					{
						result = false;
						num5 = 0;
					}
					else
					{
						num5 = 7;
					}
					continue;
				case 0:
				case 3:
					{
						return result;
					}
					IL_0137:
					num5 = 1;
					continue;
					IL_01a3:
					flag = (byte)num6 != 0;
					if (true)
					{
					}
					num5 = 8;
					continue;
				}
				break;
			}
		}
	}
}
