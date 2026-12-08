using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace OutPutG;

public class FormView : Form
{
	public WorkData m_WD = new WorkData();

	public WorkData m_special = new WorkData();

	public bool update_draw = false;

	public Timer timer_draw = new Timer();

	public bool special_shape = false;

	public bool layer_color = false;

	private string strJpgDirectory = Application.StartupPath + "\\special_shape";

	private string strJpgName = Environment.CurrentDirectory + "\\456.dxf";

	private IContainer components = null;

	public PictureBox pictureBox1;

	private Label label1;

	private Label label2;

	private Button button1;

	public FormView()
	{
		InitializeComponent();
		timer_draw.Tick += timer_Tick;
		timer_draw.Enabled = true;
		timer_draw.Interval = 100;
		timer_draw.Stop();
		Directory.CreateDirectory(strJpgDirectory);
	}

	private void timer_Tick(object sender, EventArgs e)
	{
		timer_draw.Stop();
		if (special_shape)
		{
			drawView_special(null);
		}
		else
		{
			drawView();
		}
	}

	public void drawView()
	{
		if (!m_WD.cur.bEngLanguage)
		{
			label1.Text = "面部位置";
			label2.Text = "底部位置";
		}
		else
		{
			label1.Text = "top";
			label2.Text = "bottom";
		}
		if (m_WD.cal.let.dbHeightShell < 0.1)
		{
			return;
		}
		Graphics graphics = pictureBox1.CreateGraphics();
		graphics.Clear(Color.White);
		Pen pen = new Pen(Color.Red, 2f);
		Pen pen2 = new Pen(Color.Black, 1f);
		Pen pen3 = new Pen(Color.SkyBlue, 4f);
		Pen pen4 = new Pen(Color.Violet, 4f);
		Pen pen5 = new Pen(Color.Orange, 4f);
		SolidBrush brush = new SolidBrush(Color.SkyBlue);
		SolidBrush brush2 = new SolidBrush(Color.Violet);
		SolidBrush brush3 = new SolidBrush(Color.Orange);
		int num = pictureBox1.Width - 2;
		int num2 = pictureBox1.Height - 2;
		Point point = new Point(0, 0);
		Point point2 = new Point(num, 0);
		Point point3 = new Point(num, num2);
		Point point4 = new Point(0, num2);
		graphics.DrawLine(pen2, point, point2);
		graphics.DrawLine(pen2, point2, point3);
		graphics.DrawLine(pen2, point3, point4);
		graphics.DrawLine(pen2, point4, point);
		int num3 = 10;
		Point pt = new Point(point.X + num3 + 6, point.Y + num3);
		Point pt2 = new Point(point4.X + num3 + 6, point4.Y - num3);
		graphics.DrawLine(pen2, pt, pt2);
		int num4 = 1;
		if (m_WD.cal.let.dbHeightLayer > 0.1)
		{
			num4 = (int)(m_WD.cal.let.dbHeightShell / m_WD.cal.let.dbHeightLayer) + 1;
		}
		int num5 = pt2.Y - pt.Y;
		int num6 = 10;
		int num7 = num5 / num4 + 1;
		for (int i = 0; i < num5; i++)
		{
			Point pt3 = new Point(pt.X, pt.Y + i * num7);
			Point pt4 = new Point(pt.X + num6, pt.Y + i * num7);
			graphics.DrawLine(pen2, pt3, pt4);
			if (i * num7 > num5)
			{
				break;
			}
		}
		Font font = new Font("宋体", 10f);
		SolidBrush brush4 = new SolidBrush(Color.Black);
		float num8 = pt.X;
		float num9 = pt.Y;
		graphics.DrawString(((int)m_WD.cal.let.dbHeightShell).ToString(), font, brush4, num8 - 16f, num9 - 5f);
		num9 = pt2.Y;
		graphics.DrawString(0.ToString(), font, brush4, num8 - 16f, num9 - 5f);
		int num10 = 0;
		int num11 = 0;
		double num12 = 0.0;
		for (int i = 0; i < m_WD.cal.col.iLayerNum; i++)
		{
			Point pt5 = new Point(pt2.X + 2, pt2.Y - num11);
			double num13 = m_WD.cal.col.dbLayerHeight[i] / m_WD.cal.let.dbHeightShell;
			num10 = (int)((double)num5 * num13);
			num11 += num10;
			Point pt6 = new Point(pt2.X + 2, pt2.Y - num11);
			num12 += m_WD.cal.col.dbLayerHeight[i];
			int num14 = (int)num12;
			num8 = pt6.X - 2;
			num9 = pt6.Y;
			if (m_WD.cal.col.iLayerGlueNo[i] == 1)
			{
				graphics.DrawLine(pen3, pt5, pt6);
				if (num12 < m_WD.cal.let.dbHeightShell)
				{
					graphics.DrawString(num14.ToString(), font, brush, num8 - 16f, num9 - 5f);
				}
			}
			else if (m_WD.cal.col.iLayerGlueNo[i] == 2)
			{
				graphics.DrawLine(pen4, pt5, pt6);
				if (num12 < m_WD.cal.let.dbHeightShell)
				{
					graphics.DrawString(num14.ToString(), font, brush2, num8 - 16f, num9 - 5f);
				}
			}
			else if (m_WD.cal.col.iLayerGlueNo[i] == 3)
			{
				graphics.DrawLine(pen5, pt5, pt6);
				if (num12 < m_WD.cal.let.dbHeightShell)
				{
					graphics.DrawString(num14.ToString(), font, brush3, num8 - 16f, num9 - 5f);
				}
			}
			else
			{
				graphics.DrawLine(pen2, pt5, pt6);
			}
		}
		num6 += 30;
		double[] array;
		int[] array2;
		if (m_WD.cal.let.dbWidthSide < 0.1)
		{
			Point pt7 = new Point(pt.X + num6, pt.Y);
			graphics.DrawLine(pt2: new Point(pt.X + num6, pt2.Y), pen: pen2, pt1: pt7);
			array = new double[3];
			array2 = new int[3];
			brush4 = new SolidBrush(Color.Red);
			for (int i = 0; i < 3; i++)
			{
				if (m_WD.cal.foo.bUsed[i])
				{
					array[i] = m_WD.cal.foo.dbPos[i] / m_WD.cal.let.dbHeightShell;
					array[i] = (double)(pt2.Y - pt.Y) * array[i];
					array2[i] = pt2.Y - (int)array[i];
					array2[i] %= pt2.Y;
					if (m_WD.cal.foo.dbPos[i] < m_WD.cal.let.dbHeightShell && m_WD.cal.foo.dbPos[i] > 0.0)
					{
						Point pt8 = new Point(pt7.X - 15, array2[i]);
						graphics.DrawLine(pt2: new Point(pt7.X, array2[i]), pen: pen, pt1: pt8);
						num9 = pt8.Y;
						graphics.DrawString(((int)m_WD.cal.foo.dbPos[i]).ToString(), font, brush4, num8 + 10f, num9 - 8f);
					}
				}
			}
			return;
		}
		double num15 = 0.0;
		double num16 = 0.0;
		double num17 = 0.0;
		int num18 = 0;
		int num19 = 0;
		int num20 = 0;
		num15 = m_WD.cal.let.dbHeightLow / m_WD.cal.let.dbHeightShell;
		num16 = (m_WD.cal.let.dbHeightShell - m_WD.cal.let.dbHeightLow - m_WD.cal.let.dbHeightTop) / m_WD.cal.let.dbHeightShell;
		num17 = m_WD.cal.let.dbHeightTop / m_WD.cal.let.dbHeightShell;
		double num21 = m_WD.cal.let.dbWidthSide / m_WD.cal.let.dbHeightShell;
		int num22 = 0;
		if (num16 == 1.0)
		{
			num16 = 0.999;
		}
		int num23 = pt2.Y - pt.Y;
		num17 = (double)num23 * num17;
		num20 = (int)num17;
		num20 %= num23;
		Point pt9 = new Point(pt.X + num6, pt.Y);
		Point point5 = new Point(pt.X + num6, pt.Y + num20);
		num16 = (double)num23 * num16;
		num19 = (int)num16;
		num19 %= num23;
		num21 = (double)num23 * num21;
		num22 = (int)num21;
		num22 %= num23;
		Point point6 = new Point(point5.X + num22, point5.Y + num19);
		num15 = (double)num23 * num15;
		num18 = (int)num15;
		Point pt10 = new Point(point6.X, point6.Y + num18);
		graphics.DrawLine(pen2, pt9, point5);
		graphics.DrawLine(pen2, point5, point6);
		graphics.DrawLine(pen2, point6, pt10);
		num9 = point5.Y;
		graphics.DrawString(((int)(m_WD.cal.let.dbHeightShell - m_WD.cal.let.dbHeightTop)).ToString(), font, brush4, num8 - 16f, num9 - 5f);
		num9 = point6.Y;
		graphics.DrawString(((int)m_WD.cal.let.dbHeightLow).ToString(), font, brush4, num8 - 16f, num9 - 5f);
		array = new double[3];
		array2 = new int[3];
		brush4 = new SolidBrush(Color.Red);
		for (int i = 0; i < 3; i++)
		{
			if (!m_WD.cal.foo.bUsed[i])
			{
				continue;
			}
			array[i] = m_WD.cal.foo.dbPos[i] / m_WD.cal.let.dbHeightShell;
			array[i] = (double)(pt2.Y - pt.Y) * array[i];
			array2[i] = pt2.Y - (int)array[i];
			array2[i] %= pt2.Y;
			array2[i] -= 3;
			if (m_WD.cal.foo.dbPos[i] < m_WD.cal.let.dbHeightShell && m_WD.cal.foo.dbPos[i] > 0.0)
			{
				if (m_WD.cal.foo.dbPos[i] <= m_WD.cal.let.dbHeightLow)
				{
					Point pt11 = new Point(point6.X - 15, array2[i]);
					graphics.DrawLine(pt2: new Point(point6.X, array2[i]), pen: pen, pt1: pt11);
					num9 = pt11.Y;
					graphics.DrawString(((int)m_WD.cal.foo.dbPos[i]).ToString(), font, brush4, num8 + 10f, num9 - 8f);
					continue;
				}
				if (m_WD.cal.foo.dbPos[i] >= m_WD.cal.let.dbHeightShell - m_WD.cal.let.dbHeightTop)
				{
					Point pt12 = new Point(pt9.X - 15, array2[i]);
					graphics.DrawLine(pt2: new Point(pt9.X, array2[i]), pen: pen, pt1: pt12);
					num9 = pt12.Y;
					graphics.DrawString(((int)m_WD.cal.foo.dbPos[i]).ToString(), font, brush4, num8 + 10f, num9 - 8f);
					continue;
				}
				double num24 = m_WD.cal.foo.dbPos[i] - m_WD.cal.let.dbHeightLow;
				double num25 = m_WD.cal.let.dbHeightShell - m_WD.cal.let.dbHeightTop - m_WD.cal.let.dbHeightLow;
				double num26 = (double)point6.X + (double)(point5.X - point6.X) * num24 / num25;
				Point pt13 = new Point((int)num26 - 15, array2[i]);
				graphics.DrawLine(pt2: new Point((int)num26, array2[i]), pen: pen, pt1: pt13);
				num9 = pt13.Y;
				graphics.DrawString(((int)m_WD.cal.foo.dbPos[i]).ToString(), font, brush4, num8 + 10f, num9 - 8f);
			}
		}
	}

	public bool drawView_special(string strDxfPath, bool draw2jpg = false)
	{
		if (!m_WD.cur.bEngLanguage)
		{
			label1.Text = "面部位置";
			label2.Text = "底部位置";
		}
		else
		{
			label1.Text = "top";
			label2.Text = "bottom";
		}
		Graphics graphics = pictureBox1.CreateGraphics();
		Bitmap bitmap = new Bitmap(pictureBox1.Width, pictureBox1.Height);
		if (draw2jpg)
		{
			pictureBox1.Image = bitmap;
			graphics = Graphics.FromImage(bitmap);
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
		}
		graphics.Clear(Color.White);
		Pen pen = new Pen(Color.Red, 2f);
		Pen pen2 = new Pen(Color.Black, 1f);
		Pen pen3 = new Pen(Color.SkyBlue, 4f);
		Pen pen4 = new Pen(Color.Violet, 4f);
		Pen pen5 = new Pen(Color.Orange, 4f);
		SolidBrush brush = new SolidBrush(Color.SkyBlue);
		SolidBrush brush2 = new SolidBrush(Color.Violet);
		SolidBrush brush3 = new SolidBrush(Color.Orange);
		int num = pictureBox1.Width - 2;
		int num2 = pictureBox1.Height - 2;
		Point point = new Point(0, 0);
		Point point2 = new Point(num, 0);
		Point point3 = new Point(num, num2);
		Point point4 = new Point(0, num2);
		graphics.DrawLine(pen2, point, point2);
		graphics.DrawLine(pen2, point2, point3);
		graphics.DrawLine(pen2, point3, point4);
		graphics.DrawLine(pen2, point4, point);
		int num3 = 10;
		Point pt = new Point(point.X + num3 + 6, point.Y + num3);
		Point pt2 = new Point(point4.X + num3 + 6, point4.Y - num3);
		graphics.DrawLine(pen2, pt, pt2);
		if (m_special == null || m_special.pageVectorNOW == null || m_special.pageVectorNOW.Count < 1)
		{
			return false;
		}
		int count = m_special.pageVectorNOW[1].Points.Count;
		int num4 = pt2.Y - pt.Y;
		int num5 = 50;
		double num6 = (double)num4 / (double)count;
		double num7 = (double)num * m_WD.cal.let.dbHeightShell / (double)num2;
		Point pt3 = new Point(pt.X + num5, pt.Y);
		int num8 = pt3.X;
		int num9 = pt3.Y;
		for (int i = 0; i < count; i++)
		{
			pt3.X = num8;
			pt3.Y = num9;
			double num10 = 0.0;
			num10 = ((!m_WD.cal.let.bPrintDir) ? ((double)num * m_special.pageVectorNOW[2].Points[i].X / num7) : ((double)num * m_special.pageVectorNOW[3].Points[i].X / num7));
			Point pt4 = new Point(pt.X + num5 + (int)num10, pt.Y + (int)((double)(i + 1) * num6));
			if (!layer_color)
			{
				graphics.DrawLine(pen, pt3, pt4);
			}
			else
			{
				graphics.DrawLine(pen2, pt3, pt4);
			}
			num8 = pt4.X;
			num9 = pt4.Y;
		}
		if (draw2jpg)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.FileName = Path.GetFileNameWithoutExtension(strDxfPath);
			saveFileDialog.Filter = "(.jpg)|*.jpg";
			saveFileDialog.InitialDirectory = strJpgDirectory;
			if (saveFileDialog.ShowDialog() == DialogResult.OK)
			{
				pictureBox1.DrawToBitmap(bitmap, pictureBox1.ClientRectangle);
				bitmap.Save(saveFileDialog.FileName);
				strJpgName = Path.GetFileNameWithoutExtension(saveFileDialog.FileName);
				string extension = ".dxf";
				strJpgName = Path.ChangeExtension(strJpgName, extension);
				strJpgName = Path.GetDirectoryName(saveFileDialog.FileName) + "\\" + strJpgName;
				dxf_copy(strDxfPath);
				return true;
			}
		}
		if (!layer_color)
		{
			return true;
		}
		Font font = new Font("宋体", 10f);
		SolidBrush brush4 = new SolidBrush(Color.Black);
		float num11 = pt.X;
		float num12 = pt.Y;
		graphics.DrawString(((int)m_WD.cal.let.dbHeightShell).ToString(), font, brush4, num11 - 16f, num12 - 5f);
		num12 = pt2.Y;
		graphics.DrawString(0.ToString(), font, brush4, num11 - 16f, num12 - 5f);
		int num13 = 0;
		int num14 = 0;
		double num15 = 0.0;
		for (int i = 0; i < m_WD.cal.col.iLayerNum; i++)
		{
			Point pt5 = new Point(pt2.X + 2, pt2.Y - num14);
			double num16 = m_WD.cal.col.dbLayerHeight[i] / m_WD.cal.let.dbHeightShell;
			num13 = (int)((double)num4 * num16);
			num14 += num13;
			Point pt6 = new Point(pt2.X + 2, pt2.Y - num14);
			num15 += m_WD.cal.col.dbLayerHeight[i];
			int num17 = (int)num15;
			num11 = pt6.X - 2;
			num12 = pt6.Y;
			if (m_WD.cal.col.iLayerGlueNo[i] == 1)
			{
				graphics.DrawLine(pen3, pt5, pt6);
				if (num15 < m_WD.cal.let.dbHeightShell)
				{
					graphics.DrawString(num17.ToString(), font, brush, num11 - 16f, num12 - 5f);
				}
			}
			else if (m_WD.cal.col.iLayerGlueNo[i] == 2)
			{
				graphics.DrawLine(pen4, pt5, pt6);
				if (num15 < m_WD.cal.let.dbHeightShell)
				{
					graphics.DrawString(num17.ToString(), font, brush2, num11 - 16f, num12 - 5f);
				}
			}
			else if (m_WD.cal.col.iLayerGlueNo[i] == 3)
			{
				graphics.DrawLine(pen5, pt5, pt6);
				if (num15 < m_WD.cal.let.dbHeightShell)
				{
					graphics.DrawString(num17.ToString(), font, brush3, num11 - 16f, num12 - 5f);
				}
			}
			else
			{
				graphics.DrawLine(pen2, pt5, pt6);
			}
		}
		Point pt7 = new Point(pt.X + num5, pt.Y);
		bool[] array = new bool[3];
		brush4 = new SolidBrush(Color.Red);
		for (int j = 0; j < 3; j++)
		{
			if (!m_WD.cal.foo.bUsed[j])
			{
				continue;
			}
			array[j] = false;
			for (int i = 0; i < count; i++)
			{
				double num10 = 0.0;
				num10 = ((!m_WD.cal.let.bPrintDir) ? ((double)num * m_special.pageVectorNOW[2].Points[i].X / num7) : ((double)num * m_special.pageVectorNOW[3].Points[i].X / num7));
				pt7.X = pt.X + num5 + (int)num10;
				pt7.Y = pt.Y + (int)((double)(i + 1) * num6);
				double num16 = Math.Abs(m_special.pageVectorNOW[1].Points[i].Y - m_special.pageVectorNOW[1].Points[0].Y);
				if (m_WD.cal.let.dbHeightShell - m_WD.cal.foo.dbPos[j] <= num16)
				{
					array[j] = true;
					break;
				}
			}
			if (array[j])
			{
				Point pt8 = new Point(pt7.X - 15, pt7.Y);
				graphics.DrawLine(pen, pt7, pt8);
				num12 = pt8.Y;
				graphics.DrawString(((int)m_WD.cal.foo.dbPos[j]).ToString(), font, brush4, num11 + 10f, num12 - 8f);
			}
		}
		return false;
	}

	public void dxf_copy(string strDxfPath)
	{
		if (!File.Exists(strDxfPath))
		{
			File.Create(strDxfPath).Close();
		}
		File.Copy(strDxfPath, strJpgName, overwrite: true);
	}

	private void button1_Click(object sender, EventArgs e)
	{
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
		this.pictureBox1 = new System.Windows.Forms.PictureBox();
		this.label1 = new System.Windows.Forms.Label();
		this.label2 = new System.Windows.Forms.Label();
		this.button1 = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
		base.SuspendLayout();
		this.pictureBox1.Location = new System.Drawing.Point(87, 20);
		this.pictureBox1.Name = "pictureBox1";
		this.pictureBox1.Size = new System.Drawing.Size(358, 555);
		this.pictureBox1.TabIndex = 56;
		this.pictureBox1.TabStop = false;
		this.label1.AutoSize = true;
		this.label1.Location = new System.Drawing.Point(14, 24);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(67, 15);
		this.label1.TabIndex = 57;
		this.label1.Text = "面部位置";
		this.label2.AutoSize = true;
		this.label2.Location = new System.Drawing.Point(12, 560);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(67, 15);
		this.label2.TabIndex = 58;
		this.label2.Text = "底部位置";
		this.button1.Location = new System.Drawing.Point(451, 24);
		this.button1.Name = "button1";
		this.button1.Size = new System.Drawing.Size(75, 23);
		this.button1.TabIndex = 59;
		this.button1.Text = "button1";
		this.button1.UseVisualStyleBackColor = true;
		this.button1.Visible = false;
		this.button1.Click += new System.EventHandler(this.button1_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(8f, 15f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(535, 605);
		base.Controls.Add(this.button1);
		base.Controls.Add(this.label2);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.pictureBox1);
		base.Name = "FormView";
		this.Text = "FormView";
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
