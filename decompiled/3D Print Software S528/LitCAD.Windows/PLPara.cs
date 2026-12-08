using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using LitCAD.ApplicationServices;

namespace LitCAD.Windows;

public class PLPara : Form
{
	public double xbjdist;

	public double ybjdist;

	public double xdirpos;

	public double ydirpos;

	public int nIndexDY;

	private IContainer m_ᜀ;

	private TextBox m_ᜁ;

	private Label m_ᜂ;

	private TextBox ᜃ;

	private Label ᜄ;

	private Button ᜅ;

	private Button ᜆ;

	private TextBox ᜇ;

	private Label ᜈ;

	private TextBox ᜉ;

	private Label ᜊ;

	private CheckBox ᜋ;

	private CheckBox ᜌ;

	public PLPara(int nLanguage)
	{
		int a_ = 2;
		xbjdist = 10.0;
		ybjdist = 10.0;
		xdirpos = 10.0;
		ydirpos = 10.0;
		nIndexDY = 0;
		this.m_ᜀ = null;
		base._002Ector();
		ᜀ();
		if (!((double)Math.Abs(nLanguage) < 0.1))
		{
			ᜄ.Text = Selections.b("⍣\u0a65१ᥩὫ乭⡯剱㙳\u1975൷ᑹ\u187bώ\uf27fﮁ", a_);
			this.m_ᜂ.Text = Selections.b("⍣\u0a65१ᥩὫ乭⥯剱㙳\u1975൷ᑹ\u187bώ\uf27fﮁ", a_);
			ᜈ.Text = Selections.b("㵣䙥ཧᡩ൫ṭᡯ\u1b71\u1773噵୷\u0a79ᵻᵽ\ue97f\uec81\ue383", a_);
			ᜊ.Text = Selections.b("㱣䙥ཧᡩ൫ṭᡯ\u1b71\u1773噵୷\u0a79ᵻᵽ\ue97f\uec81\ue383", a_);
			ᜆ.Text = Selections.b("⭣ⵥ", a_);
			ᜅ.Text = Selections.b("❣ݥ٧३५ɭ", a_);
			ᜋ.Text = Selections.b("╣\u0a65ѧ䩩ᱫᱭ\u196fᱱs", a_);
			ᜌ.Text = Selections.b("㝣ཥ٧൩k୭偯ɱٳήᙷ\u0e79", a_);
		}
		else
		{
			ᜄ.Text = Selections.b("\udf10\ue511で폦„", a_);
			this.m_ᜂ.Text = Selections.b("\udf10\ue511ㅧ폦„", a_);
			ᜈ.Text = Selections.b("㵣頳ਸ黼뇦", a_);
			ᜊ.Text = Selections.b("㱣頳ਸ黼뇦", a_);
			ᜆ.Text = Selections.b("ਛﰾ", a_);
			ᜅ.Text = Selections.b("눰\uee08", a_);
			ᜋ.Text = Selections.b("ဆ⸗㬅ᨺ", a_);
			ᜌ.Text = Selections.b("\u3130䰫㬅ᨺ", a_);
		}
	}

	public void SetPara(double xbjd, double ybjd, double xdirp, double ydirp, int dir)
	{
		int a_ = 8;
		while (true)
		{
			ᜃ.Text = xbjd.ToString(Selections.b("Ⱪ幫", a_));
			this.m_ᜁ.Text = ybjd.ToString(Selections.b("Ⱪ幫", a_));
			ᜉ.Text = xdirp.ToString(Selections.b("Ⱪ幫", a_));
			ᜇ.Text = ydirp.ToString(Selections.b("Ⱪ幫", a_));
			bool flag = dir == 0;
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
						num = 0;
						continue;
					}
					ᜌ.Checked = true;
					num = 2;
					continue;
				case 2:
					return;
				case 0:
					ᜋ.Checked = true;
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	private void ᜂ(object A_0, EventArgs A_1)
	{
		try
		{
			while (true)
			{
				xbjdist = Convert.ToDouble(ᜃ.Text);
				ybjdist = Convert.ToDouble(this.m_ᜁ.Text);
				xdirpos = Convert.ToDouble(ᜉ.Text);
				ydirpos = Convert.ToDouble(ᜇ.Text);
				bool flag = ᜋ.Checked;
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 3:
						if (flag)
						{
							num = 0;
							continue;
						}
						nIndexDY = 1;
						num = 2;
						continue;
					case 0:
						nIndexDY = 0;
						num = 1;
						continue;
					case 2:
						if (1 == 0)
						{
						}
						goto case 1;
					case 1:
						num = 4;
						continue;
					case 4:
						return;
					}
					break;
				}
			}
		}
		catch
		{
		}
	}

	private void ᜁ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			bool flag = ᜋ.Checked;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flag)
					{
						num = 3;
						continue;
					}
					ᜌ.Checked = true;
					num = 0;
					continue;
				case 0:
					return;
				case 3:
					ᜌ.Checked = false;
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

	private void ᜀ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			bool flag = ᜌ.Checked;
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (flag)
					{
						num = 2;
						continue;
					}
					ᜋ.Checked = true;
					num = 0;
					continue;
				case 0:
					if (1 == 0)
					{
					}
					return;
				case 2:
					ᜋ.Checked = false;
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	protected override void Dispose(bool disposing)
	{
		bool flag = default;
		while (true)
		{
			int num = 6;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 6:
					if (disposing)
					{
						if (true)
						{
						}
						num = 0;
					}
					else
					{
						num = 3;
					}
					continue;
				case 0:
					num = 1;
					continue;
				case 1:
					num2 = ((this.m_ᜀ != null) ? 1 : 0);
					goto IL_006d;
				case 2:
					this.m_ᜀ.Dispose();
					num = 4;
					continue;
				case 5:
					if (flag)
					{
						num = 2;
						continue;
					}
					goto case 4;
				case 3:
					num2 = 0;
					goto IL_006d;
				case 4:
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
		int a_ = 14;
		if (true)
		{
		}
		this.m_ᜁ = new TextBox();
		this.m_ᜂ = new Label();
		ᜃ = new TextBox();
		ᜄ = new Label();
		ᜅ = new Button();
		ᜆ = new Button();
		ᜇ = new TextBox();
		ᜈ = new Label();
		ᜉ = new TextBox();
		ᜊ = new Label();
		ᜋ = new CheckBox();
		ᜌ = new CheckBox();
		SuspendLayout();
		this.m_ᜁ.Location = new Point(176, 107);
		this.m_ᜁ.Name = Selections.b("⥯ぱ㹳㉵ᅷॹࡻ", a_);
		this.m_ᜁ.Size = new Size(116, 25);
		this.m_ᜁ.TabIndex = 7;
		this.m_ᜁ.Text = Selections.b("䅯䉱", a_);
		this.m_ᜂ.AutoSize = true;
		this.m_ᜂ.Location = new Point(88, 110);
		this.m_ᜂ.Name = Selections.b("ᱯ፱ᙳ፵ᑷ䡹", a_);
		this.m_ᜂ.Size = new Size(75, 15);
		this.m_ᜂ.TabIndex = 6;
		this.m_ᜂ.Text = Selections.b("쬜\uf105\u2d73쿺㐂", a_);
		ᜃ.Location = new Point(176, 64);
		ᜃ.Name = Selections.b("⡯ぱ㹳㉵ᅷॹࡻ", a_);
		ᜃ.Size = new Size(116, 25);
		ᜃ.TabIndex = 5;
		ᜃ.Text = Selections.b("䅯䉱", a_);
		ᜄ.AutoSize = true;
		ᜄ.Location = new Point(88, 67);
		ᜄ.Name = Selections.b("ᱯ፱ᙳ፵ᑷ䭹", a_);
		ᜄ.Size = new Size(75, 15);
		ᜄ.TabIndex = 4;
		ᜄ.Text = Selections.b("쬜\uf105ⱳ쿺㐂", a_);
		ᜅ.DialogResult = DialogResult.Cancel;
		ᜅ.Location = new Point(391, 319);
		ᜅ.Name = Selections.b("ቯݱsɵ\u1777ᑹ乻", a_);
		ᜅ.Size = new Size(97, 39);
		ᜅ.TabIndex = 9;
		ᜅ.Text = Selections.b("\ua63c靖", a_);
		ᜅ.UseVisualStyleBackColor = true;
		ᜆ.DialogResult = DialogResult.OK;
		ᜆ.Location = new Point(245, 319);
		ᜆ.Name = Selections.b("ቯݱsɵ\u1777ᑹ䵻", a_);
		ᜆ.Size = new Size(97, 39);
		ᜆ.TabIndex = 8;
		ᜆ.Text = Selections.b("ḗ\ue82a", a_);
		ᜆ.UseVisualStyleBackColor = true;
		ᜆ.Click += ᜂ;
		ᜇ.Location = new Point(430, 109);
		ᜇ.Name = Selections.b("⥯㙱ᵳѵ⡷ᕹ\u0f7b", a_);
		ᜇ.Size = new Size(116, 25);
		ᜇ.TabIndex = 13;
		ᜇ.Text = Selections.b("䅯䉱", a_);
		ᜈ.AutoSize = true;
		ᜈ.Location = new Point(342, 112);
		ᜈ.Name = Selections.b("ᱯ፱ᙳ፵ᑷ䥹", a_);
		ᜈ.Size = new Size(75, 15);
		ᜈ.TabIndex = 12;
		ᜈ.Text = Selections.b("⥯谧ᘬ苠ꗺ", a_);
		ᜉ.Location = new Point(430, 66);
		ᜉ.Name = Selections.b("⡯㙱ᵳѵ⡷ᕹ\u0f7b", a_);
		ᜉ.Size = new Size(116, 25);
		ᜉ.TabIndex = 11;
		ᜉ.Text = Selections.b("䅯䉱", a_);
		ᜊ.AutoSize = true;
		ᜊ.Location = new Point(342, 69);
		ᜊ.Name = Selections.b("ᱯ፱ᙳ፵ᑷ乹", a_);
		ᜊ.Size = new Size(75, 15);
		ᜊ.TabIndex = 10;
		ᜊ.Text = Selections.b("⡯谧ᘬ苠ꗺ", a_);
		ᜋ.AutoSize = true;
		ᜋ.Location = new Point(387, 180);
		ᜋ.Name = Selections.b("⡯⩱び⽵", a_);
		ᜋ.Size = new Size(89, 19);
		ᜋ.TabIndex = 14;
		ᜋ.Text = Selections.b("Њ㨃✑ئ", a_);
		ᜋ.UseVisualStyleBackColor = true;
		ᜋ.CheckedChanged += ᜁ;
		ᜌ.AutoSize = true;
		ᜌ.Location = new Point(387, 216);
		ᜌ.Name = Selections.b("⍯\u1b71\u1a73ᅵᑷό㡻❽", a_);
		ᜌ.Size = new Size(89, 19);
		ᜌ.TabIndex = 15;
		ᜌ.Text = Selections.b("┼堿✑ئ", a_);
		ᜌ.UseVisualStyleBackColor = true;
		ᜌ.CheckedChanged += ᜀ;
		AutoScaleDimensions = new SizeF(8f, 15f);
		AutoScaleMode = AutoScaleMode.Font;
		ClientSize = new Size(863, 450);
		Controls.Add(ᜌ);
		Controls.Add(ᜋ);
		Controls.Add(ᜇ);
		Controls.Add(ᜈ);
		Controls.Add(ᜉ);
		Controls.Add(ᜊ);
		Controls.Add(ᜅ);
		Controls.Add(ᜆ);
		Controls.Add(this.m_ᜁ);
		Controls.Add(this.m_ᜂ);
		Controls.Add(ᜃ);
		Controls.Add(ᜄ);
		Name = Selections.b("\u206f㹱⑳\u1775\u0a77᭹", a_);
		Text = Selections.b("\u206f㹱⑳\u1775\u0a77᭹", a_);
		ResumeLayout(performLayout: false);
		PerformLayout();
	}
}
