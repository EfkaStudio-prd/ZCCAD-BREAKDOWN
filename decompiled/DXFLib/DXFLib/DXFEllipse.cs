using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace DXFLib;

public class DXFEllipse : DXFEntity
{
	private DXFPoint ᜀ = new DXFPoint();

	private DXFPoint ᜁ = new DXFPoint();

	private DXFPoint ᜂ = new DXFPoint();

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜃ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜄ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜅ;

	public DXFPoint Center => ᜀ;

	public DXFPoint MainAxis => ᜁ;

	public DXFPoint ExtrusionDirection => ᜂ;

	public double AxisRatio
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

	public double StartParam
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

	public double EndParam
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
			int num2 = 506;
			while (true)
			{
				switch (num2)
				{
				case 506:
					switch (num)
					{
					default:
						num2 = 11;
						continue;
					case 0:
						break;
					}
					goto case 11;
				case 304:
					num4 = 68;
					num = 237;
					num2 = 382;
					continue;
				case 402:
					num4 = 63;
					num = 21;
					num2 = 411;
					continue;
				case 425:
					return;
				case 454:
					num3 = 41;
					num4 = 17;
					num = 50;
					num2 = 312;
					continue;
				case 453:
					num3 = 37;
					num4 = 9;
					num = 95;
					num2 = 494;
					continue;
				case 140:
					if (num5 != 220)
					{
						num2 = 226;
						continue;
					}
					ExtrusionDirection.Y = double.Parse(value);
					num4 = 42;
					num = 130;
					num2 = 366;
					continue;
				case 22:
					num3 = 9;
					num4 = 79;
					num = 171;
					num2 = 284;
					continue;
				case 146:
					num = 180;
					num2 = 469;
					continue;
				case 410:
					num4 = 91;
					num = 10;
					num2 = 444;
					continue;
				case 187:
					num3 = 18;
					num4 = 15;
					num = 153;
					num2 = 93;
					continue;
				case 49:
					num3 = 39;
					num4 = 29;
					num = 33;
					num2 = 234;
					continue;
				case 377:
					return;
				case 250:
					num = 44;
					num2 = 245;
					continue;
				case 75:
					num3 = 5;
					num4 = 0;
					num = 211;
					num2 = 201;
					continue;
				case 354:
					num = 217;
					num2 = 46;
					continue;
				case 503:
					num4 = 33;
					num = 164;
					num2 = 502;
					continue;
				case 58:
					num = 182;
					num2 = 393;
					continue;
				case 300:
					if (num5 <= 30)
					{
						num2 = 85;
						continue;
					}
					num3 = 16;
					num4 = 6;
					num = 158;
					num2 = 450;
					continue;
				case 240:
				case 447:
					num4 = 111;
					num = 7;
					num2 = 42;
					continue;
				case 443:
					num3 = 31;
					num4 = 73;
					num = 111;
					num2 = 231;
					continue;
				case 230:
				case 455:
					num4 = 90;
					num = 194;
					num2 = 417;
					continue;
				case 0:
				case 1:
				case 6:
				case 10:
				case 15:
				case 20:
				case 21:
				case 24:
				case 25:
				case 26:
				case 28:
				case 34:
				case 37:
				case 38:
				case 39:
				case 40:
				case 41:
				case 42:
				case 43:
				case 44:
				case 45:
				case 46:
				case 47:
				case 54:
				case 63:
				case 64:
				case 67:
				case 68:
				case 69:
				case 71:
				case 73:
				case 76:
				case 82:
				case 86:
				case 88:
				case 89:
				case 93:
				case 94:
				case 96:
				case 99:
				case 102:
				case 104:
				case 106:
				case 111:
				case 113:
				case 114:
				case 119:
				case 121:
				case 122:
				case 124:
				case 126:
				case 127:
				case 128:
				case 130:
				case 132:
				case 136:
				case 138:
				case 139:
				case 141:
				case 142:
				case 143:
				case 145:
				case 147:
				case 150:
				case 154:
				case 155:
				case 156:
				case 157:
				case 159:
				case 161:
				case 165:
				case 166:
				case 167:
				case 168:
				case 169:
				case 170:
				case 171:
				case 172:
				case 173:
				case 174:
				case 176:
				case 177:
				case 178:
				case 179:
				case 180:
				case 184:
				case 189:
				case 191:
				case 192:
				case 193:
				case 196:
				case 198:
				case 200:
				case 201:
				case 203:
				case 204:
				case 205:
				case 207:
				case 210:
				case 212:
				case 215:
				case 216:
				case 218:
				case 219:
				case 220:
				case 223:
				case 224:
				case 227:
				case 231:
				case 233:
				case 234:
				case 237:
				case 238:
				case 239:
				case 241:
				case 242:
				case 244:
				case 245:
				case 246:
				case 249:
				case 251:
				case 254:
				case 257:
				case 259:
				case 261:
				case 263:
				case 264:
				case 266:
				case 267:
				case 268:
				case 269:
				case 272:
				case 275:
				case 277:
				case 278:
				case 279:
				case 282:
				case 284:
				case 285:
				case 289:
				case 290:
				case 295:
				case 301:
				case 303:
				case 306:
				case 308:
				case 311:
				case 312:
				case 313:
				case 314:
				case 316:
				case 318:
				case 319:
				case 321:
				case 322:
				case 328:
				case 330:
				case 333:
				case 337:
				case 338:
				case 340:
				case 341:
				case 342:
				case 345:
				case 352:
				case 353:
				case 355:
				case 356:
				case 357:
				case 358:
				case 366:
				case 367:
				case 370:
				case 371:
				case 373:
				case 379:
				case 380:
				case 381:
				case 382:
				case 385:
				case 386:
				case 389:
				case 391:
				case 393:
				case 394:
				case 395:
				case 397:
				case 398:
				case 400:
				case 401:
				case 405:
				case 406:
				case 407:
				case 409:
				case 411:
				case 413:
				case 414:
				case 416:
				case 417:
				case 418:
				case 419:
				case 420:
				case 422:
				case 423:
				case 427:
				case 429:
				case 430:
				case 433:
				case 437:
				case 438:
				case 439:
				case 444:
				case 445:
				case 446:
				case 450:
				case 451:
				case 452:
				case 459:
				case 460:
				case 464:
				case 466:
				case 467:
				case 469:
				case 470:
				case 473:
				case 478:
				case 479:
				case 483:
				case 484:
				case 487:
				case 491:
				case 492:
				case 494:
				case 495:
				case 497:
				case 498:
				case 499:
				case 500:
				case 502:
				case 507:
				case 509:
				case 510:
				case 511:
				case 515:
				case 517:
				case 518:
				case 520:
				case 521:
				case 524:
				case 526:
					num2 = 477;
					continue;
				case 477:
					num2 = num switch
					{
						109 => 163, 
						164 => 80, 
						150 => 2, 
						226 => 396, 
						148 => 36, 
						146 => 97, 
						194 => 202, 
						83 => 425, 
						118 => 293, 
						95 => 9, 
						228 => 112, 
						139 => 441, 
						71 => 164, 
						102 => 140, 
						38 => 236, 
						21 => 35, 
						20 => 362, 
						112 => 336, 
						76 => 359, 
						141 => 377, 
						88 => 399, 
						197 => 56, 
						238 => 123, 
						185 => 300, 
						182 => 232, 
						19 => 197, 
						15 => 458, 
						196 => 149, 
						116 => 403, 
						90 => 296, 
						192 => 323, 
						100 => 19, 
						145 => 424, 
						17 => 294, 
						126 => 339, 
						207 => 324, 
						212 => 256, 
						175 => 485, 
						191 => 75, 
						24 => 376, 
						168 => 286, 
						134 => 435, 
						199 => 49, 
						149 => 221, 
						244 => 135, 
						200 => 206, 
						131 => 7, 
						132 => 453, 
						237 => 283, 
						133 => 434, 
						128 => 107, 
						241 => 92, 
						158 => 129, 
						219 => 415, 
						113 => 209, 
						6 => 468, 
						81 => 194, 
						120 => 351, 
						105 => 449, 
						70 => 329, 
						142 => 421, 
						11 => 175, 
						37 => 307, 
						98 => 247, 
						151 => 486, 
						13 => 77, 
						49 => 443, 
						179 => 101, 
						31 => 91, 
						84 => 273, 
						171 => 228, 
						176 => 72, 
						87 => 61, 
						248 => 271, 
						3 => 343, 
						68 => 162, 
						110 => 52, 
						165 => 12, 
						209 => 474, 
						63 => 31, 
						8 => 78, 
						123 => 60, 
						64 => 503, 
						54 => 501, 
						117 => 14, 
						234 => 98, 
						104 => 270, 
						35 => 327, 
						121 => 388, 
						41 => 299, 
						108 => 214, 
						211 => 310, 
						48 => 384, 
						33 => 442, 
						28 => 260, 
						55 => 331, 
						72 => 472, 
						220 => 304, 
						231 => 488, 
						178 => 390, 
						10 => 456, 
						99 => 33, 
						154 => 187, 
						115 => 115, 
						12 => 480, 
						232 => 53, 
						47 => 274, 
						216 => 183, 
						78 => 213, 
						247 => 493, 
						213 => 17, 
						46 => 208, 
						106 => 361, 
						157 => 360, 
						77 => 465, 
						203 => 408, 
						202 => 365, 
						4 => 514, 
						67 => 66, 
						29 => 74, 
						173 => 350, 
						127 => 317, 
						45 => 13, 
						170 => 235, 
						152 => 363, 
						144 => 347, 
						89 => 103, 
						34 => 100, 
						32 => 447, 
						162 => 131, 
						73 => 505, 
						174 => 83, 
						137 => 276, 
						65 => 412, 
						39 => 349, 
						183 => 496, 
						236 => 8, 
						189 => 65, 
						44 => 402, 
						136 => 280, 
						201 => 225, 
						92 => 108, 
						206 => 195, 
						93 => 378, 
						91 => 504, 
						242 => 182, 
						243 => 440, 
						1 => 374, 
						138 => 133, 
						125 => 346, 
						218 => 117, 
						85 => 5, 
						195 => 523, 
						59 => 18, 
						2 => 29, 
						57 => 152, 
						233 => 153, 
						101 => 462, 
						23 => 335, 
						208 => 158, 
						249 => 315, 
						177 => 59, 
						204 => 27, 
						52 => 482, 
						156 => 188, 
						86 => 516, 
						80 => 476, 
						36 => 428, 
						111 => 255, 
						107 => 222, 
						224 => 475, 
						82 => 186, 
						215 => 490, 
						7 => 217, 
						103 => 160, 
						53 => 70, 
						74 => 81, 
						42 => 79, 
						58 => 16, 
						16 => 287, 
						205 => 410, 
						198 => 364, 
						96 => 181, 
						214 => 489, 
						25 => 325, 
						69 => 461, 
						163 => 292, 
						27 => 519, 
						160 => 4, 
						187 => 463, 
						30 => 369, 
						210 => 436, 
						122 => 265, 
						50 => 134, 
						119 => 298, 
						230 => 513, 
						94 => 387, 
						190 => 426, 
						225 => 90, 
						129 => 448, 
						193 => 109, 
						18 => 30, 
						186 => 481, 
						130 => 372, 
						140 => 525, 
						250 => 348, 
						97 => 84, 
						239 => 291, 
						181 => 23, 
						159 => 32, 
						0 => 252, 
						61 => 344, 
						188 => 383, 
						51 => 309, 
						62 => 258, 
						223 => 457, 
						143 => 288, 
						184 => 431, 
						66 => 190, 
						147 => 3, 
						124 => 137, 
						9 => 22, 
						222 => 116, 
						114 => 454, 
						172 => 144, 
						240 => 368, 
						40 => 62, 
						5 => 95, 
						75 => 320, 
						166 => 240, 
						246 => 297, 
						56 => 262, 
						26 => 248, 
						221 => 243, 
						167 => 118, 
						227 => 508, 
						155 => 392, 
						235 => 302, 
						169 => 50, 
						14 => 105, 
						43 => 110, 
						229 => 199, 
						217 => 512, 
						60 => 185, 
						161 => 125, 
						79 => 151, 
						153 => 332, 
						245 => 57, 
						135 => 120, 
						22 => 305, 
						180 => 211, 
						_ => 230, 
					};
					continue;
				case 256:
					if (num5 <= 42)
					{
						num2 = 354;
						continue;
					}
					num3 = 44;
					num4 = 32;
					num = 173;
					num2 = 389;
					continue;
				case 485:
					if (true)
					{
						num2 = 87;
						continue;
					}
					goto case 48;
				case 426:
					num3 = 43;
					num4 = 75;
					num = 86;
					num2 = 106;
					continue;
				case 214:
					num4 = 48;
					num = 235;
					num2 = 342;
					continue;
				case 66:
					num3 = 34;
					num4 = 94;
					num = 82;
					num2 = 142;
					continue;
				case 3:
				case 5:
				case 13:
				case 17:
				case 18:
				case 19:
				case 32:
				case 33:
				case 36:
				case 52:
				case 59:
				case 77:
				case 81:
				case 103:
				case 112:
				case 115:
				case 120:
				case 131:
				case 133:
				case 151:
				case 153:
				case 175:
				case 183:
				case 197:
				case 236:
				case 252:
				case 260:
				case 265:
				case 273:
				case 274:
				case 293:
				case 315:
				case 331:
				case 348:
				case 359:
				case 362:
				case 378:
				case 384:
				case 390:
				case 424:
				case 448:
				case 462:
				case 476:
				case 486:
				case 488:
				case 489:
				case 496:
				case 504:
					num4 = 53;
					num = 152;
					num2 = 157;
					continue;
				case 221:
					if (num5 != 11)
					{
						num2 = 55;
						continue;
					}
					MainAxis.X = double.Parse(value);
					num3 = 14;
					num4 = 25;
					num = 175;
					num2 = 340;
					continue;
				case 522:
					num = 166;
					num2 = 114;
					continue;
				case 329:
					num4 = 16;
					num = 187;
					num2 = 330;
					continue;
				case 512:
					num4 = 100;
					num = 24;
					num2 = 308;
					continue;
				case 55:
					num = 134;
					num2 = 44;
					continue;
				case 209:
					if (false)
					{
						goto case 65;
					}
					goto case 408;
				case 188:
					num3 = 13;
					num4 = 54;
					num = 160;
					num2 = 47;
					continue;
				case 471:
					if (1 == 0)
					{
					}
					goto case 0;
				case 375:
					num = 198;
					num2 = 54;
					continue;
				case 343:
					return;
				case 11:
					num2 = 455;
					continue;
				case 85:
					num = 108;
					num2 = 184;
					continue;
				case 60:
					return;
				case 243:
					num3 = 32;
					num4 = 67;
					num = 223;
					num2 = 419;
					continue;
				case 299:
					if (num5 != 210)
					{
						num2 = 404;
						continue;
					}
					ExtrusionDirection.X = double.Parse(value);
					num3 = 30;
					num4 = 3;
					num = 192;
					num2 = 466;
					continue;
				case 404:
					num = 222;
					num2 = 196;
					continue;
				case 232:
					num4 = 98;
					num = 97;
					num2 = 88;
					continue;
				case 472:
					return;
				case 125:
					num4 = 105;
					num = 126;
					num2 = 159;
					continue;
				case 465:
					num3 = 38;
					num4 = 92;
					num = 186;
					num2 = 82;
					continue;
				case 468:
					num3 = 1;
					num4 = 58;
					num = 105;
					num2 = 40;
					continue;
				case 493:
					num4 = 35;
					num = 229;
					num2 = 212;
					continue;
				case 364:
					num4 = 13;
					num = 209;
					num2 = 498;
					continue;
				case 2:
				case 4:
				case 7:
				case 8:
				case 9:
				case 12:
				case 14:
				case 27:
				case 31:
				case 35:
				case 53:
				case 56:
				case 57:
				case 61:
				case 70:
				case 72:
				case 74:
				case 78:
				case 79:
				case 80:
				case 84:
				case 90:
				case 91:
				case 92:
				case 97:
				case 100:
				case 107:
				case 109:
				case 117:
				case 118:
				case 123:
				case 129:
				case 134:
				case 135:
				case 144:
				case 149:
				case 152:
				case 164:
				case 182:
				case 185:
				case 186:
				case 194:
				case 199:
				case 202:
				case 206:
				case 208:
				case 213:
				case 217:
				case 222:
				case 225:
				case 228:
				case 247:
				case 248:
				case 255:
				case 258:
				case 270:
				case 271:
				case 281:
				case 283:
				case 286:
				case 287:
				case 291:
				case 294:
				case 297:
				case 298:
				case 302:
				case 307:
				case 309:
				case 310:
				case 317:
				case 323:
				case 324:
				case 325:
				case 327:
				case 332:
				case 336:
				case 339:
				case 344:
				case 347:
				case 349:
				case 350:
				case 351:
				case 360:
				case 361:
				case 363:
				case 368:
				case 372:
				case 376:
				case 388:
				case 392:
				case 415:
				case 421:
				case 431:
				case 434:
				case 436:
				case 440:
				case 441:
				case 442:
				case 449:
				case 456:
				case 457:
				case 458:
				case 461:
				case 463:
				case 474:
				case 475:
				case 480:
				case 481:
				case 482:
				case 490:
				case 501:
				case 508:
				case 513:
				case 516:
				case 525:
					num = 136;
					num2 = 233;
					continue;
				case 396:
					num3 = 17;
					num4 = 22;
					num = 29;
					num2 = 68;
					continue;
				case 334:
					num = 4;
					num2 = 223;
					continue;
				case 48:
				case 87:
					num2 = 281;
					continue;
				case 369:
					num3 = 33;
					num4 = 14;
					num = 60;
					num2 = 10;
					continue;
				case 432:
					num = 205;
					num2 = 353;
					continue;
				case 235:
					if (num5 == 30)
					{
						Center.Z = double.Parse(value);
						num3 = 15;
						num4 = 83;
						num = 52;
						num2 = 241;
					}
					else
					{
						num2 = 229;
					}
					continue;
				case 505:
					return;
				case 83:
					return;
				case 412:
					return;
				case 326:
					num = 161;
					num2 = 337;
					continue;
				case 280:
					switch (num4)
					{
					case 1:
						num = 76;
						num2 = 38;
						break;
					case 105:
						num = 5;
						num2 = 156;
						break;
					case 31:
						num = 72;
						num2 = 139;
						break;
					case 91:
						num = 30;
						num2 = 166;
						break;
					case 15:
						num = 59;
						num2 = 459;
						break;
					case 23:
						num = 41;
						num2 = 20;
						break;
					case 92:
						num = 213;
						num2 = 438;
						break;
					case 104:
						num = 156;
						num2 = 242;
						break;
					case 71:
						num = 141;
						num2 = 1;
						break;
					case 81:
						num = 174;
						num2 = 141;
						break;
					case 88:
						num = 27;
						num2 = 155;
						break;
					case 4:
						num = 58;
						num2 = 102;
						break;
					case 57:
						num = 36;
						num2 = 484;
						break;
					case 69:
						num = 18;
						num2 = 341;
						break;
					case 11:
						num = 138;
						num2 = 507;
						break;
					case 12:
						num = 92;
						num2 = 264;
						break;
					case 106:
						num = 170;
						num2 = 356;
						break;
					case 103:
						num = 234;
						num2 = 0;
						break;
					case 63:
						num = 43;
						num2 = 170;
						break;
					case 8:
						num = 101;
						num2 = 86;
						break;
					case 9:
						num = 122;
						num2 = 313;
						break;
					case 80:
						num = 212;
						num2 = 517;
						break;
					case 52:
						num = 102;
						num2 = 524;
						break;
					case 7:
						num = 123;
						num2 = 318;
						break;
					case 35:
						num = 67;
						num2 = 451;
						break;
					case 77:
						num = 100;
						num2 = 386;
						break;
					case 101:
						num = 55;
						num2 = 430;
						break;
					case 0:
						num = 47;
						num2 = 267;
						break;
					case 49:
						num = 28;
						num2 = 154;
						break;
					case 111:
						num = 38;
						num2 = 147;
						break;
					case 70:
						num = 226;
						num2 = 143;
						break;
					case 18:
						num = 77;
						num2 = 191;
						break;
					case 98:
						num = 203;
						num2 = 178;
						break;
					case 93:
						num = 129;
						num2 = 385;
						break;
					case 97:
						num = 228;
						num2 = 437;
						break;
					case 36:
						num = 149;
						num2 = 499;
						break;
					case 14:
						num = 99;
						num2 = 423;
						break;
					case 100:
						num = 163;
						num2 = 64;
						break;
					case 75:
						num = 91;
						num2 = 328;
						break;
					case 66:
						num = 1;
						num2 = 446;
						break;
					case 50:
						num = 183;
						num2 = 167;
						break;
					case 107:
						num = 216;
						num2 = 471;
						break;
					case 19:
						num = 214;
						num2 = 193;
						break;
					case 28:
						num = 179;
						num2 = 176;
						break;
					case 54:
						num = 148;
						num2 = 26;
						break;
					case 85:
						num = 188;
						num2 = 215;
						break;
					case 10:
						num = 233;
						num2 = 121;
						break;
					case 47:
						num = 23;
						num2 = 224;
						break;
					case 5:
						num = 9;
						num2 = 171;
						break;
					case 84:
						num = 56;
						num2 = 37;
						break;
					case 90:
						num = 68;
						num2 = 401;
						break;
					case 20:
						num = 185;
						num2 = 521;
						break;
					case 53:
						num = 206;
						num2 = 439;
						break;
					case 60:
						num = 73;
						num2 = 314;
						break;
					case 33:
						num = 137;
						num2 = 515;
						break;
					case 13:
						num = 181;
						num2 = 34;
						break;
					case 22:
						num = 118;
						num2 = 285;
						break;
					case 76:
						num = 49;
						num2 = 99;
						break;
					case 39:
						num = 85;
						num2 = 259;
						break;
					case 110:
						num = 191;
						num2 = 254;
						break;
					case 72:
						num = 48;
						num2 = 311;
						break;
					case 65:
						num = 159;
						num2 = 405;
						break;
					case 102:
						num = 178;
						num2 = 203;
						break;
					case 6:
						num = 250;
						num2 = 464;
						break;
					case 94:
						num = 145;
						num2 = 177;
						break;
					case 2:
						num = 249;
						num2 = 89;
						break;
					case 59:
						num = 3;
						num2 = 289;
						break;
					case 48:
						num = 75;
						num2 = 397;
						break;
					case 73:
						num = 20;
						num2 = 161;
						break;
					case 64:
						num = 143;
						num2 = 445;
						break;
					case 25:
						num = 231;
						num2 = 111;
						break;
					case 82:
						num = 89;
						num2 = 400;
						break;
					case 37:
						num = 65;
						num2 = 358;
						break;
					case 44:
						num = 11;
						num2 = 45;
						break;
					case 62:
						num = 115;
						num2 = 357;
						break;
					case 29:
						num = 0;
						num2 = 119;
						break;
					case 74:
						num = 199;
						num2 = 219;
						break;
					case 32:
						num = 79;
						num2 = 165;
						break;
					default:
						num2 = 334;
						break;
					case 26:
						num = 83;
						num2 = 420;
						break;
					case 79:
						num = 84;
						num2 = 407;
						break;
					case 86:
						num = 162;
						num2 = 205;
						break;
					case 68:
						num = 114;
						num2 = 379;
						break;
					case 27:
						num = 2;
						num2 = 282;
						break;
					case 58:
						num = 80;
						num2 = 370;
						break;
					case 43:
						num = 147;
						num2 = 198;
						break;
					case 95:
						num = 109;
						num2 = 173;
						break;
					case 17:
						num = 135;
						num2 = 104;
						break;
					case 40:
						num = 93;
						num2 = 418;
						break;
					case 67:
						num = 177;
						num2 = 6;
						break;
					case 109:
						num = 113;
						num2 = 238;
						break;
					case 114:
						num = 96;
						num2 = 422;
						break;
					case 34:
						num = 6;
						num2 = 306;
						break;
					case 56:
						num = 190;
						num2 = 257;
						break;
					case 38:
						num = 19;
						num2 = 381;
						break;
					case 21:
						num = 45;
						num2 = 391;
						break;
					case 45:
						num = 169;
						num2 = 511;
						break;
					case 83:
						num = 13;
						num2 = 367;
						break;
					case 96:
						num = 103;
						num2 = 39;
						break;
					case 87:
						num = 88;
						num2 = 322;
						break;
					case 113:
						num = 151;
						num2 = 210;
						break;
					case 89:
						num = 14;
						num2 = 398;
						break;
					case 24:
						num = 202;
						num2 = 124;
						break;
					case 51:
						num = 125;
						num2 = 172;
						break;
					case 3:
						num = 74;
						num2 = 479;
						break;
					case 112:
						num = 208;
						num2 = 138;
						break;
					case 42:
						num = 189;
						num2 = 67;
						break;
					case 61:
						num = 132;
						num2 = 279;
						break;
					case 41:
						num = 66;
						num2 = 295;
						break;
					case 46:
						num = 94;
						num2 = 414;
						break;
					case 78:
						num = 154;
						num2 = 269;
						break;
					case 55:
						num = 40;
						num2 = 429;
						break;
					case 16:
						num = 116;
						num2 = 319;
						break;
					case 99:
						num = 110;
						num2 = 413;
						break;
					case 108:
						num = 221;
						num2 = 220;
						break;
					case 30:
						num = 22;
						num2 = 41;
						break;
					}
					continue;
				case 108:
					return;
				case 110:
					num3 = 6;
					num4 = 8;
					num = 81;
					num2 = 518;
					continue;
				case 195:
					switch (num3)
					{
					case 26:
						num4 = 56;
						num = 17;
						num2 = 227;
						break;
					case 42:
						num4 = 7;
						num = 119;
						num2 = 204;
						break;
					case 30:
						num4 = 114;
						num = 39;
						num2 = 460;
						break;
					case 23:
						num4 = 26;
						num = 238;
						num2 = 470;
						break;
					case 36:
						num4 = 4;
						num = 53;
						num2 = 409;
						break;
					case 25:
						num4 = 110;
						num = 12;
						num2 = 272;
						break;
					case 32:
						num4 = 106;
						num = 224;
						num2 = 275;
						break;
					case 27:
						num4 = 87;
						num = 51;
						num2 = 207;
						break;
					case 1:
						num4 = 74;
						num = 8;
						num2 = 251;
						break;
					case 16:
						num4 = 80;
						num = 155;
						num2 = 509;
						break;
					case 2:
						num4 = 47;
						num = 69;
						num2 = 76;
						break;
					case 20:
						num4 = 31;
						num = 242;
						num2 = 352;
						break;
					case 12:
						num4 = 84;
						num = 236;
						num2 = 126;
						break;
					case 14:
						num4 = 85;
						num = 240;
						num2 = 189;
						break;
					case 38:
						num4 = 51;
						num = 210;
						num2 = 526;
						break;
					case 17:
						num4 = 71;
						num = 168;
						num2 = 244;
						break;
					case 6:
						num4 = 70;
						num = 120;
						num2 = 168;
						break;
					case 31:
						num4 = 69;
						num = 239;
						num2 = 237;
						break;
					case 43:
						num4 = 108;
						num = 248;
						num2 = 73;
						break;
					case 5:
						num4 = 46;
						num = 34;
						num2 = 113;
						break;
					case 35:
						num4 = 89;
						num = 241;
						num2 = 406;
						break;
					case 13:
						num4 = 103;
						num = 246;
						num2 = 132;
						break;
					case 24:
						num4 = 96;
						num = 107;
						num2 = 380;
						break;
					case 9:
						num4 = 88;
						num = 133;
						num2 = 492;
						break;
					case 29:
						num4 = 18;
						num = 244;
						num2 = 216;
						break;
					case 19:
						num4 = 36;
						num = 87;
						num2 = 28;
						break;
					case 28:
						num4 = 112;
						num = 157;
						num2 = 261;
						break;
					case 10:
						num4 = 24;
						num = 215;
						num2 = 416;
						break;
					case 0:
						num4 = 27;
						num = 42;
						num2 = 71;
						break;
					case 33:
						num4 = 30;
						num = 15;
						num2 = 249;
						break;
					default:
						num2 = 375;
						break;
					case 44:
						num4 = 23;
						num = 57;
						num2 = 218;
						break;
					case 22:
						num4 = 59;
						num = 98;
						num2 = 127;
						break;
					case 7:
						num4 = 37;
						num = 204;
						num2 = 321;
						break;
					case 46:
						num4 = 20;
						num = 54;
						num2 = 25;
						break;
					case 3:
						num4 = 45;
						num = 104;
						num2 = 63;
						break;
					case 40:
						num4 = 66;
						num = 37;
						num2 = 69;
						break;
					case 21:
						num4 = 55;
						num = 230;
						num2 = 510;
						break;
					case 8:
						num4 = 41;
						num = 144;
						num2 = 179;
						break;
					case 18:
						num4 = 34;
						num = 227;
						num2 = 520;
						break;
					case 41:
						num4 = 104;
						num = 193;
						num2 = 192;
						break;
					case 37:
						num4 = 76;
						num = 117;
						num2 = 263;
						break;
					case 47:
						num4 = 12;
						num = 131;
						num2 = 338;
						break;
					case 15:
						num4 = 81;
						num = 176;
						num2 = 277;
						break;
					case 39:
						num4 = 52;
						num = 150;
						num2 = 491;
						break;
					case 34:
						num4 = 95;
						num = 16;
						num2 = 130;
						break;
					case 45:
						num4 = 5;
						num = 61;
						num2 = 303;
						break;
					case 4:
						num4 = 64;
						num = 197;
						num2 = 500;
						break;
					case 11:
						num4 = 60;
						num = 140;
						num2 = 301;
						break;
					}
					continue;
				case 23:
				case 137:
					base.ParseGroupCode(groupcode, value);
					num5 = groupcode;
					num3 = 46;
					num4 = 101;
					num = 25;
					num2 = 355;
					continue;
				case 374:
					return;
				case 346:
					return;
				case 523:
					if (true)
					{
						num2 = 522;
						continue;
					}
					goto case 240;
				case 428:
					num3 = 26;
					num4 = 97;
					num = 201;
					num2 = 145;
					continue;
				case 29:
					return;
				case 335:
					if (num5 <= 11)
					{
						num2 = 326;
						continue;
					}
					num3 = 35;
					num4 = 49;
					num = 146;
					num2 = 487;
					continue;
				case 403:
					num3 = 25;
					num4 = 65;
					num = 165;
					num2 = 128;
					continue;
				case 190:
					num3 = 2;
					num4 = 102;
					num = 200;
					num2 = 433;
					continue;
				case 229:
					num = 70;
					num2 = 21;
					continue;
				case 160:
					return;
				case 163:
					num3 = 27;
					num4 = 1;
					num = 142;
					num2 = 452;
					continue;
				case 158:
					num3 = 3;
					num4 = 93;
					num = 26;
					num2 = 268;
					continue;
				case 16:
					if (num5 != 230)
					{
						num2 = 253;
						continue;
					}
					ExtrusionDirection.Z = double.Parse(value);
					num3 = 20;
					num4 = 62;
					num = 196;
					num2 = 497;
					continue;
				case 65:
					num2 = 58;
					continue;
				case 181:
					return;
				case 101:
					num3 = 10;
					num4 = 50;
					num = 207;
					num2 = 96;
					continue;
				case 253:
					num = 64;
					num2 = 478;
					continue;
				case 148:
					num = 220;
					num2 = 200;
					continue;
				case 519:
					switch (num5)
					{
					case 40:
						AxisRatio = double.Parse(value);
						num3 = 0;
						num4 = 2;
						num = 121;
						num2 = 316;
						break;
					case 42:
						EndParam = double.Parse(value);
						num3 = 42;
						num4 = 11;
						num = 63;
						num2 = 371;
						break;
					case 41:
						StartParam = double.Parse(value);
						num3 = 22;
						num4 = 86;
						num = 127;
						num2 = 15;
						break;
					default:
						num2 = 250;
						break;
					}
					continue;
				case 211:
					num4 = 57;
					num = 243;
					num2 = 473;
					continue;
				case 98:
					num3 = 19;
					num4 = 10;
					num = 128;
					num2 = 373;
					continue;
				case 305:
					num3 = 45;
					num4 = 107;
					num = 31;
					num2 = 483;
					continue;
				case 365:
					num3 = 11;
					num4 = 43;
					num = 225;
					num2 = 246;
					continue;
				case 116:
					num4 = 78;
					num = 46;
					num2 = 467;
					continue;
				case 95:
					num3 = 12;
					num4 = 72;
					num = 245;
					num2 = 43;
					continue;
				case 320:
					num3 = 8;
					num = 195;
					num2 = 495;
					continue;
				case 435:
					num4 = 28;
					num = 167;
					num2 = 239;
					continue;
				case 387:
					return;
				case 292:
					num3 = 28;
					num4 = 40;
					num = 232;
					num2 = 180;
					continue;
				case 399:
					num3 = 36;
					num4 = 99;
					num = 35;
					num2 = 24;
					continue;
				case 30:
					num3 = 21;
					num4 = 38;
					num = 112;
					num2 = 266;
					continue;
				case 383:
					return;
				case 288:
					if (num5 == 10)
					{
						Center.X = double.Parse(value);
						num3 = 47;
						num4 = 113;
						num = 219;
						num2 = 427;
					}
					else
					{
						num2 = 148;
					}
					continue;
				case 51:
					num = 90;
					num2 = 345;
					continue;
				case 62:
					if (num5 == 21)
					{
						MainAxis.Y = double.Parse(value);
						num3 = 40;
						num4 = 77;
						num = 71;
						num2 = 290;
					}
					else
					{
						num2 = 146;
					}
					continue;
				case 408:
					num3 = 23;
					num4 = 39;
					num = 78;
					num2 = 333;
					continue;
				case 50:
					if (num5 == 31)
					{
						MainAxis.Z = double.Parse(value);
						num3 = 24;
						num4 = 21;
						num = 172;
						num2 = 94;
					}
					else
					{
						num2 = 432;
					}
					continue;
				case 105:
					if (num5 == 20)
					{
						Center.Y = double.Parse(value);
						num3 = 7;
						num4 = 44;
						num = 62;
						num2 = 278;
					}
					else
					{
						num2 = 51;
					}
					continue;
				case 296:
					num4 = 61;
					num = 218;
					num2 = 395;
					continue;
				case 226:
					num = 247;
					num2 = 122;
					continue;
				case 262:
					num3 = 4;
					num4 = 82;
					num = 106;
					num2 = 174;
					continue;
				case 276:
					num3 = 29;
					num4 = 19;
					num = 139;
					num2 = 169;
					continue;
				case 162:
				case 514:
					num = 124;
					num2 = 394;
					continue;
				}
				break;
			}
		}
	}
}
