using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using System.Threading;

internal class _341060250
{
	private class _341060251
	{
		private const int _52341620 = 1145916489;

		public int _52341621;

		public short _52341622;

		public short _52341623;

		public byte[] _52341624;

		public byte[] _52341625;

		public int[] _52341626;

		public byte[] _52341627;

		public bool _52341619(BinaryReader _579454914)
		{
			int num2 = default;
			bool flag2 = default;
			bool flag6 = default;
			if (true)
			{
				if (82 - 81 != 0)
				{
					int num = _579454914.ReadInt32();
					if (21 + -20 != 0)
					{
						num2 = num;
						if (112 + -111 == 0)
						{
							goto IL_0421;
						}
						int num3 = num2;
						if (-58 + 59 != 0)
						{
							if (92 - 91 == 0)
							{
								goto IL_0368;
							}
							bool flag = num3 == 1145916489;
							if (-72 + 73 != 0)
							{
								flag2 = flag;
								if (2 + -1 == 0)
								{
									goto IL_01e6;
								}
								bool flag3 = flag2;
								if (-116 - -116 == 0)
								{
									if (flag3)
									{
										if (-36 - -36 != 0)
										{
											goto IL_0334;
										}
										if (-100 + 100 != 0)
										{
											goto IL_0368;
										}
										int num4 = _579454914.ReadInt32();
										if (98 - 97 != 0)
										{
											_52341621 = num4;
											if (5 - 4 == 0)
											{
												goto IL_0777;
											}
											if (-93 + 93 == 0)
											{
												if (95 + -94 == 0)
												{
													goto IL_02c7;
												}
												short num5 = _579454914.ReadInt16();
												if (-95 - -95 != 0)
												{
													goto IL_0334;
												}
												_52341622 = num5;
												if (12 + -12 != 0)
												{
													goto IL_0368;
												}
												if (39 - 39 != 0)
												{
													goto IL_017f;
												}
												if (-19 + 19 != 0)
												{
													goto IL_026e;
												}
												short num6 = _579454914.ReadInt16();
												if (108 + -108 != 0)
												{
													goto IL_0421;
												}
												_52341623 = num6;
												if (29 - 29 == 0)
												{
													if (-2 - -2 != 0)
													{
														goto IL_0334;
													}
													int num7 = _579454914.ReadInt32();
													if (-2 + 3 == 0)
													{
														goto IL_0209;
													}
													num2 = num7;
													if (-6 - -6 != 0)
													{
														goto IL_002d;
													}
													int num8 = num2;
													if (true)
													{
														if (98 + -98 == 0)
														{
															bool flag4 = num8 == 0;
															if (37 + -36 == 0)
															{
																goto IL_0777;
															}
															flag2 = flag4;
															if (-89 - -90 == 0)
															{
																goto IL_02c7;
															}
															bool flag5 = flag2;
															if (-26 + 26 != 0)
															{
																goto IL_028f;
															}
															if (!flag5)
															{
																if (118 + -117 != 0)
																{
																	if (74 - 74 != 0)
																	{
																		goto IL_01e6;
																	}
																	if (-20 + 21 == 0)
																	{
																		goto IL_0052;
																	}
																	int count = num2;
																	if (9 - 8 != 0)
																	{
																		byte[] array = _579454914.ReadBytes(count);
																		if (-114 + 114 != 0)
																		{
																			goto IL_002d;
																		}
																		_52341624 = array;
																		if (-65 - -65 == 0)
																		{
																			goto IL_02d8;
																		}
																		goto IL_0209;
																	}
																}
																goto IL_026e;
															}
															if (27 - 26 == 0)
															{
																goto IL_002d;
															}
															if (119 + -119 == 0)
															{
																_52341624 = null;
																if (-83 + 83 != 0)
																{
																	goto IL_017f;
																}
																goto IL_02d8;
															}
														}
													}
												}
											}
											goto IL_0052;
										}
										goto IL_01e6;
									}
									if (63 - 63 == 0)
									{
										if (42 + -42 != 0)
										{
											goto IL_0368;
										}
										flag6 = false;
										if (true)
										{
											goto IL_0099;
										}
									}
								}
								goto IL_017f;
							}
						}
						goto IL_0190;
					}
					goto IL_01e6;
				}
				goto IL_01d5;
			}
			goto IL_0777;
			IL_01e6:
			bool flag7 = flag2;
			if (-102 + 103 == 0)
			{
				goto IL_01d5;
			}
			if (flag7)
			{
				goto IL_0323;
			}
			if (58 + -58 == 0)
			{
				goto IL_0190;
			}
			goto IL_0777;
			IL_0777:
			if (19 - 19 == 0)
			{
				flag6 = true;
				if (true)
				{
					goto IL_0099;
				}
				goto IL_0209;
			}
			goto IL_0052;
			IL_0209:
			int num9 = default;
			if (103 - 102 != 0)
			{
				num9 = 0;
				if (106 - 106 != 0)
				{
					goto IL_02c7;
				}
			}
			goto IL_002d;
			IL_0052:
			int num10;
			do
			{
				num10 = num9;
			}
			while (-112 + 113 == 0);
			if (-41 + 41 == 0)
			{
				int num11 = num10 + 1;
				if (true)
				{
					num9 = num11;
					if (true)
					{
						goto IL_002d;
					}
					goto IL_017f;
				}
			}
			goto IL_0368;
			IL_01d5:
			if (-108 - -108 != 0)
			{
				goto IL_026e;
			}
			if (-88 - -89 != 0)
			{
				_52341627 = null;
				if (50 - 49 == 0)
				{
					goto IL_0190;
				}
				goto IL_0777;
			}
			goto IL_01e6;
			IL_0190:
			if (true)
			{
				goto IL_028f;
			}
			goto IL_0334;
			IL_002d:
			while (true)
			{
				int num12 = num9;
				if (81 - 80 == 0)
				{
					break;
				}
				int num13 = num2;
				if (-48 + 48 != 0)
				{
					goto IL_01d5;
				}
				bool flag8 = num12 < num13;
				if (-40 + 41 != 0)
				{
					flag2 = flag8;
					if (52 - 51 == 0)
					{
						continue;
					}
					goto IL_010c;
				}
			}
			goto IL_0209;
			IL_0077:
			if (102 - 102 != 0)
			{
				goto IL_0099;
			}
			goto IL_0368;
			IL_02c7:
			bool flag9 = flag2;
			if (111 - 110 == 0)
			{
				goto IL_01e6;
			}
			if (flag9)
			{
				goto IL_01d5;
			}
			if (true)
			{
				if (-32 - -33 == 0)
				{
					goto IL_017f;
				}
				if (true)
				{
					int count2 = num2;
					if (5 + -5 != 0)
					{
						goto IL_0077;
					}
					byte[] array2 = _579454914.ReadBytes(count2);
					if (59 + -59 != 0)
					{
						goto IL_0052;
					}
					_52341627 = array2;
					if (87 - 87 != 0)
					{
						goto IL_017f;
					}
				}
			}
			goto IL_0777;
			IL_0368:
			if (-112 - -113 == 0)
			{
				goto IL_026e;
			}
			int num14 = _579454914.ReadInt32();
			if (12 - 12 == 0)
			{
				num2 = num14;
				if (-91 + 92 == 0)
				{
					goto IL_01e6;
				}
				goto IL_0334;
			}
			goto IL_0190;
			IL_0421:
			if (-13 - -13 == 0)
			{
				int num15 = _579454914.ReadInt32();
				if (-102 + 102 != 0)
				{
					goto IL_0052;
				}
				num2 = num15;
				if (23 - 22 == 0)
				{
					goto IL_028f;
				}
			}
			goto IL_017f;
			IL_0323:
			if (45 - 44 == 0)
			{
				goto IL_01e6;
			}
			if (-43 + 43 == 0)
			{
				_52341626 = null;
				if (-87 + 88 == 0)
				{
					goto IL_0334;
				}
				goto IL_0368;
			}
			goto IL_02c7;
			IL_017f:
			int num16 = num2;
			if (119 - 119 == 0)
			{
				if (-65 + 65 != 0)
				{
					goto IL_0209;
				}
				bool flag10 = num16 == 0;
				if (true)
				{
					flag2 = flag10;
					if (-8 + 8 != 0)
					{
						goto IL_0099;
					}
					goto IL_01e6;
				}
			}
			goto IL_0368;
			IL_010c:
			bool flag11 = flag2;
			if (99 + -99 == 0 && !flag11)
			{
				if (-18 - -18 == 0)
				{
					goto IL_0077;
				}
				goto IL_017f;
			}
			goto IL_026e;
			IL_028f:
			if (-60 + 60 == 0)
			{
				int num17 = num2;
				if (39 - 39 != 0)
				{
					goto IL_01e6;
				}
				int[] array3 = new int[num17];
				if (119 - 119 != 0)
				{
					goto IL_0099;
				}
				_52341626 = array3;
				if (15 - 14 == 0)
				{
					goto IL_0777;
				}
			}
			goto IL_0209;
			IL_0334:
			int num18 = num2;
			if (9 + -8 != 0)
			{
				if (-63 + 63 != 0)
				{
					goto IL_0052;
				}
				bool flag12 = num18 == 0;
				if (-95 - -95 == 0)
				{
					flag2 = flag12;
					if (9 - 8 == 0)
					{
						goto IL_0190;
					}
				}
				goto IL_02c7;
			}
			goto IL_0190;
			IL_026e:
			if (-124 - -124 != 0)
			{
				goto IL_0099;
			}
			int[] array4 = _52341626;
			if (9 + -9 == 0)
			{
				int num19 = num9;
				if (-85 - -85 == 0)
				{
					if (-19 + 19 == 0)
					{
						int num20 = _579454914.ReadInt32();
						if (85 - 85 != 0)
						{
							goto IL_0777;
						}
						array4[num19] = num20;
						if (-30 + 31 == 0)
						{
							goto IL_002d;
						}
						goto IL_0052;
					}
					goto IL_0099;
				}
			}
			goto IL_0209;
			IL_02d8:
			if (-51 - -52 == 0)
			{
				goto IL_0334;
			}
			int num21 = _579454914.ReadInt32();
			if (92 + -91 != 0)
			{
				num2 = num21;
				if (-54 + 54 == 0)
				{
					int num22 = num2;
					if (-115 + 115 != 0)
					{
						goto IL_0077;
					}
					if (31 - 30 == 0)
					{
						goto IL_0368;
					}
					bool flag13 = num22 == 0;
					if (77 - 77 != 0)
					{
						goto IL_002d;
					}
					flag2 = flag13;
					if (26 - 25 != 0)
					{
						bool flag14 = flag2;
						if (-31 - -31 != 0)
						{
							goto IL_0777;
						}
						if (!flag14)
						{
							if (8 + -7 != 0)
							{
								if (62 - 62 == 0)
								{
									if (-78 - -78 == 0)
									{
										int count3 = num2;
										if (122 - 122 != 0)
										{
											goto IL_028f;
										}
										byte[] array5 = _579454914.ReadBytes(count3);
										if (-116 + 116 == 0)
										{
											_52341625 = array5;
											if (21 - 20 == 0)
											{
												goto IL_0052;
											}
											goto IL_0421;
										}
										goto IL_026e;
									}
									goto IL_0777;
								}
							}
							goto IL_017f;
						}
						if (12 + -11 != 0)
						{
							if (-106 + 107 != 0)
							{
								_52341625 = null;
								if (-89 + 89 != 0)
								{
									goto IL_0323;
								}
								goto IL_0421;
							}
						}
						goto IL_0209;
					}
				}
				goto IL_0323;
			}
			goto IL_02c7;
			IL_0099:
			bool result = flag6;
			if (-103 + 104 == 0)
			{
				goto IL_017f;
			}
			return result;
		}
	}

	private enum _341060252
	{
		_52341628 = 0,
		_52341629 = 16777216,
		_52341630 = 33554432,
		_52341631 = 67108864,
		_52341632 = 100663296,
		_52341633 = 134217728,
		_52341634 = 150994944,
		_52341635 = 167772160,
		_52341636 = 201326592,
		_52341637 = 234881024,
		_52341638 = 285212672,
		_52341639 = 335544320,
		_52341640 = 385875968,
		_52341641 = 436207616,
		_52341642 = 452984832,
		_52341643 = 536870912,
		_52341644 = 587202560,
		_52341645 = 637534208,
		_52341646 = 654311424,
		_52341647 = 671088640,
		_52341648 = 704643072,
		_52341649 = 721420288,
		_52341650 = 738197504,
		_52341651 = 1879048192,
		_52341652 = 1895825408,
		_52341653 = 1912602624
	}

	private enum _341060253
	{
		_52341654 = 0,
		_52341655 = 1,
		_52341656 = 2,
		_52341657 = 3,
		_52341658 = 4,
		_52341659 = 5,
		_52341660 = 6,
		_52341661 = 7,
		_52341662 = 8,
		_52341663 = 9,
		_52341664 = 10,
		_52341665 = 11,
		_52341666 = 12,
		_52341667 = 13,
		_52341668 = 14,
		_52341669 = 15,
		_52341670 = 16,
		_52341671 = 17,
		_52341672 = 18,
		_52341673 = 19,
		_52341674 = 20,
		_52341675 = 21,
		_52341676 = 22,
		_52341677 = 24,
		_52341678 = 25,
		_52341679 = 27,
		_52341680 = 28,
		_52341681 = 29,
		_52341682 = 30,
		_52341683 = 31,
		_52341684 = 32,
		_52341685 = 33,
		_52341686 = 34,
		_52341687 = 64,
		_52341688 = 65,
		_52341689 = 69,
		_52341690 = 70,
		_52341691 = 71
	}

	private enum _341060254
	{
		_52341692 = 0,
		_52341693 = 1,
		_52341694 = 2,
		_52341695 = 63,
		_52341696 = 64,
		_52341697 = 128
	}

	private enum _341060255
	{
		_52341698 = 0,
		_52341699 = _52341698,
		_52341700 = _52341698,
		_52341701 = 1,
		_52341702 = 2,
		_52341703 = 4,
		_52341704 = 8
	}

	private enum _341060256
	{
		_52341705 = 16,
		_52341706 = 8,
		_52341707 = 64,
		_52341708 = 3,
		_52341709 = 7,
		_52341710 = 2,
		_52341711 = 0,
		_52341712 = _52341708,
		_52341713 = 6
	}

	private enum _341060257
	{
		_52341714 = 0,
		_52341715 = 5,
		_52341716 = 6,
		_52341717 = 7,
		_52341718 = 8,
		_52341719 = 9,
		_52341720 = 10,
		_52341721 = 11,
		_52341722 = 12,
		_52341723 = 15,
		_52341724 = 32,
		_52341725 = 64,
		_52341726 = 16
	}

	private enum _341060258
	{
		_52341727 = 0,
		_52341728 = _52341727,
		_52341729 = 1,
		_52341730 = 256,
		_52341731 = 512,
		_52341732 = 1024,
		_52341733 = 65536,
		_52341734 = 131072,
		_52341735 = 262144,
		_52341736 = 524288,
		_52341737 = 1048576,
		_52341738 = 2097152
	}

	private class _341060259
	{
		public int _52341740;

		public int _52341741;

		public int _52341742;

		public int _52341743;

		public int _52341744;

		public int _52341745;

		public _341060259()
		{
			while (-101 + 102 == 0)
			{
			}
			base._002Ector();
			while (-105 - -105 != 0)
			{
			}
			while (-89 + 90 == 0)
			{
			}
			while (-102 + 102 != 0)
			{
			}
			while (-87 + 87 != 0)
			{
			}
			while (99 + -99 != 0)
			{
			}
			_52341740 = 0;
			while (8 + -8 != 0)
			{
			}
			while (21 - 20 == 0)
			{
			}
			while (39 - 39 != 0)
			{
			}
			_52341741 = 0;
			while (15 - 14 == 0)
			{
			}
			while (-112 + 113 == 0)
			{
			}
			while (-18 - -18 != 0)
			{
			}
			_52341742 = 0;
			while (81 - 80 == 0)
			{
			}
			while (122 - 122 != 0)
			{
			}
			while (85 - 85 != 0)
			{
			}
			_52341743 = 0;
			while (50 - 49 == 0)
			{
			}
			while (102 - 102 != 0)
			{
			}
			while (27 + -26 == 0)
			{
			}
			_52341744 = 0;
			while (-89 + 89 != 0)
			{
			}
			while (-48 + 48 != 0)
			{
			}
			while (-32 - -33 == 0)
			{
			}
			_52341745 = 0;
			while (-87 + 88 == 0)
			{
			}
			while (-103 + 104 == 0)
			{
			}
		}

		public bool _52341739(BinaryReader _325618410)
		{
			if (123 - 123 == 0)
			{
				if (21 - 21 == 0)
				{
					if (-82 + 83 == 0)
					{
						goto IL_00a2;
					}
					int num = _325618410.ReadInt32();
					if (43 + -43 == 0)
					{
						_52341740 = num;
						if (95 - 95 != 0)
						{
							goto IL_004a;
						}
						if (-1 - -1 != 0)
						{
							goto IL_00a2;
						}
						if (-66 - -66 == 0)
						{
							int num2 = _325618410.ReadInt32();
							if (-78 - -78 != 0)
							{
								goto IL_00a2;
							}
							_52341741 = num2;
							if (true)
							{
								goto IL_004a;
							}
						}
					}
				}
				goto IL_0112;
			}
			goto IL_00a2;
			IL_00a2:
			bool result;
			bool flag = default;
			do
			{
				result = flag;
			}
			while (-19 + 20 == 0);
			return result;
			IL_0112:
			while (true)
			{
				if (true)
				{
					flag = true;
					if (53 + -53 == 0)
					{
						break;
					}
				}
			}
			goto IL_00a2;
			IL_004a:
			while (-22 - -23 != 0)
			{
				if (-104 - -105 == 0)
				{
					break;
				}
				int num3 = _325618410.ReadInt32();
				if (-18 - -18 == 0)
				{
					_52341742 = num3;
					if (true)
					{
						break;
					}
				}
			}
			goto IL_0112;
		}
	}

	private const uint _52341608 = uint.MaxValue;

	private const int _52341609 = 1313295433;

	private const int _52341610 = 1;

	private static bool _52341611;

	private static Dictionary<int, _341060251> _52341612;

	private static Dictionary<string, DynamicMethod> _52341613;

	private static Dictionary<int, _341060259> _52341614;

	private static Dictionary<int, int> _52341615;

	private static Dictionary<int, int> _52341616;

	private static bool _52341617;

	private static object _52341618;

	private static _341060266._341060269 _52341588()
	{
		_341060266._341060269 obj = default;
		bool flag3 = default;
		BinaryReader binaryReader2 = default;
		long num3 = default;
		_341060266._341060269 obj2 = default;
		if (37 - 37 == 0)
		{
			if (-59 + 60 != 0)
			{
				obj = _341060266._341060269._52341908;
				if (87 + -87 != 0)
				{
					goto IL_032f;
				}
				if (-7 + 7 == 0)
				{
					Stream stream = _341060266._52341843("ProtectData");
					if (71 - 71 != 0)
					{
						goto IL_0687;
					}
					Stream stream2 = stream;
					if (-33 + 33 != 0)
					{
						goto IL_030b;
					}
					if (92 - 91 == 0)
					{
						goto IL_0619;
					}
					if (92 - 91 != 0)
					{
						bool flag = stream2 == null;
						if (43 + -42 == 0)
						{
							goto IL_03fe;
						}
						if (-118 - -118 == 0)
						{
							bool flag2 = !flag;
							if (3 + -2 == 0)
							{
								goto IL_071c;
							}
							flag3 = flag2;
							if (-97 - -98 != 0)
							{
								bool flag4 = flag3;
								if (-39 - -40 == 0)
								{
									goto IL_004e;
								}
								if (flag4)
								{
									if (42 - 41 == 0)
									{
										goto IL_030b;
									}
									BinaryReader binaryReader = new BinaryReader(stream2);
									if (-73 + 73 == 0)
									{
										binaryReader2 = binaryReader;
										if (true)
										{
											BinaryReader binaryReader3 = binaryReader2;
											if (-5 - -6 == 0)
											{
												goto IL_00f9;
											}
											if (true)
											{
												bool flag5 = binaryReader3 == null;
												if (93 + -93 == 0)
												{
													if (-101 - -102 == 0)
													{
														goto IL_07f7;
													}
													bool flag6 = !flag5;
													if (-123 + 124 != 0)
													{
														flag3 = flag6;
														if (99 + -99 != 0)
														{
															goto IL_032f;
														}
														bool flag7 = flag3;
														if (-14 + 15 == 0)
														{
															goto IL_02fa;
														}
														if (flag7)
														{
															BinaryReader binaryReader4 = binaryReader2;
															if (true)
															{
																int num = binaryReader4.ReadInt32();
																if (52 - 52 == 0)
																{
																	long num2 = num;
																	if (-10 + 10 != 0)
																	{
																		goto IL_030b;
																	}
																	num3 = num2;
																	if (-74 - -75 == 0)
																	{
																		goto IL_033f;
																	}
																	long num4 = num3;
																	if (-119 - -120 != 0)
																	{
																		if (-107 - -107 != 0)
																		{
																			goto IL_02fa;
																		}
																		long num5 = 1313295433L;
																		if (22 + -21 != 0)
																		{
																			bool flag8 = num4 == num5;
																			if (-84 - -85 != 0)
																			{
																				flag3 = flag8;
																				if (-16 + 16 != 0)
																				{
																					goto IL_0493;
																				}
																				bool flag9 = flag3;
																				if (-28 - -28 != 0)
																				{
																					goto IL_004e;
																				}
																				if (!flag9)
																				{
																					if (78 + -78 == 0)
																					{
																						if (-8 - -8 != 0)
																						{
																							goto IL_011c;
																						}
																						obj2 = _341060266._341060269._52341914;
																						if (-102 - -102 == 0)
																						{
																							goto IL_030b;
																						}
																					}
																					goto IL_01bf;
																				}
																				BinaryReader binaryReader5 = binaryReader2;
																				if (-21 - -22 == 0)
																				{
																					goto IL_0162;
																				}
																				int num6 = binaryReader5.ReadInt32();
																				if (120 - 119 == 0)
																				{
																					goto IL_04f0;
																				}
																				long num7 = num6;
																				if (-65 + 65 != 0)
																				{
																					goto IL_07f7;
																				}
																				num3 = num7;
																				if (110 + -110 == 0)
																				{
																					long num8 = num3;
																					if (true)
																					{
																						if (21 + -21 != 0)
																						{
																							goto IL_0225;
																						}
																						long num9 = 1L;
																						if (20 + -19 != 0)
																						{
																							bool flag10 = num8 == num9;
																							if (-48 + 48 == 0)
																							{
																								flag3 = flag10;
																								if (-123 - -124 == 0)
																								{
																									goto IL_0350;
																								}
																								bool flag11 = flag3;
																								if (true)
																								{
																									if (!flag11)
																									{
																										if (28 + -28 == 0)
																										{
																											if (124 - 123 == 0)
																											{
																												goto IL_00b1;
																											}
																											obj2 = _341060266._341060269._52341914;
																											if (118 - 118 != 0)
																											{
																												goto IL_0619;
																											}
																										}
																									}
																									else
																									{
																										BinaryReader binaryReader6 = binaryReader2;
																										if (35 - 34 != 0)
																										{
																											int num10 = binaryReader6.ReadInt32();
																											if (95 + -95 == 0)
																											{
																												long num11 = num10;
																												if (-62 - -62 == 0)
																												{
																													num3 = num11;
																													if (-81 + 81 != 0)
																													{
																														goto IL_00b1;
																													}
																													if (68 - 68 != 0)
																													{
																														goto IL_071c;
																													}
																													byte[] array = null;
																													if (-9 - -9 != 0)
																													{
																														goto IL_030b;
																													}
																													BinaryReader binaryReader7 = binaryReader2;
																													if (true)
																													{
																														long num12 = num3;
																														if (true)
																														{
																															int count = (int)num12;
																															if (17 - 16 == 0)
																															{
																																goto IL_0162;
																															}
																															byte[] array2 = binaryReader7.ReadBytes(count);
																															if (32 + -32 == 0)
																															{
																																array = array2;
																																if (-45 - -45 == 0)
																																{
																																	byte[] buffer = array;
																																	if (true)
																																	{
																																		MemoryStream input = new MemoryStream(buffer);
																																		if (39 - 39 == 0)
																																		{
																																			BinaryReader binaryReader8 = new BinaryReader(input);
																																			if (101 + -101 == 0)
																																			{
																																				BinaryReader binaryReader9 = _341060266._341060307._52342067(binaryReader8);
																																				if (15 - 14 == 0)
																																				{
																																					goto IL_071c;
																																				}
																																				binaryReader2 = binaryReader9;
																																				if (-2 + 2 != 0)
																																				{
																																					goto IL_011c;
																																				}
																																				BinaryReader binaryReader10 = binaryReader2;
																																				if (30 + -29 == 0)
																																				{
																																					goto IL_01bf;
																																				}
																																				if (-21 + 21 == 0)
																																				{
																																					bool flag12 = binaryReader10 == null;
																																					if (-114 + 114 == 0)
																																					{
																																						if (27 - 27 != 0)
																																						{
																																							goto IL_00b1;
																																						}
																																						bool flag13 = !flag12;
																																						if (-113 - -113 == 0)
																																						{
																																							flag3 = flag13;
																																							if (17 - 16 == 0)
																																							{
																																								goto IL_02fa;
																																							}
																																							goto IL_03fe;
																																						}
																																						goto IL_004e;
																																					}
																																					goto IL_033f;
																																				}
																																			}
																																		}
																																	}
																																	goto IL_030b;
																																}
																																goto IL_004e;
																															}
																															goto IL_00b1;
																														}
																													}
																												}
																												goto IL_0421;
																											}
																											goto IL_0493;
																										}
																									}
																									goto IL_030b;
																								}
																								goto IL_0769;
																							}
																						}
																						goto IL_00f9;
																					}
																					goto IL_032f;
																				}
																			}
																			goto IL_030b;
																		}
																	}
																	goto IL_0225;
																}
															}
															goto IL_0493;
														}
														if (5 - 5 == 0)
														{
															if (85 + -85 == 0)
															{
																obj2 = _341060266._341060269._52341914;
																if (119 - 118 == 0)
																{
																	goto IL_033f;
																}
															}
														}
													}
												}
												goto IL_030b;
											}
										}
										goto IL_032f;
									}
									goto IL_0039;
								}
								if (-7 - -8 != 0)
								{
									if (99 + -99 == 0)
									{
										obj2 = _341060266._341060269._52341914;
										if (18 + -18 == 0)
										{
											goto IL_030b;
										}
									}
									goto IL_07f7;
								}
								goto IL_0421;
							}
						}
						goto IL_033f;
					}
				}
			}
			goto IL_004e;
		}
		goto IL_013f;
		IL_02fa:
		BinaryReader binaryReader11 = binaryReader2;
		long num15 = default;
		if (90 + -90 == 0)
		{
			int num13 = binaryReader11.ReadInt32();
			if (96 - 95 != 0)
			{
				long num14 = num13;
				if (43 + -43 != 0)
				{
					goto IL_0225;
				}
				num15 = num14;
				if (true)
				{
					goto IL_04f0;
				}
				goto IL_071c;
			}
			goto IL_0421;
		}
		goto IL_033f;
		IL_0493:
		if (99 - 98 == 0)
		{
			goto IL_013f;
		}
		goto IL_0225;
		IL_004e:
		if (-112 + 113 == 0)
		{
			goto IL_01bf;
		}
		obj2 = _341060266._341060269._52341914;
		if (-120 - -121 == 0)
		{
			goto IL_0619;
		}
		goto IL_030b;
		IL_0769:
		_341060266._341060269 obj3 = obj;
		if (93 - 93 == 0)
		{
			obj2 = obj3;
			if (96 - 95 == 0)
			{
				goto IL_0039;
			}
		}
		goto IL_030b;
		IL_0225:
		_341060259 obj4 = new _341060259();
		if (45 - 45 != 0)
		{
			goto IL_030b;
		}
		_341060259 obj5 = obj4;
		if (2 + -2 != 0)
		{
			goto IL_00f9;
		}
		goto IL_0162;
		IL_032f:
		if (-30 + 30 != 0)
		{
			goto IL_013f;
		}
		goto IL_0421;
		IL_0421:
		long num17 = default;
		long num16 = num17;
		if (55 + -54 == 0)
		{
			goto IL_03fe;
		}
		if (-104 - -104 == 0)
		{
			long num18 = 1L;
			if (47 + -47 == 0)
			{
				long num19 = num16 + num18;
				if (92 + -91 == 0)
				{
					goto IL_07f7;
				}
				num17 = num19;
				if (-106 - -107 != 0)
				{
					goto IL_00b1;
				}
			}
			goto IL_004e;
		}
		goto IL_030b;
		IL_033f:
		BinaryReader binaryReader12 = binaryReader2;
		if (true)
		{
			int num20 = binaryReader12.ReadInt32();
			if (104 + -103 != 0)
			{
				long num21 = num20;
				if (81 - 80 == 0)
				{
					goto IL_04f0;
				}
				num3 = num21;
				if (-93 + 94 != 0)
				{
					goto IL_0619;
				}
			}
		}
		goto IL_030b;
		IL_0162:
		_341060259 obj6 = obj5;
		if (86 + -85 == 0)
		{
			goto IL_07f7;
		}
		BinaryReader binaryReader13 = binaryReader2;
		if (87 - 86 == 0)
		{
			goto IL_02fa;
		}
		bool flag14 = obj6._52341739(binaryReader13);
		if (-14 + 14 == 0)
		{
			flag3 = flag14;
			if (-47 - -47 == 0)
			{
				goto IL_00f9;
			}
			goto IL_01bf;
		}
		goto IL_004e;
		IL_07f7:
		if (-37 + 37 != 0)
		{
			goto IL_030b;
		}
		goto IL_032f;
		IL_0687:
		if (true)
		{
			goto IL_01bf;
		}
		goto IL_0350;
		IL_0039:
		Dictionary<int, _341060259> dictionary = _52341614;
		if (-89 + 89 != 0)
		{
			goto IL_04f0;
		}
		_341060259 obj7 = obj5;
		if (-78 + 78 == 0)
		{
			int key = obj7._52341740;
			if (43 + -43 == 0)
			{
				_341060259 value = obj5;
				if (2 - 1 == 0)
				{
					goto IL_030b;
				}
				dictionary[key] = value;
				if (-16 + 16 != 0)
				{
					goto IL_00f9;
				}
				goto IL_07f7;
			}
		}
		goto IL_033f;
		IL_0619:
		long num22 = num3;
		if (-40 - -41 == 0)
		{
			goto IL_004e;
		}
		if (-4 + 4 == 0)
		{
			long num23 = 1313295433L;
			if (102 - 102 != 0)
			{
				goto IL_0039;
			}
			bool flag15 = num22 == num23;
			if (-18 - -18 != 0)
			{
				goto IL_004e;
			}
			flag3 = flag15;
			if (-100 - -100 != 0)
			{
				goto IL_00b1;
			}
		}
		goto IL_013f;
		IL_03fe:
		bool flag16 = flag3;
		if (84 + -83 == 0)
		{
			goto IL_0039;
		}
		if (flag16)
		{
			goto IL_033f;
		}
		if (true)
		{
			goto IL_004e;
		}
		goto IL_0350;
		IL_04f0:
		long num24;
		while (61 - 60 != 0)
		{
			num24 = 0L;
			if (-62 + 63 == 0)
			{
				continue;
			}
			goto IL_078b;
		}
		goto IL_071c;
		IL_011c:
		bool flag17 = flag3;
		if (123 - 123 != 0)
		{
			goto IL_071c;
		}
		if (flag17)
		{
			goto IL_0493;
		}
		if (-96 + 97 == 0)
		{
			goto IL_00f9;
		}
		goto IL_0769;
		IL_078b:
		num17 = num24;
		if (29 - 29 == 0)
		{
			goto IL_00b1;
		}
		goto IL_02fa;
		IL_030b:
		_341060266._341060269 result = obj2;
		if (127 + -126 == 0)
		{
			goto IL_004e;
		}
		return result;
		IL_00f9:
		bool flag18 = flag3;
		if (21 - 21 == 0)
		{
			if (flag18)
			{
				goto IL_0039;
			}
			if (50 - 49 == 0)
			{
				goto IL_004e;
			}
		}
		goto IL_0687;
		IL_013f:
		bool flag19 = flag3;
		if (-11 - -12 == 0)
		{
			goto IL_0350;
		}
		if (flag19)
		{
			goto IL_02fa;
		}
		if (-50 + 51 == 0)
		{
			goto IL_030b;
		}
		goto IL_071c;
		IL_0350:
		if (-(-1) == 0)
		{
			goto IL_00b1;
		}
		obj2 = _341060266._341060269._52341914;
		if (-64 + 65 == 0)
		{
			goto IL_0421;
		}
		goto IL_030b;
		IL_071c:
		if (-12 - -12 == 0)
		{
			obj2 = _341060266._341060269._52341914;
			if (-46 + 46 != 0)
			{
				goto IL_032f;
			}
		}
		goto IL_030b;
		IL_00b1:
		long num25 = num17;
		if (96 - 95 == 0)
		{
			goto IL_032f;
		}
		long num26 = num15;
		if (-104 - -105 == 0)
		{
			goto IL_030b;
		}
		bool flag20 = num25 < num26;
		if (-105 + 105 != 0)
		{
			goto IL_0769;
		}
		flag3 = flag20;
		if (true)
		{
			goto IL_011c;
		}
		goto IL_033f;
		IL_01bf:
		if (89 - 89 == 0)
		{
			_52341612 = null;
			if (-103 + 104 == 0)
			{
				goto IL_004e;
			}
			goto IL_0350;
		}
		goto IL_02fa;
	}

	private static _341060266._341060269 _52341589(int _32296119, bool _32296120)
	{
		_341060266._341060269 obj = default;
		bool flag3 = default;
		BinaryReader binaryReader2 = default;
		long num3 = default;
		byte[] array = default;
		long num14 = default;
		long num16 = default;
		_341060266._341060269 obj2 = default;
		if (-8 - -9 != 0)
		{
			if (32 + -32 != 0)
			{
				goto IL_0849;
			}
			obj = _341060266._341060269._52341908;
			if (true)
			{
				if (74 - 73 != 0)
				{
					Stream stream = _341060266._52341843("ProtectData");
					if (118 - 118 == 0)
					{
						Stream stream2 = stream;
						if (-66 + 66 == 0)
						{
							if (-17 - -18 != 0)
							{
								if (22 - 22 != 0)
								{
									goto IL_0064;
								}
								bool flag = stream2 == null;
								if (14 - 13 == 0)
								{
									goto IL_03a5;
								}
								if (47 + -47 != 0)
								{
									goto IL_0052;
								}
								bool flag2 = !flag;
								if (-11 + 12 == 0)
								{
									goto IL_04e5;
								}
								flag3 = flag2;
								if (57 - 57 != 0)
								{
									goto IL_01a6;
								}
								bool flag4 = flag3;
								if (-13 + 13 == 0)
								{
									if (flag4)
									{
										if (123 - 122 == 0)
										{
											goto IL_07cd;
										}
										BinaryReader binaryReader = new BinaryReader(stream2);
										if (117 - 117 != 0)
										{
											goto IL_0c45;
										}
										binaryReader2 = binaryReader;
										if (-57 + 57 != 0)
										{
											goto IL_0052;
										}
										BinaryReader binaryReader3 = binaryReader2;
										if (-110 - -111 == 0)
										{
											goto IL_032a;
										}
										if (true)
										{
											bool flag5 = binaryReader3 == null;
											if (2 + -2 != 0)
											{
												goto IL_0005;
											}
											if (105 - 105 != 0)
											{
												goto IL_0134;
											}
											bool flag6 = !flag5;
											if (35 + -35 != 0)
											{
												goto IL_03a5;
											}
											flag3 = flag6;
											if (52 - 52 != 0)
											{
												goto IL_0064;
											}
											bool flag7 = flag3;
											if (true)
											{
												if (flag7)
												{
													BinaryReader binaryReader4 = binaryReader2;
													if (true)
													{
														int num = binaryReader4.ReadInt32();
														if (85 - 84 != 0)
														{
															long num2 = num;
															if (-44 + 44 != 0)
															{
																goto IL_04e5;
															}
															num3 = num2;
															if (57 + -57 != 0)
															{
																goto IL_03a5;
															}
															long num4 = num3;
															if (-100 - -101 == 0)
															{
																goto IL_01cc;
															}
															if (-65 + 65 == 0)
															{
																long num5 = 1313295433L;
																if (-32 - -32 == 0)
																{
																	bool flag8 = num4 == num5;
																	if (true)
																	{
																		flag3 = flag8;
																		if (-13 + 14 == 0)
																		{
																			goto IL_008f;
																		}
																		bool flag9 = flag3;
																		if (-84 + 84 != 0)
																		{
																			goto IL_00ec;
																		}
																		if (flag9)
																		{
																			BinaryReader binaryReader5 = binaryReader2;
																			if (-48 - -49 == 0)
																			{
																				goto IL_0618;
																			}
																			int num6 = binaryReader5.ReadInt32();
																			if (-31 + 32 == 0)
																			{
																				goto IL_085b;
																			}
																			long num7 = num6;
																			if (-30 - -30 != 0)
																			{
																				goto IL_008f;
																			}
																			num3 = num7;
																			if (-55 - -55 != 0)
																			{
																				goto IL_01cc;
																			}
																			long num8 = num3;
																			if (47 + -46 != 0)
																			{
																				if (true)
																				{
																					long num9 = 1L;
																					if (-5 - -6 != 0)
																					{
																						bool flag10 = num8 == num9;
																						if (112 - 111 == 0)
																						{
																							goto IL_063f;
																						}
																						flag3 = flag10;
																						if (-104 - -105 != 0)
																						{
																							bool flag11 = flag3;
																							if (-119 - -120 != 0)
																							{
																								if (flag11)
																								{
																									BinaryReader binaryReader6 = binaryReader2;
																									if (-108 + 108 != 0)
																									{
																										goto IL_032a;
																									}
																									int num10 = binaryReader6.ReadInt32();
																									if (51 - 51 != 0)
																									{
																										goto IL_05b1;
																									}
																									long num11 = num10;
																									if (15 - 15 != 0)
																									{
																										goto IL_0041;
																									}
																									num3 = num11;
																									if (-71 + 72 != 0)
																									{
																										BinaryReader binaryReader7 = binaryReader2;
																										if (-84 - -85 == 0)
																										{
																											goto IL_033c;
																										}
																										Stream baseStream = binaryReader7.BaseStream;
																										if (18 + -18 != 0)
																										{
																											goto IL_063f;
																										}
																										long offset = num3;
																										if (true)
																										{
																											if (-35 + 36 == 0)
																											{
																												goto IL_008f;
																											}
																											baseStream.Seek(offset, SeekOrigin.Current);
																											if (121 + -121 == 0)
																											{
																												if (-106 - -106 != 0)
																												{
																													goto IL_0393;
																												}
																												if (93 - 93 == 0)
																												{
																													array = null;
																													if (-12 + 12 != 0)
																													{
																														goto IL_07cd;
																													}
																													BinaryReader binaryReader8 = binaryReader2;
																													if (106 - 106 == 0)
																													{
																														int num12 = binaryReader8.ReadInt32();
																														if (106 - 106 != 0)
																														{
																															goto IL_0299;
																														}
																														long num13 = num12;
																														if (65 - 65 != 0)
																														{
																															goto IL_0849;
																														}
																														num14 = num13;
																														if (-59 + 59 != 0)
																														{
																															goto IL_01a6;
																														}
																														if (-70 - -71 != 0)
																														{
																															long num15 = 0L;
																															if (true)
																															{
																																num16 = num15;
																																if (true)
																																{
																																	goto IL_008f;
																																}
																																goto IL_023e;
																															}
																															goto IL_0c45;
																														}
																													}
																													goto IL_03a5;
																												}
																												goto IL_01cc;
																											}
																											goto IL_00ec;
																										}
																										goto IL_09a3;
																									}
																								}
																								else
																								{
																									if (29 - 29 != 0)
																									{
																										goto IL_02be;
																									}
																									if (-95 - -96 == 0)
																									{
																										goto IL_0c45;
																									}
																									if (-110 + 110 == 0)
																									{
																										obj2 = _341060266._341060269._52341914;
																										if (99 + -99 != 0)
																										{
																											goto IL_0382;
																										}
																									}
																								}
																								goto IL_0849;
																							}
																							goto IL_0134;
																						}
																						goto IL_05d2;
																					}
																					goto IL_01dd;
																				}
																				goto IL_0b9a;
																			}
																		}
																		else if (110 - 110 != 0)
																		{
																			goto IL_05b1;
																		}
																		if (-23 - -23 == 0)
																		{
																			if (29 + -28 == 0)
																			{
																				goto IL_0299;
																			}
																			obj2 = _341060266._341060269._52341914;
																			if (114 - 114 != 0)
																			{
																				goto IL_0c45;
																			}
																		}
																	}
																	goto IL_0849;
																}
																goto IL_0041;
															}
														}
														goto IL_0052;
													}
													goto IL_0170;
												}
												if (-74 - -74 == 0)
												{
													if (98 + -97 == 0)
													{
														goto IL_02f4;
													}
													obj2 = _341060266._341060269._52341914;
													if (50 - 50 != 0)
													{
														goto IL_0ac4;
													}
												}
											}
										}
									}
									else
									{
										if (-5 + 5 != 0)
										{
											goto IL_0382;
										}
										if (6 - 6 != 0)
										{
											goto IL_01a6;
										}
										obj2 = _341060266._341060269._52341914;
										if (-114 + 114 != 0)
										{
											goto IL_01dd;
										}
									}
									goto IL_0849;
								}
							}
							goto IL_063f;
						}
						goto IL_0b9a;
					}
				}
				goto IL_0041;
			}
			goto IL_008f;
		}
		goto IL_033c;
		IL_0618:
		if (-117 - -118 != 0)
		{
			obj2 = _341060266._341060269._52341914;
			if (74 - 74 == 0)
			{
				goto IL_0849;
			}
			goto IL_0170;
		}
		goto IL_033c;
		IL_0005:
		_341060251 obj3 = new _341060251();
		if (-18 - -18 != 0)
		{
			goto IL_01a6;
		}
		_341060251 obj4 = obj3;
		if (-83 + 83 == 0)
		{
			goto IL_032a;
		}
		goto IL_0849;
		IL_0170:
		if (84 - 83 == 0)
		{
			goto IL_0849;
		}
		long num17 = 0L;
		if (43 + -43 == 0)
		{
			num16 = num17;
			if (85 + -85 == 0)
			{
				goto IL_0299;
			}
			goto IL_00ec;
		}
		goto IL_0393;
		IL_0393:
		bool flag12 = flag3;
		if (10 + -10 == 0)
		{
			if (!flag12)
			{
				if (-104 - -105 == 0)
				{
					goto IL_0299;
				}
				goto IL_03a5;
			}
			goto IL_085b;
		}
		goto IL_01cc;
		IL_03a5:
		if (-97 + 98 != 0)
		{
			obj2 = _341060266._341060269._52341914;
			if (123 - 123 == 0)
			{
			}
			goto IL_0849;
		}
		goto IL_0382;
		IL_0849:
		_341060266._341060269 result = obj2;
		if (-7 - -8 == 0)
		{
			goto IL_063f;
		}
		return result;
		IL_01bd:
		if (true)
		{
			goto IL_0052;
		}
		goto IL_0849;
		IL_063f:
		_341060266._341060269 obj5 = obj;
		if (-16 + 16 != 0)
		{
			goto IL_05b1;
		}
		if (3 + -2 == 0)
		{
			goto IL_01a6;
		}
		bool flag13 = obj5 == _341060266._341060269._52341908;
		if (54 - 54 == 0)
		{
			flag3 = flag13;
			if (83 + -83 == 0)
			{
				goto IL_01dd;
			}
			goto IL_05d2;
		}
		goto IL_02be;
		IL_0c8e:
		if (-8 - -8 == 0)
		{
			goto IL_0005;
		}
		goto IL_023e;
		IL_023e:
		bool flag14 = flag3;
		if (-49 - -50 == 0)
		{
			goto IL_0650;
		}
		if (flag14)
		{
			goto IL_05c1;
		}
		if (true)
		{
			goto IL_05b1;
		}
		goto IL_0849;
		IL_01cc:
		if (-43 - -44 == 0)
		{
			goto IL_01a6;
		}
		obj2 = _341060266._341060269._52341914;
		if (-8 - -9 == 0)
		{
			goto IL_085b;
		}
		goto IL_0849;
		IL_0064:
		Dictionary<int, _341060251> dictionary = _52341612;
		if (-66 - -66 == 0)
		{
			_341060251 obj6 = obj4;
			if (82 - 81 == 0)
			{
				goto IL_05b1;
			}
			int key = obj6._52341621;
			if (119 + -119 == 0)
			{
				_341060251 value = obj4;
				if (43 + -43 != 0)
				{
					goto IL_0134;
				}
				dictionary[key] = value;
				if (49 - 48 == 0)
				{
					goto IL_0299;
				}
				goto IL_0c45;
			}
		}
		goto IL_01cc;
		IL_085b:
		byte[] array2 = array;
		if (32 + -32 == 0)
		{
			if (96 - 95 == 0)
			{
				goto IL_0393;
			}
			bool flag15 = _32296120;
			if (-(-1) != 0)
			{
				_341060266._341060269 obj7 = _341060266._52341828(array2, _32296119, flag15);
				if (-43 + 43 != 0)
				{
					goto IL_0382;
				}
				obj = obj7;
				if (72 + -71 == 0)
				{
					goto IL_033c;
				}
				goto IL_063f;
			}
		}
		goto IL_01dd;
		IL_05c1:
		BinaryReader binaryReader9 = binaryReader2;
		if (-105 + 105 == 0)
		{
			int num18 = binaryReader9.ReadInt32();
			if (6 + -6 == 0)
			{
				long num19 = num18;
				if (15 - 14 == 0)
				{
					goto IL_008f;
				}
				num14 = num19;
				if (110 - 109 == 0)
				{
					goto IL_0041;
				}
				goto IL_0170;
			}
		}
		goto IL_023e;
		IL_01dd:
		bool flag16 = flag3;
		if (26 + -26 != 0)
		{
			goto IL_0618;
		}
		if (flag16)
		{
			goto IL_00ec;
		}
		if (87 - 87 == 0)
		{
			goto IL_0041;
		}
		goto IL_0134;
		IL_09a3:
		long num20 = num16;
		if (121 + -121 == 0)
		{
			if (55 + -54 == 0)
			{
				goto IL_0134;
			}
			long num21 = 1L;
			if (92 - 92 == 0)
			{
				long num22 = num20 + num21;
				if (-3 - -4 == 0)
				{
					goto IL_0849;
				}
				num16 = num22;
				if (-107 - -107 != 0)
				{
					goto IL_0170;
				}
				goto IL_0299;
			}
			goto IL_0052;
		}
		goto IL_033c;
		IL_07cd:
		long num25;
		while (true)
		{
			bool flag17 = flag3;
			if (-14 + 15 == 0)
			{
				break;
			}
			if (!flag17)
			{
				goto IL_01bd;
			}
			if (-4 + 4 == 0)
			{
				BinaryReader binaryReader10 = binaryReader2;
				if (68 + -67 == 0)
				{
					goto IL_00ec;
				}
				int num23 = binaryReader10.ReadInt32();
				if (56 + -56 != 0)
				{
					goto IL_0849;
				}
				long num24 = num23;
				if (-125 - -126 != 0)
				{
					num25 = num24;
					if (-9 - -9 != 0)
					{
						continue;
					}
					goto IL_05a0;
				}
				goto IL_033c;
			}
			goto IL_0c8e;
		}
		goto IL_008f;
		IL_0134:
		long num26 = num3;
		if (17 - 16 != 0)
		{
			if (-1 - -1 != 0)
			{
				goto IL_063f;
			}
			long num27 = 1313295433L;
			if (-72 - -72 == 0)
			{
				bool flag18 = num26 == num27;
				if (69 - 69 != 0)
				{
					goto IL_0064;
				}
				flag3 = flag18;
				if (true)
				{
					goto IL_023e;
				}
				goto IL_02be;
			}
			goto IL_03a5;
		}
		goto IL_0299;
		IL_0ac4:
		if (-25 + 25 == 0)
		{
			_52341612 = null;
			if (true)
			{
				goto IL_02f4;
			}
			goto IL_0849;
		}
		goto IL_05c1;
		IL_0b9a:
		bool flag19 = flag3;
		if (86 - 85 == 0)
		{
			goto IL_0849;
		}
		if (!flag19)
		{
			if (-97 + 97 == 0)
			{
				goto IL_02be;
			}
			goto IL_07cd;
		}
		goto IL_0c8e;
		IL_0041:
		_341060266._341060269 obj8 = obj;
		if (-22 - -23 == 0)
		{
			goto IL_008f;
		}
		obj2 = obj8;
		if (125 - 125 == 0)
		{
			goto IL_0849;
		}
		goto IL_0134;
		IL_00ec:
		byte[] buffer = array;
		if (-82 + 83 == 0)
		{
			goto IL_01dd;
		}
		MemoryStream input = new MemoryStream(buffer);
		if (8 + -7 != 0)
		{
			BinaryReader binaryReader11 = new BinaryReader(input);
			if (-101 - -102 != 0)
			{
				BinaryReader binaryReader12 = _341060266._341060307._52342067(binaryReader11);
				if (-19 - -19 == 0)
				{
					binaryReader2 = binaryReader12;
					if (true)
					{
						goto IL_0382;
					}
					goto IL_0b9a;
				}
				goto IL_05c1;
			}
		}
		goto IL_0849;
		IL_0299:
		long num28 = num16;
		if (68 - 68 == 0)
		{
			long num29 = num14;
			if (-38 - -39 == 0)
			{
				goto IL_0170;
			}
			bool flag20 = num28 < num29;
			if (-113 + 113 != 0)
			{
				goto IL_008f;
			}
			flag3 = flag20;
			if (96 - 96 != 0)
			{
				goto IL_0005;
			}
			goto IL_0b9a;
		}
		goto IL_0849;
		IL_04e5:
		if (-26 - -27 == 0)
		{
			goto IL_0064;
		}
		goto IL_09a3;
		IL_0c45:
		if (-3 - -3 != 0)
		{
			goto IL_032a;
		}
		goto IL_04e5;
		IL_032a:
		_341060251 obj9 = obj4;
		if (0 + 0 != 0)
		{
			goto IL_0005;
		}
		BinaryReader binaryReader13 = binaryReader2;
		if (-37 + 37 == 0)
		{
			bool flag21 = obj9._52341619(binaryReader13);
			if (65 + -65 != 0)
			{
				goto IL_063f;
			}
			flag3 = flag21;
			if (-67 + 68 == 0)
			{
				goto IL_01cc;
			}
			goto IL_0650;
		}
		goto IL_0041;
		IL_033c:
		int num30;
		while (true)
		{
			BinaryReader binaryReader14 = binaryReader2;
			if (18 - 18 != 0)
			{
				break;
			}
			num30 = binaryReader14.ReadInt32();
			if (-21 + 22 == 0)
			{
				continue;
			}
			goto IL_00b3;
		}
		goto IL_05b1;
		IL_0382:
		BinaryReader binaryReader15 = binaryReader2;
		if (39 - 38 == 0)
		{
			goto IL_00ec;
		}
		if (-83 + 84 != 0)
		{
			bool flag22 = binaryReader15 == null;
			if (-32 + 32 == 0)
			{
				if (55 + -54 == 0)
				{
					goto IL_05c1;
				}
				bool flag23 = !flag22;
				if (-117 - -117 == 0)
				{
					flag3 = flag23;
					if (true)
					{
						goto IL_01a6;
					}
					goto IL_09a3;
				}
				goto IL_0170;
			}
			goto IL_0c45;
		}
		goto IL_0299;
		IL_02f4:
		if (-101 - -101 != 0)
		{
			goto IL_00ec;
		}
		obj2 = _341060266._341060269._52341914;
		if (81 - 80 == 0)
		{
			goto IL_0170;
		}
		goto IL_0849;
		IL_0650:
		bool flag24 = flag3;
		if (true)
		{
			if (flag24)
			{
				goto IL_0064;
			}
			if (19 + -19 != 0)
			{
				goto IL_03a5;
			}
			goto IL_05d2;
		}
		goto IL_0ac4;
		IL_01a6:
		while (true)
		{
			bool flag25 = flag3;
			if (-92 + 93 == 0)
			{
				break;
			}
			if (!flag25)
			{
				if (103 - 103 != 0)
				{
					continue;
				}
				goto IL_01cc;
			}
			goto IL_033c;
		}
		goto IL_0849;
		IL_02be:
		if (91 - 90 == 0)
		{
			goto IL_0ac4;
		}
		obj2 = _341060266._341060269._52341908;
		if (-39 - -40 != 0)
		{
			goto IL_0849;
		}
		goto IL_03a5;
		IL_05d2:
		if (-1 - -2 == 0)
		{
			goto IL_0064;
		}
		goto IL_0ac4;
		IL_05a0:
		BinaryReader binaryReader16 = binaryReader2;
		if (-102 - -102 == 0)
		{
			int num31 = binaryReader16.ReadInt32();
			if (-11 - -12 != 0)
			{
				long num32 = num31;
				if (-14 + 14 != 0)
				{
					goto IL_085b;
				}
				long num33 = num32;
				if (111 + -111 != 0)
				{
					goto IL_0ac4;
				}
				if (-104 + 105 == 0)
				{
					goto IL_0299;
				}
				if (54 + -53 == 0)
				{
					goto IL_02f4;
				}
				long num34 = _32296119;
				if (106 + -105 == 0)
				{
					goto IL_0393;
				}
				bool flag26 = num25 == num34;
				if (-12 - -13 == 0)
				{
					goto IL_0c8e;
				}
				flag3 = flag26;
				if (-78 - -78 != 0)
				{
					goto IL_00ec;
				}
				bool flag27 = flag3;
				if (73 - 72 == 0)
				{
					goto IL_063f;
				}
				if (!flag27)
				{
					if (-104 + 105 == 0)
					{
						goto IL_033c;
					}
					if (24 + -23 == 0)
					{
						goto IL_0170;
					}
					BinaryReader binaryReader17 = binaryReader2;
					if (-2 + 2 != 0)
					{
						goto IL_00ec;
					}
					Stream baseStream2 = binaryReader17.BaseStream;
					if (3 - 2 == 0)
					{
						goto IL_0c8e;
					}
					if (-13 + 13 == 0)
					{
						if (-114 - -115 == 0)
						{
							goto IL_0618;
						}
						baseStream2.Seek(num33, SeekOrigin.Current);
						if (2 + -2 != 0)
						{
							goto IL_085b;
						}
						if (119 + -119 != 0)
						{
							goto IL_01dd;
						}
						long num35 = num16;
						if (126 + -126 != 0)
						{
							goto IL_02f4;
						}
						if (66 - 66 == 0)
						{
							long num36 = 1L;
							if (46 + -46 == 0)
							{
								long num37 = num35 + num36;
								if (-78 - -78 == 0)
								{
									num16 = num37;
									if (true)
									{
										goto IL_008f;
									}
									goto IL_05d2;
								}
								goto IL_0064;
							}
						}
					}
				}
				else
				{
					BinaryReader binaryReader18 = binaryReader2;
					if (55 - 54 == 0)
					{
						goto IL_00ec;
					}
					if (21 - 21 != 0)
					{
						goto IL_01a6;
					}
					int count = (int)num33;
					if (-79 + 80 == 0)
					{
						goto IL_0393;
					}
					byte[] array3 = binaryReader18.ReadBytes(count);
					if (89 + -89 != 0)
					{
						goto IL_0382;
					}
					array = array3;
					if (true)
					{
						goto IL_0052;
					}
				}
			}
			goto IL_0849;
		}
		goto IL_0064;
		IL_008f:
		long num38 = num16;
		if (53 + -53 != 0)
		{
			goto IL_05b1;
		}
		long num39 = num14;
		if (119 - 119 != 0)
		{
			goto IL_0052;
		}
		bool flag28 = num38 < num39;
		if (-14 + 15 == 0)
		{
			goto IL_0382;
		}
		flag3 = flag28;
		if (43 + -42 == 0)
		{
			goto IL_0041;
		}
		goto IL_07cd;
		IL_00b3:
		long num40 = num30;
		if (95 - 95 != 0)
		{
			goto IL_07cd;
		}
		num3 = num40;
		if (-14 - -15 == 0)
		{
			goto IL_00ec;
		}
		goto IL_0134;
		IL_0052:
		byte[] array4 = array;
		if (52 - 51 == 0)
		{
			goto IL_0849;
		}
		if (-19 + 20 == 0)
		{
			goto IL_0170;
		}
		bool flag29 = array4 == null;
		if (-7 - -7 == 0)
		{
			if (-30 + 31 == 0)
			{
				goto IL_0650;
			}
			bool flag30 = !flag29;
			if (26 + -25 == 0)
			{
				goto IL_063f;
			}
			flag3 = flag30;
			if (-109 - -109 == 0)
			{
				goto IL_0393;
			}
			goto IL_0ac4;
		}
		goto IL_0618;
		IL_05b1:
		if (47 + -47 != 0)
		{
			goto IL_033c;
		}
		goto IL_0618;
	}

	private static _341060266._341060269 _52341590()
	{
		if (-103 + 104 == 0)
		{
		}
		_341060266._341060269 obj;
		Mutex mutex2 = default;
		while (true)
		{
			if (39 - 39 == 0)
			{
				obj = _341060266._341060269._52341908;
				if (true)
				{
					goto IL_003f;
				}
				goto IL_0076;
			}
			continue;
			IL_0076:
			Mutex mutex = mutex2;
			if (102 - 102 == 0)
			{
				mutex.WaitOne();
				if (true)
				{
					break;
				}
			}
			goto IL_003f;
			IL_003f:
			Mutex mutex3;
			while (true)
			{
				if (-89 + 89 != 0)
				{
					continue;
				}
				string name = _341060266._52341820();
				if (15 - 14 != 0)
				{
					mutex3 = new Mutex(initiallyOwned: false, name);
					if (-18 - -18 != 0)
					{
						continue;
					}
					goto IL_002f;
				}
				break;
			}
			continue;
			IL_002f:
			mutex2 = mutex3;
			if (true)
			{
			}
			goto IL_0076;
		}
		_341060266._341060269 obj6 = default;
		try
		{
			bool flag = _52341611;
			if (-101 + 102 == 0)
			{
				goto IL_020d;
			}
			bool flag2 = flag;
			if (-105 - -105 != 0)
			{
				goto IL_01b8;
			}
			bool flag3 = flag2;
			if (-89 + 90 == 0)
			{
				goto IL_0171;
			}
			if (flag3)
			{
				goto IL_013c;
			}
			if (-102 + 102 != 0)
			{
				goto IL_01b8;
			}
			if (-87 + 87 != 0)
			{
				goto IL_0181;
			}
			_341060266._341060269 obj2 = _341060266._52341821();
			if (99 + -99 != 0)
			{
				goto IL_0160;
			}
			obj = obj2;
			if (8 + -8 != 0)
			{
				goto IL_0160;
			}
			_341060266._341060269 obj3 = obj;
			if (21 - 20 == 0)
			{
				goto IL_01b8;
			}
			if (39 - 39 == 0)
			{
				bool flag4 = obj3 == _341060266._341060269._52341908;
				if (true)
				{
					flag2 = flag4;
					if (-112 + 113 != 0)
					{
						bool flag5 = flag2;
						if (-18 - -18 != 0 || flag5)
						{
							goto IL_020d;
						}
						if (81 - 80 != 0)
						{
							goto IL_01b8;
						}
					}
					goto IL_0160;
				}
				goto IL_01b8;
			}
			goto end_IL_00a9;
			IL_0171:
			if (true)
			{
				goto IL_013c;
			}
			goto IL_0160;
			IL_013c:
			if (-103 + 104 == 0)
			{
				goto IL_0181;
			}
			goto IL_02ce;
			IL_020d:
			_341060266._341060269 obj4 = _52341588();
			if (true)
			{
				obj = obj4;
				if (-89 + 89 == 0)
				{
					goto IL_0181;
				}
				goto IL_01b8;
			}
			goto end_IL_00a9;
			IL_01b8:
			if (122 - 122 == 0)
			{
			}
			goto IL_0160;
			IL_0181:
			while (-48 + 48 == 0)
			{
				_52341611 = true;
				if (-32 - -33 == 0)
				{
					continue;
				}
				goto IL_0171;
			}
			goto IL_01b8;
			IL_0160:
			_341060266._341060269 obj5 = obj;
			if (85 - 85 != 0)
			{
				goto IL_01b8;
			}
			obj6 = obj5;
			if (true)
			{
			}
			end_IL_00a9:;
		}
		finally
		{
			Mutex mutex4 = mutex2;
			if (-89 + 89 == 0)
			{
				mutex4.ReleaseMutex();
				if (50 - 49 == 0)
				{
					goto IL_0273;
				}
			}
			while (-18 - -18 != 0)
			{
			}
			goto IL_0273;
			IL_0273:
			while (81 - 80 == 0)
			{
			}
		}
		goto IL_029d;
		IL_029d:
		while (-70 - -70 != 0)
		{
		}
		goto IL_02ad;
		IL_02ce:
		_341060266._341060269 obj7 = obj;
		if (true)
		{
			obj6 = obj7;
			if (-78 - -78 == 0)
			{
			}
			goto IL_029d;
		}
		goto IL_02ad;
		IL_02ad:
		_341060266._341060269 result = obj6;
		if (-79 - -80 == 0)
		{
			goto IL_029d;
		}
		return result;
	}

	private static int _52341591(byte[] _351776040, ref int _351776041)
	{
		int num = default;
		bool flag3 = default;
		if (-30 - -30 == 0)
		{
			if (73 + -73 != 0)
			{
				goto IL_0771;
			}
			num = 0;
			if (true)
			{
				if (22 + -22 == 0)
				{
					if (-87 + 87 == 0)
					{
						int num2 = _351776041;
						if (-34 + 35 == 0)
						{
							goto IL_0771;
						}
						byte b2 = _351776040[num2];
						if (56 - 56 == 0)
						{
							if (82 - 81 == 0)
							{
								goto IL_003d;
							}
							int num3 = b2 & 0x80;
							if (18 - 18 == 0)
							{
								if (-72 + 73 == 0)
								{
									goto IL_0284;
								}
								bool flag = num3 == 0;
								if (19 - 19 == 0)
								{
									if (92 - 91 != 0)
									{
										bool flag2 = !flag;
										if (9 - 8 != 0)
										{
											flag3 = flag2;
											if (21 + -20 == 0)
											{
												goto IL_003d;
											}
											bool flag4 = flag3;
											if (109 - 109 == 0)
											{
												if (flag4)
												{
													if (27 + -27 == 0)
													{
														if (51 - 50 != 0)
														{
															int num4 = _351776041;
															if (49 + -48 == 0)
															{
																goto IL_01f3;
															}
															byte b3 = _351776040[num4];
															if (-47 - -47 == 0)
															{
																if (true)
																{
																	int num5 = b3 & 0xC0;
																	if (-26 - -27 != 0)
																	{
																		if (52 - 52 == 0)
																		{
																			bool flag5 = num5 == 128;
																			if (true)
																			{
																				if (-70 - -71 != 0)
																				{
																					bool flag6 = !flag5;
																					if (45 - 44 == 0)
																					{
																						goto IL_02ec;
																					}
																					flag3 = flag6;
																					if (-89 + 90 == 0)
																					{
																						goto IL_0771;
																					}
																					bool flag7 = flag3;
																					if (-117 - -118 != 0)
																					{
																						if (flag7)
																						{
																							goto IL_0284;
																						}
																						if (-12 + 13 == 0 || 68 + -67 == 0)
																						{
																							goto IL_0173;
																						}
																						goto IL_067a;
																					}
																				}
																				goto IL_003d;
																			}
																			goto IL_02ec;
																		}
																	}
																	goto IL_0019;
																}
																goto IL_003d;
															}
															goto IL_0310;
														}
														goto IL_0284;
													}
												}
												else
												{
													if (-95 - -95 != 0)
													{
														goto IL_003d;
													}
													if (2 + -1 == 0)
													{
														goto IL_00b9;
													}
													if (-8 + 8 != 0)
													{
														goto IL_01cf;
													}
													if (true)
													{
														int num6 = _351776041;
														if (-89 - -89 != 0)
														{
															goto IL_01cf;
														}
														byte b4 = _351776040[num6];
														if (-90 - -91 == 0)
														{
															goto IL_0284;
														}
														num = b4;
														if (-116 - -116 != 0)
														{
															goto IL_003d;
														}
														if (-100 + 100 != 0)
														{
															goto IL_067a;
														}
														if (63 - 63 != 0)
														{
															goto IL_0019;
														}
														int num7 = _351776041;
														if (-70 - -70 == 0)
														{
															if (true)
															{
																int num8 = num7 + 1;
																if (true)
																{
																	_351776041 = num8;
																	if (87 - 86 != 0)
																	{
																		if (-21 + 22 == 0)
																		{
																			goto IL_0310;
																		}
																		goto IL_003d;
																	}
																	goto IL_02ec;
																}
																goto IL_067a;
															}
														}
													}
												}
												goto IL_0771;
											}
											goto IL_0019;
										}
									}
									goto IL_01cf;
								}
							}
						}
						goto IL_0310;
					}
				}
				goto IL_003d;
			}
			goto IL_0284;
		}
		goto IL_00b9;
		IL_0310:
		if (true)
		{
			goto IL_003d;
		}
		goto IL_00b9;
		IL_0284:
		if (68 - 68 == 0)
		{
			if (-24 + 25 == 0)
			{
				goto IL_00b9;
			}
			int num9 = _351776041;
			if (-126 + 126 != 0)
			{
				goto IL_0771;
			}
			byte b5 = _351776040[num9];
			if (39 - 39 != 0)
			{
				goto IL_01cf;
			}
			if (112 + -111 == 0)
			{
				goto IL_003d;
			}
			int num10 = b5 & 0xE0;
			if (true)
			{
				if (true)
				{
					bool flag8 = num10 == 192;
					if (103 + -102 == 0)
					{
						goto IL_0173;
					}
					if (-35 + 36 != 0)
					{
						bool flag9 = !flag8;
						if (101 + -101 != 0)
						{
							goto IL_0173;
						}
						flag3 = flag9;
						if (-45 - -45 == 0)
						{
							goto IL_01f3;
						}
					}
					goto IL_00b9;
				}
			}
		}
		goto IL_067a;
		IL_00b9:
		if (85 - 85 != 0)
		{
			goto IL_0019;
		}
		goto IL_02ec;
		IL_0019:
		int num12;
		while (50 - 49 != 0)
		{
			if (-94 - -95 != 0)
			{
				int num11 = _351776041;
				if (-32 + 32 == 0)
				{
					if (-103 + 104 == 0)
					{
						goto IL_0771;
					}
					num12 = num11 + 4;
					if (45 - 45 != 0)
					{
						continue;
					}
					goto IL_068b;
				}
				goto IL_02ec;
			}
			goto IL_01cf;
		}
		goto IL_067a;
		IL_01cf:
		while (-62 - -62 != 0)
		{
		}
		goto IL_003d;
		IL_0173:
		int num13;
		while (119 - 119 == 0)
		{
			if (-104 + 104 != 0)
			{
				goto IL_067a;
			}
			num13 = _351776041;
			if (-58 + 59 == 0)
			{
				continue;
			}
			goto IL_02a7;
		}
		goto IL_00b9;
		IL_02a7:
		if (28 - 27 != 0)
		{
			int num14 = num13 + 2;
			if (-81 + 81 == 0)
			{
				_351776041 = num14;
				if (21 + -20 == 0)
				{
					goto IL_00b9;
				}
				goto IL_01cf;
			}
		}
		goto IL_003d;
		IL_0771:
		int num15 = default;
		int result = num15;
		if (-19 + 19 != 0)
		{
			goto IL_00b9;
		}
		return result;
		IL_068b:
		_351776041 = num12;
		if (35 - 35 != 0)
		{
			goto IL_01cf;
		}
		goto IL_0310;
		IL_02ec:
		while (-85 - -85 == 0)
		{
			if (-112 + 113 == 0)
			{
				break;
			}
			int num16 = _351776041;
			if (-114 + 114 == 0)
			{
				byte b6 = _351776040[num16];
				if (27 - 27 == 0)
				{
					if (22 + -21 != 0)
					{
						int num17 = b6 & 0x1F;
						if (-48 + 48 == 0)
						{
							if (81 - 80 == 0)
							{
								goto IL_01cf;
							}
							int num18 = num17 << 24;
							if (-41 + 41 == 0)
							{
								if (52 - 51 == 0)
								{
									goto IL_0310;
								}
								if (-21 - -22 == 0)
								{
									goto IL_0771;
								}
								int num19 = _351776041;
								if (102 - 102 == 0)
								{
									if (-18 - -18 == 0)
									{
										int num20 = num19 + 1;
										if (126 + -126 == 0)
										{
											byte b7 = _351776040[num20];
											if (45 - 44 != 0)
											{
												if (66 - 66 != 0)
												{
													break;
												}
												int num21 = b7 << 16;
												if (-87 + 88 == 0)
												{
													break;
												}
												int num22 = num18 | num21;
												if (-112 - -113 == 0)
												{
													goto IL_00b9;
												}
												if (true)
												{
													if (true)
													{
														int num23 = _351776041;
														if (-71 - -71 == 0)
														{
															if (-63 + 63 != 0)
															{
																goto IL_0019;
															}
															int num24 = num23 + 2;
															if (-95 - -95 != 0)
															{
																continue;
															}
															byte b8 = _351776040[num24];
															if (-112 + 112 == 0)
															{
																if (86 - 86 == 0)
																{
																	int num25 = b8 << 8;
																	if (-29 - -30 == 0)
																	{
																		goto IL_003d;
																	}
																	int num26 = num22 | num25;
																	if (-32 - -33 == 0)
																	{
																		goto IL_0771;
																	}
																	if (-46 + 46 == 0)
																	{
																		if (5 + -5 == 0)
																		{
																			int num27 = _351776041;
																			if (105 + -105 != 0)
																			{
																				goto IL_0173;
																			}
																			if (true)
																			{
																				int num28 = num27 + 3;
																				if (-36 - -36 != 0)
																				{
																					goto IL_0310;
																				}
																				byte b9 = _351776040[num28];
																				if (-93 + 93 != 0)
																				{
																					goto IL_003d;
																				}
																				int num29 = num26 | b9;
																				if (true)
																				{
																					num = num29;
																					if (-113 - -113 == 0)
																					{
																						goto IL_0019;
																					}
																				}
																			}
																			goto IL_0771;
																		}
																	}
																}
															}
														}
													}
													goto IL_01cf;
												}
												goto IL_0310;
											}
										}
										goto IL_0284;
									}
								}
							}
							goto IL_067a;
						}
						goto IL_0173;
					}
				}
				goto IL_003d;
			}
			goto IL_01cf;
		}
		goto IL_01f3;
		IL_01f3:
		bool flag10 = flag3;
		if (-2 + 2 == 0)
		{
			if (flag10)
			{
				goto IL_003d;
			}
			if (true)
			{
				goto IL_00b9;
			}
			goto IL_067a;
		}
		goto IL_0173;
		IL_041d:
		int num30;
		byte b10 = _351776040[num30];
		int num32;
		if (82 + -82 == 0)
		{
			int num31 = num32 | b10;
			if (58 + -58 == 0)
			{
				num = num31;
				if (-96 + 97 == 0)
				{
					goto IL_003d;
				}
				goto IL_0173;
			}
			goto IL_0310;
		}
		goto IL_01f3;
		IL_003d:
		do
		{
			int num33 = num;
			if (-89 + 89 != 0)
			{
				break;
			}
			num15 = num33;
		}
		while (54 + -54 != 0);
		goto IL_0771;
		IL_067a:
		while (28 - 27 != 0)
		{
			if (-89 + 90 != 0)
			{
				int num34 = _351776041;
				if (43 + -43 != 0)
				{
					break;
				}
				byte b11 = _351776040[num34];
				if (42 + -42 == 0)
				{
					if (true)
					{
						int num35 = b11 & 0x3F;
						if (-104 + 105 == 0)
						{
							break;
						}
						if (89 - 89 != 0)
						{
							goto IL_003d;
						}
						num32 = num35 << 8;
						if (-16 + 16 == 0)
						{
							if (-116 - -116 == 0)
							{
								if (124 - 124 == 0)
								{
									int num36 = _351776041;
									if (-106 + 107 == 0)
									{
										goto IL_01f3;
									}
									if (23 - 22 != 0)
									{
										num30 = num36 + 1;
										if (28 + -28 != 0)
										{
											continue;
										}
										goto IL_041d;
									}
									break;
								}
							}
							goto IL_0284;
						}
					}
					goto IL_0771;
				}
				goto IL_0173;
			}
			goto IL_01f3;
		}
		goto IL_01cf;
	}

	private static int _52341592(byte[] _595623, ref int _595624)
	{
		int num2 = default;
		if (true)
		{
			if (true)
			{
				if (43 + -43 == 0)
				{
					int num = _52341591(_595623, ref _595624);
					if (68 - 68 == 0)
					{
						num2 = num;
						if (-124 - -124 == 0)
						{
							int num3 = num2;
							if (-54 + 54 != 0)
							{
								goto IL_0197;
							}
							if (true)
							{
								int num4 = num3 & 3;
								if (-102 + 103 != 0)
								{
									int num5 = num4;
									if (103 - 102 == 0)
									{
										goto IL_0197;
									}
									if (true)
									{
										switch (num5)
										{
										case 3:
											break;
										case 1:
											goto IL_00e2;
										case 0:
											goto IL_015d;
										case 2:
											goto IL_0197;
										default:
											goto IL_0234;
										}
										goto IL_003a;
									}
								}
							}
						}
					}
				}
				goto IL_00f7;
			}
		}
		goto IL_01b3;
		IL_0234:
		if (true)
		{
			goto IL_00f7;
		}
		goto IL_0197;
		IL_01b3:
		int num6 = default;
		int result = num6;
		if (-48 - -49 == 0)
		{
			goto IL_00e2;
		}
		return result;
		IL_015d:
		if (86 + -85 != 0)
		{
			int num7 = num2;
			if (-64 + 65 == 0)
			{
				goto IL_003a;
			}
			if (-108 - -108 == 0)
			{
				int num8 = num7 >> 2;
				if (true)
				{
					int num9 = 0x2000000 | num8;
					if (96 - 95 == 0)
					{
						goto IL_003a;
					}
					num2 = num9;
					if (123 - 123 == 0)
					{
					}
				}
				goto IL_00f7;
			}
			goto IL_01b3;
		}
		goto IL_0197;
		IL_003a:
		while (-89 + 89 == 0)
		{
			int num10 = num2;
			if (true)
			{
				if (-124 + 124 == 0)
				{
					int num11 = num10 >> 2;
					if (53 + -53 != 0)
					{
						continue;
					}
					int num12 = 0x72000000 | num11;
					if (-11 - -12 != 0)
					{
						num2 = num12;
						if (-19 + 20 == 0)
						{
							goto IL_01b3;
						}
					}
				}
				goto IL_00f7;
			}
			goto IL_01b3;
		}
		goto IL_0197;
		IL_00e2:
		int num13;
		while (-82 + 83 != 0)
		{
			num13 = num2;
			if (-112 + 113 == 0)
			{
				continue;
			}
			goto IL_00ad;
		}
		goto IL_00f7;
		IL_0197:
		while (-96 + 97 != 0)
		{
			int num14 = num2;
			if (-81 + 81 == 0)
			{
				if (true)
				{
					int num15 = num14 >> 2;
					if (50 - 49 == 0)
					{
						goto IL_003a;
					}
					int num16 = 0x1B000000 | num15;
					if (true)
					{
						num2 = num16;
						if (43 + -43 == 0)
						{
						}
						break;
					}
					continue;
				}
				goto IL_01b3;
			}
			goto IL_00e2;
		}
		goto IL_00f7;
		IL_00ad:
		if (95 - 95 == 0)
		{
			int num17 = num13 >> 2;
			if (81 - 80 == 0)
			{
				goto IL_01b3;
			}
			int num18 = 0x1000000 | num17;
			if (-18 - -18 != 0)
			{
				goto IL_0197;
			}
			num2 = num18;
			if (true)
			{
			}
		}
		goto IL_00f7;
		IL_00f7:
		int num19 = num2;
		if (21 - 21 == 0)
		{
			num6 = num19;
			if (15 - 14 == 0)
			{
				goto IL_0197;
			}
			goto IL_01b3;
		}
		goto IL_003a;
	}

	private static Type _52341593(DynamicILInfo _309353496, byte[] _309353497, ref int _309353498, Type[] _309353499, Type[] _309353500)
	{
		Module module = default;
		Type type = default;
		int num2 = default;
		int num3 = default;
		_341060253 obj3;
		if (69 + -69 == 0)
		{
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			if (-10 + 11 != 0)
			{
				Module[] modules = executingAssembly.GetModules();
				if (true)
				{
					if (-51 + 51 != 0)
					{
						goto IL_0154;
					}
					Module obj = modules[0];
					if (54 + -53 != 0)
					{
						module = obj;
						if (-75 + 75 != 0)
						{
							goto IL_0346;
						}
						if (89 + -88 == 0)
						{
							goto IL_06ef;
						}
						if (115 - 115 == 0)
						{
							int num = _309353498;
							if (-53 - -53 != 0)
							{
								goto IL_0534;
							}
							byte b2 = _309353497[num];
							if (-38 + 39 == 0)
							{
								goto IL_06d8;
							}
							_341060253 obj2 = (_341060253)b2;
							if (-88 + 88 == 0)
							{
								if (105 + -104 == 0)
								{
									goto IL_042c;
								}
								type = null;
								if (94 - 93 == 0)
								{
									goto IL_0e4c;
								}
								if (127 - 126 == 0)
								{
									goto IL_00dc;
								}
								num2 = 0;
								if (-90 + 91 != 0)
								{
									if (-61 - -62 == 0)
									{
										goto IL_0757;
									}
									num3 = 0;
									if (44 - 44 != 0)
									{
										goto IL_0061;
									}
									if (23 + -22 == 0)
									{
										goto IL_041a;
									}
									if (-108 - -108 != 0)
									{
										goto IL_0154;
									}
									int num4 = _309353498;
									if (3 - 2 == 0)
									{
										goto IL_0e4c;
									}
									if (108 + -107 == 0)
									{
										goto IL_0d46;
									}
									int num5 = num4 + 1;
									if (-119 + 120 != 0)
									{
										_309353498 = num5;
										if (2 - 2 != 0)
										{
											goto IL_0522;
										}
										if (-48 - -49 != 0)
										{
											obj3 = obj2;
											if (-72 + 73 == 0)
											{
												goto IL_0c42;
											}
											if (-106 - -106 == 0)
											{
												switch (obj3)
												{
												case _341060253._52341681:
													break;
												case _341060253._52341682:
													goto IL_021f;
												case _341060253._52341678:
													goto IL_0757;
												case _341060253._52341674:
													goto IL_08e9;
												case _341060253._52341668:
													goto IL_0a0f;
												case _341060253._52341669:
												case _341060253._52341670:
												case _341060253._52341676:
												case (_341060253)23:
												case (_341060253)26:
												case _341060253._52341679:
												case _341060253._52341683:
												case _341060253._52341684:
												case _341060253._52341685:
													goto IL_0c53;
												case _341060253._52341673:
													goto IL_0ce8;
												case _341060253._52341663:
													goto IL_0d0a;
												case _341060253._52341664:
													goto IL_0de1;
												case _341060253._52341677:
													goto IL_0e4c;
												case _341060253._52341661:
													goto IL_0e95;
												case _341060253._52341662:
													goto IL_0f36;
												case _341060253._52341680:
													goto IL_0f4b;
												case _341060253._52341667:
													if (55 + -55 == 0)
													{
														Type type2 = Type.GetType("System.Double");
														if (true)
														{
															type = type2;
															if (76 + -76 == 0)
															{
															}
														}
													}
													goto IL_0c53;
												case _341060253._52341660:
													goto IL_0f96;
												case _341060253._52341658:
													goto IL_1071;
												case _341060253._52341666:
													goto IL_10e0;
												case _341060253._52341665:
													goto IL_113a;
												case _341060253._52341675:
													goto IL_1175;
												case _341060253._52341654:
													goto IL_1196;
												case _341060253._52341655:
													goto IL_11b9;
												case _341060253._52341657:
													goto IL_1217;
												case _341060253._52341659:
													goto IL_1242;
												default:
													goto IL_1355;
												case _341060253._52341656:
													goto IL_1402;
												case _341060253._52341671:
												case _341060253._52341672:
													goto IL_14bd;
												}
												goto IL_018a;
											}
											goto IL_1175;
										}
									}
								}
							}
							goto IL_0c53;
						}
					}
					goto IL_0179;
				}
				goto IL_021f;
			}
			goto IL_00dc;
		}
		goto IL_047c;
		IL_02b2:
		bool flag;
		if (flag)
		{
			goto IL_0358;
		}
		if (-78 + 78 == 0)
		{
			goto IL_041a;
		}
		goto IL_0bb3;
		IL_14bd:
		if (-54 + 54 != 0)
		{
			goto IL_07b1;
		}
		if (108 + -108 != 0)
		{
			goto IL_0711;
		}
		int num6 = _52341592(_309353497, ref _309353498);
		if (46 + -46 == 0)
		{
			num2 = num6;
			if (-98 - -98 == 0)
			{
				Module module2 = module;
				if (100 - 99 == 0)
				{
					goto IL_021f;
				}
				int metadataToken = num2;
				if (83 + -83 == 0)
				{
					Type type3 = module2.ResolveType(metadataToken);
					if (111 - 111 == 0)
					{
						type = type3;
						if (true)
						{
						}
					}
				}
			}
			goto IL_0c53;
		}
		goto IL_0324;
		IL_02ec:
		Type[] array2 = default;
		Type[] array = array2;
		if (-123 - -124 == 0)
		{
			goto IL_0da0;
		}
		int num8 = default;
		int num7 = num8;
		if (-6 + 7 == 0)
		{
			goto IL_07b1;
		}
		if (-92 - -92 == 0)
		{
			if (71 + -70 != 0)
			{
				if (118 - 118 != 0)
				{
					goto IL_0312;
				}
				if (true)
				{
					if (22 + -21 != 0)
					{
						Type type4 = _52341593(_309353496, _309353497, ref _309353498, _309353499, _309353500);
						if (109 - 109 != 0)
						{
							goto IL_037c;
						}
						array[num7] = type4;
						if (-89 + 89 == 0)
						{
							goto IL_0d56;
						}
					}
					goto IL_0c53;
				}
				goto IL_0e4c;
			}
			goto IL_0346;
		}
		goto IL_0bb3;
		IL_0230:
		Type type5 = default;
		Type result = type5;
		if (-49 - -50 == 0)
		{
			goto IL_0c53;
		}
		return result;
		IL_153f:
		if (-114 + 115 != 0)
		{
			goto IL_0c53;
		}
		goto IL_02ec;
		IL_021f:
		if (55 + -54 == 0)
		{
			goto IL_07b1;
		}
		if (-118 - -118 == 0)
		{
			int num9 = _52341591(_309353497, ref _309353498);
			if (true)
			{
				num3 = num9;
				if (true)
				{
					goto IL_0346;
				}
			}
			goto IL_0c42;
		}
		goto IL_018a;
		IL_0324:
		if (21 + -21 == 0)
		{
			if (true)
			{
				int num10 = _52341592(_309353497, ref _309353498);
				if (43 + -43 == 0)
				{
					num2 = num10;
					if (-55 - -56 == 0)
					{
						goto IL_0c53;
					}
					goto IL_0d7c;
				}
			}
			goto IL_0da0;
		}
		goto IL_0c53;
		IL_06d8:
		int num11 = num8;
		if (-14 + 14 == 0)
		{
			if (-71 - -71 == 0)
			{
				int num12 = num11 + 1;
				if (-87 + 88 == 0)
				{
					goto IL_0d56;
				}
				num8 = num12;
				if (-89 - -89 == 0)
				{
					goto IL_07b1;
				}
				goto IL_089f;
			}
			goto IL_0d66;
		}
		goto IL_0324;
		IL_0711:
		bool flag3 = default;
		bool flag2 = flag3;
		if (15 - 14 != 0)
		{
			if (!flag2)
			{
				if (39 - 39 == 0)
				{
					goto IL_01b1;
				}
				goto IL_08b1;
			}
			goto IL_0c53;
		}
		goto IL_0757;
		IL_0ce8:
		if (-11 + 11 != 0)
		{
			goto IL_0da0;
		}
		if (true)
		{
			int num13 = _52341591(_309353497, ref _309353498);
			if (-18 + 19 == 0)
			{
				goto IL_07b1;
			}
			num3 = num13;
			if (16 - 15 == 0)
			{
				goto IL_018a;
			}
			if (true)
			{
				if (117 - 116 != 0)
				{
					bool flag4 = _309353499 == null;
					if (92 - 92 != 0)
					{
						goto IL_0da0;
					}
					flag3 = flag4;
					if (51 - 51 != 0)
					{
						goto IL_06ef;
					}
					bool flag5 = flag3;
					if (true && !flag5 && -69 + 69 == 0)
					{
						if (true)
						{
							int num14 = num3;
							if (71 - 71 != 0)
							{
								goto IL_0346;
							}
							Type obj4 = _309353499[num14];
							if (29 - 29 == 0)
							{
								type = obj4;
								if (34 + -34 == 0)
								{
								}
							}
						}
					}
				}
			}
		}
		goto IL_0c53;
		IL_1175:
		if (-60 - -60 != 0)
		{
			goto IL_019a;
		}
		goto IL_0d66;
		IL_0e4c:
		if (true)
		{
			Type type6 = Type.GetType("System.IntPtr");
			if (true)
			{
				type = type6;
				if (51 - 50 == 0)
				{
					goto IL_0324;
				}
			}
			goto IL_0c53;
		}
		goto IL_0d66;
		IL_0154:
		if (-63 + 63 == 0)
		{
			goto IL_06d8;
		}
		goto IL_0e4c;
		IL_0bb3:
		Type type7 = default;
		Array array3;
		while (true)
		{
			Type elementType = type7;
			if (-76 + 77 == 0)
			{
				break;
			}
			if (77 + -76 == 0)
			{
				goto IL_0c53;
			}
			array3 = Array.CreateInstance(elementType, 0);
			if (-87 + 88 == 0)
			{
				continue;
			}
			goto IL_0668;
		}
		goto IL_07b1;
		IL_01b1:
		if (101 + -101 == 0)
		{
			goto IL_0bb3;
		}
		goto IL_0d46;
		IL_0f4b:
		if (89 + -88 != 0)
		{
			Type type8 = Type.GetType("System.Object");
			if (52 - 51 != 0)
			{
				type = type8;
				if (26 + -26 != 0)
				{
					goto IL_0154;
				}
				goto IL_0c53;
			}
			goto IL_0c09;
		}
		goto IL_00dc;
		IL_0358:
		if (-(-1) == 0)
		{
			goto IL_07b1;
		}
		goto IL_089f;
		IL_0d7c:
		int num16 = default;
		if (-114 + 114 == 0)
		{
			if (6 + -6 != 0)
			{
				goto IL_0179;
			}
			int num15 = _52341591(_309353497, ref _309353498);
			if (9 - 8 == 0)
			{
				goto IL_0da0;
			}
			num16 = num15;
			if (100 + -100 == 0)
			{
				goto IL_0097;
			}
			goto IL_0fc0;
		}
		goto IL_06d8;
		IL_0757:
		if (-8 - -9 != 0)
		{
			Type type9 = Type.GetType("System.UIntPtr");
			if (89 - 89 == 0)
			{
				type = type9;
				if (true)
				{
					goto IL_0c53;
				}
				goto IL_0f4b;
			}
		}
		goto IL_0061;
		IL_0145:
		if (52 - 51 == 0)
		{
			goto IL_0d56;
		}
		int num18 = default;
		if (-84 + 85 != 0)
		{
			if (true)
			{
				int num17 = _52341591(_309353497, ref _309353498);
				if (-112 + 113 == 0)
				{
					goto IL_08b1;
				}
				num18 = num17;
				if (65 + -65 == 0)
				{
					goto IL_00dc;
				}
				goto IL_0346;
			}
			goto IL_0ca0;
		}
		goto IL_0757;
		IL_0ca0:
		int num19 = num8;
		if (-59 + 60 != 0)
		{
			if (true)
			{
				int num20 = num19 + 1;
				if (103 + -102 != 0)
				{
					num8 = num20;
					if (-33 + 33 == 0)
					{
						goto IL_0da0;
					}
				}
				goto IL_018a;
			}
			goto IL_0d56;
		}
		goto IL_0254;
		IL_011c:
		Type type10 = type7;
		if (-126 + 126 != 0)
		{
			goto IL_0324;
		}
		if (8 + -7 == 0)
		{
			goto IL_0ca0;
		}
		bool flag6 = (object)type10 == null;
		if (11 - 10 == 0)
		{
			goto IL_0c53;
		}
		flag3 = flag6;
		if (-117 - -117 == 0)
		{
			goto IL_0711;
		}
		goto IL_07b1;
		IL_0534:
		if (59 + -59 != 0)
		{
			goto IL_01b1;
		}
		goto IL_0c53;
		IL_042c:
		if (82 + -82 == 0)
		{
			goto IL_0324;
		}
		goto IL_047c;
		IL_08e9:
		if (117 + -117 != 0)
		{
			goto IL_07b1;
		}
		if (49 - 48 == 0)
		{
			goto IL_0324;
		}
		int num22 = default;
		int[] array5 = default;
		if (-125 + 126 != 0)
		{
			if (-14 - -15 != 0)
			{
				if (35 - 35 != 0)
				{
					goto IL_0bb3;
				}
				if (13 - 13 == 0)
				{
					Type type11 = _52341593(_309353496, _309353497, ref _309353498, _309353499, _309353500);
					if (-1 - -2 == 0)
					{
						goto IL_0c09;
					}
					type7 = type11;
					if (127 + -127 != 0)
					{
						goto IL_041a;
					}
					Type type12 = type7;
					if (82 + -82 == 0)
					{
						if (70 + -70 == 0)
						{
							bool flag7 = (object)type12 == null;
							if (-83 + 83 == 0)
							{
								flag3 = flag7;
								if (-114 + 114 == 0)
								{
									bool flag8 = flag3;
									if (-65 - -65 != 0)
									{
										goto IL_10bd;
									}
									if (!flag8)
									{
										if (99 - 99 != 0)
										{
											goto IL_02ec;
										}
										if (-95 - -95 != 0)
										{
											goto IL_0097;
										}
										if (true)
										{
											if (4 - 3 != 0)
											{
												int num21 = _52341591(_309353497, ref _309353498);
												if (-96 + 96 == 0)
												{
													num22 = num21;
													if (118 + -117 == 0)
													{
														goto IL_0757;
													}
													if (-71 + 72 == 0)
													{
														goto IL_0c42;
													}
													if (96 - 96 != 0)
													{
														goto IL_0312;
													}
													int num23 = _52341591(_309353497, ref _309353498);
													if (18 + -18 == 0)
													{
														int num24 = num23;
														if (99 + -99 == 0)
														{
															int num25 = num22;
															if (22 + -22 == 0)
															{
																int[] array4 = new int[num25];
																if (121 - 121 != 0)
																{
																	goto IL_0757;
																}
																array5 = array4;
																if (-3 - -3 != 0)
																{
																	goto IL_042c;
																}
																if (-35 + 36 == 0)
																{
																	goto IL_01b1;
																}
																num8 = 0;
																if (-7 + 7 == 0)
																{
																	while (true)
																	{
																		int num26 = num8;
																		if (5 - 5 != 0)
																		{
																			break;
																		}
																		if (-73 + 73 == 0)
																		{
																			bool flag9 = num26 < num24;
																			if (true)
																			{
																				flag3 = flag9;
																				if (true)
																				{
																					bool flag10 = flag3;
																					if (-47 - -47 == 0)
																					{
																						if (!flag10)
																						{
																							goto IL_0145;
																						}
																						if (93 - 93 != 0)
																						{
																							goto IL_02ec;
																						}
																						int[] array6 = array5;
																						if (-58 - -59 != 0)
																						{
																							int num27 = num8;
																							if (-12 + 12 != 0)
																							{
																								goto IL_0061;
																							}
																							if (-29 + 29 != 0)
																							{
																								goto IL_0e4c;
																							}
																							if (90 + -90 != 0)
																							{
																								goto IL_0757;
																							}
																							int num28 = _52341591(_309353497, ref _309353498);
																							if (-58 - -58 == 0)
																							{
																								array6[num27] = num28;
																								if (-12 - -13 != 0)
																								{
																									if (-115 + 115 != 0)
																									{
																										goto IL_04d9;
																									}
																									int num29 = num8;
																									if (123 - 123 == 0)
																									{
																										if (106 - 106 != 0)
																										{
																											goto IL_0324;
																										}
																										int num30 = num29 + 1;
																										if (true)
																										{
																											num8 = num30;
																											if (true)
																											{
																												continue;
																											}
																											goto IL_0097;
																										}
																										goto IL_06ef;
																									}
																									goto IL_0c53;
																								}
																								goto IL_089f;
																							}
																						}
																						goto IL_019a;
																					}
																					goto IL_0154;
																				}
																			}
																			goto IL_07b1;
																		}
																		goto IL_01b1;
																	}
																	goto IL_0d46;
																}
															}
															goto IL_0c09;
														}
														goto IL_0f4b;
													}
												}
												goto IL_041a;
											}
											goto IL_0346;
										}
									}
								}
							}
							goto IL_0c53;
						}
						goto IL_0534;
					}
					goto IL_0c42;
				}
				goto IL_0179;
			}
			goto IL_047c;
		}
		goto IL_0254;
		IL_0c53:
		Type type13 = type;
		if (114 - 114 == 0)
		{
			type5 = type13;
			if (85 - 85 != 0)
			{
				goto IL_0ca0;
			}
			goto IL_0230;
		}
		goto IL_0fc0;
		IL_1196:
		if (-38 - -39 == 0)
		{
			goto IL_011c;
		}
		type = null;
		if (true)
		{
			goto IL_0c53;
		}
		goto IL_10bd;
		IL_10bd:
		if (37 - 36 != 0)
		{
			if (-36 - -36 != 0)
			{
				goto IL_0c53;
			}
			if (-79 - -79 == 0)
			{
				if (-60 - -61 == 0)
				{
					goto IL_018a;
				}
				if (-48 - -48 == 0)
				{
					Type type14 = _52341593(_309353496, _309353497, ref _309353498, _309353499, _309353500);
					if (-24 + 25 == 0)
					{
						goto IL_0179;
					}
					type7 = type14;
					if (true)
					{
						goto IL_011c;
					}
					goto IL_0324;
				}
				goto IL_0ca0;
			}
			goto IL_00dc;
		}
		goto IL_0522;
		IL_11b9:
		if (61 - 61 != 0)
		{
			goto IL_1175;
		}
		Type type15 = Type.GetType("System.Void");
		if (60 - 59 == 0)
		{
			goto IL_07b1;
		}
		type = type15;
		if (104 + -104 != 0)
		{
			goto IL_0bb3;
		}
		goto IL_0c53;
		IL_0c42:
		if (true)
		{
			num8 = 0;
			if (92 + -91 != 0)
			{
				goto IL_0da0;
			}
			goto IL_047c;
		}
		goto IL_10bd;
		IL_0d66:
		if (78 + -78 != 0)
		{
			goto IL_0d7c;
		}
		if (0 + 1 == 0)
		{
			goto IL_0061;
		}
		int num31 = _52341591(_309353497, ref _309353498);
		_341060253 obj5 = default;
		if (true)
		{
			obj5 = (_341060253)num31;
			if (true)
			{
				goto IL_0254;
			}
			goto IL_0358;
		}
		goto IL_089f;
		IL_1402:
		if (-37 + 37 == 0)
		{
			Type type16 = Type.GetType("System.Boolean");
			if (28 - 28 == 0)
			{
				type = type16;
				if (2 - 2 == 0)
				{
				}
			}
			goto IL_0c53;
		}
		goto IL_019a;
		IL_047c:
		Array array8 = default;
		Array array7 = array8;
		if (-104 + 105 == 0)
		{
			goto IL_0c53;
		}
		Type type17 = array7.GetType();
		if (99 + -98 != 0)
		{
			type = type17;
			if (true)
			{
				goto IL_0534;
			}
			goto IL_10bd;
		}
		goto IL_042c;
		IL_00dc:
		int num32 = num22;
		if (-48 + 48 != 0)
		{
			goto IL_0da0;
		}
		int[] array9 = new int[num32];
		if (112 - 112 != 0)
		{
			goto IL_07b1;
		}
		int[] array10 = array9;
		if (-(-1) != 0)
		{
			goto IL_08b1;
		}
		goto IL_0c42;
		IL_1217:
		if (76 + -75 == 0)
		{
			goto IL_0d46;
		}
		Type type18 = Type.GetType("System.Char");
		if (true)
		{
			type = type18;
			if (113 - 112 == 0)
			{
				goto IL_0312;
			}
		}
		goto IL_0c53;
		IL_08b1:
		if (-87 + 87 == 0)
		{
			num8 = 0;
			if (56 + -56 == 0)
			{
				goto IL_07b1;
			}
			goto IL_0d66;
		}
		goto IL_0c42;
		IL_0097:
		int num33 = num16;
		if (-103 + 104 == 0)
		{
			goto IL_07b1;
		}
		Type[] array11 = new Type[num33];
		if (38 - 38 == 0)
		{
			array2 = array11;
			if (true)
			{
				goto IL_0c42;
			}
			goto IL_0fc0;
		}
		goto IL_0c53;
		IL_1071:
		if (-21 + 21 == 0)
		{
			Type type19 = Type.GetType("System.SByte");
			if (62 - 61 == 0)
			{
				goto IL_0da0;
			}
			type = type19;
			if (98 - 98 != 0)
			{
				goto IL_089f;
			}
			goto IL_0c53;
		}
		goto IL_0254;
		IL_04d9:
		while (true)
		{
			bool flag11 = flag3;
			if (-89 - -90 == 0)
			{
				break;
			}
			if (flag11)
			{
				goto IL_0c53;
			}
			if (-87 + 87 != 0)
			{
				continue;
			}
			goto IL_0522;
		}
		goto IL_0346;
		IL_0d56:
		if (64 + -64 == 0)
		{
			goto IL_0ca0;
		}
		goto IL_0da0;
		IL_1242:
		if (31 - 31 == 0)
		{
			Type type20 = Type.GetType("System.Byte");
			if (-70 - -70 != 0)
			{
				goto IL_06d8;
			}
			type = type20;
			if (21 - 20 != 0)
			{
				goto IL_0c53;
			}
			goto IL_08b1;
		}
		goto IL_0346;
		IL_027d:
		int num34;
		flag3 = (byte)num34 != 0;
		if (true)
		{
			goto IL_0312;
		}
		goto IL_0757;
		IL_0fc0:
		if (115 - 115 == 0)
		{
			goto IL_0c53;
		}
		goto IL_08b1;
		IL_0f96:
		if (-85 + 85 != 0)
		{
			goto IL_0179;
		}
		Type type21 = Type.GetType("System.Int16");
		if (72 + -72 == 0)
		{
			type = type21;
			if (68 + -68 != 0)
			{
				goto IL_0534;
			}
		}
		goto IL_0c53;
		IL_0522:
		if (-26 + 26 != 0)
		{
			goto IL_042c;
		}
		int num35 = num3;
		if (-94 + 94 != 0)
		{
			goto IL_0534;
		}
		Type obj6 = _309353500[num35];
		if (true)
		{
			type = obj6;
			if (-67 + 68 == 0)
			{
				goto IL_0312;
			}
			goto IL_0c53;
		}
		goto IL_0e4c;
		IL_037c:
		if (-48 + 48 == 0)
		{
			goto IL_02ec;
		}
		goto IL_0c53;
		IL_0e95:
		if (true)
		{
			Type type22 = Type.GetType("System.UInt16");
			if (49 - 49 != 0)
			{
				goto IL_0097;
			}
			type = type22;
			if (-43 - -43 != 0)
			{
				goto IL_011c;
			}
		}
		goto IL_0c53;
		IL_0d46:
		if (-17 - -17 == 0)
		{
			goto IL_0c53;
		}
		goto IL_07b1;
		IL_0179:
		Module module3 = module;
		if (119 - 119 != 0)
		{
			goto IL_0711;
		}
		int metadataToken2 = num2;
		if (95 + -95 != 0)
		{
			goto IL_0c09;
		}
		Type type23 = module3.ResolveType(metadataToken2);
		Type type24 = default;
		if (95 + -94 != 0)
		{
			type24 = type23;
			if (-76 - -76 == 0)
			{
				goto IL_019a;
			}
			goto IL_0d66;
		}
		goto IL_02ec;
		IL_0f36:
		if (-81 - -81 == 0)
		{
			Type type25 = Type.GetType("System.Int32");
			if (32 - 32 != 0)
			{
				goto IL_0711;
			}
			type = type25;
			if (-1 + 2 != 0)
			{
				goto IL_0c53;
			}
			goto IL_02ec;
		}
		goto IL_0ca0;
		IL_089f:
		int[] array12 = array10;
		if (-71 + 72 != 0)
		{
			int num36 = num8;
			if (81 - 80 == 0)
			{
				goto IL_047c;
			}
			if (6 + -5 != 0)
			{
				if (-85 + 86 == 0)
				{
					goto IL_0522;
				}
				int num37 = _52341591(_309353497, ref _309353498);
				if (true)
				{
					array12[num36] = num37;
					if (102 - 102 == 0)
					{
						goto IL_0154;
					}
					goto IL_0c53;
				}
				goto IL_0da0;
			}
			goto IL_018a;
		}
		goto IL_037c;
		IL_041a:
		Type elementType2 = type7;
		if (true)
		{
			int[] lengths = array5;
			if (-75 - -76 == 0)
			{
				goto IL_037c;
			}
			int[] lowerBounds = array10;
			if (true)
			{
				Array array13 = Array.CreateInstance(elementType2, lengths, lowerBounds);
				if (5 + -5 != 0)
				{
					goto IL_0097;
				}
				array8 = array13;
				if (40 + -39 == 0)
				{
					goto IL_0312;
				}
				goto IL_047c;
			}
		}
		goto IL_0c53;
		IL_0d0a:
		if (94 + -93 == 0)
		{
			goto IL_0230;
		}
		Type type26 = Type.GetType("System.UInt32");
		if (-34 - -34 != 0)
		{
			goto IL_021f;
		}
		type = type26;
		if (106 - 106 == 0)
		{
			goto IL_0c53;
		}
		goto IL_019a;
		IL_0c09:
		bool flag12 = flag3;
		if (31 - 31 == 0)
		{
			if (flag12)
			{
				goto IL_037c;
			}
			if (-104 + 104 == 0)
			{
				goto IL_0179;
			}
			goto IL_0da0;
		}
		goto IL_06ef;
		IL_019a:
		Type type27 = type24;
		if (-65 + 65 != 0)
		{
			goto IL_0da0;
		}
		Type[] typeArguments = array2;
		if (28 - 27 != 0)
		{
			Type type28 = type27.MakeGenericType(typeArguments);
			if (-70 - -70 != 0)
			{
				goto IL_0d66;
			}
			type = type28;
			if (22 + -21 == 0)
			{
				goto IL_047c;
			}
			goto IL_0d46;
		}
		goto IL_0324;
		IL_0de1:
		if (-23 - -23 != 0)
		{
			goto IL_0179;
		}
		Type type29 = Type.GetType("System.Int64");
		if (87 + -86 == 0)
		{
			goto IL_0534;
		}
		type = type29;
		if (-23 - -24 != 0)
		{
			goto IL_0c53;
		}
		goto IL_0154;
		IL_018a:
		if (true)
		{
			goto IL_10bd;
		}
		goto IL_1175;
		IL_0254:
		_341060253 obj7 = obj5;
		if (-2 + 2 == 0)
		{
			if (-116 - -116 != 0)
			{
				goto IL_0d56;
			}
			if (obj7 == _341060253._52341672)
			{
				goto IL_06ef;
			}
			if (-13 + 13 == 0)
			{
				_341060253 obj8 = obj5;
				if (-124 - -125 == 0)
				{
					goto IL_037c;
				}
				if (-31 - -31 == 0)
				{
					bool flag13 = obj8 == _341060253._52341671;
					if (true)
					{
						if (8 - 8 == 0)
						{
							num34 = ((!flag13) ? 1 : 0);
							if (89 - 89 != 0)
							{
								goto IL_0154;
							}
							goto IL_027d;
						}
					}
					goto IL_0c53;
				}
				goto IL_06d8;
			}
		}
		goto IL_018a;
		IL_113a:
		if (-9 - -10 != 0)
		{
			Type type30 = Type.GetType("System.UInt64");
			if (74 - 74 == 0)
			{
				type = type30;
				if (-53 + 53 != 0)
				{
					goto IL_0154;
				}
			}
			goto IL_0c53;
		}
		goto IL_0358;
		IL_0346:
		if (62 - 61 == 0)
		{
			goto IL_0358;
		}
		if (-105 + 105 != 0)
		{
			goto IL_0711;
		}
		bool flag14 = _309353500 == null;
		if (18 - 18 != 0)
		{
			goto IL_041a;
		}
		flag3 = flag14;
		if (10 - 9 == 0)
		{
			goto IL_0254;
		}
		goto IL_04d9;
		IL_06ef:
		num34 = 0;
		if (true)
		{
			goto IL_027d;
		}
		goto IL_0c53;
		IL_10e0:
		if (39 - 39 == 0)
		{
			Type type31 = Type.GetType("System.Single");
			if (46 - 45 == 0)
			{
				goto IL_07b1;
			}
			type = type31;
			if (-90 - -90 == 0)
			{
				goto IL_0c53;
			}
			goto IL_041a;
		}
		goto IL_0d56;
		IL_0da0:
		int num38 = num8;
		if (117 - 117 == 0)
		{
			int num39 = num16;
			if (88 + -88 == 0)
			{
				bool flag15 = num38 < num39;
				if (-21 + 22 != 0)
				{
					flag3 = flag15;
					if (121 + -121 == 0)
					{
						goto IL_0c09;
					}
					goto IL_0fc0;
				}
			}
			goto IL_011c;
		}
		goto IL_042c;
		IL_07b1:
		while (true)
		{
			int num40 = num8;
			if (24 + -23 == 0)
			{
				break;
			}
			int num41 = num18;
			if (-18 - -18 != 0)
			{
				goto IL_01b1;
			}
			bool flag16 = num40 < num41;
			if (-61 + 62 != 0)
			{
				flag3 = flag16;
				if (-30 + 30 != 0)
				{
					goto IL_0c53;
				}
				flag = flag3;
				if (106 + -105 == 0)
				{
					continue;
				}
				goto IL_02b2;
			}
			goto IL_0346;
		}
		goto IL_0ca0;
		IL_0061:
		Array array14 = array8;
		if (15 - 14 == 0)
		{
			goto IL_06ef;
		}
		Type type32 = array14.GetType();
		if (-93 + 94 == 0)
		{
			goto IL_0711;
		}
		type = type32;
		if (-12 + 13 == 0)
		{
			goto IL_0179;
		}
		goto IL_0fc0;
		IL_0668:
		array8 = array3;
		if (124 - 124 == 0)
		{
			goto IL_0061;
		}
		goto IL_0d56;
		IL_0312:
		bool flag17 = flag3;
		if (127 + -126 == 0)
		{
			goto IL_0c09;
		}
		if (flag17)
		{
			goto IL_0c53;
		}
		if (110 + -110 != 0)
		{
			goto IL_019a;
		}
		goto IL_042c;
		IL_0a0f:
		if (29 + -28 == 0)
		{
			goto IL_0254;
		}
		Type type33 = Type.GetType("System.String");
		if (73 - 73 != 0)
		{
			goto IL_047c;
		}
		type = type33;
		if (-27 - -28 != 0)
		{
			goto IL_0c53;
		}
		goto IL_0757;
		IL_1355:
		if (-97 + 97 != 0)
		{
			goto IL_08b1;
		}
		if (true)
		{
			if (true)
			{
				_341060253 num42 = obj3 - 65;
				if (-110 + 110 == 0)
				{
					switch (num42)
					{
					case _341060253._52341654:
					case _341060253._52341655:
					case _341060253._52341656:
					case _341060253._52341657:
					case _341060253._52341658:
					case _341060253._52341659:
					case _341060253._52341660:
						break;
					default:
						goto IL_153f;
					}
				}
			}
			goto IL_0c53;
		}
		goto IL_1175;
	}

	private static bool _52341594(DynamicILInfo _69793290, byte[] _69793291, ref SignatureHelper _69793292, Type[] _69793293, Type[] _69793294)
	{
		int _341060349 = default;
		bool flag3 = default;
		int num3 = default;
		int num4 = default;
		if (-40 + 41 != 0)
		{
			if (87 - 87 != 0)
			{
				goto IL_0049;
			}
			_341060349 = 0;
			if (-13 - -13 == 0)
			{
				if (-30 + 31 == 0)
				{
					goto IL_0393;
				}
				if (119 + -119 == 0)
				{
					int num = _52341591(_69793291, ref _341060349);
					if (-43 + 43 != 0)
					{
						goto IL_0181;
					}
					_341060257 obj = (_341060257)num;
					if (10 + -10 != 0)
					{
						goto IL_0005;
					}
					if (39 - 38 == 0)
					{
						goto IL_0393;
					}
					if (18 - 18 == 0)
					{
						bool flag = obj == _341060257._52341717;
						if (0 + 0 == 0)
						{
							if (-101 - -101 != 0)
							{
								goto IL_0049;
							}
							bool flag2 = !flag;
							if (-97 + 98 == 0)
							{
								goto IL_0005;
							}
							flag3 = flag2;
							if (89 + -89 != 0)
							{
								goto IL_005a;
							}
							bool flag4 = flag3;
							if (119 + -119 == 0 && !flag4)
							{
								if (73 - 72 == 0)
								{
									goto IL_014c;
								}
								if (-78 - -78 != 0)
								{
									goto IL_01d6;
								}
								if (-114 - -115 == 0)
								{
									goto IL_005a;
								}
								if (55 + -54 == 0)
								{
									goto IL_0181;
								}
								int num2 = _52341591(_69793291, ref _341060349);
								if (-113 + 113 == 0)
								{
									num3 = num2;
									if (-49 - -50 != 0)
									{
										if (65 + -65 != 0)
										{
											goto IL_01d6;
										}
										num4 = 0;
										if (69 - 69 == 0)
										{
											goto IL_01c5;
										}
										goto IL_0274;
									}
								}
							}
						}
						goto IL_00a5;
					}
				}
			}
			goto IL_01d6;
		}
		goto IL_005a;
		IL_01c5:
		bool flag5;
		while (true)
		{
			int num5 = num4;
			if (-62 - -62 == 0)
			{
				int num6 = num3;
				if (99 + -99 == 0)
				{
					flag5 = num5 < num6;
					if (-87 + 88 == 0)
					{
						continue;
					}
					goto IL_0230;
				}
				goto IL_005a;
			}
			break;
		}
		goto IL_014c;
		IL_014c:
		bool flag6 = default;
		while (8 + -8 == 0)
		{
			flag6 = false;
			if (-96 + 97 != 0)
			{
				goto IL_01d6;
			}
		}
		goto IL_0181;
		IL_0005:
		if (-18 - -18 != 0)
		{
			goto IL_0015;
		}
		goto IL_0181;
		IL_0181:
		if (-81 + 81 != 0)
		{
			goto IL_005a;
		}
		goto IL_0274;
		IL_0274:
		int num7 = num4;
		if (68 - 68 == 0)
		{
			if (102 - 102 == 0)
			{
				int num8 = num7 + 1;
				if (-48 + 48 != 0)
				{
					goto IL_0049;
				}
				num4 = num8;
				if (17 - 16 == 0)
				{
					goto IL_0181;
				}
				goto IL_01c5;
			}
		}
		goto IL_0005;
		IL_0393:
		bool flag7 = flag3;
		Type type2 = default;
		if (74 - 74 == 0)
		{
			if (flag7)
			{
				if (-89 + 90 == 0)
				{
					goto IL_014c;
				}
				if (111 + -111 == 0)
				{
					if (-87 + 87 == 0)
					{
						if (119 - 119 == 0)
						{
							if (122 - 122 == 0)
							{
								if (-103 + 104 == 0)
								{
									goto IL_0015;
								}
								Type type = _52341593(_69793290, _69793291, ref _341060349, _69793293, _69793294);
								if (21 - 20 != 0)
								{
									type2 = type;
									if (-89 + 89 != 0)
									{
										goto IL_01d6;
									}
									Type type3 = type2;
									if (-13 + 13 != 0)
									{
										goto IL_005a;
									}
									if (89 - 89 == 0)
									{
										bool flag8 = (object)type3 == null;
										if (-102 + 102 == 0)
										{
											if (19 + -19 != 0)
											{
												goto IL_00a5;
											}
											bool flag9 = !flag8;
											if (true)
											{
												flag3 = flag9;
												if (39 - 39 != 0)
												{
													goto IL_0015;
												}
												goto IL_005a;
											}
										}
										goto IL_014c;
									}
								}
								goto IL_00a5;
							}
							goto IL_005a;
						}
					}
					goto IL_01d6;
				}
			}
			else if (101 + -101 != 0)
			{
				goto IL_0274;
			}
			goto IL_0015;
		}
		goto IL_0274;
		IL_0230:
		flag3 = flag5;
		if (-79 + 80 == 0)
		{
			goto IL_0005;
		}
		goto IL_0393;
		IL_00a5:
		if (-32 - -33 == 0)
		{
			goto IL_005a;
		}
		flag6 = true;
		if (true)
		{
			goto IL_01d6;
		}
		goto IL_0393;
		IL_0049:
		if (-112 + 113 == 0)
		{
			goto IL_0005;
		}
		SignatureHelper obj2 = _69793292;
		if (-2 + 2 == 0)
		{
			Type clsArgument = type2;
			if (81 - 80 == 0)
			{
				goto IL_005a;
			}
			obj2.AddArgument(clsArgument);
			if (85 - 85 == 0)
			{
				goto IL_0005;
			}
		}
		goto IL_01d6;
		IL_01d6:
		bool result;
		do
		{
			result = flag6;
		}
		while (30 + -29 == 0);
		return result;
		IL_005a:
		bool flag10 = flag3;
		if (15 - 14 == 0 || (!flag10 && 82 - 81 != 0))
		{
			goto IL_014c;
		}
		goto IL_0049;
		IL_0015:
		if (true)
		{
			goto IL_00a5;
		}
		goto IL_01c5;
	}

	public static DynamicMethod _52341595(object _160452270, MethodBase _160452271, bool _160452272)
	{
		DynamicMethod dynamicMethod = null;
		try
		{
			while (15 - 14 != 0)
			{
				if (-89 + 89 != 0)
				{
					break;
				}
				bool flag = _160452272;
				if (81 - 80 == 0)
				{
					break;
				}
				DynamicMethod dynamicMethod2 = _52341596(_160452270, _160452271, flag);
				if (50 - 49 == 0)
				{
					continue;
				}
				dynamicMethod = dynamicMethod2;
				if (true)
				{
				}
				break;
			}
			while (-18 - -18 != 0)
			{
			}
		}
		catch (_341060316 obj)
		{
			throw obj;
		}
		catch (_341060319 obj2)
		{
			if (true)
			{
				if (-114 - -115 != 0)
				{
					int num = obj2._52342134();
					if (-74 - -74 != 0)
					{
						goto IL_00aa;
					}
					int num2 = num;
					if (true)
					{
						if (-55 + 55 == 0)
						{
							if (105 + -105 == 0 && (num2 == 1 || -60 + 60 != 0))
							{
								goto IL_00aa;
							}
						}
					}
				}
			}
			goto IL_0098;
			IL_00aa:
			while (42 + -42 == 0)
			{
				dynamicMethod = null;
				if (-51 - -51 == 0)
				{
					break;
				}
			}
			goto IL_0098;
			IL_0098:
			if (-92 + 92 != 0)
			{
				goto IL_00aa;
			}
		}
		catch
		{
			throw;
		}
		DynamicMethod dynamicMethod3 = dynamicMethod;
		DynamicMethod dynamicMethod4 = default;
		if (-78 - -78 == 0)
		{
			dynamicMethod4 = dynamicMethod3;
			if (true)
			{
			}
		}
		DynamicMethod result;
		do
		{
			result = dynamicMethod4;
		}
		while (-70 - -70 != 0);
		return result;
	}

	public static DynamicMethod _52341596(object _168978960, MethodBase _168978961, bool _168978962)
	{
		if (102 - 102 != 0)
		{
			goto IL_0017;
		}
		goto IL_0062;
		IL_0017:
		DynamicILInfo dynamicILInfo = default;
		byte[] array = default;
		byte[] array2 = default;
		_341060266._341060269 obj3 = default;
		bool flag2 = default;
		_341060251 obj10 = default;
		Dictionary<int, int> dictionary2 = default;
		int num4 = default;
		_341060259 obj12 = default;
		string text = default;
		DynamicMethod dynamicMethod2 = default;
		int num8 = default;
		bool flag10 = default;
		Type[] array6 = default;
		Type type2 = default;
		int num18 = default;
		int num22 = default;
		int num25 = default;
		Type type3 = default;
		MethodBase methodBase2 = default;
		Type[] array9 = default;
		int[] array11 = default;
		int num36 = default;
		Type[] array14 = default;
		SignatureHelper _341060349 = default;
		ParameterInfo[] array16 = default;
		int num43 = default;
		Type type5 = default;
		int num51 = default;
		int num56 = default;
		Type[] array26 = default;
		int num152 = default;
		DynamicMethod dynamicMethod10 = default;
		while (true)
		{
			object obj = _52341618;
			if (50 - 49 == 0)
			{
				break;
			}
			if (-112 + 113 == 0)
			{
				continue;
			}
			object obj2 = obj;
			if (-18 - -18 != 0)
			{
				break;
			}
			Monitor.Enter(obj);
			if (-89 + 89 != 0)
			{
				continue;
			}
			try
			{
				int num;
				if (60 - 59 != 0)
				{
					dynamicILInfo = null;
					if (-44 + 44 == 0)
					{
						if (115 + -115 == 0)
						{
							array = null;
							if (36 + -35 == 0)
							{
								goto IL_07f0;
							}
							if (70 - 69 == 0)
							{
								goto IL_1727;
							}
							array2 = null;
							if (-38 - -38 != 0)
							{
								goto IL_1eaa;
							}
							if (44 - 44 != 0)
							{
								goto IL_49f1;
							}
							obj3 = _341060266._341060269._52341908;
							if (-8 + 9 == 0)
							{
								goto IL_584f;
							}
							bool flag = _52341611;
							if (61 + -60 == 0)
							{
								goto IL_17ec;
							}
							flag2 = flag;
							if (59 - 59 != 0)
							{
								goto IL_0bde;
							}
							bool flag3 = flag2;
							if (73 - 72 == 0)
							{
								goto IL_30fc;
							}
							if (flag3)
							{
								goto IL_56c7;
							}
							if (81 - 81 != 0)
							{
								goto IL_0826;
							}
							if (3 - 2 == 0)
							{
								goto IL_0dbb;
							}
							_341060266._341060269 obj4 = _52341590();
							if (-6 - -6 != 0)
							{
								goto IL_5394;
							}
							obj3 = obj4;
							if (-90 - -90 != 0)
							{
								goto IL_2da9;
							}
							_341060266._341060269 obj5 = obj3;
							if (-52 - -52 != 0)
							{
								goto IL_0ddd;
							}
							if (-15 - -16 == 0)
							{
								goto IL_1e08;
							}
							bool flag4 = obj5 == _341060266._341060269._52341908;
							if (-45 - -46 == 0)
							{
								goto IL_15eb;
							}
							flag2 = flag4;
							if (30 - 30 != 0)
							{
								goto IL_3e68;
							}
							bool flag5 = flag2;
							if (4 - 4 == 0)
							{
								if (!flag5)
								{
									if (66 + -65 == 0)
									{
										goto IL_0e38;
									}
									if (-104 - -104 == 0)
									{
										_341060266._341060269 obj6 = obj3;
										if (78 + -77 != 0)
										{
											if (92 + -92 != 0)
											{
												goto IL_4a74;
											}
											if (obj6 != _341060266._341060269._52341911)
											{
												if (18 + -17 == 0)
												{
													goto IL_341b;
												}
												_341060266._341060269 obj7 = obj3;
												if (69 + -68 == 0)
												{
													goto IL_0af7;
												}
												if (-1 + 1 != 0)
												{
													goto IL_13d0;
												}
												if (obj7 != _341060266._341060269._52341909)
												{
													if (-120 - -120 != 0)
													{
														goto IL_3865;
													}
													_341060266._341060269 obj8 = obj3;
													if (84 + -84 == 0)
													{
														if (35 + -34 == 0)
														{
															goto IL_06c0;
														}
														num = ((obj8 == _341060266._341060269._52341910) ? 1 : 0);
														if (-85 - -85 != 0)
														{
															goto IL_066a;
														}
														goto IL_5976;
													}
													goto IL_4d2b;
												}
											}
											num = 1;
											if (-77 - -77 != 0)
											{
												goto IL_18c1;
											}
											goto IL_5976;
										}
										goto IL_04d7;
									}
									goto IL_3f07;
								}
								goto IL_5c29;
							}
						}
						goto IL_1a35;
					}
					goto IL_4311;
				}
				goto IL_0347;
				IL_18c1:
				int num2 = 0;
				if (77 + -77 != 0)
				{
					goto IL_0dbb;
				}
				goto IL_3b02;
				IL_0307:
				if (-71 - -72 == 0)
				{
					goto IL_0bde;
				}
				goto IL_00d6;
				IL_0eb5:
				if (14 - 13 == 0)
				{
					goto IL_0433;
				}
				goto IL_0a8e;
				IL_0433:
				DynamicILInfo dynamicILInfo2 = dynamicILInfo;
				if (-95 - -95 != 0)
				{
					goto IL_05fd;
				}
				_341060251 obj9 = obj10;
				if (-7 + 7 != 0)
				{
					goto IL_1b9f;
				}
				byte[] localSignature = obj9._52341624;
				if (66 - 66 == 0)
				{
					dynamicILInfo2.SetLocalSignature(localSignature);
					if (94 - 94 != 0)
					{
						goto IL_07f0;
					}
					goto IL_1093;
				}
				goto IL_0a8e;
				IL_383f:
				int num3;
				flag2 = (byte)num3 != 0;
				if (-58 + 59 == 0)
				{
					goto IL_2ec4;
				}
				goto IL_4311;
				IL_0cbf:
				if (-79 - -79 != 0)
				{
					goto IL_05d9;
				}
				goto IL_407c;
				IL_08f8:
				if (18 - 18 != 0)
				{
					goto IL_0dcd;
				}
				goto IL_1d9f;
				IL_05fd:
				Dictionary<int, int> dictionary = dictionary2;
				if (87 - 86 == 0)
				{
					goto IL_14a6;
				}
				int key = num4;
				if (17 + -16 == 0)
				{
					goto IL_0ddd;
				}
				bool flag6 = dictionary.ContainsKey(key);
				if (-117 + 118 != 0)
				{
					if (110 + -110 == 0)
					{
						bool flag7 = !flag6;
						if (123 + -122 == 0)
						{
							goto IL_4b37;
						}
						flag2 = flag7;
						if (51 + -50 == 0)
						{
							goto IL_060f;
						}
						goto IL_5394;
					}
					goto IL_55f7;
				}
				goto IL_4806;
				IL_45e1:
				_341060259 obj11 = obj12;
				if (57 + -57 == 0)
				{
					int num5 = obj11._52341742;
					if (32 + -32 != 0)
					{
						goto IL_4ac4;
					}
					if (-77 - -77 == 0)
					{
						int num6 = num5 & 0x400;
						if (-61 - -62 == 0)
						{
							goto IL_0717;
						}
						if (-78 + 78 == 0)
						{
							bool flag8 = num6 == 1024;
							if (34 - 33 != 0)
							{
								if (true)
								{
									num2 = ((!flag8) ? 1 : 0);
									if (39 - 38 == 0)
									{
										goto IL_3c16;
									}
									goto IL_3b02;
								}
								goto IL_584f;
							}
							goto IL_2da9;
						}
						goto IL_39e0;
					}
					goto IL_407c;
				}
				goto IL_3cb5;
				IL_1eaa:
				if (-20 + 21 == 0)
				{
					goto IL_0e4a;
				}
				goto IL_175d;
				IL_0717:
				if (true)
				{
					goto IL_018f;
				}
				goto IL_1eaa;
				IL_3cb5:
				while (-109 - -110 == 0)
				{
				}
				goto IL_0ae6;
				IL_0af7:
				Dictionary<string, DynamicMethod> dictionary3 = _52341613;
				if (-95 - -96 == 0)
				{
					goto IL_15b1;
				}
				string key2 = text;
				if (25 - 24 == 0)
				{
					goto IL_4fbe;
				}
				DynamicMethod dynamicMethod = dictionary3[key2];
				if (-9 - -9 == 0)
				{
					dynamicMethod2 = dynamicMethod;
					if (9 - 9 != 0)
					{
						goto IL_2e44;
					}
					goto IL_3c05;
				}
				goto IL_0b95;
				IL_14a6:
				DynamicILInfo dynamicILInfo3 = dynamicILInfo;
				if (74 + -73 == 0)
				{
					goto IL_1b9f;
				}
				byte[] exceptions = array2;
				if (-43 + 44 != 0)
				{
					dynamicILInfo3.SetExceptions(exceptions);
					if (-71 + 72 == 0)
					{
						goto IL_075f;
					}
					goto IL_55f7;
				}
				goto IL_03d8;
				IL_17c8:
				int num7 = num8;
				int num9;
				if (true)
				{
					_341060251 obj13 = obj10;
					if (-57 + 57 != 0)
					{
						goto IL_24cc;
					}
					byte[] array3 = obj13._52341627;
					if (-37 - -38 != 0)
					{
						num9 = _52341602(num7, array3);
						if (-122 + 122 != 0)
						{
							goto IL_0cd4;
						}
						goto IL_1c0f;
					}
					goto IL_04d7;
				}
				goto IL_388b;
				IL_037b:
				int num10 = num4;
				if (-112 + 112 != 0)
				{
					goto IL_30eb;
				}
				int num11 = num8;
				if (32 + -32 != 0)
				{
					goto IL_2d88;
				}
				bool flag9 = flag10;
				if (33 + -33 != 0)
				{
					goto IL_3fc0;
				}
				int num12;
				if (flag9)
				{
					num12 = 20;
					if (85 - 84 == 0)
					{
						goto IL_370a;
					}
				}
				else
				{
					if (-64 - -64 != 0)
					{
						goto IL_1c6f;
					}
					num12 = 8;
					if (48 + -47 == 0)
					{
						goto IL_19cf;
					}
				}
				int num13 = num11 + num12;
				if (77 + -77 == 0)
				{
					byte[] array4 = array2;
					if (-53 + 53 != 0)
					{
						goto IL_38d8;
					}
					_52341598(num10, num13, array4);
					if (true)
					{
						goto IL_2a5a;
					}
					goto IL_2f59;
				}
				goto IL_0b95;
				IL_1b9f:
				bool flag11 = flag2;
				if (-30 + 31 == 0)
				{
					goto IL_15eb;
				}
				if (flag11)
				{
					goto IL_0c4f;
				}
				if (27 - 26 == 0)
				{
					goto IL_32cc;
				}
				goto IL_49f1;
				IL_3a57:
				if (-73 + 73 != 0)
				{
					goto IL_14b8;
				}
				goto IL_4193;
				IL_4193:
				_341060259 obj14 = obj12;
				if (69 - 69 == 0)
				{
					if (-71 + 71 == 0)
					{
						int num14 = obj14._52341743;
						if (27 - 26 == 0)
						{
							goto IL_018f;
						}
						if (-62 - -62 == 0)
						{
							int num15 = num14 + 1;
							if (-65 - -66 == 0)
							{
								goto IL_0d0c;
							}
							obj14._52341743 = num15;
							if (68 - 67 != 0)
							{
								if (-10 + 10 == 0)
								{
									goto IL_31b8;
								}
								goto IL_4d2b;
							}
							goto IL_02ab;
						}
						goto IL_0af7;
					}
					goto IL_0826;
				}
				goto IL_2e44;
				IL_15eb:
				Type[] array5 = array6;
				if (13 + -13 != 0)
				{
					goto IL_3fe5;
				}
				if (51 + -51 == 0)
				{
					Type type = type2;
					if (86 - 86 != 0)
					{
						goto IL_175d;
					}
					array5[0] = type;
					if (58 + -57 == 0)
					{
						goto IL_08e6;
					}
					goto IL_1d8f;
				}
				goto IL_4828;
				IL_50ac:
				int num16;
				flag2 = (byte)num16 != 0;
				if (87 - 86 == 0)
				{
					goto IL_0d0c;
				}
				goto IL_1b9f;
				IL_22b7:
				int num17 = num18;
				if (1 + 0 == 0)
				{
					goto IL_4828;
				}
				if (25 + -24 == 0)
				{
					goto IL_14a6;
				}
				int num19 = num17 + 1;
				if (-113 + 113 == 0)
				{
					num18 = num19;
					if (56 - 56 == 0)
					{
						goto IL_2da9;
					}
					goto IL_310c;
				}
				goto IL_0347;
				IL_21a4:
				_341060251 obj15 = obj10;
				if (22 - 22 != 0)
				{
					goto IL_1bd9;
				}
				if (126 - 125 != 0)
				{
					bool flag12 = obj15 == null;
					if (114 + -113 != 0)
					{
						if (-13 + 14 == 0)
						{
							goto IL_30eb;
						}
						bool flag13 = !flag12;
						if (-6 - -6 == 0)
						{
							flag2 = flag13;
							if (77 - 77 == 0)
							{
								bool flag14 = flag2;
								if (45 - 44 == 0)
								{
									goto IL_584f;
								}
								if (!flag14)
								{
									if (114 - 114 == 0)
									{
										goto IL_1270;
									}
									goto IL_15b1;
								}
								goto IL_19cf;
							}
							goto IL_0dbb;
						}
						goto IL_1857;
					}
					goto IL_18c1;
				}
				goto IL_0e38;
				IL_3fe5:
				if (-48 - -48 != 0)
				{
					goto IL_0a8e;
				}
				goto IL_0eb5;
				IL_0a8e:
				DynamicMethod dynamicMethod3 = dynamicMethod2;
				if (43 + -43 != 0)
				{
					goto IL_06ae;
				}
				if (124 + -124 != 0)
				{
					goto IL_17ec;
				}
				bool flag15 = (object)dynamicMethod3 == null;
				if (98 - 98 != 0)
				{
					goto IL_407c;
				}
				if (101 - 100 == 0)
				{
					goto IL_324b;
				}
				bool flag16 = !flag15;
				if (true)
				{
					flag2 = flag16;
					if (-50 + 50 == 0)
					{
						goto IL_1cb8;
					}
					goto IL_425a;
				}
				goto IL_4398;
				IL_5c29:
				if (8 - 7 == 0)
				{
					goto IL_0c4f;
				}
				goto IL_56c7;
				IL_2813:
				int num20 = num4;
				if (22 - 22 != 0)
				{
					goto IL_1270;
				}
				int num21 = num22;
				if (-22 + 23 != 0)
				{
					byte[] array7 = array;
					if (49 - 48 == 0)
					{
						goto IL_3b74;
					}
					_52341598(num20, num21, array7);
					if (112 + -112 == 0)
					{
						goto IL_0e28;
					}
					goto IL_216a;
				}
				goto IL_388b;
				IL_0783:
				int num23 = 1;
				if (104 - 104 != 0)
				{
					goto IL_08e6;
				}
				goto IL_248e;
				IL_248e:
				flag2 = (byte)num23 != 0;
				if (110 - 109 == 0)
				{
					goto IL_13d0;
				}
				goto IL_4b84;
				IL_17ec:
				if (53 - 53 == 0)
				{
					goto IL_17a5;
				}
				goto IL_1c6f;
				IL_0c15:
				int num24 = num25;
				if (-44 + 44 != 0)
				{
					goto IL_0c4f;
				}
				if (70 + -70 != 0)
				{
					goto IL_17da;
				}
				int num26 = num24 & 1;
				if (-6 - -6 == 0)
				{
					if (104 + -104 == 0)
					{
						bool flag17 = num26 == 1;
						if (118 + -117 == 0)
						{
							goto IL_2146;
						}
						flag2 = flag17;
						if (35 + -34 == 0)
						{
							goto IL_02ab;
						}
						goto IL_0f82;
					}
					goto IL_0717;
				}
				goto IL_0e03;
				IL_17a5:
				int num27 = num22;
				if (-22 - -23 == 0)
				{
					goto IL_06c0;
				}
				byte[] array8 = array;
				if (64 - 64 == 0)
				{
					int num28 = _52341602(num27, array8);
					if (86 + -86 != 0)
					{
						goto IL_4580;
					}
					num4 = num28;
					if (42 + -42 != 0)
					{
						goto IL_0307;
					}
					goto IL_0826;
				}
				goto IL_4398;
				IL_06d1:
				bool flag18 = flag2;
				if (12 - 12 != 0)
				{
					goto IL_1727;
				}
				if (flag18)
				{
					goto IL_01a0;
				}
				if (52 + -52 == 0)
				{
					goto IL_067b;
				}
				goto IL_14e0;
				IL_1994:
				bool flag19 = flag2;
				if (true)
				{
					if (flag19)
					{
						goto IL_116d;
					}
					if (true)
					{
						goto IL_037b;
					}
					goto IL_3463;
				}
				goto IL_4b84;
				IL_0814:
				_341060259 obj16 = obj12;
				if (115 + -114 == 0)
				{
					goto IL_0bde;
				}
				int num29 = obj16._52341742;
				if (10 - 10 == 0)
				{
					if (-124 - -125 == 0)
					{
						goto IL_0c4f;
					}
					int num30 = num29 & 0x200;
					if (-25 + 26 != 0)
					{
						if (-31 - -31 != 0)
						{
							goto IL_2e44;
						}
						if (num30 == 512)
						{
							goto IL_18c1;
						}
						if (-105 - -105 != 0)
						{
							goto IL_19cf;
						}
						goto IL_45e1;
					}
					goto IL_43dd;
				}
				goto IL_08e6;
				IL_5976:
				flag2 = (byte)num != 0;
				if (-33 + 33 == 0)
				{
					bool flag20 = flag2;
					if (41 - 41 == 0)
					{
						if (!flag20)
						{
							if (-79 + 80 == 0)
							{
								goto IL_2bd6;
							}
							_341060266._52341826();
							if (-38 - -38 != 0)
							{
								goto IL_01d6;
							}
							if (-104 + 105 == 0)
							{
								goto IL_19cf;
							}
						}
						Assembly executingAssembly = Assembly.GetExecutingAssembly();
						if (-120 + 120 == 0)
						{
							MethodInfo entryPoint = executingAssembly.EntryPoint;
							if (13 + -13 == 0)
							{
								if (-12 - -12 != 0)
								{
									goto IL_11b2;
								}
								bool flag21 = (object)entryPoint == null;
								if (-45 - -45 == 0)
								{
									if (-93 + 93 != 0)
									{
										goto IL_584f;
									}
									bool flag22 = !flag21;
									if (-24 + 24 == 0)
									{
										flag2 = flag22;
										if (-11 + 12 == 0)
										{
											goto IL_0d91;
										}
										goto IL_57ab;
									}
									goto IL_1783;
								}
								goto IL_5964;
							}
							goto IL_388b;
						}
					}
					goto IL_3c05;
				}
				goto IL_0783;
				IL_4398:
				if (-59 + 60 == 0)
				{
					goto IL_2126;
				}
				goto IL_4a74;
				IL_2126:
				if (-89 - -89 == 0)
				{
					goto IL_1879;
				}
				goto IL_24cc;
				IL_55f7:
				if (-72 - -72 != 0)
				{
					goto IL_1093;
				}
				goto IL_4806;
				IL_1879:
				if (73 - 73 == 0)
				{
					goto IL_06ae;
				}
				goto IL_584f;
				IL_1d8f:
				if (-1 + 1 == 0)
				{
					goto IL_30eb;
				}
				goto IL_175d;
				IL_24cc:
				while (33 + -33 == 0)
				{
					string name = _168978961.Name;
					if (36 - 36 != 0)
					{
						goto IL_0433;
					}
					if (91 - 91 == 0)
					{
						string name2 = name + "_";
						if (-111 + 111 == 0)
						{
							Type returnType = type3;
							if (-30 - -30 != 0)
							{
								goto IL_047f;
							}
							Type[] parameterTypes = array6;
							if (true)
							{
								MethodBase methodBase = methodBase2;
								if (8 - 7 == 0)
								{
									goto IL_14e0;
								}
								Module module = methodBase.Module;
								if (-123 - -124 == 0)
								{
									goto IL_0c4f;
								}
								if (95 - 94 == 0)
								{
									goto IL_0717;
								}
								DynamicMethod dynamicMethod4 = new DynamicMethod(name2, returnType, parameterTypes, module, skipVisibility: true);
								if (51 - 51 != 0)
								{
									goto IL_11b2;
								}
								dynamicMethod2 = dynamicMethod4;
								if (-74 - -75 != 0)
								{
									goto IL_069d;
								}
								continue;
							}
							goto IL_55f7;
						}
						goto IL_0dcd;
					}
					goto IL_14b8;
				}
				goto IL_1994;
				IL_1270:
				if (97 + -97 != 0)
				{
					goto IL_0717;
				}
				goto IL_266a;
				IL_066a:
				if (-47 - -47 != 0)
				{
					goto IL_406b;
				}
				array9 = null;
				if (108 - 107 == 0)
				{
					goto IL_15eb;
				}
				goto IL_4603;
				IL_57ab:
				bool flag23 = flag2;
				if (-10 - -10 != 0)
				{
					goto IL_175d;
				}
				if (flag23)
				{
					if (79 + -78 == 0)
					{
						goto IL_1093;
					}
					Environment.Exit(-1);
					if (-20 - -21 != 0)
					{
						if (49 + -48 == 0)
						{
							goto IL_06ae;
						}
						goto IL_57e1;
					}
					goto IL_0d43;
				}
				if (-99 + 99 == 0)
				{
					if (true)
					{
						Exception ex = new Exception("Dongle initialization error");
						if (-34 - -34 != 0)
						{
							goto IL_0dbb;
						}
						throw ex;
					}
					goto IL_3730;
				}
				goto IL_310c;
				IL_4580:
				int num31 = num18;
				if (-80 - -80 == 0)
				{
					int[] array10 = array11;
					if (-108 + 108 != 0)
					{
						goto IL_0e38;
					}
					IntPtr intPtr = (nint)array10.LongLength;
					if (-106 + 107 == 0)
					{
						goto IL_4398;
					}
					int num32 = (int)(nint)intPtr;
					if (-55 + 55 == 0)
					{
						bool flag24 = num31 < num32;
						if (-102 + 102 != 0)
						{
							goto IL_0d43;
						}
						flag2 = flag24;
						if (true)
						{
							goto IL_1049;
						}
						goto IL_4806;
					}
					goto IL_1e08;
				}
				goto IL_0af7;
				IL_1e60:
				_341060259 obj17 = obj12;
				if (56 + -55 == 0)
				{
					goto IL_216a;
				}
				int num33 = obj17._52341744;
				if (-78 + 79 == 0)
				{
					goto IL_0213;
				}
				_341060259 obj18 = obj12;
				if (65 - 64 != 0)
				{
					int num34 = obj18._52341743;
					if (6 + -6 != 0)
					{
						goto IL_4806;
					}
					bool flag25 = num33 < num34;
					if (19 - 18 != 0)
					{
						if (-4 + 4 != 0)
						{
							goto IL_4580;
						}
						bool flag26 = !flag25;
						if (98 + -97 == 0)
						{
							goto IL_1fcd;
						}
						flag2 = flag26;
						if (15 - 15 != 0)
						{
							goto IL_06ae;
						}
						goto IL_3e68;
					}
					goto IL_2c67;
				}
				goto IL_0d43;
				IL_32cc:
				if (-53 - -53 == 0)
				{
					goto IL_189a;
				}
				goto IL_2835;
				IL_0347:
				if (true)
				{
					goto IL_0dcd;
				}
				goto IL_0e03;
				IL_0e03:
				bool flag27 = flag2;
				if (-5 + 5 != 0)
				{
					goto IL_584f;
				}
				if (flag27)
				{
					goto IL_01d6;
				}
				if (true)
				{
					goto IL_06c0;
				}
				goto IL_1d8f;
				IL_3b02:
				flag2 = (byte)num2 != 0;
				if (-28 + 28 != 0)
				{
					goto IL_4580;
				}
				goto IL_48ff;
				IL_324b:
				if (101 - 100 != 0)
				{
					num8 = 4;
					if (-65 - -65 != 0)
					{
						goto IL_3730;
					}
					goto IL_388b;
				}
				goto IL_0225;
				IL_584f:
				_341060259 obj19 = obj12;
				if (-37 - -38 != 0)
				{
					int num35 = obj19._52341741;
					if (-4 + 5 == 0)
					{
						goto IL_0f5e;
					}
					if (74 - 73 == 0)
					{
						goto IL_1db1;
					}
					bool flag28 = num35 == -1;
					if (true)
					{
						if (122 + -122 != 0)
						{
							goto IL_0c15;
						}
						num23 = ((!flag28) ? 1 : 0);
						if (-35 + 36 == 0)
						{
							goto IL_0e38;
						}
						goto IL_248e;
					}
					goto IL_2d00;
				}
				goto IL_19cf;
				IL_10c8:
				bool flag29 = flag2;
				if (-113 + 114 == 0)
				{
					goto IL_0826;
				}
				if (flag29)
				{
					goto IL_0433;
				}
				if (true)
				{
					goto IL_040f;
				}
				goto IL_2f59;
				IL_0fe9:
				Dictionary<int, _341060251> dictionary4 = _52341612;
				if (103 - 103 != 0)
				{
					goto IL_1889;
				}
				int key3 = num36;
				if (53 - 53 == 0)
				{
					bool flag30 = dictionary4.ContainsKey(key3);
					if (121 + -121 != 0)
					{
						goto IL_2c67;
					}
					if (-72 - -73 == 0)
					{
						goto IL_018f;
					}
					bool flag31 = !flag30;
					if (-92 + 92 == 0)
					{
						flag2 = flag31;
						if (110 - 109 == 0)
						{
							goto IL_13d0;
						}
						bool flag32 = flag2;
						if (-57 - -57 != 0)
						{
							goto IL_2835;
						}
						if (!flag32)
						{
							if (-75 - -75 != 0)
							{
								goto IL_018f;
							}
							Dictionary<int, _341060251> dictionary5 = _52341612;
							if (-125 + 126 == 0)
							{
								goto IL_4a74;
							}
							int key4 = num36;
							if (-33 - -34 == 0)
							{
								goto IL_040f;
							}
							_341060251 obj20 = dictionary5[key4];
							if (-70 - -71 == 0)
							{
								goto IL_3c05;
							}
							obj10 = obj20;
							if (-98 - -98 != 0)
							{
								goto IL_388b;
							}
						}
						if (-1 - -1 != 0)
						{
							goto IL_11b2;
						}
						goto IL_21a4;
					}
					goto IL_4ac4;
				}
				goto IL_05fd;
				IL_45f3:
				if (71 + -71 != 0)
				{
					goto IL_0faa;
				}
				if (true)
				{
					goto IL_0fe9;
				}
				goto IL_584f;
				IL_31b8:
				if (37 - 36 == 0)
				{
					goto IL_23ea;
				}
				goto IL_32cc;
				IL_02ab:
				DynamicILInfo dynamicILInfo4 = dynamicILInfo;
				if (-(-1) == 0)
				{
					goto IL_175d;
				}
				_341060251 obj21 = obj10;
				if (true)
				{
					byte[] array12 = obj21._52341624;
					if (-72 - -72 != 0)
					{
						goto IL_0bcc;
					}
					if (-85 - -85 != 0)
					{
						goto IL_03e9;
					}
					Type[] array13 = array14;
					if (-32 + 32 == 0)
					{
						Type[] array15 = array9;
						if (39 + -38 == 0)
						{
							goto IL_06f6;
						}
						bool flag33 = _52341594(dynamicILInfo4, array12, ref _341060349, array13, array15);
						if (-86 - -87 != 0)
						{
							if (-10 - -10 == 0)
							{
								bool flag34 = !flag33;
								if (49 + -48 == 0)
								{
									goto IL_00d6;
								}
								flag2 = flag34;
								if (true)
								{
									goto IL_10c8;
								}
								goto IL_2989;
							}
							goto IL_2813;
						}
						goto IL_0d91;
					}
					goto IL_08e6;
				}
				goto IL_2da9;
				IL_19cf:
				MethodBase methodBase3 = methodBase2;
				if (77 + -76 != 0)
				{
					ParameterInfo[] parameters = methodBase3.GetParameters();
					if (-89 + 90 == 0)
					{
						goto IL_43b9;
					}
					array16 = parameters;
					if (110 - 110 == 0)
					{
						goto IL_05d9;
					}
					goto IL_1c6f;
				}
				goto IL_0213;
				IL_01a0:
				_341060251 obj22 = obj10;
				if (122 - 122 != 0)
				{
					goto IL_0225;
				}
				int[] array17 = obj22._52341626;
				if (true)
				{
					if (-118 + 119 == 0)
					{
						goto IL_3cb5;
					}
					bool flag35 = array17 == null;
					if (true)
					{
						flag2 = flag35;
						if (true)
						{
							goto IL_07f0;
						}
						goto IL_1737;
					}
					goto IL_324b;
				}
				goto IL_4b37;
				IL_393f:
				int num37 = 0;
				if (100 - 99 == 0)
				{
					goto IL_2d88;
				}
				goto IL_4e43;
				IL_0213:
				_341060259 obj23 = obj12;
				if (-105 - -105 != 0)
				{
					goto IL_009d;
				}
				int num38 = obj23._52341741;
				if (76 + -76 != 0)
				{
					goto IL_4580;
				}
				_341060266._52341824(num38);
				if (-26 - -26 != 0)
				{
					goto IL_0347;
				}
				goto IL_2989;
				IL_1737:
				int num39 = num18;
				if (122 - 122 == 0)
				{
					if (-32 + 32 == 0)
					{
						int num40 = num39 + 1;
						if (67 + -67 == 0)
						{
							num18 = num40;
							if (21 - 20 == 0)
							{
								goto IL_1e08;
							}
							goto IL_4580;
						}
					}
					goto IL_0bde;
				}
				goto IL_1857;
				IL_2a5a:
				if (-93 + 93 == 0)
				{
					goto IL_116d;
				}
				goto IL_14e0;
				IL_009d:
				Dictionary<int, int> dictionary6 = dictionary2;
				if (50 - 49 == 0)
				{
					goto IL_3e68;
				}
				int key5 = num4;
				if (111 + -111 == 0)
				{
					int num41 = dictionary6[key5];
					if (-66 - -66 != 0)
					{
						goto IL_428f;
					}
					num4 = num41;
					if (8 - 8 != 0)
					{
						goto IL_04a1;
					}
					goto IL_370a;
				}
				goto IL_17a5;
				IL_1c0f:
				num25 = num9;
				if (32 - 32 == 0)
				{
					goto IL_0c15;
				}
				goto IL_2126;
				IL_04d7:
				if (true)
				{
					goto IL_43b9;
				}
				goto IL_49f1;
				IL_43b9:
				int num42 = num4;
				if (41 + -41 != 0)
				{
					goto IL_03e9;
				}
				num43 = num42;
				if (80 - 80 != 0)
				{
					goto IL_0cbf;
				}
				goto IL_42c5;
				IL_3e68:
				bool flag36 = flag2;
				if (95 - 94 != 0)
				{
					if (flag36)
					{
						goto IL_4871;
					}
					if (84 + -83 == 0)
					{
						goto IL_42c5;
					}
					goto IL_4e66;
				}
				goto IL_06c0;
				IL_0e38:
				string text2 = text;
				if (-14 - -15 == 0)
				{
					goto IL_1eaa;
				}
				if (-60 - -61 != 0)
				{
					Type type4 = type5;
					if (26 - 25 == 0)
					{
						goto IL_55f7;
					}
					string text3 = type4.ToString();
					if (-113 + 114 != 0)
					{
						string text4 = text2 + " " + text3;
						if (66 - 66 == 0)
						{
							text = text4;
							if (126 + -126 != 0)
							{
								goto IL_15b1;
							}
							goto IL_22b7;
						}
						goto IL_067b;
					}
					goto IL_1b9f;
				}
				goto IL_18c1;
				IL_024c:
				if (true)
				{
					goto IL_1c6f;
				}
				goto IL_30eb;
				IL_06c0:
				if (-13 + 13 != 0)
				{
					goto IL_1093;
				}
				Type[] genericArguments = _168978961.GetGenericArguments();
				if (112 + -111 == 0)
				{
					goto IL_2e44;
				}
				array9 = genericArguments;
				if (39 - 39 == 0)
				{
					goto IL_01d6;
				}
				goto IL_14a6;
				IL_310c:
				if (true)
				{
					goto IL_1eaa;
				}
				goto IL_388b;
				IL_4828:
				if (true)
				{
					goto IL_14b8;
				}
				goto IL_22b7;
				IL_1093:
				if (-126 - -126 != 0)
				{
					goto IL_0cd4;
				}
				goto IL_1879;
				IL_0cd4:
				bool flag37 = flag2;
				if (109 - 109 != 0)
				{
					goto IL_0f82;
				}
				if (flag37)
				{
					goto IL_0f4c;
				}
				if (true)
				{
					goto IL_0dbb;
				}
				goto IL_3c05;
				IL_04a1:
				_341060251 obj24 = obj10;
				if (103 + -102 == 0)
				{
					goto IL_1049;
				}
				byte[] array18 = obj24._52341625;
				if (102 + -101 == 0)
				{
					goto IL_4d2b;
				}
				byte[] array19 = array;
				if (-54 + 54 == 0)
				{
					if (-119 - -120 == 0)
					{
						goto IL_175d;
					}
					array18.CopyTo(array19, 0);
					if (true)
					{
						goto IL_0ac3;
					}
					goto IL_1b9f;
				}
				goto IL_047f;
				IL_3f07:
				if (-84 + 85 != 0)
				{
					num18 = 0;
					if (-51 - -52 == 0)
					{
						goto IL_0307;
					}
					goto IL_4580;
				}
				goto IL_0af7;
				IL_0f82:
				bool flag38 = flag2;
				if (-49 - -49 != 0)
				{
					goto IL_4d2b;
				}
				if (flag38)
				{
					goto IL_1727;
				}
				if (true)
				{
					goto IL_39ab;
				}
				goto IL_4e66;
				IL_2f59:
				num16 = 0;
				if (-41 + 42 == 0)
				{
					goto IL_43f4;
				}
				goto IL_50ac;
				IL_4871:
				if (106 - 106 != 0)
				{
					goto IL_02ce;
				}
				goto IL_1857;
				IL_4d2b:
				bool flag39;
				while (true)
				{
					Dictionary<string, DynamicMethod> dictionary7 = _52341613;
					if (61 + -61 != 0)
					{
						continue;
					}
					string key6 = text;
					if (2 - 2 != 0)
					{
						break;
					}
					flag39 = dictionary7.ContainsKey(key6);
					if (104 + -104 == 0)
					{
						if (-48 - -49 == 0)
						{
							continue;
						}
						goto IL_04c5;
					}
					goto IL_1d2e;
				}
				goto IL_1c6f;
				IL_1889:
				int num44 = 1;
				if (-54 + 55 == 0)
				{
					goto IL_1270;
				}
				goto IL_52a4;
				IL_07f0:
				bool flag40 = flag2;
				if (true)
				{
					if (flag40)
					{
						goto IL_1a35;
					}
					if (-95 + 95 != 0)
					{
						goto IL_00d6;
					}
					goto IL_428f;
				}
				goto IL_49f1;
				IL_1f1c:
				if (-93 - -94 == 0)
				{
					goto IL_07f0;
				}
				goto IL_1737;
				IL_04c5:
				bool flag41 = !flag39;
				if (82 + -82 != 0)
				{
					goto IL_0cbf;
				}
				flag2 = flag41;
				if (true)
				{
					goto IL_11b2;
				}
				goto IL_14e0;
				IL_4e43:
				flag2 = (byte)num37 != 0;
				if (-80 - -80 == 0)
				{
					bool flag42 = flag2;
					if (true)
					{
						if (flag42)
						{
							goto IL_31b8;
						}
						if (-86 + 86 != 0)
						{
							goto IL_3463;
						}
						if (-72 - -73 == 0)
						{
							goto IL_1c6f;
						}
						_341060259 obj25 = obj12;
						if (19 - 18 == 0)
						{
							goto IL_0347;
						}
						int num45 = obj25._52341742;
						if (77 - 77 != 0)
						{
							goto IL_2da9;
						}
						if (-100 + 100 == 0)
						{
							int num46 = num45 & 0x200000;
							if (-14 + 14 == 0)
							{
								if (-28 - -28 != 0)
								{
									goto IL_22b7;
								}
								bool flag43 = num46 == 0;
								if (-107 + 108 == 0)
								{
									goto IL_069d;
								}
								if (127 - 127 != 0)
								{
									goto IL_14e0;
								}
								bool flag44 = !flag43;
								if (-111 - -112 == 0)
								{
									goto IL_0bde;
								}
								flag2 = flag44;
								if (-63 + 64 == 0)
								{
									goto IL_4d2b;
								}
								bool flag45 = flag2;
								if (7 - 7 == 0)
								{
									if (flag45)
									{
										goto IL_4193;
									}
									if (-118 - -119 == 0)
									{
										goto IL_2e44;
									}
									if (-85 + 86 == 0)
									{
										goto IL_1b66;
									}
									_341060259 obj26 = obj12;
									if (78 - 77 != 0)
									{
										int num47 = obj26._52341741;
										if (-108 - -109 == 0)
										{
											goto IL_0ac3;
										}
										if (-22 + 22 == 0)
										{
											int num48;
											if (num47 != -1)
											{
												num48 = 0;
												if (117 + -117 != 0)
												{
													goto IL_3f3d;
												}
											}
											else
											{
												if (119 + -119 != 0)
												{
													goto IL_43b9;
												}
												num48 = (_52341617 ? 1 : 0);
												if (120 - 120 != 0)
												{
													goto IL_15b1;
												}
											}
											flag2 = (byte)num48 != 0;
											if (57 - 56 == 0)
											{
												goto IL_0285;
											}
											bool flag46 = flag2;
											if (124 - 123 != 0)
											{
												if (flag46)
												{
													goto IL_3a57;
												}
												if (89 - 89 == 0)
												{
													if (20 + -19 != 0)
													{
														_341060259 obj27 = obj12;
														if (-12 - -12 != 0)
														{
															goto IL_2ec4;
														}
														int num49 = obj27._52341741;
														if (99 - 99 == 0)
														{
															_341060266._52341823(num49);
															if (-21 - -22 == 0)
															{
																goto IL_4b84;
															}
															if (1 - 0 != 0)
															{
																Dictionary<int, int> dictionary8 = _52341616;
																if (17 - 16 == 0)
																{
																	goto IL_0e38;
																}
																if (-30 + 31 != 0)
																{
																	Dictionary<int, int> dictionary9 = dictionary8;
																	if (120 - 120 != 0)
																	{
																		goto IL_4fbe;
																	}
																	_341060259 obj28 = obj12;
																	if (-15 + 16 != 0)
																	{
																		int num50 = obj28._52341741;
																		if (-20 - -20 != 0)
																		{
																			goto IL_0347;
																		}
																		if (115 - 114 == 0)
																		{
																			goto IL_43f4;
																		}
																		num51 = num50;
																		if (-53 + 53 != 0)
																		{
																			goto IL_0d43;
																		}
																		Dictionary<int, int> dictionary10 = dictionary9;
																		if (-7 - -7 == 0)
																		{
																			int key7 = num51;
																			if (true)
																			{
																				int num52 = dictionary10[key7];
																				if (-74 + 74 != 0)
																				{
																					goto IL_364f;
																				}
																				if (-30 - -30 == 0)
																				{
																					int value = num52 + 1;
																					if (-47 - -47 == 0)
																					{
																						dictionary8[num50] = value;
																						if (89 + -89 != 0)
																						{
																							goto IL_0717;
																						}
																						goto IL_30db;
																					}
																					goto IL_3f07;
																				}
																				goto IL_067b;
																			}
																			goto IL_43dd;
																		}
																		goto IL_060f;
																	}
																	goto IL_0826;
																}
																goto IL_370a;
															}
															goto IL_0ae6;
														}
														goto IL_18c1;
													}
													goto IL_024c;
												}
												goto IL_43b9;
											}
											goto IL_0c4f;
										}
										goto IL_07f0;
									}
									goto IL_1270;
								}
							}
							goto IL_4580;
						}
						goto IL_00d6;
					}
					goto IL_4a99;
				}
				goto IL_0225;
				IL_1c6f:
				if (105 + -104 != 0)
				{
					flag10 = false;
					if (true)
					{
						goto IL_14e0;
					}
					goto IL_3730;
				}
				goto IL_23ea;
				IL_423a:
				if (-21 + 21 == 0)
				{
					goto IL_189a;
				}
				goto IL_22b7;
				IL_23ea:
				bool flag47 = flag2;
				if (-29 - -30 != 0)
				{
					if (!flag47)
					{
						if (true)
						{
							goto IL_08b2;
						}
						goto IL_14a6;
					}
					goto IL_2c67;
				}
				goto IL_040f;
				IL_1bd9:
				if (-72 - -72 != 0)
				{
					goto IL_03d8;
				}
				goto IL_0e4a;
				IL_4c03:
				bool flag48 = flag10;
				if (3 + -2 != 0)
				{
					if (flag48)
					{
						goto IL_0621;
					}
					if (true)
					{
						goto IL_0ddd;
					}
					goto IL_2ec4;
				}
				goto IL_1d8f;
				IL_040f:
				DynamicILInfo dynamicILInfo5 = dynamicILInfo;
				if (-112 - -113 == 0)
				{
					goto IL_0347;
				}
				SignatureHelper signatureHelper = _341060349;
				if (-65 - -65 == 0)
				{
					byte[] signature = signatureHelper.GetSignature();
					if (-25 + 25 != 0)
					{
						goto IL_1a35;
					}
					dynamicILInfo5.SetLocalSignature(signature);
					if (-10 + 10 == 0)
					{
						goto IL_2126;
					}
					goto IL_42c5;
				}
				goto IL_3463;
				IL_5321:
				Dictionary<int, int> dictionary11 = _52341616;
				if (-105 - -105 == 0)
				{
					_341060259 obj29 = obj12;
					if (52 + -52 != 0)
					{
						goto IL_1aa7;
					}
					int key8 = obj29._52341741;
					if (-112 + 112 != 0)
					{
						goto IL_0b95;
					}
					bool flag49 = dictionary11.ContainsKey(key8);
					if (24 - 23 != 0)
					{
						flag2 = flag49;
						if (-38 + 39 != 0)
						{
							bool flag50 = flag2;
							if (-18 - -19 == 0)
							{
								goto IL_02ab;
							}
							if (!flag50)
							{
								if (6 - 5 == 0)
								{
									goto IL_05d9;
								}
								Dictionary<int, int> dictionary12 = _52341616;
								if (109 - 108 == 0)
								{
									goto IL_3cb5;
								}
								_341060259 obj30 = obj12;
								if (122 - 122 != 0)
								{
									goto IL_1c6f;
								}
								int key9 = obj30._52341741;
								if (-106 - -106 != 0)
								{
									goto IL_02ab;
								}
								if (-34 + 34 != 0)
								{
									goto IL_55f7;
								}
								dictionary12[key9] = 0;
								if (-55 - -56 == 0)
								{
									goto IL_1857;
								}
								if (118 - 117 == 0)
								{
									goto IL_0b95;
								}
							}
							bool flag51 = _168978962;
							if (-73 - -73 != 0)
							{
								goto IL_3f07;
							}
							if (117 - 117 == 0)
							{
								bool flag52 = !flag51;
								if (68 + -67 == 0)
								{
									goto IL_4a74;
								}
								flag2 = flag52;
								if (124 - 123 != 0)
								{
									bool flag53 = flag2;
									if (69 - 69 == 0)
									{
										if (flag53)
										{
											goto IL_216a;
										}
										if (35 - 34 == 0)
										{
											goto IL_1a35;
										}
										if (-104 + 105 == 0)
										{
											goto IL_060f;
										}
										_341060259 obj31 = obj12;
										if (true)
										{
											if (-41 + 41 == 0)
											{
												int num53 = obj31._52341745;
												if (8 + -8 == 0)
												{
													if (-60 + 61 != 0)
													{
														int num54 = num53 + 1;
														if (-67 + 67 == 0)
														{
															obj31._52341745 = num54;
															if (-35 + 35 != 0)
															{
																goto IL_2f59;
															}
															if (-93 + 94 == 0)
															{
																goto IL_1d9f;
															}
															bool isConstructor = _168978961.IsConstructor;
															if (116 + -115 != 0)
															{
																if (-75 - -75 != 0)
																{
																	goto IL_0ac3;
																}
																bool flag54 = !isConstructor;
																if (123 - 123 != 0)
																{
																	goto IL_364f;
																}
																flag2 = flag54;
																if (-1 - -2 == 0)
																{
																	goto IL_06ae;
																}
																bool flag55 = flag2;
																if (40 + -40 != 0)
																{
																	goto IL_0dcd;
																}
																if (!flag55)
																{
																	if (-56 + 57 == 0)
																	{
																		goto IL_137e;
																	}
																	if (-39 - -40 == 0)
																	{
																		goto IL_1d2e;
																	}
																	Dictionary<int, int> dictionary13 = _52341615;
																	if (-25 + 26 == 0)
																	{
																		goto IL_4871;
																	}
																	if (-39 + 39 != 0)
																	{
																		goto IL_009d;
																	}
																	Dictionary<int, int> dictionary9 = dictionary13;
																	if (-16 + 17 == 0)
																	{
																		goto IL_08b2;
																	}
																	int num55 = num56;
																	if (125 - 124 == 0)
																	{
																		goto IL_30eb;
																	}
																	if (114 + -114 != 0)
																	{
																		goto IL_4d2b;
																	}
																	num51 = num55;
																	if (-97 - -97 != 0)
																	{
																		goto IL_364f;
																	}
																	Dictionary<int, int> dictionary14 = dictionary9;
																	if (-68 - -69 == 0)
																	{
																		goto IL_1bd9;
																	}
																	int key10 = num51;
																	if (-75 - -76 == 0)
																	{
																		goto IL_2f59;
																	}
																	int num57 = dictionary14[key10];
																	if (115 + -115 != 0)
																	{
																		goto IL_11b2;
																	}
																	if (56 + -56 == 0)
																	{
																		int value2 = num57 + 1;
																		if (26 + -25 != 0)
																		{
																			dictionary13[num55] = value2;
																			if (-79 + 79 == 0)
																			{
																				if (true)
																				{
																					goto IL_4a99;
																				}
																				goto IL_4e66;
																			}
																			goto IL_4603;
																		}
																		goto IL_0273;
																	}
																}
																else if (-34 - -34 == 0)
																{
																	_341060259 obj32 = obj12;
																	if (-95 + 95 != 0)
																	{
																		goto IL_0bde;
																	}
																	int num58 = obj32._52341742;
																	if (104 - 104 == 0)
																	{
																		if (58 - 58 != 0)
																		{
																			goto IL_342d;
																		}
																		int num59 = num58 & 0x400;
																		if (77 + -77 == 0)
																		{
																			if (-103 - -104 == 0)
																			{
																				goto IL_310c;
																			}
																			bool flag56 = num59 == 1024;
																			if (-31 - -32 == 0)
																			{
																				goto IL_0e28;
																			}
																			if (-30 + 31 == 0)
																			{
																				goto IL_37f4;
																			}
																			bool flag57 = !flag56;
																			if (42 + -41 == 0)
																			{
																				goto IL_0dcd;
																			}
																			flag2 = flag57;
																			if (45 + -45 == 0)
																			{
																				bool flag58 = flag2;
																				if (-105 + 106 == 0)
																				{
																					goto IL_3fc0;
																				}
																				if (flag58)
																				{
																					_341060259 obj33 = obj12;
																					if (-109 - -109 != 0)
																					{
																						goto IL_009d;
																					}
																					int num60 = obj33._52341742;
																					if (-79 + 80 != 0)
																					{
																						if (76 + -76 != 0)
																						{
																							goto IL_040f;
																						}
																						int num61 = num60 & 0x200;
																						if (57 - 57 == 0)
																						{
																							if (32 + -32 == 0)
																							{
																								bool flag59 = num61 == 512;
																								if (93 + -92 == 0)
																								{
																									goto IL_06ae;
																								}
																								if (-42 + 43 == 0)
																								{
																									goto IL_37ba;
																								}
																								bool flag60 = !flag59;
																								if (72 - 72 == 0)
																								{
																									flag2 = flag60;
																									if (4 - 3 == 0)
																									{
																										goto IL_49f1;
																									}
																									bool flag61 = flag2;
																									if (-82 + 83 == 0)
																									{
																										goto IL_0307;
																									}
																									if (flag61)
																									{
																										if (63 - 63 != 0)
																										{
																											goto IL_00d6;
																										}
																										_341060259 obj34 = obj12;
																										if (94 + -94 == 0)
																										{
																											int num62 = obj34._52341742;
																											if (true)
																											{
																												if (124 - 123 == 0)
																												{
																													goto IL_0826;
																												}
																												int num63 = num62 & 0x100;
																												if (true)
																												{
																													if (94 - 94 == 0)
																													{
																														int num65;
																														if (num63 != 256)
																														{
																															if (-49 - -50 == 0)
																															{
																																goto IL_3fe5;
																															}
																															Dictionary<int, int> dictionary15 = _52341616;
																															if (101 - 100 == 0)
																															{
																																goto IL_342d;
																															}
																															_341060259 obj35 = obj12;
																															if (-120 + 121 == 0)
																															{
																																goto IL_060f;
																															}
																															int key11 = obj35._52341741;
																															if (-80 - -80 != 0)
																															{
																																goto IL_584f;
																															}
																															int num64 = dictionary15[key11];
																															if (104 - 104 != 0)
																															{
																																goto IL_08f8;
																															}
																															if (-104 - -104 != 0)
																															{
																																goto IL_1419;
																															}
																															bool flag62 = num64 == 0;
																															if (53 + -53 != 0)
																															{
																																goto IL_17da;
																															}
																															if (-31 - -32 == 0)
																															{
																																goto IL_0d0c;
																															}
																															num65 = ((!flag62) ? 1 : 0);
																															if (42 - 42 != 0)
																															{
																																goto IL_0c4f;
																															}
																														}
																														else
																														{
																															num65 = 1;
																															if (-29 - -29 != 0)
																															{
																																goto IL_48ff;
																															}
																														}
																														flag2 = (byte)num65 != 0;
																														if (-54 - -54 != 0)
																														{
																															goto IL_060f;
																														}
																														bool flag63 = flag2;
																														if (-25 - -25 != 0)
																														{
																															goto IL_1c6f;
																														}
																														if (flag63)
																														{
																															goto IL_202c;
																														}
																														if (-33 + 33 == 0)
																														{
																															goto IL_1783;
																														}
																														goto IL_2a5a;
																													}
																													goto IL_06c0;
																												}
																												goto IL_364f;
																											}
																											goto IL_38d8;
																										}
																										goto IL_0dbb;
																									}
																									if (-68 + 68 != 0)
																									{
																										goto IL_0b95;
																									}
																									if (-31 + 31 != 0)
																									{
																										goto IL_2da9;
																									}
																									_341060259 obj36 = obj12;
																									if (-61 - -61 != 0)
																									{
																										goto IL_3c05;
																									}
																									int num66 = obj36._52341742;
																									if (125 - 125 != 0)
																									{
																										goto IL_1857;
																									}
																									if (90 + -89 != 0)
																									{
																										int num67 = num66 & 0x100;
																										if (53 + -52 != 0)
																										{
																											if (-69 - -70 != 0)
																											{
																												int num70;
																												if (num67 != 256)
																												{
																													if (28 + -27 == 0)
																													{
																														goto IL_0621;
																													}
																													_341060259 obj37 = obj12;
																													if (-118 - -118 != 0)
																													{
																														goto IL_1049;
																													}
																													int num68 = obj37._52341743;
																													if (-76 - -76 != 0)
																													{
																														goto IL_4871;
																													}
																													Dictionary<int, int> dictionary16 = _52341615;
																													if (92 + -92 != 0)
																													{
																														goto IL_258b;
																													}
																													int key12 = num56;
																													if (96 - 95 == 0)
																													{
																														goto IL_3c05;
																													}
																													int num69 = dictionary16[key12];
																													if (61 - 61 != 0)
																													{
																														goto IL_1b66;
																													}
																													bool flag64 = num68 < num69;
																													if (-11 + 11 != 0)
																													{
																														goto IL_1c6f;
																													}
																													if (70 + -69 == 0)
																													{
																														goto IL_0eb5;
																													}
																													num70 = ((!flag64) ? 1 : 0);
																													if (21 - 20 == 0)
																													{
																														goto IL_1e08;
																													}
																												}
																												else
																												{
																													num70 = 1;
																													if (-25 + 26 == 0)
																													{
																														goto IL_0c4f;
																													}
																												}
																												flag2 = (byte)num70 != 0;
																												if (40 + -39 != 0)
																												{
																													bool flag65 = flag2;
																													if (104 - 104 != 0)
																													{
																														goto IL_018f;
																													}
																													if (flag65)
																													{
																														goto IL_204d;
																													}
																													if (101 + -101 != 0)
																													{
																														goto IL_3cb5;
																													}
																													if (55 - 54 == 0)
																													{
																														goto IL_060f;
																													}
																													_341060259 obj38 = obj12;
																													if (124 - 124 == 0)
																													{
																														int num71 = obj38._52341742;
																														if (-4 - -5 == 0)
																														{
																															goto IL_00d6;
																														}
																														if (85 - 85 == 0)
																														{
																															int num72 = num71 & 0x200000;
																															if (49 - 48 == 0)
																															{
																																goto IL_216a;
																															}
																															if (true)
																															{
																																bool flag66 = num72 == 0;
																																if (-107 - -107 != 0)
																																{
																																	goto IL_1270;
																																}
																																if (70 + -69 != 0)
																																{
																																	bool flag67 = !flag66;
																																	if (113 - 113 != 0)
																																	{
																																		goto IL_066a;
																																	}
																																	flag2 = flag67;
																																	if (-50 - -50 == 0)
																																	{
																																		bool flag68 = flag2;
																																		if (120 - 119 != 0)
																																		{
																																			if (flag68)
																																			{
																																				goto IL_293a;
																																			}
																																			if (-15 - -15 != 0)
																																			{
																																				goto IL_2da9;
																																			}
																																			if (106 + -105 == 0)
																																			{
																																				goto IL_0285;
																																			}
																																			_341060259 obj39 = obj12;
																																			if (-11 - -12 != 0)
																																			{
																																				int num73 = obj39._52341741;
																																				if (52 + -52 == 0)
																																				{
																																					if (-98 + 98 != 0)
																																					{
																																						goto IL_19cf;
																																					}
																																					int num74;
																																					if (num73 != -1)
																																					{
																																						num74 = 0;
																																						if (8 + -8 != 0)
																																						{
																																							goto IL_37f4;
																																						}
																																					}
																																					else
																																					{
																																						if (-93 - -94 == 0)
																																						{
																																							goto IL_4dae;
																																						}
																																						num74 = (_52341617 ? 1 : 0);
																																						if (101 - 100 == 0)
																																						{
																																							goto IL_08f8;
																																						}
																																					}
																																					flag2 = (byte)num74 != 0;
																																					if (-98 - -99 != 0)
																																					{
																																						bool flag69 = flag2;
																																						if (-110 + 110 == 0)
																																						{
																																							if (flag69)
																																							{
																																								goto IL_2ef6;
																																							}
																																							if (110 - 109 == 0)
																																							{
																																								goto IL_0d43;
																																							}
																																							if (98 - 97 != 0)
																																							{
																																								_341060259 obj40 = obj12;
																																								if (49 + -49 == 0)
																																								{
																																									int num75 = obj40._52341741;
																																									if (53 - 52 == 0)
																																									{
																																										goto IL_0213;
																																									}
																																									_341060266._52341823(num75);
																																									if (-21 + 21 != 0)
																																									{
																																										goto IL_0af7;
																																									}
																																									if (-79 + 79 == 0)
																																									{
																																										Dictionary<int, int> dictionary17 = _52341616;
																																										if (-98 + 98 != 0)
																																										{
																																											goto IL_07f0;
																																										}
																																										if (-101 - -102 != 0)
																																										{
																																											Dictionary<int, int> dictionary9 = dictionary17;
																																											if (13 + -13 == 0)
																																											{
																																												_341060259 obj41 = obj12;
																																												if (45 + -45 == 0)
																																												{
																																													int num76 = obj41._52341741;
																																													if (36 + -36 != 0)
																																													{
																																														goto IL_0826;
																																													}
																																													if (120 - 119 == 0)
																																													{
																																														goto IL_43f4;
																																													}
																																													num51 = num76;
																																													if (-110 - -110 != 0)
																																													{
																																														goto IL_0347;
																																													}
																																													Dictionary<int, int> dictionary18 = dictionary9;
																																													if (54 - 54 == 0)
																																													{
																																														int key13 = num51;
																																														if (14 + -14 == 0)
																																														{
																																															int num77 = dictionary18[key13];
																																															if (73 - 72 != 0)
																																															{
																																																if (-36 + 37 != 0)
																																																{
																																																	int value3 = num77 + 1;
																																																	if (58 + -57 == 0)
																																																	{
																																																		goto IL_116d;
																																																	}
																																																	dictionary17[num76] = value3;
																																																	if (-50 + 50 != 0)
																																																	{
																																																		goto IL_258b;
																																																	}
																																																	if (73 - 72 == 0)
																																																	{
																																																		goto IL_2f59;
																																																	}
																																																	_341060259 obj42 = obj12;
																																																	if (-115 + 115 == 0)
																																																	{
																																																		int num78 = obj42._52341741;
																																																		if (55 - 55 != 0)
																																																		{
																																																			goto IL_2835;
																																																		}
																																																		if (24 + -24 == 0)
																																																		{
																																																			bool flag70 = num78 == -1;
																																																			if (8 - 7 != 0)
																																																			{
																																																				if (22 - 21 == 0)
																																																				{
																																																					goto IL_0307;
																																																				}
																																																				bool flag71 = !flag70;
																																																				if (-89 - -90 == 0)
																																																				{
																																																					goto IL_2da9;
																																																				}
																																																				flag2 = flag71;
																																																				if (126 - 126 != 0)
																																																				{
																																																					goto IL_1857;
																																																				}
																																																				bool flag72 = flag2;
																																																				if (-106 - -106 != 0)
																																																				{
																																																					goto IL_342d;
																																																				}
																																																				if (!flag72)
																																																				{
																																																					if (-105 + 106 == 0)
																																																					{
																																																						goto IL_1093;
																																																					}
																																																					if (-37 + 38 == 0)
																																																					{
																																																						goto IL_04d7;
																																																					}
																																																					_52341617 = true;
																																																					if (-28 + 29 == 0)
																																																					{
																																																						goto IL_0e4a;
																																																					}
																																																				}
																																																				if (true)
																																																				{
																																																					goto IL_2ef6;
																																																				}
																																																				goto IL_42c5;
																																																			}
																																																			goto IL_0b95;
																																																		}
																																																		goto IL_0af7;
																																																	}
																																																	goto IL_3c05;
																																																}
																																																goto IL_266a;
																																															}
																																															goto IL_0eb5;
																																														}
																																														goto IL_19cf;
																																													}
																																												}
																																												goto IL_324b;
																																											}
																																											goto IL_175d;
																																										}
																																										goto IL_02ce;
																																									}
																																									goto IL_5439;
																																								}
																																								goto IL_4d2b;
																																							}
																																							goto IL_0a8e;
																																						}
																																						goto IL_3b74;
																																					}
																																					goto IL_42c5;
																																				}
																																				goto IL_3f3d;
																																			}
																																			goto IL_0273;
																																		}
																																		goto IL_17da;
																																	}
																																}
																																goto IL_0ae6;
																															}
																															goto IL_342d;
																														}
																														goto IL_49f1;
																													}
																												}
																												goto IL_3e68;
																											}
																											goto IL_2e44;
																										}
																										goto IL_0d43;
																									}
																								}
																								goto IL_19cf;
																							}
																							goto IL_4b84;
																						}
																						goto IL_4fbe;
																					}
																					goto IL_2126;
																				}
																				if (7 + -6 != 0)
																				{
																					if (-80 + 81 == 0)
																					{
																						goto IL_137e;
																					}
																					goto IL_3c50;
																				}
																				goto IL_17a5;
																			}
																			goto IL_0919;
																		}
																		goto IL_428f;
																	}
																}
																goto IL_2da9;
															}
															goto IL_1f85;
														}
														goto IL_0ddd;
													}
													goto IL_0f82;
												}
											}
											goto IL_0d0c;
										}
										goto IL_2da9;
									}
									goto IL_3cb5;
								}
							}
							goto IL_00d6;
						}
						goto IL_1049;
					}
					goto IL_15b1;
				}
				goto IL_2d00;
				IL_3c16:
				int num79 = num8;
				if (5 - 5 != 0)
				{
					goto IL_3463;
				}
				bool flag73 = flag10;
				if (21 + -21 == 0)
				{
					int num80;
					if (!flag73)
					{
						if (41 - 41 != 0)
						{
							goto IL_42c5;
						}
						num80 = 12;
						if (-112 - -113 == 0)
						{
							goto IL_22b7;
						}
					}
					else
					{
						num80 = 24;
						if (121 - 120 == 0)
						{
							goto IL_3fe5;
						}
					}
					int num81 = num79 + num80;
					if (22 - 22 == 0)
					{
						num8 = num81;
						if (-87 + 87 == 0)
						{
							goto IL_388b;
						}
						goto IL_3f07;
					}
					goto IL_324b;
				}
				goto IL_4603;
				IL_1d2e:
				if (true)
				{
					Type typeFromHandle = typeof(void);
					if (113 - 112 == 0)
					{
						goto IL_15eb;
					}
					type3 = typeFromHandle;
					if (true)
					{
						goto IL_0307;
					}
					goto IL_14e0;
				}
				goto IL_3730;
				IL_3463:
				bool flag74 = flag2;
				if (66 - 65 != 0)
				{
					if (flag74)
					{
						goto IL_0a8e;
					}
					if (true)
					{
						goto IL_08f8;
					}
					goto IL_3c05;
				}
				goto IL_009d;
				IL_2ef6:
				if (65 + -65 != 0)
				{
					goto IL_069d;
				}
				goto IL_293a;
				IL_293a:
				_341060259 obj43 = obj12;
				if (-61 - -61 != 0)
				{
					goto IL_02ab;
				}
				if (42 + -41 != 0)
				{
					int num82 = obj43._52341743;
					if (-19 + 20 == 0)
					{
						goto IL_1d2e;
					}
					if (-55 - -55 == 0)
					{
						int num83 = num82 + 1;
						if (0 + 0 != 0)
						{
							goto IL_0f4c;
						}
						obj43._52341743 = num83;
						if (true)
						{
							if (121 - 120 == 0)
							{
								goto IL_0213;
							}
							goto IL_204d;
						}
						goto IL_3865;
					}
					goto IL_01a0;
				}
				goto IL_266a;
				IL_3c05:
				DynamicMethod dynamicMethod5 = dynamicMethod2;
				if (12 - 12 != 0)
				{
					goto IL_1419;
				}
				if (81 + -80 != 0)
				{
					bool flag75 = (object)dynamicMethod5 == null;
					if (20 + -19 != 0)
					{
						if (37 - 36 == 0)
						{
							goto IL_48ff;
						}
						bool flag76 = !flag75;
						if (7 + -6 != 0)
						{
							flag2 = flag76;
							if (-7 - -7 != 0)
							{
								goto IL_1d8f;
							}
							goto IL_3463;
						}
						goto IL_0d0c;
					}
					goto IL_266a;
				}
				goto IL_43b9;
				IL_03d8:
				num3 = 1;
				if (9 + -8 == 0)
				{
					goto IL_13d0;
				}
				goto IL_383f;
				IL_42c5:
				int num84 = num4;
				if (-51 + 52 != 0)
				{
					DynamicILInfo dynamicILInfo6 = dynamicILInfo;
					if (-94 - -95 == 0)
					{
						goto IL_0d43;
					}
					MethodBase methodBase4 = methodBase2;
					if (87 - 87 == 0)
					{
						Type type6 = type2;
						if (-110 - -111 == 0)
						{
							goto IL_3cb5;
						}
						int num85 = _52341597(num84, dynamicILInfo6, methodBase4, type6);
						if (13 + -12 == 0)
						{
							goto IL_1093;
						}
						num4 = num85;
						if (121 + -121 != 0)
						{
							goto IL_0919;
						}
						goto IL_37f4;
					}
					goto IL_2989;
				}
				goto IL_19cf;
				IL_4ac4:
				if (true)
				{
					array14 = null;
					if (-60 + 60 == 0)
					{
						goto IL_066a;
					}
					goto IL_069d;
				}
				goto IL_1b9f;
				IL_2e44:
				ParameterInfo[] array20 = array16;
				if (-72 - -73 == 0)
				{
					goto IL_075f;
				}
				IntPtr intPtr2 = (nint)array20.LongLength;
				if (true)
				{
					int num86 = (int)(nint)intPtr2;
					if (121 - 120 == 0)
					{
						goto IL_0b95;
					}
					Type[] array21 = new Type[num86];
					if (13 - 13 == 0)
					{
						array6 = array21;
						if (true)
						{
							goto IL_30eb;
						}
						goto IL_4311;
					}
					goto IL_17a5;
				}
				goto IL_43b9;
				IL_0f4c:
				string text5 = text;
				if (99 + -98 == 0)
				{
					goto IL_060f;
				}
				if (90 - 90 == 0)
				{
					Type type7 = type3;
					if (-18 - -18 != 0)
					{
						goto IL_49f1;
					}
					string text6 = type7.ToString();
					if (-0 != 0)
					{
						goto IL_23ea;
					}
					if (112 - 112 == 0)
					{
						string text7 = text5 + "Return: " + text6 + ", ";
						if (112 - 111 == 0)
						{
							goto IL_0347;
						}
						text = text7;
						if (108 - 107 == 0)
						{
							goto IL_15b1;
						}
						goto IL_2bd6;
					}
					goto IL_4311;
				}
				goto IL_3c16;
				IL_1419:
				if (-37 + 37 == 0)
				{
					goto IL_009d;
				}
				goto IL_175d;
				IL_175d:
				if (112 - 111 == 0)
				{
					goto IL_00d6;
				}
				goto end_IL_0084;
				IL_00d6:
				if (-112 + 113 == 0)
				{
					goto IL_4a74;
				}
				MethodAttributes attributes = _168978961.Attributes;
				if (28 - 28 != 0)
				{
					goto IL_4806;
				}
				if (17 + -16 != 0)
				{
					MethodAttributes num87 = attributes & MethodAttributes.Static;
					if (68 + -67 != 0)
					{
						if (-48 + 48 != 0)
						{
							goto IL_11b2;
						}
						bool flag77 = num87 == MethodAttributes.Static;
						if (28 - 27 == 0)
						{
							goto IL_0dbb;
						}
						flag2 = flag77;
						if (-88 - -88 != 0)
						{
							goto IL_06d1;
						}
						goto IL_2835;
					}
					goto IL_0433;
				}
				goto IL_047f;
				IL_03e9:
				int[] array22 = array11;
				if (58 + -58 != 0)
				{
					goto IL_19cf;
				}
				int num88 = num18;
				if (38 + -38 == 0)
				{
					int num89 = array22[num88];
					if (10 - 9 == 0)
					{
						goto IL_069d;
					}
					num22 = num89;
					if (-57 + 58 == 0)
					{
						goto IL_08f8;
					}
					goto IL_17ec;
				}
				goto IL_49f1;
				IL_047f:
				if (-29 - -30 == 0)
				{
					goto IL_17da;
				}
				bool isGenericMethod = _168978961.IsGenericMethod;
				if (-46 - -47 != 0)
				{
					if (91 - 90 != 0)
					{
						bool flag78 = !isGenericMethod;
						if (-49 + 49 == 0)
						{
							flag2 = flag78;
							if (105 + -105 == 0)
							{
								goto IL_0e03;
							}
							goto IL_4871;
						}
						goto IL_1cb8;
					}
					goto IL_1e60;
				}
				goto IL_11b2;
				IL_2835:
				bool flag79 = flag2;
				if (-47 - -47 != 0)
				{
					goto IL_3e68;
				}
				if (!flag79)
				{
					if (123 - 122 == 0)
					{
						goto IL_0273;
					}
					goto IL_0717;
				}
				goto IL_2e44;
				IL_14e0:
				_341060251 obj44 = obj10;
				if (77 + -76 == 0)
				{
					goto IL_2ec4;
				}
				byte[] array23 = obj44._52341627;
				if (-50 + 50 == 0)
				{
					if (73 + -73 != 0)
					{
						goto IL_3fe5;
					}
					byte b2 = array23[0];
					if (-84 + 85 != 0)
					{
						if (-104 + 105 == 0)
						{
							goto IL_1f85;
						}
						int num90 = b2 & 0x40;
						if (-111 + 112 == 0)
						{
							goto IL_0a8e;
						}
						if (-31 + 32 == 0)
						{
							goto IL_0c15;
						}
						bool flag80 = num90 == 64;
						if (24 - 24 == 0)
						{
							if (true)
							{
								bool flag81 = !flag80;
								if (88 - 88 == 0)
								{
									flag2 = flag81;
									if (92 + -92 != 0)
									{
										goto IL_0cd4;
									}
									goto IL_1b66;
								}
								goto IL_04d7;
							}
							goto IL_266a;
						}
						goto IL_2f59;
					}
					goto IL_1d8f;
				}
				goto IL_1879;
				IL_116d:
				if (-58 - -59 == 0)
				{
					goto IL_0dbb;
				}
				goto IL_38d8;
				IL_0273:
				_341060251 obj45 = obj10;
				if (-33 + 33 != 0)
				{
					goto IL_23ea;
				}
				byte[] array24 = obj45._52341624;
				if (-6 - -6 != 0)
				{
					goto IL_0717;
				}
				if (-62 + 63 != 0)
				{
					bool flag82 = array24 == null;
					if (39 - 39 == 0)
					{
						flag2 = flag82;
						if (88 + -88 != 0)
						{
							goto IL_08f8;
						}
						goto IL_43dd;
					}
					goto IL_324b;
				}
				goto IL_0dcd;
				IL_4a74:
				bool flag83 = flag10;
				if (-71 + 72 != 0)
				{
					if (flag83)
					{
						goto IL_17c8;
					}
					if (105 + -104 == 0)
					{
						goto IL_00d6;
					}
					goto IL_1e08;
				}
				goto IL_0d43;
				IL_075f:
				bool flag84 = flag2;
				if (-96 - -96 != 0)
				{
					goto IL_0e28;
				}
				if (flag84)
				{
					goto IL_0421;
				}
				if (-16 - -17 == 0)
				{
					goto IL_06c0;
				}
				goto IL_43f4;
				IL_060f:
				Type[] array25 = array26;
				if (-113 - -113 == 0)
				{
					int num91 = num18;
					if (-91 + 92 == 0)
					{
						goto IL_0cd4;
					}
					Type obj46 = array25[num91];
					if (37 + -36 != 0)
					{
						type5 = obj46;
						if (-116 - -116 == 0)
						{
							goto IL_0e38;
						}
						goto IL_137e;
					}
					goto IL_0717;
				}
				goto IL_49f1;
				IL_0d43:
				int num92 = num8;
				if (-21 + 21 == 0)
				{
					if (-89 + 90 != 0)
					{
						int num93 = num92 + 1;
						if (27 + -26 == 0)
						{
							goto IL_1f1c;
						}
						num8 = num93;
						if (true)
						{
							goto IL_15b1;
						}
						goto IL_15eb;
					}
					goto IL_0af7;
				}
				goto IL_0ddd;
				IL_4fd3:
				Dictionary<int, int> dictionary19 = _52341615;
				if (52 + -51 == 0)
				{
					goto IL_047f;
				}
				int key14 = num56;
				if (-17 - -17 != 0)
				{
					goto IL_15b1;
				}
				if (-128 + -127 == 0)
				{
					goto IL_22b7;
				}
				dictionary19[key14] = 0;
				if (77 + -77 == 0)
				{
					if (9 - 9 == 0)
					{
						goto IL_5321;
					}
					goto IL_5439;
				}
				goto IL_266a;
				IL_49f1:
				if (93 + -93 == 0)
				{
					goto IL_1d2e;
				}
				goto IL_258b;
				IL_258b:
				if (-83 - -83 != 0)
				{
					goto IL_1b66;
				}
				Exception ex2 = new Exception("Internal error: null token in code");
				if (9 + -8 == 0)
				{
					goto IL_4fbe;
				}
				throw ex2;
				IL_0ddd:
				_341060251 obj47 = obj10;
				if (6 - 6 != 0)
				{
					goto IL_137e;
				}
				byte[] array27 = obj47._52341627;
				int num94;
				if (101 + -100 != 0)
				{
					if (true)
					{
						num94 = array27[1];
						if (116 - 115 == 0)
						{
							goto IL_2da9;
						}
						goto IL_195a;
					}
					goto IL_53cc;
				}
				goto IL_116d;
				IL_364f:
				int num95 = num4;
				if (-12 + 12 == 0)
				{
					bool flag85 = _52341607(num95);
					if (50 + -49 == 0)
					{
						goto IL_22b7;
					}
					flag2 = flag85;
					if (15 - 15 != 0)
					{
						goto IL_00d6;
					}
					goto IL_1994;
				}
				goto IL_04a1;
				IL_2bd6:
				string text8 = text;
				if (80 + -79 == 0)
				{
					goto IL_22b7;
				}
				if (17 - 16 != 0)
				{
					string text9 = text8 + "Params:";
					if (-101 - -101 != 0)
					{
						goto IL_258b;
					}
					text = text9;
					if (-85 + 85 != 0)
					{
						goto IL_1727;
					}
					goto IL_3cb5;
				}
				goto IL_009d;
				IL_1727:
				if (79 - 78 == 0)
				{
					goto IL_06c0;
				}
				goto IL_3c16;
				IL_137e:
				int num96 = num4;
				if (96 - 96 == 0)
				{
					bool flag86 = _52341607(num96);
					if (-63 - -63 == 0)
					{
						if (-56 + 56 != 0)
						{
							goto IL_4603;
						}
						bool flag87 = !flag86;
						if (73 - 72 == 0)
						{
							goto IL_0f4c;
						}
						flag2 = flag87;
						if (77 + -77 != 0)
						{
							goto IL_0ae6;
						}
						goto IL_32ba;
					}
					goto IL_2a5a;
				}
				goto IL_11c4;
				IL_5964:
				int num97 = num51;
				if (64 - 63 != 0)
				{
					_341060259 obj48 = obj12;
					if (-70 + 71 == 0)
					{
						goto IL_0bde;
					}
					int num98 = obj48._52341743;
					if (49 + -49 != 0)
					{
						goto IL_428f;
					}
					if (num97 != num98)
					{
						goto IL_0783;
					}
					if (-112 - -113 == 0)
					{
						goto IL_4806;
					}
					goto IL_584f;
				}
				goto IL_2c67;
				IL_1b66:
				bool flag88 = flag2;
				if (57 - 56 != 0)
				{
					if (flag88)
					{
						goto IL_4c03;
					}
					if (-(-1) == 0)
					{
						goto IL_2835;
					}
					goto IL_5439;
				}
				goto IL_3e68;
				IL_43f4:
				DynamicMethod dynamicMethod6 = dynamicMethod2;
				if (5 - 5 == 0)
				{
					if (-104 - -105 == 0)
					{
						goto IL_2da9;
					}
					dynamicMethod6.InitLocals = true;
					if (126 + -126 == 0)
					{
						goto IL_2d88;
					}
					goto IL_4398;
				}
				goto IL_2146;
				IL_52a4:
				flag2 = (byte)num44 != 0;
				if (-2 + 2 != 0)
				{
					goto IL_08e6;
				}
				goto IL_0f5e;
				IL_11c4:
				if (41 - 41 != 0)
				{
					goto IL_06ae;
				}
				_52341617 = false;
				if (-67 - -68 == 0)
				{
					goto IL_05d9;
				}
				goto IL_30fc;
				IL_1db1:
				if (-103 + 103 != 0)
				{
					goto IL_0bde;
				}
				goto IL_1a35;
				IL_06ae:
				_341060251 obj49 = obj10;
				if (61 - 61 != 0)
				{
					goto IL_216a;
				}
				byte[] array28 = obj49._52341627;
				if (-13 - -14 != 0)
				{
					if (-104 - -104 == 0)
					{
						bool flag89 = array28 == null;
						if (74 - 74 == 0)
						{
							flag2 = flag89;
							if (-59 + 59 == 0)
							{
								goto IL_08e6;
							}
							goto IL_0cd4;
						}
						goto IL_1c6f;
					}
					goto IL_3f07;
				}
				goto IL_1879;
				IL_0919:
				if (22 + -22 != 0)
				{
					goto IL_48ff;
				}
				_341060251 obj50 = obj10;
				if (-29 - -29 == 0)
				{
					byte[] array29 = obj50._52341627;
					if (-72 - -72 != 0)
					{
						goto IL_2d00;
					}
					IntPtr intPtr3 = (nint)array29.LongLength;
					if (60 - 59 != 0)
					{
						int num99 = (int)(nint)intPtr3;
						if (65 + -64 == 0)
						{
							goto IL_0783;
						}
						if (true)
						{
							if (num99 <= 0)
							{
								goto IL_03d8;
							}
							if (-38 + 39 == 0)
							{
								goto IL_075f;
							}
							goto IL_17da;
						}
						goto IL_57e1;
					}
					goto IL_08b2;
				}
				goto IL_0d0c;
				IL_425a:
				int num100 = num8;
				if (-102 - -102 == 0)
				{
					bool flag90 = flag10;
					if (39 - 39 != 0)
					{
						goto IL_02ce;
					}
					int num101;
					if (flag90)
					{
						num101 = 20;
						if (87 + -86 == 0)
						{
							goto IL_06d1;
						}
					}
					else
					{
						if (92 + -92 != 0)
						{
							goto IL_11b2;
						}
						num101 = 8;
						if (33 + -32 == 0)
						{
							goto IL_3463;
						}
					}
					int num102 = num100 + num101;
					if (-122 - -123 != 0)
					{
						byte[] array30 = array2;
						if (77 + -76 != 0)
						{
							int num103 = _52341602(num102, array30);
							if (-28 + 29 != 0)
							{
								num4 = num103;
								if (true)
								{
									goto IL_2146;
								}
								goto IL_2813;
							}
							goto IL_1270;
						}
						goto IL_1994;
					}
					goto IL_19cf;
				}
				goto IL_1c6f;
				IL_01d6:
				SignatureHelper localVarSigHelper = SignatureHelper.GetLocalVarSigHelper();
				if (8 + -8 != 0)
				{
					goto IL_3730;
				}
				_341060349 = localVarSigHelper;
				if (true)
				{
					goto IL_02ab;
				}
				goto IL_53cc;
				IL_2c67:
				Type[] array31;
				int num108;
				ParameterInfo[] array34;
				while (true)
				{
					array31 = array6;
					if (-78 - -78 != 0)
					{
						break;
					}
					int num104 = num8;
					if (-23 - -23 != 0)
					{
						goto IL_2da9;
					}
					Type[] array32 = array6;
					if (53 + -52 != 0)
					{
						IntPtr intPtr4 = (nint)array32.LongLength;
						if (-53 + 53 != 0)
						{
							goto IL_23ea;
						}
						int num105 = (int)(nint)intPtr4;
						if (53 + -52 != 0)
						{
							int num106 = num104 + num105;
							if (-91 - -92 != 0)
							{
								ParameterInfo[] array33 = array16;
								if (-35 + 36 == 0)
								{
									goto IL_175d;
								}
								IntPtr intPtr5 = (nint)array33.LongLength;
								if (-40 - -40 != 0)
								{
									goto IL_4dae;
								}
								int num107 = (int)(nint)intPtr5;
								if (true)
								{
									num108 = num106 - num107;
									if (109 + -109 == 0)
									{
										array34 = array16;
										if (81 - 80 == 0)
										{
											continue;
										}
										goto IL_12c9;
									}
									goto IL_3c05;
								}
								goto IL_3cb5;
							}
							goto IL_1fcd;
						}
						goto IL_4c03;
					}
					goto IL_0285;
				}
				goto IL_0919;
				IL_216a:
				if (true)
				{
					goto IL_0814;
				}
				goto IL_4806;
				IL_4806:
				if (36 + -36 != 0)
				{
					goto IL_0b95;
				}
				goto IL_0cbf;
				IL_0b95:
				bool flag91 = flag2;
				if (106 - 106 != 0)
				{
					goto IL_0ddd;
				}
				if (flag91)
				{
					goto IL_060f;
				}
				if (122 + -122 != 0)
				{
					goto IL_3c50;
				}
				goto IL_4d2b;
				IL_4fbe:
				if (109 - 108 == 0)
				{
					goto IL_1270;
				}
				Exception ex3 = new Exception("Internal error: null token resolved");
				if (116 - 116 != 0)
				{
					goto IL_03e9;
				}
				throw ex3;
				IL_3fc0:
				if (-97 - -97 == 0)
				{
					string name3 = _168978961.Name;
					if (64 - 63 == 0)
					{
						goto IL_06ae;
					}
					if (-95 + 95 == 0)
					{
						string name4 = name3 + "_";
						if (89 - 89 == 0)
						{
							Type returnType2 = type3;
							if (-87 + 87 != 0)
							{
								goto IL_0ae6;
							}
							Type[] parameterTypes2 = array6;
							if (-117 - -118 == 0)
							{
								goto IL_3b74;
							}
							Type owner = type2;
							if (-67 + 67 == 0)
							{
								if (25 + -25 != 0)
								{
									goto IL_175d;
								}
								DynamicMethod dynamicMethod7 = new DynamicMethod(name4, returnType2, parameterTypes2, owner, skipVisibility: true);
								if (35 + -35 == 0)
								{
									dynamicMethod2 = dynamicMethod7;
									if (true)
									{
										goto IL_069d;
									}
									goto IL_1b66;
								}
								goto IL_137e;
							}
							goto IL_05fd;
						}
						goto IL_3f07;
					}
					goto IL_428f;
				}
				goto IL_08e6;
				IL_3c50:
				_341060259 obj51 = obj12;
				if (-2 + 2 == 0)
				{
					int num109 = obj51._52341742;
					if (-78 - -79 == 0)
					{
						goto IL_4d2b;
					}
					if (-24 - -25 != 0)
					{
						int num110 = num109 & 0x100;
						if (-2 - -3 == 0)
						{
							goto IL_4c03;
						}
						if (-112 + 113 != 0)
						{
							if (num110 != 256)
							{
								goto IL_393f;
							}
							if (72 + -72 != 0)
							{
								goto IL_2f59;
							}
							_341060259 obj52 = obj12;
							if (-58 + 58 != 0)
							{
								goto IL_00d6;
							}
							int num111 = obj52._52341743;
							if (18 - 17 != 0)
							{
								Dictionary<int, int> dictionary20 = _52341615;
								if (84 + -84 == 0)
								{
									int key15 = num56;
									if (43 + -43 != 0)
									{
										goto IL_3f07;
									}
									int num112 = dictionary20[key15];
									if (41 + -40 != 0)
									{
										int num113 = num111 + num112;
										if (-111 - -111 != 0)
										{
											goto IL_0bde;
										}
										_341060259 obj53 = obj12;
										if (-15 + 16 != 0)
										{
											int num114 = obj53._52341745;
											if (-2 + 3 == 0)
											{
												goto IL_2146;
											}
											bool flag92 = num113 < num114;
											if (51 - 51 != 0)
											{
												goto IL_1093;
											}
											if (6 + -5 != 0)
											{
												num37 = ((!flag92) ? 1 : 0);
												if (-21 + 21 != 0)
												{
													goto IL_1fcd;
												}
												goto IL_4e43;
											}
											goto IL_39e0;
										}
										goto IL_1e60;
									}
									goto IL_04a1;
								}
								goto IL_2c67;
							}
							goto IL_4398;
						}
						goto IL_0a8e;
					}
					goto IL_1cb8;
				}
				goto IL_341b;
				IL_37ba:
				bool flag93 = flag2;
				if (109 + -108 == 0)
				{
					goto IL_2da9;
				}
				if (flag93)
				{
					goto IL_404a;
				}
				if (-73 + 73 != 0)
				{
					goto IL_2d00;
				}
				goto IL_406b;
				IL_0bde:
				if (50 - 50 != 0)
				{
					goto IL_2da9;
				}
				goto IL_3730;
				IL_404a:
				if (111 + -111 != 0)
				{
					goto IL_0dbb;
				}
				goto IL_3a57;
				IL_3730:
				_341060251 obj54 = obj10;
				if (-106 + 106 == 0)
				{
					byte[] array35 = obj54._52341627;
					if (34 - 34 != 0)
					{
						goto IL_4603;
					}
					IntPtr intPtr6 = (nint)array35.LongLength;
					if (-65 + 66 == 0)
					{
						goto IL_370a;
					}
					int num115 = (int)(nint)intPtr6;
					if (-3 + 4 == 0)
					{
						goto IL_024c;
					}
					byte[] array36 = new byte[num115];
					if (29 + -29 != 0)
					{
						goto IL_388b;
					}
					array2 = array36;
					if (62 + -61 == 0)
					{
						goto IL_2c67;
					}
					goto IL_39e0;
				}
				goto IL_48ff;
				IL_08e6:
				bool flag94 = flag2;
				if (-90 - -91 == 0)
				{
					goto IL_2da9;
				}
				if (!flag94)
				{
					if (-127 - -127 == 0)
					{
						goto IL_0bde;
					}
					goto IL_2835;
				}
				goto IL_407c;
				IL_407c:
				Dictionary<string, DynamicMethod> dictionary21 = _52341613;
				if (-24 + 25 == 0)
				{
					goto IL_1fcd;
				}
				string key16 = text;
				if (62 + -62 == 0)
				{
					DynamicMethod value4 = dynamicMethod2;
					if (-31 + 31 != 0)
					{
						goto IL_018f;
					}
					dictionary21[key16] = value4;
					if (-12 - -13 == 0)
					{
						goto IL_02ab;
					}
					goto IL_3fe5;
				}
				goto IL_49f1;
				IL_0e4a:
				if (117 - 117 == 0)
				{
					goto IL_0273;
				}
				goto IL_32ba;
				IL_4e66:
				if (13 - 13 == 0)
				{
					goto IL_0213;
				}
				goto IL_3730;
				IL_2146:
				int num116 = num4;
				if (82 - 82 != 0)
				{
					goto IL_30eb;
				}
				bool flag95 = _52341607(num116);
				if (-20 + 21 != 0)
				{
					flag2 = flag95;
					if (true)
					{
						goto IL_1aa7;
					}
					goto IL_2e44;
				}
				goto IL_066a;
				IL_3b74:
				bool flag96 = flag2;
				if (37 - 36 != 0)
				{
					if (!flag96)
					{
						if (true)
						{
							goto IL_14a6;
						}
						goto IL_3865;
					}
					goto IL_4398;
				}
				goto IL_15b1;
				IL_204d:
				if (-123 - -123 != 0)
				{
					goto IL_01a0;
				}
				goto IL_32cc;
				IL_0285:
				Type type8 = type2;
				if (-56 - -57 == 0)
				{
					goto IL_037b;
				}
				Type[] genericArguments2 = type8.GetGenericArguments();
				if (-113 - -114 == 0)
				{
					goto IL_0ae6;
				}
				array14 = genericArguments2;
				if (true)
				{
					goto IL_047f;
				}
				goto IL_3e68;
				IL_3865:
				_341060259 obj55 = obj12;
				if (22 - 22 == 0)
				{
					if (-43 - -43 != 0)
					{
						goto IL_2813;
					}
					int num117 = obj55._52341744;
					if (-58 - -58 == 0)
					{
						if (-84 + 84 != 0)
						{
							goto IL_45e1;
						}
						int num118 = num117 + 1;
						if (-52 - -53 != 0)
						{
							if (121 + -121 == 0)
							{
								num51 = num118;
								if (85 - 85 != 0)
								{
									goto IL_48ff;
								}
								obj55._52341744 = num118;
								if (10 + -10 != 0)
								{
									goto IL_10c8;
								}
								goto IL_5964;
							}
							goto IL_02ab;
						}
						goto IL_4fd3;
					}
					goto IL_57ab;
				}
				goto IL_2ad5;
				IL_13d0:
				if (-23 - -24 == 0)
				{
					goto IL_040f;
				}
				goto IL_0d0c;
				IL_0d0c:
				int num119 = num4;
				if (120 + -120 != 0)
				{
					goto IL_02ce;
				}
				DynamicILInfo dynamicILInfo7 = dynamicILInfo;
				if (-24 - -24 == 0)
				{
					if (81 - 80 == 0)
					{
						goto IL_175d;
					}
					Type type9 = type2;
					if (-60 + 60 != 0)
					{
						goto IL_1eaa;
					}
					int num120 = _52341597(num119, dynamicILInfo7, _168978961, type9);
					if (-19 + 19 != 0)
					{
						goto IL_03d8;
					}
					num4 = num120;
					if (-75 + 76 == 0)
					{
						goto IL_2da9;
					}
					goto IL_364f;
				}
				goto IL_4d2b;
				IL_1783:
				if (-32 - -32 != 0)
				{
					goto IL_15eb;
				}
				_341060259 obj56 = obj12;
				if (13 + -13 != 0)
				{
					goto IL_009d;
				}
				int num121 = obj56._52341741;
				if (94 + -93 == 0)
				{
					goto IL_407c;
				}
				if (13 - 12 != 0)
				{
					int num122;
					if (num121 == -1)
					{
						if (87 - 86 == 0)
						{
							goto IL_3f07;
						}
						num122 = (_52341617 ? 1 : 0);
						if (101 - 100 == 0)
						{
							goto IL_49f1;
						}
					}
					else
					{
						num122 = 0;
						if (-121 + 122 == 0)
						{
							goto IL_0826;
						}
					}
					flag2 = (byte)num122 != 0;
					if (-119 - -120 != 0)
					{
						bool flag97 = flag2;
						if (-14 - -14 == 0)
						{
							if (flag97)
							{
								goto IL_2801;
							}
							if (-21 - -21 != 0)
							{
								goto IL_5394;
							}
							if (66 + -66 != 0)
							{
								goto IL_43b9;
							}
							_341060259 obj57 = obj12;
							if (8 - 8 != 0)
							{
								goto IL_2da9;
							}
							int num123 = obj57._52341741;
							if (-35 - -35 == 0)
							{
								_341060266._52341823(num123);
								if (true)
								{
									if (125 + -124 == 0)
									{
										goto IL_18c1;
									}
									Dictionary<int, int> dictionary22 = _52341616;
									if (true)
									{
										if (0 + 1 != 0)
										{
											Dictionary<int, int> dictionary9 = dictionary22;
											if (116 + -115 == 0)
											{
												goto IL_2d00;
											}
											_341060259 obj58 = obj12;
											if (-124 + 125 == 0)
											{
												goto IL_45f3;
											}
											int num124 = obj58._52341741;
											if (75 + -74 == 0)
											{
												goto IL_0307;
											}
											if (46 - 46 != 0)
											{
												goto IL_1b9f;
											}
											num51 = num124;
											if (25 + -24 == 0)
											{
												goto IL_4fbe;
											}
											Dictionary<int, int> dictionary23 = dictionary9;
											if (-104 - -104 != 0)
											{
												goto IL_48ff;
											}
											int key17 = num51;
											if (112 + -112 != 0)
											{
												goto IL_05d9;
											}
											int num125 = dictionary23[key17];
											if (75 + -75 != 0)
											{
												goto IL_0ac3;
											}
											if (125 - 124 == 0)
											{
												goto IL_06f6;
											}
											int value5 = num125 + 1;
											if (-85 + 86 == 0)
											{
												goto IL_15b1;
											}
											dictionary22[num124] = value5;
											if (123 - 122 == 0)
											{
												goto IL_3730;
											}
											if (-90 + 90 == 0)
											{
												_341060259 obj59 = obj12;
												if (63 + -62 == 0)
												{
													goto IL_00d6;
												}
												int num126 = obj59._52341741;
												if (108 + -108 != 0)
												{
													goto IL_0421;
												}
												if (-3 - -3 == 0)
												{
													bool flag98 = num126 == -1;
													if (38 - 37 == 0)
													{
														goto IL_15b1;
													}
													if (-34 + 34 == 0)
													{
														bool flag99 = !flag98;
														if (-25 - -25 == 0)
														{
															flag2 = flag99;
															if (-5 + 6 == 0)
															{
																goto IL_00d6;
															}
															bool flag100 = flag2;
															if (41 + -41 != 0)
															{
																goto IL_1eaa;
															}
															if (!flag100)
															{
																if (110 + -109 == 0)
																{
																	goto IL_06ae;
																}
																if (-30 + 30 != 0)
																{
																	goto IL_03e9;
																}
																_52341617 = true;
																if (46 + -45 == 0)
																{
																	goto IL_13d0;
																}
															}
															if (-3 - -4 == 0)
															{
																goto IL_0e28;
															}
															goto IL_2801;
														}
														goto IL_2d88;
													}
												}
												goto IL_03d8;
											}
										}
										goto IL_3463;
									}
									goto IL_39ab;
								}
								goto IL_3c05;
							}
							goto IL_08b2;
						}
						goto IL_45e1;
					}
					goto IL_1fcd;
				}
				goto IL_2989;
				IL_0c4f:
				MethodBase methodBase5 = methodBase2;
				if (110 + -110 == 0)
				{
					MethodInfo methodInfo = (MethodInfo)methodBase5;
					if (6 - 5 == 0)
					{
						goto IL_2f59;
					}
					Type returnType3 = methodInfo.ReturnType;
					if (-6 + 6 == 0)
					{
						type3 = returnType3;
						if (true)
						{
							goto IL_00d6;
						}
						goto IL_55f7;
					}
					goto IL_428f;
				}
				goto IL_32cc;
				IL_341b:
				Type type10 = type2;
				if (-97 - -97 == 0)
				{
					bool isGenericType = type10.IsGenericType;
					if (22 + -22 != 0)
					{
						goto IL_14b8;
					}
					if (57 - 57 == 0)
					{
						num44 = ((!isGenericType) ? 1 : 0);
						if (-99 - -99 != 0)
						{
							goto IL_4311;
						}
						goto IL_52a4;
					}
					goto IL_0621;
				}
				goto IL_3f3d;
				IL_5394:
				bool flag101 = flag2;
				if (92 - 91 != 0)
				{
					if (flag101)
					{
						goto IL_04d7;
					}
					if (true)
					{
						goto IL_1419;
					}
					goto IL_1d9f;
				}
				goto IL_00d6;
				IL_30fc:
				if (98 - 97 == 0)
				{
					goto IL_1b9f;
				}
				goto IL_4871;
				IL_4311:
				bool flag102 = flag2;
				if (-26 - -26 == 0)
				{
					if (flag102)
					{
						goto IL_0cbf;
					}
					if (true)
					{
						goto IL_024c;
					}
					goto IL_1db1;
				}
				goto IL_1e08;
				IL_3f3d:
				if (-89 + 89 == 0)
				{
					Exception ex4 = new Exception("Internal error: null dynamic method generated!");
					if (-19 + 19 != 0)
					{
						goto IL_2ec4;
					}
					throw ex4;
				}
				goto IL_4603;
				IL_0826:
				int num127 = num4;
				if (83 - 82 == 0)
				{
					goto IL_0eb5;
				}
				bool flag103 = _52341607(num127);
				if (-102 + 103 != 0)
				{
					if (27 + -27 == 0)
					{
						bool flag104 = !flag103;
						if (-103 + 104 == 0)
						{
							goto IL_05fd;
						}
						flag2 = flag104;
						if (true)
						{
							goto IL_0faa;
						}
						goto IL_2da9;
					}
					goto IL_42c5;
				}
				goto IL_0433;
				IL_56c7:
				if (32 - 32 == 0)
				{
					int metadataToken = _168978961.MetadataToken;
					if (-63 + 64 == 0)
					{
						goto IL_01a0;
					}
					num36 = metadataToken;
					if (-60 - -61 != 0)
					{
						Dictionary<int, _341060259> dictionary24 = _52341614;
						if (-58 + 59 == 0)
						{
							goto IL_0c15;
						}
						int key18 = num36;
						if (37 - 36 != 0)
						{
							bool flag105 = dictionary24.ContainsKey(key18);
							if (9 + -8 == 0)
							{
								goto IL_0d43;
							}
							flag2 = flag105;
							if (56 - 56 == 0)
							{
								bool flag106 = flag2;
								if (93 + -93 == 0)
								{
									if (!flag106)
									{
										if (72 - 71 != 0)
										{
											if (-106 - -107 == 0)
											{
												goto IL_0783;
											}
											if (116 + -115 == 0)
											{
												goto IL_1093;
											}
											_341060266._52341840(_341060266._341060269._52341913);
											if (-37 - -37 == 0)
											{
												if (7 - 7 != 0)
												{
													goto IL_2bd6;
												}
												Assembly executingAssembly2 = Assembly.GetExecutingAssembly();
												if (-77 - -77 != 0)
												{
													goto IL_02ce;
												}
												MethodInfo entryPoint2 = executingAssembly2.EntryPoint;
												if (-60 + 61 == 0)
												{
													goto IL_04a1;
												}
												if (-46 - -47 == 0)
												{
													goto IL_0bde;
												}
												bool flag107 = (object)entryPoint2 == null;
												if (-11 - -12 == 0)
												{
													goto IL_19cf;
												}
												if (73 - 72 == 0)
												{
													goto IL_0cd4;
												}
												bool flag108 = !flag107;
												if (-102 + 103 == 0)
												{
													goto IL_30eb;
												}
												flag2 = flag108;
												if (10 + -9 == 0)
												{
													goto IL_1f1c;
												}
												bool flag109 = flag2;
												if (6 + -5 == 0)
												{
													goto IL_02ab;
												}
												if (flag109)
												{
													if (-71 + 71 == 0)
													{
														Environment.Exit(-1);
														if (70 - 69 != 0)
														{
															if (15 + -15 != 0)
															{
																goto IL_3463;
															}
															if (28 - 27 == 0)
															{
																goto IL_2c67;
															}
															goto IL_57f1;
														}
														goto IL_393f;
													}
													goto IL_2ad5;
												}
												if (78 - 77 == 0)
												{
													goto IL_0347;
												}
												if (-97 - -97 != 0)
												{
													goto IL_43f4;
												}
												Exception ex5 = new Exception("Dongle loading error");
												if (true)
												{
													throw ex5;
												}
											}
											goto IL_1aa7;
										}
										goto IL_0cd4;
									}
									goto IL_57f1;
								}
								goto IL_39ab;
							}
							goto IL_4c03;
						}
						goto IL_49f1;
					}
					goto IL_2d88;
				}
				goto IL_388b;
				IL_4603:
				Type type11 = type2;
				if (-75 - -76 != 0)
				{
					if ((object)type11 == null)
					{
						goto IL_1889;
					}
					if (-85 - -85 != 0)
					{
						goto IL_32ba;
					}
					goto IL_341b;
				}
				goto IL_30eb;
				IL_39ab:
				if (120 + -120 != 0)
				{
					goto IL_1727;
				}
				goto IL_425a;
				IL_2d88:
				if (true)
				{
					goto IL_0421;
				}
				goto IL_1727;
				IL_30eb:
				if (-45 + 46 == 0)
				{
					goto IL_1f85;
				}
				num8 = 0;
				if (-7 - -7 == 0)
				{
					goto IL_15b1;
				}
				goto IL_310c;
				IL_189a:
				_341060259 obj60 = obj12;
				if (102 + -102 != 0)
				{
					goto IL_060f;
				}
				int num128 = obj60._52341742;
				if (true)
				{
					if (37 - 36 == 0)
					{
						goto IL_1e60;
					}
					int num129 = num128 & 0x10000;
					if (-56 + 56 == 0)
					{
						if (0 + 0 != 0)
						{
							goto IL_3463;
						}
						bool flag110 = num129 == 65536;
						if (44 - 43 == 0)
						{
							goto IL_018f;
						}
						flag2 = flag110;
						if (-68 + 68 != 0)
						{
							goto IL_06ae;
						}
						bool flag111 = flag2;
						if (-34 + 34 != 0)
						{
							goto IL_2da9;
						}
						if (flag111)
						{
							goto IL_1eaa;
						}
						if (43 - 43 != 0)
						{
							goto IL_2f59;
						}
						if (49 - 49 == 0)
						{
							if (-97 - -97 == 0)
							{
								Type type12;
								if (_168978960 == null)
								{
									if (-98 - -99 == 0)
									{
										goto IL_266a;
									}
									type12 = _168978961.DeclaringType;
									if (-26 - -26 != 0)
									{
										goto IL_2e44;
									}
								}
								else
								{
									if (-125 + 125 != 0)
									{
										goto IL_0717;
									}
									if (-120 + 121 == 0)
									{
										goto IL_06f6;
									}
									type12 = _168978960.GetType();
									if (23 + -22 == 0)
									{
										goto IL_1270;
									}
								}
								type2 = type12;
								if (61 + -60 != 0)
								{
									Type type13 = type2;
									if (-83 + 83 != 0)
									{
										goto IL_00d6;
									}
									if (-35 - -35 != 0)
									{
										goto IL_15b1;
									}
									bool flag112 = (object)type13 == null;
									if (-72 + 72 != 0)
									{
										goto IL_2835;
									}
									if (109 + -109 != 0)
									{
										goto IL_0f4c;
									}
									bool flag113 = !flag112;
									if (-20 + 20 != 0)
									{
										goto IL_009d;
									}
									flag2 = flag113;
									if (76 + -76 != 0)
									{
										goto IL_425a;
									}
									bool flag114 = flag2;
									if (-57 + 58 == 0)
									{
										goto IL_342d;
									}
									if (!flag114)
									{
										if (79 - 78 != 0)
										{
											if (-37 + 38 == 0)
											{
												goto IL_4806;
											}
											Exception ex6 = new Exception("Internal error: null parent type!");
											if (14 + -14 == 0)
											{
												throw ex6;
											}
											goto IL_388b;
										}
										goto IL_06f6;
									}
									if (47 - 46 == 0)
									{
										goto IL_19cf;
									}
									methodBase2 = null;
									if (34 - 34 != 0)
									{
										goto IL_2c67;
									}
									Type type14 = type2;
									if (-22 + 22 == 0)
									{
										if (-29 + 30 == 0)
										{
											goto IL_1c6f;
										}
										bool flag115 = (object)type14 == null;
										if (25 - 25 != 0)
										{
											goto IL_10c8;
										}
										if (79 - 78 != 0)
										{
											bool flag116 = !flag115;
											if (53 + -53 != 0)
											{
												goto IL_11b2;
											}
											flag2 = flag116;
											if (119 - 118 != 0)
											{
												bool flag117 = flag2;
												if (-113 - -113 == 0)
												{
													if (!flag117)
													{
														if (-102 + 103 == 0)
														{
															goto IL_1bd9;
														}
														if (-99 + 100 == 0)
														{
															goto IL_1d9f;
														}
														RuntimeMethodHandle methodHandle = _168978961.MethodHandle;
														if (-48 + 49 == 0)
														{
															goto IL_17ec;
														}
														MethodBase methodFromHandle = MethodBase.GetMethodFromHandle(methodHandle);
														if (-95 - -96 == 0)
														{
															goto IL_0bde;
														}
														methodBase2 = methodFromHandle;
														if (-109 + 110 == 0)
														{
															goto IL_4ac4;
														}
													}
													else
													{
														if (-18 - -18 != 0)
														{
															goto IL_00d6;
														}
														RuntimeMethodHandle methodHandle2 = _168978961.MethodHandle;
														if (-0 != 0)
														{
															goto IL_43f4;
														}
														Type type15 = type2;
														if (-26 + 26 != 0)
														{
															goto IL_0f4c;
														}
														RuntimeTypeHandle typeHandle = type15.TypeHandle;
														if (36 + -36 != 0)
														{
															goto IL_1f85;
														}
														MethodBase methodFromHandle2 = MethodBase.GetMethodFromHandle(methodHandle2, typeHandle);
														if (119 - 119 != 0)
														{
															goto IL_17a5;
														}
														methodBase2 = methodFromHandle2;
														if (84 + -84 != 0)
														{
															goto IL_2f59;
														}
													}
													MethodBase methodBase6 = methodBase2;
													if (38 - 38 != 0)
													{
														goto IL_0faa;
													}
													Type declaringType = methodBase6.DeclaringType;
													if (68 + -68 == 0)
													{
														type2 = declaringType;
														if (39 + -39 != 0)
														{
															goto IL_3730;
														}
														if (25 + -25 == 0)
														{
															obj10 = null;
															if (3 - 2 == 0)
															{
																goto IL_22b7;
															}
															Dictionary<int, _341060251> dictionary25 = _52341612;
															if (6 - 5 != 0)
															{
																int key19 = num36;
																if (84 - 84 == 0)
																{
																	bool flag118 = dictionary25.ContainsKey(key19);
																	if (16 - 16 != 0)
																	{
																		goto IL_2813;
																	}
																	if (27 + -26 != 0)
																	{
																		bool flag119 = !flag118;
																		if (3 - 2 != 0)
																		{
																			flag2 = flag119;
																			if (-89 - -89 != 0)
																			{
																				goto IL_3c05;
																			}
																			bool flag120 = flag2;
																			if (-76 + 76 != 0)
																			{
																				goto IL_5964;
																			}
																			if (flag120)
																			{
																				if (-92 + 92 != 0)
																				{
																					goto IL_49f1;
																				}
																				_341060259 obj61 = obj12;
																				if (true)
																				{
																					int num130 = obj61._52341741;
																					if (true)
																					{
																						_341060259 obj62 = obj12;
																						if (105 - 105 == 0)
																						{
																							int num131 = obj62._52341742;
																							if (-36 - -36 != 0)
																							{
																								goto IL_364f;
																							}
																							if (-104 + 104 != 0)
																							{
																								goto IL_0783;
																							}
																							int num132 = num131 & 0x200000;
																							if (-7 + 7 != 0)
																							{
																								goto IL_0cd4;
																							}
																							if (-46 + 47 == 0)
																							{
																								goto IL_14b8;
																							}
																							bool flag121 = num132 == 0;
																							if (-108 + 108 != 0)
																							{
																								goto IL_2da9;
																							}
																							_341060266._341060269 obj63 = _52341589(num130, flag121);
																							if (-44 - -45 == 0)
																							{
																								goto IL_2989;
																							}
																							obj3 = obj63;
																							if (84 - 84 == 0)
																							{
																								_341060266._341060269 obj64 = obj3;
																								if (76 + -75 == 0)
																								{
																									goto IL_10c8;
																								}
																								if (-118 - -119 == 0)
																								{
																									goto IL_0285;
																								}
																								bool flag122 = obj64 == _341060266._341060269._52341908;
																								if (-10 + 11 != 0)
																								{
																									flag2 = flag122;
																									if (-86 - -86 != 0)
																									{
																										goto IL_4871;
																									}
																									bool flag123 = flag2;
																									if (-106 - -107 == 0)
																									{
																										goto IL_4e66;
																									}
																									if (flag123)
																									{
																										goto IL_0fe9;
																									}
																									if (81 + -81 == 0)
																									{
																										if (true)
																										{
																											goto IL_0bcc;
																										}
																										goto IL_1727;
																									}
																									goto IL_3865;
																								}
																								goto IL_1270;
																							}
																						}
																						goto IL_0d91;
																					}
																				}
																				goto IL_2da9;
																			}
																			if (-63 + 63 == 0)
																			{
																				if (22 - 21 != 0)
																				{
																					Dictionary<int, _341060251> dictionary26 = _52341612;
																					if (106 - 105 != 0)
																					{
																						int key20 = num36;
																						if (-100 - -101 == 0)
																						{
																							goto IL_14e0;
																						}
																						_341060251 obj65 = dictionary26[key20];
																						if (-92 - -93 != 0)
																						{
																							obj10 = obj65;
																							if (118 + -117 == 0)
																							{
																								goto IL_04a1;
																							}
																							if (-86 - -86 == 0)
																							{
																								goto IL_21a4;
																							}
																							goto IL_370a;
																						}
																						goto IL_024c;
																					}
																					goto IL_341b;
																				}
																				goto IL_0e28;
																			}
																			goto IL_060f;
																		}
																		goto IL_1b9f;
																	}
																	goto IL_1994;
																}
																goto IL_4ac4;
															}
															goto IL_2bd6;
														}
														goto IL_1d2e;
													}
													goto IL_0c4f;
												}
												goto IL_4dae;
											}
											goto IL_1727;
										}
										goto IL_1d9f;
									}
								}
								goto IL_0ddd;
							}
							goto IL_39ab;
						}
						goto IL_17a5;
					}
					goto IL_19cf;
				}
				goto IL_425a;
				IL_1f85:
				bool flag124 = flag2;
				if (68 + -68 == 0)
				{
					if (flag124)
					{
						goto IL_0273;
					}
					if (true)
					{
						goto IL_2ad5;
					}
					goto IL_324b;
				}
				goto IL_17da;
				IL_39e0:
				_341060251 obj66 = obj10;
				if (119 + -119 == 0)
				{
					byte[] array37 = obj66._52341627;
					if (-(-1) == 0)
					{
						goto IL_066a;
					}
					byte[] array38 = array2;
					if (true)
					{
						if (-15 - -16 == 0)
						{
							goto IL_266a;
						}
						array37.CopyTo(array38, 0);
						if (true)
						{
							goto IL_0919;
						}
						goto IL_1fcd;
					}
					goto IL_37f4;
				}
				goto IL_2835;
				IL_57e1:
				if (99 - 98 == 0)
				{
					goto IL_15b1;
				}
				goto IL_5c29;
				IL_17da:
				_341060251 obj67 = obj10;
				if (-86 - -86 != 0)
				{
					goto IL_14b8;
				}
				byte[] array39 = obj67._52341627;
				if (-68 - -68 == 0)
				{
					if (3 - 2 == 0)
					{
						goto IL_407c;
					}
					byte b3 = array39[0];
					if (121 + -121 != 0)
					{
						goto IL_06ae;
					}
					if (50 + -49 == 0)
					{
						goto IL_22b7;
					}
					int num133 = b3 & 0x3F;
					if (5 + -4 != 0)
					{
						if (13 - 13 != 0)
						{
							goto IL_5394;
						}
						bool flag125 = num133 == 1;
						if (-17 - -18 == 0)
						{
							goto IL_00d6;
						}
						if (45 + -45 == 0)
						{
							num3 = ((!flag125) ? 1 : 0);
							if (-96 + 97 != 0)
							{
								goto IL_383f;
							}
							goto IL_30fc;
						}
						goto IL_08b2;
					}
					goto IL_2d88;
				}
				goto IL_3c05;
				IL_3db1:
				_341060259 obj68 = obj12;
				if (118 - 117 != 0)
				{
					if (64 + -63 == 0)
					{
						goto IL_2d00;
					}
					int num134 = obj68._52341743;
					if (-119 + 120 == 0)
					{
						goto IL_11c4;
					}
					if (50 - 49 == 0)
					{
						goto IL_05d9;
					}
					int num135 = num134 + 1;
					if (106 + -106 != 0)
					{
						goto IL_075f;
					}
					obj68._52341743 = num135;
					if (63 - 62 != 0)
					{
						if (2 - 1 == 0)
						{
							goto IL_30eb;
						}
						goto IL_423a;
					}
				}
				goto IL_0e03;
				IL_43dd:
				bool flag126 = flag2;
				if (114 - 114 == 0)
				{
					if (flag126)
					{
						goto IL_1715;
					}
					if (-41 + 41 != 0)
					{
						goto IL_05d9;
					}
					if (119 - 119 != 0)
					{
						goto IL_009d;
					}
					goto IL_4ac4;
				}
				goto IL_137e;
				IL_202c:
				if (true)
				{
					goto IL_32cc;
				}
				goto IL_4ac4;
				IL_067b:
				if (107 - 106 == 0)
				{
					goto IL_4311;
				}
				goto IL_53cc;
				IL_53cc:
				_341060251 obj69 = obj10;
				if (true)
				{
					byte[] array40 = obj69._52341625;
					if (-120 - -120 == 0)
					{
						IntPtr intPtr7 = (nint)array40.LongLength;
						if (50 + -50 != 0)
						{
							goto IL_4b37;
						}
						int num136 = (int)(nint)intPtr7;
						if (-57 + 58 != 0)
						{
							byte[] array41 = new byte[num136];
							if (58 - 58 == 0)
							{
								array = array41;
								if (-87 - -87 == 0)
								{
									goto IL_04a1;
								}
								goto IL_43dd;
							}
							goto IL_0cbf;
						}
						goto IL_1d9f;
					}
					goto IL_1f1c;
				}
				goto IL_4c03;
				IL_4a99:
				_341060259 obj70 = obj12;
				int num142;
				if (109 - 109 == 0)
				{
					int num137 = obj70._52341742;
					if (103 - 102 == 0)
					{
						goto IL_324b;
					}
					if (69 - 68 == 0)
					{
						goto IL_0a8e;
					}
					int num138 = num137 & 0x200;
					if (-32 - -32 != 0)
					{
						goto IL_4b84;
					}
					if (-109 + 109 != 0)
					{
						goto IL_05fd;
					}
					if (num138 != 512)
					{
						if (-8 + 9 == 0)
						{
							goto IL_15b1;
						}
						_341060259 obj71 = obj12;
						if (-4 - -4 != 0)
						{
							goto IL_06ae;
						}
						int num139 = obj71._52341742;
						if (-46 + 46 != 0)
						{
							goto IL_15eb;
						}
						if (3 - 3 != 0)
						{
							goto IL_0ac3;
						}
						int num140 = num139 & 0x400;
						if (-102 - -103 == 0)
						{
							goto IL_040f;
						}
						if (94 + -94 != 0)
						{
							goto IL_2835;
						}
						if (num140 != 1024)
						{
							if (-49 - -50 != 0)
							{
								Dictionary<int, int> dictionary27 = _52341616;
								if (-51 - -51 != 0)
								{
									goto IL_49f1;
								}
								_341060259 obj72 = obj12;
								if (106 + -106 == 0)
								{
									int key21 = obj72._52341741;
									if (-63 + 64 == 0)
									{
										goto IL_0d0c;
									}
									int num141 = dictionary27[key21];
									if (73 + -72 != 0)
									{
										if (8 - 8 != 0)
										{
											goto IL_2a5a;
										}
										bool flag127 = num141 == 0;
										if (-114 - -114 == 0)
										{
											if (65 + -65 != 0)
											{
												goto IL_1fcd;
											}
											num142 = ((!flag127) ? 1 : 0);
											if (-96 - -96 == 0)
											{
												goto IL_4f85;
											}
											goto IL_5964;
										}
										goto IL_0433;
									}
									goto IL_0347;
								}
								goto IL_0e38;
							}
							goto IL_2146;
						}
					}
					num142 = 0;
					if (97 - 96 == 0)
					{
						goto IL_3865;
					}
					goto IL_4f85;
				}
				goto IL_03d8;
				IL_30db:
				if (-32 + 33 == 0)
				{
					goto IL_4580;
				}
				_341060259 obj73 = obj12;
				if (116 - 115 == 0)
				{
					goto IL_137e;
				}
				int num143 = obj73._52341741;
				if (4 - 4 == 0)
				{
					if (42 + -42 != 0)
					{
						goto IL_3c05;
					}
					bool flag128 = num143 == -1;
					if (32 - 31 != 0)
					{
						if (62 - 62 == 0)
						{
							bool flag129 = !flag128;
							if (36 + -35 == 0)
							{
								goto IL_4dae;
							}
							flag2 = flag129;
							if (-92 + 93 == 0)
							{
								goto IL_32ba;
							}
							goto IL_37ba;
						}
						goto IL_2989;
					}
					goto IL_1049;
				}
				goto IL_047f;
				IL_15b1:
				int num144 = num8;
				if (24 + -24 != 0)
				{
					goto IL_0dbb;
				}
				ParameterInfo[] array42 = array16;
				if (-6 + 7 != 0)
				{
					IntPtr intPtr8 = (nint)array42.LongLength;
					if (102 - 102 != 0)
					{
						goto IL_0307;
					}
					int num145 = (int)(nint)intPtr8;
					if (-11 + 12 == 0)
					{
						goto IL_584f;
					}
					bool flag130 = num144 < num145;
					if (-71 + 72 == 0)
					{
						goto IL_067b;
					}
					flag2 = flag130;
					if (-85 + 86 == 0)
					{
						goto IL_1727;
					}
					goto IL_23ea;
				}
				goto IL_17da;
				IL_11b2:
				bool flag131 = flag2;
				if (52 - 52 != 0)
				{
					goto IL_1d2e;
				}
				if (flag131)
				{
					goto IL_3c05;
				}
				if (-105 - -105 == 0)
				{
					goto IL_0af7;
				}
				goto IL_4dae;
				IL_14b8:
				_341060251 obj74 = obj10;
				if (93 - 93 != 0)
				{
					goto IL_342d;
				}
				int[] array43 = obj74._52341626;
				if (81 + -80 != 0)
				{
					array11 = array43;
					if (-29 - -29 != 0)
					{
						goto IL_2813;
					}
					goto IL_3f07;
				}
				goto IL_310c;
				IL_2801:
				_341060259 obj75 = obj12;
				if (127 + -126 == 0)
				{
					goto IL_0621;
				}
				if (-56 - -57 == 0)
				{
					goto IL_4b37;
				}
				int num146 = obj75._52341743;
				if (-111 - -112 != 0)
				{
					if (96 - 96 == 0)
					{
						int num147 = num146 + 1;
						if (-11 - -11 != 0)
						{
							goto IL_0c15;
						}
						obj75._52341743 = num147;
						if (-94 + 94 == 0)
						{
							if (true)
							{
								goto IL_202c;
							}
							goto IL_2d00;
						}
						goto IL_1e08;
					}
					goto IL_2e44;
				}
				goto IL_1715;
				IL_5439:
				if (-63 + 64 != 0)
				{
					flag10 = true;
					if (104 + -104 != 0)
					{
						goto IL_0814;
					}
					goto IL_4c03;
				}
				goto IL_0307;
				IL_342d:
				if (-117 + 118 != 0)
				{
					string name5 = _168978961.Name;
					if (27 - 26 == 0)
					{
						goto IL_388b;
					}
					if (-72 + 73 == 0)
					{
						goto IL_1857;
					}
					bool flag132 = name5 == ".cctor";
					if (-54 - -55 == 0)
					{
						goto IL_24cc;
					}
					if (-21 - -21 == 0)
					{
						num16 = ((!flag132) ? 1 : 0);
						if (-116 + 116 != 0)
						{
							goto IL_047f;
						}
						goto IL_50ac;
					}
					goto IL_02ab;
				}
				goto IL_3f3d;
				IL_1d9f:
				Type type16 = type2;
				if (-41 - -41 == 0)
				{
					if (69 + -69 != 0)
					{
						goto IL_18c1;
					}
					bool flag133 = (object)type16 == null;
					if (113 - 112 == 0)
					{
						goto IL_01d6;
					}
					if (119 + -119 == 0)
					{
						bool flag134 = !flag133;
						if (-32 - -33 == 0)
						{
							goto IL_0dcd;
						}
						flag2 = flag134;
						if (true)
						{
							goto IL_0d91;
						}
						goto IL_30fc;
					}
					goto IL_23ea;
				}
				goto IL_47a6;
				IL_38d8:
				if (6 - 6 != 0)
				{
					goto IL_03e9;
				}
				goto IL_1727;
				IL_47a6:
				_341060251 obj76 = obj10;
				if (41 + -41 == 0)
				{
					short num148 = obj76._52341622;
					if (19 - 19 == 0)
					{
						if (-94 + 95 == 0)
						{
							goto IL_1b9f;
						}
						int num149 = num148 & 0x10;
						if (124 + -123 == 0)
						{
							goto IL_4311;
						}
						if (true)
						{
							bool flag135 = num149 == 16;
							if (70 - 70 == 0)
							{
								if (true)
								{
									bool flag136 = !flag135;
									if (65 - 65 != 0)
									{
										goto IL_17c8;
									}
									flag2 = flag136;
									if (-24 + 24 == 0)
									{
										goto IL_075f;
									}
									goto IL_2bd6;
								}
								goto IL_32ba;
							}
							goto IL_08f8;
						}
						goto IL_55f7;
					}
					goto IL_19cf;
				}
				goto IL_49f1;
				IL_0d91:
				bool flag137 = flag2;
				if (-48 - -49 == 0)
				{
					goto IL_4b84;
				}
				if (flag137)
				{
					goto IL_3fc0;
				}
				if (81 + -81 == 0)
				{
					goto IL_24cc;
				}
				goto IL_4dae;
				IL_37f4:
				Dictionary<int, int> dictionary28 = dictionary2;
				if (-49 - -50 != 0)
				{
					int key22 = num43;
					if (21 + -20 == 0)
					{
						goto IL_1e60;
					}
					int value6 = num4;
					if (-69 + 69 == 0)
					{
						dictionary28.Add(key22, value6);
						if (true)
						{
							goto IL_0347;
						}
						goto IL_175d;
					}
					goto IL_2835;
				}
				goto IL_15b1;
				IL_388b:
				int num150 = num8;
				if (91 - 90 != 0)
				{
					int num151 = num152;
					if (39 + -39 == 0)
					{
						bool flag138 = num150 < num151;
						if (-26 - -27 == 0)
						{
							goto IL_0f4c;
						}
						flag2 = flag138;
						if (-16 - -17 == 0)
						{
							goto IL_0dbb;
						}
						goto IL_3b74;
					}
					goto IL_1aa7;
				}
				goto IL_2ec4;
				IL_1e08:
				int num153 = num8;
				if (55 - 55 != 0)
				{
					goto IL_3c05;
				}
				_341060251 obj77 = obj10;
				if (-124 + 124 == 0)
				{
					byte[] array44 = obj77._52341627;
					if (-8 - -8 == 0)
					{
						num9 = _52341604(num153, array44);
						if (57 - 56 == 0)
						{
							goto IL_3463;
						}
						goto IL_1c0f;
					}
					goto IL_30fc;
				}
				goto IL_0285;
				IL_1cb8:
				bool flag139 = flag2;
				if (-84 - -84 != 0)
				{
					goto IL_0783;
				}
				if (flag139)
				{
					goto IL_310c;
				}
				if (-95 - -95 != 0)
				{
					goto IL_0814;
				}
				goto IL_3f3d;
				IL_0bcc:
				_341060266._341060269 obj78 = obj3;
				if (80 + -79 == 0)
				{
					goto IL_2da9;
				}
				_341060266._52341840(obj78);
				if (15 + -15 != 0)
				{
					goto IL_2ec4;
				}
				if (124 + -124 == 0)
				{
					Assembly executingAssembly3 = Assembly.GetExecutingAssembly();
					if (-55 - -55 != 0)
					{
						goto IL_116d;
					}
					MethodInfo entryPoint3 = executingAssembly3.EntryPoint;
					if (48 + -48 != 0)
					{
						goto IL_0273;
					}
					if (-70 + 70 == 0)
					{
						bool flag140 = (object)entryPoint3 == null;
						if (117 + -117 == 0)
						{
							if (-115 - -116 != 0)
							{
								bool flag141 = !flag140;
								if (true)
								{
									flag2 = flag141;
									if (true)
									{
										bool flag142 = flag2;
										if (101 - 100 != 0)
										{
											if (!flag142)
											{
												if (-6 + 6 != 0)
												{
													goto IL_11c4;
												}
												if (117 - 117 == 0)
												{
													Exception ex7 = new Exception("Dongle initialization error");
													if (44 - 44 != 0)
													{
														goto IL_00d6;
													}
													throw ex7;
												}
												goto IL_2bd6;
											}
											if (-4 + 4 == 0)
											{
												Environment.Exit(-1);
												if (-117 - -118 == 0)
												{
													goto IL_1737;
												}
												goto IL_45f3;
											}
										}
										goto IL_07f0;
									}
									goto IL_0cd4;
								}
								goto IL_584f;
							}
							goto IL_0f5e;
						}
						goto IL_018f;
					}
					goto IL_1f85;
				}
				goto IL_19cf;
				IL_2ec4:
				while (-81 - -81 == 0)
				{
					num18 = 0;
					if (-31 - -31 != 0)
					{
						continue;
					}
					goto IL_2da9;
				}
				goto IL_428f;
				IL_0e28:
				if (-114 + 114 != 0)
				{
					goto IL_15b1;
				}
				goto IL_1f1c;
				IL_428f:
				if (-105 - -105 != 0)
				{
					goto IL_018f;
				}
				goto IL_1fcd;
				IL_018f:
				ParameterInfo[] array45 = array16;
				if (99 + -99 != 0)
				{
					goto IL_2ec4;
				}
				IntPtr intPtr9 = (nint)array45.LongLength;
				if (93 + -93 == 0)
				{
					int num154 = (int)(nint)intPtr9;
					if (109 - 109 != 0)
					{
						goto IL_0b95;
					}
					if (99 + -99 == 0)
					{
						int num155 = num154 + 1;
						if (54 + -54 != 0)
						{
							goto IL_1879;
						}
						Type[] array46 = new Type[num155];
						if (true)
						{
							array6 = array46;
							if (-34 + 35 == 0)
							{
								goto IL_0307;
							}
							goto IL_15eb;
						}
						goto IL_1aa7;
					}
					goto IL_0621;
				}
				goto IL_342d;
				IL_1715:
				DynamicILInfo dynamicILInfo8 = dynamicILInfo;
				if (23 - 23 == 0)
				{
					if (-12 - -13 == 0)
					{
						goto IL_1aa7;
					}
					byte[] array47 = new byte[2];
					if (88 + -88 == 0)
					{
						byte[] array48 = array47;
						if (45 - 44 == 0)
						{
							goto IL_0a8e;
						}
						if (-3 + 3 == 0)
						{
							if (28 - 28 != 0)
							{
								goto IL_2da9;
							}
							if (110 - 110 == 0)
							{
								array48[0] = 7;
								if (98 - 97 == 0)
								{
									goto IL_0717;
								}
								if (65 - 65 != 0)
								{
									goto IL_009d;
								}
								dynamicILInfo8.SetLocalSignature(array48);
								if (-99 - -99 != 0)
								{
									goto IL_1e60;
								}
								goto IL_4b37;
							}
							goto IL_15eb;
						}
						goto IL_060f;
					}
					goto IL_1d8f;
				}
				goto IL_2813;
				IL_0ac3:
				if (51 - 51 != 0)
				{
					goto IL_01a0;
				}
				goto IL_06f6;
				IL_06f6:
				if (12 - 12 == 0)
				{
					goto IL_01a0;
				}
				goto IL_53cc;
				IL_1049:
				bool flag143 = flag2;
				if (true)
				{
					if (flag143)
					{
						goto IL_03e9;
					}
					if (-89 + 89 == 0)
					{
						goto IL_1db1;
					}
					goto IL_342d;
				}
				goto IL_4fbe;
				IL_0421:
				_341060251 obj79 = obj10;
				if (23 - 22 == 0)
				{
					goto IL_43f4;
				}
				byte[] array49 = obj79._52341625;
				if (-62 - -62 == 0)
				{
					if (127 + -126 != 0)
					{
						bool flag144 = array49 == null;
						if (43 + -42 == 0)
						{
							goto IL_069d;
						}
						flag2 = flag144;
						if (47 - 47 == 0)
						{
							goto IL_06d1;
						}
						goto IL_2813;
					}
					goto IL_08e6;
				}
				goto IL_1419;
				IL_08b2:
				if (-58 + 59 == 0)
				{
					goto IL_14b8;
				}
				if (-95 + 95 == 0)
				{
					string text10 = num36.ToString("X");
					if (115 + -115 != 0)
					{
						goto IL_2c67;
					}
					if (80 - 79 != 0)
					{
						string text11 = text10 + ": ";
						if (true)
						{
							text = text11;
							if (true)
							{
								goto IL_02ce;
							}
							goto IL_10c8;
						}
						goto IL_11b2;
					}
					goto IL_0347;
				}
				goto IL_05fd;
				IL_0621:
				if (52 - 52 != 0)
				{
					goto IL_55f7;
				}
				_341060251 obj80 = obj10;
				if (28 + -27 != 0)
				{
					byte[] array50 = obj80._52341627;
					if (73 + -72 != 0)
					{
						num94 = _52341603(1, array50);
						if (8 - 8 == 0)
						{
							goto IL_195a;
						}
						goto IL_38d8;
					}
					goto IL_0cbf;
				}
				goto IL_2989;
				IL_0faa:
				bool flag145 = flag2;
				if (-86 - -86 == 0)
				{
					if (flag145)
					{
						goto IL_05fd;
					}
					if (true)
					{
						goto IL_258b;
					}
					goto IL_388b;
				}
				goto IL_2ec4;
				IL_4dae:
				if (true)
				{
					goto IL_1e60;
				}
				goto IL_2d00;
				IL_0ae6:
				Type[] array51 = array6;
				if (-31 + 32 == 0)
				{
					goto IL_0cd4;
				}
				array26 = array51;
				if (-59 - -59 != 0)
				{
					goto IL_0af7;
				}
				goto IL_2ec4;
				IL_195a:
				num152 = num94;
				if (-69 - -69 == 0)
				{
					goto IL_324b;
				}
				goto IL_37f4;
				IL_2989:
				if (-23 + 24 == 0)
				{
					goto IL_266a;
				}
				goto IL_3865;
				IL_266a:
				if (121 - 121 == 0)
				{
					if (21 + -20 == 0)
					{
						goto IL_2da9;
					}
					string name6 = _168978961.Name;
					if (110 + -109 == 0)
					{
						goto IL_2e44;
					}
					ArgumentException ex8 = new ArgumentException("Invalid method", name6);
					if (2 + -1 == 0)
					{
						goto IL_0f82;
					}
					throw ex8;
				}
				goto IL_0dbb;
				IL_32ba:
				bool flag146 = flag2;
				if (-90 + 90 != 0)
				{
					goto IL_1879;
				}
				if (flag146)
				{
					goto IL_2813;
				}
				if (120 + -119 == 0)
				{
					goto IL_1270;
				}
				goto IL_4fbe;
				IL_1857:
				if (true)
				{
					goto IL_175d;
				}
				goto IL_425a;
				IL_1a35:
				byte[] array52 = array;
				if (9 - 9 == 0)
				{
					if (-51 + 52 == 0)
					{
						goto IL_0c15;
					}
					bool flag147 = array52 == null;
					if (-60 - -60 == 0)
					{
						flag2 = flag147;
						if (-21 + 22 == 0)
						{
							goto IL_137e;
						}
						goto IL_1f85;
					}
					goto IL_216a;
				}
				goto IL_06ae;
				IL_4b84:
				bool flag148 = flag2;
				if (62 - 61 == 0)
				{
					goto IL_15b1;
				}
				if (flag148)
				{
					goto IL_30fc;
				}
				if (17 - 17 == 0)
				{
					goto IL_11c4;
				}
				goto IL_428f;
				IL_0dbb:
				string text12 = text;
				if (98 + -97 == 0)
				{
					goto IL_02ce;
				}
				if (66 + -66 == 0)
				{
					Type type17 = type2;
					if (50 + -49 != 0)
					{
						string text13 = type17.ToString();
						if (-89 + 90 == 0)
						{
							goto IL_14a6;
						}
						if (-95 + 95 != 0)
						{
							goto IL_39ab;
						}
						string text14 = text12 + "Owner: " + text13 + ", ";
						if (-113 + 114 != 0)
						{
							text = text14;
							if (true)
							{
								goto IL_0f4c;
							}
							goto IL_17c8;
						}
						goto IL_0ac3;
					}
					goto IL_06ae;
				}
				goto IL_0e4a;
				IL_05d9:
				if (-16 + 16 != 0)
				{
					goto IL_0c4f;
				}
				bool isConstructor2 = _168978961.IsConstructor;
				if (-33 + 34 == 0)
				{
					goto IL_30db;
				}
				if (isConstructor2)
				{
					goto IL_2f59;
				}
				if (74 - 73 == 0)
				{
					goto IL_19cf;
				}
				goto IL_342d;
				IL_4f85:
				flag2 = (byte)num142 != 0;
				if (-105 + 105 == 0)
				{
					bool flag149 = flag2;
					if (78 - 78 != 0)
					{
						goto IL_01a0;
					}
					if (flag149)
					{
						goto IL_423a;
					}
					if (12 - 12 != 0)
					{
						goto IL_0ac3;
					}
					if (2 + -2 == 0)
					{
						_341060259 obj81 = obj12;
						if (59 - 59 != 0)
						{
							goto IL_02ce;
						}
						int num156 = obj81._52341742;
						if (86 - 86 == 0)
						{
							if (-53 - -53 != 0)
							{
								goto IL_258b;
							}
							int num157 = num156 & 0x200000;
							if (-33 + 33 != 0)
							{
								goto IL_069d;
							}
							if (45 - 45 == 0)
							{
								bool flag150 = num157 == 0;
								if (-76 + 77 == 0)
								{
									goto IL_3f07;
								}
								if (-88 + 88 != 0)
								{
									goto IL_30fc;
								}
								bool flag151 = !flag150;
								if (-97 - -97 == 0)
								{
									flag2 = flag151;
									if (42 + -41 == 0)
									{
										goto IL_060f;
									}
									bool flag152 = flag2;
									if (-60 + 61 == 0)
									{
										goto IL_15eb;
									}
									if (flag152)
									{
										goto IL_3db1;
									}
									if (88 - 88 != 0)
									{
										goto IL_23ea;
									}
									if (85 + -84 == 0)
									{
										goto IL_1994;
									}
									_341060259 obj82 = obj12;
									if (-18 - -18 == 0)
									{
										int num158 = obj82._52341741;
										if (5 - 4 == 0)
										{
											goto IL_37f4;
										}
										if (-122 + 122 != 0)
										{
											goto IL_4b37;
										}
										int num159;
										if (num158 != -1)
										{
											num159 = 0;
											if (-126 - -126 != 0)
											{
												goto IL_024c;
											}
										}
										else
										{
											if (-41 - -42 == 0)
											{
												goto IL_2146;
											}
											num159 = (_52341617 ? 1 : 0);
											if (-33 + 34 == 0)
											{
												goto IL_0e28;
											}
										}
										flag2 = (byte)num159 != 0;
										if (-11 + 11 == 0)
										{
											bool flag153 = flag2;
											if (-92 + 92 != 0)
											{
												goto IL_18c1;
											}
											if (flag153)
											{
												goto IL_3da1;
											}
											if (-34 + 34 == 0)
											{
												if (-34 - -34 != 0)
												{
													goto IL_0bde;
												}
												_341060259 obj83 = obj12;
												if (48 - 47 == 0)
												{
													goto IL_0273;
												}
												int num160 = obj83._52341741;
												if (103 - 103 != 0)
												{
													goto IL_342d;
												}
												_341060266._52341823(num160);
												if (-124 - -125 != 0)
												{
													if (3 + -2 == 0)
													{
														goto IL_0307;
													}
													Dictionary<int, int> dictionary29 = _52341616;
													if (true)
													{
														if (115 + -114 != 0)
														{
															Dictionary<int, int> dictionary9 = dictionary29;
															if (113 + -113 != 0)
															{
																goto IL_370a;
															}
															_341060259 obj84 = obj12;
															if (4 + -3 == 0)
															{
																goto IL_0b95;
															}
															int num161 = obj84._52341741;
															if (-72 + 73 == 0)
															{
																goto IL_1b66;
															}
															if (36 - 35 == 0)
															{
																goto IL_4b84;
															}
															num51 = num161;
															if (25 + -24 == 0)
															{
																goto IL_30eb;
															}
															Dictionary<int, int> dictionary30 = dictionary9;
															if (121 + -120 == 0)
															{
																goto IL_49f1;
															}
															int key23 = num51;
															if (-96 + 97 == 0)
															{
																goto IL_0717;
															}
															int num162 = dictionary30[key23];
															if (18 - 17 == 0)
															{
																goto IL_018f;
															}
															if (3 + -3 != 0)
															{
																goto IL_1093;
															}
															int value7 = num162 + 1;
															if (42 + -42 != 0)
															{
																goto IL_1db1;
															}
															dictionary29[num161] = value7;
															if (-104 + 105 == 0)
															{
																goto IL_0dcd;
															}
															if (-96 + 96 != 0)
															{
																goto IL_1a35;
															}
															_341060259 obj85 = obj12;
															if (66 + -66 == 0)
															{
																int num163 = obj85._52341741;
																if (-84 + 85 == 0)
																{
																	goto IL_23ea;
																}
																if (-75 + 75 != 0)
																{
																	goto IL_1715;
																}
																bool flag154 = num163 == -1;
																if (-24 + 24 != 0)
																{
																	goto IL_0ae6;
																}
																if (107 - 107 != 0)
																{
																	goto IL_0e28;
																}
																bool flag155 = !flag154;
																if (-10 + 10 != 0)
																{
																	goto IL_11b2;
																}
																flag2 = flag155;
																if (-18 + 18 != 0)
																{
																	goto IL_4311;
																}
																bool flag156 = flag2;
																if (-53 + 53 != 0)
																{
																	goto IL_1aa7;
																}
																if (!flag156)
																{
																	if (38 - 37 == 0)
																	{
																		goto IL_0cd4;
																	}
																	if (-15 - -15 != 0)
																	{
																		goto IL_0d43;
																	}
																	_52341617 = true;
																	if (-55 + 56 == 0)
																	{
																		goto IL_5394;
																	}
																}
																if (-62 - -62 == 0)
																{
																	goto IL_3da1;
																}
															}
														}
														goto IL_009d;
													}
													goto IL_5964;
												}
												goto IL_2f59;
											}
											goto IL_02ab;
										}
										goto IL_08f8;
									}
								}
								goto IL_2e44;
							}
							goto IL_03d8;
						}
						goto IL_4a74;
					}
					goto IL_1419;
				}
				goto IL_2f59;
				IL_3da1:
				if (true)
				{
					goto IL_3db1;
				}
				goto IL_3e68;
				IL_2ad5:
				if (98 - 98 == 0)
				{
					goto IL_0225;
				}
				goto IL_0c4f;
				IL_2d00:
				Type type18 = type2;
				if (93 - 93 == 0)
				{
					if (29 + -28 == 0)
					{
						goto IL_0919;
					}
					bool flag157 = (object)type18 == null;
					if (-85 - -85 != 0)
					{
						goto IL_370a;
					}
					flag2 = flag157;
					if (10 - 10 != 0)
					{
						goto IL_05d9;
					}
					goto IL_0cd4;
				}
				goto IL_216a;
				IL_57f1:
				Dictionary<int, _341060259> dictionary31 = _52341614;
				if (-58 - -58 == 0)
				{
					int key24 = num36;
					if (92 - 92 != 0)
					{
						goto IL_05fd;
					}
					_341060259 obj86 = dictionary31[key24];
					if (93 + -92 != 0)
					{
						obj12 = obj86;
						if (20 - 20 != 0)
						{
							goto IL_49f1;
						}
						if (3 + -2 == 0)
						{
							goto IL_266a;
						}
						Type declaringType2 = _168978961.DeclaringType;
						if (21 - 20 == 0)
						{
							goto IL_1d9f;
						}
						int metadataToken2 = declaringType2.MetadataToken;
						if (-76 + 76 != 0)
						{
							goto IL_00d6;
						}
						num56 = metadataToken2;
						if (-30 + 30 != 0)
						{
							goto IL_1889;
						}
						Dictionary<int, int> dictionary32 = _52341615;
						if (-78 - -79 == 0)
						{
							goto IL_3c05;
						}
						int key25 = num56;
						if (-73 + 74 == 0)
						{
							goto IL_0814;
						}
						bool flag158 = dictionary32.ContainsKey(key25);
						if (-124 + 125 == 0)
						{
							goto IL_47a6;
						}
						flag2 = flag158;
						if (-122 + 122 != 0)
						{
							goto IL_15b1;
						}
						bool flag159 = flag2;
						if (101 + -101 == 0)
						{
							if (!flag159)
							{
								if (-47 + 47 != 0)
								{
									goto IL_08b2;
								}
								goto IL_4fd3;
							}
							goto IL_5321;
						}
					}
					goto IL_06ae;
				}
				goto IL_060f;
				IL_02ce:
				string text15 = text;
				if (46 - 46 != 0)
				{
					goto IL_2da9;
				}
				if (93 + -92 == 0)
				{
					goto IL_2bd6;
				}
				string text16 = _168978961.ToString();
				if (-24 - -25 != 0)
				{
					if (-26 - -26 != 0)
					{
						goto IL_0826;
					}
					string text17 = text15 + text16 + ", ";
					if (true)
					{
						text = text17;
						if (-116 + 116 == 0)
						{
						}
						goto IL_2d00;
					}
					goto IL_342d;
				}
				goto IL_2e44;
				IL_0225:
				DynamicILInfo dynamicILInfo9 = dynamicILInfo;
				if (-101 + 102 == 0)
				{
					goto IL_0717;
				}
				byte[] code = array;
				if (-58 + 59 == 0)
				{
					goto IL_48ff;
				}
				_341060251 obj87 = obj10;
				if (87 - 86 == 0)
				{
					goto IL_310c;
				}
				short maxStackSize = obj87._52341623;
				if (77 - 76 == 0)
				{
					goto IL_2bd6;
				}
				dynamicILInfo9.SetCode(code, maxStackSize);
				if (-81 + 81 != 0)
				{
					goto IL_0cbf;
				}
				goto IL_1bd9;
				IL_1fcd:
				Dictionary<int, int> dictionary33 = new Dictionary<int, int>();
				if (79 - 79 == 0)
				{
					dictionary2 = dictionary33;
					if (87 + -86 == 0)
					{
						goto IL_45e1;
					}
					goto IL_4828;
				}
				goto IL_11b2;
				IL_48ff:
				bool flag160 = flag2;
				if (40 - 39 != 0)
				{
					if (flag160)
					{
						goto IL_1857;
					}
					if (-31 - -31 != 0)
					{
						goto IL_17c8;
					}
					goto IL_4dae;
				}
				goto IL_370a;
				IL_0f5e:
				bool flag161 = flag2;
				if (49 - 49 != 0)
				{
					goto IL_0af7;
				}
				if (flag161)
				{
					goto IL_047f;
				}
				if (true)
				{
					goto IL_0285;
				}
				goto IL_05d9;
				IL_406b:
				if (-89 - -89 != 0)
				{
					goto IL_49f1;
				}
				_52341617 = true;
				if (28 + -28 != 0)
				{
					goto IL_1cb8;
				}
				goto IL_404a;
				IL_2da9:
				int num164 = num18;
				if (100 - 99 == 0)
				{
					goto IL_1aa7;
				}
				Type[] array53 = array26;
				if (-49 + 49 == 0)
				{
					IntPtr intPtr10 = (nint)array53.LongLength;
					if (106 - 106 != 0)
					{
						goto IL_48ff;
					}
					int num165 = (int)(nint)intPtr10;
					if (117 - 116 != 0)
					{
						bool flag162 = num164 < num165;
						if (117 + -117 == 0)
						{
							flag2 = flag162;
							if (-102 + 102 == 0)
							{
								goto IL_0b95;
							}
							goto IL_4828;
						}
						goto IL_075f;
					}
					goto IL_2126;
				}
				goto IL_0347;
				IL_069d:
				DynamicMethod dynamicMethod8 = dynamicMethod2;
				if (-78 - -79 != 0)
				{
					DynamicILInfo dynamicILInfo10 = dynamicMethod8.GetDynamicILInfo();
					if (22 + -21 == 0)
					{
						goto IL_0919;
					}
					dynamicILInfo = dynamicILInfo10;
					if (-31 - -31 != 0)
					{
						goto IL_0e4a;
					}
					goto IL_47a6;
				}
				goto IL_388b;
				IL_0dcd:
				if (103 - 103 != 0)
				{
					goto IL_069d;
				}
				goto IL_137e;
				IL_12c9:
				int num166 = num8;
				if (12 + -12 == 0)
				{
					ParameterInfo obj88 = array34[num166];
					if (-21 - -22 == 0)
					{
						goto IL_0c4f;
					}
					Type parameterType = obj88.ParameterType;
					if (47 + -46 == 0)
					{
						goto IL_39ab;
					}
					array31[num108] = parameterType;
					if (-112 + 112 == 0)
					{
						goto IL_0d43;
					}
					goto IL_43b9;
				}
				goto IL_3fc0;
				IL_4b37:
				if (62 + -62 == 0)
				{
					goto IL_06ae;
				}
				goto IL_15b1;
				IL_370a:
				if (3 + -3 == 0)
				{
					goto IL_137e;
				}
				goto IL_1737;
				IL_1aa7:
				bool flag163 = flag2;
				if (122 + -122 != 0)
				{
					goto IL_0eb5;
				}
				if (!flag163)
				{
					if (true)
					{
						goto IL_13d0;
					}
					goto IL_1419;
				}
				goto IL_38d8;
				end_IL_0084:;
			}
			finally
			{
				Monitor.Exit(obj2);
			}
			DynamicMethod dynamicMethod9 = dynamicMethod2;
			if (-78 - -78 == 0)
			{
				dynamicMethod10 = dynamicMethod9;
				if (true)
				{
				}
			}
			DynamicMethod result;
			do
			{
				result = dynamicMethod10;
			}
			while (-70 - -70 != 0);
			return result;
		}
		goto IL_0062;
		IL_0062:
		while (15 - 14 == 0)
		{
		}
		dynamicMethod2 = null;
		if (true)
		{
		}
		goto IL_0017;
	}

	private static int _52341597(int _18197140, DynamicILInfo _18197141, MethodBase _18197142, Type _18197143)
	{
		if (108 + -107 == 0)
		{
			goto IL_0fc8;
		}
		int num = default;
		Module module = default;
		ModuleHandle moduleHandle2 = default;
		Type[] array = default;
		Type[] array2 = default;
		RuntimeTypeHandle[] array3 = default;
		RuntimeTypeHandle[] array4 = default;
		int num2;
		if (-63 + 64 != 0)
		{
			num = 0;
			if (43 + -43 != 0)
			{
				goto IL_1491;
			}
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			if (34 + -34 == 0)
			{
				Module[] modules = executingAssembly.GetModules();
				if (true)
				{
					if (-25 - -26 == 0)
					{
						goto IL_0803;
					}
					Module obj = modules[0];
					if (true)
					{
						module = obj;
						if (34 - 34 == 0)
						{
							Module module2 = module;
							if (42 + -41 == 0)
							{
								goto IL_005a;
							}
							ModuleHandle moduleHandle = module2.ModuleHandle;
							if (93 - 93 != 0)
							{
								goto IL_0bba;
							}
							moduleHandle2 = moduleHandle;
							if (-77 - -77 != 0)
							{
								goto IL_00a5;
							}
							if (45 - 44 == 0)
							{
								goto IL_1a43;
							}
							array = null;
							if (127 + -126 == 0)
							{
								goto IL_1443;
							}
							if (3 + -3 != 0)
							{
								goto IL_0314;
							}
							array2 = null;
							if (-77 + 77 != 0)
							{
								goto IL_045d;
							}
							if (-102 - -103 == 0)
							{
								goto IL_1491;
							}
							array3 = null;
							if (44 - 44 != 0)
							{
								goto IL_0d87;
							}
							if (-64 + 65 != 0)
							{
								array4 = null;
								if (105 - 104 != 0)
								{
									if (-56 + 57 == 0)
									{
										goto IL_1443;
									}
									if ((object)_18197143 == null)
									{
										num2 = 1;
										if (-10 - -10 != 0)
										{
											goto IL_0997;
										}
										goto IL_1898;
									}
									if (36 - 36 == 0)
									{
										if (51 + -51 == 0)
										{
											bool isGenericType = _18197143.IsGenericType;
											if (true)
											{
												if (-61 + 62 != 0)
												{
													num2 = ((!isGenericType) ? 1 : 0);
													if (-69 + 69 != 0)
													{
														goto IL_18e0;
													}
													goto IL_1898;
												}
												goto IL_14d7;
											}
											goto IL_19fa;
										}
									}
									goto IL_01b1;
								}
							}
						}
					}
				}
				goto IL_0fc8;
			}
		}
		goto IL_06d9;
		IL_121d:
		int num3 = 1;
		if (-60 - -60 == 0)
		{
			goto IL_04ed;
		}
		goto IL_06d9;
		IL_16c6:
		RuntimeMethodHandle runtimeMethodHandle = default;
		MemberInfo memberInfo2 = default;
		if (18 - 18 == 0)
		{
			RuntimeMethodHandle method = runtimeMethodHandle;
			if (-101 - -102 != 0)
			{
				MemberInfo memberInfo = memberInfo2;
				if (true)
				{
					Type declaringType = memberInfo.DeclaringType;
					if (119 - 119 == 0)
					{
						RuntimeTypeHandle typeHandle = declaringType.TypeHandle;
						if (-64 + 65 == 0)
						{
							goto IL_10b1;
						}
						int tokenFor = _18197141.GetTokenFor(method, typeHandle);
						if (65 - 65 != 0)
						{
							goto IL_0fc8;
						}
						num = tokenFor;
						if (8 - 8 != 0)
						{
							goto IL_04c7;
						}
						goto IL_00a5;
					}
					goto IL_03fa;
				}
				goto IL_1754;
			}
			goto IL_05ce;
		}
		goto IL_06c7;
		IL_160e:
		MemberInfo memberInfo3 = memberInfo2;
		if (true)
		{
			Type declaringType2 = memberInfo3.DeclaringType;
			if (103 + -102 == 0)
			{
				goto IL_062e;
			}
			if ((object)declaringType2 == null)
			{
				goto IL_0b98;
			}
			if (true)
			{
				goto IL_0b86;
			}
		}
		goto IL_0fc8;
		IL_0a61:
		if (9 + -8 == 0)
		{
			goto IL_1321;
		}
		if (93 - 92 == 0)
		{
			goto IL_0679;
		}
		int fieldToken = _18197140;
		if (-7 + 8 == 0)
		{
			goto IL_0803;
		}
		RuntimeTypeHandle[] typeInstantiationContext = array3;
		if (54 + -53 != 0)
		{
			RuntimeTypeHandle[] methodInstantiationContext = array4;
			if (-127 - -127 != 0)
			{
				goto IL_1a1d;
			}
			RuntimeFieldHandle field = moduleHandle2.ResolveFieldHandle(fieldToken, typeInstantiationContext, methodInstantiationContext);
			if (46 - 45 != 0)
			{
				int tokenFor2 = _18197141.GetTokenFor(field);
				if (-89 + 89 == 0)
				{
					num = tokenFor2;
					if (-96 + 97 == 0)
					{
						goto IL_0eba;
					}
				}
				goto IL_0fc8;
			}
		}
		goto IL_03e4;
		IL_0c0a:
		MemberInfo memberInfo4 = memberInfo2;
		bool flag2 = default;
		if (83 + -83 == 0)
		{
			Type declaringType3 = memberInfo4.DeclaringType;
			if (-83 + 83 != 0)
			{
				goto IL_040b;
			}
			if (-71 - -71 != 0)
			{
				goto IL_160e;
			}
			bool flag = (object)declaringType3 == null;
			if (35 - 35 != 0)
			{
				goto IL_05ce;
			}
			flag2 = flag;
			if (true)
			{
				goto IL_1321;
			}
		}
		goto IL_1a43;
		IL_0211:
		int num4;
		flag2 = (byte)num4 != 0;
		if (8 + -7 == 0)
		{
			goto IL_0679;
		}
		goto IL_0997;
		IL_03e4:
		num4 = 1;
		if (-95 - -95 == 0)
		{
			goto IL_0211;
		}
		goto IL_0c0a;
		IL_0b98:
		int num5 = 1;
		if (35 + -35 != 0)
		{
			goto IL_00a5;
		}
		goto IL_02b3;
		IL_19fa:
		bool flag3 = flag2;
		if (true)
		{
			if (flag3)
			{
				goto IL_0eba;
			}
			if (-109 - -109 == 0)
			{
				goto IL_0bba;
			}
			goto IL_0fc8;
		}
		goto IL_160e;
		IL_1027:
		if (106 - 106 == 0)
		{
			goto IL_0679;
		}
		goto IL_0fc8;
		IL_0803:
		MethodBase methodBase2 = default;
		MethodBase methodBase = methodBase2;
		if (83 - 82 == 0)
		{
			goto IL_19fa;
		}
		Type declaringType4 = methodBase.DeclaringType;
		if (38 - 38 == 0)
		{
			bool isGenericType2 = declaringType4.IsGenericType;
			if (true)
			{
				if (-24 + 25 == 0)
				{
					goto IL_0fc8;
				}
				num4 = ((!isGenericType2) ? 1 : 0);
				if (true)
				{
					goto IL_0211;
				}
				goto IL_03fa;
			}
			goto IL_1321;
		}
		goto IL_1027;
		IL_01d2:
		if (101 + -101 != 0)
		{
			goto IL_0803;
		}
		RuntimeMethodHandle method2 = runtimeMethodHandle;
		if (-28 - -28 == 0)
		{
			if (39 - 39 == 0)
			{
				RuntimeTypeHandle typeHandle2 = _18197143.TypeHandle;
				if (112 - 111 != 0)
				{
					int tokenFor3 = _18197141.GetTokenFor(method2, typeHandle2);
					if (77 + -76 == 0)
					{
						goto IL_0679;
					}
					num = tokenFor3;
					if (-26 + 26 == 0)
					{
						goto IL_1a43;
					}
					goto IL_0c0a;
				}
				goto IL_04c7;
			}
		}
		goto IL_0fc8;
		IL_0679:
		Module module3 = module;
		if (-117 - -118 == 0)
		{
			goto IL_0527;
		}
		int metadataToken = _18197140;
		if (-106 - -107 == 0)
		{
			goto IL_1443;
		}
		Type[] genericTypeArguments = array;
		if (119 - 118 == 0)
		{
			goto IL_1491;
		}
		Type[] genericMethodArguments = array2;
		if (47 + -47 != 0)
		{
			goto IL_0fc8;
		}
		MethodBase methodBase3 = module3.ResolveMethod(metadataToken, genericTypeArguments, genericMethodArguments);
		if (-10 + 10 == 0)
		{
			methodBase2 = methodBase3;
			if (-105 + 105 != 0)
			{
				goto IL_03e4;
			}
			goto IL_05ce;
		}
		goto IL_0b86;
		IL_0815:
		if (true)
		{
			goto IL_0314;
		}
		goto IL_1491;
		IL_062e:
		Module module4 = module;
		if (-1 - -2 == 0)
		{
			goto IL_01d2;
		}
		int metadataToken2 = _18197140;
		if (54 - 54 != 0)
		{
			goto IL_0fc8;
		}
		Type[] genericTypeArguments2 = array;
		if (true)
		{
			Type[] genericMethodArguments2 = array2;
			if (-77 - -77 != 0)
			{
				goto IL_00a5;
			}
			MemberInfo memberInfo5 = module4.ResolveMember(metadataToken2, genericTypeArguments2, genericMethodArguments2);
			if (-65 - -65 == 0)
			{
				memberInfo2 = memberInfo5;
				if (-114 + 114 != 0)
				{
					goto IL_0314;
				}
				goto IL_0c0a;
			}
			goto IL_0997;
		}
		goto IL_0d87;
		IL_0997:
		bool flag4 = flag2;
		if (92 - 91 != 0)
		{
			if (flag4)
			{
				goto IL_0527;
			}
			if (-56 + 56 == 0)
			{
				goto IL_01d2;
			}
			goto IL_0fc8;
		}
		goto IL_0679;
		IL_12bb:
		if (true)
		{
			goto IL_062e;
		}
		goto IL_0fc8;
		IL_06c7:
		bool flag5 = flag2;
		if (124 - 124 == 0)
		{
			if (flag5)
			{
				goto IL_0815;
			}
			if (-12 + 13 == 0)
			{
				goto IL_03fa;
			}
			goto IL_1027;
		}
		goto IL_1443;
		IL_1a9f:
		if (108 + -107 != 0)
		{
			if (-68 + 68 == 0)
			{
				goto IL_177a;
			}
			goto IL_19fa;
		}
		goto IL_18e0;
		IL_0b3e:
		Module module5 = module;
		byte[] array6 = default;
		if (-97 + 97 == 0)
		{
			int metadataToken3 = _18197140;
			if (102 - 102 != 0)
			{
				goto IL_1443;
			}
			byte[] array5 = module5.ResolveSignature(metadataToken3);
			if (65 + -65 != 0)
			{
				goto IL_10b1;
			}
			array6 = array5;
			if (100 + -100 != 0)
			{
				goto IL_03fa;
			}
			goto IL_040b;
		}
		goto IL_1754;
		IL_0825:
		if (-122 + 123 == 0)
		{
			goto IL_0ba9;
		}
		int methodToken = _18197140;
		if (93 - 92 != 0)
		{
			RuntimeTypeHandle[] typeInstantiationContext2 = array3;
			if (-78 - -78 != 0)
			{
				goto IL_04c7;
			}
			RuntimeTypeHandle[] methodInstantiationContext2 = array4;
			if (14 - 13 == 0)
			{
				goto IL_0fc8;
			}
			RuntimeMethodHandle runtimeMethodHandle2 = moduleHandle2.ResolveMethodHandle(methodToken, typeInstantiationContext2, methodInstantiationContext2);
			if (32 + -32 != 0)
			{
				goto IL_1443;
			}
			runtimeMethodHandle = runtimeMethodHandle2;
			if (-8 + 9 == 0)
			{
				goto IL_1027;
			}
			goto IL_160e;
		}
		goto IL_0a61;
		IL_177a:
		Type[] array7 = array2;
		if (21 + -20 != 0)
		{
			if (60 - 59 == 0)
			{
				goto IL_14d7;
			}
			bool flag6 = array7 == null;
			if (-56 - -57 != 0)
			{
				flag2 = flag6;
				if (64 - 64 != 0)
				{
					goto IL_045d;
				}
				bool flag7 = flag2;
				if (-78 - -78 != 0)
				{
					goto IL_0fc8;
				}
				if (!flag7)
				{
					if (61 + -61 == 0)
					{
						if (115 - 115 != 0)
						{
							goto IL_0b3e;
						}
						Type[] array8 = array2;
						if (-88 - -88 != 0)
						{
							goto IL_06c7;
						}
						IntPtr intPtr = (nint)array8.LongLength;
						if (-11 - -12 == 0)
						{
							goto IL_160e;
						}
						int num6 = (int)(nint)intPtr;
						if (-17 + 18 == 0)
						{
							goto IL_040b;
						}
						RuntimeTypeHandle[] array9 = new RuntimeTypeHandle[num6];
						if (-116 - -116 != 0)
						{
							goto IL_0ba9;
						}
						array4 = array9;
						if (-7 + 8 == 0)
						{
							goto IL_0c0a;
						}
						if (-53 - -53 == 0)
						{
							int num7 = 0;
							if (-108 + 109 != 0)
							{
								while (true)
								{
									int num8 = num7;
									if (103 - 103 != 0)
									{
										break;
									}
									Type[] array10 = array2;
									if (57 - 57 == 0)
									{
										IntPtr intPtr2 = (nint)array10.LongLength;
										if (49 - 48 == 0)
										{
											goto IL_16c6;
										}
										int num9 = (int)(nint)intPtr2;
										if (-114 + 114 != 0)
										{
											goto IL_0997;
										}
										bool flag8 = num8 < num9;
										if (26 + -25 == 0)
										{
											goto IL_1443;
										}
										flag2 = flag8;
										if (47 + -47 == 0)
										{
											bool flag9 = flag2;
											if (117 - 117 != 0)
											{
												goto IL_0222;
											}
											if (!flag9)
											{
												goto IL_105f;
											}
											RuntimeTypeHandle[] array11 = array4;
											if (74 + -74 != 0)
											{
												goto IL_00a5;
											}
											int num10 = num7;
											if (-66 + 66 != 0)
											{
												goto IL_0527;
											}
											ref RuntimeTypeHandle reference = ref array11[num10];
											if (-21 + 21 != 0)
											{
												goto IL_1443;
											}
											Type[] array12 = array2;
											if (27 + -26 == 0)
											{
												goto IL_19fa;
											}
											int num11 = num7;
											if (-17 - -18 == 0)
											{
												goto IL_0ba9;
											}
											Type obj2 = array12[num11];
											if (118 - 118 != 0)
											{
												goto IL_06c7;
											}
											RuntimeTypeHandle typeHandle3 = obj2.TypeHandle;
											if (125 - 125 != 0)
											{
												goto IL_0815;
											}
											reference = typeHandle3;
											if (57 + -57 == 0)
											{
												int num12 = num7;
												if (102 + -102 != 0)
												{
													goto IL_0bba;
												}
												if (-66 - -66 != 0)
												{
													goto IL_0314;
												}
												int num13 = num12 + 1;
												if (94 - 93 == 0)
												{
													goto IL_0803;
												}
												num7 = num13;
												if (true)
												{
													continue;
												}
											}
										}
									}
									goto IL_0fc8;
								}
								goto IL_18e0;
							}
							goto IL_005a;
						}
					}
					goto IL_00a5;
				}
				goto IL_1016;
			}
			goto IL_04c7;
		}
		goto IL_0c0a;
		IL_113a:
		int methodToken2;
		RuntimeTypeHandle[] typeInstantiationContext3;
		RuntimeTypeHandle[] methodInstantiationContext3;
		RuntimeMethodHandle method3 = moduleHandle2.ResolveMethodHandle(methodToken2, typeInstantiationContext3, methodInstantiationContext3);
		if (-75 - -76 != 0)
		{
			int tokenFor4 = _18197141.GetTokenFor(method3);
			if (true)
			{
				num = tokenFor4;
				if (90 + -90 == 0)
				{
					goto IL_0fc8;
				}
				goto IL_03fa;
			}
			goto IL_14d7;
		}
		goto IL_0825;
		IL_0a72:
		bool flag11;
		bool flag10 = !flag11;
		if (17 + -17 != 0)
		{
			goto IL_0997;
		}
		flag2 = flag10;
		if (true)
		{
		}
		goto IL_19fa;
		IL_00a5:
		if (-103 + 104 == 0)
		{
			goto IL_045d;
		}
		goto IL_0fc8;
		IL_0fc8:
		while (true)
		{
			int num14 = num;
			if (-8 - -9 != 0)
			{
				flag11 = _52341607(num14);
				if (94 + -93 != 0)
				{
					if (106 - 106 != 0)
					{
						continue;
					}
					goto IL_0a72;
				}
				goto IL_04c7;
			}
			break;
		}
		goto IL_00a5;
		IL_1898:
		flag2 = (byte)num2 != 0;
		if (-54 + 55 != 0)
		{
			bool flag12 = flag2;
			if (-112 - -112 == 0)
			{
				if (flag12)
				{
					goto IL_17d3;
				}
				if (20 - 19 == 0)
				{
					goto IL_1a1d;
				}
				if (73 - 73 == 0)
				{
					Type[] genericArguments = _18197143.GetGenericArguments();
					if (64 + -63 == 0)
					{
						goto IL_03fa;
					}
					array = genericArguments;
					if (-22 + 23 != 0)
					{
						goto IL_17d3;
					}
				}
				goto IL_0fc8;
			}
			goto IL_005a;
		}
		goto IL_01d2;
		IL_0eba:
		int num15 = num;
		int num16 = default;
		if (26 - 25 != 0)
		{
			num16 = num15;
			if (92 - 91 == 0)
			{
				goto IL_14d7;
			}
			goto IL_1443;
		}
		goto IL_0b3e;
		IL_04c7:
		if (true)
		{
			goto IL_0825;
		}
		goto IL_0fc8;
		IL_1754:
		if (-28 + 29 != 0)
		{
			Type declaringType5 = _18197142.DeclaringType;
			if (-41 + 41 == 0)
			{
				bool isGenericType3 = declaringType5.IsGenericType;
				if (60 + -59 != 0)
				{
					if (isGenericType3)
					{
						if (-95 + 95 == 0)
						{
							goto IL_01b1;
						}
						goto IL_0222;
					}
					goto IL_121d;
				}
			}
			goto IL_0a61;
		}
		goto IL_00a5;
		IL_045d:
		if (-43 + 43 == 0)
		{
			goto IL_0d49;
		}
		goto IL_0fc8;
		IL_0d49:
		if (-90 - -90 == 0)
		{
			int methodToken3 = _18197140;
			if (87 + -87 == 0)
			{
				RuntimeTypeHandle[] typeInstantiationContext4 = array3;
				if (-104 + 104 != 0)
				{
					goto IL_14d7;
				}
				RuntimeTypeHandle[] methodInstantiationContext4 = array4;
				if (true)
				{
					RuntimeMethodHandle runtimeMethodHandle3 = moduleHandle2.ResolveMethodHandle(methodToken3, typeInstantiationContext4, methodInstantiationContext4);
					if (true)
					{
						runtimeMethodHandle = runtimeMethodHandle3;
						if (-69 - -70 == 0)
						{
							goto IL_062e;
						}
						goto IL_08ab;
					}
					goto IL_0b86;
				}
				goto IL_0b98;
			}
			goto IL_0c0a;
		}
		goto IL_040b;
		IL_0bba:
		if (18 - 18 == 0)
		{
			Exception ex = new Exception("Internal error: null token resolved");
			if (-61 - -62 == 0)
			{
				goto IL_0b86;
			}
			throw ex;
		}
		goto IL_0b3e;
		IL_17d3:
		if (-34 + 35 == 0)
		{
			goto IL_0222;
		}
		bool isGenericMethod = _18197142.IsGenericMethod;
		if (-58 + 59 != 0)
		{
			if (84 + -84 == 0)
			{
				bool flag13 = !isGenericMethod;
				if (124 - 123 == 0)
				{
					goto IL_1491;
				}
				flag2 = flag13;
				if (-74 - -74 == 0)
				{
					bool flag14 = flag2;
					if (58 - 57 == 0)
					{
						goto IL_062e;
					}
					if (!flag14)
					{
						if (-27 - -28 == 0)
						{
							goto IL_0fc8;
						}
						if (55 + -54 == 0)
						{
							goto IL_0b98;
						}
						Type[] genericArguments2 = _18197142.GetGenericArguments();
						if (-5 + 6 == 0)
						{
							goto IL_0d87;
						}
						array2 = genericArguments2;
						if (-30 + 30 != 0)
						{
							goto IL_0222;
						}
					}
					Type[] array13 = array;
					if (69 + -69 == 0)
					{
						if (-75 + 75 != 0)
						{
							goto IL_1491;
						}
						bool flag15 = array13 == null;
						if (-114 + 115 == 0)
						{
							goto IL_0825;
						}
						flag2 = flag15;
						if (109 + -109 != 0)
						{
							goto IL_1754;
						}
						bool flag16 = flag2;
						if (60 + -60 != 0)
						{
							goto IL_06c7;
						}
						if (flag16)
						{
							goto IL_177a;
						}
						if (24 - 24 == 0)
						{
							if (-58 - -58 != 0)
							{
								goto IL_160e;
							}
							Type[] array14 = array;
							if (28 - 27 == 0)
							{
								goto IL_0b98;
							}
							IntPtr intPtr3 = (nint)array14.LongLength;
							if (-94 + 95 == 0)
							{
								goto IL_08ab;
							}
							int num17 = (int)(nint)intPtr3;
							if (-119 + 120 != 0)
							{
								RuntimeTypeHandle[] array15 = new RuntimeTypeHandle[num17];
								if (88 - 88 != 0)
								{
									goto IL_1491;
								}
								array3 = array15;
								if (6 - 5 == 0)
								{
									goto IL_04c7;
								}
								if (-5 - -5 != 0)
								{
									goto IL_0eba;
								}
								int num7 = 0;
								if (-38 + 39 == 0)
								{
									goto IL_040b;
								}
								while (true)
								{
									int num18 = num7;
									if (-52 - -53 == 0)
									{
										break;
									}
									Type[] array16 = array;
									if (-22 - -23 == 0)
									{
										goto IL_062e;
									}
									IntPtr intPtr4 = (nint)array16.LongLength;
									if (8 - 8 != 0)
									{
										break;
									}
									int num19 = (int)(nint)intPtr4;
									if (-87 + 87 != 0)
									{
										break;
									}
									bool flag17 = num18 < num19;
									if (-124 + 125 == 0)
									{
										break;
									}
									flag2 = flag17;
									if (-7 - -8 != 0)
									{
										bool flag18 = flag2;
										if (104 + -104 != 0)
										{
											goto IL_14d7;
										}
										if (flag18)
										{
											RuntimeTypeHandle[] array17 = array3;
											if (-98 - -99 == 0)
											{
												goto IL_18e0;
											}
											int num20 = num7;
											if (105 - 105 == 0)
											{
												ref RuntimeTypeHandle reference2 = ref array17[num20];
												if (11 - 10 == 0)
												{
													break;
												}
												Type[] array18 = array;
												if (89 + -88 == 0)
												{
													goto IL_0b86;
												}
												int num21 = num7;
												if (24 + -24 != 0)
												{
													break;
												}
												Type obj3 = array18[num21];
												if (-9 - -10 == 0)
												{
													goto IL_0527;
												}
												RuntimeTypeHandle typeHandle4 = obj3.TypeHandle;
												if (true)
												{
													reference2 = typeHandle4;
													if (-58 + 59 != 0)
													{
														int num22 = num7;
														if (90 + -89 == 0)
														{
															goto IL_06eb;
														}
														if (-88 + 88 == 0)
														{
															int num23 = num22 + 1;
															if (true)
															{
																num7 = num23;
																if (61 - 61 != 0)
																{
																	break;
																}
																continue;
															}
														}
														goto IL_06c7;
													}
													goto IL_040b;
												}
											}
											goto IL_1491;
										}
										goto IL_1a9f;
									}
									goto IL_040b;
								}
							}
						}
					}
				}
				goto IL_0fc8;
			}
			goto IL_01b1;
		}
		goto IL_03e4;
		IL_1443:
		int result = num16;
		if (7 + -7 != 0)
		{
			goto IL_0d49;
		}
		return result;
		IL_1321:
		bool flag19 = flag2;
		if (-58 - -58 == 0)
		{
			if (flag19)
			{
				goto IL_005a;
			}
			if (true)
			{
				goto IL_03fa;
			}
			goto IL_05ce;
		}
		goto IL_0fc8;
		IL_03fa:
		if (74 - 74 == 0)
		{
			if (85 - 85 != 0)
			{
				goto IL_16c6;
			}
			int methodToken4 = _18197140;
			if (true)
			{
				RuntimeTypeHandle[] typeInstantiationContext5 = array3;
				if (98 + -97 == 0)
				{
					goto IL_0314;
				}
				RuntimeTypeHandle[] methodInstantiationContext5 = array4;
				if (16 - 15 == 0)
				{
					goto IL_0222;
				}
				RuntimeMethodHandle method4 = moduleHandle2.ResolveMethodHandle(methodToken4, typeInstantiationContext5, methodInstantiationContext5);
				if (true)
				{
					MemberInfo memberInfo6 = memberInfo2;
					if (-56 + 56 == 0)
					{
						Type declaringType6 = memberInfo6.DeclaringType;
						if (66 + -66 != 0)
						{
							goto IL_0825;
						}
						RuntimeTypeHandle typeHandle5 = declaringType6.TypeHandle;
						if (-57 - -58 != 0)
						{
							int tokenFor5 = _18197141.GetTokenFor(method4, typeHandle5);
							if (71 - 71 != 0)
							{
								goto IL_06eb;
							}
							num = tokenFor5;
							if (-20 + 21 == 0)
							{
								goto IL_16c6;
							}
						}
					}
				}
			}
		}
		goto IL_0fc8;
		IL_04ed:
		flag2 = (byte)num3 != 0;
		if (true)
		{
			goto IL_06c7;
		}
		goto IL_06eb;
		IL_005a:
		while (-112 + 113 != 0)
		{
			if (99 + -99 != 0)
			{
				goto IL_05ce;
			}
			methodToken2 = _18197140;
			if (101 - 101 == 0)
			{
				typeInstantiationContext3 = array3;
				if (96 - 96 != 0)
				{
					goto IL_03fa;
				}
				methodInstantiationContext3 = array4;
				if (21 + -21 != 0)
				{
					continue;
				}
				goto IL_113a;
			}
			goto IL_062e;
		}
		goto IL_00a5;
		IL_0314:
		if (-120 - -121 == 0)
		{
			goto IL_01d2;
		}
		RuntimeMethodHandle method5 = runtimeMethodHandle;
		if (28 - 27 != 0)
		{
			int tokenFor6 = _18197141.GetTokenFor(method5);
			if (115 - 115 == 0)
			{
				num = tokenFor6;
				if (-5 - -6 == 0)
				{
					goto IL_045d;
				}
				goto IL_0b4f;
			}
			goto IL_0815;
		}
		goto IL_06eb;
		IL_08ab:
		if (-39 - -40 != 0)
		{
			Type declaringType7 = _18197142.DeclaringType;
			if (123 - 123 == 0)
			{
				if ((object)declaringType7 == null)
				{
					goto IL_121d;
				}
				if (-7 - -8 == 0)
				{
					goto IL_0997;
				}
				goto IL_1754;
			}
		}
		goto IL_0fc8;
		IL_10b1:
		Module module6 = module;
		if (79 + -79 != 0)
		{
			goto IL_1491;
		}
		int metadataToken4 = _18197140;
		string text2 = default;
		if (-14 - -15 != 0)
		{
			string text = module6.ResolveString(metadataToken4);
			if (81 - 80 == 0)
			{
				goto IL_04c7;
			}
			text2 = text;
			if (96 - 95 == 0)
			{
				goto IL_0527;
			}
			goto IL_1a1d;
		}
		goto IL_0b98;
		IL_14d7:
		if (67 - 67 == 0)
		{
			if (58 - 58 != 0)
			{
				goto IL_0bba;
			}
			int typeToken = _18197140;
			if (-83 + 83 != 0)
			{
				goto IL_1491;
			}
			RuntimeTypeHandle[] typeInstantiationContext6 = array3;
			if (-59 + 60 == 0)
			{
				goto IL_1443;
			}
			RuntimeTypeHandle[] methodInstantiationContext6 = array4;
			if (20 + -20 == 0)
			{
				RuntimeTypeHandle type = moduleHandle2.ResolveTypeHandle(typeToken, typeInstantiationContext6, methodInstantiationContext6);
				if (-6 - -6 != 0)
				{
					goto IL_0997;
				}
				int tokenFor7 = _18197141.GetTokenFor(type);
				if (125 + -125 == 0)
				{
					num = tokenFor7;
					if (true)
					{
					}
				}
				goto IL_0fc8;
			}
			goto IL_19fa;
		}
		goto IL_0825;
		IL_0b4f:
		if (19 - 19 != 0)
		{
			goto IL_0b3e;
		}
		goto IL_1491;
		IL_05ce:
		MethodBase methodBase4 = methodBase2;
		if (-123 - -124 == 0)
		{
			goto IL_14d7;
		}
		Type declaringType8 = methodBase4.DeclaringType;
		if (70 + -69 != 0)
		{
			if ((object)declaringType8 == null)
			{
				goto IL_03e4;
			}
			if (-36 - -36 == 0)
			{
				goto IL_0803;
			}
			goto IL_0d87;
		}
		goto IL_0ba9;
		IL_1a1d:
		if (-17 - -17 == 0)
		{
			string literal = text2;
			if (-106 - -106 != 0)
			{
				goto IL_19fa;
			}
			int tokenFor8 = _18197141.GetTokenFor(literal);
			if (true)
			{
				num = tokenFor8;
				if (99 + -99 != 0)
				{
					goto IL_0222;
				}
				goto IL_0fc8;
			}
			goto IL_1443;
		}
		goto IL_08ab;
		IL_02b3:
		flag2 = (byte)num5 != 0;
		if (true)
		{
			goto IL_06d9;
		}
		goto IL_1321;
		IL_18e0:
		if (123 - 122 != 0)
		{
			RuntimeMethodHandle method6 = runtimeMethodHandle;
			if (-87 - -87 != 0)
			{
				goto IL_045d;
			}
			int tokenFor9 = _18197141.GetTokenFor(method6);
			if (-104 + 104 == 0)
			{
				num = tokenFor9;
				if (true)
				{
					goto IL_00a5;
				}
				goto IL_1a43;
			}
			goto IL_1491;
		}
		goto IL_005a;
		IL_0d87:
		if (-123 - -124 != 0)
		{
			if (82 - 82 == 0)
			{
				if (-87 + 88 != 0)
				{
					string text3 = _18197140.ToString("X");
					if (-3 - -3 == 0)
					{
						string message = "Unknown token: " + text3;
						if (-115 + 115 == 0)
						{
							Exception ex2 = new Exception(message);
							if (-18 - -18 != 0)
							{
								goto IL_12bb;
							}
							throw ex2;
						}
						goto IL_0eba;
					}
					goto IL_0527;
				}
			}
			goto IL_0fc8;
		}
		goto IL_0997;
		IL_06d9:
		bool flag20 = flag2;
		if (51 - 50 == 0)
		{
			goto IL_1491;
		}
		if (!flag20)
		{
			if (-89 + 89 != 0)
			{
				goto IL_1443;
			}
			goto IL_16c6;
		}
		goto IL_18e0;
		IL_06eb:
		if (28 - 27 != 0)
		{
			MemberInfo memberInfo7 = memberInfo2;
			if (-123 - -124 == 0)
			{
				goto IL_0815;
			}
			MemberTypes memberType = memberInfo7.MemberType;
			if (-30 + 31 == 0)
			{
				goto IL_0fc8;
			}
			object obj4 = memberType;
			if (50 - 49 == 0)
			{
				goto IL_1321;
			}
			string text4 = obj4.ToString();
			if (-70 - -70 != 0)
			{
				goto IL_0527;
			}
			string message2 = "Unknown MemberInfo type" + text4;
			if (93 + -92 != 0)
			{
				Exception ex3 = new Exception(message2);
				if (true)
				{
					throw ex3;
				}
				goto IL_10b1;
			}
		}
		goto IL_06c7;
		IL_0222:
		MemberInfo memberInfo8 = memberInfo2;
		if (-13 + 13 == 0)
		{
			Type declaringType9 = memberInfo8.DeclaringType;
			if (-32 - -33 == 0)
			{
				goto IL_1443;
			}
			bool hasElementType = declaringType9.HasElementType;
			if (86 + -85 == 0)
			{
				goto IL_04c7;
			}
			if (37 - 37 != 0)
			{
				goto IL_1a1d;
			}
			num5 = ((!hasElementType) ? 1 : 0);
			if (true)
			{
				goto IL_02b3;
			}
			goto IL_0fc8;
		}
		goto IL_0ba9;
		IL_0527:
		if (-89 - -90 == 0)
		{
			goto IL_00a5;
		}
		RuntimeMethodHandle method7 = runtimeMethodHandle;
		if (-63 - -63 == 0)
		{
			int tokenFor10 = _18197141.GetTokenFor(method7);
			if (15 - 14 == 0)
			{
				goto IL_16c6;
			}
			num = tokenFor10;
			if (55 + -55 != 0)
			{
				goto IL_06c7;
			}
			goto IL_1a43;
		}
		goto IL_121d;
		IL_0ba9:
		num5 = 0;
		if (true)
		{
			goto IL_02b3;
		}
		goto IL_0527;
		IL_01b1:
		if (-81 + 81 != 0)
		{
			goto IL_00a5;
		}
		if (87 - 87 != 0)
		{
			goto IL_04c7;
		}
		num3 = (((object)_18197143 == null) ? 1 : 0);
		if (true)
		{
			goto IL_04ed;
		}
		goto IL_0679;
		IL_1491:
		if (-23 - -23 == 0)
		{
		}
		goto IL_0fc8;
		IL_0b86:
		MemberInfo memberInfo9 = memberInfo2;
		if (-44 - -44 != 0)
		{
			goto IL_0d49;
		}
		Type declaringType10 = memberInfo9.DeclaringType;
		if (-103 - -103 == 0)
		{
			bool isGenericType4 = declaringType10.IsGenericType;
			if (-13 - -13 != 0)
			{
				goto IL_1491;
			}
			if (!isGenericType4)
			{
				if (true)
				{
					goto IL_0222;
				}
				goto IL_0eba;
			}
		}
		goto IL_0ba9;
		IL_105f:
		if (65 - 64 != 0)
		{
			if (-5 + 5 != 0)
			{
				goto IL_01b1;
			}
			goto IL_1016;
		}
		goto IL_062e;
		IL_040b:
		if (119 + -119 != 0)
		{
			goto IL_0bba;
		}
		byte[] signature = array6;
		if (true)
		{
			int tokenFor11 = _18197141.GetTokenFor(signature);
			if (-71 - -72 == 0)
			{
				goto IL_0b4f;
			}
			num = tokenFor11;
			if (-7 + 7 == 0)
			{
			}
			goto IL_0fc8;
		}
		goto IL_121d;
		IL_1016:
		int num24 = _18197140;
		if (99 - 99 != 0)
		{
			goto IL_1a43;
		}
		int num25 = _52341606(num24);
		if (22 - 22 == 0)
		{
			_341060252 obj5 = (_341060252)num25;
			if (-42 - -43 == 0)
			{
				goto IL_0a61;
			}
			if (105 - 105 == 0)
			{
				if (-96 - -97 == 0)
				{
					goto IL_0d87;
				}
				if (obj5 > _341060252._52341632)
				{
					if (115 + -115 != 0)
					{
						goto IL_0314;
					}
					if (-125 - -125 != 0)
					{
						goto IL_0ba9;
					}
					if (obj5 > _341060252._52341638)
					{
						if (-118 - -118 != 0)
						{
							goto IL_0c0a;
						}
						if (79 - 78 == 0)
						{
							goto IL_0b86;
						}
						if (obj5 == _341060252._52341642)
						{
							goto IL_14d7;
						}
						if (-84 + 85 == 0)
						{
							goto IL_03e4;
						}
						if (104 - 104 != 0)
						{
							goto IL_1a1d;
						}
						if (-51 + 51 != 0)
						{
							goto IL_0eba;
						}
						if (obj5 == _341060252._52341649)
						{
							goto IL_12bb;
						}
						if (68 + -68 != 0)
						{
							goto IL_062e;
						}
						if (-123 + 124 == 0)
						{
							goto IL_0fc8;
						}
						if (true)
						{
							if (obj5 != _341060252._52341651)
							{
								if (-14 + 15 != 0)
								{
									goto IL_0d87;
								}
								goto IL_0d49;
							}
							goto IL_10b1;
						}
					}
					else
					{
						if (74 - 73 == 0)
						{
							goto IL_160e;
						}
						if (43 + -42 == 0)
						{
							goto IL_1a43;
						}
						if (-124 - -124 == 0)
						{
							if (obj5 == _341060252._52341635)
							{
								if (3 + -2 == 0)
								{
									goto IL_0ba9;
								}
								Module module7 = module;
								if (56 + -56 != 0)
								{
									goto IL_062e;
								}
								int metadataToken5 = _18197140;
								if (-1 - -1 != 0)
								{
									goto IL_06d9;
								}
								Type[] genericTypeArguments3 = array;
								if (-89 - -89 != 0)
								{
									goto IL_1321;
								}
								Type[] genericMethodArguments3 = array2;
								if (-102 - -102 != 0)
								{
									goto IL_005a;
								}
								MemberInfo memberInfo10 = module7.ResolveMember(metadataToken5, genericTypeArguments3, genericMethodArguments3);
								if (32 + -32 != 0)
								{
									goto IL_16c6;
								}
								memberInfo2 = memberInfo10;
								if (-10 + 11 == 0)
								{
									goto IL_18e0;
								}
								MemberInfo memberInfo11 = memberInfo2;
								if (-60 - -61 == 0)
								{
									goto IL_1a1d;
								}
								MemberTypes memberType2 = memberInfo11.MemberType;
								if (106 + -105 == 0)
								{
									goto IL_0314;
								}
								MemberTypes memberTypes = memberType2;
								if (-14 - -15 == 0)
								{
									goto IL_1a43;
								}
								if (-76 + 77 == 0)
								{
									goto IL_1443;
								}
								if (-71 + 71 == 0)
								{
									if (memberTypes == MemberTypes.Constructor)
									{
										goto IL_04c7;
									}
									if (63 + -63 != 0)
									{
										goto IL_0eba;
									}
									if (-53 + 53 == 0)
									{
										if (-75 - -75 != 0)
										{
											goto IL_1491;
										}
										if (memberTypes != MemberTypes.Field)
										{
											if (66 - 65 == 0)
											{
												goto IL_0eba;
											}
											if (39 - 39 != 0)
											{
												goto IL_1754;
											}
											if (-33 + 33 != 0)
											{
												goto IL_0b86;
											}
											if (memberTypes == MemberTypes.Method)
											{
												goto IL_04c7;
											}
											if (59 + -59 == 0)
											{
												goto IL_06eb;
											}
										}
										else if (true)
										{
											if (62 - 62 == 0)
											{
												int fieldToken2 = _18197140;
												if (115 + -115 != 0)
												{
													goto IL_01d2;
												}
												RuntimeTypeHandle[] typeInstantiationContext7 = array3;
												if (46 - 46 != 0)
												{
													goto IL_01b1;
												}
												RuntimeTypeHandle[] methodInstantiationContext7 = array4;
												if (22 - 22 != 0)
												{
													goto IL_0d87;
												}
												RuntimeFieldHandle field2 = moduleHandle2.ResolveFieldHandle(fieldToken2, typeInstantiationContext7, methodInstantiationContext7);
												if (-78 + 78 != 0)
												{
													goto IL_0314;
												}
												int tokenFor12 = _18197141.GetTokenFor(field2);
												if (-108 - -108 != 0)
												{
													goto IL_03e4;
												}
												num = tokenFor12;
												if (true)
												{
												}
											}
										}
										goto IL_0fc8;
									}
									goto IL_1027;
								}
							}
							else
							{
								if (115 + -114 == 0)
								{
									goto IL_045d;
								}
								if (-14 + 15 == 0)
								{
									goto IL_0527;
								}
								if (89 - 89 != 0)
								{
									goto IL_0b4f;
								}
								if (obj5 != _341060252._52341638)
								{
									if (-4 + 4 != 0)
									{
										goto IL_04c7;
									}
									goto IL_0d87;
								}
							}
							goto IL_0b3e;
						}
					}
					goto IL_18e0;
				}
				if (-59 + 60 != 0)
				{
					if (-73 - -73 == 0)
					{
						if (-13 + 13 != 0)
						{
							goto IL_0eba;
						}
						if (obj5 > _341060252._52341630)
						{
							if (121 + -121 != 0)
							{
								goto IL_06c7;
							}
							if (-99 - -100 != 0)
							{
								if (obj5 == _341060252._52341631)
								{
									goto IL_0a61;
								}
								if (-9 - -9 != 0)
								{
									goto IL_16c6;
								}
								if (27 - 27 == 0)
								{
									if (-70 - -71 == 0)
									{
										goto IL_1491;
									}
									if (obj5 == _341060252._52341632)
									{
										goto IL_045d;
									}
									if (-57 + 57 != 0)
									{
										goto IL_1a43;
									}
									goto IL_0d87;
								}
							}
							goto IL_0fc8;
						}
						if (-23 - -23 != 0)
						{
							goto IL_19fa;
						}
						if (-92 - -92 != 0)
						{
							goto IL_0b3e;
						}
						if (-59 + 59 != 0)
						{
							goto IL_0b4f;
						}
						if (obj5 != _341060252._52341629)
						{
							if (-4 + 4 != 0)
							{
								goto IL_005a;
							}
							if (-73 + 73 != 0)
							{
								goto IL_1321;
							}
							if (6 - 6 != 0)
							{
								goto IL_0fc8;
							}
							if (obj5 != _341060252._52341630)
							{
								if (57 - 56 == 0)
								{
									goto IL_0825;
								}
								goto IL_0d87;
							}
						}
					}
					goto IL_14d7;
				}
				goto IL_0997;
			}
			goto IL_045d;
		}
		goto IL_19fa;
		IL_1a43:
		if (71 + -71 == 0)
		{
			goto IL_1491;
		}
		goto IL_16c6;
	}

	private static void _52341598(int _347691920, int _347691921, byte[] _347691922)
	{
		if (90 + -90 == 0)
		{
			if (true)
			{
				int num = _347691921;
				if (-78 + 78 == 0)
				{
					if (-36 - -36 == 0)
					{
						if (96 - 95 == 0)
						{
							goto IL_0247;
						}
						int num2 = num + 1;
						if (115 + -115 == 0)
						{
							_347691921 = num2;
							if (-87 - -87 == 0)
							{
								if (-(-1) != 0)
								{
									byte b2 = (byte)_347691920;
									if (true)
									{
										_347691922[num] = b2;
										if (true)
										{
											goto IL_01b5;
										}
										goto IL_01ec;
									}
								}
								goto IL_0247;
							}
						}
					}
					goto IL_01b5;
				}
			}
			goto IL_01ec;
		}
		goto IL_0247;
		IL_0247:
		while (46 - 46 == 0)
		{
			int num3 = _347691921;
			if (true)
			{
				if (-18 - -18 != 0)
				{
					break;
				}
				if (-48 + 48 != 0)
				{
					continue;
				}
				int num4 = num3 + 1;
				if (102 - 102 != 0)
				{
					break;
				}
				_347691921 = num4;
				if (-48 - -49 == 0)
				{
					break;
				}
				if (true)
				{
					if (99 + -99 != 0)
					{
						break;
					}
					int num5 = _347691920 >> 16;
					if (50 - 49 == 0)
					{
						break;
					}
					byte b3 = (byte)num5;
					if (-32 - -33 == 0)
					{
						continue;
					}
					_347691922[num3] = b3;
					if (-105 - -105 != 0)
					{
						break;
					}
				}
			}
			goto IL_01ec;
		}
		goto IL_01b5;
		IL_01ec:
		while (-33 + 33 == 0)
		{
			int num6 = _347691921;
			if (-89 + 89 == 0)
			{
				if (-103 + 104 == 0)
				{
					continue;
				}
				if (-56 - -57 == 0)
				{
					break;
				}
				int num7 = num6 + 1;
				if (27 + -26 == 0)
				{
					continue;
				}
				_347691921 = num7;
				if (-89 + 90 == 0)
				{
					continue;
				}
				if (-87 + 87 != 0)
				{
					continue;
				}
				if (21 - 20 == 0)
				{
					continue;
				}
				int num8 = _347691920 >> 24;
				if (122 - 122 != 0)
				{
					continue;
				}
				byte b4 = (byte)num8;
				if (15 - 14 == 0)
				{
					continue;
				}
				_347691922[num6] = b4;
				if (39 - 39 == 0)
				{
					return;
				}
			}
			goto IL_0247;
		}
		goto IL_01b5;
		IL_01b5:
		while (true)
		{
			if (6 - 5 == 0)
			{
				continue;
			}
			int num9 = _347691921;
			if (65 - 65 != 0)
			{
				break;
			}
			if (-0 == 0)
			{
				if (77 + -76 == 0)
				{
					continue;
				}
				int num10 = num9 + 1;
				if (-102 + 102 == 0)
				{
					_347691921 = num10;
					if (8 - 7 == 0)
					{
						break;
					}
					if (8 + -8 != 0)
					{
						continue;
					}
					if (-101 + 102 == 0)
					{
						continue;
					}
					int num11 = _347691920 >> 8;
					if (true)
					{
						byte b5 = (byte)num11;
						if (85 - 85 != 0)
						{
							break;
						}
						_347691922[num9] = b5;
						if (true)
						{
							break;
						}
					}
					continue;
				}
			}
			goto IL_01ec;
		}
		goto IL_0247;
	}

	private static void _52341599(int _309603168, int _309603169, byte[] _309603170)
	{
		if (46 - 46 != 0)
		{
			goto IL_00e7;
		}
		goto IL_0221;
		IL_00e7:
		while (true)
		{
			if (-48 + 48 != 0)
			{
				continue;
			}
			int num = _309603169;
			if (-87 + 88 == 0)
			{
				break;
			}
			if (true)
			{
				if (99 + -99 != 0)
				{
					continue;
				}
				int num2 = num + 1;
				if (-103 + 104 == 0)
				{
					break;
				}
				_309603169 = num2;
				if (-89 + 89 != 0)
				{
					continue;
				}
				if (-105 - -105 != 0)
				{
					continue;
				}
				if (-87 - -87 != 0)
				{
					break;
				}
				int num3 = _309603168 >> 8;
				if (39 - 39 == 0)
				{
					byte b2 = (byte)num3;
					if (15 - 14 == 0)
					{
						break;
					}
					_309603170[num] = b2;
					if (-87 + 87 != 0)
					{
						continue;
					}
				}
			}
			goto IL_0050;
		}
		goto IL_0221;
		IL_0050:
		while (-112 + 113 != 0)
		{
			int num4 = _309603169;
			if (81 - 80 == 0)
			{
				break;
			}
			if (-18 - -18 == 0)
			{
				if (21 - 20 == 0)
				{
					continue;
				}
				int num5 = num4 + 1;
				if (122 - 122 == 0)
				{
					_309603169 = num5;
					if (true)
					{
						if (102 - 102 != 0)
						{
							continue;
						}
						if (85 - 85 != 0)
						{
							break;
						}
						int num6 = _309603168 >> 16;
						if (true)
						{
							byte b3 = (byte)num6;
							if (-102 + 102 != 0)
							{
								break;
							}
							_309603170[num4] = b3;
							if (27 + -26 == 0)
							{
								continue;
							}
							return;
						}
					}
				}
			}
			goto IL_0221;
		}
		goto IL_00e7;
		IL_0221:
		while (-(-1) != 0)
		{
			int num7 = _309603169;
			if (126 - 125 == 0)
			{
				break;
			}
			if (-33 + 33 == 0)
			{
				if (-48 - -49 == 0)
				{
					continue;
				}
				int num8 = num7 + 1;
				if (6 - 5 == 0)
				{
					continue;
				}
				_309603169 = num8;
				if (true)
				{
					if (8 + -8 != 0)
					{
						continue;
					}
					byte b4 = (byte)_309603168;
					if (true)
					{
						_309603170[num7] = b4;
						if (-0 != 0)
						{
							continue;
						}
					}
				}
			}
			goto IL_00e7;
		}
		goto IL_0050;
	}

	private static void _52341600(short _717890610, int _717890611, byte[] _717890612)
	{
		if (27 + -26 == 0)
		{
			goto IL_0050;
		}
		goto IL_0155;
		IL_0050:
		while (true)
		{
			if (-112 + 113 == 0)
			{
				continue;
			}
			int num = _717890611;
			if (-18 - -18 != 0)
			{
				break;
			}
			if (81 - 80 == 0)
			{
				continue;
			}
			if (-48 + 48 != 0)
			{
				break;
			}
			int num2 = num + 1;
			if (99 + -99 != 0)
			{
				continue;
			}
			_717890611 = num2;
			if (50 - 49 == 0)
			{
				break;
			}
			short num3 = _717890610;
			if (102 - 102 != 0)
			{
				continue;
			}
			if (-87 + 87 != 0)
			{
				break;
			}
			int num4 = num3 >> 8;
			if (-89 + 89 == 0)
			{
				byte b2 = (byte)num4;
				if (85 - 85 != 0)
				{
					break;
				}
				_717890612[num] = b2;
				if (true)
				{
					return;
				}
			}
		}
		goto IL_0155;
		IL_0155:
		while (8 + -8 == 0)
		{
			int num5 = _717890611;
			if (-89 + 90 == 0)
			{
				continue;
			}
			if (122 - 122 != 0)
			{
				continue;
			}
			if (-102 + 102 != 0)
			{
				continue;
			}
			int num6 = num5 + 1;
			if (-87 + 88 == 0)
			{
				break;
			}
			_717890611 = num6;
			if (-32 - -33 == 0)
			{
				continue;
			}
			short num7 = _717890610;
			if (-103 + 104 == 0)
			{
				continue;
			}
			byte b3 = (byte)num7;
			if (39 - 39 == 0)
			{
				_717890612[num5] = b3;
				if (true)
				{
				}
				break;
			}
		}
		goto IL_0050;
	}

	private static void _52341601(byte _65557968, int _65557969, byte[] _65557970)
	{
		while (true)
		{
			if (-103 + 104 == 0)
			{
			}
			while (true)
			{
				if (39 - 39 != 0)
				{
					continue;
				}
				int num = _65557969;
				if (-112 + 113 == 0)
				{
					continue;
				}
				if (-89 + 89 != 0)
				{
					break;
				}
				if (15 - 14 == 0)
				{
					continue;
				}
				int num2 = num + 1;
				if (-18 - -18 != 0)
				{
					break;
				}
				_65557969 = num2;
				if (true)
				{
					byte b2 = _65557968;
					if (102 - 102 == 0)
					{
						_65557970[num] = b2;
						if (50 - 49 == 0)
						{
							break;
						}
						return;
					}
					break;
				}
			}
		}
	}

	private static int _52341602(int _518699601, byte[] _518699602)
	{
		if (27 - 27 != 0)
		{
		}
		int num10 = default;
		while (-46 + 46 == 0)
		{
			if (30 + -29 == 0)
			{
				break;
			}
			byte b2 = _518699602[_518699601];
			if (89 - 89 != 0)
			{
				continue;
			}
			if (101 + -101 != 0)
			{
				break;
			}
			if (-62 - -62 != 0)
			{
				continue;
			}
			if (-64 + 65 == 0)
			{
				break;
			}
			int num = _518699601 + 1;
			if (123 - 123 != 0)
			{
				break;
			}
			byte b3 = _518699602[num];
			if (86 + -85 == 0)
			{
				break;
			}
			if (-2 + 2 != 0)
			{
				break;
			}
			int num2 = b3 << 8;
			if (17 - 16 == 0)
			{
				break;
			}
			int num3 = b2 | num2;
			if (-81 + 81 != 0)
			{
				continue;
			}
			if (43 + -43 != 0)
			{
				break;
			}
			if (-11 - -12 == 0)
			{
				continue;
			}
			if (-78 - -78 != 0)
			{
				continue;
			}
			int num4 = _518699601 + 2;
			if (53 + -53 != 0)
			{
				continue;
			}
			byte b4 = _518699602[num4];
			if (52 - 51 == 0)
			{
				break;
			}
			if (-19 + 20 == 0)
			{
				break;
			}
			int num5 = b4 << 16;
			if (-22 - -23 == 0)
			{
				continue;
			}
			int num6 = num3 | num5;
			if (21 - 21 != 0)
			{
				break;
			}
			if (17 - 16 == 0)
			{
				break;
			}
			if (-104 - -105 == 0)
			{
				continue;
			}
			if (-96 + 97 == 0)
			{
				break;
			}
			int num7 = _518699601 + 3;
			if (-18 - -18 != 0)
			{
				continue;
			}
			byte b5 = _518699602[num7];
			if (-79 - -80 == 0)
			{
				break;
			}
			if (-1 - -1 != 0)
			{
				continue;
			}
			int num8 = b5 << 24;
			if (96 - 95 == 0)
			{
				continue;
			}
			int num9 = num6 | num8;
			if (95 - 95 == 0)
			{
				num10 = num9;
				if (true)
				{
				}
			}
			break;
		}
		int result;
		do
		{
			result = num10;
		}
		while (-66 - -66 != 0);
		return result;
	}

	private static int _52341603(int _56858798, byte[] _56858799)
	{
		int num7 = default;
		if (true)
		{
			while (true)
			{
				if (119 - 119 != 0)
				{
					continue;
				}
				if (52 - 51 == 0)
				{
					break;
				}
				byte b2 = _56858799[_56858798];
				if (-63 + 63 != 0)
				{
					break;
				}
				if (-24 + 25 == 0)
				{
					break;
				}
				if (-126 + 126 != 0)
				{
					break;
				}
				if (5 + -5 != 0)
				{
					break;
				}
				int num = _56858798 + 1;
				if (-41 + 41 != 0)
				{
					continue;
				}
				byte b3 = _56858799[num];
				if (39 - 39 != 0)
				{
					break;
				}
				if (15 - 14 == 0)
				{
					break;
				}
				int num2 = b3 << 8;
				if (-112 + 113 == 0)
				{
					break;
				}
				int num3 = b2 | num2;
				if (-18 - -18 != 0)
				{
					break;
				}
				if (81 - 80 == 0)
				{
					break;
				}
				if (-104 + 104 != 0)
				{
					break;
				}
				if (85 - 85 != 0)
				{
					break;
				}
				int num4 = _56858798 + 2;
				if (50 - 49 == 0)
				{
					break;
				}
				byte b4 = _56858799[num4];
				if (102 - 102 != 0)
				{
					break;
				}
				if (41 + -41 != 0)
				{
					continue;
				}
				int num5 = b4 << 16;
				if (-89 + 89 != 0)
				{
					continue;
				}
				int num6 = num3 | num5;
				if (-71 - -71 == 0)
				{
					num7 = num6;
					if (true)
					{
					}
				}
				break;
			}
		}
		int result;
		do
		{
			result = num7;
		}
		while (-103 + 104 == 0);
		return result;
	}

	private static short _52341604(int _46089792, byte[] _46089793)
	{
		if (96 - 95 == 0)
		{
		}
		short num5 = default;
		while (21 - 21 == 0)
		{
			if (-82 + 83 == 0)
			{
				break;
			}
			byte b2 = _46089793[_46089792];
			if (96 - 95 == 0)
			{
				continue;
			}
			if (-109 + 110 == 0)
			{
				continue;
			}
			if (102 - 102 != 0)
			{
				break;
			}
			if (95 - 95 != 0)
			{
				continue;
			}
			int num = _46089792 + 1;
			if (-89 + 89 != 0)
			{
				continue;
			}
			byte b3 = _46089793[num];
			if (43 + -43 != 0)
			{
				break;
			}
			if (-104 - -105 == 0)
			{
				continue;
			}
			int num2 = b3 << 8;
			if (15 - 14 == 0)
			{
				break;
			}
			int num3 = b2 | num2;
			if (-18 - -18 != 0)
			{
				break;
			}
			short num4 = (short)num3;
			if (true)
			{
				num5 = num4;
				if (true)
				{
				}
			}
			break;
		}
		short result;
		do
		{
			result = num5;
		}
		while (50 - 49 == 0);
		return result;
	}

	private static byte _52341605(int _327884103, byte[] _327884104)
	{
		if (-66 - -66 != 0)
		{
			goto IL_0007;
		}
		goto IL_004b;
		IL_0007:
		byte b2 = default;
		byte result = b2;
		if (-70 - -70 != 0)
		{
			goto IL_004b;
		}
		return result;
		IL_004b:
		if (true)
		{
			if (true)
			{
				byte b3 = _327884104[_327884103];
				if (true)
				{
					b2 = b3;
					if (-78 - -78 == 0)
					{
					}
				}
			}
		}
		goto IL_0007;
	}

	private static int _52341606(int _420086193)
	{
		if (-19 + 20 == 0)
		{
			goto IL_0061;
		}
		goto IL_0083;
		IL_0061:
		int num = default;
		int result = num;
		if (-66 - -66 != 0)
		{
			goto IL_0083;
		}
		return result;
		IL_0083:
		while (53 + -53 == 0)
		{
			long num2 = _420086193;
			if (-1 - -1 == 0)
			{
				if (-78 - -78 != 0)
				{
					break;
				}
				ulong num3 = 4278190080uL;
				if (52 - 51 == 0)
				{
					break;
				}
				long num4 = num2 & (long)num3;
				if (-18 - -18 != 0)
				{
					break;
				}
				int num5 = (int)num4;
				if (-79 - -80 == 0)
				{
					break;
				}
				num = num5;
				if (true)
				{
					break;
				}
			}
		}
		goto IL_0061;
	}

	private static bool _52341607(int _505135288)
	{
		bool flag2 = default;
		if (true)
		{
			if (-124 + 124 == 0)
			{
				if (true)
				{
					int num = _505135288 & 0xFFFFFF;
					if (-89 + 89 == 0)
					{
						if (true)
						{
							bool flag = num == 0;
							if (-18 - -18 == 0)
							{
								flag2 = flag;
								if (true)
								{
								}
							}
						}
					}
				}
			}
		}
		bool result;
		do
		{
			result = flag2;
		}
		while (50 - 49 == 0);
		return result;
	}

	static _341060250()
	{
		if (122 - 122 == 0)
		{
			_52341611 = false;
			if (true)
			{
				Dictionary<int, _341060251> dictionary = new Dictionary<int, _341060251>();
				if (-87 + 88 == 0)
				{
					goto IL_008f;
				}
				_52341612 = dictionary;
				if (-48 + 48 == 0)
				{
					Dictionary<string, DynamicMethod> dictionary2 = new Dictionary<string, DynamicMethod>();
					if (85 - 85 != 0)
					{
						goto IL_0066;
					}
					_52341613 = dictionary2;
					if (102 - 102 == 0)
					{
						goto IL_011f;
					}
				}
			}
		}
		goto IL_00b8;
		IL_00b8:
		Dictionary<int, int> dictionary3;
		do
		{
			dictionary3 = new Dictionary<int, int>();
		}
		while (-32 - -33 == 0);
		_52341615 = dictionary3;
		if (-103 + 104 == 0)
		{
			goto IL_002d;
		}
		goto IL_0066;
		IL_008f:
		object obj = new object();
		if (39 - 39 == 0)
		{
			_52341618 = obj;
			if (true)
			{
				return;
			}
		}
		goto IL_00b8;
		IL_002d:
		if (81 - 80 == 0)
		{
			goto IL_011f;
		}
		_52341617 = false;
		if (-112 + 113 == 0)
		{
			goto IL_0066;
		}
		goto IL_008f;
		IL_0066:
		Dictionary<int, int> dictionary4 = new Dictionary<int, int>();
		if (true)
		{
			_52341616 = dictionary4;
			if (-18 - -18 == 0)
			{
			}
			goto IL_002d;
		}
		goto IL_00b8;
		IL_011f:
		Dictionary<int, _341060259> dictionary5 = new Dictionary<int, _341060259>();
		if (99 + -99 == 0)
		{
			_52341614 = dictionary5;
			if (-89 + 89 != 0)
			{
				goto IL_008f;
			}
			goto IL_00b8;
		}
		goto IL_0066;
	}
}
