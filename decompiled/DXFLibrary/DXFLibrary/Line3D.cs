namespace DXFLibrary;

public class Line3D : Entity
{
	public Line3D(string layer, double xi, double yi, double zi, double xf, double yf, double zf)
		: base("LINE", layer)
	{
		dataAcceptanceList.AddRange(new int[10] { 39, 10, 20, 30, 11, 21, 31, 210, 220, 230 });
		AddReplace(10, xi);
		AddReplace(20, yi);
		AddReplace(30, zi);
		AddReplace(11, xf);
		AddReplace(21, yf);
		AddReplace(31, zf);
	}

	public void setInitialPoint(double x, double y, double z)
	{
		AddReplace(10, x);
		AddReplace(20, x);
		AddReplace(30, z);
	}

	public void setFinalPoint(double x, double y, double z)
	{
		AddReplace(11, x);
		AddReplace(21, x);
		AddReplace(31, z);
	}
}
