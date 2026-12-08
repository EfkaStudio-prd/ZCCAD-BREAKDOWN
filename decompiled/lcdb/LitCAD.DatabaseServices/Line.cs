using System;
using System.Collections.Generic;
using LitCAD.DatabaseServices.Filer;
using LitMath;

namespace LitCAD.DatabaseServices;

public class Line : Entity
{
	private int Dir = 0;

	private int Dist = 1;

	private int IsWorkOver = 0;

	private Vector2 _startPoint = default;

	private Vector2 _endPoint = default;

	private int nDYIndex = 0;

	private int IsTCFlag = 0;

	public override string className => "Line";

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

	public Vector2 startPoint
	{
		get
		{
			return _startPoint;
		}
		set
		{
			_startPoint = value;
		}
	}

	public Vector2 endPoint
	{
		get
		{
			return _endPoint;
		}
		set
		{
			_endPoint = value;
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

	public int DistG => Dist;

	public int DirG => Dir;

	public override Bounding bounding => new Bounding(_startPoint, _endPoint);

	public Line()
	{
	}

	public void ChangeDir()
	{
		Vector2 vector = default;
		vector = _startPoint;
		_startPoint = _endPoint;
		_endPoint = vector;
	}

	public Line(Vector2 startPnt, Vector2 endPnt)
	{
		_startPoint = startPnt;
		_endPoint = endPnt;
	}

	public override void Draw(IGraphicsDraw gd)
	{
		gd.DrawLine(_startPoint, _endPoint);
	}

	public override void SetWorkOver(int nIndex)
	{
		IsWorkOver = nIndex;
	}

	public override void SetDYP(int nIndex)
	{
		nDYIndex = nIndex;
	}

	public override object Clone()
	{
		Line line = base.Clone() as Line;
		line._startPoint = _startPoint;
		line._endPoint = _endPoint;
		line.nIsWorkOver = nIsWorkOver;
		line.nDYIndex = nDYIndex;
		line.IsTCFlag = IsTCFlag;
		return line;
	}

	protected override DBObject CreateInstance()
	{
		return new Line();
	}

	public override void SetFirstP(Vector2 FistPoint)
	{
		if ((!(Math.Abs(startPoint.x - FistPoint.x) < (double)Dist) || !(Math.Abs(startPoint.y - FistPoint.y) < (double)Dist)) && Math.Abs(endPoint.x - FistPoint.x) < (double)Dist && Math.Abs(endPoint.y - FistPoint.y) < (double)Dist)
		{
			Vector2 vector = startPoint;
			startPoint = endPoint;
			endPoint = vector;
		}
	}

	public override void Scale(double xscale, double yscale, Vector2 Center)
	{
		_startPoint.x = Center.x + (_startPoint.x - Center.x) * xscale;
		_startPoint.y = Center.y + (_startPoint.y - Center.y) * yscale;
		_endPoint.x = Center.x + (_endPoint.x - Center.x) * xscale;
		_endPoint.y = Center.y + (_endPoint.y - Center.y) * yscale;
	}

	public override void Translate(Vector2 translation)
	{
		_startPoint += translation;
		_endPoint += translation;
	}

	public override void TransformBy(Matrix3 transform)
	{
		_startPoint = transform * _startPoint;
		_endPoint = transform * _endPoint;
	}

	public override List<ObjectSnapPoint> GetSnapPoints()
	{
		List<ObjectSnapPoint> list = new List<ObjectSnapPoint>();
		list.Add(new ObjectSnapPoint(ObjectSnapMode.End, _startPoint));
		list.Add(new ObjectSnapPoint(ObjectSnapMode.End, _endPoint));
		list.Add(new ObjectSnapPoint(ObjectSnapMode.Mid, (_startPoint + _endPoint) / 2.0));
		return list;
	}

	public override List<GripPoint> GetGripPoints()
	{
		List<GripPoint> list = new List<GripPoint>();
		list.Add(new GripPoint(GripPointType.End, _startPoint));
		list.Add(new GripPoint(GripPointType.End, _endPoint));
		return list;
	}

	public override void SetGripPointAt(int index, GripPoint gripPoint, Vector2 newPosition)
	{
		switch (index)
		{
		case 0:
			_startPoint = newPosition;
			break;
		case 1:
			_endPoint = newPosition;
			break;
		}
	}

	public override void XmlOut(XmlFiler filer)
	{
		base.XmlOut(filer);
		filer.Write("startPoint", _startPoint);
		filer.Write("endPoint", _endPoint);
	}

	public override void XmlIn(XmlFiler filer)
	{
		base.XmlIn(filer);
		filer.Read("startPoint", out _startPoint);
		filer.Read("endPoint", out _endPoint);
	}
}
