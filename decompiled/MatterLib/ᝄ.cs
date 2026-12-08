using System.Runtime.CompilerServices;

[CompilerGenerated]
internal sealed class ᝄ
{
	internal static uint ᜀ(string A_0)
	{
		int num = 2;
		int num3 = default;
		uint num2 = default;
		while (true)
		{
			switch (num)
			{
			default:
				if (A_0 != null)
				{
					if (true)
					{
					}
					num = 6;
					continue;
				}
				break;
			case 0:
			case 1:
				num = 3;
				continue;
			case 3:
				if (num3 < A_0.Length)
				{
					num = 4;
					continue;
				}
				break;
			case 5:
				num2 = (A_0[num3] ^ num2) * 16777619;
				num3++;
				num = 0;
				continue;
			case 6:
				num2 = 2166136261u;
				num3 = 0;
				num = 1;
				continue;
			case 4:
				num = 5;
				continue;
			}
			break;
		}
		return num2;
	}
}
