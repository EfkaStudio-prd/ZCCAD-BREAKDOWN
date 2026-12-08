using System.Windows.Forms;
using LitCAD.DatabaseServices;

internal class ᝉ : _1752
{
	private new readonly Layer m_ᜀ = null;

	private new Layer ᜁ = null;

	private new Layer ᜂ = null;

	public ᝉ(Layer A_0)
	{
		this.m_ᜀ = A_0;
		ᜁ = this.m_ᜀ.Clone() as Layer;
		ᜂ = this.m_ᜀ.Clone() as Layer;
	}

	public override void ᜃ()
	{
		switch (0)
		{
		}
		bool flag2 = default;
		while (true)
		{
			a a2 = new a(a.ᜀ.ᜁ, this.m_ᜀ, ᜋ());
			a2.StartPosition = FormStartPosition.CenterParent;
			DialogResult dialogResult = a2.ShowDialog();
			bool flag = dialogResult == DialogResult.OK;
			int num = 7;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 7:
					if (flag)
					{
						num = 9;
						continue;
					}
					base.ᜀ.ᜈ();
					num = 11;
					continue;
				case 1:
					base.ᜀ.ᜈ();
					num = 3;
					continue;
				case 0:
					num = 5;
					continue;
				case 5:
					num2 = ((ᜂ.color == this.m_ᜀ.color) ? 1 : 0);
					goto IL_016d;
				case 11:
					return;
				case 9:
					ᜂ = a2.ᜅ();
					num = 8;
					continue;
				case 8:
					num = ((!(ᜂ.name == this.m_ᜀ.name)) ? 4 : 0);
					continue;
				case 2:
				case 3:
					num = 10;
					continue;
				case 10:
					return;
				case 6:
					if (!flag2)
					{
						base.ᜀ.ᜇ();
						if (true)
						{
						}
						num = 2;
					}
					else
					{
						num = 1;
					}
					continue;
				case 4:
					{
						num2 = 0;
						goto IL_016d;
					}
					IL_016d:
					flag2 = (byte)num2 != 0;
					num = 6;
					continue;
				}
				break;
			}
		}
	}

	public override void ᜍ()
	{
		if (true)
		{
		}
		this.m_ᜀ.name = ᜁ.name;
		this.m_ᜀ.color = ᜁ.color;
	}

	public override void ᜎ()
	{
		ᜀ();
	}

	private new void ᜀ()
	{
		if (true)
		{
		}
		this.m_ᜀ.name = ᜂ.name;
		this.m_ᜀ.color = ᜂ.color;
	}

	public override void ᜏ()
	{
		ᜀ();
		base.ᜏ();
	}

	public override void ᜐ()
	{
		base.ᜐ();
	}
}
