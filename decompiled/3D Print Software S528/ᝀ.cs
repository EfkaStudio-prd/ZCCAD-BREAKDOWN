using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using LitCAD.ApplicationServices;
using LitCAD.DatabaseServices;

internal class ᝀ : ᜟ
{
	private new enum ᜀ
	{
		ᜀ = 1,
		ᜁ,
		ᜂ
	}

	private new List<Entity> m_ᜀ = new List<Entity>();

	private new Entity ᜁ = null;

	private new _1717 ᜂ = null;

	private new double m_ᜆ = 0.0;

	private new ᜀ m_ᜇ = ᝀ.ᜀ.ᜀ;

	public override void ᜃ()
	{
		int a_ = 5;
		switch (0)
		{
		}
		bool flag2 = default;
		IEnumerator<Selection> enumerator = default;
		while (true)
		{
			base.ᜃ();
			bool flag = ᜉ()._1739().Count == 1;
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (flag)
					{
						if (true)
						{
						}
						num = 0;
						continue;
					}
					goto case 5;
				case 5:
					flag2 = ᜁ == null;
					num = 1;
					continue;
				case 1:
					if (flag2)
					{
						num = 2;
						continue;
					}
					goto case 4;
				case 0:
					enumerator = ᜉ()._1739().GetEnumerator();
					num = 3;
					continue;
				case 2:
					ᜉ()._1739().Clear();
					num = 4;
					continue;
				case 3:
					try
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							default:
								num = 4;
								continue;
							case 4:
							{
								if (!enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								Selection current = enumerator.Current;
								Entity entity = ᜋ().GetObject(current.objectId) as Entity;
								ᜁ = entity;
								ᜂ = ᜮ.ᜀ().ᜀ(ᜁ);
								num = 0;
								continue;
							}
							case 0:
							case 3:
								num = 1;
								continue;
							case 1:
								break;
							}
							break;
						}
					}
					finally
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								if (enumerator != null)
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								enumerator.Dispose();
								num = 2;
								continue;
							case 2:
								break;
							}
							break;
						}
					}
					num = 5;
					continue;
				case 4:
				{
					this.m_ᜇ = ᝀ.ᜀ.ᜀ;
					ᜊ().ᜀ(_171E.ᜀ.ᜂ);
					ᜩ ᜩ2 = new ᜩ(ᜉ(), 0.0);
					ᜩ2.ᜆ(Selections.b("怅\uf333\u243a阕닣쨉䥲啴", a_));
					ᜆ().ᜄ(ᜩ2);
					ᜩ2.ᜆ(ᜀ);
					ᜩ2.ᜅ(ᜀ);
					return;
				}
				}
				break;
			}
		}
	}

	protected override void ᜄ()
	{
		using List<Entity>.Enumerator enumerator = this.m_ᜀ.GetEnumerator();
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				num = 3;
				break;
			case 3:
				if (enumerator.MoveNext())
				{
					Entity current = enumerator.Current;
					((_1752)this).ᜀ.ᜊ()._171A(current);
					num = 1;
				}
				else
				{
					num = 2;
				}
				break;
			case 2:
				if (true)
				{
				}
				num = 4;
				break;
			case 4:
				return;
			}
		}
	}

	protected override void ᜅ()
	{
		using (List<Entity>.Enumerator enumerator = this.m_ᜀ.GetEnumerator())
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = 4;
					continue;
				case 4:
					if (enumerator.MoveNext())
					{
						Entity current = enumerator.Current;
						current.Erase();
						num = 1;
					}
					else
					{
						num = 3;
					}
					continue;
				case 3:
					num = 0;
					continue;
				case 0:
					break;
				}
				break;
			}
		}
		if (1 == 0)
		{
		}
	}

	public override _1752.ᜀ ᜆ(MouseEventArgs A_0)
	{
		switch (0)
		{
		}
		bool flag2 = default;
		_1752.ᜀ result = default;
		bool flag = default;
		while (true)
		{
			ᜀ ᜀ2 = this.m_ᜇ;
			ᜀ ᜀ3 = ᜀ2;
			int num = 5;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 5:
					num = ᜀ3 switch
					{
						ᝀ.ᜀ.ᜁ => 10, 
						ᝀ.ᜀ.ᜂ => 3, 
						ᝀ.ᜀ.ᜀ => 13, 
						_ => 17, 
					};
					continue;
				case 3:
					num = ((A_0.Button != MouseButtons.Left) ? 4 : 8);
					continue;
				case 18:
					num = 9;
					continue;
				case 6:
				case 12:
					num = 16;
					continue;
				case 4:
					num2 = 0;
					goto IL_0105;
				case 0:
					if (flag2)
					{
						num = 15;
						continue;
					}
					goto case 16;
				case 8:
					num = 11;
					continue;
				case 11:
					num2 = ((ᜂ != null) ? 1 : 0);
					goto IL_0105;
				case 1:
				case 9:
				case 10:
				case 13:
					if (true)
					{
					}
					result = _1752.ᜀ.ᜂ();
					num = 7;
					continue;
				case 15:
					flag = ᜂ._1713(this.m_ᜆ, ᜊ().ᜃ());
					num = 14;
					continue;
				case 14:
					if (!flag)
					{
						((_1752)this).ᜀ.ᜈ();
						num = 12;
					}
					else
					{
						num = 2;
					}
					continue;
				case 17:
					num = 18;
					continue;
				case 2:
					this.m_ᜀ.Add(ᜂ._1712());
					((_1752)this).ᜀ.ᜇ();
					num = 6;
					continue;
				case 16:
					num = 1;
					continue;
				case 7:
					{
						return result;
					}
					IL_0105:
					flag2 = (byte)num2 != 0;
					num = 0;
					continue;
				}
				break;
			}
		}
	}

	public override _1752.ᜀ ᜇ(MouseEventArgs A_0)
	{
		switch (0)
		{
		}
		bool flag = default;
		_1752.ᜀ result = default;
		bool flag2 = default;
		IEnumerator<Selection> enumerator = default;
		while (true)
		{
			ᜀ ᜀ2 = this.m_ᜇ;
			ᜀ ᜀ3 = ᜀ2;
			int num = 11;
			while (true)
			{
				switch (num)
				{
				case 11:
					switch (ᜀ3)
					{
					default:
						num = 14;
						break;
					case ᝀ.ᜀ.ᜁ:
						if (true)
						{
						}
						flag = A_0.Button == MouseButtons.Right;
						num = 5;
						break;
					case ᝀ.ᜀ.ᜂ:
						num = 6;
						break;
					case ᝀ.ᜀ.ᜀ:
						num = 9;
						break;
					}
					continue;
				case 1:
				case 8:
					num = 7;
					continue;
				case 5:
					if (flag)
					{
						num = 10;
						continue;
					}
					goto case 7;
				case 7:
					num = 3;
					continue;
				case 0:
				case 3:
				case 6:
				case 9:
					result = _1752.ᜀ.ᜂ();
					num = 13;
					continue;
				case 10:
					flag2 = ᜉ()._1739().Count > 0;
					num = 2;
					continue;
				case 2:
					if (flag2)
					{
						num = 15;
						continue;
					}
					((_1752)this).ᜀ.ᜈ();
					num = 8;
					continue;
				case 12:
					num = 0;
					continue;
				case 15:
					enumerator = ((_1752)this).ᜀ.ᜊ()._1739().GetEnumerator();
					num = 4;
					continue;
				case 14:
					num = 12;
					continue;
				case 4:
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
								if (enumerator.MoveNext())
								{
									Selection current = enumerator.Current;
									DBObject dBObject = ᜋ().GetObject(current.objectId);
									ᜁ = dBObject as Entity;
									ᜂ = ᜮ.ᜀ().ᜀ(ᜁ);
									num = 4;
								}
								else
								{
									num = 0;
								}
								continue;
							case 0:
							case 4:
								num = 2;
								continue;
							case 2:
								break;
							}
							break;
						}
					}
					finally
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							default:
								if (enumerator != null)
								{
									num = 1;
									continue;
								}
								break;
							case 1:
								enumerator.Dispose();
								num = 0;
								continue;
							case 0:
								break;
							}
							break;
						}
					}
					ᜊ().ᜀ(_171E.ᜀ.ᜂ);
					this.m_ᜇ = ᝀ.ᜀ.ᜂ;
					num = 1;
					continue;
				case 13:
					return result;
				}
				break;
			}
		}
	}

	public override _1752.ᜀ ᜈ(MouseEventArgs A_0)
	{
		bool flag2 = default;
		_1752.ᜀ result = default;
		while (true)
		{
			bool flag = this.m_ᜇ == ᝀ.ᜀ.ᜂ;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						if (true)
						{
						}
						num = 1;
						continue;
					}
					goto case 6;
				case 5:
					num = 6;
					continue;
				case 4:
					ᜂ._1713(this.m_ᜆ, ᜊ().ᜃ());
					num = 5;
					continue;
				case 1:
					flag2 = ᜂ != null;
					num = 3;
					continue;
				case 3:
					if (flag2)
					{
						num = 4;
						continue;
					}
					goto case 5;
				case 6:
					result = _1752.ᜀ.ᜂ();
					num = 2;
					continue;
				case 2:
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
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (flag)
					{
						num = 0;
						continue;
					}
					goto case 3;
				case 2:
				case 4:
					num = 3;
					continue;
				case 0:
					flag2 = this.m_ᜀ.Count > 0;
					num = 7;
					continue;
				case 7:
					if (true)
					{
					}
					if (!flag2)
					{
						((_1752)this).ᜀ.ᜈ();
						num = 2;
					}
					else
					{
						num = 6;
					}
					continue;
				case 3:
					result = _1752.ᜀ.ᜂ();
					num = 1;
					continue;
				case 6:
					((_1752)this).ᜀ.ᜇ();
					num = 4;
					continue;
				case 1:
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
		bool flag = default;
		while (true)
		{
			int num = 6;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 6:
					if (true)
					{
					}
					num = ((ᜂ == null) ? 4 : 3);
					continue;
				case 3:
					num = 0;
					continue;
				case 0:
					num2 = ((ᜂ._1712() != null) ? 1 : 0);
					goto IL_0084;
				case 2:
					ᜉ()._1717(A_0, ᜂ._1712());
					num = 1;
					continue;
				case 1:
					return;
				case 5:
					if (flag)
					{
						num = 2;
						continue;
					}
					return;
				case 4:
					{
						num2 = 0;
						goto IL_0084;
					}
					IL_0084:
					flag = (byte)num2 != 0;
					num = 5;
					continue;
				}
				break;
			}
		}
	}

	private new void ᜀ(_1736 A_0, ᜌ A_1)
	{
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			global::_1737<double> obj = A_1 as global::_1737<double>;
			int num = 9;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 9:
					num = ((obj == null) ? 3 : 11);
					continue;
				case 3:
					num2 = 0;
					goto IL_0130;
				case 11:
					num = 0;
					continue;
				case 0:
					num2 = ((obj.ᜂ() == _1735.ᜀ) ? 1 : 0);
					goto IL_0130;
				case 4:
				case 7:
					num = 5;
					continue;
				case 1:
					this.m_ᜆ = Math.Abs(obj.ᜁ());
					flag2 = ᜁ != null;
					num = 6;
					continue;
				case 6:
					if (!flag2)
					{
						this.m_ᜇ = ᝀ.ᜀ.ᜁ;
						ᜊ().ᜀ(_171E.ᜀ.ᜁ);
						num = 7;
					}
					else
					{
						num = 10;
					}
					continue;
				case 10:
					if (true)
					{
					}
					ᜊ().ᜀ(_171E.ᜀ.ᜂ);
					this.m_ᜇ = ᝀ.ᜀ.ᜂ;
					num = 4;
					continue;
				case 8:
					if (!flag)
					{
						((_1752)this).ᜀ.ᜈ();
						num = 2;
					}
					else
					{
						num = 1;
					}
					continue;
				case 2:
				case 5:
					{
						A_0.ᜈ(ᜀ);
						A_0.ᜇ(ᜀ);
						return;
					}
					IL_0130:
					flag = (byte)num2 != 0;
					num = 8;
					continue;
				}
				break;
			}
		}
	}
}
