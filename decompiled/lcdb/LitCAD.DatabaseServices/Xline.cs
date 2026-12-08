using System.Collections.Generic;
using LitCAD.DatabaseServices.Filer;
using LitMath;

namespace LitCAD.DatabaseServices;

public class Xline : Entity
{
	private Vector2 _basePoint = new Vector2(0.0, 0.0);

	private Vector2 _direction = new Vector2(1.0);

	public override string className => "Xline";

	public Vector2 basePoint
	{
		get
		{
			return _basePoint;
		}
		set
		{
			_basePoint = value;
		}
	}

	public Vector2 direction
	{
		get
		{
			return _direction;
		}
		set
		{
			_direction = value.normalized;
		}
	}

	public override Bounding bounding => new Bounding(new Vector2(double.MinValue, double.MinValue), new Vector2(double.MaxValue, double.MaxValue));

	public Xline()
	{
	}

	public override void SetWorkOver(int nIndex)
	{
	}

	public override void SetDYP(int nIndex)
	{
	}

	public override void SetFirstP(Vector2 FistPoint)
	{
	}

	public Xline(Vector2 basePoint, Vector2 direction)
	{
		_basePoint = basePoint;
		_direction = direction;
	}

	public override void Draw(IGraphicsDraw gd)
	{
		gd.DrawXLine(_basePoint, _direction);
	}

	public override object Clone()
	{
		Xline xline = base.Clone() as Xline;
		xline._basePoint = _basePoint;
		xline._direction = _direction;
		return xline;
	}

	protected override DBObject CreateInstance()
	{
		return new Xline();
	}

	public override void Scale(double xscale, double yscale, Vector2 Center)
	{
		_basePoint.x *= xscale;
		_basePoint.y *= yscale;
	}

	public override void Translate(Vector2 translation)
	{
		_basePoint += translation;
	}

	public override void TransformBy(Matrix3 transform)
	{
		Vector2 vector = _basePoint + _direction;
		_basePoint = transform * _basePoint;
		vector = transform * vector;
		_direction = (vector - _basePoint).normalized;
	}

	public override List<ObjectSnapPoint> GetSnapPoints()
	{
		return null;
	}

	public override List<GripPoint> GetGripPoints()
	{
		List<GripPoint> list = new List<GripPoint>();
		list.Add(new GripPoint(GripPointType.End, _basePoint));
		list.Add(new GripPoint(GripPointType.End, _basePoint + 10.0 * _direction));
		list.Add(new GripPoint(GripPointType.End, _basePoint - 10.0 * _direction));
		return list;
	}

	public override void SetGripPointAt(int index, GripPoint gripPoint, Vector2 newPosition)
	{
		switch (index)
		{
		case 0:
			_basePoint = newPosition;
			break;
		default:
			if (index != 2)
			{
				break;
			}
			goto case 1;
		case 1:
		{
			Vector2 normalized = (newPosition - _basePoint).normalized;
			if (!normalized.Equals(new Vector2(0.0, 0.0)))
			{
				_direction = normalized;
			}
			break;
		}
		}
	}

	public override void XmlOut(XmlFiler filer)
	{
		base.XmlOut(filer);
		filer.Write("basePoint", _basePoint);
		filer.Write("direction", _direction);
	}

	public override void XmlIn(XmlFiler filer)
	{
		base.XmlIn(filer);
		filer.Read("basePoint", out _basePoint);
		filer.Read("direction", out _direction);
	}
}
