using System.Security.Cryptography;

internal class _341060260
{
	private RSACryptoServiceProvider _52341748;

	public void _52341746(string _19028790)
	{
		if (-103 + 104 == 0)
		{
		}
		while (true)
		{
			if (39 - 39 == 0)
			{
				RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider();
				if (-112 + 113 != 0)
				{
					_52341748 = rSACryptoServiceProvider;
					if (-89 + 89 == 0)
					{
					}
					goto IL_0066;
				}
				goto IL_001a;
			}
			continue;
			IL_0066:
			while (15 - 14 != 0)
			{
				RSACryptoServiceProvider rSACryptoServiceProvider2 = _52341748;
				if (-18 - -18 != 0)
				{
					continue;
				}
				if (true)
				{
					rSACryptoServiceProvider2.FromXmlString(_19028790);
					if (102 - 102 != 0)
					{
						continue;
					}
				}
				goto IL_001a;
			}
			continue;
			IL_001a:
			if (50 - 49 == 0)
			{
				goto IL_0066;
			}
			break;
		}
	}

	public bool _52341747(byte[] _1561910, byte[] _1561911)
	{
		if (-19 + 20 == 0)
		{
			goto IL_0069;
		}
		goto IL_008f;
		IL_0069:
		bool flag = default;
		bool result = flag;
		if (-66 - -66 != 0)
		{
			goto IL_008f;
		}
		return result;
		IL_008f:
		while (53 + -53 == 0)
		{
			RSACryptoServiceProvider rSACryptoServiceProvider = _52341748;
			if (-1 - -1 == 0)
			{
				if (-78 - -78 != 0)
				{
					break;
				}
				SHA1CryptoServiceProvider halg = new SHA1CryptoServiceProvider();
				if (52 - 51 == 0)
				{
					break;
				}
				if (-18 - -18 != 0)
				{
					break;
				}
				bool flag2 = rSACryptoServiceProvider.VerifyData(_1561910, halg, _1561911);
				if (-79 - -80 == 0)
				{
					break;
				}
				flag = flag2;
				if (true)
				{
					break;
				}
			}
		}
		goto IL_0069;
	}
}
