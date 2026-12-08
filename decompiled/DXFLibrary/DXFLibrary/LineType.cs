namespace DXFLibrary;

public class LineType : TableEntry
{
	private short nrElements;

	public LineType(string name, string description, double patternLength)
		: base("LTYPE")
	{
		dataAcceptanceList.AddRange(new int[15]
		{
			2, 70, 3, 72, 73, 40, 49, 74, 75, 340,
			46, 50, 44, 45, 9
		});
		AddReplace(2, name);
		AddData(70, (short)0);
		AddData(3, description);
		AddData(72, (short)65);
		nrElements = 0;
		AddReplace(73, nrElements);
		AddReplace(40, patternLength);
	}

	public LineType(string s)
		: base(s, withDxfCode: true)
	{
	}

	public void AddElement(double length)
	{
		AddData(49, length);
		nrElements++;
		AddReplace(73, nrElements);
	}

	public void AddElement(double length, string text, bool absoluteRotation, double rotation)
	{
		AddData(49, length);
		if (absoluteRotation)
		{
			AddData(74, (short)3);
		}
		else
		{
			AddData(74, (short)2);
		}
		AddData(75, (short)0);
		AddData(50, rotation);
		AddData(9, text);
		nrElements++;
		AddReplace(73, nrElements);
	}

	public void AddElement(double length, short shapeNumber, bool absoluteRotation, double rotation)
	{
		AddData(49, length);
		if (absoluteRotation)
		{
			AddData(74, (short)5);
		}
		else
		{
			AddData(74, (short)4);
		}
		AddData(75, shapeNumber);
		if (rotation != -1000.0)
		{
			AddData(50, rotation);
		}
		nrElements++;
		AddReplace(73, nrElements);
	}
}
