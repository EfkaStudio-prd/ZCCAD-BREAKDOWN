using System;
using LitCAD.DatabaseServices.Filer;

namespace LitCAD.DatabaseServices;

public abstract class DBObject : ICloneable
{
	protected ObjectId _id = ObjectId.Null;

	protected DBObject _parent = null;

	public virtual string className => "DBObject";

	public ObjectId id => _id;

	public virtual Database database
	{
		get
		{
			if (dbtable != null)
			{
				return dbtable.database;
			}
			return null;
		}
	}

	public virtual DBTable dbtable
	{
		get
		{
			if (_parent == null)
			{
				return null;
			}
			for (DBObject dBObject = _parent; dBObject != null; dBObject = dBObject.parent)
			{
				if (dBObject is DBTableRecord)
				{
					DBTableRecord dBTableRecord = dBObject as DBTableRecord;
					return dBTableRecord.dbtable;
				}
			}
			return null;
		}
	}

	public DBObject parent => _parent;

	public ObjectId parentId
	{
		get
		{
			if (_parent == null)
			{
				return ObjectId.Null;
			}
			return _parent.id;
		}
	}

	internal void SetId(ObjectId newId)
	{
		_id = newId;
	}

	internal void SetParent(DBObject parent)
	{
		_parent = parent;
	}

	public DBObject()
	{
	}

	public virtual object Clone()
	{
		DBObject dBObject = CreateInstance();
		dBObject._id = ObjectId.Null;
		dBObject._parent = null;
		return dBObject;
	}

	protected abstract DBObject CreateInstance();

	public void Erase()
	{
		Database database = this.database;
		if (database != null)
		{
			database.UnmapObject(this);
			_Erase();
			_id = ObjectId.Null;
		}
	}

	protected virtual void _Erase()
	{
	}

	public virtual void XmlOut(XmlFiler filer)
	{
		filer.Write("id", _id);
	}

	public virtual void XmlIn(XmlFiler filer)
	{
		filer.Read("id", out _id);
	}
}
