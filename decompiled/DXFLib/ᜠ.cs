using System.Diagnostics;
using System.Runtime.CompilerServices;
using DXFLib;

[_173A("SHAPE")]
internal class ᜠ : DXFEntity
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double m_ᜀ;

	private DXFPoint m_ᜁ = new DXFPoint();

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double m_ᜂ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string m_ᜃ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double m_ᜄ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double m_ᜅ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double m_ᜆ;

	private DXFPoint m_ᜇ = new DXFPoint();

	[SpecialName]
	[CompilerGenerated]
	public double ᜅ()
	{
		return this.m_ᜀ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void ᜄ(double A_0)
	{
		this.m_ᜀ = A_0;
	}

	[SpecialName]
	public DXFPoint ᜁ()
	{
		return this.m_ᜁ;
	}

	[SpecialName]
	[CompilerGenerated]
	public double ᜆ()
	{
		return this.m_ᜂ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void ᜂ(double A_0)
	{
		this.m_ᜂ = A_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string ᜄ()
	{
		return this.m_ᜃ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void ᜀ(string A_0)
	{
		this.m_ᜃ = A_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double ᜇ()
	{
		return this.m_ᜄ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void ᜃ(double A_0)
	{
		this.m_ᜄ = A_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double ᜂ()
	{
		return this.m_ᜅ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void ᜀ(double A_0)
	{
		this.m_ᜅ = A_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double ᜃ()
	{
		return this.m_ᜆ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void ᜁ(double A_0)
	{
		this.m_ᜆ = A_0;
	}

	[SpecialName]
	public DXFPoint ᜀ()
	{
		return this.m_ᜇ;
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
			int num2 = 384;
			while (true)
			{
				switch (num2)
				{
				case 384:
					switch (num)
					{
					default:
						num2 = 239;
						continue;
					case 0:
						break;
					}
					goto case 239;
				case 495:
					num4 = 41;
					num = 57;
					num2 = 125;
					continue;
				case 243:
					num4 = 112;
					num = 246;
					num2 = 167;
					continue;
				case 371:
					return;
				case 498:
					num3 = 27;
					num4 = 89;
					num = 179;
					num2 = 1;
					continue;
				case 234:
					num3 = 1;
					num4 = 15;
					num = 70;
					num2 = 307;
					continue;
				case 186:
					if (num5 != 220)
					{
						num2 = 164;
						continue;
					}
					ᜀ().Y = double.Parse(value);
					num3 = 9;
					num4 = 51;
					num = 89;
					num2 = 102;
					continue;
				case 61:
					num3 = 31;
					num4 = 65;
					num = 227;
					num2 = 295;
					continue;
				case 82:
					num = 85;
					num2 = 222;
					continue;
				case 443:
					num4 = 5;
					num = 220;
					num2 = 92;
					continue;
				case 71:
					num3 = 16;
					num4 = 66;
					num = 232;
					num2 = 514;
					continue;
				case 112:
					num3 = 34;
					num4 = 93;
					num = 49;
					num2 = 136;
					continue;
				case 131:
					return;
				case 130:
					num = 59;
					num2 = 472;
					continue;
				case 521:
					num3 = 36;
					num4 = 42;
					num = 241;
					num2 = 402;
					continue;
				case 433:
					num = 181;
					num2 = 326;
					continue;
				case 93:
					num4 = 52;
					num = 214;
					num2 = 54;
					continue;
				case 439:
					num = 185;
					num2 = 354;
					continue;
				case 116:
					if (num5 <= 41)
					{
						num2 = 430;
						continue;
					}
					num3 = 40;
					num4 = 46;
					num = 222;
					num2 = 442;
					continue;
				case 44:
					num4 = 38;
					num = 157;
					num2 = 229;
					continue;
				case 512:
					num3 = 0;
					num4 = 19;
					num = 101;
					num2 = 491;
					continue;
				case 334:
				case 426:
					num4 = 26;
					num = 37;
					num2 = 117;
					continue;
				case 0:
				case 1:
				case 3:
				case 9:
				case 19:
				case 21:
				case 23:
				case 25:
				case 26:
				case 28:
				case 29:
				case 30:
				case 32:
				case 33:
				case 34:
				case 35:
				case 36:
				case 37:
				case 38:
				case 39:
				case 41:
				case 42:
				case 43:
				case 46:
				case 49:
				case 50:
				case 52:
				case 54:
				case 56:
				case 57:
				case 58:
				case 59:
				case 60:
				case 64:
				case 65:
				case 67:
				case 68:
				case 76:
				case 77:
				case 81:
				case 83:
				case 85:
				case 86:
				case 87:
				case 89:
				case 92:
				case 94:
				case 97:
				case 100:
				case 102:
				case 104:
				case 108:
				case 110:
				case 114:
				case 115:
				case 117:
				case 118:
				case 119:
				case 120:
				case 121:
				case 122:
				case 123:
				case 125:
				case 126:
				case 136:
				case 141:
				case 142:
				case 145:
				case 147:
				case 149:
				case 150:
				case 152:
				case 153:
				case 156:
				case 157:
				case 158:
				case 159:
				case 160:
				case 165:
				case 167:
				case 170:
				case 171:
				case 172:
				case 173:
				case 175:
				case 176:
				case 178:
				case 182:
				case 183:
				case 185:
				case 188:
				case 189:
				case 191:
				case 192:
				case 193:
				case 199:
				case 200:
				case 201:
				case 203:
				case 210:
				case 211:
				case 212:
				case 214:
				case 215:
				case 217:
				case 219:
				case 220:
				case 221:
				case 222:
				case 223:
				case 224:
				case 229:
				case 230:
				case 232:
				case 236:
				case 238:
				case 240:
				case 246:
				case 248:
				case 250:
				case 256:
				case 257:
				case 258:
				case 260:
				case 261:
				case 262:
				case 267:
				case 268:
				case 269:
				case 271:
				case 273:
				case 274:
				case 275:
				case 277:
				case 278:
				case 284:
				case 285:
				case 287:
				case 288:
				case 289:
				case 291:
				case 292:
				case 295:
				case 296:
				case 298:
				case 299:
				case 302:
				case 306:
				case 307:
				case 311:
				case 313:
				case 314:
				case 315:
				case 318:
				case 320:
				case 321:
				case 322:
				case 325:
				case 326:
				case 329:
				case 330:
				case 331:
				case 332:
				case 336:
				case 340:
				case 343:
				case 345:
				case 346:
				case 351:
				case 354:
				case 357:
				case 360:
				case 363:
				case 367:
				case 368:
				case 369:
				case 374:
				case 375:
				case 376:
				case 378:
				case 379:
				case 380:
				case 381:
				case 383:
				case 385:
				case 389:
				case 390:
				case 391:
				case 395:
				case 396:
				case 398:
				case 399:
				case 401:
				case 402:
				case 403:
				case 404:
				case 406:
				case 407:
				case 411:
				case 412:
				case 413:
				case 419:
				case 422:
				case 423:
				case 424:
				case 425:
				case 428:
				case 432:
				case 434:
				case 437:
				case 442:
				case 447:
				case 448:
				case 458:
				case 459:
				case 460:
				case 461:
				case 462:
				case 463:
				case 464:
				case 465:
				case 466:
				case 469:
				case 472:
				case 473:
				case 474:
				case 475:
				case 476:
				case 478:
				case 479:
				case 480:
				case 481:
				case 483:
				case 491:
				case 493:
				case 494:
				case 501:
				case 502:
				case 504:
				case 506:
				case 509:
				case 514:
				case 515:
				case 517:
				case 519:
				case 520:
				case 523:
				case 524:
				case 525:
				case 526:
					num2 = 162;
					continue;
				case 162:
					num2 = num switch
					{
						236 => 415, 
						214 => 161, 
						110 => 492, 
						226 => 146, 
						118 => 177, 
						229 => 96, 
						37 => 198, 
						197 => 371, 
						31 => 95, 
						70 => 453, 
						25 => 133, 
						104 => 235, 
						132 => 249, 
						128 => 186, 
						22 => 516, 
						246 => 72, 
						112 => 349, 
						44 => 4, 
						237 => 237, 
						107 => 131, 
						187 => 143, 
						67 => 180, 
						61 => 485, 
						240 => 116, 
						185 => 187, 
						62 => 342, 
						6 => 10, 
						17 => 477, 
						137 => 266, 
						93 => 253, 
						30 => 14, 
						247 => 417, 
						21 => 361, 
						114 => 169, 
						245 => 416, 
						140 => 99, 
						16 => 400, 
						122 => 218, 
						18 => 521, 
						126 => 377, 
						14 => 124, 
						244 => 455, 
						207 => 112, 
						141 => 347, 
						123 => 174, 
						73 => 139, 
						50 => 79, 
						45 => 234, 
						57 => 364, 
						106 => 392, 
						116 => 328, 
						202 => 20, 
						222 => 6, 
						133 => 134, 
						171 => 73, 
						83 => 70, 
						46 => 470, 
						0 => 323, 
						68 => 282, 
						159 => 511, 
						65 => 196, 
						200 => 144, 
						26 => 98, 
						86 => 283, 
						136 => 107, 
						162 => 279, 
						134 => 512, 
						151 => 393, 
						217 => 132, 
						80 => 16, 
						227 => 154, 
						82 => 409, 
						170 => 155, 
						24 => 297, 
						117 => 138, 
						40 => 486, 
						210 => 353, 
						43 => 309, 
						169 => 499, 
						55 => 66, 
						230 => 137, 
						215 => 264, 
						29 => 93, 
						64 => 31, 
						248 => 449, 
						235 => 241, 
						196 => 457, 
						144 => 324, 
						32 => 452, 
						250 => 244, 
						201 => 348, 
						241 => 208, 
						135 => 290, 
						49 => 24, 
						212 => 414, 
						102 => 387, 
						223 => 135, 
						203 => 495, 
						3 => 522, 
						121 => 231, 
						220 => 436, 
						91 => 255, 
						155 => 71, 
						242 => 163, 
						221 => 259, 
						160 => 213, 
						58 => 435, 
						165 => 281, 
						219 => 373, 
						35 => 456, 
						167 => 84, 
						166 => 294, 
						11 => 503, 
						54 => 327, 
						211 => 500, 
						77 => 484, 
						231 => 245, 
						97 => 386, 
						180 => 18, 
						190 => 489, 
						105 => 48, 
						89 => 366, 
						205 => 47, 
						183 => 312, 
						52 => 335, 
						41 => 505, 
						78 => 11, 
						108 => 233, 
						81 => 507, 
						184 => 441, 
						142 => 105, 
						87 => 252, 
						233 => 194, 
						158 => 488, 
						143 => 451, 
						156 => 333, 
						148 => 405, 
						152 => 303, 
						59 => 243, 
						74 => 8, 
						168 => 7, 
						191 => 80, 
						90 => 179, 
						56 => 418, 
						4 => 454, 
						174 => 127, 
						38 => 338, 
						2 => 205, 
						12 => 365, 
						239 => 420, 
						186 => 356, 
						213 => 319, 
						164 => 181, 
						71 => 352, 
						125 => 358, 
						225 => 69, 
						218 => 263, 
						95 => 301, 
						28 => 445, 
						8 => 12, 
						115 => 471, 
						138 => 496, 
						163 => 440, 
						19 => 427, 
						9 => 317, 
						206 => 75, 
						238 => 397, 
						23 => 304, 
						101 => 2, 
						198 => 270, 
						130 => 226, 
						48 => 518, 
						75 => 209, 
						157 => 225, 
						119 => 382, 
						127 => 22, 
						120 => 497, 
						146 => 74, 
						94 => 207, 
						33 => 151, 
						149 => 443, 
						47 => 408, 
						79 => 316, 
						72 => 254, 
						98 => 51, 
						27 => 410, 
						42 => 276, 
						5 => 88, 
						188 => 227, 
						195 => 300, 
						51 => 362, 
						63 => 510, 
						92 => 280, 
						179 => 308, 
						99 => 305, 
						36 => 111, 
						69 => 337, 
						216 => 394, 
						192 => 372, 
						96 => 339, 
						124 => 197, 
						34 => 53, 
						234 => 45, 
						131 => 78, 
						193 => 13, 
						129 => 265, 
						243 => 216, 
						66 => 195, 
						13 => 206, 
						208 => 184, 
						228 => 128, 
						161 => 310, 
						76 => 55, 
						88 => 355, 
						145 => 438, 
						182 => 508, 
						175 => 168, 
						100 => 450, 
						172 => 513, 
						176 => 467, 
						7 => 190, 
						20 => 61, 
						84 => 242, 
						249 => 498, 
						147 => 444, 
						111 => 202, 
						1 => 388, 
						199 => 482, 
						204 => 166, 
						60 => 44, 
						113 => 106, 
						153 => 429, 
						139 => 359, 
						173 => 27, 
						194 => 350, 
						150 => 446, 
						10 => 17, 
						103 => 109, 
						15 => 421, 
						189 => 113, 
						224 => 103, 
						39 => 431, 
						181 => 487, 
						53 => 148, 
						109 => 247, 
						178 => 40, 
						232 => 293, 
						154 => 228, 
						177 => 5, 
						209 => 91, 
						85 => 490, 
						_ => 334, 
					};
					continue;
				case 400:
					if (num5 <= 51)
					{
						num2 = 433;
						continue;
					}
					num3 = 20;
					num4 = 110;
					num = 105;
					num2 = 425;
					continue;
				case 218:
					if (true)
					{
						num2 = 140;
						continue;
					}
					goto case 101;
				case 394:
					num3 = 24;
					num4 = 7;
					num = 206;
					num2 = 517;
					continue;
				case 348:
					num4 = 72;
					num = 103;
					num2 = 29;
					continue;
				case 18:
					num3 = 45;
					num4 = 106;
					num = 48;
					num2 = 351;
					continue;
				case 5:
				case 11:
				case 16:
				case 40:
				case 47:
				case 84:
				case 95:
				case 107:
				case 128:
				case 133:
				case 144:
				case 163:
				case 177:
				case 184:
				case 231:
				case 237:
				case 254:
				case 255:
				case 263:
				case 265:
				case 279:
				case 280:
				case 281:
				case 290:
				case 301:
				case 319:
				case 333:
				case 339:
				case 342:
				case 349:
				case 352:
				case 353:
				case 361:
				case 365:
				case 387:
				case 397:
				case 414:
				case 417:
				case 418:
				case 435:
				case 441:
				case 454:
				case 467:
				case 471:
				case 496:
				case 497:
				case 516:
				case 522:
					num4 = 57;
					num = 52;
					num2 = 345;
					continue;
				case 347:
					if (num5 != 10)
					{
						num2 = 341;
						continue;
					}
					ᜁ().X = double.Parse(value);
					num3 = 35;
					num4 = 13;
					num = 145;
					num2 = 119;
					continue;
				case 204:
					num = 60;
					num2 = 141;
					continue;
				case 511:
					num4 = 74;
					num = 195;
					num2 = 378;
					continue;
				case 487:
					num4 = 81;
					num = 126;
					num2 = 260;
					continue;
				case 341:
					num = 244;
					num2 = 278;
					continue;
				case 317:
					num3 = 30;
					num4 = 47;
					num = 188;
					num2 = 42;
					continue;
				case 272:
					if (1 == 0)
					{
					}
					goto case 0;
				case 344:
					num = 47;
					num2 = 28;
					continue;
				case 138:
					return;
				case 239:
					num2 = 426;
					continue;
				case 430:
					num = 201;
					num2 = 203;
					continue;
				case 264:
					return;
				case 27:
					num3 = 22;
					num4 = 111;
					num = 182;
					num2 = 314;
					continue;
				case 244:
					if (num5 == 210)
					{
						ᜀ().X = double.Parse(value);
						num3 = 14;
						num4 = 30;
						num = 32;
						num2 = 26;
					}
					else
					{
						num2 = 63;
					}
					continue;
				case 63:
					num = 84;
					num2 = 479;
					continue;
				case 187:
					num4 = 82;
					num = 243;
					num2 = 171;
					continue;
				case 135:
					return;
				case 247:
					num4 = 86;
					num = 245;
					num2 = 108;
					continue;
				case 500:
					num3 = 28;
					num4 = 90;
					num = 234;
					num2 = 502;
					continue;
				case 70:
					num3 = 43;
					num4 = 102;
					num = 68;
					num2 = 331;
					continue;
				case 456:
					num4 = 97;
					num = 39;
					num2 = 269;
					continue;
				case 408:
					num4 = 23;
					num = 169;
					num2 = 267;
					continue;
				case 2:
				case 4:
				case 6:
				case 7:
				case 10:
				case 13:
				case 14:
				case 17:
				case 20:
				case 22:
				case 24:
				case 31:
				case 45:
				case 48:
				case 51:
				case 66:
				case 69:
				case 72:
				case 74:
				case 75:
				case 78:
				case 79:
				case 96:
				case 98:
				case 99:
				case 106:
				case 109:
				case 111:
				case 124:
				case 127:
				case 132:
				case 134:
				case 137:
				case 139:
				case 148:
				case 151:
				case 154:
				case 155:
				case 161:
				case 169:
				case 174:
				case 180:
				case 195:
				case 196:
				case 197:
				case 198:
				case 202:
				case 208:
				case 209:
				case 213:
				case 216:
				case 225:
				case 226:
				case 227:
				case 228:
				case 233:
				case 235:
				case 249:
				case 251:
				case 259:
				case 270:
				case 282:
				case 283:
				case 293:
				case 294:
				case 297:
				case 300:
				case 305:
				case 308:
				case 309:
				case 310:
				case 323:
				case 324:
				case 327:
				case 328:
				case 335:
				case 338:
				case 350:
				case 355:
				case 356:
				case 359:
				case 364:
				case 366:
				case 372:
				case 373:
				case 377:
				case 392:
				case 405:
				case 409:
				case 410:
				case 416:
				case 427:
				case 431:
				case 436:
				case 438:
				case 440:
				case 444:
				case 446:
				case 449:
				case 450:
				case 451:
				case 452:
				case 453:
				case 457:
				case 470:
				case 477:
				case 485:
				case 489:
				case 492:
				case 499:
				case 503:
				case 505:
				case 508:
				case 510:
				case 518:
					num = 74;
					num2 = 158;
					continue;
				case 146:
					num3 = 47;
					num4 = 87;
					num = 190;
					num2 = 159;
					continue;
				case 129:
					num = 97;
					num2 = 463;
					continue;
				case 101:
				case 140:
					num2 = 251;
					continue;
				case 362:
					num3 = 44;
					num4 = 103;
					num = 53;
					num2 = 147;
					continue;
				case 286:
					num = 149;
					num2 = 336;
					continue;
				case 312:
					switch (num5)
					{
					case 40:
						ᜂ(double.Parse(value));
						num3 = 33;
						num4 = 6;
						num = 132;
						num2 = 274;
						break;
					default:
						num2 = 15;
						break;
					case 39:
						ᜄ(double.Parse(value));
						num3 = 4;
						num4 = 37;
						num = 133;
						num2 = 19;
						break;
					case 41:
						ᜀ(double.Parse(value));
						num4 = 83;
						num = 131;
						num2 = 217;
						break;
					}
					continue;
				case 507:
					if (0 == 0)
					{
						goto case 44;
					}
					goto case 181;
				case 105:
					return;
				case 252:
					return;
				case 488:
					return;
				case 303:
					if (true)
					{
						num2 = 439;
						continue;
					}
					goto case 73;
				case 468:
					num = 109;
					num2 = 464;
					continue;
				case 8:
					switch (num4)
					{
					case 99:
						num = 237;
						num2 = 85;
						break;
					case 86:
						num = 199;
						num2 = 380;
						break;
					case 29:
						num = 223;
						num2 = 214;
						break;
					case 5:
						num = 51;
						num2 = 288;
						break;
					case 66:
						num = 71;
						num2 = 396;
						break;
					case 114:
						num = 250;
						num2 = 389;
						break;
					case 90:
						num = 167;
						num2 = 501;
						break;
					case 55:
						num = 9;
						num2 = 315;
						break;
					case 64:
						num = 107;
						num2 = 385;
						break;
					case 62:
						num = 87;
						num2 = 157;
						break;
					case 113:
						num = 5;
						num2 = 64;
						break;
					case 107:
						num = 94;
						num2 = 357;
						break;
					case 21:
						num = 23;
						num2 = 306;
						break;
					case 48:
						num = 34;
						num2 = 404;
						break;
					case 105:
						num = 12;
						num2 = 35;
						break;
					case 14:
						num = 191;
						num2 = 461;
						break;
					case 101:
						num = 183;
						num2 = 50;
						break;
					case 40:
						num = 235;
						num2 = 94;
						break;
					case 112:
						num = 224;
						num2 = 432;
						break;
					case 60:
						num = 95;
						num2 = 504;
						break;
					case 15:
						num = 92;
						num2 = 419;
						break;
					case 25:
						num = 16;
						num2 = 261;
						break;
					case 44:
						num = 128;
						num2 = 176;
						break;
					case 61:
						num = 215;
						num2 = 473;
						break;
					case 97:
						num = 180;
						num2 = 240;
						break;
					case 6:
						num = 247;
						num2 = 0;
						break;
					case 16:
						num = 102;
						num2 = 142;
						break;
					case 42:
						num = 58;
						num2 = 32;
						break;
					case 100:
						num = 212;
						num2 = 465;
						break;
					case 38:
						num = 22;
						num2 = 447;
						break;
					case 50:
						num = 226;
						num2 = 525;
						break;
					case 28:
						num = 211;
						num2 = 494;
						break;
					case 82:
						num = 77;
						num2 = 330;
						break;
					case 78:
						num = 96;
						num2 = 56;
						break;
					case 24:
						num = 25;
						num2 = 277;
						break;
					case 92:
						num = 141;
						num2 = 199;
						break;
					case 103:
						num = 91;
						num2 = 474;
						break;
					case 81:
						num = 42;
						num2 = 86;
						break;
					case 7:
						num = 4;
						num2 = 192;
						break;
					case 35:
						num = 2;
						num2 = 422;
						break;
					case 88:
						num = 156;
						num2 = 520;
						break;
					case 80:
						num = 165;
						num2 = 272;
						break;
					case 12:
						num = 72;
						num2 = 220;
						break;
					case 20:
						num = 151;
						num2 = 121;
						break;
					case 47:
						num = 118;
						num2 = 381;
						break;
					case 0:
						num = 76;
						num2 = 250;
						break;
					case 8:
						num = 218;
						num2 = 325;
						break;
					case 85:
						num = 28;
						num2 = 375;
						break;
					case 18:
						num = 20;
						num2 = 33;
						break;
					case 77:
						num = 153;
						num2 = 232;
						break;
					case 26:
						num = 40;
						num2 = 262;
						break;
					case 79:
						num = 240;
						num2 = 100;
						break;
					case 57:
						num = 90;
						num2 = 469;
						break;
					case 94:
						num = 142;
						num2 = 483;
						break;
					case 52:
						num = 233;
						num2 = 46;
						break;
					case 23:
						num = 13;
						num2 = 219;
						break;
					case 87:
						num = 31;
						num2 = 185;
						break;
					case 75:
						num = 134;
						num2 = 30;
						break;
					case 31:
						num = 213;
						num2 = 332;
						break;
					case 49:
						num = 18;
						num2 = 215;
						break;
					case 43:
						num = 135;
						num2 = 182;
						break;
					case 17:
						num = 208;
						num2 = 320;
						break;
					case 76:
						num = 121;
						num2 = 156;
						break;
					case 46:
						num = 129;
						num2 = 412;
						break;
					case 106:
						num = 21;
						num2 = 170;
						break;
					case 30:
						num = 115;
						num2 = 76;
						break;
					case 22:
						num = 117;
						num2 = 313;
						break;
					case 72:
						num = 204;
						num2 = 39;
						break;
					case 19:
						num = 112;
						num2 = 434;
						break;
					case 1:
						num = 175;
						num2 = 36;
						break;
					case 96:
						num = 3;
						num2 = 390;
						break;
					case 104:
						num = 78;
						num2 = 481;
						break;
					case 70:
						num = 158;
						num2 = 122;
						break;
					case 13:
						num = 200;
						num2 = 58;
						break;
					case 73:
						num = 242;
						num2 = 149;
						break;
					case 93:
						num = 228;
						num2 = 200;
						break;
					case 67:
						num = 207;
						num2 = 257;
						break;
					case 110:
						num = 178;
						num2 = 406;
						break;
					default:
						num2 = 129;
						break;
					case 53:
						num = 197;
						num2 = 246;
						break;
					case 65:
						num = 80;
						num2 = 363;
						break;
					case 51:
						num = 184;
						num2 = 478;
						break;
					case 41:
						num = 249;
						num2 = 236;
						break;
					case 11:
						num = 125;
						num2 = 506;
						break;
					case 102:
						num = 238;
						num2 = 153;
						break;
					case 71:
						num = 176;
						num2 = 23;
						break;
					case 39:
						num = 236;
						num2 = 379;
						break;
					case 89:
						num = 177;
						num2 = 289;
						break;
					case 63:
						num = 56;
						num2 = 172;
						break;
					case 111:
						num = 138;
						num2 = 173;
						break;
					case 108:
						num = 171;
						num2 = 466;
						break;
					case 36:
						num = 79;
						num2 = 275;
						break;
					case 95:
						num = 83;
						num2 = 3;
						break;
					case 2:
						num = 216;
						num2 = 43;
						break;
					case 59:
						num = 62;
						num2 = 475;
						break;
					case 9:
						num = 205;
						num2 = 268;
						break;
					case 69:
						num = 15;
						num2 = 423;
						break;
					case 45:
						num = 162;
						num2 = 230;
						break;
					case 34:
						num = 119;
						num2 = 515;
						break;
					case 54:
						num = 187;
						num2 = 287;
						break;
					case 37:
						num = 136;
						num2 = 193;
						break;
					case 68:
						num = 189;
						num2 = 493;
						break;
					case 91:
						num = 231;
						num2 = 462;
						break;
					case 3:
						num = 239;
						num2 = 318;
						break;
					case 109:
						num = 120;
						num2 = 178;
						break;
					case 33:
						num = 8;
						num2 = 374;
						break;
					case 83:
						num = 152;
						num2 = 458;
						break;
					case 98:
						num = 45;
						num2 = 49;
						break;
					case 27:
						num = 172;
						num2 = 399;
						break;
					case 4:
						num = 69;
						num2 = 60;
						break;
					case 10:
						num = 155;
						num2 = 343;
						break;
					case 56:
						num = 1;
						num2 = 322;
						break;
					case 74:
						num = 137;
						num2 = 87;
						break;
					case 84:
						num = 210;
						num2 = 407;
						break;
					case 58:
						num = 173;
						num2 = 284;
						break;
					case 32:
						num = 209;
						num2 = 519;
						break;
					}
					continue;
				case 80:
					return;
				case 103:
					num3 = 13;
					num4 = 60;
					num = 46;
					num2 = 221;
					continue;
				case 179:
					switch (num3)
					{
					case 10:
						num4 = 2;
						num = 114;
						num2 = 59;
						break;
					case 12:
						num4 = 61;
						num = 99;
						num2 = 273;
						break;
					case 38:
						num4 = 36;
						num = 143;
						num2 = 524;
						break;
					case 6:
						num4 = 53;
						num = 61;
						num2 = 248;
						break;
					case 17:
						num4 = 107;
						num = 127;
						num2 = 201;
						break;
					case 5:
						num4 = 49;
						num = 221;
						num2 = 291;
						break;
					case 22:
						num4 = 101;
						num = 130;
						num2 = 41;
						break;
					case 29:
						num4 = 54;
						num = 88;
						num2 = 298;
						break;
					case 43:
						num4 = 67;
						num = 230;
						num2 = 52;
						break;
					case 40:
						num4 = 25;
						num = 10;
						num2 = 37;
						break;
					case 15:
						num4 = 85;
						num = 27;
						num2 = 67;
						break;
					case 11:
						num4 = 29;
						num = 174;
						num2 = 224;
						break;
					case 26:
						num4 = 77;
						num = 148;
						num2 = 150;
						break;
					case 25:
						num4 = 0;
						num = 111;
						num2 = 118;
						break;
					case 28:
						num4 = 3;
						num = 63;
						num2 = 68;
						break;
					case 47:
						num4 = 64;
						num = 14;
						num2 = 89;
						break;
					case 13:
						num4 = 50;
						num = 0;
						num2 = 509;
						break;
					case 0:
						num4 = 48;
						num = 66;
						num2 = 211;
						break;
					case 24:
						num4 = 58;
						num = 24;
						num2 = 77;
						break;
					case 36:
						num4 = 4;
						num = 108;
						num2 = 296;
						break;
					case 23:
						num4 = 68;
						num = 202;
						num2 = 311;
						break;
					case 30:
						num4 = 40;
						num = 113;
						num2 = 115;
						break;
					case 37:
						num4 = 34;
						num = 198;
						num2 = 271;
						break;
					case 31:
						num4 = 113;
						num = 106;
						num2 = 110;
						break;
					case 3:
						num4 = 28;
						num = 123;
						num2 = 175;
						break;
					case 42:
						num4 = 92;
						num = 170;
						num2 = 476;
						break;
					case 21:
						num4 = 33;
						num = 54;
						num2 = 188;
						break;
					case 18:
						num4 = 91;
						num = 75;
						num2 = 38;
						break;
					case 14:
						num4 = 11;
						num = 146;
						num2 = 81;
						break;
					case 44:
						num4 = 32;
						num = 6;
						num2 = 189;
						break;
					default:
						num2 = 344;
						break;
					case 20:
						num4 = 114;
						num = 225;
						num2 = 398;
						break;
					case 9:
						num4 = 22;
						num = 86;
						num2 = 123;
						break;
					case 35:
						num4 = 70;
						num = 163;
						num2 = 360;
						break;
					case 19:
						num4 = 79;
						num = 64;
						num2 = 165;
						break;
					case 46:
						num4 = 69;
						num = 196;
						num2 = 424;
						break;
					case 33:
						num4 = 35;
						num = 26;
						num2 = 120;
						break;
					case 7:
						num4 = 56;
						num = 36;
						num2 = 460;
						break;
					case 8:
						num4 = 27;
						num = 41;
						num2 = 413;
						break;
					case 16:
						num4 = 95;
						num = 150;
						num2 = 401;
						break;
					case 27:
						num4 = 55;
						num = 124;
						num2 = 299;
						break;
					case 1:
						num4 = 75;
						num = 248;
						num2 = 480;
						break;
					case 4:
						num4 = 14;
						num = 50;
						num2 = 321;
						break;
					case 41:
						num4 = 62;
						num = 82;
						num2 = 403;
						break;
					case 34:
						num4 = 44;
						num = 110;
						num2 = 367;
						break;
					case 45:
						num4 = 39;
						num = 33;
						num2 = 21;
						break;
					case 2:
						num4 = 18;
						num = 161;
						num2 = 25;
						break;
					case 32:
						num4 = 1;
						num = 67;
						num2 = 114;
						break;
					case 39:
						num4 = 94;
						num = 193;
						num2 = 126;
						break;
					}
					continue;
				case 190:
				case 206:
					base.ParseGroupCode(groupcode, value);
					num5 = groupcode;
					num3 = 19;
					num4 = 16;
					num = 98;
					num2 = 302;
					continue;
				case 205:
					return;
				case 420:
					return;
				case 304:
					num3 = 10;
					num4 = 24;
					num = 168;
					num2 = 160;
					continue;
				case 358:
					return;
				case 445:
					if (num5 <= 10)
					{
						num2 = 468;
						continue;
					}
					num3 = 23;
					num4 = 100;
					num = 229;
					num2 = 238;
					continue;
				case 266:
					num3 = 5;
					num4 = 17;
					num = 43;
					num2 = 411;
					continue;
				case 513:
					num3 = 15;
					num4 = 76;
					num = 73;
					num2 = 152;
					continue;
				case 15:
					num = 159;
					num2 = 145;
					continue;
				case 382:
					return;
				case 415:
					num3 = 29;
					num4 = 99;
					num = 65;
					num2 = 256;
					continue;
				case 12:
					num3 = 46;
					num4 = 78;
					num = 139;
					num2 = 395;
					continue;
				case 207:
					if (num5 == 230)
					{
						ᜀ().Z = double.Parse(value);
						num3 = 12;
						num4 = 105;
						num = 55;
						num2 = 104;
					}
					else
					{
						num2 = 370;
					}
					continue;
				case 316:
					return;
				case 393:
					num3 = 18;
					num4 = 88;
					num = 140;
					num2 = 340;
					continue;
				case 370:
					num = 29;
					num2 = 9;
					continue;
				case 90:
					num = 203;
					num2 = 383;
					continue;
				case 88:
					if (num5 != 51)
					{
						num2 = 130;
						continue;
					}
					ᜁ(double.Parse(value));
					num3 = 11;
					num4 = 73;
					num = 17;
					num2 = 212;
					continue;
				case 490:
					num4 = 21;
					num = 38;
					num2 = 210;
					continue;
				case 241:
					num3 = 42;
					num4 = 8;
					num = 116;
					num2 = 191;
					continue;
				case 91:
					num3 = 2;
					num4 = 80;
					num = 217;
					num2 = 97;
					continue;
				case 245:
					num3 = 39;
					num4 = 71;
					num = 192;
					num2 = 448;
					continue;
				case 242:
					num4 = 10;
					num = 166;
					num2 = 428;
					continue;
				case 482:
					num3 = 26;
					num4 = 43;
					num = 154;
					num2 = 346;
					continue;
				case 166:
					num3 = 8;
					num = 164;
					num2 = 285;
					continue;
				case 455:
					num4 = 20;
					num = 194;
					num2 = 523;
					continue;
				case 337:
					return;
				case 276:
					num3 = 21;
					num4 = 63;
					num = 160;
					num2 = 329;
					continue;
				case 143:
					num3 = 17;
					num4 = 84;
					num = 144;
					num2 = 223;
					continue;
				case 53:
					num3 = 7;
					num4 = 59;
					num = 44;
					num2 = 459;
					continue;
				case 55:
					return;
				case 168:
					if (num5 == 2)
					{
						ᜀ(value);
						num3 = 37;
						num4 = 9;
						num = 147;
						num2 = 292;
					}
					else
					{
						num2 = 90;
					}
					continue;
				case 181:
					num2 = 204;
					continue;
				case 62:
					num = 93;
					num2 = 83;
					continue;
				case 388:
					if (num5 == 30)
					{
						ᜁ().Z = double.Parse(value);
						num3 = 25;
						num4 = 96;
						num = 122;
						num2 = 57;
					}
					else
					{
						num2 = 82;
					}
					continue;
				case 73:
				case 484:
					num3 = 6;
					num4 = 31;
					num = 219;
					num2 = 376;
					continue;
				case 421:
					if (num5 == 50)
					{
						ᜃ(double.Parse(value));
						num3 = 38;
						num4 = 109;
						num = 30;
						num2 = 391;
					}
					else
					{
						num2 = 286;
					}
					continue;
				case 113:
					if (num5 == 20)
					{
						ᜁ().Y = double.Parse(value);
						num3 = 41;
						num4 = 45;
						num = 19;
						num2 = 183;
					}
					else
					{
						num2 = 62;
					}
					continue;
				case 253:
					num4 = 98;
					num = 186;
					num2 = 258;
					continue;
				case 164:
					num = 35;
					num2 = 65;
					continue;
				case 429:
					num3 = 32;
					num4 = 104;
					num = 11;
					num2 = 368;
					continue;
				case 194:
					num3 = 3;
					num4 = 12;
					num = 104;
					num2 = 369;
					continue;
				case 386:
				case 486:
					num = 7;
					num2 = 34;
					continue;
				}
				break;
			}
		}
	}
}
