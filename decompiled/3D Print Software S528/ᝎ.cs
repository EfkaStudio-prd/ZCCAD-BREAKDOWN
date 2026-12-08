using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using LitCAD.ApplicationServices;
using LitCAD.DatabaseServices;
using LitMath;

internal class ᝎ
{
	internal enum ᜀ
	{
		ᜀ = 1,
		ᜁ
	}

	private _1757 m_ᜀ = null;

	private Vector2 m_ᜁ = new Vector2(0.0, 0.0);

	private Vector2 m_ᜂ = new Vector2(0.0, 0.0);

	[SpecialName]
	internal Vector2 ᜀ()
	{
		return this.m_ᜁ;
	}

	[SpecialName]
	internal void ᜁ(Vector2 A_0)
	{
		this.m_ᜁ = A_0;
	}

	[SpecialName]
	internal Vector2 ᜂ()
	{
		return this.m_ᜂ;
	}

	[SpecialName]
	internal void ᜀ(Vector2 A_0)
	{
		this.m_ᜂ = A_0;
	}

	[SpecialName]
	internal ᜀ ᜁ()
	{
		ᜀ result = default;
		while (true)
		{
			bool flag = this.m_ᜂ.x >= this.m_ᜁ.x;
			if (true)
			{
			}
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
					result = ᝎ.ᜀ.ᜁ;
					num = 1;
					continue;
				case 3:
					result = ᝎ.ᜀ.ᜀ;
					num = 0;
					continue;
				case 0:
				case 1:
					return result;
				}
				break;
			}
		}
	}

	internal ᝎ(_1757 A_0)
	{
		this.m_ᜀ = A_0;
	}

	internal void ᜀ(Graphics A_0)
	{
		IntPtr a_ = default;
		while (true)
		{
			bool flag = ᜁ() == ᝎ.ᜀ.ᜀ;
			if (true)
			{
			}
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (flag)
					{
						num = 1;
						continue;
					}
					a_ = ᜰ.ᜀ().ᜁ();
					num = 2;
					continue;
				case 1:
					a_ = ᜰ.ᜀ().ᜂ();
					num = 0;
					continue;
				case 0:
				case 2:
					_1718.ᜀ(A_0, a_, this.m_ᜁ, this.m_ᜂ);
					return;
				}
				break;
			}
		}
	}

	internal List<Selection> ᜀ(Block A_0)
	{
		switch (0)
		{
		default:
		{
			Bounding a_ = new Bounding(this.m_ᜀ.CanvasToModel(this.m_ᜁ), this.m_ᜀ.CanvasToModel(this.m_ᜂ));
			List<Selection> list = new List<Selection>();
			ᜀ ᜀ2 = ᜁ();
			IEnumerator<Entity> enumerator = A_0.GetEnumerator();
			try
			{
				int num = 9;
				bool flag4 = default;
				bool flag = default;
				Entity current = default;
				bool flag3 = default;
				bool flag2 = default;
				while (true)
				{
					switch (num)
					{
					case 7:
						num = 8;
						continue;
					case 10:
						if (flag4)
						{
							num = 0;
							continue;
						}
						flag = ᜀ2 == ᝎ.ᜀ.ᜀ;
						num = 12;
						continue;
					case 11:
						list.Add(new Selection
						{
							objectId = current.id
						});
						num = 7;
						continue;
					default:
						num = 2;
						continue;
					case 2:
						if (enumerator.MoveNext())
						{
							current = enumerator.Current;
							flag3 = false;
							flag4 = ᜀ2 == ᝎ.ᜀ.ᜁ;
							num = 10;
						}
						else
						{
							num = 13;
						}
						continue;
					case 1:
						flag3 = ᝆ.ᜁ().ᜀ(a_, current);
						num = 6;
						continue;
					case 0:
						flag3 = ᝆ.ᜁ().ᜀ(a_, current);
						num = 4;
						continue;
					case 4:
					case 6:
						flag2 = flag3;
						num = 5;
						continue;
					case 5:
						if (flag2)
						{
							num = 11;
							continue;
						}
						goto case 7;
					case 12:
						if (flag)
						{
							num = 1;
							continue;
						}
						goto case 4;
					case 13:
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
				int num = 0;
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
						num = 2;
						continue;
					case 2:
						if (1 == 0)
						{
						}
						break;
					}
					break;
				}
			}
			return list;
		}
		}
	}
}
