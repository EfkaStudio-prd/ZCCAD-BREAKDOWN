namespace OutPutG;

public class colorControl
{
	public int iLayerNum;

	public double dbLayerOffset;

	public double[] dbLayerHeight = new double[7];

	public int[] iLayerGlueNo = new int[7];

	public bool bNozzleUsed;

	public double dbNozzleOffset;

	public int iNozzleCount;

	public int iSpeed;

	public double dbGlueWidth;

	public colorControl()
	{
		iLayerNum = 1;
		dbLayerOffset = 0.0;
		for (int i = 0; i < 7; i++)
		{
			dbLayerHeight[i] = 8.0;
			iLayerGlueNo[i] = 1;
		}
		bNozzleUsed = false;
		dbNozzleOffset = 0.4;
		iNozzleCount = 1;
		iSpeed = 2400;
		dbGlueWidth = 1.2;
	}
}
