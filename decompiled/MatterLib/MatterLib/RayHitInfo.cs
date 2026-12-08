using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace MatterLib;

public class RayHitInfo
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private object ᜀ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜁ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Vector3 ᜂ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private IntersectionType ᜃ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Vector3 ᜄ;

	public object ClosestHitObject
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

	public double DistanceToHit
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

	public Vector3 HitPosition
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

	public IntersectionType HitType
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

	public Vector3 NormalAtHit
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

	public RayHitInfo()
	{
		DistanceToHit = double.MaxValue;
	}

	public RayHitInfo(RayHitInfo copyInfo)
	{
		HitType = copyInfo.HitType;
		ClosestHitObject = copyInfo.ClosestHitObject;
		HitPosition = copyInfo.HitPosition;
		NormalAtHit = copyInfo.NormalAtHit;
		DistanceToHit = copyInfo.DistanceToHit;
	}
}
