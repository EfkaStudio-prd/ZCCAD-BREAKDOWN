using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace INDALLB;

public class Combo : ComboBox
{
	public EventHandler ValueChanged;

	private int value;

	private IContainer components = null;

	private ComboBox comboBox1;

	[Category("Control")]
	[Description("地址")]
	[Browsable(true)]
	public ushort Address { get; set; }

	public int Value
	{
		get
		{
			return value;
		}
		set
		{
			this.value = value;
			SelectedValueChanged -= ON_Base_ValueChanged;
			base.SelectedIndex = value;
			SelectedValueChanged += ON_Base_ValueChanged;
		}
	}

	public Combo()
	{
		InitializeComponent();
		Address = 0;
		SelectedValueChanged += ON_Base_ValueChanged;
	}

	private void ON_ValueChanged(object sender, EventArgs e)
	{
		if (ValueChanged != null)
		{
			ValueChanged(this, e);
		}
	}

	private void ON_Base_ValueChanged(object sender, EventArgs e)
	{
		value = base.SelectedIndex;
		ON_ValueChanged(this, e);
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
		this.comboBox1 = new System.Windows.Forms.ComboBox();
		base.SuspendLayout();
		this.comboBox1.FormattingEnabled = true;
		this.comboBox1.Location = new System.Drawing.Point(0, 0);
		this.comboBox1.Name = "comboBox1";
		this.comboBox1.Size = new System.Drawing.Size(121, 20);
		this.comboBox1.TabIndex = 0;
		base.ResumeLayout(false);
	}
}
