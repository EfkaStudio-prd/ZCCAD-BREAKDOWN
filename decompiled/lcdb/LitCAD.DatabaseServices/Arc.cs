using System;
using System.Collections.Generic;
using LitCAD.DatabaseServices.Filer;
using LitMath;

namespace LitCAD.DatabaseServices;

public class Arc : Entity
{
	private Vector2 _center = new Vector2(0.0, 0.0);

	private double _radius = 0.0;

	private int IsWorkOver = 0;

	private double _startAngle = 0.0;

	private double _endAngle = 0.0;

	private int nDYIndex = 0;

	public override string className => "Arc";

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

	public double diameter => _radius * 2.0;

	public double startAngle
	{
		get
		{
			return _startAngle;
		}
		set
		{
			_startAngle = MathUtils.NormalizeRadianAngle(value);
		}
	}

	public double endAngle
	{
		get
		{
			return _endAngle;
		}
		set
		{
			_endAngle = MathUtils.NormalizeRadianAngle(value);
		}
	}

	public int DYIndex
	{
		get
		{
			return nDYIndex;
		}
		set
		{
			nDYIndex = value;
		}
	}

	public Vector2 startPoint => _center + Vector2.RotateInRadian(new Vector2(_radius), _startAngle);

	public Vector2 endPoint => _center + Vector2.RotateInRadian(new Vector2(_radius), _endAngle);

	private Vector2 middlePoint
	{
		get
		{
			double num = 0.0;
			num = ((!(endAngle >= startAngle)) ? ((startAngle + endAngle + 6.2831852) / 2.0) : ((startAngle + endAngle) / 2.0));
			return _center + Vector2.RotateInRadian(new Vector2(_radius), num);
		}
	}

	public override Bounding bounding
	{
		get
		{
			List<Vector2> list = new List<Vector2>();
			list.Add(startPoint);
			list.Add(endPoint);
			for (double num = 0.0; num < Math.PI * 2.0; num += Math.PI / 2.0)
			{
				if (AngleInRange(num, _startAngle, _endAngle))
				{
					list.Add(_center + Vector2.RotateInRadian(new Vector2(_radius), num));
				}
			}
			double num2 = double.MaxValue;
			double num3 = double.MaxValue;
			double num4 = double.MinValue;
			double num5 = double.MinValue;
			foreach (Vector2 item in list)
			{
				num2 = ((item.x < num2) ? item.x : num2);
				num3 = ((item.y < num3) ? item.y : num3);
				num4 = ((item.x > num4) ? item.x : num4);
				num5 = ((item.y > num5) ? item.y : num5);
			}
			return new Bounding(new Vector2(num2, num3), new Vector2(num4, num5));
		}
	}

	public override void SetWorkOver(int nIndex)
	{
		IsWorkOver = nIndex;
	}

	public override void SetDYP(int nIndex)
	{
	}

	public override void SetFirstP(Vector2 FistPoint)
	{
	}

	private bool AngleInRange(double angle, double startAngle, double endAngle)
	{
		if (endAngle >= startAngle)
		{
			return angle >= startAngle && angle <= endAngle;
		}
		return angle >= startAngle || angle <= endAngle;
	}

	public Arc()
	{
	}

	public Arc(Vector2 center, double radius, double startAngle, double endAngle)
	{
		_center = center;
		_radius = radius;
		this.startAngle = startAngle;
		this.endAngle = endAngle;
	}

	public override void Draw(IGraphicsDraw gd)
	{
		gd.DrawArc(_center, _radius, startAngle, endAngle);
	}

	public override object Clone()
	{
		Arc arc = base.Clone() as Arc;
		arc._center = _center;
		arc._radius = _radius;
		arc._startAngle = _startAngle;
		arc._endAngle = _endAngle;
		arc.nDYIndex = DYIndex;
		return arc;
	}

	protected override DBObject CreateInstance()
	{
		return new Arc();
	}

	public override void Scale(double xscale, double yscale, Vector2 Center)
	{
		_center.x *= xscale;
		_center.y *= yscale;
	}

	public override void Translate(Vector2 translation)
	{
		_center += translation;
	}

	public override void TransformBy(Matrix3 transform)
	{
		Vector2 vector = transform * startPoint;
		Vector2 vector2 = transform * endPoint;
		Vector2 vector3 = transform * middlePoint;
		_center = transform * _center;
		_radius = (vector - _center).length;
		double num = Vector2.SignedAngleInRadian(new Vector2(1.0), vector - _center);
		double num2 = Vector2.SignedAngleInRadian(new Vector2(1.0), vector2 - _center);
		if (Vector2.SignedAngle(vector - _center, vector3 - _center) >= 0.0)
		{
			startAngle = num;
			endAngle = num2;
		}
		else
		{
			startAngle = num2;
			endAngle = num;
		}
	}

	public override List<ObjectSnapPoint> GetSnapPoints()
	{
		List<ObjectSnapPoint> list = new List<ObjectSnapPoint>();
		list.Add(new ObjectSnapPoint(ObjectSnapMode.Center, _center));
		list.Add(new ObjectSnapPoint(ObjectSnapMode.End, startPoint));
		list.Add(new ObjectSnapPoint(ObjectSnapMode.End, endPoint));
		list.Add(new ObjectSnapPoint(ObjectSnapMode.Mid, middlePoint));
		return list;
	}

	public override List<GripPoint> GetGripPoints()
	{
		List<GripPoint> list = new List<GripPoint>();
		list.Add(new GripPoint(GripPointType.Center, _center));
		GripPoint gripPoint = new GripPoint(GripPointType.End, startPoint);
		gripPoint.xData1 = middlePoint;
		list.Add(gripPoint);
		GripPoint gripPoint2 = new GripPoint(GripPointType.End, endPoint);
		gripPoint2.xData1 = middlePoint;
		list.Add(gripPoint2);
		list.Add(new GripPoint(GripPointType.Mid, middlePoint));
		return list;
	}

	public override void SetGripPointAt(int index, GripPoint gripPoint, Vector2 newPosition)
	{
		if (index == 0)
		{
			_center = newPosition;
		}
		else
		{
			if (index < 1 || index > 3)
			{
				return;
			}
			Vector2 vector = startPoint;
			Vector2 vector2 = endPoint;
			Vector2 vector3 = middlePoint;
			switch (index)
			{
			case 1:
				vector = newPosition;
				vector3 = (Vector2)gripPoint.xData1;
				break;
			case 2:
				vector2 = newPosition;
				vector3 = (Vector2)gripPoint.xData1;
				break;
			case 3:
				vector3 = newPosition;
				break;
			}
			Circle2 circle = Circle2.From3Points(vector, vector3, vector2);
			if (circle.radius > 0.0)
			{
				Vector2 vector4 = new Vector2(1.0);
				double angleInRadian = Vector2.SignedAngleInRadian(vector4, vector - circle.center);
				double angleInRadian2 = Vector2.SignedAngleInRadian(vector4, vector2 - circle.center);
				double angleInRadian3 = Vector2.SignedAngleInRadian(vector4, vector3 - circle.center);
				angleInRadian = MathUtils.NormalizeRadianAngle(angleInRadian);
				angleInRadian2 = MathUtils.NormalizeRadianAngle(angleInRadian2);
				angleInRadian3 = MathUtils.NormalizeRadianAngle(angleInRadian3);
				_center = circle.center;
				_radius = circle.radius;
				if (AngleInArcRange(angleInRadian3, angleInRadian, angleInRadian2))
				{
					startAngle = angleInRadian;
					endAngle = angleInRadian2;
				}
				else
				{
					startAngle = angleInRadian2;
					endAngle = angleInRadian;
				}
			}
		}
	}

	private bool AngleInArcRange(double angle, double startAngle, double endAngle)
	{
		if (endAngle >= startAngle)
		{
			return angle >= startAngle && angle <= endAngle;
		}
		return angle >= startAngle || angle <= endAngle;
	}

	public override void XmlOut(XmlFiler filer)
	{
		base.XmlOut(filer);
		filer.Write("center", _center);
		filer.Write("radius", _radius);
		filer.Write("startAngle", _startAngle);
		filer.Write("endAngle", _endAngle);
	}

	public override void XmlIn(XmlFiler filer)
	{
		base.XmlIn(filer);
		filer.Read("center", out _center);
		filer.Read("radius", out _radius);
		filer.Read("startAngle", out _startAngle);
		filer.Read("endAngle", out _endAngle);
	}
}
