using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace DXFLib;

public class DXFUCSRecord : DXFRecord
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string ᜀ;

	private DXFPoint ᜁ = new DXFPoint();

	private DXFPoint ᜂ = new DXFPoint();

	private DXFPoint ᜃ = new DXFPoint();

	public string UCSName
	{
		[CompilerGenerated]
		get
		{
			return ᜀ;
		}
		[CompilerGenerated]
		set
		{
			ᜀ = value;
		}
	}

	public DXFPoint Origin => ᜁ;

	public DXFPoint XAxis => ᜂ;

	public DXFPoint YAxis => ᜃ;
}
