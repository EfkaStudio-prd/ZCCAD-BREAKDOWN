namespace OutPutG;

public class letterShell
{
	public int iSideLineSel;

	public bool bPrintDir;

	public double dbHeightShell;

	public double dbWidthSide;

	public double dbHeightTop;

	public double dbHeightLow;

	public double dbHeightLayer;

	public double dbOffsetPreSide;

	public int iNumPreSide;

	public double dbWidthKnife;

	public double dbThicknessOrigin;

	public double dbThicknessCompensate;

	public int iThichnessCount;

	public double dbThichnessHeight;

	public double dbThichnessOffset;

	public double dbHeightPin;

	public double dbWidthSidePin;

	public string sCurFileName;

	public letterShell()
	{
		iSideLineSel = 0;
		bPrintDir = false;
		dbHeightShell = 30.0;
		dbWidthSide = 0.0;
		dbHeightTop = 2.0;
		dbHeightLow = 10.0;
		dbHeightLayer = 0.3;
		dbOffsetPreSide = 15.0;
		iNumPreSide = 2;
		dbWidthKnife = 0.4;
		dbThicknessOrigin = 1.2;
		dbThicknessCompensate = 0.0;
		iThichnessCount = 1;
		dbThichnessHeight = 0.0;
		dbThichnessOffset = 0.8;
		dbHeightPin = 0.0;
		dbWidthSidePin = 0.0;
		sCurFileName = "";
	}
}
