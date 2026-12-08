using System;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using NestingLibPort.Algorithm;
using NestingLibPort.Data;
using NestingLibPort.Util;

namespace NestingLibPort;

public class Nest
{
	private NestPath m_ᜀ;

	private List<NestPath> ᜁ;

	private Config ᜂ;

	private int ᜃ;

	private GeneticAlgorithm ᜄ = null;

	private Dictionary<string, List<NestPath>> ᜅ;

	private JavaScriptSerializer ᜆ = new JavaScriptSerializer();

	private int ᜇ = 0;

	public Nest(NestPath binPath, List<NestPath> parts, Config config, int count)
	{
		this.m_ᜀ = binPath;
		ᜁ = parts;
		ᜂ = config;
		ᜃ = count;
		ᜅ = new Dictionary<string, List<NestPath>>();
	}

	public List<List<Placement>> startNest()
	{
		switch (0)
		{
		}
		bool flag12 = default;
		bool flag5 = default;
		Result result2 = default;
		Result result3 = default;
		double x2 = default;
		NestPath nestPath = default;
		int num10 = default;
		double num3 = default;
		double num4 = default;
		int num7 = default;
		List<int>.Enumerator enumerator2 = default;
		List<NestPath> list4 = default;
		double x = default;
		double y = default;
		double y2 = default;
		int num11 = default;
		bool flag2 = default;
		bool flag16 = default;
		int num8 = default;
		bool flag13 = default;
		bool flag10 = default;
		bool flag7 = default;
		bool flag8 = default;
		bool flag3 = default;
		int num6 = default;
		int num5 = default;
		bool flag17 = default;
		bool flag15 = default;
		bool flag14 = default;
		Segment segment = default;
		Segment segment2 = default;
		bool flag11 = default;
		bool flag9 = default;
		List<NestPath> list3 = default;
		bool flag6 = default;
		bool flag4 = default;
		bool flag = default;
		List<List<Placement>> result = default;
		while (true)
		{
			List<NestPath> list = CommonUtil.BuildTree(ᜁ, Config.CURVE_TOLERANCE);
			CommonUtil.offsetTree(list, 0.5 * ᜂ.SPACING);
			this.m_ᜀ.config = ᜂ;
			List<NestPath>.Enumerator enumerator = ᜁ.GetEnumerator();
			int num = 68;
			while (true)
			{
				int num9;
				switch (num)
				{
				case 15:
					if (flag12)
					{
						num = 14;
						continue;
					}
					flag5 = result2.fitness > result3.fitness;
					num = 65;
					continue;
				case 60:
					num9 = 1;
					goto IL_02e4;
				case 40:
					x2 = nestPath.get(num10).x;
					num = 59;
					continue;
				case 6:
					num3 = 0.0;
					num4 = 0.0;
					num7 = 0;
					num = 18;
					continue;
				case 11:
					try
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								num = 0;
								continue;
							case 0:
								if (enumerator2.MoveNext())
								{
									int current = enumerator2.Current;
									list4.Add(list[current]);
									num = 3;
								}
								else
								{
									num = 4;
								}
								continue;
							case 4:
								num = 2;
								continue;
							case 2:
								break;
							}
							break;
						}
					}
					finally
					{
						((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
					}
					list = list4;
					x2 = nestPath.get(0).x;
					x = nestPath.get(0).x;
					y = nestPath.get(0).y;
					y2 = nestPath.get(0).y;
					num10 = 1;
					num = 3;
					continue;
				case 20:
					ᜇ = 0;
					result2 = null;
					num11 = 0;
					num = 7;
					continue;
				case 64:
					if (flag2)
					{
						num = 67;
						continue;
					}
					goto case 27;
				case 52:
					x = nestPath.get(num10).x;
					num = 29;
					continue;
				case 18:
				case 41:
					flag16 = num7 < result2.placements.Count;
					num = 54;
					continue;
				case 54:
					if (!flag16)
					{
						num = 47;
						continue;
					}
					num4 += Math.Abs(GeometryUtil.polygonArea(nestPath));
					num8 = 0;
					num = 1;
					continue;
				case 33:
				{
					double num12 = x2 - x;
					double num13 = y - y2;
					flag13 = GeometryUtil.polygonArea(nestPath) > 0.0;
					num = 50;
					continue;
				}
				case 50:
					if (flag13)
					{
						num = 24;
						continue;
					}
					goto case 58;
				case 68:
				{
					try
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								num = 2;
								continue;
							case 2:
							{
								if (!enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								NestPath current2 = enumerator.Current;
								current2.config = ᜂ;
								num = 4;
								continue;
							}
							case 1:
								num = 3;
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
					nestPath = NestPath.cleanNestPath(this.m_ᜀ);
					Bound polygonBounds = GeometryUtil.getPolygonBounds(nestPath);
					flag10 = ᜂ.SPACING > 0.0;
					num = 25;
					continue;
				}
				case 12:
					if (flag7)
					{
						num = 40;
						continue;
					}
					flag8 = nestPath.get(num10).x < x;
					num = 66;
					continue;
				case 26:
					y = nestPath.get(num10).y;
					if (true)
					{
					}
					num = 61;
					continue;
				case 34:
					try
					{
						num3 += Math.Abs(GeometryUtil.polygonArea(list[result2.placements[num7][num8].id]));
					}
					catch (Exception)
					{
					}
					num8++;
					num = 42;
					continue;
				case 46:
					num = 44;
					continue;
				case 17:
				case 21:
					flag3 = num6 < nestPath.size();
					num = 37;
					continue;
				case 37:
					if (!flag3)
					{
						num = 33;
						continue;
					}
					nestPath.get(num6).x -= x;
					nestPath.get(num6).y -= y2;
					num6++;
					num = 17;
					continue;
				case 13:
					list[num5].reverse();
					num = 22;
					continue;
				case 55:
					y2 = nestPath.get(num10).y;
					num = 43;
					continue;
				case 66:
					if (flag8)
					{
						num = 52;
						continue;
					}
					goto case 29;
				case 7:
				case 48:
					flag17 = num11 < ᜃ;
					num = 38;
					continue;
				case 38:
					if (flag17)
					{
						result3 = launchWorkers(list, nestPath, ᜂ);
						flag12 = num11 == 0;
						num = 15;
					}
					else
					{
						num = 6;
					}
					continue;
				case 43:
				case 61:
					num10++;
					num = 31;
					continue;
				case 29:
				case 59:
					flag15 = nestPath.get(num10).y > y;
					num = 30;
					continue;
				case 30:
					if (flag15)
					{
						num = 26;
						continue;
					}
					flag14 = nestPath.get(num10).y < y2;
					num = 53;
					continue;
				case 53:
					if (flag14)
					{
						num = 55;
						continue;
					}
					goto case 43;
				case 39:
					num9 = 0;
					goto IL_02e4;
				case 0:
					num = 35;
					continue;
				case 35:
					num9 = (GeometryUtil.almostEqual(segment.y, segment2.y) ? 1 : 0);
					goto IL_02e4;
				case 24:
					nestPath.reverse();
					num = 58;
					continue;
				case 19:
					result2 = result3;
					num = 46;
					continue;
				case 58:
					num5 = 0;
					num = 4;
					continue;
				case 2:
					num = 23;
					continue;
				case 25:
					if (flag10)
					{
						num = 28;
						continue;
					}
					goto case 23;
				case 1:
				case 42:
					flag11 = num8 < result2.placements[num7].Count;
					num = 51;
					continue;
				case 51:
					num = ((!flag11) ? 9 : 34);
					continue;
				case 3:
				case 31:
					flag9 = num10 < nestPath.size();
					num = 32;
					continue;
				case 32:
					if (flag9)
					{
						flag7 = nestPath.get(num10).x > x2;
						num = 12;
					}
					else
					{
						num = 49;
					}
					continue;
				case 23:
				{
					nestPath.setId(-1);
					List<int> list5 = ᜀ(nestPath, list);
					list4 = new List<NestPath>();
					enumerator2 = list5.GetEnumerator();
					num = 11;
					continue;
				}
				case 44:
				case 62:
					num11++;
					num = 48;
					continue;
				case 63:
					nestPath = list3[0];
					num = 2;
					continue;
				case 49:
					num6 = 0;
					num = 21;
					continue;
				case 4:
				case 36:
					flag6 = num5 < list.Count;
					num = 45;
					continue;
				case 45:
					if (!flag6)
					{
						num = 20;
						continue;
					}
					segment = list[num5].get(0);
					segment2 = list[num5].get(list[num5].size() - 1);
					num = 8;
					continue;
				case 8:
					num = ((segment != segment2) ? 56 : 60);
					continue;
				case 65:
					if (flag5)
					{
						num = 19;
						continue;
					}
					goto case 46;
				case 9:
					num7++;
					num = 41;
					continue;
				case 14:
					result2 = result3;
					num = 62;
					continue;
				case 27:
					flag4 = GeometryUtil.polygonArea(list[num5]) > 0.0;
					num = 5;
					continue;
				case 5:
					if (flag4)
					{
						num = 13;
						continue;
					}
					goto case 22;
				case 56:
					num = 16;
					continue;
				case 16:
					num = ((!GeometryUtil.almostEqual(segment.x, segment2.x)) ? 39 : 0);
					continue;
				case 67:
					list[num5].pop();
					num = 27;
					continue;
				case 28:
					list3 = CommonUtil.polygonOffset(nestPath, -0.5 * ᜂ.SPACING);
					flag = list3.Count == 1;
					num = 10;
					continue;
				case 10:
					if (flag)
					{
						num = 63;
						continue;
					}
					goto case 2;
				case 47:
				{
					double num2 = num3 / num4 * 100.0;
					List<List<Placement>> list2 = applyPlacement(result2, list);
					result = list2;
					num = 57;
					continue;
				}
				case 22:
					num5++;
					num = 36;
					continue;
				case 57:
					{
						return result;
					}
					IL_02e4:
					flag2 = (byte)num9 != 0;
					num = 64;
					continue;
				}
				break;
			}
		}
	}

	public Result launchWorkers(List<NestPath> tree, NestPath binPolygon, Config config)
	{
		switch (0)
		{
		}
		int num8 = default;
		Individual individual = default;
		int num4 = default;
		bool flag4 = default;
		bool flag9 = default;
		int num6 = default;
		List<NestPath> placement = default;
		List<NestPath> list3 = default;
		string key = default;
		ParallelData parallelData = default;
		bool flag5 = default;
		int num2 = default;
		NestPath nestPath2 = default;
		NfpKey nfpKey = default;
		bool flag2 = default;
		Result result = default;
		int num5 = default;
		bool flag11 = default;
		List<NfpPair> list5 = default;
		bool flag8 = default;
		List<Result> list2 = default;
		Result result2 = default;
		List<NestPath> list = default;
		bool flag16 = default;
		int num7 = default;
		List<List<NestPath>> list4 = default;
		PlacementWorker placementWorker = default;
		List<NestPath>.Enumerator enumerator = default;
		List<NestPath>.Enumerator enumerator3 = default;
		bool flag15 = default;
		int num11 = default;
		List<int> list7 = default;
		List<double> rotation = default;
		bool flag14 = default;
		int num3 = default;
		List<ParallelData> list6 = default;
		bool flag3 = default;
		int num9 = default;
		List<NfpPair>.Enumerator enumerator2 = default;
		bool flag13 = default;
		bool flag7 = default;
		bool flag12 = default;
		bool flag10 = default;
		bool flag6 = default;
		while (true)
		{
			ᜇ++;
			bool flag = ᜄ == null;
			int num = 20;
			while (true)
			{
				int num10;
				switch (num)
				{
				case 20:
					if (flag)
					{
						num = 15;
						continue;
					}
					goto case 58;
				case 38:
				case 53:
					num8 = 0;
					num = 67;
					continue;
				case 58:
					individual = null;
					num4 = 0;
					num = 55;
					continue;
				case 12:
					num = ((!flag4) ? 10 : 40);
					continue;
				case 11:
				case 33:
					flag9 = num6 < placement.Count;
					num = 61;
					continue;
				case 61:
					if (!flag9)
					{
						num = 5;
						continue;
					}
					list3.Add(new NestPath(placement[num6]));
					num6++;
					num = 11;
					continue;
				case 40:
					ᜅ.Add(key, parallelData.value);
					num = 3;
					continue;
				case 7:
				case 62:
					flag5 = num2 < placement.Count;
					num = 28;
					continue;
				case 28:
					if (!flag5)
					{
						num = 43;
						continue;
					}
					nestPath2 = placement[num2];
					nfpKey = new NfpKey(binPolygon.getId(), nestPath2.getId(), inside: true, 0.0, nestPath2.getRotation());
					flag2 = !ᜅ.ContainsKey(ᜆ.Serialize(nfpKey));
					num = 18;
					continue;
				case 47:
					result = null;
					num = 56;
					continue;
				case 59:
					num = 31;
					continue;
				case 31:
					num10 = ((individual == null) ? 1 : 0);
					goto IL_0a4c;
				case 24:
					num5++;
					num = 0;
					continue;
				case 42:
					num10 = 0;
					goto IL_0a4c;
				case 30:
					num = 1;
					continue;
				case 14:
					if (true)
					{
					}
					if (flag11)
					{
						num = 41;
						continue;
					}
					goto case 24;
				case 32:
					ᜄ.generation();
					individual = ᜄ.population[1];
					num = 16;
					continue;
				case 65:
					list5 = new List<NfpPair>();
					nfpKey = null;
					num2 = 0;
					num = 62;
					continue;
				case 8:
					flag8 = list2.Count == 0;
					num = 9;
					continue;
				case 9:
					if (!flag8)
					{
						individual.fitness = list2[0].fitness;
						result2 = list2[0];
						num5 = 1;
						num = 34;
					}
					else
					{
						num = 47;
					}
					continue;
				case 3:
				case 10:
					num = 23;
					continue;
				case 26:
					num2++;
					num = 7;
					continue;
				case 45:
					list.Sort((NestPath A_0, NestPath A_1) => A_0.area.CompareTo(A_1.area));
					ᜄ = new GeneticAlgorithm(list, binPolygon, config);
					num = 58;
					continue;
				case 19:
				case 25:
					flag16 = num7 < list4.Count;
					num = 44;
					continue;
				case 44:
					if (flag16)
					{
						Result item3 = placementWorker.placePaths(list4[num7]);
						list2.Add(item3);
						num7++;
						num = 19;
					}
					else
					{
						num = 8;
					}
					continue;
				case 46:
					try
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								num = 4;
								continue;
							case 4:
							{
								if (!enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								NestPath current3 = enumerator.Current;
								NestPath item2 = new NestPath(current3);
								list.Add(item2);
								num = 0;
								continue;
							}
							case 2:
								num = 3;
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
					enumerator3 = list.GetEnumerator();
					num = 57;
					continue;
				case 37:
					individual = ᜄ.population[num4];
					num = 60;
					continue;
				case 57:
					try
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								num = 1;
								continue;
							case 1:
								if (enumerator3.MoveNext())
								{
									NestPath current2 = enumerator3.Current;
									current2.area = GeometryUtil.polygonArea(current2);
									num = 2;
								}
								else
								{
									num = 4;
								}
								continue;
							case 4:
								num = 3;
								continue;
							case 3:
								break;
							}
							break;
						}
					}
					finally
					{
						((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
					}
					num = 45;
					continue;
				case 29:
				case 36:
					flag15 = num11 < placement.Count;
					num = 2;
					continue;
				case 2:
					if (flag15)
					{
						list7.Add(placement[num11].getId());
						placement[num11].setRotation(rotation[num11]);
						num11++;
						num = 36;
					}
					else
					{
						num = 65;
					}
					continue;
				case 13:
				case 51:
					flag14 = num3 < list6.Count;
					num = 52;
					continue;
				case 52:
					if (!flag14)
					{
						num = 27;
						continue;
					}
					parallelData = list6[num3];
					flag3 = parallelData == null;
					num = 54;
					continue;
				case 16:
					placement = individual.getPlacement();
					rotation = individual.getRotation();
					list7 = new List<int>();
					num11 = 0;
					num = 29;
					continue;
				case 43:
					list6 = new List<ParallelData>();
					num9 = 0;
					enumerator2 = list5.GetEnumerator();
					num = 48;
					continue;
				case 39:
				case 55:
					flag13 = num4 < ᜄ.population.Count;
					num = 66;
					continue;
				case 66:
					if (!flag13)
					{
						num = 35;
						continue;
					}
					flag7 = ᜄ.population[num4].getFitness() < 0.0;
					num = 17;
					continue;
				case 41:
					result2 = list2[num5];
					num = 24;
					continue;
				case 0:
				case 34:
					flag12 = num5 < list2.Count;
					num = 21;
					continue;
				case 21:
					if (flag12)
					{
						flag11 = list2[num5].fitness < result2.fitness;
						num = 14;
					}
					else
					{
						num = 22;
					}
					continue;
				case 27:
					placementWorker = new PlacementWorker(binPolygon, config, ᜅ);
					list3 = new List<NestPath>();
					num6 = 0;
					num = 33;
					continue;
				case 48:
					try
					{
						num = 4;
						while (true)
						{
							switch (num)
							{
							default:
								num = 1;
								continue;
							case 1:
							{
								if (!enumerator2.MoveNext())
								{
									num = 0;
									continue;
								}
								NfpPair current = enumerator2.Current;
								num9++;
								ParallelData item = NfpUtil.nfpGenerator(current, config);
								list6.Add(item);
								num = 2;
								continue;
							}
							case 0:
								num = 3;
								continue;
							case 3:
								break;
							}
							break;
						}
					}
					finally
					{
						((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
					}
					num3 = 0;
					num = 13;
					continue;
				case 6:
					list5.Add(new NfpPair(binPolygon, nestPath2, nfpKey));
					num = 53;
					continue;
				case 4:
				case 67:
					flag10 = num8 < num2;
					num = 50;
					continue;
				case 50:
					if (flag10)
					{
						NestPath nestPath = placement[num8];
						NfpKey key2 = new NfpKey(nestPath.getId(), nestPath2.getId(), inside: false, rotation[num8], rotation[num2]);
						list5.Add(new NfpPair(nestPath, nestPath2, key2));
						num8++;
						num = 4;
					}
					else
					{
						num = 26;
					}
					continue;
				case 35:
				case 60:
					num = 64;
					continue;
				case 64:
					num = ((ᜇ > 1) ? 59 : 42);
					continue;
				case 5:
					list4 = new List<List<NestPath>>();
					list4.Add(list3);
					list2 = new List<Result>();
					num7 = 0;
					num = 25;
					continue;
				case 17:
					if (!flag7)
					{
						num4++;
						num = 39;
					}
					else
					{
						num = 37;
					}
					continue;
				case 1:
				case 23:
					num3++;
					num = 51;
					continue;
				case 15:
					list = new List<NestPath>();
					enumerator = tree.GetEnumerator();
					num = 46;
					continue;
				case 22:
					result = result2;
					num = 63;
					continue;
				case 49:
					if (flag6)
					{
						num = 32;
						continue;
					}
					goto case 16;
				case 54:
					if (!flag3)
					{
						key = ᜆ.Serialize(parallelData.getKey());
						flag4 = !ᜅ.ContainsKey(key);
						num = 12;
					}
					else
					{
						num = 30;
					}
					continue;
				case 18:
					num = (flag2 ? 6 : 38);
					continue;
				case 56:
				case 63:
					{
						return result;
					}
					IL_0a4c:
					flag6 = (byte)num10 != 0;
					num = 49;
					continue;
				}
				break;
			}
		}
	}

	public static List<List<Placement>> applyPlacement(Result best, List<NestPath> tree)
	{
		switch (0)
		{
		}
		bool flag = default;
		List<Placement> list2 = default;
		int num3 = default;
		bool flag2 = default;
		Vector vector = default;
		NestPath nestPath = default;
		List<NestPath>.Enumerator enumerator = default;
		List<List<Placement>> result = default;
		while (true)
		{
			List<List<Placement>> list = new List<List<Placement>>();
			int num = 0;
			int num2 = 7;
			while (true)
			{
				switch (num2)
				{
				case 0:
				case 7:
					flag = num < best.placements.Count;
					num2 = 6;
					continue;
				case 6:
					if (!flag)
					{
						num2 = 4;
						continue;
					}
					list2 = new List<Placement>();
					num3 = 0;
					num2 = 2;
					continue;
				case 2:
				case 5:
					flag2 = num3 < best.placements[num].Count;
					num2 = 8;
					continue;
				case 8:
					if (flag2)
					{
						vector = best.placements[num][num3];
						nestPath = tree[vector.id];
						enumerator = nestPath.getChildren().GetEnumerator();
						num2 = 3;
					}
					else
					{
						num2 = 1;
					}
					continue;
				case 1:
					if (true)
					{
					}
					list.Add(list2);
					num++;
					num2 = 0;
					continue;
				case 4:
					result = list;
					num2 = 9;
					continue;
				case 3:
				{
					try
					{
						num2 = 3;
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
								NestPath current = enumerator.Current;
								Placement item = new Placement(current.bid, new Segment(vector.x, vector.y), vector.rotation);
								list2.Add(item);
								num2 = 1;
								continue;
							}
							case 0:
								num2 = 2;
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
					Placement item2 = new Placement(nestPath.bid, new Segment(vector.x, vector.y), vector.rotation);
					list2.Add(item2);
					num3++;
					num2 = 5;
					continue;
				}
				case 9:
					return result;
				}
				break;
			}
		}
	}

	private static List<int> ᜀ(NestPath A_0, List<NestPath> A_1)
	{
		switch (0)
		{
		}
		bool flag2 = default;
		int num3 = default;
		NestPath nestPath = default;
		Bound bound = default;
		Bound polygonBounds2 = default;
		bool flag3 = default;
		bool flag4 = default;
		bool flag5 = default;
		List<int> result = default;
		bool flag = default;
		while (true)
		{
			List<int> list = new List<int>();
			Bound polygonBounds = GeometryUtil.getPolygonBounds(A_0);
			int num = 0;
			int num2 = 26;
			while (true)
			{
				int num5;
				int num4;
				switch (num2)
				{
				case 2:
				case 23:
					flag2 = (double)num3 < nestPath.getRotation();
					num2 = 17;
					continue;
				case 17:
					if (!flag2)
					{
						num2 = 3;
						continue;
					}
					bound = GeometryUtil.rotatePolygon(nestPath, 360.0 / nestPath.getRotation() * (double)num3);
					num2 = 18;
					continue;
				case 16:
					num5 = 0;
					goto IL_030c;
				case 14:
					num4 = 0;
					goto IL_0190;
				case 1:
					num2 = 12;
					continue;
				case 6:
					num2 = 5;
					continue;
				case 5:
					num4 = ((polygonBounds2.height < polygonBounds.height) ? 1 : 0);
					goto IL_0190;
				case 24:
				case 26:
					flag3 = num < A_1.Count;
					num2 = 7;
					continue;
				case 7:
					if (!flag3)
					{
						num2 = 9;
						continue;
					}
					nestPath = A_1[num];
					flag4 = nestPath.getRotation() == 0.0;
					num2 = 19;
					continue;
				case 20:
					num2 = 4;
					continue;
				case 4:
					num5 = ((bound.height < polygonBounds.height) ? 1 : 0);
					goto IL_030c;
				case 8:
					num2 = ((!flag5) ? 1 : 27);
					continue;
				case 0:
				case 12:
					num++;
					num2 = 24;
					continue;
				case 9:
					result = list;
					num2 = 13;
					continue;
				case 19:
					if (!flag4)
					{
						num3 = 0;
						num2 = 23;
					}
					else
					{
						num2 = 22;
					}
					continue;
				case 27:
					list.Add(num);
					num2 = 0;
					continue;
				case 22:
					polygonBounds2 = GeometryUtil.getPolygonBounds(nestPath);
					num2 = 25;
					continue;
				case 25:
					num2 = ((polygonBounds2.width < polygonBounds.width) ? 6 : 14);
					continue;
				case 18:
					num2 = ((bound.width < polygonBounds.width) ? 20 : 16);
					continue;
				case 3:
				case 11:
					num2 = 15;
					continue;
				case 15:
					if (1 == 0)
					{
					}
					goto case 1;
				case 21:
					list.Add(num);
					num2 = 11;
					continue;
				case 10:
					if (!flag)
					{
						num3++;
						num2 = 2;
					}
					else
					{
						num2 = 21;
					}
					continue;
				case 13:
					{
						return result;
					}
					IL_0190:
					flag5 = (byte)num4 != 0;
					num2 = 8;
					continue;
					IL_030c:
					flag = (byte)num5 != 0;
					num2 = 10;
					continue;
				}
				break;
			}
		}
	}

	public void add(NestPath np)
	{
		ᜁ.Add(np);
	}

	public NestPath getBinPath()
	{
		return this.m_ᜀ;
	}

	public List<NestPath> getParts()
	{
		return ᜁ;
	}

	public void setBinPath(NestPath binPath)
	{
		this.m_ᜀ = binPath;
	}

	public void setParts(List<NestPath> parts)
	{
		ᜁ = parts;
	}

	public Config getConfig()
	{
		return ᜂ;
	}

	public void setConfig(Config config)
	{
		ᜂ = config;
	}
}
