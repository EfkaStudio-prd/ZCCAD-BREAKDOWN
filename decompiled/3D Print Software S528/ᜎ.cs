using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LitCAD.ApplicationServices;
using LitCAD.DatabaseServices;

internal class ᜎ : _1752
{
	private new List<Layer> m_ᜀ = new List<Layer>();

	private new List<Layer> ᜁ = new List<Layer>();

	public ᜎ(List<Layer> A_0)
	{
		this.m_ᜀ.AddRange(A_0);
	}

	public override void ᜃ()
	{
		int a_ = 2;
		switch (0)
		{
		}
		bool flag2 = default;
		int num2 = default;
		bool flag3 = default;
		Layer current = default;
		bool flag = default;
		while (true)
		{
			ᜉ ᜉ2 = new ᜉ(ᜋ());
			List<Layer>.Enumerator enumerator = this.m_ᜀ.GetEnumerator();
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 6:
					flag2 = ᜁ.Count > 0;
					if (true)
					{
					}
					num = 7;
					continue;
				case 7:
					if (flag2)
					{
						num = 4;
						continue;
					}
					base.ᜀ.ᜈ();
					num = 2;
					continue;
				case 1:
				{
					string text = string.Format(Selections.b("洄䙥፧婩ᅫ乭娡篡\uee28蠣㨫騜ꤗ帯\ue4e9ꊁ것\uf7d4ꢇ\uf189붋\uf38d낏룟鴃\u0cce曁\ud8c5떛", a_), num2, this.m_ᜀ.Count);
					MessageBox.Show(text);
					num = 6;
					continue;
				}
				case 2:
					return;
				case 3:
					try
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								num = 1;
								continue;
							case 5:
								if (flag3)
								{
									num = 3;
									continue;
								}
								goto case 2;
							default:
								num = 6;
								continue;
							case 6:
								if (enumerator.MoveNext())
								{
									current = enumerator.Current;
									flag3 = ᜉ2.ᜀ(current.id);
									num = 5;
								}
								else
								{
									num = 7;
								}
								continue;
							case 3:
								ᜁ.Add(current);
								num = 2;
								continue;
							case 7:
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
					num2 = this.m_ᜀ.Count - ᜁ.Count;
					flag = num2 > 0;
					num = 0;
					continue;
				case 4:
					base.ᜀ.ᜇ();
					num = 5;
					continue;
				case 5:
					return;
				case 0:
					if (flag)
					{
						num = 1;
						continue;
					}
					goto case 6;
				}
				break;
			}
		}
	}

	public override void ᜍ()
	{
		using List<Layer>.Enumerator enumerator = ᜁ.GetEnumerator();
		int num = 3;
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
					Layer current = enumerator.Current;
					ᜋ().layerTable.Add(current);
					num = 2;
				}
				else
				{
					num = 4;
				}
				break;
			case 4:
				if (true)
				{
				}
				num = 1;
				break;
			case 1:
				return;
			}
		}
	}

	public override void ᜎ()
	{
		ᜀ();
	}

	private new void ᜀ()
	{
		using (List<Layer>.Enumerator enumerator = ᜁ.GetEnumerator())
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
						Layer current = enumerator.Current;
						current.Erase();
						num = 3;
					}
					else
					{
						num = 1;
					}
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
		if (1 == 0)
		{
		}
	}

	public override void ᜏ()
	{
		ᜀ();
		base.ᜏ();
	}

	public override void ᜐ()
	{
		base.ᜐ();
	}
}
