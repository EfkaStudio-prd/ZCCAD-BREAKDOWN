using System;

namespace MatterLib;

public static class MathHelper
{
	public const double Pi = 3.1415927410125732;

	public const double Tau = 6.2831854820251465;

	public const double PiOver2 = 1.5707963705062866;

	public const double PiOver3 = 1.0471975803375244;

	public const double PiOver4 = 0.7853981852531433;

	public const double PiOver6 = 0.5235987901687622;

	public const double TwoPi = 6.2831854820251465;

	public const double ThreePiOver2 = 4.71238911151886;

	public const double E = 2.7182817459106445;

	public const double Log10E = 0.4342944920063019;

	public const double Log2E = 1.4426950216293335;

	public static int FirstPowerTowGreaterThanOrEqualTo(int n)
	{
		int result = default;
		bool flag = default;
		while (true)
		{
			int num = 1;
			int num2 = 0;
			while (true)
			{
				switch (num2)
				{
				case 0:
					if (1 == 0)
					{
					}
					goto case 2;
				case 1:
					result = num;
					num2 = 3;
					continue;
				case 2:
					flag = num < n;
					num2 = 4;
					continue;
				case 4:
					if (!flag)
					{
						num2 = 1;
						continue;
					}
					num <<= 1;
					num2 = 2;
					continue;
				case 3:
					return result;
				}
				break;
			}
		}
	}

	public static long NextPowerOfTwo(long n)
	{
		int a_ = 5;
		long result = default;
		while (true)
		{
			bool flag = n < 0;
			if (true)
			{
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 2;
						continue;
					}
					result = (long)Math.Pow(2.0, Math.Ceiling(Math.Log(n, 2.0)));
					num = 0;
					continue;
				case 2:
					throw new ArgumentOutOfRangeException(Vector3FloatEx.b("뫓", a_), Vector3FloatEx.b("駓ꏕꯗ껙ﳛ볝藟싡铣觥鯧菩飫蟭蛯韱\udaf3", a_));
				case 0:
					return result;
				}
				break;
			}
		}
	}

	public static int NextPowerOfTwo(int n)
	{
		int a_ = 11;
		int result = default;
		while (true)
		{
			bool flag = n < 0;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 0;
						continue;
					}
					result = (int)Math.Pow(2.0, Math.Ceiling(Math.Log(n, 2.0)));
					num = 2;
					continue;
				case 2:
					if (true)
					{
					}
					return result;
				case 0:
					throw new ArgumentOutOfRangeException(Vector3FloatEx.b("듙", a_), Vector3FloatEx.b("韙\ua9db귝铟싡蛣菥죧髩菫鷭駯蛱鷳胵鷷퓹", a_));
				}
				break;
			}
		}
	}

	public static double Clamp(double test, double min, double max)
	{
		bool flag2 = default;
		double result = default;
		while (true)
		{
			bool flag = test < min;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 6;
						continue;
					}
					flag2 = test > max;
					num = 4;
					continue;
				case 0:
					result = max;
					num = 3;
					continue;
				case 4:
					if (flag2)
					{
						num = 0;
						continue;
					}
					if (true)
					{
					}
					result = test;
					num = 2;
					continue;
				case 6:
					result = min;
					num = 5;
					continue;
				case 2:
				case 3:
				case 5:
					return result;
				}
				break;
			}
		}
	}

	public static float NextPowerOfTwo(float n)
	{
		int a_ = 16;
		float result = default;
		while (true)
		{
			bool flag = n < 0f;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 2;
						continue;
					}
					result = (float)Math.Pow(2.0, Math.Ceiling(Math.Log(n, 2.0)));
					if (true)
					{
					}
					num = 0;
					continue;
				case 2:
					throw new ArgumentOutOfRangeException(Vector3FloatEx.b("뇞", a_), Vector3FloatEx.b("鋞铠郢釤쟦诨軪췬鿮黰胲鳴菶郸跺飼퇾", a_));
				case 0:
					return result;
				}
				break;
			}
		}
	}

	public static double NextPowerOfTwo(double n)
	{
		int a_ = 3;
		double result = default;
		while (true)
		{
			bool flag = n < 0.0;
			if (true)
			{
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 2;
						continue;
					}
					result = Math.Pow(2.0, Math.Ceiling(Math.Log(n, 2.0)));
					num = 0;
					continue;
				case 2:
					throw new ArgumentOutOfRangeException(Vector3FloatEx.b("병", a_), Vector3FloatEx.b("鿑ꇓꗕ곗龎뻛믝샟鋡诣闥臧黩藫飭闯\udcf1", a_));
				case 0:
					return result;
				}
				break;
			}
		}
	}

	public static long Factorial(int n)
	{
		long result = default;
		bool flag = default;
		while (true)
		{
			long num = 1L;
			int num2 = 3;
			while (true)
			{
				switch (num2)
				{
				case 3:
					if (1 == 0)
					{
					}
					goto case 2;
				case 1:
					result = num;
					num2 = 4;
					continue;
				case 2:
					flag = n > 1;
					num2 = 0;
					continue;
				case 0:
					if (!flag)
					{
						num2 = 1;
						continue;
					}
					num *= n;
					n--;
					num2 = 2;
					continue;
				case 4:
					return result;
				}
				break;
			}
		}
	}

	public static long BinomialCoefficient(int n, int k)
	{
		long result = Factorial(n) / (Factorial(k) * Factorial(n - k));
		if (true)
		{
		}
		return result;
	}

	public static double Range0ToTau(double Value)
	{
		int a_ = 11;
		switch (0)
		{
		}
		bool flag3 = default;
		bool flag2 = default;
		double result = default;
		while (true)
		{
			bool flag = Value < 0.0;
			int num = 1;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 2;
						continue;
					}
					goto case 3;
				case 11:
					throw new Exception(Vector3FloatEx.b("賙뷛닝闟蟡쓣\ud8e5헧쫩\udceb컭훯퓱퓳ꃵ駷雹觻鯽\u20ff㸁㤃★將欉礋", a_));
				case 0:
					num = 8;
					continue;
				case 8:
					num = ((Value < 0.0) ? 4 : 9);
					continue;
				case 2:
					Value += 6.2831854820251465;
					num = 3;
					continue;
				case 3:
					flag3 = Value - 6.2831854820251465 > 1E-05;
					num = 5;
					continue;
				case 5:
					if (flag3)
					{
						num = 6;
						continue;
					}
					goto case 0;
				case 6:
				{
					int num3 = (int)(Value / 6.2831854820251465);
					Value -= 6.2831854820251465 * (double)num3;
					num = 0;
					continue;
				}
				case 9:
					num = 10;
					continue;
				case 10:
					num2 = ((Value > 6.2831854820251465) ? 1 : 0);
					goto IL_0173;
				case 12:
					if (!flag2)
					{
						if (true)
						{
						}
						result = Value;
						num = 7;
					}
					else
					{
						num = 11;
					}
					continue;
				case 4:
					num2 = 1;
					goto IL_0173;
				case 7:
					{
						return result;
					}
					IL_0173:
					flag2 = (byte)num2 != 0;
					num = 12;
					continue;
				}
				break;
			}
		}
	}

	public static double GetDeltaAngle(double StartAngle, double EndAngle)
	{
		int a_ = 1;
		switch (0)
		{
		}
		bool flag4 = default;
		bool flag3 = default;
		double num2 = default;
		bool flag2 = default;
		double result = default;
		while (true)
		{
			bool flag = StartAngle != Range0ToTau(StartAngle);
			int num = 10;
			while (true)
			{
				switch (num)
				{
				case 10:
					if (flag)
					{
						num = 1;
						continue;
					}
					flag4 = EndAngle != Range0ToTau(EndAngle);
					num = 0;
					continue;
				case 8:
					flag3 = num2 < -6.2831854820251465;
					num = 4;
					continue;
				case 4:
					if (flag3)
					{
						num = 6;
						continue;
					}
					goto case 2;
				case 3:
					num2 -= 6.2831854820251465;
					num = 8;
					continue;
				case 0:
					if (flag4)
					{
						num = 5;
						continue;
					}
					if (true)
					{
					}
					num2 = EndAngle - StartAngle;
					flag2 = num2 > 6.2831854820251465;
					num = 7;
					continue;
				case 2:
					result = num2;
					num = 9;
					continue;
				case 1:
					throw new Exception(Vector3FloatEx.b("菏ꛑ뗓ꓕ곗鯙닛망賟蟡쓣쟥헧쫩뻫迭黯闱釳웵곷闹ꣻ鿽痿⨁圃爅椇砉砋伍縏甑砓猕ㄗ", a_));
				case 6:
					num2 += 6.2831854820251465;
					num = 2;
					continue;
				case 7:
					if (flag2)
					{
						num = 3;
						continue;
					}
					goto case 8;
				case 5:
					throw new Exception(Vector3FloatEx.b("闏병냓韕뛗뷙냛믝샟쏡\ud9e3웥뫧诩苫觭闯싱ꃳ駵곷鯹觻훽䗿氁怃䜅昇洉怋欍㤏", a_));
				case 9:
					return result;
				}
				break;
			}
		}
	}

	public static double DegreesToRadians(double degrees)
	{
		return degrees * (Math.PI / 180.0);
	}

	public static double RadiansToDegrees(double radians)
	{
		return radians * (180.0 / Math.PI);
	}

	public static double InchesToMm(double inches)
	{
		return inches * 25.4;
	}

	public static void Swap(ref double a, ref double b)
	{
		if (true)
		{
		}
		double num = a;
		a = b;
		b = num;
	}

	public static void Swap(ref float a, ref float b)
	{
		if (true)
		{
		}
		float num = a;
		a = b;
		b = num;
	}

	public static bool AlmostEqual(double a, double b, double differenceAllowed)
	{
		bool result = default;
		bool flag = default;
		while (true)
		{
			int num = 5;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 5:
					if (a > b - differenceAllowed)
					{
						if (true)
						{
						}
						num = 4;
					}
					else
					{
						num = 3;
					}
					continue;
				case 2:
					result = true;
					num = 1;
					continue;
				case 3:
					num2 = 0;
					goto IL_007d;
				case 4:
					num = 7;
					continue;
				case 7:
					num2 = ((a < b + differenceAllowed) ? 1 : 0);
					goto IL_007d;
				case 6:
					if (!flag)
					{
						result = false;
						num = 0;
					}
					else
					{
						num = 2;
					}
					continue;
				case 0:
				case 1:
					{
						return result;
					}
					IL_007d:
					flag = (byte)num2 != 0;
					num = 6;
					continue;
				}
				break;
			}
		}
	}
}
