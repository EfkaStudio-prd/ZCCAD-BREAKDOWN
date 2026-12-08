using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using LitMath;

internal class ᜋ
{
	private _1757 ᜀ = null;

	private Vector2 ᜁ = default;

	private _1736 ᜂ = null;

	private ᜯ ᜃ = null;

	[SpecialName]
	public bool ᜆ()
	{
		return ᜂ != null;
	}

	[SpecialName]
	public bool ᜇ()
	{
		bool result = default;
		while (true)
		{
			if (true)
			{
			}
			int num = 0;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 0:
					num = ((ᜂ != null) ? 2 : 3);
					continue;
				case 3:
					num = 4;
					continue;
				case 4:
					num2 = 0;
					goto IL_005f;
				case 2:
					num2 = (ᜂ.ᜉ() ? 1 : 0);
					goto IL_005f;
				case 1:
					{
						return result;
					}
					IL_005f:
					result = (byte)num2 != 0;
					num = 1;
					continue;
				}
				break;
			}
		}
	}

	[SpecialName]
	public Vector2 ᜅ()
	{
		return ᜁ;
	}

	[SpecialName]
	public void ᜄ(Vector2 A_0)
	{
		while (true)
		{
			if (true)
			{
			}
			ᜁ = A_0;
			bool flag = ᜂ != null;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					ᜂ.ᜅ(ᜁ);
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	[SpecialName]
	public ᜯ ᜄ()
	{
		return ᜃ;
	}

	public ᜋ(_1757 A_0)
	{
		ᜀ = A_0;
		ᜃ = new ᜯ(ᜀ, "");
	}

	public bool ᜄ(KeyEventArgs A_0)
	{
		switch (0)
		{
		}
		bool flag2 = default;
		bool result = default;
		bool flag3 = default;
		bool flag = default;
		while (true)
		{
			int num = 0;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 0:
					num = (((uint)A_0.KeyCode < 65u) ? 1 : 13);
					continue;
				case 2:
					num = 8;
					continue;
				case 3:
					flag2 = ᜀ._1718();
					num = 9;
					continue;
				case 9:
					if (flag2)
					{
						num = 5;
						continue;
					}
					goto case 2;
				case 1:
					num2 = 1;
					goto IL_0132;
				case 8:
					result = false;
					num = 12;
					continue;
				case 13:
					num = 11;
					continue;
				case 11:
					num2 = (((uint)A_0.KeyCode > 90u) ? 1 : 0);
					goto IL_0132;
				case 5:
					num = 2;
					continue;
				case 6:
					flag3 = A_0.KeyCode == Keys.ControlKey;
					num = 10;
					continue;
				case 10:
					if (flag3)
					{
						if (true)
						{
						}
						num = 3;
						continue;
					}
					goto case 8;
				case 4:
					if (!flag)
					{
						result = true;
						num = 7;
					}
					else
					{
						num = 6;
					}
					continue;
				case 7:
				case 12:
					{
						return result;
					}
					IL_0132:
					flag = (byte)num2 != 0;
					num = 4;
					continue;
				}
				break;
			}
		}
	}

	public bool ᜄ(_1736 A_0)
	{
		ᜂ = A_0;
		ᜂ.ᜅ(ᜁ);
		ᜂ._1716();
		bool result = true;
		if (true)
		{
		}
		return result;
	}

	public void ᜄ(MouseEventArgs A_0)
	{
		if (true)
		{
		}
		ᜄ(new Vector2(A_0.X, A_0.Y));
	}

	[DllImport("user32.dll")]
	private static extern int MapVirtualKey(uint A_0, uint A_1);

	public static string ᜄ(Keys A_0)
	{
		if (true)
		{
		}
		int value = MapVirtualKey((uint)A_0, 2u);
		return Convert.ToChar(value).ToString();
	}
}
