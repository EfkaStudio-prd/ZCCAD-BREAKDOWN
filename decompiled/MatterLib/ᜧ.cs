using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using MatterLib;

[CompilerGenerated]
[DebuggerDisplay("\\{ X = {X}, Y = {Y} }", Type = "<Anonymous Type>")]
internal sealed class ᜧ<ᜀ, ᜁ>
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly ᜀ ᜀ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly ᜁ ᜁ;

	[SpecialName]
	public ᜀ ᜃ()
	{
		return this.ᜀ;
	}

	[SpecialName]
	public ᜁ ᜂ()
	{
		return this.ᜁ;
	}

	[DebuggerHidden]
	public ᜧ(ᜀ A_0, ᜁ A_1)
	{
		this.ᜀ = A_0;
		this.ᜁ = A_1;
	}

	[DebuggerHidden]
	public override bool Equals(object value)
	{
		while (true)
		{
			global::ᜧ<ᜀ, ᜁ> ᜧ2 = value as global::ᜧ<ᜀ, ᜁ>;
			int num = 5;
			while (true)
			{
				int result;
				switch (num)
				{
				case 5:
					num = ((this == ᜧ2) ? 8 : 0);
					continue;
				case 0:
					if (true)
					{
					}
					num = 3;
					continue;
				case 8:
					result = 1;
					goto IL_00d7;
				case 7:
					num = 4;
					continue;
				case 4:
					result = (EqualityComparer<ᜁ>.Default.Equals(this.ᜁ, ᜧ2.ᜁ) ? 1 : 0);
					goto IL_00d7;
				case 3:
					if (ᜧ2 != null)
					{
						num = 6;
						continue;
					}
					goto IL_0099;
				case 2:
					result = 0;
					goto IL_00d7;
				case 6:
					num = 1;
					continue;
				case 1:
					{
						if (EqualityComparer<ᜀ>.Default.Equals(this.ᜀ, ᜧ2.ᜀ))
						{
							num = 7;
							continue;
						}
						goto IL_0099;
					}
					IL_0099:
					num = 2;
					continue;
					IL_00d7:
					return (byte)result != 0;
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
		return (unchecked(1614892393 * -1521134295) + EqualityComparer<ᜀ>.Default.GetHashCode(this.ᜀ)) * -1521134295 + EqualityComparer<ᜁ>.Default.GetHashCode(this.ᜁ);
	}

	[DebuggerHidden]
	public override string ToString()
	{
		int a_ = 19;
		if (true)
		{
		}
		string format = Vector3FloatEx.b("駡鿣웥냧쫩퇫컭误싱觳\udaf5\ud8f7ꏹ\udcfb쏽\u20ff礁㔃笅⠇眉焋", a_);
		object[] array = new object[2];
		ᜀ val = this.ᜀ;
		array[0] = ((val != null) ? val.ToString() : null);
		ᜁ val2 = this.ᜁ;
		array[1] = ((val2 != null) ? val2.ToString() : null);
		return string.Format(null, format, array);
	}
}
