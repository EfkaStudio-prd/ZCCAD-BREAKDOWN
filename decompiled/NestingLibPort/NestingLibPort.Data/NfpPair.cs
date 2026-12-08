namespace NestingLibPort.Data;

public class NfpPair
{
	private NestPath ᜀ;

	private NestPath ᜁ;

	private NfpKey ᜂ;

	public NfpPair(NestPath a, NestPath b, NfpKey key)
	{
		ᜀ = a;
		ᜁ = b;
		ᜂ = key;
	}

	public NestPath getA()
	{
		return ᜀ;
	}

	public void setA(NestPath a)
	{
		ᜀ = a;
	}

	public NestPath getB()
	{
		return ᜁ;
	}

	public void setB(NestPath b)
	{
		ᜁ = b;
	}

	public NfpKey getKey()
	{
		return ᜂ;
	}

	public void setKey(NfpKey key)
	{
		ᜂ = key;
	}
}
