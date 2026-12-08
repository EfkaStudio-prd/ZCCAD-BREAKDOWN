using System;

namespace LitMath;

public struct Rectangle2
{
	public Vector2 location;

	public double width;

	public double height;

	public Vector2 leftBottom => location;

	public Vector2 leftTop => new Vector2(location.x, location.y + height);

	public Vector2 rightTop => new Vector2(location.x + width, location.y + height);

	public Vector2 rightBottom => new Vector2(location.x + width, location.y);

	public Rectangle2(Vector2 location, double width, double height)
	{
		this.location = location;
		this.width = width;
		this.height = height;
	}

	public Rectangle2(Vector2 point1, Vector2 point2)
	{
		double x = ((point1.x < point2.x) ? point1.x : point2.x);
		double y = ((point1.y < point2.y) ? point1.y : point2.y);
		location = new Vector2(x, y);
		width = Math.Abs(point2.x - point1.x);
		height = Math.Abs(point2.y - point1.y);
	}

	public override string ToString()
	{
		return $"Rectangle2(({location.x}, {location.y}), {width}, {height})";
	}
}
