using System;
using System.Collections.Generic;
using LitCAD.DatabaseServices.Filer;
using LitMath;

namespace LitCAD.DatabaseServices;

public class Polyline : Entity
{
	private int Dist = 1;

	private List<Vector2> _vertices = new List<Vector2>();

	private bool _closed = false;

	private bool _IsLJ = false;

	private int nDYIndex = 0;

	private int IsTCFlag = 0;

	private int IsWorkOver = 0;

	private int startP = 0;

	public override string className => "Polyline";

	public int StartPIndex
	{
		get
		{
			return startP;
		}
		set
		{
			startP = value;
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

	public int NumberOfVertices => _vertices.Count;

	public bool closed
	{
		get
		{
			return _closed;
		}
		set
		{
			_closed = value;
		}
	}

	public override Bounding bounding
	{
		get
		{
			if (_vertices.Count > 0)
			{
				double num = double.MaxValue;
				double num2 = double.MaxValue;
				double num3 = double.MinValue;
				double num4 = double.MinValue;
				foreach (Vector2 vertex in _vertices)
				{
					num = ((vertex.x < num) ? vertex.x : num);
					num2 = ((vertex.y < num2) ? vertex.y : num2);
					num3 = ((vertex.x > num3) ? vertex.x : num3);
					num4 = ((vertex.y > num4) ? vertex.y : num4);
				}
				return new Bounding(new Vector2(num, num2), new Vector2(num3, num4));
			}
			return default;
		}
	}

	public override void Draw(IGraphicsDraw gd)
	{
		int numberOfVertices = NumberOfVertices;
		for (int i = 0; i < numberOfVertices - 1; i++)
		{
			gd.DrawLine(GetPointAt(i), GetPointAt(i + 1));
		}
		if (closed && numberOfVertices > 2)
		{
			gd.DrawLine(GetPointAt(numberOfVertices - 1), GetPointAt(0));
		}
	}

	public void SetLJState(bool LJState)
	{
		_IsLJ = true;
	}

	public bool GetLJState()
	{
		return _IsLJ;
	}

	public List<Vector2> GetPolylineAV()
	{
		return _vertices;
	}

	public void AddVertexAt(int index, Vector2 point)
	{
		_vertices.Insert(index, point);
	}

	public void RemoveVertexAt(int index)
	{
		_vertices.RemoveAt(index);
	}

	public Vector2 GetPointAt(int index)
	{
		return _vertices[index];
	}

	public void SetPointAt(int index, Vector2 point)
	{
		_vertices[index] = point;
	}

	public override object Clone()
	{
		Polyline polyline = base.Clone() as Polyline;
		polyline._vertices.AddRange(_vertices);
		polyline._closed = _closed;
		polyline.DYIndex = nDYIndex;
		polyline.nIsWorkOver = nIsWorkOver;
		polyline.IsTCFlag = IsTCFlag;
		polyline.startP = startP;
		return polyline;
	}

	protected override DBObject CreateInstance()
	{
		return new Polyline();
	}

	public override void SetFirstP(Vector2 FistPoint)
	{
		int num = 0;
		if (!(Math.Abs(_vertices[0].x - _vertices[_vertices.Count - 1].x) < (double)Dist) || !(Math.Abs(_vertices[0].y - _vertices[_vertices.Count - 1].y) < (double)Dist))
		{
			return;
		}
		List<Vector2> list = new List<Vector2>();
		if (NumberOfVertices > 0)
		{
			for (int i = 0; i < NumberOfVertices; i++)
			{
				if (Math.Abs(_vertices[i].x - FistPoint.x) < (double)Dist && Math.Abs(_vertices[i].y - FistPoint.y) < (double)Dist)
				{
					num = i;
					break;
				}
				list.Add(_vertices[i]);
			}
		}
		if (num > 0)
		{
			_vertices.RemoveAt(_vertices.Count - 1);
			_vertices.RemoveRange(0, num);
			_vertices.InsertRange(_vertices.Count, list);
			_vertices.Add(_vertices[0]);
		}
	}

	public override void SetWorkOver(int nIndex)
	{
		IsWorkOver = nIndex;
	}

	public override void SetDYP(int nIndex)
	{
		nDYIndex = nIndex;
	}

	public override void Scale(double xscale, double yscale, Vector2 Center)
	{
		for (int i = 0; i < NumberOfVertices; i++)
		{
			Vector2 item = new Vector2
			{
				x = Center.x + (_vertices[i].x - Center.x) * xscale,
				y = Center.y + (_vertices[i].y - Center.y) * yscale
			};
			_vertices.RemoveAt(i);
			_vertices.Insert(i, item);
		}
	}

	public override void Translate(Vector2 translation)
	{
		for (int i = 0; i < NumberOfVertices; i++)
		{
			_vertices[i] += translation;
		}
	}

	public override void TransformBy(Matrix3 transform)
	{
		for (int i = 0; i < NumberOfVertices; i++)
		{
			_vertices[i] = transform * _vertices[i];
		}
	}

	public override List<ObjectSnapPoint> GetSnapPoints()
	{
		List<ObjectSnapPoint> list = new List<ObjectSnapPoint>();
		int numberOfVertices = NumberOfVertices;
		for (int i = 0; i < numberOfVertices; i++)
		{
			list.Add(new ObjectSnapPoint(ObjectSnapMode.End, GetPointAt(i)));
			if (i != numberOfVertices - 1)
			{
				list.Add(new ObjectSnapPoint(ObjectSnapMode.Mid, (GetPointAt(i) + GetPointAt(i + 1)) / 2.0));
			}
		}
		return list;
	}

	public override List<GripPoint> GetGripPoints()
	{
		List<GripPoint> list = new List<GripPoint>();
		int numberOfVertices = NumberOfVertices;
		for (int i = 0; i < numberOfVertices; i++)
		{
			list.Add(new GripPoint(GripPointType.End, _vertices[i]));
		}
		for (int j = 0; j < numberOfVertices - 1; j++)
		{
			GripPoint gripPoint = new GripPoint(GripPointType.Mid, (_vertices[j] + _vertices[j + 1]) / 2.0);
			gripPoint.xData1 = _vertices[j];
			gripPoint.xData2 = _vertices[j + 1];
			list.Add(gripPoint);
		}
		if (_closed && numberOfVertices > 2)
		{
			GripPoint gripPoint2 = new GripPoint(GripPointType.Mid, (_vertices[0] + _vertices[numberOfVertices - 1]) / 2.0);
			gripPoint2.xData1 = _vertices[0];
			gripPoint2.xData2 = _vertices[numberOfVertices - 1];
			list.Add(gripPoint2);
		}
		return list;
	}

	public override void SetGripPointAt(int index, GripPoint gripPoint, Vector2 newPosition)
	{
		switch (gripPoint.type)
		{
		case GripPointType.End:
			SetPointAt(index, newPosition);
			break;
		case GripPointType.Mid:
		{
			int numberOfVertices = NumberOfVertices;
			int num = index - numberOfVertices;
			if (num >= 0 && num <= numberOfVertices - 1)
			{
				int index2 = num;
				int num2 = num + 1;
				if (num2 == numberOfVertices)
				{
					num2 = 0;
				}
				Vector2 vector = newPosition - gripPoint.position;
				SetPointAt(index2, (Vector2)gripPoint.xData1 + vector);
				SetPointAt(num2, (Vector2)gripPoint.xData2 + vector);
			}
			break;
		}
		}
	}

	public override void XmlOut(XmlFiler filer)
	{
		base.XmlOut(filer);
		filer.Write("closed", _closed);
		string text = "";
		int num = 0;
		foreach (Vector2 vertex in _vertices)
		{
			if (++num > 1)
			{
				text += "|";
			}
			string text2 = text;
			double x = vertex.x;
			string text3 = x.ToString();
			x = vertex.y;
			text = text2 + text3 + ";" + x;
		}
		filer.Write("vertices", text);
	}

	public override void XmlIn(XmlFiler filer)
	{
		base.XmlIn(filer);
		filer.Read("closed", out _closed);
		filer.Read("vertices", out string value);
		string[] array = value.Split('|');
		double result = 0.0;
		double result2 = 0.0;
		string[] array2 = null;
		string[] array3 = array;
		foreach (string text in array3)
		{
			array2 = text.Split(';');
			if (array2.Length == 2 && double.TryParse(array2[0], out result) && double.TryParse(array2[1], out result2))
			{
				_vertices.Add(new Vector2(result, result2));
			}
		}
	}
}
