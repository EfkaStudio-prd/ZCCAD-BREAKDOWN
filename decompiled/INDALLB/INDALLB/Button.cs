using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace INDALLB;

public class Button : UserControl
{
	public enum style
	{
		circle,
		rectangle,
		rounded
	}

	public enum Option
	{
		Invert,
		Set,
		Reset,
		Flow,
		Rising,
		Falling
	}

	private bool value;

	private ushort address;

	[TypeConverter(typeof(SystemColors))]
	[DefaultValue(typeof(Color), "")]
	private Color oncolor;

	private Color offcolor;

	private Color borderColor;

	private string onlabel;

	private string offlabel;

	private style typestyle;

	private int rounded;

	private Option mode;

	private bool keyupaction;

	private IContainer components = null;

	private Label Btlabel;

	[Category("Button")]
	[Description("按钮参数")]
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

	[Category("Button")]
	[Description("地址")]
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

	[Category("Button")]
	[Description("操作模式")]
	[Browsable(true)]
	public Option Mode
	{
		get
		{
			return mode;
		}
		set
		{
			mode = value;
		}
	}

	[Category("Button")]
	[Description("释放时触发")]
	[Browsable(true)]
	public bool Keyupaction
	{
		get
		{
			return keyupaction;
		}
		set
		{
			keyupaction = value;
		}
	}

	[Category("Color")]
	[Description("ON状态颜色")]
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
	[Description("OFF状态颜色")]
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
	[Description("边框颜色")]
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
	[Description("ON状态标签")]
	[Browsable(true)]
	public string[] ONlabel
	{
		get
		{
			return onlabel.Split('\n');
		}
		set
		{
			SetLabel(value, ref onlabel);
		}
	}

	[Category("Label")]
	[Description("OFF状态标签")]
	[Browsable(true)]
	public string[] OFFlabel
	{
		get
		{
			return offlabel.Split('\n');
		}
		set
		{
			SetLabel(value, ref offlabel);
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

	public event EventHandler ValueChanged;

	public Button()
	{
		InitializeComponent();
		Init();
		SetStyle(ControlStyles.OptimizedDoubleBuffer, value: true);
		SetStyle(ControlStyles.AllPaintingInWmPaint, value: true);
		SetStyle(ControlStyles.UserPaint, value: true);
		AutoScaleMode = AutoScaleMode.Dpi;
		Btlabelreplace();
	}

	private void Init()
	{
		value = false;
		mode = Option.Invert;
		oncolor = default;
		oncolor = Color.LightGreen;
		offcolor = default;
		offcolor = Color.ForestGreen;
		borderColor = default;
		borderColor = Color.DimGray;
		Btlabel.Text = "关";
		onlabel = "开";
		offlabel = "关";
		typestyle = style.rounded;
		rounded = 1;
	}

	public void SetBottonlLabel(string text, bool status)
	{
		if (status)
		{
			onlabel = text;
		}
		else
		{
			offlabel = text;
		}
		Btlabel.Text = text;
	}

	private void Btlabelreplace()
	{
		Btlabel.Font = Font;
		Btlabel.Location = new Point((Width - Btlabel.Width) / 2, (Size.Height - Btlabel.Height) / 2);
	}

	private void SetColor(Color color)
	{
		Invalidate(invalidateChildren: true);
	}

	private void SetLabel(string[] text, ref string label)
	{
		if (text == null)
		{
			return;
		}
		label = "";
		foreach (string text2 in text)
		{
			if (label != "")
			{
				label = label + "\n" + text2;
			}
			else
			{
				label = text2;
			}
		}
		if (Value)
		{
			Btlabel.Text = onlabel;
		}
		else
		{
			Btlabel.Text = offlabel;
		}
		Btlabelreplace();
	}

	private void SetValue(bool value)
	{
		this.value = value;
		if (value)
		{
			Btlabel.Text = onlabel;
			Btlabel.BackColor = oncolor;
		}
		else
		{
			Btlabel.Text = offlabel;
			Btlabel.BackColor = offcolor;
		}
		Invalidate(invalidateChildren: true);
	}

	private void On_Click(object sender, EventArgs e)
	{
		switch (mode)
		{
		case Option.Invert:
			SetValue(!value);
			break;
		case Option.Set:
			SetValue(value: true);
			break;
		case Option.Reset:
			SetValue(value: false);
			break;
		}
	}

	private void On_FontChanged(object sender, EventArgs e)
	{
		Btlabelreplace();
	}

	private void On_Resize(object sender, EventArgs e)
	{
		Btlabelreplace();
	}

	private void RectangleButton_FontChanged(object sender, EventArgs e)
	{
		Btlabel.Font = Font;
		Btlabelreplace();
	}

	private void RectangleButton_ForeColorChanged(object sender, EventArgs e)
	{
		Btlabel.ForeColor = ForeColor;
	}

	private void On_Paint(object sender, PaintEventArgs e)
	{
		Btlabel.BackColor = (value ? oncolor : offcolor);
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

	private void on_Load(object sender, EventArgs e)
	{
		Invalidate(invalidateChildren: true);
	}

	private void Button_MouseDown(object sender, MouseEventArgs e)
	{
		Option option = mode;
		if (option == Option.Flow)
		{
			SetValue(value: true);
			ON_ValueChanged(this, new EventArgs());
		}
		if (!keyupaction)
		{
			switch (mode)
			{
			case Option.Invert:
				SetValue(!value);
				ON_ValueChanged(this, new EventArgs());
				break;
			case Option.Set:
				SetValue(value: true);
				ON_ValueChanged(this, new EventArgs());
				break;
			case Option.Reset:
				SetValue(value: false);
				ON_ValueChanged(this, new EventArgs());
				break;
			}
		}
	}

	private void Button_MouseUp(object sender, MouseEventArgs e)
	{
		Option option = mode;
		if (option == Option.Flow)
		{
			SetValue(value: false);
			ON_ValueChanged(this, new EventArgs());
		}
		if (keyupaction)
		{
			switch (mode)
			{
			case Option.Invert:
				SetValue(!value);
				ON_ValueChanged(this, new EventArgs());
				break;
			case Option.Set:
				SetValue(value: true);
				ON_ValueChanged(this, new EventArgs());
				break;
			case Option.Reset:
				SetValue(value: false);
				ON_ValueChanged(this, new EventArgs());
				break;
			}
		}
	}

	private void ON_ValueChanged(object sender, EventArgs e)
	{
		if (ValueChanged != null)
		{
			ValueChanged(this, e);
		}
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
		this.Btlabel = new System.Windows.Forms.Label();
		base.SuspendLayout();
		this.Btlabel.AutoSize = true;
		this.Btlabel.BackColor = System.Drawing.SystemColors.Control;
		this.Btlabel.Enabled = false;
		this.Btlabel.Location = new System.Drawing.Point(20, 13);
		this.Btlabel.Name = "Btlabel";
		this.Btlabel.Size = new System.Drawing.Size(41, 12);
		this.Btlabel.TabIndex = 0;
		this.Btlabel.Text = "label1";
		this.Btlabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.Btlabel.FontChanged += new System.EventHandler(this.On_FontChanged);
		this.Btlabel.ForeColorChanged += new System.EventHandler(this.RectangleButton_ForeColorChanged);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.Transparent;
		base.Controls.Add(this.Btlabel);
		base.Name = "Button";
		base.Size = new System.Drawing.Size(85, 40);
		base.Load += new System.EventHandler(this.on_Load);
		base.FontChanged += new System.EventHandler(this.RectangleButton_FontChanged);
		base.ForeColorChanged += new System.EventHandler(this.RectangleButton_ForeColorChanged);
		base.Paint += new System.Windows.Forms.PaintEventHandler(this.On_Paint);
		base.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Button_MouseDown);
		base.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Button_MouseUp);
		base.Resize += new System.EventHandler(this.On_Resize);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
