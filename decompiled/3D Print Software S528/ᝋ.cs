using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using LitCAD.DatabaseServices;
using LitMath;

internal class ᝋ : ᜐ
{
	private new enum ᜀ
	{
		ᜀ = 1,
		ᜁ,
		ᜂ
	}

	private new Arc m_ᜀ = null;

	private new ᜀ ᜁ = ᝋ.ᜀ.ᜀ;

	[SpecialName]
	protected override IEnumerable<Entity> ᜌ()
	{
		if (true)
		{
		}
		return new Arc[1] { this.m_ᜀ };
	}

	public override void ᜃ()
	{
		if (true)
		{
		}
		base.ᜃ();
		ᜁ = ᝋ.ᜀ.ᜀ;
		ᜊ().ᜀ(_171E.ᜀ.ᜂ);
	}

	public override _1752.ᜀ ᜆ(MouseEventArgs A_0)
	{
		switch (0)
		{
		}
		bool flag = default;
		bool flag3 = default;
		bool flag2 = default;
		_1752.ᜀ result = default;
		while (true)
		{
			ᜀ ᜀ2 = ᜁ;
			ᜀ ᜀ3 = ᜀ2;
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 5:
					switch (ᜀ3)
					{
					default:
						num = 15;
						break;
					case ᝋ.ᜀ.ᜂ:
						flag = A_0.Button == MouseButtons.Left;
						num = 3;
						break;
					case ᝋ.ᜀ.ᜀ:
						flag3 = A_0.Button == MouseButtons.Left;
						num = 0;
						break;
					case ᝋ.ᜀ.ᜁ:
						flag2 = A_0.Button == MouseButtons.Left;
						num = 13;
						break;
					}
					continue;
				case 3:
					if (flag)
					{
						num = 8;
						continue;
					}
					goto case 4;
				case 0:
					if (flag3)
					{
						num = 7;
						continue;
					}
					goto case 2;
				case 4:
					num = 9;
					continue;
				case 15:
					num = 10;
					continue;
				case 8:
				{
					double a_2 = Vector2.SignedAngleInRadian(new Vector2(1.0), ᜊ().ᜃ() - this.m_ᜀ.center);
					a_2 = global::ᜅ.ᜀ(a_2);
					this.m_ᜀ.endAngle = a_2;
					((_1752)this).ᜀ.ᜇ();
					num = 4;
					continue;
				}
				case 6:
				case 9:
				case 10:
				case 12:
					result = _1752.ᜀ.ᜂ();
					num = 14;
					continue;
				case 13:
					if (flag2)
					{
						num = 11;
						continue;
					}
					goto case 1;
				case 11:
				{
					if (true)
					{
					}
					this.m_ᜀ.radius = (this.m_ᜀ.center - ᜊ().ᜃ()).length;
					this.m_ᜀ.layerId = ᜇ().currentLayerId;
					this.m_ᜀ.color = ᜇ().currentColor;
					double a_ = Vector2.SignedAngleInRadian(new Vector2(1.0), ᜊ().ᜃ() - this.m_ᜀ.center);
					a_ = global::ᜅ.ᜀ(a_);
					this.m_ᜀ.startAngle = a_;
					this.m_ᜀ.endAngle = a_;
					ᜁ = ᝋ.ᜀ.ᜂ;
					num = 1;
					continue;
				}
				case 7:
					this.m_ᜀ = new Arc();
					this.m_ᜀ.center = ᜊ().ᜃ();
					this.m_ᜀ.radius = 0.0;
					this.m_ᜀ.layerId = ᜇ().currentLayerId;
					this.m_ᜀ.color = ᜇ().currentColor;
					ᜁ = ᝋ.ᜀ.ᜁ;
					num = 2;
					continue;
				case 1:
					num = 6;
					continue;
				case 2:
					num = 12;
					continue;
				case 14:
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
		ᜀ ᜀ2 = default;
		_1752.ᜀ result = default;
		while (true)
		{
			bool flag = A_0.Button == MouseButtons.Middle;
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					if (flag)
					{
						num = 6;
						continue;
					}
					ᜀ ᜀ3 = ᜁ;
					ᜀ2 = ᜀ3;
					num = 9;
					continue;
				}
				case 9:
					switch (ᜀ2)
					{
					case ᝋ.ᜀ.ᜁ:
						num = 7;
						break;
					case ᝋ.ᜀ.ᜀ:
						num = 4;
						break;
					default:
						num = 0;
						break;
					case ᝋ.ᜀ.ᜂ:
					{
						double a_ = Vector2.SignedAngleInRadian(new Vector2(1.0), ᜊ().ᜃ() - this.m_ᜀ.center);
						a_ = global::ᜅ.ᜀ(a_);
						this.m_ᜀ.endAngle = a_;
						if (true)
						{
						}
						num = 2;
						break;
					}
					}
					continue;
				case 2:
				case 4:
				case 7:
				case 8:
					result = _1752.ᜀ.ᜂ();
					num = 3;
					continue;
				case 6:
					result = _1752.ᜀ.ᜂ();
					num = 1;
					continue;
				case 0:
					num = 8;
					continue;
				case 1:
				case 3:
					return result;
				}
				break;
			}
		}
	}

	public override void ᜋ(Graphics A_0)
	{
		switch (0)
		{
		}
		ᜀ ᜀ2 = default;
		while (true)
		{
			bool flag = this.m_ᜀ != null;
			int num = 10;
			while (true)
			{
				switch (num)
				{
				case 10:
					if (flag)
					{
						num = 2;
						continue;
					}
					goto case 8;
				case 7:
					num = 3;
					continue;
				case 3:
					return;
				case 0:
					num = 4;
					continue;
				case 4:
					if ((uint)(ᜀ2 - 2) > 1u)
					{
						num = 7;
						continue;
					}
					((_1752)this).ᜀ.ᜊ()._1717(A_0, ᜰ.ᜀ().ᜀ(Color.Black, 0.0), this.m_ᜀ.center, ᜊ().ᜃ());
					if (true)
					{
					}
					num = 1;
					continue;
				case 8:
				{
					ᜀ ᜀ3 = ᜁ;
					ᜀ2 = ᜀ3;
					num = 6;
					continue;
				}
				case 6:
					num = ((ᜀ2 == ᝋ.ᜀ.ᜀ) ? 9 : 5);
					continue;
				case 1:
					return;
				case 2:
				{
					_1757 obj = ((_1752)this).ᜀ.ᜊ();
					obj._1717(A_0, this.m_ᜀ);
					num = 8;
					continue;
				}
				case 9:
					return;
				case 5:
					num = 0;
					continue;
				}
				break;
			}
		}
	}
}
