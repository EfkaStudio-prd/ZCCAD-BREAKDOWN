using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using LitCAD.ApplicationServices;
using SharpGL.SceneGraph.Core;
using SharpGL.SceneGraph.Quadrics;

namespace LitCAD.Windows;

public class _3dsimu : Form
{
	private IContainer m_ᜀ = null;

	private ToolStrip m_ᜁ;

	private ToolStripButton m_ᜂ;

	private Panel m_ᜃ;

	private OpenFileDialog m_ᜄ;

	public _3dsimu()
	{
		ᜀ();
	}

	private void ᜀ(SceneContainer A_0)
	{
	}

	private void ᜀ(WallObject A_0)
	{
	}

	private void ᜄ(object A_0, MouseEventArgs A_1)
	{
	}

	private void ᜃ(object A_0, MouseEventArgs A_1)
	{
	}

	private void ᜂ(object A_0, MouseEventArgs A_1)
	{
		while (true)
		{
			if (true)
			{
			}
			bool flag = A_1.Button == MouseButtons.Left;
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
					return;
				case 2:
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	private void ᜁ(object A_0, MouseEventArgs A_1)
	{
	}

	private void ᜀ(object A_0, MouseEventArgs A_1)
	{
	}

	protected override void Dispose(bool disposing)
	{
		bool flag = default;
		while (true)
		{
			int num = 3;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 3:
					if (disposing)
					{
						if (true)
						{
						}
						num = 5;
					}
					else
					{
						num = 1;
					}
					continue;
				case 5:
					num = 4;
					continue;
				case 4:
					num2 = ((this.m_ᜀ != null) ? 1 : 0);
					goto IL_006d;
				case 2:
					this.m_ᜀ.Dispose();
					num = 6;
					continue;
				case 0:
					if (flag)
					{
						num = 2;
						continue;
					}
					goto case 6;
				case 1:
					num2 = 0;
					goto IL_006d;
				case 6:
					{
						base.Dispose(disposing);
						return;
					}
					IL_006d:
					flag = (byte)num2 != 0;
					num = 0;
					continue;
				}
				break;
			}
		}
	}

	private void ᜀ()
	{
		int a_ = 3;
		if (true)
		{
		}
		this.m_ᜁ = new ToolStrip();
		this.m_ᜂ = new ToolStripButton();
		this.m_ᜃ = new Panel();
		this.m_ᜄ = new OpenFileDialog();
		this.m_ᜁ.SuspendLayout();
		SuspendLayout();
		this.m_ᜁ.ImageScalingSize = new Size(20, 20);
		this.m_ᜁ.Items.AddRange(new ToolStripItem[1] { this.m_ᜂ });
		this.m_ᜁ.Location = new Point(0, 0);
		this.m_ᜁ.Name = Selections.b("ᅤࡦ٨ݪ㹬\u1b6eͰ\u1a72մ䙶", a_);
		this.m_ᜁ.Size = new Size(1270, 27);
		this.m_ᜁ.TabIndex = 0;
		this.m_ᜁ.Text = Selections.b("餿ȷ", a_);
		this.m_ᜂ.ImageTransparentColor = Color.Magenta;
		this.m_ᜂ.Name = Selections.b("ᅤࡦ٨ݪ㹬\u1b6eͰ\u1a72մ㕶౸\u0f7aॼၾ\uef80늂", a_);
		this.m_ᜂ.Size = new Size(43, 24);
		this.m_ᜂ.Text = Selections.b("餿ȷ", a_);
		this.m_ᜃ.Dock = DockStyle.Fill;
		this.m_ᜃ.Location = new Point(0, 27);
		this.m_ᜃ.Margin = new Padding(4);
		this.m_ᜃ.Name = Selections.b("ᕤ٦ݨ\u0e6aŬ屮ᕰ", a_);
		this.m_ᜃ.Size = new Size(1270, 574);
		this.m_ᜃ.TabIndex = 2;
		this.m_ᜄ.FileName = Selections.b("\u0a64ᝦ౨ժ⭬ٮᵰᙲㅴṶᡸ\u177aቼ\u187e낀", a_);
		AutoScaleDimensions = new SizeF(8f, 15f);
		AutoScaleMode = AutoScaleMode.Font;
		ClientSize = new Size(1270, 601);
		Controls.Add(this.m_ᜃ);
		Controls.Add(this.m_ᜁ);
		Name = Selections.b("㩤呦൨ᡪѬɮѰ", a_);
		Text = Selections.b("㩤呦൨ᡪѬɮѰ", a_);
		this.m_ᜁ.ResumeLayout(performLayout: false);
		this.m_ᜁ.PerformLayout();
		ResumeLayout(performLayout: false);
		PerformLayout();
	}
}
