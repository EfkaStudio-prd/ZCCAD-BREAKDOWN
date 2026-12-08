using System.Collections.Generic;
using System.Drawing;
using LitMath;

namespace LitCAD;

public class CombinateData
{
	public List<Vector2> _vertices = new List<Vector2>();

	public List<double> knot = new List<double>();

	public int PointTyte;

	public double radius;

	public double startAngle;

	public double endAngle;

	public double width;

	public double heighth;

	public int nStartP;

	public bool _closed;

	public Color mColor;

	public int nDYIndex;

	public bool IndividualPoints;
}
