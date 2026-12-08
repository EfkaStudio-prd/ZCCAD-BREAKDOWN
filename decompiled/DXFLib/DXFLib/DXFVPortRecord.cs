using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace DXFLib;

public class DXFVPortRecord : DXFRecord
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string ᜀ;

	private DXFPoint ᜁ = new DXFPoint();

	private DXFPoint ᜂ = new DXFPoint();

	private DXFPoint ᜃ = new DXFPoint();

	private DXFPoint ᜄ = new DXFPoint();

	private DXFPoint ᜅ = new DXFPoint();

	private DXFPoint ᜆ = new DXFPoint();

	private DXFPoint ᜇ = new DXFPoint();

	private DXFPoint ᜈ = new DXFPoint();

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜉ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜊ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜋ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜌ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜍ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜎ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜏ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int ᜐ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int ᜑ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int _1712;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int _1713;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int _1714;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int _1715;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int _1716;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int _1717;

	public string VPortName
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

	public DXFPoint LowerLeftCorner => ᜁ;

	public DXFPoint UpperRightCorner => ᜂ;

	public DXFPoint Center => ᜃ;

	public DXFPoint SnapBase => ᜄ;

	public DXFPoint SnapSpacing => ᜅ;

	public DXFPoint GridSpacing => ᜆ;

	public DXFPoint Direction => ᜇ;

	public DXFPoint Target => ᜈ;

	public double Height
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

	public double AspectRatio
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

	public double LensLength
	{
		[CompilerGenerated]
		get
		{
			return ᜋ;
		}
		[CompilerGenerated]
		set
		{
			ᜋ = value;
		}
	}

	public double FrontClippingPlane
	{
		[CompilerGenerated]
		get
		{
			return ᜌ;
		}
		[CompilerGenerated]
		set
		{
			ᜌ = value;
		}
	}

	public double BackClippingPlane
	{
		[CompilerGenerated]
		get
		{
			return ᜍ;
		}
		[CompilerGenerated]
		set
		{
			ᜍ = value;
		}
	}

	public double SnapRotationAngle
	{
		[CompilerGenerated]
		get
		{
			return ᜎ;
		}
		[CompilerGenerated]
		set
		{
			ᜎ = value;
		}
	}

	public double TwistAngle
	{
		[CompilerGenerated]
		get
		{
			return ᜏ;
		}
		[CompilerGenerated]
		set
		{
			ᜏ = value;
		}
	}

	public int ViewMode
	{
		[CompilerGenerated]
		get
		{
			return ᜐ;
		}
		[CompilerGenerated]
		set
		{
			ᜐ = value;
		}
	}

	public int CircleZoomPercent
	{
		[CompilerGenerated]
		get
		{
			return ᜑ;
		}
		[CompilerGenerated]
		set
		{
			ᜑ = value;
		}
	}

	public int FastZoomSetting
	{
		[CompilerGenerated]
		get
		{
			return _1712;
		}
		[CompilerGenerated]
		set
		{
			_1712 = value;
		}
	}

	public int UCSICONSetting
	{
		[CompilerGenerated]
		get
		{
			return _1713;
		}
		[CompilerGenerated]
		set
		{
			_1713 = value;
		}
	}

	public int SnapEnabled
	{
		[CompilerGenerated]
		get
		{
			return _1714;
		}
		[CompilerGenerated]
		set
		{
			_1714 = value;
		}
	}

	public int GridEnabled
	{
		[CompilerGenerated]
		get
		{
			return _1715;
		}
		[CompilerGenerated]
		set
		{
			_1715 = value;
		}
	}

	public int SnapStyle
	{
		[CompilerGenerated]
		get
		{
			return _1716;
		}
		[CompilerGenerated]
		set
		{
			_1716 = value;
		}
	}

	public int SnapIsoPair
	{
		[CompilerGenerated]
		get
		{
			return _1717;
		}
		[CompilerGenerated]
		set
		{
			_1717 = value;
		}
	}
}
