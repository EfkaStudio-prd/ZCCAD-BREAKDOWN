namespace DXFLibrary;

public class Tables : Section
{
	public Tables()
		: base("TABLES")
	{
	}

	public void addTable(Table t)
	{
		AddElement(t);
	}
}
