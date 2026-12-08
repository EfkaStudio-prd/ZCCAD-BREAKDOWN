using System;
using ClipperLib;

namespace MatterLib;

public class PointMatrix
{
	public double[] matrix = new double[4];

	public PointMatrix()
	{
		matrix[0] = 1.0;
		matrix[1] = 0.0;
		matrix[2] = 0.0;
		matrix[3] = 1.0;
	}

	public PointMatrix(double rotation)
	{
		rotation = rotation / 180.0 * Math.PI;
		matrix[0] = Math.Cos(rotation);
		matrix[1] = 0.0 - Math.Sin(rotation);
		matrix[2] = 0.0 - matrix[1];
		matrix[3] = matrix[0];
	}

	public PointMatrix(IntPoint p)
	{
		matrix[0] = p.X;
		matrix[1] = p.Y;
		double num = Math.Sqrt(matrix[0] * matrix[0] + matrix[1] * matrix[1]);
		matrix[0] /= num;
		matrix[1] /= num;
		matrix[2] = 0.0 - matrix[1];
		matrix[3] = matrix[0];
	}

	public IntPoint apply(IntPoint p)
	{
		if (true)
		{
		}
		IntPoint result = new IntPoint((double)p.X * matrix[0] + (double)p.Y * matrix[1], (double)p.X * matrix[2] + (double)p.Y * matrix[3]);
		result.Width = p.Width;
		result.Speed = p.Speed;
		return result;
	}

	public IntPoint unapply(IntPoint p)
	{
		if (true)
		{
		}
		IntPoint result = new IntPoint((double)p.X * matrix[0] + (double)p.Y * matrix[2], (double)p.X * matrix[1] + (double)p.Y * matrix[3]);
		result.Width = p.Width;
		result.Speed = p.Speed;
		return result;
	}
}
