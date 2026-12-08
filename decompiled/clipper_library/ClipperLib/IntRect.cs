namespace ClipperLib;

public struct IntRect
{
	public long minX;

	public long minY;

	public long maxX;

	public long maxY;

	public IntPoint Center => new IntPoint((minX + maxX) / 2, (minY + maxY) / 2, 0L);

	public IntRect(long l, long t, long r, long b)
	{
		minX = l;
		minY = t;
		maxX = r;
		maxY = b;
	}

	public IntRect(IntRect ir)
	{
		minX = ir.minX;
		minY = ir.minY;
		maxX = ir.maxX;
		maxY = ir.maxY;
	}

	public void Inflate(long expandDist)
	{
		minX -= expandDist;
		minY -= expandDist;
		maxX += expandDist;
		maxY += expandDist;
	}
}
