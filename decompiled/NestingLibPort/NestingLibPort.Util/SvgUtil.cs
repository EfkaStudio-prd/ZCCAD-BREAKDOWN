using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using NestingLibPort.Algorithm;
using NestingLibPort.Data;

namespace NestingLibPort.Util;

public static class SvgUtil
{
	public static void saveSvgFile(List<string> strings, string path)
	{
		int a_ = 8;
		switch (0)
		{
		}
		List<string>.Enumerator enumerator = default;
		while (true)
		{
			StreamWriter streamWriter = null;
			bool flag = !File.Exists(path);
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (true)
					{
					}
					if (flag)
					{
						num = 1;
						continue;
					}
					File.Delete(path);
					streamWriter = File.CreateText(path);
					num = 0;
					continue;
				case 2:
					try
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							default:
								num = 0;
								continue;
							case 0:
							{
								if (!enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								string current = enumerator.Current;
								streamWriter.Write(current);
								num = 4;
								continue;
							}
							case 3:
								num = 1;
								continue;
							case 1:
								break;
							}
							break;
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
					streamWriter.Write(Individual.b("\ue2dd쿟釡鋣臥훧", a_));
					streamWriter.Close();
					return;
				case 0:
				case 3:
					streamWriter.Write(Individual.b("\ue2dd\udfdf髡解諥죧鳩觫鳭華鯱鯳飵엷\ud8f9췻탽ヿ\u2001␃甅簇欉戋樍焏縑笓砕紗✙㸛瀝伟!ᬣᠥ∧\u2029\u102b༭琯紱眳戵愷樹礻ḽ㌿㑁⍃晅ᡇὉ\u0e4bɍ᥏ᅑ瑓瑕畗留獛ढ़卟Ⅱ䭣䥥Ⱨ㹩⡫乭⍯⑱㍳噵䥷呹䵻兽꽿잁쪃ꒅꢇ肉꺋\ue68d\ue48f\ue691\ue493겕랗떙\ueb9b\ue99d힟財펣閥蚧얩\udeab즭龯\uf5b1욳ힵ좷특햻\uddbd뎿\uedc1韃郅过\ue5c9\ufdcb\ue0cd\ue1cf\ufdd1郓苕鳗\uf5d9꿛\ua8dd蟟폡헣죥賧黩裫쳭컯\uf8f1퓳ﳵ쓷觹諻駽\u20ff甁洃戅簇戉ㄋⰍℏ∑␓㌕㨗㨙琛笝䤟䔡䰣別ᔧ\u0829ᴫḭ/ᜱᘳᘵ丷弹主䴽⤿ⵁ⩃筅橇等手罍牏塑ⱓ㭕㑗㑙⽛捝䉟\u0a61\u1063ብᡧ偩䍫䅭ݯձͳ塵\u0f77䥹剻ᅽ\uf27f\ue581ꮃ뒅뢇몉벋ꆍ\ue38f\ue491\uf393뒕ꚗ邙", a_));
					enumerator = strings.GetEnumerator();
					num = 2;
					continue;
				case 1:
					streamWriter = File.CreateText(path);
					num = 3;
					continue;
				}
				break;
			}
		}
	}

	public static List<string> svgGenerator(List<NestPath> list, List<List<Placement>> applied, double binwidth, double binHeight)
	{
		int a_ = 17;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			List<string> list2 = new List<string>();
			int num = 10;
			int num2 = 0;
			using (List<List<Placement>>.Enumerator enumerator = applied.GetEnumerator())
			{
				int num3 = 4;
				string text = default;
				List<Placement>.Enumerator enumerator2 = default;
				bool flag2 = default;
				NestPath nestPathByBid = default;
				int num4 = default;
				bool flag = default;
				while (true)
				{
					switch (num3)
					{
					default:
						num3 = 1;
						continue;
					case 1:
					{
						if (!enumerator.MoveNext())
						{
							num3 = 5;
							continue;
						}
						List<Placement> current2 = enumerator.Current;
						text = Individual.b("쟦헨質췬鯮菰鋲鯴蓶鿸铺迼鋾㰀ℂ焄甆栈攊縌挎瀐朒瀔㼖", a_) + num + Individual.b("쟦짨", a_) + num2 + Individual.b("컦쯨헪\ue7ec", a_);
						text = text + Individual.b("쟦짨쯪췬폮菰雲雴菶\ud9f8菺샼\uddfe\u3100ℂ┄縆㐈⤊㴌ⴎㄐ搒簔猖洘猚“㴞", a_) + binwidth + Individual.b("엦짨菪裬蛮雰鯲致쫶\udbf8", a_) + binHeight + Individual.b("엦짨쯪诬蛮鷰鿲죴헶韸铺鏼髾⌀⌂瘄猆笈搊昌樎Ⱀㄒ㘔✖⠘⬚Ⱌ⼞ဠĢԤ否崨太䈬䐮吰Ḳ䈴帶崸伺唼Ⱦ捀牂杄杆晈畊䝌", a_);
						enumerator2 = current2.GetEnumerator();
						num3 = 0;
						continue;
					}
					case 0:
						try
						{
							num3 = 2;
							while (true)
							{
								switch (num3)
								{
								case 7:
									if (flag2)
									{
										num3 = 10;
										continue;
									}
									text += Individual.b("\uabe6", a_);
									num3 = 1;
									continue;
								default:
									num3 = 12;
									continue;
								case 12:
								{
									if (!enumerator2.MoveNext())
									{
										num3 = 0;
										continue;
									}
									Placement current = enumerator2.Current;
									int bid = current.bid;
									nestPathByBid = getNestPathByBid(bid, list);
									double x = current.translate.x;
									double y = current.translate.y;
									double rotate = current.rotate;
									text = text + Individual.b("\udbe6軨쯪駬鷮郰鷲蛴釶雸觺郼싾⌀眂眄昆月砊愌渎攐瘒㴔", a_) + x + num + Individual.b("쟦", a_) + y + num2 + Individual.b("컦짨駪苬鯮郰蟲郴\udff6", a_) + rotate + Individual.b("컦쯨헪췬\ue5ee", a_);
									text += Individual.b("\udbe6駨諪駬蟮퇰韲죴헶", a_);
									num4 = 0;
									num3 = 5;
									continue;
								}
								case 11:
									text += Individual.b("뷦쯨쯪诬蛮鷰鿲죴헶\udaf8쏺짼웾㤀朂㐄┆⤈砊礌紎縐砒瀔⨖㬘㠚ⴜ⸞ᄠሢᔤᘦନପ帬嬮䌰尲帴制ᐸ䰺吼嬾㕀⭂硄敆硈楊浌恎潐獒彔", a_);
									text += Individual.b("\udbe6웨質포쿮ﯰ", a_);
									num3 = 4;
									continue;
								case 10:
									text += Individual.b("ꫦ", a_);
									num3 = 6;
									continue;
								case 1:
								case 6:
								{
									Segment segment = nestPathByBid.get(num4);
									text = text + segment.x + Individual.b("쟦", a_) + segment.y + Individual.b("쟦", a_);
									num4++;
									num3 = 8;
									continue;
								}
								case 5:
								case 8:
									flag = num4 < nestPathByBid.getSegments().Count;
									num3 = 3;
									continue;
								case 3:
									if (flag)
									{
										flag2 = num4 == 0;
										num3 = 7;
									}
									else
									{
										num3 = 11;
									}
									continue;
								case 0:
									num3 = 9;
									continue;
								case 9:
									break;
								}
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
						text += Individual.b("\udbe6웨質포쿮ﯰ", a_);
						num2 += (int)(binHeight + 50.0);
						list2.Add(text);
						num3 = 3;
						continue;
					case 5:
						num3 = 2;
						continue;
					case 2:
						break;
					}
					break;
				}
			}
			return list2;
		}
		}
	}

	public static NestPath getNestPathByBid(int bid, List<NestPath> list)
	{
		NestPath result = default;
		switch (0)
		{
		default:
			{
				List<NestPath>.Enumerator enumerator = list.GetEnumerator();
				try
				{
					int num = 0;
					NestPath current = default;
					bool flag = default;
					while (true)
					{
						switch (num)
						{
						case 5:
							break;
						default:
							num = 6;
							continue;
						case 6:
							if (!enumerator.MoveNext())
							{
								num = 7;
								continue;
							}
							current = enumerator.Current;
							flag = current.bid == bid;
							num = 3;
							continue;
						case 3:
							num = ((!flag) ? 2 : 4);
							continue;
						case 4:
							result = current;
							num = 1;
							continue;
						case 1:
							goto end_IL_0020;
						case 7:
							num = 5;
							continue;
						}
						break;
					}
					goto IL_0019;
					end_IL_0020:;
				}
				finally
				{
					if (true)
					{
					}
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
				}
				goto IL_00e0;
			}
			IL_0019:
			result = null;
			goto IL_00e0;
			IL_00e0:
			return result;
		}
	}

	public static List<NestPath> transferSvgIntoPolygons(string xmlFilePath)
	{
		int a_ = 5;
		switch (0)
		{
		default:
		{
			List<NestPath> list = new List<NestPath>();
			XDocument xDocument = XDocument.Load(xmlFilePath);
			List<XElement> list2 = xDocument.Root.DescendantNodes().OfType<XElement>().ToList();
			int num = 0;
			List<XElement>.Enumerator enumerator = list2.GetEnumerator();
			try
			{
				int num2 = 0;
				XElement current = default;
				NestPath nestPath = default;
				string[] array = default;
				int num3 = default;
				bool flag2 = default;
				bool flag = default;
				string text = default;
				bool flag3 = default;
				while (true)
				{
					switch (num2)
					{
					case 7:
					{
						double num4 = double.Parse(current.Attributes(Individual.b("곚드믞闠询", a_)).ToList()[0].Value.ToString());
						double num5 = double.Parse(current.Attributes(Individual.b("돚룜뛞蛠询釤", a_)).ToList()[0].Value.ToString());
						double num6 = double.Parse(current.Attributes(Individual.b("ꏚ", a_)).ToList()[0].Value.ToString());
						double num7 = double.Parse(current.Attributes(Individual.b("ꋚ", a_)).ToList()[0].Value.ToString());
						NestPath nestPath2 = new NestPath();
						nestPath2.add(num6, num7);
						nestPath2.add(num6 + num4, num7);
						nestPath2.add(num6 + num4, num7 + num5);
						nestPath2.add(num6, num7 + num5);
						nestPath2.bid = num;
						nestPath2.setRotation(4.0);
						list.Add(nestPath2);
						num2 = 17;
						continue;
					}
					case 6:
					{
						string text3 = current.Attributes(Individual.b("ꯚ닜뛞迠韢雤", a_)).ToList()[0].Value.ToString();
						nestPath = new NestPath();
						array = text3.Split(' ');
						num3 = 0;
						num2 = 4;
						continue;
					}
					case 15:
						nestPath.bid = num;
						nestPath.setRotation(4.0);
						list.Add(nestPath);
						num2 = 10;
						continue;
					default:
						num2 = 1;
						continue;
					case 1:
						if (!enumerator.MoveNext())
						{
							num2 = 3;
							continue;
						}
						current = enumerator.Current;
						num++;
						flag2 = Individual.b("ꯚ닜돞飠蓢諤触", a_) == current.Name;
						num2 = 11;
						continue;
					case 14:
					case 18:
						num3++;
						num2 = 12;
						continue;
					case 8:
					{
						if (flag)
						{
							num2 = 16;
							continue;
						}
						string[] array2 = text.Split(',');
						double x = double.Parse(array2[0]);
						double y = double.Parse(array2[1]);
						nestPath.add(x, y);
						num2 = 14;
						continue;
					}
					case 10:
					case 17:
						num2 = 13;
						continue;
					case 2:
						if (flag3)
						{
							num2 = 7;
							continue;
						}
						goto case 10;
					case 16:
						num2 = 18;
						continue;
					case 11:
						if (!flag2)
						{
							flag3 = Individual.b("\ua9da룜볞闠", a_) == current.Name;
							num2 = 2;
						}
						else
						{
							num2 = 6;
						}
						continue;
					case 4:
					case 12:
						num2 = 5;
						continue;
					case 5:
						if (num3 < array.Length)
						{
							text = array[num3];
							string text2 = text.Trim();
							flag = text2.IndexOf(Individual.b("\uf7da", a_)) == -1;
							num2 = 8;
						}
						else
						{
							num2 = 15;
						}
						continue;
					case 3:
						num2 = 9;
						continue;
					case 9:
						break;
					}
					break;
				}
			}
			finally
			{
				if (true)
				{
				}
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
			return list;
		}
		}
	}
}
