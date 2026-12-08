namespace OutPutG;

public class printf3D_base
{
	public string strCurFilePath;

	public int iSpeedWork;

	public int iSpeedZ;

	public int iSpeedGlueAhead;

	public int iSpeedGlueBack;

	public int iSpeedFirstLayer;

	public double dbDisClear;

	public int iSpeedIdle;

	public double dbHeightIdleSta;

	public double dbHeightIdle;

	public double dbDisIdle;

	public double dbEndPosGluePoint;

	public int iT0;

	public int iT1;

	public bool bHeadTear;

	public bool bNonPullback;

	public int iMachineSel;

	public double dbDisEarlyOff;

	public printf3D_base()
	{
		strCurFilePath = "C:\\Users\\Administrator\\Desktop\\1.gcode";
		iSpeedWork = 3600;
		iSpeedZ = 300;
		iSpeedGlueAhead = 4800;
		iSpeedGlueBack = 12000;
		iSpeedFirstLayer = 1800;
		dbDisClear = 30.0;
		iSpeedIdle = 18000;
		dbHeightIdleSta = 0.1;
		dbHeightIdle = 0.4;
		dbDisIdle = 1200.0;
		dbEndPosGluePoint = 0.0;
		iT0 = 230;
		iT1 = 230;
		bHeadTear = false;
		bNonPullback = false;
		iMachineSel = 1;
		dbDisEarlyOff = 0.0;
	}
}
