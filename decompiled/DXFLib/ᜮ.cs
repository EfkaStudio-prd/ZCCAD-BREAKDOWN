using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using DXFLib;

internal class ᜮ : _1738
{
	private Dictionary<string, PropertyInfo> ᜀ = new Dictionary<string, PropertyInfo>();

	private PropertyInfo ᜁ = null;

	public void _171B(DXFDocument A_0, int A_1, string A_2)
	{
		switch (0)
		{
		}
		int num9 = default;
		object[] array = default;
		_171B obj = default;
		bool flag = default;
		int num3 = default;
		int num4 = default;
		bool isEnum = default;
		bool flag13 = default;
		string key = default;
		bool flag9 = default;
		bool flag3 = default;
		bool flag2 = default;
		bool flag4 = default;
		int num8 = default;
		DXFPoint dXFPoint = default;
		bool flag5 = default;
		int num6 = default;
		bool flag12 = default;
		bool flag15 = default;
		int? num10 = default;
		PropertyInfo propertyInfo = default;
		bool flag6 = default;
		bool flag10 = default;
		Type type2 = default;
		bool flag11 = default;
		bool flag14 = default;
		bool flag8 = default;
		bool flag7 = default;
		PropertyInfo[] properties = default;
		while (true)
		{
			int num = 0;
			int num2 = 641;
			while (true)
			{
				int num5;
				int num11;
				int num12;
				switch (num2)
				{
				case 641:
					switch (num)
					{
					default:
						num2 = 500;
						continue;
					case 0:
						break;
					}
					goto case 500;
				case 896:
					if (false)
					{
						goto case 561;
					}
					goto case 481;
				case 552:
				{
					if (num9 >= array.Length)
					{
						num2 = 269;
						continue;
					}
					object obj2 = array[num9];
					obj = obj2 as _171B;
					flag = obj != null;
					num3 = 4;
					num4 = 74;
					num = 325;
					num2 = 6;
					continue;
				}
				case 298:
					num3 = 50;
					num4 = 90;
					num = 21;
					num2 = 736;
					continue;
				case 370:
					num = 367;
					num2 = 124;
					continue;
				case 858:
					num3 = 20;
					num4 = 150;
					num = 140;
					num2 = 291;
					continue;
				case 356:
					num5 = 0;
					goto IL_1a1d;
				case 395:
					num4 = 75;
					num = 377;
					num2 = 765;
					continue;
				case 299:
					return;
				case 258:
					num3 = 85;
					num4 = 168;
					num = 267;
					num2 = 647;
					continue;
				case 106:
					num = 35;
					num2 = 311;
					continue;
				case 838:
					num3 = 42;
					num4 = 144;
					num = 147;
					num2 = 119;
					continue;
				case 150:
					if (isEnum)
					{
						num2 = 98;
						continue;
					}
					goto case 419;
				case 139:
					num = 213;
					num2 = 845;
					continue;
				case 450:
					if (flag13)
					{
						num2 = 51;
						continue;
					}
					return;
				case 966:
					num = 130;
					num2 = 661;
					continue;
				case 321:
					switch (num4)
					{
					case 132:
						num = 136;
						num2 = 940;
						break;
					case 157:
						num = 202;
						num2 = 899;
						break;
					case 13:
						num = 265;
						num2 = 554;
						break;
					case 39:
						num = 283;
						num2 = 565;
						break;
					case 192:
						num = 396;
						num2 = 879;
						break;
					case 171:
						num = 171;
						num2 = 971;
						break;
					case 203:
						num = 459;
						num2 = 397;
						break;
					default:
						num2 = 920;
						break;
					case 23:
						num = 465;
						num2 = 774;
						break;
					case 32:
						num = 60;
						num2 = 462;
						break;
					case 211:
						num = 292;
						num2 = 173;
						break;
					case 51:
						num = 436;
						num2 = 8;
						break;
					case 189:
						num = 209;
						num2 = 369;
						break;
					case 80:
						num = 197;
						num2 = 248;
						break;
					case 46:
						num = 435;
						num2 = 400;
						break;
					case 158:
						num = 231;
						num2 = 598;
						break;
					case 191:
						num = 184;
						num2 = 432;
						break;
					case 19:
						num = 290;
						num2 = 328;
						break;
					case 4:
						num = 382;
						num2 = 509;
						break;
					case 38:
						num = 298;
						num2 = 280;
						break;
					case 161:
						num = 155;
						num2 = 875;
						break;
					case 113:
						num = 350;
						num2 = 807;
						break;
					case 190:
						num = 83;
						num2 = 760;
						break;
					case 56:
						num = 137;
						num2 = 134;
						break;
					case 218:
						num = 385;
						num2 = 264;
						break;
					case 101:
						num = 65;
						num2 = 684;
						break;
					case 0:
						num = 98;
						num2 = 203;
						break;
					case 76:
						num = 369;
						num2 = 563;
						break;
					case 145:
						num = 387;
						num2 = 52;
						break;
					case 124:
						num = 349;
						num2 = 727;
						break;
					case 212:
						num = 414;
						num2 = 271;
						break;
					case 62:
						num = 18;
						num2 = 53;
						break;
					case 202:
						num = 266;
						num2 = 840;
						break;
					case 193:
						num = 87;
						num2 = 580;
						break;
					case 170:
						num = 245;
						num2 = 842;
						break;
					case 60:
						num = 398;
						num2 = 878;
						break;
					case 42:
						num = 6;
						num2 = 270;
						break;
					case 130:
						num = 118;
						num2 = 141;
						break;
					case 167:
						num = 43;
						num2 = 549;
						break;
					case 70:
						num = 299;
						num2 = 178;
						break;
					case 216:
						num = 402;
						num2 = 819;
						break;
					case 118:
						num = 91;
						num2 = 772;
						break;
					case 146:
						num = 376;
						num2 = 186;
						break;
					case 20:
						num = 192;
						num2 = 645;
						break;
					case 142:
						num = 312;
						num2 = 579;
						break;
					case 209:
						num = 372;
						num2 = 659;
						break;
					case 112:
						num = 48;
						num2 = 849;
						break;
					case 214:
						num = 331;
						num2 = 409;
						break;
					case 102:
						num = 371;
						num2 = 371;
						break;
					case 49:
						num = 475;
						num2 = 737;
						break;
					case 6:
						num = 474;
						num2 = 733;
						break;
					case 47:
						num = 152;
						num2 = 750;
						break;
					case 65:
						num = 383;
						num2 = 115;
						break;
					case 93:
						num = 40;
						num2 = 777;
						break;
					case 115:
						num = 77;
						num2 = 21;
						break;
					case 114:
						num = 8;
						num2 = 905;
						break;
					case 210:
						num = 162;
						num2 = 524;
						break;
					case 147:
						num = 221;
						num2 = 260;
						break;
					case 89:
						num = 117;
						num2 = 319;
						break;
					case 119:
						num = 100;
						num2 = 719;
						break;
					case 78:
						num = 135;
						num2 = 868;
						break;
					case 8:
						num = 389;
						num2 = 79;
						break;
					case 25:
						num = 230;
						num2 = 780;
						break;
					case 207:
						num = 176;
						num2 = 670;
						break;
					case 187:
						num = 240;
						num2 = 745;
						break;
					case 90:
						num = 109;
						num2 = 600;
						break;
					case 75:
						num = 47;
						num2 = 559;
						break;
					case 159:
						num = 182;
						num2 = 83;
						break;
					case 199:
						num = 31;
						num2 = 866;
						break;
					case 16:
						num = 319;
						num2 = 923;
						break;
					case 143:
						num = 133;
						num2 = 225;
						break;
					case 99:
						num = 194;
						num2 = 344;
						break;
					case 79:
						num = 189;
						num2 = 699;
						break;
					case 104:
						num = 58;
						num2 = 159;
						break;
					case 58:
						num = 219;
						num2 = 424;
						break;
					case 122:
						num = 159;
						num2 = 1;
						break;
					case 73:
						num = 451;
						num2 = 47;
						break;
					case 61:
						num = 7;
						num2 = 778;
						break;
					case 140:
						num = 124;
						num2 = 830;
						break;
					case 29:
						num = 161;
						num2 = 558;
						break;
					case 206:
						num = 233;
						num2 = 522;
						break;
					case 10:
						num = 5;
						num2 = 978;
						break;
					case 127:
						num = 178;
						num2 = 704;
						break;
					case 166:
						num = 284;
						num2 = 43;
						break;
					case 134:
						num = 38;
						num2 = 491;
						break;
					case 109:
						num = 422;
						num2 = 360;
						break;
					case 12:
						num = 471;
						num2 = 420;
						break;
					case 125:
						num = 374;
						num2 = 38;
						break;
					case 169:
						num = 449;
						num2 = 454;
						break;
					case 3:
						num = 330;
						num2 = 290;
						break;
					case 180:
						num = 52;
						num2 = 942;
						break;
					case 103:
						num = 317;
						num2 = 666;
						break;
					case 87:
						num = 403;
						num2 = 958;
						break;
					case 55:
						num = 258;
						num2 = 77;
						break;
					case 185:
						num = 287;
						num2 = 29;
						break;
					case 129:
						num = 450;
						num2 = 922;
						break;
					case 66:
						num = 295;
						num2 = 756;
						break;
					case 175:
						num = 33;
						num2 = 479;
						break;
					case 121:
						num = 49;
						num2 = 192;
						break;
					case 5:
						num = 85;
						num2 = 214;
						break;
					case 31:
						num = 318;
						num2 = 408;
						break;
					case 36:
						num = 261;
						num2 = 537;
						break;
					case 139:
						num = 232;
						num2 = 272;
						break;
					case 149:
						num = 341;
						num2 = 306;
						break;
					case 18:
						num = 15;
						num2 = 871;
						break;
					case 152:
						num = 2;
						num2 = 443;
						break;
					case 77:
						num = 250;
						num2 = 335;
						break;
					case 182:
						num = 328;
						num2 = 257;
						break;
					case 162:
						num = 378;
						num2 = 935;
						break;
					case 2:
						num = 160;
						num2 = 916;
						break;
					case 164:
						num = 150;
						num2 = 883;
						break;
					case 64:
						num = 439;
						num2 = 350;
						break;
					case 183:
						num = 430;
						num2 = 533;
						break;
					case 184:
						num = 120;
						num2 = 511;
						break;
					case 54:
						num = 353;
						num2 = 827;
						break;
					case 106:
						num = 433;
						num2 = 852;
						break;
					case 131:
						num = 112;
						num2 = 932;
						break;
					case 68:
						num = 218;
						num2 = 288;
						break;
					case 201:
						num = 253;
						num2 = 805;
						break;
					case 67:
						num = 237;
						num2 = 341;
						break;
					case 30:
						num = 345;
						num2 = 183;
						break;
					case 81:
						num = 373;
						num2 = 217;
						break;
					case 43:
						num = 57;
						num2 = 806;
						break;
					case 117:
						num = 126;
						num2 = 572;
						break;
					case 156:
						num = 329;
						num2 = 229;
						break;
					case 34:
						num = 393;
						num2 = 236;
						break;
					case 63:
						num = 102;
						num2 = 512;
						break;
					case 155:
						num = 360;
						num2 = 962;
						break;
					case 120:
						num = 95;
						num2 = 850;
						break;
					case 27:
						num = 4;
						num2 = 399;
						break;
					case 97:
						num = 241;
						num2 = 791;
						break;
					case 44:
						num = 173;
						num2 = 795;
						break;
					case 144:
						num = 293;
						num2 = 393;
						break;
					case 15:
						num = 125;
						num2 = 936;
						break;
					case 28:
						num = 104;
						num2 = 688;
						break;
					case 37:
						num = 440;
						num2 = 265;
						break;
					case 151:
						num = 234;
						num2 = 713;
						break;
					case 154:
						num = 37;
						num2 = 536;
						break;
					case 168:
						num = 409;
						num2 = 607;
						break;
					case 116:
						num = 222;
						num2 = 643;
						break;
					case 59:
						num = 116;
						num2 = 619;
						break;
					case 200:
						num = 156;
						num2 = 87;
						break;
					case 48:
						num = 434;
						num2 = 447;
						break;
					case 148:
						num = 432;
						num2 = 884;
						break;
					case 178:
						num = 72;
						num2 = 836;
						break;
					case 82:
						num = 307;
						num2 = 846;
						break;
					case 137:
						num = 45;
						num2 = 230;
						break;
					case 83:
						num = 289;
						num2 = 68;
						break;
					case 41:
						num = 12;
						num2 = 81;
						break;
					case 50:
						num = 193;
						num2 = 296;
						break;
					case 98:
						num = 366;
						num2 = 882;
						break;
					case 177:
						num = 128;
						num2 = 593;
						break;
					case 160:
						num = 255;
						num2 = 945;
						break;
					case 126:
						num = 280;
						num2 = 24;
						break;
					case 24:
						num = 191;
						num2 = 300;
						break;
					case 196:
						num = 39;
						num2 = 276;
						break;
					case 45:
						num = 272;
						num2 = 241;
						break;
					case 138:
						num = 11;
						num2 = 595;
						break;
					case 57:
						num = 249;
						num2 = 167;
						break;
					case 1:
						num = 142;
						num2 = 7;
						break;
					case 136:
						num = 279;
						num2 = 246;
						break;
					case 74:
						num = 252;
						num2 = 591;
						break;
					case 33:
						num = 269;
						num2 = 353;
						break;
					case 71:
						num = 97;
						num2 = 273;
						break;
					case 110:
						num = 420;
						num2 = 478;
						break;
					case 219:
						num = 175;
						num2 = 439;
						break;
					case 96:
						num = 362;
						num2 = 133;
						break;
					case 165:
						num = 314;
						num2 = 161;
						break;
					case 17:
						num = 380;
						num2 = 459;
						break;
					case 69:
						num = 421;
						num2 = 585;
						break;
					case 11:
						num = 26;
						num2 = 153;
						break;
					case 198:
						num = 323;
						num2 = 997;
						break;
					case 208:
						num = 84;
						num2 = 482;
						break;
					case 150:
						num = 146;
						num2 = 2;
						break;
					case 179:
						num = 199;
						num2 = 418;
						break;
					case 217:
						num = 172;
						num2 = 654;
						break;
					case 86:
						num = 129;
						num2 = 289;
						break;
					case 111:
						num = 200;
						num2 = 211;
						break;
					case 100:
						num = 343;
						num2 = 253;
						break;
					case 213:
						num = 294;
						num2 = 753;
						break;
					case 22:
						num = 413;
						num2 = 796;
						break;
					case 204:
						num = 447;
						num2 = 623;
						break;
					case 72:
						num = 304;
						num2 = 473;
						break;
					case 40:
						num = 201;
						num2 = 970;
						break;
					case 91:
						num = 242;
						num2 = 544;
						break;
					case 181:
						num = 24;
						num2 = 712;
						break;
					case 95:
						num = 80;
						num2 = 769;
						break;
					case 163:
						num = 107;
						num2 = 239;
						break;
					case 84:
						num = 61;
						num2 = 238;
						break;
					case 188:
						num = 226;
						num2 = 317;
						break;
					case 107:
						num = 379;
						num2 = 938;
						break;
					case 141:
						num = 355;
						num2 = 282;
						break;
					case 133:
						num = 408;
						num2 = 822;
						break;
					case 35:
						num = 16;
						num2 = 433;
						break;
					case 197:
						num = 108;
						num2 = 37;
						break;
					case 26:
						num = 195;
						num2 = 148;
						break;
					case 128:
						num = 316;
						num2 = 590;
						break;
					case 52:
						num = 418;
						num2 = 56;
						break;
					case 108:
						num = 334;
						num2 = 179;
						break;
					case 9:
						num = 359;
						num2 = 413;
						break;
					case 195:
						num = 208;
						num2 = 912;
						break;
					case 173:
						num = 464;
						num2 = 735;
						break;
					case 174:
						num = 406;
						num2 = 860;
						break;
					case 205:
						num = 368;
						num2 = 352;
						break;
					case 176:
						num = 443;
						num2 = 518;
						break;
					case 123:
						num = 227;
						num2 = 193;
						break;
					case 215:
						num = 243;
						num2 = 890;
						break;
					case 14:
						num = 168;
						num2 = 442;
						break;
					case 85:
						num = 264;
						num2 = 757;
						break;
					case 7:
						num = 179;
						num2 = 656;
						break;
					case 135:
						num = 296;
						num2 = 799;
						break;
					case 88:
						num = 400;
						num2 = 648;
						break;
					case 194:
						num = 225;
						num2 = 152;
						break;
					case 53:
						num = 71;
						num2 = 952;
						break;
					case 186:
						num = 123;
						num2 = 336;
						break;
					case 21:
						num = 187;
						num2 = 714;
						break;
					case 153:
						num = 74;
						num2 = 157;
						break;
					case 105:
						num = 143;
						num2 = 627;
						break;
					case 94:
						num = 185;
						num2 = 196;
						break;
					case 172:
						num = 177;
						num2 = 603;
						break;
					case 92:
						num = 214;
						num2 = 696;
						break;
					}
					continue;
				case 663:
					ᜁ = ᜀ[key];
					num3 = 18;
					num4 = 210;
					num = 64;
					num2 = 731;
					continue;
				case 404:
				case 444:
					num = 337;
					num2 = 170;
					continue;
				case 309:
					num3 = 22;
					num4 = 120;
					num = 79;
					num2 = 888;
					continue;
				case 256:
					num4 = 13;
					num = 68;
					num2 = 943;
					continue;
				case 635:
					if (flag9)
					{
						num2 = 415;
						continue;
					}
					flag3 = ᜁ.PropertyType.Equals(typeof(DXFPoint));
					num3 = 64;
					num4 = 128;
					num = 145;
					num2 = 410;
					continue;
				case 1:
				case 2:
				case 4:
				case 6:
				case 7:
				case 8:
				case 9:
				case 10:
				case 11:
				case 13:
				case 14:
				case 15:
				case 16:
				case 21:
				case 22:
				case 23:
				case 24:
				case 25:
				case 26:
				case 28:
				case 29:
				case 30:
				case 34:
				case 36:
				case 37:
				case 38:
				case 40:
				case 42:
				case 43:
				case 44:
				case 45:
				case 47:
				case 50:
				case 52:
				case 53:
				case 56:
				case 59:
				case 60:
				case 64:
				case 68:
				case 69:
				case 70:
				case 71:
				case 74:
				case 75:
				case 77:
				case 78:
				case 79:
				case 81:
				case 82:
				case 83:
				case 84:
				case 86:
				case 87:
				case 88:
				case 90:
				case 94:
				case 96:
				case 100:
				case 101:
				case 105:
				case 109:
				case 111:
				case 115:
				case 117:
				case 118:
				case 119:
				case 123:
				case 124:
				case 127:
				case 128:
				case 130:
				case 131:
				case 132:
				case 133:
				case 134:
				case 135:
				case 138:
				case 141:
				case 146:
				case 147:
				case 148:
				case 149:
				case 151:
				case 152:
				case 153:
				case 154:
				case 157:
				case 158:
				case 159:
				case 161:
				case 166:
				case 167:
				case 170:
				case 173:
				case 178:
				case 179:
				case 181:
				case 182:
				case 183:
				case 185:
				case 186:
				case 187:
				case 192:
				case 193:
				case 194:
				case 195:
				case 196:
				case 202:
				case 203:
				case 207:
				case 211:
				case 212:
				case 214:
				case 217:
				case 219:
				case 223:
				case 225:
				case 227:
				case 228:
				case 229:
				case 230:
				case 231:
				case 236:
				case 238:
				case 239:
				case 241:
				case 245:
				case 246:
				case 248:
				case 253:
				case 254:
				case 257:
				case 260:
				case 263:
				case 264:
				case 265:
				case 270:
				case 271:
				case 272:
				case 273:
				case 275:
				case 276:
				case 277:
				case 280:
				case 282:
				case 283:
				case 288:
				case 289:
				case 290:
				case 291:
				case 294:
				case 296:
				case 300:
				case 301:
				case 302:
				case 306:
				case 311:
				case 314:
				case 315:
				case 317:
				case 318:
				case 319:
				case 320:
				case 322:
				case 328:
				case 330:
				case 331:
				case 333:
				case 335:
				case 336:
				case 337:
				case 341:
				case 344:
				case 345:
				case 347:
				case 350:
				case 352:
				case 353:
				case 358:
				case 360:
				case 361:
				case 363:
				case 366:
				case 367:
				case 368:
				case 369:
				case 371:
				case 379:
				case 381:
				case 391:
				case 393:
				case 396:
				case 397:
				case 399:
				case 400:
				case 402:
				case 406:
				case 407:
				case 408:
				case 409:
				case 410:
				case 411:
				case 413:
				case 418:
				case 420:
				case 424:
				case 425:
				case 428:
				case 431:
				case 432:
				case 433:
				case 434:
				case 437:
				case 439:
				case 440:
				case 442:
				case 443:
				case 447:
				case 449:
				case 454:
				case 458:
				case 459:
				case 461:
				case 462:
				case 464:
				case 468:
				case 470:
				case 473:
				case 474:
				case 477:
				case 478:
				case 479:
				case 482:
				case 485:
				case 486:
				case 491:
				case 501:
				case 503:
				case 507:
				case 508:
				case 509:
				case 510:
				case 511:
				case 512:
				case 514:
				case 518:
				case 519:
				case 520:
				case 522:
				case 524:
				case 525:
				case 526:
				case 528:
				case 530:
				case 531:
				case 532:
				case 533:
				case 535:
				case 536:
				case 537:
				case 538:
				case 539:
				case 540:
				case 541:
				case 542:
				case 544:
				case 546:
				case 548:
				case 549:
				case 550:
				case 553:
				case 554:
				case 558:
				case 559:
				case 563:
				case 564:
				case 565:
				case 567:
				case 568:
				case 569:
				case 571:
				case 572:
				case 576:
				case 578:
				case 579:
				case 580:
				case 582:
				case 583:
				case 585:
				case 589:
				case 590:
				case 591:
				case 593:
				case 595:
				case 596:
				case 597:
				case 598:
				case 600:
				case 603:
				case 605:
				case 607:
				case 608:
				case 609:
				case 610:
				case 612:
				case 619:
				case 621:
				case 622:
				case 623:
				case 625:
				case 627:
				case 628:
				case 629:
				case 632:
				case 642:
				case 643:
				case 644:
				case 645:
				case 647:
				case 648:
				case 649:
				case 650:
				case 654:
				case 655:
				case 656:
				case 659:
				case 661:
				case 666:
				case 669:
				case 670:
				case 676:
				case 684:
				case 688:
				case 690:
				case 693:
				case 695:
				case 696:
				case 698:
				case 699:
				case 701:
				case 704:
				case 709:
				case 710:
				case 711:
				case 712:
				case 713:
				case 714:
				case 715:
				case 716:
				case 719:
				case 727:
				case 728:
				case 729:
				case 730:
				case 731:
				case 733:
				case 735:
				case 736:
				case 737:
				case 740:
				case 743:
				case 745:
				case 747:
				case 749:
				case 750:
				case 753:
				case 754:
				case 755:
				case 756:
				case 757:
				case 760:
				case 765:
				case 766:
				case 769:
				case 772:
				case 774:
				case 775:
				case 777:
				case 778:
				case 780:
				case 782:
				case 787:
				case 791:
				case 793:
				case 794:
				case 795:
				case 796:
				case 799:
				case 802:
				case 805:
				case 806:
				case 807:
				case 815:
				case 816:
				case 819:
				case 820:
				case 822:
				case 823:
				case 827:
				case 830:
				case 836:
				case 840:
				case 841:
				case 842:
				case 845:
				case 846:
				case 848:
				case 849:
				case 850:
				case 852:
				case 854:
				case 857:
				case 860:
				case 864:
				case 865:
				case 866:
				case 868:
				case 871:
				case 872:
				case 875:
				case 877:
				case 878:
				case 879:
				case 881:
				case 882:
				case 883:
				case 884:
				case 885:
				case 888:
				case 889:
				case 890:
				case 893:
				case 898:
				case 899:
				case 903:
				case 904:
				case 905:
				case 908:
				case 909:
				case 911:
				case 912:
				case 916:
				case 922:
				case 923:
				case 925:
				case 932:
				case 934:
				case 935:
				case 936:
				case 938:
				case 940:
				case 941:
				case 942:
				case 943:
				case 944:
				case 945:
				case 946:
				case 950:
				case 952:
				case 957:
				case 958:
				case 962:
				case 967:
				case 969:
				case 970:
				case 971:
				case 973:
				case 974:
				case 976:
				case 978:
				case 981:
				case 982:
				case 984:
				case 986:
				case 990:
				case 991:
				case 996:
				case 997:
					num2 = 915;
					continue;
				case 915:
					switch (num)
					{
					case 368:
						num2 = 658;
						break;
					case 280:
						num2 = 829;
						break;
					case 171:
						num2 = 233;
						break;
					case 248:
						num2 = 896;
						break;
					case 343:
						num2 = 140;
						break;
					case 105:
						num2 = 901;
						break;
					case 255:
						num2 = 552;
						break;
					case 342:
						num2 = 385;
						break;
					case 42:
						num2 = 54;
						break;
					case 56:
						num2 = 249;
						break;
					case 411:
						num2 = 566;
						break;
					case 9:
						num2 = 588;
						break;
					case 366:
						num2 = 356;
						break;
					case 447:
						num2 = 279;
						break;
					case 89:
						num2 = 720;
						break;
					case 243:
						num2 = 581;
						break;
					case 227:
						num2 = 299;
						break;
					case 425:
						num2 = 832;
						break;
					case 229:
						num2 = 316;
						break;
					case 301:
						num2 = 692;
						break;
					case 306:
						num2 = 983;
						break;
					case 18:
						num2 = 35;
						break;
					case 218:
						num2 = 325;
						break;
					case 349:
						num2 = 492;
						break;
					case 240:
						num2 = 240;
						break;
					case 296:
						num2 = 150;
						break;
					case 282:
						num2 = 61;
						break;
					case 283:
						num2 = 242;
						break;
					case 81:
						num2 = 708;
						break;
					case 134:
						num2 = 266;
						break;
					case 356:
						num2 = 801;
						break;
					case 144:
						num2 = 205;
						break;
					case 226:
						num2 = 450;
						break;
					case 358:
						num2 = 125;
						break;
					case 286:
						num2 = 321;
						break;
					case 439:
						num2 = 332;
						break;
					case 178:
						num2 = 460;
						break;
					case 320:
						num2 = 833;
						break;
					case 108:
						num2 = 218;
						break;
					case 307:
						num2 = 445;
						break;
					case 401:
						num2 = 354;
						break;
					case 361:
						num2 = 375;
						break;
					case 102:
						num2 = 828;
						break;
					case 437:
						num2 = 475;
						break;
					case 164:
						num2 = 326;
						break;
					case 287:
						num2 = 635;
						break;
					default:
						num2 = 487;
						break;
					case 475:
						num2 = 955;
						break;
					case 208:
						num2 = 255;
						break;
					case 394:
						num2 = 390;
						break;
					case 22:
						num2 = 804;
						break;
					case 417:
						num2 = 365;
						break;
					case 182:
						num2 = 250;
						break;
					case 324:
						num2 = 416;
						break;
					case 309:
						num2 = 237;
						break;
					case 148:
						num2 = 758;
						break;
					case 432:
						num2 = 979;
						break;
					case 3:
						num2 = 92;
						break;
					case 119:
						num2 = 99;
						break;
					case 53:
						num2 = 102;
						break;
					case 252:
						num2 = 584;
						break;
					case 84:
						num2 = 453;
						break;
					case 458:
						num2 = 956;
						break;
					case 351:
						num2 = 964;
						break;
					case 200:
						num2 = 143;
						break;
					case 424:
						num2 = 592;
						break;
					case 92:
						num2 = 968;
						break;
					case 384:
						num2 = 839;
						break;
					case 214:
						num2 = 388;
						break;
					case 258:
						num2 = 838;
						break;
					case 192:
						num2 = 463;
						break;
					case 135:
						num2 = 91;
						break;
					case 177:
						num2 = 412;
						break;
					case 392:
						num2 = 928;
						break;
					case 197:
						num2 = 329;
						break;
					case 141:
						num2 = 636;
						break;
					case 465:
						num2 = 601;
						break;
					case 387:
						num2 = 97;
						break;
					case 47:
						num2 = 921;
						break;
					case 78:
						num2 = 216;
						break;
					case 31:
						num2 = 948;
						break;
					case 260:
						num2 = 220;
						break;
					case 107:
						num2 = 307;
						break;
					case 359:
						num2 = 429;
						break;
					case 73:
						num2 = 660;
						break;
					case 266:
						num2 = 989;
						break;
					case 426:
						num2 = 198;
						break;
					case 436:
						num2 = 258;
						break;
					case 363:
						num2 = 93;
						break;
					case 100:
						num2 = 917;
						break;
					case 242:
						num2 = 722;
						break;
					case 337:
						num2 = 221;
						break;
					case 83:
						num2 = 285;
						break;
					case 459:
						num2 = 631;
						break;
					case 10:
						num2 = 297;
						break;
					case 140:
						num2 = 374;
						break;
					case 20:
						num2 = 496;
						break;
					case 319:
						num2 = 426;
						break;
					case 311:
						num2 = 247;
						break;
					case 7:
						num2 = 789;
						break;
					case 27:
						num2 = 499;
						break;
					case 272:
						num2 = 12;
						break;
					case 329:
						num2 = 703;
						break;
					case 383:
						num2 = 308;
						break;
					case 173:
						num2 = 803;
						break;
					case 5:
						num2 = 162;
						break;
					case 249:
						num2 = 343;
						break;
					case 314:
						num2 = 309;
						break;
					case 46:
						num2 = 826;
						break;
					case 189:
						num2 = 853;
						break;
					case 80:
						num2 = 652;
						break;
					case 220:
						num2 = 423;
						break;
					case 95:
						num2 = 773;
						break;
					case 308:
						num2 = 112;
						break;
					case 405:
						num2 = 213;
						break;
					case 202:
						num2 = 927;
						break;
					case 59:
						num2 = 798;
						break;
					case 288:
						num2 = 155;
						break;
					case 174:
						num2 = 640;
						break;
					case 13:
						num2 = 338;
						break;
					case 66:
						num2 = 837;
						break;
					case 376:
						num2 = 267;
						break;
					case 434:
						num2 = 705;
						break;
					case 467:
						num2 = 323;
						break;
					case 367:
						num2 = 972;
						break;
					case 61:
						num2 = 913;
						break;
					case 445:
						num2 = 517;
						break;
					case 1:
						num2 = 204;
						break;
					case 191:
						num2 = 800;
						break;
					case 297:
						num2 = 810;
						break;
					case 413:
						num2 = 377;
						break;
					case 203:
						num2 = 788;
						break;
					case 300:
						num2 = 252;
						break;
					case 228:
						num2 = 615;
						break;
					case 338:
						num2 = 430;
						break;
					case 55:
						num2 = 634;
						break;
					case 232:
						num2 = 208;
						break;
					case 269:
						num2 = 121;
						break;
					case 267:
						num2 = 859;
						break;
					case 195:
						num2 = 897;
						break;
					case 377:
						num2 = 405;
						break;
					case 476:
						num2 = 521;
						break;
					case 37:
						num2 = 452;
						break;
					case 145:
						num2 = 534;
						break;
					case 166:
						num2 = 587;
						break;
					case 415:
						num2 = 818;
						break;
					case 364:
						num2 = 529;
						break;
					case 470:
						num2 = 232;
						break;
					case 210:
						num2 = 630;
						break;
					case 418:
						num2 = 419;
						break;
					case 400:
						if (true)
						{
						}
						num2 = 104;
						break;
					case 146:
						num2 = 160;
						break;
					case 118:
						num2 = 985;
						break;
					case 68:
						num2 = 994;
						break;
					case 172:
						num2 = 145;
						break;
					case 170:
						num2 = 910;
						break;
					case 381:
						num2 = 933;
						break;
					case 152:
						num2 = 575;
						break;
					case 206:
						num2 = 346;
						break;
					case 435:
						num2 = 988;
						break;
					case 340:
						num2 = 180;
						break;
					case 117:
						num2 = 675;
						break;
					case 348:
						num2 = 653;
						break;
					case 58:
						num2 = 467;
						break;
					case 64:
						num2 = 900;
						break;
					case 257:
						num2 = 637;
						break;
					case 57:
						num2 = 863;
						break;
					case 17:
						num2 = 172;
						break;
					case 402:
						num2 = 324;
						break;
					case 93:
						num2 = 781;
						break;
					case 265:
						num2 = 298;
						break;
					case 36:
						num2 = 764;
						break;
					case 238:
						num2 = 278;
						break;
					case 14:
						num2 = 821;
						break;
					case 155:
						num2 = 103;
						break;
					case 110:
						num2 = 414;
						break;
					case 169:
						num2 = 919;
						break;
					case 199:
						num2 = 226;
						break;
					case 76:
						num2 = 677;
						break;
					case 404:
						num2 = 664;
						break;
					case 335:
						num2 = 504;
						break;
					case 123:
						num2 = 616;
						break;
					case 398:
						num2 = 886;
						break;
					case 378:
						num2 = 725;
						break;
					case 29:
						num2 = 561;
						break;
					case 213:
						num2 = 906;
						break;
					case 323:
						num2 = 165;
						break;
					case 354:
						num2 = 762;
						break;
					case 344:
						num2 = 364;
						break;
					case 165:
						num2 = 784;
						break;
					case 263:
						num2 = 992;
						break;
					case 410:
						num2 = 451;
						break;
					case 472:
						num2 = 726;
						break;
					case 277:
						num2 = 471;
						break;
					case 256:
						num2 = 62;
						break;
					case 54:
						num2 = 689;
						break;
					case 374:
						num2 = 870;
						break;
					case 221:
						num2 = 814;
						break;
					case 357:
						num2 = 304;
						break;
					case 106:
						num2 = 707;
						break;
					case 268:
						num2 = 465;
						break;
					case 279:
						num2 = 222;
						break;
					case 138:
						num2 = 515;
						break;
					case 310:
						num2 = 235;
						break;
					case 34:
						num2 = 261;
						break;
					case 460:
						num2 = 116;
						break;
					case 299:
						num2 = 340;
						break;
					case 450:
						num2 = 739;
						break;
					case 471:
						num2 = 873;
						break;
					case 409:
						num2 = 480;
						break;
					case 457:
						num2 = 108;
						break;
					case 71:
						num2 = 168;
						break;
					case 121:
						num2 = 995;
						break;
					case 147:
						num2 = 573;
						break;
					case 390:
						num2 = 274;
						break;
					case 133:
						num2 = 120;
						break;
					case 444:
						num2 = 604;
						break;
					case 371:
						num2 = 483;
						break;
					case 70:
						num2 = 262;
						break;
					case 114:
						num2 = 303;
						break;
					case 326:
						num2 = 490;
						break;
					case 52:
						num2 = 808;
						break;
					case 353:
						num2 = 834;
						break;
					case 212:
						num2 = 671;
						break;
					case 194:
						num2 = 224;
						break;
					case 127:
						num2 = 673;
						break;
					case 94:
						num2 = 268;
						break;
					case 156:
						num2 = 633;
						break;
					case 332:
						num2 = 395;
						break;
					case 209:
						num2 = 18;
						break;
					case 347:
						num2 = 721;
						break;
					case 327:
						num2 = 594;
						break;
					case 423:
						num2 = 694;
						break;
					case 28:
						num2 = 767;
						break;
					case 261:
						num2 = 286;
						break;
					case 386:
						num2 = 243;
						break;
					case 43:
						num2 = 76;
						break;
					case 142:
						num2 = 770;
						break;
					case 6:
						num2 = 177;
						break;
					case 159:
						num2 = 844;
						break;
					case 184:
						num2 = 855;
						break;
					case 421:
						num2 = 809;
						break;
					case 86:
						num2 = 657;
						break;
					case 433:
						num2 = 732;
						break;
					case 126:
						num2 = 586;
						break;
					case 151:
						num2 = 851;
						break;
					case 67:
						num2 = 557;
						break;
					case 196:
						num2 = 953;
						break;
					case 254:
						num2 = 383;
						break;
					case 129:
						num2 = 551;
						break;
					case 403:
						num2 = 887;
						break;
					case 180:
						num2 = 646;
						break;
					case 416:
						num2 = 662;
						break;
					case 113:
						num2 = 489;
						break;
					case 25:
						num2 = 164;
						break;
					case 276:
						num2 = 847;
						break;
					case 19:
						num2 = 234;
						break;
					case 325:
						num2 = 190;
						break;
					case 449:
						num2 = 398;
						break;
					case 271:
						num2 = 744;
						break;
					case 26:
						num2 = 963;
						break;
					case 215:
						num2 = 201;
						break;
					case 291:
						num2 = 527;
						break;
					case 15:
						num2 = 771;
						break;
					case 333:
						num2 = 681;
						break;
					case 167:
						num2 = 27;
						break;
					case 289:
						num2 = 33;
						break;
					case 469:
						num2 = 718;
						break;
					case 451:
						num2 = 892;
						break;
					case 422:
						num2 = 717;
						break;
					case 45:
						num2 = 174;
						break;
					case 448:
						num2 = 305;
						break;
					case 284:
						num2 = 617;
						break;
					case 316:
						num2 = 89;
						break;
					case 464:
						num2 = 122;
						break;
					case 16:
						num2 = 679;
						break;
					case 161:
						num2 = 638;
						break;
					case 379:
						num2 = 858;
						break;
					case 12:
						num2 = 516;
						break;
					case 262:
						num2 = 959;
						break;
					case 132:
						num2 = 55;
						break;
					case 293:
						num2 = 977;
						break;
					case 295:
						num2 = 32;
						break;
					case 275:
						num2 = 3;
						break;
					case 382:
						num2 = 929;
						break;
					case 408:
						num2 = 998;
						break;
					case 245:
						num2 = 206;
						break;
					case 8:
						num2 = 738;
						break;
					case 11:
						num2 = 31;
						break;
					case 315:
						num2 = 759;
						break;
					case 317:
						num2 = 46;
						break;
					case 462:
						num2 = 752;
						break;
					case 168:
						num2 = 686;
						break;
					case 428:
						num2 = 362;
						break;
					case 285:
						num2 = 394;
						break;
					case 474:
						num2 = 49;
						break;
					case 185:
						num2 = 403;
						break;
					case 193:
						num2 = 999;
						break;
					case 273:
						num2 = 613;
						break;
					case 225:
						num2 = 281;
						break;
					case 331:
						num2 = 457;
						break;
					case 233:
						num2 = 680;
						break;
					case 38:
						num2 = 209;
						break;
					case 478:
						num2 = 505;
						break;
					case 369:
						num2 = 824;
						break;
					case 65:
						num2 = 867;
						break;
					case 125:
						num2 = 668;
						break;
					case 85:
						num2 = 197;
						break;
					case 205:
						num2 = 392;
						break;
					case 4:
						num2 = 555;
						break;
					case 74:
						num2 = 639;
						break;
					case 24:
						num2 = 137;
						break;
					case 62:
						num2 = 498;
						break;
					case 158:
						num2 = 874;
						break;
					case 290:
						num2 = 251;
						break;
					case 33:
						num2 = 448;
						break;
					case 420:
						num2 = 401;
						break;
					case 278:
						num2 = 113;
						break;
					case 313:
						num2 = 614;
						break;
					case 389:
						num2 = 41;
						break;
					case 241:
						num2 = 672;
						break;
					case 294:
						num2 = 73;
						break;
					case 239:
						num2 = 488;
						break;
					case 443:
						num2 = 171;
						break;
					case 124:
						num2 = 685;
						break;
					case 181:
						num2 = 200;
						break;
					case 453:
						num2 = 776;
						break;
					case 244:
						num2 = 674;
						break;
					case 21:
						num2 = 349;
						break;
					case 442:
						num2 = 67;
						break;
					case 97:
						num2 = 751;
						break;
					case 259:
						num2 = 48;
						break;
					case 274:
						num2 = 188;
						break;
					case 360:
						num2 = 811;
						break;
					case 431:
						num2 = 741;
						break;
					case 198:
						num2 = 611;
						break;
					case 115:
						num2 = 417;
						break;
					case 452:
						num2 = 136;
						break;
					case 90:
						num2 = 734;
						break;
					case 355:
						num2 = 17;
						break;
					case 330:
						num2 = 5;
						break;
					case 122:
						num2 = 697;
						break;
					case 153:
						num2 = 156;
						break;
					case 235:
						num2 = 891;
						break;
					case 175:
						num2 = 215;
						break;
					case 40:
						num2 = 980;
						break;
					case 397:
						num2 = 880;
						break;
					case 253:
						num2 = 386;
						break;
					case 446:
						num2 = 786;
						break;
					case 322:
						num2 = 835;
						break;
					case 150:
						num2 = 63;
						break;
					case 116:
						num2 = 831;
						break;
					case 104:
						num2 = 947;
						break;
					case 473:
						num2 = 129;
						break;
					case 131:
						num2 = 993;
						break;
					case 162:
						num2 = 618;
						break;
					case 0:
						num2 = 602;
						break;
					case 137:
						num2 = 902;
						break;
					case 39:
						num2 = 560;
						break;
					case 230:
						num2 = 65;
						break;
					case 237:
						num2 = 562;
						break;
					case 50:
						num2 = 85;
						break;
					case 440:
						num2 = 761;
						break;
					case 399:
						num2 = 295;
						break;
					case 456:
						num2 = 380;
						break;
					case 345:
						num2 = 665;
						break;
					case 391:
						num2 = 495;
						break;
					case 211:
						num2 = 513;
						break;
					case 304:
						num2 = 746;
						break;
					case 350:
						num2 = 862;
						break;
					case 463:
						num2 = 792;
						break;
					case 82:
						num2 = 373;
						break;
					case 412:
						num2 = 797;
						break;
					case 98:
						num2 = 949;
						break;
					case 341:
						num2 = 783;
						break;
					case 236:
						num2 = 931;
						break;
					case 96:
						num2 = 19;
						break;
					case 430:
						num2 = 987;
						break;
					case 120:
						num2 = 506;
						break;
					case 69:
						num2 = 691;
						break;
					case 130:
						num2 = 481;
						break;
					case 157:
						num2 = 58;
						break;
					case 372:
						num2 = 210;
						break;
					case 224:
						num2 = 961;
						break;
					case 179:
						num2 = 502;
						break;
					case 72:
						num2 = 421;
						break;
					case 303:
						num2 = 742;
						break;
					case 60:
						num2 = 20;
						break;
					case 328:
						num2 = 724;
						break;
					case 149:
						num2 = 435;
						break;
					case 91:
						num2 = 975;
						break;
					case 419:
						num2 = 351;
						break;
					case 380:
						num2 = 484;
						break;
					case 201:
						num2 = 175;
						break;
					case 154:
						num2 = 436;
						break;
					case 250:
						num2 = 339;
						break;
					case 219:
						num2 = 57;
						break;
					case 44:
						num2 = 785;
						break;
					case 362:
						num2 = 663;
						break;
					case 441:
						num2 = 384;
						break;
					case 183:
						num2 = 907;
						break;
					case 188:
						num2 = 169;
						break;
					case 246:
						num2 = 376;
						break;
					case 204:
						num2 = 951;
						break;
					case 35:
						num2 = 876;
						break;
					case 99:
						num2 = 66;
						break;
					case 346:
						num2 = 817;
						break;
					case 128:
						num2 = 926;
						break;
					case 136:
						num2 = 466;
						break;
					case 88:
						num2 = 937;
						break;
					case 30:
						num2 = 813;
						break;
					case 48:
						num2 = 259;
						break;
					case 231:
						num2 = 39;
						break;
					case 223:
						num2 = 599;
						break;
					case 79:
						num2 = 678;
						break;
					case 302:
						num2 = 497;
						break;
					case 163:
						num2 = 446;
						break;
					case 336:
						num2 = 256;
						break;
					case 339:
						num2 = 199;
						break;
					case 292:
						num2 = 606;
						break;
					case 77:
						num2 = 327;
						break;
					case 375:
						num2 = 825;
						break;
					case 461:
						num2 = 939;
						break;
					case 63:
						num2 = 651;
						break;
					case 103:
						num2 = 861;
						break;
					case 365:
						num2 = 702;
						break;
					case 429:
						num2 = 142;
						break;
					case 247:
						num2 = 779;
						break;
					case 373:
						num2 = 0;
						break;
					case 352:
						num2 = 163;
						break;
					case 111:
						num2 = 72;
						break;
					case 234:
						num2 = 313;
						break;
					case 305:
						num2 = 284;
						break;
					case 318:
						num2 = 682;
						break;
					case 2:
						num2 = 312;
						break;
					case 468:
						num2 = 965;
						break;
					case 407:
						num2 = 683;
						break;
					case 393:
						num2 = 355;
						break;
					case 414:
						num2 = 176;
						break;
					case 312:
						num2 = 382;
						break;
					case 477:
						num2 = 80;
						break;
					case 112:
						num2 = 914;
						break;
					case 32:
						num2 = 687;
						break;
					case 396:
						num2 = 292;
						break;
					case 385:
						num2 = 930;
						break;
					case 139:
						num2 = 455;
						break;
					case 87:
						num2 = 768;
						break;
					case 101:
						num2 = 107;
						break;
					case 186:
						num2 = 545;
						break;
					case 455:
						num2 = 723;
						break;
					case 281:
						num2 = 543;
						break;
					case 251:
						num2 = 626;
						break;
					case 143:
						num2 = 763;
						break;
					case 207:
						num2 = 620;
						break;
					case 454:
						num2 = 954;
						break;
					case 75:
						num2 = 422;
						break;
					case 395:
						num2 = 700;
						break;
					case 388:
						num2 = 894;
						break;
					case 406:
						num2 = 126;
						break;
					case 438:
						num2 = 556;
						break;
					case 23:
						num2 = 191;
						break;
					case 49:
						num2 = 960;
						break;
					case 51:
						num2 = 574;
						break;
					case 466:
						num2 = 547;
						break;
					case 222:
						num2 = 372;
						break;
					case 216:
						num2 = 378;
						break;
					case 176:
						num2 = 748;
						break;
					case 187:
						num2 = 924;
						break;
					case 427:
						num2 = 114;
						break;
					case 321:
						num2 = 472;
						break;
					case 109:
						num2 = 456;
						break;
					case 270:
						num2 = 494;
						break;
					case 334:
						num2 = 812;
						break;
					case 190:
						num2 = 427;
						break;
					case 264:
						num2 = 667;
						break;
					case 370:
						num2 = 869;
						break;
					case 41:
						num2 = 110;
						break;
					case 298:
						num2 = 244;
						break;
					case 160:
						num2 = 387;
						break;
					case 217:
						num2 = 469;
						break;
					}
					continue;
				case 955:
					if (ᜁ.PropertyType.IsGenericType)
					{
						num2 = 357;
						continue;
					}
					num3 = 45;
					num4 = 19;
					num = 148;
					num2 = 154;
					continue;
				case 255:
					return;
				case 979:
					if (flag3)
					{
						num2 = 790;
						continue;
					}
					goto case 240;
				case 561:
					num2 = 966;
					continue;
				case 136:
					num = 358;
					num2 = 946;
					continue;
				case 184:
					num = 90;
					num2 = 693;
					continue;
				case 189:
					num = 50;
					num2 = 254;
					continue;
				case 144:
					num = 163;
					num2 = 715;
					continue;
				case 31:
					key = A_2.Trim();
					flag2 = ᜀ.ContainsKey(key);
					num3 = 6;
					num4 = 133;
					num = 313;
					num2 = 78;
					continue;
				case 199:
					num4 = 76;
					num = 134;
					num2 = 816;
					continue;
				case 800:
					num3 = 38;
					num4 = 63;
					num = 364;
					num2 = 23;
					continue;
				case 205:
					num4 = 60;
					num = 167;
					num2 = 976;
					continue;
				case 342:
					num = 110;
					num2 = 202;
					continue;
				case 357:
					num = 332;
					num2 = 461;
					continue;
				case 856:
					num = 470;
					num2 = 74;
					continue;
				case 920:
					num = 467;
					num2 = 96;
					continue;
				case 378:
					num4 = 101;
					num = 419;
					num2 = 709;
					continue;
				case 348:
					num = 44;
					num2 = 50;
					continue;
				case 722:
					if (!A_2.ToLower().Contains('b'))
					{
						num2 = 895;
						continue;
					}
					goto IL_4e05;
				case 492:
					num3 = 10;
					num4 = 196;
					num = 285;
					num2 = 330;
					continue;
				case 388:
					num3 = 57;
					num4 = 106;
					num = 51;
					num2 = 406;
					continue;
				case 703:
					if (flag4)
					{
						num2 = 856;
						continue;
					}
					num3 = 44;
					num4 = 31;
					num = 180;
					num2 = 766;
					continue;
				case 972:
					num4 = 15;
					num = 251;
					num2 = 4;
					continue;
				case 343:
					if (num8 != 10)
					{
						num2 = 348;
						continue;
					}
					dXFPoint.X = double.Parse(A_2);
					num3 = 43;
					num4 = 16;
					num = 278;
					num2 = 749;
					continue;
				case 861:
					num4 = 24;
					num = 111;
					num2 = 909;
					continue;
				case 57:
					num3 = 74;
					num4 = 111;
					num = 157;
					num2 = 130;
					continue;
				case 415:
					num = 53;
					num2 = 147;
					continue;
				case 895:
					num = 220;
					num2 = 477;
					continue;
				case 316:
					num4 = 94;
					num = 415;
					num2 = 470;
					continue;
				case 493:
					num = 56;
					num2 = 885;
					continue;
				case 761:
					num8 = A_1;
					num3 = 11;
					num4 = 6;
					num = 70;
					num2 = 315;
					continue;
				case 824:
					num3 = 78;
					num4 = 87;
					num = 73;
					num2 = 9;
					continue;
				case 269:
					num = 229;
					num2 = 26;
					continue;
				case 476:
					num = 244;
					num2 = 716;
					continue;
				case 398:
					num3 = 16;
					num4 = 20;
					num = 404;
					num2 = 507;
					continue;
				case 285:
					dXFPoint = (DXFPoint)ᜁ.GetValue(A_0.Header, null);
					flag5 = dXFPoint == null;
					num3 = 55;
					num4 = 134;
					num = 54;
					num2 = 698;
					continue;
				case 862:
					num3 = 71;
					num4 = 151;
					num = 472;
					num2 = 589;
					continue;
				case 429:
				case 746:
					num3 = 3;
					num4 = 203;
					num = 96;
					num2 = 568;
					continue;
				case 121:
					if (flag2)
					{
						num2 = 106;
						continue;
					}
					ᜁ = null;
					num3 = 27;
					num4 = 77;
					num = 300;
					num2 = 514;
					continue;
				case 452:
					num11 = 1;
					goto IL_4eea;
				case 785:
					num4 = 26;
					num = 301;
					num2 = 950;
					continue;
				case 35:
					num3 = 23;
					num4 = 206;
					num = 101;
					num2 = 13;
					continue;
				case 867:
					num3 = 31;
					num4 = 67;
					num = 326;
					num2 = 564;
					continue;
				case 279:
					num6++;
					num3 = 68;
					num4 = 157;
					num = 273;
					num2 = 944;
					continue;
				case 577:
					num = 216;
					num2 = 468;
					continue;
				case 334:
					num = 169;
					num2 = 690;
					continue;
				case 63:
					num3 = 65;
					num4 = 85;
					num = 348;
					num2 = 219;
					continue;
				case 790:
					num = 144;
					num2 = 991;
					continue;
				case 362:
					num4 = 92;
					num = 207;
					num2 = 138;
					continue;
				case 624:
					num = 339;
					num2 = 609;
					continue;
				case 403:
					num3 = 61;
					num4 = 30;
					num = 67;
					num2 = 101;
					continue;
				case 377:
					flag12 = A_1 == 9;
					num3 = 46;
					num4 = 177;
					num = 478;
					num2 = 546;
					continue;
				case 165:
					if (flag15)
					{
						num2 = 144;
						continue;
					}
					num10 = int.Parse(A_2, NumberStyles.Any);
					num3 = 49;
					num4 = 119;
					num = 410;
					num2 = 411;
					continue;
				case 76:
					num3 = 52;
					num4 = 64;
					num = 453;
					num2 = 576;
					continue;
				case 41:
					num3 = 89;
					num4 = 172;
					num = 34;
					num2 = 934;
					continue;
				case 502:
					num3 = 90;
					num4 = 65;
					num = 438;
					num2 = 649;
					continue;
				case 95:
					num = 427;
					num2 = 71;
					continue;
				case 32:
					dXFPoint = new DXFPoint();
					ᜁ.SetValue(A_0.Header, dXFPoint, null);
					num3 = 88;
					num4 = 0;
					num = 206;
					num2 = 903;
					continue;
				case 142:
					num4 = 71;
					num = 246;
					num2 = 865;
					continue;
				case 224:
					num3 = 56;
					num4 = 41;
					num = 321;
					num2 = 90;
					continue;
				case 658:
					num3 = 12;
					num4 = 212;
					num = 370;
					num2 = 973;
					continue;
				case 240:
				case 281:
				case 457:
					num3 = 37;
					num4 = 45;
					num = 468;
					num2 = 391;
					continue;
				case 171:
					num3 = 79;
					num4 = 95;
					num = 93;
					num2 = 583;
					continue;
				case 222:
					num12 = (propertyInfo.CanRead ? 1 : 0);
					goto IL_58ff;
				case 706:
					num = 203;
					num2 = 131;
					continue;
				case 438:
					num = 429;
					num2 = 782;
					continue;
				case 843:
					num = 103;
					num2 = 854;
					continue;
				case 340:
					if (!flag6)
					{
						flag10 = type2.Equals(typeof(double));
						num3 = 62;
						num4 = 86;
						num = 46;
						num2 = 322;
					}
					else
					{
						num2 = 438;
					}
					continue;
				case 788:
					num4 = 46;
					num = 456;
					num2 = 86;
					continue;
				case 208:
				case 386:
					num3 = 30;
					num4 = 213;
					num = 333;
					num2 = 434;
					continue;
				case 897:
					num3 = 41;
					num4 = 10;
					num = 165;
					num2 = 755;
					continue;
				case 168:
					if (flag11)
					{
						num2 = 334;
						continue;
					}
					ᜁ.SetValue(A_0.Header, false, null);
					num3 = 19;
					num4 = 149;
					num = 448;
					num2 = 508;
					continue;
				case 419:
				case 601:
				case 638:
				case 855:
					num3 = 35;
					num4 = 202;
					num = 239;
					num2 = 25;
					continue;
				case 876:
					num4 = 40;
					num = 274;
					num2 = 520;
					continue;
				case 639:
					num3 = 60;
					num4 = 93;
					num = 392;
					num2 = 16;
					continue;
				case 249:
					num4 = 62;
					num = 397;
					num2 = 283;
					continue;
				case 483:
					if (flag14)
					{
						num2 = 370;
						continue;
					}
					goto case 279;
				case 126:
				case 892:
					num3 = 72;
					num4 = 35;
					num = 59;
					num2 = 650;
					continue;
				case 919:
					num4 = 113;
					num = 455;
					num2 = 127;
					continue;
				case 834:
					num12 = 0;
					goto IL_58ff;
				case 633:
					if (flag12)
					{
						num2 = 493;
						continue;
					}
					flag13 = ᜁ != null;
					num3 = 54;
					num4 = 83;
					num = 405;
					num2 = 379;
					continue;
				case 18:
					if (flag8)
					{
						num2 = 189;
						continue;
					}
					goto case 377;
				case 803:
					flag11 = new int?(int.Parse(A_2)) != 0;
					num3 = 82;
					num4 = 82;
					num = 263;
					num2 = 597;
					continue;
				case 770:
					if (!A_2.ToLower().Contains('e'))
					{
						num2 = 624;
						continue;
					}
					goto IL_4e05;
				case 210:
					num3 = 36;
					num4 = 84;
					num = 305;
					num2 = 701;
					continue;
				case 0:
				case 5:
				case 12:
				case 33:
				case 39:
				case 46:
				case 49:
				case 65:
				case 73:
				case 89:
				case 91:
				case 97:
				case 103:
				case 104:
				case 137:
				case 143:
				case 160:
				case 162:
				case 174:
				case 176:
				case 177:
				case 209:
				case 215:
				case 218:
				case 226:
				case 250:
				case 251:
				case 259:
				case 267:
				case 307:
				case 308:
				case 313:
				case 324:
				case 332:
				case 339:
				case 387:
				case 401:
				case 412:
				case 421:
				case 426:
				case 445:
				case 453:
				case 456:
				case 463:
				case 466:
				case 480:
				case 516:
				case 551:
				case 560:
				case 562:
				case 575:
				case 581:
				case 584:
				case 606:
				case 618:
				case 631:
				case 652:
				case 665:
				case 667:
				case 675:
				case 679:
				case 680:
				case 682:
				case 685:
				case 686:
				case 732:
				case 738:
				case 773:
				case 783:
				case 808:
				case 809:
				case 811:
				case 828:
				case 863:
				case 887:
				case 913:
				case 917:
				case 924:
				case 926:
				case 927:
				case 929:
				case 930:
				case 947:
				case 949:
				case 963:
				case 975:
				case 977:
				case 980:
				case 985:
				case 989:
				case 998:
				case 999:
					num4 = 56;
					num = 63;
					num2 = 550;
					continue;
				case 789:
					num3 = 15;
					num4 = 140;
					num = 416;
					num2 = 898;
					continue;
				case 586:
					if (!flag10)
					{
						flag7 = type2.Equals(typeof(bool));
						num3 = 34;
						num4 = 180;
						num = 395;
						num2 = 553;
					}
					else
					{
						num2 = 342;
					}
					continue;
				case 20:
				case 672:
				case 739:
				case 763:
					num3 = 5;
					num4 = 215;
					num = 458;
					num2 = 823;
					continue;
				case 125:
				case 323:
					num3 = 0;
					num4 = 170;
					num = 260;
					num2 = 540;
					continue;
				case 232:
					num4 = 100;
					num = 141;
					num2 = 728;
					continue;
				case 233:
					num3 = 39;
					num4 = 4;
					num = 466;
					num2 = 60;
					continue;
				case 244:
					ᜁ.SetValue(A_0.Header, A_2, null);
					num3 = 91;
					num4 = 208;
					num = 204;
					num2 = 542;
					continue;
				case 327:
					ᜁ.SetValue(A_0.Header, true, null);
					num3 = 48;
					num4 = 110;
					num = 217;
					num2 = 223;
					continue;
				case 460:
					num10 = int.Parse(A_2, NumberStyles.HexNumber);
					num3 = 40;
					num4 = 21;
					num = 425;
					num2 = 437;
					continue;
				case 287:
					num = 42;
					num2 = 676;
					continue;
				case 718:
					switch (num4)
					{
					case 0:
						break;
					default:
						num2 = 918;
						continue;
					}
					goto case 136;
				case 918:
					num = 452;
					num2 = 535;
					continue;
				case 414:
					num4 = 209;
					num = 41;
					num2 = 655;
					continue;
				case 886:
					num3 = 80;
					num4 = 161;
					num = 365;
					num2 = 367;
					continue;
				case 844:
					num3 = 14;
					num4 = 89;
					num = 256;
					num2 = 458;
					continue;
				case 206:
					switch (num3)
					{
					default:
						num2 = 706;
						continue;
					case 0:
						break;
					}
					goto case 988;
				case 481:
					num4 = 11;
					num = 9;
					num2 = 294;
					continue;
				case 325:
				case 355:
					num4 = 17;
					num = 282;
					num2 = 146;
					continue;
				case 286:
					num3 = 9;
					num4 = 146;
					num = 81;
					num2 = 974;
					continue;
				case 359:
					num = 336;
					num2 = 747;
					continue;
				case 197:
					if (num8 == 20)
					{
						dXFPoint.Y = double.Parse(A_2);
						num3 = 51;
						num4 = 3;
						num = 0;
						num2 = 530;
					}
					else
					{
						num2 = 95;
					}
					continue;
				case 555:
					if (true)
					{
						num2 = 293;
						continue;
					}
					goto case 325;
				case 441:
					if (true)
					{
						num2 = 444;
						continue;
					}
					goto case 404;
				case 668:
					num3 = 69;
					num4 = 118;
					num = 113;
					num2 = 166;
					continue;
				case 448:
					num11 = (A_2.ToLower().Contains('f') ? 1 : 0);
					goto IL_4eea;
				case 786:
					num4 = 199;
					num = 82;
					num2 = 485;
					continue;
				case 988:
					num4 = 80;
					num = 19;
					num2 = 525;
					continue;
				case 744:
					num4 = 34;
					num = 236;
					num2 = 231;
					continue;
				case 293:
					num = 271;
					num2 = 36;
					continue;
				case 446:
					num4 = 79;
					num = 205;
					num2 = 925;
					continue;
				case 242:
				case 771:
					ᜁ.SetValue(A_0.Header, num10, null);
					num3 = 47;
					num4 = 216;
					num = 86;
					num2 = 301;
					continue;
				case 3:
				case 19:
				case 27:
				case 48:
				case 55:
				case 58:
				case 61:
				case 62:
				case 66:
				case 67:
				case 72:
				case 80:
				case 92:
				case 93:
				case 99:
				case 107:
				case 108:
				case 110:
				case 112:
				case 113:
				case 116:
				case 129:
				case 155:
				case 156:
				case 164:
				case 169:
				case 172:
				case 180:
				case 188:
				case 190:
				case 191:
				case 198:
				case 200:
				case 201:
				case 204:
				case 213:
				case 216:
				case 220:
				case 221:
				case 234:
				case 235:
				case 237:
				case 243:
				case 247:
				case 252:
				case 261:
				case 262:
				case 266:
				case 268:
				case 274:
				case 278:
				case 284:
				case 295:
				case 297:
				case 303:
				case 304:
				case 305:
				case 326:
				case 338:
				case 346:
				case 349:
				case 351:
				case 354:
				case 364:
				case 365:
				case 373:
				case 374:
				case 375:
				case 376:
				case 380:
				case 383:
				case 384:
				case 385:
				case 390:
				case 392:
				case 394:
				case 405:
				case 416:
				case 417:
				case 422:
				case 427:
				case 430:
				case 435:
				case 436:
				case 451:
				case 455:
				case 465:
				case 469:
				case 471:
				case 472:
				case 475:
				case 488:
				case 489:
				case 490:
				case 494:
				case 495:
				case 496:
				case 497:
				case 498:
				case 499:
				case 504:
				case 505:
				case 513:
				case 515:
				case 517:
				case 521:
				case 527:
				case 529:
				case 534:
				case 543:
				case 545:
				case 547:
				case 556:
				case 557:
				case 566:
				case 573:
				case 574:
				case 587:
				case 588:
				case 592:
				case 594:
				case 599:
				case 602:
				case 604:
				case 611:
				case 613:
				case 614:
				case 615:
				case 620:
				case 626:
				case 630:
				case 634:
				case 636:
				case 637:
				case 640:
				case 646:
				case 651:
				case 653:
				case 657:
				case 660:
				case 662:
				case 664:
				case 671:
				case 673:
				case 677:
				case 678:
				case 681:
				case 683:
				case 687:
				case 689:
				case 691:
				case 692:
				case 697:
				case 700:
				case 702:
				case 707:
				case 708:
				case 720:
				case 721:
				case 723:
				case 726:
				case 741:
				case 742:
				case 752:
				case 758:
				case 759:
				case 762:
				case 764:
				case 767:
				case 776:
				case 779:
				case 781:
				case 784:
				case 792:
				case 797:
				case 798:
				case 801:
				case 804:
				case 810:
				case 813:
				case 817:
				case 818:
				case 821:
				case 825:
				case 826:
				case 832:
				case 833:
				case 835:
				case 837:
				case 839:
				case 847:
				case 851:
				case 859:
				case 869:
				case 874:
				case 880:
				case 891:
				case 894:
				case 900:
				case 901:
				case 907:
				case 910:
				case 928:
				case 931:
				case 933:
				case 937:
				case 951:
				case 953:
				case 954:
				case 956:
				case 959:
				case 961:
				case 964:
				case 965:
				case 968:
				case 983:
				case 992:
				case 993:
				case 994:
				case 995:
					num = 286;
					num2 = 82;
					continue;
				case 98:
					num = 423;
					num2 = 358;
					continue;
				case 870:
					num3 = 87;
					num4 = 2;
					num = 361;
					num2 = 149;
					continue;
				case 329:
				case 987:
					flag8 = ᜀ.Count == 0;
					num3 = 77;
					num4 = 163;
					num = 394;
					num2 = 503;
					continue;
				case 310:
					num = 461;
					num2 = 642;
					continue;
				case 831:
					if (!flag7)
					{
						isEnum = type2.IsEnum;
						num3 = 28;
						num4 = 181;
						num = 254;
						num2 = 857;
					}
					else
					{
						num2 = 523;
					}
					continue;
				case 939:
					num4 = 55;
					num = 320;
					num2 = 904;
					continue;
				case 382:
				{
					object value = Enum.Parse(type2, A_2);
					ᜁ.SetValue(A_0.Header, value, null);
					num3 = 7;
					num4 = 43;
					num = 17;
					num2 = 622;
					continue;
				}
				case 902:
					switch (num3)
					{
					case 38:
						num4 = 153;
						num = 3;
						num2 = 135;
						break;
					case 51:
						num4 = 32;
						num = 183;
						num2 = 11;
						break;
					case 32:
						num4 = 97;
						num = 55;
						num2 = 877;
						break;
					case 10:
						num4 = 136;
						num = 27;
						num2 = 361;
						break;
					case 8:
						num4 = 96;
						num = 411;
						num2 = 510;
						break;
					case 74:
						num4 = 173;
						num = 212;
						num2 = 396;
						break;
					case 46:
						num4 = 200;
						num = 386;
						num2 = 710;
						break;
					case 2:
						num4 = 193;
						num = 20;
						num2 = 628;
						break;
					case 61:
						num4 = 8;
						num = 275;
						num2 = 428;
						break;
					case 18:
						num4 = 73;
						num = 105;
						num2 = 984;
						break;
					case 71:
						num4 = 115;
						num = 302;
						num2 = 519;
						break;
					case 58:
						num4 = 105;
						num = 122;
						num2 = 34;
						break;
					case 22:
						num4 = 124;
						num = 347;
						num2 = 464;
						break;
					case 42:
						num4 = 66;
						num = 437;
						num2 = 775;
						break;
					case 79:
						num4 = 44;
						num = 356;
						num2 = 539;
						break;
					case 66:
						num4 = 54;
						num = 89;
						num2 = 754;
						break;
					case 12:
						num4 = 207;
						num = 445;
						num2 = 625;
						break;
					case 69:
						num4 = 104;
						num = 10;
						num2 = 841;
						break;
					case 59:
						num4 = 156;
						num = 28;
						num2 = 381;
						break;
					case 87:
						num4 = 5;
						num = 186;
						num2 = 277;
						break;
					case 0:
						num4 = 205;
						num = 30;
						num2 = 363;
						break;
					case 35:
						num4 = 187;
						num = 66;
						num2 = 526;
						break;
					case 67:
						num4 = 192;
						num = 36;
						num2 = 70;
						break;
					case 91:
						num4 = 214;
						num = 351;
						num2 = 314;
						break;
					case 75:
						num4 = 184;
						num = 384;
						num2 = 94;
						break;
					case 7:
						num4 = 23;
						num = 196;
						num2 = 957;
						break;
					case 76:
						num4 = 191;
						num = 228;
						num2 = 185;
						break;
					case 5:
						num4 = 194;
						num = 170;
						num2 = 889;
						break;
					case 89:
						num4 = 204;
						num = 346;
						num2 = 111;
						break;
					case 27:
						num4 = 174;
						num = 354;
						num2 = 118;
						break;
					case 14:
						num4 = 147;
						num = 454;
						num2 = 582;
						break;
					case 39:
						num4 = 22;
						num = 344;
						num2 = 578;
						break;
					case 65:
						num4 = 131;
						num = 88;
						num2 = 195;
						break;
					case 19:
						num4 = 72;
						num = 311;
						num2 = 848;
						break;
					case 11:
						num4 = 57;
						num = 399;
						num2 = 711;
						break;
					case 90:
						num4 = 142;
						num = 424;
						num2 = 911;
						break;
					case 70:
						num4 = 143;
						num = 340;
						num2 = 75;
						break;
					case 28:
						num4 = 135;
						num = 188;
						num2 = 245;
						break;
					case 3:
						num4 = 29;
						num = 381;
						num2 = 794;
						break;
					case 64:
						num4 = 148;
						num = 262;
						num2 = 528;
						break;
					case 43:
						num4 = 129;
						num = 1;
						num2 = 28;
						break;
					case 84:
						num4 = 70;
						num = 441;
						num2 = 128;
						break;
					case 13:
						num4 = 139;
						num = 315;
						num2 = 605;
						break;
					case 20:
						num4 = 108;
						num = 291;
						num2 = 402;
						break;
					case 54:
						num4 = 188;
						num = 442;
						num2 = 45;
						break;
					case 48:
						num4 = 9;
						num = 94;
						num2 = 14;
						break;
					case 55:
						num4 = 27;
						num = 25;
						num2 = 538;
						break;
					case 17:
						num4 = 38;
						num = 121;
						num2 = 629;
						break;
					case 88:
						num4 = 37;
						num = 426;
						num2 = 132;
						break;
					case 31:
						num4 = 169;
						num = 153;
						num2 = 123;
						break;
					case 72:
						num4 = 195;
						num = 114;
						num2 = 486;
						break;
					case 44:
						num4 = 49;
						num = 335;
						num2 = 531;
						break;
					case 6:
						num4 = 33;
						num = 324;
						num2 = 59;
						break;
					case 63:
						num4 = 167;
						num = 327;
						num2 = 42;
						break;
					case 34:
						num4 = 59;
						num2 = 441;
						break;
					case 77:
						num4 = 189;
						num = 259;
						num2 = 967;
						break;
					case 78:
						num4 = 109;
						num = 151;
						num2 = 333;
						break;
					case 53:
						num4 = 186;
						num = 476;
						num2 = 729;
						break;
					case 30:
						num4 = 160;
						num = 276;
						num2 = 117;
						break;
					case 23:
						num4 = 138;
						num = 288;
						num2 = 15;
						break;
					case 36:
						num4 = 12;
						num = 106;
						num2 = 743;
						break;
					case 21:
						num4 = 48;
						num = 158;
						num2 = 109;
						break;
					case 16:
						num4 = 1;
						num = 174;
						num2 = 787;
						break;
					default:
						num2 = 139;
						break;
					case 73:
						num4 = 175;
						num = 115;
						num2 = 207;
						break;
					case 45:
						num4 = 98;
						num = 198;
						num2 = 881;
						break;
					case 80:
						num4 = 190;
						num = 462;
						num2 = 337;
						break;
					case 68:
						num4 = 162;
						num = 166;
						num2 = 212;
						break;
					case 1:
						num4 = 164;
						num = 215;
						num2 = 893;
						break;
					case 29:
						num4 = 36;
						num = 338;
						num2 = 105;
						break;
					case 26:
						num4 = 185;
						num = 62;
						num2 = 632;
						break;
					case 60:
						num4 = 91;
						num = 211;
						num2 = 227;
						break;
					case 49:
						num4 = 39;
						num = 92;
						num2 = 88;
						break;
					case 15:
						num4 = 125;
						num = 119;
						num2 = 941;
						break;
					case 86:
						num4 = 198;
						num = 22;
						num2 = 815;
						break;
					case 9:
						num4 = 121;
						num = 13;
						num2 = 567;
						break;
					case 62:
						num4 = 117;
						num = 127;
						num2 = 30;
						break;
					case 25:
						num4 = 102;
						num = 477;
						num2 = 368;
						break;
					case 37:
						num4 = 123;
						num = 281;
						num2 = 501;
						break;
					case 33:
						num4 = 127;
						num = 444;
						num2 = 612;
						break;
					case 41:
						num4 = 61;
						num = 310;
						num2 = 621;
						break;
					case 52:
						num4 = 152;
						num = 388;
						num2 = 22;
						break;
					case 85:
						num4 = 141;
						num = 460;
						num2 = 669;
						break;
					case 82:
						num4 = 53;
						num = 149;
						num2 = 228;
						break;
					case 50:
						num4 = 58;
						num = 257;
						num2 = 474;
						break;
					case 57:
						num4 = 171;
						num = 457;
						num2 = 872;
						break;
					case 24:
						num4 = 154;
						num = 164;
						num2 = 431;
						break;
					case 56:
						num4 = 166;
						num = 363;
						num2 = 644;
						break;
					case 4:
						num4 = 116;
						num = 223;
						num2 = 740;
						break;
					case 47:
						num4 = 52;
						num = 268;
						num2 = 151;
						break;
					case 83:
						num4 = 201;
						num = 99;
						num2 = 986;
						break;
					case 81:
						num4 = 182;
						num = 139;
						num2 = 275;
						break;
					case 40:
						num4 = 18;
						num = 270;
						num2 = 548;
						break;
					}
					continue;
				case 617:
					num3 = 63;
					num4 = 219;
					num = 322;
					num2 = 181;
					continue;
				case 389:
					num = 428;
					num2 = 40;
					continue;
				case 853:
					num3 = 33;
					num4 = 130;
					num = 210;
					num2 = 345;
					continue;
				case 921:
					num3 = 0;
					num4 = 103;
					num = 247;
					num2 = 440;
					continue;
				case 467:
				{
					object[] customAttributes = propertyInfo.GetCustomAttributes(inherit: true);
					array = customAttributes;
					num9 = 0;
					num3 = 83;
					num4 = 179;
					num = 138;
					num2 = 802;
					continue;
				}
				case 102:
					num4 = 217;
					num = 76;
					num2 = 532;
					continue;
				case 829:
					num3 = 29;
					num4 = 78;
					num = 297;
					num2 = 84;
					continue;
				case 423:
					num4 = 126;
					num = 154;
					num2 = 541;
					continue;
				case 948:
					num3 = 81;
					num4 = 42;
					num = 75;
					num2 = 982;
					continue;
				case 85:
					num4 = 122;
					num = 235;
					num2 = 996;
					continue;
				case 506:
					if (num6 < properties.Length)
					{
						propertyInfo = properties[num6];
						num3 = 67;
						num4 = 137;
						num = 69;
						num2 = 793;
					}
					else
					{
						num2 = 389;
					}
					continue;
				case 120:
					type2 = ᜁ.PropertyType.GetGenericArguments()[0];
					flag6 = type2.Equals(typeof(int));
					num3 = 84;
					num4 = 81;
					num = 14;
					num2 = 569;
					continue;
				case 694:
					num4 = 7;
					num = 431;
					num2 = 302;
					continue;
				case 484:
					if (flag5)
					{
						num2 = 310;
						continue;
					}
					goto case 761;
				case 717:
					num3 = 73;
					num4 = 197;
					num = 463;
					num2 = 64;
					continue;
				case 812:
					num3 = 2;
					num4 = 47;
					num = 131;
					num2 = 407;
					continue;
				case 906:
					num4 = 183;
					num = 401;
					num2 = 263;
					continue;
				case 175:
					num3 = 8;
					num4 = 155;
					num = 181;
					num2 = 608;
					continue;
				case 140:
					num3 = 17;
					num4 = 178;
					num = 277;
					num2 = 10;
					continue;
				case 17:
					ᜀ[obj.ᜀ] = propertyInfo;
					num3 = 53;
					num4 = 114;
					num = 407;
					num2 = 695;
					continue;
				case 122:
					num3 = 58;
					num4 = 25;
					num = 309;
					num2 = 44;
					continue;
				case 734:
					num4 = 51;
					num = 78;
					num2 = 366;
					continue;
				case 145:
					num3 = 70;
					num4 = 28;
					num = 303;
					num2 = 730;
					continue;
				case 523:
					num = 352;
					num2 = 820;
					continue;
				case 616:
					num9++;
					num3 = 13;
					num = 29;
					num2 = 100;
					continue;
				case 163:
					num4 = 176;
					num = 308;
					num2 = 610;
					continue;
				case 51:
					num = 446;
					num2 = 318;
					continue;
				case 724:
					flag4 = ᜁ.PropertyType.Equals(typeof(string));
					num3 = 59;
					num4 = 14;
					num = 224;
					num2 = 990;
					continue;
				case 705:
				case 725:
					num3 = 75;
					num4 = 159;
					num = 473;
					num2 = 596;
					continue;
				case 500:
					num2 = 570;
					continue;
				case 312:
					if (num8 == 30)
					{
						dXFPoint.Z = double.Parse(A_2);
						num3 = 32;
						num4 = 69;
						num = 391;
						num2 = 194;
					}
					else
					{
						num2 = 359;
					}
					continue;
				case 873:
				{
					double? num7 = double.Parse(A_2);
					ᜁ.SetValue(A_0.Header, num7, null);
					num3 = 76;
					num4 = 132;
					num = 342;
					num2 = 331;
					continue;
				}
				case 914:
					if (!A_2.ToLower().Contains('a'))
					{
						num2 = 843;
						continue;
					}
					goto IL_4e05;
				case 292:
					if (propertyInfo.CanWrite)
					{
						num2 = 476;
						continue;
					}
					num3 = 66;
					num4 = 158;
					num = 375;
					num2 = 449;
					continue;
				case 54:
					num4 = 107;
					num = 357;
					num2 = 908;
					continue;
				case 768:
					if (!A_2.ToLower().Contains('d'))
					{
						num2 = 577;
						continue;
					}
					goto IL_4e05;
				case 814:
				{
					Type type = A_0.Header.GetType();
					properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public);
					num6 = 0;
					num3 = 21;
					num4 = 50;
					num = 412;
					num2 = 864;
					continue;
				}
				case 487:
				case 570:
					num4 = 0;
					num = 469;
					num2 = 182;
					continue;
				case 960:
					if (!A_2.ToLower().Contains('c'))
					{
						num2 = 287;
						continue;
					}
					goto IL_4e05;
				case 114:
					num4 = 99;
					num = 238;
					num2 = 158;
					continue;
				case 372:
					if (flag)
					{
						num2 = 184;
						continue;
					}
					goto case 616;
				case 748:
					num5 = (ᜁ.PropertyType.GetGenericTypeDefinition().Equals(typeof(Nullable<>)) ? 1 : 0);
					goto IL_1a1d;
				case 674:
					num4 = 165;
					num = 132;
					num2 = 981;
					continue;
				case 751:
					{
						num3 = 1;
						num4 = 211;
						num = 306;
						num2 = 969;
						continue;
					}
					IL_58ff:
					flag14 = (byte)num12 != 0;
					num3 = 25;
					num4 = 145;
					num = 23;
					num2 = 187;
					continue;
					IL_4eea:
					flag15 = (byte)num11 != 0;
					num3 = 86;
					num4 = 88;
					num = 32;
					num2 = 425;
					continue;
					IL_1a1d:
					flag9 = (byte)num5 != 0;
					num3 = 26;
					num4 = 218;
					num = 390;
					num2 = 347;
					continue;
					IL_4e05:
					num3 = 24;
					num4 = 112;
					num = 417;
					num2 = 320;
					continue;
				}
				break;
			}
		}
	}
}
