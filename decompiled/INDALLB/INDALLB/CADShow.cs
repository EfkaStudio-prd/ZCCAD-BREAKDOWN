using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using LitCAD.DatabaseServices;
using LitMath;

namespace INDALLB;

public class CADShow : UserControl
{
	private Vector3 posscursor;

	private Vector3 wordzero;

	private bool autozero;

	private Label lb = new Label();

	private float zoom = 1f;

	private PointF movelocal = default;

	private bool mouse_down = false;

	private IContainer components = null;

	[Browsable(false)]
	public List<CadEntity> Entitys { get; set; }

	[Browsable(false)]
	public List<CadBlock> Blocks { get; set; }

	public float Zoom
	{
		get
		{
			return zoom;
		}
		set
		{
			if (value >= 0f)
			{
				zoom = value;
				Invalidate(invalidateChildren: true);
			}
		}
	}

	public Vector3 Wordzero
	{
		get
		{
			return wordzero;
		}
		set
		{
			if (!autozero)
			{
				wordzero = value;
			}
			Invalidate(invalidateChildren: true);
		}
	}

	public bool AutoZero
	{
		get
		{
			return autozero;
		}
		set
		{
			autozero = value;
			Invalidate(invalidateChildren: true);
		}
	}

	public Vector3 PossCursor
	{
		get
		{
			return posscursor;
		}
		set
		{
			posscursor = value;
			Invalidate(invalidateChildren: true);
		}
	}

	public CADShow()
	{
		InitializeComponent();
		Entitys = new List<CadEntity>();
		Blocks = new List<CadBlock>();
		wordzero = new Vector3(Width / 2, Height / 2);
		autozero = false;
		posscursor = default;
		zoom = 1f;
		SetStyle(ControlStyles.OptimizedDoubleBuffer, value: true);
		SetStyle(ControlStyles.AllPaintingInWmPaint, value: true);
		SetStyle(ControlStyles.UserPaint, value: true);
		lb.ForeColor = Color.White;
		lb.Dock = DockStyle.Bottom;
		lb.Font = new Font("Airtal", 12f);
		lb.TextAlign = ContentAlignment.MiddleRight;
		MouseWheel += OnWheel;
	}

	private void test(Graphics g)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		Bezier val = new Bezier();
		Vector2 v = new Vector2(0.0, 0.0);
		CadEntity cadEntity = new CadEntity();
		float num = 60f;
		for (int i = 0; i < 3; i++)
		{
			for (float num2 = 0f; num2 < 360f; num2 += 360f / num)
			{
				Vector2 vector = Vector2.Rotate(v, num2);
				val.AddVertexAt(val.NumberOfVertices, vector.ToVector3());
				v.x += 50f / (num - 1f);
			}
		}
		Vector2 vector2 = Vector2.Rotate(v, 360.0);
		val.AddVertexAt(val.NumberOfVertices, vector2.ToVector3());
		((Entity)(object)val).Translate(new Vector2(172.0, -138.0));
		cadEntity.Entity = (Entity)(object)val;
		cadEntity.Color = Color.Red;
		cadEntity.Draw(g, Wordzero, Zoom);
	}

	public void testcad()
	{
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected Obj, but got Unknown
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Expected Obj, but got Unknown
		Line entity = new Line(new Vector3(0.0, 0.0, 0.0), new Vector3(40.0, 40.0));
		CadEntity item = new CadEntity(entity)
		{
			DashStyle = DashStyle.Dash,
			Color = Color.Red
		};
		Entitys.Add(item);
		Arc arc = new Arc();
		arc.ThreePointArc(new Vector3(40.0, 40.0), new Vector3(80.0), new Vector3(40.0, -40.0));
		item = new CadEntity(arc);
		item.Color = Color.Red;
		Entitys.Add(item);
		Bezier val = new Bezier();
		val.AddVertexAt(0, new Vector3(120.0, 40.0));
		val.AddVertexAt(0, new Vector3(160.0, 80.0));
		val.AddVertexAt(0, new Vector3(160.0, 40.0));
		val.AddVertexAt(0, new Vector3(200.0, 40.0));
		item = new CadEntity((Entity)(object)val);
		item.Color = Color.Yellow;
		Entitys.Add(item);
		val = new Bezier();
		val.AddVertexAt(0, new Vector3(200.0, 40.0));
		val.AddVertexAt(0, new Vector3(240.0, 80.0));
		val.AddVertexAt(0, new Vector3(280.0, 40.0));
		val.AddVertexAt(0, new Vector3(280.0, 40.0));
		item = new CadEntity((Entity)(object)val);
		item.Color = Color.Blue;
		Entitys.Add(item);
	}

	public void AdaptiveZoom()
	{
		if (Entitys.Count <= 0)
		{
			return;
		}
		SizeF sizeF = new SizeF(0f, 0f);
		foreach (CadEntity entity2 in Entitys)
		{
			if (entity2.Entity == null)
			{
				break;
			}
			Entity entity = entity2.Entity;
			float num = (float)((Math.Abs(entity.bounding.left) > Math.Abs(entity.bounding.right)) ? Math.Abs(entity.bounding.left) : Math.Abs(entity.bounding.right));
			float num2 = (float)((Math.Abs(entity.bounding.top) > Math.Abs(entity.bounding.bottom)) ? Math.Abs(entity.bounding.top) : Math.Abs(entity.bounding.bottom));
			SizeF sizeF2 = new SizeF(num, num2);
			if (sizeF2.Width > sizeF2.Height)
			{
				sizeF = ((sizeF2.Width > sizeF.Width) ? sizeF2 : sizeF);
			}
			else
			{
				sizeF = ((sizeF2.Height > sizeF.Height) ? sizeF2 : sizeF);
			}
		}
		zoom = ((sizeF.Width > sizeF.Height) ? (((float)Wordzero.x - 5f) / sizeF.Width) : (((float)Wordzero.y - 5f) / sizeF.Height));
	}

	private void SetZoro()
	{
	}

	private void DrawPosscCursor(Graphics g)
	{
		CadBlock cadBlock = new CadBlock();
		CadEntity item = new CadEntity(new Line(new Vector3(-4.0, -4.0), new Vector3(4.0, -4.0)))
		{
			Color = Color.Red
		};
		cadBlock.Entitys.Add(item);
		item = new CadEntity(new Line(new Vector3(4.0, -4.0), new Vector3(4.0, 4.0)))
		{
			Color = Color.Red
		};
		cadBlock.Entitys.Add(item);
		item = new CadEntity(new Line(new Vector3(4.0, 4.0), new Vector3(-4.0, 4.0)))
		{
			Color = Color.Red
		};
		cadBlock.Entitys.Add(item);
		item = new CadEntity(new Line(new Vector3(-4.0, 4.0), new Vector3(-4.0, -4.0)))
		{
			Color = Color.Red
		};
		cadBlock.Entitys.Add(item);
		item = new CadEntity(new Line(new Vector3(0.0, 10.0), new Vector3(0.0, -10.0)))
		{
			Color = Color.Red
		};
		cadBlock.Entitys.Add(item);
		item = new CadEntity(new Line(new Vector3(-10.0), new Vector3(10.0)))
		{
			Color = Color.Red
		};
		cadBlock.Entitys.Add(item);
		cadBlock.InsetPossition = (posscursor *= (double)zoom);
		cadBlock.Draw(g, Wordzero, 1f);
	}

	private void draw(Graphics g)
	{
		if (Entitys != null && Entitys.Count > 0)
		{
			foreach (CadEntity entity in Entitys)
			{
				entity.Draw(g, Wordzero, Zoom);
			}
		}
		if (Blocks == null || Blocks.Count <= 0)
		{
			return;
		}
		foreach (CadBlock block in Blocks)
		{
			block.Draw(g, Wordzero, Zoom);
		}
	}

	private void drawDescartes(Graphics g)
	{
		Pen pen = new Pen(Color.DarkGray, 1f);
		SolidBrush solidBrush = new SolidBrush(Color.Blue);
		g.DrawLine(pen, (float)Wordzero.x, (float)Wordzero.y - 40f, (float)Wordzero.x, (float)Wordzero.y);
		g.DrawLine(pen, (float)Wordzero.x, (float)Wordzero.y, (float)Wordzero.x + 40f, (float)Wordzero.y);
		g.DrawLine(pen, (float)Wordzero.x - 5f, (float)Wordzero.y - 5f, (float)Wordzero.x + 5f, (float)Wordzero.y - 5f);
		g.DrawLine(pen, (float)Wordzero.x + 5f, (float)Wordzero.y - 5f, (float)Wordzero.x + 5f, (float)Wordzero.y + 5f);
		g.DrawLine(pen, (float)Wordzero.x + 5f, (float)Wordzero.y + 5f, (float)Wordzero.x - 5f, (float)Wordzero.y + 5f);
		g.DrawLine(pen, (float)Wordzero.x - 5f, (float)Wordzero.y + 5f, (float)Wordzero.x - 5f, (float)Wordzero.y - 5f);
	}

	private void DrawRuler(Graphics g)
	{
		X_Ruler(g);
		X_Ruler(g);
	}

	private void DrawRulerBrush(Graphics g)
	{
		SolidBrush brush = new SolidBrush(Color.Gray);
		GraphicsPath graphicsPath = new GraphicsPath();
		PointF pointF = new PointF(0f, 0f);
		PointF pointF2 = new PointF(Size.Width, 0f);
		PointF pointF3 = new PointF(Size.Width, 20f);
		PointF pointF4 = new PointF(20f, 20f);
		PointF pointF5 = new PointF(20f, Size.Height);
		PointF pointF6 = new PointF(0f, Size.Height);
		graphicsPath.AddLines(new PointF[7] { pointF, pointF2, pointF3, pointF4, pointF5, pointF6, pointF });
		g.FillPath(brush, graphicsPath);
	}

	private void X_Ruler(Graphics g)
	{
		Pen pen = new Pen(Color.Black, 1f);
	}

	private void Y_Ruler(Graphics g)
	{
		Pen pen = new Pen(Color.Black, 1f);
	}

	private GraphicsPath arrows(PointF vertex, Size size, float direction)
	{
		return arrows(vertex.X, vertex.Y, size.Width, size.Height, direction);
	}

	private GraphicsPath arrows(float x, float y, float width, float height, float direction)
	{
		GraphicsPath graphicsPath = new GraphicsPath();
		PointF pointF = new PointF(x, y);
		PointF a = new PointF(width, 0f - height / 2f);
		PointF a2 = new PointF(width, height / 2f);
		a = rotate(a, direction);
		a2 = rotate(a2, direction);
		a.X += pointF.X;
		a.Y += pointF.Y;
		a2.X += pointF.X;
		a2.Y += pointF.Y;
		graphicsPath.AddLine(pointF, a);
		graphicsPath.AddLine(a, a2);
		graphicsPath.AddLine(a2, pointF);
		return graphicsPath;
	}

	private PointF rotate(PointF a, float direction)
	{
		float num = a.X;
		float num2 = a.Y;
		double num3 = Math.PI / 180.0 * (double)direction;
		a.X = Convert.ToSingle((double)num * Math.Cos(num3) - (double)num2 * Math.Sin(num3));
		a.Y = Convert.ToSingle((double)num * Math.Sin(num3) + (double)num2 * Math.Cos(num3));
		return a;
	}

	private void On_Paint(object sender, PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		drawDescartes(graphics);
		DrawRuler(graphics);
		DrawPosscCursor(graphics);
		draw(graphics);
	}

	private void On_SizeChanged(object sender, EventArgs e)
	{
		Invalidate(invalidateChildren: true);
	}

	private void CADShow_Load(object sender, EventArgs e)
	{
	}

	private void CADShow_MouseMove(object sender, MouseEventArgs e)
	{
		Vector3 vector = new Vector3((double)e.X - Wordzero.x, Wordzero.y - (double)e.Y);
		vector /= (double)zoom;
		lb.Text = vector.x.ToString("0.000") + "," + vector.y.ToString("0.000");
		if (mouse_down)
		{
			wordzero += new Vector3((float)e.X - movelocal.X, (float)e.Y - movelocal.Y);
			movelocal = e.Location;
			Invalidate(invalidateChildren: true);
		}
	}

	private void CADShow_MouseEnter(object sender, EventArgs e)
	{
		Controls.Add(lb);
	}

	private void CADShow_MouseLeave(object sender, EventArgs e)
	{
		Controls.Remove(lb);
	}

	private void OnWheel(object sender, MouseEventArgs e)
	{
		if (e.Delta > 0)
		{
			zoom *= 1.1f;
		}
		else if (e.Delta < 0)
		{
			zoom /= 1.1f;
		}
		Invalidate(invalidateChildren: true);
	}

	private void CADShow_Scroll(object sender, ScrollEventArgs e)
	{
	}

	private void CADShow_MouseDown(object sender, MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Middle)
		{
			Cursor = Cursors.SizeAll;
			movelocal = e.Location;
			mouse_down = true;
		}
	}

	private void CADShow_MouseUp(object sender, MouseEventArgs e)
	{
		mouse_down = false;
		Cursor = Cursors.Cross;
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
		base.SuspendLayout();
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.ControlLight;
		this.Cursor = System.Windows.Forms.Cursors.Cross;
		base.Name = "CADShow";
		base.Size = new System.Drawing.Size(403, 329);
		base.Load += new System.EventHandler(this.CADShow_Load);
		base.SizeChanged += new System.EventHandler(this.On_SizeChanged);
		base.Paint += new System.Windows.Forms.PaintEventHandler(this.On_Paint);
		base.MouseDown += new System.Windows.Forms.MouseEventHandler(this.CADShow_MouseDown);
		base.MouseEnter += new System.EventHandler(this.CADShow_MouseEnter);
		base.MouseLeave += new System.EventHandler(this.CADShow_MouseLeave);
		base.MouseMove += new System.Windows.Forms.MouseEventHandler(this.CADShow_MouseMove);
		base.MouseUp += new System.Windows.Forms.MouseEventHandler(this.CADShow_MouseUp);
		base.ResumeLayout(false);
	}
}
