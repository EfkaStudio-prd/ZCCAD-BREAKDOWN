using LitMath;

namespace LitCAD.DatabaseServices;

public struct Bounding
{
	private double _width;

	private double _height;

	private double _left;

	private double _right;

	private double _top;

	private double _bottom;

	public Vector2 center => new Vector2((_left + _right) / 2.0, (_bottom + _top) / 2.0);

	public double width => _width;

	public double height => _height;

	public double left => _left;

	public double right => _right;

	public double top => _top;

	public double bottom => _bottom;

	public Bounding(Vector2 point1, Vector2 point2)
	{
		if (point1.x < point2.x)
		{
			_left = point1.x;
			_right = point2.x;
		}
		else
		{
			_left = point2.x;
			_right = point1.x;
		}
		if (point1.y < point2.y)
		{
			_bottom = point1.y;
			_top = point2.y;
		}
		else
		{
			_bottom = point2.y;
			_top = point1.y;
		}
		_width = _right - _left;
		_height = _top - _bottom;
	}

	public Bounding(Vector2 center, double width, double height)
	{
		_left = center.x - width / 2.0;
		_right = center.x + width / 2.0;
		_bottom = center.y - height / 2.0;
		_top = center.y + height / 2.0;
		_width = _right - _left;
		_height = _top - _bottom;
	}

	public bool Contains(Bounding bounding)
	{
		return Contains(bounding.left, bounding.bottom) && Contains(bounding.right, bounding.top);
	}

	public bool Contains(Vector2 point)
	{
		return Contains(point.x, point.y);
	}

	public bool Contains(double x, double y)
	{
		return x >= left && x <= right && y >= bottom && y <= top;
	}

	public bool IntersectWith(Bounding bounding)
	{
		if (((bounding.left >= left - 5.0 && bounding.left <= right + 5.0) || (bounding.right >= left && bounding.right <= right) || (bounding.left <= left && bounding.right >= right)) && ((bottom >= bounding.bottom && bottom <= bounding.top) || (top >= bounding.bottom && top <= bounding.top) || (bottom <= bottom && top >= bounding.top)))
		{
			return true;
		}
		return false;
	}

	private bool ValueInRange(double value, double min, double max)
	{
		return value >= min && value <= max;
	}
}
