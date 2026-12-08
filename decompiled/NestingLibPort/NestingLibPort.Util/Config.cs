namespace NestingLibPort.Util;

public class Config
{
	public static int CLIIPER_SCALE = 10000;

	public static double CURVE_TOLERANCE = 0.02;

	public double SPACING;

	public int POPULATION_SIZE;

	public int MUTATION_RATE;

	private bool ᜀ;

	public bool USE_HOLE;

	public Config()
	{
		CLIIPER_SCALE = 10000;
		CURVE_TOLERANCE = 0.5;
		SPACING = 100.0;
		POPULATION_SIZE = 100;
		MUTATION_RATE = 100;
		ᜀ = false;
		USE_HOLE = false;
	}

	public bool isCONCAVE()
	{
		return ᜀ;
	}

	public bool isUSE_HOLE()
	{
		return USE_HOLE;
	}
}
