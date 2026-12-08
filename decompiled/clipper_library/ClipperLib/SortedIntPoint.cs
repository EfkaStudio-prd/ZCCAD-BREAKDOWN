using System;
using System.Collections.Generic;

namespace ClipperLib;

public class SortedIntPoint
{
	private List<IndexAndPosition> sorted = new List<IndexAndPosition>();

	private IndexAndPositionSorter sorter = new IndexAndPositionSorter();

	public void Add(int index, IntPoint position)
	{
		sorted.Add(new IndexAndPosition(index, position));
	}

	public void Remove(int index)
	{
		for (int i = 0; i < sorted.Count; i++)
		{
			if (sorted[i].Index == index)
			{
				sorted.RemoveAt(i);
				return;
			}
		}
		throw new Exception();
	}

	public void Sort()
	{
		sorted.Sort(sorter);
	}

	public int FindClosetIndex(IntPoint position, out double bestDistanceSquared, int indexToSkip = -1)
	{
		IndexAndPosition item = new IndexAndPosition(0, position);
		int num = Math.Min(sorted.Count - 1, sorted.BinarySearch(item, sorter));
		if (num < 0)
		{
			num = Math.Min(sorted.Count - 1, ~num);
		}
		int index = num;
		bestDistanceSquared = double.MaxValue;
		if (sorted[index].Index != indexToSkip)
		{
			bestDistanceSquared = (sorted[num].Position - position).LengthSquared();
		}
		for (int i = 0; i < sorted.Count; i++)
		{
			bool flag = false;
			int num2 = num + i;
			int num3 = num - i - 1;
			if (num2 < sorted.Count && Math.Pow(Math.Abs(sorted[num2].Position.X - position.X), 2.0) <= bestDistanceSquared)
			{
				flag = true;
				long num4 = (sorted[num2].Position - position).LengthSquared();
				if ((double)num4 < bestDistanceSquared && sorted[num2].Index != indexToSkip)
				{
					bestDistanceSquared = num4;
					index = num2;
				}
			}
			if (num3 >= 0 && Math.Pow(Math.Abs(sorted[num3].Position.X - position.X), 2.0) <= bestDistanceSquared)
			{
				flag = true;
				long num5 = (sorted[num3].Position - position).LengthSquared();
				if ((double)num5 < bestDistanceSquared && sorted[num3].Index != indexToSkip)
				{
					bestDistanceSquared = num5;
					index = num3;
				}
			}
			if (bestDistanceSquared == 0.0 || !flag)
			{
				break;
			}
		}
		return sorted[index].Index;
	}
}
