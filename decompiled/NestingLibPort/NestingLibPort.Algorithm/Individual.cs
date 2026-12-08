using System;
using System.Collections.Generic;
using NestingLibPort.Data;

namespace NestingLibPort.Algorithm;

public class Individual : IComparable<Individual>
{
	public List<NestPath> placement;

	public List<double> rotation;

	public double fitness;

	public Individual(Individual individual)
	{
		fitness = individual.fitness;
		placement = new List<NestPath>();
		rotation = new List<double>();
		for (int i = 0; i < individual.placement.Count; i++)
		{
			NestPath item = new NestPath(individual.placement[i]);
			placement.Add(item);
		}
		for (int j = 0; j < individual.rotation.Count; j++)
		{
			double item2 = individual.getRotation()[j];
			rotation.Add(item2);
		}
	}

	public Individual()
	{
		fitness = -1.0;
		placement = new List<NestPath>();
		rotation = new List<double>();
	}

	public Individual(List<NestPath> placement, List<double> rotation)
	{
		fitness = -1.0;
		this.placement = placement;
		this.rotation = rotation;
	}

	public int size()
	{
		return placement.Count;
	}

	public List<NestPath> getPlacement()
	{
		return placement;
	}

	public void setPlacement(List<NestPath> placement)
	{
		this.placement = placement;
	}

	public List<double> getRotation()
	{
		return rotation;
	}

	public void setRotation(List<double> rotation)
	{
		this.rotation = rotation;
	}

	public int CompareTo(Individual o)
	{
		bool flag2 = default;
		int result = default;
		while (true)
		{
			bool flag = fitness > o.fitness;
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (flag)
					{
						if (true)
						{
						}
						num = 3;
					}
					else
					{
						flag2 = fitness == o.fitness;
						num = 1;
					}
					continue;
				case 6:
					result = 0;
					num = 2;
					continue;
				case 1:
					if (flag2)
					{
						num = 6;
						continue;
					}
					result = -1;
					num = 4;
					continue;
				case 3:
					result = 1;
					num = 0;
					continue;
				case 0:
				case 2:
				case 4:
					return result;
				}
				break;
			}
		}
	}

	public new bool Equals(object obj)
	{
		switch (0)
		{
		}
		int num2 = default;
		bool flag5 = default;
		int num3 = default;
		bool result = default;
		bool flag3 = default;
		bool flag6 = default;
		bool flag4 = default;
		bool flag2 = default;
		while (true)
		{
			Individual individual = (Individual)obj;
			bool flag = placement.Count != individual.size();
			int num = 20;
			while (true)
			{
				switch (num)
				{
				case 20:
					if (flag)
					{
						num = 1;
						continue;
					}
					num2 = 0;
					num = 14;
					continue;
				case 11:
					if (flag5)
					{
						num = 15;
						continue;
					}
					num3++;
					num = 18;
					continue;
				case 6:
					result = false;
					num = 0;
					continue;
				case 17:
					if (true)
					{
					}
					if (flag3)
					{
						num = 7;
						continue;
					}
					num2++;
					num = 19;
					continue;
				case 15:
					result = false;
					num = 10;
					continue;
				case 3:
					result = true;
					num = 12;
					continue;
				case 8:
					flag6 = rotation.Count != individual.getRotation().Count;
					num = 13;
					continue;
				case 13:
					if (flag6)
					{
						num = 6;
						continue;
					}
					num3 = 0;
					num = 16;
					continue;
				case 7:
					result = false;
					num = 9;
					continue;
				case 16:
				case 18:
					flag4 = num3 < rotation.Count;
					num = 4;
					continue;
				case 4:
					if (flag4)
					{
						flag5 = rotation[num3] != individual.getRotation()[num3];
						num = 11;
					}
					else
					{
						num = 3;
					}
					continue;
				case 1:
					result = false;
					num = 2;
					continue;
				case 14:
				case 19:
					flag2 = num2 < placement.Count;
					num = 5;
					continue;
				case 5:
					if (flag2)
					{
						flag3 = !placement[num2].Equals(individual.getPlacement()[num2]);
						num = 17;
					}
					else
					{
						num = 8;
					}
					continue;
				case 0:
				case 2:
				case 9:
				case 10:
				case 12:
					return result;
				}
				break;
			}
		}
	}

	public override string ToString()
	{
		int a_ = 17;
		switch (0)
		{
		}
		List<double>.Enumerator enumerator = default;
		bool flag = default;
		string result = default;
		while (true)
		{
			string text = "";
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			while (true)
			{
				switch (num3)
				{
				case 1:
					text += b("闦蛨鿪賬鯮飰鳲鯴ퟶ\uf3f8", a_);
					enumerator = rotation.GetEnumerator();
					num3 = 2;
					continue;
				case 0:
				case 4:
					flag = num2 < placement.Count;
					num3 = 3;
					continue;
				case 3:
					if (flag)
					{
						text = text + b("ꧦ賨飪駬뿮郰蟲鷴ퟶ", a_) + num + b("\uede6", a_);
						num++;
						text = text + placement[num2].ToString() + b("\uede6", a_);
						num2++;
						num3 = 4;
					}
					else
					{
						if (true)
						{
						}
						num3 = 1;
					}
					continue;
				case 2:
					try
					{
						num3 = 4;
						while (true)
						{
							switch (num3)
							{
							default:
								num3 = 1;
								continue;
							case 1:
								if (!enumerator.MoveNext())
								{
									num3 = 0;
									continue;
								}
								text = text + (int)enumerator.Current + b("쟦", a_);
								num3 = 3;
								continue;
							case 0:
								num3 = 2;
								continue;
							case 2:
								break;
							}
							break;
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
					text += b("\uede6", a_);
					result = text;
					num3 = 5;
					continue;
				case 5:
					return result;
				}
				break;
			}
		}
	}

	public double getFitness()
	{
		return fitness;
	}

	public void setFitness(double fitness)
	{
		this.fitness = fitness;
	}

	internal static string b(string A_0, int A_1)
	{
		char[] array = A_0.ToCharArray();
		int num = 465059797 + A_1;
		int num2 = 0;
		if (num2 >= 1)
		{
			goto IL_0014;
		}
		goto IL_0047;
		IL_0014:
		int num3 = num2;
		char num4 = array[num3];
		byte b = (byte)((num4 & 0xFF) ^ num++);
		byte b2 = (byte)(((int)num4 >> 8) ^ num++);
		byte b3 = b2;
		b2 = b;
		b = b3;
		array[num3] = (char)((b2 << 8) | b);
		num2++;
		goto IL_0047;
		IL_0047:
		if (num2 >= array.Length)
		{
			return string.Intern(new string(array));
		}
		goto IL_0014;
	}
}
