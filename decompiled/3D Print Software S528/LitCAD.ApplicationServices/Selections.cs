using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using LitCAD.DatabaseServices;
using LitMath;

namespace LitCAD.ApplicationServices;

public class Selections : IEnumerable<Selection>
{
	internal delegate void ᜀ();

	private Dictionary<ObjectId, Selection> m_ᜀ = new Dictionary<ObjectId, Selection>();

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private ᜀ m_ᜁ;

	public int Count => this.m_ᜀ.Count;

	internal event ᜀ changed
	{
		[CompilerGenerated]
		add
		{
			ᜀ ᜀ3 = default;
			while (true)
			{
				if (true)
				{
				}
				ᜀ ᜀ2 = this.m_ᜁ;
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						ᜀ3 = ᜀ2;
						ᜀ value2 = (ᜀ)Delegate.Combine(ᜀ3, value);
						ᜀ2 = Interlocked.CompareExchange(ref this.m_ᜁ, value2, ᜀ3);
						num = 0;
						continue;
					}
					case 0:
						if ((object)ᜀ2 == ᜀ3)
						{
							num = 2;
							continue;
						}
						goto case 1;
					case 2:
						return;
					}
					break;
				}
			}
		}
		[CompilerGenerated]
		remove
		{
			ᜀ ᜀ3 = default;
			while (true)
			{
				if (true)
				{
				}
				ᜀ ᜀ2 = this.m_ᜁ;
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						ᜀ3 = ᜀ2;
						ᜀ value2 = (ᜀ)Delegate.Remove(ᜀ3, value);
						ᜀ2 = Interlocked.CompareExchange(ref this.m_ᜁ, value2, ᜀ3);
						num = 2;
						continue;
					}
					case 2:
						if ((object)ᜀ2 == ᜀ3)
						{
							num = 0;
							continue;
						}
						goto case 1;
					case 0:
						return;
					}
					break;
				}
			}
		}
	}

	internal Selections()
	{
	}

	public bool IsObjectSelected(ObjectId objectId)
	{
		return this.m_ᜀ.ContainsKey(objectId);
	}

	private void ᜂ(Selection A_0)
	{
		while (true)
		{
			this.m_ᜀ[A_0.objectId] = A_0;
			bool flag = this.m_ᜁ != null;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					this.m_ᜁ();
					if (true)
					{
					}
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	private void ᜁ(IEnumerable<Selection> A_0)
	{
		bool flag = default;
		while (true)
		{
			IEnumerator<Selection> enumerator = A_0.GetEnumerator();
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flag)
					{
						num = 1;
						continue;
					}
					return;
				case 3:
					try
					{
						num = 4;
						while (true)
						{
							switch (num)
							{
							default:
								num = 0;
								continue;
							case 0:
								if (enumerator.MoveNext())
								{
									Selection current = enumerator.Current;
									this.m_ᜀ[current.objectId] = current;
									num = 1;
								}
								else
								{
									num = 2;
								}
								continue;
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
					flag = this.m_ᜁ != null;
					num = 2;
					continue;
				case 1:
					this.m_ᜁ();
					if (true)
					{
					}
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	private void ᜁ(Selection A_0)
	{
		while (true)
		{
			this.m_ᜀ.Remove(A_0.objectId);
			bool flag = this.m_ᜁ != null;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					if (true)
					{
					}
					this.m_ᜁ();
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	private void ᜀ(IEnumerable<Selection> A_0)
	{
		bool flag = default;
		while (true)
		{
			IEnumerator<Selection> enumerator = A_0.GetEnumerator();
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (true)
					{
					}
					try
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								num = 3;
								continue;
							case 3:
								if (enumerator.MoveNext())
								{
									Selection current = enumerator.Current;
									this.m_ᜀ.Remove(current.objectId);
									num = 4;
								}
								else
								{
									num = 2;
								}
								continue;
							case 2:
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
						num = 2;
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
								num = 0;
								continue;
							case 0:
								break;
							}
							break;
						}
					}
					flag = this.m_ᜁ != null;
					num = 1;
					continue;
				case 1:
					if (flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					this.m_ᜁ();
					num = 3;
					continue;
				case 3:
					return;
				}
				break;
			}
		}
	}

	private bool ᜀ(Selection A_0)
	{
		bool flag2 = default;
		bool result = default;
		while (true)
		{
			bool flag = A_0.objectId == ObjectId.Null;
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (flag)
					{
						if (true)
						{
						}
						num = 4;
					}
					else
					{
						flag2 = IsObjectSelected(A_0.objectId);
						num = 1;
					}
					continue;
				case 6:
					result = false;
					num = 5;
					continue;
				case 1:
					if (flag2)
					{
						num = 6;
						continue;
					}
					result = true;
					num = 2;
					continue;
				case 4:
					result = false;
					num = 0;
					continue;
				case 0:
				case 2:
				case 5:
					return result;
				}
				break;
			}
		}
	}

	public bool Add(Selection sel)
	{
		bool result = default;
		while (true)
		{
			bool flag = ᜀ(sel);
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 2;
						continue;
					}
					result = false;
					if (true)
					{
					}
					num = 3;
					continue;
				case 2:
					ᜂ(sel);
					result = true;
					num = 0;
					continue;
				case 0:
				case 3:
					return result;
				}
				break;
			}
		}
	}

	public bool Add(IEnumerable<Selection> sels)
	{
		switch (0)
		{
		}
		bool result = default;
		bool flag2 = default;
		Selection current = default;
		bool flag = default;
		while (true)
		{
			List<Selection> list = new List<Selection>();
			IEnumerator<Selection> enumerator = sels.GetEnumerator();
			if (true)
			{
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					ᜁ(list);
					result = true;
					num = 1;
					continue;
				case 3:
					if (flag2)
					{
						num = 2;
						continue;
					}
					result = false;
					num = 4;
					continue;
				case 0:
					try
					{
						num = 6;
						while (true)
						{
							switch (num)
							{
							case 4:
								num = 7;
								continue;
							default:
								num = 1;
								continue;
							case 1:
								if (!enumerator.MoveNext())
								{
									num = 5;
									continue;
								}
								current = enumerator.Current;
								flag = ᜀ(current);
								num = 0;
								continue;
							case 3:
								list.Add(current);
								num = 4;
								continue;
							case 0:
								if (flag)
								{
									num = 3;
									continue;
								}
								goto case 4;
							case 5:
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
						num = 2;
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
								num = 0;
								continue;
							case 0:
								break;
							}
							break;
						}
					}
					flag2 = list.Count > 0;
					num = 3;
					continue;
				case 1:
				case 4:
					return result;
				}
				break;
			}
		}
	}

	public bool Add(ObjectId objectId)
	{
		bool result = Add(new Selection(objectId, new Vector2(0.0, 0.0)));
		if (true)
		{
		}
		return result;
	}

	public bool Remove(Selection selection)
	{
		bool flag2 = default;
		bool result = default;
		while (true)
		{
			bool flag = selection.objectId == ObjectId.Null;
			int num = 6;
			while (true)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 6:
					if (flag)
					{
						num = 4;
						continue;
					}
					flag2 = IsObjectSelected(selection.objectId);
					num = 1;
					continue;
				case 5:
					ᜁ(selection);
					result = true;
					num = 3;
					continue;
				case 1:
					if (flag2)
					{
						num = 5;
						continue;
					}
					result = false;
					num = 0;
					continue;
				case 4:
					result = false;
					num = 2;
					continue;
				case 0:
				case 2:
				case 3:
					return result;
				}
				break;
			}
		}
	}

	public bool Remove(IEnumerable<Selection> sels)
	{
		switch (0)
		{
		}
		bool result = default;
		bool flag2 = default;
		Selection current = default;
		bool flag = default;
		while (true)
		{
			List<Selection> list = new List<Selection>();
			IEnumerator<Selection> enumerator = sels.GetEnumerator();
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (true)
					{
					}
					ᜀ(list);
					result = true;
					num = 4;
					continue;
				case 0:
					if (flag2)
					{
						num = 3;
						continue;
					}
					result = false;
					num = 2;
					continue;
				case 1:
					try
					{
						num = 3;
						while (true)
						{
							switch (num)
							{
							case 2:
								num = 4;
								continue;
							default:
								num = 0;
								continue;
							case 0:
								if (!enumerator.MoveNext())
								{
									num = 5;
									continue;
								}
								current = enumerator.Current;
								flag = IsObjectSelected(current.objectId);
								num = 7;
								continue;
							case 6:
								list.Add(current);
								num = 2;
								continue;
							case 7:
								if (flag)
								{
									num = 6;
									continue;
								}
								goto case 2;
							case 5:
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
					flag2 = list.Count > 0;
					num = 0;
					continue;
				case 2:
				case 4:
					return result;
				}
				break;
			}
		}
	}

	public bool Remove(ObjectId objectId)
	{
		if (true)
		{
		}
		return Remove(new Selection(objectId, new Vector2(0.0, 0.0)));
	}

	public void Clear()
	{
		bool flag2 = default;
		while (true)
		{
			bool flag = this.m_ᜀ.Count > 0;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						if (true)
						{
						}
						num = 2;
						continue;
					}
					return;
				case 4:
					num = 1;
					continue;
				case 1:
					return;
				case 3:
					this.m_ᜁ();
					num = 4;
					continue;
				case 2:
					this.m_ᜀ.Clear();
					flag2 = this.m_ᜁ != null;
					num = 5;
					continue;
				case 5:
					if (flag2)
					{
						num = 3;
						continue;
					}
					goto case 4;
				}
				break;
			}
		}
	}

	public IEnumerator<Selection> GetEnumerator()
	{
		return this.m_ᜀ.Values.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	internal static string b(string A_0, int A_1)
	{
		char[] array = A_0.ToCharArray();
		int num = 1037016161 + A_1;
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
