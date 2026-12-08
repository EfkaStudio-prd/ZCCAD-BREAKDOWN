using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace DXFLib;

[_173A("SPLINE")]
public class DXFSpline : DXFEntity
{
	[Flags]
	public enum FlagsEnum
	{
		Closed = 1,
		Periodic = 2,
		Rational = 4,
		Planar = 8,
		Linear = 0x10
	}

	private DXFPoint ᜀ = new DXFPoint();

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private FlagsEnum ᜁ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int ᜂ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int ᜃ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int ᜄ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int ᜅ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜆ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜇ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜈ;

	private DXFPoint ᜉ = new DXFPoint();

	private DXFPoint ᜊ = new DXFPoint();

	private List<double> ᜋ = new List<double>();

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜌ;

	private List<DXFPoint> ᜍ = new List<DXFPoint>();

	private List<DXFPoint> ᜎ = new List<DXFPoint>();

	public DXFPoint Normal => ᜀ;

	public FlagsEnum Flags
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

	public int Degree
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

	public int KnotCount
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

	public int ControlPointCount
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

	public int FitPointCount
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

	public double KnotTolerance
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

	public double ControlPointTolerance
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

	public double FitPointTolerance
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

	public DXFPoint StartTangent => ᜉ;

	public DXFPoint EndTangent => ᜊ;

	public List<double> KnotValues => ᜋ;

	public double Weight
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

	public List<DXFPoint> ControlPoints => ᜍ;

	public List<DXFPoint> FitPoints => ᜎ;

	private DXFPoint LastControlPoint
	{
		get
		{
			switch (0)
			{
			}
			bool flag = default;
			DXFPoint result = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				int num = 0;
				int num2 = 50;
				while (true)
				{
					switch (num2)
					{
					case 50:
						switch (num)
						{
						default:
							num2 = 58;
							continue;
						case 0:
							break;
						}
						goto case 58;
					case 15:
						num2 = 74;
						continue;
					case 74:
						if (flag)
						{
							num2 = 7;
							continue;
						}
						result = ControlPoints[ControlPoints.Count - 1];
						num3 = 2;
						num4 = 6;
						num = 33;
						num2 = 84;
						continue;
					case 86:
						if (0 == 0)
						{
							goto case 15;
						}
						goto case 14;
					case 54:
						num4 = 4;
						num = 20;
						num2 = 2;
						continue;
					case 37:
						num = 9;
						num2 = 55;
						continue;
					case 80:
						if (true)
						{
							num2 = 8;
							continue;
						}
						goto case 0;
					case 43:
						switch (num4)
						{
						case 13:
							num = 12;
							num2 = 17;
							break;
						case 6:
							num = 3;
							num2 = 29;
							break;
						default:
							num2 = 73;
							break;
						case 2:
							num = 17;
							num2 = 31;
							break;
						case 1:
							if (true)
							{
							}
							num = 32;
							num2 = 69;
							break;
						case 3:
							num = 0;
							num2 = 44;
							break;
						case 8:
							num = 4;
							num2 = 87;
							break;
						case 4:
							num = 37;
							num2 = 81;
							break;
						case 11:
							num = 11;
							num2 = 40;
							break;
						case 5:
							num = 28;
							num2 = 60;
							break;
						case 14:
							num = 5;
							num2 = 41;
							break;
						case 7:
							num = 6;
							num2 = 28;
							break;
						case 0:
							num = 29;
							num2 = 57;
							break;
						case 12:
							num = 14;
							num2 = 46;
							break;
						case 10:
							num = 16;
							num2 = 11;
							break;
						case 9:
							num = 23;
							num2 = 89;
							break;
						}
						continue;
					case 2:
					case 10:
					case 11:
					case 17:
					case 18:
					case 20:
					case 24:
					case 28:
					case 29:
					case 30:
					case 31:
					case 33:
					case 34:
					case 35:
					case 36:
					case 39:
					case 40:
					case 41:
					case 44:
					case 46:
					case 48:
					case 52:
					case 55:
					case 57:
					case 60:
					case 62:
					case 63:
					case 65:
					case 69:
					case 72:
					case 75:
					case 76:
					case 78:
					case 81:
					case 82:
					case 84:
					case 87:
					case 88:
					case 89:
						num2 = 61;
						continue;
					case 61:
						num2 = num switch
						{
							9 => 54, 
							7 => 71, 
							36 => 47, 
							21 => 85, 
							38 => 6, 
							6 => 13, 
							11 => 80, 
							3 => 83, 
							33 => 68, 
							26 => 43, 
							17 => 22, 
							25 => 26, 
							34 => 45, 
							37 => 59, 
							13 => 25, 
							32 => 14, 
							22 => 38, 
							5 => 23, 
							1 => 32, 
							19 => 12, 
							29 => 77, 
							28 => 64, 
							20 => 19, 
							2 => 1, 
							35 => 21, 
							10 => 42, 
							30 => 27, 
							31 => 51, 
							12 => 49, 
							15 => 4, 
							14 => 79, 
							16 => 66, 
							8 => 90, 
							0 => 0, 
							24 => 5, 
							27 => 67, 
							18 => 70, 
							4 => 16, 
							23 => 3, 
							_ => 53, 
						};
						continue;
					case 53:
					case 56:
						num4 = 8;
						num = 25;
						num2 = 75;
						continue;
					case 8:
						num = 27;
						num2 = 39;
						continue;
					case 45:
						num4 = 14;
						num = 22;
						num2 = 63;
						continue;
					case 12:
					case 59:
						flag = ControlPoints.Count == 0;
						num4 = 11;
						num = 15;
						num2 = 82;
						continue;
					case 9:
						num = 35;
						num2 = 48;
						continue;
					case 7:
						num = 34;
						num2 = 35;
						continue;
					case 32:
						if (true)
						{
							num2 = 9;
							continue;
						}
						goto case 21;
					case 22:
					case 66:
					case 79:
					case 83:
						num4 = 5;
						num = 18;
						num2 = 18;
						continue;
					case 58:
						num2 = 56;
						continue;
					case 67:
						num4 = 3;
						num = 38;
						num2 = 10;
						continue;
					case 14:
						num2 = 15;
						continue;
					case 64:
						switch (num3)
						{
						case 3:
							num4 = 1;
							num = 10;
							num2 = 62;
							break;
						case 2:
							num4 = 13;
							num = 2;
							num2 = 72;
							break;
						default:
							num2 = 37;
							break;
						case 0:
							num4 = 7;
							num = 31;
							num2 = 20;
							break;
						case 1:
							num4 = 0;
							num = 7;
							num2 = 88;
							break;
						}
						continue;
					case 0:
					case 3:
						num3 = 3;
						num4 = 10;
						num = 24;
						num2 = 33;
						continue;
					case 21:
					case 25:
						num4 = 9;
						num = 36;
						num2 = 24;
						continue;
					case 77:
						result = null;
						num3 = 0;
						num4 = 12;
						num = 21;
						num2 = 34;
						continue;
					case 23:
						num3 = 1;
						num4 = 2;
						num = 8;
						num2 = 65;
						continue;
					case 73:
						num = 30;
						num2 = 76;
						continue;
					case 1:
					case 4:
					case 5:
					case 6:
					case 19:
					case 26:
					case 38:
					case 42:
					case 47:
					case 51:
					case 68:
					case 70:
					case 71:
					case 85:
					case 90:
						num = 26;
						num2 = 78;
						continue;
					case 16:
					case 27:
						num = 19;
						num2 = 52;
						continue;
					case 13:
					case 49:
						return result;
					}
					break;
				}
			}
		}
		set
		{
			ControlPoints.Add(value);
		}
	}

	private DXFPoint LastFitPoint
	{
		get
		{
			switch (0)
			{
			}
			int num3 = default;
			bool flag = default;
			int num4 = default;
			DXFPoint result = default;
			while (true)
			{
				int num = 0;
				int num2 = 16;
				while (true)
				{
					switch (num2)
					{
					case 16:
						switch (num)
						{
						default:
							num2 = 2;
							continue;
						case 0:
							break;
						}
						goto case 2;
					case 26:
					case 88:
						num = 36;
						num2 = 87;
						continue;
					case 43:
						num3 = 6;
						num = 31;
						num2 = 90;
						continue;
					case 75:
						if (true)
						{
							num2 = 61;
							continue;
						}
						goto case 26;
					case 12:
					case 31:
						flag = FitPoints.Count == 0;
						num3 = 9;
						num = 2;
						num2 = 50;
						continue;
					case 68:
					case 77:
						num3 = 8;
						num = 8;
						num2 = 29;
						continue;
					case 9:
						num = 17;
						num2 = 22;
						continue;
					case 8:
					case 14:
					case 18:
					case 20:
					case 28:
					case 30:
					case 32:
					case 35:
					case 36:
					case 37:
					case 44:
					case 48:
					case 62:
					case 70:
					case 78:
						num = 25;
						num2 = 15;
						continue;
					case 33:
					case 34:
					case 57:
					case 89:
						num3 = 3;
						num = 27;
						num2 = 64;
						continue;
					case 42:
						if (1 == 0)
						{
						}
						goto case 1;
					case 84:
						num = 34;
						num2 = 47;
						continue;
					case 61:
						num = 26;
						num2 = 5;
						continue;
					case 1:
						num = 21;
						num2 = 72;
						continue;
					case 63:
						if (true)
						{
							num2 = 54;
							continue;
						}
						goto case 0;
					case 3:
					case 4:
					case 5:
					case 6:
					case 7:
					case 11:
					case 13:
					case 15:
					case 19:
					case 21:
					case 22:
					case 23:
					case 24:
					case 25:
					case 27:
					case 29:
					case 40:
					case 46:
					case 47:
					case 50:
					case 51:
					case 52:
					case 58:
					case 59:
					case 60:
					case 64:
					case 65:
					case 66:
					case 67:
					case 69:
					case 71:
					case 72:
					case 76:
					case 80:
					case 82:
					case 85:
					case 86:
					case 87:
					case 90:
						num2 = 45;
						continue;
					case 45:
						num2 = num switch
						{
							14 => 26, 
							26 => 88, 
							33 => 75, 
							23 => 39, 
							19 => 43, 
							7 => 70, 
							32 => 48, 
							15 => 35, 
							3 => 73, 
							11 => 74, 
							13 => 57, 
							35 => 42, 
							2 => 18, 
							34 => 1, 
							18 => 63, 
							25 => 79, 
							0 => 83, 
							17 => 41, 
							20 => 8, 
							16 => 56, 
							22 => 30, 
							30 => 20, 
							4 => 37, 
							28 => 81, 
							9 => 78, 
							5 => 44, 
							10 => 17, 
							1 => 89, 
							21 => 12, 
							24 => 33, 
							31 => 32, 
							12 => 53, 
							38 => 14, 
							6 => 31, 
							37 => 62, 
							36 => 0, 
							27 => 28, 
							29 => 34, 
							8 => 36, 
							_ => 77, 
						};
						continue;
					case 79:
						switch (num3)
						{
						case 5:
							num = 24;
							num2 = 21;
							break;
						case 4:
							num = 6;
							num2 = 58;
							break;
						case 1:
							num = 13;
							num2 = 25;
							break;
						case 7:
							num = 10;
							num2 = 69;
							break;
						case 12:
							num = 29;
							num2 = 3;
							break;
						case 14:
							num = 0;
							num2 = 80;
							break;
						case 13:
							num = 12;
							num2 = 4;
							break;
						default:
							num2 = 84;
							break;
						case 2:
							num = 11;
							num2 = 65;
							break;
						case 11:
							num = 3;
							num2 = 6;
							break;
						case 0:
							num = 33;
							num2 = 52;
							break;
						case 8:
							num = 35;
							num2 = 19;
							break;
						case 3:
							num = 16;
							num2 = 86;
							break;
						case 6:
							num = 28;
							num2 = 85;
							break;
						case 10:
							num = 1;
							num2 = 51;
							break;
						case 9:
							num = 18;
							num2 = 24;
							break;
						}
						continue;
					case 0:
					case 81:
						num4 = 0;
						num3 = 10;
						num = 20;
						num2 = 11;
						continue;
					case 56:
						switch (num4)
						{
						case 0:
							num3 = 7;
							num = 7;
							num2 = 7;
							break;
						case 3:
							num3 = 13;
							num = 15;
							num2 = 27;
							break;
						case 2:
							num3 = 11;
							num = 32;
							num2 = 23;
							break;
						default:
							num2 = 9;
							break;
						case 1:
							num3 = 2;
							num = 4;
							num2 = 71;
							break;
						}
						continue;
					case 10:
						num = 23;
						num2 = 13;
						continue;
					case 39:
						num2 = 38;
						continue;
					case 38:
						num2 = 55;
						continue;
					case 17:
						if (!flag)
						{
							result = FitPoints[FitPoints.Count - 1];
							num4 = 2;
							num3 = 12;
							num = 37;
							num2 = 67;
						}
						else
						{
							num2 = 10;
						}
						continue;
					case 2:
						num2 = 68;
						continue;
					case 83:
						num4 = 1;
						num3 = 1;
						num = 30;
						num2 = 59;
						continue;
					case 74:
						result = null;
						num4 = 3;
						num3 = 5;
						num = 22;
						num2 = 76;
						continue;
					case 41:
						num3 = 4;
						num = 5;
						num2 = 60;
						continue;
					case 49:
						if (false)
						{
							goto case 39;
						}
						goto case 38;
					case 55:
						num3 = 14;
						num = 38;
						num2 = 66;
						continue;
					case 54:
						num = 19;
						num2 = 46;
						continue;
					case 53:
					case 73:
						return result;
					}
					break;
				}
			}
		}
		set
		{
			FitPoints.Add(value);
		}
	}

	public override void ParseGroupCode(int groupcode, string value)
	{
		switch (0)
		{
		}
		int num7 = default;
		int num3 = default;
		int num4 = default;
		double? num6 = default;
		bool flag3 = default;
		bool flag6 = default;
		bool flag5 = default;
		bool flag4 = default;
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			int num = 0;
			int num2 = 232;
			while (true)
			{
				int num5;
				int num10;
				int num12;
				int num9;
				int num11;
				int num8;
				switch (num2)
				{
				case 232:
					switch (num)
					{
					default:
						num2 = 10;
						continue;
					case 0:
						break;
					}
					goto case 10;
				case 492:
					return;
				case 80:
					if (num7 != 230)
					{
						num2 = 245;
						continue;
					}
					Normal.Z = double.Parse(value);
					num3 = 55;
					num4 = 181;
					num = 326;
					num2 = 546;
					continue;
				case 734:
					num5 = 1;
					goto IL_11ec;
				case 889:
					return;
				case 388:
					if (true)
					{
						num2 = 380;
						continue;
					}
					goto case 89;
				case 619:
					num6 = LastFitPoint.Y;
					num3 = 84;
					num4 = 177;
					num = 155;
					num2 = 3;
					continue;
				case 219:
					if (num7 != 210)
					{
						num2 = 297;
						continue;
					}
					Normal.X = double.Parse(value);
					num3 = 54;
					num4 = 109;
					num = 219;
					num2 = 785;
					continue;
				case 302:
					num3 = 17;
					num4 = 79;
					num = 298;
					num2 = 435;
					continue;
				case 655:
					num = 330;
					num2 = 632;
					continue;
				case 826:
					num4 = 68;
					num = 95;
					num2 = 615;
					continue;
				case 774:
					if (num7 <= 74)
					{
						num2 = 431;
						continue;
					}
					num3 = 37;
					num4 = 84;
					num = 400;
					num2 = 505;
					continue;
				case 167:
					num10 = 1;
					goto IL_21b1;
				case 709:
					if (flag3)
					{
						num2 = 382;
						continue;
					}
					goto case 82;
				case 256:
					num3 = 41;
					num4 = 168;
					num = 262;
					num2 = 230;
					continue;
				case 228:
					num3 = 45;
					num4 = 174;
					num = 186;
					num2 = 775;
					continue;
				case 92:
					return;
				case 509:
					return;
				case 314:
					num3 = 38;
					num4 = 179;
					num = 40;
					num2 = 378;
					continue;
				case 431:
					num = 258;
					num2 = 440;
					continue;
				case 253:
				case 527:
					num3 = 0;
					num4 = 22;
					num = 307;
					num2 = 134;
					continue;
				case 382:
					num = 320;
					num2 = 36;
					continue;
				case 304:
					num3 = 80;
					num4 = 56;
					num = 364;
					num2 = 271;
					continue;
				case 783:
					num3 = 26;
					num4 = 105;
					num = 159;
					num2 = 12;
					continue;
				case 227:
					num = 160;
					num2 = 426;
					continue;
				case 93:
					switch (num3)
					{
					case 20:
						num4 = 36;
						num = 185;
						num2 = 439;
						break;
					case 62:
						num4 = 144;
						num = 332;
						num2 = 566;
						break;
					case 53:
						num4 = 25;
						num = 323;
						num2 = 817;
						break;
					case 39:
						num4 = 58;
						num = 31;
						num2 = 758;
						break;
					case 32:
						num4 = 160;
						num = 11;
						num2 = 490;
						break;
					case 14:
						num4 = 38;
						num = 424;
						num2 = 863;
						break;
					case 35:
						num4 = 17;
						num = 42;
						num2 = 847;
						break;
					case 31:
						num4 = 102;
						num = 207;
						num2 = 215;
						break;
					case 71:
						num4 = 69;
						num = 334;
						num2 = 279;
						break;
					case 50:
						num4 = 60;
						num = 43;
						num2 = 577;
						break;
					case 6:
						num4 = 28;
						num = 222;
						num2 = 140;
						break;
					default:
						num2 = 327;
						break;
					case 1:
						num4 = 0;
						num = 363;
						num2 = 467;
						break;
					case 76:
						num4 = 114;
						num = 413;
						num2 = 873;
						break;
					case 5:
						num4 = 67;
						num = 175;
						num2 = 586;
						break;
					case 84:
						num4 = 187;
						num = 21;
						num2 = 706;
						break;
					case 41:
						num4 = 76;
						num = 250;
						num2 = 622;
						break;
					case 16:
						num4 = 135;
						num = 115;
						num2 = 685;
						break;
					case 61:
						num4 = 26;
						num = 142;
						num2 = 25;
						break;
					case 83:
						num4 = 166;
						num = 53;
						num2 = 772;
						break;
					case 67:
						num4 = 48;
						num = 224;
						num2 = 419;
						break;
					case 57:
						num4 = 49;
						num = 98;
						num2 = 597;
						break;
					case 59:
						num4 = 12;
						num = 429;
						num2 = 860;
						break;
					case 79:
						num4 = 10;
						num = 161;
						num2 = 584;
						break;
					case 3:
						num4 = 90;
						num = 198;
						num2 = 832;
						break;
					case 73:
						num4 = 130;
						num = 188;
						num2 = 552;
						break;
					case 28:
						num4 = 161;
						num = 352;
						num2 = 37;
						break;
					case 63:
						num4 = 133;
						num = 171;
						num2 = 118;
						break;
					case 80:
						num4 = 123;
						num = 191;
						num2 = 423;
						break;
					case 17:
						num4 = 91;
						num = 356;
						num2 = 90;
						break;
					case 44:
						num4 = 78;
						num = 226;
						num2 = 557;
						break;
					case 47:
						num4 = 16;
						num = 147;
						num2 = 608;
						break;
					case 55:
						num4 = 128;
						num = 37;
						num2 = 555;
						break;
					case 13:
						num4 = 184;
						num = 182;
						num2 = 579;
						break;
					case 82:
						num4 = 51;
						num = 379;
						num2 = 119;
						break;
					case 21:
						num4 = 82;
						num = 12;
						num2 = 543;
						break;
					case 30:
						num4 = 35;
						num = 211;
						num2 = 704;
						break;
					case 52:
						num4 = 18;
						num = 127;
						num2 = 281;
						break;
					case 4:
						num4 = 137;
						num = 421;
						num2 = 665;
						break;
					case 8:
						num4 = 86;
						num = 120;
						num2 = 637;
						break;
					case 15:
						num4 = 138;
						num = 19;
						num2 = 166;
						break;
					case 18:
						num4 = 59;
						num = 408;
						num2 = 511;
						break;
					case 65:
						num4 = 100;
						num = 20;
						num2 = 457;
						break;
					case 46:
						num4 = 27;
						num = 233;
						num2 = 317;
						break;
					case 38:
						num4 = 162;
						num = 57;
						num2 = 418;
						break;
					case 2:
						num4 = 13;
						num = 260;
						num2 = 883;
						break;
					case 10:
						num4 = 72;
						num = 169;
						num2 = 556;
						break;
					case 70:
						num4 = 9;
						num = 68;
						num2 = 867;
						break;
					case 26:
						num4 = 146;
						num = 85;
						num2 = 560;
						break;
					case 85:
						num4 = 163;
						num = 360;
						num2 = 115;
						break;
					case 75:
						num4 = 176;
						num = 180;
						num2 = 6;
						break;
					case 34:
						num4 = 32;
						num = 192;
						num2 = 234;
						break;
					case 7:
						num4 = 157;
						num = 80;
						num2 = 352;
						break;
					case 43:
						num4 = 127;
						num = 52;
						num2 = 539;
						break;
					case 54:
						num4 = 167;
						num = 129;
						num2 = 569;
						break;
					case 33:
						num4 = 110;
						num = 223;
						num2 = 275;
						break;
					case 19:
						num4 = 198;
						num = 190;
						num2 = 554;
						break;
					case 68:
						num4 = 101;
						num = 49;
						num2 = 164;
						break;
					case 49:
						num4 = 6;
						num = 136;
						num2 = 628;
						break;
					case 42:
						num4 = 47;
						num = 276;
						num2 = 168;
						break;
					case 66:
						num4 = 97;
						num = 17;
						num2 = 57;
						break;
					case 78:
						num4 = 29;
						num = 286;
						num2 = 139;
						break;
					case 9:
						num4 = 96;
						num = 89;
						num2 = 798;
						break;
					case 36:
						num4 = 40;
						num = 409;
						num2 = 18;
						break;
					case 27:
						num4 = 196;
						num = 59;
						num2 = 315;
						break;
					case 23:
						num4 = 121;
						num = 431;
						num2 = 121;
						break;
					case 40:
						num4 = 80;
						num = 208;
						num2 = 448;
						break;
					case 74:
						num4 = 75;
						num = 228;
						num2 = 428;
						break;
					case 12:
						num4 = 115;
						num = 102;
						num2 = 806;
						break;
					case 56:
						num4 = 140;
						num = 123;
						num2 = 550;
						break;
					case 22:
						num4 = 183;
						num = 290;
						num2 = 116;
						break;
					case 64:
						num4 = 65;
						num = 23;
						num2 = 814;
						break;
					case 81:
						num4 = 2;
						num = 382;
						num2 = 32;
						break;
					case 29:
						num4 = 43;
						num = 373;
						num2 = 333;
						break;
					case 51:
						num4 = 178;
						num = 242;
						num2 = 535;
						break;
					case 86:
						num4 = 171;
						num = 28;
						num2 = 624;
						break;
					case 37:
						num4 = 155;
						num = 344;
						num2 = 126;
						break;
					case 48:
						num4 = 173;
						num = 84;
						num2 = 562;
						break;
					case 72:
						num4 = 164;
						num = 388;
						num2 = 136;
						break;
					case 77:
						num4 = 197;
						num = 210;
						num2 = 486;
						break;
					case 45:
						num4 = 37;
						num = 111;
						num2 = 890;
						break;
					case 11:
						num4 = 77;
						num = 158;
						num2 = 617;
						break;
					case 58:
						num4 = 190;
						num = 272;
						num2 = 802;
						break;
					case 24:
						num4 = 23;
						num = 359;
						num2 = 538;
						break;
					case 25:
						num4 = 95;
						num = 257;
						num2 = 45;
						break;
					case 69:
						num4 = 92;
						num = 316;
						num2 = 831;
						break;
					case 0:
						num4 = 89;
						num = 92;
						num2 = 320;
						break;
					case 60:
						num4 = 39;
						num = 303;
						num2 = 257;
						break;
					}
					continue;
				case 754:
					num = 204;
					num2 = 799;
					continue;
				case 416:
					num = 399;
					num2 = 837;
					continue;
				case 218:
					LastFitPoint = new DXFPoint();
					num3 = 65;
					num4 = 106;
					num = 321;
					num2 = 220;
					continue;
				case 427:
					if (LastFitPoint != null)
					{
						num2 = 357;
						continue;
					}
					num3 = 86;
					num4 = 116;
					num = 252;
					num2 = 694;
					continue;
				case 594:
					num3 = 27;
					num4 = 139;
					num = 318;
					num2 = 756;
					continue;
				case 245:
					num = 213;
					num2 = 240;
					continue;
				case 442:
					num3 = 9;
					num4 = 118;
					num = 237;
					num2 = 222;
					continue;
				case 297:
					num = 282;
					num2 = 306;
					continue;
				case 733:
					if (LastControlPoint != null)
					{
						num2 = 294;
						continue;
					}
					num3 = 10;
					num4 = 11;
					num = 243;
					num2 = 652;
					continue;
				case 79:
					num3 = 76;
					num4 = 175;
					num = 240;
					num2 = 338;
					continue;
				case 415:
					num3 = 7;
					num4 = 87;
					num = 377;
					num2 = 633;
					continue;
				case 702:
					LastControlPoint = new DXFPoint();
					num3 = 47;
					num4 = 195;
					num = 313;
					num2 = 771;
					continue;
				case 339:
					return;
				case 518:
					num = 353;
					num2 = 98;
					continue;
				case 294:
					num = 128;
					num2 = 503;
					continue;
				case 764:
					num3 = 75;
					num4 = 134;
					num = 301;
					num2 = 190;
					continue;
				case 530:
					num12 = (num6.HasValue ? 1 : 0);
					goto IL_2c66;
				case 676:
					num3 = 1;
					num4 = 151;
					num = 35;
					num2 = 235;
					continue;
				case 207:
					num4 = 98;
					num = 132;
					num2 = 446;
					continue;
				case 358:
					num4 = 120;
					num = 308;
					num2 = 384;
					continue;
				case 513:
					LastControlPoint.Y = double.Parse(value);
					num3 = 0;
					num4 = 24;
					num = 397;
					num2 = 370;
					continue;
				case 179:
					num4 = 182;
					num = 184;
					num2 = 250;
					continue;
				case 432:
					LastFitPoint = new DXFPoint();
					num3 = 82;
					num4 = 52;
					num = 244;
					num2 = 363;
					continue;
				case 663:
					num3 = 6;
					num4 = 193;
					num = 317;
					num2 = 46;
					continue;
				case 374:
					num4 = 186;
					num = 390;
					num2 = 165;
					continue;
				case 383:
					return;
				case 104:
					return;
				case 360:
					num3 = 43;
					num4 = 149;
					num = 209;
					num2 = 328;
					continue;
				case 701:
					num = 238;
					num2 = 678;
					continue;
				case 447:
				case 450:
					num4 = 124;
					num = 221;
					num2 = 355;
					continue;
				case 244:
					num6 = LastControlPoint.Z;
					num3 = 36;
					num4 = 31;
					num = 203;
					num2 = 669;
					continue;
				case 573:
					num3 = 14;
					num4 = 30;
					num = 3;
					num2 = 571;
					continue;
				case 137:
					if (flag6)
					{
						num2 = 684;
						continue;
					}
					goto case 833;
				case 88:
					num4 = 180;
					num = 249;
					num2 = 487;
					continue;
				case 692:
					return;
				case 389:
					num3 = 79;
					num4 = 15;
					num = 241;
					num2 = 272;
					continue;
				case 356:
					num4 = 200;
					num = 381;
					num2 = 529;
					continue;
				case 587:
					num4 = 159;
					num = 170;
					num2 = 27;
					continue;
				case 476:
					return;
				case 65:
					switch (num7)
					{
					case 20:
						num3 = 39;
						num4 = 33;
						num = 333;
						num2 = 795;
						break;
					default:
						num2 = 655;
						break;
					case 11:
						num3 = 42;
						num4 = 158;
						num = 173;
						num2 = 212;
						break;
					case 10:
						num3 = 67;
						num4 = 45;
						num = 278;
						num2 = 430;
						break;
					case 22:
						StartTangent.Y = double.Parse(value);
						num3 = 60;
						num4 = 129;
						num = 370;
						num2 = 672;
						break;
					case 12:
						StartTangent.X = double.Parse(value);
						num3 = 5;
						num4 = 126;
						num = 283;
						num2 = 696;
						break;
					case 23:
						EndTangent.Y = double.Parse(value);
						num3 = 3;
						num4 = 57;
						num = 109;
						num2 = 26;
						break;
					case 13:
						EndTangent.X = double.Parse(value);
						num3 = 77;
						num4 = 185;
						num = 407;
						num2 = 264;
						break;
					case 21:
						num3 = 62;
						num4 = 41;
						num = 18;
						num2 = 870;
						break;
					case 14:
					case 15:
					case 16:
					case 17:
					case 18:
					case 19:
						return;
					}
					continue;
				case 350:
					num9 = (num6.HasValue ? 1 : 0);
					goto IL_45bb;
				case 654:
					num4 = 142;
					num = 50;
					num2 = 784;
					continue;
				case 406:
					num4 = 53;
					num = 310;
					num2 = 192;
					continue;
				case 236:
					switch (num7)
					{
					case 30:
						num3 = 13;
						num4 = 141;
						num = 293;
						num2 = 667;
						break;
					case 33:
						EndTangent.Z = double.Parse(value);
						num4 = 108;
						num = 389;
						num2 = 41;
						break;
					case 32:
						StartTangent.Z = double.Parse(value);
						num3 = 40;
						num4 = 74;
						num = 0;
						num2 = 853;
						break;
					case 43:
						ControlPointTolerance = double.Parse(value);
						num3 = 64;
						num4 = 55;
						num = 411;
						num2 = 514;
						break;
					default:
						num2 = 780;
						break;
					case 44:
						FitPointTolerance = double.Parse(value);
						num3 = 25;
						num4 = 62;
						num = 15;
						num2 = 196;
						break;
					case 40:
						KnotValues.Add(double.Parse(value));
						num3 = 53;
						num4 = 94;
						num = 319;
						num2 = 592;
						break;
					case 42:
						KnotTolerance = double.Parse(value);
						num3 = 8;
						num4 = 21;
						num = 141;
						num2 = 687;
						break;
					case 41:
						Weight = double.Parse(value);
						num3 = 63;
						num4 = 117;
						num = 150;
						num2 = 865;
						break;
					case 31:
						num3 = 56;
						num4 = 63;
						num = 212;
						num2 = 411;
						break;
					case 34:
					case 35:
					case 36:
					case 37:
					case 38:
					case 39:
						return;
					}
					continue;
				case 170:
					num3 = 78;
					num4 = 119;
					num = 55;
					num2 = 330;
					continue;
				case 102:
					num4 = 132;
					num = 104;
					num2 = 574;
					continue;
				case 5:
					LastFitPoint.Z = double.Parse(value);
					num3 = 2;
					num4 = 54;
					num = 284;
					num2 = 241;
					continue;
				case 703:
					num11 = (num6.HasValue ? 1 : 0);
					goto IL_3e0e;
				case 94:
					num8 = (num6.HasValue ? 1 : 0);
					goto IL_4f89;
				case 821:
					return;
				case 185:
					return;
				case 89:
				case 380:
					num = 194;
					num2 = 534;
					continue;
				case 808:
					if (flag5)
					{
						num2 = 56;
						continue;
					}
					goto case 611;
				case 180:
					LastFitPoint = new DXFPoint();
					num3 = 61;
					num4 = 170;
					num = 422;
					num2 = 736;
					continue;
				case 14:
				case 39:
				case 43:
				case 47:
				case 48:
				case 58:
				case 64:
				case 77:
				case 87:
				case 95:
				case 125:
				case 133:
				case 160:
				case 171:
				case 198:
				case 205:
				case 217:
				case 249:
				case 254:
				case 255:
				case 262:
				case 267:
				case 270:
				case 282:
				case 284:
				case 287:
				case 298:
				case 305:
				case 334:
				case 364:
				case 366:
				case 369:
				case 372:
				case 376:
				case 381:
				case 385:
				case 386:
				case 396:
				case 403:
				case 409:
				case 424:
				case 429:
				case 443:
				case 484:
				case 494:
				case 497:
				case 517:
				case 524:
				case 548:
				case 572:
				case 588:
				case 602:
				case 603:
				case 616:
				case 623:
				case 627:
				case 629:
				case 641:
				case 656:
				case 658:
				case 661:
				case 662:
				case 712:
				case 717:
				case 720:
				case 722:
				case 725:
				case 745:
				case 746:
				case 762:
				case 770:
				case 782:
				case 789:
				case 794:
				case 824:
				case 828:
				case 838:
				case 841:
				case 846:
				case 855:
				case 859:
				case 864:
				case 869:
				case 879:
				case 880:
				case 885:
				case 895:
					num4 = 150;
					num = 100;
					num2 = 468;
					continue;
				case 10:
					num2 = 689;
					continue;
				case 805:
					num = 93;
					num2 = 823;
					continue;
				case 156:
					return;
				case 611:
					LastFitPoint.Y = double.Parse(value);
					num3 = 24;
					num4 = 165;
					num = 148;
					num2 = 451;
					continue;
				case 657:
					num = 386;
					num2 = 825;
					continue;
				case 318:
					return;
				case 127:
					if (LastControlPoint != null)
					{
						num2 = 657;
						continue;
					}
					num3 = 16;
					num4 = 107;
					num = 187;
					num2 = 631;
					continue;
				case 321:
					num = 107;
					num2 = 296;
					continue;
				case 604:
					num = 311;
					num2 = 576;
					continue;
				case 186:
					num3 = 73;
					num4 = 50;
					num = 86;
					num2 = 748;
					continue;
				case 81:
					if (LastFitPoint != null)
					{
						num2 = 732;
						continue;
					}
					num3 = 20;
					num4 = 99;
					num = 368;
					num2 = 645;
					continue;
				case 278:
					return;
				case 463:
					num4 = 85;
					num = 416;
					num2 = 777;
					continue;
				case 76:
					num3 = 22;
					num4 = 103;
					num = 113;
					num2 = 410;
					continue;
				case 688:
					return;
				case 636:
					num3 = 81;
					num4 = 44;
					num = 375;
					num2 = 425;
					continue;
				case 348:
					num4 = 46;
					num = 64;
					num2 = 510;
					continue;
				case 200:
					num6 = LastControlPoint.X;
					num3 = 34;
					num4 = 73;
					num = 329;
					num2 = 33;
					continue;
				case 420:
					num4 = 7;
					num = 149;
					num2 = 506;
					continue;
				case 401:
					num6 = LastControlPoint.Y;
					num3 = 71;
					num4 = 192;
					num = 151;
					num2 = 848;
					continue;
				case 53:
					return;
				case 679:
					switch (num3)
					{
					case 0:
						break;
					default:
						num2 = 416;
						continue;
					}
					goto case 356;
				case 128:
					if (num7 == 220)
					{
						Normal.Y = double.Parse(value);
						num3 = 33;
						num4 = 111;
						num = 309;
						num2 = 66;
					}
					else
					{
						num2 = 851;
					}
					continue;
				case 38:
					LastControlPoint = new DXFPoint();
					num3 = 74;
					num4 = 145;
					num = 288;
					num2 = 610;
					continue;
				case 630:
					num3 = 30;
					num4 = 125;
					num = 351;
					num2 = 336;
					continue;
				case 349:
					num10 = (num6.HasValue ? 1 : 0);
					goto IL_21b1;
				case 547:
					num12 = 1;
					goto IL_2c66;
				case 56:
					num = 206;
					num2 = 68;
					continue;
				case 28:
				case 689:
					num4 = 0;
					num = 256;
					num2 = 331;
					continue;
				case 231:
					num3 = 48;
					num4 = 19;
					num = 426;
					num2 = 229;
					continue;
				case 326:
					num6 = LastFitPoint.Z;
					num3 = 85;
					num4 = 3;
					num = 357;
					num2 = 252;
					continue;
				case 300:
					return;
				case 797:
					num3 = 31;
					num4 = 136;
					num = 378;
					num2 = 117;
					continue;
				case 172:
					return;
				case 100:
					return;
				case 851:
					num = 402;
					num2 = 29;
					continue;
				case 82:
					LastControlPoint.X = double.Parse(value);
					num3 = 12;
					num4 = 14;
					num = 133;
					num2 = 273;
					continue;
				case 63:
					num11 = 1;
					goto IL_3e0e;
				case 159:
					return;
				case 470:
					if (true)
					{
						num2 = 754;
						continue;
					}
					goto case 447;
				case 796:
					if (LastFitPoint != null)
					{
						num2 = 227;
						continue;
					}
					num3 = 58;
					num4 = 153;
					num = 2;
					num2 = 674;
					continue;
				case 766:
					LastFitPoint.X = double.Parse(value);
					num3 = 19;
					num4 = 148;
					num = 24;
					num2 = 191;
					continue;
				case 402:
					if (flag4)
					{
						num2 = 568;
						continue;
					}
					goto case 766;
				case 11:
					num9 = 1;
					goto IL_45bb;
				case 753:
					num3 = 44;
					num4 = 1;
					num = 22;
					num2 = 183;
					continue;
				case 732:
					num = 27;
					num2 = 16;
					continue;
				case 649:
					num6 = LastFitPoint.X;
					num3 = 50;
					num4 = 156;
					num = 300;
					num2 = 243;
					continue;
				case 289:
					num3 = 28;
					num4 = 199;
					num = 76;
					num2 = 414;
					continue;
				case 568:
					num = 121;
					num2 = 769;
					continue;
				case 625:
					num3 = 18;
					num4 = 122;
					num = 74;
					num2 = 96;
					continue;
				case 261:
					num8 = 1;
					goto IL_4f89;
				case 852:
					num4 = 143;
					num = 79;
					num2 = 485;
					continue;
				case 681:
					if (flag2)
					{
						num2 = 621;
						continue;
					}
					goto case 5;
				case 488:
					return;
				case 412:
					return;
				case 407:
					return;
				case 621:
					num = 138;
					num2 = 213;
					continue;
				case 395:
					num4 = 112;
					num = 33;
					num2 = 307;
					continue;
				case 405:
					if (LastControlPoint != null)
					{
						num2 = 805;
						continue;
					}
					num3 = 72;
					num4 = 194;
					num = 385;
					num2 = 195;
					continue;
				case 496:
					return;
				case 833:
					LastControlPoint.Z = double.Parse(value);
					num3 = 49;
					num4 = 147;
					num = 112;
					num2 = 322;
					continue;
				case 708:
					num4 = 61;
					num = 145;
					num2 = 585;
					continue;
				case 601:
					if (flag)
					{
						num2 = 421;
						continue;
					}
					goto case 513;
				case 591:
					num4 = 5;
					num = 239;
					num2 = 379;
					continue;
				case 422:
					LastControlPoint = new DXFPoint();
					num3 = 68;
					num = 60;
					num2 = 887;
					continue;
				case 111:
					num4 = 113;
					num = 94;
					num2 = 319;
					continue;
				case 684:
					num = 82;
					num2 = 697;
					continue;
				case 482:
					num4 = 66;
					num = 90;
					num2 = 643;
					continue;
				case 773:
					num4 = 34;
					num = 232;
					num2 = 713;
					continue;
				case 545:
					switch (num4)
					{
					case 0:
						break;
					default:
						num2 = 147;
						continue;
					}
					goto case 321;
				case 778:
					if (1 == 0)
					{
					}
					goto case 2;
				case 0:
					return;
				case 375:
					num3 = 70;
					num4 = 42;
					num = 99;
					num2 = 106;
					continue;
				case 208:
					return;
				case 2:
				case 4:
				case 9:
				case 20:
				case 23:
				case 31:
				case 35:
				case 40:
				case 42:
				case 49:
				case 50:
				case 52:
				case 54:
				case 69:
				case 71:
				case 72:
				case 73:
				case 75:
				case 78:
				case 83:
				case 101:
				case 105:
				case 109:
				case 112:
				case 114:
				case 122:
				case 123:
				case 130:
				case 132:
				case 142:
				case 144:
				case 145:
				case 148:
				case 151:
				case 153:
				case 155:
				case 157:
				case 163:
				case 174:
				case 176:
				case 188:
				case 189:
				case 193:
				case 194:
				case 197:
				case 201:
				case 203:
				case 206:
				case 214:
				case 221:
				case 225:
				case 226:
				case 238:
				case 242:
				case 247:
				case 248:
				case 259:
				case 260:
				case 265:
				case 268:
				case 269:
				case 274:
				case 277:
				case 283:
				case 285:
				case 288:
				case 290:
				case 291:
				case 293:
				case 311:
				case 316:
				case 324:
				case 325:
				case 329:
				case 332:
				case 335:
				case 341:
				case 342:
				case 344:
				case 345:
				case 353:
				case 359:
				case 361:
				case 367:
				case 373:
				case 377:
				case 387:
				case 390:
				case 392:
				case 393:
				case 394:
				case 399:
				case 404:
				case 417:
				case 433:
				case 434:
				case 437:
				case 445:
				case 452:
				case 455:
				case 458:
				case 460:
				case 465:
				case 466:
				case 469:
				case 472:
				case 475:
				case 480:
				case 489:
				case 498:
				case 501:
				case 502:
				case 504:
				case 507:
				case 508:
				case 515:
				case 516:
				case 523:
				case 531:
				case 533:
				case 536:
				case 537:
				case 540:
				case 544:
				case 549:
				case 551:
				case 559:
				case 563:
				case 567:
				case 570:
				case 578:
				case 589:
				case 590:
				case 600:
				case 606:
				case 607:
				case 612:
				case 613:
				case 614:
				case 620:
				case 635:
				case 639:
				case 644:
				case 647:
				case 648:
				case 664:
				case 671:
				case 675:
				case 683:
				case 695:
				case 698:
				case 699:
				case 711:
				case 714:
				case 715:
				case 716:
				case 718:
				case 719:
				case 721:
				case 726:
				case 727:
				case 737:
				case 738:
				case 740:
				case 741:
				case 743:
				case 744:
				case 747:
				case 750:
				case 751:
				case 752:
				case 760:
				case 763:
				case 768:
				case 779:
				case 790:
				case 791:
				case 801:
				case 803:
				case 804:
				case 809:
				case 812:
				case 813:
				case 815:
				case 816:
				case 827:
				case 836:
				case 839:
				case 840:
				case 842:
				case 844:
				case 849:
				case 854:
				case 857:
				case 875:
				case 877:
				case 884:
				case 886:
				case 891:
				case 893:
					num = 387;
					num2 = 143;
					continue;
				case 7:
				case 878:
					base.ParseGroupCode(groupcode, value);
					num7 = groupcode;
					num3 = 29;
					num4 = 20;
					num = 78;
					num2 = 651;
					continue;
				case 872:
					if (0 == 0)
					{
						goto case 636;
					}
					goto case 175;
				case 263:
					num3 = 4;
					num4 = 154;
					num = 285;
					num2 = 473;
					continue;
				case 357:
					num = 369;
					num2 = 793;
					continue;
				case 1:
				case 3:
				case 6:
				case 8:
				case 12:
				case 13:
				case 15:
				case 16:
				case 17:
				case 18:
				case 19:
				case 21:
				case 22:
				case 24:
				case 25:
				case 26:
				case 27:
				case 29:
				case 30:
				case 32:
				case 33:
				case 34:
				case 36:
				case 37:
				case 41:
				case 44:
				case 45:
				case 46:
				case 51:
				case 55:
				case 57:
				case 59:
				case 60:
				case 62:
				case 66:
				case 67:
				case 68:
				case 74:
				case 84:
				case 85:
				case 86:
				case 90:
				case 91:
				case 96:
				case 98:
				case 99:
				case 103:
				case 106:
				case 107:
				case 108:
				case 110:
				case 113:
				case 115:
				case 116:
				case 117:
				case 118:
				case 119:
				case 120:
				case 121:
				case 124:
				case 126:
				case 129:
				case 134:
				case 135:
				case 136:
				case 138:
				case 139:
				case 140:
				case 141:
				case 143:
				case 146:
				case 149:
				case 150:
				case 152:
				case 154:
				case 158:
				case 161:
				case 162:
				case 164:
				case 165:
				case 166:
				case 168:
				case 169:
				case 173:
				case 177:
				case 178:
				case 181:
				case 182:
				case 183:
				case 184:
				case 187:
				case 190:
				case 191:
				case 192:
				case 195:
				case 196:
				case 199:
				case 202:
				case 204:
				case 209:
				case 210:
				case 211:
				case 212:
				case 213:
				case 215:
				case 216:
				case 220:
				case 222:
				case 223:
				case 224:
				case 229:
				case 230:
				case 233:
				case 234:
				case 235:
				case 237:
				case 239:
				case 240:
				case 241:
				case 243:
				case 246:
				case 250:
				case 251:
				case 252:
				case 257:
				case 258:
				case 264:
				case 266:
				case 271:
				case 272:
				case 273:
				case 275:
				case 276:
				case 279:
				case 280:
				case 281:
				case 286:
				case 292:
				case 295:
				case 296:
				case 299:
				case 301:
				case 303:
				case 306:
				case 307:
				case 308:
				case 309:
				case 310:
				case 312:
				case 313:
				case 315:
				case 317:
				case 319:
				case 320:
				case 322:
				case 323:
				case 328:
				case 330:
				case 331:
				case 333:
				case 336:
				case 337:
				case 338:
				case 340:
				case 343:
				case 346:
				case 347:
				case 351:
				case 352:
				case 354:
				case 355:
				case 362:
				case 363:
				case 365:
				case 368:
				case 370:
				case 371:
				case 378:
				case 379:
				case 384:
				case 391:
				case 397:
				case 398:
				case 408:
				case 410:
				case 411:
				case 413:
				case 414:
				case 418:
				case 419:
				case 423:
				case 425:
				case 426:
				case 428:
				case 430:
				case 435:
				case 436:
				case 438:
				case 439:
				case 440:
				case 441:
				case 444:
				case 446:
				case 448:
				case 449:
				case 451:
				case 453:
				case 454:
				case 456:
				case 457:
				case 459:
				case 461:
				case 462:
				case 464:
				case 467:
				case 468:
				case 471:
				case 473:
				case 474:
				case 477:
				case 478:
				case 479:
				case 481:
				case 483:
				case 485:
				case 486:
				case 487:
				case 490:
				case 493:
				case 495:
				case 499:
				case 500:
				case 503:
				case 505:
				case 506:
				case 510:
				case 511:
				case 512:
				case 514:
				case 520:
				case 521:
				case 522:
				case 525:
				case 526:
				case 528:
				case 529:
				case 532:
				case 534:
				case 535:
				case 538:
				case 539:
				case 541:
				case 542:
				case 543:
				case 546:
				case 550:
				case 552:
				case 554:
				case 555:
				case 556:
				case 557:
				case 558:
				case 560:
				case 561:
				case 562:
				case 564:
				case 565:
				case 566:
				case 569:
				case 571:
				case 574:
				case 575:
				case 576:
				case 577:
				case 579:
				case 580:
				case 581:
				case 582:
				case 583:
				case 584:
				case 585:
				case 586:
				case 592:
				case 593:
				case 595:
				case 596:
				case 597:
				case 598:
				case 599:
				case 605:
				case 608:
				case 609:
				case 610:
				case 615:
				case 617:
				case 618:
				case 622:
				case 624:
				case 626:
				case 628:
				case 631:
				case 632:
				case 633:
				case 634:
				case 637:
				case 638:
				case 640:
				case 642:
				case 643:
				case 645:
				case 646:
				case 650:
				case 651:
				case 652:
				case 653:
				case 659:
				case 660:
				case 665:
				case 666:
				case 667:
				case 668:
				case 669:
				case 670:
				case 672:
				case 673:
				case 674:
				case 677:
				case 678:
				case 680:
				case 685:
				case 686:
				case 687:
				case 690:
				case 691:
				case 693:
				case 694:
				case 696:
				case 697:
				case 700:
				case 704:
				case 705:
				case 706:
				case 707:
				case 710:
				case 713:
				case 723:
				case 724:
				case 728:
				case 729:
				case 730:
				case 731:
				case 735:
				case 736:
				case 739:
				case 742:
				case 748:
				case 749:
				case 755:
				case 756:
				case 757:
				case 758:
				case 759:
				case 761:
				case 765:
				case 767:
				case 769:
				case 771:
				case 772:
				case 775:
				case 776:
				case 777:
				case 781:
				case 784:
				case 785:
				case 786:
				case 787:
				case 788:
				case 792:
				case 793:
				case 795:
				case 798:
				case 799:
				case 800:
				case 802:
				case 806:
				case 807:
				case 810:
				case 811:
				case 814:
				case 817:
				case 818:
				case 819:
				case 820:
				case 822:
				case 823:
				case 825:
				case 829:
				case 830:
				case 831:
				case 832:
				case 834:
				case 835:
				case 837:
				case 843:
				case 845:
				case 847:
				case 848:
				case 850:
				case 853:
				case 856:
				case 858:
				case 860:
				case 861:
				case 862:
				case 863:
				case 865:
				case 866:
				case 867:
				case 868:
				case 870:
				case 871:
				case 873:
				case 874:
				case 876:
				case 881:
				case 882:
				case 883:
				case 887:
				case 890:
				case 892:
				case 894:
				case 896:
					num2 = 400;
					continue;
				case 400:
					num2 = num switch
					{
						260 => 803, 
						411 => 359, 
						358 => 492, 
						351 => 367, 
						212 => 142, 
						406 => 170, 
						322 => 80, 
						311 => 527, 
						88 => 396, 
						8 => 879, 
						333 => 269, 
						341 => 87, 
						343 => 734, 
						189 => 415, 
						204 => 450, 
						22 => 203, 
						50 => 31, 
						259 => 889, 
						157 => 606, 
						90 => 790, 
						267 => 219, 
						38 => 409, 
						321 => 886, 
						219 => 290, 
						39 => 824, 
						195 => 70, 
						183 => 616, 
						338 => 458, 
						128 => 773, 
						177 => 722, 
						10 => 774, 
						114 => 167, 
						378 => 804, 
						354 => 709, 
						293 => 329, 
						360 => 648, 
						156 => 334, 
						51 => 373, 
						190 => 52, 
						89 => 390, 
						423 => 494, 
						227 => 661, 
						396 => 326, 
						53 => 695, 
						130 => 766, 
						241 => 516, 
						203 => 335, 
						112 => 72, 
						296 => 40, 
						368 => 578, 
						266 => 5, 
						332 => 891, 
						143 => 573, 
						153 => 92, 
						109 => 768, 
						137 => 676, 
						154 => 509, 
						200 => 855, 
						178 => 447, 
						405 => 267, 
						249 => 2, 
						12 => 507, 
						169 => 559, 
						123 => 151, 
						119 => 64, 
						41 => 93, 
						374 => 270, 
						399 => 179, 
						121 => 852, 
						225 => 403, 
						428 => 366, 
						216 => 289, 
						279 => 321, 
						78 => 344, 
						144 => 513, 
						193 => 401, 
						272 => 434, 
						424 => 620, 
						1 => 427, 
						211 => 75, 
						337 => 517, 
						206 => 420, 
						86 => 277, 
						207 => 394, 
						300 => 197, 
						56 => 358, 
						44 => 733, 
						223 => 536, 
						324 => 627, 
						285 => 268, 
						16 => 372, 
						308 => 42, 
						391 => 218, 
						345 => 316, 
						254 => 741, 
						319 => 353, 
						27 => 591, 
						237 => 875, 
						262 => 740, 
						274 => 717, 
						412 => 339, 
						258 => 111, 
						281 => 864, 
						62 => 125, 
						379 => 78, 
						205 => 816, 
						4 => 194, 
						104 => 35, 
						99 => 291, 
						77 => 530, 
						133 => 600, 
						185 => 716, 
						72 => 869, 
						389 => 341, 
						275 => 180, 
						145 => 489, 
						0 => 157, 
						113 => 54, 
						32 => 255, 
						95 => 840, 
						167 => 623, 
						253 => 789, 
						131 => 443, 
						181 => 746, 
						11 => 647, 
						310 => 163, 
						313 => 533, 
						221 => 884, 
						127 => 809, 
						5 => 389, 
						116 => 745, 
						224 => 174, 
						365 => 383, 
						61 => 104, 
						102 => 392, 
						55 => 715, 
						408 => 225, 
						252 => 737, 
						213 => 406, 
						410 => 588, 
						383 => 137, 
						19 => 551, 
						98 => 285, 
						419 => 644, 
						174 => 663, 
						96 => 692, 
						288 => 155, 
						182 => 590, 
						287 => 603, 
						298 => 342, 
						355 => 58, 
						377 => 607, 
						158 => 445, 
						247 => 770, 
						110 => 725, 
						386 => 88, 
						342 => 476, 
						372 => 65, 
						48 => 350, 
						40 => 23, 
						352 => 153, 
						248 => 38, 
						312 => 587, 
						71 => 641, 
						149 => 132, 
						407 => 726, 
						126 => 524, 
						28 => 387, 
						401 => 256, 
						85 => 214, 
						307 => 675, 
						320 => 654, 
						280 => 95, 
						33 => 747, 
						297 => 186, 
						394 => 82, 
						245 => 236, 
						367 => 658, 
						330 => 207, 
						295 => 833, 
						291 => 797, 
						242 => 714, 
						336 => 200, 
						21 => 4, 
						13 => 703, 
						264 => 360, 
						304 => 94, 
						415 => 821, 
						348 => 198, 
						250 => 188, 
						49 => 466, 
						215 => 185, 
						59 => 114, 
						66 => 808, 
						317 => 469, 
						142 => 501, 
						232 => 248, 
						228 => 537, 
						217 => 79, 
						323 => 193, 
						69 => 630, 
						25 => 602, 
						91 => 156, 
						325 => 846, 
						146 => 231, 
						309 => 455, 
						329 => 283, 
						350 => 314, 
						101 => 318, 
						2 => 332, 
						7 => 764, 
						289 => 127, 
						68 => 752, 
						17 => 242, 
						339 => 888, 
						150 => 727, 
						335 => 356, 
						184 => 751, 
						392 => 43, 
						15 => 779, 
						417 => 81, 
						194 => 381, 
						45 => 278, 
						381 => 570, 
						273 => 841, 
						230 => 369, 
						135 => 263, 
						222 => 399, 
						208 => 325, 
						315 => 69, 
						271 => 287, 
						346 => 688, 
						83 => 484, 
						107 => 253, 
						366 => 305, 
						129 => 671, 
						276 => 238, 
						37 => 206, 
						92 => 293, 
						103 => 497, 
						385 => 839, 
						191 => 549, 
						161 => 563, 
						105 => 885, 
						255 => 53, 
						371 => 679, 
						26 => 611, 
						265 => 753, 
						370 => 613, 
						431 => 73, 
						20 => 827, 
						284 => 247, 
						148 => 836, 
						331 => 128, 
						318 => 226, 
						160 => 395, 
						398 => 625, 
						176 => 133, 
						81 => 47, 
						384 => 432, 
						80 => 877, 
						427 => 7, 
						24 => 698, 
						327 => 349, 
						226 => 71, 
						175 => 122, 
						282 => 348, 
						67 => 594, 
						209 => 523, 
						180 => 744, 
						23 => 20, 
						422 => 683, 
						124 => 547, 
						115 => 721, 
						243 => 664, 
						303 => 815, 
						414 => 274, 
						120 => 176, 
						147 => 842, 
						171 => 260, 
						54 => 217, 
						42 => 531, 
						9 => 300, 
						268 => 48, 
						278 => 472, 
						97 => 172, 
						263 => 762, 
						136 => 50, 
						122 => 100, 
						229 => 123, 
						239 => 265, 
						269 => 828, 
						235 => 364, 
						168 => 895, 
						316 => 812, 
						125 => 284, 
						34 => 63, 
						117 => 159, 
						170 => 201, 
						403 => 244, 
						60 => 470, 
						402 => 708, 
						314 => 796, 
						233 => 801, 
						353 => 102, 
						220 => 402, 
						63 => 11, 
						413 => 540, 
						395 => 422, 
						30 => 437, 
						328 => 261, 
						18 => 345, 
						46 => 77, 
						231 => 681, 
						164 => 794, 
						363 => 504, 
						340 => 424, 
						302 => 488, 
						404 => 412, 
						70 => 407, 
						390 => 502, 
						199 => 465, 
						214 => 298, 
						140 => 429, 
						84 => 145, 
						36 => 405, 
						362 => 14, 
						236 => 496, 
						425 => 175, 
						165 => 254, 
						73 => 783, 
						31 => 612, 
						429 => 393, 
						134 => 572, 
						159 => 567, 
						14 => 880, 
						393 => 548, 
						52 => 508, 
						152 => 601, 
						261 => 228, 
						344 => 844, 
						409 => 719, 
						43 => 475, 
						138 => 826, 
						108 => 782, 
						246 => 656, 
						349 => 304, 
						151 => 221, 
						29 => 702, 
						166 => 386, 
						326 => 377, 
						397 => 750, 
						256 => 545, 
						416 => 9, 
						234 => 778, 
						418 => 0, 
						301 => 738, 
						6 => 662, 
						3 => 639, 
						292 => 442, 
						400 => 743, 
						64 => 101, 
						357 => 589, 
						359 => 148, 
						87 => 262, 
						299 => 249, 
						421 => 857, 
						430 => 205, 
						106 => 838, 
						369 => 463, 
						305 => 208, 
						334 => 854, 
						172 => 160, 
						290 => 452, 
						201 => 878, 
						65 => 872, 
						364 => 718, 
						373 => 404, 
						347 => 480, 
						283 => 760, 
						162 => 629, 
						179 => 649, 
						196 => 376, 
						192 => 515, 
						251 => 375, 
						375 => 259, 
						35 => 49, 
						420 => 619, 
						57 => 813, 
						47 => 519, 
						202 => 282, 
						240 => 83, 
						387 => 491, 
						286 => 893, 
						210 => 433, 
						100 => 144, 
						163 => 131, 
						376 => 636, 
						244 => 699, 
						380 => 76, 
						198 => 311, 
						257 => 324, 
						79 => 189, 
						75 => 682, 
						93 => 374, 
						238 => 553, 
						361 => 61, 
						139 => 712, 
						94 => 112, 
						426 => 849, 
						306 => 385, 
						82 => 482, 
						187 => 460, 
						155 => 109, 
						188 => 498, 
						356 => 635, 
						74 => 711, 
						186 => 361, 
						382 => 791, 
						132 => 544, 
						277 => 302, 
						197 => 720, 
						76 => 417, 
						141 => 105, 
						388 => 614, 
						270 => 39, 
						218 => 171, 
						118 => 859, 
						111 => 763, 
						58 => 97, 
						294 => 288, 
						173 => 130, 
						_ => 28, 
					};
					continue;
				case 70:
					num3 = 59;
					num4 = 8;
					num = 315;
					num2 = 730;
					continue;
				case 519:
					switch (num7)
					{
					case 73:
						ControlPointCount = int.Parse(value);
						num3 = 46;
						num4 = 88;
						num = 51;
						num2 = 800;
						break;
					case 74:
						FitPointCount = int.Parse(value);
						num3 = 52;
						num4 = 152;
						num = 199;
						num2 = 413;
						break;
					case 72:
						KnotCount = int.Parse(value);
						num3 = 35;
						num4 = 191;
						num = 234;
						num2 = 368;
						break;
					case 70:
						Flags = (FlagsEnum)Enum.Parse(typeof(FlagsEnum), value);
						num3 = 23;
						num4 = 169;
						num = 419;
						num2 = 216;
						break;
					default:
						num2 = 701;
						break;
					case 71:
						Degree = int.Parse(value);
						num3 = 66;
						num4 = 131;
						num = 294;
						num2 = 295;
						break;
					}
					continue;
				case 175:
					num2 = 518;
					continue;
				case 491:
					switch (num4)
					{
					case 110:
						num = 255;
						num2 = 670;
						break;
					case 173:
						num = 401;
						num2 = 881;
						break;
					case 94:
						num = 8;
						num2 = 788;
						break;
					case 42:
						num = 39;
						num2 = 438;
						break;
					case 119:
						num2 = 388;
						break;
					case 40:
						num = 48;
						num2 = 351;
						break;
					case 198:
						num = 412;
						num2 = 862;
						break;
					case 108:
						num = 425;
						num2 = 135;
						break;
					case 90:
						num = 305;
						num2 = 835;
						break;
					case 115:
						num = 97;
						num2 = 618;
						break;
					case 182:
						num = 335;
						num2 = 874;
						break;
					case 113:
						num = 73;
						num2 = 876;
						break;
					case 51:
						num = 26;
						num2 = 581;
						break;
					case 32:
						num = 75;
						num2 = 834;
						break;
					case 183:
						num = 403;
						num2 = 210;
						break;
					case 39:
						num = 302;
						num2 = 830;
						break;
					case 180:
						num = 216;
						num2 = 526;
						break;
					case 80:
						num = 96;
						num2 = 459;
						break;
					case 10:
						num = 275;
						num2 = 301;
						break;
					case 186:
						num = 264;
						num2 = 575;
						break;
					case 137:
						num = 248;
						num2 = 1;
						break;
					case 12:
						num = 420;
						num2 = 596;
						break;
					case 121:
						num = 404;
						num2 = 346;
						break;
					case 133:
						num = 153;
						num2 = 580;
						break;
					case 7:
						num = 406;
						num2 = 499;
						break;
					case 159:
						num = 297;
						num2 = 162;
						break;
					case 188:
						num = 118;
						num2 = 700;
						break;
					case 191:
						num = 270;
						num2 = 347;
						break;
					case 116:
						num = 392;
						num2 = 146;
						break;
					case 109:
						num = 165;
						num2 = 310;
						break;
					case 140:
						num = 1;
						num2 = 605;
						break;
					case 50:
						num = 202;
						num2 = 150;
						break;
					case 123:
						num = 350;
						num2 = 666;
						break;
					case 161:
						num = 193;
						num2 = 479;
						break;
					case 3:
						num = 218;
						num2 = 129;
						break;
					case 105:
						num = 119;
						num2 = 896;
						break;
					case 78:
						num = 396;
						num2 = 810;
						break;
					case 152:
						num = 423;
						num2 = 365;
						break;
					case 187:
						num = 13;
						num2 = 822;
						break;
					case 41:
						num = 116;
						num2 = 525;
						break;
					case 98:
						num = 137;
						num2 = 609;
						break;
					case 73:
						num = 181;
						num2 = 871;
						break;
					case 130:
						num = 395;
						num2 = 120;
						break;
					case 127:
						num = 336;
						num2 = 91;
						break;
					case 6:
						num = 365;
						num2 = 818;
						break;
					case 166:
						num = 220;
						num2 = 731;
						break;
					case 149:
						num = 428;
						num2 = 668;
						break;
					case 8:
						num = 156;
						num2 = 110;
						break;
					case 148:
						num = 374;
						num2 = 528;
						break;
					case 111:
						num = 325;
						num2 = 829;
						break;
					case 45:
						num = 14;
						num2 = 776;
						break;
					case 107:
						num = 72;
						num2 = 113;
						break;
					case 52:
						num = 196;
						num2 = 742;
						break;
					case 85:
						num = 265;
						num2 = 184;
						break;
					case 20:
						num = 230;
						num2 = 653;
						break;
					case 91:
						num = 292;
						num2 = 152;
						break;
					case 28:
						num = 372;
						num2 = 690;
						break;
					case 25:
						num = 9;
						num2 = 542;
						break;
					case 58:
						num = 289;
						num2 = 599;
						break;
					case 175:
						num = 71;
						num2 = 444;
						break;
					case 179:
						num = 176;
						num2 = 461;
						break;
					case 177:
						num = 167;
						num2 = 224;
						break;
					case 156:
						num = 54;
						num2 = 161;
						break;
					case 86:
						num = 415;
						num2 = 84;
						break;
					case 128:
						num = 122;
						num2 = 181;
						break;
					case 64:
						num = 277;
						num2 = 593;
						break;
					case 153:
						num = 83;
						num2 = 397;
						break;
					case 35:
						num = 7;
						num2 = 202;
						break;
					case 84:
						num = 269;
						num2 = 691;
						break;
					case 118:
						num = 87;
						num2 = 169;
						break;
					case 13:
						num = 117;
						num2 = 781;
						break;
					case 37:
						num = 67;
						num2 = 677;
						break;
					case 144:
						num = 417;
						num2 = 246;
						break;
					case 197:
						num = 342;
						num2 = 85;
						break;
					case 81:
						num = 65;
						num2 = 843;
						break;
					case 143:
						num = 217;
						num2 = 474;
						break;
					case 146:
						num = 174;
						num2 = 462;
						break;
					case 196:
						num = 322;
						num2 = 723;
						break;
					case 190:
						num = 124;
						num2 = 767;
						break;
					case 54:
						num = 273;
						num2 = 453;
						break;
					case 66:
						num = 143;
						num2 = 724;
						break;
					case 30:
						num = 103;
						num2 = 149;
						break;
					case 200:
						num = 427;
						num2 = 493;
						break;
					case 5:
						num = 195;
						num2 = 19;
						break;
					case 104:
						num = 131;
						num2 = 449;
						break;
					case 125:
						num = 46;
						num2 = 182;
						break;
					case 79:
						num = 139;
						num2 = 441;
						break;
					case 114:
						num = 391;
						num2 = 850;
						break;
					case 129:
						num = 197;
						num2 = 276;
						break;
					case 178:
						num = 261;
						num2 = 757;
						break;
					case 31:
						num = 126;
						num2 = 541;
						break;
					case 163:
						num = 304;
						num2 = 626;
						break;
					case 170:
						num = 200;
						num2 = 67;
						break;
					case 157:
						num = 418;
						num2 = 710;
						break;
					case 43:
						num = 10;
						num2 = 21;
						break;
					case 142:
						num = 135;
						num2 = 598;
						break;
					case 176:
						num = 245;
						num2 = 861;
						break;
					case 34:
						num = 380;
						num2 = 819;
						break;
					case 193:
						num = 235;
						num2 = 204;
						break;
					case 151:
						num = 168;
						num2 = 340;
						break;
					case 14:
						num = 253;
						num2 = 178;
						break;
					case 77:
						num = 179;
						num2 = 868;
						break;
					case 83:
						num = 214;
						num2 = 882;
						break;
					case 18:
						num = 91;
						num2 = 456;
						break;
					case 88:
						num = 393;
						num2 = 199;
						break;
					case 150:
						num = 41;
						num2 = 765;
						break;
					case 47:
						num = 314;
						num2 = 158;
						break;
					case 65:
						num = 101;
						num2 = 454;
						break;
					case 174:
						num = 306;
						num2 = 280;
						break;
					case 147:
						num = 341;
						num2 = 354;
						break;
					case 136:
						num = 274;
						num2 = 640;
						break;
					case 194:
						num = 134;
						num2 = 303;
						break;
					case 61:
						num = 163;
						num2 = 464;
						break;
					case 0:
						num = 69;
						num2 = 211;
						break;
					case 21:
						num = 280;
						num2 = 558;
						break;
					case 155:
						num = 267;
						num2 = 477;
						break;
					case 96:
						num = 358;
						num2 = 520;
						break;
					case 55:
						num = 177;
						num2 = 495;
						break;
					case 168:
						num = 227;
						num2 = 24;
						break;
					case 189:
						num = 110;
						num2 = 398;
						break;
					case 38:
						num = 29;
						num2 = 286;
						break;
					case 70:
						num = 201;
						num2 = 481;
						break;
					case 63:
						num = 355;
						num2 = 34;
						break;
					case 165:
						num = 337;
						num2 = 371;
						break;
					case 181:
						num = 32;
						num2 = 8;
						break;
					case 158:
						num = 106;
						num2 = 55;
						break;
					case 154:
						num = 281;
						num2 = 786;
						break;
					case 172:
						num = 366;
						num2 = 209;
						break;
					case 44:
						num = 166;
						num2 = 787;
						break;
					case 102:
						num = 146;
						num2 = 22;
						break;
					case 117:
						num = 405;
						num2 = 173;
						break;
					case 27:
						num = 154;
						num2 = 436;
						break;
					case 4:
						num = 88;
						num2 = 337;
						break;
					case 82:
						num = 66;
						num2 = 30;
						break;
					case 74:
						num = 225;
						num2 = 792;
						break;
					case 36:
						num = 34;
						num2 = 739;
						break;
					case 162:
						num = 251;
						num2 = 759;
						break;
					case 195:
						num = 62;
						num2 = 251;
						break;
					case 167:
						num = 45;
						num2 = 565;
						break;
					case 56:
						num = 183;
						num2 = 807;
						break;
					case 53:
						num = 398;
						num2 = 86;
						break;
					case 132:
						num = 376;
						num2 = 583;
						break;
					case 93:
						num = 16;
						num2 = 343;
						break;
					case 92:
						num = 152;
						num2 = 74;
						break;
					case 48:
						num = 36;
						num2 = 99;
						break;
					case 49:
						num = 383;
						num2 = 308;
						break;
					case 185:
						num = 271;
						num2 = 239;
						break;
					case 131:
						num = 287;
						num2 = 638;
						break;
					case 160:
						num = 231;
						num2 = 582;
						break;
					case 184:
						num = 44;
						num2 = 705;
						break;
					case 72:
						num = 63;
						num2 = 103;
						break;
					case 19:
						num = 299;
						num2 = 13;
						break;
					case 141:
						num = 362;
						num2 = 478;
						break;
					case 145:
						num = 162;
						num2 = 735;
						break;
					case 89:
						num = 70;
						num2 = 512;
						break;
					case 169:
						num = 410;
						num2 = 313;
						break;
					case 16:
						num = 295;
						num2 = 894;
						break;
					case 164:
						num = 343;
						num2 = 866;
						break;
					case 134:
						num = 172;
						num2 = 858;
						break;
					case 122:
						num = 263;
						num2 = 761;
						break;
					case 135:
						num = 114;
						num2 = 755;
						break;
					case 57:
						num = 348;
						num2 = 138;
						break;
					case 62:
						num = 340;
						num2 = 729;
						break;
					case 75:
						num = 394;
						num2 = 521;
						break;
					case 1:
						num = 324;
						num2 = 107;
						break;
					case 23:
						num = 259;
						num2 = 680;
						break;
					case 112:
						num = 339;
						num2 = 673;
						break;
					case 124:
						num = 6;
						num2 = 266;
						break;
					case 67:
						num = 236;
						num2 = 292;
						break;
					case 29:
						num = 384;
						num2 = 408;
						break;
					case 24:
						num = 430;
						num2 = 237;
						break;
					case 9:
						num = 331;
						num2 = 15;
						break;
					case 76:
						num = 47;
						num2 = 660;
						break;
					case 138:
						num = 354;
						num2 = 141;
						break;
					case 26:
						num = 266;
						num2 = 108;
						break;
					case 71:
						num = 125;
						num2 = 634;
						break;
					case 33:
						num = 247;
						num2 = 391;
						break;
					case 101:
						num = 144;
						num2 = 323;
						break;
					case 103:
						num = 246;
						num2 = 749;
						break;
					default:
						num2 = 604;
						break;
					case 95:
						num = 346;
						num2 = 642;
						break;
					case 192:
						num = 164;
						num2 = 650;
						break;
					case 99:
						num = 105;
						num2 = 258;
						break;
					case 15:
						num = 38;
						num2 = 44;
						break;
					case 60:
						num = 77;
						num2 = 892;
						break;
					case 11:
						num = 367;
						num2 = 820;
						break;
					case 69:
						num = 327;
						num2 = 312;
						break;
					case 68:
						num = 5;
						num2 = 856;
						break;
					case 59:
						num = 189;
						num2 = 522;
						break;
					case 2:
						num = 361;
						num2 = 532;
						break;
					case 106:
						num = 25;
						num2 = 707;
						break;
					case 22:
						num = 371;
						num2 = 483;
						break;
					case 139:
						num = 268;
						num2 = 500;
						break;
					case 126:
						num = 140;
						num2 = 471;
						break;
					case 46:
						num = 349;
						num2 = 686;
						break;
					case 97:
						num = 61;
						num2 = 187;
						break;
					case 87:
						num = 108;
						num2 = 564;
						break;
					case 171:
						num = 328;
						num2 = 124;
						break;
					case 17:
						num = 215;
						num2 = 17;
						break;
					case 100:
						num = 130;
						num2 = 646;
						break;
					case 199:
						num = 81;
						num2 = 51;
						break;
					case 120:
						num = 291;
						num2 = 60;
						break;
					}
					continue;
				case 421:
					num = 312;
					num2 = 309;
					continue;
				case 888:
					num3 = 11;
					num4 = 188;
					num = 229;
					num2 = 811;
					continue;
				case 97:
					num4 = 70;
					num = 205;
					num2 = 223;
					continue;
				case 327:
					num = 58;
					num2 = 233;
					continue;
				case 147:
					num = 279;
					num2 = 693;
					continue;
				case 682:
					num5 = (num6.HasValue ? 1 : 0);
					goto IL_11ec;
				case 553:
					num4 = 64;
					num = 345;
					num2 = 154;
					continue;
				case 61:
					return;
				case 131:
					num3 = 51;
					num4 = 71;
					num = 296;
					num2 = 659;
					continue;
				case 780:
					{
						num = 56;
						num2 = 177;
						continue;
					}
					IL_21b1:
					flag = (byte)num10 != 0;
					num3 = 69;
					num4 = 4;
					num = 4;
					num2 = 62;
					continue;
					IL_11ec:
					flag3 = (byte)num5 != 0;
					num3 = 15;
					num4 = 93;
					num = 347;
					num2 = 845;
					continue;
					IL_4f89:
					flag2 = (byte)num8 != 0;
					num3 = 32;
					num4 = 189;
					num = 414;
					num2 = 595;
					continue;
					IL_3e0e:
					flag5 = (byte)num11 != 0;
					num3 = 21;
					num4 = 83;
					num = 157;
					num2 = 362;
					continue;
					IL_45bb:
					flag6 = (byte)num9 != 0;
					num3 = 57;
					num4 = 104;
					num = 254;
					num2 = 728;
					continue;
					IL_2c66:
					flag4 = (byte)num12 != 0;
					num3 = 83;
					num4 = 172;
					num = 338;
					num2 = 299;
					continue;
				}
				break;
			}
		}
	}
}
