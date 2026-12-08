namespace DXFLibrary;

public class TableEntry : Element
{
	internal TableEntry(string type)
	{
		dataAcceptanceList.AddRange(new int[7] { 0, 5, 105, 102, 330, 360, 100 });
		startTag = new Data(0, type);
	}

	internal TableEntry(string dxfcode, bool withDxfCode)
		: base(dxfcode)
	{
	}
}
