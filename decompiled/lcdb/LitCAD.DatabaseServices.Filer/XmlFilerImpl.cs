using System;
using System.Xml;
using LitCAD.Colors;
using LitMath;

namespace LitCAD.DatabaseServices.Filer;

internal class XmlFilerImpl : XmlFiler
{
	protected XmlDocument _xmldoc = null;

	protected XmlNode _curXmlNode = null;

	internal XmlDocument xmldoc => _xmldoc;

	internal XmlNode curXmlNode
	{
		get
		{
			return _curXmlNode;
		}
		set
		{
			_curXmlNode = value;
		}
	}

	public XmlFilerImpl()
	{
		_xmldoc = new XmlDocument();
	}

	public XmlFilerImpl(XmlNode parentNode)
	{
		_curXmlNode = parentNode.OwnerDocument;
		_curXmlNode = parentNode;
	}

	public void Load(string xmlFileFullPath)
	{
		_xmldoc.Load(xmlFileFullPath);
	}

	public void Save(string fileFullPath)
	{
		if (_xmldoc != null)
		{
			_xmldoc.Save(fileFullPath);
		}
	}

	internal void NewSubNodeAndInsert(string name)
	{
		XmlElement newChild = _xmldoc.CreateElement(name);
		if (_curXmlNode != null)
		{
			_curXmlNode.AppendChild(newChild);
		}
		else
		{
			_xmldoc.AppendChild(newChild);
		}
		_curXmlNode = newChild;
	}

	internal void Pop()
	{
		_curXmlNode = _curXmlNode.ParentNode;
	}

	internal bool _Write(string name, object value)
	{
		XmlElement xmlElement = _xmldoc.CreateElement(name);
		if (xmlElement == null)
		{
			return false;
		}
		xmlElement.InnerText = value.ToString();
		_curXmlNode.AppendChild(xmlElement);
		return true;
	}

	public override bool Write(string name, string value)
	{
		XmlElement xmlElement = _xmldoc.CreateElement(name);
		if (xmlElement == null)
		{
			return false;
		}
		xmlElement.InnerText = value;
		_curXmlNode.AppendChild(xmlElement);
		return true;
	}

	public override bool Write(string name, bool value)
	{
		return _Write(name, value);
	}

	public override bool Write(string name, byte value)
	{
		return _Write(name, value);
	}

	public override bool Write(string name, uint value)
	{
		return _Write(name, value);
	}

	public override bool Write(string name, int value)
	{
		return _Write(name, value);
	}

	public override bool Write(string name, double value)
	{
		return _Write(name, value);
	}

	public override bool Write(string name, Vector2 value)
	{
		XmlElement xmlElement = _xmldoc.CreateElement(name);
		if (xmlElement == null)
		{
			return false;
		}
		xmlElement.InnerText = value.x + ";" + value.y;
		_curXmlNode.AppendChild(xmlElement);
		return true;
	}

	public override bool Write(string name, Color value)
	{
		return _Write(name, value);
	}

	public override bool Write(string name, ObjectId value)
	{
		return _Write(name, value);
	}

	public override bool Write(string name, LineWeight value)
	{
		return _Write(name, value);
	}

	public override bool Read(string name, out string value)
	{
		XmlNode xmlNode = _curXmlNode.SelectSingleNode(name);
		if (xmlNode == null)
		{
			value = "";
			return false;
		}
		value = xmlNode.InnerText;
		return true;
	}

	public override bool Read(string name, out bool value)
	{
		XmlNode xmlNode = _curXmlNode.SelectSingleNode(name);
		if (xmlNode == null)
		{
			value = true;
			return false;
		}
		return bool.TryParse(xmlNode.InnerText, out value);
	}

	public override bool Read(string name, out byte value)
	{
		XmlNode xmlNode = _curXmlNode.SelectSingleNode(name);
		if (xmlNode == null)
		{
			value = 0;
			return false;
		}
		return byte.TryParse(xmlNode.InnerText, out value);
	}

	public override bool Read(string name, out uint value)
	{
		XmlNode xmlNode = _curXmlNode.SelectSingleNode(name);
		if (xmlNode == null)
		{
			value = 0u;
			return false;
		}
		return uint.TryParse(xmlNode.InnerText, out value);
	}

	public override bool Read(string name, out int value)
	{
		XmlNode xmlNode = _curXmlNode.SelectSingleNode(name);
		if (xmlNode == null)
		{
			value = 0;
			return false;
		}
		return int.TryParse(xmlNode.InnerText, out value);
	}

	public override bool Read(string name, out double value)
	{
		XmlNode xmlNode = _curXmlNode.SelectSingleNode(name);
		if (xmlNode == null)
		{
			value = 0.0;
			return false;
		}
		return double.TryParse(xmlNode.InnerText, out value);
	}

	public override bool Read(string name, out Vector2 value)
	{
		value = new Vector2(0.0, 0.0);
		XmlNode xmlNode = _curXmlNode.SelectSingleNode(name);
		if (xmlNode == null)
		{
			return false;
		}
		string innerText = xmlNode.InnerText;
		string[] array = innerText.Split(';');
		if (array.Length != 2)
		{
			return false;
		}
		double result = 0.0;
		if (!double.TryParse(array[0], out result))
		{
			return false;
		}
		double result2 = 0.0;
		if (!double.TryParse(array[1], out result2))
		{
			return false;
		}
		value.Set(result, result2);
		return true;
	}

	public override bool Read(string name, out Color value)
	{
		XmlNode xmlNode = _curXmlNode.SelectSingleNode(name);
		if (xmlNode == null)
		{
			value = Color.ByLayer;
			return false;
		}
		return Color.TryParse(xmlNode.InnerText, out value);
	}

	public override bool Read(string name, out ObjectId value)
	{
		XmlNode xmlNode = _curXmlNode.SelectSingleNode(name);
		if (xmlNode == null)
		{
			value = ObjectId.Null;
			return false;
		}
		return ObjectId.TryParse(xmlNode.InnerText, out value);
	}

	public override bool Read(string name, out LineWeight value)
	{
		XmlNode xmlNode = _curXmlNode.SelectSingleNode(name);
		if (xmlNode == null)
		{
			value = LineWeight.ByLineWeightDefault;
			return false;
		}
		value = (LineWeight)Enum.Parse(typeof(LineWeight), xmlNode.InnerText, ignoreCase: true);
		return true;
	}
}
