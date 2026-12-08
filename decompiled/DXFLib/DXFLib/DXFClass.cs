using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace DXFLib;

public class DXFClass
{
	[Flags]
	public enum Caps
	{
		NoOperationAllowed = 0,
		Erase = 1,
		Transform = 2,
		ColorChange = 4,
		LayerChange = 8,
		LineTypeChange = 0x10,
		LineTypeScale = 0x20,
		VisibilityChange = 0x40,
		AllOperationExceptCloning = Erase | Transform | ColorChange | LayerChange | LineTypeChange | LineTypeScale | VisibilityChange,
		Cloning = 0x80,
		AllOp = AllOperationExceptCloning | Cloning,
		R13FormatProxy = 0x8000
	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string ᜀ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string ᜁ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string ᜂ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Caps? ᜃ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private bool? ᜄ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private bool? ᜅ;

	public string DXFRecord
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

	public string AppName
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

	public string ClassName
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

	public Caps? ClassProxyCapabilities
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

	public bool? WasProxy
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

	public bool? IsEntity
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
}
