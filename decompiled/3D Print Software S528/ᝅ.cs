using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using LitCAD.ApplicationServices;
using LitCAD.DatabaseServices;
using LitMath;

internal class ᝅ : ᜟ
{
	private new enum ᜀ
	{
		ᜀ = 1,
		ᜁ,
		ᜂ
	}

	private new List<Entity> m_ᜀ = new List<Entity>();

	private new List<Entity> m_ᜁ = new List<Entity>();

	private new ᜀ ᜂ = ᝅ.ᜀ.ᜀ;

	private new Line2 m_ᜆ = default;

	private new void ᜁ()
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			Document document = ((_1752)this).ᜀ.ᜊ().get_document() as Document;
			IEnumerator<Selection> enumerator = ((_1752)this).ᜀ.ᜊ()._1739().GetEnumerator();
			try
			{
				int num = 10;
				DBObject dBObject = default;
				bool flag = default;
				while (true)
				{
					int num2;
					switch (num)
					{
					case 0:
						num = 11;
						break;
					case 11:
						num2 = ((dBObject is Entity) ? 1 : 0);
						goto IL_0158;
					case 6:
						num = 5;
						break;
					case 3:
						num = ((dBObject == null) ? 2 : 0);
						break;
					case 1:
					{
						Entity entity = dBObject as Entity;
						Entity item = entity.Clone() as Entity;
						this.m_ᜀ.Add(entity);
						this.m_ᜁ.Add(item);
						num = 6;
						break;
					}
					default:
						num = 4;
						break;
					case 4:
						if (enumerator.MoveNext())
						{
							Selection current = enumerator.Current;
							dBObject = document.database.GetObject(current.objectId);
							num = 3;
						}
						else
						{
							num = 7;
						}
						break;
					case 9:
						if (flag)
						{
							num = 1;
							break;
						}
						goto case 6;
					case 2:
						num2 = 0;
						goto IL_0158;
					case 7:
						num = 8;
						break;
					case 8:
						return;
						IL_0158:
						flag = (byte)num2 != 0;
						num = 9;
						break;
					}
				}
			}
			finally
			{
				int num = 0;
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
						num = 1;
						continue;
					case 1:
						break;
					}
					break;
				}
			}
		}
		}
	}

	[SpecialName]
	private new Vector2 ᜀ()
	{
		if (true)
		{
		}
		return this.m_ᜆ.endPoint - this.m_ᜆ.startPoint;
	}

	public override void ᜃ()
	{
		while (true)
		{
			base.ᜃ();
			bool flag = ((_1752)this).ᜀ.ᜊ()._1739().Count > 0;
			int num = 1;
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
					ᜂ = ᝅ.ᜀ.ᜀ;
					ᜊ().ᜀ(_171E.ᜀ.ᜁ);
					num = 0;
					continue;
				case 0:
					return;
				case 3:
					ᜂ = ᝅ.ᜀ.ᜁ;
					this.m_ᜆ.startPoint = ᜊ().ᜃ();
					this.m_ᜆ.endPoint = this.m_ᜆ.startPoint;
					ᜁ();
					ᜊ().ᜀ(_171E.ᜀ.ᜂ);
					if (true)
					{
					}
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	protected override void ᜄ()
	{
		using (List<Entity>.Enumerator enumerator = this.m_ᜀ.GetEnumerator())
		{
			int num = 3;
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
						Entity current = enumerator.Current;
						current.Translate(ᜀ());
						num = 2;
					}
					else
					{
						num = 0;
					}
					continue;
				case 0:
					num = 4;
					continue;
				case 4:
					break;
				}
				break;
			}
		}
		if (1 == 0)
		{
		}
	}

	protected override void ᜅ()
	{
		List<Entity>.Enumerator enumerator = this.m_ᜀ.GetEnumerator();
		try
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				default:
					num = 1;
					break;
				case 1:
					if (enumerator.MoveNext())
					{
						Entity current = enumerator.Current;
						current.Translate(-ᜀ());
						num = 2;
					}
					else
					{
						num = 0;
					}
					break;
				case 0:
					num = 3;
					break;
				case 3:
					return;
				}
			}
		}
		finally
		{
			if (true)
			{
			}
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	public override _1752.ᜀ ᜆ(MouseEventArgs A_0)
	{
		switch (0)
		{
		}
		bool flag3 = default;
		_1752.ᜀ result = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = ᜂ == ᝅ.ᜀ.ᜀ;
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (flag)
					{
						num = 8;
						continue;
					}
					flag3 = ᜂ == ᝅ.ᜀ.ᜁ;
					num = 4;
					continue;
				case 6:
					if (true)
					{
					}
					num = 3;
					continue;
				case 0:
					num = 9;
					continue;
				case 8:
					num = 1;
					continue;
				case 1:
				case 3:
				case 9:
					result = _1752.ᜀ.ᜂ();
					num = 7;
					continue;
				case 4:
					if (flag3)
					{
						num = 0;
						continue;
					}
					flag2 = ᜂ == ᝅ.ᜀ.ᜂ;
					num = 2;
					continue;
				case 2:
					if (flag2)
					{
						num = 6;
						continue;
					}
					goto case 1;
				case 7:
					return result;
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
		bool flag5 = default;
		bool flag7 = default;
		bool flag3 = default;
		bool flag6 = default;
		_1752.ᜀ result = default;
		bool flag4 = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = ᜂ == ᝅ.ᜀ.ᜀ;
			int num = 18;
			while (true)
			{
				switch (num)
				{
				case 18:
					if (flag)
					{
						num = 14;
						continue;
					}
					flag5 = ᜂ == ᝅ.ᜀ.ᜁ;
					num = 2;
					continue;
				case 13:
					num = 9;
					continue;
				case 21:
					flag7 = A_0.Button == MouseButtons.Left;
					num = 12;
					continue;
				case 12:
					if (flag7)
					{
						num = 6;
						continue;
					}
					goto case 13;
				case 10:
					ᜂ = ᝅ.ᜀ.ᜁ;
					ᜁ();
					ᜊ().ᜀ(_171E.ᜀ.ᜂ);
					num = 19;
					continue;
				case 1:
					if (flag3)
					{
						num = 17;
						continue;
					}
					goto case 4;
				case 8:
					flag6 = ((_1752)this).ᜀ.ᜊ()._1739().Count > 0;
					num = 0;
					continue;
				case 0:
					if (flag6)
					{
						num = 10;
						continue;
					}
					if (true)
					{
					}
					((_1752)this).ᜀ.ᜈ();
					num = 16;
					continue;
				case 6:
					this.m_ᜆ.endPoint = ᜊ().ᜃ();
					((_1752)this).ᜀ.ᜇ();
					num = 13;
					continue;
				case 4:
				case 5:
				case 15:
					result = _1752.ᜀ.ᜂ();
					num = 22;
					continue;
				case 2:
					if (!flag5)
					{
						flag3 = ᜂ == ᝅ.ᜀ.ᜂ;
						num = 1;
					}
					else
					{
						num = 3;
					}
					continue;
				case 17:
					num = 5;
					continue;
				case 9:
					num = 4;
					continue;
				case 16:
				case 19:
					num = 20;
					continue;
				case 14:
					flag4 = A_0.Button == MouseButtons.Right;
					num = 11;
					continue;
				case 11:
					if (flag4)
					{
						num = 8;
						continue;
					}
					goto case 20;
				case 20:
					num = 15;
					continue;
				case 3:
					flag2 = A_0.Button == MouseButtons.Left;
					num = 7;
					continue;
				case 7:
					if (flag2)
					{
						num = 21;
						continue;
					}
					goto case 9;
				case 22:
					return result;
				}
				break;
			}
		}
	}

	public override _1752.ᜀ ᜈ(MouseEventArgs A_0)
	{
		switch (0)
		{
		}
		bool flag4 = default;
		List<Entity>.Enumerator enumerator = default;
		Vector2 translation = default;
		bool flag2 = default;
		_1752.ᜀ result = default;
		bool flag3 = default;
		while (true)
		{
			bool flag = A_0.Button == MouseButtons.Right;
			int num = 10;
			while (true)
			{
				switch (num)
				{
				case 10:
					if (flag)
					{
						num = 6;
						continue;
					}
					flag4 = ᜂ == ᝅ.ᜀ.ᜀ;
					num = 9;
					continue;
				case 11:
					if (1 == 0)
					{
					}
					goto case 5;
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
								if (enumerator.MoveNext())
								{
									Entity current = enumerator.Current;
									current.Translate(translation);
									num = 0;
								}
								else
								{
									num = 4;
								}
								continue;
							case 4:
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
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
					num = 11;
					continue;
				case 9:
					if (flag4)
					{
						num = 3;
						continue;
					}
					flag2 = ᜂ == ᝅ.ᜀ.ᜁ;
					num = 7;
					continue;
				case 4:
					num = 8;
					continue;
				case 6:
					result = _1752.ᜀ.ᜃ();
					num = 1;
					continue;
				case 12:
					if (flag3)
					{
						num = 4;
						continue;
					}
					goto case 5;
				case 5:
				case 8:
					result = _1752.ᜀ.ᜂ();
					num = 2;
					continue;
				case 13:
				{
					Vector2 vector = ᜀ();
					this.m_ᜆ.endPoint = ᜊ().ᜃ();
					translation = ᜀ() - vector;
					enumerator = this.m_ᜁ.GetEnumerator();
					num = 0;
					continue;
				}
				case 3:
					num = 5;
					continue;
				case 7:
					if (!flag2)
					{
						flag3 = ᜂ == ᝅ.ᜀ.ᜂ;
						num = 12;
					}
					else
					{
						num = 13;
					}
					continue;
				case 1:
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
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 4;
						continue;
					}
					goto case 0;
				case 5:
				case 6:
					num = 0;
					continue;
				case 4:
					flag2 = this.m_ᜁ.Count > 0;
					num = 7;
					continue;
				case 7:
					if (!flag2)
					{
						((_1752)this).ᜀ.ᜈ();
						num = 6;
					}
					else
					{
						num = 2;
					}
					continue;
				case 0:
					result = _1752.ᜀ.ᜂ();
					num = 3;
					continue;
				case 3:
					if (true)
					{
					}
					return result;
				case 2:
					((_1752)this).ᜀ.ᜇ();
					num = 5;
					continue;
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
		default:
		{
			if (true)
			{
			}
			List<Entity>.Enumerator enumerator = default;
			while (true)
			{
				ᜀ ᜀ2 = ᜂ;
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
							num = 5;
							break;
						case ᝅ.ᜀ.ᜀ:
							num = 7;
							break;
						case ᝅ.ᜀ.ᜂ:
							num = 0;
							break;
						case ᝅ.ᜀ.ᜁ:
							enumerator = this.m_ᜁ.GetEnumerator();
							num = 4;
							break;
						}
						continue;
					case 2:
						return;
					case 7:
						return;
					case 1:
						num = 6;
						continue;
					case 6:
						return;
					case 5:
						num = 1;
						continue;
					case 0:
						return;
					case 4:
						try
						{
							num = 0;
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
										((_1752)this).ᜀ.ᜊ()._1717(A_0, current);
										num = 4;
									}
									else
									{
										num = 1;
									}
									continue;
								case 1:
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
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
						num = 2;
						continue;
					}
					break;
				}
			}
		}
		}
	}
}
