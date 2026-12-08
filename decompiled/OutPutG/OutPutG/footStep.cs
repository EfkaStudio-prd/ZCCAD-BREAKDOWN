namespace OutPutG;

public class footStep
{
	public bool[] bUsed = new bool[7];

	public double[] dbPos = new double[7];

	public double[] dbHeight = new double[7];

	public double[] dbWidth = new double[7];

	public int iSpeed;

	public double dbGlueOffsetXY;

	public double dbGlueWidth;

	public double dbGlueThickness;

	public footStep()
	{
		for (int i = 0; i < 7; i++)
		{
			bUsed[i] = false;
			dbPos[i] = 55.0;
			dbHeight[i] = 1.2;
			dbWidth[i] = 1.2;
		}
		int num = 0;
		bUsed[num] = false;
		dbPos[num] = 5.0;
		dbHeight[num] = 0.0;
		dbWidth[num] = 1.2;
		num = 1;
		bUsed[num] = false;
		dbPos[num] = 27.0;
		dbHeight[num] = 0.3;
		dbWidth[num] = 1.2;
		num = 2;
		bUsed[num] = false;
		dbPos[num] = 3.0;
		dbHeight[num] = 0.0;
		dbWidth[num] = 1.0;
		iSpeed = 2400;
		dbGlueOffsetXY = 0.6;
		dbGlueWidth = 1.2;
		dbGlueThickness = 0.0;
	}
}
