using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using LitCAD.ApplicationServices;

namespace LitCAD.Windows;

public class Language : Form
{
	public int mLanguage;

	private IContainer m_ᜀ;

	private Label ᜁ;

	private ComboBox ᜂ;

	private Button ᜃ;

	public Language()
	{
		int a_ = 15;
		mLanguage = 0;
		this.m_ᜀ = null;
		base._002Ector();
		ᜀ();
		ᜂ.Items.Clear();
		ᜂ.Items.Add(Selections.b("尾\uf417", a_));
		ᜂ.Items.Add(Selections.b("㑰ᵲቴ᭶ၸࡺᕼ", a_));
	}

	public void SetLanguageControl(int nLanguage)
	{
		int a_ = 17;
		while (true)
		{
			bool flag = nLanguage == 0;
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
					ᜁ.Text = Selections.b("㽲ᑴ\u1976Ṹ\u0e7aᱼ\u187e\ue480", a_);
					ᜃ.Text = Selections.b("\u2072tնᱸ", a_);
					num = 2;
					continue;
				case 2:
					return;
				case 1:
					ᜁ.Text = Selections.b("黹痾", a_);
					ᜃ.Text = Selections.b("ᴊ\uef2f", a_);
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	private void ᜀ(object A_0, EventArgs A_1)
	{
		mLanguage = ᜂ.SelectedIndex;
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
						num = 6;
					}
					else
					{
						num = 5;
					}
					continue;
				case 6:
					num = 4;
					continue;
				case 4:
					num2 = ((this.m_ᜀ != null) ? 1 : 0);
					goto IL_006d;
				case 2:
					this.m_ᜀ.Dispose();
					num = 0;
					continue;
				case 1:
					if (flag)
					{
						num = 2;
						continue;
					}
					goto case 0;
				case 5:
					num2 = 0;
					goto IL_006d;
				case 0:
					{
						base.Dispose(disposing);
						return;
					}
					IL_006d:
					flag = (byte)num2 != 0;
					num = 1;
					continue;
				}
				break;
			}
		}
	}

	private void ᜀ()
	{
		int a_ = 8;
		if (true)
		{
		}
		ᜁ = new Label();
		ᜂ = new ComboBox();
		ᜃ = new Button();
		SuspendLayout();
		ᜁ.AutoSize = true;
		ᜁ.Location = new Point(146, 63);
		ᜁ.Name = Selections.b("٩൫౭ᕯṱ䕳", a_);
		ᜁ.Size = new Size(37, 15);
		ᜁ.TabIndex = 0;
		ᜁ.Text = Selections.b("蟢泡", a_);
		ᜂ.FormattingEnabled = true;
		ᜂ.Location = new Point(231, 60);
		ᜂ.Name = Selections.b("♩൫mᝯݱᕳᅵᵷ㡹፻ٽ", a_);
		ᜂ.Size = new Size(109, 23);
		ᜂ.TabIndex = 1;
		ᜃ.DialogResult = DialogResult.OK;
		ᜃ.Location = new Point(400, 147);
		ᜃ.Name = Selections.b("ࡩᥫ\u1a6dѯᵱ\u1a73䝵", a_);
		ᜃ.Size = new Size(77, 28);
		ᜃ.TabIndex = 2;
		ᜃ.Text = Selections.b("Б\uf630", a_);
		ᜃ.UseVisualStyleBackColor = true;
		ᜃ.Click += ᜀ;
		AutoScaleDimensions = new SizeF(8f, 15f);
		AutoScaleMode = AutoScaleMode.Font;
		ClientSize = new Size(622, 247);
		Controls.Add(ᜃ);
		Controls.Add(ᜂ);
		Controls.Add(ᜁ);
		Name = Selections.b("♩൫mᝯݱᕳᅵᵷ", a_);
		Text = Selections.b("♩൫mᝯݱᕳᅵᵷ", a_);
		ResumeLayout(performLayout: false);
		PerformLayout();
	}
}
