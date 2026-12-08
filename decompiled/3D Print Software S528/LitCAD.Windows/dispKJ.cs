using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using LitCAD.ApplicationServices;

namespace LitCAD.Windows;

public class dispKJ : Form
{
	public int Timen;

	private IContainer m_ᜀ;

	private PictureBox ᜁ;

	private Timer ᜂ;

	public dispKJ()
	{
		int a_ = 15;
		Timen = 0;
		this.m_ᜀ = null;
		base._002Ector();
		ᜀ();
		try
		{
			string text = Application.StartupPath + Selections.b("⵰\u2072Ŵᙶ\u0b78\u0f7a\u2d7c兾\ueb80\uf382\ue284", a_);
			Bitmap bitmap = new Bitmap(text);
			Point point = new Point(bitmap.Size);
			if (point.X <= ᜁ.Size.Width && point.Y <= ᜁ.Size.Height)
			{
				ᜁ.SizeMode = PictureBoxSizeMode.CenterImage;
			}
			else
			{
				ᜁ.SizeMode = PictureBoxSizeMode.Zoom;
			}
			ᜁ.LoadAsync(text);
		}
		catch
		{
		}
		ᜂ.Start();
		Timen = 0;
	}

	private void ᜀ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			if (true)
			{
			}
			Timen++;
			bool flag = Timen > 2;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					Dispose();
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
			int num = 2;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 2:
					if (disposing)
					{
						if (true)
						{
						}
						num = 4;
					}
					else
					{
						num = 5;
					}
					continue;
				case 4:
					num = 6;
					continue;
				case 6:
					num2 = ((this.m_ᜀ != null) ? 1 : 0);
					goto IL_006d;
				case 1:
					this.m_ᜀ.Dispose();
					num = 0;
					continue;
				case 3:
					if (flag)
					{
						num = 1;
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
					num = 3;
					continue;
				}
				break;
			}
		}
	}

	private void ᜀ()
	{
		int a_ = 17;
		if (true)
		{
		}
		this.m_ᜀ = new Container();
		ᜁ = new PictureBox();
		ᜂ = new Timer(this.m_ᜀ);
		((ISupportInitialize)ᜁ).BeginInit();
		SuspendLayout();
		ᜁ.BackColor = Color.Transparent;
		ᜁ.Dock = DockStyle.Fill;
		ᜁ.Location = new Point(0, 0);
		ᜁ.Name = Selections.b("Ͳᱴᑶ൸\u0e7a\u0f7c\u1a7e쎀\uec82ﶄ뚆", a_);
		ᜁ.Size = new Size(1260, 627);
		ᜁ.TabIndex = 0;
		ᜁ.TabStop = false;
		ᜂ.Interval = 1000;
		ᜂ.Tick += ᜀ;
		AutoScaleDimensions = new SizeF(8f, 15f);
		AutoScaleMode = AutoScaleMode.Font;
		ClientSize = new Size(1260, 627);
		Controls.Add(ᜁ);
		FormBorderStyle = FormBorderStyle.None;
		Name = Selections.b("\u1772ᱴѶॸぺ㝼", a_);
		Text = Selections.b("\u1772ᱴѶॸぺ㝼", a_);
		((ISupportInitialize)ᜁ).EndInit();
		ResumeLayout(performLayout: false);
	}
}
