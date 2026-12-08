namespace DXFLibrary;

public class Entities : Section
{
	public Entities()
		: base("ENTITIES")
	{
	}

	public void AddEntity(Entity e)
	{
		AddElement(e);
	}
}
