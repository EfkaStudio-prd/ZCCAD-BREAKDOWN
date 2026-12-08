namespace LitCAD.DatabaseServices;

public enum ObjectSnapMode
{
	Undefined = 0,
	End = 1,
	Mid = 2,
	Center = 4,
	Node = 8,
	Quad = 0x10,
	Ins = 0x20,
	Perpendicular = 0x40,
	Tangent = 0x80,
	Near = 0x100
}
