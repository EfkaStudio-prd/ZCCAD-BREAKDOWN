using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace DXFLib;

[_173A("POLYLINE")]
public class DXFPolyLine : DXFEntity
{
	[Flags]
	public enum FlagsEnum
	{
		closed = 1,
		CurveFitVerticesAdded = 2,
		SplineFitVerticesAdded = 4,
		Is3DPolyLine = 8,
		Is3DPolyMesh = 0x10,
		MeshIsClosed = 0x20,
		IsPolyFace = 0x40,
		LineTypePatternContinous = 0x80
	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜀ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜁ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private FlagsEnum ᜂ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜃ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜄ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int ᜅ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int ᜆ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int ᜇ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int ᜈ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int ᜉ;

	private DXFPoint ᜊ = new DXFPoint();

	public double Elevation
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

	public double Thickness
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

	public FlagsEnum Flags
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

	public double DefaultStartWidth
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

	public double DefaultEndWidth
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

	public int MVertexCount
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

	public int NVertexCount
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

	public int SurfaceMDensity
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

	public int SurfaceNDensity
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

	public int CurvesAndSmoothSurfaceType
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

	public DXFPoint ExtrusionDirection => ᜊ;

	public override bool HasChildren => true;

	public override void ParseGroupCode(int groupcode, string value)
	{
		switch (0)
		{
		}
		int num3 = default;
		int num4 = default;
		int num5 = default;
		while (true)
		{
			int num = 0;
			int num2 = 10;
			while (true)
			{
				switch (num2)
				{
				case 10:
					switch (num)
					{
					default:
						num2 = 364;
						continue;
					case 0:
						break;
					}
					goto case 364;
				case 62:
					num3 = 10;
					num = 47;
					num2 = 77;
					continue;
				case 11:
					num4 = 29;
					num3 = 62;
					num = 52;
					num2 = 121;
					continue;
				case 106:
					if (num5 <= 75)
					{
						num2 = 84;
						continue;
					}
					num4 = 5;
					num3 = 21;
					num = 17;
					num2 = 23;
					continue;
				case 160:
					num4 = 6;
					num3 = 32;
					num = 66;
					num2 = 117;
					continue;
				case 90:
					return;
				case 177:
					if (true)
					{
						num2 = 30;
						continue;
					}
					goto case 120;
				case 192:
					return;
				case 101:
					return;
				case 18:
					switch (num3)
					{
					case 75:
						num = 91;
						num2 = 285;
						break;
					case 67:
						num = 37;
						num2 = 25;
						break;
					case 77:
						num = 63;
						num2 = 87;
						break;
					case 73:
						num = 131;
						num2 = 139;
						break;
					default:
						num2 = 290;
						break;
					case 20:
						num = 143;
						num2 = 330;
						break;
					case 42:
						num = 110;
						num2 = 219;
						break;
					case 71:
						num = 85;
						num2 = 20;
						break;
					case 48:
						num = 105;
						num2 = 301;
						break;
					case 10:
						num = 14;
						num2 = 308;
						break;
					case 23:
						num = 32;
						num2 = 163;
						break;
					case 49:
						num = 38;
						num2 = 0;
						break;
					case 64:
						num = 94;
						num2 = 315;
						break;
					case 27:
						num = 33;
						num2 = 123;
						break;
					case 78:
						num = 70;
						num2 = 256;
						break;
					case 8:
						num = 42;
						num2 = 210;
						break;
					case 68:
						num = 96;
						num2 = 126;
						break;
					case 41:
						num = 76;
						num2 = 339;
						break;
					case 47:
						num = 134;
						num2 = 151;
						break;
					case 70:
						num = 161;
						num2 = 176;
						break;
					case 59:
						num = 155;
						num2 = 15;
						break;
					case 13:
						num = 46;
						num2 = 6;
						break;
					case 9:
						num = 153;
						num2 = 358;
						break;
					case 52:
						num = 88;
						num2 = 158;
						break;
					case 7:
						num = 0;
						num2 = 34;
						break;
					case 58:
						num = 128;
						num2 = 199;
						break;
					case 69:
						num = 78;
						num2 = 270;
						break;
					case 65:
						num = 157;
						num2 = 14;
						break;
					case 29:
						num = 133;
						num2 = 348;
						break;
					case 34:
						num = 168;
						num2 = 319;
						break;
					case 66:
						num = 166;
						num2 = 39;
						break;
					case 56:
						num = 169;
						num2 = 128;
						break;
					case 14:
						num = 93;
						num2 = 203;
						break;
					case 28:
						num = 84;
						num2 = 226;
						break;
					case 36:
						num = 141;
						num2 = 233;
						break;
					case 25:
						num = 171;
						num2 = 276;
						break;
					case 46:
						num = 104;
						num2 = 150;
						break;
					case 57:
						num = 151;
						num2 = 281;
						break;
					case 61:
						num = 41;
						num2 = 354;
						break;
					case 5:
						num = 150;
						num2 = 329;
						break;
					case 62:
						num = 123;
						num2 = 288;
						break;
					case 35:
						num = 92;
						num2 = 98;
						break;
					case 15:
						num = 106;
						num2 = 194;
						break;
					case 3:
						num = 126;
						num2 = 279;
						break;
					case 32:
						num = 112;
						num2 = 195;
						break;
					case 50:
						num = 118;
						num2 = 326;
						break;
					case 45:
						num = 122;
						num2 = 104;
						break;
					case 18:
						num = 53;
						num2 = 327;
						break;
					case 33:
						num = 158;
						num2 = 284;
						break;
					case 16:
						num = 44;
						num2 = 251;
						break;
					case 31:
						num = 87;
						num2 = 243;
						break;
					case 11:
						num = 29;
						num2 = 96;
						break;
					case 2:
						num = 25;
						num2 = 346;
						break;
					case 54:
						num = 97;
						num2 = 147;
						break;
					case 22:
						num = 49;
						num2 = 188;
						break;
					case 63:
						num = 79;
						num2 = 26;
						break;
					case 44:
						num = 83;
						num2 = 29;
						break;
					case 38:
						num = 80;
						num2 = 306;
						break;
					case 30:
						num = 136;
						num2 = 141;
						break;
					case 74:
						num = 82;
						num2 = 205;
						break;
					case 12:
						num = 149;
						num2 = 293;
						break;
					case 51:
						num = 5;
						num2 = 109;
						break;
					case 60:
						num = 73;
						num2 = 206;
						break;
					case 21:
						num = 162;
						num2 = 164;
						break;
					case 37:
						num = 154;
						num2 = 225;
						break;
					case 19:
						num = 58;
						num2 = 274;
						break;
					case 6:
						num = 146;
						num2 = 287;
						break;
					case 39:
						num = 140;
						num2 = 63;
						break;
					case 17:
						num = 125;
						num2 = 353;
						break;
					case 0:
						num = 12;
						num2 = 307;
						break;
					case 24:
						num = 16;
						num2 = 38;
						break;
					case 4:
						num = 13;
						num2 = 172;
						break;
					case 55:
						num = 130;
						num2 = 213;
						break;
					case 40:
						num = 159;
						num2 = 313;
						break;
					case 53:
						num = 30;
						num2 = 249;
						break;
					case 72:
						num = 65;
						num2 = 58;
						break;
					case 43:
						num = 20;
						num2 = 165;
						break;
					case 1:
						num = 24;
						num2 = 114;
						break;
					case 76:
						num = 64;
						num2 = 236;
						break;
					case 26:
						num = 18;
						num2 = 179;
						break;
					}
					continue;
				case 170:
					if (0 == 0)
					{
						goto case 37;
					}
					goto case 85;
				case 184:
					num4 = 19;
					num3 = 26;
					num = 124;
					num2 = 50;
					continue;
				case 303:
					num4 = 23;
					num3 = 70;
					num = 172;
					num2 = 86;
					continue;
				case 246:
					if (0 == 0)
					{
						goto case 82;
					}
					goto case 3;
				case 19:
					switch (num4)
					{
					case 3:
						num3 = 28;
						num = 148;
						num2 = 171;
						break;
					case 11:
						num3 = 45;
						num = 121;
						num2 = 216;
						break;
					case 23:
						num3 = 75;
						num = 34;
						num2 = 316;
						break;
					case 32:
						num3 = 34;
						num = 89;
						num2 = 275;
						break;
					case 28:
						num3 = 73;
						num = 4;
						num2 = 79;
						break;
					default:
						num2 = 35;
						break;
					case 21:
						num3 = 60;
						num = 21;
						num2 = 352;
						break;
					case 16:
						num3 = 14;
						num = 115;
						num2 = 342;
						break;
					case 18:
						num3 = 35;
						num = 101;
						num2 = 215;
						break;
					case 10:
						num3 = 7;
						num = 119;
						num2 = 167;
						break;
					case 29:
						num3 = 56;
						num = 156;
						num2 = 54;
						break;
					case 12:
						num3 = 67;
						num = 40;
						num2 = 239;
						break;
					case 8:
						num3 = 52;
						num = 170;
						num2 = 196;
						break;
					case 26:
						num3 = 39;
						num = 8;
						num2 = 115;
						break;
					case 15:
						num3 = 44;
						num = 59;
						num2 = 311;
						break;
					case 7:
						num3 = 76;
						num = 10;
						num2 = 65;
						break;
					case 6:
						num3 = 58;
						num = 114;
						num2 = 187;
						break;
					case 0:
						num3 = 4;
						num = 167;
						num2 = 360;
						break;
					case 31:
						num3 = 48;
						num = 57;
						num2 = 320;
						break;
					case 14:
						num3 = 16;
						num = 139;
						num2 = 178;
						break;
					case 27:
						num3 = 36;
						num = 100;
						num2 = 94;
						break;
					case 2:
						num3 = 55;
						num = 7;
						num2 = 262;
						break;
					case 20:
						num3 = 46;
						num = 164;
						num2 = 328;
						break;
					case 24:
						num3 = 50;
						num = 152;
						num2 = 323;
						break;
					case 17:
						num3 = 40;
						num = 6;
						num2 = 265;
						break;
					case 30:
						num3 = 66;
						num = 74;
						num2 = 204;
						break;
					case 22:
						num3 = 3;
						num = 71;
						num2 = 241;
						break;
					case 25:
						num3 = 65;
						num = 39;
						num2 = 291;
						break;
					case 19:
						num3 = 8;
						num = 117;
						num2 = 180;
						break;
					case 9:
						num3 = 27;
						num = 103;
						num2 = 191;
						break;
					case 13:
						num3 = 68;
						num = 163;
						num2 = 317;
						break;
					case 4:
						num3 = 42;
						num = 145;
						num2 = 321;
						break;
					case 1:
						num3 = 49;
						num = 160;
						num2 = 257;
						break;
					case 5:
						num3 = 5;
						num = 51;
						num2 = 258;
						break;
					}
					continue;
				case 4:
					switch (num5)
					{
					case 71:
						MVertexCount = int.Parse(value);
						num4 = 9;
						num3 = 20;
						num = 45;
						num2 = 310;
						break;
					default:
						num2 = 212;
						break;
					case 72:
						NVertexCount = int.Parse(value);
						num4 = 4;
						num3 = 57;
						num = 129;
						num2 = 197;
						break;
					case 73:
						SurfaceMDensity = int.Parse(value);
						num4 = 15;
						num3 = 22;
						num = 165;
						num2 = 344;
						break;
					case 74:
						SurfaceNDensity = int.Parse(value);
						num4 = 26;
						num3 = 43;
						num = 36;
						num2 = 351;
						break;
					case 75:
						CurvesAndSmoothSurfaceType = int.Parse(value);
						num4 = 17;
						num3 = 1;
						num = 55;
						num2 = 228;
						break;
					case 70:
						Flags = (FlagsEnum)Enum.Parse(typeof(FlagsEnum), value);
						num4 = 28;
						num3 = 6;
						num = 50;
						num2 = 231;
						break;
					}
					continue;
				case 84:
					num = 108;
					num2 = 59;
					continue;
				case 297:
					return;
				case 21:
					num3 = 15;
					num = 95;
					num2 = 53;
					continue;
				case 31:
					if (num5 != 220)
					{
						num2 = 261;
						continue;
					}
					ExtrusionDirection.Y = double.Parse(value);
					num4 = 7;
					num3 = 31;
					num = 62;
					num2 = 350;
					continue;
				case 325:
					return;
				case 76:
					return;
				case 212:
					num = 23;
					num2 = 130;
					continue;
				case 154:
					num4 = 25;
					num3 = 51;
					num = 1;
					num2 = 302;
					continue;
				case 134:
					num = 68;
					num2 = 36;
					continue;
				case 295:
					if (num5 != 210)
					{
						num2 = 214;
						continue;
					}
					ExtrusionDirection.X = double.Parse(value);
					num4 = 32;
					num3 = 11;
					num = 3;
					num2 = 41;
					continue;
				case 1:
				case 5:
				case 8:
				case 9:
				case 12:
				case 22:
				case 28:
				case 40:
				case 42:
				case 44:
				case 45:
				case 46:
				case 49:
				case 55:
				case 57:
				case 60:
				case 66:
				case 72:
				case 74:
				case 75:
				case 83:
				case 88:
				case 91:
				case 97:
				case 100:
				case 102:
				case 103:
				case 107:
				case 111:
				case 112:
				case 118:
				case 119:
				case 124:
				case 136:
				case 144:
				case 145:
				case 146:
				case 148:
				case 149:
				case 156:
				case 166:
				case 174:
				case 175:
				case 186:
				case 190:
				case 200:
				case 202:
				case 211:
				case 220:
				case 229:
				case 237:
				case 240:
				case 244:
				case 245:
				case 253:
				case 254:
				case 260:
				case 264:
				case 267:
				case 268:
				case 269:
				case 271:
				case 278:
				case 280:
				case 286:
				case 289:
				case 296:
				case 298:
				case 299:
				case 300:
				case 305:
				case 309:
				case 318:
				case 332:
				case 338:
				case 347:
				case 355:
				case 361:
				case 363:
					num = 99;
					num2 = 250;
					continue;
				case 214:
					num = 31;
					num2 = 24;
					continue;
				case 82:
					num = 81;
					num2 = 95;
					continue;
				case 135:
					if (true)
					{
					}
					num4 = 20;
					num3 = 33;
					num = 116;
					num2 = 80;
					continue;
				case 35:
					num = 109;
					num2 = 272;
					continue;
				case 120:
				case 125:
					num2 = 3;
					continue;
				case 37:
					num3 = 30;
					num = 137;
					num2 = 161;
					continue;
				case 294:
					return;
				case 68:
					num = 138;
					num2 = 221;
					continue;
				case 292:
					return;
				case 7:
				case 17:
				case 32:
				case 43:
				case 52:
				case 61:
				case 64:
				case 67:
				case 70:
				case 81:
				case 92:
				case 108:
				case 116:
				case 129:
				case 133:
				case 137:
				case 140:
				case 157:
				case 162:
				case 182:
				case 193:
				case 224:
				case 227:
				case 235:
				case 238:
				case 247:
				case 259:
				case 304:
				case 331:
				case 340:
				case 345:
				case 359:
				case 362:
					num3 = 72;
					num = 107;
					num2 = 266;
					continue;
				case 261:
					num = 147;
					num2 = 132;
					continue;
				case 85:
					num2 = 33;
					continue;
				case 27:
					if (num5 == 30)
					{
						Elevation = double.Parse(value);
						num4 = 18;
						num3 = 19;
						num = 61;
						num2 = 341;
					}
					else
					{
						num2 = 334;
					}
					continue;
				case 105:
					num4 = 1;
					num3 = 38;
					num = 48;
					num2 = 153;
					continue;
				case 343:
					num4 = 0;
					num3 = 13;
					num = 135;
					num2 = 122;
					continue;
				case 169:
				case 185:
					base.ParseGroupCode(groupcode, value);
					num5 = groupcode;
					num4 = 12;
					num3 = 37;
					num = 26;
					num2 = 78;
					continue;
				case 181:
					num3 = 29;
					num = 11;
					num2 = 234;
					continue;
				case 248:
					if (num5 != 230)
					{
						num2 = 68;
						continue;
					}
					ExtrusionDirection.Z = double.Parse(value);
					num4 = 13;
					num3 = 59;
					num = 19;
					num2 = 333;
					continue;
				case 13:
					return;
				case 189:
					num3 = 9;
					num = 75;
					num2 = 335;
					continue;
				case 16:
					num3 = 63;
					num = 2;
					num2 = 142;
					continue;
				case 3:
					num2 = 82;
					continue;
				case 209:
					num4 = 30;
					num3 = 47;
					num = 77;
					num2 = 99;
					continue;
				case 30:
					num = 144;
					num2 = 277;
					continue;
				case 364:
					num2 = 73;
					continue;
				case 143:
					num4 = 8;
					num3 = 69;
					num = 98;
					num2 = 47;
					continue;
				case 208:
				case 324:
					num = 72;
					num2 = 273;
					continue;
				case 290:
					num = 102;
					num2 = 218;
					continue;
				case 201:
					num4 = 22;
					num3 = 74;
					num = 54;
					num2 = 337;
					continue;
				case 207:
					return;
				case 2:
					num3 = 2;
					num = 35;
					num2 = 152;
					continue;
				case 322:
					return;
				case 0:
				case 6:
				case 14:
				case 15:
				case 20:
				case 23:
				case 24:
				case 25:
				case 26:
				case 29:
				case 34:
				case 36:
				case 38:
				case 39:
				case 41:
				case 47:
				case 48:
				case 50:
				case 53:
				case 54:
				case 58:
				case 59:
				case 63:
				case 65:
				case 71:
				case 77:
				case 78:
				case 79:
				case 80:
				case 86:
				case 87:
				case 93:
				case 94:
				case 95:
				case 96:
				case 98:
				case 99:
				case 104:
				case 109:
				case 110:
				case 114:
				case 115:
				case 117:
				case 121:
				case 122:
				case 123:
				case 126:
				case 128:
				case 130:
				case 131:
				case 132:
				case 138:
				case 139:
				case 141:
				case 142:
				case 147:
				case 150:
				case 151:
				case 152:
				case 153:
				case 158:
				case 159:
				case 161:
				case 163:
				case 164:
				case 165:
				case 167:
				case 171:
				case 172:
				case 173:
				case 176:
				case 178:
				case 179:
				case 180:
				case 183:
				case 187:
				case 188:
				case 191:
				case 194:
				case 195:
				case 196:
				case 197:
				case 199:
				case 203:
				case 204:
				case 205:
				case 206:
				case 210:
				case 213:
				case 215:
				case 216:
				case 218:
				case 219:
				case 221:
				case 222:
				case 225:
				case 226:
				case 228:
				case 231:
				case 233:
				case 234:
				case 236:
				case 239:
				case 241:
				case 242:
				case 243:
				case 249:
				case 250:
				case 251:
				case 256:
				case 257:
				case 258:
				case 262:
				case 263:
				case 265:
				case 266:
				case 270:
				case 272:
				case 273:
				case 274:
				case 275:
				case 276:
				case 277:
				case 279:
				case 281:
				case 282:
				case 283:
				case 284:
				case 285:
				case 287:
				case 288:
				case 291:
				case 293:
				case 301:
				case 302:
				case 306:
				case 307:
				case 308:
				case 310:
				case 311:
				case 312:
				case 313:
				case 314:
				case 315:
				case 316:
				case 317:
				case 319:
				case 320:
				case 321:
				case 323:
				case 326:
				case 327:
				case 328:
				case 329:
				case 330:
				case 333:
				case 335:
				case 337:
				case 339:
				case 341:
				case 342:
				case 344:
				case 346:
				case 348:
				case 349:
				case 350:
				case 351:
				case 352:
				case 353:
				case 354:
				case 356:
				case 358:
				case 360:
					num2 = 113;
					continue;
				case 113:
					num2 = num switch
					{
						108 => 357, 
						67 => 8, 
						143 => 362, 
						59 => 260, 
						55 => 363, 
						38 => 85, 
						37 => 106, 
						121 => 12, 
						144 => 125, 
						115 => 338, 
						129 => 174, 
						49 => 345, 
						167 => 240, 
						17 => 268, 
						152 => 253, 
						116 => 45, 
						28 => 347, 
						153 => 160, 
						131 => 90, 
						82 => 177, 
						113 => 144, 
						22 => 100, 
						12 => 157, 
						123 => 140, 
						139 => 264, 
						110 => 192, 
						72 => 169, 
						170 => 145, 
						64 => 101, 
						158 => 137, 
						99 => 18, 
						85 => 170, 
						76 => 304, 
						165 => 156, 
						142 => 107, 
						65 => 19, 
						166 => 201, 
						80 => 67, 
						122 => 184, 
						42 => 4, 
						70 => 359, 
						15 => 5, 
						19 => 318, 
						79 => 185, 
						130 => 297, 
						93 => 31, 
						43 => 62, 
						87 => 235, 
						90 => 254, 
						100 => 245, 
						40 => 57, 
						0 => 230, 
						136 => 168, 
						73 => 325, 
						57 => 91, 
						109 => 16, 
						140 => 76, 
						98 => 175, 
						77 => 136, 
						150 => 295, 
						31 => 21, 
						2 => 190, 
						138 => 189, 
						112 => 7, 
						35 => 332, 
						26 => 298, 
						44 => 294, 
						48 => 300, 
						58 => 43, 
						164 => 280, 
						124 => 202, 
						63 => 303, 
						159 => 292, 
						106 => 127, 
						128 => 51, 
						29 => 108, 
						11 => 229, 
						86 => 111, 
						171 => 135, 
						14 => 37, 
						71 => 60, 
						151 => 227, 
						169 => 27, 
						147 => 89, 
						145 => 75, 
						102 => 208, 
						120 => 200, 
						146 => 224, 
						52 => 46, 
						27 => 278, 
						47 => 149, 
						117 => 72, 
						51 => 286, 
						103 => 237, 
						6 => 1, 
						8 => 124, 
						62 => 112, 
						161 => 238, 
						78 => 116, 
						126 => 248, 
						141 => 13, 
						134 => 193, 
						154 => 17, 
						50 => 49, 
						7 => 299, 
						41 => 331, 
						75 => 355, 
						94 => 340, 
						68 => 181, 
						133 => 105, 
						23 => 2, 
						69 => 336, 
						89 => 83, 
						101 => 119, 
						160 => 289, 
						135 => 309, 
						4 => 211, 
						88 => 232, 
						20 => 52, 
						132 => 103, 
						1 => 148, 
						66 => 146, 
						10 => 97, 
						111 => 361, 
						3 => 40, 
						148 => 55, 
						172 => 102, 
						18 => 70, 
						119 => 44, 
						92 => 207, 
						105 => 223, 
						46 => 129, 
						96 => 322, 
						56 => 120, 
						32 => 182, 
						54 => 22, 
						24 => 92, 
						5 => 133, 
						157 => 56, 
						149 => 324, 
						53 => 259, 
						13 => 217, 
						16 => 61, 
						104 => 11, 
						39 => 28, 
						107 => 267, 
						156 => 296, 
						95 => 9, 
						34 => 244, 
						127 => 186, 
						163 => 166, 
						61 => 88, 
						21 => 220, 
						155 => 32, 
						45 => 42, 
						25 => 154, 
						9 => 118, 
						30 => 143, 
						137 => 74, 
						118 => 255, 
						74 => 271, 
						162 => 81, 
						36 => 269, 
						168 => 155, 
						33 => 252, 
						84 => 343, 
						81 => 247, 
						60 => 66, 
						91 => 209, 
						83 => 69, 
						125 => 64, 
						114 => 305, 
						97 => 162, 
						_ => 198, 
					};
					continue;
				case 168:
					num4 = 11;
					num3 = 23;
					num = 15;
					num2 = 131;
					continue;
				case 217:
					switch (num5)
					{
					case 41:
						DefaultEndWidth = double.Parse(value);
						num4 = 24;
						num3 = 64;
						num = 127;
						num2 = 71;
						break;
					case 40:
						DefaultStartWidth = double.Parse(value);
						num4 = 2;
						num3 = 41;
						num = 22;
						num2 = 356;
						break;
					default:
						num2 = 134;
						break;
					case 39:
						Thickness = double.Parse(value);
						num4 = 14;
						num3 = 0;
						num = 111;
						num2 = 173;
						break;
					}
					continue;
				case 232:
					num4 = 3;
					num3 = 54;
					num = 132;
					num2 = 183;
					continue;
				case 223:
					num4 = 10;
					num3 = 24;
					num = 27;
					num2 = 48;
					continue;
				case 56:
					num4 = 27;
					num3 = 18;
					num = 142;
					num2 = 138;
					continue;
				case 357:
					num3 = 25;
					num = 120;
					num2 = 263;
					continue;
				case 127:
					num4 = 31;
					num3 = 17;
					num = 28;
					num2 = 349;
					continue;
				case 33:
					num = 43;
					num2 = 282;
					continue;
				case 230:
					num4 = 16;
					num3 = 78;
					num = 67;
					num2 = 110;
					continue;
				case 255:
					return;
				case 73:
				case 198:
					num3 = 12;
					num = 9;
					num2 = 222;
					continue;
				case 155:
					return;
				case 51:
					num4 = 21;
					num3 = 61;
					num = 90;
					num2 = 312;
					continue;
				case 336:
					num3 = 53;
					num = 113;
					num2 = 283;
					continue;
				case 252:
					return;
				case 69:
					return;
				case 89:
					num3 = 77;
					num = 60;
					num2 = 314;
					continue;
				case 334:
					num = 69;
					num2 = 159;
					continue;
				}
				break;
			}
		}
	}
}
