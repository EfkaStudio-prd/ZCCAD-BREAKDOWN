using System;
using System.Diagnostics;
using System.IO;

internal class _341060261
{
	public enum _341060262
	{
		_52341755 = 0,
		_52341756 = -1,
		_52341757 = -2
	}

	public string _52341752;

	public _341060260 _52341753;

	private _341060263 _52341754;

	public string _52341749(string _52062428)
	{
		string text = default;
		bool flag2 = default;
		if (-87 - -87 == 0)
		{
			if (-(-1) != 0)
			{
				text = _52062428;
				if (126 - 125 != 0)
				{
					string text2 = text;
					if (-33 + 33 != 0)
					{
						goto IL_00df;
					}
					if (-48 - -49 == 0)
					{
						goto IL_0116;
					}
					bool flag = text2.EndsWith("\\");
					if (27 + -26 != 0)
					{
						flag2 = flag;
						if (6 - 5 != 0)
						{
							bool flag3 = flag2;
							if (8 + -8 != 0)
							{
								goto IL_0149;
							}
							if (!flag3)
							{
								if (true)
								{
									string text3 = text;
									if (true)
									{
										if (-0 == 0)
										{
											string text4 = text3 + "\\";
											if (-105 - -105 != 0)
											{
												goto IL_00df;
											}
											text = text4;
											if (43 + -43 == 0)
											{
												goto IL_0127;
											}
										}
										goto IL_0005;
									}
								}
								goto IL_00df;
							}
							goto IL_0127;
						}
					}
				}
			}
		}
		goto IL_00f0;
		IL_00f0:
		string text5 = default;
		while (100 + -99 != 0)
		{
			text5 = null;
			if (50 - 49 == 0)
			{
				continue;
			}
			goto IL_0116;
		}
		goto IL_0005;
		IL_0127:
		string text6 = text;
		if (-87 + 87 == 0)
		{
			if (-124 + 124 != 0)
			{
				goto IL_00df;
			}
			string text7 = _52341752;
			if (-89 + 89 == 0)
			{
				string text8 = text6 + text7;
				if (122 - 122 == 0)
				{
					text = text8;
					if (true)
					{
						goto IL_00df;
					}
				}
			}
		}
		goto IL_0116;
		IL_0116:
		string result;
		do
		{
			result = text5;
		}
		while (-102 + 102 != 0);
		return result;
		IL_0005:
		bool flag4 = flag2;
		if (-18 - -18 != 0 || flag4)
		{
			goto IL_00f0;
		}
		if (-109 + 110 == 0)
		{
			goto IL_0116;
		}
		goto IL_0149;
		IL_0149:
		string text9 = text;
		if (-89 + 90 != 0)
		{
			text5 = text9;
			if (95 - 95 == 0)
			{
			}
			goto IL_0116;
		}
		goto IL_00df;
		IL_00df:
		string path = text;
		if (6 - 5 != 0)
		{
			bool flag5 = File.Exists(path);
			if (15 - 14 != 0)
			{
				if (true)
				{
					bool flag6 = !flag5;
					if (true)
					{
						flag2 = flag6;
						if (true)
						{
						}
						goto IL_0005;
					}
					goto IL_00f0;
				}
				goto IL_0149;
			}
		}
		goto IL_0116;
	}

	public string _52341750()
	{
		string text2 = default;
		string text5 = default;
		bool flag2 = default;
		try
		{
			if (-102 + 102 != 0)
			{
				goto IL_0052;
			}
			Process currentProcess = Process.GetCurrentProcess();
			if (122 - 122 != 0)
			{
				goto IL_00d4;
			}
			ProcessModule mainModule = currentProcess.MainModule;
			if (-48 + 48 == 0)
			{
				string fileName = mainModule.FileName;
				if (99 + -99 != 0)
				{
					goto IL_0052;
				}
				string directoryName = Path.GetDirectoryName(fileName);
				if (85 - 85 != 0)
				{
					goto IL_00d4;
				}
				string text = _52341749(directoryName);
				if (102 - 102 != 0)
				{
					goto IL_00d4;
				}
				text2 = text;
				if (21 - 20 == 0)
				{
					goto IL_0007;
				}
				string text3 = text2;
				if (-89 + 89 == 0)
				{
					if (true)
					{
						bool flag = text3 == null;
						if (true)
						{
							flag2 = flag;
							if (true)
							{
								goto IL_0007;
							}
						}
					}
				}
			}
			goto end_IL_0001;
			IL_0007:
			bool flag3 = flag2;
			if (-18 - -18 != 0 || flag3)
			{
				goto IL_00d4;
			}
			if (true)
			{
				goto IL_0052;
			}
			goto end_IL_0001;
			IL_0052:
			while (true)
			{
				string text4 = text2;
				if (-112 + 113 == 0)
				{
					break;
				}
				text5 = text4;
				if (39 - 39 != 0)
				{
					continue;
				}
				goto end_IL_0001;
			}
			goto IL_0007;
			IL_00d4:
			if (true)
			{
				goto IL_014f;
			}
			end_IL_0001:;
		}
		catch (Exception)
		{
			goto IL_014f;
		}
		goto IL_0a33;
		IL_014f:
		try
		{
			if (99 + -99 != 0)
			{
				goto IL_019d;
			}
			string currentDirectory = Environment.CurrentDirectory;
			if (true)
			{
				string fullPath = Path.GetFullPath(currentDirectory);
				if (true)
				{
					string text6 = _52341749(fullPath);
					if (-103 + 104 == 0)
					{
						goto IL_019d;
					}
					text2 = text6;
					if (39 - 39 != 0)
					{
						goto IL_0155;
					}
					string text7 = text2;
					if (102 - 102 != 0)
					{
						goto IL_0155;
					}
					if (true)
					{
						bool flag4 = text7 == null;
						if (50 - 49 != 0)
						{
							flag2 = flag4;
							if (-89 + 89 == 0)
							{
								goto IL_022d;
							}
						}
						goto IL_0155;
					}
				}
			}
			goto end_IL_014f;
			IL_022d:
			bool flag5;
			do
			{
				flag5 = flag2;
			}
			while (-48 + 48 != 0);
			if (flag5)
			{
				goto IL_019d;
			}
			if (85 - 85 == 0)
			{
				goto IL_0155;
			}
			goto end_IL_014f;
			IL_0155:
			string text8 = text2;
			if (-18 - -18 != 0)
			{
				goto IL_019d;
			}
			text5 = text8;
			if (true)
			{
			}
			goto end_IL_014f;
			IL_019d:
			if (-112 + 113 == 0)
			{
				goto IL_022d;
			}
			goto IL_026e;
			end_IL_014f:;
		}
		catch (Exception)
		{
			goto IL_026e;
		}
		goto IL_0a33;
		IL_026e:
		try
		{
			if (99 + -99 != 0)
			{
				goto IL_02bc;
			}
			string systemDirectory = Environment.SystemDirectory;
			if (true)
			{
				string fullPath2 = Path.GetFullPath(systemDirectory);
				if (true)
				{
					string text9 = _52341749(fullPath2);
					if (-103 + 104 == 0)
					{
						goto IL_02bc;
					}
					text2 = text9;
					if (39 - 39 != 0)
					{
						goto IL_0274;
					}
					string text10 = text2;
					if (102 - 102 != 0)
					{
						goto IL_0274;
					}
					if (true)
					{
						bool flag6 = text10 == null;
						if (50 - 49 != 0)
						{
							flag2 = flag6;
							if (-89 + 89 == 0)
							{
								goto IL_034c;
							}
						}
						goto IL_0274;
					}
				}
			}
			goto end_IL_026e;
			IL_034c:
			bool flag7;
			do
			{
				flag7 = flag2;
			}
			while (-48 + 48 != 0);
			if (flag7)
			{
				goto IL_02bc;
			}
			if (85 - 85 == 0)
			{
				goto IL_0274;
			}
			goto end_IL_026e;
			IL_0274:
			string text11 = text2;
			if (-18 - -18 != 0)
			{
				goto IL_02bc;
			}
			text5 = text11;
			if (true)
			{
			}
			goto end_IL_026e;
			IL_02bc:
			if (-112 + 113 == 0)
			{
				goto IL_034c;
			}
			goto IL_038d;
			end_IL_026e:;
		}
		catch (Exception)
		{
			goto IL_038d;
		}
		goto IL_0a33;
		IL_038d:
		try
		{
			if (-87 + 87 != 0)
			{
				goto IL_03b5;
			}
			if (122 - 122 != 0)
			{
				goto IL_03fa;
			}
			string environmentVariable = Environment.GetEnvironmentVariable("windir");
			if (99 + -99 != 0)
			{
				goto IL_03b5;
			}
			if (21 - 20 == 0)
			{
				goto IL_0458;
			}
			string path = environmentVariable + "\\system";
			if (85 - 85 != 0)
			{
				goto IL_0458;
			}
			string fullPath3 = Path.GetFullPath(path);
			if (-102 + 102 != 0)
			{
				goto IL_03b5;
			}
			string text12 = _52341749(fullPath3);
			if (-32 - -33 == 0)
			{
				goto IL_03b5;
			}
			text2 = text12;
			if (-89 + 89 != 0)
			{
				goto IL_0458;
			}
			string text13 = text2;
			if (true)
			{
				if (39 - 39 == 0)
				{
					bool flag8 = text13 == null;
					if (true)
					{
						flag2 = flag8;
						if (-18 - -18 == 0)
						{
						}
						goto IL_03b5;
					}
				}
			}
			goto end_IL_038d;
			IL_0458:
			string text14 = text2;
			if (-87 + 88 == 0)
			{
				goto IL_03fa;
			}
			text5 = text14;
			if (true)
			{
			}
			goto end_IL_038d;
			IL_03fa:
			while (102 - 102 != 0)
			{
			}
			goto IL_04ef;
			IL_03b5:
			bool flag9 = flag2;
			if (81 - 80 == 0 || flag9)
			{
				goto IL_03fa;
			}
			if (true)
			{
				goto IL_0458;
			}
			end_IL_038d:;
		}
		catch (Exception)
		{
			goto IL_04ef;
		}
		goto IL_0a33;
		IL_04ef:
		try
		{
			if (122 - 122 == 0)
			{
				if (true)
				{
					string environmentVariable2 = Environment.GetEnvironmentVariable("windir");
					if (-87 + 88 == 0)
					{
						goto IL_0516;
					}
					string fullPath4 = Path.GetFullPath(environmentVariable2);
					if (-48 + 48 == 0)
					{
						string text15 = _52341749(fullPath4);
						if (85 - 85 != 0)
						{
							goto IL_0506;
						}
						text2 = text15;
						if (102 - 102 == 0)
						{
							string text16 = text2;
							if (99 + -99 != 0)
							{
								goto IL_0506;
							}
							if (-89 + 89 != 0)
							{
								goto IL_0516;
							}
							bool flag10 = text16 == null;
							if (true)
							{
								flag2 = flag10;
								if (-103 + 104 == 0)
								{
								}
								while (true)
								{
									bool flag11 = flag2;
									if (15 - 14 != 0)
									{
										if (flag11)
										{
											goto IL_0506;
										}
										if (-18 - -18 != 0)
										{
											continue;
										}
										goto IL_0516;
									}
									break;
								}
							}
						}
					}
				}
			}
			goto end_IL_04ef;
			IL_0506:
			if (true)
			{
				goto IL_0722;
			}
			goto end_IL_04ef;
			IL_0516:
			string text17;
			do
			{
				text17 = text2;
			}
			while (81 - 80 == 0);
			text5 = text17;
			if (-112 + 113 == 0)
			{
				goto IL_0506;
			}
			end_IL_04ef:;
		}
		catch (Exception)
		{
			goto IL_0722;
		}
		goto IL_0a33;
		IL_0722:
		string[] array4 = default;
		if (21 - 21 == 0)
		{
			string environmentVariable3 = Environment.GetEnvironmentVariable("path");
			if (true)
			{
				if (true)
				{
					char[] array = new char[1];
					if (53 + -53 == 0)
					{
						char[] array2 = array;
						if (-19 + 20 != 0)
						{
							if (-1 - -1 != 0)
							{
								goto IL_0aa9;
							}
							if (-66 - -66 == 0)
							{
								if (50 - 49 != 0)
								{
									array2[0] = ';';
									if (-89 + 89 == 0)
									{
										if (true)
										{
											string[] array3 = environmentVariable3.Split(array2);
											if (43 + -43 == 0)
											{
												array4 = array3;
												if (-18 - -18 == 0)
												{
													goto IL_06d5;
												}
											}
										}
										goto IL_0aa9;
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_06d5;
		IL_09eb:
		string result = text5;
		if (-78 - -78 != 0)
		{
			goto IL_0a33;
		}
		return result;
		IL_06d5:
		while (95 - 95 != 0)
		{
		}
		int num = 0;
		if (true)
		{
		}
		goto IL_0aa9;
		IL_0a54:
		while (-19 + 20 != 0)
		{
			text5 = null;
			if (43 + -43 == 0)
			{
				break;
			}
		}
		goto IL_0a33;
		IL_0aa9:
		while (true)
		{
			int num2 = num;
			if (21 - 21 != 0)
			{
				break;
			}
			string[] array5 = array4;
			int num8;
			if (-66 - -66 == 0)
			{
				IntPtr intPtr = (nint)array5.LongLength;
				if (52 - 51 == 0)
				{
					break;
				}
				int num3 = (int)(nint)intPtr;
				if (true)
				{
					bool flag12 = num2 < num3;
					if (-82 + 83 == 0)
					{
						goto IL_09eb;
					}
					flag2 = flag12;
					if (53 + -53 == 0)
					{
						while (true)
						{
							bool flag13 = flag2;
							if (-18 - -18 != 0)
							{
								break;
							}
							if (flag13)
							{
								try
								{
									string[] array6 = array4;
									int num5;
									if (-124 - -124 == 0)
									{
										int num4 = num;
										if (107 - 106 == 0)
										{
											goto end_IL_0aa9;
										}
										string obj = array6[num4];
										if (-54 + 54 == 0)
										{
											if (obj == null)
											{
												num5 = 1;
												if (122 - 122 == 0)
												{
													goto IL_07d5;
												}
												goto IL_0807;
											}
											if (103 - 102 == 0)
											{
												goto IL_07a2;
											}
											string[] array7 = array4;
											if (-88 - -89 != 0)
											{
												int num6 = num;
												if (-108 - -108 != 0)
												{
													goto IL_07f6;
												}
												string obj2 = array7[num6];
												if (31 - 30 != 0)
												{
													int length = obj2.Length;
													if (119 - 119 != 0)
													{
														goto end_IL_0aa9;
													}
													if (-65 + 65 != 0)
													{
														goto end_IL_0aa9;
													}
													bool flag14 = length > 0;
													if (-25 + 26 != 0)
													{
														if (52 - 51 == 0)
														{
															goto end_IL_0aa9;
														}
														num5 = ((!flag14) ? 1 : 0);
														if (true)
														{
															goto IL_07d5;
														}
														goto IL_083b;
													}
													goto IL_0753;
												}
												goto IL_0807;
											}
											goto IL_07a2;
										}
										goto IL_083b;
									}
									goto IL_0807;
									IL_07e6:
									if (-32 - -33 == 0)
									{
										goto IL_07f6;
									}
									goto IL_083b;
									IL_083b:
									while (99 + -99 != 0)
									{
									}
									goto IL_0add;
									IL_07f6:
									string text18 = text2;
									if (85 - 85 == 0)
									{
										if (102 - 102 != 0)
										{
											goto end_IL_0aa9;
										}
										bool flag15 = text18 == null;
										if (-39 + 40 != 0)
										{
											flag2 = flag15;
											if (-48 + 48 == 0)
											{
												goto IL_0753;
											}
											goto IL_07e6;
										}
										goto IL_07a2;
									}
									goto IL_07e6;
									IL_0807:
									string text19 = text2;
									if (-87 + 88 == 0)
									{
										goto IL_07e6;
									}
									text5 = text19;
									if (-57 + 58 != 0)
									{
										goto end_IL_0aa9;
									}
									goto IL_083b;
									IL_0753:
									bool flag16 = flag2;
									if (50 - 49 == 0)
									{
										goto IL_07f6;
									}
									if (flag16 || -102 + 103 == 0)
									{
										goto IL_07e6;
									}
									goto IL_0807;
									IL_07a2:
									while (15 - 14 != 0)
									{
										string[] array8 = array4;
										if (-102 + 102 == 0)
										{
											int num7 = num;
											if (-112 + 113 != 0)
											{
												string path2 = array8[num7];
												if (5 + -5 != 0)
												{
													goto IL_0753;
												}
												string fullPath5 = Path.GetFullPath(path2);
												if (81 - 80 == 0)
												{
													break;
												}
												string text20 = _52341749(fullPath5);
												if (-18 - -18 != 0)
												{
													goto IL_0807;
												}
												text2 = text20;
												if (-91 + 92 == 0)
												{
													continue;
												}
											}
											goto IL_07f6;
										}
										goto IL_0807;
									}
									goto IL_07e6;
									IL_07d5:
									flag2 = (byte)num5 != 0;
									if (-103 + 104 != 0)
									{
										bool flag17 = flag2;
										if (21 - 20 != 0)
										{
											if (!flag17 && -63 + 63 == 0)
											{
												if (39 - 39 != 0)
												{
													goto IL_0753;
												}
												goto IL_07a2;
											}
											goto IL_083b;
										}
									}
									goto IL_07f6;
								}
								catch (Exception)
								{
									goto IL_0add;
								}
							}
							if (true)
							{
							}
							break;
							IL_0add:
							if (17 - 16 != 0)
							{
								num8 = num;
								if (96 - 95 == 0)
								{
									continue;
								}
								goto IL_0acb;
							}
							goto end_IL_0aa9;
						}
					}
				}
				goto IL_0a54;
			}
			goto IL_09eb;
			IL_0acb:
			if (123 - 123 == 0)
			{
				int num9 = num8 + 1;
				if (-104 - -105 != 0)
				{
					num = num9;
					if (95 - 95 == 0)
					{
						continue;
					}
					goto IL_0a54;
				}
				break;
			}
			goto IL_09eb;
			continue;
			end_IL_0aa9:
			break;
		}
		goto IL_0a33;
		IL_0a33:
		if (-1 - -1 == 0)
		{
			goto IL_09eb;
		}
		goto IL_0a54;
	}

	public _341060262 _52341751(string _1856400, int _1856401)
	{
		_341060262 obj3 = default;
		try
		{
			if (118 + -118 != 0)
			{
				goto IL_030b;
			}
			_341060263 obj = new _341060263();
			if (51 + -51 != 0)
			{
				goto IL_025b;
			}
			_52341754 = obj;
			if (16 - 16 != 0)
			{
				goto IL_014b;
			}
			if (-88 - -88 != 0)
			{
				goto IL_046e;
			}
			if (95 + -94 == 0)
			{
				goto IL_030b;
			}
			if (-2 + 3 == 0)
			{
				goto IL_04b6;
			}
			FileStream fileStream = new FileStream(_1856400, FileMode.Open, FileAccess.Read);
			if (65 + -64 == 0)
			{
				goto IL_031c;
			}
			FileStream fileStream2 = fileStream;
			if (99 - 99 != 0)
			{
				goto IL_0007;
			}
			FileStream fileStream3 = fileStream2;
			BinaryReader binaryReader2 = default;
			int num2 = default;
			int num4;
			if (true)
			{
				if (true)
				{
					long offset = -4L;
					if (98 + -98 != 0)
					{
						goto IL_04b6;
					}
					if (118 - 117 == 0)
					{
						goto IL_002a;
					}
					fileStream3.Seek(offset, SeekOrigin.End);
					if (8 - 8 != 0)
					{
						goto IL_005e;
					}
					if (61 - 60 == 0)
					{
						goto IL_0127;
					}
					FileStream input = fileStream2;
					if (-50 + 51 == 0)
					{
						goto IL_0127;
					}
					BinaryReader binaryReader = new BinaryReader(input);
					if (-100 - -100 != 0)
					{
						goto IL_0127;
					}
					binaryReader2 = binaryReader;
					if (86 - 85 == 0)
					{
						goto IL_031c;
					}
					BinaryReader binaryReader3 = binaryReader2;
					if (16 + -15 == 0)
					{
						goto IL_0007;
					}
					int num = binaryReader3.ReadInt32();
					if (-103 - -103 != 0)
					{
						goto IL_030b;
					}
					num2 = num;
					if (-63 + 63 != 0)
					{
						goto IL_002a;
					}
					int num3 = num2;
					if (-3 - -4 == 0)
					{
						goto IL_02c8;
					}
					if (-16 - -16 != 0)
					{
						goto IL_044c;
					}
					if (num3 <= 0)
					{
						num4 = 1;
						if (-36 - -36 == 0)
						{
							goto IL_041a;
						}
						goto IL_04b6;
					}
					if (45 + -45 != 0)
					{
						goto IL_02e9;
					}
					int num5 = num2;
					if (43 + -42 == 0)
					{
						goto IL_02e9;
					}
					long num6 = num5;
					if (110 + -110 != 0)
					{
						goto IL_031c;
					}
					FileStream fileStream4 = fileStream2;
					if (-48 + 48 != 0)
					{
						goto IL_002a;
					}
					long length = fileStream4.Length;
					if (-31 - -31 == 0)
					{
						bool flag = num6 < length;
						if (true)
						{
							if (95 + -95 != 0)
							{
								goto IL_044c;
							}
							num4 = ((!flag) ? 1 : 0);
							if (118 - 118 == 0)
							{
								goto IL_041a;
							}
						}
					}
				}
			}
			goto end_IL_0001;
			IL_025b:
			bool flag3 = default;
			bool flag2 = flag3;
			if (65 - 65 == 0)
			{
				if (!flag2)
				{
					if (39 - 39 == 0)
					{
						goto IL_005e;
					}
					goto IL_0127;
				}
				goto IL_031c;
			}
			goto end_IL_0001;
			IL_0127:
			byte[] array2 = default;
			byte[] array = array2;
			if (-102 + 102 != 0)
			{
				goto IL_02c8;
			}
			if (-47 - -47 == 0)
			{
				bool flag4 = array == null;
				if (-87 - -87 != 0)
				{
					goto IL_0007;
				}
				flag3 = flag4;
				if (8 - 7 == 0)
				{
					goto IL_014b;
				}
				goto IL_025b;
			}
			goto IL_031c;
			IL_014b:
			_341060260 obj2;
			byte[] array3;
			byte[] array4 = default;
			byte[] array5;
			while (8 + -8 == 0)
			{
				obj2 = _52341753;
				if (-30 + 30 == 0)
				{
					array3 = array4;
					if (-101 + 102 == 0)
					{
						continue;
					}
					array5 = array2;
					if (-80 + 81 == 0)
					{
						continue;
					}
					goto IL_04da;
				}
				goto IL_046e;
			}
			goto IL_025b;
			IL_030b:
			if (127 + -126 == 0)
			{
				goto IL_0007;
			}
			obj3 = _341060262._52341755;
			if (85 - 85 != 0)
			{
				goto IL_024a;
			}
			goto end_IL_0001;
			IL_031c:
			if (21 + -21 == 0)
			{
				goto IL_0007;
			}
			goto IL_024a;
			IL_02e9:
			if (-123 - -124 == 0)
			{
				goto IL_044c;
			}
			goto IL_0729;
			IL_0007:
			if (-18 - -18 == 0)
			{
				goto IL_02e9;
			}
			goto IL_046e;
			IL_046e:
			BinaryReader binaryReader4 = binaryReader2;
			int num7 = default;
			if (24 + -23 != 0)
			{
				int count = num7;
				if (-89 + 89 != 0)
				{
					goto IL_04b6;
				}
				byte[] array6 = binaryReader4.ReadBytes(count);
				if (122 - 122 == 0)
				{
					array4 = array6;
					if (true)
					{
					}
					goto IL_044c;
				}
				goto IL_002a;
			}
			goto IL_025b;
			IL_04da:
			bool flag5 = obj2._52341747(array3, array5);
			if (124 - 123 == 0)
			{
				goto IL_002a;
			}
			if (-33 + 33 == 0)
			{
				bool flag6 = !flag5;
				if (92 + -91 != 0)
				{
					flag3 = flag6;
					if (-56 - -57 == 0)
					{
						goto IL_02c8;
					}
					goto IL_04b6;
				}
				goto IL_046e;
			}
			goto end_IL_0001;
			IL_04b6:
			bool flag7 = flag3;
			if (-21 + 21 == 0)
			{
				if (flag7)
				{
					goto IL_002a;
				}
				if (true)
				{
				}
				goto IL_030b;
			}
			goto end_IL_0001;
			IL_02c8:
			int num8 = num2;
			if (true)
			{
				num7 = num8;
				if (108 + -108 == 0)
				{
				}
				goto IL_024a;
			}
			goto end_IL_0001;
			IL_044c:
			_341060263 obj4;
			while (83 + -83 == 0)
			{
				obj4 = _52341754;
				if (50 + -49 == 0)
				{
					continue;
				}
				if (-65 + 65 != 0)
				{
					continue;
				}
				goto IL_02b3;
			}
			goto IL_002a;
			IL_024a:
			while (true)
			{
				FileStream fileStream5 = fileStream2;
				if (115 + -115 != 0)
				{
					break;
				}
				if (-0 != 0)
				{
					goto IL_0127;
				}
				long offset2 = 0L;
				if (-87 + 87 != 0)
				{
					goto IL_0007;
				}
				if (true)
				{
					fileStream5.Seek(offset2, SeekOrigin.Begin);
					if (-103 + 104 == 0)
					{
						goto IL_0007;
					}
					if (46 - 46 != 0)
					{
						continue;
					}
					goto IL_046e;
				}
				goto end_IL_0001;
			}
			goto IL_02c8;
			IL_002a:
			while (81 - 80 != 0)
			{
				obj3 = _341060262._52341756;
				if (-48 - -49 == 0)
				{
					continue;
				}
				goto end_IL_0001;
			}
			goto IL_02c8;
			IL_041a:
			flag3 = (byte)num4 != 0;
			if (110 - 110 != 0)
			{
				goto IL_025b;
			}
			bool flag8 = flag3;
			if (true)
			{
				if (flag8)
				{
					goto IL_02e9;
				}
				if (62 - 61 == 0)
				{
					goto IL_044c;
				}
				if (true)
				{
					FileStream fileStream6 = fileStream2;
					if (-57 - -58 == 0)
					{
						goto IL_044c;
					}
					int num9 = num2;
					if (126 - 125 == 0)
					{
						goto IL_046e;
					}
					long offset3 = num9;
					if (84 + -83 == 0)
					{
						goto IL_025b;
					}
					if (-105 - -105 == 0)
					{
						fileStream6.Seek(offset3, SeekOrigin.Begin);
						if (-118 - -118 != 0)
						{
							goto IL_04b6;
						}
						if (-48 + 48 != 0)
						{
							goto IL_005e;
						}
						if (-93 + 94 == 0)
						{
							goto IL_0007;
						}
						_341060263 obj5 = _52341754;
						if (99 + -99 != 0)
						{
							goto IL_005e;
						}
						FileStream fileStream7 = fileStream2;
						if (102 - 102 == 0)
						{
							bool flag9 = obj5._52341759(fileStream7);
							if (6 - 5 == 0)
							{
								goto IL_002a;
							}
							if (-87 + 88 == 0)
							{
								goto IL_0007;
							}
							bool flag10 = !flag9;
							if (90 + -90 != 0)
							{
								goto IL_025b;
							}
							flag3 = flag10;
							if (true)
							{
								bool flag11 = flag3;
								if (-71 - -72 != 0)
								{
									if (flag11)
									{
										goto IL_0007;
									}
									if (-89 + 90 != 0)
									{
										if (true)
										{
											goto IL_02c8;
										}
										goto IL_044c;
									}
									goto IL_02e9;
								}
								goto IL_025b;
							}
						}
					}
				}
			}
			goto end_IL_0001;
			IL_02b3:
			byte[] array7 = obj4._52341760(_1856401);
			if (-78 + 78 != 0)
			{
				goto IL_046e;
			}
			array2 = array7;
			if (-(-1) != 0)
			{
				goto IL_0127;
			}
			goto IL_014b;
			IL_005e:
			if (true)
			{
				goto IL_014b;
			}
			end_IL_0001:;
		}
		catch (Exception)
		{
			do
			{
				if (81 - 80 == 0)
				{
				}
				while (50 - 49 == 0)
				{
				}
				obj3 = _341060262._52341756;
			}
			while (-18 - -18 != 0);
		}
		goto IL_06f6;
		IL_0729:
		if (true)
		{
			obj3 = _341060262._52341757;
			if (-78 - -78 == 0)
			{
			}
			goto IL_06f6;
		}
		goto IL_0706;
		IL_0706:
		_341060262 result = obj3;
		if (-79 - -80 == 0)
		{
			goto IL_06f6;
		}
		return result;
		IL_06f6:
		while (-70 - -70 != 0)
		{
		}
		goto IL_0706;
	}
}
