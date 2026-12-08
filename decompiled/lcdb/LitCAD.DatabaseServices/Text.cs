using System.Collections.Generic;
using LitCAD.DatabaseServices.Filer;
using LitMath;

namespace LitCAD.DatabaseServices;

public class Text : Entity
{
	private string _text = "";

	private double _height = 1.0;

	private string _font = "";

	private Vector2 _position = new Vector2(0.0, 0.0);

	private TextAlignment _alignment = TextAlignment.LeftBottom;

	private Bounding _bounding = default;

	public override string className => "Text";

	public string text
	{
		get
		{
			return _text;
		}
		set
		{
			_text = value;
		}
	}

	public double height
	{
		get
		{
			return _height;
		}
		set
		{
			if (value > 0.0)
			{
				_height = value;
			}
		}
	}

	public string font
	{
		get
		{
			return _font;
		}
		set
		{
			_font = value;
		}
	}

	public Vector2 position
	{
		get
		{
			return _position;
		}
		set
		{
			_position = value;
		}
	}

	public TextAlignment alignment
	{
		get
		{
			return _alignment;
		}
		set
		{
			_alignment = value;
		}
	}

	public override Bounding bounding => _bounding;

	public void UpdateBounding(double width, double height)
	{
		switch (_alignment)
		{
		case TextAlignment.LeftBottom:
			_bounding = new Bounding(_position, new Vector2(_position.x + width, _position.y + height));
			break;
		case TextAlignment.LeftMiddle:
			_bounding = new Bounding(new Vector2(_position.x, _position.y - height / 2.0), new Vector2(_position.x + width, _position.y + height / 2.0));
			break;
		case TextAlignment.LeftTop:
			_bounding = new Bounding(_position, new Vector2(_position.x + width, _position.y - height));
			break;
		case TextAlignment.CenterBottom:
			_bounding = new Bounding(new Vector2(_position.x - width / 2.0, _position.y), new Vector2(_position.x + width / 2.0, _position.y + height));
			break;
		case TextAlignment.CenterMiddle:
			_bounding = new Bounding(_position, width, height);
			break;
		case TextAlignment.CenterTop:
			_bounding = new Bounding(new Vector2(_position.x - width / 2.0, _position.y), new Vector2(_position.x + width / 2.0, _position.y - height));
			break;
		case TextAlignment.RightBottom:
			_bounding = new Bounding(_position, new Vector2(_position.x - width, _position.y + height));
			break;
		case TextAlignment.RightMiddle:
			_bounding = new Bounding(new Vector2(_position.x, _position.y + height / 2.0), new Vector2(_position.x - width, _position.y - height / 2.0));
			break;
		case TextAlignment.RightTop:
			_bounding = new Bounding(_position, new Vector2(_position.x - width, _position.y - height));
			break;
		default:
			_bounding = new Bounding(_position, 0.0, 0.0);
			break;
		}
	}

	public override void SetWorkOver(int nIndex)
	{
	}

	public override void SetDYP(int nIndex)
	{
	}

	public override void Draw(IGraphicsDraw gd)
	{
		Vector2 vector = gd.DrawText(_position, _text, _height, _font, (LitCAD.TextAlignment)_alignment);
		UpdateBounding(vector.x, vector.y);
	}

	public override object Clone()
	{
		Text text = base.Clone() as Text;
		text._text = _text;
		text._height = _height;
		text._font = _font;
		text._position = _position;
		text._alignment = _alignment;
		return text;
	}

	protected override DBObject CreateInstance()
	{
		return new Text();
	}

	public override void SetFirstP(Vector2 FistPoint)
	{
	}

	public override void Scale(double xscale, double yscale, Vector2 Center)
	{
		_position.x *= xscale;
		_position.y *= yscale;
	}

	public override void Translate(Vector2 translation)
	{
		_position += translation;
	}

	public override void TransformBy(Matrix3 transform)
	{
		_position = transform * _position;
	}

	public override List<ObjectSnapPoint> GetSnapPoints()
	{
		List<ObjectSnapPoint> list = new List<ObjectSnapPoint>();
		list.Add(new ObjectSnapPoint(ObjectSnapMode.End, _position));
		return list;
	}

	public override List<GripPoint> GetGripPoints()
	{
		List<GripPoint> list = new List<GripPoint>();
		list.Add(new GripPoint(GripPointType.Undefined, _position));
		return list;
	}

	public override void SetGripPointAt(int index, GripPoint gripPoint, Vector2 newPosition)
	{
		if (index == 0)
		{
			_position = newPosition;
		}
	}

	public override void XmlOut(XmlFiler filer)
	{
		base.XmlOut(filer);
	}
}
