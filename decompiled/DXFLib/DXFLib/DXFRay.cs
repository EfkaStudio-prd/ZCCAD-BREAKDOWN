namespace DXFLib;

[_173A("RAY")]
public class DXFRay : DXFEntity
{
	private DXFPoint ᜀ = new DXFPoint();

	private DXFPoint ᜁ = new DXFPoint();

	public DXFPoint Start => ᜀ;

	public DXFPoint Direction => ᜁ;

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
			int num2 = 183;
			while (true)
			{
				switch (num2)
				{
				case 183:
					switch (num)
					{
					default:
						num2 = 15;
						continue;
					case 0:
						break;
					}
					goto case 15;
				case 39:
					if (0 == 0)
					{
						goto case 278;
					}
					goto case 32;
				case 77:
					num = 76;
					num2 = 130;
					continue;
				case 110:
					switch (num3)
					{
					default:
						num2 = 305;
						break;
					case 11:
						num = 114;
						num2 = 119;
						break;
					case 21:
						num = 91;
						num2 = 275;
						break;
					case 46:
						num = 107;
						num2 = 258;
						break;
					case 48:
						num = 130;
						num2 = 296;
						break;
					case 8:
						num = 14;
						num2 = 266;
						break;
					case 4:
						num = 100;
						num2 = 201;
						break;
					case 27:
						num = 120;
						num2 = 30;
						break;
					case 35:
						num = 129;
						num2 = 178;
						break;
					case 49:
						num = 48;
						num2 = 260;
						break;
					case 50:
						num = 29;
						num2 = 161;
						break;
					case 28:
						num = 102;
						num2 = 196;
						break;
					case 14:
						num = 28;
						num2 = 225;
						break;
					case 57:
						num = 135;
						num2 = 264;
						break;
					case 16:
						num = 9;
						num2 = 197;
						break;
					case 64:
						num = 13;
						num2 = 257;
						break;
					case 24:
						num = 126;
						num2 = 159;
						break;
					case 55:
						num = 105;
						num2 = 74;
						break;
					case 2:
						if (true)
						{
						}
						num = 62;
						num2 = 142;
						break;
					case 63:
						num = 41;
						num2 = 16;
						break;
					case 37:
						num = 45;
						num2 = 292;
						break;
					case 36:
						num = 61;
						num2 = 100;
						break;
					case 40:
						num = 86;
						num2 = 80;
						break;
					case 12:
						num = 88;
						num2 = 141;
						break;
					case 54:
						num = 36;
						num2 = 213;
						break;
					case 20:
						num = 99;
						num2 = 34;
						break;
					case 42:
						num = 116;
						num2 = 128;
						break;
					case 25:
						num = 119;
						num2 = 152;
						break;
					case 33:
						num = 143;
						num2 = 89;
						break;
					case 10:
						num = 108;
						num2 = 234;
						break;
					case 34:
						num = 30;
						num2 = 250;
						break;
					case 38:
						num = 93;
						num2 = 182;
						break;
					case 26:
						num = 25;
						num2 = 9;
						break;
					case 22:
						num = 72;
						num2 = 144;
						break;
					case 39:
						num = 141;
						num2 = 124;
						break;
					case 45:
						num = 2;
						num2 = 177;
						break;
					case 58:
						num = 60;
						num2 = 103;
						break;
					case 6:
						num = 138;
						num2 = 79;
						break;
					case 56:
						num = 104;
						num2 = 298;
						break;
					case 43:
						num = 27;
						num2 = 237;
						break;
					case 51:
						num = 32;
						num2 = 228;
						break;
					case 60:
						num = 33;
						num2 = 208;
						break;
					case 32:
						num = 106;
						num2 = 227;
						break;
					case 18:
						num = 110;
						num2 = 49;
						break;
					case 62:
						num = 75;
						num2 = 294;
						break;
					case 47:
						num = 98;
						num2 = 28;
						break;
					case 1:
						num = 35;
						num2 = 90;
						break;
					case 61:
						num = 117;
						num2 = 112;
						break;
					case 41:
						num = 142;
						num2 = 52;
						break;
					case 3:
						num = 43;
						num2 = 171;
						break;
					case 15:
						num = 51;
						num2 = 270;
						break;
					case 29:
						num = 85;
						num2 = 274;
						break;
					case 30:
						num = 3;
						num2 = 46;
						break;
					case 13:
						num = 58;
						num2 = 50;
						break;
					case 7:
						num = 115;
						num2 = 269;
						break;
					case 53:
						num = 10;
						num2 = 38;
						break;
					case 19:
						num = 118;
						num2 = 35;
						break;
					case 9:
						num = 92;
						num2 = 220;
						break;
					case 17:
						num = 11;
						num2 = 84;
						break;
					case 52:
						num = 55;
						num2 = 68;
						break;
					case 23:
						num = 44;
						num2 = 170;
						break;
					case 5:
						num = 24;
						num2 = 192;
						break;
					case 31:
						num = 144;
						num2 = 111;
						break;
					case 0:
						num = 68;
						num2 = 307;
						break;
					case 44:
						num = 113;
						num2 = 140;
						break;
					case 59:
						num = 22;
						num2 = 255;
						break;
					}
					continue;
				case 209:
					if (num4 != 20)
					{
						num2 = 239;
						continue;
					}
					Start.Y = double.Parse(value);
					num5 = 1;
					num3 = 52;
					num = 83;
					num2 = 153;
					continue;
				case 283:
					num3 = 0;
					num = 123;
					num2 = 244;
					continue;
				case 94:
					num5 = 21;
					num3 = 51;
					num = 69;
					num2 = 211;
					continue;
				case 187:
					if (num4 != 30)
					{
						num2 = 259;
						continue;
					}
					Start.Z = double.Parse(value);
					num5 = 25;
					num3 = 58;
					num = 12;
					num2 = 31;
					continue;
				case 186:
					num3 = 37;
					num = 67;
					num2 = 21;
					continue;
				case 305:
					num = 47;
					num2 = 75;
					continue;
				case 1:
				case 2:
				case 5:
				case 7:
				case 8:
				case 12:
				case 18:
				case 19:
				case 22:
				case 23:
				case 27:
				case 37:
				case 41:
				case 42:
				case 47:
				case 53:
				case 54:
				case 55:
				case 57:
				case 59:
				case 60:
				case 65:
				case 69:
				case 85:
				case 87:
				case 107:
				case 120:
				case 138:
				case 139:
				case 148:
				case 149:
				case 155:
				case 156:
				case 158:
				case 163:
				case 169:
				case 173:
				case 181:
				case 190:
				case 191:
				case 193:
				case 203:
				case 206:
				case 212:
				case 217:
				case 219:
				case 221:
				case 222:
				case 224:
				case 231:
				case 232:
				case 233:
				case 241:
				case 243:
				case 246:
				case 247:
				case 253:
				case 262:
				case 263:
				case 265:
				case 273:
				case 277:
				case 279:
				case 285:
				case 308:
					num = 50;
					num2 = 194;
					continue;
				case 91:
					num3 = 13;
					num = 95;
					num2 = 157;
					continue;
				case 254:
					num3 = 48;
					num = 64;
					num2 = 95;
					continue;
				case 25:
					num5 = 22;
					num3 = 2;
					num = 136;
					num2 = 189;
					continue;
				case 102:
					num3 = 27;
					num = 53;
					num2 = 167;
					continue;
				case 11:
					if (num4 != 31)
					{
						num2 = 115;
						continue;
					}
					Direction.Z = double.Parse(value);
					num5 = 10;
					num3 = 50;
					num = 18;
					num2 = 137;
					continue;
				case 62:
				case 184:
					num = 63;
					num2 = 10;
					continue;
				case 300:
					if (num4 != 21)
					{
						num2 = 185;
						continue;
					}
					Direction.Y = double.Parse(value);
					num5 = 2;
					num3 = 9;
					num = 34;
					num2 = 168;
					continue;
				case 245:
					num5 = 11;
					num3 = 32;
					num = 31;
					num2 = 98;
					continue;
				case 81:
					num5 = 16;
					num3 = 64;
					num = 97;
					num2 = 199;
					continue;
				case 278:
					num2 = 22;
					continue;
				case 154:
					return;
				case 6:
				case 29:
					base.ParseGroupCode(groupcode, value);
					num4 = groupcode;
					num5 = 3;
					num3 = 59;
					num = 80;
					num2 = 202;
					continue;
				case 174:
					num3 = 4;
					num = 39;
					num2 = 284;
					continue;
				case 131:
					return;
				case 135:
					num = 125;
					num2 = 252;
					continue;
				case 297:
					num5 = 24;
					num3 = 63;
					num = 57;
					num2 = 188;
					continue;
				case 73:
					num2 = 281;
					continue;
				case 64:
					switch (num5)
					{
					case 8:
						num3 = 39;
						num = 42;
						num2 = 215;
						break;
					case 11:
						num3 = 35;
						num = 66;
						num2 = 136;
						break;
					case 24:
						num3 = 21;
						num = 37;
						num2 = 261;
						break;
					case 17:
						num3 = 38;
						num = 21;
						num2 = 172;
						break;
					case 10:
						num3 = 61;
						num = 8;
						num2 = 122;
						break;
					case 7:
						num3 = 10;
						num = 109;
						num2 = 76;
						break;
					case 20:
						num3 = 19;
						num = 74;
						num2 = 293;
						break;
					case 3:
						num3 = 47;
						num = 90;
						num2 = 276;
						break;
					case 0:
						num3 = 40;
						num = 26;
						num2 = 195;
						break;
					case 2:
						num3 = 18;
						num = 103;
						num2 = 164;
						break;
					case 25:
						num3 = 36;
						num = 133;
						num2 = 40;
						break;
					default:
						num2 = 135;
						break;
					case 5:
						num3 = 15;
						num = 73;
						num2 = 226;
						break;
					case 19:
						num3 = 33;
						num = 4;
						num2 = 78;
						break;
					case 12:
						num3 = 55;
						num = 139;
						num2 = 230;
						break;
					case 1:
						num3 = 28;
						num = 131;
						num2 = 58;
						break;
					case 4:
						num3 = 45;
						num = 137;
						num2 = 218;
						break;
					case 21:
						num3 = 14;
						num = 79;
						num2 = 20;
						break;
					case 15:
						num3 = 30;
						num = 96;
						num2 = 175;
						break;
					case 18:
						num3 = 41;
						num = 124;
						num2 = 248;
						break;
					case 22:
						num3 = 7;
						num = 59;
						num2 = 236;
						break;
					case 9:
						num3 = 44;
						num = 128;
						num2 = 14;
						break;
					case 23:
						num3 = 11;
						num = 20;
						num2 = 272;
						break;
					case 13:
						num3 = 8;
						num = 127;
						num2 = 44;
						break;
					case 16:
						num3 = 49;
						num = 140;
						num2 = 151;
						break;
					case 6:
						num3 = 20;
						num = 70;
						num2 = 176;
						break;
					case 14:
						num3 = 5;
						num = 112;
						num2 = 165;
						break;
					}
					continue;
				case 185:
					num = 40;
					num2 = 291;
					continue;
				case 162:
					return;
				case 210:
					if (num4 <= 20)
					{
						num2 = 33;
						continue;
					}
					num5 = 15;
					num3 = 54;
					num = 16;
					num2 = 146;
					continue;
				case 92:
					num5 = 6;
					num3 = 16;
					num = 77;
					num2 = 200;
					continue;
				case 32:
					num2 = 278;
					continue;
				case 281:
					num = 89;
					num2 = 240;
					continue;
				case 147:
					if (false)
					{
						goto case 73;
					}
					goto case 117;
				case 127:
					num5 = 12;
					num3 = 62;
					num = 1;
					num2 = 104;
					continue;
				case 145:
					return;
				case 259:
					num = 15;
					num2 = 63;
					continue;
				case 108:
					num5 = 20;
					num3 = 31;
					num = 19;
					num2 = 180;
					continue;
				case 118:
					if (num4 == 10)
					{
						Start.X = double.Parse(value);
						num5 = 14;
						num3 = 57;
						num = 134;
						num2 = 101;
					}
					else
					{
						num2 = 45;
					}
					continue;
				case 113:
					num5 = 13;
					num3 = 43;
					num = 132;
					num2 = 290;
					continue;
				case 17:
				case 143:
					num = 5;
					num2 = 24;
					continue;
				case 129:
					num5 = 17;
					num3 = 23;
					num = 101;
					num2 = 132;
					continue;
				case 99:
					num3 = 25;
					num = 54;
					num2 = 238;
					continue;
				case 302:
					num5 = 23;
					num3 = 6;
					num = 71;
					num2 = 242;
					continue;
				case 223:
					return;
				case 286:
					num5 = 0;
					num3 = 1;
					num = 94;
					num2 = 288;
					continue;
				case 45:
					num = 81;
					num2 = 126;
					continue;
				case 26:
					num5 = 5;
					num3 = 26;
					num = 56;
					num2 = 88;
					continue;
				case 116:
					num3 = 17;
					num = 17;
					num2 = 36;
					continue;
				case 97:
				case 251:
					num3 = 53;
					num = 111;
					num2 = 4;
					continue;
				case 106:
					num5 = 8;
					num3 = 3;
					num = 82;
					num2 = 96;
					continue;
				case 0:
				case 3:
				case 43:
				case 48:
				case 51:
				case 61:
				case 66:
				case 71:
				case 93:
				case 109:
				case 114:
				case 121:
				case 123:
				case 125:
				case 134:
				case 166:
				case 179:
				case 204:
				case 214:
				case 229:
				case 267:
				case 268:
				case 282:
				case 287:
				case 303:
				case 306:
					num3 = 24;
					num = 122;
					num2 = 72;
					continue;
				case 295:
					num3 = 34;
					num = 0;
					num2 = 56;
					continue;
				case 82:
					return;
				case 70:
					if (true)
					{
						num2 = 67;
						continue;
					}
					goto case 62;
				case 67:
					num = 38;
					num2 = 216;
					continue;
				case 4:
				case 9:
				case 10:
				case 13:
				case 14:
				case 16:
				case 20:
				case 21:
				case 24:
				case 28:
				case 30:
				case 31:
				case 34:
				case 35:
				case 36:
				case 38:
				case 40:
				case 44:
				case 46:
				case 49:
				case 50:
				case 52:
				case 56:
				case 58:
				case 63:
				case 68:
				case 72:
				case 74:
				case 75:
				case 76:
				case 78:
				case 79:
				case 80:
				case 84:
				case 86:
				case 88:
				case 89:
				case 90:
				case 95:
				case 96:
				case 98:
				case 100:
				case 101:
				case 103:
				case 104:
				case 105:
				case 111:
				case 112:
				case 119:
				case 122:
				case 124:
				case 126:
				case 128:
				case 130:
				case 132:
				case 133:
				case 136:
				case 137:
				case 140:
				case 141:
				case 142:
				case 144:
				case 146:
				case 150:
				case 151:
				case 152:
				case 153:
				case 157:
				case 159:
				case 160:
				case 161:
				case 164:
				case 165:
				case 167:
				case 168:
				case 170:
				case 171:
				case 172:
				case 175:
				case 176:
				case 177:
				case 178:
				case 180:
				case 182:
				case 188:
				case 189:
				case 192:
				case 194:
				case 195:
				case 196:
				case 197:
				case 198:
				case 199:
				case 200:
				case 201:
				case 202:
				case 208:
				case 211:
				case 213:
				case 215:
				case 216:
				case 218:
				case 220:
				case 225:
				case 226:
				case 227:
				case 228:
				case 230:
				case 234:
				case 235:
				case 236:
				case 237:
				case 238:
				case 240:
				case 242:
				case 244:
				case 248:
				case 250:
				case 252:
				case 255:
				case 256:
				case 257:
				case 258:
				case 260:
				case 261:
				case 264:
				case 266:
				case 269:
				case 270:
				case 272:
				case 274:
				case 275:
				case 276:
				case 284:
				case 288:
				case 289:
				case 290:
				case 291:
				case 292:
				case 293:
				case 294:
				case 296:
				case 298:
				case 299:
				case 307:
					num2 = 271;
					continue;
				case 271:
					num2 = num switch
					{
						120 => 29, 
						7 => 99, 
						119 => 286, 
						128 => 193, 
						80 => 221, 
						50 => 110, 
						105 => 209, 
						78 => 262, 
						23 => 53, 
						118 => 187, 
						130 => 113, 
						84 => 243, 
						86 => 106, 
						112 => 27, 
						144 => 125, 
						104 => 214, 
						49 => 32, 
						71 => 47, 
						96 => 138, 
						138 => 229, 
						52 => 23, 
						16 => 203, 
						15 => 283, 
						85 => 93, 
						74 => 65, 
						38 => 184, 
						129 => 26, 
						11 => 297, 
						9 => 306, 
						99 => 11, 
						115 => 302, 
						0 => 148, 
						3 => 300, 
						83 => 60, 
						66 => 54, 
						92 => 71, 
						88 => 73, 
						62 => 48, 
						114 => 154, 
						95 => 277, 
						64 => 57, 
						10 => 17, 
						12 => 41, 
						82 => 156, 
						29 => 109, 
						21 => 169, 
						102 => 131, 
						26 => 190, 
						108 => 304, 
						127 => 69, 
						37 => 37, 
						126 => 64, 
						46 => 116, 
						55 => 0, 
						28 => 127, 
						27 => 61, 
						47 => 143, 
						34 => 191, 
						14 => 83, 
						24 => 162, 
						98 => 210, 
						13 => 287, 
						75 => 166, 
						134 => 87, 
						17 => 217, 
						65 => 263, 
						41 => 134, 
						76 => 186, 
						125 => 102, 
						103 => 173, 
						70 => 212, 
						109 => 7, 
						94 => 253, 
						20 => 12, 
						131 => 158, 
						77 => 120, 
						72 => 303, 
						116 => 43, 
						33 => 147, 
						81 => 174, 
						123 => 224, 
						57 => 2, 
						48 => 145, 
						59 => 265, 
						35 => 121, 
						6 => 91, 
						36 => 268, 
						42 => 279, 
						141 => 118, 
						97 => 59, 
						1 => 85, 
						67 => 285, 
						106 => 282, 
						100 => 280, 
						63 => 92, 
						43 => 179, 
						45 => 249, 
						22 => 66, 
						91 => 81, 
						142 => 94, 
						44 => 51, 
						121 => 107, 
						69 => 155, 
						79 => 247, 
						87 => 62, 
						39 => 206, 
						18 => 273, 
						32 => 123, 
						19 => 231, 
						143 => 223, 
						25 => 267, 
						31 => 163, 
						133 => 233, 
						58 => 25, 
						53 => 55, 
						30 => 117, 
						139 => 219, 
						68 => 245, 
						101 => 1, 
						89 => 295, 
						110 => 82, 
						51 => 70, 
						137 => 241, 
						60 => 114, 
						122 => 139, 
						4 => 246, 
						8 => 8, 
						5 => 6, 
						73 => 5, 
						124 => 232, 
						140 => 42, 
						117 => 205, 
						132 => 19, 
						2 => 129, 
						136 => 149, 
						113 => 108, 
						61 => 301, 
						107 => 204, 
						40 => 254, 
						56 => 308, 
						111 => 181, 
						54 => 18, 
						93 => 207, 
						90 => 222, 
						135 => 3, 
						_ => 97, 
					};
					continue;
				case 117:
					num5 = 4;
					num3 = 56;
					num = 65;
					num2 = 105;
					continue;
				case 33:
					num = 7;
					num2 = 160;
					continue;
				case 280:
					num5 = 7;
					num3 = 29;
					num = 23;
					num2 = 299;
					continue;
				case 205:
					return;
				case 249:
					num5 = 18;
					num3 = 42;
					num = 84;
					num2 = 235;
					continue;
				case 15:
					num2 = 251;
					continue;
				case 301:
					return;
				case 115:
					num = 46;
					num2 = 289;
					continue;
				case 239:
					num = 6;
					num2 = 150;
					continue;
				case 83:
					num5 = 9;
					num3 = 46;
					num = 78;
					num2 = 256;
					continue;
				case 207:
					if (num4 == 11)
					{
						Direction.X = double.Parse(value);
						num5 = 19;
						num3 = 22;
						num = 121;
						num2 = 198;
					}
					else
					{
						num2 = 77;
					}
					continue;
				case 304:
					num3 = 12;
					num = 52;
					num2 = 86;
					continue;
				}
				break;
			}
		}
	}
}
