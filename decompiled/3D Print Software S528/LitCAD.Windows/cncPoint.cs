using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using LitCAD.ApplicationServices;

namespace LitCAD.Windows;

public class cncPoint
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜀ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜁ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int ᜂ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int ᜃ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private int ᜄ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private int ᜅ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int ᜆ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private bool ᜇ;

	public double X
	{
		[CompilerGenerated]
		get
		{
			return ᜀ;
		}
		[CompilerGenerated]
		set
		{
			ᜀ = value;
		}
	}

	public double Y
	{
		[CompilerGenerated]
		get
		{
			return ᜁ;
		}
		[CompilerGenerated]
		set
		{
			ᜁ = value;
		}
	}

	public int Gvalue
	{
		[CompilerGenerated]
		get
		{
			return ᜂ;
		}
		[CompilerGenerated]
		set
		{
			ᜂ = value;
		}
	}

	public int Svalue
	{
		[CompilerGenerated]
		get
		{
			return ᜃ;
		}
		[CompilerGenerated]
		set
		{
			ᜃ = value;
		}
	}

	public int Fvalue
	{
		[CompilerGenerated]
		get
		{
			return ᜄ;
		}
		[CompilerGenerated]
		set
		{
			ᜄ = value;
		}
	}

	public int Pvalue
	{
		[CompilerGenerated]
		get
		{
			return ᜅ;
		}
		[CompilerGenerated]
		set
		{
			ᜅ = value;
		}
	}

	public int Bright
	{
		[CompilerGenerated]
		get
		{
			return ᜆ;
		}
		[CompilerGenerated]
		set
		{
			ᜆ = value;
		}
	}

	public bool Selected
	{
		[CompilerGenerated]
		get
		{
			return ᜇ;
		}
		[CompilerGenerated]
		set
		{
			ᜇ = value;
		}
	}

	public object this[string key]
	{
		get
		{
			int a_ = 5;
			bool flag2 = default;
			object result = default;
			while (true)
			{
				bool flag = key.ToUpper() == Selections.b("㽦", a_);
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (flag)
						{
							num = 5;
							continue;
						}
						flag2 = key.ToUpper() == Selections.b("㹦", a_);
						num = 4;
						continue;
					case 5:
						if (true)
						{
						}
						result = X;
						num = 1;
						continue;
					case 2:
						result = Y;
						num = 6;
						continue;
					case 4:
						if (flag2)
						{
							num = 2;
							continue;
						}
						result = null;
						num = 3;
						continue;
					case 1:
					case 3:
					case 6:
						return result;
					}
					break;
				}
			}
		}
		set
		{
			int a_ = 16;
			bool flag2 = default;
			while (true)
			{
				bool flag = key.ToUpper() == Selections.b("⩱", a_);
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 6:
						if (flag)
						{
							num = 2;
							continue;
						}
						goto case 1;
					case 4:
						try
						{
							Y = (double)value;
						}
						catch (Exception)
						{
							Y = 0.0;
						}
						if (true)
						{
						}
						num = 0;
						continue;
					case 1:
						flag2 = key.ToUpper() == Selections.b("⭱", a_);
						num = 5;
						continue;
					case 5:
						if (flag2)
						{
							num = 3;
							continue;
						}
						return;
					case 7:
						try
						{
							X = (double)value;
						}
						catch (Exception)
						{
							X = 0.0;
						}
						num = 1;
						continue;
					case 2:
						num = 7;
						continue;
					case 3:
						num = 4;
						continue;
					case 0:
						return;
					}
					break;
				}
			}
		}
	}

	public cncPoint Clone()
	{
		if (true)
		{
		}
		cncPoint cncPoint2 = new cncPoint();
		cncPoint2.X = X;
		cncPoint2.Y = Y;
		cncPoint2.Gvalue = Gvalue;
		cncPoint2.Svalue = Svalue;
		cncPoint2.Fvalue = Fvalue;
		cncPoint2.Pvalue = Pvalue;
		cncPoint2.Selected = Selected;
		cncPoint2.Bright = Bright;
		return cncPoint2;
	}

	public cncPoint(double _x = 0.0, double _y = 0.0, int _s = 0, int _f = 0, int _p = 0, bool _select = false, int _Bright = 255, int _g = 1)
	{
		X = _x;
		Y = _y;
		Gvalue = _g;
		Svalue = _s;
		Fvalue = _f;
		Pvalue = _p;
		Selected = _select;
		Bright = _Bright;
	}

	public cncPoint(cncPoint _source)
	{
		X = _source.X;
		Y = _source.Y;
		Gvalue = _source.Gvalue;
		Svalue = _source.Svalue;
		Fvalue = _source.Fvalue;
		Pvalue = _source.Pvalue;
		Selected = _source.Selected;
		Bright = _source.Bright;
	}
}
