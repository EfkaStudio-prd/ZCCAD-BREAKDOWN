using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LitCAD.DatabaseServices;

internal abstract class ᜐ : _1752
{
	[SpecialName]
	protected abstract IEnumerable<Entity> ᜌ();

	public override void ᜃ()
	{
		if (true)
		{
		}
		base.ᜃ();
		base.ᜀ.ᜊ()._1739().Clear();
		ᜊ().ᜀ(A_0: false);
	}

	public override void ᜑ()
	{
		if (true)
		{
		}
		base.ᜀ.ᜊ()._1739().Clear();
		base.ᜑ();
	}

	protected override void ᜄ()
	{
		IEnumerator<Entity> enumerator = ᜌ().GetEnumerator();
		try
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = 2;
					continue;
				case 2:
					if (enumerator.MoveNext())
					{
						Entity current = enumerator.Current;
						ᜉ()._171A(current);
						num = 3;
					}
					else
					{
						num = 0;
					}
					continue;
				case 0:
					num = 4;
					continue;
				case 4:
					break;
				}
				break;
			}
		}
		finally
		{
			int num = 2;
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
		if (1 == 0)
		{
		}
	}

	protected override void ᜅ()
	{
		IEnumerator<Entity> enumerator = ᜌ().GetEnumerator();
		try
		{
			int num = 2;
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
						Entity current = enumerator.Current;
						current.Erase();
						num = 4;
					}
					else
					{
						num = 0;
					}
					continue;
				case 0:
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
			int num = 2;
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
					num = 1;
					continue;
				case 1:
					break;
				}
				break;
			}
		}
		if (1 == 0)
		{
		}
	}
}
