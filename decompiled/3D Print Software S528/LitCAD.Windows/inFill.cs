using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using LitCAD.ApplicationServices;

namespace LitCAD.Windows;

public class inFill : Form
{
	public double infillJJ;

	public double infillBJ;

	public double infillJD;

	public double infillJJ2;

	public int LJNCY;

	public int MBNCY;

	public double infillJJMB;

	public double infillBJMB;

	public double infillJDMB;

	public double infillJJ2MB;

	public int LJNCYMB;

	public int MBNCYMB;

	public double infillJJDB;

	public double infillBJDB;

	public double infillJDDB;

	public double infillJJ2DB;

	public int LJNCYDB;

	public int MBNCYDB;

	public int ninfillT;

	private IContainer m_ᜀ;

	private Label m_ᜁ;

	private TextBox m_ᜂ;

	private TextBox m_ᜃ;

	private Label m_ᜄ;

	private TextBox ᜅ;

	private Label ᜆ;

	private Button ᜇ;

	private Button ᜈ;

	private TextBox ᜉ;

	private Label ᜊ;

	private CheckBox ᜋ;

	private CheckBox ᜌ;

	private CheckBox ᜍ;

	private CheckBox ᜎ;

	private CheckBox ᜏ;

	public inFill(int nLanguage)
	{
		int a_ = 14;
		infillJJ = 150.0;
		infillBJ = -40.0;
		infillJD = 20.0;
		infillJJ2 = 150.0;
		LJNCY = 0;
		MBNCY = 0;
		infillJJMB = 150.0;
		infillBJMB = -40.0;
		infillJDMB = 20.0;
		infillJJ2MB = 150.0;
		LJNCYMB = 0;
		MBNCYMB = 0;
		infillJJDB = 150.0;
		infillBJDB = -40.0;
		infillJDDB = 20.0;
		infillJJ2DB = 150.0;
		LJNCYDB = 0;
		MBNCYDB = 0;
		ninfillT = 0;
		this.m_ᜀ = null;
		base._002Ector();
		ᜀ();
		if (nLanguage != 0)
		{
			this.m_ᜁ.Text = Selections.b("㙯\u1b71ᡳ\u1a75塷ॹ౻ώ\ue37f\ueb81\uea83\ue185", a_);
			ᜊ.Text = Selections.b("㙯\u1b71ᡳ\u1a75塷ॹ౻ώ\ue37f\ueb81\uea83\ue185몇", a_);
			this.m_ᜄ.Text = Selections.b("㉯ᵱųᡵᱷ᭹\u0e7bݽꁿ\ue681\ued83\uf585ﲇ\ueb89\ue28b\ued8d\uf58f", a_);
			ᜆ.Text = Selections.b("ㅯᱱ፳\u1a75ᵷ", a_);
			ᜇ.Text = Selections.b("\u036fݱٳ፵", a_);
			ᜈ.Text = Selections.b("፯፱\u1a73ᕵᵷᙹ", a_);
			ᜋ.Text = Selections.b("⑯\u1a71ᅳ噵᭷ᕹၻች\ue17f\uf081ꒃ\ue285\ue787\uef89ﾋ꺍ﺏ\ufd91\ue093뚕\ue897ﮙ\uee9b\uea9d즟송춣횥즧\udea9즫", a_);
			ᜌ.Text = Selections.b("⑯\u1a71ᅳ噵ࡷ᭹ቻ᭽\uec7fꊁ\ue083\ue985\ued87黎겋\ue08dﾏ\ue691뒓\ue695聯\ue899\ue89b\uf79d쎟쮡풣장\udca7쾩", a_);
			ᜎ.Text = Selections.b("㝯qᵳት塷ᱹᕻች\uec7f\ueb81\uea83\ue185", a_);
			ᜍ.Text = Selections.b("\u206f፱\u1a73፵ᑷ婹\u1a7b\u177d\uec7f\uee81\ued83\ue885\uef87", a_);
			ᜏ.Text = Selections.b("㉯ᵱsɵ\u1777\u1779屻\u0e7d\uec7f\ue381\uf083\ue385ꢇ\uec89\ue58b\ue28dﲏﮑ望\uf195", a_);
		}
		else
		{
			this.m_ᜁ.Text = Selections.b("\u1b37㜠胦꯸", a_);
			this.m_ᜄ.Text = Selections.b("짠㸄ꧾ촌", a_);
			ᜆ.Text = Selections.b("ꋦ퐯", a_);
			ᜇ.Text = Selections.b("ḗ\ue82a", a_);
			ᜈ.Text = Selections.b("\ua63c靖", a_);
			ᜊ.Text = Selections.b("\u1b37㜠胦꯸䩷", a_);
			ᜋ.Text = Selections.b("껠\u2df8礽됦瘹", a_);
			ᜌ.Text = Selections.b("ዸഖ礽됦瘹", a_);
			ᜎ.Text = Selections.b("ℐ丙Ἣ㌤", a_);
			ᜍ.Text = Selections.b("ዸഖἫ㌤", a_);
			ᜏ.Text = Selections.b("\ue531ഖἫ㌤", a_);
		}
	}

	public void SetValueTOF(double infillBJP, double infillJJP, double infillJDP, double infillJJ2P, int LJCYNP, int MBCYNP, int nFillT)
	{
		bool flag2 = default;
		bool flag3 = default;
		while (true)
		{
			bool flag = nFillT == 0;
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (flag)
					{
						num = 5;
						continue;
					}
					flag2 = nFillT == 1;
					num = 8;
					continue;
				case 1:
					if (flag3)
					{
						num = 0;
						continue;
					}
					return;
				case 4:
					infillBJMB = infillBJP;
					infillJJMB = infillJJP;
					infillJDMB = infillJDP;
					infillJJ2MB = infillJJ2P;
					LJNCYMB = LJCYNP;
					MBNCYMB = MBCYNP;
					num = 2;
					continue;
				case 2:
					return;
				case 5:
					infillBJ = infillBJP;
					infillJJ = infillJJP;
					infillJD = infillJDP;
					infillJJ2 = infillJJ2P;
					LJNCY = LJCYNP;
					MBNCY = MBCYNP;
					num = 3;
					continue;
				case 3:
					return;
				case 0:
					infillBJDB = infillBJP;
					infillJJDB = infillJJP;
					infillJDDB = infillJDP;
					infillJJ2DB = infillJJ2P;
					LJNCYDB = LJCYNP;
					MBNCYDB = MBCYNP;
					num = 6;
					continue;
				case 6:
					return;
				case 8:
					if (!flag2)
					{
						if (true)
						{
						}
						flag3 = nFillT == 2;
						num = 1;
					}
					else
					{
						num = 4;
					}
					continue;
				}
				break;
			}
		}
	}

	public void SetPara2(double infillBJ, double infillJJ, double infillJD, double infillJJ2, int LJCYN, int MBCYN)
	{
		int a_ = 18;
		bool flag2 = default;
		while (true)
		{
			this.m_ᜂ.Text = infillJJ.ToString(Selections.b("㉳䑵", a_));
			this.m_ᜃ.Text = infillBJ.ToString(Selections.b("㉳䑵", a_));
			ᜅ.Text = infillJD.ToString(Selections.b("㉳䑵", a_));
			ᜉ.Text = infillJJ2.ToString(Selections.b("㉳䑵", a_));
			bool flag = LJCYN == 0;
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
					ᜋ.Checked = true;
					num = 5;
					continue;
				case 4:
					if (true)
					{
					}
					ᜌ.Checked = false;
					num = 6;
					continue;
				case 6:
					return;
				case 3:
				case 5:
					flag2 = MBCYN == 0;
					num = 7;
					continue;
				case 7:
					if (flag2)
					{
						num = 4;
						continue;
					}
					ᜌ.Checked = true;
					num = 0;
					continue;
				case 2:
					ᜋ.Checked = false;
					num = 3;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	public void SetPara(double infillBJ, double infillJJ, double infillJD, double infillJJ2, int LJCYN, int MBCYN, int nFillT)
	{
		int a_ = 16;
		switch (0)
		{
		}
		bool flag4 = default;
		bool flag5 = default;
		bool flag3 = default;
		bool flag2 = default;
		while (true)
		{
			this.m_ᜂ.Text = infillJJ.ToString(Selections.b("㑱䙳", a_));
			this.m_ᜃ.Text = infillBJ.ToString(Selections.b("㑱䙳", a_));
			ᜅ.Text = infillJD.ToString(Selections.b("㑱䙳", a_));
			ᜉ.Text = infillJJ2.ToString(Selections.b("㑱䙳", a_));
			bool flag = LJCYN == 0;
			int num = 15;
			while (true)
			{
				switch (num)
				{
				case 15:
					if (flag)
					{
						num = 2;
						continue;
					}
					ᜋ.Checked = true;
					num = 5;
					continue;
				case 4:
					if (flag4)
					{
						num = 14;
						continue;
					}
					flag5 = nFillT == 2;
					num = 13;
					continue;
				case 0:
				case 16:
					flag3 = nFillT == 0;
					num = 12;
					continue;
				case 12:
					if (!flag3)
					{
						flag4 = nFillT == 1;
						num = 4;
					}
					else
					{
						num = 8;
					}
					continue;
				case 13:
					if (flag5)
					{
						num = 10;
						continue;
					}
					return;
				case 2:
					ᜋ.Checked = false;
					num = 9;
					continue;
				case 14:
					ᜎ.Checked = true;
					num = 6;
					continue;
				case 6:
					return;
				case 10:
					ᜏ.Checked = true;
					num = 1;
					continue;
				case 1:
					return;
				case 5:
				case 9:
					flag2 = MBCYN == 0;
					num = 11;
					continue;
				case 11:
					if (true)
					{
					}
					if (!flag2)
					{
						ᜌ.Checked = true;
						num = 0;
					}
					else
					{
						num = 7;
					}
					continue;
				case 8:
					ᜍ.Checked = true;
					num = 3;
					continue;
				case 3:
					return;
				case 7:
					ᜌ.Checked = false;
					num = 16;
					continue;
				}
				break;
			}
		}
	}

	private void ᜄ(object A_0, EventArgs A_1)
	{
	}

	private void ᜃ(object A_0, EventArgs A_1)
	{
		switch (0)
		{
		}
		bool flag3 = default;
		bool flag4 = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = ᜍ.Checked;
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
					flag3 = ᜎ.Checked;
					num = 5;
					continue;
				case 4:
				case 14:
					flag4 = ᜌ.Checked;
					num = 7;
					continue;
				case 7:
					if (flag4)
					{
						num = 1;
						continue;
					}
					MBNCY = 0;
					num = 8;
					continue;
				case 13:
					LJNCY = 1;
					num = 14;
					continue;
				case 5:
					if (flag3)
					{
						num = 6;
						continue;
					}
					ninfillT = 2;
					num = 11;
					continue;
				case 1:
					MBNCY = 1;
					num = 2;
					continue;
				case 2:
					return;
				case 3:
					ninfillT = 0;
					num = 9;
					continue;
				case 8:
					return;
				case 6:
					ninfillT = 1;
					if (true)
					{
					}
					num = 12;
					continue;
				case 9:
				case 11:
				case 12:
					infillJJ = Convert.ToDouble(this.m_ᜂ.Text);
					infillBJ = Convert.ToDouble(this.m_ᜃ.Text);
					infillJD = Convert.ToDouble(ᜅ.Text);
					infillJJ2 = Convert.ToDouble(ᜉ.Text);
					flag2 = ᜋ.Checked;
					num = 10;
					continue;
				case 10:
					if (!flag2)
					{
						LJNCY = 0;
						num = 4;
					}
					else
					{
						num = 13;
					}
					continue;
				}
				break;
			}
		}
	}

	private void ᜂ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			bool flag = ᜍ.Checked;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!flag) ? 3 : 2);
					continue;
				case 3:
					if (1 == 0)
					{
					}
					return;
				case 2:
					ᜎ.Checked = false;
					ᜏ.Checked = false;
					SetPara2(infillBJ, infillJJ, infillJD, infillJJ2, LJNCY, MBNCY);
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	private void ᜁ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			bool flag = ᜎ.Checked;
			if (true)
			{
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!flag) ? 2 : 0);
					continue;
				case 2:
					return;
				case 0:
					ᜍ.Checked = false;
					ᜏ.Checked = false;
					SetPara2(infillBJMB, infillJJMB, infillJDMB, infillJJ2MB, LJNCYMB, MBNCYMB);
					num = 3;
					continue;
				case 3:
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
			bool flag = ᜏ.Checked;
			if (true)
			{
			}
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!flag) ? 3 : 0);
					continue;
				case 3:
					return;
				case 0:
					ᜍ.Checked = false;
					ᜎ.Checked = false;
					SetPara2(infillBJDB, infillJJDB, infillJDDB, infillJJ2DB, LJNCYDB, MBNCYDB);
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
			int num = 4;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 4:
					num = ((!disposing) ? 3 : 2);
					continue;
				case 2:
					num = 6;
					continue;
				case 6:
					num2 = ((this.m_ᜀ != null) ? 1 : 0);
					goto IL_0065;
				case 1:
					this.m_ᜀ.Dispose();
					num = 0;
					continue;
				case 5:
					if (flag)
					{
						num = 1;
						continue;
					}
					goto case 0;
				case 3:
					num2 = 0;
					goto IL_0065;
				case 0:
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
		int a_ = 2;
		if (true)
		{
		}
		this.m_ᜁ = new Label();
		this.m_ᜂ = new TextBox();
		this.m_ᜃ = new TextBox();
		this.m_ᜄ = new Label();
		ᜅ = new TextBox();
		ᜆ = new Label();
		ᜇ = new Button();
		ᜈ = new Button();
		ᜉ = new TextBox();
		ᜊ = new Label();
		ᜋ = new CheckBox();
		ᜌ = new CheckBox();
		ᜍ = new CheckBox();
		ᜎ = new CheckBox();
		ᜏ = new CheckBox();
		SuspendLayout();
		this.m_ᜁ.AutoSize = true;
		this.m_ᜁ.Location = new Point(125, 87);
		this.m_ᜁ.Name = Selections.b("ࡣݥ੧ཀྵk彭", a_);
		this.m_ᜁ.Size = new Size(67, 15);
		this.m_ᜁ.TabIndex = 0;
		this.m_ᜁ.Text = Selections.b("༻⌴鳲럤", a_);
		this.m_ᜂ.Location = new Point(213, 84);
		this.m_ᜂ.Name = Selections.b("\u0d63ࡥ\u0e67\u0369kɭ⑯ㅱ㹳㩵", a_);
		this.m_ᜂ.Size = new Size(116, 25);
		this.m_ᜂ.TabIndex = 1;
		this.m_ᜂ.Text = Selections.b("啣卥塧", a_);
		this.m_ᜃ.Location = new Point(213, 175);
		this.m_ᜃ.Name = Selections.b("\u0d63ࡥ\u0e67\u0369kɭ㉯㡱㹳㩵", a_);
		this.m_ᜃ.Size = new Size(116, 25);
		this.m_ᜃ.TabIndex = 3;
		this.m_ᜃ.Text = Selections.b("䥣剥塧", a_);
		this.m_ᜃ.TextChanged += ᜄ;
		this.m_ᜄ.AutoSize = true;
		this.m_ᜄ.Location = new Point(125, 178);
		this.m_ᜄ.Name = Selections.b("ࡣݥ੧ཀྵk屭", a_);
		this.m_ᜄ.Size = new Size(67, 15);
		this.m_ᜄ.TabIndex = 2;
		this.m_ᜄ.Text = Selections.b("\uddec⨐뗪턐", a_);
		ᜅ.Location = new Point(213, 216);
		ᜅ.Name = Selections.b("\u0d63ࡥ\u0e67\u0369kɭㅯᱱ፳\u1a75ᵷ", a_);
		ᜅ.Size = new Size(116, 25);
		ᜅ.TabIndex = 5;
		ᜅ.Text = Selections.b("噣噥", a_);
		ᜆ.AutoSize = true;
		ᜆ.Location = new Point(125, 219);
		ᜆ.Name = Selections.b("ࡣݥ੧ཀྵk嵭", a_);
		ᜆ.Size = new Size(37, 15);
		ᜆ.TabIndex = 4;
		ᜆ.Text = Selections.b("뛪쀻", a_);
		ᜇ.DialogResult = DialogResult.OK;
		ᜇ.Location = new Point(445, 210);
		ᜇ.Name = Selections.b("٣፥ᱧṩ\u036bm䅯", a_);
		ᜇ.Size = new Size(97, 39);
		ᜇ.TabIndex = 6;
		ᜇ.Text = Selections.b("ਛﰾ", a_);
		ᜇ.UseVisualStyleBackColor = true;
		ᜇ.Click += ᜃ;
		ᜈ.DialogResult = DialogResult.Cancel;
		ᜈ.Location = new Point(591, 210);
		ᜈ.Name = Selections.b("٣፥ᱧṩ\u036bm䉯", a_);
		ᜈ.Size = new Size(97, 39);
		ᜈ.TabIndex = 7;
		ᜈ.Text = Selections.b("눰\uee08", a_);
		ᜈ.UseVisualStyleBackColor = true;
		ᜉ.Location = new Point(213, 130);
		ᜉ.Name = Selections.b("\u0d63ࡥ\u0e67\u0369kɭ⑯ㅱ㹳㩵䩷", a_);
		ᜉ.Size = new Size(116, 25);
		ᜉ.TabIndex = 9;
		ᜉ.Text = Selections.b("啣卥塧", a_);
		ᜊ.AutoSize = true;
		ᜊ.Location = new Point(125, 133);
		ᜊ.Name = Selections.b("ࡣݥ੧ཀྵk婭", a_);
		ᜊ.Size = new Size(75, 15);
		ᜊ.TabIndex = 8;
		ᜊ.Text = Selections.b("༻⌴鳲럤幫", a_);
		ᜋ.AutoSize = true;
		ᜋ.Location = new Point(421, 126);
		ᜋ.Name = Selections.b("ݣ\u0e65൧३ݫⱭὯ\u0a71䕳", a_);
		ᜋ.Size = new Size(104, 19);
		ᜋ.TabIndex = 10;
		ᜋ.Text = Selections.b("뫬㧬攩\ua83a戥", a_);
		ᜋ.UseVisualStyleBackColor = true;
		ᜌ.AutoSize = true;
		ᜌ.Location = new Point(421, 162);
		ᜌ.Name = Selections.b("ݣ\u0e65൧३ݫⱭὯ\u0a71䙳", a_);
		ᜌ.Size = new Size(104, 19);
		ᜌ.TabIndex = 11;
		ᜌ.Text = Selections.b("۴ᤂ攩\ua83a戥", a_);
		ᜌ.UseVisualStyleBackColor = true;
		ᜍ.AutoSize = true;
		ᜍ.Location = new Point(150, 29);
		ᜍ.Name = Selections.b("ݣ\u0e65൧३ݫⱭὯ\u0a71䝳", a_);
		ᜍ.Size = new Size(89, 19);
		ᜍ.TabIndex = 12;
		ᜍ.Text = Selections.b("۴ᤂ\u033f⼸", a_);
		ᜍ.UseVisualStyleBackColor = true;
		ᜍ.Click += ᜂ;
		ᜎ.AutoSize = true;
		ᜎ.Location = new Point(345, 29);
		ᜎ.Name = Selections.b("ݣ\u0e65൧३ݫⱭὯ\u0a71䁳", a_);
		ᜎ.Size = new Size(89, 19);
		ᜎ.TabIndex = 13;
		ᜎ.Text = Selections.b("㔜娍\u033f⼸", a_);
		ᜎ.UseVisualStyleBackColor = true;
		ᜎ.Click += ᜁ;
		ᜏ.AutoSize = true;
		ᜏ.Location = new Point(540, 29);
		ᜏ.Name = Selections.b("ݣ\u0e65൧३ݫⱭὯ\u0a71䅳", a_);
		ᜏ.Size = new Size(89, 19);
		ᜏ.TabIndex = 14;
		ᜏ.Text = Selections.b("\uf13dᤂ\u033f⼸", a_);
		ᜏ.UseVisualStyleBackColor = true;
		ᜏ.Click += ᜀ;
		AutoScaleDimensions = new SizeF(8f, 15f);
		AutoScaleMode = AutoScaleMode.Font;
		ClientSize = new Size(783, 292);
		Controls.Add(ᜏ);
		Controls.Add(ᜎ);
		Controls.Add(ᜍ);
		Controls.Add(ᜌ);
		Controls.Add(ᜋ);
		Controls.Add(ᜉ);
		Controls.Add(ᜊ);
		Controls.Add(ᜈ);
		Controls.Add(ᜇ);
		Controls.Add(ᜅ);
		Controls.Add(ᜆ);
		Controls.Add(this.m_ᜃ);
		Controls.Add(this.m_ᜄ);
		Controls.Add(this.m_ᜂ);
		Controls.Add(this.m_ᜁ);
		Name = Selections.b("\u0d63ࡥ\u2e67\u0369kɭ", a_);
		Text = Selections.b("\u0d63ࡥ\u2e67\u0369kɭ", a_);
		ResumeLayout(performLayout: false);
		PerformLayout();
	}
}
