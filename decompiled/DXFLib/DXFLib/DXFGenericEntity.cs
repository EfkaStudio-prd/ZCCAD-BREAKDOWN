using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace DXFLib;

public class DXFGenericEntity : DXFEntity
{
	public class Entry
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int ᜀ;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string ᜁ;

		public int GroupCode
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

		public string Value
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

		public Entry()
		{
		}

		public Entry(int g, string v)
		{
			GroupCode = g;
			Value = v;
		}
	}

	private List<Entry> ᜀ = new List<Entry>();

	public List<Entry> Entries => ᜀ;

	public override void ParseGroupCode(int groupcode, string value)
	{
		int num = 2;
		int num3 = default;
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			case 5:
			case 6:
			case 9:
			case 21:
			case 23:
			case 24:
			case 25:
			case 26:
			case 27:
			case 28:
			case 30:
			case 34:
				num = 0;
				continue;
			case 0:
				num = num3 switch
				{
					0 => 13, 
					7 => 15, 
					8 => 29, 
					3 => 4, 
					5 => 1, 
					11 => 20, 
					2 => 31, 
					12 => 3, 
					9 => 18, 
					4 => 16, 
					1 => 33, 
					6 => 12, 
					10 => 22, 
					_ => 8, 
				};
				continue;
			case 29:
				switch (num2)
				{
				case 2:
					num3 = 3;
					num = 23;
					break;
				default:
					num = 11;
					break;
				case 1:
					num3 = 7;
					num = 28;
					break;
				case 0:
					num3 = 4;
					num = 24;
					break;
				}
				continue;
			case 32:
				if (0 == 0)
				{
					goto case 14;
				}
				goto case 19;
			case 31:
				num2 = 1;
				num3 = 12;
				num = 10;
				continue;
			case 10:
				if (1 == 0)
				{
				}
				goto case 5;
			case 4:
			case 22:
				num = 19;
				continue;
			case 14:
				num3 = 0;
				num = 9;
				continue;
			case 1:
			case 3:
			case 20:
				num3 = 8;
				num = 21;
				continue;
			case 18:
				if (true)
				{
					num = 7;
					continue;
				}
				break;
			case 33:
				if (0 == 0)
				{
					goto case 12;
				}
				goto case 13;
			case 12:
				num3 = 9;
				num = 34;
				continue;
			case 7:
				num3 = 2;
				num = 27;
				continue;
			case 13:
				num = 17;
				continue;
			case 17:
				num3 = 6;
				num = 6;
				continue;
			case 19:
				num = 14;
				continue;
			case 11:
				num3 = 10;
				num = 30;
				continue;
			default:
				num2 = 2;
				num3 = 5;
				num = 25;
				continue;
			case 15:
			case 16:
				break;
			}
			break;
		}
		base.ParseGroupCode(groupcode, value);
		Entries.Add(new Entry(groupcode, value));
	}
}
