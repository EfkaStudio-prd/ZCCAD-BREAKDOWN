namespace DXFLibrary;

public class Blocks : Section
{
	public Blocks()
		: base("BLOCKS")
	{
	}

	public Blocks(string s)
		: base(s, userDxfCode: true)
	{
	}

	public void addBlock(Block b)
	{
		elements.Add(b);
	}
}
