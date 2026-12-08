using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace DXFLib;

[_173A("TOLERANCE")]
public class DXFTolerance : DXFEntity
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string ᜀ;

	private DXFPoint ᜁ = new DXFPoint();

	private DXFPoint ᜂ = new DXFPoint();

	private DXFPoint ᜃ = new DXFPoint();

	public string DimensionStyle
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

	public DXFPoint ExtrusionDirection => ᜂ;

	public DXFPoint Direction => ᜃ;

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
			int num2 = 450;
			while (true)
			{
				switch (num2)
				{
				case 450:
					switch (num)
					{
					default:
						num2 = 160;
						continue;
					case 0:
						break;
					}
					goto case 160;
				case 4:
				case 5:
				case 11:
				case 17:
				case 20:
				case 32:
				case 42:
				case 43:
				case 44:
				case 53:
				case 59:
				case 65:
				case 70:
				case 72:
				case 76:
				case 78:
				case 79:
				case 85:
				case 91:
				case 100:
				case 116:
				case 117:
				case 121:
				case 124:
				case 125:
				case 129:
				case 132:
				case 137:
				case 138:
				case 141:
				case 142:
				case 143:
				case 149:
				case 150:
				case 158:
				case 169:
				case 171:
				case 172:
				case 173:
				case 175:
				case 182:
				case 184:
				case 185:
				case 194:
				case 200:
				case 203:
				case 209:
				case 211:
				case 217:
				case 218:
				case 221:
				case 226:
				case 228:
				case 235:
				case 240:
				case 250:
				case 255:
				case 266:
				case 267:
				case 274:
				case 276:
				case 278:
				case 290:
				case 291:
				case 293:
				case 295:
				case 297:
				case 298:
				case 302:
				case 313:
				case 318:
				case 320:
				case 327:
				case 328:
				case 334:
				case 335:
				case 338:
				case 339:
				case 340:
				case 349:
				case 357:
				case 369:
				case 374:
				case 375:
				case 377:
				case 380:
				case 382:
				case 383:
				case 393:
				case 395:
				case 396:
				case 398:
				case 400:
				case 408:
				case 409:
				case 418:
				case 420:
				case 422:
				case 423:
				case 430:
				case 431:
				case 433:
				case 447:
				case 454:
				case 455:
				case 458:
				case 460:
				case 466:
				case 490:
				case 499:
				case 510:
					num = 232;
					num2 = 188;
					continue;
				case 21:
					num4 = 46;
					num = 106;
					num2 = 112;
					continue;
				case 55:
					num = 66;
					num2 = 386;
					continue;
				case 258:
					num3 = 26;
					num4 = 99;
					num = 98;
					num2 = 270;
					continue;
				case 19:
					num3 = 34;
					num4 = 27;
					num = 214;
					num2 = 356;
					continue;
				case 265:
					return;
				case 350:
					num3 = 6;
					num4 = 0;
					num = 146;
					num2 = 259;
					continue;
				case 136:
					if (num5 == 11)
					{
						Direction.X = double.Parse(value);
						num3 = 41;
						num4 = 36;
						num = 13;
						num2 = 322;
					}
					else
					{
						num2 = 498;
					}
					continue;
				case 509:
					num = 142;
					num2 = 256;
					continue;
				case 7:
				case 14:
				case 28:
				case 41:
				case 68:
				case 83:
				case 87:
				case 89:
				case 90:
				case 107:
				case 135:
				case 153:
				case 159:
				case 162:
				case 163:
				case 167:
				case 197:
				case 199:
				case 213:
				case 224:
				case 248:
				case 262:
				case 272:
				case 279:
				case 280:
				case 289:
				case 305:
				case 308:
				case 311:
				case 314:
				case 326:
				case 329:
				case 358:
				case 364:
				case 378:
				case 391:
				case 404:
				case 416:
				case 427:
				case 436:
				case 445:
				case 446:
				case 457:
				case 496:
				case 502:
				case 505:
					num4 = 63;
					num = 105;
					num2 = 71;
					continue;
				case 126:
					num4 = 107;
					num = 194;
					num2 = 477;
					continue;
				case 283:
					if (true)
					{
						num2 = 195;
						continue;
					}
					goto case 9;
				case 366:
					num4 = 10;
					num = 64;
					num2 = 392;
					continue;
				case 497:
					return;
				case 406:
					return;
				case 98:
					return;
				case 33:
					if (num5 != 31)
					{
						num2 = 242;
						continue;
					}
					Direction.Z = double.Parse(value);
					num3 = 7;
					num4 = 28;
					num = 32;
					num2 = 229;
					continue;
				case 442:
					num3 = 17;
					num4 = 73;
					num = 11;
					num2 = 67;
					continue;
				case 81:
					num3 = 5;
					num4 = 97;
					num = 26;
					num2 = 345;
					continue;
				case 190:
					num4 = 32;
					num = 1;
					num2 = 246;
					continue;
				case 370:
					num3 = 19;
					num4 = 85;
					num = 62;
					num2 = 355;
					continue;
				case 462:
					if (false)
					{
						goto case 22;
					}
					goto case 363;
				case 69:
					num3 = 20;
					num4 = 26;
					num = 173;
					num2 = 294;
					continue;
				case 101:
					num3 = 38;
					num4 = 93;
					num = 65;
					num2 = 93;
					continue;
				case 253:
					return;
				case 62:
					num3 = 21;
					num4 = 78;
					num = 164;
					num2 = 94;
					continue;
				case 39:
					num4 = 8;
					num = 12;
					num2 = 210;
					continue;
				case 412:
					num = 225;
					num2 = 115;
					continue;
				case 160:
					num2 = 193;
					continue;
				case 128:
					if (num5 != 30)
					{
						num2 = 45;
						continue;
					}
					InsertionPoint.Z = double.Parse(value);
					num3 = 0;
					num4 = 18;
					num = 74;
					num2 = 307;
					continue;
				case 333:
					num3 = 16;
					num4 = 30;
					num = 237;
					num2 = 492;
					continue;
				case 336:
					num3 = 13;
					num4 = 110;
					num = 19;
					num2 = 24;
					continue;
				case 388:
					if (num5 != 10)
					{
						num2 = 439;
						continue;
					}
					InsertionPoint.X = double.Parse(value);
					num3 = 24;
					num4 = 48;
					num = 147;
					num2 = 500;
					continue;
				case 483:
					num4 = 6;
					num = 166;
					num2 = 51;
					continue;
				case 453:
					num3 = 39;
					num4 = 20;
					num = 131;
					num2 = 15;
					continue;
				case 508:
					return;
				case 242:
					num = 25;
					num2 = 469;
					continue;
				case 215:
					num4 = 94;
					num = 167;
					num2 = 2;
					continue;
				case 202:
					num3 = 44;
					num4 = 67;
					num = 95;
					num2 = 414;
					continue;
				case 411:
					num3 = 43;
					num4 = 21;
					num = 6;
					num2 = 131;
					continue;
				case 264:
					num4 = 68;
					num = 203;
					num2 = 372;
					continue;
				case 296:
					return;
				case 456:
					num = 211;
					num2 = 444;
					continue;
				case 105:
					num3 = 27;
					num4 = 98;
					num = 85;
					num2 = 95;
					continue;
				case 47:
					num = 23;
					num2 = 425;
					continue;
				case 401:
					num3 = 45;
					num4 = 71;
					num = 134;
					num2 = 353;
					continue;
				case 119:
					return;
				case 103:
					if (0 == 0)
					{
						goto case 81;
					}
					goto case 40;
				case 176:
					num = 177;
					num2 = 268;
					continue;
				case 387:
					num = 102;
					num2 = 394;
					continue;
				case 474:
					if (num5 <= 21)
					{
						num2 = 412;
						continue;
					}
					num3 = 32;
					num4 = 74;
					num = 59;
					num2 = 247;
					continue;
				case 40:
					num2 = 191;
					continue;
				case 437:
					return;
				case 191:
					num = 121;
					num2 = 451;
					continue;
				case 299:
					return;
				case 332:
					num4 = 13;
					num = 34;
					num2 = 479;
					continue;
				case 45:
					num = 52;
					num2 = 321;
					continue;
				case 361:
					num3 = 10;
					num4 = 84;
					num = 44;
					num2 = 368;
					continue;
				case 97:
					num3 = 37;
					num4 = 3;
					num = 191;
					num2 = 86;
					continue;
				case 168:
					if (num5 <= 10)
					{
						num2 = 484;
						continue;
					}
					num3 = 4;
					num4 = 91;
					num = 155;
					num2 = 419;
					continue;
				case 92:
					if (num5 == 21)
					{
						Direction.Y = double.Parse(value);
						num3 = 36;
						num4 = 95;
						num = 205;
						num2 = 390;
					}
					else
					{
						num2 = 360;
					}
					continue;
				case 287:
					num3 = 1;
					num4 = 57;
					num = 70;
					num2 = 238;
					continue;
				case 360:
					num = 137;
					num2 = 489;
					continue;
				case 282:
					num3 = 22;
					num4 = 45;
					num = 87;
					num2 = 233;
					continue;
				case 22:
					num2 = 363;
					continue;
				case 63:
					switch (num4)
					{
					case 25:
						num = 156;
						num2 = 331;
						break;
					case 32:
						num = 242;
						num2 = 488;
						break;
					case 98:
						num = 139;
						num2 = 325;
						break;
					case 36:
						num = 57;
						num2 = 385;
						break;
					case 55:
						num = 198;
						num2 = 421;
						break;
					case 63:
						num = 148;
						num2 = 204;
						break;
					case 42:
						num = 116;
						num2 = 306;
						break;
					case 17:
						num = 15;
						num2 = 478;
						break;
					case 8:
						num = 56;
						num2 = 108;
						break;
					case 13:
						num = 89;
						num2 = 148;
						break;
					case 96:
						num = 76;
						num2 = 352;
						break;
					case 97:
						num = 154;
						num2 = 37;
						break;
					case 10:
						num = 92;
						num2 = 25;
						break;
					case 35:
						num = 96;
						num2 = 249;
						break;
					case 52:
						num = 112;
						num2 = 177;
						break;
					case 79:
						num = 136;
						num2 = 403;
						break;
					case 7:
						num = 104;
						num2 = 157;
						break;
					case 43:
						num = 103;
						num2 = 104;
						break;
					case 68:
						num = 41;
						num2 = 271;
						break;
					case 59:
						num = 80;
						num2 = 432;
						break;
					case 109:
						num = 145;
						num2 = 470;
						break;
					case 18:
						num = 175;
						num2 = 324;
						break;
					case 60:
						num = 162;
						num2 = 381;
						break;
					case 24:
						num = 53;
						num2 = 74;
						break;
					case 46:
						num = 122;
						num2 = 122;
						break;
					case 58:
						num = 110;
						num2 = 35;
						break;
					case 87:
						num = 219;
						num2 = 133;
						break;
					case 72:
						num = 144;
						num2 = 236;
						break;
					case 71:
						num = 86;
						num2 = 503;
						break;
					case 84:
						num = 22;
						num2 = 6;
						break;
					case 70:
						num = 241;
						num2 = 146;
						break;
					case 93:
						num = 37;
						num2 = 82;
						break;
					case 47:
						num = 31;
						num2 = 257;
						break;
					case 102:
						num = 201;
						num2 = 179;
						break;
					case 45:
						num = 181;
						num2 = 147;
						break;
					case 0:
						num = 216;
						num2 = 96;
						break;
					case 106:
						num = 126;
						num2 = 428;
						break;
					case 75:
						num = 78;
						num2 = 10;
						break;
					case 29:
						num = 127;
						num2 = 362;
						break;
					case 73:
						num = 204;
						num2 = 487;
						break;
					case 41:
						num = 114;
						num2 = 480;
						break;
					case 51:
						num = 172;
						num2 = 178;
						break;
					case 77:
						num = 7;
						num2 = 144;
						break;
					case 11:
						num = 168;
						num2 = 261;
						break;
					case 54:
						num = 46;
						num2 = 310;
						break;
					case 81:
						num = 180;
						num2 = 449;
						break;
					case 107:
						num = 141;
						num2 = 183;
						break;
					case 15:
						num = 82;
						num2 = 88;
						break;
					case 82:
						num = 4;
						num2 = 467;
						break;
					case 23:
						num = 209;
						num2 = 151;
						break;
					case 69:
						num = 101;
						num2 = 504;
						break;
					case 27:
						num = 24;
						num2 = 170;
						break;
					case 14:
						num = 77;
						num2 = 429;
						break;
					case 101:
						num = 39;
						num2 = 285;
						break;
					case 12:
						num = 208;
						num2 = 102;
						break;
					case 39:
						num = 188;
						num2 = 130;
						break;
					case 88:
						num = 111;
						num2 = 3;
						break;
					case 31:
						num = 160;
						num2 = 134;
						break;
					case 80:
						num = 186;
						num2 = 452;
						break;
					case 33:
						num = 100;
						num2 = 52;
						break;
					default:
						num2 = 463;
						break;
					case 49:
						num = 140;
						num2 = 379;
						break;
					case 48:
						num = 115;
						num2 = 309;
						break;
					case 65:
						num = 197;
						num2 = 301;
						break;
					case 95:
						num = 67;
						num2 = 207;
						break;
					case 66:
						num = 94;
						num2 = 8;
						break;
					case 94:
						num = 161;
						num2 = 284;
						break;
					case 105:
						num = 129;
						num2 = 473;
						break;
					case 57:
						num = 233;
						num2 = 252;
						break;
					case 34:
						num = 0;
						num2 = 216;
						break;
					case 92:
						num = 130;
						num2 = 260;
						break;
					case 30:
						num = 132;
						num2 = 237;
						break;
					case 2:
						num = 138;
						num2 = 424;
						break;
					case 9:
						num = 91;
						num2 = 376;
						break;
					case 5:
						num = 213;
						num2 = 365;
						break;
					case 56:
						num = 90;
						num2 = 397;
						break;
					case 22:
						num = 117;
						num2 = 12;
						break;
					case 53:
						num = 33;
						num2 = 84;
						break;
					case 37:
						num = 35;
						num2 = 344;
						break;
					case 3:
						num = 8;
						num2 = 180;
						break;
					case 50:
						num = 125;
						num2 = 234;
						break;
					case 74:
						num = 5;
						num2 = 139;
						break;
					case 21:
						num = 118;
						num2 = 165;
						break;
					case 38:
						num = 184;
						num2 = 16;
						break;
					case 61:
						num = 84;
						num2 = 277;
						break;
					case 110:
						num = 163;
						num2 = 251;
						break;
					case 19:
						num = 2;
						num2 = 413;
						break;
					case 62:
						num = 170;
						num2 = 66;
						break;
					case 104:
						num = 119;
						num2 = 18;
						break;
					case 90:
						num = 178;
						num2 = 491;
						break;
					case 67:
						num = 109;
						num2 = 27;
						break;
					case 91:
						num = 183;
						num2 = 323;
						break;
					case 28:
						num = 120;
						num2 = 465;
						break;
					case 40:
						num = 49;
						num2 = 441;
						break;
					case 6:
						num = 128;
						num2 = 243;
						break;
					case 44:
						num = 158;
						num2 = 263;
						break;
					case 20:
						num = 51;
						num2 = 196;
						break;
					case 99:
						num = 97;
						num2 = 156;
						break;
					case 76:
						num = 157;
						num2 = 220;
						break;
					case 78:
						num = 124;
						num2 = 80;
						break;
					case 89:
						num = 192;
						num2 = 0;
						break;
					case 100:
						num = 18;
						num2 = 48;
						break;
					case 16:
						num = 179;
						num2 = 75;
						break;
					case 64:
						num = 55;
						num2 = 114;
						break;
					case 108:
						num = 222;
						num2 = 312;
						break;
					case 103:
						num = 159;
						num2 = 269;
						break;
					case 85:
						num = 29;
						num2 = 494;
						break;
					case 26:
						num = 14;
						num2 = 241;
						break;
					case 1:
						num = 79;
						num2 = 343;
						break;
					case 83:
						num = 93;
						num2 = 254;
						break;
					case 4:
						num = 196;
						num2 = 198;
						break;
					case 86:
						num = 153;
						num2 = 46;
						break;
					}
					continue;
				case 363:
					num = 151;
					num2 = 30;
					continue;
				case 346:
					num = 50;
					num2 = 495;
					continue;
				case 214:
					num3 = 29;
					num4 = 58;
					num = 135;
					num2 = 222;
					continue;
				case 439:
					num = 63;
					num2 = 73;
					continue;
				case 9:
				case 459:
					num4 = 83;
					num = 236;
					num2 = 154;
					continue;
				case 316:
					num3 = 18;
					num4 = 33;
					num = 230;
					num2 = 58;
					continue;
				case 506:
					num4 = 24;
					num = 108;
					num2 = 315;
					continue;
				case 223:
					num3 = 42;
					num4 = 65;
					num = 221;
					num2 = 476;
					continue;
				case 230:
					if (num5 != 220)
					{
						num2 = 176;
						continue;
					}
					ExtrusionDirection.Y = double.Parse(value);
					num3 = 9;
					num4 = 29;
					num = 68;
					num2 = 201;
					continue;
				case 23:
				case 417:
					base.ParseGroupCode(groupcode, value);
					num5 = groupcode;
					num3 = 12;
					num4 = 96;
					num = 190;
					num2 = 367;
					continue;
				case 373:
					num3 = 2;
					num4 = 51;
					num = 149;
					num2 = 57;
					continue;
				case 161:
				case 371:
					num = 10;
					num2 = 36;
					continue;
				case 303:
					return;
				case 330:
					if (num5 == 210)
					{
						ExtrusionDirection.X = double.Parse(value);
						num3 = 33;
						num4 = 72;
						num = 73;
						num2 = 140;
					}
					else
					{
						num2 = 509;
					}
					continue;
				case 399:
					num3 = 8;
					num4 = 38;
					num = 27;
					num2 = 155;
					continue;
				case 164:
					num4 = 62;
					num = 9;
					num2 = 273;
					continue;
				case 319:
					num4 = 109;
					num = 234;
					num2 = 471;
					continue;
				case 501:
					num3 = 28;
					num4 = 55;
					num = 133;
					num2 = 485;
					continue;
				case 463:
					num = 107;
					num2 = 384;
					continue;
				case 482:
					num3 = 30;
					num4 = 43;
					num = 217;
					num2 = 186;
					continue;
				case 389:
					num4 = 25;
					num = 210;
					num2 = 239;
					continue;
				case 219:
					num3 = 25;
					num4 = 41;
					num = 200;
					num2 = 351;
					continue;
				case 120:
					if (num5 <= 31)
					{
						num2 = 55;
						continue;
					}
					num3 = 40;
					num4 = 80;
					num = 224;
					num2 = 438;
					continue;
				case 193:
				case 468:
					num4 = 59;
					num = 72;
					num2 = 304;
					continue;
				case 232:
					return;
				case 195:
					num = 48;
					num2 = 486;
					continue;
				case 111:
					switch (num3)
					{
					case 20:
						num4 = 9;
						num = 226;
						num2 = 507;
						break;
					case 35:
						num4 = 49;
						num = 21;
						num2 = 225;
						break;
					case 17:
						num4 = 44;
						num = 113;
						num2 = 493;
						break;
					case 33:
						num4 = 77;
						num = 195;
						num2 = 440;
						break;
					case 1:
						num4 = 4;
						num = 187;
						num2 = 341;
						break;
					case 24:
						num4 = 70;
						num = 165;
						num2 = 208;
						break;
					case 23:
						num4 = 103;
						num = 60;
						num2 = 31;
						break;
					case 12:
						num4 = 52;
						num = 189;
						num2 = 244;
						break;
					case 3:
						num4 = 16;
						num = 239;
						num2 = 286;
						break;
					case 8:
						num4 = 19;
						num = 58;
						num2 = 435;
						break;
					case 21:
						num = 71;
						num2 = 402;
						break;
					case 10:
						num4 = 1;
						num = 45;
						num2 = 342;
						break;
					case 32:
						num4 = 5;
						num = 228;
						num2 = 227;
						break;
					case 9:
						num4 = 82;
						num = 169;
						num2 = 472;
						break;
					case 7:
						num4 = 108;
						num = 240;
						num2 = 106;
						break;
					case 34:
						num4 = 12;
						num = 38;
						num2 = 206;
						break;
					case 0:
						num4 = 100;
						num = 54;
						num2 = 113;
						break;
					case 25:
						num4 = 56;
						num = 28;
						num2 = 245;
						break;
					case 28:
						num4 = 22;
						num = 47;
						num2 = 13;
						break;
					case 37:
						num4 = 60;
						num = 150;
						num2 = 49;
						break;
					case 16:
						num4 = 75;
						num = 30;
						num2 = 127;
						break;
					case 19:
						num4 = 87;
						num = 17;
						num2 = 231;
						break;
					case 13:
						num4 = 79;
						num = 88;
						num2 = 205;
						break;
					case 39:
						num4 = 89;
						num = 235;
						num2 = 60;
						break;
					case 44:
						num4 = 81;
						num = 193;
						num2 = 110;
						break;
					case 15:
						num4 = 39;
						num = 202;
						num2 = 407;
						break;
					case 18:
						num4 = 15;
						num = 185;
						num2 = 174;
						break;
					case 6:
						num4 = 31;
						num = 16;
						num2 = 118;
						break;
					case 43:
						num4 = 66;
						num = 40;
						num2 = 38;
						break;
					case 31:
						num4 = 88;
						num = 212;
						num2 = 300;
						break;
					case 40:
						num4 = 61;
						num = 215;
						num2 = 181;
						break;
					case 26:
						num4 = 106;
						num = 207;
						num2 = 152;
						break;
					case 2:
						num4 = 105;
						num = 69;
						num2 = 77;
						break;
					case 41:
						num4 = 101;
						num = 99;
						num2 = 464;
						break;
					case 5:
						num4 = 37;
						num = 123;
						num2 = 354;
						break;
					case 29:
						num4 = 76;
						num = 81;
						num2 = 1;
						break;
					case 27:
						num4 = 40;
						num = 36;
						num2 = 99;
						break;
					case 30:
						num4 = 90;
						num = 42;
						num2 = 337;
						break;
					case 36:
						num4 = 92;
						num = 152;
						num2 = 64;
						break;
					case 4:
						num4 = 17;
						num = 174;
						num2 = 123;
						break;
					case 22:
						num4 = 35;
						num = 75;
						num2 = 56;
						break;
					default:
						num2 = 387;
						break;
					case 45:
						num4 = 54;
						num = 43;
						num2 = 34;
						break;
					case 11:
						num4 = 34;
						num2 = 22;
						break;
					case 14:
						num4 = 104;
						num = 3;
						num2 = 166;
						break;
					case 42:
						num4 = 86;
						num = 176;
						num2 = 434;
						break;
					case 38:
						num4 = 11;
						num = 238;
						num2 = 54;
						break;
					}
					continue;
				case 443:
					num4 = 102;
					num = 220;
					num2 = 275;
					continue;
				case 61:
					num4 = 47;
					num = 229;
					num2 = 405;
					continue;
				case 212:
					num4 = 50;
					num = 171;
					num2 = 317;
					continue;
				case 359:
					if (num5 == 20)
					{
						InsertionPoint.Y = double.Parse(value);
						num3 = 15;
						num4 = 53;
						num = 182;
						num2 = 50;
					}
					else
					{
						num2 = 346;
					}
					continue;
				case 461:
					if (num5 == 230)
					{
						ExtrusionDirection.Z = double.Parse(value);
						num3 = 35;
						num4 = 14;
						num = 143;
						num2 = 288;
					}
					else
					{
						num2 = 47;
					}
					continue;
				case 475:
					num3 = 31;
					num4 = 23;
					num = 83;
					num2 = 189;
					continue;
				case 192:
					return;
				case 292:
					num3 = 23;
					num4 = 2;
					num = 206;
					num2 = 281;
					continue;
				case 0:
				case 1:
				case 2:
				case 3:
				case 6:
				case 8:
				case 10:
				case 12:
				case 13:
				case 15:
				case 16:
				case 18:
				case 24:
				case 25:
				case 26:
				case 27:
				case 29:
				case 30:
				case 31:
				case 34:
				case 35:
				case 36:
				case 37:
				case 38:
				case 46:
				case 48:
				case 49:
				case 50:
				case 51:
				case 52:
				case 54:
				case 56:
				case 57:
				case 58:
				case 60:
				case 64:
				case 66:
				case 67:
				case 71:
				case 73:
				case 74:
				case 75:
				case 77:
				case 80:
				case 82:
				case 84:
				case 86:
				case 88:
				case 93:
				case 94:
				case 95:
				case 96:
				case 99:
				case 102:
				case 104:
				case 106:
				case 108:
				case 110:
				case 112:
				case 113:
				case 114:
				case 115:
				case 118:
				case 122:
				case 123:
				case 127:
				case 130:
				case 131:
				case 133:
				case 134:
				case 139:
				case 140:
				case 144:
				case 145:
				case 146:
				case 147:
				case 148:
				case 151:
				case 152:
				case 154:
				case 155:
				case 156:
				case 157:
				case 165:
				case 166:
				case 170:
				case 174:
				case 177:
				case 178:
				case 179:
				case 180:
				case 181:
				case 183:
				case 186:
				case 188:
				case 189:
				case 196:
				case 198:
				case 201:
				case 204:
				case 205:
				case 206:
				case 207:
				case 208:
				case 210:
				case 216:
				case 220:
				case 222:
				case 225:
				case 227:
				case 229:
				case 231:
				case 233:
				case 234:
				case 236:
				case 237:
				case 238:
				case 239:
				case 241:
				case 243:
				case 244:
				case 245:
				case 246:
				case 247:
				case 249:
				case 251:
				case 252:
				case 254:
				case 256:
				case 257:
				case 259:
				case 260:
				case 261:
				case 263:
				case 268:
				case 269:
				case 270:
				case 271:
				case 273:
				case 275:
				case 277:
				case 281:
				case 284:
				case 285:
				case 286:
				case 288:
				case 294:
				case 300:
				case 301:
				case 304:
				case 306:
				case 307:
				case 309:
				case 310:
				case 312:
				case 315:
				case 317:
				case 321:
				case 322:
				case 323:
				case 324:
				case 325:
				case 331:
				case 337:
				case 341:
				case 342:
				case 343:
				case 344:
				case 345:
				case 348:
				case 351:
				case 352:
				case 353:
				case 354:
				case 355:
				case 356:
				case 362:
				case 365:
				case 367:
				case 368:
				case 372:
				case 376:
				case 379:
				case 381:
				case 384:
				case 385:
				case 386:
				case 390:
				case 392:
				case 394:
				case 397:
				case 402:
				case 403:
				case 405:
				case 407:
				case 410:
				case 413:
				case 414:
				case 419:
				case 421:
				case 424:
				case 425:
				case 426:
				case 428:
				case 429:
				case 432:
				case 434:
				case 435:
				case 438:
				case 440:
				case 441:
				case 444:
				case 449:
				case 451:
				case 452:
				case 464:
				case 465:
				case 467:
				case 469:
				case 470:
				case 471:
				case 472:
				case 473:
				case 476:
				case 477:
				case 478:
				case 479:
				case 480:
				case 481:
				case 485:
				case 486:
				case 487:
				case 488:
				case 489:
				case 491:
				case 492:
				case 493:
				case 494:
				case 495:
				case 500:
				case 503:
				case 504:
				case 507:
					num2 = 448;
					continue;
				case 448:
					switch (num)
					{
					case 29:
						num2 = 224;
						break;
					case 106:
						num2 = 100;
						break;
					case 121:
						num2 = 212;
						break;
					case 171:
						num2 = 44;
						break;
					case 90:
						num2 = 265;
						break;
					case 212:
						num2 = 338;
						break;
					case 123:
						num2 = 143;
						break;
					case 5:
						num2 = 427;
						break;
					case 208:
						num2 = 101;
						break;
					case 15:
						num2 = 136;
						break;
					case 103:
						num2 = 135;
						break;
					case 10:
						num2 = 23;
						break;
					case 68:
						num2 = 218;
						break;
					case 137:
						num2 = 264;
						break;
					case 225:
						num2 = 366;
						break;
					case 108:
						num2 = 79;
						break;
					case 198:
						num2 = 68;
						break;
					case 229:
						num2 = 172;
						break;
					case 124:
						num2 = 416;
						break;
					case 57:
						num2 = 248;
						break;
					case 147:
						num2 = 398;
						break;
					case 180:
						num2 = 187;
						break;
					case 116:
						num2 = 289;
						break;
					case 201:
						num2 = 347;
						break;
					case 205:
						num2 = 117;
						break;
					case 16:
						num2 = 137;
						break;
					case 92:
						num2 = 69;
						break;
					case 70:
						num2 = 430;
						break;
					case 61:
						num2 = 298;
						break;
					case 71:
						num2 = 283;
						break;
					case 190:
						num2 = 182;
						break;
					case 120:
						num2 = 279;
						break;
					case 45:
						num2 = 150;
						break;
					case 202:
						num2 = 235;
						break;
					case 164:
						num2 = 17;
						break;
					case 37:
						num2 = 199;
						break;
					case 60:
						num2 = 293;
						break;
					case 174:
						num2 = 20;
						break;
					case 3:
						num2 = 340;
						break;
					case 130:
						num2 = 497;
						break;
					case 125:
						num2 = 81;
						break;
					case 176:
						num2 = 455;
						break;
					case 140:
						num2 = 406;
						break;
					case 227:
						num2 = 357;
						break;
					case 4:
						num2 = 98;
						break;
					case 136:
						num2 = 482;
						break;
					case 33:
						num2 = 496;
						break;
					case 221:
						num2 = 369;
						break;
					case 151:
						num2 = 175;
						break;
					case 219:
						num2 = 33;
						break;
					case 87:
						num2 = 400;
						break;
					case 23:
						num2 = 443;
						break;
					case 131:
						num2 = 383;
						break;
					case 240:
						num2 = 42;
						break;
					case 77:
						num2 = 167;
						break;
					case 30:
						num2 = 408;
						break;
					case 220:
						num2 = 141;
						break;
					case 153:
						num2 = 62;
						break;
					case 119:
						num2 = 219;
						break;
					case 215:
						num2 = 255;
						break;
					case 214:
						num2 = 211;
						break;
					case 14:
						num2 = 311;
						break;
					case 67:
						num2 = 308;
						break;
					case 32:
						num2 = 43;
						break;
					case 91:
						num2 = 258;
						break;
					case 133:
						num2 = 228;
						break;
					case 222:
						num2 = 253;
						break;
					case 170:
						num2 = 350;
						break;
					case 6:
						num2 = 328;
						break;
					case 54:
						num2 = 53;
						break;
					case 9:
						num2 = 72;
						break;
					case 72:
						num2 = 499;
						break;
					case 51:
						num2 = 90;
						break;
					case 82:
						num2 = 361;
						break;
					case 100:
						num2 = 262;
						break;
					case 98:
						num2 = 65;
						break;
					case 139:
						num2 = 153;
						break;
					case 8:
						num2 = 505;
						break;
					case 182:
						num2 = 382;
						break;
					case 49:
						num2 = 97;
						break;
					case 168:
						num2 = 128;
						break;
					case 194:
						if (true)
						{
						}
						num2 = 447;
						break;
					case 211:
						num2 = 319;
						break;
					case 200:
						num2 = 200;
						break;
					case 28:
						num2 = 339;
						break;
					case 89:
						num2 = 223;
						break;
					case 2:
						num2 = 292;
						break;
					case 238:
						num2 = 267;
						break;
					case 36:
						num2 = 349;
						break;
					case 175:
						num2 = 89;
						break;
					case 143:
						num2 = 291;
						break;
					case 52:
						num2 = 61;
						break;
					case 46:
						num2 = 388;
						break;
					case 197:
						num2 = 28;
						break;
					case 160:
						num2 = 287;
						break;
					case 134:
						num2 = 121;
						break;
					case 93:
						num2 = 508;
						break;
					case 76:
						num2 = 326;
						break;
					case 146:
						num2 = 302;
						break;
					case 223:
						num2 = 490;
						break;
					case 155:
						num2 = 374;
						break;
					case 145:
						num2 = 214;
						break;
					case 99:
						num2 = 297;
						break;
					case 104:
						num2 = 314;
						break;
					case 144:
						num2 = 159;
						break;
					case 191:
						num2 = 11;
						break;
					case 75:
						num2 = 132;
						break;
					case 152:
						num2 = 221;
						break;
					case 97:
						num2 = 364;
						break;
					case 181:
						num2 = 280;
						break;
					case 39:
						num2 = 296;
						break;
					case 105:
						num2 = 510;
						break;
					case 73:
						num2 = 78;
						break;
					case 163:
						num2 = 87;
						break;
					case 86:
						num2 = 329;
						break;
					case 242:
						num2 = 316;
						break;
					case 188:
						num2 = 119;
						break;
					case 55:
						num2 = 103;
						break;
					case 185:
						num2 = 334;
						break;
					case 178:
						num2 = 411;
						break;
					case 56:
						num2 = 336;
						break;
					case 173:
						num2 = 194;
						break;
					case 217:
						num2 = 169;
						break;
					case 118:
						num2 = 197;
						break;
					case 224:
						num2 = 171;
						break;
					case 216:
						num2 = 7;
						break;
					case 154:
						num2 = 83;
						break;
					case 112:
						num2 = 474;
						break;
					case 26:
						num2 = 226;
						break;
					case 74:
						num2 = 185;
						break;
					case 18:
						num2 = 437;
						break;
					case 88:
						num2 = 454;
						break;
					case 80:
						num2 = 161;
						break;
					case 44:
						num2 = 423;
						break;
					case 233:
						num2 = 391;
						break;
					case 58:
						num2 = 142;
						break;
					case 24:
						num2 = 213;
						break;
					case 159:
						num2 = 299;
						break;
					case 25:
						num2 = 506;
						break;
					case 126:
						num2 = 168;
						break;
					case 40:
						num2 = 32;
						break;
					case 161:
						num2 = 40;
						break;
					case 83:
						num2 = 409;
						break;
					case 196:
						num2 = 215;
						break;
					case 192:
						num2 = 92;
						break;
					case 81:
						num2 = 375;
						break;
					case 20:
						num2 = 190;
						break;
					case 127:
						num2 = 14;
						break;
					case 142:
						num2 = 39;
						break;
					case 50:
						num2 = 21;
						break;
					case 128:
						num2 = 19;
						break;
					case 138:
						num2 = 163;
						break;
					case 232:
						num2 = 63;
						break;
					case 42:
						num2 = 320;
						break;
					case 115:
						num2 = 445;
						break;
					case 65:
						num2 = 418;
						break;
					case 31:
						num2 = 333;
						break;
					case 203:
						num2 = 91;
						break;
					case 206:
						num2 = 70;
						break;
					case 94:
						num2 = 230;
						break;
					case 110:
						num2 = 436;
						break;
					case 113:
						num2 = 380;
						break;
					case 111:
						num2 = 373;
						break;
					case 11:
						num2 = 274;
						break;
					case 156:
						num2 = 475;
						break;
					case 237:
						num2 = 125;
						break;
					case 236:
						num2 = 116;
						break;
					case 166:
						num2 = 396;
						break;
					case 101:
						num2 = 162;
						break;
					case 19:
						num2 = 395;
						break;
					case 157:
						num2 = 282;
						break;
					case 27:
						num2 = 4;
						break;
					case 47:
						num2 = 129;
						break;
					case 122:
						num2 = 105;
						break;
					case 0:
						num2 = 303;
						break;
					case 239:
						num2 = 460;
						break;
					case 189:
						num2 = 295;
						break;
					case 84:
						num2 = 330;
						break;
					case 129:
						num2 = 442;
						break;
					case 1:
						num2 = 203;
						break;
					case 109:
						num2 = 107;
						break;
					case 135:
						num2 = 149;
						break;
					case 186:
						num2 = 457;
						break;
					case 17:
						num2 = 290;
						break;
					case 96:
						num2 = 401;
						break;
					case 195:
						num2 = 422;
						break;
					case 85:
						num2 = 5;
						break;
					case 209:
						num2 = 378;
						break;
					case 102:
						num2 = 126;
						break;
					case 34:
						num2 = 240;
						break;
					case 78:
						num2 = 501;
						break;
					case 213:
						num2 = 120;
						break;
					case 21:
						num2 = 138;
						break;
					case 177:
						num2 = 389;
						break;
					case 187:
						num2 = 59;
						break;
					case 41:
						num2 = 202;
						break;
					case 210:
						num2 = 431;
						break;
					case 59:
						num2 = 158;
						break;
					case 7:
						num2 = 232;
						break;
					case 132:
						num2 = 305;
						break;
					case 231:
						num2 = 164;
						break;
					case 193:
						num2 = 266;
						break;
					case 162:
						num2 = 453;
						break;
					case 218:
						num2 = 466;
						break;
					case 204:
						num2 = 404;
						break;
					case 169:
						num2 = 420;
						break;
					case 148:
						num2 = 111;
						break;
					case 141:
						num2 = 417;
						break;
					case 207:
						num2 = 313;
						break;
					case 228:
						num2 = 318;
						break;
					case 35:
						num2 = 359;
						break;
					case 117:
						num2 = 370;
						break;
					case 64:
						num2 = 173;
						break;
					case 165:
						num2 = 76;
						break;
					case 199:
						num2 = 9;
						break;
					case 183:
						num2 = 502;
						break;
					case 158:
						num2 = 461;
						break;
					case 12:
						num2 = 250;
						break;
					case 63:
						num2 = 332;
						break;
					case 234:
						num2 = 335;
						break;
					case 167:
						num2 = 276;
						break;
					case 13:
						num2 = 209;
						break;
					case 66:
						num2 = 483;
						break;
					case 62:
						num2 = 184;
						break;
					case 69:
						num2 = 377;
						break;
					case 179:
						num2 = 192;
						break;
					case 53:
						num2 = 399;
						break;
					case 22:
						num2 = 358;
						break;
					case 235:
						num2 = 433;
						break;
					case 48:
						num2 = 459;
						break;
					default:
						num2 = 468;
						break;
					case 38:
						num2 = 124;
						break;
					case 150:
						num2 = 278;
						break;
					case 43:
						num2 = 393;
						break;
					case 114:
						num2 = 41;
						break;
					case 95:
						num2 = 458;
						break;
					case 226:
						num2 = 327;
						break;
					case 149:
						num2 = 85;
						break;
					case 184:
						num2 = 272;
						break;
					case 79:
						num2 = 109;
						break;
					case 172:
						num2 = 446;
						break;
					case 107:
						num2 = 371;
						break;
					case 230:
						num2 = 217;
						break;
					case 241:
						num2 = 415;
						break;
					}
					continue;
				case 347:
					num3 = 14;
					num4 = 42;
					num = 61;
					num2 = 426;
					continue;
				case 498:
					num = 231;
					num2 = 145;
					continue;
				case 109:
					if (num5 == 3)
					{
						DimensionStyle = value;
						num3 = 11;
						num4 = 69;
						num = 223;
						num2 = 410;
					}
					else
					{
						num2 = 456;
					}
					continue;
				case 484:
					num = 20;
					num2 = 481;
					continue;
				case 415:
					return;
				case 187:
					num3 = 3;
					num4 = 7;
					num = 218;
					num2 = 26;
					continue;
				}
				break;
			}
		}
	}
}
