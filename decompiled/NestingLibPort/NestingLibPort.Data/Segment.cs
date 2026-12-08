using NestingLibPort.Algorithm;
using NestingLibPort.Util;

namespace NestingLibPort.Data;

public class Segment
{
	public double x;

	public double y;

	public bool marked = false;

	public Segment start;

	public Segment end;

	public override bool Equals(object obj)
	{
		bool result = default;
		bool flag = default;
		while (true)
		{
			Segment segment = (Segment)obj;
			int num = 2;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 2:
					num = ((x != segment.x) ? 3 : 0);
					continue;
				case 0:
					if (true)
					{
					}
					num = 7;
					continue;
				case 4:
					result = true;
					num = 5;
					continue;
				case 3:
					num2 = 0;
					goto IL_0097;
				case 7:
					num2 = ((y == segment.y) ? 1 : 0);
					goto IL_0097;
				case 1:
					if (!flag)
					{
						result = false;
						num = 6;
					}
					else
					{
						num = 4;
					}
					continue;
				case 5:
				case 6:
					{
						return result;
					}
					IL_0097:
					flag = (byte)num2 != 0;
					num = 1;
					continue;
				}
				break;
			}
		}
	}

	public Segment()
	{
	}

	public Segment(Segment srcSeg)
	{
		x = srcSeg.x;
		y = srcSeg.y;
	}

	public Segment(int x, int y)
	{
		this.x = x;
		this.y = y;
	}

	public Segment(double x, double y)
	{
		int num = (int)(x * (double)Config.CLIIPER_SCALE);
		int num2 = (int)(y * (double)Config.CLIIPER_SCALE);
		this.x = (double)num * 1.0 / (double)Config.CLIIPER_SCALE;
		this.y = (double)num2 * 1.0 / (double)Config.CLIIPER_SCALE;
	}

	public override string ToString()
	{
		int a_ = 7;
		if (true)
		{
		}
		return Individual.b("ꗜ\uffde\udce0쏢", a_) + x + Individual.b("\uf1dc\uffde飠쏢\ud8e4쟦", a_) + y;
	}

	public bool isMarked()
	{
		return marked;
	}

	public void setMarked(bool marked)
	{
		this.marked = marked;
	}

	public Segment getStart()
	{
		return start;
	}

	public void setStart(Segment start)
	{
		this.start = start;
	}

	public Segment getEnd()
	{
		return end;
	}

	public void setEnd(Segment end)
	{
		this.end = end;
	}

	public double getX()
	{
		return x;
	}

	public void setX(double x)
	{
		if (true)
		{
		}
		int num = (int)(x * (double)Config.CLIIPER_SCALE);
		this.x = (double)num * 1.0 / (double)Config.CLIIPER_SCALE;
	}

	public double getY()
	{
		return y;
	}

	public void setY(double y)
	{
		if (true)
		{
		}
		int num = (int)(y * (double)Config.CLIIPER_SCALE);
		this.y = (double)num * 1.0 / (double)Config.CLIIPER_SCALE;
	}
}
