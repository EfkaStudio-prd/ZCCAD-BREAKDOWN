using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using LitCAD.ApplicationServices;
using LitCAD.DatabaseServices;
using LitMath;

internal class ᝌ : ᜐ
{
	private new enum ᜀ
	{
		ᜀ = 1,
		ᜁ
	}

	private new List<Line> m_ᜀ = new List<Line>();

	private new Line ᜁ = null;

	private new ᜀ ᜂ = ᝌ.ᜀ.ᜀ;

	private new ᝊ m_ᜆ = null;

	[SpecialName]
	protected override IEnumerable<Entity> ᜌ()
	{
		return this.m_ᜀ.ToArray();
	}

	public override void ᜃ()
	{
		int a_ = 15;
		if (true)
		{
		}
		base.ᜃ();
		ᜂ = ᝌ.ᜀ.ᜀ;
		ᜊ().ᜀ(_171E.ᜀ.ᜂ);
		this.m_ᜆ = new ᝊ(ᜉ(), new Vector2(0.0, 0.0));
		this.m_ᜆ.ᜆ(Selections.b("瘓\ue929夏眸匶숊䝼彾", a_));
		ᜆ().ᜄ(this.m_ᜆ);
		this.m_ᜆ.ᜆ(ᜀ);
		this.m_ᜆ.ᜅ(ᜀ);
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
		int a_ = 6;
		switch (0)
		{
		}
		bool flag2 = default;
		bool flag3 = default;
		_1752.ᜀ result = default;
		bool flag4 = default;
		while (true)
		{
			bool flag = ᜂ == ᝌ.ᜀ.ᜀ;
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (flag)
					{
						num = 1;
						continue;
					}
					flag2 = ᜂ == ᝌ.ᜀ.ᜁ;
					if (true)
					{
					}
					num = 11;
					continue;
				case 6:
					ᜁ.endPoint = ᜊ().ᜃ();
					ᜁ.layerId = ᜇ().currentLayerId;
					ᜁ.color = ᜇ().currentColor;
					this.m_ᜀ.Add(ᜁ);
					ᜁ = new Line();
					ᜁ.startPoint = ᜊ().ᜃ();
					ᜁ.endPoint = ᜊ().ᜃ();
					ᜁ.layerId = ᜇ().currentLayerId;
					ᜁ.color = ᜇ().currentColor;
					num = 8;
					continue;
				case 9:
					flag3 = A_0.Button == MouseButtons.Left;
					num = 0;
					continue;
				case 0:
					if (flag3)
					{
						num = 6;
						continue;
					}
					goto case 8;
				case 7:
					ᜁ = new Line();
					ᜁ.startPoint = ᜊ().ᜃ();
					ᜁ.endPoint = ᜊ().ᜃ();
					ᜁ.layerId = ᜇ().currentLayerId;
					ᜁ.color = ᜇ().currentColor;
					this.m_ᜆ.ᜆ(Selections.b("漄\uf032朥渣줟䡱味", a_));
					ᜂ = ᝌ.ᜀ.ᜁ;
					num = 3;
					continue;
				case 10:
				case 12:
					result = _1752.ᜀ.ᜂ();
					num = 4;
					continue;
				case 1:
					flag4 = A_0.Button == MouseButtons.Left;
					num = 2;
					continue;
				case 2:
					if (flag4)
					{
						num = 7;
						continue;
					}
					goto case 3;
				case 8:
					num = 10;
					continue;
				case 11:
					if (flag2)
					{
						num = 9;
						continue;
					}
					goto case 10;
				case 3:
					num = 12;
					continue;
				case 4:
					return result;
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
		bool flag2 = default;
		_1752.ᜀ result = default;
		while (true)
		{
			bool flag = A_0.Button == MouseButtons.Middle;
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (flag)
					{
						num = 0;
						continue;
					}
					flag2 = ᜁ != null;
					num = 1;
					continue;
				case 4:
					ᜁ.endPoint = ᜊ().ᜃ();
					num = 5;
					continue;
				case 1:
					if (flag2)
					{
						num = 4;
						continue;
					}
					goto case 5;
				case 0:
					result = _1752.ᜀ.ᜂ();
					num = 3;
					continue;
				case 5:
					if (true)
					{
					}
					result = _1752.ᜀ.ᜂ();
					num = 2;
					continue;
				case 2:
				case 3:
					return result;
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						num = 6;
						continue;
					}
					goto case 1;
				case 4:
				case 5:
					num = 1;
					continue;
				case 6:
					flag2 = this.m_ᜀ.Count > 0;
					num = 2;
					continue;
				case 2:
					if (!flag2)
					{
						((_1752)this).ᜀ.ᜈ();
						num = 4;
					}
					else
					{
						num = 7;
					}
					continue;
				case 7:
					if (true)
					{
					}
					((_1752)this).ᜀ.ᜇ();
					num = 5;
					continue;
				case 1:
					result = _1752.ᜀ.ᜂ();
					num = 3;
					continue;
				case 3:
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
			List<Line>.Enumerator enumerator = this.m_ᜀ.GetEnumerator();
			if (true)
			{
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 3;
						continue;
					}
					return;
				case 0:
					try
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								num = 1;
								continue;
							case 1:
								if (enumerator.MoveNext())
								{
									Line current = enumerator.Current;
									_1757 obj2 = ((_1752)this).ᜀ.ᜊ();
									obj2._1717(A_0, current);
									num = 3;
								}
								else
								{
									num = 2;
								}
								continue;
							case 2:
								num = 4;
								continue;
							case 4:
								break;
							}
							break;
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
					flag = ᜁ != null;
					num = 1;
					continue;
				case 3:
				{
					_1757 obj = ((_1752)this).ᜀ.ᜊ();
					obj._1717(A_0, ᜁ);
					num = 2;
					continue;
				}
				case 2:
					return;
				}
				break;
			}
		}
	}

	private new void ᜀ(_1736 A_0, ᜌ A_1)
	{
		int a_ = 16;
		switch (0)
		{
		}
		bool flag2 = default;
		ᜀ ᜀ2 = default;
		bool flag = default;
		while (true)
		{
			global::_1737<Vector2> obj = A_1 as global::_1737<Vector2>;
			int num = 8;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 8:
					num = ((obj == null) ? 1 : 18);
					continue;
				case 7:
					flag2 = this.m_ᜀ.Count > 0;
					num = 5;
					continue;
				case 5:
					if (flag2)
					{
						num = 2;
						continue;
					}
					((_1752)this).ᜀ.ᜈ();
					num = 13;
					continue;
				case 6:
					if (ᜀ2 != ᝌ.ᜀ.ᜀ)
					{
						num = 17;
						continue;
					}
					ᜁ = new Line();
					ᜁ.startPoint = obj.ᜁ();
					ᜁ.endPoint = obj.ᜁ();
					ᜁ.layerId = ᜇ().currentLayerId;
					ᜁ.color = ᜇ().currentColor;
					ᜂ = ᝌ.ᜀ.ᜁ;
					num = 14;
					continue;
				case 18:
					num = 3;
					continue;
				case 3:
					num2 = ((obj.ᜂ() == _1735.ᜁ) ? 1 : 0);
					goto IL_026c;
				case 0:
				case 13:
					num = 16;
					continue;
				case 16:
					return;
				case 2:
					((_1752)this).ᜀ.ᜇ();
					num = 0;
					continue;
				case 10:
					num = 11;
					continue;
				case 11:
					return;
				case 4:
					return;
				case 1:
					num2 = 1;
					goto IL_026c;
				case 15:
					if (!flag)
					{
						this.m_ᜆ.ᜆ(Selections.b("甒\uee28紻砹쌉䙻幽", a_));
						ᜆ().ᜄ(this.m_ᜆ);
						ᜀ ᜀ3 = ᜂ;
						ᜀ2 = ᜀ3;
						if (true)
						{
						}
						num = 6;
					}
					else
					{
						num = 7;
					}
					continue;
				case 14:
					return;
				case 17:
					num = 9;
					continue;
				case 9:
					num = 12;
					continue;
				case 12:
					{
						if (ᜀ2 == ᝌ.ᜀ.ᜁ)
						{
							ᜁ.endPoint = obj.ᜁ();
							ᜁ.layerId = ᜇ().currentLayerId;
							ᜁ.color = ᜇ().currentColor;
							this.m_ᜀ.Add(ᜁ);
							ᜁ = new Line();
							ᜁ.startPoint = obj.ᜁ();
							ᜁ.endPoint = obj.ᜁ();
							ᜁ.layerId = ᜇ().currentLayerId;
							ᜁ.color = ᜇ().currentColor;
							num = 4;
						}
						else
						{
							num = 10;
						}
						continue;
					}
					IL_026c:
					flag = (byte)num2 != 0;
					num = 15;
					continue;
				}
				break;
			}
		}
	}
}
