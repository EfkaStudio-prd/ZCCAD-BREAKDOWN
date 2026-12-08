using System.Collections.Generic;

namespace ClipperLib;

public class IndexAndPositionSorter : IComparer<IndexAndPosition>
{
	public int Compare(IndexAndPosition a, IndexAndPosition b)
	{
		return a.Position.X.CompareTo(b.Position.X);
	}
}
