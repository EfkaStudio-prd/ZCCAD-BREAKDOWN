namespace OutPutG;

public class gluePara
{
	public double dbStuffWidth;

	public double dbDisGlueBack;

	public double[] dbCompensateNear = new double[8];

	public double[] dbCompensateFar = new double[8];

	public double[] dbCompensateDis = new double[8];

	public int iSpeedColorSwitch;

	public int iSpeedColorBack;

	public double dbDisColorBack;

	public double dbCompensateColor;

	public double dbPointGap;

	public gluePara()
	{
		dbStuffWidth = 1.75;
		dbDisGlueBack = 2.0;
		for (int i = 0; i < 8; i++)
		{
			dbCompensateNear[i] = 0.5;
			dbCompensateFar[i] = 0.2;
			dbCompensateDis[i] = 20.0;
		}
		iSpeedColorSwitch = 1200;
		iSpeedColorBack = 300;
		dbDisColorBack = 80.0;
		dbCompensateColor = 5.0;
		dbPointGap = 0.0;
	}
}
