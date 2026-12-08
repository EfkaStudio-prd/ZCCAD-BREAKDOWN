using System;
using System.Collections.Generic;
using System.Reflection;
using DXFLib;

internal class ᝂ : _1738
{
	private Dictionary<string, Type> ᜀ = new Dictionary<string, Type>();

	private DXFEntity ᜁ = null;

	private Stack<DXFEntity> ᜂ = new Stack<DXFEntity>();

	public void _171B(DXFDocument A_0, int A_1, string A_2)
	{
		int a_ = 0;
		switch (0)
		{
		}
		int num3 = default;
		int num4 = default;
		bool flag6 = default;
		_173A obj = default;
		Type type = default;
		bool flag2 = default;
		int a_4 = default;
		int num6 = default;
		object[] array = default;
		int num5 = default;
		Type[] types = default;
		bool flag4 = default;
		bool flag10 = default;
		bool flag5 = default;
		bool flag9 = default;
		int a_3 = default;
		bool flag8 = default;
		bool flag7 = default;
		bool flag = default;
		bool flag3 = default;
		while (true)
		{
			int a_2 = 14;
			int num = 0;
			int num2 = 372;
			while (true)
			{
				int num9;
				int num7;
				int num8;
				switch (num2)
				{
				case 372:
					switch (num)
					{
					default:
						num2 = 361;
						continue;
					case 0:
						break;
					}
					goto case 361;
				case 334:
					num3 = 25;
					num4 = 62;
					num = 169;
					num2 = 336;
					continue;
				case 175:
				case 485:
					flag6 = ᜀ.Count == 0;
					num3 = 21;
					num4 = 95;
					num = 276;
					num2 = 312;
					continue;
				case 363:
					num3 = 41;
					num4 = 40;
					num = 98;
					num2 = 163;
					continue;
				case 141:
					num3 = 39;
					num4 = 110;
					num = 270;
					num2 = 451;
					continue;
				case 24:
				case 491:
					num4 = 33;
					num = 104;
					num2 = 122;
					continue;
				case 471:
					num3 = 44;
					num4 = 74;
					num = 3;
					num2 = 247;
					continue;
				case 531:
					num3 = 10;
					num4 = 69;
					num = 83;
					num2 = 295;
					continue;
				case 338:
					num4 = 107;
					num = 58;
					num2 = 376;
					continue;
				case 582:
					num4 = 125;
					num = 48;
					num2 = 166;
					continue;
				case 568:
					num3 = 2;
					num4 = 109;
					num = 30;
					num2 = 411;
					continue;
				case 42:
					num4 = 47;
					num = 208;
					num2 = 332;
					continue;
				case 306:
					ᜀ.Add(obj.ᜀ, type);
					num3 = 5;
					num4 = 71;
					num = 89;
					num2 = 542;
					continue;
				case 307:
					switch (num4)
					{
					default:
						num2 = 265;
						continue;
					case 0:
						break;
					}
					goto case 384;
				case 19:
					num = 266;
					num2 = 586;
					continue;
				case 509:
					if (ᜁ == null)
					{
						num3 = 17;
						num4 = 79;
						num = 243;
						num2 = 110;
					}
					else
					{
						num2 = 541;
					}
					continue;
				case 507:
					if (flag2)
					{
						num2 = 458;
						continue;
					}
					goto case 380;
				case 256:
					num = 242;
					num2 = 136;
					continue;
				case 342:
					num = 158;
					num2 = 71;
					continue;
				case 544:
					if (0 == 0)
					{
						goto case 304;
					}
					goto case 0;
				case 64:
				case 160:
					a_4 = 15;
					num4 = 0;
					num = 258;
					num2 = 368;
					continue;
				case 415:
					num = 212;
					num2 = 496;
					continue;
				case 458:
					num = 99;
					num2 = 89;
					continue;
				case 538:
					flag2 = A_1 == 0;
					num3 = 12;
					num4 = 86;
					num = 115;
					num2 = 573;
					continue;
				case 284:
					num3 = 47;
					num4 = 126;
					num = 31;
					num2 = 47;
					continue;
				case 280:
					num4 = 64;
					num = 254;
					num2 = 311;
					continue;
				case 282:
					num6++;
					num3 = 45;
					num4 = 60;
					num = 82;
					num2 = 387;
					continue;
				case 240:
					num3 = 24;
					num4 = 24;
					num = 117;
					num2 = 132;
					continue;
				case 7:
				case 13:
				case 14:
				case 20:
				case 23:
				case 27:
				case 34:
				case 35:
				case 38:
				case 48:
				case 49:
				case 55:
				case 56:
				case 58:
				case 61:
				case 69:
				case 74:
				case 77:
				case 81:
				case 83:
				case 93:
				case 103:
				case 104:
				case 106:
				case 111:
				case 113:
				case 121:
				case 123:
				case 128:
				case 138:
				case 140:
				case 142:
				case 145:
				case 158:
				case 164:
				case 165:
				case 174:
				case 181:
				case 182:
				case 183:
				case 191:
				case 200:
				case 216:
				case 218:
				case 219:
				case 223:
				case 227:
				case 229:
				case 237:
				case 243:
				case 245:
				case 252:
				case 255:
				case 257:
				case 258:
				case 264:
				case 266:
				case 268:
				case 269:
				case 281:
				case 287:
				case 294:
				case 298:
				case 308:
				case 313:
				case 316:
				case 317:
				case 320:
				case 324:
				case 325:
				case 327:
				case 331:
				case 339:
				case 346:
				case 348:
				case 351:
				case 358:
				case 364:
				case 377:
				case 388:
				case 391:
				case 393:
				case 394:
				case 399:
				case 403:
				case 404:
				case 407:
				case 408:
				case 409:
				case 412:
				case 413:
				case 416:
				case 421:
				case 423:
				case 425:
				case 429:
				case 430:
				case 439:
				case 449:
				case 452:
				case 453:
				case 457:
				case 470:
				case 477:
				case 478:
				case 481:
				case 482:
				case 486:
				case 490:
				case 495:
				case 502:
				case 505:
				case 518:
				case 524:
				case 527:
				case 529:
				case 530:
				case 532:
				case 545:
				case 552:
				case 559:
				case 560:
				case 565:
				case 571:
				case 578:
				case 583:
				case 587:
					num = 96;
					num2 = 70;
					continue;
				case 288:
				{
					object[] customAttributes = type.GetCustomAttributes(inherit: false);
					array = customAttributes;
					num6 = 0;
					num3 = 48;
					num4 = 76;
					num = 255;
					num2 = 293;
					continue;
				}
				case 535:
					num3 = 9;
					num4 = 59;
					num = 44;
					num2 = 22;
					continue;
				case 91:
					num3 = 38;
					num4 = 119;
					num = 264;
					num2 = 137;
					continue;
				case 515:
					num9 = 0;
					goto IL_430a;
				case 159:
					num = 67;
					num2 = 39;
					continue;
				case 337:
					num7 = 0;
					goto IL_25f6;
				case 475:
					num4 = 54;
					num = 185;
					num2 = 86;
					continue;
				case 418:
					num3 = 18;
					num4 = 49;
					num = 123;
					num2 = 438;
					continue;
				case 304:
					num = 272;
					num2 = 173;
					continue;
				case 204:
					if (!type.IsClass)
					{
						num3 = 29;
						num4 = 114;
						num = 46;
						num2 = 487;
					}
					else
					{
						num2 = 443;
					}
					continue;
				case 185:
					num4 = 105;
					num = 261;
					num2 = 57;
					continue;
				case 253:
					return;
				case 464:
					num9 = (ᜁ.HasChildren ? 1 : 0);
					goto IL_430a;
				case 405:
					num4 = 90;
					num = 265;
					num2 = 349;
					continue;
				case 454:
					if (num5 >= types.Length)
					{
						num2 = 161;
						continue;
					}
					type = types[num5];
					num3 = 43;
					num4 = 96;
					num = 271;
					num2 = 133;
					continue;
				case 398:
					num8 = ((!type.IsAbstract) ? 1 : 0);
					goto IL_2c7b;
				case 228:
					num3 = 35;
					num4 = 20;
					num = 199;
					num2 = 359;
					continue;
				case 561:
					num = 225;
					num2 = 400;
					continue;
				case 380:
					flag4 = ᜁ != null;
					num3 = 33;
					num4 = 7;
					num = 165;
					num2 = 441;
					continue;
				case 443:
					num = 148;
					num2 = 143;
					continue;
				case 151:
					if (flag10)
					{
						num2 = 19;
						continue;
					}
					goto case 569;
				case 569:
					flag5 = ᜀ.ContainsKey(A_2);
					num3 = 16;
					num4 = 14;
					num = 172;
					num2 = 434;
					continue;
				case 330:
					num8 = 0;
					goto IL_2c7b;
				case 225:
					ᜁ = Activator.CreateInstance(ᜀ[A_2]) as DXFEntity;
					num3 = 8;
					num4 = 61;
					num = 105;
					num2 = 345;
					continue;
				case 461:
					switch (num4)
					{
					case 63:
						num = 180;
						num2 = 508;
						break;
					case 19:
						num = 9;
						num2 = 333;
						break;
					case 1:
						num = 124;
						num2 = 78;
						break;
					case 39:
						num = 244;
						num2 = 213;
						break;
					case 115:
						num = 246;
						num2 = 580;
						break;
					case 50:
						num = 257;
						num2 = 43;
						break;
					case 89:
						num = 35;
						num2 = 329;
						break;
					case 11:
						num = 114;
						num2 = 519;
						break;
					case 38:
						num = 97;
						num2 = 374;
						break;
					case 73:
						num = 92;
						num2 = 87;
						break;
					case 61:
						num = 194;
						num2 = 389;
						break;
					case 15:
						num = 197;
						num2 = 437;
						break;
					case 81:
						num = 34;
						num2 = 267;
						break;
					case 97:
						num = 170;
						num2 = 231;
						break;
					case 84:
						num = 206;
						num2 = 462;
						break;
					case 24:
						num = 4;
						num2 = 150;
						break;
					case 90:
						num = 193;
						num2 = 246;
						break;
					case 120:
						num = 275;
						num2 = 95;
						break;
					case 71:
						num = 75;
						num2 = 378;
						break;
					case 46:
						num = 100;
						num2 = 28;
						break;
					case 25:
						num = 245;
						num2 = 187;
						break;
					case 64:
						num = 219;
						num2 = 46;
						break;
					case 77:
						num = 2;
						num2 = 248;
						break;
					case 8:
						num = 72;
						num2 = 114;
						break;
					case 107:
						num = 216;
						num2 = 263;
						break;
					case 14:
						num = 157;
						num2 = 465;
						break;
					case 94:
						num = 268;
						num2 = 37;
						break;
					case 5:
						num = 249;
						num2 = 360;
						break;
					case 23:
						num = 94;
						num2 = 431;
						break;
					case 33:
						num = 201;
						num2 = 566;
						break;
					case 110:
						num = 25;
						num2 = 259;
						break;
					case 56:
						num = 121;
						num2 = 156;
						break;
					case 29:
						num = 154;
						num2 = 350;
						break;
					case 69:
						num = 143;
						num2 = 270;
						break;
					case 47:
						num = 127;
						num2 = 511;
						break;
					case 109:
						num = 232;
						num2 = 260;
						break;
					case 92:
						num = 247;
						num2 = 473;
						break;
					case 20:
						num = 161;
						num2 = 10;
						break;
					case 66:
						num = 230;
						num2 = 318;
						break;
					case 96:
						num = 116;
						num2 = 480;
						break;
					case 34:
						num = 147;
						num2 = 9;
						break;
					case 12:
						num = 149;
						num2 = 2;
						break;
					case 95:
						num = 171;
						num2 = 419;
						break;
					case 76:
						num = 278;
						num2 = 109;
						break;
					case 21:
						num = 250;
						num2 = 547;
						break;
					case 112:
						num = 129;
						num2 = 172;
						break;
					case 111:
						num = 217;
						num2 = 424;
						break;
					case 83:
						num = 174;
						num2 = 12;
						break;
					case 17:
						num = 134;
						num2 = 40;
						break;
					case 98:
						num = 259;
						num2 = 162;
						break;
					case 22:
						num = 184;
						num2 = 436;
						break;
					case 86:
						num = 273;
						num2 = 102;
						break;
					case 117:
						num = 227;
						num2 = 29;
						break;
					case 7:
						num = 26;
						num2 = 217;
						break;
					case 93:
						num = 131;
						num2 = 31;
						break;
					case 6:
						num = 269;
						num2 = 50;
						break;
					case 45:
						num = 91;
						num2 = 176;
						break;
					case 49:
						num = 215;
						num2 = 100;
						break;
					case 124:
						num = 237;
						num2 = 563;
						break;
					case 44:
						num = 122;
						num2 = 73;
						break;
					case 103:
						num = 49;
						num2 = 501;
						break;
					case 72:
						num = 162;
						num2 = 202;
						break;
					case 32:
						num = 136;
						num2 = 130;
						break;
					case 122:
						num = 260;
						num2 = 250;
						break;
					case 113:
						num = 38;
						num2 = 224;
						break;
					case 99:
						num = 130;
						num2 = 352;
						break;
					default:
						num2 = 342;
						break;
					case 105:
						num = 28;
						num2 = 504;
						break;
					case 78:
						num = 218;
						num2 = 18;
						break;
					case 55:
						num = 138;
						num2 = 500;
						break;
					case 41:
						num = 183;
						num2 = 373;
						break;
					case 59:
						num = 27;
						num2 = 289;
						break;
					case 88:
						num = 47;
						num2 = 94;
						break;
					case 37:
						num = 36;
						num2 = 129;
						break;
					case 70:
						num = 60;
						num2 = 17;
						break;
					case 27:
						num = 142;
						num2 = 447;
						break;
					case 52:
						num = 228;
						num2 = 97;
						break;
					case 53:
						num = 186;
						num2 = 66;
						break;
					case 126:
						num = 74;
						num2 = 493;
						break;
					case 108:
						num = 224;
						num2 = 171;
						break;
					case 60:
						num = 248;
						num2 = 190;
						break;
					case 82:
						num = 233;
						num2 = 340;
						break;
					case 9:
						num = 213;
						num2 = 299;
						break;
					case 123:
						num = 181;
						num2 = 221;
						break;
					case 121:
						num = 166;
						num2 = 588;
						break;
					case 74:
						num = 17;
						num2 = 314;
						break;
					case 114:
						num = 90;
						num2 = 168;
						break;
					case 13:
						num = 57;
						num2 = 44;
						break;
					case 79:
						num = 150;
						num2 = 45;
						break;
					case 51:
						num = 118;
						num2 = 262;
						break;
					case 102:
						num = 85;
						num2 = 370;
						break;
					case 28:
						num = 196;
						num2 = 198;
						break;
					case 75:
						num = 144;
						num2 = 506;
						break;
					case 35:
						num = 24;
						num2 = 54;
						break;
					case 2:
						num = 168;
						num2 = 492;
						break;
					case 16:
						num = 76;
						num2 = 1;
						break;
					case 118:
						num = 108;
						num2 = 463;
						break;
					case 85:
						num = 221;
						num2 = 390;
						break;
					case 26:
						num = 29;
						num2 = 558;
						break;
					case 91:
						num = 33;
						num2 = 479;
						break;
					case 101:
						num = 79;
						num2 = 201;
						break;
					case 18:
						num = 59;
						num2 = 446;
						break;
					case 80:
						num = 236;
						num2 = 497;
						break;
					case 54:
						num = 7;
						num2 = 21;
						break;
					case 116:
						num = 50;
						num2 = 107;
						break;
					case 87:
						num = 226;
						num2 = 261;
						break;
					case 58:
						num = 146;
						num2 = 550;
						break;
					case 57:
						num = 81;
						num2 = 383;
						break;
					case 36:
						num = 135;
						num2 = 170;
						break;
					case 42:
						num = 68;
						num2 = 567;
						break;
					case 62:
						num = 175;
						num2 = 296;
						break;
					case 106:
						num = 109;
						num2 = 286;
						break;
					case 68:
						num = 133;
						num2 = 448;
						break;
					case 65:
						num = 65;
						num2 = 460;
						break;
					case 100:
						num = 69;
						num2 = 192;
						break;
					case 48:
						num = 163;
						num2 = 402;
						break;
					case 10:
						num = 263;
						num2 = 53;
						break;
					case 119:
						num = 190;
						num2 = 417;
						break;
					case 30:
						num = 95;
						num2 = 494;
						break;
					case 67:
						num = 235;
						num2 = 401;
						break;
					case 40:
						num = 262;
						num2 = 396;
						break;
					case 4:
						num = 179;
						num2 = 195;
						break;
					case 0:
						num = 220;
						num2 = 543;
						break;
					case 31:
						num = 210;
						num2 = 211;
						break;
					case 43:
						num = 209;
						num2 = 432;
						break;
					case 125:
						num = 103;
						num2 = 178;
						break;
					case 3:
						num = 23;
						num2 = 574;
						break;
					case 104:
						num = 279;
						num2 = 80;
						break;
					}
					continue;
				case 207:
					if (flag9)
					{
						num2 = 279;
						continue;
					}
					goto case 282;
				case 249:
					num7 = (ᜂ.Peek().HasChildren ? 1 : 0);
					goto IL_25f6;
				case 343:
					num3 = 42;
					num4 = 111;
					num = 214;
					num2 = 357;
					continue;
				case 75:
					ᜁ = ᜂ.Pop();
					num3 = 13;
					num4 = 87;
					num = 63;
					num2 = 347;
					continue;
				case 420:
				case 584:
					num3 = 28;
					num4 = 8;
					num = 274;
					num2 = 456;
					continue;
				case 188:
					switch (num3)
					{
					case 3:
						num4 = 11;
						num = 13;
						num2 = 537;
						break;
					case 10:
						num4 = 112;
						num = 20;
						num2 = 303;
						break;
					case 27:
						num4 = 123;
						num = 61;
						num2 = 488;
						break;
					case 19:
						num4 = 30;
						num = 62;
						num2 = 310;
						break;
					case 8:
						num4 = 108;
						num = 200;
						num2 = 468;
						break;
					case 37:
						num4 = 31;
						num = 19;
						num2 = 26;
						break;
					case 5:
						num4 = 53;
						num = 84;
						num2 = 146;
						break;
					case 25:
						num4 = 77;
						num = 88;
						num2 = 335;
						break;
					case 18:
						num4 = 28;
						num = 107;
						num2 = 157;
						break;
					case 49:
						num4 = 1;
						num = 8;
						num2 = 41;
						break;
					case 2:
						num4 = 22;
						num = 77;
						num2 = 484;
						break;
					case 15:
						num4 = 102;
						num = 191;
						num2 = 353;
						break;
					case 4:
						if (true)
						{
						}
						num4 = 29;
						num = 112;
						num2 = 72;
						break;
					case 32:
						num4 = 120;
						num = 40;
						num2 = 414;
						break;
					case 46:
						num4 = 4;
						num = 137;
						num2 = 570;
						break;
					case 30:
						num4 = 73;
						num = 251;
						num2 = 82;
						break;
					case 17:
						num4 = 67;
						num = 188;
						num2 = 549;
						break;
					case 0:
						num4 = 51;
						num = 207;
						num2 = 101;
						break;
					case 42:
						num4 = 15;
						num = 86;
						num2 = 214;
						break;
					case 44:
						num4 = 48;
						num = 45;
						num2 = 8;
						break;
					case 6:
						num4 = 9;
						num = 11;
						num2 = 534;
						break;
					case 38:
						num4 = 113;
						num = 151;
						num2 = 189;
						break;
					case 14:
						num4 = 27;
						num = 132;
						num2 = 5;
						break;
					case 41:
						num4 = 50;
						num = 12;
						num2 = 244;
						break;
					default:
						num2 = 539;
						break;
					case 50:
						num4 = 80;
						num = 93;
						num2 = 196;
						break;
					case 1:
						num4 = 89;
						num = 222;
						num2 = 131;
						break;
					case 11:
						num4 = 68;
						num = 231;
						num2 = 92;
						break;
					case 45:
						num4 = 88;
						num = 240;
						num2 = 277;
						break;
					case 35:
						num4 = 83;
						num = 32;
						num2 = 230;
						break;
					case 23:
						num4 = 36;
						num2 = 239;
						break;
					case 7:
						num4 = 92;
						num = 71;
						num2 = 291;
						break;
					case 33:
						num4 = 122;
						num = 152;
						num2 = 536;
						break;
					case 9:
						num4 = 17;
						num = 42;
						num2 = 135;
						break;
					case 29:
						num4 = 10;
						num = 106;
						num2 = 112;
						break;
					case 43:
						num4 = 70;
						num = 202;
						num2 = 84;
						break;
					case 21:
						num4 = 19;
						num = 73;
						num2 = 276;
						break;
					case 16:
						num4 = 75;
						num = 110;
						num2 = 354;
						break;
					case 34:
						num4 = 18;
						num = 159;
						num2 = 152;
						break;
					case 40:
						num4 = 98;
						num = 205;
						num2 = 144;
						break;
					case 28:
						num4 = 25;
						num = 252;
						num2 = 59;
						break;
					case 24:
						num4 = 32;
						num = 153;
						num2 = 32;
						break;
					case 22:
						num4 = 38;
						num = 55;
						num2 = 579;
						break;
					case 51:
						num4 = 43;
						num = 15;
						num2 = 6;
						break;
					case 13:
						num4 = 104;
						num = 128;
						num2 = 469;
						break;
					case 39:
						num4 = 78;
						num = 211;
						num2 = 272;
						break;
					case 26:
						num4 = 46;
						num = 66;
						num2 = 68;
						break;
					case 36:
						num4 = 100;
						num = 182;
						num2 = 153;
						break;
					case 47:
						num4 = 35;
						num = 120;
						num2 = 371;
						break;
					case 20:
						num4 = 66;
						num = 70;
						num2 = 235;
						break;
					case 48:
						num4 = 55;
						num = 0;
						num2 = 186;
						break;
					case 12:
						num4 = 63;
						num = 238;
						num2 = 442;
						break;
					case 31:
						num4 = 42;
						num = 277;
						num2 = 179;
						break;
					}
					continue;
				case 36:
					flag10 = A_2 == TextReaderExtensions.ᜂ(TextReaderExtensions.ᜁ(TextReaderExtensions.ᜀ(TextReaderExtensions.c("琧簉䰝㑱㑺౸", a_), a_2), a_4), a_3);
					num3 = 22;
					num4 = 57;
					num = 239;
					num2 = 428;
					continue;
				case 503:
					num = 203;
					num2 = 369;
					continue;
				case 292:
					num4 = 85;
					num = 223;
					num2 = 251;
					continue;
				case 361:
					num2 = 64;
					continue;
				case 375:
					num4 = 121;
					num = 111;
					num2 = 302;
					continue;
				case 297:
					if (num6 < array.Length)
					{
						object obj2 = array[num6];
						obj = obj2 as _173A;
						flag9 = obj != null;
						num3 = 31;
						num4 = 5;
						num = 160;
						num2 = 76;
					}
					else
					{
						num2 = 4;
					}
					continue;
				case 233:
					num4 = 91;
					num = 119;
					num2 = 278;
					continue;
				case 205:
					num = 140;
					num2 = 540;
					continue;
				case 127:
					if (flag8)
					{
						num2 = 256;
						continue;
					}
					goto case 225;
				case 1:
				case 2:
				case 5:
				case 6:
				case 8:
				case 9:
				case 10:
				case 12:
				case 15:
				case 16:
				case 17:
				case 18:
				case 21:
				case 22:
				case 25:
				case 26:
				case 28:
				case 29:
				case 31:
				case 32:
				case 37:
				case 39:
				case 40:
				case 41:
				case 43:
				case 44:
				case 45:
				case 46:
				case 47:
				case 50:
				case 53:
				case 54:
				case 57:
				case 59:
				case 60:
				case 63:
				case 65:
				case 66:
				case 67:
				case 68:
				case 70:
				case 71:
				case 72:
				case 73:
				case 76:
				case 78:
				case 80:
				case 82:
				case 84:
				case 86:
				case 87:
				case 88:
				case 89:
				case 92:
				case 94:
				case 95:
				case 97:
				case 98:
				case 100:
				case 101:
				case 102:
				case 107:
				case 108:
				case 109:
				case 110:
				case 112:
				case 114:
				case 117:
				case 120:
				case 122:
				case 125:
				case 129:
				case 130:
				case 131:
				case 132:
				case 133:
				case 134:
				case 135:
				case 136:
				case 137:
				case 143:
				case 144:
				case 146:
				case 149:
				case 150:
				case 152:
				case 153:
				case 154:
				case 156:
				case 157:
				case 162:
				case 163:
				case 166:
				case 167:
				case 168:
				case 169:
				case 170:
				case 171:
				case 172:
				case 173:
				case 176:
				case 178:
				case 179:
				case 186:
				case 187:
				case 189:
				case 190:
				case 192:
				case 195:
				case 196:
				case 198:
				case 201:
				case 202:
				case 203:
				case 210:
				case 211:
				case 213:
				case 214:
				case 217:
				case 220:
				case 221:
				case 224:
				case 230:
				case 231:
				case 234:
				case 235:
				case 241:
				case 244:
				case 246:
				case 247:
				case 248:
				case 250:
				case 251:
				case 259:
				case 260:
				case 261:
				case 262:
				case 263:
				case 267:
				case 270:
				case 272:
				case 276:
				case 277:
				case 278:
				case 286:
				case 289:
				case 291:
				case 293:
				case 295:
				case 296:
				case 299:
				case 301:
				case 302:
				case 303:
				case 305:
				case 310:
				case 311:
				case 312:
				case 314:
				case 318:
				case 319:
				case 329:
				case 332:
				case 333:
				case 335:
				case 336:
				case 340:
				case 345:
				case 347:
				case 349:
				case 350:
				case 352:
				case 353:
				case 354:
				case 357:
				case 359:
				case 360:
				case 362:
				case 366:
				case 367:
				case 368:
				case 369:
				case 370:
				case 371:
				case 373:
				case 374:
				case 376:
				case 378:
				case 381:
				case 382:
				case 383:
				case 387:
				case 389:
				case 390:
				case 392:
				case 396:
				case 397:
				case 400:
				case 401:
				case 402:
				case 410:
				case 411:
				case 414:
				case 417:
				case 419:
				case 422:
				case 424:
				case 428:
				case 431:
				case 432:
				case 434:
				case 436:
				case 437:
				case 438:
				case 440:
				case 441:
				case 442:
				case 445:
				case 446:
				case 447:
				case 448:
				case 451:
				case 456:
				case 459:
				case 460:
				case 462:
				case 463:
				case 465:
				case 467:
				case 468:
				case 469:
				case 473:
				case 476:
				case 479:
				case 480:
				case 484:
				case 487:
				case 488:
				case 492:
				case 493:
				case 494:
				case 496:
				case 497:
				case 498:
				case 500:
				case 501:
				case 504:
				case 506:
				case 508:
				case 511:
				case 514:
				case 516:
				case 517:
				case 519:
				case 520:
				case 522:
				case 526:
				case 528:
				case 534:
				case 536:
				case 537:
				case 540:
				case 542:
				case 543:
				case 547:
				case 549:
				case 550:
				case 556:
				case 558:
				case 563:
				case 564:
				case 566:
				case 567:
				case 570:
				case 573:
				case 574:
				case 579:
				case 580:
				case 586:
				case 588:
					num2 = 177;
					continue;
				case 177:
					num2 = num switch
					{
						56 => 338, 
						36 => 180, 
						231 => 287, 
						276 => 158, 
						78 => 56, 
						87 => 478, 
						114 => 288, 
						119 => 346, 
						17 => 105, 
						44 => 216, 
						159 => 34, 
						194 => 155, 
						110 => 421, 
						41 => 81, 
						233 => 116, 
						216 => 254, 
						4 => 119, 
						66 => 325, 
						100 => 420, 
						137 => 320, 
						27 => 0, 
						161 => 386, 
						157 => 238, 
						81 => 406, 
						147 => 343, 
						220 => 62, 
						59 => 380, 
						155 => 140, 
						2 => 306, 
						258 => 307, 
						271 => 388, 
						199 => 532, 
						75 => 99, 
						205 => 327, 
						232 => 521, 
						185 => 14, 
						103 => 240, 
						170 => 395, 
						129 => 509, 
						180 => 507, 
						249 => 199, 
						8 => 423, 
						77 => 453, 
						225 => 209, 
						45 => 530, 
						16 => 237, 
						32 => 227, 
						190 => 525, 
						92 => 531, 
						13 => 191, 
						160 => 174, 
						247 => 271, 
						98 => 83, 
						239 => 559, 
						215 => 328, 
						204 => 544, 
						47 => 489, 
						219 => 321, 
						273 => 546, 
						115 => 391, 
						112 => 74, 
						162 => 555, 
						82 => 351, 
						7 => 418, 
						229 => 233, 
						279 => 455, 
						153 => 505, 
						201 => 275, 
						242 => 11, 
						55 => 181, 
						179 => 75, 
						34 => 433, 
						99 => 90, 
						241 => 292, 
						6 => 384, 
						250 => 194, 
						207 => 258, 
						184 => 315, 
						133 => 226, 
						208 => 408, 
						126 => 139, 
						106 => 404, 
						40 => 255, 
						261 => 77, 
						73 => 502, 
						136 => 535, 
						182 => 128, 
						235 => 515, 
						265 => 518, 
						15 => 252, 
						259 => 337, 
						138 => 274, 
						89 => 524, 
						95 => 491, 
						53 => 218, 
						60 => 204, 
						37 => 182, 
						223 => 358, 
						269 => 141, 
						169 => 49, 
						54 => 164, 
						262 => 285, 
						252 => 200, 
						158 => 290, 
						22 => 281, 
						246 => 363, 
						163 => 557, 
						176 => 313, 
						85 => 253, 
						28 => 568, 
						142 => 464, 
						122 => 326, 
						33 => 91, 
						149 => 197, 
						245 => 454, 
						49 => 553, 
						253 => 257, 
						104 => 61, 
						109 => 309, 
						174 => 398, 
						274 => 229, 
						84 => 482, 
						130 => 444, 
						172 => 111, 
						127 => 33, 
						213 => 575, 
						255 => 529, 
						118 => 538, 
						277 => 425, 
						210 => 24, 
						97 => 151, 
						62 => 103, 
						31 => 339, 
						263 => 330, 
						197 => 450, 
						128 => 393, 
						171 => 147, 
						243 => 394, 
						123 => 429, 
						221 => 334, 
						151 => 324, 
						211 => 7, 
						105 => 27, 
						11 => 138, 
						50 => 148, 
						145 => 69, 
						96 => 461, 
						120 => 490, 
						68 => 207, 
						148 => 475, 
						218 => 322, 
						134 => 249, 
						38 => 341, 
						52 => 578, 
						3 => 545, 
						203 => 280, 
						141 => 185, 
						61 => 486, 
						188 => 266, 
						166 => 300, 
						64 => 416, 
						116 => 466, 
						102 => 348, 
						183 => 188, 
						51 => 439, 
						156 => 232, 
						178 => 405, 
						196 => 228, 
						186 => 282, 
						257 => 52, 
						152 => 565, 
						19 => 223, 
						154 => 297, 
						1 => 457, 
						209 => 569, 
						175 => 273, 
						270 => 571, 
						181 => 127, 
						48 => 48, 
						177 => 308, 
						71 => 294, 
						187 => 582, 
						39 => 58, 
						80 => 548, 
						121 => 115, 
						135 => 581, 
						35 => 584, 
						189 => 552, 
						256 => 245, 
						168 => 126, 
						117 => 38, 
						267 => 317, 
						195 => 215, 
						20 => 412, 
						165 => 142, 
						202 => 403, 
						193 => 124, 
						93 => 407, 
						198 => 375, 
						90 => 379, 
						0 => 560, 
						150 => 577, 
						237 => 426, 
						65 => 206, 
						238 => 470, 
						18 => 20, 
						214 => 430, 
						234 => 583, 
						222 => 298, 
						83 => 399, 
						21 => 587, 
						86 => 23, 
						248 => 572, 
						240 => 106, 
						111 => 316, 
						260 => 344, 
						12 => 449, 
						224 => 30, 
						70 => 364, 
						173 => 145, 
						26 => 118, 
						275 => 225, 
						9 => 242, 
						167 => 104, 
						76 => 427, 
						67 => 42, 
						206 => 472, 
						140 => 304, 
						139 => 481, 
						200 => 477, 
						125 => 121, 
						30 => 93, 
						144 => 79, 
						91 => 175, 
						132 => 377, 
						254 => 113, 
						113 => 13, 
						25 => 193, 
						146 => 551, 
						107 => 268, 
						24 => 36, 
						46 => 183, 
						212 => 85, 
						227 => 96, 
						23 => 284, 
						5 => 331, 
						72 => 474, 
						43 => 165, 
						226 => 208, 
						164 => 219, 
						94 => 523, 
						268 => 3, 
						108 => 562, 
						10 => 527, 
						63 => 495, 
						217 => 356, 
						192 => 409, 
						131 => 471, 
						264 => 269, 
						244 => 576, 
						191 => 413, 
						228 => 585, 
						236 => 554, 
						69 => 512, 
						272 => 323, 
						143 => 510, 
						266 => 212, 
						57 => 485, 
						58 => 123, 
						42 => 452, 
						29 => 533, 
						230 => 184, 
						74 => 385, 
						88 => 55, 
						278 => 483, 
						14 => 264, 
						251 => 35, 
						79 => 513, 
						124 => 222, 
						101 => 243, 
						_ => 160, 
					};
					continue;
				case 581:
					if (flag7)
					{
						num2 = 236;
						continue;
					}
					goto case 271;
				case 539:
					num = 156;
					num2 = 381;
					continue;
				case 557:
					flag = ᜂ.Count != 0;
					num3 = 20;
					num4 = 124;
					num = 64;
					num2 = 517;
					continue;
				case 271:
					num5++;
					num3 = 1;
					num4 = 94;
					num = 101;
					num2 = 522;
					continue;
				case 239:
					if (true)
					{
						num2 = 365;
						continue;
					}
					goto case 51;
				case 236:
					num = 198;
					num2 = 476;
					continue;
				case 541:
					num = 56;
					num2 = 564;
					continue;
				case 575:
					num3 = 14;
					num4 = 58;
					num = 14;
					num2 = 88;
					continue;
				case 85:
					num4 = 82;
					num = 37;
					num2 = 169;
					continue;
				case 116:
					num4 = 45;
					num = 102;
					num2 = 422;
					continue;
				case 161:
					num = 80;
					num2 = 301;
					continue;
				case 283:
					num = 195;
					num2 = 397;
					continue;
				case 341:
					num3 = 7;
					num4 = 101;
					num = 43;
					num2 = 220;
					continue;
				case 139:
				case 290:
					a_3 = 0;
					num3 = 0;
					num4 = 39;
					num = 41;
					num2 = 528;
					continue;
				case 355:
					num = 178;
					num2 = 392;
					continue;
				case 326:
					num3 = 49;
					num4 = 116;
					num = 39;
					num2 = 516;
					continue;
				case 344:
					if (flag4)
					{
						num2 = 499;
						continue;
					}
					return;
				case 274:
				case 489:
					num3 = 4;
					num4 = 23;
					num = 10;
					num2 = 63;
					continue;
				case 232:
					num4 = 13;
					num = 167;
					num2 = 498;
					continue;
				case 30:
					if (ᜂ.Count <= 0)
					{
						num3 = 40;
						num4 = 72;
						num = 189;
						num2 = 67;
					}
					else
					{
						num2 = 435;
					}
					continue;
				case 90:
					num4 = 3;
					num = 87;
					num2 = 60;
					continue;
				case 0:
					num2 = 205;
					continue;
				case 450:
				case 554:
					num3 = 34;
					num4 = 21;
					num = 139;
					num2 = 149;
					continue;
				case 242:
					if (flag6)
					{
						num2 = 503;
						continue;
					}
					goto case 538;
				case 209:
					num4 = 34;
					num = 267;
					num2 = 120;
					continue;
				case 4:
					num = 229;
					num2 = 167;
					continue;
				case 279:
					num = 241;
					num2 = 25;
					continue;
				case 322:
					ᜂ.Peek().Children.Add(ᜁ);
					num3 = 19;
					num4 = 16;
					num = 113;
					num2 = 556;
					continue;
				case 226:
					types = Assembly.GetCallingAssembly().GetTypes();
					num5 = 0;
					num3 = 26;
					num4 = 26;
					num = 155;
					num2 = 467;
					continue;
				case 472:
					if (0 == 0)
					{
						goto case 343;
					}
					goto case 275;
				case 435:
					num = 187;
					num2 = 526;
					continue;
				case 124:
					num3 = 30;
					num4 = 97;
					num = 164;
					num2 = 15;
					continue;
				case 321:
					num3 = 11;
					num4 = 52;
					num = 53;
					num2 = 459;
					continue;
				case 455:
					num3 = 51;
					num4 = 56;
					num = 78;
					num2 = 98;
					continue;
				case 79:
					if (!flag5)
					{
						ᜁ = null;
						num3 = 50;
						num4 = 2;
						num = 173;
						num2 = 203;
					}
					else
					{
						num2 = 355;
					}
					continue;
				case 215:
					num4 = 6;
					num = 145;
					num2 = 241;
					continue;
				case 254:
					num3 = 6;
					num4 = 99;
					num = 1;
					num2 = 108;
					continue;
				case 222:
					ᜂ.Push(ᜁ);
					num3 = 32;
					num4 = 81;
					num = 256;
					num2 = 367;
					continue;
				case 11:
					num4 = 44;
					num = 176;
					num2 = 154;
					continue;
				case 212:
					num4 = 93;
					num = 253;
					num2 = 234;
					continue;
				case 275:
					num2 = 561;
					continue;
				case 315:
					ᜁ.ParseGroupCode(A_1, A_2);
					num3 = 15;
					num4 = 106;
					num = 5;
					num2 = 440;
					continue;
				case 384:
					num = 126;
					num2 = 319;
					continue;
				case 576:
					switch (num3)
					{
					case 0:
						break;
					default:
						num2 = 415;
						continue;
					}
					goto case 116;
				case 300:
					num3 = 3;
					num4 = 37;
					num = 18;
					num2 = 117;
					continue;
				case 512:
					if (!flag3)
					{
						A_0.Entities.Add(ᜁ);
						num3 = 37;
						num4 = 103;
						num = 54;
						num2 = 16;
					}
					else
					{
						num2 = 283;
					}
					continue;
				case 3:
				case 62:
				case 96:
				case 99:
				case 105:
				case 115:
				case 118:
				case 119:
				case 126:
				case 147:
				case 148:
				case 155:
				case 180:
				case 193:
				case 194:
				case 197:
				case 199:
				case 206:
				case 208:
				case 238:
				case 273:
				case 285:
				case 309:
				case 323:
				case 328:
				case 356:
				case 379:
				case 385:
				case 386:
				case 395:
				case 406:
				case 426:
				case 427:
				case 433:
				case 444:
				case 466:
				case 474:
				case 483:
				case 510:
				case 513:
				case 521:
				case 523:
				case 525:
				case 533:
				case 546:
				case 551:
				case 553:
				case 555:
				case 562:
				case 572:
				case 577:
				case 585:
					num4 = 41;
					num = 177;
					num2 = 210;
					continue;
				case 33:
					num3 = 46;
					num4 = 65;
					num = 192;
					num2 = 65;
					continue;
				case 265:
					num = 6;
					num2 = 520;
					continue;
				case 51:
				case 365:
					num = 21;
					num2 = 366;
					continue;
				case 548:
					num4 = 115;
					num = 22;
					num2 = 134;
					continue;
				case 184:
					if (flag)
					{
						num2 = 159;
						continue;
					}
					goto case 455;
				case 499:
					num = 141;
					num2 = 382;
					continue;
				case 52:
					{
						num3 = 0;
						num4 = 0;
						num = 52;
						num2 = 514;
						continue;
					}
					IL_2c7b:
					flag7 = (byte)num8 != 0;
					num3 = 23;
					num4 = 117;
					num = 234;
					num2 = 305;
					continue;
					IL_25f6:
					flag3 = (byte)num7 != 0;
					num3 = 36;
					num4 = 118;
					num = 16;
					num2 = 445;
					continue;
					IL_430a:
					flag8 = (byte)num9 != 0;
					num3 = 27;
					num4 = 12;
					num = 51;
					num2 = 125;
					continue;
				}
				break;
			}
		}
	}
}
