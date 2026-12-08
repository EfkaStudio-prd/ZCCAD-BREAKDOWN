using System;

namespace LitMath;

public struct Circle2
{
	public Vector2 center;

	public double radius;

	public double diameter => radius * 2.0;

	public Circle2(Vector2 center, double radius)
	{
		this.center = center;
		this.radius = radius;
	}

	public override string ToString()
	{
		return $"Circle2(({center.x}, {center.y}), {radius})";
	}

	public static Circle2 From3Points(Vector2 pnt1, Vector2 pnt2, Vector2 pnt3)
	{
		Circle2 result = default;
		double num = pnt1.x - pnt2.x;
		double num2 = pnt1.y - pnt2.y;
		double num3 = pnt1.x - pnt3.x;
		double num4 = pnt1.y - pnt3.y;
		double num5 = (pnt1.x * pnt1.x - pnt2.x * pnt2.x + pnt1.y * pnt1.y - pnt2.y * pnt2.y) / 2.0;
		double num6 = (pnt1.x * pnt1.x - pnt3.x * pnt3.x + pnt1.y * pnt1.y - pnt3.y * pnt3.y) / 2.0;
		double num7 = num2 * num3 - num * num4;
		if (Math.Abs(num7) < 1E-05)
		{
			result.center = new Vector2(0.0, 0.0);
			result.radius = -1.0;
		}
		result.center.x = (0.0 - (num4 * num5 - num2 * num6)) / num7;
		result.center.y = (0.0 - (num * num6 - num3 * num5)) / num7;
		result.radius = Math.Sqrt((pnt1.x - result.center.x) * (pnt1.x - result.center.x) + (pnt1.y - result.center.y) * (pnt1.y - result.center.y));
		return result;
	}
}
