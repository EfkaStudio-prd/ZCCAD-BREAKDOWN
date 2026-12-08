using System;
using System.Collections.Generic;
using ClipperLib;

namespace MatterLib;

public static class GrahamScan
{
	protected internal enum Turn
	{
		Clockwise,
		CounterClockwise,
		Collinear
	}

	private class ᜀ
	{
		private IntPoint m_ᜀ;

		public ᜀ(IntPoint A_0)
		{
			this.m_ᜀ = A_0;
		}

		public int ᜀ(IntPoint A_0, IntPoint A_1)
		{
			switch (0)
			{
			}
			double num4 = default;
			double num5 = default;
			bool flag4 = default;
			bool flag3 = default;
			int result = default;
			bool flag2 = default;
			while (true)
			{
				bool flag = A_0.Equals(A_1);
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 7:
						if (flag)
						{
							num = 8;
							continue;
						}
						num4 = Math.Atan2(A_0.Y - this.m_ᜀ.Y, A_0.X - this.m_ᜀ.X);
						num5 = Math.Atan2(A_1.Y - this.m_ᜀ.Y, A_1.X - this.m_ᜀ.X);
						flag4 = num4 < num5;
						num = 9;
						continue;
					case 5:
						if (true)
						{
						}
						if (flag3)
						{
							num = 0;
							continue;
						}
						result = 1;
						num = 6;
						continue;
					case 11:
						result = 1;
						num = 10;
						continue;
					case 9:
						if (flag4)
						{
							num = 1;
							continue;
						}
						flag2 = num4 > num5;
						num = 3;
						continue;
					case 8:
						result = 0;
						num = 4;
						continue;
					case 0:
						result = -1;
						num = 2;
						continue;
					case 3:
						if (!flag2)
						{
							double num2 = Math.Sqrt((this.m_ᜀ.X - A_0.X) * (this.m_ᜀ.X - A_0.X) + (this.m_ᜀ.Y - A_0.Y) * (this.m_ᜀ.Y - A_0.Y));
							double num3 = Math.Sqrt((this.m_ᜀ.X - A_1.X) * (this.m_ᜀ.X - A_1.X) + (this.m_ᜀ.Y - A_1.Y) * (this.m_ᜀ.Y - A_1.Y));
							flag3 = num2 < num3;
							num = 5;
						}
						else
						{
							num = 11;
						}
						continue;
					case 1:
						result = -1;
						num = 12;
						continue;
					case 2:
					case 4:
					case 6:
					case 10:
					case 12:
						return result;
					}
					break;
				}
			}
		}
	}

	public static IList<IntPoint> GetConvexHull(List<IntPoint> points)
	{
		int a_ = 18;
		switch (0)
		{
		}
		bool flag2 = default;
		bool flag3 = default;
		int num2 = default;
		IntPoint intPoint2 = default;
		IntPoint intPoint = default;
		Stack<IntPoint> stack = default;
		Turn turn = default;
		IList<IntPoint> result = default;
		while (true)
		{
			IntPoint a_2 = ᜀ(points);
			ᜀ ᜀ2 = new ᜀ(a_2);
			points.Sort(ᜀ2.ᜀ);
			bool flag = points.Count < 3;
			int num = 14;
			while (true)
			{
				switch (num)
				{
				case 14:
					if (flag)
					{
						num = 2;
						continue;
					}
					flag2 = ᜁ(points);
					num = 9;
					continue;
				case 6:
					throw new ArgumentException(Vector3FloatEx.b("苠苢诤触蛨鿪췬賮菰雲铴菶鳸\udbfa鳼\udffe戀氂欄焆氈猊ⴌ朎搐缒礔㜖缘椚爜爞Ġ䀢䨤䬦䔨䈪䌬䨮倰䄲ᔴ䜶嘸刺匼䬾㉀", a_));
				case 3:
				case 11:
					flag3 = num2 < points.Count;
					num = 0;
					continue;
				case 0:
				{
					if (!flag3)
					{
						num = 4;
						continue;
					}
					intPoint2 = points[num2];
					intPoint = stack.Pop();
					IntPoint a_3 = stack.Peek();
					Turn turn2 = ᜀ(a_3, intPoint, intPoint2);
					Turn turn3 = turn2;
					turn = turn3;
					num = 12;
					continue;
				}
				case 9:
					if (flag2)
					{
						num = 6;
						continue;
					}
					stack = new Stack<IntPoint>();
					stack.Push(points[0]);
					stack.Push(points[1]);
					num2 = 2;
					num = 3;
					continue;
				case 4:
					stack.Push(points[0]);
					result = new List<IntPoint>(stack);
					num = 10;
					continue;
				case 12:
					switch (turn)
					{
					case Turn.Collinear:
						stack.Push(intPoint2);
						num = 7;
						break;
					case Turn.CounterClockwise:
						stack.Push(intPoint);
						stack.Push(intPoint2);
						if (true)
						{
						}
						num = 1;
						break;
					case Turn.Clockwise:
						num2--;
						num = 5;
						break;
					default:
						num = 8;
						break;
					}
					continue;
				case 2:
					throw new ArgumentException(Vector3FloatEx.b("苠苢诤쟦蛨藪臬雮퇰郲蟴鋶飸迺飼\udffe怀⌂昄栆月紊栌眎ㄐ笒怔笖甘㬚爜礞ĠဢԤ䠦嬨ପ䀬䀮䌰嘲ᔴ䈶圸刺䰼䨾⑀捂㕄⡆⁈╊㥌㱎", a_));
				case 1:
				case 5:
				case 7:
				case 13:
					num2++;
					num = 11;
					continue;
				case 8:
					num = 13;
					continue;
				case 10:
					return result;
				}
				break;
			}
		}
	}

	private static bool ᜁ(IList<IntPoint> A_0)
	{
		switch (0)
		{
		}
		IntPoint a_2 = default;
		IntPoint a_3 = default;
		int num2 = default;
		bool result = default;
		bool flag3 = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = A_0.Count < 2;
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (flag)
					{
						num = 4;
						continue;
					}
					a_2 = A_0[0];
					a_3 = A_0[1];
					num2 = 2;
					num = 2;
					continue;
				case 3:
					if (1 == 0)
					{
					}
					goto case 2;
				case 9:
					result = false;
					num = 10;
					continue;
				case 1:
					result = true;
					num = 8;
					continue;
				case 4:
					result = true;
					num = 7;
					continue;
				case 2:
					flag3 = num2 < A_0.Count;
					num = 6;
					continue;
				case 6:
				{
					if (!flag3)
					{
						num = 1;
						continue;
					}
					IntPoint a_ = A_0[num2];
					flag2 = ᜀ(a_2, a_3, a_) != Turn.Collinear;
					num = 0;
					continue;
				}
				case 0:
					if (!flag2)
					{
						num2++;
						num = 3;
					}
					else
					{
						num = 9;
					}
					continue;
				case 7:
				case 8:
				case 10:
					return result;
				}
				break;
			}
		}
	}

	private static IntPoint ᜀ(IList<IntPoint> A_0)
	{
		switch (0)
		{
		}
		IntPoint intPoint2 = default;
		IntPoint result = default;
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			IntPoint intPoint = A_0[0];
			int num = 1;
			int num2 = 9;
			while (true)
			{
				int num3;
				switch (num2)
				{
				case 3:
					num3 = 1;
					goto IL_0119;
				case 7:
					num2 = ((intPoint2.Y >= intPoint.Y) ? 8 : 3);
					continue;
				case 11:
					num2 = 6;
					continue;
				case 6:
					num3 = ((intPoint2.X < intPoint.X) ? 1 : 0);
					goto IL_0119;
				case 1:
					num3 = 0;
					goto IL_0119;
				case 0:
					result = intPoint;
					num2 = 4;
					continue;
				case 9:
				case 14:
					flag2 = num < A_0.Count;
					num2 = 13;
					continue;
				case 13:
					if (flag2)
					{
						intPoint2 = A_0[num];
						num2 = 7;
					}
					else
					{
						num2 = 0;
					}
					continue;
				case 2:
					if (flag)
					{
						num2 = 10;
						continue;
					}
					goto case 5;
				case 10:
					intPoint = intPoint2;
					num2 = 5;
					continue;
				case 5:
					if (true)
					{
					}
					num++;
					num2 = 14;
					continue;
				case 8:
					num2 = 12;
					continue;
				case 12:
					num2 = ((intPoint2.Y != intPoint.Y) ? 1 : 11);
					continue;
				case 4:
					{
						return result;
					}
					IL_0119:
					flag = (byte)num3 != 0;
					num2 = 2;
					continue;
				}
				break;
			}
		}
	}

	private static Turn ᜀ(IntPoint A_0, IntPoint A_1, IntPoint A_2)
	{
		switch (0)
		{
		}
		bool flag2 = default;
		Turn result = default;
		while (true)
		{
			long num = (A_1.X - A_0.X) * (A_2.Y - A_0.Y) - (A_1.Y - A_0.Y) * (A_2.X - A_0.X);
			bool flag = num > 0;
			int num2 = 6;
			while (true)
			{
				switch (num2)
				{
				case 6:
					if (flag)
					{
						num2 = 1;
						continue;
					}
					flag2 = num < 0;
					num2 = 0;
					continue;
				case 4:
					result = Turn.Clockwise;
					num2 = 3;
					continue;
				case 0:
					if (flag2)
					{
						num2 = 4;
						continue;
					}
					if (true)
					{
					}
					result = Turn.Collinear;
					num2 = 5;
					continue;
				case 1:
					result = Turn.CounterClockwise;
					num2 = 2;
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
}
