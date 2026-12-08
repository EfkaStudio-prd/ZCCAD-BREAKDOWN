using System;

namespace OutPutG;

public class cncPoint
{
	public double X { get; set; }

	public double Y { get; set; }

	public int Gvalue { get; set; }

	public int Svalue { get; set; }

	public int Fvalue { get; set; }

	public int Pvalue { get; set; }

	public int Bright { get; set; }

	public bool Selected { get; set; }

	public int nDYIndex { get; set; }

	public int nTCIndex { get; set; }

	public object this[string key]
	{
		get
		{
			if (key.ToUpper() == "X")
			{
				return X;
			}
			if (key.ToUpper() == "Y")
			{
				return Y;
			}
			return null;
		}
		set
		{
			if (key.ToUpper() == "X")
			{
				try
				{
					X = (double)value;
				}
				catch (Exception)
				{
					X = 0.0;
				}
			}
			if (key.ToUpper() == "Y")
			{
				try
				{
					Y = (double)value;
				}
				catch (Exception)
				{
					Y = 0.0;
				}
			}
		}
	}

	public cncPoint Clone()
	{
		cncPoint cncPoint2 = new cncPoint();
		cncPoint2.X = X;
		cncPoint2.Y = Y;
		cncPoint2.Gvalue = Gvalue;
		cncPoint2.Svalue = Svalue;
		cncPoint2.Fvalue = Fvalue;
		cncPoint2.Pvalue = Pvalue;
		cncPoint2.Selected = Selected;
		cncPoint2.Bright = Bright;
		cncPoint2.nTCIndex = nTCIndex;
		return cncPoint2;
	}

	public cncPoint(double _x = 0.0, double _y = 0.0, int _s = 0, int _f = 0, int _p = 0, bool _select = false, int _Bright = 255, int _g = 1, int _TcIndex = 0)
	{
		X = _x;
		Y = _y;
		Gvalue = _g;
		Svalue = _s;
		Fvalue = _f;
		Pvalue = _p;
		Selected = _select;
		Bright = _Bright;
		nTCIndex = _TcIndex;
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
		nTCIndex = _source.nTCIndex;
	}
}
