using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace DXFLib;

public class DXFStyleRecord : DXFRecord
{
	[Flags]
	public enum TextGenerationFlags
	{
		MirrorX = 2,
		MirrorY = 4
	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string ᜀ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜁ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜂ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜃ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private TextGenerationFlags ᜄ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜅ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string ᜆ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string ᜇ;

	public string StyleName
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

	public double FixedHeight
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

	public double WidthFactor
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

	public double ObliqueAngle
	{
		[CompilerGenerated]
		get
		{
			return ᜃ;
		}
		[CompilerGenerated]
		set
		{
			ᜃ = value;
		}
	}

	public TextGenerationFlags GenerationFlags
	{
		[CompilerGenerated]
		get
		{
			return ᜄ;
		}
		[CompilerGenerated]
		set
		{
			ᜄ = value;
		}
	}

	public double LastUsedHeight
	{
		[CompilerGenerated]
		get
		{
			return ᜅ;
		}
		[CompilerGenerated]
		set
		{
			ᜅ = value;
		}
	}

	public string FontFileName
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

	public string BigFontFileName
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
}
