using System;
using System.Collections.Generic;
using ClipperLib;
using NestingLibPort.Algorithm;
using NestingLibPort.Util;

namespace NestingLibPort.Data;

public class NestPath : IComparable<NestPath>
{
	private List<Segment> m_ᜀ;

	private List<NestPath> m_ᜁ;

	private NestPath ᜂ;

	public double offsetX;

	public double offsetY;

	private int ᜃ;

	private int ᜄ;

	private double ᜅ;

	public Config config;

	public double area;

	public int bid;

	public void add(double x, double y)
	{
		add(new Segment(x, y));
	}

	public override bool Equals(object obj)
	{
		switch (0)
		{
		}
		int num2 = default;
		bool flag6 = default;
		int num3 = default;
		bool result = default;
		bool flag3 = default;
		bool flag4 = default;
		bool flag5 = default;
		bool flag2 = default;
		while (true)
		{
			NestPath nestPath = (NestPath)obj;
			bool flag = this.m_ᜀ.Count != nestPath.size();
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (flag)
					{
						num = 13;
						continue;
					}
					num2 = 0;
					num = 16;
					continue;
				case 9:
					if (flag6)
					{
						num = 6;
						continue;
					}
					num3++;
					num = 2;
					continue;
				case 12:
					result = false;
					num = 20;
					continue;
				case 17:
					if (flag3)
					{
						num = 4;
						continue;
					}
					num2++;
					num = 1;
					continue;
				case 6:
					result = false;
					num = 11;
					continue;
				case 10:
					result = true;
					num = 18;
					continue;
				case 19:
					flag4 = this.m_ᜁ.Count != nestPath.getChildren().Count;
					num = 8;
					continue;
				case 8:
					if (flag4)
					{
						num = 12;
						continue;
					}
					num3 = 0;
					num = 14;
					continue;
				case 4:
					result = false;
					num = 15;
					continue;
				case 2:
				case 14:
					flag5 = num3 < this.m_ᜁ.Count;
					num = 0;
					continue;
				case 0:
					if (flag5)
					{
						flag6 = !this.m_ᜁ[num3].Equals(nestPath.getChildren()[num3]);
						num = 9;
					}
					else
					{
						num = 10;
					}
					continue;
				case 13:
					result = false;
					num = 3;
					continue;
				case 1:
				case 16:
					flag2 = num2 < this.m_ᜀ.Count;
					num = 7;
					continue;
				case 7:
					if (flag2)
					{
						flag3 = !this.m_ᜀ[num2].Equals(nestPath.get(num2));
						if (true)
						{
						}
						num = 17;
					}
					else
					{
						num = 19;
					}
					continue;
				case 3:
				case 11:
				case 15:
				case 18:
				case 20:
					return result;
				}
				break;
			}
		}
	}

	public Config getConfig()
	{
		return config;
	}

	public void setConfig(Config config)
	{
		this.config = config;
	}

	public void pop()
	{
		if (true)
		{
		}
		this.m_ᜀ.RemoveAt(this.m_ᜀ.Count - 1);
	}

	public void reverse()
	{
		switch (0)
		{
		}
		List<Segment>.Enumerator enumerator = default;
		bool flag = default;
		while (true)
		{
			List<Segment> list = new List<Segment>();
			int num = this.m_ᜀ.Count - 1;
			int num2 = 0;
			while (true)
			{
				switch (num2)
				{
				case 4:
					try
					{
						num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								num2 = 4;
								break;
							case 4:
							{
								if (!enumerator.MoveNext())
								{
									num2 = 0;
									break;
								}
								Segment current = enumerator.Current;
								this.m_ᜀ.Add(current);
								num2 = 2;
								break;
							}
							case 0:
								num2 = 3;
								break;
							case 3:
								return;
							}
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				case 3:
					this.m_ᜀ.Clear();
					enumerator = list.GetEnumerator();
					num2 = 4;
					continue;
				case 0:
				case 1:
					flag = num >= 0;
					num2 = 2;
					continue;
				case 2:
					if (true)
					{
					}
					if (flag)
					{
						list.Add(this.m_ᜀ[num]);
						num--;
						num2 = 1;
					}
					else
					{
						num2 = 3;
					}
					continue;
				}
				break;
			}
		}
	}

	public Segment get(int i)
	{
		return this.m_ᜀ[i];
	}

	public NestPath getParent()
	{
		return ᜂ;
	}

	public void setParent(NestPath parent)
	{
		ᜂ = parent;
	}

	public void addChildren(NestPath nestPath)
	{
		if (true)
		{
		}
		this.m_ᜁ.Add(nestPath);
		nestPath.setParent(this);
	}

	public override string ToString()
	{
		int a_ = 8;
		switch (0)
		{
		}
		List<NestPath>.Enumerator enumerator2 = default;
		string result = default;
		while (true)
		{
			string text = "";
			text = text + Individual.b("럝蓟싡\ud9e3웥", a_) + ᜃ + Individual.b("ﻝ쳟싡韣觥鷧飩迫语탯쿱퓳", a_) + ᜄ + Individual.b("ﻝ쳟싡難觥鳧诩飫蟭鿯鳱퓳쯵\ud8f7", a_) + ᜅ + Individual.b("퓝", a_);
			int num = 0;
			List<Segment>.Enumerator enumerator = this.m_ᜀ.GetEnumerator();
			int num2 = 0;
			while (true)
			{
				switch (num2)
				{
				case 0:
					try
					{
						num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								num2 = 4;
								continue;
							case 4:
							{
								if (!enumerator.MoveNext())
								{
									num2 = 0;
									continue;
								}
								Segment current2 = enumerator.Current;
								text = text + Individual.b("距藟藡解菥蛧黩쳫", a_) + num + Individual.b("퓝", a_);
								num++;
								text = text + current2.ToString() + Individual.b("퓝", a_);
								num2 = 2;
								continue;
							}
							case 0:
								num2 = 3;
								continue;
							case 3:
								break;
							}
							break;
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
					num = 0;
					enumerator2 = this.m_ᜁ.GetEnumerator();
					num2 = 2;
					continue;
				case 2:
					try
					{
						num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								num2 = 4;
								continue;
							case 4:
								if (enumerator2.MoveNext())
								{
									NestPath current = enumerator2.Current;
									text = text + Individual.b("뷝裟诡裣若髧迩苫컭", a_) + num + Individual.b("퓝", a_);
									num++;
									text += current.ToString();
									num2 = 2;
								}
								else
								{
									num2 = 3;
								}
								continue;
							case 3:
								num2 = 0;
								continue;
							case 0:
								break;
							}
							break;
						}
					}
					finally
					{
						((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
					}
					if (true)
					{
					}
					result = text;
					num2 = 1;
					continue;
				case 1:
					return result;
				}
				break;
			}
		}
	}

	public List<NestPath> getChildren()
	{
		return this.m_ᜁ;
	}

	public void setChildren(List<NestPath> children)
	{
		this.m_ᜁ = children;
	}

	public double getRotation()
	{
		return ᜅ;
	}

	public void setRotation(double rotation)
	{
		ᜅ = rotation;
	}

	public void setSegments(List<Segment> segments)
	{
		this.m_ᜀ = segments;
	}

	public int getSource()
	{
		return ᜄ;
	}

	public void setSource(int source)
	{
		ᜄ = source;
	}

	public NestPath()
	{
		offsetX = 0.0;
		offsetY = 0.0;
		this.m_ᜁ = new List<NestPath>();
		this.m_ᜀ = new List<Segment>();
		config = new Config();
		area = 0.0;
	}

	public NestPath(Config config)
	{
		offsetX = 0.0;
		offsetY = 0.0;
		this.m_ᜁ = new List<NestPath>();
		this.m_ᜀ = new List<Segment>();
		area = 0.0;
		this.config = config;
	}

	public NestPath(NestPath srcNestPath)
	{
		this.m_ᜀ = new List<Segment>();
		foreach (Segment segment in srcNestPath.getSegments())
		{
			this.m_ᜀ.Add(new Segment(segment));
		}
		ᜃ = srcNestPath.ᜃ;
		ᜅ = srcNestPath.ᜅ;
		ᜄ = srcNestPath.ᜄ;
		offsetX = srcNestPath.offsetX;
		offsetY = srcNestPath.offsetY;
		bid = srcNestPath.bid;
		area = srcNestPath.area;
		this.m_ᜁ = new List<NestPath>();
		foreach (NestPath child in srcNestPath.getChildren())
		{
			NestPath nestPath = new NestPath(child);
			nestPath.setParent(this);
			this.m_ᜁ.Add(nestPath);
		}
	}

	public static NestPath cleanNestPath(NestPath srcPath)
	{
		switch (0)
		{
		}
		List<IntPoint> list2 = default;
		double num2 = default;
		int num3 = default;
		List<IntPoint> list3 = default;
		bool flag4 = default;
		NestPath result = default;
		bool flag3 = default;
		double num4 = default;
		bool flag2 = default;
		while (true)
		{
			List<IntPoint> poly = CommonUtil.NestPath2Path(srcPath);
			List<List<IntPoint>> list = Clipper.SimplifyPolygon(poly);
			bool flag = list.Count == 0;
			int num = 13;
			while (true)
			{
				switch (num)
				{
				case 13:
					if (flag)
					{
						num = 2;
						continue;
					}
					list2 = list[0];
					num2 = Math.Abs(Clipper.Area(list2));
					num3 = 0;
					num = 8;
					continue;
				case 3:
					list3 = Clipper.CleanPolygon(list2, Config.CURVE_TOLERANCE * (double)Config.CLIIPER_SCALE);
					flag4 = list3.Count == 0;
					num = 6;
					continue;
				case 6:
				{
					if (flag4)
					{
						num = 1;
						continue;
					}
					NestPath nestPath = CommonUtil.Path2NestPath(list3);
					nestPath.bid = srcPath.bid;
					nestPath.setRotation(srcPath.ᜅ);
					result = nestPath;
					num = 0;
					continue;
				}
				case 7:
					if (true)
					{
					}
					num3++;
					num = 10;
					continue;
				case 1:
					result = null;
					num = 11;
					continue;
				case 2:
					result = null;
					num = 9;
					continue;
				case 8:
				case 10:
					flag3 = num3 < list.Count;
					num = 5;
					continue;
				case 5:
					if (!flag3)
					{
						num = 3;
						continue;
					}
					num4 = Math.Abs(Clipper.Area(list[num3]));
					flag2 = num4 > num2;
					num = 12;
					continue;
				case 4:
					list2 = list[num3];
					num2 = num4;
					num = 7;
					continue;
				case 12:
					if (flag2)
					{
						num = 4;
						continue;
					}
					goto case 7;
				case 0:
				case 9:
				case 11:
					return result;
				}
				break;
			}
		}
	}

	public void Zerolize()
	{
		ᜁ();
		ᜀ();
	}

	private void ᜁ()
	{
		switch (0)
		{
		default:
		{
			double num = double.MaxValue;
			using (List<Segment>.Enumerator enumerator = this.m_ᜀ.GetEnumerator())
			{
				int num2 = 1;
				bool flag = default;
				Segment current = default;
				while (true)
				{
					switch (num2)
					{
					case 2:
						num2 = 7;
						continue;
					case 3:
						if (flag)
						{
							num2 = 5;
							continue;
						}
						goto case 2;
					default:
						num2 = 0;
						continue;
					case 0:
						if (enumerator.MoveNext())
						{
							current = enumerator.Current;
							flag = num > current.getX();
							num2 = 3;
						}
						else
						{
							num2 = 6;
						}
						continue;
					case 5:
						num = current.getX();
						num2 = 2;
						continue;
					case 6:
						num2 = 4;
						continue;
					case 4:
						break;
					}
					break;
				}
			}
			using List<Segment>.Enumerator enumerator2 = this.m_ᜀ.GetEnumerator();
			int num2 = 4;
			while (true)
			{
				switch (num2)
				{
				default:
					num2 = 3;
					break;
				case 3:
				{
					if (!enumerator2.MoveNext())
					{
						num2 = 1;
						break;
					}
					Segment current2 = enumerator2.Current;
					current2.setX(current2.getX() - num);
					num2 = 0;
					break;
				}
				case 1:
					if (true)
					{
					}
					num2 = 2;
					break;
				case 2:
					return;
				}
			}
		}
		}
	}

	private void ᜀ()
	{
		switch (0)
		{
		default:
		{
			double num = double.MaxValue;
			using (List<Segment>.Enumerator enumerator = this.m_ᜀ.GetEnumerator())
			{
				int num2 = 0;
				bool flag = default;
				Segment current = default;
				while (true)
				{
					switch (num2)
					{
					case 2:
						num2 = 6;
						continue;
					case 4:
						if (flag)
						{
							num2 = 7;
							continue;
						}
						goto case 2;
					default:
						num2 = 3;
						continue;
					case 3:
						if (enumerator.MoveNext())
						{
							current = enumerator.Current;
							flag = num > current.getY();
							num2 = 4;
						}
						else
						{
							num2 = 5;
						}
						continue;
					case 7:
						num = current.getY();
						num2 = 2;
						continue;
					case 5:
						num2 = 1;
						continue;
					case 1:
						break;
					}
					break;
				}
			}
			using List<Segment>.Enumerator enumerator2 = this.m_ᜀ.GetEnumerator();
			int num2 = 2;
			while (true)
			{
				switch (num2)
				{
				default:
					num2 = 0;
					break;
				case 0:
				{
					if (!enumerator2.MoveNext())
					{
						num2 = 4;
						break;
					}
					Segment current2 = enumerator2.Current;
					current2.setY(current2.getY() - num);
					num2 = 1;
					break;
				}
				case 1:
					if (1 == 0)
					{
					}
					goto default;
				case 4:
					num2 = 3;
					break;
				case 3:
					return;
				}
			}
		}
		}
	}

	public void clear()
	{
		this.m_ᜀ.Clear();
	}

	public int size()
	{
		return this.m_ᜀ.Count;
	}

	public void add(Segment s)
	{
		this.m_ᜀ.Add(s);
	}

	public List<Segment> getSegments()
	{
		return this.m_ᜀ;
	}

	public int getId()
	{
		return ᜃ;
	}

	public void setId(int id)
	{
		ᜃ = id;
	}

	public double getOffsetX()
	{
		return offsetX;
	}

	public void setOffsetX(double offsetX)
	{
		this.offsetX = offsetX;
	}

	public double getOffsetY()
	{
		return offsetY;
	}

	public void setOffsetY(double offsetY)
	{
		this.offsetY = offsetY;
	}

	public int CompareTo(NestPath o)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			bool flag2 = default;
			int result = default;
			while (true)
			{
				double num = area;
				double num2 = o.area;
				bool flag = num > num2;
				int num3 = 5;
				while (true)
				{
					switch (num3)
					{
					case 5:
						if (flag)
						{
							num3 = 0;
							continue;
						}
						flag2 = num == num2;
						num3 = 3;
						continue;
					case 2:
						result = 0;
						num3 = 6;
						continue;
					case 3:
						if (flag2)
						{
							num3 = 2;
							continue;
						}
						result = -1;
						num3 = 4;
						continue;
					case 0:
						result = 1;
						num3 = 1;
						continue;
					case 1:
					case 4:
					case 6:
						return result;
					}
					break;
				}
			}
		}
		}
	}

	public double getMaxY()
	{
		switch (0)
		{
		default:
		{
			double num = double.MinValue;
			using (List<Segment>.Enumerator enumerator = this.m_ᜀ.GetEnumerator())
			{
				int num2 = 5;
				Segment current = default;
				bool flag = default;
				while (true)
				{
					switch (num2)
					{
					default:
						num2 = 4;
						continue;
					case 4:
						if (!enumerator.MoveNext())
						{
							num2 = 3;
							continue;
						}
						current = enumerator.Current;
						flag = num < current.getY();
						num2 = 7;
						continue;
					case 7:
						if (flag)
						{
							num2 = 0;
							continue;
						}
						goto case 1;
					case 1:
						num2 = 2;
						continue;
					case 0:
						num = current.getY();
						num2 = 1;
						continue;
					case 3:
						num2 = 6;
						continue;
					case 6:
						break;
					}
					break;
				}
			}
			if (true)
			{
			}
			return num;
		}
		}
	}

	public void translate(double x, double y)
	{
		using List<Segment>.Enumerator enumerator = this.m_ᜀ.GetEnumerator();
		int num = 1;
		while (true)
		{
			switch (num)
			{
			default:
				if (1 == 0)
				{
				}
				goto case 2;
			case 2:
				num = 4;
				break;
			case 4:
				if (enumerator.MoveNext())
				{
					Segment current = enumerator.Current;
					current.setX(current.getX() + x);
					current.setY(current.getY() + y);
					num = 2;
				}
				else
				{
					num = 3;
				}
				break;
			case 3:
				num = 0;
				break;
			case 0:
				return;
			}
		}
	}
}
