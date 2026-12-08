using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;
using LitCAD.ApplicationServices;

namespace LitCAD.Properties;

[CompilerGenerated]
[DebuggerNonUserCode]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "16.0.0.0")]
internal class Resources
{
	private static ResourceManager ᜀ;

	private static CultureInfo ᜁ;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager
	{
		get
		{
			int a_ = 0;
			ResourceManager result = default;
			while (true)
			{
				bool flag = ᜀ == null;
				if (true)
				{
				}
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 3:
						if (flag)
						{
							num = 2;
							continue;
						}
						goto case 0;
					case 0:
						result = ᜀ;
						num = 1;
						continue;
					case 2:
					{
						ResourceManager resourceManager = new ResourceManager(Selections.b("\u2e61\u0d63ብ⭧⭩⡫䁭\u206fq\u1b73ٵᵷࡹࡻ\u177d\ue57f\uf181ꪃ풅\ued87黎\ue38bﮍ\ue28f\uf191\uf193\ue595", a_), typeof(Resources).Assembly);
						ᜀ = resourceManager;
						num = 0;
						continue;
					}
					case 1:
						return result;
					}
					break;
				}
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static CultureInfo Culture
	{
		get
		{
			return ᜁ;
		}
		set
		{
			ᜁ = value;
		}
	}

	internal Resources()
	{
	}
}
