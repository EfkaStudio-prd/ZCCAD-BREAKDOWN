using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LitCAD.DatabaseServices;

internal class ᜮ
{
	private static ᜮ m_ᜀ;

	private Dictionary<Type, Type> ᜁ = new Dictionary<Type, Type>();

	[SpecialName]
	public static ᜮ ᜀ()
	{
		ᜮ result = default;
		while (true)
		{
			bool flag = ᜮ.m_ᜀ == null;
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
					result = ᜮ.m_ᜀ;
					num = 0;
					continue;
				case 2:
					ᜮ.m_ᜀ = new ᜮ();
					num = 1;
					continue;
				case 0:
					return result;
				}
				break;
			}
		}
	}

	private ᜮ()
	{
		ᜀ(typeof(Line), typeof(_173A));
		ᜀ(typeof(Circle), typeof(_171A));
		ᜀ(typeof(Arc), typeof(_1755));
	}

	private void ᜀ(Type A_0, Type A_1)
	{
		ᜁ[A_0] = A_1;
	}

	public _1717 ᜀ(Entity A_0)
	{
		switch (0)
		{
		}
		_1717 result = default;
		while (true)
		{
			Type type = A_0.GetType();
			bool flag = ᜁ.ContainsKey(type);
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
						num = 2;
						continue;
					}
					result = null;
					num = 0;
					continue;
				case 2:
				{
					Type type2 = ᜁ[type];
					result = Activator.CreateInstance(type2, A_0) as _1717;
					num = 3;
					continue;
				}
				case 0:
				case 3:
					return result;
				}
				break;
			}
		}
	}
}
