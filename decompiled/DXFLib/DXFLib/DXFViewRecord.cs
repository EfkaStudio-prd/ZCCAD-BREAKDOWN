using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace DXFLib;

public class DXFViewRecord : DXFRecord
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string ᜀ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜁ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜂ;

	private DXFPoint ᜃ = new DXFPoint();

	private DXFPoint ᜄ = new DXFPoint();

	private DXFPoint ᜅ = new DXFPoint();

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜆ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜇ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜈ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜉ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int ᜊ;

	public string ViewPortName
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

	public double Height
	{
		[CompilerGenerated]
		get
		{
			return ᜁ;
		}
		[CompilerGenerated]
		set
		{
			ᜁ = value;
		}
	}

	public double Width
	{
		[CompilerGenerated]
		get
		{
			return ᜂ;
		}
		[CompilerGenerated]
		set
		{
			ᜂ = value;
		}
	}

	public DXFPoint Center => ᜃ;

	public DXFPoint Direction => ᜄ;

	public DXFPoint Target => ᜅ;

	public double FrontClippingPlane
	{
		[CompilerGenerated]
		get
		{
			return ᜆ;
		}
		[CompilerGenerated]
		set
		{
			ᜆ = value;
		}
	}

	public double BackClippingPlane
	{
		[CompilerGenerated]
		get
		{
			return ᜇ;
		}
		[CompilerGenerated]
		set
		{
			ᜇ = value;
		}
	}

	public double TwistAngle
	{
		[CompilerGenerated]
		get
		{
			return ᜈ;
		}
		[CompilerGenerated]
		set
		{
			ᜈ = value;
		}
	}

	public double LensLength
	{
		[CompilerGenerated]
		get
		{
			return ᜉ;
		}
		[CompilerGenerated]
		set
		{
			ᜉ = value;
		}
	}

	public int ViewMode
	{
		[CompilerGenerated]
		get
		{
			return ᜊ;
		}
		[CompilerGenerated]
		set
		{
			ᜊ = value;
		}
	}
}
