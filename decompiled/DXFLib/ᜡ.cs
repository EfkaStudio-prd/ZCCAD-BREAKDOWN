using System.Runtime.CompilerServices;
using DXFLib;

internal class ᜡ : ᜣ
{
	private DXFUCSRecord ᜀ;

	[SpecialName]
	protected override DXFRecord _1719()
	{
		return ᜀ;
	}

	protected override void _171A(DXFDocument A_0)
	{
		int num = 30;
		int num3 = default;
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			case 3:
			case 4:
			case 5:
			case 7:
			case 9:
			case 15:
			case 19:
			case 21:
			case 23:
			case 27:
			case 31:
			case 33:
				num = 24;
				continue;
			case 24:
				num = num3 switch
				{
					3 => 12, 
					7 => 34, 
					6 => 1, 
					11 => 28, 
					0 => 22, 
					1 => 14, 
					5 => 18, 
					8 => 2, 
					12 => 25, 
					2 => 17, 
					10 => 32, 
					4 => 8, 
					9 => 16, 
					_ => 26, 
				};
				continue;
			case 1:
				switch (num2)
				{
				case 0:
					num3 = 11;
					num = 27;
					break;
				default:
					num = 10;
					break;
				case 1:
					num3 = 7;
					num = 31;
					break;
				case 2:
					num3 = 2;
					num = 33;
					break;
				}
				continue;
			case 13:
				if (0 == 0)
				{
					goto case 11;
				}
				goto case 6;
			case 18:
				num2 = 1;
				num3 = 8;
				num = 0;
				continue;
			case 0:
				if (1 == 0)
				{
				}
				goto case 3;
			case 16:
			case 28:
				num = 6;
				continue;
			case 11:
				num3 = 3;
				num = 3;
				continue;
			case 2:
			case 14:
			case 22:
				num3 = 6;
				num = 7;
				continue;
			case 25:
				if (true)
				{
					num = 20;
					continue;
				}
				break;
			case 32:
				if (0 == 0)
				{
					goto case 8;
				}
				goto case 12;
			case 8:
				num3 = 12;
				num = 21;
				continue;
			case 20:
				num3 = 5;
				num = 23;
				continue;
			case 12:
				num = 29;
				continue;
			case 29:
				num3 = 4;
				num = 9;
				continue;
			case 6:
				num = 11;
				continue;
			case 10:
				num3 = 9;
				num = 5;
				continue;
			default:
				num2 = 0;
				num3 = 0;
				num = 19;
				continue;
			case 17:
			case 34:
				break;
			}
			break;
		}
		ᜀ = new DXFUCSRecord();
		A_0.Tables.UCS.Add(ᜀ);
	}

	public override void _171B(DXFDocument A_0, int A_1, string A_2)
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
			int num2 = 142;
			while (true)
			{
				switch (num2)
				{
				case 142:
					switch (num)
					{
					default:
						num2 = 234;
						continue;
					case 0:
						break;
					}
					goto case 234;
				case 1:
				case 4:
				case 5:
				case 6:
				case 10:
				case 12:
				case 15:
				case 19:
				case 22:
				case 23:
				case 25:
				case 31:
				case 33:
				case 44:
				case 45:
				case 48:
				case 62:
				case 64:
				case 68:
				case 90:
				case 99:
				case 103:
				case 104:
				case 124:
				case 129:
				case 134:
				case 138:
				case 148:
				case 162:
				case 170:
				case 174:
				case 180:
				case 188:
				case 192:
				case 194:
				case 195:
				case 200:
				case 207:
				case 208:
				case 211:
				case 217:
				case 228:
				case 230:
				case 231:
				case 236:
				case 238:
				case 241:
				case 248:
				case 249:
				case 254:
				case 261:
				case 262:
				case 265:
				case 267:
				case 268:
				case 271:
				case 273:
				case 276:
				case 278:
					num = 56;
					num2 = 242;
					continue;
				case 111:
					num = 123;
					num2 = 27;
					continue;
				case 202:
					num = 28;
					num2 = 155;
					continue;
				case 43:
					return;
				case 121:
					num4 = 27;
					num = 76;
					num2 = 52;
					continue;
				case 258:
					if (true)
					{
						num2 = 41;
						continue;
					}
					goto case 9;
				case 240:
					return;
				case 130:
					num3 = 8;
					num4 = 15;
					num = 70;
					num2 = 214;
					continue;
				case 163:
					return;
				case 143:
					num4 = 13;
					num = 75;
					num2 = 89;
					continue;
				case 54:
				case 88:
					base._171B(A_0, A_1, A_2);
					num5 = A_1;
					num3 = 0;
					num4 = 41;
					num = 26;
					num2 = 119;
					continue;
				case 73:
					num3 = 21;
					num4 = 17;
					num = 88;
					num2 = 2;
					continue;
				case 71:
					num3 = 13;
					num4 = 37;
					num = 27;
					num2 = 259;
					continue;
				case 81:
					num3 = 11;
					num4 = 33;
					num = 118;
					num2 = 197;
					continue;
				case 20:
				case 28:
				case 30:
				case 32:
				case 35:
				case 36:
				case 38:
				case 42:
				case 65:
				case 83:
				case 126:
				case 127:
				case 128:
				case 146:
				case 156:
				case 178:
				case 183:
				case 210:
				case 212:
				case 225:
				case 243:
				case 245:
				case 247:
				case 257:
					num4 = 24;
					num = 52;
					num2 = 215;
					continue;
				case 219:
					num4 = 16;
					num = 125;
					num2 = 193;
					continue;
				case 115:
					num3 = 15;
					num4 = 30;
					num = 114;
					num2 = 72;
					continue;
				case 147:
					num3 = 18;
					num4 = 55;
					num = 119;
					num2 = 133;
					continue;
				case 9:
				case 41:
					ᜀ.XAxis.Z = double.Parse(A_2);
					num3 = 9;
					num4 = 8;
					num = 69;
					num2 = 123;
					continue;
				case 51:
					return;
				case 117:
					num = 87;
					num2 = 105;
					continue;
				case 82:
					return;
				case 213:
					num = 63;
					num2 = 157;
					continue;
				case 125:
					switch (num5)
					{
					case 31:
						num2 = 258;
						break;
					case 32:
						ᜀ.YAxis.Z = double.Parse(A_2);
						num3 = 5;
						num4 = 28;
						num = 124;
						num2 = 224;
						break;
					default:
						num2 = 110;
						break;
					case 30:
						ᜀ.Origin.Z = double.Parse(A_2);
						num3 = 17;
						num4 = 35;
						num = 103;
						num2 = 179;
						break;
					}
					continue;
				case 269:
					return;
				case 153:
					return;
				case 97:
					num4 = 2;
					num = 31;
					num2 = 78;
					continue;
				case 189:
					if (0 == 0)
					{
						goto case 71;
					}
					goto case 118;
				case 169:
					return;
				case 37:
					switch (num5)
					{
					case 12:
						ᜀ.YAxis.X = double.Parse(A_2);
						num3 = 20;
						num4 = 26;
						num = 29;
						num2 = 86;
						break;
					case 11:
						ᜀ.XAxis.X = double.Parse(A_2);
						num3 = 22;
						num4 = 0;
						num = 98;
						num2 = 8;
						break;
					default:
						num2 = 277;
						break;
					case 10:
						ᜀ.Origin.X = double.Parse(A_2);
						num3 = 10;
						num4 = 44;
						num = 97;
						num2 = 80;
						break;
					}
					continue;
				case 164:
					if (0 == 0)
					{
						goto case 116;
					}
					goto case 145;
				case 229:
					if (num5 != 2)
					{
						num2 = 158;
						continue;
					}
					ᜀ.UCSName = A_2;
					num3 = 6;
					num4 = 7;
					num = 45;
					num2 = 53;
					continue;
				case 116:
					num4 = 4;
					num = 130;
					num2 = 203;
					continue;
				case 233:
					return;
				case 145:
					num2 = 40;
					continue;
				case 173:
					num3 = 2;
					num4 = 14;
					num = 108;
					num2 = 175;
					continue;
				case 181:
					num = 37;
					num2 = 29;
					continue;
				case 95:
					num4 = 58;
					num = 71;
					num2 = 266;
					continue;
				case 14:
					num4 = 21;
					num = 113;
					num2 = 96;
					continue;
				case 184:
					switch (num5)
					{
					case 22:
						ᜀ.YAxis.Y = double.Parse(A_2);
						num3 = 16;
						num4 = 36;
						num = 12;
						num2 = 21;
						break;
					case 20:
						ᜀ.Origin.Y = double.Parse(A_2);
						num3 = 1;
						num4 = 10;
						num = 122;
						num2 = 196;
						break;
					case 21:
						ᜀ.XAxis.Y = double.Parse(A_2);
						num3 = 23;
						num4 = 34;
						num = 117;
						num2 = 246;
						break;
					default:
						num2 = 117;
						break;
					}
					continue;
				case 110:
					num = 19;
					num2 = 150;
					continue;
				case 39:
					switch (num3)
					{
					case 22:
						num4 = 19;
						num = 99;
						num2 = 7;
						break;
					case 4:
						num4 = 48;
						num = 109;
						num2 = 216;
						break;
					case 17:
						num4 = 3;
						num = 18;
						num2 = 57;
						break;
					case 15:
						num4 = 9;
						num = 53;
						num2 = 205;
						break;
					case 7:
						num4 = 6;
						num = 82;
						num2 = 26;
						break;
					case 11:
						num4 = 49;
						num = 129;
						num2 = 122;
						break;
					case 12:
						num4 = 50;
						num = 91;
						num2 = 84;
						break;
					case 18:
						num4 = 25;
						num = 51;
						num2 = 132;
						break;
					case 3:
						num4 = 52;
						num = 13;
						num2 = 190;
						break;
					case 1:
						num4 = 18;
						num = 110;
						num2 = 50;
						break;
					case 8:
						num4 = 23;
						num = 30;
						num2 = 149;
						break;
					case 0:
						num4 = 12;
						num = 128;
						num2 = 140;
						break;
					case 6:
						num4 = 51;
						num = 55;
						num2 = 223;
						break;
					case 21:
						num4 = 11;
						num = 121;
						num2 = 154;
						break;
					case 9:
						num4 = 1;
						num = 96;
						num2 = 191;
						break;
					case 10:
						num4 = 5;
						num = 9;
						num2 = 274;
						break;
					default:
						num2 = 220;
						break;
					case 13:
						num4 = 43;
						num = 80;
						num2 = 112;
						break;
					case 20:
						num4 = 56;
						num = 23;
						num2 = 106;
						break;
					case 2:
						num4 = 57;
						num = 95;
						num2 = 165;
						break;
					case 14:
						num4 = 29;
						num = 5;
						num2 = 253;
						break;
					case 16:
						num4 = 39;
						num = 25;
						num2 = 0;
						break;
					case 5:
						num4 = 40;
						num = 14;
						num2 = 16;
						break;
					case 19:
						num4 = 53;
						num = 105;
						num2 = 218;
						break;
					case 23:
						num4 = 46;
						num = 41;
						num2 = 199;
						break;
					}
					continue;
				case 0:
				case 2:
				case 3:
				case 7:
				case 8:
				case 11:
				case 13:
				case 16:
				case 18:
				case 21:
				case 24:
				case 26:
				case 27:
				case 29:
				case 34:
				case 46:
				case 49:
				case 50:
				case 52:
				case 53:
				case 55:
				case 56:
				case 57:
				case 59:
				case 60:
				case 61:
				case 63:
				case 66:
				case 72:
				case 74:
				case 75:
				case 76:
				case 77:
				case 78:
				case 79:
				case 80:
				case 84:
				case 85:
				case 86:
				case 89:
				case 91:
				case 92:
				case 93:
				case 96:
				case 98:
				case 100:
				case 102:
				case 105:
				case 106:
				case 107:
				case 108:
				case 112:
				case 113:
				case 114:
				case 119:
				case 120:
				case 122:
				case 123:
				case 131:
				case 132:
				case 133:
				case 135:
				case 136:
				case 137:
				case 139:
				case 140:
				case 141:
				case 144:
				case 149:
				case 150:
				case 152:
				case 154:
				case 155:
				case 157:
				case 159:
				case 160:
				case 165:
				case 166:
				case 167:
				case 168:
				case 171:
				case 172:
				case 175:
				case 176:
				case 177:
				case 179:
				case 182:
				case 185:
				case 186:
				case 187:
				case 190:
				case 191:
				case 193:
				case 196:
				case 197:
				case 198:
				case 199:
				case 201:
				case 203:
				case 204:
				case 205:
				case 206:
				case 209:
				case 214:
				case 215:
				case 216:
				case 218:
				case 221:
				case 222:
				case 223:
				case 224:
				case 226:
				case 227:
				case 232:
				case 235:
				case 242:
				case 244:
				case 246:
				case 250:
				case 251:
				case 252:
				case 253:
				case 255:
				case 256:
				case 259:
				case 260:
				case 263:
				case 266:
				case 270:
				case 274:
				case 275:
					num2 = 70;
					continue;
				case 70:
					switch (num)
					{
					case 129:
						num2 = 99;
						break;
					case 19:
						num2 = 121;
						break;
					case 44:
						num2 = 156;
						break;
					case 74:
						num2 = 69;
						break;
					case 82:
						num2 = 104;
						break;
					case 89:
						num2 = 272;
						break;
					case 110:
						num2 = 188;
						break;
					case 1:
						num2 = 237;
						break;
					case 113:
						num2 = 267;
						break;
					case 106:
						num2 = 238;
						break;
					case 3:
						num2 = 146;
						break;
					case 17:
						num2 = 54;
						break;
					case 116:
						num2 = 43;
						break;
					case 15:
						num2 = 174;
						break;
					case 35:
						num2 = 240;
						break;
					case 22:
						num2 = 163;
						break;
					case 122:
						num2 = 19;
						break;
					case 55:
						num2 = 276;
						break;
					case 77:
						num2 = 202;
						break;
					case 54:
						num2 = 35;
						break;
					case 84:
						num2 = 64;
						break;
					case 88:
						num2 = 271;
						break;
					case 95:
						num2 = 268;
						break;
					case 13:
						num2 = 248;
						break;
					case 90:
						num2 = 225;
						break;
					case 68:
						num2 = 180;
						break;
					case 18:
						num2 = 103;
						break;
					case 14:
						num2 = 262;
						break;
					case 105:
						num2 = 241;
						break;
					case 73:
						num2 = 183;
						break;
					case 117:
						num2 = 236;
						break;
					case 62:
						num2 = 116;
						break;
					case 79:
						num2 = 210;
						break;
					case 9:
						num2 = 254;
						break;
					case 115:
						num2 = 212;
						break;
					case 29:
						num2 = 261;
						break;
					case 27:
						num2 = 23;
						break;
					case 43:
						num2 = 51;
						break;
					case 46:
						num2 = 134;
						break;
					case 38:
						num2 = 127;
						break;
					case 36:
						num2 = 88;
						break;
					case 10:
						num2 = 82;
						break;
					case 107:
						num2 = 94;
						break;
					case 66:
						num2 = 125;
						break;
					case 41:
						num2 = 45;
						break;
					case 63:
						num2 = 71;
						break;
					case 102:
						if (true)
						{
						}
						num2 = 269;
						break;
					case 40:
						num2 = 153;
						break;
					case 21:
						num2 = 128;
						break;
					case 104:
						num2 = 30;
						break;
					case 58:
						num2 = 173;
						break;
					case 108:
						num2 = 162;
						break;
					case 57:
						num2 = 58;
						break;
					case 4:
						num2 = 36;
						break;
					case 47:
						num2 = 217;
						break;
					case 59:
						num2 = 245;
						break;
					case 81:
						num2 = 14;
						break;
					case 111:
						num2 = 189;
						break;
					case 48:
						num2 = 169;
						break;
					case 6:
						num2 = 178;
						break;
					case 51:
						num2 = 12;
						break;
					case 2:
						num2 = 257;
						break;
					case 86:
						num2 = 37;
						break;
					case 24:
						num2 = 164;
						break;
					case 30:
						num2 = 6;
						break;
					case 72:
						num2 = 229;
						break;
					case 49:
						num2 = 233;
						break;
					case 61:
						num2 = 1;
						break;
					case 65:
						num2 = 38;
						break;
					case 76:
						num2 = 208;
						break;
					case 16:
						num2 = 145;
						break;
					case 123:
						num2 = 219;
						break;
					case 121:
						num2 = 4;
						break;
					case 99:
						num2 = 138;
						break;
					case 120:
						num2 = 243;
						break;
					case 103:
						num2 = 200;
						break;
					case 34:
						num2 = 126;
						break;
					case 69:
						num2 = 273;
						break;
					case 8:
						num2 = 211;
						break;
					case 97:
						num2 = 278;
						break;
					case 94:
						num2 = 115;
						break;
					case 31:
						num2 = 10;
						break;
					case 67:
						num2 = 184;
						break;
					case 101:
						num2 = 42;
						break;
					case 23:
						num2 = 31;
						break;
					case 125:
						num2 = 194;
						break;
					case 80:
						num2 = 62;
						break;
					case 45:
						num2 = 48;
						break;
					case 32:
						num2 = 192;
						break;
					case 5:
						num2 = 15;
						break;
					case 52:
						num2 = 68;
						break;
					case 28:
						num2 = 118;
						break;
					case 39:
						num2 = 97;
						break;
					case 26:
						num2 = 249;
						break;
					case 37:
						num2 = 67;
						break;
					case 25:
						num2 = 124;
						break;
					case 64:
						num2 = 147;
						break;
					case 98:
						num2 = 33;
						break;
					case 109:
						num2 = 207;
						break;
					case 33:
						num2 = 39;
						break;
					case 12:
						num2 = 90;
						break;
					case 87:
						num2 = 95;
						break;
					case 78:
						num2 = 81;
						break;
					case 93:
						num2 = 87;
						break;
					default:
						num2 = 17;
						break;
					case 0:
						num2 = 130;
						break;
					case 114:
						num2 = 148;
						break;
					case 60:
						num2 = 65;
						break;
					case 20:
						num2 = 151;
						break;
					case 71:
						num2 = 25;
						break;
					case 130:
						num2 = 195;
						break;
					case 53:
						num2 = 265;
						break;
					case 56:
						num2 = 47;
						break;
					case 119:
						num2 = 170;
						break;
					case 100:
						num2 = 161;
						break;
					case 92:
						num2 = 143;
						break;
					case 91:
						num2 = 228;
						break;
					case 83:
						num2 = 264;
						break;
					case 42:
						num2 = 83;
						break;
					case 124:
						num2 = 231;
						break;
					case 112:
						num2 = 101;
						break;
					case 75:
						num2 = 129;
						break;
					case 11:
						num2 = 109;
						break;
					case 70:
						num2 = 22;
						break;
					case 118:
						num2 = 230;
						break;
					case 96:
						num2 = 44;
						break;
					case 50:
						num2 = 32;
						break;
					case 126:
						num2 = 247;
						break;
					case 127:
						num2 = 20;
						break;
					case 7:
						num2 = 28;
						break;
					case 128:
						num2 = 5;
						break;
					case 85:
						num2 = 73;
						break;
					}
					continue;
				case 158:
					num = 81;
					num2 = 113;
					continue;
				case 67:
				case 272:
					num = 36;
					num2 = 49;
					continue;
				case 69:
					num3 = 12;
					num4 = 42;
					num = 15;
					num2 = 55;
					continue;
				case 151:
					return;
				case 47:
					switch (num4)
					{
					case 16:
						num = 74;
						num2 = 160;
						break;
					case 3:
						num = 20;
						num2 = 46;
						break;
					case 38:
						num = 24;
						num2 = 75;
						break;
					case 11:
						num = 78;
						num2 = 74;
						break;
					case 36:
						num = 6;
						num2 = 172;
						break;
					case 53:
						num = 67;
						num2 = 221;
						break;
					case 43:
						num = 86;
						num2 = 92;
						break;
					case 6:
						num = 0;
						num2 = 60;
						break;
					case 37:
						num = 54;
						num2 = 166;
						break;
					case 45:
						num = 4;
						num2 = 108;
						break;
					case 42:
						num = 3;
						num2 = 226;
						break;
					case 33:
						num = 2;
						num2 = 61;
						break;
					case 48:
						num = 16;
						num2 = 260;
						break;
					case 39:
						num = 83;
						num2 = 107;
						break;
					case 14:
						num = 126;
						num2 = 186;
						break;
					case 0:
						num = 101;
						num2 = 209;
						break;
					case 47:
						num = 104;
						num2 = 171;
						break;
					case 51:
						num = 102;
						num2 = 198;
						break;
					case 32:
						num = 73;
						num2 = 77;
						break;
					case 12:
						num = 11;
						num2 = 63;
						break;
					case 41:
						num = 127;
						num2 = 167;
						break;
					case 54:
						num = 89;
						num2 = 235;
						break;
					case 21:
						num = 93;
						num2 = 135;
						break;
					case 10:
						num = 90;
						num2 = 56;
						break;
					case 49:
						num = 58;
						num2 = 18;
						break;
					case 27:
						num = 64;
						num2 = 201;
						break;
					case 5:
						num = 35;
						num2 = 139;
						break;
					case 58:
						num = 85;
						num2 = 204;
						break;
					case 52:
						num = 112;
						num2 = 137;
						break;
					case 29:
						num = 72;
						num2 = 13;
						break;
					case 35:
						num = 21;
						num2 = 98;
						break;
					case 22:
						num = 42;
						num2 = 131;
						break;
					case 4:
						num = 77;
						num2 = 136;
						break;
					case 7:
						num = 38;
						num2 = 187;
						break;
					case 24:
						num = 33;
						num2 = 252;
						break;
					case 25:
						num = 94;
						num2 = 114;
						break;
					case 40:
						num = 116;
						num2 = 244;
						break;
					case 1:
						num = 48;
						num2 = 206;
						break;
					case 31:
						num = 17;
						num2 = 144;
						break;
					case 19:
						num = 100;
						num2 = 185;
						break;
					case 17:
						num = 120;
						num2 = 93;
						break;
					case 13:
						num = 107;
						num2 = 227;
						break;
					case 15:
						num = 115;
						num2 = 255;
						break;
					case 56:
						num = 43;
						num2 = 232;
						break;
					case 46:
						num = 10;
						num2 = 3;
						break;
					default:
						num2 = 181;
						break;
					case 30:
						num = 65;
						num2 = 152;
						break;
					case 44:
						num = 50;
						num2 = 222;
						break;
					case 26:
						num = 34;
						num2 = 24;
						break;
					case 18:
						num = 22;
						num2 = 270;
						break;
					case 28:
						num = 60;
						num2 = 11;
						break;
					case 23:
						num = 40;
						num2 = 250;
						break;
					case 57:
						num = 66;
						num2 = 159;
						break;
					case 2:
						num = 62;
						num2 = 275;
						break;
					case 9:
						num = 49;
						num2 = 176;
						break;
					case 20:
						num = 59;
						num2 = 85;
						break;
					case 50:
						num = 57;
						num2 = 34;
						break;
					case 8:
						num = 7;
						num2 = 100;
						break;
					case 55:
						num = 79;
						num2 = 79;
						break;
					case 34:
						num = 44;
						num2 = 251;
						break;
					}
					continue;
				case 277:
					num = 92;
					num2 = 168;
					continue;
				case 161:
					return;
				case 237:
					num4 = 31;
					num = 46;
					num2 = 263;
					continue;
				case 58:
					num3 = 14;
					num4 = 22;
					num = 32;
					num2 = 182;
					continue;
				case 264:
					return;
				case 118:
					num2 = 213;
					continue;
				case 220:
					num = 1;
					num2 = 102;
					continue;
				case 109:
					if (num5 <= 12)
					{
						num2 = 111;
						continue;
					}
					num3 = 19;
					num4 = 45;
					num = 68;
					num2 = 66;
					continue;
				case 234:
					num2 = 239;
					continue;
				case 101:
					num3 = 4;
					num4 = 47;
					num = 8;
					num2 = 177;
					continue;
				case 17:
				case 239:
					num4 = 54;
					num = 47;
					num2 = 76;
					continue;
				case 94:
					num3 = 7;
					num4 = 20;
					num = 61;
					num2 = 256;
					continue;
				case 40:
					num = 39;
					num2 = 59;
					continue;
				case 87:
					num3 = 3;
					num4 = 32;
					num = 84;
					num2 = 120;
					continue;
				}
				break;
			}
		}
	}
}
