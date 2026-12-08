using NestingLibPort.Algorithm;

namespace NestingLibPort.Data;

public class Bound
{
	public double xmin;

	public double ymin;

	public double width;

	public double height;

	public Bound(double xmin, double ymin, double width, double height)
	{
		this.xmin = xmin;
		this.ymin = ymin;
		this.width = width;
		this.height = height;
	}

	public Bound()
	{
	}

	public double getXmin()
	{
		return xmin;
	}

	public void setXmin(double xmin)
	{
		this.xmin = xmin;
	}

	public double getYmin()
	{
		return ymin;
	}

	public void setYmin(double ymin)
	{
		this.ymin = ymin;
	}

	public double getWidth()
	{
		return width;
	}

	public void setWidth(double width)
	{
		this.width = width;
	}

	public double getHeight()
	{
		return height;
	}

	public void setHeight(double height)
	{
		this.height = height;
	}

	public override string ToString()
	{
		int a_ = 5;
		if (true)
		{
		}
		return Individual.b("ꏚ냜뛞迠쏢\ud8e4쟦", a_) + xmin + Individual.b("ﯚ\uf1dc\uffde飠転賤触짨훪췬", a_) + ymin + Individual.b("ﯚ\uf1dc\uffde雠諢臤鏦臨쯪탬쿮", a_) + width + Individual.b("\uf7da\ufddc럞蓠諢苤迦鷨쯪탬쿮", a_) + height;
	}
}
