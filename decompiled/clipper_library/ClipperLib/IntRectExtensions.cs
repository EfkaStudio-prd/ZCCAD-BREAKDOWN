namespace ClipperLib;

public static class IntRectExtensions
{
	public static long Width(this IntRect inRect)
	{
		return inRect.maxX - inRect.minX;
	}

	public static long Height(this IntRect inRect)
	{
		return inRect.maxY - inRect.minY;
	}

	public static IntRect ExpandToInclude(this IntRect inRect, IntRect otherRect)
	{
		if (otherRect.minX < inRect.minX)
		{
			inRect.minX = otherRect.minX;
		}
		if (otherRect.minY < inRect.minY)
		{
			inRect.minY = otherRect.minY;
		}
		if (otherRect.maxX > inRect.maxX)
		{
			inRect.maxX = otherRect.maxX;
		}
		if (otherRect.maxY > inRect.maxY)
		{
			inRect.maxY = otherRect.maxY;
		}
		return inRect;
	}
}
