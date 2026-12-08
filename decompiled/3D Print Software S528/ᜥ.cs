using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LitCAD.ApplicationServices;
using LitCAD.DatabaseServices;
using LitMath;

internal class ᜥ
{
	private _1757 m_ᜀ = null;

	private Dictionary<Type, ᜠ> m_ᜁ = new Dictionary<Type, ᜠ>();

	private Vector2 m_ᜂ = new Vector2(0.0, 0.0);

	private int m_ᜃ = 20;

	private Bounding m_ᜄ = default;

	[SpecialName]
	internal _1757 ᜂ()
	{
		return this.m_ᜀ;
	}

	[SpecialName]
	internal Vector2 ᜃ()
	{
		return this.m_ᜂ;
	}

	[SpecialName]
	internal void ᜀ(Vector2 A_0)
	{
		this.m_ᜂ = A_0;
	}

	[SpecialName]
	internal int ᜁ()
	{
		return this.m_ᜃ;
	}

	[SpecialName]
	internal void ᜀ(int A_0)
	{
		while (true)
		{
			if (true)
			{
			}
			bool flag = this.m_ᜃ != A_0;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					this.m_ᜃ = A_0;
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	[SpecialName]
	internal Bounding ᜄ()
	{
		return this.m_ᜄ;
	}

	private void ᜀ()
	{
		if (true)
		{
		}
		Vector2 center = this.m_ᜀ.CanvasToModel(this.m_ᜂ);
		double num = this.m_ᜀ.CanvasToModel(this.m_ᜃ);
		this.m_ᜄ = new Bounding(center, num, num);
	}

	internal ᜥ(_1757 A_0)
	{
		this.m_ᜀ = A_0;
		ᜀ(typeof(Line), new ᜤ());
		ᜀ(typeof(Xline), new ᝍ());
		ᜀ(typeof(Ray), new _1739());
		ᜀ(typeof(Polyline), new _1719());
		ᜀ(typeof(PolySline), new ᜣ());
		ᜀ(typeof(Circle), new _173F());
		ᜀ(typeof(Arc), new ᜃ());
		ᜀ(typeof(Text), new _1714());
		ᜀ(typeof(CombinateType), new ᜦ());
	}

	private void ᜀ(Type A_0, ᜠ A_1)
	{
		this.m_ᜁ[A_0] = A_1;
	}

	internal List<Selection> ᜀ(Block A_0)
	{
		switch (0)
		{
		}
		IEnumerator<Entity> enumerator = default;
		Entity current = default;
		bool flag2 = default;
		List<Selection> result = default;
		while (true)
		{
			ᜀ();
			List<Selection> list = new List<Selection>();
			bool flag = A_0 == null;
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (flag)
					{
						num = 4;
						continue;
					}
					if (true)
					{
					}
					enumerator = A_0.GetEnumerator();
					num = 0;
					continue;
				case 0:
					try
					{
						num = 7;
						while (true)
						{
							switch (num)
							{
							case 5:
								num = 2;
								continue;
							default:
								num = 3;
								continue;
							case 3:
								if (!enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								current = enumerator.Current;
								flag2 = ᜀ(current);
								num = 0;
								continue;
							case 4:
								list.Add(new Selection
								{
									objectId = current.id,
									position = this.m_ᜀ.CanvasToModel(ᜃ())
								});
								num = 5;
								continue;
							case 0:
								if (flag2)
								{
									num = 4;
									continue;
								}
								goto case 5;
							case 1:
								num = 6;
								continue;
							case 6:
								break;
							}
							break;
						}
					}
					finally
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								if (enumerator != null)
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								enumerator.Dispose();
								num = 1;
								continue;
							case 1:
								break;
							}
							break;
						}
					}
					result = list;
					num = 1;
					continue;
				case 4:
					result = list;
					num = 2;
					continue;
				case 1:
				case 2:
					return result;
				}
				break;
			}
		}
	}

	internal List<Selection> ᜀ(Block A_0, Selections A_1)
	{
		switch (0)
		{
		}
		IEnumerator<Entity> enumerator = default;
		Entity current = default;
		bool flag2 = default;
		bool flag3 = default;
		bool flag4 = default;
		List<Selection> result = default;
		while (true)
		{
			ᜀ();
			List<Selection> list = new List<Selection>();
			bool flag = A_0 == null;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 0;
						continue;
					}
					if (true)
					{
					}
					enumerator = A_0.GetEnumerator();
					num = 4;
					continue;
				case 4:
					try
					{
						num = 13;
						while (true)
						{
							switch (num)
							{
							case 12:
								num = 9;
								continue;
							default:
								num = 5;
								continue;
							case 5:
								if (!enumerator.MoveNext())
								{
									num = 6;
									continue;
								}
								current = enumerator.Current;
								flag2 = A_1.IsObjectSelected(current.id);
								num = 8;
								continue;
							case 0:
								if (flag3)
								{
									num = 3;
									continue;
								}
								goto case 12;
							case 11:
								flag4 = ᜁ(current);
								num = 7;
								continue;
							case 7:
								if (flag4)
								{
									num = 1;
									continue;
								}
								goto case 4;
							case 2:
							case 9:
								num = 10;
								continue;
							case 3:
								list.Add(new Selection
								{
									objectId = current.id,
									position = this.m_ᜀ.CanvasToModel(ᜃ())
								});
								num = 12;
								continue;
							case 1:
								list.Add(new Selection
								{
									objectId = current.id,
									position = this.m_ᜀ.CanvasToModel(ᜃ())
								});
								num = 4;
								continue;
							case 8:
								if (!flag2)
								{
									flag3 = ᜁ(current);
									num = 0;
								}
								else
								{
									num = 11;
								}
								continue;
							case 4:
								num = 2;
								continue;
							case 6:
								num = 14;
								continue;
							case 14:
								break;
							}
							break;
						}
					}
					finally
					{
						num = 1;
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
								num = 2;
								continue;
							case 2:
								break;
							}
							break;
						}
					}
					result = list;
					num = 2;
					continue;
				case 0:
					result = list;
					num = 3;
					continue;
				case 2:
				case 3:
					return result;
				}
				break;
			}
		}
	}

	internal List<Selection> ᜁ(Block A_0, Selections A_1)
	{
		switch (0)
		{
		}
		IEnumerator<Entity> enumerator = default;
		Entity current = default;
		bool flag2 = default;
		bool flag3 = default;
		bool flag4 = default;
		List<Selection> result = default;
		while (true)
		{
			ᜀ();
			List<Selection> list = new List<Selection>();
			bool flag = A_0 == null;
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (flag)
					{
						num = 2;
						continue;
					}
					enumerator = A_0.GetEnumerator();
					num = 0;
					continue;
				case 0:
					try
					{
						num = 4;
						while (true)
						{
							switch (num)
							{
							case 14:
								num = 1;
								continue;
							default:
								num = 10;
								continue;
							case 10:
								if (!enumerator.MoveNext())
								{
									num = 5;
									continue;
								}
								current = enumerator.Current;
								flag2 = A_1.IsObjectSelected(current.id);
								num = 3;
								continue;
							case 2:
								if (flag3)
								{
									num = 7;
									continue;
								}
								goto case 14;
							case 11:
								flag4 = ᜁ(current);
								num = 9;
								continue;
							case 9:
								if (flag4)
								{
									num = 12;
									continue;
								}
								goto case 13;
							case 0:
							case 1:
								num = 6;
								continue;
							case 7:
								list.Add(new Selection
								{
									objectId = current.id,
									position = this.m_ᜀ.CanvasToModel(ᜃ())
								});
								num = 14;
								continue;
							case 12:
								list.Add(new Selection
								{
									objectId = current.id,
									position = this.m_ᜀ.CanvasToModel(ᜃ())
								});
								num = 13;
								continue;
							case 3:
								if (!flag2)
								{
									flag3 = ᜀ(current);
									num = 2;
								}
								else
								{
									num = 11;
								}
								continue;
							case 13:
								num = 0;
								continue;
							case 5:
								num = 8;
								continue;
							case 8:
								break;
							}
							break;
						}
					}
					finally
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								if (enumerator != null)
								{
									num = 1;
									continue;
								}
								break;
							case 1:
								enumerator.Dispose();
								num = 2;
								continue;
							case 2:
								break;
							}
							break;
						}
					}
					if (true)
					{
					}
					result = list;
					num = 4;
					continue;
				case 2:
					result = list;
					num = 1;
					continue;
				case 1:
				case 4:
					return result;
				}
				break;
			}
		}
	}

	private bool ᜁ(Entity A_0)
	{
		bool result = default;
		while (true)
		{
			bool flag = this.m_ᜁ.ContainsKey(A_0.GetType());
			if (true)
			{
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						num = 1;
						continue;
					}
					result = false;
					num = 3;
					continue;
				case 1:
					result = this.m_ᜁ[A_0.GetType()].ᜂ(this, A_0);
					num = 2;
					continue;
				case 2:
				case 3:
					return result;
				}
				break;
			}
		}
	}

	private bool ᜀ(Entity A_0)
	{
		bool result = default;
		while (true)
		{
			bool flag = this.m_ᜁ.ContainsKey(A_0.GetType());
			if (true)
			{
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 0;
						continue;
					}
					result = false;
					num = 3;
					continue;
				case 0:
					result = this.m_ᜁ[A_0.GetType()].ᜁ(this, A_0);
					num = 2;
					continue;
				case 2:
				case 3:
					return result;
				}
				break;
			}
		}
	}
}
