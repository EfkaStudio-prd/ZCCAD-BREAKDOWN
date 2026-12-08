using System.Collections.Generic;
using System.Drawing;
using LitCAD.Colors;
using LitCAD.DatabaseServices.Filer;
using LitMath;

namespace LitCAD.DatabaseServices;

public abstract class Entity : DBObject
{
	private LitCAD.Colors.Color _color = LitCAD.Colors.Color.ByLayer;

	private int _currentDYINdex = 0;

	private LineWeight _lineWeight = LineWeight.ByLayer;

	private ObjectId _layerId = ObjectId.Null;

	public override string className => "Entity";

	public abstract Bounding bounding { get; }

	public LitCAD.Colors.Color color
	{
		get
		{
			return _color;
		}
		set
		{
			_color = value;
		}
	}

	public int currentDYINdex
	{
		get
		{
			return _currentDYINdex;
		}
		set
		{
			_currentDYINdex = value;
		}
	}

	public System.Drawing.Color colorValue
	{
		get
		{
			switch (_color.colorMethod)
			{
			case ColorMethod.ByBlock:
				if (parent != null && parent is BlockReference)
				{
					BlockReference blockReference = parent as BlockReference;
					return blockReference.colorValue;
				}
				return System.Drawing.Color.FromArgb(_color.r, _color.g, _color.b);
			case ColorMethod.ByLayer:
			{
				Database database = this.database;
				if (database != null && database.layerTable.Has(this.layer))
				{
					Layer layer = database.layerTable[this.layer] as Layer;
					return layer.colorValue;
				}
				return System.Drawing.Color.FromArgb(_color.r, _color.g, _color.b);
			}
			default:
				return System.Drawing.Color.FromArgb(_color.r, _color.g, _color.b);
			}
		}
	}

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

	public ObjectId layerId
	{
		get
		{
			return _layerId;
		}
		set
		{
			_layerId = value;
		}
	}

	public string layer
	{
		get
		{
			Database database = this.database;
			if (database != null && _layerId != ObjectId.Null && database.layerTable.Has(_layerId))
			{
				Layer layer = database.GetObject(_layerId) as Layer;
				return layer.name;
			}
			return "";
		}
		set
		{
			Database database = this.database;
			if (database != null && database.layerTable.Has(value))
			{
				_layerId = database.layerTable[value].id;
			}
		}
	}

	public virtual void Draw(IGraphicsDraw gd)
	{
	}

	public override object Clone()
	{
		Entity entity = base.Clone() as Entity;
		entity._color = _color;
		entity._layerId = _layerId;
		return entity;
	}

	public abstract void SetDYP(int nIndex);

	public abstract void SetWorkOver(int nIndex);

	public abstract void SetFirstP(Vector2 FistPoint);

	public abstract void Scale(double xcale, double yscale, Vector2 Center);

	public abstract void Translate(Vector2 translation);

	public abstract void TransformBy(Matrix3 transform);

	protected override void _Erase()
	{
		if (_parent != null)
		{
			Block block = _parent as Block;
			block.RemoveEntity(this);
		}
	}

	public virtual List<ObjectSnapPoint> GetSnapPoints()
	{
		return null;
	}

	public virtual List<GripPoint> GetGripPoints()
	{
		return null;
	}

	public virtual void SetGripPointAt(int index, GripPoint gripPoint, Vector2 newPosition)
	{
	}

	public override void XmlOut(XmlFiler filer)
	{
		base.XmlOut(filer);
		filer.Write("color", _color);
		filer.Write("lineWeight", _lineWeight.ToString());
		filer.Write("layer", _layerId);
	}

	public override void XmlIn(XmlFiler filer)
	{
		base.XmlIn(filer);
		filer.Read("color", out _color);
		filer.Read("lineWeight", out _lineWeight);
		filer.Read("layer", out _layerId);
	}
}
