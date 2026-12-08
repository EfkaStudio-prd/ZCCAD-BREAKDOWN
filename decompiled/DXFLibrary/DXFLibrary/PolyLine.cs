namespace DXFLibrary;

public class PolyLine : Entity
{
	public PolyLine(string layer)
		: base("POLYLINE", layer)
	{
		dataAcceptanceList.AddRange(new int[17]
		{
			66, 10, 20, 30, 39, 70, 40, 41, 71, 72,
			73, 74, 75, 210, 220, 230, 66
		});
		AddElement(new SeqEnd(layer));
		AddReplace(66, (short)1);
	}

	public void AddVertex(Vertex v)
	{
		InsertElement(ElementCount() - 1, v);
	}

	public void AddVertex(double x, double y)
	{
		AddVertex(new Vertex(x, y, layer));
	}
}
