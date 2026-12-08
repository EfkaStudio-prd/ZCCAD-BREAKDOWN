using System.Runtime.CompilerServices;
using DXFLib;

internal class ᝀ : ᜣ
{
	private DXFVPortRecord ᜀ;

	[SpecialName]
	protected override DXFRecord _1719()
	{
		return ᜀ;
	}

	protected override void _171A(DXFDocument A_0)
	{
		int num = 1;
		int num3 = default;
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			case 21:
				if (true)
				{
					num = 13;
					continue;
				}
				goto case 3;
			case 0:
			case 2:
			case 10:
			case 11:
			case 14:
			case 17:
			case 18:
			case 23:
			case 25:
			case 29:
			case 31:
			case 32:
				num = 20;
				continue;
			case 20:
				num = num3 switch
				{
					7 => 21, 
					12 => 27, 
					9 => 4, 
					8 => 34, 
					11 => 16, 
					5 => 28, 
					3 => 7, 
					6 => 8, 
					10 => 9, 
					4 => 15, 
					1 => 5, 
					0 => 3, 
					2 => 6, 
					_ => 26, 
				};
				continue;
			case 4:
				switch (num2)
				{
				case 1:
					num3 = 8;
					num = 10;
					break;
				default:
					num = 33;
					break;
				case 0:
					num3 = 12;
					num = 17;
					break;
				case 2:
					num3 = 4;
					num = 29;
					break;
				}
				continue;
			case 24:
				if (0 == 0)
				{
					goto case 22;
				}
				goto case 12;
			case 7:
				num2 = 0;
				num3 = 6;
				num = 19;
				continue;
			case 19:
				if (1 == 0)
				{
				}
				goto case 0;
			case 6:
			case 34:
				num = 12;
				continue;
			case 22:
				num3 = 7;
				num = 11;
				continue;
			case 8:
			case 16:
			case 28:
				num3 = 9;
				num = 31;
				continue;
			case 15:
				if (0 == 0)
				{
					break;
				}
				goto case 9;
			case 3:
			case 5:
				num3 = 10;
				num = 0;
				continue;
			case 30:
				num3 = 3;
				num = 23;
				continue;
			case 13:
				num3 = 0;
				num = 25;
				continue;
			case 9:
				num = 30;
				continue;
			case 12:
				num = 22;
				continue;
			case 33:
				num3 = 2;
				num = 2;
				continue;
			default:
				num2 = 1;
				num3 = 11;
				num = 14;
				continue;
			case 27:
				break;
			}
			break;
		}
		ᜀ = new DXFVPortRecord();
		A_0.Tables.VPorts.Add(ᜀ);
	}

	public override void _171B(DXFDocument A_0, int A_1, string A_2)
	{
		switch (0)
		{
		}
		int num3 = default;
		int num4 = default;
		int num5 = default;
		while (true)
		{
			int num = 0;
			int num2 = 257;
			while (true)
			{
				switch (num2)
				{
				case 257:
					switch (num)
					{
					default:
						num2 = 201;
						continue;
					case 0:
						break;
					}
					goto case 201;
				case 91:
				case 278:
					num2 = 156;
					continue;
				case 127:
					return;
				case 353:
					if (false)
					{
						goto case 99;
					}
					goto case 85;
				case 244:
					num3 = 21;
					num4 = 58;
					num = 107;
					num2 = 361;
					continue;
				case 140:
					switch (num5)
					{
					case 15:
						ᜀ.GridSpacing.X = double.Parse(A_2);
						num3 = 15;
						num4 = 34;
						num = 161;
						num2 = 235;
						break;
					case 10:
						ᜀ.LowerLeftCorner.X = double.Parse(A_2);
						num3 = 0;
						num4 = 74;
						num = 3;
						num2 = 307;
						break;
					case 23:
						ᜀ.SnapBase.Y = double.Parse(A_2);
						num3 = 17;
						num4 = 72;
						num = 23;
						num2 = 96;
						break;
					case 12:
						ᜀ.Center.X = double.Parse(A_2);
						num3 = 37;
						num4 = 15;
						num = 73;
						num2 = 232;
						break;
					case 37:
						ᜀ.Target.Z = double.Parse(A_2);
						num3 = 9;
						num4 = 86;
						num = 119;
						num2 = 79;
						break;
					default:
						num2 = 286;
						break;
					case 43:
						ᜀ.FrontClippingPlane = double.Parse(A_2);
						num3 = 31;
						num4 = 85;
						num = 110;
						num2 = 284;
						break;
					case 14:
						ᜀ.SnapSpacing.X = double.Parse(A_2);
						num3 = 39;
						num4 = 24;
						num = 77;
						num2 = 13;
						break;
					case 21:
						ᜀ.UpperRightCorner.Y = double.Parse(A_2);
						num3 = 18;
						num4 = 23;
						num = 101;
						num2 = 130;
						break;
					case 11:
						ᜀ.UpperRightCorner.X = double.Parse(A_2);
						num3 = 2;
						num4 = 68;
						num = 145;
						num2 = 124;
						break;
					case 16:
						ᜀ.Direction.X = double.Parse(A_2);
						num3 = 7;
						num4 = 5;
						num = 39;
						num2 = 334;
						break;
					case 36:
						ᜀ.Direction.Z = double.Parse(A_2);
						num3 = 27;
						num4 = 55;
						num = 152;
						num2 = 183;
						break;
					case 25:
						ᜀ.GridSpacing.Y = double.Parse(A_2);
						num3 = 16;
						num4 = 41;
						num = 95;
						num2 = 213;
						break;
					case 20:
						ᜀ.LowerLeftCorner.Y = double.Parse(A_2);
						num3 = 3;
						num4 = 25;
						num = 163;
						num2 = 121;
						break;
					case 2:
						ᜀ.VPortName = A_2;
						num3 = 33;
						num4 = 43;
						num = 132;
						num2 = 260;
						break;
					case 26:
						ᜀ.Direction.Y = double.Parse(A_2);
						num3 = 24;
						num4 = 27;
						num = 108;
						num2 = 108;
						break;
					case 24:
						ᜀ.SnapSpacing.Y = double.Parse(A_2);
						num3 = 5;
						num4 = 66;
						num = 129;
						num2 = 165;
						break;
					case 42:
						ᜀ.LensLength = double.Parse(A_2);
						num3 = 35;
						num4 = 51;
						num = 9;
						num2 = 72;
						break;
					case 40:
						ᜀ.Height = double.Parse(A_2);
						num3 = 30;
						num4 = 46;
						num = 63;
						num2 = 37;
						break;
					case 41:
						ᜀ.AspectRatio = double.Parse(A_2);
						num3 = 36;
						num4 = 50;
						num = 94;
						num2 = 379;
						break;
					case 50:
						ᜀ.SnapRotationAngle = double.Parse(A_2);
						num3 = 23;
						num4 = 20;
						num = 158;
						num2 = 11;
						break;
					case 51:
						ᜀ.TwistAngle = double.Parse(A_2);
						num3 = 13;
						num4 = 54;
						num = 141;
						num2 = 282;
						break;
					case 17:
						ᜀ.Target.X = double.Parse(A_2);
						num3 = 26;
						num4 = 6;
						num = 126;
						num2 = 245;
						break;
					case 22:
						ᜀ.Center.Y = double.Parse(A_2);
						num3 = 11;
						num4 = 3;
						num = 125;
						num2 = 346;
						break;
					case 27:
						ᜀ.Target.Y = double.Parse(A_2);
						num3 = 10;
						num4 = 48;
						num = 172;
						num2 = 339;
						break;
					case 44:
						ᜀ.BackClippingPlane = double.Parse(A_2);
						num3 = 25;
						num4 = 22;
						num = 27;
						num2 = 358;
						break;
					case 13:
						ᜀ.SnapBase.X = double.Parse(A_2);
						num3 = 14;
						num4 = 17;
						num = 174;
						num2 = 199;
						break;
					case 3:
					case 4:
					case 5:
					case 6:
					case 7:
					case 8:
					case 9:
					case 18:
					case 19:
					case 28:
					case 29:
					case 30:
					case 31:
					case 32:
					case 33:
					case 34:
					case 35:
					case 38:
					case 39:
					case 45:
					case 46:
					case 47:
					case 48:
					case 49:
						return;
					}
					continue;
				case 125:
					num = 159;
					num2 = 39;
					continue;
				case 211:
					return;
				case 241:
					return;
				case 99:
					num2 = 329;
					continue;
				case 220:
					switch (num4)
					{
					case 6:
						num = 41;
						num2 = 189;
						break;
					case 45:
						num = 78;
						num2 = 29;
						break;
					case 75:
						num = 171;
						num2 = 348;
						break;
					case 73:
						num = 66;
						num2 = 10;
						break;
					case 34:
						num = 93;
						num2 = 205;
						break;
					case 66:
						num = 64;
						num2 = 344;
						break;
					case 14:
						num = 133;
						num2 = 34;
						break;
					case 86:
						num = 91;
						num2 = 52;
						break;
					case 21:
						num = 47;
						num2 = 123;
						break;
					case 20:
						num = 83;
						num2 = 177;
						break;
					case 48:
						num = 167;
						num2 = 46;
						break;
					case 52:
						num = 56;
						num2 = 176;
						break;
					case 83:
						num = 116;
						num2 = 8;
						break;
					case 67:
						num = 68;
						num2 = 240;
						break;
					case 24:
						num = 61;
						num2 = 75;
						break;
					case 84:
						num = 19;
						num2 = 110;
						break;
					case 17:
						num = 34;
						num2 = 315;
						break;
					case 30:
						num = 29;
						num2 = 182;
						break;
					case 27:
						num = 74;
						num2 = 372;
						break;
					case 22:
						num = 147;
						num2 = 98;
						break;
					case 2:
						num = 36;
						num2 = 23;
						break;
					case 12:
						num = 150;
						num2 = 188;
						break;
					default:
						num2 = 76;
						break;
					case 8:
						num = 14;
						num2 = 291;
						break;
					case 39:
						num = 180;
						num2 = 292;
						break;
					case 1:
						num = 165;
						num2 = 317;
						break;
					case 58:
						num = 124;
						num2 = 333;
						break;
					case 50:
						num = 58;
						num2 = 276;
						break;
					case 60:
						num = 118;
						num2 = 207;
						break;
					case 56:
						num = 42;
						num2 = 367;
						break;
					case 15:
						num = 168;
						num2 = 129;
						break;
					case 35:
						num = 60;
						num2 = 254;
						break;
					case 7:
						num = 80;
						num2 = 328;
						break;
					case 3:
						num = 148;
						num2 = 322;
						break;
					case 38:
						num = 98;
						num2 = 288;
						break;
					case 74:
						num = 55;
						num2 = 326;
						break;
					case 32:
						num = 88;
						num2 = 267;
						break;
					case 31:
						num = 177;
						num2 = 290;
						break;
					case 16:
						num = 142;
						num2 = 158;
						break;
					case 36:
						num = 90;
						num2 = 51;
						break;
					case 72:
						num = 2;
						num2 = 375;
						break;
					case 25:
						num = 130;
						num2 = 209;
						break;
					case 70:
						num = 166;
						num2 = 216;
						break;
					case 63:
						num = 185;
						num2 = 253;
						break;
					case 71:
						num = 169;
						num2 = 147;
						break;
					case 44:
						num = 84;
						num2 = 149;
						break;
					case 46:
						num = 103;
						num2 = 167;
						break;
					case 51:
						num = 10;
						num2 = 42;
						break;
					case 0:
						num = 155;
						num2 = 347;
						break;
					case 29:
						num = 28;
						num2 = 313;
						break;
					case 61:
						num = 40;
						num2 = 265;
						break;
					case 65:
						num = 100;
						num2 = 160;
						break;
					case 54:
						num = 102;
						num2 = 218;
						break;
					case 4:
						num = 146;
						num2 = 355;
						break;
					case 62:
						num = 13;
						num2 = 154;
						break;
					case 80:
						num = 117;
						num2 = 32;
						break;
					case 47:
						num = 89;
						num2 = 70;
						break;
					case 82:
						num = 48;
						num2 = 251;
						break;
					case 33:
						num = 72;
						num2 = 1;
						break;
					case 64:
						num = 106;
						num2 = 381;
						break;
					case 69:
						num = 112;
						num2 = 87;
						break;
					case 37:
						num = 67;
						num2 = 330;
						break;
					case 53:
						num = 143;
						num2 = 49;
						break;
					case 87:
						num = 12;
						num2 = 271;
						break;
					case 57:
						num = 144;
						num2 = 150;
						break;
					case 10:
						num = 136;
						num2 = 228;
						break;
					case 55:
						num = 44;
						num2 = 58;
						break;
					case 49:
						num = 31;
						num2 = 214;
						break;
					case 81:
						num = 135;
						num2 = 371;
						break;
					case 19:
						num = 1;
						num2 = 5;
						break;
					case 23:
						num = 82;
						num2 = 301;
						break;
					case 59:
						num = 21;
						num2 = 357;
						break;
					case 41:
						num = 111;
						num2 = 47;
						break;
					case 26:
						num = 92;
						num2 = 25;
						break;
					case 43:
						num = 151;
						num2 = 230;
						break;
					case 18:
						num = 182;
						num2 = 144;
						break;
					case 13:
						num = 16;
						num2 = 0;
						break;
					case 28:
						num = 38;
						num2 = 31;
						break;
					case 42:
						num = 50;
						num2 = 161;
						break;
					case 76:
						num = 86;
						num2 = 196;
						break;
					case 78:
						num = 33;
						num2 = 82;
						break;
					case 9:
						num = 26;
						num2 = 48;
						break;
					case 68:
						num = 57;
						num2 = 153;
						break;
					case 85:
						num = 87;
						num2 = 350;
						break;
					case 11:
						num = 105;
						num2 = 56;
						break;
					case 79:
						num = 127;
						num2 = 323;
						break;
					case 77:
						num = 109;
						num2 = 281;
						break;
					case 40:
						num = 30;
						num2 = 93;
						break;
					case 5:
						num = 137;
						num2 = 340;
						break;
					}
					continue;
				case 293:
					return;
				case 74:
					return;
				case 289:
					if (true)
					{
						num2 = 91;
						continue;
					}
					goto case 91;
				case 44:
					return;
				case 327:
					if (1 == 0)
					{
					}
					goto case 4;
				case 66:
					return;
				case 94:
					return;
				case 352:
					return;
				case 9:
				case 364:
					num = 99;
					num2 = 41;
					continue;
				case 243:
					num3 = 1;
					num4 = 73;
					num = 79;
					num2 = 306;
					continue;
				case 155:
					return;
				case 103:
					num3 = 32;
					num4 = 56;
					num = 184;
					num2 = 102;
					continue;
				case 112:
					num3 = 4;
					num4 = 40;
					num = 11;
					num2 = 362;
					continue;
				case 198:
					return;
				case 295:
					return;
				case 67:
					return;
				case 363:
					num3 = 22;
					num4 = 79;
					num = 0;
					num2 = 191;
					continue;
				case 4:
				case 6:
				case 24:
				case 26:
				case 27:
				case 28:
				case 30:
				case 33:
				case 35:
				case 36:
				case 40:
				case 53:
				case 54:
				case 61:
				case 65:
				case 73:
				case 77:
				case 90:
				case 92:
				case 95:
				case 101:
				case 106:
				case 107:
				case 113:
				case 116:
				case 118:
				case 122:
				case 131:
				case 134:
				case 139:
				case 143:
				case 156:
				case 162:
				case 163:
				case 173:
				case 178:
				case 190:
				case 197:
				case 202:
				case 203:
				case 204:
				case 206:
				case 208:
				case 215:
				case 217:
				case 223:
				case 224:
				case 226:
				case 227:
				case 234:
				case 238:
				case 242:
				case 248:
				case 252:
				case 256:
				case 258:
				case 259:
				case 264:
				case 268:
				case 269:
				case 273:
				case 280:
				case 283:
				case 287:
				case 294:
				case 297:
				case 299:
				case 303:
				case 305:
				case 309:
				case 310:
				case 314:
				case 318:
				case 325:
				case 332:
				case 335:
				case 336:
				case 337:
				case 338:
				case 341:
				case 345:
				case 351:
				case 354:
				case 368:
				case 370:
				case 373:
				case 384:
					num = 32;
					num2 = 320;
					continue;
				case 285:
					num4 = 11;
					num = 183;
					num2 = 105;
					continue;
				case 331:
					return;
				case 85:
					num4 = 82;
					num = 120;
					num2 = 81;
					continue;
				case 201:
					num2 = 63;
					continue;
				case 84:
					return;
				case 55:
					return;
				case 192:
					return;
				case 166:
					return;
				case 200:
					switch (num5)
					{
					case 72:
						ᜀ.CircleZoomPercent = int.Parse(A_2);
						num3 = 34;
						num4 = 52;
						num = 121;
						num2 = 15;
						break;
					case 78:
						num4 = 31;
						num = 43;
						num2 = 38;
						break;
					case 74:
						ᜀ.UCSICONSetting = int.Parse(A_2);
						num3 = 19;
						num4 = 42;
						num = 113;
						num2 = 174;
						break;
					case 71:
						ᜀ.ViewMode = int.Parse(A_2);
						num3 = 38;
						num4 = 1;
						num = 46;
						num2 = 117;
						break;
					case 76:
						ᜀ.GridEnabled = int.Parse(A_2);
						num3 = 28;
						num4 = 0;
						num = 140;
						num2 = 239;
						break;
					case 77:
						ᜀ.SnapStyle = int.Parse(A_2);
						num3 = 12;
						num4 = 32;
						num = 154;
						num2 = 180;
						break;
					case 75:
						ᜀ.SnapEnabled = int.Parse(A_2);
						num3 = 6;
						num4 = 33;
						num = 179;
						num2 = 89;
						break;
					default:
						num2 = 78;
						break;
					case 73:
						ᜀ.FastZoomSetting = int.Parse(A_2);
						num3 = 20;
						num4 = 47;
						num = 81;
						num2 = 128;
						break;
					}
					continue;
				case 308:
					return;
				case 286:
					num = 20;
					num2 = 59;
					continue;
				case 136:
					return;
				case 250:
					return;
				case 76:
					num = 138;
					num2 = 195;
					continue;
				case 132:
					return;
				case 274:
					num4 = 19;
					num = 22;
					num2 = 168;
					continue;
				case 298:
					return;
				case 237:
					if (false)
					{
						goto case 159;
					}
					goto case 109;
				case 159:
					num2 = 125;
					continue;
				case 69:
					return;
				case 169:
					num4 = 36;
					num = 35;
					num2 = 222;
					continue;
				case 0:
				case 1:
				case 3:
				case 5:
				case 7:
				case 8:
				case 10:
				case 11:
				case 12:
				case 13:
				case 14:
				case 15:
				case 16:
				case 19:
				case 23:
				case 25:
				case 29:
				case 31:
				case 32:
				case 34:
				case 37:
				case 38:
				case 39:
				case 41:
				case 42:
				case 43:
				case 46:
				case 47:
				case 48:
				case 49:
				case 50:
				case 51:
				case 52:
				case 56:
				case 57:
				case 58:
				case 59:
				case 60:
				case 62:
				case 64:
				case 68:
				case 70:
				case 72:
				case 75:
				case 79:
				case 80:
				case 81:
				case 82:
				case 87:
				case 88:
				case 89:
				case 93:
				case 96:
				case 98:
				case 102:
				case 104:
				case 105:
				case 108:
				case 110:
				case 117:
				case 119:
				case 120:
				case 121:
				case 123:
				case 124:
				case 128:
				case 129:
				case 130:
				case 135:
				case 138:
				case 141:
				case 142:
				case 144:
				case 147:
				case 148:
				case 149:
				case 150:
				case 153:
				case 154:
				case 158:
				case 160:
				case 161:
				case 164:
				case 165:
				case 167:
				case 168:
				case 170:
				case 171:
				case 172:
				case 174:
				case 176:
				case 177:
				case 180:
				case 181:
				case 182:
				case 183:
				case 184:
				case 186:
				case 187:
				case 188:
				case 189:
				case 191:
				case 195:
				case 196:
				case 199:
				case 205:
				case 207:
				case 209:
				case 210:
				case 212:
				case 213:
				case 214:
				case 216:
				case 218:
				case 221:
				case 222:
				case 225:
				case 228:
				case 230:
				case 232:
				case 235:
				case 236:
				case 239:
				case 240:
				case 245:
				case 251:
				case 253:
				case 254:
				case 255:
				case 260:
				case 263:
				case 265:
				case 266:
				case 267:
				case 271:
				case 272:
				case 276:
				case 281:
				case 282:
				case 284:
				case 288:
				case 290:
				case 291:
				case 292:
				case 296:
				case 301:
				case 304:
				case 306:
				case 307:
				case 313:
				case 315:
				case 316:
				case 317:
				case 319:
				case 320:
				case 321:
				case 322:
				case 323:
				case 326:
				case 328:
				case 330:
				case 333:
				case 334:
				case 339:
				case 340:
				case 344:
				case 346:
				case 347:
				case 348:
				case 350:
				case 355:
				case 356:
				case 357:
				case 358:
				case 359:
				case 360:
				case 361:
				case 362:
				case 367:
				case 371:
				case 372:
				case 374:
				case 375:
				case 379:
				case 380:
				case 381:
					num2 = 383;
					continue;
				case 383:
					num2 = num switch
					{
						90 => 97, 
						182 => 127, 
						114 => 134, 
						152 => 314, 
						22 => 178, 
						175 => 353, 
						68 => 233, 
						176 => 6, 
						83 => 279, 
						99 => 349, 
						154 => 204, 
						125 => 325, 
						28 => 140, 
						134 => 113, 
						55 => 343, 
						54 => 224, 
						82 => 175, 
						129 => 35, 
						4 => 26, 
						62 => 163, 
						165 => 300, 
						173 => 368, 
						185 => 211, 
						52 => 95, 
						36 => 241, 
						64 => 2, 
						74 => 22, 
						23 => 336, 
						184 => 118, 
						49 => 197, 
						127 => 231, 
						120 => 202, 
						122 => 61, 
						25 => 273, 
						101 => 143, 
						32 => 220, 
						89 => 18, 
						166 => 293, 
						171 => 74, 
						3 => 106, 
						179 => 289, 
						37 => 101, 
						150 => 243, 
						58 => 20, 
						20 => 274, 
						164 => 99, 
						70 => 259, 
						142 => 44, 
						170 => 185, 
						42 => 302, 
						56 => 219, 
						110 => 190, 
						168 => 382, 
						128 => 327, 
						144 => 66, 
						151 => 71, 
						111 => 366, 
						16 => 363, 
						76 => 27, 
						35 => 53, 
						155 => 229, 
						106 => 94, 
						79 => 299, 
						153 => 345, 
						178 => 234, 
						80 => 352, 
						24 => 297, 
						31 => 21, 
						156 => 242, 
						148 => 17, 
						158 => 280, 
						146 => 155, 
						63 => 122, 
						97 => 248, 
						141 => 217, 
						88 => 246, 
						29 => 198, 
						131 => 28, 
						67 => 295, 
						18 => 90, 
						95 => 283, 
						174 => 332, 
						135 => 67, 
						71 => 384, 
						11 => 318, 
						51 => 24, 
						10 => 311, 
						87 => 262, 
						73 => 258, 
						159 => 285, 
						92 => 331, 
						40 => 244, 
						102 => 342, 
						132 => 337, 
						145 => 335, 
						0 => 264, 
						12 => 84, 
						169 => 55, 
						60 => 192, 
						5 => 373, 
						46 => 370, 
						84 => 166, 
						19 => 200, 
						143 => 308, 
						112 => 136, 
						43 => 116, 
						47 => 250, 
						126 => 215, 
						115 => 238, 
						96 => 65, 
						157 => 269, 
						116 => 132, 
						105 => 109, 
						9 => 351, 
						39 => 341, 
						100 => 298, 
						2 => 261, 
						8 => 92, 
						38 => 237, 
						66 => 377, 
						17 => 303, 
						180 => 69, 
						61 => 275, 
						59 => 77, 
						85 => 354, 
						138 => 9, 
						57 => 83, 
						30 => 378, 
						94 => 294, 
						65 => 169, 
						124 => 157, 
						33 => 376, 
						91 => 270, 
						130 => 152, 
						107 => 30, 
						93 => 115, 
						69 => 203, 
						117 => 277, 
						181 => 268, 
						123 => 107, 
						72 => 126, 
						160 => 208, 
						34 => 179, 
						81 => 73, 
						6 => 226, 
						108 => 33, 
						26 => 137, 
						15 => 4, 
						7 => 256, 
						45 => 54, 
						75 => 227, 
						98 => 369, 
						103 => 114, 
						121 => 131, 
						137 => 145, 
						140 => 252, 
						104 => 162, 
						133 => 146, 
						13 => 193, 
						177 => 159, 
						78 => 364, 
						48 => 247, 
						183 => 36, 
						113 => 223, 
						149 => 305, 
						1 => 103, 
						50 => 133, 
						27 => 310, 
						139 => 206, 
						161 => 139, 
						86 => 151, 
						118 => 324, 
						147 => 385, 
						167 => 312, 
						14 => 194, 
						162 => 338, 
						163 => 173, 
						109 => 86, 
						21 => 100, 
						172 => 40, 
						44 => 111, 
						119 => 287, 
						136 => 112, 
						41 => 249, 
						77 => 309, 
						53 => 85, 
						_ => 45, 
					};
					continue;
				case 376:
					return;
				case 2:
				case 17:
				case 18:
				case 20:
				case 21:
				case 22:
				case 71:
				case 83:
				case 111:
				case 114:
				case 115:
				case 126:
				case 133:
				case 145:
				case 152:
				case 157:
				case 175:
				case 179:
				case 219:
				case 229:
				case 231:
				case 233:
				case 246:
				case 249:
				case 261:
				case 262:
				case 270:
				case 275:
				case 279:
				case 300:
				case 302:
				case 311:
				case 312:
				case 342:
				case 343:
				case 366:
				case 377:
				case 378:
				case 382:
				case 385:
					num4 = 59;
					num = 157;
					num2 = 360;
					continue;
				case 365:
					num = 65;
					num2 = 119;
					continue;
				case 277:
					return;
				case 78:
					num = 170;
					num2 = 43;
					continue;
				case 185:
					num4 = 12;
					num = 25;
					num2 = 148;
					continue;
				case 137:
					return;
				case 369:
					return;
				case 45:
				case 63:
					num4 = 45;
					num = 75;
					num2 = 319;
					continue;
				case 146:
					return;
				case 193:
					return;
				case 247:
					return;
				case 151:
					return;
				case 324:
					return;
				case 109:
					ᜀ.SnapIsoPair = int.Parse(A_2);
					num3 = 29;
					num4 = 49;
					num = 181;
					num2 = 172;
					continue;
				case 97:
				case 349:
					base._171B(A_0, A_1, A_2);
					num5 = A_1;
					num3 = 8;
					num4 = 67;
					num = 5;
					num2 = 359;
					continue;
				case 194:
					return;
				case 86:
					return;
				case 100:
					switch (num3)
					{
					case 39:
						num4 = 62;
						num = 24;
						num2 = 88;
						break;
					case 24:
						num4 = 81;
						num = 71;
						num2 = 187;
						break;
					case 10:
						num4 = 60;
						num = 104;
						num2 = 263;
						break;
					case 25:
						num4 = 18;
						num = 122;
						num2 = 210;
						break;
					case 33:
						num4 = 71;
						num = 54;
						num2 = 14;
						break;
					case 3:
						num4 = 64;
						num = 96;
						num2 = 64;
						break;
					case 12:
						num4 = 7;
						num = 70;
						num2 = 356;
						break;
					case 14:
						num4 = 26;
						num = 18;
						num2 = 236;
						break;
					case 36:
						num4 = 16;
						num = 160;
						num2 = 57;
						break;
					case 34:
						num4 = 65;
						num = 6;
						num2 = 12;
						break;
					case 23:
						num4 = 78;
						num = 178;
						num2 = 62;
						break;
					case 32:
						num4 = 10;
						num = 149;
						num2 = 164;
						break;
					case 7:
						num4 = 39;
						num = 97;
						num2 = 266;
						break;
					case 31:
						num4 = 57;
						num = 173;
						num2 = 141;
						break;
					case 1:
						num4 = 13;
						num = 131;
						num2 = 225;
						break;
					case 17:
						num4 = 4;
						num = 37;
						num2 = 7;
						break;
					case 2:
						num4 = 21;
						num = 52;
						num2 = 170;
						break;
					case 6:
						num4 = 35;
						num = 123;
						num2 = 50;
						break;
					case 37:
						num4 = 75;
						num = 59;
						num2 = 380;
						break;
					case 19:
						num4 = 87;
						num = 153;
						num2 = 184;
						break;
					case 9:
						num4 = 44;
						num = 176;
						num2 = 120;
						break;
					case 8:
						num4 = 29;
						num = 76;
						num2 = 181;
						break;
					case 21:
						num4 = 84;
						num = 115;
						num2 = 212;
						break;
					case 27:
						num4 = 9;
						num = 85;
						num2 = 104;
						break;
					case 30:
						num4 = 76;
						num = 51;
						num2 = 316;
						break;
					case 18:
						num4 = 83;
						num = 15;
						num2 = 19;
						break;
					case 16:
						num4 = 80;
						num = 162;
						num2 = 3;
						break;
					case 4:
						num4 = 61;
						num = 49;
						num2 = 221;
						break;
					case 15:
						num4 = 30;
						num = 4;
						num2 = 296;
						break;
					case 26:
						num4 = 53;
						num = 156;
						num2 = 16;
						break;
					case 22:
						num4 = 70;
						num = 69;
						num2 = 68;
						break;
					case 38:
						num4 = 8;
						num = 134;
						num2 = 304;
						break;
					case 29:
						num4 = 63;
						num = 114;
						num2 = 142;
						break;
					case 13:
						num = 164;
						num2 = 171;
						break;
					case 5:
						num4 = 37;
						num = 7;
						num2 = 135;
						break;
					default:
						num2 = 365;
						break;
					case 28:
						num4 = 2;
						num = 128;
						num2 = 374;
						break;
					case 35:
						num4 = 69;
						num = 17;
						num2 = 255;
						break;
					case 20:
						num4 = 14;
						num = 62;
						num2 = 186;
						break;
					case 0:
						num4 = 38;
						num = 45;
						num2 = 138;
						break;
					case 11:
						num4 = 77;
						num = 8;
						num2 = 272;
						break;
					}
					continue;
				case 329:
					num = 53;
					num2 = 80;
					continue;
				}
				break;
			}
		}
	}
}
