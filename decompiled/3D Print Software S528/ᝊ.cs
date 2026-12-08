using System.Drawing;
using System.Runtime.CompilerServices;
using LitMath;

internal class ᝊ : _1736
{
	private new ᜨ m_ᜅ = null;

	private new ᜨ m_ᜆ = null;

	private new Vector2 m_ᜇ = new Vector2(0.0, 0.0);

	protected virtual bool ᜅ()
	{
		switch (0)
		{
		}
		bool flag2 = default;
		double result3 = default;
		bool result2 = default;
		while (true)
		{
			bool flag = !double.TryParse(this.m_ᜅ.Text, out var result);
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flag)
					{
						if (true)
						{
						}
						num = 0;
					}
					else
					{
						flag2 = !double.TryParse(this.m_ᜆ.Text, out result3);
						num = 6;
					}
					continue;
				case 4:
					result2 = false;
					num = 5;
					continue;
				case 6:
					if (flag2)
					{
						num = 4;
						continue;
					}
					this.m_ᜇ.x = result;
					this.m_ᜇ.y = result3;
					result2 = true;
					num = 3;
					continue;
				case 0:
					result2 = false;
					num = 1;
					continue;
				case 1:
				case 3:
				case 5:
					return result2;
				}
				break;
			}
		}
	}

	public ᝊ(_1757 A_0, Vector2 A_1)
		: base(A_0)
	{
		this.m_ᜅ = new ᜨ();
		this.m_ᜅ.Size = new Size(60, 30);
		this.m_ᜅ.Text = A_1.x.ToString();
		this.m_ᜆ = new ᜨ();
		this.m_ᜆ.Size = new Size(60, 30);
		this.m_ᜆ.Text = A_1.y.ToString();
		ᜁ.Add(this.m_ᜅ);
		ᜁ.Add(this.m_ᜆ);
		this.m_ᜅ.ᜋ(ᜈ);
		this.m_ᜅ.ᜈ(ᜇ);
		this.m_ᜅ.ᜆ(ᜆ);
		this.m_ᜅ.ᜇ(ᜅ);
		this.m_ᜆ.ᜋ(ᜈ);
		this.m_ᜆ.ᜈ(ᜇ);
		this.m_ᜆ.ᜆ(ᜆ);
		this.m_ᜆ.ᜇ(ᜅ);
	}

	public override void _1715()
	{
		if (true)
		{
		}
		int x = (int)ᜄ.x + 10;
		this.m_ᜅ.Location = new Point(x, (int)ᜄ.y + 5);
		this.m_ᜆ.Location = new Point(x, this.m_ᜅ.Location.Y + this.m_ᜅ.Height + 5);
		ᜂ.Location = new Point(x, this.m_ᜆ.Location.Y + this.m_ᜆ.Height + 5);
	}

	public override void _1716()
	{
		if (true)
		{
		}
		base._1716();
		this.m_ᜅ.Focus();
		this.m_ᜅ.Select(this.m_ᜅ.Text.Length, 0);
	}

	public override void _1717()
	{
		while (true)
		{
			bool flag = !ᜅ();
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
					base._1717();
					num = 3;
					continue;
				case 3:
					return;
				case 1:
					if (true)
					{
					}
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	[SpecialName]
	protected override ᜌ _1718()
	{
		return new global::_1737<Vector2>(_1735.ᜀ, this.m_ᜇ);
	}

	public override void _1719()
	{
		base._1719();
	}

	[SpecialName]
	protected override ᜌ _171A()
	{
		return new global::_1737<Vector2>(_1735.ᜁ, new Vector2(0.0, 0.0));
	}

	private void ᜈ(object A_0)
	{
		_1719();
	}

	private void ᜇ(object A_0)
	{
		_1717();
	}

	private void ᜆ(object A_0)
	{
		_1717();
	}

	private void ᜅ(object A_0)
	{
		bool flag2 = default;
		while (true)
		{
			bool flag = A_0 == this.m_ᜅ;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						num = 2;
						continue;
					}
					flag2 = A_0 == this.m_ᜆ;
					num = 5;
					continue;
				case 4:
					this.m_ᜅ.Focus();
					num = 1;
					continue;
				case 1:
					return;
				case 5:
					if (true)
					{
					}
					if (flag2)
					{
						num = 4;
						continue;
					}
					return;
				case 2:
					this.m_ᜆ.Focus();
					num = 3;
					continue;
				case 3:
					return;
				}
				break;
			}
		}
	}
}
