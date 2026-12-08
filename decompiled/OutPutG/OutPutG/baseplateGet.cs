namespace OutPutG;

public class baseplateGet
{
	public bool[] bUsed = new bool[2];

	public bool[] bOutside = new bool[2];

	public double[] dbAlignment = new double[2];

	public string[] strCurPathBasplate = new string[2];

	public baseplateGet()
	{
		for (int i = 0; i < 2; i++)
		{
			bUsed[i] = false;
			bOutside[i] = false;
			dbAlignment[i] = 0.0;
		}
		strCurPathBasplate[0] = "D:\\baseplate.dxf";
		strCurPathBasplate[1] = "D:\\panel.dxf";
	}
}
