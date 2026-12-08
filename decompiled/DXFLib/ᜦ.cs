using System.Runtime.CompilerServices;
using DXFLib;

internal class ᜦ : ᜣ
{
	private DXFBlockRecord ᜀ;

	[SpecialName]
	protected override DXFRecord _1719()
	{
		return ᜀ;
	}

	protected override void _171A(DXFDocument A_0)
	{
		int num = 9;
		int num3 = default;
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			case 3:
			case 4:
			case 7:
			case 11:
			case 12:
			case 14:
			case 17:
			case 20:
			case 25:
			case 29:
			case 32:
			case 33:
				num = 8;
				continue;
			case 8:
				num = num3 switch
				{
					1 => 13, 
					3 => 31, 
					6 => 1, 
					10 => 6, 
					7 => 15, 
					5 => 16, 
					8 => 24, 
					2 => 23, 
					9 => 30, 
					12 => 27, 
					4 => 19, 
					11 => 22, 
					0 => 26, 
					_ => 2, 
				};
				continue;
			case 1:
				switch (num2)
				{
				case 0:
					num3 = 10;
					num = 14;
					break;
				default:
					num = 21;
					break;
				case 1:
					num3 = 3;
					num = 20;
					break;
				case 2:
					num3 = 12;
					num = 12;
					break;
				}
				continue;
			case 24:
				num2 = 1;
				num3 = 2;
				num = 5;
				continue;
			case 5:
				if (1 == 0)
				{
				}
				goto case 3;
			case 6:
			case 26:
				num = 18;
				continue;
			case 18:
				if (true)
				{
					num = 0;
					continue;
				}
				goto case 0;
			case 0:
			case 10:
				num3 = 1;
				num = 17;
				continue;
			case 15:
			case 16:
			case 23:
				num3 = 6;
				num = 25;
				continue;
			case 30:
				if (true)
				{
					num = 34;
					continue;
				}
				break;
			case 19:
				if (0 == 0)
				{
					goto case 22;
				}
				goto case 13;
			case 22:
				num3 = 9;
				num = 7;
				continue;
			case 34:
				num3 = 8;
				num = 11;
				continue;
			case 13:
				num = 28;
				continue;
			case 28:
				num3 = 11;
				num = 29;
				continue;
			case 21:
				num3 = 0;
				num = 33;
				continue;
			default:
				num2 = 0;
				num3 = 7;
				num = 32;
				continue;
			case 27:
			case 31:
				break;
			}
			break;
		}
		ᜀ = new DXFBlockRecord();
		A_0.Tables.Blocks.Add(ᜀ);
	}

	public override void _171B(DXFDocument A_0, int A_1, string A_2)
	{
		switch (0)
		{
		default:
		{
			int num = 80;
			int num3 = default;
			int num4 = default;
			int num2 = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 40:
					num3 = 11;
					num = 19;
					break;
				case 47:
					ᜀ.BlockName = A_2;
					num4 = 2;
					num2 = 5;
					num3 = 21;
					num = 38;
					break;
				case 64:
					switch (num2)
					{
					case 7:
						num3 = 18;
						num = 11;
						break;
					default:
						num = 53;
						break;
					case 8:
						num3 = 29;
						num = 9;
						break;
					case 12:
						num3 = 13;
						num = 66;
						break;
					case 9:
						num3 = 26;
						num = 71;
						break;
					case 1:
						num3 = 22;
						num = 15;
						break;
					case 5:
						num3 = 10;
						num = 42;
						break;
					case 0:
						num3 = 33;
						num = 3;
						break;
					case 6:
						num3 = 2;
						num = 27;
						break;
					case 3:
						num3 = 6;
						num = 18;
						break;
					case 4:
						num3 = 31;
						num = 5;
						break;
					case 11:
						num3 = 4;
						num = 76;
						break;
					case 10:
						num3 = 24;
						num = 58;
						break;
					case 2:
						num3 = 20;
						num = 70;
						break;
					}
					break;
				case 4:
				case 77:
					base._171B(A_0, A_1, A_2);
					flag = A_1 == 2;
					num4 = 0;
					num2 = 9;
					num3 = 8;
					num = 65;
					break;
				case 55:
				case 72:
					num2 = 0;
					num3 = 15;
					num = 22;
					break;
				case 3:
				case 5:
				case 7:
				case 9:
				case 10:
				case 11:
				case 12:
				case 14:
				case 15:
				case 16:
				case 18:
				case 19:
				case 20:
				case 21:
				case 22:
				case 27:
				case 33:
				case 35:
				case 36:
				case 38:
				case 42:
				case 48:
				case 51:
				case 58:
				case 60:
				case 65:
				case 66:
				case 68:
				case 69:
				case 70:
				case 71:
				case 73:
				case 74:
				case 76:
					num = 24;
					break;
				case 24:
					num = num3 switch
					{
						6 => 77, 
						4 => 55, 
						23 => 64, 
						27 => 17, 
						3 => 32, 
						17 => 49, 
						12 => 28, 
						25 => 1, 
						16 => 23, 
						20 => 8, 
						13 => 4, 
						31 => 47, 
						28 => 6, 
						19 => 43, 
						32 => 59, 
						26 => 62, 
						10 => 0, 
						18 => 78, 
						7 => 25, 
						14 => 52, 
						9 => 72, 
						21 => 37, 
						29 => 45, 
						2 => 57, 
						33 => 61, 
						34 => 26, 
						15 => 30, 
						30 => 29, 
						1 => 13, 
						22 => 34, 
						24 => 56, 
						0 => 2, 
						5 => 44, 
						11 => 50, 
						8 => 67, 
						_ => 75, 
					};
					break;
				case 63:
					num3 = 0;
					num = 69;
					break;
				case 50:
					num3 = 14;
					num = 51;
					break;
				case 46:
				case 54:
					num3 = 5;
					num = 41;
					break;
				case 41:
					if (1 == 0)
					{
					}
					goto case 3;
				case 0:
				case 56:
				case 62:
					num2 = 1;
					num = 79;
					break;
				case 79:
					if (true)
					{
						num = 46;
						break;
					}
					goto case 46;
				case 78:
					if (flag)
					{
						num = 63;
						break;
					}
					return;
				default:
					num2 = 6;
					num3 = 28;
					num = 74;
					break;
				case 53:
					num3 = 30;
					num = 20;
					break;
				case 39:
					num3 = 12;
					num = 48;
					break;
				case 28:
					num2 = 3;
					num3 = 3;
					num = 60;
					break;
				case 2:
					num2 = 2;
					num3 = 32;
					num = 10;
					break;
				case 1:
				case 6:
				case 17:
				case 23:
				case 26:
				case 30:
				case 32:
				case 37:
				case 43:
				case 44:
				case 49:
				case 59:
				case 67:
					num3 = 23;
					num = 73;
					break;
				case 52:
					num4 = 1;
					num2 = 10;
					num3 = 27;
					num = 12;
					break;
				case 31:
					num3 = 7;
					num = 68;
					break;
				case 29:
				case 57:
					num3 = 9;
					num = 16;
					break;
				case 45:
					return;
				case 61:
					if (true)
					{
						num = 39;
						break;
					}
					goto case 4;
				case 13:
					if (0 == 0)
					{
						goto case 50;
					}
					goto case 8;
				case 34:
					switch (num4)
					{
					case 1:
						num2 = 4;
						num3 = 16;
						num = 21;
						break;
					case 2:
						num2 = 8;
						num3 = 17;
						num = 7;
						break;
					case 0:
						num2 = 7;
						num3 = 19;
						num = 35;
						break;
					default:
						num = 31;
						break;
					}
					break;
				case 8:
					num = 40;
					break;
				case 25:
					num2 = 11;
					num3 = 34;
					num = 33;
					break;
				}
			}
		}
		}
	}
}
