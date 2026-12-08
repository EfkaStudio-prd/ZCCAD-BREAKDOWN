using System.Xml;
using LitCAD.DatabaseServices.Filer;

namespace LitCAD.DatabaseServices;

public class LayerTable : DBTable
{
	private ObjectId _layerZeroId = ObjectId.Null;

	public override string className => "LayerTable";

	public ObjectId layerZeroId => _layerZeroId;

	internal LayerTable(Database db)
		: base(db, Database.LayerTableId)
	{
		Layer layer = new Layer("0");
		Add(layer);
		_layerZeroId = layer.id;
	}

	public override void XmlIn(XmlFiler filer)
	{
		XmlFilerImpl xmlFilerImpl = filer as XmlFilerImpl;
		base.XmlIn(filer);
		XmlNode curXmlNode = xmlFilerImpl.curXmlNode;
		XmlNodeList xmlNodeList = curXmlNode.SelectNodes("Layer");
		foreach (XmlNode item in xmlNodeList)
		{
			Layer layer = new Layer();
			xmlFilerImpl.curXmlNode = item;
			layer.XmlIn(xmlFilerImpl);
			_Add(layer);
		}
		xmlFilerImpl.curXmlNode = curXmlNode;
	}
}
