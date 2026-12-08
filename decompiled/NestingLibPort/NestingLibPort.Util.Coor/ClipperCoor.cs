namespace NestingLibPort.Util.Coor;

public class ClipperCoor
{
	private long ᜀ;

	private long ᜁ;

	public ClipperCoor()
	{
	}

	public ClipperCoor(long x, long y)
	{
		ᜀ = x;
		ᜁ = y;
	}

	public long getX()
	{
		return ᜀ;
	}

	public void setX(long x)
	{
		ᜀ = x;
	}

	public long getY()
	{
		return ᜁ;
	}

	public void setY(long y)
	{
		ᜁ = y;
	}
}
