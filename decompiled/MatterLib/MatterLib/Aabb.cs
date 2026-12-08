using System.Collections.Generic;
using ClipperLib;

namespace MatterLib;

public class Aabb
{
	public IntPoint min;

	public IntPoint max;

	public Aabb()
	{
		min = new IntPoint(long.MinValue, long.MinValue, 0L);
		max = new IntPoint(long.MinValue, long.MinValue, 0L);
	}

	public Aabb(List<List<IntPoint>> polys)
	{
		min = new IntPoint(long.MinValue, long.MinValue, 0L);
		max = new IntPoint(long.MinValue, long.MinValue, 0L);
		Calculate(polys);
	}

	public void Calculate(List<List<IntPoint>> polys)
	{
		switch (0)
		{
		}
		int num3 = default;
		bool flag3 = default;
		bool flag6 = default;
		bool flag5 = default;
		bool flag4 = default;
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			min = new IntPoint(long.MaxValue, long.MaxValue, 0L);
			max = new IntPoint(long.MinValue, long.MinValue, 0L);
			int num = 0;
			int num2 = 4;
			while (true)
			{
				switch (num2)
				{
				case 9:
					num3++;
					num2 = 5;
					continue;
				case 18:
					max.X = polys[num][num3].X;
					num2 = 19;
					continue;
				case 2:
					min.X = polys[num][num3].X;
					num2 = 13;
					continue;
				case 0:
					num++;
					if (true)
					{
					}
					num2 = 3;
					continue;
				case 8:
					if (flag3)
					{
						num2 = 2;
						continue;
					}
					goto case 13;
				case 15:
					max.Y = polys[num][num3].Y;
					num2 = 9;
					continue;
				case 3:
				case 4:
					flag6 = num < polys.Count;
					num2 = 1;
					continue;
				case 1:
					if (!flag6)
					{
						num2 = 6;
						continue;
					}
					num3 = 0;
					num2 = 7;
					continue;
				case 6:
					return;
				case 12:
					flag5 = max.X < polys[num][num3].X;
					num2 = 11;
					continue;
				case 11:
					if (flag5)
					{
						num2 = 18;
						continue;
					}
					goto case 19;
				case 13:
					flag4 = min.Y > polys[num][num3].Y;
					num2 = 16;
					continue;
				case 16:
					if (flag4)
					{
						num2 = 10;
						continue;
					}
					goto case 12;
				case 5:
				case 7:
					flag2 = num3 < polys[num].Count;
					num2 = 14;
					continue;
				case 14:
					if (flag2)
					{
						flag3 = min.X > polys[num][num3].X;
						num2 = 8;
					}
					else
					{
						num2 = 0;
					}
					continue;
				case 19:
					flag = max.Y < polys[num][num3].Y;
					num2 = 17;
					continue;
				case 17:
					if (flag)
					{
						num2 = 15;
						continue;
					}
					goto case 9;
				case 10:
					min.Y = polys[num][num3].Y;
					num2 = 12;
					continue;
				}
				break;
			}
		}
	}

	public bool Hit(Aabb other)
	{
		switch (0)
		{
		}
		bool flag4 = default;
		bool flag3 = default;
		bool result = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = max.X < other.min.X;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						num = 5;
						continue;
					}
					flag4 = min.X > other.max.X;
					num = 4;
					continue;
				case 11:
					if (flag3)
					{
						if (true)
						{
						}
						num = 7;
					}
					else
					{
						result = true;
						num = 12;
					}
					continue;
				case 6:
					result = false;
					num = 1;
					continue;
				case 4:
					if (flag4)
					{
						num = 8;
						continue;
					}
					flag2 = max.Y < other.min.Y;
					num = 2;
					continue;
				case 5:
					result = false;
					num = 10;
					continue;
				case 7:
					result = false;
					num = 9;
					continue;
				case 2:
					if (!flag2)
					{
						flag3 = min.Y > other.max.Y;
						num = 11;
					}
					else
					{
						num = 6;
					}
					continue;
				case 8:
					result = false;
					num = 3;
					continue;
				case 1:
				case 3:
				case 9:
				case 10:
				case 12:
					return result;
				}
				break;
			}
		}
	}

	public void Expand(long amount)
	{
		if (true)
		{
		}
		min.X -= amount;
		min.Y -= amount;
		max.X += amount;
		max.Y += amount;
	}
}
