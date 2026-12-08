using System.Drawing;

namespace OutPutG;

public class FColor
{
	public float R;

	public float G;

	public float B;

	public int iR;

	public int iG;

	public int iB;

	public FColor()
	{
		R = 1f;
		G = 1f;
		B = 1f;
		iR = 255;
		iG = 255;
		iB = 255;
	}

	public FColor(int _R, int _G, int _B)
	{
		iR = _R;
		iG = _G;
		iB = _B;
		R = 1f / 255f * (float)_R;
		G = 1f / 255f * (float)_G;
		B = 1f / 255f * (float)_B;
	}

	public FColor(Color _clr)
	{
		iR = _clr.R;
		iG = _clr.G;
		iB = _clr.B;
		R = 1f / 255f * (float)(int)_clr.R;
		G = 1f / 255f * (float)(int)_clr.G;
		B = 1f / 255f * (float)(int)_clr.B;
	}
}
