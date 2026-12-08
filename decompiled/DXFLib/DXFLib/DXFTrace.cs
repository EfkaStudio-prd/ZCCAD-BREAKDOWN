using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace DXFLib;

[_173A("TRACE")]
public class DXFTrace : DXFEntity
{
	private DXFPoint ᜀ = new DXFPoint();

	private DXFPoint[] ᜁ = new DXFPoint[3]
	{
		new DXFPoint(),
		new DXFPoint(),
		new DXFPoint()
	};

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜂ;

	public DXFPoint ExtrusionDirection => ᜀ;

	public DXFPoint[] Corners => ᜁ;

	public double Thickness
	{
		[CompilerGenerated]
		get
		{
			return ᜂ;
		}
		[CompilerGenerated]
		set
		{
			ᜂ = value;
		}
	}

	public override void ParseGroupCode(int groupcode, string value)
	{
		switch (0)
		{
		}
		int num4 = default;
		int num3 = default;
		bool flag = default;
		int num8 = default;
		int num5 = default;
		int num9 = default;
		while (true)
		{
			int num = 0;
			int num2 = 94;
			while (true)
			{
				int num10;
				switch (num2)
				{
				case 94:
					switch (num)
					{
					default:
						num2 = 355;
						continue;
					case 0:
						break;
					}
					goto case 355;
				case 111:
					num4 = 1;
					num3 = 32;
					num = 96;
					num2 = 349;
					continue;
				case 305:
					num = 119;
					num2 = 95;
					continue;
				case 260:
					if (true)
					{
						num2 = 221;
						continue;
					}
					goto case 221;
				case 232:
					num4 = 2;
					num3 = 59;
					num = 71;
					num2 = 158;
					continue;
				case 138:
					return;
				case 253:
					num = 70;
					num2 = 217;
					continue;
				case 294:
					if (flag)
					{
						num2 = 156;
						continue;
					}
					goto case 28;
				case 9:
					num10 = ((groupcode <= 33) ? 1 : 0);
					goto IL_2560;
				case 67:
					return;
				case 192:
					num3 = 57;
					num = 74;
					num2 = 38;
					continue;
				case 54:
					return;
				case 359:
					num = 54;
					num2 = 27;
					continue;
				case 104:
					num4 = 8;
					num3 = 5;
					num = 142;
					num2 = 21;
					continue;
				case 182:
					num4 = 28;
					num3 = 72;
					num = 2;
					num2 = 190;
					continue;
				case 332:
					num = 122;
					num2 = 335;
					continue;
				case 103:
					num4 = 11;
					num3 = 42;
					num = 138;
					num2 = 102;
					continue;
				case 198:
					num3 = 38;
					num = 9;
					num2 = 272;
					continue;
				case 303:
					num3 = 35;
					num = 143;
					num2 = 161;
					continue;
				case 88:
					num = 126;
					num2 = 250;
					continue;
				case 152:
					if (true)
					{
					}
					num3 = 2;
					num = 168;
					num2 = 165;
					continue;
				case 328:
					switch (num8)
					{
					case 2:
						Corners[num5].Y = double.Parse(value);
						num4 = 20;
						num3 = 9;
						num = 19;
						num2 = 136;
						break;
					case 3:
						Corners[num5].Z = double.Parse(value);
						num4 = 6;
						num3 = 24;
						num = 113;
						num2 = 171;
						break;
					default:
						num2 = 129;
						break;
					case 1:
						Corners[num5].X = double.Parse(value);
						num4 = 18;
						num3 = 25;
						num = 127;
						num2 = 263;
						break;
					}
					continue;
				case 283:
					num4 = 24;
					num3 = 45;
					num = 172;
					num2 = 117;
					continue;
				case 191:
					num3 = 8;
					num = 137;
					num2 = 196;
					continue;
				case 137:
					if (num9 != 39)
					{
						num2 = 261;
						continue;
					}
					Thickness = double.Parse(value);
					num4 = 21;
					num3 = 64;
					num = 162;
					num2 = 124;
					continue;
				case 249:
					num3 = 3;
					num = 135;
					num2 = 238;
					continue;
				case 2:
				case 5:
				case 6:
				case 7:
				case 8:
				case 10:
				case 11:
				case 12:
				case 13:
				case 16:
				case 21:
				case 22:
				case 23:
				case 24:
				case 25:
				case 27:
				case 30:
				case 32:
				case 33:
				case 36:
				case 38:
				case 39:
				case 41:
				case 42:
				case 43:
				case 45:
				case 46:
				case 47:
				case 48:
				case 49:
				case 51:
				case 55:
				case 56:
				case 57:
				case 60:
				case 69:
				case 78:
				case 81:
				case 93:
				case 95:
				case 97:
				case 98:
				case 99:
				case 100:
				case 101:
				case 102:
				case 106:
				case 107:
				case 109:
				case 110:
				case 112:
				case 117:
				case 119:
				case 120:
				case 121:
				case 122:
				case 123:
				case 124:
				case 125:
				case 126:
				case 128:
				case 130:
				case 131:
				case 132:
				case 133:
				case 135:
				case 136:
				case 140:
				case 141:
				case 142:
				case 144:
				case 146:
				case 151:
				case 158:
				case 159:
				case 160:
				case 161:
				case 164:
				case 165:
				case 166:
				case 168:
				case 171:
				case 172:
				case 174:
				case 176:
				case 177:
				case 179:
				case 181:
				case 184:
				case 186:
				case 188:
				case 189:
				case 190:
				case 194:
				case 196:
				case 197:
				case 199:
				case 200:
				case 201:
				case 203:
				case 204:
				case 205:
				case 206:
				case 207:
				case 210:
				case 211:
				case 217:
				case 219:
				case 223:
				case 225:
				case 227:
				case 228:
				case 234:
				case 237:
				case 238:
				case 241:
				case 245:
				case 247:
				case 248:
				case 250:
				case 251:
				case 252:
				case 259:
				case 262:
				case 263:
				case 265:
				case 266:
				case 267:
				case 270:
				case 272:
				case 279:
				case 280:
				case 282:
				case 284:
				case 286:
				case 287:
				case 289:
				case 291:
				case 293:
				case 302:
				case 306:
				case 308:
				case 310:
				case 312:
				case 314:
				case 316:
				case 317:
				case 319:
				case 320:
				case 321:
				case 323:
				case 324:
				case 326:
				case 329:
				case 334:
				case 335:
				case 336:
				case 338:
				case 341:
				case 343:
				case 344:
				case 346:
				case 347:
				case 348:
				case 349:
				case 350:
				case 356:
				case 360:
				case 362:
				case 365:
				case 366:
				case 367:
				case 368:
				case 369:
				case 371:
					num2 = 243;
					continue;
				case 243:
					num2 = num switch
					{
						111 => 229, 
						38 => 220, 
						86 => 260, 
						143 => 74, 
						58 => 118, 
						71 => 178, 
						53 => 277, 
						149 => 138, 
						42 => 170, 
						127 => 370, 
						31 => 15, 
						148 => 14, 
						145 => 294, 
						14 => 9, 
						93 => 274, 
						135 => 31, 
						136 => 17, 
						81 => 311, 
						146 => 67, 
						85 => 157, 
						39 => 218, 
						12 => 143, 
						118 => 0, 
						28 => 216, 
						54 => 76, 
						75 => 258, 
						27 => 54, 
						163 => 299, 
						132 => 269, 
						19 => 330, 
						72 => 90, 
						8 => 35, 
						110 => 114, 
						121 => 309, 
						47 => 296, 
						141 => 92, 
						25 => 173, 
						70 => 192, 
						165 => 187, 
						130 => 28, 
						33 => 300, 
						9 => 86, 
						100 => 325, 
						83 => 339, 
						151 => 139, 
						115 => 4, 
						23 => 235, 
						30 => 202, 
						26 => 276, 
						168 => 59, 
						7 => 315, 
						108 => 283, 
						60 => 208, 
						150 => 175, 
						123 => 111, 
						131 => 212, 
						34 => 75, 
						158 => 257, 
						117 => 328, 
						170 => 333, 
						79 => 301, 
						164 => 137, 
						105 => 105, 
						172 => 150, 
						162 => 1, 
						69 => 357, 
						161 => 363, 
						102 => 96, 
						142 => 162, 
						44 => 239, 
						96 => 63, 
						84 => 224, 
						6 => 104, 
						159 => 264, 
						61 => 353, 
						24 => 34, 
						68 => 281, 
						126 => 213, 
						57 => 66, 
						49 => 268, 
						10 => 134, 
						11 => 44, 
						124 => 303, 
						2 => 115, 
						21 => 342, 
						88 => 169, 
						152 => 71, 
						65 => 230, 
						160 => 191, 
						120 => 232, 
						35 => 127, 
						147 => 70, 
						55 => 275, 
						18 => 182, 
						15 => 163, 
						106 => 327, 
						173 => 85, 
						171 => 153, 
						59 => 256, 
						32 => 72, 
						82 => 331, 
						56 => 91, 
						3 => 180, 
						74 => 79, 
						99 => 65, 
						103 => 37, 
						138 => 236, 
						41 => 87, 
						51 => 364, 
						113 => 222, 
						78 => 73, 
						36 => 68, 
						122 => 345, 
						116 => 154, 
						43 => 108, 
						22 => 242, 
						112 => 285, 
						48 => 249, 
						0 => 61, 
						97 => 322, 
						129 => 298, 
						104 => 233, 
						95 => 318, 
						94 => 77, 
						52 => 82, 
						87 => 340, 
						134 => 288, 
						101 => 148, 
						156 => 215, 
						73 => 20, 
						90 => 145, 
						174 => 84, 
						119 => 113, 
						5 => 62, 
						40 => 226, 
						66 => 80, 
						144 => 351, 
						37 => 358, 
						16 => 19, 
						45 => 295, 
						17 => 354, 
						91 => 313, 
						98 => 292, 
						140 => 64, 
						169 => 271, 
						67 => 103, 
						114 => 209, 
						139 => 183, 
						50 => 278, 
						20 => 361, 
						109 => 116, 
						63 => 29, 
						62 => 50, 
						29 => 240, 
						133 => 26, 
						77 => 304, 
						125 => 297, 
						46 => 337, 
						80 => 185, 
						128 => 195, 
						13 => 193, 
						157 => 58, 
						107 => 52, 
						4 => 198, 
						153 => 246, 
						137 => 18, 
						92 => 89, 
						155 => 3, 
						154 => 147, 
						166 => 53, 
						167 => 307, 
						1 => 83, 
						64 => 214, 
						76 => 152, 
						89 => 155, 
						_ => 244, 
					};
					continue;
				case 363:
					num10 = 0;
					goto IL_2560;
				case 361:
					num3 = 71;
					num = 63;
					num2 = 159;
					continue;
				case 113:
				case 216:
					num = 84;
					num2 = 144;
					continue;
				case 342:
					num3 = 61;
					num = 77;
					num2 = 22;
					continue;
				case 40:
					num = 20;
					num2 = 135;
					continue;
				case 129:
					num = 21;
					num2 = 344;
					continue;
				case 353:
					if (0 == 0)
					{
						goto case 77;
					}
					goto case 233;
				case 352:
					num = 169;
					num2 = 247;
					continue;
				case 77:
					num4 = 10;
					num3 = 37;
					num = 121;
					num2 = 350;
					continue;
				case 64:
				case 229:
				case 239:
				case 300:
					num4 = 22;
					num3 = 49;
					num = 46;
					num2 = 225;
					continue;
				case 58:
					num3 = 21;
					num = 51;
					num2 = 252;
					continue;
				case 261:
					num = 68;
					num2 = 112;
					continue;
				case 355:
					num2 = 255;
					continue;
				case 268:
					switch (num3)
					{
					case 9:
						num = 65;
						num2 = 7;
						break;
					case 57:
						num = 94;
						num2 = 341;
						break;
					case 11:
						num = 23;
						num2 = 321;
						break;
					case 18:
						num = 174;
						num2 = 10;
						break;
					case 42:
						num = 60;
						num2 = 13;
						break;
					case 6:
						num = 133;
						num2 = 56;
						break;
					case 22:
						num = 140;
						num2 = 128;
						break;
					case 20:
						num = 92;
						num2 = 100;
						break;
					case 39:
						num = 58;
						num2 = 131;
						break;
					case 1:
						num = 16;
						num2 = 42;
						break;
					case 8:
						num = 104;
						num2 = 46;
						break;
					case 52:
						num = 5;
						num2 = 284;
						break;
					case 4:
						num = 44;
						num2 = 93;
						break;
					case 32:
						num = 152;
						num2 = 41;
						break;
					case 36:
						num = 50;
						num2 = 49;
						break;
					case 56:
						num = 148;
						num2 = 5;
						break;
					case 26:
						num = 153;
						num2 = 204;
						break;
					case 16:
						num = 91;
						num2 = 168;
						break;
					case 64:
						num = 66;
						num2 = 279;
						break;
					case 12:
						num = 105;
						num2 = 146;
						break;
					case 69:
						num = 173;
						num2 = 184;
						break;
					case 17:
						num = 80;
						num2 = 8;
						break;
					case 71:
						num = 76;
						num2 = 308;
						break;
					case 51:
						num = 61;
						num2 = 360;
						break;
					case 44:
						num = 86;
						num2 = 237;
						break;
					case 77:
						num = 171;
						num2 = 12;
						break;
					case 40:
						num = 57;
						num2 = 356;
						break;
					case 25:
						num = 52;
						num2 = 141;
						break;
					case 47:
						num = 18;
						num2 = 287;
						break;
					case 15:
						num = 120;
						num2 = 270;
						break;
					case 70:
						num = 149;
						num2 = 177;
						break;
					case 59:
						num = 43;
						num2 = 346;
						break;
					case 19:
						num = 97;
						num2 = 166;
						break;
					case 41:
						num = 34;
						num2 = 126;
						break;
					case 7:
						num = 85;
						num2 = 36;
						break;
					case 33:
						num = 36;
						num2 = 291;
						break;
					case 65:
						num = 144;
						num2 = 121;
						break;
					case 73:
						num = 14;
						num2 = 179;
						break;
					case 3:
						num = 78;
						num2 = 302;
						break;
					case 0:
						num = 82;
						num2 = 324;
						break;
					case 60:
						num = 156;
						num2 = 43;
						break;
					case 55:
						num = 139;
						num2 = 293;
						break;
					case 72:
						num = 159;
						num2 = 23;
						break;
					case 29:
						num = 10;
						num2 = 326;
						break;
					default:
						num2 = 352;
						break;
					case 28:
						num = 73;
						num2 = 262;
						break;
					case 14:
						num = 106;
						num2 = 186;
						break;
					case 37:
						num = 88;
						num2 = 306;
						break;
					case 53:
						num = 125;
						num2 = 123;
						break;
					case 61:
						num = 81;
						num2 = 57;
						break;
					case 75:
						num = 108;
						num2 = 81;
						break;
					case 67:
						num = 170;
						num2 = 120;
						break;
					case 2:
						num = 64;
						num2 = 33;
						break;
					case 38:
						num = 67;
						num2 = 201;
						break;
					case 68:
						num = 160;
						num2 = 60;
						break;
					case 30:
						num = 145;
						num2 = 223;
						break;
					case 62:
						num = 17;
						num2 = 251;
						break;
					case 48:
						num = 161;
						num2 = 99;
						break;
					case 46:
						num = 134;
						num2 = 151;
						break;
					case 34:
						num = 8;
						num2 = 98;
						break;
					case 49:
						num = 30;
						num2 = 16;
						break;
					case 50:
						num = 27;
						num2 = 365;
						break;
					case 27:
						num = 24;
						num2 = 234;
						break;
					case 76:
						num = 130;
						num2 = 97;
						break;
					case 58:
						num = 164;
						num2 = 207;
						break;
					case 23:
						num = 33;
						num2 = 343;
						break;
					case 54:
						num = 146;
						num2 = 286;
						break;
					case 10:
						num = 111;
						num2 = 338;
						break;
					case 35:
						num = 6;
						num2 = 312;
						break;
					case 5:
						num = 107;
						num2 = 199;
						break;
					case 31:
						num = 53;
						num2 = 211;
						break;
					case 63:
						num = 117;
						num2 = 78;
						break;
					case 74:
						num = 72;
						num2 = 176;
						break;
					case 66:
						num = 109;
						num2 = 32;
						break;
					case 45:
						num = 56;
						num2 = 266;
						break;
					case 24:
						num = 29;
						num2 = 109;
						break;
					case 21:
						num = 123;
						num2 = 194;
						break;
					case 43:
						num = 75;
						num2 = 210;
						break;
					case 13:
						num = 59;
						num2 = 362;
						break;
					}
					continue;
				case 156:
					num = 4;
					num2 = 228;
					continue;
				case 271:
				case 357:
					num4 = 0;
					num3 = 53;
					num = 110;
					num2 = 119;
					continue;
				case 66:
					num4 = 27;
					num3 = 77;
					num = 102;
					num2 = 289;
					continue;
				case 281:
					num3 = 40;
					num = 154;
					num2 = 133;
					continue;
				case 149:
					num = 124;
					num2 = 30;
					continue;
				case 311:
					num4 = 30;
					num3 = 60;
					num = 89;
					num2 = 329;
					continue;
				case 37:
					switch (num3)
					{
					default:
						num2 = 254;
						continue;
					case 0:
						break;
					}
					goto case 0;
				case 68:
					switch (num4)
					{
					case 1:
						num3 = 11;
						num = 166;
						num2 = 320;
						break;
					case 25:
						num3 = 15;
						num = 165;
						num2 = 172;
						break;
					case 29:
						num3 = 4;
						num = 55;
						num2 = 164;
						break;
					case 0:
						num3 = 27;
						num = 151;
						num2 = 140;
						break;
					case 22:
						num3 = 76;
						num = 95;
						num2 = 6;
						break;
					case 21:
						num3 = 54;
						num = 83;
						num2 = 69;
						break;
					case 2:
						num3 = 70;
						num = 13;
						num2 = 142;
						break;
					case 14:
						num3 = 63;
						num = 47;
						num2 = 227;
						break;
					case 20:
						num3 = 22;
						num = 114;
						num2 = 369;
						break;
					case 16:
						num3 = 48;
						num = 93;
						num2 = 55;
						break;
					case 9:
						num3 = 75;
						num = 41;
						num2 = 160;
						break;
					case 7:
						num3 = 16;
						num = 31;
						num2 = 347;
						break;
					case 28:
						num3 = 36;
						num = 40;
						num2 = 280;
						break;
					case 23:
						num3 = 18;
						num = 62;
						num2 = 367;
						break;
					case 13:
						num3 = 28;
						num = 25;
						num2 = 132;
						break;
					case 17:
						num3 = 19;
						num = 128;
						num2 = 205;
						break;
					default:
						num2 = 290;
						break;
					case 30:
						num3 = 46;
						num = 98;
						num2 = 2;
						break;
					case 4:
						num3 = 50;
						num = 12;
						num2 = 241;
						break;
					case 11:
						num3 = 55;
						num = 155;
						num2 = 282;
						break;
					case 5:
						num3 = 30;
						num = 15;
						num2 = 47;
						break;
					case 3:
						num3 = 68;
						num = 87;
						num2 = 11;
						break;
					case 15:
						num3 = 58;
						num = 101;
						num2 = 107;
						break;
					case 19:
						num3 = 73;
						num = 0;
						num2 = 336;
						break;
					case 18:
						num3 = 10;
						num = 131;
						num2 = 316;
						break;
					case 8:
						num3 = 1;
						num = 42;
						num2 = 181;
						break;
					case 6:
						num3 = 23;
						num = 167;
						num2 = 348;
						break;
					case 27:
						num3 = 29;
						num = 79;
						num2 = 259;
						break;
					case 12:
						num3 = 17;
						num = 116;
						num2 = 24;
						break;
					case 26:
						num3 = 62;
						num = 3;
						num2 = 122;
						break;
					case 24:
						num3 = 47;
						num = 112;
						num2 = 45;
						break;
					case 10:
						num3 = 66;
						num = 38;
						num2 = 110;
						break;
					}
					continue;
				case 19:
					num4 = 13;
					num3 = 0;
					num = 147;
					num2 = 106;
					continue;
				case 233:
					num2 = 253;
					continue;
				case 235:
					num4 = 15;
					num3 = 20;
					num = 32;
					num2 = 25;
					continue;
				case 322:
					if (groupcode < 10)
					{
						num4 = 16;
						num3 = 69;
						num = 136;
						num2 = 206;
					}
					else
					{
						num2 = 359;
					}
					continue;
				case 134:
					num4 = 3;
					num3 = 65;
					num = 45;
					num2 = 267;
					continue;
				case 34:
					num4 = 19;
					num3 = 52;
					num = 7;
					num2 = 245;
					continue;
				case 73:
				case 214:
					base.ParseGroupCode(groupcode, value);
					num4 = 17;
					num3 = 13;
					num = 129;
					num2 = 219;
					continue;
				case 76:
					num3 = 56;
					num = 132;
					num2 = 174;
					continue;
				case 221:
				case 231:
					num2 = 167;
					continue;
				case 288:
					if (true)
					{
						num2 = 305;
						continue;
					}
					goto case 113;
				case 20:
					return;
				case 84:
					return;
				case 26:
					num4 = 25;
					num3 = 26;
					num = 1;
					num2 = 323;
					continue;
				case 254:
					num = 118;
					num2 = 48;
					continue;
				case 14:
					num4 = 0;
					num3 = 12;
					num = 115;
					num2 = 197;
					continue;
				case 354:
					if (num9 > 210)
					{
						num4 = 12;
						num3 = 44;
						num = 39;
						num2 = 39;
					}
					else
					{
						num2 = 273;
					}
					continue;
				case 313:
					return;
				case 28:
					num9 = groupcode;
					num4 = 26;
					num3 = 34;
					num = 22;
					num2 = 314;
					continue;
				case 273:
					num = 157;
					num2 = 317;
					continue;
				case 278:
					if (num9 == 230)
					{
						ExtrusionDirection.Z = double.Parse(value);
						num4 = 4;
						num3 = 31;
						num = 163;
						num2 = 189;
					}
					else
					{
						num2 = 149;
					}
					continue;
				case 224:
					num4 = 29;
					num3 = 14;
					num = 100;
					num2 = 130;
					continue;
				case 116:
					if (num9 == 210)
					{
						ExtrusionDirection.X = double.Parse(value);
						num4 = 23;
						num3 = 7;
						num = 26;
						num2 = 101;
					}
					else
					{
						num2 = 332;
					}
					continue;
				case 297:
					switch (num4)
					{
					case 0:
						break;
					default:
						num2 = 40;
						continue;
					}
					goto case 152;
				case 185:
					if (num9 == 220)
					{
						ExtrusionDirection.Y = double.Parse(value);
						num4 = 7;
						num3 = 67;
						num = 99;
						num2 = 319;
					}
					else
					{
						num2 = 88;
					}
					continue;
				case 290:
					num = 48;
					num2 = 366;
					continue;
				case 1:
				case 3:
				case 4:
				case 15:
				case 17:
				case 18:
				case 29:
				case 31:
				case 44:
				case 50:
				case 53:
				case 59:
				case 61:
				case 63:
				case 65:
				case 70:
				case 72:
				case 74:
				case 79:
				case 83:
				case 86:
				case 87:
				case 92:
				case 96:
				case 114:
				case 115:
				case 127:
				case 139:
				case 143:
				case 145:
				case 147:
				case 148:
				case 150:
				case 154:
				case 155:
				case 162:
				case 163:
				case 170:
				case 173:
				case 175:
				case 178:
				case 180:
				case 187:
				case 193:
				case 195:
				case 209:
				case 212:
				case 218:
				case 220:
				case 222:
				case 226:
				case 236:
				case 242:
				case 257:
				case 269:
				case 274:
				case 275:
				case 276:
				case 285:
				case 292:
				case 295:
				case 296:
				case 298:
				case 299:
				case 301:
				case 304:
				case 307:
				case 309:
				case 315:
				case 318:
				case 325:
				case 330:
				case 337:
				case 339:
				case 340:
				case 358:
				case 364:
				case 370:
					num = 49;
					num2 = 51;
					continue;
				case 0:
					num = 69;
					num2 = 310;
					continue;
				case 183:
				{
					num5 = groupcode % 10;
					int num6 = groupcode / 10;
					int num7 = num6;
					num8 = num7;
					num4 = 14;
					num3 = 43;
					num = 35;
					num2 = 203;
					continue;
				}
				case 244:
				case 255:
					num3 = 0;
					num = 103;
					num2 = 371;
					continue;
				case 35:
				case 52:
				case 62:
				case 71:
				case 75:
				case 80:
				case 82:
				case 85:
				case 89:
				case 90:
				case 91:
				case 105:
				case 108:
				case 153:
				case 157:
				case 167:
				case 169:
				case 202:
				case 208:
				case 215:
				case 230:
				case 240:
				case 246:
				case 256:
				case 258:
				case 264:
				case 277:
				case 327:
				case 331:
				case 333:
				case 351:
					num3 = 33;
					num = 158;
					num2 = 334;
					continue;
				case 118:
					num4 = 9;
					num3 = 74;
					num = 11;
					num2 = 200;
					continue;
				case 345:
					num3 = 6;
					num = 141;
					num2 = 248;
					continue;
				case 213:
					{
						num3 = 39;
						num = 90;
						num2 = 125;
						continue;
					}
					IL_2560:
					flag = (byte)num10 != 0;
					num4 = 5;
					num3 = 41;
					num = 150;
					num2 = 368;
					continue;
				}
				break;
			}
		}
	}
}
