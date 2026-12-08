using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using LitCAD.DatabaseServices;

internal class ᜰ
{
	private Pen m_ᜀ = null;

	private Pen m_ᜁ = null;

	private SolidBrush m_ᜂ = null;

	private HatchBrush ᜃ = null;

	private IntPtr ᜄ = IntPtr.Zero;

	private IntPtr ᜅ = IntPtr.Zero;

	private static ᜰ ᜆ;

	[SpecialName]
	internal IntPtr ᜂ()
	{
		IntPtr result = default;
		while (true)
		{
			bool flag = ᜄ == IntPtr.Zero;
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
						num = 2;
						continue;
					}
					goto case 1;
				case 1:
					result = ᜄ;
					num = 0;
					continue;
				case 2:
					ᜄ = _1718.CreatePen(_1718.ᜀ.ᜀ, 1, _1718.ᜀ(0, 255, 0));
					num = 1;
					continue;
				case 0:
					return result;
				}
				break;
			}
		}
	}

	[SpecialName]
	internal IntPtr ᜁ()
	{
		IntPtr result = default;
		while (true)
		{
			bool flag = ᜅ == IntPtr.Zero;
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
					goto case 0;
				case 0:
					result = ᜅ;
					num = 1;
					continue;
				case 3:
					ᜅ = _1718.CreatePen(_1718.ᜀ.ᜂ, 1, _1718.ᜀ(0, 255, 0));
					num = 0;
					continue;
				case 1:
					return result;
				}
				break;
			}
		}
	}

	[SpecialName]
	public static ᜰ ᜀ()
	{
		ᜰ result = default;
		while (true)
		{
			bool flag = ᜆ == null;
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
					goto case 2;
				case 2:
					result = ᜆ;
					num = 3;
					continue;
				case 1:
					ᜆ = new ᜰ();
					if (true)
					{
					}
					num = 2;
					continue;
				case 3:
					return result;
				}
				break;
			}
		}
	}

	private ᜰ()
	{
		this.m_ᜀ = new Pen(Color.Black, 1f);
		this.m_ᜁ = new Pen(Color.Black, 1f);
		this.m_ᜁ.DashStyle = DashStyle.Custom;
		this.m_ᜁ.DashPattern = new float[2] { 3f, 3f };
		this.m_ᜂ = new SolidBrush(Color.Black);
		ᜃ = new HatchBrush(HatchStyle.DiagonalCross, Color.FromArgb(0, 0, 0), Color.Black);
	}

	public Pen ᜀ(Color A_0, double A_1)
	{
		this.m_ᜀ.Color = A_0;
		this.m_ᜀ.Width = (float)A_1;
		Pen result = this.m_ᜀ;
		if (true)
		{
		}
		return result;
	}

	public Pen ᜀ(Entity A_0)
	{
		this.m_ᜁ.Color = A_0.colorValue;
		Pen result = this.m_ᜁ;
		if (true)
		{
		}
		return result;
	}

	public Brush ᜀ(Color A_0)
	{
		if (true)
		{
		}
		this.m_ᜂ.Color = A_0;
		return this.m_ᜂ;
	}

	public Brush ᜁ(Entity A_0)
	{
		if (true)
		{
		}
		ᜃ = new HatchBrush(HatchStyle.DiagonalCross, Color.FromArgb(33, 40, 48), A_0.colorValue);
		return ᜃ;
	}
}
