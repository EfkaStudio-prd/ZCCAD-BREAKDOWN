using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using ClipperLib;

namespace MatterLib;

public static class Infill
{
	[CompilerGenerated]
	private sealed class ᜁ : IEnumerable<IntPoint>, IEnumerator<IntPoint>
	{
		private int m_ᜀ;

		private IntPoint m_ᜁ;

		private int m_ᜂ;

		private IntPoint m_ᜃ;

		public IntPoint ᜄ;

		private Aabb m_ᜅ;

		public Aabb ᜆ;

		private int m_ᜇ;

		public int ᜈ;

		private int m_ᜉ;

		public int ᜊ;

		private IntPoint ᜋ;

		private int ᜌ;

		private IntPoint ᜍ;

		private int ᜎ;

		[DebuggerHidden]
		public ᜁ(int A_0)
		{
			this.m_ᜀ = A_0;
			this.m_ᜂ = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		private void ᜁ()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in ᜁ
			this.ᜁ();
		}

		private bool ᜉ()
		{
			switch (0)
			{
			}
			bool flag = default;
			int num3 = default;
			while (true)
			{
				int num = this.m_ᜀ;
				int num2 = 15;
				while (true)
				{
					int num5;
					switch (num2)
					{
					case 15:
						num2 = ((num == 0) ? 6 : 9);
						continue;
					case 8:
						this.m_ᜀ = -1;
						ᜍ += ᜋ;
						num2 = 20;
						continue;
					case 20:
						if (ᜍ.X > this.m_ᜅ.min.X)
						{
							num2 = 22;
							continue;
						}
						goto IL_01a4;
					case 24:
						if (true)
						{
						}
						num2 = 23;
						continue;
					case 23:
						if (ᜍ.Y > this.m_ᜅ.min.Y)
						{
							num2 = 13;
							continue;
						}
						goto IL_01a4;
					case 5:
						num2 = 2;
						continue;
					case 0:
						this.m_ᜁ = ᜍ;
						this.m_ᜀ = 1;
						return true;
					case 18:
						num5 = 0;
						goto IL_021d;
					case 13:
						num2 = 10;
						continue;
					case 10:
						num5 = ((ᜍ.Y < this.m_ᜅ.max.Y) ? 1 : 0);
						goto IL_021d;
					case 17:
						if (!flag)
						{
							num2 = 16;
							continue;
						}
						goto case 0;
					case 6:
					{
						this.m_ᜀ = -1;
						ᜋ = new IntPoint(this.m_ᜇ, 0L, 0L);
						ᜌ = (int)((double)this.m_ᜇ * Math.Sqrt(3.0) / 2.0 + 0.5);
						int num4 = this.m_ᜉ % 3;
						ᜎ = num4;
						num3 = ᜎ;
						num2 = 12;
						continue;
					}
					case 12:
						switch (num3)
						{
						case 2:
							ᜋ = new IntPoint(this.m_ᜇ / 2, -ᜌ, 0L);
							num2 = 1;
							break;
						case 1:
							ᜋ = new IntPoint(this.m_ᜇ / 2, ᜌ, 0L);
							num2 = 14;
							break;
						default:
							num2 = 19;
							break;
						case 0:
							ᜋ = new IntPoint(this.m_ᜇ, 0L, 0L);
							num2 = 11;
							break;
						}
						continue;
					case 9:
						num2 = 3;
						continue;
					case 2:
						return false;
					case 3:
						num2 = 7;
						continue;
					case 7:
						num2 = ((num != 1) ? 5 : 8);
						continue;
					case 19:
						num2 = 21;
						continue;
					case 22:
						num2 = 4;
						continue;
					case 4:
						if (ᜍ.X < this.m_ᜅ.max.X)
						{
							num2 = 24;
							continue;
						}
						goto IL_01a4;
					case 1:
					case 11:
					case 14:
					case 21:
						ᜍ = this.m_ᜃ;
						num2 = 0;
						continue;
					case 16:
						{
							return false;
						}
						IL_021d:
						flag = (byte)num5 != 0;
						num2 = 17;
						continue;
						IL_01a4:
						num2 = 18;
						continue;
					}
					break;
				}
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in ᜉ
			return this.ᜉ();
		}

		[SpecialName]
		[DebuggerHidden]
		private IntPoint ᜃ()
		{
			return this.m_ᜁ;
		}

		IntPoint IEnumerator<IntPoint>.get_Current()
		{
			//ILSpy generated this explicit interface implementation from .override directive in ᜃ
			return this.ᜃ();
		}

		[DebuggerHidden]
		private void ᜂ()
		{
			throw new NotSupportedException();
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in ᜂ
			this.ᜂ();
		}

		[SpecialName]
		[DebuggerHidden]
		private object ᜇ()
		{
			return this.m_ᜁ;
		}

		object IEnumerator.get_Current()
		{
			//ILSpy generated this explicit interface implementation from .override directive in ᜇ
			return this.ᜇ();
		}

		[DebuggerHidden]
		private IEnumerator<IntPoint> ᜅ()
		{
			int num = 3;
			ᜁ ᜁ2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (this.m_ᜀ == -2)
					{
						if (true)
						{
						}
						num = 4;
						break;
					}
					goto IL_0044;
				case 0:
					this.m_ᜀ = 0;
					ᜁ2 = this;
					num = 1;
					break;
				case 4:
					num = 5;
					break;
				case 5:
					if (this.m_ᜂ == Environment.CurrentManagedThreadId)
					{
						num = 0;
						break;
					}
					goto IL_0044;
				case 1:
				case 2:
					{
						ᜁ2.m_ᜃ = ᜄ;
						ᜁ2.m_ᜅ = ᜆ;
						ᜁ2.m_ᜇ = ᜈ;
						ᜁ2.m_ᜉ = ᜊ;
						return ᜁ2;
					}
					IL_0044:
					ᜁ2 = new ᜁ(0);
					num = 2;
					break;
				}
			}
		}

		IEnumerator<IntPoint> IEnumerable<IntPoint>.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in ᜅ
			return this.ᜅ();
		}

		[DebuggerHidden]
		private IEnumerator ᜀ()
		{
			return ᜅ();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in ᜀ
			return this.ᜀ();
		}
	}

	[CompilerGenerated]
	private sealed class ᜀ : IEnumerable<IntPoint>, IEnumerator<IntPoint>
	{
		private int m_ᜀ;

		private IntPoint m_ᜁ;

		private int m_ᜂ;

		private Aabb m_ᜃ;

		public Aabb ᜄ;

		private int m_ᜅ;

		public int ᜆ;

		private int m_ᜇ;

		public int ᜈ;

		private int m_ᜉ;

		private int ᜊ;

		private int ᜋ;

		private int ᜌ;

		private long ᜍ;

		private bool ᜎ;

		private long ᜏ;

		private long ᜐ;

		private IntPoint ᜑ;

		private IntPoint _1712;

		private int _1713;

		private long _1714;

		private bool _1715;

		private IntPoint _1716;

		private IntPoint _1717;

		private int _1718;

		private long _1719;

		private bool _171A;

		[DebuggerHidden]
		public ᜀ(int A_0)
		{
			this.m_ᜀ = A_0;
			this.m_ᜂ = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		private void ᜁ()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in ᜁ
			this.ᜁ();
		}

		private bool ᜉ()
		{
			switch (0)
			{
			}
			bool flag4 = default;
			int num3 = default;
			bool flag7 = default;
			bool flag8 = default;
			bool flag2 = default;
			bool flag6 = default;
			bool flag5 = default;
			bool flag3 = default;
			bool flag = default;
			while (true)
			{
				int num = this.m_ᜀ;
				int num2 = 5;
				while (true)
				{
					int num6;
					int num5;
					switch (num2)
					{
					case 5:
						num2 = num switch
						{
							4 => 28, 
							5 => 17, 
							0 => 7, 
							2 => 44, 
							1 => 35, 
							3 => 10, 
							_ => 0, 
						};
						continue;
					case 10:
						this.m_ᜀ = -1;
						ᜑ += _1712;
						num2 = 16;
						continue;
					case 6:
						num2 = 26;
						continue;
					case 13:
						_1717 = new IntPoint(this.m_ᜅ, 0L, 0L);
						_1716 += _1717;
						num2 = 14;
						continue;
					case 23:
						ᜑ = default;
						_1712 = default;
						num2 = 19;
						continue;
					case 41:
						num2 = 43;
						continue;
					case 43:
						num6 = ((_1716.X < this.m_ᜃ.max.X) ? 1 : 0);
						goto IL_0754;
					case 17:
						this.m_ᜀ = -1;
						_1716 += _1717;
						num2 = 11;
						continue;
					case 33:
						_1716 = default;
						_1717 = default;
						num2 = 2;
						continue;
					case 12:
						if (flag4)
						{
							num2 = 4;
							continue;
						}
						goto case 8;
					case 4:
						if (true)
						{
						}
						ᜑ = new IntPoint(this.m_ᜃ.min.X, _1714, 0L);
						this.m_ᜁ = ᜑ;
						this.m_ᜀ = 2;
						return true;
					case 0:
						num2 = 49;
						continue;
					case 7:
					{
						this.m_ᜀ = -1;
						this.m_ᜉ = (int)((double)this.m_ᜅ * Math.Sqrt(3.0) / 2.0 + 0.5);
						ᜊ = (int)((this.m_ᜃ.max.Y - this.m_ᜃ.min.Y + this.m_ᜉ) / this.m_ᜉ) + 1;
						int num4 = this.m_ᜇ % 3;
						ᜋ = num4;
						num3 = ᜋ;
						num2 = 42;
						continue;
					}
					case 42:
						switch (num3)
						{
						case 2:
							_1716 = default;
							_1718 = 0;
							num2 = 45;
							break;
						case 0:
							ᜌ = 0;
							num2 = 47;
							break;
						default:
							num2 = 6;
							break;
						case 1:
							ᜑ = default;
							_1713 = ᜊ;
							num2 = 34;
							break;
						}
						continue;
					case 40:
						ᜏ = 0L;
						num2 = 29;
						continue;
					case 11:
					case 14:
						num2 = 9;
						continue;
					case 9:
						num2 = ((_1716.X <= this.m_ᜃ.min.X) ? 39 : 41);
						continue;
					case 28:
						this.m_ᜀ = -1;
						num2 = 31;
						continue;
					case 48:
						num5 = 0;
						goto IL_089f;
					case 35:
						this.m_ᜀ = -1;
						num3 = ᜌ++;
						num2 = 15;
						continue;
					case 1:
						if (flag7)
						{
							num2 = 40;
							continue;
						}
						goto case 29;
					case 37:
					case 45:
						flag8 = _1718 < ᜊ;
						num2 = 3;
						continue;
					case 3:
						if (!flag8)
						{
							num2 = 13;
							continue;
						}
						_1719 = this.m_ᜃ.min.Y + _1718 * this.m_ᜉ;
						_171A = _1719 / this.m_ᜉ % 2 == 0;
						flag2 = _171A;
						num2 = 51;
						continue;
					case 29:
						ᜐ = this.m_ᜃ.min.X + ᜏ;
						this.m_ᜁ = new IntPoint(ᜐ, ᜍ, 0L);
						this.m_ᜀ = 1;
						return true;
					case 15:
					case 47:
						flag6 = ᜌ < ᜊ;
						num2 = 25;
						continue;
					case 25:
						if (flag6)
						{
							ᜍ = this.m_ᜃ.min.Y + ᜌ * this.m_ᜉ;
							ᜎ = ᜍ / this.m_ᜉ % 2 == 0;
							ᜏ = this.m_ᜅ / 2;
							flag7 = ᜎ;
							num2 = 1;
						}
						else
						{
							num2 = 32;
						}
						continue;
					case 49:
						return false;
					case 16:
					case 20:
						num2 = 22;
						continue;
					case 22:
						num2 = ((ᜑ.X > this.m_ᜃ.min.X) ? 38 : 48);
						continue;
					case 30:
						_1712 = new IntPoint(this.m_ᜅ, 0L, 0L);
						ᜑ += _1712;
						num2 = 20;
						continue;
					case 44:
						this.m_ᜀ = -1;
						num2 = 8;
						continue;
					case 31:
						num3 = _1718++;
						num2 = 37;
						continue;
					case 8:
						num3 = _1713--;
						num2 = 21;
						continue;
					case 39:
						num6 = 0;
						goto IL_0754;
					case 46:
						if (!flag5)
						{
							num2 = 33;
							continue;
						}
						this.m_ᜁ = _1716;
						this.m_ᜀ = 5;
						return true;
					case 32:
						num2 = 36;
						continue;
					case 21:
					case 34:
						flag3 = _1713 >= 0;
						num2 = 24;
						continue;
					case 24:
						if (flag3)
						{
							_1714 = this.m_ᜃ.min.Y + _1713 * this.m_ᜉ;
							_1715 = _1714 / this.m_ᜉ % 2 == 0;
							flag4 = _1715;
							num2 = 12;
						}
						else
						{
							num2 = 30;
						}
						continue;
					case 50:
						_1716 = new IntPoint(this.m_ᜃ.min.X, _1719, 0L);
						this.m_ᜁ = _1716;
						this.m_ᜀ = 4;
						return true;
					case 38:
						num2 = 18;
						continue;
					case 18:
						num5 = ((ᜑ.X < this.m_ᜃ.max.X) ? 1 : 0);
						goto IL_089f;
					case 51:
						if (flag2)
						{
							num2 = 50;
							continue;
						}
						goto case 31;
					case 27:
						if (flag)
						{
							this.m_ᜁ = ᜑ;
							this.m_ᜀ = 3;
							return true;
						}
						num2 = 23;
						continue;
					case 2:
					case 19:
					case 26:
					case 36:
						{
							return false;
						}
						IL_0754:
						flag5 = (byte)num6 != 0;
						num2 = 46;
						continue;
						IL_089f:
						flag = (byte)num5 != 0;
						num2 = 27;
						continue;
					}
					break;
				}
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in ᜉ
			return this.ᜉ();
		}

		[SpecialName]
		[DebuggerHidden]
		private IntPoint ᜃ()
		{
			return this.m_ᜁ;
		}

		IntPoint IEnumerator<IntPoint>.get_Current()
		{
			//ILSpy generated this explicit interface implementation from .override directive in ᜃ
			return this.ᜃ();
		}

		[DebuggerHidden]
		private void ᜂ()
		{
			throw new NotSupportedException();
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in ᜂ
			this.ᜂ();
		}

		[SpecialName]
		[DebuggerHidden]
		private object ᜇ()
		{
			return this.m_ᜁ;
		}

		object IEnumerator.get_Current()
		{
			//ILSpy generated this explicit interface implementation from .override directive in ᜇ
			return this.ᜇ();
		}

		[DebuggerHidden]
		private IEnumerator<IntPoint> ᜅ()
		{
			int num = 5;
			ᜀ ᜀ2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (this.m_ᜀ == -2)
					{
						if (true)
						{
						}
						num = 2;
						break;
					}
					goto IL_0044;
				case 0:
					this.m_ᜀ = 0;
					ᜀ2 = this;
					num = 1;
					break;
				case 2:
					num = 3;
					break;
				case 3:
					if (this.m_ᜂ == Environment.CurrentManagedThreadId)
					{
						num = 0;
						break;
					}
					goto IL_0044;
				case 1:
				case 4:
					{
						ᜀ2.m_ᜃ = ᜄ;
						ᜀ2.m_ᜅ = ᜆ;
						ᜀ2.m_ᜇ = ᜈ;
						return ᜀ2;
					}
					IL_0044:
					ᜀ2 = new ᜀ(0);
					num = 4;
					break;
				}
			}
		}

		IEnumerator<IntPoint> IEnumerable<IntPoint>.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in ᜅ
			return this.ᜅ();
		}

		[DebuggerHidden]
		private IEnumerator ᜀ()
		{
			return ᜅ();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in ᜀ
			return this.ᜀ();
		}
	}

	private static IntPoint m_ᜀ;

	public static void GenerateConcentricInfill(ConfigSettings config, List<List<IntPoint>> partOutline, List<List<IntPoint>> fillPolygons, long extrusionWidthOverride_um = 0L)
	{
		switch (0)
		{
		}
		bool flag4 = default;
		List<IntPoint> current = default;
		List<List<IntPoint>>.Enumerator enumerator = default;
		List<List<IntPoint>>.Enumerator enumerator2 = default;
		List<IntPoint> current2 = default;
		bool flag5 = default;
		int num3 = default;
		List<List<IntPoint>> list = default;
		bool flag3 = default;
		int num2 = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = extrusionWidthOverride_um == 0;
			int num = 8;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (flag)
					{
						num = 4;
						continue;
					}
					goto case 5;
				case 10:
					try
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 7:
								if (flag4)
								{
									num = 0;
									continue;
								}
								goto case 3;
							case 0:
								current.Add(current[0]);
								num = 3;
								continue;
							case 3:
								num = 4;
								continue;
							default:
								num = 1;
								continue;
							case 1:
								if (enumerator.MoveNext())
								{
									current = enumerator.Current;
									flag4 = current.Count > 0;
									num = 7;
								}
								else
								{
									num = 6;
								}
								continue;
							case 6:
								num = 5;
								continue;
							case 5:
								break;
							}
							break;
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
					num = 12;
					continue;
				case 9:
					if (1 == 0)
					{
					}
					goto case 7;
				case 0:
					try
					{
						num = 3;
						while (true)
						{
							switch (num)
							{
							default:
								num = 2;
								continue;
							case 2:
								if (!enumerator2.MoveNext())
								{
									num = 0;
									continue;
								}
								current2 = enumerator2.Current;
								flag5 = current2.Count > 0;
								num = 7;
								continue;
							case 4:
								current2.Add(current2[0]);
								num = 5;
								continue;
							case 7:
								if (flag5)
								{
									num = 4;
									continue;
								}
								goto case 5;
							case 5:
								num = 1;
								continue;
							case 0:
								num = 6;
								continue;
							case 6:
								break;
							}
							break;
						}
					}
					finally
					{
						((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
					}
					num3 = (int)((double)extrusionWidthOverride_um / (config.InfillPercent / 100.0));
					num = 1;
					continue;
				case 5:
					list = new List<List<IntPoint>>(partOutline);
					enumerator2 = list.GetEnumerator();
					num = 0;
					continue;
				case 2:
					list = list.Offset(-num3);
					enumerator = list.GetEnumerator();
					num = 10;
					continue;
				case 1:
				case 12:
					flag3 = list.Count > 0;
					num = 11;
					continue;
				case 11:
					if (!flag3)
					{
						num = 3;
						continue;
					}
					num2 = 0;
					num = 7;
					continue;
				case 3:
					return;
				case 7:
					flag2 = num2 < list.Count;
					num = 6;
					continue;
				case 6:
					if (flag2)
					{
						List<IntPoint> item = list[num2];
						fillPolygons.Add(item);
						num2++;
						num = 9;
					}
					else
					{
						num = 2;
					}
					continue;
				case 4:
					extrusionWidthOverride_um = config.ExtrusionWidth_um;
					num = 5;
					continue;
				}
				break;
			}
		}
	}

	public static void GenerateGridInfill(ConfigSettings config, List<List<IntPoint>> partOutline, List<List<IntPoint>> fillPolygons, double fillAngle, long linespacing_um = 0L)
	{
		int a_ = 19;
		bool flag3 = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = linespacing_um == 0;
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (flag)
					{
						num = 2;
						continue;
					}
					goto case 1;
				case 1:
					if (true)
					{
					}
					GenerateLinePaths(partOutline, fillPolygons, linespacing_um, config.InfillExtendIntoPerimeter_um, fillAngle, 0L);
					fillAngle += 90.0;
					flag3 = fillAngle > 360.0;
					num = 0;
					continue;
				case 0:
					if (flag3)
					{
						num = 7;
						continue;
					}
					goto case 5;
				case 2:
					flag2 = config.InfillPercent <= 0.0;
					num = 4;
					continue;
				case 4:
					if (!flag2)
					{
						linespacing_um = (int)((double)config.ExtrusionWidth_um / (config.InfillPercent / 100.0) * 2.0);
						num = 1;
					}
					else
					{
						num = 3;
					}
					continue;
				case 7:
					fillAngle -= 360.0;
					num = 5;
					continue;
				case 3:
					throw new Exception(Vector3FloatEx.b("诡諣胥臧蛩胫뻭闯胱音鏵雷軹\udcfb鏽痿焁瀃★樇漉Ⰻ植戏眑甓戕紗栙㰛樝䠟䌡䨣إᠧЩ", a_));
				case 5:
					GenerateLinePaths(partOutline, fillPolygons, linespacing_um, config.InfillExtendIntoPerimeter_um, fillAngle, 0L);
					return;
				}
				break;
			}
		}
	}

	public static void GenerateHexagonInfill(ConfigSettings config, List<List<IntPoint>> partOutline, List<List<IntPoint>> fillPolygons, double fillAngle, int layerIndex)
	{
		int a_ = 13;
		if (config.InfillPercent <= 0.0)
		{
			throw new Exception(Vector3FloatEx.b("뗛냝蛟诡裣諥룧迩黫跭闯鳱胳훵闷迹迻諽\u20ff态愃★漇砉椋漍搏眑易㘕気爙紛瀝\u001fሡਣ", a_));
		}
		if (true)
		{
		}
		int lineSpacing = (int)((double)config.ExtrusionWidth_um / (config.InfillPercent / 100.0) * 3.0 * 0.66);
		GenerateHexLinePaths(partOutline, fillPolygons, lineSpacing, config.InfillExtendIntoPerimeter_um, fillAngle, layerIndex);
	}

	public static void GenerateHexLinePaths(List<List<IntPoint>> in_outline, List<List<IntPoint>> result, int lineSpacing, long infillExtendIntoPerimeter_um, double rotationDegrees, int layerIndex)
	{
		switch (0)
		{
		}
		IEnumerator<IntPoint> enumerator = default;
		List<IntPoint> list3 = default;
		IEnumerator<IntPoint> enumerator2 = default;
		Aabb aabb = default;
		bool flag3 = default;
		int num5 = default;
		IntPoint item = default;
		IntPoint current = default;
		IntPoint item3 = default;
		List<List<IntPoint>> list2 = default;
		IntPoint item2 = default;
		int num3 = default;
		List<List<IntPoint>> list = default;
		bool flag2 = default;
		while (true)
		{
			int num = 0;
			bool flag = in_outline.Count > 0;
			int num2 = 2;
			while (true)
			{
				switch (num2)
				{
				case 2:
					if (flag)
					{
						num2 = 6;
						continue;
					}
					return;
				case 5:
				{
					try
					{
						num2 = 2;
						while (true)
						{
							switch (num2)
							{
							default:
								num2 = 0;
								continue;
							case 0:
							{
								if (!enumerator.MoveNext())
								{
									num2 = 5;
									continue;
								}
								IntPoint current2 = enumerator.Current;
								list3 = new List<IntPoint>();
								enumerator2 = ᜀ(current2, aabb, lineSpacing, layerIndex).GetEnumerator();
								num2 = 1;
								continue;
							}
							case 3:
								if (flag3)
								{
									num2 = 6;
									continue;
								}
								goto case 4;
							case 1:
								try
								{
									num2 = 3;
									while (true)
									{
										switch (num2)
										{
										case 4:
											num2 = 6;
											continue;
										case 2:
											switch (num5)
											{
											default:
												num2 = 4;
												break;
											case 1:
												list3.Add(item);
												list3.Add(current);
												list3.Add(current);
												list3.Add(item3);
												list2.Add(new List<IntPoint> { current, item2 });
												num2 = 7;
												break;
											case 0:
												list3.Add(item);
												list3.Add(current);
												list3.Add(current);
												list3.Add(item2);
												list2.Add(new List<IntPoint> { item3, current });
												num2 = 1;
												break;
											case 2:
												list3.Add(item3);
												list3.Add(current);
												list3.Add(current);
												list3.Add(item2);
												list2.Add(new List<IntPoint> { item, current });
												num2 = 10;
												break;
											}
											continue;
										default:
											num2 = 8;
											continue;
										case 8:
											if (enumerator2.MoveNext())
											{
												current = enumerator2.Current;
												item = current + new IntPoint(-lineSpacing / 2, -num3 / 3, 0L);
												item2 = current + new IntPoint(lineSpacing / 2, -num3 / 3, 0L);
												item3 = current + new IntPoint(0L, num3 * 2 / 3, 0L);
												int num4 = layerIndex % 3;
												num5 = num4;
												num2 = 2;
											}
											else
											{
												num2 = 5;
											}
											continue;
										case 1:
										case 6:
										case 7:
										case 10:
											num2 = 0;
											continue;
										case 5:
											num2 = 9;
											continue;
										case 9:
											break;
										}
										break;
									}
								}
								finally
								{
									num2 = 0;
									while (true)
									{
										switch (num2)
										{
										default:
											if (enumerator2 != null)
											{
												num2 = 2;
												continue;
											}
											break;
										case 2:
											enumerator2.Dispose();
											num2 = 1;
											continue;
										case 1:
											break;
										}
										break;
									}
								}
								flag3 = list3.Count > 0;
								num2 = 3;
								continue;
							case 4:
								num2 = 7;
								continue;
							case 6:
								list2.Add(list3);
								num2 = 4;
								continue;
							case 5:
								num2 = 8;
								continue;
							case 8:
								break;
							}
							break;
						}
					}
					finally
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if (enumerator != null)
								{
									num2 = 2;
									continue;
								}
								break;
							case 2:
								enumerator.Dispose();
								num2 = 1;
								continue;
							case 1:
								break;
							}
							break;
						}
					}
					PolyTree polytree = new PolyTree();
					Clipper clipper = new Clipper();
					clipper.AddPaths(list2, PolyType.ptSubject, closed: false);
					clipper.AddPaths(list, PolyType.ptClip, closed: true);
					clipper.Execute(ClipType.ctIntersection, polytree, PolyFillType.pftPositive, PolyFillType.pftEvenOdd);
					List<List<IntPoint>> list4 = Clipper.OpenPathsFromPolyTree(polytree);
					PointMatrix matrix2 = new PointMatrix(rotationDegrees + (double)num);
					list4.ApplyMatrix(matrix2);
					result.AddRange(list4);
					num2 = 3;
					continue;
				}
				case 6:
					list = in_outline.Offset(infillExtendIntoPerimeter_um);
					flag2 = list.Count > 0;
					num2 = 4;
					continue;
				case 4:
					if (flag2)
					{
						num2 = 1;
						continue;
					}
					goto case 3;
				case 3:
					num2 = 0;
					continue;
				case 0:
					if (1 == 0)
					{
					}
					return;
				case 1:
				{
					num3 = (int)((double)lineSpacing * Math.Sqrt(3.0) / 2.0 + 0.5);
					PointMatrix matrix = new PointMatrix(0.0 - (rotationDegrees + (double)num));
					list.ApplyMatrix(matrix);
					aabb = new Aabb(list);
					aabb.min.X = (aabb.min.X / lineSpacing - 1) * lineSpacing;
					aabb.min.Y = (aabb.min.Y / num3 - 2) * num3;
					aabb.max.X += lineSpacing;
					aabb.max.Y += num3;
					list2 = new List<List<IntPoint>>();
					enumerator = ᜀ(aabb, lineSpacing, layerIndex).GetEnumerator();
					num2 = 5;
					continue;
				}
				}
				break;
			}
		}
	}

	public static void GenerateLineInfill(ConfigSettings config, List<List<IntPoint>> partOutline, List<List<IntPoint>> fillPolygons, double fillAngle, long linespacing_um = 0L)
	{
		int a_ = 19;
		bool flag2 = default;
		while (true)
		{
			bool flag = linespacing_um == 0;
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (flag)
					{
						num = 0;
						continue;
					}
					goto case 1;
				case 2:
					throw new Exception(Vector3FloatEx.b("诡諣胥臧蛩胫뻭闯胱音鏵雷軹\udcfb鏽痿焁瀃★樇漉Ⰻ植戏眑甓戕紗栙㰛樝䠟䌡䨣إᠧЩ", a_));
				case 0:
					if (true)
					{
					}
					flag2 = config.InfillPercent <= 0.0;
					num = 4;
					continue;
				case 4:
					if (!flag2)
					{
						linespacing_um = (int)((double)config.ExtrusionWidth_um / (config.InfillPercent / 100.0));
						num = 1;
					}
					else
					{
						num = 2;
					}
					continue;
				case 1:
					GenerateLinePaths(partOutline, fillPolygons, linespacing_um, config.InfillExtendIntoPerimeter_um, fillAngle, 0L);
					return;
				}
				break;
			}
		}
	}

	public static void GenerateLinePaths(List<List<IntPoint>> polygonToInfill, List<List<IntPoint>> infillLinesToPrint, long lineSpacing_um, long infillExtendIntoPerimeter_um, double rotation, long rotationOffset = 0L, int speed = 0)
	{
		switch (0)
		{
		}
		List<List<IntPoint>> list2 = default;
		List<List<IntPoint>> list3 = default;
		bool flag3 = default;
		Aabb aabb = default;
		int num4 = default;
		long num2 = default;
		int num3 = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = polygonToInfill.Count > 0;
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (flag)
					{
						num = 4;
						continue;
					}
					return;
				case 0:
				{
					PolyTree polytree = new PolyTree();
					Clipper clipper = new Clipper();
					clipper.AddPaths(list2, PolyType.ptSubject, closed: false);
					clipper.AddPaths(list3, PolyType.ptClip, closed: true);
					clipper.Execute(ClipType.ctIntersection, polytree, PolyFillType.pftPositive, PolyFillType.pftEvenOdd);
					List<List<IntPoint>> list4 = Clipper.OpenPathsFromPolyTree(polytree);
					PointMatrix matrix = new PointMatrix(rotation + 90.0);
					list4.ApplyMatrix(matrix);
					infillLinesToPrint.AddRange(list4);
					if (true)
					{
					}
					num = 1;
					continue;
				}
				case 4:
					list3 = polygonToInfill.Offset(infillExtendIntoPerimeter_um);
					flag3 = list3.Count > 0;
					num = 6;
					continue;
				case 6:
					if (flag3)
					{
						num = 8;
						continue;
					}
					goto case 1;
				case 1:
					num = 2;
					continue;
				case 2:
					return;
				case 8:
				{
					PointMatrix matrix2 = new PointMatrix(0.0 - (rotation + 90.0));
					list3.ApplyMatrix(matrix2);
					aabb = new Aabb(list3);
					aabb.min.X = (aabb.min.X / lineSpacing_um - 1) * lineSpacing_um - rotationOffset;
					num4 = (int)((aabb.max.X - aabb.min.X + (lineSpacing_um - 1)) / lineSpacing_um);
					list2 = new List<List<IntPoint>>();
					num2 = aabb.min.X / lineSpacing_um * lineSpacing_um;
					num3 = 0;
					num = 5;
					continue;
				}
				case 3:
				case 5:
					flag2 = num3 < num4;
					num = 9;
					continue;
				case 9:
					if (flag2)
					{
						List<IntPoint> list = new List<IntPoint>();
						list.Add(new IntPoint(num2 + num3 * lineSpacing_um, aabb.min.Y, 0L)
						{
							Speed = speed
						});
						list.Add(new IntPoint(num2 + num3 * lineSpacing_um, aabb.max.Y, 0L)
						{
							Speed = speed
						});
						list2.Add(list);
						num3++;
						num = 3;
					}
					else
					{
						num = 0;
					}
					continue;
				}
				break;
			}
		}
	}

	public static void GenerateTriangleInfill(ConfigSettings config, List<List<IntPoint>> partOutline, List<List<IntPoint>> fillPolygons, double fillAngle)
	{
		int a_ = 12;
		switch (0)
		{
		}
		int num2 = default;
		long rotationOffset = default;
		bool flag2 = default;
		bool flag3 = default;
		while (true)
		{
			bool flag = config.InfillPercent <= 0.0;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						num = 4;
						continue;
					}
					num2 = (int)((double)config.ExtrusionWidth_um / (config.InfillPercent / 100.0) * 3.0);
					rotationOffset = num2 / 2;
					GenerateLinePaths(partOutline, fillPolygons, num2, config.InfillExtendIntoPerimeter_um, fillAngle, rotationOffset);
					fillAngle += 60.0;
					flag2 = fillAngle > 360.0;
					num = 1;
					continue;
				case 4:
					if (true)
					{
					}
					throw new Exception(Vector3FloatEx.b("닚돜맞裠迢觤럦賨駪軬諮鿰蟲헴髶賸裺觼\udffe挀昂┄怆笈渊氌笎琐愒㔔挖焘稚猜㼞ᄠഢ", a_));
				case 2:
					GenerateLinePaths(partOutline, fillPolygons, num2, config.InfillExtendIntoPerimeter_um, fillAngle, rotationOffset);
					fillAngle += 60.0;
					flag3 = fillAngle > 360.0;
					num = 5;
					continue;
				case 5:
					if (flag3)
					{
						num = 3;
						continue;
					}
					goto case 7;
				case 6:
					fillAngle -= 360.0;
					num = 2;
					continue;
				case 3:
					fillAngle -= 360.0;
					num = 7;
					continue;
				case 1:
					if (flag2)
					{
						num = 6;
						continue;
					}
					goto case 2;
				case 7:
					GenerateLinePaths(partOutline, fillPolygons, num2, config.InfillExtendIntoPerimeter_um, fillAngle, rotationOffset);
					return;
				}
				break;
			}
		}
	}

	[IteratorStateMachine(typeof(ᜁ))]
	private static IEnumerable<IntPoint> ᜀ(IntPoint A_0, Aabb A_1, int A_2, int A_3)
	{
		if (true)
		{
		}
		return new ᜁ(-2)
		{
			ᜄ = A_0,
			ᜆ = A_1,
			ᜈ = A_2,
			ᜊ = A_3
		};
	}

	[IteratorStateMachine(typeof(ᜀ))]
	private static IEnumerable<IntPoint> ᜀ(Aabb A_0, int A_1, int A_2)
	{
		if (true)
		{
		}
		return new ᜀ(-2)
		{
			ᜄ = A_0,
			ᜆ = A_1,
			ᜈ = A_2
		};
	}

	static Infill()
	{
		Infill.m_ᜀ = new IntPoint(0L, 0L, 0L);
	}
}
