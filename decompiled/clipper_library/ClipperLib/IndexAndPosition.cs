namespace ClipperLib;

public struct IndexAndPosition
{
	public int Index { get; private set; }

	public IntPoint Position { get; private set; }

	public IndexAndPosition(int index, IntPoint position)
	{
		Index = index;
		Position = position;
	}
}
