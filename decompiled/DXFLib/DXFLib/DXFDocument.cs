using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;

namespace DXFLib;

public class DXFDocument
{
	private enum ᜀ
	{
		ᜀ,
		ᜁ
	}

	private DXFHeader m_ᜀ = new DXFHeader();

	private List<DXFClass> ᜁ = new List<DXFClass>();

	private List<DXFBlock> ᜂ = new List<DXFBlock>();

	private DXFTables ᜃ = new DXFTables();

	private List<DXFEntity> ᜄ = new List<DXFEntity>();

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private EventHandler ᜅ;

	public DXFHeader Header => this.m_ᜀ;

	public List<DXFClass> Classes => ᜁ;

	public List<DXFBlock> Blocks => ᜂ;

	public DXFTables Tables => ᜃ;

	public List<DXFEntity> Entities => ᜄ;

	public event EventHandler OnFileVersionIncompatible
	{
		[CompilerGenerated]
		add
		{
			switch (0)
			{
			}
			EventHandler eventHandler = default;
			int num4 = default;
			int num3 = default;
			EventHandler eventHandler2 = default;
			while (true)
			{
				int num = 0;
				int num2 = 60;
				while (true)
				{
					switch (num2)
					{
					case 60:
						switch (num)
						{
						default:
							num2 = 37;
							continue;
						case 0:
							break;
						}
						goto case 37;
					case 65:
						if (true)
						{
							num2 = 12;
							continue;
						}
						goto case 24;
					case 0:
						num2 = 48;
						continue;
					case 11:
						eventHandler = ᜅ;
						num4 = 2;
						num3 = 2;
						num = 26;
						num2 = 17;
						continue;
					case 74:
						num3 = 6;
						num = 12;
						num2 = 85;
						continue;
					case 6:
					case 52:
						num = 1;
						num2 = 59;
						continue;
					case 4:
					case 18:
					case 33:
					case 35:
					case 43:
					case 46:
					case 51:
					case 55:
					case 58:
					case 68:
					case 71:
					case 83:
					case 86:
						num = 30;
						num2 = 40;
						continue;
					case 1:
					case 5:
					case 7:
					case 9:
					case 10:
					case 17:
					case 19:
					case 21:
					case 25:
					case 26:
					case 30:
					case 31:
					case 32:
					case 34:
					case 36:
					case 38:
					case 40:
					case 44:
					case 45:
					case 47:
					case 49:
					case 53:
					case 56:
					case 57:
					case 59:
					case 61:
					case 64:
					case 69:
					case 72:
					case 75:
					case 76:
					case 77:
					case 79:
					case 80:
					case 82:
					case 84:
					case 85:
						num2 = 87;
						continue;
					case 87:
						num2 = num switch
						{
							9 => 67, 
							27 => 55, 
							3 => 24, 
							33 => 65, 
							4 => 0, 
							17 => 74, 
							18 => 18, 
							1 => 62, 
							35 => 16, 
							13 => 15, 
							22 => 46, 
							26 => 35, 
							14 => 11, 
							2 => 52, 
							31 => 51, 
							21 => 33, 
							30 => 70, 
							19 => 68, 
							29 => 20, 
							10 => 39, 
							8 => 14, 
							12 => 58, 
							0 => 4, 
							15 => 27, 
							34 => 29, 
							7 => 71, 
							36 => 83, 
							6 => 42, 
							11 => 50, 
							23 => 2, 
							28 => 43, 
							16 => 3, 
							24 => 6, 
							25 => 86, 
							5 => 23, 
							20 => 54, 
							32 => 28, 
							_ => 41, 
						};
						continue;
					case 8:
					case 66:
						num2 = 22;
						continue;
					case 24:
					case 42:
						num = 35;
						num2 = 69;
						continue;
					case 48:
						num = 17;
						num2 = 84;
						continue;
					case 27:
					case 62:
						num3 = 11;
						num = 27;
						num2 = 5;
						continue;
					case 22:
						num4 = 1;
						num3 = 7;
						num = 7;
						num2 = 10;
						continue;
					case 81:
						num = 11;
						num2 = 77;
						continue;
					case 16:
					{
						eventHandler2 = eventHandler;
						EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
						eventHandler = Interlocked.CompareExchange(ref ᜅ, value2, eventHandler2);
						num4 = 0;
						num3 = 3;
						num = 18;
						num2 = 7;
						continue;
					}
					case 70:
						switch (num3)
						{
						case 0:
							num = 2;
							num2 = 57;
							break;
						case 5:
							num = 33;
							num2 = 21;
							break;
						case 8:
							if (true)
							{
							}
							num = 29;
							num2 = 9;
							break;
						case 7:
							num = 16;
							num2 = 53;
							break;
						case 6:
							num = 14;
							num2 = 61;
							break;
						case 4:
							num = 20;
							num2 = 25;
							break;
						default:
							num2 = 13;
							break;
						case 1:
							num = 15;
							num2 = 75;
							break;
						case 12:
							num = 5;
							num2 = 36;
							break;
						case 9:
							num = 10;
							num2 = 26;
							break;
						case 11:
							num = 4;
							num2 = 45;
							break;
						case 3:
							num = 8;
							num2 = 19;
							break;
						case 2:
							num = 34;
							num2 = 82;
							break;
						case 10:
							num = 32;
							num2 = 56;
							break;
						}
						continue;
					case 63:
						num = 13;
						num2 = 31;
						continue;
					case 15:
						num3 = 0;
						num = 19;
						num2 = 34;
						continue;
					case 20:
						if (true)
						{
							num2 = 66;
							continue;
						}
						goto case 8;
					case 39:
						return;
					case 50:
						num3 = 8;
						num = 28;
						num2 = 1;
						continue;
					case 13:
						num = 24;
						num2 = 32;
						continue;
					case 78:
						num = 9;
						num2 = 38;
						continue;
					case 67:
						num3 = 1;
						num = 36;
						num2 = 64;
						continue;
					case 41:
					case 73:
						num3 = 0;
						num = 23;
						num2 = 72;
						continue;
					case 12:
						num = 3;
						num2 = 47;
						continue;
					case 2:
						switch (num3)
						{
						case 0:
							break;
						default:
							num2 = 63;
							continue;
						}
						goto case 15;
					case 23:
						if (false)
						{
							goto case 0;
						}
						goto case 11;
					case 54:
						switch (num4)
						{
						case 0:
							num3 = 10;
							num = 31;
							num2 = 44;
							break;
						case 1:
							num3 = 9;
							num = 22;
							num2 = 30;
							break;
						case 2:
							num3 = 5;
							num = 25;
							num2 = 49;
							break;
						default:
							num2 = 78;
							break;
						}
						continue;
					case 37:
						num2 = 73;
						continue;
					case 28:
						if ((object)eventHandler == eventHandler2)
						{
							num2 = 81;
							continue;
						}
						goto case 16;
					case 3:
					case 14:
					case 29:
						num3 = 4;
						num = 0;
						num2 = 76;
						continue;
					}
					break;
				}
			}
		}
		[CompilerGenerated]
		remove
		{
			switch (0)
			{
			}
			int num3 = default;
			EventHandler eventHandler = default;
			EventHandler eventHandler2 = default;
			int num4 = default;
			while (true)
			{
				int num = 0;
				int num2 = 4;
				while (true)
				{
					switch (num2)
					{
					case 4:
						switch (num)
						{
						default:
							num2 = 80;
							continue;
						case 0:
							break;
						}
						goto case 80;
					case 77:
						if (0 == 0)
						{
							goto case 14;
						}
						goto case 18;
					case 57:
					case 69:
						num3 = 0;
						num = 9;
						num2 = 28;
						continue;
					case 64:
						return;
					case 19:
						if ((object)eventHandler == eventHandler2)
						{
							num2 = 87;
							continue;
						}
						goto case 35;
					case 78:
						num3 = 11;
						num = 4;
						num2 = 7;
						continue;
					case 14:
						num = 11;
						num2 = 74;
						continue;
					case 0:
					case 32:
						num4 = 2;
						num3 = 7;
						num2 = 2;
						continue;
					case 68:
						num3 = 8;
						num = 3;
						num2 = 30;
						continue;
					case 25:
						num = 10;
						num2 = 52;
						continue;
					case 60:
					case 67:
					case 83:
						num3 = 6;
						num = 35;
						num2 = 17;
						continue;
					case 58:
						if (false)
						{
							goto case 2;
						}
						goto case 41;
					case 18:
						num2 = 22;
						continue;
					case 11:
						switch (num3)
						{
						case 0:
							break;
						default:
							num2 = 31;
							continue;
						}
						goto case 68;
					case 2:
						num2 = 41;
						continue;
					case 1:
					case 5:
					case 6:
					case 7:
					case 8:
					case 9:
					case 10:
					case 12:
					case 15:
					case 17:
					case 20:
					case 23:
					case 24:
					case 27:
					case 28:
					case 30:
					case 37:
					case 40:
					case 42:
					case 45:
					case 48:
					case 50:
					case 51:
					case 52:
					case 53:
					case 54:
					case 55:
					case 65:
					case 71:
					case 73:
					case 74:
					case 75:
					case 76:
					case 79:
					case 81:
					case 82:
					case 86:
						num2 = 34;
						continue;
					case 34:
						num2 = num switch
						{
							22 => 77, 
							25 => 64, 
							36 => 32, 
							34 => 19, 
							18 => 66, 
							3 => 70, 
							4 => 47, 
							6 => 49, 
							13 => 18, 
							20 => 26, 
							33 => 56, 
							32 => 21, 
							21 => 39, 
							11 => 0, 
							9 => 11, 
							28 => 62, 
							12 => 36, 
							8 => 61, 
							5 => 33, 
							29 => 83, 
							26 => 44, 
							31 => 68, 
							2 => 67, 
							7 => 46, 
							16 => 72, 
							24 => 14, 
							15 => 78, 
							0 => 3, 
							14 => 60, 
							17 => 63, 
							1 => 84, 
							10 => 43, 
							30 => 35, 
							23 => 59, 
							19 => 85, 
							35 => 29, 
							27 => 16, 
							_ => 57, 
						};
						continue;
					case 61:
						if (true)
						{
							num2 = 38;
							continue;
						}
						goto case 0;
					case 33:
						switch (num4)
						{
						case 2:
							num3 = 3;
							num = 12;
							num2 = 15;
							break;
						case 1:
							num3 = 2;
							num = 19;
							num2 = 20;
							break;
						default:
							num2 = 25;
							break;
						case 0:
							num3 = 0;
							num = 32;
							num2 = 23;
							break;
						}
						continue;
					case 80:
						num2 = 69;
						continue;
					case 41:
						num = 23;
						num2 = 75;
						continue;
					case 44:
						switch (num3)
						{
						case 1:
							num = 36;
							num2 = 82;
							break;
						case 11:
							num = 7;
							num2 = 8;
							break;
						case 4:
							num = 14;
							num2 = 10;
							break;
						case 8:
							num = 33;
							num2 = 48;
							break;
						default:
							num2 = 13;
							break;
						case 10:
							num = 13;
							num2 = 24;
							break;
						case 0:
							num = 34;
							num2 = 27;
							break;
						case 5:
							num = 8;
							num2 = 12;
							break;
						case 7:
							num = 2;
							num2 = 50;
							break;
						case 2:
							num = 30;
							num2 = 9;
							break;
						case 3:
							num = 25;
							num2 = 42;
							break;
						case 12:
							num = 29;
							num2 = 1;
							break;
						case 6:
							num = 5;
							num2 = 79;
							break;
						case 9:
							num = 20;
							num2 = 53;
							break;
						}
						continue;
					case 13:
						num = 28;
						num2 = 65;
						continue;
					case 35:
					{
						eventHandler2 = eventHandler;
						EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
						eventHandler = Interlocked.CompareExchange(ref ᜅ, value2, eventHandler2);
						num4 = 0;
						num3 = 12;
						num = 6;
						num2 = 73;
						continue;
					}
					case 31:
						num = 31;
						num2 = 51;
						continue;
					case 3:
					case 21:
					case 29:
					case 36:
					case 47:
					case 49:
					case 59:
					case 63:
					case 66:
					case 70:
					case 72:
					case 84:
					case 85:
						num = 26;
						num2 = 5;
						continue;
					case 87:
						num = 15;
						num2 = 55;
						continue;
					case 46:
						num3 = 5;
						num = 0;
						num2 = 76;
						continue;
					case 38:
						num = 27;
						num2 = 86;
						continue;
					case 22:
						num = 24;
						num2 = 54;
						continue;
					case 26:
					case 39:
						eventHandler = ᜅ;
						num4 = 1;
						num3 = 4;
						num = 18;
						if (true)
						{
						}
						num2 = 71;
						continue;
					case 16:
						num3 = 10;
						num = 16;
						num2 = 37;
						continue;
					case 43:
						num3 = 9;
						num = 17;
						num2 = 81;
						continue;
					case 56:
					case 62:
						num = 21;
						num2 = 45;
						continue;
					}
					break;
				}
			}
		}
	}

	public void Load(string filename)
	{
		int num = 25;
		int num3 = default;
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			case 1:
			case 2:
			case 6:
			case 9:
			case 10:
			case 12:
			case 13:
			case 14:
			case 23:
			case 26:
			case 28:
			case 33:
				num = 18;
				continue;
			case 18:
				num = num3 switch
				{
					1 => 22, 
					2 => 20, 
					5 => 8, 
					10 => 5, 
					7 => 30, 
					4 => 15, 
					12 => 4, 
					0 => 0, 
					3 => 21, 
					11 => 3, 
					9 => 29, 
					6 => 16, 
					8 => 32, 
					_ => 7, 
				};
				continue;
			case 8:
				switch (num2)
				{
				case 0:
					num3 = 10;
					num = 33;
					break;
				default:
					num = 17;
					break;
				case 2:
					num3 = 2;
					num = 9;
					break;
				case 1:
					num3 = 11;
					num = 23;
					break;
				}
				continue;
			case 31:
				if (0 == 0)
				{
					goto case 27;
				}
				goto case 24;
			case 4:
				num2 = 2;
				num3 = 0;
				num = 19;
				continue;
			case 19:
				if (1 == 0)
				{
				}
				goto case 1;
			case 5:
			case 32:
				num = 24;
				continue;
			case 27:
				num3 = 1;
				num = 2;
				continue;
			case 0:
			case 15:
			case 30:
				num3 = 5;
				num = 26;
				continue;
			case 21:
				if (true)
				{
					num = 11;
					continue;
				}
				break;
			case 29:
				if (0 == 0)
				{
					goto case 16;
				}
				goto case 22;
			case 16:
				num3 = 3;
				num = 14;
				continue;
			case 11:
				num3 = 12;
				num = 1;
				continue;
			case 22:
				num = 34;
				continue;
			case 34:
				num3 = 6;
				num = 10;
				continue;
			case 24:
				num = 27;
				continue;
			case 17:
				num3 = 8;
				num = 6;
				continue;
			default:
				num2 = 0;
				num3 = 7;
				num = 12;
				continue;
			case 3:
			case 20:
				break;
			}
			break;
		}
		FileStream fileStream = new FileStream(filename, FileMode.Open);
		Load(fileStream);
		fileStream.Close();
	}

	public void Load(Stream file)
	{
		int a_ = 14;
		switch (0)
		{
		}
		int num3 = default;
		int num4 = default;
		int a_3 = default;
		int a_4 = default;
		bool flag10 = default;
		bool flag6 = default;
		bool hasValue = default;
		int? groupcode = default;
		bool flag8 = default;
		bool flag3 = default;
		_1738 obj = default;
		string value = default;
		ᜀ ᜀ2 = default;
		ᜀ ᜀ3 = default;
		bool flag9 = default;
		bool flag = default;
		Dictionary<string, _1738> dictionary = default;
		int? num6 = default;
		int num7 = default;
		bool flag2 = default;
		TextReader obj2 = default;
		CultureInfo currentCulture = default;
		bool flag7 = default;
		bool flag5 = default;
		bool flag4 = default;
		while (true)
		{
			int a_2 = 18;
			int num = 0;
			int num2 = 19;
			while (true)
			{
				int num5;
				int num8;
				int num9;
				switch (num2)
				{
				case 19:
					switch (num)
					{
					default:
						num2 = 174;
						continue;
					case 0:
						break;
					}
					goto case 174;
				case 530:
					num3 = 44;
					num4 = 59;
					num = 44;
					num2 = 304;
					continue;
				case 8:
					num = 155;
					num2 = 251;
					continue;
				case 299:
					num3 = 3;
					num4 = 83;
					num = 188;
					num2 = 179;
					continue;
				case 0:
				case 4:
				case 9:
				case 20:
				case 26:
				case 37:
				case 40:
				case 42:
				case 48:
				case 107:
				case 109:
				case 110:
				case 112:
				case 114:
				case 122:
				case 123:
				case 129:
				case 142:
				case 145:
				case 164:
				case 165:
				case 176:
				case 186:
				case 202:
				case 245:
				case 257:
				case 263:
				case 281:
				case 285:
				case 290:
				case 291:
				case 292:
				case 303:
				case 336:
				case 343:
				case 346:
				case 354:
				case 357:
				case 374:
				case 377:
				case 390:
				case 391:
				case 434:
				case 479:
				case 503:
				case 518:
				case 527:
				case 541:
				case 547:
					num4 = 102;
					num = 177;
					num2 = 104;
					continue;
				case 280:
					num5 = ((Header.AutoCADVersion != TextReaderExtensions.ᜂ(TextReaderExtensions.ᜁ(TextReaderExtensions.ᜀ(TextReaderExtensions.c("菀ﾲπ\u0731\u0330༥", a_), a_2), a_3), a_4)) ? 1 : 0);
					goto IL_13a5;
				case 413:
					try
					{
						num2 = 38;
						while (true)
						{
							switch (num2)
							{
							default:
								num4 = 0;
								num = 13;
								num2 = 47;
								continue;
							case 15:
							case 34:
							case 48:
							case 57:
								num4 = 4;
								num = 0;
								num2 = 30;
								continue;
							case 32:
							case 51:
								flag10 = ᜅ != null;
								num3 = 0;
								num4 = 5;
								num = 15;
								num2 = 1;
								continue;
							case 46:
								ᜅ(this, EventArgs.Empty);
								num3 = 1;
								num4 = 10;
								num = 18;
								num2 = 35;
								continue;
							case 59:
								num = 23;
								num2 = 7;
								continue;
							case 21:
								switch (num4)
								{
								case 6:
									num = 16;
									num2 = 63;
									break;
								case 5:
									num = 3;
									num2 = 40;
									break;
								case 2:
									num = 4;
									num2 = 31;
									break;
								case 7:
									num = 14;
									num2 = 12;
									break;
								case 3:
									num = 2;
									num2 = 45;
									break;
								case 8:
									num = 25;
									num2 = 49;
									break;
								default:
									num2 = 36;
									break;
								case 0:
									num = 9;
									num2 = 25;
									break;
								case 9:
									num = 8;
									num2 = 0;
									break;
								case 10:
									num = 21;
									num2 = 29;
									break;
								case 11:
									num = 12;
									num2 = 53;
									break;
								case 4:
									num = 6;
									num2 = 60;
									break;
								case 1:
									num = 17;
									num2 = 6;
									break;
								}
								continue;
							case 39:
								num3 = 2;
								num4 = 7;
								num = 26;
								num2 = 61;
								continue;
							case 24:
								num3 = 3;
								num4 = 1;
								num = 27;
								num2 = 43;
								continue;
							case 11:
							case 22:
								num = 19;
								num2 = 54;
								continue;
							case 2:
							case 3:
							case 8:
							case 10:
							case 17:
							case 20:
							case 27:
							case 28:
							case 41:
							case 42:
							case 50:
							case 52:
								num = 5;
								num2 = 5;
								continue;
							case 26:
								switch (num3)
								{
								case 2:
									num4 = 11;
									num = 28;
									num2 = 44;
									break;
								case 3:
									num4 = 9;
									num = 22;
									num2 = 37;
									break;
								default:
									num2 = 62;
									break;
								case 1:
									num4 = 8;
									num = 20;
									num2 = 16;
									break;
								case 0:
									num4 = 3;
									num = 11;
									num2 = 13;
									break;
								}
								continue;
							case 18:
								num4 = 2;
								num = 24;
								num2 = 58;
								continue;
							case 62:
								num = 10;
								num2 = 23;
								continue;
							case 36:
								num = 1;
								num2 = 4;
								continue;
							case 9:
								num4 = 6;
								num = 7;
								num2 = 56;
								continue;
							case 0:
							case 1:
							case 4:
							case 5:
							case 6:
							case 7:
							case 12:
							case 13:
							case 16:
							case 23:
							case 25:
							case 29:
							case 30:
							case 31:
							case 35:
							case 37:
							case 40:
							case 43:
							case 44:
							case 45:
							case 47:
							case 49:
							case 53:
							case 54:
							case 56:
							case 58:
							case 60:
							case 61:
							case 63:
								num2 = 14;
								continue;
							case 14:
								num2 = num switch
								{
									14 => 15, 
									26 => 41, 
									28 => 17, 
									16 => 39, 
									27 => 50, 
									20 => 8, 
									12 => 46, 
									0 => 52, 
									21 => 34, 
									13 => 3, 
									17 => 48, 
									25 => 24, 
									5 => 21, 
									11 => 20, 
									10 => 18, 
									19 => 51, 
									9 => 11, 
									7 => 2, 
									23 => 9, 
									18 => 10, 
									4 => 32, 
									6 => 26, 
									22 => 28, 
									24 => 27, 
									3 => 57, 
									15 => 42, 
									1 => 22, 
									2 => 19, 
									8 => 33, 
									_ => 55, 
								};
								continue;
							case 19:
								if (flag10)
								{
									num2 = 59;
									continue;
								}
								goto case 24;
							case 33:
								break;
							}
							break;
						}
					}
					catch (Exception)
					{
					}
					flag6 = true;
					num3 = 9;
					num4 = 10;
					num = 85;
					num2 = 217;
					continue;
				case 205:
					num = 92;
					num2 = 515;
					continue;
				case 247:
				case 340:
					a_3 = 6;
					num4 = 0;
					num = 254;
					num2 = 485;
					continue;
				case 5:
				case 365:
					hasValue = groupcode.HasValue;
					num3 = 5;
					num4 = 48;
					num = 227;
					num2 = 311;
					continue;
				case 50:
					num4 = 94;
					num = 50;
					num2 = 152;
					continue;
				case 193:
					num = 108;
					num2 = 18;
					continue;
				case 11:
					num8 = 0;
					goto IL_17c9;
				case 54:
					switch (num3)
					{
					case 2:
						num4 = 4;
						num = 111;
						num2 = 171;
						break;
					case 15:
						num4 = 55;
						num = 134;
						num2 = 258;
						break;
					default:
						num2 = 139;
						break;
					case 5:
						num4 = 38;
						num = 221;
						num2 = 306;
						break;
					case 40:
						num4 = 74;
						num = 240;
						num2 = 429;
						break;
					case 27:
						num4 = 44;
						num = 56;
						num2 = 68;
						break;
					case 30:
						num4 = 7;
						num = 197;
						num2 = 330;
						break;
					case 21:
						num4 = 26;
						num = 41;
						num2 = 475;
						break;
					case 32:
						num4 = 25;
						num = 161;
						num2 = 241;
						break;
					case 47:
						num4 = 15;
						num = 242;
						num2 = 509;
						break;
					case 0:
						num4 = 14;
						num = 86;
						num2 = 185;
						break;
					case 8:
						num4 = 58;
						num = 237;
						num2 = 278;
						break;
					case 25:
						num4 = 116;
						num = 207;
						num2 = 428;
						break;
					case 7:
						num4 = 104;
						num = 175;
						num2 = 84;
						break;
					case 28:
						num4 = 54;
						num = 59;
						num2 = 235;
						break;
					case 23:
						num4 = 111;
						num = 42;
						num2 = 207;
						break;
					case 39:
						num4 = 65;
						num = 112;
						num2 = 460;
						break;
					case 46:
						num4 = 9;
						num = 232;
						num2 = 402;
						break;
					case 17:
						num4 = 61;
						num = 257;
						num2 = 436;
						break;
					case 42:
						num4 = 35;
						num = 172;
						num2 = 539;
						break;
					case 34:
						num4 = 23;
						num = 117;
						num2 = 55;
						break;
					case 44:
						num4 = 6;
						num = 78;
						num2 = 396;
						break;
					case 29:
						num4 = 73;
						num = 162;
						num2 = 137;
						break;
					case 19:
						num4 = 34;
						num = 135;
						num2 = 182;
						break;
					case 1:
						num4 = 78;
						num = 20;
						num2 = 265;
						break;
					case 33:
						num4 = 18;
						num = 52;
						num2 = 481;
						break;
					case 36:
						num4 = 113;
						num = 30;
						num2 = 85;
						break;
					case 4:
						num4 = 49;
						num = 157;
						num2 = 319;
						break;
					case 38:
						num4 = 96;
						num = 164;
						num2 = 284;
						break;
					case 6:
						num4 = 51;
						num = 93;
						num2 = 87;
						break;
					case 24:
						num4 = 11;
						num = 245;
						num2 = 382;
						break;
					case 3:
						num4 = 60;
						num = 231;
						num2 = 29;
						break;
					case 20:
						num4 = 112;
						num = 255;
						num2 = 60;
						break;
					case 18:
						num4 = 106;
						num = 186;
						num2 = 86;
						break;
					case 9:
						num4 = 0;
						num = 138;
						num2 = 420;
						break;
					case 11:
						num4 = 42;
						num = 128;
						num2 = 214;
						break;
					case 22:
						num4 = 105;
						num = 101;
						num2 = 80;
						break;
					case 45:
						num4 = 29;
						num = 133;
						num2 = 504;
						break;
					case 26:
						num4 = 8;
						num = 152;
						num2 = 64;
						break;
					case 43:
						num4 = 97;
						num = 198;
						num2 = 372;
						break;
					case 12:
						num4 = 110;
						num = 213;
						num2 = 337;
						break;
					case 48:
						num4 = 52;
						num = 82;
						num2 = 406;
						break;
					case 37:
						num4 = 12;
						num = 156;
						num2 = 250;
						break;
					case 16:
						num4 = 95;
						num = 187;
						num2 = 409;
						break;
					case 35:
						num4 = 109;
						num = 203;
						num2 = 72;
						break;
					case 31:
						num4 = 20;
						num = 183;
						num2 = 52;
						break;
					case 14:
						num4 = 2;
						num = 184;
						num2 = 224;
						break;
					case 41:
						num4 = 72;
						num = 205;
						num2 = 467;
						break;
					case 10:
						num4 = 32;
						num = 142;
						num2 = 172;
						break;
					case 13:
						num4 = 101;
						num = 174;
						num2 = 63;
						break;
					}
					continue;
				case 139:
					num = 123;
					num2 = 239;
					continue;
				case 130:
					num4 = 50;
					num = 95;
					num2 = 305;
					continue;
				case 166:
					num = 5;
					num2 = 262;
					continue;
				case 106:
					num3 = 48;
					num4 = 30;
					num = 148;
					num2 = 27;
					continue;
				case 266:
					num3 = 0;
					num4 = 16;
					num = 75;
					num2 = 157;
					continue;
				case 7:
					num = 94;
					num2 = 199;
					continue;
				case 150:
					num3 = 6;
					num4 = 114;
					num = 29;
					num2 = 169;
					continue;
				case 147:
					num = 6;
					num2 = 234;
					continue;
				case 407:
					num = 55;
					num2 = 313;
					continue;
				case 328:
					if (Header.AutoCADVersion != null)
					{
						num2 = 126;
						continue;
					}
					num3 = 39;
					num4 = 118;
					num = 182;
					num2 = 459;
					continue;
				case 322:
					num = 122;
					num2 = 519;
					continue;
				case 345:
					num3 = 22;
					num4 = 69;
					num = 216;
					num2 = 25;
					continue;
				case 260:
					num = 130;
					num2 = 334;
					continue;
				case 159:
					num = 81;
					num2 = 34;
					continue;
				case 253:
				case 373:
					num4 = 80;
					num = 84;
					num2 = 378;
					continue;
				case 380:
					if (true)
					{
						num2 = 260;
						continue;
					}
					goto case 253;
				case 360:
					if (true)
					{
						num2 = 468;
						continue;
					}
					goto case 338;
				case 77:
					switch (num4)
					{
					case 5:
						num = 18;
						num2 = 242;
						break;
					case 43:
						num = 49;
						num2 = 15;
						break;
					case 63:
						num = 260;
						num2 = 46;
						break;
					case 31:
						num = 17;
						num2 = 118;
						break;
					case 22:
						num = 258;
						num2 = 321;
						break;
					case 80:
						num = 120;
						num2 = 325;
						break;
					case 111:
						num = 47;
						num2 = 180;
						break;
					case 17:
						num = 150;
						num2 = 294;
						break;
					case 52:
						num = 32;
						num2 = 300;
						break;
					case 81:
						num = 33;
						num2 = 551;
						break;
					case 29:
						num = 69;
						num2 = 476;
						break;
					case 95:
						num2 = 360;
						break;
					case 3:
						num = 168;
						num2 = 221;
						break;
					default:
						num2 = 147;
						break;
					case 75:
						num = 160;
						num2 = 168;
						break;
					case 37:
						num = 137;
						num2 = 469;
						break;
					case 33:
						num = 143;
						num2 = 36;
						break;
					case 21:
						num = 236;
						num2 = 307;
						break;
					case 14:
						num = 246;
						num2 = 81;
						break;
					case 97:
						num = 218;
						num2 = 95;
						break;
					case 106:
						num = 99;
						num2 = 482;
						break;
					case 112:
						num = 248;
						num2 = 173;
						break;
					case 35:
						num = 102;
						num2 = 408;
						break;
					case 101:
						num = 165;
						num2 = 418;
						break;
					case 78:
						num = 54;
						num2 = 70;
						break;
					case 38:
						num = 66;
						num2 = 16;
						break;
					case 6:
						num = 4;
						num2 = 58;
						break;
					case 58:
						num = 147;
						num2 = 3;
						break;
					case 7:
						num = 210;
						num2 = 195;
						break;
					case 91:
						num = 253;
						num2 = 223;
						break;
					case 28:
						num = 230;
						num2 = 430;
						break;
					case 118:
						num = 107;
						num2 = 189;
						break;
					case 30:
						num = 125;
						num2 = 536;
						break;
					case 16:
						num = 132;
						num2 = 528;
						break;
					case 68:
						num = 34;
						num2 = 49;
						break;
					case 11:
						num = 121;
						num2 = 111;
						break;
					case 57:
						num = 250;
						num2 = 422;
						break;
					case 13:
						num = 145;
						num2 = 198;
						break;
					case 79:
						num = 22;
						num2 = 75;
						break;
					case 20:
						num = 35;
						num2 = 457;
						break;
					case 18:
						num = 229;
						num2 = 10;
						break;
					case 51:
						num = 37;
						num2 = 353;
						break;
					case 8:
						num = 53;
						num2 = 148;
						break;
					case 113:
						num = 91;
						num2 = 417;
						break;
					case 64:
						num = 98;
						num2 = 288;
						break;
					case 46:
						num = 114;
						num2 = 136;
						break;
					case 88:
						num = 166;
						num2 = 283;
						break;
					case 99:
						num = 223;
						num2 = 132;
						break;
					case 89:
						num = 124;
						num2 = 73;
						break;
					case 34:
						num = 247;
						num2 = 65;
						break;
					case 40:
						num = 76;
						num2 = 324;
						break;
					case 50:
						num = 115;
						num2 = 487;
						break;
					case 74:
						num = 262;
						num2 = 366;
						break;
					case 71:
						num = 202;
						num2 = 488;
						break;
					case 26:
						num = 195;
						num2 = 543;
						break;
					case 110:
						num = 243;
						num2 = 443;
						break;
					case 115:
						num = 3;
						num2 = 384;
						break;
					case 61:
						num = 31;
						num2 = 167;
						break;
					case 25:
						num = 141;
						num2 = 358;
						break;
					case 47:
						num = 264;
						num2 = 310;
						break;
					case 90:
						num = 194;
						num2 = 225;
						break;
					case 98:
						num = 64;
						num2 = 480;
						break;
					case 83:
						num = 39;
						num2 = 492;
						break;
					case 87:
						num = 131;
						num2 = 102;
						break;
					case 49:
						num = 249;
						num2 = 56;
						break;
					case 69:
						num = 241;
						num2 = 297;
						break;
					case 45:
						num = 180;
						num2 = 433;
						break;
					case 108:
						num = 146;
						num2 = 461;
						break;
					case 2:
						num = 61;
						num2 = 385;
						break;
					case 55:
						num = 24;
						num2 = 103;
						break;
					case 0:
						num = 220;
						num2 = 219;
						break;
					case 105:
						num = 127;
						num2 = 181;
						break;
					case 107:
						num = 45;
						num2 = 439;
						break;
					case 72:
						num = 140;
						num2 = 1;
						break;
					case 66:
						num = 193;
						num2 = 287;
						break;
					case 86:
						num = 28;
						num2 = 347;
						break;
					case 56:
						num = 233;
						num2 = 237;
						break;
					case 92:
						num = 79;
						num2 = 232;
						break;
					case 15:
						num = 21;
						num2 = 41;
						break;
					case 114:
						num = 12;
						num2 = 359;
						break;
					case 117:
						num = 113;
						num2 = 76;
						break;
					case 67:
						num = 196;
						num2 = 138;
						break;
					case 4:
						num = 8;
						num2 = 268;
						break;
					case 36:
						num = 151;
						num2 = 43;
						break;
					case 116:
						num = 40;
						num2 = 440;
						break;
					case 42:
						num = 173;
						num2 = 96;
						break;
					case 32:
						num = 261;
						num2 = 494;
						break;
					case 59:
						num = 104;
						num2 = 364;
						break;
					case 62:
						num = 153;
						num2 = 312;
						break;
					case 94:
						num = 16;
						num2 = 355;
						break;
					case 60:
						num = 189;
						num2 = 175;
						break;
					case 39:
						num = 201;
						num2 = 421;
						break;
					case 23:
						num = 80;
						num2 = 229;
						break;
					case 119:
						num = 235;
						num2 = 403;
						break;
					case 19:
						num = 90;
						num2 = 279;
						break;
					case 82:
						num = 48;
						num2 = 222;
						break;
					case 73:
						num = 149;
						num2 = 213;
						break;
					case 44:
						num = 169;
						num2 = 82;
						break;
					case 103:
						num = 238;
						num2 = 146;
						break;
					case 53:
						num = 7;
						num2 = 438;
						break;
					case 41:
						num = 13;
						num2 = 191;
						break;
					case 100:
						num = 200;
						num2 = 369;
						break;
					case 109:
						num = 214;
						num2 = 517;
						break;
					case 84:
						num = 60;
						num2 = 542;
						break;
					case 70:
						num = 23;
						num2 = 233;
						break;
					case 10:
						num = 118;
						num2 = 484;
						break;
					case 1:
						num = 43;
						num2 = 361;
						break;
					case 65:
						num = 179;
						num2 = 218;
						break;
					case 48:
						num = 139;
						num2 = 183;
						break;
					case 76:
						num = 239;
						num2 = 405;
						break;
					case 77:
						num = 36;
						num2 = 196;
						break;
					case 27:
						num = 57;
						num2 = 557;
						break;
					case 104:
						num = 244;
						num2 = 22;
						break;
					case 24:
						num = 252;
						num2 = 327;
						break;
					case 54:
						num = 70;
						num2 = 170;
						break;
					case 93:
						num = 74;
						num2 = 13;
						break;
					case 85:
						num = 0;
						num2 = 67;
						break;
					case 9:
						num = 163;
						num2 = 521;
						break;
					case 12:
						num = 263;
						num2 = 39;
						break;
					case 102:
						num = 211;
						num2 = 315;
						break;
					case 96:
						num = 46;
						num2 = 410;
						break;
					}
					continue;
				case 226:
					num3 = 47;
					num4 = 119;
					num = 105;
					num2 = 548;
					continue;
				case 126:
					num = 191;
					num2 = 329;
					continue;
				case 537:
					if (flag8)
					{
						num2 = 376;
						continue;
					}
					flag3 = obj != null;
					num3 = 37;
					num4 = 77;
					num = 159;
					num2 = 47;
					continue;
				case 370:
					num = 225;
					num2 = 470;
					continue;
				case 220:
					switch (num4)
					{
					case 0:
						break;
					default:
						num2 = 159;
						continue;
					}
					goto case 166;
				case 367:
					obj._171B(this, groupcode.Value, value);
					num3 = 8;
					num4 = 22;
					num = 136;
					num2 = 444;
					continue;
				case 507:
					num3 = 18;
					num4 = 46;
					num = 83;
					num2 = 249;
					continue;
				case 497:
				{
					if (!hasValue)
					{
						num2 = 322;
						continue;
					}
					ᜀ ᜀ4 = ᜀ2;
					ᜀ3 = ᜀ4;
					num3 = 42;
					num4 = 39;
					num = 71;
					num2 = 474;
					continue;
				}
				case 2:
				case 6:
				case 12:
				case 21:
				case 30:
				case 31:
				case 32:
				case 33:
				case 44:
				case 51:
				case 53:
				case 59:
				case 69:
				case 71:
				case 78:
				case 79:
				case 88:
				case 90:
				case 100:
				case 113:
				case 116:
				case 119:
				case 120:
				case 121:
				case 124:
				case 125:
				case 127:
				case 128:
				case 131:
				case 140:
				case 141:
				case 149:
				case 153:
				case 154:
				case 155:
				case 158:
				case 160:
				case 161:
				case 163:
				case 177:
				case 190:
				case 192:
				case 194:
				case 201:
				case 203:
				case 206:
				case 215:
				case 227:
				case 228:
				case 230:
				case 231:
				case 236:
				case 240:
				case 244:
				case 246:
				case 248:
				case 254:
				case 256:
				case 267:
				case 270:
				case 272:
				case 274:
				case 276:
				case 286:
				case 296:
				case 301:
				case 302:
				case 309:
				case 316:
				case 317:
				case 331:
				case 342:
				case 344:
				case 348:
				case 349:
				case 352:
				case 375:
				case 379:
				case 386:
				case 387:
				case 393:
				case 394:
				case 395:
				case 398:
				case 401:
				case 416:
				case 419:
				case 423:
				case 425:
				case 426:
				case 431:
				case 441:
				case 445:
				case 448:
				case 451:
				case 454:
				case 455:
				case 458:
				case 462:
				case 465:
				case 472:
				case 486:
				case 489:
				case 490:
				case 493:
				case 498:
				case 500:
				case 501:
				case 506:
				case 514:
				case 520:
				case 524:
				case 531:
				case 535:
				case 540:
				case 544:
				case 545:
				case 546:
				case 552:
				case 556:
					num = 26;
					num2 = 264;
					continue;
				case 314:
					if (false)
					{
						goto case 282;
					}
					goto case 212;
				case 94:
					if (!flag9)
					{
						value = value.Trim();
						flag = dictionary.ContainsKey(value);
						num3 = 2;
						num4 = 84;
						num = 89;
						num2 = 333;
					}
					else
					{
						num2 = 259;
					}
					continue;
				case 269:
					num3 = 11;
					num4 = 70;
					num = 2;
					num2 = 14;
					continue;
				case 200:
					num4 = 56;
					num = 116;
					num2 = 523;
					continue;
				case 502:
					num3 = 27;
					num4 = 76;
					num = 256;
					num2 = 93;
					continue;
				case 532:
					num3 = 26;
					num4 = 115;
					num = 228;
					num2 = 529;
					continue;
				case 534:
					num4 = 108;
					num = 226;
					num2 = 411;
					continue;
				case 204:
					if (ᜀ3 != DXFDocument.ᜀ.ᜀ)
					{
						num2 = 370;
						continue;
					}
					num6 = groupcode;
					num7 = 0;
					num3 = 33;
					num4 = 1;
					num = 199;
					num2 = 512;
					continue;
				case 338:
				case 468:
					num = 170;
					num2 = 435;
					continue;
				case 156:
					num = 96;
					num2 = 549;
					continue;
				case 491:
					if (num6 != num7)
					{
						num3 = 12;
						num4 = 57;
						num = 51;
						num2 = 478;
					}
					else
					{
						num2 = 8;
					}
					continue;
				case 437:
					num3 = 19;
					num4 = 19;
					num = 171;
					num2 = 91;
					continue;
				case 255:
					num3 = 16;
					num4 = 66;
					num = 110;
					num2 = 499;
					continue;
				case 293:
					num4 = 87;
					num = 109;
					num2 = 62;
					continue;
				case 83:
					num3 = 25;
					num4 = 75;
					num = 190;
					num2 = 23;
					continue;
				case 275:
				case 335:
					a_4 = 8;
					num3 = 0;
					num4 = 93;
					num = 208;
					num2 = 388;
					continue;
				case 466:
					num4 = 13;
					num = 38;
					num2 = 261;
					continue;
				case 332:
					num4 = 31;
					num = 87;
					num2 = 97;
					continue;
				case 522:
					num4 = 107;
					num = 97;
					num2 = 28;
					continue;
				case 61:
					flag2 = ᜀ2 == DXFDocument.ᜀ.ᜁ;
					num3 = 38;
					num4 = 71;
					num = 10;
					num2 = 101;
					continue;
				case 162:
					ᜀ2 = DXFDocument.ᜀ.ᜁ;
					obj2.ReadDXFEntry(out groupcode, out value);
					num6 = groupcode;
					num7 = 2;
					flag9 = num6 != num7;
					num3 = 24;
					num4 = 47;
					num = 167;
					num2 = 452;
					continue;
				case 339:
					num3 = 1;
					num4 = 82;
					num = 106;
					num2 = 526;
					continue;
				case 38:
					num3 = 30;
					num4 = 68;
					num = 63;
					num2 = 511;
					continue;
				case 513:
					obj = dictionary[value];
					num3 = 4;
					num4 = 91;
					num = 62;
					num2 = 323;
					continue;
				case 188:
				case 341:
				case 400:
					obj2.ReadDXFEntry(out groupcode, out value);
					num3 = 20;
					num4 = 17;
					num = 68;
					num2 = 320;
					continue;
				case 447:
					num3 = 14;
					num4 = 53;
					num = 222;
					num2 = 397;
					continue;
				case 381:
					num3 = 43;
					num4 = 45;
					num = 209;
					num2 = 442;
					continue;
				case 538:
					num4 = 88;
					num = 73;
					num2 = 383;
					continue;
				case 35:
					num3 = 7;
					num4 = 21;
					num = 1;
					num2 = 550;
					continue;
				case 508:
					num4 = 86;
					num = 181;
					num2 = 209;
					continue;
				case 525:
					num4 = 62;
					num = 65;
					num2 = 318;
					continue;
				case 282:
					num2 = 7;
					continue;
				case 105:
				case 326:
					currentCulture = Thread.CurrentThread.CurrentCulture;
					Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo(TextReaderExtensions.ᜂ(TextReaderExtensions.ᜁ(TextReaderExtensions.ᜀ(TextReaderExtensions.c("菤ﾟϜݔ\u0352", a_), a_2), a_3), a_4));
					flag6 = false;
					dictionary = new Dictionary<string, _1738>();
					dictionary[TextReaderExtensions.ᜂ(TextReaderExtensions.ᜁ(TextReaderExtensions.ᜀ(TextReaderExtensions.c("菉ﾴΰ\u0745\u0344གྷ", a_), a_2), a_3), a_4)] = new ᜮ();
					dictionary[TextReaderExtensions.ᜂ(TextReaderExtensions.ᜁ(TextReaderExtensions.ᜀ(TextReaderExtensions.c("菂ﾽΰݒ\u0352པ\u0342", a_), a_2), a_3), a_4)] = new _171A();
					dictionary[TextReaderExtensions.ᜂ(TextReaderExtensions.ᜁ(TextReaderExtensions.ᜀ(TextReaderExtensions.c("菕ﾰγݍ\u0344ག", a_), a_2), a_3), a_4)] = new ᜥ();
					dictionary[TextReaderExtensions.ᜂ(TextReaderExtensions.ᜁ(TextReaderExtensions.ᜀ(TextReaderExtensions.c("菄\uffbfΥ\u0748\u0355མ\u0354ݒ", a_), a_2), a_3), a_4)] = new ᝂ();
					dictionary[TextReaderExtensions.ᜂ(TextReaderExtensions.ᜁ(TextReaderExtensions.ᜀ(TextReaderExtensions.c("菃ﾽξ\u0742\u034aག", a_), a_2), a_3), a_4)] = new _1719();
					obj = null;
					obj2 = new StreamReader(file);
					ᜀ2 = DXFDocument.ᜀ.ᜀ;
					obj2.ReadDXFEntry(out groupcode, out value);
					num3 = 41;
					num4 = 5;
					num = 212;
					num2 = 289;
					continue;
				case 211:
					num = 88;
					num2 = 24;
					continue;
				case 174:
					num2 = 247;
					continue;
				case 464:
					num4 = 103;
					num = 224;
					num2 = 135;
					continue;
				case 143:
					num9 = 0;
					goto IL_38a1;
				case 350:
					num = 126;
					num2 = 510;
					continue;
				case 243:
					num8 = ((value.Trim() == TextReaderExtensions.ᜂ(TextReaderExtensions.ᜁ(TextReaderExtensions.ᜀ(TextReaderExtensions.c("菒ﾴβݕ\u0348ཞ\u035f", a_), a_2), a_3), a_4)) ? 1 : 0);
					goto IL_17c9;
				case 259:
					num = 215;
					num2 = 187;
					continue;
				case 308:
					num4 = 89;
					num = 27;
					num2 = 554;
					continue;
				case 115:
					num3 = 46;
					num4 = 24;
					num = 119;
					num2 = 496;
					continue;
				case 483:
					throw new Exception(TextReaderExtensions.ᜂ(TextReaderExtensions.ᜁ(TextReaderExtensions.ᜀ(TextReaderExtensions.c("菒ﾔΚݵ\u0368\u0f7eͿܡ\u0366ὴͷݴ\u036f\u0f95莔蟯莡뿐菓蟤菳辱菺蟤菨鿿菴蟯莡迿菐蟬菤缟\u0351ݻʹལ\u0331ݒ\u0364ὺ\u0365ݨ\u036e༟", a_), a_2), a_3), a_4));
				case 424:
					num9 = ((value.Trim() == TextReaderExtensions.ᜂ(TextReaderExtensions.ᜁ(TextReaderExtensions.ᜀ(TextReaderExtensions.c("菄\uffbfεݒ\u0344དྷ", a_), a_2), a_3), a_4)) ? 1 : 0);
					goto IL_38a1;
				case 362:
					num = 58;
					num2 = 17;
					continue;
				case 92:
					num3 = 34;
					num4 = 79;
					num = 251;
					num2 = 298;
					continue;
				case 392:
					num = 14;
					num2 = 404;
					continue;
				case 356:
					if (flag7)
					{
						num2 = 211;
						continue;
					}
					goto case 507;
				case 453:
					flag5 = !flag6;
					num3 = 23;
					num4 = 67;
					num = 176;
					num2 = 208;
					continue;
				case 389:
					num = 185;
					num2 = 133;
					continue;
				case 108:
					num3 = 17;
					num4 = 63;
					num = 67;
					num2 = 184;
					continue;
				case 456:
					if (flag5)
					{
						num2 = 156;
						continue;
					}
					goto case 381;
				case 45:
					num3 = 10;
					num4 = 37;
					num = 19;
					num2 = 450;
					continue;
				case 1:
				case 3:
				case 10:
				case 13:
				case 14:
				case 15:
				case 16:
				case 17:
				case 18:
				case 22:
				case 23:
				case 24:
				case 25:
				case 27:
				case 28:
				case 29:
				case 34:
				case 36:
				case 39:
				case 41:
				case 43:
				case 46:
				case 47:
				case 49:
				case 52:
				case 55:
				case 56:
				case 58:
				case 60:
				case 62:
				case 63:
				case 64:
				case 65:
				case 67:
				case 68:
				case 70:
				case 72:
				case 73:
				case 75:
				case 76:
				case 80:
				case 81:
				case 82:
				case 84:
				case 85:
				case 86:
				case 87:
				case 89:
				case 91:
				case 93:
				case 95:
				case 96:
				case 97:
				case 98:
				case 99:
				case 101:
				case 102:
				case 103:
				case 104:
				case 111:
				case 117:
				case 118:
				case 132:
				case 133:
				case 134:
				case 135:
				case 136:
				case 137:
				case 138:
				case 146:
				case 148:
				case 151:
				case 152:
				case 157:
				case 167:
				case 168:
				case 169:
				case 170:
				case 171:
				case 172:
				case 173:
				case 175:
				case 179:
				case 180:
				case 181:
				case 182:
				case 183:
				case 184:
				case 185:
				case 187:
				case 189:
				case 191:
				case 195:
				case 196:
				case 198:
				case 199:
				case 207:
				case 208:
				case 209:
				case 213:
				case 214:
				case 216:
				case 217:
				case 218:
				case 219:
				case 221:
				case 222:
				case 223:
				case 224:
				case 225:
				case 229:
				case 232:
				case 233:
				case 234:
				case 235:
				case 237:
				case 239:
				case 241:
				case 242:
				case 249:
				case 250:
				case 251:
				case 252:
				case 258:
				case 261:
				case 262:
				case 264:
				case 265:
				case 268:
				case 277:
				case 278:
				case 283:
				case 284:
				case 287:
				case 288:
				case 289:
				case 294:
				case 295:
				case 297:
				case 298:
				case 300:
				case 304:
				case 305:
				case 306:
				case 307:
				case 310:
				case 311:
				case 312:
				case 313:
				case 315:
				case 318:
				case 319:
				case 320:
				case 321:
				case 323:
				case 324:
				case 325:
				case 327:
				case 329:
				case 330:
				case 333:
				case 334:
				case 337:
				case 347:
				case 353:
				case 355:
				case 358:
				case 359:
				case 361:
				case 363:
				case 364:
				case 366:
				case 368:
				case 369:
				case 371:
				case 372:
				case 378:
				case 382:
				case 383:
				case 384:
				case 385:
				case 388:
				case 396:
				case 397:
				case 402:
				case 403:
				case 404:
				case 405:
				case 406:
				case 408:
				case 409:
				case 410:
				case 411:
				case 415:
				case 417:
				case 418:
				case 420:
				case 421:
				case 422:
				case 428:
				case 429:
				case 430:
				case 433:
				case 435:
				case 436:
				case 438:
				case 439:
				case 440:
				case 442:
				case 443:
				case 444:
				case 446:
				case 450:
				case 452:
				case 457:
				case 459:
				case 460:
				case 461:
				case 467:
				case 469:
				case 470:
				case 471:
				case 474:
				case 475:
				case 476:
				case 477:
				case 478:
				case 480:
				case 481:
				case 482:
				case 484:
				case 485:
				case 487:
				case 488:
				case 492:
				case 494:
				case 495:
				case 496:
				case 499:
				case 504:
				case 505:
				case 509:
				case 510:
				case 511:
				case 512:
				case 515:
				case 517:
				case 519:
				case 521:
				case 523:
				case 526:
				case 528:
				case 529:
				case 536:
				case 539:
				case 542:
				case 543:
				case 548:
				case 549:
				case 550:
				case 551:
				case 554:
				case 555:
				case 557:
					num2 = 414;
					continue;
				case 414:
					num2 = num switch
					{
						135 => 493, 
						87 => 556, 
						234 => 448, 
						219 => 373, 
						33 => 45, 
						122 => 293, 
						150 => 541, 
						38 => 316, 
						136 => 540, 
						189 => 280, 
						16 => 437, 
						145 => 105, 
						210 => 178, 
						239 => 257, 
						104 => 129, 
						2 => 79, 
						71 => 155, 
						127 => 532, 
						251 => 393, 
						109 => 317, 
						100 => 401, 
						93 => 454, 
						123 => 66, 
						255 => 425, 
						249 => 447, 
						64 => 336, 
						243 => 11, 
						211 => 54, 
						237 => 472, 
						204 => 522, 
						228 => 490, 
						174 => 158, 
						41 => 153, 
						147 => 38, 
						5 => 335, 
						119 => 163, 
						105 => 141, 
						70 => 399, 
						126 => 538, 
						89 => 431, 
						156 => 244, 
						96 => 197, 
						55 => 508, 
						169 => 367, 
						129 => 498, 
						231 => 342, 
						186 => 352, 
						188 => 458, 
						37 => 144, 
						241 => 186, 
						166 => 266, 
						221 => 140, 
						232 => 267, 
						227 => 192, 
						164 => 69, 
						242 => 398, 
						54 => 108, 
						63 => 121, 
						1 => 331, 
						187 => 379, 
						15 => 387, 
						149 => 328, 
						170 => 483, 
						217 => 12, 
						132 => 354, 
						207 => 500, 
						168 => 245, 
						85 => 124, 
						191 => 271, 
						58 => 525, 
						193 => 503, 
						82 => 71, 
						200 => 40, 
						22 => 357, 
						159 => 296, 
						158 => 380, 
						184 => 349, 
						148 => 348, 
						4 => 115, 
						131 => 35, 
						26 => 77, 
						21 => 74, 
						222 => 100, 
						12 => 479, 
						76 => 466, 
						3 => 527, 
						226 => 154, 
						262 => 537, 
						77 => 451, 
						19 => 524, 
						78 => 228, 
						138 => 51, 
						259 => 78, 
						176 => 286, 
						198 => 231, 
						43 => 291, 
						59 => 119, 
						42 => 90, 
						254 => 220, 
						245 => 2, 
						50 => 161, 
						133 => 426, 
						220 => 381, 
						244 => 61, 
						83 => 240, 
						224 => 486, 
						65 => 201, 
						111 => 545, 
						66 => 497, 
						32 => 453, 
						192 => 344, 
						256 => 194, 
						236 => 434, 
						223 => 314, 
						61 => 210, 
						40 => 516, 
						153 => 502, 
						121 => 94, 
						124 => 449, 
						246 => 345, 
						36 => 263, 
						190 => 248, 
						155 => 534, 
						14 => 351, 
						57 => 282, 
						250 => 20, 
						215 => 200, 
						20 => 44, 
						102 => 204, 
						137 => 377, 
						45 => 150, 
						44 => 32, 
						88 => 464, 
						229 => 491, 
						208 => 215, 
						114 => 110, 
						180 => 390, 
						197 => 270, 
						247 => 162, 
						80 => 513, 
						171 => 441, 
						94 => 130, 
						99 => 553, 
						73 => 59, 
						163 => 413, 
						117 => 160, 
						161 => 531, 
						240 => 127, 
						107 => 0, 
						172 => 149, 
						34 => 285, 
						201 => 292, 
						261 => 299, 
						98 => 343, 
						56 => 302, 
						230 => 37, 
						81 => 166, 
						106 => 465, 
						110 => 375, 
						212 => 386, 
						23 => 165, 
						146 => 83, 
						10 => 552, 
						181 => 274, 
						151 => 48, 
						152 => 177, 
						11 => 206, 
						143 => 530, 
						183 => 301, 
						49 => 518, 
						177 => 120, 
						0 => 339, 
						203 => 53, 
						248 => 365, 
						29 => 21, 
						157 => 546, 
						206 => 520, 
						7 => 290, 
						128 => 501, 
						116 => 514, 
						97 => 256, 
						68 => 230, 
						79 => 326, 
						91 => 143, 
						144 => 113, 
						195 => 243, 
						84 => 272, 
						86 => 416, 
						53 => 341, 
						182 => 88, 
						167 => 203, 
						48 => 164, 
						225 => 332, 
						134 => 33, 
						108 => 50, 
						258 => 122, 
						52 => 190, 
						31 => 424, 
						165 => 356, 
						62 => 254, 
						90 => 176, 
						154 => 394, 
						75 => 506, 
						103 => 236, 
						178 => 6, 
						264 => 202, 
						47 => 456, 
						253 => 374, 
						214 => 188, 
						235 => 142, 
						67 => 128, 
						252 => 123, 
						24 => 273, 
						160 => 547, 
						213 => 423, 
						60 => 109, 
						209 => 131, 
						69 => 269, 
						175 => 31, 
						27 => 455, 
						18 => 391, 
						35 => 463, 
						113 => 346, 
						260 => 4, 
						6 => 275, 
						9 => 227, 
						120 => 114, 
						28 => 92, 
						263 => 533, 
						233 => 255, 
						140 => 5, 
						130 => 253, 
						92 => 308, 
						13 => 303, 
						185 => 412, 
						173 => 57, 
						162 => 544, 
						115 => 212, 
						95 => 489, 
						125 => 112, 
						202 => 42, 
						196 => 281, 
						118 => 145, 
						257 => 246, 
						51 => 445, 
						142 => 125, 
						46 => 427, 
						8 => 238, 
						205 => 535, 
						179 => 473, 
						25 => 309, 
						141 => 400, 
						194 => 26, 
						39 => 9, 
						216 => 276, 
						218 => 507, 
						101 => 116, 
						112 => 419, 
						72 => 30, 
						74 => 432, 
						17 => 226, 
						139 => 107, 
						199 => 395, 
						30 => 462, 
						238 => 106, 
						_ => 340, 
					};
					continue;
				case 273:
					if (flag4)
					{
						num2 = 193;
						continue;
					}
					goto case 210;
				case 210:
					num3 = 32;
					num4 = 64;
					num = 15;
					num2 = 134;
					continue;
				case 74:
					num3 = 45;
					num4 = 28;
					num = 100;
					num2 = 216;
					continue;
				case 463:
					if (num6 != num7)
					{
						num3 = 36;
						num4 = 98;
						num = 234;
						num2 = 98;
					}
					else
					{
						num2 = 392;
					}
					continue;
				case 271:
					num4 = 81;
					num = 217;
					num2 = 295;
					continue;
				case 449:
					num3 = 28;
					num4 = 117;
					num = 103;
					num2 = 151;
					continue;
				case 279:
					if (1 == 0)
					{
					}
					goto case 1;
				case 399:
					throw new Exception(TextReaderExtensions.ᜂ(TextReaderExtensions.ᜁ(TextReaderExtensions.ᜀ(TextReaderExtensions.c("菅ﾐ\u0385ݤ\u0368\u0f74Ϳݥ\u0364ἱʹݳͳ\u0f94莘蟢菩뿅莑蟠菣迴菣螡菨鿼菼蟤菳辑菟蟮菢缙\u0351ݮ\u0367\u0f77ʹݯ\u0364ἱ\u0342ݤ\u036a༅茘蟮華뾑菇蟮菳迹菰蟯菥鿴菿", a_), a_2), a_3), a_4));
				case 533:
					if (flag3)
					{
						num2 = 362;
						continue;
					}
					goto case 38;
				case 197:
					num4 = 33;
					num = 206;
					num2 = 505;
					continue;
				case 516:
					num3 = 21;
					num4 = 36;
					num = 178;
					num2 = 371;
					continue;
				case 57:
					if (ᜀ3 == DXFDocument.ᜀ.ᜁ)
					{
						num6 = groupcode;
						num7 = 0;
						num3 = 31;
						num4 = 90;
						num = 9;
						num2 = 555;
					}
					else
					{
						num2 = 350;
					}
					continue;
				case 412:
					num4 = 40;
					num = 25;
					num2 = 252;
					continue;
				case 427:
					if (flag2)
					{
						num2 = 205;
						continue;
					}
					Thread.CurrentThread.CurrentCulture = currentCulture;
					return;
				case 238:
					if (flag)
					{
						num2 = 407;
						continue;
					}
					goto case 447;
				case 144:
					ᜀ2 = DXFDocument.ᜀ.ᜀ;
					num3 = 29;
					num4 = 100;
					num = 72;
					num2 = 363;
					continue;
				case 212:
					num3 = 15;
					num4 = 41;
					num = 77;
					num2 = 495;
					continue;
				case 473:
					num5 = 0;
					goto IL_13a5;
				case 351:
					num4 = 85;
					num = 11;
					num2 = 477;
					continue;
				case 178:
				case 553:
					num3 = 35;
					num4 = 3;
					num = 154;
					num2 = 117;
					continue;
				case 66:
					num4 = 92;
					num = 259;
					num2 = 277;
					continue;
				case 432:
					switch (num3)
					{
					case 0:
						break;
					default:
						num2 = 389;
						continue;
					}
					goto case 466;
				case 376:
					{
						num = 204;
						num2 = 446;
						continue;
					}
					IL_17c9:
					flag4 = (byte)num8 != 0;
					num4 = 27;
					num = 129;
					num2 = 415;
					continue;
					IL_38a1:
					flag8 = (byte)num9 != 0;
					num3 = 40;
					num = 158;
					num2 = 471;
					continue;
					IL_13a5:
					flag7 = (byte)num5 != 0;
					num3 = 13;
					num4 = 43;
					num = 192;
					num2 = 89;
					continue;
				}
				break;
			}
		}
	}
}
