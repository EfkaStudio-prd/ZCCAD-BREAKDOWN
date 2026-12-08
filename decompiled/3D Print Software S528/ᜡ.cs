using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using LitCAD.ApplicationServices;
using LitCAD.DatabaseServices;
using LitMath;

internal class ᜡ : ᜐ
{
	private new enum ᜀ
	{
		ᜀ = 1,
		ᜁ
	}

	private new List<Xline> m_ᜀ = new List<Xline>();

	private new Xline ᜁ = null;

	private new ᜀ ᜂ = ᜡ.ᜀ.ᜀ;

	private new ᝊ m_ᜆ = null;

	[SpecialName]
	protected override IEnumerable<Entity> ᜌ()
	{
		return this.m_ᜀ.ToArray();
	}

	private new void ᜀ(ᜀ A_0)
	{
		int a_ = 7;
		while (true)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (A_0 != ᜡ.ᜀ.ᜀ)
					{
						if (true)
						{
						}
						num = 7;
					}
					else
					{
						ᜊ().ᜀ(_171E.ᜀ.ᜂ);
						this.m_ᜆ.ᜆ(Selections.b("渋\uf131퐜啮兰", a_));
						ᜆ().ᜄ(this.m_ᜆ);
						num = 6;
					}
					continue;
				case 3:
					num = 0;
					continue;
				case 7:
					num = 1;
					continue;
				case 1:
					num = 5;
					continue;
				case 5:
					if (A_0 == ᜡ.ᜀ.ᜁ)
					{
						ᜊ().ᜀ(_171E.ᜀ.ᜂ);
						this.m_ᜆ.ᜆ(Selections.b("渋\uf131矼\ua8e1저䥲啴", a_));
						ᜆ().ᜄ(this.m_ᜆ);
						num = 2;
					}
					else
					{
						num = 3;
					}
					continue;
				case 0:
				case 2:
				case 6:
					ᜂ = A_0;
					return;
				}
				break;
			}
		}
	}

	public override void ᜃ()
	{
		if (true)
		{
		}
		base.ᜃ();
		this.m_ᜆ = new ᝊ(ᜉ(), new Vector2(0.0, 0.0));
		this.m_ᜆ.ᜆ(ᜀ);
		this.m_ᜆ.ᜅ(ᜀ);
		ᜀ(ᜡ.ᜀ.ᜀ);
	}

	public override void ᜑ()
	{
		if (true)
		{
		}
		this.m_ᜆ.ᜈ(ᜀ);
		this.m_ᜆ.ᜇ(ᜀ);
		base.ᜑ();
	}

	public override _1752.ᜀ ᜆ(MouseEventArgs A_0)
	{
		switch (0)
		{
		}
		bool flag3 = default;
		Vector2 normalized = default;
		bool flag2 = default;
		bool flag = default;
		_1752.ᜀ result = default;
		while (true)
		{
			ᜀ ᜀ2 = ᜂ;
			ᜀ ᜀ3 = ᜀ2;
			int num = 12;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 12:
					if (ᜀ3 != ᜡ.ᜀ.ᜀ)
					{
						num = 14;
						continue;
					}
					flag3 = A_0.Button == MouseButtons.Left;
					num = 7;
					continue;
				case 7:
					if (flag3)
					{
						num = 18;
						continue;
					}
					goto case 17;
				case 10:
					num = 4;
					continue;
				case 8:
					ᜁ.direction = normalized;
					ᜁ.layerId = ᜇ().currentLayerId;
					ᜁ.color = ᜇ().currentColor;
					this.m_ᜀ.Add(ᜁ);
					ᜁ = ᜁ.Clone() as Xline;
					num = 15;
					continue;
				case 17:
					num = 11;
					continue;
				case 2:
					if (flag2)
					{
						num = 9;
						continue;
					}
					goto case 10;
				case 1:
					num2 = 1;
					goto IL_02b4;
				case 21:
					num = 16;
					continue;
				case 6:
					num = 5;
					continue;
				case 5:
					if (ᜀ3 == ᜡ.ᜀ.ᜁ)
					{
						flag2 = A_0.Button == MouseButtons.Left;
						num = 2;
					}
					else
					{
						num = 21;
					}
					continue;
				case 15:
					num = 10;
					continue;
				case 18:
					ᜁ = new Xline();
					ᜁ.basePoint = ᜊ().ᜃ();
					ᜁ.layerId = ᜇ().currentLayerId;
					ᜁ.color = ᜇ().currentColor;
					ᜀ(ᜡ.ᜀ.ᜁ);
					num = 17;
					continue;
				case 9:
					normalized = (ᜊ().ᜃ() - ᜁ.basePoint).normalized;
					num = 3;
					continue;
				case 3:
					num = ((normalized.x != 0.0) ? 1 : 19);
					continue;
				case 14:
					num = 6;
					continue;
				case 20:
					if (true)
					{
					}
					if (flag)
					{
						num = 8;
						continue;
					}
					goto case 15;
				case 19:
					num = 13;
					continue;
				case 13:
					num2 = ((normalized.y != 0.0) ? 1 : 0);
					goto IL_02b4;
				case 4:
				case 11:
				case 16:
					result = _1752.ᜀ.ᜂ();
					num = 0;
					continue;
				case 0:
					{
						return result;
					}
					IL_02b4:
					flag = (byte)num2 != 0;
					num = 20;
					continue;
				}
				break;
			}
		}
	}

	public override _1752.ᜀ ᜇ(MouseEventArgs A_0)
	{
		return _1752.ᜀ.ᜂ();
	}

	public override _1752.ᜀ ᜈ(MouseEventArgs A_0)
	{
		switch (0)
		{
		}
		_1752.ᜀ result = default;
		bool flag3 = default;
		Vector2 normalized = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = A_0.Button == MouseButtons.Middle;
			int num = 16;
			while (true)
			{
				int num3;
				int num2;
				switch (num)
				{
				case 16:
					num = ((!flag) ? 17 : 7);
					continue;
				case 7:
					result = _1752.ᜀ.ᜂ();
					num = 10;
					continue;
				case 4:
					num3 = 0;
					goto IL_00c6;
				case 11:
					num = 1;
					continue;
				case 1:
					num3 = ((ᜂ == ᜡ.ᜀ.ᜁ) ? 1 : 0);
					goto IL_00c6;
				case 3:
					if (flag3)
					{
						num = 12;
						continue;
					}
					goto case 6;
				case 6:
					result = _1752.ᜀ.ᜂ();
					num = 15;
					continue;
				case 0:
					ᜁ.direction = normalized;
					num = 13;
					continue;
				case 9:
					num2 = ((normalized.y != 0.0) ? 1 : 0);
					goto IL_0196;
				case 12:
					normalized = (ᜊ().ᜃ() - ᜁ.basePoint).normalized;
					num = 5;
					continue;
				case 5:
					num = ((normalized.x != 0.0) ? 14 : 8);
					continue;
				case 8:
					if (true)
					{
					}
					num = 9;
					continue;
				case 2:
					if (flag2)
					{
						num = 0;
						continue;
					}
					goto case 13;
				case 17:
					num = ((ᜁ != null) ? 11 : 4);
					continue;
				case 14:
					num2 = 1;
					goto IL_0196;
				case 13:
					num = 6;
					continue;
				case 10:
				case 15:
					{
						return result;
					}
					IL_00c6:
					flag3 = (byte)num3 != 0;
					num = 3;
					continue;
					IL_0196:
					flag2 = (byte)num2 != 0;
					num = 2;
					continue;
				}
				break;
			}
		}
	}

	public override _1752.ᜀ ᜉ(KeyEventArgs A_0)
	{
		bool flag2 = default;
		_1752.ᜀ result = default;
		while (true)
		{
			bool flag = A_0.KeyCode == Keys.Escape;
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (flag)
					{
						num = 5;
						continue;
					}
					goto case 0;
				case 2:
				case 3:
					if (true)
					{
					}
					num = 0;
					continue;
				case 5:
					flag2 = this.m_ᜀ.Count > 0;
					num = 1;
					continue;
				case 1:
					if (!flag2)
					{
						((_1752)this).ᜀ.ᜈ();
						num = 2;
					}
					else
					{
						num = 7;
					}
					continue;
				case 0:
					result = _1752.ᜀ.ᜂ();
					num = 4;
					continue;
				case 7:
					((_1752)this).ᜀ.ᜇ();
					num = 3;
					continue;
				case 4:
					return result;
				}
				break;
			}
		}
	}

	public override _1752.ᜀ ᜊ(KeyEventArgs A_0)
	{
		return _1752.ᜀ.ᜂ();
	}

	public override void ᜋ(Graphics A_0)
	{
		switch (0)
		{
		}
		bool flag = default;
		while (true)
		{
			List<Xline>.Enumerator enumerator = this.m_ᜀ.GetEnumerator();
			int num = 0;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 3:
					num2 = 0;
					goto IL_0138;
				case 5:
					num = 6;
					continue;
				case 6:
					num2 = ((ᜂ == ᜡ.ᜀ.ᜁ) ? 1 : 0);
					goto IL_0138;
				case 1:
				{
					_1757 obj = ((_1752)this).ᜀ.ᜊ();
					obj._1717(A_0, ᜁ);
					num = 7;
					continue;
				}
				case 7:
					return;
				case 0:
					try
					{
						num = 3;
						while (true)
						{
							switch (num)
							{
							default:
								num = 1;
								continue;
							case 1:
							{
								if (!enumerator.MoveNext())
								{
									num = 4;
									continue;
								}
								Xline current = enumerator.Current;
								_1757 obj2 = ((_1752)this).ᜀ.ᜊ();
								obj2._1717(A_0, current);
								num = 2;
								continue;
							}
							case 4:
								num = 0;
								continue;
							case 0:
								break;
							}
							break;
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
					num = 4;
					continue;
				case 2:
					if (flag)
					{
						num = 1;
						continue;
					}
					return;
				case 4:
					{
						if (ᜁ == null)
						{
							if (true)
							{
							}
							num = 3;
						}
						else
						{
							num = 5;
						}
						continue;
					}
					IL_0138:
					flag = (byte)num2 != 0;
					num = 2;
					continue;
				}
				break;
			}
		}
	}

	private new void ᜀ(_1736 A_0, ᜌ A_1)
	{
		switch (0)
		{
		}
		Vector2 normalized = default;
		bool flag3 = default;
		ᜀ ᜀ2 = default;
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			global::_1737<Vector2> obj = A_1 as global::_1737<Vector2>;
			int num = 23;
			while (true)
			{
				int num3;
				int num2;
				switch (num)
				{
				case 23:
					num = ((obj == null) ? 9 : 4);
					continue;
				case 7:
					ᜀ(ᜡ.ᜀ.ᜁ);
					num = 13;
					continue;
				case 4:
					num = 0;
					continue;
				case 0:
					num3 = ((obj.ᜂ() == _1735.ᜀ) ? 1 : 0);
					goto IL_0370;
				case 9:
					num3 = 0;
					goto IL_0370;
				case 10:
					num2 = 1;
					goto IL_01c8;
				case 17:
					num = ((normalized.x == 0.0) ? 15 : 10);
					continue;
				case 8:
					num = 14;
					continue;
				case 2:
					if (flag3)
					{
						num = 11;
						continue;
					}
					goto case 7;
				case 18:
				{
					ᜀ ᜀ3 = ᜂ;
					ᜀ2 = ᜀ3;
					num = 25;
					continue;
				}
				case 25:
					if (ᜀ2 == ᜡ.ᜀ.ᜀ)
					{
						ᜁ = new Xline();
						ᜁ.basePoint = obj.ᜁ();
						ᜁ.layerId = ᜇ().currentLayerId;
						ᜁ.color = ᜇ().currentColor;
						ᜀ(ᜡ.ᜀ.ᜁ);
						num = 20;
					}
					else
					{
						num = 1;
					}
					continue;
				case 16:
					((_1752)this).ᜀ.ᜇ();
					num = 19;
					continue;
				case 13:
				case 14:
				case 20:
					num = 24;
					continue;
				case 24:
					return;
				case 11:
					if (true)
					{
					}
					ᜁ.direction = normalized;
					ᜁ.layerId = ᜇ().currentLayerId;
					ᜁ.color = ᜇ().currentColor;
					this.m_ᜀ.Add(ᜁ);
					ᜁ = ᜁ.Clone() as Xline;
					num = 7;
					continue;
				case 3:
					num = 22;
					continue;
				case 22:
					if (ᜀ2 == ᜡ.ᜀ.ᜁ)
					{
						normalized = (obj.ᜁ() - ᜁ.basePoint).normalized;
						num = 17;
					}
					else
					{
						num = 8;
					}
					continue;
				case 21:
					if (!flag2)
					{
						((_1752)this).ᜀ.ᜈ();
						num = 12;
					}
					else
					{
						num = 16;
					}
					continue;
				case 15:
					num = 6;
					continue;
				case 6:
					num2 = ((normalized.y != 0.0) ? 1 : 0);
					goto IL_01c8;
				case 12:
				case 19:
					num = 5;
					continue;
				case 5:
					return;
				case 26:
					if (!flag)
					{
						flag2 = this.m_ᜀ.Count > 0;
						num = 21;
					}
					else
					{
						num = 18;
					}
					continue;
				case 1:
					{
						num = 3;
						continue;
					}
					IL_01c8:
					flag3 = (byte)num2 != 0;
					num = 2;
					continue;
					IL_0370:
					flag = (byte)num3 != 0;
					num = 26;
					continue;
				}
				break;
			}
		}
	}
}
