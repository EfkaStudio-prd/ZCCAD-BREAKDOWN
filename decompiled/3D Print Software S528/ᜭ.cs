using LitCAD.DatabaseServices;
using LitMath;

internal class ᜭ
{
	public static Vector2 ᜀ(Arc A_0)
	{
		Vector2 result = default;
		while (true)
		{
			double rad = 0.0;
			bool flag = A_0.endAngle >= A_0.startAngle;
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (true)
					{
					}
					if (flag)
					{
						num = 2;
						continue;
					}
					rad = (A_0.startAngle + A_0.endAngle + 6.2831852) / 2.0;
					num = 0;
					continue;
				case 0:
				case 1:
					result = A_0.center + Vector2.RotateInRadian(new Vector2(A_0.radius), rad);
					num = 3;
					continue;
				case 2:
					rad = (A_0.startAngle + A_0.endAngle) / 2.0;
					num = 1;
					continue;
				case 3:
					return result;
				}
				break;
			}
		}
	}
}
