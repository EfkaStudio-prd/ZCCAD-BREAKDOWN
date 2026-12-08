using System;

namespace MatterLib;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Property | AttributeTargets.Field)]
public class SettingDescription : Attribute
{
	private string ᜀ;

	public string Description => ᜀ;

	public SettingDescription(string description)
	{
		ᜀ = description;
	}
}
