using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using MatterLib;

[CompilerGenerated]
[DebuggerDisplay("\\{ DistanceFromOrigin = {DistanceFromOrigin}, X = {X}, Y = {Y}, Z = {Z} }", Type = "<Anonymous Type>")]
internal sealed class ᜱ<ᜀ, ᜁ, ᜂ, ᜃ>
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
	public ᜀ ᜅ()
	{
		return this.ᜀ;
	}

	[SpecialName]
	public ᜁ ᜇ()
	{
		return this.ᜁ;
	}

	[SpecialName]
	public ᜂ ᜆ()
	{
		return this.ᜂ;
	}

	[SpecialName]
	public ᜃ ᜄ()
	{
		return this.ᜃ;
	}

	[DebuggerHidden]
	public ᜱ(ᜀ A_0, ᜁ A_1, ᜂ A_2, ᜃ A_3)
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
			global::ᜱ<ᜀ, ᜁ, ᜂ, ᜃ> ᜱ2 = value as global::ᜱ<ᜀ, ᜁ, ᜂ, ᜃ>;
			int num = 2;
			while (true)
			{
				int result;
				switch (num)
				{
				case 2:
					num = ((this == ᜱ2) ? 10 : 6);
					continue;
				case 3:
					if (true)
					{
					}
					result = 0;
					goto IL_0159;
				case 7:
					num = 1;
					continue;
				case 1:
					result = (EqualityComparer<ᜃ>.Default.Equals(this.ᜃ, ᜱ2.ᜃ) ? 1 : 0);
					goto IL_0159;
				case 8:
					num = 9;
					continue;
				case 9:
					if (EqualityComparer<ᜀ>.Default.Equals(this.ᜀ, ᜱ2.ᜀ))
					{
						num = 11;
						continue;
					}
					goto IL_0059;
				case 10:
					result = 1;
					goto IL_0159;
				case 6:
					num = 4;
					continue;
				case 4:
					if (ᜱ2 != null)
					{
						num = 8;
						continue;
					}
					goto IL_0059;
				case 12:
					num = 5;
					continue;
				case 5:
					if (EqualityComparer<ᜂ>.Default.Equals(this.ᜂ, ᜱ2.ᜂ))
					{
						num = 7;
						continue;
					}
					goto IL_0059;
				case 11:
					num = 0;
					continue;
				case 0:
					{
						if (EqualityComparer<ᜁ>.Default.Equals(this.ᜁ, ᜱ2.ᜁ))
						{
							num = 12;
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
		return (((unchecked(1504967152 * -1521134295) + EqualityComparer<ᜀ>.Default.GetHashCode(this.ᜀ)) * -1521134295 + EqualityComparer<ᜁ>.Default.GetHashCode(this.ᜁ)) * -1521134295 + EqualityComparer<ᜂ>.Default.GetHashCode(this.ᜂ)) * -1521134295 + EqualityComparer<ᜃ>.Default.GetHashCode(this.ᜃ);
	}

	[DebuggerHidden]
	public override string ToString()
	{
		int a_ = 0;
		if (true)
		{
		}
		string format = Vector3FloatEx.b("듎\uaad0\uf3d2釔뻖\uaad8꿚볜뇞苠蛢ꏤ闦蛨蛪ꋬ鷮飰铲鳴駶\ud9f8웺\uddfc蓾\u3100縂⤄✆儈⬊「⼎樐−栔㬖㤘䈚㴜∞Ġ堢ᜤ娦Ԩପ眬༮రጲ临ж䐸\u1b3a䀼䈾", a_);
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
