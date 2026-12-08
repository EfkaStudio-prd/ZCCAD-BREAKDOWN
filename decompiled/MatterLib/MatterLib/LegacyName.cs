using System;

namespace MatterLib;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Field, AllowMultiple = true)]
public class LegacyName : Attribute
{
	private string ᜀ;

	public string Name => ᜀ;

	public LegacyName(string name)
	{
		ᜀ = name;
	}
}
