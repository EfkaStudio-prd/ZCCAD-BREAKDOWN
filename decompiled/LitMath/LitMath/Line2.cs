namespace LitMath;

public struct Line2(Vector2 startPnt, Vector2 endPnt)
{
	public Vector2 startPoint = startPnt;

	public Vector2 endPoint = endPnt;

	public Vector2 centerPoint => new Vector2((startPoint.x + endPoint.x) / 2.0, (startPoint.y + endPoint.y) / 2.0);

	public Vector2 direction => (endPoint - startPoint).normalized;

	public double length => (endPoint - startPoint).length;

	public override string ToString()
	{
		return $"Line2(({startPoint.x}, {startPoint.y}), ({endPoint.x}, {endPoint.y})";
	}

	public static bool Intersect(Line2 line1st, Line2 line2nd, ref Vector2 intersection)
	{
		Vector2 vector = line1st.startPoint;
		Vector2 vector2 = line1st.endPoint - line1st.startPoint;
		Vector2 vector3 = line2nd.startPoint;
		Vector2 b = line2nd.endPoint - line2nd.startPoint;
		double num = Vector2.Cross(vector2, b);
		if (!Utils.IsEqualZero(num))
		{
			double num2 = Vector2.Cross(vector3 - vector, b) / num;
			double num3 = Vector2.Cross(vector3 - vector, vector2) / num;
			if (num2 >= 0.0 && num2 <= 1.0 && num3 >= 0.0 && num3 <= 1.0)
			{
				intersection = vector + num2 * vector2;
				return true;
			}
		}
		return false;
	}
}
