using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace INDALLB;

public class Numerical : NumericUpDown
{
	public enum DataType
	{
		INT16,
		INT32,
		UINT16,
		UINT32,
		REAL
	}

	public new EventHandler ValueChanged;

	private decimal value;

	private Color forecolor;

	private IContainer components = null;

	private NumericUpDown numericUpDown;

	[Category("Control")]
	[Description("地址")]
	[Browsable(true)]
	public ushort Address { get; set; }

	[Category("Control")]
	[Description("数据类型")]
	[Browsable(true)]
	public DataType Type { get; set; }

	public new decimal Maximum { get; set; }

	public new decimal Minimum { get; set; }

	public new decimal Value
	{
		get
		{
			DataType type = Type;
			if (type == DataType.REAL)
			{
				return value;
			}
			return value * Convert.ToDecimal(Math.Pow(10.0, DecimalPlaces));
		}
		set
		{
			DataType type = Type;
			if (type == DataType.REAL)
			{
				this.value = value;
			}
			else
			{
				this.value = value / Convert.ToDecimal(Math.Pow(10.0, DecimalPlaces));
			}
			base.ValueChanged -= ON_Base_ValueChanged;
			base.Value = this.value;
			base.ValueChanged += ON_Base_ValueChanged;
			ForeColor = forecolor;
			if (Maximum < value || Minimum > value)
			{
				forecolor = ForeColor;
				ForeColor = Color.Red;
			}
		}
	}

	public Numerical()
	{
		InitializeComponent();
		Address = 0;
		AutoScaleMode = AutoScaleMode.Dpi;
		base.ValueChanged += ON_Base_ValueChanged;
		base.Maximum = decimal.MaxValue;
		base.Minimum = decimal.MinValue;
		forecolor = ForeColor;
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
		value = base.Value;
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
		this.numericUpDown = new System.Windows.Forms.NumericUpDown();
		((System.ComponentModel.ISupportInitialize)this.numericUpDown).BeginInit();
		((System.ComponentModel.ISupportInitialize)this).BeginInit();
		base.SuspendLayout();
		this.numericUpDown.Location = new System.Drawing.Point(0, 0);
		this.numericUpDown.Name = "numericUpDown";
		this.numericUpDown.Size = new System.Drawing.Size(63, 17);
		this.numericUpDown.TabIndex = 0;
		base.Controls.Add(this.numericUpDown);
		base.Size = new System.Drawing.Size(63, 21);
		((System.ComponentModel.ISupportInitialize)this.numericUpDown).EndInit();
		((System.ComponentModel.ISupportInitialize)this).EndInit();
		base.ResumeLayout(false);
	}
}
