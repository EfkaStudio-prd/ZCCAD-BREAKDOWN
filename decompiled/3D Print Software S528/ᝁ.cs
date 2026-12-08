using System.Drawing;
using System.Runtime.CompilerServices;

internal abstract class ᝁ<ᜀ> : _1736
{
	protected new ᜨ ᜀ = null;

	protected new ᜀ ᜁ;

	[SpecialName]
	public string ᜆ()
	{
		return this.ᜀ.Text;
	}

	[SpecialName]
	public void ᜅ(string A_0)
	{
		this.ᜀ.Text = A_0;
	}

	[SpecialName]
	public Size ᜅ()
	{
		return this.ᜀ.Size;
	}

	[SpecialName]
	public void ᜅ(Size A_0)
	{
		this.ᜀ.Size = A_0;
	}

	public ᝁ(_1757 A_0, string A_1)
		: base(A_0)
	{
		this.ᜀ = new ᜨ();
		this.ᜀ.Size = new Size(60, 30);
		this.ᜀ.Text = A_1;
		this.ᜀ.Hide();
		base.ᜁ.Add(this.ᜀ);
		base.ᜁ.Add(ᜂ);
		this.ᜀ.ᜋ(ᜈ);
		this.ᜀ.ᜈ(ᜆ);
		this.ᜀ.ᜆ(ᜇ);
		this.ᜀ.ᜇ(ᜅ);
	}

	public override void _1715()
	{
		if (true)
		{
		}
		this.ᜀ.Location = new Point((int)ᜄ.x + 10, (int)ᜄ.y + 10);
		ᜂ.Location = new Point(this.ᜀ.Location.X, this.ᜀ.Location.Y + this.ᜀ.Size.Height + 10);
	}

	protected abstract bool _1714();

	public override void _1716()
	{
		if (true)
		{
		}
		base._1716();
		this.ᜀ.Show();
		this.ᜀ.Focus();
		this.ᜀ.Select(this.ᜀ.Text.Length, 0);
	}

	public override void _1717()
	{
		while (true)
		{
			bool flag = !_1714();
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						num = 3;
						continue;
					}
					base._1717();
					num = 1;
					continue;
				case 1:
					return;
				case 3:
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
		return new global::_1737<ᜀ>(_1735.ᜀ, ᜁ);
	}

	public override void _1719()
	{
		base._1719();
	}

	[SpecialName]
	protected override ᜌ _171A()
	{
		return new global::_1737<ᜀ>(_1735.ᜁ, ᜁ);
	}

	protected virtual void ᜈ(object A_0)
	{
		_1719();
	}

	protected virtual void ᜆ(object A_0)
	{
		_1717();
	}

	protected virtual void ᜇ(object A_0)
	{
		_1717();
	}

	protected virtual void ᜅ(object A_0)
	{
	}
}
