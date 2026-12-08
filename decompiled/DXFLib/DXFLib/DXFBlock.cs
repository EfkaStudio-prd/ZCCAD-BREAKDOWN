using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace DXFLib;

public class DXFBlock : DXFEntity
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string ᜀ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int ᜁ;

	private DXFPoint ᜂ = new DXFPoint();

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string ᜃ;

	public string BlockName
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

	public int BlockFlags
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

	public DXFPoint BasePoint => ᜂ;

	public string XRef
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
			int num2 = 197;
			while (true)
			{
				switch (num2)
				{
				case 197:
					switch (num)
					{
					default:
						num2 = 3;
						continue;
					case 0:
						break;
					}
					goto case 3;
				case 130:
					if (0 == 0)
					{
						goto case 253;
					}
					goto case 69;
				case 227:
					num = 91;
					num2 = 286;
					continue;
				case 213:
					switch (num3)
					{
					default:
						num2 = 59;
						break;
					case 63:
						num = 48;
						num2 = 82;
						break;
					case 4:
						num = 53;
						num2 = 276;
						break;
					case 19:
						num = 29;
						num2 = 238;
						break;
					case 36:
						num = 42;
						num2 = 211;
						break;
					case 57:
						num = 86;
						num2 = 16;
						break;
					case 17:
						num = 85;
						num2 = 237;
						break;
					case 8:
						num = 82;
						num2 = 26;
						break;
					case 0:
						num = 77;
						num2 = 230;
						break;
					case 20:
						num = 128;
						num2 = 41;
						break;
					case 6:
						num = 143;
						num2 = 161;
						break;
					case 12:
						num = 33;
						num2 = 215;
						break;
					case 51:
						num = 132;
						num2 = 263;
						break;
					case 26:
						num = 76;
						num2 = 275;
						break;
					case 37:
						num = 17;
						num2 = 92;
						break;
					case 40:
						num = 27;
						num2 = 244;
						break;
					case 42:
						num = 133;
						num2 = 125;
						break;
					case 29:
						num = 57;
						num2 = 52;
						break;
					case 64:
						if (true)
						{
						}
						num = 40;
						num2 = 293;
						break;
					case 27:
						num = 26;
						num2 = 40;
						break;
					case 45:
						num = 34;
						num2 = 6;
						break;
					case 56:
						num = 121;
						num2 = 269;
						break;
					case 18:
						num = 83;
						num2 = 153;
						break;
					case 2:
						num = 18;
						num2 = 89;
						break;
					case 52:
						num = 39;
						num2 = 241;
						break;
					case 33:
						num = 65;
						num2 = 33;
						break;
					case 23:
						num = 125;
						num2 = 101;
						break;
					case 1:
						num = 36;
						num2 = 250;
						break;
					case 13:
						num = 41;
						num2 = 43;
						break;
					case 5:
						num = 44;
						num2 = 302;
						break;
					case 38:
						num = 135;
						num2 = 274;
						break;
					case 43:
						num = 80;
						num2 = 249;
						break;
					case 3:
						num = 55;
						num2 = 139;
						break;
					case 25:
						num = 69;
						num2 = 31;
						break;
					case 41:
						num = 21;
						num2 = 190;
						break;
					case 50:
						num = 96;
						num2 = 144;
						break;
					case 39:
						num = 19;
						num2 = 234;
						break;
					case 14:
						num = 113;
						num2 = 199;
						break;
					case 24:
						num = 107;
						num2 = 107;
						break;
					case 48:
						num = 35;
						num2 = 55;
						break;
					case 53:
						num = 5;
						num2 = 147;
						break;
					case 46:
						num = 74;
						num2 = 273;
						break;
					case 16:
						num = 6;
						num2 = 113;
						break;
					case 34:
						num = 23;
						num2 = 51;
						break;
					case 60:
						num = 139;
						num2 = 21;
						break;
					case 59:
						num = 30;
						num2 = 221;
						break;
					case 11:
						num = 50;
						num2 = 261;
						break;
					case 44:
						num = 137;
						num2 = 109;
						break;
					case 28:
						num = 4;
						num2 = 93;
						break;
					case 32:
						num = 60;
						num2 = 158;
						break;
					case 35:
						num = 84;
						num2 = 169;
						break;
					case 9:
						num = 14;
						num2 = 94;
						break;
					case 10:
						num = 61;
						num2 = 131;
						break;
					case 30:
						num = 31;
						num2 = 247;
						break;
					case 31:
						num = 67;
						num2 = 154;
						break;
					case 54:
						num = 129;
						num2 = 75;
						break;
					case 49:
						num = 126;
						num2 = 135;
						break;
					case 7:
						num = 63;
						num2 = 87;
						break;
					case 47:
						num = 58;
						num2 = 267;
						break;
					case 21:
						num = 105;
						num2 = 289;
						break;
					case 22:
						num = 124;
						num2 = 185;
						break;
					case 15:
						num = 115;
						num2 = 114;
						break;
					case 62:
						num = 3;
						num2 = 175;
						break;
					case 55:
						num = 90;
						num2 = 11;
						break;
					case 61:
						num = 109;
						num2 = 177;
						break;
					case 58:
						num = 78;
						num2 = 266;
						break;
					}
					continue;
				case 84:
					if (num4 != 10)
					{
						num2 = 294;
						continue;
					}
					BasePoint.X = double.Parse(value);
					num5 = 13;
					num3 = 25;
					num = 68;
					num2 = 30;
					continue;
				case 235:
					num3 = 55;
					num = 100;
					num2 = 268;
					continue;
				case 305:
					num5 = 23;
					num3 = 53;
					num = 13;
					num2 = 265;
					continue;
				case 156:
					if (num4 != 30)
					{
						num2 = 128;
						continue;
					}
					ᜂ.Z = double.Parse(value);
					num5 = 8;
					num3 = 6;
					num = 45;
					num2 = 296;
					continue;
				case 258:
					num3 = 45;
					num = 70;
					num2 = 42;
					continue;
				case 59:
					num = 122;
					num2 = 78;
					continue;
				case 10:
				case 13:
				case 15:
				case 18:
				case 23:
				case 24:
				case 25:
				case 38:
				case 45:
				case 58:
				case 60:
				case 63:
				case 64:
				case 65:
				case 67:
				case 70:
				case 74:
				case 76:
				case 77:
				case 85:
				case 90:
				case 100:
				case 102:
				case 117:
				case 119:
				case 121:
				case 124:
				case 129:
				case 140:
				case 145:
				case 150:
				case 160:
				case 163:
				case 165:
				case 166:
				case 167:
				case 168:
				case 172:
				case 173:
				case 178:
				case 179:
				case 181:
				case 184:
				case 186:
				case 193:
				case 206:
				case 214:
				case 218:
				case 219:
				case 226:
				case 229:
				case 240:
				case 254:
				case 256:
				case 259:
				case 272:
				case 285:
				case 290:
				case 291:
				case 297:
				case 299:
				case 300:
				case 301:
				case 303:
				case 307:
					num = 46;
					num2 = 236;
					continue;
				case 271:
					num3 = 30;
					num = 110;
					num2 = 284;
					continue;
				case 47:
					num3 = 36;
					num = 116;
					num2 = 53;
					continue;
				case 162:
					num5 = 6;
					num3 = 64;
					num = 49;
					num2 = 228;
					continue;
				case 262:
					num3 = 8;
					num = 72;
					num2 = 216;
					continue;
				case 28:
					if (num4 != 70)
					{
						num2 = 105;
						continue;
					}
					BlockFlags = int.Parse(value);
					num5 = 16;
					num3 = 21;
					num = 56;
					num2 = 1;
					continue;
				case 37:
				case 108:
					num = 95;
					num2 = 255;
					continue;
				case 14:
					if (num4 != 20)
					{
						num2 = 183;
						continue;
					}
					ᜂ.Y = double.Parse(value);
					num5 = 0;
					num3 = 7;
					num = 2;
					num2 = 283;
					continue;
				case 195:
					num5 = 25;
					num3 = 16;
					num = 111;
					num2 = 83;
					continue;
				case 201:
					num5 = 17;
					num3 = 40;
					num = 93;
					num2 = 96;
					continue;
				case 253:
					num2 = 290;
					continue;
				case 191:
					return;
				case 180:
				case 222:
					base.ParseGroupCode(groupcode, value);
					num4 = groupcode;
					num5 = 15;
					num3 = 58;
					num = 15;
					num2 = 56;
					continue;
				case 49:
					num3 = 17;
					num = 87;
					num2 = 80;
					continue;
				case 54:
					return;
				case 19:
					num = 79;
					num2 = 134;
					continue;
				case 136:
					num5 = 18;
					num3 = 27;
					num = 117;
					num2 = 22;
					continue;
				case 4:
					num2 = 239;
					continue;
				case 182:
					switch (num5)
					{
					case 22:
						num3 = 41;
						num = 16;
						num2 = 112;
						break;
					case 25:
						num3 = 0;
						num = 54;
						num2 = 196;
						break;
					case 18:
						num3 = 4;
						num = 99;
						num2 = 231;
						break;
					case 24:
						num3 = 43;
						num = 37;
						num2 = 270;
						break;
					case 8:
						num3 = 44;
						num = 73;
						num2 = 32;
						break;
					case 21:
						num3 = 5;
						num = 127;
						num2 = 20;
						break;
					case 10:
						num3 = 49;
						num = 106;
						num2 = 62;
						break;
					case 15:
						num3 = 59;
						num = 98;
						num2 = 212;
						break;
					case 9:
						num3 = 18;
						num = 89;
						num2 = 110;
						break;
					case 0:
						num3 = 34;
						num = 104;
						num2 = 280;
						break;
					case 20:
						num3 = 56;
						num = 64;
						num2 = 95;
						break;
					default:
						num2 = 19;
						break;
					case 19:
						num3 = 35;
						num = 11;
						num2 = 17;
						break;
					case 13:
						num3 = 13;
						num = 138;
						num2 = 308;
						break;
					case 3:
						num3 = 29;
						num = 119;
						num2 = 164;
						break;
					case 16:
						num3 = 12;
						num = 1;
						num2 = 72;
						break;
					case 2:
						num3 = 50;
						num = 141;
						num2 = 115;
						break;
					case 23:
						num3 = 51;
						num = 92;
						num2 = 295;
						break;
					case 4:
						num3 = 10;
						num = 10;
						num2 = 103;
						break;
					case 5:
						num3 = 28;
						num = 142;
						num2 = 232;
						break;
					case 6:
						num3 = 31;
						num = 51;
						num2 = 277;
						break;
					case 11:
						num3 = 61;
						num = 0;
						num2 = 133;
						break;
					case 1:
						num3 = 63;
						num = 140;
						num2 = 220;
						break;
					case 7:
						num3 = 57;
						num = 101;
						num2 = 132;
						break;
					case 17:
						num3 = 20;
						num = 59;
						num2 = 278;
						break;
					case 14:
						num3 = 33;
						num = 47;
						num2 = 251;
						break;
					case 12:
						num3 = 15;
						num = 123;
						num2 = 104;
						break;
					}
					continue;
				case 183:
					num = 94;
					num2 = 39;
					continue;
				case 200:
					return;
				case 152:
					if (num4 <= 10)
					{
						num2 = 225;
						continue;
					}
					num5 = 4;
					num3 = 52;
					num = 71;
					num2 = 260;
					continue;
				case 29:
					num5 = 14;
					num3 = 37;
					num = 9;
					num2 = 304;
					continue;
				case 69:
					num2 = 253;
					continue;
				case 239:
					num = 120;
					num2 = 142;
					continue;
				case 203:
					if (false)
					{
						goto case 4;
					}
					goto case 288;
				case 248:
					num5 = 3;
					num3 = 60;
					num = 22;
					num2 = 242;
					continue;
				case 118:
					return;
				case 128:
					num = 38;
					num2 = 88;
					continue;
				case 187:
					num5 = 10;
					num3 = 62;
					num = 43;
					num2 = 50;
					continue;
				case 44:
					if (num4 == 1)
					{
						XRef = value;
						num5 = 20;
						num3 = 39;
						num = 25;
						num2 = 282;
					}
					else
					{
						num2 = 8;
					}
					continue;
				case 210:
					num5 = 7;
					num3 = 48;
					num = 131;
					num2 = 122;
					continue;
				case 46:
				case 233:
					num = 75;
					num2 = 68;
					continue;
				case 207:
					num5 = 24;
					num3 = 22;
					num = 24;
					num2 = 126;
					continue;
				case 208:
					num3 = 1;
					num = 130;
					num2 = 123;
					continue;
				case 159:
					num5 = 1;
					num3 = 14;
					num = 114;
					num2 = 57;
					continue;
				case 27:
					return;
				case 98:
					num5 = 9;
					num3 = 11;
					num = 144;
					num2 = 48;
					continue;
				case 8:
					num = 12;
					num2 = 281;
					continue;
				case 86:
					num5 = 19;
					num3 = 3;
					num = 28;
					num2 = 171;
					continue;
				case 149:
					num3 = 47;
					num = 136;
					num2 = 66;
					continue;
				case 146:
				case 155:
					num3 = 54;
					num = 20;
					num2 = 35;
					continue;
				case 9:
					num5 = 22;
					num3 = 32;
					num = 103;
					num2 = 245;
					continue;
				case 0:
				case 7:
				case 34:
				case 71:
				case 79:
				case 81:
				case 91:
				case 97:
				case 99:
				case 106:
				case 116:
				case 127:
				case 141:
				case 151:
				case 157:
				case 170:
				case 189:
				case 202:
				case 204:
				case 209:
				case 217:
				case 243:
				case 252:
				case 264:
				case 287:
				case 306:
					num3 = 42;
					num = 62;
					num2 = 143;
					continue;
				case 12:
					num3 = 38;
					num = 102;
					num2 = 61;
					continue;
				case 36:
					return;
				case 198:
					if (true)
					{
						num2 = 298;
						continue;
					}
					goto case 37;
				case 298:
					num = 97;
					num2 = 205;
					continue;
				case 1:
				case 2:
				case 5:
				case 6:
				case 11:
				case 16:
				case 17:
				case 20:
				case 21:
				case 22:
				case 26:
				case 30:
				case 31:
				case 32:
				case 33:
				case 35:
				case 39:
				case 40:
				case 41:
				case 42:
				case 43:
				case 48:
				case 50:
				case 51:
				case 52:
				case 53:
				case 55:
				case 56:
				case 57:
				case 61:
				case 62:
				case 66:
				case 68:
				case 72:
				case 75:
				case 78:
				case 80:
				case 82:
				case 83:
				case 87:
				case 88:
				case 89:
				case 92:
				case 93:
				case 94:
				case 95:
				case 96:
				case 101:
				case 103:
				case 104:
				case 107:
				case 109:
				case 110:
				case 112:
				case 113:
				case 114:
				case 115:
				case 120:
				case 122:
				case 123:
				case 125:
				case 126:
				case 131:
				case 132:
				case 133:
				case 134:
				case 135:
				case 137:
				case 139:
				case 142:
				case 143:
				case 144:
				case 147:
				case 153:
				case 154:
				case 158:
				case 161:
				case 164:
				case 169:
				case 171:
				case 175:
				case 176:
				case 177:
				case 185:
				case 188:
				case 190:
				case 192:
				case 196:
				case 199:
				case 205:
				case 211:
				case 212:
				case 215:
				case 216:
				case 220:
				case 221:
				case 224:
				case 228:
				case 230:
				case 231:
				case 232:
				case 234:
				case 236:
				case 237:
				case 238:
				case 241:
				case 242:
				case 244:
				case 245:
				case 246:
				case 247:
				case 249:
				case 250:
				case 251:
				case 255:
				case 257:
				case 260:
				case 261:
				case 263:
				case 265:
				case 266:
				case 267:
				case 268:
				case 269:
				case 270:
				case 273:
				case 274:
				case 275:
				case 276:
				case 277:
				case 278:
				case 279:
				case 280:
				case 281:
				case 282:
				case 283:
				case 284:
				case 286:
				case 289:
				case 293:
				case 295:
				case 296:
				case 302:
				case 304:
				case 308:
					num2 = 174;
					continue;
				case 174:
					num2 = num switch
					{
						82 => 180, 
						32 => 208, 
						36 => 98, 
						0 => 285, 
						15 => 85, 
						46 => 213, 
						57 => 84, 
						118 => 226, 
						88 => 297, 
						126 => 156, 
						42 => 210, 
						134 => 300, 
						83 => 9, 
						123 => 145, 
						3 => 243, 
						107 => 306, 
						66 => 69, 
						114 => 15, 
						10 => 259, 
						113 => 97, 
						108 => 25, 
						71 => 186, 
						38 => 235, 
						14 => 287, 
						106 => 166, 
						97 => 37, 
						77 => 86, 
						58 => 136, 
						17 => 204, 
						65 => 28, 
						67 => 159, 
						102 => 60, 
						61 => 14, 
						56 => 229, 
						54 => 168, 
						63 => 81, 
						18 => 4, 
						40 => 157, 
						48 => 191, 
						110 => 206, 
						116 => 121, 
						129 => 46, 
						25 => 219, 
						103 => 165, 
						143 => 71, 
						37 => 65, 
						33 => 54, 
						89 => 100, 
						44 => 148, 
						101 => 117, 
						99 => 184, 
						133 => 182, 
						8 => 149, 
						105 => 34, 
						132 => 248, 
						35 => 116, 
						122 => 233, 
						2 => 172, 
						86 => 194, 
						115 => 200, 
						30 => 152, 
						27 => 127, 
						139 => 252, 
						7 => 193, 
						136 => 13, 
						52 => 76, 
						26 => 99, 
						91 => 258, 
						79 => 262, 
						104 => 63, 
						47 => 218, 
						127 => 214, 
						144 => 23, 
						140 => 90, 
						1 => 124, 
						9 => 102, 
						69 => 217, 
						125 => 209, 
						74 => 203, 
						12 => 49, 
						100 => 254, 
						117 => 24, 
						128 => 118, 
						51 => 179, 
						50 => 7, 
						112 => 271, 
						39 => 151, 
						16 => 150, 
						21 => 44, 
						93 => 38, 
						22 => 10, 
						70 => 74, 
						6 => 79, 
						85 => 73, 
						95 => 29, 
						60 => 91, 
						34 => 138, 
						78 => 0, 
						53 => 201, 
						4 => 305, 
						124 => 264, 
						68 => 299, 
						13 => 301, 
						92 => 291, 
						81 => 108, 
						87 => 181, 
						45 => 163, 
						5 => 170, 
						43 => 45, 
						41 => 27, 
						55 => 189, 
						111 => 178, 
						64 => 140, 
						31 => 162, 
						72 => 70, 
						135 => 288, 
						119 => 272, 
						90 => 195, 
						24 => 256, 
						120 => 12, 
						23 => 36, 
						84 => 198, 
						141 => 167, 
						19 => 202, 
						62 => 303, 
						138 => 67, 
						73 => 129, 
						75 => 222, 
						11 => 173, 
						142 => 77, 
						59 => 18, 
						137 => 292, 
						131 => 160, 
						96 => 207, 
						49 => 307, 
						109 => 187, 
						121 => 111, 
						29 => 106, 
						94 => 47, 
						28 => 58, 
						20 => 64, 
						130 => 119, 
						80 => 223, 
						98 => 240, 
						76 => 141, 
						_ => 146, 
					};
					continue;
				case 288:
					num5 = 2;
					num3 = 24;
					num = 52;
					num2 = 279;
					continue;
				case 225:
					num = 32;
					num2 = 192;
					continue;
				case 73:
					num5 = 21;
					num3 = 9;
					num = 88;
					num2 = 2;
					continue;
				case 292:
					return;
				case 138:
					num5 = 5;
					num3 = 23;
					num = 134;
					num2 = 120;
					continue;
				case 3:
					num2 = 155;
					continue;
				case 111:
					return;
				case 105:
					num = 8;
					num2 = 224;
					continue;
				case 294:
					num = 112;
					num2 = 188;
					continue;
				case 194:
					num5 = 11;
					num3 = 19;
					num = 118;
					num2 = 137;
					continue;
				case 223:
					if ((uint)(num4 - 2) <= 1u)
					{
						BlockName = value;
						num5 = 12;
						num3 = 26;
						num = 7;
						num2 = 176;
					}
					else
					{
						num2 = 227;
					}
					continue;
				case 148:
					num3 = 2;
					num = 108;
					num2 = 5;
					continue;
				}
				break;
			}
		}
	}
}
