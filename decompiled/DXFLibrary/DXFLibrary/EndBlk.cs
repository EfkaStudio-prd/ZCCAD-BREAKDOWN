namespace DXFLibrary;

public class EndBlk : Element
{
	public EndBlk()
	{
		dataAcceptanceList.AddRange(new int[6] { 0, 5, 8, 102, 330, 100 });
		startTag = new Data(0, "ENDBLK");
	}

	public EndBlk(Block b)
		: this()
	{
		if (b.GetIndexFor(5) != -1)
		{
			AddData(b.GetDataFor(5));
		}
		if (b.GetIndexFor(8) != -1)
		{
			AddData(b.GetDataFor(8));
		}
	}
}
