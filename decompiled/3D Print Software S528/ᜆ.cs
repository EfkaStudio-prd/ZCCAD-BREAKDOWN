using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using LitCAD.ApplicationServices;
using LitCAD.DatabaseServices;
using LitMath;

internal class ᜆ : ᜟ
{
	private new enum ᜀ
	{
		ᜀ = 1,
		ᜁ,
		ᜂ,
		ᜃ
	}

	private new List<Entity> m_ᜀ = new List<Entity>();

	private new List<Entity> ᜁ = new List<Entity>();

	private new bool ᜂ = false;

	private new Line m_ᜆ = null;

	private new ᜀ m_ᜇ = global::ᜆ.ᜀ.ᜀ;

	public override void ᜃ()
	{
		switch (0)
		{
		}
		IEnumerator<Selection> enumerator = default;
		bool flag3 = default;
		bool flag2 = default;
		Entity entity = default;
		while (true)
		{
			base.ᜃ();
			bool flag = ᜉ()._1739().Count > 0;
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (flag)
					{
						num = 7;
						continue;
					}
					goto case 0;
				case 7:
					if (true)
					{
					}
					enumerator = ᜉ()._1739().GetEnumerator();
					num = 2;
					continue;
				case 0:
					flag3 = this.m_ᜀ.Count > 0;
					num = 3;
					continue;
				case 3:
					if (flag3)
					{
						num = 6;
						continue;
					}
					ᜉ()._1739().Clear();
					this.m_ᜇ = global::ᜆ.ᜀ.ᜀ;
					ᜊ().ᜀ(_171E.ᜀ.ᜁ);
					num = 4;
					continue;
				case 2:
					try
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 5:
								num = 3;
								continue;
							case 7:
								if (flag2)
								{
									num = 6;
									continue;
								}
								goto case 5;
							default:
								num = 4;
								continue;
							case 4:
								if (enumerator.MoveNext())
								{
									Selection current = enumerator.Current;
									entity = ᜋ().GetObject(current.objectId) as Entity;
									flag2 = entity != null;
									num = 7;
								}
								else
								{
									num = 1;
								}
								continue;
							case 6:
								this.m_ᜀ.Add(entity);
								num = 5;
								continue;
							case 1:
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
					num = 0;
					continue;
				case 4:
					return;
				case 6:
					ᜊ().ᜀ(_171E.ᜀ.ᜂ);
					this.m_ᜇ = global::ᜆ.ᜀ.ᜁ;
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	protected override void ᜄ()
	{
		using List<Entity>.Enumerator enumerator = ᜁ.GetEnumerator();
		int num = 2;
		while (true)
		{
			switch (num)
			{
			default:
				num = 0;
				break;
			case 0:
				if (enumerator.MoveNext())
				{
					Entity current = enumerator.Current;
					((_1752)this).ᜀ.ᜊ()._171A(current);
					num = 4;
				}
				else
				{
					num = 1;
				}
				break;
			case 1:
				if (true)
				{
				}
				num = 3;
				break;
			case 3:
				return;
			}
		}
	}

	protected override void ᜅ()
	{
		using (List<Entity>.Enumerator enumerator = ᜁ.GetEnumerator())
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = 3;
					continue;
				case 3:
					if (enumerator.MoveNext())
					{
						Entity current = enumerator.Current;
						current.Erase();
						num = 1;
					}
					else
					{
						num = 4;
					}
					continue;
				case 4:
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
		bool flag = default;
		_1752.ᜀ result = default;
		while (true)
		{
			ᜀ ᜀ2 = this.m_ᜇ;
			ᜀ ᜀ3 = ᜀ2;
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 3:
					switch (ᜀ3)
					{
					default:
						num = 11;
						break;
					case global::ᜆ.ᜀ.ᜂ:
						flag2 = A_0.Button == MouseButtons.Left;
						num = 9;
						break;
					case global::ᜆ.ᜀ.ᜀ:
						num = 13;
						break;
					case global::ᜆ.ᜀ.ᜁ:
						flag = A_0.Button == MouseButtons.Left;
						num = 4;
						break;
					}
					continue;
				case 8:
					num = 0;
					continue;
				case 9:
					if (flag2)
					{
						num = 6;
						continue;
					}
					goto case 8;
				case 1:
					num = 5;
					continue;
				case 11:
					num = 1;
					continue;
				case 6:
					this.m_ᜆ.endPoint = ᜊ().ᜃ();
					ᜀ();
					this.m_ᜇ = global::ᜆ.ᜀ.ᜃ;
					((_1752)this).ᜀ.ᜇ();
					num = 8;
					continue;
				case 0:
				case 5:
				case 10:
				case 13:
					result = _1752.ᜀ.ᜂ();
					num = 2;
					continue;
				case 2:
					if (true)
					{
					}
					return result;
				case 12:
					this.m_ᜆ = new Line();
					this.m_ᜆ.startPoint = ᜊ().ᜃ();
					this.m_ᜆ.endPoint = this.m_ᜆ.startPoint;
					this.m_ᜇ = global::ᜆ.ᜀ.ᜂ;
					num = 7;
					continue;
				case 4:
					if (flag)
					{
						num = 12;
						continue;
					}
					goto case 7;
				case 7:
					num = 10;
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
		bool flag2 = default;
		_1752.ᜀ result = default;
		IEnumerator<Selection> enumerator = default;
		while (true)
		{
			ᜀ ᜀ2 = this.m_ᜇ;
			ᜀ ᜀ3 = ᜀ2;
			int num = 14;
			while (true)
			{
				switch (num)
				{
				case 14:
					switch (ᜀ3)
					{
					default:
						num = 9;
						break;
					case global::ᜆ.ᜀ.ᜁ:
						num = 12;
						break;
					case global::ᜆ.ᜀ.ᜃ:
						num = 7;
						break;
					case global::ᜆ.ᜀ.ᜀ:
						flag = A_0.Button == MouseButtons.Right;
						num = 1;
						break;
					case global::ᜆ.ᜀ.ᜂ:
						num = 11;
						break;
					}
					continue;
				case 0:
				case 16:
					num = 5;
					continue;
				case 13:
					flag2 = ᜉ()._1739().Count > 0;
					num = 3;
					continue;
				case 3:
					if (true)
					{
					}
					if (flag2)
					{
						num = 10;
						continue;
					}
					((_1752)this).ᜀ.ᜈ();
					num = 0;
					continue;
				case 1:
					if (flag)
					{
						num = 13;
						continue;
					}
					goto case 5;
				case 5:
					num = 8;
					continue;
				case 7:
				case 8:
				case 11:
				case 12:
				case 15:
					result = _1752.ᜀ.ᜂ();
					num = 4;
					continue;
				case 10:
					enumerator = ((_1752)this).ᜀ.ᜊ()._1739().GetEnumerator();
					num = 2;
					continue;
				case 6:
					num = 15;
					continue;
				case 2:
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
								if (enumerator.MoveNext())
								{
									Selection current = enumerator.Current;
									DBObject dBObject = ᜋ().GetObject(current.objectId);
									Entity item = dBObject as Entity;
									this.m_ᜀ.Add(item);
									num = 1;
								}
								else
								{
									num = 4;
								}
								continue;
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
						num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								if (enumerator != null)
								{
									num = 2;
									continue;
								}
								break;
							case 2:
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
					this.m_ᜇ = global::ᜆ.ᜀ.ᜁ;
					num = 16;
					continue;
				case 9:
					num = 6;
					continue;
				case 4:
					return result;
				}
				break;
			}
		}
	}

	public override _1752.ᜀ ᜈ(MouseEventArgs A_0)
	{
		_1752.ᜀ result = default;
		while (true)
		{
			bool flag = this.m_ᜇ == global::ᜆ.ᜀ.ᜂ;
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
					goto case 1;
				case 1:
					result = _1752.ᜀ.ᜂ();
					num = 2;
					continue;
				case 3:
					this.m_ᜆ.endPoint = ᜊ().ᜃ();
					ᜀ();
					num = 1;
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
		_1752.ᜀ result = default;
		while (true)
		{
			bool flag = A_0.KeyCode == Keys.Escape;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flag)
					{
						num = 3;
						continue;
					}
					goto case 1;
				case 1:
					result = _1752.ᜀ.ᜂ();
					if (true)
					{
					}
					num = 0;
					continue;
				case 3:
					((_1752)this).ᜀ.ᜈ();
					num = 1;
					continue;
				case 0:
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
		bool flag2 = default;
		List<Entity>.Enumerator enumerator = default;
		while (true)
		{
			bool flag = this.m_ᜇ == global::ᜆ.ᜀ.ᜂ;
			int num = 7;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 7:
					if (flag)
					{
						num = 6;
						continue;
					}
					goto case 8;
				case 10:
					return;
				case 9:
					num2 = 1;
					goto IL_00e6;
				case 6:
					ᜉ()._1717(A_0, this.m_ᜆ);
					num = 8;
					continue;
				case 8:
					num = 3;
					continue;
				case 3:
					num = ((this.m_ᜇ == global::ᜆ.ᜀ.ᜂ) ? 9 : 0);
					continue;
				case 0:
					num = 1;
					continue;
				case 1:
					num2 = ((this.m_ᜇ == global::ᜆ.ᜀ.ᜃ) ? 1 : 0);
					goto IL_00e6;
				case 2:
					if (flag2)
					{
						num = 5;
						continue;
					}
					return;
				case 4:
					try
					{
						num = 4;
						while (true)
						{
							switch (num)
							{
							default:
								num = 2;
								continue;
							case 2:
								if (enumerator.MoveNext())
								{
									Entity current = enumerator.Current;
									ᜉ()._1717(A_0, current);
									num = 1;
								}
								else
								{
									num = 0;
								}
								continue;
							case 0:
								num = 3;
								continue;
							case 3:
								break;
							}
							break;
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
					if (true)
					{
					}
					num = 10;
					continue;
				case 5:
					{
						enumerator = ᜁ.GetEnumerator();
						num = 4;
						continue;
					}
					IL_00e6:
					flag2 = (byte)num2 != 0;
					num = 2;
					continue;
				}
				break;
			}
		}
	}

	private new void ᜀ()
	{
		switch (0)
		{
		}
		Matrix3 transform = global::ᜅ.ᜁ(new Line2(this.m_ᜆ.startPoint, this.m_ᜆ.endPoint));
		ᜁ.Clear();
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
						Entity entity = current.Clone() as Entity;
						entity.TransformBy(transform);
						ᜁ.Add(entity);
						num = 0;
					}
					else
					{
						num = 3;
					}
					continue;
				case 3:
					num = 1;
					continue;
				case 1:
					break;
				}
				break;
			}
		}
		if (1 == 0)
		{
		}
	}
}
