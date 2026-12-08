using System;
using System.Collections.Generic;
using System.Reflection;
using DXFLib;

internal class ᜥ : _1738
{
	private Dictionary<string, _1738> ᜀ = new Dictionary<string, _1738>();

	private _1738 ᜁ = null;

	private bool ᜂ = false;

	private bool ᜃ = false;

	private bool ᜄ = false;

	public void _171B(DXFDocument A_0, int A_1, string A_2)
	{
		int a_ = 0;
		switch (0)
		{
		}
		int num4 = default;
		bool flag8 = default;
		int num5 = default;
		int num3 = default;
		bool flag5 = default;
		bool flag4 = default;
		int a_4 = default;
		int a_3 = default;
		_1735 obj2 = default;
		bool flag9 = default;
		bool flag10 = default;
		bool flag3 = default;
		int num6 = default;
		object[] array = default;
		bool flag7 = default;
		bool flag6 = default;
		PropertyInfo[] properties = default;
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			int a_2 = 5;
			int num = 0;
			int num2 = 580;
			while (true)
			{
				int num8;
				int num9;
				int num7;
				int num10;
				switch (num2)
				{
				case 580:
					switch (num)
					{
					default:
						num2 = 408;
						continue;
					case 0:
						break;
					}
					goto case 408;
				case 72:
				case 222:
					num4 = 27;
					num = 188;
					num2 = 353;
					continue;
				case 196:
					if (flag8)
					{
						num2 = 281;
						continue;
					}
					goto case 175;
				case 343:
					num = 40;
					num2 = 484;
					continue;
				case 260:
					num4 = 12;
					num = 230;
					num2 = 192;
					continue;
				case 162:
					num5++;
					num3 = 33;
					num4 = 50;
					num = 20;
					num2 = 467;
					continue;
				case 25:
					num = 218;
					num2 = 292;
					continue;
				case 381:
					num = 73;
					num2 = 366;
					continue;
				case 532:
					num4 = 29;
					num = 128;
					num2 = 318;
					continue;
				case 367:
					num3 = 5;
					num4 = 70;
					num = 67;
					num2 = 598;
					continue;
				case 203:
					num3 = 13;
					num4 = 16;
					num = 120;
					num2 = 22;
					continue;
				case 144:
					num4 = 69;
					num = 89;
					num2 = 614;
					continue;
				case 584:
					num8 = 0;
					goto IL_13ee;
				case 267:
					switch (num4)
					{
					case 59:
						num = 211;
						num2 = 653;
						break;
					case 110:
						num = 148;
						num2 = 246;
						break;
					case 72:
						num = 51;
						num2 = 121;
						break;
					case 27:
						num = 227;
						num2 = 504;
						break;
					case 19:
						num = 152;
						num2 = 214;
						break;
					case 1:
						num = 267;
						num2 = 270;
						break;
					case 138:
						num = 14;
						num2 = 44;
						break;
					case 94:
						num = 94;
						num2 = 317;
						break;
					case 144:
						num = 250;
						num2 = 251;
						break;
					case 68:
						num = 92;
						num2 = 2;
						break;
					case 91:
						num = 154;
						num2 = 383;
						break;
					case 98:
						num = 174;
						num2 = 183;
						break;
					default:
						num2 = 505;
						break;
					case 20:
						num = 307;
						num2 = 264;
						break;
					case 64:
						num = 291;
						num2 = 453;
						break;
					case 55:
						num = 173;
						num2 = 77;
						break;
					case 124:
						num = 61;
						num2 = 272;
						break;
					case 109:
						num = 50;
						num2 = 481;
						break;
					case 81:
						num = 99;
						num2 = 665;
						break;
					case 125:
						num = 308;
						num2 = 508;
						break;
					case 92:
						num = 282;
						num2 = 141;
						break;
					case 140:
						num = 185;
						num2 = 417;
						break;
					case 111:
						num = 86;
						num2 = 544;
						break;
					case 8:
						num = 141;
						num2 = 579;
						break;
					case 77:
						num = 33;
						num2 = 633;
						break;
					case 24:
						num = 16;
						num2 = 507;
						break;
					case 51:
						num = 301;
						num2 = 195;
						break;
					case 134:
						num = 72;
						num2 = 325;
						break;
					case 105:
						num = 47;
						num2 = 645;
						break;
					case 87:
						num = 210;
						num2 = 300;
						break;
					case 13:
						num = 284;
						num2 = 39;
						break;
					case 11:
						num = 213;
						num2 = 42;
						break;
					case 132:
						num = 257;
						num2 = 299;
						break;
					case 129:
						num = 54;
						num2 = 79;
						break;
					case 116:
						num = 236;
						num2 = 149;
						break;
					case 42:
						num = 44;
						num2 = 659;
						break;
					case 61:
						num = 312;
						num2 = 274;
						break;
					case 119:
						num = 190;
						num2 = 307;
						break;
					case 104:
						num = 32;
						num2 = 92;
						break;
					case 26:
						num = 256;
						num2 = 15;
						break;
					case 2:
						num = 155;
						num2 = 501;
						break;
					case 147:
						num = 29;
						num2 = 48;
						break;
					case 6:
						num = 266;
						num2 = 650;
						break;
					case 40:
						num = 107;
						num2 = 294;
						break;
					case 4:
						num = 278;
						num2 = 296;
						break;
					case 49:
						num = 309;
						num2 = 120;
						break;
					case 10:
						num = 196;
						num2 = 320;
						break;
					case 71:
						num = 240;
						num2 = 483;
						break;
					case 62:
						num = 276;
						num2 = 531;
						break;
					case 100:
						num = 140;
						num2 = 184;
						break;
					case 85:
						num = 320;
						num2 = 339;
						break;
					case 29:
						num = 241;
						num2 = 53;
						break;
					case 141:
						num = 225;
						num2 = 496;
						break;
					case 95:
						num = 123;
						num2 = 643;
						break;
					case 106:
						num = 164;
						num2 = 620;
						break;
					case 34:
						num = 280;
						num2 = 602;
						break;
					case 107:
						num = 95;
						num2 = 525;
						break;
					case 137:
						num = 315;
						num2 = 348;
						break;
					case 54:
						num = 268;
						num2 = 288;
						break;
					case 103:
						num = 22;
						num2 = 449;
						break;
					case 96:
						num = 200;
						num2 = 102;
						break;
					case 101:
						num = 214;
						num2 = 476;
						break;
					case 57:
						num = 153;
						num2 = 219;
						break;
					case 146:
						num = 2;
						num2 = 386;
						break;
					case 79:
						num = 13;
						num2 = 624;
						break;
					case 58:
						num = 3;
						num2 = 419;
						break;
					case 97:
						num = 41;
						num2 = 256;
						break;
					case 142:
						num = 24;
						num2 = 433;
						break;
					case 102:
						num = 149;
						num2 = 258;
						break;
					case 0:
						num = 80;
						num2 = 646;
						break;
					case 76:
						num = 75;
						num2 = 478;
						break;
					case 82:
						num = 134;
						num2 = 560;
						break;
					case 9:
						num = 288;
						num2 = 632;
						break;
					case 66:
						num = 112;
						num2 = 593;
						break;
					case 35:
						num = 296;
						num2 = 395;
						break;
					case 70:
						num = 150;
						num2 = 310;
						break;
					case 15:
						num = 177;
						num2 = 169;
						break;
					case 99:
						num = 270;
						num2 = 458;
						break;
					case 112:
						num = 290;
						num2 = 631;
						break;
					case 145:
						num = 300;
						num2 = 273;
						break;
					case 47:
						num = 113;
						num2 = 228;
						break;
					case 23:
						num = 226;
						num2 = 521;
						break;
					case 78:
						num = 121;
						num2 = 628;
						break;
					case 84:
						num = 26;
						num2 = 461;
						break;
					case 74:
						num = 183;
						num2 = 212;
						break;
					case 67:
						num = 306;
						num2 = 595;
						break;
					case 128:
						num = 233;
						num2 = 160;
						break;
					case 131:
						num = 10;
						num2 = 475;
						break;
					case 38:
						num = 209;
						num2 = 609;
						break;
					case 65:
						num = 70;
						num2 = 427;
						break;
					case 17:
						num = 9;
						num2 = 58;
						break;
					case 126:
						num = 193;
						num2 = 540;
						break;
					case 37:
						num = 91;
						num2 = 670;
						break;
					case 18:
						num = 243;
						num2 = 561;
						break;
					case 88:
						num = 126;
						num2 = 24;
						break;
					case 32:
						num = 161;
						num2 = 369;
						break;
					case 7:
						num = 165;
						num2 = 295;
						break;
					case 33:
						num = 179;
						num2 = 126;
						break;
					case 31:
						num = 48;
						num2 = 178;
						break;
					case 56:
						num = 261;
						num2 = 618;
						break;
					case 60:
						num = 11;
						num2 = 87;
						break;
					case 143:
						num = 52;
						num2 = 596;
						break;
					case 43:
						num = 279;
						num2 = 96;
						break;
					case 46:
						num = 181;
						num2 = 616;
						break;
					case 5:
						num = 53;
						num2 = 662;
						break;
					case 133:
						num = 305;
						num2 = 139;
						break;
					case 117:
						num = 271;
						num2 = 241;
						break;
					case 80:
						num = 201;
						num2 = 346;
						break;
					case 115:
						num = 281;
						num2 = 221;
						break;
					case 12:
						num = 30;
						num2 = 387;
						break;
					case 135:
						num = 55;
						num2 = 177;
						break;
					case 122:
						num = 118;
						num2 = 612;
						break;
					case 118:
						num = 255;
						num2 = 33;
						break;
					case 75:
						num = 62;
						num2 = 80;
						break;
					case 113:
						num = 283;
						num2 = 520;
						break;
					case 16:
						num = 31;
						num2 = 431;
						break;
					case 89:
						num = 273;
						num2 = 468;
						break;
					case 48:
						num = 215;
						num2 = 239;
						break;
					case 30:
						num = 137;
						num2 = 360;
						break;
					case 63:
						num = 237;
						num2 = 537;
						break;
					case 136:
						num = 83;
						num2 = 456;
						break;
					case 21:
						num = 104;
						num2 = 677;
						break;
					case 73:
						num = 248;
						num2 = 179;
						break;
					case 139:
						num = 0;
						num2 = 14;
						break;
					case 121:
						num = 223;
						num2 = 565;
						break;
					case 53:
						num = 136;
						num2 = 567;
						break;
					case 45:
						num = 38;
						num2 = 376;
						break;
					case 39:
						num = 294;
						num2 = 374;
						break;
					case 22:
						num = 143;
						num2 = 359;
						break;
					case 86:
						num = 310;
						num2 = 675;
						break;
					case 36:
						num = 258;
						num2 = 539;
						break;
					case 120:
						num = 321;
						num2 = 155;
						break;
					case 52:
						num = 23;
						num2 = 327;
						break;
					case 69:
						num = 45;
						num2 = 98;
						break;
					case 25:
						num = 131;
						num2 = 370;
						break;
					case 28:
						num = 132;
						num2 = 309;
						break;
					case 50:
						num = 245;
						num2 = 146;
						break;
					case 3:
						num = 168;
						num2 = 384;
						break;
					case 93:
						num = 129;
						num2 = 12;
						break;
					case 44:
						num = 66;
						num2 = 313;
						break;
					case 108:
						num = 263;
						num2 = 27;
						break;
					case 130:
						num = 25;
						num2 = 90;
						break;
					case 14:
						num = 106;
						num2 = 630;
						break;
					case 127:
						num = 74;
						num2 = 518;
						break;
					case 41:
						num = 322;
						num2 = 279;
						break;
					case 90:
						num = 76;
						num2 = 378;
						break;
					case 114:
						num = 142;
						num2 = 434;
						break;
					case 123:
						num = 235;
						num2 = 604;
						break;
					case 83:
						num = 105;
						num2 = 282;
						break;
					}
					continue;
				case 60:
					ᜂ = true;
					num3 = 35;
					num4 = 122;
					num = 78;
					num2 = 362;
					continue;
				case 344:
					if (flag5)
					{
						num2 = 86;
						continue;
					}
					ᜃ = true;
					num3 = 55;
					num4 = 33;
					num = 88;
					num2 = 591;
					continue;
				case 289:
					num3 = 0;
					num4 = 127;
					num = 158;
					num2 = 69;
					continue;
				case 666:
					num3 = 16;
					num4 = 114;
					num = 57;
					num2 = 667;
					continue;
				case 204:
					num4 = 89;
					num = 117;
					num2 = 534;
					continue;
				case 423:
				case 443:
					num3 = 28;
					num4 = 14;
					num = 295;
					num2 = 265;
					continue;
				case 88:
				case 249:
					num3 = 50;
					num4 = 66;
					num = 249;
					num2 = 176;
					continue;
				case 82:
					return;
				case 556:
					num3 = 24;
					num4 = 57;
					num = 234;
					num2 = 298;
					continue;
				case 324:
					num4 = 61;
					num = 207;
					num2 = 103;
					continue;
				case 547:
					num3 = 4;
					num4 = 77;
					num = 186;
					num2 = 466;
					continue;
				case 351:
					num9 = 0;
					goto IL_2fdc;
				case 510:
					if (flag4)
					{
						num2 = 459;
						continue;
					}
					num3 = 52;
					num4 = 143;
					num = 264;
					num2 = 275;
					continue;
				case 635:
					return;
				case 352:
					if (A_1 != 0)
					{
						num3 = 39;
						num4 = 58;
						num = 124;
						num2 = 625;
					}
					else
					{
						num2 = 331;
					}
					continue;
				case 414:
					num = 303;
					num2 = 117;
					continue;
				case 262:
					num4 = 75;
					num = 292;
					num2 = 6;
					continue;
				case 52:
					num4 = 44;
					num = 7;
					num2 = 361;
					continue;
				case 651:
					num = 246;
					num2 = 588;
					continue;
				case 0:
				case 2:
				case 3:
				case 5:
				case 6:
				case 7:
				case 11:
				case 12:
				case 14:
				case 15:
				case 17:
				case 22:
				case 24:
				case 27:
				case 33:
				case 36:
				case 39:
				case 42:
				case 43:
				case 44:
				case 48:
				case 49:
				case 53:
				case 56:
				case 58:
				case 64:
				case 69:
				case 71:
				case 74:
				case 77:
				case 78:
				case 79:
				case 80:
				case 83:
				case 85:
				case 87:
				case 89:
				case 90:
				case 92:
				case 93:
				case 94:
				case 95:
				case 96:
				case 97:
				case 98:
				case 102:
				case 103:
				case 106:
				case 108:
				case 115:
				case 117:
				case 120:
				case 121:
				case 126:
				case 131:
				case 136:
				case 137:
				case 139:
				case 141:
				case 146:
				case 149:
				case 152:
				case 154:
				case 155:
				case 156:
				case 160:
				case 163:
				case 164:
				case 166:
				case 168:
				case 169:
				case 170:
				case 171:
				case 174:
				case 176:
				case 177:
				case 178:
				case 179:
				case 183:
				case 184:
				case 185:
				case 186:
				case 187:
				case 188:
				case 190:
				case 192:
				case 194:
				case 195:
				case 200:
				case 201:
				case 202:
				case 205:
				case 207:
				case 208:
				case 209:
				case 212:
				case 214:
				case 216:
				case 218:
				case 219:
				case 221:
				case 223:
				case 228:
				case 232:
				case 234:
				case 236:
				case 239:
				case 241:
				case 243:
				case 244:
				case 246:
				case 251:
				case 253:
				case 256:
				case 257:
				case 258:
				case 264:
				case 265:
				case 266:
				case 269:
				case 270:
				case 272:
				case 273:
				case 274:
				case 275:
				case 279:
				case 282:
				case 283:
				case 286:
				case 287:
				case 288:
				case 291:
				case 292:
				case 294:
				case 295:
				case 296:
				case 297:
				case 298:
				case 299:
				case 300:
				case 304:
				case 306:
				case 307:
				case 308:
				case 309:
				case 310:
				case 311:
				case 313:
				case 317:
				case 318:
				case 320:
				case 321:
				case 325:
				case 327:
				case 332:
				case 336:
				case 338:
				case 339:
				case 340:
				case 342:
				case 345:
				case 346:
				case 347:
				case 348:
				case 350:
				case 353:
				case 355:
				case 358:
				case 359:
				case 360:
				case 361:
				case 362:
				case 366:
				case 368:
				case 369:
				case 370:
				case 372:
				case 374:
				case 376:
				case 378:
				case 382:
				case 383:
				case 384:
				case 385:
				case 386:
				case 387:
				case 388:
				case 389:
				case 394:
				case 395:
				case 396:
				case 400:
				case 403:
				case 406:
				case 413:
				case 416:
				case 417:
				case 419:
				case 425:
				case 426:
				case 427:
				case 430:
				case 431:
				case 433:
				case 434:
				case 437:
				case 441:
				case 445:
				case 447:
				case 449:
				case 450:
				case 453:
				case 456:
				case 457:
				case 458:
				case 461:
				case 463:
				case 464:
				case 465:
				case 466:
				case 467:
				case 468:
				case 472:
				case 475:
				case 476:
				case 478:
				case 481:
				case 482:
				case 483:
				case 484:
				case 488:
				case 489:
				case 496:
				case 497:
				case 499:
				case 500:
				case 501:
				case 503:
				case 504:
				case 506:
				case 507:
				case 508:
				case 511:
				case 514:
				case 515:
				case 518:
				case 519:
				case 520:
				case 521:
				case 523:
				case 525:
				case 528:
				case 531:
				case 533:
				case 534:
				case 537:
				case 538:
				case 539:
				case 540:
				case 541:
				case 544:
				case 550:
				case 551:
				case 552:
				case 553:
				case 560:
				case 561:
				case 562:
				case 563:
				case 565:
				case 567:
				case 573:
				case 575:
				case 579:
				case 583:
				case 588:
				case 591:
				case 593:
				case 594:
				case 595:
				case 596:
				case 597:
				case 598:
				case 599:
				case 602:
				case 603:
				case 604:
				case 609:
				case 612:
				case 614:
				case 616:
				case 617:
				case 618:
				case 619:
				case 620:
				case 621:
				case 622:
				case 623:
				case 624:
				case 625:
				case 627:
				case 628:
				case 630:
				case 631:
				case 632:
				case 633:
				case 637:
				case 643:
				case 644:
				case 645:
				case 646:
				case 648:
				case 649:
				case 650:
				case 653:
				case 659:
				case 662:
				case 665:
				case 667:
				case 669:
				case 670:
				case 674:
				case 675:
				case 676:
				case 677:
					num2 = 63;
					continue;
				case 63:
					num2 = num switch
					{
						280 => 666, 
						214 => 196, 
						112 => 391, 
						191 => 278, 
						209 => 326, 
						69 => 189, 
						292 => 586, 
						187 => 578, 
						109 => 61, 
						16 => 440, 
						90 => 21, 
						149 => 379, 
						19 => 110, 
						186 => 172, 
						194 => 634, 
						237 => 99, 
						306 => 409, 
						288 => 606, 
						295 => 438, 
						104 => 554, 
						160 => 555, 
						232 => 572, 
						61 => 140, 
						115 => 371, 
						163 => 559, 
						120 => 422, 
						272 => 495, 
						128 => 402, 
						9 => 222, 
						122 => 91, 
						264 => 585, 
						53 => 584, 
						311 => 267, 
						35 => 349, 
						229 => 655, 
						164 => 344, 
						305 => 20, 
						92 => 37, 
						5 => 656, 
						36 => 259, 
						314 => 302, 
						73 => 626, 
						255 => 451, 
						251 => 277, 
						139 => 530, 
						88 => 654, 
						62 => 556, 
						259 => 84, 
						48 => 513, 
						68 => 354, 
						20 => 642, 
						55 => 536, 
						123 => 82, 
						10 => 448, 
						261 => 8, 
						3 => 658, 
						262 => 237, 
						58 => 262, 
						270 => 397, 
						244 => 301, 
						281 => 72, 
						86 => 351, 
						263 => 510, 
						279 => 454, 
						248 => 635, 
						182 => 293, 
						258 => 611, 
						168 => 247, 
						309 => 107, 
						131 => 352, 
						208 => 261, 
						217 => 180, 
						51 => 65, 
						211 => 600, 
						224 => 52, 
						321 => 111, 
						40 => 679, 
						157 => 135, 
						72 => 41, 
						226 => 581, 
						80 => 526, 
						171 => 564, 
						7 => 545, 
						166 => 231, 
						271 => 62, 
						203 => 255, 
						95 => 45, 
						161 => 363, 
						148 => 60, 
						307 => 175, 
						153 => 428, 
						234 => 432, 
						34 => 671, 
						43 => 405, 
						56 => 280, 
						240 => 32, 
						105 => 546, 
						249 => 392, 
						114 => 608, 
						99 => 423, 
						144 => 204, 
						141 => 640, 
						22 => 576, 
						98 => 638, 
						222 => 133, 
						273 => 193, 
						174 => 661, 
						97 => 29, 
						126 => 55, 
						245 => 587, 
						6 => 492, 
						70 => 116, 
						275 => 303, 
						136 => 652, 
						179 => 512, 
						45 => 203, 
						165 => 263, 
						162 => 421, 
						96 => 673, 
						26 => 124, 
						25 => 334, 
						284 => 150, 
						319 => 435, 
						212 => 479, 
						177 => 233, 
						94 => 220, 
						184 => 238, 
						119 => 285, 
						32 => 112, 
						76 => 73, 
						298 => 322, 
						82 => 23, 
						285 => 230, 
						47 => 57, 
						151 => 664, 
						260 => 657, 
						200 => 13, 
						277 => 532, 
						78 => 613, 
						67 => 477, 
						207 => 570, 
						0 => 75, 
						181 => 443, 
						246 => 1, 
						111 => 197, 
						42 => 211, 
						204 => 356, 
						201 => 365, 
						289 => 373, 
						178 => 100, 
						143 => 470, 
						302 => 35, 
						37 => 271, 
						130 => 629, 
						57 => 104, 
						106 => 206, 
						12 => 485, 
						318 => 681, 
						102 => 316, 
						313 => 9, 
						158 => 16, 
						172 => 415, 
						113 => 122, 
						50 => 558, 
						21 => 31, 
						23 => 40, 
						301 => 114, 
						210 => 367, 
						93 => 305, 
						296 => 436, 
						230 => 522, 
						11 => 268, 
						84 => 119, 
						300 => 210, 
						188 => 577, 
						127 => 34, 
						297 => 161, 
						28 => 462, 
						219 => 28, 
						215 => 610, 
						199 => 469, 
						310 => 290, 
						1 => 240, 
						152 => 314, 
						220 => 582, 
						49 => 487, 
						71 => 444, 
						236 => 663, 
						13 => 516, 
						110 => 398, 
						247 => 198, 
						138 => 460, 
						256 => 641, 
						192 => 589, 
						15 => 66, 
						33 => 607, 
						125 => 165, 
						290 => 182, 
						132 => 557, 
						31 => 225, 
						24 => 524, 
						196 => 410, 
						137 => 127, 
						308 => 147, 
						221 => 101, 
						250 => 248, 
						85 => 109, 
						133 => 130, 
						180 => 574, 
						269 => 668, 
						4 => 566, 
						304 => 235, 
						39 => 429, 
						231 => 245, 
						173 => 337, 
						124 => 535, 
						118 => 181, 
						233 => 18, 
						100 => 144, 
						225 => 473, 
						254 => 260, 
						293 => 59, 
						63 => 46, 
						278 => 315, 
						75 => 333, 
						274 => 324, 
						66 => 639, 
						198 => 549, 
						195 => 529, 
						146 => 51, 
						101 => 660, 
						87 => 173, 
						283 => 199, 
						108 => 151, 
						315 => 569, 
						54 => 105, 
						116 => 67, 
						60 => 276, 
						64 => 125, 
						235 => 407, 
						189 => 527, 
						129 => 543, 
						303 => 132, 
						266 => 328, 
						239 => 47, 
						268 => 517, 
						46 => 157, 
						81 => 364, 
						276 => 357, 
						175 => 411, 
						8 => 380, 
						79 => 424, 
						242 => 143, 
						286 => 319, 
						77 => 418, 
						155 => 471, 
						257 => 323, 
						142 => 592, 
						103 => 153, 
						238 => 54, 
						241 => 498, 
						52 => 38, 
						183 => 224, 
						252 => 601, 
						316 => 217, 
						134 => 284, 
						197 => 480, 
						147 => 548, 
						89 => 442, 
						265 => 446, 
						218 => 4, 
						154 => 377, 
						135 => 215, 
						291 => 249, 
						227 => 647, 
						253 => 474, 
						322 => 590, 
						190 => 19, 
						287 => 330, 
						27 => 414, 
						156 => 254, 
						193 => 401, 
						320 => 494, 
						38 => 226, 
						159 => 142, 
						140 => 162, 
						91 => 615, 
						267 => 289, 
						213 => 88, 
						121 => 70, 
						312 => 229, 
						299 => 404, 
						17 => 493, 
						44 => 138, 
						202 => 680, 
						18 => 678, 
						74 => 167, 
						223 => 568, 
						282 => 547, 
						30 => 145, 
						323 => 455, 
						205 => 227, 
						41 => 341, 
						216 => 452, 
						117 => 148, 
						185 => 26, 
						167 => 412, 
						176 => 335, 
						2 => 50, 
						29 => 252, 
						83 => 390, 
						150 => 491, 
						206 => 128, 
						228 => 158, 
						324 => 420, 
						14 => 30, 
						170 => 113, 
						317 => 250, 
						59 => 399, 
						65 => 542, 
						294 => 68, 
						243 => 605, 
						169 => 486, 
						145 => 502, 
						107 => 636, 
						_ => 129, 
					};
					continue;
				case 86:
					num = 221;
					num2 = 623;
					continue;
				case 229:
					num3 = 27;
					num4 = 97;
					num = 79;
					num2 = 207;
					continue;
				case 329:
					num = 277;
					num2 = 619;
					continue;
				case 41:
					num7 = ((A_2.Trim() == TextReaderExtensions.ᜂ(TextReaderExtensions.ᜁ(TextReaderExtensions.ᜀ(TextReaderExtensions.c("뻧ꋨꛦꋺ껣拤", a_), a_2), a_4), a_3)) ? 1 : 0);
					goto IL_2941;
				case 459:
					num = 254;
					num2 = 627;
					continue;
				case 581:
					num3 = 49;
					num4 = 31;
					num = 194;
					num2 = 583;
					continue;
				case 363:
					num10 = 0;
					goto IL_344c;
				case 405:
					if (1 == 0)
					{
					}
					goto case 9;
				case 145:
					num3 = 32;
					num4 = 0;
					num = 195;
					num2 = 425;
					continue;
				case 284:
					num3 = 42;
					num4 = 141;
					num = 178;
					num2 = 340;
					continue;
				case 640:
					if (A_1 == 2)
					{
						num2 = 191;
						continue;
					}
					goto IL_4208;
				case 576:
					ᜂ = false;
					ᜃ = false;
					num3 = 43;
					num4 = 59;
					num = 82;
					num2 = 515;
					continue;
				case 55:
					switch (num3)
					{
					default:
						num2 = 651;
						continue;
					case 0:
						break;
					}
					goto case 390;
				case 242:
					num = 144;
					num2 = 93;
					continue;
				case 316:
					num4 = 18;
					num = 46;
					num2 = 575;
					continue;
				case 75:
					num3 = 53;
					num4 = 109;
					num = 8;
					num2 = 382;
					continue;
				case 210:
					ᜁ._171B(A_0, A_1, A_2);
					num3 = 54;
					num4 = 138;
					num = 60;
					num2 = 441;
					continue;
				case 124:
					if (A_1 != 0)
					{
						num3 = 20;
						num4 = 13;
						num = 298;
						num2 = 7;
					}
					else
					{
						num2 = 118;
					}
					continue;
				case 334:
					if (true)
					{
						num2 = 81;
						continue;
					}
					goto case 72;
				case 4:
					num4 = 30;
					num = 87;
					num2 = 553;
					continue;
				case 639:
					num3 = 31;
					num4 = 135;
					num = 175;
					num2 = 174;
					continue;
				case 62:
					num3 = 19;
					num4 = 140;
					num = 103;
					num2 = 97;
					continue;
				case 81:
					num = 1;
					num2 = 154;
					continue;
				case 408:
					num2 = 439;
					continue;
				case 440:
					ᜀ[obj2.ᜀ] = (_1738)Activator.CreateInstance(obj2.ᜁ);
					num3 = 15;
					num4 = 99;
					num = 302;
					num2 = 236;
					continue;
				case 213:
					num = 135;
					num2 = 430;
					continue;
				case 73:
					if (flag9)
					{
						num2 = 76;
						continue;
					}
					goto case 116;
				case 611:
					num3 = 23;
					num4 = 21;
					num = 231;
					num2 = 286;
					continue;
				case 175:
					flag10 = ᜄ;
					num3 = 22;
					num4 = 26;
					num = 216;
					num2 = 106;
					continue;
				case 193:
					num3 = 29;
					num4 = 125;
					num = 217;
					num2 = 64;
					continue;
				case 331:
					num = 224;
					num2 = 338;
					continue;
				case 99:
					num3 = 8;
					num4 = 19;
					num = 84;
					num2 = 541;
					continue;
				case 127:
				case 557:
					flag3 = ᜀ.Count == 0;
					num3 = 6;
					num4 = 49;
					num = 289;
					num2 = 83;
					continue;
				case 365:
					num10 = ((A_2.Trim() == TextReaderExtensions.ᜂ(TextReaderExtensions.ᜁ(TextReaderExtensions.ᜀ(TextReaderExtensions.c("뻶ꋧꛠꋢ껧", a_), a_2), a_4), a_3)) ? 1 : 0);
					goto IL_344c;
				case 470:
					if (flag10)
					{
						num2 = 381;
						continue;
					}
					goto case 226;
				case 226:
					num3 = 10;
					num4 = 118;
					num = 197;
					num2 = 287;
					continue;
				case 9:
				case 16:
				case 21:
				case 23:
				case 28:
				case 29:
				case 34:
				case 35:
				case 46:
				case 51:
				case 54:
				case 59:
				case 61:
				case 66:
				case 67:
				case 84:
				case 91:
				case 100:
				case 104:
				case 109:
				case 113:
				case 119:
				case 125:
				case 128:
				case 130:
				case 133:
				case 142:
				case 143:
				case 148:
				case 153:
				case 157:
				case 158:
				case 161:
				case 172:
				case 173:
				case 180:
				case 189:
				case 197:
				case 198:
				case 211:
				case 217:
				case 227:
				case 230:
				case 235:
				case 237:
				case 238:
				case 245:
				case 250:
				case 254:
				case 255:
				case 259:
				case 261:
				case 271:
				case 276:
				case 277:
				case 278:
				case 280:
				case 285:
				case 293:
				case 301:
				case 302:
				case 303:
				case 305:
				case 319:
				case 322:
				case 335:
				case 349:
				case 354:
				case 356:
				case 364:
				case 371:
				case 373:
				case 380:
				case 392:
				case 398:
				case 399:
				case 402:
				case 404:
				case 411:
				case 412:
				case 415:
				case 418:
				case 420:
				case 421:
				case 422:
				case 424:
				case 429:
				case 432:
				case 435:
				case 438:
				case 442:
				case 444:
				case 446:
				case 452:
				case 455:
				case 460:
				case 462:
				case 469:
				case 474:
				case 477:
				case 479:
				case 480:
				case 485:
				case 487:
				case 492:
				case 493:
				case 495:
				case 502:
				case 522:
				case 527:
				case 529:
				case 530:
				case 535:
				case 542:
				case 545:
				case 548:
				case 549:
				case 555:
				case 559:
				case 564:
				case 566:
				case 570:
				case 572:
				case 574:
				case 577:
				case 578:
				case 582:
				case 585:
				case 586:
				case 589:
				case 608:
				case 613:
				case 629:
				case 634:
				case 638:
				case 642:
				case 654:
				case 656:
				case 657:
				case 660:
				case 664:
				case 668:
				case 671:
				case 673:
				case 678:
				case 680:
				case 681:
					num = 311;
					num2 = 528;
					continue;
				case 31:
					num4 = 79;
					num = 319;
					num2 = 244;
					continue;
				case 247:
					num3 = 58;
					num4 = 120;
					num = 304;
					num2 = 552;
					continue;
				case 123:
					num = 27;
					num2 = 503;
					continue;
				case 281:
					num = 239;
					num2 = 538;
					continue;
				case 40:
					switch (num3)
					{
					case 47:
						num4 = 11;
						num = 37;
						num2 = 406;
						break;
					case 30:
						num4 = 48;
						num = 205;
						num2 = 472;
						break;
					case 58:
						num4 = 78;
						num = 313;
						num2 = 234;
						break;
					case 14:
						num4 = 4;
						num = 182;
						num2 = 599;
						break;
					case 19:
						num4 = 71;
						num = 138;
						num2 = 463;
						break;
					case 0:
						num4 = 76;
						num = 59;
						num2 = 185;
						break;
					case 55:
						num4 = 46;
						num = 90;
						num2 = 49;
						break;
					case 27:
						num4 = 92;
						num = 96;
						num2 = 622;
						break;
					case 54:
						num4 = 45;
						num = 204;
						num2 = 11;
						break;
					case 16:
						num4 = 100;
						num = 98;
						num2 = 85;
						break;
					case 35:
						num4 = 6;
						num = 133;
						num2 = 388;
						break;
					case 13:
						num4 = 116;
						num = 111;
						num2 = 674;
						break;
					case 36:
						num4 = 20;
						num = 93;
						num2 = 74;
						break;
					case 31:
						num4 = 146;
						num = 49;
						num2 = 342;
						break;
					case 2:
						num4 = 81;
						num = 119;
						num2 = 437;
						break;
					case 43:
						num4 = 54;
						num = 262;
						num2 = 603;
						break;
					case 17:
						num4 = 90;
						num = 247;
						num2 = 416;
						break;
					case 42:
						num4 = 8;
						num = 71;
						num2 = 223;
						break;
					case 50:
						num4 = 95;
						num = 260;
						num2 = 95;
						break;
					case 7:
						num4 = 130;
						num = 97;
						num2 = 519;
						break;
					case 26:
						num4 = 60;
						num = 324;
						num2 = 669;
						break;
					case 44:
						num4 = 80;
						num = 35;
						num2 = 573;
						break;
					case 48:
						num4 = 42;
						num = 187;
						num2 = 500;
						break;
					case 4:
						num4 = 123;
						num = 318;
						num2 = 170;
						break;
					case 38:
						num4 = 137;
						num = 36;
						num2 = 514;
						break;
					case 9:
						num4 = 82;
						num = 317;
						num2 = 56;
						break;
					case 5:
						num4 = 94;
						num = 6;
						num2 = 426;
						break;
					case 25:
						num4 = 86;
						num = 189;
						num2 = 266;
						break;
					case 29:
						num4 = 103;
						num = 212;
						num2 = 321;
						break;
					case 20:
						num4 = 32;
						num = 156;
						num2 = 166;
						break;
					case 37:
						num4 = 129;
						num = 275;
						num2 = 497;
						break;
					case 57:
						num4 = 139;
						num = 222;
						num2 = 253;
						break;
					case 39:
						num4 = 85;
						num = 139;
						num2 = 533;
						break;
					case 59:
						num4 = 37;
						num = 39;
						num2 = 594;
						break;
					default:
						num2 = 25;
						break;
					case 12:
						num4 = 24;
						num = 206;
						num2 = 308;
						break;
					case 22:
						num4 = 22;
						num = 314;
						num2 = 358;
						break;
					case 21:
						num4 = 5;
						num = 146;
						num2 = 488;
						break;
					case 49:
						num4 = 145;
						num = 17;
						num2 = 3;
						break;
					case 40:
						num4 = 106;
						num = 28;
						num2 = 209;
						break;
					case 3:
						num4 = 121;
						num = 208;
						num2 = 0;
						break;
					case 24:
						num4 = 1;
						num = 109;
						num2 = 563;
						break;
					case 41:
						num4 = 110;
						num = 293;
						num2 = 131;
						break;
					case 51:
						num4 = 111;
						num = 162;
						num2 = 136;
						break;
					case 10:
						num4 = 64;
						num = 238;
						num2 = 5;
						break;
					case 60:
						num4 = 43;
						num = 219;
						num2 = 332;
						break;
					case 33:
						num4 = 133;
						num = 18;
						num2 = 108;
						break;
					case 28:
						num4 = 68;
						num = 299;
						num2 = 637;
						break;
					case 56:
						num4 = 101;
						num = 297;
						num2 = 243;
						break;
					case 46:
						num4 = 134;
						num = 114;
						num2 = 394;
						break;
					case 1:
						num4 = 39;
						num = 323;
						num2 = 499;
						break;
					case 15:
						num4 = 65;
						num = 110;
						num2 = 617;
						break;
					case 45:
						num4 = 41;
						num = 4;
						num2 = 506;
						break;
					case 18:
						num4 = 73;
						num = 167;
						num2 = 450;
						break;
					case 23:
						num4 = 104;
						num = 85;
						num2 = 447;
						break;
					case 8:
						num4 = 84;
						num = 285;
						num2 = 347;
						break;
					case 11:
						num4 = 108;
						num = 180;
						num2 = 482;
						break;
					case 52:
						num4 = 25;
						num = 176;
						num2 = 188;
						break;
					case 6:
						num4 = 15;
						num = 160;
						num2 = 171;
						break;
					case 32:
						num4 = 63;
						num = 220;
						num2 = 168;
						break;
					case 34:
						num4 = 47;
						num = 242;
						num2 = 186;
						break;
					case 53:
						num4 = 56;
						num = 12;
						num2 = 523;
						break;
					}
					continue;
				case 268:
					if (A_1 == 0)
					{
						num2 = 672;
						continue;
					}
					goto IL_4418;
				case 129:
				case 439:
					a_4 = 0;
					num4 = 0;
					num = 108;
					num2 = 550;
					continue;
				case 290:
					if (num6 < array.Length)
					{
						object obj = array[num6];
						obj2 = obj as _1735;
						flag9 = obj2 != null;
						num3 = 17;
						num4 = 107;
						num = 151;
						num2 = 304;
					}
					else
					{
						num2 = 159;
					}
					continue;
				case 47:
					num4 = 87;
					num = 192;
					num2 = 355;
					continue;
				case 112:
					num3 = 26;
					num4 = 55;
					num = 5;
					num2 = 232;
					continue;
				case 240:
					num4 = 17;
					num = 191;
					num2 = 306;
					continue;
				case 76:
					num = 19;
					num2 = 43;
					continue;
				case 215:
					num4 = 36;
					num = 171;
					num2 = 396;
					continue;
				case 165:
					num4 = 34;
					num = 81;
					num2 = 269;
					continue;
				case 134:
					num = 229;
					num2 = 649;
					continue;
				case 590:
					flag5 = ᜀ.ContainsKey(A_2.Trim());
					num3 = 40;
					num4 = 112;
					num = 269;
					num2 = 372;
					continue;
				case 605:
					num3 = 45;
					num4 = 62;
					num = 77;
					num2 = 163;
					continue;
				case 330:
					num = 252;
					num2 = 152;
					continue;
				case 233:
					num2 = 393;
					continue;
				case 315:
					if (ᜂ)
					{
						num2 = 213;
						continue;
					}
					goto IL_4418;
				case 333:
					num9 = ((!ᜃ) ? 1 : 0);
					goto IL_2fdc;
				case 231:
					num4 = 7;
					num = 232;
					num2 = 218;
					continue;
				case 1:
					num4 = 136;
					num = 34;
					num2 = 94;
					continue;
				case 151:
					switch (num4)
					{
					case 0:
						break;
					default:
						num2 = 123;
						continue;
					}
					goto case 414;
				case 569:
					if (flag7)
					{
						num2 = 571;
						continue;
					}
					flag8 = A_1 == 0;
					num3 = 56;
					num4 = 96;
					num = 68;
					num2 = 283;
					continue;
				case 37:
				case 328:
				case 517:
					num3 = 18;
					num4 = 93;
					num = 170;
					num2 = 464;
					continue;
				case 626:
					num4 = 23;
					num = 316;
					num2 = 164;
					continue;
				case 679:
					num4 = 147;
					num = 63;
					num2 = 551;
					continue;
				case 105:
					if (flag6)
					{
						num2 = 490;
						continue;
					}
					num3 = 14;
					num4 = 51;
					num = 244;
					num2 = 413;
					continue;
				case 407:
					num8 = ((A_2.Trim() == TextReaderExtensions.ᜂ(TextReaderExtensions.ᜁ(TextReaderExtensions.ᜀ(TextReaderExtensions.c("뻧ꋨꛦꋺ껣拤", a_), a_2), a_4), a_3)) ? 1 : 0);
					goto IL_13ee;
				case 13:
				case 18:
				case 19:
				case 26:
				case 30:
				case 38:
				case 45:
				case 57:
				case 65:
				case 107:
				case 111:
				case 114:
				case 140:
				case 147:
				case 150:
				case 167:
				case 181:
				case 182:
				case 199:
				case 206:
				case 224:
				case 225:
				case 248:
				case 314:
				case 323:
				case 326:
				case 337:
				case 341:
				case 357:
				case 377:
				case 379:
				case 391:
				case 397:
				case 401:
				case 409:
				case 410:
				case 428:
				case 448:
				case 451:
				case 471:
				case 473:
				case 491:
				case 512:
				case 513:
				case 524:
				case 526:
				case 536:
				case 543:
				case 546:
				case 554:
				case 558:
				case 587:
				case 592:
				case 600:
				case 606:
				case 607:
				case 636:
				case 641:
				case 652:
				case 658:
				case 661:
					num4 = 52;
					num = 130;
					num2 = 445;
					continue;
				case 220:
					ᜄ = true;
					num3 = 36;
					num4 = 38;
					num = 203;
					num2 = 311;
					continue;
				case 663:
					ᜁ = null;
					num3 = 47;
					num4 = 2;
					num = 272;
					num2 = 137;
					continue;
				case 159:
					num = 125;
					num2 = 385;
					continue;
				case 118:
					num = 166;
					num2 = 345;
					continue;
				case 101:
					num4 = 3;
					num = 198;
					num2 = 208;
					continue;
				case 32:
					properties = A_0.Tables.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public);
					num5 = 0;
					num3 = 34;
					num4 = 102;
					num = 122;
					num2 = 156;
					continue;
				case 571:
					num = 100;
					num2 = 400;
					continue;
				case 490:
					num = 102;
					num2 = 465;
					continue;
				case 498:
					if (true)
					{
						num2 = 509;
						continue;
					}
					goto case 10;
				case 110:
					num4 = 35;
					num = 147;
					num2 = 648;
					continue;
				case 601:
					if (flag3)
					{
						num2 = 134;
						continue;
					}
					goto case 8;
				case 390:
					num4 = 28;
					num = 253;
					num2 = 187;
					continue;
				case 70:
					ᜁ = ᜀ[A_2.Trim()];
					ᜂ = false;
					ᜃ = false;
					ᜄ = false;
					num3 = 2;
					num4 = 83;
					num = 184;
					num2 = 257;
					continue;
				case 191:
					num = 58;
					num2 = 403;
					continue;
				case 494:
					num7 = 0;
					goto IL_2941;
				case 252:
					num3 = 9;
					num4 = 119;
					num = 259;
					num2 = 115;
					continue;
				case 10:
				case 509:
					num2 = 375;
					continue;
				case 615:
					if (num5 < properties.Length)
					{
						PropertyInfo propertyInfo = properties[num5];
						object[] customAttributes = propertyInfo.GetCustomAttributes(inherit: true);
						array = customAttributes;
						num6 = 0;
						num3 = 7;
						num4 = 131;
						num = 159;
						num2 = 676;
					}
					else
					{
						num2 = 329;
					}
					continue;
				case 672:
					num = 274;
					num2 = 291;
					continue;
				case 655:
					num4 = 117;
					num = 286;
					num2 = 368;
					continue;
				case 116:
					num6++;
					num3 = 60;
					num4 = 53;
					num = 145;
					num2 = 200;
					continue;
				case 138:
					if (flag2)
					{
						num2 = 242;
						continue;
					}
					goto case 37;
				case 20:
				case 122:
					num3 = 59;
					num4 = 105;
					num = 15;
					num2 = 190;
					continue;
				case 568:
					if (ᜂ)
					{
						num2 = 343;
						continue;
					}
					goto IL_4208;
				case 50:
					num3 = 46;
					num4 = 128;
					num = 64;
					num2 = 644;
					continue;
				case 610:
					num3 = 44;
					num4 = 72;
					num = 65;
					num2 = 336;
					continue;
				case 393:
					num = 287;
					num2 = 202;
					continue;
				case 505:
					num = 157;
					num2 = 350;
					continue;
				case 454:
				case 647:
					num3 = 25;
					num4 = 9;
					num = 101;
					num2 = 205;
					continue;
				case 375:
					num3 = 57;
					num4 = 113;
					num = 116;
					num2 = 297;
					continue;
				case 263:
					num3 = 30;
					num4 = 132;
					num = 265;
					num2 = 17;
					continue;
				case 516:
					num3 = 41;
					num4 = 91;
					num = 43;
					num2 = 36;
					continue;
				case 8:
					flag4 = ᜁ == null;
					num3 = 11;
					num4 = 40;
					num = 115;
					num2 = 457;
					continue;
				case 132:
				case 135:
					a_3 = 18;
					num3 = 0;
					num4 = 88;
					num = 251;
					num2 = 511;
					continue;
				case 68:
					if (!flag)
					{
						num3 = 3;
						num4 = 142;
						num = 199;
						num2 = 71;
					}
					else
					{
						num2 = 312;
					}
					continue;
				case 486:
					if (0 == 0)
					{
						goto case 330;
					}
					goto case 233;
				case 312:
					num = 21;
					num2 = 389;
					continue;
				case 436:
					{
						num3 = 12;
						num4 = 10;
						num = 69;
						num2 = 78;
						continue;
					}
					IL_13ee:
					flag2 = (byte)num8 != 0;
					num3 = 48;
					num4 = 124;
					num = 228;
					num2 = 597;
					continue;
					IL_4418:
					num3 = 21;
					num4 = 98;
					num = 172;
					num2 = 562;
					continue;
					IL_4208:
					num3 = 51;
					num4 = 126;
					num = 56;
					num2 = 621;
					continue;
					IL_344c:
					flag = (byte)num10 != 0;
					num3 = 1;
					num4 = 144;
					num = 163;
					num2 = 489;
					continue;
					IL_2941:
					flag7 = (byte)num7 != 0;
					num3 = 38;
					num4 = 67;
					num = 202;
					num2 = 194;
					continue;
					IL_2fdc:
					flag6 = (byte)num9 != 0;
					num3 = 37;
					num4 = 74;
					num = 42;
					num2 = 201;
					continue;
				}
				break;
			}
		}
	}
}
