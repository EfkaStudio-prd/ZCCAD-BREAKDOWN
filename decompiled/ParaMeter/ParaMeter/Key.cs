using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ParaMeter;

public class Key : Form
{
	private TextBox m_ᜀ;

	private int m_ᜁ;

	public string numberstr;

	private IContainer m_ᜂ;

	private Button m_ᜃ;

	private Button m_ᜄ;

	private Button ᜅ;

	private Button ᜆ;

	private Button ᜇ;

	private Button ᜈ;

	private Button ᜉ;

	private Button ᜊ;

	private Button ᜋ;

	private Button ᜌ;

	private Button ᜍ;

	private Button ᜎ;

	private Button ᜏ;

	private Button ᜐ;

	private TextBox ᜑ;

	public Key()
	{
		int a_ = 15;
		this.m_ᜁ = 0;
		numberstr = "";
		this.m_ᜂ = null;
		base._002Ector();
		ᜀ();
		this.m_ᜀ = ᜑ;
		foreach (Control control in Controls)
		{
			if (control.GetType().Equals(typeof(TextBox)))
			{
				control.LostFocus += ᜁ;
			}
			else if (control.GetType().Equals(typeof(Button)) && control.Text == IniFile.b("迌껎닐룒ꛔꟖ룘룚룜", a_))
			{
				control.Click += ᜄ;
			}
			else if (control.GetType().Equals(typeof(Button)) && (control.Text == IniFile.b("\ufdcc", a_) || control.Text == IniFile.b("ﳌ", a_) || control.Text == IniFile.b("ￌ", a_) || control.Text == IniFile.b("ﻌ", a_) || control.Text == IniFile.b("琉", a_) || control.Text == IniFile.b("\uf8cc", a_) || control.Text == IniFile.b("\ufbcc", a_) || control.Text == IniFile.b("頻", a_) || control.Text == IniFile.b("\uf5cc", a_) || control.Text == IniFile.b("\uf4cc", a_) || control.Text == IniFile.b("\ue3cc", a_) || control.Text == IniFile.b("\ue0cc", a_)))
			{
				control.Click += ᜂ;
			}
			else if (control.GetType().Equals(typeof(Button)) && control.Text == IniFile.b("裌ꇎꗐ뛒\ua7d4", a_))
			{
				control.Enter += ᜃ;
			}
		}
	}

	private void ᜄ(object A_0, EventArgs A_1)
	{
		int a_ = 8;
		while (true)
		{
			bool flag = this.m_ᜀ == null;
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (true)
					{
					}
					num = ((!flag) ? 1 : 2);
					continue;
				case 0:
					return;
				case 1:
					num = 4;
					continue;
				case 2:
					return;
				case 4:
					try
					{
						while (true)
						{
							IL_008f:
							this.m_ᜁ = this.m_ᜀ.Text.Length;
							flag = this.m_ᜁ > 0;
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 3:
									if (!flag)
									{
										num = 1;
										continue;
									}
									this.m_ᜀ.Text = this.m_ᜀ.Text.Remove(this.m_ᜁ - 1, 1);
									this.m_ᜁ -= ((Button)A_0).Text.Length;
									this.m_ᜀ.Focus();
									this.m_ᜀ.SelectionStart = this.m_ᜀ.Text.Length;
									this.m_ᜀ.SelectionLength = 0;
									num = 0;
									continue;
								case 1:
									num = 2;
									continue;
								case 2:
									return;
								case 0:
									goto end_IL_0079;
								}
								goto IL_008f;
								continue;
								end_IL_0079:
								break;
							}
							break;
						}
					}
					catch
					{
						MessageBox.Show(IniFile.b("ㅎډꦢꊳ莂뺰\uf283끅휪", a_));
					}
					num = 0;
					continue;
				}
				break;
			}
		}
	}

	private void ᜃ(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		numberstr = this.m_ᜀ.Text;
		this.m_ᜀ.Text = "";
		this.m_ᜁ = 0;
	}

	private void ᜂ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			bool flag = this.m_ᜀ == null;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!flag) ? 3 : 0);
					continue;
				case 0:
					return;
				case 3:
					this.m_ᜀ.Text = this.m_ᜀ.Text.Insert(this.m_ᜁ, ((Button)A_0).Text);
					this.m_ᜁ += ((Button)A_0).Text.Length;
					this.m_ᜀ.Focus();
					this.m_ᜀ.SelectionStart = this.m_ᜁ;
					this.m_ᜀ.SelectionLength = 0;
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

	private void ᜁ(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		this.m_ᜀ = (TextBox)A_0;
		this.m_ᜁ = this.m_ᜀ.SelectionStart;
	}

	private void ᜀ(object A_0, EventArgs A_1)
	{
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
					num = ((!disposing) ? 6 : 0);
					continue;
				case 0:
					num = 2;
					continue;
				case 2:
					num2 = ((this.m_ᜂ == null) ? 1 : 0);
					goto IL_0065;
				case 3:
					this.m_ᜂ.Dispose();
					num = 1;
					continue;
				case 5:
					if (!flag)
					{
						num = 3;
						continue;
					}
					goto case 1;
				case 6:
					num2 = 1;
					goto IL_0065;
				case 1:
					{
						base.Dispose(disposing);
						return;
					}
					IL_0065:
					flag = (byte)num2 != 0;
					if (true)
					{
					}
					num = 5;
					continue;
				}
				break;
			}
		}
	}

	private void ᜀ()
	{
		int a_ = 14;
		if (true)
		{
		}
		this.m_ᜃ = new Button();
		this.m_ᜄ = new Button();
		ᜅ = new Button();
		ᜆ = new Button();
		ᜇ = new Button();
		ᜈ = new Button();
		ᜉ = new Button();
		ᜊ = new Button();
		ᜋ = new Button();
		ᜌ = new Button();
		ᜍ = new Button();
		ᜎ = new Button();
		ᜏ = new Button();
		ᜐ = new Button();
		ᜑ = new TextBox();
		SuspendLayout();
		this.m_ᜃ.Font = new Font(IniFile.b("䞐鶂", a_), 24f, FontStyle.Regular, GraphicsUnit.Point, 134);
		this.m_ᜃ.Location = new Point(34, 31);
		this.m_ᜃ.Name = IniFile.b("껋믍\ua4cfꛑ믓룕\ue9d7", a_);
		this.m_ᜃ.Size = new Size(69, 58);
		this.m_ᜃ.TabIndex = 0;
		this.m_ᜃ.Text = IniFile.b("\ufdcb", a_);
		this.m_ᜃ.UseVisualStyleBackColor = true;
		this.m_ᜄ.Font = new Font(IniFile.b("䞐鶂", a_), 24f, FontStyle.Regular, GraphicsUnit.Point, 134);
		this.m_ᜄ.Location = new Point(134, 31);
		this.m_ᜄ.Name = IniFile.b("껋믍\ua4cfꛑ믓룕\uead7", a_);
		this.m_ᜄ.Size = new Size(69, 58);
		this.m_ᜄ.TabIndex = 1;
		this.m_ᜄ.Text = IniFile.b("ﻋ", a_);
		this.m_ᜄ.UseVisualStyleBackColor = true;
		ᜅ.Font = new Font(IniFile.b("䞐鶂", a_), 24f, FontStyle.Regular, GraphicsUnit.Point, 134);
		ᜅ.Location = new Point(229, 31);
		ᜅ.Name = IniFile.b("껋믍\ua4cfꛑ믓룕\uebd7", a_);
		ᜅ.Size = new Size(69, 58);
		ᜅ.TabIndex = 2;
		ᜅ.Text = IniFile.b("ￋ", a_);
		ᜅ.UseVisualStyleBackColor = true;
		ᜆ.Font = new Font(IniFile.b("䞐鶂", a_), 24f, FontStyle.Regular, GraphicsUnit.Point, 134);
		ᜆ.Location = new Point(229, 95);
		ᜆ.Name = IniFile.b("껋믍\ua4cfꛑ믓룕\uecd7", a_);
		ᜆ.Size = new Size(69, 58);
		ᜆ.TabIndex = 5;
		ᜆ.Text = IniFile.b("頋", a_);
		ᜆ.UseVisualStyleBackColor = true;
		ᜇ.Font = new Font(IniFile.b("䞐鶂", a_), 24f, FontStyle.Regular, GraphicsUnit.Point, 134);
		ᜇ.Location = new Point(134, 95);
		ᜇ.Name = IniFile.b("껋믍\ua4cfꛑ믓룕\uedd7", a_);
		ᜇ.Size = new Size(69, 58);
		ᜇ.TabIndex = 4;
		ᜇ.Text = IniFile.b("溜", a_);
		ᜇ.UseVisualStyleBackColor = true;
		ᜈ.Font = new Font(IniFile.b("䞐鶂", a_), 24f, FontStyle.Regular, GraphicsUnit.Point, 134);
		ᜈ.Location = new Point(34, 95);
		ᜈ.Name = IniFile.b("껋믍\ua4cfꛑ믓룕\ueed7", a_);
		ᜈ.Size = new Size(69, 58);
		ᜈ.TabIndex = 3;
		ᜈ.Text = IniFile.b("\uf8cb", a_);
		ᜈ.UseVisualStyleBackColor = true;
		ᜉ.Font = new Font(IniFile.b("䞐鶂", a_), 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		ᜉ.Location = new Point(34, 287);
		ᜉ.Name = IniFile.b("껋믍\ua4cfꛑ믓룕\uefd7", a_);
		ᜉ.Size = new Size(69, 58);
		ᜉ.TabIndex = 11;
		ᜉ.Text = IniFile.b("軋꿍돏맑ꟓꛕ맗맙맛", a_);
		ᜉ.UseVisualStyleBackColor = true;
		ᜊ.Font = new Font(IniFile.b("䞐鶂", a_), 24f, FontStyle.Regular, GraphicsUnit.Point, 134);
		ᜊ.Location = new Point(134, 223);
		ᜊ.Name = IniFile.b("껋믍\ua4cfꛑ믓룕\ue0d7", a_);
		ᜊ.Size = new Size(69, 58);
		ᜊ.TabIndex = 10;
		ᜊ.Text = IniFile.b("\ue2cb", a_);
		ᜊ.UseVisualStyleBackColor = true;
		ᜋ.Font = new Font(IniFile.b("䞐鶂", a_), 24f, FontStyle.Regular, GraphicsUnit.Point, 134);
		ᜋ.Location = new Point(34, 223);
		ᜋ.Name = IniFile.b("껋믍\ua4cfꛑ믓룕\ue1d7", a_);
		ᜋ.Size = new Size(69, 58);
		ᜋ.TabIndex = 9;
		ᜋ.Text = IniFile.b("ﳋ", a_);
		ᜋ.UseVisualStyleBackColor = true;
		ᜌ.Font = new Font(IniFile.b("䞐鶂", a_), 24f, FontStyle.Regular, GraphicsUnit.Point, 134);
		ᜌ.Location = new Point(229, 159);
		ᜌ.Name = IniFile.b("껋믍\ua4cfꛑ믓룕\ue9d7\uead9", a_);
		ᜌ.Size = new Size(69, 58);
		ᜌ.TabIndex = 8;
		ᜌ.Text = IniFile.b("\uf5cb", a_);
		ᜌ.UseVisualStyleBackColor = true;
		ᜍ.Font = new Font(IniFile.b("䞐鶂", a_), 24f, FontStyle.Regular, GraphicsUnit.Point, 134);
		ᜍ.Location = new Point(134, 159);
		ᜍ.Name = IniFile.b("껋믍\ua4cfꛑ믓룕\ue9d7\uebd9", a_);
		ᜍ.Size = new Size(69, 58);
		ᜍ.TabIndex = 7;
		ᜍ.Text = IniFile.b("\uf4cb", a_);
		ᜍ.UseVisualStyleBackColor = true;
		ᜎ.Font = new Font(IniFile.b("䞐鶂", a_), 24f, FontStyle.Regular, GraphicsUnit.Point, 134);
		ᜎ.Location = new Point(34, 159);
		ᜎ.Name = IniFile.b("껋믍\ua4cfꛑ믓룕\ue9d7\ue8d9", a_);
		ᜎ.Size = new Size(69, 58);
		ᜎ.TabIndex = 6;
		ᜎ.Text = IniFile.b("\ufbcb", a_);
		ᜎ.UseVisualStyleBackColor = true;
		ᜏ.DialogResult = DialogResult.OK;
		ᜏ.Font = new Font(IniFile.b("䞐鶂", a_), 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		ᜏ.Location = new Point(229, 287);
		ᜏ.Name = IniFile.b("껋믍\ua4cfꛑ믓룕\ue9d7\ue9d9", a_);
		ᜏ.Size = new Size(69, 58);
		ᜏ.TabIndex = 14;
		ᜏ.Text = IniFile.b("觋ꃍ\ua4cf럑ꛓ", a_);
		ᜏ.UseVisualStyleBackColor = true;
		ᜏ.Click += ᜀ;
		ᜐ.Font = new Font(IniFile.b("䞐鶂", a_), 24f, FontStyle.Regular, GraphicsUnit.Point, 134);
		ᜐ.Location = new Point(229, 223);
		ᜐ.Name = IniFile.b("껋믍\ua4cfꛑ믓룕\ue9d7\uefd9", a_);
		ᜐ.Size = new Size(69, 58);
		ᜐ.TabIndex = 12;
		ᜐ.Text = IniFile.b("\ue1cb", a_);
		ᜐ.UseVisualStyleBackColor = true;
		ᜑ.Location = new Point(68, 369);
		ᜑ.Name = IniFile.b("苋믍닏럑ꛓꗕ곗꣙뗛냝蟟", a_);
		ᜑ.Size = new Size(171, 21);
		ᜑ.TabIndex = 15;
		AutoScaleDimensions = new SizeF(6f, 12f);
		AutoScaleMode = AutoScaleMode.Font;
		ClientSize = new Size(333, 408);
		Controls.Add(ᜑ);
		Controls.Add(ᜏ);
		Controls.Add(ᜐ);
		Controls.Add(ᜉ);
		Controls.Add(ᜊ);
		Controls.Add(ᜋ);
		Controls.Add(ᜌ);
		Controls.Add(ᜍ);
		Controls.Add(ᜎ);
		Controls.Add(ᜆ);
		Controls.Add(ᜇ);
		Controls.Add(ᜈ);
		Controls.Add(ᜅ);
		Controls.Add(this.m_ᜄ);
		Controls.Add(this.m_ᜃ);
		Name = IniFile.b("蟋ꯍꧏ", a_);
		StartPosition = FormStartPosition.CenterScreen;
		Text = IniFile.b("蟋ꯍꧏ", a_);
		ResumeLayout(performLayout: false);
		PerformLayout();
	}
}
