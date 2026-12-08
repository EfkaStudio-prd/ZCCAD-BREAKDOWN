using System.Collections.Generic;

internal class ᜍ
{
	private abstract class ᜁ
	{
		public abstract _1752 _171B();
	}

	private class ᜀ<ᜀ> : ᜁ where ᜀ : _1752, new()
	{
		public override _1752 _171B()
		{
			return new ᜀ();
		}
	}

	private Dictionary<string, ᜁ> m_ᜀ = new Dictionary<string, ᜁ>();

	private void ᜀ(string A_0, ᜁ A_1)
	{
		this.m_ᜀ[A_0] = A_1;
	}

	public ᜍ()
	{
		ᜀ(_1716.ᜀ, new ᜀ<ᝌ>());
		ᜀ(_1716.ᜁ, new ᜀ<ᜡ>());
		ᜀ(_1716.ᜂ, new ᜀ<_173D>());
		ᜀ(_1716.ᜃ, new ᜀ<_173E>());
		ᜀ(_1716.ᜄ, new ᜀ<_1756>());
		ᜀ(_1716.ᜅ, new ᜀ<_1715>());
		ᜀ(_1716.ᜆ, new ᜀ<ᜇ>());
		ᜀ(_1716.ᜇ, new ᜀ<ᝋ>());
		ᜀ(_1716.ᜏ, new ᜀ<ᜑ>());
		ᜀ(_1716.ᜐ, new ᜀ<ᜀ>());
		ᜀ(_1716.ᜑ, new ᜀ<_1738>());
		ᜀ(_1716._1712, new ᜀ<_1753>());
		ᜀ(_1716._1713, new ᜀ<ᜆ>());
		ᜀ(_1716._1714, new ᜀ<ᝀ>());
		ᜀ(_1716._1715, new ᜀ<ᝅ>());
	}

	public _1752 ᜀ(string A_0)
	{
		_1752 result = default;
		while (true)
		{
			bool flag = this.m_ᜀ.ContainsKey(A_0);
			if (true)
			{
			}
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flag)
					{
						num = 0;
						continue;
					}
					result = null;
					num = 1;
					continue;
				case 0:
					result = this.m_ᜀ[A_0]._171B();
					num = 3;
					continue;
				case 1:
				case 3:
					return result;
				}
				break;
			}
		}
	}
}
