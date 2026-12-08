using System;
using System.Drawing;

namespace LitCAD.Colors;

public struct Color
{
	private ColorMethod _colorMethod;

	private byte _r;

	private byte _g;

	private byte _b;

	public ColorMethod colorMethod => _colorMethod;

	public byte r => _r;

	public byte g => _g;

	public byte b => _b;

	public string Name => _colorMethod switch
	{
		ColorMethod.ByLayer => "ByLayer", 
		ColorMethod.ByBlock => "ByBlock", 
		ColorMethod.None => "None", 
		ColorMethod.ByColor => $"{_r},{_g},{_b}", 
		_ => "", 
	};

	public static Color ByLayer => new Color
	{
		_colorMethod = ColorMethod.ByLayer,
		_r = 0,
		_g = 0,
		_b = 0
	};

	public static Color ByBlock => new Color
	{
		_colorMethod = ColorMethod.ByBlock,
		_r = 0,
		_g = 0,
		_b = 0
	};

	private Color(byte r, byte g, byte b)
	{
		_colorMethod = ColorMethod.ByColor;
		_r = r;
		_g = g;
		_b = b;
	}

	public static Color FromRGB(byte r, byte g, byte b)
	{
		return new Color(r, g, b);
	}

	public static Color FromColor(System.Drawing.Color color)
	{
		return new Color(color.R, color.G, color.B);
	}

	public override string ToString()
	{
		return $"{_colorMethod.ToString()}:{_r},{_g},{_b}";
	}

	internal static bool TryParse(string str, out Color result)
	{
		string[] array = str.Split(':');
		if (array.Length != 2)
		{
			result = ByLayer;
			return false;
		}
		ColorMethod colorMethod = (ColorMethod)Enum.Parse(typeof(ColorMethod), array[0], ignoreCase: true);
		string[] array2 = array[1].Split(',');
		if (array2.Length != 3)
		{
			result = ByLayer;
			return false;
		}
		byte result2 = 0;
		byte result3 = 0;
		byte result4 = 0;
		if (byte.TryParse(array2[0], out result2) && byte.TryParse(array2[1], out result3) && byte.TryParse(array2[2], out result4))
		{
			result = default;
			result._colorMethod = colorMethod;
			result._r = result2;
			result._g = result3;
			result._b = result4;
			return true;
		}
		result = ByLayer;
		return false;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is Color))
		{
			return false;
		}
		return Equals((Color)obj);
	}

	public bool Equals(Color rhs)
	{
		if (_colorMethod != rhs._colorMethod)
		{
			return false;
		}
		return _colorMethod switch
		{
			ColorMethod.ByColor => _r == rhs._r && _g == rhs._g && _b == rhs._b, 
			_ => true, 
		};
	}

	public override int GetHashCode()
	{
		return _colorMethod.GetHashCode();
	}

	public static bool operator ==(Color lhs, Color rhs)
	{
		return lhs.Equals(rhs);
	}

	public static bool operator !=(Color lhs, Color rhs)
	{
		return !(lhs == rhs);
	}
}
