using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace DXFLib;

[_173A("3DFACE")]
public class DXF3DFace : DXFEntity
{
	[Flags]
	public enum FlagsEnum
	{
		FirstEdgeInvisible = 1,
		SecondEdgeInvisible = 2,
		ThirdEdgeInvisible = 4,
		FourthEdgeInvisible = 8
	}

	private DXFPoint[] ᜀ = new DXFPoint[3]
	{
		new DXFPoint(),
		new DXFPoint(),
		new DXFPoint()
	};

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private FlagsEnum ᜁ;

	public DXFPoint[] Corners => ᜀ;

	public FlagsEnum Flags
	{
		[CompilerGenerated]
		get
		{
			return ᜁ;
		}
		[CompilerGenerated]
		set
		{
			ᜁ = value;
		}
	}

	public override void ParseGroupCode(int groupcode, string value)
	{
		switch (0)
		{
		}
		int num6 = default;
		int num5 = default;
		int num3 = default;
		int num4 = default;
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			int num = 0;
			int num2 = 190;
			while (true)
			{
				int num9;
				switch (num2)
				{
				case 190:
					switch (num)
					{
					default:
						num2 = 20;
						continue;
					case 0:
						break;
					}
					goto case 20;
				case 41:
					num = 54;
					num2 = 45;
					continue;
				case 81:
				{
					num6 = groupcode % 10;
					int num7 = groupcode / 10;
					int num8 = num7;
					num5 = num8;
					num3 = 7;
					num4 = 41;
					num = 24;
					num2 = 131;
					continue;
				}
				case 206:
					num4 = 8;
					num = 17;
					num2 = 3;
					continue;
				case 0:
				case 1:
				case 3:
				case 5:
				case 6:
				case 8:
				case 9:
				case 10:
				case 12:
				case 13:
				case 17:
				case 25:
				case 26:
				case 27:
				case 29:
				case 30:
				case 31:
				case 36:
				case 39:
				case 40:
				case 42:
				case 43:
				case 45:
				case 49:
				case 51:
				case 52:
				case 54:
				case 55:
				case 56:
				case 57:
				case 58:
				case 60:
				case 62:
				case 63:
				case 66:
				case 68:
				case 69:
				case 73:
				case 75:
				case 77:
				case 79:
				case 80:
				case 82:
				case 83:
				case 89:
				case 91:
				case 92:
				case 93:
				case 94:
				case 95:
				case 96:
				case 101:
				case 103:
				case 104:
				case 105:
				case 109:
				case 115:
				case 122:
				case 123:
				case 125:
				case 126:
				case 128:
				case 131:
				case 133:
				case 139:
				case 140:
				case 142:
				case 145:
				case 152:
				case 154:
				case 157:
				case 158:
				case 159:
				case 162:
				case 163:
				case 165:
				case 166:
				case 167:
				case 168:
				case 169:
				case 171:
				case 174:
				case 175:
				case 178:
				case 179:
				case 183:
				case 184:
				case 186:
				case 187:
				case 188:
				case 192:
				case 193:
				case 194:
				case 197:
				case 200:
				case 201:
				case 203:
				case 210:
				case 213:
				case 215:
				case 216:
				case 217:
				case 218:
					num2 = 98;
					continue;
				case 98:
					num2 = num switch
					{
						100 => 16, 
						25 => 72, 
						38 => 4, 
						63 => 121, 
						20 => 59, 
						14 => 85, 
						80 => 211, 
						15 => 156, 
						13 => 124, 
						90 => 136, 
						23 => 37, 
						53 => 141, 
						50 => 116, 
						33 => 22, 
						65 => 53, 
						34 => 14, 
						68 => 153, 
						86 => 181, 
						4 => 149, 
						70 => 143, 
						59 => 177, 
						31 => 100, 
						66 => 127, 
						35 => 196, 
						24 => 97, 
						83 => 199, 
						45 => 164, 
						97 => 11, 
						48 => 223, 
						27 => 107, 
						18 => 118, 
						22 => 84, 
						26 => 90, 
						11 => 108, 
						57 => 182, 
						73 => 87, 
						99 => 221, 
						52 => 114, 
						84 => 35, 
						61 => 204, 
						1 => 46, 
						29 => 138, 
						76 => 172, 
						54 => 50, 
						32 => 88, 
						10 => 132, 
						96 => 33, 
						56 => 130, 
						60 => 198, 
						3 => 48, 
						62 => 47, 
						78 => 102, 
						87 => 23, 
						72 => 214, 
						51 => 137, 
						44 => 67, 
						46 => 147, 
						28 => 70, 
						88 => 212, 
						94 => 18, 
						71 => 146, 
						67 => 113, 
						47 => 34, 
						30 => 205, 
						21 => 160, 
						95 => 134, 
						93 => 170, 
						43 => 19, 
						85 => 185, 
						7 => 78, 
						77 => 119, 
						55 => 222, 
						42 => 7, 
						9 => 64, 
						6 => 74, 
						37 => 195, 
						98 => 208, 
						75 => 106, 
						19 => 117, 
						101 => 151, 
						41 => 71, 
						39 => 112, 
						79 => 32, 
						64 => 176, 
						12 => 191, 
						69 => 180, 
						0 => 21, 
						49 => 15, 
						82 => 219, 
						89 => 65, 
						36 => 44, 
						40 => 76, 
						81 => 144, 
						17 => 155, 
						5 => 220, 
						2 => 189, 
						92 => 111, 
						74 => 206, 
						102 => 81, 
						16 => 110, 
						8 => 202, 
						58 => 24, 
						91 => 129, 
						_ => 150, 
					};
					continue;
				case 156:
					switch (num3)
					{
					default:
						num2 = 86;
						continue;
					case 0:
						break;
					}
					goto case 191;
				case 86:
					num = 40;
					num2 = 216;
					continue;
				case 143:
				case 146:
					base.ParseGroupCode(groupcode, value);
					num3 = 2;
					num4 = 31;
					num = 0;
					num2 = 49;
					continue;
				case 148:
					num = 99;
					num2 = 60;
					continue;
				case 22:
					num9 = ((groupcode <= 33) ? 1 : 0);
					goto IL_1651;
				case 189:
					num = 86;
					num2 = 31;
					continue;
				case 28:
					num = 2;
					num2 = 210;
					continue;
				case 129:
					num4 = 37;
					num = 23;
					num2 = 5;
					continue;
				case 153:
					return;
				case 50:
					num4 = 24;
					num = 75;
					num2 = 133;
					continue;
				case 7:
				case 14:
				case 15:
				case 16:
				case 21:
				case 23:
				case 24:
				case 34:
				case 37:
				case 44:
				case 46:
				case 47:
				case 53:
				case 64:
				case 67:
				case 72:
				case 78:
				case 84:
				case 88:
				case 90:
				case 97:
				case 100:
				case 106:
				case 108:
				case 114:
				case 116:
				case 117:
				case 121:
				case 124:
				case 132:
				case 134:
				case 136:
				case 141:
				case 144:
				case 155:
				case 170:
				case 180:
				case 195:
				case 205:
				case 208:
				case 212:
				case 214:
				case 222:
					num = 83;
					num2 = 217;
					continue;
				case 220:
					num3 = 14;
					num4 = 40;
					num = 49;
					num2 = 115;
					continue;
				case 199:
					switch (num4)
					{
					case 28:
						num = 76;
						num2 = 201;
						break;
					case 37:
						num = 48;
						num2 = 105;
						break;
					case 14:
						num = 96;
						num2 = 175;
						break;
					case 2:
						num = 84;
						num2 = 36;
						break;
					case 11:
						num = 70;
						num2 = 77;
						break;
					case 35:
						num = 39;
						num2 = 95;
						break;
					case 7:
						num = 59;
						num2 = 213;
						break;
					case 33:
						num = 66;
						num2 = 94;
						break;
					case 32:
						num = 4;
						num2 = 10;
						break;
					case 36:
						num = 82;
						num2 = 54;
						break;
					default:
						num2 = 207;
						break;
					case 9:
						num = 102;
						num2 = 168;
						break;
					case 1:
						num = 89;
						num2 = 42;
						break;
					case 13:
						num = 5;
						num2 = 82;
						break;
					case 20:
						num = 18;
						num2 = 25;
						break;
					case 3:
						num = 35;
						num2 = 52;
						break;
					case 25:
						num = 68;
						num2 = 56;
						break;
					case 30:
						num = 73;
						num2 = 203;
						break;
					case 41:
						num = 28;
						num2 = 13;
						break;
					case 27:
						num = 33;
						num2 = 171;
						break;
					case 38:
						num2 = 135;
						break;
					case 0:
						num = 46;
						num2 = 159;
						break;
					case 5:
						num = 80;
						num2 = 57;
						break;
					case 42:
						num = 38;
						num2 = 6;
						break;
					case 40:
						num = 56;
						num2 = 174;
						break;
					case 34:
						num = 15;
						num2 = 104;
						break;
					case 19:
						num = 92;
						num2 = 63;
						break;
					case 10:
						num = 85;
						num2 = 75;
						break;
					case 26:
						num = 16;
						num2 = 139;
						break;
					case 6:
						num = 45;
						num2 = 12;
						break;
					case 31:
						num = 3;
						num2 = 51;
						break;
					case 22:
						num = 14;
						num2 = 128;
						break;
					case 43:
						num = 20;
						num2 = 62;
						break;
					case 4:
						num = 12;
						num2 = 169;
						break;
					case 24:
						num = 71;
						num2 = 187;
						break;
					case 15:
						num = 6;
						num2 = 178;
						break;
					case 23:
						num = 41;
						num2 = 193;
						break;
					case 8:
						num = 51;
						num2 = 126;
						break;
					case 12:
						num = 64;
						num2 = 194;
						break;
					case 21:
						num = 77;
						num2 = 30;
						break;
					case 16:
						num = 21;
						num2 = 125;
						break;
					case 17:
						num = 61;
						num2 = 215;
						break;
					case 29:
						num = 94;
						num2 = 158;
						break;
					case 18:
						num = 67;
						num2 = 55;
						break;
					case 39:
						num = 43;
						num2 = 79;
						break;
					}
					continue;
				case 107:
					if (1 == 0)
					{
					}
					goto case 7;
				case 85:
					num3 = 5;
					num4 = 43;
					num = 22;
					num2 = 8;
					continue;
				case 221:
					num4 = 13;
					num = 65;
					num2 = 184;
					continue;
				case 20:
					num2 = 61;
					continue;
				case 61:
				case 150:
					num4 = 0;
					num = 79;
					num2 = 39;
					continue;
				case 11:
					num2 = 38;
					continue;
				case 138:
					if (true)
					{
						num2 = 173;
						continue;
					}
					goto case 4;
				case 172:
					num9 = 0;
					goto IL_1651;
				case 135:
					if (true)
					{
						num2 = 161;
						continue;
					}
					goto case 99;
				case 120:
					num = 57;
					num2 = 145;
					continue;
				case 2:
					num = 74;
					num2 = 188;
					continue;
				case 198:
					if (0 == 0)
					{
						goto case 129;
					}
					goto case 11;
				case 38:
					num = 91;
					num2 = 66;
					continue;
				case 202:
					num4 = 32;
					num = 11;
					num2 = 192;
					continue;
				case 147:
					switch (num3)
					{
					case 0:
						num4 = 18;
						num = 98;
						num2 = 140;
						break;
					case 14:
						num4 = 22;
						num = 9;
						num2 = 157;
						break;
					case 1:
						num4 = 1;
						num = 69;
						num2 = 93;
						break;
					case 7:
						num4 = 19;
						num = 95;
						num2 = 200;
						break;
					case 2:
						num4 = 23;
						num = 19;
						num2 = 183;
						break;
					case 9:
						num4 = 33;
						num = 42;
						num2 = 166;
						break;
					case 6:
						num4 = 28;
						num = 87;
						num2 = 58;
						break;
					case 11:
						num = 97;
						num2 = 165;
						break;
					case 13:
						num4 = 29;
						num = 36;
						num2 = 167;
						break;
					case 15:
						num4 = 9;
						num = 55;
						num2 = 68;
						break;
					default:
						num2 = 41;
						break;
					case 12:
						num4 = 5;
						num = 47;
						num2 = 218;
						break;
					case 10:
						num4 = 21;
						num = 100;
						num2 = 1;
						break;
					case 3:
						num4 = 15;
						num = 27;
						num2 = 197;
						break;
					case 4:
						num4 = 26;
						num = 31;
						num2 = 103;
						break;
					case 5:
						num4 = 27;
						num = 72;
						num2 = 40;
						break;
					case 8:
						num4 = 25;
						num = 7;
						num2 = 0;
						break;
					}
					continue;
				case 160:
					num3 = 12;
					num4 = 6;
					num = 37;
					num2 = 27;
					continue;
				case 102:
					num4 = 16;
					num = 90;
					num2 = 152;
					continue;
				case 18:
					return;
				case 113:
					if (flag2)
					{
						num2 = 120;
						continue;
					}
					flag = groupcode == 70;
					num3 = 10;
					num4 = 30;
					num = 88;
					num2 = 101;
					continue;
				case 119:
					if (flag)
					{
						num2 = 2;
						continue;
					}
					return;
				case 182:
					num4 = 14;
					num = 30;
					num2 = 109;
					continue;
				case 99:
				case 161:
					num = 29;
					num2 = 29;
					continue;
				case 173:
					num = 8;
					num2 = 17;
					continue;
				case 4:
				case 149:
					num3 = 9;
					num4 = 7;
					num = 53;
					num2 = 179;
					continue;
				case 76:
					num4 = 4;
					num = 44;
					num2 = 154;
					continue;
				case 71:
					if (groupcode < 10)
					{
						num3 = 6;
						num4 = 35;
						num = 26;
						num2 = 122;
					}
					else
					{
						num2 = 148;
					}
					continue;
				case 32:
					switch (num4)
					{
					case 0:
						break;
					default:
						num2 = 28;
						continue;
					}
					goto case 189;
				case 209:
					num = 78;
					num2 = 142;
					continue;
				case 207:
					num = 101;
					num2 = 163;
					continue;
				case 191:
					num4 = 11;
					num = 32;
					num2 = 43;
					continue;
				case 137:
					num3 = 4;
					num4 = 39;
					num = 58;
					num2 = 186;
					continue;
				case 211:
					num3 = 3;
					num4 = 2;
					num = 52;
					num2 = 69;
					continue;
				case 110:
					Flags = (FlagsEnum)Enum.Parse(typeof(FlagsEnum), value);
					num3 = 8;
					num4 = 36;
					num = 10;
					num2 = 91;
					continue;
				case 19:
				case 35:
				case 48:
				case 59:
				case 70:
				case 87:
				case 112:
				case 118:
				case 130:
				case 164:
				case 176:
				case 177:
				case 185:
				case 196:
				case 204:
				case 219:
					num4 = 0;
					num = 25;
					num2 = 123;
					continue;
				case 151:
				case 181:
					num3 = 0;
					num4 = 34;
					num = 50;
					num2 = 162;
					continue;
				case 111:
					switch (num5)
					{
					case 3:
						Corners[num6].Z = double.Parse(value);
						num3 = 1;
						num4 = 20;
						num = 93;
						num2 = 83;
						break;
					case 2:
						Corners[num6].Y = double.Parse(value);
						num3 = 11;
						num4 = 3;
						num = 1;
						num2 = 73;
						break;
					case 1:
						Corners[num6].X = double.Parse(value);
						num4 = 38;
						num = 13;
						num2 = 9;
						break;
					default:
						num2 = 209;
						break;
					}
					continue;
				case 65:
				case 74:
				case 127:
				case 223:
					num3 = 13;
					num4 = 10;
					num = 62;
					num2 = 80;
					continue;
				case 33:
					{
						num3 = 15;
						num4 = 17;
						num = 34;
						num2 = 96;
						continue;
					}
					IL_1651:
					flag2 = (byte)num9 != 0;
					num3 = 0;
					num4 = 12;
					num = 81;
					num2 = 92;
					continue;
				}
				break;
			}
		}
	}
}
