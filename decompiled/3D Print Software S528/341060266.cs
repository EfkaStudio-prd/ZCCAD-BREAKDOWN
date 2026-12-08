using System;
using System.Collections;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Forms;

internal class _341060266
{
	public enum _341060267
	{
		_52341880 = 0,
		_52341881 = -1,
		_52341882 = -2,
		_52341883 = 1,
		_52341884 = 222,
		_52341885 = 2001
	}

	public enum _341060268
	{
		_52341886 = 1,
		_52341887,
		_52341888,
		_52341889,
		_52341890,
		_52341891,
		_52341892,
		_52341893,
		_52341894,
		_52341895,
		_52341896,
		_52341897,
		_52341898,
		_52341899,
		_52341900,
		_52341901,
		_52341902,
		_52341903,
		_52341904,
		_52341905,
		_52341906
	}

	public enum _341060269
	{
		_52341907 = 1000,
		_52341908 = 0,
		_52341909 = 1,
		_52341910 = 2,
		_52341911 = 3,
		_52341912 = 4,
		_52341913 = 5,
		_52341914 = 6,
		_52341915 = 100,
		_52341916 = 5001,
		_52341917 = 5002,
		_52341918 = 5003,
		_52341919 = 5004,
		_52341920 = 5005,
		_52341921 = 5006,
		_52341922 = 5007
	}

	public enum _341060270
	{
		_52341923 = 1,
		_52341924 = 2,
		_52341925 = 3,
		_52341926 = 4,
		_52341927 = 5,
		_52341928 = 6,
		_52341929 = 7,
		_52341930 = 8,
		_52341931 = 9,
		_52341932 = 10,
		_52341933 = 11,
		_52341934 = 12,
		_52341935 = 13,
		_52341936 = 14,
		_52341937 = 15,
		_52341938 = 16,
		_52341939 = 17,
		_52341940 = 18,
		_52341941 = 19,
		_52341942 = 2001,
		_52341943 = _52341942,
		_52341944 = 2002,
		_52341945 = 2003,
		_52341946 = 2004,
		_52341947 = 2005
	}

	public struct _341060271
	{
		public int _52341948;
	}

	public struct _341060272
	{
		public int _52341949;

		public IntPtr _52341950;
	}

	public struct _341060273
	{
		public IntPtr _52341951;
	}

	public struct _341060274
	{
		public IntPtr _52341952;

		public int _52341953;

		public int _52341954;
	}

	public struct _341060275
	{
		public int _52341955;

		public int _52341956;
	}

	public struct _341060276
	{
		public int _52341957;
	}

	public struct _341060277
	{
		public IntPtr _52341958;

		public int _52341959;

		public int _52341960;
	}

	public enum _341060278
	{
		_52341961 = 1,
		_52341962 = 2,
		_52341963 = 3,
		_52341964 = 4,
		_52341965 = 5,
		_52341966 = 6,
		_52341967 = 7,
		_52341968 = 8,
		_52341969 = 9,
		_52341970 = 10,
		_52341971 = 11,
		_52341972 = 2001,
		_52341973 = 2002
	}

	public struct _341060279
	{
		public int _52341974;

		public IntPtr _52341975;

		public int _52341976;
	}

	public struct _341060280
	{
		public IntPtr _52341977;
	}

	public struct _341060281
	{
		public _341060278 _52341978;

		public IntPtr _52341979;
	}

	public enum _341060282
	{
		_52341980,
		_52341981
	}

	public enum _341060283
	{
		_52341982 = 1,
		_52341983 = _52341982,
		_52341984 = 2,
		_52341985 = 4
	}

	public enum _341060284
	{
		_52341986 = 1,
		_52341987,
		_52341988,
		_52341989
	}

	public enum _341060285
	{
		_52341990 = 1,
		_52341991,
		_52341992,
		_52341993,
		_52341994
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct _341060286
	{
		public string _52341995;

		public string _52341996;

		public _341060285 _52341997;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct _341060287
	{
		public string _52341998;

		public string _52341999;

		public _341060285 _52342000;

		public uint _52342001;
	}

	public struct _341060288
	{
		public int _52342002;

		public _341060282 _52342003;
	}

	public struct _341060289
	{
		public int _52342004;

		public int _52342005;

		public _341060283 _52342006;
	}

	public struct _341060290
	{
		public int _52342007;

		public int _52342008;

		public int _52342009;

		public _341060284 _52342010;
	}

	public struct _341060291
	{
		public int _52342011;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct _341060292
	{
		public _341060267 _52342012;

		public string _52342013;
	}

	public struct _341060293
	{
		public byte _52342014;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct _341060294
	{
		public _341060269 _52342015;

		public string _52342016;
	}

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	public delegate _341060267 _341060295(_341060268 _797584642, IntPtr _797584643, IntPtr _797584644);

	public struct _341060296
	{
		[MarshalAs(UnmanagedType.FunctionPtr)]
		public _341060295 _52342017;

		public IntPtr _52342018;

		public int _52342019;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct _341060297
	{
		public IntPtr _52342020;

		public int _52342021;

		public IntPtr _52342022;

		public IntPtr _52342023;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct _341060298
	{
		public IntPtr _52342024;

		public uint _52342025;

		public uint _52342026;

		public IntPtr _52342027;

		public uint _52342028;

		public IntPtr _52342029;

		public uint _52342030;

		public int _52342031;
	}

	public struct _341060299
	{
		public int _52342032;

		public int _52342033;
	}

	public struct _341060300
	{
		public int _52342034;
	}

	public struct _341060301
	{
		public IntPtr _52342035;
	}

	private struct _341060302
	{
		public int _52342036;

		public int _52342037;
	}

	private enum _341060303
	{
		_52342038 = 0,
		_52342039 = 1,
		_52342040 = 2,
		_52342041 = 4,
		_52342042 = 0x10000000
	}

	[StructLayout(LayoutKind.Sequential)]
	public class _341060304
	{
		[StructLayout(LayoutKind.Sequential)]
		private class _341060305
		{
			public class _341060306
			{
				public int _52342063;

				public int _52342064;

				public string _52342065;

				private UnicodeEncoding _52342066;

				public _341060306(BinaryReader _234791976)
				{
					while (115 + -115 != 0)
					{
					}
					UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
					while (-87 - -87 != 0)
					{
					}
					_52342066 = unicodeEncoding;
					while (46 - 46 != 0)
					{
					}
					while (-33 + 33 != 0)
					{
					}
					base._002Ector();
					while (-56 - -57 == 0)
					{
					}
					while (6 - 5 == 0)
					{
					}
					while (-0 != 0)
					{
					}
					while (8 + -8 != 0)
					{
					}
					while (-101 + 102 == 0)
					{
					}
					int num = _234791976.ReadInt32();
					while (-(-1) == 0)
					{
					}
					_52342063 = num;
					while (99 + -99 != 0)
					{
					}
					while (-87 + 88 == 0)
					{
					}
					while (-32 - -33 == 0)
					{
					}
					int num2 = _234791976.ReadInt32();
					while (-105 - -105 != 0)
					{
					}
					_52342064 = num2;
					while (-103 + 104 == 0)
					{
					}
					while (-89 + 89 != 0)
					{
					}
					while (126 - 125 == 0)
					{
					}
					UnicodeEncoding unicodeEncoding2 = _52342066;
					while (-87 + 87 != 0)
					{
					}
					while (39 - 39 != 0)
					{
					}
					while (15 - 14 == 0)
					{
					}
					byte[] bytes = _234791976.ReadBytes(512);
					while (21 - 20 == 0)
					{
					}
					string text = unicodeEncoding2.GetString(bytes);
					while (-112 + 113 == 0)
					{
					}
					while (81 - 80 == 0)
					{
					}
					char[] array = new char[2];
					while (-18 - -18 != 0)
					{
					}
					char[] array2 = array;
					while (122 - 122 != 0)
					{
					}
					while (-89 + 90 == 0)
					{
					}
					while (-102 + 102 != 0)
					{
					}
					while (102 - 102 != 0)
					{
					}
					array2[1] = ' ';
					while (85 - 85 != 0)
					{
					}
					while (50 - 49 == 0)
					{
					}
					string text2 = text.TrimEnd(array2);
					while (27 + -26 == 0)
					{
					}
					_52342065 = text2;
					while (-48 - -49 == 0)
					{
					}
					while (-48 + 48 != 0)
					{
					}
				}
			}

			public ArrayList _52342061;

			public string _52342062;

			public _341060305(BinaryReader _248515462)
			{
				while (-89 - -90 == 0)
				{
				}
				ArrayList arrayList = new ArrayList();
				while (-55 - -56 == 0)
				{
				}
				_52342061 = arrayList;
				while (-115 + 115 != 0)
				{
				}
				while (52 - 51 == 0)
				{
				}
				base._002Ector();
				while (-20 + 21 == 0)
				{
				}
				while (-13 - -13 != 0)
				{
				}
				while (103 + -102 == 0)
				{
				}
				while (-31 - -31 != 0)
				{
				}
				int num = _248515462.ReadInt32();
				while (62 - 62 != 0)
				{
				}
				int num2 = num;
				while (82 - 81 == 0)
				{
				}
				while (-109 - -109 != 0)
				{
				}
				int num3 = _248515462.ReadInt32();
				while (103 + -102 == 0)
				{
				}
				int num4 = num3;
				while (87 - 87 != 0)
				{
				}
				while (33 + -33 != 0)
				{
				}
				int num5 = _248515462.ReadInt32();
				while (-127 - -127 != 0)
				{
				}
				int num6 = num5;
				while (105 + -105 != 0)
				{
				}
				UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
				while (88 - 87 == 0)
				{
				}
				UnicodeEncoding unicodeEncoding2 = unicodeEncoding;
				while (60 + -59 == 0)
				{
				}
				while (111 - 110 == 0)
				{
				}
				while (9 - 8 == 0)
				{
				}
				while (107 - 106 == 0)
				{
				}
				while (-88 - -89 == 0)
				{
				}
				byte[] bytes = _248515462.ReadBytes(512);
				while (-108 - -108 != 0)
				{
				}
				string text = unicodeEncoding2.GetString(bytes);
				while (-54 + 54 != 0)
				{
				}
				while (31 - 30 == 0)
				{
				}
				char[] array = new char[2];
				while (-40 + 41 == 0)
				{
				}
				char[] array2 = array;
				while (-77 - -77 != 0)
				{
				}
				while (-65 - -65 != 0)
				{
				}
				while (-51 - -52 == 0)
				{
				}
				while (-102 + 102 != 0)
				{
				}
				array2[1] = ' ';
				while (77 - 77 != 0)
				{
				}
				while (-101 + 102 == 0)
				{
				}
				string text2 = text.TrimEnd(array2);
				while (8 + -8 != 0)
				{
				}
				_52342062 = text2;
				while (-13 + 14 == 0)
				{
				}
				while (118 + -117 == 0)
				{
				}
				_52341870 = (_341060303)num2;
				while (39 - 39 != 0)
				{
				}
				while (15 - 14 == 0)
				{
				}
				int num7 = 0;
				while (-102 + 103 == 0)
				{
				}
				while (true)
				{
					int num8 = num7;
					while (-105 - -105 != 0)
					{
					}
					while (99 + -99 != 0)
					{
					}
					bool flag = num8 < num4;
					while (-124 + 124 != 0)
					{
					}
					bool flag2 = flag;
					while (-87 + 88 == 0)
					{
					}
					bool flag3 = flag2;
					while (12 + -11 == 0)
					{
					}
					if (!flag3)
					{
						break;
					}
					while (66 - 65 == 0)
					{
					}
					ArrayList arrayList2 = _52342061;
					while (103 - 102 == 0)
					{
					}
					while (-112 + 113 == 0)
					{
					}
					_341060306 value = new _341060306(_248515462);
					while (85 - 85 != 0)
					{
					}
					arrayList2.Add(value);
					while (-61 - -62 == 0)
					{
					}
					while (81 - 80 == 0)
					{
					}
					int num9 = num7;
					while (-39 + 40 == 0)
					{
					}
					while (-18 - -18 != 0)
					{
					}
					int num10 = num9 + 1;
					while (-48 + 48 != 0)
					{
					}
					num7 = num10;
					while (102 - 102 != 0)
					{
					}
				}
				while (-60 + 60 != 0)
				{
				}
				while (true)
				{
					int num11 = num7;
					while (-89 + 89 != 0)
					{
					}
					while (-103 + 104 == 0)
					{
					}
					bool flag4 = num11 < 128;
					while (9 + -9 != 0)
					{
					}
					bool flag2 = flag4;
					while (-87 + 87 != 0)
					{
					}
					bool flag5 = flag2;
					while (-91 + 92 == 0)
					{
					}
					if (!flag5)
					{
						break;
					}
					while (-32 - -33 == 0)
					{
					}
					new _341060306(_248515462);
					while (27 + -26 == 0)
					{
					}
					while (50 - 49 == 0)
					{
					}
					int num12 = num7;
					while (-57 + 58 == 0)
					{
					}
					while (-89 + 90 == 0)
					{
					}
					int num13 = num12 + 1;
					while (-124 - -124 != 0)
					{
					}
					num7 = num13;
					while (65 + -64 == 0)
					{
					}
				}
				while (122 - 122 != 0)
				{
				}
				while (21 - 20 == 0)
				{
				}
			}
		}

		private byte[] _52342047;

		private int _52342048;

		private int _52342049;

		private short _52342050;

		private _341060305 _52342051;

		private int _52342052;

		private byte[] _52342053;

		private int _52342054;

		private int _52342055;

		private int _52342056;

		private int _52342057;

		private int _52342058;

		private int _52342059;

		private int _52342060;

		public _341060304(BinaryReader _77835370)
		{
			while (-41 - -41 != 0)
			{
			}
			base._002Ector();
			while (85 + -85 != 0)
			{
			}
			while (-72 + 72 != 0)
			{
			}
			while (99 - 98 == 0)
			{
			}
			while (-128 + -127 == 0)
			{
			}
			while (78 + -78 != 0)
			{
			}
			while (-70 - -71 == 0)
			{
			}
			byte[] array = _77835370.ReadBytes(3172);
			while (84 + -83 == 0)
			{
			}
			_52342047 = array;
			while (50 + -49 == 0)
			{
			}
			while (20 + -19 == 0)
			{
			}
			while (-42 + 43 == 0)
			{
			}
			int num = _77835370.ReadInt32();
			while (55 + -54 == 0)
			{
			}
			_52342048 = num;
			while (-48 + 48 != 0)
			{
			}
			while (110 + -110 != 0)
			{
			}
			while (95 + -95 != 0)
			{
			}
			int num2 = _77835370.ReadInt32();
			while (92 + -91 == 0)
			{
			}
			_52342049 = num2;
			while (-120 - -121 == 0)
			{
			}
			while (62 - 61 == 0)
			{
			}
			while (118 - 118 != 0)
			{
			}
			short num3 = _77835370.ReadInt16();
			while (96 - 95 == 0)
			{
			}
			_52342050 = num3;
			while (-71 - -72 == 0)
			{
			}
			while (90 + -90 != 0)
			{
			}
			while (46 - 46 != 0)
			{
			}
			_341060305 obj = new _341060305(_77835370);
			while (-0 != 0)
			{
			}
			_52342051 = obj;
			while (115 + -115 != 0)
			{
			}
			while (104 + -103 == 0)
			{
			}
			while (-78 + 78 != 0)
			{
			}
			int num4 = _77835370.ReadInt32();
			while (-87 - -87 != 0)
			{
			}
			_52342052 = num4;
			while (-102 + 102 != 0)
			{
			}
			while (-102 + 102 != 0)
			{
			}
			while (-93 + 94 == 0)
			{
			}
			while (-101 + 102 == 0)
			{
			}
			byte[] array2 = _77835370.ReadBytes(2049);
			while (8 + -8 != 0)
			{
			}
			_52342053 = array2;
			while (65 - 65 != 0)
			{
			}
			while (-33 + 33 != 0)
			{
			}
			while (39 - 39 != 0)
			{
			}
			int num5 = _77835370.ReadInt32();
			while (15 - 14 == 0)
			{
			}
			_52342054 = num5;
			while (-56 - -57 == 0)
			{
			}
			while (-48 - -49 == 0)
			{
			}
			_77835370.ReadInt32();
			while (8 - 7 == 0)
			{
			}
			while (-(-1) == 0)
			{
			}
			while (-112 + 113 == 0)
			{
			}
			_77835370.ReadInt32();
			while (85 - 85 != 0)
			{
			}
			while (-(-1) == 0)
			{
			}
			while (81 - 80 == 0)
			{
			}
			while (-30 + 30 != 0)
			{
			}
			int num6 = _77835370.ReadInt32();
			while (-18 - -18 != 0)
			{
			}
			_52342057 = num6;
			while (-48 + 48 != 0)
			{
			}
			while (102 - 102 != 0)
			{
			}
			_77835370.ReadInt32();
			while (-105 - -105 != 0)
			{
			}
			while (99 + -99 != 0)
			{
			}
			while (35 - 34 == 0)
			{
			}
			while (-87 + 88 == 0)
			{
			}
			int num7 = _77835370.ReadInt32();
			while (127 + -126 == 0)
			{
			}
			_52342059 = num7;
			while (-123 - -124 == 0)
			{
			}
			while (6 - 5 == 0)
			{
			}
			while (-32 - -33 == 0)
			{
			}
			int num8 = _77835370.ReadInt32();
			while (27 + -26 == 0)
			{
			}
			_52342060 = num8;
			while (50 - 49 == 0)
			{
			}
			while (126 - 125 == 0)
			{
			}
			int num9 = _52342059;
			while (-89 + 90 == 0)
			{
			}
			while (-47 - -47 != 0)
			{
			}
			bool flag = num9 == 0;
			while (-36 - -36 != 0)
			{
			}
			bool flag2 = flag;
			while (-89 + 89 != 0)
			{
			}
			bool flag3 = flag2;
			while (-103 + 104 == 0)
			{
			}
			if (!flag3)
			{
				while (21 + -21 != 0)
				{
				}
				_341060303 obj2 = _52341870;
				while (-87 + 87 != 0)
				{
				}
				while (77 + -76 == 0)
				{
				}
				_341060303 num10 = obj2 | _341060303._52342042;
				while (122 - 122 != 0)
				{
				}
				_52341870 = num10;
				while (21 - 20 == 0)
				{
				}
			}
			while (92 + -91 == 0)
			{
			}
		}

		public string _52342043(int _371499468)
		{
			string text = default;
			if (39 - 39 == 0)
			{
				if (102 - 102 != 0)
				{
					goto IL_003f;
				}
				text = "Unknown error";
				if (true)
				{
				}
			}
			goto IL_001a;
			IL_001a:
			if (true)
			{
			}
			goto IL_003f;
			IL_003f:
			if (-89 + 89 == 0)
			{
				_341060305 obj = _52342051;
				if (-18 - -18 == 0)
				{
					ArrayList arrayList = obj._52342061;
					if (true)
					{
						IEnumerator enumerator = arrayList.GetEnumerator();
						if (true)
						{
							IEnumerator enumerator2 = enumerator;
							try
							{
								bool flag2 = default;
								_341060305._341060306 obj3 = default;
								while (true)
								{
									IL_00ba:
									if (-79 - -80 == 0)
									{
										goto IL_0172;
									}
									bool flag = enumerator2.MoveNext();
									if (-11 - -12 != 0)
									{
										flag2 = flag;
										if (-1 - -1 != 0)
										{
											goto IL_00cb;
										}
										goto IL_0215;
									}
									continue;
									IL_00cb:
									if (-78 - -78 == 0)
									{
									}
									goto IL_01c8;
									IL_01c8:
									while (true)
									{
										_341060305._341060306 obj2 = obj3;
										if (17 - 16 == 0)
										{
											break;
										}
										string text2 = obj2._52342065;
										if (52 - 51 != 0)
										{
											if (53 + -53 == 0)
											{
												char[] array = new char[1];
												if (-22 - -23 == 0)
												{
													break;
												}
												char[] trimChars = array;
												if (-19 + 20 == 0)
												{
													break;
												}
												if (-70 - -70 != 0)
												{
													break;
												}
												string text3 = text2.Trim(trimChars);
												if (-81 + 81 == 0)
												{
													text = text3;
													if (21 - 21 == 0)
													{
														goto end_IL_00ba;
													}
													continue;
												}
												goto IL_0215;
											}
										}
										goto IL_00cb;
									}
									goto IL_0172;
									IL_0215:
									bool flag4;
									while (true)
									{
										bool flag3 = flag2;
										if (17 - 16 == 0)
										{
											break;
										}
										if (!flag3)
										{
											if (95 - 95 != 0)
											{
												break;
											}
											goto end_IL_00ba;
										}
										if (-46 + 46 == 0)
										{
											object current = enumerator2.Current;
											if (-2 + 2 != 0)
											{
												goto end_IL_00ba;
											}
											_341060305._341060306 obj4 = (_341060305._341060306)current;
											if (30 + -29 == 0)
											{
												goto end_IL_00ba;
											}
											obj3 = obj4;
											if (-96 + 97 == 0)
											{
												break;
											}
											if (89 - 89 != 0)
											{
												goto end_IL_00ba;
											}
											_341060305._341060306 obj5 = obj3;
											if (101 + -101 == 0)
											{
												int num = obj5._52342063;
												if (-64 + 65 != 0)
												{
													int num2 = _371499468;
													if (96 - 95 != 0)
													{
														flag4 = num == num2;
														if (-82 + 83 == 0)
														{
															goto end_IL_00ba;
														}
														if (123 - 123 != 0)
														{
															continue;
														}
														goto IL_0203;
													}
													break;
												}
												continue;
											}
											goto IL_00ba;
										}
										goto IL_00cb;
									}
									goto IL_01c8;
									IL_0203:
									bool flag5 = !flag4;
									if (86 + -85 == 0)
									{
										goto IL_0172;
									}
									flag2 = flag5;
									if (-62 - -62 == 0)
									{
										bool flag6 = flag2;
										if (-66 - -66 != 0)
										{
											continue;
										}
										if (flag6)
										{
											goto IL_0172;
										}
										if (43 + -43 == 0)
										{
										}
									}
									goto IL_00cb;
									IL_0172:
									if (true)
									{
										continue;
									}
									goto IL_0215;
									continue;
									end_IL_00ba:
									break;
								}
							}
							finally
							{
								IDisposable obj6 = enumerator2 as IDisposable;
								while (85 - 85 != 0)
								{
								}
								IDisposable disposable = obj6;
								while (-103 + 104 == 0)
								{
								}
								while (102 - 102 != 0)
								{
								}
								while (39 - 39 != 0)
								{
								}
								bool flag7 = disposable == null;
								while (15 - 14 == 0)
								{
								}
								bool flag2 = flag7;
								while (-18 - -18 != 0)
								{
								}
								bool flag8 = flag2;
								while (81 - 80 == 0)
								{
								}
								if (!flag8)
								{
									while (-112 + 113 == 0)
									{
									}
									while (50 - 49 == 0)
									{
									}
									disposable.Dispose();
									while (-32 - -33 == 0)
									{
									}
									while (-89 + 89 != 0)
									{
									}
								}
							}
							string text4 = text;
							string text7 = default;
							if (true)
							{
								if (53 + -53 == 0)
								{
									if (-1 - -1 == 0)
									{
										if (-78 - -78 == 0)
										{
											string text5 = _371499468.ToString("0000");
											if (true)
											{
												if (-18 - -18 == 0)
												{
													string text6 = text4 + " (H" + text5 + ")";
													if (true)
													{
														text7 = text6;
														if (true)
														{
														}
													}
												}
											}
										}
									}
								}
							}
							string result;
							do
							{
								result = text7;
							}
							while (-66 - -66 != 0);
							return result;
						}
					}
				}
			}
			goto IL_001a;
		}

		public string _52342044(int _22132572)
		{
			string text = default;
			if (39 - 39 == 0)
			{
				if (102 - 102 != 0)
				{
					goto IL_003f;
				}
				text = "Unknown error";
				if (true)
				{
				}
			}
			goto IL_001a;
			IL_001a:
			if (true)
			{
			}
			goto IL_003f;
			IL_003f:
			if (-89 + 89 == 0)
			{
				_341060305 obj = _52342051;
				if (-18 - -18 == 0)
				{
					ArrayList arrayList = obj._52342061;
					if (true)
					{
						IEnumerator enumerator = arrayList.GetEnumerator();
						if (true)
						{
							IEnumerator enumerator2 = enumerator;
							try
							{
								bool flag2 = default;
								_341060305._341060306 obj3 = default;
								while (true)
								{
									IL_00ba:
									if (-79 - -80 == 0)
									{
										goto IL_0172;
									}
									bool flag = enumerator2.MoveNext();
									if (-11 - -12 != 0)
									{
										flag2 = flag;
										if (-1 - -1 != 0)
										{
											goto IL_00cb;
										}
										goto IL_0215;
									}
									continue;
									IL_00cb:
									if (-78 - -78 == 0)
									{
									}
									goto IL_01c8;
									IL_01c8:
									while (true)
									{
										_341060305._341060306 obj2 = obj3;
										if (17 - 16 == 0)
										{
											break;
										}
										string text2 = obj2._52342065;
										if (52 - 51 != 0)
										{
											if (53 + -53 == 0)
											{
												char[] array = new char[1];
												if (-22 - -23 == 0)
												{
													break;
												}
												char[] trimChars = array;
												if (-19 + 20 == 0)
												{
													break;
												}
												if (-70 - -70 != 0)
												{
													break;
												}
												string text3 = text2.Trim(trimChars);
												if (-81 + 81 == 0)
												{
													text = text3;
													if (21 - 21 == 0)
													{
														goto end_IL_00ba;
													}
													continue;
												}
												goto IL_0215;
											}
										}
										goto IL_00cb;
									}
									goto IL_0172;
									IL_0215:
									bool flag4;
									while (true)
									{
										bool flag3 = flag2;
										if (17 - 16 == 0)
										{
											break;
										}
										if (!flag3)
										{
											if (95 - 95 != 0)
											{
												break;
											}
											goto end_IL_00ba;
										}
										if (-46 + 46 == 0)
										{
											object current = enumerator2.Current;
											if (-2 + 2 != 0)
											{
												goto end_IL_00ba;
											}
											_341060305._341060306 obj4 = (_341060305._341060306)current;
											if (30 + -29 == 0)
											{
												goto end_IL_00ba;
											}
											obj3 = obj4;
											if (-96 + 97 == 0)
											{
												break;
											}
											if (89 - 89 != 0)
											{
												goto end_IL_00ba;
											}
											_341060305._341060306 obj5 = obj3;
											if (101 + -101 == 0)
											{
												int num = obj5._52342063;
												if (-64 + 65 != 0)
												{
													if (96 - 95 != 0)
													{
														flag4 = num == _22132572;
														if (-82 + 83 == 0)
														{
															goto end_IL_00ba;
														}
														if (123 - 123 != 0)
														{
															continue;
														}
														goto IL_0203;
													}
													break;
												}
												continue;
											}
											goto IL_00ba;
										}
										goto IL_00cb;
									}
									goto IL_01c8;
									IL_0203:
									bool flag5 = !flag4;
									if (86 + -85 == 0)
									{
										goto IL_0172;
									}
									flag2 = flag5;
									if (-62 - -62 == 0)
									{
										bool flag6 = flag2;
										if (-66 - -66 != 0)
										{
											continue;
										}
										if (flag6)
										{
											goto IL_0172;
										}
										if (43 + -43 == 0)
										{
										}
									}
									goto IL_00cb;
									IL_0172:
									if (true)
									{
										continue;
									}
									goto IL_0215;
									continue;
									end_IL_00ba:
									break;
								}
							}
							finally
							{
								IDisposable obj6 = enumerator2 as IDisposable;
								while (85 - 85 != 0)
								{
								}
								IDisposable disposable = obj6;
								while (-103 + 104 == 0)
								{
								}
								while (102 - 102 != 0)
								{
								}
								while (39 - 39 != 0)
								{
								}
								bool flag7 = disposable == null;
								while (15 - 14 == 0)
								{
								}
								bool flag2 = flag7;
								while (-18 - -18 != 0)
								{
								}
								bool flag8 = flag2;
								while (81 - 80 == 0)
								{
								}
								if (!flag8)
								{
									while (-112 + 113 == 0)
									{
									}
									while (50 - 49 == 0)
									{
									}
									disposable.Dispose();
									while (-32 - -33 == 0)
									{
									}
									while (-89 + 89 != 0)
									{
									}
								}
							}
							string text4 = text;
							string text5 = default;
							if (-78 - -78 == 0)
							{
								text5 = text4;
								if (true)
								{
								}
							}
							string result;
							do
							{
								result = text5;
							}
							while (-70 - -70 != 0);
							return result;
						}
					}
				}
			}
			goto IL_001a;
		}

		public string _52342045()
		{
			if (-66 - -66 != 0)
			{
				goto IL_0007;
			}
			goto IL_0052;
			IL_0007:
			string text = default;
			string result = text;
			if (-70 - -70 != 0)
			{
				goto IL_0052;
			}
			return result;
			IL_0052:
			if (true)
			{
				_341060305 obj = _52342051;
				if (true)
				{
					string text2 = obj._52342062;
					if (true)
					{
						text = text2;
						if (-78 - -78 == 0)
						{
						}
					}
				}
			}
			goto IL_0007;
		}

		public int _52342046()
		{
			int num2 = default;
			if (true)
			{
				int num;
				while (true)
				{
					if (-89 + 89 == 0)
					{
						num = _52342060;
						if (true)
						{
							break;
						}
					}
				}
				num2 = num;
				if (true)
				{
				}
			}
			int result;
			do
			{
				result = num2;
			}
			while (-18 - -18 != 0);
			return result;
		}
	}

	public class _341060307
	{
		public static BinaryReader _52342067(BinaryReader _285022360)
		{
			bool flag3 = default;
			uint num4 = default;
			int num6 = default;
			_341060330 obj2 = default;
			int num7 = default;
			if (-102 - -102 == 0)
			{
				BinaryReader binaryReader = _285022360;
				if (-123 - -124 == 0)
				{
					goto IL_03d0;
				}
				uint num = binaryReader.ReadUInt32();
				if (56 + -56 != 0)
				{
					goto IL_0194;
				}
				uint num2 = num;
				if (-83 + 83 != 0)
				{
					goto IL_0065;
				}
				if (-106 - -106 != 0)
				{
					goto IL_0261;
				}
				if (59 + -59 != 0)
				{
					goto IL_051e;
				}
				bool flag = num2 == 1280986417;
				if (71 + -70 == 0)
				{
					goto IL_00c3;
				}
				if (-89 - -90 == 0)
				{
					goto IL_022a;
				}
				bool flag2 = !flag;
				if (118 + -117 != 0)
				{
					flag3 = flag2;
					if (106 - 106 != 0)
					{
						goto IL_0261;
					}
					bool flag4 = flag3;
					if (-115 + 115 != 0)
					{
						goto IL_02d3;
					}
					if (!flag4)
					{
						if (-13 - -13 == 0)
						{
							if (62 - 62 != 0)
							{
								goto IL_0261;
							}
							BinaryReader binaryReader2 = _285022360;
							if (-30 + 31 != 0)
							{
								uint num3 = binaryReader2.ReadUInt32();
								if (-43 + 43 == 0)
								{
									num4 = num3;
									if (39 - 38 == 0)
									{
										goto IL_0065;
									}
									BinaryReader binaryReader3 = _285022360;
									if (-40 + 41 != 0)
									{
										int num5 = binaryReader3.ReadInt32();
										if (87 - 87 != 0)
										{
											goto IL_00c3;
										}
										num6 = num5;
										if (74 - 74 != 0)
										{
											goto IL_03d0;
										}
										_341060330 obj = new _341060330();
										if (0 + 0 != 0)
										{
											goto IL_0261;
										}
										obj2 = obj;
										if (-101 - -101 != 0)
										{
											goto IL_0182;
										}
										BinaryReader binaryReader4 = _285022360;
										if (54 + -54 == 0)
										{
											if (12 + -11 != 0)
											{
												byte[] array = binaryReader4.ReadBytes(5);
												if (43 + -43 != 0)
												{
													goto IL_02d3;
												}
												byte[] decoderProperties = array;
												if (-26 + 26 == 0)
												{
													_341060330 obj3 = obj2;
													if (-113 + 113 != 0)
													{
														goto IL_0194;
													}
													if (73 - 72 == 0)
													{
														goto IL_02d3;
													}
													obj3.SetDecoderProperties(decoderProperties);
													if (28 + -28 != 0)
													{
														goto IL_051e;
													}
													if (111 + -111 != 0)
													{
														goto IL_03d0;
													}
													if (-114 - -115 == 0)
													{
														goto IL_0065;
													}
													num7 = 0;
													if (-65 + 65 == 0)
													{
														goto IL_00c3;
													}
												}
												goto IL_022a;
											}
											goto IL_0065;
										}
									}
									goto IL_01cd;
								}
								goto IL_022a;
							}
						}
						goto IL_00e6;
					}
				}
			}
			goto IL_01cd;
			IL_022a:
			BinaryReader binaryReader5 = _285022360;
			byte[] array3 = default;
			if (27 - 27 == 0)
			{
				int count = num6;
				if (-18 - -18 != 0)
				{
					goto IL_0182;
				}
				byte[] array2 = binaryReader5.ReadBytes(count);
				if (102 - 102 != 0)
				{
					goto IL_0065;
				}
				array3 = array2;
				if (99 + -99 != 0)
				{
					goto IL_051e;
				}
			}
			goto IL_02d3;
			IL_00c3:
			int num8 = num7;
			if (85 - 85 != 0)
			{
				goto IL_03f6;
			}
			if (true)
			{
				bool flag5 = num8 < 8;
				if (-112 + 113 == 0)
				{
					goto IL_0182;
				}
				flag3 = flag5;
				if (-45 - -45 == 0)
				{
					goto IL_00e6;
				}
				goto IL_01cd;
			}
			goto IL_0261;
			IL_02d3:
			uint num9 = num4;
			byte[] array5 = default;
			if (21 + -20 != 0)
			{
				nuint num10 = num9;
				if (-87 + 88 == 0)
				{
					goto IL_01cd;
				}
				byte[] array4 = new byte[num10];
				if (-114 + 114 == 0)
				{
					array5 = array4;
					if (-63 + 63 == 0)
					{
						goto IL_03d0;
					}
					goto IL_051e;
				}
				goto IL_0478;
			}
			goto IL_0065;
			IL_01cd:
			BinaryReader binaryReader6 = _285022360;
			if (89 - 89 != 0)
			{
				goto IL_0182;
			}
			Stream baseStream = binaryReader6.BaseStream;
			if (45 - 45 == 0)
			{
				if (-102 + 102 == 0)
				{
					long offset = 0L;
					if (10 + -10 != 0)
					{
						goto IL_0182;
					}
					if (-97 + 98 == 0)
					{
						goto IL_00e6;
					}
					baseStream.Seek(offset, SeekOrigin.Begin);
					if (119 - 119 == 0)
					{
						if (39 - 39 == 0)
						{
							goto IL_0065;
						}
						goto IL_0194;
					}
				}
				goto IL_03d0;
			}
			goto IL_00c3;
			IL_03d0:
			_341060330 obj4;
			MemoryStream memoryStream;
			while (true)
			{
				obj4 = obj2;
				if (119 + -119 == 0)
				{
					byte[] buffer = array3;
					if (-32 - -33 == 0)
					{
						break;
					}
					memoryStream = new MemoryStream(buffer);
					if (54 + -53 == 0)
					{
						continue;
					}
					goto IL_016e;
				}
				break;
			}
			goto IL_0261;
			IL_051e:
			while (-65 - -65 != 0)
			{
			}
			goto IL_03f6;
			IL_0261:
			int num11 = num7;
			if (23 - 22 == 0)
			{
				goto IL_0065;
			}
			if (68 - 68 == 0)
			{
				int num12 = num11 + 1;
				if (-2 + 2 == 0)
				{
					num7 = num12;
					if (true)
					{
						goto IL_00c3;
					}
					goto IL_03d0;
				}
				goto IL_0194;
			}
			goto IL_051e;
			IL_0478:
			while (-20 + 21 == 0)
			{
			}
			goto IL_0065;
			IL_0194:
			while (true)
			{
				BinaryReader binaryReader7 = _285022360;
				if (-25 + 26 == 0)
				{
					break;
				}
				binaryReader7.ReadByte();
				if (-62 - -62 != 0)
				{
					goto IL_022a;
				}
				if (28 - 27 == 0)
				{
					continue;
				}
				goto IL_0261;
			}
			goto IL_0182;
			IL_016e:
			byte[] buffer2 = array5;
			if (5 + -5 != 0)
			{
				goto IL_01cd;
			}
			MemoryStream memoryStream2 = new MemoryStream(buffer2);
			if (-114 + 114 == 0)
			{
				int num13 = num6;
				if (50 - 49 != 0)
				{
					long num14 = num13;
					if (-55 - -56 == 0)
					{
						goto IL_0194;
					}
					uint num15 = num4;
					if (-46 + 46 == 0)
					{
						ulong num16 = num15;
						if (-103 + 104 == 0)
						{
							goto IL_0261;
						}
						if (-87 + 87 == 0)
						{
							obj4.Code(memoryStream, memoryStream2, num14, (long)num16, null);
							if (-89 + 89 != 0)
							{
								goto IL_01cd;
							}
							goto IL_051e;
						}
						goto IL_03f6;
					}
				}
				goto IL_0182;
			}
			goto IL_0194;
			IL_0182:
			BinaryReader binaryReader8 = default;
			BinaryReader result = binaryReader8;
			if (119 - 119 != 0)
			{
				goto IL_00e6;
			}
			return result;
			IL_0065:
			BinaryReader binaryReader9 = _285022360;
			if (15 - 14 != 0)
			{
				binaryReader8 = binaryReader9;
				if (18 - 18 != 0)
				{
					goto IL_0478;
				}
			}
			goto IL_0182;
			IL_00e6:
			bool flag6 = flag3;
			if (-48 + 48 == 0)
			{
				if (flag6 || 81 - 80 == 0)
				{
					goto IL_0194;
				}
				goto IL_022a;
			}
			goto IL_00c3;
			IL_03f6:
			byte[] buffer3 = array5;
			if (-78 - -78 == 0)
			{
				MemoryStream input = new MemoryStream(buffer3);
				if (122 - 122 == 0)
				{
					BinaryReader binaryReader10 = new BinaryReader(input);
					if (21 - 20 != 0)
					{
						_285022360 = binaryReader10;
						if (52 - 51 == 0)
						{
							goto IL_01cd;
						}
						goto IL_0478;
					}
				}
				goto IL_0065;
			}
			goto IL_0182;
		}
	}

	public class _341060308
	{
		[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 16)]
		protected struct _341060309
		{
		}

		protected static byte[] _52342074;

		protected static byte[] _52342075;

		protected static _341060309 _52342076/* Not supported: data(DE 2D 26 BB F1 20 09 20 DC 51 E4 86 FD 34 A9 2F) */;

		private static readonly object _52342077;

		public static byte[] _52342068()
		{
			byte[] array2 = default;
			if (true)
			{
				byte[] array;
				do
				{
					array = _52342074;
				}
				while (-78 - -78 != 0);
				array2 = array;
				if (-18 - -18 == 0)
				{
				}
			}
			byte[] result;
			do
			{
				result = array2;
			}
			while (50 - 49 == 0);
			return result;
		}

		public static void _52342069(byte[] _405892620)
		{
			do
			{
				if (81 - 80 == 0)
				{
				}
				while (50 - 49 == 0)
				{
				}
				_52342074 = _405892620;
			}
			while (-18 - -18 != 0);
		}

		public static byte[] _52342070()
		{
			byte[] array2 = default;
			if (true)
			{
				byte[] array;
				do
				{
					array = _52342075;
				}
				while (-78 - -78 != 0);
				array2 = array;
				if (-18 - -18 == 0)
				{
				}
			}
			byte[] result;
			do
			{
				result = array2;
			}
			while (50 - 49 == 0);
			return result;
		}

		public static void _52342071(byte[] _49053220)
		{
			do
			{
				if (81 - 80 == 0)
				{
				}
				while (50 - 49 == 0)
				{
				}
				_52342075 = _49053220;
			}
			while (-18 - -18 != 0);
		}

		public static string _52342072(string _61382594)
		{
			_341060266 obj2 = default;
			string text2 = default;
			string text3 = default;
			UnicodeEncoding unicodeEncoding2 = default;
			char[] array2 = default;
			byte[] array4 = default;
			int num2 = default;
			bool flag3 = default;
			if (-(-1) != 0)
			{
				_341060266 obj = _52341816();
				if (-58 + 59 == 0)
				{
					goto IL_00fa;
				}
				obj2 = obj;
				if (-48 - -49 == 0)
				{
					goto IL_0547;
				}
				_341060266 obj3 = obj2;
				if (-125 - -126 == 0)
				{
					goto IL_0304;
				}
				Hashtable hashtable = obj3._52341856;
				if (true)
				{
					if (110 - 109 != 0)
					{
						bool flag = hashtable.ContainsKey(_61382594);
						if (-30 - -30 == 0)
						{
							if (73 + -73 != 0)
							{
								goto IL_0031;
							}
							bool flag2 = !flag;
							if (-71 + 72 != 0)
							{
								flag3 = flag2;
								if (-87 + 87 != 0)
								{
									goto IL_00fa;
								}
								bool flag4 = flag3;
								if (109 - 109 == 0)
								{
									if (!flag4)
									{
										if (-34 + 35 == 0)
										{
											goto IL_028f;
										}
										_341060266 obj4 = obj2;
										if (56 - 56 != 0)
										{
											goto IL_0387;
										}
										Hashtable hashtable2 = obj4._52341856;
										if (18 - 18 != 0)
										{
											goto IL_0054;
										}
										if (-100 + 100 != 0)
										{
											goto IL_049c;
										}
										object obj5 = hashtable2[_61382594];
										if (112 + -111 == 0)
										{
											goto IL_00fa;
										}
										string text = (string)obj5;
										if (93 - 93 == 0)
										{
											text2 = text;
											if (82 - 81 != 0)
											{
												goto IL_0bb0;
											}
											goto IL_0031;
										}
									}
									else
									{
										_341060266 obj6 = obj2;
										if (-108 + 108 == 0)
										{
											obj6._52341831();
											if (47 + -46 != 0)
											{
												if (69 - 68 == 0)
												{
													goto IL_0304;
												}
												if (true)
												{
													text3 = "";
													if (true)
													{
														UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
														if (72 - 72 == 0)
														{
															unicodeEncoding2 = unicodeEncoding;
															if (-8 - -9 == 0)
															{
																goto IL_0387;
															}
															if (-88 - -88 != 0)
															{
																goto IL_0185;
															}
															char[] array = _61382594.ToCharArray();
															if (45 + -45 == 0)
															{
																array2 = array;
																if (92 - 91 != 0)
																{
																	if (-114 - -115 == 0)
																	{
																		goto IL_03bf;
																	}
																	int length = _61382594.Length;
																	if (15 - 14 == 0)
																	{
																		goto IL_01e8;
																	}
																	if (99 - 99 != 0)
																	{
																		goto IL_076c;
																	}
																	int num = length * 2;
																	if (118 + -118 == 0)
																	{
																		byte[] array3 = new byte[num];
																		if (51 + -51 == 0)
																		{
																			array4 = array3;
																			if (-57 - -58 == 0)
																			{
																				goto IL_04e2;
																			}
																			if (5 - 4 == 0)
																			{
																				goto IL_0397;
																			}
																			num2 = 0;
																			if (true)
																			{
																				goto IL_008d;
																			}
																			goto IL_028f;
																		}
																		goto IL_0031;
																	}
																}
																goto IL_0364;
															}
														}
														goto IL_00ea;
													}
													goto IL_00fa;
												}
												goto IL_03bf;
											}
											goto IL_021f;
										}
									}
									goto IL_0185;
								}
							}
						}
						goto IL_0054;
					}
					goto IL_0031;
				}
			}
			goto IL_0185;
			IL_028f:
			CryptoStream cryptoStream;
			CryptoStream cryptoStream2 = default;
			byte[] buffer;
			byte[] array5 = default;
			while (true)
			{
				cryptoStream = cryptoStream2;
				if (-71 - -72 != 0)
				{
					buffer = array5;
					if (-89 + 90 == 0)
					{
						break;
					}
					if (50 + -49 == 0)
					{
						continue;
					}
					goto IL_0532;
				}
			}
			goto IL_0185;
			IL_0387:
			if (-(-1) != 0)
			{
			}
			goto IL_00fa;
			IL_0bb0:
			while (-70 - -70 != 0)
			{
			}
			goto IL_0bc0;
			IL_008d:
			int num3;
			do
			{
				num3 = num2;
			}
			while (39 - 39 != 0);
			if (29 - 29 == 0)
			{
				int length2 = _61382594.Length;
				if (15 - 14 == 0)
				{
					goto IL_028f;
				}
				bool flag5 = num3 < length2;
				if (77 + -76 == 0)
				{
					goto IL_04e2;
				}
				flag3 = flag5;
				if (true)
				{
					goto IL_0304;
				}
				goto IL_076c;
			}
			goto IL_021f;
			IL_0185:
			if (27 + -26 != 0)
			{
				byte[] array6 = new byte[64];
				if (96 - 95 != 0)
				{
					array5 = array6;
					if (-102 + 102 == 0)
					{
						goto IL_028f;
					}
					goto IL_049c;
				}
			}
			goto IL_0054;
			IL_03bf:
			CryptoStream cryptoStream3 = cryptoStream2;
			int num5 = default;
			if (-47 - -47 == 0)
			{
				byte[] buffer2 = array5;
				if (-103 + 104 == 0)
				{
					goto IL_021f;
				}
				if (22 + -22 == 0)
				{
					if (122 - 122 != 0)
					{
						goto IL_04e2;
					}
					int num4 = cryptoStream3.Read(buffer2, 0, 64);
					if (-78 + 78 == 0)
					{
						num5 = num4;
						if (-89 + 89 != 0)
						{
							goto IL_0031;
						}
						goto IL_0387;
					}
					goto IL_00ea;
				}
				goto IL_008d;
			}
			goto IL_04d2;
			IL_0054:
			if (true)
			{
				goto IL_021f;
			}
			goto IL_076c;
			IL_076c:
			string str = text3;
			if (-12 + 12 == 0)
			{
				string text4 = string.Intern(str);
				if (8 - 7 != 0)
				{
					text3 = text4;
					if (-116 - -116 == 0)
					{
						goto IL_0397;
					}
				}
			}
			goto IL_00fa;
			IL_0547:
			MemoryStream memoryStream = default;
			MemoryStream stream = memoryStream;
			TripleDESCryptoServiceProvider tripleDESCryptoServiceProvider2 = default;
			if (-100 - -100 == 0)
			{
				TripleDESCryptoServiceProvider tripleDESCryptoServiceProvider = tripleDESCryptoServiceProvider2;
				if (102 - 102 == 0)
				{
					byte[] rgbKey = _52342074;
					if (-18 - -18 != 0)
					{
						goto IL_0387;
					}
					byte[] rgbIV = _52342075;
					if (6 - 5 == 0)
					{
						goto IL_028f;
					}
					ICryptoTransform transform = tripleDESCryptoServiceProvider.CreateDecryptor(rgbKey, rgbIV);
					if (true)
					{
						if (-103 - -103 == 0)
						{
							CryptoStream cryptoStream4 = new CryptoStream(stream, transform, CryptoStreamMode.Read);
							if (true)
							{
								cryptoStream2 = cryptoStream4;
								if (90 + -90 == 0)
								{
								}
							}
							goto IL_0185;
						}
						goto IL_01e8;
					}
					goto IL_0397;
				}
				goto IL_008d;
			}
			goto IL_04e2;
			IL_00ea:
			if (-48 + 48 == 0)
			{
				goto IL_0031;
			}
			goto IL_0185;
			IL_00fa:
			int num6 = num5;
			if (21 - 20 != 0)
			{
				if (-58 + 59 == 0)
				{
					goto IL_008d;
				}
				bool flag6 = num6 > 0;
				if (65 + -64 == 0)
				{
					goto IL_076c;
				}
				flag3 = flag6;
				if (-118 - -118 != 0)
				{
					goto IL_049c;
				}
			}
			goto IL_0364;
			IL_049c:
			TripleDESCryptoServiceProvider tripleDESCryptoServiceProvider3;
			while (true)
			{
				tripleDESCryptoServiceProvider3 = tripleDESCryptoServiceProvider2;
				if (true)
				{
					if (85 - 85 == 0)
					{
						break;
					}
				}
			}
			tripleDESCryptoServiceProvider3.Padding = PaddingMode.PKCS7;
			if (-105 - -105 == 0)
			{
				goto IL_0054;
			}
			goto IL_008d;
			IL_0bc0:
			string result = text2;
			if (-79 - -80 == 0)
			{
				goto IL_0bb0;
			}
			return result;
			IL_0655:
			int num7;
			num2 = num7;
			if (98 + -98 == 0)
			{
				goto IL_008d;
			}
			goto IL_0185;
			IL_04b3:
			if (-42 + 43 == 0)
			{
				goto IL_00ea;
			}
			goto IL_04e2;
			IL_0364:
			bool flag7 = flag3;
			if (-30 + 30 != 0)
			{
				goto IL_0387;
			}
			if (flag7)
			{
				goto IL_04d2;
			}
			if (55 + -54 == 0)
			{
				goto IL_0304;
			}
			goto IL_076c;
			IL_04d2:
			while (99 - 98 == 0)
			{
			}
			goto IL_01e8;
			IL_01e8:
			string text5 = text3;
			if (-0 != 0)
			{
				goto IL_049c;
			}
			UnicodeEncoding unicodeEncoding3 = unicodeEncoding2;
			if (-31 - -31 == 0)
			{
				byte[] bytes = array5;
				if (115 + -115 != 0)
				{
					goto IL_021f;
				}
				if (46 - 46 != 0)
				{
					goto IL_008d;
				}
				int count = num5;
				if (-87 + 87 != 0)
				{
					goto IL_049c;
				}
				string text6 = unicodeEncoding3.GetString(bytes, 0, count);
				if (true)
				{
					string text7 = text5 + text6;
					if (50 - 49 == 0)
					{
						goto IL_028f;
					}
					text3 = text7;
					if (43 + -42 == 0)
					{
						goto IL_0387;
					}
					goto IL_03bf;
				}
			}
			goto IL_04e2;
			IL_0304:
			while (true)
			{
				bool flag8 = flag3;
				if (-120 - -121 == 0)
				{
					break;
				}
				if (flag8)
				{
					if (-67 + 68 == 0)
					{
						continue;
					}
					char[] array7 = array2;
					if (-71 - -71 == 0)
					{
						int num8 = num2;
						if (95 + -94 != 0)
						{
							char value = array7[num8];
							if (78 + -78 != 0)
							{
								goto IL_0397;
							}
							int num9 = Convert.ToInt32(value);
							if (21 + -20 == 0)
							{
								goto IL_049c;
							}
							int num10 = num9;
							if (65 - 65 == 0)
							{
								byte[] array8 = array4;
								if (92 - 92 == 0)
								{
									int num11 = num2;
									if (16 - 16 != 0)
									{
										goto IL_0387;
									}
									if (71 - 70 == 0)
									{
										goto IL_0031;
									}
									int num12 = num11 * 2;
									if (8 - 8 == 0)
									{
										if (110 + -110 == 0)
										{
											if (127 + -126 == 0)
											{
												goto IL_021f;
											}
											int num13 = num10 & 0xFF;
											if (-70 - -71 == 0)
											{
												goto IL_04e2;
											}
											byte b2 = (byte)num13;
											if (21 + -21 == 0)
											{
												array8[num12] = b2;
												if (20 + -19 != 0)
												{
													byte[] array9 = array4;
													if (true)
													{
														int num14 = num2;
														if (-48 + 48 != 0)
														{
															goto IL_021f;
														}
														if (92 + -91 == 0)
														{
															goto IL_0185;
														}
														int num15 = num14 * 2;
														if (-65 + 65 == 0)
														{
															if (118 - 118 != 0)
															{
																goto IL_01e8;
															}
															int num16 = num15 + 1;
															if (35 - 34 == 0)
															{
																goto IL_0054;
															}
															if (95 + -95 != 0)
															{
																goto IL_04e2;
															}
															if (-101 + 102 != 0)
															{
																int num17 = num10 >> 8;
																if (-33 + 33 == 0)
																{
																	if (8 + -8 != 0)
																	{
																		goto IL_028f;
																	}
																	int num18 = num17 & 0xFF;
																	if (true)
																	{
																		byte b3 = (byte)num18;
																		if (-56 - -57 == 0)
																		{
																			goto IL_00fa;
																		}
																		array9[num16] = b3;
																		if (108 + -108 == 0)
																		{
																			if (-(-1) != 0)
																			{
																				int num19 = num2;
																				if (118 - 117 == 0)
																				{
																					goto IL_0387;
																				}
																				if (-36 - -36 == 0)
																				{
																					num7 = num19 + 1;
																					if (-48 - -49 == 0)
																					{
																						continue;
																					}
																					goto IL_0655;
																				}
																			}
																			goto IL_021f;
																		}
																		goto IL_0397;
																	}
																	goto IL_0547;
																}
																goto IL_03bf;
															}
														}
													}
													goto IL_049c;
												}
												goto IL_028f;
											}
										}
										goto IL_00fa;
									}
								}
								goto IL_0054;
							}
							goto IL_021f;
						}
						goto IL_00fa;
					}
					goto IL_0185;
				}
				goto IL_04b3;
			}
			goto IL_076c;
			IL_021f:
			TripleDESCryptoServiceProvider tripleDESCryptoServiceProvider4 = tripleDESCryptoServiceProvider2;
			if (126 - 125 == 0)
			{
				goto IL_04e2;
			}
			if (-93 + 94 != 0)
			{
				tripleDESCryptoServiceProvider4.Mode = CipherMode.CBC;
				if (-2 + 3 != 0)
				{
					goto IL_00ea;
				}
			}
			goto IL_008d;
			IL_04e2:
			TripleDESCryptoServiceProvider tripleDESCryptoServiceProvider5 = new TripleDESCryptoServiceProvider();
			if (-128 + -127 != 0)
			{
				tripleDESCryptoServiceProvider2 = tripleDESCryptoServiceProvider5;
				if (62 - 61 != 0)
				{
					goto IL_049c;
				}
			}
			goto IL_03bf;
			IL_0031:
			byte[] buffer3 = array4;
			if (81 - 80 == 0)
			{
				goto IL_04e2;
			}
			MemoryStream memoryStream2 = new MemoryStream(buffer3);
			if (86 - 85 != 0)
			{
				memoryStream = memoryStream2;
				if (99 + -99 != 0)
				{
					goto IL_0364;
				}
				goto IL_0547;
			}
			goto IL_0304;
			IL_0532:
			if (61 - 60 == 0)
			{
				goto IL_0054;
			}
			int num20 = cryptoStream.Read(buffer, 0, 64);
			if (true)
			{
				num5 = num20;
				if (-32 - -33 == 0)
				{
					goto IL_0054;
				}
			}
			goto IL_00fa;
			IL_0397:
			object obj7 = _52342077;
			if (92 + -91 != 0)
			{
				if (-102 + 102 != 0)
				{
					goto IL_03bf;
				}
				object obj8 = obj7;
				if (65 - 65 == 0)
				{
					Monitor.Enter(obj7);
					if (-87 - -87 != 0)
					{
						goto IL_0054;
					}
					try
					{
						_341060266 obj9 = obj2;
						if (-101 + 102 == 0)
						{
							goto IL_0a65;
						}
						Hashtable hashtable3 = obj9._52341856;
						if (-105 - -105 != 0)
						{
							goto IL_0a87;
						}
						if (-89 + 90 == 0)
						{
							goto IL_0abc;
						}
						bool flag9 = hashtable3.ContainsKey(_61382594);
						if (-102 + 102 != 0)
						{
							goto IL_0a87;
						}
						if (-87 + 87 != 0)
						{
							goto IL_0a65;
						}
						bool flag10 = !flag9;
						if (99 + -99 == 0)
						{
							flag3 = flag10;
							if (8 + -8 == 0)
							{
								bool flag11 = flag3;
								if (21 - 20 == 0)
								{
									goto IL_0a87;
								}
								if (flag11)
								{
									goto IL_0a65;
								}
								if (39 - 39 == 0)
								{
									_341060266 obj10 = obj2;
									if (15 - 14 == 0)
									{
										goto IL_0a87;
									}
									Hashtable hashtable4 = obj10._52341856;
									if (true)
									{
										if (-18 - -18 != 0)
										{
											goto IL_0a65;
										}
										object obj11 = hashtable4[_61382594];
										if (true)
										{
											string text8 = (string)obj11;
											if (122 - 122 == 0)
											{
												text2 = text8;
												if (85 - 85 != 0)
												{
													goto IL_0a87;
												}
											}
										}
									}
								}
							}
						}
						goto end_IL_09ec;
						IL_0a65:
						while (true)
						{
							_341060266 obj12 = obj2;
							if (102 - 102 != 0)
							{
								break;
							}
							Hashtable hashtable5 = obj12._52341856;
							if (true)
							{
								if (-89 + 89 == 0)
								{
									string value2 = text3;
									if (-48 + 48 == 0)
									{
										hashtable5.Add(_61382594, value2);
										if (true)
										{
											break;
										}
										continue;
									}
								}
								goto IL_0a87;
							}
							goto end_IL_09ec;
						}
						goto IL_0abc;
						IL_0a87:
						if (-103 + 104 == 0)
						{
							goto IL_0a65;
						}
						goto IL_0be3;
						IL_0abc:
						if (true)
						{
							goto IL_0a87;
						}
						end_IL_09ec:;
					}
					finally
					{
						Monitor.Exit(obj8);
					}
					goto IL_0bb0;
				}
				goto IL_0304;
			}
			goto IL_00fa;
			IL_0be3:
			string text9 = text3;
			if (true)
			{
				text2 = text9;
				if (-78 - -78 == 0)
				{
				}
				goto IL_0bb0;
			}
			goto IL_0bc0;
		}

		public static string _52342073(string _250134000)
		{
			string text = default;
			byte[] array2 = default;
			UnicodeEncoding unicodeEncoding2 = default;
			byte[] array5 = default;
			int num = default;
			if (-4 + 4 == 0)
			{
				if (true)
				{
					text = "";
					if (-40 - -41 != 0)
					{
						if (5 - 5 == 0)
						{
							byte[] array = new byte[16];
							if (-16 + 16 != 0)
							{
								goto IL_0195;
							}
							array2 = array;
							if (-62 + 63 != 0)
							{
								byte[] array3 = array2;
								if (92 + -91 != 0)
								{
									IntPtr intPtr = (nint)array3.LongLength;
									if (true)
									{
										int cb = (int)(nint)intPtr;
										if (34 + -34 == 0)
										{
											IntPtr intPtr2 = Marshal.AllocHGlobal(cb);
											if (-104 - -104 == 0)
											{
												IntPtr intPtr3 = intPtr2;
												if (-41 - -41 == 0)
												{
													_341060309 obj = _52342076;
													if (-10 + 10 == 0)
													{
														object structure = obj;
														if (25 + -25 != 0)
														{
															goto IL_0330;
														}
														if (-128 + -127 == 0)
														{
															goto IL_0195;
														}
														if (39 - 39 != 0)
														{
															goto IL_0351;
														}
														Marshal.StructureToPtr(structure, intPtr3, fDeleteOld: false);
														if (99 - 98 != 0)
														{
															if (-102 + 102 != 0)
															{
																goto IL_03b0;
															}
															if (12 + -12 == 0)
															{
																byte[] destination = array2;
																if (true)
																{
																	if (55 + -54 == 0)
																	{
																		goto IL_0117;
																	}
																	byte[] array4 = array2;
																	if (-8 - -8 == 0)
																	{
																		IntPtr intPtr4 = (nint)array4.LongLength;
																		if (78 + -78 == 0)
																		{
																			int length = (int)(nint)intPtr4;
																			if (54 + -53 == 0)
																			{
																				goto IL_0330;
																			}
																			Marshal.Copy(intPtr3, destination, 0, length);
																			if (-2 - -2 == 0)
																			{
																				if (-72 + 72 != 0)
																				{
																					goto IL_0351;
																				}
																				if (42 + -41 == 0)
																				{
																					goto IL_01b9;
																				}
																				Marshal.FreeHGlobal(intPtr3);
																				if (-106 + 107 == 0 || 92 + -91 == 0)
																				{
																					goto IL_025a;
																				}
																				UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
																				if (28 - 27 == 0)
																				{
																					goto IL_005d;
																				}
																				unicodeEncoding2 = unicodeEncoding;
																				if (21 + -20 == 0)
																				{
																					goto IL_02e2;
																				}
																				UnicodeEncoding unicodeEncoding3 = unicodeEncoding2;
																				if (68 - 68 == 0)
																				{
																					if (118 - 118 == 0)
																					{
																						byte[] bytes = unicodeEncoding3.GetBytes(_250134000);
																						if (10 + -10 == 0)
																						{
																							array5 = bytes;
																							if (-85 - -85 == 0)
																							{
																								if (-97 + 98 == 0)
																								{
																									goto IL_025a;
																								}
																								num = 0;
																								if (35 - 34 != 0)
																								{
																									goto IL_0195;
																								}
																								goto IL_0005;
																							}
																						}
																						goto IL_0117;
																					}
																					goto IL_00e2;
																				}
																			}
																		}
																		goto IL_0095;
																	}
																	goto IL_005d;
																}
																goto IL_0330;
															}
														}
													}
												}
												goto IL_00e2;
											}
										}
										goto IL_005d;
									}
									goto IL_03b0;
								}
							}
						}
						goto IL_02e2;
					}
					goto IL_00e2;
				}
				goto IL_0573;
			}
			goto IL_0465;
			IL_0095:
			int num2 = num;
			if (-103 + 104 != 0)
			{
				if (46 - 46 == 0)
				{
					int num3 = num2 + 1;
					if (84 + -83 != 0)
					{
						num = num3;
						if (-89 + 89 == 0)
						{
							goto IL_0117;
						}
						goto IL_0573;
					}
					goto IL_0351;
				}
			}
			goto IL_0330;
			IL_04e2:
			byte[] array6;
			IntPtr intPtr5 = (nint)array6.LongLength;
			int num5;
			if (85 + -85 == 0)
			{
				int num4 = (int)(nint)intPtr5;
				if (-93 + 94 == 0)
				{
					goto IL_03b0;
				}
				if (num5 < num4 && 54 + -54 == 0)
				{
					goto IL_0573;
				}
			}
			goto IL_025a;
			IL_026b:
			byte[] array7;
			int num6;
			byte b2 = array7[num6];
			byte b3;
			ref byte reference;
			if (true)
			{
				int num7 = b3 ^ b2;
				if (true)
				{
					byte b4 = (byte)num7;
					if (-32 - -33 != 0)
					{
						reference = b4;
						if (20 + -19 != 0)
						{
							goto IL_0330;
						}
					}
					goto IL_0195;
				}
				goto IL_025a;
			}
			goto IL_03b0;
			IL_013b:
			int num9;
			int num8 = num9 + 1;
			int num10 = default;
			if (-87 + 87 == 0)
			{
				num10 = num8;
				if (true)
				{
					goto IL_0095;
				}
				goto IL_0351;
			}
			goto IL_0573;
			IL_005d:
			bool flag2 = default;
			bool flag = flag2;
			if (15 - 14 == 0)
			{
				goto IL_0117;
			}
			if (flag)
			{
				goto IL_00e2;
			}
			if (8 + -8 != 0)
			{
				goto IL_025a;
			}
			goto IL_03b0;
			IL_01b9:
			string text3 = default;
			while (true)
			{
				string text2 = text;
				if (-48 - -49 == 0)
				{
					break;
				}
				text3 = text2;
				if (111 + -111 != 0)
				{
					continue;
				}
				goto IL_0005;
			}
			goto IL_0351;
			IL_0084:
			int num11;
			flag2 = (byte)num11 != 0;
			if (39 - 39 == 0)
			{
				goto IL_005d;
			}
			goto IL_0465;
			IL_0351:
			while (true)
			{
				bool flag3 = flag2;
				if (-113 + 113 == 0)
				{
					if (!flag3)
					{
						goto IL_004e;
					}
					if (126 - 125 == 0)
					{
						goto IL_005d;
					}
					if (-70 - -71 != 0)
					{
						num10 = 0;
						if (-105 - -105 != 0)
						{
							continue;
						}
						goto IL_0117;
					}
					goto IL_00e2;
				}
				break;
			}
			goto IL_03b0;
			IL_0573:
			int num12 = num;
			if (-6 - -6 == 0)
			{
				byte[] array8 = array5;
				if (43 + -43 == 0)
				{
					IntPtr intPtr6 = (nint)array8.LongLength;
					if (-102 + 102 != 0)
					{
						goto IL_0117;
					}
					int num13 = (int)(nint)intPtr6;
					if (true)
					{
						num11 = ((num12 < num13) ? 1 : 0);
						if (-87 - -87 == 0)
						{
							goto IL_0084;
						}
					}
					goto IL_0351;
				}
				goto IL_005d;
			}
			goto IL_0330;
			IL_0005:
			string result = text3;
			if (-18 - -18 != 0)
			{
				goto IL_0330;
			}
			return result;
			IL_0248:
			while (true)
			{
				num9 = num10;
				if (115 + -115 == 0)
				{
					if (-0 != 0)
					{
						continue;
					}
					goto IL_013b;
				}
				break;
			}
			goto IL_0465;
			IL_0330:
			if (18 - 18 != 0)
			{
				goto IL_0005;
			}
			goto IL_0248;
			IL_004e:
			if (-112 + 113 == 0)
			{
				goto IL_0195;
			}
			goto IL_0465;
			IL_03b0:
			if (74 - 74 != 0)
			{
				goto IL_0117;
			}
			goto IL_0195;
			IL_0195:
			int num14 = num;
			if (-101 + 102 == 0)
			{
				goto IL_00e2;
			}
			byte[] array9 = array5;
			if (-70 - -71 != 0)
			{
				IntPtr intPtr7 = (nint)array9.LongLength;
				if (-42 + 43 != 0)
				{
					int num15 = (int)(nint)intPtr7;
					if (-33 + 33 != 0)
					{
						goto IL_00e2;
					}
					bool flag4 = num14 < num15;
					if (50 + -49 != 0)
					{
						flag2 = flag4;
						if (-56 - -57 == 0)
						{
							goto IL_0248;
						}
						goto IL_0351;
					}
					goto IL_0330;
				}
			}
			goto IL_005d;
			IL_0465:
			UnicodeEncoding unicodeEncoding4 = unicodeEncoding2;
			if (104 + -103 != 0)
			{
				byte[] bytes2 = array5;
				if (85 - 85 == 0)
				{
					string text4 = unicodeEncoding4.GetString(bytes2);
					if (-(-1) != 0)
					{
						text = text4;
						if (81 - 80 == 0)
						{
							goto IL_0330;
						}
					}
					goto IL_01b9;
				}
			}
			goto IL_0117;
			IL_00e2:
			if (-48 + 48 != 0)
			{
				goto IL_0005;
			}
			goto IL_02e2;
			IL_02e2:
			while (true)
			{
				byte[] array10 = array5;
				if (-112 + 112 != 0)
				{
					break;
				}
				int num16 = num;
				if (99 + -99 == 0)
				{
					reference = ref array10[num16];
					if (102 - 102 != 0)
					{
						goto IL_0330;
					}
					if (6 - 5 != 0)
					{
						b3 = reference;
						if (-87 + 88 == 0)
						{
							goto IL_00e2;
						}
						array7 = array2;
						if (39 - 38 != 0)
						{
							num6 = num10;
							if (27 + -26 == 0)
							{
								continue;
							}
							goto IL_026b;
						}
						goto IL_0095;
					}
					goto IL_0005;
				}
				goto IL_025a;
			}
			goto IL_01b9;
			IL_025a:
			do
			{
				num11 = 0;
			}
			while (65 - 65 != 0);
			goto IL_0084;
			IL_0117:
			while (true)
			{
				num5 = num10;
				if (122 - 122 == 0)
				{
					array6 = array2;
					if (21 - 20 == 0)
					{
						continue;
					}
					goto IL_04e2;
				}
				break;
			}
			goto IL_01b9;
		}

		static _341060308()
		{
			if (39 - 39 == 0)
			{
				byte[] array = new byte[16];
				if (102 - 102 == 0)
				{
					_52342074 = array;
					if (-112 + 113 == 0)
					{
						goto IL_0068;
					}
				}
				while (50 - 49 == 0)
				{
				}
				byte[] array2 = new byte[16];
				if (-89 + 89 == 0)
				{
					_52342075 = array2;
					if (-18 - -18 == 0)
					{
					}
				}
			}
			goto IL_0068;
			IL_0068:
			while (true)
			{
				object obj = new object();
				if (true)
				{
					_52342077 = obj;
					if (true)
					{
						break;
					}
				}
			}
		}
	}

	private const int _52341844 = 3172;

	private const int _52341845 = 128;

	private const int _52341846 = 256;

	private const int _52341847 = 2048;

	private static Hashtable _52341848;

	private static Random _52341849;

	private Hashtable _52341850;

	private Hashtable _52341851;

	private Hashtable _52341852;

	private int _52341853;

	private ArrayList _52341854;

	private Hashtable _52341855;

	private Hashtable _52341856;

	private bool _52341857;

	private bool _52341858;

	private bool _52341859;

	private string _52341860;

	private byte[] _52341861;

	private IntPtr _52341862;

	private string _52341863;

	private _341060295 _52341864;

	private bool _52341865;

	private string _52341866;

	private string _52341867;

	private _341060304 _52341868;

	private int _52341869;

	private static _341060303 _52341870;

	private static readonly object _52341871;

	private static readonly object _52341872;

	private static readonly object _52341873;

	private static bool _52341874;

	private static _341060287 _52341875;

	private static Icon _52341876;

	private static Hashtable _52341877;

	private static bool _52341878;

	private static readonly object _52341879;

	[DllImport("dogdnert.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341768(_341060270 _23825025, ref _341060301 _23825026, IntPtr _23825027);

	[DllImport("dogdnert.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341769(_341060270 _131987900, ref _341060296 _131987901, IntPtr _131987902);

	[DllImport("dogdnert.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341770(_341060270 _424848993, IntPtr _424848994, IntPtr _424848995);

	[DllImport("dogdnert.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341771(_341060270 _75191256, ref _341060297 _75191257, IntPtr _75191258);

	[DllImport("dogdnert.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341772(_341060270 _290060640, ref _341060274 _290060641, IntPtr _290060642);

	[DllImport("dogdnert.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341773(_341060270 _901473300, IntPtr _901473301, IntPtr _901473302);

	[DllImport("dogdnert.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341774(_341060270 _67776904, IntPtr _67776905, IntPtr _67776906);

	[DllImport("dogdnert.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341775(_341060270 _601852518, ref _341060280 _601852519, IntPtr _601852520);

	[DllImport("dogdnert.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341776(_341060270 _90305088, ref _341060275 _90305089, IntPtr _90305090);

	[DllImport("dogdnert.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341777(_341060270 _631065690, ref _341060275 _631065691, IntPtr _631065692);

	[DllImport("dogdnert.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341778(_341060270 _580206984, ref _341060276 _580206985, IntPtr _580206986);

	[DllImport("dogdnert.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341779(_341060270 _215947920, ref _341060277 _215947921, IntPtr _215947922);

	[DllImport("dogdnert.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341780(_341060270 _196876063, ref _341060277 _196876064, IntPtr _196876065);

	[DllImport("dogdnert.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341781(_341060270 _474443364, IntPtr _474443365, IntPtr _474443366);

	[DllImport("dogdnert.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341782(_341060270 _805306563, IntPtr _805306564, IntPtr _805306565);

	[DllImport("dogdnert_x64.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341783(_341060270 _348791724, ref _341060301 _348791725, IntPtr _348791726);

	[DllImport("dogdnert_x64.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341784(_341060270 _96087920, ref _341060296 _96087921, IntPtr _96087922);

	[DllImport("dogdnert_x64.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341785(_341060270 _45733248, IntPtr _45733249, IntPtr _45733250);

	[DllImport("dogdnert_x64.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341786(_341060270 _140488796, ref _341060297 _140488797, IntPtr _140488798);

	[DllImport("dogdnert_x64.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341787(_341060270 _223554006, ref _341060274 _223554007, IntPtr _223554008);

	[DllImport("dogdnert_x64.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341788(_341060270 _789744753, IntPtr _789744754, IntPtr _789744755);

	[DllImport("dogdnert_x64.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341789(_341060270 _1049190, IntPtr _1049191, IntPtr _1049192);

	[DllImport("dogdnert_x64.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341790(_341060270 _59743380, ref _341060280 _59743381, IntPtr _59743382);

	[DllImport("dogdnert_x64.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341791(_341060270 _337762583, ref _341060275 _337762584, IntPtr _337762585);

	[DllImport("dogdnert_x64.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341792(_341060270 _93351830, ref _341060275 _93351831, IntPtr _93351832);

	[DllImport("dogdnert_x64.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341793(_341060270 _130954212, ref _341060276 _130954213, IntPtr _130954214);

	[DllImport("dogdnert_x64.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341794(_341060270 _74869952, ref _341060277 _74869953, IntPtr _74869954);

	[DllImport("dogdnert_x64.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341795(_341060270 _538543320, ref _341060277 _538543321, IntPtr _538543322);

	[DllImport("dogdnert_x64.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341796(_341060270 _29095976, IntPtr _29095977, IntPtr _29095978);

	[DllImport("dogdnert_x64.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341797(_341060270 _255680150, IntPtr _255680151, IntPtr _255680152);

	[DllImport("dogdnert_ia64.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341798(_341060270 _715887306, ref _341060301 _715887307, IntPtr _715887308);

	[DllImport("dogdnert_ia64.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341799(_341060270 _32305524, ref _341060296 _32305525, IntPtr _32305526);

	[DllImport("dogdnert_ia64.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341800(_341060270 _75386095, IntPtr _75386096, IntPtr _75386097);

	[DllImport("dogdnert_ia64.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341801(_341060270 _543626721, ref _341060297 _543626722, IntPtr _543626723);

	[DllImport("dogdnert_ia64.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341802(_341060270 _33012915, ref _341060274 _33012916, IntPtr _33012917);

	[DllImport("dogdnert_ia64.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341803(_341060270 _389778599, IntPtr _389778600, IntPtr _389778601);

	[DllImport("dogdnert_ia64.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341804(_341060270 _26910400, IntPtr _26910401, IntPtr _26910402);

	[DllImport("dogdnert_ia64.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341805(_341060270 _142240896, ref _341060280 _142240897, IntPtr _142240898);

	[DllImport("dogdnert_ia64.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341806(_341060270 _170789531, ref _341060275 _170789532, IntPtr _170789533);

	[DllImport("dogdnert_ia64.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341807(_341060270 _3181556, ref _341060275 _3181557, IntPtr _3181558);

	[DllImport("dogdnert_ia64.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341808(_341060270 _641325104, ref _341060276 _641325105, IntPtr _641325106);

	[DllImport("dogdnert_ia64.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341809(_341060270 _284200218, ref _341060277 _284200219, IntPtr _284200220);

	[DllImport("dogdnert_ia64.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341810(_341060270 _140938710, ref _341060277 _140938711, IntPtr _140938712);

	[DllImport("dogdnert_ia64.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341811(_341060270 _503123544, IntPtr _503123545, IntPtr _503123546);

	[DllImport("dogdnert_ia64.dll", EntryPoint = "haspdnert_dispatch_ctx")]
	public static extern _341060267 _52341812(_341060270 _550543422, IntPtr _550543423, IntPtr _550543424);

	private void _52341813()
	{
		if (31 - 30 == 0)
		{
			return;
		}
		if (-33 + 33 == 0)
		{
			string environmentVariable = Environment.GetEnvironmentVariable("PROCESSOR_ARCHITECTURE");
			if (-0 != 0)
			{
				return;
			}
			string text = environmentVariable;
			if (-101 + 102 == 0)
			{
				return;
			}
			if (-105 - -105 != 0)
			{
				return;
			}
			if (text != null)
			{
				if (-89 + 90 == 0)
				{
					return;
				}
				if (-87 + 87 != 0)
				{
					return;
				}
				if (-102 + 102 != 0)
				{
					goto IL_01bf;
				}
				bool flag = text == "x86";
				if (27 + -26 != 0)
				{
					if (flag)
					{
						return;
					}
					if (8 + -8 == 0)
					{
						if (-10 - -11 == 0)
						{
							goto IL_000a;
						}
						if (true)
						{
							bool flag2 = text == "AMD64";
							if (99 + -99 != 0)
							{
								return;
							}
							if (flag2)
							{
								goto IL_000a;
							}
							if (true)
							{
								if (53 + -53 == 0)
								{
									if (51 + -50 == 0)
									{
										goto IL_000a;
									}
									bool flag3 = text == "IA64";
									if (-31 + 32 != 0)
									{
										if (flag3)
										{
											goto IL_01bf;
										}
										if (-66 - -66 != 0)
										{
											return;
										}
									}
								}
								goto IL_0032;
							}
						}
						goto IL_01bf;
					}
				}
			}
		}
		goto IL_0032;
		IL_0032:
		while (true)
		{
			if (120 - 120 != 0)
			{
				return;
			}
			if (21 - 20 == 0)
			{
				break;
			}
			_52341869 = 999;
			if (122 - 122 == 0)
			{
				return;
			}
		}
		goto IL_01bf;
		IL_000a:
		if (-70 - -70 != 0)
		{
			goto IL_0032;
		}
		if (105 + -105 == 0)
		{
			_52341869 = 1;
			if (true)
			{
			}
		}
		return;
		IL_01bf:
		if (true)
		{
			if (true)
			{
				_52341869 = 2;
				if (-1 - -1 == 0)
				{
				}
			}
			return;
		}
		goto IL_000a;
	}

	private void _52341814(string _367678506, string _367678507, MessageBoxIcon _367678508)
	{
		bool flag4 = default;
		_341060303 obj4 = default;
		if (-51 + 52 != 0)
		{
			_341060315 obj = _341060315._52342385;
			if (-95 + 95 != 0)
			{
				goto IL_00d0;
			}
			_341060315 obj2 = obj;
			if (-1 - -1 != 0)
			{
				goto IL_0209;
			}
			if (10 + -9 == 0)
			{
				goto IL_03b1;
			}
			if (39 - 38 == 0)
			{
				goto IL_03d3;
			}
			if (104 - 104 != 0)
			{
				goto IL_0686;
			}
			bool flag = obj2._52342095(_367678506, _367678507);
			if (50 + -50 == 0)
			{
				bool flag2 = flag;
				if (98 - 97 != 0)
				{
					bool flag3 = flag2;
					if (-96 - -96 != 0)
					{
						goto IL_00d0;
					}
					flag4 = flag3;
					if (-19 + 19 != 0)
					{
						goto IL_0651;
					}
					bool flag5 = flag4;
					if (-35 + 36 == 0)
					{
						goto IL_0209;
					}
					if (flag5)
					{
						return;
					}
					if (-56 + 56 != 0)
					{
						goto IL_003a;
					}
					if (true)
					{
						_341060303 obj3 = _52341870;
						if (107 - 106 == 0)
						{
							goto IL_01c0;
						}
						obj4 = obj3;
						if (true)
						{
							_341060303 obj5 = obj4;
							if (49 + -48 == 0)
							{
								goto IL_003a;
							}
							if (52 - 52 == 0)
							{
								_341060303 num = obj5 & _341060303._52342039;
								if (-47 - -47 != 0)
								{
									goto IL_01c0;
								}
								if (27 + -27 == 0)
								{
									bool flag6 = num == _341060303._52342039;
									if (-70 - -71 == 0)
									{
										goto IL_073c;
									}
									if (68 + -67 == 0)
									{
										goto IL_0686;
									}
									bool flag7 = !flag6;
									if (-16 + 16 == 0)
									{
										flag4 = flag7;
										if (-104 + 105 != 0)
										{
											bool flag8 = flag4;
											if (-116 - -116 == 0)
											{
												if (flag8)
												{
													goto IL_03e5;
												}
												if (82 + -82 == 0)
												{
													if (12 - 12 != 0)
													{
														goto IL_01c0;
													}
													if (103 + -102 == 0)
													{
														goto IL_073c;
													}
													if (8 + -7 == 0)
													{
														goto IL_003a;
													}
													if (60 + -59 == 0)
													{
														goto IL_00d0;
													}
													MessageBox.Show(_367678506, _367678507, MessageBoxButtons.OK, _367678508);
													if (true)
													{
														if (true)
														{
															goto IL_03e5;
														}
														goto IL_0651;
													}
												}
												goto IL_0686;
											}
											goto IL_060b;
										}
									}
								}
								goto IL_0209;
							}
						}
						goto IL_03d3;
					}
				}
				goto IL_056e;
			}
		}
		goto IL_060b;
		IL_01c0:
		if (true)
		{
			goto IL_0361;
		}
		goto IL_073c;
		IL_019c:
		_52341867 = _367678506;
		if (-65 + 65 == 0)
		{
			goto IL_01c0;
		}
		goto IL_04df;
		IL_073c:
		if (-63 - -63 == 0)
		{
			goto IL_00d0;
		}
		goto IL_060b;
		IL_00d0:
		if (-87 + 88 == 0)
		{
			goto IL_0361;
		}
		if (-57 + 58 != 0)
		{
			_52341866 = _367678506;
			if (23 - 22 == 0)
			{
				goto IL_0686;
			}
		}
		goto IL_04ef;
		IL_0651:
		bool flag9 = flag4;
		if (12 - 12 == 0)
		{
			if (flag9)
			{
				goto IL_04df;
			}
			if (-21 + 22 == 0)
			{
				goto IL_0141;
			}
			goto IL_0686;
		}
		goto IL_03d3;
		IL_0686:
		if (-116 + 116 != 0)
		{
			goto IL_0141;
		}
		goto IL_0209;
		IL_04ef:
		if (81 - 80 == 0)
		{
			goto IL_01b0;
		}
		goto IL_04df;
		IL_0361:
		_341060303 obj6 = obj4;
		if (103 + -102 != 0)
		{
			if (-124 + 124 == 0)
			{
				_341060303 num2 = obj6 & _341060303._52342040;
				if (39 - 39 != 0)
				{
					goto IL_00d0;
				}
				if (true)
				{
					bool flag10 = num2 == _341060303._52342040;
					if (15 - 14 != 0)
					{
						if (-126 + 126 == 0)
						{
							bool flag11 = !flag10;
							if (-102 + 103 != 0)
							{
								flag4 = flag11;
								if (true)
								{
								}
								goto IL_0651;
							}
							goto IL_01c0;
						}
					}
					goto IL_0141;
				}
				goto IL_056e;
			}
			goto IL_03b1;
		}
		goto IL_01c0;
		IL_0028:
		bool flag12 = flag4;
		if (81 - 80 == 0)
		{
			goto IL_0651;
		}
		if (flag12)
		{
			goto IL_0141;
		}
		if (true)
		{
			goto IL_0270;
		}
		goto IL_060b;
		IL_03d3:
		if (-89 + 90 == 0)
		{
			goto IL_060b;
		}
		Thread.Sleep(80);
		if (-94 - -95 == 0)
		{
			goto IL_01c0;
		}
		goto IL_056e;
		IL_03b1:
		while (45 - 44 == 0)
		{
		}
		goto IL_060b;
		IL_03e5:
		_341060303 obj7 = obj4;
		if (-29 - -30 == 0)
		{
			goto IL_060b;
		}
		TextWriter textWriter = default;
		if (-95 - -95 == 0)
		{
			_341060303 num3 = obj7 & _341060303._52342041;
			if (105 + -105 == 0)
			{
				if (-77 - -77 != 0)
				{
					goto IL_060b;
				}
				bool flag13 = num3 == _341060303._52342041;
				if (-21 - -22 != 0)
				{
					if (126 + -126 == 0)
					{
						bool flag14 = !flag13;
						if (111 - 110 != 0)
						{
							flag4 = flag14;
							if (true)
							{
								bool flag15 = flag4;
								if (-91 + 92 == 0)
								{
									goto IL_04ef;
								}
								if (!flag15)
								{
									if (66 - 66 == 0)
									{
										if (107 - 106 == 0)
										{
											goto IL_0361;
										}
										if (72 + -71 == 0)
										{
											goto IL_0270;
										}
										if (-88 - -89 == 0)
										{
											goto IL_073c;
										}
										string text = _52341867;
										if (-71 - -71 == 0)
										{
											bool flag16 = _367678506 != text;
											if (-63 + 63 == 0)
											{
												if (86 - 86 != 0)
												{
													goto IL_003a;
												}
												bool flag17 = !flag16;
												if (-108 - -108 != 0)
												{
													goto IL_04ef;
												}
												flag4 = flag17;
												if (5 + -5 != 0)
												{
													goto IL_0209;
												}
												bool flag18 = flag4;
												if (-13 + 13 != 0)
												{
													goto IL_01c0;
												}
												if (flag18)
												{
													goto IL_03d3;
												}
												if (-32 - -33 == 0)
												{
													goto IL_0361;
												}
												if (-54 + 54 == 0)
												{
													TextWriter error = Console.Error;
													if (31 - 30 == 0)
													{
														goto IL_073c;
													}
													textWriter = error;
													if (-32 + 32 != 0)
													{
														goto IL_01b0;
													}
													TextWriter textWriter2 = textWriter;
													if (-61 - -62 == 0)
													{
														goto IL_056e;
													}
													if (-51 - -52 == 0)
													{
														goto IL_0361;
													}
													textWriter2.WriteLine(_367678507);
													if (true)
													{
														if (true)
														{
															goto IL_032d;
														}
														goto IL_04df;
													}
												}
											}
											goto IL_060b;
										}
									}
									goto IL_032d;
								}
								goto IL_0361;
							}
							goto IL_0686;
						}
						goto IL_01c0;
					}
					goto IL_0651;
				}
				goto IL_03d3;
			}
		}
		goto IL_04df;
		IL_04df:
		if (-26 - -27 == 0)
		{
			goto IL_01b0;
		}
		return;
		IL_032d:
		TextWriter textWriter3 = textWriter;
		if (66 - 65 != 0)
		{
			if (true)
			{
				textWriter3.WriteLine(_367678506);
				if (77 - 77 == 0)
				{
					goto IL_003a;
				}
			}
			goto IL_0651;
		}
		goto IL_03d3;
		IL_01b0:
		if (true)
		{
			goto IL_00d0;
		}
		goto IL_03b1;
		IL_056e:
		if (-113 - -113 != 0)
		{
			goto IL_00d0;
		}
		goto IL_060b;
		IL_0141:
		if (52 - 51 == 0)
		{
			goto IL_04df;
		}
		Thread.Sleep(80);
		if (9 + -9 != 0)
		{
			goto IL_003a;
		}
		goto IL_073c;
		IL_0209:
		if (103 - 102 != 0)
		{
			if (-91 + 92 == 0)
			{
				goto IL_03d3;
			}
			string text2 = _52341866;
			if (33 + -33 != 0)
			{
				goto IL_0028;
			}
			bool flag19 = _367678506 != text2;
			if (-112 + 113 == 0)
			{
				goto IL_00d0;
			}
			if (85 - 85 != 0)
			{
				goto IL_073c;
			}
			bool flag20 = !flag19;
			if (-60 + 60 == 0)
			{
				flag4 = flag20;
				if (-127 - -127 == 0)
				{
					goto IL_0028;
				}
			}
		}
		goto IL_060b;
		IL_003a:
		if (-89 + 89 != 0)
		{
			goto IL_0270;
		}
		goto IL_03b1;
		IL_0270:
		if (-124 - -124 == 0)
		{
			if (-48 + 48 == 0)
			{
				if (-18 - -18 != 0)
				{
					goto IL_0141;
				}
				if (-89 + 90 != 0)
				{
					EventLog.WriteEntry("Application", _367678506, EventLogEntryType.Error, 1);
					if (102 - 102 == 0)
					{
						goto IL_01b0;
					}
					goto IL_03b1;
				}
				goto IL_032d;
			}
			goto IL_01c0;
		}
		goto IL_03d3;
		IL_060b:
		while (61 - 61 == 0)
		{
			if (119 - 119 != 0)
			{
				continue;
			}
			goto IL_019c;
		}
		goto IL_073c;
	}

	private void _52341815(string _720606445, string _720606446, MessageBoxIcon _720606447)
	{
		while (true)
		{
			if (39 - 39 != 0)
			{
				continue;
			}
			while (true)
			{
				if (102 - 102 != 0)
				{
					continue;
				}
				if (-112 + 113 == 0)
				{
					break;
				}
				if (true)
				{
					if (-89 + 89 == 0)
					{
						if (-18 - -18 != 0)
						{
							break;
						}
						MessageBox.Show(_720606445, _720606446, MessageBoxButtons.OK, _720606447, MessageBoxDefaultButton.Button1);
						if (15 - 14 == 0 || 81 - 80 == 0)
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

	private static _341060266 _52341816()
	{
		if (-57 + 58 == 0)
		{
			goto IL_03fd;
		}
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		string text3 = default;
		bool flag3 = default;
		if (103 - 102 != 0)
		{
			AssemblyName name = executingAssembly.GetName();
			if (31 - 30 != 0)
			{
				string name2 = name.Name;
				if (true)
				{
					if (-39 + 40 == 0)
					{
						goto IL_00c5;
					}
					AppDomain currentDomain = AppDomain.CurrentDomain;
					if (-102 + 103 == 0)
					{
						goto IL_013a;
					}
					int id = currentDomain.Id;
					if (-91 + 92 != 0)
					{
						int num = id;
						if (119 - 119 == 0)
						{
							if (-126 + 126 != 0)
							{
								goto IL_03fd;
							}
							string text = num.ToString();
							if (-65 + 65 == 0)
							{
								string text2 = name2 + ":" + text;
								if (-48 + 48 != 0)
								{
									goto IL_00c5;
								}
								text3 = text2;
								if (true)
								{
									Hashtable hashtable = _52341848;
									if (-32 - -33 == 0)
									{
										goto IL_00c5;
									}
									string key = text3;
									if (99 + -99 == 0)
									{
										bool flag = hashtable.ContainsKey(key);
										if (true)
										{
											if (-89 + 89 == 0)
											{
												bool flag2 = !flag;
												if (-25 + 26 != 0)
												{
													flag3 = flag2;
													if (true)
													{
														goto IL_0089;
													}
													goto IL_01ec;
												}
											}
										}
									}
								}
							}
							goto IL_013a;
						}
					}
				}
				goto IL_01ec;
			}
		}
		goto IL_013a;
		IL_00c5:
		object obj;
		while (true)
		{
			obj = _52341871;
			if (85 - 85 == 0)
			{
				if (50 - 49 == 0)
				{
					continue;
				}
				goto IL_0160;
			}
			break;
		}
		goto IL_0089;
		IL_013a:
		_341060266 obj4 = default;
		while (true)
		{
			Hashtable hashtable2 = _52341848;
			if (-71 - -71 != 0)
			{
				break;
			}
			string key2 = text3;
			if (-112 + 113 == 0)
			{
				continue;
			}
			object obj2 = hashtable2[key2];
			if (true)
			{
				_341060266 obj3 = (_341060266)obj2;
				if (-18 - -18 != 0)
				{
					continue;
				}
				obj4 = obj3;
				if (true)
				{
				}
			}
			goto IL_03fd;
		}
		goto IL_0089;
		IL_0160:
		object obj5 = obj;
		if (-63 + 63 != 0)
		{
			goto IL_013a;
		}
		Monitor.Enter(obj);
		if (5 + -5 != 0)
		{
			goto IL_01ec;
		}
		_341060266 obj8 = default;
		try
		{
			Hashtable hashtable3 = _52341848;
			if (true)
			{
				string key3 = text3;
				if (-87 + 87 != 0)
				{
					goto IL_032c;
				}
				bool flag4 = hashtable3.ContainsKey(key3);
				if (8 + -8 != 0)
				{
					goto IL_02a7;
				}
				if (true)
				{
					bool flag5 = !flag4;
					if (122 - 122 != 0)
					{
						goto IL_032c;
					}
					flag3 = flag5;
					if (true)
					{
						bool flag6 = flag3;
						if (-32 - -33 == 0)
						{
							goto IL_032c;
						}
						if (flag6)
						{
							goto IL_0399;
						}
						if (-103 + 104 == 0)
						{
							goto IL_032c;
						}
						Hashtable hashtable4 = _52341848;
						if (39 - 39 != 0)
						{
							goto IL_02a7;
						}
						string key4 = text3;
						if (true)
						{
							object obj6 = hashtable4[key4];
							if (true)
							{
								_341060266 obj7 = (_341060266)obj6;
								if (-18 - -18 != 0)
								{
									goto IL_0399;
								}
								obj4 = obj7;
								if (true)
								{
								}
							}
						}
					}
				}
			}
			goto end_IL_026a;
			IL_02a7:
			while (-89 + 89 != 0)
			{
			}
			goto IL_032c;
			IL_0399:
			Hashtable hashtable5 = _52341848;
			if (-102 + 102 == 0)
			{
				string key5 = text3;
				if (50 - 49 == 0)
				{
					goto IL_032c;
				}
				_341060266 value = obj8;
				if (102 - 102 != 0)
				{
					goto IL_032c;
				}
				hashtable5.Add(key5, value);
				if (99 + -99 == 0)
				{
					goto IL_02a7;
				}
			}
			goto end_IL_026a;
			IL_032c:
			while (85 - 85 != 0)
			{
			}
			goto IL_042e;
			end_IL_026a:;
		}
		finally
		{
			Monitor.Exit(obj5);
		}
		goto IL_03fd;
		IL_040d:
		_341060266 result = obj4;
		if (-79 - -80 == 0)
		{
			goto IL_03fd;
		}
		return result;
		IL_03fd:
		while (-70 - -70 != 0)
		{
		}
		goto IL_040d;
		IL_042e:
		_341060266 obj9 = obj8;
		if (true)
		{
			obj4 = obj9;
			if (-78 - -78 == 0)
			{
			}
			goto IL_03fd;
		}
		goto IL_040d;
		IL_0089:
		bool flag7 = flag3;
		if (39 - 39 == 0)
		{
			if (!flag7 && true)
			{
				goto IL_013a;
			}
			goto IL_01ec;
		}
		goto IL_03fd;
		IL_01ec:
		_341060266 obj10;
		do
		{
			obj10 = new _341060266();
		}
		while (-108 - -108 != 0);
		obj8 = obj10;
		if (102 - 102 == 0)
		{
			goto IL_00c5;
		}
		goto IL_03fd;
	}

	private static void _52341817()
	{
		if (122 - 122 != 0)
		{
		}
		string text3 = default;
		while (true)
		{
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			if (21 - 20 == 0)
			{
				continue;
			}
			AssemblyName name = executingAssembly.GetName();
			if (-87 + 88 == 0)
			{
				continue;
			}
			string name2 = name.Name;
			if (-48 + 48 != 0)
			{
				continue;
			}
			if (85 - 85 == 0)
			{
				AppDomain currentDomain = AppDomain.CurrentDomain;
				if (102 - 102 != 0)
				{
					continue;
				}
				int id = currentDomain.Id;
				if (99 + -99 == 0)
				{
					int num = id;
					if (-89 + 89 != 0)
					{
						continue;
					}
					if (-32 - -33 == 0)
					{
						continue;
					}
					string text = num.ToString();
					if (true)
					{
						string text2 = name2 + ":" + text;
						if (15 - 14 == 0)
						{
							continue;
						}
						text3 = text2;
						if (-18 - -18 == 0)
						{
						}
					}
				}
			}
			while (true)
			{
				object obj = _52341871;
				if (81 - 80 == 0)
				{
					break;
				}
				if (-112 + 113 == 0)
				{
					continue;
				}
				object obj2 = obj;
				if (39 - 39 != 0)
				{
					break;
				}
				Monitor.Enter(obj);
				if (50 - 49 == 0)
				{
					break;
				}
				try
				{
					Hashtable hashtable = _52341848;
					if (-48 + 48 == 0)
					{
						string key = text3;
						if (-87 + 88 == 0)
						{
							goto IL_014d;
						}
						bool flag = hashtable.ContainsKey(key);
						if (85 - 85 == 0)
						{
							if (true)
							{
								bool flag2 = !flag;
								if (15 - 14 == 0)
								{
									goto IL_014d;
								}
								bool flag3 = flag2;
								if (81 - 80 != 0)
								{
									bool flag4 = flag3;
									if (-112 + 113 == 0 || flag4)
									{
										goto IL_01f1;
									}
									if (true)
									{
									}
								}
							}
						}
					}
					goto IL_01ca;
					IL_01f1:
					if (-32 - -33 == 0)
					{
						goto IL_014d;
					}
					return;
					IL_014d:
					if (-18 - -18 != 0)
					{
						goto IL_01ca;
					}
					goto IL_01f1;
					IL_01ca:
					while (true)
					{
						Hashtable hashtable2 = _52341848;
						if (39 - 39 != 0)
						{
							break;
						}
						string key2 = text3;
						if (-89 + 89 == 0)
						{
							hashtable2.Remove(key2);
							if (102 - 102 == 0)
							{
								break;
							}
						}
					}
					goto IL_014d;
				}
				finally
				{
					Monitor.Exit(obj2);
				}
			}
		}
	}

	public static bool _52341818()
	{
		bool flag2 = default;
		if (true)
		{
			bool flag;
			while (true)
			{
				_341060266 obj = _52341816();
				if (-89 + 89 == 0)
				{
					flag = obj._52341857;
					if (true)
					{
						break;
					}
				}
			}
			flag2 = flag;
			if (true)
			{
			}
		}
		bool result;
		do
		{
			result = flag2;
		}
		while (-18 - -18 != 0);
		return result;
	}

	public unsafe static int _52341819()
	{
		_341060267 obj = default;
		IntPtr intPtr2 = default;
		_341060266 obj3 = default;
		bool flag3 = default;
		if (54 + -53 != 0)
		{
			if (-113 + 113 == 0)
			{
				obj = _341060267._52341882;
				if (18 - 18 == 0)
				{
					if (-114 - -115 == 0)
					{
						goto IL_00af;
					}
					nuint num = 0u;
					if (111 + -111 == 0)
					{
						IntPtr intPtr = (IntPtr)(void*)num;
						if (-101 - -101 != 0)
						{
							goto IL_00f8;
						}
						intPtr2 = intPtr;
						if (89 + -89 == 0)
						{
							_341060266 obj2 = _52341816();
							if (-60 + 60 == 0)
							{
								obj3 = obj2;
								if (-124 - -124 != 0)
								{
									goto IL_00af;
								}
								_341060266 obj4 = obj3;
								if (9 + -9 == 0)
								{
									int num2 = obj4._52341869;
									if (true)
									{
										if (31 - 30 == 0)
										{
											goto IL_0075;
										}
										bool flag = num2 == 0;
										if (-54 + 54 == 0)
										{
											if (true)
											{
												bool flag2 = !flag;
												if (9 - 8 == 0)
												{
													goto IL_0219;
												}
												flag3 = flag2;
												if (119 - 119 == 0)
												{
													bool flag4 = flag3;
													if (-65 + 65 == 0)
													{
														if (!flag4)
														{
															if (-25 + 26 == 0)
															{
																goto IL_0075;
															}
															if (-13 + 14 == 0)
															{
																goto IL_00f8;
															}
															IntPtr intPtr3 = intPtr2;
															if (-102 + 103 != 0)
															{
																_341060266 obj5 = obj3;
																if (-48 + 48 == 0)
																{
																	IntPtr intPtr4 = obj5._52341862;
																	if (52 - 51 != 0)
																	{
																		_341060267 obj6 = _52341770(_341060270._52341933, intPtr3, intPtr4);
																		if (-87 + 88 == 0)
																		{
																			goto IL_00af;
																		}
																		obj = obj6;
																		if (99 + -99 != 0)
																		{
																			goto IL_023c;
																		}
																	}
																}
																goto IL_022b;
															}
														}
														goto IL_00af;
													}
													goto IL_0075;
												}
											}
											goto IL_022b;
										}
									}
									goto IL_023c;
								}
							}
						}
					}
				}
				goto IL_022b;
			}
			goto IL_00af;
		}
		goto IL_00f8;
		IL_00af:
		int num3;
		while (true)
		{
			_341060266 obj7 = obj3;
			if (-32 - -33 == 0)
			{
				break;
			}
			num3 = obj7._52341869;
			if (-71 - -71 != 0)
			{
				continue;
			}
			goto IL_01ba;
		}
		goto IL_023c;
		IL_01ba:
		if (-39 + 40 != 0)
		{
			bool flag5 = num3 == 1;
			if (50 - 49 == 0)
			{
				goto IL_022b;
			}
			if (true)
			{
				bool flag6 = !flag5;
				if (-63 + 63 != 0)
				{
					goto IL_00f8;
				}
				flag3 = flag6;
				if (-89 + 89 == 0)
				{
					goto IL_0219;
				}
			}
			goto IL_023c;
		}
		goto IL_0075;
		IL_023c:
		IntPtr intPtr5;
		_341060266 obj8;
		while (-57 + 58 != 0)
		{
			intPtr5 = intPtr2;
			if (0 + 0 == 0)
			{
				obj8 = obj3;
				if (-112 + 113 == 0)
				{
					continue;
				}
				goto IL_01de;
			}
		}
		goto IL_022b;
		IL_022b:
		_341060267 obj9 = obj;
		int num4 = default;
		if (-91 + 92 != 0)
		{
			num4 = (int)obj9;
			if (85 - 85 != 0)
			{
				goto IL_00af;
			}
		}
		goto IL_0075;
		IL_01de:
		IntPtr intPtr6 = obj8._52341862;
		if (-108 - -108 == 0)
		{
			_341060267 obj10 = _52341800(_341060270._52341933, intPtr5, intPtr6);
			if (81 - 80 == 0)
			{
				goto IL_0219;
			}
			obj = obj10;
			if (-18 - -18 != 0)
			{
				goto IL_0075;
			}
		}
		goto IL_022b;
		IL_0075:
		int result = num4;
		if (102 - 102 != 0)
		{
			goto IL_00af;
		}
		return result;
		IL_00f8:
		IntPtr intPtr7;
		while (21 - 20 != 0)
		{
			intPtr7 = intPtr2;
			if (122 - 122 != 0)
			{
				continue;
			}
			goto IL_02e9;
		}
		goto IL_022b;
		IL_0219:
		bool flag7 = flag3;
		if (true && !flag7)
		{
			if (5 + -5 != 0)
			{
				goto IL_00af;
			}
			goto IL_00f8;
		}
		goto IL_023c;
		IL_02e9:
		_341060266 obj11 = obj3;
		if (119 + -119 == 0)
		{
			IntPtr intPtr8 = obj11._52341862;
			if (39 - 39 != 0)
			{
				goto IL_0075;
			}
			_341060267 obj12 = _52341785(_341060270._52341933, intPtr7, intPtr8);
			if (15 - 14 == 0)
			{
				goto IL_0219;
			}
			obj = obj12;
			if (73 - 72 == 0)
			{
				goto IL_00af;
			}
		}
		goto IL_022b;
	}

	public static string _52341820()
	{
		string text2 = default;
		if (true)
		{
			string text;
			while (true)
			{
				_341060266 obj = _52341816();
				if (-89 + 89 == 0)
				{
					text = obj._52341860;
					if (true)
					{
						break;
					}
				}
			}
			text2 = text;
			if (true)
			{
			}
		}
		string result;
		do
		{
			result = text2;
		}
		while (-18 - -18 != 0);
		return result;
	}

	public static _341060269 _52341821()
	{
		_341060269 obj3 = default;
		if (true)
		{
			_341060269 obj2;
			while (true)
			{
				_341060266 obj = _52341816();
				if (-89 + 89 == 0)
				{
					obj2 = obj._52341822();
					if (true)
					{
						break;
					}
				}
			}
			obj3 = obj2;
			if (true)
			{
			}
		}
		_341060269 result;
		do
		{
			result = obj3;
		}
		while (-18 - -18 != 0);
		return result;
	}

	private _341060269 _52341822()
	{
		if (102 - 102 != 0)
		{
			goto IL_001b;
		}
		goto IL_0063;
		IL_001b:
		bool flag2 = default;
		_341060269 obj2 = default;
		_341060269 obj8 = default;
		while (50 - 49 != 0)
		{
			if (-112 + 113 == 0)
			{
				continue;
			}
			string name = _52341860;
			if (-18 - -18 != 0)
			{
				break;
			}
			Mutex mutex = new Mutex(initiallyOwned: false, name);
			if (-89 + 89 != 0)
			{
				continue;
			}
			Mutex mutex2 = mutex;
			try
			{
				do
				{
					IL_00c1:
					if (-89 + 89 == 0)
					{
						mutex2.WaitOne();
						if (50 - 49 == 0)
						{
							goto IL_00c1;
						}
						if (-18 - -18 == 0)
						{
						}
					}
				}
				while (81 - 80 == 0);
			}
			catch (AbandonedMutexException)
			{
			}
			try
			{
				if (-26 - -27 == 0)
				{
					goto IL_0454;
				}
				bool flag = _52341858;
				if (-94 - -95 == 0)
				{
					goto IL_012a;
				}
				flag2 = flag;
				if (true)
				{
					bool flag3 = flag2;
					if (72 + -71 == 0)
					{
						goto IL_0371;
					}
					if (flag3)
					{
						goto IL_02e8;
					}
					if (-32 + 32 != 0)
					{
						goto IL_02f9;
					}
					if (-116 - -116 != 0)
					{
						goto IL_03b3;
					}
					if (103 + -102 == 0)
					{
						goto IL_021e;
					}
					_52341813();
					if (-31 - -31 != 0)
					{
						goto IL_021e;
					}
					if (82 + -82 != 0)
					{
						goto IL_01b2;
					}
					if (82 - 81 == 0)
					{
						goto IL_01b2;
					}
					_341060269 obj = _52341829();
					if (-109 - -109 != 0)
					{
						goto IL_0371;
					}
					obj2 = obj;
					if (103 + -102 == 0)
					{
						goto IL_021e;
					}
					_341060269 obj3 = obj2;
					if (-32 + 33 == 0)
					{
						goto IL_040a;
					}
					if (33 + -33 != 0)
					{
						goto IL_02f9;
					}
					bool flag4 = obj3 == _341060269._52341908;
					if (-127 - -127 != 0)
					{
						goto IL_0454;
					}
					flag2 = flag4;
					if (105 + -105 != 0)
					{
						goto IL_040a;
					}
					bool flag5 = flag2;
					if (88 - 87 == 0)
					{
						goto IL_02e8;
					}
					if (flag5)
					{
						if (-88 - -89 == 0)
						{
							goto IL_02e8;
						}
						_341060269 obj4 = _52341839();
						if (-108 - -108 != 0)
						{
							goto IL_02b4;
						}
						obj2 = obj4;
						if (-54 + 54 == 0)
						{
							_341060269 obj5 = obj2;
							if (31 - 30 == 0)
							{
								goto IL_02f9;
							}
							if (-104 + 105 == 0)
							{
								goto IL_02f9;
							}
							bool flag6 = obj5 == _341060269._52341908;
							if (-77 - -77 == 0)
							{
								flag2 = flag6;
								if (-65 - -65 != 0)
								{
									goto IL_03b3;
								}
								bool flag7 = flag2;
								if (-51 - -52 == 0)
								{
									goto IL_0371;
								}
								if (flag7 || -102 + 102 != 0)
								{
									goto IL_02b4;
								}
								if (77 - 77 != 0)
								{
									goto IL_012a;
								}
								if (119 - 119 != 0)
								{
									goto IL_040a;
								}
								_341060269 obj6 = obj2;
								if (-65 + 65 != 0)
								{
									goto IL_02e8;
								}
								_52341842(obj6);
								if (-13 + 14 == 0)
								{
									goto IL_02f9;
								}
								if (true)
								{
									goto IL_015b;
								}
							}
						}
					}
					else
					{
						if (60 + -59 == 0)
						{
							goto IL_0454;
						}
						_341060269 obj7 = obj2;
						if (111 - 110 == 0)
						{
							goto IL_01c3;
						}
						obj8 = obj7;
						if (9 - 8 == 0)
						{
							goto IL_01b2;
						}
					}
				}
				goto end_IL_00da;
				IL_01c3:
				if (21 - 20 == 0)
				{
					goto IL_040a;
				}
				goto IL_062c;
				IL_040a:
				bool flag8 = flag2;
				if (true)
				{
					if (!flag8)
					{
						if (-18 - -18 != 0)
						{
							goto IL_015b;
						}
						goto IL_01b2;
					}
					goto IL_01d3;
				}
				goto IL_02f9;
				IL_02e8:
				if (true)
				{
					obj2 = _341060269._52341908;
					if (122 - 122 != 0)
					{
						goto IL_015b;
					}
					goto IL_01c3;
				}
				goto end_IL_00da;
				IL_03b3:
				_341060269 obj9 = obj2;
				if (-124 + 124 == 0)
				{
					if (true)
					{
						bool flag9 = obj9 == _341060269._52341908;
						if (-60 + 60 == 0)
						{
							flag2 = flag9;
							if (true)
							{
								goto IL_021e;
							}
							goto IL_0371;
						}
						goto IL_012a;
					}
				}
				goto end_IL_00da;
				IL_02f9:
				_341060269 obj10 = obj2;
				if (-57 + 58 == 0)
				{
					goto IL_021e;
				}
				obj8 = obj10;
				if (-124 - -124 != 0)
				{
					goto IL_01d3;
				}
				goto end_IL_00da;
				IL_01d3:
				if (99 + -99 != 0)
				{
					goto IL_015b;
				}
				_341060269 obj11 = _52341830();
				if (-39 + 40 == 0)
				{
					goto IL_03b3;
				}
				obj2 = obj11;
				if (true)
				{
					goto IL_03b3;
				}
				goto end_IL_00da;
				IL_0371:
				if (9 + -9 == 0)
				{
					goto IL_01c3;
				}
				goto IL_012a;
				IL_012a:
				_341060269 obj12 = obj2;
				if (true)
				{
					if (85 - 85 != 0)
					{
						goto IL_01b2;
					}
					bool flag10 = obj12 == _341060269._52341908;
					if (true)
					{
						flag2 = flag10;
						if (true)
						{
						}
						goto IL_040a;
					}
				}
				goto end_IL_00da;
				IL_02b4:
				if (-102 + 103 == 0)
				{
					goto IL_040a;
				}
				_341060269 obj13 = _52341834();
				if (-89 + 90 != 0)
				{
					obj2 = obj13;
					if (66 - 65 == 0)
					{
						goto IL_03b3;
					}
				}
				goto IL_012a;
				IL_015b:
				_341060269 obj14 = obj2;
				if (39 - 39 != 0)
				{
					goto IL_021e;
				}
				obj8 = obj14;
				if (15 - 14 == 0)
				{
					goto IL_02e8;
				}
				goto end_IL_00da;
				IL_0454:
				if (65 + -64 == 0)
				{
					goto IL_01c3;
				}
				if (-89 + 89 != 0)
				{
					goto IL_02f9;
				}
				_52341858 = true;
				if (true)
				{
					goto IL_0371;
				}
				goto end_IL_00da;
				IL_021e:
				bool flag11 = flag2;
				if (-63 + 63 == 0)
				{
					if (!flag11)
					{
						if (50 - 49 == 0)
						{
							goto IL_02e8;
						}
						goto IL_02f9;
					}
					goto IL_0454;
				}
				goto IL_01c3;
				IL_01b2:
				_341060269 obj15 = obj2;
				if (-48 + 48 == 0)
				{
					obj8 = obj15;
					if (102 - 102 == 0)
					{
					}
				}
				end_IL_00da:;
			}
			finally
			{
				if (-89 + 89 == 0)
				{
					mutex2.ReleaseMutex();
					if (50 - 49 == 0)
					{
						goto IL_05d1;
					}
				}
				while (-18 - -18 != 0)
				{
				}
				goto IL_05d1;
				IL_05d1:
				while (81 - 80 == 0)
				{
				}
			}
			goto IL_05fb;
			IL_060b:
			_341060269 result = obj8;
			if (-79 - -80 == 0)
			{
				goto IL_05fb;
			}
			return result;
			IL_05fb:
			while (-70 - -70 != 0)
			{
			}
			goto IL_060b;
			IL_062c:
			_341060269 obj16 = obj2;
			if (true)
			{
				obj8 = obj16;
				if (-78 - -78 == 0)
				{
				}
				goto IL_05fb;
			}
			goto IL_060b;
		}
		goto IL_0063;
		IL_0063:
		while (15 - 14 == 0)
		{
		}
		obj2 = _341060269._52341915;
		if (true)
		{
		}
		goto IL_001b;
	}

	public static void _52341823(int _202840872)
	{
		object obj2;
		while (true)
		{
			if (-112 + 113 == 0)
			{
			}
			object obj;
			while (true)
			{
				obj = _52341872;
				if (-89 + 89 == 0)
				{
					if (-18 - -18 == 0)
					{
						break;
					}
				}
			}
			obj2 = obj;
			if (true)
			{
				Monitor.Enter(obj);
				if (true)
				{
					break;
				}
			}
		}
		try
		{
			_341060267 obj4 = default;
			_341060266 obj6 = default;
			bool flag = default;
			if (114 - 114 == 0)
			{
				_341060269 obj3 = _341060269._52341915;
				if (-7 - -7 == 0)
				{
					if (106 - 106 == 0)
					{
						obj4 = _341060267._52341882;
						if (-25 + 25 == 0)
						{
							_341060266 obj5 = _52341816();
							if (-13 + 14 != 0)
							{
								obj6 = obj5;
								if (-95 - -96 == 0)
								{
									goto IL_032b;
								}
								if (110 - 110 == 0)
								{
									flag = false;
									if (102 + -101 == 0)
									{
										goto IL_01e6;
									}
									goto IL_0a6a;
								}
								goto IL_0a9f;
							}
							goto IL_07dd;
						}
						goto IL_0616;
					}
					goto IL_054c;
				}
			}
			goto IL_01d6;
			IL_044d:
			_341060267 obj7 = obj4;
			bool flag3 = default;
			if (105 + -105 == 0)
			{
				if (true)
				{
					bool flag2 = obj7 == _341060267._52341880;
					if (-45 - -45 == 0)
					{
						flag3 = flag2;
						if (-2 + 2 == 0)
						{
							bool flag4 = flag3;
							if (30 + -29 != 0)
							{
								if (flag4)
								{
									goto IL_0829;
								}
								if (-112 - -113 == 0)
								{
									goto IL_02d5;
								}
								if (-114 + 114 == 0)
								{
									_341060315 obj8 = _341060315._52342385;
									if (27 - 27 != 0)
									{
										goto IL_01e6;
									}
									_341060315 obj9 = obj8;
									if (-95 - -95 != 0)
									{
										goto IL_02d5;
									}
									if (-28 - -28 == 0)
									{
										_341060267 obj10 = obj4;
										if (9 + -8 != 0)
										{
											_341060310 obj11 = obj9._52342089((int)obj10);
											if (-39 + 40 == 0)
											{
												goto IL_0626;
											}
											_341060310 obj12 = obj11;
											if (-32 + 32 == 0)
											{
												if (-16 + 16 == 0)
												{
													_341060310 obj13 = obj12;
													if (-112 + 112 == 0)
													{
														if (85 - 85 != 0)
														{
															goto IL_00a0;
														}
														switch (obj13)
														{
														case _341060310._52342078:
															break;
														case _341060310._52342081:
															goto IL_0145;
														case _341060310._52342080:
															goto IL_01a4;
														case _341060310._52342079:
															goto IL_01c5;
														default:
															goto IL_05cc;
														}
														bool flag5 = flag;
														if (81 - 80 != 0)
														{
															flag3 = flag5;
															if (92 - 91 != 0)
															{
																bool flag6 = flag3;
																if (-14 + 15 != 0)
																{
																	if (!flag6)
																	{
																		if (102 - 102 != 0)
																		{
																			goto IL_0471;
																		}
																		goto IL_0616;
																	}
																	goto IL_0626;
																}
																goto IL_00a0;
															}
														}
														goto IL_02f8;
													}
													goto IL_01b5;
												}
												goto IL_0616;
											}
										}
										goto IL_01d6;
									}
								}
							}
							goto IL_02f8;
						}
						goto IL_0471;
					}
					goto IL_01b5;
				}
				goto IL_0794;
			}
			goto IL_02d5;
			IL_01e6:
			bool flag7 = flag3;
			if (-25 + 26 != 0)
			{
				if (!flag7)
				{
					if (true)
					{
						goto IL_0180;
					}
					goto IL_06bd;
				}
				goto IL_0a32;
			}
			goto IL_01b5;
			IL_0471:
			_341060266 obj14 = obj6;
			if (-89 + 90 == 0)
			{
				goto IL_0292;
			}
			ArrayList arrayList = obj14._52341854;
			_341060302 obj16 = default;
			if (-9 - -9 == 0)
			{
				_341060302 obj15 = obj16;
				if (true)
				{
					object value = obj15;
					if (119 - 118 == 0)
					{
						goto IL_0134;
					}
					arrayList.Add(value);
					if (85 + -85 != 0)
					{
						goto IL_02f8;
					}
					if (true)
					{
						goto IL_0794;
					}
				}
				goto IL_08e6;
			}
			goto IL_054c;
			IL_0829:
			if (-122 + 123 == 0)
			{
				goto IL_07dd;
			}
			goto IL_0a9f;
			IL_01b5:
			if (-63 + 63 != 0)
			{
				goto IL_0134;
			}
			goto IL_0626;
			IL_0134:
			_341060266 obj17 = obj6;
			if (-87 + 88 == 0)
			{
				goto IL_07dd;
			}
			if (true)
			{
				obj17._52341865 = true;
				if (-71 - -71 != 0)
				{
					goto IL_0180;
				}
			}
			goto IL_01b5;
			IL_0794:
			if (-74 - -75 == 0)
			{
				goto IL_01d6;
			}
			goto IL_0361;
			IL_01d6:
			if (119 - 119 == 0)
			{
			}
			goto IL_02d5;
			IL_02d5:
			while (true)
			{
				_341060267 obj18 = obj4;
				if (28 + -28 != 0)
				{
					break;
				}
				if (-65 + 65 != 0)
				{
					goto IL_02f8;
				}
				bool flag8 = obj18 == _341060267._52341880;
				if (-13 + 14 == 0)
				{
					goto IL_0482;
				}
				if (-16 + 16 != 0)
				{
					goto IL_0829;
				}
				bool flag9 = !flag8;
				if (true)
				{
					flag3 = flag9;
					if (-116 - -116 != 0)
					{
						continue;
					}
					goto IL_07dd;
				}
				goto IL_0a22;
			}
			goto IL_01c5;
			IL_0292:
			_341060266 obj19 = obj6;
			if (45 - 45 == 0)
			{
				if (45 - 44 != 0)
				{
					obj19._52341865 = true;
					if (93 + -93 != 0)
					{
						goto IL_02f8;
					}
					goto IL_0427;
				}
			}
			goto IL_0134;
			IL_007a:
			ArgumentException ex = new ArgumentException();
			if (50 - 49 == 0)
			{
				goto IL_02d5;
			}
			throw ex;
			IL_0637:
			if (true)
			{
				goto IL_02f8;
			}
			goto IL_054c;
			IL_08e6:
			if (32 + -32 != 0)
			{
				goto IL_00a0;
			}
			goto IL_0a32;
			IL_0427:
			if (-89 + 90 == 0)
			{
				goto IL_007a;
			}
			flag = true;
			if (-26 - -27 == 0)
			{
				goto IL_01d6;
			}
			goto IL_0637;
			IL_01c5:
			bool flag10 = flag;
			if (5 + -5 == 0)
			{
				flag3 = flag10;
				if (true)
				{
					goto IL_032b;
				}
				goto IL_0471;
			}
			goto IL_02f8;
			IL_0069:
			if (-18 - -18 != 0)
			{
				goto IL_01b5;
			}
			flag = true;
			if (-46 + 46 == 0)
			{
				goto IL_0134;
			}
			goto IL_01c5;
			IL_02f8:
			if (43 + -43 == 0)
			{
				goto IL_0361;
			}
			goto IL_0180;
			IL_0180:
			if (-126 + 126 == 0)
			{
				goto IL_0482;
			}
			goto IL_054c;
			IL_054c:
			if (true)
			{
				goto IL_0292;
			}
			goto IL_0482;
			IL_0482:
			if (82 + -82 != 0)
			{
				goto IL_0361;
			}
			flag = false;
			if (58 + -58 != 0)
			{
				goto IL_0069;
			}
			goto IL_091c;
			IL_091c:
			_341060266 obj20 = obj6;
			if (43 + -42 != 0)
			{
				if (68 - 68 != 0)
				{
					goto IL_0361;
				}
				obj20._52341865 = false;
				if (-107 - -107 != 0)
				{
					goto IL_0292;
				}
				goto IL_08e6;
			}
			goto IL_0794;
			IL_0361:
			if (true)
			{
				goto IL_01d6;
			}
			goto IL_0a9f;
			IL_0a9f:
			if (51 - 51 == 0)
			{
				obj16 = default;
				if (true)
				{
					goto IL_00a0;
				}
				goto IL_02f8;
			}
			goto IL_0a32;
			IL_03e0:
			bool flag11 = flag;
			if (23 - 22 != 0)
			{
				if (true)
				{
					bool flag12 = !flag11;
					if (39 - 39 != 0)
					{
						goto IL_0134;
					}
					flag3 = flag12;
					if (true)
					{
						goto IL_01e6;
					}
					goto IL_02f8;
				}
				goto IL_0471;
			}
			goto IL_02d5;
			IL_0a32:
			if (121 + -121 != 0)
			{
				goto IL_0616;
			}
			return;
			IL_0616:
			if (47 + -47 == 0)
			{
				goto IL_0069;
			}
			goto IL_00a0;
			IL_00a0:
			if (-89 + 89 == 0)
			{
				if (-70 - -71 != 0)
				{
					obj16._52342036 = _202840872;
					if (-14 + 15 == 0)
					{
						goto IL_0626;
					}
					goto IL_06bd;
				}
			}
			goto IL_0427;
			IL_01a4:
			_341060267 obj21 = obj4;
			if (true)
			{
				_341060316 obj22 = new _341060316((int)obj21);
				if (-112 + 113 == 0)
				{
					goto IL_02d5;
				}
				throw obj22;
			}
			goto IL_0637;
			IL_0a6a:
			if (43 + -43 != 0)
			{
				goto IL_01e6;
			}
			_341060266 obj23 = obj6;
			_341060275 _341060349 = default;
			if (true)
			{
				_341060269 obj24 = obj23._52341822();
				if (true)
				{
					_341060269 obj3 = obj24;
					if (true)
					{
						_341060269 obj25 = obj3;
						if (-119 - -120 != 0)
						{
							if (-58 + 59 != 0)
							{
								bool flag13 = obj25 == _341060269._52341908;
								if (99 + -99 == 0)
								{
									if (92 - 91 != 0)
									{
										bool flag14 = !flag13;
										if (-73 + 73 != 0)
										{
											goto IL_0829;
										}
										flag3 = flag14;
										if (-118 - -118 != 0)
										{
											goto IL_0626;
										}
										bool flag15 = flag3;
										if (3 + -2 == 0)
										{
											goto IL_0794;
										}
										if (flag15)
										{
											goto IL_01d6;
										}
										if (-7 + 7 != 0)
										{
											goto IL_01c5;
										}
										if (-23 - -23 != 0)
										{
											goto IL_091c;
										}
										if (-123 + 124 == 0)
										{
											goto IL_08e6;
										}
										_341060349 = default;
										if (-104 - -105 == 0)
										{
											goto IL_054c;
										}
										if (-37 + 37 == 0)
										{
											if (true)
											{
												_341060349._52341955 = _202840872;
												if (-39 - -40 != 0)
												{
													_341060266 obj26 = obj6;
													if (83 - 82 == 0)
													{
														goto IL_0292;
													}
													int num = obj26._52341869;
													if (55 + -55 != 0)
													{
														goto IL_01e6;
													}
													if (75 - 74 != 0)
													{
														bool flag16 = num == 0;
														if (94 - 93 != 0)
														{
															if (120 - 119 == 0)
															{
																goto IL_0a22;
															}
															bool flag17 = !flag16;
															if (112 - 111 != 0)
															{
																flag3 = flag17;
																if (-84 - -85 == 0)
																{
																	goto IL_0a9f;
																}
																bool flag18 = flag3;
																if (-12 - -12 != 0)
																{
																	goto IL_01e6;
																}
																if (flag18)
																{
																	_341060266 obj27 = obj6;
																	if (-40 - -41 != 0)
																	{
																		int num2 = obj27._52341869;
																		if (-21 - -22 == 0)
																		{
																			goto IL_01b5;
																		}
																		if (99 + -99 == 0)
																		{
																			bool flag19 = num2 == 1;
																			if (-14 + 14 != 0)
																			{
																				goto IL_0361;
																			}
																			if (126 + -126 == 0)
																			{
																				bool flag20 = !flag19;
																				if (66 - 66 != 0)
																				{
																					goto IL_0427;
																				}
																				flag3 = flag20;
																				if (-5 - -6 == 0)
																				{
																					goto IL_0471;
																				}
																				bool flag21 = flag3;
																				if (-113 - -113 != 0)
																				{
																					goto IL_02f8;
																				}
																				if (flag21)
																				{
																					if (true)
																					{
																						if (-41 + 41 == 0)
																						{
																							_341060266 obj28 = obj6;
																							if (-85 - -85 != 0)
																							{
																								goto IL_0829;
																							}
																							IntPtr intPtr = obj28._52341862;
																							if (true)
																							{
																								_341060267 obj29 = _52341807(_341060270._52341946, ref _341060349, intPtr);
																								if (-29 - -30 != 0)
																								{
																									obj4 = obj29;
																									if (23 - 22 != 0)
																									{
																										goto IL_044d;
																									}
																								}
																								goto IL_0361;
																							}
																							goto IL_0637;
																						}
																						goto IL_0180;
																					}
																					goto IL_0a9f;
																				}
																				if (22 + -21 == 0)
																				{
																					goto IL_0a32;
																				}
																				if (2 + -2 != 0)
																				{
																					goto IL_0626;
																				}
																				if (103 + -102 == 0)
																				{
																					goto IL_01e6;
																				}
																				_341060266 obj30 = obj6;
																				if (-62 + 63 == 0)
																				{
																					goto IL_03e0;
																				}
																				IntPtr intPtr2 = obj30._52341862;
																				if (72 + -71 == 0)
																				{
																					goto IL_0069;
																				}
																				_341060267 obj31 = _52341792(_341060270._52341946, ref _341060349, intPtr2);
																				if (true)
																				{
																					obj4 = obj31;
																					if (-32 + 33 == 0)
																					{
																						goto IL_0482;
																					}
																					goto IL_044d;
																				}
																			}
																			goto IL_0a22;
																		}
																	}
																	goto IL_07dd;
																}
																if (-7 - -8 != 0)
																{
																	if (-(-1) != 0)
																	{
																		if (-8 - -8 != 0)
																		{
																			goto IL_0626;
																		}
																		_341060266 obj32 = obj6;
																		if (2 - 1 == 0)
																		{
																			goto IL_007a;
																		}
																		IntPtr intPtr3 = obj32._52341862;
																		if (true)
																		{
																			_341060267 obj33 = _52341777(_341060270._52341946, ref _341060349, intPtr3);
																			if (-4 + 4 == 0)
																			{
																				obj4 = obj33;
																				if (-102 - -102 == 0)
																				{
																					goto IL_044d;
																				}
																			}
																			goto IL_0471;
																		}
																		goto IL_06bd;
																	}
																	goto IL_0427;
																}
															}
															goto IL_01d6;
														}
														goto IL_0616;
													}
												}
												goto IL_032b;
											}
										}
									}
									goto IL_03e0;
								}
								goto IL_00a0;
							}
						}
						goto IL_0134;
					}
					goto IL_03e0;
				}
				goto IL_054c;
			}
			goto IL_0a22;
			IL_0626:
			_341060266 obj34 = obj6;
			if (-105 + 105 != 0)
			{
				goto IL_02d5;
			}
			_341060267 obj35 = obj4;
			if (5 - 5 == 0)
			{
				obj34._52341838((int)obj35);
				if (27 - 26 == 0)
				{
					goto IL_054c;
				}
				goto IL_0a22;
			}
			goto IL_02f8;
			IL_05cc:
			if (87 - 86 == 0)
			{
				goto IL_0626;
			}
			goto IL_007a;
			IL_032b:
			bool flag22 = flag3;
			if (54 + -54 != 0)
			{
				goto IL_07dd;
			}
			if (flag22)
			{
				goto IL_02f8;
			}
			if (26 + -25 == 0)
			{
				goto IL_0069;
			}
			goto IL_054c;
			IL_0a22:
			if (6 + -6 == 0)
			{
				goto IL_02f8;
			}
			goto IL_06bd;
			IL_06bd:
			if (-21 - -22 == 0)
			{
				goto IL_02f8;
			}
			if (68 + -67 == 0)
			{
				goto IL_01e6;
			}
			int num3 = _341060349._52341956;
			if (96 - 96 == 0)
			{
				obj16._52342037 = num3;
				if (-106 - -106 == 0)
				{
				}
				goto IL_0471;
			}
			goto IL_01c5;
			IL_07dd:
			bool flag23 = flag3;
			if (-119 - -120 != 0)
			{
				if (!flag23)
				{
					if (-62 - -62 != 0)
					{
						goto IL_01e6;
					}
					goto IL_03e0;
				}
				goto IL_0a6a;
			}
			goto IL_054c;
			IL_0145:
			if (-48 + 48 != 0)
			{
				goto IL_054c;
			}
			_341060319 obj36 = new _341060319(1);
			if (-72 - -72 == 0)
			{
				throw obj36;
			}
			goto IL_00a0;
		}
		finally
		{
			Monitor.Exit(obj2);
		}
	}

	public static void _52341824(int _417150000)
	{
		object obj2;
		while (true)
		{
			if (-112 + 113 == 0)
			{
			}
			object obj;
			while (true)
			{
				obj = _52341873;
				if (-89 + 89 == 0)
				{
					if (-18 - -18 == 0)
					{
						break;
					}
				}
			}
			obj2 = obj;
			if (true)
			{
				Monitor.Enter(obj);
				if (true)
				{
					break;
				}
			}
		}
		try
		{
			_341060269 obj3 = default;
			_341060267 obj4 = default;
			_341060266 obj6 = default;
			if (6 - 5 != 0)
			{
				obj3 = _341060269._52341915;
				if (-101 + 102 != 0)
				{
					if (true)
					{
						obj4 = _341060267._52341882;
						if (8 + -8 == 0)
						{
							_341060266 obj5 = _52341816();
							if (27 + -26 != 0)
							{
								obj6 = obj5;
								if (99 + -99 != 0)
								{
									goto IL_010a;
								}
								_341060266 obj7 = obj6;
								if (-105 - -105 == 0)
								{
									_341060269 obj8 = obj7._52341822();
									if (true)
									{
										obj3 = obj8;
										if (39 - 39 != 0)
										{
											goto IL_010a;
										}
									}
									goto IL_017c;
								}
								goto IL_00fa;
							}
							goto IL_00a1;
						}
					}
					goto IL_018d;
				}
			}
			goto IL_010a;
			IL_0589:
			if (52 - 51 == 0)
			{
				goto IL_081c;
			}
			_341060276 _417150001 = default;
			if (53 + -53 == 0)
			{
				_341060266 obj9 = obj6;
				if (-2 + 2 != 0)
				{
					goto IL_081c;
				}
				IntPtr intPtr = obj9._52341862;
				if (-19 + 20 != 0)
				{
					_341060267 obj10 = _52341808(_341060270._52341944, ref _417150001, intPtr);
					if (21 - 21 == 0)
					{
						obj4 = obj10;
						if (-22 - -23 == 0)
						{
							goto IL_053d;
						}
					}
					goto IL_078a;
				}
			}
			goto IL_065b;
			IL_0564:
			if (true)
			{
				goto IL_053d;
			}
			goto IL_081c;
			IL_053d:
			if (-18 - -18 == 0)
			{
				goto IL_065b;
			}
			goto IL_078a;
			IL_017c:
			_341060269 obj11;
			while (true)
			{
				obj11 = obj3;
				if (122 - 122 == 0)
				{
					if (-112 + 113 == 0)
					{
						continue;
					}
					goto IL_008f;
				}
				break;
			}
			goto IL_019e;
			IL_065b:
			while (123 - 123 != 0)
			{
			}
			return;
			IL_008f:
			bool flag = obj11 == _341060269._52341908;
			if (81 - 80 == 0)
			{
				goto IL_019e;
			}
			bool flag3 = default;
			if (85 - 85 == 0)
			{
				bool flag2 = !flag;
				if (102 - 102 == 0)
				{
					flag3 = flag2;
					if (50 - 49 != 0)
					{
						goto IL_019e;
					}
				}
				goto IL_00a1;
			}
			goto IL_010a;
			IL_081c:
			bool flag4 = flag3;
			if (119 + -119 == 0)
			{
				if (flag4)
				{
					goto IL_053d;
				}
				if (true)
				{
				}
				goto IL_064b;
			}
			goto IL_0564;
			IL_019e:
			bool flag5 = flag3;
			if (-87 + 87 == 0)
			{
				if (flag5)
				{
					goto IL_065b;
				}
				if (-48 + 48 == 0)
				{
				}
			}
			goto IL_00a1;
			IL_010a:
			while (-32 - -33 != 0)
			{
				_417150001 = default;
				if (-87 + 88 == 0)
				{
					continue;
				}
				goto IL_00fa;
			}
			goto IL_00a1;
			IL_078a:
			_341060267 obj12 = obj4;
			if (true)
			{
				if (86 + -85 != 0)
				{
					bool flag6 = obj12 == _341060267._52341880;
					if (-64 + 65 != 0)
					{
						flag3 = flag6;
						if (-104 - -105 == 0)
						{
							goto IL_0564;
						}
						goto IL_081c;
					}
				}
				goto IL_0589;
			}
			goto IL_065b;
			IL_00a1:
			if (-89 + 89 != 0)
			{
				goto IL_00fa;
			}
			goto IL_010a;
			IL_00fa:
			if (-103 + 104 == 0)
			{
				goto IL_00a1;
			}
			goto IL_018d;
			IL_018d:
			_341060266 obj13 = obj6;
			if (-102 + 102 == 0)
			{
				ArrayList arrayList = obj13._52341854;
				if (15 - 14 != 0)
				{
					IEnumerator enumerator = arrayList.GetEnumerator();
					if (-18 - -18 != 0)
					{
						goto IL_010a;
					}
					IEnumerator enumerator2 = enumerator;
					try
					{
						_341060302 obj15 = default;
						while (true)
						{
							if (102 - 102 == 0)
							{
								bool flag7 = enumerator2.MoveNext();
								if (85 - 85 != 0)
								{
									break;
								}
								flag3 = flag7;
								if (50 - 49 == 0)
								{
									goto IL_0314;
								}
							}
							bool flag9;
							while (true)
							{
								bool flag8 = flag3;
								if (-63 + 63 != 0)
								{
									break;
								}
								if (!flag8)
								{
									if (5 + -5 == 0)
									{
										goto end_IL_0294;
									}
								}
								else
								{
									if (-57 + 58 == 0)
									{
										continue;
									}
									object current = enumerator2.Current;
									if (103 - 102 == 0)
									{
										break;
									}
									_341060302 obj14 = (_341060302)current;
									if (31 - 30 == 0)
									{
										break;
									}
									obj15 = obj14;
									if (-13 + 14 != 0)
									{
										if (-39 + 40 == 0)
										{
											goto IL_0314;
										}
										if (-102 + 103 == 0)
										{
											break;
										}
										int num = obj15._52342036;
										if (-91 + 92 != 0)
										{
											if (119 - 119 == 0)
											{
												flag9 = num == _417150000;
												if (-126 + 126 != 0)
												{
													continue;
												}
												goto IL_03c5;
											}
										}
									}
								}
								goto IL_0283;
							}
							continue;
							IL_03f8:
							if (-108 - -108 == 0)
							{
								continue;
							}
							goto IL_0283;
							IL_0283:
							_341060266 obj16;
							do
							{
								obj16 = obj6;
							}
							while (15 - 14 == 0);
							ArrayList arrayList2 = obj16._52341854;
							if (-71 - -71 != 0)
							{
								break;
							}
							_341060302 obj17 = obj15;
							if (true)
							{
								object obj18 = obj17;
								if (81 - 80 != 0)
								{
									arrayList2.Remove(obj18);
									if (-18 - -18 != 0)
									{
										continue;
									}
									goto IL_0314;
								}
								goto IL_025e;
							}
							goto IL_03f8;
							IL_025e:
							while (-89 + 89 == 0)
							{
								if (-25 + 26 == 0)
								{
									break;
								}
								int num2 = obj15._52342037;
								if (true)
								{
									_417150001._52341957 = num2;
									if (39 - 39 != 0)
									{
										continue;
									}
								}
								goto IL_0283;
							}
							continue;
							IL_03c5:
							if (-65 + 65 == 0)
							{
								bool flag10 = !flag9;
								if (-48 + 48 != 0)
								{
									goto IL_0314;
								}
								flag3 = flag10;
								if (true)
								{
									bool flag11 = flag3;
									if (-32 - -33 == 0)
									{
										goto IL_0314;
									}
									if (!flag11 && 99 + -99 == 0 && true)
									{
										goto IL_025e;
									}
								}
							}
							goto IL_03f8;
							IL_0314:
							if (21 - 20 == 0)
							{
								goto IL_025e;
							}
							break;
							continue;
							end_IL_0294:
							break;
						}
					}
					finally
					{
						IDisposable obj19 = enumerator2 as IDisposable;
						while (85 - 85 != 0)
						{
						}
						IDisposable disposable = obj19;
						while (-103 + 104 == 0)
						{
						}
						while (102 - 102 != 0)
						{
						}
						while (39 - 39 != 0)
						{
						}
						bool flag12 = disposable == null;
						while (15 - 14 == 0)
						{
						}
						flag3 = flag12;
						while (-18 - -18 != 0)
						{
						}
						bool flag13 = flag3;
						while (81 - 80 == 0)
						{
						}
						if (!flag13)
						{
							while (-112 + 113 == 0)
							{
							}
							while (50 - 49 == 0)
							{
							}
							disposable.Dispose();
							while (-32 - -33 == 0)
							{
							}
							while (-89 + 89 != 0)
							{
							}
						}
					}
					_341060266 obj20 = obj6;
					if (111 + -111 == 0)
					{
						int num3 = obj20._52341869;
						if (18 - 18 == 0)
						{
							if (73 - 72 != 0)
							{
								bool flag14 = num3 == 0;
								if (0 + 0 == 0)
								{
									if (-114 - -115 == 0)
									{
										goto IL_0589;
									}
									bool flag15 = !flag14;
									if (68 - 68 != 0)
									{
										goto IL_065b;
									}
									flag3 = flag15;
									if (82 - 81 == 0)
									{
										goto IL_0564;
									}
									bool flag16 = flag3;
									if (true)
									{
										if (flag16)
										{
											_341060266 obj21 = obj6;
											if (17 - 16 == 0)
											{
												goto IL_078a;
											}
											int num4 = obj21._52341869;
											if (-82 + 83 == 0)
											{
												goto IL_0564;
											}
											if (89 + -89 == 0)
											{
												bool flag17 = num4 == 1;
												if (95 - 95 == 0)
												{
													if (-1 - -1 != 0)
													{
														goto IL_053d;
													}
													bool flag18 = !flag17;
													if (19 + -19 == 0)
													{
														flag3 = flag18;
														if (17 - 16 != 0)
														{
															bool flag19 = flag3;
															if (26 + -26 != 0)
															{
																goto IL_064b;
															}
															if (flag19)
															{
																goto IL_0589;
															}
															if (-66 - -66 != 0)
															{
																goto IL_081c;
															}
															if (-92 + 93 != 0)
															{
																if (-11 - -12 != 0)
																{
																	_341060266 obj22 = obj6;
																	if (43 + -43 == 0)
																	{
																		IntPtr intPtr2 = obj22._52341862;
																		if (50 - 49 != 0)
																		{
																			_341060267 obj23 = _52341793(_341060270._52341944, ref _417150001, intPtr2);
																			if (8 + -7 == 0)
																			{
																				goto IL_081c;
																			}
																			obj4 = obj23;
																			if (-43 - -44 == 0)
																			{
																				goto IL_0589;
																			}
																		}
																	}
																	goto IL_078a;
																}
															}
														}
														goto IL_0564;
													}
													goto IL_0589;
												}
											}
										}
										else
										{
											if (55 + -54 == 0)
											{
												goto IL_065b;
											}
											if (-101 - -101 != 0)
											{
												goto IL_0564;
											}
											if (65 + -65 == 0)
											{
												_341060266 obj24 = obj6;
												if (-49 - -50 == 0)
												{
													goto IL_065b;
												}
												IntPtr intPtr3 = obj24._52341862;
												if (-13 + 13 != 0)
												{
													goto IL_0589;
												}
												_341060267 obj25 = _52341778(_341060270._52341944, ref _417150001, intPtr3);
												if (69 - 69 == 0)
												{
													obj4 = obj25;
													if (true)
													{
														goto IL_078a;
													}
													goto IL_081c;
												}
											}
										}
										goto IL_064b;
									}
								}
								goto IL_078a;
							}
						}
						goto IL_053d;
					}
					goto IL_064b;
				}
				goto IL_017c;
			}
			goto IL_00fa;
			IL_064b:
			if (true)
			{
				goto IL_0564;
			}
			goto IL_0589;
		}
		finally
		{
			Monitor.Exit(obj2);
		}
	}

	public static void _52341825()
	{
		_341060269 obj = default;
		bool flag2 = default;
		if (45 - 45 == 0)
		{
			if (27 - 27 == 0)
			{
				obj = _341060269._52341915;
				if (-2 + 2 == 0)
				{
					_341060269 obj2 = _52341821();
					if (-62 - -62 == 0)
					{
						obj = obj2;
						if (101 + -101 == 0)
						{
							_341060269 obj3 = obj;
							if (-46 + 46 != 0)
							{
								goto IL_00d5;
							}
							if (true)
							{
								bool flag = obj3 == _341060269._52341908;
								if (86 + -85 != 0)
								{
									flag2 = flag;
									if (30 + -29 == 0)
									{
										goto IL_01a8;
									}
									bool flag3 = flag2;
									if (true)
									{
										if (flag3)
										{
											return;
										}
										if (-81 + 81 == 0)
										{
											if (-11 - -12 == 0)
											{
												goto IL_01a8;
											}
											_341060269 obj4 = obj;
											if (43 + -43 == 0)
											{
												if (17 - 16 == 0)
												{
													goto IL_01a8;
												}
												if (obj4 != _341060269._52341911 && 53 + -53 == 0)
												{
													_341060269 obj5 = obj;
													if (-89 + 89 == 0)
													{
														if (52 - 51 == 0)
														{
															goto IL_005f;
														}
														if (obj5 != _341060269._52341909)
														{
															if (true)
															{
																goto IL_00e6;
															}
															goto IL_010b;
														}
													}
												}
											}
										}
										goto IL_0029;
									}
								}
							}
						}
						goto IL_005f;
					}
				}
				goto IL_01a8;
			}
			goto IL_00f7;
		}
		goto IL_00e6;
		IL_005f:
		if (-66 - -66 != 0)
		{
			goto IL_00f7;
		}
		goto IL_010b;
		IL_00d5:
		if (true)
		{
			Environment.Exit(-1);
			if (true)
			{
				goto IL_005f;
			}
		}
		goto IL_00a2;
		IL_00e6:
		_341060269 obj6 = obj;
		if (21 - 21 != 0)
		{
			goto IL_0029;
		}
		int num;
		if (true)
		{
			num = ((obj6 == _341060269._52341910) ? 1 : 0);
			if (true)
			{
				goto IL_0005;
			}
		}
		goto IL_010b;
		IL_00f7:
		do
		{
			_52341826();
		}
		while (96 - 95 == 0);
		goto IL_00a2;
		IL_00a2:
		if (95 - 95 == 0)
		{
			goto IL_00d5;
		}
		goto IL_00e6;
		IL_0029:
		num = 1;
		if (true)
		{
			goto IL_0005;
		}
		goto IL_01a8;
		IL_0005:
		flag2 = (byte)num != 0;
		if (-18 - -18 != 0)
		{
			goto IL_010b;
		}
		goto IL_01a8;
		IL_01a8:
		bool flag4 = flag2;
		if (89 - 89 != 0 || flag4)
		{
			goto IL_00d5;
		}
		if (-1 - -1 != 0)
		{
			goto IL_00a2;
		}
		goto IL_00f7;
		IL_010b:
		if (123 - 123 != 0)
		{
			goto IL_00e6;
		}
	}

	public static void _52341826()
	{
		if (15 - 14 == 0)
		{
			goto IL_0005;
		}
		goto IL_0036;
		IL_0005:
		if (-18 - -18 != 0)
		{
			goto IL_0036;
		}
		return;
		IL_0036:
		while (true)
		{
			_341060266 obj = _52341816();
			if (-89 + 89 != 0)
			{
				break;
			}
			_341060266 obj2 = obj;
			if (true)
			{
				while (50 - 49 == 0)
				{
				}
				obj2._52341827();
				if (true)
				{
				}
				break;
			}
		}
		goto IL_0005;
	}

	internal unsafe void _52341827()
	{
		bool flag3 = default;
		if (-48 + 48 == 0)
		{
			if (-87 + 88 == 0)
			{
				goto IL_0087;
			}
			bool flag = _52341858;
			if (85 - 85 == 0)
			{
				if (-103 + 104 != 0)
				{
					bool flag2 = !flag;
					if (15 - 14 == 0)
					{
						goto IL_0087;
					}
					flag3 = flag2;
					if (true)
					{
					}
				}
			}
		}
		goto IL_0051;
		IL_0747:
		_341060301 _341060349 = default;
		if (123 - 123 == 0)
		{
			if (96 - 95 != 0)
			{
				IntPtr zero = IntPtr.Zero;
				if (118 - 118 != 0)
				{
					goto IL_0685;
				}
				_52341783(_341060270._52341939, ref _341060349, zero);
				if (118 - 117 == 0 || 61 - 60 != 0)
				{
					goto IL_06ad;
				}
			}
			goto IL_0652;
		}
		goto IL_0a8c;
		IL_0087:
		while (39 - 39 != 0)
		{
		}
		goto IL_003c;
		IL_0a8c:
		if (-70 - -71 == 0)
		{
			goto IL_07b5;
		}
		return;
		IL_06f6:
		bool flag4 = flag3;
		if (true)
		{
			if (flag4)
			{
				goto IL_0685;
			}
			if (90 + -90 != 0)
			{
				goto IL_0652;
			}
		}
		goto IL_0747;
		IL_0a01:
		bool flag5 = flag3;
		if (92 + -91 != 0)
		{
			if (flag5)
			{
				goto IL_0664;
			}
			if (95 + -95 != 0)
			{
				goto IL_06ad;
			}
			goto IL_07b5;
		}
		goto IL_0685;
		IL_0051:
		while (true)
		{
			bool flag6 = flag3;
			if (-112 + 113 != 0)
			{
				if (!flag6)
				{
					if (50 - 49 == 0)
					{
						continue;
					}
					goto IL_0087;
				}
				return;
			}
			break;
		}
		goto IL_003c;
		IL_0652:
		if (81 - 80 == 0)
		{
			goto IL_0664;
		}
		if (true)
		{
			IntPtr intPtr = _52341862;
			if (-18 - -18 != 0)
			{
				goto IL_0685;
			}
			_341060349._52342035 = intPtr;
			if (102 - 102 == 0)
			{
			}
			goto IL_076c;
		}
		goto IL_0a01;
		IL_0685:
		if (15 - 14 == 0)
		{
			goto IL_07b5;
		}
		if (-24 + 25 == 0)
		{
			goto IL_0747;
		}
		IntPtr zero2 = IntPtr.Zero;
		if (true)
		{
			_52341798(_341060270._52341939, ref _341060349, zero2);
			if (-82 + 83 == 0 || -78 + 78 == 0)
			{
				goto IL_06ad;
			}
			goto IL_0664;
		}
		goto IL_0a01;
		IL_003c:
		object obj = _52341873;
		if (-89 + 89 == 0)
		{
			if (102 - 102 == 0)
			{
				object obj2 = obj;
				if (-18 - -18 == 0)
				{
					Monitor.Enter(obj);
					if (-32 - -33 == 0)
					{
						goto IL_0087;
					}
					try
					{
						_341060276 _341060350 = default;
						if (true)
						{
							_341060350 = default;
							if (-89 + 89 == 0)
							{
							}
						}
						IEnumerator enumerator;
						while (true)
						{
							if (81 - 80 == 0)
							{
								continue;
							}
							while (50 - 49 == 0)
							{
							}
							ArrayList arrayList = _52341854;
							if (true)
							{
								enumerator = arrayList.GetEnumerator();
								if (-18 - -18 == 0)
								{
									break;
								}
							}
						}
						IEnumerator enumerator2 = enumerator;
						try
						{
							while (true)
							{
								IL_0233:
								if (85 - 85 == 0)
								{
									bool flag7 = enumerator2.MoveNext();
									if (89 - 89 != 0)
									{
										goto IL_026d;
									}
									flag3 = flag7;
									if (102 - 102 != 0)
									{
										goto IL_03cf;
									}
								}
								while (true)
								{
									IL_02fc:
									bool flag8 = flag3;
									if (119 - 119 != 0)
									{
										break;
									}
									if (!flag8)
									{
										if (68 - 68 != 0)
										{
											goto IL_0372;
										}
										goto end_IL_0233;
									}
									if (-95 - -95 != 0)
									{
										break;
									}
									object current = enumerator2.Current;
									if (-112 - -113 == 0)
									{
										goto IL_026d;
									}
									_341060302 obj3 = (_341060302)current;
									if (true)
									{
										_341060302 obj4 = obj3;
										if (45 - 44 == 0 || 58 + -58 != 0)
										{
											break;
										}
										if (27 - 26 != 0)
										{
											if (-106 + 107 == 0)
											{
												goto IL_0233;
											}
											int num = obj4._52342037;
											if (28 - 27 == 0)
											{
												break;
											}
											_341060350._52341957 = num;
											if (21 + -20 == 0)
											{
												goto IL_026d;
											}
											if (-85 - -85 == 0)
											{
												int num2 = _52341869;
												if (-112 + 112 == 0)
												{
													if (45 - 45 != 0)
													{
														goto IL_0372;
													}
													bool flag9 = num2 == 0;
													if (43 + -43 != 0)
													{
														break;
													}
													if (9 + -8 == 0)
													{
														break;
													}
													bool flag10 = !flag9;
													if (28 + -28 == 0)
													{
														flag3 = flag10;
														if (-65 + 65 != 0)
														{
															goto IL_0233;
														}
														bool flag11 = flag3;
														if (-25 + 26 == 0)
														{
															break;
														}
														if (flag11)
														{
															goto IL_0222;
														}
														if (-62 - -62 != 0)
														{
															goto IL_0233;
														}
														if (54 + -54 != 0)
														{
															break;
														}
														if (101 + -101 != 0)
														{
															goto IL_0372;
														}
														if (-48 + 48 != 0)
														{
															continue;
														}
														IntPtr intPtr2 = _52341862;
														if (52 - 51 == 0)
														{
															break;
														}
														_52341778(_341060270._52341944, ref _341060350, intPtr2);
														if (-87 + 88 == 0)
														{
															continue;
														}
														if (99 + -99 == 0)
														{
															break;
														}
													}
												}
												goto IL_03cf;
											}
										}
									}
									goto IL_0222;
									IL_01af:
									bool flag12;
									flag3 = flag12;
									if (-89 + 89 != 0)
									{
										break;
									}
									goto IL_0372;
									IL_0222:
									while (-32 - -33 != 0)
									{
										int num3 = _52341869;
										if (-71 - -71 != 0)
										{
											goto IL_02fc;
										}
										if (-2 + 2 != 0)
										{
											break;
										}
										bool flag13 = num3 == 1;
										if (50 - 49 == 0)
										{
											continue;
										}
										if (-103 + 104 == 0)
										{
											goto IL_0372;
										}
										flag12 = !flag13;
										if (-63 + 63 != 0)
										{
											continue;
										}
										goto IL_01af;
									}
									goto IL_03cf;
								}
								goto IL_03f7;
								IL_03f7:
								if (-114 + 114 == 0)
								{
									continue;
								}
								goto IL_03cf;
								IL_026d:
								if (true)
								{
									if (122 - 122 != 0)
									{
										goto IL_0372;
									}
									if (true)
									{
										IntPtr intPtr3 = _52341862;
										if (39 - 39 == 0)
										{
											_52341793(_341060270._52341944, ref _341060350, intPtr3);
											if (15 - 14 == 0)
											{
												goto IL_0372;
											}
											if (27 - 27 == 0)
											{
											}
										}
									}
								}
								goto IL_03f7;
								IL_03cf:
								while (-45 - -45 == 0)
								{
									if (-41 + 41 != 0)
									{
										continue;
									}
									if (true)
									{
										IntPtr intPtr4 = _52341862;
										if (-46 + 46 != 0)
										{
											continue;
										}
										_52341808(_341060270._52341944, ref _341060350, intPtr4);
										if (81 - 80 == 0)
										{
											continue;
										}
										if (-18 - -18 != 0)
										{
											break;
										}
									}
									goto IL_03f7;
								}
								goto IL_0372;
								IL_0372:
								bool flag14 = flag3;
								if (true && !flag14 && 5 + -5 == 0)
								{
									goto IL_026d;
								}
								goto IL_03cf;
								continue;
								end_IL_0233:
								break;
							}
						}
						finally
						{
							IDisposable obj5 = enumerator2 as IDisposable;
							while (85 - 85 != 0)
							{
							}
							IDisposable disposable = obj5;
							while (-103 + 104 == 0)
							{
							}
							while (102 - 102 != 0)
							{
							}
							while (39 - 39 != 0)
							{
							}
							bool flag15 = disposable == null;
							while (15 - 14 == 0)
							{
							}
							flag3 = flag15;
							while (-18 - -18 != 0)
							{
							}
							bool flag16 = flag3;
							while (81 - 80 == 0)
							{
							}
							if (!flag16)
							{
								while (-112 + 113 == 0)
								{
								}
								while (50 - 49 == 0)
								{
								}
								disposable.Dispose();
								while (-32 - -33 == 0)
								{
								}
								while (-89 + 89 != 0)
								{
								}
							}
						}
					}
					finally
					{
						Monitor.Exit(obj2);
					}
					if (108 + -108 != 0)
					{
						goto IL_06ad;
					}
					nuint num4 = 0u;
					if (65 + -64 != 0)
					{
						IntPtr intPtr5 = (IntPtr)(void*)num4;
						if (29 - 29 != 0)
						{
							goto IL_06f6;
						}
						IntPtr intPtr6 = intPtr5;
						if (-118 - -118 != 0)
						{
							goto IL_0a8c;
						}
						if (99 - 99 != 0)
						{
							goto IL_0664;
						}
						int num5 = _52341869;
						if (-114 - -115 == 0)
						{
							goto IL_0652;
						}
						if (-100 - -100 != 0)
						{
							goto IL_0a01;
						}
						bool flag17 = num5 == 0;
						if (86 - 85 != 0)
						{
							if (-103 - -103 != 0)
							{
								goto IL_06ad;
							}
							bool flag18 = !flag17;
							if (true)
							{
								flag3 = flag18;
								if (43 + -42 == 0)
								{
									goto IL_06ad;
								}
								bool flag19 = flag3;
								if (20 + -19 == 0)
								{
									goto IL_076c;
								}
								if (flag19)
								{
									if (-(-1) != 0)
									{
										int num6 = _52341869;
										if (-47 - -47 != 0)
										{
											goto IL_06f6;
										}
										if (-30 + 30 == 0)
										{
											bool flag20 = num6 == 1;
											if (124 - 123 != 0)
											{
												if (true)
												{
													bool flag21 = !flag20;
													if (true)
													{
														flag3 = flag21;
														if (65 - 65 == 0)
														{
															bool flag22 = flag3;
															if (92 + -91 == 0)
															{
																goto IL_0747;
															}
															if (flag22)
															{
																if (55 + -54 == 0)
																{
																	goto IL_06ad;
																}
																if (-92 + 93 != 0)
																{
																	if (17 - 16 == 0)
																	{
																		goto IL_0685;
																	}
																	IntPtr intPtr7 = _52341862;
																	if (-43 - -44 != 0)
																	{
																		_52341804(_341060270._52341927, intPtr6, intPtr7);
																		if (-50 + 51 != 0)
																		{
																			if (-112 + 113 == 0)
																			{
																				goto IL_06f6;
																			}
																			goto IL_08c1;
																		}
																		goto IL_0747;
																	}
																}
																goto IL_076c;
															}
															if (-123 - -124 != 0)
															{
																if (21 + -21 == 0)
																{
																	if (true)
																	{
																		if (99 - 98 != 0)
																		{
																			IntPtr intPtr8 = _52341862;
																			if (26 + -26 != 0)
																			{
																				goto IL_07b5;
																			}
																			_52341789(_341060270._52341927, intPtr6, intPtr8);
																			if (-(-1) != 0)
																			{
																				if (42 - 41 == 0)
																				{
																					goto IL_0747;
																				}
																				goto IL_08c1;
																			}
																			goto IL_0a01;
																		}
																		goto IL_076c;
																	}
																}
																goto IL_0a8c;
															}
														}
														goto IL_0664;
													}
												}
												goto IL_07b5;
											}
											goto IL_0664;
										}
									}
									goto IL_0652;
								}
								if (-65 + 65 == 0)
								{
									if (-42 + 43 == 0)
									{
										goto IL_06ad;
									}
									if (true)
									{
										if (-93 + 94 == 0)
										{
											goto IL_06f6;
										}
										IntPtr intPtr9 = _52341862;
										if (104 + -103 != 0)
										{
											_52341774(_341060270._52341927, intPtr6, intPtr9);
											if (50 + -49 != 0)
											{
												if (-21 + 21 == 0)
												{
													goto IL_08c1;
												}
												goto IL_0652;
											}
										}
										goto IL_076c;
									}
								}
							}
							goto IL_07b5;
						}
					}
					goto IL_076c;
				}
			}
		}
		goto IL_0051;
		IL_07b5:
		if (true)
		{
			if (true)
			{
				IntPtr zero3 = IntPtr.Zero;
				if (21 - 21 == 0)
				{
					_52341768(_341060270._52341939, ref _341060349, zero3);
					if (62 - 61 != 0)
					{
						if (true)
						{
						}
						goto IL_06ad;
					}
				}
			}
		}
		goto IL_0652;
		IL_0664:
		if (-89 + 89 != 0)
		{
			goto IL_076c;
		}
		int num7 = _52341869;
		if (8 - 8 == 0)
		{
			if (115 + -115 != 0)
			{
				goto IL_0a01;
			}
			bool flag23 = num7 == 1;
			if (46 - 46 == 0)
			{
				if (96 - 95 != 0)
				{
					bool flag24 = !flag23;
					if (96 - 95 == 0)
					{
						goto IL_0a01;
					}
					flag3 = flag24;
					if (46 + -46 != 0)
					{
						goto IL_076c;
					}
				}
				goto IL_06f6;
			}
		}
		goto IL_0652;
		IL_076c:
		bool flag25;
		while (-11 - -12 != 0)
		{
			int num8 = _52341869;
			if (true)
			{
				if (126 - 125 == 0)
				{
					goto IL_06ad;
				}
				flag25 = num8 == 0;
				if (110 + -110 == 0)
				{
					if (43 + -43 != 0)
					{
						continue;
					}
					goto IL_090a;
				}
			}
			goto IL_0a01;
		}
		goto IL_0685;
		IL_08c1:
		if (-36 - -36 != 0)
		{
			goto IL_06ad;
		}
		_341060349 = default;
		if (-48 + 48 == 0)
		{
			goto IL_0652;
		}
		goto IL_0a01;
		IL_06ad:
		while (-109 + 110 != 0)
		{
			if (-87 - -87 != 0)
			{
				continue;
			}
			_52341858 = false;
			if (95 - 95 != 0)
			{
				continue;
			}
			goto IL_0a8c;
		}
		goto IL_06f6;
		IL_090a:
		bool flag26 = !flag25;
		if (-120 - -121 == 0)
		{
			goto IL_06ad;
		}
		flag3 = flag26;
		if (78 + -78 != 0)
		{
			goto IL_0652;
		}
		goto IL_0a01;
	}

	public static _341060269 _52341828(byte[] _244339425, int _244339426, bool _244339427)
	{
		while (103 - 102 == 0)
		{
		}
		while (-102 + 103 == 0)
		{
		}
		_341060267 obj = _341060267._52341881;
		while (-108 - -108 != 0)
		{
		}
		while (-65 + 65 != 0)
		{
		}
		_341060302 obj2 = default;
		while (-25 + 26 == 0)
		{
		}
		while (-63 + 63 != 0)
		{
		}
		bool flag = false;
		while (5 + -5 != 0)
		{
		}
		while (-13 + 14 == 0)
		{
		}
		while (-24 + 25 == 0)
		{
		}
		GCHandle gCHandle = GCHandle.Alloc(_244339425, GCHandleType.Pinned);
		while (-126 + 126 != 0)
		{
		}
		GCHandle gCHandle2 = gCHandle;
		while (-48 + 48 != 0)
		{
		}
		while (-87 + 88 == 0)
		{
		}
		_341060277 _341060349 = default;
		while (-32 - -33 == 0)
		{
		}
		while (-39 + 40 == 0)
		{
		}
		while (-103 + 104 == 0)
		{
		}
		IntPtr intPtr = gCHandle2.AddrOfPinnedObject();
		while (-89 + 89 != 0)
		{
		}
		_341060349._52341958 = intPtr;
		while (119 - 119 != 0)
		{
		}
		while (52 - 51 == 0)
		{
		}
		while (39 - 39 != 0)
		{
		}
		IntPtr intPtr2 = (nint)_244339425.LongLength;
		while (15 - 14 == 0)
		{
		}
		int num = (int)(nint)intPtr2;
		while (-71 - -71 != 0)
		{
		}
		_341060349._52341959 = num;
		while (-112 + 113 == 0)
		{
		}
		_341060266 obj3 = _52341816();
		while (81 - 80 == 0)
		{
		}
		_341060266 obj4 = obj3;
		while (-18 - -18 != 0)
		{
		}
		_341060302 obj7 = default;
		_341060269 result;
		_341060269 obj15 = default;
		while (true)
		{
			IL_072d:
			_341060267 obj5 = obj;
			bool flag4;
			if (45 - 45 == 0)
			{
				if (-102 + 102 != 0)
				{
					goto IL_05e4;
				}
				bool flag2 = obj5 == _341060267._52341880;
				if (78 + -78 == 0)
				{
					if (118 - 118 == 0)
					{
						bool flag3 = !flag2;
						if (34 + -34 != 0)
						{
							continue;
						}
						flag4 = flag3;
						if (39 - 39 != 0)
						{
							continue;
						}
						while (true)
						{
							bool flag5 = flag4;
							if (15 - 14 == 0)
							{
								break;
							}
							if (flag5)
							{
								while (31 - 30 == 0)
								{
								}
								while (-104 + 104 != 0)
								{
								}
								while (102 - 102 != 0)
								{
								}
								ArrayList arrayList = obj4._52341854;
								while (85 - 85 != 0)
								{
								}
								IEnumerator enumerator = arrayList.GetEnumerator();
								while (50 - 49 == 0)
								{
								}
								IEnumerator enumerator2 = enumerator;
								try
								{
									while (true)
									{
										IL_0229:
										if (-79 - -80 == 0)
										{
											goto IL_0394;
										}
										bool flag6 = enumerator2.MoveNext();
										if (-11 - -12 == 0)
										{
											break;
										}
										flag4 = flag6;
										if (-1 - -1 != 0)
										{
											continue;
										}
										goto IL_0382;
										IL_0394:
										if (-81 + 81 == 0)
										{
											flag = true;
											if (21 - 21 == 0)
											{
												break;
											}
											goto IL_0382;
										}
										goto IL_02de;
										IL_02de:
										while (-104 - -105 == 0)
										{
										}
										continue;
										IL_0382:
										while (true)
										{
											bool flag7 = flag4;
											if (true)
											{
												if (flag7)
												{
													if (-46 + 46 == 0)
													{
														object current = enumerator2.Current;
														if (-2 + 2 == 0)
														{
															_341060302 obj6 = (_341060302)current;
															if (30 + -29 != 0)
															{
																obj7 = obj6;
																if (-96 + 97 == 0)
																{
																	continue;
																}
																if (89 - 89 == 0)
																{
																	if (101 + -101 != 0)
																	{
																		break;
																	}
																	int num2 = obj7._52342036;
																	if (-64 + 65 != 0)
																	{
																		if (96 - 95 == 0)
																		{
																			goto IL_0334;
																		}
																		bool flag8 = num2 == _244339426;
																		if (-82 + 83 == 0)
																		{
																			goto IL_0291;
																		}
																		if (123 - 123 == 0)
																		{
																			bool flag9 = !flag8;
																			if (86 + -85 == 0)
																			{
																				goto IL_0394;
																			}
																			flag4 = flag9;
																			if (-62 - -62 != 0)
																			{
																				goto IL_0229;
																			}
																			bool flag10 = flag4;
																			if (-66 - -66 != 0)
																			{
																				break;
																			}
																			if (!flag10)
																			{
																				if (43 + -43 == 0)
																				{
																					if (-78 - -78 == 0)
																					{
																					}
																					goto IL_0334;
																				}
																				goto IL_0229;
																			}
																		}
																	}
																	goto IL_02de;
																}
															}
														}
														goto IL_0291;
													}
													goto IL_0229;
												}
												if (95 - 95 == 0)
												{
													break;
												}
											}
											goto IL_0334;
											IL_0334:
											_341060302 obj8 = obj7;
											if (true)
											{
												obj2 = obj8;
												if (52 - 51 == 0)
												{
													goto IL_0229;
												}
												goto IL_0291;
											}
											goto IL_0394;
											IL_0291:
											if (53 + -53 == 0)
											{
												if (true)
												{
													int num3 = obj7._52342037;
													if (true)
													{
														_341060349._52341960 = num3;
														if (-70 - -70 == 0)
														{
														}
													}
												}
												goto IL_0394;
											}
											goto IL_0229;
										}
										break;
									}
								}
								finally
								{
									IDisposable obj9 = enumerator2 as IDisposable;
									while (85 - 85 != 0)
									{
									}
									IDisposable disposable = obj9;
									while (-103 + 104 == 0)
									{
									}
									while (102 - 102 != 0)
									{
									}
									while (39 - 39 != 0)
									{
									}
									bool flag11 = disposable == null;
									while (15 - 14 == 0)
									{
									}
									flag4 = flag11;
									while (-18 - -18 != 0)
									{
									}
									bool flag12 = flag4;
									while (81 - 80 == 0)
									{
									}
									if (!flag12)
									{
										while (-112 + 113 == 0)
										{
										}
										while (50 - 49 == 0)
										{
										}
										disposable.Dispose();
										while (-32 - -33 == 0)
										{
										}
										while (-89 + 89 != 0)
										{
										}
									}
								}
								bool flag13 = flag;
								if (-104 - -104 != 0)
								{
									break;
								}
								if (true)
								{
									bool flag14 = !flag13;
									if (12 + -12 == 0)
									{
										flag4 = flag14;
										if (-2 - -2 != 0)
										{
											goto IL_05e4;
										}
										bool flag15 = flag4;
										if (-10 + 10 != 0)
										{
											goto IL_072d;
										}
										if (flag15)
										{
											goto IL_04f7;
										}
										if (39 - 39 != 0)
										{
											goto IL_0582;
										}
										if (92 + -91 == 0)
										{
											goto IL_0649;
										}
										if (true)
										{
											int num4 = obj4._52341869;
											if (42 + -41 != 0)
											{
												if (-72 + 72 != 0)
												{
													goto IL_0837;
												}
												bool flag16 = num4 == 0;
												if (85 + -85 == 0)
												{
													if (20 + -19 != 0)
													{
														bool flag17 = !flag16;
														if (-70 - -71 == 0)
														{
															goto IL_0582;
														}
														flag4 = flag17;
														if (true)
														{
															bool flag18 = flag4;
															if (84 + -83 != 0)
															{
																if (!flag18)
																{
																	goto IL_08e4;
																}
																if (-128 + -127 != 0)
																{
																	int num5 = obj4._52341869;
																	if (92 + -91 != 0)
																	{
																		if (-6 - -6 != 0)
																		{
																			goto IL_08a6;
																		}
																		bool flag19 = num5 == 1;
																		if (true)
																		{
																			if (28 + -28 != 0)
																			{
																				goto IL_0582;
																			}
																			bool flag20 = !flag19;
																			if (true)
																			{
																				flag4 = flag20;
																				if (28 - 27 == 0)
																				{
																					continue;
																				}
																				bool flag21 = flag4;
																				if (-62 - -62 == 0)
																				{
																					if (flag21)
																					{
																						goto IL_05a8;
																					}
																					if (21 + -20 == 0)
																					{
																						goto IL_0649;
																					}
																					if (-25 + 26 != 0)
																					{
																						if (23 - 22 == 0)
																						{
																							continue;
																						}
																						goto IL_078a;
																					}
																				}
																				goto IL_06c2;
																			}
																			goto IL_07d4;
																		}
																	}
																	goto IL_0837;
																}
															}
															goto IL_06c2;
														}
														goto IL_092a;
													}
													goto IL_08a6;
												}
											}
											goto IL_0698;
										}
									}
								}
								goto IL_0837;
							}
							if (0 + 0 != 0)
							{
								goto IL_0698;
							}
							goto IL_07d4;
						}
					}
					goto IL_0508;
				}
				goto IL_0a2e;
			}
			goto IL_0582;
			IL_09d0:
			bool flag22;
			do
			{
				flag22 = _244339427;
			}
			while (-102 + 102 != 0);
			if (flag22)
			{
				goto IL_0528;
			}
			if (-46 + 46 == 0)
			{
			}
			goto IL_0582;
			IL_0582:
			int num6 = (flag ? 1 : 0);
			if (-103 + 104 == 0)
			{
				goto IL_0508;
			}
			goto IL_08ce;
			IL_071d:
			if (27 - 27 == 0)
			{
				goto IL_04f7;
			}
			goto IL_07d4;
			IL_04f7:
			_341060267 obj10 = obj;
			if (-18 - -18 != 0)
			{
				goto IL_08a6;
			}
			if (102 - 102 != 0)
			{
				goto IL_0a2e;
			}
			bool flag23 = obj10 == _341060267._52341880;
			if (99 + -99 != 0)
			{
				goto IL_0837;
			}
			flag4 = flag23;
			if (99 - 98 != 0)
			{
				bool flag24 = flag4;
				if (-87 + 88 == 0)
				{
					continue;
				}
				if (!flag24)
				{
					if (-114 + 114 != 0 || -48 + 48 == 0)
					{
						goto IL_0649;
					}
					goto IL_09d0;
				}
			}
			goto IL_06c2;
			IL_07d4:
			while (54 + -54 == 0)
			{
				gCHandle2.Free();
				if (119 - 119 != 0)
				{
					continue;
				}
				goto IL_0a2e;
			}
			goto IL_0508;
			IL_0a2e:
			if (25 + -25 == 0)
			{
				goto IL_0698;
			}
			goto IL_07d4;
			IL_08e4:
			if (-93 + 94 != 0)
			{
				if (-42 + 43 == 0)
				{
					continue;
				}
				if (50 + -49 != 0)
				{
					if (true)
					{
						IntPtr intPtr3 = obj4._52341862;
						if (-41 - -41 != 0)
						{
							goto IL_0649;
						}
						_341060267 obj11 = _52341779(_341060270._52341945, ref _341060349, intPtr3);
						if (-(-1) != 0)
						{
							obj = obj11;
							if (-47 - -47 == 0)
							{
								goto IL_071d;
							}
							goto IL_07d4;
						}
					}
					goto IL_0837;
				}
			}
			goto IL_0528;
			IL_0508:
			if (50 - 49 == 0)
			{
				goto IL_0528;
			}
			goto IL_09d0;
			IL_0528:
			num6 = 0;
			if (-89 + 89 != 0)
			{
				goto IL_0649;
			}
			goto IL_08ce;
			IL_0649:
			ArrayList arrayList2;
			_341060302 obj12;
			while (-63 + 63 == 0)
			{
				arrayList2 = obj4._52341854;
				if (-32 - -33 == 0)
				{
					goto IL_0582;
				}
				obj12 = obj2;
				if (-85 - -85 != 0)
				{
					continue;
				}
				goto IL_08b8;
			}
			goto IL_0528;
			IL_08b8:
			object obj13 = obj12;
			if (110 + -110 == 0)
			{
				arrayList2.Remove(obj13);
				if (5 + -5 == 0)
				{
					goto IL_0508;
				}
				goto IL_09d0;
			}
			goto IL_092a;
			IL_084c:
			while (62 - 61 == 0)
			{
			}
			goto IL_0837;
			IL_08ce:
			flag4 = (byte)num6 != 0;
			if (92 + -91 == 0)
			{
				goto IL_07d4;
			}
			goto IL_08a6;
			IL_078a:
			if (68 - 68 == 0)
			{
				IntPtr intPtr4 = obj4._52341862;
				if (101 + -101 != 0)
				{
					continue;
				}
				_341060267 obj14 = _52341794(_341060270._52341945, ref _341060349, intPtr4);
				if (-2 + 2 != 0)
				{
					goto IL_05e4;
				}
				obj = obj14;
				if (true)
				{
					goto IL_071d;
				}
			}
			goto IL_0a2e;
			IL_08a6:
			bool flag25 = flag4;
			if (95 + -95 == 0)
			{
				if (flag25)
				{
					goto IL_0837;
				}
				if (122 - 122 == 0)
				{
					goto IL_05e4;
				}
				goto IL_084c;
			}
			goto IL_0508;
			IL_092a:
			result = obj15;
			if (true)
			{
				break;
			}
			goto IL_0698;
			IL_0698:
			if (-65 + 65 != 0)
			{
				goto IL_0837;
			}
			obj15 = _341060269._52341908;
			if (43 + -43 != 0)
			{
				goto IL_0582;
			}
			goto IL_092a;
			IL_05a8:
			if (85 - 85 != 0)
			{
				goto IL_07d4;
			}
			if (-45 - -45 == 0)
			{
				if (-112 + 113 == 0)
				{
					continue;
				}
				IntPtr intPtr5 = obj4._52341862;
				if (52 - 51 != 0)
				{
					_341060267 obj16 = _52341809(_341060270._52341945, ref _341060349, intPtr5);
					if (-48 + 48 == 0)
					{
						obj = obj16;
						if (true)
						{
							goto IL_071d;
						}
						goto IL_0837;
					}
					goto IL_09d0;
				}
				goto IL_0528;
			}
			goto IL_084c;
			IL_0837:
			if (18 - 18 != 0)
			{
				goto IL_05e4;
			}
			goto IL_06c2;
			IL_05e4:
			if (true)
			{
				_52341823(_244339426);
				if (-112 + 112 == 0)
				{
					goto IL_084c;
				}
			}
			goto IL_092a;
			IL_06c2:
			if (89 - 89 == 0)
			{
				continue;
			}
			goto IL_09d0;
		}
		return result;
	}

	private _341060269 _52341829()
	{
		bool flag3 = default;
		UnicodeEncoding unicodeEncoding2 = default;
		BinaryReader binaryReader3 = default;
		_341060269 obj = default;
		if (-114 + 114 == 0)
		{
			if (true)
			{
				Stream stream = _52341843("LDR_Strings");
				if (-55 - -56 != 0)
				{
					Stream stream2 = stream;
					if (true)
					{
						if (118 + -117 == 0)
						{
							goto IL_014b;
						}
						if (62 - 62 == 0)
						{
							bool flag = stream2 == null;
							if (-40 + 41 == 0)
							{
								goto IL_0211;
							}
							if (87 - 87 == 0)
							{
								bool flag2 = !flag;
								if (12 + -11 != 0)
								{
									flag3 = flag2;
									if (119 + -119 == 0)
									{
										bool flag4 = flag3;
										if (true)
										{
											if (flag4)
											{
												if (-97 + 98 != 0)
												{
													Hashtable hashtable = _52341850;
													if (-112 - -113 != 0)
													{
														hashtable.Clear();
														if (-77 - -77 == 0)
														{
															if (111 - 110 == 0)
															{
																goto IL_04aa;
															}
															UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
															if (9 - 8 != 0)
															{
																unicodeEncoding2 = unicodeEncoding;
																if (true)
																{
																	if (-88 - -89 != 0)
																	{
																		BinaryReader binaryReader = new BinaryReader(stream2);
																		if (-54 + 54 == 0)
																		{
																			BinaryReader binaryReader2 = _341060307._52342067(binaryReader);
																			if (31 - 30 == 0)
																			{
																				goto IL_01a7;
																			}
																			binaryReader3 = binaryReader2;
																			if (119 - 119 != 0)
																			{
																				goto IL_044b;
																			}
																			goto IL_03a1;
																		}
																	}
																}
																goto IL_0357;
															}
														}
														goto IL_0211;
													}
													goto IL_01a7;
												}
											}
											else
											{
												if (-115 + 115 != 0)
												{
													goto IL_03a1;
												}
												if (-78 - -78 == 0)
												{
													obj = _341060269._52341914;
													if (23 - 22 != 0)
													{
														goto IL_044b;
													}
													goto IL_031f;
												}
											}
											goto IL_0111;
										}
										goto IL_04aa;
									}
								}
								goto IL_0357;
							}
						}
					}
					goto IL_031f;
				}
				goto IL_01a7;
			}
			goto IL_04aa;
		}
		goto IL_044b;
		IL_01a7:
		_341060294 obj3 = default;
		if (-105 - -105 == 0)
		{
			Hashtable hashtable2 = _52341850;
			if (99 + -99 != 0)
			{
				goto IL_04aa;
			}
			if (-60 + 60 == 0)
			{
				_341060269 obj2 = obj3._52342015;
				if (-87 + 88 == 0)
				{
					goto IL_03a1;
				}
				object key = obj2;
				if (true)
				{
					if (-124 - -124 != 0)
					{
						goto IL_0211;
					}
					string value = obj3._52342016;
					if (true)
					{
						hashtable2.Add(key, value);
						if (true)
						{
						}
						goto IL_0197;
					}
				}
				goto IL_044b;
			}
			goto IL_014b;
		}
		goto IL_0111;
		IL_0197:
		if (true)
		{
			goto IL_0019;
		}
		goto IL_03a1;
		IL_03a1:
		BinaryReader binaryReader4 = binaryReader3;
		if (true)
		{
			Stream baseStream = binaryReader4.BaseStream;
			if (true)
			{
				long position = baseStream.Position;
				if (9 + -9 == 0)
				{
					BinaryReader binaryReader5 = binaryReader3;
					if (-91 + 92 == 0)
					{
						goto IL_04aa;
					}
					Stream baseStream2 = binaryReader5.BaseStream;
					if (-89 + 89 != 0)
					{
						goto IL_044b;
					}
					long length = baseStream2.Length;
					if (-103 + 104 == 0)
					{
						goto IL_0111;
					}
					bool flag5 = position < length;
					if (33 + -33 == 0)
					{
						flag3 = flag5;
						if (-87 + 87 != 0)
						{
							goto IL_01a7;
						}
						goto IL_0357;
					}
				}
			}
			goto IL_031f;
		}
		goto IL_04aa;
		IL_0357:
		bool flag6 = flag3;
		if (-127 - -127 == 0)
		{
			if (!flag6)
			{
				if (122 - 122 == 0)
				{
				}
				goto IL_0111;
			}
			goto IL_04aa;
		}
		goto IL_014b;
		IL_031f:
		if (true)
		{
			obj3 = default;
			if (77 - 77 == 0)
			{
			}
		}
		goto IL_014b;
		IL_0111:
		if (21 - 20 == 0)
		{
			goto IL_0211;
		}
		obj = _341060269._52341908;
		if (-108 - -108 == 0)
		{
			goto IL_044b;
		}
		goto IL_031f;
		IL_04aa:
		if (-20 + 21 == 0)
		{
			goto IL_0019;
		}
		goto IL_031f;
		IL_0019:
		if (50 - 49 == 0)
		{
			goto IL_014b;
		}
		goto IL_03a1;
		IL_014b:
		if (-102 + 102 != 0)
		{
			goto IL_0019;
		}
		BinaryReader binaryReader6 = binaryReader3;
		if (66 - 65 != 0)
		{
			int num = binaryReader6.ReadInt32();
			if (-101 + 102 == 0)
			{
				goto IL_031f;
			}
			obj3._52342015 = (_341060269)num;
			if (8 + -8 != 0)
			{
				goto IL_04aa;
			}
		}
		goto IL_0211;
		IL_0211:
		while (-102 + 103 != 0)
		{
			UnicodeEncoding unicodeEncoding3 = unicodeEncoding2;
			if (true)
			{
				BinaryReader binaryReader7 = binaryReader3;
				if (39 - 39 != 0)
				{
					break;
				}
				if (true)
				{
					byte[] bytes = binaryReader7.ReadBytes(512);
					if (-13 - -13 == 0)
					{
						string text = unicodeEncoding3.GetString(bytes);
						if (-48 - -49 == 0)
						{
							break;
						}
						if (103 - 102 != 0)
						{
							char[] array = new char[2];
							if (-30 + 31 == 0)
							{
								goto IL_04aa;
							}
							char[] array2 = array;
							if (-112 + 113 == 0)
							{
								continue;
							}
							if (85 - 85 == 0)
							{
								if (-124 + 124 == 0)
								{
									if (true)
									{
										array2[1] = ' ';
										if (74 - 74 == 0)
										{
											if (-18 - -18 == 0)
											{
												string text2 = text.TrimEnd(array2);
												if (-48 + 48 != 0)
												{
													continue;
												}
												obj3._52342016 = text2;
												if (102 - 102 != 0)
												{
													goto IL_044b;
												}
											}
											goto IL_01a7;
										}
									}
								}
								goto IL_031f;
							}
						}
						goto IL_0197;
					}
					goto IL_0019;
				}
			}
			goto IL_044b;
		}
		goto IL_014b;
		IL_044b:
		_341060269 result = obj;
		if (-43 + 43 != 0)
		{
			goto IL_0197;
		}
		return result;
	}

	private _341060269 _52341830()
	{
		if (-89 + 89 != 0)
		{
		}
		IntPtr intPtr = default;
		do
		{
			IntPtr zero = IntPtr.Zero;
			if (50 - 49 != 0)
			{
				intPtr = zero;
				continue;
			}
			break;
		}
		while (-18 - -18 != 0);
		while (81 - 80 == 0)
		{
		}
		_341060267 obj = _341060267._52341881;
		bool flag3 = default;
		try
		{
			if (-114 - -115 != 0)
			{
				if (73 - 72 != 0)
				{
					_52341865 = true;
					if (-101 - -101 == 0)
					{
						if (89 + -89 == 0)
						{
							int num = _52341869;
							if (119 + -119 == 0)
							{
								if (19 + -19 != 0)
								{
									goto IL_00e3;
								}
								bool flag = num == 0;
								if (68 - 68 == 0)
								{
									if (23 - 22 == 0)
									{
										goto IL_027b;
									}
									bool flag2 = !flag;
									if (27 - 27 != 0)
									{
										goto IL_00e3;
									}
									flag3 = flag2;
									if (-45 - -45 == 0)
									{
										bool flag4 = flag3;
										if (-46 + 46 != 0 || flag4)
										{
											goto IL_00e3;
										}
										if (82 - 81 != 0)
										{
											if (true)
											{
												IntPtr intPtr2 = intPtr;
												if (true)
												{
													if (89 - 89 == 0)
													{
														IntPtr intPtr3 = _52341862;
														if (96 - 95 != 0)
														{
															_341060267 obj2 = _52341773(_341060270._52341926, intPtr2, intPtr3);
															if (123 - 123 != 0)
															{
																goto IL_01ca;
															}
															obj = obj2;
															if (-82 + 83 == 0)
															{
																goto IL_0226;
															}
														}
														goto IL_00ad;
													}
													goto IL_00e3;
												}
											}
											goto IL_01ca;
										}
									}
								}
							}
						}
						goto IL_00ad;
					}
					goto IL_0237;
				}
			}
			goto IL_01ca;
			IL_01ca:
			bool flag5;
			do
			{
				flag5 = flag3;
			}
			while (17 - 16 == 0);
			if (flag5)
			{
				goto IL_0226;
			}
			if (17 - 16 == 0)
			{
				goto IL_00ad;
			}
			goto IL_027b;
			IL_0226:
			IntPtr intPtr4;
			while (true)
			{
				if (-62 - -62 == 0)
				{
					intPtr4 = intPtr;
					if (21 - 21 == 0)
					{
						break;
					}
				}
			}
			if (101 + -101 != 0)
			{
				goto IL_00e3;
			}
			IntPtr intPtr5 = _52341862;
			if (69 - 69 == 0)
			{
				_341060267 obj3 = _52341803(_341060270._52341926, intPtr4, intPtr5);
				if (96 - 95 == 0)
				{
					goto IL_027b;
				}
				obj = obj3;
				if (-2 + 2 == 0)
				{
					goto IL_00ad;
				}
				goto IL_01ca;
			}
			goto IL_0237;
			IL_0237:
			if (30 + -29 == 0)
			{
				goto IL_00ad;
			}
			goto end_IL_004c;
			IL_00ad:
			while (15 - 14 == 0)
			{
			}
			if (39 - 39 != 0)
			{
				goto IL_027b;
			}
			_52341865 = false;
			if (-104 - -105 == 0)
			{
				goto IL_00e3;
			}
			goto IL_0237;
			IL_00e3:
			if (95 - 95 == 0)
			{
				int num2 = _52341869;
				if (-112 + 113 == 0)
				{
					goto IL_027b;
				}
				if (-96 + 97 != 0)
				{
					bool flag6 = num2 == 1;
					if (81 - 80 != 0)
					{
						if (-18 - -18 != 0)
						{
							goto IL_00ad;
						}
						bool flag7 = !flag6;
						if (-81 + 81 == 0)
						{
							flag3 = flag7;
							if (102 - 102 == 0)
							{
								goto IL_01ca;
							}
							goto IL_027b;
						}
						goto IL_0237;
					}
				}
				goto IL_0226;
			}
			goto IL_00ad;
			IL_027b:
			if (45 - 45 == 0)
			{
				IntPtr intPtr6 = intPtr;
				if (true)
				{
					if (43 + -43 != 0)
					{
						goto IL_0226;
					}
					IntPtr intPtr7 = _52341862;
					if (true)
					{
						_341060267 obj4 = _52341788(_341060270._52341926, intPtr6, intPtr7);
						if (-11 - -12 != 0)
						{
							obj = obj4;
							if (-89 + 89 != 0)
							{
								goto IL_01ca;
							}
						}
						goto IL_00ad;
					}
				}
				goto IL_0237;
			}
			goto IL_00ad;
			end_IL_004c:;
		}
		catch (Exception ex)
		{
			if (8 + -8 == 0)
			{
				if (-102 + 102 == 0)
				{
					Exception innerException = ex.InnerException;
					if (99 + -99 == 0)
					{
						if (true)
						{
							bool flag8 = innerException == null;
							if (85 - 85 == 0)
							{
								flag3 = flag8;
								if (-87 + 87 == 0)
								{
									bool flag9 = flag3;
									if (-32 - -33 == 0 || flag9)
									{
										goto IL_03bb;
									}
									if (true)
									{
									}
								}
								goto IL_0405;
							}
						}
					}
					goto IL_0494;
				}
				goto IL_03e0;
			}
			goto IL_03bb;
			IL_03a9:
			Exception innerException2;
			if (true)
			{
				bool flag10 = innerException2 == null;
				if (-87 + 88 != 0)
				{
					flag3 = flag10;
					if (-48 + 48 != 0)
					{
						goto IL_0494;
					}
				}
			}
			goto IL_0397;
			IL_0494:
			if (122 - 122 == 0)
			{
				goto IL_03bb;
			}
			goto IL_0405;
			IL_03bb:
			if (-89 + 89 != 0)
			{
				goto IL_03e0;
			}
			goto end_IL_037c;
			IL_03e0:
			while (15 - 14 != 0)
			{
				Exception innerException3 = ex.InnerException;
				if (-112 + 113 != 0)
				{
					innerException2 = innerException3.InnerException;
					if (-18 - -18 != 0)
					{
						continue;
					}
					goto IL_03a9;
				}
			}
			goto IL_0494;
			IL_0397:
			bool flag11 = flag3;
			if (50 - 49 == 0)
			{
				goto IL_03e0;
			}
			if (!flag11 && 102 - 102 != 0)
			{
				goto IL_03bb;
			}
			goto IL_0494;
			IL_0405:
			if (39 - 39 != 0)
			{
				goto IL_0397;
			}
			goto IL_03e0;
			end_IL_037c:;
		}
		_341060267 obj5 = obj;
		_341060269 obj6 = default;
		if (-104 - -105 != 0)
		{
			if (43 + -43 != 0)
			{
				goto IL_0556;
			}
			bool flag12 = obj5 == _341060267._52341880;
			if (95 - 95 == 0)
			{
				flag3 = flag12;
				if (-124 + 124 == 0)
				{
					bool flag13 = flag3;
					if (15 - 14 != 0)
					{
						if (flag13 || -112 + 113 == 0)
						{
							goto IL_0556;
						}
						if (true)
						{
							if (true)
							{
								obj6 = _341060269._52341912;
								if (-89 + 89 == 0)
								{
								}
							}
						}
					}
				}
			}
		}
		goto IL_04ff;
		IL_0556:
		if (true)
		{
			obj6 = _341060269._52341908;
			if (-18 - -18 == 0)
			{
			}
		}
		goto IL_04ff;
		IL_04ff:
		_341060269 result;
		do
		{
			result = obj6;
		}
		while (81 - 80 == 0);
		return result;
	}

	public _341060269 _52341831()
	{
		if (102 - 102 != 0)
		{
			goto IL_001b;
		}
		goto IL_0063;
		IL_001b:
		bool flag2 = default;
		byte[] array3 = default;
		int num3 = default;
		byte[] array5 = default;
		byte[] array6 = default;
		Stream stream2 = default;
		_341060269 obj2 = default;
		BinaryReader binaryReader2 = default;
		_341060269 obj4 = default;
		while (50 - 49 != 0)
		{
			if (-112 + 113 == 0)
			{
				continue;
			}
			string name = _52341860;
			if (-18 - -18 != 0)
			{
				break;
			}
			Mutex mutex = new Mutex(initiallyOwned: false, name);
			if (-89 + 89 != 0)
			{
				continue;
			}
			Mutex mutex2 = mutex;
			try
			{
				do
				{
					IL_00c0:
					if (-89 + 89 == 0)
					{
						mutex2.WaitOne();
						if (50 - 49 == 0)
						{
							goto IL_00c0;
						}
						if (-18 - -18 == 0)
						{
						}
					}
				}
				while (81 - 80 == 0);
			}
			catch (AbandonedMutexException)
			{
			}
			try
			{
				if (-14 + 15 != 0)
				{
					bool flag = _52341859;
					if (99 + -99 == 0)
					{
						flag2 = flag;
						if (-37 + 37 == 0)
						{
							bool flag3 = flag2;
							if (112 - 111 != 0)
							{
								if (flag3)
								{
									goto IL_02b7;
								}
								if (true)
								{
									if (-122 + 123 != 0)
									{
										if (83 - 82 == 0)
										{
											goto IL_0419;
										}
										byte[] array = _52341861;
										if (75 - 74 == 0)
										{
											goto IL_01aa;
										}
										if (115 + -114 == 0)
										{
											goto IL_0504;
										}
										bool flag4 = array == null;
										if (-1 - -1 == 0)
										{
											if (-4 + 4 != 0)
											{
												goto IL_02b7;
											}
											bool flag5 = !flag4;
											if (true)
											{
												flag2 = flag5;
												if (50 + -50 != 0)
												{
													goto IL_00f1;
												}
												bool flag6 = flag2;
												if (-96 - -96 == 0)
												{
													if (flag6)
													{
														goto IL_064a;
													}
													if (55 + -55 != 0)
													{
														goto IL_0504;
													}
													if (98 - 97 != 0)
													{
														if (-56 + 56 != 0)
														{
															goto IL_0258;
														}
														_52341813();
														if (10 + -9 != 0)
														{
															if (-19 + 19 != 0)
															{
																goto IL_034a;
															}
															if (-95 + 95 == 0)
															{
																_341060269 obj = _52341833();
																if (86 - 86 == 0)
																{
																	if (-21 - -22 != 0)
																	{
																		bool flag7 = obj == _341060269._52341908;
																		if (-51 + 52 == 0)
																		{
																			goto IL_034a;
																		}
																		flag2 = flag7;
																		if (66 - 66 != 0)
																		{
																			goto IL_0188;
																		}
																		bool flag8 = flag2;
																		if (-35 + 36 == 0)
																		{
																			goto IL_05b0;
																		}
																		if (flag8)
																		{
																			goto IL_0617;
																		}
																		if (-113 - -113 != 0)
																		{
																			goto IL_0670;
																		}
																		if (8 + -7 != 0)
																		{
																			if (-94 - -95 == 0)
																			{
																				goto IL_05f6;
																			}
																			Environment.Exit(-1);
																			if (-32 + 32 == 0)
																			{
																				if (-116 + 116 != 0)
																				{
																					goto IL_053d;
																				}
																				if (-63 - -63 != 0)
																				{
																					goto IL_0504;
																				}
																				goto IL_0617;
																			}
																		}
																	}
																}
																goto IL_01aa;
															}
															goto IL_05b0;
														}
													}
												}
												goto IL_0176;
											}
											goto IL_053d;
										}
									}
									goto IL_0188;
								}
								goto IL_05b0;
							}
							goto IL_0236;
						}
						goto IL_05f6;
					}
					goto IL_0176;
				}
				goto IL_0504;
				IL_0176:
				if (-103 + 104 == 0)
				{
					goto IL_0236;
				}
				byte[] array2 = new byte[24];
				if (21 - 20 == 0)
				{
					goto IL_0258;
				}
				array3 = array2;
				if (49 + -48 == 0)
				{
					goto IL_00f1;
				}
				goto IL_034a;
				IL_0385:
				if (-60 + 60 != 0)
				{
					goto IL_0198;
				}
				goto IL_053d;
				IL_0627:
				int num2;
				int num = num2 + 1;
				if (-16 + 16 == 0)
				{
					num3 = num;
					if (true)
					{
						goto IL_01aa;
					}
					goto IL_053d;
				}
				goto IL_052b;
				IL_013c:
				if (15 - 14 == 0)
				{
					goto IL_02b7;
				}
				byte[] array4 = array5;
				byte[] sourceArray;
				int sourceIndex;
				byte[] destinationArray;
				if (-47 - -47 == 0)
				{
					IntPtr intPtr = (nint)array4.LongLength;
					if (33 + -33 == 0)
					{
						int length = (int)(nint)intPtr;
						if (-48 - -49 == 0)
						{
							goto IL_052b;
						}
						Array.Copy(sourceArray, sourceIndex, destinationArray, 0, length);
						if (-127 - -127 == 0)
						{
							goto IL_0385;
						}
						goto IL_05f6;
					}
					goto IL_0236;
				}
				goto IL_0504;
				IL_0504:
				byte[] sourceArray2 = array6;
				if (-89 + 90 != 0)
				{
					byte[] destinationArray2 = array3;
					if (-102 + 102 != 0)
					{
						goto IL_0258;
					}
					byte[] array7 = array3;
					if (-124 + 124 != 0)
					{
						goto IL_053d;
					}
					IntPtr intPtr2 = (nint)array7.LongLength;
					if (88 - 87 != 0)
					{
						int length2 = (int)(nint)intPtr2;
						if (-101 + 102 == 0)
						{
							goto IL_034a;
						}
						Array.Copy(sourceArray2, destinationArray2, length2);
						if (-33 + 33 == 0)
						{
							goto IL_0236;
						}
						goto IL_0419;
					}
					goto IL_0176;
				}
				goto IL_01aa;
				IL_034a:
				if (65 - 65 == 0)
				{
					byte[] array8 = new byte[24];
					if (-89 + 89 != 0)
					{
						goto IL_00f1;
					}
					array5 = array8;
					if (103 + -102 == 0)
					{
						goto IL_0419;
					}
					goto IL_0504;
				}
				goto IL_0246;
				IL_05f6:
				if (126 + -126 == 0)
				{
					if (-31 - -31 == 0)
					{
						if (-71 - -72 == 0)
						{
							goto IL_0670;
						}
						_52341859 = true;
						if (true)
						{
							goto IL_00f1;
						}
						goto IL_0236;
					}
					goto IL_01aa;
				}
				goto IL_0246;
				IL_0258:
				bool flag9 = flag2;
				if (27 + -26 == 0)
				{
					goto IL_0188;
				}
				if (flag9)
				{
					goto IL_0198;
				}
				if (26 + -25 == 0)
				{
					goto IL_034a;
				}
				goto IL_052b;
				IL_0246:
				byte[] array9 = array5;
				if (-89 + 90 == 0)
				{
					goto IL_02b7;
				}
				_341060308._52342071(array9);
				if (111 - 110 == 0)
				{
					goto IL_0419;
				}
				goto IL_05f6;
				IL_0198:
				while (true)
				{
					byte[] array10 = array3;
					if (85 - 85 != 0)
					{
						continue;
					}
					int num4 = num3;
					if (-112 + 113 == 0)
					{
						break;
					}
					ref byte reference = ref array10[num4];
					if (82 + -82 == 0)
					{
						if (9 + -9 != 0)
						{
							goto IL_034a;
						}
						byte b2 = reference;
						if (-65 - -65 != 0)
						{
							goto IL_0385;
						}
						if (81 - 80 == 0)
						{
							goto IL_0176;
						}
						byte[] array11 = _52341861;
						if (12 - 12 != 0)
						{
							goto IL_0258;
						}
						int num5 = num3;
						if (-48 + 48 == 0)
						{
							byte b3 = array11[num5];
							if (-105 - -105 != 0)
							{
								continue;
							}
							int num6 = b2 ^ b3;
							if (126 - 125 == 0)
							{
								goto IL_0504;
							}
							byte b4 = (byte)num6;
							if (-18 - -18 != 0)
							{
								goto IL_034a;
							}
							reference = b4;
							if (102 - 102 == 0)
							{
								num2 = num3;
								if (99 + -99 != 0)
								{
									break;
								}
								if (60 + -59 == 0)
								{
									continue;
								}
								goto IL_0627;
							}
						}
					}
					goto IL_01aa;
				}
				goto IL_0246;
				IL_01aa:
				int num7;
				do
				{
					num7 = num3;
				}
				while (-87 + 88 == 0);
				byte[] array12 = array3;
				if (104 - 104 == 0)
				{
					IntPtr intPtr3 = (nint)array12.LongLength;
					if (6 - 5 == 0)
					{
						goto IL_0176;
					}
					int num8 = (int)(nint)intPtr3;
					if (22 + -21 == 0)
					{
						goto IL_0670;
					}
					bool flag10 = num7 < num8;
					if (-13 + 13 == 0)
					{
						flag2 = flag10;
						if (61 - 61 == 0)
						{
							goto IL_0258;
						}
						goto IL_053d;
					}
					goto IL_0246;
				}
				goto IL_0419;
				IL_0617:
				if (-21 + 22 == 0)
				{
					goto IL_05f6;
				}
				goto IL_064a;
				IL_064a:
				if (87 - 86 == 0)
				{
					goto IL_05b0;
				}
				Stream stream = _52341843("AKS_Strings");
				if (43 + -42 == 0)
				{
					goto IL_00f1;
				}
				stream2 = stream;
				if (107 - 106 == 0)
				{
					goto IL_034a;
				}
				Stream stream3 = stream2;
				if (-78 - -79 == 0)
				{
					goto IL_053d;
				}
				if (81 - 80 == 0)
				{
					goto IL_0198;
				}
				bool flag11 = stream3 == null;
				if (65 + -64 == 0)
				{
					goto IL_0176;
				}
				if (82 - 81 == 0)
				{
					goto IL_0176;
				}
				bool flag12 = !flag11;
				if (-26 - -27 == 0)
				{
					goto IL_0176;
				}
				flag2 = flag12;
				if (105 + -105 != 0)
				{
					goto IL_0670;
				}
				bool flag13 = flag2;
				if (-61 - -62 == 0)
				{
					goto IL_05b0;
				}
				if (flag13)
				{
					goto IL_0419;
				}
				if (-109 - -109 != 0)
				{
					goto IL_05f6;
				}
				if (-51 - -52 == 0)
				{
					goto IL_0188;
				}
				obj2 = _341060269._52341908;
				if (115 + -115 != 0)
				{
					goto IL_034a;
				}
				goto end_IL_00d9;
				IL_0236:
				if (8 + -8 != 0)
				{
					goto IL_053d;
				}
				goto IL_0670;
				IL_0188:
				if (-32 - -33 == 0)
				{
					goto IL_01aa;
				}
				goto IL_0246;
				IL_053d:
				if (-116 - -116 != 0)
				{
					goto IL_05f6;
				}
				num3 = 0;
				if (true)
				{
				}
				goto IL_01aa;
				IL_052b:
				byte[] array13 = array3;
				if (true)
				{
					_341060308._52342069(array13);
					if (-77 - -77 == 0)
					{
						goto IL_0188;
					}
					goto IL_01aa;
				}
				goto IL_0419;
				IL_02b7:
				if (-0 != 0)
				{
					goto IL_034a;
				}
				goto IL_09d2;
				IL_0419:
				Stream input = stream2;
				if (66 - 65 == 0)
				{
					goto IL_034a;
				}
				BinaryReader binaryReader = new BinaryReader(input);
				if (27 + -27 == 0)
				{
					binaryReader2 = binaryReader;
					if (77 - 77 != 0)
					{
						goto IL_0504;
					}
					goto IL_05b0;
				}
				goto IL_0176;
				IL_0670:
				while (true)
				{
					sourceArray = array6;
					if (52 - 52 != 0)
					{
						break;
					}
					byte[] array14 = array3;
					if (-56 - -57 == 0)
					{
						goto IL_0419;
					}
					IntPtr intPtr4 = (nint)array14.LongLength;
					if (-104 + 105 != 0)
					{
						sourceIndex = (int)(nint)intPtr4;
						if (39 - 39 != 0)
						{
							goto IL_053d;
						}
						destinationArray = array5;
						if (-(-1) == 0)
						{
							continue;
						}
						goto IL_013c;
					}
					goto IL_0198;
				}
				goto IL_05f6;
				IL_00f1:
				if (50 - 49 == 0)
				{
					goto IL_0176;
				}
				goto IL_02b7;
				IL_05b0:
				BinaryReader binaryReader3 = binaryReader2;
				if (-70 - -71 == 0)
				{
					goto IL_0176;
				}
				BinaryReader binaryReader4 = binaryReader2;
				if (12 - 12 == 0)
				{
					Stream baseStream = binaryReader4.BaseStream;
					if (-87 + 87 != 0)
					{
						goto IL_0258;
					}
					long length3 = baseStream.Length;
					if (true)
					{
						int count = (int)length3;
						if (true)
						{
							byte[] array15 = binaryReader3.ReadBytes(count);
							if (122 - 122 == 0)
							{
								array6 = array15;
								if (-87 - -87 == 0)
								{
									goto IL_0176;
								}
							}
						}
					}
					goto IL_0670;
				}
				goto IL_0246;
				end_IL_00d9:;
			}
			finally
			{
				if (-89 + 89 == 0)
				{
					mutex2.ReleaseMutex();
					if (50 - 49 == 0)
					{
						goto IL_0975;
					}
				}
				while (-18 - -18 != 0)
				{
				}
				goto IL_0975;
				IL_0975:
				while (81 - 80 == 0)
				{
				}
			}
			goto IL_099f;
			IL_09af:
			_341060269 result = obj2;
			if (-79 - -80 == 0)
			{
				goto IL_099f;
			}
			return result;
			IL_099f:
			while (-70 - -70 != 0)
			{
			}
			goto IL_09af;
			IL_09d2:
			_341060269 obj3 = obj4;
			if (true)
			{
				obj2 = obj3;
				if (-78 - -78 == 0)
				{
				}
				goto IL_099f;
			}
			goto IL_09af;
		}
		goto IL_0063;
		IL_0063:
		while (15 - 14 == 0)
		{
		}
		obj4 = _341060269._52341908;
		if (true)
		{
		}
		goto IL_001b;
	}

	public static string _52341832(string _201225268)
	{
		Encoding encoding2 = default;
		byte[] array = default;
		if (-71 - -71 == 0)
		{
			Encoding encoding = Encoding.Default;
			if (-126 + 126 == 0)
			{
				encoding2 = encoding;
				if (true)
				{
					Encoding encoding3 = encoding2;
					if (-41 + 41 == 0)
					{
						if (85 - 85 != 0)
						{
							goto IL_0025;
						}
						byte[] bytes = encoding3.GetBytes(_201225268);
						if (-104 + 104 == 0)
						{
							array = bytes;
							if (-32 - -33 == 0)
							{
								goto IL_0072;
							}
						}
						goto IL_003a;
					}
				}
				goto IL_0072;
			}
		}
		goto IL_003a;
		IL_003a:
		Encoding srcEncoding = encoding2;
		if (-89 + 89 != 0)
		{
			goto IL_0072;
		}
		Encoding uTF = Encoding.UTF8;
		byte[] array3 = default;
		if (true)
		{
			byte[] bytes2 = array;
			if (39 - 39 == 0)
			{
				byte[] array2 = Encoding.Convert(srcEncoding, uTF, bytes2);
				if (15 - 14 == 0)
				{
					goto IL_0072;
				}
				array3 = array2;
				if (-18 - -18 == 0)
				{
				}
			}
		}
		goto IL_0025;
		IL_0025:
		string text2 = default;
		while (true)
		{
			Encoding uTF2 = Encoding.UTF8;
			if (81 - 80 == 0)
			{
				continue;
			}
			byte[] bytes3 = array3;
			if (-112 + 113 == 0)
			{
				continue;
			}
			string text = uTF2.GetString(bytes3);
			if (true)
			{
				text2 = text;
				if (true)
				{
					break;
				}
			}
		}
		goto IL_0072;
		IL_0072:
		string result = text2;
		if (102 - 102 != 0)
		{
			goto IL_003a;
		}
		return result;
	}

	public _341060269 _52341833()
	{
		if (94 + -93 == 0)
		{
			goto IL_0193;
		}
		_341060267 obj = default;
		bool flag2 = default;
		_341060297 _341060349 = default;
		_341060269 obj2 = default;
		if (-59 + 60 != 0)
		{
			obj = _341060267._52341882;
			if (87 + -87 == 0)
			{
				ASCIIEncoding aSCIIEncoding = new ASCIIEncoding();
				if (71 - 71 != 0)
				{
					goto IL_038a;
				}
				ASCIIEncoding aSCIIEncoding2 = aSCIIEncoding;
				if (-33 + 33 != 0)
				{
					goto IL_0543;
				}
				if (-97 - -98 != 0)
				{
					if (92 - 91 != 0)
					{
						if (92 - 91 != 0)
						{
							byte[] bytes = aSCIIEncoding2.GetBytes("0123456789ABCDEF01234567");
							if (-118 - -118 == 0)
							{
								_52341861 = bytes;
								if (3 + -2 == 0)
								{
									goto IL_0543;
								}
								if (37 - 37 == 0)
								{
									Stream stream = _52341843("Manifest");
									if (-73 + 73 != 0)
									{
										goto IL_022a;
									}
									Stream stream2 = stream;
									if (-39 - -40 == 0)
									{
										goto IL_08ce;
									}
									if (-7 - -8 != 0)
									{
										if (99 + -99 != 0)
										{
											goto IL_04e5;
										}
										bool flag = stream2 == null;
										if (true)
										{
											flag2 = flag;
											if (true)
											{
												bool flag3 = flag2;
												if (115 + -114 != 0)
												{
													if (flag3)
													{
														goto IL_0628;
													}
													if (-4 + 4 == 0 && 99 + -99 == 0)
													{
														if (-14 + 15 != 0)
														{
															BinaryReader binaryReader = new BinaryReader(stream2);
															if (26 + -25 == 0)
															{
																goto IL_0123;
															}
															BinaryReader binaryReader2 = binaryReader;
															if (-122 + 123 == 0)
															{
																goto IL_024e;
															}
															if (-28 - -28 == 0)
															{
																if (72 - 72 != 0)
																{
																	goto IL_08ce;
																}
																bool flag4 = stream2 == null;
																if (-14 + 15 == 0)
																{
																	goto IL_0308;
																}
																if (-95 + 95 == 0)
																{
																	bool flag5 = !flag4;
																	if (-51 + 52 != 0)
																	{
																		flag2 = flag5;
																		if (119 - 118 == 0)
																		{
																			goto IL_0543;
																		}
																		bool flag6 = flag2;
																		if (-21 - -22 == 0)
																		{
																			goto IL_0628;
																		}
																		if (flag6)
																		{
																			if (-106 - -107 != 0)
																			{
																				if (-71 - -71 != 0)
																				{
																					goto IL_024e;
																				}
																				Stream baseStream = binaryReader2.BaseStream;
																				if (10 + -9 != 0)
																				{
																					long length = baseStream.Length;
																					if (-63 - -63 != 0)
																					{
																						goto IL_0400;
																					}
																					int count = (int)length;
																					if (-70 - -71 == 0)
																					{
																						goto IL_0094;
																					}
																					byte[] array = binaryReader2.ReadBytes(count);
																					if (-8 - -8 != 0)
																					{
																						goto IL_038a;
																					}
																					byte[] value = array;
																					if (-16 + 16 != 0)
																					{
																						goto IL_0283;
																					}
																					if (68 + -67 != 0)
																					{
																						if (-9 - -9 != 0)
																						{
																							goto IL_0543;
																						}
																						GCHandle gCHandle = GCHandle.Alloc(value, GCHandleType.Pinned);
																						if (true)
																						{
																							GCHandle gCHandle2 = gCHandle;
																							if (71 - 70 != 0)
																							{
																								if (88 - 87 != 0)
																								{
																									byte[] value2 = _52341861;
																									if (-104 + 105 != 0)
																									{
																										if (32 + -32 != 0)
																										{
																											goto IL_0094;
																										}
																										GCHandle gCHandle3 = GCHandle.Alloc(value2, GCHandleType.Pinned);
																										if (-116 - -116 != 0)
																										{
																											goto IL_08ce;
																										}
																										GCHandle gCHandle4 = gCHandle3;
																										if (86 - 86 == 0)
																										{
																											if (82 + -82 == 0)
																											{
																												Type typeFromHandle = typeof(_341060266);
																												if (-21 - -22 != 0)
																												{
																													Module module = typeFromHandle.Module;
																													if (-65 - -65 == 0)
																													{
																														Assembly assembly = module.Assembly;
																														if (-123 - -124 == 0)
																														{
																															goto IL_038a;
																														}
																														string location = assembly.Location;
																														if (-40 - -41 == 0)
																														{
																															goto IL_08ce;
																														}
																														string s = location;
																														if (103 + -102 != 0)
																														{
																															if (-127 - -127 != 0)
																															{
																																goto IL_005c;
																															}
																															_341060349 = default;
																															if (126 + -126 == 0)
																															{
																																if (22 + -21 == 0)
																																{
																																	goto IL_038a;
																																}
																																if (60 + -59 == 0)
																																{
																																	goto IL_0193;
																																}
																																IntPtr intPtr = gCHandle2.AddrOfPinnedObject();
																																if (-33 + 33 != 0)
																																{
																																	goto IL_005c;
																																}
																																_341060349._52342020 = intPtr;
																																if (66 - 66 == 0)
																																{
																																	if (8 + -8 == 0)
																																	{
																																		if (-56 - -57 == 0)
																																		{
																																			goto IL_0193;
																																		}
																																		Stream baseStream2 = binaryReader2.BaseStream;
																																		if (-4 + 4 != 0)
																																		{
																																			goto IL_0400;
																																		}
																																		long length2 = baseStream2.Length;
																																		if (-(-1) != 0)
																																		{
																																			int num = (int)length2;
																																			if (true)
																																			{
																																				_341060349._52342021 = num;
																																				if (-36 - -36 == 0)
																																				{
																																					if (-48 - -49 != 0)
																																					{
																																						if (-32 + 33 == 0)
																																						{
																																							goto IL_0628;
																																						}
																																						IntPtr intPtr2 = Marshal.StringToHGlobalUni(s);
																																						if (-113 - -113 == 0)
																																						{
																																							_341060349._52342022 = intPtr2;
																																							if (-22 - -23 != 0)
																																							{
																																								if (77 + -76 == 0)
																																								{
																																									goto IL_0628;
																																								}
																																								if (72 + -71 != 0)
																																								{
																																									IntPtr intPtr3 = gCHandle4.AddrOfPinnedObject();
																																									if (-120 - -121 == 0)
																																									{
																																										goto IL_0508;
																																									}
																																									_341060349._52342023 = intPtr3;
																																									if (-31 - -31 != 0)
																																									{
																																										goto IL_0193;
																																									}
																																									if (-37 + 37 != 0)
																																									{
																																										goto IL_04e5;
																																									}
																																									int num2 = _52341869;
																																									if (75 - 74 != 0)
																																									{
																																										if (true)
																																										{
																																											bool flag7 = num2 == 0;
																																											if (126 - 125 == 0)
																																											{
																																												goto IL_0543;
																																											}
																																											if (95 - 95 != 0)
																																											{
																																												goto IL_022a;
																																											}
																																											bool flag8 = !flag7;
																																											if (-105 - -105 != 0)
																																											{
																																												goto IL_0123;
																																											}
																																											flag2 = flag8;
																																											if (-77 - -77 == 0)
																																											{
																																												goto IL_0082;
																																											}
																																										}
																																										goto IL_08ce;
																																									}
																																								}
																																								goto IL_0082;
																																							}
																																						}
																																					}
																																				}
																																				goto IL_0355;
																																			}
																																			goto IL_0508;
																																		}
																																	}
																																	goto IL_04e5;
																																}
																															}
																															goto IL_0123;
																														}
																														goto IL_0082;
																													}
																													goto IL_0094;
																												}
																												goto IL_0193;
																											}
																										}
																									}
																									goto IL_0400;
																								}
																							}
																						}
																					}
																				}
																			}
																			goto IL_0193;
																		}
																		if (118 + -118 == 0)
																		{
																			if (-56 + 56 == 0)
																			{
																				obj2 = _341060269._52341914;
																				if (52 - 52 == 0)
																				{
																					goto IL_0193;
																				}
																			}
																			goto IL_0308;
																		}
																	}
																	goto IL_0123;
																}
															}
															goto IL_0355;
														}
													}
												}
												goto IL_0082;
											}
											goto IL_024e;
										}
										goto IL_0543;
									}
								}
								goto IL_015d;
							}
							goto IL_0400;
						}
						goto IL_0082;
					}
				}
			}
			goto IL_0355;
		}
		goto IL_0094;
		IL_0508:
		int num4 = default;
		int num3 = num4;
		if (true)
		{
			if (6 - 5 != 0)
			{
				int num5 = num3 + 1;
				if (49 + -48 == 0)
				{
					goto IL_08ce;
				}
				num4 = num5;
				if (65 - 65 != 0)
				{
					goto IL_024e;
				}
			}
			goto IL_0123;
		}
		goto IL_0283;
		IL_0193:
		_341060269 result = obj2;
		if (-101 + 102 == 0)
		{
			goto IL_04e5;
		}
		return result;
		IL_024e:
		_341060267 obj3;
		while (115 + -115 == 0)
		{
			if (46 - 46 != 0)
			{
				goto IL_0400;
			}
			if (-16 + 16 == 0)
			{
				IntPtr intPtr4 = _52341862;
				if (-87 + 87 != 0)
				{
					goto IL_0123;
				}
				obj3 = _52341801(_341060270._52341935, ref _341060349, intPtr4);
				if (-7 + 7 != 0)
				{
					continue;
				}
				goto IL_081e;
			}
		}
		goto IL_0094;
		IL_04e5:
		if (-94 - -95 != 0)
		{
			if (-32 + 32 == 0)
			{
				if (6 - 5 != 0)
				{
					IntPtr intPtr5 = _52341862;
					if (81 - 80 != 0)
					{
						_341060267 obj4 = _52341771(_341060270._52341935, ref _341060349, intPtr5);
						if (55 + -55 == 0)
						{
							obj = obj4;
							if (15 - 14 == 0)
							{
								goto IL_0094;
							}
							goto IL_0355;
						}
						goto IL_0308;
					}
				}
				goto IL_0193;
			}
		}
		goto IL_005c;
		IL_0094:
		if (53 + -53 != 0)
		{
			goto IL_0193;
		}
		goto IL_0400;
		IL_038a:
		bool flag9 = flag2;
		if (-109 - -109 == 0)
		{
			if (!flag9)
			{
				if (66 - 65 == 0)
				{
					goto IL_0082;
				}
				goto IL_0094;
			}
			goto IL_022a;
		}
		goto IL_0355;
		IL_0628:
		if (5 - 5 == 0)
		{
			obj2 = _341060269._52341908;
			if (true)
			{
				goto IL_0193;
			}
		}
		goto IL_0283;
		IL_022a:
		if (-87 - -87 != 0)
		{
			goto IL_024e;
		}
		obj2 = _341060269._52341908;
		if (-26 - -27 == 0)
		{
			goto IL_04e5;
		}
		goto IL_0193;
		IL_0123:
		if (-102 + 102 == 0)
		{
			flag2 = true;
			if (100 + -99 != 0)
			{
				goto IL_08ce;
			}
			goto IL_0628;
		}
		goto IL_0082;
		IL_005c:
		int num6 = num4;
		if (52 - 51 == 0)
		{
			goto IL_0543;
		}
		if (-1 - -1 == 0)
		{
			int num7 = num6 + 1;
			if (-47 - -47 == 0)
			{
				num4 = num7;
				if (true)
				{
					goto IL_0283;
				}
			}
			goto IL_0355;
		}
		goto IL_0508;
		IL_0400:
		if (105 + -105 != 0)
		{
			goto IL_015d;
		}
		num4 = 0;
		if (-104 - -104 == 0)
		{
			goto IL_0123;
		}
		goto IL_0543;
		IL_081e:
		obj = obj3;
		if (true)
		{
			goto IL_0355;
		}
		goto IL_0543;
		IL_0543:
		while (-21 + 22 == 0)
		{
		}
		if (43 + -43 != 0)
		{
			goto IL_0193;
		}
		if (true)
		{
			IntPtr intPtr6 = _52341862;
			if (true)
			{
				_341060267 obj5 = _52341786(_341060270._52341935, ref _341060349, intPtr6);
				if (43 + -42 == 0)
				{
					goto IL_0308;
				}
				obj = obj5;
				if (-0 != 0)
				{
					goto IL_0082;
				}
			}
		}
		goto IL_0355;
		IL_0082:
		while (true)
		{
			bool flag10 = flag2;
			if (-1 - -1 != 0)
			{
				break;
			}
			if (flag10)
			{
				goto IL_0308;
			}
			if (2 + -2 != 0)
			{
				continue;
			}
			goto IL_04e5;
		}
		goto IL_0508;
		IL_08ce:
		if (true)
		{
			goto IL_005c;
		}
		goto IL_0543;
		IL_0308:
		if (90 + -90 == 0)
		{
			int num8 = _52341869;
			if (-18 - -18 != 0)
			{
				goto IL_0193;
			}
			if (96 - 95 == 0)
			{
				goto IL_0543;
			}
			bool flag11 = num8 == 1;
			if (27 + -26 != 0)
			{
				if (104 - 104 == 0)
				{
					bool flag12 = !flag11;
					if (-71 - -72 == 0)
					{
						goto IL_024e;
					}
					flag2 = flag12;
					if (true)
					{
						goto IL_015d;
					}
					goto IL_0543;
				}
			}
		}
		goto IL_0355;
		IL_0355:
		_341060267 obj6 = obj;
		if (-61 - -62 != 0)
		{
			if (-78 + 78 == 0)
			{
				bool flag13 = obj6 == _341060267._52341880;
				if (50 - 49 == 0)
				{
					goto IL_0094;
				}
				flag2 = flag13;
				if (122 - 122 == 0)
				{
					goto IL_038a;
				}
				goto IL_04e5;
			}
			goto IL_024e;
		}
		goto IL_0193;
		IL_015d:
		bool flag14 = flag2;
		if (true)
		{
			if (flag14)
			{
				goto IL_024e;
			}
			if (-66 - -66 != 0)
			{
				goto IL_0082;
			}
			goto IL_0543;
		}
		goto IL_08ce;
		IL_0283:
		if (8 - 7 == 0)
		{
			goto IL_04e5;
		}
		goto IL_0508;
	}

	private _341060269 _52341834()
	{
		bool flag2 = default;
		_341060269 obj10 = default;
		try
		{
			if (-58 - -58 != 0)
			{
				goto IL_1053;
			}
			_341060269 obj = _52341833();
			if (-10 + 10 != 0)
			{
				goto IL_01f1;
			}
			if (22 - 22 != 0)
			{
				goto IL_033f;
			}
			bool flag = obj == _341060269._52341908;
			if (90 + -89 == 0)
			{
				goto IL_0227;
			}
			flag2 = flag;
			if (-8 + 8 != 0)
			{
				goto IL_02f7;
			}
			bool flag3 = flag2;
			if (3 + -2 == 0)
			{
				goto IL_040c;
			}
			if (!flag3)
			{
				if (-43 + 44 == 0)
				{
					goto IL_0227;
				}
				if (-38 - -39 == 0)
				{
					goto IL_00e8;
				}
				if (44 - 44 != 0)
				{
					goto IL_0647;
				}
				Environment.Exit(-1);
				if (100 + -100 != 0)
				{
					goto IL_0aa8;
				}
				if (-116 - -116 != 0)
				{
					goto IL_01f1;
				}
				if (61 - 61 != 0)
				{
					goto IL_05f8;
				}
			}
			if (28 - 27 == 0)
			{
				goto IL_1053;
			}
			_341060267 obj2 = _341060267._52341882;
			if (2 - 1 == 0)
			{
				goto IL_01f1;
			}
			if (-24 + 24 != 0)
			{
				goto IL_0a87;
			}
			_341060301 _341060349 = default;
			_341060296 _341060350 = default;
			BinaryReader binaryReader2 = default;
			if (-19 + 19 == 0)
			{
				if (105 + -104 == 0)
				{
					goto IL_0842;
				}
				IntPtr zero = IntPtr.Zero;
				if (51 - 50 == 0)
				{
					goto IL_0e67;
				}
				_341060349._52342035 = zero;
				if (-103 - -103 != 0)
				{
					goto IL_1053;
				}
				if (113 - 113 != 0)
				{
					goto IL_00b3;
				}
				int num = _52341869;
				if (47 + -46 == 0)
				{
					goto IL_00c4;
				}
				if (-71 - -71 != 0)
				{
					goto IL_0a87;
				}
				bool flag4 = num == 0;
				if (true)
				{
					if (93 + -92 == 0)
					{
						goto IL_040c;
					}
					bool flag5 = !flag4;
					if (65 - 64 == 0)
					{
						goto IL_00e8;
					}
					flag2 = flag5;
					if (99 - 99 != 0)
					{
						goto IL_0bea;
					}
					bool flag6 = flag2;
					if (115 - 115 != 0)
					{
						goto IL_0d60;
					}
					if (flag6)
					{
						if (14 + -14 != 0)
						{
							goto IL_0227;
						}
						int num2 = _52341869;
						if (119 + -118 == 0)
						{
							goto IL_0bea;
						}
						if (-71 + 71 != 0)
						{
							goto IL_03e6;
						}
						bool flag7 = num2 == 1;
						if (-8 + 9 == 0)
						{
							goto IL_02f7;
						}
						if (-124 - -124 != 0)
						{
							goto IL_05f8;
						}
						bool flag8 = !flag7;
						if (-33 + 34 == 0)
						{
							goto IL_1053;
						}
						flag2 = flag8;
						if (119 + -119 != 0)
						{
							goto IL_0066;
						}
						bool flag9 = flag2;
						if (-40 - -41 == 0)
						{
							goto IL_0215;
						}
						if (!flag9)
						{
							if (-111 - -111 != 0)
							{
								goto IL_0227;
							}
							if (-68 + 69 == 0)
							{
								goto IL_0842;
							}
							if (-51 + 52 == 0)
							{
								goto IL_0bfb;
							}
							IntPtr zero2 = IntPtr.Zero;
							if (101 - 101 != 0)
							{
								goto IL_0018;
							}
							_341060267 obj3 = _52341783(_341060270._52341938, ref _341060349, zero2);
							if (51 + -50 == 0)
							{
								goto IL_0a87;
							}
							obj2 = obj3;
							if (-53 + 54 == 0)
							{
								goto IL_0e67;
							}
						}
						else
						{
							if (54 - 54 != 0)
							{
								goto IL_0657;
							}
							if (110 + -109 == 0)
							{
								goto IL_08f2;
							}
							IntPtr zero3 = IntPtr.Zero;
							if (37 - 37 != 0)
							{
								goto IL_0a87;
							}
							_341060267 obj4 = _52341798(_341060270._52341938, ref _341060349, zero3);
							if (82 - 82 != 0)
							{
								goto IL_00c4;
							}
							obj2 = obj4;
							if (-84 + 84 != 0)
							{
								goto IL_02f7;
							}
						}
					}
					else
					{
						if (74 - 73 == 0)
						{
							goto IL_0842;
						}
						if (79 - 78 == 0)
						{
							goto IL_0aa8;
						}
						if (89 - 88 == 0)
						{
							goto IL_0d60;
						}
						IntPtr zero4 = IntPtr.Zero;
						if (79 - 78 == 0)
						{
							goto IL_0159;
						}
						_341060267 obj5 = _52341768(_341060270._52341938, ref _341060349, zero4);
						if (32 + -32 != 0)
						{
							goto IL_00b3;
						}
						obj2 = obj5;
						if (-75 - -75 != 0)
						{
							goto IL_08f2;
						}
					}
					_341060267 obj6 = obj2;
					if (18 - 18 != 0)
					{
						goto IL_016b;
					}
					if (106 - 106 != 0)
					{
						goto IL_0842;
					}
					bool flag10 = obj6 == _341060267._52341880;
					if (-87 - -88 == 0)
					{
						goto IL_0842;
					}
					flag2 = flag10;
					if (15 - 15 != 0)
					{
						goto IL_0227;
					}
					bool flag11 = flag2;
					if (112 - 112 != 0)
					{
						goto IL_040c;
					}
					if (flag11)
					{
						if (-96 - -97 == 0)
						{
							goto IL_0018;
						}
						if (38 - 38 != 0)
						{
							goto IL_1053;
						}
						IntPtr intPtr = _341060349._52342035;
						if (-102 + 102 != 0)
						{
							goto IL_08f2;
						}
						_52341862 = intPtr;
						if (-124 - -125 == 0)
						{
							goto IL_0215;
						}
						if (64 + -64 != 0)
						{
							goto IL_00e8;
						}
						if (-104 - -104 == 0)
						{
							if (-107 + 107 != 0)
							{
								goto IL_0d60;
							}
							_341060295 obj7 = _52341836;
							if (31 - 31 != 0)
							{
								goto IL_03e6;
							}
							_52341864 = obj7;
							if (-31 - -32 == 0)
							{
								goto IL_0d60;
							}
							if (127 - 127 != 0)
							{
								goto IL_0842;
							}
							_341060295 obj8 = _52341864;
							if (57 - 56 == 0)
							{
								goto IL_0066;
							}
							if (88 + -88 != 0)
							{
								goto IL_0148;
							}
							bool flag12 = obj8 == null;
							if (15 - 15 != 0)
							{
								goto IL_00e8;
							}
							if (35 + -35 != 0)
							{
								goto IL_0148;
							}
							bool flag13 = !flag12;
							if (-112 + 112 != 0)
							{
								goto IL_0215;
							}
							flag2 = flag13;
							if (-117 - -117 != 0)
							{
								goto IL_01f1;
							}
							bool flag14 = flag2;
							if (120 - 120 != 0)
							{
								goto IL_0215;
							}
							if (flag14)
							{
								if (true)
								{
									_341060350 = default;
									if (-31 - -31 != 0)
									{
										goto IL_0159;
									}
									if (-83 + 84 == 0)
									{
										goto IL_0227;
									}
									if (true)
									{
										_341060295 obj9 = _52341864;
										if (-67 + 68 == 0)
										{
											goto IL_01f1;
										}
										_341060350._52342017 = obj9;
										if (-62 + 63 == 0)
										{
											goto IL_1053;
										}
										if (-7 - -7 == 0)
										{
											Stream stream = _52341843("Product");
											if (22 + -21 == 0)
											{
												goto IL_0d60;
											}
											Stream stream2 = stream;
											if (-96 - -96 == 0)
											{
												if (-100 + 100 != 0)
												{
													goto IL_042f;
												}
												if (-2 - -2 != 0)
												{
													goto IL_0227;
												}
												bool flag15 = stream2 == null;
												if (-60 - -61 == 0)
												{
													goto IL_016b;
												}
												flag2 = flag15;
												if (-60 - -61 == 0)
												{
													goto IL_016b;
												}
												bool flag16 = flag2;
												if (-8 - -9 == 0)
												{
													goto IL_0018;
												}
												if (flag16)
												{
													goto IL_0e67;
												}
												if (-76 + 77 == 0)
												{
													goto IL_01f1;
												}
												if (true)
												{
													if (35 - 34 == 0)
													{
														goto IL_02f7;
													}
													BinaryReader binaryReader = new BinaryReader(stream2);
													if (72 - 72 == 0)
													{
														binaryReader2 = binaryReader;
														if (110 + -110 != 0)
														{
															goto IL_0b8e;
														}
														BinaryReader binaryReader3 = binaryReader2;
														if (-55 - -56 == 0)
														{
															goto IL_1053;
														}
														if (-44 - -44 != 0)
														{
															goto IL_09cd;
														}
														bool flag17 = binaryReader3 == null;
														if (-128 + -127 == 0)
														{
															goto IL_0647;
														}
														if (11 - 10 == 0)
														{
															goto IL_0215;
														}
														bool flag18 = !flag17;
														if (-42 + 43 == 0)
														{
															goto IL_01f1;
														}
														flag2 = flag18;
														if (-6 - -6 != 0)
														{
															goto IL_08f2;
														}
														bool flag19 = flag2;
														if (95 + -95 != 0 || flag19)
														{
															goto IL_042f;
														}
														if (-104 - -104 == 0)
														{
															if (15 - 14 == 0)
															{
																goto IL_1053;
															}
															obj10 = _341060269._52341914;
															if (45 + -45 != 0)
															{
																goto IL_01f1;
															}
														}
													}
												}
											}
										}
									}
								}
							}
							else
							{
								if (89 - 89 != 0)
								{
									goto IL_0d60;
								}
								if (27 - 27 != 0)
								{
									goto IL_05f8;
								}
								if (-106 - -107 == 0)
								{
									goto IL_0842;
								}
								obj10 = _341060269._52341914;
								if (69 - 68 == 0)
								{
									goto IL_0657;
								}
							}
						}
					}
					else if (78 + -78 == 0 && true)
					{
						if (-119 + 120 == 0)
						{
							goto IL_00b3;
						}
						obj10 = _341060269._52341912;
						if (-2 + 2 != 0)
						{
							goto IL_0bfb;
						}
					}
				}
			}
			goto end_IL_0001;
			IL_0949:
			byte[] array = default;
			MemoryStream memoryStream;
			while (true)
			{
				byte[] buffer = array;
				if (-55 + 55 == 0)
				{
					memoryStream = new MemoryStream(buffer);
					if (27 + -26 == 0)
					{
						continue;
					}
					goto IL_0007;
				}
				break;
			}
			goto IL_00b3;
			IL_02f7:
			BinaryReader binaryReader4 = binaryReader2;
			if (-120 - -121 == 0)
			{
				goto IL_00c4;
			}
			Stream baseStream = binaryReader4.BaseStream;
			if (99 - 98 != 0)
			{
				long length = baseStream.Length;
				if (39 - 39 != 0)
				{
					goto IL_00b3;
				}
				nint num3 = checked((nint)length);
				if (92 - 92 == 0)
				{
					byte[] array2 = new byte[num3];
					if (118 + -118 != 0)
					{
						goto IL_0bea;
					}
					array = array2;
					if (true)
					{
						goto IL_0066;
					}
					goto IL_0227;
				}
				goto IL_0309;
			}
			goto IL_0215;
			IL_00b3:
			if (-32 - -33 == 0)
			{
				goto IL_0e0a;
			}
			int num4 = _52341869;
			if (16 - 16 != 0)
			{
				goto IL_0215;
			}
			if (12 + -12 == 0)
			{
				bool flag20 = num4 == 0;
				if (true)
				{
					if (93 - 93 == 0)
					{
						bool flag21 = !flag20;
						if (92 + -91 == 0)
						{
							goto IL_02f7;
						}
						flag2 = flag21;
						if (-12 + 12 != 0)
						{
							goto IL_040c;
						}
						goto IL_09cd;
					}
					goto IL_0842;
				}
				goto IL_1053;
			}
			goto IL_0a87;
			IL_00c4:
			BinaryReader binaryReader5;
			do
			{
				binaryReader5 = binaryReader2;
			}
			while (85 - 85 != 0);
			if (-71 - -71 == 0)
			{
				bool flag22 = binaryReader5 == null;
				if (-70 - -71 == 0)
				{
					goto IL_042f;
				}
				if (-89 + 89 != 0)
				{
					goto IL_05f8;
				}
				bool flag23 = !flag22;
				if (90 + -90 != 0)
				{
					goto IL_0bea;
				}
				flag2 = flag23;
				if (76 + -76 != 0)
				{
					goto IL_0a87;
				}
			}
			goto IL_0054;
			IL_05f8:
			byte[] array4 = default;
			if (26 - 25 != 0)
			{
				byte[] array3 = new byte[24];
				if (92 + -91 != 0)
				{
					array4 = array3;
					if (-101 + 102 == 0)
					{
						goto IL_0066;
					}
					goto IL_01f1;
				}
				goto IL_00e8;
			}
			goto IL_00d6;
			IL_0007:
			Stream stream3 = memoryStream;
			if (-18 - -18 == 0)
			{
				goto IL_00d6;
			}
			goto IL_08f2;
			IL_0e0a:
			if (-8 - -9 == 0)
			{
				goto IL_0bea;
			}
			int num5 = _52341869;
			if (39 - 39 != 0)
			{
				goto IL_0054;
			}
			if (73 - 73 != 0)
			{
				goto IL_0949;
			}
			bool flag24 = num5 == 1;
			if (-111 + 111 == 0)
			{
				if (122 - 122 != 0)
				{
					goto IL_0949;
				}
				bool flag25 = !flag24;
				if (8 - 7 == 0)
				{
					goto IL_0054;
				}
				flag2 = flag25;
				if (true)
				{
					goto IL_0018;
				}
				goto IL_016b;
			}
			goto end_IL_0001;
			IL_00e8:
			BinaryReader binaryReader6 = binaryReader2;
			if (-48 + 48 != 0)
			{
				goto IL_0159;
			}
			BinaryReader binaryReader7 = binaryReader2;
			if (96 - 95 != 0)
			{
				Stream baseStream2 = binaryReader7.BaseStream;
				if (99 + -99 != 0)
				{
					goto IL_0f46;
				}
				long length2 = baseStream2.Length;
				if (6 - 5 == 0)
				{
					goto IL_042f;
				}
				int count = (int)length2;
				if (-8 - -8 == 0)
				{
					byte[] array5 = binaryReader6.ReadBytes(count);
					if (81 - 80 == 0)
					{
						goto IL_0054;
					}
					array = array5;
					if (66 + -65 == 0)
					{
						goto IL_0a87;
					}
					goto IL_1053;
				}
				goto IL_0842;
			}
			goto IL_02f7;
			IL_016b:
			byte[] value = array;
			if (-89 + 90 == 0)
			{
				goto IL_0842;
			}
			GCHandle gCHandle2 = default;
			if (-7 + 8 != 0)
			{
				GCHandle gCHandle = GCHandle.Alloc(value, GCHandleType.Pinned);
				if (71 - 70 == 0)
				{
					goto IL_0657;
				}
				gCHandle2 = gCHandle;
				if (108 + -108 != 0)
				{
					goto IL_0b8e;
				}
				goto IL_0d60;
			}
			goto IL_0647;
			IL_0309:
			if (-123 - -124 == 0)
			{
				goto IL_0e67;
			}
			obj10 = _341060269._52341912;
			if (-102 + 102 != 0)
			{
				goto IL_0842;
			}
			goto end_IL_0001;
			IL_0227:
			TripleDESCryptoServiceProvider tripleDESCryptoServiceProvider2 = default;
			TripleDESCryptoServiceProvider tripleDESCryptoServiceProvider = tripleDESCryptoServiceProvider2;
			if (-(-1) == 0)
			{
				goto IL_03e6;
			}
			ICryptoTransform cryptoTransform2 = default;
			if (35 + -35 == 0)
			{
				byte[] rgbKey = _52341861;
				if (-93 + 94 != 0)
				{
					byte[] rgbIV = array4;
					if (-36 - -36 != 0)
					{
						goto IL_1053;
					}
					ICryptoTransform cryptoTransform = tripleDESCryptoServiceProvider.CreateDecryptor(rgbKey, rgbIV);
					if (-40 + 40 == 0)
					{
						cryptoTransform2 = cryptoTransform;
						if (-67 + 68 == 0)
						{
							goto IL_0159;
						}
						goto IL_0842;
					}
					goto IL_016b;
				}
				goto IL_0657;
			}
			goto IL_01f1;
			IL_033f:
			if (21 + -21 != 0)
			{
				goto IL_0657;
			}
			if (110 + -110 == 0)
			{
				if (-87 - -87 != 0)
				{
					goto IL_0148;
				}
				IntPtr intPtr2 = _52341862;
				if (-60 - -60 == 0)
				{
					_341060267 obj11 = _52341799(_341060270._52341923, ref _341060350, intPtr2);
					if (-89 + 89 != 0)
					{
						goto IL_01f1;
					}
					obj2 = obj11;
					if (58 - 57 != 0)
					{
						goto IL_0bea;
					}
				}
				goto IL_00c4;
			}
			goto IL_0227;
			IL_0b8e:
			if (true)
			{
				goto IL_0159;
			}
			goto IL_0842;
			IL_0e67:
			while (78 + -77 == 0)
			{
			}
			obj10 = _341060269._52341914;
			if (40 + -39 == 0)
			{
				goto IL_0842;
			}
			goto end_IL_0001;
			IL_0054:
			bool flag26 = flag2;
			if (-112 + 113 == 0)
			{
				goto IL_02f7;
			}
			if (flag26 || 5 - 4 == 0)
			{
				goto IL_00e8;
			}
			goto IL_08f2;
			IL_00d6:
			Stream input = stream3;
			if (-87 + 88 == 0)
			{
				goto IL_08f2;
			}
			BinaryReader binaryReader8 = new BinaryReader(input);
			BinaryReader binaryReader9 = default;
			if (70 + -70 == 0)
			{
				binaryReader9 = binaryReader8;
				if (-71 + 72 == 0)
				{
					goto IL_0842;
				}
				goto IL_0a87;
			}
			goto IL_0159;
			IL_040c:
			if (118 - 118 != 0)
			{
				goto IL_0842;
			}
			goto IL_1485;
			IL_0647:
			if (5 - 5 != 0)
			{
				goto IL_0215;
			}
			goto IL_0227;
			IL_0159:
			TripleDESCryptoServiceProvider tripleDESCryptoServiceProvider3 = tripleDESCryptoServiceProvider2;
			if (8 + -8 != 0)
			{
				goto IL_08f2;
			}
			if (-56 - -57 == 0)
			{
				goto IL_1053;
			}
			tripleDESCryptoServiceProvider3.Mode = CipherMode.CBC;
			if (-102 + 102 == 0)
			{
				goto IL_0647;
			}
			goto IL_0bea;
			IL_0148:
			if (-87 + 87 != 0)
			{
				goto IL_01f1;
			}
			if (123 - 122 != 0)
			{
				if (111 - 111 == 0)
				{
					IntPtr intPtr3 = _52341862;
					if (12 + -12 != 0)
					{
						goto IL_00c4;
					}
					_341060267 obj12 = _52341769(_341060270._52341923, ref _341060350, intPtr3);
					if (-97 + 97 == 0)
					{
						obj2 = obj12;
						if (-41 - -41 != 0)
						{
							goto IL_02f7;
						}
					}
					goto IL_0bea;
				}
				goto IL_00d6;
			}
			goto IL_0842;
			IL_0d60:
			if (94 + -93 != 0)
			{
				if (115 + -115 == 0)
				{
					IntPtr intPtr4 = gCHandle2.AddrOfPinnedObject();
					if (46 - 46 == 0)
					{
						_341060350._52342018 = intPtr4;
						if (-0 == 0)
						{
							goto IL_0657;
						}
						goto IL_0e67;
					}
					goto IL_0054;
				}
				goto IL_05f8;
			}
			goto IL_040c;
			IL_08f2:
			if (38 - 37 == 0)
			{
				goto IL_040c;
			}
			obj10 = _341060269._52341914;
			if (32 + -32 != 0)
			{
				goto IL_0e67;
			}
			goto end_IL_0001;
			IL_0bfb:
			if (true)
			{
				goto IL_0309;
			}
			goto IL_042f;
			IL_0842:
			BinaryReader binaryReader10 = binaryReader2;
			if (-18 + 19 == 0)
			{
				goto IL_0a87;
			}
			Stream baseStream3 = binaryReader10.BaseStream;
			if (-128 - 127 == 0)
			{
				goto IL_0309;
			}
			ICryptoTransform transform = cryptoTransform2;
			if (-48 - -49 == 0)
			{
				goto IL_0066;
			}
			CryptoStream cryptoStream2 = default;
			if (true)
			{
				CryptoStream cryptoStream = new CryptoStream(baseStream3, transform, CryptoStreamMode.Read);
				if (62 - 61 == 0)
				{
					goto IL_0a87;
				}
				cryptoStream2 = cryptoStream;
				if (79 + -78 == 0)
				{
					goto IL_00c4;
				}
				goto IL_02f7;
			}
			goto end_IL_0001;
			IL_01f1:
			TripleDESCryptoServiceProvider tripleDESCryptoServiceProvider4 = tripleDESCryptoServiceProvider2;
			if (-33 + 33 != 0)
			{
				goto IL_0647;
			}
			if (-119 - -120 == 0)
			{
				goto IL_0a87;
			}
			tripleDESCryptoServiceProvider4.Padding = PaddingMode.PKCS7;
			if (-94 + 94 != 0)
			{
				goto IL_040c;
			}
			goto IL_0b8e;
			IL_0f46:
			bool flag27 = flag2;
			if (118 - 118 == 0)
			{
				if (flag27)
				{
					goto IL_03e6;
				}
				if (24 + -23 == 0)
				{
					goto IL_0aa8;
				}
				goto IL_0bfb;
			}
			goto IL_0842;
			IL_0a87:
			while (-3 - -4 == 0)
			{
			}
			BinaryReader binaryReader11 = binaryReader9;
			if (18 + -18 != 0)
			{
				goto IL_0215;
			}
			_341060304 obj13 = new _341060304(binaryReader11);
			if (-75 - -75 == 0)
			{
				_52341868 = obj13;
				if (-(-1) != 0)
				{
					goto IL_016b;
				}
				goto IL_0d60;
			}
			goto IL_02f7;
			IL_0aa8:
			if (127 + -127 != 0)
			{
				goto IL_0a87;
			}
			if (12 + -11 == 0)
			{
				goto IL_08f2;
			}
			if (127 + -126 == 0)
			{
				goto IL_00d6;
			}
			IntPtr intPtr5 = _52341862;
			if (true)
			{
				_341060267 obj14 = _52341784(_341060270._52341923, ref _341060350, intPtr5);
				if (21 - 20 == 0)
				{
					goto IL_00e8;
				}
				obj2 = obj14;
				if (65 - 65 != 0)
				{
					goto IL_033f;
				}
				goto IL_0bea;
			}
			goto end_IL_0001;
			IL_0215:
			byte[] buffer2 = array;
			if (126 - 125 == 0)
			{
				goto IL_00e8;
			}
			MemoryStream input2 = new MemoryStream(buffer2);
			if (34 + -34 != 0)
			{
				goto IL_01f1;
			}
			BinaryReader binaryReader12 = new BinaryReader(input2);
			if (-69 + 69 == 0)
			{
				BinaryReader binaryReader13 = _341060307._52342067(binaryReader12);
				if (29 - 29 == 0)
				{
					binaryReader2 = binaryReader13;
					if (-105 - -105 == 0)
					{
						goto IL_00c4;
					}
					goto IL_040c;
				}
				goto IL_0a87;
			}
			goto IL_0159;
			IL_0bea:
			_341060267 obj15 = obj2;
			if (83 + -83 == 0)
			{
				if (-70 - -71 == 0)
				{
					goto IL_00d6;
				}
				bool flag28 = obj15 == _341060267._52341880;
				if (20 + -19 == 0)
				{
					goto IL_0215;
				}
				flag2 = flag28;
				if (25 + -25 != 0)
				{
					goto IL_02f7;
				}
				goto IL_0f46;
			}
			goto IL_040c;
			IL_09cd:
			bool flag29 = flag2;
			if (87 + -86 != 0)
			{
				if (flag29)
				{
					goto IL_0e0a;
				}
				if (63 - 62 == 0)
				{
					goto IL_0159;
				}
			}
			goto IL_0148;
			IL_0018:
			bool flag30 = flag2;
			if (50 - 49 == 0)
			{
				goto IL_09cd;
			}
			if (flag30)
			{
				goto IL_033f;
			}
			if (-103 + 104 == 0)
			{
				goto IL_0309;
			}
			goto IL_0aa8;
			IL_1053:
			BinaryReader binaryReader14 = binaryReader2;
			if (72 + -72 == 0)
			{
				Stream baseStream4 = binaryReader14.BaseStream;
				if (90 + -89 != 0)
				{
					if (-71 - -72 != 0)
					{
						long offset = 0L;
						if (102 - 102 != 0)
						{
							goto IL_0bfb;
						}
						if (55 + -54 == 0)
						{
							goto IL_0159;
						}
						baseStream4.Seek(offset, SeekOrigin.Begin);
						if (-72 + 72 == 0)
						{
							if (-47 - -47 != 0)
							{
								goto IL_0054;
							}
							goto IL_0949;
						}
						goto IL_05f8;
					}
					goto IL_0842;
				}
				goto IL_0066;
			}
			goto IL_03e6;
			IL_042f:
			TripleDESCryptoServiceProvider tripleDESCryptoServiceProvider5 = new TripleDESCryptoServiceProvider();
			if (84 + -83 == 0)
			{
				goto IL_0aa8;
			}
			tripleDESCryptoServiceProvider2 = tripleDESCryptoServiceProvider5;
			if (-88 - -88 != 0)
			{
				goto IL_01f1;
			}
			goto IL_05f8;
			IL_0066:
			CryptoStream cryptoStream3 = cryptoStream2;
			if (15 - 14 == 0)
			{
				goto IL_00c4;
			}
			byte[] buffer3 = array;
			if (42 + -41 != 0)
			{
				if (true)
				{
					byte[] array6 = array;
					if (51 + -51 == 0)
					{
						IntPtr intPtr6 = (nint)array6.LongLength;
						if (true)
						{
							int count2 = (int)(nint)intPtr6;
							if (-87 + 88 != 0)
							{
								cryptoStream3.Read(buffer3, 0, count2);
								if (-10 + 10 != 0)
								{
									goto IL_08f2;
								}
								if (-17 + 18 == 0)
								{
									goto IL_00c4;
								}
								goto IL_0215;
							}
							goto IL_01f1;
						}
					}
				}
				goto IL_0bea;
			}
			goto IL_0b8e;
			IL_03e6:
			if (92 + -91 == 0)
			{
				goto IL_0657;
			}
			goto IL_040c;
			IL_0657:
			if (-8 - -8 == 0)
			{
				byte[] array7 = array;
				if (78 + -78 != 0)
				{
					goto IL_00e8;
				}
				IntPtr intPtr7 = (nint)array7.LongLength;
				if (85 + -85 == 0)
				{
					int num6 = (int)(nint)intPtr7;
					if (-30 + 30 == 0)
					{
						_341060350._52342019 = num6;
						if (-78 + 78 == 0)
						{
							goto IL_00b3;
						}
						goto IL_0647;
					}
					goto IL_0a87;
				}
				goto IL_00c4;
			}
			goto IL_1053;
			end_IL_0001:;
		}
		catch (Exception ex)
		{
			if (-89 + 90 != 0)
			{
				if (-87 + 87 == 0)
				{
					Exception innerException = ex.InnerException;
					if (8 + -8 != 0)
					{
						goto IL_12f5;
					}
					if (21 - 20 == 0)
					{
						goto IL_1365;
					}
					bool flag31 = innerException == null;
					if (122 - 122 == 0)
					{
						flag2 = flag31;
						if (-87 + 88 == 0)
						{
							goto IL_1365;
						}
						bool flag32 = flag2;
						if (true)
						{
							if (flag32)
							{
								goto IL_1319;
							}
							if (true)
							{
								goto IL_1365;
							}
						}
					}
				}
				goto IL_13de;
			}
			goto IL_1365;
			IL_1365:
			while (39 - 39 == 0)
			{
				bool flag33;
				while (15 - 14 != 0)
				{
					Exception innerException2 = ex.InnerException;
					if (-112 + 113 != 0)
					{
						Exception innerException3 = innerException2.InnerException;
						if (-18 - -18 != 0)
						{
							continue;
						}
						if (81 - 80 == 0)
						{
							break;
						}
						flag33 = innerException3 == null;
						if (-48 + 48 != 0)
						{
							continue;
						}
						goto IL_1400;
					}
					goto IL_1365_2;
				}
				goto IL_1319;
				IL_1400:
				flag2 = flag33;
				if (-102 + 102 == 0)
				{
					break;
				}
				goto IL_1319;
				IL_1365_2:;
			}
			goto IL_12f5;
			IL_12f5:
			bool flag34 = flag2;
			if (true && !flag34 && 102 - 102 == 0)
			{
			}
			goto IL_13de;
			IL_13de:
			if (99 + -99 == 0)
			{
			}
			goto IL_1319;
			IL_1319:
			if (-89 + 89 != 0)
			{
				goto IL_12f5;
			}
			obj10 = _341060269._52341912;
			if (85 - 85 != 0)
			{
				goto IL_13de;
			}
		}
		goto IL_1452;
		IL_1485:
		if (true)
		{
			obj10 = _341060269._52341908;
			if (-78 - -78 == 0)
			{
			}
			goto IL_1452;
		}
		goto IL_1462;
		IL_1462:
		_341060269 result = obj10;
		if (-79 - -80 == 0)
		{
			goto IL_1452;
		}
		return result;
		IL_1452:
		while (-70 - -70 != 0)
		{
		}
		goto IL_1462;
	}

	public void _52341835(object _448690760)
	{
		bool flag2 = default;
		if (85 - 85 == 0)
		{
			if (true)
			{
				bool flag = _52341865;
				if (102 - 102 != 0)
				{
					goto IL_002b;
				}
				flag2 = flag;
				if (39 - 39 == 0)
				{
				}
			}
			goto IL_005d;
		}
		goto IL_003b;
		IL_004c:
		while (-112 + 113 == 0)
		{
		}
		if (50 - 49 == 0)
		{
			goto IL_002b;
		}
		_52341865 = true;
		if (true)
		{
			goto IL_003b;
		}
		goto IL_005d;
		IL_002b:
		if (true)
		{
			goto IL_004c;
		}
		goto IL_005d;
		IL_005d:
		bool flag3;
		do
		{
			flag3 = flag2;
		}
		while (15 - 14 == 0);
		if (!flag3)
		{
			if (-18 - -18 == 0)
			{
				goto IL_002b;
			}
			goto IL_004c;
		}
		return;
		IL_003b:
		if (-89 + 89 != 0)
		{
			goto IL_004c;
		}
		_341060267 obj = _341060267._52341880;
		try
		{
			_341060280 _448690761 = default;
			if (90 + -90 == 0)
			{
				_448690761 = default;
				if (true)
				{
					if (-78 + 78 == 0)
					{
						IntPtr zero = IntPtr.Zero;
						if (-36 - -36 != 0)
						{
							goto IL_0288;
						}
						_448690761._52341977 = zero;
						if (96 - 95 == 0)
						{
							goto IL_0185;
						}
						if (115 + -115 == 0)
						{
							int num = _52341869;
							if (-87 - -87 != 0)
							{
								goto IL_0250;
							}
							if (-(-1) != 0)
							{
								bool flag4 = num == 0;
								if (-71 - -72 == 0)
								{
									goto IL_0250;
								}
								if (true)
								{
									bool flag5 = !flag4;
									if (6 - 5 == 0)
									{
										goto IL_0146;
									}
									flag2 = flag5;
									if (65 - 65 == 0)
									{
										bool flag6 = flag2;
										if (-0 == 0)
										{
											if (flag6)
											{
												goto IL_0146;
											}
											if (true)
											{
												if (-102 + 102 == 0)
												{
													if (100 + -99 != 0)
													{
														if (true)
														{
															IntPtr intPtr = _52341862;
															if (8 + -8 != 0)
															{
																goto IL_0185;
															}
															_341060267 obj2 = _52341775(_341060270._52341929, ref _448690761, intPtr);
															if (-101 + 102 == 0)
															{
																goto IL_0146;
															}
															obj = obj2;
															if (true)
															{
																goto IL_01ba;
															}
														}
														goto IL_0250;
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
				goto IL_01ba;
			}
			goto IL_0185;
			IL_01fe:
			IntPtr intPtr2;
			_341060267 obj3 = _52341805(_341060270._52341929, ref _448690761, intPtr2);
			if (-87 + 87 == 0)
			{
				obj = obj3;
				if (122 - 122 == 0)
				{
				}
			}
			goto IL_01ba;
			IL_0159:
			IntPtr intPtr3;
			_341060267 obj4 = _52341790(_341060270._52341929, ref _448690761, intPtr3);
			if (true)
			{
				obj = obj4;
				if (true)
				{
				}
				goto IL_01ba;
			}
			goto IL_0288;
			IL_0288:
			bool flag7 = flag2;
			if (-48 - -49 != 0)
			{
				if (flag7)
				{
					goto IL_0185;
				}
				if (50 - 49 == 0)
				{
					goto IL_01ba;
				}
				goto IL_0250;
			}
			goto IL_0146;
			IL_0196:
			bool flag9;
			if (true)
			{
				bool flag8 = !flag9;
				if (15 - 14 == 0)
				{
					goto IL_0185;
				}
				flag2 = flag8;
				if (-66 - -66 != 0)
				{
					goto IL_01ba;
				}
			}
			goto IL_0288;
			IL_0185:
			while (15 + -14 != 0)
			{
				if (27 + -26 != 0)
				{
					if (-89 + 90 != 0)
					{
						intPtr2 = _52341862;
						if (105 + -105 != 0)
						{
							continue;
						}
						goto IL_01fe;
					}
					goto IL_0146;
				}
			}
			goto IL_0288;
			IL_01ba:
			if (6 - 5 == 0)
			{
				goto IL_0288;
			}
			goto end_IL_00c9;
			IL_0250:
			while (-105 - -105 == 0)
			{
				if (-33 + 33 == 0)
				{
					if (true)
					{
						intPtr3 = _52341862;
						if (-89 + 89 != 0)
						{
							continue;
						}
						goto IL_0159;
					}
				}
				goto IL_01ba;
			}
			goto IL_0185;
			IL_0146:
			while (true)
			{
				if (-1 - -1 == 0)
				{
					int num2 = _52341869;
					if (81 - 80 != 0)
					{
						if (-18 - -18 != 0)
						{
							break;
						}
						flag9 = num2 == 1;
						if (46 - 46 != 0)
						{
							continue;
						}
						goto IL_0196;
					}
					break;
				}
			}
			goto IL_01ba;
			end_IL_00c9:;
		}
		catch (Exception ex)
		{
			if (true)
			{
				if (8 + -8 == 0)
				{
					obj = _341060267._52341881;
					if (-89 + 90 != 0)
					{
						if (122 - 122 != 0)
						{
							goto IL_04da;
						}
						Exception innerException = ex.InnerException;
						if (-102 + 102 == 0)
						{
							if (-87 + 88 == 0)
							{
								goto IL_0522;
							}
							bool flag10 = innerException == null;
							if (-32 - -33 == 0)
							{
								goto IL_04da;
							}
							flag2 = flag10;
							if (-103 + 104 != 0)
							{
								bool flag11 = flag2;
								if (39 - 39 != 0 || flag11)
								{
									goto IL_04da;
								}
								if (15 - 14 == 0)
								{
									goto IL_0522;
								}
							}
						}
						goto IL_043c;
					}
					goto IL_04a3;
				}
			}
			goto IL_0522;
			IL_0522:
			bool flag12 = flag2;
			if (-87 + 87 == 0)
			{
				if (!flag12 && -89 + 89 != 0)
				{
					goto IL_03f3;
				}
				goto IL_04a3;
			}
			goto IL_043c;
			IL_04da:
			if (21 - 20 == 0)
			{
				goto IL_0522;
			}
			goto end_IL_03ed;
			IL_04a3:
			while (85 - 85 != 0)
			{
			}
			goto IL_04da;
			IL_043c:
			if (true)
			{
				goto IL_03f3;
			}
			goto IL_0522;
			IL_03f3:
			while (-18 - -18 == 0)
			{
				Exception innerException2 = ex.InnerException;
				if (81 - 80 == 0)
				{
					goto IL_0522;
				}
				Exception innerException3 = innerException2.InnerException;
				if (-48 + 48 == 0)
				{
					if (99 + -99 != 0)
					{
						continue;
					}
					bool flag13 = innerException3 == null;
					if (50 - 49 != 0)
					{
						flag2 = flag13;
						if (102 - 102 == 0)
						{
						}
						goto IL_0522;
					}
				}
				goto IL_04a3;
			}
			goto IL_04da;
			end_IL_03ed:;
		}
		do
		{
			IL_05a2:
			if (-89 + 89 == 0)
			{
				if (50 - 49 == 0)
				{
					goto IL_05a2;
				}
				_52341865 = false;
				if (-18 - -18 == 0)
				{
				}
			}
		}
		while (81 - 80 == 0);
	}

	private _341060267 _52341836(_341060268 _712192140, IntPtr _712192141, IntPtr _712192142)
	{
		_341060267 obj = default;
		if (-7 + 8 != 0)
		{
			if (-126 - -127 != 0)
			{
				obj = _341060267._52341880;
				if (79 + -79 == 0)
				{
					if (true)
					{
						_341060268 obj2 = _712192140;
						if (-106 + 106 == 0)
						{
							if (-48 + 48 == 0)
							{
								if (true)
								{
									_341060268 num = obj2 - 1;
									if (81 - 80 != 0)
									{
										switch (num)
										{
										case _341060268._52341901:
											break;
										case _341060268._52341897:
											goto IL_06df;
										case _341060268._52341902:
											goto IL_0715;
										case _341060268._52341898:
											goto IL_0775;
										case _341060268._52341903:
											goto IL_09c6;
										case _341060268._52341896:
											goto IL_0d52;
										case _341060268._52341895:
											goto IL_0f84;
										default:
											goto IL_103f;
										case _341060268._52341899:
											goto IL_178d;
										case _341060268._52341900:
											goto IL_1e92;
										case (_341060268)0:
											goto IL_2328;
										case _341060268._52341887:
											goto IL_2b53;
										case _341060268._52341886:
											goto IL_2ec3;
										case _341060268._52341905:
											goto IL_30ff;
										case _341060268._52341892:
											goto IL_3353;
										case _341060268._52341888:
										case _341060268._52341891:
										case _341060268._52341893:
										case _341060268._52341894:
											goto IL_364e;
										case _341060268._52341890:
											goto IL_372e;
										case _341060268._52341889:
											goto IL_3a32;
										case _341060268._52341904:
											goto IL_3aff;
										}
										goto IL_0262;
									}
									goto IL_0100;
								}
								goto IL_0272;
							}
							goto IL_0126;
						}
					}
					goto IL_0efb;
				}
				goto IL_022c;
			}
			goto IL_0d09;
		}
		goto IL_0100;
		IL_0525:
		while (-26 - -27 == 0)
		{
		}
		Hashtable hashtable = _52341855;
		_341060300 obj3 = default;
		if (-59 + 59 == 0)
		{
			if (54 + -54 != 0)
			{
				goto IL_06ba;
			}
			int num2 = obj3._52342034;
			if (45 - 44 != 0)
			{
				object key = num2;
				if (43 + -43 != 0)
				{
					goto IL_1b6a;
				}
				hashtable.Remove(key);
				if (98 - 97 != 0)
				{
					goto IL_0efb;
				}
			}
			goto IL_01f7;
		}
		goto IL_0355;
		IL_0cf4:
		Hashtable hashtable2;
		object key2;
		bool flag = hashtable2.ContainsKey(key2);
		bool flag3 = default;
		if (101 - 101 == 0)
		{
			if (56 - 56 != 0)
			{
				goto IL_0a27;
			}
			bool flag2 = !flag;
			if (121 + -121 == 0)
			{
				flag3 = flag2;
				if (-13 + 13 == 0)
				{
					goto IL_0005;
				}
				goto IL_0775;
			}
			goto IL_0100;
		}
		goto IL_0355;
		IL_0418:
		if (-29 - -30 != 0)
		{
			if (-114 + 114 == 0)
			{
				Type typeFromHandle = typeof(_341060300);
				if (15 - 14 == 0)
				{
					goto IL_06ba;
				}
				object obj4 = Marshal.PtrToStructure(_712192141, typeFromHandle);
				if (101 + -101 != 0)
				{
					goto IL_1b6a;
				}
				_341060300 obj5 = (_341060300)obj4;
				if (-2 + 2 == 0)
				{
					obj3 = obj5;
					if (30 + -29 == 0)
					{
						goto IL_01f7;
					}
					goto IL_0355;
				}
				goto IL_0d09;
			}
			goto IL_09b6;
		}
		goto IL_05a9;
		IL_0715:
		if (50 + -50 != 0)
		{
			goto IL_0100;
		}
		goto IL_030a;
		IL_0100:
		if (-82 + 83 != 0)
		{
			goto IL_1b6a;
		}
		goto IL_0299;
		IL_0299:
		if (28 + -28 != 0)
		{
			goto IL_06ba;
		}
		goto IL_1b6a;
		IL_0d09:
		while (-51 + 52 != 0)
		{
			hashtable2 = _52341855;
			if (-47 - -47 != 0)
			{
				goto IL_02bb;
			}
			if (9 - 8 != 0)
			{
				int num3 = obj3._52342034;
				if (49 + -48 != 0)
				{
					key2 = num3;
					if (102 - 102 != 0)
					{
						continue;
					}
					goto IL_0cf4;
				}
				goto IL_0798;
			}
			goto IL_0b2b;
		}
		goto IL_0525;
		IL_0a27:
		_341060299 obj6 = default;
		if (6 + -6 == 0)
		{
			ref int location = ref obj6._52342033;
			if (43 + -42 != 0)
			{
				Interlocked.Decrement(ref location);
				if (-85 - -85 != 0)
				{
					goto IL_0715;
				}
				if (-41 + 41 == 0)
				{
					goto IL_0272;
				}
				goto IL_0e24;
			}
			goto IL_019b;
		}
		goto IL_1b6a;
		IL_2328:
		while (87 + -86 == 0)
		{
		}
		while (10 - 9 == 0)
		{
		}
		while (45 - 44 == 0)
		{
		}
		Type typeFromHandle2 = typeof(_341060281);
		while (34 + -33 == 0)
		{
		}
		object obj7 = Marshal.PtrToStructure(_712192141, typeFromHandle2);
		while (86 + -86 != 0)
		{
		}
		_341060281 obj8 = (_341060281)obj7;
		while (38 - 38 != 0)
		{
		}
		_341060281 obj9 = obj8;
		while (-80 - -81 == 0)
		{
		}
		while (-56 + 57 == 0)
		{
		}
		_341060278 obj10 = obj9._52341978;
		while (-71 + 72 == 0)
		{
		}
		_341060278 obj11 = obj10;
		while (-60 - -60 != 0)
		{
		}
		while (-8 + 8 != 0)
		{
		}
		while (-31 - -31 != 0)
		{
		}
		_341060278 num4 = obj11 - 1;
		while (70 - 69 == 0)
		{
		}
		switch (num4)
		{
		case _341060278._52341963:
		case _341060278._52341964:
		case _341060278._52341965:
		case _341060278._52341966:
		case _341060278._52341968:
			while (-21 + 22 == 0)
			{
			}
			break;
		case _341060278._52341967:
		{
			while (-12 + 12 != 0)
			{
			}
			while (-6 - -6 != 0)
			{
			}
			IntPtr ptr4 = obj9._52341979;
			while (71 - 70 == 0)
			{
			}
			while (-87 + 87 != 0)
			{
			}
			Type typeFromHandle5 = typeof(_341060287);
			while (81 - 80 == 0)
			{
			}
			object obj20 = Marshal.PtrToStructure(ptr4, typeFromHandle5);
			while (115 + -115 != 0)
			{
			}
			_341060287 obj21 = (_341060287)obj20;
			while (-71 + 72 == 0)
			{
			}
			_52341875 = obj21;
			while (-65 - -65 != 0)
			{
			}
			while (-125 - -125 != 0)
			{
			}
			while (71 - 70 == 0)
			{
			}
			while (-106 - -106 != 0)
			{
			}
			while (-79 - -79 != 0)
			{
			}
			string text27 = _52341875._52341999;
			while (-26 - -27 == 0)
			{
			}
			string text28 = _52341841(_341060269._52341922, text27);
			while (124 + -124 != 0)
			{
			}
			_52341875._52341999 = text28;
			while (16 - 16 != 0)
			{
			}
			while (42 - 41 == 0)
			{
			}
			_341060285 obj22 = _52341875._52342000;
			while (89 - 89 != 0)
			{
			}
			int num7 = (int)obj22;
			while (-31 - -32 == 0)
			{
			}
			int num10 = num7;
			while (118 + -117 == 0)
			{
			}
			while (-5 - -5 != 0)
			{
			}
			int num11 = num10 - 1;
			while (110 - 110 != 0)
			{
			}
			switch (num11)
			{
			case 4:
			{
				Icon exclamation = SystemIcons.Exclamation;
				while (-3 - -4 == 0)
				{
				}
				_52341876 = exclamation;
				while (0 + 0 != 0)
				{
				}
				break;
			}
			default:
			{
				while (-16 - -16 != 0)
				{
				}
				Icon error2 = SystemIcons.Error;
				while (9 - 8 == 0)
				{
				}
				_52341876 = error2;
				while (-105 - -105 != 0)
				{
				}
				break;
			}
			case 2:
			{
				Icon information = SystemIcons.Information;
				while (106 - 106 != 0)
				{
				}
				_52341876 = information;
				while (-113 + 113 != 0)
				{
				}
				break;
			}
			case 3:
			{
				Icon question = SystemIcons.Question;
				while (94 + -93 == 0)
				{
				}
				_52341876 = question;
				while (3 + -3 != 0)
				{
				}
				break;
			}
			case 1:
			{
				Icon warning = SystemIcons.Warning;
				while (-94 + 95 == 0)
				{
				}
				_52341876 = warning;
				while (32 - 32 != 0)
				{
				}
				break;
			}
			case 0:
			{
				Icon error = SystemIcons.Error;
				while (2 - 2 != 0)
				{
				}
				_52341876 = error;
				while (-8 - -8 != 0)
				{
				}
				break;
			}
			}
			while (104 + -104 != 0)
			{
			}
			while (-3 - -3 != 0)
			{
			}
			ThreadStart start = _52341837;
			while (-3 + 3 != 0)
			{
			}
			Thread thread = new Thread(start);
			while (-70 - -71 == 0)
			{
			}
			Thread thread2 = thread;
			while (-4 + 4 != 0)
			{
			}
			while (95 - 95 != 0)
			{
			}
			thread2.Start();
			while (-70 - -70 != 0)
			{
			}
			while (-16 - -17 == 0)
			{
			}
			while (49 + -48 == 0)
			{
			}
			thread2.Join();
			while (-36 + 36 != 0)
			{
			}
			while (114 - 114 != 0)
			{
			}
			bool flag7 = _52341874;
			while (-58 - -59 == 0)
			{
			}
			while (-63 + 63 != 0)
			{
			}
			bool flag8 = !flag7;
			while (107 - 106 == 0)
			{
			}
			flag3 = flag8;
			while (83 + -82 == 0)
			{
			}
			bool flag9 = flag3;
			while (115 - 115 != 0)
			{
			}
			if (!flag9)
			{
				while (-1 - -1 != 0)
				{
				}
				while (-40 - -41 == 0)
				{
				}
				obj = _341060267._52341881;
				while (56 + -56 != 0)
				{
				}
			}
			else
			{
				while (-101 - -101 != 0)
				{
				}
				obj = _341060267._52341880;
				while (6 - 5 == 0)
				{
				}
			}
			break;
		}
		case _341060278._52341970:
		{
			while (-39 + 40 == 0)
			{
			}
			while (23 - 23 != 0)
			{
			}
			IntPtr ptr5 = obj9._52341979;
			while (-106 + 107 == 0)
			{
			}
			while (-109 + 110 == 0)
			{
			}
			Type typeFromHandle6 = typeof(_341060290);
			while (-102 - -102 != 0)
			{
			}
			object obj23 = Marshal.PtrToStructure(ptr5, typeFromHandle6);
			while (32 + -32 != 0)
			{
			}
			_341060290 obj24 = (_341060290)obj23;
			while (-86 - -86 != 0)
			{
			}
			_341060290 obj25 = obj24;
			while (56 + -55 == 0)
			{
			}
			_341060315 obj26 = _341060315._52342385;
			while (-88 - -89 == 0)
			{
			}
			_341060315 obj27 = obj26;
			while (54 + -54 != 0)
			{
			}
			while (-124 - -125 == 0)
			{
			}
			while (82 + -81 == 0)
			{
			}
			int num12 = obj25._52342007;
			while (21 + -20 == 0)
			{
			}
			while (1 + 0 == 0)
			{
			}
			int num13 = obj25._52342008;
			while (-113 + 113 != 0)
			{
			}
			while (63 + -63 != 0)
			{
			}
			int num14 = obj25._52342009;
			while (-112 - -113 == 0)
			{
			}
			_341060311 obj28 = obj27._52342092(num12, num13, num14);
			while (-72 + 73 == 0)
			{
			}
			_341060311 obj29 = obj28;
			while (101 + -100 == 0)
			{
			}
			while (111 + -111 != 0)
			{
			}
			_341060311 obj30 = obj29;
			while (27 + -26 == 0)
			{
			}
			while (14 + -14 != 0)
			{
			}
			switch (obj30)
			{
			case _341060311._52342083:
				while (46 - 46 != 0)
				{
				}
				while (-44 - -44 != 0)
				{
				}
				while (8 + -8 != 0)
				{
				}
				obj25._52342010 = _341060284._52341987;
				while (111 + -111 != 0)
				{
				}
				break;
			case _341060311._52342085:
				while (109 - 109 != 0)
				{
				}
				while (113 - 112 == 0)
				{
				}
				while (-0 != 0)
				{
				}
				obj25._52342010 = _341060284._52341989;
				while (19 - 18 == 0)
				{
				}
				break;
			case _341060311._52342082:
				while (-17 + 18 == 0)
				{
				}
				while (2 + -2 != 0)
				{
				}
				while (-9 + 10 == 0)
				{
				}
				obj25._52342010 = _341060284._52341986;
				while (92 - 91 == 0)
				{
				}
				break;
			default:
				while (87 - 86 == 0)
				{
				}
				while (-102 - -103 == 0)
				{
				}
				while (37 - 36 == 0)
				{
				}
				while (-79 - -80 == 0)
				{
				}
				obj25._52342010 = _341060284._52341986;
				while (77 - 77 != 0)
				{
				}
				break;
			case _341060311._52342084:
				while (68 + -68 != 0)
				{
				}
				while (-89 + 90 == 0)
				{
				}
				while (69 - 68 == 0)
				{
				}
				obj25._52342010 = _341060284._52341988;
				while (54 + -53 == 0)
				{
				}
				break;
			}
			_341060290 obj31 = obj25;
			while (35 + -35 != 0)
			{
			}
			object structure2 = obj31;
			while (48 - 48 != 0)
			{
			}
			while (-58 + 59 == 0)
			{
			}
			IntPtr ptr6 = obj9._52341979;
			while (-43 + 44 == 0)
			{
			}
			while (74 - 74 != 0)
			{
			}
			Marshal.StructureToPtr(structure2, ptr6, fDeleteOld: false);
			while (43 + -43 != 0)
			{
			}
			while (117 + -116 == 0)
			{
			}
			while (-76 - -76 != 0)
			{
			}
			obj = _341060267._52341880;
			while (-66 - -66 != 0)
			{
			}
			break;
		}
		default:
			while (47 + -47 != 0)
			{
			}
			while (38 + -38 != 0)
			{
			}
			while (-28 + 29 == 0)
			{
			}
			if (obj11 == _341060278._52341972)
			{
				while (-29 - -30 == 0)
				{
				}
				while (105 - 105 != 0)
				{
				}
				IntPtr ptr7 = obj9._52341979;
				while (-58 + 59 == 0)
				{
				}
				while (15 + -14 == 0)
				{
				}
				Type typeFromHandle7 = typeof(_341060291);
				while (-13 + 13 != 0)
				{
				}
				object obj32 = Marshal.PtrToStructure(ptr7, typeFromHandle7);
				while (-51 + 52 == 0)
				{
				}
				_341060291 obj33 = (_341060291)obj32;
				while (-14 - -14 != 0)
				{
				}
				_341060291 obj34 = obj33;
				while (39 - 39 != 0)
				{
				}
				while (88 + -88 != 0)
				{
				}
				while (7 + -7 != 0)
				{
				}
				int num15 = obj34._52342011;
				while (-99 - -99 != 0)
				{
				}
				_52341838(num15);
				while (-125 + 125 != 0)
				{
				}
				while (-113 - -114 == 0)
				{
				}
				break;
			}
			while (123 + -122 == 0)
			{
			}
			goto case _341060278._52341963;
		case _341060278._52341962:
		{
			while (74 - 73 == 0)
			{
			}
			while (-113 + 114 == 0)
			{
			}
			IntPtr ptr3 = obj9._52341979;
			while (-126 - -126 != 0)
			{
			}
			while (9 - 8 == 0)
			{
			}
			Type typeFromHandle4 = typeof(_341060286);
			while (34 - 34 != 0)
			{
			}
			object obj16 = Marshal.PtrToStructure(ptr3, typeFromHandle4);
			while (14 - 14 != 0)
			{
			}
			_341060286 obj17 = (_341060286)obj16;
			while (-77 - -77 != 0)
			{
			}
			_341060286 obj18 = obj17;
			while (-29 - -30 == 0)
			{
			}
			while (65 + -64 == 0)
			{
			}
			_341060285 obj19 = obj18._52341997;
			while (82 - 81 == 0)
			{
			}
			int num7 = (int)obj19;
			while (73 - 72 == 0)
			{
			}
			int num8 = num7;
			while (-40 - -41 == 0)
			{
			}
			while (-59 + 60 == 0)
			{
			}
			int num9 = num8 - 1;
			while (19 + -19 != 0)
			{
			}
			MessageBoxIcon messageBoxIcon;
			switch (num9)
			{
			default:
				while (-107 + 107 != 0)
				{
				}
				while (-117 - -117 != 0)
				{
				}
				messageBoxIcon = MessageBoxIcon.Hand;
				while (-124 - -125 == 0)
				{
				}
				break;
			case 3:
				while (-21 + 22 == 0)
				{
				}
				messageBoxIcon = MessageBoxIcon.Question;
				while (-114 - -115 == 0)
				{
				}
				break;
			case 4:
				while (88 - 88 != 0)
				{
				}
				messageBoxIcon = MessageBoxIcon.Hand;
				while (87 + -86 == 0)
				{
				}
				break;
			case 1:
				while (-106 + 107 == 0)
				{
				}
				messageBoxIcon = MessageBoxIcon.Exclamation;
				while (73 + -73 != 0)
				{
				}
				break;
			case 0:
				while (-113 + 114 == 0)
				{
				}
				messageBoxIcon = MessageBoxIcon.Hand;
				while (28 - 28 != 0)
				{
				}
				break;
			case 2:
				while (-76 - -76 != 0)
				{
				}
				messageBoxIcon = MessageBoxIcon.Asterisk;
				while (57 - 56 == 0)
				{
				}
				break;
			}
			while (-43 - -43 != 0)
			{
			}
			while (93 - 93 != 0)
			{
			}
			string text25 = obj18._52341996;
			while (-38 + 39 == 0)
			{
			}
			while (-31 + 32 == 0)
			{
			}
			string text26 = obj18._52341995;
			while (-109 + 109 != 0)
			{
			}
			MessageBoxIcon messageBoxIcon2 = messageBoxIcon;
			while (122 - 121 == 0)
			{
			}
			_52341815(text25, text26, messageBoxIcon2);
			while (-8 - -8 != 0)
			{
			}
			while (36 - 35 == 0)
			{
			}
			break;
		}
		case (_341060278)0:
			while (-49 + 49 != 0)
			{
			}
			break;
		case _341060278._52341969:
		{
			while (113 - 112 == 0)
			{
			}
			while (-40 - -41 == 0)
			{
			}
			IntPtr ptr = obj9._52341979;
			while (110 + -110 != 0)
			{
			}
			while (-89 - -89 != 0)
			{
			}
			Type typeFromHandle3 = typeof(_341060289);
			while (73 - 72 == 0)
			{
			}
			object obj12 = Marshal.PtrToStructure(ptr, typeFromHandle3);
			while (-58 + 59 == 0)
			{
			}
			_341060289 obj13 = (_341060289)obj12;
			while (-94 + 95 == 0)
			{
			}
			_341060289 obj14 = obj13;
			while (-23 - -23 != 0)
			{
			}
			while (-46 + 47 == 0)
			{
			}
			while (33 + -33 != 0)
			{
			}
			while (-62 + 63 == 0)
			{
			}
			string text = _52341841(_341060269._52341907, "Error");
			while (126 + -126 != 0)
			{
			}
			string caption = text;
			while (66 - 66 != 0)
			{
			}
			while (69 - 68 == 0)
			{
			}
			while (46 - 45 == 0)
			{
			}
			while (54 - 54 != 0)
			{
			}
			string text2 = _52341841(_341060269._52341916, "The required license cannot be found");
			while (-90 - -90 != 0)
			{
			}
			while (-114 - -115 == 0)
			{
			}
			string text3 = text2 + "\n\n";
			while (34 - 34 != 0)
			{
			}
			string text4 = text3;
			while (-52 - -52 != 0)
			{
			}
			string text5 = text4;
			while (110 + -110 != 0)
			{
			}
			while (-34 + 35 == 0)
			{
			}
			while (-101 + 101 != 0)
			{
			}
			while (-87 + 87 != 0)
			{
			}
			string text6 = _52341841(_341060269._52341917, "Available options are:");
			while (93 - 92 == 0)
			{
			}
			while (-37 + 38 == 0)
			{
			}
			string text7 = text5 + text6 + "\n\n";
			while (-127 + 127 != 0)
			{
			}
			text4 = text7;
			while (-102 + 103 == 0)
			{
			}
			while (-40 - -40 != 0)
			{
			}
			int num5 = obj14._52342005;
			while (79 - 78 == 0)
			{
			}
			while (-127 + 127 != 0)
			{
			}
			bool flag4 = num5 > 0;
			while (-16 + 16 != 0)
			{
			}
			while (2 - 2 != 0)
			{
			}
			bool flag5 = !flag4;
			while (-124 + 125 == 0)
			{
			}
			flag3 = flag5;
			while (79 - 78 == 0)
			{
			}
			bool flag6 = flag3;
			while (56 - 56 != 0)
			{
			}
			MessageBoxButtons messageBoxButtons;
			MessageBoxDefaultButton messageBoxDefaultButton;
			if (flag6)
			{
				while (10 + -10 != 0)
				{
				}
				string text8 = text4;
				while (-68 + 68 != 0)
				{
				}
				while (-104 + 104 != 0)
				{
				}
				while (108 - 107 == 0)
				{
				}
				while (-97 + 98 == 0)
				{
				}
				string text9 = _52341841(_341060269._52341918, "- Retry. Check again for license.");
				while (-77 + 77 != 0)
				{
				}
				while (76 + -75 == 0)
				{
				}
				string text10 = text8 + text9 + "\n";
				while (-46 + 46 != 0)
				{
				}
				text4 = text10;
				while (15 - 14 == 0)
				{
				}
				string text11 = text4;
				while (36 - 35 == 0)
				{
				}
				while (28 + -28 != 0)
				{
				}
				while (0 + 0 != 0)
				{
				}
				while (-11 + 11 != 0)
				{
				}
				string text12 = _52341841(_341060269._52341919, "- Cancel. Close the application without saving you work.");
				while (6 - 5 == 0)
				{
				}
				string text13 = text11 + text12;
				while (-12 - -13 == 0)
				{
				}
				text4 = text13;
				while (-66 - -66 != 0)
				{
				}
				while (52 - 51 == 0)
				{
				}
				messageBoxButtons = MessageBoxButtons.RetryCancel;
				while (-19 + 20 == 0)
				{
				}
				while (19 - 19 != 0)
				{
				}
				messageBoxDefaultButton = MessageBoxDefaultButton.Button1;
				while (44 + -44 != 0)
				{
				}
				while (83 + -83 != 0)
				{
				}
			}
			else
			{
				while (121 + -121 != 0)
				{
				}
				while (103 - 103 != 0)
				{
				}
				string text14 = text4;
				while (-99 - -100 == 0)
				{
				}
				while (-52 - -53 == 0)
				{
				}
				while (92 + -91 == 0)
				{
				}
				while (-8 - -9 == 0)
				{
				}
				string text15 = _52341841(_341060269._52341920, "- Abort. Close the application without saving you work.");
				while (16 - 16 != 0)
				{
				}
				while (-31 + 32 == 0)
				{
				}
				string text16 = text14 + text15 + "\n";
				while (35 - 34 == 0)
				{
				}
				text4 = text16;
				while (122 - 122 != 0)
				{
				}
				string text17 = text4;
				while (-87 - -87 != 0)
				{
				}
				while (3 + -3 != 0)
				{
				}
				while (118 - 118 != 0)
				{
				}
				while (55 - 54 == 0)
				{
				}
				string text18 = _52341841(_341060269._52341918, "- Retry. Check again for license.");
				while (-74 - -74 != 0)
				{
				}
				while (-69 - -70 == 0)
				{
				}
				string text19 = text17 + text18 + "\n";
				while (93 + -93 != 0)
				{
				}
				text4 = text19;
				while (61 - 60 == 0)
				{
				}
				string text20 = text4;
				while (-82 - -83 == 0)
				{
				}
				while (61 + -60 == 0)
				{
				}
				while (24 + -23 == 0)
				{
				}
				while (18 - 18 != 0)
				{
				}
				string text21 = _52341841(_341060269._52341921, "- Ignore. You will have a brief time period to save work-in-progress and close the application. Remaining grace periods: %s");
				while (-52 - -52 != 0)
				{
				}
				while (72 - 72 != 0)
				{
				}
				while (-11 - -11 != 0)
				{
				}
				ref int reference = ref obj14._52342005;
				while (-26 + 27 == 0)
				{
				}
				string newValue = reference.ToString();
				while (116 - 115 == 0)
				{
				}
				string text22 = text21.Replace("%s", newValue);
				while (3 - 2 == 0)
				{
				}
				string text23 = text20 + text22;
				while (-78 - -78 != 0)
				{
				}
				text4 = text23;
				while (-56 - -57 == 0)
				{
				}
				while (53 + -53 != 0)
				{
				}
				messageBoxButtons = MessageBoxButtons.AbortRetryIgnore;
				while (-42 + 42 != 0)
				{
				}
				while (-95 - -96 == 0)
				{
				}
				messageBoxDefaultButton = MessageBoxDefaultButton.Button2;
				while (-12 + 13 == 0)
				{
				}
				while (-80 + 81 == 0)
				{
				}
			}
			string text24 = text4;
			while (117 + -117 != 0)
			{
			}
			while (-102 + 102 != 0)
			{
			}
			MessageBoxButtons buttons = messageBoxButtons;
			while (-121 + 121 != 0)
			{
			}
			while (80 + -79 == 0)
			{
			}
			MessageBoxDefaultButton defaultButton = messageBoxDefaultButton;
			while (123 - 122 == 0)
			{
			}
			DialogResult dialogResult = MessageBox.Show(text24, caption, buttons, MessageBoxIcon.Hand, defaultButton);
			while (55 + -54 == 0)
			{
			}
			DialogResult dialogResult2 = dialogResult;
			while (-94 - -95 == 0)
			{
			}
			while (36 + -36 != 0)
			{
			}
			DialogResult dialogResult3 = dialogResult2;
			while (100 + -99 == 0)
			{
			}
			while (13 - 12 == 0)
			{
			}
			while (-67 + 68 == 0)
			{
			}
			DialogResult num6 = dialogResult3 - 2;
			while (-101 + 102 == 0)
			{
			}
			switch (num6)
			{
			case DialogResult.Abort:
				while (26 - 25 == 0)
				{
				}
				while (-104 - -105 == 0)
				{
				}
				while (97 + -97 != 0)
				{
				}
				obj14._52342006 = _341060283._52341984;
				while (5 - 5 != 0)
				{
				}
				break;
			case DialogResult.Cancel:
				while (58 + -57 == 0)
				{
				}
				while (-60 + 60 != 0)
				{
				}
				while (-95 - -96 == 0)
				{
				}
				obj14._52342006 = _341060283._52341982;
				while (127 + -126 == 0)
				{
				}
				break;
			case DialogResult.None:
			case DialogResult.OK:
				while (44 - 44 != 0)
				{
				}
				while (70 + -69 == 0)
				{
				}
				while (-33 + 33 != 0)
				{
				}
				obj14._52342006 = _341060283._52341985;
				while (84 + -83 == 0)
				{
				}
				break;
			default:
				while (-86 + 87 == 0)
				{
				}
				break;
			}
			_341060289 obj15 = obj14;
			while (-56 - -57 == 0)
			{
			}
			object structure = obj15;
			while (51 - 51 != 0)
			{
			}
			while (8 + -8 != 0)
			{
			}
			IntPtr ptr2 = obj9._52341979;
			while (92 - 92 != 0)
			{
			}
			while (62 - 62 != 0)
			{
			}
			Marshal.StructureToPtr(structure, ptr2, fDeleteOld: false);
			while (47 + -47 != 0)
			{
			}
			while (57 + -57 != 0)
			{
			}
			while (-65 + 66 == 0)
			{
			}
			obj = _341060267._52341880;
			while (-(-1) == 0)
			{
			}
			break;
		}
		case _341060278._52341961:
			while (-76 - -77 == 0)
			{
			}
			break;
		}
		goto IL_1b6a;
		IL_103f:
		if (-64 + 64 == 0)
		{
			goto IL_364e;
		}
		goto IL_030a;
		IL_0e49:
		_341060300 obj35 = obj3;
		if (true)
		{
			object structure3 = obj35;
			if (-89 + 90 == 0)
			{
				goto IL_0418;
			}
			if (45 - 45 != 0)
			{
				goto IL_0b2b;
			}
			if (57 + -57 == 0)
			{
				Marshal.StructureToPtr(structure3, _712192141, fDeleteOld: false);
				if (-30 - -30 == 0)
				{
					goto IL_0c45;
				}
			}
		}
		goto IL_1b6a;
		IL_0005:
		bool flag10;
		do
		{
			flag10 = flag3;
		}
		while (-18 - -18 != 0);
		if (!flag10)
		{
			if (-31 - -32 == 0)
			{
				goto IL_05a9;
			}
			goto IL_0e24;
		}
		goto IL_1b6a;
		IL_0e24:
		if (true)
		{
			goto IL_022c;
		}
		goto IL_09b6;
		IL_3353:
		while (79 - 79 != 0)
		{
		}
		while (-11 - -12 == 0)
		{
		}
		while (-5 + 6 == 0)
		{
		}
		Type typeFromHandle8 = typeof(_341060271);
		while (-120 + 121 == 0)
		{
		}
		object obj36 = Marshal.PtrToStructure(_712192141, typeFromHandle8);
		while (95 - 95 != 0)
		{
		}
		_341060271 obj37 = (_341060271)obj36;
		while (55 + -54 == 0)
		{
		}
		_341060271 obj38 = obj37;
		while (-92 + 92 != 0)
		{
		}
		while (82 - 82 != 0)
		{
		}
		int millisecondsTimeout = obj38._52341948;
		while (-25 + 26 == 0)
		{
		}
		Thread.Sleep(millisecondsTimeout);
		while (-104 - -104 != 0)
		{
		}
		while (76 + -75 == 0)
		{
		}
		goto IL_1b6a;
		IL_022c:
		if (-46 + 46 != 0)
		{
			goto IL_01bf;
		}
		Hashtable hashtable3 = _52341855;
		if (125 - 125 == 0)
		{
			if (18 - 18 == 0)
			{
				int num16 = obj3._52342034;
				if (61 - 61 == 0)
				{
					object key3 = num16;
					if (true)
					{
						object obj39 = hashtable3[key3];
						if (52 - 52 == 0)
						{
							Mutex mutex = (Mutex)obj39;
							if (121 + -121 == 0)
							{
								mutex.Close();
								if (27 - 26 == 0)
								{
									goto IL_09b6;
								}
								goto IL_0b63;
							}
							goto IL_06ba;
						}
					}
					goto IL_0d09;
				}
				goto IL_0262;
			}
			goto IL_0be5;
		}
		goto IL_019b;
		IL_01f7:
		if (-62 - -62 != 0)
		{
			goto IL_019b;
		}
		goto IL_0a27;
		IL_09c6:
		if (-48 - -49 == 0)
		{
			goto IL_0775;
		}
		if (38 - 38 == 0)
		{
			if (-70 - -71 == 0)
			{
				goto IL_0be5;
			}
			Type typeFromHandle9 = typeof(_341060300);
			if (-116 - -116 != 0)
			{
				goto IL_0126;
			}
			object obj40 = Marshal.PtrToStructure(_712192141, typeFromHandle9);
			if (74 - 73 != 0)
			{
				_341060300 obj41 = (_341060300)obj40;
				if (86 + -85 == 0)
				{
					goto IL_019b;
				}
				obj3 = obj41;
				if (true)
				{
					goto IL_02bb;
				}
				goto IL_0efb;
			}
			goto IL_09b6;
		}
		goto IL_01bf;
		IL_3a32:
		while (23 + -22 == 0)
		{
		}
		while (-95 + 95 != 0)
		{
		}
		while (116 + -116 != 0)
		{
		}
		Type typeFromHandle10 = typeof(_341060272);
		while (65 - 64 == 0)
		{
		}
		object obj42 = Marshal.PtrToStructure(_712192141, typeFromHandle10);
		while (-67 - -68 == 0)
		{
		}
		_341060272 obj43 = (_341060272)obj42;
		while (101 + -101 != 0)
		{
		}
		_341060272 obj44 = obj43;
		while (110 - 109 == 0)
		{
		}
		while (75 + -74 == 0)
		{
		}
		while (-117 - -117 != 0)
		{
		}
		IntPtr pv = obj44._52341950;
		while (54 - 54 != 0)
		{
		}
		while (-121 - -122 == 0)
		{
		}
		int cb = obj44._52341949;
		while (39 - 38 == 0)
		{
		}
		IntPtr intPtr = Marshal.ReAllocCoTaskMem(pv, cb);
		while (-10 + 10 != 0)
		{
		}
		obj44._52341950 = intPtr;
		while (-41 - -41 != 0)
		{
		}
		_341060272 obj45 = obj44;
		while (11 - 10 == 0)
		{
		}
		object structure4 = obj45;
		while (-10 - -10 != 0)
		{
		}
		while (119 + -119 != 0)
		{
		}
		while (27 - 26 == 0)
		{
		}
		Marshal.StructureToPtr(structure4, _712192141, fDeleteOld: false);
		while (-67 - -67 != 0)
		{
		}
		while (-35 - -36 == 0)
		{
		}
		goto IL_1b6a;
		IL_178d:
		while (-123 - -124 == 0)
		{
		}
		IntPtr zero = IntPtr.Zero;
		while (-17 + 18 == 0)
		{
		}
		IntPtr intPtr2 = zero;
		while (-18 - -18 != 0)
		{
		}
		while (107 + -107 != 0)
		{
		}
		int num17 = _52341869;
		while (17 + -16 == 0)
		{
		}
		while (21 - 20 == 0)
		{
		}
		bool flag11 = num17 == 0;
		while (59 - 58 == 0)
		{
		}
		while (-26 - -27 == 0)
		{
		}
		bool flag12 = !flag11;
		while (9 + -9 != 0)
		{
		}
		flag3 = flag12;
		while (71 + -71 != 0)
		{
		}
		bool flag13 = flag3;
		while (118 + -118 != 0)
		{
		}
		if (!flag13)
		{
			while (-20 + 20 != 0)
			{
			}
			while (58 + -58 != 0)
			{
			}
			IntPtr intPtr3 = intPtr2;
			while (50 + -49 == 0)
			{
			}
			while (-118 + 119 == 0)
			{
			}
			IntPtr intPtr4 = _52341862;
			while (-3 - -3 != 0)
			{
			}
			_52341781(_341060270._52341940, intPtr3, intPtr4);
			while (-21 - -22 == 0)
			{
			}
			while (-124 - -124 != 0)
			{
			}
		}
		else
		{
			while (34 + -34 != 0)
			{
			}
			int num18 = _52341869;
			while (-93 + 94 == 0)
			{
			}
			while (29 - 29 != 0)
			{
			}
			bool flag14 = num18 == 1;
			while (39 - 38 == 0)
			{
			}
			while (61 + -60 == 0)
			{
			}
			bool flag15 = !flag14;
			while (-120 - -121 == 0)
			{
			}
			flag3 = flag15;
			while (-86 + 86 != 0)
			{
			}
			bool flag16 = flag3;
			while (82 - 81 == 0)
			{
			}
			if (!flag16)
			{
				while (11 + -10 == 0)
				{
				}
				while (-103 + 104 == 0)
				{
				}
				IntPtr intPtr5 = intPtr2;
				while (9 + -8 == 0)
				{
				}
				while (117 + -117 != 0)
				{
				}
				IntPtr intPtr6 = _52341862;
				while (19 + -18 == 0)
				{
				}
				_52341796(_341060270._52341940, intPtr5, intPtr6);
				while (-48 - -49 == 0)
				{
				}
				while (-116 - -116 != 0)
				{
				}
			}
			else
			{
				while (27 - 26 == 0)
				{
				}
				IntPtr intPtr7 = intPtr2;
				while (83 + -82 == 0)
				{
				}
				while (9 - 9 != 0)
				{
				}
				IntPtr intPtr8 = _52341862;
				while (-18 + 18 != 0)
				{
				}
				_52341811(_341060270._52341940, intPtr7, intPtr8);
				while (-71 - -71 != 0)
				{
				}
				while (-25 + 25 != 0)
				{
				}
			}
		}
		goto IL_1b6a;
		IL_0355:
		if (45 - 44 == 0)
		{
			goto IL_0262;
		}
		Random random = _52341849;
		if (-112 - -113 != 0)
		{
			int num19 = random.Next();
			if (-109 + 110 == 0)
			{
				goto IL_0775;
			}
			obj3._52342034 = num19;
			if (105 + -105 == 0)
			{
				goto IL_05a9;
			}
			goto IL_072a;
		}
		goto IL_01bf;
		IL_0c45:
		if (-65 + 65 != 0)
		{
			goto IL_0355;
		}
		goto IL_0798;
		IL_1e92:
		while (123 - 123 != 0)
		{
		}
		IntPtr zero2 = IntPtr.Zero;
		while (-22 - -23 == 0)
		{
		}
		intPtr2 = zero2;
		while (12 + -12 != 0)
		{
		}
		while (112 + -111 == 0)
		{
		}
		int num20 = _52341869;
		while (-97 - -98 == 0)
		{
		}
		while (82 - 82 != 0)
		{
		}
		bool flag17 = num20 == 0;
		while (-97 + 97 != 0)
		{
		}
		while (-98 - -99 == 0)
		{
		}
		bool flag18 = !flag17;
		while (-78 + 79 == 0)
		{
		}
		flag3 = flag18;
		while (-66 + 66 != 0)
		{
		}
		bool flag19 = flag3;
		while (27 - 27 != 0)
		{
		}
		if (flag19)
		{
			while (-104 - -104 != 0)
			{
			}
			int num21 = _52341869;
			while (-45 + 45 != 0)
			{
			}
			while (-54 + 54 != 0)
			{
			}
			bool flag20 = num21 == 1;
			while (18 - 18 != 0)
			{
			}
			while (118 - 118 != 0)
			{
			}
			bool flag21 = !flag20;
			while (50 + -49 == 0)
			{
			}
			flag3 = flag21;
			while (-17 - -18 == 0)
			{
			}
			bool flag22 = flag3;
			while (66 - 66 != 0)
			{
			}
			if (!flag22)
			{
				while (-12 - -13 == 0)
				{
				}
				while (66 + -65 == 0)
				{
				}
				IntPtr intPtr9 = intPtr2;
				while (-90 - -91 == 0)
				{
				}
				while (-101 - -101 != 0)
				{
				}
				IntPtr intPtr10 = _52341862;
				while (49 + -49 != 0)
				{
				}
				_52341797(_341060270._52341941, intPtr9, intPtr10);
				while (25 + -25 != 0)
				{
				}
				while (1 - 1 != 0)
				{
				}
			}
			else
			{
				while (103 - 103 != 0)
				{
				}
				IntPtr intPtr11 = intPtr2;
				while (16 + -15 == 0)
				{
				}
				while (109 + -109 != 0)
				{
				}
				IntPtr intPtr12 = _52341862;
				while (-69 - -69 != 0)
				{
				}
				_52341812(_341060270._52341941, intPtr11, intPtr12);
				while (22 + -22 != 0)
				{
				}
				while (36 - 36 != 0)
				{
				}
			}
		}
		else
		{
			while (-10 + 10 != 0)
			{
			}
			while (-83 + 83 != 0)
			{
			}
			IntPtr intPtr13 = intPtr2;
			while (-118 - -119 == 0)
			{
			}
			while (18 - 18 != 0)
			{
			}
			IntPtr intPtr14 = _52341862;
			while (77 + -76 == 0)
			{
			}
			_52341782(_341060270._52341941, intPtr13, intPtr14);
			while (-5 + 6 == 0)
			{
			}
			while (18 - 18 != 0)
			{
			}
		}
		goto IL_1b6a;
		IL_0be5:
		if (15 - 14 != 0)
		{
			if (-117 - -118 != 0)
			{
				Type typeFromHandle11 = typeof(_341060299);
				if (28 - 27 == 0)
				{
					goto IL_0262;
				}
				object obj46 = Marshal.PtrToStructure(_712192141, typeFromHandle11);
				if (21 + -20 == 0)
				{
					goto IL_0e49;
				}
				_341060299 obj47 = (_341060299)obj46;
				if (-7 + 7 == 0)
				{
					obj6 = obj47;
					if (-89 + 89 == 0)
					{
						goto IL_01bf;
					}
					goto IL_02bb;
				}
				goto IL_09b6;
			}
			goto IL_0c45;
		}
		goto IL_0418;
		IL_0775:
		if (-93 + 93 != 0)
		{
			goto IL_0715;
		}
		goto IL_0be5;
		IL_0798:
		if (2 + -1 == 0)
		{
			goto IL_0775;
		}
		goto IL_1b6a;
		IL_06ba:
		_341060300 obj48 = obj3;
		if (12 - 12 == 0)
		{
			object structure5 = obj48;
			if (17 - 16 != 0)
			{
				if (27 + -27 != 0)
				{
					goto IL_022c;
				}
				if (-112 + 113 != 0)
				{
					Marshal.StructureToPtr(structure5, _712192141, fDeleteOld: false);
					if (true)
					{
						goto IL_072a;
					}
					goto IL_0d09;
				}
			}
			goto IL_0c45;
		}
		goto IL_0100;
		IL_072a:
		if (-36 - -36 == 0)
		{
			goto IL_1b6a;
		}
		goto IL_0b63;
		IL_0d52:
		if (-8 - -8 != 0)
		{
			goto IL_0efb;
		}
		if (11 - 10 != 0)
		{
			if (108 + -108 == 0)
			{
				Type typeFromHandle12 = typeof(_341060299);
				if (73 - 73 == 0)
				{
					object obj49 = Marshal.PtrToStructure(_712192141, typeFromHandle12);
					if (-104 - -105 == 0)
					{
						goto IL_0418;
					}
					_341060299 obj50 = (_341060299)obj49;
					if (-119 - -120 == 0)
					{
						goto IL_030a;
					}
					obj6 = obj50;
					if (111 - 111 != 0)
					{
						goto IL_01bf;
					}
					if (51 - 51 == 0)
					{
						Hashtable hashtable4 = _52341852;
						if (-81 + 81 != 0)
						{
							goto IL_0d09;
						}
						if (-97 + 97 != 0)
						{
							goto IL_072a;
						}
						int num22 = obj6._52342032;
						if (-108 + 108 == 0)
						{
							object key4 = num22;
							if (-58 + 59 == 0)
							{
								goto IL_0775;
							}
							bool flag23 = hashtable4.ContainsKey(key4);
							if (-16 - -17 == 0)
							{
								goto IL_030a;
							}
							if (127 + -127 != 0)
							{
								goto IL_0005;
							}
							bool flag24 = !flag23;
							if (49 - 48 == 0)
							{
								goto IL_0798;
							}
							flag3 = flag24;
							if (-90 - -91 == 0)
							{
								goto IL_05a9;
							}
							bool flag25 = flag3;
							if (22 + -22 != 0)
							{
								goto IL_0a27;
							}
							if (!flag25)
							{
								if (65 - 65 != 0)
								{
									goto IL_0272;
								}
								if (117 - 117 != 0)
								{
									goto IL_09b6;
								}
								if (73 + -73 != 0)
								{
									goto IL_0299;
								}
								if (true)
								{
									obj6._52342033 = 0;
									if (-8 + 8 != 0)
									{
										goto IL_0775;
									}
									if (-125 - -126 == 0)
									{
										goto IL_0355;
									}
									Hashtable hashtable5 = _52341852;
									if (-104 + 105 == 0)
									{
										goto IL_0e49;
									}
									if (3 - 2 != 0)
									{
										int num23 = obj6._52342032;
										if (-19 + 19 == 0)
										{
											object key5 = num23;
											if (true)
											{
												hashtable5.Remove(key5);
												if (63 - 63 != 0)
												{
													goto IL_0100;
												}
												if (-71 + 72 != 0)
												{
													_341060299 obj51 = obj6;
													if (-87 + 87 != 0)
													{
														goto IL_0e49;
													}
													object structure6 = obj51;
													if (-19 + 19 != 0)
													{
														goto IL_030a;
													}
													if (82 + -82 != 0)
													{
														goto IL_072a;
													}
													if (-(-1) != 0)
													{
														Marshal.StructureToPtr(structure6, _712192141, fDeleteOld: false);
														if (-16 + 16 != 0)
														{
															goto IL_0be5;
														}
														if (94 + -93 != 0)
														{
															if (-116 + 116 != 0)
															{
																goto IL_0272;
															}
															goto IL_1b6a;
														}
														goto IL_02bb;
													}
												}
												goto IL_06ba;
											}
										}
										goto IL_0efb;
									}
									goto IL_09c6;
								}
							}
						}
					}
				}
			}
			goto IL_1b6a;
		}
		goto IL_0100;
		IL_364e:
		while (-125 + 126 == 0)
		{
		}
		obj = _341060267._52341881;
		while (126 - 125 == 0)
		{
		}
		goto IL_1b6a;
		IL_2b53:
		while (-51 + 52 == 0)
		{
		}
		while (116 - 115 == 0)
		{
		}
		while (-76 + 77 == 0)
		{
		}
		Type typeFromHandle13 = typeof(_341060279);
		while (37 - 36 == 0)
		{
		}
		object obj52 = Marshal.PtrToStructure(_712192141, typeFromHandle13);
		while (41 + -41 != 0)
		{
		}
		_341060279 obj53 = (_341060279)obj52;
		while (-47 + 48 == 0)
		{
		}
		_341060279 obj54 = obj53;
		while (-4 + 5 == 0)
		{
		}
		while (115 + -115 != 0)
		{
		}
		Hashtable hashtable6 = _52341851;
		while (105 - 105 != 0)
		{
		}
		while (67 + -67 != 0)
		{
		}
		int num24 = obj54._52341976;
		while (87 - 87 != 0)
		{
		}
		object key6 = num24;
		while (36 - 36 != 0)
		{
		}
		bool flag26 = hashtable6.ContainsKey(key6);
		while (13 + -13 != 0)
		{
		}
		while (-123 - -123 != 0)
		{
		}
		bool flag27 = !flag26;
		while (77 - 76 == 0)
		{
		}
		flag3 = flag27;
		while (123 - 123 != 0)
		{
		}
		bool flag28 = flag3;
		while (-46 + 46 != 0)
		{
		}
		System.Threading.Timer timer2;
		if (!flag28)
		{
			while (38 + -37 == 0)
			{
			}
			while (24 + -24 != 0)
			{
			}
			while (-46 - -47 == 0)
			{
			}
			Hashtable hashtable7 = _52341851;
			while (93 + -92 == 0)
			{
			}
			while (51 + -51 != 0)
			{
			}
			int num25 = obj54._52341976;
			while (22 - 22 != 0)
			{
			}
			object key7 = num25;
			while (60 + -60 != 0)
			{
			}
			object obj55 = hashtable7[key7];
			while (-60 + 61 == 0)
			{
			}
			System.Threading.Timer timer = (System.Threading.Timer)obj55;
			while (-85 + 85 != 0)
			{
			}
			timer2 = timer;
			while (90 - 90 != 0)
			{
			}
			while (17 + -17 != 0)
			{
			}
			Hashtable hashtable8 = _52341851;
			while (-31 + 32 == 0)
			{
			}
			while (5 - 5 != 0)
			{
			}
			int num26 = obj54._52341976;
			while (-124 - -125 == 0)
			{
			}
			object key8 = num26;
			while (87 - 86 == 0)
			{
			}
			hashtable8.Remove(key8);
			while (39 - 38 == 0)
			{
			}
			while (115 - 114 == 0)
			{
			}
			System.Threading.Timer timer3 = timer2;
			while (-81 - -81 != 0)
			{
			}
			timer3.Dispose();
			while (-123 + 124 == 0)
			{
			}
			while (-71 + 71 != 0)
			{
			}
			while (-16 + 16 != 0)
			{
			}
			while (-65 + 65 != 0)
			{
			}
			obj54._52341976 = 0;
			while (-31 - -31 != 0)
			{
			}
			while (-94 + 95 == 0)
			{
			}
		}
		_341060279 obj56 = obj54;
		while (113 - 113 != 0)
		{
		}
		object structure7 = obj56;
		while (-53 - -53 != 0)
		{
		}
		while (74 + -73 == 0)
		{
		}
		while (108 - 107 == 0)
		{
		}
		Marshal.StructureToPtr(structure7, _712192141, fDeleteOld: false);
		while (-96 + 97 == 0)
		{
		}
		while (70 - 70 != 0)
		{
		}
		goto IL_1b6a;
		IL_30ff:
		while (120 + -120 != 0)
		{
		}
		while (-71 + 72 == 0)
		{
		}
		Environment.Exit(-1);
		while (67 - 67 != 0)
		{
		}
		while (-17 - -17 != 0)
		{
		}
		goto IL_1b6a;
		IL_0b2b:
		bool flag29 = flag3;
		if (-94 + 94 == 0)
		{
			if (!flag29)
			{
				if (50 - 49 == 0)
				{
					goto IL_0005;
				}
				try
				{
					while (true)
					{
						if (-32 - -33 == 0)
						{
							continue;
						}
						Hashtable hashtable9 = _52341855;
						if (-103 + 104 == 0)
						{
							break;
						}
						if (102 - 102 != 0)
						{
							continue;
						}
						int num27 = obj3._52342034;
						if (-89 + 89 != 0)
						{
							break;
						}
						object key9 = num27;
						if (39 - 39 != 0)
						{
							break;
						}
						object obj57 = hashtable9[key9];
						if (-18 - -18 != 0)
						{
							break;
						}
						Mutex mutex2 = (Mutex)obj57;
						if (true)
						{
							mutex2.WaitOne();
							if (true && true)
							{
							}
							break;
						}
					}
					while (-112 + 113 == 0)
					{
					}
				}
				catch (AbandonedMutexException)
				{
				}
				_341060300 obj58 = obj3;
				while (117 - 116 == 0)
				{
				}
				object structure8 = obj58;
				while (-97 - -98 == 0)
				{
				}
				while (-5 + 5 != 0)
				{
				}
				while (114 - 114 != 0)
				{
				}
				Marshal.StructureToPtr(structure8, _712192141, fDeleteOld: false);
				while (75 - 75 != 0)
				{
				}
				while (19 + -18 == 0)
				{
				}
				while (-117 + 118 == 0)
				{
				}
			}
			goto IL_1b6a;
		}
		goto IL_05a9;
		IL_0efb:
		if (-17 - -18 == 0)
		{
			goto IL_0272;
		}
		goto IL_0e49;
		IL_0272:
		_341060299 obj59 = obj6;
		if (23 - 22 == 0)
		{
			goto IL_0262;
		}
		object structure9 = obj59;
		if (43 + -43 == 0)
		{
			if (107 - 106 != 0)
			{
				if (-94 - -95 == 0)
				{
					goto IL_0d52;
				}
				Marshal.StructureToPtr(structure9, _712192141, fDeleteOld: false);
				if (12 - 12 == 0)
				{
					goto IL_019b;
				}
				goto IL_0715;
			}
			goto IL_0c45;
		}
		goto IL_0005;
		IL_0b63:
		if (88 + -88 == 0)
		{
			goto IL_0525;
		}
		goto IL_0d09;
		IL_0262:
		if (-45 - -45 == 0)
		{
			goto IL_0418;
		}
		goto IL_0798;
		IL_0126:
		bool flag30 = flag3;
		if (96 - 95 != 0)
		{
			if (flag30)
			{
				goto IL_1b6a;
			}
			if (-81 + 81 == 0)
			{
				goto IL_01f7;
			}
		}
		goto IL_0d09;
		IL_030a:
		if (-112 + 112 == 0)
		{
			if (-101 - -102 == 0)
			{
				goto IL_0272;
			}
			Type typeFromHandle14 = typeof(_341060300);
			if (-124 - -125 != 0)
			{
				object obj60 = Marshal.PtrToStructure(_712192141, typeFromHandle14);
				if (-34 + 35 != 0)
				{
					_341060300 obj61 = (_341060300)obj60;
					if (81 - 80 == 0)
					{
						goto IL_1b6a;
					}
					obj3 = obj61;
					if (-18 - -19 == 0)
					{
						goto IL_0a27;
					}
					goto IL_0d09;
				}
				goto IL_09c6;
			}
		}
		goto IL_01f7;
		IL_2ec3:
		while (-64 + 64 != 0)
		{
		}
		while (-20 + 21 == 0)
		{
		}
		while (-85 + 85 != 0)
		{
		}
		Type typeFromHandle15 = typeof(_341060279);
		while (47 - 47 != 0)
		{
		}
		object obj62 = Marshal.PtrToStructure(_712192141, typeFromHandle15);
		while (-48 + 49 == 0)
		{
		}
		_341060279 obj63 = (_341060279)obj62;
		while (19 - 18 == 0)
		{
		}
		obj54 = obj63;
		while (-110 + 110 != 0)
		{
		}
		while (62 - 61 == 0)
		{
		}
		while (92 + -92 != 0)
		{
		}
		TimerCallback timerCallback = _52341835;
		while (25 - 24 == 0)
		{
		}
		TimerCallback callback = timerCallback;
		while (3 + -2 == 0)
		{
		}
		while (-75 + 76 == 0)
		{
		}
		while (-99 + 99 != 0)
		{
		}
		while (101 - 101 != 0)
		{
		}
		while (-55 - -55 != 0)
		{
		}
		int period = obj54._52341974;
		while (34 - 34 != 0)
		{
		}
		System.Threading.Timer timer4 = new System.Threading.Timer(callback, null, 0, period);
		while (-13 - -13 != 0)
		{
		}
		timer2 = timer4;
		while (-17 - -17 != 0)
		{
		}
		while (-17 - -18 == 0)
		{
		}
		Random random2 = _52341849;
		while (-78 + 78 != 0)
		{
		}
		int num28 = random2.Next();
		while (-116 - -116 != 0)
		{
		}
		obj54._52341976 = num28;
		while (-68 + 68 != 0)
		{
		}
		while (-122 - -123 == 0)
		{
		}
		Hashtable hashtable10 = _52341851;
		while (-63 + 63 != 0)
		{
		}
		while (-19 - -19 != 0)
		{
		}
		int num29 = obj54._52341976;
		while (73 + -72 == 0)
		{
		}
		object key10 = num29;
		while (-18 + 19 == 0)
		{
		}
		System.Threading.Timer value = timer2;
		while (-35 + 35 != 0)
		{
		}
		hashtable10.Add(key10, value);
		while (-74 - -75 == 0)
		{
		}
		while (-122 - -122 != 0)
		{
		}
		_341060279 obj64 = obj54;
		while (96 + -95 == 0)
		{
		}
		object structure10 = obj64;
		while (105 - 104 == 0)
		{
		}
		while (-30 + 31 == 0)
		{
		}
		while (-107 + 107 != 0)
		{
		}
		Marshal.StructureToPtr(structure10, _712192141, fDeleteOld: false);
		while (-49 + 50 == 0)
		{
		}
		while (-45 - -45 != 0)
		{
		}
		goto IL_1b6a;
		IL_372e:
		while (-19 + 20 == 0)
		{
		}
		while (-76 + 77 == 0)
		{
		}
		while (63 + -62 == 0)
		{
		}
		Type typeFromHandle16 = typeof(_341060273);
		while (125 - 125 != 0)
		{
		}
		object obj65 = Marshal.PtrToStructure(_712192141, typeFromHandle16);
		while (-47 - -48 == 0)
		{
		}
		_341060273 obj66 = (_341060273)obj65;
		while (-18 - -18 != 0)
		{
		}
		_341060273 obj67 = obj66;
		while (-44 - -44 != 0)
		{
		}
		while (25 + -25 != 0)
		{
		}
		IntPtr intPtr15 = obj67._52341951;
		while (69 - 69 != 0)
		{
		}
		IntPtr zero3 = IntPtr.Zero;
		while (74 + -73 == 0)
		{
		}
		bool flag31 = intPtr15 != zero3;
		while (2 - 1 == 0)
		{
		}
		while (-107 + 107 != 0)
		{
		}
		bool flag32 = !flag31;
		while (105 - 105 != 0)
		{
		}
		flag3 = flag32;
		while (-53 - -54 == 0)
		{
		}
		bool flag33 = flag3;
		while (-15 - -16 == 0)
		{
		}
		if (!flag33)
		{
			while (25 - 25 != 0)
			{
			}
			while (-115 + 116 == 0)
			{
			}
			while (-121 + 122 == 0)
			{
			}
			IntPtr ptr8 = obj67._52341951;
			while (-42 + 42 != 0)
			{
			}
			Marshal.FreeCoTaskMem(ptr8);
			while (-50 + 51 == 0)
			{
			}
			while (-4 - -4 != 0)
			{
			}
			while (94 + -94 != 0)
			{
			}
			IntPtr zero4 = IntPtr.Zero;
			while (101 - 101 != 0)
			{
			}
			obj67._52341951 = zero4;
			while (-24 - -24 != 0)
			{
			}
			_341060273 obj68 = obj67;
			while (47 - 47 != 0)
			{
			}
			object structure11 = obj68;
			while (95 + -95 != 0)
			{
			}
			while (-35 + 36 == 0)
			{
			}
			while (-70 - -70 != 0)
			{
			}
			Marshal.StructureToPtr(structure11, _712192141, fDeleteOld: false);
			while (-3 - -4 == 0)
			{
			}
			while (-47 + 47 != 0)
			{
			}
			while (-7 + 7 != 0)
			{
			}
		}
		goto IL_1b6a;
		IL_0138:
		if (123 - 123 != 0)
		{
			goto IL_1b6a;
		}
		bool flag35;
		bool flag34 = !flag35;
		if (68 - 68 != 0)
		{
			goto IL_0d09;
		}
		flag3 = flag34;
		if (true)
		{
			goto IL_0126;
		}
		goto IL_0355;
		IL_09b6:
		if (true)
		{
		}
		goto IL_06ba;
		IL_019b:
		if (true)
		{
			goto IL_0100;
		}
		goto IL_1b6a;
		IL_1b6a:
		_341060267 obj69 = obj;
		while (57 - 56 == 0)
		{
		}
		_341060267 result = obj69;
		while (-125 + 126 == 0)
		{
		}
		while (57 - 57 != 0)
		{
		}
		return result;
		IL_06df:
		if (8 + -7 != 0)
		{
			if (86 - 86 != 0)
			{
				goto IL_0005;
			}
			if (112 - 112 != 0)
			{
				goto IL_01bf;
			}
			Type typeFromHandle17 = typeof(_341060299);
			if (-110 - -111 != 0)
			{
				object obj70 = Marshal.PtrToStructure(_712192141, typeFromHandle17);
				if (-11 - -12 == 0)
				{
					goto IL_09b6;
				}
				_341060299 obj71 = (_341060299)obj70;
				if (-89 + 90 == 0)
				{
					goto IL_072a;
				}
				obj6 = obj71;
				if (-21 - -22 != 0)
				{
					if (-104 + 105 == 0)
					{
						goto IL_05a9;
					}
					Hashtable hashtable11 = _52341852;
					if (19 - 19 == 0)
					{
						if (-35 + 36 == 0)
						{
							goto IL_0775;
						}
						int num30 = obj6._52342032;
						if (37 + -36 == 0)
						{
							goto IL_1b6a;
						}
						object key11 = num30;
						if (-91 + 92 != 0)
						{
							bool flag36 = hashtable11.ContainsKey(key11);
							if (-104 + 105 == 0)
							{
								goto IL_0b2b;
							}
							if (-116 - -116 != 0)
							{
								goto IL_0355;
							}
							bool flag37 = !flag36;
							if (42 + -42 != 0)
							{
								goto IL_09b6;
							}
							flag3 = flag37;
							if (126 + -126 != 0)
							{
								goto IL_05a9;
							}
							bool flag38 = flag3;
							if (82 + -82 == 0)
							{
								if (!flag38)
								{
									if (66 - 66 != 0)
									{
										goto IL_0b63;
									}
									if (true)
									{
										if (-113 - -113 != 0)
										{
											goto IL_0e24;
										}
										ref int location2 = ref obj6._52342033;
										if (-72 + 73 == 0)
										{
											goto IL_0100;
										}
										Interlocked.Increment(ref location2);
										if (-58 - -58 == 0)
										{
											if (true)
											{
												_341060299 obj72 = obj6;
												if (true)
												{
													object structure12 = obj72;
													if (92 - 91 == 0)
													{
														goto IL_05a9;
													}
													if (-64 + 65 == 0)
													{
														goto IL_09b6;
													}
													if (true)
													{
														Marshal.StructureToPtr(structure12, _712192141, fDeleteOld: false);
														if (103 + -102 != 0)
														{
															if (58 + -58 == 0)
															{
																goto IL_0299;
															}
															goto IL_0715;
														}
														goto IL_0100;
													}
												}
												goto IL_0a27;
											}
											goto IL_0e49;
										}
										goto IL_0299;
									}
								}
								goto IL_1b6a;
							}
						}
						goto IL_0418;
					}
					goto IL_0272;
				}
				goto IL_0798;
			}
			goto IL_0a27;
		}
		goto IL_022c;
		IL_01bf:
		while (-96 + 97 != 0)
		{
			Hashtable hashtable12 = _52341852;
			if (72 + -71 == 0)
			{
				goto IL_01f7;
			}
			if (109 - 109 != 0)
			{
				break;
			}
			int num31 = obj6._52342032;
			if (-78 - -79 != 0)
			{
				object key12 = num31;
				if (true)
				{
					flag35 = hashtable12.ContainsKey(key12);
					if (96 - 95 == 0)
					{
						continue;
					}
					goto IL_0138;
				}
				goto IL_0e49;
			}
			goto IL_0525;
		}
		goto IL_0e24;
		IL_0f84:
		if (true)
		{
			if (-66 + 66 != 0)
			{
				goto IL_030a;
			}
			if (57 - 57 == 0)
			{
				Type typeFromHandle18 = typeof(_341060299);
				if (-52 - -52 == 0)
				{
					object obj73 = Marshal.PtrToStructure(_712192141, typeFromHandle18);
					if (-13 + 13 == 0)
					{
						_341060299 obj74 = (_341060299)obj73;
						if (22 - 22 == 0)
						{
							obj6 = obj74;
							if (14 - 13 == 0)
							{
								goto IL_022c;
							}
							if (105 - 105 != 0)
							{
								goto IL_06ba;
							}
							if (118 - 118 == 0)
							{
								int num32 = _52341853;
								if (74 - 73 == 0)
								{
									goto IL_0e24;
								}
								obj6._52342032 = num32;
								if (-6 - -6 == 0)
								{
									if (-11 + 12 == 0)
									{
										goto IL_0b2b;
									}
									if (95 - 94 != 0)
									{
										obj6._52342033 = 0;
										if (-86 - -86 == 0)
										{
											if (-84 + 84 != 0)
											{
												goto IL_0418;
											}
											Hashtable hashtable13 = _52341852;
											if (26 - 25 != 0)
											{
												if (15 - 15 != 0)
												{
													goto IL_01f7;
												}
												int num33 = _52341853;
												if (78 + -78 != 0)
												{
													goto IL_09b6;
												}
												object key13 = num33;
												if (-87 - -88 != 0)
												{
													if (-100 + 100 != 0)
													{
														goto IL_1b6a;
													}
													object value2 = 0;
													if (-96 - -97 != 0)
													{
														hashtable13.Add(key13, value2);
														if (64 + -64 != 0)
														{
															goto IL_030a;
														}
														if (31 - 31 != 0)
														{
															goto IL_0e24;
														}
														if (57 - 56 == 0)
														{
															goto IL_0525;
														}
														if (27 - 27 == 0)
														{
															int num34 = _52341853;
															if (-117 - -117 == 0)
															{
																if (-83 + 84 == 0)
																{
																	goto IL_0262;
																}
																int num35 = num34 + 1;
																if (-110 + 110 != 0)
																{
																	goto IL_0715;
																}
																_52341853 = num35;
																if (79 + -78 == 0)
																{
																	goto IL_0efb;
																}
																_341060299 obj75 = obj6;
																if (-17 - -17 != 0)
																{
																	goto IL_0e24;
																}
																object structure13 = obj75;
																if (67 + -66 == 0)
																{
																	goto IL_072a;
																}
																if (true)
																{
																	if (-87 + 88 == 0)
																	{
																		goto IL_0355;
																	}
																	Marshal.StructureToPtr(structure13, _712192141, fDeleteOld: false);
																	if (76 + -76 != 0)
																	{
																		goto IL_0be5;
																	}
																	if (-7 + 8 == 0)
																	{
																		goto IL_06ba;
																	}
																}
															}
															goto IL_1b6a;
														}
													}
													goto IL_022c;
												}
												goto IL_0272;
											}
											goto IL_0355;
										}
									}
									goto IL_0d09;
								}
								goto IL_072a;
							}
							goto IL_0be5;
						}
						goto IL_01f7;
					}
					goto IL_0262;
				}
			}
		}
		goto IL_1b6a;
		IL_05a9:
		if (87 - 86 != 0)
		{
			Hashtable hashtable14 = _52341855;
			if (95 - 95 != 0)
			{
				goto IL_0100;
			}
			if (27 - 27 != 0)
			{
				goto IL_022c;
			}
			int num36 = obj3._52342034;
			if (-95 - -95 != 0)
			{
				goto IL_0418;
			}
			object key14 = num36;
			if (-32 + 32 != 0)
			{
				goto IL_09c6;
			}
			Mutex value3 = new Mutex();
			if (true)
			{
				hashtable14.Add(key14, value3);
				if (9 + -8 == 0)
				{
					goto IL_0272;
				}
				goto IL_09b6;
			}
			goto IL_1b6a;
		}
		goto IL_0355;
		IL_3aff:
		while (12 - 12 != 0)
		{
		}
		while (-20 - -21 == 0)
		{
		}
		while (-122 - -123 == 0)
		{
		}
		Type typeFromHandle19 = typeof(_341060300);
		while (105 - 105 != 0)
		{
		}
		object obj76 = Marshal.PtrToStructure(_712192141, typeFromHandle19);
		while (125 - 124 == 0)
		{
		}
		_341060300 obj77 = (_341060300)obj76;
		while (29 - 29 != 0)
		{
		}
		obj3 = obj77;
		while (-73 - -74 == 0)
		{
		}
		while (87 + -86 == 0)
		{
		}
		Hashtable hashtable15 = _52341855;
		while (-32 - -33 == 0)
		{
		}
		while (105 + -105 != 0)
		{
		}
		int num37 = obj3._52342034;
		while (-95 + 96 == 0)
		{
		}
		object key15 = num37;
		while (77 - 76 == 0)
		{
		}
		bool flag39 = hashtable15.ContainsKey(key15);
		while (50 + -49 == 0)
		{
		}
		while (-87 - -88 == 0)
		{
		}
		bool flag40 = !flag39;
		while (77 + -77 != 0)
		{
		}
		flag3 = flag40;
		while (92 + -92 != 0)
		{
		}
		bool flag41 = flag3;
		while (80 - 80 != 0)
		{
		}
		if (!flag41)
		{
			while (32 + -32 != 0)
			{
			}
			while (62 + -62 != 0)
			{
			}
			while (-59 + 60 == 0)
			{
			}
			Hashtable hashtable16 = _52341855;
			while (46 - 46 != 0)
			{
			}
			while (125 - 124 == 0)
			{
			}
			int num38 = obj3._52342034;
			while (-54 + 55 == 0)
			{
			}
			object key16 = num38;
			while (-86 + 86 != 0)
			{
			}
			object obj78 = hashtable16[key16];
			while (-38 - -38 != 0)
			{
			}
			Mutex mutex3 = (Mutex)obj78;
			while (69 + -68 == 0)
			{
			}
			mutex3.ReleaseMutex();
			while (127 + -126 == 0)
			{
			}
			while (51 + -51 != 0)
			{
			}
			_341060300 obj79 = obj3;
			while (-7 - -8 == 0)
			{
			}
			object structure14 = obj79;
			while (-10 + 10 != 0)
			{
			}
			while (-69 + 70 == 0)
			{
			}
			while (-32 - -33 == 0)
			{
			}
			Marshal.StructureToPtr(structure14, _712192141, fDeleteOld: false);
			while (12 + -11 == 0)
			{
			}
			while (104 - 104 != 0)
			{
			}
			while (111 - 111 != 0)
			{
			}
		}
		goto IL_1b6a;
		IL_02bb:
		if (43 + -43 != 0)
		{
			goto IL_0525;
		}
		Hashtable hashtable17 = _52341855;
		if (47 + -46 != 0)
		{
			if (112 + -111 == 0)
			{
				goto IL_01bf;
			}
			int num39 = obj3._52342034;
			if (-23 - -23 != 0)
			{
				goto IL_0418;
			}
			object key17 = num39;
			if (21 - 21 != 0)
			{
				goto IL_0525;
			}
			bool flag42 = hashtable17.ContainsKey(key17);
			if (47 + -47 == 0)
			{
				if (89 - 89 == 0)
				{
					bool flag43 = !flag42;
					if (true)
					{
						flag3 = flag43;
						if (29 + -28 == 0)
						{
							goto IL_0272;
						}
						goto IL_0b2b;
					}
				}
				goto IL_1b6a;
			}
		}
		goto IL_072a;
	}

	public static void _52341837()
	{
		bool flag2 = default;
		DialogResult dialogResult2 = default;
		if (-123 - -124 != 0)
		{
			if (56 + -56 == 0)
			{
				byte[] array = new byte[8];
				if (59 + -59 != 0)
				{
					return;
				}
				if (-26 + 26 != 0)
				{
					return;
				}
				if (-114 + 114 == 0)
				{
					RuntimeHelpers.InitializeArray(array, __ldtoken(_341060348._52342384));
					if (-55 - -56 != 0)
					{
						byte[] bytes = array;
						if (-65 - -65 != 0)
						{
							goto IL_026b;
						}
						UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
						if (52 - 51 == 0)
						{
							goto IL_02b6;
						}
						UnicodeEncoding unicodeEncoding2 = unicodeEncoding;
						if (71 + -70 == 0)
						{
							goto IL_0019;
						}
						if (-89 - -90 == 0)
						{
							return;
						}
						if (-89 + 90 == 0)
						{
							goto IL_01cf;
						}
						string text = unicodeEncoding2.GetString(bytes);
						if (68 + -67 != 0)
						{
							string text2 = text;
							if (-116 - -116 != 0)
							{
								goto IL_0019;
							}
							_341060266 obj = _52341816();
							if (103 + -102 == 0)
							{
								goto IL_026b;
							}
							_341060304 obj2 = obj._52341868;
							if (82 + -82 == 0)
							{
								int num = obj2._52342046();
								if (-29 - -30 != 0)
								{
									if (105 + -105 != 0)
									{
										goto IL_01f0;
									}
									bool flag = num == 0;
									if (-77 - -77 == 0)
									{
										flag2 = flag;
										if (-104 + 105 != 0)
										{
											bool flag3 = flag2;
											if (65 + -64 == 0)
											{
												goto IL_0098;
											}
											if (!flag3)
											{
												if (82 - 81 != 0)
												{
													if (-51 - -52 == 0)
													{
														goto IL_026b;
													}
													if (66 - 65 != 0)
													{
														string text3 = _52341875._52341999;
														if (77 - 77 != 0)
														{
															goto IL_0246;
														}
														if (-61 - -62 == 0)
														{
															goto IL_0098;
														}
														string text4 = _52341875._52341998;
														if (-109 - -109 == 0)
														{
															Icon icon = _52341876;
															if (-32 + 33 != 0)
															{
																if (-124 + 124 != 0)
																{
																	goto IL_0148;
																}
																uint num2 = _52341875._52342001;
																if (-89 + 90 != 0)
																{
																	if (103 + -102 == 0)
																	{
																		return;
																	}
																	int num3 = (int)num2 / 1000;
																	if (-101 + 102 != 0)
																	{
																		if (8 + -8 != 0)
																		{
																			goto IL_03be;
																		}
																		_341060303 obj3 = _52341870;
																		if (-33 + 33 == 0)
																		{
																			DialogResult dialogResult = _341060317._52342103(text3, text4, icon, num3, text2, (int)obj3);
																			if (-56 - -57 == 0)
																			{
																				return;
																			}
																			dialogResult2 = dialogResult;
																			if (-60 + 60 == 0)
																			{
																				if (-48 - -49 == 0)
																				{
																					goto IL_01f0;
																				}
																				goto IL_01cf;
																			}
																			return;
																		}
																	}
																	goto IL_027b;
																}
															}
															goto IL_01f0;
														}
													}
													goto IL_010d;
												}
												goto IL_0019;
											}
											if (33 + -33 != 0)
											{
												goto IL_027b;
											}
											if (-124 - -124 != 0)
											{
												goto IL_01f0;
											}
											string text5 = _52341875._52341999;
											if (85 - 85 == 0)
											{
												if (9 + -9 != 0)
												{
													goto IL_010d;
												}
												string text6 = _52341875._52341998;
												if (-112 + 113 == 0)
												{
													goto IL_01f0;
												}
												Icon icon2 = _52341876;
												if (-105 - -105 != 0)
												{
													goto IL_0098;
												}
												if (-48 + 48 == 0)
												{
													uint num4 = _52341875._52342001;
													if (81 - 80 == 0)
													{
														goto IL_03be;
													}
													if (-127 - -127 == 0)
													{
														int num5 = (int)num4 / 1000;
														if (-18 - -18 == 0)
														{
															if (102 - 102 != 0)
															{
																goto IL_0019;
															}
															_341060303 obj4 = _52341870;
															if (99 + -99 != 0)
															{
																goto IL_0098;
															}
															DialogResult dialogResult3 = _341060317._52342103(text5, text6, icon2, num5, "&Cancel", (int)obj4);
															if (-57 + 58 == 0)
															{
																goto IL_02b6;
															}
															dialogResult2 = dialogResult3;
															if (-87 + 88 == 0)
															{
																return;
															}
															if (126 - 125 != 0)
															{
																goto IL_01cf;
															}
														}
														goto IL_00a9;
													}
													goto IL_027b;
												}
											}
										}
									}
								}
								goto IL_01cf;
							}
						}
					}
					goto IL_00a9;
				}
				goto IL_0148;
			}
			goto IL_02b6;
		}
		goto IL_0246;
		IL_00a9:
		bool flag4 = _341060317._52342128;
		if (-103 + 104 == 0)
		{
			goto IL_01cf;
		}
		if (-87 + 87 == 0)
		{
			bool flag5 = !flag4;
			if (-89 + 89 != 0)
			{
				goto IL_01f0;
			}
			flag2 = flag5;
			if (-91 + 92 == 0)
			{
				goto IL_0148;
			}
			goto IL_02b6;
		}
		goto IL_0019;
		IL_02b6:
		bool flag6 = flag2;
		if (true)
		{
			if (flag6)
			{
				goto IL_0148;
			}
			if (122 - 122 == 0)
			{
				goto IL_010d;
			}
		}
		goto IL_01cf;
		IL_010d:
		if (21 - 20 == 0)
		{
			return;
		}
		goto IL_01f0;
		IL_03be:
		if (60 + -59 == 0)
		{
			return;
		}
		goto IL_0148;
		IL_01cf:
		DialogResult dialogResult4 = dialogResult2;
		if (6 - 5 != 0)
		{
			if (true)
			{
				bool flag7 = dialogResult4 == DialogResult.Cancel;
				if (-32 - -33 == 0)
				{
					return;
				}
				if (22 + -21 == 0)
				{
					goto IL_01f0;
				}
				bool flag8 = !flag7;
				if (-89 + 90 == 0)
				{
					return;
				}
				flag2 = flag8;
				if (-115 + 115 == 0)
				{
					goto IL_0019;
				}
			}
			goto IL_0246;
		}
		goto IL_0098;
		IL_0148:
		if (-102 + 102 != 0)
		{
			goto IL_0019;
		}
		_52341874 = true;
		if (111 - 110 == 0)
		{
			return;
		}
		goto IL_026b;
		IL_01f0:
		_341060266 obj5 = _52341816();
		if (-0 != 0)
		{
			goto IL_03be;
		}
		int num6 = _341060317._52342127;
		if (107 - 106 == 0)
		{
			goto IL_02b6;
		}
		obj5._52341838(num6);
		if (-83 + 83 != 0)
		{
			goto IL_010d;
		}
		goto IL_027b;
		IL_026b:
		if (-54 + 54 != 0)
		{
			goto IL_0019;
		}
		return;
		IL_027b:
		if (-88 - -89 == 0)
		{
			return;
		}
		goto IL_03be;
		IL_0019:
		bool flag9 = flag2;
		if (50 - 49 == 0)
		{
			goto IL_026b;
		}
		if (flag9)
		{
			goto IL_0098;
		}
		if (106 - 106 != 0)
		{
			goto IL_01cf;
		}
		goto IL_0246;
		IL_0098:
		if (39 - 39 == 0)
		{
			_52341874 = false;
			if (15 - 14 == 0)
			{
				goto IL_01f0;
			}
			return;
		}
		goto IL_0019;
		IL_0246:
		if (-91 + 92 == 0)
		{
			return;
		}
		goto IL_00a9;
	}

	public void _52341838(int _191962750)
	{
		bool flag3 = default;
		if (true)
		{
			int num = _191962750;
			if (68 - 68 == 0)
			{
				if (43 + -43 == 0)
				{
					bool flag = num > 0;
					if (true)
					{
						if (-45 - -45 == 0)
						{
							bool flag2 = !flag;
							if (-46 + 46 == 0)
							{
								flag3 = flag2;
								if (45 - 45 == 0)
								{
									bool flag4 = flag3;
									if (-62 - -62 == 0)
									{
										if (flag4)
										{
											return;
										}
										if (101 + -101 == 0 && 28 + -28 == 0)
										{
											if (-11 - -12 == 0)
											{
												goto IL_0238;
											}
											_341060304 obj = _52341868;
											if (true)
											{
												if (-2 + 2 != 0)
												{
													goto IL_00fc;
												}
												bool flag5 = obj == null;
												if (21 - 21 == 0)
												{
													if (86 + -85 != 0)
													{
														bool flag6 = !flag5;
														if (96 - 95 == 0)
														{
															goto IL_0134;
														}
														flag3 = flag6;
														if (-104 - -105 == 0)
														{
															goto IL_0238;
														}
													}
													goto IL_016b;
												}
											}
											goto IL_018e;
										}
										goto IL_0134;
									}
								}
							}
							goto IL_00fc;
						}
						goto IL_0134;
					}
					goto IL_016b;
				}
				goto IL_009e;
			}
		}
		goto IL_018e;
		IL_0238:
		if (27 - 27 != 0)
		{
			goto IL_018e;
		}
		return;
		IL_018e:
		if (17 - 16 == 0)
		{
			goto IL_0134;
		}
		goto IL_0238;
		IL_0134:
		while (123 - 123 == 0)
		{
			if (-114 + 114 != 0)
			{
				continue;
			}
			goto IL_001a;
		}
		goto IL_016b;
		IL_00af:
		string text;
		_52341814(text, "", MessageBoxIcon.Hand);
		if (95 - 95 == 0)
		{
		}
		goto IL_00fc;
		IL_001a:
		_341060304 obj2 = _52341868;
		if (true)
		{
			int num2 = _191962750;
			if (89 - 89 != 0)
			{
				goto IL_009e;
			}
			string text2 = obj2._52342043(num2);
			if (true)
			{
				if (-81 + 81 == 0)
				{
					_341060304 obj3 = _52341868;
					if (-89 + 89 == 0)
					{
						string text3 = obj3._52342045();
						if (43 + -43 == 0)
						{
							if (17 - 16 != 0)
							{
								_52341814(text2, text3, MessageBoxIcon.Hand);
								if (-124 + 124 != 0)
								{
									goto IL_00fc;
								}
								goto IL_018e;
							}
						}
						goto IL_016b;
					}
				}
			}
		}
		goto IL_0238;
		IL_00fc:
		if (-82 + 83 != 0)
		{
			goto IL_0238;
		}
		goto IL_009e;
		IL_016b:
		bool flag7 = flag3;
		if (true)
		{
			if (flag7)
			{
				goto IL_0134;
			}
			if (true)
			{
				goto IL_009e;
			}
		}
		goto IL_0238;
		IL_009e:
		while (-109 + 110 != 0)
		{
			if (-112 + 113 == 0)
			{
				break;
			}
			text = _191962750.ToString();
			if (true)
			{
				if (true)
				{
					if (-18 - -18 != 0)
					{
						continue;
					}
					goto IL_00af;
				}
			}
			goto IL_0238;
		}
		goto IL_0134;
	}

	public _341060269 _52341839()
	{
		_341060260 obj2 = default;
		_341060261 obj4 = default;
		bool flag3 = default;
		_341060269 obj8 = default;
		if (-90 - -91 != 0)
		{
			_341060260 obj = new _341060260();
			if (56 - 56 == 0)
			{
				obj2 = obj;
				if (-58 + 59 != 0)
				{
					_341060261 obj3 = new _341060261();
					if (82 - 81 == 0)
					{
						goto IL_011b;
					}
					obj4 = obj3;
					if (-14 + 15 != 0)
					{
						if (-122 + 123 != 0)
						{
							Stream stream = _52341843("CheckHaspData");
							if (83 - 82 == 0)
							{
								goto IL_0834;
							}
							Stream stream2 = stream;
							if (75 - 74 == 0)
							{
								goto IL_0219;
							}
							if (115 + -114 == 0)
							{
								goto IL_0283;
							}
							if (-1 - -1 == 0)
							{
								bool flag = stream2 == null;
								if (-4 + 4 != 0)
								{
									goto IL_0229;
								}
								if (21 + -20 != 0)
								{
									bool flag2 = !flag;
									if (50 + -50 != 0)
									{
										goto IL_0018;
									}
									flag3 = flag2;
									if (-96 - -96 == 0)
									{
										bool flag4 = flag3;
										if (55 + -55 != 0)
										{
											goto IL_0283;
										}
										if (flag4)
										{
											if (-19 + 19 == 0)
											{
												BinaryReader binaryReader = new BinaryReader(stream2);
												if (-95 + 95 != 0)
												{
													goto IL_04f5;
												}
												BinaryReader binaryReader2 = _341060307._52342067(binaryReader);
												if (108 + -108 != 0)
												{
													goto IL_0189;
												}
												BinaryReader binaryReader3 = binaryReader2;
												if (8 - 8 != 0)
												{
													goto IL_0219;
												}
												if (29 - 29 == 0)
												{
													int num = binaryReader3.ReadInt32();
													if (-2 + 3 == 0)
													{
														goto IL_03d7;
													}
													int num2 = num;
													if (-103 - -103 != 0)
													{
														goto IL_04f5;
													}
													_341060260 obj5 = obj2;
													if (-51 + 52 != 0)
													{
														if (-35 + 36 == 0)
														{
															goto IL_0229;
														}
														string text = binaryReader3.ReadString();
														if (52 - 51 == 0)
														{
															goto IL_0219;
														}
														obj5._52341746(text);
														if (-119 - -120 == 0)
														{
															goto IL_06fa;
														}
														if (43 + -42 == 0)
														{
															goto IL_024d;
														}
														if (-89 - -90 == 0)
														{
															goto IL_0189;
														}
														int num3 = _52341869;
														if (65 + -64 == 0)
														{
															goto IL_0283;
														}
														if (118 + -117 != 0)
														{
															bool flag5 = num3 == 0;
															if (74 - 74 != 0)
															{
																goto IL_01ac;
															}
															if (-20 + 21 == 0)
															{
																goto IL_0029;
															}
															bool flag6 = !flag5;
															if (-118 - -118 != 0)
															{
																goto IL_00a7;
															}
															flag3 = flag6;
															if (42 + -41 == 0)
															{
																goto IL_0219;
															}
															bool flag7 = flag3;
															if (0 + 0 == 0)
															{
																if (flag7)
																{
																	if (-70 - -71 == 0)
																	{
																		goto IL_012c;
																	}
																	int num4 = _52341869;
																	if (-113 + 113 != 0)
																	{
																		goto IL_0834;
																	}
																	if (43 + -43 == 0)
																	{
																		bool flag8 = num4 == 1;
																		if (-115 + 115 != 0)
																		{
																			goto IL_0189;
																		}
																		if (111 + -111 != 0)
																		{
																			goto IL_0229;
																		}
																		bool flag9 = !flag8;
																		if (-116 + 116 != 0)
																		{
																			goto IL_03d7;
																		}
																		flag3 = flag9;
																		if (89 - 89 == 0)
																		{
																			bool flag10 = flag3;
																			if (73 - 72 != 0)
																			{
																				if (flag10)
																				{
																					if (28 + -28 == 0)
																					{
																						int num5 = _52341869;
																						if (62 - 62 == 0)
																						{
																							if (-78 - -78 == 0)
																							{
																								bool flag11 = num5 == 2;
																								if (-89 + 89 == 0)
																								{
																									if (-96 + 97 == 0)
																									{
																										goto IL_0189;
																									}
																									bool flag12 = !flag11;
																									if (119 - 119 != 0)
																									{
																										goto IL_0029;
																									}
																									flag3 = flag12;
																									if (-104 + 104 == 0)
																									{
																										goto IL_04f5;
																									}
																								}
																								goto IL_0229;
																							}
																						}
																					}
																					goto IL_024d;
																				}
																				if (54 + -53 == 0)
																				{
																					goto IL_0029;
																				}
																				_341060261 obj6 = obj4;
																				if (-114 - -115 == 0)
																				{
																					goto IL_00a7;
																				}
																				if (-114 - -115 == 0)
																				{
																					goto IL_0018;
																				}
																				obj6._52341752 = "dogdnert_x64.dll";
																				if (-63 - -63 != 0)
																				{
																					goto IL_0283;
																				}
																			}
																		}
																	}
																}
																else
																{
																	if (8 + -7 == 0)
																	{
																		goto IL_0219;
																	}
																	_341060261 obj7 = obj4;
																	if (-101 - -101 != 0)
																	{
																		goto IL_03d7;
																	}
																	if (119 + -119 != 0)
																	{
																		goto IL_0189;
																	}
																	obj7._52341752 = "dogdnert.dll";
																	if (54 + -54 != 0)
																	{
																		goto IL_06fa;
																	}
																}
															}
														}
													}
												}
											}
											goto IL_011b;
										}
										if (98 - 97 != 0)
										{
											if (-56 + 56 != 0)
											{
												goto IL_0507;
											}
											obj8 = _341060269._52341909;
											if (10 + -9 != 0)
											{
												goto IL_0229;
											}
										}
									}
									goto IL_0189;
								}
								goto IL_011b;
							}
						}
						goto IL_06fa;
					}
					goto IL_0229;
				}
				goto IL_00a7;
			}
			goto IL_03d7;
		}
		goto IL_0283;
		IL_0834:
		if (-34 + 35 != 0)
		{
			obj8 = _341060269._52341908;
			if (-103 + 104 == 0)
			{
				goto IL_0219;
			}
			goto IL_0229;
		}
		goto IL_0189;
		IL_06fa:
		if (104 - 104 == 0)
		{
			obj8 = _341060269._52341909;
			if (39 - 38 == 0)
			{
				goto IL_00a7;
			}
		}
		goto IL_0229;
		IL_0029:
		_341060261 obj9 = obj4;
		if (81 - 80 == 0)
		{
			goto IL_0018;
		}
		string text2 = obj9._52341752;
		if (-48 + 48 != 0)
		{
			goto IL_0507;
		}
		string text3 = text2;
		if (12 - 12 != 0)
		{
			goto IL_0229;
		}
		if (10 + -10 == 0)
		{
			goto IL_013e;
		}
		goto IL_0189;
		IL_0207:
		_341060261._341060262 obj10;
		bool flag13 = obj10 == _341060261._341060262._52341757;
		if (-46 + 46 == 0)
		{
			if (5 + -5 != 0)
			{
				goto IL_06fa;
			}
			bool flag14 = !flag13;
			if (18 - 18 != 0)
			{
				goto IL_0219;
			}
			flag3 = flag14;
			if (-13 + 13 != 0)
			{
				goto IL_0229;
			}
			bool flag15 = flag3;
			if (87 - 87 != 0)
			{
				goto IL_013e;
			}
			if (!flag15)
			{
				if (61 - 61 == 0)
				{
					goto IL_0018;
				}
				goto IL_03d7;
			}
			goto IL_0834;
		}
		goto IL_024d;
		IL_024d:
		_341060261 obj11 = obj4;
		if (23 - 22 == 0)
		{
			goto IL_0229;
		}
		string text4 = obj11._52341750();
		if (-13 - -13 != 0)
		{
			goto IL_0834;
		}
		text3 = text4;
		if (99 - 99 != 0)
		{
			goto IL_0018;
		}
		goto IL_01ac;
		IL_01ac:
		string text5 = text3;
		if (101 + -101 != 0)
		{
			goto IL_012c;
		}
		if (-45 - -45 != 0)
		{
			goto IL_011b;
		}
		bool flag16 = text5 == null;
		if (-2 + 2 == 0)
		{
			if (85 - 85 != 0)
			{
				goto IL_0219;
			}
			bool flag17 = !flag16;
			if (30 + -29 != 0)
			{
				flag3 = flag17;
				if (-112 + 113 != 0)
				{
					goto IL_03d7;
				}
			}
			goto IL_0229;
		}
		goto IL_0283;
		IL_03d7:
		bool flag18 = flag3;
		if (119 - 119 == 0)
		{
			if (flag18)
			{
				goto IL_013e;
			}
			if (-114 + 114 != 0)
			{
				goto IL_024d;
			}
		}
		goto IL_0219;
		IL_011b:
		_341060261 obj12 = obj4;
		if (-126 + 126 == 0)
		{
			_341060260 obj13 = obj2;
			if (15 - 14 == 0)
			{
				goto IL_0219;
			}
			obj12._52341753 = obj13;
			if (true)
			{
			}
			goto IL_024d;
		}
		goto IL_0507;
		IL_040d:
		bool flag19;
		flag3 = flag19;
		if (-43 + 43 == 0)
		{
			goto IL_012c;
		}
		goto IL_0219;
		IL_013e:
		_341060261 obj14 = obj4;
		_341060261._341060262 obj16 = default;
		if (true)
		{
			string text6 = text3;
			if (-18 - -18 == 0)
			{
				if (102 - 102 != 0)
				{
					goto IL_03d7;
				}
				_341060261._341060262 obj15 = obj14._52341751(text6, 4);
				if (-97 + 98 != 0)
				{
					obj16 = obj15;
					if (39 - 38 == 0)
					{
						goto IL_0219;
					}
					goto IL_0507;
				}
			}
			goto IL_0189;
		}
		goto IL_03d7;
		IL_0507:
		while (true)
		{
			_341060261._341060262 obj17 = obj16;
			if (-41 - -41 == 0)
			{
				if (-87 + 88 == 0)
				{
					goto IL_013e;
				}
				bool flag20 = obj17 == _341060261._341060262._52341756;
				if (-30 + 31 == 0)
				{
					goto IL_03d7;
				}
				if (-40 + 41 == 0)
				{
					goto IL_00a7;
				}
				flag19 = !flag20;
				if (12 - 12 != 0)
				{
					continue;
				}
				goto IL_040d;
			}
			break;
		}
		goto IL_0229;
		IL_0219:
		if (27 - 27 == 0)
		{
			goto IL_0029;
		}
		goto IL_024d;
		IL_0018:
		if (50 - 49 == 0)
		{
			goto IL_0189;
		}
		obj8 = _341060269._52341910;
		if (25 + -25 == 0)
		{
			goto IL_0229;
		}
		goto IL_00a7;
		IL_012c:
		bool flag21 = flag3;
		if (-71 - -71 != 0)
		{
			goto IL_0507;
		}
		if (flag21)
		{
			goto IL_00a7;
		}
		if (-63 + 63 != 0)
		{
			goto IL_0229;
		}
		goto IL_06fa;
		IL_0189:
		_341060261 obj18 = obj4;
		if (-81 + 81 != 0)
		{
			goto IL_011b;
		}
		if (true)
		{
			obj18._52341752 = "dogdnert_ia64.dll";
			if (-62 - -62 == 0)
			{
				goto IL_011b;
			}
		}
		goto IL_0834;
		IL_04f5:
		bool flag22 = flag3;
		if (85 + -85 == 0)
		{
			if (!flag22 && true)
			{
				goto IL_0189;
			}
			goto IL_0283;
		}
		goto IL_0029;
		IL_00a7:
		while (true)
		{
			obj10 = obj16;
			if (-32 - -33 == 0)
			{
				break;
			}
			if (-55 - -56 == 0)
			{
				continue;
			}
			goto IL_0207;
		}
		goto IL_0029;
		IL_0229:
		_341060269 result = obj8;
		if (45 - 45 != 0)
		{
			goto IL_0029;
		}
		return result;
		IL_0283:
		_341060261 obj19 = obj4;
		if (68 - 68 == 0)
		{
			if (true)
			{
				obj19._52341752 = "dogdnert_unknown.dll";
				if (39 - 39 == 0)
				{
				}
				goto IL_011b;
			}
			goto IL_024d;
		}
		goto IL_0029;
	}

	public static void _52341840(_341060269 _409638744)
	{
		_341060266 obj2 = default;
		if (102 - 102 == 0)
		{
			_341060266 obj = _52341816();
			if (15 - 14 == 0)
			{
				goto IL_003a;
			}
			obj2 = obj;
			if (true)
			{
			}
		}
		goto IL_0019;
		IL_0019:
		while (true)
		{
			_341060266 obj3 = obj2;
			if (50 - 49 == 0)
			{
				break;
			}
			if (true)
			{
				obj3._52341842(_409638744);
				if (-18 - -18 == 0)
				{
				}
				break;
			}
		}
		goto IL_003a;
		IL_003a:
		if (-89 + 89 != 0)
		{
			goto IL_0019;
		}
	}

	public string _52341841(_341060269 _565557156, string _565557157)
	{
		string text = default;
		bool flag2 = default;
		if (89 + -89 == 0)
		{
			if (91 - 90 != 0)
			{
				text = _565557157;
				if (19 + -19 != 0)
				{
					goto IL_0208;
				}
				if (68 - 68 != 0)
				{
					goto IL_00f5;
				}
				_341060304 obj = _52341868;
				if (69 - 69 == 0)
				{
					if (45 - 45 == 0)
					{
						bool flag = obj == null;
						if (true)
						{
							flag2 = flag;
							if (-62 - -62 == 0)
							{
								bool flag3 = flag2;
								if (101 + -101 == 0)
								{
									if (flag3)
									{
										goto IL_006b;
									}
									if (true)
									{
										if (30 + -29 != 0)
										{
											if (-2 + 2 != 0)
											{
												goto IL_0259;
											}
											_341060304 obj2 = _52341868;
											if (86 + -85 == 0)
											{
												goto IL_00f5;
											}
											if (-64 + 65 != 0)
											{
												string text2 = obj2._52342044((int)_565557156);
												if (27 - 27 == 0)
												{
													text = text2;
													if (96 - 95 == 0)
													{
														goto IL_006b;
													}
													if (true)
													{
														goto IL_0208;
													}
													goto IL_0259;
												}
											}
										}
										goto IL_0106;
									}
									goto IL_0208;
								}
							}
						}
						goto IL_00f5;
					}
				}
				goto IL_00e4;
			}
			goto IL_001a;
		}
		goto IL_0106;
		IL_0259:
		if (-2 + 2 != 0)
		{
			goto IL_00e4;
		}
		goto IL_0208;
		IL_0106:
		bool flag4;
		while (96 - 95 != 0)
		{
			Hashtable hashtable = _52341850;
			if (-112 + 113 == 0)
			{
				continue;
			}
			if (true)
			{
				object key = _565557156;
				if (81 - 80 != 0)
				{
					flag4 = hashtable.ContainsKey(key);
					if (-18 - -18 != 0)
					{
						goto IL_001a;
					}
					if (123 - 123 != 0)
					{
						continue;
					}
					goto IL_00a2;
				}
				continue;
			}
			goto IL_00f5;
		}
		goto IL_0259;
		IL_00f5:
		string text3 = default;
		string result = text3;
		if (21 - 21 != 0)
		{
			goto IL_001a;
		}
		return result;
		IL_0208:
		string text4 = text;
		if (-46 + 46 == 0)
		{
			text3 = text4;
			if (-11 - -12 == 0)
			{
				goto IL_001a;
			}
			goto IL_00f5;
		}
		goto IL_0106;
		IL_006b:
		if (true)
		{
			goto IL_0106;
		}
		goto IL_0259;
		IL_001a:
		if (50 - 49 == 0)
		{
			goto IL_00f5;
		}
		Hashtable hashtable2 = _52341850;
		if (true)
		{
			if (-81 + 81 != 0)
			{
				goto IL_00e4;
			}
			object key2 = _565557156;
			if (17 - 16 != 0)
			{
				object obj3 = hashtable2[key2];
				if (-89 + 89 == 0)
				{
					string text5 = (string)obj3;
					if (17 - 16 != 0)
					{
						text = text5;
						if (43 + -43 == 0)
						{
						}
						goto IL_0259;
					}
					goto IL_006b;
				}
			}
		}
		goto IL_0208;
		IL_00e4:
		while (true)
		{
			bool flag5 = flag2;
			if (-82 + 83 == 0)
			{
				break;
			}
			if (!flag5)
			{
				if (89 - 89 == 0)
				{
					break;
				}
				continue;
			}
			goto IL_0259;
		}
		goto IL_001a;
		IL_00a2:
		bool flag6 = !flag4;
		if (95 - 95 == 0)
		{
			flag2 = flag6;
			if (102 - 102 != 0)
			{
				goto IL_001a;
			}
		}
		goto IL_00e4;
	}

	public void _52341842(_341060269 _292043300)
	{
		string text2 = default;
		string text4 = default;
		int num;
		if (51 + -51 == 0)
		{
			if (-88 - -88 != 0)
			{
				goto IL_0365;
			}
			if (-31 - -31 == 0)
			{
				if (45 + -45 == 0)
				{
					string text = _52341841(_292043300, "Unknown error");
					if (95 + -94 != 0)
					{
						text2 = text;
						if (29 - 29 == 0)
						{
							if (true)
							{
								if (99 - 99 == 0)
								{
									if (-114 - -115 != 0)
									{
										string text3 = _52341841(_341060269._52341907, "Error");
										if (108 + -108 != 0)
										{
											goto IL_0153;
										}
										text4 = text3;
										if (-2 + 3 != 0)
										{
											if (25 + -25 != 0)
											{
												goto IL_026c;
											}
											if (8 - 8 == 0)
											{
												if (_292043300 != _341060269._52341909)
												{
													if (86 - 85 != 0)
													{
														if (-102 + 102 != 0)
														{
															goto IL_026c;
														}
														if (99 - 98 != 0)
														{
															if (_292043300 != _341060269._52341910)
															{
																if (-119 - -120 != 0)
																{
																	if (-103 - -103 != 0)
																	{
																		goto IL_009f;
																	}
																	if (5 - 4 == 0)
																	{
																		goto IL_0365;
																	}
																	bool flag = _292043300 == _341060269._52341911;
																	if (55 + -54 != 0)
																	{
																		if (43 + -42 == 0)
																		{
																			goto IL_0365;
																		}
																		num = ((!flag) ? 1 : 0);
																		if (78 + -78 == 0)
																		{
																			goto IL_0650;
																		}
																	}
																}
																goto IL_0153;
															}
															goto IL_04f7;
														}
													}
													goto IL_049c;
												}
												goto IL_04f7;
											}
											goto IL_01fe;
										}
										goto IL_0320;
									}
								}
								goto IL_009f;
							}
							goto IL_01fe;
						}
						goto IL_049c;
					}
					goto IL_00c5;
				}
			}
			goto IL_0153;
		}
		goto IL_0111;
		IL_009f:
		bool flag3 = default;
		bool flag2 = flag3;
		if (true)
		{
			if (flag2)
			{
				goto IL_0111;
			}
			if (46 + -46 == 0)
			{
				goto IL_026c;
			}
		}
		goto IL_0365;
		IL_04f7:
		num = 0;
		if (-72 + 72 != 0)
		{
			goto IL_01fe;
		}
		goto IL_0650;
		IL_00c5:
		bool flag4;
		do
		{
			flag4 = flag3;
		}
		while (43 + -43 != 0);
		if (!flag4)
		{
			if (19 + -19 == 0)
			{
				goto IL_030f;
			}
			goto IL_0331;
		}
		goto IL_049c;
		IL_0365:
		if (111 + -111 == 0)
		{
			goto IL_0320;
		}
		goto IL_0331;
		IL_0331:
		string text5;
		string text6;
		while (-114 - -115 != 0)
		{
			text5 = text2;
			if (26 + -26 != 0)
			{
				goto IL_0153;
			}
			text6 = text4;
			if (54 + -53 == 0)
			{
				continue;
			}
			goto IL_04d1;
		}
		goto IL_026c;
		IL_030f:
		string text7 = text2;
		if (-101 - -101 == 0)
		{
			if (-38 - -39 == 0)
			{
				goto IL_049c;
			}
			if (-41 - -41 == 0)
			{
				string text8 = text7.Replace("%1", "dogdnert_x64.dll");
				if (true)
				{
					text2 = text8;
					if (21 - 21 != 0)
					{
						goto IL_0331;
					}
				}
				goto IL_0365;
			}
			goto IL_01fe;
		}
		goto IL_00c5;
		IL_05a3:
		string text11;
		if (-118 - -118 == 0)
		{
			int num2 = (int)_292043300;
			if (119 + -119 == 0)
			{
				if (120 + -120 == 0)
				{
					if (42 - 41 == 0)
					{
						goto IL_030f;
					}
					string text9 = num2.ToString("0000");
					if (89 + -89 == 0)
					{
						if (-37 - -38 != 0)
						{
							string text10 = text11 + " (E" + text9 + ")";
							if (95 - 95 == 0)
							{
								text2 = text10;
								if (-1 - -1 != 0)
								{
									goto IL_049c;
								}
							}
							goto IL_0331;
						}
						goto IL_009f;
					}
				}
				goto IL_0153;
			}
			goto IL_030f;
		}
		goto IL_049c;
		IL_04d1:
		if (-128 + -127 != 0)
		{
			_52341814(text5, text6, MessageBoxIcon.Hand);
			if (-18 - -18 == 0)
			{
				goto IL_01fe;
			}
			goto IL_0365;
		}
		goto IL_026c;
		IL_0650:
		flag3 = (byte)num != 0;
		if (98 + -98 == 0)
		{
			bool flag5 = flag3;
			if (119 - 119 == 0)
			{
				if (flag5)
				{
					goto IL_0320;
				}
				if (85 + -85 == 0)
				{
					if (10 + -10 == 0)
					{
						if (-97 + 98 == 0)
						{
							goto IL_026c;
						}
						int num3 = _52341869;
						if (118 - 118 == 0)
						{
							if (35 - 34 != 0)
							{
								bool flag6 = num3 == 0;
								if (39 - 38 != 0)
								{
									if (-70 - -71 == 0)
									{
										goto IL_049c;
									}
									bool flag7 = !flag6;
									if (20 + -19 == 0)
									{
										goto IL_0331;
									}
									flag3 = flag7;
									if (true)
									{
										bool flag8 = flag3;
										if (18 - 18 == 0)
										{
											if (flag8)
											{
												goto IL_0153;
											}
											if (true)
											{
												string text12 = text2;
												if (-43 - -44 == 0)
												{
													goto IL_00c5;
												}
												if (true)
												{
													if (69 - 69 != 0)
													{
														goto IL_009f;
													}
													string text13 = text12.Replace("%1", "dogdnert.dll");
													if (-49 - -50 == 0)
													{
														goto IL_0111;
													}
													text2 = text13;
													if (84 - 83 == 0)
													{
														goto IL_0153;
													}
												}
											}
										}
									}
								}
								goto IL_0365;
							}
							goto IL_01fe;
						}
					}
					goto IL_049c;
				}
				goto IL_00c5;
			}
		}
		goto IL_0365;
		IL_0320:
		while (true)
		{
			text11 = text2;
			if (73 - 72 != 0)
			{
				if (-82 + 83 == 0)
				{
					continue;
				}
				goto IL_05a3;
			}
			break;
		}
		goto IL_0365;
		IL_026c:
		string text14 = text2;
		if (-2 + 2 != 0)
		{
			goto IL_01fe;
		}
		if (true)
		{
			if (91 - 90 == 0)
			{
				goto IL_0331;
			}
			string text15 = text14.Replace("%1", "dogdnert_ia64.dll");
			if (true)
			{
				text2 = text15;
				if (-113 + 113 == 0)
				{
				}
			}
		}
		goto IL_0365;
		IL_01fe:
		if (8 + -7 == 0)
		{
			goto IL_026c;
		}
		return;
		IL_0153:
		bool flag10;
		while (34 - 34 == 0)
		{
			int num4 = _52341869;
			if (-57 - -58 != 0)
			{
				if (65 + -65 != 0)
				{
					goto IL_0331;
				}
				bool flag9 = num4 == 1;
				if (0 + 0 == 0)
				{
					if (-79 - -80 == 0)
					{
						goto IL_026c;
					}
					flag10 = !flag9;
					if (74 - 74 != 0)
					{
						continue;
					}
					goto IL_006d;
				}
			}
			goto IL_0111;
		}
		goto IL_049c;
		IL_006d:
		flag3 = flag10;
		if (-66 - -66 == 0)
		{
			goto IL_00c5;
		}
		goto IL_0365;
		IL_0111:
		string text16 = text2;
		if (true)
		{
			if (-22 - -23 == 0)
			{
				goto IL_026c;
			}
			if (-24 + 25 != 0)
			{
				string text17 = text16.Replace("%1", "dogdnert_unknown.dll");
				if (-79 + 80 != 0)
				{
					text2 = text17;
					if (119 + -119 != 0)
					{
						goto IL_030f;
					}
					goto IL_0365;
				}
			}
			goto IL_01fe;
		}
		goto IL_0331;
		IL_049c:
		if (true)
		{
			int num5 = _52341869;
			if (-78 - -78 == 0)
			{
				if (-13 + 13 == 0)
				{
					bool flag11 = num5 == 2;
					if (53 + -53 != 0)
					{
						goto IL_030f;
					}
					if (68 - 68 == 0)
					{
						bool flag12 = !flag11;
						if (52 - 51 == 0)
						{
							goto IL_0153;
						}
						flag3 = flag12;
						if (true)
						{
							goto IL_009f;
						}
						goto IL_0111;
					}
				}
			}
			goto IL_00c5;
		}
		goto IL_0153;
	}

	public static Stream _52341843(string _399656260)
	{
		bool flag2 = default;
		if (true)
		{
			bool flag = _52341878;
			if (-103 + 104 == 0)
			{
				goto IL_0027;
			}
			flag2 = flag;
			if (102 - 102 == 0)
			{
			}
		}
		goto IL_003c;
		IL_0677:
		Stream result;
		Stream stream = default;
		do
		{
			result = stream;
		}
		while (96 - 95 == 0);
		return result;
		IL_00bf:
		object obj;
		try
		{
			bool flag3 = _52341878;
			BinaryReader binaryReader2 = default;
			if (true)
			{
				flag2 = flag3;
				if (22 + -21 != 0)
				{
					bool flag4 = flag2;
					if (-116 - -116 != 0)
					{
						goto IL_03f4;
					}
					if (!flag4)
					{
						if (82 + -82 == 0)
						{
							if (-32 + 33 == 0)
							{
								goto IL_03f4;
							}
							Assembly callingAssembly = Assembly.GetCallingAssembly();
							if (-89 + 90 != 0)
							{
								Assembly assembly = callingAssembly;
								if (103 + -102 != 0)
								{
									if (-95 - -95 != 0)
									{
										goto IL_0317;
									}
									if (-29 - -30 == 0)
									{
										goto IL_03d4;
									}
									Stream manifestResourceStream = assembly.GetManifestResourceStream(".protect");
									if (105 + -105 == 0)
									{
										Stream stream2 = manifestResourceStream;
										if (45 - 44 == 0)
										{
											goto IL_02e5;
										}
										if (-89 + 90 != 0)
										{
											if (-104 + 105 == 0)
											{
												goto IL_0161;
											}
											bool flag5 = stream2 == null;
											if (-106 + 107 == 0)
											{
												goto IL_0242;
											}
											flag2 = flag5;
											if (28 - 27 == 0)
											{
												goto IL_03f4;
											}
											bool flag6 = flag2;
											if (68 - 68 == 0)
											{
												if (!flag6)
												{
													if (-45 - -45 != 0)
													{
														goto IL_00d6;
													}
													if (-114 + 114 == 0)
													{
														if (21 + -20 == 0)
														{
															goto IL_03f4;
														}
														BinaryReader binaryReader = new BinaryReader(stream2);
														if (58 + -58 == 0)
														{
															binaryReader2 = binaryReader;
															if (-46 + 46 == 0)
															{
																BinaryReader binaryReader3 = binaryReader2;
																if (-85 - -85 != 0)
																{
																	goto IL_0182;
																}
																if (23 - 22 == 0)
																{
																	goto IL_02e5;
																}
																bool flag7 = binaryReader3 == null;
																if (5 + -5 == 0)
																{
																	flag2 = flag7;
																	if (45 - 45 != 0)
																	{
																		goto IL_0171;
																	}
																	bool flag8 = flag2;
																	if (-112 + 112 != 0)
																	{
																		goto IL_00c5;
																	}
																	if (flag8)
																	{
																		goto IL_0220;
																	}
																	if (89 - 89 == 0)
																	{
																		if (true)
																		{
																			goto IL_00e8;
																		}
																		goto IL_0161;
																	}
																}
															}
															goto IL_00d6;
														}
													}
													goto IL_00c5;
												}
												goto IL_0317;
											}
										}
										goto IL_01d3;
									}
									goto IL_0171;
								}
							}
						}
						goto IL_00e8;
					}
				}
				goto IL_02e5;
			}
			goto IL_041a;
			IL_01d3:
			Hashtable hashtable = _52341877;
			string text = default;
			byte[] array = default;
			if (-24 + 25 != 0)
			{
				string key = text;
				if (-126 + 126 != 0)
				{
					goto IL_00d6;
				}
				byte[] value = array;
				if (-25 + 26 == 0)
				{
					goto IL_0242;
				}
				hashtable.Add(key, value);
				if (-112 + 113 == 0)
				{
					goto IL_02e5;
				}
			}
			goto IL_0182;
			IL_0171:
			int num = 0;
			if (-32 - -33 == 0)
			{
				goto IL_00d6;
			}
			goto IL_02b2;
			IL_02b2:
			flag2 = (byte)num != 0;
			if (true)
			{
				goto IL_00d6;
			}
			goto IL_02e5;
			IL_0242:
			BinaryReader binaryReader4 = binaryReader2;
			if (119 - 119 == 0)
			{
				BinaryReader binaryReader5 = binaryReader2;
				if (-65 + 65 != 0)
				{
					goto IL_00c5;
				}
				int count = binaryReader5.ReadInt32();
				if (39 - 39 != 0)
				{
					goto IL_02e5;
				}
				byte[] array2 = binaryReader4.ReadBytes(count);
				if (15 - 14 == 0)
				{
					goto IL_0182;
				}
				array = array2;
				if (54 + -54 != 0)
				{
					goto IL_03d4;
				}
			}
			goto IL_01d3;
			IL_0220:
			if (-63 + 63 != 0)
			{
				goto IL_02a2;
			}
			goto IL_0317;
			IL_0317:
			if (true)
			{
				_52341878 = true;
				if (-89 + 89 == 0)
				{
					goto IL_0161;
				}
				goto IL_0182;
			}
			goto IL_02e5;
			IL_035c:
			string text2;
			text = text2;
			if (43 + -43 == 0)
			{
				goto IL_0242;
			}
			goto IL_02a2;
			IL_02e5:
			if (27 - 27 != 0)
			{
				goto IL_03f4;
			}
			goto end_IL_00bf;
			IL_00c5:
			BinaryReader binaryReader6 = binaryReader2;
			if (-18 - -18 == 0)
			{
				Stream baseStream = binaryReader6.BaseStream;
				if (-48 + 48 != 0)
				{
					goto IL_0161;
				}
				long position = baseStream.Position;
				if (102 - 102 == 0)
				{
					BinaryReader binaryReader7 = binaryReader2;
					if (28 + -28 != 0)
					{
						goto IL_01d3;
					}
					Stream baseStream2 = binaryReader7.BaseStream;
					if (101 + -101 != 0)
					{
						goto IL_0161;
					}
					long length = baseStream2.Length;
					if (-112 - -113 == 0)
					{
						goto IL_00d6;
					}
					bool flag9 = position == length;
					if (-87 + 88 == 0)
					{
						goto IL_0220;
					}
					if (52 - 51 == 0)
					{
						goto IL_03d4;
					}
					num = ((!flag9) ? 1 : 0);
					if (-2 + 2 == 0)
					{
						goto IL_02b2;
					}
				}
			}
			goto IL_0317;
			IL_00d6:
			bool flag10 = flag2;
			if (50 - 49 == 0)
			{
				goto IL_02e5;
			}
			if (!flag10)
			{
				if (-71 - -71 != 0)
				{
					goto IL_01d3;
				}
				goto IL_03d4;
			}
			goto IL_041a;
			IL_03f4:
			while (true)
			{
				BinaryReader binaryReader8 = binaryReader2;
				if (9 + -8 != 0)
				{
					text2 = binaryReader8.ReadString();
					if (-104 + 104 != 0)
					{
						continue;
					}
					goto IL_035c;
				}
				break;
			}
			goto IL_02a2;
			IL_0182:
			if (85 - 85 == 0)
			{
				goto IL_02a2;
			}
			goto IL_041a;
			IL_03d4:
			if (true)
			{
			}
			goto IL_0220;
			IL_041a:
			if (-41 + 41 != 0)
			{
				goto IL_0161;
			}
			goto IL_03f4;
			IL_0161:
			if (-103 + 104 == 0)
			{
				goto IL_02a2;
			}
			goto IL_02e5;
			IL_02a2:
			if (-62 - -62 == 0)
			{
				goto IL_00e8;
			}
			goto IL_0242;
			IL_00e8:
			BinaryReader binaryReader9 = binaryReader2;
			if (81 - 80 == 0)
			{
				goto IL_03f4;
			}
			if (binaryReader9 == null)
			{
				goto IL_0171;
			}
			if (true)
			{
				goto IL_00c5;
			}
			goto IL_0242;
			end_IL_00bf:;
		}
		finally
		{
			Monitor.Exit(obj);
		}
		if (-11 - -12 == 0)
		{
			goto IL_05cf;
		}
		goto IL_0689;
		IL_003c:
		bool flag11 = flag2;
		if (-89 + 89 == 0)
		{
			if (flag11)
			{
				goto IL_0689;
			}
			if (39 - 39 == 0)
			{
				goto IL_0005;
			}
		}
		goto IL_0027;
		IL_05cf:
		while (true)
		{
			Hashtable hashtable2 = _52341877;
			if (-66 - -66 != 0)
			{
				break;
			}
			if (53 + -53 != 0)
			{
				break;
			}
			object obj2 = hashtable2[_399656260];
			if (-18 - -18 != 0)
			{
				goto IL_05e4;
			}
			byte[] buffer = (byte[])obj2;
			if (-79 - -80 == 0)
			{
				break;
			}
			MemoryStream memoryStream = new MemoryStream(buffer);
			if (-19 + 20 == 0)
			{
				break;
			}
			stream = memoryStream;
			if (43 + -43 == 0)
			{
				break;
			}
		}
		goto IL_0677;
		IL_0689:
		Hashtable hashtable3 = _52341877;
		if (123 - 123 == 0)
		{
			if (true)
			{
				bool flag12 = hashtable3.ContainsKey(_399656260);
				if (true)
				{
					if (95 - 95 == 0)
					{
						bool flag13 = !flag12;
						if (21 - 21 == 0)
						{
							flag2 = flag13;
							if (true)
							{
								bool flag14 = flag2;
								if (52 - 51 == 0 || flag14)
								{
									goto IL_05e4;
								}
								if (true)
								{
									goto IL_05cf;
								}
							}
							goto IL_0677;
						}
					}
					goto IL_05e4;
				}
			}
		}
		goto IL_0677;
		IL_0027:
		while (true)
		{
			object obj3 = _52341879;
			if (81 - 80 == 0)
			{
				break;
			}
			if (15 - 14 != 0)
			{
				obj = obj3;
				if (50 - 49 == 0)
				{
					continue;
				}
				Monitor.Enter(obj3);
				if (-112 + 113 == 0)
				{
					continue;
				}
				goto IL_00bf;
			}
			goto IL_0005;
		}
		goto IL_003c;
		IL_05e4:
		if (-1 - -1 == 0)
		{
			stream = null;
			if (-78 - -78 == 0)
			{
			}
		}
		goto IL_0677;
		IL_0005:
		while (-18 - -18 != 0)
		{
		}
		goto IL_0027;
	}

	~_341060266()
	{
		if (true)
		{
			_52341827();
			if (-89 + 89 == 0)
			{
				if (81 - 80 == 0)
				{
					goto IL_0006;
				}
				do
				{
					_52341817();
				}
				while (50 - 49 == 0);
			}
		}
		while (-112 + 113 == 0)
		{
		}
		goto IL_0006;
		IL_0006:
		while (-18 - -18 != 0)
		{
		}
	}

	public _341060266()
	{
		while (-32 + 32 != 0)
		{
		}
		Hashtable hashtable = new Hashtable();
		while (72 + -71 == 0)
		{
		}
		_52341850 = hashtable;
		while (-104 + 105 == 0)
		{
		}
		while (22 + -21 == 0)
		{
		}
		Hashtable hashtable2 = new Hashtable();
		while (68 + -67 == 0)
		{
		}
		_52341851 = hashtable2;
		while (-89 + 90 == 0)
		{
		}
		while (103 + -102 == 0)
		{
		}
		Hashtable hashtable3 = new Hashtable();
		while (-31 - -31 != 0)
		{
		}
		_52341852 = hashtable3;
		while (-116 - -116 != 0)
		{
		}
		while (65 + -64 == 0)
		{
		}
		while (-61 - -62 == 0)
		{
		}
		_52341853 = 1;
		while (-109 - -109 != 0)
		{
		}
		while (-124 + 124 != 0)
		{
		}
		ArrayList arrayList = new ArrayList();
		while (103 + -102 == 0)
		{
		}
		_52341854 = arrayList;
		while (33 + -33 != 0)
		{
		}
		while (-60 + 60 != 0)
		{
		}
		Hashtable hashtable4 = new Hashtable();
		while (-124 - -124 != 0)
		{
		}
		_52341855 = hashtable4;
		while (9 + -9 != 0)
		{
		}
		while (-127 - -127 != 0)
		{
		}
		Hashtable hashtable5 = new Hashtable();
		while (-91 + 92 == 0)
		{
		}
		_52341856 = hashtable5;
		while (82 - 81 == 0)
		{
		}
		while (107 - 106 == 0)
		{
		}
		while (-108 - -108 != 0)
		{
		}
		_52341857 = false;
		while (-88 - -89 == 0)
		{
		}
		while (31 - 30 == 0)
		{
		}
		while (-87 + 87 != 0)
		{
		}
		_52341858 = false;
		while (-54 + 54 != 0)
		{
		}
		while (122 - 122 != 0)
		{
		}
		while (21 - 20 == 0)
		{
		}
		_52341859 = false;
		while (9 - 8 == 0)
		{
		}
		while (82 + -82 != 0)
		{
		}
		Guid guid = Guid.NewGuid();
		while (-102 + 102 != 0)
		{
		}
		Guid guid2 = guid;
		while (111 - 110 == 0)
		{
		}
		while (105 + -105 != 0)
		{
		}
		string text = guid2.ToString();
		while (39 - 39 != 0)
		{
		}
		_52341860 = text;
		while (15 - 14 == 0)
		{
		}
		while (8 + -8 != 0)
		{
		}
		while (-65 + 65 != 0)
		{
		}
		_52341861 = null;
		while (-13 + 14 == 0)
		{
		}
		while (60 + -59 == 0)
		{
		}
		IntPtr zero = IntPtr.Zero;
		while (-112 + 113 == 0)
		{
		}
		_52341862 = zero;
		while (85 - 85 != 0)
		{
		}
		while (-102 + 103 == 0)
		{
		}
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		while (81 - 80 == 0)
		{
		}
		AssemblyName name = executingAssembly.GetName();
		while (-77 - -77 != 0)
		{
		}
		string name2 = name.Name;
		while (-18 - -18 != 0)
		{
		}
		while (-48 + 48 != 0)
		{
		}
		AppDomain currentDomain = AppDomain.CurrentDomain;
		while (102 - 102 != 0)
		{
		}
		int id = currentDomain.Id;
		while (-51 - -52 == 0)
		{
		}
		int num = id;
		while (103 - 102 == 0)
		{
		}
		while (99 + -99 != 0)
		{
		}
		string text2 = num.ToString();
		while (-87 + 88 == 0)
		{
		}
		string text3 = name2 + ":" + text2;
		while (77 - 77 != 0)
		{
		}
		_52341863 = text3;
		while (-105 - -105 != 0)
		{
		}
		while (-39 + 40 == 0)
		{
		}
		while (-32 - -33 == 0)
		{
		}
		_52341865 = false;
		while (88 - 87 == 0)
		{
		}
		while (50 - 49 == 0)
		{
		}
		while (-32 + 33 == 0)
		{
		}
		_52341868 = null;
		while (-65 - -65 != 0)
		{
		}
		while (27 + -26 == 0)
		{
		}
		while (66 - 65 == 0)
		{
		}
		_52341869 = 0;
		while (-89 + 89 != 0)
		{
		}
		while (-103 + 104 == 0)
		{
		}
		base._002Ector();
		while (-89 + 90 == 0)
		{
		}
		while (-57 + 58 == 0)
		{
		}
	}

	static _341060266()
	{
		Hashtable hashtable = new Hashtable();
		if (-87 + 87 == 0)
		{
			_52341848 = hashtable;
			if (122 - 122 != 0)
			{
				goto IL_006a;
			}
			Random random = new Random();
			if (99 + -99 == 0)
			{
				_52341849 = random;
				if (true)
				{
					if (85 - 85 == 0)
					{
						_52341870 = _341060303._52342039;
						if (-102 + 102 == 0)
						{
							object obj = new object();
							if (-32 - -33 != 0)
							{
								_52341871 = obj;
								if (-89 + 89 == 0)
								{
									goto IL_00a7;
								}
								goto IL_00e2;
							}
						}
						goto IL_002d;
					}
				}
				goto IL_00e2;
			}
		}
		goto IL_002d;
		IL_00a7:
		while (true)
		{
			object obj2 = new object();
			if (true)
			{
				_52341872 = obj2;
				if (39 - 39 == 0)
				{
					break;
				}
			}
		}
		goto IL_006a;
		IL_00e2:
		if (-87 + 88 != 0)
		{
			_52341878 = false;
			if (50 - 49 == 0)
			{
				goto IL_00a7;
			}
			object obj3;
			do
			{
				obj3 = new object();
			}
			while (-48 + 48 != 0);
			_52341879 = obj3;
			if (102 - 102 == 0)
			{
				return;
			}
		}
		goto IL_006a;
		IL_006a:
		object obj4 = new object();
		if (true)
		{
			_52341873 = obj4;
			if (-18 - -18 == 0)
			{
			}
			goto IL_002d;
		}
		goto IL_00a7;
		IL_002d:
		Hashtable hashtable2 = new Hashtable();
		if (81 - 80 == 0)
		{
			goto IL_006a;
		}
		_52341877 = hashtable2;
		if (-112 + 113 == 0)
		{
			goto IL_00a7;
		}
		goto IL_00e2;
	}
}
