using System.Collections;

namespace DXFLibrary;

public abstract class Element
{
	internal Data startTag = new Data(-10, 0);

	internal Data endTag = new Data(-10, 0);

	protected ArrayList data;

	protected ArrayList elements;

	protected ArrayList dataAcceptanceList;

	protected ArrayList elementAcceptanceList;

	internal string s;

	public string Name => ((Data)data[0]).data.ToString();

	protected Element()
	{
		data = new ArrayList();
		elements = new ArrayList();
		dataAcceptanceList = new ArrayList();
		elementAcceptanceList = new ArrayList();
	}

	public Element(string s)
	{
		this.s = s;
	}

	internal int AddElement(Element e)
	{
		if (IsAccepted(e))
		{
			return elements.Add(e);
		}
		throw new UnexpectedElement();
	}

	internal void InsertElement(int index, Element e)
	{
		if (IsAccepted(e))
		{
			elements.Insert(index, e);
			return;
		}
		throw new UnexpectedElement();
	}

	internal void RemoveElementAt(int index)
	{
		elements.RemoveAt(index);
	}

	internal Element GetElement(int index)
	{
		return (Element)elements[index];
	}

	internal int ElementCount()
	{
		return elements.Count;
	}

	internal int AddData(Data e)
	{
		if (IsAccepted(e))
		{
			return data.Add(e);
		}
		throw new UnexpectedElement();
	}

	internal void InsertData(int index, Data e)
	{
		if (IsAccepted(e))
		{
			data.Insert(index, e);
			return;
		}
		throw new UnexpectedElement();
	}

	internal void RemoveDataAt(int index)
	{
		data.RemoveAt(index);
	}

	internal Data GetData(int index)
	{
		return (Data)data[index];
	}

	internal int GetIndexFor(int code)
	{
		foreach (Data datum in this.data)
		{
			if (datum.code == code)
			{
				return data.IndexOf(datum);
			}
		}
		return -1;
	}

	internal Data GetDataFor(int code)
	{
		foreach (Data datum in data)
		{
			if (datum.code == code)
			{
				return datum;
			}
		}
		return new Data(-10, 0);
	}

	internal int DataCount()
	{
		return data.Count;
	}

	protected bool IsAccepted(Data d)
	{
		if (dataAcceptanceList.Contains(d.code))
		{
			return isCorectData(d);
		}
		return false;
	}

	protected bool IsAccepted(Element e)
	{
		return true;
	}

	protected bool isCorectData(Data d)
	{
		if (d.code >= 290 && d.code <= 299)
		{
			if (d.data.GetType().ToString() == "System.Boolean")
			{
				return true;
			}
			return false;
		}
		if ((d.code >= 60 && d.code <= 79) || (d.code >= 270 && d.code <= 289) || (d.code >= 370 && d.code <= 389) || (d.code >= 170 && d.code <= 179))
		{
			if (d.data.GetType().ToString() == "System.Int16")
			{
				return true;
			}
			return false;
		}
		if ((d.code >= 90 && d.code <= 99) || d.code == 1071)
		{
			if (d.data.GetType().ToString() == "System.Int32")
			{
				return true;
			}
			return false;
		}
		if ((d.code >= 10 && d.code <= 59) || (d.code >= 110 && d.code <= 149) || (d.code >= 210 && d.code <= 239) || (d.code >= 1010 && d.code <= 1059))
		{
			if (d.data.GetType().ToString() == "System.Double")
			{
				return true;
			}
			return false;
		}
		if (d.code == 100 || d.code == 102 || d.code == 105 || d.code == 999 || (d.code >= 300 && d.code <= 369) || (d.code >= 390 && d.code <= 399) || (d.code >= 410 && d.code <= 419))
		{
			if (d.data.GetType().ToString() == "System.String" && ((string)d.data).Length <= 255)
			{
				return true;
			}
			return false;
		}
		if ((d.code >= 0 && d.code <= 9) || (d.code >= 1000 && d.code <= 1009))
		{
			if (d.data.GetType().ToString() == "System.String")
			{
				return true;
			}
			return false;
		}
		return false;
	}

	public void AddReplace(int cod, object o)
	{
		int indexFor = GetIndexFor(cod);
		if (indexFor == -1)
		{
			AddData(new Data(cod, o));
			return;
		}
		data.RemoveAt(indexFor);
		InsertData(indexFor, new Data(cod, o));
	}

	public void AddData(int cod, object o)
	{
		AddData(new Data(cod, o));
	}
}
