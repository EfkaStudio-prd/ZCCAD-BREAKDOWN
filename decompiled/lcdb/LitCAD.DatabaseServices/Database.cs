using System.Collections.Generic;
using System.IO;
using System.Xml;
using LitCAD.DatabaseServices.Filer;

namespace LitCAD.DatabaseServices;

public class Database
{
	private BlockTable _blockTable = null;

	private LayerTable _layerTable = null;

	private Dictionary<ObjectId, DBObject> _dictId2Object = null;

	private ObjectIdMgr _idMgr = null;

	private string _fileName = null;

	public BlockTable blockTable => _blockTable;

	public static ObjectId BlockTableId => new ObjectId(TableIds.BlockTableId);

	public static ObjectId LayerTableId => new ObjectId(TableIds.LayerTableId);

	public LayerTable layerTable => _layerTable;

	internal ObjectId currentMaxId
	{
		get
		{
			if (_dictId2Object == null || _dictId2Object.Count == 0)
			{
				return ObjectId.Null;
			}
			ObjectId objectId = ObjectId.Null;
			foreach (KeyValuePair<ObjectId, DBObject> item in _dictId2Object)
			{
				if (item.Key.CompareTo(objectId) > 0)
				{
					objectId = item.Key;
				}
			}
			return objectId;
		}
	}

	public string fileName => _fileName;

	public Database()
	{
		_dictId2Object = new Dictionary<ObjectId, DBObject>();
		_idMgr = new ObjectIdMgr(this);
		_blockTable = new BlockTable(this);
		Block tblRecord = new Block
		{
			name = "ModelSpace"
		};
		_blockTable.Add(tblRecord);
		IdentifyDBTable(_blockTable);
		_layerTable = new LayerTable(this);
		IdentifyDBTable(_layerTable);
	}

	public DBObject GetObject(ObjectId oid)
	{
		if (_dictId2Object.ContainsKey(oid))
		{
			return _dictId2Object[oid];
		}
		return null;
	}

	public void Open(string fileFullPath)
	{
		if (_fileName == null || _fileName == "")
		{
			XmlIn(fileFullPath);
		}
	}

	public void Save()
	{
		if (_fileName != null && File.Exists(_fileName))
		{
			XmlOut(_fileName);
		}
	}

	public void SaveAs(string fileFullPath, bool rename = false)
	{
		XmlOut(fileFullPath);
		if (rename)
		{
			_fileName = fileFullPath;
		}
	}

	internal void XmlOut(string xmlFileFullPath)
	{
		XmlFilerImpl xmlFilerImpl = new XmlFilerImpl();
		xmlFilerImpl.NewSubNodeAndInsert("Database");
		xmlFilerImpl.NewSubNodeAndInsert(_blockTable.className);
		_blockTable.XmlOut(xmlFilerImpl);
		xmlFilerImpl.Pop();
		xmlFilerImpl.NewSubNodeAndInsert(_layerTable.className);
		_layerTable.XmlOut(xmlFilerImpl);
		xmlFilerImpl.Pop();
		xmlFilerImpl.Pop();
		xmlFilerImpl.Save(xmlFileFullPath);
	}

	internal bool XmlIn(string xmlFileFullPath)
	{
		XmlFilerImpl xmlFilerImpl = new XmlFilerImpl();
		xmlFilerImpl.Load(xmlFileFullPath);
		XmlDocument xmldoc = xmlFilerImpl.xmldoc;
		XmlNode xmlNode = xmldoc.SelectSingleNode("Database");
		if (xmlNode == null)
		{
			return false;
		}
		xmlFilerImpl.curXmlNode = xmlNode;
		ClearLayerTable();
		ClearBlockTable();
		XmlNode xmlNode2 = xmlNode.SelectSingleNode(_layerTable.className);
		if (xmlNode2 == null)
		{
			return false;
		}
		xmlFilerImpl.curXmlNode = xmlNode2;
		_layerTable.XmlIn(xmlFilerImpl);
		XmlNode xmlNode3 = xmlNode.SelectSingleNode(_blockTable.className);
		if (xmlNode3 == null)
		{
			return false;
		}
		xmlFilerImpl.curXmlNode = xmlNode3;
		_blockTable.XmlIn(xmlFilerImpl);
		_fileName = xmlFileFullPath;
		_idMgr.reset();
		return true;
	}

	private void ClearLayerTable()
	{
		List<Layer> list = new List<Layer>();
		foreach (Layer item in _layerTable)
		{
			list.Add(item);
		}
		_layerTable.Clear();
		foreach (Layer item2 in list)
		{
			item2.Erase();
		}
	}

	public void CombinationBlock()
	{
		Dictionary<Entity, Entity> dictionary = new Dictionary<Entity, Entity>();
		List<Block> list = new List<Block>();
		foreach (Block item in _blockTable)
		{
			foreach (Entity item2 in item)
			{
				dictionary[item2] = item2;
			}
			item.Clear();
			list.Add(item);
		}
		_blockTable.Clear();
	}

	private void ClearBlockTable()
	{
		Dictionary<Entity, Entity> dictionary = new Dictionary<Entity, Entity>();
		List<Block> list = new List<Block>();
		foreach (Block item in _blockTable)
		{
			foreach (Entity item2 in item)
			{
				dictionary[item2] = item2;
			}
			item.Clear();
			list.Add(item);
		}
		_blockTable.Clear();
		foreach (KeyValuePair<Entity, Entity> item3 in dictionary)
		{
			item3.Key.Erase();
		}
		foreach (Block item4 in list)
		{
			item4.Erase();
		}
	}

	private void IdentifyDBTable(DBTable table)
	{
		MapSingleObject(table);
	}

	internal void IdentifyObject(DBObject obj)
	{
		IdentifyObjectSingle(obj);
		if (!(obj is Block))
		{
			return;
		}
		Block block = obj as Block;
		foreach (Entity item in block)
		{
			IdentifyObjectSingle(item);
		}
	}

	private void IdentifyObjectSingle(DBObject obj)
	{
		if (obj.id.isNull)
		{
			obj.SetId(_idMgr.NextId);
		}
		MapSingleObject(obj);
	}

	private void MapObject(DBObject obj)
	{
		MapSingleObject(obj);
		if (!(obj is Block))
		{
			return;
		}
		Block block = obj as Block;
		foreach (Entity item in block)
		{
			MapSingleObject(item);
		}
	}

	internal void UnmapObject(DBObject obj)
	{
		UnmapSingleObject(obj);
		if (!(obj is Block))
		{
			return;
		}
		Block block = obj as Block;
		foreach (Entity item in block)
		{
			UnmapSingleObject(item);
		}
	}

	private void MapSingleObject(DBObject obj)
	{
		_dictId2Object[obj.id] = obj;
	}

	private void UnmapSingleObject(DBObject obj)
	{
		_dictId2Object.Remove(obj.id);
	}
}
