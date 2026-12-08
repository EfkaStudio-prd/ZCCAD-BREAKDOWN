using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using LitCAD.ApplicationServices;

namespace LitCAD.Windows;

public class AutoGenDB : Form
{
	public int mLanguage;

	public double DBmoffset;

	public double MBmoffset;

	public int DBChoose;

	public int DBWKNS;

	public int MBChoose;

	public int MBWKNS;

	private IContainer m_ᜀ;

	private Label m_ᜁ;

	private TextBox m_ᜂ;

	private Label m_ᜃ;

	private Button m_ᜄ;

	private CheckBox ᜅ;

	private GroupBox ᜆ;

	private CheckBox ᜇ;

	private CheckBox ᜈ;

	private GroupBox ᜉ;

	private CheckBox ᜊ;

	private CheckBox ᜋ;

	private CheckBox ᜌ;

	private Label ᜍ;

	private TextBox ᜎ;

	private Label ᜏ;

	public AutoGenDB(int mlang)
	{
		int a_ = 1;
		mLanguage = 0;
		DBmoffset = 0.0;
		MBmoffset = 0.0;
		DBChoose = 0;
		DBWKNS = 0;
		MBChoose = 0;
		MBWKNS = 0;
		this.m_ᜀ = null;
		base._002Ector();
		ᜀ();
		mLanguage = mlang;
		if (mLanguage != 0)
		{
			this.m_ᜃ.Text = Selections.b("\u1062ᕤ٦੨ɪ\u036c\u086e", a_);
			this.m_ᜄ.Text = Selections.b("\u1062\u1064ᕦ౨", a_);
		}
		else
		{
			this.m_ᜃ.Text = Selections.b("韷룩", a_);
			this.m_ᜄ.Text = Selections.b("ച\uff3f", a_);
		}
	}

	public void SetPara(int P1, int P2, int P3, int P4, double P5, double P6)
	{
		int a_ = 2;
		switch (0)
		{
		}
		bool flag3 = default;
		bool flag4 = default;
		bool flag2 = default;
		while (true)
		{
			MBmoffset = P5;
			this.m_ᜂ.Text = MBmoffset.ToString(Selections.b("≣呥", a_));
			DBmoffset = P6;
			ᜎ.Text = DBmoffset.ToString(Selections.b("≣呥", a_));
			DBChoose = P1;
			bool flag = P1 == 1;
			int num = 15;
			while (true)
			{
				switch (num)
				{
				case 15:
					if (flag)
					{
						num = 3;
						continue;
					}
					ᜌ.Checked = false;
					num = 5;
					continue;
				case 12:
				case 14:
					MBChoose = P3;
					flag3 = P3 == 1;
					num = 9;
					continue;
				case 9:
					if (true)
					{
					}
					if (!flag3)
					{
						ᜅ.Checked = false;
						num = 10;
					}
					else
					{
						num = 7;
					}
					continue;
				case 1:
					ᜈ.Checked = true;
					ᜇ.Checked = false;
					num = 8;
					continue;
				case 8:
					return;
				case 3:
					ᜌ.Checked = true;
					num = 0;
					continue;
				case 2:
				case 10:
					MBWKNS = P4;
					flag4 = P4 == 0;
					num = 4;
					continue;
				case 4:
					if (flag4)
					{
						num = 1;
						continue;
					}
					ᜈ.Checked = false;
					ᜇ.Checked = true;
					num = 13;
					continue;
				case 13:
					return;
				case 0:
				case 5:
					DBWKNS = P2;
					flag2 = P2 == 0;
					num = 11;
					continue;
				case 11:
					if (!flag2)
					{
						ᜋ.Checked = false;
						ᜊ.Checked = true;
						num = 14;
					}
					else
					{
						num = 6;
					}
					continue;
				case 7:
					ᜅ.Checked = true;
					num = 2;
					continue;
				case 6:
					ᜋ.Checked = true;
					ᜊ.Checked = false;
					num = 12;
					continue;
				}
				break;
			}
		}
	}

	private void ᜄ(object A_0, EventArgs A_1)
	{
		switch (0)
		{
		}
		bool flag6 = default;
		bool flag5 = default;
		bool flag3 = default;
		bool flag4 = default;
		bool flag2 = default;
		while (true)
		{
			MBmoffset = Convert.ToDouble(this.m_ᜂ.Text);
			DBmoffset = Convert.ToDouble(ᜎ.Text);
			bool flag = ᜅ.Checked;
			int num = 10;
			while (true)
			{
				switch (num)
				{
				case 10:
					if (flag)
					{
						num = 15;
						continue;
					}
					MBChoose = 0;
					flag6 = ᜈ.Checked;
					num = 12;
					continue;
				case 21:
					DBChoose = 1;
					flag5 = ᜋ.Checked;
					num = 4;
					continue;
				case 4:
					if (!flag5)
					{
						DBWKNS = 1;
						num = 22;
					}
					else
					{
						num = 11;
					}
					continue;
				case 7:
				case 23:
					num = 16;
					continue;
				case 1:
					DBWKNS = 0;
					num = 18;
					continue;
				case 18:
					if (1 == 0)
					{
					}
					goto case 9;
				case 5:
					MBWKNS = 0;
					num = 23;
					continue;
				case 19:
				case 22:
					num = 14;
					continue;
				case 14:
					return;
				case 17:
				case 20:
					num = 2;
					continue;
				case 12:
					if (flag6)
					{
						num = 0;
						continue;
					}
					MBWKNS = 1;
					num = 17;
					continue;
				case 8:
					if (!flag3)
					{
						DBWKNS = 1;
						num = 9;
					}
					else
					{
						num = 1;
					}
					continue;
				case 9:
					num = 6;
					continue;
				case 6:
					return;
				case 0:
					MBWKNS = 0;
					num = 20;
					continue;
				case 15:
					MBChoose = 1;
					flag4 = ᜈ.Checked;
					num = 3;
					continue;
				case 3:
					if (flag4)
					{
						num = 5;
						continue;
					}
					MBWKNS = 1;
					num = 7;
					continue;
				case 2:
				case 16:
					flag2 = ᜌ.Checked;
					num = 13;
					continue;
				case 13:
					if (!flag2)
					{
						DBChoose = 0;
						flag3 = ᜋ.Checked;
						num = 8;
					}
					else
					{
						num = 21;
					}
					continue;
				case 11:
					DBWKNS = 0;
					num = 19;
					continue;
				}
				break;
			}
		}
	}

	private void ᜃ(object A_0, EventArgs A_1)
	{
		ᜇ.Checked = false;
	}

	private void ᜂ(object A_0, EventArgs A_1)
	{
		ᜈ.Checked = false;
	}

	private void ᜁ(object A_0, EventArgs A_1)
	{
		ᜊ.Checked = false;
	}

	private void ᜀ(object A_0, EventArgs A_1)
	{
		ᜋ.Checked = false;
	}

	protected override void Dispose(bool disposing)
	{
		bool flag = default;
		while (true)
		{
			int num = 5;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 5:
					num = ((!disposing) ? 3 : 2);
					continue;
				case 2:
					num = 0;
					continue;
				case 0:
					num2 = ((this.m_ᜀ != null) ? 1 : 0);
					goto IL_0065;
				case 6:
					if (flag)
					{
						num = 4;
						continue;
					}
					goto case 1;
				case 4:
					if (true)
					{
					}
					this.m_ᜀ.Dispose();
					num = 1;
					continue;
				case 3:
					num2 = 0;
					goto IL_0065;
				case 1:
					{
						base.Dispose(disposing);
						return;
					}
					IL_0065:
					flag = (byte)num2 != 0;
					num = 6;
					continue;
				}
				break;
			}
		}
	}

	private void ᜀ()
	{
		int a_ = 5;
		if (true)
		{
		}
		this.m_ᜁ = new Label();
		this.m_ᜂ = new TextBox();
		this.m_ᜃ = new Label();
		this.m_ᜄ = new Button();
		ᜅ = new CheckBox();
		ᜆ = new GroupBox();
		ᜇ = new CheckBox();
		ᜈ = new CheckBox();
		ᜉ = new GroupBox();
		ᜊ = new CheckBox();
		ᜋ = new CheckBox();
		ᜌ = new CheckBox();
		ᜍ = new Label();
		ᜎ = new TextBox();
		ᜏ = new Label();
		ᜆ.SuspendLayout();
		ᜉ.SuspendLayout();
		SuspendLayout();
		this.m_ᜁ.AutoSize = true;
		this.m_ᜁ.Location = new Point(195, 96);
		this.m_ᜁ.Name = Selections.b("୦ࡨ४\u086c\u036e䁰䍲", a_);
		this.m_ᜁ.Size = new Size(23, 15);
		this.m_ᜁ.TabIndex = 9;
		this.m_ᜁ.Text = Selections.b("੦Ѩ", a_);
		this.m_ᜂ.Location = new Point(113, 93);
		this.m_ᜂ.Name = Selections.b("⡦ᱨὪ⥬ٮɰݲ", a_);
		this.m_ᜂ.Size = new Size(61, 25);
		this.m_ᜂ.TabIndex = 8;
		this.m_ᜂ.Text = Selections.b("坦䝨卪", a_);
		this.m_ᜃ.AutoSize = true;
		this.m_ᜃ.Location = new Point(47, 96);
		this.m_ᜃ.Name = Selections.b("୦ࡨ४\u086c\u036e䁰", a_);
		this.m_ᜃ.Size = new Size(37, 15);
		this.m_ᜃ.TabIndex = 10;
		this.m_ᜃ.Text = Selections.b("鏳듥", a_);
		this.m_ᜄ.DialogResult = DialogResult.OK;
		this.m_ᜄ.Location = new Point(778, 351);
		this.m_ᜄ.Name = Selections.b("զᱨὪᥬnὰ䉲", a_);
		this.m_ᜄ.Size = new Size(111, 46);
		this.m_ᜄ.TabIndex = 11;
		this.m_ᜄ.Text = Selections.b("ञ\uf333", a_);
		this.m_ᜄ.UseVisualStyleBackColor = true;
		this.m_ᜄ.Click += ᜄ;
		ᜅ.AutoSize = true;
		ᜅ.Location = new Point(18, 33);
		ᜅ.Name = Selections.b("ѦŨ\u0e6a\u0e6cѮ㍰ᱲ൴䙶", a_);
		ᜅ.Size = new Size(89, 19);
		ᜅ.TabIndex = 12;
		ᜅ.Text = Selections.b("ױᘏ拺萎", a_);
		ᜅ.UseVisualStyleBackColor = true;
		ᜆ.Controls.Add(ᜇ);
		ᜆ.Controls.Add(ᜈ);
		ᜆ.Controls.Add(ᜅ);
		ᜆ.Controls.Add(this.m_ᜃ);
		ᜆ.Controls.Add(this.m_ᜂ);
		ᜆ.Controls.Add(this.m_ᜁ);
		ᜆ.Location = new Point(158, 12);
		ᜆ.Name = Selections.b("f᭨ѪᡬὮ㍰ᱲ൴䙶", a_);
		ᜆ.Size = new Size(590, 177);
		ᜆ.TabIndex = 13;
		ᜆ.TabStop = false;
		ᜇ.AutoSize = true;
		ᜇ.FlatStyle = FlatStyle.Popup;
		ᜇ.Location = new Point(265, 33);
		ᜇ.Name = Selections.b("ѦŨ\u0e6a\u0e6cѮ㍰ᱲ൴䍶", a_);
		ᜇ.Size = new Size(56, 19);
		ᜇ.TabIndex = 14;
		ᜇ.Text = Selections.b("\ue237䀗", a_);
		ᜇ.UseVisualStyleBackColor = true;
		ᜇ.Click += ᜂ;
		ᜈ.AutoSize = true;
		ᜈ.FlatStyle = FlatStyle.Popup;
		ᜈ.Location = new Point(146, 33);
		ᜈ.Name = Selections.b("ѦŨ\u0e6a\u0e6cѮ㍰ᱲ൴䑶", a_);
		ᜈ.Size = new Size(56, 19);
		ᜈ.TabIndex = 13;
		ᜈ.Text = Selections.b("焿\n", a_);
		ᜈ.UseVisualStyleBackColor = true;
		ᜈ.Click += ᜃ;
		ᜉ.Controls.Add(ᜊ);
		ᜉ.Controls.Add(ᜋ);
		ᜉ.Controls.Add(ᜌ);
		ᜉ.Controls.Add(ᜍ);
		ᜉ.Controls.Add(ᜎ);
		ᜉ.Controls.Add(ᜏ);
		ᜉ.Location = new Point(158, 220);
		ᜉ.Name = Selections.b("f᭨ѪᡬὮ㍰ᱲ൴䕶", a_);
		ᜉ.Size = new Size(590, 177);
		ᜉ.TabIndex = 14;
		ᜉ.TabStop = false;
		ᜊ.AutoSize = true;
		ᜊ.FlatStyle = FlatStyle.Popup;
		ᜊ.Location = new Point(265, 33);
		ᜊ.Name = Selections.b("ѦŨ\u0e6a\u0e6cѮ㍰ᱲ൴䉶", a_);
		ᜊ.Size = new Size(56, 19);
		ᜊ.TabIndex = 16;
		ᜊ.Text = Selections.b("\ue237䀗", a_);
		ᜊ.UseVisualStyleBackColor = true;
		ᜊ.Click += ᜀ;
		ᜋ.AutoSize = true;
		ᜋ.FlatStyle = FlatStyle.Popup;
		ᜋ.Location = new Point(146, 33);
		ᜋ.Name = Selections.b("ѦŨ\u0e6a\u0e6cѮ㍰ᱲ൴䅶", a_);
		ᜋ.Size = new Size(56, 19);
		ᜋ.TabIndex = 15;
		ᜋ.Text = Selections.b("焿\n", a_);
		ᜋ.UseVisualStyleBackColor = true;
		ᜋ.Click += ᜁ;
		ᜌ.AutoSize = true;
		ᜌ.Location = new Point(18, 33);
		ᜌ.Name = Selections.b("ѦŨ\u0e6a\u0e6cѮ㍰ᱲ൴䕶", a_);
		ᜌ.Size = new Size(89, 19);
		ᜌ.TabIndex = 12;
		ᜌ.Text = Selections.b("\uf238ᘏ拺萎", a_);
		ᜌ.UseVisualStyleBackColor = true;
		ᜍ.AutoSize = true;
		ᜍ.Location = new Point(47, 96);
		ᜍ.Name = Selections.b("୦ࡨ४\u086c\u036e䍰", a_);
		ᜍ.Size = new Size(37, 15);
		ᜍ.TabIndex = 10;
		ᜍ.Text = Selections.b("鏳듥", a_);
		ᜎ.Location = new Point(113, 93);
		ᜎ.Name = Selections.b("⡦ᱨὪ⥬ٮɰݲㅴ㕶", a_);
		ᜎ.Size = new Size(61, 25);
		ᜎ.TabIndex = 8;
		ᜎ.Text = Selections.b("坦䝨卪", a_);
		ᜏ.AutoSize = true;
		ᜏ.Location = new Point(195, 96);
		ᜏ.Name = Selections.b("୦ࡨ४\u086c\u036e䉰", a_);
		ᜏ.Size = new Size(23, 15);
		ᜏ.TabIndex = 9;
		ᜏ.Text = Selections.b("੦Ѩ", a_);
		AutoScaleDimensions = new SizeF(8f, 15f);
		AutoScaleMode = AutoScaleMode.Font;
		ClientSize = new Size(1114, 473);
		Controls.Add(ᜉ);
		Controls.Add(ᜆ);
		Controls.Add(this.m_ᜄ);
		Name = Selections.b("♦ᱨὪɬ⡮ᑰᵲㅴ㕶", a_);
		Text = Selections.b("♦ᱨὪɬ⡮ᑰᵲㅴ㕶", a_);
		ᜆ.ResumeLayout(performLayout: false);
		ᜆ.PerformLayout();
		ᜉ.ResumeLayout(performLayout: false);
		ᜉ.PerformLayout();
		ResumeLayout(performLayout: false);
	}
}
