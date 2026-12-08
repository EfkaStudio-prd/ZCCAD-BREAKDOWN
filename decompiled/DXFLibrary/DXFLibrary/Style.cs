namespace DXFLibrary;

public class Style : TableEntry
{
	public Style(string name, bool shape, double height, double width, double obliqueAngle, bool backward, bool upsidedown, double lastHeightUsed, string primaryFontFile)
		: base("STYLE")
	{
		dataAcceptanceList.AddRange(new int[9] { 2, 70, 40, 41, 50, 71, 42, 3, 4 });
		AddData(2, name);
		short num = 0;
		if (shape)
		{
			num++;
		}
		AddData(70, num);
		AddData(40, height);
		AddData(41, width);
		AddData(50, obliqueAngle);
		short num2 = 0;
		if (backward)
		{
			num2 += 2;
		}
		if (upsidedown)
		{
			num2 += 4;
		}
		AddData(71, num2);
		if (height == 0.0)
		{
			AddData(42, lastHeightUsed);
		}
		AddData(3, primaryFontFile);
	}
}
