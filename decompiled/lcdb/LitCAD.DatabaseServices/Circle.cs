using System.Collections.Generic;
using LitCAD.DatabaseServices.Filer;
using LitMath;

namespace LitCAD.DatabaseServices;

public class Circle : Entity
{
	private Vector2 _center = new Vector2(0.0, 0.0);

	private int nDYIndex = 0;

	private int IsWorkOver = 0;

	private int IsTCFlag = 0;

	private double _radius = 0.0;

	public override string className => "Circle";

	public Vector2 center
	{
		get
		{
			return _center;
		}
		set
		{
			_center = value;
		}
	}

	public int nIsWorkOver
	{
		get
		{
			return IsWorkOver;
		}
		set
		{
			IsWorkOver = value;
		}
	}

	public int DYIndex => nDYIndex;

	public int _IsTCFlag
	{
		get
		{
			return IsTCFlag;
		}
		set
		{
			IsTCFlag = value;
		}
	}

	public double radius
	{
		get
		{
			return _radius;
		}
		set
		{
			_radius = value;
		}
	}

	public double diameter => _radius * 2.0;

	public override Bounding bounding => new Bounding(_center, diameter, diameter);

	public Circle()
	{
	}

	public Circle(Vector2 center, double radius)
	{
		_center = center;
		_radius = radius;
	}

	public override void Draw(IGraphicsDraw gd)
	{
		gd.DrawCircle(_center, _radius);
	}

	public override object Clone()
	{
		Circle circle = base.Clone() as Circle;
		circle._center = _center;
		circle._radius = _radius;
		circle.nIsWorkOver = nIsWorkOver;
		circle.nDYIndex = nDYIndex;
		circle.IsTCFlag = IsTCFlag;
		return circle;
	}

	protected override DBObject CreateInstance()
	{
		return new Circle();
	}

	public override void SetFirstP(Vector2 FistPoint)
	{
	}

	public override void Scale(double xscale, double yscale, Vector2 Center)
	{
		_radius *= xscale;
	}

	public override void Translate(Vector2 translation)
	{
		_center += translation;
	}

	public override void SetWorkOver(int nIndex)
	{
		IsWorkOver = nIndex;
	}

	public override void SetDYP(int nIndex)
	{
		nDYIndex = nIndex;
	}

	public override void TransformBy(Matrix3 transform)
	{
		Vector2 vector = _center + new Vector2(_radius);
		_center = transform * _center;
		_radius = (transform * vector - _center).length;
	}

	public override List<ObjectSnapPoint> GetSnapPoints()
	{
		List<ObjectSnapPoint> list = new List<ObjectSnapPoint>();
		list.Add(new ObjectSnapPoint(ObjectSnapMode.Center, _center));
		return list;
	}

	public override List<GripPoint> GetGripPoints()
	{
		List<GripPoint> list = new List<GripPoint>();
		list.Add(new GripPoint(GripPointType.Center, _center));
		list.Add(new GripPoint(GripPointType.Quad, _center + new Vector2(_radius)));
		list.Add(new GripPoint(GripPointType.Quad, _center + new Vector2(0.0, _radius)));
		list.Add(new GripPoint(GripPointType.Quad, _center + new Vector2(0.0 - _radius)));
		list.Add(new GripPoint(GripPointType.Quad, _center + new Vector2(0.0, 0.0 - _radius)));
		return list;
	}

	public override void SetGripPointAt(int index, GripPoint gripPoint, Vector2 newPosition)
	{
		if (index == 0)
		{
			_center = newPosition;
		}
		else if (index >= 1 && index <= 4)
		{
			_radius = (newPosition - _center).length;
		}
	}

	public override void XmlOut(XmlFiler filer)
	{
		base.XmlOut(filer);
		filer.Write("center", _center);
		filer.Write("radius", _radius);
	}

	public override void XmlIn(XmlFiler filer)
	{
		base.XmlIn(filer);
		filer.Read("center", out _center);
		filer.Read("radius", out _radius);
	}
}
