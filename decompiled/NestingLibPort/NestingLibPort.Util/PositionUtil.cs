using System.Collections.Generic;
using NestingLibPort.Data;

namespace NestingLibPort.Util;

public class PositionUtil
{
	public static List<NestPath> positionTranslate4Path(double x, double y, List<NestPath> paths)
	{
		using (List<NestPath>.Enumerator enumerator = paths.GetEnumerator())
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = 0;
					continue;
				case 0:
				{
					if (!enumerator.MoveNext())
					{
						num = 4;
						continue;
					}
					NestPath current = enumerator.Current;
					current.translate(x, y);
					y = current.getMaxY() + 10.0;
					num = 2;
					continue;
				}
				case 4:
					num = 3;
					continue;
				case 3:
					break;
				}
				break;
			}
		}
		if (true)
		{
		}
		return paths;
	}
}
