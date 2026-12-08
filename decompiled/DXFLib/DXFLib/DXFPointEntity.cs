using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace DXFLib;

[_173A("POINT")]
public class DXFPointEntity : DXFEntity
{
	private DXFPoint ᜀ = new DXFPoint();

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜁ;

	private DXFPoint ᜂ = new DXFPoint();

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜃ;

	public DXFPoint Location => ᜀ;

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

	public DXFPoint ExtrusionDirection => ᜂ;

	public double XAxisAngle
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
		int num5 = default;
		int num4 = default;
		int num3 = default;
		while (true)
		{
			int num = 0;
			int num2 = 385;
			while (true)
			{
				switch (num2)
				{
				case 385:
					switch (num)
					{
					default:
						num2 = 352;
						continue;
					case 0:
						break;
					}
					goto case 352;
				case 115:
					num = 82;
					num2 = 122;
					continue;
				case 228:
					num5 = 25;
					num = 180;
					num2 = 180;
					continue;
				case 349:
				case 383:
					num5 = 60;
					num = 151;
					num2 = 177;
					continue;
				case 345:
					num4 = 31;
					num5 = 15;
					num = 158;
					num2 = 323;
					continue;
				case 381:
					if (num3 != 230)
					{
						num2 = 137;
						continue;
					}
					ExtrusionDirection.Z = double.Parse(value);
					num4 = 17;
					num5 = 52;
					num = 37;
					num2 = 299;
					continue;
				case 33:
					num = 195;
					num2 = 255;
					continue;
				case 342:
					return;
				case 64:
					return;
				case 348:
					num5 = 74;
					num = 139;
					num2 = 230;
					continue;
				case 85:
					return;
				case 175:
					return;
				case 108:
					return;
				case 331:
					num4 = 24;
					num5 = 17;
					num = 187;
					num2 = 313;
					continue;
				case 125:
					if (true)
					{
						num2 = 16;
						continue;
					}
					goto case 94;
				case 389:
					num5 = 48;
					num = 110;
					num2 = 429;
					continue;
				case 260:
					return;
				case 0:
				case 3:
				case 5:
				case 6:
				case 10:
				case 11:
				case 12:
				case 14:
				case 15:
				case 17:
				case 18:
				case 19:
				case 20:
				case 22:
				case 23:
				case 25:
				case 26:
				case 27:
				case 30:
				case 31:
				case 34:
				case 35:
				case 38:
				case 40:
				case 42:
				case 48:
				case 51:
				case 52:
				case 53:
				case 54:
				case 61:
				case 62:
				case 65:
				case 66:
				case 68:
				case 69:
				case 71:
				case 72:
				case 76:
				case 77:
				case 78:
				case 80:
				case 84:
				case 88:
				case 89:
				case 90:
				case 91:
				case 98:
				case 99:
				case 100:
				case 102:
				case 104:
				case 105:
				case 106:
				case 109:
				case 111:
				case 116:
				case 117:
				case 118:
				case 119:
				case 121:
				case 122:
				case 124:
				case 127:
				case 132:
				case 133:
				case 134:
				case 141:
				case 146:
				case 149:
				case 153:
				case 155:
				case 156:
				case 160:
				case 161:
				case 162:
				case 166:
				case 168:
				case 169:
				case 171:
				case 176:
				case 177:
				case 180:
				case 182:
				case 184:
				case 186:
				case 187:
				case 192:
				case 194:
				case 195:
				case 199:
				case 202:
				case 203:
				case 207:
				case 209:
				case 210:
				case 211:
				case 212:
				case 214:
				case 216:
				case 218:
				case 219:
				case 225:
				case 226:
				case 230:
				case 234:
				case 236:
				case 240:
				case 241:
				case 243:
				case 244:
				case 247:
				case 248:
				case 251:
				case 252:
				case 255:
				case 256:
				case 258:
				case 259:
				case 261:
				case 262:
				case 264:
				case 265:
				case 267:
				case 270:
				case 271:
				case 272:
				case 274:
				case 276:
				case 277:
				case 279:
				case 280:
				case 285:
				case 286:
				case 287:
				case 288:
				case 290:
				case 294:
				case 297:
				case 299:
				case 301:
				case 303:
				case 304:
				case 306:
				case 311:
				case 313:
				case 314:
				case 315:
				case 316:
				case 318:
				case 323:
				case 325:
				case 326:
				case 327:
				case 330:
				case 333:
				case 335:
				case 336:
				case 338:
				case 339:
				case 340:
				case 341:
				case 343:
				case 347:
				case 350:
				case 355:
				case 356:
				case 357:
				case 359:
				case 360:
				case 361:
				case 362:
				case 367:
				case 368:
				case 369:
				case 371:
				case 372:
				case 374:
				case 377:
				case 380:
				case 382:
				case 384:
				case 386:
				case 387:
				case 391:
				case 392:
				case 396:
				case 398:
				case 402:
				case 403:
				case 406:
				case 407:
				case 408:
				case 410:
				case 411:
				case 414:
				case 415:
				case 418:
				case 419:
				case 421:
				case 426:
				case 427:
				case 428:
				case 429:
				case 431:
					num2 = 281;
					continue;
				case 281:
					num2 = num switch
					{
						22 => 215, 
						202 => 268, 
						135 => 135, 
						148 => 317, 
						25 => 425, 
						90 => 420, 
						26 => 231, 
						13 => 147, 
						150 => 291, 
						2 => 381, 
						10 => 284, 
						195 => 346, 
						79 => 300, 
						167 => 342, 
						38 => 394, 
						144 => 32, 
						130 => 64, 
						136 => 126, 
						145 => 409, 
						4 => 365, 
						170 => 85, 
						171 => 145, 
						180 => 82, 
						33 => 24, 
						124 => 143, 
						125 => 172, 
						96 => 1, 
						203 => 320, 
						51 => 295, 
						80 => 138, 
						112 => 92, 
						189 => 275, 
						185 => 175, 
						132 => 108, 
						141 => 416, 
						162 => 302, 
						84 => 221, 
						146 => 322, 
						50 => 13, 
						116 => 125, 
						129 => 45, 
						182 => 196, 
						1 => 309, 
						103 => 282, 
						53 => 260, 
						105 => 246, 
						37 => 75, 
						123 => 204, 
						121 => 123, 
						100 => 321, 
						156 => 179, 
						131 => 151, 
						7 => 232, 
						3 => 328, 
						119 => 389, 
						47 => 400, 
						173 => 397, 
						61 => 140, 
						140 => 185, 
						89 => 2, 
						62 => 205, 
						179 => 266, 
						65 => 424, 
						41 => 208, 
						126 => 157, 
						199 => 86, 
						12 => 4, 
						9 => 190, 
						193 => 63, 
						165 => 120, 
						75 => 412, 
						138 => 337, 
						97 => 164, 
						157 => 101, 
						127 => 249, 
						118 => 112, 
						81 => 293, 
						107 => 245, 
						74 => 376, 
						28 => 58, 
						42 => 129, 
						122 => 220, 
						59 => 405, 
						30 => 401, 
						76 => 150, 
						151 => 200, 
						20 => 378, 
						181 => 417, 
						14 => 363, 
						88 => 235, 
						196 => 242, 
						197 => 60, 
						128 => 364, 
						45 => 197, 
						6 => 324, 
						159 => 354, 
						104 => 57, 
						71 => 114, 
						192 => 183, 
						85 => 292, 
						200 => 163, 
						72 => 107, 
						66 => 329, 
						168 => 191, 
						110 => 399, 
						111 => 393, 
						49 => 334, 
						115 => 128, 
						16 => 178, 
						201 => 227, 
						15 => 296, 
						117 => 7, 
						23 => 375, 
						63 => 278, 
						160 => 348, 
						152 => 188, 
						139 => 50, 
						174 => 310, 
						87 => 198, 
						101 => 152, 
						184 => 130, 
						154 => 229, 
						176 => 413, 
						147 => 113, 
						82 => 228, 
						78 => 222, 
						93 => 404, 
						46 => 148, 
						161 => 142, 
						5 => 59, 
						56 => 289, 
						86 => 395, 
						11 => 298, 
						19 => 67, 
						17 => 390, 
						69 => 95, 
						98 => 213, 
						43 => 8, 
						177 => 366, 
						77 => 388, 
						92 => 344, 
						27 => 103, 
						18 => 74, 
						204 => 21, 
						113 => 167, 
						137 => 154, 
						57 => 206, 
						34 => 43, 
						133 => 81, 
						153 => 79, 
						44 => 430, 
						164 => 87, 
						198 => 379, 
						166 => 28, 
						0 => 93, 
						109 => 83, 
						120 => 223, 
						52 => 73, 
						95 => 308, 
						178 => 193, 
						158 => 55, 
						106 => 110, 
						64 => 283, 
						94 => 351, 
						31 => 158, 
						91 => 250, 
						39 => 165, 
						149 => 237, 
						8 => 269, 
						114 => 345, 
						183 => 181, 
						191 => 432, 
						143 => 238, 
						142 => 257, 
						163 => 422, 
						32 => 239, 
						194 => 224, 
						60 => 41, 
						175 => 9, 
						35 => 39, 
						58 => 233, 
						48 => 370, 
						36 => 139, 
						73 => 159, 
						134 => 94, 
						67 => 49, 
						54 => 70, 
						29 => 307, 
						24 => 170, 
						21 => 273, 
						108 => 201, 
						187 => 46, 
						102 => 332, 
						172 => 47, 
						83 => 305, 
						186 => 353, 
						70 => 373, 
						188 => 358, 
						99 => 36, 
						190 => 312, 
						169 => 331, 
						55 => 131, 
						155 => 217, 
						68 => 423, 
						40 => 253, 
						_ => 383, 
					};
					continue;
				case 352:
					num2 = 349;
					continue;
				case 246:
					if (num3 == 10)
					{
						Location.X = double.Parse(value);
						num4 = 32;
						num5 = 40;
						num = 166;
						num2 = 276;
					}
					else
					{
						num2 = 144;
					}
					continue;
				case 147:
					num4 = 3;
					num5 = 38;
					num = 47;
					num2 = 288;
					continue;
				case 95:
					num5 = 66;
					num = 131;
					num2 = 18;
					continue;
				case 174:
					num5 = 61;
					num = 16;
					num2 = 19;
					continue;
				case 321:
					num4 = 36;
					num5 = 58;
					num = 30;
					num2 = 61;
					continue;
				case 404:
					num4 = 26;
					num5 = 20;
					num = 142;
					num2 = 20;
					continue;
				case 154:
					num4 = 0;
					num5 = 53;
					num = 201;
					num2 = 362;
					continue;
				case 366:
					num5 = 11;
					num = 62;
					num2 = 119;
					continue;
				case 376:
					num4 = 21;
					num5 = 28;
					num = 17;
					num2 = 234;
					continue;
				case 266:
					num4 = 11;
					num5 = 72;
					num = 146;
					num2 = 72;
					continue;
				case 44:
					num = 177;
					num2 = 214;
					continue;
				case 308:
					num4 = 16;
					num5 = 68;
					num = 138;
					num2 = 156;
					continue;
				case 157:
					if (1 == 0)
					{
					}
					goto case 4;
				case 189:
					num = 149;
					num2 = 359;
					continue;
				case 120:
					num4 = 14;
					num5 = 13;
					num = 120;
					num2 = 160;
					continue;
				case 56:
					num = 119;
					num2 = 330;
					continue;
				case 110:
					num4 = 30;
					num5 = 59;
					num = 172;
					num2 = 176;
					continue;
				case 432:
					num4 = 2;
					num5 = 81;
					num = 67;
					num2 = 347;
					continue;
				case 237:
					num5 = 18;
					num = 111;
					num2 = 27;
					continue;
				case 145:
					num5 = 84;
					num = 127;
					num2 = 315;
					continue;
				case 4:
				case 9:
				case 28:
				case 36:
				case 39:
				case 41:
				case 45:
				case 46:
				case 47:
				case 49:
				case 50:
				case 55:
				case 63:
				case 70:
				case 75:
				case 81:
				case 82:
				case 87:
				case 92:
				case 112:
				case 123:
				case 126:
				case 128:
				case 138:
				case 139:
				case 142:
				case 143:
				case 148:
				case 151:
				case 163:
				case 164:
				case 170:
				case 178:
				case 179:
				case 183:
				case 188:
				case 196:
				case 198:
				case 200:
				case 205:
				case 206:
				case 213:
				case 217:
				case 220:
				case 221:
				case 223:
				case 227:
				case 229:
				case 231:
				case 232:
				case 233:
				case 235:
				case 249:
				case 253:
				case 257:
				case 268:
				case 273:
				case 278:
				case 282:
				case 283:
				case 284:
				case 291:
				case 296:
				case 298:
				case 300:
				case 302:
				case 309:
				case 310:
				case 322:
				case 324:
				case 337:
				case 344:
				case 353:
				case 358:
				case 363:
				case 370:
				case 375:
				case 388:
				case 390:
				case 393:
				case 395:
				case 397:
				case 399:
				case 400:
				case 401:
				case 409:
				case 412:
				case 413:
				case 416:
				case 417:
				case 420:
				case 422:
					num = 108;
					num2 = 90;
					continue;
				case 2:
					num4 = 18;
					num5 = 87;
					num = 164;
					num2 = 51;
					continue;
				case 405:
					return;
				case 150:
					num4 = 7;
					num5 = 14;
					num = 57;
					num2 = 303;
					continue;
				case 152:
					num4 = 10;
					num5 = 2;
					num = 186;
					num2 = 68;
					continue;
				case 16:
					num = 61;
					num2 = 252;
					continue;
				case 242:
					if (false)
					{
						goto case 222;
					}
					goto case 239;
				case 60:
					return;
				case 197:
					return;
				case 289:
				case 293:
					num = 43;
					num2 = 182;
					continue;
				case 346:
					num5 = 85;
					num = 155;
					num2 = 333;
					continue;
				case 254:
					num = 104;
					num2 = 53;
					continue;
				case 107:
					num4 = 37;
					num5 = 3;
					num = 60;
					num2 = 161;
					continue;
				case 222:
					num2 = 115;
					continue;
				case 204:
					num4 = 25;
					num5 = 27;
					num = 1;
					num2 = 360;
					continue;
				case 329:
					if (num3 != 20)
					{
						num2 = 136;
						continue;
					}
					Location.Y = double.Parse(value);
					num4 = 28;
					num5 = 83;
					num = 63;
					num2 = 169;
					continue;
				case 97:
					num = 69;
					num2 = 355;
					continue;
				case 334:
					if (num3 != 220)
					{
						num2 = 254;
						continue;
					}
					num5 = 47;
					num = 163;
					num2 = 124;
					continue;
				case 74:
					num4 = 20;
					num5 = 45;
					num = 77;
					num2 = 52;
					continue;
				case 319:
					if (0 == 0)
					{
						goto case 174;
					}
					goto case 173;
				case 144:
					num = 102;
					num2 = 226;
					continue;
				case 136:
					num = 107;
					num2 = 111;
					continue;
				case 94:
				case 140:
					num = 114;
					num2 = 265;
					continue;
				case 113:
					switch (num4)
					{
					case 9:
						num5 = 88;
						num = 40;
						num2 = 118;
						break;
					case 32:
						num5 = 30;
						num = 161;
						num2 = 377;
						break;
					case 10:
						num5 = 29;
						num = 21;
						num2 = 285;
						break;
					case 20:
						num5 = 16;
						num = 92;
						num2 = 316;
						break;
					case 15:
						num5 = 43;
						num = 121;
						num2 = 12;
						break;
					case 14:
						num5 = 33;
						num = 202;
						num2 = 392;
						break;
					case 13:
						num5 = 80;
						num = 11;
						num2 = 89;
						break;
					case 1:
						num5 = 5;
						num = 12;
						num2 = 369;
						break;
					case 24:
						num5 = 9;
						num = 99;
						num2 = 3;
						break;
					case 34:
						num5 = 7;
						num = 23;
						num2 = 372;
						break;
					case 11:
						num5 = 78;
						num = 88;
						num2 = 40;
						break;
					case 25:
						num5 = 22;
						num = 115;
						num2 = 202;
						break;
					case 4:
						num2 = 173;
						break;
					case 12:
						num5 = 41;
						num = 6;
						num2 = 184;
						break;
					case 28:
						num5 = 6;
						num = 10;
						num2 = 258;
						break;
					case 37:
						num5 = 62;
						num = 58;
						num2 = 419;
						break;
					case 23:
						num5 = 46;
						num = 182;
						num2 = 410;
						break;
					case 22:
						num5 = 26;
						num = 192;
						num2 = 368;
						break;
					case 36:
						num5 = 75;
						num = 154;
						num2 = 88;
						break;
					case 18:
						num5 = 10;
						num = 97;
						num2 = 327;
						break;
					case 0:
						num5 = 37;
						num = 54;
						num2 = 62;
						break;
					case 5:
						num5 = 31;
						num = 156;
						num2 = 318;
						break;
					default:
						num2 = 56;
						break;
					case 6:
						num5 = 35;
						num = 176;
						num2 = 11;
						break;
					case 19:
						num5 = 32;
						num = 145;
						num2 = 78;
						break;
					case 33:
						num5 = 49;
						num = 98;
						num2 = 42;
						break;
					case 27:
						num5 = 63;
						num = 14;
						num2 = 274;
						break;
					case 8:
						num5 = 70;
						num = 87;
						num2 = 259;
						break;
					case 29:
						num5 = 36;
						num = 48;
						num2 = 105;
						break;
					case 7:
						num5 = 71;
						num = 174;
						num2 = 134;
						break;
					case 26:
						num5 = 21;
						num = 175;
						num2 = 17;
						break;
					case 2:
						num5 = 76;
						num = 141;
						num2 = 411;
						break;
					case 31:
						num5 = 55;
						num = 181;
						num2 = 149;
						break;
					case 21:
						num5 = 42;
						num = 150;
						num2 = 374;
						break;
					case 16:
						num5 = 34;
						num = 24;
						num2 = 343;
						break;
					case 17:
						num5 = 23;
						num = 118;
						num2 = 406;
						break;
					case 30:
						num5 = 67;
						num = 90;
						num2 = 270;
						break;
					case 35:
						num5 = 44;
						num = 46;
						num2 = 121;
						break;
					case 3:
						num5 = 92;
						num = 133;
						num2 = 428;
						break;
					}
					continue;
				case 173:
					num2 = 174;
					continue;
				case 59:
					return;
				case 190:
					num5 = 56;
					num = 64;
					num2 = 287;
					continue;
				case 394:
					num4 = 1;
					num5 = 8;
					num = 193;
					num2 = 65;
					continue;
				case 37:
					num = 9;
					num2 = 261;
					continue;
				case 103:
					if (num3 == 50)
					{
						XAxisAngle = double.Parse(value);
						num4 = 19;
						num5 = 79;
						num = 80;
						num2 = 240;
					}
					else
					{
						num2 = 44;
					}
					continue;
				case 96:
					num = 44;
					num2 = 356;
					continue;
				case 43:
					if (num3 <= 210)
					{
						num2 = 189;
						continue;
					}
					num4 = 22;
					num5 = 0;
					num = 129;
					num2 = 311;
					continue;
				case 430:
					num5 = 12;
					num = 36;
					num2 = 146;
					continue;
				case 245:
					num5 = 50;
					num = 75;
					num2 = 325;
					continue;
				case 57:
					num5 = 69;
					num = 103;
					num2 = 132;
					continue;
				case 351:
					if (num3 > 20)
					{
						num4 = 29;
						num5 = 90;
						num = 124;
						num2 = 216;
					}
					else
					{
						num2 = 96;
					}
					continue;
				case 24:
					num4 = 13;
					num5 = 39;
					num = 26;
					num2 = 77;
					continue;
				case 250:
					if (num3 > 39)
					{
						num4 = 8;
						num5 = 73;
						num = 126;
						num2 = 251;
					}
					else
					{
						num2 = 97;
					}
					continue;
				case 165:
					return;
				case 269:
					num4 = 27;
					num5 = 1;
					num = 79;
					num2 = 162;
					continue;
				case 263:
					num = 81;
					num2 = 5;
					continue;
				case 181:
					return;
				case 1:
				case 7:
				case 13:
				case 21:
				case 32:
				case 73:
				case 79:
				case 83:
				case 86:
				case 93:
				case 101:
				case 114:
				case 129:
				case 135:
				case 158:
				case 172:
				case 185:
				case 191:
				case 193:
				case 215:
				case 238:
				case 275:
				case 292:
				case 295:
				case 305:
				case 307:
				case 317:
				case 320:
				case 328:
				case 354:
				case 364:
				case 365:
				case 373:
				case 378:
				case 379:
				case 423:
				case 424:
				case 425:
					num5 = 57;
					num = 86;
					num2 = 326;
					continue;
				case 224:
					if (num3 == 30)
					{
						Location.Z = double.Parse(value);
						num4 = 35;
						num5 = 65;
						num = 152;
						num2 = 35;
					}
					else
					{
						num2 = 33;
					}
					continue;
				case 67:
					num4 = 12;
					num5 = 82;
					num = 35;
					num2 = 407;
					continue;
				case 130:
					num4 = 34;
					num5 = 24;
					num = 173;
					num2 = 117;
					continue;
				case 159:
					num4 = 33;
					num5 = 51;
					num = 136;
					num2 = 25;
					continue;
				case 8:
				case 58:
					base.ParseGroupCode(groupcode, value);
					num3 = groupcode;
					num4 = 6;
					num5 = 89;
					num = 15;
					num2 = 241;
					continue;
				case 167:
					num4 = 15;
					num5 = 4;
					num = 122;
					num2 = 280;
					continue;
				case 201:
					switch (num5)
					{
					case 61:
						num = 183;
						num2 = 186;
						break;
					case 2:
						num = 52;
						num2 = 106;
						break;
					case 89:
						num = 125;
						num2 = 371;
						break;
					case 14:
						num = 203;
						num2 = 421;
						break;
					case 34:
						num = 59;
						num2 = 38;
						break;
					case 28:
						num = 29;
						num2 = 225;
						break;
					case 25:
						num = 32;
						num2 = 403;
						break;
					case 11:
						num = 116;
						num2 = 15;
						break;
					case 18:
						num = 38;
						num2 = 277;
						break;
					case 86:
						num = 70;
						num2 = 286;
						break;
					case 54:
						num = 196;
						num2 = 192;
						break;
					case 33:
						num = 13;
						num2 = 207;
						break;
					case 55:
						num = 169;
						num2 = 166;
						break;
					case 75:
						num = 190;
						num2 = 380;
						break;
					case 0:
						num = 65;
						num2 = 341;
						break;
					case 84:
						num = 73;
						num2 = 109;
						break;
					case 80:
						num = 53;
						num2 = 26;
						break;
					case 21:
						num = 137;
						num2 = 367;
						break;
					case 63:
						num = 27;
						num2 = 210;
						break;
					case 4:
						num = 25;
						num2 = 194;
						break;
					case 58:
						num = 22;
						num2 = 133;
						break;
					case 77:
						num = 165;
						num2 = 0;
						break;
					case 50:
						num = 113;
						num2 = 279;
						break;
					case 26:
						num = 49;
						num2 = 116;
						break;
					case 87:
						num = 50;
						num2 = 301;
						break;
					case 52:
						num = 204;
						num2 = 427;
						break;
					case 57:
						num = 147;
						num2 = 338;
						break;
					case 65:
						num = 148;
						num2 = 6;
						break;
					case 43:
						num = 95;
						num2 = 69;
						break;
					case 44:
						num = 167;
						num2 = 31;
						break;
					case 37:
						num = 2;
						num2 = 244;
						break;
					case 32:
						num = 130;
						num2 = 219;
						break;
					case 7:
						num = 197;
						num2 = 153;
						break;
					case 6:
						num = 185;
						num2 = 248;
						break;
					case 39:
						num = 109;
						num2 = 99;
						break;
					case 9:
						num = 123;
						num2 = 187;
						break;
					case 1:
						num = 51;
						num2 = 84;
						break;
					case 29:
						num = 179;
						num2 = 212;
						break;
					case 79:
						num = 85;
						num2 = 396;
						break;
					case 71:
						num = 132;
						num2 = 14;
						break;
					case 12:
						num = 101;
						num2 = 34;
						break;
					case 66:
						num = 72;
						num2 = 271;
						break;
					case 35:
						num = 91;
						num2 = 426;
						break;
					case 56:
						num = 19;
						num2 = 102;
						break;
					case 36:
						num = 194;
						num2 = 339;
						break;
					case 48:
						num = 28;
						num2 = 247;
						break;
					case 19:
						num = 42;
						num2 = 361;
						break;
					case 74:
						num = 41;
						num2 = 294;
						break;
					case 83:
						num = 4;
						num2 = 98;
						break;
					case 38:
						num = 3;
						num2 = 218;
						break;
					case 27:
						num = 96;
						num2 = 264;
						break;
					case 90:
						num = 157;
						num2 = 54;
						break;
					case 51:
						num = 178;
						num2 = 386;
						break;
					case 81:
						num = 117;
						num2 = 22;
						break;
					case 13:
						num = 0;
						num2 = 23;
						break;
					case 40:
						num = 153;
						num2 = 100;
						break;
					case 64:
						num = 135;
						num2 = 236;
						break;
					case 78:
						num = 105;
						num2 = 297;
						break;
					case 49:
						num = 76;
						num2 = 272;
						break;
					case 53:
						num = 189;
						num2 = 171;
						break;
					case 72:
						num = 20;
						num2 = 350;
						break;
					case 76:
						num = 100;
						num2 = 168;
						break;
					case 85:
						num = 106;
						num2 = 104;
						break;
					case 22:
						num = 55;
						num2 = 384;
						break;
					case 30:
						num = 39;
						num2 = 91;
						break;
					case 10:
						num = 93;
						num2 = 391;
						break;
					case 68:
						num = 83;
						num2 = 418;
						break;
					case 70:
						num = 34;
						num2 = 387;
						break;
					case 59:
						num = 140;
						num2 = 155;
						break;
					case 47:
						num = 78;
						num2 = 199;
						break;
					case 23:
						num = 170;
						num2 = 80;
						break;
					case 45:
						num = 68;
						num2 = 209;
						break;
					case 46:
						num = 33;
						num2 = 290;
						break;
					case 15:
						num = 159;
						num2 = 30;
						break;
					case 92:
						num = 18;
						num2 = 262;
						break;
					case 73:
						num = 31;
						num2 = 195;
						break;
					case 69:
						num = 89;
						num2 = 256;
						break;
					case 41:
						num = 184;
						num2 = 306;
						break;
					case 60:
						num = 56;
						num2 = 431;
						break;
					case 62:
						num = 74;
						num2 = 66;
						break;
					case 3:
						num = 198;
						num2 = 314;
						break;
					default:
						num2 = 263;
						break;
					case 5:
						num = 8;
						num2 = 357;
						break;
					case 88:
						num = 5;
						num2 = 203;
						break;
					case 67:
						num = 191;
						num2 = 211;
						break;
					case 17:
						num = 199;
						num2 = 414;
						break;
					case 31:
						num = 45;
						num2 = 340;
						break;
					case 16:
						num = 66;
						num2 = 10;
						break;
					case 42:
						num = 94;
						num2 = 127;
						break;
					case 82:
						num = 168;
						num2 = 335;
						break;
					case 24:
						num = 144;
						num2 = 398;
						break;
					case 91:
						num = 143;
						num2 = 382;
						break;
					case 8:
						num = 71;
						num2 = 408;
						break;
					case 20:
						num = 128;
						num2 = 336;
						break;
					}
					continue;
				case 239:
					ExtrusionDirection.Y = double.Parse(value);
					num4 = 4;
					num5 = 19;
					num = 162;
					num2 = 304;
					continue;
				case 208:
					num4 = 23;
					num5 = 64;
					num = 200;
					num2 = 267;
					continue;
				case 29:
					num = 160;
					num2 = 402;
					continue;
				case 332:
					num5 = 77;
					num = 188;
					num2 = 48;
					continue;
				case 312:
					if (num3 == 39)
					{
						Thickness = double.Parse(value);
						num4 = 9;
						num5 = 91;
						num = 84;
						num2 = 415;
					}
					else
					{
						num2 = 37;
					}
					continue;
				case 137:
					num = 171;
					num2 = 141;
					continue;
				case 131:
					if (num3 == 210)
					{
						ExtrusionDirection.X = double.Parse(value);
						num4 = 5;
						num5 = 86;
						num = 112;
						num2 = 243;
					}
					else
					{
						num2 = 29;
					}
					continue;
				}
				break;
			}
		}
	}
}
