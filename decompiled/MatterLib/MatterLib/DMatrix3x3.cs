using ClipperLib;

namespace MatterLib;

public class DMatrix3x3
{
	public double[,] m;

	public DMatrix3x3()
	{
		m = new double[3, 3];
		base._002Ector();
		m[0, 0] = 1.0;
		m[1, 0] = 0.0;
		m[2, 0] = 0.0;
		m[0, 1] = 0.0;
		m[1, 1] = 1.0;
		m[2, 1] = 0.0;
		m[0, 2] = 0.0;
		m[1, 2] = 0.0;
		m[2, 2] = 1.0;
	}

	public DMatrix3x3(string valueToSetTo)
	{
		int a_ = 0;
		m = new double[3, 3];
		base._002Ector();
		valueToSetTo = valueToSetTo.Replace(Vector3FloatEx.b("铎", a_), "");
		valueToSetTo = valueToSetTo.Replace(Vector3FloatEx.b("鋎", a_), "");
		string[] array = valueToSetTo.Split(',');
		m[0, 0] = double.Parse(array[0]);
		m[1, 0] = double.Parse(array[1]);
		m[2, 0] = double.Parse(array[2]);
		m[0, 1] = double.Parse(array[3]);
		m[1, 1] = double.Parse(array[4]);
		m[2, 1] = double.Parse(array[5]);
		m[0, 2] = double.Parse(array[6]);
		m[1, 2] = double.Parse(array[7]);
		m[2, 2] = double.Parse(array[8]);
	}

	public IntPoint apply(Vector3 p)
	{
		if (true)
		{
		}
		return new IntPoint((long)(p.X * m[0, 0] + p.Y * m[1, 0] + p.Z * m[2, 0]), (long)(p.X * m[0, 1] + p.Y * m[1, 1] + p.Z * m[2, 1]), (long)(p.X * m[0, 2] + p.Y * m[1, 2] + p.Z * m[2, 2]));
	}

	public override string ToString()
	{
		int a_ = 7;
		if (true)
		{
		}
		return Vector3FloatEx.b("跕菗ꇙ\uecdbꏝ쳟駡헣鯥쓧釩\udeeb鏭귯\udef1꿳践쯷蟹탻藽㓿缁⠃紅㴇眉儋∍䬏椑∓欕㐗愙⬛挝ట夡ᰣ嬥甧眩", a_).FormatWith(m[0, 0], m[1, 0], m[2, 0], m[0, 1], m[1, 1], m[2, 1], m[0, 2], m[1, 2], m[2, 2]);
	}
}
