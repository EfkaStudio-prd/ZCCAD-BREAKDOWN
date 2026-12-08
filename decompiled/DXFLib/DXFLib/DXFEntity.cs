using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace DXFLib;

public class DXFEntity
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string ᜀ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string ᜁ;

	private List<string> ᜂ = new List<string>();

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private bool ᜃ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string ᜄ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string ᜅ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int ᜆ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜇ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private bool ᜈ;

	private List<DXFEntity> ᜉ = new List<DXFEntity>();

	public string EntityType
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

	public string Handle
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

	public List<string> ClassHierarchy => ᜂ;

	public bool IsInPaperSpace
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

	public string LayerName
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

	public string LineType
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

	public int ColorNumber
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

	public double LineTypeScale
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

	public bool IsInvisible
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

	public virtual bool HasChildren => false;

	public List<DXFEntity> Children => ᜉ;

	public virtual void ParseGroupCode(int groupcode, string value)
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
			int num2 = 36;
			while (true)
			{
				switch (num2)
				{
				case 36:
					switch (num)
					{
					default:
						num2 = 143;
						continue;
					case 0:
						break;
					}
					goto case 143;
				case 200:
					num3 = 1;
					num4 = 42;
					num = 35;
					num2 = 186;
					continue;
				case 292:
					num3 = 29;
					num4 = 4;
					num = 149;
					num2 = 216;
					continue;
				case 150:
				case 248:
					num4 = 34;
					num = 117;
					num2 = 86;
					continue;
				case 293:
					num = 5;
					num2 = 17;
					continue;
				case 289:
					if (true)
					{
						num2 = 260;
						continue;
					}
					goto case 73;
				case 159:
					num3 = 30;
					num4 = 16;
					num = 110;
					num2 = 102;
					continue;
				case 93:
					return;
				case 241:
					num3 = 22;
					num4 = 71;
					num = 150;
					num2 = 31;
					continue;
				case 52:
					return;
				case 138:
					num = 67;
					num2 = 316;
					continue;
				case 385:
					num4 = 13;
					num = 89;
					num2 = 314;
					continue;
				case 58:
					num = 176;
					num2 = 228;
					continue;
				case 192:
					return;
				case 2:
				case 4:
				case 7:
				case 8:
				case 9:
				case 13:
				case 14:
				case 16:
				case 17:
				case 18:
				case 19:
				case 24:
				case 26:
				case 27:
				case 29:
				case 31:
				case 34:
				case 35:
				case 37:
				case 39:
				case 41:
				case 45:
				case 46:
				case 47:
				case 49:
				case 50:
				case 54:
				case 56:
				case 60:
				case 66:
				case 68:
				case 69:
				case 71:
				case 72:
				case 78:
				case 80:
				case 83:
				case 85:
				case 86:
				case 87:
				case 88:
				case 89:
				case 90:
				case 91:
				case 92:
				case 95:
				case 96:
				case 98:
				case 99:
				case 102:
				case 107:
				case 111:
				case 113:
				case 114:
				case 115:
				case 118:
				case 119:
				case 120:
				case 124:
				case 125:
				case 127:
				case 131:
				case 132:
				case 133:
				case 134:
				case 136:
				case 137:
				case 139:
				case 140:
				case 142:
				case 147:
				case 148:
				case 151:
				case 152:
				case 153:
				case 155:
				case 156:
				case 157:
				case 158:
				case 161:
				case 164:
				case 165:
				case 166:
				case 167:
				case 168:
				case 170:
				case 172:
				case 173:
				case 174:
				case 177:
				case 179:
				case 182:
				case 184:
				case 186:
				case 191:
				case 193:
				case 194:
				case 196:
				case 197:
				case 201:
				case 202:
				case 203:
				case 204:
				case 206:
				case 207:
				case 208:
				case 209:
				case 211:
				case 212:
				case 213:
				case 214:
				case 216:
				case 217:
				case 218:
				case 219:
				case 225:
				case 228:
				case 229:
				case 230:
				case 231:
				case 233:
				case 238:
				case 243:
				case 244:
				case 245:
				case 246:
				case 257:
				case 258:
				case 264:
				case 270:
				case 271:
				case 272:
				case 277:
				case 280:
				case 281:
				case 282:
				case 283:
				case 284:
				case 285:
				case 288:
				case 290:
				case 296:
				case 297:
				case 298:
				case 299:
				case 300:
				case 302:
				case 306:
				case 307:
				case 308:
				case 310:
				case 314:
				case 316:
				case 317:
				case 320:
				case 324:
				case 327:
				case 328:
				case 329:
				case 335:
				case 336:
				case 337:
				case 338:
				case 339:
				case 342:
				case 344:
				case 347:
				case 348:
				case 353:
				case 354:
				case 357:
				case 360:
				case 363:
				case 364:
				case 365:
				case 370:
				case 371:
				case 374:
				case 375:
				case 376:
				case 378:
				case 384:
					num2 = 226;
					continue;
				case 226:
					num2 = num switch
					{
						67 => 295, 
						90 => 117, 
						61 => 144, 
						96 => 109, 
						182 => 188, 
						180 => 322, 
						72 => 381, 
						12 => 242, 
						64 => 263, 
						85 => 223, 
						81 => 21, 
						111 => 289, 
						159 => 385, 
						40 => 341, 
						171 => 30, 
						19 => 276, 
						33 => 38, 
						126 => 116, 
						51 => 262, 
						77 => 321, 
						144 => 141, 
						129 => 93, 
						82 => 334, 
						119 => 349, 
						62 => 379, 
						87 => 377, 
						99 => 63, 
						164 => 110, 
						2 => 77, 
						135 => 52, 
						172 => 319, 
						91 => 171, 
						98 => 199, 
						63 => 11, 
						83 => 94, 
						70 => 40, 
						34 => 192, 
						42 => 361, 
						131 => 382, 
						177 => 351, 
						174 => 278, 
						60 => 135, 
						15 => 267, 
						8 => 105, 
						95 => 59, 
						25 => 343, 
						165 => 159, 
						69 => 163, 
						151 => 43, 
						56 => 65, 
						158 => 313, 
						58 => 259, 
						80 => 356, 
						55 => 129, 
						9 => 386, 
						43 => 275, 
						27 => 183, 
						155 => 325, 
						166 => 287, 
						167 => 292, 
						32 => 240, 
						127 => 160, 
						109 => 326, 
						163 => 130, 
						128 => 241, 
						106 => 198, 
						132 => 268, 
						37 => 51, 
						150 => 221, 
						175 => 0, 
						170 => 227, 
						149 => 123, 
						76 => 67, 
						10 => 303, 
						28 => 234, 
						84 => 180, 
						121 => 23, 
						133 => 269, 
						18 => 305, 
						5 => 346, 
						66 => 332, 
						117 => 318, 
						139 => 108, 
						36 => 210, 
						94 => 345, 
						17 => 6, 
						156 => 200, 
						68 => 5, 
						22 => 273, 
						173 => 189, 
						11 => 101, 
						178 => 373, 
						120 => 32, 
						4 => 323, 
						86 => 48, 
						112 => 81, 
						1 => 362, 
						45 => 279, 
						101 => 55, 
						13 => 3, 
						71 => 312, 
						176 => 220, 
						29 => 126, 
						154 => 70, 
						44 => 294, 
						79 => 236, 
						113 => 22, 
						140 => 232, 
						169 => 255, 
						49 => 185, 
						93 => 145, 
						97 => 311, 
						50 => 333, 
						143 => 366, 
						48 => 28, 
						88 => 97, 
						23 => 62, 
						75 => 10, 
						31 => 122, 
						57 => 368, 
						157 => 359, 
						152 => 73, 
						39 => 149, 
						14 => 112, 
						162 => 100, 
						122 => 222, 
						73 => 330, 
						26 => 286, 
						38 => 358, 
						137 => 205, 
						35 => 304, 
						136 => 309, 
						41 => 106, 
						92 => 61, 
						145 => 178, 
						104 => 175, 
						100 => 261, 
						59 => 176, 
						115 => 12, 
						142 => 253, 
						161 => 181, 
						146 => 215, 
						20 => 249, 
						52 => 250, 
						78 => 76, 
						102 => 380, 
						6 => 44, 
						181 => 154, 
						53 => 82, 
						30 => 79, 
						130 => 74, 
						110 => 372, 
						153 => 25, 
						24 => 235, 
						168 => 121, 
						16 => 369, 
						179 => 57, 
						108 => 266, 
						105 => 301, 
						65 => 146, 
						141 => 104, 
						134 => 315, 
						148 => 33, 
						160 => 252, 
						138 => 247, 
						46 => 103, 
						54 => 355, 
						116 => 383, 
						125 => 291, 
						114 => 254, 
						21 => 265, 
						107 => 75, 
						0 => 1, 
						7 => 162, 
						74 => 251, 
						47 => 42, 
						89 => 64, 
						123 => 350, 
						3 => 340, 
						118 => 128, 
						124 => 84, 
						103 => 53, 
						147 => 20, 
						_ => 150, 
					};
					continue;
				case 143:
					num2 = 248;
					continue;
				case 135:
					if (num5 != 60)
					{
						num2 = 239;
						continue;
					}
					IsInvisible = int.Parse(value) == 1;
					num3 = 27;
					num4 = 31;
					num = 75;
					num2 = 35;
					continue;
				case 171:
					num3 = 12;
					num4 = 68;
					num = 109;
					num2 = 375;
					continue;
				case 130:
					num3 = 28;
					num4 = 39;
					num = 98;
					num2 = 158;
					continue;
				case 12:
				case 22:
				case 44:
				case 59:
				case 84:
				case 100:
				case 103:
				case 112:
				case 117:
				case 128:
				case 141:
				case 162:
				case 178:
				case 185:
				case 234:
				case 261:
				case 266:
				case 267:
				case 294:
				case 303:
				case 309:
				case 315:
				case 319:
				case 322:
				case 334:
				case 345:
				case 350:
				case 355:
				case 358:
				case 359:
				case 366:
				case 368:
				case 380:
				case 383:
					num4 = 55;
					num = 131;
					num2 = 169;
					continue;
				case 169:
					if (1 == 0)
					{
					}
					goto case 2;
				case 341:
					num3 = 9;
					num4 = 51;
					num = 125;
					num2 = 111;
					continue;
				case 325:
					return;
				case 323:
					num3 = 31;
					num4 = 21;
					num = 50;
					num2 = 197;
					continue;
				case 160:
					switch (num4)
					{
					case 82:
						num = 21;
						num2 = 66;
						break;
					case 49:
						num = 37;
						num2 = 344;
						break;
					case 7:
						num = 14;
						num2 = 60;
						break;
					case 60:
						num = 119;
						num2 = 71;
						break;
					case 62:
						num = 66;
						num2 = 211;
						break;
					case 72:
						num = 77;
						num2 = 133;
						break;
					case 70:
						num = 115;
						num2 = 2;
						break;
					case 31:
						num = 44;
						num2 = 282;
						break;
					case 5:
						num = 54;
						num2 = 302;
						break;
					case 10:
						num = 152;
						num2 = 246;
						break;
					case 75:
						num = 128;
						num2 = 182;
						break;
					case 48:
						num = 82;
						num2 = 243;
						break;
					case 33:
						num = 28;
						num2 = 68;
						break;
					case 36:
						num = 96;
						num2 = 365;
						break;
					case 54:
						num = 165;
						num2 = 113;
						break;
					case 74:
						num = 94;
						num2 = 374;
						break;
					case 12:
						num = 136;
						num2 = 173;
						break;
					case 77:
						num = 91;
						num2 = 47;
						break;
					case 38:
						num = 71;
						num2 = 45;
						break;
					case 35:
						num = 60;
						num2 = 13;
						break;
					case 21:
						num = 49;
						num2 = 298;
						break;
					case 0:
						num = 86;
						num2 = 142;
						break;
					case 28:
						num = 73;
						num2 = 329;
						break;
					case 47:
						num = 4;
						num2 = 87;
						break;
					case 52:
						num = 100;
						num2 = 140;
						break;
					case 73:
						num = 1;
						num2 = 364;
						break;
					case 8:
						num = 113;
						num2 = 165;
						break;
					case 64:
						num = 156;
						num2 = 156;
						break;
					case 80:
						num = 40;
						num2 = 37;
						break;
					default:
						num2 = 331;
						break;
					case 32:
						num = 141;
						num2 = 119;
						break;
					case 3:
						num = 108;
						num2 = 153;
						break;
					case 29:
						num = 6;
						num2 = 127;
						break;
					case 39:
						num = 124;
						num2 = 95;
						break;
					case 16:
						num = 123;
						num2 = 78;
						break;
					case 81:
						num = 31;
						num2 = 125;
						break;
					case 23:
						num = 87;
						num2 = 170;
						break;
					case 1:
						num = 157;
						num2 = 284;
						break;
					case 76:
						num = 129;
						num2 = 29;
						break;
					case 65:
						num = 22;
						num2 = 24;
						break;
					case 41:
						num = 23;
						num2 = 212;
						break;
					case 19:
						num = 181;
						num2 = 99;
						break;
					case 78:
						num = 9;
						num2 = 172;
						break;
					case 58:
						num = 95;
						num2 = 214;
						break;
					case 27:
						num = 76;
						num2 = 179;
						break;
					case 15:
						num = 26;
						num2 = 137;
						break;
					case 79:
						num = 177;
						num2 = 118;
						break;
					case 68:
						num = 172;
						num2 = 152;
						break;
					case 45:
						num = 155;
						num2 = 177;
						break;
					case 4:
						num = 7;
						num2 = 39;
						break;
					case 40:
						num = 137;
						num2 = 270;
						break;
					case 67:
						num = 53;
						num2 = 85;
						break;
					case 69:
						num = 145;
						num2 = 98;
						break;
					case 51:
						num = 10;
						num2 = 206;
						break;
					case 26:
						num = 68;
						num2 = 124;
						break;
					case 37:
						num = 36;
						num2 = 384;
						break;
					case 44:
						num = 167;
						num2 = 41;
						break;
					case 57:
						num = 46;
						num2 = 209;
						break;
					case 50:
						num = 57;
						num2 = 371;
						break;
					case 24:
						num = 163;
						num2 = 88;
						break;
					case 6:
						num = 135;
						num2 = 120;
						break;
					case 17:
						num = 143;
						num2 = 336;
						break;
					case 25:
						num = 111;
						num2 = 217;
						break;
					case 11:
						num = 34;
						num2 = 107;
						break;
					case 71:
						num = 15;
						num2 = 9;
						break;
					case 42:
						num = 134;
						num2 = 342;
						break;
					case 63:
						num = 144;
						num2 = 297;
						break;
					case 34:
						num = 139;
						num2 = 168;
						break;
					case 30:
						num = 175;
						num2 = 96;
						break;
					case 14:
						num = 116;
						num2 = 233;
						break;
					case 13:
						num = 78;
						num2 = 271;
						break;
					case 59:
						num = 90;
						num2 = 147;
						break;
					case 61:
						num = 182;
						num2 = 207;
						break;
					case 55:
						num = 169;
						num2 = 308;
						break;
					case 22:
						num = 148;
						num2 = 90;
						break;
					case 9:
						num = 162;
						num2 = 378;
						break;
					case 18:
						num = 102;
						num2 = 229;
						break;
					case 20:
						num = 147;
						num2 = 89;
						break;
					case 2:
						num = 168;
						num2 = 19;
						break;
					case 66:
						num = 180;
						num2 = 288;
						break;
					case 43:
						num = 153;
						num2 = 26;
						break;
					case 56:
						num = 118;
						num2 = 50;
						break;
					case 46:
						num = 38;
						num2 = 328;
						break;
					case 53:
						num = 133;
						num2 = 357;
						break;
					}
					continue;
				case 176:
					num4 = 81;
					num = 52;
					num2 = 115;
					continue;
				case 286:
					num3 = 13;
					num4 = 70;
					num = 158;
					num2 = 4;
					continue;
				case 321:
					num3 = 24;
					num4 = 50;
					num = 160;
					num2 = 337;
					continue;
				case 256:
					num = 103;
					num2 = 69;
					continue;
				case 51:
					return;
				case 0:
					return;
				case 15:
					num = 81;
					num2 = 14;
					continue;
				case 67:
					if (num5 == 100)
					{
						ClassHierarchy.Add(value);
						num3 = 14;
						num4 = 74;
						num = 3;
						num2 = 174;
					}
					else
					{
						num2 = 274;
					}
					continue;
				case 55:
					num4 = 10;
					num = 48;
					num2 = 219;
					continue;
				case 269:
					return;
				case 332:
					switch (num5)
					{
					case 8:
						LayerName = value;
						num3 = 2;
						num4 = 18;
						num = 112;
						num2 = 244;
						break;
					default:
						num2 = 58;
						break;
					case 6:
						LineType = value;
						num3 = 26;
						num4 = 5;
						num = 69;
						num2 = 264;
						break;
					case 5:
						Handle = value;
						num3 = 18;
						num4 = 59;
						num = 179;
						num2 = 83;
						break;
					case 7:
						return;
					}
					continue;
				case 190:
					num = 132;
					num2 = 257;
					continue;
				case 295:
					num4 = 77;
					num = 24;
					num2 = 338;
					continue;
				case 273:
					if (num5 <= 48)
					{
						num2 = 138;
						continue;
					}
					num3 = 6;
					num4 = 12;
					num = 121;
					num2 = 7;
					continue;
				case 109:
					num3 = 25;
					num4 = 14;
					num = 43;
					num2 = 370;
					continue;
				case 48:
					if (num5 == 0)
					{
						EntityType = value;
						num3 = 23;
						num4 = 33;
						num = 0;
						num2 = 348;
					}
					else
					{
						num2 = 293;
					}
					continue;
				case 76:
					num3 = 10;
					num4 = 3;
					num = 61;
					num2 = 139;
					continue;
				case 362:
					return;
				case 110:
					num4 = 75;
					num2 = 195;
					continue;
				case 312:
					return;
				case 79:
				case 108:
					num = 120;
					num2 = 151;
					continue;
				case 188:
					num4 = 25;
					num = 64;
					num2 = 300;
					continue;
				case 237:
					num = 59;
					num2 = 91;
					continue;
				case 255:
					switch (num3)
					{
					case 11:
						num4 = 82;
						num = 83;
						num2 = 324;
						break;
					case 30:
						num4 = 72;
						num = 88;
						num2 = 258;
						break;
					case 6:
						num4 = 28;
						num = 146;
						num2 = 56;
						break;
					case 29:
						num4 = 35;
						num = 92;
						num2 = 296;
						break;
					case 4:
						num4 = 40;
						num = 170;
						num2 = 8;
						break;
					case 5:
						num4 = 2;
						num = 80;
						num2 = 281;
						break;
					case 13:
						num4 = 24;
						num = 2;
						num2 = 194;
						break;
					case 14:
						num4 = 53;
						num = 20;
						num2 = 80;
						break;
					case 9:
						num4 = 62;
						num = 174;
						num2 = 327;
						break;
					case 3:
						num4 = 64;
						num = 19;
						num2 = 155;
						break;
					case 27:
						num4 = 41;
						num = 166;
						num2 = 290;
						break;
					case 18:
						num4 = 32;
						num = 42;
						num2 = 320;
						break;
					case 21:
						num4 = 49;
						num = 56;
						num2 = 354;
						break;
					case 32:
						num4 = 26;
						num = 12;
						num2 = 360;
						break;
					case 8:
						num4 = 0;
						num = 17;
						num2 = 376;
						break;
					case 15:
						num4 = 23;
						num = 33;
						num2 = 347;
						break;
					case 26:
						num4 = 45;
						num = 65;
						num2 = 46;
						break;
					case 16:
						num4 = 11;
						num = 84;
						num2 = 299;
						break;
					case 19:
						num4 = 20;
						num = 161;
						num2 = 225;
						break;
					case 1:
						num4 = 47;
						num = 11;
						num2 = 230;
						break;
					case 23:
						num4 = 30;
						num = 93;
						num2 = 27;
						break;
					default:
						num2 = 256;
						break;
					case 33:
						num4 = 67;
						num = 16;
						num2 = 202;
						break;
					case 24:
						num4 = 80;
						num = 41;
						num2 = 132;
						break;
					case 0:
						num4 = 36;
						num = 178;
						num2 = 283;
						break;
					case 28:
						num4 = 6;
						num = 97;
						num2 = 164;
						break;
					case 2:
						num4 = 76;
						num = 85;
						num2 = 277;
						break;
					case 17:
						num4 = 65;
						num = 47;
						num2 = 49;
						break;
					case 22:
						num4 = 43;
						num = 25;
						num2 = 196;
						break;
					case 12:
						num4 = 78;
						num = 122;
						num2 = 307;
						break;
					case 20:
						num4 = 38;
						num = 106;
						num2 = 34;
						break;
					case 7:
						num4 = 73;
						num = 173;
						num2 = 363;
						break;
					case 31:
						num4 = 19;
						num = 63;
						num2 = 203;
						break;
					case 25:
						num4 = 27;
						num = 70;
						num2 = 238;
						break;
					case 10:
						num4 = 44;
						num = 72;
						num2 = 92;
						break;
					}
					continue;
				case 367:
					num = 159;
					num2 = 285;
					continue;
				case 122:
					num3 = 15;
					num4 = 56;
					num = 51;
					num2 = 213;
					continue;
				case 187:
					num = 74;
					num2 = 204;
					continue;
				case 62:
					return;
				case 25:
					num3 = 20;
					num4 = 69;
					num = 32;
					num2 = 310;
					continue;
				case 349:
					num3 = 3;
					num4 = 1;
					num = 154;
					num2 = 54;
					continue;
				case 195:
					num2 = 15;
					continue;
				case 330:
					if (num5 > 62)
					{
						num3 = 33;
						num4 = 52;
						num = 8;
						num2 = 114;
					}
					else
					{
						num2 = 367;
					}
					continue;
				case 205:
					if (num5 != 48)
					{
						num2 = 190;
						continue;
					}
					LineTypeScale = double.Parse(value);
					num3 = 21;
					num4 = 8;
					num = 140;
					num2 = 157;
					continue;
				case 32:
				case 33:
					num5 = groupcode;
					num3 = 17;
					num4 = 46;
					num = 79;
					num2 = 339;
					continue;
				case 260:
					num = 101;
					num2 = 136;
					continue;
				case 386:
					num3 = 8;
					num4 = 63;
					num = 126;
					num2 = 335;
					continue;
				case 154:
					if (num5 == 62)
					{
						ColorNumber = int.Parse(value);
						num3 = 16;
						num4 = 9;
						num = 171;
						num2 = 272;
					}
					else
					{
						num2 = 224;
					}
					continue;
				case 1:
				case 3:
				case 6:
				case 10:
				case 11:
				case 21:
				case 23:
				case 28:
				case 30:
				case 38:
				case 40:
				case 42:
				case 43:
				case 57:
				case 61:
				case 63:
				case 64:
				case 65:
				case 70:
				case 74:
				case 77:
				case 81:
				case 94:
				case 97:
				case 101:
				case 105:
				case 106:
				case 116:
				case 123:
				case 126:
				case 144:
				case 145:
				case 146:
				case 149:
				case 163:
				case 175:
				case 180:
				case 181:
				case 183:
				case 189:
				case 198:
				case 199:
				case 215:
				case 221:
				case 222:
				case 223:
				case 227:
				case 232:
				case 235:
				case 236:
				case 240:
				case 242:
				case 247:
				case 249:
				case 250:
				case 252:
				case 253:
				case 259:
				case 262:
				case 263:
				case 275:
				case 276:
				case 278:
				case 279:
				case 287:
				case 291:
				case 304:
				case 305:
				case 311:
				case 313:
				case 318:
				case 326:
				case 333:
				case 340:
				case 343:
				case 356:
				case 361:
				case 369:
				case 372:
				case 373:
				case 379:
				case 381:
				case 382:
					num = 127;
					num2 = 231;
					continue;
				case 75:
					num4 = 60;
					num = 13;
					num2 = 148;
					continue;
				case 220:
					num4 = 61;
					num = 142;
					num2 = 134;
					continue;
				case 351:
					num3 = 5;
					num4 = 29;
					num = 151;
					num2 = 317;
					continue;
				case 352:
					if (0 == 0)
					{
						goto case 15;
					}
					goto case 195;
				case 53:
					num4 = 22;
					num = 130;
					num2 = 245;
					continue;
				case 82:
					if (num5 == 67)
					{
						IsInPaperSpace = int.Parse(value) == 1;
						num3 = 19;
						num4 = 48;
						num = 99;
						num2 = 191;
					}
					else
					{
						num2 = 237;
					}
					continue;
				case 73:
				case 210:
					num3 = 32;
					num4 = 66;
					num = 18;
					num2 = 72;
					continue;
				case 224:
					num = 114;
					num2 = 166;
					continue;
				case 121:
					num = 105;
					num2 = 184;
					continue;
				case 265:
					num3 = 4;
					num4 = 7;
					num = 39;
					num2 = 306;
					continue;
				case 301:
					if (true)
					{
						num2 = 187;
						continue;
					}
					goto case 129;
				case 346:
					num4 = 54;
					num = 58;
					num2 = 131;
					continue;
				case 104:
					return;
				case 129:
				case 251:
					num3 = 7;
					num4 = 17;
					num = 62;
					num2 = 193;
					continue;
				case 239:
					num = 107;
					num2 = 18;
					continue;
				case 268:
					num4 = 15;
					num = 45;
					num2 = 208;
					continue;
				case 254:
					num4 = 79;
					num = 27;
					num2 = 353;
					continue;
				case 5:
					num3 = 11;
					num4 = 57;
					num = 104;
					num2 = 201;
					continue;
				case 274:
					num = 164;
					num2 = 167;
					continue;
				case 377:
					num3 = 0;
					num4 = 58;
					num = 29;
					num2 = 161;
					continue;
				case 20:
					return;
				case 331:
					num = 30;
					num2 = 16;
					continue;
				}
				break;
			}
		}
	}
}
