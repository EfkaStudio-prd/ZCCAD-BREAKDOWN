using System.Windows.Forms;
using LitCAD.DatabaseServices;

internal class ᝃ : _1752
{
	private new Layer m_ᜀ = null;

	public override void ᜃ()
	{
		while (true)
		{
			a a2 = new a(a.ᜀ.ᜀ, null, ᜋ());
			a2.StartPosition = FormStartPosition.CenterParent;
			DialogResult dialogResult = a2.ShowDialog();
			bool flag = dialogResult == DialogResult.OK;
			if (true)
			{
			}
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flag)
					{
						num = 1;
						continue;
					}
					base.ᜀ.ᜈ();
					num = 0;
					continue;
				case 0:
					return;
				case 1:
					this.m_ᜀ = a2.ᜅ();
					base.ᜀ.ᜇ();
					num = 3;
					continue;
				case 3:
					return;
				}
				break;
			}
		}
	}

	public override void ᜍ()
	{
		while (true)
		{
			if (true)
			{
			}
			base.ᜍ();
			bool flag = this.m_ᜀ != null;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					ᜋ().layerTable.Remove(this.m_ᜀ);
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	public override void ᜎ()
	{
		base.ᜎ();
		ᜀ();
	}

	private new void ᜀ()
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
						num = 2;
						continue;
					}
					return;
				case 2:
					ᜋ().layerTable.Add(this.m_ᜀ);
					if (true)
					{
					}
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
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
