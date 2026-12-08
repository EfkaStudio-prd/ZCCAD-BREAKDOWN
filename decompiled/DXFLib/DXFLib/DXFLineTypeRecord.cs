using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace DXFLib;

public class DXFLineTypeRecord : DXFRecord
{
	[Flags]
	public enum ElementFlags
	{
		None = 0,
		AbsoluteRotation = 1,
		IsString = 2,
		IsShape = 4
	}

	public class LineTypeElement
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double ᜀ;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ElementFlags ᜁ;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int? ᜂ;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string ᜃ;

		private List<double> ᜄ = new List<double>();

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double? ᜅ;

		private List<double> ᜆ = new List<double>();

		private List<double> ᜇ = new List<double>();

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string ᜈ;

		public double Length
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

		public ElementFlags Flags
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

		public int? ShapeNumber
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

		public string Shape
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

		public List<double> Scalings => ᜄ;

		public double? Rotation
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

		public List<double> XOffsets => ᜆ;

		public List<double> YOffsets => ᜇ;

		public string Text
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
	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string ᜀ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string ᜁ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int ᜂ;

	private List<LineTypeElement> ᜃ = new List<LineTypeElement>();

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int ᜄ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜅ;

	public string LineTypeName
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

	public string Description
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

	public int AlignmentCode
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

	public List<LineTypeElement> Elements => ᜃ;

	public int ElementCount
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

	public double PatternLength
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
