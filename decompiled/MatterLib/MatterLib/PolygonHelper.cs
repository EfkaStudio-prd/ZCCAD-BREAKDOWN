using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using ClipperLib;

namespace MatterLib;

public static class PolygonHelper
{
	public struct CandidatePoint
	{
		internal IntPoint ᜀ;

		internal double ᜁ;

		internal int ᜂ;

		internal CandidatePoint(double A_0, int A_1, IntPoint A_2)
		{
			ᜂ = A_1;
			ᜁ = A_0;
			ᜀ = A_2;
		}
	}

	public class CandidateGroup : List<CandidatePoint>
	{
		[CompilerGenerated]
		private sealed class ᜀ
		{
			public IntPoint? ᜀ;

			internal int ᜁ(CandidatePoint A_0, CandidatePoint A_1)
			{
				if (true)
				{
				}
				long value = (A_0.ᜀ - ᜀ.Value).LengthSquared();
				return (A_1.ᜀ - ᜀ.Value).LengthSquared().CompareTo(value);
			}
		}

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double m_ᜀ;

		public double SameDelta
		{
			[CompilerGenerated]
			get
			{
				return this.m_ᜀ;
			}
			[CompilerGenerated]
			set
			{
				this.m_ᜀ = value;
			}
		}

		public CandidateGroup(double sameDelta)
		{
			SameDelta = sameDelta;
		}

		public int GetBestIndex(IntPoint? startPosition)
		{
			switch (0)
			{
			}
			int ᜂ = default;
			while (true)
			{
				bool flag = base[Count - 1].ᜁ > 0.0;
				bool flag2 = !startPosition.HasValue;
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 4:
						if (flag2)
						{
							if (true)
							{
							}
							num = 2;
							continue;
						}
						Sort((CandidatePoint A_0, CandidatePoint A_1) =>
						{
							if (true)
							{
							}
							long value = (A_0.ᜀ - startPosition.Value).LengthSquared();
							return (A_1.ᜀ - startPosition.Value).LengthSquared().CompareTo(value);
						});
						num = 0;
						continue;
					case 2:
						num = 5;
						continue;
					case 5:
						Sort((CandidatePoint A_0, CandidatePoint A_1) =>
						{
							int result = default;
							while (true)
							{
								bool flag3 = A_0.ᜀ.Y == A_1.ᜀ.Y;
								if (true)
								{
								}
								int num2 = 1;
								while (true)
								{
									switch (num2)
									{
									case 1:
										if (flag3)
										{
											num2 = 0;
										}
										else
										{
											result = A_0.ᜀ.Y.CompareTo(A_1.ᜀ.Y);
											num2 = 2;
										}
										continue;
									case 0:
										result = A_1.ᜀ.X.CompareTo(A_0.ᜀ.X);
										num2 = 3;
										continue;
									case 2:
									case 3:
										return result;
									}
									break;
								}
							}
						});
						num = 1;
						continue;
					case 0:
					case 1:
						ᜂ = base[Count - 1].ᜂ;
						num = 3;
						continue;
					case 3:
						return ᜂ;
					}
					break;
				}
			}
		}

		public void ConditionalAdd(CandidatePoint point)
		{
			switch (0)
			{
			}
			bool flag6 = default;
			int num2 = default;
			bool flag = default;
			int num4 = default;
			bool flag5 = default;
			bool flag2 = default;
			bool flag4 = default;
			bool flag3 = default;
			while (true)
			{
				int num = 12;
				while (true)
				{
					int num3;
					switch (num)
					{
					case 12:
						if (Count != 0)
						{
							num = 21;
							continue;
						}
						goto IL_00ad;
					case 27:
						num3 = 1;
						goto IL_0213;
					case 2:
					case 13:
						flag6 = num2 < Count;
						num = 17;
						continue;
					case 17:
						if (!flag6)
						{
							num = 18;
							continue;
						}
						flag = Math.Abs(point.ᜁ) >= Math.Abs(base[num2].ᜁ);
						num = 26;
						continue;
					case 4:
						num = 16;
						continue;
					case 16:
						num3 = ((Math.Abs(point.ᜁ) >= Math.Abs(base[0].ᜁ) - SameDelta) ? 1 : 0);
						goto IL_0213;
					case 9:
						num4 = Count - 1;
						num = 22;
						continue;
					case 23:
						num2 = 0;
						num = 13;
						continue;
					case 20:
						num = ((!flag5) ? 11 : 25);
						continue;
					case 18:
						Add(point);
						num = 0;
						continue;
					case 5:
						Insert(num2, point);
						num = 10;
						continue;
					case 10:
						return;
					case 19:
						if (flag2)
						{
							num = 9;
							continue;
						}
						return;
					case 15:
					case 22:
						flag4 = num4 >= 0;
						num = 8;
						continue;
					case 8:
						if (flag4)
						{
							flag5 = Math.Abs(base[num4].ᜁ) + SameDelta < Math.Abs(point.ᜁ);
							if (true)
							{
							}
							num = 20;
						}
						else
						{
							num = 7;
						}
						continue;
					case 7:
					case 11:
						flag3 = Count > 0;
						num = 14;
						continue;
					case 14:
						if (!flag3)
						{
							Add(point);
							num = 1;
						}
						else
						{
							num = 23;
						}
						continue;
					case 21:
						num = 3;
						continue;
					case 3:
						if (!(Math.Abs(point.ᜁ) >= Math.Abs(base[Count - 1].ᜁ)))
						{
							num = 4;
							continue;
						}
						goto IL_00ad;
					case 0:
					case 1:
						num = 6;
						continue;
					case 6:
						return;
					case 24:
						num4--;
						num = 15;
						continue;
					case 25:
						RemoveAt(num4);
						num = 24;
						continue;
					case 26:
						{
							if (!flag)
							{
								num2++;
								num = 2;
							}
							else
							{
								num = 5;
							}
							continue;
						}
						IL_0213:
						flag2 = (byte)num3 != 0;
						num = 19;
						continue;
						IL_00ad:
						num = 27;
						continue;
					}
					break;
				}
			}
		}
	}

	public class IntPointSorterYX : IComparer<IntPoint>
	{
		public virtual int Compare(IntPoint a, IntPoint b)
		{
			int result = default;
			while (true)
			{
				bool flag = a.Y == b.Y;
				if (true)
				{
				}
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (flag)
						{
							num = 3;
							continue;
						}
						result = a.Y.CompareTo(b.Y);
						num = 1;
						continue;
					case 3:
						result = a.X.CompareTo(b.X);
						num = 2;
						continue;
					case 1:
					case 2:
						return result;
					}
					break;
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class ᜀ
	{
		public long ᜀ;

		internal bool ᜄ(double A_0)
		{
			return A_0 < (double)(-ᜀ / 2);
		}

		internal bool ᜁ(double A_0)
		{
			return A_0 > (double)(ᜀ * 2);
		}

		internal bool ᜂ(double A_0)
		{
			return A_0 < (double)(-ᜀ / 8);
		}

		internal bool ᜃ(double A_0)
		{
			return A_0 < (double)(-ᜀ / 32);
		}
	}

	public static IntPoint CenterOfMass(this List<IntPoint> polygon)
	{
		switch (0)
		{
		}
		IntPoint result = default;
		bool flag = default;
		while (true)
		{
			IntPoint intPoint = default;
			int num = 0;
			if (true)
			{
			}
			int num2 = 3;
			while (true)
			{
				switch (num2)
				{
				case 4:
					intPoint /= (long)polygon.Count;
					result = intPoint;
					num2 = 2;
					continue;
				case 1:
				case 3:
					flag = num < polygon.Count;
					num2 = 0;
					continue;
				case 0:
					if (!flag)
					{
						num2 = 4;
						continue;
					}
					intPoint += polygon[num];
					num++;
					num2 = 1;
					continue;
				case 2:
					return result;
				}
				break;
			}
		}
	}

	public static List<IntPoint> CreateConvexHull(this List<IntPoint> inPolygon)
	{
		return new List<IntPoint>(GrahamScan.GetConvexHull(inPolygon));
	}

	private static void ᜀ(List<IntPoint> A_0, long A_1, CandidateGroup A_2, Func<double, bool> A_3)
	{
		switch (0)
		{
		}
		List<Vector2> list = default;
		int count = default;
		int num3 = default;
		bool flag2 = default;
		bool flag = default;
		double num2 = default;
		IntPoint a_ = default;
		while (true)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 5:
					list = A_0.Select((IntPoint intPoint) => new Vector2(intPoint.X, intPoint.Y)).ToList();
					count = A_0.Count;
					num3 = 0;
					num = 1;
					continue;
				case 4:
					num3++;
					if (true)
					{
					}
					num = 2;
					continue;
				case 0:
					if (flag2)
					{
						num = 7;
						continue;
					}
					goto case 4;
				case 1:
				case 2:
					flag = num3 < count;
					num = 6;
					continue;
				case 6:
					if (flag)
					{
						Vector2 vector = list[num3];
						Vector2 prevPoint = list[(count + num3 - 1) % count];
						Vector2 nextPoint = list[(count + num3 + 1) % count];
						double turnAmount = vector.GetTurnAmount(prevPoint, nextPoint);
						double num4 = list.LengthTo(num3);
						Vector2 positionAt = list.GetPositionAt(num4 - (double)A_1);
						Vector2 positionAt2 = list.GetPositionAt(num4 + (double)A_1);
						double turnAmount2 = vector.GetTurnAmount(positionAt, positionAt2);
						Vector2 perpendicularRight = (positionAt2 - positionAt).GetNormal().GetPerpendicularRight();
						num2 = Vector2.Dot(perpendicularRight, vector - positionAt);
						a_ = A_0[num3];
						flag2 = A_3(num2);
						num = 0;
					}
					else
					{
						num = 3;
					}
					continue;
				case 3:
					return;
				case 7:
					A_2.ConditionalAdd(new CandidatePoint(num2, num3, a_));
					num = 4;
					continue;
				}
				break;
			}
		}
	}

	public static int GetCenteredInBackIndex(this List<IntPoint> inputPolygon, out IntPoint polygonCenter)
	{
		switch (0)
		{
		}
		double deltaAngle = default;
		bool flag3 = default;
		int result = default;
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			polygonCenter = default;
			polygonCenter = inputPolygon.GetBounds().Center;
			int count = inputPolygon.Count;
			double num = double.MaxValue;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			while (true)
			{
				switch (num4)
				{
				case 6:
					num3++;
					num4 = 7;
					continue;
				case 3:
					num2 = num3;
					num = Math.Abs(deltaAngle);
					flag3 = deltaAngle == 0.0;
					num4 = 5;
					continue;
				case 5:
					num4 = (flag3 ? 8 : 6);
					continue;
				case 2:
				case 10:
					result = num2;
					num4 = 9;
					continue;
				case 4:
					if (flag2)
					{
						num4 = 3;
						continue;
					}
					goto case 6;
				case 0:
				case 7:
					flag = num3 < count;
					num4 = 1;
					continue;
				case 1:
					if (true)
					{
					}
					if (flag)
					{
						IntPoint intPoint = inputPolygon[num3] - polygonCenter;
						deltaAngle = MathHelper.GetDeltaAngle(MathHelper.Range0ToTau(Math.Atan2(intPoint.Y, intPoint.X)), Math.PI / 2.0);
						flag2 = Math.Abs(deltaAngle) < num;
						num4 = 4;
					}
					else
					{
						num4 = 10;
					}
					continue;
				case 8:
					num4 = 2;
					continue;
				case 9:
					return result;
				}
				break;
			}
		}
	}

	public static int FindGreatestTurnIndex(this List<IntPoint> inputPolygon, int layerIndex = 0, long extrusionWidth_um = 3L, SEAM_PLACEMENT seamPlacement = SEAM_PLACEMENT.FURTHEST_BACK, IntPoint? startPosition = null)
	{
		switch (0)
		{
		}
		CandidateGroup candidateGroup = default;
		CandidateGroup candidateGroup2 = default;
		bool flag3 = default;
		IntPoint intPoint2 = default;
		int num2 = default;
		int num4 = default;
		bool flag7 = default;
		IntPoint intPoint = default;
		bool hasValue = default;
		int result = default;
		bool flag10 = default;
		bool flag9 = default;
		bool flag6 = default;
		bool flag8 = default;
		bool flag2 = default;
		SEAM_PLACEMENT sEAM_PLACEMENT = default;
		bool flag5 = default;
		bool flag4 = default;
		while (true)
		{
			int count = inputPolygon.Count;
			bool flag = seamPlacement == SEAM_PLACEMENT.ALWAYS_CENTERED_IN_BACK;
			int num = 12;
			while (true)
			{
				int num3;
				IntPoint polygonCenter;
				switch (num)
				{
				case 12:
					if (flag)
					{
						num = 25;
						continue;
					}
					candidateGroup = new CandidateGroup(extrusionWidth_um);
					candidateGroup2 = new CandidateGroup(extrusionWidth_um / 4);
					ᜀ(inputPolygon, extrusionWidth_um * 4, candidateGroup2, (double A_0) => A_0 < (double)(-extrusionWidth_um / 2));
					flag3 = candidateGroup2.Count == 0;
					num = 4;
					continue;
				case 14:
					num3 = 1;
					goto IL_0511;
				case 43:
					intPoint2 = new IntPoint(long.MaxValue, long.MinValue, 0L);
					num2 = 0;
					num4 = 0;
					num = 40;
					continue;
				case 1:
					num = 44;
					continue;
				case 34:
					num4++;
					num = 17;
					continue;
				case 7:
					candidateGroup2.SameDelta = extrusionWidth_um / 16;
					ᜀ(inputPolygon, extrusionWidth_um, candidateGroup2, (double A_0) => A_0 < (double)(-extrusionWidth_um / 8));
					flag7 = seamPlacement == SEAM_PLACEMENT.RANDOMIZED;
					num = 8;
					continue;
				case 8:
					if (flag7)
					{
						num = 31;
						continue;
					}
					goto case 44;
				case 2:
					num = 29;
					continue;
				case 29:
					num3 = ((intPoint.X < intPoint2.X) ? 1 : 0);
					goto IL_0511;
				case 41:
					if (hasValue)
					{
						num = 24;
						continue;
					}
					result = 0;
					num = 30;
					continue;
				case 44:
					num = 13;
					continue;
				case 35:
					result = num2;
					num = 6;
					continue;
				case 26:
					result = candidateGroup.GetBestIndex(startPosition);
					num = 15;
					continue;
				case 25:
					result = inputPolygon.GetCenteredInBackIndex(out polygonCenter);
					num = 42;
					continue;
				case 32:
				{
					int index = (int)(inputPolygon.GetLongHashCode((ulong)layerIndex) % (ulong)candidateGroup2.Count);
					CandidatePoint item = candidateGroup2[index];
					candidateGroup2.Clear();
					candidateGroup2.Add(item);
					num = 1;
					continue;
				}
				case 31:
					ᜀ(inputPolygon, extrusionWidth_um, candidateGroup2, (double A_0) => A_0 < (double)(-extrusionWidth_um / 32));
					flag10 = candidateGroup2.Count > 1;
					num = 0;
					continue;
				case 0:
					if (flag10)
					{
						num = 32;
						continue;
					}
					goto case 1;
				case 28:
					flag9 = candidateGroup2.Count > 0;
					num = 36;
					continue;
				case 36:
					if (flag9)
					{
						num = 23;
						continue;
					}
					flag6 = candidateGroup.Count > 0;
					num = 19;
					continue;
				case 17:
				case 40:
					flag8 = num4 < count;
					num = 18;
					continue;
				case 18:
					if (!flag8)
					{
						num = 35;
						continue;
					}
					intPoint = inputPolygon[num4];
					flag2 = intPoint.Y >= intPoint2.Y;
					num = 22;
					continue;
				case 39:
					num2 = num4;
					intPoint2 = intPoint;
					num = 38;
					continue;
				case 10:
					switch (sEAM_PLACEMENT)
					{
					case SEAM_PLACEMENT.FURTHEST_BACK:
					case SEAM_PLACEMENT.ALWAYS_CENTERED_IN_BACK:
						break;
					case SEAM_PLACEMENT.FASTEST:
						hasValue = startPosition.HasValue;
						num = 41;
						continue;
					case SEAM_PLACEMENT.RANDOMIZED:
						result = (int)(inputPolygon.GetLongHashCode((ulong)layerIndex) % (ulong)inputPolygon.Count);
						num = 33;
						continue;
					default:
						num = 37;
						continue;
					case SEAM_PLACEMENT.CENTERED_IN_BACK:
						result = inputPolygon.GetCenteredInBackIndex(out polygonCenter);
						num = 27;
						continue;
					}
					goto case 43;
				case 19:
					if (!flag6)
					{
						sEAM_PLACEMENT = seamPlacement;
						num = 10;
					}
					else
					{
						num = 26;
					}
					continue;
				case 21:
					num = 20;
					continue;
				case 20:
					num = ((intPoint.Y <= intPoint2.Y) ? 2 : 14);
					continue;
				case 23:
					result = candidateGroup2.GetBestIndex(startPosition);
					num = 5;
					continue;
				case 16:
					ᜀ(inputPolygon, extrusionWidth_um * 4, candidateGroup, (double A_0) => A_0 > (double)(extrusionWidth_um * 2));
					flag5 = candidateGroup.Count == 0;
					num = 3;
					continue;
				case 3:
					if (flag5)
					{
						num = 7;
						continue;
					}
					goto case 13;
				case 38:
					num = 34;
					continue;
				case 13:
					num = 28;
					continue;
				case 37:
					num = 43;
					continue;
				case 27:
					if (1 == 0)
					{
					}
					goto case 5;
				case 11:
					if (flag4)
					{
						num = 39;
						continue;
					}
					goto case 38;
				case 4:
					if (flag3)
					{
						num = 16;
						continue;
					}
					goto case 28;
				case 22:
					if (flag2)
					{
						num = 21;
						continue;
					}
					goto case 34;
				case 24:
					result = inputPolygon.FindClosestIndex(startPosition.Value);
					num = 9;
					continue;
				case 5:
				case 6:
				case 9:
				case 15:
				case 30:
				case 33:
				case 42:
					{
						return result;
					}
					IL_0511:
					flag4 = (byte)num3 != 0;
					num = 11;
					continue;
				}
				break;
			}
		}
	}

	public static ulong GetLongHashCode(this List<IntPoint> polygon, ulong hash = 14695981039346656037uL)
	{
		switch (0)
		{
		}
		ulong result = default;
		bool flag = default;
		while (true)
		{
			int num = 0;
			int num2 = 3;
			while (true)
			{
				switch (num2)
				{
				case 4:
					result = hash;
					num2 = 0;
					continue;
				case 1:
				case 3:
					flag = num < polygon.Count;
					num2 = 2;
					continue;
				case 2:
					if (!flag)
					{
						if (true)
						{
						}
						num2 = 4;
					}
					else
					{
						IntPoint intPoint = polygon[num];
						hash = (ulong)intPoint.X;
						hash = (ulong)intPoint.Y;
						num++;
						num2 = 1;
					}
					continue;
				case 0:
					return result;
				}
				break;
			}
		}
	}

	public static void SetSpeed(this List<IntPoint> polygon, long speed)
	{
		bool flag = default;
		while (true)
		{
			int num = 0;
			if (true)
			{
			}
			int num2 = 3;
			while (true)
			{
				switch (num2)
				{
				case 1:
				case 3:
					flag = num < polygon.Count;
					num2 = 0;
					continue;
				case 0:
					if (!flag)
					{
						num2 = 2;
						continue;
					}
					polygon[num] = new IntPoint(polygon[num])
					{
						Speed = speed
					};
					num++;
					num2 = 1;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	public static bool DescribesSameShape(this List<IntPoint> a, List<IntPoint> b)
	{
		switch (0)
		{
		}
		int num3 = default;
		bool result = default;
		bool flag3 = default;
		bool flag5 = default;
		bool flag4 = default;
		int num2 = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = a.Count != b.Count;
			int num = 13;
			while (true)
			{
				switch (num)
				{
				case 13:
					if (flag)
					{
						num = 1;
						continue;
					}
					num3 = 0;
					num = 11;
					continue;
				case 6:
					result = true;
					num = 15;
					continue;
				case 14:
					if (flag3)
					{
						num = 3;
						continue;
					}
					num3++;
					num = 2;
					continue;
				case 2:
				case 11:
					flag5 = num3 < b.Count;
					num = 4;
					continue;
				case 4:
					if (flag5)
					{
						flag3 = a[0] == b[num3];
						if (true)
						{
						}
						num = 14;
					}
					else
					{
						num = 8;
					}
					continue;
				case 7:
				case 17:
					flag4 = num2 < a.Count;
					num = 5;
					continue;
				case 5:
					if (!flag4)
					{
						num = 6;
						continue;
					}
					flag2 = a[num2] != b[(num3 + num2) % b.Count];
					num = 12;
					continue;
				case 8:
					result = false;
					num = 0;
					continue;
				case 12:
					if (!flag2)
					{
						num2++;
						num = 7;
					}
					else
					{
						num = 16;
					}
					continue;
				case 1:
					result = false;
					num = 9;
					continue;
				case 16:
					result = false;
					num = 10;
					continue;
				case 3:
					num2 = 1;
					num = 17;
					continue;
				case 0:
				case 9:
				case 10:
				case 15:
					return result;
				}
				break;
			}
		}
	}

	public static IntPoint getBoundaryPointWithOffset(List<IntPoint> poly, int point_idx, long offset)
	{
		switch (0)
		{
		}
		IntPoint intPoint4 = default;
		IntPoint intPoint3 = default;
		IntPoint result = default;
		while (true)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					intPoint4 = poly[(point_idx > 0) ? (point_idx - 1) : (poly.size() - 1)];
					intPoint3 = poly[point_idx];
					num = 2;
					continue;
				case 2:
				{
					if (true)
					{
					}
					IntPoint intPoint = poly[(point_idx < poly.size() - 1) ? (point_idx + 1) : 0];
					IntPoint intPoint2 = (intPoint3 - intPoint4).Normal(1000L).CrossZ();
					IntPoint intPoint5 = (intPoint - intPoint3).Normal(1000L).CrossZ();
					IntPoint intPoint6 = (intPoint2 + intPoint5).Normal(-offset);
					result = intPoint3 + intPoint6;
					num = 1;
					continue;
				}
				case 1:
					return result;
				}
				break;
			}
		}
	}

	public static bool Inside(this List<IntPoint> polygon, IntPoint testPoint)
	{
		bool result = default;
		while (true)
		{
			if (true)
			{
			}
			int num = Clipper.PointInPolygon(testPoint, polygon);
			bool flag = num == 0;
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
					result = true;
					num2 = 0;
					continue;
				case 1:
					result = false;
					num2 = 3;
					continue;
				case 0:
				case 3:
					return result;
				}
				break;
			}
		}
	}

	public static bool IsVertexConcave(this List<IntPoint> vertices, int vertex)
	{
		IntPoint intPoint = vertices[vertex];
		IntPoint intPoint2 = vertices[(vertex + 1) % vertices.Count];
		IntPoint intPoint3 = vertices[(vertex == 0) ? (vertices.Count - 1) : (vertex - 1)];
		IntPoint intPoint4 = new IntPoint(intPoint.X - intPoint3.X, intPoint.Y - intPoint3.Y, 0L);
		IntPoint intPoint5 = new IntPoint(intPoint2.X - intPoint.X, intPoint2.Y - intPoint.Y, 0L);
		long num = intPoint4.X * intPoint5.Y - intPoint4.Y * intPoint5.X;
		bool result = num < 0;
		if (true)
		{
		}
		return result;
	}

	public static long MinX(this List<IntPoint> polygon)
	{
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			long num = long.MaxValue;
			using (List<IntPoint>.Enumerator enumerator = polygon.GetEnumerator())
			{
				int num2 = 3;
				IntPoint current = default;
				bool flag = default;
				while (true)
				{
					switch (num2)
					{
					default:
						num2 = 6;
						continue;
					case 6:
						if (!enumerator.MoveNext())
						{
							num2 = 4;
							continue;
						}
						current = enumerator.Current;
						flag = current.X < num;
						num2 = 5;
						continue;
					case 5:
						if (flag)
						{
							num2 = 7;
							continue;
						}
						goto case 0;
					case 0:
						num2 = 2;
						continue;
					case 7:
						num = current.X;
						num2 = 0;
						continue;
					case 4:
						num2 = 1;
						continue;
					case 1:
						break;
					}
					break;
				}
			}
			return num;
		}
		}
	}

	public static void OptimizePolygon(this List<IntPoint> polygon)
	{
		switch (0)
		{
		}
		IntPoint intPoint3 = default;
		IntPoint intPoint2 = default;
		bool flag2 = default;
		bool flag4 = default;
		bool flag = default;
		bool flag3 = default;
		while (true)
		{
			IntPoint intPoint = polygon[polygon.Count - 1];
			int num = 0;
			int num2 = 13;
			while (true)
			{
				switch (num2)
				{
				case 4:
				case 5:
				{
					IntPoint thisPoint = (intPoint3 - intPoint).SetLength(1000000L);
					IntPoint p = (intPoint3 - intPoint2).SetLength(1000000L);
					long num3 = thisPoint.Dot(p);
					flag2 = num3 < -999999000000L;
					num2 = 3;
					continue;
				}
				case 3:
					if (!flag2)
					{
						intPoint = intPoint3;
						num2 = 14;
					}
					else
					{
						num2 = 2;
					}
					continue;
				case 7:
					polygon.RemoveAt(num);
					num--;
					if (true)
					{
					}
					num2 = 15;
					continue;
				case 1:
				case 15:
					num++;
					num2 = 12;
					continue;
				case 8:
					if (flag4)
					{
						num2 = 7;
						continue;
					}
					flag = num < polygon.Count - 1;
					num2 = 10;
					continue;
				case 11:
				case 14:
					num2 = 1;
					continue;
				case 12:
				case 13:
					flag3 = num < polygon.Count;
					num2 = 6;
					continue;
				case 6:
					if (flag3)
					{
						intPoint3 = polygon[num];
						flag4 = (intPoint - intPoint3).IsShorterThen(10L);
						num2 = 8;
					}
					else
					{
						num2 = 0;
					}
					continue;
				case 0:
					return;
				case 10:
					if (!flag)
					{
						intPoint2 = polygon[0];
						num2 = 4;
					}
					else
					{
						num2 = 9;
					}
					continue;
				case 2:
					polygon.RemoveAt(num);
					num--;
					num2 = 11;
					continue;
				case 9:
					intPoint2 = polygon[num + 1];
					num2 = 5;
					continue;
				}
				break;
			}
		}
	}

	public static bool Orientation(this List<IntPoint> polygon)
	{
		return Clipper.Orientation(polygon);
	}

	public static void Reverse(this List<IntPoint> polygon)
	{
		polygon.Reverse();
	}

	public static List<List<IntPoint>> ConvertToLines(this List<IntPoint> polygon, bool closedLoop, long minLengthRequired = 0L)
	{
		switch (0)
		{
		}
		bool flag3 = default;
		List<List<IntPoint>> result = default;
		bool flag2 = default;
		bool flag = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			List<List<IntPoint>> list = new List<List<IntPoint>>();
			int num = 2;
			while (true)
			{
				int num5;
				int num4;
				switch (num)
				{
				case 2:
					num = ((minLengthRequired == 0L) ? 4 : 6);
					continue;
				case 6:
					num = 18;
					continue;
				case 18:
					num5 = ((polygon.PolygonLengthSquared() > (double)(minLengthRequired * minLengthRequired)) ? 1 : 0);
					goto IL_011d;
				case 17:
					num4 = polygon.Count;
					goto IL_015e;
				case 7:
					num = 5;
					continue;
				case 5:
					if (true)
					{
					}
					num = ((!closedLoop) ? 10 : 17);
					continue;
				case 10:
					num = 9;
					continue;
				case 9:
					num4 = polygon.Count - 1;
					goto IL_015e;
				case 1:
				case 13:
					num = 14;
					continue;
				case 19:
					if (flag3)
					{
						num = 11;
						continue;
					}
					goto case 14;
				case 4:
					num5 = 1;
					goto IL_011d;
				case 14:
					result = list;
					num = 3;
					continue;
				case 11:
					flag2 = polygon.Count > 2;
					num = 0;
					continue;
				case 0:
					if (!flag2)
					{
						list.Add(polygon);
						num = 1;
					}
					else
					{
						num = 7;
					}
					continue;
				case 15:
					num = 13;
					continue;
				case 12:
				case 16:
					flag = num2 < num3;
					num = 8;
					continue;
				case 8:
					if (flag)
					{
						list.Add(new List<IntPoint>
						{
							polygon[num2],
							polygon[(num2 + 1) % polygon.Count]
						});
						num2++;
						num = 16;
					}
					else
					{
						num = 15;
					}
					continue;
				case 3:
					{
						return result;
					}
					IL_015e:
					num3 = num4;
					num2 = 0;
					num = 12;
					continue;
					IL_011d:
					flag3 = (byte)num5 != 0;
					num = 19;
					continue;
				}
				break;
			}
		}
	}

	public static void SaveToGCode(this List<IntPoint> polygon, string filename)
	{
		int a_ = 1;
		switch (0)
		{
		}
		bool flag2 = default;
		double num7 = default;
		double num8 = default;
		bool flag = default;
		while (true)
		{
			double num = 1000.0;
			StreamWriter streamWriter = new StreamWriter(filename);
			streamWriter.Write(Vector3FloatEx.b("\uebcf\uf2d1ꟓ맕뗗뿙ﳛ망菟跡胣菥죧黩菫컭鳯鷱鯳鷵\ud8f7鯹裻\udefd瓿樁愃★搇欉甋欍戏㈑朓猕缗眙礛瀝吟儡⸣", a_));
			int num2 = 0;
			double num3 = 0.0;
			double num4 = 0.0;
			int num5 = 0;
			int num6 = 7;
			while (true)
			{
				switch (num6)
				{
				case 1:
				case 5:
					num5++;
					if (true)
					{
					}
					num6 = 6;
					continue;
				case 3:
					if (!flag2)
					{
						streamWriter.Write(Vector3FloatEx.b("韏\ue3d1\uf4d3軕ꏗ\uead9ꇛﻝ맟駡헣鯥죧꿩韫\udced路\uf8f1", a_), num7, num8, ++num2);
						num6 = 1;
					}
					else
					{
						num6 = 0;
					}
					continue;
				case 6:
				case 7:
					flag = num5 < polygon.Count;
					num6 = 2;
					continue;
				case 2:
					if (flag)
					{
						num7 = (double)polygon[num5].X / num;
						num8 = (double)polygon[num5].Y / num;
						flag2 = num5 == 0;
						num6 = 3;
					}
					else
					{
						num6 = 4;
					}
					continue;
				case 0:
					num3 = num7;
					num4 = num8;
					streamWriter.Write(Vector3FloatEx.b("韏\ue3d1\uf4d3軕ꏗ\uead9ꇛﻝ맟駡헣鯥\ue2e7", a_), num7, num8);
					num6 = 5;
					continue;
				case 4:
					streamWriter.Write(Vector3FloatEx.b("韏\ue3d1\uf4d3軕ꏗ\uead9ꇛﻝ맟駡헣鯥죧꿩韫\udced路\uf8f1", a_), num3, num4, ++num2);
					streamWriter.Close();
					return;
				}
				break;
			}
		}
	}

	public static int size(this List<IntPoint> polygon)
	{
		return polygon.Count;
	}

	private static bool ᜀ(long A_0, long A_1, long A_2, long A_3, long A_4, long A_5)
	{
		if (true)
		{
		}
		return (A_3 - A_1) * (A_2 - A_4) > (A_0 - A_2) * (A_5 - A_3);
	}

	private static bool ᜀ(IntPoint A_0, IntPoint A_1, IntPoint A_2)
	{
		if (true)
		{
		}
		return ᜀ(A_0.X, A_0.Y, A_1.X, A_1.Y, A_2.X, A_2.Y);
	}
}
