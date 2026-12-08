using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using LitCAD.DatabaseServices;

internal class ᜇ : ᜐ
{
	private new enum ᜀ
	{
		ᜀ = 1,
		ᜁ
	}

	private new Circle m_ᜀ = null;

	private new ᜀ ᜁ = global::ᜇ.ᜀ.ᜀ;

	[SpecialName]
	protected override IEnumerable<Entity> ᜌ()
	{
		if (true)
		{
		}
		return new Circle[1] { this.m_ᜀ };
	}

	public override void ᜃ()
	{
		if (true)
		{
		}
		base.ᜃ();
		ᜁ = global::ᜇ.ᜀ.ᜀ;
		ᜊ().ᜀ(_171E.ᜀ.ᜂ);
	}

	public override _1752.ᜀ ᜆ(MouseEventArgs A_0)
	{
		switch (0)
		{
		}
		bool flag2 = default;
		bool flag3 = default;
		_1752.ᜀ result = default;
		bool flag4 = default;
		while (true)
		{
			bool flag = ᜁ == global::ᜇ.ᜀ.ᜀ;
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (flag)
					{
						num = 2;
						continue;
					}
					flag2 = ᜁ == global::ᜇ.ᜀ.ᜁ;
					if (true)
					{
					}
					num = 11;
					continue;
				case 0:
					this.m_ᜀ.radius = (this.m_ᜀ.center - ᜊ().ᜃ()).length;
					this.m_ᜀ.layerId = ᜇ().currentLayerId;
					this.m_ᜀ.color = ᜇ().currentColor;
					((_1752)this).ᜀ.ᜇ();
					num = 8;
					continue;
				case 5:
					flag3 = A_0.Button == MouseButtons.Left;
					num = 9;
					continue;
				case 9:
					if (flag3)
					{
						num = 0;
						continue;
					}
					goto case 8;
				case 7:
					this.m_ᜀ = new Circle();
					this.m_ᜀ.center = ᜊ().ᜃ();
					this.m_ᜀ.radius = 0.0;
					this.m_ᜀ.layerId = ᜇ().currentLayerId;
					this.m_ᜀ.color = ᜇ().currentColor;
					ᜁ = global::ᜇ.ᜀ.ᜁ;
					num = 10;
					continue;
				case 3:
				case 6:
					result = _1752.ᜀ.ᜂ();
					num = 1;
					continue;
				case 2:
					flag4 = A_0.Button == MouseButtons.Left;
					num = 12;
					continue;
				case 12:
					if (flag4)
					{
						num = 7;
						continue;
					}
					goto case 10;
				case 8:
					num = 3;
					continue;
				case 11:
					if (flag2)
					{
						num = 5;
						continue;
					}
					goto case 3;
				case 10:
					num = 6;
					continue;
				case 1:
					return result;
				}
				break;
			}
		}
	}

	public override _1752.ᜀ ᜇ(MouseEventArgs A_0)
	{
		return _1752.ᜀ.ᜂ();
	}

	public override _1752.ᜀ ᜈ(MouseEventArgs A_0)
	{
		switch (0)
		{
		}
		bool flag2 = default;
		_1752.ᜀ result = default;
		while (true)
		{
			bool flag = A_0.Button == MouseButtons.Middle;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 5;
						continue;
					}
					flag2 = this.m_ᜀ != null;
					num = 0;
					continue;
				case 6:
					this.m_ᜀ.radius = (this.m_ᜀ.center - ᜊ().ᜃ()).length;
					num = 3;
					continue;
				case 0:
					if (flag2)
					{
						num = 6;
						continue;
					}
					goto case 3;
				case 5:
					result = _1752.ᜀ.ᜂ();
					num = 4;
					continue;
				case 3:
					if (true)
					{
					}
					result = _1752.ᜀ.ᜂ();
					num = 2;
					continue;
				case 2:
				case 4:
					return result;
				}
				break;
			}
		}
	}

	public override void ᜋ(Graphics A_0)
	{
		while (true)
		{
			bool flag = this.m_ᜀ != null;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
				{
					if (true)
					{
					}
					_1757 obj = ((_1752)this).ᜀ.ᜊ();
					obj._1717(A_0, this.m_ᜀ);
					num = 2;
					continue;
				}
				case 2:
					return;
				}
				break;
			}
		}
	}
}
