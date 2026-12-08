namespace DXFLib;

[_173A("SOLID")]
public class DXFSolid : DXFEntity
{
	private DXFPoint ᜀ = new DXFPoint();

	private DXFPoint[] ᜁ = new DXFPoint[4]
	{
		new DXFPoint(),
		new DXFPoint(),
		new DXFPoint(),
		new DXFPoint()
	};

	public DXFPoint ExtrusionDirection => ᜀ;

	public DXFPoint[] Corners => ᜁ;

	public override void ParseGroupCode(int groupcode, string value)
	{
		switch (0)
		{
		}
		int num5 = default;
		int num4 = default;
		int num8 = default;
		int num7 = default;
		int num6 = default;
		bool flag = default;
		while (true)
		{
			int num = 0;
			int num2 = 236;
			while (true)
			{
				int num3;
				switch (num2)
				{
				case 236:
					switch (num)
					{
					default:
						num2 = 79;
						continue;
					case 0:
						break;
					}
					goto case 79;
				case 5:
					if (groupcode >= 10)
					{
						num2 = 150;
						continue;
					}
					num5 = 22;
					num4 = 39;
					num = 31;
					num2 = 66;
					continue;
				case 56:
					num3 = ((groupcode <= 33) ? 1 : 0);
					goto IL_0c10;
				case 3:
				case 237:
					num4 = 0;
					num = 103;
					num2 = 159;
					continue;
				case 2:
				case 16:
				case 24:
				case 26:
				case 27:
				case 30:
				case 34:
				case 46:
				case 52:
				case 55:
				case 57:
				case 59:
				case 71:
				case 90:
				case 92:
				case 100:
				case 101:
				case 102:
				case 104:
				case 110:
				case 113:
				case 115:
				case 126:
				case 131:
				case 133:
				case 140:
				case 142:
				case 144:
				case 151:
				case 158:
				case 162:
				case 170:
				case 171:
				case 178:
				case 180:
				case 185:
				case 187:
				case 188:
				case 191:
				case 193:
				case 198:
				case 215:
				case 226:
				case 228:
				case 231:
				case 239:
				case 244:
				case 248:
				case 251:
				case 254:
				case 255:
				case 258:
				case 262:
				case 269:
				case 273:
				case 279:
				case 281:
				case 286:
				case 289:
				case 293:
				case 294:
				case 299:
				case 300:
				case 301:
					num = 33;
					num2 = 69;
					continue;
				case 305:
					num = 6;
					num2 = 230;
					continue;
				case 307:
					num = 68;
					num2 = 118;
					continue;
				case 116:
					num4 = 10;
					num = 41;
					num2 = 246;
					continue;
				case 105:
					num4 = 25;
					num = 52;
					num2 = 120;
					continue;
				case 186:
				{
					num8 = groupcode % 10;
					int num9 = groupcode / 10;
					int num10 = num9;
					num7 = num10;
					num5 = 13;
					num4 = 45;
					num = 66;
					num2 = 267;
					continue;
				}
				case 40:
					num5 = 2;
					num4 = 44;
					num = 65;
					num2 = 302;
					continue;
				case 39:
					num4 = 35;
					num = 113;
					num2 = 183;
					continue;
				case 13:
					num = 38;
					num2 = 285;
					continue;
				case 238:
					num = 131;
					num2 = 0;
					continue;
				case 83:
					num = 15;
					num2 = 280;
					continue;
				case 97:
					num6 = groupcode;
					num5 = 4;
					num4 = 2;
					num = 14;
					num2 = 222;
					continue;
				case 50:
					num5 = 7;
					num4 = 20;
					num = 114;
					num2 = 264;
					continue;
				case 67:
				case 117:
					base.ParseGroupCode(groupcode, value);
					num5 = 6;
					num4 = 18;
					num = 79;
					num2 = 196;
					continue;
				case 0:
				case 6:
				case 7:
				case 8:
				case 10:
				case 11:
				case 12:
				case 14:
				case 15:
				case 17:
				case 18:
				case 19:
				case 22:
				case 23:
				case 25:
				case 28:
				case 32:
				case 35:
				case 37:
				case 38:
				case 41:
				case 45:
				case 49:
				case 53:
				case 54:
				case 60:
				case 61:
				case 64:
				case 66:
				case 68:
				case 69:
				case 72:
				case 75:
				case 78:
				case 81:
				case 85:
				case 87:
				case 88:
				case 89:
				case 91:
				case 93:
				case 94:
				case 95:
				case 96:
				case 103:
				case 107:
				case 109:
				case 118:
				case 120:
				case 121:
				case 122:
				case 123:
				case 124:
				case 125:
				case 129:
				case 130:
				case 132:
				case 134:
				case 137:
				case 138:
				case 139:
				case 145:
				case 147:
				case 148:
				case 149:
				case 153:
				case 154:
				case 155:
				case 157:
				case 159:
				case 160:
				case 161:
				case 164:
				case 165:
				case 166:
				case 172:
				case 173:
				case 174:
				case 175:
				case 176:
				case 177:
				case 181:
				case 182:
				case 183:
				case 184:
				case 190:
				case 192:
				case 195:
				case 196:
				case 197:
				case 199:
				case 200:
				case 202:
				case 203:
				case 205:
				case 209:
				case 210:
				case 211:
				case 212:
				case 214:
				case 216:
				case 218:
				case 219:
				case 220:
				case 221:
				case 222:
				case 223:
				case 224:
				case 225:
				case 229:
				case 230:
				case 233:
				case 235:
				case 240:
				case 241:
				case 246:
				case 247:
				case 252:
				case 256:
				case 257:
				case 259:
				case 260:
				case 264:
				case 267:
				case 268:
				case 270:
				case 271:
				case 274:
				case 278:
				case 280:
				case 282:
				case 284:
				case 285:
				case 287:
				case 288:
				case 290:
				case 291:
				case 292:
				case 295:
				case 296:
				case 302:
				case 303:
				case 304:
				case 306:
				case 309:
					num2 = 65;
					continue;
				case 65:
					num2 = num switch
					{
						91 => 5, 
						42 => 277, 
						136 => 273, 
						0 => 43, 
						37 => 56, 
						96 => 294, 
						38 => 206, 
						125 => 248, 
						62 => 117, 
						10 => 254, 
						89 => 76, 
						22 => 158, 
						121 => 71, 
						30 => 198, 
						64 => 115, 
						87 => 255, 
						71 => 127, 
						86 => 171, 
						122 => 40, 
						24 => 180, 
						65 => 188, 
						6 => 297, 
						101 => 47, 
						19 => 21, 
						15 => 116, 
						11 => 215, 
						79 => 162, 
						139 => 55, 
						94 => 253, 
						46 => 57, 
						105 => 249, 
						123 => 111, 
						70 => 298, 
						141 => 239, 
						143 => 293, 
						8 => 163, 
						4 => 86, 
						97 => 231, 
						41 => 126, 
						102 => 62, 
						53 => 9, 
						84 => 283, 
						3 => 301, 
						104 => 146, 
						66 => 34, 
						51 => 97, 
						92 => 286, 
						81 => 242, 
						14 => 24, 
						110 => 299, 
						57 => 119, 
						69 => 27, 
						108 => 141, 
						43 => 106, 
						54 => 186, 
						9 => 144, 
						78 => 112, 
						99 => 258, 
						17 => 187, 
						68 => 204, 
						138 => 262, 
						2 => 243, 
						134 => 305, 
						106 => 113, 
						109 => 104, 
						13 => 207, 
						100 => 133, 
						40 => 272, 
						75 => 42, 
						88 => 308, 
						131 => 168, 
						23 => 167, 
						137 => 50, 
						127 => 265, 
						27 => 194, 
						33 => 143, 
						49 => 152, 
						31 => 281, 
						133 => 30, 
						21 => 4, 
						82 => 73, 
						1 => 29, 
						26 => 275, 
						103 => 250, 
						117 => 26, 
						32 => 263, 
						52 => 251, 
						83 => 179, 
						120 => 84, 
						25 => 234, 
						7 => 135, 
						129 => 92, 
						132 => 98, 
						77 => 228, 
						119 => 36, 
						107 => 44, 
						76 => 269, 
						114 => 46, 
						47 => 170, 
						124 => 208, 
						12 => 52, 
						118 => 300, 
						73 => 193, 
						113 => 226, 
						50 => 178, 
						111 => 201, 
						140 => 185, 
						20 => 114, 
						55 => 99, 
						59 => 169, 
						130 => 151, 
						112 => 77, 
						29 => 142, 
						44 => 67, 
						74 => 105, 
						144 => 100, 
						126 => 101, 
						116 => 276, 
						18 => 128, 
						5 => 33, 
						142 => 2, 
						85 => 108, 
						45 => 39, 
						61 => 140, 
						39 => 1, 
						34 => 58, 
						48 => 244, 
						63 => 82, 
						93 => 289, 
						90 => 70, 
						128 => 59, 
						36 => 63, 
						135 => 189, 
						60 => 131, 
						35 => 110, 
						72 => 90, 
						67 => 48, 
						95 => 279, 
						115 => 191, 
						80 => 74, 
						28 => 261, 
						58 => 213, 
						56 => 16, 
						98 => 102, 
						16 => 80, 
						_ => 237, 
					};
					continue;
				case 79:
					num2 = 3;
					continue;
				case 141:
					num4 = 57;
					num = 76;
					num2 = 165;
					continue;
				case 9:
					switch (num7)
					{
					case 3:
						Corners[num8].Z = double.Parse(value);
						num5 = 9;
						num4 = 16;
						num = 126;
						num2 = 145;
						break;
					default:
						num2 = 238;
						break;
					case 2:
						Corners[num8].Y = double.Parse(value);
						num5 = 21;
						num4 = 23;
						num = 125;
						num2 = 37;
						break;
					case 1:
						Corners[num8].X = double.Parse(value);
						num5 = 24;
						num4 = 14;
						num = 139;
						num2 = 95;
						break;
					}
					continue;
				case 36:
					num4 = 49;
					num = 121;
					if (true)
					{
					}
					num2 = 190;
					continue;
				case 179:
					num5 = 15;
					num4 = 26;
					num2 = 31;
					continue;
				case 146:
					if (num6 != 230)
					{
						num2 = 266;
						continue;
					}
					ExtrusionDirection.Z = double.Parse(value);
					num5 = 12;
					num4 = 17;
					num = 117;
					num2 = 91;
					continue;
				case 242:
					switch (num5)
					{
					case 3:
						num4 = 30;
						num = 30;
						num2 = 38;
						break;
					case 22:
						num4 = 46;
						num = 69;
						num2 = 175;
						break;
					case 23:
						num4 = 32;
						num = 106;
						num2 = 172;
						break;
					case 11:
						num4 = 27;
						num = 142;
						num2 = 214;
						break;
					case 21:
						num4 = 31;
						num = 100;
						num2 = 173;
						break;
					case 10:
						num4 = 9;
						num = 99;
						num2 = 259;
						break;
					case 18:
						num4 = 36;
						num = 3;
						num2 = 103;
						break;
					case 12:
						num4 = 56;
						num = 12;
						num2 = 123;
						break;
					default:
						num2 = 83;
						break;
					case 9:
						num4 = 40;
						num = 143;
						num2 = 132;
						break;
					case 0:
						num4 = 50;
						num = 141;
						num2 = 161;
						break;
					case 17:
						num4 = 29;
						num = 95;
						num2 = 49;
						break;
					case 15:
						num4 = 62;
						num = 133;
						num2 = 87;
						break;
					case 4:
						num4 = 19;
						num = 138;
						num2 = 155;
						break;
					case 20:
						num4 = 47;
						num = 29;
						num2 = 153;
						break;
					case 19:
						num4 = 53;
						num = 46;
						num2 = 218;
						break;
					case 13:
						num4 = 43;
						num = 77;
						num2 = 134;
						break;
					case 14:
						num4 = 61;
						num = 17;
						num2 = 93;
						break;
					case 1:
						num4 = 38;
						num = 109;
						num2 = 176;
						break;
					case 2:
						num4 = 1;
						num = 22;
						num2 = 268;
						break;
					case 7:
						num4 = 54;
						num = 24;
						num2 = 177;
						break;
					case 16:
						num4 = 51;
						num = 11;
						num2 = 8;
						break;
					case 8:
						num4 = 41;
						num = 144;
						num2 = 6;
						break;
					case 5:
						num4 = 55;
						num = 48;
						num2 = 121;
						break;
					case 24:
						num4 = 21;
						num = 97;
						num2 = 160;
						break;
					case 6:
						num4 = 58;
						num = 9;
						num2 = 288;
						break;
					}
					continue;
				case 58:
					num5 = 11;
					num4 = 6;
					num = 129;
					num2 = 109;
					continue;
				case 227:
					num = 45;
					num2 = 296;
					continue;
				case 63:
					num4 = 5;
					num = 61;
					num2 = 81;
					continue;
				case 112:
					num5 = 5;
					num4 = 59;
					num = 47;
					num2 = 205;
					continue;
				case 106:
					if (num6 != 210)
					{
						num2 = 232;
						continue;
					}
					ExtrusionDirection.X = double.Parse(value);
					num5 = 16;
					num4 = 42;
					num = 98;
					num2 = 19;
					continue;
				case 207:
					return;
				case 265:
					num5 = 23;
					num4 = 13;
					num = 60;
					num2 = 122;
					continue;
				case 42:
					return;
				case 167:
					num4 = 33;
					num = 115;
					num2 = 130;
					continue;
				case 208:
					num5 = 10;
					num4 = 52;
					num = 128;
					num2 = 138;
					continue;
				case 143:
					switch (num4)
					{
					case 52:
						num = 85;
						num2 = 241;
						break;
					case 15:
						num = 124;
						num2 = 147;
						break;
					case 12:
						num = 135;
						num2 = 18;
						break;
					case 44:
						num = 101;
						num2 = 148;
						break;
					case 14:
						num = 90;
						num2 = 157;
						break;
					case 13:
						num = 70;
						num2 = 53;
						break;
					case 62:
						num = 1;
						num2 = 14;
						break;
					case 35:
						num = 127;
						num2 = 68;
						break;
					case 60:
						num = 27;
						num2 = 209;
						break;
					case 40:
						num = 4;
						num2 = 75;
						break;
					case 43:
						num = 53;
						num2 = 45;
						break;
					case 57:
						num = 42;
						num2 = 28;
						break;
					case 6:
						num = 102;
						num2 = 10;
						break;
					case 5:
						num = 62;
						num2 = 166;
						break;
					case 4:
						num = 132;
						num2 = 89;
						break;
					case 30:
						num = 37;
						num2 = 149;
						break;
					case 27:
						num = 75;
						num2 = 292;
						break;
					case 1:
						num = 84;
						num2 = 137;
						break;
					case 28:
						num = 26;
						num2 = 17;
						break;
					case 38:
						num = 116;
						num2 = 94;
						break;
					case 58:
						num = 91;
						num2 = 223;
						break;
					case 36:
						num = 13;
						num2 = 260;
						break;
					case 0:
						num = 36;
						num2 = 224;
						break;
					case 55:
						num = 104;
						num2 = 220;
						break;
					case 2:
						num = 5;
						num2 = 60;
						break;
					case 39:
						num = 112;
						num2 = 257;
						break;
					case 63:
						num = 119;
						num2 = 125;
						break;
					case 33:
						num = 107;
						num2 = 284;
						break;
					case 16:
						num = 88;
						num2 = 184;
						break;
					case 22:
						num = 7;
						num2 = 7;
						break;
					case 20:
						num = 57;
						num2 = 15;
						break;
					case 9:
						num = 34;
						num2 = 41;
						break;
					case 32:
						num = 54;
						num2 = 225;
						break;
					case 53:
						num = 83;
						num2 = 278;
						break;
					case 21:
						num = 28;
						num2 = 309;
						break;
					case 37:
						num = 81;
						num2 = 192;
						break;
					case 31:
						num = 21;
						num2 = 211;
						break;
					case 34:
						num = 19;
						num2 = 221;
						break;
					default:
						num2 = 13;
						break;
					case 8:
						num = 137;
						num2 = 271;
						break;
					case 54:
						num = 16;
						num2 = 174;
						break;
					case 10:
						num = 44;
						num2 = 195;
						break;
					case 50:
						num = 78;
						num2 = 88;
						break;
					case 48:
						num = 49;
						num2 = 203;
						break;
					case 51:
						num = 67;
						num2 = 202;
						break;
					case 45:
						num = 40;
						num2 = 216;
						break;
					case 26:
						num = 80;
						num2 = 303;
						break;
					case 29:
						num = 122;
						num2 = 54;
						break;
					case 24:
						num = 120;
						num2 = 181;
						break;
					case 42:
						num = 8;
						num2 = 64;
						break;
					case 41:
						num = 94;
						num2 = 306;
						break;
					case 7:
						num = 123;
						num2 = 304;
						break;
					case 49:
						num = 82;
						num2 = 182;
						break;
					case 46:
						num = 58;
						num2 = 290;
						break;
					case 17:
						num = 2;
						num2 = 210;
						break;
					case 56:
						num = 63;
						num2 = 291;
						break;
					case 61:
						num = 20;
						num2 = 154;
						break;
					case 18:
						num = 105;
						num2 = 256;
						break;
					case 25:
						num = 55;
						num2 = 124;
						break;
					case 3:
						num = 59;
						num2 = 235;
						break;
					case 59:
						num = 18;
						num2 = 247;
						break;
					case 11:
						num = 25;
						num2 = 229;
						break;
					case 47:
						num = 51;
						num2 = 35;
						break;
					case 19:
						num = 43;
						num2 = 199;
						break;
					case 23:
						num = 89;
						num2 = 219;
						break;
					}
					continue;
				case 217:
					num = 134;
					num2 = 287;
					continue;
				case 29:
					if (num6 != 220)
					{
						num2 = 307;
						continue;
					}
					ExtrusionDirection.Y = double.Parse(value);
					num5 = 18;
					num4 = 7;
					num = 10;
					num2 = 282;
					continue;
				case 275:
					switch (num5)
					{
					case 0:
						break;
					default:
						num2 = 245;
						continue;
					}
					goto case 63;
				case 168:
					num4 = 63;
					num = 118;
					num2 = 274;
					continue;
				case 250:
					switch (num4)
					{
					default:
						num2 = 51;
						continue;
					case 0:
						break;
					}
					goto case 1;
				case 263:
					if (0 == 0)
					{
						goto case 305;
					}
					goto case 21;
				case 277:
					num5 = 8;
					num4 = 4;
					num = 92;
					num2 = 240;
					continue;
				case 84:
					if (false)
					{
						goto case 73;
					}
					goto case 99;
				case 253:
					num5 = 3;
					num4 = 60;
					num = 35;
					num2 = 200;
					continue;
				case 156:
					num = 74;
					num2 = 139;
					continue;
				case 245:
					num = 0;
					num2 = 23;
					continue;
				case 73:
					num2 = 156;
					continue;
				case 80:
					num5 = 0;
					num4 = 3;
					num = 73;
					num2 = 96;
					continue;
				case 20:
					num = 87;
					num2 = 25;
					continue;
				case 150:
					num = 108;
					num2 = 61;
					continue;
				case 44:
					num5 = 14;
					num4 = 34;
					num = 110;
					num2 = 252;
					continue;
				case 266:
					num = 71;
					num2 = 11;
					continue;
				case 276:
					if (flag)
					{
						num2 = 227;
						continue;
					}
					goto case 97;
				case 204:
					num4 = 8;
					num = 56;
					num2 = 129;
					continue;
				case 114:
					num5 = 19;
					num4 = 22;
					num = 130;
					num2 = 22;
					continue;
				case 4:
				case 86:
				case 261:
				case 283:
					num5 = 20;
					num4 = 12;
					num = 64;
					num2 = 85;
					continue;
				case 136:
					if (0 == 0)
					{
						goto case 20;
					}
					goto case 31;
				case 82:
					return;
				case 99:
					num5 = 17;
					num4 = 11;
					num = 136;
					num2 = 270;
					continue;
				case 201:
				case 206:
					num5 = 0;
					num4 = 28;
					num = 93;
					num2 = 72;
					continue;
				case 232:
					num = 23;
					num2 = 164;
					continue;
				case 33:
				case 47:
				case 62:
				case 70:
				case 74:
				case 76:
				case 77:
				case 98:
				case 108:
				case 111:
				case 119:
				case 128:
				case 135:
				case 152:
				case 163:
				case 169:
				case 189:
				case 194:
				case 234:
				case 243:
				case 249:
				case 272:
				case 297:
				case 298:
				case 308:
					num4 = 37;
					num = 96;
					num2 = 295;
					continue;
				case 43:
					num4 = 0;
					num = 72;
					num2 = 197;
					continue;
				case 127:
					num4 = 15;
					num = 140;
					num2 = 12;
					continue;
				case 1:
					num = 111;
					num2 = 233;
					continue;
				case 31:
					num2 = 20;
					continue;
				case 51:
					num = 39;
					num2 = 32;
					continue;
				case 48:
					return;
				case 21:
					num2 = 217;
					continue;
				case 213:
					{
						num3 = 0;
						goto IL_0c10;
					}
					IL_0c10:
					flag = (byte)num3 != 0;
					num5 = 1;
					num4 = 48;
					num = 86;
					num2 = 78;
					continue;
				}
				break;
			}
		}
	}
}
