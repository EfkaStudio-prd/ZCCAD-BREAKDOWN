using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace DXFLib;

[_173A("VERTEX")]
public class DXFVertex : DXFEntity
{
	[Flags]
	public enum FlagsEnum
	{
		IsExtraVertex = 1,
		CurveFitTangentDefined = 2,
		NotUsed = 4,
		SplineVertexCreatedForSplineFitting = 8,
		SplineFrameControlPoint = 0x10,
		PolyLineVertex = 0x20,
		PolyLineMesh = 0x40,
		PolyFaceMesh = 0x80
	}

	private DXFPoint ᜀ = new DXFPoint();

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜁ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜂ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜃ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private FlagsEnum ᜄ;

	private int[] ᜅ = new int[4];

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜆ;

	public DXFPoint Location => ᜀ;

	public double StartWidth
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

	public double EndWidth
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

	public double Buldge
	{
		[CompilerGenerated]
		get
		{
			return ᜃ;
		}
		[CompilerGenerated]
		set
		{
			ᜃ = value;
		}
	}

	public FlagsEnum Flags
	{
		[CompilerGenerated]
		get
		{
			return ᜄ;
		}
		[CompilerGenerated]
		set
		{
			ᜄ = value;
		}
	}

	public int[] PolyfaceIndices => ᜅ;

	public double CurveFitTangentDirection
	{
		[CompilerGenerated]
		get
		{
			return ᜆ;
		}
		[CompilerGenerated]
		set
		{
			ᜆ = value;
		}
	}

	public override void ParseGroupCode(int groupcode, string value)
	{
		switch (0)
		{
		}
		int num5 = default;
		int num3 = default;
		int num4 = default;
		while (true)
		{
			int num = 0;
			int num2 = 74;
			while (true)
			{
				switch (num2)
				{
				case 74:
					switch (num)
					{
					default:
						num2 = 265;
						continue;
					case 0:
						break;
					}
					goto case 265;
				case 278:
					if (num5 <= 30)
					{
						num2 = 103;
						continue;
					}
					num3 = 2;
					num4 = 44;
					num = 97;
					num2 = 26;
					continue;
				case 379:
					num = 134;
					num2 = 172;
					continue;
				case 50:
					num4 = 80;
					num = 101;
					num2 = 139;
					continue;
				case 227:
					num3 = 24;
					num4 = 14;
					num = 19;
					num2 = 174;
					continue;
				case 240:
					return;
				case 292:
					num3 = 10;
					num4 = 33;
					num = 131;
					num2 = 48;
					continue;
				case 76:
					num3 = 3;
					num4 = 26;
					num = 182;
					num2 = 6;
					continue;
				case 217:
					num = 64;
					num2 = 16;
					continue;
				case 166:
				case 339:
					base.ParseGroupCode(groupcode, value);
					num5 = groupcode;
					num3 = 16;
					num4 = 42;
					num = 85;
					num2 = 305;
					continue;
				case 187:
					num = 76;
					num2 = 337;
					continue;
				case 229:
					return;
				case 103:
					num = 81;
					num2 = 285;
					continue;
				case 384:
					num3 = 9;
					num4 = 63;
					num = 116;
					num2 = 224;
					continue;
				case 196:
					num4 = 7;
					num = 31;
					num2 = 336;
					continue;
				case 158:
					num3 = 29;
					num4 = 61;
					num = 53;
					num2 = 215;
					continue;
				case 44:
					num4 = 1;
					num = 102;
					num2 = 155;
					continue;
				case 51:
					return;
				case 116:
					num3 = 28;
					num4 = 49;
					num = 130;
					num2 = 37;
					continue;
				case 129:
					return;
				case 178:
					num3 = 13;
					num4 = 29;
					num = 149;
					num2 = 13;
					continue;
				case 213:
					if (num5 <= 50)
					{
						num2 = 186;
						continue;
					}
					num3 = 8;
					num4 = 18;
					num = 36;
					num2 = 162;
					continue;
				case 99:
				case 269:
					num3 = 20;
					num4 = 30;
					num = 11;
					num2 = 373;
					continue;
				case 27:
					return;
				case 220:
					return;
				case 236:
					if (0 == 0)
					{
						goto case 143;
					}
					goto case 11;
				case 113:
					num4 = 58;
					num = 145;
					num2 = 179;
					continue;
				case 164:
					num = 69;
					num2 = 330;
					continue;
				case 251:
					num3 = 30;
					num4 = 39;
					num = 18;
					num2 = 320;
					continue;
				case 365:
					num = 82;
					num2 = 349;
					continue;
				case 115:
					if (num5 != 20)
					{
						num2 = 308;
						continue;
					}
					Location.Y = double.Parse(value);
					num3 = 5;
					num4 = 69;
					num = 47;
					num2 = 276;
					continue;
				case 20:
					num4 = 47;
					num = 110;
					num2 = 132;
					continue;
				case 371:
					num = 59;
					num2 = 41;
					continue;
				case 170:
					if (0 == 0)
					{
						goto case 238;
					}
					goto case 21;
				case 175:
					num2 = 380;
					continue;
				case 380:
					if (true)
					{
						num2 = 99;
						continue;
					}
					goto case 99;
				case 300:
					num3 = 4;
					num4 = 20;
					num = 58;
					num2 = 105;
					continue;
				case 315:
					return;
				case 238:
					num = 27;
					num2 = 367;
					continue;
				case 344:
					num3 = 1;
					num4 = 57;
					num = 66;
					num2 = 72;
					continue;
				case 49:
					num3 = 25;
					num4 = 41;
					num = 124;
					num2 = 191;
					continue;
				case 218:
					if ((uint)(num5 - 71) <= 3u)
					{
						int num6 = groupcode % 10;
						num6--;
						PolyfaceIndices[num6] = int.Parse(value);
						num3 = 0;
						num4 = 81;
						num = 84;
						num2 = 335;
					}
					else
					{
						num2 = 261;
					}
					continue;
				case 17:
					return;
				case 54:
					num3 = 14;
					num4 = 36;
					num = 57;
					num2 = 317;
					continue;
				case 21:
					num2 = 164;
					continue;
				case 119:
					return;
				case 259:
					if (num5 == 70)
					{
						Flags = (FlagsEnum)Enum.Parse(typeof(FlagsEnum), value);
						num3 = 26;
						num4 = 54;
						num = 30;
						num2 = 203;
					}
					else
					{
						num2 = 125;
					}
					continue;
				case 209:
					num = 105;
					num2 = 9;
					continue;
				case 181:
					if (num5 != 50)
					{
						num2 = 209;
						continue;
					}
					CurveFitTangentDirection = double.Parse(value);
					num3 = 15;
					num4 = 8;
					num = 80;
					num2 = 165;
					continue;
				case 131:
				case 144:
					num4 = 0;
					num = 173;
					num2 = 314;
					continue;
				case 262:
					num3 = 32;
					num4 = 32;
					num = 68;
					num2 = 386;
					continue;
				case 186:
					num = 132;
					num2 = 80;
					continue;
				case 31:
				case 228:
					num = 103;
					num2 = 65;
					continue;
				case 332:
					if (num5 == 30)
					{
						Location.Z = double.Parse(value);
						num3 = 6;
						num4 = 15;
						num = 184;
						num2 = 352;
					}
					else
					{
						num2 = 379;
					}
					continue;
				case 71:
					switch (num4)
					{
					case 55:
						num = 151;
						num2 = 357;
						break;
					case 6:
						num = 44;
						num2 = 4;
						break;
					case 28:
						num = 33;
						num2 = 160;
						break;
					case 1:
						num = 140;
						num2 = 280;
						break;
					case 46:
						num = 177;
						num2 = 249;
						break;
					case 42:
						num = 136;
						num2 = 219;
						break;
					case 57:
						num = 183;
						num2 = 88;
						break;
					case 49:
						num = 113;
						num2 = 211;
						break;
					case 76:
						num = 77;
						num2 = 197;
						break;
					case 8:
						num = 5;
						num2 = 159;
						break;
					case 38:
						num = 48;
						num2 = 121;
						break;
					case 3:
						num = 62;
						num2 = 61;
						break;
					case 22:
						num = 156;
						num2 = 231;
						break;
					case 31:
						num = 142;
						num2 = 207;
						break;
					case 62:
						num = 21;
						num2 = 149;
						break;
					case 70:
						num = 2;
						num2 = 127;
						break;
					case 78:
						num = 147;
						num2 = 45;
						break;
					case 51:
						num = 104;
						num2 = 214;
						break;
					case 54:
						num = 78;
						num2 = 230;
						break;
					case 12:
						num = 56;
						num2 = 245;
						break;
					case 18:
						num = 123;
						num2 = 316;
						break;
					case 11:
						num = 93;
						num2 = 156;
						break;
					case 77:
						num = 4;
						num2 = 312;
						break;
					case 72:
						num = 169;
						num2 = 254;
						break;
					case 25:
						num = 22;
						num2 = 364;
						break;
					case 81:
						num = 13;
						num2 = 368;
						break;
					case 59:
						num = 14;
						num2 = 7;
						break;
					case 33:
						if (true)
						{
						}
						num = 6;
						num2 = 200;
						break;
					case 66:
						num = 45;
						num2 = 250;
						break;
					case 23:
						num = 180;
						num2 = 55;
						break;
					case 65:
						num = 109;
						num2 = 345;
						break;
					case 32:
						num = 12;
						num2 = 382;
						break;
					case 60:
						num = 160;
						num2 = 47;
						break;
					case 20:
						num = 39;
						num2 = 243;
						break;
					case 67:
						num = 159;
						num2 = 169;
						break;
					case 44:
						num = 170;
						num2 = 287;
						break;
					case 19:
						num = 61;
						num2 = 163;
						break;
					case 24:
						num = 20;
						num2 = 366;
						break;
					case 29:
						num = 26;
						num2 = 226;
						break;
					case 21:
						num = 172;
						num2 = 310;
						break;
					case 13:
						num = 163;
						num2 = 136;
						break;
					case 41:
						num = 17;
						num2 = 194;
						break;
					case 69:
						num = 91;
						num2 = 343;
						break;
					case 50:
						num = 154;
						num2 = 18;
						break;
					case 36:
						num = 175;
						num2 = 331;
						break;
					case 48:
						num = 128;
						num2 = 210;
						break;
					case 61:
						num = 148;
						num2 = 146;
						break;
					case 63:
						num = 144;
						num2 = 83;
						break;
					case 45:
						num = 96;
						num2 = 25;
						break;
					case 14:
						num = 108;
						num2 = 313;
						break;
					case 27:
						num = 52;
						num2 = 264;
						break;
					case 80:
						num = 141;
						num2 = 263;
						break;
					case 37:
						num = 155;
						num2 = 87;
						break;
					case 2:
						num = 162;
						num2 = 341;
						break;
					case 75:
						num = 146;
						num2 = 106;
						break;
					case 15:
						num = 28;
						num2 = 362;
						break;
					case 30:
						num = 158;
						num2 = 302;
						break;
					case 34:
						num = 75;
						num2 = 326;
						break;
					case 9:
						num = 51;
						num2 = 256;
						break;
					case 79:
						num = 35;
						num2 = 225;
						break;
					case 0:
						num = 38;
						num2 = 340;
						break;
					default:
						num2 = 371;
						break;
					case 16:
						num = 106;
						num2 = 333;
						break;
					case 53:
						num = 74;
						num2 = 32;
						break;
					case 64:
						num = 133;
						num2 = 38;
						break;
					case 68:
						num = 16;
						num2 = 96;
						break;
					case 73:
						num = 98;
						num2 = 35;
						break;
					case 40:
						num = 86;
						num2 = 70;
						break;
					case 52:
						num = 99;
						num2 = 5;
						break;
					case 39:
						num = 167;
						num2 = 274;
						break;
					case 47:
						num = 112;
						num2 = 128;
						break;
					case 17:
						num = 83;
						num2 = 10;
						break;
					case 5:
						num = 42;
						num2 = 153;
						break;
					case 56:
						num = 34;
						num2 = 137;
						break;
					case 71:
						num = 114;
						num2 = 354;
						break;
					case 74:
						num = 55;
						num2 = 95;
						break;
					case 10:
						num = 25;
						num2 = 283;
						break;
					case 7:
						num = 168;
						num2 = 180;
						break;
					case 35:
						num = 90;
						num2 = 201;
						break;
					case 43:
						num = 153;
						num2 = 85;
						break;
					case 82:
						num = 37;
						num2 = 133;
						break;
					case 4:
						num = 117;
						num2 = 303;
						break;
					case 58:
						num = 50;
						num2 = 195;
						break;
					case 26:
						num = 29;
						num2 = 192;
						break;
					}
					continue;
				case 206:
					num3 = 17;
					num4 = 59;
					num = 129;
					num2 = 60;
					continue;
				case 355:
					num4 = 78;
					num = 7;
					num2 = 39;
					continue;
				case 286:
					return;
				case 0:
				case 19:
				case 28:
				case 30:
				case 43:
				case 53:
				case 56:
				case 66:
				case 73:
				case 78:
				case 92:
				case 94:
				case 109:
				case 111:
				case 122:
				case 123:
				case 151:
				case 152:
				case 154:
				case 184:
				case 190:
				case 216:
				case 233:
				case 247:
				case 267:
				case 272:
				case 290:
				case 311:
				case 328:
				case 346:
				case 356:
				case 360:
				case 370:
				case 378:
					num4 = 3;
					num = 125;
					num2 = 309;
					continue;
				case 261:
					num = 3;
					num2 = 176;
					continue;
				case 294:
					num4 = 4;
					num = 107;
					num2 = 329;
					continue;
				case 325:
					num4 = 65;
					num = 119;
					num2 = 150;
					continue;
				case 205:
					num3 = 33;
					num4 = 68;
					num = 24;
					num2 = 24;
					continue;
				case 1:
				case 3:
				case 8:
				case 12:
				case 14:
				case 22:
				case 34:
				case 36:
				case 40:
				case 42:
				case 46:
				case 59:
				case 62:
				case 63:
				case 64:
				case 67:
				case 79:
				case 81:
				case 84:
				case 86:
				case 91:
				case 93:
				case 97:
				case 98:
				case 100:
				case 107:
				case 110:
				case 114:
				case 120:
				case 124:
				case 126:
				case 130:
				case 134:
				case 135:
				case 138:
				case 140:
				case 147:
				case 148:
				case 167:
				case 171:
				case 173:
				case 177:
				case 182:
				case 189:
				case 199:
				case 202:
				case 212:
				case 222:
				case 223:
				case 235:
				case 239:
				case 242:
				case 253:
				case 258:
				case 266:
				case 268:
				case 273:
				case 277:
				case 281:
				case 282:
				case 289:
				case 295:
				case 297:
				case 299:
				case 301:
				case 306:
				case 318:
				case 321:
				case 322:
				case 338:
				case 347:
				case 348:
				case 350:
				case 361:
				case 369:
				case 372:
				case 374:
				case 375:
				case 376:
				case 383:
				case 387:
				case 388:
				case 389:
					num = 70;
					num2 = 319;
					continue;
				case 265:
					num2 = 144;
					continue;
				case 161:
					num4 = 48;
					num = 138;
					num2 = 198;
					continue;
				case 82:
					return;
				case 293:
					num4 = 74;
					num = 165;
					num2 = 246;
					continue;
				case 75:
					num = 181;
					num2 = 342;
					continue;
				case 125:
					num = 1;
					num2 = 141;
					continue;
				case 234:
					switch (num5)
					{
					case 41:
						EndWidth = double.Parse(value);
						num3 = 12;
						num4 = 46;
						num = 87;
						num2 = 275;
						break;
					case 42:
						Buldge = double.Parse(value);
						num3 = 23;
						num4 = 16;
						num = 49;
						num2 = 390;
						break;
					default:
						num2 = 365;
						break;
					case 40:
						StartWidth = double.Parse(value);
						num3 = 21;
						num4 = 28;
						num = 15;
						num2 = 358;
						break;
					}
					continue;
				case 4:
				case 5:
				case 6:
				case 7:
				case 9:
				case 10:
				case 13:
				case 15:
				case 16:
				case 18:
				case 23:
				case 24:
				case 25:
				case 26:
				case 29:
				case 32:
				case 33:
				case 35:
				case 37:
				case 38:
				case 39:
				case 41:
				case 45:
				case 47:
				case 48:
				case 52:
				case 55:
				case 57:
				case 60:
				case 61:
				case 65:
				case 68:
				case 69:
				case 70:
				case 72:
				case 77:
				case 80:
				case 83:
				case 85:
				case 87:
				case 88:
				case 90:
				case 95:
				case 96:
				case 102:
				case 104:
				case 105:
				case 106:
				case 112:
				case 117:
				case 121:
				case 127:
				case 128:
				case 132:
				case 133:
				case 136:
				case 137:
				case 139:
				case 141:
				case 145:
				case 146:
				case 149:
				case 150:
				case 153:
				case 155:
				case 156:
				case 157:
				case 159:
				case 160:
				case 162:
				case 163:
				case 165:
				case 168:
				case 169:
				case 172:
				case 174:
				case 176:
				case 179:
				case 180:
				case 183:
				case 185:
				case 188:
				case 191:
				case 192:
				case 193:
				case 194:
				case 195:
				case 197:
				case 198:
				case 200:
				case 201:
				case 203:
				case 204:
				case 207:
				case 208:
				case 210:
				case 211:
				case 214:
				case 215:
				case 219:
				case 221:
				case 224:
				case 225:
				case 226:
				case 230:
				case 231:
				case 232:
				case 237:
				case 243:
				case 244:
				case 245:
				case 246:
				case 248:
				case 249:
				case 250:
				case 252:
				case 254:
				case 255:
				case 256:
				case 257:
				case 260:
				case 263:
				case 264:
				case 270:
				case 274:
				case 275:
				case 276:
				case 280:
				case 283:
				case 284:
				case 285:
				case 287:
				case 288:
				case 296:
				case 298:
				case 302:
				case 303:
				case 304:
				case 305:
				case 307:
				case 309:
				case 310:
				case 312:
				case 313:
				case 314:
				case 316:
				case 317:
				case 319:
				case 320:
				case 323:
				case 324:
				case 326:
				case 327:
				case 329:
				case 330:
				case 331:
				case 333:
				case 334:
				case 335:
				case 336:
				case 337:
				case 340:
				case 341:
				case 342:
				case 343:
				case 345:
				case 349:
				case 352:
				case 353:
				case 354:
				case 357:
				case 358:
				case 359:
				case 362:
				case 363:
				case 364:
				case 366:
				case 367:
				case 368:
				case 373:
				case 377:
				case 381:
				case 382:
				case 386:
				case 390:
					num2 = 291;
					continue;
				case 291:
					num2 = num switch
					{
						184 => 242, 
						155 => 339, 
						142 => 278, 
						149 => 297, 
						133 => 116, 
						46 => 306, 
						78 => 56, 
						87 => 100, 
						32 => 383, 
						144 => 66, 
						72 => 34, 
						52 => 240, 
						177 => 151, 
						60 => 62, 
						12 => 370, 
						182 => 3, 
						83 => 30, 
						124 => 120, 
						7 => 22, 
						106 => 0, 
						64 => 355, 
						25 => 391, 
						80 => 301, 
						59 => 31, 
						151 => 53, 
						103 => 166, 
						148 => 123, 
						36 => 295, 
						97 => 222, 
						157 => 36, 
						29 => 94, 
						86 => 229, 
						81 => 294, 
						98 => 54, 
						167 => 21, 
						50 => 11, 
						145 => 98, 
						96 => 351, 
						55 => 118, 
						175 => 28, 
						79 => 387, 
						1 => 325, 
						49 => 189, 
						88 => 12, 
						40 => 375, 
						24 => 253, 
						146 => 51, 
						115 => 318, 
						26 => 290, 
						129 => 8, 
						53 => 114, 
						128 => 143, 
						82 => 20, 
						35 => 129, 
						45 => 101, 
						163 => 300, 
						127 => 40, 
						170 => 78, 
						130 => 126, 
						13 => 190, 
						54 => 173, 
						38 => 378, 
						28 => 184, 
						34 => 213, 
						37 => 27, 
						122 => 277, 
						104 => 220, 
						113 => 152, 
						169 => 236, 
						41 => 348, 
						161 => 171, 
						27 => 272, 
						139 => 273, 
						5 => 267, 
						172 => 227, 
						67 => 388, 
						102 => 266, 
						121 => 63, 
						76 => 50, 
						20 => 158, 
						99 => 115, 
						150 => 170, 
						71 => 299, 
						179 => 212, 
						73 => 135, 
						19 => 167, 
						135 => 1, 
						123 => 111, 
						75 => 315, 
						131 => 134, 
						92 => 241, 
						152 => 239, 
						140 => 178, 
						141 => 228, 
						178 => 322, 
						138 => 182, 
						17 => 360, 
						112 => 175, 
						31 => 389, 
						4 => 218, 
						147 => 262, 
						94 => 84, 
						68 => 235, 
						165 => 147, 
						181 => 161, 
						0 => 91, 
						15 => 361, 
						6 => 247, 
						143 => 148, 
						159 => 17, 
						126 => 376, 
						3 => 108, 
						180 => 292, 
						171 => 350, 
						43 => 79, 
						2 => 251, 
						90 => 119, 
						120 => 86, 
						22 => 259, 
						95 => 107, 
						9 => 196, 
						125 => 59, 
						84 => 46, 
						119 => 347, 
						89 => 93, 
						100 => 14, 
						21 => 181, 
						116 => 124, 
						168 => 113, 
						164 => 289, 
						107 => 372, 
						174 => 81, 
						44 => 344, 
						16 => 356, 
						63 => 177, 
						56 => 332, 
						70 => 71, 
						101 => 67, 
						42 => 154, 
						108 => 92, 
						114 => 286, 
						10 => 223, 
						153 => 205, 
						8 => 110, 
						58 => 97, 
						47 => 338, 
						117 => 76, 
						183 => 311, 
						77 => 216, 
						154 => 82, 
						156 => 385, 
						69 => 238, 
						160 => 234, 
						11 => 140, 
						18 => 202, 
						132 => 142, 
						176 => 258, 
						91 => 109, 
						158 => 19, 
						39 => 328, 
						33 => 43, 
						136 => 122, 
						93 => 73, 
						109 => 206, 
						48 => 346, 
						134 => 44, 
						85 => 374, 
						66 => 64, 
						137 => 130, 
						110 => 199, 
						65 => 268, 
						118 => 369, 
						14 => 233, 
						62 => 2, 
						30 => 321, 
						105 => 293, 
						173 => 58, 
						74 => 49, 
						23 => 42, 
						51 => 271, 
						57 => 281, 
						162 => 384, 
						166 => 138, 
						61 => 279, 
						111 => 282, 
						_ => 131, 
					};
					continue;
				case 89:
					num = 92;
					num2 = 298;
					continue;
				case 241:
					num4 = 37;
					num = 32;
					num2 = 324;
					continue;
				case 351:
					num3 = 27;
					num4 = 0;
					num = 178;
					num2 = 304;
					continue;
				case 101:
					num3 = 11;
					num4 = 38;
					num = 95;
					num2 = 90;
					continue;
				case 308:
					num = 9;
					num2 = 68;
					continue;
				case 391:
					num3 = 18;
					num4 = 11;
					num = 157;
					num2 = 52;
					continue;
				case 142:
					num4 = 43;
					num = 72;
					num2 = 377;
					continue;
				case 118:
					num3 = 31;
					num4 = 55;
					num = 137;
					num2 = 232;
					continue;
				case 143:
					num3 = 22;
					num4 = 76;
					num = 176;
					num2 = 112;
					continue;
				case 108:
					num4 = 22;
					num = 54;
					num2 = 252;
					continue;
				case 2:
					switch (num3)
					{
					case 19:
						num4 = 23;
						num = 143;
						num2 = 221;
						break;
					case 21:
						num4 = 27;
						num = 60;
						num2 = 29;
						break;
					case 26:
						num4 = 82;
						num = 126;
						num2 = 23;
						break;
					case 30:
						num4 = 52;
						num = 10;
						num2 = 244;
						break;
					case 5:
						num4 = 75;
						num = 127;
						num2 = 363;
						break;
					case 33:
						num4 = 21;
						num = 40;
						num2 = 237;
						break;
					case 29:
						num4 = 79;
						num = 161;
						num2 = 284;
						break;
					case 24:
						num4 = 60;
						num = 0;
						num2 = 270;
						break;
					case 28:
						num4 = 77;
						num = 152;
						num2 = 57;
						break;
					case 25:
						num4 = 62;
						num = 121;
						num2 = 104;
						break;
					case 23:
						num4 = 40;
						num = 164;
						num2 = 260;
						break;
					case 10:
						num4 = 35;
						num = 43;
						num2 = 145;
						break;
					case 13:
						num4 = 10;
						num = 41;
						num2 = 381;
						break;
					case 27:
						num4 = 9;
						num = 171;
						num2 = 257;
						break;
					case 32:
						num4 = 6;
						num = 174;
						num2 = 255;
						break;
					case 1:
						num4 = 70;
						num = 115;
						num2 = 204;
						break;
					case 9:
						num4 = 64;
						num = 118;
						num2 = 183;
						break;
					case 8:
						num4 = 25;
						num = 166;
						num2 = 296;
						break;
					case 20:
						num4 = 66;
						num = 73;
						num2 = 288;
						break;
					case 4:
						num4 = 73;
						num = 89;
						num2 = 359;
						break;
					case 6:
						num4 = 51;
						num = 100;
						num2 = 323;
						break;
					case 2:
						num4 = 56;
						num = 46;
						num2 = 77;
						break;
					case 11:
						num4 = 53;
						num = 94;
						num2 = 102;
						break;
					case 16:
						num4 = 31;
						num = 67;
						num2 = 334;
						break;
					case 12:
						num4 = 19;
						num = 79;
						num2 = 33;
						break;
					case 17:
						num4 = 2;
						num = 63;
						num2 = 15;
						break;
					case 7:
						num4 = 67;
						num = 122;
						num2 = 248;
						break;
					case 14:
						num4 = 12;
						num = 111;
						num2 = 157;
						break;
					case 31:
						num4 = 24;
						num = 23;
						num2 = 168;
						break;
					case 22:
						num4 = 13;
						num = 179;
						num2 = 327;
						break;
					case 3:
						num4 = 45;
						num = 135;
						num2 = 185;
						break;
					case 0:
						num4 = 34;
						num = 88;
						num2 = 188;
						break;
					default:
						num2 = 89;
						break;
					case 15:
						num4 = 71;
						num = 139;
						num2 = 208;
						break;
					case 18:
						num4 = 50;
						num = 71;
						num2 = 353;
						break;
					}
					continue;
				case 58:
					switch (num4)
					{
					case 0:
						break;
					default:
						num2 = 187;
						continue;
					}
					goto case 50;
				case 271:
					if (num5 == 10)
					{
						Location.X = double.Parse(value);
						num3 = 7;
						num4 = 5;
						num = 65;
						num2 = 69;
					}
					else
					{
						num2 = 217;
					}
					continue;
				case 11:
					num2 = 75;
					continue;
				case 279:
					return;
				case 385:
					num3 = 19;
					num4 = 17;
					num = 8;
					num2 = 193;
					continue;
				}
				break;
			}
		}
	}
}
