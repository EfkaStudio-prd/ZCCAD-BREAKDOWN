using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using LitCAD;
using LitCAD.ApplicationServices;
using LitCAD.DatabaseServices;
using LitMath;

internal class b : UserControl, ICanvas, IDatabaseObserver
{
	private IPresenter ᜀ = null;

	private IContainer ᜁ = null;

	public b()
	{
		ᜂ();
		SetStyle(ControlStyles.AllPaintingInWmPaint, value: true);
		SetStyle(ControlStyles.UserPaint, value: true);
		SetStyle(ControlStyles.OptimizedDoubleBuffer, value: true);
	}

	[SpecialName]
	public double get_width()
	{
		if (true)
		{
		}
		return ClientRectangle.Width;
	}

	[SpecialName]
	public double get_height()
	{
		if (true)
		{
		}
		return ClientRectangle.Height;
	}

	public void AddChild(object child)
	{
		Controls.Add((Control)child);
	}

	public void RemoveChild(object child)
	{
		Controls.Remove((Control)child);
	}

	public Vector2 GetMousePosition()
	{
		Point point = PointToClient(Control.MousePosition);
		Vector2 result = new Vector2(point.X, point.Y);
		if (true)
		{
		}
		return result;
	}

	public void SetMousePosition(Vector2 postion)
	{
		if (true)
		{
		}
		Cursor.Position = PointToScreen(new Point((int)postion.x, (int)postion.y));
	}

	public void Repaint()
	{
		Invalidate();
	}

	public void Repaint(double x, double y, double width, double height)
	{
		if (true)
		{
		}
		Invalidate(new Rectangle((int)x, (int)y, (int)width, (int)height));
	}

	public void SetPresenter(IPresenter presenter)
	{
		ᜀ = presenter;
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		ᜀ.OnPaintCanvas(e);
	}

	protected override void OnResize(EventArgs e)
	{
		while (true)
		{
			if (true)
			{
			}
			base.OnResize(e);
			bool flag = ᜀ != null;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					ᜀ.OnResize(e);
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		if (true)
		{
		}
		base.OnMouseDown(e);
		ᜀ.OnMouseDown(e);
	}

	protected override void OnMouseUp(MouseEventArgs e)
	{
		if (true)
		{
		}
		base.OnMouseUp(e);
		ᜀ.OnMouseUp(e);
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		if (true)
		{
		}
		base.OnMouseMove(e);
		ᜀ.OnMouseMove(e);
	}

	protected override void OnMouseDoubleClick(MouseEventArgs e)
	{
		if (true)
		{
		}
		base.OnMouseDoubleClick(e);
		ᜀ.OnMouseDoubleClick(e);
	}

	protected override void OnMouseWheel(MouseEventArgs e)
	{
		if (true)
		{
		}
		base.OnMouseWheel(e);
		ᜀ.OnMouseWheel(e);
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		if (true)
		{
		}
		base.OnKeyDown(e);
		ᜀ.OnKeyDown(e);
	}

	protected override void OnKeyUp(KeyEventArgs e)
	{
		if (true)
		{
		}
		base.OnKeyUp(e);
		ᜀ.OnKeyUp(e);
	}

	protected override void OnMouseEnter(EventArgs e)
	{
		base.OnMouseEnter(e);
		Cursor.Hide();
	}

	protected override void OnMouseLeave(EventArgs e)
	{
		base.OnMouseLeave(e);
		Cursor.Show();
	}

	protected override void Dispose(bool disposing)
	{
		bool flag = default;
		while (true)
		{
			int num = 1;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 1:
					if (disposing)
					{
						if (true)
						{
						}
						num = 6;
					}
					else
					{
						num = 5;
					}
					continue;
				case 6:
					num = 3;
					continue;
				case 3:
					num2 = ((ᜁ != null) ? 1 : 0);
					goto IL_006d;
				case 0:
					ᜁ.Dispose();
					num = 4;
					continue;
				case 2:
					if (flag)
					{
						num = 0;
						continue;
					}
					goto case 4;
				case 5:
					num2 = 0;
					goto IL_006d;
				case 4:
					{
						base.Dispose(disposing);
						return;
					}
					IL_006d:
					flag = (byte)num2 != 0;
					num = 2;
					continue;
				}
				break;
			}
		}
	}

	private void ᜂ()
	{
		int a_ = 18;
		if (true)
		{
		}
		SuspendLayout();
		AutoScaleDimensions = new SizeF(8f, 15f);
		AutoScaleMode = AutoScaleMode.Font;
		BackColor = Color.Black;
		Name = Selections.b("㡳ή౷\u1979ᵻ\u1a7d썿\ue381\uea83\uf085\ue987黎", a_);
		Size = new Size(464, 150);
		ResumeLayout(performLayout: false);
	}
}
