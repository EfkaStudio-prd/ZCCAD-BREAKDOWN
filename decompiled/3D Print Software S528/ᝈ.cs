using System;
using System.Collections;
using System.Collections.Generic;
using LitCAD.ApplicationServices;
using LitCAD.Colors;

internal class ᝈ : IEnumerable<Color>
{
	private Dictionary<Color, string> m_ᜀ = new Dictionary<Color, string>();

	private List<Color> m_ᜁ = new List<Color>();

	public ᝈ()
	{
		ᜀ();
	}

	private void ᜀ()
	{
		int a_ = 18;
		if (true)
		{
		}
		this.m_ᜀ.Add(Color.ByLayer, Color.ByLayer.Name);
		this.m_ᜀ.Add(Color.ByBlock, Color.ByBlock.Name);
		this.m_ᜀ.Add(Color.FromRGB(byte.MaxValue, 0, 0), Selections.b("혍", a_));
		this.m_ᜀ.Add(Color.FromRGB(byte.MaxValue, byte.MaxValue, 0), Selections.b("냭", a_));
		this.m_ᜀ.Add(Color.FromRGB(0, byte.MaxValue, 0), Selections.b("謍", a_));
		this.m_ᜀ.Add(Color.FromRGB(0, byte.MaxValue, byte.MaxValue), Selections.b("⛤", a_));
		this.m_ᜀ.Add(Color.FromRGB(0, 0, byte.MaxValue), Selections.b("꧷", a_));
		this.m_ᜀ.Add(Color.FromRGB(byte.MaxValue, 0, byte.MaxValue), Selections.b("缞퐋", a_));
		this.m_ᜀ.Add(Color.FromRGB(byte.MaxValue, byte.MaxValue, byte.MaxValue), Selections.b("अ", a_));
	}

	public string ᜀ(Color A_0)
	{
		string result = default;
		while (true)
		{
			bool flag = this.m_ᜀ.ContainsKey(A_0);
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
						num = 0;
						continue;
					}
					result = A_0.Name;
					num = 2;
					continue;
				case 0:
					result = this.m_ᜀ[A_0];
					num = 1;
					continue;
				case 1:
				case 2:
					return result;
				}
				break;
			}
		}
	}

	public bool ᜁ(Color A_0)
	{
		bool result = default;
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
					num = (this.m_ᜀ.ContainsKey(A_0) ? 5 : 4);
					continue;
				case 2:
					result = false;
					num = 1;
					continue;
				case 5:
					num2 = 1;
					goto IL_0094;
				case 4:
					num = 3;
					continue;
				case 3:
					num2 = (this.m_ᜁ.Contains(A_0) ? 1 : 0);
					goto IL_0094;
				case 0:
					if (!flag)
					{
						this.m_ᜁ.Add(A_0);
						result = true;
						num = 7;
					}
					else
					{
						num = 2;
					}
					continue;
				case 1:
				case 7:
					{
						return result;
					}
					IL_0094:
					flag = (byte)num2 != 0;
					if (true)
					{
					}
					num = 0;
					continue;
				}
				break;
			}
		}
	}

	public void ᜂ()
	{
		this.m_ᜁ.Clear();
	}

	public IEnumerator<Color> GetEnumerator()
	{
		switch (0)
		{
		}
		List<Color>.Enumerator enumerator2 = default;
		IEnumerator<Color> result = default;
		while (true)
		{
			List<Color> list = new List<Color>(this.m_ᜀ.Count + this.m_ᜁ.Count);
			Dictionary<Color, string>.KeyCollection.Enumerator enumerator = this.m_ᜀ.Keys.GetEnumerator();
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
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
							{
								if (!enumerator.MoveNext())
								{
									num = 4;
									continue;
								}
								Color current2 = enumerator.Current;
								list.Add(current2);
								num = 2;
								continue;
							}
							case 4:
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
					enumerator2 = this.m_ᜁ.GetEnumerator();
					num = 2;
					continue;
				case 2:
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
								if (true)
								{
								}
								if (enumerator2.MoveNext())
								{
									Color current = enumerator2.Current;
									list.Add(current);
									num = 3;
								}
								else
								{
									num = 0;
								}
								continue;
							case 0:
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
						((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
					}
					result = list.GetEnumerator();
					num = 0;
					continue;
				case 0:
					return result;
				}
				break;
			}
		}
	}

	private IEnumerator ᜁ()
	{
		return GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		//ILSpy generated this explicit interface implementation from .override directive in ᜁ
		return this.ᜁ();
	}
}
