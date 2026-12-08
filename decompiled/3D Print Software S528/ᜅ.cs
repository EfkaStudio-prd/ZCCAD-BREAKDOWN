using System;
using LitCAD.DatabaseServices;
using LitMath;

internal static class ᜅ
{
	internal static bool ᜀ(Vector2 A_0, Rectangle2 A_1)
	{
		switch (0)
		{
		}
		bool result = default;
		bool flag = default;
		while (true)
		{
			Vector2 leftBottom = A_1.leftBottom;
			Vector2 rightTop = A_1.rightTop;
			int num = 5;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 5:
					if (A_0.x >= leftBottom.x)
					{
						num = 8;
						continue;
					}
					goto IL_00e8;
				case 10:
					if (true)
					{
					}
					num = 9;
					continue;
				case 9:
					if (A_0.y >= leftBottom.y)
					{
						num = 0;
						continue;
					}
					goto IL_00e8;
				case 0:
					num = 4;
					continue;
				case 4:
					num2 = ((A_0.y <= rightTop.y) ? 1 : 0);
					goto IL_0122;
				case 11:
					result = true;
					num = 1;
					continue;
				case 6:
					num2 = 0;
					goto IL_0122;
				case 8:
					num = 2;
					continue;
				case 2:
					if (A_0.x <= rightTop.x)
					{
						num = 10;
						continue;
					}
					goto IL_00e8;
				case 3:
					if (!flag)
					{
						result = false;
						num = 7;
					}
					else
					{
						num = 11;
					}
					continue;
				case 1:
				case 7:
					{
						return result;
					}
					IL_00e8:
					num = 6;
					continue;
					IL_0122:
					flag = (byte)num2 != 0;
					num = 3;
					continue;
				}
				break;
			}
		}
	}

	internal static bool ᜀ(Bounding A_0, Circle A_1)
	{
		switch (0)
		{
		}
		bool result = default;
		double right = default;
		double bottom = default;
		double left = default;
		double top = default;
		while (true)
		{
			Vector2 vector = new Vector2(Math.Max(A_0.left, Math.Min(A_1.center.x, A_0.right)), Math.Max(A_0.bottom, Math.Min(A_1.center.y, A_0.top)));
			bool flag = Vector2.Distance(vector, A_1.center) <= A_1.radius;
			int num = 11;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 11:
					if (flag)
					{
						num = 10;
						continue;
					}
					result = false;
					num = 1;
					continue;
				case 8:
					if (true)
					{
					}
					num2 = 1;
					goto IL_01c4;
				case 9:
					num = 7;
					continue;
				case 7:
					num2 = ((Vector2.Distance(new Vector2(right, bottom), A_1.center) >= A_1.radius) ? 1 : 0);
					goto IL_01c4;
				case 0:
					num = 5;
					continue;
				case 5:
					if (!(Vector2.Distance(new Vector2(left, bottom), A_1.center) >= A_1.radius))
					{
						num = 3;
						continue;
					}
					goto IL_00d0;
				case 10:
					left = A_0.left;
					right = A_0.right;
					top = A_0.top;
					bottom = A_0.bottom;
					num = 2;
					continue;
				case 2:
					if (!(Vector2.Distance(new Vector2(left, top), A_1.center) >= A_1.radius))
					{
						num = 0;
						continue;
					}
					goto IL_00d0;
				case 3:
					num = 4;
					continue;
				case 4:
					if (!(Vector2.Distance(new Vector2(right, top), A_1.center) >= A_1.radius))
					{
						num = 9;
						continue;
					}
					goto IL_00d0;
				case 1:
				case 6:
					{
						return result;
					}
					IL_01c4:
					result = (byte)num2 != 0;
					num = 6;
					continue;
					IL_00d0:
					num = 8;
					continue;
				}
				break;
			}
		}
	}

	internal static bool ᜀ(double A_0, double A_1, double A_2)
	{
		bool result = default;
		while (true)
		{
			int num = 3;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 3:
					num = ((A_0 >= A_1) ? 4 : 0);
					continue;
				case 4:
					num = 1;
					continue;
				case 1:
					num2 = ((A_0 <= A_2) ? 1 : 0);
					goto IL_004f;
				case 0:
					num2 = 0;
					goto IL_004f;
				case 2:
					{
						return result;
					}
					IL_004f:
					result = (byte)num2 != 0;
					if (true)
					{
					}
					num = 2;
					continue;
				}
				break;
			}
		}
	}

	internal static double ᜀ(double A_0)
	{
		double result = default;
		while (true)
		{
			double num = A_0 % 6.2831852;
			bool flag = num < 0.0;
			int num2 = 2;
			while (true)
			{
				switch (num2)
				{
				case 2:
					if (flag)
					{
						num2 = 1;
						continue;
					}
					goto case 3;
				case 3:
					result = num;
					num2 = 0;
					continue;
				case 1:
					num += 6.2831852;
					if (true)
					{
					}
					num2 = 3;
					continue;
				case 0:
					return result;
				}
				break;
			}
		}
	}

	internal static Matrix3 ᜀ(Line2 A_0, double A_1)
	{
		Vector2 direction = A_0.direction;
		Matrix3 matrix = Matrix3.Translate(-A_0.startPoint);
		double num = Vector2.SignedAngle(direction, new Vector2(1.0));
		Matrix3 matrix2 = Matrix3.Rotate(0.0 - num);
		Matrix3 matrix3 = new Matrix3(Math.Cos(A_1 * Math.PI / 180.0), Math.Sin(A_1 * Math.PI / 180.0), 0.0, 0.0 - Math.Sin(A_1 * Math.PI / 180.0), Math.Cos(A_1 * Math.PI / 180.0), 0.0, 0.0, 0.0, 1.0);
		Matrix3 matrix4 = Matrix3.Rotate(0.0 - num);
		Matrix3 matrix5 = Matrix3.Translate(A_0.startPoint);
		Matrix3 result = matrix5 * matrix3 * matrix;
		if (true)
		{
		}
		return result;
	}

	internal static Matrix3 ᜁ(Line2 A_0)
	{
		if (true)
		{
		}
		Vector2 direction = A_0.direction;
		Matrix3 matrix = Matrix3.Translate(-A_0.startPoint);
		double num = Vector2.SignedAngle(direction, new Vector2(1.0));
		Matrix3 result = Matrix3.Rotate(0.0 - num);
		Matrix3 matrix2 = new Matrix3(1.0, 0.0, 0.0, 0.0, -1.0, 0.0, 0.0, 0.0, 1.0);
		Matrix3 matrix3 = Matrix3.Rotate(0.0 - num);
		Matrix3 matrix4 = Matrix3.Translate(A_0.startPoint);
		return result;
	}

	internal static Matrix3 ᜀ(Line2 A_0)
	{
		if (true)
		{
		}
		Vector2 direction = A_0.direction;
		Matrix3 matrix = Matrix3.Translate(-A_0.startPoint);
		double num = Vector2.SignedAngle(direction, new Vector2(1.0));
		Matrix3 matrix2 = Matrix3.Rotate(num);
		Matrix3 matrix3 = new Matrix3(1.0, 0.0, 0.0, 0.0, -1.0, 0.0, 0.0, 0.0, 1.0);
		Matrix3 matrix4 = Matrix3.Rotate(0.0 - num);
		Matrix3 matrix5 = Matrix3.Translate(A_0.startPoint);
		return matrix5 * matrix4 * matrix3 * matrix2 * matrix;
	}
}
