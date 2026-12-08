using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using LitCAD.ApplicationServices;
using LitCAD.DatabaseServices;
using LitMath;

internal class ᜈ
{
	private _1757 m_ᜀ = null;

	private Dictionary<ObjectId, List<GripPoint>> m_ᜁ = new Dictionary<ObjectId, List<GripPoint>>();

	private GripPoint m_ᜂ = null;

	private ObjectId m_ᜃ = ObjectId.Null;

	private int m_ᜄ = -1;

	[SpecialName]
	internal GripPoint ᜃ()
	{
		return this.m_ᜂ;
	}

	[SpecialName]
	internal ObjectId ᜀ()
	{
		return this.m_ᜃ;
	}

	[SpecialName]
	internal int ᜁ()
	{
		return this.m_ᜄ;
	}

	public ᜈ(_1757 A_0)
	{
		this.m_ᜀ = A_0;
	}

	internal void ᜂ()
	{
		switch (0)
		{
		}
		IEnumerator<Selection> enumerator = default;
		Selection current = default;
		List<GripPoint> gripPoints = default;
		bool flag4 = default;
		Entity entity = default;
		bool flag3 = default;
		DBObject dBObject = default;
		bool flag2 = default;
		bool flag5 = default;
		while (true)
		{
			Document document = this.m_ᜀ.get_document() as Document;
			bool flag = document.selections.Count == 0;
			if (true)
			{
			}
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					if (flag)
					{
						num = 1;
						continue;
					}
					Dictionary<ObjectId, List<GripPoint>> dictionary = this.m_ᜁ;
					this.m_ᜁ = new Dictionary<ObjectId, List<GripPoint>>();
					enumerator = document.selections.GetEnumerator();
					num = 2;
					continue;
				}
				case 2:
					try
					{
						num = 0;
						while (true)
						{
							int num2;
							switch (num)
							{
							case 10:
								this.m_ᜁ[current.objectId] = gripPoints;
								num = 14;
								break;
							case 15:
								if (flag4)
								{
									num = 4;
									break;
								}
								gripPoints = entity.GetGripPoints();
								num = 8;
								break;
							case 4:
								num = 17;
								break;
							case 11:
								num2 = 0;
								goto IL_022b;
							case 7:
								if (!flag3)
								{
									entity = dBObject as Entity;
									flag4 = entity == null;
									num = 15;
								}
								else
								{
									num = 9;
								}
								break;
							case 20:
								num = 2;
								break;
							case 14:
								num = 13;
								break;
							case 9:
								num = 5;
								break;
							case 8:
								num = ((gripPoints != null) ? 1 : 11);
								break;
							case 6:
								if (!flag2)
								{
									dBObject = document.database.GetObject(current.objectId);
									flag3 = dBObject == null;
									num = 7;
								}
								else
								{
									num = 20;
								}
								break;
							case 16:
								if (flag5)
								{
									num = 10;
									break;
								}
								goto case 14;
							case 1:
								num = 19;
								break;
							case 19:
								num2 = ((gripPoints.Count > 0) ? 1 : 0);
								goto IL_022b;
							default:
								num = 12;
								break;
							case 12:
								if (enumerator.MoveNext())
								{
									current = enumerator.Current;
									flag2 = current.objectId == ObjectId.Null;
									num = 6;
								}
								else
								{
									num = 3;
								}
								break;
							case 3:
								num = 18;
								break;
							case 18:
								return;
								IL_022b:
								flag5 = (byte)num2 != 0;
								num = 16;
								break;
							}
						}
					}
					finally
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							default:
								if (enumerator != null)
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								enumerator.Dispose();
								num = 1;
								continue;
							case 1:
								break;
							}
							break;
						}
					}
				case 1:
					this.m_ᜁ.Clear();
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	internal void ᜄ()
	{
		this.m_ᜁ.Clear();
	}

	internal void ᜀ(Graphics A_0)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			using Dictionary<ObjectId, List<GripPoint>>.Enumerator enumerator = this.m_ᜁ.GetEnumerator();
			int num = 13;
			KeyValuePair<ObjectId, List<GripPoint>> current = default;
			int num2 = default;
			Vector2 vector2 = default;
			Vector2 vector = default;
			List<int> list = default;
			int num3 = default;
			List<GripPoint>.Enumerator enumerator2 = default;
			bool flag6 = default;
			bool flag5 = default;
			bool flag4 = default;
			bool flag3 = default;
			Vector2 a_ = default;
			double num4 = default;
			double num5 = default;
			bool flag2 = default;
			bool flag = default;
			while (true)
			{
				int num6;
				switch (num)
				{
				case 28:
				{
					Vector2 position = current.Value[num2 - 1].position;
					Vector2 position2 = current.Value[num2].position;
					Vector2 position3 = current.Value[num2 + 1].position;
					vector2 = position2 - position;
					vector = position2 - position3;
					num = 4;
					break;
				}
				case 4:
					if (Math.Abs(vector2.x) <= 0.5)
					{
						num = 11;
						break;
					}
					goto case 9;
				case 10:
				case 23:
					num = 7;
					break;
				case 2:
					num = 22;
					break;
				case 22:
					num6 = ((Math.Abs(vector.y) <= 0.5) ? 1 : 0);
					goto IL_0277;
				case 26:
					list.Add(1);
					num = 23;
					break;
				case 8:
					list.Add(1);
					num = 0;
					break;
				case 16:
					num3 = 0;
					enumerator2 = current.Value.GetEnumerator();
					num = 12;
					break;
				case 27:
					num6 = 0;
					goto IL_0277;
				case 14:
					num6 = 1;
					goto IL_0277;
				case 9:
					num = 19;
					break;
				case 19:
					num = ((Math.Abs(vector.x) <= 0.5) ? 2 : 27);
					break;
				case 20:
					if (!flag6)
					{
						list.Add(0);
						num = 10;
					}
					else
					{
						num = 26;
					}
					break;
				case 15:
				case 25:
					flag5 = num2 < current.Value.Count;
					num = 29;
					break;
				case 29:
					if (!flag5)
					{
						num = 16;
						break;
					}
					flag4 = num2 == 0;
					num = 21;
					break;
				case 11:
					num = 1;
					break;
				case 1:
					num = ((!(Math.Abs(vector2.y) <= 0.5)) ? 9 : 14);
					break;
				case 21:
					if (flag4)
					{
						num = 8;
						break;
					}
					flag3 = num2 < current.Value.Count - 1;
					num = 17;
					break;
				case 17:
					if (!flag3)
					{
						list.Add(1);
						num = 24;
					}
					else
					{
						num = 28;
					}
					break;
				case 0:
				case 7:
				case 24:
					num2++;
					num = 25;
					break;
				case 12:
					try
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
								num = 6;
								continue;
							case 1:
								this.m_ᜀ._1718(A_0, ᜰ.ᜀ().ᜀ(Color.Blue), a_, num4, num5, _171C.ᜁ);
								num = 0;
								continue;
							case 6:
							case 7:
								num3++;
								num = 8;
								continue;
							case 11:
								this.m_ᜀ._1718(A_0, ᜰ.ᜀ().ᜀ(Color.Blue), a_, num4, num5, _171C.ᜁ);
								num = 7;
								continue;
							case 3:
								if (flag2)
								{
									num = 1;
									continue;
								}
								goto case 0;
							default:
								num = 5;
								continue;
							case 5:
							{
								if (!enumerator2.MoveNext())
								{
									num = 10;
									continue;
								}
								GripPoint current2 = enumerator2.Current;
								num4 = 10.0;
								num5 = 10.0;
								a_ = this.m_ᜀ.ModelToCanvas(current2.position);
								a_.x -= num4 / 2.0;
								a_.y -= num5 / 2.0;
								flag = num3 >= list.Count;
								num = 4;
								continue;
							}
							case 4:
								if (!flag)
								{
									flag2 = list[num3] == 1;
									num = 3;
								}
								else
								{
									num = 11;
								}
								continue;
							case 10:
								num = 9;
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
					num = 5;
					break;
				default:
					num = 6;
					break;
				case 6:
					if (enumerator.MoveNext())
					{
						current = enumerator.Current;
						list = new List<int>();
						num2 = 0;
						num = 15;
					}
					else
					{
						num = 18;
					}
					break;
				case 18:
					num = 3;
					break;
				case 3:
					return;
					IL_0277:
					flag6 = (byte)num6 != 0;
					num = 20;
					break;
				}
			}
		}
		}
	}

	internal Vector2 ᜀ(Vector2 A_0)
	{
		Vector2 result = default;
		switch (0)
		{
		default:
			{
				Vector2 vector = this.m_ᜀ.CanvasToModel(A_0);
				Dictionary<ObjectId, List<GripPoint>>.Enumerator enumerator = this.m_ᜁ.GetEnumerator();
				try
				{
					int num = 2;
					KeyValuePair<ObjectId, List<GripPoint>> current2 = default;
					int num2 = default;
					List<GripPoint>.Enumerator enumerator2 = default;
					bool flag = default;
					GripPoint current = default;
					while (true)
					{
						switch (num)
						{
						default:
							num = 5;
							continue;
						case 5:
							if (!enumerator.MoveNext())
							{
								num = 4;
								continue;
							}
							current2 = enumerator.Current;
							num2 = -1;
							enumerator2 = current2.Value.GetEnumerator();
							num = 0;
							continue;
						case 0:
							try
							{
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 6:
										break;
									case 3:
										num = ((!flag) ? 2 : 5);
										continue;
									default:
										num = 0;
										continue;
									case 0:
										if (enumerator2.MoveNext())
										{
											current = enumerator2.Current;
											num2++;
											double num3 = 10.0;
											double num4 = 10.0;
											Vector2 location = this.m_ᜀ.ModelToCanvas(current.position);
											location.x -= num3 / 2.0;
											location.y -= num4 / 2.0;
											Rectangle2 a_ = new Rectangle2(location, num3, num4);
											flag = ᜅ.ᜀ(A_0, a_);
											num = 3;
										}
										else
										{
											num = 7;
										}
										continue;
									case 5:
										this.m_ᜂ = current;
										this.m_ᜃ = current2.Key;
										this.m_ᜄ = num2;
										result = current.position;
										num = 4;
										continue;
									case 4:
										goto end_IL_00cf;
									case 7:
										num = 6;
										continue;
									}
									break;
								}
								goto IL_00c3;
								end_IL_00cf:;
							}
							finally
							{
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							}
							goto IL_0252;
						case 4:
							num = 1;
							continue;
						case 1:
							break;
							IL_00c3:
							num = 3;
							continue;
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
				this.m_ᜂ = null;
				this.m_ᜃ = ObjectId.Null;
				this.m_ᜄ = -1;
				result = vector;
				goto IL_0252;
			}
			IL_0252:
			return result;
		}
	}
}
