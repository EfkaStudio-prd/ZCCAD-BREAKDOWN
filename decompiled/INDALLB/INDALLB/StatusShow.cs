using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace INDALLB;

public class StatusShow : UserControl
{
	public class status : Component
	{
		private static uint num;

		private string label;

		public string Vlaue
		{
			get
			{
				return label;
			}
			set
			{
				label = value;
			}
		}

		public status()
		{
			label = "状态" + num;
			num++;
		}
	}

	private List<string> items = new List<string>();

	private ContentAlignment textalign = ContentAlignment.MiddleLeft;

	private int value = 0;

	private IContainer components = null;

	private Label label1;

	public ushort Address { get; set; }

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[Editor("System.Windows.Forms.Design.StringCollectionEditor, System.Design", "System.Drawing.Design.UITypeEditor, System.Drawing")]
	public List<string> Items => items;

	public ContentAlignment TextAlign
	{
		get
		{
			return textalign;
		}
		set
		{
			textalign = value;
			realign();
			labelshow();
		}
	}

	public int Value
	{
		get
		{
			return value;
		}
		set
		{
			this.value = value;
			labelshow();
		}
	}

	public StatusShow()
	{
		InitializeComponent();
	}

	private void labelshow()
	{
		if (items.Count > 0)
		{
			label1.Text = items[Value];
		}
	}

	private void realign()
	{
		label1.TextAlign = textalign;
		label1.Size = new Size(Size.Width - Margin.Left - Margin.Right, Size.Height - Margin.Top - Margin.Bottom);
		label1.Location = new Point(Margin.Left, Margin.Top);
	}

	private void StatusShow_SizeChanged(object sender, EventArgs e)
	{
		realign();
	}

	private void StatusShow_FontChanged(object sender, EventArgs e)
	{
		label1.Font = Font;
		realign();
	}

	private void StatusShow_Paint(object sender, PaintEventArgs e)
	{
		labelshow();
		realign();
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.label1 = new System.Windows.Forms.Label();
		base.SuspendLayout();
		this.label1.Location = new System.Drawing.Point(0, 0);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(49, 14);
		this.label1.TabIndex = 0;
		this.label1.Text = "label1";
		this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 14f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.Transparent;
		base.Controls.Add(this.label1);
		this.Font = new System.Drawing.Font("宋体", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		base.Name = "StatusShow";
		base.Size = new System.Drawing.Size(54, 15);
		base.FontChanged += new System.EventHandler(this.StatusShow_FontChanged);
		base.SizeChanged += new System.EventHandler(this.StatusShow_SizeChanged);
		base.Paint += new System.Windows.Forms.PaintEventHandler(this.StatusShow_Paint);
		base.ResumeLayout(false);
	}
}
