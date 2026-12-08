using System;

namespace LitCAD.DatabaseServices;

internal class MathUtils
{
	internal static double NormalizeRadianAngle(double angleInRadian)
	{
		double num = angleInRadian % (Math.PI * 2.0);
		if (num < 0.0)
		{
			num += Math.PI * 2.0;
		}
		return num;
	}
}
