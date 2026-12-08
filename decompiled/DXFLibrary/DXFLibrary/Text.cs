namespace DXFLibrary;

public class Text : Entity
{
	public Text(string text, double x, double y, double height, string layer)
		: base("TEXT", layer)
	{
		dataAcceptanceList.AddRange(new int[19]
		{
			39, 10, 20, 30, 40, 1, 50, 41, 51, 7,
			71, 72, 11, 21, 31, 210, 220, 230, 73
		});
		AddReplace(10, x);
		AddReplace(20, y);
		AddReplace(1, text);
		AddReplace(40, height);
	}

	public void SetHorizontalJustification(short flag)
	{
		AddReplace(72, flag);
	}

	public void SetVerticalJustification(short flag)
	{
		AddReplace(73, flag);
	}

	public void SetSecoundAlignament(double x, double y)
	{
		AddReplace(11, x);
		AddReplace(21, y);
	}
}
