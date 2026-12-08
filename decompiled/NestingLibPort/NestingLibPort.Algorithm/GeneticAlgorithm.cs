using System;
using System.Collections.Generic;
using NestingLibPort.Data;
using NestingLibPort.Util;

namespace NestingLibPort.Algorithm;

public class GeneticAlgorithm
{
	public List<NestPath> adam;

	public NestPath bin;

	public Bound binBounds;

	public List<double> angles;

	public List<Individual> population;

	public Config config;

	public GeneticAlgorithm(List<NestPath> adam, NestPath bin, Config config)
	{
		this.adam = adam;
		this.bin = bin;
		this.config = config;
		binBounds = GeometryUtil.getPolygonBounds(bin);
		population = new List<Individual>();
		ᜀ();
	}

	public void generation()
	{
		switch (0)
		{
		}
		List<Individual> list2 = default;
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			List<Individual> list = new List<Individual>();
			population.Sort();
			list.Add(population[0]);
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (true)
					{
					}
					num = 1;
					continue;
				case 0:
					list.Add(ᜀ(list2[1]));
					num = 2;
					continue;
				case 5:
					if (flag2)
					{
						num = 0;
						continue;
					}
					goto case 2;
				case 1:
				case 6:
					flag = list.Count < config.POPULATION_SIZE;
					num = 4;
					continue;
				case 4:
					if (flag)
					{
						Individual individual = ᜁ(null);
						Individual female = ᜁ(individual);
						list2 = mate(individual, female);
						list.Add(ᜀ(list2[0]));
						flag2 = list.Count < population.Count;
						num = 5;
					}
					else
					{
						num = 3;
					}
					continue;
				case 3:
					population = list;
					return;
				}
				break;
			}
		}
	}

	public List<Individual> mate(Individual male, Individual female)
	{
		switch (0)
		{
		}
		int num5 = default;
		bool flag2 = default;
		int num4 = default;
		bool flag = default;
		bool flag4 = default;
		bool flag3 = default;
		bool flag5 = default;
		List<Individual> result = default;
		while (true)
		{
			List<Individual> list = new List<Individual>();
			long num = (long)Math.Round(Math.Min(Math.Max(new Random().NextDouble(), 0.1), 0.9) * (double)(male.placement.Count - 1));
			List<NestPath> list2 = new List<NestPath>();
			List<double> list3 = new List<double>();
			List<NestPath> list4 = new List<NestPath>();
			List<double> list5 = new List<double>();
			int num2 = 0;
			int num3 = 11;
			while (true)
			{
				switch (num3)
				{
				case 6:
					list4.Add(male.placement[num5]);
					list5.Add(male.rotation[num5]);
					num3 = 12;
					continue;
				case 7:
				case 13:
					flag2 = num4 < female.placement.Count;
					num3 = 5;
					continue;
				case 5:
					if (!flag2)
					{
						num3 = 18;
						continue;
					}
					flag = !ᜀ(list2, female.placement[num4].getId());
					num3 = 15;
					continue;
				case 16:
					num4 = 0;
					num3 = 13;
					continue;
				case 2:
				case 14:
					if (true)
					{
					}
					flag4 = num5 < male.placement.Count;
					num3 = 10;
					continue;
				case 10:
					if (!flag4)
					{
						num3 = 4;
						continue;
					}
					flag3 = !ᜀ(list4, male.placement[num5].getId());
					num3 = 1;
					continue;
				case 0:
				case 11:
					flag5 = num2 < num;
					num3 = 8;
					continue;
				case 8:
					if (!flag5)
					{
						num3 = 16;
						continue;
					}
					list2.Add(new NestPath(male.placement[num2]));
					list3.Add(male.getRotation()[num2]);
					list4.Add(new NestPath(female.placement[num2]));
					list5.Add(female.getRotation()[num2]);
					num2++;
					num3 = 0;
					continue;
				case 1:
					if (flag3)
					{
						num3 = 6;
						continue;
					}
					goto case 12;
				case 4:
				{
					Individual individual = new Individual(list2, list3);
					Individual individual2 = new Individual(list4, list5);
					checkAndUpdate(individual);
					checkAndUpdate(individual2);
					list.Add(individual);
					list.Add(individual2);
					result = list;
					num3 = 9;
					continue;
				}
				case 17:
					num4++;
					num3 = 7;
					continue;
				case 15:
					if (flag)
					{
						num3 = 3;
						continue;
					}
					goto case 17;
				case 12:
					num5++;
					num3 = 2;
					continue;
				case 18:
					num5 = 0;
					num3 = 14;
					continue;
				case 3:
					list2.Add(female.placement[num4]);
					list3.Add(female.rotation[num4]);
					num3 = 17;
					continue;
				case 9:
					return result;
				}
				break;
			}
		}
	}

	private bool ᜀ(List<NestPath> A_0, int A_1)
	{
		switch (0)
		{
		}
		bool flag2 = default;
		bool flag = default;
		bool result = default;
		while (true)
		{
			int num = 0;
			int num2 = 7;
			while (true)
			{
				switch (num2)
				{
				case 4:
				case 7:
					flag2 = num < A_0.Count;
					num2 = 1;
					continue;
				case 1:
					if (!flag2)
					{
						num2 = 5;
						continue;
					}
					flag = A_0[num].getId() == A_1;
					num2 = 3;
					continue;
				case 3:
					if (!flag)
					{
						num++;
						num2 = 4;
					}
					else
					{
						num2 = 2;
					}
					continue;
				case 5:
					result = false;
					num2 = 6;
					continue;
				case 6:
					if (1 == 0)
					{
					}
					goto case 0;
				case 2:
					result = true;
					num2 = 0;
					continue;
				case 0:
					return result;
				}
				break;
			}
		}
	}

	private Individual ᜁ(Individual A_0)
	{
		switch (0)
		{
		}
		int num9 = default;
		bool flag2 = default;
		bool flag3 = default;
		int num8 = default;
		Individual result = default;
		double num4 = default;
		double num6 = default;
		double num7 = default;
		double num5 = default;
		bool flag5 = default;
		bool flag4 = default;
		bool flag = default;
		while (true)
		{
			List<Individual> list = new List<Individual>();
			int num = 0;
			int num2 = 21;
			while (true)
			{
				int num3;
				switch (num2)
				{
				case 7:
					num9 = list.IndexOf(A_0);
					flag2 = num9 >= 0;
					num2 = 12;
					continue;
				case 12:
					if (flag2)
					{
						num2 = 20;
						continue;
					}
					goto case 0;
				case 11:
				case 14:
					flag3 = num8 < list.Count;
					num2 = 8;
					continue;
				case 8:
					num2 = (flag3 ? 10 : 13);
					continue;
				case 17:
					result = list[num8];
					num2 = 2;
					continue;
				case 0:
					num2 = 5;
					continue;
				case 5:
					num4 = new Random().NextDouble();
					num6 = 0.0;
					num7 = 1 / list.Count;
					num5 = num7;
					num8 = 0;
					num2 = 11;
					continue;
				case 16:
					num3 = 0;
					goto IL_026d;
				case 4:
					flag5 = A_0 != null;
					num2 = 18;
					continue;
				case 18:
					if (flag5)
					{
						num2 = 7;
						continue;
					}
					goto case 5;
				case 9:
				case 21:
					flag4 = num < population.Count;
					num2 = 19;
					continue;
				case 19:
				{
					if (!flag4)
					{
						num2 = 4;
						continue;
					}
					Individual individual = population[num];
					Individual item = new Individual(individual);
					list.Add(item);
					num++;
					num2 = 9;
					continue;
				}
				case 20:
					list.RemoveAt(num9);
					num2 = 0;
					continue;
				case 10:
					num2 = ((num4 > num6) ? 3 : 16);
					continue;
				case 6:
					if (!flag)
					{
						num6 = num5;
						num5 += 2.0 * num7 * (double)((list.Count - num8) / list.Count);
						num8++;
						num2 = 14;
					}
					else
					{
						num2 = 17;
					}
					continue;
				case 3:
					num2 = 15;
					continue;
				case 15:
					num3 = ((num4 < num5) ? 1 : 0);
					goto IL_026d;
				case 13:
					result = list[0];
					num2 = 1;
					continue;
				case 1:
				case 2:
					{
						return result;
					}
					IL_026d:
					flag = (byte)num3 != 0;
					if (true)
					{
					}
					num2 = 6;
					continue;
				}
				break;
			}
		}
	}

	private void ᜀ()
	{
		switch (0)
		{
		}
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			angles = new List<double>();
			int num = 0;
			int num2 = 3;
			while (true)
			{
				switch (num2)
				{
				case 4:
					population.Add(new Individual(adam, angles));
					num2 = 0;
					continue;
				case 0:
				case 2:
					flag2 = population.Count < config.POPULATION_SIZE;
					num2 = 6;
					continue;
				case 6:
					if (true)
					{
					}
					if (flag2)
					{
						Individual item2 = ᜀ(population[0]);
						population.Add(item2);
						num2 = 2;
					}
					else
					{
						num2 = 7;
					}
					continue;
				case 7:
					return;
				case 3:
				case 5:
					flag = num < adam.Count;
					num2 = 1;
					continue;
				case 1:
					if (flag)
					{
						double item = ᜀ(adam[num]);
						angles.Add(item);
						num++;
						num2 = 5;
					}
					else
					{
						num2 = 4;
					}
					continue;
				}
				break;
			}
		}
	}

	private Individual ᜀ(Individual A_0)
	{
		switch (0)
		{
		}
		bool flag3 = default;
		int num3 = default;
		bool flag4 = default;
		bool flag2 = default;
		bool flag = default;
		Individual result = default;
		while (true)
		{
			Individual individual = new Individual(A_0);
			int num = 0;
			int num2 = 10;
			while (true)
			{
				switch (num2)
				{
				case 6:
					num++;
					num2 = 4;
					continue;
				case 2:
				{
					double num4 = new Random().NextDouble();
					flag3 = num4 < 0.01 * (double)config.MUTATION_RATE;
					num2 = 9;
					continue;
				}
				case 9:
					if (flag3)
					{
						num2 = 7;
						continue;
					}
					goto case 6;
				case 7:
					if (true)
					{
					}
					individual.getRotation()[num] = ᜀ(individual.placement[num]);
					num2 = 6;
					continue;
				case 0:
					num3 = num + 1;
					flag4 = num3 < individual.placement.Count;
					num2 = 8;
					continue;
				case 8:
					if (flag4)
					{
						num2 = 13;
						continue;
					}
					goto case 3;
				case 4:
				case 10:
					flag2 = num < individual.placement.Count;
					num2 = 11;
					continue;
				case 11:
				{
					if (!flag2)
					{
						num2 = 5;
						continue;
					}
					double num4 = new Random().NextDouble();
					flag = num4 < 0.01 * (double)config.MUTATION_RATE;
					num2 = 12;
					continue;
				}
				case 12:
					if (flag)
					{
						num2 = 0;
						continue;
					}
					goto case 2;
				case 5:
					checkAndUpdate(individual);
					result = individual;
					num2 = 1;
					continue;
				case 3:
					num2 = 2;
					continue;
				case 13:
				{
					List<NestPath> placement = individual.getPlacement();
					placement.Swap(num, num3);
					num2 = 3;
					continue;
				}
				case 1:
					return result;
				}
				break;
			}
		}
	}

	private double ᜀ(NestPath A_0)
	{
		switch (0)
		{
		}
		int num5 = default;
		Bound bound = default;
		int num3 = default;
		bool flag3 = default;
		double result = default;
		bool flag4 = default;
		bool flag2 = default;
		while (true)
		{
			List<double> list = new List<double>();
			double num = Math.Max(1.0, A_0.getRotation());
			bool flag = num == 0.0;
			int num2 = 4;
			while (true)
			{
				int num4;
				switch (num2)
				{
				case 4:
					if (flag)
					{
						num2 = 14;
						continue;
					}
					num5 = 0;
					num2 = 18;
					continue;
				case 14:
					list.Add(0.0);
					num2 = 10;
					continue;
				case 9:
					num2 = ((bound.getWidth() < binBounds.getWidth()) ? 3 : 0);
					continue;
				case 7:
					if (true)
					{
					}
					num2 = 1;
					continue;
				case 1:
				case 10:
					list.Shuffle();
					num3 = 0;
					num2 = 17;
					continue;
				case 8:
				case 17:
					flag3 = num3 < list.Count;
					num2 = 13;
					continue;
				case 13:
					if (flag3)
					{
						bound = GeometryUtil.rotatePolygon(A_0, list[num3]);
						num2 = 9;
					}
					else
					{
						num2 = 15;
					}
					continue;
				case 15:
					result = -1.0;
					num2 = 2;
					continue;
				case 3:
					num2 = 19;
					continue;
				case 19:
					num4 = ((bound.getHeight() < binBounds.getHeight()) ? 1 : 0);
					goto IL_0251;
				case 16:
				case 18:
					flag4 = (double)num5 < num;
					num2 = 6;
					continue;
				case 6:
					if (flag4)
					{
						list.Add(360.0 / num * (double)num5);
						num5++;
						num2 = 16;
					}
					else
					{
						num2 = 7;
					}
					continue;
				case 11:
					result = list[num3];
					num2 = 5;
					continue;
				case 0:
					num4 = 0;
					goto IL_0251;
				case 12:
					if (!flag2)
					{
						num3++;
						num2 = 8;
					}
					else
					{
						num2 = 11;
					}
					continue;
				case 2:
				case 5:
					{
						return result;
					}
					IL_0251:
					flag2 = (byte)num4 != 0;
					num2 = 12;
					continue;
				}
				break;
			}
		}
	}

	public List<NestPath> getAdam()
	{
		return adam;
	}

	public void setAdam(List<NestPath> adam)
	{
		this.adam = adam;
	}

	public NestPath getBin()
	{
		return bin;
	}

	public void setBin(NestPath bin)
	{
		this.bin = bin;
	}

	public void checkAndUpdate(Individual individual)
	{
		switch (0)
		{
		}
		Bound bound = default;
		bool flag2 = default;
		NestPath nestPath = default;
		bool flag = default;
		while (true)
		{
			int num = 0;
			int num2 = 4;
			while (true)
			{
				int num3;
				switch (num2)
				{
				case 11:
					num2 = 5;
					continue;
				case 8:
					num2 = 10;
					continue;
				case 10:
					num3 = ((bound.height < binBounds.height) ? 1 : 0);
					goto IL_0155;
				case 4:
				case 9:
					flag2 = num < individual.placement.Count;
					num2 = 0;
					continue;
				case 0:
				{
					if (!flag2)
					{
						num2 = 6;
						continue;
					}
					double angle = individual.getRotation()[num];
					nestPath = individual.getPlacement()[num];
					bound = GeometryUtil.rotatePolygon(nestPath, angle);
					num2 = 3;
					continue;
				}
				case 6:
					return;
				case 3:
					if (true)
					{
					}
					num2 = ((!(bound.width < binBounds.width)) ? 7 : 8);
					continue;
				case 1:
				case 5:
					num++;
					num2 = 9;
					continue;
				case 2:
					if (!flag)
					{
						double value = ᜀ(nestPath);
						individual.getRotation()[num] = value;
						num2 = 1;
					}
					else
					{
						num2 = 11;
					}
					continue;
				case 7:
					{
						num3 = 0;
						goto IL_0155;
					}
					IL_0155:
					flag = (byte)num3 != 0;
					num2 = 2;
					continue;
				}
				break;
			}
		}
	}
}
