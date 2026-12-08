using System;
using System.Collections.Generic;

namespace NestingLibPort.Util;

public static class CollectionUtils
{
	private static Random ᜀ = new Random();

	public static void Swap<T>(this IList<T> list, int indexA, int indexB)
	{
		if (true)
		{
		}
		T value = list[indexA];
		list[indexA] = list[indexB];
		list[indexB] = value;
	}

	public static void Shuffle<T>(this IList<T> list)
	{
		switch (0)
		{
		}
		bool flag = default;
		while (true)
		{
			int num = list.Count;
			if (true)
			{
			}
			int num2 = 3;
			while (true)
			{
				switch (num2)
				{
				case 2:
				case 3:
					flag = num > 1;
					num2 = 1;
					continue;
				case 1:
				{
					if (!flag)
					{
						num2 = 0;
						continue;
					}
					num--;
					int index = ᜀ.Next(num + 1);
					T value = list[index];
					list[index] = list[num];
					list[num] = value;
					num2 = 2;
					continue;
				}
				case 0:
					return;
				}
				break;
			}
		}
	}
}
