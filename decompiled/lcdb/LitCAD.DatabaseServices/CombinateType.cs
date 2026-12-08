using System;
using System.Collections.Generic;
using System.Drawing;
using LitCAD.DatabaseServices.Filer;
using LitMath;

namespace LitCAD.DatabaseServices;

public class CombinateType : Entity
{
	private List<CombinateData> _vertices = new List<CombinateData>();

	private List<double> _Pknotvertices = new List<double>();

	private bool _closed = false;

	private int Dist = 1;

	private int nDYIndex = 0;

	private int IsWorkOver = 0;

	public override string className => "CombinateType";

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
				foreach (CombinateData vertex in _vertices)
				{
					foreach (Vector2 vertex2 in vertex._vertices)
					{
						num = ((vertex2.x < num) ? vertex2.x : num);
						num2 = ((vertex2.y < num2) ? vertex2.y : num2);
						num3 = ((vertex2.x > num3) ? vertex2.x : num3);
						num4 = ((vertex2.y > num4) ? vertex2.y : num4);
					}
				}
				return new Bounding(new Vector2(num, num2), new Vector2(num3, num4));
			}
			return default;
		}
	}

	public override void Draw(IGraphicsDraw gd)
	{
		int numberOfVertices = NumberOfVertices;
		gd.DrawCombinateSPLine(_vertices, _Pknotvertices, IsWorkOver);
	}

	public void AddVertexAt(int index, CombinateData point)
	{
		_vertices.Insert(index, point);
	}

	public void RemoveVertexAt(int index)
	{
		_vertices.RemoveAt(index);
	}

	public CombinateData GetLXPoint(int nindex)
	{
		return _vertices[nindex];
	}

	public int GetKnotCount(int nindex)
	{
		return _vertices[nindex].knot.Count;
	}

	public List<double> GetKnotVect(int nindex)
	{
		return _vertices[nindex].knot;
	}

	public int GetLXPointCount(int nindex)
	{
		return _vertices[nindex]._vertices.Count;
	}

	public Vector2 GetPointAt(int index, int index2)
	{
		return _vertices[index]._vertices[index2];
	}

	public List<CombinateData> GetPolylineAV()
	{
		return _vertices;
	}

	public void SetPointAt(int index, int index2, Vector2 point)
	{
		_vertices[index]._vertices[index2] = point;
	}

	public override void SetWorkOver(int nIndex)
	{
		IsWorkOver = nIndex;
	}

	public override void SetDYP(int nIndex)
	{
		nDYIndex = nIndex;
		for (int i = 0; i < _vertices.Count; i++)
		{
			_vertices[i].nDYIndex = nIndex;
		}
	}

	public override object Clone()
	{
		CombinateType combinateType = base.Clone() as CombinateType;
		List<CombinateData> list = new List<CombinateData>();
		for (int i = 0; i < NumberOfVertices; i++)
		{
			CombinateData combinateData = new CombinateData();
			combinateData._vertices = new List<Vector2>();
			for (int j = 0; j < _vertices[i]._vertices.Count; j++)
			{
				Vector2 item = new Vector2(_vertices[i]._vertices[j].x, _vertices[i]._vertices[j].y);
				combinateData._vertices.Add(item);
			}
			for (int k = 0; k < _vertices[i].knot.Count; k++)
			{
				combinateData.knot.Add(_vertices[i].knot[k]);
			}
			combinateData.PointTyte = _vertices[i].PointTyte;
			combinateData.radius = _vertices[i].radius;
			combinateData.startAngle = _vertices[i].startAngle;
			combinateData.endAngle = _vertices[i].endAngle;
			combinateData.width = _vertices[i].width;
			combinateData.heighth = _vertices[i].heighth;
			combinateData.mColor = _vertices[i].mColor;
			combinateData.nDYIndex = _vertices[i].nDYIndex;
			combinateData.nStartP = _vertices[i].nStartP;
			combinateData.IndividualPoints = _vertices[i].IndividualPoints;
			list.Add(combinateData);
		}
		combinateType._vertices.AddRange(list);
		combinateType._closed = _closed;
		combinateType.nIsWorkOver = nIsWorkOver;
		return combinateType;
	}

	protected override DBObject CreateInstance()
	{
		return new CombinateType();
	}

	public override void SetFirstP(Vector2 FistPoint)
	{
		for (int i = 0; i < NumberOfVertices; i++)
		{
			if (_vertices[i].PointTyte == 0 || _vertices[i].PointTyte == 1 || _vertices[i].PointTyte == 2 || _vertices[i].PointTyte == 3)
			{
				continue;
			}
			if (_vertices[i].PointTyte == 4)
			{
				int num = 0;
				int num2 = 0;
				if (!(Math.Abs(_vertices[i]._vertices[0].x - _vertices[i]._vertices[_vertices[i]._vertices.Count - 1].x) < (double)Dist) || !(Math.Abs(_vertices[i]._vertices[0].y - _vertices[i]._vertices[_vertices[i]._vertices.Count - 1].y) < (double)Dist))
				{
					break;
				}
				List<Vector2> list = new List<Vector2>();
				int count = _vertices[i]._vertices.Count;
				if (count > 0)
				{
					for (int j = 0; j < count; j++)
					{
						if (Math.Abs(_vertices[i]._vertices[j].x - FistPoint.x) < (double)Dist && Math.Abs(_vertices[i]._vertices[j].y - FistPoint.y) < (double)Dist)
						{
							num = i;
							num2 = 1;
							break;
						}
						list.Add(_vertices[i]._vertices[j]);
					}
				}
				if (num2 == 1 && num > 0)
				{
					_vertices[i]._vertices.RemoveAt(_vertices[i]._vertices.Count - 1);
					_vertices[i]._vertices.RemoveRange(0, num);
					_vertices[i]._vertices.InsertRange(_vertices[i]._vertices.Count, list);
					_vertices[i]._vertices.Add(_vertices[i]._vertices[0]);
				}
			}
			else
			{
				if (_vertices[i].PointTyte != 5)
				{
					continue;
				}
				int nStartP = 0;
				int num3 = 0;
				for (int k = 0; k < _vertices[i]._vertices.Count; k++)
				{
					if (Math.Abs(_vertices[i]._vertices[k].x - FistPoint.x) < (double)Dist && Math.Abs(_vertices[i]._vertices[k].y - FistPoint.y) < (double)Dist)
					{
						nStartP = k;
						num3 = 1;
						break;
					}
				}
				if (num3 == 1)
				{
					_vertices[i].nStartP = nStartP;
				}
			}
		}
	}

	public override void Scale(double xscale, double yscale, Vector2 Center)
	{
		for (int i = 0; i < NumberOfVertices; i++)
		{
			for (int j = 0; j < _vertices[i]._vertices.Count; j++)
			{
				Vector2 item = new Vector2
				{
					x = Center.x + (_vertices[i]._vertices[j].x - Center.x) * xscale,
					y = Center.y + (_vertices[i]._vertices[j].y - Center.y) * yscale
				};
				_vertices[i]._vertices.RemoveAt(i);
				_vertices[i]._vertices.Insert(i, item);
			}
		}
	}

	public override void Translate(Vector2 translation)
	{
		for (int i = 0; i < NumberOfVertices; i++)
		{
			for (int j = 0; j < _vertices[i]._vertices.Count; j++)
			{
				_vertices[i]._vertices[j] += translation;
			}
		}
	}

	public override void TransformBy(Matrix3 transform)
	{
		for (int i = 0; i < NumberOfVertices; i++)
		{
			for (int j = 0; j < _vertices[i]._vertices.Count; j++)
			{
				_vertices[i]._vertices[j] = transform * _vertices[i]._vertices[j];
			}
		}
	}

	public override List<ObjectSnapPoint> GetSnapPoints()
	{
		List<ObjectSnapPoint> list = new List<ObjectSnapPoint>();
		int numberOfVertices = NumberOfVertices;
		for (int i = 0; i < numberOfVertices; i++)
		{
			if (_vertices[i].PointTyte == 0)
			{
				list.Add(new ObjectSnapPoint(ObjectSnapMode.End, _vertices[i]._vertices[0]));
				list.Add(new ObjectSnapPoint(ObjectSnapMode.End, _vertices[i]._vertices[1]));
				list.Add(new ObjectSnapPoint(ObjectSnapMode.Mid, (_vertices[i]._vertices[0] + _vertices[i]._vertices[1]) / 2.0));
			}
			else
			{
				if (_vertices[i].PointTyte == 1 || _vertices[i].PointTyte == 2 || _vertices[i].PointTyte == 3)
				{
					continue;
				}
				if (_vertices[i].PointTyte == 4)
				{
					for (int j = 0; j < _vertices[i]._vertices.Count; j++)
					{
						list.Add(new ObjectSnapPoint(ObjectSnapMode.End, GetPointAt(i, j)));
						if (j != _vertices[i]._vertices.Count - 1)
						{
							list.Add(new ObjectSnapPoint(ObjectSnapMode.Mid, (GetPointAt(i, j) + GetPointAt(i, j + 1)) / 2.0));
						}
					}
					return list;
				}
				if (_vertices[i].PointTyte != 5)
				{
					continue;
				}
				for (int k = 0; k < _vertices[i]._vertices.Count; k++)
				{
					list.Add(new ObjectSnapPoint(ObjectSnapMode.End, GetPointAt(i, k)));
					if (k != _vertices[i]._vertices.Count - 1)
					{
						list.Add(new ObjectSnapPoint(ObjectSnapMode.Mid, (GetPointAt(i, k) + GetPointAt(i, k + 1)) / 2.0));
					}
				}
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
			if (_vertices[i].PointTyte == 0)
			{
				for (int j = 0; j < _vertices[i]._vertices.Count - 1; j++)
				{
					list.Add(new GripPoint(GripPointType.End, _vertices[i]._vertices[j]));
					list.Add(new GripPoint(GripPointType.End, _vertices[i]._vertices[j + 1]));
				}
			}
			else
			{
				if (_vertices[i].PointTyte == 1 || _vertices[i].PointTyte == 2 || _vertices[i].PointTyte == 3)
				{
					continue;
				}
				if (_vertices[i].PointTyte == 4)
				{
					for (int k = 0; k < _vertices[i]._vertices.Count - 1; k++)
					{
						list.Add(new GripPoint(GripPointType.End, _vertices[i]._vertices[k]));
					}
					if (_closed && _vertices[i]._vertices.Count > 2)
					{
						GripPoint gripPoint = new GripPoint(GripPointType.Mid, (_vertices[i]._vertices[0] + _vertices[i]._vertices[_vertices[i]._vertices.Count - 1]) / 2.0);
						gripPoint.xData1 = _vertices[i]._vertices[0];
						gripPoint.xData2 = _vertices[i]._vertices[_vertices[i]._vertices.Count - 1];
						list.Add(gripPoint);
					}
				}
				else if (_vertices[i].PointTyte == 5)
				{
					for (int l = 0; l < _vertices[i]._vertices.Count - 1; l++)
					{
						GripPoint gripPoint2 = new GripPoint(GripPointType.Mid, (_vertices[i]._vertices[l] + _vertices[i]._vertices[l + 1]) / 2.0);
						gripPoint2.xData1 = _vertices[i]._vertices[l];
						gripPoint2.xData2 = _vertices[i]._vertices[l + 1];
						list.Add(gripPoint2);
					}
					if (_closed && _vertices[i]._vertices.Count > 2)
					{
						GripPoint gripPoint3 = new GripPoint(GripPointType.Mid, (_vertices[i]._vertices[0] + _vertices[i]._vertices[_vertices[i]._vertices.Count - 1]) / 2.0);
						gripPoint3.xData1 = _vertices[i]._vertices[0];
						gripPoint3.xData2 = _vertices[i]._vertices[_vertices[i]._vertices.Count - 1];
						list.Add(gripPoint3);
					}
				}
			}
		}
		return list;
	}

	public override void SetGripPointAt(int index, GripPoint gripPoint, Vector2 newPosition)
	{
		switch (gripPoint.type)
		{
		case GripPointType.End:
			SetPointAt(index, 0, newPosition);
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
				SetPointAt(index2, 0, (Vector2)gripPoint.xData1 + vector);
				SetPointAt(num2, 0, (Vector2)gripPoint.xData2 + vector);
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
		int numberOfVertices = NumberOfVertices;
		for (int i = 0; i < numberOfVertices; i++)
		{
			num = 0;
			foreach (Vector2 vertex in _vertices[i]._vertices)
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
			text += "*";
			num = 0;
			foreach (double item in _vertices[i].knot)
			{
				if (++num > 1)
				{
					text += "|";
				}
				text += item;
			}
			text += "*";
			text += _vertices[i].PointTyte;
			text += "*";
			text += _vertices[i].radius;
			text += "*";
			text += _vertices[i].startAngle;
			text += "*";
			text += _vertices[i].endAngle;
			text += "*";
			text += _vertices[i].width;
			text += "*";
			text += _vertices[i].heighth;
			text += "*";
			text += _vertices[i].nStartP;
			text += "*";
			text += _vertices[i]._closed;
			text += "*";
			text += ColorTranslator.ToHtml(_vertices[i].mColor);
			text += "*";
			text += _vertices[i].nDYIndex;
			text += "*";
			text += _vertices[i].IndividualPoints;
			text += "&";
		}
		filer.Write("vertices", text);
	}

	public override void XmlIn(XmlFiler filer)
	{
		base.XmlIn(filer);
		filer.Read("closed", out _closed);
		filer.Read("vertices", out string value);
		string[] array = value.Split('&');
		int num = array.Length;
		for (int i = 0; i < num - 1; i++)
		{
			CombinateData combinateData = new CombinateData();
			string[] array2 = array[i].Split('*');
			string[] array3 = array2[0].Split('|');
			double result = 0.0;
			double result2 = 0.0;
			string[] array4 = null;
			string[] array5 = array3;
			foreach (string text in array5)
			{
				array4 = text.Split(';');
				if (array4.Length == 2 && double.TryParse(array4[0], out result) && double.TryParse(array4[1], out result2))
				{
					combinateData._vertices.Add(new Vector2(result, result2));
				}
			}
			array3 = array2[1].Split('|');
			string[] array6 = array3;
			foreach (string value2 in array6)
			{
				combinateData.knot.Add(Convert.ToDouble(value2));
			}
			combinateData.PointTyte = Convert.ToInt32(array2[2]);
			combinateData.radius = Convert.ToDouble(array2[3]);
			combinateData.startAngle = Convert.ToDouble(array2[4]);
			combinateData.endAngle = Convert.ToDouble(array2[5]);
			combinateData.width = Convert.ToDouble(array2[6]);
			combinateData.heighth = Convert.ToDouble(array2[7]);
			combinateData.nStartP = Convert.ToInt32(array2[8]);
			combinateData._closed = Convert.ToBoolean(array2[9]);
			combinateData.mColor = ColorTranslator.FromHtml(array2[10]);
			combinateData.nDYIndex = Convert.ToInt32(array2[11]);
			combinateData.IndividualPoints = Convert.ToBoolean(array2[12]);
			_vertices.Add(combinateData);
		}
	}
}
