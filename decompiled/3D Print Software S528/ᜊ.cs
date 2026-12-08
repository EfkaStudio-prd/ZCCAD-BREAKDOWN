using System.Drawing;
using System.Windows.Forms;
using LitCAD.DatabaseServices;
using LitMath;

internal class ᜊ : _1752
{
	protected new GripPoint ᜀ = null;

	protected new int ᜁ = -1;

	protected new Vector2 ᜂ;

	protected new Vector2 ᜆ;

	protected new Entity ᜇ = null;

	protected new Entity ᜈ = null;

	protected new Vector2 ᜉ;

	public ᜊ(Entity A_0, int A_1, GripPoint A_2)
	{
		this.ᜇ = A_0;
		this.ᜈ = A_0.Clone() as Entity;
		ᜁ = A_1;
		this.ᜀ = A_2;
		ᜂ = this.ᜀ.position;
		this.ᜆ = this.ᜀ.position;
		this.ᜉ = this.ᜀ.position;
	}

	public override void ᜃ()
	{
		if (true)
		{
		}
		base.ᜃ();
		ᜊ().ᜀ(A_0: true);
		ᜊ().ᜀ(_171E.ᜀ.ᜂ);
	}

	public override void ᜍ()
	{
		if (true)
		{
		}
		base.ᜍ();
		this.ᜇ.SetGripPointAt(ᜁ, this.ᜀ, ᜂ);
	}

	public override void ᜎ()
	{
		if (true)
		{
		}
		base.ᜎ();
		this.ᜇ.SetGripPointAt(ᜁ, this.ᜀ, this.ᜆ);
	}

	public override void ᜏ()
	{
		if (true)
		{
		}
		this.ᜆ = this.ᜉ;
		this.ᜇ.SetGripPointAt(ᜁ, this.ᜀ, this.ᜆ);
		ᜊ().ᜇ();
		base.ᜏ();
	}

	public override void ᜐ()
	{
		base.ᜐ();
	}

	public override ᜀ ᜆ(MouseEventArgs A_0)
	{
		ᜀ result = default;
		while (true)
		{
			bool flag = A_0.Button == MouseButtons.Left;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 2;
						continue;
					}
					goto case 3;
				case 3:
					result = _1752.ᜀ.ᜂ();
					num = 0;
					continue;
				case 0:
					if (true)
					{
					}
					return result;
				case 2:
					this.ᜉ = ᜊ().ᜃ();
					base.ᜀ.ᜇ();
					num = 3;
					continue;
				}
				break;
			}
		}
	}

	public override ᜀ ᜇ(MouseEventArgs A_0)
	{
		return _1752.ᜀ.ᜂ();
	}

	public override ᜀ ᜈ(MouseEventArgs A_0)
	{
		if (true)
		{
		}
		this.ᜉ = ᜊ().ᜃ();
		this.ᜈ.SetGripPointAt(ᜁ, this.ᜀ, this.ᜉ);
		return _1752.ᜀ.ᜂ();
	}

	public override ᜀ ᜉ(KeyEventArgs A_0)
	{
		ᜀ result = default;
		while (true)
		{
			bool flag = A_0.KeyCode == Keys.Escape;
			if (true)
			{
			}
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (flag)
					{
						num = 1;
						continue;
					}
					goto case 2;
				case 2:
					result = _1752.ᜀ.ᜂ();
					num = 0;
					continue;
				case 1:
					base.ᜀ.ᜈ();
					num = 2;
					continue;
				case 0:
					return result;
				}
				break;
			}
		}
	}

	public override ᜀ ᜊ(KeyEventArgs A_0)
	{
		return _1752.ᜀ.ᜂ();
	}

	public override void ᜋ(Graphics A_0)
	{
		if (true)
		{
		}
		ᜀ(A_0);
		base.ᜀ.ᜊ()._1717(A_0, this.ᜈ);
	}

	protected new virtual void ᜀ(Graphics A_0)
	{
		if (true)
		{
		}
		base.ᜀ.ᜊ()._1717(A_0, new Pen(Color.Black), ᜂ, this.ᜉ);
	}
}
