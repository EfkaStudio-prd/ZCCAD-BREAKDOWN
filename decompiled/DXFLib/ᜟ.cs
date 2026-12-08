using System;
using System.Runtime.CompilerServices;
using DXFLib;

internal class ᜟ : ᜣ
{
	private DXFLineTypeRecord ᜀ;

	private DXFLineTypeRecord.LineTypeElement ᜁ;

	[SpecialName]
	protected override DXFRecord _1719()
	{
		return ᜀ;
	}

	protected override void _171A(DXFDocument A_0)
	{
		int num = 21;
		int num3 = default;
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			case 31:
				if (true)
				{
					num = 19;
					continue;
				}
				goto case 14;
			case 3:
			case 4:
			case 6:
			case 7:
			case 8:
			case 9:
			case 10:
			case 13:
			case 20:
			case 24:
			case 26:
			case 32:
				num = 15;
				continue;
			case 15:
				num = num3 switch
				{
					7 => 31, 
					9 => 33, 
					4 => 18, 
					8 => 30, 
					12 => 29, 
					10 => 22, 
					1 => 16, 
					11 => 0, 
					0 => 34, 
					5 => 23, 
					3 => 14, 
					2 => 28, 
					6 => 27, 
					_ => 5, 
				};
				continue;
			case 18:
				switch (num2)
				{
				case 0:
					num3 = 8;
					num = 3;
					break;
				default:
					num = 17;
					break;
				case 2:
					num3 = 9;
					num = 4;
					break;
				case 1:
					num3 = 5;
					num = 8;
					break;
				}
				continue;
			case 16:
				num2 = 2;
				num3 = 11;
				num = 12;
				continue;
			case 12:
				if (1 == 0)
				{
				}
				goto case 3;
			case 27:
			case 30:
				num = 25;
				continue;
			case 25:
				if (true)
				{
					num = 2;
					continue;
				}
				goto case 1;
			case 1:
			case 2:
				num3 = 7;
				num = 9;
				continue;
			case 0:
			case 22:
			case 29:
				num3 = 4;
				num = 26;
				continue;
			case 34:
				if (true)
				{
					num = 11;
					continue;
				}
				break;
			case 14:
			case 28:
				num3 = 0;
				num = 24;
				continue;
			case 11:
				num3 = 1;
				num = 7;
				continue;
			case 19:
				num3 = 2;
				num = 20;
				continue;
			case 17:
				num3 = 6;
				num = 32;
				continue;
			default:
				num2 = 0;
				num3 = 12;
				num = 6;
				continue;
			case 23:
			case 33:
				break;
			}
			break;
		}
		ᜀ = new DXFLineTypeRecord();
		A_0.Tables.LineTypes.Add(ᜀ);
	}

	public override void _171B(DXFDocument A_0, int A_1, string A_2)
	{
		switch (0)
		{
		}
		int num4 = default;
		int num5 = default;
		int num3 = default;
		while (true)
		{
			int num = 0;
			int num2 = 94;
			while (true)
			{
				switch (num2)
				{
				case 94:
					switch (num)
					{
					default:
						num2 = 240;
						continue;
					case 0:
						break;
					}
					goto case 240;
				case 52:
					num4 = 1;
					num5 = 44;
					num = 42;
					num2 = 207;
					continue;
				case 215:
					return;
				case 238:
					if (num3 != 2)
					{
						num2 = 17;
						continue;
					}
					ᜀ.LineTypeName = A_2;
					num4 = 28;
					num5 = 0;
					num = 64;
					num2 = 216;
					continue;
				case 240:
					num2 = 172;
					continue;
				case 274:
					switch (num3)
					{
					default:
						num2 = 329;
						break;
					case 49:
						ᜁ = new DXFLineTypeRecord.LineTypeElement();
						ᜀ.Elements.Add(ᜁ);
						ᜁ.Length = double.Parse(A_2);
						num4 = 33;
						num5 = 5;
						num = 57;
						num2 = 356;
						break;
					case 46:
						ᜁ.Scalings.Add(double.Parse(A_2));
						num4 = 18;
						num5 = 30;
						num = 114;
						num2 = 201;
						break;
					case 45:
						ᜁ.YOffsets.Add(double.Parse(A_2));
						num4 = 13;
						num5 = 23;
						num = 110;
						num2 = 165;
						break;
					case 44:
						ᜁ.XOffsets.Add(double.Parse(A_2));
						num4 = 7;
						num5 = 16;
						num = 25;
						num2 = 331;
						break;
					case 40:
						ᜀ.PatternLength = double.Parse(A_2);
						num4 = 22;
						num5 = 2;
						num = 75;
						num2 = 39;
						break;
					case 50:
						ᜁ.Rotation = double.Parse(A_2);
						num4 = 9;
						num5 = 51;
						num = 20;
						num2 = 318;
						break;
					case 41:
					case 42:
					case 43:
					case 47:
					case 48:
						return;
					}
					continue;
				case 323:
					num = 88;
					num2 = 333;
					continue;
				case 104:
					num4 = 26;
					num5 = 67;
					num = 12;
					num2 = 85;
					continue;
				case 15:
					num4 = 30;
					num5 = 39;
					num = 142;
					num2 = 108;
					continue;
				case 17:
					num = 123;
					num2 = 303;
					continue;
				case 237:
					num4 = 23;
					num5 = 14;
					num = 59;
					num2 = 142;
					continue;
				case 156:
				case 253:
					num = 21;
					num2 = 247;
					continue;
				case 55:
					num5 = 31;
					num = 71;
					num2 = 60;
					continue;
				case 329:
					num = 80;
					num2 = 203;
					continue;
				case 280:
					return;
				case 64:
					return;
				case 325:
					return;
				case 29:
					num5 = 58;
					num = 13;
					num2 = 261;
					continue;
				case 330:
					if (num3 == 9)
					{
						ᜁ.Text = A_2;
						num4 = 16;
						num5 = 36;
						num = 97;
						num2 = 255;
					}
					else
					{
						num2 = 270;
					}
					continue;
				case 270:
					num = 120;
					num2 = 170;
					continue;
				case 4:
					return;
				case 77:
					num5 = 71;
					num = 0;
					num2 = 222;
					continue;
				case 298:
					num4 = 27;
					num5 = 55;
					num = 125;
					num2 = 268;
					continue;
				case 80:
					return;
				case 151:
					num4 = 32;
					num5 = 10;
					num = 168;
					num2 = 228;
					continue;
				case 9:
					return;
				case 360:
					num4 = 14;
					num5 = 64;
					num = 37;
					num2 = 204;
					continue;
				case 276:
					num4 = 15;
					num5 = 72;
					num = 3;
					num2 = 150;
					continue;
				case 33:
					num = 129;
					num2 = 116;
					continue;
				case 27:
					return;
				case 275:
					if (0 == 0)
					{
						goto case 55;
					}
					goto case 117;
				case 310:
					return;
				case 243:
					num = 143;
					num2 = 340;
					continue;
				case 296:
					return;
				case 171:
					switch (num4)
					{
					case 19:
						num5 = 41;
						num = 127;
						num2 = 212;
						break;
					case 31:
						num5 = 27;
						num = 101;
						num2 = 43;
						break;
					case 26:
						num5 = 33;
						num = 106;
						num2 = 177;
						break;
					case 25:
						num5 = 28;
						num = 91;
						num2 = 133;
						break;
					case 30:
						num5 = 13;
						num = 43;
						num2 = 22;
						break;
					case 17:
						num5 = 21;
						num = 124;
						num2 = 352;
						break;
					case 0:
						num5 = 79;
						num = 130;
						num2 = 73;
						break;
					default:
						num2 = 353;
						break;
					case 7:
						num5 = 3;
						num = 128;
						num2 = 120;
						break;
					case 29:
						num5 = 76;
						num = 74;
						num2 = 289;
						break;
					case 16:
						num5 = 70;
						num = 26;
						num2 = 35;
						break;
					case 3:
						num5 = 40;
						num = 35;
						num2 = 145;
						break;
					case 13:
						num5 = 61;
						num = 102;
						num2 = 162;
						break;
					case 20:
						num5 = 80;
						num = 147;
						num2 = 157;
						break;
					case 2:
						num5 = 47;
						num = 63;
						num2 = 210;
						break;
					case 4:
						num5 = 65;
						num = 122;
						num2 = 54;
						break;
					case 14:
						num5 = 49;
						num = 62;
						num2 = 65;
						break;
					case 12:
						num5 = 15;
						num = 169;
						num2 = 56;
						break;
					case 11:
						num5 = 68;
						num = 176;
						num2 = 31;
						break;
					case 1:
						num5 = 37;
						num = 81;
						num2 = 307;
						break;
					case 22:
						num5 = 73;
						num = 92;
						num2 = 118;
						break;
					case 23:
						num5 = 34;
						num = 82;
						num2 = 88;
						break;
					case 8:
						num5 = 42;
						num = 7;
						num2 = 174;
						break;
					case 15:
						num5 = 18;
						num = 166;
						num2 = 316;
						break;
					case 32:
						num5 = 9;
						num = 5;
						num2 = 324;
						break;
					case 27:
						num5 = 8;
						num = 8;
						num2 = 180;
						break;
					case 5:
						num5 = 75;
						num = 14;
						num2 = 283;
						break;
					case 28:
						num5 = 6;
						num = 34;
						num2 = 214;
						break;
					case 33:
						num5 = 17;
						num = 41;
						num2 = 134;
						break;
					case 9:
						num5 = 12;
						num = 149;
						num2 = 124;
						break;
					case 24:
						num5 = 78;
						num = 137;
						num2 = 87;
						break;
					case 10:
						num5 = 74;
						num = 170;
						num2 = 168;
						break;
					case 6:
						num5 = 45;
						num = 30;
						num2 = 273;
						break;
					case 21:
						num5 = 46;
						num = 145;
						num2 = 344;
						break;
					case 18:
						num5 = 62;
						num = 68;
						num2 = 139;
						break;
					}
					continue;
				case 149:
					num4 = 8;
					num5 = 63;
					num = 100;
					num2 = 182;
					continue;
				case 26:
					if (num3 > 9)
					{
						num4 = 20;
						num5 = 20;
						num = 52;
						num2 = 246;
					}
					else
					{
						num2 = 229;
					}
					continue;
				case 92:
					num = 103;
					num2 = 241;
					continue;
				case 272:
					num5 = 57;
					num = 150;
					num2 = 245;
					continue;
				case 312:
					return;
				case 231:
					if (false)
					{
						goto case 10;
					}
					goto case 346;
				case 101:
					num5 = 11;
					num = 9;
					num2 = 332;
					continue;
				case 91:
					num4 = 4;
					num5 = 35;
					num = 33;
					num2 = 319;
					continue;
				case 186:
					num4 = 29;
					num5 = 29;
					num = 160;
					num2 = 45;
					continue;
				case 18:
					if (num3 == 340)
					{
						ᜁ.Shape = A_2;
						num4 = 0;
						num5 = 50;
						num = 31;
						num2 = 90;
					}
					else
					{
						num2 = 92;
					}
					continue;
				case 121:
					num4 = 3;
					num5 = 24;
					num = 56;
					num2 = 213;
					continue;
				case 70:
					num4 = 24;
					num5 = 52;
					num = 162;
					num2 = 48;
					continue;
				case 229:
					num = 172;
					num2 = 49;
					continue;
				case 42:
					num5 = 43;
					num = 70;
					num2 = 321;
					continue;
				case 158:
					return;
				case 117:
					num2 = 323;
					continue;
				case 10:
					num2 = 179;
					continue;
				case 248:
					num4 = 2;
					num5 = 4;
					num = 157;
					num2 = 361;
					continue;
				case 265:
					num5 = 60;
					num = 76;
					num2 = 59;
					continue;
				case 50:
					num = 16;
					num2 = 166;
					continue;
				case 290:
					return;
				case 69:
					num4 = 31;
					num5 = 22;
					num2 = 211;
					continue;
				case 211:
					if (true)
					{
						num2 = 253;
						continue;
					}
					goto case 156;
				case 230:
					switch (num5)
					{
					case 34:
						num = 156;
						num2 = 189;
						break;
					case 67:
						num = 19;
						num2 = 146;
						break;
					case 8:
						num = 109;
						num2 = 175;
						break;
					case 41:
						num = 53;
						num2 = 30;
						break;
					case 68:
						num = 40;
						num2 = 36;
						break;
					case 56:
						num = 108;
						num2 = 271;
						break;
					case 66:
						num = 126;
						num2 = 317;
						break;
					case 13:
						num = 47;
						num2 = 309;
						break;
					case 58:
						num = 29;
						num2 = 135;
						break;
					case 74:
						num = 36;
						num2 = 357;
						break;
					case 6:
						num = 115;
						num2 = 336;
						break;
					case 50:
						num = 93;
						num2 = 226;
						break;
					case 52:
						num = 148;
						num2 = 326;
						break;
					case 62:
						num = 89;
						num2 = 51;
						break;
					case 80:
						num = 1;
						num2 = 322;
						break;
					case 40:
						num = 116;
						num2 = 159;
						break;
					case 12:
						num = 39;
						num2 = 76;
						break;
					case 30:
						num = 66;
						num2 = 163;
						break;
					case 69:
						num = 159;
						num2 = 79;
						break;
					case 1:
						num = 46;
						num2 = 78;
						break;
					case 45:
						num = 99;
						num2 = 58;
						break;
					case 35:
						num = 136;
						num2 = 371;
						break;
					case 63:
						num = 90;
						num2 = 278;
						break;
					case 23:
						num = 152;
						num2 = 358;
						break;
					case 37:
						num = 173;
						num2 = 223;
						break;
					case 44:
						num = 174;
						num2 = 167;
						break;
					case 19:
						num = 18;
						num2 = 67;
						break;
					case 29:
						num = 146;
						num2 = 103;
						break;
					case 21:
						num = 94;
						num2 = 68;
						break;
					case 57:
						num = 140;
						num2 = 335;
						break;
					case 49:
						num = 83;
						if (true)
						{
						}
						num2 = 109;
						break;
					case 25:
						num = 135;
						num2 = 32;
						break;
					case 11:
						num = 138;
						num2 = 282;
						break;
					case 61:
						num = 86;
						num2 = 205;
						break;
					case 75:
						num = 28;
						num2 = 342;
						break;
					case 38:
						num = 60;
						num2 = 232;
						break;
					case 78:
						num = 27;
						num2 = 40;
						break;
					case 27:
						num = 79;
						num2 = 115;
						break;
					case 31:
						num = 134;
						num2 = 114;
						break;
					case 0:
						num = 49;
						num2 = 197;
						break;
					case 53:
						num = 61;
						num2 = 198;
						break;
					case 20:
						num = 133;
						num2 = 61;
						break;
					case 60:
						num = 107;
						num2 = 184;
						break;
					case 51:
						num = 77;
						num2 = 98;
						break;
					case 47:
						num = 55;
						num2 = 259;
						break;
					case 26:
						num = 144;
						num2 = 244;
						break;
					case 4:
						num = 155;
						num2 = 136;
						break;
					case 36:
						num = 154;
						num2 = 338;
						break;
					case 9:
						num = 113;
						num2 = 11;
						break;
					case 16:
						num = 54;
						num2 = 6;
						break;
					case 43:
						num = 10;
						num2 = 364;
						break;
					case 64:
						num = 6;
						num2 = 350;
						break;
					case 76:
						num = 105;
						num2 = 21;
						break;
					case 70:
						num = 163;
						num2 = 257;
						break;
					case 77:
						num = 45;
						num2 = 236;
						break;
					case 59:
						num = 98;
						num2 = 38;
						break;
					case 72:
						num = 171;
						num2 = 13;
						break;
					case 42:
						num = 96;
						num2 = 37;
						break;
					case 10:
						num = 69;
						num2 = 351;
						break;
					case 18:
						num = 4;
						num2 = 187;
						break;
					default:
						num2 = 50;
						break;
					case 32:
						num = 17;
						num2 = 148;
						break;
					case 39:
						num = 72;
						num2 = 46;
						break;
					case 24:
						num = 65;
						num2 = 84;
						break;
					case 5:
						num = 139;
						num2 = 363;
						break;
					case 33:
						num = 73;
						num2 = 288;
						break;
					case 65:
						num = 151;
						num2 = 5;
						break;
					case 22:
						num = 111;
						num2 = 28;
						break;
					case 46:
						num = 2;
						num2 = 152;
						break;
					case 7:
						num = 48;
						num2 = 301;
						break;
					case 48:
						num = 95;
						num2 = 74;
						break;
					case 79:
						num = 132;
						num2 = 112;
						break;
					case 55:
						num = 141;
						num2 = 176;
						break;
					case 15:
						num = 119;
						num2 = 315;
						break;
					case 17:
						num = 117;
						num2 = 153;
						break;
					case 14:
						num = 161;
						num2 = 160;
						break;
					case 28:
						num = 32;
						num2 = 132;
						break;
					case 2:
						num = 50;
						num2 = 311;
						break;
					case 3:
						num = 84;
						num2 = 300;
						break;
					case 71:
						num = 164;
						num2 = 202;
						break;
					case 54:
						num = 23;
						num2 = 305;
						break;
					case 73:
						num = 167;
						num2 = 96;
						break;
					}
					continue;
				case 287:
					return;
				case 143:
				case 292:
					num = 67;
					num2 = 16;
					continue;
				case 1:
				case 2:
				case 14:
				case 23:
				case 34:
				case 41:
				case 44:
				case 71:
				case 72:
				case 81:
				case 83:
				case 86:
				case 89:
				case 97:
				case 100:
				case 102:
				case 105:
				case 106:
				case 107:
				case 110:
				case 119:
				case 123:
				case 125:
				case 129:
				case 130:
				case 131:
				case 137:
				case 141:
				case 147:
				case 155:
				case 161:
				case 164:
				case 169:
				case 173:
				case 178:
				case 181:
				case 185:
				case 188:
				case 190:
				case 194:
				case 195:
				case 196:
				case 199:
				case 200:
				case 217:
				case 218:
				case 220:
				case 225:
				case 227:
				case 233:
				case 235:
				case 242:
				case 251:
				case 252:
				case 258:
				case 263:
				case 267:
				case 277:
				case 279:
				case 284:
				case 285:
				case 286:
				case 291:
				case 293:
				case 295:
				case 299:
				case 306:
				case 313:
				case 327:
				case 334:
				case 339:
				case 341:
				case 343:
				case 345:
				case 348:
				case 349:
				case 354:
				case 359:
				case 362:
				case 366:
				case 367:
					num = 51;
					num2 = 113;
					continue;
				case 20:
				case 172:
					num5 = 48;
					num = 165;
					num2 = 355;
					continue;
				case 82:
				case 192:
					base._171B(A_0, A_1, A_2);
					num3 = A_1;
					num4 = 19;
					num5 = 25;
					num = 24;
					num2 = 95;
					continue;
				case 57:
					num5 = 1;
					num = 131;
					num2 = 368;
					continue;
				case 250:
					num5 = 38;
					num = 22;
					num2 = 234;
					continue;
				case 304:
					return;
				case 111:
					return;
				case 281:
					num4 = 12;
					num5 = 32;
					num = 118;
					num2 = 93;
					continue;
				case 219:
					if (num3 != 3)
					{
						num2 = 243;
						continue;
					}
					ᜀ.Description = A_2;
					num4 = 6;
					num5 = 59;
					num = 153;
					num2 = 66;
					continue;
				case 154:
					num4 = 21;
					num5 = 69;
					num = 78;
					num2 = 372;
					continue;
				case 353:
					num = 15;
					num2 = 63;
					continue;
				case 0:
				case 3:
				case 8:
				case 19:
				case 25:
				case 47:
				case 53:
				case 75:
				case 99:
				case 122:
				case 126:
				case 127:
				case 128:
				case 138:
				case 140:
				case 144:
				case 183:
				case 208:
				case 209:
				case 221:
				case 224:
				case 239:
				case 249:
				case 256:
				case 260:
				case 266:
				case 294:
				case 297:
				case 302:
				case 314:
				case 320:
				case 337:
				case 347:
				case 365:
					num5 = 77;
					num = 11;
					num2 = 328;
					continue;
				case 5:
				case 6:
				case 11:
				case 12:
				case 13:
				case 16:
				case 21:
				case 22:
				case 24:
				case 28:
				case 30:
				case 31:
				case 32:
				case 35:
				case 36:
				case 37:
				case 38:
				case 39:
				case 40:
				case 43:
				case 45:
				case 46:
				case 48:
				case 49:
				case 51:
				case 54:
				case 56:
				case 58:
				case 59:
				case 60:
				case 61:
				case 63:
				case 65:
				case 66:
				case 67:
				case 68:
				case 73:
				case 74:
				case 76:
				case 78:
				case 79:
				case 84:
				case 85:
				case 87:
				case 88:
				case 90:
				case 93:
				case 95:
				case 96:
				case 98:
				case 103:
				case 108:
				case 109:
				case 112:
				case 113:
				case 114:
				case 115:
				case 116:
				case 118:
				case 120:
				case 124:
				case 132:
				case 133:
				case 134:
				case 135:
				case 136:
				case 139:
				case 142:
				case 145:
				case 146:
				case 148:
				case 150:
				case 152:
				case 153:
				case 157:
				case 159:
				case 160:
				case 162:
				case 163:
				case 165:
				case 166:
				case 167:
				case 168:
				case 170:
				case 174:
				case 175:
				case 176:
				case 177:
				case 180:
				case 182:
				case 184:
				case 187:
				case 189:
				case 191:
				case 197:
				case 198:
				case 201:
				case 202:
				case 203:
				case 204:
				case 205:
				case 206:
				case 207:
				case 210:
				case 212:
				case 213:
				case 214:
				case 216:
				case 222:
				case 223:
				case 226:
				case 228:
				case 232:
				case 234:
				case 236:
				case 241:
				case 244:
				case 245:
				case 246:
				case 247:
				case 254:
				case 255:
				case 257:
				case 259:
				case 261:
				case 264:
				case 268:
				case 269:
				case 271:
				case 273:
				case 278:
				case 282:
				case 283:
				case 288:
				case 289:
				case 300:
				case 301:
				case 303:
				case 305:
				case 307:
				case 308:
				case 309:
				case 311:
				case 315:
				case 316:
				case 317:
				case 318:
				case 319:
				case 321:
				case 322:
				case 324:
				case 326:
				case 328:
				case 331:
				case 332:
				case 333:
				case 335:
				case 336:
				case 338:
				case 340:
				case 342:
				case 344:
				case 350:
				case 351:
				case 352:
				case 355:
				case 356:
				case 357:
				case 358:
				case 361:
				case 363:
				case 364:
				case 368:
				case 369:
				case 370:
				case 371:
				case 372:
					num2 = 262;
					continue;
				case 262:
					num2 = num switch
					{
						26 => 285, 
						99 => 215, 
						30 => 2, 
						74 => 284, 
						169 => 155, 
						100 => 129, 
						35 => 161, 
						168 => 83, 
						47 => 276, 
						160 => 44, 
						158 => 295, 
						73 => 238, 
						58 => 81, 
						1 => 274, 
						3 => 97, 
						43 => 242, 
						128 => 178, 
						59 => 345, 
						69 => 294, 
						6 => 138, 
						19 => 99, 
						133 => 128, 
						42 => 125, 
						141 => 365, 
						140 => 248, 
						102 => 130, 
						14 => 359, 
						101 => 225, 
						41 => 34, 
						164 => 55, 
						85 => 279, 
						115 => 280, 
						163 => 64, 
						84 => 325, 
						109 => 330, 
						66 => 249, 
						132 => 4, 
						162 => 252, 
						176 => 105, 
						174 => 25, 
						94 => 80, 
						103 => 62, 
						32 => 9, 
						171 => 53, 
						12 => 107, 
						152 => 3, 
						40 => 27, 
						23 => 275, 
						80 => 57, 
						110 => 343, 
						89 => 310, 
						62 => 106, 
						173 => 121, 
						9 => 110, 
						108 => 69, 
						49 => 297, 
						36 => 296, 
						153 => 194, 
						45 => 171, 
						33 => 348, 
						147 => 334, 
						151 => 151, 
						68 => 100, 
						112 => 173, 
						154 => 0, 
						122 => 263, 
						53 => 26, 
						124 => 164, 
						64 => 362, 
						126 => 260, 
						75 => 196, 
						13 => 354, 
						48 => 19, 
						135 => 75, 
						118 => 339, 
						8 => 277, 
						146 => 209, 
						175 => 137, 
						37 => 313, 
						79 => 154, 
						166 => 199, 
						117 => 312, 
						111 => 256, 
						38 => 231, 
						31 => 131, 
						78 => 188, 
						138 => 192, 
						11 => 1, 
						145 => 86, 
						136 => 266, 
						2 => 10, 
						81 => 267, 
						114 => 293, 
						106 => 291, 
						155 => 302, 
						156 => 18, 
						17 => 314, 
						46 => 52, 
						52 => 217, 
						172 => 272, 
						129 => 42, 
						159 => 337, 
						55 => 104, 
						113 => 298, 
						63 => 195, 
						29 => 149, 
						72 => 224, 
						167 => 158, 
						16 => 292, 
						20 => 89, 
						120 => 29, 
						98 => 126, 
						139 => 127, 
						91 => 341, 
						83 => 15, 
						137 => 235, 
						130 => 258, 
						131 => 218, 
						56 => 251, 
						5 => 14, 
						144 => 221, 
						104 => 102, 
						82 => 299, 
						142 => 220, 
						119 => 186, 
						21 => 147, 
						61 => 144, 
						123 => 265, 
						67 => 82, 
						107 => 360, 
						15 => 101, 
						121 => 290, 
						34 => 227, 
						150 => 71, 
						51 => 230, 
						28 => 287, 
						76 => 306, 
						18 => 122, 
						125 => 72, 
						65 => 347, 
						95 => 143, 
						116 => 70, 
						57 => 181, 
						44 => 169, 
						0 => 123, 
						60 => 91, 
						170 => 141, 
						54 => 239, 
						93 => 8, 
						148 => 320, 
						90 => 47, 
						24 => 23, 
						149 => 366, 
						10 => 281, 
						134 => 304, 
						92 => 190, 
						39 => 111, 
						87 => 346, 
						4 => 219, 
						96 => 193, 
						86 => 117, 
						70 => 41, 
						77 => 183, 
						71 => 119, 
						7 => 349, 
						143 => 250, 
						105 => 237, 
						157 => 286, 
						88 => 77, 
						165 => 200, 
						97 => 233, 
						22 => 185, 
						127 => 367, 
						50 => 208, 
						161 => 140, 
						27 => 7, 
						25 => 327, 
						_ => 20, 
					};
					continue;
				case 62:
					num5 = 56;
					num = 104;
					num2 = 269;
					continue;
				case 346:
					num = 121;
					num2 = 264;
					continue;
				case 193:
					num4 = 17;
					num5 = 7;
					num = 158;
					num2 = 308;
					continue;
				case 179:
					num = 87;
					num2 = 370;
					continue;
				case 7:
					switch (num3)
					{
					case 72:
						ᜀ.AlignmentCode = int.Parse(A_2);
						num4 = 5;
						num5 = 53;
						num = 85;
						num2 = 369;
						break;
					case 73:
						ᜀ.ElementCount = int.Parse(A_2);
						num4 = 11;
						num5 = 26;
						num = 44;
						num2 = 206;
						break;
					case 75:
						ᜁ.ShapeNumber = int.Parse(A_2);
						num4 = 10;
						num5 = 19;
						num = 112;
						num2 = 191;
						break;
					case 74:
						ᜁ.Flags = (DXFLineTypeRecord.ElementFlags)Enum.Parse(typeof(DXFLineTypeRecord.ElementFlags), A_2);
						num4 = 25;
						num5 = 66;
						num = 175;
						num2 = 12;
						break;
					default:
						num2 = 33;
						break;
					}
					continue;
				}
				break;
			}
		}
	}
}
