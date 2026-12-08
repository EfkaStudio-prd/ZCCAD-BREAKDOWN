namespace DXFLibrary;

public class Document
{
	internal Header header;

	internal Entities entities;

	internal Blocks blocks;

	internal Tables tables;

	public Document()
	{
		entities = new Entities();
	}

	public void SetHeader(Header h)
	{
		header = h;
	}

	public void SetEntities(Entities e)
	{
		entities = e;
	}

	public void SetBlocks(Blocks b)
	{
		blocks = b;
	}

	public void SetTables(Tables t)
	{
		tables = t;
	}

	public void add(Entity e)
	{
		entities.AddEntity(e);
	}

	public void add(Block b)
	{
		blocks.addBlock(b);
	}
}
