using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using MatterLib;

[DebuggerDisplay("\\{ X = {X}, Y = {Y}, Z = {Z}, W = {W} }", Type = "<Anonymous Type>")]
[CompilerGenerated]
internal sealed class ᜏ<ᜀ, ᜁ, ᜂ, ᜃ>
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly ᜀ ᜀ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly ᜁ ᜁ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly ᜂ ᜂ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly ᜃ ᜃ;

	[SpecialName]
	public ᜀ ᜇ()
	{
		return this.ᜀ;
	}

	[SpecialName]
	public ᜁ ᜆ()
	{
		return this.ᜁ;
	}

	[SpecialName]
	public ᜂ ᜄ()
	{
		return this.ᜂ;
	}

	[SpecialName]
	public ᜃ ᜅ()
	{
		return this.ᜃ;
	}

	[DebuggerHidden]
	public ᜏ(ᜀ A_0, ᜁ A_1, ᜂ A_2, ᜃ A_3)
	{
		this.ᜀ = A_0;
		this.ᜁ = A_1;
		this.ᜂ = A_2;
		this.ᜃ = A_3;
	}

	[DebuggerHidden]
	public override bool Equals(object value)
	{
		while (true)
		{
			global::ᜏ<ᜀ, ᜁ, ᜂ, ᜃ> ᜏ2 = value as global::ᜏ<ᜀ, ᜁ, ᜂ, ᜃ>;
			int num = 1;
			while (true)
			{
				int result;
				switch (num)
				{
				case 1:
					num = ((this == ᜏ2) ? 7 : 0);
					continue;
				case 3:
					if (true)
					{
					}
					result = 0;
					goto IL_0159;
				case 4:
					num = 12;
					continue;
				case 12:
					result = (EqualityComparer<ᜃ>.Default.Equals(this.ᜃ, ᜏ2.ᜃ) ? 1 : 0);
					goto IL_0159;
				case 2:
					num = 10;
					continue;
				case 10:
					if (EqualityComparer<ᜀ>.Default.Equals(this.ᜀ, ᜏ2.ᜀ))
					{
						num = 6;
						continue;
					}
					goto IL_0059;
				case 7:
					result = 1;
					goto IL_0159;
				case 0:
					num = 8;
					continue;
				case 8:
					if (ᜏ2 != null)
					{
						num = 2;
						continue;
					}
					goto IL_0059;
				case 11:
					num = 5;
					continue;
				case 5:
					if (EqualityComparer<ᜂ>.Default.Equals(this.ᜂ, ᜏ2.ᜂ))
					{
						num = 4;
						continue;
					}
					goto IL_0059;
				case 6:
					num = 9;
					continue;
				case 9:
					{
						if (EqualityComparer<ᜁ>.Default.Equals(this.ᜁ, ᜏ2.ᜁ))
						{
							num = 11;
							continue;
						}
						goto IL_0059;
					}
					IL_0159:
					return (byte)result != 0;
					IL_0059:
					num = 3;
					continue;
				}
				break;
			}
		}
	}

	[DebuggerHidden]
	public override int GetHashCode()
	{
		if (true)
		{
		}
		return (((unchecked(-473237438 * -1521134295) + EqualityComparer<ᜀ>.Default.GetHashCode(this.ᜀ)) * -1521134295 + EqualityComparer<ᜁ>.Default.GetHashCode(this.ᜁ)) * -1521134295 + EqualityComparer<ᜂ>.Default.GetHashCode(this.ᜂ)) * -1521134295 + EqualityComparer<ᜃ>.Default.GetHashCode(this.ᜃ);
	}

	[DebuggerHidden]
	public override string ToString()
	{
		int a_ = 5;
		if (true)
		{
		}
		string format = Vector3FloatEx.b("꿓귕\uf8d7苙ﳛ\ue3dd샟駡퓣鯥쓧쫩뗫컭췯틱迳쟵藷훹\udcfbꓽ\u20ff㼁␃紅㨇眉\u200b⸍䜏㈑⤓㘕挗⤙愛㸝崟弡", a_);
		object[] array = new object[4];
		ᜀ val = this.ᜀ;
		array[0] = ((val != null) ? val.ToString() : null);
		ᜁ val2 = this.ᜁ;
		array[1] = ((val2 != null) ? val2.ToString() : null);
		ᜂ val3 = this.ᜂ;
		array[2] = ((val3 != null) ? val3.ToString() : null);
		ᜃ val4 = this.ᜃ;
		array[3] = ((val4 != null) ? val4.ToString() : null);
		return string.Format(null, format, array);
	}
}
