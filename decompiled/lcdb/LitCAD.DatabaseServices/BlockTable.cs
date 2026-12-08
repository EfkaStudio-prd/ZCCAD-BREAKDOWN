using System.Xml;
using LitCAD.DatabaseServices.Filer;

namespace LitCAD.DatabaseServices;

public class BlockTable : DBTable
{
	public override string className => "BlockTable";

	internal BlockTable(Database db)
		: base(db, Database.BlockTableId)
	{
	}

	public override void XmlIn(XmlFiler filer)
	{
		XmlFilerImpl xmlFilerImpl = filer as XmlFilerImpl;
		base.XmlIn(filer);
		XmlNode curXmlNode = xmlFilerImpl.curXmlNode;
		XmlNodeList xmlNodeList = curXmlNode.SelectNodes("Block");
		foreach (XmlNode item in xmlNodeList)
		{
			Block block = new Block();
			block._dbtable = this;
			xmlFilerImpl.curXmlNode = item;
			block.XmlIn(xmlFilerImpl);
			_Add(block);
		}
		xmlFilerImpl.curXmlNode = curXmlNode;
	}
}
