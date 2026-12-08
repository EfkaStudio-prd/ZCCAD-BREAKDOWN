using System.IO;

namespace DXFLib;

public static class TextReaderExtensions
{
	public static void ReadDXFEntry(this TextReader obj, out int? groupcode, out string value)
	{
		switch (0)
		{
		}
		int num4 = default;
		int num3 = default;
		int result = default;
		bool flag2 = default;
		bool flag = default;
		string text = default;
		while (true)
		{
			int num = 0;
			int num2 = 39;
			while (true)
			{
				switch (num2)
				{
				case 39:
					switch (num)
					{
					default:
						num2 = 85;
						continue;
					case 0:
						break;
					}
					goto case 85;
				case 115:
					switch (num4)
					{
					case 3:
						num = 0;
						num2 = 63;
						break;
					default:
						num2 = 124;
						break;
					case 17:
						num = 53;
						num2 = 57;
						break;
					case 22:
						num = 52;
						num2 = 66;
						break;
					case 11:
						num = 8;
						num2 = 92;
						break;
					case 1:
						num = 12;
						num2 = 47;
						break;
					case 12:
						num = 6;
						num2 = 136;
						break;
					case 14:
						num = 48;
						num2 = 104;
						break;
					case 16:
						num = 5;
						num2 = 8;
						break;
					case 0:
						num = 56;
						num2 = 0;
						break;
					case 15:
						num = 26;
						num2 = 77;
						break;
					case 4:
						num = 30;
						num2 = 70;
						break;
					case 6:
						num = 18;
						num2 = 34;
						break;
					case 8:
						num = 22;
						num2 = 74;
						break;
					case 20:
						num = 32;
						num2 = 5;
						break;
					case 18:
						num = 16;
						num2 = 45;
						break;
					case 5:
						num = 51;
						num2 = 53;
						break;
					case 13:
						num = 10;
						num2 = 19;
						break;
					case 2:
						num = 9;
						num2 = 86;
						break;
					case 9:
						num = 38;
						num2 = 62;
						break;
					case 21:
						num = 35;
						num2 = 108;
						break;
					case 7:
						num = 1;
						num2 = 55;
						break;
					case 23:
						num = 11;
						num2 = 130;
						break;
					case 19:
						num = 21;
						num2 = 84;
						break;
					case 10:
						num = 31;
						num2 = 18;
						break;
					}
					continue;
				case 100:
					num3 = 0;
					num4 = 13;
					num = 19;
					num2 = 71;
					continue;
				case 48:
				case 90:
					num3 = 0;
					num4 = 23;
					num = 33;
					num2 = 128;
					continue;
				case 79:
					groupcode = result;
					value = obj.ReadLine();
					num3 = 3;
					num4 = 4;
					num = 17;
					num2 = 88;
					continue;
				case 134:
					if (flag2)
					{
						num2 = 118;
						continue;
					}
					value = null;
					groupcode = null;
					num3 = 5;
					num4 = 2;
					num = 60;
					num2 = 96;
					continue;
				case 85:
					num2 = 114;
					continue;
				case 7:
					num4 = 0;
					num = 3;
					num2 = 60;
					continue;
				case 105:
					if (false)
					{
						goto case 59;
					}
					goto case 95;
				case 132:
					num = 39;
					num2 = 98;
					continue;
				case 101:
					switch (num4)
					{
					case 0:
						break;
					default:
						num2 = 42;
						continue;
					}
					goto case 132;
				case 75:
					num = 2;
					num2 = 32;
					continue;
				case 107:
					if (true)
					{
						num2 = 30;
						continue;
					}
					goto case 37;
				case 40:
				case 54:
				case 61:
				case 82:
				case 99:
				case 113:
				case 125:
					num4 = 20;
					num = 28;
					num2 = 14;
					continue;
				case 20:
					if (1 == 0)
					{
					}
					goto case 1;
				case 114:
				case 117:
					num4 = 0;
					num = 37;
					num2 = 122;
					continue;
				case 126:
					num4 = 9;
					num = 15;
					num2 = 106;
					continue;
				case 118:
					num = 36;
					num2 = 135;
					continue;
				case 120:
					num4 = 21;
					num = 41;
					num2 = 93;
					continue;
				case 50:
					if (true)
					{
						num2 = 127;
						continue;
					}
					goto case 29;
				case 80:
					num4 = 14;
					num = 7;
					num2 = 91;
					continue;
				case 124:
					num = 59;
					num2 = 109;
					continue;
				case 37:
				case 112:
					groupcode = null;
					value = null;
					num3 = 4;
					num4 = 18;
					num = 29;
					num2 = 25;
					continue;
				case 28:
					return;
				case 26:
					if (!flag)
					{
						flag2 = int.TryParse(text.Trim(), out result);
						num3 = 1;
						num4 = 3;
						num = 44;
						num2 = 2;
					}
					else
					{
						num2 = 49;
					}
					continue;
				case 64:
					num4 = 7;
					num = 23;
					num2 = 73;
					continue;
				case 42:
					num = 40;
					num2 = 27;
					continue;
				case 103:
					num4 = 22;
					num = 47;
					num2 = 102;
					continue;
				case 0:
				case 2:
				case 4:
				case 5:
				case 8:
				case 9:
				case 11:
				case 14:
				case 17:
				case 18:
				case 19:
				case 21:
				case 22:
				case 24:
				case 25:
				case 27:
				case 32:
				case 33:
				case 34:
				case 35:
				case 38:
				case 41:
				case 43:
				case 45:
				case 47:
				case 53:
				case 55:
				case 57:
				case 58:
				case 60:
				case 62:
				case 63:
				case 66:
				case 69:
				case 70:
				case 71:
				case 72:
				case 73:
				case 74:
				case 77:
				case 84:
				case 86:
				case 88:
				case 89:
				case 91:
				case 92:
				case 93:
				case 96:
				case 98:
				case 102:
				case 104:
				case 106:
				case 108:
				case 109:
				case 111:
				case 119:
				case 122:
				case 128:
				case 130:
				case 135:
				case 136:
					num2 = 52;
					continue;
				case 52:
					num2 = num switch
					{
						54 => 115, 
						22 => 61, 
						9 => 40, 
						49 => 15, 
						12 => 134, 
						25 => 110, 
						29 => 13, 
						16 => 99, 
						27 => 131, 
						34 => 12, 
						36 => 80, 
						37 => 101, 
						50 => 107, 
						1 => 121, 
						41 => 20, 
						38 => 50, 
						7 => 36, 
						39 => 48, 
						44 => 1, 
						10 => 125, 
						53 => 31, 
						14 => 129, 
						20 => 87, 
						30 => 54, 
						23 => 67, 
						28 => 68, 
						18 => 28, 
						15 => 83, 
						2 => 64, 
						60 => 23, 
						59 => 90, 
						31 => 26, 
						19 => 56, 
						0 => 82, 
						33 => 65, 
						46 => 44, 
						57 => 123, 
						40 => 132, 
						17 => 16, 
						5 => 29, 
						42 => 112, 
						8 => 79, 
						51 => 7, 
						21 => 3, 
						43 => 133, 
						4 => 81, 
						56 => 10, 
						11 => 76, 
						35 => 116, 
						55 => 94, 
						48 => 100, 
						32 => 6, 
						6 => 113, 
						3 => 46, 
						13 => 51, 
						58 => 120, 
						26 => 78, 
						45 => 103, 
						47 => 137, 
						24 => 37, 
						52 => 126, 
						_ => 117, 
					};
					continue;
				case 1:
				case 12:
				case 13:
				case 15:
				case 16:
				case 23:
				case 36:
				case 44:
				case 46:
				case 51:
				case 56:
				case 65:
				case 67:
				case 68:
				case 81:
				case 83:
				case 87:
				case 94:
				case 123:
				case 129:
				case 131:
				case 133:
				case 137:
					num = 54;
					num2 = 72;
					continue;
				case 59:
					num2 = 95;
					continue;
				case 31:
					num = 50;
					num2 = 24;
					continue;
				case 110:
					num4 = 5;
					num = 57;
					num2 = 21;
					continue;
				case 29:
				case 116:
					num3 = 2;
					num4 = 8;
					num = 46;
					num2 = 119;
					continue;
				case 3:
					return;
				case 10:
				case 121:
					text = obj.ReadLine();
					flag = text == null;
					num3 = 6;
					num4 = 12;
					num = 43;
					num2 = 17;
					continue;
				case 76:
					switch (num3)
					{
					case 0:
						break;
					default:
						num2 = 97;
						continue;
					}
					goto case 7;
				case 6:
					switch (num3)
					{
					case 2:
						num4 = 17;
						num = 55;
						num2 = 35;
						break;
					case 4:
						num4 = 19;
						num = 14;
						num2 = 11;
						break;
					case 1:
						num4 = 1;
						num = 27;
						num2 = 33;
						break;
					case 0:
						num4 = 11;
						num = 20;
						num2 = 43;
						break;
					case 3:
						num4 = 6;
						num = 13;
						num2 = 111;
						break;
					case 5:
						num4 = 15;
						num = 49;
						num2 = 69;
						break;
					default:
						num2 = 75;
						break;
					case 6:
						num4 = 10;
						num2 = 59;
						break;
					}
					continue;
				case 95:
					num = 34;
					num2 = 9;
					continue;
				case 78:
					return;
				case 49:
					num = 45;
					num2 = 89;
					continue;
				case 127:
					num = 58;
					num2 = 22;
					continue;
				case 30:
					num = 42;
					num2 = 58;
					continue;
				case 97:
					num = 25;
					num2 = 41;
					continue;
				}
				break;
			}
		}
	}

	internal static string ᜂ(string A_0, int A_1)
	{
		switch (0)
		{
		}
		char[] array = default;
		while (true)
		{
			int num = 0;
			int num2 = 3;
			while (true)
			{
				int num5;
				int num3;
				int num4;
				char[] array2;
				char num6;
				byte b3;
				byte b2;
				byte b;
				switch (num2)
				{
				case 3:
					switch (num)
					{
					default:
						num2 = 2;
						continue;
					case 0:
						break;
					}
					goto case 2;
				case 5:
					num5 = 0;
					if (num5 < 1)
					{
						goto IL_00b4;
					}
					goto IL_01b3;
				case 9:
				case 11:
					num2 = 10;
					continue;
				case 16:
					if (true)
					{
						if (true)
						{
						}
						num2 = 15;
						continue;
					}
					goto case 8;
				case 8:
				case 15:
					num = 1;
					num2 = 14;
					continue;
				case 2:
					num = 3;
					num2 = 6;
					continue;
				case 7:
					array = A_0.ToCharArray();
					num3 = 780512861 + A_1;
					num = 2;
					num2 = 0;
					continue;
				case 10:
					num2 = 4;
					continue;
				case 13:
					if (0 == 0)
					{
						goto case 7;
					}
					goto case 10;
				case 0:
				case 6:
				case 12:
				case 14:
					num2 = 1;
					continue;
				case 1:
					num2 = num switch
					{
						2 => 5, 
						0 => 7, 
						1 => 13, 
						3 => 9, 
						_ => 11, 
					};
					continue;
				case 4:
					{
						num = 0;
						num2 = 12;
						continue;
					}
					IL_01b3:
					num4 = num5;
					array2 = array;
					num6 = array[num4];
					b = (byte)((num6 & 0xFF) ^ num3++);
					b2 = (byte)(((int)num6 >> 8) ^ num3++);
					b3 = b2;
					b2 = b;
					b = b3;
					array2[num4] = (char)((b2 << 8) | b);
					num5++;
					goto IL_00b4;
					IL_00b4:
					if (num5 >= array.Length)
					{
						return string.Intern(new string(array));
					}
					goto IL_01b3;
				}
				break;
			}
		}
	}

	internal static string ᜁ(string A_0, int A_1)
	{
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			int num = 1;
			char[] array = default;
			while (true)
			{
				int num3;
				int num2;
				int num4;
				char[] array2;
				char num5;
				byte b3;
				byte b2;
				byte b;
				switch (num)
				{
				default:
					if (true)
					{
						num = 3;
						break;
					}
					goto case 2;
				case 2:
				case 3:
					array = A_0.ToCharArray();
					num3 = 1079796597 + A_1;
					num = 0;
					break;
				case 0:
					{
						num2 = 0;
						if (num2 < 1)
						{
							goto IL_0075;
						}
						goto IL_007f;
					}
					IL_0075:
					if (num2 >= array.Length)
					{
						return string.Intern(new string(array));
					}
					goto IL_007f;
					IL_007f:
					num4 = num2;
					array2 = array;
					num5 = array[num4];
					b = (byte)((num5 & 0xFF) ^ num3++);
					b2 = (byte)(((int)num5 >> 8) ^ num3++);
					b3 = b2;
					b2 = b;
					b = b3;
					array2[num4] = (char)((b2 << 8) | b);
					num2++;
					goto IL_0075;
				}
			}
		}
		}
	}

	internal static string ᜀ(string A_0, int A_1)
	{
		if (true)
		{
		}
		char[] array = A_0.ToCharArray();
		int num = 828721324 + A_1;
		int num2 = 0;
		if (num2 < 1)
		{
			goto IL_001e;
		}
		goto IL_0026;
		IL_001e:
		if (num2 >= array.Length)
		{
			return string.Intern(new string(array));
		}
		goto IL_0026;
		IL_0026:
		int num3 = num2;
		char num4 = array[num3];
		byte b = (byte)((num4 & 0xFF) ^ num++);
		byte b2 = (byte)(((int)num4 >> 8) ^ num++);
		byte b3 = b2;
		b2 = b;
		b = b3;
		array[num3] = (char)((b2 << 8) | b);
		num2++;
		goto IL_001e;
	}

	internal static string c(string A_0, int A_1)
	{
		char[] array = A_0.ToCharArray();
		int num = 786560533 + A_1;
		int num2 = 0;
		if (num2 >= 1)
		{
			goto IL_0014;
		}
		goto IL_0047;
		IL_0014:
		int num3 = num2;
		char num4 = array[num3];
		byte b = (byte)((num4 & 0xFF) ^ num++);
		byte b2 = (byte)(((int)num4 >> 8) ^ num++);
		byte b3 = b2;
		b2 = b;
		b = b3;
		array[num3] = (char)((b2 << 8) | b);
		num2++;
		goto IL_0047;
		IL_0047:
		if (num2 >= array.Length)
		{
			return string.Intern(new string(array));
		}
		goto IL_0014;
	}
}
