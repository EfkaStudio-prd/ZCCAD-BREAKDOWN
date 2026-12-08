namespace DXFLibrary;

public class Table : Element
{
	public Table(string type)
	{
		dataAcceptanceList.AddRange(new int[9] { 0, 2, 5, 102, 360, 102, 330, 100, 70 });
		AddReplace(2, type);
		startTag = new Data(0, "TABLE");
		endTag = new Data(0, "ENDTAB");
	}

	public void AddTableEntry(TableEntry te)
	{
		AddElement(te);
	}
}
