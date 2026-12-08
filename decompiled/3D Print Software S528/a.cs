using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using LitCAD.ApplicationServices;
using LitCAD.Colors;
using LitCAD.DatabaseServices;

internal class a : Form
{
	public enum ᜀ
	{
		ᜀ,
		ᜁ
	}

	private class ᜁ
	{
		public LitCAD.Colors.Color ᜀ;

		public string ᜁ = "";

		public override string ToString()
		{
			int a_ = 15;
			bool flag2 = default;
			string result = default;
			while (true)
			{
				bool flag = ᜁ == null;
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 1:
						if (flag)
						{
							if (true)
							{
							}
							num = 0;
						}
						else
						{
							flag2 = ᜁ == "";
							num = 4;
						}
						continue;
					case 6:
						result = ᜀ.Name;
						num = 5;
						continue;
					case 4:
						if (flag2)
						{
							num = 6;
							continue;
						}
						result = ᜁ;
						num = 2;
						continue;
					case 0:
						result = Selections.b("磠騐\ue9ec״", a_);
						num = 3;
						continue;
					case 2:
					case 3:
					case 5:
						return result;
					}
					break;
				}
			}
		}
	}

	private readonly Layer m_ᜀ = null;

	private LitCAD.Colors.Color m_ᜁ;

	private readonly Database m_ᜂ;

	private ᜀ m_ᜃ = a.ᜀ.ᜀ;

	private Dictionary<LitCAD.Colors.Color, string> m_ᜄ = new Dictionary<LitCAD.Colors.Color, string>();

	private int m_ᜅ = -1;

	private IContainer ᜆ = null;

	private TextBox ᜇ;

	private Label ᜈ;

	private Label ᜉ;

	private ComboBox ᜊ;

	private Button ᜋ;

	private Button ᜌ;

	public a(ᜀ A_0, Layer A_1, Database A_2)
	{
		this.m_ᜃ = A_0;
		this.m_ᜂ = A_2;
		if (this.m_ᜃ != a.ᜀ.ᜁ)
		{
			this.m_ᜀ = new Layer();
			this.m_ᜀ.name = "";
			this.m_ᜀ.color = LitCAD.Colors.Color.FromRGB(byte.MaxValue, byte.MaxValue, byte.MaxValue);
		}
		else
		{
			this.m_ᜀ = A_1;
		}
		ᜀ();
		ᜄ();
		if (this.m_ᜀ != null)
		{
			ᜇ.Text = this.m_ᜀ.name;
		}
		ᜃ();
	}

	private void ᜄ()
	{
		int a_ = 19;
		bool flag2 = default;
		while (true)
		{
			this.m_ᜄ.Add(LitCAD.Colors.Color.FromRGB(byte.MaxValue, 0, 0), Selections.b("휊", a_));
			this.m_ᜄ.Add(LitCAD.Colors.Color.FromRGB(byte.MaxValue, byte.MaxValue, 0), Selections.b("뇪", a_));
			this.m_ᜄ.Add(LitCAD.Colors.Color.FromRGB(0, byte.MaxValue, 0), Selections.b("訊", a_));
			this.m_ᜄ.Add(LitCAD.Colors.Color.FromRGB(0, byte.MaxValue, byte.MaxValue), Selections.b("⟣", a_));
			this.m_ᜄ.Add(LitCAD.Colors.Color.FromRGB(0, 0, byte.MaxValue), Selections.b("\ua8f0", a_));
			this.m_ᜄ.Add(LitCAD.Colors.Color.FromRGB(byte.MaxValue, 0, byte.MaxValue), Selections.b("縙픈", a_));
			this.m_ᜄ.Add(LitCAD.Colors.Color.FromRGB(byte.MaxValue, byte.MaxValue, byte.MaxValue), Selections.b("ࠂ", a_));
			bool flag = this.m_ᜀ != null;
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (true)
					{
					}
					if (flag)
					{
						num = 0;
						continue;
					}
					return;
				case 3:
					num = 1;
					continue;
				case 1:
					return;
				case 2:
					this.m_ᜄ.Add(this.m_ᜀ.color, this.m_ᜀ.color.Name);
					num = 3;
					continue;
				case 0:
					flag2 = !this.m_ᜄ.ContainsKey(this.m_ᜀ.color);
					num = 5;
					continue;
				case 5:
					if (flag2)
					{
						num = 2;
						continue;
					}
					goto case 3;
				}
				break;
			}
		}
	}

	private void ᜃ()
	{
		switch (0)
		{
		}
		if (true)
		{
		}
		using (Dictionary<LitCAD.Colors.Color, string>.Enumerator enumerator = this.m_ᜄ.GetEnumerator())
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = 2;
					continue;
				case 2:
					if (enumerator.MoveNext())
					{
						KeyValuePair<LitCAD.Colors.Color, string> current = enumerator.Current;
						ᜁ ᜁ2 = new ᜁ();
						ᜁ2.ᜀ = current.Key;
						ᜁ2.ᜁ = current.Value;
						ᜊ.Items.Add(ᜁ2);
						num = 3;
					}
					else
					{
						num = 0;
					}
					continue;
				case 0:
					num = 4;
					continue;
				case 4:
					break;
				}
				break;
			}
		}
		this.m_ᜅ = ᜊ.Items.Count;
		ᜁ ᜁ3 = new ᜁ();
		ᜁ3.ᜁ = null;
		ᜊ.Items.Add(ᜁ3);
		this.m_ᜁ = this.m_ᜀ.color;
		ᜀ(this.m_ᜁ);
		ᜊ.SelectedIndexChanged += ᜂ;
	}

	private void ᜀ(LitCAD.Colors.Color A_0)
	{
		switch (0)
		{
		}
		bool flag = default;
		ᜁ ᜁ3 = default;
		bool flag4 = default;
		bool flag3 = default;
		bool flag2 = default;
		while (true)
		{
			int num = -1;
			int num2 = 0;
			int num3 = 0;
			while (true)
			{
				switch (num3)
				{
				case 0:
				case 6:
					flag = num2 < ᜊ.Items.Count;
					num3 = 8;
					continue;
				case 8:
					if (!flag)
					{
						num3 = 4;
						continue;
					}
					ᜁ3 = ᜊ.Items[num2] as ᜁ;
					flag4 = ᜁ3.ᜁ != null;
					num3 = 7;
					continue;
				case 5:
					num2++;
					num3 = 6;
					continue;
				case 10:
					flag3 = ᜁ3.ᜀ == A_0;
					num3 = 3;
					continue;
				case 3:
					num3 = ((!flag3) ? 5 : 2);
					continue;
				case 7:
					if (flag4)
					{
						num3 = 10;
						continue;
					}
					goto case 5;
				case 4:
				case 11:
					flag2 = num == -1;
					num3 = 12;
					continue;
				case 12:
					if (flag2)
					{
						num3 = 1;
						continue;
					}
					goto case 9;
				case 1:
				{
					if (true)
					{
					}
					ᜁ ᜁ2 = new ᜁ();
					ᜁ2.ᜀ = A_0;
					ᜊ.Items.Insert(this.m_ᜅ, ᜁ2);
					num = this.m_ᜅ;
					num3 = 9;
					continue;
				}
				case 2:
					num = num2;
					num3 = 11;
					continue;
				case 9:
					ᜊ.SelectedIndex = num;
					return;
				}
				break;
			}
		}
	}

	private void ᜂ(object A_0, EventArgs A_1)
	{
		switch (0)
		{
		}
		ᜁ ᜁ2 = default;
		bool flag3 = default;
		ColorDialog colorDialog = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = ᜊ.SelectedItem == null;
			int num = 10;
			while (true)
			{
				switch (num)
				{
				case 10:
					if (flag)
					{
						num = 5;
						continue;
					}
					ᜁ2 = ᜊ.SelectedItem as ᜁ;
					flag3 = ᜁ2.ᜁ == null;
					num = 6;
					continue;
				case 3:
					ᜀ(this.m_ᜁ = LitCAD.Colors.Color.FromColor(colorDialog.Color));
					num = 7;
					continue;
				case 6:
					if (flag3)
					{
						num = 0;
						continue;
					}
					this.m_ᜁ = ᜁ2.ᜀ;
					num = 2;
					continue;
				case 2:
					return;
				case 5:
					num = 9;
					continue;
				case 9:
					return;
				case 7:
				case 8:
					num = 4;
					continue;
				case 4:
					return;
				case 0:
				{
					if (true)
					{
					}
					colorDialog = new ColorDialog();
					colorDialog.AllowFullOpen = true;
					colorDialog.SolidColorOnly = true;
					DialogResult dialogResult = colorDialog.ShowDialog();
					flag2 = dialogResult == DialogResult.OK;
					num = 1;
					continue;
				}
				case 1:
					if (!flag2)
					{
						ᜀ(this.m_ᜁ);
						num = 8;
					}
					else
					{
						num = 3;
					}
					continue;
				}
				break;
			}
		}
	}

	[SpecialName]
	private string ᜂ()
	{
		return ᜇ.Text.Trim();
	}

	[SpecialName]
	private LitCAD.Colors.Color ᜁ()
	{
		LitCAD.Colors.Color result = default;
		while (true)
		{
			bool flag = ᜊ.SelectedItem == null;
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					if (flag)
					{
						num = 0;
						continue;
					}
					ᜁ ᜁ2 = ᜊ.SelectedItem as ᜁ;
					result = ᜁ2.ᜀ;
					num = 1;
					continue;
				}
				case 1:
					if (1 == 0)
					{
					}
					goto case 2;
				case 0:
					result = LitCAD.Colors.Color.FromRGB(byte.MaxValue, byte.MaxValue, byte.MaxValue);
					num = 2;
					continue;
				case 2:
					return result;
				}
				break;
			}
		}
	}

	[SpecialName]
	internal Layer ᜅ()
	{
		if (true)
		{
		}
		Layer layer = this.m_ᜀ.Clone() as Layer;
		layer.name = ᜂ();
		layer.color = ᜁ();
		return layer;
	}

	private void ᜁ(object A_0, EventArgs A_1)
	{
		int a_ = 4;
		switch (0)
		{
		}
		IEnumerator<DBTableRecord> enumerator = default;
		Layer layer = default;
		bool flag3 = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = ᜂ() == "";
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (true)
					{
					}
					if (flag)
					{
						num = 3;
						continue;
					}
					enumerator = this.m_ᜂ.layerTable.GetEnumerator();
					num = 0;
					continue;
				case 0:
					try
					{
						num = 10;
						while (true)
						{
							switch (num)
							{
							case 3:
								num = 2;
								continue;
							default:
								num = 1;
								continue;
							case 1:
								if (!enumerator.MoveNext())
								{
									num = 6;
									continue;
								}
								layer = (Layer)enumerator.Current;
								flag3 = layer != this.m_ᜀ;
								num = 9;
								continue;
							case 5:
							{
								string text = string.Format(Selections.b("頳⨻朽噫乭୯䉱ॳ噵訪딇␠嘪", a_), ᜂ());
								MessageBox.Show(text);
								num = 0;
								continue;
							}
							case 0:
								return;
							case 9:
								if (flag3)
								{
									num = 4;
									continue;
								}
								goto case 3;
							case 4:
								flag2 = layer.name == ᜂ();
								num = 8;
								continue;
							case 8:
								num = (flag2 ? 5 : 3);
								continue;
							case 6:
								num = 7;
								continue;
							case 7:
								break;
							}
							break;
						}
					}
					finally
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							default:
								if (enumerator != null)
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								enumerator.Dispose();
								num = 1;
								continue;
							case 1:
								break;
							}
							break;
						}
					}
					DialogResult = DialogResult.OK;
					Close();
					num = 4;
					continue;
				case 3:
					MessageBox.Show(Selections.b("頳⨻朽愥鏭䨡ࠋ", a_));
					num = 2;
					continue;
				case 2:
					return;
				case 4:
					return;
				}
				break;
			}
		}
	}

	private void ᜀ(object A_0, EventArgs A_1)
	{
		DialogResult = DialogResult.Cancel;
		Close();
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
					num = (disposing ? 6 : 0);
					continue;
				case 6:
					num = 1;
					continue;
				case 1:
					num2 = ((ᜆ != null) ? 1 : 0);
					goto IL_0065;
				case 3:
					ᜆ.Dispose();
					num = 5;
					continue;
				case 2:
					if (flag)
					{
						num = 3;
						continue;
					}
					goto case 5;
				case 0:
					num2 = 0;
					goto IL_0065;
				case 5:
					{
						base.Dispose(disposing);
						return;
					}
					IL_0065:
					flag = (byte)num2 != 0;
					if (true)
					{
					}
					num = 2;
					continue;
				}
				break;
			}
		}
	}

	private void ᜀ()
	{
		int a_ = 11;
		if (true)
		{
		}
		ᜇ = new TextBox();
		ᜈ = new Label();
		ᜉ = new Label();
		ᜊ = new ComboBox();
		ᜋ = new Button();
		ᜌ = new Button();
		SuspendLayout();
		ᜇ.Location = new Point(109, 20);
		ᜇ.Margin = new Padding(3, 4, 3, 4);
		ᜇ.Name = Selections.b("ᥬ੮॰ݲ\u1774ᡶŸ㕺ᱼቾ\ue480", a_);
		ᜇ.Size = new Size(208, 28);
		ᜇ.TabIndex = 0;
		ᜈ.AutoSize = true;
		ᜈ.Location = new Point(18, 26);
		ᜈ.Name = Selections.b("Ŭ\u0e6e፰ᙲᥴ䙶", a_);
		ᜈ.Size = new Size(85, 19);
		ᜈ.TabIndex = 1;
		ᜈ.Text = Selections.b("錺ⴲ簤茋", a_);
		ᜈ.TextAlign = ContentAlignment.MiddleRight;
		ᜉ.AutoSize = true;
		ᜉ.Location = new Point(18, 73);
		ᜉ.Name = Selections.b("Ŭ\u0e6e፰ᙲᥴ䕶", a_);
		ᜉ.Size = new Size(47, 19);
		ᜉ.TabIndex = 3;
		ᜉ.Text = Selections.b("\uf1f4\u1dec", a_);
		ᜉ.TextAlign = ContentAlignment.MiddleRight;
		ᜊ.FormattingEnabled = true;
		ᜊ.Location = new Point(109, 68);
		ᜊ.Margin = new Padding(3, 4, 3, 4);
		ᜊ.Name = Selections.b("\u0e6cnᱰᅲ\u1a74㑶ᙸ\u177aቼൾ", a_);
		ᜊ.Size = new Size(208, 26);
		ᜊ.TabIndex = 4;
		ᜋ.Location = new Point(63, 199);
		ᜋ.Margin = new Padding(3, 4, 3, 4);
		ᜋ.Name = Selections.b("ཬ\u1b6eὰ㱲㹴", a_);
		ᜋ.Size = new Size(104, 41);
		ᜋ.TabIndex = 5;
		ᜋ.Text = Selections.b("\u0314쯥", a_);
		ᜋ.UseVisualStyleBackColor = true;
		ᜋ.Click += ᜁ;
		ᜌ.Location = new Point(189, 199);
		ᜌ.Margin = new Padding(3, 4, 3, 4);
		ᜌ.Name = Selections.b("ཬ\u1b6eὰひᑴ\u1976\u1a78Ṻᅼ", a_);
		ᜌ.Size = new Size(104, 41);
		ᜌ.TabIndex = 6;
		ᜌ.Text = Selections.b("묿\ue703", a_);
		ᜌ.UseVisualStyleBackColor = true;
		ᜌ.Click += ᜀ;
		AutoScaleDimensions = new SizeF(9f, 18f);
		AutoScaleMode = AutoScaleMode.Font;
		ClientSize = new Size(343, 248);
		Controls.Add(ᜌ);
		Controls.Add(ᜋ);
		Controls.Add(ᜊ);
		Controls.Add(ᜉ);
		Controls.Add(ᜈ);
		Controls.Add(ᜇ);
		FormBorderStyle = FormBorderStyle.FixedSingle;
		Margin = new Padding(3, 4, 3, 4);
		MaximizeBox = false;
		MinimizeBox = false;
		Name = Selections.b("Ⅼ\u0e6eࡰᙲݴ㹶൸Ṻၼ㥾\uee80\uf182\ue884", a_);
		Text = Selections.b("錺ⴲ", a_);
		ResumeLayout(performLayout: false);
		PerformLayout();
	}
}
