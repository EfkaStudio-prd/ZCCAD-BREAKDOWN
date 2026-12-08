namespace DXFLibrary;

public class Variable : Element
{
	public string VarName => (string)((Data)data[0]).data;

	public object Value => ((Data)data[1]).data;

	public Variable(string nume, int dataType, object val)
	{
		startTag = new Data(0, 0);
		endTag = new Data(0, 0);
		data.Add(new Data(9, nume));
		data.Add(new Data(dataType, val));
	}
}
