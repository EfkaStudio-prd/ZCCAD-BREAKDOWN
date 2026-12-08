using System;

namespace MatterLib;

[Flags]
public enum IntersectionType
{
	None = 0,
	FrontFace = 1,
	BackFace = 2,
	Both = FrontFace | BackFace
}
