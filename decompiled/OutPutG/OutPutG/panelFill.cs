namespace OutPutG;

public class panelFill
{
	public bool bUsedFlower;

	public bool bUsedFill;

	public bool bLineSide;

	public double dbHeight;

	public double dbWidth;

	public double dbThickBot;

	public int iSpeed;

	public double dbGlueWidth;

	public int iExtruder;

	public panelFill()
	{
		bUsedFlower = false;
		bUsedFill = false;
		bLineSide = false;
		dbHeight = 3.0;
		dbWidth = 1.3;
		iSpeed = 2400;
		dbGlueWidth = 1.2;
		dbThickBot = 0.6;
		iExtruder = 0;
	}
}
