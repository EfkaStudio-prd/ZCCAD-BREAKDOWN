namespace DXFLibrary;

public abstract class Entity : Element
{
	public string layer
	{
		get
		{
			return (string)GetDataFor(8).data;
		}
		set
		{
			AddReplace(8, s);
		}
	}

	public Entity(string name, string layer)
	{
		dataAcceptanceList.AddRange(new int[16]
		{
			0, 5, 102, 330, 360, 100, 67, 410, 8, 6,
			62, 370, 48, 60, 92, 310
		});
		startTag = new Data(0, name);
		AddData(new Data(8, layer));
	}
}
