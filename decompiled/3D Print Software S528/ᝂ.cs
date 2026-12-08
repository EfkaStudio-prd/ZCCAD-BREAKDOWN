using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;

internal class ᝂ
{
	public delegate void ᜀ(_1752 A_0);

	private _1757 m_ᜀ = null;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private ᜀ ᜁ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private ᜀ ᜂ;

	private List<_1752> ᜃ = new List<_1752>();

	private List<_1752> m_ᜄ = new List<_1752>();

	private _1752 m_ᜅ = null;

	[SpecialName]
	public _1757 ᜊ()
	{
		return this.m_ᜀ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void ᜅ(ᜀ A_0)
	{
		ᜀ ᜀ3 = default;
		while (true)
		{
			if (true)
			{
			}
			ᜀ ᜀ2 = ᜁ;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					ᜀ3 = ᜀ2;
					ᜀ value = (ᜀ)Delegate.Combine(ᜀ3, A_0);
					ᜀ2 = Interlocked.CompareExchange(ref ᜁ, value, ᜀ3);
					num = 0;
					continue;
				}
				case 0:
					if ((object)ᜀ2 == ᜀ3)
					{
						num = 1;
						continue;
					}
					goto case 2;
				case 1:
					return;
				}
				break;
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void ᜄ(ᜀ A_0)
	{
		ᜀ ᜀ3 = default;
		while (true)
		{
			if (true)
			{
			}
			ᜀ ᜀ2 = ᜁ;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					ᜀ3 = ᜀ2;
					ᜀ value = (ᜀ)Delegate.Remove(ᜀ3, A_0);
					ᜀ2 = Interlocked.CompareExchange(ref ᜁ, value, ᜀ3);
					num = 2;
					continue;
				}
				case 2:
					if ((object)ᜀ2 == ᜀ3)
					{
						num = 1;
						continue;
					}
					goto case 0;
				case 1:
					return;
				}
				break;
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void ᜇ(ᜀ A_0)
	{
		ᜀ ᜀ3 = default;
		while (true)
		{
			ᜀ ᜀ2 = ᜂ;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					ᜀ3 = ᜀ2;
					ᜀ value = (ᜀ)Delegate.Combine(ᜀ3, A_0);
					ᜀ2 = Interlocked.CompareExchange(ref ᜂ, value, ᜀ3);
					num = 1;
					continue;
				}
				case 1:
					if ((object)ᜀ2 == ᜀ3)
					{
						if (true)
						{
						}
						num = 2;
						continue;
					}
					goto case 0;
				case 2:
					return;
				}
				break;
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void ᜆ(ᜀ A_0)
	{
		ᜀ ᜀ3 = default;
		while (true)
		{
			ᜀ ᜀ2 = ᜂ;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					ᜀ3 = ᜀ2;
					ᜀ value = (ᜀ)Delegate.Remove(ᜀ3, A_0);
					ᜀ2 = Interlocked.CompareExchange(ref ᜂ, value, ᜀ3);
					num = 2;
					continue;
				}
				case 2:
					if ((object)ᜀ2 == ᜀ3)
					{
						num = 0;
						continue;
					}
					goto case 1;
				case 0:
					if (1 == 0)
					{
					}
					return;
				}
				break;
			}
		}
	}

	[SpecialName]
	internal bool ᜋ()
	{
		return ᜃ.Count > 0;
	}

	[SpecialName]
	internal bool ᜆ()
	{
		return this.m_ᜄ.Count > 0;
	}

	[SpecialName]
	public _1752 ᜉ()
	{
		return this.m_ᜅ;
	}

	public ᝂ(_1757 A_0)
	{
		this.m_ᜀ = A_0;
	}

	public void ᜄ(_1752 A_0)
	{
		while (true)
		{
			bool flag = this.m_ᜅ != null;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 0;
						continue;
					}
					this.m_ᜅ = A_0;
					this.m_ᜅ.ᜀ(this);
					this.m_ᜅ.ᜃ();
					num = 3;
					continue;
				case 3:
					if (1 == 0)
					{
					}
					return;
				case 0:
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	public void ᜇ()
	{
		bool flag3 = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = this.m_ᜅ != null;
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (flag)
					{
						num = 9;
						continue;
					}
					return;
				case 8:
					if (1 == 0)
					{
					}
					goto case 2;
				case 5:
					if (!flag3)
					{
						ᜃ.Add(this.m_ᜅ);
						this.m_ᜄ.Clear();
						num = 8;
					}
					else
					{
						num = 0;
					}
					continue;
				case 9:
					this.m_ᜅ.ᜏ();
					flag2 = this.m_ᜅ is global::ᜀ;
					num = 3;
					continue;
				case 3:
					if (!flag2)
					{
						flag3 = this.m_ᜅ is ᜑ;
						num = 5;
					}
					else
					{
						num = 6;
					}
					continue;
				case 2:
				case 7:
					ᜁ(this.m_ᜅ);
					this.m_ᜅ = null;
					num = 1;
					continue;
				case 1:
					return;
				case 6:
					ᜅ();
					num = 2;
					continue;
				case 0:
					ᜄ();
					num = 7;
					continue;
				}
				break;
			}
		}
	}

	public void ᜈ()
	{
		while (true)
		{
			if (true)
			{
			}
			bool flag = this.m_ᜅ != null;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					this.m_ᜅ.ᜐ();
					ᜂ(this.m_ᜅ);
					this.m_ᜅ = null;
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	private void ᜅ()
	{
		while (true)
		{
			bool flag = ᜃ.Count == 0;
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					if (flag)
					{
						num = 2;
						continue;
					}
					_1752 obj = ᜃ[ᜃ.Count - 1];
					ᜃ.RemoveAt(ᜃ.Count - 1);
					obj.ᜍ();
					this.m_ᜄ.Add(obj);
					if (true)
					{
					}
					num = 0;
					continue;
				}
				case 0:
					return;
				case 2:
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	private void ᜄ()
	{
		while (true)
		{
			if (true)
			{
			}
			bool flag = this.m_ᜄ.Count == 0;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					if (flag)
					{
						num = 2;
						continue;
					}
					_1752 obj = this.m_ᜄ[this.m_ᜄ.Count - 1];
					this.m_ᜄ.RemoveAt(this.m_ᜄ.Count - 1);
					obj.ᜎ();
					ᜃ.Add(obj);
					num = 0;
					continue;
				}
				case 0:
					return;
				case 2:
					num = 3;
					continue;
				case 3:
					return;
				}
				break;
			}
		}
	}

	public void ᜄ(Graphics A_0)
	{
		while (true)
		{
			bool flag = this.m_ᜅ != null;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					this.m_ᜅ.ᜋ(A_0);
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

	public void ᜅ(MouseEventArgs A_0)
	{
		if (true)
		{
		}
		while (true)
		{
			bool flag = this.m_ᜅ != null;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					this.m_ᜅ.ᜆ(A_0);
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	public void ᜆ(MouseEventArgs A_0)
	{
		while (true)
		{
			bool flag = this.m_ᜅ != null;
			if (true)
			{
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					this.m_ᜅ.ᜇ(A_0);
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	public void ᜄ(MouseEventArgs A_0)
	{
		while (true)
		{
			if (true)
			{
			}
			bool flag = this.m_ᜅ != null;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					this.m_ᜅ.ᜈ(A_0);
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	public void ᜄ(KeyEventArgs A_0)
	{
		switch (0)
		{
		}
		bool flag3 = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = this.m_ᜅ != null;
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (flag)
					{
						num = 3;
						continue;
					}
					return;
				case 8:
					if (true)
					{
					}
					num = 0;
					continue;
				case 4:
					ᜈ();
					num = 8;
					continue;
				case 3:
				{
					_1752.ᜀ ᜀ2 = this.m_ᜅ.ᜉ(A_0);
					flag3 = ᜀ2.ᜀ == _1752.ᜁ.ᜂ;
					num = 1;
					continue;
				}
				case 1:
					if (flag3)
					{
						num = 6;
						continue;
					}
					goto case 0;
				case 0:
					num = 5;
					continue;
				case 5:
					return;
				case 6:
					flag2 = A_0.KeyCode == Keys.Escape;
					num = 2;
					continue;
				case 2:
					if (flag2)
					{
						num = 4;
						continue;
					}
					goto case 8;
				}
				break;
			}
		}
	}

	public void ᜅ(KeyEventArgs A_0)
	{
		while (true)
		{
			bool flag = this.m_ᜅ != null;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					if (flag)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
				{
					_1752.ᜀ ᜀ2 = this.m_ᜅ.ᜊ(A_0);
					num = 1;
					continue;
				}
				case 1:
					return;
				}
				break;
			}
		}
	}
}
