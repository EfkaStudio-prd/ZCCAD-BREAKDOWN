using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using DevComponents.Editors;

namespace ParaMeter;

public class password : Form
{
	private IContainer m_ᜀ = null;

	private ComboBoxEx m_ᜁ;

	private ComboItem ᜂ;

	private ComboItem ᜃ;

	private ComboItem ᜄ;

	private LabelX ᜅ;

	private ButtonX ᜆ;

	private TextBoxX ᜇ;

	private LabelX ᜈ;

	public string mPasswordStr = "";

	public string mUserName = "";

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
						num = 0;
					}
					else
					{
						num = 5;
					}
					continue;
				case 0:
					num = 2;
					continue;
				case 2:
					num2 = ((this.m_ᜀ == null) ? 1 : 0);
					goto IL_006d;
				case 1:
					this.m_ᜀ.Dispose();
					num = 6;
					continue;
				case 3:
					if (!flag)
					{
						num = 1;
						continue;
					}
					goto case 6;
				case 5:
					num2 = 1;
					goto IL_006d;
				case 6:
					{
						base.Dispose(disposing);
						return;
					}
					IL_006d:
					flag = (byte)num2 != 0;
					num = 3;
					continue;
				}
				break;
			}
		}
	}

	private void ᜀ()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		int a_ = 8;
		if (true)
		{
		}
		this.m_ᜁ = new ComboBoxEx();
		ᜂ = new ComboItem();
		ᜃ = new ComboItem();
		ᜄ = new ComboItem();
		ᜅ = new LabelX();
		ᜆ = new ButtonX();
		ᜇ = new TextBoxX();
		ᜈ = new LabelX();
		SuspendLayout();
		((ListControl)(object)this.m_ᜁ).DisplayMember = IniFile.b("鋅귇닉룋", a_);
		((ComboBox)(object)this.m_ᜁ).DrawMode = DrawMode.OwnerDrawFixed;
		((ListControl)(object)this.m_ᜁ).FormattingEnabled = true;
		((ComboBox)(object)this.m_ᜁ).ItemHeight = 15;
		this.m_ᜁ.Items.AddRange(new object[3] { ᜂ, ᜃ, ᜄ });
		((Control)(object)this.m_ᜁ).Location = new Point(161, 63);
		((Control)(object)this.m_ᜁ).Name = IniFile.b("鏅믇꿉뻋胍뇏뿑뇓", a_);
		((Control)(object)this.m_ᜁ).Size = new Size(72, 21);
		this.m_ᜁ.Style = (eDotNetBarStyle)7;
		((Control)(object)this.m_ᜁ).TabIndex = 9;
		ᜂ.Text = IniFile.b("\u0ba1针銝\uea46羚", a_);
		ᜃ.Text = IniFile.b("㊻⚈銝\uea46羚", a_);
		ᜄ.Text = IniFile.b("枾캳銝\uea46羚", a_);
		((BaseItemControl)ᜅ).BackgroundStyle.Class = "";
		((BaseItemControl)ᜅ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ᜅ).Location = new Point(80, 63);
		((Control)(object)ᜅ).Name = IniFile.b("\uaac5꧇\ua8c9꧋ꋍ裏\ue0d1", a_);
		((Control)(object)ᜅ).Size = new Size(52, 21);
		((Control)(object)ᜅ).TabIndex = 8;
		((Control)(object)ᜅ).Text = IniFile.b("\ue048ﾥ", a_);
		((Control)(object)ᜆ).AccessibleRole = AccessibleRole.PushButton;
		ᜆ.ColorTable = (eButtonColor)3;
		((Control)(object)ᜆ).Location = new Point(259, 105);
		((Control)(object)ᜆ).Name = IniFile.b("꓅뷇뻉룋ꇍ뻏諑\ue5d3", a_);
		((Control)(object)ᜆ).Size = new Size(61, 22);
		((PopupItemControl)ᜆ).Style = (eDotNetBarStyle)7;
		((Control)(object)ᜆ).TabIndex = 7;
		((Control)(object)ᜆ).Text = IniFile.b("\ua8bd劜", a_);
		((Control)(object)ᜆ).Click += ᜁ;
		ᜇ.Border.Class = IniFile.b("鋅귇닉룋賍뿏\uaad1雓맕\uaad7뻙맛곝", a_);
		ᜇ.Border.CornerType = (eCornerType)1;
		((Control)(object)ᜇ).Location = new Point(161, 101);
		((Control)(object)ᜇ).Name = IniFile.b("雅꧇막뿋駍뿏ꃑ냓觕鯗뗙닛ꫝ鋟跡裣", a_);
		((Control)(object)ᜇ).Size = new Size(70, 21);
		((Control)(object)ᜇ).TabIndex = 6;
		((TextBoxBase)(object)ᜇ).Click += ᜀ;
		((BaseItemControl)ᜈ).BackgroundStyle.Class = "";
		((BaseItemControl)ᜈ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ᜈ).Location = new Point(80, 100);
		((Control)(object)ᜈ).Name = IniFile.b("\uaac5꧇\ua8c9꧋ꋍ裏\ue3d1", a_);
		((Control)(object)ᜈ).Size = new Size(64, 27);
		((Control)(object)ᜈ).TabIndex = 5;
		((Control)(object)ᜈ).Text = IniFile.b("\u009e즿퀶", a_);
		AutoScaleDimensions = new SizeF(6f, 12f);
		AutoScaleMode = AutoScaleMode.Font;
		ClientSize = new Size(400, 191);
		Controls.Add((Control)(object)this.m_ᜁ);
		Controls.Add((Control)(object)ᜅ);
		Controls.Add((Control)(object)ᜆ);
		Controls.Add((Control)(object)ᜇ);
		Controls.Add((Control)(object)ᜈ);
		Name = IniFile.b("뛅꧇막뿋맍뿏ꃑ냓", a_);
		Text = IniFile.b("뛅꧇막뿋맍뿏ꃑ냓", a_);
		ResumeLayout(performLayout: false);
	}

	public password()
	{
		ᜀ();
	}

	private void ᜁ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			bool flag = !(((Control)(object)ᜇ).Text == "");
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (!flag)
					{
						num = 4;
						continue;
					}
					flag = !(((Control)(object)this.m_ᜁ).Text == "");
					num = 0;
					continue;
				case 5:
					num = 3;
					continue;
				case 3:
					return;
				case 0:
					if (!flag)
					{
						num = 5;
						continue;
					}
					mUserName = ((Control)(object)this.m_ᜁ).Text;
					mPasswordStr = ((Control)(object)ᜇ).Text;
					Close();
					num = 1;
					continue;
				case 4:
					num = 2;
					continue;
				case 2:
					if (1 == 0)
					{
					}
					return;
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
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((TextBox)A_0).Text = key.numberstr;
					num = 1;
					continue;
				case 1:
					if (1 == 0)
					{
					}
					return;
				}
				break;
			}
		}
	}
}
