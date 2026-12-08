using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace INDALLB;

public class Lamp : UserControl, ILamp
{
	public enum style
	{
		circle,
		rectangle,
		rounded
	}

	[TypeConverter(typeof(SystemColors))]
	[DefaultValue(typeof(Color), "")]
	private bool value;

	private ushort address;

	private Color oncolor;

	private Color offcolor;

	private Color borderColor;

	private string onlabel;

	private string offlabel;

	private style typestyle;

	private int rounded;

	private IContainer components = null;

	private Label Lmplabel;

	[Category("Lamp")]
	[Description("指示灯参数")]
	[Browsable(true)]
	public bool Value
	{
		get
		{
			return value;
		}
		set
		{
			SetValue(value);
		}
	}

	[Category("Lamp")]
	[Description("指示灯参数")]
	[Browsable(true)]
	public ushort Address
	{
		get
		{
			return address;
		}
		set
		{
			address = value;
		}
	}

	[Category("Color")]
	[Description("ON颜色")]
	[Browsable(true)]
	public Color ONcolor
	{
		get
		{
			return oncolor;
		}
		set
		{
			oncolor = value;
			Invalidate(invalidateChildren: true);
		}
	}

	[Category("Color")]
	[Description("OFF颜色")]
	[Browsable(true)]
	public Color OFFcolor
	{
		get
		{
			return offcolor;
		}
		set
		{
			offcolor = value;
			Invalidate(invalidateChildren: true);
		}
	}

	[Category("Color")]
	[Description("外框颜色")]
	[Browsable(true)]
	public Color BorderColor
	{
		get
		{
			return borderColor;
		}
		set
		{
			borderColor = value;
			Invalidate(invalidateChildren: true);
		}
	}

	[Category("Label")]
	[Description("ON标签")]
	[Browsable(true)]
	public string ONlabel
	{
		get
		{
			return onlabel;
		}
		set
		{
			onlabel = value;
			Lmplabel.Text = onlabel;
			Btlabelreplace();
		}
	}

	[Category("Label")]
	[Description("OFF标签")]
	[Browsable(true)]
	public string OFFlabel
	{
		get
		{
			return offlabel;
		}
		set
		{
			offlabel = value;
			Lmplabel.Text = offlabel;
			Btlabelreplace();
		}
	}

	[Category("Border")]
	[Description("样式：circle/圆形，rectangle/矩形，rounded/圆角矩形")]
	[Browsable(true)]
	public new style BorderStyle
	{
		get
		{
			return typestyle;
		}
		set
		{
			typestyle = value;
			Invalidate(invalidateChildren: true);
		}
	}

	[Category("Border")]
	[Description("圆角半径")]
	[Browsable(true)]
	public int Rounded
	{
		get
		{
			return rounded;
		}
		set
		{
			rounded = value;
			Invalidate(invalidateChildren: true);
		}
	}

	public Lamp()
	{
		InitializeComponent();
		Init();
		SetStyle(ControlStyles.OptimizedDoubleBuffer, value: true);
		SetStyle(ControlStyles.AllPaintingInWmPaint, value: true);
		SetStyle(ControlStyles.UserPaint, value: true);
	}

	private void Init()
	{
		value = false;
		oncolor = default;
		oncolor = Color.LightGreen;
		offcolor = default;
		offcolor = Color.ForestGreen;
		borderColor = default;
		borderColor = Color.DimGray;
		Lmplabel.Text = "关";
		onlabel = "开";
		offlabel = "关";
		typestyle = style.circle;
		rounded = 1;
	}

	public void SetValue(bool value)
	{
		this.value = value;
		if (value)
		{
			Lmplabel.Text = onlabel;
			Lmplabel.BackColor = oncolor;
			Btlabelreplace();
			Invalidate(invalidateChildren: true);
		}
		else
		{
			Lmplabel.Text = offlabel;
			Lmplabel.BackColor = offcolor;
			Btlabelreplace();
			Invalidate(invalidateChildren: true);
		}
	}

	public void Btlabelreplace()
	{
		Lmplabel.Location = new Point((Width - Lmplabel.Width) / 2, (Size.Height - Lmplabel.Height) / 2);
	}

	private void On_FontChanged(object sender, EventArgs e)
	{
		Btlabelreplace();
	}

	private void Btlabel_TextChanged(object sender, EventArgs e)
	{
		Btlabelreplace();
	}

	private void On_Resize(object sender, EventArgs e)
	{
		Btlabelreplace();
	}

	private void On_paint(object sender, PaintEventArgs e)
	{
		Lmplabel.BackColor = (value ? oncolor : offcolor);
		Draw(e);
	}

	private Bitmap Draw(PaintEventArgs e)
	{
		Bitmap result = new Bitmap(Width, Height);
		Graphics graphics = e.Graphics;
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		Pen pen = new Pen(borderColor, 4f);
		Brush brush = new SolidBrush(value ? oncolor : offcolor);
		switch (typestyle)
		{
		case style.circle:
		{
			float num = (value ? 2f : (pen.Width - 1f));
			float num2 = (value ? 2f : (pen.Width - 1f));
			float num3 = (value ? ((float)(Size.Width - 2) - pen.Width) : ((float)Size.Width - pen.Width - 2f - 2f));
			float num4 = (value ? ((float)(Size.Height - 2) - pen.Width) : ((float)Size.Height - pen.Width - 2f - 2f));
			graphics.DrawEllipse(pen, 2f, 2f, (float)(Size.Width - 2) - pen.Width, (float)(Size.Height - 2) - pen.Width);
			graphics.FillEllipse(brush, num, num2, num3, num4);
			break;
		}
		case style.rectangle:
		{
			float num = (value ? 1f : pen.Width);
			float num2 = (value ? 1f : pen.Width);
			float num3 = (value ? ((float)(Size.Width - 3) - pen.Width) : ((float)(Size.Width - 7)));
			float num4 = (value ? ((float)(Size.Height - 3) - pen.Width) : ((float)(Size.Height - 7)));
			graphics.DrawRectangle(pen, 2f, 2f, (float)(Size.Width - 2) - pen.Width, (float)(Size.Height - 2) - pen.Width);
			graphics.FillRectangle(brush, num, num2, num3, num4);
			break;
		}
		case style.rounded:
		{
			float num = (value ? 2f : pen.Width);
			float num2 = (value ? 2f : pen.Width);
			float num3 = (value ? ((float)(Size.Width - 4) - pen.Width) : ((float)(Size.Width - 8)));
			float num4 = (value ? ((float)(Size.Height - 4) - pen.Width) : ((float)(Size.Height - 8)));
			graphics.DrawPath(pen, Round_patch(rounded, 2f, 2f, (float)(Size.Width - 2) - pen.Width, (float)(Size.Height - 2) - pen.Width));
			graphics.FillPath(brush, Round_patch(rounded, num, num2, num3, num4));
			break;
		}
		}
		return result;
	}

	private GraphicsPath Round_patch(float radius, float x, float y, float width, float height)
	{
		GraphicsPath graphicsPath = new GraphicsPath();
		graphicsPath.AddArc(new RectangleF(x, y, radius * 2f, radius * 2f), 180f, 90f);
		graphicsPath.AddLine(x + radius, y, x + width - radius, y);
		graphicsPath.AddArc(new RectangleF(x + width - radius * 2f, y, radius * 2f, radius * 2f), 270f, 90f);
		graphicsPath.AddLine(x + width, y + radius, x + width, y + height - radius);
		graphicsPath.AddArc(new RectangleF(x + width - radius * 2f, y + height - radius * 2f, radius * 2f, radius * 2f), 0f, 90f);
		graphicsPath.AddLine(x + width - radius, y + height, x + radius, y + height);
		graphicsPath.AddArc(new RectangleF(x, y + height - radius * 2f, radius * 2f, radius * 2f), 90f, 90f);
		graphicsPath.AddLine(x, y + height - radius, x, y + radius);
		return graphicsPath;
	}

	private void CircleLamp_ForeColorChanged(object sender, EventArgs e)
	{
		Lmplabel.ForeColor = ForeColor;
	}

	private void CircleLamp_FontChanged(object sender, EventArgs e)
	{
		Lmplabel.Font = Font;
		Btlabelreplace();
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
		this.Lmplabel = new System.Windows.Forms.Label();
		base.SuspendLayout();
		this.Lmplabel.AutoSize = true;
		this.Lmplabel.BackColor = System.Drawing.SystemColors.Control;
		this.Lmplabel.Enabled = false;
		this.Lmplabel.Location = new System.Drawing.Point(7, 5);
		this.Lmplabel.Name = "Lmplabel";
		this.Lmplabel.Size = new System.Drawing.Size(17, 12);
		this.Lmplabel.TabIndex = 0;
		this.Lmplabel.Text = "关";
		this.Lmplabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.Lmplabel.FontChanged += new System.EventHandler(this.On_FontChanged);
		this.Lmplabel.TextChanged += new System.EventHandler(this.Btlabel_TextChanged);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.Transparent;
		base.Controls.Add(this.Lmplabel);
		base.Name = "Lamp";
		base.Size = new System.Drawing.Size(33, 29);
		base.FontChanged += new System.EventHandler(this.CircleLamp_FontChanged);
		base.ForeColorChanged += new System.EventHandler(this.CircleLamp_ForeColorChanged);
		base.Paint += new System.Windows.Forms.PaintEventHandler(this.On_paint);
		base.Resize += new System.EventHandler(this.On_Resize);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
