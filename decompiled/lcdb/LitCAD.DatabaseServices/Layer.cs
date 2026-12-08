using System;
using System.Drawing;
using LitCAD.Colors;
using LitCAD.DatabaseServices.Filer;

namespace LitCAD.DatabaseServices;

public class Layer : DBTableRecord
{
	private LitCAD.Colors.Color _color = LitCAD.Colors.Color.FromRGB(0, 0, 0);

	private LineWeight _lineWeight = LineWeight.ByLineWeightDefault;

	public override string className => "Layer";

	public LitCAD.Colors.Color color
	{
		get
		{
			return _color;
		}
		set
		{
			if (value.colorMethod == ColorMethod.ByColor)
			{
				_color = value;
				return;
			}
			throw new Exception("Layer set color exception.");
		}
	}

	public System.Drawing.Color colorValue => System.Drawing.Color.FromArgb(_color.r, _color.g, _color.b);

	public LineWeight lineWeight
	{
		get
		{
			return _lineWeight;
		}
		set
		{
			_lineWeight = value;
		}
	}

	public Layer(string name = "")
	{
		_name = name;
	}

	public override object Clone()
	{
		Layer layer = base.Clone() as Layer;
		layer._color = _color;
		layer._lineWeight = _lineWeight;
		return layer;
	}

	protected override DBObject CreateInstance()
	{
		return new Layer();
	}

	public override void XmlOut(XmlFiler filer)
	{
		base.XmlOut(filer);
		filer.Write("color", _color);
		filer.Write("lineWeight", _lineWeight);
	}

	public override void XmlIn(XmlFiler filer)
	{
		base.XmlIn(filer);
		filer.Read("color", out _color);
		filer.Read("lineWeight", out _lineWeight);
	}
}
