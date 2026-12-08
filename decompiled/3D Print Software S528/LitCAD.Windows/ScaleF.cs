using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using LitCAD.ApplicationServices;

namespace LitCAD.Windows;

public class ScaleF : Form
{
	public double xscalev;

	public double yscalev;

	private IContainer m_ᜀ;

	private Label ᜁ;

	private TextBox ᜂ;

	private TextBox ᜃ;

	private Label ᜄ;

	private Button ᜅ;

	private Button ᜆ;

	public ScaleF(int nLanguage)
	{
		int a_ = 3;
		xscalev = 1.0;
		yscalev = 1.0;
		this.m_ᜀ = null;
		base._002Ector();
		ᜀ();
		if (!((double)Math.Abs(nLanguage) < 0.1))
		{
			ᜁ.Text = Selections.b("ᵤ䝦㩨ࡪ౬\u036eᑰ", a_);
			ᜄ.Text = Selections.b("ᱤ䝦㩨ࡪ౬\u036eᑰ", a_);
			ᜅ.Text = Selections.b("⩤ⱦ", a_);
			ᜆ.Text = Selections.b("\u2064ὦhὪ", a_);
		}
		else
		{
			ᜁ.Text = Selections.b("ᵤ댍\ue227", a_);
			ᜄ.Text = Selections.b("ᱤ댍\ue227", a_);
			ᜅ.Text = Selections.b("ଜﴽ", a_);
			ᜆ.Text = Selections.b("旴鴷", a_);
		}
	}

	private void ᜀ(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		xscalev = Convert.ToDouble(ᜂ.Text);
		yscalev = Convert.ToDouble(ᜃ.Text);
	}

	protected override void Dispose(bool disposing)
	{
		bool flag = default;
		while (true)
		{
			int num = 4;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 4:
					if (disposing)
					{
						if (true)
						{
						}
						num = 2;
					}
					else
					{
						num = 3;
					}
					continue;
				case 2:
					num = 0;
					continue;
				case 0:
					num2 = ((this.m_ᜀ != null) ? 1 : 0);
					goto IL_006d;
				case 1:
					this.m_ᜀ.Dispose();
					num = 6;
					continue;
				case 5:
					if (flag)
					{
						num = 1;
						continue;
					}
					goto case 6;
				case 3:
					num2 = 0;
					goto IL_006d;
				case 6:
					{
						base.Dispose(disposing);
						return;
					}
					IL_006d:
					flag = (byte)num2 != 0;
					num = 5;
					continue;
				}
				break;
			}
		}
	}

	private void ᜀ()
	{
		int a_ = 6;
		if (true)
		{
		}
		ᜁ = new Label();
		ᜂ = new TextBox();
		ᜃ = new TextBox();
		ᜄ = new Label();
		ᜅ = new Button();
		ᜆ = new Button();
		SuspendLayout();
		ᜁ.AutoSize = true;
		ᜁ.Location = new Point(55, 43);
		ᜁ.Name = Selections.b("ѧ୩\u0e6b୭ᱯ䍱", a_);
		ᜁ.Size = new Size(45, 15);
		ᜁ.TabIndex = 0;
		ᜁ.Text = Selections.b("\u1067븂\ue724", a_);
		ᜂ.Location = new Point(116, 40);
		ᜂ.Name = Selections.b("で㥩ཫ\u0f6dᱯ\u1771㉳", a_);
		ᜂ.Size = new Size(73, 25);
		ᜂ.TabIndex = 1;
		ᜃ.Location = new Point(116, 80);
		ᜃ.Name = Selections.b("ㅧ㥩ཫ\u0f6dᱯ\u1771㉳", a_);
		ᜃ.Size = new Size(73, 25);
		ᜃ.TabIndex = 3;
		ᜄ.AutoSize = true;
		ᜄ.Location = new Point(55, 83);
		ᜄ.Name = Selections.b("ѧ୩\u0e6b୭ᱯ䁱", a_);
		ᜄ.Size = new Size(45, 15);
		ᜄ.TabIndex = 2;
		ᜄ.Text = Selections.b("ᅧ븂\ue724", a_);
		ᜅ.DialogResult = DialogResult.OK;
		ᜅ.Location = new Point(228, 45);
		ᜅ.Name = Selections.b("੧Ὡᡫ\u1a6dὯᱱ䕳", a_);
		ᜅ.Size = new Size(106, 38);
		ᜅ.TabIndex = 4;
		ᜅ.Text = Selections.b("؟\uf032", a_);
		ᜅ.UseVisualStyleBackColor = true;
		ᜅ.Click += ᜀ;
		ᜆ.DialogResult = DialogResult.Cancel;
		ᜆ.Location = new Point(228, 89);
		ᜆ.Name = Selections.b("੧Ὡᡫ\u1a6dὯᱱ䙳", a_);
		ᜆ.Size = new Size(106, 38);
		ᜆ.TabIndex = 5;
		ᜆ.Text = Selections.b("棷逸", a_);
		ᜆ.UseVisualStyleBackColor = true;
		AutoScaleDimensions = new SizeF(8f, 15f);
		AutoScaleMode = AutoScaleMode.Font;
		ClientSize = new Size(426, 209);
		Controls.Add(ᜆ);
		Controls.Add(ᜅ);
		Controls.Add(ᜃ);
		Controls.Add(ᜄ);
		Controls.Add(ᜂ);
		Controls.Add(ᜁ);
		Name = Selections.b("㭧३൫ɭᕯ㑱", a_);
		Text = Selections.b("㭧३൫ɭᕯ㑱", a_);
		ResumeLayout(performLayout: false);
		PerformLayout();
	}
}
