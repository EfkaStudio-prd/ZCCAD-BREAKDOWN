using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LitCAD.DatabaseServices;

internal class ᝆ
{
	private static ᝆ m_ᜀ;

	private Dictionary<Type, ᝑ> m_ᜁ = new Dictionary<Type, ᝑ>();

	[SpecialName]
	internal static ᝆ ᜁ()
	{
		ᝆ result = default;
		while (true)
		{
			bool flag = ᝆ.m_ᜀ == null;
			if (true)
			{
			}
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
					goto case 1;
				case 1:
					result = ᝆ.m_ᜀ;
					num = 0;
					continue;
				case 2:
					ᝆ.m_ᜀ = new ᝆ();
					num = 1;
					continue;
				case 0:
					return result;
				}
				break;
			}
		}
	}

	private ᝆ()
	{
		ᜀ();
	}

	private void ᜀ()
	{
		if (true)
		{
		}
		ᜀ(typeof(Line), new ᜄ());
		ᜀ(typeof(Xline), new _173C());
		ᜀ(typeof(Ray), new ᝏ());
		ᜀ(typeof(Polyline), new ᝇ());
		ᜀ(typeof(PolySline), new _171D());
		ᜀ(typeof(CombinateType), new ᜁ());
		ᜀ(typeof(Circle), new ᝐ());
		ᜀ(typeof(Arc), new _1759());
		ᜀ(typeof(Text), new ᜪ());
	}

	private void ᜀ(Type A_0, ᝑ A_1)
	{
		this.m_ᜁ[A_0] = A_1;
	}

	internal bool ᜀ(Bounding A_0, Entity A_1)
	{
		bool result = default;
		while (true)
		{
			bool flag = this.m_ᜁ.ContainsKey(A_1.GetType());
			int num = 2;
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
					result = false;
					num = 0;
					continue;
				case 1:
					result = this.m_ᜁ[A_1.GetType()].ᜀ(A_0, A_1);
					if (true)
					{
					}
					num = 3;
					continue;
				case 0:
				case 3:
					return result;
				}
				break;
			}
		}
	}

	internal bool ᜁ(Bounding A_0, Entity A_1)
	{
		bool result = default;
		while (true)
		{
			bool flag = this.m_ᜁ.ContainsKey(A_1.GetType());
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 3;
						continue;
					}
					result = false;
					num = 2;
					continue;
				case 3:
					result = this.m_ᜁ[A_1.GetType()].ᜁ(A_0, A_1);
					if (true)
					{
					}
					num = 0;
					continue;
				case 0:
				case 2:
					return result;
				}
				break;
			}
		}
	}
}
