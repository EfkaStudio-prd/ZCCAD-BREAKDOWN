using System.Collections.Generic;
using LitCAD.DatabaseServices.Filer;
using LitMath;

namespace LitCAD.DatabaseServices;

public class Ray : Entity
{
	private Vector2 _basePoint = new Vector2(0.0, 0.0);

	private int nDYIndex = 0;

	private Vector2 _direction = new Vector2(1.0);

	public override string className => "Ray";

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

	public int DYIndex => nDYIndex;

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

	public override Bounding bounding
	{
		get
		{
			double num = 0.0;
			if (_direction.x == 0.0)
			{
				num = _basePoint.x;
			}
			else
			{
				num = ((!(_direction.x > 0.0)) ? double.MinValue : double.MaxValue);
			}
			double num2 = 0.0;
			return new Bounding(point2: new Vector2(num, (_direction.y == 0.0) ? _basePoint.y : ((!(_direction.y > 0.0)) ? double.MinValue : double.MaxValue)), point1: _basePoint);
		}
	}

	public Ray()
	{
	}

	public override void SetWorkOver(int nIndex)
	{
	}

	public override void SetDYP(int nIndex)
	{
		nDYIndex = nIndex;
	}

	public override void SetFirstP(Vector2 FistPoint)
	{
	}

	public Ray(Vector2 basePoint, Vector2 direction)
	{
		_basePoint = basePoint;
		_direction = direction.normalized;
	}

	public override void Draw(IGraphicsDraw gd)
	{
		gd.DrawRay(_basePoint, _direction);
	}

	public override object Clone()
	{
		Ray ray = base.Clone() as Ray;
		ray._basePoint = _basePoint;
		ray._direction = _direction;
		return ray;
	}

	protected override DBObject CreateInstance()
	{
		return new Ray();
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
		List<ObjectSnapPoint> list = new List<ObjectSnapPoint>();
		list.Add(new ObjectSnapPoint(ObjectSnapMode.End, _basePoint));
		return list;
	}

	public override List<GripPoint> GetGripPoints()
	{
		List<GripPoint> list = new List<GripPoint>();
		list.Add(new GripPoint(GripPointType.End, _basePoint));
		list.Add(new GripPoint(GripPointType.End, _basePoint + 10.0 * _direction));
		return list;
	}

	public override void SetGripPointAt(int index, GripPoint gripPoint, Vector2 newPosition)
	{
		switch (index)
		{
		case 0:
			_basePoint = newPosition;
			break;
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
