using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace DXFLib;

[_173A("LWPOLYLINE")]
public class DXFLWPolyLine : DXFEntity
{
	[Flags]
	public enum FlagsEnum
	{
		closed = 1,
		plinegen = 0x80
	}

	public class Element
	{
		private DXFPoint ᜀ = new DXFPoint();

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double ᜁ;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double ᜂ;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double ᜃ;

		public DXFPoint Vertex => ᜀ;

		public double StartWidth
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

		public double EndWidth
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

		public double Bulge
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
	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int ᜀ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private FlagsEnum ᜁ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? ᜂ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜃ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜄ;

	private List<Element> ᜅ = new List<Element>();

	private DXFPoint ᜆ = new DXFPoint();

	public int VertexCount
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

	public double? ConstantWidth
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

	public double Elevation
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

	public double Thickness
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

	public List<Element> Elements => ᜅ;

	private Element LastElement
	{
		get
		{
			switch (0)
			{
			}
			bool flag = default;
			Element result = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				int num = 0;
				int num2 = 58;
				while (true)
				{
					switch (num2)
					{
					case 58:
						switch (num)
						{
						default:
							num2 = 76;
							continue;
						case 0:
							break;
						}
						goto case 76;
					case 6:
					case 54:
						num2 = 63;
						continue;
					case 63:
						if (flag)
						{
							num2 = 39;
							continue;
						}
						result = Elements[Elements.Count - 1];
						num3 = 0;
						num4 = 14;
						num = 23;
						num2 = 28;
						continue;
					case 64:
						num4 = 0;
						num = 5;
						num2 = 35;
						continue;
					case 19:
						num = 11;
						num2 = 5;
						continue;
					case 85:
						if (true)
						{
							num2 = 24;
							continue;
						}
						goto case 18;
					case 21:
						switch (num4)
						{
						case 1:
							num = 14;
							num2 = 55;
							break;
						case 14:
							num = 22;
							num2 = 33;
							break;
						default:
							num2 = 7;
							break;
						case 13:
							num = 8;
							num2 = 60;
							break;
						case 2:
							if (true)
							{
							}
							num = 1;
							num2 = 42;
							break;
						case 10:
							num = 17;
							num2 = 20;
							break;
						case 3:
							num = 35;
							num2 = 53;
							break;
						case 0:
							num = 33;
							num2 = 0;
							break;
						case 4:
							num = 19;
							num2 = 69;
							break;
						case 12:
							num = 20;
							num2 = 59;
							break;
						case 9:
							num = 18;
							num2 = 83;
							break;
						case 11:
							num = 13;
							num2 = 1;
							break;
						case 6:
							num = 10;
							num2 = 17;
							break;
						case 5:
							num = 29;
							num2 = 22;
							break;
						case 7:
							num = 37;
							num2 = 72;
							break;
						case 8:
							num = 15;
							num2 = 8;
							break;
						}
						continue;
					case 0:
					case 1:
					case 3:
					case 4:
					case 5:
					case 8:
					case 9:
					case 12:
					case 13:
					case 17:
					case 20:
					case 22:
					case 23:
					case 28:
					case 31:
					case 32:
					case 33:
					case 35:
					case 36:
					case 42:
					case 44:
					case 45:
					case 46:
					case 53:
					case 55:
					case 56:
					case 57:
					case 59:
					case 60:
					case 62:
					case 66:
					case 67:
					case 69:
					case 70:
					case 71:
					case 72:
					case 78:
					case 83:
					case 88:
						num2 = 73;
						continue;
					case 73:
						num2 = num switch
						{
							11 => 64, 
							32 => 25, 
							38 => 11, 
							12 => 77, 
							30 => 10, 
							13 => 47, 
							19 => 85, 
							22 => 89, 
							23 => 68, 
							16 => 21, 
							8 => 50, 
							26 => 16, 
							4 => 2, 
							33 => 49, 
							7 => 15, 
							1 => 65, 
							25 => 38, 
							18 => 90, 
							24 => 29, 
							6 => 14, 
							10 => 43, 
							20 => 52, 
							5 => 87, 
							2 => 48, 
							36 => 40, 
							21 => 27, 
							31 => 82, 
							9 => 30, 
							14 => 81, 
							3 => 86, 
							29 => 34, 
							37 => 79, 
							27 => 84, 
							17 => 37, 
							0 => 80, 
							28 => 61, 
							34 => 26, 
							35 => 75, 
							15 => 18, 
							_ => 51, 
						};
						continue;
					case 51:
					case 74:
						num4 = 3;
						num = 26;
						num2 = 23;
						continue;
					case 24:
						num = 28;
						num2 = 31;
						continue;
					case 65:
						if (true)
						{
							num2 = 6;
							continue;
						}
						goto case 6;
					case 2:
						num4 = 9;
						num = 25;
						num2 = 13;
						continue;
					case 14:
					case 49:
						flag = Elements.Count == 0;
						num4 = 4;
						num = 3;
						num2 = 62;
						continue;
					case 41:
						num = 36;
						num2 = 46;
						continue;
					case 39:
						num = 4;
						num2 = 32;
						continue;
					case 29:
						if (true)
						{
							num2 = 41;
							continue;
						}
						goto case 15;
					case 34:
					case 50:
					case 79:
					case 89:
						num4 = 12;
						num = 34;
						num2 = 4;
						continue;
					case 76:
						num2 = 74;
						continue;
					case 61:
						num4 = 10;
						num = 30;
						num2 = 66;
						continue;
					case 52:
						switch (num3)
						{
						case 3:
							num4 = 2;
							num = 21;
							num2 = 44;
							break;
						case 0:
							num4 = 1;
							num = 2;
							num2 = 56;
							break;
						default:
							num2 = 19;
							break;
						case 2:
							num4 = 11;
							num = 9;
							num2 = 12;
							break;
						case 1:
							num4 = 6;
							num = 32;
							num2 = 71;
							break;
						}
						continue;
					case 18:
					case 37:
						num3 = 3;
						num4 = 7;
						num = 0;
						num2 = 36;
						continue;
					case 15:
					case 40:
						num4 = 8;
						num = 38;
						num2 = 70;
						continue;
					case 43:
						result = null;
						num3 = 2;
						num4 = 5;
						num = 12;
						num2 = 67;
						continue;
					case 90:
						num3 = 1;
						num4 = 13;
						num = 27;
						num2 = 78;
						continue;
					case 7:
						num = 31;
						num2 = 9;
						continue;
					case 10:
					case 11:
					case 16:
					case 25:
					case 26:
					case 27:
					case 30:
					case 38:
					case 48:
					case 68:
					case 77:
					case 80:
					case 84:
					case 86:
					case 87:
						num = 16;
						num2 = 45;
						continue;
					case 75:
					case 82:
						num = 6;
						num2 = 3;
						continue;
					case 47:
					case 81:
						return result;
					}
					break;
				}
			}
		}
		set
		{
			Elements.Add(value);
		}
	}

	public DXFPoint ExtrusionDirection => ᜆ;

	public override void ParseGroupCode(int groupcode, string value)
	{
		switch (0)
		{
		}
		int num3 = default;
		int num4 = default;
		int num5 = default;
		bool flag2 = default;
		bool flag = default;
		double? num8 = default;
		while (true)
		{
			int num = 0;
			int num2 = 465;
			while (true)
			{
				int num7;
				int num6;
				switch (num2)
				{
				case 465:
					switch (num)
					{
					default:
						num2 = 277;
						continue;
					case 0:
						break;
					}
					goto case 277;
				case 163:
					LastElement.Vertex.Y = double.Parse(value);
					num3 = 25;
					num4 = 98;
					num = 22;
					num2 = 536;
					continue;
				case 612:
					switch (num4)
					{
					case 30:
						num = 52;
						num2 = 286;
						break;
					default:
						num2 = 478;
						break;
					case 110:
						num = 150;
						num2 = 296;
						break;
					case 132:
						num = 186;
						num2 = 495;
						break;
					case 67:
						num = 67;
						num2 = 38;
						break;
					case 108:
						num = 35;
						num2 = 226;
						break;
					case 33:
						num = 106;
						num2 = 319;
						break;
					case 126:
						num = 109;
						num2 = 430;
						break;
					case 118:
						num = 200;
						num2 = 505;
						break;
					case 14:
						num = 137;
						num2 = 205;
						break;
					case 54:
						num = 189;
						num2 = 93;
						break;
					case 130:
						num = 64;
						num2 = 405;
						break;
					case 15:
						num = 198;
						num2 = 130;
						break;
					case 83:
						num = 190;
						num2 = 103;
						break;
					case 64:
						num = 130;
						num2 = 254;
						break;
					case 70:
						num = 270;
						num2 = 299;
						break;
					case 36:
						num = 129;
						num2 = 370;
						break;
					case 51:
						num = 188;
						num2 = 357;
						break;
					case 134:
						num = 269;
						num2 = 292;
						break;
					case 44:
						num = 145;
						num2 = 249;
						break;
					case 23:
						num = 281;
						num2 = 34;
						break;
					case 133:
						num = 19;
						num2 = 186;
						break;
					case 113:
						num = 249;
						num2 = 1;
						break;
					case 52:
						num = 210;
						num2 = 295;
						break;
					case 97:
						num = 2;
						num2 = 345;
						break;
					case 57:
						num = 283;
						num2 = 100;
						break;
					case 127:
						num = 99;
						num2 = 382;
						break;
					case 66:
						num = 202;
						num2 = 57;
						break;
					case 47:
						num = 41;
						num2 = 228;
						break;
					case 84:
						num = 139;
						num2 = 424;
						break;
					case 60:
						num = 88;
						num2 = 459;
						break;
					case 104:
						num = 73;
						num2 = 46;
						break;
					case 78:
						num = 3;
						num2 = 338;
						break;
					case 13:
						num = 297;
						num2 = 218;
						break;
					case 81:
						num = 24;
						num2 = 374;
						break;
					case 27:
						num = 174;
						num2 = 431;
						break;
					case 125:
						num = 31;
						num2 = 484;
						break;
					case 101:
						num = 15;
						num2 = 515;
						break;
					case 29:
						num = 69;
						num2 = 393;
						break;
					case 109:
						num = 209;
						num2 = 447;
						break;
					case 90:
						num = 82;
						num2 = 601;
						break;
					case 8:
						num = 65;
						num2 = 583;
						break;
					case 34:
						num = 76;
						num2 = 6;
						break;
					case 6:
						num = 260;
						num2 = 22;
						break;
					case 42:
						num = 285;
						num2 = 217;
						break;
					case 123:
						num = 154;
						num2 = 479;
						break;
					case 48:
						num = 14;
						num2 = 175;
						break;
					case 122:
						num = 90;
						num2 = 90;
						break;
					case 0:
						num = 199;
						num2 = 255;
						break;
					case 38:
						num = 63;
						num2 = 320;
						break;
					case 107:
						num = 215;
						num2 = 102;
						break;
					case 61:
						num = 74;
						num2 = 363;
						break;
					case 21:
						num = 57;
						num2 = 68;
						break;
					case 76:
						num = 112;
						num2 = 122;
						break;
					case 37:
						num = 216;
						num2 = 185;
						break;
					case 73:
						num = 183;
						num2 = 559;
						break;
					case 86:
						num = 141;
						num2 = 593;
						break;
					case 135:
						num = 287;
						num2 = 607;
						break;
					case 117:
						num = 53;
						num2 = 183;
						break;
					case 46:
						num = 144;
						num2 = 105;
						break;
					case 68:
						num = 89;
						num2 = 444;
						break;
					case 79:
						num = 271;
						num2 = 19;
						break;
					case 120:
						num = 151;
						num2 = 610;
						break;
					case 121:
						num = 204;
						num2 = 377;
						break;
					case 82:
						num = 157;
						num2 = 41;
						break;
					case 128:
						num = 221;
						num2 = 136;
						break;
					case 24:
						num = 127;
						num2 = 578;
						break;
					case 106:
						num = 77;
						num2 = 501;
						break;
					case 87:
						num = 244;
						num2 = 569;
						break;
					case 119:
						num = 284;
						num2 = 454;
						break;
					case 105:
						num = 160;
						num2 = 580;
						break;
					case 7:
						num = 11;
						num2 = 189;
						break;
					case 1:
						num = 161;
						num2 = 285;
						break;
					case 80:
						num = 83;
						num2 = 597;
						break;
					case 39:
						num = 119;
						num2 = 383;
						break;
					case 96:
						num2 = 575;
						break;
					case 49:
						num = 134;
						num2 = 259;
						break;
					case 9:
						num = 192;
						num2 = 123;
						break;
					case 16:
						num = 242;
						num2 = 64;
						break;
					case 95:
						num = 179;
						num2 = 482;
						break;
					case 58:
						num = 78;
						num2 = 333;
						break;
					case 4:
						num = 251;
						num2 = 366;
						break;
					case 45:
						num = 48;
						num2 = 50;
						break;
					case 99:
						num = 40;
						num2 = 127;
						break;
					case 103:
						num = 126;
						num2 = 376;
						break;
					case 26:
						num = 282;
						num2 = 337;
						break;
					case 89:
						num = 71;
						num2 = 581;
						break;
					case 94:
						num = 180;
						num2 = 223;
						break;
					case 129:
						num = 234;
						num2 = 49;
						break;
					case 111:
						num = 247;
						num2 = 12;
						break;
					case 71:
						num = 254;
						num2 = 198;
						break;
					case 43:
						num = 205;
						num2 = 207;
						break;
					case 41:
						num = 12;
						num2 = 438;
						break;
					case 74:
						num = 229;
						num2 = 524;
						break;
					case 22:
						num = 32;
						num2 = 334;
						break;
					case 18:
						num = 149;
						num2 = 529;
						break;
					case 25:
						num = 128;
						num2 = 260;
						break;
					case 50:
						num = 194;
						num2 = 216;
						break;
					case 98:
						num = 148;
						num2 = 187;
						break;
					case 65:
						num = 44;
						num2 = 182;
						break;
					case 5:
						num = 245;
						num2 = 156;
						break;
					case 124:
						num = 62;
						num2 = 496;
						break;
					case 12:
						num = 193;
						num2 = 307;
						break;
					case 88:
						num = 196;
						num2 = 95;
						break;
					case 115:
						num = 294;
						num2 = 247;
						break;
					case 53:
						num = 243;
						num2 = 291;
						break;
					case 2:
						num = 72;
						num2 = 448;
						break;
					case 114:
						num = 293;
						num2 = 372;
						break;
					case 131:
						num = 159;
						num2 = 457;
						break;
					case 75:
						num = 111;
						num2 = 40;
						break;
					case 11:
						num = 238;
						num2 = 373;
						break;
					case 10:
						num = 79;
						num2 = 481;
						break;
					case 31:
						num = 105;
						num2 = 78;
						break;
					case 77:
						num = 142;
						num2 = 301;
						break;
					case 116:
						num = 10;
						num2 = 425;
						break;
					case 62:
						num = 122;
						num2 = 47;
						break;
					case 32:
						num = 235;
						num2 = 461;
						break;
					case 17:
						num = 168;
						num2 = 365;
						break;
					case 69:
						num = 239;
						num2 = 577;
						break;
					case 35:
						num = 92;
						num2 = 381;
						break;
					case 91:
						num = 68;
						num2 = 237;
						break;
					case 40:
						num = 206;
						num2 = 309;
						break;
					case 93:
						num = 117;
						num2 = 600;
						break;
					case 3:
						num = 228;
						num2 = 177;
						break;
					case 28:
						num = 232;
						num2 = 250;
						break;
					case 100:
						num = 4;
						num2 = 84;
						break;
					case 112:
						num = 187;
						num2 = 197;
						break;
					case 59:
						num = 102;
						num2 = 558;
						break;
					case 102:
						num = 30;
						num2 = 441;
						break;
					case 85:
						num = 290;
						num2 = 23;
						break;
					case 136:
						num = 85;
						num2 = 342;
						break;
					case 72:
						num = 42;
						num2 = 14;
						break;
					case 19:
						num = 246;
						num2 = 138;
						break;
					case 92:
						num = 175;
						num2 = 2;
						break;
					case 56:
						num = 135;
						num2 = 619;
						break;
					case 55:
						num = 26;
						num2 = 468;
						break;
					case 63:
						num = 27;
						num2 = 608;
						break;
					case 20:
						num = 98;
						num2 = 520;
						break;
					}
					continue;
				case 152:
					if (num5 != 230)
					{
						num2 = 204;
						continue;
					}
					ExtrusionDirection.Z = double.Parse(value);
					num3 = 41;
					num4 = 79;
					num = 138;
					num2 = 171;
					continue;
				case 99:
					return;
				case 195:
					num4 = 106;
					num = 36;
					num2 = 71;
					continue;
				case 586:
					num3 = 56;
					num4 = 63;
					num = 51;
					num2 = 111;
					continue;
				case 323:
					num3 = 0;
					num4 = 15;
					num = 291;
					num2 = 121;
					continue;
				case 477:
					num = 275;
					num2 = 375;
					continue;
				case 165:
					num4 = 121;
					num = 123;
					num2 = 264;
					continue;
				case 75:
					num4 = 73;
					num = 60;
					num2 = 11;
					continue;
				case 8:
				case 43:
				case 45:
				case 53:
				case 58:
				case 85:
				case 88:
				case 106:
				case 108:
				case 119:
				case 125:
				case 142:
				case 144:
				case 161:
				case 166:
				case 170:
				case 172:
				case 190:
				case 193:
				case 202:
				case 210:
				case 211:
				case 220:
				case 222:
				case 231:
				case 252:
				case 265:
				case 272:
				case 279:
				case 281:
				case 290:
				case 293:
				case 297:
				case 302:
				case 308:
				case 317:
				case 379:
				case 408:
				case 437:
				case 439:
				case 452:
				case 455:
				case 466:
				case 488:
				case 489:
				case 490:
				case 494:
				case 499:
				case 511:
				case 521:
				case 555:
				case 560:
				case 572:
				case 573:
				case 582:
				case 598:
				case 618:
					num4 = 45;
					num = 218;
					num2 = 242;
					continue;
				case 178:
					LastElement.Vertex.X = double.Parse(value);
					num3 = 39;
					num4 = 10;
					num = 299;
					num2 = 159;
					continue;
				case 245:
					return;
				case 224:
					num = 237;
					num2 = 97;
					continue;
				case 543:
					return;
				case 557:
					num4 = 88;
					num = 87;
					num2 = 314;
					continue;
				case 561:
					if (true)
					{
						num2 = 442;
						continue;
					}
					goto case 321;
				case 429:
					num3 = 14;
					num4 = 104;
					num = 226;
					num2 = 158;
					continue;
				case 588:
					num3 = 12;
					num4 = 135;
					num = 265;
					num2 = 116;
					continue;
				case 538:
					num3 = 10;
					num4 = 3;
					num = 146;
					num2 = 415;
					continue;
				case 31:
					num4 = 27;
					num = 268;
					num2 = 527;
					continue;
				case 563:
					if (num5 != 90)
					{
						num2 = 162;
						continue;
					}
					VertexCount = int.Parse(value);
					num3 = 1;
					num4 = 49;
					num = 17;
					num2 = 160;
					continue;
				case 567:
					num3 = 50;
					num4 = 34;
					num = 0;
					num2 = 332;
					continue;
				case 167:
				case 483:
					num = 292;
					num2 = 532;
					continue;
				case 214:
					num3 = 36;
					num4 = 126;
					num = 38;
					num2 = 554;
					continue;
				case 4:
				case 7:
				case 17:
				case 26:
				case 33:
				case 35:
				case 36:
				case 44:
				case 48:
				case 52:
				case 59:
				case 60:
				case 62:
				case 66:
				case 72:
				case 73:
				case 74:
				case 79:
				case 81:
				case 83:
				case 92:
				case 109:
				case 114:
				case 115:
				case 118:
				case 120:
				case 124:
				case 129:
				case 131:
				case 132:
				case 134:
				case 135:
				case 137:
				case 146:
				case 147:
				case 151:
				case 154:
				case 155:
				case 168:
				case 174:
				case 188:
				case 191:
				case 194:
				case 199:
				case 203:
				case 212:
				case 215:
				case 219:
				case 221:
				case 235:
				case 239:
				case 241:
				case 253:
				case 263:
				case 266:
				case 271:
				case 274:
				case 275:
				case 280:
				case 282:
				case 283:
				case 304:
				case 310:
				case 312:
				case 315:
				case 316:
				case 318:
				case 327:
				case 329:
				case 336:
				case 340:
				case 349:
				case 352:
				case 354:
				case 364:
				case 384:
				case 385:
				case 386:
				case 387:
				case 391:
				case 392:
				case 394:
				case 395:
				case 396:
				case 397:
				case 398:
				case 400:
				case 401:
				case 410:
				case 413:
				case 414:
				case 416:
				case 421:
				case 422:
				case 426:
				case 427:
				case 428:
				case 432:
				case 440:
				case 451:
				case 456:
				case 458:
				case 464:
				case 469:
				case 470:
				case 475:
				case 476:
				case 486:
				case 497:
				case 498:
				case 503:
				case 506:
				case 507:
				case 508:
				case 512:
				case 514:
				case 519:
				case 528:
				case 537:
				case 539:
				case 541:
				case 544:
				case 553:
				case 564:
				case 568:
				case 570:
				case 574:
				case 576:
				case 579:
				case 589:
				case 595:
				case 596:
				case 599:
				case 605:
				case 620:
				case 624:
				case 628:
					num = 173;
					num2 = 603;
					continue;
				case 623:
					num4 = 24;
					num = 279;
					num2 = 149;
					continue;
				case 112:
					num3 = 20;
					num4 = 19;
					num = 113;
					num2 = 362;
					continue;
				case 261:
					if (flag2)
					{
						num2 = 453;
						continue;
					}
					goto case 163;
				case 463:
					if (LastElement != null)
					{
						num2 = 141;
						continue;
					}
					num3 = 38;
					num4 = 51;
					num = 227;
					num2 = 371;
					continue;
				case 305:
					num4 = 109;
					num = 191;
					num2 = 110;
					continue;
				case 420:
					return;
				case 117:
					num4 = 128;
					num = 133;
					num2 = 530;
					continue;
				case 157:
					if (num5 != 220)
					{
						num2 = 288;
						continue;
					}
					ExtrusionDirection.Y = double.Parse(value);
					num3 = 2;
					num4 = 93;
					num = 9;
					num2 = 201;
					continue;
				case 82:
					if (num5 == 10)
					{
						num3 = 51;
						num4 = 114;
						num = 197;
						num2 = 614;
					}
					else
					{
						num2 = 513;
					}
					continue;
				case 141:
					num = 298;
					num2 = 509;
					continue;
				case 358:
					num = 262;
					num2 = 360;
					continue;
				case 513:
					num = 257;
					num2 = 300;
					continue;
				case 9:
					num7 = 1;
					goto IL_3c10;
				case 540:
					num3 = 49;
					num4 = 13;
					num = 124;
					num2 = 0;
					continue;
				case 510:
					num4 = 124;
					num = 84;
					num2 = 113;
					continue;
				case 587:
					num4 = 40;
					num = 70;
					num2 = 412;
					continue;
				case 192:
					return;
				case 284:
					num3 = 22;
					num4 = 129;
					num = 280;
					num2 = 13;
					continue;
				case 549:
					num4 = 101;
					num = 184;
					num2 = 389;
					continue;
				case 173:
				case 256:
					num3 = 0;
					num4 = 53;
					num = 108;
					num2 = 450;
					continue;
				case 378:
					if (true)
					{
						num2 = 502;
						continue;
					}
					goto case 251;
				case 153:
					num3 = 44;
					num4 = 64;
					num = 236;
					num2 = 176;
					continue;
				case 419:
					LastElement = new Element();
					num3 = 16;
					num4 = 56;
					num = 101;
					num2 = 590;
					continue;
				case 21:
					return;
				case 592:
					return;
				case 69:
					num = 54;
					num2 = 67;
					continue;
				case 380:
					if (flag)
					{
						num2 = 224;
						continue;
					}
					goto case 178;
				case 273:
					return;
				case 104:
					num3 = 3;
					num4 = 75;
					num = 272;
					num2 = 526;
					continue;
				case 145:
					num3 = 29;
					num4 = 112;
					num = 96;
					num2 = 330;
					continue;
				case 162:
					num = 169;
					num2 = 267;
					continue;
				case 278:
					num3 = 43;
					num4 = 96;
					num = 107;
					num2 = 406;
					continue;
				case 487:
					if (num5 <= 210)
					{
						num2 = 55;
						continue;
					}
					num3 = 31;
					num4 = 105;
					num = 29;
					num2 = 10;
					continue;
				case 409:
					if (num5 == 210)
					{
						ExtrusionDirection.X = double.Parse(value);
						num3 = 26;
						num4 = 11;
						num = 181;
						num2 = 604;
					}
					else
					{
						num2 = 445;
					}
					continue;
				case 339:
					num8 = LastElement.Vertex.X;
					num3 = 53;
					num4 = 76;
					num = 91;
					num2 = 474;
					continue;
				case 502:
					num = 208;
					num2 = 606;
					continue;
				case 442:
					num = 18;
					num2 = 143;
					continue;
				case 473:
					num4 = 132;
					num = 1;
					num2 = 148;
					continue;
				case 227:
					num = 222;
					num2 = 240;
					continue;
				case 518:
					num3 = 35;
					num4 = 20;
					num = 252;
					num2 = 423;
					continue;
				case 230:
					switch (num3)
					{
					case 19:
						num4 = 14;
						num = 248;
						num2 = 270;
						break;
					case 29:
						num4 = 37;
						num = 288;
						num2 = 298;
						break;
					case 51:
						num4 = 115;
						num = 274;
						num2 = 407;
						break;
					case 31:
						num4 = 84;
						num = 219;
						num2 = 435;
						break;
					case 25:
						num4 = 131;
						num = 261;
						num2 = 621;
						break;
					case 54:
						num4 = 39;
						num = 131;
						num2 = 367;
						break;
					case 2:
						num4 = 22;
						num = 94;
						num2 = 436;
						break;
					case 55:
						num4 = 83;
						num = 118;
						num2 = 353;
						break;
					case 12:
						num4 = 4;
						num = 81;
						num2 = 86;
						break;
					case 1:
						num4 = 71;
						num = 296;
						num2 = 96;
						break;
					case 28:
						num4 = 1;
						num = 156;
						num2 = 238;
						break;
					case 38:
						num4 = 36;
						num = 231;
						num2 = 101;
						break;
					case 7:
						num4 = 89;
						num = 286;
						num2 = 361;
						break;
					case 36:
						num4 = 80;
						num = 47;
						num2 = 87;
						break;
					case 53:
						num4 = 5;
						num = 165;
						num2 = 546;
						break;
					case 8:
						num4 = 21;
						num = 162;
						num2 = 140;
						break;
					case 20:
						num4 = 67;
						num = 140;
						num2 = 485;
						break;
					case 6:
						num4 = 59;
						num = 100;
						num2 = 594;
						break;
					case 26:
						num4 = 42;
						num = 253;
						num2 = 233;
						break;
					case 43:
						num4 = 103;
						num = 125;
						num2 = 404;
						break;
					case 34:
						num4 = 122;
						num = 259;
						num2 = 552;
						break;
					case 27:
						num4 = 60;
						num = 13;
						num2 = 276;
						break;
					default:
						num2 = 227;
						break;
					case 39:
						num4 = 85;
						num = 152;
						num2 = 343;
						break;
					case 9:
						num4 = 102;
						num = 61;
						num2 = 268;
						break;
					case 22:
						num4 = 26;
						num = 220;
						num2 = 98;
						break;
					case 49:
						num4 = 69;
						num = 277;
						num2 = 229;
						break;
					case 18:
						num4 = 134;
						num = 155;
						num2 = 602;
						break;
					case 50:
						num4 = 32;
						num = 8;
						num2 = 322;
						break;
					case 14:
						num4 = 113;
						num = 39;
						num2 = 516;
						break;
					case 23:
						num4 = 130;
						num = 201;
						num2 = 30;
						break;
					case 41:
						num4 = 74;
						num = 56;
						num2 = 335;
						break;
					case 46:
						num4 = 35;
						num = 43;
						num2 = 625;
						break;
					case 45:
						num4 = 12;
						num = 225;
						num2 = 585;
						break;
					case 37:
						num4 = 7;
						num = 163;
						num2 = 402;
						break;
					case 47:
						num4 = 17;
						num = 177;
						num2 = 347;
						break;
					case 40:
						num4 = 0;
						num = 153;
						num2 = 77;
						break;
					case 17:
						num4 = 94;
						num = 114;
						num2 = 418;
						break;
					case 44:
						num4 = 25;
						num = 295;
						num2 = 504;
						break;
					case 52:
						num4 = 77;
						num = 203;
						num2 = 306;
						break;
					case 48:
						num4 = 62;
						num = 214;
						num2 = 325;
						break;
					case 33:
						num4 = 117;
						num = 164;
						num2 = 351;
						break;
					case 30:
						num4 = 68;
						num = 264;
						num2 = 258;
						break;
					case 24:
						num4 = 70;
						num = 23;
						num2 = 344;
						break;
					case 11:
						num4 = 29;
						num = 59;
						num2 = 232;
						break;
					case 32:
						num4 = 52;
						num = 182;
						num2 = 388;
						break;
					case 10:
						num4 = 78;
						num = 34;
						num2 = 615;
						break;
					case 16:
						num4 = 61;
						num = 95;
						num2 = 331;
						break;
					case 42:
						num4 = 111;
						num = 195;
						num2 = 63;
						break;
					case 5:
						num4 = 38;
						num = 185;
						num2 = 209;
						break;
					case 4:
						num4 = 91;
						num = 49;
						num2 = 617;
						break;
					case 15:
						num4 = 54;
						num = 50;
						num2 = 571;
						break;
					case 13:
						num4 = 125;
						num = 6;
						num2 = 313;
						break;
					case 3:
						num4 = 90;
						num = 266;
						num2 = 443;
						break;
					case 35:
						num4 = 110;
						num = 240;
						num2 = 491;
						break;
					case 56:
						num4 = 55;
						num = 120;
						num2 = 244;
						break;
					case 0:
						num4 = 97;
						num = 28;
						num2 = 76;
						break;
					case 21:
						num4 = 31;
						num = 233;
						num2 = 15;
						break;
					}
					continue;
				case 575:
					if (true)
					{
						num2 = 483;
						continue;
					}
					goto case 167;
				case 403:
					switch (num5)
					{
					case 42:
						LastElement.Bulge = double.Parse(value);
						num3 = 24;
						num4 = 92;
						num = 80;
						num2 = 613;
						break;
					case 39:
						Thickness = double.Parse(value);
						num3 = 52;
						num4 = 82;
						num = 258;
						num2 = 80;
						break;
					default:
						num2 = 180;
						break;
					case 43:
						ConstantWidth = double.Parse(value);
						num3 = 54;
						num4 = 123;
						num = 241;
						num2 = 611;
						break;
					case 41:
						LastElement.EndWidth = double.Parse(value);
						num3 = 5;
						num4 = 46;
						num = 33;
						num2 = 65;
						break;
					case 38:
						Elevation = double.Parse(value);
						num3 = 23;
						num4 = 127;
						num = 121;
						num2 = 460;
						break;
					case 40:
						LastElement.StartWidth = double.Parse(value);
						num3 = 18;
						num4 = 119;
						num = 224;
						num2 = 534;
						break;
					}
					continue;
				case 32:
					num = 158;
					num2 = 5;
					continue;
				case 311:
					return;
				case 126:
					if (num5 != 70)
					{
						num2 = 477;
						continue;
					}
					Flags = (FlagsEnum)Enum.Parse(typeof(FlagsEnum), value);
					num3 = 8;
					num4 = 95;
					num = 97;
					num2 = 622;
					continue;
				case 531:
					return;
				case 517:
					switch (num4)
					{
					case 0:
						break;
					default:
						num2 = 303;
						continue;
					}
					goto case 69;
				case 269:
					num3 = 42;
					num4 = 50;
					num = 213;
					num2 = 236;
					continue;
				case 341:
					num4 = 23;
					num = 46;
					num2 = 348;
					continue;
				case 25:
					num3 = 11;
					num4 = 57;
					num = 178;
					num2 = 556;
					continue;
				case 251:
				case 356:
					num3 = 21;
					num4 = 81;
					num = 45;
					num2 = 70;
					continue;
				case 591:
					return;
				case 0:
				case 1:
				case 2:
				case 3:
				case 5:
				case 6:
				case 10:
				case 11:
				case 12:
				case 13:
				case 14:
				case 15:
				case 16:
				case 18:
				case 19:
				case 20:
				case 22:
				case 23:
				case 24:
				case 30:
				case 34:
				case 37:
				case 38:
				case 39:
				case 40:
				case 41:
				case 42:
				case 46:
				case 47:
				case 49:
				case 50:
				case 56:
				case 57:
				case 63:
				case 64:
				case 65:
				case 67:
				case 68:
				case 70:
				case 71:
				case 76:
				case 77:
				case 78:
				case 80:
				case 84:
				case 86:
				case 87:
				case 89:
				case 90:
				case 93:
				case 95:
				case 96:
				case 97:
				case 98:
				case 100:
				case 101:
				case 102:
				case 103:
				case 105:
				case 107:
				case 110:
				case 111:
				case 113:
				case 116:
				case 121:
				case 122:
				case 123:
				case 127:
				case 130:
				case 136:
				case 138:
				case 139:
				case 140:
				case 143:
				case 148:
				case 149:
				case 156:
				case 158:
				case 159:
				case 160:
				case 171:
				case 175:
				case 176:
				case 177:
				case 179:
				case 182:
				case 183:
				case 184:
				case 185:
				case 186:
				case 187:
				case 189:
				case 196:
				case 197:
				case 198:
				case 201:
				case 205:
				case 206:
				case 207:
				case 208:
				case 209:
				case 213:
				case 216:
				case 217:
				case 218:
				case 223:
				case 226:
				case 228:
				case 229:
				case 232:
				case 233:
				case 234:
				case 236:
				case 237:
				case 238:
				case 240:
				case 242:
				case 243:
				case 244:
				case 246:
				case 247:
				case 249:
				case 250:
				case 254:
				case 255:
				case 258:
				case 259:
				case 260:
				case 264:
				case 267:
				case 268:
				case 270:
				case 276:
				case 285:
				case 286:
				case 287:
				case 291:
				case 292:
				case 294:
				case 295:
				case 296:
				case 298:
				case 299:
				case 300:
				case 301:
				case 306:
				case 307:
				case 309:
				case 313:
				case 314:
				case 319:
				case 320:
				case 322:
				case 324:
				case 325:
				case 326:
				case 330:
				case 331:
				case 332:
				case 333:
				case 334:
				case 335:
				case 337:
				case 338:
				case 342:
				case 343:
				case 344:
				case 345:
				case 346:
				case 347:
				case 348:
				case 351:
				case 353:
				case 357:
				case 359:
				case 360:
				case 361:
				case 362:
				case 363:
				case 365:
				case 366:
				case 367:
				case 370:
				case 371:
				case 372:
				case 373:
				case 374:
				case 375:
				case 376:
				case 377:
				case 381:
				case 382:
				case 383:
				case 388:
				case 389:
				case 393:
				case 399:
				case 402:
				case 404:
				case 405:
				case 406:
				case 407:
				case 411:
				case 412:
				case 415:
				case 417:
				case 418:
				case 423:
				case 424:
				case 425:
				case 430:
				case 431:
				case 433:
				case 434:
				case 435:
				case 436:
				case 438:
				case 441:
				case 443:
				case 444:
				case 446:
				case 447:
				case 448:
				case 450:
				case 454:
				case 457:
				case 459:
				case 460:
				case 461:
				case 468:
				case 471:
				case 474:
				case 479:
				case 481:
				case 482:
				case 484:
				case 485:
				case 491:
				case 492:
				case 495:
				case 496:
				case 500:
				case 501:
				case 504:
				case 505:
				case 509:
				case 515:
				case 516:
				case 520:
				case 522:
				case 523:
				case 524:
				case 526:
				case 527:
				case 529:
				case 530:
				case 532:
				case 534:
				case 535:
				case 536:
				case 546:
				case 547:
				case 548:
				case 552:
				case 554:
				case 556:
				case 558:
				case 559:
				case 569:
				case 571:
				case 577:
				case 578:
				case 580:
				case 581:
				case 583:
				case 584:
				case 585:
				case 590:
				case 593:
				case 594:
				case 597:
				case 600:
				case 601:
				case 602:
				case 603:
				case 604:
				case 606:
				case 607:
				case 608:
				case 610:
				case 611:
				case 613:
				case 614:
				case 615:
				case 616:
				case 617:
				case 619:
				case 621:
				case 622:
				case 625:
					num2 = 164;
					continue;
				case 164:
					switch (num)
					{
					case 167:
						num2 = 194;
						break;
					case 191:
						num2 = 451;
						break;
					case 149:
						num2 = 626;
						break;
					case 244:
						num2 = 58;
						break;
					case 173:
						num2 = 612;
						break;
					case 31:
						num2 = 152;
						break;
					case 119:
						num2 = 99;
						break;
					case 160:
						num2 = 297;
						break;
					case 19:
						num2 = 45;
						break;
					case 296:
						num2 = 241;
						break;
					case 157:
						num2 = 142;
						break;
					case 231:
						num2 = 413;
						break;
					case 215:
						num2 = 88;
						break;
					case 135:
						num2 = 618;
						break;
					case 46:
						num2 = 469;
						break;
					case 222:
						num2 = 91;
						break;
					case 299:
						num2 = 391;
						break;
					case 106:
						num2 = 28;
						break;
					case 86:
						num2 = 537;
						break;
					case 146:
						num2 = 135;
						break;
					case 99:
						num2 = 555;
						break;
					case 144:
						num2 = 290;
						break;
					case 261:
						num2 = 62;
						break;
					case 200:
						num2 = 202;
						break;
					case 194:
						num2 = 466;
						break;
					case 161:
						num2 = 390;
						break;
					case 204:
						num2 = 549;
						break;
					case 295:
						num2 = 146;
						break;
					case 75:
						num2 = 35;
						break;
					case 203:
						num2 = 109;
						break;
					case 33:
						num2 = 4;
						break;
					case 250:
						num2 = 305;
						break;
					case 229:
						num2 = 245;
						break;
					case 120:
						num2 = 81;
						break;
					case 236:
						num2 = 199;
						break;
					case 189:
						num2 = 566;
						break;
					case 282:
						num2 = 543;
						break;
					case 176:
						num2 = 327;
						break;
					case 133:
						num2 = 553;
						break;
					case 216:
						num2 = 561;
						break;
					case 91:
						num2 = 416;
						break;
					case 76:
						num2 = 119;
						break;
					case 224:
						num2 = 147;
						break;
					case 218:
						num2 = 253;
						break;
					case 272:
						num2 = 539;
						break;
					case 113:
						num2 = 396;
						break;
					case 138:
						num2 = 507;
						break;
					case 16:
						num2 = 321;
						break;
					case 125:
						num2 = 191;
						break;
					case 252:
						num2 = 60;
						break;
					case 90:
						num2 = 563;
						break;
					case 163:
						num2 = 124;
						break;
					case 98:
						num2 = 281;
						break;
					case 61:
						num2 = 544;
						break;
					case 56:
						num2 = 364;
						break;
					case 233:
						num2 = 498;
						break;
					case 170:
						num2 = 117;
						break;
					case 256:
						num2 = 486;
						break;
					case 240:
						num2 = 280;
						break;
					case 278:
						num2 = 576;
						break;
					case 11:
						num2 = 261;
						break;
					case 199:
						num2 = 463;
						break;
					case 251:
						num2 = 420;
						break;
					case 262:
						num2 = 328;
						break;
					case 292:
						num2 = 265;
						break;
					case 8:
						num2 = 48;
						break;
					case 20:
						num2 = 476;
						break;
					case 266:
						num2 = 188;
						break;
					case 139:
						num2 = 157;
						break;
					case 166:
						num2 = 82;
						break;
					case 165:
						num2 = 316;
						break;
					case 93:
						num2 = 336;
						break;
					case 34:
						num2 = 519;
						break;
					case 288:
						num2 = 36;
						break;
					case 208:
						num2 = 31;
						break;
					case 129:
						num2 = 9;
						break;
					case 228:
						num2 = 166;
						break;
					case 4:
						num2 = 511;
						break;
					case 130:
						num2 = 317;
						break;
					case 283:
						num2 = 210;
						break;
					case 155:
						num2 = 7;
						break;
					case 184:
						num2 = 458;
						break;
					case 134:
						num2 = 220;
						break;
					case 96:
						num2 = 456;
						break;
					case 181:
						num2 = 203;
						break;
					case 276:
						num2 = 271;
						break;
					case 36:
						num2 = 118;
						break;
					case 177:
						num2 = 151;
						break;
					case 118:
						num2 = 263;
						break;
					case 270:
						num2 = 192;
						break;
					case 207:
						num2 = 129;
						break;
					case 152:
						num2 = 422;
						break;
					case 131:
						if (true)
						{
						}
						num2 = 506;
						break;
					case 234:
						num2 = 161;
						break;
					case 192:
						num2 = 378;
						break;
					case 84:
						num2 = 221;
						break;
					case 53:
						num2 = 145;
						break;
					case 127:
						num2 = 350;
						break;
					case 14:
						num2 = 494;
						break;
					case 183:
						num2 = 169;
						break;
					case 290:
						num2 = 21;
						break;
					case 264:
						num2 = 464;
						break;
					case 201:
						num2 = 354;
						break;
					case 111:
						num2 = 572;
						break;
					case 64:
						num2 = 592;
						break;
					case 187:
						num2 = 488;
						break;
					case 164:
						num2 = 33;
						break;
					case 239:
						num2 = 588;
						break;
					case 198:
						num2 = 190;
						break;
					case 5:
						num2 = 401;
						break;
					case 175:
						num2 = 43;
						break;
					case 148:
						num2 = 211;
						break;
					case 255:
						num2 = 599;
						break;
					case 210:
						num2 = 380;
						break;
					case 51:
						num2 = 349;
						break;
					case 159:
						num2 = 273;
						break;
					case 286:
						num2 = 114;
						break;
					case 65:
						num2 = 449;
						break;
					case 279:
						num2 = 312;
						break;
					case 214:
						num2 = 275;
						break;
					case 227:
						num2 = 387;
						break;
					case 68:
						num2 = 487;
						break;
					case 67:
						num2 = 409;
						break;
					case 213:
						num2 = 470;
						break;
					case 108:
						num2 = 304;
						break;
					case 87:
						num2 = 426;
						break;
					case 246:
						num2 = 279;
						break;
					case 265:
						num2 = 605;
						break;
					case 205:
						num2 = 61;
						break;
					case 60:
						num2 = 432;
						break;
					case 162:
						num2 = 66;
						break;
					case 275:
						num2 = 565;
						break;
					case 202:
						num2 = 356;
						break;
					case 44:
						num2 = 85;
						break;
					case 169:
						num2 = 557;
						break;
					case 115:
						num2 = 624;
						break;
					case 15:
						num2 = 150;
						break;
					case 293:
						num2 = 53;
						break;
					case 132:
						num2 = 392;
						break;
					case 154:
						num2 = 222;
						break;
					case 153:
						num2 = 274;
						break;
					case 105:
						num2 = 25;
						break;
					case 136:
						num2 = 155;
						break;
					case 54:
						num2 = 173;
						break;
					case 137:
						num2 = 518;
						break;
					case 156:
						num2 = 595;
						break;
					case 48:
						num2 = 230;
						break;
					case 59:
						num2 = 174;
						break;
					case 6:
						num2 = 219;
						break;
					case 73:
						num2 = 408;
						break;
					case 100:
						num2 = 17;
						break;
					case 72:
						num2 = 153;
						break;
					case 101:
						num2 = 589;
						break;
					case 178:
						num2 = 384;
						break;
					case 206:
						num2 = 51;
						break;
					case 277:
						num2 = 568;
						break;
					case 82:
						num2 = 214;
						break;
					case 220:
						num2 = 508;
						break;
					case 71:
						num2 = 403;
						break;
					case 66:
						num2 = 421;
						break;
					case 80:
						num2 = 503;
						break;
					case 45:
						num2 = 134;
						break;
					case 32:
						num2 = 311;
						break;
					case 289:
						num2 = 73;
						break;
					case 287:
						num2 = 490;
						break;
					case 83:
						num2 = 126;
						break;
					case 74:
						num2 = 178;
						break;
					case 254:
						num2 = 531;
						break;
					case 18:
						num2 = 368;
						break;
					case 212:
						num2 = 94;
						break;
					case 143:
						num2 = 329;
						break;
					case 37:
						num2 = 517;
						break;
					case 232:
						num2 = 379;
						break;
					case 274:
						num2 = 318;
						break;
					case 1:
						num2 = 83;
						break;
					case 69:
						num2 = 591;
						break;
					case 197:
						num2 = 74;
						break;
					case 26:
						num2 = 429;
						break;
					case 42:
						num2 = 499;
						break;
					case 30:
						num2 = 104;
						break;
					default:
						num2 = 493;
						break;
					case 221:
						num2 = 533;
						break;
					case 41:
						num2 = 452;
						break;
					case 284:
						num2 = 170;
						break;
					case 40:
						num2 = 308;
						break;
					case 211:
						num2 = 310;
						break;
					case 190:
						num2 = 163;
						break;
					case 180:
						num2 = 567;
						break;
					case 55:
						num2 = 570;
						break;
					case 253:
						num2 = 400;
						break;
					case 95:
						num2 = 541;
						break;
					case 238:
						num2 = 489;
						break;
					case 52:
						num2 = 252;
						break;
					case 298:
						num2 = 75;
						break;
					case 226:
						num2 = 131;
						break;
					case 63:
						num2 = 225;
						break;
					case 62:
						num2 = 133;
						break;
					case 243:
						num2 = 200;
						break;
					case 35:
						num2 = 560;
						break;
					case 25:
						num2 = 69;
						break;
					case 142:
						num2 = 27;
						break;
					case 249:
						num2 = 257;
						break;
					case 145:
						num2 = 8;
						break;
					case 294:
						num2 = 181;
						break;
					case 174:
						num2 = 251;
						break;
					case 217:
						num2 = 427;
						break;
					case 141:
						num2 = 231;
						break;
					case 39:
						num2 = 514;
						break;
					case 57:
						num2 = 472;
						break;
					case 188:
						num2 = 582;
						break;
					case 81:
						num2 = 79;
						break;
					case 196:
						num2 = 550;
						break;
					case 122:
						num2 = 284;
						break;
					case 47:
						num2 = 72;
						break;
					case 43:
						num2 = 239;
						break;
					case 172:
						num2 = 397;
						break;
					case 117:
						num2 = 272;
						break;
					case 7:
						num2 = 256;
						break;
					case 92:
						num2 = 627;
						break;
					case 27:
						num2 = 573;
						break;
					case 268:
						num2 = 120;
						break;
					case 230:
						num2 = 154;
						break;
					case 94:
						num2 = 92;
						break;
					case 291:
						num2 = 440;
						break;
					case 171:
						num2 = 628;
						break;
					case 85:
						num2 = 455;
						break;
					case 10:
						num2 = 538;
						break;
					case 104:
						num2 = 398;
						break;
					case 22:
						num2 = 26;
						break;
					case 2:
						num2 = 419;
						break;
					case 23:
						num2 = 512;
						break;
					case 116:
						num2 = 165;
						break;
					case 3:
						num2 = 269;
						break;
					case 140:
						num2 = 315;
						break;
					case 78:
						num2 = 437;
						break;
					case 245:
						num2 = 355;
						break;
					case 280:
						num2 = 385;
						break;
					case 128:
						num2 = 278;
						break;
					case 273:
						num2 = 579;
						break;
					case 247:
						num2 = 545;
						break;
					case 271:
						num2 = 302;
						break;
					case 12:
						num2 = 598;
						break;
					case 225:
						num2 = 596;
						break;
					case 248:
						num2 = 168;
						break;
					case 79:
						num2 = 293;
						break;
					case 186:
						num2 = 586;
						break;
					case 235:
						num2 = 112;
						break;
					case 126:
						num2 = 369;
						break;
					case 58:
						num2 = 562;
						break;
					case 219:
						num2 = 410;
						break;
					case 151:
						num2 = 193;
						break;
					case 114:
						num2 = 620;
						break;
					case 237:
						num2 = 195;
						break;
					case 97:
						num2 = 394;
						break;
					case 89:
						num2 = 339;
						break;
					case 258:
						num2 = 352;
						break;
					case 49:
						num2 = 52;
						break;
					case 70:
						num2 = 132;
						break;
					case 107:
						num2 = 115;
						break;
					case 158:
						num2 = 341;
						break;
					case 88:
						num2 = 480;
						break;
					case 110:
						num2 = 282;
						break;
					case 124:
						num2 = 266;
						break;
					case 297:
						num2 = 144;
						break;
					case 195:
						num2 = 59;
						break;
					case 21:
						num2 = 510;
						break;
					case 179:
						num2 = 439;
						break;
					case 263:
						num2 = 235;
						break;
					case 259:
						num2 = 497;
						break;
					case 9:
						num2 = 44;
						break;
					case 77:
						num2 = 323;
						break;
					case 28:
						num2 = 215;
						break;
					case 29:
						num2 = 340;
						break;
					case 123:
						num2 = 212;
						break;
					case 112:
						num2 = 108;
						break;
					case 242:
						num2 = 106;
						break;
					case 193:
						num2 = 462;
						break;
					case 260:
						num2 = 521;
						break;
					case 182:
						num2 = 428;
						break;
					case 241:
						num2 = 414;
						break;
					case 150:
						num2 = 128;
						break;
					case 50:
						num2 = 528;
						break;
					case 267:
						num2 = 574;
						break;
					case 103:
						num2 = 623;
						break;
					case 38:
						num2 = 283;
						break;
					case 223:
						num2 = 54;
						break;
					case 269:
						num2 = 289;
						break;
					case 281:
						num2 = 29;
						break;
					case 285:
						num2 = 542;
						break;
					case 209:
						num2 = 540;
						break;
					case 102:
						num2 = 262;
						break;
					case 168:
						num2 = 248;
						break;
					case 24:
						num2 = 125;
						break;
					case 121:
						num2 = 386;
						break;
					case 257:
						num2 = 473;
						break;
					case 0:
						num2 = 137;
						break;
					case 13:
						num2 = 475;
						break;
					case 109:
						num2 = 172;
						break;
					case 147:
						num2 = 587;
						break;
					case 17:
						num2 = 564;
						break;
					case 185:
						num2 = 395;
						break;
					}
					continue;
				case 493:
				case 609:
					num4 = 0;
					num = 37;
					num2 = 471;
					continue;
				case 180:
					num = 103;
					num2 = 24;
					continue;
				case 533:
					num4 = 9;
					num = 75;
					num2 = 547;
					continue;
				case 453:
					num = 212;
					num2 = 39;
					continue;
				case 257:
					num3 = 46;
					num4 = 16;
					num = 93;
					num2 = 16;
					continue;
				case 204:
					num = 170;
					num2 = 3;
					continue;
				case 321:
				case 368:
					num = 166;
					num2 = 107;
					continue;
				case 225:
					return;
				case 200:
					switch (num3)
					{
					case 0:
						break;
					default:
						num2 = 551;
						continue;
					}
					goto case 549;
				case 303:
					num = 25;
					num2 = 616;
					continue;
				case 27:
					return;
				case 181:
					if (LastElement == null)
					{
						num3 = 45;
						num4 = 65;
						num = 167;
						num2 = 213;
					}
					else
					{
						num2 = 32;
					}
					continue;
				case 550:
					num3 = 17;
					num4 = 136;
					num = 256;
					num2 = 42;
					continue;
				case 565:
					num4 = 33;
					num = 263;
					num2 = 535;
					continue;
				case 445:
					num = 21;
					num2 = 584;
					continue;
				case 472:
					return;
				case 28:
					num3 = 48;
					num4 = 99;
					num = 207;
					num2 = 411;
					continue;
				case 449:
					num3 = 15;
					num4 = 87;
					num = 136;
					num2 = 208;
					continue;
				case 328:
					num4 = 116;
					num = 110;
					num2 = 324;
					continue;
				case 390:
					num8 = LastElement.Vertex.Y;
					num3 = 27;
					num4 = 108;
					num = 143;
					num2 = 243;
					continue;
				case 627:
					if (num5 == 20)
					{
						num3 = 40;
						num4 = 120;
						num = 276;
						num2 = 179;
					}
					else
					{
						num2 = 525;
					}
					continue;
				case 551:
					num = 116;
					num2 = 37;
					continue;
				case 94:
					num4 = 8;
					num = 20;
					num2 = 18;
					continue;
				case 562:
					num4 = 2;
					num = 5;
					num2 = 56;
					continue;
				case 262:
					num3 = 34;
					num4 = 86;
					num = 115;
					num2 = 89;
					continue;
				case 169:
					num3 = 28;
					num4 = 30;
					num = 267;
					num2 = 20;
					continue;
				case 355:
					num6 = (num8.HasValue ? 1 : 0);
					goto IL_4461;
				case 55:
					num = 223;
					num2 = 346;
					continue;
				case 545:
					if (num5 > 20)
					{
						num3 = 7;
						num4 = 72;
						num = 104;
						num2 = 184;
					}
					else
					{
						num2 = 467;
					}
					continue;
				case 478:
					num = 7;
					num2 = 246;
					continue;
				case 277:
					num2 = 609;
					continue;
				case 350:
					num3 = 9;
					num4 = 118;
					num = 255;
					num2 = 287;
					continue;
				case 525:
					num = 250;
					num2 = 139;
					continue;
				case 133:
					num3 = 19;
					num4 = 107;
					num = 55;
					num2 = 500;
					continue;
				case 480:
					num7 = (num8.HasValue ? 1 : 0);
					goto IL_3c10;
				case 369:
					num3 = 13;
					num4 = 48;
					num = 217;
					num2 = 196;
					continue;
				case 467:
					num = 147;
					num2 = 399;
					continue;
				case 61:
				case 150:
					base.ParseGroupCode(groupcode, value);
					num5 = groupcode;
					num3 = 47;
					num4 = 41;
					num = 171;
					num2 = 492;
					continue;
				case 462:
					num6 = 1;
					goto IL_4461;
				case 91:
					num4 = 43;
					num = 273;
					num2 = 234;
					continue;
				case 54:
					num4 = 18;
					num = 172;
					num2 = 548;
					continue;
				case 51:
					num3 = 33;
					num4 = 28;
					num = 132;
					num2 = 434;
					continue;
				case 128:
					return;
				case 626:
					num3 = 6;
					num4 = 47;
					num = 230;
					num2 = 359;
					continue;
				case 289:
					return;
				case 288:
					num = 58;
					num2 = 294;
					continue;
				case 29:
					num3 = 30;
					num4 = 44;
					num = 66;
					num2 = 433;
					continue;
				case 542:
					return;
				case 248:
					if (num5 > 70)
					{
						num3 = 4;
						num4 = 100;
						num = 176;
						num2 = 417;
					}
					else
					{
						num2 = 358;
					}
					continue;
				case 566:
					{
						LastElement = new Element();
						num3 = 55;
						num4 = 133;
						num = 211;
						num2 = 206;
						continue;
					}
					IL_4461:
					flag = (byte)num6 != 0;
					num3 = 32;
					num4 = 6;
					num = 86;
					num2 = 522;
					continue;
					IL_3c10:
					flag2 = (byte)num7 != 0;
					num3 = 37;
					num4 = 58;
					num = 278;
					num2 = 446;
					continue;
				}
				break;
			}
		}
	}
}
