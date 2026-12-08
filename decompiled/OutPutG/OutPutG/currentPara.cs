namespace OutPutG;

public class currentPara
{
	public double[] dbGlueLen = new double[8];

	public int iGlueNo;

	public int iSpeedWork;

	public bool[] bFootStepOffset = new bool[3];

	public bool bSharpOffset;

	public double dbSharpOffset;

	public double dbDistanceCur;

	public int iNozzle2CurN;

	public double[] dbNozzleClearPosX = new double[4];

	public double[] dbNozzleClearPosY = new double[4];

	public double[] dbPosCur = new double[3];

	public bool bFillSwitch1;

	public bool bFillSwitch2;

	public int nPanFillStart1;

	public int nPanFillStart2;

	public int iExtruderPre;

	public bool bEngLanguage;

	public bool bUpdatePara;

	public bool bFindAngleMax;

	public currentPara()
	{
		for (int i = 0; i < 8; i++)
		{
			dbGlueLen[i] = 0.0;
		}
		iGlueNo = 0;
		iSpeedWork = 2400;
		bFootStepOffset[0] = false;
		bFootStepOffset[1] = false;
		bFootStepOffset[2] = false;
		bSharpOffset = false;
		dbSharpOffset = 0.0;
		dbDistanceCur = 0.0;
		iNozzle2CurN = 9999999;
		for (int i = 0; i < 3; i++)
		{
			dbNozzleClearPosX[i] = 0.0;
			dbNozzleClearPosY[i] = 0.0;
		}
		for (int i = 0; i < 3; i++)
		{
			dbPosCur[i] = 0.0;
		}
		bFillSwitch1 = false;
		bFillSwitch2 = false;
		nPanFillStart1 = 0;
		nPanFillStart2 = 0;
		bEngLanguage = false;
		iExtruderPre = 0;
		bUpdatePara = false;
		bFindAngleMax = false;
	}
}
