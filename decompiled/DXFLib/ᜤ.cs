using System.Runtime.CompilerServices;
using DXFLib;

internal class ᜤ : ᜣ
{
	private DXFLayerRecord ᜀ;

	[SpecialName]
	protected override DXFRecord _1719()
	{
		return ᜀ;
	}

	protected override void _171A(DXFDocument A_0)
	{
		int num = 22;
		int num3 = default;
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			case 19:
				if (true)
				{
					num = 32;
					continue;
				}
				goto case 3;
			case 5:
			case 6:
			case 7:
			case 10:
			case 15:
			case 18:
			case 21:
			case 23:
			case 25:
			case 26:
			case 27:
			case 34:
				num = 20;
				continue;
			case 20:
				num = num3 switch
				{
					1 => 19, 
					12 => 4, 
					3 => 30, 
					10 => 31, 
					9 => 13, 
					7 => 16, 
					8 => 29, 
					0 => 33, 
					2 => 0, 
					5 => 9, 
					6 => 3, 
					11 => 28, 
					4 => 17, 
					_ => 11, 
				};
				continue;
			case 30:
				switch (num2)
				{
				case 0:
					num3 = 10;
					num = 10;
					break;
				default:
					num = 14;
					break;
				case 2:
					num3 = 12;
					num = 23;
					break;
				case 1:
					num3 = 5;
					num = 27;
					break;
				}
				continue;
			case 29:
				num2 = 2;
				num3 = 0;
				num = 2;
				continue;
			case 2:
				if (1 == 0)
				{
				}
				goto case 5;
			case 17:
			case 31:
				num = 12;
				continue;
			case 12:
				if (true)
				{
					num = 1;
					continue;
				}
				goto case 1;
			case 1:
			case 8:
				num3 = 1;
				num = 5;
				continue;
			case 13:
			case 16:
			case 33:
				num3 = 3;
				num = 15;
				continue;
			case 9:
				if (0 == 0)
				{
					break;
				}
				goto case 0;
			case 3:
			case 28:
				num3 = 2;
				num = 7;
				continue;
			case 24:
				num3 = 8;
				num = 25;
				continue;
			case 32:
				num3 = 11;
				num = 21;
				continue;
			case 0:
				num = 24;
				continue;
			case 14:
				num3 = 4;
				num = 26;
				continue;
			default:
				num2 = 0;
				num3 = 9;
				num = 6;
				continue;
			case 4:
				break;
			}
			break;
		}
		ᜀ = new DXFLayerRecord();
		A_0.Tables.Layers.Add(ᜀ);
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
			int num2 = 98;
			while (true)
			{
				switch (num2)
				{
				case 98:
					switch (num)
					{
					default:
						num2 = 163;
						continue;
					case 0:
						break;
					}
					goto case 163;
				case 142:
					return;
				case 21:
					num4 = 4;
					num3 = 0;
					num = 7;
					num2 = 33;
					continue;
				case 63:
					return;
				case 4:
					num3 = 28;
					num = 29;
					num2 = 139;
					continue;
				case 0:
				case 39:
					num = 49;
					num2 = 152;
					continue;
				case 161:
					num = 6;
					num2 = 78;
					continue;
				case 23:
					switch (num3)
					{
					case 7:
						num = 34;
						num2 = 122;
						break;
					case 23:
						num = 25;
						num2 = 156;
						break;
					default:
						num2 = 161;
						break;
					case 28:
						num = 47;
						num2 = 101;
						break;
					case 27:
						num = 22;
						num2 = 18;
						break;
					case 10:
						num = 23;
						num2 = 9;
						break;
					case 3:
						num = 59;
						num2 = 17;
						break;
					case 11:
						num = 30;
						num2 = 31;
						break;
					case 24:
						num2 = 42;
						break;
					case 2:
						num = 75;
						num2 = 32;
						break;
					case 0:
						num = 51;
						num2 = 149;
						break;
					case 13:
						num = 0;
						num2 = 87;
						break;
					case 9:
						num = 73;
						num2 = 157;
						break;
					case 18:
						num = 27;
						num2 = 119;
						break;
					case 5:
						num = 44;
						num2 = 12;
						break;
					case 26:
						num = 26;
						num2 = 64;
						break;
					case 1:
						num = 46;
						num2 = 25;
						break;
					case 25:
						num = 31;
						num2 = 69;
						break;
					case 31:
						num = 71;
						num2 = 66;
						break;
					case 16:
						num = 9;
						num2 = 2;
						break;
					case 4:
						num = 4;
						num2 = 1;
						break;
					case 30:
						num = 68;
						num2 = 58;
						break;
					case 20:
						num = 15;
						num2 = 11;
						break;
					case 19:
						num = 56;
						num2 = 158;
						break;
					case 29:
						num = 16;
						num2 = 13;
						break;
					case 8:
						num = 48;
						num2 = 102;
						break;
					case 6:
						num = 43;
						num2 = 141;
						break;
					case 17:
						num = 11;
						num2 = 90;
						break;
					case 12:
						num = 76;
						num2 = 111;
						break;
					case 15:
						num = 37;
						num2 = 30;
						break;
					case 22:
						num = 74;
						num2 = 108;
						break;
					case 21:
						num = 39;
						num2 = 104;
						break;
					case 32:
						num = 60;
						num2 = 77;
						break;
					case 14:
						num = 45;
						num2 = 27;
						break;
					}
					continue;
				case 155:
					num4 = 5;
					num3 = 18;
					num = 58;
					num2 = 43;
					continue;
				case 117:
					num = 40;
					num2 = 93;
					continue;
				case 145:
					num3 = 1;
					num = 14;
					num2 = 36;
					continue;
				case 65:
					if (true)
					{
					}
					num4 = 10;
					num3 = 5;
					num = 62;
					num2 = 136;
					continue;
				case 37:
					if (0 == 0)
					{
						goto case 53;
					}
					goto case 35;
				case 56:
				case 97:
					num3 = 3;
					num = 50;
					num2 = 6;
					continue;
				case 59:
					num = 33;
					num2 = 135;
					continue;
				case 49:
					if (0 == 0)
					{
						goto case 117;
					}
					goto case 42;
				case 53:
					num = 10;
					num2 = 16;
					continue;
				case 118:
					num = 17;
					num2 = 99;
					continue;
				case 8:
				case 10:
				case 14:
				case 19:
				case 22:
				case 41:
				case 47:
				case 54:
				case 57:
				case 68:
				case 71:
				case 72:
				case 83:
				case 85:
				case 89:
				case 92:
				case 103:
				case 109:
				case 114:
				case 121:
				case 124:
				case 125:
				case 126:
				case 128:
				case 129:
				case 133:
				case 137:
				case 138:
				case 140:
				case 148:
				case 160:
				case 167:
				case 168:
					num = 36;
					num2 = 132;
					continue;
				case 7:
					num3 = 9;
					num = 55;
					num2 = 166;
					continue;
				case 88:
					num4 = 9;
					num3 = 6;
					num = 38;
					num2 = 164;
					continue;
				case 91:
					num = 66;
					num2 = 80;
					continue;
				case 75:
					if (num5 == 6)
					{
						ᜀ.LineType = A_2;
						num4 = 3;
						num3 = 27;
						num = 28;
						num2 = 74;
					}
					else
					{
						num2 = 95;
					}
					continue;
				case 151:
					num = 61;
					num2 = 116;
					continue;
				case 147:
					return;
				case 159:
					num4 = 6;
					num3 = 13;
					num = 1;
					num2 = 96;
					continue;
				case 15:
				case 50:
				case 60:
				case 73:
				case 76:
				case 105:
				case 123:
				case 127:
				case 130:
				case 131:
				case 150:
				case 165:
					num3 = 11;
					num = 54;
					num2 = 45;
					continue;
				case 61:
					num = 57;
					num2 = 29;
					continue;
				case 42:
					num2 = 117;
					continue;
				case 100:
					return;
				case 52:
					num4 = 8;
					num3 = 17;
					num = 63;
					num2 = 84;
					continue;
				case 62:
				case 79:
					num3 = 12;
					num = 2;
					num2 = 153;
					continue;
				case 86:
					if (num5 != 2)
					{
						num2 = 59;
						continue;
					}
					ᜀ.LayerName = A_2;
					num4 = 7;
					num3 = 19;
					num = 35;
					num2 = 3;
					continue;
				case 113:
					if (true)
					{
						num2 = 91;
						continue;
					}
					goto case 56;
				case 34:
					if (num5 == 62)
					{
						ᜀ.Color = int.Parse(A_2);
						num4 = 11;
						num3 = 14;
						num = 72;
						num2 = 40;
					}
					else
					{
						num2 = 118;
					}
					continue;
				case 144:
					num4 = 0;
					num3 = 30;
					num = 13;
					num2 = 94;
					continue;
				case 110:
				case 146:
					base._171B(A_0, A_1, A_2);
					num5 = A_1;
					num4 = 1;
					num3 = 29;
					num = 18;
					num2 = 112;
					continue;
				case 5:
					num3 = 15;
					num = 64;
					num2 = 106;
					continue;
				case 154:
					num4 = 2;
					num3 = 24;
					num = 53;
					num2 = 82;
					continue;
				case 1:
				case 2:
				case 3:
				case 6:
				case 9:
				case 11:
				case 12:
				case 13:
				case 16:
				case 17:
				case 18:
				case 25:
				case 26:
				case 27:
				case 28:
				case 29:
				case 30:
				case 31:
				case 32:
				case 33:
				case 36:
				case 38:
				case 40:
				case 43:
				case 44:
				case 45:
				case 46:
				case 48:
				case 51:
				case 55:
				case 58:
				case 64:
				case 66:
				case 67:
				case 69:
				case 74:
				case 77:
				case 78:
				case 80:
				case 81:
				case 82:
				case 84:
				case 87:
				case 90:
				case 93:
				case 94:
				case 96:
				case 99:
				case 101:
				case 102:
				case 104:
				case 106:
				case 107:
				case 108:
				case 111:
				case 112:
				case 115:
				case 116:
				case 119:
				case 120:
				case 122:
				case 132:
				case 134:
				case 135:
				case 136:
				case 139:
				case 141:
				case 143:
				case 149:
				case 152:
				case 153:
				case 156:
				case 157:
				case 158:
				case 162:
				case 164:
				case 166:
					num2 = 20;
					continue;
				case 20:
					num2 = num switch
					{
						34 => 142, 
						26 => 56, 
						44 => 123, 
						51 => 127, 
						59 => 63, 
						54 => 128, 
						56 => 131, 
						16 => 150, 
						37 => 97, 
						68 => 35, 
						36 => 23, 
						12 => 133, 
						32 => 109, 
						17 => 70, 
						31 => 52, 
						2 => 54, 
						33 => 145, 
						3 => 121, 
						10 => 165, 
						11 => 50, 
						19 => 8, 
						65 => 138, 
						15 => 65, 
						21 => 37, 
						61 => 53, 
						6 => 39, 
						22 => 130, 
						29 => 114, 
						70 => 7, 
						46 => 159, 
						42 => 160, 
						74 => 75, 
						53 => 72, 
						38 => 10, 
						28 => 71, 
						72 => 126, 
						75 => 147, 
						73 => 144, 
						18 => 129, 
						58 => 167, 
						41 => 85, 
						47 => 146, 
						71 => 21, 
						66 => 5, 
						35 => 14, 
						63 => 41, 
						5 => 68, 
						14 => 19, 
						40 => 105, 
						45 => 73, 
						50 => 124, 
						23 => 100, 
						43 => 60, 
						57 => 4, 
						67 => 89, 
						49 => 110, 
						9 => 86, 
						8 => 148, 
						13 => 140, 
						25 => 113, 
						24 => 168, 
						55 => 83, 
						64 => 137, 
						39 => 34, 
						27 => 15, 
						52 => 57, 
						20 => 125, 
						30 => 24, 
						62 => 103, 
						4 => 155, 
						1 => 22, 
						7 => 47, 
						60 => 88, 
						48 => 154, 
						76 => 0, 
						69 => 92, 
						0 => 76, 
						_ => 62, 
					};
					continue;
				case 95:
					num = 70;
					num2 = 44;
					continue;
				case 24:
					switch (num4)
					{
					case 1:
						num3 = 16;
						num = 19;
						num2 = 55;
						break;
					case 7:
						num3 = 23;
						num = 41;
						num2 = 134;
						break;
					case 4:
						num3 = 20;
						num = 65;
						num2 = 38;
						break;
					case 11:
						num3 = 10;
						num = 69;
						num2 = 162;
						break;
					case 10:
						num3 = 21;
						num = 52;
						num2 = 26;
						break;
					case 9:
						num3 = 4;
						num = 32;
						num2 = 46;
						break;
					case 3:
						num3 = 7;
						num = 24;
						num2 = 115;
						break;
					case 8:
						num3 = 22;
						num = 12;
						num2 = 28;
						break;
					case 6:
						num3 = 8;
						num = 67;
						num2 = 51;
						break;
					case 2:
						num3 = 25;
						num = 8;
						num2 = 67;
						break;
					case 0:
						num3 = 31;
						num = 20;
						num2 = 143;
						break;
					case 5:
						num3 = 2;
						num = 42;
						num2 = 48;
						break;
					default:
						num2 = 61;
						break;
					}
					continue;
				case 70:
					num3 = 32;
					num = 5;
					num2 = 81;
					continue;
				case 35:
					num2 = 151;
					continue;
				case 163:
					num2 = 79;
					continue;
				}
				break;
			}
		}
	}
}
