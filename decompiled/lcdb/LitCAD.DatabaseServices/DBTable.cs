using System;
using System.Collections;
using System.Collections.Generic;
using LitCAD.DatabaseServices.Filer;

namespace LitCAD.DatabaseServices;

public abstract class DBTable : DBObject, IEnumerable<DBTableRecord>, IEnumerable
{
	public delegate void ItemAdded(DBTableRecord item);

	public delegate void ItemRemoved(DBTableRecord item);

	protected List<DBTableRecord> _items = new List<DBTableRecord>();

	protected Dictionary<string, DBTableRecord> _dictName2Item = new Dictionary<string, DBTableRecord>();

	private Database _database = null;

	public override string className => "DBTable";

	public override Database database => _database;

	public override DBTable dbtable => this;

	public int Count => _items.Count;

	public DBTableRecord this[string key]
	{
		get
		{
			if (Has(key))
			{
				return _dictName2Item[key];
			}
			return null;
		}
	}

	public event ItemAdded itemAdded;

	public event ItemRemoved itemRemoved;

	internal DBTable(Database db, ObjectId tableId)
	{
		_database = db;
		_id = tableId;
	}

	public override object Clone()
	{
		throw new Exception("DBTable can not be cloned.");
	}

	protected override DBObject CreateInstance()
	{
		throw new NotImplementedException();
	}

	protected override void _Erase()
	{
	}

	public virtual ObjectId Add(DBTableRecord tblRecord)
	{
		if (tblRecord.id != ObjectId.Null)
		{
			throw new Exception("TableRecord is not newly created");
		}
		return _Add(tblRecord);
	}

	protected ObjectId _Add(DBTableRecord tblRecord)
	{
		_items.Add(tblRecord);
		tblRecord._dbtable = this;
		_dictName2Item[tblRecord.name] = tblRecord;
		tblRecord.SetParent(this);
		_database.IdentifyObject(tblRecord);
		if (itemAdded != null)
		{
			itemAdded(tblRecord);
		}
		return tblRecord.id;
	}

	public virtual void Remove(DBTableRecord tblRecord)
	{
		if (_items.Remove(tblRecord))
		{
			_dictName2Item.Remove(tblRecord.name);
			if (itemRemoved != null)
			{
				itemRemoved(tblRecord);
			}
		}
	}

	internal virtual void Clear()
	{
		_items.Clear();
		_dictName2Item.Clear();
	}

	public bool Has(string key)
	{
		return _dictName2Item.ContainsKey(key);
	}

	public bool Has(ObjectId id)
	{
		foreach (DBTableRecord item in _items)
		{
			if (item.id == id)
			{
				return true;
			}
		}
		return false;
	}

	public override void XmlOut(XmlFiler filer)
	{
		XmlFilerImpl xmlFilerImpl = filer as XmlFilerImpl;
		base.XmlOut(filer);
		foreach (DBTableRecord item in _items)
		{
			xmlFilerImpl.NewSubNodeAndInsert(item.className);
			item.XmlOut(filer);
			xmlFilerImpl.Pop();
		}
	}

	public override void XmlIn(XmlFiler filer)
	{
		base.XmlIn(filer);
	}

	public IEnumerator<DBTableRecord> GetEnumerator()
	{
		return _items.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
