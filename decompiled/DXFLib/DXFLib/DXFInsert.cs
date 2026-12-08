using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace DXFLib;

[_173A("INSERT")]
public class DXFInsert : DXFEntity
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string ᜀ;

	private DXFPoint ᜁ = new DXFPoint();

	private DXFPoint ᜂ = new DXFPoint();

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? ᜃ;

	private DXFPoint ᜄ = new DXFPoint();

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

	public DXFPoint InsertionPoint => ᜁ;

	public DXFPoint Scaling => ᜂ;

	public double? RotationAngle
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

	public DXFPoint ExtrusionDirection => ᜄ;

	public override void ParseGroupCode(int groupcode, string value)
	{
		switch (0)
		{
		}
		int num4 = default;
		int num3 = default;
		int num5 = default;
		while (true)
		{
			int num = 0;
			int num2 = 128;
			while (true)
			{
				switch (num2)
				{
				case 128:
					switch (num)
					{
					default:
						num2 = 218;
						continue;
					case 0:
						break;
					}
					goto case 218;
				case 8:
					num4 = 22;
					num3 = 30;
					num = 48;
					num2 = 211;
					continue;
				case 92:
					num4 = 4;
					num3 = 45;
					num = 66;
					num2 = 94;
					continue;
				case 228:
					num4 = 11;
					num3 = 44;
					num = 23;
					num2 = 12;
					continue;
				case 13:
				case 44:
					num3 = 4;
					num = 37;
					num2 = 130;
					continue;
				case 214:
					num = 56;
					num2 = 83;
					continue;
				case 56:
					num4 = 15;
					num3 = 52;
					num = 133;
					num2 = 230;
					continue;
				case 111:
					num3 = 11;
					num = 22;
					num2 = 171;
					continue;
				case 246:
					num4 = 23;
					num3 = 10;
					num = 14;
					num2 = 216;
					continue;
				case 254:
					num2 = 158;
					continue;
				case 52:
					num4 = 14;
					num3 = 47;
					num = 84;
					num2 = 84;
					continue;
				case 136:
					num3 = 58;
					num = 33;
					num2 = 249;
					continue;
				case 281:
					if (true)
					{
						num2 = 16;
						continue;
					}
					goto case 13;
				case 141:
					return;
				case 197:
					num3 = 49;
					num = 82;
					num2 = 206;
					continue;
				case 28:
					if (num5 != 20)
					{
						num2 = 271;
						continue;
					}
					InsertionPoint.Y = double.Parse(value);
					num4 = 6;
					num3 = 32;
					num = 125;
					num2 = 122;
					continue;
				case 144:
					if (0 == 0)
					{
						goto case 254;
					}
					goto case 133;
				case 165:
					if (num5 <= 10)
					{
						num2 = 19;
						continue;
					}
					num4 = 18;
					num3 = 19;
					num = 114;
					num2 = 259;
					continue;
				case 134:
					return;
				case 74:
					if (num5 == 2)
					{
						BlockName = value;
						num4 = 1;
						num3 = 36;
						num = 36;
						num2 = 209;
					}
					else
					{
						num2 = 65;
					}
					continue;
				case 112:
					if (true)
					{
						num2 = 51;
						continue;
					}
					goto case 38;
				case 196:
					num3 = 26;
					num = 88;
					num2 = 135;
					continue;
				case 181:
				case 251:
					num = 53;
					num2 = 282;
					continue;
				case 180:
					num = 70;
					num2 = 162;
					continue;
				case 243:
					return;
				case 79:
					switch (num5)
					{
					case 43:
						Scaling.Z = double.Parse(value);
						num4 = 13;
						num3 = 53;
						num = 50;
						num2 = 217;
						break;
					case 41:
						Scaling.X = double.Parse(value);
						num4 = 12;
						num3 = 6;
						num = 115;
						num2 = 54;
						break;
					default:
						num2 = 86;
						break;
					case 42:
						Scaling.Y = double.Parse(value);
						num4 = 19;
						num3 = 35;
						num = 97;
						num2 = 24;
						break;
					}
					continue;
				case 16:
					num = 83;
					num2 = 265;
					continue;
				case 5:
					return;
				case 114:
					return;
				case 17:
				case 139:
					base.ParseGroupCode(groupcode, value);
					num5 = groupcode;
					num4 = 10;
					num3 = 42;
					num = 1;
					num2 = 175;
					continue;
				case 226:
					num4 = 9;
					num3 = 37;
					num = 73;
					num2 = 284;
					continue;
				case 19:
					num = 118;
					num2 = 71;
					continue;
				case 138:
					if (num5 == 10)
					{
						InsertionPoint.X = double.Parse(value);
						num4 = 17;
						num3 = 48;
						num = 102;
						num2 = 78;
					}
					else
					{
						num2 = 180;
					}
					continue;
				case 241:
					if (num5 == 30)
					{
						InsertionPoint.Z = double.Parse(value);
						num4 = 3;
						num3 = 56;
						num = 67;
						num2 = 104;
					}
					else
					{
						num2 = 35;
					}
					continue;
				case 227:
					num4 = 5;
					num3 = 43;
					num = 112;
					num2 = 27;
					continue;
				case 179:
					num3 = 9;
					num = 94;
					num2 = 167;
					continue;
				case 159:
					return;
				case 131:
					num4 = 20;
					num3 = 46;
					num = 44;
					num2 = 57;
					continue;
				case 240:
					num4 = 0;
					num3 = 18;
					num = 78;
					num2 = 118;
					continue;
				case 51:
					num = 95;
					num2 = 187;
					continue;
				case 30:
				case 39:
				case 40:
				case 81:
				case 85:
				case 109:
				case 125:
				case 142:
				case 150:
				case 160:
				case 170:
				case 172:
				case 189:
				case 192:
				case 195:
				case 200:
				case 222:
				case 233:
				case 235:
				case 247:
				case 250:
				case 256:
				case 267:
				case 285:
					num3 = 1;
					num = 26;
					num2 = 178;
					continue;
				case 4:
				case 7:
				case 10:
				case 12:
				case 14:
				case 15:
				case 20:
				case 21:
				case 22:
				case 24:
				case 25:
				case 27:
				case 31:
				case 32:
				case 36:
				case 37:
				case 43:
				case 46:
				case 48:
				case 49:
				case 53:
				case 54:
				case 55:
				case 57:
				case 58:
				case 59:
				case 60:
				case 61:
				case 62:
				case 63:
				case 64:
				case 66:
				case 67:
				case 70:
				case 71:
				case 72:
				case 75:
				case 76:
				case 78:
				case 80:
				case 82:
				case 83:
				case 84:
				case 87:
				case 88:
				case 89:
				case 90:
				case 94:
				case 96:
				case 97:
				case 99:
				case 100:
				case 101:
				case 104:
				case 105:
				case 113:
				case 115:
				case 116:
				case 118:
				case 122:
				case 127:
				case 129:
				case 130:
				case 132:
				case 135:
				case 140:
				case 143:
				case 145:
				case 146:
				case 147:
				case 148:
				case 151:
				case 153:
				case 156:
				case 161:
				case 162:
				case 164:
				case 166:
				case 167:
				case 168:
				case 171:
				case 173:
				case 175:
				case 176:
				case 178:
				case 182:
				case 185:
				case 186:
				case 187:
				case 188:
				case 190:
				case 191:
				case 193:
				case 199:
				case 205:
				case 206:
				case 207:
				case 209:
				case 210:
				case 211:
				case 213:
				case 216:
				case 217:
				case 220:
				case 223:
				case 230:
				case 231:
				case 232:
				case 236:
				case 238:
				case 239:
				case 242:
				case 245:
				case 248:
				case 249:
				case 253:
				case 257:
				case 259:
				case 261:
				case 262:
				case 263:
				case 265:
				case 266:
				case 268:
				case 269:
				case 270:
				case 272:
				case 273:
				case 275:
				case 276:
				case 277:
				case 282:
				case 283:
				case 284:
					num2 = 9;
					continue;
				case 9:
					num2 = num switch
					{
						3 => 181, 
						34 => 192, 
						95 => 203, 
						83 => 196, 
						44 => 221, 
						43 => 18, 
						57 => 237, 
						112 => 34, 
						126 => 93, 
						109 => 29, 
						90 => 50, 
						94 => 260, 
						73 => 212, 
						20 => 157, 
						49 => 42, 
						87 => 251, 
						60 => 170, 
						41 => 246, 
						17 => 224, 
						56 => 41, 
						33 => 107, 
						116 => 179, 
						67 => 23, 
						7 => 281, 
						69 => 141, 
						35 => 250, 
						62 => 28, 
						103 => 103, 
						61 => 81, 
						127 => 13, 
						106 => 165, 
						27 => 225, 
						99 => 38, 
						2 => 134, 
						91 => 278, 
						131 => 255, 
						8 => 74, 
						72 => 112, 
						85 => 73, 
						25 => 195, 
						71 => 106, 
						1 => 274, 
						29 => 172, 
						54 => 8, 
						98 => 26, 
						23 => 102, 
						75 => 169, 
						31 => 121, 
						14 => 47, 
						64 => 204, 
						18 => 267, 
						40 => 226, 
						45 => 197, 
						21 => 111, 
						52 => 200, 
						16 => 108, 
						117 => 244, 
						113 => 125, 
						65 => 149, 
						28 => 56, 
						13 => 109, 
						97 => 177, 
						122 => 243, 
						129 => 79, 
						119 => 44, 
						47 => 39, 
						37 => 110, 
						19 => 91, 
						55 => 163, 
						48 => 174, 
						53 => 17, 
						30 => 11, 
						84 => 154, 
						63 => 5, 
						77 => 40, 
						24 => 150, 
						121 => 160, 
						100 => 202, 
						15 => 6, 
						59 => 114, 
						36 => 234, 
						4 => 215, 
						39 => 117, 
						132 => 152, 
						102 => 69, 
						120 => 201, 
						10 => 138, 
						5 => 241, 
						104 => 184, 
						51 => 92, 
						92 => 98, 
						58 => 256, 
						66 => 258, 
						78 => 0, 
						9 => 159, 
						82 => 3, 
						128 => 124, 
						26 => 33, 
						130 => 155, 
						118 => 136, 
						81 => 228, 
						110 => 131, 
						101 => 189, 
						88 => 280, 
						111 => 222, 
						107 => 119, 
						93 => 30, 
						12 => 240, 
						11 => 227, 
						96 => 219, 
						114 => 126, 
						50 => 120, 
						76 => 233, 
						42 => 194, 
						38 => 229, 
						46 => 264, 
						133 => 208, 
						89 => 95, 
						86 => 235, 
						124 => 1, 
						6 => 252, 
						79 => 133, 
						115 => 77, 
						70 => 45, 
						22 => 198, 
						108 => 247, 
						68 => 183, 
						125 => 2, 
						105 => 142, 
						74 => 123, 
						0 => 85, 
						80 => 139, 
						32 => 285, 
						123 => 52, 
						_ => 68, 
					};
					continue;
				case 0:
				case 2:
				case 3:
				case 6:
				case 18:
				case 23:
				case 26:
				case 29:
				case 33:
				case 34:
				case 42:
				case 47:
				case 50:
				case 69:
				case 73:
				case 77:
				case 91:
				case 93:
				case 95:
				case 98:
				case 102:
				case 103:
				case 106:
				case 107:
				case 108:
				case 110:
				case 117:
				case 119:
				case 120:
				case 121:
				case 124:
				case 126:
				case 149:
				case 152:
				case 154:
				case 157:
				case 158:
				case 163:
				case 169:
				case 174:
				case 177:
				case 184:
				case 198:
				case 202:
				case 204:
				case 208:
				case 212:
				case 215:
				case 221:
				case 224:
				case 225:
				case 234:
				case 244:
				case 252:
				case 255:
				case 258:
				case 260:
				case 274:
				case 278:
				case 280:
					num = 42;
					num2 = 262;
					continue;
				case 155:
					num3 = 39;
					num = 90;
					num2 = 166;
					continue;
				case 35:
					num = 45;
					num2 = 213;
					continue;
				case 271:
					num = 116;
					num2 = 53;
					continue;
				case 194:
					switch (num3)
					{
					case 38:
						num = 77;
						num2 = 32;
						break;
					case 27:
						num = 124;
						num2 = 276;
						break;
					case 22:
						num = 63;
						num2 = 15;
						break;
					case 10:
						num = 105;
						num2 = 176;
						break;
					case 37:
						num = 25;
						num2 = 36;
						break;
					case 39:
						num = 51;
						num2 = 67;
						break;
					case 40:
						num = 2;
						num2 = 105;
						break;
					case 50:
						num = 113;
						num2 = 97;
						break;
					case 45:
						num = 111;
						num2 = 156;
						break;
					case 28:
						num = 5;
						num2 = 272;
						break;
					case 2:
						num = 54;
						num2 = 55;
						break;
					case 13:
						num = 74;
						num2 = 76;
						break;
					case 51:
						num = 9;
						num2 = 62;
						break;
					case 9:
						num = 40;
						num2 = 283;
						break;
					case 25:
						num = 68;
						num2 = 37;
						break;
					case 57:
						num = 96;
						num2 = 223;
						break;
					case 56:
						num = 29;
						num2 = 72;
						break;
					case 41:
						num = 87;
						num2 = 43;
						break;
					case 30:
						num = 0;
						num2 = 190;
						break;
					case 55:
						num = 123;
						num2 = 253;
						break;
					case 53:
						num = 121;
						num2 = 80;
						break;
					case 26:
						num = 119;
						num2 = 100;
						break;
					case 47:
						num = 47;
						num2 = 59;
						break;
					case 31:
						num = 28;
						num2 = 275;
						break;
					case 29:
						num = 120;
						num2 = 277;
						break;
					case 49:
						num = 30;
						num2 = 191;
						break;
					case 58:
						num = 110;
						num2 = 242;
						break;
					case 24:
						num = 10;
						num2 = 20;
						break;
					case 20:
						num = 106;
						num2 = 269;
						break;
					case 36:
						num = 86;
						num2 = 25;
						break;
					case 14:
						num = 8;
						num2 = 4;
						break;
					case 17:
						num = 59;
						num2 = 99;
						break;
					case 1:
						num = 46;
						num2 = 113;
						break;
					case 11:
						num = 41;
						num2 = 46;
						break;
					case 54:
						num = 7;
						num2 = 88;
						break;
					case 12:
						num = 62;
						num2 = 182;
						break;
					case 19:
						num = 52;
						num2 = 75;
						break;
					case 52:
						num = 32;
						num2 = 66;
						break;
					case 44:
						num = 93;
						num2 = 31;
						break;
					case 18:
						num = 61;
						num2 = 245;
						break;
					case 8:
						num = 24;
						num2 = 257;
						break;
					case 0:
						num = 81;
						num2 = 168;
						break;
					default:
						num2 = 137;
						break;
					case 32:
						num = 58;
						num2 = 82;
						break;
					case 34:
						num = 38;
						num2 = 147;
						break;
					case 5:
						num = 80;
						num2 = 101;
						break;
					case 21:
						num = 57;
						num2 = 205;
						break;
					case 15:
						num = 76;
						num2 = 207;
						break;
					case 59:
						num = 11;
						num2 = 173;
						break;
					case 23:
						num = 122;
						num2 = 7;
						break;
					case 3:
						num = 129;
						num2 = 140;
						break;
					case 35:
						num = 13;
						num2 = 87;
						break;
					case 46:
						num = 60;
						num2 = 63;
						break;
					case 33:
						num = 12;
						num2 = 188;
						break;
					case 16:
						num = 127;
						num2 = 61;
						break;
					case 48:
						num = 108;
						num2 = 10;
						break;
					case 42:
						num = 101;
						num2 = 266;
						break;
					case 6:
						num = 34;
						num2 = 146;
						break;
					case 43:
						num = 18;
						num2 = 210;
						break;
					case 4:
						num = 69;
						num2 = 153;
						break;
					case 7:
						num = 35;
						num2 = 115;
						break;
					}
					continue;
				case 264:
					switch (num4)
					{
					case 11:
						num3 = 3;
						num = 128;
						num2 = 261;
						break;
					case 9:
						num3 = 55;
						num = 20;
						num2 = 89;
						break;
					case 16:
						num3 = 24;
						num = 6;
						num2 = 58;
						break;
					case 17:
						num3 = 40;
						num = 89;
						num2 = 127;
						break;
					case 22:
						num3 = 0;
						num = 109;
						num2 = 60;
						break;
					case 5:
						num3 = 14;
						num = 126;
						num2 = 90;
						break;
					case 15:
						num3 = 34;
						num = 107;
						num2 = 193;
						break;
					case 0:
						num3 = 57;
						num = 98;
						if (true)
						{
						}
						num2 = 151;
						break;
					case 2:
						num3 = 2;
						num = 65;
						num2 = 145;
						break;
					case 1:
						num3 = 25;
						num = 100;
						num2 = 49;
						break;
					case 8:
						num3 = 28;
						num = 39;
						num2 = 14;
						break;
					case 10:
						num3 = 20;
						num = 131;
						num2 = 186;
						break;
					case 23:
						num3 = 31;
						num = 92;
						num2 = 238;
						break;
					case 3:
						num3 = 22;
						num = 49;
						num2 = 232;
						break;
					case 14:
						num3 = 21;
						num = 16;
						num2 = 148;
						break;
					case 19:
						num3 = 17;
						num = 103;
						num2 = 64;
						break;
					default:
						num2 = 214;
						break;
					case 20:
						num3 = 59;
						num = 104;
						num2 = 199;
						break;
					case 7:
						num = 72;
						num2 = 96;
						break;
					case 4:
						num3 = 29;
						num = 71;
						num2 = 231;
						break;
					case 13:
						num3 = 27;
						num = 85;
						num2 = 143;
						break;
					case 21:
						num3 = 13;
						num = 19;
						num2 = 22;
						break;
					case 6:
						num3 = 51;
						num = 43;
						num2 = 185;
						break;
					case 12:
						num3 = 54;
						num = 55;
						num2 = 48;
						break;
					case 18:
						num3 = 12;
						num = 132;
						num2 = 220;
						break;
					}
					continue;
				case 137:
					num = 3;
					num2 = 273;
					continue;
				case 229:
					num4 = 16;
					num3 = 15;
					num = 75;
					num2 = 132;
					continue;
				case 218:
					num2 = 279;
					continue;
				case 237:
					num4 = 8;
					num3 = 50;
					num = 91;
					num2 = 248;
					continue;
				case 1:
					return;
				case 219:
					num4 = 21;
					num3 = 7;
					num = 27;
					num2 = 164;
					continue;
				case 68:
				case 279:
					num3 = 41;
					num = 64;
					num2 = 21;
					continue;
				case 86:
					num = 130;
					num2 = 129;
					continue;
				case 45:
					num3 = 33;
					num = 31;
					num2 = 116;
					continue;
				case 201:
					num4 = 7;
					num3 = 38;
					num = 79;
					num2 = 239;
					continue;
				case 183:
					return;
				case 11:
					num4 = 2;
					num3 = 8;
					num = 4;
					num2 = 236;
					continue;
				case 41:
					num3 = 5;
					num = 15;
					num2 = 263;
					continue;
				case 123:
					return;
				case 65:
					num = 21;
					num2 = 270;
					continue;
				case 38:
				case 203:
					num3 = 23;
					num = 17;
					num2 = 268;
					continue;
				case 133:
					num2 = 254;
					continue;
				}
				break;
			}
		}
	}
}
