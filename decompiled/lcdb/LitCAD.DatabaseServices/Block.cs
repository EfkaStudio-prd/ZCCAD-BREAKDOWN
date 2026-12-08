using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using LitCAD.DatabaseServices.Filer;

namespace LitCAD.DatabaseServices;

public class Block : DBTableRecord, IEnumerable<Entity>, IEnumerable
{
	private List<Entity> _items = new List<Entity>();

	public override string className => "Block";

	public override object Clone()
	{
		Block block = base.Clone() as Block;
		foreach (Entity item in _items)
		{
			Entity entity = item.Clone() as Entity;
			block.AppendEntity(entity);
		}
		return block;
	}

	protected override DBObject CreateInstance()
	{
		return new Block();
	}

	public ObjectId AppendEntity(Entity entity)
	{
		if (entity.id != ObjectId.Null)
		{
		}
		return _AppendEntity(entity);
	}

	private ObjectId _AppendEntity(Entity entity)
	{
		if (_id == ObjectId.Null)
		{
			_items.Add(entity);
			entity.SetParent(this);
		}
		else
		{
			_items.Add(entity);
			entity.SetParent(this);
			database.IdentifyObject(entity);
		}
		return entity.id;
	}

	internal void RemoveEntity(Entity entity)
	{
		_items.Remove(entity);
	}

	internal void Clear()
	{
		_items.Clear();
	}

	public void ClearEntity()
	{
		_items.Clear();
	}

	public override void XmlOut(XmlFiler filer)
	{
		XmlFilerImpl xmlFilerImpl = filer as XmlFilerImpl;
		base.XmlOut(filer);
		xmlFilerImpl.NewSubNodeAndInsert("entities");
		foreach (Entity item in _items)
		{
			xmlFilerImpl.NewSubNodeAndInsert(item.className);
			item.XmlOut(filer);
			xmlFilerImpl.Pop();
		}
		xmlFilerImpl.Pop();
	}

	public override void XmlIn(XmlFiler filer)
	{
		XmlFilerImpl xmlFilerImpl = filer as XmlFilerImpl;
		base.XmlIn(xmlFilerImpl);
		XmlNode curXmlNode = xmlFilerImpl.curXmlNode;
		XmlNode xmlNode = curXmlNode.SelectSingleNode("entities");
		if (xmlNode != null && xmlNode.ChildNodes != null)
		{
			foreach (XmlNode childNode in xmlNode.ChildNodes)
			{
				Type type = Type.GetType("LitCAD.DatabaseServices." + childNode.Name);
				if ((object)type != null && Activator.CreateInstance(type) is Entity entity)
				{
					xmlFilerImpl.curXmlNode = childNode;
					entity.XmlIn(xmlFilerImpl);
					_AppendEntity(entity);
				}
			}
		}
		xmlFilerImpl.curXmlNode = curXmlNode;
	}

	public List<Entity> GetEntities()
	{
		return _items;
	}

	public IEnumerator<Entity> GetEnumerator()
	{
		return _items.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
