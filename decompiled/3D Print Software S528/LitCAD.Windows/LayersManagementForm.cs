using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using LitCAD.ApplicationServices;
using LitCAD.DatabaseServices;

namespace LitCAD.Windows;

public class LayersManagementForm : Form
{
	private class ᜀ
	{
		public Layer ᜀ = null;

		public Layer ᜁ = null;

		public bool ᜂ = false;

		public ᜀ(Layer A_0)
		{
			ᜀ = A_0;
			ᜁ = ᜀ.Clone() as Layer;
			if (ᜀ.database == null)
			{
				ᜂ = false;
			}
			else
			{
				ᜂ = true;
			}
		}
	}

	private static LayersManagementForm m_ᜀ;

	private static int m_ᜁ;

	private DocumentForm m_ᜂ = null;

	private static Point m_ᜃ;

	private IContainer m_ᜄ = null;

	private ListView ᜅ;

	private Button ᜆ;

	private Button ᜇ;

	private Button ᜈ;

	internal static LayersManagementForm Instance
	{
		get
		{
			LayersManagementForm result = default;
			while (true)
			{
				bool flag = LayersManagementForm.m_ᜀ == null;
				if (true)
				{
				}
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (flag)
						{
							num = 2;
							continue;
						}
						goto case 1;
					case 1:
						result = LayersManagementForm.m_ᜀ;
						num = 3;
						continue;
					case 2:
						LayersManagementForm.m_ᜁ++;
						LayersManagementForm.m_ᜀ = new LayersManagementForm();
						num = 1;
						continue;
					case 3:
						return result;
					}
					break;
				}
			}
		}
	}

	private LayersManagementForm()
	{
		ᜀ();
		ᜂ();
		Owner = MainWin.Instance;
		if (!(MainWin.Instance.ActiveMdiChild is DocumentForm documentForm))
		{
			this.m_ᜂ = null;
		}
		else
		{
			this.m_ᜂ = documentForm;
		}
		MainWin.Instance.MdiChildActivate += ᜄ;
	}

	private void ᜄ(object A_0, EventArgs A_1)
	{
		bool visible = default;
		while (true)
		{
			DocumentForm documentForm = MainWin.Instance.ActiveMdiChild as DocumentForm;
			bool flag = documentForm != null;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 4;
						continue;
					}
					this.m_ᜂ = null;
					Hide();
					num = 2;
					continue;
				case 4:
					if (true)
					{
					}
					this.m_ᜂ = documentForm;
					visible = Visible;
					num = 5;
					continue;
				case 6:
					num = 0;
					continue;
				case 0:
					return;
				case 3:
					ᜁ();
					num = 6;
					continue;
				case 5:
					if (visible)
					{
						num = 3;
						continue;
					}
					goto case 6;
				case 2:
					return;
				}
				break;
			}
		}
	}

	private void ᜂ()
	{
		int a_ = 10;
		if (true)
		{
		}
		ᜅ.View = View.Details;
		ᜅ.FullRowSelect = true;
		ColumnHeader columnHeader = new ColumnHeader();
		columnHeader.Text = Selections.b("愿鸔", a_);
		columnHeader.TextAlign = HorizontalAlignment.Left;
		columnHeader.Width = 100;
		ᜅ.Columns.Add(columnHeader);
		ColumnHeader columnHeader2 = new ColumnHeader();
		columnHeader2.Text = Selections.b("\uf0f3ᳯ", a_);
		columnHeader2.TextAlign = HorizontalAlignment.Left;
		columnHeader2.Width = 100;
		ᜅ.Columns.Add(columnHeader2);
	}

	private void ᜁ()
	{
		IEnumerator<DBTableRecord> enumerator = default;
		while (true)
		{
			ᜅ.BeginUpdate();
			ᜅ.Items.Clear();
			bool flag = this.m_ᜂ != null;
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
					goto case 0;
				case 1:
					try
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								num = 3;
								continue;
							case 3:
								if (enumerator.MoveNext())
								{
									Layer a_ = (Layer)enumerator.Current;
									ᜀ(a_);
									num = 2;
								}
								else
								{
									num = 1;
								}
								continue;
							case 1:
								num = 4;
								continue;
							case 4:
								break;
							}
							break;
						}
					}
					finally
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								if (enumerator != null)
								{
									num = 1;
									continue;
								}
								break;
							case 1:
								enumerator.Dispose();
								num = 2;
								continue;
							case 2:
								break;
							}
							break;
						}
					}
					if (true)
					{
					}
					num = 0;
					continue;
				case 3:
					enumerator = this.m_ᜂ.document.database.layerTable.GetEnumerator();
					num = 1;
					continue;
				case 0:
					ᜅ.EndUpdate();
					return;
				}
				break;
			}
		}
	}

	private void ᜀ(Layer A_0)
	{
		if (true)
		{
		}
		ListViewItem listViewItem = new ListViewItem();
		listViewItem.Text = A_0.name;
		listViewItem.SubItems.Add(this.m_ᜂ.document.commonColors.ᜀ(A_0.color));
		listViewItem.Tag = new ᜀ(A_0);
		ᜅ.Items.Add(listViewItem);
	}

	private void ᜀ(ListViewItem A_0)
	{
		if (true)
		{
		}
		ᜀ ᜀ2 = A_0.Tag as ᜀ;
		A_0.Text = ᜀ2.ᜁ.name;
		A_0.SubItems[1].Text = this.m_ᜂ.document.commonColors.ᜀ(ᜀ2.ᜁ.color);
	}

	private void ᜃ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			if (true)
			{
			}
			bool flag = this.m_ᜂ != null;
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
				{
					ᝃ cmd = new ᝃ();
					this.m_ᜂ.presenter.OnCommand(cmd);
					ᜁ();
					num = 0;
					continue;
				}
				case 0:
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
		List<Layer> list = default;
		int num2 = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = ᜅ.SelectedItems.Count <= 0;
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
					list = new List<Layer>();
					num2 = 0;
					num = 0;
					continue;
				case 0:
					flag2 = num2 < ᜅ.SelectedItems.Count;
					num = 3;
					continue;
				case 3:
				{
					if (!flag2)
					{
						num = 1;
						continue;
					}
					ListViewItem listViewItem = ᜅ.SelectedItems[num2];
					ᜀ ᜀ2 = listViewItem.Tag as ᜀ;
					Layer item = ᜀ2.ᜀ;
					list.Add(item);
					num2++;
					num = 2;
					continue;
				}
				case 2:
					if (1 == 0)
					{
					}
					goto case 0;
				case 5:
					num = 4;
					continue;
				case 4:
					return;
				case 1:
				{
					ᜎ cmd = new ᜎ(list);
					this.m_ᜂ.presenter.OnCommand(cmd);
					ᜁ();
					num = 6;
					continue;
				}
				case 6:
					return;
				}
				break;
			}
		}
	}

	private void ᜁ(object A_0, EventArgs A_1)
	{
		switch (0)
		{
		}
		while (true)
		{
			if (true)
			{
			}
			bool flag = ᜅ.SelectedItems.Count != 1;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					if (flag)
					{
						num = 2;
						continue;
					}
					ListViewItem listViewItem = ᜅ.SelectedItems[0];
					ᜀ ᜀ2 = listViewItem.Tag as ᜀ;
					Layer a_ = ᜀ2.ᜀ;
					ᝉ cmd = new ᝉ(a_);
					this.m_ᜂ.presenter.OnCommand(cmd);
					ᜁ();
					num = 0;
					continue;
				}
				case 0:
					return;
				case 2:
					num = 3;
					continue;
				case 3:
					return;
				}
				break;
			}
		}
	}

	protected override void OnVisibleChanged(EventArgs e)
	{
		while (true)
		{
			base.OnVisibleChanged(e);
			bool visible = Visible;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (visible)
					{
						num = 3;
						continue;
					}
					ᜅ.Items.Clear();
					num = 0;
					continue;
				case 0:
					return;
				case 3:
					ᜁ();
					if (true)
					{
					}
					num = 2;
					continue;
				case 2:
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
			bool flag = LayersManagementForm.m_ᜁ == 1;
			int num = 1;
			while (true)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 2;
						continue;
					}
					StartPosition = FormStartPosition.Manual;
					Location = LayersManagementForm.m_ᜃ;
					num = 0;
					continue;
				case 0:
					return;
				case 2:
					StartPosition = FormStartPosition.Manual;
					Location = new Point(MainWin.Instance.Location.X + MainWin.Instance.Width / 2 - Width / 2, MainWin.Instance.Location.Y + MainWin.Instance.Height / 2 - Height / 2);
					num = 3;
					continue;
				case 3:
					return;
				}
				break;
			}
		}
	}

	protected override void OnFormClosing(FormClosingEventArgs e)
	{
		if (true)
		{
		}
		LayersManagementForm.m_ᜃ = Location;
		MainWin.Instance.MdiChildActivate -= ᜄ;
		base.OnFormClosing(e);
		LayersManagementForm.m_ᜀ = null;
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
					if (true)
					{
					}
					num = ((!disposing) ? 2 : 6);
					continue;
				case 6:
					num = 0;
					continue;
				case 0:
					num2 = ((this.m_ᜄ != null) ? 1 : 0);
					goto IL_006d;
				case 5:
					this.m_ᜄ.Dispose();
					num = 4;
					continue;
				case 1:
					if (flag)
					{
						num = 5;
						continue;
					}
					goto case 4;
				case 2:
					num2 = 0;
					goto IL_006d;
				case 4:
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
		int a_ = 7;
		if (true)
		{
		}
		ᜅ = new ListView();
		ᜆ = new Button();
		ᜇ = new Button();
		ᜈ = new Button();
		SuspendLayout();
		ᜅ.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		ᜅ.Location = new Point(0, 17);
		ᜅ.Name = Selections.b("ը੪ᑬ੮Ͱ㽲ᱴѶ൸\u2d7aᑼ\u1a7e\uf680", a_);
		ᜅ.Size = new Size(542, 234);
		ᜅ.TabIndex = 0;
		ᜅ.UseCompatibleStateImageBehavior = false;
		ᜆ.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		ᜆ.Location = new Point(372, 262);
		ᜆ.Name = Selections.b("୨Ὢ\u036c\u2e6eᕰ\u1772", a_);
		ᜆ.Size = new Size(75, 32);
		ᜆ.TabIndex = 1;
		ᜆ.Text = Selections.b("\ud90d\uf532", a_);
		ᜆ.UseVisualStyleBackColor = true;
		ᜆ.Click += ᜃ;
		ᜇ.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		ᜇ.Location = new Point(457, 262);
		ᜇ.Name = Selections.b("୨Ὢ\u036c⭮ᑰὲ\u1074Ͷᱸ", a_);
		ᜇ.Size = new Size(75, 32);
		ᜇ.TabIndex = 2;
		ᜇ.Text = Selections.b("䤺\u0ffc", a_);
		ᜇ.UseVisualStyleBackColor = true;
		ᜇ.Click += ᜂ;
		ᜈ.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		ᜈ.Location = new Point(287, 262);
		ᜈ.Name = Selections.b("୨Ὢ\u036c≮Ṱ\u1772ᱴᅶx", a_);
		ᜈ.Size = new Size(75, 32);
		ᜈ.TabIndex = 3;
		ᜈ.Text = Selections.b("蜧刏", a_);
		ᜈ.UseVisualStyleBackColor = true;
		ᜈ.Click += ᜁ;
		AutoScaleDimensions = new SizeF(8f, 15f);
		AutoScaleMode = AutoScaleMode.Font;
		ClientSize = new Size(542, 303);
		Controls.Add(ᜈ);
		Controls.Add(ᜇ);
		Controls.Add(ᜆ);
		Controls.Add(ᜅ);
		MaximizeBox = false;
		MinimizeBox = false;
		MinimumSize = new Size(280, 200);
		Name = Selections.b("╨੪ᑬ੮Ͱr㡴ᙶ\u1778\u1a7a\u1a7c\u1a7e\uec80\ue682\ueb84\uf386쾈\ue48aﾌ\ue28e", a_);
		Text = Selections.b("霾⤶ᐞ䠎퀋甆ᴢ", a_);
		Shown += ᜀ;
		ResumeLayout(performLayout: false);
	}
}
