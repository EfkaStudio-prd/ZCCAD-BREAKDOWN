using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace DXFLib;

[_173A("CIRCLE")]
public class DXFCircle : DXFEntity
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜀ;

	private DXFPoint ᜁ = new DXFPoint();

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜂ;

	private DXFPoint ᜃ = new DXFPoint();

	public double Thickness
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

	public DXFPoint Center => ᜁ;

	public double Radius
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

	public DXFPoint ExtrusionDirection => ᜃ;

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
			int num2 = 351;
			while (true)
			{
				switch (num2)
				{
				case 351:
					switch (num)
					{
					default:
						num2 = 30;
						continue;
					case 0:
						break;
					}
					goto case 30;
				case 312:
					num = 17;
					num2 = 29;
					continue;
				case 4:
					num5 = 66;
					num = 184;
					num2 = 355;
					continue;
				case 136:
				case 336:
					num5 = 83;
					num = 141;
					num2 = 13;
					continue;
				case 215:
					num4 = 22;
					num5 = 26;
					num = 173;
					num2 = 383;
					continue;
				case 302:
					if (num3 != 230)
					{
						num2 = 354;
						continue;
					}
					ExtrusionDirection.Z = double.Parse(value);
					num4 = 36;
					num5 = 45;
					num = 80;
					num2 = 118;
					continue;
				case 147:
					num = 204;
					num2 = 224;
					continue;
				case 283:
					return;
				case 399:
					return;
				case 416:
					num5 = 70;
					num = 20;
					num2 = 139;
					continue;
				case 34:
					return;
				case 109:
					return;
				case 186:
					return;
				case 16:
					num4 = 28;
					num5 = 80;
					num = 169;
					num2 = 105;
					continue;
				case 345:
					if (true)
					{
						num2 = 295;
						continue;
					}
					goto case 141;
				case 56:
					num5 = 41;
					num = 9;
					num2 = 206;
					continue;
				case 135:
					return;
				case 1:
				case 2:
				case 6:
				case 12:
				case 13:
				case 14:
				case 17:
				case 18:
				case 23:
				case 24:
				case 25:
				case 29:
				case 31:
				case 33:
				case 36:
				case 37:
				case 41:
				case 43:
				case 46:
				case 47:
				case 51:
				case 52:
				case 55:
				case 57:
				case 58:
				case 61:
				case 63:
				case 64:
				case 65:
				case 67:
				case 68:
				case 73:
				case 75:
				case 76:
				case 80:
				case 81:
				case 83:
				case 84:
				case 88:
				case 89:
				case 94:
				case 95:
				case 96:
				case 97:
				case 99:
				case 104:
				case 105:
				case 106:
				case 107:
				case 108:
				case 110:
				case 111:
				case 114:
				case 115:
				case 116:
				case 117:
				case 118:
				case 122:
				case 123:
				case 125:
				case 127:
				case 129:
				case 130:
				case 132:
				case 133:
				case 138:
				case 139:
				case 140:
				case 143:
				case 148:
				case 150:
				case 151:
				case 153:
				case 154:
				case 156:
				case 158:
				case 159:
				case 160:
				case 161:
				case 163:
				case 164:
				case 167:
				case 170:
				case 171:
				case 172:
				case 173:
				case 174:
				case 175:
				case 178:
				case 181:
				case 184:
				case 188:
				case 189:
				case 190:
				case 191:
				case 193:
				case 199:
				case 201:
				case 205:
				case 206:
				case 207:
				case 208:
				case 212:
				case 213:
				case 216:
				case 220:
				case 221:
				case 224:
				case 226:
				case 227:
				case 228:
				case 229:
				case 230:
				case 234:
				case 235:
				case 241:
				case 244:
				case 245:
				case 246:
				case 247:
				case 250:
				case 253:
				case 255:
				case 257:
				case 262:
				case 264:
				case 266:
				case 267:
				case 269:
				case 273:
				case 275:
				case 277:
				case 278:
				case 279:
				case 280:
				case 281:
				case 282:
				case 284:
				case 285:
				case 288:
				case 293:
				case 294:
				case 298:
				case 303:
				case 304:
				case 305:
				case 306:
				case 308:
				case 309:
				case 310:
				case 315:
				case 316:
				case 317:
				case 324:
				case 325:
				case 326:
				case 329:
				case 332:
				case 333:
				case 337:
				case 339:
				case 342:
				case 343:
				case 344:
				case 346:
				case 347:
				case 349:
				case 352:
				case 353:
				case 355:
				case 357:
				case 359:
				case 362:
				case 364:
				case 369:
				case 373:
				case 377:
				case 378:
				case 381:
				case 382:
				case 383:
				case 384:
				case 386:
				case 388:
				case 389:
				case 391:
				case 396:
				case 397:
				case 398:
				case 400:
				case 402:
				case 405:
				case 407:
				case 408:
				case 412:
				case 413:
				case 415:
				case 417:
				case 421:
				case 423:
				case 425:
				case 426:
				case 429:
				case 431:
				case 432:
					num2 = 162;
					continue;
				case 162:
					num2 = num switch
					{
						74 => 420, 
						107 => 11, 
						2 => 299, 
						140 => 248, 
						179 => 379, 
						189 => 146, 
						160 => 180, 
						101 => 313, 
						66 => 44, 
						182 => 302, 
						56 => 258, 
						204 => 77, 
						53 => 392, 
						10 => 283, 
						147 => 331, 
						51 => 356, 
						91 => 399, 
						167 => 334, 
						35 => 74, 
						15 => 406, 
						155 => 34, 
						144 => 289, 
						184 => 42, 
						146 => 270, 
						12 => 60, 
						36 => 32, 
						52 => 428, 
						153 => 119, 
						57 => 20, 
						180 => 195, 
						43 => 427, 
						98 => 366, 
						21 => 109, 
						139 => 186, 
						48 => 198, 
						64 => 168, 
						45 => 297, 
						134 => 318, 
						145 => 3, 
						151 => 345, 
						65 => 200, 
						128 => 387, 
						13 => 54, 
						75 => 363, 
						168 => 135, 
						11 => 358, 
						80 => 330, 
						200 => 327, 
						99 => 371, 
						96 => 338, 
						79 => 194, 
						135 => 91, 
						129 => 126, 
						41 => 265, 
						109 => 56, 
						19 => 249, 
						143 => 323, 
						62 => 141, 
						27 => 292, 
						60 => 70, 
						4 => 39, 
						161 => 179, 
						104 => 137, 
						54 => 261, 
						170 => 78, 
						185 => 79, 
						114 => 403, 
						33 => 49, 
						1 => 385, 
						142 => 376, 
						84 => 328, 
						165 => 274, 
						176 => 128, 
						191 => 291, 
						127 => 169, 
						116 => 260, 
						88 => 87, 
						69 => 290, 
						198 => 287, 
						77 => 15, 
						92 => 210, 
						14 => 321, 
						46 => 390, 
						39 => 53, 
						158 => 217, 
						141 => 286, 
						50 => 430, 
						76 => 340, 
						25 => 404, 
						196 => 177, 
						71 => 92, 
						106 => 350, 
						100 => 259, 
						16 => 311, 
						138 => 19, 
						162 => 192, 
						120 => 26, 
						112 => 361, 
						190 => 238, 
						130 => 401, 
						90 => 419, 
						186 => 69, 
						122 => 410, 
						183 => 225, 
						9 => 196, 
						81 => 85, 
						63 => 82, 
						5 => 59, 
						115 => 370, 
						26 => 365, 
						172 => 152, 
						152 => 236, 
						83 => 187, 
						123 => 131, 
						121 => 416, 
						195 => 157, 
						20 => 374, 
						73 => 276, 
						108 => 0, 
						30 => 144, 
						150 => 243, 
						31 => 40, 
						58 => 320, 
						164 => 418, 
						17 => 4, 
						3 => 414, 
						44 => 218, 
						67 => 232, 
						149 => 149, 
						159 => 90, 
						85 => 38, 
						113 => 103, 
						133 => 93, 
						171 => 72, 
						102 => 231, 
						124 => 411, 
						177 => 368, 
						188 => 424, 
						175 => 301, 
						125 => 251, 
						28 => 35, 
						8 => 9, 
						174 => 86, 
						95 => 176, 
						24 => 219, 
						89 => 98, 
						197 => 100, 
						0 => 395, 
						42 => 233, 
						47 => 252, 
						119 => 10, 
						137 => 300, 
						132 => 113, 
						6 => 7, 
						193 => 319, 
						93 => 134, 
						202 => 348, 
						78 => 5, 
						157 => 204, 
						86 => 66, 
						173 => 165, 
						136 => 254, 
						181 => 263, 
						18 => 296, 
						154 => 62, 
						55 => 155, 
						87 => 8, 
						68 => 124, 
						117 => 307, 
						49 => 215, 
						126 => 28, 
						111 => 211, 
						163 => 409, 
						29 => 380, 
						131 => 272, 
						40 => 182, 
						187 => 394, 
						203 => 142, 
						156 => 314, 
						61 => 237, 
						118 => 71, 
						97 => 367, 
						192 => 166, 
						37 => 268, 
						32 => 256, 
						148 => 209, 
						70 => 393, 
						178 => 202, 
						34 => 239, 
						23 => 50, 
						38 => 214, 
						169 => 183, 
						82 => 271, 
						94 => 102, 
						201 => 101, 
						105 => 223, 
						110 => 145, 
						59 => 375, 
						199 => 27, 
						194 => 422, 
						22 => 16, 
						103 => 335, 
						7 => 48, 
						166 => 222, 
						72 => 240, 
						_ => 336, 
					};
					continue;
				case 30:
					num2 = 136;
					continue;
				case 358:
					if (num3 != 10)
					{
						num2 = 322;
						continue;
					}
					Center.X = double.Parse(value);
					num4 = 8;
					num5 = 82;
					num = 123;
					num2 = 115;
					continue;
				case 313:
					num4 = 13;
					num5 = 88;
					num = 19;
					num2 = 106;
					continue;
				case 411:
					num5 = 11;
					num = 135;
					num2 = 235;
					continue;
				case 21:
				case 203:
					num5 = 86;
					num = 115;
					num2 = 61;
					continue;
				case 338:
					num4 = 30;
					num5 = 71;
					num = 39;
					num2 = 12;
					continue;
				case 218:
					num4 = 33;
					num5 = 47;
					num = 29;
					num2 = 250;
					continue;
				case 98:
					num4 = 9;
					num5 = 65;
					num = 26;
					num2 = 89;
					continue;
				case 301:
					num5 = 75;
					num = 4;
					num2 = 96;
					continue;
				case 287:
					num4 = 0;
					num5 = 1;
					num = 102;
					num2 = 432;
					continue;
				case 179:
					num4 = 17;
					num5 = 36;
					num = 134;
					num2 = 148;
					continue;
				case 120:
					num = 175;
					num2 = 407;
					continue;
				case 204:
					num4 = 1;
					num5 = 78;
					num = 165;
					num2 = 23;
					continue;
				case 78:
					if (1 == 0)
					{
					}
					goto case 0;
				case 22:
					num = 68;
					num2 = 317;
					continue;
				case 376:
					num4 = 20;
					num5 = 25;
					num = 202;
					num2 = 359;
					continue;
				case 121:
					num = 109;
					num2 = 288;
					continue;
				case 254:
					num4 = 29;
					num5 = 7;
					num = 94;
					num2 = 269;
					continue;
				case 211:
					num4 = 7;
					num5 = 17;
					num = 148;
					num2 = 174;
					continue;
				case 124:
					num5 = 34;
					num = 81;
					num2 = 346;
					continue;
				case 341:
					if (true)
					{
						num2 = 203;
						continue;
					}
					goto case 21;
				case 289:
					num5 = 42;
					num = 127;
					num2 = 310;
					continue;
				case 0:
				case 7:
				case 11:
				case 19:
				case 27:
				case 35:
				case 39:
				case 40:
				case 42:
				case 44:
				case 48:
				case 50:
				case 53:
				case 54:
				case 59:
				case 60:
				case 71:
				case 74:
				case 85:
				case 91:
				case 93:
				case 100:
				case 102:
				case 103:
				case 126:
				case 128:
				case 131:
				case 142:
				case 146:
				case 149:
				case 152:
				case 157:
				case 165:
				case 166:
				case 168:
				case 169:
				case 177:
				case 180:
				case 183:
				case 187:
				case 194:
				case 195:
				case 196:
				case 198:
				case 200:
				case 209:
				case 223:
				case 231:
				case 232:
				case 233:
				case 237:
				case 238:
				case 239:
				case 240:
				case 249:
				case 251:
				case 258:
				case 260:
				case 263:
				case 272:
				case 274:
				case 276:
				case 286:
				case 297:
				case 300:
				case 314:
				case 318:
				case 320:
				case 321:
				case 323:
				case 328:
				case 330:
				case 334:
				case 340:
				case 348:
				case 363:
				case 365:
				case 367:
				case 368:
				case 370:
				case 371:
				case 374:
				case 375:
				case 380:
				case 385:
				case 387:
				case 392:
				case 393:
				case 403:
				case 404:
				case 419:
				case 427:
					num = 38;
					num2 = 343;
					continue;
				case 70:
					num4 = 6;
					num5 = 56;
					num = 137;
					num2 = 230;
					continue;
				case 390:
					return;
				case 217:
					num4 = 23;
					num5 = 52;
					num = 197;
					num2 = 347;
					continue;
				case 144:
					num4 = 26;
					num5 = 81;
					num = 105;
					num2 = 143;
					continue;
				case 295:
					num = 62;
					num2 = 285;
					continue;
				case 350:
					return;
				case 311:
					return;
				case 38:
				case 87:
					num = 188;
					num2 = 429;
					continue;
				case 77:
					num5 = 62;
					num = 7;
					num2 = 282;
					continue;
				case 242:
					num = 120;
					num2 = 264;
					continue;
				case 69:
					num4 = 3;
					num5 = 59;
					num = 203;
					num2 = 116;
					continue;
				case 327:
					num4 = 10;
					num5 = 60;
					num = 13;
					num2 = 226;
					continue;
				case 410:
					if (num3 != 20)
					{
						num2 = 185;
						continue;
					}
					Center.Y = double.Parse(value);
					num4 = 2;
					num5 = 67;
					num = 195;
					num2 = 275;
					continue;
				case 45:
					num = 124;
					num2 = 36;
					continue;
				case 82:
					if (num3 != 220)
					{
						num2 = 242;
						continue;
					}
					num5 = 84;
					num = 131;
					num2 = 402;
					continue;
				case 86:
					num4 = 21;
					num5 = 69;
					num = 125;
					num2 = 417;
					continue;
				case 322:
					num = 82;
					num2 = 349;
					continue;
				case 185:
					num = 69;
					num2 = 63;
					continue;
				case 141:
				case 256:
					num = 49;
					num2 = 65;
					continue;
				case 418:
					switch (num4)
					{
					case 27:
						num5 = 3;
						num = 72;
						num2 = 57;
						break;
					case 37:
						num5 = 51;
						num = 149;
						num2 = 207;
						break;
					case 26:
						num5 = 57;
						num = 23;
						num2 = 325;
						break;
					case 21:
						num5 = 53;
						num = 28;
						num2 = 216;
						break;
					case 35:
						num5 = 13;
						num = 99;
						num2 = 294;
						break;
					case 20:
						num5 = 32;
						num = 107;
						num2 = 189;
						break;
					case 18:
						num5 = 20;
						num = 133;
						num2 = 362;
						break;
					case 31:
						num5 = 12;
						num = 114;
						num2 = 253;
						break;
					case 28:
						num5 = 35;
						num = 199;
						num2 = 396;
						break;
					case 11:
						num5 = 6;
						num = 83;
						num2 = 277;
						break;
					case 17:
						num5 = 37;
						num = 196;
						num2 = 344;
						break;
					case 10:
						num5 = 85;
						num = 5;
						num2 = 244;
						break;
					case 34:
						num2 = 341;
						break;
					case 5:
						num5 = 15;
						num = 138;
						num2 = 117;
						break;
					case 8:
						num5 = 33;
						num = 56;
						num2 = 342;
						break;
					case 3:
						num5 = 92;
						num = 118;
						num2 = 158;
						break;
					case 12:
						num5 = 79;
						num = 128;
						num2 = 398;
						break;
					case 32:
						num5 = 58;
						num = 190;
						num2 = 303;
						break;
					case 30:
						num5 = 5;
						num = 31;
						num2 = 25;
						break;
					case 6:
						num5 = 46;
						num = 176;
						num2 = 329;
						break;
					case 9:
						num5 = 50;
						num = 70;
						num2 = 6;
						break;
					case 16:
						num5 = 27;
						num = 79;
						num2 = 104;
						break;
					default:
						num2 = 121;
						break;
					case 19:
						num5 = 43;
						num = 58;
						num2 = 75;
						break;
					case 14:
						num5 = 40;
						num = 35;
						num2 = 122;
						break;
					case 25:
						num5 = 29;
						num = 177;
						num2 = 389;
						break;
					case 24:
						num5 = 54;
						num = 25;
						num2 = 160;
						break;
					case 15:
						num5 = 8;
						num = 108;
						num2 = 140;
						break;
					case 4:
						num5 = 31;
						num = 97;
						num2 = 305;
						break;
					case 23:
						num5 = 61;
						num = 73;
						num2 = 208;
						break;
					case 33:
						num5 = 73;
						num = 156;
						num2 = 332;
						break;
					case 7:
						num5 = 30;
						num = 48;
						num2 = 125;
						break;
					case 22:
						num5 = 64;
						num = 76;
						num2 = 47;
						break;
					case 0:
						num5 = 0;
						num = 66;
						num2 = 326;
						break;
					case 1:
						num5 = 16;
						num = 34;
						num2 = 138;
						break;
					case 36:
						num5 = 68;
						num = 116;
						num2 = 172;
						break;
					case 29:
						num5 = 9;
						num = 189;
						num2 = 114;
						break;
					case 2:
						num5 = 19;
						num = 67;
						num2 = 280;
						break;
					case 13:
						num5 = 89;
						num = 42;
						num2 = 184;
						break;
					}
					continue;
				case 414:
					if (true)
					{
						num2 = 312;
						continue;
					}
					goto case 92;
				case 90:
					return;
				case 49:
					num5 = 22;
					num = 181;
					num2 = 391;
					continue;
				case 331:
					num4 = 31;
					num5 = 77;
					num = 1;
					num2 = 382;
					continue;
				case 372:
					num = 33;
					num2 = 110;
					continue;
				case 9:
					if (num3 == 40)
					{
						Radius = double.Parse(value);
						num4 = 14;
						num5 = 18;
						num = 180;
						num2 = 14;
					}
					else
					{
						num2 = 120;
					}
					continue;
				case 197:
					num = 119;
					num2 = 164;
					continue;
				case 395:
					if (num3 <= 210)
					{
						num2 = 22;
						continue;
					}
					num4 = 32;
					num5 = 23;
					num = 65;
					num2 = 173;
					continue;
				case 10:
					num5 = 14;
					num = 192;
					num2 = 221;
					continue;
				case 290:
					num5 = 24;
					num = 84;
					num2 = 83;
					continue;
				case 26:
					num5 = 39;
					num = 75;
					num2 = 227;
					continue;
				case 296:
					if (num3 > 20)
					{
						num4 = 4;
						num5 = 76;
						num = 12;
						num2 = 415;
					}
					else
					{
						num2 = 197;
					}
					continue;
				case 270:
					num4 = 18;
					num5 = 4;
					num = 160;
					num2 = 339;
					continue;
				case 155:
					if (num3 > 39)
					{
						num4 = 15;
						num5 = 55;
						num = 170;
						num2 = 228;
					}
					else
					{
						num2 = 45;
					}
					continue;
				case 8:
					return;
				case 307:
					num4 = 24;
					num5 = 38;
					num = 53;
					num2 = 95;
					continue;
				case 360:
					num = 88;
					num2 = 246;
					continue;
				case 28:
					return;
				case 3:
				case 5:
				case 20:
				case 32:
				case 62:
				case 66:
				case 79:
				case 101:
				case 113:
				case 119:
				case 134:
				case 137:
				case 145:
				case 176:
				case 192:
				case 202:
				case 210:
				case 222:
				case 225:
				case 236:
				case 248:
				case 252:
				case 259:
				case 265:
				case 291:
				case 292:
				case 299:
				case 319:
				case 356:
				case 361:
				case 366:
				case 379:
				case 401:
				case 406:
				case 409:
				case 420:
				case 428:
				case 430:
					num5 = 72;
					num = 113;
					num2 = 58;
					continue;
				case 394:
					if (num3 == 30)
					{
						Center.Z = double.Parse(value);
						num4 = 27;
						num5 = 49;
						num = 45;
						num2 = 94;
					}
					else
					{
						num2 = 147;
					}
					continue;
				case 72:
					num4 = 5;
					num5 = 63;
					num = 61;
					num2 = 2;
					continue;
				case 243:
					num4 = 11;
					num5 = 91;
					num = 143;
					num2 = 373;
					continue;
				case 268:
					num4 = 25;
					num5 = 21;
					num = 167;
					num2 = 108;
					continue;
				case 15:
				case 424:
					base.ParseGroupCode(groupcode, value);
					num3 = groupcode;
					num4 = 19;
					num5 = 10;
					num = 172;
					num2 = 133;
					continue;
				case 219:
					num4 = 35;
					num5 = 44;
					num = 14;
					num2 = 262;
					continue;
				case 214:
					switch (num5)
					{
					case 86:
						num = 126;
						num2 = 213;
						break;
					case 81:
						num = 78;
						num2 = 55;
						break;
					case 10:
						num = 36;
						num2 = 73;
						break;
					case 52:
						num = 153;
						num2 = 24;
						break;
					case 16:
						num = 46;
						num2 = 353;
						break;
					case 1:
						num = 178;
						num2 = 278;
						break;
					case 66:
						num = 40;
						num2 = 413;
						break;
					case 75:
						num = 151;
						num2 = 378;
						break;
					case 34:
						num = 147;
						num2 = 279;
						break;
					case 74:
						num = 110;
						num2 = 33;
						break;
					case 2:
						num = 71;
						num2 = 421;
						break;
					case 32:
						num = 101;
						num2 = 324;
						break;
					case 64:
						num = 22;
						num2 = 315;
						break;
					case 5:
						num = 194;
						num2 = 273;
						break;
					case 23:
						num = 104;
						num2 = 298;
						break;
					case 42:
						num = 37;
						num2 = 37;
						break;
					case 20:
						num = 168;
						num2 = 193;
						break;
					case 73:
						num = 89;
						num2 = 205;
						break;
					case 54:
						num = 8;
						num2 = 170;
						break;
					case 44:
						num = 179;
						num2 = 41;
						break;
					case 71:
						num = 74;
						num2 = 80;
						break;
					case 28:
						num = 142;
						num2 = 199;
						break;
					case 24:
						num = 24;
						num2 = 284;
						break;
					case 58:
						num = 63;
						num2 = 123;
						break;
					case 56:
						num = 145;
						num2 = 129;
						break;
					case 45:
						num = 95;
						num2 = 171;
						break;
					case 72:
						num = 164;
						num2 = 67;
						break;
					case 67:
						num = 140;
						num2 = 408;
						break;
					case 13:
						num = 157;
						num2 = 212;
						break;
					case 19:
						num = 10;
						num2 = 159;
						break;
					case 50:
						num = 182;
						num2 = 352;
						break;
					case 40:
						num = 91;
						num2 = 132;
						break;
					case 6:
						num = 106;
						num2 = 281;
						break;
					case 33:
						num = 21;
						num2 = 68;
						break;
					case 4:
						num = 93;
						num2 = 412;
						break;
					case 35:
						num = 200;
						num2 = 150;
						break;
					case 38:
						num = 57;
						num2 = 377;
						break;
					case 57:
						num = 161;
						num2 = 46;
						break;
					case 18:
						num = 130;
						num2 = 163;
						break;
					case 61:
						num = 139;
						num2 = 43;
						break;
					case 14:
						num = 30;
						num2 = 151;
						break;
					case 11:
						num = 186;
						num2 = 188;
						break;
					case 43:
						num = 55;
						num2 = 266;
						break;
					case 22:
						num = 171;
						num2 = 191;
						break;
					case 31:
						num = 187;
						num2 = 81;
						break;
					case 41:
						num = 77;
						num2 = 64;
						break;
					case 87:
						num = 92;
						num2 = 241;
						break;
					case 70:
						num = 54;
						num2 = 97;
						break;
					case 82:
						num = 15;
						num2 = 201;
						break;
					case 88:
						num = 41;
						num2 = 308;
						break;
					case 60:
						num = 52;
						num2 = 381;
						break;
					case 76:
						num = 191;
						num2 = 369;
						break;
					case 21:
						num = 86;
						num2 = 405;
						break;
					case 17:
						num = 152;
						num2 = 181;
						break;
					case 25:
						num = 193;
						num2 = 111;
						break;
					case 90:
						num = 47;
						num2 = 245;
						break;
					case 48:
						num = 2;
						num2 = 153;
						break;
					case 37:
						num = 11;
						num2 = 364;
						break;
					case 29:
						num = 158;
						num2 = 247;
						break;
					case 65:
						num = 98;
						num2 = 18;
						break;
					case 36:
						num = 50;
						num2 = 309;
						break;
					case 30:
						num = 96;
						num2 = 220;
						break;
					case 62:
						num = 136;
						num2 = 357;
						break;
					case 85:
						num = 103;
						num2 = 175;
						break;
					case 51:
						num = 87;
						num2 = 306;
						break;
					case 46:
						num = 44;
						num2 = 337;
						break;
					case 78:
						num = 201;
						num2 = 107;
						break;
					case 8:
						num = 0;
						num2 = 178;
						break;
					case 7:
						num = 27;
						num2 = 17;
						break;
					case 84:
						num = 3;
						num2 = 293;
						break;
					case 68:
						num = 155;
						num2 = 388;
						break;
					case 69:
						num = 166;
						num2 = 234;
						break;
					case 79:
						num = 146;
						num2 = 51;
						break;
					case 26:
						num = 162;
						num2 = 333;
						break;
					case 89:
						num = 174;
						num2 = 267;
						break;
					case 55:
						num = 154;
						num2 = 425;
						break;
					case 39:
						num = 60;
						num2 = 400;
						break;
					case 15:
						num = 150;
						num2 = 397;
						break;
					case 83:
						num = 85;
						num2 = 130;
						break;
					case 92:
						num = 198;
						num2 = 257;
						break;
					case 59:
						num = 132;
						num2 = 52;
						break;
					default:
						num2 = 360;
						break;
					case 12:
						num = 117;
						num2 = 384;
						break;
					case 3:
						num = 159;
						num2 = 88;
						break;
					case 9:
						num = 111;
						num2 = 167;
						break;
					case 80:
						num = 185;
						num2 = 31;
						break;
					case 27:
						num = 16;
						num2 = 426;
						break;
					case 53:
						num = 122;
						num2 = 99;
						break;
					case 0:
						num = 18;
						num2 = 84;
						break;
					case 63:
						num = 183;
						num2 = 154;
						break;
					case 91:
						num = 51;
						num2 = 127;
						break;
					case 49:
						num = 163;
						num2 = 304;
						break;
					case 77:
						num = 112;
						num2 = 76;
						break;
					case 47:
						num = 100;
						num2 = 423;
						break;
					}
					continue;
				case 92:
				case 182:
					ExtrusionDirection.Y = double.Parse(value);
					num4 = 34;
					num5 = 87;
					num = 64;
					num2 = 255;
					continue;
				case 261:
					num4 = 12;
					num5 = 48;
					num = 90;
					num2 = 190;
					continue;
				case 112:
					num = 121;
					num2 = 386;
					continue;
				case 271:
					num5 = 28;
					num = 59;
					num2 = 316;
					continue;
				case 422:
					if (num3 == 39)
					{
						Thickness = double.Parse(value);
						num4 = 37;
						num5 = 90;
						num = 6;
						num2 = 431;
					}
					else
					{
						num2 = 372;
					}
					continue;
				case 354:
					num = 144;
					num2 = 229;
					continue;
				case 335:
					if (num3 == 210)
					{
						ExtrusionDirection.X = double.Parse(value);
						num4 = 16;
						num5 = 74;
						num = 43;
						num2 = 161;
					}
					else
					{
						num2 = 112;
					}
					continue;
				}
				break;
			}
		}
	}
}
