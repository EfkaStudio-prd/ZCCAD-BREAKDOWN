using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace DXFLib;

[_173A("LINE")]
public class DXFLine : DXFEntity
{
	private DXFPoint ᜀ = new DXFPoint();

	private DXFPoint ᜁ = new DXFPoint();

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜂ;

	private DXFPoint ᜃ = new DXFPoint();

	public DXFPoint Start => ᜀ;

	public DXFPoint End => ᜁ;

	public double Thickness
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
		int num4 = default;
		int num3 = default;
		int num5 = default;
		while (true)
		{
			int num = 0;
			int num2 = 363;
			while (true)
			{
				switch (num2)
				{
				case 363:
					switch (num)
					{
					default:
						num2 = 361;
						continue;
					case 0:
						break;
					}
					goto case 361;
				case 1:
				case 2:
				case 11:
				case 14:
				case 23:
				case 25:
				case 31:
				case 35:
				case 50:
				case 54:
				case 55:
				case 59:
				case 68:
				case 69:
				case 72:
				case 81:
				case 82:
				case 85:
				case 94:
				case 95:
				case 101:
				case 106:
				case 111:
				case 116:
				case 121:
				case 126:
				case 129:
				case 131:
				case 134:
				case 138:
				case 139:
				case 141:
				case 142:
				case 149:
				case 151:
				case 153:
				case 159:
				case 162:
				case 163:
				case 164:
				case 171:
				case 172:
				case 175:
				case 178:
				case 181:
				case 185:
				case 194:
				case 195:
				case 205:
				case 206:
				case 218:
				case 221:
				case 222:
				case 223:
				case 226:
				case 228:
				case 229:
				case 244:
				case 251:
				case 253:
				case 257:
				case 261:
				case 262:
				case 272:
				case 282:
				case 292:
				case 293:
				case 295:
				case 300:
				case 306:
				case 312:
				case 313:
				case 320:
				case 322:
				case 328:
				case 332:
				case 334:
				case 343:
				case 344:
				case 347:
				case 348:
				case 357:
				case 368:
				case 391:
				case 401:
				case 413:
				case 417:
				case 428:
				case 433:
				case 442:
				case 444:
				case 446:
				case 449:
				case 451:
				case 453:
				case 457:
				case 469:
				case 472:
				case 473:
				case 475:
				case 478:
				case 481:
				case 484:
				case 486:
				case 488:
				case 490:
				case 497:
				case 498:
				case 503:
				case 508:
				case 509:
					num = 108;
					num2 = 122;
					continue;
				case 302:
					num4 = 31;
					num = 56;
					num2 = 119;
					continue;
				case 236:
					num = 216;
					num2 = 219;
					continue;
				case 280:
					num3 = 16;
					num4 = 110;
					num = 140;
					num2 = 71;
					continue;
				case 67:
					num3 = 41;
					num4 = 77;
					num = 223;
					num2 = 90;
					continue;
				case 392:
					return;
				case 317:
					num3 = 38;
					num4 = 28;
					num = 86;
					num2 = 315;
					continue;
				case 372:
					if (num5 != 20)
					{
						num2 = 510;
						continue;
					}
					Start.Y = double.Parse(value);
					num3 = 4;
					num4 = 14;
					num = 208;
					num2 = 16;
					continue;
				case 496:
					num = 235;
					num2 = 386;
					continue;
				case 4:
				case 10:
				case 26:
				case 38:
				case 42:
				case 52:
				case 53:
				case 56:
				case 57:
				case 84:
				case 87:
				case 97:
				case 98:
				case 104:
				case 107:
				case 109:
				case 115:
				case 124:
				case 140:
				case 161:
				case 167:
				case 210:
				case 220:
				case 237:
				case 260:
				case 269:
				case 284:
				case 326:
				case 330:
				case 340:
				case 362:
				case 369:
				case 370:
				case 371:
				case 374:
				case 376:
				case 388:
				case 406:
				case 409:
				case 420:
				case 430:
				case 441:
				case 448:
				case 455:
				case 483:
				case 505:
					num4 = 85;
					num = 47;
					num2 = 125;
					continue;
				case 399:
					num4 = 50;
					num = 2;
					num2 = 256;
					continue;
				case 267:
					if (true)
					{
						num2 = 341;
						continue;
					}
					goto case 33;
				case 336:
					num4 = 88;
					num = 59;
					num2 = 103;
					continue;
				case 297:
					return;
				case 24:
					return;
				case 305:
					return;
				case 45:
					if (num5 != 39)
					{
						num2 = 73;
						continue;
					}
					Thickness = double.Parse(value);
					num3 = 26;
					num4 = 105;
					num = 13;
					num2 = 152;
					continue;
				case 13:
					num3 = 23;
					num4 = 80;
					num = 157;
					num2 = 217;
					continue;
				case 211:
				case 501:
					num3 = 28;
					num4 = 3;
					num = 156;
					num2 = 489;
					continue;
				case 48:
					num4 = 22;
					num = 238;
					num2 = 147;
					continue;
				case 352:
					num3 = 11;
					num4 = 71;
					num = 201;
					num2 = 318;
					continue;
				case 412:
					if (false)
					{
						goto case 246;
					}
					goto case 202;
				case 419:
					num3 = 17;
					num4 = 66;
					num = 176;
					num2 = 78;
					continue;
				case 290:
					num3 = 24;
					num4 = 98;
					num = 8;
					num2 = 307;
					continue;
				case 8:
					return;
				case 144:
					num3 = 35;
					num4 = 81;
					num = 52;
					num2 = 231;
					continue;
				case 325:
					num4 = 69;
					num = 145;
					num2 = 345;
					continue;
				case 400:
					num = 76;
					num2 = 440;
					continue;
				case 361:
					num2 = 188;
					continue;
				case 113:
					if (num5 != 31)
					{
						num2 = 482;
						continue;
					}
					End.Z = double.Parse(value);
					num3 = 7;
					num4 = 21;
					num = 109;
					num2 = 47;
					continue;
				case 34:
					num3 = 29;
					num4 = 109;
					num = 102;
					num2 = 105;
					continue;
				case 507:
					num3 = 9;
					num4 = 106;
					num = 204;
					num2 = 196;
					continue;
				case 291:
					if (num5 == 11)
					{
						End.X = double.Parse(value);
						num3 = 37;
						num4 = 96;
						num = 172;
						num2 = 70;
					}
					else
					{
						num2 = 365;
					}
					continue;
				case 270:
					num4 = 73;
					num = 174;
					num2 = 177;
					continue;
				case 6:
					num3 = 3;
					num4 = 2;
					num = 186;
					num2 = 120;
					continue;
				case 63:
					return;
				case 73:
					num = 92;
					num2 = 465;
					continue;
				case 154:
					num4 = 41;
					num = 80;
					num2 = 75;
					continue;
				case 398:
					num3 = 0;
					num4 = 56;
					num = 61;
					num2 = 93;
					continue;
				case 3:
					num3 = 21;
					num4 = 43;
					num = 32;
					num2 = 145;
					continue;
				case 353:
					num4 = 90;
					num = 162;
					num2 = 426;
					continue;
				case 258:
					return;
				case 197:
					num = 192;
					num2 = 476;
					continue;
				case 479:
					num3 = 14;
					num4 = 12;
					num = 94;
					num2 = 450;
					continue;
				case 77:
					num = 133;
					num2 = 502;
					continue;
				case 504:
					num3 = 27;
					num4 = 63;
					num = 233;
					num2 = 18;
					continue;
				case 387:
					return;
				case 137:
					num = 40;
					num2 = 39;
					continue;
				case 355:
					num = 224;
					num2 = 83;
					continue;
				case 423:
					if (num5 <= 30)
					{
						num2 = 400;
						continue;
					}
					num3 = 45;
					num4 = 5;
					num = 49;
					num2 = 277;
					continue;
				case 435:
					return;
				case 227:
					num = 211;
					num2 = 143;
					continue;
				case 213:
					return;
				case 135:
					num4 = 92;
					num = 115;
					num2 = 438;
					continue;
				case 482:
					num = 23;
					num2 = 187;
					continue;
				case 437:
					num3 = 22;
					num4 = 97;
					num = 4;
					num2 = 198;
					continue;
				case 133:
					num3 = 15;
					num4 = 52;
					num = 148;
					num2 = 191;
					continue;
				case 338:
					if (num5 <= 11)
					{
						num2 = 279;
						continue;
					}
					num3 = 2;
					num4 = 20;
					num = 74;
					num2 = 225;
					continue;
				case 414:
					if (true)
					{
						num2 = 227;
						continue;
					}
					goto case 211;
				case 422:
					if (num5 == 30)
					{
						Start.Z = double.Parse(value);
						num3 = 19;
						num4 = 16;
						num = 107;
						num2 = 380;
					}
					else
					{
						num2 = 7;
					}
					continue;
				case 285:
					num3 = 8;
					num4 = 18;
					num = 120;
					num2 = 130;
					continue;
				case 7:
					num = 215;
					num2 = 201;
					continue;
				case 19:
					num3 = 42;
					num4 = 40;
					num = 182;
					num2 = 378;
					continue;
				case 246:
					num2 = 202;
					continue;
				case 464:
					switch (num4)
					{
					case 79:
						num = 230;
						num2 = 36;
						break;
					case 22:
						num = 7;
						num2 = 287;
						break;
					case 12:
						num = 117;
						num2 = 480;
						break;
					case 96:
						num = 213;
						num2 = 308;
						break;
					case 89:
						num = 242;
						num2 = 351;
						break;
					case 85:
						num = 0;
						num2 = 215;
						break;
					case 55:
						num = 231;
						num2 = 424;
						break;
					case 19:
						num = 97;
						num2 = 395;
						break;
					case 69:
						num = 183;
						num2 = 204;
						break;
					case 92:
						num = 68;
						num2 = 183;
						break;
					case 61:
						num = 19;
						num2 = 411;
						break;
					case 3:
						num = 210;
						num2 = 243;
						break;
					case 88:
						num = 98;
						num2 = 179;
						break;
					case 62:
						num = 170;
						num2 = 402;
						break;
					case 24:
						num = 158;
						num2 = 200;
						break;
					case 95:
						num = 127;
						num2 = 314;
						break;
					case 6:
						num = 81;
						num2 = 367;
						break;
					case 94:
						num = 154;
						num2 = 396;
						break;
					case 90:
						num = 34;
						num2 = 311;
						break;
					case 57:
						num = 125;
						num2 = 157;
						break;
					case 26:
						num = 178;
						num2 = 43;
						break;
					case 16:
						num = 119;
						num2 = 108;
						break;
					case 84:
						num = 16;
						num2 = 274;
						break;
					case 4:
						num = 66;
						num2 = 37;
						break;
					case 31:
						num = 239;
						num2 = 506;
						break;
					case 1:
						num = 188;
						num2 = 377;
						break;
					case 8:
						num = 151;
						num2 = 114;
						break;
					case 78:
						num = 190;
						num2 = 408;
						break;
					case 63:
						num = 199;
						num2 = 356;
						break;
					case 97:
						num = 12;
						num2 = 494;
						break;
					case 54:
						num = 232;
						num2 = 192;
						break;
					case 98:
						num = 113;
						num2 = 76;
						break;
					case 83:
						num = 124;
						num2 = 359;
						break;
					case 48:
						num = 142;
						num2 = 117;
						break;
					case 40:
						num = 197;
						num2 = 27;
						break;
					case 28:
						num = 228;
						num2 = 394;
						break;
					case 75:
						num = 57;
						num2 = 155;
						break;
					case 108:
						num = 3;
						num2 = 323;
						break;
					case 44:
						num = 88;
						num2 = 9;
						break;
					case 80:
						num = 139;
						num2 = 156;
						break;
					case 74:
						num = 10;
						num2 = 329;
						break;
					case 51:
						num = 51;
						num2 = 477;
						break;
					case 10:
						num = 64;
						num2 = 242;
						break;
					case 68:
						num = 27;
						num2 = 397;
						break;
					case 36:
						num = 114;
						num2 = 493;
						break;
					case 37:
						num = 73;
						num2 = 439;
						break;
					case 50:
						num = 79;
						num2 = 150;
						break;
					case 93:
						num = 209;
						num2 = 390;
						break;
					case 9:
						num = 123;
						num2 = 349;
						break;
					case 107:
						num = 77;
						num2 = 80;
						break;
					case 105:
						num = 35;
						num2 = 492;
						break;
					case 77:
						num = 106;
						num2 = 239;
						break;
					case 7:
						num = 241;
						num2 = 165;
						break;
					case 65:
						num = 99;
						num2 = 310;
						break;
					case 53:
						num = 67;
						num2 = 91;
						break;
					case 34:
						num = 48;
						num2 = 456;
						break;
					case 30:
						num = 166;
						num2 = 303;
						break;
					case 25:
						num = 110;
						num2 = 452;
						break;
					case 39:
						num = 160;
						num2 = 189;
						break;
					case 70:
						num = 38;
						num2 = 445;
						break;
					default:
						num2 = 471;
						break;
					case 60:
						num = 227;
						num2 = 74;
						break;
					case 32:
						num = 45;
						num2 = 96;
						break;
					case 64:
						num = 60;
						num2 = 499;
						break;
					case 15:
						num = 184;
						num2 = 233;
						break;
					case 104:
						num = 91;
						num2 = 61;
						break;
					case 41:
						num = 70;
						num2 = 146;
						break;
					case 76:
						num = 85;
						num2 = 288;
						break;
					case 18:
						num = 100;
						num2 = 60;
						break;
					case 29:
						num = 236;
						num2 = 110;
						break;
					case 0:
						num = 111;
						num2 = 208;
						break;
					case 109:
						num = 58;
						num2 = 304;
						break;
					case 17:
						num = 150;
						num2 = 354;
						break;
					case 87:
						num = 193;
						num2 = 235;
						break;
					case 42:
						num = 198;
						num2 = 447;
						break;
					case 47:
						num = 93;
						num2 = 358;
						break;
					case 82:
						num = 5;
						num2 = 364;
						break;
					case 14:
						num = 147;
						num2 = 321;
						break;
					case 38:
						num = 128;
						num2 = 342;
						break;
					case 52:
						num = 144;
						num2 = 12;
						break;
					case 46:
						num = 195;
						num2 = 271;
						break;
					case 5:
						num = 116;
						num2 = 174;
						break;
					case 43:
						num = 219;
						num2 = 89;
						break;
					case 99:
						num = 194;
						num2 = 234;
						break;
					case 101:
						num = 130;
						num2 = 404;
						break;
					case 106:
						num = 143;
						num2 = 212;
						break;
					case 103:
						num = 90;
						num2 = 180;
						break;
					case 33:
						num = 72;
						num2 = 216;
						break;
					case 72:
						num = 75;
						num2 = 467;
						break;
					case 45:
						num = 206;
						num2 = 30;
						break;
					case 56:
						num = 62;
						num2 = 294;
						break;
					case 20:
						num = 185;
						num2 = 337;
						break;
					case 21:
						num = 33;
						num2 = 389;
						break;
					case 49:
						num = 41;
						num2 = 5;
						break;
					case 73:
						num = 30;
						num2 = 118;
						break;
					case 67:
						num = 196;
						num2 = 44;
						break;
					case 2:
						num = 101;
						num2 = 160;
						break;
					case 110:
						num = 205;
						num2 = 193;
						break;
					case 58:
						num = 131;
						num2 = 238;
						break;
					case 81:
						num = 191;
						num2 = 29;
						break;
					case 27:
						num = 165;
						num2 = 360;
						break;
					case 35:
						num = 221;
						num2 = 249;
						break;
					case 86:
						num = 163;
						num2 = 283;
						break;
					case 91:
						num = 36;
						num2 = 319;
						break;
					case 23:
						num = 138;
						num2 = 65;
						break;
					case 11:
						num = 78;
						num2 = 460;
						break;
					case 71:
						num = 126;
						num2 = 184;
						break;
					case 66:
						num = 55;
						num2 = 248;
						break;
					case 13:
						num = 28;
						num2 = 123;
						break;
					case 100:
						num = 65;
						num2 = 230;
						break;
					case 59:
						num = 137;
						num2 = 443;
						break;
					case 102:
						num = 240;
						num2 = 281;
						break;
					}
					continue;
				case 202:
					num = 89;
					num2 = 21;
					continue;
				case 58:
					num = 159;
					num2 = 176;
					continue;
				case 232:
					num3 = 12;
					num4 = 1;
					num = 15;
					num2 = 275;
					continue;
				case 365:
					num = 212;
					num2 = 41;
					continue;
				case 33:
				case 102:
					num4 = 100;
					num = 189;
					num2 = 301;
					continue;
				case 88:
					num3 = 39;
					num4 = 70;
					num = 20;
					num2 = 299;
					continue;
				case 66:
					num4 = 4;
					num = 177;
					num2 = 203;
					continue;
				case 379:
					num3 = 5;
					num4 = 64;
					num = 200;
					num2 = 136;
					continue;
				case 241:
					if (num5 != 220)
					{
						num2 = 137;
						continue;
					}
					ExtrusionDirection.Y = double.Parse(value);
					num3 = 33;
					num4 = 44;
					num = 155;
					num2 = 487;
					continue;
				case 51:
				case 112:
					base.ParseGroupCode(groupcode, value);
					num5 = groupcode;
					num3 = 25;
					num4 = 61;
					num = 187;
					num2 = 375;
					continue;
				case 410:
					num3 = 44;
					num4 = 51;
					num = 217;
					num2 = 421;
					continue;
				case 17:
				case 459:
					num = 164;
					num2 = 263;
					continue;
				case 224:
					return;
				case 335:
					if (num5 == 210)
					{
						ExtrusionDirection.X = double.Parse(value);
						num3 = 43;
						num4 = 78;
						num = 18;
						num2 = 382;
					}
					else
					{
						num2 = 496;
					}
					continue;
				case 182:
					num3 = 1;
					num4 = 99;
					num = 14;
					num2 = 214;
					continue;
				case 470:
					num4 = 33;
					num = 50;
					num2 = 418;
					continue;
				case 250:
					num4 = 26;
					num = 175;
					num2 = 173;
					continue;
				case 32:
					num3 = 20;
					num4 = 89;
					num = 225;
					num2 = 366;
					continue;
				case 471:
					num = 234;
					num2 = 276;
					continue;
				case 384:
					num3 = 13;
					num4 = 94;
					num = 1;
					num2 = 99;
					continue;
				case 339:
					num4 = 79;
					num = 141;
					num2 = 46;
					continue;
				case 264:
					num3 = 34;
					num4 = 74;
					num = 153;
					num2 = 265;
					continue;
				case 132:
					if (num5 <= 39)
					{
						num2 = 236;
						continue;
					}
					num3 = 32;
					num4 = 39;
					num = 135;
					num2 = 350;
					continue;
				case 158:
				case 188:
					num4 = 57;
					num = 207;
					num2 = 385;
					continue;
				case 148:
					return;
				case 341:
					num = 42;
					num2 = 405;
					continue;
				case 254:
					switch (num3)
					{
					case 17:
						num4 = 87;
						num = 44;
						num2 = 209;
						break;
					case 30:
						num4 = 60;
						num = 168;
						num2 = 289;
						break;
					case 23:
						num4 = 67;
						num = 180;
						num2 = 278;
						break;
					case 43:
						num4 = 10;
						num = 29;
						num2 = 62;
						break;
					case 8:
						num4 = 59;
						num = 69;
						num2 = 327;
						break;
					case 10:
						num4 = 54;
						num = 132;
						num2 = 458;
						break;
					case 36:
						num4 = 11;
						num = 22;
						num2 = 331;
						break;
					case 25:
						num4 = 24;
						num = 71;
						num2 = 128;
						break;
					case 40:
						num4 = 86;
						num = 39;
						num2 = 100;
						break;
					case 1:
						num4 = 103;
						num = 43;
						num2 = 170;
						break;
					case 35:
						num = 25;
						num2 = 415;
						break;
					case 22:
						num4 = 13;
						num = 179;
						num2 = 86;
						break;
					case 45:
						num4 = 42;
						num = 87;
						num2 = 474;
						break;
					case 33:
						num4 = 9;
						num = 21;
						num2 = 346;
						break;
					case 7:
						num4 = 23;
						num = 105;
						num2 = 64;
						break;
					case 41:
						num4 = 53;
						num = 146;
						num2 = 324;
						break;
					case 19:
						num4 = 35;
						num = 37;
						num2 = 259;
						break;
					case 34:
						num4 = 47;
						num = 121;
						num2 = 416;
						break;
					case 20:
						num4 = 82;
						num = 26;
						num2 = 407;
						break;
					case 15:
						num4 = 84;
						num = 171;
						num2 = 463;
						break;
					case 29:
						num4 = 108;
						num = 82;
						num2 = 466;
						break;
					case 11:
						num4 = 8;
						num = 173;
						num2 = 462;
						break;
					case 9:
						num4 = 95;
						num = 203;
						num2 = 383;
						break;
					case 3:
						num4 = 27;
						num = 96;
						num2 = 286;
						break;
					case 0:
						num4 = 37;
						num = 46;
						num2 = 468;
						break;
					case 4:
						num4 = 34;
						num = 17;
						num2 = 298;
						break;
					case 39:
						num4 = 93;
						num = 24;
						num2 = 431;
						break;
					case 38:
						num4 = 25;
						num = 181;
						num2 = 79;
						break;
					case 21:
						num4 = 104;
						num = 169;
						num2 = 461;
						break;
					case 31:
						num4 = 30;
						num = 118;
						num2 = 425;
						break;
					case 32:
						num4 = 101;
						num = 202;
						num2 = 333;
						break;
					case 16:
						num4 = 75;
						num = 149;
						num2 = 40;
						break;
					case 44:
						num4 = 76;
						num = 237;
						num2 = 436;
						break;
					case 37:
						num4 = 65;
						num = 112;
						num2 = 207;
						break;
					case 28:
						num4 = 38;
						num = 122;
						num2 = 190;
						break;
					case 12:
						num4 = 58;
						num = 161;
						num2 = 454;
						break;
					case 14:
						num4 = 49;
						num = 167;
						num2 = 247;
						break;
					case 13:
						num4 = 45;
						num = 11;
						num2 = 92;
						break;
					case 6:
						num4 = 0;
						num = 222;
						num2 = 199;
						break;
					case 2:
						num4 = 19;
						num = 31;
						num2 = 381;
						break;
					case 42:
						num4 = 62;
						num = 63;
						num2 = 166;
						break;
					default:
						num2 = 355;
						break;
					case 27:
						num4 = 36;
						num = 229;
						num2 = 15;
						break;
					case 26:
						num4 = 29;
						num2 = 246;
						break;
					case 18:
						num4 = 72;
						num = 53;
						num2 = 0;
						break;
					case 5:
						num4 = 102;
						num = 9;
						num2 = 127;
						break;
					case 24:
						num4 = 68;
						num = 218;
						num2 = 500;
						break;
					}
					continue;
				case 432:
					num4 = 48;
					num = 129;
					num2 = 485;
					continue;
				case 245:
					num4 = 83;
					num = 134;
					num2 = 296;
					continue;
				case 429:
					num4 = 46;
					num = 220;
					num2 = 49;
					continue;
				case 28:
					if (num5 == 21)
					{
						End.Y = double.Parse(value);
						num3 = 6;
						num4 = 15;
						num = 104;
						num2 = 273;
					}
					else
					{
						num2 = 58;
					}
					continue;
				case 403:
					if (num5 == 230)
					{
						ExtrusionDirection.Z = double.Parse(value);
						num3 = 30;
						num4 = 7;
						num = 226;
						num2 = 266;
					}
					else
					{
						num2 = 77;
					}
					continue;
				case 20:
					num3 = 31;
					num4 = 107;
					num = 103;
					num2 = 252;
					continue;
				case 186:
					return;
				case 427:
					num3 = 36;
					num4 = 17;
					num = 95;
					num2 = 240;
					continue;
				case 0:
				case 5:
				case 9:
				case 12:
				case 15:
				case 16:
				case 18:
				case 21:
				case 27:
				case 29:
				case 30:
				case 36:
				case 37:
				case 39:
				case 40:
				case 41:
				case 43:
				case 44:
				case 46:
				case 47:
				case 49:
				case 60:
				case 61:
				case 62:
				case 64:
				case 65:
				case 70:
				case 71:
				case 74:
				case 75:
				case 76:
				case 78:
				case 79:
				case 80:
				case 83:
				case 86:
				case 89:
				case 90:
				case 91:
				case 92:
				case 93:
				case 96:
				case 99:
				case 100:
				case 103:
				case 105:
				case 108:
				case 110:
				case 114:
				case 117:
				case 118:
				case 119:
				case 120:
				case 122:
				case 123:
				case 125:
				case 127:
				case 128:
				case 130:
				case 136:
				case 143:
				case 145:
				case 146:
				case 147:
				case 150:
				case 152:
				case 155:
				case 156:
				case 157:
				case 160:
				case 165:
				case 166:
				case 168:
				case 170:
				case 173:
				case 174:
				case 176:
				case 177:
				case 179:
				case 180:
				case 183:
				case 184:
				case 187:
				case 189:
				case 190:
				case 191:
				case 192:
				case 193:
				case 196:
				case 198:
				case 199:
				case 200:
				case 201:
				case 203:
				case 204:
				case 207:
				case 208:
				case 209:
				case 212:
				case 214:
				case 215:
				case 216:
				case 217:
				case 219:
				case 225:
				case 230:
				case 231:
				case 233:
				case 234:
				case 235:
				case 238:
				case 239:
				case 240:
				case 242:
				case 243:
				case 247:
				case 248:
				case 249:
				case 252:
				case 256:
				case 259:
				case 263:
				case 265:
				case 266:
				case 271:
				case 273:
				case 274:
				case 275:
				case 276:
				case 277:
				case 278:
				case 281:
				case 283:
				case 286:
				case 287:
				case 288:
				case 289:
				case 294:
				case 296:
				case 298:
				case 299:
				case 301:
				case 303:
				case 304:
				case 307:
				case 308:
				case 309:
				case 310:
				case 311:
				case 314:
				case 315:
				case 316:
				case 318:
				case 319:
				case 321:
				case 323:
				case 324:
				case 327:
				case 329:
				case 331:
				case 333:
				case 337:
				case 342:
				case 345:
				case 346:
				case 349:
				case 350:
				case 351:
				case 354:
				case 356:
				case 358:
				case 359:
				case 360:
				case 364:
				case 366:
				case 367:
				case 373:
				case 375:
				case 377:
				case 378:
				case 380:
				case 381:
				case 382:
				case 383:
				case 385:
				case 386:
				case 389:
				case 390:
				case 394:
				case 395:
				case 396:
				case 397:
				case 402:
				case 404:
				case 405:
				case 407:
				case 408:
				case 411:
				case 415:
				case 416:
				case 418:
				case 421:
				case 424:
				case 425:
				case 426:
				case 431:
				case 434:
				case 436:
				case 438:
				case 439:
				case 440:
				case 443:
				case 445:
				case 447:
				case 450:
				case 452:
				case 454:
				case 456:
				case 458:
				case 460:
				case 461:
				case 462:
				case 463:
				case 465:
				case 466:
				case 467:
				case 468:
				case 474:
				case 476:
				case 477:
				case 480:
				case 485:
				case 487:
				case 489:
				case 491:
				case 492:
				case 493:
				case 494:
				case 495:
				case 499:
				case 500:
				case 502:
				case 506:
					num2 = 169;
					continue;
				case 169:
					switch (num)
					{
					case 126:
						num2 = 455;
						break;
					case 56:
						num2 = 228;
						break;
					case 211:
						num2 = 429;
						break;
					case 220:
						num2 = 106;
						break;
					case 93:
						num2 = 392;
						break;
					case 118:
						num2 = 111;
						break;
					case 122:
						num2 = 306;
						break;
					case 116:
						num2 = 340;
						break;
					case 67:
						num2 = 290;
						break;
					case 97:
						num2 = 372;
						break;
					case 154:
						num2 = 109;
						break;
					case 164:
						num2 = 112;
						break;
					case 155:
						num2 = 14;
						break;
					case 215:
						num2 = 353;
						break;
					case 76:
						num2 = 336;
						break;
					case 177:
						num2 = 206;
						break;
					case 242:
						num2 = 115;
						break;
					case 134:
						num2 = 449;
						break;
					case 191:
						num2 = 97;
						break;
					case 213:
						num2 = 420;
						break;
					case 214:
						num2 = 163;
						break;
					case 73:
						num2 = 22;
						break;
					case 231:
						num2 = 107;
						break;
					case 142:
						num2 = 268;
						break;
					case 104:
						num2 = 295;
						break;
					case 181:
						num2 = 257;
						break;
					case 98:
						num2 = 419;
						break;
					case 120:
						num2 = 320;
						break;
					case 84:
						num2 = 69;
						break;
					case 25:
						num2 = 267;
						break;
					case 187:
						num2 = 328;
						break;
					case 33:
						num2 = 140;
						break;
					case 179:
						num2 = 490;
						break;
					case 17:
						num2 = 509;
						break;
					case 52:
						num2 = 85;
						break;
					case 113:
						num2 = 284;
						break;
					case 22:
						num2 = 497;
						break;
					case 31:
						num2 = 413;
						break;
					case 53:
						num2 = 218;
						break;
					case 111:
						num2 = 297;
						break;
					case 195:
						num2 = 501;
						break;
					case 9:
						num2 = 481;
						break;
					case 227:
						num2 = 24;
						break;
					case 83:
						num2 = 185;
						break;
					case 123:
						num2 = 305;
						break;
					case 127:
						num2 = 384;
						break;
					case 147:
						num2 = 87;
						break;
					case 200:
						num2 = 116;
						break;
					case 89:
						num2 = 153;
						break;
					case 151:
						num2 = 45;
						break;
					case 182:
						num2 = 101;
						break;
					case 133:
						num2 = 432;
						break;
					case 186:
						num2 = 292;
						break;
					case 105:
						num2 = 129;
						break;
					case 241:
						num2 = 505;
						break;
					case 82:
						num2 = 222;
						break;
					case 129:
						num2 = 1;
						break;
					case 240:
						num2 = 144;
						break;
					case 75:
						num2 = 264;
						break;
					case 202:
						num2 = 312;
						break;
					case 223:
						num2 = 2;
						break;
					case 55:
						num2 = 326;
						break;
					case 184:
						num2 = 38;
						break;
					case 109:
						num2 = 348;
						break;
					case 193:
						num2 = 280;
						break;
					case 225:
						num2 = 205;
						break;
					case 138:
						num2 = 8;
						break;
					case 72:
						num2 = 317;
						break;
					case 32:
						num2 = 262;
						break;
					case 37:
						num2 = 172;
						break;
					case 50:
						num2 = 82;
						break;
					case 207:
						num2 = 151;
						break;
					case 101:
						num2 = 57;
						break;
					case 209:
						num2 = 437;
						break;
					case 38:
						num2 = 42;
						break;
					case 140:
						num2 = 484;
						break;
					case 117:
						num2 = 124;
						break;
					case 144:
						num2 = 237;
						break;
					case 208:
						num2 = 50;
						break;
					case 41:
						num2 = 133;
						break;
					case 27:
						num2 = 113;
						break;
					case 2:
						if (true)
						{
						}
						num2 = 486;
						break;
					case 192:
						num2 = 250;
						break;
					case 153:
						num2 = 253;
						break;
					case 121:
						num2 = 433;
						break;
					case 68:
						num2 = 379;
						break;
					case 90:
						num2 = 427;
						break;
					case 218:
						num2 = 134;
						break;
					case 167:
						num2 = 59;
						break;
					case 119:
						num2 = 4;
						break;
					case 226:
						num2 = 473;
						break;
					case 23:
						num2 = 245;
						break;
					case 114:
						num2 = 291;
						break;
					case 60:
						num2 = 53;
						break;
					case 110:
						num2 = 285;
						break;
					case 233:
						num2 = 149;
						break;
					case 65:
						num2 = 63;
						break;
					case 19:
						num2 = 210;
						break;
					case 86:
						num2 = 357;
						break;
					case 13:
						num2 = 175;
						break;
					case 74:
						num2 = 81;
						break;
					case 178:
						num2 = 232;
						break;
					case 112:
						num2 = 261;
						break;
					case 81:
						num2 = 104;
						break;
					case 190:
						num2 = 269;
						break;
					case 148:
						num2 = 478;
						break;
					case 63:
						num2 = 68;
						break;
					case 222:
						num2 = 368;
						break;
					case 205:
						num2 = 167;
						break;
					case 197:
						num2 = 371;
						break;
					case 99:
						num2 = 258;
						break;
					case 47:
						num2 = 181;
						break;
					case 18:
						num2 = 442;
						break;
					case 143:
						num2 = 388;
						break;
					case 199:
						num2 = 84;
						break;
					case 7:
						num2 = 88;
						break;
					case 48:
						num2 = 387;
						break;
					case 36:
						num2 = 211;
						break;
					case 24:
						num2 = 138;
						break;
					case 206:
						num2 = 3;
						break;
					case 183:
						num2 = 507;
						break;
					case 176:
						num2 = 469;
						break;
					case 1:
						num2 = 162;
						break;
					case 219:
						num2 = 161;
						break;
					case 135:
						num2 = 472;
						break;
					case 228:
						num2 = 406;
						break;
					case 210:
						num2 = 362;
						break;
					case 158:
						num2 = 423;
						break;
					case 156:
						num2 = 121;
						break;
					case 107:
						num2 = 282;
						break;
					case 221:
						num2 = 435;
						break;
					case 203:
						num2 = 164;
						break;
					case 125:
						num2 = 459;
						break;
					case 4:
						num2 = 391;
						break;
					case 100:
						num2 = 10;
						break;
					case 43:
						num2 = 54;
						break;
					case 106:
						num2 = 56;
						break;
					case 78:
						num2 = 213;
						break;
					case 92:
						num2 = 66;
						break;
					case 57:
						num2 = 338;
						break;
					case 169:
						num2 = 142;
						break;
					case 70:
						num2 = 414;
						break;
					case 103:
						num2 = 126;
						break;
					case 137:
						num2 = 154;
						break;
					case 165:
						num2 = 422;
						break;
					case 161:
						num2 = 457;
						break;
					case 152:
						num2 = 48;
						break;
					case 88:
						num2 = 369;
						break;
					case 235:
						num2 = 325;
						break;
					case 159:
						num2 = 302;
						break;
					case 30:
						num2 = 67;
						break;
					case 150:
						num2 = 374;
						break;
					case 108:
						num2 = 464;
						break;
					case 11:
						num2 = 171;
						break;
					case 45:
						num2 = 483;
						break;
					case 8:
						num2 = 428;
						break;
					case 124:
						num2 = 34;
						break;
					case 162:
						num2 = 300;
						break;
					case 95:
						num2 = 313;
						break;
					case 91:
						num2 = 241;
						break;
					case 188:
						num2 = 376;
						break;
					case 180:
						num2 = 11;
						break;
					case 166:
						num2 = 410;
						break;
					case 157:
						num2 = 159;
						break;
					case 230:
						num2 = 20;
						break;
					case 102:
						num2 = 343;
						break;
					case 189:
						num2 = 293;
						break;
					case 174:
						num2 = 272;
						break;
					case 35:
						num2 = 26;
						break;
					case 204:
						num2 = 55;
						break;
					case 131:
						num2 = 19;
						break;
					case 14:
						num2 = 417;
						break;
					case 26:
						num2 = 451;
						break;
					case 239:
						num2 = 479;
						break;
					case 236:
						num2 = 224;
						break;
					case 39:
						num2 = 72;
						break;
					case 71:
						num2 = 498;
						break;
					case 130:
						num2 = 335;
						break;
					case 85:
						num2 = 13;
						break;
					case 238:
						num2 = 453;
						break;
					case 62:
						num2 = 330;
						break;
					case 15:
						num2 = 131;
						break;
					case 160:
						num2 = 409;
						break;
					case 173:
						num2 = 475;
						break;
					case 170:
						num2 = 504;
						break;
					case 29:
						num2 = 446;
						break;
					case 94:
						num2 = 401;
						break;
					case 77:
						num2 = 260;
						break;
					case 224:
						num2 = 399;
						break;
					case 115:
						num2 = 23;
						break;
					case 3:
						num2 = 32;
						break;
					case 198:
						num2 = 132;
						break;
					case 168:
						num2 = 332;
						break;
					case 40:
						num2 = 339;
						break;
					case 69:
						num2 = 94;
						break;
					case 34:
						num2 = 398;
						break;
					case 141:
						num2 = 141;
						break;
					case 49:
						num2 = 444;
						break;
					case 64:
						num2 = 148;
						break;
					case 58:
						num2 = 52;
						break;
					case 6:
						num2 = 470;
						break;
					case 46:
						num2 = 344;
						break;
					case 16:
						num2 = 6;
						break;
					case 136:
						num2 = 139;
						break;
					case 139:
						num2 = 430;
						break;
					case 21:
						num2 = 508;
						break;
					case 0:
						num2 = 254;
						break;
					case 79:
						num2 = 51;
						break;
					case 149:
						num2 = 178;
						break;
					case 87:
						num2 = 31;
						break;
					case 128:
						num2 = 28;
						break;
					case 5:
						num2 = 352;
						break;
					case 59:
						num2 = 244;
						break;
					case 132:
						num2 = 35;
						break;
					case 54:
						num2 = 33;
						break;
					case 185:
						num2 = 448;
						break;
					case 196:
						num2 = 403;
						break;
					case 145:
						num2 = 194;
						break;
					case 212:
						num2 = 135;
						break;
					case 175:
						num2 = 322;
						break;
					case 80:
						num2 = 25;
						break;
					case 172:
						num2 = 503;
						break;
					case 216:
						num2 = 270;
						break;
					case 201:
						num2 = 226;
						break;
					case 237:
						num2 = 347;
						break;
					case 163:
						num2 = 186;
						break;
					case 66:
						num2 = 182;
						break;
					case 12:
						num2 = 98;
						break;
					case 96:
						num2 = 334;
						break;
					case 42:
						num2 = 102;
						break;
					default:
						num2 = 158;
						break;
					case 146:
						num2 = 195;
						break;
					case 171:
						num2 = 229;
						break;
					case 229:
						num2 = 221;
						break;
					case 10:
						num2 = 441;
						break;
					case 61:
						num2 = 223;
						break;
					case 44:
						num2 = 95;
						break;
					case 217:
						num2 = 488;
						break;
					case 194:
						num2 = 220;
						break;
					case 28:
						num2 = 393;
						break;
					case 51:
						num2 = 370;
						break;
					case 234:
						num2 = 17;
						break;
					case 20:
						num2 = 251;
						break;
					case 232:
						num2 = 255;
						break;
					}
					continue;
				case 268:
					num3 = 18;
					num4 = 55;
					num = 84;
					num2 = 434;
					continue;
				case 510:
					num = 6;
					num2 = 168;
					continue;
				case 393:
					if (num5 == 10)
					{
						Start.X = double.Parse(value);
						num3 = 10;
						num4 = 32;
						num = 214;
						num2 = 309;
					}
					else
					{
						num2 = 197;
					}
					continue;
				case 279:
					num = 152;
					num2 = 495;
					continue;
				case 255:
					return;
				case 22:
					num3 = 40;
					num4 = 6;
					num = 136;
					num2 = 373;
					continue;
				}
				break;
			}
		}
	}
}
